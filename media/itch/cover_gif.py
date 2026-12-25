"""Makes cover.gif, the moving cover for itch.io (630 x 500, under 3 MB), out of seven pictures from the running game.

    uv run --with pillow python media/itch/cover_gif.py                    makes cover.gif from src/cover/
    uv run --with pillow python media/itch/cover_gif.py <folder>           first takes new pictures from that folder into src/cover/

The folder holds captures of one camera that does not move: a.png, b.png, c.png (the thing that follows is far, nearer, right
behind the rabbit) and act-NN.png (the rabbit looks behind itself). What the cover tells is the rule of the game:
every time you blink it is nearer, and it stands still while the rabbit looks at it.
"""
import os, sys
from PIL import Image, ImageDraw, ImageFilter

here = os.path.dirname(os.path.abspath(__file__))
src = os.path.join(here, "src", "cover")
W, H = 630, 500
DARK = (11, 33, 41)  # the dark edge of the logo: the closed eye
TURN = {"t1": "act-05.png", "t2": "act-08.png", "t3": "act-11.png", "t4": "act-14.png"}

if len(sys.argv) > 1:  # new captures: cut them to the shape of the cover and keep them, small, beside this script
    names = {"a": "a.png", "b": "b.png", "c": "c.png", **TURN}
    for name, file in names.items():
        picture = Image.open(os.path.join(sys.argv[1], file)).convert("RGB")
        w, h = picture.size
        wide = round(h * W / H)
        left = round((w - wide) * 0.72)  # to the right of the middle: the lit house is whole, the dark statue is only an edge, and the two toys stand under the logo
        picture.crop((left, 0, left + wide, h)).resize((W * 2, H * 2), Image.LANCZOS).save(os.path.join(src, name + ".webp"), quality=92)

logo = Image.open(os.path.join(here, "..", "..", "game", "Assets", "_Rei", "UI", "Pieces", "Logo_Night.png")).convert("RGBA")
logo = logo.resize((392, round(392 * logo.height / logo.width)), Image.LANCZOS)
logo_at = ((W - logo.width) // 2, 6)
# a soft dark patch behind the logo, or the letters fight with the statue and the giant
patch = Image.new("L", (W, H), 0)
ImageDraw.Draw(patch).ellipse((logo_at[0] - 40, logo_at[1] - 50, logo_at[0] + logo.width + 40, logo_at[1] + logo.height + 6), fill=150)
patch = patch.filter(ImageFilter.GaussianBlur(34))


def scene(name):
    picture = Image.open(os.path.join(src, name + ".webp")).convert("RGB").resize((W, H), Image.LANCZOS)
    return Image.composite(Image.new("RGB", (W, H), DARK), picture, patch)


def lids(picture, open_by):
    """The picture as an eye sees it that is open by this much (0 closed, 1 open): two lids that meet a little above the middle."""
    if open_by >= 1:
        return picture
    mask = Image.new("L", (W * 2, H * 2), 0)
    if open_by > 0:
        middle, half = H * 2 * 0.56, H * 2 * 0.5 * open_by
        points = [(x, middle - half * (1 - ((x - W) / (W * 1.02)) ** 2)) for x in range(0, W * 2 + 1, 8)]
        points += [(x, middle + half * 0.8 * (1 - ((x - W) / (W * 1.02)) ** 2)) for x in range(W * 2, -1, -8)]
        ImageDraw.Draw(mask).polygon(points, fill=255)
    mask = mask.resize((W, H), Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.2))
    return Image.composite(picture, Image.new("RGB", (W, H), DARK), mask)


def with_logo(picture):
    picture = picture.copy()
    picture.paste(logo, logo_at, logo)
    return picture


shots = {name: scene(name) for name in ("a", "b", "c", "t1", "t2", "t3", "t4")}
blink = lambda before, after: [(lids(shots[before], 0.42), 50), (lids(shots[before], 0), 120), (lids(shots[after], 0.42), 50)]
film = [(shots["a"], 1100)] + blink("a", "b") + [(shots["b"], 850)] + blink("b", "c") + [(shots["c"], 800)]
film += [(shots["t1"], 80), (shots["t2"], 80), (shots["t3"], 80), (shots["t4"], 1500)] + blink("t4", "a")
frames = [with_logo(picture) for picture, _ in film]

# one palette for all pictures, or the colors flicker
strip = Image.new("RGB", (W, H * 4))
for i, k in enumerate((0, 4, 8, 12)):
    strip.paste(frames[k], (0, H * i))
palette = strip.quantize(255, method=Image.Quantize.MEDIANCUT)
small = [f.quantize(palette=palette, dither=Image.Dither.NONE) for f in frames]
out = os.path.join(here, "cover.gif")
small[0].save(out, save_all=True, append_images=small[1:], duration=[t for _, t in film], loop=0, optimize=False)
size = os.path.getsize(out)
print(f"cover.gif: {len(small)} pictures, {sum(t for _, t in film) / 1000:.1f} s, {size / 1e6:.2f} MB")
assert size < 3_000_000, "itch.io takes a cover of 3 MB at most"
