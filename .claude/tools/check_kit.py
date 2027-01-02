#!/usr/bin/env python3
"""Validate the AI kit. Run before committing any .claude/ change; prints OK and exits 0 when healthy."""
import json
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
KIT = ROOT / ".claude"
MACHINE_PATH = re.compile(r"(?<![A-Za-z])[A-Z]:[\\/]|/Users/|/home/")
BARE_MCP = re.compile(r"(?<!mcp__UnityMCP__)\b(refresh_unity|read_console|run_tests|get_test_job|execute_code"
                      r"|manage_(?:scene|gameobject|prefabs|asset|editor|components|material|packages))\b")
problems = []


def fail(where, message):
    problems.append(f"{where}: {message}")


def text(path):
    return path.read_text(encoding="utf-8")


def frontmatter(path):
    found = re.match(r"---\n(.*?)\n---\n(.*)", text(path), re.S)
    if not found:
        fail(path.relative_to(ROOT), "missing frontmatter")
        return {}, ""
    keys = dict(re.findall(r"(?m)^([\w-]+):[ \t]*(.*)$", found.group(1)))
    return keys, found.group(2)


def check_skills():
    names = set()
    for folder in sorted(p for p in (KIT / "skills").iterdir() if p.is_dir()):
        names.add(folder.name)
        skill = folder / "SKILL.md"
        if not skill.exists():
            fail(folder.relative_to(ROOT), "missing SKILL.md")
            continue
        keys, body = frontmatter(skill)
        where, description = skill.relative_to(ROOT), keys.get("description", "")
        if set(keys) != {"name", "description"}:
            fail(where, f"frontmatter must hold only name and description, has {sorted(keys)}")
        if keys.get("name") != folder.name:
            fail(where, "name differs from the folder")
        if not 1 <= len(description) <= 700 or ": " in description:
            fail(where, "description must be 1..700 characters without ': '")
        if len(body.splitlines()) > 300:
            fail(where, "body is over 300 lines")
    routed = set(re.findall(r'\("(icycups-[\w-]+)"', text(KIT / "hooks" / "skill_router.py")))
    for name in sorted(routed - names):
        fail(".claude/hooks/skill_router.py", f"routes to missing skill {name}")


def check_docs():
    for rule in sorted((KIT / "rules").glob("*.md")):
        if "paths" not in frontmatter(rule)[0]:
            fail(rule.relative_to(ROOT), "missing paths:")
    for agent in sorted((KIT / "agents").glob("*.md")):
        keys, _ = frontmatter(agent)
        if not keys.get("name") or not keys.get("description"):
            fail(agent.relative_to(ROOT), "needs name and description")
    if len(text(KIT / "CLAUDE.md").splitlines()) > 120:
        fail(".claude/CLAUDE.md", "over 120 lines")
    index = text(KIT / "memory" / "INDEX.md")
    for note in sorted((KIT / "memory").glob("*.md")):
        if note.name != "INDEX.md" and note.name not in index:
            fail(".claude/memory/INDEX.md", f"does not list {note.name}")


def check_committed_text():
    # Untracked files count too, ignored ones do not.
    listed = subprocess.run(["git", "-C", str(ROOT), "ls-files", "-co", "--exclude-standard", "-z", "--",
                             ".claude", "AGENTS.md", "README.md", ".mcp.json"], capture_output=True, check=True)
    for rel in filter(None, listed.stdout.decode("utf-8").split("\0")):
        path = ROOT / rel
        if path == Path(__file__).resolve() or not path.exists():
            continue
        for number, line in enumerate(text(path).splitlines(), 1):
            if MACHINE_PATH.search(line):
                fail(f"{rel}:{number}", "machine-specific path")
            bare = BARE_MCP.search(line)
            if bare:
                fail(f"{rel}:{number}", f"write mcp__UnityMCP__{bare.group(1)}")


def run_hook(name, payload):
    run = subprocess.run([sys.executable, "-I", str(KIT / "hooks" / f"{name}.py")],
                         input=json.dumps(payload, ensure_ascii=False).encode("utf-8"), capture_output=True,
                         env={**os.environ, "CLAUDE_PROJECT_DIR": str(ROOT)}, timeout=20)
    if run.returncode:
        fail(f"{name}.py", run.stderr.decode("utf-8", "replace").strip()[-300:] or f"exit {run.returncode}")
        return {}
    output = run.stdout.decode("utf-8").strip()
    try:
        return json.loads(output)["hookSpecificOutput"] if output else {}
    except (ValueError, KeyError):
        fail(f"{name}.py", "output is not hook JSON")
        return {}


def check_hooks():
    settings = json.loads(text(KIT / "settings.json"))
    if settings.get("attribution") != {"commit": "", "pr": ""}:
        fail(".claude/settings.json", "attribution must be empty")
    if set(settings.get("hooks", {})) != {"SessionStart", "UserPromptSubmit", "PreToolUse"}:
        fail(".claude/settings.json", "expected the 3 hook bindings")

    if "[icycups-memory]" not in run_hook("session_start", {"source": "startup"}).get("additionalContext", ""):
        fail("session_start.py", "no memory brief")

    session = f"check-kit-{os.getpid()}"
    state = Path(tempfile.gettempdir()) / "icycups-skill-router" / f"{session}.json"
    try:
        for prompt, expected in [("mơ đi", "icycups-dream"), ("sửa lỗi ly không bay lên băng", "icycups-debug"),
                                 ("làm cho đẹp hơn đi", None), ("mơ đi", None),
                                 ("build cả ba bản đi", "icycups-mcp"), ("rồi đo FPS luôn đi", "icycups-test"),
                                 ("Merge vào main", "icycups-verify"),
                                 ("ok làm đi", None), ("<task-notification> test done", None)]:
            got = run_hook("skill_router", {"session_id": session, "prompt": prompt}).get("additionalContext", "")
            if (expected not in got) if expected else got:
                fail("skill_router.py", f"{prompt!r} should give {expected}, gave {got or 'nothing'}")
    finally:
        state.unlink(missing_ok=True)

    def write(rel, content=""):
        absolute = str(ROOT) + "\\" + rel if os.name == "nt" else str(ROOT / rel.replace("\\", "/"))
        return {"tool_name": "Write", "tool_input": {"file_path": absolute, "content": content}}

    for rel, content, expected in [
        ("Assets\\Scenes\\SampleScene.unity", "", "deny"),
        ("Library\\x.txt", "", "deny"),
        ("Packages\\manifest.json", "{}", "ask"),
        ("Assets\\Scripts\\Core\\A.cs", "using UnityEngine;", "deny"),
        ("Assets\\Scripts\\Core\\A.cs", "float speed;", "deny"),
        ("Assets\\Scripts\\Core\\A.cs", "// no float here\nint speed;", None),
        ("Assets\\Scripts\\View\\A.cs", "float t = Time.deltaTime;", None),
        ("Assets\\Scripts\\View\\A.cs", "var p = Input.mousePosition;", "deny"),
        ("Packages\\com.vinhnq.minikit\\Runtime\\Core\\A.cs", "int a;", None),
        ("Packages\\com.vinhnq.minikit\\Runtime\\Core\\A.cs", "using UnityEngine;", "deny"),
        ("Packages\\com.unity.ugui\\A.cs", "int a;", "deny"),
        ("Assets\\Plugins\\A.cs", "int a;", "deny"),
        ("docs\\hoi-dap.md", "text", None),
    ]:
        got = run_hook("guard", write(rel, content)).get("permissionDecision")
        if got != expected:
            fail("guard.py", f"{rel} with {content!r} should give {expected}, gave {got}")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    for check in (check_skills, check_docs, check_committed_text, check_hooks):
        try:
            check()
        except (OSError, ValueError, subprocess.SubprocessError) as error:
            fail(check.__name__, repr(error))
    print("\n".join(problems) if problems else "OK")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
