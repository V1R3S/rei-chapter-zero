# Gate 5: The whole game

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 15. Build the whole valley

The corner is the recipe. Now we cook it for the other places.

- **Order:** village, hill, island, bridge, the giant, then the sides and the mountains. After each place the game is still playable.
- **The cubes stay.** They become invisible and keep doing the collisions and the hiding. The art stands on top and has the same size, or dark is no longer safe.
- **Big, middle, small.** One house, two bushes, five stones. Put things in groups and leave empty space between the groups.
- **Keep 12 m behind every hiding place low.** The camera stands there. A tree in front of it hides the hero.
- **Every edge you can stand on is lighter.** Players of Dank Tomb complain that they fall because they cannot see the edges.
- **One landmark per run:** the prize on the hill, the tower, the bridge, the lamp.
- **The same house may appear three times** if it is turned, 10% bigger and has another roof color.
- **Cut every part where the dark only makes you slow.**
- **Footprints, if there is time.** Your paths from earlier runs stay as faint marks, so the valley shows how you got better. Look at a capture first: if the marks make the night noisy, leave them out.

Paste into Claude Code:

```text
Do step 15 from docs/steps/5-full-game.md for the next place: [hill]. Do not move anything that changes the hiding places. After it run look-check and play the run once.
```

**Done when**

- [ ] You can stop the game anywhere and the picture is good enough for the store page.

## Step 16. Screens and three languages

Twenty short texts. The game itself needs no words.

**Claude Code**

- The menus use UI Toolkit. Its files are plain text, so Claude Code can write them safely, and it can join Arabic letters and write from right to left.
- Turn on **Advanced Text Generator** in Project Settings, UI Toolkit. Without it Arabic letters stay separate.
- In Arabic the whole menu is mirrored. Numbers stay as they are.
- The game picks the language of the browser. The title screen has a button to change it.
- The Chinese font file keeps only the characters we use. That turns several megabytes into a few kilobytes.

The texts are in `docs/game-design.md`.

**You**

- Check the Arabic yourself. Ask a Chinese speaker in the Discord to check the Chinese. I wrote it, and nobody has read it yet.
- Fonts that could work together: Baloo Bhaijaan 2 for English and Arabic, ZCOOL KuaiLe for Chinese. Both are free on Google Fonts. The key image decides.

**Things players do that break web games**

- They click outside the game or change the tab: pause and mute.
- They make the window small or very wide: the menu still fits.
- They reload the page: the best result is still there.
- They play with a gamepad, or with the sound off.
- They fall out of the world: back to the last hiding place, no house lost.
- They get sick from movement: switches for camera shake and flashes.

Paste into Claude Code:

```text
Do step 16 from docs/steps/5-full-game.md. Put all texts in one table with three columns. Show me every screen in English, Chinese and Arabic, at 1280 x 720 and at 800 x 600.
```

**Details for Claude Code**

- UI Toolkit: `-unity-text-generator: advanced` on the root, `LanguageDirection.RTL` for Arabic, dynamic font assets only.
- Texts live in one ScriptableObject with a key and three columns, filled from the table in `docs/game-design.md`. Unity’s Localization package is not needed for twenty texts, and it would load extra files on the web. Change that if the texts grow.
- Cut the Chinese font to the characters in the table with `pyftsubset`, and run it again when a text changes.
- Read the browser language with a small `.jslib` (`navigator.language`) if `Application.systemLanguage` gives a wrong answer.
- Save the best result with `PlayerPrefs` and call `Save()` right after the end screen appears.

**Done when**

- [ ] All screens are correct in three languages, and no letter shows as an empty box.
