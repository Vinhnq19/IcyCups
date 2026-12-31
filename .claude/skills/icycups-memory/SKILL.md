---
name: icycups-memory
description: Save decisions, traps and session logs to the project's memory. Use when a decision is settled, when the user says "ghi nhớ" or "lưu lại quyết định", and at the end of a working session.
---
# Memory

| What | Where |
|---|---|
| Decision with a reason, or a trap that cost time | `.claude/memory/knowledge.md` |
| Scope, milestone, doc map | `.claude/memory/project-overview.md` |
| Work in progress | `.claude/memory/plans/` |
| What this session did | `.claude/memory/log/<git-user>.md` |
| Paths and habits of this machine | `.claude/memory/local/notes.md` (ignored by git) |
| The user's question about the project, with a short answer | `docs/hoi-dap.md` |

## Session log

Newest on top, 3 to 6 lines, at most 15 entries, in Vietnamese. Edit only your own user's file.

```markdown
## YYYY-MM-DD · <nhánh>
- Đã làm: ...
- Verify: ... / chưa verify: ...
- Tiếp theo: ...
- Vướng: ...
```

## Knowledge entry

```markdown
### <Tên ngắn>
- Luật: ...
- Vì sao: ...
- Nếu vi phạm: ...
- Nguồn: <ngày, file hoặc câu của người dùng>
- Phạm vi: ...
```

- Keep a line only if a fresh session would decide worse without it. No file lists, nothing `git log` already says, nothing copied from `docs/`: link to it.
- Strike out a replaced decision, do not erase it: `~~old~~ -> new (date, why)`.
- Update `INDEX.md` when a file is added, removed or changes purpose.
- Never store secrets, tokens or personal data.
