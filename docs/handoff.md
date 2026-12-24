# Handoff

**Updated:** 2026-12-24, about noon. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
The night is over: the whole game stands in its real look and with its sounds, from the title to "Play again". Now Khaled plays it, listens to it and decides what stays. Then people who have never seen it play it.

## State
- **There are no grey cubes any more.** All five places, the hero, the giant, the follower, the bus, the ending and the menus have their real look. More than 320 models of our own from Blender scripts, the rest is computed from the blocks (`docs/tech-spec.md`, "How the look is made").
- **Sounds and music are in:** 122 files, 73 sounds, cut from 56 CC0 recordings that Khaled chose. How it works: `docs/tech-spec.md`, "Sound". The music has its own slider.
- `tools/world/all.sh` builds everything again in two minutes. Changes made by hand in the scene are lost.
- Target for the look: `art/concept/key-image.png`, a picture from the game. What Khaled likes: `docs/khaled-taste.md`.
- Texts in English, Arabic and Simplified Chinese. The last two need a native reader.
- **Where the work happened:** in `builds/night`, a full copy of the project with its own Unity window, because the window on the main folder froze (a test helper was called without `await`, the helper adds it now). Everything was pushed from the copy, and since 2026-12-24 the main folder has the same state. Work in the main folder again. `builds/night` is no longer needed once Unity has opened the main folder without a problem.
- **Critics:** three rounds for the village, three for high grass and gorge, four for cave, road and ending, one for the menus. Every serious finding was fixed. Then Khaled asked to finish: the fourth round for high grass and gorge and the two rounds over the whole game were not done.
- Decisions of this night are in `docs/decisions.md`, marked "Decided by Claude overnight, Khaled can change it".

## Checked
- `Map.Links()` and `Map.Logic()` are good for all five places, and all 43 rule tests pass.
- The virtual player finishes every place carefully (0 catches) and clumsily, and the whole game from the first street to the end screen (2:28 with 8 lights). On the way over the wagons the careful one is still caught once.
- The shortcut over the wagons, the fast glide in the gorge, the small pillar in the cave and the way through the forest all work.
- **The web build:** 39.1 MB, 280 pictures per second on a strong computer, 94 with the processor four times slower. No errors.
- **The sounds in the browser:** silent before the first click, no loop has a hole, left and right are right, the pause is silent and everything goes on at the same spot. All by script, nobody has listened.
- The menus were looked at in all three languages.

## Open
- **Only a person can check:** if it is fun, the sounds (`docs/playtests/listening.md`), the mouse in the browser, an ordinary laptop, a real gamepad, French and Arabic keyboards.
- **For Khaled:** Tripo models (the jam wants to see them, none is used yet), readers for Arabic and Chinese, players (`docs/playtests/five-people.md`).
- `TODO-FILL` stands in `docs/asset-log.csv`, the store page text and on the website.
- "Click to start" does not answer when the mouse is over it.

## Next step
Khaled plays the web build once with headphones and writes down what feels wrong. Then five people who do not know the game. Fix the weakest thing they find, not the longest list.
