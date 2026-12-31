---
name: icycups-plan
description: Write a short executable plan before larger work on Icy Cups. Use for a milestone, a new system, a refactor, or a change touching three or more files ("lên kế hoạch", "làm mốc 1", "refactor").
---
# Plan

1. Read the matching milestone in `docs/ke-hoach-trien-khai.md` section 10 and its "Xong khi" column. That is the definition of done.
2. Load `icycups-architecture` when new types or assemblies appear. At the start of a milestone, score the VContainer signs in section 10 of `docs/thiet-ke-bo-khung.md` and say the result in one line.
3. For an unfamiliar feature, look at how open-source projects do it and check their licence. Learn the approach; do not paste their code.
4. Write `.claude/memory/plans/YYYY-MM-DD-<slug>.md` in Vietnamese:

```markdown
# <Tên việc>
Mục tiêu: <một câu, người chơi hoặc người đọc code thấy gì khác>
Xong khi: <điều kiện kiểm tra được>
Không làm: <phần để lại>

## Bước
1. <việc> — file: <đường dẫn> — kiểm tra: <lệnh hoặc bài test>
2. ...

## Rủi ro
- <điều có thể sai> — <cách biết sớm>
```

5. Each step must compile and be checkable on its own. Aim for 3 to 8 steps.
6. Add the plan to `INDEX.md`, show a short version to the user and wait for approval before coding.
7. When it ships, move lasting lessons to `knowledge.md`, delete the plan and its index row.
