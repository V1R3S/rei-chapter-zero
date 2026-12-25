"""Makes 0-blink.gif out of frames/. uv run --with pillow python media/itch/blink.py"""
import glob, os, shutil
from PIL import Image, ImageChops
here = os.path.dirname(os.path.abspath(__file__))
files = sorted(glob.glob(os.path.join(here, "frames", "*.png")))
pictures = [Image.open(f).convert("RGB") for f in files]
# one palette for all pictures, or the colors flicker
strip = Image.new("RGB", (960, 490 * 4))
for i, k in enumerate((0, 7, 14, 15)):
    strip.paste(pictures[k], (0, 490 * i))
palette = strip.quantize(240, method=Image.Quantize.MEDIANCUT)
# The color of the page (the corner of every picture) stays exactly as it is, or the GIF stands on the page as a box.
# Pillow sometimes takes a neighbour of a color, so the nearest neighbours become the color of the page too.
page, colors = pictures[0].getpixel((0, 0)), palette.getpalette()
for i in range(0, len(colors), 3):
    if max(abs(colors[i + k] - page[k]) for k in range(3)) < 6:
        colors[i:i + 3] = page
nearest = min(range(0, len(colors), 3), key=lambda i: sum((colors[i + k] - page[k]) ** 2 for k in range(3)))
colors[nearest:nearest + 3] = page  # always one place for it, also when nothing is that close
palette.putpalette(colors)
palette.load()
small = [p.quantize(palette=palette, dither=Image.Dither.NONE) for p in pictures]
for picture, small_one in zip(pictures, small):  # and where the page was, it is again
    other = ImageChops.difference(picture, Image.new("RGB", picture.size, page)).convert("L")
    small_one.paste(nearest // 3, (0, 0), other.point(lambda v: 255 if v == 0 else 0))
times = [int(f.rsplit("-", 1)[1][:-4]) * 10 for f in files]
small[0].save(os.path.join(here, "0-blink.gif"), save_all=True, append_images=small[1:], duration=times, loop=0, optimize=False)
done = Image.open(os.path.join(here, "0-blink.gif")).convert("RGB")
assert done.getpixel((0, 0)) == page, f"The GIF would stand on the page as a box: {done.getpixel((0, 0))} is not {page}"
shutil.rmtree(os.path.join(here, "frames"))
