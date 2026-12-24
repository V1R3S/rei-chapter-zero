# Handoff

**Updated:** 2026-12-24, in the night. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled asked Claude to work through the night, past the current gate, until the whole game looks and feels finished: from the title to "Play again", tested in a web build. Khaled decides in the morning what stays.

## State
- **There are no grey cubes any more.** All five places, the hero, the giant, the follower, the bus, the ending and the menus have their real look. More than 320 models of our own from Blender scripts, the rest is computed from the blocks (`docs/tech-spec.md`, "How the look is made").
- `tools/world/all.sh` builds everything again in one minute. Changes made by hand in the scene are lost.
- Target for the look: `art/concept/key-image.png`, a picture from the game. What Khaled likes: `docs/khaled-taste.md`.
- Texts in English, Arabic and Simplified Chinese. The last two need a native reader.
- **Where the work happens tonight:** in `builds/night`, a full copy of the project with its own Unity window. The window on the main folder froze (a test helper was called without `await`, the helper adds it now). Everything is pushed from the copy, so the main folder only has to be brought to the pushed state.
- **Critics so far:** three for the village, three for high grass and gorge, four for cave, road and ending, one for the menus. All serious findings so far are fixed. The newest fixes: the follower has a body only while you look at it (otherwise footprints and a darker edge of the picture), the hero leaps into the bus and its door shuts, the last red light comes after you, the camera looks out of thick rock when a wall is behind you, luggage beside the bus, a hint that comes back when something caught you from behind, a camera that moves before a wall is in the way, rock without slivers, the people in the windows of the bus and a last picture with all eight houses.
- Decisions of this night are in `docs/decisions.md`, marked "Decided by Claude overnight, Khaled can change it".

## Checked
- `Map.Links()` and `Map.Logic()` are good for all five places.
- The virtual player finishes every place carefully (0 catches) and clumsily, and the ending. On the way over the wagons the careful one is still caught once.
- New: the shortcut over the wagons, the fast glide in the gorge, the small pillar in the cave and the way through the forest all work.
- The menus were looked at in all three languages.

## Open
- Still to do tonight: see the list in `docs/plan.md`.
- **Only a person can check:** if it is fun, the sounds, the mouse in the browser, an ordinary laptop, a real gamepad, French and Arabic keyboards.
- **For Khaled:** sounds and music, Tripo models (the jam wants to see them, none is used yet), readers for Arabic and Chinese, players.
- `TODO-FILL` stands in `docs/asset-log.csv` and on the website.

## Next step
Critic loop for each place: a fresh critic plays it, then fix and prove. Next: a fourth critic for high grass and gorge, then fresh critics for the whole game until two in a row find nothing serious. Then a full web build and the measurements in `docs/tech-spec.md`.
