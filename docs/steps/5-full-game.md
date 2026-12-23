# Gate 5: The whole game

Rewritten on 2026-12-24. The old version described one valley that you played four times. In these files "you" is Khaled. The numbers are in `docs/game-design.md`.

## Step 15. Build the five places

Built in the night to 2026-12-24: village, high grass, gorge, cave, road, the bus and the drive out.

**The recipe**

- **The blocks stay.** They are invisible and keep doing the collisions and the hiding. The art stands on top and has the same size, or dark is no longer safe.
- **Every place is different** in outline, ground, rhythm, landmark, light and way of hiding: the table in `docs/art-bible.md`.
- **One view you remember and one small story** for each place, told only by its things: `docs/assets-wanted.md`, lines "Stories".
- **Nothing twice next to each other.** If a model repeats, it has another size, angle or neighbour for a reason.
- **Raised ground is green, the way is lighter, the edge is lighter.** So you see where you can stand.
- **After each place:** `Map.Links()`, `Map.Logic()`, the careful and the clumsy player, then a critic who plays it (`docs/plan.md`).

**Done when**

- [x] All five places, the bus and the ending stand without grey cubes, and the virtual player finishes them.
- [ ] A critic finds nothing serious in any place.
- [ ] You can stop the game anywhere and the picture is good enough for the store page. **Waiting for Khaled**

## Step 16. Screens and three languages

- All texts are in `Texts.cs` in three columns: English, Arabic, Simplified Chinese. The title and the pause have buttons to change the language.
- Arabic is written from right to left with joined letters, and the whole menu is mirrored.
- The Chinese font file keeps only the characters we use. Run `Map.Fonts()` again when a Chinese text changes.
- Fonts: Baloo Bhaijaan 2 and ZCOOL KuaiLe, both from Google Fonts with an open license.

**Things players do that break web games**

- They click outside the game or change the tab: the game pauses.
- They make the window small or very wide: the menu still fits.
- They reload the page: the best result is still there.
- They fall out of the world: back to the last safe place, no house lost.

**Done when**

- [x] Title and pause are correct in all three languages, and no letter shows as an empty box (looked at in pictures).
- [ ] The same for the end screen and at 800 x 600.
- [ ] A native reader has read the Arabic and the Chinese. **Waiting for Khaled**
