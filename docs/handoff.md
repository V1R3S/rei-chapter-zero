# Handoff

**Updated:** 2026-12-25, in the morning. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
The game in the look **Midnight Rain**, on the branch `midnight-rain`, as Khaled wants it after his 35 points (short in `docs/decisions.md`). His word overrides every critic. The four commits of the night (`5015c28`, `4e4aff6`, `ec03016`, `698c8f5`) are explained at the top of `docs/for-khaled.md`. **Now: Tripo.** Khaled makes the models, Claude brings them into the game. The first one is in.

**Git:** everything up to devlog 011 is committed and pushed, and `main` equals `midnight-rain` (2026-12-25). No build was made since the telephone box went in: Khaled said not yet.

## Tripo, where it stands
- **The first model is in the game: the telephone box** (number 5), on the road. 4,994,002 faces became 3,999 triangles, with Tripo's color and dents baked onto them. Only the receiver is still ours. The page to show the jury: `tripo/README.md`. The [link](https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5) opens without signing in.
- **How it works:** `tools/blender/tripo.py`, `tripo_list.py`, the swap in `tools/world/Art.cs`, the paint in `TripoPaints` (`Foreign.cs`). See `docs/tech-spec.md`, and what we learned in `docs/tripo-list.md`. `node tools/check.mjs` fails when a Tripo model has no row with its link in the asset log, or when a page still says that there is none.
- **The list is longer:** 31 numbers in waves, 23 of them for the jam build (`docs/tripo-list.md`: sizes, prompts, what stays ours, and every step from the prompt to the credits). Khaled's ChatGPT pictures for 1 to 4 and 6 to 15 lie in `tripo/<Name>/1-picture.png` already, one folder for each model, not in Git yet: a picture is committed together with its model, with a row in the asset log. The rabbit (1) and what follows you (4) must be painted again first: their ears touch the arms, and Tripo would weld them together. Next ones: 6 the clock tower and 7 the scarecrows, then 16 the lantern post.
- **The devlog tells it:** `docs/devlog/011-the-first-model-from-tripo.md`, with pictures on `site/devlog/11-the-first-model-from-tripo.html` (online when `main` moves).
- **Not done:** both builds are older than the telephone box, so nobody has measured what a Tripo model costs in the web build. The Arabic and Chinese name of the box in the credits are not checked by a native reader. The text on itch.io itself is Khaled's to change (`submission/itch-steps.md`).

## Khaled's 35 points
- **Built:** all except the ones below. New this night: 13 (gate passage, bus board gone), 17 (in the grass the rabbit keeps its ivory and red scarf), 22 (the twin is lifted less out of the dark), 23 and 24 (crystals on the floor, solid pillars), 25 (ears, guests and seats in the bus).
- **First answer, not the last:** 16 and 19. The far distance is one dark haze, so the giant's light reads clearly in the gorge.
- **Still open:** 15 and 16 (the plain ground and the flat path of the high grass, the field of view), **19 (the gorge, the biggest one)**, 26 (voices: Khaled records them), and the rest of 32 (things without a meaning).

## State
- **Flicker:** two ways lay at the same height. Crossing ways now lie 2 cm apart. `Map.Gaps` and `Map.Flicker` measure it, `Map.NotSolid` lists things you fall through (`docs/tech-spec.md`).
- **Menus:** new, from Khaled's sheet `art/ui/menu-kit.webp`, cut by `tools/ui-kit.py`. The rules: `docs/art-bible.md`, "Menus". The names of the team and of the jam stand only in the credits.
- **Looking back:** hold Q, the right mouse button or the left shoulder button. One card teaches it. When the twin catches you, the view turns to it first.
- **The glide says that it is there** (`d29ae1c`, Khaled had not noticed it): in the gorge a golden card in the upper middle says "New: your ears can carry you", with the key, until you have glided once (`Hints.cs`). Khaled has not seen the new card yet. Its Arabic and Chinese are not checked by a native reader.
- **The mouse:** never switch `MouseLook` off to turn the view, use `IsHeld`. A free mouse means "pause".
- **Stage 2, "Borrowed Shade":** `Scenes/Stage2.unity`, built by `Map.Stage2()`, played by a pilot. In no build, connected to nothing. Every thing throws its own shadow now. `docs/stage-2.md` says what is built and what is not.
- **Three faults in stage 2 were found at four in the morning and repaired:** the rabbit stayed under the ground after the first soft sand, the fallen tower was missing, the face of the clock lay under the sand. The third film is the right one.
- **Two picture reviewers (AI), before the last fixes:** menus 7, village 6, road and bus 6, gorge 5, cave 5, high grass 4, stage 2 without shadows 4, the twin 3. Not judged again since.
- **Credits:** the game names the telephone box as made with Tripo 3D. Models of eight other makers, all CC BY 4.0 (`LICENSE-ASSETS.md`).
- **Builds, made and measured on 2026-12-25 before five in the morning:** Windows runs (655 to 950 pictures per second at 1080p on an RTX 3080, no errors, no pink), 280.1 MB before zipping (it was 254.9 MB). The ZIP was measured later: 120.6 MB as Windows counts, 126,508,020 bytes (it was 109.7 MB). **The web build is older than the card for the glide,** the Windows build already has it. Web: 71.9 MB (it was 63.1 MB), 210 pictures per second, no errors. With the processor four times slower the first build of the night gave only 48 pictures per second, under our limit of 60. Cause: about 290 things are drawn one by one at the start of the village. Static batching, switched on for the web build only, brought it to 63 with the same size; the picture in the browser looks the same (`builds/check/browser-run.png`, seen by the builder). An ordinary laptop is still not tested.

## Not done yet
- **Open from the reviews:** the twin has gaps at ears and arms and takes no colored light. The stones of the gate passage read as smooth blocks. Rain falls inside the gate, the mill and the mouth of the cave. In the cave halos have no source and the moss is mint. A shirt on the washing line has loose sleeves. The giant has no texture. The floor of the bus tunnel has a roof material.
- The new builds: `World.shader` has more variants since stage 2, look at the size.
- New pictures for the website: most still show the game before the 35 points. The README shows the new pictures of the itch.io page since 2026-12-25 (`media/itch/`). No new key image.
- Two texts for the form of the jam that nobody has written: system requirements and launch instructions for the Windows ZIP (`submission/checklist.md`).
- Not measured since the rabbit and the light became slower: waiting times (`Map.Fair()`), how often a blind run is caught, the longest gap.
- `main` was moved forward to `midnight-rain` on 2026-12-25 before five in the morning, after every check had passed (the task of the night asked for it). Moving `main` also publishes the website from `site/`, with devlogs 008 to 010.
- Nobody has judged the pictures again since the fixes.

## Checked
- By scripts: `node tools/check.mjs game`, the rule tests, the virtual player through the whole game and five side ways, caught nowhere. The pilot through stage 2 in 1:48, caught twice.
- By looking at captures, before and after: menus, gate, grass, gorge, bus, the shadows of stage 2.
- **By a person: nothing of this night.** Not the menus, not the look-back key, not the catch camera, not the repaired mouse with a real mouse, not stage 2. No stranger has played the game, and no ordinary laptop is tested.

## Open for Khaled
The decisions and what to do together are in `docs/for-khaled.md`: play it, make the next Tripo models (`docs/tripo-list.md`), choose the voices. To ask on the jam's Discord: does a devlog on our own website count as a "social post"? The old question about the 100 MB is answered as far as it can be: the rules name them only for the video. The form opens on 1 January.

## Next step
Build the web version again and measure it with the telephone box. With Khaled: he makes the rest of wave A and plays stage 1 with a real mouse. Alone: the twin, then the gorge (19) and the ground of the high grass (15).
