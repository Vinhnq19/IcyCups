#!/usr/bin/env python3
"""UserPromptSubmit hook: name the project skills that match the prompt, once per session each."""
import json
import re
import sys
import tempfile
import unicodedata
from pathlib import Path

MAX_SKILLS = 4
VAGUE_MAX_WORDS = 8

# Priority order. Patterns match lowercase text without Vietnamese tone marks.
ROUTES = [
    ("icycups-dream", r"^\s*dream\b"),
    ("icycups-debug", r"\b(bug|crash|exception|nullreference|khong chay|bi hong|bi sai|stack ?trace|desync)\b"),
    ("icycups-plan", r"\b(plan|len ke hoach|lap ke hoach|refactor|tinh nang moi|he thong moi|lam moc|moc \d)\b"),
    ("icycups-architecture", r"\b(kien truc|asmdef|assembly|tach (lop|class|khoi)|dat o dau|gamesession|gameroot|icegrid|cupboard)\b"),
    ("icycups-implement", r"\b(implement|code (di|cho|phan)|viet code|lap trinh|lam tiep|them (tinh nang|booster|vat can|man))\b"),
    ("icycups-test", r"\b(test|kiem thu|unit test|replay|ban ghi|benchmark)\b"),
    ("icycups-verify", r"\b(verify|kiem tra lai|da xong|xong chua|commit|tao pr|mo pr|push)\b"),
    ("icycups-mcp", r"\b(mcp|editor|scene|prefab|console|batchmode|inspector)\b"),
    ("icycups-code-style", r"\b(code style|dat ten|naming|don code|clean code)\b"),
    ("icycups-memory", r"\b(nho giup|ghi nho|ghi log|luu lai quyet dinh|memory|ket thuc phien|nghi thoi)\b"),
    ("icycups-context", r"\b(lam den dau|dang o dau|tiep tuc du an|tinh hinh du an|da lam gi)\b"),
]
# Matched with tone marks kept, because the plain form is ambiguous: "mo di" is also "open it",
# and "loi" is also the "lời" of "lời giải" (level solution).
EXACT_ROUTES = [("icycups-dream", r"\bmơ đi\b"), ("icycups-debug", r"\blỗi\b")]

VAGUE = r"\b(sua|them|lam|toi uu|cai thien|chinh|nang cap|dep hon|muot hon|hay hon)\b"
APPROVAL = r"^\s*(ok|oke|okay|uh|u|duyet|dong y|duoc|tiep|roi|yes|co)\b"
CONCRETE = r"[\w-]+\.\w{2,}|[\\/]|\d|`"
MACHINE = ("<task-notification", "<ci-monitor-event", "<side-sessions-event", "<command-",
           "<local-command", "<system-reminder", "<teammate-message", "/")


def plain(text):
    text = unicodedata.normalize("NFD", text.lower()).replace("đ", "d")
    return "".join(c for c in text if not unicodedata.combining(c))


def matches(prompt):
    exact, folded = unicodedata.normalize("NFC", prompt.lower()), plain(prompt)
    found = [skill for skill, pattern in EXACT_ROUTES if re.search(pattern, exact)]
    found += [skill for skill, pattern in ROUTES if re.search(pattern, folded)]
    vague = (len(folded.split()) <= VAGUE_MAX_WORDS and re.search(VAGUE, folded)
             and not re.search(APPROVAL, folded) and not re.search(CONCRETE, folded))
    if vague and not found:
        found.append("icycups-clarify")
    return list(dict.fromkeys(found))


def main():
    event = json.loads(sys.stdin.buffer.read().decode("utf-8") or "{}")
    sys.stdout.reconfigure(encoding="utf-8")
    prompt = (event.get("prompt") or "").strip()
    if not prompt or prompt.startswith(MACHINE):
        return

    session = re.sub(r"[^\w-]", "_", str(event.get("session_id") or "none"))
    state = Path(tempfile.gettempdir()) / "icycups-skill-router" / f"{session}.json"
    try:
        seen = json.loads(state.read_text(encoding="utf-8"))
    except (OSError, ValueError):
        seen = []
    fresh = [skill for skill in matches(prompt) if skill not in seen][:MAX_SKILLS]
    if not fresh:
        return
    state.parent.mkdir(parents=True, exist_ok=True)
    state.write_text(json.dumps(seen + fresh), encoding="utf-8")
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "UserPromptSubmit",
        "additionalContext": f"[icycups-router] Skills that match this prompt: {', '.join(fresh)}. "
                             "Load the ones that fit before acting."}}, ensure_ascii=False))


if __name__ == "__main__":
    main()
