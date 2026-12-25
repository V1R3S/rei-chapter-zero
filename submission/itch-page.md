# itch.io page

Build it at gate 7. The first reviewers judge only the build.

**Status:** the text below is a proposal by Claude, brought up to date on 2026-12-25 (lanterns, the key for looking back, stars, the Windows download, credits). It says only what the game really does. Nothing is online. Khaled reads it, changes it and puts it on the page. The words on the page itself are in the pictures (`media/itch/build.mjs`) and in `media/itch/description.html` and `credits.html`.

## The text

**Short description (one line under the name):** The last bus leaves tonight. Don't look away.

**Button:** Wake up

**First sentence:** Run down a mountain on a rainy night, hide from a light that must not see you, and turn around in time for the thing that only moves when you look away.

**Three lines:**

- Eight lanterns, eight lives. Every time you are caught, one goes out, and a window in the village goes dark with it.
- What follows you is very polite. It stands perfectly still while you look at it.
- The bus is waiting. It has a seat for everyone who still has a light on.

**Three blocks, each with one picture:**

1. **The giant only wants to look at you.** It never stands up. It has one lamp for a face, and that is quite enough. Walls hide you. So does high grass, if you can stand still.
2. **You have ears. Use them.** There is no weapon and no map. You run, you throw yourself, and where the ground ends, you glide.
3. **Five places, one night.** A village, a field, a gorge, a cave and a road. Each one hides you in another way, and one of them does not hide you at all.

**Stuck?** (to be tested with players, smallest hint first)

- "It always sees me." It cannot see through anything. Watch where the light goes, then run behind it.
- "I stood in the grass and it still found me." You did not stand. You wiggled.
- "It was right behind me!" It was. Look back more often: hold Q or the right mouse button.
- "Where do I go?" Forward, down the mountain. Run towards the yellow beam of light.

**Keys:** WASD or arrow keys to run, Space to throw yourself, hold Space in the air to glide, mouse to look around, hold Q or the right mouse button to look behind you, Esc to pause.

**Languages:** English, العربية, 简体中文

**Where:** a Windows download, which looks best, and a version in the browser, which starts at once. Free.

**For racing friends:** the game times every run and gives you up to three stars.

**Credits:** the exact text with all links is `media/itch/credits.html`. In short:

- Made by Team Rei for Tripothon S1.5 "Chapter Zero". The idea, the story and every decision are ours. Built with Unity and Blender.
- The code and the programs that build our own models were written with Claude. The logo, the concept pictures, the pieces of the menus and four painted pictures on the page were made with ChatGPT.
- Made before the event: nothing. The event says that game creation begins on 2026-12-01, and our first commit is from 2026-12-22. The full text for the page and the form, with everything each AI tool did: `submission/declaration.md`.
- 3D models made with Tripo 3D (2026-12-25), 23 in the game: the telephone box, the clock tower, six scarecrows, the lantern post, the moon stall, the well, the statue and its head, the lost toy rabbit, the tree with the swing, the small temple, the petrol pump, the mine cart, the mushroom, the ticket booth, the hay wagon, the old van and the heap of luggage. Every new model adds its name here. Made with Tripo, but not in the game: 6 that stand only in the desert scene for the trailer, and 10 that are not fitted yet. So 39 are made. Pictures and links: `tripo/README.md`.
- 3D models by other makers, CC BY 4.0, changed by us: Stylized Well by misiek13 (Michał Solarek), Stylized Mushroom (2) by a_wilczek (Agata Wilczek), Stylized Minecart by Skylar Muffin, Stylized Crystals by Citron Legacy, Handpainted Tree Pack by rudolfs, Stylized Rocks and Cliffs Pack - Game Ready by 3dmarkus.art, Medieval Market Asset Pack by vmatthew, Stylized Medieval House | FREE by Sem. The first three are no longer shown in the game, but their files are still in the repository, so they stay here. The truth is `LICENSE-ASSETS.md`.
- Textures: Poly Haven (CC0). Sounds: freesound.org (CC0, every one is listed in `audio/licenses.csv`). Letters: Baloo Bhaijaan 2 and ZCOOL KuaiLe, SIL Open Font License.

## From top to bottom

The idea of the page: **it is sewn like the menus of the game.** Night-blue cloth with a pale hem, tickets, small lanterns, and one red cross on every seam. All of it is made from the sheet of pieces Khaled made for the menus.

1. The banner: the village, the rabbit, what stands behind it, the giant. Sewn onto the page like a patch.
2. The game itself, ready to play.
3. An eye that blinks. Each time it opens, your old friend stands closer. That is the whole game in eight seconds.
4. Three short sentences as real text: what you do and what you must not do. Then: free, how long, where, which languages.
5. "Two dangers, one pair of eyes": in front of you the light, behind you your old friend, and a seam between them.
6. "You": the rabbit and its eight lanterns. One is already out.
7. "Five places, one night": a strip of five tickets, one for each stop. The sixth is golden: the last bus.
8. "How to play": four keys on cloth, and the golden ticket is the key nobody can guess: look behind you.
9. "Stuck?" in the words of the players, smallest hint first. To be checked with real playtests.
10. "The bus is waiting": everybody holds a lantern, and the three stars for your time.
11. Credits as real text with links, then the download.

## What the four pages do well

- **CHORDOSIS** (`page-chordosis.jpg`). Black page, so the pictures glow. Broken letters in the logo set the mood. Moving pictures sit inside the text, and text blocks change sides. Most screenshots carry a small logo. Weak point: small grey text on black is hard to read, and 33 pictures are too many.
- **Longhaus** (`page-longhaus.jpg`). The banner is the game itself and melts into the page. The six towers stand in a row as framed icons, so you understand the game without reading. Weak point: you must download the game before you can try it.
- **Raider Kid and the Ruby Chest** (`page-ruby.jpg`). The background is a wall from the game. Headings have the red of the ruby. Headings make jokes, and the bullets are the arrow from the game. Weak point: you must buy and download the game before you can try it.
- **Hedgerow** (`page-hedgerow.jpg`). The game is at the top, and the button has its own funny words instead of "Run game". The page uses only the colors of the game. Help is written as the player's own complaints, with a small map, and there is even a secret easy mode. Weak point: this much help means that the game did not explain itself.

## Check

- [ ] Colors, banner, cloth and tickets come from the game
- [ ] The first sentence says what you do
- [ ] Something moves before you scroll
- [ ] 5 to 8 pictures, each with the small logo in a corner
- [ ] "Stuck?" was tested by someone who got stuck
- [ ] Read on a phone in English and in Chinese
