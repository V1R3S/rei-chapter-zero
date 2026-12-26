# How the game is built

For Claude Code. In this file "you" is Claude Code. Written by Claude in chat on 2026-12-23, together with the build guide. Changed the same day for the new direction: five places, a follower and a bus, no dash. Since the evening of that day all five places run in Unity, made of cubes. Where the real project says something else, the project wins, and you correct this file.

## Read in this order

1. `AGENTS.md`, `docs/handoff.md` and `docs/plan.md`: the rules, where we stopped and the current gate.
2. This file: how the parts fit together.
3. `docs/game-design.md`: rules, numbers, map, light, camera, texts.
4. The file of the current gate in `docs/steps/`: what to build now, with the exact settings.

## Seven gates

Khaled’s rule from 2026-12-23: test first, then commit. Nothing is final before its gate has tested it. That means the story, the look, the name and every number.

- Work only on the current gate in `docs/plan.md`.
- A gate is passed when its "Done when" boxes are checked. Boxes that need a person stay open until Khaled says they are done. Never check them yourself.
- The six answers in `docs/pitch.md` are provisional: Claude chose them in the night to 2026-12-24, and Khaled can change them.
- If a gate fails, the step file says what to change. Change the game while it is cheap.

## The project today

Checked in commit 65cd725.

| What | Value |
|---|---|
| Unity | 6000.6.9f1, project in `game/` |
| Render pipeline | URP 17.6.0. Assets in `game/Assets/Settings/` |
| Input | Input System 1.20.1. Our own map is `game/Assets/_Rei/Settings/Hero.inputactions` with Move, Jump, Look and Pause. The key that looks behind (Q, right mouse button, left shoulder button) is read in `MouseLook.cs` itself. `game/Assets/InputSystem_Actions.inputactions` is Unity’s sample |
| Web template | `game/Assets/WebGLTemplates/` is ours. Keep it |
| Our folder | `game/Assets/_Rei/` with `Art`, `Audio`, `Prefabs`, `Scenes`, `Scripts`, `Settings`, `UI`. `Scenes/Test_Move.unity` is the first test room |
| Builds | Since 2026-12-24 the Windows download build is the main one (`builds/windows/`, checked by `node tools/windows-check.mjs`). The web build stays and must keep working (`node tools/check.mjs web`, `node tools/browser-check.mjs`) |
| Picture settings | Windows, WebGL and the Editor all use our own level "Web" (`Web_RPAsset`, `Web_Renderer`): shadows for one extra light, map 2048, distance 140 m, none from the moon, HDR, MSAA 2x. Unity’s level "Mobile" would drop the shadows of the giant’s light, and Unity first gave a Windows player another level: now every build has the look of the pictures Khaled judges. `Quality.cs` makes the picture coarser by itself on a slow computer, or as the player sets it on the title ("Picture") |
| Tools | `tools/check.mjs` (repo, game, web), `tools/windows-check.mjs`, `tools/browser-check.mjs`, `tools/serve-web-build.mjs`, `tools/protect-unity-files.mjs`, the skills in `.claude/skills/` (list in `AGENTS.md`), the agent `art-reviewer` |

## Packages

- **Cinemachine 6.6.0** for the camera and **ProBuilder 6.1.4** for the grey boxes, added in step 2. In this Editor Cinemachine 3 has the version number of the Editor.
- **Test Framework 1.8.0** was already there. Our Edit Mode tests are in `game/Assets/_Rei/Tests/`.
- Ask Khaled before any other package.

## Folders and scenes

- `Scripts/` gets the sub-folders `Game`, `Hero`, `Light`, `World`, `Feel`, `UI` and `Editor`. `Art/` gets `Models`, `Materials`, `Shaders` and `Textures`.
- `Scenes/Game.unity` is the only scene in the build. Nothing loads while you play, so nothing can stutter or fail to load in a browser.
- `Scenes/Game.unity` has all five places. One file in `tools/world/` builds each of them: `Village.cs`, `Meadow.cs`, `Gorge.cs` (with `Ledges.cs` for the narrow ways since 2026-12-26), `Cave.cs`, `Road.cs`, `End.cs`. **`tools/world/all.sh` builds everything in the right order**, about one minute. `all.sh finish` does only the steps after the places, `all.sh rules` only the last ones. Then check with `Map.Links()` (nothing empty) and `Map.In(n) + Map.Logic()` (nothing floats, sticks or blocks the way).
- **One switch brings the old gorge and the glide back:** `Map.GorgeOld` in `tools/world/Gorge.cs`. Khaled switched them off on 2026-12-26 and decided later that day to keep the new gorge. Set it to true and run `tools/world/all.sh`. It decides what `Map.Gorge()` builds (the narrow ways of `Ledges.cs`, or the rising air and the torn rope bridge), the way of the virtual player, where the light looks, if a place gives the glide (`Place.canGlide`, set in `Rules.cs`), and if something follows you there. Without `canGlide` the golden card never comes. It was built once with the switch on, in the night to 2026-12-26, and not again since two walkways give way. Stage 2 does not ask this switch: its bone sea still gives the glide.
- **Three more switches, one line each, at the top of a script of the game** (since 2026-12-26): `LooseSlab.On` (false: the loose slabs only look loose), `WeakCover.On` (false: weak cover holds for ever), `Thoughts.On` (false: none of the five lines comes, nothing waits for one, and the last picture is 0.5 s shorter). They are constants: change the line and let Unity compile. The map need not be built again.
- `await Player.Run("whole")` plays the game from the first street to the end screen through every gate. `careful3` plays only place 3, `film3` takes a picture every 1.5 seconds of it, `whole2` and `whole3` begin in place 2 and 3, `gates` takes pictures around the gates, `photo3` takes them without clock, lives and the card. A second word chooses another way: `careful5 wagons`, `careful3 air`, `careful1 forest`, `only4 pillar`. `Player.Run("stand name x,z,yaw,pitch; ...")` puts the hero on any spot, turns the view (180 looks back) and saves `stand-name-0.png`; a name that starts with `lit` puts the light on the hero. `stand3 name x,z,yaw,pitch,height` does it in place 3. `idle` stands still for 40 seconds at the start of every place: nothing may happen. `meet` plays the first meeting with the follower, with pictures. `cave` checks the six promises of the cave: the real one does not move before you have passed it, not while you are near it and not while you look at it, looking at one of the figures does not hold it, and after a catch it stands where it should. `ledge` checks the gorge: the rabbit does not run over an edge while you hold the key for looking behind, a throw still works, and a fall takes less than two seconds. New since 2026-12-26: `loose` runs the whole gorge twice without stopping, then stands on the first loose slab: it must drop 1.5 s after the crack, the rabbit must be back within two seconds and every slab with it. `weak3` and `weak5` stand behind each piece of weak cover of the gorge and of the road: it must hide the spot, creak, fall, let the light see the same spot, and stand again when the rabbit is put back. `pace3` runs the gorge with a blind light and writes for every stretch how long the model of `Time.cs` thinks it takes and how long the rabbit took. `thoughts` is `whole` with a picture of each line in its gate, and says how long it was there, how often the rabbit was caught meanwhile, how far what follows walked and if the light was on the rabbit. `thoughtsstill` is the same, but it stands still behind every gate until the line is gone. `bus` plays the last metres and the drive out, `bus5` the same with five lights. The careful player holds the look-back key while it waits for the light and the follower is nearer than 10 m. Without that it was caught in the gorge. A run is no game: since 2026-12-26 it puts the best result and the number of finished games on this computer back to what they were. `careful3 air` goes the same way as `careful3` as long as the old gorge is off.
- About the village: `tools/world/` builds and measures it, and has a virtual player: walks all three ways, checks the camera, and a wild one that looks for holes. `Map.Shade()` measures how much of the ground the lamp cannot reach, and draws it. Use the same for the next places. The shapes are plain meshes that share their data, because ProBuilder’s own data made the scene 66 MB instead of 11. To edit one by hand: select it and choose ProBuilderize.
- `Scenes/Test_Move.unity` and `Scenes/Test_Follow.unity` are test rooms. They are not in the build.
- `Scenes/Stage2.unity` is stage 2, a test scene of its own. It is not in the build either, see "Stage 2" below.

## How the look is made

1. **Blocks.** `tools/world/` places invisible boxes. They carry you and hide you. All measured ways and shadows are true for them.
2. **Models.** `tools/blender/models/*.py` builds every model from code, and `tools/blender/build.py` exports it to `Art/Models` with a picture of each one in `builds/check/models/`. `Put("Well", art, ...)` in `tools/world/` sets it on its block. The colors sit on the corners of the mesh, so all models share the material `Paint` (`Paint_Wind` bends, `Paint_Ground` and `Paint_Solid` are never cut away at the lens, `Paint_Whole` goes away as one thing when it stands alone between camera and hero, `Paint_Giant` stays dark in the distance). Since Midnight Rain every corner also says which of 24 material layers it is made of (`mat=` in `kit.py`, or by its color name; stored in uv). Round wood (trunks, branches, poles, logs) wears bark, never planks, and a mixed color keeps the material of what it was mixed from (`kit.py`). The rabbit and its twin are built with a skeleton (`models/toys.py`, `build.py` exports them rigged as `Rabbit.fbx` and `Twin.fbx`).
   **Models of other makers** (`Art/Models/Foreign_*.fbx`, list and credits in `LICENSE-ASSETS.md`) come in through `tools/blender/foreign.py` and `foreign_list.py`: each keeps the picture its maker painted, shrunk to 1024 points, and `sheet` paints the many pictures of one model again onto one. `PutForeign` in `tools/world/Foreign.cs` sets them into a place, with a material of `World.shader` that has `_Textured` on. They replace the look of something that already stands there or stand where nobody can go: they never add cover.
   **Models from Tripo 3D** (`Art/Models/Tripo_<Name>.fbx`, the proof is `tripo/README.md`) come in through `tools/blender/tripo.py`, and `tripo_list.py` holds the link, size and number of triangles of each. The script reads `tripo/<Name>/original.glb` (not in Git), joins its points, makes a small copy, and bakes the color and the dents of the big one onto it: `Art/Tripo/Tripo_<Name>_Color.png` and `_Normal.png`, 1024 points (2048 for the clock tower and the tin ship). What stands in `HELD` in `tripo_list.py` is made only when it is named. `Art.cs` does the swap by itself: when `Tripo_<Name>.fbx` exists, it is the body of `<Name>`, and from the old file only the parts with a name of their own stay (the receiver of the telephone box still swings). That works for our stand-ins and for `Foreign_` models. `TripoPaints` in `Foreign.cs` gives each one its material of `World.shader`: how wet, dull and mossy it is. `Map.Tripo()` says how often the open scene shows each of them. The block under the model does not change.
3. **Crafted meshes.** What must fit a block exactly is computed from it: `Craft.cs` makes stone walls, cobbles, asphalt, cliffs and the grass that hangs over an edge, `CaveRock.cs` the walls and ceilings of the cave. Up to 3.1 m above the floor its slabs stand out by 27 cm at most, so hero and camera never sink into them. They are saved in `Art/Craft/` (`MeshShelf.cs`, binary files).
4. **Colors.** `Paints.cs` is the only place with material colors. They come from `art/palette.json`, the reasons are in `docs/art-bible.md`.
5. **Night and weather.** `Night.cs` sets the teal sky with rain clouds, the moon, the thin mist and the drifting banks (clear around the hero; since 2026-12-25 one dark haze, `mistBank` `#23485a`, `bankHides` 0.66, so the distance is never brighter than the ground at your feet), vignette and bloom, and bakes `GroundShade.exr`: the soft dark under things. `Weather.cs` makes the rain (one mesh: 3000 streaks and small crowns where a drop lands, `Rain.shader`; no drawn rings and no specks around the camera any more; no rain falls under a roof, because `GroundShade` knows where the sky is open, but it still falls inside the gate, the mill and the mouth of the cave), the golden beam over the bus (`GoldBeam.shader`, half as strong since 2026-12-25; `GoldBeam.cs` tells the world where it stands, so wet ground glints a little in its color) and a soft shine around every lamp (`Shine.shader`, without a drawn streak on the ground). Tone mapping is Neutral. The strength of the wetness, the puddles and the rings is one line in `Night.cs` (`wet` 0.7, `puddles` 0.3, `rings` 0.4). The camera cuts nothing nearer than 0.1 m: the follow camera writes that number in every frame (`Rules.cs`), so a number on `Main Camera` itself changes nothing. The ground did not flicker because of the depth, but because two ways lay at the same height: see "Ground that flickers" below.
6. **Shaders.** `World.shader` for everything: it lays one of 24 real materials on every surface from three sides (two texture arrays, `Art/Textures/Layers_Color.png` and `Layers_Shape.png`, made by `tools/blender/textures.py` from CC0 sets of Poly Haven), tinted by the color of the corner, and adds wetness, puddles with rings (only under the open sky and never on grass), moss, the mirror of the sky, the eight nearest lamps and the giant’s light. Wet ground only glints, and a lamp lies in it as a short soft smear: the numbers are weak on purpose, because strong mirrors hid the giant's light. The rim of the giant's pool of light is ragged and drifts (noise in the same shader), but the rule in `LightSight` stays the clean cone. `Sky.shader`, `Water.shader` for river, waterfall and pond, `Cloud.shader` for the fog banks of the gorge (nothing uses it since the clouds are gone), `Mist.shader` for the sea of mist, `Updraft.shader` for the rising air that lifts you in the old gorge (only with `Map.GorgeOld`; thin pale lines that climb, thinner near the lens, no bands, leaves or sparks; the rule behind it is called `WarmAir`), `Shadow.shader` for the dark spot under the hero, `Speck.shader` for dust at the feet, sparks and chimney smoke, `Rain.shader`, `GoldBeam.shader`, `Shine.shader`, `Ghost.shader`.
7. **The giant's beam** is not an object. `Haze.hlsl` computes for every pixel how much of the lit air lies between the camera and what you see there. So the beam never cuts through a wall with a hard edge. `LightBrain.ShowBeam()` tells it where the lamp is and where the beam ends (six feeler rays). A new shader that should lie behind the beam needs the line with `Haze(...)`.
8. **What covers the hero.** Nothing dissolves into dots any more. `Ghost.shader` draws the hero as a pale shape through whatever stands in front of it, and `SeeThrough.hlsl` only cuts away what hangs within 0.85 m of the lens, with one clean edge (never the ground you stand on), and the face of thick rock the camera looks out of. `CameraRig` still decides: over a house, or closer. Under a roof (`Roof.cs`: market hall, tree house) the camera ducks to 2.1 m and looks out from below it.
9. **The hero behind grass and edges.** `Through.shader` marks where grass or the ground covers the hero, empties the depth there, and after the hero lays a thin green veil over it (`#2f5a48`, a fifth; three materials, set up in `Actors.cs`; `HeroLook` tells it when). So behind an edge of the ground and inside tall grass you always know where you are, and the rabbit keeps its ivory and its red scarf. Before, it was a flat grey shape (Khaled, point 17).
10. **Walls that move** (wagons, sails, doors) have a kinematic body, added at the end of `Map.Rules()`. Never switch colliders off and on many times a second, also not in a test: the physics lost the floor of the cave that way. `HeroMove.HoldUp` carries the hero for a second at every gate, `FallZone` brings back whoever falls more than 40 m, and `Player.Run("switches")` tests 600 changes.
11. **The lens answers.** `CameraFeel.cs` runs after `CameraRig` and only changes the angle of the lens: while the light sees you it closes by 2.5°. A jump, a glide or a landing no longer change it. The camera itself never shakes.
12. **Slabs of rock.** The rock of the cave (`CaveRock.cs`) and the cliffs of the road (`Cracked()` in `Craft.cs`) are thick slabs with dark cracks between them. Every point of a slab knows where its slab looks to and how far out its front is (`Clay.wall`, stored as uv, material `Paint_Slabs`). `World.shader` draws a slab only when the camera is in front of it, so you never see the thin sides of slabs from behind. `MergeSmallParts.cs` keeps this number for `Paint_Slabs` and throws it away for everything else. Around the mountain lies a dark skin (`Shell()` in `Cave.cs`, material `Paint_Shell`), and what lies behind the rock the camera stands in is painted in the one dark color the far end of the cave fades into (`BehindTheRock` in `SeeThrough.hlsl`, `_ReiInsideFog`), so you never look out of the world.
13. **The camera and thick rock.** In the cave `CameraRig` tests a wide line to the hero, lifts itself in two steps at most and never cuts holes into rock. With a wall right behind the hero it steps back **into the rock**: rock is painted only on its outside, so from the inside you look through it (`CameraRig.IsInRock`). `LooksOutOfRock` asks if the way to the hero and both sides of the picture come out of the rock into the same room, `CutRock` tells the shader which face to cut away (`_ReiRockA`, `_ReiRockB` in `SeeThrough.hlsl`), or you would see the sides of its slabs. The list of rocks is written by `Map.Rules()`. `Map.Rock()` prints for every distance what the camera would see. `Follower.FindPlace` lets the follower stand only on ground, never nearer than 2.6 m to the lens.
14. **The camera knows what comes.** `CameraRig` looks where the hero will be in 0.75 seconds and starts to move before a wall is in the way. It comes closer softly (0.26 s) and only jumps when something has been in front of the hero for more than 0.1 s. It leaves the picture alone as soon as the hero is in the bus (`HeroMove.IsInside`).
15. **Close to a wall** `HeroNear.cs` takes the hero out of the picture (only its shadow stays) as soon as the camera is nearer than 1.45 m to its head, so nobody looks into it from inside. A door of a gate always counts as a wall for the camera, however narrow it is. `Player.Run("grid1")` to `grid5` stand on every spot of a place, look in four directions and count the bad views.
16. **The mine door** is the only gate with `creeps` (metres per second) in `Gate.cs`. `IsOpen` tells the virtual player when there is room below it.
17. **"The night won"** is a small scene with its own camera at house 8, built by `Map.MakeLostNight` in `End.cs`. `GameFlow` enters the village for it and then goes back to the place where you were.
18. **Letters.** `Map.Fonts()` makes the three fonts. It moves every letter to the middle of its line and gives all digits the same width. New texts in Chinese need a new run of it.
19. **The people in the bus.** Eight dark heads (`Rider_1` to `Rider_8`) sit behind its windows. `BusRiders.cs` shows as many as you have lights. In the film of the drive out the guests are cloth and the seats leather (`Guest_1.fbx` to `Guest_8.fbx`, `Bus_Inside.fbx`), and the ears of the two toys ride along with the bus (`ToyRig.RideAlong`, `IsInside`): without that they were torn behind it.
20. **Menus.** They are sewn from the pieces of one sheet that Khaled made (`art/ui/menu-kit.webp`): a panel, a ticket, two lanterns, a seam. `tools/ui-kit.py` cuts them out, moves their colors to those of `art/palette.json` and writes `UI/Pieces/Kit_*.png` and `Lantern_*.png`. A piece that gets wide repeats its middle, or its stitches would get long. `tools/blender/ui.py` only paints the button of a slider, its thread and the logo of the night. `Screens.uss` cuts and stretches the pieces, and the comment at its top says the rules (they are also in `docs/art-bible.md`): one golden ticket on each screen, every other button the same ticket in night-blue. The golden one is the start on the title and the button with the focus everywhere else. `Screens.Cross` puts a round place to click over the red cross in the corner of a sheet: it closes it (pause: continue, end card: back to the title). The team and the jam stand only in the credits. `Texts.TripoModels` is the list of models made with Tripo 3D, in all three languages: the credits show it, and it names only what really stands in the game. The logo swings softly (`Screens.Swing`), without the two strings it had. `TitleView.cs` makes the world behind the title soft (a blur, `Settings/TitleBlur.asset`) and does nothing to the camera, which stands still (a swaying view made the ground restless; the giant’s light and the rain move); with the first click it clears in 0.9 s. The mouse takes the focus when it moves. "Start again" asks once. The screen is 1080 units high and at least 1240 wide, so a narrow window never cuts anything off. `LightsLeft.cs` shows the eight lives as lanterns on a cord: hidden while you play, down for 4.5 seconds when you lose one. `Star.cs` draws the stars of the end card. `Hints.cs` shows the two cards: hold Q to look behind you (in the corner, after `GameFlow.Noticing` has ended, 8 seconds at most) and hold Space to glide (golden, in the upper middle, classes `hints-middle` and `hint--new`, from the moment `HeroMove.canGlide` is on until the player has glided for 0.5 s in all). The second one does not come while the glide is switched off.
21. **Toys that move by code.** `ToyRig.cs` finds the bones of a toy by name and turns them each frame; ears, scarf, key and tail hang on springs. `HeroLook.cs` makes the run, the jump and the landing from it (standing still and looking behind you, the rabbit turns around: `HeroMove.Facing`), `ToyActs.cs` the eight idle acts and the four scared ones when hiding, `Follower.cs` the ten poses of the twin, `TwinStance.cs` the quiet ones it takes in the cave (three for the real one, a fourth for a figure that leans on a wall), `ToySits.cs` the two toys in the bus. `ToySits.LookRoundAt(point, seconds)` turns the rabbit at the window round over its shoulder: hips 20, chest 22 and head 68 degrees, the head first and the body after it. `LookAhead` turns it back. `Likeness.cs` is a figure that looks like the twin and never moves: it is put into its pose once and then baked into one fixed mesh without bones. Nine stand in the cave (`CaveLikenesses` in `Cave.cs`) and one in the aisle of the bus. They grow with the real one when a light is lost, and like the real one they are not drawn when the lens comes nearer than 1.7 m. A model with the same bone names can replace the stand-in (`docs/tripo-list.md`).
22. **The giant is alive.** `GiantLife.cs` turns its head with weight, opens and narrows the lids of its lamp, moves shoulders and fingers and lets dust fall. It only shows what `LightBrain` decides: no rule reads it.
23. **Who lives in the windows.** `Dweller.cs` plays a shadow play behind a lit window: somebody sews, rocks or winds a clock, stops, and slowly turns the head to you. Built by `Map.Effects()`.
24. **The drive out** is a film in four pictures (`Ending.cs`): from the road (it is empty since 2026-12-26, the twin does not stay behind any more), out of the back window, the seats, and the last look. With a lost light the twin sits down in the empty seat (`guest`). With all eight it stands at the end of the aisle after the greeting (`guestStands`), and they greet one more round while it stands there. **The last look** (`Ending.LastLook`, "Camera of the last look" in `End.cs`): a cut to the rabbit at its window, 0.8 s, then it turns round to the twin in 1.3 s (`ToySits.LookRoundAt`), 1.5 s of looking and 0.5 s more for the fifth thought (`ForTheThought`, only while `Thoughts.On` is true), and the picture closes. With a lost light the seat of the twin is behind this camera, so you see only the rabbit. The tunnel is 360 m long since then (270 before): the film got more than four seconds longer, and the bus had driven out through its end. `Screens.cs` lays the two dark bars over it 1.9 s after the hero has reached the door, when the door shuts, and shows the sentence about the seats in the lower one from 10.1 s on to the end of the film. `GameFlow.SkipsFilm` lets you skip it by holding a key. In the bus `_ReiRainFrom` keeps the rain outside the windows.
25. **What gives way** (since 2026-12-26). `LooseSlab.cs` is one slab of a walkway: it cracks when it carries the hero, trembles for 1.5 s, switches its floor off and drops. `LooseWalk` in `Ledges.cs` lays them in a row, no slab longer than 2.5 m. `WeakCover.cs` is a set of planks that stops the light like every cover. It asks in every frame if its own wall stands between the hero and `LightBrain.Lamp`, not more than 4.5 m away, and counts only then. After 5 s (`holds`, a field in the Inspector) it switches its wall off and falls over, or falls into the deep where it stands at an edge (`dropsAway`). `WeakBoards` in `Ledges.cs` builds it for the gorge and the road from the model `Gate_Board`, without the golden sign, 1.35 times its size. Both come back with `HeroMove.Teleported`: after a catch, after a fall, and when a place starts. What follows the hero walks on the trail and needs no floor, so nothing of this stops it. `SafePlace` never takes a loose slab.
26. **What the rabbit thinks** (`Thoughts.cs`, since 2026-12-26). `Gate.Entered` brings the line of a gate, once in a game, on the layer `Hints`, with the class `thought` in `Screens.uss`. It stays 1.3 s and 0.06 s for each letter of its English text, and fades in the last half second. When the next place begins and the line is still there, `Thoughts` holds the light and the follower (`IsHeld`) until it is gone. It keeps its hands off while `GameFlow.Holds` is true: then a catch is being shown, and that one lets go of them itself. **The fifth line comes in the bus:** `Ending.RabbitLooksRound` calls `Thoughts.ThinkInTheBus`. The class `thought--film` puts it into the picture just above the low bar, and nothing waits for it. **A voice needs no new code:** a sound with the name `thought_1` to `thought_5` in `audio/cues.tsv` is played with its line (`thought_1_ar` and `thought_1_zh` for the other languages, if they are missing the English one), and the line stays until half a second after the voice. The last picture closes 3.3 s after the fifth line comes, and waits up to 5 s longer while the line is still there (`Thoughts.IsThinking`), so a voice is not cut off.

`Map.Look("name", "x,z,height; ...", "yaw,yaw", "Village")` takes pictures through the camera of the game without playing. The last word is `Village`, `Grass`, `Gorge`, `Cave` or `Road`. `Map.At(x, z)` says what is at a spot. `tools/sheet.py` puts many pictures on one page. When something in a picture looks wrong: every standing picture and every series writes its `pose` into the log, and `Map.Pixel("<pose>", x, y)` lists everything that lies behind that spot of the picture (x and y from 0 to 1, from the left and from the top), with distance, name and material. Runs of the virtual player write `CAMERA JUMP` when the camera moves too far in one frame. `Map.EndEye()` finds a place for the camera of the end screen, `Map.EndHouses()` says which houses show a lit window there.

**Languages and letters.** All texts are in `Texts.cs`, in three languages. `Fonts.cs` (`Map.Fonts()`) makes the font files. Run it again after every change of a Chinese text, because the file holds only the letters we use.

## Layers

| Layer | What is on it | Rule |
|---|---|---|
| `Cover` | Every box that hides the hero, also the wall of weak cover until it falls | The ray of the light tests only this layer. Only these objects cast shadows |
| `Ground` | Ground, ledges, stairs, rock towers, loose slabs | You can stand on it. It does not hide you |
| `Hero` | The hero | Never hit by its own rays |
| `Zone` | Triggers: rising air (`WarmAir`, only in the old gorge), falls, gates, and the box in the cave that says "you have walked past it" (`Place.followerPassed`) | Triggers only |

Grass has no collider. `Hiding` measures it itself: grass hides only who stands still in it. (`Hiding` can also be a cloud that stops the rays like a wall. No place has one any more.)

Glowing things (mushrooms, crystals, lamps) have a `Glow`. `Glows` sends the eight nearest ones to the shader. They throw no shadow. `Place.darkness` takes the moon away inside the mountain.

## Objects in the scene `Game`

```text
Game
├─ _Game        RunState, GameFlow, Texts, TestKeys
├─ _Sound       Voices, Sounds, PlaceSounds, RideSounds, and the ears (AudioListener)
├─ _Light       Giant (head, lamp), SpotLight, LightBrain, LightSight, BeamCone
├─ Hero         CharacterController + HeroMove + Trail, child "Look" with HeroLook
├─ Follower     Follower, its steps, FollowerSteps (footprints)
├─ Camera       CameraRig, MouseLook, Main Camera, CinemachineCamera
├─ World
│  ├─ Place_1_Village … Place_5_Road     each one with:
│  │     Blocks   the cubes: colliders, Cover and Ground. They stay for ever
│  │     Art      models on top of the blocks. No colliders
│  │     Zones    grass, rising air, falls
│  │     Light    the look points and the place of the lamp
│  ├─ Gates       four Gate objects between the places
│  ├─ Village lights   eight House objects, and their small lights for the view from far away
│  └─ Bus
├─ Effects     pooled particle systems
└─ UI          one UIDocument, from back to front: Hints and Thoughts, Veil, LightsLeft, Screens (Layers.cs)
```

Only the place you are in and the next one are active. A `Gate` switches them, moves the giant and changes fog, color and sound. The village lights are always active, except in the cave.

## Game flow

`GameFlow` owns the state and no other script changes it. `RunState` holds the numbers (place, lives, clock; in the code a life is called a light) and sends the events that everything else listens to. `GameFlow.Holds` is true while everything stands still because a catch is being shown, or because the hero climbs into the bus. A fall does not set it.

| State | What happens | Ends when |
|---|---|---|
| Title | The living village, the logo, "Click to start", settings and credits, in the Windows build also "Quit". No sound and no caught mouse before the click | The first click |
| Opening | 4 s. The windows of the bus switch on far below, then the light looks at the empty hut and its window dies. The hero cannot be caught | After 4 s, or any key from the second game on |
| Playing | The five places. A place with `canGlide` gives the glide in `GameFlow.Enter` (event `GlideGiven`). Since 2026-12-26 no place has it: `Map.GorgeOld` | The hero is in the bus, no life is left, or pause |
| Noticing | Inside Playing, once in a game: the first time something follows you and is nearer than 13 m, the hero is held, the mouse is not read but stays caught (`MouseLook.IsHeld`), light and follower can catch nobody, and the view turns to it (0.45 s), holds (1.1 s) and turns back (0.4 s) between two dark bars (`GameFlow.Notice`, event `Noticing`). Ordered by Khaled, the only time the camera is taken away while you play | After about 2 s |
| Caught | Everything stands still. If the follower did it, the view first swings round to it (0.26 s, `TurnToIt`). Then 0.15 s, the picture closes (0.25 s), a sign shows who it was, and you are back at the last safe place | After less than two seconds, or "Night won" |
| Night won | The last window of the village (`LostNight`): the light dies, and somebody else looks out. The place starts again with four lives, their lanterns come back one by one | 4.4 s, from the second time on a key skips it |
| Bus | First the climb (`GameFlow.DriveOut`), about two seconds: the view turns forward to the door and stays there, a hop onto the step, a moment, the dive. Meanwhile `Follower.SlipIn` brings the steps of the follower up the road to the door. Nothing can catch anybody any more. Then the door closes, and the bus drives out between the giant’s feet. The clock has ended at the door | Measured on 2026-12-26, from the door to the end card: 26.5 s with all eight lights (it was 22 before the last picture), 22.3 s with a lost light (it was 18). Or any key from the second game on |
| Ending | The view out of the back window and the seats. Khaled’s answer 6 decides the details | After the last seat |
| End screen | The village from above, and a card: up to three stars, time, best, "Play again", "Back to the title", "Chapter Zero. More is coming.", "Next stop: Borrowed Shade." | "Play again", or back to the title (also with the red cross) |
| Paused | Over Playing only. Time scale 0, every sound stands still, the mouse is free. Also when the tab loses focus or the browser gives the mouse back | "Continue" |

## What is on in each place

| Place | The hero can | Light | Follower | How you hide | Music layers |
|---|---|---|---|---|---|
| 1 Village | Run, throw, jump | Searches, slow | Off | Cover | 1 |
| 2 High grass | The same | Searches | On | Grass while standing still, the shadows of the mill | 2 |
| 3 Gorge | The same. (Also glide, with `Map.GorgeOld`) | Searches, six rounds. Never on the first bridge | On, from the mill behind you. (Off with `Map.GorgeOld`) | A rock, a sheet, the last post of the long bridge, the wall of the temple, a finger, a nail. Two sets of old planks for 5 s | 2 |
| 4 Cave | The same | Off | On. It stands at its place first (`Follower.BeginStanding`) and does not come through the door | Nothing | None: the music stops in the gate |
| 5 Road | The same | Searches fast, from hiding place 2 (z 442) on faster. After z 464 it comes right behind the hero | On, 1.1 times as fast and 12 m behind | Wagons, two walls, a car. Two barriers of old planks for 5 s | 4. From the middle (z 448 to 478) the strings rise and the drone comes in |

"Play again" lights all eight houses again, gives back all eight lives and starts at (0, 60, 1).

## The light, state by state

| State | Where it looks | Color | Changes when |
|---|---|---|---|
| Opening | At the empty hut, whose window dies after 1.6 s. It sees nobody | Pale green | After 3 s |
| Search | From point to point in the part of the place where the hero is | Pale green, a soft hum | The hero is in the cone, the ray reaches the ground under its feet (so dark ground is always safe), and no grass hides it → Suspicious. It also comes to a spot where somebody has stood in the open for 4 s, and looks there for 0.8 s (`LightMind.ComeAndLook`) |
| Suspicious | Stops. If the hero is gone, it comes back to the place where it saw something | Pale green, narrower, it trembles. Two notes | 0.2 s of light → Seen, times `Patience`. It is 5 in the first 41 m of the village, until the light has passed near a hidden hero. After that every place has its own (`LightPath.patience`): village 2, high grass 1.8, gorge 1.5, road 1.2. 0.8 s of nothing → Search |
| Seen | Follows the hero at 4.5 m/s | Red, a rising tone | 0.5 s of light in all, times `Patience` → Caught. Dark → Lost, but not before 0.5 s |
| Lost | The last place, then 6 m on in the direction the hero ran, then up to two hiding places near it | The red breathes and fades. A falling tone | Light → Seen. After 2.5 s, or 1.5 s where something follows the hero → Search |
| Away (after a catch) | The next look point, two ahead or more, that is at least 22 m from the catch. It cannot see anybody | Pale green | After 1.5 s → Search |
| Last sprint | Starts 2.2 m behind the hero at z 464. While you run, its edge stays 1.6 to 2.7 m behind you, so you see it. When you stop, it comes at 4.6 m/s | Red | The hero is in the bus |
| Off | In the gates and in the cave | | The next place begins |

Every speed at which the light moves, except the last sprint, is multiplied by `LightSettings.pace` (0.9 since 2026-12-25, together with the slower rabbit).

The light turns to the next part of a place only while the hero is hidden (`LightPath.At`). The light never asks where the hero is. It knows the part of the place somebody is in, and what it saw itself. No state lasts less than half a second, so nothing flickers. `LightMind` decides and has no scene, so its promises are Edit Mode tests. `LightBrain` shows it. The visible cone, the shadow and the rule are the same cone. Only the rim you see on the ground is ragged.

`Map.Fair()` in `tools/world/` plays every open stretch against this light and says how long you wait. `Map.Careful("safe")` does it for a player who watches. **Until 2026-12-26 it let the rabbit run 6 m/s, although it runs 5.4 since the day before** (`Speed` in `Time.cs`): whoever changes `MoveSettings.runSpeed` changes this number too. **In the gorge its light is one metre wider than the real one** (`Wider` in `Time.cs`): a throw carries the rabbit up to 1.3 m above the walkway, and up there the beam from high in front reaches further than the model thinks. It was measured: the model had the rabbit 4.9 m beside the beam and not lit, in the game it was 4.1 m beside it, in the air, and lit. `Map.Tune()` moves the look points until it is fair and prints them for the builder. With its last parameter `clean` (seconds) a start only counts as good when the rabbit is never in the light for longer than that: so the light is tuned for somebody who waits and watches. Choose the place first: `Map.In(3) + Map.Fair("gorge")`. Turning sails do not count there: nobody can rely on them. `Map.Tune("gorge", 900, 2.2f, 0.3f, 4f, "air")` also looks after a second way ("air" is a way of its own only in the old gorge). `Map.DarkOn("gorge")` says if every hiding place of a way is dark. The names of the ways: safe, fast, forest, grass, gorge, air, cave, road, wagons.

## The follower, state by state

| State | What it does | Changes when |
|---|---|---|
| Off | Is not there | The place says so |
| Stands first (only in the cave) | `Place.followerStands` says where. `GameFlow.Enter` then calls `Follower.BeginStanding` instead of `Begin`, and `FollowerMind.StandsFirst` is on (its state is `Hidden`). It has its body all the time, between two likenesses, and does not move. Its trail begins when the hero has been in `Place.followerPassed` | The hero is 10 m of way past it, and it is not in the picture → Walks |
| Walks | 4.5 m/s along the trail (times `Place.followerPace`: high grass 0.88, cave 1.24, road 1.1), turned to the hero, steps you can hear. It has **no body** while nobody looks, so nobody ever sees it walk: only its footprints (`FollowerSteps`), and an edge of the picture that darkens from 12 m on, a little more with every step (`Dread`, the vignette) | It is seen → Stands. Nearer than 1.2 m → Caught |
| Stands | Has its body again after 0.08 s, in a new pose. Does not move at all, not even its head. Silence | It is not seen any more → Walks |
| Caught | Goes back to `Place.followerRoom` behind the hero on the trail (15 m, on the road 12 m, in the cave 10.5 m), 1.5 s of silence. The trail is cut back to where the hero was put (`Trail.CutBack`), so it always starts on the way the hero came, never in front or beside. If the hero wakes up in the cave before the place where it stood first, it stands there again | After 1.5 s → Walks |
| Slips in (the door of the bus) | `Follower.SlipIn(door, seconds)` and `FollowerMind.Slip`: it comes to the end of the trail in the time of the climb, however far that is. Only its steps, the prints and a little dust, never its body. It cannot catch anybody | The film begins → Off |

Seen means: the hero looks towards it (the camera is turned to its side of the hero), it is inside the camera’s view with 5% room at the edges, and a ray from the camera or from the eyes of the hero reaches at least two of four points: its middle, its head and both sides. As soon as it is seen, one point is enough, so it does not flicker behind a post. The second ray is there for the moment when a hay ball stands between you and the camera. `Place.followerPace` makes it slower in the high grass and faster in the cave and on the road.

## Events

Plain C# events on `RunState`. Sounds, effects, camera and screens only listen. No gameplay script calls them directly.

- `PlaceStarted(place)`, `GlideGiven`, `Noticing(isOn)` and `BusCalls` (the last three on `GameFlow`; `BusCalls` comes when the hero steps out onto the road, and the bus honks once)
- `LightBrain.Changed(state)`, `FollowerStood`, `FollowerWalked`, `Caught(position, by)`, `HouseWentDark(index, lightsLeft)`
- `Fell(position)` for water and falls
- Static events, since 2026-12-26: `Gate.Entered(place)` (the hero has run into a passage, with the number of the place behind it), `LooseSlab.Cracked(position)` and `Dropped(position)`, `WeakCover.Creaked(position)` and `Broke(position)`, `Thoughts.Said(number)` (whoever has a voice for it answers how many seconds it speaks) and `Thoughts.Gone(number, seconds)`, `Ending.RabbitLooksRound` (the last picture: the rabbit begins to turn its head)
- `NightWon`, `LastSprint`, `BusReached`, `Ended(lights, seconds, isBest)`
- `PausedChanged(isPaused)`, `LanguageChanged(code)`

## Settings assets

ScriptableObjects in `game/Assets/_Rei/Settings/`. No number lives inside a script. (Three scripts of 2026-12-26 do not keep this: `LooseSlab`, `WeakCover` and `Thoughts` have their few numbers as constants at the top.) The start values are in `docs/game-design.md` and in the step files.

| Asset | Fields |
|---|---|
| `MoveSettings` | Exists. Run 5.4, throw 8.0, jump 1.35, glide, rising air. Its own tooltips explain every field |
| `FollowerSettings` | speed 4.5, start distance 15 (a place can say less), 1.7 times as fast while it is further away than that, catch distance 1.2, silence after a catch 1.5, room at the edge of the view 5%, loudness of the steps by distance |
| `LightSettings` | Exists, and its tooltips explain every field: how long you have, how it follows, how it searches for you, what it does after a catch, how it looks |
| `CameraSettings` | Exists. The rows of the camera table, following, gliding, the mouse, walls. One row for each part of the way, written by `Map.Views()` |
| `FeelSettings` | every number from the animation and effect tables in steps 11, 12 and 17 |
| `SoundBank` (in `Audio/`) | every sound with its group, loudness, distance and versions. Made by `Map.Sound()` from `audio/cues.tsv` |
| `TextTable` | the key and three columns from the text table |

## Sound

Scripts in `Scripts/Sound/`. They only listen: no rule of the game knows about them.

| Script | Job |
|---|---|
| `Voices` | Plays a sound once or as a loop, and is the only place that decides how loud it is: the file, its group, the distance and danger. 24 voices, never the same version twice in a row |
| `Loop` | A sound that goes on. Two voices take turns, see below |
| `Sounds` | What happens in the game becomes a sound: light, follower, catch, steps, ears, grass, doors, buttons. In the gorge the steps of the follower are 1.5 times as loud, and small stones go over an edge beside your foot (`gravel_edge`). A loose slab cracks (`stone_crack`) and drops (`stone_falls`), weak cover creaks (`bridge_creak`, the sound of the old bridge) and breaks (`wood_breaks`). It also plays the voice of a thought, as soon as there is one |
| `PlaceSounds` | Air and music of the five places, what moves in the grass, drops and breath in the cave. On the road the music pulls tighter from the middle on. In the bus only the rain on its roof is left, until the tunnel |
| `SoundSpot` | A thing in the world that you hear when you are near: a waterfall, the swing, a flag, the bell |
| `WagonSounds`, `RideSounds` | One rolling sound for each wagon. The waiting bus (its engine is heard from 95 m since 2026-12-26, it was 25 m) and the ride out |

- **Where the ears are:** at the hero, turned like the camera. What is left in the picture is left in your ears. Unity only finds left and right. How loud something is, we count ourselves: `(1 - distance / far)²`.
- **Danger first:** while the light is suspicious or sees you, or the follower is nearer than 7 m, the music gets 6 dB quieter and the wind 3.5 dB. Within 0.1 s, back in 0.7 s.
- **The grass** begins with your first step and ends 0.08 s after you stand still, because it is a rule and not decoration.
- **One clock for all music.** Every piece is 48 s long, so a new place takes over the tune where the last one was. The cave has no music.
- **What a browser cannot do:** no mixer effects, no `panStereo` (only sounds in the world have a side), and every file gets about 10 ms of silence in front. Unity only takes files with 44100 samples a second there, plays them too fast on a computer that uses 48000 and also counts their time wrong: `Voices.Rate` corrects both. A loop that simply starts again would tick. So every loop has a bit of its end in front and a bit of its beginning behind, and the next round starts silently, catches up with the old one and takes over while both play the same thing.
- **Memory:** sounds lie unpacked in memory, only then they start exactly on time. Music, air and the ride are only there while their place or the next one is near.
- **The original recordings** lie in `audio/raw/` on the computer of Khaled and not on GitHub (327 MB). `audio/licenses.csv` has the address and the checksum of each. The scripts in `audio/production/` cut and mix them. Three make sounds from noise, without any recording: `rain.py`, `gravel.py` for the small stones at the edges of the gorge, and `breaking.py` for the slabs and planks that give way. The game has 83 sounds with a name in 148 files, the music included.
- **From a WAV into the game:** `node tools/pack-sounds.mjs <folder>` writes the files and `audio/cues.tsv`, then `Map.Sound()` (also the last step of `tools/world/all.sh`) makes the `SoundBank` and hangs the `SoundSpot`s into the world.
- **Test:** `await Map.Heard("whole", 1f)` plays a run and writes to `builds/check/heard.txt` what sounds, how loud and from which side. In the Editor the virtual player runs faster than real time, so sounds overlap there that would not in the game.

## Clock, score and saved values

- The clock starts with the first key press and ends when the hero is in the bus. Show it as minutes, seconds and tenths.
- A result is better when its time is shorter. How many lives are left does not count. Stars: three under 120 s, two under 180 s, one for arriving (`Result.Stars`).
- `PlayerPrefs` keys: `best_lights`, `best_time_ms`, `games_finished`, sound, music, mouse speed, language and how fine the picture is in `Options.cs`. Call `Save()` when the end screen appears and when a setting changes.
- The clock is on the screen only when `games_finished` is 1 or more.

## Falls and the edges of the map

- Three fall zones below the gorge, four to five metres under the way (in the old gorge one, far below), one in every crack of the cave and one under the whole world: `Fell`, fade, back to the last safe place after 1 s. No life is lost.
- Two walkways of the gorge fall under the hero (`LooseSlab`). It is a fall like every other: measured, the rabbit is back on the ground after 0.85 to 0.87 s, and never on a loose slab (`SafePlace`).
- The sides of every place are cliffs, rock or deep mist. Nobody leaves the path, except over the shortcuts we want.
- `HeroMove.Teleport` puts the hero somewhere else (a catch, a fall, a test key). A jump that was just beginning ends there, and `Teleported` tells the follower to cut its trail back.
- `GameFlow` sets `Time.maximumDeltaTime` to 0.05: on a slow computer or in a long picture everything slows down together, so the light and the follower never gain on the hero.
- A catch by the follower during the last sprint also ends the red chase of the light.
- A gate closes behind you. Nobody goes back, and the follower comes in with you only where the table says so.

## The mouse and the pause

- `MouseLook` catches the mouse, and frees it when it is switched off. In a browser Esc gives the mouse back without telling us, so `GameFlow` reads a free mouse as "pause".
- So **never switch `MouseLook` off to turn the view yourself.** Set `IsHeld` to true, turn with `Face(...)`, and set it to false again. The scene in which the rabbit first sees what follows it did it the wrong way: a real player would have been paused in that moment. The virtual player has no mouse and never noticed. Stage 2 showed it (2026-12-25). Not tried with a real mouse yet.
- `Face()` also ends a look over the shoulder. While `IsHeld` is true the key does nothing. The climb into the bus uses it too.
- While the key is held, `MouseLook` sets `HeroMove.LooksBack`. Then `HeroMove.AwayFromTheEdge` looks before every step if it ends in a fall, and turns the step along the edge or stops it. Not in the air: a throw works as always.

## Stage 2

A scene of its own, connected to nothing and in no build. The design, and what of it is built, is in `docs/stage-2.md`.

- **Build it:** `tools/world/run.sh 'Map.Stage2()' 300` (`tools/world/Stage2.cs`). It copies `Scenes/Game.unity` to `Scenes/Stage2.unity`, switches the five places off in the copy and builds the desert in their place. So the hero, the light, the follower, the camera and the menus are the ones of the game. After a change in stage 1, build it again. Changes made by hand in this scene are lost then.
- **Play it:** open the scene and press Play. A pilot plays. F1 hands the rabbit to you and back, R starts again.
- **Scripts** (`Scripts/Stage2/`): `Stage2` says where the places begin and shows the last sheet, `Caravan` rolls one row of camels, `SoftSand` lets you sink, `Sandstorm` blows, `ClockHand` ticks. `Stage2Pilot` plays with a gamepad that does not exist (`InputSystem.AddDevice`), so the game cannot tell it from a person. It never teleports.
- **What the game's own files got for it:** `World.shader` can take shadows from a sun (`_MAIN_LIGHT_SHADOWS`), `Night.Storm` thickens the mist, `Follower.IsHidden` says that nobody can see it, `PlaceSounds.IsDry` silences the rain. In stage 1 all of them are off. The shader has more variants now: what that does to the size of a build is not measured.
- **Own settings:** `Stage2_RPAsset` (shadows of the sun, set only while the scene plays), `CameraSettings_Stage2`, `Sky_Stage2.mat`.
- **Every thing throws the shadow of its own shape.** `Put()` makes models without one, so `Casts` switches it on for every model that is not a dune, a heap of sand, the floor, the clock face or the lantern. The unseen blocks still hide you, but draw no shadow. What has no block gets a `MeshCollider` on `Cover`, so it stops the light in its own shape. The camels and the hand of the clock first hid you in a shade nobody could see. Fixed and seen in pictures, not yet by a person.
- **`SoftSand` sets the body to a depth, it never moves it by a step.** A step in every picture added up, and a rabbit that had stood on soft sand stayed under it for the rest of the run. More in `docs/stage-2.md`, "Three faults".

## Test keys

Only inside `#if DEBUG`. Never F5, F11, F12 or Ctrl, because the browser uses them.

- In `Test_Move`: `1` and `2` go back to the start without and with the glide.
- In the game: `1` to `5` jump to the start of that place with the right powers (no place gives the glide while `Map.GorgeOld` is off), `6` to the last metres before the bus.
- `9`: show the cone, the ray, the look points, the last safe place and the trail of the follower.
- `0`: nothing can catch you.
- A small line of text shows place, lives, clock and frames per second.

## Level data

- `tools/level-check/level.mjs` still has the old valley with the bridge and the dash. It is out of date until step 5a.
- In step 5a it gets the village: houses, walls, hiding places, look points, lamp. `node tools/level-check/check.mjs` then tests three things: every hiding place is dark, the first crossing is safe, nobody waits longer than 3 s. Add the grass and the road when they are built. The gorge and the cave have no fixed hiding places, so people test them.
- `check.mjs --json` prints the level, and the menu command `Rei/Build Grey Box` can build the blocks of that place from it.
- When Khaled moves something in the Editor and likes it: copy the new numbers into `level.mjs` and run the check again.

## Automatic checks

- **Level:** the menu command `Rei/Check Level` compares the scene with `level.json` (0.1 m) and tests every hiding place with rays to the legs, the middle and the head, on the layer `Cover`. That is stricter than the game, where only the ground under the feet counts.
- **Smoke test:** in Play mode, go through the five places and into the bus with the test keys. The end screen must appear and the console must stay empty.
- **Ground that flickers:** `Map.Gaps("Place_1_Village")` (`tools/world/Gaps.cs`) lists layers of ground that lie nearer than 2 cm to what is below them. `Map.Flicker("title", "0,1", "0,6,-6")` (`Flicker.cs`) takes three pictures a thirtieth of a degree apart and counts the points that pop, and can switch one thing off to find the cause. The cause we had: a path to a house lay at exactly the height of the street it crosses. `Craft.cs` now lays every way that crosses another 2 cm lower. At the title spot 1200 points popped before and 640 after, as many as without any paths: the rest is fine edges in an unsmoothed test picture.
- **Things you fall through:** `Map.NotSolid("Place_4_Cave")` (`Solid.cs`) lists everything bigger than 1.3 m that has nothing solid in it. Not each line is a fault: plants and flags are soft on purpose. A person decides.
- **Every change in the game:** `node tools/check.mjs game`. It also fails when more than 2% of the play picture is Unity's pink error color: a whole set of pictures was once taken with a broken shader.
- **The Windows build:** `node tools/windows-check.mjs` (add `build` to build it first). Started with `-rei-check FOLDER`, the exe begins the game, goes to the start of each of the five places, stands, runs forward with a virtual gamepad and writes pictures and `result.txt` (`Scripts/Game/BuildCheck.cs`; it sleeps for every player). The script reads the speed, the log and the share of pink, and copies the pictures to `builds/check/windows-*.png`. Open them: a script cannot judge them.
- **The whole map in pictures:** `Map.Sweep(n)` (`tools/world/Sweep.cs`) photographs place n through the player's camera, a spot every 6 m on every way, in four directions: sheets `builds/check/look-sweepN-NN.png` and `sweepN.txt`. `Map.Portraits("name", "Thing;Thing", "Village")` (`tools/world/Portrait.cs`) shows one thing from four sides. Fresh reviewers judge these, not only chosen views.
- **Tests in Play mode** (`tools/world/`): `Stuck.AtGate(5)` is caught at a closing gate, `Stuck.Again()` plays again and pauses, `See.Bus()` counts the bus windows you see right now, `Cost.Count()` counts what every place costs to draw. `clumsy1` to `clumsy5` play a place like somebody who never looks: also that player has to get through.
- **Speed:** `node tools/browser-check.mjs` plays a few seconds of the web build in a real browser with the real graphics card, also with a processor made four times slower.
- **Web:** after every gate, `node tools/check.mjs web`, open the build with `node tools/serve-web-build.mjs`, and look at the browser console.

## Speed and size

**Numbers of 2026-12-24, late evening, on one strong computer (RTX 3080). They are older than Khaled's 35 points: both builds must be made and measured again.**

| Build | Size | Speed | Notes |
|---|---|---|---|
| Windows (main) | 255 MB unpacked, **109.7 MB zipped** (level0 75 MB, Managed 35 MB) | 450 to 830 pictures per second at 1920 x 1080, measured by the exe itself in all five places | No error in its log. The jam's 100 MB are for a web ZIP. No size is named for a Windows ZIP behind a link (`submission/checklist.md`) |
| Web | 63.1 MB | 280 pictures per second, 64 with the processor four times slower (14.8 ms of work for each picture) | At the limit of 60, not safely over it. Only a few seconds of play are measured |

The old goal "web build under 60 MB" is cancelled: the limits are the ones in `AGENTS.md` (95 MB zipped). An ordinary laptop is still not tested, and no stranger has played either build. The older numbers follow.

**Measured again on the evening of 2026-12-24 with Midnight Rain** (rain, mist, 24 materials, the rabbit with bones): 280 pictures per second and 61 to 69 in three runs with the processor four times slower, 56.2 MB. That is at the limit of 60, not safely over it. Only the village was measured. `REI_PROFILE=1 node tools/browser-check.mjs` shows where the processor time goes: it is spread evenly, no single part stands out. `Quality.cs` makes the picture coarser by itself when a computer is too slow. The older numbers follow.

**Measured on 2026-12-24 with all models** on one strong computer (RTX 3080), with `node tools/browser-check.mjs` in the village: 280 pictures per second (1.6 ms of processor work for each), and 92 to 94 in four runs with the processor made four times slower. The build has 39.1 MB and loads in 1.3 s from the same computer. Without the sounds it had 29.8 MB. Unpacked in memory the sounds of the first place take 80 MB. With the cubes it was 14.5 MB and about as fast. A hidden browser window shows only 1 or 2 pictures per second: that is the browser saving power, not the game. An ordinary laptop is still not tested.

**What helped most:** the browser gets one order for every thing it draws, and the village had 1669 of them for one picture. `Scripts/Editor/MergeSmallParts.cs` makes one mesh out of all parts that stand close together and have the same material: 396 orders. It works on the copy of the scene that is built or played, so in the Editor every plank stays a thing of its own. What a script moves, switches or paints stays separate. Raise the number in `BuildCallbackVersion` when you change that file.

- One shader for the world (`World.shader`), so the SRP Batcher can do its work. Our own models share a few materials of it, and every model of another maker has one material with its one picture.
- The places have many models (`docs/assets-wanted.md`). Copies of the same model are drawn with GPU instancing, and small things disappear at a distance. Measure the frame rate in the browser after every place, not at the end.
- Only the active place and the next one are switched on.
- World objects are static. Trees and rocks use GPU instancing, or one combined mesh for each place.
- One light with shadows. Only `Cover` objects cast them. At most two more real lights, near the hero.
- Effects are made once and reused. Nothing is created or destroyed while you play.
- No `Find`, no `GetComponent` and no new lists inside `Update`.
- Textures: the two arrays with the 24 material layers, the ground shade, noise, and one picture of 1024 points for each model of another maker. Our own models need no texture of their own.

## Who can do what

| You can do it alone | Khaled must do it |
|---|---|
| Code, scenes, cubes, shaders, menus, settings | Play and say how it feels |
| Windows and web builds, captures, `look-check`, the level check | Find five strangers and watch them play |
| Cut, mix and build in sounds from recordings | Choose recordings and music, and listen: a script cannot hear |
| Run the Blender script on a model, import it | Make pictures in ChatGPT and models in Tripo, and say yes or no to each |
| Draft the store page, the devlog and the texts | Answer the six questions, approve the key image and the name |
| Prove each line of a checklist | Upload to itch.io, fill in the jam forms |

## Two ways to work

- **Step by step.** The normal way. One step in one session, with the prompt from the step file. Khaled tests, then the next step.
- **One long session.** Only when Khaled says "build as far as you can". Do steps 2, 3, 4 and 5 in cubes, one after the other. That sentence also allows the commits, but no push. After each step: commit, make a web build, write three lines about what to test. Then stop. Steps 6 and later need Khaled’s answers, pictures and models.
- In both ways: if a step’s "Done when" needs a person, write "waiting for Khaled" next to it in `docs/plan.md` and say it in your report.

## Nobody has tested this yet

- Only the movement and the camera numbers are measured in Unity. All others in this file and in `docs/game-design.md` are starting values.
- The five places, the follower, the last sprint and the clock are reasoning. A virtual player gets through all of it, and Khaled once (2026-12-24). The gorge, the cave, the road and the climb into the bus as they are since 2026-12-26 only the virtual player has played, and so are the walkways that fall, the weak cover, the four lines in the gates, the fifth in the bus and the last picture.
- Whether the places take 3 to 5 minutes together. The lengths are an estimate.
- Whether five places run smoothly in a browser on an ordinary laptop, and how the Windows build plays: only its own check has run it.
- Whether a throw can skip a gate (or a glide, if it comes back). Try it in step 5 from every roof and every tower. A quick line is a shortcut for experts. A way around a gate is a hole: make the side higher.
- `tools/blender/prepare_model.py` has run on a model made to look like AI output, not on a real Tripo file. The first real one, the telephone box, goes another way: `docs/tripo-list.md`.
- The Chinese and Arabic texts have not been read by a native reader.
