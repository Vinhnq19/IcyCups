---
name: icycups-debug
description: Find the root cause of an Icy Cups bug before changing code. Use for errors, crashes, wrong behaviour, failing tests or replays that no longer match ("lỗi", "bug", "không chạy", "bị sai").
---
# Debug

1. **Reproduce.** Get the exact steps, seed, level and message. For Core, turn it into a replay or a failing test.
2. **Read** the first error in the console, not the last. Check what changed with `git diff` and `git log`.
3. **Narrow.** Halve the search: is the Core state wrong, or only the picture of it? For a replay mismatch, compare the state hash tick by tick and look at the first difference.
4. **State the cause in one sentence** with its evidence: "X happens because Y, seen in Z". No sentence, no fix.
5. **Fix the cause** with the smallest change and keep the test.
6. Run `icycups-verify`.

Stop after 2 failed fixes. Undo them, say what was ruled out, and gather new evidence or ask.

Usual suspects:
- replay mismatch: a float, unordered iteration, the clock, or View writing to Core;
- "is an editor script": a fake `MonoBehaviour` inside an Editor-only test assembly;
- missing reference after a move: the `.meta` file stayed behind;
- input does nothing: old `UnityEngine.Input` or a disabled action map.
