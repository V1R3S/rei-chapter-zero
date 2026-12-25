# Handoff

**Updated:** 2026-12-25, in the morning, after the remake of stage 2. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now
The game in the look **Midnight Rain**, on the branch `midnight-rain`, as Khaled wants it after his 35 points (short in `docs/decisions.md`). His word overrides every critic. The four commits of the night (`5015c28`, `4e4aff6`, `ec03016`, `698c8f5`) are explained at the top of `docs/for-khaled.md`. **Where we stopped: stage 2 is built again from nothing and waits for Khaled's eyes.** Next is Tripo again: Khaled makes the models, Claude brings them into the game. The first one is in.

**Git:** on GitHub `main` and `midnight-rain` are the same and end with devlog 011 (`00a7ff6`). **The remake of stage 2 is pushed** to both branches on 2026-12-25: the commits from `02c79dd` on, ending with the last pass before the push. No build was made since the telephone box went in: Khaled said not yet.

## Stage 2, where it stands
- **What it is:** "Borrowed Shade", a dried-out sea of sand in the last minutes before night. Khaled ordered the complete remake on 2026-12-25. Five places on real land now, with borders, passages and doors. In no build, connected to nothing: its pictures are for the trailer. The plan and what is built: `docs/stage-2.md`.
- **Look at it:** open `game/Assets/_Rei/Scenes/Stage2.unity` and press Play. A pilot plays. **F1:** you play. **F2:** hides all writing, for films. **R:** starts again. **Q or the right mouse button:** look back. Build it again with `tools/world/run.sh 'Map.Stage2()' 500`. Changes made by hand in the scene are lost then.
- **After the last pass the pilot reached the ship in 2:23, caught once.** Before the pass (state of `73c2475`) it took 2:41 and was caught three times. That older run is the film for the trailer, so the film does not show the fixes of the last pass yet: `builds/stage2-run.mp4` (private, not in Git, 162 seconds, 102.6 MB, every writing hidden). Before `d91f781` it stuck at the door in the skull's mouth, which sank only part of its height.
- **Two independent picture reviews: 4 of 10, then 5.5 of 10** ("now a level, and it has a mood"; the works are the best place, 7 of 10). What changed after the second one was seen only by Claude.
- **The last pass before the push (2026-12-25, ordered by Khaled):** about 60 pictures from the whole way, and a third reviewer who hunted only for glitches and careless things. The verdict before the fixes: "not yet" a finished game at a glance. The fixes were seen only by Claude. Details: `docs/stage-2.md`, "The last pass before the push".
- **Fixed in it:** the pale lines of the storm across the picture (the storm is only dust now), the camera inside the sundial gate and in the ground below the skull (two new camera rows), the plain road stones, the streaks on the walls of the cracks, sand drifts with their bare back to the player, the step in the far mountains (`Sky.shader`, also gone in stage 1), black and orange heaps of sand, shafts of light that began in mid-air, a wrong shadow beside the skull.
- **Still open in the pictures:** the far gate of the town looks like the gate house. At the quay you see the broken end of a rib when you look back. The edge between dune and clay looks like a saw. The look back up the pass is dark, the bus has no lit windows, and the red rock behind the start is bare. The same ladder, flags and disc repeat on the houses. The backs of the stalls are blank. The soft sand has hard edges. The two giant ribs are plain and their rags are flat spikes. The banks of the cracks are ruler-straight. The shadows on the clock face look like stairs. In the works a sliver of sky may show at the far end of the ceiling (not checked). The twin was in none of the pictures of the second review.
- **Also open:** no person has played it, it has no sound of its own, the eight lives are not the windows of the bus, nothing in it is from Tripo.
- **Khaled has not seen Claude's choice of a dark dusk** instead of a bright one (`docs/decisions.md`, last lines).
- **It stops here for now, unless Khaled decides otherwise:** on 2026-12-25 at 09:22, 93% of the week's Fable usage was used. It starts again on 31 December.

## Tripo, where it stands
- **It waits for Khaled.** Next: 6 the clock tower and 7 the scarecrows, then 16 the lantern post.
- **The first model is in the game: the telephone box** (number 5), on the road. 4,994,002 faces became 3,999 triangles, with Tripo's color and dents baked onto them. Only the receiver is still ours. The page to show the jury: `tripo/README.md`. The [link](https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5) opens without signing in.
- **How it works:** `tools/blender/tripo.py`, `tripo_list.py`, the swap in `tools/world/Art.cs`, the paint in `TripoPaints` (`Foreign.cs`). See `docs/tech-spec.md`, and what we learned in `docs/tripo-list.md`. `node tools/check.mjs` fails when a Tripo model has no row with its link in the asset log, or when a page still says that there is none.
- **The list is longer:** 31 numbers in waves, 23 of them for the jam build (`docs/tripo-list.md`: sizes, prompts, what stays ours, and every step from the prompt to the credits). Khaled's 14 ChatGPT pictures, for 1 to 4 and 6 to 15, wait in `tripo/<Name>/1-picture.png`, one folder for each model, not in Git yet: a picture is committed together with its model, with a row in the asset log. The rabbit (1) and what follows you (4) must be painted again first: their ears touch the arms, and Tripo would weld them together.
- **The devlog tells it:** `docs/devlog/011-the-first-model-from-tripo.md`, with pictures on `site/devlog/11-the-first-model-from-tripo.html`.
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
- **Two picture reviewers (AI), before the last fixes:** menus 7, village 6, road and bus 6, gorge 5, cave 5, high grass 4, the twin 3. Not judged again since.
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
- By scripts: `node tools/check.mjs game`, the rule tests, the virtual player through the whole game and five side ways, caught nowhere. The pilot through the new stage 2 in 2:23, caught once, on the last state (after the last pass before the push).
- By looking at captures, before and after: menus, gate, grass, gorge, bus. The new stage 2 after every step.
- **By a person: nothing of this night.** Not the menus, not the look-back key, not the catch camera, not the repaired mouse with a real mouse, not stage 2. No stranger has played the game, and no ordinary laptop is tested.

## Open for Khaled
The decisions and what to do together are in `docs/for-khaled.md`: play it, make the next Tripo models (`docs/tripo-list.md`), choose the voices. To ask on the jam's Discord: does a devlog on our own website count as a "social post"? The old question about the 100 MB is answered as far as it can be: the rules name them only for the video. The form opens on 1 January. What `docs/for-khaled.md` says about stage 2 and its film is from before the remake.

## Next step
Build the web version again and measure it with the telephone box. With Khaled: he looks at stage 2 and says whether it goes on, makes the rest of wave A and plays stage 1 with a real mouse. Alone: the twin, then the gorge (19) and the ground of the high grass (15).
