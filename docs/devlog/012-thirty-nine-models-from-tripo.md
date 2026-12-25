# Devlog 012: Thirty-nine models from Tripo

- **Date:** 2026-12-25 (the same day as the telephone box)
- **Gate:** 3 to 6 again (the look). No person has judged the new models in play.
- **What happened:** Entry 011 was about one model from Tripo, a telephone box. On the same day Khaled made 38 more, the whole list. 28 of them stand in the world now, from the clock tower in the village to a tin ship in the desert.
- **The numbers, kept apart:** a model counts as "in the game" only when it really stands there.

  | Made with Tripo 3D | In the game | Only in the desert scene for the trailer | Made, and waiting |
  |---|---|---|---|
  | **39** | **23** | **6** | **10** |

  Every model with its pictures, its numbers and its link: [what we made with Tripo 3D](../../tripo/README.md).
- **What changed:**
  - **38 more models in one day.** Khaled had a picture of each thing painted by ChatGPT, and turned it into a model in Tripo Studio, image to 3D. The rabbit and what follows you were made with "Multi-view", each from three pictures.
  - **Which file is which.** Claude matched the files to their links by the number of triangles that Tripo shows for each model.
  - **From about 5 million triangles to between 1,500 and 12,000.** The way is the one of the telephone box: a script in Blender makes a small copy and bakes Tripo's colors and bumps into two pictures.
  - **28 more in the world.** In the game: the clock tower, six scarecrows, a lantern post, the moon stall, the well, the statue and its head, a lost toy rabbit, the tree with the swing, the temple, the petrol pump, the mine cart, the mushrooms of the cave, the ticket booth, the heap of luggage, the hay wagon and the old van. In the desert: the ship, a fat jar, a cactus, the palms, the carousel horses and a fallen clock tower.
- **What went wrong, and what we learned:**
  - **A tree and five scarecrows came out as pure white shapes.** Things that can fade as a whole wear a special paint, and that paint did not know Tripo's pictures. Now it has a version that does. Learned: a new kind of model has to be tried with every kind of paint we have.
  - **Two models did not fit the place of the old ones.** Tripo's ship has a round keel. It hung in the air until we sank it 1.7 m into the sand. Its clock tower is stout: as tall as ours it would be 14 m wide, so it is 22 m tall instead of 28.9 m. Learned: Tripo does not keep our proportions, so we measure and look before a model stays.
  - **All six scarecrows stood with their backs to the player.** Each of our stand-ins looks its own way. We turned the new models by 180 degrees, like the telephone box, and for the scarecrows that was wrong. We saw it only when we took their pictures. The same look also found the statue's head: its face was turned to the foot of the statue, so nobody could see that it is a head. Now all of them are turned around. Learned: every model has to be looked at from where the player comes. It is not enough to check that it is there.
  - **The screenshots showed too much.** Khaled's screenshots of Tripo Studio had his whole desktop in them. They were cut to the window of Tripo before they went into this public repository. Learned: look at the edges of a picture before you publish it.
- **What waits, and why:** ten models are made and stand nowhere yet.
  - Eight move in parts, or need parts of ours: the rabbit, what follows you, the giant, the bus, three of its guests and the wind-up camel. Tripo gives one solid piece.
  - Two must fit their place exactly: the gate of the sundial, whose door sinks into the ground, and the stone hand, on whose palm you land.
  - Khaled wants to try Tripo Studio's own tools for this: Segment, Fill Parts and Rig.
- **How it was checked:** Claude looked at the models in the running game and in the desert scene. The pictures are from Play mode, with a free camera. `node tools/check.mjs` passes. **Not judged by a person in play.**
- **AI tools or outside assets used:**
  - ChatGPT painted the pictures, ordered by Khaled. The prompts are in [the list](../tripo-list.md#prompts-ready-to-paste).
  - Tripo 3D turned them into models: Tripo Studio, image to 3D, "HD Model", "H3.5". Khaled did this himself.
  - Claude Code made the small copies, put the models into the world, repaired what went wrong and wrote this entry. We use the models Claude Opus 5.6 and Claude Fable 5.2, and every commit names the one that worked on it.
  - Unity 6 and Blender. No new models of other makers.
- **Still weak, still open:**
  - There is no new build yet. The Windows build and the web build are both older than all the Tripo models, and what they cost in the browser is not measured.
  - The rabbit you play, what follows you, the giant and the bus are still our own models.
  - The desert is a scene for the trailer. It is in no build.
- **Screenshot or clip:** all from 25 December, in `site/assets/devlog/`, from the running game or the running desert scene. A free camera took them, so this is not the view you have while you play. The writing of the game and the giant's light are switched off for them
  - `12-twelve-of-them.jpg`: a sheet of twelve pictures, ten from the game and two from the desert. The rabbit stands beside each model as a measure
  - `12-clock-tower.jpg`: the clock tower with the moon face in the village
  - `12-van.jpg`: the old van on the road, open at the back, with a bed inside
  - `12-mushrooms.jpg`: the mushrooms of the cave
  - `12-ship.jpg`: the tin ship in the desert, with its door open
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/12-thirty-nine-models-from-tripo.html
