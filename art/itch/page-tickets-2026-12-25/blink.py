"""Makes 0-blink.gif out of frames/. uv run --with pillow python media/itch/blink.py"""
import glob, os, shutil
from PIL import Image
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
palette.putpalette(colors)
palette.load()
small = [p.quantize(palette=palette, dither=Image.Dither.NONE) for p in pictures]
times = [int(f.rsplit("-", 1)[1][:-4]) * 10 for f in files]
small[0].save(os.path.join(here, "0-blink.gif"), save_all=True, append_images=small[1:], duration=times, loop=0, optimize=False)
shutil.rmtree(os.path.join(here, "frames"))
