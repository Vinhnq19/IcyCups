#!/usr/bin/env python3
"""PreToolUse hook: stop edits that would corrupt Unity data or break the deterministic core.

Covers the edit tools only. Shell writes are not inspected, so the rules still apply there.
"""
import json
import os
import re
import sys
from pathlib import Path

ROOT = Path(os.environ.get("CLAUDE_PROJECT_DIR") or Path(__file__).resolve().parents[2])

DENY_PATHS = [
    (r"\.(unity|prefab|asset|meta|mat|anim|controller|overrideController|physicMaterial|physicsMaterial2D"
     r"|lighting|mask|playable|signal|spriteatlas|spriteatlasv2|terrainlayer)$",
     "Unity-serialized file. Change it through the Editor (icycups-mcp), never as text."),
    (r"^(Library|Temp|Logs|obj|UserSettings)/", "Generated folder. Change the source instead."),
    (r"^Packages/(?!manifest\.json$|packages-lock\.json$|com\.vinhnq\.minikit)", "Package code is third-party."),
    (r"^Assets/(Plugins|ThirdParty)/", "Third-party code. Wrap it instead of editing it."),
]
ASK_PATHS = [
    (r"^Packages/(manifest|packages-lock)\.json$", "Dependency change. The user decides on packages."),
    (r"^ProjectSettings/ProjectVersion\.txt$", "Editor version change. The project is pinned to a 6000.3 LTS."),
    (r"^Assets/Levels/(levels|plan50)\.json$", "Exported from the HTML prototype; a hand edit can break solutions."),
    (r"^docs/ke-hoach-50-man\.md$", "Generated from the prototype's level plan tool."),
]
# Checked against ProjectVersion 6000.3.15f1 with the Input System as the only input backend.
FORBIDDEN_CS = [
    (r"\bFindObjects?OfType\b",
     "Obsolete. Wire it in GameRoot or use [SerializeField]; else FindAnyObjectByType / "
     "FindObjectsByType(FindObjectsSortMode.None)."),
    (r"\bGetInstanceID\s*\(", "Use GetEntityId() and never persist it; GetInstanceID is gone in later Editors."),
    (r"\bBinaryFormatter\b", "Unsafe and removed. Save versioned JSON through ISaveStore."),
    (r"\bInput\s*\.\s*(Get\w+|mousePosition|mouseScrollDelta|touchCount|touches|anyKey\w*|acceleration)\b",
     "The old Input Manager is off in this project. Use Input System actions."),
]
NO_ENGINE = (r"\bUnity(Engine|Editor)\b", "Core, Meta and MiniKit.Core are plain C# (noEngineReferences).")
FORBIDDEN_PURE = [
    NO_ENGINE,
    (r"\bDateTime(Offset)?\s*\.\s*(Now|UtcNow|Today)\b", "Take time from IClock (Meta) or ticks (Core)."),
]
FORBIDDEN_CORE = [
    (r"\b(float|double|decimal)\b", "Core uses integers only, so web, Android and desktop replay identically."),
    (r"\bSystem\s*\.\s*Random\b|\bnew\s+Random\s*\(", "Use the seeded Rng in Core; System.Random breaks replays."),
]


def decide(decision, reason):
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "PreToolUse", "permissionDecision": decision,
        "permissionDecisionReason": f"[icycups-guard] {reason}"}}, ensure_ascii=False))
    sys.exit(0)


def relative(path):
    """Project-relative path with forward slashes, or None when the file is outside the project."""
    try:
        rel = os.path.relpath(os.path.join(ROOT, path), ROOT)
    except ValueError:  # another drive
        return None
    rel = rel.replace("\\", "/")
    return None if rel == ".." or rel.startswith("../") else rel


def code_only(text):
    text = re.sub(r'@"(?:[^"]|"")*"|"(?:\\.|[^"\\\n])*"', '""', text)
    return re.sub(r"//[^\n]*|/\*.*?\*/", "", text, flags=re.S)


def main():
    event = json.loads(sys.stdin.buffer.read().decode("utf-8") or "{}")
    sys.stdout.reconfigure(encoding="utf-8")
    data = event.get("tool_input") or {}
    path = data.get("file_path") or data.get("notebook_path")
    rel = relative(path) if path else None
    if rel is None:
        return

    for pattern, reason in DENY_PATHS:
        if re.search(pattern, rel, re.I):
            decide("deny", f"{rel}: {reason}")

    if rel.lower().endswith(".cs"):
        added = [data.get("content"), data.get("new_string")]
        added += [e.get("new_string") for e in data.get("edits") or []]
        code = code_only("\n".join(t for t in added if t))
        rules = list(FORBIDDEN_CS)
        if re.match(r"Assets/Scripts/(Core|Meta)/", rel, re.I):
            rules += FORBIDDEN_PURE
        if re.match(r"Assets/Scripts/Core/", rel, re.I):
            rules += FORBIDDEN_CORE
        if re.match(r"Packages/com\.vinhnq\.minikit/Runtime/Core/", rel, re.I):
            rules.append(NO_ENGINE)
        for pattern, reason in rules:
            hit = re.search(pattern, code)
            if hit:
                decide("deny", f"{rel}: `{hit.group(0)}`. {reason}")

    for pattern, reason in ASK_PATHS:
        if re.search(pattern, rel, re.I):
            decide("ask", f"{rel}: {reason}")


if __name__ == "__main__":
    main()
