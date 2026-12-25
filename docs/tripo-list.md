# Models for Tripo

What Khaled makes with Tripo 3D, most useful first. **No Tripo model is in the game yet (2026-12-25).** Everything on this list is a stand-in that a Blender script built. The jam wants proof that Tripo was used, so one finished model counts more than ten good plans.

- **Only stage 1 is in the build for the jam.** Numbers 1 to 7 count for it. Numbers 8 to 15 belong to stage 2, a test scene that is in no build: make them for fun or for later.
- **Want an easy one first?** Take number 5, the telephone box. It has no skeleton and nothing on it moves, so it shows whether the whole way works, from the picture to the credits.
- **Before that, one test:** can your Tripo plan export the model? Try it with one small rock (`docs/steps/4-beauty-corner.md`).

## The list

| # | What | Stage | Where it stands | Why Tripo helps | File it replaces | Size | Triangles at most |
|---|---|---|---|---|---|---|---|
| 1 | The rabbit | 1 | In the middle of every picture | You look at its back for the whole game. Real folds, worn linen and a soft shape are what a script does worst | `Rabbit.fbx` | 1.0 m tall with hanging ears, 0.7 m wide | 12 000 |
| 2 | The bus | 1 | The end of the road. You see its windows from the first second, and you jump into it | It is the goal. Dents, flaking paint and tied suitcases make it an old bus and not a box | `Bus.fbx` | 11.7 m long, 3.7 m wide, 4.8 m tall with luggage | 12 000 |
| 3 | The giant | 1 | Above every place except the cave | The biggest shape in the game. Ours is stacked blocks | `Giant.fbx` | 44 m tall sitting | 20 000 |
| 4 | What follows you | 1 | Behind you, as near as 2.6 m to the lens | Khaled says it looks like loose parts. One body of sewn cloth cures that | `Twin.fbx` | 2.1 m tall with ears | 12 000 |
| 5 | The telephone box | 1 | The road, right beside the way, before the petrol station | You run past it very close, and one of the planned voices comes out of it | `Phone_Box.fbx`. The receiver stays ours, it swings | 1.05 m wide, 2.5 m tall | 4 000 |
| 6 | The clock tower with the moon face | 1 | The last square of the village, and the skyline of the first street | The highest thing in the village, and people remember a face | `Clock_Tower.fbx` | 16 m tall, 5 m wide | 9 000 |
| 7 | The scarecrows | 1 | On the second and third step of the high grass, at the height of your eyes | Rough cloth, straw and sewn faces. Two different ones are enough to begin | `Scarecrow_1.fbx` to `Scarecrow_6.fbx` | 1.9 to 2.3 m tall | 2 500 each |
| 8 | The wind-up camel | 2 | Fifteen of them, in four rows, right at the start | You walk right behind them, in their shade. It is the face of stage 2 | `Desert_Camel.fbx`. Key and wheels must stay parts of their own | 2.8 m tall, 4.2 m long | 6 000 |
| 9 | The tin ship | 2 | The goal at the end | Riveted patches and dents, seen from far away and from the hatch | `Desert_Ship.fbx` | 13 m long, 10 m to the top of the mast | 12 000 |
| 10 | The fallen clock tower | 2 | Left of the sundial | The biggest thing in that place, with gears inside | `Desert_Tower_Fallen.fbx` | 20 m long, 6 m thick | 9 000 |
| 11 | The carousel horse | 2 | Right of the way, where the market ends | Carved wood with cracked paint, the saddest thing in the desert | `Desert_Carousel_Horse.fbx` | 3 m long, 3.5 m tall with its pole | 6 000 |
| 12 | The gate of the sundial | 2 | Behind the clock, you run through it | It is seen from far away as the way out | `Desert_Sundial_Gate.fbx`. The door must stay a part of its own | 8 m wide, 7.5 m tall | 9 000 |
| 13 | The spool palm | 2 | Three times beside the way, against the sky | The tower of thread spools tells at once what this world is made of | `Desert_Palm_a.fbx` | 5.7 m tall | 5 000 |
| 14 | The pincushion cactus | 2 | Twice beside the way, at the height of the camera | Stitches and pins need fine detail | `Desert_Cactus_b.fbx` | 1.4 m tall, 2.6 m wide | 4 000 |
| 15 | The fat jar | 2 | Beside the stalls of the market | A simple shape that lives from its surface | `Desert_Jar_b.fbx` | 1.5 m tall, 1.4 m wide | 3 000 |

The numbers of triangles for 5 and for 8 to 15 are proposals by Claude.

## From the picture into the game

1. **ChatGPT paints it.** Paste a prompt from below. Attach `site/assets/devlog/07-after.jpg` for stage 1, so the style fits, or `site/assets/devlog/10-caravan.jpg` for stage 2. For the rabbit, the giant and the twin ask for more views afterwards: "the same object from the left and from the back, same size, same grey background".
2. **Tripo makes the model:** image to 3D, about twice the number of triangles from the list. Take it only if you know what it is when it is just a black shape, and if it has no holes.
3. **Copy the link of the project in Tripo Studio.** The link is the proof for the jam.
4. **Export it as GLB into `art/models/raw/`** and tell Claude: which number, the link, your plan.
5. **Claude does the rest:** size, triangles, our colors, the skeleton for 1 and 4, the separate parts, then the FBX with the name of the stand-in in `game/Assets/_Rei/Art/Models/`. It must have the same size, stand on the ground at its zero point and look the same way. Then `tools/world/all.sh` for stage 1 or `tools/world/run.sh 'Map.Stage2()' 300` for stage 2. A model with its own painted picture gets a material of its own.
6. **Into the credits, only when it is really in the game:**
   - its name into `Texts.TripoModels` in `game/Assets/_Rei/Scripts/UI/Texts.cs`. The line "3D models made with Tripo 3D" then shows by itself, in all three languages
   - a line in `docs/asset-log.csv`: file, Tripo and its version, plan, link, date, where it is used
   - the row "Tripo" in the README, the marked place on the website, `submission/credits-to-paste.md`

The way from a real Tripo file into the game has never been tried. The first one may take longer.

## Prompts, ready to paste

**1. The rabbit**

```text
A small handmade plush rabbit toy of worn ivory linen, long soft ears that hang down to its hips, two black button eyes of different size, a visible hand-sewn seam down the back of the head and the belly, one ear mended with red cross-stitches, a leather patch on the hip, a dark crimson knitted scarf with two loose ends, a small golden key on its back, a small tail of the same cloth, stubby arms and legs, standing in a T-pose with ears hanging, stylized, soft worn cloth, no fur, game asset. One single object, the whole object in the picture, seen straight from the front, plain light grey background, soft even light, no shadow on the ground, no text.
```

**2. The bus**

```text
An old round 1940s country coach, cream above and dark red below with brass trim lines, a long nose with round fenders, five side windows, a folding door at the front right, a roof rack with worn leather suitcases tied down by rope, one headlamp patched, dents and flaking paint, stylized handmade toy, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**3. The giant**

```text
A colossal sitting giant made of stacked wet dark slate boulders held together by huge brass staples and iron bands, moss in the joints, hunched shoulders, heavy hands with three thick fingers resting on its knees, a round head with a single round lantern eye with brass lids, small pine trees growing on its shoulders, stylized, handmade toy world, game asset. One single object, the whole object in the picture, seen straight from the front, plain light grey background, soft even light, no shadow on the ground, no text.
```

**4. What follows you**

```text
The dark twin of a plush rabbit toy, twice as tall and too thin, made of black-teal cloth sewn together wrong, one ear much longer than the other and torn, one big white button eye and one small one hanging on a thread, a crooked row of pale stitches down the chest, long arms that reach its knees, no scarf, standing in a T-pose, creepy but still a toy, stylized, game asset. One single object, the whole object in the picture, seen straight from the front, plain light grey background, soft even light, no shadow on the ground, no text.
```

**5. The telephone box**

```text
An old red telephone box from a toy world, narrow and a little crooked, dark red paint flaking off over rust, a heavy grey stone foot, open at the front, its window panes gone and closed from outside with odd boards and old yellowed papers, a small worn coin telephone inside with an empty hook and no receiver, a dented round roof, stylized handmade toy world, wet and worn, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**6. The clock tower with the moon face**

```text
A crooked village clock tower of plaster and dark timber, a slate roof that leans, a big round clock face painted like a sleepy moon with one hand missing, brass staples across a crack, a small lantern over the door, wet and worn, stylized handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**7. A scarecrow** (change the coat, the hat and the face for each one)

```text
A scarecrow on a wooden stake, a sack head with stitched eyes, an old coat and a hat, straw at the cuffs, arms spread on a cross bar, a little creepy, stylized handmade toy world, wet and worn, game asset. One single object, the whole object in the picture, seen straight from the front, plain light grey background, soft even light, no shadow on the ground, no text.
```

**8. The wind-up camel**

```text
A vintage wind-up tin toy camel on four small tin wheels, faded turquoise paint flaking off over rust, a sleepy eyelid over a black button eye, a big brass wind-up key in its back, a long patched saddle cloth of indigo and straw-colored fabric with tassels that hangs down almost to the wheels, a small brass bell on a plum collar, visible seams of the pressed tin, slightly crooked, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**9. The tin ship**

```text
A stranded toy ship of old tin plates, faded turquoise above and rust below, riveted patches in different colors, a small crooked cabin with two round windows and a bent chimney, one mast with a torn sail sewn from many cloths, an open round-cornered hatch in its side with a brass frame, a big brass keyhole plate beside it, dents and scratches, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**10. The fallen clock tower**

```text
A sandstone clock tower that has fallen over and lies on its side, a pointed roof of dented turquoise tin, a big round hole where the clock face was with brass and iron gears inside, a wide crack held together by huge brass staples, wooden bands around it, one hanging shutter, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**11. The carousel horse**

```text
A broken wooden carousel horse that rears up, greyish faded paint with cracks, a carved plum-colored mane, an indigo saddle cloth and a worn leather saddle, a twisted brass pole through its back, one hoof chipped, a sewn patch on its side, melancholic, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**12. The gate of the sundial**

```text
A heavy gate of two leaning sandstone towers, on top half a sundial made of seven stone and turquoise tin rays with a brass pointer, one ray broken, a door of turquoise boards with a brass sun, two long cloth banners in plum and indigo, brass staples over a crack, handmade toy world, game asset. One single object, the whole object in the picture, seen straight from the front, plain light grey background, soft even light, no shadow on the ground, no text.
```

**13. The spool palm**

```text
A toy palm tree, its trunk is a crooked tower of old wooden thread spools, some still with plum and indigo yarn on them, stiff leaves of dark green-blue cloth with a stick sewn into each one, balls of yarn instead of coconuts, a bandage around the trunk, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**14. The pincushion cactus**

```text
A round cactus that is a stuffed pincushion of dark green-blue cloth with deep ribs and visible stitches, many sewing pins with colored round heads stuck into it, a big plum-colored button with four holes as its flower, one orange patch, a small second one beside it, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

**15. The fat jar**

```text
A big round clay jar, a plum-colored cloth tied over its mouth with rope, a painted turquoise stripe around the belly, one crack held by small brass staples, a sewn cloth patch glued onto the clay, dusty and sun-bleached, handmade toy world, game asset. One single object, the whole object in the picture, three-quarter view from the front and a little from above, plain light grey background, soft even light, no shadow on the ground, no text.
```

## Later, if there is time

| What | File | Size | Triangles at most | Prompt |
|---|---|---|---|---|
| The windmill | `Mill.fbx` and `Mill_Sails.fbx` (the sails turn: they must be their own model around their axle) | 23 m tall with its hat, sails 18.6 m across | 12 000 and 3 000 | An old stone windmill that leans, eight-sided upper part of dark boards, a hat of red shingles, a half-broken wooden gallery, four sails of sewn sailcloth with patches in dark red and teal, stylized handmade toy world, wet and worn, game asset |
| The village houses | `House_1.fbx` to `House_8.fbx`. Each has a second file `House_N_glass.fbx` with only its window panes: the game switches them off when the house goes dark | 5 to 6 m to the eaves, each different | 6 000 each | A small crooked village house, plaster or brick walls with dark timber frames, a roof of slates or red tiles with a few missing, one chimney, shutters that hang, a lantern beside the door, repairs with odd planks and brass staples, warm light behind one window, stylized handmade toy world, wet and worn, game asset (ask for eight, and change wall, roof and shape in every prompt) |

## Bone names for the rabbit and its twin

`Root, Hips, Chest, Head, Tail, Key, Scarf_1, Scarf_2, Scarf_3, Ear_L_1, Ear_L_2, Ear_L_3, Ear_R_1, Ear_R_2, Ear_R_3, Arm_L, Hand_L, Arm_R, Hand_R, Leg_L, Foot_L, Leg_R, Foot_R`

The twin has no key and no scarf, but it still needs these bones (they may move nothing). The game turns the bones by name (`ToyRig.cs`), so a Tripo model must be rigged again in Blender with this skeleton. `tools/blender/models/toys.py` shows where each bone sits.

## Parts the game moves on the giant

`Head`, `Lid_Up`, `Lid_Down`, `Arm_1`, `Arm_2`, `Finger_11` to `Finger_13`, `Finger_21` to `Finger_23`. Each must be its own part with its turning point at its joint (`tools/blender/models/big.py`).
