# Models for Tripo

The things on this list are stand-ins built by a Blender script. None of them is a Tripo model, and no Tripo model is in the game yet (2026-12-24): only Khaled can make them. Some smaller things are models of other makers since that day (`LICENSE-ASSETS.md`): they are not on this list. This list says what Khaled should make with Tripo, in this order, and how a new model takes the place of its stand-in.

**How to swap a model:** export it as FBX with the same name into `game/Assets/_Rei/Art/Models/`, at the same size, standing on the ground at its zero point, looking the same way. For the rabbit and its twin the bones must have the same names (see below). Then run `tools/world/all.sh`. A model with its own texture needs its own material: say so, and Claude adds it.

| # | What | File it replaces | Size | Triangles at most | Prompt |
|---|---|---|---|---|---|
| 1 | The rabbit | `Rabbit.fbx` | 1.0 m tall with hanging ears, 0.7 m wide | 12 000 | A small handmade plush rabbit toy of worn ivory linen, long soft ears that hang down to its hips, two black button eyes of different size, a visible hand-sewn seam down the back of the head and the belly, one patch on the left ear, a dark crimson knitted scarf with two loose ends, a small brass key on a red ribbon around its neck, round tail, stubby arms and legs, standing in a T-pose with ears hanging, stylized, soft worn cloth, no fur, game asset |
| 2 | The giant | `Giant.fbx` | 44 m tall sitting, the lamp is its one eye | 20 000 | A colossal sitting giant made of stacked wet dark slate boulders held together by huge brass staples and iron bands, moss in the joints, hunched shoulders, heavy hands with three thick fingers resting on its knees, a round head with a single round lantern eye with brass lids, small pine trees growing on its shoulders, stylized, handmade toy world, game asset |
| 3 | The bus | `Bus.fbx` | 11.7 m long, 3.7 m wide, 4.8 m tall with luggage | 12 000 | An old round 1940s country coach, cream above and dark red below with brass trim lines, a long nose with round fenders, five side windows, a folding door at the front right, a roof rack with worn leather suitcases tied down by rope, one headlamp patched, dents and flaking paint, stylized handmade toy, game asset |
| 4 | What follows you | `Twin.fbx` | 2.1 m tall with ears | 12 000 | The dark twin of a plush rabbit toy, twice as tall and too thin, made of black-teal cloth sewn together wrong, one ear much longer than the other and torn, one big white button eye and one small one hanging on a thread, a crooked row of pale stitches down the chest, long arms that reach its knees, no scarf, standing in a T-pose, creepy but still a toy, stylized, game asset |
| 5 | The clock tower with the moon face | `Clock_Tower.fbx` | 16 m tall, 5 m wide | 9 000 | A crooked village clock tower of plaster and dark timber, a slate roof that leans, a big round clock face painted like a sleepy moon with one hand missing, brass staples across a crack, a small lantern over the door, wet and worn, stylized handmade toy world, game asset |
| 6 | The windmill | `Mill.fbx` and `Mill_Sails.fbx` (the sails turn: they must be their own model around their axle) | 23 m tall with its hat, sails 18.6 m across | 12 000 and 3 000 | An old stone windmill that leans, eight-sided upper part of dark boards, a hat of red shingles, a half-broken wooden gallery, four sails of sewn sailcloth with patches in dark red and teal, stylized handmade toy world, wet and worn, game asset |
| 7 | The village houses | `House_1.fbx` to `House_8.fbx`. Each has a second file `House_N_glass.fbx` with only its window panes: the game switches them off when the house goes dark | 5 to 6 m to the eaves, each different | 6 000 each | A small crooked village house, plaster or brick walls with dark timber frames, a roof of slates or red tiles with a few missing, one chimney, shutters that hang, a lantern beside the door, repairs with odd planks and brass staples, warm light behind one window, stylized handmade toy world, wet and worn, game asset (ask for eight, and change wall, roof and shape in every prompt) |
| 8 | The scarecrows | `Scarecrow_1.fbx` to `Scarecrow_6.fbx` | 1.9 to 2.3 m tall | 2 500 each | A scarecrow on a wooden stake, a sack head with stitched eyes, an old coat and a hat, straw at the cuffs, arms spread on a cross bar, a little creepy, stylized handmade toy world, wet and worn, game asset |

## Bone names for the rabbit and its twin

`Root, Hips, Chest, Head, Tail, Key, Scarf_1, Scarf_2, Scarf_3, Ear_L_1, Ear_L_2, Ear_L_3, Ear_R_1, Ear_R_2, Ear_R_3, Arm_L, Hand_L, Arm_R, Hand_R, Leg_L, Foot_L, Leg_R, Foot_R`

The twin has no key and no scarf, but it still needs these bones (they may move nothing). The game turns the bones by name (`ToyRig.cs`), so a Tripo model must be rigged again in Blender with this skeleton. `tools/blender/models/toys.py` shows where each bone sits.

## Parts the game moves on the giant

`Head`, `Lid_Up`, `Lid_Down`, `Arm_1`, `Arm_2`, `Finger_11` to `Finger_13`, `Finger_21` to `Finger_23`. Each must be its own part with its turning point at its joint (`tools/blender/models/big.py`).
