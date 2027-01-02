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
| `IcyCups.Core` | `Assets/Scripts/Core` | nothing, not even MiniKit, `noEngineReferences: true` | IceGrid, CupBoard, Belt, Obstacles, GameSession, Rng, Replay |
| `IcyCups.Meta` | `Assets/Scripts/Meta` | Core, `MiniKit.Core`, pure MiniKit modules; `noEngineReferences: true` | reward per difficulty, orders, rivals, IGameLog |
| `IcyCups.View` | `Assets/Scripts/View` | Core, Meta, all of MiniKit | grains, cups, belt, HUD, panels, effects, `GameRoot` |
| `IcyCups.Tools` | `Assets/Scripts/Tools` (Editor only) | all | picture import, level editor, bots, difficulty report |
| `IcyCups.Tests` | `Assets/Tests/EditMode` (Editor only) | Core, Meta, MiniKit | rules, replays, level data, text table |
| `IcyCups.PlayTests` | `Assets/Tests/PlayMode` | none of the game, only the scene | the real scene from the player's side |
| `MiniKit.Core` | `Packages/com.vinhnq.minikit/Runtime/Core` | nothing, `noEngineReferences: true` | save, file store, text, clock, random, state machine, screen order, easing; settings and popup order come in step K3 |
| `MiniKit.Unity` | `Packages/com.vinhnq.minikit/Runtime/Unity` | `MiniKit.Core`, later uGUI, TextMeshPro, Input System | `Kit`, `Tweens`, screens, web storage, `LeaveWatcher`, `DebugPanel`; popups come in K3, audio in K4 |
| `MiniKit.<Module>` | `Packages/com.vinhnq.minikit.<module>` | `MiniKit.Core`; Offers, Daily and Events also Economy; `noEngineReferences: true` | Economy, Levels, Offers, Daily, Events, Ads |

MiniKit design: `docs/thiet-ke-bo-khung.md`. `MiniKit.Core` and part of `MiniKit.Unity` exist so far; of the game, `IcyCups.Core` with the grain grid only, `IcyCups.View` with trial screens and the grid, and `IcyCups.Tools`. Icy Cups does not use the Ads module.

- Only `GameRoot` holds the `Kit` object. Every other class receives just the interfaces it needs.
- MiniKit never mentions ice, cups or belts, and never references an `IcyCups.*` assembly. Modules take their numbers from the game.
- Data flows one way. A tap becomes `PlayerCommand(tick, cell)`, `GameSession.Step()` applies it, View reads the grid and the event list. View never changes rules or state.
- Core runs at 60 fixed ticks per second on integers only. No `float`, `System.Random`, wall clock, or iteration over unordered collections: the same seed and commands must give the same state hash on web, Android and desktop.
- Events are structs in a reused array. No global event bus, no service locator, no DI container: `GameRoot` wires everything in one readable file. At the start of a milestone score the four signs in `Packages/com.vinhnq.minikit/AI.md`; with two or more, propose VContainer and let the user decide.
- Slow or disabled effects must not change a game's result.
- `GameSession` is a state machine (Waiting, Playing, Stuck, Won, Lost). No scattered flags.
- Rewards, storage and time go through MiniKit's `IRewardGate`, `ISaveStore` and `IClock`; the balance log goes through `IGameLog` in Meta. Icy Cups uses `SkipGate`, never real ads.
- Save files carry a version number and an upgrade step.
