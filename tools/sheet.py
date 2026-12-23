"""Puts pictures side by side into one, so a series can be judged at one glance.

    blender -b --factory-startup -P tools/sheet.py -- out.png columns width picture picture ...
"""
import os
import sys
import bpy
import numpy as np

out, cols, wide, *files = sys.argv[sys.argv.index("--") + 1:]
cols, wide = int(cols), int(wide)
tiles = []
for f in files:
    im = bpy.data.images.load(os.path.abspath(f))
    im.scale(wide, max(1, int(im.size[1] * wide / im.size[0])))
    tiles.append(np.array(im.pixels[:], dtype=np.float32).reshape(im.size[1], wide, 4)[::-1])
high = max(t.shape[0] for t in tiles)
rows = (len(tiles) + cols - 1) // cols
sheet = np.ones((rows * high, cols * wide, 4), dtype=np.float32)
for i, t in enumerate(tiles):
    y, x = i // cols * high, i % cols * wide
    sheet[y:y + t.shape[0], x:x + wide] = t
o = bpy.data.images.new("sheet", sheet.shape[1], sheet.shape[0])
o.pixels = sheet[::-1].ravel()
o.filepath_raw, o.file_format = os.path.abspath(out), "PNG"
o.save()
