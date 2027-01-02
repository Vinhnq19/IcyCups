---
name: icycups-mcp
description: Operate the Unity Editor for Icy Cups through MCP for Unity, or compile and test in batch mode when the Editor is closed. Use for scenes, prefabs, console errors, running tests and screenshots.
---
# Unity Editor

## Editor open, MCP server running

The server is named `UnityMCP`. `.mcp.json` leaves it out: each machine registers it from **Window > MCP for Unity**. It needs the MCP for Unity package in the project and **Window > MCP for Unity > Start Server** in the Editor. If the `mcp__UnityMCP__*` tools are missing, say so and use batch mode. Installing the package is the user's decision.

After changing scripts:
1. `mcp__UnityMCP__refresh_unity` and wait until compiling ends;
2. `mcp__UnityMCP__read_console` for errors, 0 expected;
3. `mcp__UnityMCP__run_tests`, then `mcp__UnityMCP__get_test_job` until it finishes.

Scenes and prefabs:
- read the hierarchy in small pages, then change only the objects the task needs;
- save the scene, then read the object back to confirm;
- check references in the Inspector data after a move or rename;
- take a screenshot for anything visual.

Only one agent may drive the Editor at a time. Do not leave Play mode running.

## Editor closed

From the project root:

```powershell
powershell -ExecutionPolicy Bypass -File .claude/skills/icycups-mcp/scripts/unity-batch.ps1 -Mode compile
```

Modes are `compile`, `editmode`, `playmode`, `web`, `android`, `web-dev` and `android-dev`; the last four write to `Build/` and print file sizes. The `-dev` ones are Development builds that connect to the Profiler of an open Editor: use them to find what is slow, never for FPS numbers. To try a web build, start `web-build` or `web-build-dev` from `.claude/launch.json`. Every build has a debug panel: `?debug` on the web, three fingers for a second on a phone, F1 on a keyboard. For tests, `-Filter <name>` narrows the tests. The script finds the Editor named in `ProjectVersion.txt` through Unity Hub or `UNITY_EXE`, prints compile errors and failed tests, and exits with 0 only on success. Exit code 2 means the Editor is open. The first run imports the project and can take several minutes, so run it in the background.

`unity projects verify . --json` checks missing or duplicate `.meta` files and version drift without starting the Editor, on machines that have the Unity CLI.
