# Icy Cups

A colour-sorting puzzle about shaved ice: tap cups, they ride a belt and catch grains falling from a picture. A portfolio project for a Unity Developer job, aimed at itch.io (web) and Android.

Reply in Vietnamese, short and plain. Code, identifiers, file names and code comments are in English.

## Memory

The session brief gives the index and your latest log entry. Open a file only when the task needs it.

- `.claude/memory/INDEX.md` lists every memory file.
- `.claude/memory/knowledge.md` holds decisions and traps.
- `.claude/memory/project-overview.md` holds scope and the map of `docs/`.
- `DOC-TRUOC.md` holds the user's current status and rules that must be kept.

## Stack and folders

Unity 6000.3.15f1 LTS, URP 17.3, Input System only, uGUI with TextMeshPro, Test Framework. One developer.

| Folder | Holds |
|---|---|
| `Assets/Scripts/{Core,Meta,View,Tools}` | Code, one assembly each. Meta does not exist yet |
| `Packages/com.vinhnq.minikit*` | MiniKit, the user's own framework shared between games. Read `Packages/com.vinhnq.minikit/AI.md` before planning and at the start of a milestone |
| `Assets/Tests` | Tests of Icy Cups itself. MiniKit keeps its own in `Tests/` |
| `Assets/Levels`, `Assets/Localization` | Exported level data and text |
| `Assets/Art` | 50 pictures and UI images |
| `docs` | Design, plans, answers to the user's questions |

Core is plain C# on integers, with no UnityEngine, so replays match on every platform. Details load from `.claude/rules/` when you touch matching files.

## Skills

| Phase | Skill |
|---|---|
| Start or resume | `icycups-context` |
| Bigger work, where code goes | `icycups-plan`, `icycups-architecture` |
| Write code | `icycups-implement`, `icycups-mcp` |
| Prove it | `icycups-test`, `icycups-verify` |
| Bugs, saving knowledge | `icycups-debug`, `icycups-memory` |
| User says "dream" or "mơ đi" | `icycups-dream` |

Subagents: `icycups-explorer` for broad searches, `icycups-reviewer` before a merge.

## Git

- Work on `feat/<slug>`, `fix/<slug>` or `chore/<slug>`. Never commit straight to `main`.
- Pull before editing. Stage only the files of the task, together with their `.meta`.
- Commit, push and open pull requests only when the user asks. No AI attribution. No force push.
- When the user asks to merge: push the branch, `git merge --ff-only` into `main` on this machine, push `main`, then compare the local and remote commit.

## Working rules

- Nothing is "done" without output from this turn. Report `Đã verify` and `Chưa verify` separately.
- The user is learning: explain what was built, why, and what was dropped.
- Vague request: look in the docs and code first, then ask at most 3 questions, each with a recommendation.
- Object once, with evidence, to floats or engine calls in Core, a loosened test, content copied from Sand Loop, an unmeasured number for the CV, or a feature that serves none of the four goals in section 2 of the plan. Then do what the user decides.
- When the user asks a question about the project, add it with a short answer to `docs/hoi-dap.md`.
- Ask before adding a package, changing the Editor version or deleting assets.
- Save tokens: `/clear` when the topic changes, grep then read about 40 lines, never open `Library/`, `Logs/`, `Temp/`, `Build/`, the `.csproj` files in the root, scenes or prefabs as text.

## End of a session

Add 3 to 6 lines to the top of `.claude/memory/log/<git-user>.md` in the format from `icycups-memory`.

End every reply with one line: `Skills: <skills loaded>` or `Skills: none`.
