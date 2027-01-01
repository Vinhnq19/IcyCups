# MiniKit: guide for AI agents

Read this before planning a game that contains this package, and again at the start of each milestone.
Your job is to propose. The user decides.

## 1. Which modules?

Match the game's plan against this table. Say which modules to take, which to skip, and the line in the plan behind each choice. A module that is not needed is not copied into the project.

| Module | Take it when the plan has | Status |
|---|---|---|
| base (`com.vinhnq.minikit`) | always | Core; `Kit`, screens, tweens and save stores in Unity. No popups, settings or audio yet |
| `.economy` | coins, lives, or items the player owns | not written |
| `.levels` | an ordered list of levels, or features unlocked by level | not written |
| `.offers` | a shop, or a reward for skipping or watching something | not written |
| `.daily` | daily gifts or daily quests | not written |
| `.events` | milestone tracks, a season pass, simulated rivals, dated events | not written |
| `.ads` | real ads on Android or iOS | not written |

Never claim a module exists without looking in `Packages/`. Write a module only when a real game needs it now.

## 2. Wire by hand or use VContainer?

Hand wiring in one `GameRoot` is the default. Score these four signs:

| Sign | In the plan | In the code |
|---|---|---|
| Too much to wire | about 20 services or more, counting kit, modules and game | `GameRoot` over about 200 lines |
| Objects that live for one level | about 5 or more systems created and dropped per level | bugs from things not cleaned up on exit |
| Several scenes with their own services | a map, a battle and a lobby that are separate scenes | services passed by hand across scenes |
| Several programmers | two or more | merge conflicts in `GameRoot` |

- Quote the plan or give the measurement for every "yes". Write "unclear" when the plan does not say.
- Two or more "yes": propose VContainer, with what would change and what it costs.
- Fewer: keep hand wiring and say when to score again.
- The numbers are estimates. "It looks more professional" is not a sign.
- Never install VContainer or rewrite `GameRoot` without a clear yes.

Moving later is cheap because classes already take what they need through constructors. Only the wiring changes: `GameRoot` becomes a `LifetimeScope`, and `Init(...)` methods get `[Inject]`.

## 3. Report in this shape

Answer in the user's language.

```
Modules: take <...>; skip <...>
Wiring: <hand wiring | propose VContainer> (<n>/4 signs)
  Too much to wire      yes | no | unclear   <evidence>
  Lives for one level   yes | no | unclear   <evidence>
  Several scenes        yes | no | unclear   <evidence>
  Several programmers   yes | no | unclear   <evidence>
Score again: <when>
```

## 4. Rules when writing code with MiniKit

- Do not add a `Services` locator, an `EventBus` or singletons, even if another guide suggests them. Events belong to the class that raises them.
- One update: `GameRoot.Update` calls `Kit.Tick`. A service that needs time gets a `Tick(float)` there, not its own `Update` or a coroutine.
- Only `GameRoot` holds the whole kit. Every other class receives the interfaces it uses.
- To see frame rate and garbage on a device, open the debug panel (`?debug`, three fingers for a second, or F1). `Kit` asks phones for the rate in `KitConfig`; without that they usually run at 30.
- MiniKit never names anything from a game and never references a game assembly.
- `Runtime/Core` and the modules stay free of `UnityEngine`.
- Time comes from `IClock`, storage from `ISaveStore`. A save section has one owner, a unique key and a version; changing its data class means a new version and an upgrade step.
- Show the player `ISave.Status` whenever it is not `Working`: saving is failing, off, or stopped because another browser tab saved.
- Save data classes hold only what `JsonUtility` can write: no dictionaries, no properties.

Tests outside Unity: `dotnet test "Packages/com.vinhnq.minikit/Tests/Dotnet~/MiniKit.Core.Tests.csproj"`, and for the web page code `node --test "Packages/com.vinhnq.minikit/Tests/Web~/hide.test.js"`
