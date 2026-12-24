# Handoff

**Updated:** 2026-12-24, afternoon. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled found the finished game "really good, but the design can get way better" and ordered a new look: **Midnight Rain** (the order and the target pictures are private, in `builds/next-level/`). It is being built on the branch `midnight-rain`, part by part, each part judged against Khaled's target pictures.

## State
- **The new look works in the game and in the web build.** Real materials on every surface (24 layers, one shader), a wet night with puddles and rain, mist, lanterns, the golden beam over the bus and its reflection in every wet street. How it is made: `docs/tech-spec.md`, "How the look is made". The art bible is rewritten.
- **The new rabbit is in:** one skinned mesh on a skeleton, steps with planted feet, a softer and lower jump, idle acts. It is a stand-in until Khaled's Tripo model arrives (`tools/blender/models/toys.py`, same bone names).
- **The village is rebuilt in the new look:** nine different houses, lantern posts, shadow plays in the windows, the old rope bridge in the forest.
- **Nothing dissolves into dots any more:** what covers the rabbit stays whole, and the rabbit shows through as a pale outline.
- **Web build:** 52.7 MB, 280 pictures per second, 77 with the processor four times slower (measured before the houses and lanterns: measure again).
- Khaled's downloads are in `new-assets/` (not in Git). `tools/blender/adopt.py` can turn them into our material system. None is used in the game yet.

## Not done yet
- The giant (it must be alive), the follower (the dark twin), the bus, the ending film and end card, menus and display, the logo that wobbles, sound for the rain.
- The other four places only have the new materials and weather so far. Each needs its own pass.
- The fast way over the roofs does not work with the lower jump: measure it again.
- Critic rounds, a new web build, devlog, website, store page, `docs/tripo-list.md`.
- `docs/game-design.md` still has the old jump numbers and colors.

## Checked
- `node tools/check.mjs game` passes, all 43 rule tests pass.
- The virtual player finishes the village carefully (0 catches), on the safe way and through the forest.
- A foot that carries the rabbit slides at most 0.23 m/s at full speed (6 m/s): `Player.Run("toy run")`.

## Open for Khaled
- Tripo models: rabbit, giant, bus, follower, moon clock tower (list with prompts: `docs/tripo-list.md`, still to be written).
- Everything only a person can judge: fun, sound, an ordinary laptop, a gamepad, Arabic and Chinese readers.

## Next step
The giant, then the follower, then bus and ending, then the menus. After each part: check, commit, push `midnight-rain`.
