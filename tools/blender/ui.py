"""Paints the small pieces of the menus that are not on Khaled's sheet: the button on a thread of a slider, and the logo in the colors of the night.
The sheets, the tickets, the lanterns and the seam come from art/ui/menu-kit.webp: tools/ui-kit.py cuts them out.

    blender -b --factory-startup -P tools/blender/ui.py

The menus belong to the same world as the game: cloth, stitches, brass, wet wood, lantern light. The cloth, the wood and the metal are the
same CC0 textures from Poly Haven that the world is made of (art/textures/raw/, see art/textures/sources.csv). Everything else is drawn here.
The pictures go to game/Assets/_Rei/UI/Pieces/. Screens.uss stretches them (the numbers of the edges are in its comments).
"""
import math, os, sys
import bpy
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
RAW = os.path.join(ROOT, "art", "textures", "raw")
OUT = os.path.join(ROOT, "game", "Assets", "_Rei", "UI", "Pieces")


def hexa(h):
    h = h.lstrip("#")
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)], dtype=np.float32)


def load(folder, name, size):
    """A raw texture as numbers from 0 to 1, repeated to the size we need."""
    path = os.path.join(RAW, folder, name)
    path = path + ".jpg" if os.path.exists(path + ".jpg") else path + ".png"
    im = bpy.data.images.load(path)
    im.colorspace_settings.name = "Non-Color"
    im.scale(512, 512)
    a = np.array(im.pixels[:], dtype=np.float32).reshape(512, 512, 4)[::-1, :, :3]
    bpy.data.images.remove(im)
    h, w = size
    return np.tile(a, (h // 512 + 1, w // 512 + 1, 1))[:h, :w]


def save(name, rgba):
    os.makedirs(OUT, exist_ok=True)
    rgba = np.clip(rgba, 0, 1).astype(np.float32)
    im = bpy.data.images.new(name, rgba.shape[1], rgba.shape[0], alpha=True)
    im.colorspace_settings.name = "Non-Color"
    im.alpha_mode = "STRAIGHT"
    im.pixels = rgba[::-1].ravel()
    im.filepath_raw, im.file_format = os.path.join(OUT, name + ".png"), "PNG"
    im.save()
    print("wrote", name, rgba.shape[1], "x", rgba.shape[0])


def grid(h, w):
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    return x + 0.5, y + 0.5


def box(x, y, w, h, x0, y0, x1, y1, r):
    """How far a point is inside a box with round corners: plus inside, minus outside, in pixels."""
    cx, cy, hx, hy = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2 - r, (y1 - y0) / 2 - r
    qx, qy = np.abs(x - cx) - hx, np.abs(y - cy) - hy
    return -(np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r)


def along(x, y, x0, y0, x1, y1, r):
    """Pixels walked around a box with round corners, from its top left. For stitches."""
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    hx, hy = (x1 - x0) / 2 - r, (y1 - y0) / 2 - r
    px, py = x - cx, y - cy
    quarter = math.pi * r / 2
    top, side = 2 * hx, 2 * hy
    out = np.zeros_like(x)
    right, left, up, down = px > hx, px < -hx, py < -hy, py > hy
    mid_x, mid_y = ~right & ~left, ~up & ~down
    out = np.where(up & mid_x, px + hx, out)
    out = np.where(right & mid_y, top + quarter + py + hy, out)
    out = np.where(down & mid_x, top + 2 * quarter + side + hx - px, out)
    out = np.where(left & mid_y, 2 * top + 3 * quarter + side + hy - py, out)
    for sx, sy, base, a0 in ((1, -1, top, -math.pi / 2), (1, 1, top + quarter + side, 0), (-1, 1, 2 * top + 2 * quarter + side, math.pi / 2), (-1, -1, 2 * top + 3 * quarter + 2 * side, math.pi)):
        corner = (np.sign(px) == sx) & (np.sign(py) == sy) & (np.abs(px) > hx) & (np.abs(py) > hy)
        ang = np.arctan2(py - sy * hy, px - sx * hx)
        turn = np.mod(ang - a0, 2 * math.pi)
        out = np.where(corner, base + turn * r, out)
    return out


def soft(d, edge=1.2):
    return np.clip(d / edge + 0.5, 0, 1)


def noise(h, w, cells, seed):
    rnd = np.random.default_rng(seed)
    g = rnd.random((cells + 1, cells + 1)).astype(np.float32)
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    u, v = x / w * cells, y / h * cells
    i, j = np.minimum(u.astype(int), cells - 1), np.minimum(v.astype(int), cells - 1)
    fu, fv = u - i, v - j
    fu, fv = fu * fu * (3 - 2 * fu), fv * fv * (3 - 2 * fv)
    return g[j, i] * (1 - fu) * (1 - fv) + g[j, i + 1] * fu * (1 - fv) + g[j + 1, i] * (1 - fu) * fv + g[j + 1, i + 1] * fu * fv








def knob(name, lit):
    """The handle of a slider: a button with four holes, like the rabbit's eyes. It runs on a thread."""
    s = 72
    x, y = grid(s, s)
    r = np.hypot(x - s / 2, y - s / 2)
    body = soft(31 - r, 1.3)
    base = hexa("#ffb445") if lit else hexa("#d9c9a3")
    rgb = base * (0.80 + 0.25 * np.clip((s / 2 - y) / s + 0.5, 0, 1))[..., None] * np.ones((s, s, 3), np.float32)
    rgb *= (1 - 0.30 * np.clip(1 - np.abs(r - 23) / 2.2, 0, 1))[..., None]      # the groove of the rim
    rgb *= (1 - 0.35 * np.clip((r - 26) / 5, 0, 1))[..., None]
    for hx, hy in ((-8, -8), (8, -8), (-8, 8), (8, 8)):
        hole = soft(4.2 - np.hypot(x - s / 2 - hx, y - s / 2 - hy), 1.0)
        rgb = rgb * (1 - hole[..., None]) + hexa("#1a1410") * hole[..., None]
    for a, b in (((-8, -8), (8, 8)), ((8, -8), (-8, 8))):                         # the cross of thread that holds it
        t = np.clip(((x - s / 2 - a[0]) * (b[0] - a[0]) + (y - s / 2 - a[1]) * (b[1] - a[1])) / 512, 0, 1)
        dist = np.hypot(x - s / 2 - a[0] - t * (b[0] - a[0]), y - s / 2 - a[1] - t * (b[1] - a[1]))
        line = soft(1.8 - dist, 0.9)
        rgb = rgb * (1 - line[..., None]) + hexa("#8a1f26") * line[..., None]
    shadow = soft(33 - np.hypot(x - s / 2, y - s / 2 - 3), 3.0) * 0.5
    alpha = np.maximum(body, shadow * (1 - body))
    save(name, np.dstack([rgb * body[..., None], alpha]))


def thread(name):
    """The track of a slider: a thread sewn through the cloth, in and out."""
    w, h = 256, 20
    x, y = grid(h, w)
    line = soft(2.6 - np.abs(y - h / 2 + np.sin(x / 9.0) * 0.7), 1.0) * (np.mod(x, 32) < 23)
    hole = soft(2.4 - np.hypot(np.mod(x, 32) - 27.5, y - h / 2), 1.0)
    rgb = np.ones((h, w, 3), np.float32) * hexa("#e6d9bd") * (0.85 + 0.15 * np.sin(x / 1.7)[..., None])
    rgb = rgb * line[..., None] + hexa("#0c1a20") * (hole * (1 - line))[..., None]
    save(name, np.dstack([rgb, np.maximum(line, hole * 0.8)]))




def logo():
    """The logo for the night: the same letters, but the lilac of the old look is sewn over in teal, and all of it is coarse cloth.
    The picture of the logo itself (UI/Logo.png) stays as it is: the website and the store page use it."""
    im = bpy.data.images.load(os.path.join(ROOT, "game", "Assets", "_Rei", "UI", "Logo.png"))
    im.colorspace_settings.name = "Non-Color"
    w, h = im.size
    a = np.array(im.pixels[:], dtype=np.float32).reshape(h, w, 4)[::-1]
    bpy.data.images.remove(im)
    rgb, alpha = a[..., :3], a[..., 3]
    old = [hexa("#fbead6"), hexa("#c9b8f0"), hexa("#2a1a55")]   # cream letters, lilac sides, dark purple edge
    new = [hexa("#f1e7d0"), hexa("#5f9199"), hexa("#0b2129")]   # ivory cloth, teal, the dark of the night
    weight = np.stack([1 / (((rgb - o) ** 2).sum(-1) + 1e-4) ** 2 for o in old], -1)
    weight /= weight.sum(-1, keepdims=True)
    out = sum(weight[..., i:i + 1] * new[i] for i in range(3))
    weave = load("hessian_380", "diff", (h, w))
    out = out * (0.84 + 0.16 * weave.mean(axis=2, keepdims=True) / weave.mean())
    save("Logo_Night", np.dstack([out, alpha]))


logo()
knob("Knob", False)
knob("Knob_Lit", True)
thread("Thread")
