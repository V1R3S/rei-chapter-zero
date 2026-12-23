# Handoff

**Updated:** 2026-12-24. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Gate 2, grey-box: find out with plain cubes if the game is fun. **The whole game stands in cubes, from the title to “Play again”.** Now people have to play it: first Khaled, then five strangers.

## State
- The game is called **Don't Look Away**. Rei is the team.
- `game/Assets/_Rei/Scenes/Game.unity`: title, opening, five places with four gates, the light with all its states, the thing that follows you, the feather, the bus, the ending, the end screen, pause. Planned in `docs/map.md` and `docs/game-design.md`, built by `tools/world/` (how: `docs/tech-spec.md`, “Folders and scenes”).
- Building a place again throws away changes made by hand in it. After every build: `Map.Rules()`, then `Map.Links()`.
- The six story answers in `docs/pitch.md` are proposals. Gate 3 cannot start before Khaled answers them.
- Khaled wants the places as rich as possible, without a limit on models, and brings them. Claude builds simple ones in Blender: `docs/assets-wanted.md`. Pictures in `art/references/` are only on Khaled’s computer. They must never be committed.

## Last session
- Built: the light, the follower, high grass, gorge, cave, road, bus and ending, the gates, menus with Khaled’s logo, key hints, placeholder sounds.
- Found by playing and fixed: the light jumped at you in the open, the same spot caught you again and again, a catch in the grass threw you back to the start of the place, a closing gate could lock you out, the camera stood inside walls.
- The village is drawn with 396 orders instead of 1669.

## Checked
- 37 Edit Mode tests. `Map.Logic()` and `Map.Links()` are good for all places, `Map.Check()` for the village.
- A virtual player finishes the whole game in about 2:35, also a second time after “Play again”. A clumsy one who never looks gets through every place too.
- Web build of 2026-12-24: 14.5 MB, starts and plays in a browser without errors. 280 pictures per second on a strong computer, about 100 with the processor made four times slower.
- **The mouse in the browser is waiting for Khaled:** the game asks for it on the first click, but the two test browsers never give it away.
- **Only a person can check:** if it is fun, the sounds by ear, an ordinary laptop, a real gamepad, French and Arabic keyboards.

## Open
- Nothing since commit a211da4 is committed, except the website. Khaled decides.
- **For Khaled:** the texts use Unity’s default font. A better one is a download and needs a yes.
- Not built: looking around with the right stick of a gamepad, music, other languages than English, camera shake and the switches for it.
- Not played by the virtual player: the shortcut through the wagons, the fast glide of the gorge.
- Small leftovers: `tree` and `tree2` are swapped in `tools/world/Kit.cs` (harmless), `tools/level-check/` tests the old valley and can go, and `TODO-FILL` stands in `docs/asset-log.csv` and on the website.

## Next step
Khaled plays the web build once from start to end (`node tools/serve-web-build.mjs`), then five people with `docs/playtests/cubes-five-people.md`.
