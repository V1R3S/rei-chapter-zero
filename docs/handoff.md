# Handoff

**Updated:** 2026-12-24, night. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
Khaled ordered a new look, **Midnight Rain** (the order and the target pictures are private, in `builds/next-level/`). It is built on the branch `midnight-rain`. **Late on 2026-12-24 Khaled played the whole game, recorded it and wrote 35 points. They come before every older list** (short in the last lines of `docs/decisions.md`, complete in the private `builds/next-level/problems/video-2026-12-24/KHALED.md`). His word overrides every critic.

## State
- **Look:** a rainy teal night from 24 real materials, wet ground with lamp streaks, low fog banks, lighter rain, dark torn clouds in the gorge, a golden beam over the bus.
- **Second round after Khaled's complaints:** every round piece of wood wears bark (`tools/blender/kit.py`), the lift in the gorge is a storm column with a thread of gold (`Updraft.shader`, in the code still `WarmAir`), rings only inside real puddles under the open sky, no rain under a roof, no specks around the camera, the village street is 7.2 m wide.
- **Models of eight other makers** are in the game, all CC BY 4.0 (`LICENSE-ASSETS.md`). New: the goods on the moon stall, barrels, crates, sacks, bottles, a hand cart, a wheel, three far houses. Credited in the game, the README, `docs/asset-log.csv`, the website and `submission/credits-to-paste.md`.
- **Rules fixed after an audit:** after a catch the follower always starts behind the hero on the way the hero came (`Trail.CutBack`, with a test), a jump does not survive a teleport, a catch by the follower ends the red chase of the last sprint, and on a slow computer everything slows down together.
- **Builds:** the Windows download is the main one, the web build stays. Numbers of 2026-12-24, to be measured once more at the end: Windows 450 to 830 pictures per second (RTX 3080, 1920 x 1080), no error in its log, 109.7 MB zipped. Web 63.1 MB, 64 pictures per second with the processor four times slower: at the limit.
- **Checks:** `node tools/check.mjs game` and `node tools/windows-check.mjs` fail when more than 2% of a picture is pink. `Map.Sweep(n)` photographs a whole place, `Map.Portraits(...)` one thing from four sides.
- **Documents** are carried over to Midnight Rain, also the skills. The README is new. The devlog has an index and all entries from 00 to 08 (`docs/devlog/README.md`), each with a page on the website. The website has the new colors everywhere, also in the drawing on the front page and the share picture, and credits. Links to every used asset: `docs/asset-links.md`. Prompts for painted pictures: `docs/picture-prompts.md`. Two lists for Khaled: `docs/for-khaled.md`.
- **itch.io:** the pictures are recolored in `media/itch/`, with a step list for Khaled in `submission/itch-steps.md`.

## Not done yet
- **Khaled's 35 points.** They change rules that the documents still describe the old way: the eight lights, the hint cards, the bus signs, the feather, the storm columns and clouds of the gorge, jump and speed, end card and credits. When one is built, correct `docs/game-design.md`, `docs/tech-spec.md`, `docs/map.md`, `docs/art-bible.md`, `media/trailer/plan.md` and `submission/itch-page.md` with it.
- Fresh reviewers judged sweeps of the map: village 5, high grass 6, gorge 4 of 10. Not all findings are worked in, and nobody has reviewed the cave and the road.
- The look does not reach the target pictures. Our own trees with flat crowns still look like paper. Houses, bus and giant are our own shapes.
- No new key image: `art/concept/key-image.png` and `media/screenshots/` still show the violet look.
- `AGENTS.md` and `CLAUDE.md` still say "Web target", "free 3D web game" and "paper-and-ink look": Khaled changes rules files himself, the lines are proposed.
- `tools/check.mjs web` still warns about "our own goal 60 MB", which is cancelled.

## Checked
- By scripts: `node tools/check.mjs game`, the virtual player through the whole game, the Windows build by its own check, the web build in a browser.
- **By a person:** Khaled played the whole game once, late on 2026-12-24. No stranger has played it, nobody has said a word about the sound, and an ordinary laptop is not tested.

## Open for Khaled
- **Tripo:** this is a Tripo jam, and no Tripo model is in the game. Only Khaled can make them: the prompts are in `docs/tripo-list.md`, the rabbit first.
- **The Windows zip has 110 MB.** Does the jam's limit of 100 MB count for a download?
- **Four questions:** a key to hold for looking back, a camera turn to the twin on a catch, "Team Rei" on the title during the blind round, a tease line on the end card.
- Listen to the game: his 35 points say nothing about the sound.
- Paint the pictures from `docs/picture-prompts.md`, and choose from the voice lines in `docs/for-khaled.md`.
- Paste the credits from `submission/credits-to-paste.md`, and do the itch.io page from `submission/itch-steps.md`.

## Next step
Khaled's 35 points first, in his order. Then the biggest difference to the target pictures, place by place, and both builds measured once more at the end.
