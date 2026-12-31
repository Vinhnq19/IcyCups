---
paths:
  - ".claude/**"
  - "AGENTS.md"
  - ".mcp.json"
---
# Editing this kit

- Run `python .claude/tools/check_kit.py` after any change. It must print `OK`.
- No machine paths in committed files. They go to `.claude/memory/local/` or `CLAUDE.local.md`, both ignored by git.
- Do not copy personal or global skills into this repo.
- Put a rule in the narrowest place that works: a path-scoped rule before `CLAUDE.md`, a hook only for something that keeps being broken.
- Changing `guard.py` or `skill_router.py` means adding a case to `check_kit.py`.
- Write MCP tools with their full name, for example `mcp__UnityMCP__read_console`.
