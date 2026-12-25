# itch.io: the steps, one by one

For Khaled. The page is already on itch.io, with the design he chose on 2026-12-25 (cream frames, cards side by side). He set it to public that day. It has no game file yet.
All files are in `media/itch/`. Open `media/itch/preview.html` first: the page should look like that.
What goes into each field, and why: `submission/itch-paste.md`.

## A. Bring the page up to date

**The description is done** (Khaled, 2026-12-25): steps 1, 2, 3 and 5. They stay here for the next time.

1. **Description:** delete the pictures "You", "The giant" and "Your old friend". Upload `1-characters.jpg` in their place.
2. **Description:** replace two pictures with the new files of the same name: `4-five-places.jpg` and `5-how-to-play.jpg`.
3. **Description:** replace `0-blink.gif`. The cave looks like the game again.
4. **Screenshots:** delete the old ones. Upload, in this order: `shot-1-village.jpg`, `shot-2-grass.jpg`, `shot-3-gorge.jpg`, `shot-4-cave.jpg`, `shot-5-friend.jpg`, `shot-6-bus.jpg`.
5. **Credits:** paste the whole text of `credits.html` again and add the links. It is new since 2026-12-25: it names the Tripo models and says that more are planned. Which AI tool did what stands in the box "Statement of AI usage" (text in `submission/itch-paste.md`), not in the description.
6. **Save.** Leave the visibility as it is.

`6-stuck.jpg`, `7-the-bus.jpg`, the banner, the cover, the background and the other texts stay.

The order in the description: `0-blink.gif`, the text of `description.html`, `1-characters.jpg`, `4-five-places.jpg`, `5-how-to-play.jpg`, `6-stuck.jpg`, `7-the-bus.jpg`, `8-requirements.jpg`, the text of `credits.html`. There are no numbers 2 and 3: they were the old cards.

## B. When the game is finished

1. The game changed since 2026-12-25? Make the pictures new: `bash media/itch/remake.sh <folder with the newest captures>`. Look at every picture in `preview.html`.
2. **Credits:** `credits.html` changes when a new Tripo model stands in the game (its name and the numbers) Paste the text again. When the voices are in, "will be made" becomes "were made" in the "Statement of AI usage".
3. Pack two zips:
   - `dont-look-away-windows.zip`: everything in `builds/windows/`, except the folder whose name ends in `DontShipItWithYourGame`.
   - `dont-look-away-web.zip`: everything in `builds/web/`. `index.html` must lie at the top of the zip, not inside a folder.
4. **Uploads:** the web zip, tick "This file will be played in the browser". The Windows zip, tick "Windows".
5. **Embed options:** embed in page, 960 x 540, fullscreen button on, everything else off.

## C. Check, when the game is on the page

1. No picture may stand in a box. If one does, Background 2 is not exactly `#0f2a33`, or it is see-through.
2. Click all links.
3. Press "Run game" and play a minute. Hold the right mouse button: no menu of the browser may open.
4. Download the Windows zip, unpack it and start it.
5. Look at the page on a phone.
6. Go on with `submission/checklist.md`. The page itself is public already.

## Good to know

- **`8-requirements.jpg` is new since 2026-12-25:** "Minimum" and "Recommended" above, "In browser" and "On Windows" below. Khaled asked for it as a picture, with these words and without the word "estimate". Upload it under `7-the-bus.jpg`. The numbers were measured on one strong computer only: when a laptop was tested, change them in `media/itch/build.mjs`, in the README and in `submission/itch-paste.md`, then `node media/itch/build.mjs 8-req`. There is no Mac version: the Unity here has no Mac module, and without a Mac nobody could test or sign it.

- **Four pictures are painted** (the still cover `cover.png`, banner, your old friend, the bus). When the rabbit or the twin gets a new model, they must be painted again (prompts in `submission/itch-paste.md`).
- **The figures** (rabbit, twin, bus) are photographed in Blender and look plainer than in the game.
- **The README on GitHub shows nine of these files** straight from `media/itch/`: `banner.jpg`, `cover.gif`, `1-characters.jpg` and the six `shot-` pictures. New pictures show up there by themselves after the next push. A file with a new name needs a change in `README.md`.
- **`readme-banner.png` and `share.jpg`** are proposals. They are not in use.
- **`cover.gif` is the cover on itch.io** since 2026-12-25: a moving picture (630 x 500, 1.4 MB, five seconds), filmed in the running game. Every time the picture blinks the thing is nearer, and it stands still while the rabbit looks behind itself. `cover.png` is the still one, for places that take no moving picture. It is made by `cover_gif.py` from the seven pictures in `src/cover/`.
- **The other design** (stitched cloth and tickets, made the same night) is kept in `art/itch/page-tickets-2026-12-25/`, with its own steps. Delete it when nobody wants it any more.
