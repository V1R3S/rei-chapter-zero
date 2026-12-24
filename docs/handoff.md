# Handoff

**Updated:** 2026-12-24, late evening. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled ordered a new look, **Midnight Rain** (the order and the target pictures are private, in `builds/next-level/`). It is built on the branch `midnight-rain`. Khaled now judges pictures and says what is wrong: his word overrides every critic. The look comes first, place by place beside its target picture, also what stands where.

## State
- **Look:** a rainy teal night from 24 real materials, wet ground with lamp streaks, low fog banks you see drift, lighter rain, dark clouds with volume in the gorge, a golden beam over the bus.
- **Models of other makers** are in the game with their own painted pictures and our weather on top (`tools/blender/foreign.py`, `foreign_list.py`, `World.shader` `_Textured`): well, cave mushrooms, crystals, mine cart, pines, spruces, a dead tree, boulders. All CC BY 4.0, credited in `LICENSE-ASSETS.md`, README, `docs/asset-log.csv`, the credits in the game and `submission/credits-to-paste.md`.
- **Rabbit:** rebuilt after "it looks like a snowman": beige hessian weave, thick hanging ears, big button eyes. Still a stand-in for the Tripo model (`docs/tripo-list.md`).
- **Title:** logo in the middle that wobbles like in the README, a lit start board, settings (with how fine the picture is), credits with the AI disclosure in three languages, "Team Rei" with the seal.
- **Website and logo files** are in the new colors: dark teal night, ivory, gold.
- **Builds:** the Windows download build is the main one (`builds/windows/`, starts on the same picture settings as the web build), the web build stays.

## Not done yet
- Khaled has not answered the two picture sets (`builds/next-level/progress/set-1`, `set-2`): fog amount, rain, rabbit, eyes, clouds, credits wording.
- Downloaded but not in the game: market stalls and cart, the medieval house, the phone box, an oak, cliffs. Houses, trees with a swing, bus and giant are still our own shapes.
- No fresh hunter for cheap-looking things has run. Places are not yet moved closer to the layout of their target pictures.
- New complaints of Khaled from two screenshots, not started: tree trunks carry the plank material and crowns are flat cones; the warm air that lifts you must look like a storm updraft; the ruin in the gorge has untextured parts; rain rings lie on grass; white dots float in the air. He wants a sweep of the whole map from the player's camera, judged by fresh agents for glitches only. The details are in the private notes (`builds/next-level/progress/NOTES.md`).
- The itch.io pictures (`media/itch/`), the banner and the share picture still show the violet look. Khaled changes the itch.io page himself from a step list that is not written yet.
- The other documents are not all carried over (game design, tech spec, map, steps, skills). Devlog 008 is not written.
- `AGENTS.md` and `CLAUDE.md` still say "Web target" and "paper-and-ink look" for the site: Khaled changes rules files himself.

## Checked
- `node tools/check.mjs game` passes. The virtual player finished the whole game after the new models went in.
- The Windows build starts and ran half a minute on Direct3D 12 with no error in its log. **Nobody has looked at it or measured its speed.**
- The web build was last built and measured before this second phase (56.2 MB, 61 to 69 pictures per second with the processor four times slower). The new fog costs more: **measure again**.

## Open for Khaled
- Look at the picture sets and answer. Play the Windows build: `builds/windows/DontLookAway.exe`.
- Paste the credits from `submission/credits-to-paste.md` where Claude cannot reach.
- Tripo models, the rabbit first.

## Next step
Khaled's answers first. Then: look at the Windows build and measure both builds, the market pack and the house into the village beside target 01 and 02, the hunter, the itch pictures with a step list, and every document.
