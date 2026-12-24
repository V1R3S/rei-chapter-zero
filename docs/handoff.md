# Handoff

**Updated:** 2026-12-24, evening. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled found the finished game "really good, but the design can get way better" and ordered a new look: **Midnight Rain** (the order and the target pictures are private, in `builds/next-level/`). It is built on the branch `midnight-rain`. Every part of the order has a first version in the game. The look does not reach the target pictures yet.

## State
- **Look:** a rainy teal night. One shader paints the world from 24 real materials, with wet ground, puddles, lamp streaks, mist and drifting dark banks, rain, a golden beam over the bus. How it is made: `docs/tech-spec.md`, "How the look is made".
- **Rabbit, twin, giant:** the rabbit has a skeleton, a run with weight, a softer jump (1.35 m) and twelve small acts when it stands or hides. What follows you is its dark twin in ten poses. The giant moves head, lids, shoulders and fingers. All three are stand-ins built by scripts.
- **All five places** have had their pass: houses, lanterns, shadow plays and the rope bridge in the village, dark grass and a red mill, fog banks and island lanterns in the gorge, a blue cave with amber lanterns, a wet road.
- **Menus, display, ending, sound:** menus of stitched cloth and wet boards, lanterns for the eight lights, a logo that swings, the drive out as a film in three pictures that can be skipped, rain and wet steps.
- **Models for Tripo:** `docs/tripo-list.md` has the eight models with prompts, sizes and bone names. No Tripo model is in the game.
- Khaled's downloads are in `new-assets/` (not in Git). None is used: all need a credit (CC BY), see `docs/decisions.md`.

## Not done yet
- **The look is not at the target.** Two fresh critics compared every place with its target picture. Second round, "professional" out of 10: village 6, high grass 5, gorge 4, road 4, cave 3, menus 5. Their lists are the next work: the beam of the giant in the air, objects that still look like boxes (trees, petrol station, bus inside, passengers), the cave walls close to the camera, more things on the market and the road, sliders without a filled part.
- The critics judged pictures. No critic has played it.
- Clock tower with the moon face, the market and the bus got new colors and materials, no new shapes.
- Nobody has listened to the new sounds. Nobody has tried it on an ordinary laptop, with a gamepad, or read the Arabic and the Chinese.

## Checked
- `node tools/check.mjs game` and `web` pass. The web build has 56.2 MB (limit 95). All 43 rule tests pass.
- In the browser on a strong computer: 280 pictures per second, 69 with the processor four times slower (measured in the village only, not in the other places). `Quality.cs` makes the picture coarser by itself when a computer is too slow.
- The virtual player finishes the whole game carefully from the first street to the bus (2:29.8, 8 lights, no catch), the fast way over the roofs (27.5 s) and the way through the forest. Camera: never closer than 5 m, the hero never leaves the picture.
- The rain lies 31 dB under the steps behind you where they sound (160 to 900 Hz): measured, not listened to.

## Open for Khaled
- Play it and say what is still wrong: `node tools/serve-web-build.mjs`, then http://localhost:8123 (or press Play in Unity).
- Make the Tripo models from `docs/tripo-list.md`, the rabbit first.
- Decide about the fonts (a finer type is proposed in the art bible) and about the models in `new-assets/`.
- Everything only a person can judge: fun, fear, sound.

## Next step
Work down the list of the second critic, the giant's beam and the cave first, then show the pictures to a new critic. After each part: check, commit, push `midnight-rain`.
