---
paths:
  - "Assets/Tests/**"
  - "Assets/Scripts/Core/**"
  - "Assets/Scripts/Meta/**"
---
# Tests

- Every rule change in Core or Meta ships with a test that fails without it.
- Invariants that must always have tests: grains in the picture plus grains in cups stay equal to the start total; the same replay gives the same state hash; every saved solution in `Assets/Levels/levels.json` still wins; a skipped ad rewards once however fast it is tapped.
- An optimization counts only when it gives exactly the results of the unoptimized version on the same recorded games.
- Fix the seed in every test. No `Thread.Sleep`, wall clock or `Random` without a seed; time comes from a fake `IClock`.
- EditMode assembly: `includePlatforms: ["Editor"]`, `defineConstraints: ["UNITY_INCLUDE_TESTS"]`.
- A fake `MonoBehaviour` must live in a non-Editor test support assembly, otherwise `AddComponent` fails with "is an editor script".
- Core tests should also run with `dotnet test`. Trap: `.gitignore` ignores `*.csproj`, so that project file needs its own `!` exception or it is never committed.
- Never delete, skip or loosen a failing test to get a green run.
