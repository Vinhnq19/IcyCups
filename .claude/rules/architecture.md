---
paths:
  - "Assets/Scripts/**"
  - "Assets/Tests/**"
  - "**/*.asmdef"
---
# Architecture

Source: `docs/ke-hoach-trien-khai.md` section 3. Change the plan first if this has to change.

| Assembly | Folder | May reference | Holds |
|---|---|---|---|
| `DaBao.Core` | `Assets/Scripts/Core` | nothing, `noEngineReferences: true` | IceGrid, CupBoard, Belt, Obstacles, GameSession, Rng, Replay |
| `DaBao.Meta` | `Assets/Scripts/Meta` | Core, Services | Wallet, Lives, Boosters, Rewards, Progress |
| `DaBao.Services` | `Assets/Scripts/Services` | Core | IRewardGate, IStore, IClock, ISaveStore, IGameLog |
| `DaBao.View` | `Assets/Scripts/View` | Core, Meta, Services | grains, cups, belt, HUD, panels, audio, effects, `GameRoot` |
| `DaBao.Tools` | `Assets/Scripts/Tools` (Editor only) | all | picture import, level editor, bots, difficulty report |
| `DaBao.Tests` | `Assets/Tests/EditMode` (Editor only) | Core, Meta, Services | rules, replays, level data, economy |

The assembly list comes from the plan. The folders and the reference column were chosen with this kit; no code exists yet.

- Data flows one way. A tap becomes `PlayerCommand(tick, cell)`, `GameSession.Step()` applies it, View reads the grid and the event list. View never changes rules or state.
- Core runs at 60 fixed ticks per second on integers only. No `float`, `System.Random`, wall clock, or iteration over unordered collections: the same seed and commands must give the same state hash on web, Android and desktop.
- Events are structs in a reused array. No global event bus, no service locator, no DI container: `GameRoot` wires everything in one readable file.
- Slow or disabled effects must not change a game's result.
- `GameSession` is a state machine (Waiting, Playing, Stuck, Won, Lost). No scattered flags.
- Ads, storage, time and logging go through the interfaces in Services. The demo uses `SkipAdGate`.
- Save files carry a version number and an upgrade step.
