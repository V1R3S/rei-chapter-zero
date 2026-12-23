# Gate 3: Style

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 6. One picture that decides the look

Every model, light and menu will be compared with this one picture.

**ChatGPT**

- Gets a screenshot of the cube version from the game camera and paints over it. So the picture shows something we can really build.
- Makes three versions. You pick one and improve it until it is yours.

Paste into ChatGPT, with the cube screenshot attached:

```text
Paint over this screenshot of my game. Keep the camera and the size and place of everything: the small hero at the bottom, the houses, the hill on the right, and the giant with one round lamp at the end of the valley.
The hero is [your answer 1]. The giant is [your answer 2]. The place is [your answer 4].
Style: a stylized 3D game at night. Big simple shapes, soft edges, matte materials like painted clay. The night is purple and blue, never black. Warm orange only in windows and on things I can win. The hero is the lightest shape. The giant’s light is pale green.
It must look like a screenshot of a game that runs in a browser, not like a painting. No text and no logo.
Give me three versions that differ in shapes and mood, not in the camera.
```

**You**

- Save the winner as `art/concept/key-image.png`.
- Make it 320 pixels wide. Can someone point to the hero, the next step and the goal?
- Make it grey. The hero must still be the first thing you see.
- Show it to three people for three seconds. Ask: what do you do in this game?

These are my colors from the test pictures. They are a start, not the decision. Replace them with the colors of your key image.

| Name | Color | Job |
|---|---|---|
| ground | `#463b80` | The ground |
| ground2 | `#5b4e9b` | Lighter spots on the ground |
| path | `#7a6bbb` | The path. A little lighter, it leads the player |
| cliff | `#352a6b` | Sides of the valley |
| rock | `#5b4d9c` | Rocks |
| wall | `#8472c4` | Walls |
| wall2 | `#7460b6` | Walls, second house color |
| roof | `#3a2c74` | Roofs |
| roof2 | `#4a3687` | Roofs, second color |
| wood | `#2f2560` | Doors, frames, beams |
| stone | `#6a5bab` | Stone, chimneys, bridge |
| tree | `#23456b` | Trees |
| tree2 | `#2f6480` | Trees, second color |
| hero | `#fff3df` | The hero. Always the lightest shape |
| hero2 | `#d9cdf5` | Second color of the hero |
| giant | `#2c2160` | The giant |
| accent | `#ffb347` | Home, prize or goal. Nothing else |

Paste into Claude Code:

```text
The key image is in art/concept/key-image.png. Do step 6 from docs/steps/3-style-lock.md: read the colors from the picture, fill art/palette.json and docs/art-bible.md with a reason for every choice, and show me what you changed before you commit.
```

**Done when**

- [ ] Three people describe the game correctly after three seconds.
- [ ] You approved the picture, the colors and the art bible.

## Step 7. The list of everything we need

If it is not on the list, we do not make it.

| Thing | How many | Where from | Height | Triangles | Moves? |
|---|---|---|---|---|---|
| Hero | 1 body and 2 parts that move | Body in Tripo, wings in Blender | 1 m | 3,000 | By code |
| Giant | Head, body and 2 big shapes in front | Tripo, as 4 separate models | 43 m | 8,000 each | Only the head |
| Houses | 3 models for 8 houses | Tripo | 5 to 6 m | 2,500 | No |
| Tower | 1 | Tripo | 14 m | 4,000 | No |
| Prizes | 3 | Tripo | 0.8 m | 800 | They float |
| Trees | 2 models for about 120 trees | Tripo | 4 to 9 m | 600 | They sway in the shader |
| Rocks and cliffs | 4 models for about 80 | Tripo | 0.5 to 12 m | 300 to 1,500 | No |
| Small things that tell the story | 5 | Tripo | 0.5 to 1.5 m | 600 | No |
| Walls, arch, stairs, bridge | 6 pieces | Built in Unity, because the size must be exact | 0.5 to 4 m | 500 | No |
| Ground, river, sky, light cone, grass | 5 | Unity: meshes and shaders |  | 60,000 together | River and grass |

That is 23 Tripo models. With three tries for each one you use about 9,000 of your 25,000 credits.

**You**

- Cross out what your answers do not need, and name the five small things that tell your story.

**Done when**

- [ ] The list is in `docs/steps/3-style-lock.md` with your own names in it.
