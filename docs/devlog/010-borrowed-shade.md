# Devlog 010: Borrowed shade

- **Date:** 2026-12-25 (the second half of the night, while Khaled slept)
- **Gate:** 3 to 6 again (menus, rules, look), and one test scene beside the game. Khaled has not seen the result yet.
- **What happened:** Khaled saw the ground flicker, did not like the menus, answered four open questions with "add these too", and went to bed with one more wish: a second stage in a completely different world, just to look at. In the morning there were new menus, a key to look behind you, and a desert that plays itself.
- **What changed:**
  - **Menus from one sheet.** The wooden boards are gone, and so are the cloth patches that came after them. Khaled made one picture with pieces: a stitched panel, a ticket, two lanterns, a seam. A script cuts them out and gives them the colors of the game. One rule holds it together: one golden ticket on every screen, and that is the button you are on. A red cross in the corner closes a sheet.
  - **The title stands still.** Only the giant's green light and the rain move. The names of the team and of the jam are in the credits and nowhere else.
  - **A key to look behind you.** Hold Q, the right mouse button or the left shoulder button. The view swings round, the rabbit keeps running where it ran. One card says so, right after the moment in which the rabbit first sees what follows it.
  - **You see what has caught you.** If it comes from behind, the view turns to it for a quarter of a second before the dark closes.
  - **Points from Khaled's list.** The passage of the village gate has worked stones, and the last board with a bus is gone. In tall grass the rabbit keeps its ivory and its red scarf under a thin green veil. It was a flat grey shape. The crystals in the cave stand on the floor, the pillars of the deep hall are solid all the way down. In the bus the ears ride along, and guests and seats are cloth and leather instead of stone.
  - **Stage 2, "Borrowed Shade".** A desert in the last hour before night. The giant sits in front of the low sun, and only shadows hide you. But here they do not stand still: one row of them rolls past on wind-up camels, some lie on sand that swallows you, some you leave in a sandstorm, and one is the hand of a fallen clock. It is a scene of its own, in no build and connected to nothing.
- **What went wrong, and how we fixed it:**
  - **The flicker took long, because we guessed.** First we blamed the depth of the camera, and entry 009 says that this fixed it. It did not: the follow camera overwrites that number in every frame. Then we blamed shadows, then glints on wet stone. Only a measure ended it. It takes three pictures a hair apart and counts the points that jump, with one thing switched off at a time. The cause was simple: the paths to the houses lay at exactly the height of the street they cross. Now the second one lies 2 cm lower. The count at the title fell from about 1200 to about 640, the same as with no paths at all.
  - **A pause nobody asked for.** The game reads a free mouse as "pause", because in a browser that is all it hears of the Esc key. The two seconds in which the rabbit turns around switched the mouse look off, and that frees the mouse. Every real player would have been paused in the best moment of the game. Our virtual player has no mouse, so all tests were green. The desert scene showed it. Now the mouse stays caught.
  - **Shade that nobody could see.** The camels and the hand of the clock hid the rabbit, but no shadow of them was drawn. In a stage about shadows. The pilot did not mind, because it asks the rules and not the picture. It was found in the captures and by reading the scene. Now every thing throws the shadow of its own shape and stops the light in that shape. New pictures show it: long shadows of camels, and the hand with a dark strip beside it. No person has judged it yet.
  - **A test that plays well can still miss what a person sees at once.** All three faults have that in common.
- **What two reviewers said:** two independent picture reviewers (Claude Opus) judged the captures of the night, before the fixes below. Their question: would a stranger believe that somebody paid for this?

  | Menus | Village | High grass | Gorge | Cave | Road and bus | What follows you | Stage 2 (without shadows) |
  |---|---|---|---|---|---|---|---|
  | 7 | 6 | 4 | 5 | 5 | 6 | 3 | 4 |

  The three biggest fixes that followed. Nobody has given new scores since:
  - **The distance.** Far away lay a bright cyan sheet, brighter than the ground at your feet, and the giant's green light drowned in it. Now it is one dark haze, and in the gorge you can read the light.
  - **The rabbit in the grass.** It was a flat grey sticker. Now it keeps its ivory and its red scarf.
  - **The shadows of the desert,** as described above. The giant also stands to the side now, so the golden ray of the ship no longer covers its eye.
- **How it was checked:** `node tools/check.mjs game` and the rule tests pass. The virtual player finished the whole game and five side ways, and was caught nowhere. In stage 2 a pilot plays with a gamepad that does not exist: it stays in the dark, keeps up with moving shade, runs in the gust and looks over its shoulder. It needed 1:48 from start to end and was caught twice.
- **AI tools or outside assets used:**
  - Claude Code with Claude Fable 5.2 changed the game: code, shaders, menus, the scene of stage 2, the measures.
  - Claude Code with Claude Opus 5.6 designed stage 2 on paper, wrote the Blender script that builds its 37 models, and wrote this entry and the documents.
  - ChatGPT painted the sheet with the menu pieces (`art/ui/menu-kit.webp`), ordered and chosen by Khaled.
  - Khaled decided what is wrong, what he wants and what stays.
  - Unity 6 and Blender. No new models of other makers.
- **Still open:**
  - No person has tried the new menus, the key, the turn to what has caught you, the repaired mouse or stage 2.
  - What follows you is the weakest thing in the game: gaps at its ears and arms, and it takes no colored light. The ground of the high grass is plain and its path a flat strip. Rain still falls inside the gate, the mill and the mouth of the cave. The gorge needs more than a better distance.
  - Both builds are being made and measured again.
  - In stage 2 the way is there, but not all ideas are: no stuck bus, no rivers of sand, no bells. Three faults were in the pictures at four in the morning and were repaired the same night: after the first soft sand the rabbit stayed under the ground, the fallen tower was missing, and the face of the clock lay under the sand. `docs/stage-2.md` says exactly what is built.
  - No Tripo model is in the game, and this is a Tripo jam. The list for tomorrow is `docs/tripo-list.md`. (Added later the same day: the first one is in, a telephone box. [What we made with Tripo 3D](../../tripo/README.md).)
- **Screenshot or clip:** `site/assets/devlog/10-title.jpg`, `10-pause-before.jpg`, `10-pause-after.jpg`, `10-caravan.jpg`, `10-market.jpg`, `10-storm.jpg`, `10-clock.jpg`, `10-stage-2-end.jpg` (25 December, after midnight)
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/10-borrowed-shade.html
