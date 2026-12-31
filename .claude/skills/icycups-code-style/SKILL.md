---
name: icycups-code-style
description: Naming, layout and readability of C# in Icy Cups. Use when writing or cleaning up scripts, or when the user asks about naming and clean code ("đặt tên", "clean code", "dọn code").
---
# Code style

The hard rules are in `.claude/rules/csharp.md`. This is how to apply them.

- Name things with the game's words from `docs/thiet-ke-da-bao.md`: grain, cup, belt, tray, flavour, thaw. One word per idea across the codebase.
- Methods say what they do (`TakeGrains`), booleans read as a question (`IsBlocked`), events are past tense (`CupFilled`).
- Order inside a type: constants, serialized fields, private fields, properties, Unity messages, public methods, private methods.
- Return early instead of nesting. Split a method when its parts need different names, not at a line count.
- Tuning numbers live in one named config, not inside the logic. Say the unit: `trayGapCells`, `launchTicks`.
- Fixed-point values carry their scale in the name, for example `positionX256`.
- Comment the reason for an odd choice, with the measurement or doc section behind it. Delete commented-out code.
- Add an interface or a base class when a second implementation or a test needs it.

```csharp
// Bottom-up, so a whole column drops in one tick when a cup takes the lowest grain.
for (int y = 0; y < Height; y++)
```
