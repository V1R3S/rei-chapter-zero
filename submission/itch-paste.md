# itch.io page: what goes where

**State on 2026-12-25: the page is on itch.io, and Khaled set it to public that day. It has no game file yet. Khaled keeps the design with the cream frames; the cards now stand side by side.** The pictures come from the captures of set 4. **New since 2026-12-26, because the glide is gone: `4-five-places.jpg`, `5-how-to-play.jpg` and `shot-3-gorge.jpg`. Upload these three again. No text to paste has changed.** The short list to follow with your hands is `submission/itch-steps.md`. This page says what goes into each field and where every picture comes from.

All files are in `media/itch/`. **Open `media/itch/preview.html` first:** it shows the finished page.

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
| Statement of AI usage (the box under the four ticks; itch.io shows it on the page) | ChatGPT painted the logo, the pieces of the menus, four pictures on this page (cover, banner, your old friend, the bus), the first concept pictures, and the pictures that became 3D models. Tripo Studio turned those pictures into 3D models: 39 so far, 23 of them stand in the game, and more are planned. Each one is shown with its picture and its link in our repository: github.com/V1R3S/rei-chapter-zero/blob/main/tripo/README.md . Claude wrote most of the code, the texts, and the scripts that build our own models and the sounds, and arranged the pictures on this page. The voices in the game, in the gameplay video and in the trailer for Chapter One will be made with ElevenLabs. The idea, the story and every final decision are Khaled's. **Until the voices are in it says "will be made". Then: "were made".** Khaled chose on 2026-12-25 to keep the AI text here and not in the description. |
| Languages, if there is a field | English, Arabic, Chinese (Simplified) |
| Inputs, if there is a field | Keyboard, mouse |
| Average session, if there is a field | A few minutes |
| Community | Comments |
| Visibility | Public. Khaled set it to public on 2026-12-25, before the game is on the page |
| Cover image | `cover.gif` (630 x 500), the moving cover, in use since 2026-12-25. The still one is `cover.png` |
| Trailer | Empty until there is one |
| Screenshots, in this order | `shot-1-village.jpg`, `shot-2-grass.jpg`, `shot-3-gorge.jpg`, `shot-4-cave.jpg`, `shot-5-friend.jpg`, `shot-6-bus.jpg` |

### Description, from top to bottom, everything centered

| # | What | How |
|---|---|---|
| 1 | `0-blink.gif` | Upload as a picture |
| 2 | The text in `description.html` | Type or paste it as normal text |
| 3 | `1-characters.jpg` | Upload |
| 4 | `4-five-places.jpg` | Upload |
| 5 | `5-how-to-play.jpg` | Upload |
| 6 | `6-stuck.jpg` | Upload |
| 7 | `7-the-bus.jpg` | Upload |
| 8 | The text in `credits.html` | Type or paste it as normal text, then add the links by hand |

There are no numbers 2 and 3: they were the old cards, now all in `1-characters.jpg`.

## How to start it, and what it needs

To paste when the game is on the page: under the credits, and into the jam form if the Windows zip goes in there. For us only, not for the page: the game was measured on one strong computer (RTX 3080), so correct the numbers after the test on an ordinary laptop. Khaled does not want the word "estimate" on the page (2026-12-25).

```text
In your browser: a desktop or laptop computer with a keyboard and a mouse, and a current Chrome, Edge or Firefox. Phones and tablets do not work. Open the page, click "Run game", wait until it has loaded, then click the fullscreen button in the corner.

On Windows: download the zip, unpack it (right-click, "Extract all") and double-click DontLookAway.exe. The first time, Windows may say "Windows protected your PC", because the game is not signed: click "More info", then "Run anyway".

Minimum: Windows 10 or 11, 64-bit. A processor with four cores, 8 GB of memory, graphics from about 2016 or newer with DirectX 11 (for example Intel UHD 620 or GeForce GTX 750 Ti) and 500 MB of free space.

Recommended: the same, with a graphics card like the GeForce GTX 1060 or better.
```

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
| Background image | `background.png`, repeated, centered |
| Screenshots | At the side, as the page is now |

## When the game has changed: make the pictures new

One command makes everything new, in about a minute:

`bash media/itch/remake.sh builds/next-level/progress/set-4`

It runs the steps below and stops when one fails. Each can also be run alone.

1. **Models** (`models.py`): photographs rabbit, twin and bus out of the finished `.fbx` files, in Blender. It warns when a bone or part it wants to turn, such as an ear, has a new name. Blender only hints at cloth, so the figures look plainer here than in the game.
2. **Captures** (`shots.py`): the list `SHOTS` at the top says which capture becomes which picture and how it is cut. New captures show the hero somewhere else: change the list. It names every capture it cannot find. Take captures without the display.
3. **Page** (`build.mjs`): draws all panels, screenshots and the frames of the GIF. Only some of them: `node media/itch/build.mjs <part of the name>`.
4. **GIF** (`blink.py`). It stops when the GIF would stand on the page as a box.
5. **Look at every picture** in `preview.html`, and **read every text again.** These depend on the game: the rabbit ("You"), the keys, the five places, "Stuck?", the credits.

### Which capture feeds which picture

The captures are in `builds/next-level/progress/set-4/` (private, not in Git).

| Capture | Where you see it |
|---|---|
| `1-village-walk-10.png` | `shot-1-village`, the first of the five places, blurred behind "You" |
| `2-high-grass-walk-13.png` | `shot-2-grass` |
| `3-gorge-walk-08.png` | It was `shot-3-gorge`, the third place, with the glide. Since 2026-12-26 that picture and the gorge on the card of the five places come from a capture of the new gorge, and the cave on that card from a new capture with the three figures. The old two are kept as `media/itch/src/shot-gorge-glide.webp` and `cave-before.webp` |
| `4-cave-walk-05.png` | `shot-4-cave` |
| `4-cave-walk-18.png` | `shot-5-friend` |
| `5-road-walk-15.png` | `shot-6-bus` |
| `2-high-grass-walk-04`, `4-cave-walk-02`, `5-road-walk-07` | The second, fourth and fifth place. The grass is also blurred behind the giant |
| `1-village-walk-02.png` | `share.jpg` |
| `1-village-walk-06.png` | `readme-banner.png` |
| `4-cave-walk-08.png` | `0-blink.gif`. The rabbit in it is painted away, the GIF puts its own there |

### Painted pictures

Khaled made these with ChatGPT on 2026-12-24. The originals are in `art/itch/`. They do not change with the game: when a figure looks different, paint them again with the prompts below and keep the file names.

| Original | Where you see it |
|---|---|
| `cover.png` | `cover.png` |
| `banner.png` (the same scene with more sky) | `banner.jpg` |
| `follower.png` | "Your old friend" in `1-characters` |
| `bus.png` | `7-the-bus` |

Never use them as screenshots: `shot-1` to `shot-6` stay real pictures of the game.

The other design of the same night (stitched cloth and tickets) lies in `art/itch/page-tickets-2026-12-25/`. Delete it when nobody wants it any more.

## Prompts for ChatGPT

All three are painted. Use them again only when the figures change.

Each prompt needs the named pictures as attachments, or the style will not match.

**1. Painted cover.** Attach `art/itch/cover.png`, `1-characters.jpg`, `art/itch/follower.png`, `shot-1-village.jpg`.

> Use the attached pictures as exact references for the characters, colors and world. Paint the key art for a small 3D game, landscape, 1536 x 1024. A small ivory cloth rabbit with long hanging ears and brown stitches stands on a stone path in a mountain village at night, seen from the front at eye height, a little worried. Directly behind it stands a very tall, thin, dark charcoal rabbit made of torn cloth, one round white button eye, the other eye hanging on a thread, a stitched mouth, its head tilted. It leans over the small rabbit, which has not noticed it. Far behind them a stone giant sits between the mountains; its head is one round pale green lamp with a clear beam of light. One warm golden window on the left. Handmade toy world, big round crooked shapes, matte like painted clay, no shine, no black: the darkest color is deep teal #101e24. The small rabbit is the brightest thing. Warm gold only in the window, pale green only in the lamp. Keep the top 45 percent calm night sky for a logo. No text, no letters, no logo, no frame.

**2. Poster of the follower.** Attach `art/itch/follower.png`, `shot-4-cave.jpg`.

> Use the attached pictures as exact references. Landscape, 1536 x 1024. A dark cave corridor in deep teal and blue, seen through the eyes of someone who just turned around. At the end of the corridor stands a tall torn cloth rabbit, perfectly still, one round white button eye, the other hanging on a thread, head tilted, one hand half raised as if to wave. It is creepy and a little sad, not bloody. Behind it glows one cyan mushroom. In front, large and out of focus, the ear of a small ivory rabbit. Matte painted clay, simple big shapes, no black, no shine. No text, no letters, no frame.

**3. Group picture for the end of the page.** Attach `art/itch/bus.png` and `1-characters.jpg`.

> Use the attached pictures as exact references for all characters. Landscape, 1536 x 1024. The inside of an old round bus at night, warm golden light. A mole with a hat, a mouse, an owl with a button eye, a hedgehog, a badger with a cap, a fox, a frog with a nightcap and a ram sit in the seats, each with a small glowing lantern on its lap. A small ivory cloth rabbit stands in the aisle and waves at us. One seat in the last row is empty and dark. Through the back window you see a small stone giant with a green lamp, far away. Toys made of cloth and painted clay, matte, round and crooked shapes, cozy with something slightly wrong. No text, no letters, no frame.
