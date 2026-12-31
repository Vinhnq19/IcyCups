#!/usr/bin/env python3
"""SessionStart hook: inject branch, memory index and the developer's latest log entry."""
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(os.environ.get("CLAUDE_PROJECT_DIR") or Path(__file__).resolve().parents[2])
MEMORY = ROOT / ".claude" / "memory"
MAX_LOG_LINES = 10


def git(*args):
    try:
        run = subprocess.run(["git", "-C", str(ROOT), *args], capture_output=True, timeout=5)
        return run.stdout.decode("utf-8", "replace").strip()
    except (OSError, subprocess.SubprocessError):
        return ""


def read(path):
    try:
        return path.read_text(encoding="utf-8").strip()
    except OSError:
        return ""


def log_name():
    slug = re.sub(r"[^a-z0-9]+", "-", git("config", "user.name").lower()).strip("-")
    return f"{slug or 'unknown'}.md"


def latest_entry(text):
    entries = re.split(r"(?m)^(?=## )", text)
    newest = next((e for e in entries if e.startswith("## ")), "")
    return "\n".join(newest.strip().splitlines()[:MAX_LOG_LINES])


def forget_suggestions(event):
    # Loaded skills are lost on clear/compact, so the router must be free to suggest them again.
    if event.get("source") in ("clear", "compact"):
        session = re.sub(r"[^\w-]", "_", str(event.get("session_id") or "none"))
        state = Path(tempfile.gettempdir()) / "icycups-skill-router" / f"{session}.json"
        state.unlink(missing_ok=True)


def main():
    event = json.loads(sys.stdin.buffer.read().decode("utf-8") or "{}")
    sys.stdout.reconfigure(encoding="utf-8")
    forget_suggestions(event)

    name = log_name()
    dirty = len(git("status", "--porcelain").splitlines())
    entry = latest_entry(read(MEMORY / "log" / name))
    context = "\n\n".join([
        "[icycups-memory]",
        f"Branch: {git('branch', '--show-current') or '(detached)'}. Uncommitted paths: {dirty}. "
        f"Your log: .claude/memory/log/{name}",
        read(MEMORY / "INDEX.md"),
        f"Latest log entry:\n{entry}" if entry else "No log entry yet. Write one when this session ends.",
    ])
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "SessionStart", "additionalContext": context}}, ensure_ascii=False))


if __name__ == "__main__":
    main()
