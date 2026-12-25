# Declaration: Don't Look Away, by Team Rei

What was made before the event, what every AI tool did, and what comes from other makers. This is the text for the jam form of the Tripothon and for the page on itch.io.

**As of 25 December 2026.** Whoever adds a Tripo model or a voice changes this page on the same day. Before submission, every "will" about Tripo becomes "was", and every open place in the table at the end is filled or its line is taken out.

## Short version, to paste

```text
MADE BEFORE THE EVENT
Nothing. Don't Look Away is a new game, made for this jam. The timeline of the event says that game creation begins on December 1, 2026. Our first commit is from December 22, 2026. The whole history is public: https://github.com/V1R3S/rei-chapter-zero

AI TOOLS
We used AI, and we say for what.
- Claude (Claude Code, models Claude Opus 5.6 and Claude Fable 5.2): the code, the shaders, the scripts that build our own 3D models in Blender, the music and the cutting of the sounds, the texts, the documents and the website.
- ChatGPT (image generation): the logo, the team banner, the sheet the menus are cut from, the paper of the website, concept pictures, and four painted pictures for the itch.io page (cover, banner, "your old friend", the bus).
- Tripo 3D: no model is in the game yet (December 25, 2026). 15 models are planned, 7 of them for the jam build.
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
- **Still to come:** he will make the models with Tripo 3D (part 3).

### Claude

Used through Claude Code, with the models **Claude Opus 5.6** and **Claude Fable 5.2**. Every commit names the model that worked on it in its `Co-Authored-By` line. No other AI tool stands in these lines.

- **Code:** the game code in Unity, the shaders, the tests and the tools in `tools/`.
- **Our own 3D models:** Claude wrote the scripts that build them in Blender (`tools/blender/`) and the ones that put the world together in Unity (`tools/world/`). Tripo models will replace some of them (part 3).
- **Changes to the models and textures of other makers:** size, fewer triangles, smaller pictures, our colors.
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

A painted picture is never shown as a picture of the running game.

### Other makers

- **3D models, CC BY 4.0, changed by us:** Stylized Well by misiek13 (Michał Solarek), Stylized Mushroom (2) by a_wilczek (Agata Wilczek), Stylized Minecart by Skylar Muffin, Stylized Crystals by Citron Legacy, Handpainted Tree Pack by rudolfs, Stylized Rocks and Cliffs Pack - Game Ready by 3dmarkus.art, Medieval Market Asset Pack by vmatthew, Stylized Medieval House | FREE by Sem.
- **Textures:** 23 sets from Poly Haven, CC0 (`art/textures/sources.csv`).
- **Sounds:** 56 recordings from freesound.org, CC0 (`audio/licenses.csv`).
- **Letters:** Baloo Bhaijaan 2 and ZCOOL KuaiLe in the game, Newsreader and Hanken Grotesk on the website. All under the SIL Open Font License.
- **Programs:** Unity 6 with its own packages, and Blender.

All links are in [LICENSE-ASSETS.md](../LICENSE-ASSETS.md), and the credits with links, ready to paste, in [credits-to-paste.md](credits-to-paste.md).

## 3. Tripo 3D

**Today, 25 December 2026: no Tripo model is in the game.** Everything in the list below is still a stand-in that a script built in Blender.

**The plan.** Tripo Studio will make 15 models from pictures (image to 3D). For each one:

1. ChatGPT will paint a picture of the single object.
2. Khaled will turn it into a model in Tripo Studio and keep the link of the project as proof.
3. Claude will bring it to the right size, reduce its triangles, give it our colors and, where it moves, its skeleton. Then it takes the place of the stand-in.

Numbers 1 to 7 are for stage 1, **the game we hand in**. Numbers 8 to 15 are for stage 2, "Borrowed Shade", a test scene that is in no build.

<!-- TODO-FILL (Tripo): the last two columns. Picture: a capture of the finished model in the game. Link: its project in Tripo Studio. Then change "will" to "was" in this part and in the short version, and take out every line that was not made. -->

| # | Model | It will replace | Picture | Tripo Studio link |
|---|---|---|---|---|
| | **Stage 1, the jam build** | | | |
| 1 | The rabbit | The hero you see in every picture, `Rabbit.fbx` | not made yet | not made yet |
| 2 | The bus | The goal at the end of the road, `Bus.fbx` | not made yet | not made yet |
| 3 | The giant | The seated giant above every place except the cave, `Giant.fbx` | not made yet | not made yet |
| 4 | What follows you | The dark twin of the rabbit, `Twin.fbx` | not made yet | not made yet |
| 5 | The telephone box | The box beside the road, `Phone_Box.fbx`. The receiver stays ours | not made yet | not made yet |
| 6 | The clock tower with the moon face | The tower on the last square of the village, `Clock_Tower.fbx` | not made yet | not made yet |
| 7 | The scarecrows | The figures in the high grass, `Scarecrow_1.fbx` to `Scarecrow_6.fbx` | not made yet | not made yet |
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
