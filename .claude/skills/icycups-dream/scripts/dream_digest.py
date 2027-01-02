#!/usr/bin/env python3
"""Digest this project's Claude Code transcripts locally, with secrets removed.

Prints user prompts, tool errors and skill usage since the last dated entry of dream-log.md.
Every line is anchored as <session8>:L<line>. Nothing leaves the machine.
"""
import argparse
import json
import re
import sys
from datetime import datetime, timedelta, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[4]
DREAM_LOG = ROOT / ".claude" / "memory" / "dream-log.md"
TRANSCRIPTS = Path.home() / ".claude" / "projects"
PROMPT_CHARS, ERROR_CHARS = 400, 160

SECRETS = [
    r"-----BEGIN [A-Z ]*PRIVATE KEY-----.*?(?:-----END [A-Z ]*PRIVATE KEY-----|$)",
    r"\bsk-[\w-]{16,}", r"\bgh[pousr]_\w{20,}", r"\bgithub_pat_\w{20,}", r"\bAKIA[0-9A-Z]{16}\b",
    r"\bAIza[\w-]{30,}", r"\bxox[abprs]-[\w-]{10,}", r"\beyJ[\w-]+\.[\w-]+\.[\w-]+",
    r"(?i)\b(?:password|passwd|pwd|secret|token|api[_-]?key|mật khẩu)\b[\"']?\s*(?:[:=]|là)\s*\S+",
    r"[\w.+-]+@[\w-]+\.[\w.-]+", r"\b[0-9a-fA-F]{32,}\b",
]
CORRECTION = re.compile(
    r"(?i)\b(không phải|sai rồi|đừng|sao lại|đã bảo|t bảo|nhắc lại|vẫn (?:còn|chưa|bị)|làm lại|hoàn tác"
    r"|ý (?:t|tôi|mình) là|not what|don't|stop|wrong|undo|revert)\b")
MACHINE = ("<task-notification", "<ci-monitor-event", "<side-sessions-event", "<local-command",
           "<teammate-message", "<agent-message", "[Request interrupted", "Caveat:")


def redact(text):
    for pattern in SECRETS:
        text = re.sub(pattern, "[redacted]", text, flags=re.S)
    return text


def shorten(text, limit):
    # Redact before cutting, so a secret cut in half cannot slip past the patterns.
    text = re.sub(r"\s+", " ", redact(text)).strip()
    return text if len(text) <= limit else text[:limit] + "…"


def since(days):
    if days is None:
        try:
            dates = re.findall(r"(?m)^## (\d{4}-\d{2}-\d{2})", DREAM_LOG.read_text(encoding="utf-8"))
        except OSError:
            dates = []
        if dates:
            return datetime.strptime(max(dates), "%Y-%m-%d").astimezone()
        days = 7
    return datetime.now(timezone.utc) - timedelta(days=days)


def transcripts(start):
    slug = re.sub(r"[^A-Za-z0-9]", "-", str(ROOT)).lower()
    if not TRANSCRIPTS.is_dir():
        return
    for folder in TRANSCRIPTS.iterdir():
        # Worktrees of this project live in folders that extend the same slug.
        if folder.name.lower() == slug or folder.name.lower().startswith(slug + "--"):
            for path in folder.glob("*.jsonl"):
                if path.stat().st_mtime >= start.timestamp():
                    yield path


def blocks(content):
    return [{"type": "text", "text": content}] if isinstance(content, str) else content or []


def digest(path, start):
    lines, loaded, claimed = [], set(), set()
    with path.open(encoding="utf-8", errors="replace") as stream:
        for number, raw in enumerate(stream, 1):
            try:
                row = json.loads(raw)
                when = datetime.fromisoformat(row["timestamp"].replace("Z", "+00:00"))
            except (ValueError, KeyError, TypeError, AttributeError):
                continue
            attachment = row.get("attachment") or {}
            if attachment.get("type") == "queued_command":
                # A message typed while the assistant was working is stored this way, not as a user row.
                row["type"], row["message"] = "user", {"content": attachment.get("prompt")}
            if (when < start or row.get("isMeta") or row.get("isSidechain") or row.get("isCompactSummary")
                    or row.get("type") not in ("user", "assistant")):
                continue
            anchor = f"{path.stem[:8]}:L{number}"
            for block in blocks((row.get("message") or {}).get("content")):
                kind = block.get("type")
                if kind == "tool_use" and block.get("name") == "Skill":
                    loaded.add(str((block.get("input") or {}).get("skill")))
                elif kind == "tool_result" and block.get("is_error"):
                    body = " ".join(b.get("text", "") for b in blocks(block.get("content")))
                    lines.append(f"{anchor} ERROR {shorten(body, ERROR_CHARS)}")
                elif kind == "text" and row["type"] == "assistant":
                    for claim in re.findall(r"(?m)^\W*Skills:\W*(.+)$", block["text"]):
                        claimed |= set(re.findall(r"[a-z][\w:-]+", claim)) - {"none"}
                elif kind == "text":
                    text = re.sub(r"<system-reminder>.*?</system-reminder>", "", block["text"], flags=re.S).strip()
                    command = re.search(r"<command-name>/?([\w:-]+)</command-name>", text)
                    if command:
                        loaded.add(command.group(1))
                        text = "/" + command.group(1) + " " + " ".join(
                            re.findall(r"<command-args>(.*?)</command-args>", text, re.S))
                    if text and not text.startswith(MACHINE):
                        flag = "FLAG possible correction " if CORRECTION.search(text) else ""
                        lines.append(f"{anchor} USER {flag}{shorten(text, PROMPT_CHARS)}")
    return lines, loaded, claimed


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--days", type=int, help="look back this many days instead of using dream-log.md")
    start = since(parser.parse_args().days)
    print(f"Since {start:%Y-%m-%d %H:%M}")
    count = 0
    for path in sorted(transcripts(start), key=lambda p: p.stat().st_mtime):
        lines, loaded, claimed = digest(path, start)
        if not lines:
            continue
        count += 1
        print(f"\n# session {path.stem[:8]}\nskills loaded: {', '.join(sorted(loaded)) or 'none'}"
              f"\nskills claimed: {', '.join(sorted(claimed)) or 'none'}")
        print("\n".join(lines))
    print(f"\nSessions: {count}")


if __name__ == "__main__":
    main()
