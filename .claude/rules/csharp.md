---
paths:
  - "Assets/**/*.cs"
---
# C#

- Identifiers and comments in English. A comment says why, never what.
- One public type per file, file name equals type name, namespace equals assembly name (`IcyCups.Core`).
- `PascalCase` for types, methods and properties, `camelCase` for locals and parameters, `_camelCase` for private fields.
- `[SerializeField] private` instead of public fields. Renaming a serialized field needs `[FormerlySerializedAs]`.
- No allocation per frame or per tick during play: no LINQ, closures, string building or `new` collections in `Update` or `Step`.
- Name things with the game's words from `docs/thiet-ke-da-bao.md`: grain, cup, belt, tray, flavour, thaw. One word per idea.
- Events are past tense (`CupFilled`), booleans read as a question (`IsBlocked`).
- Tuning numbers live in one named config with the unit in the name (`trayGapCells`, `launchTicks`). Fixed-point values carry their scale (`positionX256`).
- Add an interface or a base class only when a second implementation or a test needs it.
- Cache component lookups. No `Find*` calls in play; `GameRoot` or the Inspector wires references.
- Input System only; the old `UnityEngine.Input` is off.
- UI is uGUI with TextMeshPro. Shaders are handwritten HLSL, not Shader Graph.
- User-facing text comes from the localization table, English default and Vietnamese optional. Never hardcode it.
- Unity 6000.3.15f1, URP 17.3. Check an unfamiliar API against the installed package source in `Library/PackageCache` before using it.
