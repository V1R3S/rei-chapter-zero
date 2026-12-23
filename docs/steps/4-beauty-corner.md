# Gate 4: One finished corner

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 8. Find and make the models

Start with one corner: the first house, the hero and the light. Not the whole valley.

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

One material and one tiny picture color the whole world.

The same corner in six stages (`art/references/guide-stage1.jpg` to `guide-stage6.jpg`, made as a test in a browser, with stand-ins):

1. **Cubes** (Steps 2 to 5). The rules already work.
2. **Shapes** (Step 8). Real models, still grey. Do you know every shape?
3. **Colors** (Step 9). Flat colors without light. Every color has a job.
4. **Light** (Step 10). All shadows come from the giant’s light. The windows glow.
5. **Fog and sky** (Step 10). Far things get lighter, and the giant becomes huge.
6. **Effects** (Steps 10 and 12). The beam, the glow, dust and a little contrast.

**Claude Code**

- One material for the world. It reads `palette.png`, a picture with one small square per color. Import it into `game/Assets/_Rei/Art/` with Filter Point, no compression and no mipmaps, or the colors bleed.
- One shader for everything: three steps of light instead of a smooth gradient, a purple shadow color instead of black, a thin cool edge on the side of the giant, darker feet, and small random changes in brightness so nothing looks like plastic.
- Four more materials, and no others: things that glow, water, the light cone, the sky.
- To change a color everywhere, change one line in `art/palette.json` and run the script with `palette`.

**Five color rules**

- **Orange means home, prize or goal.** It covers less than 5% of the picture. Look at stage 6: the few windows are enough.
- **The hero is the lightest shape** near the middle of the picture.
- **Dark is purple, never black.** Near-black stays under a third of the picture.
- **The path is a little lighter than the ground.** That is our arrow.
- **Trees and rocks are as bright as the ground,** so nobody looks at them.

Paste into Claude Code:

```text
Do step 9 from docs/steps/4-beauty-corner.md. One shared toon shader and one palette material for everything in the frame. Use the Unity plugin’s toon shading guide. Then run look-check and show me the grey version of the capture too.
```

**Details for Claude Code**

- Write one URP shader by hand, `Rei/Toon`. The toon recipe in the Unity plugin only covers the main light. **Our strongest light is an additional light**, so the shader needs the keywords `_ADDITIONAL_LIGHTS` and `_ADDITIONAL_LIGHT_SHADOWS`, and `GetAdditionalLight(i, positionWS, shadowMask)` to receive its shadows.
- Light steps for the start: 0.27, 0.59, 0.84 and 1 of the light. Edge light: fresnel to the power of 2.6, only on faces that look up or towards the giant, color (0.62, 0.66, 1).
- Bright areas lose color, like film: `m = max(r, g, b); color = lerp(color, m * lightColor, saturate((m - 0.55) * 0.7))`.
- Feet: up to 30% darker in the lowest half metre. Random brightness: world-space noise, 10%.
- Windows, prizes and the lamp use an unlit material with a value above 1, so only they pass the bloom threshold.

**Done when**

- [ ] No object uses Unity’s default material.
- [ ] In the grey version you still find the hero first.

## Step 10. Light, fog and sky

Light before more models. This is where cheap turns into beautiful.

Always in this order. Look at the picture after every line, and compare it with the stages above.

| Order | What | Start with |
|---|---|---|
| 1 | Sky | A gradient: dark violet above, light violet at the horizon, small stars only high up |
| 2 | Light from everywhere | Gradient: cool violet from above, warm purple from below. Shadows stay alive |
| 3 | Moon | One directional light from the left, pale violet, intensity about 1, no shadows |
| 4 | The giant’s light | The spot light from step 3. The only shadows in the game |
| 5 | Windows | A glowing material and a soft orange patch on the ground. Not real lights: two real ones near the hero are enough |
| 6 | Fog | The color of the horizon. Starts at 20 m, strong at 130 m, thicker near the ground |
| 7 | Mountains | Three flat layers, each one lighter than the one in front |
| 8 | The visible beam | A cone mesh with soft edges, added on top. Slow streaks and dust inside |
| 9 | Last touches | Bloom 0.3 with threshold 1.1, vignette 0.2, saturation +8, contrast +5, tonemapping Neutral |

- **The giant stays darker than the fog behind it.** Otherwise it disappears.
- **Dark shapes in front, light behind.** This gives depth for free.
- **Shadows get shorter near the giant,** because its light comes from above. So the last hiding places need roofs, not walls. The game gets harder by itself.

**One test from A Short Hike.** When the corner is lit, make a second version with a pixel filter: the 3D picture is drawn small and made big again without smoothing. Compare the two captures next to each other, and again as small as a thumbnail. You decide, and the answer goes into `docs/decisions.md`.

Paste into Claude Code:

```text
Do step 10 from docs/steps/4-beauty-corner.md, one line of the table at a time, with a capture after each line. Compare every capture with the key image and tell me which line changed the most. At the end show me the same frame with and without the pixel filter.
```

**Details for Claude Code**

- Colors in the test picture: sky top `#171038`, sky low `#7352a8`, horizon `#b083c9`; light from everywhere `#8d86ff` from above and `#3b2a6e` from below; moon `#a9a4ff`; fog near `#3a2a78`, far `#8a68c0`; the light `#d2fbe8`, red `#ff4d6d`; windows `#ffb347` with a centre of `#ffdc9a`.
- Fog in the shader: `f = 1 - exp(-pow(distance * 0.0098, 1.45))`, plus up to 0.42 near the ground for things more than 16 m away, never above 0.93. The giant takes only 40% of it, so it stays dark.
- The volume does nothing until Post Processing is on at the camera and HDR is on in `Web_RPAsset`. Check both first.
- The visible beam is a cone mesh, additive, without depth writing. Fade it at the lower end and where the camera is inside it.
- Window light on the ground is a soft sprite. At most two real point lights, near the hero, without shadows.
- Pixel filter test: copy `Web_RPAsset` to `WebPixel_RPAsset`, set Render Scale to 0.4, Upscaling Filter to Nearest-Neighbor and MSAA off. Capture the same frame with both assets.
- Unity’s issue tracker says that in Unity 6.4 to 6.6 the Nearest-Neighbor filter can be ignored, and the picture is then blurry instead of pixelated. If your capture is blurry, do it by hand: the camera draws into a small RenderTexture with Filter Mode Point, and a full-screen picture shows that texture.
- The menus must stay sharp, so draw them after the upscaling: check that. If the hero is smaller than 24 pixels at 1280 x 720, raise the scale. Do not keep both versions in the build.

**Done when**

- [ ] The corner looks like the key image. Every line of look-check is 3 or more.
- [ ] You chose: pixel filter or not.

**If it does not work**

- Everything is dark mud: more light from everywhere, not a stronger moon.
- It glows like a disco: only windows, prizes and the lamp may be brighter than 1.1.
- The picture is flat: more fog between near and far, darker shapes in front.

## Step 11. Animation

We move simple shapes with code. No skeleton, no fingers, no walking giant.

Poses of the stand-in hero: `art/references/guide-poses.jpg`.

| Hero | What it does | Numbers |
|---|---|---|
| Idle | Breathes. Loose parts, like the ears here, follow a little later | 2% taller and smaller, once in 2 s. Loose parts 0.08 s late |
| Run | Small hops, leans forward and into turns | 0.06 m high, 3 hops per second, 9° forward, 5° in turns |
| Jump | Presses down, then stretches | 0.05 s at 90%, then 115% on the way up |
| Glide | Wings open, the body tilts | Open in 0.15 s, up to 15° in turns, a small flutter |
| Dash | Stretches along the way | 130% for 0.2 s, camera 6° wider |
| Land | Squash, then a little too tall, then normal | 75% for 0.1 s, back in 0.15 s |
| Hide | Ducks when the light is near. Loose parts lie flat | 80% |
| Seen | Shakes | 3°, very fast |
| Prize | Spins once, the new part pops out | 0.5 s, the part grows to 110% and settles |

| World | What it does | Numbers |
|---|---|---|
| Giant | Breathes. The head turns, and the light follows it | 1% once in 6 s. The head starts 0.1 s earlier and goes 2° too far |
| Lamp | The opening gets smaller when it sees you | To 80% in 0.2 s |
| House goes dark | The window flickers three times and dies, then a puff of smoke | 0.4 s |
| Lit houses | Smoke from the chimney, windows move a little | 5% brightness, each house with its own start |
| Trees and grass | Sway. Grass bends when the hero passes | 3 cm at the top |
| Prizes | Float and turn | 0.1 m, 40° per second |

- **Nothing starts or stops at full speed.** Every movement gets a soft start and a soft end.
- **Three beats:** get ready, do it, settle.
- **If your hero is a person with arms and legs,** you need a skeleton: Tripo can add one, and Mixamo has the movements. It costs much more time and is the weakest side of AI models. My advice is no.

Paste into Claude Code:

```text
Do step 11 from docs/steps/4-beauty-corner.md. All movement by code, with every number in one settings asset. Record a clip of each hero movement so I can judge it without playing.
```

**Details for Claude Code**

- Move child objects of the hero, never the object with the CharacterController. No Animator and no tween package: one small `Ease` helper as described in the plugin’s game feel guide.
- Sway of trees and grass is in the vertex part of `Rei/Toon`, with a phase from the world position.
- The giant’s head and the spot light share one target. The head leads by 0.1 s.

**Done when**

- [ ] The hero feels alive when you do not touch anything.
- [ ] With the sound off you can see every action.

## Step 12. Effects

Few, big and short. Every effect tells the player something.

| When | What we see | Numbers |
|---|---|---|
| Landing | A ring of dust in the color of the ground | 6 puffs, 0.3 s |
| Gliding | Two thin lines from the wing tips | 0.4 s long |
| Dash | Five streaks and a stretched hero | 0.2 s |
| In the beam | Dust that floats slowly | 40 specks, always |
| Warm air | Orange sparks that rise | 20 per second |
| Prize | A ring and a burst | 12 pieces, 0.5 s |
| House goes dark | Smoke and eight falling embers | 0.8 s |
| The ending | One light rises from every house you saved | One after the other, 0.25 s apart |

- Only colors from the palette. A white default square is a mistake.
- Every effect is reused, never created new while playing. Otherwise the browser stutters.
- One strong glow per picture. Five glows are soup.

Paste into Claude Code:

```text
Do step 12 from docs/steps/4-beauty-corner.md with Unity’s Particle System, because VFX Graph does not work in our web version. Show me one capture per effect from the real game camera.
```

**Details for Claude Code**

- Particle System with one shared soft sprite and the glow material. Reuse with `Emit()`. Set Surface Type to Transparent, or the sprites are squares.

**Done when**

- [ ] You can turn the sound off and still understand what happened.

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

Test the corner on a normal laptop before you build the other nine tenths.

| Limit | Good | Stop and fix |
|---|---|---|
| Download | Under 30 MB | 60 MB. The jam allows 100 |
| Frames per second on a laptop without a graphics card | 60 | Under 30 |
| Triangles in view | Under 300,000 | 500,000 |
| Materials | 5 | More than 8 |
| Lights with shadows | 1 | 2 |

| Web setting in Unity | Value |
|---|---|
| Compression Format | Brotli. If the page of the jam cannot start the game, turn on Decompression Fallback |
| Managed Stripping Level | High |
| Code Optimization | Disk Size with LTO |
| Enable Exceptions | Explicitly Thrown while we test, None for the last build |
| Data Caching | On |
| Target frame rate and VSync | -1 and 0. The browser sets the speed |
| Render scale in the Web quality level | 1.0, then 0.8 if it is slow |

**You**

- Your PC hides problems. Borrow a normal laptop, or ask someone in the Discord for a screen recording with the frame rate.
- When this corner looks finished, submit an early version. The wishlist count on January 15, 7:59 PM is worth it.

Paste into Claude Code:

```text
Do step 14 from docs/steps/4-beauty-corner.md. Apply the web settings, build, open the build in a browser and give me a table: size, frames per second, triangles, draw calls, and the three biggest files.
```

**Details for Claude Code**

- Follow the Unity plugin’s optimize-web guide and its script. Read the values back from disk after saving.
- `node tools/serve-web-build.mjs` serves `builds/web` on this computer.
- itch.io takes a ZIP with `index.html` at the top level, at most 1,000 files, and Brotli files that end in `.br`.
- Compile shaders and create all effects during the title screen, so the first dash does not stutter.

**Done when**

- [ ] The corner matches the key image and runs smoothly on the laptop. Only then do we build more.
