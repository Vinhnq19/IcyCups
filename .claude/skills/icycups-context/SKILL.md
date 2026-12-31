---
name: icycups-context
description: Load just enough context before working on Icy Cups. Use at the start of a task, when resuming work, or when the user asks where the project stands ("đang ở đâu", "làm đến đâu rồi", "làm tiếp").
---
# Context

1. The session brief already holds the memory index and the latest log entry. Open only the memory rows that match the task.
2. For project state read `DOC-TRUOC.md`. For rules, levels or architecture open the one doc listed in `.claude/memory/project-overview.md`, at the section you need.
3. Run `git status --short` and `git log --oneline -10`. Uncommitted files you did not make belong to the user or to another session: leave them alone.
4. Grep for existing code before proposing new code. Reuse what is there.
5. Where a doc and the code disagree, trust the code and say so.

Finish with one or two sentences: what exists, what the task touches, what is unclear. Skip this for a one-line question.
