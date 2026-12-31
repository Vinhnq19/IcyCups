---
name: icycups-architecture
description: Decide where Icy Cups code belongs and keep the assembly boundaries intact. Use when adding a class, an asmdef, an event or an interface, or when asking which layer owns something ("đặt ở đâu", "kiến trúc", "tách khối").
---
# Architecture

Read `.claude/rules/architecture.md` first. It holds the assembly table and the hard limits.

## Where does it go?

| Question | Yes |
|---|---|
| Does it change who wins, or what a replay produces? | Core |
| Does it concern coins, lives, rewards or progress between games? | Meta |
| Would a game without ice and cups need it too? | MiniKit, base or module (`docs/thiet-ke-bo-khung.md`) |
| Does it reach outside: storage, rewards, clock? | MiniKit's interface, chosen in `GameRoot` |
| Does the player see, hear or feel it? | View |
| Does only the developer use it? | Tools |

## Adding something

1. Name the state it owns and the single place that changes it.
2. For a new player action, add a `PlayerCommand` so replays record it.
3. For something View must react to, add an event struct. View must not poll Core for a change it could be told about.
4. Create the asmdef with only the references in the table. Core keeps `"noEngineReferences": true`.
5. Wire it in `GameRoot`.

Stop and ask the user before adding a package, a DI container, an event bus or a new assembly: the plan rejected or omitted those on purpose. To propose VContainer, score the four signs in `Packages/com.vinhnq.minikit/AI.md` first and quote the evidence.
