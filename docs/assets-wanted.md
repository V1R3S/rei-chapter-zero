# What each place needs

For the five places in `docs/map.md`. In the night to 2026-12-24 Claude built every model on this list in Blender, so the game has no grey cubes any more. Khaled can replace any of them later, for example with Tripo (`docs/tripo-list.md`). Since 2026-12-25 23 models in the game are from Tripo: `tripo/README.md` shows which. Since the evening of 2026-12-24 some of them are replaced by models of other makers: see "Models of other makers" below.

**How to replace a model**

1. The new file gets the same name, for example `Mill.fbx`, and goes into `game/Assets/_Rei/Art/Models/`.
2. It has the same size, the same middle point and the same names for parts that move (they are in the last column). The invisible block behind it stays: it hides you and carries you, so what looks like cover is still cover.
3. It needs our night: either colors and materials painted on the corners of the model like ours (`tools/blender/kit.py`), or its own painted picture, which `tools/blender/foreign.py` shrinks and pulls into our colors. The shader lays wetness, moss, lamps and mist over both.
4. Write source, maker, license and date into `docs/asset-log.csv` first. A model of another maker is also credited in `LICENSE-ASSETS.md`, the README, the credits in the game, the website and `submission/credits-to-paste.md`. Then run `tools/world/all.sh` and look at the place.

Our own models are made by scripts in `tools/blender/models/`. Change the script, run `tools/blender/build.py`, and the model is new.

**Tripo later:** 1 means that a better model would be noticed most. 2 is nice to have. Empty means ours is good enough, or the size must be exact.

## The big ones

| Model | From Khaled | Built by | Tripo later | Parts that move or matter |
|---|---|---|---|---|
| Hero, a rabbit of worn ivory cloth with a crimson scarf and a key, 1 m (`Rabbit.fbx`) | The target picture `00-new-rabbit` (private) | `toys.py`, with a real skeleton | 1 | The bones in `docs/tripo-list.md`: ears, scarf, key and tail hang on springs (`ToyRig.cs`) |
| Giant, sits, lamp at 96 m | `concept-giant` | `big.py` | 1 | Giant, Belly (breathes), Head (turns) |
| What follows you, the dark twin of the rabbit, 2.2 m (`Twin.fbx`) | Khaled asked for the twin on 2026-12-24 | `toys.py`, the same skeleton | 1 | The same bones. It stands in one of ten poses |
| Bus, 9 m, outside and inside | `concept-bus` | `big.py` | 1 | Door_glass, Lamp_glass, Window_1_glass to Window_5_glass |
| Stone hand, 25 m | `concept-hand` | `gorge.py` | 1 | None |
| Eight guests in the bus |  | `big.py` | 2 | One figure for each lost house |

## 1. The village

Needs: a warm home that you leave. One long street down to a gate, and a table that nobody sits at.

| Group | Models in `village.py` and `houses.py` | Tripo later |
|---|---|---|
| Houses | Eight houses, each different, and the small empty hut. The glass is a model of its own, because it goes dark | 2 |
| Landmarks | Clock_Tower with a stopped clock, Old_Tree with tree house and swing, Village_Gate | 2 |
| Cover | Stone_Gate, Well, three stalls, Log_Pile, Hay_Wagon, Turned_Wagon, Statue, Cart, Old_Bridge |  |
| Stories | Table_for_Eight, Toy_Rabbit on the stairs, Statue_Head, Tent and Campfire in the forest, Chapel and graves, cable car, Timetable |  |
| Small things | Barrels, crates, pots at the doors, fences, vegetable beds, beehives, washing, water channel, trees |  |

## 2. The high grass

Needs: wide and open, one big mill, and figures that could be something else.

| Group | Models in `meadow.py` | Tripo later |
|---|---|---|
| Landmark | Mill with sails that turn, Mill_Shed, Mill_Inside with wheels | 1 |
| Cover | Islands of grass from Grass_a, Grass_b and Grass_c, Hay_Ball, Broken_Cart, Broken_Wall |  |
| Stories | Six scarecrows, each different, Swing_Tree, Pond with a small jetty, beehives, Broken_Fence and Warning_Board where the ground has slipped | 2 |

## 3. The gorge

Needs: height, wind and narrow ways of broken stone from rock to rock, with something behind you. (Until 2026-12-26 it was long glides. The glide is switched off, not deleted: `Map.GorgeOld` in `tools/world/Gorge.cs`.)

| Group | Models in `gorge.py` | Tripo later |
|---|---|---|
| Rocks to land on | Four rock towers, two needles, the stone hand |  |
| Bridges and walkways | The two halves of the broken bridge (Bridge_Up, Bridge_Down), used again and narrower. The walkways, their broken walls and the posts are plain stone blocks made in Unity (`tools/world/Ledges.cs`): no moss, no fallen stones, no story yet |  |
| Landmarks | Temple with a broken roof, Cave_Mouth like an open mouth | 1 |
| Stories | Camp of somebody who waited, with a stretched bed sheet (Lean_To) that hides you, Stone_Finger, Flour_Sacks, Wind_Flags. The torn Rope_Bridge stands only in the old gorge |  |
| Nature | Bent trees and a waterfall. The rising air that lifts you (made in Unity) belongs to the glide and is switched off with it. The clouds are gone since 2026-12-25 |  |

## 4. The cave

Needs: dark, tight, only mushrooms and crystals give light. The place where something follows you.

| Group | Models in `cave.py` | Tripo later |
|---|---|---|
| Rock | Walls and ceilings are computed in Unity (`tools/world/CaveRock.cs`), so nothing repeats. Stalactites, stalagmites |  |
| To land on | Four broken pillars, the big pillars of the last hall |  |
| Light | Six mushrooms, crystals on the ground and at the pillars (none on bare walls any more), a few dark puddles | 2 |
| Stories | A lost ear and lost buttons, Miner_Lunch, Mine_Cart, Old_Lamp, Helmet_Board with an empty hook |  |

## 5. The road

Needs: the last way, wide and empty. The world of people is over, but the bus still waits.

| Group | Models in `road.py` | Tripo later |
|---|---|---|
| Landmark | Petrol_Station with Petrol_Sign, Loading_Station with a crane | 2 |
| Cover | Three wagons, Car, broken walls, moving boxes |  |
| Stories | Family_Sign with a scratched face, Phone_Box with a hanging receiver (since 2026-12-25 the box is from Tripo, the receiver is ours), one shoe, suitcases, Bus_Stop, Cold_Fire, Chalk_Game. Luggage_Heap_a and _b close the way past the bus |  |
| Road | Slabs, cracks, white lines, lamps (one flickers, Street_Lamp_e has fallen across the road), poles with wires, dead bushes |  |

## Models of other makers

In the game since 2026-12-24, all under CC BY 4.0 and changed by Team Rei. The list with makers, links and files is `LICENSE-ASSETS.md`: the well on the market, the big mushrooms, the crystals and the mine cart of the cave, pines, spruces, oaks and a dead tree, boulders and cliffs, the goods on the counter of the moon stall, barrels, crates, sacks, bottles, a hand cart and a cart wheel, and one far house above the village.

- They replace the look of a thing that already stands there, or stand where nobody can go. No new cover appears.
- Of the downloaded market stall only the goods are used. The counter and the wide cloth roof over it are ours, because the roof is the hiding place.
- The downloaded phone box is not used: it is a modern grey kiosk with a company logo on every side.
- No two mushrooms, crystals, spruces or rocks have the same shape (`Map.Own`).
- **What has no meaning goes** (Khaled, 2026-12-25). Taken away: the feather and the millstone, the bus signs beside the way, lantern posts in the cave (one stays in the mine) and on the road, crystals on walls, loose flower pots, two of three far houses, firs on stone cubes beside the high grass, the flat pale plates on the gorge islands, the third washing line. Do not bring them back.

## Not models

Sky, clouds, rain, light, mist, the rising air (switched off with the glide), water, dust, smoke and the ground are made in Unity. The village walls, cobbles and cliffs are computed by `tools/world/Craft.cs` from the blocks, so they always fit.

## Reference pictures for Tripo

Khaled’s pictures from ChatGPT, private in `art/references/`: `concept-bus.webp`, `concept-giant.webp`, `concept-hand.webp`.

| Picture | Good | Before it goes to Tripo |
|---|---|---|
| Giant | The feet stand far apart, so the bus fits between them. The head sits on a ring, so it can be cut off and turned | Nothing. Use it as it is |
| Stone hand | Flat finger tips and a flat palm to land on. The layers look like the cliffs | Nothing. Use it as it is |
| Bus | Round, old, orange in this picture of the old look (the bus wanted for Midnight Rain is described in `docs/tripo-list.md`), recognizable from far away. The door is on the side that faces the player | One simpler picture: windows as plain orange areas without seats behind them, door closed, no wipers, no mirrors, a thicker roof rack. Tripo cannot build glass with a room behind it and paints it onto the wall. Inside, seats and the open door are made separately |

## Collections

Not needed any more, kept as a reserve. Found by ChatGPT. On 2026-12-23 we read the license on each of these pages. Nothing is downloaded or tested yet.

| Collection | For | License | What to know |
|---|---|---|---|
| [Fallowmere Market](https://elliottfhotmailfr.itch.io/fallowmere-market-kit) | Village: square, stalls | CC0, free | 43 pieces, FBX. **Try this one first** |
| [Deepvein Mine Kit](https://elliottfhotmailfr.itch.io/deepvein-mine-kit) | Cave, rails, mine door, rope bridge | CC0, free | 110 pieces, FBX. Same maker, so the same style |
| [Kettlewyn Medieval Collection](https://elliottfhotmailfr.itch.io/kettlewyn-medieval-collection) | Village, farm, mill | CC0, from 4.99 dollars | 1,575 pieces, FBX. Buy only if the two free kits look good in the game |
| [Quaternius Medieval Village](https://quaternius.com/packs/medievalvillage.html) | Houses | CC0, free | 44 models, FBX |
| [Nature & Countryside](https://kkyqr.itch.io/nature-countryside-low-poly-3d-models) | Grass, trees, reeds, cliffs | CC0, free | 65 models, only GLB |
| [Low Poly City Kit](https://kkyqr.itch.io/low-poly-city-kit) | Road: petrol station, crane, cars, bus stop, telephone box | CC0, free | 207 models, only GLB |
| [3D Scarecrows](https://polyyai.itch.io/3d-scarecrows-pack) | Scarecrows | CC0, free | 25 models, only GLB. The maker asks not to sell the raw files |

- **Say that AI helped.** All of these pages except Quaternius name AI help. Write that into `docs/asset-log.csv`, because the jam and Steam both ask for it.
- **GLB files** cannot be opened by our Unity project. Claude turns them into FBX in Blender, which also fixes size and colors. No new package needed.
- **One style.** Take houses from one maker, not from three.

## Single models

ChatGPT says that these are CC0. **We have not checked them.** Read the license on the page before you download.

| Place | Links |
|---|---|
| Village, houses | [Medieval House](https://poly.pizza/m/054zKsr7q4), [Two-Story House](https://poly.pizza/m/sGgL4Nt7I7), [Blacksmith](https://poly.pizza/m/bV52eTG1Aj), [Tower House](https://poly.pizza/m/xm5cViUjra) for the clock tower |
| Village, gates and walls | [Arch Gate](https://poly.pizza/m/fdpw2itXb8), [Castle Gate](https://poly.pizza/m/tKTchdiQzV), [Stone Wall](https://poly.pizza/m/tdeAOh3LQV), [Stairs](https://poly.pizza/m/yJJ5pH2NWs), [Wooden Door](https://poly.pizza/m/P09FqyST04) |
| Village, small things | [Well](https://poly.pizza/m/QlqncKYxXb), [Stall A](https://poly.pizza/m/4ZAhRv2tLG), [Stall B](https://poly.pizza/m/PUZZ5F91OE), [Furniture](https://quin-gs.itch.io/furniture-lowpoly-cc0), [Table and chairs](https://pretty-planets.itch.io/basic-wooden-table-with-chairs-some-have-pillows), [Plate](https://poly.pizza/m/rTXpwR22g1), [Cart](https://poly.pizza/m/l7bDe7ak6j), [Bench](https://poly.pizza/m/7uSlZo3n9Y), [Barrel](https://poly.pizza/m/MraIiFnpAY), [Potted Plant](https://poly.pizza/m/23Dx9CC95C), [Lantern](https://poly.pizza/m/ilX8qIYEfL) |
| High grass | [Tower Windmill](https://poly.pizza/m/52yaPyaAAG), [Windmill](https://poly.pizza/m/WUbU1Nct2W), [Farm](https://blockimagine.itch.io/cozy-farm-blockimagine), [Beehives](https://jarvissross.itch.io/cozy-apiary-low-poly), [Hay](https://poly.pizza/m/Yu8TOERkpw), [Broken Cart](https://poly.pizza/m/NBDHe8J7f9), [Fence](https://poly.pizza/m/Ks7xd8O5vy), [Bags](https://poly.pizza/m/gzvyAQ797z), [Dock](https://poly.pizza/m/XViKoBh2UN) |
| Gorge | [Low Poly Rocks](https://cosmo-art.itch.io/low-poly-rocks), [Dead Tree](https://poly.pizza/m/Mcd2zYqyww), [Second Tree](https://poly.pizza/m/16MPvqwlmE), [Temple](https://poly.pizza/m/JsZnPztvRl), [Flags](https://poly.pizza/m/ahsyGj1RmE) |
| Cave | [Mushroom A](https://poly.pizza/m/aOW08oSrd4), [Mushroom B](https://poly.pizza/m/ApDabEFWcs), [Crystal A](https://poly.pizza/m/8Tt6H5IwAC), [Crystal B](https://poly.pizza/m/7Do2pm4F8O), [Minecart](https://poly.pizza/m/ypAEwOy2Cn), [Bucket](https://poly.pizza/m/83obI9bNun), [Pickaxe](https://poly.pizza/m/UHZH2OoWCS) |
| Road | [Wagon](https://poly.pizza/m/ggMOV8muH6), [Track](https://poly.pizza/m/huCpr8nhu0), [Curved Track](https://poly.pizza/m/RO40sYGC65), [Street Lamps](https://poly.pizza/m/RO32ltX6zJ), [Tunnels](https://poly.pizza/m/E1Rrk1NKt0) |
| Hero, as a start | [Plush Rabbit](https://poly.pizza/m/mKev485XTR), [Animated Bunny](https://poly.pizza/m/irZjWFARyl) |

**Leave out:** the [rope bridge](https://poly.pizza/m/88e4zjTShuY) is not CC0. It needs the name of its maker (CC BY), and the mine kit has a free one. The link to the Modular Dungeon Kit is dead.

## Ground textures

**Not used.** Since Midnight Rain the 24 materials of the world come from Poly Haven (CC0, `art/textures/sources.csv`). This was the first idea: from ambientCG, as a start. We read the license of the first one: CC0.

[Paving Stones 068](https://ambientcg.com/view?id=PavingStones068) for the village, [Ground 109](https://ambientcg.com/view?id=Ground109) for the high grass, [Rock 023](https://ambientcg.com/view?id=Rock023) for the gorge, [Rock 021](https://ambientcg.com/view?id=Rock021) for the cave, [Asphalt 026A](https://ambientcg.com/view?id=Asphalt026A) for the road.

## Where the Tripo credits go

Since 2026-12-25 the order stands in `docs/tripo-list.md`: easy things first, then the ones with charm, then rabbit, follower, bus and giant. Where the columns "Tripo later" above say something else, that list is right. Not for: barrels, fences, small plants.
