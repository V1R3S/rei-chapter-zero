"""Packs the material layers of the world into two pictures that Unity cuts into texture arrays.

    blender -b --factory-startup -P tools/blender/textures.py

The raw sets are CC0 textures from Poly Haven (art/textures/sources.csv says which, tools/get-textures.mjs downloads them).
Every set is a folder with diff, nor, rough, disp and ao. We make them simpler and take most of their own color out,
because the color of a thing comes from art/palette.json. What stays is the material: stones, grain, weave, cracks.

Layers_Color.png   rgb: how much lighter or darker (and a little warmer or cooler) than the color of the model, 0.5 is "the same". a: height
Layers_Shape.png   rg: normal, b: roughness, a: the dark in the joints
"""
import os, sys
import bpy
import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
OUT = os.path.join(ROOT, "game", "Assets", "_Rei", "Art", "Textures")
SIZE, COLUMNS = 512, 6

# name, set, how much of its own color stays, contrast of the detail. The order is the layer number: World.shader and kit.py use the same.
LAYERS = [
    ("cobble", "mossy_cobblestone", 0.75, 1.0),
    ("stone", "medieval_blocks_05", 0.35, 1.0),
    ("rock", "rock_face_03", 0.25, 1.15),
    ("plaster", "damaged_plaster", 0.65, 1.0),
    ("wood", "weathered_brown_planks", 0.4, 1.1),
    ("tiles", "clay_roof_tiles_02", 0.5, 1.0),
    ("cloth", "hessian_380", 0.3, 1.6),
    ("metal", "rusty_metal_02", 0.7, 0.8),
    ("earth", "forrest_ground_01", 0.6, 1.0),
    ("bark", "bark_brown_02", 0.5, 1.1),
    ("paint", "distressed_painted_planks", 0.8, 1.2),
    ("thatch", "thatch_roof_angled", 0.3, 1.2),
    ("mossrock", "mossy_rock", 0.8, 1.0),
    ("slab", "slate_floor_02", 0.3, 1.1),
    ("knit", "knitted_fleece", 0.2, 2.0),
    ("slates", "roof_slates_02", 0.3, 1.1),
    ("asphalt", "worn_asphalt", 0.4, 1.0),
    ("mud", "grass_path_2", 0.6, 1.0),
    ("plain", None, 0.0, 1.0),  # smooth things: glass, skin of a mushroom, new paint. Made here, not from a photo
    ("leaf", "leafy_grass", 0.45, 1.3),
    ("paintmetal", "rusty_painted_metal", 0.55, 0.9),
    ("leather", "brown_leather", 0.3, 1.6),
    ("plaster2", "worn_cracked_plaster", 0.5, 1.0),
    ("brick", "medieval_red_brick", 0.6, 1.0),
]


def load(folder, name, gray=0.5):
    for ext in ("jpg", "png"):
        path = os.path.join(folder, name + "." + ext)
        if os.path.exists(path):
            im = bpy.data.images.load(path)
            im.colorspace_settings.name = "Non-Color"
            im.scale(SIZE, SIZE)
            a = np.array(im.pixels[:], dtype=np.float32).reshape(SIZE, SIZE, 4)[::-1, :, :3].copy()
            bpy.data.images.remove(im)
            return a
    return np.full((SIZE, SIZE, 3), gray, dtype=np.float32)


def to_linear(c):
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def to_srgb(c):
    c = np.clip(c, 0, 1)
    return np.where(c <= 0.0031308, c * 12.92, 1.055 * c ** (1 / 2.4) - 0.055)


def save(name, sheet):
    im = bpy.data.images.new(name, sheet.shape[1], sheet.shape[0], alpha=True)
    im.colorspace_settings.name = "Non-Color"
    im.alpha_mode = "CHANNEL_PACKED"
    im.pixels = sheet[::-1].ravel()
    im.filepath_raw, im.file_format = os.path.join(OUT, name + ".png"), "PNG"
    im.save()
    print("wrote", im.filepath_raw, sheet.shape)


def main(raw):
    rows = (len(LAYERS) + COLUMNS - 1) // COLUMNS
    color = np.zeros((rows * SIZE, COLUMNS * SIZE, 4), dtype=np.float32)
    shape = np.zeros_like(color)
    color[..., :3], color[..., 3] = to_srgb(np.float32(0.5)), 0.5
    shape[..., 0], shape[..., 1], shape[..., 2], shape[..., 3] = 0.5, 0.5, 0.8, 1.0
    for i, (name, folder, own, contrast) in enumerate(LAYERS):
        y, x = i // COLUMNS * SIZE, i % COLUMNS * SIZE
        if folder is None:
            rnd = np.random.default_rng(7)
            soft = np.zeros((SIZE, SIZE), dtype=np.float32)
            for cells, part in ((4, 0.6), (16, 0.3), (64, 0.1)):  # a few sizes of soft spots that repeat without a seam
                grid = rnd.random((cells, cells)).astype(np.float32)
                big = np.kron(grid, np.ones((SIZE // cells, SIZE // cells), dtype=np.float32))
                k = SIZE // cells
                for axis in (0, 1):
                    big = sum(np.roll(big, s, axis=axis) for s in range(-k // 2, k // 2 + 1)) / (k + 1)
                soft += big * part
            soft = (soft - soft.mean()) / max(soft.std(), 1e-4)
            color[y:y + SIZE, x:x + SIZE, :3] = to_srgb((1 + soft * 0.05)[..., None] * 0.5)
            color[y:y + SIZE, x:x + SIZE, 3] = np.clip(0.5 + soft * 0.15, 0, 1)
            shape[y:y + SIZE, x:x + SIZE, 2] = 0.55
            print(i, name, "made here")
            continue
        d = os.path.join(raw, folder)
        if not os.path.isdir(d):
            raise SystemExit("missing " + d)
        lin = to_linear(load(d, "diff"))
        mean = lin.mean(axis=(0, 1))
        luma = lin @ np.array([0.2126, 0.7152, 0.0722], dtype=np.float32)
        gray = (luma / max(luma.mean(), 1e-4))[..., None]
        detail = gray + (lin / np.maximum(mean, 1e-4) - gray) * own
        detail = 1 + (detail - 1) * contrast
        color[y:y + SIZE, x:x + SIZE, :3] = to_srgb(detail * 0.5)
        h = load(d, "disp")[..., 0]
        h = (h - h.min()) / max(h.max() - h.min(), 1e-4)
        color[y:y + SIZE, x:x + SIZE, 3] = h
        shape[y:y + SIZE, x:x + SIZE, :2] = load(d, "nor")[..., :2]
        shape[y:y + SIZE, x:x + SIZE, 2] = load(d, "rough", 0.8)[..., 0]
        shape[y:y + SIZE, x:x + SIZE, 3] = load(d, "ao", 1.0)[..., 0]
        print(i, name, "mean color", np.round(to_srgb(mean), 2))
    save("Layers_Color", color)
    save("Layers_Shape", shape)


main(os.path.abspath(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else os.path.join(ROOT, "art", "textures", "raw"))
