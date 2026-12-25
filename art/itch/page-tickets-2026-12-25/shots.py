"""Prepares captures of the game for the itch.io page: all cut to 16:9, anything in the way painted over.
  uv run --with pillow --with numpy --with opencv-python-headless python media/itch/shots.py <folder with the captures> <where the pictures go>
New captures have other names or show the hero somewhere else? Change SHOTS. It says which capture it could not find."""
import os, sys
import cv2
import numpy as np
from PIL import Image

captures, out = sys.argv[1:3]
WIDE, TALL = 1440, 810  # 16:9, a little smaller than the captures (1448 x 815): nothing gets blown up

# picture: (capture,
#           how close: 1 is the whole capture, 1.2 is a fifth closer,
#           where the cut sits: from left (0) to right (1), from top (0) to bottom (1),
#           what is painted over in the cut picture: boxes as left, top, right, bottom in pixels of 1440 x 810)
SHOTS = {
    # the six screenshots, one winner in each
    "shot-village": ("1-village-walk-10", 1, 0.5, 0.5, []),
    "shot-grass": ("2-high-grass-walk-13", 1, 0.5, 0.5, []),
    "shot-gorge": ("3-gorge-walk-08", 1, 0.5, 0.5, []),
    "shot-cave": ("4-cave-walk-05", 1, 0.5, 0.5, []),
    "shot-friend": ("4-cave-walk-18", 1.42, 1, 0.97, []),
    "shot-bus": ("5-road-walk-15", 1, 0.5, 0.5, []),
    # the five tickets of "Five places, one night": other moments than the screenshots
    "village": ("1-village-walk-02", 1, 0.5, 0.5, []),
    "grass": ("2-high-grass-walk-04", 1, 0.5, 0.5, []),
    "gorge": ("3-gorge-walk-05", 1.12, 0.5, 0.35, []),
    "cave": ("4-cave-walk-02", 1.08, 0.75, 0.6, []),
    "road": ("5-road-walk-07", 1, 0.5, 0.5, []),
    # the left half of "Two dangers", and the whole game in one picture: the light searches, the rabbit stands in the shadow of the logs
    "light": ("1-village-walk-06", 1, 0.5, 0.5, []),
    # the cave of the moving picture, which puts its own rabbit there: the one in the capture is painted away
    "corridor": ("4-cave-walk-08", 1, 0.5, 0.5, [(676, 578, 768, 682)]),
}

missing = []
for name, (capture, close, x, y, boxes) in SHOTS.items():
    if len(sys.argv) > 3 and name not in sys.argv[3:]:
        continue
    path = os.path.join(captures, capture + ".png")
    if not os.path.exists(path):
        missing.append(f"{name}: {path}")
        continue
    picture = Image.open(path).convert("RGB")
    wide = min(picture.width, picture.height * WIDE / TALL) / close
    if abs(wide - WIDE) < 20:
        wide = WIDE  # cut, not scaled: every point stays as sharp as in the game
    tall = wide * TALL / WIDE
    left, top = round((picture.width - wide) * x), round((picture.height - tall) * y)
    picture = picture.crop((left, top, left + WIDE, top + TALL)) if wide == WIDE else picture.resize((WIDE, TALL), Image.Resampling.LANCZOS, box=(left, top, min(left + wide, picture.width), min(top + tall, picture.height)))
    picture = np.array(picture)
    if boxes:
        cover = np.zeros(picture.shape[:2], np.uint8)
        for left, top, right, bottom in boxes:
            cover[top:bottom, left:right] = 255
        picture = cv2.inpaint(picture, cover, 9, cv2.INPAINT_TELEA)
    Image.fromarray(picture).save(os.path.join(out, name + ".webp"), quality=94, method=6)
    print(name, "from", capture)
if missing:  # stop here, or the page is built with the old picture
    sys.exit("These captures are missing. Change SHOTS:\n  " + "\n  ".join(missing))
