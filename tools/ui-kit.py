"""Cuts the pieces of the menus out of the sheet Khaled made (art/ui/menu-kit.webp) and gives them the colors of the game.

    uv run --with pillow --with numpy --with scipy python -I tools/ui-kit.py

The sheet is see-through around its pieces, so each piece is found by itself. The logo on the sheet is not used: the game keeps its own.
Colors (art/palette.json and the art bible): the cloth of the night, the gold of the way (toned down, it is a night), the ivory of the
rabbit, the red of the scarf. Every point keeps its own light and shade, only the middle of each color moves.
A piece that gets stretched wide would get long stitches: so the wide ones repeat their middle, mirrored, and have no seam.
The pictures go to game/Assets/_Rei/UI/Pieces/. Screens.uss cuts and stretches them (the numbers of the edges are in its comments).
"""
import os
import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SHEET = os.path.join(ROOT, "art", "ui", "menu-kit.webp")
OUT = os.path.join(ROOT, "game", "Assets", "_Rei", "UI", "Pieces")


def hexa(h):
    return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], dtype=np.float32)


TEAL, GOLD, LIGHT, IVORY, RED = hexa("#14323c"), hexa("#e2ab45"), hexa("#ffb445"), hexa("#e6d9bd"), hexa("#a3242b")


def pieces():
    """Every piece of the sheet, from left to right and top to bottom, as numbers with their see-through part."""
    rgba = np.asarray(Image.open(SHEET).convert("RGBA")).copy()
    h, w = rgba.shape[:2]
    groups, _ = ndimage.label(ndimage.binary_dilation(rgba[..., 3] > 10, iterations=12))  # the dashes of a seam are one piece
    found = []
    for i, (ys, xs) in enumerate(ndimage.find_objects(groups)):
        y0, y1, x0, x1 = max(ys.start + 9, 0), min(ys.stop - 9, h), max(xs.start + 9, 0), min(xs.stop - 9, w)
        if (x1 - x0) * (y1 - y0) < 3000:
            continue
        one = rgba[y0:y1, x0:x1].astype(np.float32)
        one[..., 3] = np.where(groups[y0:y1, x0:x1] == i + 1, one[..., 3], 0)
        found.append(one)
    return found


def classes(rgb):
    r, g, b = [rgb[..., i] / 255 for i in range(3)]
    mx, mn = rgb.max(axis=2) / 255, rgb.min(axis=2) / 255
    d = np.maximum(mx - mn, 1e-5)
    sat = np.where(mx > 0, (mx - mn) / np.maximum(mx, 1e-5), 0)
    hue = np.where(mx == r, ((g - b) / d) % 6, np.where(mx == g, (b - r) / d + 2, (r - g) / d + 4)) * 60
    red = ((hue < 14) | (hue > 345)) & (sat > 0.55) & (mx > 0.35)
    yellow = (hue > 28) & (hue < 58) & (sat > 0.5) & (mx > 0.4)
    teal = (hue > 150) & (hue < 215) & (sat > 0.25)
    ivory = (sat < 0.42) & (mx > 0.62) & ~red & ~yellow
    return red, yellow, teal, ivory, mx


def toward(rgb, mask, target, keep=1.0):
    """Every point of one color keeps its light and shade, and the middle of that color becomes the target."""
    if mask.sum() < 20:
        return
    mid = np.median(rgb[mask], axis=0)
    lum = rgb[mask].mean(axis=1, keepdims=True) / max(mid.mean(), 1)
    rgb[mask] = np.clip(target * (1 + (lum - 1) * keep), 0, 255)


def ours(a, gold=GOLD):
    rgb = a[..., :3].copy()
    red, yellow, teal, ivory, _ = classes(rgb)
    toward(rgb, teal, TEAL)
    toward(rgb, yellow, gold)
    toward(rgb, ivory, IVORY, 0.8)
    toward(rgb, red, RED)
    return np.dstack([rgb, a[..., 3]])


def quiet(a):
    """The ticket in the cloth of the night, sewn with pale thread: every button that is not the one you are on."""
    rgb = a[..., :3].copy()
    _, yellow, _, _, mx = classes(rgb)
    dark = (mx < 0.42) & ~yellow
    lum = rgb.mean(axis=2, keepdims=True)
    cloth = np.clip(TEAL * (1 + (lum / np.median(lum[yellow]) - 1) * 1.15), 0, 255)
    rgb = np.where(yellow[..., None], cloth, rgb)
    thread = dark & ndimage.binary_erosion(a[..., 3] > 200, iterations=9)  # the stitches, not the dark rim
    rgb = np.where(thread[..., None], IVORY * 0.95, np.where((dark & ~thread)[..., None], TEAL * 0.55, rgb))
    return np.dstack([rgb, a[..., 3]])


def wider(a, edge, times):
    """The same piece with its middle laid `times` times, every second one mirrored: longer, with stitches of the same length."""
    mid = a[:, edge:-edge]
    return np.concatenate([a[:, :edge]] + [mid if k % 2 == 0 else mid[:, ::-1] for k in range(times)] + [a[:, -edge:]], axis=1)


def save(name, a):
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, name + ".png"))
    print("wrote", name, a.shape[1], "x", a.shape[0])


panel, logo, bus, lamp_off, lamp_on, ticket, seam = pieces()   # the order on the sheet. logo and bus stay there
panel = ours(panel)
save("Kit_Panel", panel)                       # a sheet of the menu. Edge 96
save("Kit_Panel_Wide", wider(panel, 96, 3))    # for the wide sheets: settings, credits
gold, night = ours(ticket), quiet(ticket)
for name, piece in (("Kit_Ticket", gold), ("Kit_Ticket_Dark", night)):
    save(name, piece)                          # a small button. Edge 84 at the sides, 60 above and below
    save(name + "_Wide", wider(piece, 84, 2))  # the start
    save(name + "_Long", wider(piece, 84, 3))  # the buttons of a sheet
rgb = seam[..., :3].copy()
red, yellow, _, ivory, _ = classes(rgb)
toward(rgb, yellow | ivory, IVORY)
toward(rgb, red, RED)
save("Kit_Seam", np.dstack([rgb, seam[..., 3]]))   # the line under a headline
save("Lantern_On", ours(lamp_on, LIGHT))           # a life
save("Lantern_Off", ours(lamp_off))                # a life that is gone
