# itch.io: the steps, one by one

For Khaled. The page is already on itch.io, with the design he chose on 2026-12-25 (cream frames, cards side by side).
All files are in `media/itch/`. Open `media/itch/preview.html` first: the page should look like that.
What goes into each field, and why: `submission/itch-paste.md`.

## A. Bring the page up to date

1. **Description:** delete the pictures "You", "The giant" and "Your old friend". Upload `1-characters.jpg` in their place.
2. **Description:** replace two pictures with the new files of the same name: `4-five-places.jpg` and `5-how-to-play.jpg`.
3. **Description:** replace `0-blink.gif`. The cave looks like the game again.
4. **Screenshots:** delete the old ones. Upload, in this order: `shot-1-village.jpg`, `shot-2-grass.jpg`, `shot-3-gorge.jpg`, `shot-4-cave.jpg`, `shot-5-friend.jpg`, `shot-6-bus.jpg`.
5. **Credits:** after "the logo," add "the pieces of the menus,". The new menus are made from a ChatGPT picture.
6. **Save.** Leave the visibility as it is.

`6-stuck.jpg`, `7-the-bus.jpg`, the banner, the cover, the background and the other texts stay.

The order in the description: `0-blink.gif`, the text of `description.html`, `1-characters.jpg`, `4-five-places.jpg`, `5-how-to-play.jpg`, `6-stuck.jpg`, `7-the-bus.jpg`, the text of `credits.html`. There are no numbers 2 and 3: they were the old cards.

## B. When the game is finished

1. The game changed since 2026-12-25? Make the pictures new: `bash media/itch/remake.sh <folder with the newest captures>`. Look at every picture in `preview.html`.
2. **Credits:** the last text of `credits.html` has a new sentence since 2026-12-25: the 23 models in the game that were made with Tripo 3D, by name. Paste the text again. Every new Tripo model adds its name there.
3. Pack two zips:
   - `dont-look-away-windows.zip`: everything in `builds/windows/`, except the folder whose name ends in `DontShipItWithYourGame`.
   - `dont-look-away-web.zip`: everything in `builds/web/`. `index.html` must lie at the top of the zip, not inside a folder.
4. **Uploads:** the web zip, tick "This file will be played in the browser". The Windows zip, tick "Windows".
5. **Embed options:** embed in page, 960 x 540, fullscreen button on, everything else off.

## C. Check, then make it public

1. No picture may stand in a box. If one does, Background 2 is not exactly `#0f2a33`, or it is see-through.
2. Click all links.
3. Press "Run game" and play a minute. Hold the right mouse button: no menu of the browser may open.
4. Download the Windows zip, unpack it and start it.
5. Look at the page on a phone.
6. Go on with `submission/checklist.md`. Making the page public is the last step.

## Good to know

- **Four pictures are painted** (cover, banner, your old friend, the bus). When the rabbit or the twin gets a new model, they must be painted again (prompts in `submission/itch-paste.md`).
- **The figures** (rabbit, twin, bus) are photographed in Blender and look plainer than in the game.
- **The README on GitHub shows eight of these files** straight from `media/itch/`: `banner.jpg`, `1-characters.jpg` and the six `shot-` pictures. New pictures show up there by themselves after the next push. A file with a new name needs a change in `README.md`.
- **`readme-banner.png` and `share.jpg`** are proposals. They are not in use.
- **`cover.gif` is a proposal too:** a moving cover (630 x 500, 1.4 MB, five seconds), filmed in the running game. Every time the picture blinks the thing is nearer, and it stands still while the rabbit looks behind itself. To use it, upload it as "Cover image" in place of `cover.png`. It is made by `cover_gif.py` from the seven pictures in `src/cover/`.
- **The other design** (stitched cloth and tickets, made the same night) is kept in `art/itch/page-tickets-2026-12-25/`, with its own steps. Delete it when nobody wants it any more.
