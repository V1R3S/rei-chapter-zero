# How the game is built

For Claude Code. In this file "you" is Claude Code. Written by Claude in chat on 2026-12-23, together with the build guide. Nothing here has run in Unity yet: where the real project says something else, the project wins, and you correct this file.

## Read in this order

1. `AGENTS.md`, `docs/handoff.md` and `docs/plan.md`: the rules, where we stopped and the current gate.
2. This file: how the parts fit together.
3. `docs/game-design.md`: rules, numbers, map, light, camera, texts.
4. The file of the current gate in `docs/steps/`: what to build now, with the exact settings.

## Seven gates

Khaled’s rule from 2026-12-23: test first, then commit. Nothing is final before its gate has tested it. That means the story, the look, the name and every number.

- Work only on the current gate in `docs/plan.md`.
- A gate is passed when its "Done when" boxes are checked. Boxes that need a person stay open until Khaled says they are done. Never check them yourself.
- The six answers in `docs/pitch.md` are proposals. Use the stand-ins (cubes) until Khaled accepts or replaces each one. Do not start gate 3 before that.
- If a gate fails, the step file says what to change. Change the game while it is cheap.

## The project today

Checked in commit da82880.

| What | Value |
|---|---|
| Unity | 6000.6.9f1, project in `game/` |
| Render pipeline | URP 17.6.0. Assets in `game/Assets/Settings/` |
| Input | Input System 1.20.1. `game/Assets/InputSystem_Actions.inputactions` is Unity’s sample: make our own `Hero` map instead |
| Web template | `game/Assets/WebGLTemplates/` is ours. Keep it |
| Our folder | `game/Assets/_Rei/` with `Art`, `Audio`, `Prefabs`, `Scenes`, `Scripts`, `Settings`, `UI`. Only `Scenes/SetupTest.unity` is in it |
| Web quality | WebGL uses level 0 "Mobile": no shadows for additional lights, render scale 0.8. Step 3 fixes this first |
| Tools | `tools/check.mjs` (repo, game, web), `tools/serve-web-build.mjs`, `tools/protect-unity-files.mjs`, the skills `check-game`, `look-check` and `handoff`, the agent `art-reviewer` |

## Packages to add

- **Cinemachine 3** (`com.unity.cinemachine`) for the camera, in step 2.
- **ProBuilder** (`com.unity.probuilder`) for the grey boxes, in step 2.
- **Test Framework** (`com.unity.test-framework`) only if you write the automatic checks as tests.
- Take the version that fits this Editor with the Unity plugin’s package guide. Do not guess a version number. Ask Khaled before any other package.

## Folders and scenes

- `Scripts/` gets the sub-folders `Game`, `Hero`, `Light`, `World`, `Feel`, `UI` and `Editor`. `Art/` gets `Models`, `Materials`, `Shaders` and `Textures`.
- `Scenes/Game.unity` is the only scene in the build. Nothing loads while you play, so nothing can stutter or fail to load in a browser.
- `Scenes/Test_Move.unity` and `Scenes/Test_Light.unity` are test rooms. They are not in the build.
- Remove `SetupTest.unity` from the build list when `Game` is in it.

## Layers

| Layer | What is on it | Rule |
|---|---|---|
| `Cover` | Every box that hides the hero | The three rays of the light test only this layer. Only these objects cast shadows |
| `Ground` | Ground, ledges, stairs, the bridge | You can stand on it. It does not hide you |
| `Hero` | The hero | Never hit by its own rays |
| `Zone` | Triggers: warm air, water, prizes, the line at z 108 | Triggers only |

## Objects in the scene `Game`

```text
Game
├─ _Game        RunState, GameFlow, Texts, Sounds, TestKeys
├─ _Light       Giant (head, lamp), SpotLight, LightBrain, LightSight, BeamCone
├─ Hero         CharacterController + HeroMove, child "Look" with HeroLook
├─ Camera       Main Camera, CinemachineCamera, CameraRig
├─ World
│  ├─ Blocks    the cubes from level.mjs: colliders, Cover and Ground. They stay for ever
│  ├─ Art       models on top of the blocks. No colliders
│  ├─ Houses    eight House objects (window, state), the empty hut
│  ├─ Prizes    three Prize objects
│  └─ Zones     warm air, water, bridge line
├─ Effects     pooled particle systems, footprints
└─ UI          one UIDocument
```

## Game flow

`GameFlow` owns the state and no other script changes it. `RunState` holds the numbers (run, lights, clock) and sends the events that everything else listens to.

| State | What happens | Ends when |
|---|---|---|
| Title | The living valley, the name, "Click to start". No sound before the click | The first click |
| Opening | 4 s. The light looks at the empty hut and its window dies. The hero cannot be caught | After 4 s, or any key from the second game on |
| Playing | Run 1 to 3. The hero moves, the light searches | A prize is touched, all houses are dark, or pause |
| Prize | 0.1 s stop, burst, a big 0, then the flight back in 1.5 s. The clock stops | The flight ends, or any key |
| Night won | The screen "The night won". The run starts again with four lights | 2 s |
| Ride | Run 4. The light comes to the hero and lifts it to the lamp in about 12 s. The clock has ended | The hero reaches the lamp |
| Ending | Khaled’s answer 6. Until then: the lamp goes out and one light rises from every house that is still lit, 0.25 s apart | After the last light |
| End screen | The valley from above, lights saved, time, best, "Play again" | "Play again" |
| Paused | Over Playing only. Time scale 0, sound quieter. Also when the tab loses focus | "Continue" |

## What is on in each run

| Run | The hero can | Next prize | The light | Warm air | Music layers |
|---|---|---|---|---|---|
| 1 | Run, jump | 1, on the hill | Searches | Off and invisible | 1 |
| 2 | Also glide | 2, on the tower | Searches | On | 2 |
| 3 | Also dash | 3, on the giant’s lap | Searches, and stands on the bridge after z 108 | On | 3 |
| 4 | Everything | None | Cannot hurt. It comes to the hero and carries it | On | 4 |

Every run starts at (0, 0, 1) with the houses as they are. Only "Play again" lights all eight again.

## The light, state by state

| State | Where it looks | Color | Changes when |
|---|---|---|---|
| Opening | At the empty hut for 1.5 s, then the first point of part A | Pale green | The opening ends |
| Search | From point to point in the part of the valley where the hero is | Pale green | The hero is in the cone and at least one ray reaches it |
| Seen | Follows the hero at 3 m/s. The counter goes up | Red | Counter at 0 → Search. Counter at 0.5 s → Caught |
| Caught | Jumps two look points ahead and stays away for 1.5 s | Pale green | After 1.5 s → Search |
| Bridge | Stands at (1.7, 0, 116.6), 4.5 m to each side | Pale green, red when it sees you | The hero goes back below z 108 |
| Ride | Comes to the hero within 1.1 s, then points along its own way to the lamp | Gold | The ride ends |

While the hero dashes, the light does not count. Above z 121 the light never looks.

## Events

Plain C# events on `RunState`. Sounds, effects, camera and screens only listen. No gameplay script calls them directly.

- `RunStarted(run)`, `PowerGained(run)`
- `SeenChanged(isSeen)`, `Caught(position)`, `HouseWentDark(index, lightsLeft)`
- `PrizeTaken(number)`, `FlightBackStarted`, `FlightBackEnded`
- `Fell(position)` for water and falls
- `NightWon`, `RideStarted`, `Ended(lights, seconds, isBest)`
- `PausedChanged(isPaused)`, `LanguageChanged(code)`

## Settings assets

ScriptableObjects in `game/Assets/_Rei/Settings/`. No number lives inside a script. The start values are in `docs/game-design.md` and in the step files.

| Asset | Fields |
|---|---|
| `MoveSettings` | run speed 6, time to full speed 0.12, stop time 0.08, jump height 1.8, time up 0.40, fall gravity factor 1.5, fastest fall 18, edge forgiveness 0.10, early press 0.12, glide fall 1.6, glide forward 8, glide blend 0.15, lift speed 7, dash distance 7, dash time 0.2, dash pause 0.8 |
| `LightSettings` | catch time 0.5, counter falls 2 times faster, follow speed 3, away time 1.5, shortest move 0.45, blend between parts 0.8, help after three catches 15% slower, range 160, near plane 10, colors for search, seen and ride |
| `CameraSettings` | the rows of the camera table, damping 0.25 sideways and 0.5 up, look-ahead 2, glide and dash changes |
| `FeelSettings` | every number from the animation and effect tables in steps 11, 12 and 17, and the switches for shake, flashes and footprints |
| `AudioSettings` | volume of each group, pitch change 8%, music 6 dB quieter when the light is near |
| `TextTable` | the key and three columns from the text table |

## Clock, score and saved values

- The clock starts with the first key press of run 1, stops in the state Prize, and ends when the ride begins. Show it as minutes, seconds and tenths.
- A result is better when it has more lights. With the same lights, the shorter time wins.
- `PlayerPrefs` keys: `best_lights`, `best_time_ms`, `games_finished`, `vol_music`, `vol_sound`, `shake`, `flashes`, `footprints`, `lang`. Call `Save()` when the end screen appears and when a setting changes.
- The clock is on the screen only when `games_finished` is 1 or more.

## Falls, water and the edges of the valley

- One trigger on the water (y -3, z 52 to 86) and one under the whole world at y -8: `Fell`, fade, back to the last hiding place after 1 s. No house is lost.
- The sides of the valley and the wall behind the start are high cliffs on `Ground`. Nobody leaves the valley.
- The giant’s side of the gap (z 121) is a wall 12 m high across the whole valley, with one opening from x -1.8 to 5.2 at the end of the bridge. The wall must not cut the light on the bridge: look at it with test key 9.
- A prize that is not the next one is dim and has no trigger.

## Footprints

Optional. `FeelSettings.footprints` switches it off.

- While the hero runs on the ground, leave one small mark every 0.6 m. No marks in the air.
- All marks are quads in one mesh with one unlit material, so they cost one draw call. Keep at most 600 and reuse the oldest.
- Color `hero2` at 35% brightness, never bright enough to glow. Marks from older runs fade to half.
- The end screen looks from above, so the marks show the four paths. Run `look-check` before you keep them.

## Test keys

Only inside `#if UNITY_EDITOR || DEVELOPMENT_BUILD`. Never F5, F11, F12 or Ctrl, because the browser uses them.

- `1` to `4`: jump to the start of that run with its powers.
- `9`: show the cone, the three rays, the look points and the last hiding place.
- `0`: the light cannot catch you.
- A small line of text shows run, lights, clock and frames per second.

## Level data

- `tools/level-check/level.mjs` is the one source for the map, the hiding places, the prizes, the warm air and the look points.
- `node tools/level-check/check.mjs` tests it: every hiding place is dark, the first crossing is safe, nobody waits longer than 3 s, the glides reach the island, the dash crosses the bridge. It must end with `All checks passed.`
- `node tools/level-check/check.mjs --json` prints the level. Save it as `game/Assets/_Rei/Settings/level.json`. The menu command `Rei/Build Grey Box` builds `World/Blocks` from it, and `LightBrain` reads its look points.
- When Khaled moves something in the Editor and likes it: copy the new numbers into `level.mjs`, run the check, and correct the tables in `docs/game-design.md`. The three must always agree.

## Automatic checks

- **Level:** the menu command `Rei/Check Level` compares the scene with `level.json` (0.1 m) and tests every hiding place with the same three rays as the game, on the layer `Cover`.
- **Smoke test:** in Play mode, move the hero through the three prizes and the ride with the test keys. The end screen must appear and the console must stay empty.
- **Every change in the game:** `node tools/check.mjs game`.
- **Web:** after every gate, `node tools/check.mjs web`, open the build with `node tools/serve-web-build.mjs`, and look at the browser console.

## Speed in the browser

Starting targets. Step 14 measures the real numbers.

- One shader for the world, so the SRP Batcher can do its work. At most 5 materials.
- World objects are static. Trees and rocks use GPU instancing, or one combined mesh for each place.
- One light with shadows. Only `Cover` objects cast them. At most two more real lights, near the hero.
- Effects and footprints are made once and reused. Nothing is created or destroyed while you play.
- No `Find`, no `GetComponent` and no new lists inside `Update`.
- Textures: the palette picture, one soft sprite, the sky. Models need no texture of their own.
- Sound files: mono 44.1 kHz WAV in `audio/`, named like the rows of the sound table (`step-1.wav`, `caught.wav`). Loudest point about 3 dB under full.

## Who can do what

| You can do it alone | Khaled must do it |
|---|---|
| Code, scenes, cubes, shaders, menus, settings | Play and say how it feels |
| Web builds, captures, `look-check`, the level check | Find five strangers and watch them play |
| Placeholder sounds made in code | Record sounds, choose music, ask people on Discord |
| Run the Blender script on a model, import it | Make pictures in ChatGPT and models in Tripo, and say yes or no to each |
| Draft the store page, the devlog and the texts | Answer the six questions, approve the key image and the name |
| Prove each line of a checklist | Create the audio mixer if the Editor needs a click, upload to itch.io, fill in the jam forms |

## Two ways to work

- **Step by step.** The normal way. One step in one session, with the prompt from the step file. Khaled tests, then the next step.
- **One long session.** Only when Khaled says "build as far as you can". Do steps 2, 3, 4 and 5 in cubes, one after the other. That sentence also allows the commits, but no push. After each step: commit, make a web build, write three lines about what to test. Then stop. Steps 6 and later need Khaled’s answers, pictures and models.
- In both ways: if a step’s "Done when" needs a person, write "waiting for Khaled" next to it in `docs/plan.md` and say it in your report.

## Nobody has tested this yet

- Every number in this file and in `docs/game-design.md` comes from a small simulation in JavaScript and from test pictures made with three.js. None of it has run in Unity.
- The rules for the wall, the order of the prizes, the clock and the footprints are reasoning. Nobody has played them.
- Whether a glide can skip the bridge. Try it in step 5 from every roof, and from the top of the tower with a dash in the air. A line through the opening that still needs the dash is a shortcut for experts. A line around the light is a hole: make the wall higher.
- `tools/blender/prepare_model.py` has run on a model made to look like AI output, not on a real Tripo file.
- The Chinese and Arabic texts have not been read by a native reader.
