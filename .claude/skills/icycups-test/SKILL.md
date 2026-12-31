---
name: icycups-test
description: Write and run automated tests for Icy Cups. Use for Core and Meta rules, replays, level data, economy and benchmarks ("viết test", "kiểm thử", "bản ghi", "benchmark").
---
# Test

Constraints and required invariants are in `.claude/rules/tests.md`.

## Choose the kind

- **Rule test:** a tiny grid built in the test, one command, check state and events.
- **Property test:** many random games from fixed seeds, check that grains are conserved and nothing goes out of range. Print the seed on failure.
- **Replay test:** play a recorded game, compare the final state hash.
- **Level test:** loop over `levels.json`, one test case per level.
- **PlayMode test:** only for what needs the engine, such as wiring in `GameRoot`.

## Write it

1. Name it `Method_Situation_Result`, for example `Step_BeltFullAndNoCatchForOneLap_Loses`.
2. Watch it fail for the right reason before making it pass.
3. For a bug, the first test reproduces the bug.
4. Compare the C# core with the prototype through the saved solutions, not by eye.

## Benchmark

Warm up, run enough ticks to take over a second, report the median, and record the worst case (largest collapse) separately. Editor numbers are not web numbers: say which one it is.

Running tests: see `icycups-mcp`. Reporting: see `icycups-verify`.
