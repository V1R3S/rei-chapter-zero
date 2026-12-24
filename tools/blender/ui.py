"""Paints the pieces of the menus: worn cloth with a stitched hem, wet wood, brass, small lanterns, a button on a thread.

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


def cloth(name, w, h, color, thread, radius=26, hem=20, fray=5.0, light=1.0, seed=1):
    """A piece of coarse cloth with a hem sewn by hand. Its edge is a little frayed."""
    x, y = grid(h, w)
    weave, deep = load("hessian_380", "diff", (h, w)), load("hessian_380", "disp", (h, w))[..., 0]
    tone = weave.mean(axis=2, keepdims=True) / weave.mean()
    rough = noise(h, w, 9, seed) * 0.6 + noise(h, w, 31, seed + 1) * 0.4
    rgb = hexa(color) * (0.72 + 0.5 * tone) * (0.86 + 0.28 * rough[..., None]) * light
    rgb *= (0.9 + 0.22 * (deep - deep.mean()) / max(deep.std(), 1e-4))[..., None]
    d = box(x, y, w, h, 6, 6, w - 6, h - 6, radius) + (noise(h, w, 60, seed + 2) - 0.5) * fray * 2
    alpha = soft(d, 1.6)
    rgb *= (0.62 + 0.38 * np.clip(d / 46, 0, 1))[..., None]  # darker towards the edge: it is thick and worn
    # the hem: short stitches of pale thread, none quite like the next
    line = box(x, y, w, h, 6 + hem, 6 + hem, w - 6 - hem, h - 6 - hem, max(radius - hem * 0.5, 6))
    walk = along(x, y, 6 + hem, 6 + hem, w - 6 - hem, h - 6 - hem, max(radius - hem * 0.5, 6))
    wob = (noise(h, w, 40, seed + 3) - 0.5) * 2.2
    dash = (np.mod(walk + wob * 3, 26) < 15).astype(np.float32)
    stitch = np.clip(1.9 - np.abs(line + wob) / 1.15, 0, 1) * dash
    shade = np.clip(1.9 - np.abs(line + wob - 2.2) / 1.5, 0, 1) * dash
    rgb = rgb * (1 - 0.45 * shade[..., None])
    rgb = rgb * (1 - stitch[..., None]) + hexa(thread) * stitch[..., None] * (0.8 + 0.3 * tone)
    save(name, np.dstack([rgb, alpha]))


def wood(name, w, h, color, radius=16, lit=0.0, nails=True, seed=2):
    """A board of old wet wood with two brass nails. lit: 0 in the dark, 1 with a lantern right in front of it."""
    x, y = grid(h, w)
    grain, deep = load("weathered_brown_planks", "diff", (512, 512)), load("weathered_brown_planks", "disp", (512, 512))[..., 0]
    grain, deep = np.tile(grain[40:40 + 160], (h // 160 + 1, w // 512 + 1, 1))[:h, :w], np.tile(deep[40:40 + 160], (h // 160 + 1, w // 512 + 1))[:h, :w]
    tone = grain.mean(axis=2, keepdims=True) / grain.mean()
    rgb = hexa(color) * (0.55 + 0.7 * tone) * (0.9 + 0.3 * (deep - deep.mean()) / max(deep.std(), 1e-4))[..., None]
    d = box(x, y, w, h, 4, 4, w - 4, h - 8, radius) + (noise(h, w, 50, seed) - 0.5) * 2.4
    under = soft(box(x, y, w, h, 4, 10, w - 4, h - 2, radius), 1.4)  # the dark edge below: the board is thick
    top = np.clip(1 - np.abs(d - 3.5) / 3.0, 0, 1) * (y < h * 0.5)   # a worn light edge above
    low = np.clip(1 - d / 10, 0, 1) * (y > h * 0.5)
    rgb = rgb * (1 + 0.5 * top[..., None]) * (1 - 0.35 * low[..., None])
    wet = np.exp(-((y - h * 0.30) / (h * 0.10)) ** 2) * (0.5 + 0.5 * noise(h, w, 14, seed + 1))  # it is wet: a stripe of sky lies on it
    rgb += hexa("#7fb6c4") * (0.10 * wet[..., None])
    if lit > 0:
        glow = np.exp(-(((x - w / 2) / (w * 0.55)) ** 2 + ((y - h * 0.45) / (h * 0.9)) ** 2))
        rgb = rgb * (1 + 1.3 * lit * glow[..., None]) + hexa("#ffb445") * (0.34 * lit * glow[..., None])
    face = soft(d, 1.4)
    out = rgb * face[..., None] + hexa(color) * 0.22 * (1 - face[..., None])
    alpha = np.maximum(face, under)
    if nails:
        for nx in (22, w - 22):
            r = np.hypot(x - nx, y - (h - 4) / 2)
            head = soft(7.5 - r, 1.2)
            shine = np.clip(1 - np.hypot(x - nx + 2.2, y - (h - 4) / 2 + 2.4) / 4.5, 0, 1)
            brass = hexa("#b8923a") * (0.62 + 0.25 * lit) + hexa("#ffe9b0") * (shine[..., None] * 0.6)
            out = out * (1 - head[..., None]) + brass * head[..., None]
            out *= (1 - 0.4 * np.clip(1 - np.abs(r - 9.5) / 2.5, 0, 1) * (1 - head))[..., None]
    save(name, np.dstack([out, alpha]))


def lantern(name, lit):
    """A small brass lantern for the row of lights you still have. Dark: its glass is black and a wisp of smoke is all that is left."""
    w, h = 80, 112
    x, y = grid(h, w)
    out, alpha = np.zeros((h, w, 3), np.float32), np.zeros((h, w), np.float32)
    def put(mask, color):
        nonlocal out, alpha
        m = np.clip(mask, 0, 1)
        out = out * (1 - m[..., None]) + np.asarray(color, dtype=np.float32) * m[..., None]
        alpha = np.maximum(alpha, m)
    brass, dark = hexa("#b8923a") * (1.0 if lit else 0.6), hexa("#5a4418") * (1.0 if lit else 0.7)
    if lit:  # its shine comes first, under everything
        halo = np.exp(-(((x - 40) / 30) ** 2 + ((y - 62) / 36) ** 2))
        out += hexa("#ffb445") * halo[..., None]
        alpha = np.maximum(alpha, halo * 0.55)
    ring = np.abs(np.hypot(x - 40, y - 12) - 7.5)
    put(soft(2.2 - ring), dark)                                              # the ring it hangs on
    put(soft(box(x, y, w, h, 20, 22, 60, 34, 5)), brass)                     # the cap
    put(soft(box(x, y, w, h, 26, 16, 54, 26, 4)), dark)
    glass = soft(box(x, y, w, h, 22, 34, 58, 86, 7))
    if lit:
        flame = np.exp(-(((x - 40) / 9) ** 2 + ((y - 64) / 15) ** 2))
        put(glass, hexa("#ffab45") * 0.95 + hexa("#fff2c8") * 0.0)
        out = out + (hexa("#fff2c8") - hexa("#ffab45"))[None, None, :] * (flame * glass)[..., None] * 0.9
    else:
        put(glass, hexa("#10262e"))
        out += hexa("#3f6570") * (np.exp(-(((x - 33) / 4) ** 2 + ((y - 52) / 14) ** 2)) * glass)[..., None] * 0.5  # a cold reflex on dead glass
    for bx in (22.5, 40, 57.5):                                              # the bars in front of the glass
        put(soft(1.6 - np.abs(x - bx)) * soft(box(x, y, w, h, 18, 34, 62, 86, 2)), dark)
    put(soft(box(x, y, w, h, 18, 84, 62, 98, 5)), brass)                     # the foot
    put(soft(box(x, y, w, h, 24, 96, 56, 104, 3)), dark)
    shine = np.exp(-(((x - 27) / 3) ** 2 + ((y - 28) / 4) ** 2)) + np.exp(-(((x - 25) / 3) ** 2 + ((y - 90) / 4) ** 2))
    out += hexa("#ffe9b0") * shine[..., None] * (0.7 if lit else 0.3) * (alpha > 0.5)[..., None]
    save(name, np.dstack([out, alpha]))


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


def string(name):
    """A piece of string for whatever hangs: the logo, a tag."""
    w, h = 12, 128
    x, y = grid(h, w)
    twist = 0.82 + 0.18 * np.sin(y / 2.3 + x * 0.9)
    line = soft(2.6 - np.abs(x - w / 2), 1.0)
    save(name, np.dstack([np.ones((h, w, 3), np.float32) * hexa("#cfc3a6") * twist[..., None] * (0.7 + 0.3 * (x < w / 2))[..., None], line]))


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
cloth("Cloth", 512, 512, "#14323c", "#d9c9a3", radius=34, hem=22, seed=3, light=0.8)            # panels. Edge 64
cloth("Cloth_Dark", 512, 256, "#0f252d", "#8fa3ab", radius=26, hem=18, fray=3, seed=5)  # the plate of the lost night, the veil behind a menu. Edge 56
cloth("Tag", 256, 128, "#cfc3a6", "#6b4630", radius=14, hem=11, fray=3, seed=7)         # small labels: a key, the clock. Edge 28
cloth("Tag_Red", 256, 128, "#8a1f26", "#e6d9bd", radius=14, hem=11, fray=3, seed=9)     # the scarf: what matters most. Edge 28
wood("Board", 512, 128, "#4a3528")                                                      # a button. Edge 40 at the sides, 30 above and below
wood("Board_Lit", 512, 128, "#4f392b", lit=0.62)                                         # the button you are on: a lantern shines on it
wood("Plank", 256, 64, "#3d2d22", radius=10, nails=False, seed=4)                       # a language. Edge 20
wood("Plank_Lit", 256, 64, "#4a3528", radius=10, nails=False, lit=0.6, seed=4)
lantern("Lantern_On", True)
lantern("Lantern_Off", False)
knob("Knob", False)
knob("Knob_Lit", True)
thread("Thread")
string("String")
