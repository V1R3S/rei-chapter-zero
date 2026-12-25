# Gate 4: One finished corner

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 8. Find and make the models

**State 2026-12-24:** the corner is the village. Most of its models are made by Claude in Blender (`tools/blender/`, list in `docs/assets-wanted.md`). Since the evening of that day the best-looking free models of other makers are in the game too, each with the picture its maker painted and with credit everywhere (`LICENSE-ASSETS.md`, `tools/blender/foreign.py`). The first Tripo model is in the game since 2026-12-25 (`tripo/README.md`). The way below is for the models that Khaled wants to make in Tripo later. A Tripo model replaces ours when it has the same name and size.

**Newer than this page (2026-12-25):** the way from a prompt to the finished model in the game now stands in `docs/tripo-list.md`. It keeps the painted colors of the Tripo model, so the color code below is not needed any more, and its files lie in `tripo/<name>/`. Where the two pages say different things, that one is right. The test with the rock is not needed either: Khaled exported the telephone box, made with the AI model "H3.5", as GLB.

**Test this first.** Make one small rock with Smart Mesh in Tripo and try to export it. [Tripo’s fact sheet](https://www.tripo3d.ai/blog/tripo-fact-sheet-models-features-export-integrations) says that the free plan can export only H2.5 models. Our asset log says you have the free plan with jam credits. If the export is locked, use H2.5. Our script below brings those models down to a small size as well.

**One model, from idea to game**

1. **ChatGPT draws the object** in the style of the key image. You say yes or no before any credit is spent.
2. **ChatGPT draws it again as a color code:** roof red, walls yellow, wood blue, stone green, windows white. Tripo can paint shadows into the texture. With a color code our script still finds every part.
3. **Tripo makes the model** from the color code. For the hero and the giant give it 2 to 4 views.
4. **The script shows the parts,** you or Claude Code say which part gets which color, and it saves a small clean model: right size, pivot at the feet, only our colors.
5. **Unity** gets the clean file. Our own models share the materials of one shader. A model that keeps its own painted picture gets one material of its own.

- `art/references/guide-model-before.jpg`: Before: 103,000 triangles, dirty texture
- `art/references/guide-model-groups.jpg`: The script finds the parts
- `art/references/guide-model-after.jpg`: After: 2,500 triangles, 99 KB, our colors

I tested the script on a model that I made to look like AI output, not on a real Tripo file. The first real model may need small changes.

Paste into ChatGPT: the object:

```text
One [house] for my game, in the style of the attached key image. Only this object, complete, seen from the front, a little from the side and from above. Plain light grey background, soft even light, no shadow on the ground, no text. Chunky shapes, no thin parts, everything connected.
```

Paste into ChatGPT: the color code:

```text
Now the same object again, with the same view and the same shapes, as a color code for 3D. Every part gets one flat color without light and shadow: roof red, walls yellow, wood and doors blue, stone green, windows white. No other colors, no texture, no lines.
```

Paste into ChatGPT: more views for the hero and the giant:

```text
Show the same color-coded object from the front, the left and the back. Same size in every picture, straight view without perspective, same grey background.
```

| In Tripo Studio | Choose |
|---|---|
| Input | Image to 3D. Multi-view for the hero and the giant, 2 to 4 pictures starting with front and side |
| Model | Smart Mesh (P2.0), triangles, about twice the number from the list. H2.5 if the export is locked |
| Texture | Base color, 2K, “Remove Lighting” on. We only need it to find the parts |
| Reject when | You do not know what it is as a black shape, parts are melted together, or it has holes |
| Export | GLB into `art/models/raw/` |
| Proof | Copy the Tripo link into `docs/asset-log.csv` at once. The jam wants it |

Paste into Claude Code:

```text
There is a new model in art/models/raw/. Do step 8 from docs/steps/4-beauty-corner.md: run tools/blender/prepare_model.py with look, open the picture, tell me which part gets which color, then build it, import it into Unity, put it next to the reference house and add the line to docs/asset-log.csv.
```

**Free models**

Khaled's rule since 2026-12-24: the best-looking model is taken, whoever made it, and credited everywhere (`docs/decisions.md`). CC0, CC BY and CC BY-NC count the same. Not allowed: NoDerivatives, "Editorial", no clear license, or a license that forbids passing the files on. The hero, the giant, the twin and the bus stay ours or come from Tripo, or this could be anybody’s game. A model of another maker keeps its painted picture, and our shader lays the rain, the moss and the night over it. It replaces the look of a thing that already stands there, or stands where nobody can go: it never adds cover.

| Where | Good for | License |
|---|---|---|
| [Kenney](https://kenney.nl/support), [Quaternius](https://quaternius.com), [KayKit](https://kaylousberg.itch.io) | Simple shapes that fit our style | CC0: free, no credit needed. Check the license file in each pack |
| Poly Haven, ambientCG | Realistic textures. Since Midnight Rain the 24 materials of the whole world come from Poly Haven (`art/textures/sources.csv`) | CC0 |
| [Mixamo](https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html) | Movements, only if your hero has two legs and two arms | Free in games, but you may not share the raw files. Our repo is public, so they must never be committed |

**Details for Claude Code**

- Blender on Windows: `"C:\Program Files\Blender Foundation\Blender <version>\blender.exe" --background --python tools/blender/prepare_model.py -- look art/models/raw/house-a.glb`. The help text is at the top of the script. It was tested with Blender 5.3.1.
- `look` saves `<name>.groups.png` next to the model and prints how much of the surface each group covers and how high it sits. Open the picture before you choose the map.
- FBX import in Unity: scale factor 1, Materials None, Animation None, Read/Write off, normals Import. Then assign the shared world material and box colliders on `Cover`.
- Commit only the chosen raw file of each model. They are big, and Git LFS has a limit. Rejected tries stay out of the repo.
- Add the asset log line in the same commit: name, Tripo version, link, plan, date, where it is used.

**Done when**

- [ ] The first house stands in Unity next to the hero cube and has the right size.
- [ ] Its line is in the asset log.

**If it does not work**

- The model looks lumpy: simpler drawing, thicker parts, more triangles (try double).
- The script mixes two parts: stronger colors in the color code, or `--groups 6`.
- The model lies on its side: add `--turn 90` or fix it once in Blender.

## Step 9. Color

**Built on 2026-12-24, and rebuilt the same day as Midnight Rain.** The first version was one material without pictures, matte like clay, in a violet night with orange as the accent. That look is cancelled. Now the color still sits on the corners of our models, but every corner also says which of 24 real materials it is made of, and one shader (`World.shader`) paints them wet in the rain. The rules are the ones in `docs/art-bible.md`:

- **Gold means goal and way.** Warm windows and lanterns are its softer sisters.
- **Pale green: the giant searches. Glowing red: it sees you.** Nothing else has these colors.
- **The hero is ivory cloth** and the shape you find first.
- **Dark is deep teal, never pure black** on large areas near the player.
- **Stone under the open sky is wet, but it only glints.** Wood, cloth, earth and grass stay dull. A few puddles lie in the low spots, never on grass and never under a roof. A lamp lies on the ground as a short soft smear, a window not at all. Khaled found the reflections far too strong (2026-12-24, weaker since 2026-12-25): a light that means something must always win against its mirror.
- **Trees and rocks are quiet,** so nobody looks at them first.

To change a color everywhere: models in `art/palette.json` and `tools/blender/kit.py` (round wood wears bark there, and a mixed color keeps its material), ground and walls in `tools/world/Paints.cs`. Then run `tools/world/all.sh`.

**Done when**

- [x] No object uses Unity’s default material.
- [x] In the grey version you still find the hero first (looked at in `builds/check/`, not in a test with people).

## Step 10. Light, fog and sky

**Built on 2026-12-24** in `tools/world/Night.cs`, always in this order: sky, light from everywhere, moon, the giant’s light, windows, fog, mountains, the visible beam, and the last touches.

- **Only the giant’s light throws hard shadows.** A dark patch must mean "here you are safe".
- **The giant stays darker than the fog behind it.** Otherwise it disappears.
- **Tone mapping is Neutral since Midnight Rain.** Lamps and wet glitter are far brighter than the night, and the curve brings them back into the picture. (In the first look it was off: the project had another one on without saying so, and it washed out every color.)
- **Rain, mist and fog banks** belong to this step now: low banks that are lighter than the night and drift, a thin mist at the feet of things, clear air around the hero. No rain under a roof. No specks around the camera.
- **No pixel filter.** Khaled’s pictures are smooth, and small letters and far windows would suffer.

**Done when**

- [x] The corner looks like the key image and close to Khaled’s concept picture (compared side by side).
- [ ] Khaled says yes to it. **Waiting for Khaled**

## Step 11. Animation

**Built on 2026-12-24.** Moved by code, without animation files. Since Midnight Rain the rabbit and its twin have a real skeleton (`Rabbit.fbx`, `Twin.fbx`): `ToyRig.cs` turns the bones, ears, scarf, key and tail hang on springs, `HeroLook.cs` makes the run, the jump and the landing, `ToyActs.cs` the small things the rabbit does when you leave it alone, `Follower.cs` the ten poses of the twin. `Breath.cs` and `Flicker.cs` move the world.

| Hero | What it does |
|---|---|
| Idle | Breathes, the ears follow a little late. Left alone it hugs its scarf, looks at its key, pulls its ear, shivers or shakes off the rain |
| Run | Small hops, leans forward and into turns |
| Jump | Crouches for a moment, stretches, lands on its belly |
| Glide | The ears open like wings, the body tilts |
| Hide | Ducks when the light is near, peeks, hides its eyes, makes itself small or listens |
| Seen | Shakes |

The world moves too: sails, washing, smoke, water, grass, the head and the breath of the giant. The follower never moves while you look, but it stands in another pose when you look again. Standing still and looking behind you, the rabbit turns around and looks there too.

**Done when**

- [x] The hero moves when you do not touch anything.
- [ ] With the sound off a person can tell what every action was. **Waiting for players**

## Step 12. Effects

**Built on 2026-12-24.** Dust at the feet, a ring when you land, air along the ears, the beam of the giant, the rising air of the gorge (thin pale lines and nothing else, since 2026-12-25), a window that dies with a puff, an eye that closes when you are caught, and a sign that shows who caught you. Few particles, all in our colors. What flies up at a jump has the color of mist and water, never violet.

**Done when**

- [ ] A person turns the sound off and still understands what happened. **Waiting for players**

## Step 13. Sound and music

**Done on 2026-12-24, but nobody has listened to it yet.** All 122 sounds and the music are in the game. Khaled chose the recordings, all of them CC0 (`audio/licenses.csv`). Claude cut and mixed them with scripts (`audio/production/`) and wrote the music. Everything was checked by measuring, not by ear. The tables below are what we asked for. How it is built: `docs/tech-spec.md`, "Sound".

Silence feels broken. The first corner already needs sound.

**The sound of the whole game.** A toy village at night, heard from close by: wood, cloth, stone, wool, breath. Small, soft and dry. Only the danger is deep. The quiet between the sounds is what makes it scary.

- **Yes:** real things recorded close, soft beginnings, short endings, a little crooked and handmade.
- **No:** arcade beeps, cartoon boings, film trailer booms, screams, monster growls, jump scares, shiny magic sparkle.
- **Three families you can tell apart with closed eyes.** The light is a clear tone, like glass. The follower is dull and dry, never a tone. Home (bus, the first glide, the lives that are left) is warm and a little out of tune.
- **Who may be loud:** first the danger, then what you do, then the place, then the music.
- **State:** in = the finished sound is in the game.
- **Need:** 1 = you cannot play fairly without it. 2 = the place feels dead without it. 3 = nice to have.

**You**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `step_stone-1` to `-4` | Each step on stone and road | Bare soft paw on stone. Light and dry, nearly nothing. Fingertips on a table | Shoes, boots | 0.1 s | 2 | in |
| `step_earth-1` to `-4` | Each step on soil and in the grass | The same paw, softer and duller, with a few crumbs of earth. Fingers on cloth | Snow, gravel | 0.1 s | 2 | in |
| `step_wood-1` to `-4` | Each step on planks, roofs, wagons | The same paw, small and hollow | A drum | 0.1 s | 3 | in |
| `jump` | You throw yourself | A quick pull of cloth and a tiny breath out. Brave, a little clumsy | A cartoon spring, a voice with words | 0.25 s | 2 | in |
| `land` | You come down on your belly | A small cushion falls on a wooden floor. Soft, with a little weight | A heavy body, pain | 0.3 s | 2 | in |
| `ears_open` | You start to glide | Two pieces of cloth snap open, like a small umbrella | A parachute, a bird | 0.25 s | 2 | in |
| `glide` | While you glide | Air along soft ears. Louder and higher the faster you fly. Free and calm | A storm, an aircraft | 6 s loop | 2 | in |
| `warm_air` | Inside the rising air of the gorge | A low, round, warm breath from below that carries you | Fire, a machine | 4 s loop | 2 | in |
| `breath` | In the cave, faster when the follower is near | Your own small breath through the nose, very close. Scared, but trying to be quiet | Panting, crying, a grown-up | 4 s loop | 2 | in |
| `thrown_back` | You are put back after a catch or a fall | A cloth whoosh played backwards that ends in a soft stop | A sci-fi rewind, tape noise | 0.4 s | 2 | in |

**The giant and its light**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `light_search` | Always, louder and to the side where the light is | A low, steady glass hum, two tones that rub on each other. Calm, cold, patient | An electric buzz, a UFO | 4 s loop | 1 | in |
| `light_suspicious` | It noticed something | Two small glass notes going up, like a question. You hold your breath | A phone, an alarm | 0.8 s | 1 | in |
| `light_seen` | It sees you, higher until it catches you | One clear tight tone, like a wet finger on a glass, rising. Stops at once when you hide | A siren, a scream | 2 s loop | 1 | in |
| `light_lost` | It lost you | The same tone sinks and lets go. Relief, but not safety | A sad game-over tune | 1 s | 1 | in |
| `giant_turn` | The head turns far | An old heavy wooden door, very slow and far above you | A robot, metal gears, a roar | 1.5–3 s, three versions | 2 | in |
| `giant_sits` | The door opens and the giant is in a new place | One deep, long groan of wood and stone, more felt than heard | An explosion, a voice | 3 s | 3 | in |

**What follows you**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `follower_step-1` to `-4` | Each of its steps, louder the nearer it is | One dull, dry, heavy tap, as if something hollow is put down carefully. Slow and even. It has time | Boots, a horse, a zombie dragging a foot | 0.4 s | 1 | in |
| `follower_stands` | You look at it and it stops | A very short creak that breaks off. After that total silence: it stands, it is not gone | A gasp, a jump scare | 0.5 s | 1 | in |
| `follower_near` | Closer than about 4 m | A nearly silent rustle of dry cloth right behind your ear | Whispered words, breathing | 3 s loop | 3 | in |

**What happens**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `caught` | The light or the follower has you | One deep, soft hit and a wooden shutter that falls shut. Sudden, over at once | A trailer boom, an electric shock | 0.7 s | 1 | in |
| `house_dies` | You lose a life, and one of the eight houses goes dark | A small glass sound that falls, like a lamp somebody turns off far away. Sad | Broken glass, a crash | 0.9 s | 1 | in |
| `night_won` | The last life is gone | Everything stops, then one low, tired note of an old bell | A losing jingle | 2 s | 2 | in |
| `gate_falls` | The door behind you falls shut | A thick wooden door drops, dust runs down. No way back, but safe | A prison, metal | 0.9 s | 2 | in |
| `gate_opens` | The door in front of you goes up | Wood slides on stone, a rope pulls. Slow, then air from outside comes in | A machine | 0.6 s | 2 | in |
| `feather` (old name) | You enter the gorge, and the ears can glide from now on | Four soft notes going up, on a small music box or kalimba. The warmest moment before the bus | A coin, magic sparkle | 1.6 s | 2 | in |

**The five places.** Loops lie quietly under everything. The single sounds come at random, 8 to 25 seconds apart, so nobody hears a pattern.

| File | Where | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `village_air` | Village | Thin mountain wind around roof corners, very high up. Empty, not stormy | A blizzard, city noise, crickets | 60 s loop | 2 | in |
| `village_shutter-1` to `-3` | Village | One loose wooden shutter knocks once or twice. Somebody left in a hurry | A knock on a door | 0.5 s | 2 | in |
| `village_bell` | Village, at the tower | One old bell. The ring stops too early, as if a hand holds it | A church on Sunday | 2 s | 2 | in |
| `village_washing` | Village | Cloth on a line moves in the wind | A flag in a storm | 1 s | 3 | in |
| `waterfall_far` | Village ravine, gorge | Water that falls and never hits the ground. Only air and mist | A river, a splash | 10 s loop | 3 | in |
| `grass_air` | High grass | Wide dry grass that moves like slow water | Rain, leaves | 60 s loop | 2 | in |
| `grass_run-1` to `-4` | You run in the grass | Dry stems along your fur, clearly louder than standing still: the player learns to stand still | Paper, plastic | 0.3 s | 1 | in |
| `grass_other-1` to `-3` | While you stand still | The same rustle a few metres away. It was not you | An animal, a growl | 0.6 s | 2 | in |
| `swing` | The tree with the swing | Two slow rope creaks, to and fro | A playground, children | 2 s loop | 3 | in |
| `mill_sails` | Around the mill | A huge slow wooden turn and cloth through air, once for each sail, so you can time your run | A helicopter, a modern wind turbine | One turn, loop | 2 | in |
| `mill_inside` | In the mill | Big wooden wheels, slow and dull, with grain dust | A factory, a clock | 8 s loop | 3 | in |
| `gorge_air` | Gorge | Very wide, soft wind with a lot of room. Beautiful and lonely, no danger from behind | A storm, a desert | 60 s loop | 2 | in |
| `gorge_flags` | Gorge, at the flags | Long heavy cloth, slow waves | A sports event | 6 s loop | 3 | in |
| `cloud_air` | While you are in a cloud. Never heard since the clouds are gone | Everything gets muffled, like a head under a blanket | Water, a splash | 6 s loop | 3 | in, not used |
| `cave_air` | Cave | Nearly nothing: a low, close room tone. You begin to listen | A horror drone, a howl | 60 s loop | 2 | in |
| `cave_drop-1` to `-5` | Cave | Single drops into a shallow puddle, each with a long echo | A tap in a kitchen | 1.5 s | 2 | in |
| `cave_mushroom` | Close to big mushrooms | A tiny warm glassy hum | The light of the giant: it must never be mixed up | 6 s loop | 3 | in |
| `road_air` | Road | Cold open air and a high singing of wires | A highway, traffic | 60 s loop | 2 | in |
| `wagon_roll` | At each wagon | Rusty wheels on rails, slow, with a knock at each joint. You hear from which side it comes | A fast train | 4 s loop | 1 | in |
| `lamp_flicker` | The one street lamp that still flickers | Small dry electric ticks | Sparks, an explosion | 1 s | 3 | in |
| `phone_hangs` | The telephone box | The receiver knocks on glass, very softly. No voice in it | A ringing phone | 1.5 s loop | 3 | in |

**The bus and the ending**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `bus_honk` | In the first seconds, far below | Two short honks of a small old bus. Friendly, a little out of tune: come home | A truck, an angry driver | 0.9 s | 2 | in |
| `bus_engine` | Louder as you come near, and in the drive | An old round motor that purrs and waits. The safest sound of the game | A sports car, a tractor | 2 s loop | 2 | in |
| `bus_door` | You are in | Air goes out, the door folds shut. All danger is suddenly outside and dull | A lift, a prison door | 1.1 s | 2 | in |
| `bus_drive` | The drive out | Inside the bus: soft shaking, loose windows, seats | A rally | 10 s loop | 3 | in |
| `tunnel` | Under the giant | The same bus, but close and hollow. The outside is cut off | A train | 8 s loop | 3 | in |
| `guest_sits` | Something sits down in the dark | A seat gives way under a weight, very slowly. Quiet. The player should doubt it | A jump scare | 1.3 s | 2 | in |
| `light_saved-1` to `-8` | The end card, one for each life that is left | One warm note each, going up, on the instrument of the first glide. All eight make the whole melody | A score counter | 0.6 s each | 2 | in |

**Menus**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `button_over` | The mouse or the keys reach a button | A fingertip on wood, nearly silent | A beep | 0.03 s | 3 | in |
| `button_press` | A button is pressed | One dry wooden tick | A plastic click, a coin | 0.05 s | 2 | in |

**For every file**

- Short sounds: mono WAV, 44.1 kHz, 16 bit, loudest point about 3 dB under full, no silence at the start, no echo in the recording. Only the cave drops and the bell bring their own echo.
- Several versions of one sound differ a little in force and tone, never in the material.
- Loops have no single sound that you recognise when it comes again.
- Steps, cloth, breath, cushion, door, glass and wood: try your own phone first. Wind, water, motor and wires: a library.

**Music**

- **The vibe: a lullaby in an empty house.** It gives you goosebumps because it is gentle and something in it is wrong. Never loud, never a jump scare.
- **What it is made of:** a slow old music box, a little out of tune, far away in another room. Below it one deep, soft tone that you feel more than hear. Later a child-like humming without words, never quite clean. About 60 beats a minute, minor key, with long gaps. The gaps are the scary part.
- **Not:** film trailer drums, screaming violins, church choirs, synth beats, whispered words, happy fantasy music.
- **It leaves room.** No dull taps, or you take them for steps. No steady high glass tone, or you take it for the light. It is always quieter than the danger.
- **One piece in four layers. The places add them, not the prizes.**

| Place | Layers | What you hear |
|---|---|---|
| Village | 1 | Only the music box, single notes with long gaps |
| High grass | 1 and 2 | The deep tone joins. Something is with you now |
| Gorge | 1 and 2 | The same, wide and beautiful. The one moment to breathe |
| Cave | None | The music stops in the gate. Only drops, your breath and its steps |
| Road | 1 to 4 | Everything comes back at once: the humming (3), then a slow heartbeat of low strings (4) that pushes you to the bus |
| Drive out | 1 to 4, then 1 | The melody is whole for the first time, warm and nearly happy. When the wrong passenger sits down, only the music box is left, one note too low |

- **Today** it is a first score by Claude: one phrase, played with single recorded notes of a real music box, a cello and a hummed tone. A person who plays or writes music would still make it better. On the jam’s itch.io page several people offer it for free.
- **Celeste is only for listening.** Her music needs a license.

**New sounds later:** only with a known author and an exact license. CC0 is the simplest. A raw recording never goes into Git: it lies in `audio/raw/`, which Git ignores.

**Done when**

- [x] Every sound of the tables is in the game and plays at its moment. Checked by a script that writes down what sounds in a whole run
- [ ] With closed eyes you know when the light is close, when you are safe and when you won something. **Waiting for Khaled and players**

## Step 14. Does it run, as a download and in a browser?

Since 2026-12-24 the Windows download build is the main one, and the web build stays and must keep working. **Numbers of 2026-12-24, late evening, with Midnight Rain. They will be measured once more at the end.** Tools: `node tools/windows-check.mjs` (the exe photographs and times itself in all five places), `node tools/check.mjs web`, `node tools/browser-check.mjs`.

| Limit | Good | Stop and fix | Now |
|---|---|---|---|
| Web download | Under 95 MB zipped | The jam allows 100 | 63.1 MB. The old goal of 30 and the stop at 60 are cancelled |
| Windows download | The rules of the jam name no limit for it | | 109.7 MB zipped, 255 MB unpacked. On 2026-12-25: 120.6 MB zipped, 280 MB unpacked |
| Web: pictures per second, processor 4 times slower | 60 | Under 30 | 64, at the limit (14.8 ms of work for each picture) |
| Windows: pictures per second at 1920 x 1080, RTX 3080 | 60 | Under 30 | 450 to 830, no error in its log |
| Lights with shadows | 1 | 2 | 1 |
| Laptop without a graphics card | 60 | Under 30 | **Not tested** |

- itch.io takes a ZIP with `index.html` at the top level, at most 1,000 files, and Brotli files that end in `.br`.
- For the very last build set Enable Exceptions to None, but only after a full run without any exception.
- **Khaled:** your PC hides problems. Borrow a normal laptop, or ask someone in the Discord for a screen recording with the frame rate.

**Done when**

- [x] The corner runs smoothly in a browser on this computer.
- [ ] The same on an ordinary laptop. **Waiting for Khaled**
