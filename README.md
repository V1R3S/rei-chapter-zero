<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="site/assets/logo.svg">
    <img src=".github/assets/logo.svg" alt="Don't Look Away" width="480">
  </picture>
</p>

<p align="center">
  <b>Team Rei's entry for <a href="https://itch.io/jam/tripo-game-jam-chapter-zero">Tripothon S1.5 Game Jam: Chapter Zero</a></b><br>
  A short, free 3D game for the browser. It moves when you look away.<br>
  <a href="https://v1r3s.github.io/rei-chapter-zero/">See the website</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/engine-Unity%206-111827?style=flat-square" alt="Unity 6">
  <img src="https://img.shields.io/badge/render%20pipeline-URP-111827?style=flat-square" alt="URP">
  <img src="https://img.shields.io/badge/target-Web-111827?style=flat-square" alt="Web">
  <img src="https://img.shields.io/badge/status-in%20production-E8A33D?style=flat-square" alt="In production">
</p>

## The game

You run down a mountain at night to reach the last bus, with a light in front of you that must not see you, and something behind you that only stops while you look at it.

<p align="center"><img src="art/concept/key-image.png" alt="The village at night: a white rabbit on the market square, a giant with a green lamp in the distance" width="100%"></p>

The picture is from the running game. All five places can be played from the title to the end, with sounds and music. Next, people who have never seen it play it. The whole idea is in [docs/pitch.md](docs/pitch.md).

## How we work

Each stage has a gate, and nothing moves on until its gate passes.

| Stage | Passes when |
|---|---|
| 1. Pitch | We want to play it, and a stranger understands it in one sentence |
| 2. Grey-box | It is fun with plain cubes and no art |
| 3. Style lock | The art bible and key image are approved |
| 4. Beauty corner | One small scene matches the key image and runs smoothly in a browser |
| 5. Full game | 3 to 5 minutes, playable from start to end |
| 6. Polish | Every line of the visual review scores 3 or more, and key scenes score 5 |
| 7. Submission | Every item in the [checklist](submission/checklist.md) is done |

Progress is tracked in [docs/plan.md](docs/plan.md).

## Repository map

```text
game/          Unity project
art/           Concept art, Tripo models (raw and cleaned), textures, UI sources
audio/         Where the sounds come from, and the scripts that cut and mix them
media/         Screenshots, clips, trailer and cover sources
site/          Website, published at https://v1r3s.github.io/rei-chapter-zero/
docs/          Pitch, game design, build steps, art bible, plan, decisions, devlog
tools/         Scripts that check the project, the level and the models
prompts/       Instructions for ChatGPT and other AI tools
submission/    Final texts and the submission checklist
builds/        Local builds (not stored in Git)
```

## Tools

Unity, Tripo Studio, Blender, After Effects, ChatGPT and Claude. Every AI-made or third-party asset is recorded in [docs/asset-log.csv](docs/asset-log.csv) with its source and license.

## Credits

Some 3D models in the game were made by other people and are used under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). We changed all of them (size, fewer triangles, smaller textures, new colors): "Stylized Well" by misiek13, "Stylized Mushroom (2)" by a_wilczek, "Stylized Minecart" by Skylar Muffin, "Stylized Crystals" by Citron Legacy, "Handpainted Tree Pack" by rudolfs, "Stylized Rocks and Cliffs Pack" by 3dmarkus.art, "Medieval Market Asset Pack" by vmatthew and "Stylized Medieval House | FREE" by Sem. Links and files: [LICENSE-ASSETS.md](LICENSE-ASSETS.md). Textures are from Poly Haven and sounds from freesound.org, all CC0.

## License

Our code is free to reuse under the [MIT license](LICENSE). Art, models, audio, story and the Team Rei name are not included. See [LICENSE-ASSETS.md](LICENSE-ASSETS.md).

<p align="center"><img src=".github/assets/banner.png" alt="Team Rei" width="100%"></p>
