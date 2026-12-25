# Declaration: Don't Look Away, by Team Rei

What was made before the event, what every AI tool did, and what comes from other makers. This is the text for the jam form of the Tripothon. The page on itch.io has a shorter one: [credits.html](../media/itch/credits.html). Which part goes where: [Where this text goes](#where-this-text-goes).

**As of 25 December 2026.** Whoever adds a Tripo model or a voice changes this page on the same day. Before submission, every open place in the table of the Tripo models is filled.

## Short version, to paste

```text
MADE BEFORE THE EVENT
Nothing. Don't Look Away is a new game, made for this jam. The timeline of the event says that game creation begins on December 1, 2026. Our first commit is from December 22, 2026. The whole history is public: https://github.com/V1R3S/rei-chapter-zero

AI TOOLS
We used AI, and we say for what.
- Claude (Claude Code, models Claude Opus 5.6 and Claude Fable 5.2): the code, the shaders, the scripts that build our own 3D models in Blender and make the Tripo models small enough for the game, the music and the cutting of the sounds, the texts, the documents and the website.
- ChatGPT (image generation): the logo, the team banner, the sheet the menus are cut from, the paper of the website, concept pictures, four painted pictures for the itch.io page (cover, banner, "your old friend", the bus), and the pictures that Tripo turned into models (39 models).
- Tripo 3D (Tripo Studio, image to 3D, HD Model, AI model H3.5): 39 models (December 25, 2026), each made from ChatGPT pictures. 23 are in the game: the telephone box, the clock tower, six scarecrows, the lantern post, the moon stall, the well, the statue and its head, the lost toy rabbit, the tree with the swing, the small temple, the petrol pump, the mine cart, the mushroom, the ticket booth, the hay wagon, the old van and the heap of luggage. 6 are only in the desert scene of our trailer, which is not part of the game: the tin ship, the fat jar, the pincushion cactus, the spool palm, the carousel horse and the fallen clock tower. 10 are made but not in the game yet: the rabbit, what follows you, the giant, the bus, three of its guests (sheep, owl, mole), the stone hand, the wind-up camel and the gate of the sundial. More models are planned. For the 29 that are in use, Claude made small copies with a script in Blender. Pictures, numbers and the link of every model: https://github.com/V1R3S/rei-chapter-zero/blob/main/tripo/README.md
- ElevenLabs (planned): the voices in the game, in the gameplay video and in the trailer for Chapter One will be made with it. None exists yet.
So far no sound was made by an AI sound generator.

KHALED (TEAM REI)
The idea, the story, the look and every final decision. He plays the game, judges it and says what has to change. He chose the sound recordings, and he made the ChatGPT pictures.

FROM OTHER MAKERS
Models of 8 makers on Sketchfab (CC BY 4.0, changed by us), 23 texture sets from Poly Haven (CC0), 56 recordings from freesound.org (CC0), fonts under the SIL Open Font License. Every name and link: https://github.com/V1R3S/rei-chapter-zero/blob/main/LICENSE-ASSETS.md
```

## 1. Made before the event

**Nothing.** This is a new game. It is not built on an older project, and no code, model, picture or sound of ours was carried over from one.

- **The event:** the timeline on the [official page](https://studio.tripo3d.ai/event/gamejam-2027) says for December 1, 2026: "Global registration opens and game creation begins" (read on 25 December 2026). Handing in is possible from January 1 to 31, 2027. That is a later step, not the start.
- **Our work:** the first commit is `a1ca19d` from **22 December 2026**. The first grey cube ran in a browser on the same day.
- **The proof:** the [history of the repository](https://github.com/V1R3S/rei-chapter-zero/commits/main) and the [devlog](../docs/devlog/README.md), entries 00 to 12.

Ready-made tools and files of other makers existed before, of course: Unity, Blender, fonts, and the models, textures and sounds in part 2. They are not ours, and all of them are named.

## 2. Who and what made it

### Khaled

- The idea, the story, the look, and the last word on everything. When Claude proposes something, Khaled accepts, changes or drops it ([every decision](../docs/decisions.md)).
- He plays the game and judges it. After his first recorded run he ordered 35 changes, and his word counts more than any critic.
- He chose the sound recordings.
- He made the pictures with ChatGPT.
- He made the models with Tripo 3D (part 3): 39 so far. More are planned.
- **Still to come:** the voices. They will be made with ElevenLabs (below). None exists yet.

### Claude

Used through Claude Code, with the models **Claude Opus 5.6** and **Claude Fable 5.2**. Every commit names the model that worked on it in its `Co-Authored-By` line. No other AI tool stands in these lines.

- **Code:** the game code in Unity, the shaders, the tests and the tools in `tools/`.
- **Our own 3D models:** Claude wrote the scripts that build them in Blender (`tools/blender/`) and the ones that put the world together in Unity (`tools/world/`). Tripo models have replaced some of them (part 3).
- **Changes to the models and textures of other makers:** size, fewer triangles, smaller pictures, our colors.
- **Changes to the Tripo models:** the same, with one script (`tools/blender/tripo.py`), which keeps the color and the dents that Tripo made.
- **Sound:** scripts cut, slow down, filter and mix the recordings. Claude wrote the music. It is played with single notes of recorded real instruments. The rain is computed from noise.
- **Pictures:** Claude traced the logo as a drawing, cut the menu pieces out of Khaled's sheet, drew the night scene of the website, and arranged the pictures for the itch.io page.
- **Texts:** the words in the game in English, Arabic and Simplified Chinese (no native reader has checked the Arabic and the Chinese yet), the documents, the devlog and the website.
- **Proposals and checks:** rules, numbers and answers to open questions of the story, for Khaled to accept or change. Scripts by Claude also play the game to find faults, and Claude reviews its pictures.

### ChatGPT

Used for pictures only, with ChatGPT Plus. This is the complete list. Everything that is in use stands in [our asset log](../docs/asset-log.csv). A picture for Tripo gets its line there when its model comes in:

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
| Ten target pictures for the look "Midnight Rain", and four paintings for the desert of stage 2 | Nowhere. They only showed the direction for the light, the colors and the mood | Private, not in the repository |
| The pictures for the 39 Tripo models: one for most, two for the stone hand and the old van, three for the rabbit and what follows you | As the 3D models that Tripo Studio made from them: 23 in the game, 6 in the scene of the trailer, 10 not in use yet. All of them on [the Tripo page](../tripo/README.md) | `tripo/<name>/` |

A painted picture is never shown as a picture of the running game.

### ElevenLabs (planned)

The voices in the game, in the gameplay video and in the trailer for Chapter One will be made with ElevenLabs. None exists yet, so nothing in the game comes from it today. <!-- TODO-FILL: when the voices are in, write "were made", list every voice file in docs/asset-log.csv, and add ElevenLabs to the credits in the game (Texts.cs), LICENSE-ASSETS.md and the website -->

### Other makers

- **3D models, CC BY 4.0, changed by us:** Stylized Well by misiek13 (Michał Solarek), Stylized Mushroom (2) by a_wilczek (Agata Wilczek), Stylized Minecart by Skylar Muffin, Stylized Crystals by Citron Legacy, Handpainted Tree Pack by rudolfs, Stylized Rocks and Cliffs Pack - Game Ready by 3dmarkus.art, Medieval Market Asset Pack by vmatthew, Stylized Medieval House | FREE by Sem. The first three are no longer shown in the game since 25 December 2026, because Tripo models stand in their place. Their files are still in the repository as stand-ins, so they stay in our credits.
- **Textures:** 23 sets from Poly Haven, CC0 (`art/textures/sources.csv`).
- **Sounds:** 56 recordings from freesound.org, CC0 (`audio/licenses.csv`).
- **Letters:** Baloo Bhaijaan 2 and ZCOOL KuaiLe in the game, Newsreader and Hanken Grotesk on the website. All under the SIL Open Font License.
- **Programs:** Unity 6 with its own packages, and Blender.

All links are in [LICENSE-ASSETS.md](../LICENSE-ASSETS.md), and the credits with links, ready to paste, in [credits-to-paste.md](credits-to-paste.md).

## 3. Tripo 3D

**Today, 25 December 2026: 39 models are made with Tripo 3D.** More are planned: we will use Tripo for more things across the game. We count the 39 in three groups:

- **23 stand in the game.**
- **6 stand only in stage 2,** the desert scene that we film for the trailer. It is in no build.
- **10 are made, but not in the game yet.** The table says why. In their places still stand models that a script of ours built in Blender.

Their pictures, their numbers and their links stand on one page: **[What we made with Tripo 3D](../tripo/README.md)**.

**What we use:** Tripo Studio, image to 3D, with "HD Model" and the AI model "H3.5". The telephone box also used the trial of "8K Texture". We do not use the Tripo API, and we take no models from the public gallery.

**The way of each model:**

1. ChatGPT paints a picture of the single object.
2. Khaled turns it into a model in Tripo Studio and keeps the link of the project and a screenshot as proof.
3. Claude makes a small model from it with a script, and bakes its painted colors and its bumps onto it. It gets the right size and, where it moves, its skeleton. Then it takes the place of the stand-in.

**The list** has 31 numbers. 23 are for stage 1, **the game we hand in**, and 8 for stage 2, "Borrowed Shade", a scene that is in no build. Some numbers are more than one model: the scarecrows are six, the guests three, and the statue has its head apart. So the 31 numbers are 39 models, and all of them are made.

The proof for each finished model lies in one folder, `tripo/<name>/`: the picture, a screenshot of Tripo Studio and, for the 29 models that stand in the game or in the desert scene, a picture from there while it runs. A free camera took these pictures, so they do not show the view of the player. The writing of the game and the giant's light are switched off in them.

| # | Model | What it replaces | Picture | Tripo Studio link |
|---|---|---|---|---|
| | **Stage 1, the jam build. Wave A: easy** | | | |
| 5 | The telephone box | **In the game.** It replaced the box beside the road, `Phone_Box.fbx`. Only the receiver is still ours. 4,994,002 faces became 3,999 triangles | [In the game](../tripo/Phone_Box/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5) |
| 16 | The lantern post | **In the game.** One of the three kinds of lanterns beside the way, `Lantern_Post_a.fbx`. It stands there seven times | [In the game](../tripo/Lantern_Post_a/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/5dcd62f6-54e5-404b-9374-e067bcc39a87) |
| 6 | The clock tower with the moon face | **In the game.** The tower on the last square of the village, `Clock_Tower.fbx` | [In the game](../tripo/Clock_Tower/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/3b1fd49e-02cb-474e-84be-d5824f1c797a) |
| 7 | The scarecrows | **In the game.** All six figures in the high grass, `Scarecrow_1.fbx` to `Scarecrow_6.fbx` | In the game: [1](../tripo/Scarecrow_1/3-in-game.jpg), [2](../tripo/Scarecrow_2/3-in-game.jpg), [3](../tripo/Scarecrow_3/3-in-game.jpg), [4](../tripo/Scarecrow_4/3-in-game.jpg), [5](../tripo/Scarecrow_5/3-in-game.jpg), [6](../tripo/Scarecrow_6/3-in-game.jpg) | [1](https://studio.tripo3d.ai/workspace/generate/8256f2fe-0314-41d7-965f-1c8c88fcd3cf), [2](https://studio.tripo3d.ai/workspace/generate/04381b5f-71ff-4dee-a1f0-c03d35eea95f), [3](https://studio.tripo3d.ai/workspace/generate/cd225062-0dad-4ea4-875f-c0f5ff11eb60), [4](https://studio.tripo3d.ai/workspace/generate/48f24fa2-74fb-489b-8288-0b0d74759880), [5](https://studio.tripo3d.ai/workspace/generate/b468e945-4dff-449c-8898-6616d03f9626), [6](https://studio.tripo3d.ai/workspace/generate/1150da53-c7bb-45eb-8ce5-5edf638cbfbc) |
| 17 | A market stall: the moon stall | **In the game.** The stall beside the way on the market, `Stall_d.fbx`. The goods on it stay: they are by vmatthew | [In the game](../tripo/Stall_d/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/d93d020f-1667-4142-9215-7c99777c459d) |
| 19 | The stone hand | The hand in the gorge on which you land, `Stone_Hand.fbx`. **Made, not in the game yet:** ours is one piece with the arm below it, and the palm of Tripo's hand is tilted | [In Tripo Studio](../tripo/Stone_Hand/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/c3bc71af-d6ee-40bc-ba49-c0e2364c28be) |
| 25 | The petrol pump | **In the game.** One of the two pumps on the road, `Petrol_Pump_a.fbx` | [In the game](../tripo/Petrol_Pump_a/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/73966973-de5d-4dab-a371-739ab0e33a84) |
| 22 | The lost toy rabbit | **In the game.** The toy on the stairs of the village, `Toy_Rabbit.fbx` | [In the game](../tripo/Toy_Rabbit/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/70d30b17-cc7f-406e-9475-c3d11e8b2b3e) |
| | **Stage 1, the jam build. Wave B: the charm** | | | |
| 29 | The grandmother sheep, the owl and the mole | Three of the eight guests in the bus, `Guest_8.fbx`, `Guest_3.fbx` and `Guest_1.fbx`. **Made, not in the game yet:** the lantern in their lap is still one piece with the bodies we built | [Sheep](../tripo/Guest_8/2-tripo-studio.webp), [owl](../tripo/Guest_3/2-tripo-studio.webp), [mole](../tripo/Guest_1/2-tripo-studio.webp) in Tripo Studio | [Sheep](https://studio.tripo3d.ai/workspace/generate/1d901f9a-c585-4502-8b87-7dcb39eeae51), [owl](https://studio.tripo3d.ai/workspace/generate/36b3dc14-05b9-42fe-871d-afdfd9ae3a9c), [mole](https://studio.tripo3d.ai/workspace/generate/c50e7099-5a95-4d1e-a27c-6b713b36c118) |
| 23 | The tree with the swing | **In the game.** The tree in the high grass, `Swing_Tree.fbx`. The swing stays ours | [In the game](../tripo/Swing_Tree/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/77dd21b5-19e9-4cd7-9a1a-e770af7bce9f) |
| 20 | The small temple | **In the game.** The ruin in the gorge, `Temple.fbx`. The bell stays ours | [In the game](../tripo/Temple/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/ad298830-8381-433b-b8bd-87051eada650) |
| 21 | The statue that waves goodbye | **In the game.** The statue before the clock tower and its head, `Statue.fbx` and `Statue_Head.fbx` | [Statue](../tripo/Statue/3-in-game.jpg), [head](../tripo/Statue_Head/3-in-game.jpg) | [Statue](https://studio.tripo3d.ai/workspace/generate/a1cbfadb-cd9e-455f-9a6e-b166e59f2a34), [head](https://studio.tripo3d.ai/workspace/generate/2946d07a-6a97-4e2a-90ed-a5cbb3008193) |
| 18 | The well | **In the game.** The well of the market, `Foreign_Well.fbx`: the model of misiek13 | [In the game](../tripo/Foreign_Well/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/aab093ee-4d10-48eb-b225-b19dcebeda38) |
| 24 | The hay wagon | **In the game.** The wagon on the market, `Hay_Wagon.fbx` | [In the game](../tripo/Hay_Wagon/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/9b041095-b5c7-447b-a729-03ab7026635b) |
| 26 | The old car | **In the game.** The car on the road, `Car.fbx` | [In the game](../tripo/Car/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/d7c64ce8-ab80-40e4-97a1-25901472f8fc) |
| 27 | The mine cart with crystals | **In the game.** The cart in the cave, `Foreign_Minecart.fbx`: the model of Skylar Muffin | [In the game](../tripo/Foreign_Minecart/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/3482f2c9-9b5c-401c-bb5c-310aef7a25cd) |
| 28 | The umbrella mushroom | **In the game.** The big mushrooms of the cave, `Foreign_Mushroom.fbx`: the model of a_wilczek. It stands there 29 times | [In the game](../tripo/Foreign_Mushroom/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/ea18f5b4-7db5-475a-be94-1111c08c8e3a) |
| 30 | The ticket booth | **In the game.** The booth at the old cable car, `Ticket_Booth.fbx` | [In the game](../tripo/Ticket_Booth/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/09817ee5-b8c2-4b1a-97ba-36e406150688) |
| 31 | The heap of luggage | **In the game.** The suitcases left of the bus, `Luggage_Heap_a.fbx` | [In the game](../tripo/Luggage_Heap_a/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/b11cbdd7-ddbd-4076-b9f8-63392a5abce5) |
| | **Stage 1, the jam build. Wave C: hard, with bones or moving parts** | | | |
| 1 | The rabbit | The hero you see in every picture, `Rabbit.fbx`. **Made, not in the game yet:** its ears, arms, legs and scarf move as parts of their own | [In Tripo Studio](../tripo/Rabbit/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/90e8c59c-bc9f-45a6-8aa2-84a0f7180823) |
| 4 | What follows you | The dark twin of the rabbit, `Twin.fbx`. **Made, not in the game yet:** it moves in parts too | [In Tripo Studio](../tripo/Twin/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/363fcbd1-391a-4a05-8d3e-40410a37110f) |
| 2 | The bus | The goal at the end of the road, `Bus.fbx`. **Made, not in the game yet:** its door, windows and riders are parts of ours | [In Tripo Studio](../tripo/Bus/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/d1595273-e48b-4e3e-86d6-d235d63c49a6) |
| 3 | The giant | The seated giant above every place except the cave, `Giant.fbx`. **Made, not in the game yet:** its head, arms and eyelids move as parts of their own | [In Tripo Studio](../tripo/Giant/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/7f9e4f4b-52ba-4327-ab68-d27073e51ba9) |
| | **Stage 2, the desert scene for the trailer, in no build** | | | |
| 8 | The wind-up camel | The camels whose shade you walk in, `Desert_Camel.fbx`. **Made, not in the scene yet:** its key and wheels turn | [In Tripo Studio](../tripo/Desert_Camel/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/68a2ac62-f70d-4161-aee5-4ee4b1210b85) |
| 9 | The tin ship | **In the trailer scene.** The goal of the stage, `Desert_Ship.fbx` | [In the scene](../tripo/Desert_Ship/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/ada57f9b-c816-41b4-887b-54491258c5d1) |
| 10 | The fallen clock tower | **In the trailer scene.** The tower beside the sundial, `Desert_Tower_Fallen.fbx` | [In the scene](../tripo/Desert_Tower_Fallen/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/8bcfa9b2-8f6a-4fb3-a145-c0d3a46f6a36) |
| 11 | The carousel horse | **In the trailer scene.** The broken horses beside the way, `Desert_Carousel_Horse.fbx` | [In the scene](../tripo/Desert_Carousel_Horse/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/74f905ce-daec-4fce-a709-a347829e43a5) |
| 12 | The gate of the sundial | The gate behind the clock, `Desert_Sundial_Gate.fbx`. **Made, not in the scene yet:** its door must sink into the ground | [In Tripo Studio](../tripo/Desert_Sundial_Gate/2-tripo-studio.webp) | [Open it](https://studio.tripo3d.ai/workspace/generate/b04b419f-7cf9-4717-af05-15c5a768340c) |
| 13 | The spool palm | **In the trailer scene.** The palms made of thread spools, `Desert_Palm_a.fbx` | [In the scene](../tripo/Desert_Palm_a/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/bede2cf1-59a7-4d1b-9de4-a9f4da248104) |
| 14 | The pincushion cactus | **In the trailer scene.** The round cactus with pins, `Desert_Cactus_b.fbx` | [In the scene](../tripo/Desert_Cactus_b/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/61e42d9f-9e79-4333-b1f3-a57e937a674b) |
| 15 | The fat jar | **In the trailer scene.** The jar beside the market stalls, `Desert_Jar_b.fbx` | [In the scene](../tripo/Desert_Jar_b/3-in-game.jpg) | [Open it](https://studio.tripo3d.ai/workspace/generate/f2dcc064-ad81-41c5-bf59-586b29896a80) |

Sizes, triangles and the prompts are in [docs/tripo-list.md](../docs/tripo-list.md).

## Where this text goes

From the rules of the jam (the page on [itch.io](https://itch.io/jam/tripo-game-jam-chapter-zero), read on 25 December 2026). The entry is handed in on the [event page of Tripo Studio](https://studio.tripo3d.ai/event/gamejam-2027), and the version there counts. The form opens on 1 January 2027, so nobody knows its exact fields yet.

| Part of this page | Where it goes | What the rules say |
|---|---|---|
| Part 2: AI tools, reused content and other makers | The devlog of the submission | "Disclose reused content and AI tools in your devlog" |
| Part 1: made before the event | The declaration of the starting point | "Declare the starting point and work added during the jam" |
| Part 3: Tripo, with links and screenshots | "Tripo Usage Proof" | "Explain which Studio or API features you used and what you made, with screenshots or other evidence" |
| The short version | The jam form, if one field asks for everything | The fields are not known yet |
| Not this page, but [credits.html](../media/itch/credits.html): the same facts in fewer words | The itch.io page | It is an extra page for updates. What counts stands on the event page |
