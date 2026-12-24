# Handoff

**Updated:** 2026-12-25, night. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled ordered a new look, **Midnight Rain** (the order and the target pictures are private, in `builds/next-level/`). It is built on the branch `midnight-rain`. **Late on 2026-12-24 Khaled played the whole game, recorded it and wrote 35 points. They come before every older list** (short in the last lines of `docs/decisions.md`, complete in the private `builds/next-level/problems/video-2026-12-24/KHALED.md`). His word overrides every critic. Most of them are built, see below. Khaled has not seen the result yet.

## Khaled's 35 points
**Built and played by the virtual player on 2026-12-25** (commits `a898d57` and `3e93e0d`): 1 to 12, 14, 17, 18, 20, 21, 27 to 31, 33 to 35, and a part of 32.
- **Lives, not lights saved** (3, 30): eight lanterns, hidden while you play, down for a few seconds when you lose one.
- **End card** (29, 31): time, up to three stars (under 2:00, under 3:00, arrived), best time, "Play again", "Back to the title", "Chapter Zero. More is coming." The sentence about the seats stands in the lower bar of the bus film.
- **One card left** (4): hold Space to glide. "Look behind you" is now a moment of two seconds in the high grass (14, `GameFlow.Notice`): the one exception to "never take the camera away while you play", ordered by Khaled.
- **Slower** (10): the rabbit runs 5.4 m/s and throws itself with 8.0, what follows walks 4.5, the giant's light moves at 0.9 of its first speed. If you change one of them, change the others too.
- **Gorge** (18, 20, 21): the glide comes with the place (no feather, no millstone), the lift is thin pale lines of rising air, no clouds. You hide behind what stands on the islands.
- **Quieter picture** (2, 5, 6, 7, 9, 12): wet ground only glints, no streaks, half the golden beam, a ragged rim on the giant's light.
- **The rest:** no bus signs beside the way (8), a small tail (11), the rabbit turns around with you (35), menus and credits (27, 28, 33, 34), some things without a meaning gone (32).

**Look at these again, although they are built:** in the newest pictures the rabbit inside the grass still shows as a pale shape (17), one board with a bus still hangs over the village gate (8), and the crystals in the hall of pillars stand on a flat violet plate (23).

**Still open:**
- 13: two kinds of bricks at the village gate.
- 15 and 16: the high grass (edges of the patches, plain ground, flat path, scarecrows) and the background of the whole game.
- 19: the gorge needs the most work of all places.
- 22: what follows you looks like a loose doll.
- 23 and 24: things in the cave that float, or that you fall through.
- 25: ears and materials inside the bus.
- 26: voices. Khaled records them, the list is in `docs/for-khaled.md`.
- The rest of 32: more things without a meaning.

## State
- **Look:** a rainy teal night from 24 real materials, stone that glints and wood and cloth that are mostly matte, low fog banks, lighter rain, dark water, a distance that is darker than what is near, a thin golden beam over the bus.
- **Second round after Khaled's complaints:** every round piece of wood wears bark (`tools/blender/kit.py`), rings only inside real puddles under the open sky, no rain under a roof, no specks around the camera, the village street is 7.2 m wide.
- **Models of eight other makers** are in the game, all CC BY 4.0 (`LICENSE-ASSETS.md`). New: the goods on the moon stall, barrels, crates, sacks, bottles, a hand cart, a wheel, one far house. Credited in the game, the README, `docs/asset-log.csv`, the website and `submission/credits-to-paste.md`.
- **Rules fixed after an audit:** after a catch the follower always starts behind the hero on the way the hero came (`Trail.CutBack`, with a test), a jump does not survive a teleport, a catch by the follower ends the red chase of the last sprint, and on a slow computer everything slows down together.
- **Builds:** the Windows download is the main one, the web build stays. **Both are older than the 35 points: make and measure them again.** Numbers of 2026-12-24: Windows 450 to 830 pictures per second (RTX 3080, 1920 x 1080), no error in its log, 109.7 MB zipped. Web 63.1 MB, 64 pictures per second with the processor four times slower: at the limit.
- **Checks:** `node tools/check.mjs game` and `node tools/windows-check.mjs` fail when more than 2% of a picture is pink. `Map.Sweep(n)` photographs a whole place, `Map.Portraits(...)` one thing from four sides.
- **Documents** are carried over to Midnight Rain, also the skills. The README is new. The devlog has an index and all entries from 00 to 09 (`docs/devlog/README.md`), each with a page on the website. The website has the new colors everywhere, also in the drawing on the front page and the share picture, and credits. Links to every used asset: `docs/asset-links.md`. Prompts for painted pictures: `docs/picture-prompts.md`. Two lists for Khaled: `docs/for-khaled.md`.
- **itch.io:** the pictures are recolored in `media/itch/`, with a step list for Khaled in `submission/itch-steps.md`.

## Not done yet
- **The open points of the list above.** The documents describe the rules after the 35 points now. Not yet: the text in `submission/itch-page.md` still says "eight lights" and "one golden feather", the pictures of the store page still show signs, streaks and clouds, and `AGENTS.md` does not know the exception to the camera rule (only Khaled changes it).
- Our skills in `.claude/skills/` still give the old speeds and name bus signs, the feather and clouds. The new lines are proposed, somebody has to be allowed to write them.
- Not measured again since the rabbit and the light became slower: how long you wait in each place (`Map.Fair()`), how often a blind run is caught, the times through the village, the longest gap you can jump.
- Fresh reviewers judged sweeps of the map before these changes: village 5, high grass 6, gorge 4 of 10. Not all findings are worked in, and nobody has reviewed the cave and the road.
- The look does not reach the target pictures. Our own trees with flat crowns still look like paper. Houses, bus and giant are our own shapes.
- No new key image: `art/concept/key-image.png` and `media/screenshots/` still show the violet look.
- `AGENTS.md` and `CLAUDE.md` still say "Web target", "free 3D web game" and "paper-and-ink look": Khaled changes rules files himself, the lines are proposed.
- `tools/check.mjs web` still warns about "our own goal 60 MB", which is cancelled.

## Checked
- By scripts, with the new rules: `node tools/check.mjs game`, the rule tests, and the virtual player through the whole game and on the roof, forest, gorge, air, pillar and wagon ways: finished everywhere, caught nowhere. The two builds were only checked before the new rules.
- **By a person:** Khaled played the whole game once, late on 2026-12-24, before these changes. Nobody has played the new speeds, the two-second moment or the new end card. No stranger has played it, nobody has said a word about the sound, and an ordinary laptop is not tested.

## Open for Khaled
- **Tripo:** this is a Tripo jam, and no Tripo model is in the game. Only Khaled can make them: the prompts are in `docs/tripo-list.md`, the rabbit first.
- **The Windows zip has 110 MB.** Does the jam's limit of 100 MB count for a download?
- **Three questions:** a key to hold for looking back, a camera turn to the twin on a catch, "Team Rei" on the title during the blind round.
- **Play the new speeds:** is the rabbit right now, or still too fast? Are two minutes the right limit for three stars?
- Listen to the game: his 35 points say nothing about the sound.
- Paint the pictures from `docs/picture-prompts.md`, and choose from the voice lines in `docs/for-khaled.md`.
- Paste the credits from `submission/credits-to-paste.md`, and do the itch.io page from `submission/itch-steps.md`.

## Next step
The open points of Khaled's list first, the gorge and the high grass before the rest. Then both builds made and measured again, new pictures for the store page and the website, and the biggest difference to the target pictures, place by place.
