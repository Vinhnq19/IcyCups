---
name: icycups-implement
description: Write Icy Cups code in small verified steps. Use when building or changing a feature, obstacle, booster, screen or effect ("viết code", "làm tiếp", "thêm booster").
---
# Implement

1. Work on a `feat/<slug>` or `fix/<slug>` branch, never on `main`.
2. Three files or more, or a new system: start from an approved plan (`icycups-plan`).
3. For game rules, read the exact rule in `docs/thiet-ke-da-bao.md` sections 3 to 5. The HTML prototype's `engine.js` is the reference behaviour for Core; its location is in `.claude/memory/local/notes.md` if this machine has it.
4. Loop, one step at a time:
   - write the failing test when the step touches Core or Meta (`icycups-test`);
   - make the smallest change that passes;
   - compile and fix to 0 errors before the next step.
5. Leave unrelated code alone. Mention what you noticed instead.
6. Finish with `icycups-verify`.

The user is learning from this project and will be asked about it in interviews. After a feature, explain in a few sentences how it runs, which file to read first and which alternative was dropped. When a milestone ends, write `docs/hoc/moc-N.md` as described in section 10 of the plan, with a section for every main part, shaders included. Then delete the temporary files you made, and list any other leftovers for the user to decide.
