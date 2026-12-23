# Gate 4: One finished corner

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 8. Find and make the models

**State 2026-12-24:** the corner is the village, and all its models are made by Claude in Blender (`tools/blender/`, list in `docs/assets-wanted.md`). The way below is for the models that Khaled wants to make in Tripo later. A Tripo model replaces ours when it has the same name and size.

**Test this first.** Make one small rock with Smart Mesh in Tripo and try to export it. [Tripo’s fact sheet](https://www.tripo3d.ai/blog/tripo-fact-sheet-models-features-export-integrations) says that the free plan can export only H2.5 models. Our asset log says you have the free plan with jam credits. If the export is locked, use H2.5. Our script below brings those models down to a small size as well.

**One model, from idea to game**

1. **ChatGPT draws the object** in the style of the key image. You say yes or no before any credit is spent.
2. **ChatGPT draws it again as a color code:** roof red, walls yellow, wood blue, stone green, windows white. Tripo can paint shadows into the texture. With a color code our script still finds every part.
3. **Tripo makes the model** from the color code. For the hero and the giant give it 2 to 4 views.
4. **The script shows the parts,** you or Claude Code say which part gets which color, and it saves a small clean model: right size, pivot at the feet, only our colors.
5. **Unity** gets the clean file. Every model uses the same material.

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

Good for stand-ins, grass and small things. The hero, the giant, the houses and the prizes must be ours, or this could be anybody’s game. The script gives free models our colors too.

| Where | Good for | License |
|---|---|---|
| [Kenney](https://kenney.nl/support), [Quaternius](https://quaternius.com), [KayKit](https://kaylousberg.itch.io) | Simple shapes that fit our style | CC0: free, no credit needed. Check the license file in each pack |
| Poly Haven, ambientCG | Realistic textures. We need almost none | CC0 |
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

**Built on 2026-12-24.** One material and no pictures: the color sits on the corners of the models, and one shader paints them in four calm steps.

- **Orange means home, prize or way out.** Less than 5% of the picture.
- **The hero is the lightest shape.**
- **Dark is violet, never black.**
- **The path is lighter than the ground, raised ground is green.** That is our arrow.
- **Trees and rocks are quiet,** so nobody looks at them first.

To change a color everywhere: models in `art/palette.json` and `tools/blender/kit.py`, ground and walls in `tools/world/Paints.cs`. Then run `tools/world/all.sh`.

**Done when**

- [x] No object uses Unity’s default material.
- [x] In the grey version you still find the hero first (looked at in `builds/check/`, not in a test with people).

## Step 10. Light, fog and sky

**Built on 2026-12-24** in `tools/world/Night.cs`, always in this order: sky, light from everywhere, moon, the giant’s light, windows, fog, mountains, the visible beam, and the last touches.

- **Only the giant’s light throws hard shadows.** A dark patch must mean "here you are safe".
- **The giant stays darker than the fog behind it.** Otherwise it disappears.
- **Tone mapping is off.** The project had it on without saying so, and it washed out every color.
- **No pixel filter.** Khaled’s pictures are smooth, and small letters and far windows would suffer.

**Done when**

- [x] The corner looks like the key image and close to Khaled’s concept picture (compared side by side).
- [ ] Khaled says yes to it. **Waiting for Khaled**

## Step 11. Animation

**Built on 2026-12-24.** Simple shapes moved by code, without a skeleton: `HeroLook.cs`, `Follower.cs`, `Breath.cs`, `Flicker.cs`.

| Hero | What it does |
|---|---|
| Idle | Breathes, the ears follow a little late |
| Run | Small hops, leans forward and into turns |
| Jump | Presses down, stretches, lands on its belly |
| Glide | The ears open like wings, the body tilts |
| Hide | Ducks when the light is near |
| Seen | Shakes |

The world moves too: sails, washing, clouds, smoke, water, grass, the head and the breath of the giant. The follower never moves while you look, but it stands in another pose when you look again.

**Done when**

- [x] The hero moves when you do not touch anything.
- [ ] With the sound off a person can tell what every action was. **Waiting for players**

## Step 12. Effects

**Built on 2026-12-24.** Dust at the feet, a ring when you land, air along the ears, the beam with dust in it, a window that dies with a puff, an eye that closes when you are caught, and a sign that shows who caught you. Few particles, all in our colors.

**Done when**

- [ ] A person turns the sound off and still understands what happened. **Waiting for players**

## Step 13. Sound and music

Silence feels broken. The first corner already needs sound.

**The sound of the whole game.** A toy village at night, heard from close by: wood, cloth, stone, wool, breath. Small, soft and dry. Only the danger is deep. The quiet between the sounds is what makes it scary.

- **Yes:** real things recorded close, soft beginnings, short endings, a little crooked and handmade.
- **No:** arcade beeps, cartoon boings, film trailer booms, screams, monster growls, jump scares, shiny magic sparkle.
- **Three families you can tell apart with closed eyes.** The light is a clear tone, like glass. The follower is dull and dry, never a tone. Home (bus, feather, saved lights) is warm and a little out of tune.
- **Who may be loud:** first the danger, then what you do, then the place, then the music.
- **State:** P = a placeholder made by `tools/make-sounds.mjs` is in the game. – = missing.
- **Need:** 1 = you cannot play fairly without it. 2 = the place feels dead without it. 3 = nice to have.

**You**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `step_stone-1` to `-4` | Each step on stone and road | Bare soft paw on stone. Light and dry, nearly nothing. Fingertips on a table | Shoes, boots | 0.1 s | 2 | – |
| `step_earth-1` to `-4` | Each step on soil and in the grass | The same paw, softer and duller, with a few crumbs of earth. Fingers on cloth | Snow, gravel | 0.1 s | 2 | – |
| `step_wood-1` to `-4` | Each step on planks, roofs, wagons | The same paw, small and hollow | A drum | 0.1 s | 3 | – |
| `jump` | You throw yourself | A quick pull of cloth and a tiny breath out. Brave, a little clumsy | A cartoon spring, a voice with words | 0.25 s | 2 | – |
| `land` | You come down on your belly | A small cushion falls on a wooden floor. Soft, with a little weight | A heavy body, pain | 0.3 s | 2 | – |
| `ears_open` | You start to glide | Two pieces of cloth snap open, like a small umbrella | A parachute, a bird | 0.25 s | 2 | – |
| `glide` | While you glide | Air along soft ears. Louder and higher the faster you fly. Free and calm | A storm, an aircraft | 6 s loop | 2 | – |
| `warm_air` | Inside a column of warm air | A low, round, warm breath from below that carries you | Fire, a machine | 4 s loop | 2 | – |
| `breath` | In the cave, faster when the follower is near | Your own small breath through the nose, very close. Scared, but trying to be quiet | Panting, crying, a grown-up | 4 s loop | 2 | – |
| `thrown_back` | You are put back after a catch or a fall | A cloth whoosh played backwards that ends in a soft stop | A sci-fi rewind, tape noise | 0.4 s | 2 | – |

**The giant and its light**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `light_search` | Always, louder and to the side where the light is | A low, steady glass hum, two tones that rub on each other. Calm, cold, patient | An electric buzz, a UFO | 4 s loop | 1 | P |
| `light_suspicious` | It noticed something | Two small glass notes going up, like a question. You hold your breath | A phone, an alarm | 0.8 s | 1 | P |
| `light_seen` | It sees you, higher until it catches you | One clear tight tone, like a wet finger on a glass, rising. Stops at once when you hide | A siren, a scream | 2 s loop | 1 | P |
| `light_lost` | It lost you | The same tone sinks and lets go. Relief, but not safety | A sad game-over tune | 1 s | 1 | P |
| `giant_turn` | The head turns far | An old heavy wooden door, very slow and far above you | A robot, metal gears, a roar | 1.5–3 s, three versions | 2 | – |
| `giant_sits` | The door opens and the giant is in a new place | One deep, long groan of wood and stone, more felt than heard | An explosion, a voice | 3 s | 3 | – |

**What follows you**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `follower_step-1` to `-4` | Each of its steps, louder the nearer it is | One dull, dry, heavy tap, as if something hollow is put down carefully. Slow and even. It has time | Boots, a horse, a zombie dragging a foot | 0.4 s | 1 | P (one version) |
| `follower_stands` | You look at it and it stops | A very short creak that breaks off. After that total silence: it stands, it is not gone | A gasp, a jump scare | 0.5 s | 1 | P |
| `follower_near` | Closer than about 4 m | A nearly silent rustle of dry cloth right behind your ear | Whispered words, breathing | 3 s loop | 3 | – |

**What happens**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `caught` | The light or the follower has you | One deep, soft hit and a wooden shutter that falls shut. Sudden, over at once | A trailer boom, an electric shock | 0.7 s | 1 | P |
| `house_dies` | One of the eight lights goes out | A small glass sound that falls, like a lamp somebody turns off far away. Sad | Broken glass, a crash | 0.9 s | 1 | P |
| `night_won` | The last light is gone | Everything stops, then one low, tired note of an old bell | A losing jingle | 2 s | 2 | – |
| `gate_falls` | The door behind you falls shut | A thick wooden door drops, dust runs down. No way back, but safe | A prison, metal | 0.9 s | 2 | P |
| `gate_opens` | The door in front of you goes up | Wood slides on stone, a rope pulls. Slow, then air from outside comes in | A machine | 0.6 s | 2 | – |
| `feather` | You take the golden feather | Four soft notes going up, on a small music box or kalimba. The warmest moment before the bus | A coin, magic sparkle | 1.6 s | 2 | P |

**The five places.** Loops lie quietly under everything. The single sounds come at random, 8 to 25 seconds apart, so nobody hears a pattern.

| File | Where | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `village_air` | Village | Thin mountain wind around roof corners, very high up. Empty, not stormy | A blizzard, city noise, crickets | 60 s loop | 2 | – |
| `village_shutter-1` to `-3` | Village | One loose wooden shutter knocks once or twice. Somebody left in a hurry | A knock on a door | 0.5 s | 2 | – |
| `village_bell` | Village, at the tower | One old bell. The ring stops too early, as if a hand holds it | A church on Sunday | 2 s | 2 | – |
| `village_washing` | Village | Cloth on a line moves in the wind | A flag in a storm | 1 s | 3 | – |
| `waterfall_far` | Village ravine, gorge | Water that falls and never hits the ground. Only air and mist | A river, a splash | 10 s loop | 3 | – |
| `grass_air` | High grass | Wide dry grass that moves like slow water | Rain, leaves | 60 s loop | 2 | – |
| `grass_run-1` to `-4` | You run in the grass | Dry stems along your fur, clearly louder than standing still: the player learns to stand still | Paper, plastic | 0.3 s | 1 | – |
| `grass_other-1` to `-3` | While you stand still | The same rustle a few metres away. It was not you | An animal, a growl | 0.6 s | 2 | – |
| `swing` | The tree with the swing | Two slow rope creaks, to and fro | A playground, children | 2 s loop | 3 | – |
| `mill_sails` | Around the mill | A huge slow wooden turn and cloth through air, once for each sail, so you can time your run | A helicopter, a modern wind turbine | One turn, loop | 2 | – |
| `mill_inside` | In the mill | Big wooden wheels, slow and dull, with grain dust | A factory, a clock | 8 s loop | 3 | – |
| `gorge_air` | Gorge | Very wide, soft wind with a lot of room. Beautiful and lonely, no danger from behind | A storm, a desert | 60 s loop | 2 | – |
| `gorge_flags` | Gorge, at the flags | Long heavy cloth, slow waves | A sports event | 6 s loop | 3 | – |
| `cloud_in` | You fly into a cloud | Everything gets muffled for a moment, like a head under a blanket | Water, a splash | 0.6 s | 3 | – |
| `cave_air` | Cave | Nearly nothing: a low, close room tone. You begin to listen | A horror drone, a howl | 60 s loop | 2 | – |
| `cave_drop-1` to `-5` | Cave | Single drops into a shallow puddle, each with a long echo | A tap in a kitchen | 1.5 s | 2 | – |
| `cave_mushroom` | Close to big mushrooms | A tiny warm glassy hum | The light of the giant: it must never be mixed up | 6 s loop | 3 | – |
| `road_air` | Road | Cold open air and a high singing of wires | A highway, traffic | 60 s loop | 2 | – |
| `wagon_roll` | At each wagon | Rusty wheels on rails, slow, with a knock at each joint. You hear from which side it comes | A fast train | 4 s loop | 1 | – |
| `lamp_flicker` | The one street lamp that still flickers | Small dry electric ticks | Sparks, an explosion | 1 s | 3 | – |
| `phone_hangs` | The telephone box | The receiver knocks on glass, very softly. No voice in it | A ringing phone | 1.5 s loop | 3 | – |

**The bus and the ending**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `bus_honk` | In the first seconds, far below | Two short honks of a small old bus. Friendly, a little out of tune: come home | A truck, an angry driver | 0.9 s | 2 | P |
| `bus_engine` | Louder as you come near, and in the drive | An old round motor that purrs and waits. The safest sound of the game | A sports car, a tractor | 2 s loop | 2 | P |
| `bus_door` | You are in | Air goes out, the door folds shut. All danger is suddenly outside and dull | A lift, a prison door | 1.1 s | 2 | P |
| `bus_drive` | The drive out | Inside the bus: soft shaking, loose windows, seats | A rally | 10 s loop | 3 | – |
| `tunnel` | Under the giant | The same bus, but close and hollow. The outside is cut off | A train | 8 s loop | 3 | – |
| `guest_sits` | Something sits down in the dark | A seat gives way under a weight, very slowly. Quiet. The player should doubt it | A jump scare | 1.3 s | 2 | P |
| `light_saved-1` to `-8` | The result, one for each saved light | One warm note each, going up, on the instrument of the feather. All eight make the whole melody | A score counter | 0.6 s each | 2 | – |

**Menus**

| File | When | What exactly, and how it feels | Must not sound like | Length | Need | State |
|---|---|---|---|---|---|---|
| `button_over` | The mouse or the keys reach a button | A fingertip on wood, nearly silent | A beep | 0.03 s | 3 | – |
| `button_press` | A button is pressed | One dry wooden tick | A plastic click, a coin | 0.05 s | 2 | – |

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

- **Ask a person first.** On the jam’s itch.io page several people offer free music. Someone who writes four layers for us is better than any library.
- **If nobody answers:** one creepy music box or lullaby track with a CC0 or CC BY license, off in the cave.
- **Celeste is only for listening.** Her music needs a license.

**ChatGPT**

- Finds tracks and sounds. For each one it gives the link, the author and the exact license. No license, no use.

**Claude Code**

- Three groups: Music, Sound, Night. In the browser only their volume works. Mixer effects do not, so the music gets quieter by code.
- Nothing plays before the first click.
- Loops can click at the seam in a browser. So two copies of a loop fade into each other.
- Every sound plays with a slightly different pitch, 8% up or down.

| Library | License | Careful |
|---|---|---|
| [Freesound](https://freesound.org), filter CC0 | CC0 | Other sounds there need credit or forbid paid use |
| [Kenney audio](https://kenney.nl/assets/category:Audio) | CC0 |  |
| [Sonniss GDC bundles](https://sonniss.com/gameaudiogdc) | Free in games | You may not share the raw files. Never commit them to our public repo |

Paste into Claude Code:

```text
Do step 13 from docs/steps/4-beauty-corner.md. Start with placeholder sounds made in code so nothing is silent, then replace them one by one with the files in audio/. Keep raw library files out of Git.
```

**Details for Claude Code**

- AudioMixer groups Music, SFX and Ambient with the exposed values `MusicVol` and `SFXVol`. On the web only volume works. No Duck Volume, no filters: lower the music by 6 dB in code when the light is near.
- The mixer can only be created in the Editor window. Ask Khaled to click if you cannot.
- Import: music Compressed In Memory, short sounds Decompress On Load, everything except music in mono. Pitch must stay positive on the web, so make the reversed sound as a file.
- All music layers have the same length and start together with `PlayScheduled`. Change only their volume.

**Done when**

- [ ] With closed eyes you know when the light is close, when you are safe and when you won something.

## Step 14. Does it run in a browser?

**Measured on 2026-12-24** with `node tools/check.mjs web` and `node tools/browser-check.mjs`:

| Limit | Good | Stop and fix | Now |
|---|---|---|---|
| Download | Under 30 MB | 60 MB. The jam allows 100 | 27.9 MB |
| Pictures per second, processor 4 times slower | 60 | Under 30 | 105 |
| Lights with shadows | 1 | 2 | 1 |
| Laptop without a graphics card | 60 | Under 30 | **Not tested** |

- itch.io takes a ZIP with `index.html` at the top level, at most 1,000 files, and Brotli files that end in `.br`.
- For the very last build set Enable Exceptions to None, but only after a full run without any exception.
- **Khaled:** your PC hides problems. Borrow a normal laptop, or ask someone in the Discord for a screen recording with the frame rate.

**Done when**

- [x] The corner runs smoothly in a browser on this computer.
- [ ] The same on an ordinary laptop. **Waiting for Khaled**
