# Declaration: Don't Look Away, by Team Rei

What was made before the event, what every AI tool did, and what comes from other makers. This is the text for the jam form of the Tripothon and for the page on itch.io. Which part goes where: [Where this text goes](#where-this-text-goes).

**As of 25 December 2026.** Whoever adds a Tripo model or a voice changes this page on the same day. Before submission, every open place in the table of the Tripo models is filled, or its line is taken out.

## Short version, to paste

```text
MADE BEFORE THE EVENT
Nothing. Don't Look Away is a new game, made for this jam. The timeline of the event says that game creation begins on December 1, 2026. Our first commit is from December 22, 2026. The whole history is public: https://github.com/V1R3S/rei-chapter-zero

AI TOOLS
We used AI, and we say for what.
- Claude (Claude Code, models Claude Opus 5.6 and Claude Fable 5.2): the code, the shaders, the scripts that build our own 3D models in Blender and make the Tripo models small enough for the game, the music and the cutting of the sounds, the texts, the documents and the website.
- ChatGPT (image generation): the logo, the team banner, the sheet the menus are cut from, the paper of the website, concept pictures, four painted pictures for the itch.io page (cover, banner, "your old friend", the bus), and the pictures that Tripo turns into models (one so far).
- Tripo 3D (Tripo Studio, image to 3D, HD Model, AI model H3.5): one model is in the game (December 25, 2026), the telephone box on the road. It was made from a ChatGPT picture. Then Claude made a small copy of it with a script in Blender. 30 more are on our list, and we stop when the pictures stop getting better. Pictures, numbers and the link to the model: https://github.com/V1R3S/rei-chapter-zero/blob/main/tripo/README.md
No sound was made by an AI sound generator.

KHALED (TEAM REI)
The idea, the story, the look and every final decision. He plays the game, judges it and says what has to change. He chose the sound recordings, and he made the ChatGPT pictures.

FROM OTHER MAKERS
Models of 8 makers on Sketchfab (CC BY 4.0, changed by us), 23 texture sets from Poly Haven (CC0), 56 recordings from freesound.org (CC0), fonts under the SIL Open Font License. Every name and link: https://github.com/V1R3S/rei-chapter-zero/blob/main/LICENSE-ASSETS.md
```

## 1. Made before the event

**Nothing.** This is a new game. It is not built on an older project, and no code, model, picture or sound of ours was carried over from one.

- **The event:** the timeline on the [official page](https://studio.tripo3d.ai/event/gamejam-2027) says for December 1, 2026: "Global registration opens and game creation begins" (read on 25 December 2026). Handing in is possible from January 1 to 31, 2027. That is a later step, not the start.
- **Our work:** the first commit is `a1ca19d` from **22 December 2026**. The first grey cube ran in a browser on the same day.
- **The proof:** the [history of the repository](https://github.com/V1R3S/rei-chapter-zero/commits/main) and the [devlog](../docs/devlog/README.md), entries 00 to 10.

Ready-made tools and files of other makers existed before, of course: Unity, Blender, fonts, and the models, textures and sounds in part 2. They are not ours, and all of them are named.

## 2. Who and what made it

### Khaled

- The idea, the story, the look, and the last word on everything. When Claude proposes something, Khaled accepts, changes or drops it ([every decision](../docs/decisions.md)).
- He plays the game and judges it. After his first recorded run he ordered 35 changes, and his word counts more than any critic.
- He chose the sound recordings.
- He made the pictures with ChatGPT.
- **Still to come:** he will record the voices. None is in the game yet.
- He makes the models with Tripo 3D (part 3). The first one is in the game.

### Claude

Used through Claude Code, with the models **Claude Opus 5.6** and **Claude Fable 5.2**. Every commit names the model that worked on it in its `Co-Authored-By` line. No other AI tool stands in these lines.

- **Code:** the game code in Unity, the shaders, the tests and the tools in `tools/`.
- **Our own 3D models:** Claude wrote the scripts that build them in Blender (`tools/blender/`) and the ones that put the world together in Unity (`tools/world/`). Tripo models replace some of them, one by one (part 3).
- **Changes to the models and textures of other makers:** size, fewer triangles, smaller pictures, our colors.
- **Changes to the Tripo models:** the same, with one script (`tools/blender/tripo.py`), which keeps the color and the dents that Tripo made.
- **Sound:** scripts cut, slow down, filter and mix the recordings. Claude wrote the music. It is played with single notes of recorded real instruments. The rain is computed from noise.
- **Pictures:** Claude traced the logo as a drawing, cut the menu pieces out of Khaled's sheet, drew the night scene of the website, and arranged the pictures for the itch.io page.
- **Texts:** the words in the game in English, Arabic and Simplified Chinese (no native reader has checked the Arabic and the Chinese yet), the documents, the devlog and the website.
- **Proposals and checks:** rules, numbers and answers to open questions of the story, for Khaled to accept or change. Scripts by Claude also play the game to find faults, and Claude reviews its pictures.

### ChatGPT

Used for pictures only, with ChatGPT Plus. This is the complete list from [our asset log](../docs/asset-log.csv):

| What | Where you see it | File |
|---|---|---|
| The logo (four pictures by Khaled) | Title and pause of the game, website, itch.io page | `art/ui/logo.webp`, traced as `site/assets/logo.svg` |
| A sheet with a stitched panel, a ticket, lanterns and a seam | Menus, hints and lanterns in the game. The pieces were cut out and recolored | `art/ui/menu-kit.webp` |
| Four painted pictures: cover, banner, your old friend, the bus | itch.io page. The banner and your old friend are also in the README | `art/itch/` |
| The team banner | End of the README | `.github/assets/banner.png` |
| Seal and brush line | Website | `art/ui/ink-sprites.png` |
| Paper | Website | `art/textures/washi-paper.png` |
| Two older pictures | Nowhere any more | `art/concept/moonlit-lake-circle.png`, `art/ui/fold-here.png` |
| Concept pictures of the hero, the giant, the bus and the hand | Nowhere. Our models follow them | Private, not in the repository |
| One picture for each Tripo model. Today there is one: the telephone box | On the road in the game, as the 3D model that Tripo Studio made from it | `tripo/Phone_Box/1-picture.png` |

A painted picture is never shown as a picture of the running game.

### Other makers

- **3D models, CC BY 4.0, changed by us:** Stylized Well by misiek13 (Michał Solarek), Stylized Mushroom (2) by a_wilczek (Agata Wilczek), Stylized Minecart by Skylar Muffin, Stylized Crystals by Citron Legacy, Handpainted Tree Pack by rudolfs, Stylized Rocks and Cliffs Pack - Game Ready by 3dmarkus.art, Medieval Market Asset Pack by vmatthew, Stylized Medieval House | FREE by Sem.
- **Textures:** 23 sets from Poly Haven, CC0 (`art/textures/sources.csv`).
- **Sounds:** 56 recordings from freesound.org, CC0 (`audio/licenses.csv`).
- **Letters:** Baloo Bhaijaan 2 and ZCOOL KuaiLe in the game, Newsreader and Hanken Grotesk on the website. All under the SIL Open Font License.
- **Programs:** Unity 6 with its own packages, and Blender.

All links are in [LICENSE-ASSETS.md](../LICENSE-ASSETS.md), and the credits with links, ready to paste, in [credits-to-paste.md](credits-to-paste.md).

## 3. Tripo 3D

**Today, 25 December 2026: one Tripo model is in the game, the telephone box on the road.** Its pictures, its numbers and its link stand on one page: **[What we made with Tripo 3D](../tripo/README.md)**. In all the other lines of the list below, a stand-in that a script built in Blender still stands there. In three of them it is a model of another maker.

**What we use:** Tripo Studio, image to 3D. The telephone box was made with "HD Model", the AI model "H3.5" and the trial of "8K Texture". We do not use the Tripo API, and we take no models from the public gallery.

**The way of each model:**

1. ChatGPT paints a picture of the single object.
2. Khaled turns it into a model in Tripo Studio and keeps the link of the project and a screenshot as proof.
3. Claude makes a small model from it with a script, and bakes its painted colors and its bumps onto it. It gets the right size and, where it moves, its skeleton. Then it takes the place of the stand-in.

**The list** has 31 numbers. 23 are for stage 1, **the game we hand in**, and 8 for stage 2, "Borrowed Shade", a test scene that is in no build. We make them in waves, the easy ones first. After each wave we look at the game, and we stop when the pictures stop getting better. So not every line will be made.

The proof for each finished model lies in one folder, `tripo/<name>/`: the picture, a screenshot of Tripo Studio and a picture from the game.

<!-- TODO-FILL (Tripo): the last two columns. Picture: `tripo/<name>/3-in-game.jpg`, a capture of the finished model in the game. Link: its project in Tripo Studio. Before submission take out every line that was not made. -->

| # | Model | What it replaces | Picture | Tripo Studio link |
|---|---|---|---|---|
| | **Stage 1, the jam build. Wave A: easy** | | | |
| 5 | The telephone box | **In the game.** It replaced the box beside the road, `Phone_Box.fbx`. Only the receiver is still ours. 4,994,002 faces became 3,999 triangles | [In the game](../tripo/Phone_Box/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5) |
| 16 | The lantern post | One of the three kinds of lanterns beside the way, `Lantern_Post_a.fbx` | not made yet | not made yet |
| 6 | The clock tower with the moon face | The tower on the last square of the village, `Clock_Tower.fbx` | not made yet | not made yet |
| 7 | The scarecrows | The figures in the high grass, `Scarecrow_1.fbx` to `Scarecrow_6.fbx`, two of them first | not made yet | not made yet |
| 17 | A market stall: the moon stall | The stall beside the way on the market, `Stall_d.fbx`. The goods on it stay: they are by vmatthew | not made yet | not made yet |
| 19 | The stone hand | The hand in the gorge on which you land, `Stone_Hand.fbx`. The arm below it stays ours | not made yet | not made yet |
| 25 | The petrol pump | One of the two pumps on the road, `Petrol_Pump_a.fbx` | not made yet | not made yet |
| 22 | The lost toy rabbit | The toy on the stairs of the village, `Toy_Rabbit.fbx` | not made yet | not made yet |
| | **Stage 1, the jam build. Wave B: the charm** | | | |
| 29 | The grandmother sheep, the owl and the mole | Three of the eight guests in the bus, `Guest_8.fbx`, `Guest_3.fbx` and `Guest_1.fbx`. Their lanterns stay ours | not made yet | not made yet |
| 23 | The tree with the swing | The tree in the high grass, `Swing_Tree.fbx`. The swing stays ours | not made yet | not made yet |
| 20 | The small temple | The ruin in the gorge, `Temple.fbx`. The bell stays ours | not made yet | not made yet |
| 21 | The statue that waves goodbye | The statue before the clock tower and its head, `Statue.fbx` and `Statue_Head.fbx` | not made yet | not made yet |
| 18 | The well | The well of the market, `Foreign_Well.fbx`: the model of misiek13 | not made yet | not made yet |
| 24 | The hay wagon | The wagon on the market, `Hay_Wagon.fbx` | not made yet | not made yet |
| 26 | The old car | The car on the road, `Car.fbx` | not made yet | not made yet |
| 27 | The mine cart with crystals | The cart in the cave, `Foreign_Minecart.fbx`: the model of Skylar Muffin | not made yet | not made yet |
| 28 | The umbrella mushroom | The big mushrooms of the cave, `Foreign_Mushroom.fbx`: the model of a_wilczek | not made yet | not made yet |
| 30 | The ticket booth | The booth at the old cable car, `Ticket_Booth.fbx` | not made yet | not made yet |
| 31 | The heap of luggage | The suitcases left of the bus, `Luggage_Heap_a.fbx` | not made yet | not made yet |
| | **Stage 1, the jam build. Wave C: hard, with bones or moving parts** | | | |
| 1 | The rabbit | The hero you see in every picture, `Rabbit.fbx` | not made yet | not made yet |
| 4 | What follows you | The dark twin of the rabbit, `Twin.fbx` | not made yet | not made yet |
| 2 | The bus | The goal at the end of the road, `Bus.fbx` | not made yet | not made yet |
| 3 | The giant | The seated giant above every place except the cave, `Giant.fbx` | not made yet | not made yet |
| | **Stage 2, a test scene in no build** | | | |
| 8 | The wind-up camel | The camels whose shade you walk in, `Desert_Camel.fbx` | not made yet | not made yet |
| 9 | The tin ship | The goal of the stage, `Desert_Ship.fbx` | not made yet | not made yet |
| 10 | The fallen clock tower | The tower beside the sundial, `Desert_Tower_Fallen.fbx` | not made yet | not made yet |
| 11 | The carousel horse | The broken horse beside the way, `Desert_Carousel_Horse.fbx` | not made yet | not made yet |
| 12 | The gate of the sundial | The gate behind the clock, `Desert_Sundial_Gate.fbx` | not made yet | not made yet |
| 13 | The spool palm | The palms made of thread spools, `Desert_Palm_a.fbx` | not made yet | not made yet |
| 14 | The pincushion cactus | The round cactus with pins, `Desert_Cactus_b.fbx` | not made yet | not made yet |
| 15 | The fat jar | The jar beside the market stalls, `Desert_Jar_b.fbx` | not made yet | not made yet |

Sizes, triangles and the prompts are in [docs/tripo-list.md](../docs/tripo-list.md).

## Where this text goes

From the rules of the jam (the page on [itch.io](https://itch.io/jam/tripo-game-jam-chapter-zero), read on 25 December 2026). The entry is handed in on the [event page of Tripo Studio](https://studio.tripo3d.ai/event/gamejam-2027), and the version there counts. The form opens on 1 January 2027, so nobody knows its exact fields yet.

| Part of this page | Where it goes | What the rules say |
|---|---|---|
| Part 2: AI tools, reused content and other makers | The devlog of the submission | "Disclose reused content and AI tools in your devlog" |
| Part 1: made before the event | The declaration of the starting point | "Declare the starting point and work added during the jam" |
| Part 3: Tripo, with links and screenshots | "Tripo Usage Proof" | "Explain which Studio or API features you used and what you made, with screenshots or other evidence" |
| The short version | Also on the itch.io page | It is an extra page for updates. What counts stands on the event page |
