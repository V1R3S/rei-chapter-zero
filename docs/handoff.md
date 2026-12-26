# Handoff

**Updated:** 2026-12-26, later in the day: the walkways that fall, the cover that breaks and the story on top (the next section). Below it stands the night in which Khaled let places 3, 4 and 5 be built again, and below that what is from 2026-12-25, corrected where it changed. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## 26 December, later: what gives way, and a story on top (Khaled's orders)
Khaled decided: **"Keep the new gorge."** The glide stays off. Then he ordered bridges that fall, cover that breaks, and a small story on top of the game. The first two are in commit `85e5ac8`, the story and these documents come after it. The reasons stand in the last lines of `docs/decisions.md`. **No person has played any of it.**

- **Two walkways of the gorge give way under you** (`LooseSlab.cs`, laid by `LooseWalk` in `tools/world/Ledges.cs`). Khaled: "Standing still must cost something. On a bridge you cannot stop to look behind you."
  - The one from the first tower to the second (5 slabs) and the last one before the mouth of the cave (4 slabs). Not the first bridge from the mill.
  - A slab cracks when you step on it: dust, a dry crack, it trembles. It drops 1.5 s later. **Every slab counts for itself, not the whole walkway** (Claude's change): the last walkway is 8.6 m long and takes 1.6 s and the landing of the jump, so with one clock for all of it, running across would not always work.
  - After a fall the rabbit is back on the ground after 0.85 to 0.87 s, never on a loose slab, and every slab lies there again. What follows you walks on your way and needs no ground, so it still comes along (5.4 m behind at the nearest).
  - The two pieces of wall on these walkways are gone, because a place to wait on a walkway that falls works against the idea. **The gorge has six hiding places now** (rock, lean-to, post of the long bridge, temple, finger, nail), and its light has six parts.
- **Four pieces of cover break** (`WeakCover.cs`, built by `WeakBoards`). Khaled: "Behind weak cover you cannot camp."
  - Old wooden planks on two posts: on the long bridge, on the way from the temple to the hand, and twice on the left half of the road (about z 435 and z 462). All four are added, no old cover was changed.
  - They hide you for 5 s. In the last 1.5 s they creak and shake, then they fall over. They stand again after a catch, after a fall and when the place starts again.
- **A small story on top** (`Thoughts.cs`, the lines in `Texts.cs`). What follows the rabbit is not a monster that hunts it. It is the part of itself that it wants to leave behind on the mountain, and only the rabbit can see it. The game never says what it is.
  - One thought of the rabbit in each of the four gates, once in a game, as a small ivory line without a box. The English lines are Khaled's first drafts, the Arabic and the Chinese are translated by Claude: `docs/texts-to-check.md`. You keep the controls.
  - **The safety of a gate lasts as long as its line** (Claude's change). A gate is about 1.2 s of running, a line needs about three to be read. Until it is gone, the light does not look and what follows does not walk.
  - **A voice needs no new code:** a sound `thought_1` to `thought_4` in `audio/cues.tsv` (with `_ar` or `_zh` for the other languages) is played with its line.
- **The ending: nobody else sees it.** With all eight lights it stands at the end of the aisle, a step behind the rabbit, and the passengers greet once more meanwhile. With a lost light it sits down in the empty seat, and the one beside it does not react. New last picture in both: the rabbit at its window turns its head round to it, and the picture closes. The film is about four seconds longer (26 s with all eight lights, 22 with a lost one), so the tunnel is 360 m long instead of 270.
- **Found and repaired on the way:** whoever played twice without closing the game read the sentence of the first ending again (`Screens.cs`). The runs of the virtual player no longer overwrite the best result on this computer. A best time of 9 s that a test had left in the Editor is deleted.

**The switches.** The first three are one line at the top of the script. Change it and let Unity compile, the map need not be built again.

| Switch | Now | The other way |
|---|---|---|
| `LooseSlab.On` | true | false: the slabs only look loose |
| `WeakCover.On` | true | false: the planks hold for ever |
| `Thoughts.On` | true | false: none of the four lines comes, and nothing waits for one |
| `Map.GorgeOld` in `tools/world/Gorge.cs` | false | true, then `tools/world/all.sh`: the old gorge with the glide. Not built that way since the walkways fall |

**New runs of the virtual player,** all by Claude on 2026-12-26:

| Run | What it said |
|---|---|
| `loose` | Ran the whole gorge twice without stopping and never fell, 9 slabs cracked and dropped behind it. Stood on the first slab: it dropped after 1.52 s, the rabbit was back after 0.85 s, the slabs too. KEEP THEIR PROMISES |
| `weak3`, `weak5` | In both places: the first creak after 3.5 s, three creaks, it falls after 5.0 s, then the light can see the same spot. KEEPS ITS PROMISES |
| `pace3` | The model of the fairness tool and the real rabbit are within 0.15 s of each other on every stretch of the gorge |
| `thoughts`, `thoughtsstill` | The second one stands still behind every gate until the line is gone. Both finish the whole game with eight lights. During all four lines: caught 0 times, what follows walked 0.0 m, the light never on the rabbit |

**The gorge in numbers, before and after:**

| | Before | After |
|---|---|---|
| Hiding places, parts of the light | 8 and 7 | 6 and 6 |
| Caught in 100 blind runs (`Map.Fair`) | First bridge 0, the other stretches 30 to 42 | Start to 1: 0. 1 to 2: 35. 2 to 3: 36. 3 to 4: 0. 4 to 5: 19. 5 to 6: 42. 6 to the mouth: 33 |
| Longest wait | 2.3 s, for a run that gets through | 2.7 s, for a run that is never longer in the light than a glimpse |
| `careful3` | 30.8 s, waited 3.6 s, not caught | 31.9 s, waited 5.7 s (3.2 s at once at most), not caught, but seen once for half a second |
| `clumsy3` | Loses 2 lights | Loses 3 |

- **The road did not change:** `Map.Fair("road")` says 0, 45 and 42 of 100, over the wagons 25. `careful5` is not caught, `clumsy5` and `careful5 wagons` lose one light each.
- **The measuring tool changed** (`tools/world/Time.cs`): in the gorge its light is 1 m wider than the real one, because a throw carries the rabbit up into the beam, and `Map.Tune` can count only clean runs (`clean`). `Map.Logic()` says GOOD.

**Checked at the end, by scripts:** `node tools/check.mjs game` passes with no console errors, the 47 rule tests pass, and the virtual player finished the whole game from the first street to the bus with eight lights (2:37 on the clock running on, 2:48 standing still behind every gate). Both endings were played one after the other in one session: each shows its own sentence.

**Still weak:**
- The careful player is seen for half a second on the walkway to the second tower. That stretch is 5.6 s in the open, the longest of the game. The three rounds for the light of the gorge are used up.
- The loose slabs have no texture of their own: dark paving, broken in two. A real model would be better for a cracked slab and for a rotten board (two candidates for Tripo).
- On the road a clean run between hiding places 1 and 2 can mean 4.3 s of waiting. There, five seconds behind the planks leave little room.
- With a lost light you do not see in the last picture what the rabbit looks at: that seat is behind the camera.
- The film is longer than the 20 seconds that `docs/pitch.md` asks for. It was that before with all eight lights.

**Only Khaled can judge:** the four lines and their translations. If one more round of greeting and the last picture are right. If the one in the seat should still turn its head to the camera before the rabbit turns (it did so before, nothing was changed there). How the loose slabs and the planks look. If five seconds feel right. And everything about how it plays.

**Not done:** no person has played it. No web build and no Windows build since these changes: the last web check (93.4 MB, 59 pictures per second with the processor four times slower) is older than all of this. The page on itch.io and its cards are untouched. There is no devlog entry for it yet. Nothing is pushed: GitHub stands at `d8699ce`, and the five commits of the night, `85e5ac8` and what comes after it are only on this computer.

**The track, Claude's opinion:** with the four lines and the new last picture the game tells its story through play. "Story & Immersion" fits it better now than "Action & Adventure". Khaled said himself that this probably changes the track. The jam opens on 1 January, so nothing has to be chosen yet. `docs/pitch.md` and `submission/checklist.md` still say Action & Adventure.

## The night of 2026-12-26: places 3, 4 and 5 (Khaled's order)
Khaled: places 3, 4 and 5 do not carry the idea far enough (two dangers, one pair of eyes). The order of the night: cave, then road, then gorge, one finished before the next, a local commit after each, nothing pushed. His whole order is the first message of that night in the session record, and the decisions are the lines of 2026-12-26 in `docs/decisions.md`.

- **The cave is done (commit "feat: the cave").** Nine figures that look exactly like what follows you stand in it and never move (`Likeness.cs`, placed by `CaveLikenesses` in `tools/world/Cave.cs`). The real one does not come in behind you any more: it stands behind the first crack between two of them, and starts only when you are about ten metres of way past it and do not look (`Follower.BeginStanding`, `FollowerMind.StandsFirst`, `Place.followerStands`). In the cave it only stands in three quiet poses (`TwinStance.cs`), like the figures. After a catch it starts 10.5 m behind you on your way as before; if you wake up at the first mark, it stands at its place again.
  - **Checked by scripts:** `Player.Run("cave")` plays the six promises (it does not move before you have passed it, not while you are near, not while you look; looking at a likeness does not hold it; after a catch it stands at its place) and says KEEPS ITS PROMISES. `careful4` 29.0 s and not caught, as before. `clumsy4` is caught once at the old door, as before. 46 rule tests pass, two of them new. `check.mjs game` passes.
  - **Looked at by Claude:** pictures from the player's camera, before and after, in `builds/check/night2/` (private).
  - **Not played by a person.** Weak: from the side the three in the first hall are dark on dark. The figure on the left shelf of the deep hall is hard to see. Nobody has heard if the first steps explain it.
- **The road is done (commit "feat: the road").**
  - **The bus pulls you:** warm light of its open door on the wet road, its headlights on the stones at its nose, the engine heard from the mine door on (`audio/cues.tsv`: 95 m instead of 25) and one horn when you step out (`GameFlow.BusCalls`).
  - **The light:** a third round, "Loading house", from hiding place 2 on: 22 instead of 18 m/s and short stops (`RoadLooks` in `tools/world/Road.cs`). It stays pale green while it searches.
  - **What follows:** on the road 1.1 of its speed (4.95 m/s) and 12 m behind instead of 15 (`Rules.cs`).
  - **The ending:** at the door the view turns forward and the rabbit climbs in for about two seconds (hop onto the step, a moment, the dive). Meanwhile its steps come up the road to the door (`Follower.SlipIn`, `FollowerMind.Slip`): you hear them and see a little dust, never itself. The film bars come only when the door shuts. In the film it no longer stands on the road. With a lost light it sits down in the empty seat as before. With all eight it stands in the aisle behind the rabbit after the greeting (`Ending.guestStands`), under the sentence "Everyone is on the bus". (Later that day it moved to the end of the aisle, and a last picture came after it: see above.)
  - **Sound:** from the middle of the road the strings rise and the drone comes in (`PlaceSounds`). Inside the bus only the rain on its roof and the engine are left, until the tunnel.
  - **Measured:** `Map.Fair("road")` with the rabbit's true speed: start to 1 never caught, 1 to 2 caught in 45 of 100 blind runs with at most 1.9 s of waiting, 2 to the last cover 42 with at most 2.0 s, over the wagons 25 (after the stops of the last round were shortened by hand to 1.2 s in all, so that the light is not only faster there but also stays for a shorter time). Before the night the tool said 0, 0, 46 (up to 2.7 s) and 30, but it still let the rabbit run 6 m/s (fixed in `tools/world/Time.cs`), so the old numbers of **all** places were too kind. The village and the grass were measured later that night and left as they are (below).
  - **Played by scripts:** `careful5` not caught, waited 0.3 s, the road in about 21 s (it was about 22). `clumsy5` loses one light. `careful5 wagons` loses one. `bus` and `bus5` play both endings without errors. 47 rule tests pass. `check.mjs game` passes.
  - **Weak:** you hardly see its prints at the door, only a little dust at the foot of the stairs: the camera looks at the door. The first picture of the film is an empty road now. Nobody has heard the sound. **Not played by a person.**
- **The gorge is done (commit "feat: the gorge").**
  - **The way is new** (`tools/world/Ledges.cs`): a broken stone bridge from the mill, a ruined walkway with a bend to the second tower, the long broken bridge across to the temple, short pieces of walkway to the hand, past the forefinger to the broken finger, and a last walkway to the mouth of the cave. Eight jumps of 2.4 to 3 m. Every jump goes along the piece you land on, and that piece is four metres long or more. Walkways are 1.7 m wide and carry you 22 cm further on each side than you see. (Later that day two of them became loose slabs.)
  - **Cover:** the rock, the lean-to, the temple, a finger and the nail as before, and new: the last post of the long bridge. The two pieces of wall on the giant's side of two walkways are gone again since later that day: six hiding places, not eight. `Map.DarkOn("gorge")` said that every hiding place is dark.
  - **The glide is switched off, not deleted:** `Map.GorgeOld` in `tools/world/Gorge.cs`. Set it to true and run `tools/world/all.sh`, and the old towers, the rising air, the glide and its golden card are back, and nothing follows in the gorge. It was built that way once that night (below), and not since the walkways fall.
  - **What follows you comes along** (it starts in the mill behind you). In the gorge its steps are 1.5 times as loud. Small stones go over the edge beside your foot (`audio/production/gravel.py`, computed from noise).
  - **Looking behind on a thin path:** while you hold the key, the rabbit does not run over an edge: it goes on along it or stops (`HeroMove.AwayFromTheEdge`). A throw still works.
  - **A fall** brings you back after about one second: the mist begins four to five metres under the way.
  - **Measured that night (the newest numbers stand in the section above):** `Map.Fair("gorge")`: the first bridge is never lit. On the other stretches 30 to 42 of 100 blind runs are caught, at most 2.3 s of waiting. From the last hiding place on the cliff keeps the light away.
  - **Played by scripts:** `careful3` 30.8 s, waited 3.6 s, not caught (the old gorge: 24.3 s, nothing followed). `clumsy3` loses two lights to the light. `ledge` checks looking behind and a fall: KEEP THEIR PROMISES. **`whole`: the virtual player finishes the whole game from the first street to the bus, 2:41 on the clock, eight lights, no errors.** 47 rule tests and `check.mjs game` pass.
  - **Weak:** the new gorge has one way, no fast second one. The pieces of walkway are plain stone blocks: no moss, no fallen stones, no story yet. The last 22 m before the mouth are never lit. The virtual player holds the look-back key while it waits, a person may not think of it. **Not played by a person.**
- **After the three places, done the same night:**
  - The documents are in step, and devlog 13 is written (`docs/devlog/013-three-places-rebuilt.md`, `site/devlog/13-three-places-rebuilt.html`).
  - Two cards of the itch.io page are drawn new without the glide: `media/itch/5-how-to-play.jpg` and `4-five-places.jpg`, and the screenshot `shot-3-gorge.jpg`. One line in `media/itch/build.mjs` (`GLIDE`) brings the old ones back. **Khaled uploads them himself: the page still shows the old ones.**
  - **The switch is proven:** with `Map.GorgeOld = true` the old gorge was built again and the virtual player glided through it in 24.1 s. Then it was switched off and the new gorge built again.
  - **One web check:** it builds (345 s) and has 93.4 MB, where our limit is 95. That is 21.5 MB more than the last web build, which was older than all Tripo models. In a real browser: 213 pictures per second on the strong computer, 59 with the processor four times slower (our limit is 60, the last measure was 63).
  - **Measured for the first time with the rabbit's true speed, nothing changed there:** the village is fair (at most 2.9 s of waiting). The high grass has one stretch, from hiding place 2 to 3, with up to 3.5 s of waiting.
  - **Not done:** an itch.io post for devlog 13. The README, the home page of the website, `submission/itch-page.md` and the trailer plan still name the glide: Khaled asked for a list, not for changes. Three skills and the art bible still name it too.

## Goal right now
The game in the look **Midnight Rain**, on the branch `midnight-rain`, as Khaled wants it after his 35 points (short in `docs/decisions.md`) and after his order for the night to 2026-12-26: the gorge, the cave and the road carry the idea further now (two dangers, one pair of eyes). Since later that day two walkways fall, old planks break, and a small story lies on top. **He has not played that yet, and it comes first.** His word overrides every critic. The four commits of the night before (`5015c28`, `4e4aff6`, `ec03016`, `698c8f5`) are explained at the top of `docs/for-khaled.md`. **Where we stopped with stage 2: Khaled found its look very cheap. It has a new light now, after his four paintings. Nobody will play that stage: he watches it and says what to improve.** Next: his improvements, and Tripo again: 39 models are made, 23 of them stand in the game, and Khaled will send new files for the ten that wait. Builds, trailer, voice over and gameplay video come last.

**Git:** Khaled let everything be pushed on 2026-12-25 and again on 2026-12-26: GitHub `main` and `midnight-rain` are the same and hold everything up to `d8699ce` (the Tripo models and their pictures, the moving cover for itch.io, the thirteen devlog posts for itch.io with their covers, the links on the website). No build was made since the telephone box went in: Khaled said not yet. The commits of the night to 2026-12-26 (`38e231d` cave, `0044757` road, `48c3b74` gorge, and what comes after them) are only on this computer: his order for that night, and for the story after it, was to commit and not to push.

## The audit of 2026-12-25
- **Fixed in the texts:** "every final decision" instead of "every decision". 23 texture sets everywhere, and the links of the three desert textures. The well, the mushroom and the mine cart of other makers are called stand-ins. "Not pushed" is gone. There is one credit text for the itch.io page: `media/itch/credits.html`. System requirements and how to start the game are written, with estimated numbers.
- **Decided by Khaled:** the voices will be made with ElevenLabs, none exists yet. More Tripo models are planned. He set the itch.io page to public, without a game file yet. He says that his ElevenLabs plan allows the use in the game.
- **Done by Khaled:** the description of the itch.io page. Its release date is right (31 January 2027, 7:59 PM in the UAE). The moving cover `media/itch/cover.gif` is the cover there now. He opened links to the Tripo models signed out, in a private window: none asked for a sign-in. His target pictures and desert paintings were painted with ChatGPT, and `submission/declaration.md` lists them.
- **Tripo is shown openly:** "Made with Tripo" at the top of the README, `tripo/README.md`, and a page of its own on the website (`site/tripo.html`). The plan for more stands in the README, `tripo/README.md` and `docs/tripo-list.md`.
- **Still open:**
  - The five pictures on the home page of the website and the screenshots of the itch.io page are older than the Tripo models. They wait for the pictures at the end, together with the builds.
  - A test on an ordinary laptop. Then the numbers of the system requirements are corrected.
  - The ten Tripo models that wait, after Khaled has tried Segment, Fill Parts and Rig.
  - The Arabic and the Chinese. They will change later: Khaled checks every text of the game in `docs/texts-to-check.md`.
  - The credits in the game show their new words only after a new build.

## Stage 2, where it stands
- **What it is:** "Borrowed Shade", a dried-out sea of sand in the last minutes before night. Khaled ordered the complete remake on 2026-12-25. Five places on real land now, with borders, passages and doors. In no build, connected to nothing: its pictures are for the trailer. The plan and what is built: `docs/stage-2.md`.
- **Look at it:** open `game/Assets/_Rei/Scenes/Stage2.unity` and press Play. A pilot plays. **F1:** you play. **F2:** hides all writing, for films. **R:** starts again. **Q or the right mouse button:** look back. Build it again with `tools/world/run.sh 'Map.Stage2()' 500`. Changes made by hand in the scene are lost then.
- **What Khaled said after the push:** "I still believe that the Stage look very cheap." "The gap between Stage 1 and 2 is so big they don't seem to be made by the same developer." "The ship looks very small and unrealistic. The vibe is not horror more like shopping." He gave four paintings as targets for light, air and materials (not for the layout) and a written brief: cameras, map and gameplay stay, stage 1 is the measure.
- **The new light (`0e1a619`, `3b1e541`, on GitHub since 2026-12-25):** a weaker, warmer sun under a deep navy sky, blue haze in the far, lanterns with pools of light on the sand, darker ground under everything that stands, a ship 1.4 times as big with a lit hatch, a red carpet and broad shafts of light in the hall, thin dust, eyes in the dark. Causes, changes and what is open: `docs/stage-2.md`, "The light of Khaled's paintings". The decisions are the lines about the light, the lanterns, the ship and the eyes near the end of `docs/decisions.md`.
- **An independent reviewer compared nine frames with the paintings** after the first of the two commits: 4 of 10 before, 6 of 10 after, "nearly" the same developer as stage 1, horror from 3 to 6, "the market is still half shopping". The second commit fixes the top points. No reviewer has judged it again.
- **The pilot** reached the ship in 2:25, caught once, on the state between the two commits.
- **The film is for the trailer:** "it's not up to play just to watch this part". It is graded in After Effects afterwards. The old one (`builds/stage2-run.mp4`, private, not in Git) shows the state of `73c2475` with the old light. The new one is `builds/stage2-new-look-1080p.mp4` (1920x1080, 2:29, 193 MB), and its single pictures lie in `builds/stage2-film/` for After Effects. Both private, not in Git.
- **Not measured:** the time for one picture, the number of draw calls and the size of a build. Khaled's brief asks for it.
- **Two independent picture reviews before that: 4 of 10, then 5.5 of 10** ("now a level, and it has a mood"; the works are the best place, 7 of 10).
- **The last pass before the push (2026-12-25, ordered by Khaled):** about 60 pictures from the whole way, and a third reviewer who hunted only for glitches and careless things. The verdict before the fixes: "not yet" a finished game at a glance. The fixes were seen only by Claude. Details: `docs/stage-2.md`, "The last pass before the push".
- **Fixed in it:** the pale lines of the storm across the picture (the storm is only dust now), the camera inside the sundial gate and in the ground below the skull (two new camera rows), the plain road stones, the streaks on the walls of the cracks, sand drifts with their bare back to the player, the step in the far mountains (`Sky.shader`, also gone in stage 1), black and orange heaps of sand, shafts of light that began in mid-air, a wrong shadow beside the skull.
- **Still open after the new light:** the arch of the town gate is dark inside, in the painting it glows warm. The carpet in the hall shows little weave. The skull, the giant ribs and the sails are smooth and clean. The bus has dust but no rust. Blue streaks on the far dunes, a shadow like stairs on the gate of the sundial. At the ship the mast and the golden beam leave the top of the picture. The crests of the dunes have no warm rim. Nobody has checked the eyes in the dark in a picture.
- **Still open from the reviews before:** the far gate of the town looks like the gate house. At the quay you see the broken end of a rib when you look back. The edge between dune and clay looks like a saw. The look back up the pass is dark, the bus has no lit windows, and the red rock behind the start is bare. The same ladder, flags and disc repeat on the houses. The backs of the stalls are blank. The rags of the giant ribs are flat spikes. The banks of the cracks are ruler-straight. The shadows on the clock face look like stairs. In the works a sliver of sky may show at the far end of the ceiling (not checked). The twin was in none of the pictures of the second review.
- **Only to be watched:** nobody will play it (Khaled, 2026-12-25). He looks at it and asks for improvements, so "nobody has played it" is not an open point. It has no sound of its own.
- **Next for stage 2:** Khaled's improvements for the new look, and the two Tripo models that are made but not fitted yet: the camel and the gate of the sundial. The film for After Effects comes last, with the trailer. Six other Tripo models stand in it since 2026-12-25, so the film shows the scene without them.

## Tripo, where it stands
- **39 models are made, the whole list, all by Khaled in Tripo Studio on 2026-12-25.** The page to show the jury: `tripo/README.md`, with pictures and the link of each. The status of every number: the table at the top of `docs/tripo-list.md`.
- **23 stand in the game:** the telephone box, the clock tower, six scarecrows, the lantern post (7 times), the moon stall, the well, the statue and its head, the lost toy rabbit, the tree with the swing, the temple, the petrol pump, the mine cart, the mushroom (29 times), the ticket booth, the heap of luggage, the hay wagon, the old van.
- **6 stand only in stage 2:** the ship, the fat jar, the cactus, the palm (4 times), the carousel horse (2 times), the fallen tower.
- **10 are made but not in the game:** the rabbit, what follows you, the giant, the bus, the mole, the owl, the grandmother sheep, the stone hand, the camel, the gate of the sundial (all `HELD` in `tripo_list.py`, with the reason). They need moving parts, or parts of ours, cut and fitted.
- **Changed to fit:** the clock tower is 22 m tall, because Tripo's is stout. The van is 3.0 m tall, a little bigger than planned, so that it covers the hiding place behind it. The ship lies 1.7 m deep in the sand, because its keel is round. The tree and five scarecrows first came out pure white: the paint that lets them fade has a version for Tripo now. All six scarecrows stood with their backs to the player, because `yaw=180` was right for the telephone box and wrong for them. They are turned around (`yaw=0`).
- **Looked at by Claude:** the models of stage 1 in the game (village and meadow before and after, temple, cave and statue head with a free camera, the road while it played), the desert in nine frames.
- **All 29 models that stand in the game or in the desert have a picture now:** `tripo/<Name>/3-in-game.jpg`, taken in Play mode with a free camera, so not the view of the player. The proof page and the declaration show or link all of them. The game keeps the sixth scarecrow switched off until you have walked on and look away: for its picture it was switched on. No person has judged the models in play.
- **How it works:** `tools/blender/tripo.py`, `tripo_list.py`, the swap in `tools/world/Art.cs`, the paint in `TripoPaints` (`Foreign.cs`). See `docs/tech-spec.md`, and what we learned in `docs/tripo-list.md`. `node tools/check.mjs` fails when a Tripo model has no row with its link in the asset log, or when a page still says that there is none.
- **The list:** 31 numbers, 23 of them for the jam build (`docs/tripo-list.md`: sizes, prompts, what stays ours, and every step from the prompt to the credits). The pictures of the models in use have a row in the asset log. The pictures of the held models have none yet: they get it when the model comes in.
- **Other makers:** Tripo models stand in place of the well, the mushroom and the mine cart. The old files are still in the repository as stand-ins, so their makers stay in the credits.
- **The devlog tells it:** 011 (the telephone box) and 012 (the other 38), in `docs/devlog/`, with pictures in `site/devlog/`.
- **Measured on 2026-12-26:** the web build with all Tripo models and the three new places has 93.4 MB (it was 71.9 MB), where our limit is 95. **Not done:** the Windows build is older than all the Tripo models. The Arabic and Chinese names of the models in the credits are not checked by a native reader (`docs/texts-to-check.md`).

## Khaled's 35 points
- **Built:** all except the ones below. New this night: 13 (gate passage, bus board gone), 17 (in the grass the rabbit keeps its ivory and red scarf), 22 (the twin is lifted less out of the dark), 23 and 24 (crystals on the floor, solid pillars), 25 (ears, guests and seats in the bus).
- **First answer, not the last:** 16. The far distance is one dark haze, so the giant's light reads clearly in the gorge.
- **19 (the gorge) is built new** in the night to 2026-12-26 (top of this page). What is still weak there: plain blocks of stone, one way only.
- **Still open:** 15 and 16 (the plain ground and the flat path of the high grass, the field of view), 26 (voices: they will be made with ElevenLabs), and the rest of 32 (things without a meaning).

## State
- **Flicker:** two ways lay at the same height. Crossing ways now lie 2 cm apart. `Map.Gaps` and `Map.Flicker` measure it, `Map.NotSolid` lists things you fall through (`docs/tech-spec.md`).
- **Menus:** new, from Khaled's sheet `art/ui/menu-kit.webp`, cut by `tools/ui-kit.py`. The rules: `docs/art-bible.md`, "Menus". The names of the team and of the jam stand only in the credits.
- **Looking back:** hold Q, the right mouse button or the left shoulder button. One card teaches it. When the twin catches you, the view turns to it first.
- **The glide is switched off since 2026-12-26** (`Map.GorgeOld`), and its card with it. Khaled keeps the new gorge, so it stays off. With the switch on, the glide says that it is there (`d29ae1c`, Khaled had not noticed it): in the gorge a golden card in the upper middle says "New: your ears can carry you", with the key, until you have glided once (`Hints.cs`). Khaled has not seen the new card yet. Its Arabic and Chinese are not checked by a native reader.
- **The mouse:** never switch `MouseLook` off to turn the view, use `IsHeld`. A free mouse means "pause".
- **Two picture reviewers (AI), before the last fixes:** menus 7, village 6, road and bus 6, gorge 5, cave 5, high grass 4, the twin 3. Not judged again since.
- **Credits:** the game names the Tripo models that stand in it (`Texts.TripoModels`), and the eight other makers, all CC BY 4.0 (`LICENSE-ASSETS.md`).
- **Builds, made and measured on 2026-12-25 before five in the morning:** Windows runs (655 to 950 pictures per second at 1080p on an RTX 3080, no errors, no pink), 280.1 MB before zipping (it was 254.9 MB). The ZIP was measured later: 120.6 MB as Windows counts, 126,508,020 bytes (it was 109.7 MB). **The web build is older than the card for the glide,** the Windows build already has it. Web: 71.9 MB (it was 63.1 MB), 210 pictures per second, no errors. With the processor four times slower the first build of the night gave only 48 pictures per second, under our limit of 60. Cause: about 290 things are drawn one by one at the start of the village. Static batching, switched on for the web build only, brought it to 63 with the same size; the picture in the browser looks the same (`builds/check/browser-run.png`, seen by the builder). An ordinary laptop is still not tested.

## Not done yet
- **Open from the reviews:** the twin has gaps at ears and arms and takes no colored light. The stones of the gate passage read as smooth blocks. Rain falls inside the gate, the mill and the mouth of the cave. In the cave halos have no source and the moss is mint. A shirt on the washing line has loose sleeves. The giant has no texture. The floor of the bus tunnel has a roof material.
- The new builds: `World.shader` has more variants since stage 2, look at the size.
- New pictures for the website: most still show the game before the 35 points. The README shows the new pictures of the itch.io page since 2026-12-25 (`media/itch/`). No new key image.
- System requirements and launch instructions for the Windows ZIP are written (`submission/itch-paste.md`), but their numbers are an estimate until a laptop is tested.
- Not measured since the rabbit and the light became slower: the longest gap that a throw can cross. Waiting times and how often a blind run is caught (`Map.Fair()`) are measured with the true speed since 2026-12-26, in every place with a light. Every older number was too kind, because the tool still let the rabbit run 6 m/s.
- `main` was moved forward to `midnight-rain` on 2026-12-25 before five in the morning, after every check had passed (the task of the night asked for it). Moving `main` also publishes the website from `site/`, with devlogs 008 to 010.
- Nobody has judged the pictures again since the fixes.

## Checked
- By scripts: `node tools/check.mjs game`, the rule tests, the virtual player through the whole game and five side ways, caught nowhere. The pilot through stage 2 in 2:25, caught once, on the state between the two commits of the new light. `check.mjs game` on stage 1 passes after the change to `World.shader`, and its title picture looks as before.
- By looking at captures, before and after: menus, gate, grass, gorge, bus. Stage 2 in nine frames against Khaled's paintings, by a reviewer after the first of the two commits.
- **By a person: nothing of the night to 2026-12-25, and nothing of the night to 2026-12-26.** Not the new gorge, the figures in the cave, the road or the climb into the bus, and nothing of what came later that day. Not the menus, not the look-back key, not the catch camera, not the repaired mouse with a real mouse. No stranger has played the game, and no ordinary laptop is tested.

## Open for Khaled
**New since 2026-12-26:** what only he can judge stands at the end of the first section. The two questions of the night are answered: the glide stays off, and it always gets into the bus, also after a perfect game (his order for the story has it in the aisle). The older decisions and what to do together are in `docs/for-khaled.md`: play it, choose the voices. The devlog question is answered by the event page (2026-12-26): text and screenshots count. So is the one about the 100 MB: they are the limit for a web ZIP, and no size is named for a Windows ZIP behind a link. The same page says that players play the web version on the event site, so the web build needs the same care as the Windows one (`submission/checklist.md`). The form opens on 1 January. What `docs/for-khaled.md` says about stage 2 and its film is from before the remake.

## Next step
1. **With Khaled:** he plays the gorge with the walkways that fall, the cave, the road with the old planks, the four lines and the ending, with a real mouse and with headphones. Only he can say how it feels. Then he rewrites the four lines, if he wants, in `docs/texts-to-check.md`.
2. **The ten Tripo models that wait.** Khaled wants to try Tripo Studio's own tools on them (Segment, Fill Parts, Rig) and will send new files. Then they are fitted: parts that move, or parts of ours.
3. **With Khaled:** he watches stage 2 and says what to improve.
4. **Alone:** the one stretch of the high grass (hiding place 2 to 3) with up to 3.5 s of waiting. Then the twin, the plain stone of the new walkways, and the ground of the high grass (15).
5. **Last:** the builds (with the web build measured with its 23 Tripo models), the trailer with the film of stage 2, the voice over and the gameplay video.
