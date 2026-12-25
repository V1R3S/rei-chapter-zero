# What we made with Tripo 3D

**Today (25 December 2026): 1 model is in the game, 30 more are on [our list](../docs/tripo-list.md).** Khaled makes them in waves, and we stop when the pictures stop getting better. A model is counted here only when it really stands in the game.

**What we use:** Tripo Studio, image to 3D, with "HD Model", the AI model "H3.5" and the trial of "8K Texture". We do not use the Tripo API, and we take no models from the public gallery.

**How a model is made**

1. **Prompt.** We write what the thing is, how worn it is and how it fits our world. Every prompt is in [our list](../docs/tripo-list.md#prompts-ready-to-paste).
2. **Picture.** ChatGPT paints it: one single object on a plain grey background.
3. **Model.** Tripo Studio turns the picture into a 3D model.
4. **Game.** A script in Blender ([`tripo.py`](../tools/blender/tripo.py)) makes a small copy with few triangles and bakes Tripo's painted color and its dents onto it. Then it takes its place in the world, in the rain.

## 1. The telephone box

| The picture we gave to Tripo | The model in Tripo Studio | In the game |
|:---:|:---:|:---:|
| <img src="Phone_Box/1-picture.png" alt="A painted picture: a narrow, crooked red telephone box with flaking paint, odd boards nailed over its side, a grey stone foot and a dented round roof" width="170"> | <img src="Phone_Box/2-tripo-studio.webp" alt="Tripo Studio. On the left the painted picture, in the middle the finished red telephone box as a 3D model, at the top right the numbers: 4994002 faces, 2579295 vertices" width="330"> | <img src="Phone_Box/3-in-game.jpg" alt="The same telephone box in the running game, on the road at night in the rain. The rabbit stands in front of it, and the receiver hangs on its cord in the open doorway" width="330"> |

| | |
|---|---|
| **See it in Tripo Studio** | **[Open the model](https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5)**. It opens without signing in ([like this](Phone_Box/2-tripo-studio-public-link.webp)) |
| **Made with** | Image to 3D, "HD Model", AI model "H3.5", trial of "8K Texture". Made by Khaled on 25 December 2026 |
| **From Tripo to the game** | 4,994,002 faces became **3,999 triangles**. Color and bumps are two pictures of 1024 points |
| **Where it stands** | On the road, the fifth and last place, beside the way before the petrol station. You can hide behind it |
| **What we changed** | Size (2.5 m tall), far fewer triangles, smaller pictures, turned so that its open side looks at the player, colors pulled into our night |
| **What is still ours** | Only the receiver, which hangs on its cord in the doorway and swings |
| **Files in the game** | [`Tripo_Phone_Box.fbx`](../game/Assets/_Rei/Art/Models/Tripo_Phone_Box.fbx), [color](../game/Assets/_Rei/Art/Tripo/Tripo_Phone_Box_Color.png), [bumps](../game/Assets/_Rei/Art/Tripo/Tripo_Phone_Box_Normal.png) |

<!--
THE NEXT MODEL: copy the block above from its headline "## 1." to the end of its second table, put it here, and change:
the number and the name, the folder in all the paths, the link, the numbers, the place, what is still ours.
Then change the count in the first line of this page. Every other place to write it into: docs/tripo-list.md, step 6.
-->

## Good to know

- **The original files from Tripo are not in this repository.** The telephone box alone has 167 MB. The link shows the same model.
- **Other 3D models** in the game are built by our own scripts in Blender, or made by eight other makers: see [LICENSE-ASSETS.md](../LICENSE-ASSETS.md).
- **Who made what,** with every AI tool: [our declaration](../submission/declaration.md).
