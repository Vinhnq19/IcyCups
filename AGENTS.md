# Icy Cups: instructions for every agent

The project's rules live in `.claude/`. This file only points there.

1. At the start of a session read `.claude/CLAUDE.md`, then `.claude/memory/INDEX.md`, then the top entry of `.claude/memory/log/<git-user>.md` (`git config user.name`, lowercase, spaces become `-`).
2. Before editing, read the files in `.claude/rules/` whose `paths:` match, and the matching `.claude/skills/icycups-*/SKILL.md`. Hooks may not run in your tool, so follow the limits in `.claude/hooks/guard.py` yourself.
3. Work on a feature or fix branch, never on `main`. Stage only the files of the task.
4. Verify as `icycups-verify` describes before saying something is done or committing.
5. Log the session as `icycups-memory` describes.
6. Keep personal and global skills on your machine. Never copy them into this repo.
7. When the user says `dream` or `mơ đi`, follow `.claude/skills/icycups-dream/SKILL.md`.
