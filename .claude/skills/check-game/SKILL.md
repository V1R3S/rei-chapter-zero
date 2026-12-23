---
name: check-game
description: Proves that the Unity project compiles, plays without errors and builds for the web, and lists the known Unity problems with their fixes. Use after any change under game/, before a commit or a gate, and when Unity, the Unity CLI or a web build misbehaves.
---

# Check the game

1. Pick the smallest check that covers the change. Run it from any folder:
   - Script, scene, prefab or setting changed: `node tools/check.mjs game`
   - Before a gate, or after a change to packages, project settings, shaders or the web template: `node tools/check.mjs web`. Run it in the background, because it takes about three minutes.
2. Open `builds/check/play.png`. The script knows that the game runs, not that the picture is right.
3. After a web build, run `node tools/serve-web-build.mjs`, open http://localhost:8123, play it and read the browser's console. Click the game first, because a browser only sends keys and plays sound after a click.
4. If something fails, find the cause, fix it and run the same check again. If a check fails for a reason that is not in the list below and can happen again, make `tools/check.mjs` catch it. If a script cannot catch it, add it to the list.

Edit Mode tests are in `game/Assets/_Rei/Tests`. Run them from `game/` in the open Editor: `unity command test run --mode editor --filter Rei.Tests --filter-type assembly`. Every game rule that works without a scene gets one.

## Known problems

| What you see | Cause and fix |
|---|---|
| "Unity is not open" | Run `unity open game` from the repo root, then wait until `unity command editor status` says `ready` |
| A command is not found | Names have groups: `editor.playmode start`, `script eval`, `console get`. Search with `unity command --query <word>` |
| `runInBackground` changed in the project settings | Someone set it by code outside Play mode. `editor.playmode start` already does it for the test and restores it |
| The build is accepted but never runs | Read its status, not the clock. The check gives up after a minute |
| `--options` is refused | It wants a JSON list: `'["DetailedBuildReport"]'` |
| `game/Data/` appears after a web build | Normal build leftovers. Git ignores the folder |
| `game/Assets/_Recovery` appears | Unity was not closed properly. Compare its scene with ours, then ask before deleting it |
| `python` is not found | It is not installed. Write scripts for Node |
| Something in the picture is missing, but it exists | The first picture after a change can be empty while shaders compile. Capture again |
