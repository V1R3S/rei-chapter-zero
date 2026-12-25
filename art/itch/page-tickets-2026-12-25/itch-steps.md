# itch.io: the steps, one by one

For Khaled. Nothing is online yet. Do this when the game is finished.
All files are in `media/itch/`. The page should look like `media/itch/preview.html`: open it first and keep it beside you.
What goes into each field, and why: `submission/itch-paste.md`.

## Before you start

1. The game changed since 2026-12-25? Make the pictures new: `bash media/itch/remake.sh <folder with the newest captures>`. Then look at every picture in `preview.html`.
2. In `media/itch/credits.html`, fill in the red mark `TODO-FILL`: the names of the models you made with Tripo 3D. If there are none, leave "none yet." and delete the mark.
3. Pack two zips:
   - `dont-look-away-windows.zip`: everything in `builds/windows/`, except the folder whose name ends in `DontShipItWithYourGame`.
   - `dont-look-away-web.zip`: everything in `builds/web/`. `index.html` must lie at the top of the zip, not inside a folder.

   On 2026-12-24 they had 110 MB and 63 MB. New builds are being made: measure again. If the jam wants one file under 100 MB, it is the web zip.

## A. "Edit game"

1. **Title:** `Don't Look Away`
2. **Project URL:** `dont-look-away`
3. **Short description:** `The last bus leaves tonight. Don't look away.`
4. **Kind of project:** HTML. **Release status:** Released. **Pricing:** No payments.
5. **Uploads, in this order:**
   1. `dont-look-away-windows.zip`, tick "Windows". This is the main version.
   2. `dont-look-away-web.zip`, tick "This file will be played in the browser".
6. **Embed options:** embed in page, 960 x 540, fullscreen button on, everything else off.
7. **Description,** centered, from top to bottom:
   1. Picture `0-blink.gif`
   2. The text of `description.html`
   3. Pictures `1-two-dangers.jpg`, `2-you.jpg`, `3-five-places.jpg`, `4-how-to-play.jpg`, `5-stuck.jpg`, `6-the-bus.jpg`, `7-credits.jpg`
   4. The text of `credits.html`

   If the editor has an HTML view (a `<>` button), paste the two html files there: then the links stay links.
8. **Genre:** Adventure
9. **Tags:** `3d, stealth, horror, cute, atmospheric, short, singleplayer, unity`
10. **AI disclosure:** Yes: graphics, sound, text, code
11. **Cover image:** `cover.png`
12. **Screenshots,** in this order: `shot-1-village.jpg`, `shot-2-grass.jpg`, `shot-3-gorge.jpg`, `shot-4-cave.jpg`, `shot-5-friend.jpg`, `shot-6-bus.jpg`
13. **Save it as a draft.** Do not make it public yet.

## B. "Edit theme"

Open the saved page and choose "Edit theme" at the top.

| Field | Value |
|---|---|
| Background | `#0b2129` |
| Background 2 | `#0f2a33`, not see-through |
| Text | `#efe6cf` |
| Link | `#ffc24a` |
| Button | `#ffc24a` |
| Font | Lato |
| Banner | `banner.jpg` |
| Background image | `background.jpg`, repeated |
| Screenshots | Hidden |
| Custom CSS | Only if you see this field: paste all of `custom.css` |

The editor may call the first two "BG" and "BG2". No field for Custom CSS? Then the page is finished as it is. If you want it, ask the support of itch.io to unlock it for your account, and send them the link to the draft.

## C. Check

1. Hold the page beside `preview.html`. No picture may stand in a box: each one ends in the color of the page. If you see a box, Background 2 is not exactly `#0f2a33`, or it is see-through.
2. No red mark and no `TODO-FILL` in the credits. Click all links.
3. Press "Run game" and play a minute. Hold the right mouse button: no menu of the browser may open.
4. Download the Windows zip, unpack it and start it.
5. Look at the page on a phone.
6. Then go on with `submission/checklist.md`.

## Not final yet

- **Claude has never seen the real itch.io page.** The names of the fields, the width of the page and the names in `custom.css` are from memory. The preview is close, not exact.
- **Four pictures are painted** (cover, banner, your old friend, the bus). When the rabbit or the twin gets a Tripo model, they must be painted again (prompts in `submission/itch-paste.md`).
- **The figures** (rabbit, twin, bus) are photographed in Blender and look plainer than in the game. With new models the bone names in `media/itch/models.py` may have to change.
- **`shot-5-friend.jpg`** shows the twin as it is tonight, and it is dark. If the twin changes, take this capture again first.
- **"Free. A few minutes long. The Windows download looks best ..."** in `description.html` is a proposal by Claude: the texts of the page are Khaled's.
- **The words on the play button** ("Wake up" in `submission/itch-page.md`) are not in these steps: Claude does not know a field for them.
- **`0-blink.gif` has 1.2 MB.** If the editor refuses it, say so: it can be made smaller.
- **`readme-banner.jpg` and `share.jpg`** are proposals for the README and the website. They are not in use.
- **The long block for itch.io in `submission/credits-to-paste.md`** is not needed any more: `credits.html` has every name and link. The blocks for the jam form and the video still are.
