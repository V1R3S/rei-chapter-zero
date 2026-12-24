# Gate 2: Cubes

First made from the build guide, rewritten on 2026-12-23 for the new direction: five places, a follower and the bus. In these files "you" is Khaled. Inside a prompt "I" is Khaled too. The design and the numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

**The order:** moving, then the light, then the follower, then all five places. Every step answers one question. If the answer is no, we change the game there, while it is made of cubes.

| Step | The question | Needs a person |
|---|---|---|
| 2 | Is moving fun with no goal at all? | Khaled |
| 3 | Do you understand the light, and is hiding exciting? | One person who does not know the game |
| 4 | Is it scary to have one danger in front and one behind? | Five people |
| 5 | Do the five places feel different, and does anybody want to play again? | One stranger for each place, then five for the whole game |

## Also needed in this gate

Things that the first plan forgot, or that the new direction brings:

- **Sound already with cubes.** You cannot see both dangers. The steps of the follower and the tone of the light are part of the rules. Simple sounds made in code are enough.
- **The browser early.** Catching the mouse works differently there: Esc gives it back, and the browser may keep that key for itself. Test it in step 3, not at the end.
- **What follows you.** The cube test works with a black block. Before gate 3 Khaled decides what it is.
- **A mouse speed setting.** Every mouse is different, and now the game needs one.
- **Looking around without a mouse.** The right stick of a gamepad has to turn the view too. A trackpad needs its own test.
- **Speed.** Five places at once are too much for a browser. Only the place you are in and the next one are switched on.
- **Five people** who have never seen the game. Ask for them now, it always takes longer than building.
- **Pictures of the map.** Khaled makes them with ChatGPT. The words are in `docs/map.md`, the prompts in `prompts/chatgpt-images.md`.
- **Models.** No limit, as rich as possible. The list and who makes what is in `docs/assets-wanted.md`. They wait until the cubes are fun.

## Step 2. Cube test 1: moving

Running, throwing yourself and gliding must be fun in an empty grey room.

**Built.** Open `game/Assets/_Rei/Scenes/Test_Move.unity` and press Play. Click once to catch the mouse.

- The room has flat ground, ledges of 1.2 and 1.4 m, gaps of 2, 3 and 4 m, a 12 m tower, a platform 46 m away and two columns of warm air.
- WASD or arrows run where you look. Space is the jump: with a direction you throw yourself, without one you jump straight up. Hold Space in the air to glide. Esc pauses.
- Keys 1 and 2: back to the start without and with the glide.
- Never use Ctrl, because Ctrl+W closes the browser tab. Not Shift either: pressing it five times opens a Windows message.

**You**

- Play for two minutes without a goal.
- Say what feels wrong in normal words. Change one number, then play again. The numbers are in `game/Assets/_Rei/Settings/MoveSettings.asset`, and changes stay when you stop.

| You say | Change this first |
|---|---|
| “The throw is too short” or “too far” | Throw Speed (8.5) |
| “I cannot control the throw” | Throw Control (0.2 to 0.35) |
| “Getting up is annoying” | Get Up Time (0.35 to 0.25) |
| “It floats” | Less Time Up (0.40 to 0.36), more Fall Gravity (1.5 to 1.8) |
| “It is heavy” | Start Time (0.12 to 0.08) |
| “I keep falling off” | More Edge Forgiveness (0.10 to 0.15) |
| “Gliding is boring” | Glide Forward (8 to 10) |
| “The view is too slow” or “too fast” | Look Softness and Look Speed in `CameraSettings.asset` |

**Done when**

- [ ] You keep playing for two minutes although there is no goal. Waiting for Khaled.
- [ ] Someone else lands the long glide within three tries. Waiting for Khaled.

**If it does not work**

- Still dull after two rounds of changes: try ENCHAIN’s hook in the same room, once. If that is dull too, stop and tell me.

## Step 3. Cube test 2: the light

**Built on 2026-12-23,** straight in the village instead of a separate test scene. It also has two new states: suspicious, and “it has lost you”. The shadows were seen in a browser build.

The light you see is the light that catches you.

**Fix this first in our project.** Our web version uses Unity’s **Mobile** quality level, and there the shadows of extra lights are switched off. In the editor you would see the shadows. In the browser they would be gone, and hiding would make no sense. Claude Code makes a quality level called **Web**: shadows for additional lights on, shadow map 2048, shadow distance 90 m, no shadows from the moon.

**Claude Code**

- A scene called `Test_Light` with the first 50 m of the village and, next to it, one example of each other way to hide: a grass patch, a drifting cloud, a rolling wagon. So we learn early if hiding feels different each time.
- One Spot Light at the lamp. It is the only light in the game that throws shadows. Range 160 m, near plane 10 m, or the shadows flicker.
- The code uses the same cone to decide if you are seen. Three rays go from the lamp to your feet, middle and head. If all three are blocked, you are hidden.
- The angle follows the distance, so the light always reaches 4 to 5 m to each side of the point it looks at. The brightness grows with the square of the distance. Otherwise the light would be ten times brighter near the giant.
- The light looks from point to point: hold, move, hold.
- **Dark must always be safe.** Everything that throws a shadow on your path also blocks the rays. Small plants throw no shadow.
- **Grass and clouds are zones.** In the grass you are hidden while you stand still. In a cloud you are hidden while you are inside. (The clouds of the gorge are gone since 2026-12-25.)
- Three states: pale green while it searches, red while it sees you, then caught. A tone rises while it sees you.
- The eight houses as cubes with a yellow side. Caught: the next one goes dark.

**You**

- Let one person play and say nothing. Watch when they hide for the first time.
- Test it in a browser too, not only in the editor: `node tools/serve-web-build.mjs`.

Paste into Claude Code:

```text
Do step 3 from docs/steps/2-grey-box.md. First make the Web quality level and prove with a web build that the shadows of the spot light are visible in the browser and that a click catches the mouse. Then build the light with cubes. Draw the look points and the cone in the editor so I can move them by hand.
```

**Details for Claude Code**

- Why the Web level is needed: `game/ProjectSettings/QualitySettings.asset` gives WebGL level 0 (Mobile), and `game/Assets/Settings/Mobile_RPAsset.asset` has `m_AdditionalLightShadowsSupported: 0` and a render scale of 0.8. Checked in commit da82880.
- Make `Web_RPAsset` and `Web_Renderer` as copies of the Mobile files in the Editor, add the quality level Web and make it the WebGL default. Additional lights per pixel, cast shadows on, atlas 2048, main light shadows off, soft shadows off, shadow distance 90, HDR on, MSAA 2x, render scale 1, depth and opaque texture off. Work in the Editor with this level too, so we always see what we ship.
- Spot angle = 2 x atan(r / distance), in degrees. Intensity = base x (distance / 100)², recalculated every frame.
- `LightBrain` gets the look points from the place the hero is in. Time for one move = max(0.45 s, distance / speed), eased with smoothstep.
- Seen or not: the angle between (hero middle - lamp) and the light direction is smaller than half the spot angle, and a ray reaches the ground under the hero (first it was one of three rays up to the head, changed on 2026-12-24: dark ground must be safe), and no grass or cloud hides it. The rays test only the layer `Cover`.
- Counter: + time while lit, - 2 x time while not lit, caught at 0.5 s (today times the patience of the place: 1 s in the village, 0.6 s on the road, see `docs/game-design.md`). While it counts, the light follows the hero at 3 m/s.
- Only objects on `Cover` cast shadows. A tree next to the path either gets a simple collider on `Cover` or casts no shadow.
- Last safe place = the last point on the ground where the light could not see the hero for 0.5 s.
- Caught: freeze 0.15 s, fade out 0.25 s, move the hero, fade in 0.25 s. The light jumps two look points ahead and stays away for 1.5 s.
- The camera comes closer when a wall is behind the hero, and the lens is narrow. Check that people still see where the light comes from.

**Done when**

- [ ] The player hides before they are caught for the third time, without any help. Waiting for Khaled.
- [ ] The shadows are there in the browser build (seen on 2026-12-23), and the mouse works. The mouse is waiting for Khaled.

**If it does not work**

- Nobody notices the light: add its sound, make it slower at the first house, and let the empty hut go dark at the start.
- Nobody knows where it comes from: let the camera look up 4° more, or make the lens wider.
- They wait too long: shorter stops, a narrower cone, one more hiding place.
- They ignore it: move the look points onto the path.

## Step 4. Cube test 3: what follows you

**Built on 2026-12-23.** Alone in `Test_Follow.unity`, and in the game in the grass, the cave and on the road. The sheet for the five people is `docs/playtests/five-people.md`.

Turning your back must feel like a risk.

This step replaces the old one, “the way back”. Nobody is thrown back to the start any more. It is the most important test of the gate, because the whole idea stands on it.

**Claude Code**

- A black block with two pale dots, 2.2 m high. It walks along the hero’s own trail at 5 m/s (today 4.5, since the hero runs 5.4 instead of 6), starts 15 m behind and catches at 1.2 m.
- It stands still while it is in the picture and no wall is in between.
- Its steps: one dull sound for each step, louder when it is near, silence when it stands. Silence must mean “it stands”, never “it is gone”.
- First alone, in a corridor with corners (`Test_Follow`). Then together with the light, on the terraces with the grass.
- Show on the screen while we test: how far away it is, how often the player looks back, how often they are caught and by what.

**You**

- Play it alone, at night, with headphones.
- Then five people who have never seen it. The jam’s Discord is full of them. Share the link, watch their screen and say nothing. Write down where they hesitate.

| What happens | What we do |
|---|---|
| 4 of 5 look back without being told (since 2026-12-25 the game shows it once, so count only the looks after that), and 3 of 5 start again by themselves | Keep it and go to step 5 |
| They stare at it and walk backwards all the time | More corners and gaps, or it moves slowly even when you look |
| They just run and never look back | Make it a tenth faster than now (5 m/s), and put a place to hide right after every sprint |
| It is annoying, not scary | It comes only in the cave and on the road. Run 2 stays quiet |
| They do not understand the rule | One lonely corridor before the grass: it stands at the end, and there is nothing else to look at |
| Nothing is fun after two rounds | Stop. Plan B: only the light and the five places, faster and shorter |

Paste into Claude Code:

```text
Do step 4 from docs/steps/2-grey-box.md. First the follower alone, then together with the light. Then make a web build I can share, and write the five-person test sheet into docs/playtests/ with the pass marks from the step.
```

**Details for Claude Code**

- `Trail` saves the hero’s position every 0.5 m, at most 200 points. `Follower` walks from point to point. No path finding. Jumps are part of the trail: it moves along them in a straight line.
- Seen = inside the camera’s view (with 5% room at the edges) and a ray from the camera to its middle or head reaches it. Test against `Cover` and `Ground`.
- It turns to the hero only while it is not seen. So every time you look, it already looks at you.
- After every catch: 15 m behind the hero on the trail, and 1.5 s of silence.
- All numbers go into `FollowerSettings`.

**Done when**

- [ ] The pass marks are reached. If not, we change the game now, while it is still made of cubes. Waiting for Khaled and five people.

## Step 5. The whole game in cubes

**Built on 2026-12-23,** all of 5a to 5f in one go, because Khaled asked for it. A virtual player who waits for the light needs about two and a half minutes. The “must be true” column below still needs people.

Five places, the bus, the end and “Play again”, all before the first model.

**Build one place at a time, in this order.** After each one the game must be playable from the first place to the newest one, and somebody plays it before the next one starts.

| | Place | Must be true before the next one starts |
|---|---|---|
| 5a | Village and its gate. **The cubes stand since 2026-12-23**, rebuilt the same day after Khaled’s first look, without light and giant’s rules | A new player gets through in under a minute and has lost at most four houses |
| 5b | Road and the bus | The last 40 m are exciting every time, and nobody understands them as unfair |
| 5c | Cave | Players look back before every corner |
| 5d | Gorge | Everybody finds the first hiding place on an island. A fall costs less than five seconds |
| 5e | High grass | Players throw themselves from patch to patch |
| 5f | The end, title, pause, clock, “Play again” | The web build runs from start to end without errors |

Why not from 1 to 5: with the village and the road the game has a start and an end very early, so we can test it as a whole. All five places stay.

**Claude Code**

- Build the places from `docs/map.md` and the map table in `docs/game-design.md` with ProBuilder. Every big thing from the walk gets a cube of the right size, also the things that only decorate, so we see early if a place is too full or too empty. Each place is one object in the scene, `Place_1_Village` to `Place_5_Road`, and one color tint from the palette, so you see at once where you are.
- The gates switch the last place off and the next one on, and move the giant.
- One script owns the state of the game: title, playing, paused, lost, won. Everything else listens to it.
- Test keys in the Editor and in test builds only: 1 to 5 jump to a place, 6 jumps to the last 40 m before the bus, 9 shows the cone, the rays, the look points and the trail, 0 means nothing can catch you.

**The code, in small scripts with one job each**

| Script | Its one job |
|---|---|
| `RunState` | Knows the place, the lives that are left (in the code: lights) and the time |
| `HeroMove` | Runs, throws, jumps and glides |
| `HeroLook` | Lean, stretch, wings: everything you see on the hero |
| `LightBrain` | Decides where the light looks |
| `LightSight` | Decides if the hero is seen, and counts to half a second |
| `Hiding` | Grass: says if the hero is hidden in it |
| `Trail`, `Follower` | Remembers where the hero walked. Walks there when nobody looks |
| `Houses` | Turns the next house dark, also far away on the mountain |
| `Wagon` | Rolls along its rails and hides you |
| `Gate` | Ends a place, starts the next one, moves the giant |
| `WarmAir` | Lifts the hero. (The glide itself is given by `GameFlow.Enter` when the gorge begins) |
| `CameraRig`, `MouseLook` | Distance, height and angle. Turns the view |
| `Bus` | The door, the drive and the ending |
| `Sounds` | Plays every sound and the music layers |
| `Screens`, `Texts` | Title, pause, lost, end. Three languages |
| `GameFlow` | Owns the state: title, opening, playing, bus, ending |
| `TestKeys` | Jump to a place, show the cone. Not in the final build |

**You**

- Film ten seconds of every place. This is your first devlog, and the best “before” picture for the end.
- Say in one sentence what is different in each place. If two sentences sound the same, one of the two places has to change.

Paste into Claude Code:

```text
Do step 5a from docs/steps/2-grey-box.md. Only this place. At the end play it from the start and give me the time, and tell me what I should watch for when I play it.
```

**Details for Claude Code**

- Read `docs/tech-spec.md` before this step. It has the scene, the layers, the game states, the events, the settings assets and the rules for clock, score and falls.
- `tools/level-check/` still has the old valley. In 5a, put the village into `level.mjs` and change the check: every hiding place is dark, the first crossing is safe, nobody waits longer than 3 s. The old rules for the river, the bridge and the dash go out.
- Gaps and ledges: use the limits from the numbers table in `docs/game-design.md`. Since the lower jump of 2026-12-24 (1.35 m instead of 1.8 m) and the slower throw of 2026-12-25 (8.0 m/s): ledges up to 1.0 m and gaps up to 4.2 m on the normal way, up to 5.2 m on a shortcut (computed).
- Try to skip every gate by gliding or throwing yourself over the side. If it works, tell Khaled: it is either a shortcut for experts or a hole.
- A good player must never have to stop. Look for one line through every place that needs no waiting, and tell Khaled where it is.
- If all eight houses are dark: screen `The night won`, then the current place starts again with four lives.

**Done when**

- [ ] A stranger finishes in 3 to 5 minutes without help. Waiting for Khaled.
- [ ] Five people say, without being asked, that the places are different. Waiting for Khaled.
- [ ] The Windows build and the web build run from the title to “Play again” without errors.
