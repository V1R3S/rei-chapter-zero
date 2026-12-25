<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="site/assets/logo.svg">
    <img src=".github/assets/logo.svg" alt="Don't Look Away" width="440">
  </picture>
</p>

<p align="center">
  <b>It moves when you look away.</b><br>
  A short, free 3D game about a cloth rabbit, a stone giant and the last bus. For Windows and the browser.
</p>

<p align="center">
  <a href="#play">Play</a> &nbsp;·&nbsp;
  <a href="#five-places-one-night">Places</a> &nbsp;·&nbsp;
  <a href="#how-it-is-made">How it is made</a> &nbsp;·&nbsp;
  <a href="docs/devlog/README.md">Devlog</a> &nbsp;·&nbsp;
  <a href="#credits">Credits</a> &nbsp;·&nbsp;
  <a href="https://v1r3s.github.io/rei-chapter-zero/">Website</a>
</p>

<!-- TODO-FILL (Khaled): PICTURE 1, the hero banner. Paint it with prompt 1 in docs/picture-prompts.md, save it as .github/assets/hero.jpg (1600 x 800), and put it in place of the picture below. A painted picture must not be called "from the running game". -->
<p align="center"><img src="site/assets/devlog/07-after.jpg" alt="A rainy teal night in a toy village. A small cloth rabbit hides behind a pile of logs. The pale green light of a stone giant sweeps over the street, and a golden beam stands far away" width="100%"></p>
<p align="center"><sub>From the running game, 24 December 2026. The rabbit waits behind the logs until the light has passed.</sub></p>

You run down a mountain at night to reach the last bus, with a light in front of you that must not see you, and something behind you that only stops while you look at it.

<!-- TODO-FILL (Khaled): PICTURES 3, three small square pictures over the three columns below: prompt 3 in docs/picture-prompts.md, files .github/assets/goal.jpg, giant.jpg and twin.jpg. -->
| Your goal | In front of you | Behind you |
|---|---|---|
| A golden beam stands over the bus. Get there. | A stone giant with one lamp. **Pale green:** it searches. **Red:** it sees you. | Something that looks like you. It never moves while you look at it. |

You have one pair of eyes for two dangers. Hiding helps against the light, and while you hide, the other one comes closer.

## Play

**Not out yet.** It will be free on [itch.io](https://khaled-alkhawaldeh.itch.io/dont-look-away):

1. **Windows download.** The main version: it looks best and runs fastest.
2. **In the browser.** The same game, nothing to install.

| Key | What it does |
|---|---|
| `W` `A` `S` `D` or arrow keys | Run |
| `Space` | Jump. You throw your whole body, so look first |
| Hold `Space` in the air | Glide on your ears, from the third place on |
| Mouse | Look around |
| Hold `Q` or the right mouse button | Look behind you. The rabbit keeps running |
| `Esc` | Pause |

You have eight lives, and each one is a lit window in the village behind you. Your time gives you up to three stars: three for less than two minutes.

Three to five minutes, planned. In English, العربية and 简体中文.

## Five places, one night

The way only leads down. Every place hides you in another way.

| | Place | How you hide |
|---|---|---|
| 1 | **The village** | Behind houses, walls and market stalls |
| 2 | **The high grass** | Inside it, but only while you stand still |
| 3 | **The gorge** | Behind what stands on the islands, between long glides from one to the next |
| 4 | **The cave** | Not at all. There you can only look behind you |
| 5 | **The road** | Beside old wagons that roll. Then the bus |

<table>
  <tr>
    <td width="50%"><img src="site/assets/devlog/08-market-after.jpg" alt="The market of the village in the rain: a stall with a dark red cloth roof and a counter full of goods, a well with a crooked roof, and lit windows"><br><sub>The village</sub></td>
    <td width="50%"><img src="site/assets/devlog/07-gorge.jpg" alt="The gorge: the rabbit glides on its ears to a small island with a tent, and the giant searches with its green light"><br><sub>The gorge</sub></td>
  </tr>
  <tr>
    <td><img src="site/assets/devlog/07-cave.jpg" alt="A dark cave with a wet stone floor, blue-green mushrooms and one amber lantern on a post"><br><sub>The cave</sub></td>
    <td><img src="site/assets/devlog/07-road.jpg" alt="The road in the rain: wet asphalt mirrors a lantern, and the green light of the giant lies across the way to the bus"><br><sub>The road</sub></td>
  </tr>
</table>
<!-- TODO-FILL (Khaled): after the next round of changes, new captures of all five places. The high grass has no picture yet. -->

<sub>All pictures are from the running game, 24 December 2026. The look still changes.</sub>

## How it is made

Team Rei makes this game for the [Tripothon S1.5 Game Jam: Chapter Zero](https://itch.io/jam/tripo-game-jam-chapter-zero). The idea, the story and every decision are Khaled's. Most of the work is done with AI, and we say where:

| Tool | What it did |
|---|---|
| **Unity 6** (Universal Render Pipeline) | Runs the game |
| **Claude Code** (Claude Opus 5.6 and Claude Fable 5.2) | Wrote the code, the shaders, the scripts that build our models, the documents and the website. It also reviews the pictures |
| **Blender** | Builds our own models from those scripts: `tools/blender/` |
| **ChatGPT** | The logo, the concept pictures, the team banner and the sheet the menus are cut from |
| **Tripo** | Nothing yet. The list of models it will make is [here](docs/tripo-list.md) |
| **People** | 8 model makers, 56 sound recordings and 23 texture sets: see [Credits](#credits) |

Every AI-made or outside file stands in [docs/asset-log.csv](docs/asset-log.csv) with its source and license.

**Where it stands:** all five places can be played from the title to the end, with sound and music. Khaled has played it and ordered 35 changes, and most of them are built. A second stage in a desert exists as a test scene, not in the game ([its design](docs/stage-2.md)). Strangers have not played it. The look does not reach our target pictures yet, and an ordinary laptop is not tested. The current step is in [docs/plan.md](docs/plan.md).

## Devlog

What we did, with which tool, and what went wrong. **[All entries](docs/devlog/README.md)**, or with pictures on the [website](https://v1r3s.github.io/rei-chapter-zero/#devlog).

| | Newest entries |
|---|---|
| 10 | [Borrowed shade](docs/devlog/010-borrowed-shade.md): new menus, a hunt for a flicker, and a desert that plays itself |
| 09 | [Khaled's 35 points](docs/devlog/009-khaleds-35-points.md): he recorded a whole run, and the game got quieter the same night |
| 08 | [What Khaled saw](docs/devlog/008-what-khaled-saw.md): trees like planks, things from other makers, and a download that measures itself |

## Look inside

```text
game/          The Unity project (open it with Unity 6000.6.9f1)
tools/         Scripts that build the models and the world, and check the game
docs/          Pitch, game design, art bible, plan, decisions, devlog
site/          The website
art/, audio/   Sources of pictures and sounds
media/         Screenshots and trailer
submission/    Texts and checklist for the jam
prompts/       Instructions for AI tools
```

Good places to start: [the pitch](docs/pitch.md), [the look](docs/art-bible.md), [the rules](docs/game-design.md), [every decision and its reason](docs/decisions.md).

| Command | Proves |
|---|---|
| `node tools/check.mjs` | The repository is clean: nothing private, every asset logged |
| `node tools/check.mjs game` | The game compiles and plays without errors in the open Unity Editor |
| `node tools/windows-check.mjs build` | The Windows build runs, photographs and times itself in all five places |
| `node tools/check.mjs web` | The web build works and is small enough |

## Credits

**3D models by other makers,** all under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) and changed by Team Rei (size, fewer triangles, smaller pictures, new colors):

| Model | Maker |
|---|---|
| [Stylized Well](https://sketchfab.com/3d-models/stylized-well-bc11fc89daa3483ebe4261daa3a9dea6) | misiek13 (Michał Solarek) |
| [Stylized Mushroom (2)](https://sketchfab.com/3d-models/stylized-mushroom-2-8ce597d39bc44bcd9a12db1d48fa3c1f) | a_wilczek (Agata Wilczek) |
| [Stylized Minecart](https://sketchfab.com/3d-models/stylized-minecart-e9b653438dc54c41adc2ded0fd1dfcea) | Skylar Muffin |
| [Stylized Crystals](https://sketchfab.com/3d-models/stylized-crystals-dda6045d4c384b60a0b3659a86398126) | Citron Legacy |
| [Handpainted Tree Pack](https://sketchfab.com/3d-models/handpainted-tree-pack-d246b8b4439d44c6adc854ebc5ffc5ba) | rudolfs |
| [Stylized Rocks and Cliffs Pack](https://sketchfab.com/3d-models/stylized-rocks-and-cliffs-pack-game-ready-fd45191815c14261b873dcd8e32ed376) | 3dmarkus.art |
| [Medieval Market Asset Pack](https://sketchfab.com/3d-models/medieval-market-asset-pack-006ffc4ac5f34a1782f567b07e6605f2) | vmatthew |
| [Stylized Medieval House \| FREE](https://sketchfab.com/3d-models/stylized-medieval-house-free-92cedcbac4f84083b04e10a6df6ef0f3) | Sem |

**Textures** from [Poly Haven](https://polyhaven.com) and **sounds** from [freesound.org](https://freesound.org), all CC0. **Letters:** Baloo Bhaijaan 2 and ZCOOL KuaiLe, SIL Open Font License. Every single link is in [docs/asset-links.md](docs/asset-links.md), and which file comes from where in [LICENSE-ASSETS.md](LICENSE-ASSETS.md).

## License

Our code is free to reuse under the [MIT license](LICENSE). Our art, models, audio, story and the Team Rei name are not included. The models of other makers keep their own license. See [LICENSE-ASSETS.md](LICENSE-ASSETS.md).

<p align="center"><img src=".github/assets/banner.png" alt="Team Rei" width="100%"></p>
