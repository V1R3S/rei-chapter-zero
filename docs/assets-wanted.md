# Models we need

For the five places in `docs/map.md`. Khaled decided on 2026-12-23: as rich as possible, with no limit on the number of models. Khaled finds or makes models, and Claude builds the simple ones in Blender. The game uses cubes until gate 2 is passed, so nothing goes into `game/` before that.

**Who:** **K** is Khaled, with Tripo or a found model. **B** is Claude in Blender. **U** is made in Unity, no model needed. Everything can change hands.

**How to choose or make one**

- The model must fit its box. The box is the cube in the game: it hides you, it carries you, and it stays. The model only covers it.
- Big shapes, no thin sticks. You must recognize it when it is small and dark.
- No light and shadow painted into the texture. Every model gets our colors, so its shape matters more than its color.
- Write link, maker, license and date into `docs/asset-log.csv` before the file goes into the project.
- Many copies cost little, many different big textures cost a lot. So we get rich with many shapes, one shared palette and one ground texture for each place. The download must stay under 60 MB.

## The big ones

The jam wants to see Tripo, so these are its best use.

| Model | Who | Size | Notes |
|---|---|---|---|
| Hero | K | 1 m | Proposal: the white cloth rabbit from the two pictures. Head, body and each ear as separate parts, because the ears become the wings. Try two or three characters, one of them less cute |
| Giant | K | About 45 m, lamp at 36 m | Sits. The head is a separate part, because only the head turns. Its feet need detail: you stand between them |
| What follows you | K | 2.2 m | Khaled’s decision, see `docs/pitch.md`. It needs no animation, because it never moves while you see it |
| Bus | K | 9 x 3 x 3 m | Old and round. Seen from outside and inside. Open door on the side that faces the player, a row of windows, a window at the back, eight seats |
| Stone hand | K | About 25 m | Two fingers and a palm to stand on, rises out of the mist |
| Mill | K | 14 m, sails 12 m across | The sails are a separate part, because they turn and throw shadows |
| Clock tower | K | 13 m | Its clock has stopped |

## 1. The village

| Model | Who | Notes |
|---|---|---|
| House, 3 kinds | K | 5 to 6 m high. Windows as a separate color, because they go dark. You run over the roofs |
| Small empty hut | K | 2.4 x 2.2 m |
| Start gate and village gate | B | The second one has a passage of 10 m and a door that closes |
| Garden wall, straight and corner | B | 5 x 0.8 x 2.4 m, hides you |
| Well with a roof | K | Hides you |
| Market stall, 2 kinds of cloth roof | B | Hides you |
| Stairs, stone bridge with a missing middle | B | The gap is 2.8 m |
| Pine, 3 sizes | K | 10 to 16 m high, bare trunk below, so you can hide behind it. Copied about 80 times, so it must be simple |
| Big old tree with a round bench, tree house and swing | K | 14 m. The middle of the market |
| Fallen tree, tree stump, pile of logs, bush | B | Forest. You run over the fallen tree |
| Wooden water channel on stilts | B | Straight pieces of 6 and 11 m. You run on it |
| Market hall: a roof on posts | B | 7 x 5.6 x 4.3 m, the table for eight stands under it |
| Hay wagon, wagon on its side | K | 3 x 1.7 x 2.3 m, hides you |
| Gravestones, 4 kinds, and a chapel without a roof | K | Small graveyard |
| Old cable car: station with a wheel, crooked cabin | K | Only to look at |
| Statue without a head | K | 3 m, hides you |
| Rocks, 5 kinds, and cliff pieces | K | From 2 m to 40 m. All mountains can be made from them |
| Washing line with cloth, shutters, chimney | B | Cloth moves a little in Unity |
| Table with eight plates, chairs, a toy on the stairs | B | Tells the story |
| Barrel, box, hand cart, bench, flower pots, lantern | K | One pack of small village things |

## 2. The high grass

| Model | Who | Notes |
|---|---|---|
| Grass, 3 kinds of clump | B | 1.2 m high, moves in the wind. Copied a few thousand times, so it must be very simple |
| Terrace wall, straight, corner, broken, with stairs | B | 2 m high |
| Scarecrow, 3 kinds | K | From far away it must look like the thing that follows you |
| Single tree with a swing | K | The swing moves |
| Hay ball, fence, gate, beehive, old cart | K |  |
| Pond with reeds and a small jetty | B + U | Water in Unity |
| Inside of the mill: wheels, millstone, sacks, stairs | B | The wheels turn |
| Golden feather | K | The only prize in the game |

## 3. The gorge

| Model | Who | Notes |
|---|---|---|
| Rock tower, 3 kinds | B | 6 m wide at the top, clear layers |
| Cliff wall, 3 pieces | B | For both sides of the gorge |
| Bent tree, 2 kinds | K |  |
| Torn rope bridge | B |  |
| Flags on poles | B | Move in the wind |
| Small temple with a broken roof | K | On the third tower |
| Mouth of the cave with stone teeth | K | Must look like an open mouth |
| Clouds, mist, warm air, waterfall | U | Effects |

## 4. The cave

| Model | Who | Notes |
|---|---|---|
| Cave wall, floor, ceiling, corner, 8 pieces that fit together | B |  |
| Mushroom, 4 kinds, from 0.3 to 3 m | K | They glow and are the only light |
| Drops of stone from ceiling and floor, 4 kinds | B |  |
| Broken pillar, 3 heights | B | You land on them |
| Crystals, 3 kinds | B | Pale violet, glow a little |
| Mine support of wood, old lamp, pick, bucket, small cart | K | One pack |
| Mine door with two sides | B | Orange light shines below it |

## 5. The road

| Model | Who | Notes |
|---|---|---|
| Wagon, 3 kinds | B | 3 x 2 x 2.2 m, hides you. You run over the roofs |
| Rails, straight, curve, end | B |  |
| Loading station with a crane | K |  |
| Petrol station with a roof on pillars, 2 pumps | K |  |
| Car without wheels | K | Hides you |
| Broken wall, 2 kinds | B | Hides you |
| Bent street lamp, pole with wires | B | One lamp flickers |
| Telephone box | K | The receiver swings |
| Big faded sign with the happy family | B | Its picture is a job for ChatGPT |
| Bus stop with bench, sign and roof | B |  |
| Road pieces with cracks and grass | B |  |
| Tunnel between the giant’s feet | B | For the drive out |

## In every place

| Model | Who | Notes |
|---|---|---|
| Rock, 5 kinds. Fir tree, 3 kinds. Bush, 2 kinds | K | One pack for the whole game |
| Small sign with a bus, lit in orange | B | Shows the way in every place |
| Five ground textures that repeat, 1024 pixels | K | Round stones, dark soil with short grass, layers of rock, wet dark stone, cracked road |

## Reference pictures for Tripo

Khaled’s pictures from ChatGPT, private in `art/references/`: `concept-bus.webp`, `concept-giant.webp`, `concept-hand.webp`.

| Picture | Good | Before it goes to Tripo |
|---|---|---|
| Giant | The feet stand far apart, so the bus fits between them. The head sits on a ring, so it can be cut off and turned | Nothing. Use it as it is |
| Stone hand | Flat finger tips and a flat palm to land on. The layers look like the cliffs | Nothing. Use it as it is |
| Bus | Round, old, orange, recognizable from far away. The door is on the side that faces the player | One simpler picture: windows as plain orange areas without seats behind them, door closed, no wipers, no mirrors, a thicker roof rack. Tripo cannot build glass with a room behind it and paints it onto the wall. Inside, seats and the open door are made separately |

## Collections

Found by ChatGPT. On 2026-12-23 we read the license on each of these pages. Nothing is downloaded or tested yet.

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

From ambientCG, as a start. We read the license of the first one: CC0. They look realistic, so they need less detail and our colors before they fit.

[Paving Stones 068](https://ambientcg.com/view?id=PavingStones068) for the village, [Ground 109](https://ambientcg.com/view?id=Ground109) for the high grass, [Rock 023](https://ambientcg.com/view?id=Rock023) for the gorge, [Rock 021](https://ambientcg.com/view?id=Rock021) for the cave, [Asphalt 026A](https://ambientcg.com/view?id=Asphalt026A) for the road.

## Where the Tripo credits go

1. **First:** rabbit, giant, what follows you, bus, stone hand
2. **Then:** mill, clock tower, mouth of the cave, one special village house
3. **Not for:** barrels, fences, plants, ordinary houses. Those come from the collections
