# Gate 2: Cubes

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 2. Cube test 1: moving

Running, jumping and gliding must be fun in an empty grey room.

**Claude Code**

- A scene called `Test_Move`: flat ground, ledges of 1.2 and 1.4 m, gaps of 2, 3 and 4 m, a 12 m tower, a platform 46 m away and two columns of warm air.
- The hero is a white cube, moved by Unity’s CharacterController. No physics forces, so it feels the same on every computer.
- Every number sits in one settings asset. You change it while the game runs and feel the difference at once.
- Keys: WASD or arrows, Space, and E or left click for the dash. A gamepad works too. **Never use Ctrl**, because Ctrl+W closes the browser tab. **Not Shift either**: pressing it five times opens a Windows message.
- A dark round shadow always lies straight below the hero, so you know where you will land.

**You**

- Play for two minutes without a goal.
- Say what feels wrong in normal words. Change one number, then play again.

| You say | Change this first |
|---|---|
| “It floats” | Less time up (0.40 to 0.36), more gravity on the way down (1.5 to 1.8) |
| “It is heavy” | Full speed sooner (0.12 to 0.08), more control in the air |
| “It slides” | Stop sooner (0.08 to 0.04) |
| “I keep falling off” | More forgiveness at the edge (0.10 to 0.15) |
| “Gliding is boring” | Faster forward, wider camera, stronger turns, and a dive that gives you speed |
| “I cannot judge the landing” | Bigger shadow below the hero |

Paste into Claude Code:

```text
Do step 2 from docs/steps/2-grey-box.md. Plain cubes only. Use the numbers from docs/game-design.md as the start. When it runs without errors, tell me how to open it and which three numbers change the feeling most.
```

**Details for Claude Code**

- `MoveSettings` is a ScriptableObject in `game/Assets/_Rei/Settings/`. Values changed in Play mode stay, which is what we want here.
- `HeroMove` uses a CharacterController: height 1, radius 0.35, centre y 0.5, step offset 0.3, slope limit 50, skin width 0.03. Read input in `Update`, call `Move` once per frame, and never use more than 1/20 s as the time step.
- Jump from height and time: start speed 2h/t = 9.0 m/s, gravity up 2h/t² = 22.5, gravity down 33.75, fastest fall 18 m/s.
- Glide begins when Space is held while falling. Blend to the glide speed in 0.15 s. Only from run 2 on, but switchable in the test room.
- Warm air is a trigger volume. While gliding inside it the vertical speed goes to +7 m/s until the top height, then normal gliding.
- Dash is 35 m/s for 0.2 s with no vertical movement. A public `IsDashing` tells the light to ignore the hero.
- Make our own action map `Hero` with Move, Jump, Dash and Pause. Bind keys by position on the keyboard, so French and Arabic layouts work.
- Camera: install Cinemachine 3 and follow in world space with a fixed direction towards +z. Take height, distance, angle and lens from the camera table in `docs/game-design.md` and blend them along the valley. Damping 0.25 s sideways and 0.5 s up, 2 m look-ahead. The third-person recipe in the Unity plugin turns with the hero, so do not use it as it is.

**Done when**

- [ ] You keep playing for two minutes although there is no goal.
- [ ] Someone else lands the long glide within three tries.

**If it does not work**

- Still dull after two rounds of changes: try ENCHAIN’s hook in the same room, once. If that is dull too, stop and tell me.

## Step 3. Cube test 2: the light

The light you see is the light that catches you.

**Fix this first in our project.** Our web version uses Unity’s **Mobile** quality level, and there the shadows of extra lights are switched off. In the editor you would see the shadows. In the browser they would be gone, and hiding would make no sense. Claude Code makes a quality level called **Web**: shadows for additional lights on, shadow map 2048, shadow distance 90 m, no shadows from the moon.

**Claude Code**

- One Spot Light at the lamp. It is the only light in the game that throws shadows. Range 160 m, near plane 10 m, or the shadows flicker.
- The code uses the same cone to decide if you are seen. Three rays go from the lamp to your feet, middle and head. If all three are blocked, you are hidden.
- The angle follows the distance, so the light always reaches 4 to 5 m to each side of the point it looks at. The brightness grows with the square of the distance. Otherwise the light would be ten times brighter near the giant.
- The light looks from point to point: hold, move, hold. It searches the part of the valley where you are. The points are in `docs/game-design.md`.
- **Dark must always be safe.** Everything that throws a shadow on your path also blocks the rays. Grass and small plants throw no shadow.
- Three states: pale green while it searches, red while it sees you, then caught.

- `art/references/guide-pic-see.jpg`: It sees you: red light, a rising tone, half a second to get out.
- `art/references/guide-pic-dark.jpg`: Caught: the nearest house is dark, and you are back at your hiding place.

**You**

- Let one person play and say nothing. Watch when they hide for the first time.
- Test it in a browser too, not only in the editor: `node tools/serve-web-build.mjs`.

Paste into Claude Code:

```text
Do step 3 from docs/steps/2-grey-box.md. First make the Web quality level and prove with a web build that the shadows of the spot light are visible in the browser. Then build the light with cubes. Draw the look points and the cone in the editor so I can move them by hand.
```

**Details for Claude Code**

- Why the Web level is needed: `game/ProjectSettings/QualitySettings.asset` gives WebGL level 0 (Mobile), and `game/Assets/Settings/Mobile_RPAsset.asset` has `m_AdditionalLightShadowsSupported: 0` and a render scale of 0.8. Checked in commit da82880.
- Make `Web_RPAsset` and `Web_Renderer` as copies of the Mobile files in the Editor, add the quality level Web and make it the WebGL default. Additional lights per pixel, cast shadows on, atlas 2048, main light shadows off, soft shadows off, shadow distance 90, HDR on, MSAA 2x, render scale 1, depth and opaque texture off. Work in the Editor with this level too, so we always see what we ship.
- Spot angle = 2 x atan(r / distance), in degrees. Intensity = base x (distance / 100)², recalculated every frame.
- `LightBrain` holds the sections A to E with their look points. Time for one move = max(0.45 s, distance / speed), eased with smoothstep. The section follows the hero: A below z 24, B to 50, C to 86, D to 100, E above. Finish the current stop, then blend to the new section in 0.8 s.
- Seen or not: the angle between (hero middle - lamp) and the light direction is smaller than half the spot angle, and at least one of three rays (0.15, 0.5 and 0.95 m above the feet) reaches the hero. The rays test only the layer `Cover`.
- Counter: + time while lit, - 2 x time while not lit, caught at 0.5 s. While it counts, the light follows the hero at 3 m/s.
- Only objects on `Cover` cast shadows. A tree next to the path either gets a simple collider on `Cover` or casts no shadow.
- Last hiding place = the last point on the ground where all three rays were blocked for 0.5 s.
- Caught: freeze 0.15 s, fade out 0.25 s, move the hero, fade in 0.25 s. The light jumps two look points ahead and stays away for 1.5 s. The nearest lit house (ground distance) goes dark.

**Done when**

- [ ] The player hides before they are caught for the third time, without any help.
- [ ] The shadows are there in the browser build.

**If it does not work**

- Nobody notices the light: add its sound, make it slower at the first house, and let the empty hut go dark at the start.
- They wait too long: shorter stops, a narrower cone, one more hiding place.
- They ignore it: move the look points onto the path.

## Step 4. Cube test 3: the way back

Going back to the start must feel like a present, not like a punishment.

**Claude Code**

- Prize 1 stands on the hill. When you touch it: everything stops for 0.1 s, a burst, a big 0, then a fast flight back over the valley. 1.5 s, and any key skips it.
- The hero looks different now, so you see the new power on yourself.
- Warm air rises next to the first house. Within three seconds you do something you could not do before.
- Show the time of both runs on the screen while we test.

**You**

- Find five people who have never seen it. The jam’s Discord is full of them.
- Share the link, watch their screen and say nothing. Write down where they hesitate.

| What happens | What we do |
|---|---|
| 4 of 5 play with a plan, and 3 of 5 start again by themselves | Keep it and go to step 5 |
| Moving is fun, hiding is not | Plan B: take the hiding out. The light becomes a race partner that shows your best run |
| They sigh when they are thrown back | Shorter flight, and something new in the first three seconds of run 2 |
| They play run 2 exactly like run 1 | Move the warm air closer to the start and make the old way slower |
| Nothing is fun after two rounds | Stop. Go to direction B, The whole world in your hands |

Paste into Claude Code:

```text
Do step 4 from docs/steps/2-grey-box.md. Then make a web build I can share, and write the five-person test sheet into docs/playtests/ with the pass marks from the step.
```

**Details for Claude Code**

- One `RunState` knows the run (1 to 4), the lights that are left and the time. Prizes change it. Nothing else does.
- A prize does not reload the scene. Only `Play again` does. Reset every static value by hand.
- The way back is a camera path of 1.5 s from the prize to the start. Any key ends it.

**Done when**

- [ ] The pass marks are reached. If not, we change the game now, while it is still made of cubes.

## Step 5. The whole game in cubes

Four runs, the end and “Play again”, all before the first model.

**Claude Code**

- Build the valley from the map table in `docs/game-design.md`. Every wall and house has its exact place there.
- All four runs, the eight houses as cubes with a yellow side, the lost screen and the end screen.
- One script owns the state of the game: title, playing, paused, lost, won. Everything else listens to it.
- Build the cubes from the numbers in `tools/level-check/level.mjs`, not by hand. Then the map, the light and the check always agree.
- Test keys in the Editor and in test builds only: 1 to 4 jump to a run with its powers, 9 shows the cone, the three rays and the look points, 0 means the light cannot catch you.

**The code, in small scripts with one job each**

| Script | Its one job |
|---|---|
| `RunState` | Knows the run, the lights that are left and the time |
| `HeroMove` | Runs, jumps, glides and dashes |
| `HeroLook` | Squash, lean, wings: everything you see on the hero |
| `LightBrain` | Decides where the light looks |
| `LightSight` | Decides if the hero is seen, and counts to half a second |
| `Houses` | Turns the nearest house dark |
| `Prize` | Gives the power and sends the hero back |
| `WarmAir` | Lifts the hero |
| `CameraRig` | Distance, height and angle along the valley |
| `Ride` | Run 4 and the ending |
| `Sounds` | Plays every sound and the music layers |
| `Screens` | Title, pause, lost, end |
| `Texts` | Three languages |
| `GameFlow` | Owns the state: title, opening, playing, prize, ride, ending |
| `TestKeys` | Jump to a run, show the cone. Not in the final build |

**You**

- Film ten seconds of every run. This is your first devlog, and the best “before” picture for the end.
- Check that you can say what happens in each run in one sentence.

Paste into Claude Code:

```text
Do step 5 from docs/steps/2-grey-box.md. Build it run by run, and keep the game playable after each one. At the end play it from start to finish and give me the time of every run.
```

**Details for Claude Code**

- Read `docs/tech-spec.md` before this step. It has the scene, the layers, the game states, the events, the settings assets and the rules for clock, score and falls.
- Run `node tools/level-check/check.mjs` first. It must say `All checks passed.` Then `node tools/level-check/check.mjs --json` gives the level for the menu command `Rei/Build Grey Box`.
- Try to skip the bridge with a glide from a roof and from the tower. If it works, tell Khaled: it is either a shortcut for experts or a hole.
- Build blocks with ProBuilder. Put colliders on simple boxes, never on the later art.
- Run 3: when the hero passes z 108, the light goes to (1.7, 0, 116.6), 4.5 m to each side, and stays. The gap goes from z 113 to 121 with two broken pillars at z 114.2 and 119.6. A dash crosses it with less than 0.5 s in the light, a run does not.
- Above z 121 the light never looks. The climb to prize 3 (10 m, ledges of 1.4 m) is the quiet moment of the game.
- Run 4: the light comes to the start within 1.1 s. Inside the cone the hero is lifted along its axis at 11 m/s and can steer 5 m to each side. The ride takes about 12 s.
- If all eight houses are dark: screen `The night won`, then the current run starts again with four lights.

**Done when**

- [ ] A stranger finishes in 3 to 5 minutes without help.
- [ ] The web build runs from the title to “Play again” without errors.
