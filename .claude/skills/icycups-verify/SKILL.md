---
name: icycups-verify
description: Prove a change works before calling it done. Use before saying something is finished, before a commit, push or pull request, and when the user asks "xong chưa" or "kiểm tra lại".
---
# Verify

A claim needs output from a command or tool run in this turn, after the last edit. Earlier runs and "it should work" do not count.

| Changed | Minimum evidence |
|---|---|
| Any C# | 0 compile errors, no new console errors |
| Core or Meta | the related tests, then the whole EditMode suite |
| MiniKit | `dotnet test` on its project, then the EditMode suite |
| Level data | saved solutions still win, capacity adds up |
| Scene, prefab, UI | opened in the Editor, screenshot of Play mode |
| Performance | numbers before and after, with machine, browser and date in `docs/benchmark.md` |
| `.claude/` | `python .claude/tools/check_kit.py` prints `OK` |

How to run them is in `icycups-mcp`. Also read `git diff` once for leftovers and files that do not belong.

Report in Vietnamese in exactly two groups:

```
Đã verify: <việc> — <lệnh hoặc công cụ> → <kết quả>
Chưa verify: <việc> — <vì sao> — <cách m tự thử>
```

- Android phone, web build, real FPS, sound and how it feels to play stay under `Chưa verify` until someone tried them. You cannot hear sound.
- A failed or empty test run is reported as failed. Never turn it into a pass by loosening the test.
