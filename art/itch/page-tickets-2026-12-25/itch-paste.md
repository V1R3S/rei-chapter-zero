# itch.io page: what goes where

**State on 2026-12-25: redesigned in the look of the new menus. Nothing is uploaded.** The pictures come from tonight's captures (set 4). The short list to follow with your hands is `submission/itch-steps.md`. This page says what goes into each field and where every picture comes from.

All files are in `media/itch/`. **Open `media/itch/preview.html` first:** it shows the finished page. Three switches at the top show it with Custom CSS, with the screenshots at the side, and on a phone.

Claude cannot see the real itch.io. The names of the fields and their order are written from memory: if a field is called differently or stands somewhere else, the value stays the same.

## "Edit game", from top to bottom

| Field | What to paste or upload |
|---|---|
| Title | `Don't Look Away` |
| Project URL | `dont-look-away` at the end. If it is taken: `dont-look-away-game` |
| Short description or tagline | `The last bus leaves tonight. Don't look away.` |
| Classification | Games |
| Kind of project | HTML |
| Release status | Released |
| Pricing | No payments |
| Uploads, **first** | The Windows zip, `dont-look-away-windows.zip`. Tick "Windows". This is the main version |
| Uploads, **second** | The web zip, `dont-look-away-web.zip`. Tick "This file will be played in the browser" |
| Embed options | Embed in page, 960 x 540. Fullscreen button: on. Start by itself: off. Scrollbars: off. Mobile friendly: off, the game needs a keyboard |
| Description | See the next table |
| Genre | Adventure |
| Tags | `3d, stealth, horror, cute, atmospheric, short, singleplayer, unity` |
| AI disclosure | Yes: graphics, sound, text, code |
| Languages, if there is a field | English, Arabic, Chinese (Simplified) |
| Inputs, if there is a field | Keyboard, mouse |
| Average session, if there is a field | A few minutes |
| Community | Comments |
| Visibility | Draft, until everything in `submission/checklist.md` is ticked |
| Cover image | `cover.png` (630 x 500) |
| Trailer | Empty until there is one |
| Screenshots, in this order | `shot-1-village.jpg`, `shot-2-grass.jpg`, `shot-3-gorge.jpg`, `shot-4-cave.jpg`, `shot-5-friend.jpg`, `shot-6-bus.jpg` |

### Description, from top to bottom, everything centered

| # | What | How |
|---|---|---|
| 1 | `0-blink.gif` | Upload as a picture |
| 2 | The text in `description.html` | Paste. The three sentences are a small heading (Heading 3), the rest is normal text |
| 3 | `1-two-dangers.jpg` | Upload |
| 4 | `2-you.jpg` | Upload |
| 5 | `3-five-places.jpg` | Upload |
| 6 | `4-how-to-play.jpg` | Upload |
| 7 | `5-stuck.jpg` | Upload |
| 8 | `6-the-bus.jpg` | Upload |
| 9 | `7-credits.jpg` | Upload. It is the heading of the credits |
| 10 | The text in `credits.html` | Paste |

If the editor has a view for HTML (a `<>` button), paste the two html files there: then headings and links stay. **In the credits one red mark is still open:** which models were made with Tripo 3D. Today the true answer is "none yet".

If a picture has a field for a description (alt text), take the words from `preview.html`: they are there for people who cannot see it.

## "Edit theme"

| Field | Value |
|---|---|
| Background | `#0b2129` |
| Background 2 | `#0f2a33`, not see-through: every picture ends in exactly this color |
| Text | `#efe6cf` |
| Link | `#ffc24a` |
| Button | `#ffc24a` |
| Font | Lato |
| Banner | `banner.jpg` |
| Background image | `background.jpg`, repeated, centered |
| Screenshots | Hidden. The page is made for the full width, and five of the places are in it anyway. Beside the text also works, but then the right side is empty for most of the page |
| Custom CSS | Only if the field is there: everything in `custom.css` |

**Custom CSS is a bonus, not a need.** As far as Claude knows, itch.io unlocks it only when you ask its support for it. The page is finished without it. With it the page gets a hem, the buttons become golden tickets, and the screenshots and the download are sewn on too. The names of the parts in `custom.css` are from memory and were only tried in our preview.

## When the game has changed: make the pictures new

One command makes everything new, in about a minute:

`bash media/itch/remake.sh builds/next-level/progress/set-4`

It runs the steps below and stops when one fails. Each can also be run alone.

1. **Models** (`models.py`): photographs rabbit, twin and bus out of the finished `.fbx` files, in Blender. It warns when a bone or part it wants to turn, such as an ear, has a new name. Blender only hints at cloth, so the figures look plainer here than in the game.
2. **Captures** (`shots.py`): the list `SHOTS` at the top says which capture becomes which picture and how it is cut. New captures show the hero somewhere else: change the list. It names every capture it cannot find. Take captures without the display.
3. **Cloth** (`sheets.py`): sews sheets and tickets of any size from the pieces of the menus (`game/Assets/_Rei/UI/Pieces/`), and sews pictures onto them. Also the banner and the cover.
4. **Page** (`build.mjs`): writes on the cloth, draws all panels, screenshots and the frames of the GIF, and makes `preview.html`. After a change in a text only: `node media/itch/build.mjs preview`.
5. **GIF** (`blink.py`).
6. **Look at every picture** in `preview.html`, and **read every text again.** These depend on the game: rabbit and lanterns ("You"), the keys, the five places, "Stuck?", the stars, the credits.

### Which capture feeds which picture

The captures are in `builds/next-level/progress/set-4/` (private, not in Git).

| Capture | Where you see it |
|---|---|
| `1-village-walk-06.png` | "Two dangers", left |
| `1-village-walk-10.png` | `shot-1-village`, `share.jpg` |
| `2-high-grass-walk-13.png` | `shot-2-grass` |
| `3-gorge-walk-08.png` | `shot-3-gorge`, `readme-banner.jpg` |
| `4-cave-walk-05.png` | `shot-4-cave` |
| `4-cave-walk-18.png` | `shot-5-friend` |
| `5-road-walk-15.png` | `shot-6-bus` |
| `1-village-walk-02`, `2-high-grass-walk-04`, `3-gorge-walk-05`, `4-cave-walk-02`, `5-road-walk-07` | The five tickets of "Five places, one night" |
| `4-cave-walk-08.png` | `0-blink.gif`. The rabbit in it is painted away, the GIF puts its own there |

### Painted pictures

Khaled made these with ChatGPT on 2026-12-24. The originals are in `art/itch/`, and `sheets.py` adds hem and logo. They do not change with the game: when a figure looks different, paint them again with the prompts below and keep the file names.

| Original | Where you see it |
|---|---|
| `cover.png` | `cover.png` |
| `banner.png` (the same scene with more sky) | `banner.jpg` |
| `follower.png` | "Two dangers", right |
| `bus.png` | `6-the-bus` |

Never use them as screenshots: `shot-1` to `shot-6` stay real pictures of the game.

The page as it was before this redesign lies in `art/itch/page-of-2026-12-24/`. Delete it when you like the new one.

## Prompts for ChatGPT

All three are painted. Use them again only when the figures change.

Each prompt needs the named pictures as attachments, or the style will not match.

**1. Painted cover.** Attach `art/itch/cover.png`, `2-you.jpg`, `art/itch/follower.png`, `shot-1-village.jpg`.

> Use the attached pictures as exact references for the characters, colors and world. Paint the key art for a small 3D game, landscape, 1536 x 1024. A small ivory cloth rabbit with long hanging ears and brown stitches stands on a stone path in a mountain village at night, seen from the front at eye height, a little worried. Directly behind it stands a very tall, thin, dark charcoal rabbit made of torn cloth, one round white button eye, the other eye hanging on a thread, a stitched mouth, its head tilted. It leans over the small rabbit, which has not noticed it. Far behind them a stone giant sits between the mountains; its head is one round pale green lamp with a clear beam of light. One warm golden window on the left. Handmade toy world, big round crooked shapes, matte like painted clay, no shine, no black: the darkest color is deep teal #101e24. The small rabbit is the brightest thing. Warm gold only in the window, pale green only in the lamp. Keep the top 45 percent calm night sky for a logo. No text, no letters, no logo, no frame.

**2. Poster of the follower.** Attach `art/itch/follower.png`, `shot-4-cave.jpg`.

> Use the attached pictures as exact references. Landscape, 1536 x 1024. A dark cave corridor in deep teal and blue, seen through the eyes of someone who just turned around. At the end of the corridor stands a tall torn cloth rabbit, perfectly still, one round white button eye, the other hanging on a thread, head tilted, one hand half raised as if to wave. It is creepy and a little sad, not bloody. Behind it glows one cyan mushroom. In front, large and out of focus, the ear of a small ivory rabbit. Matte painted clay, simple big shapes, no black, no shine. No text, no letters, no frame.

**3. Group picture for the end of the page.** Attach `art/itch/bus.png` and `2-you.jpg`.

> Use the attached pictures as exact references for all characters. Landscape, 1536 x 1024. The inside of an old round bus at night, warm golden light. A mole with a hat, a mouse, an owl with a button eye, a hedgehog, a badger with a cap, a fox, a frog with a nightcap and a ram sit in the seats, each with a small glowing lantern on its lap. A small ivory cloth rabbit stands in the aisle and waves at us. One seat in the last row is empty and dark. Through the back window you see a small stone giant with a green lamp, far away. Toys made of cloth and painted clay, matte, round and crooked shapes, cozy with something slightly wrong. No text, no letters, no frame.
