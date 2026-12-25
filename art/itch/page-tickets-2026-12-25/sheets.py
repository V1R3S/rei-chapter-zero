"""Sews the cloth of the itch.io page from the pieces of the menus (game/Assets/_Rei/UI/Pieces/, made by tools/ui-kit.py from Khaled's sheet).
  uv run --with pillow --with numpy --with scipy python media/itch/sheets.py <folder with the cut pictures>
A sheet gets any size without long stitches: it is cut only in the gaps between two stitches, and more stitches are laid in between.
It makes: sheets of night-blue or golden cloth, pictures sewn onto such a sheet, the ivory cloth of the headlines and the cloth behind the page.
A piece of cloth is at least 345 high when it has the half circles of a ticket, or 227 without them (before it is made smaller with size)."""
import os, sys
import numpy as np
from PIL import Image
from scipy import ndimage

src = sys.argv[1]
root = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
kit = np.asarray(Image.open(os.path.join(root, "game/Assets/_Rei/UI/Pieces/Kit_Panel.png")).convert("RGBA")).astype(np.float32)
TALL, WIDE = kit.shape[:2]  # 878 x 481
BAND, SOFT = 72, 14         # the hem with its stitches, and how softly it goes over into the cloth
GOLD, IVORY, INK = (np.array(c, np.float32) for c in ((224, 168, 68), (241, 231, 208), (42, 28, 16)))
# where the gaps between the stitches are, in points of Kit_Panel.png
TOP, BOTTOM = [114, 147, 179, 212, 245, 279, 312, 344], [114, 146, 176, 208, 240, 272, 305, 337]
SIDE_1, SIDE_2 = [109, 142, 177, 210, 243, 278, 310, 343, 376], [494, 525, 558, 592, 626, 660, 694, 728, 760]
smooth = lambda t: np.clip(t, 0, 1) ** 2 * (3 - 2 * np.clip(t, 0, 1))


def laid(piece, gaps, length, axis):
    """The stitches between the first and the last gap, laid as often as needed, every second time mirrored. Then pulled by a hair to the exact length."""
    piece = np.moveaxis(piece, axis, 0)
    steps = [piece[a:b] for a, b in zip(gaps, gaps[1:])]
    if length < 1:
        return np.moveaxis(piece[:0], 0, axis)
    one = length / max(1, round(length / 33))
    count, parts = round(length / one), []
    while len(parts) < count:
        parts += steps + [s[::-1] for s in steps[::-1]]
    row = np.concatenate(parts[:count]) if count else piece[:0]
    row = ndimage.zoom(row, (length / row.shape[0],) + (1,) * (row.ndim - 1), order=1, mode="nearest", grid_mode=True)[:length]
    return np.moveaxis(row, 0, axis)


def cloth(w, h):
    """Plain cloth without a stitch: the middle of the sheet, evened out, laid side by side and mirrored."""
    mid = kit[110:372, 70:411, :3]
    mid = np.clip(mid - ndimage.gaussian_filter(mid, (24, 24, 0), mode="mirror") + mid.mean((0, 1)), 0, 255)
    rows, cols = -(-h // mid.shape[0]), -(-w // mid.shape[1])
    row = np.concatenate([mid if k % 2 == 0 else mid[:, ::-1] for k in range(cols)], 1)
    return np.concatenate([row if k % 2 == 0 else row[::-1] for k in range(rows)])[:h, :w]


def sheet(w, h, notch=True, cross=False, gold=False):
    """A sheet of cloth. notch: the half circle of a ticket at both sides. cross: the red cross in the corner."""
    edge = np.zeros((h, w, 4), np.float32)
    c, r = 114, 109
    # the corners, then the hems between them
    edge[:r, :c], edge[:r, w - c:] = kit[:r, :c], (kit[:r, WIDE - c:] if cross else kit[:r, :c][:, ::-1])
    edge[h - 118:, :c], edge[h - 118:, w - c:] = kit[760:, :c], kit[760:, :c][:, ::-1]
    edge[:BAND, c:w - c] = laid(kit[:BAND], TOP, w - 2 * c, 1)
    edge[h - BAND:, c:w - c] = laid(kit[TALL - BAND:], BOTTOM, w - 2 * c, 1)
    side = kit[:, :BAND]
    free = h - r - 118
    if notch:
        a = (free - 118) // 2
        column = np.concatenate([laid(side, SIDE_1, a, 0), side[376:494], laid(side, SIDE_2, free - 118 - a, 0)])
    else:
        column = laid(side, SIDE_1, free, 0)
    edge[r:h - 118, :BAND], edge[r:h - 118, w - BAND:] = column, column[:, ::-1]
    y, x = np.mgrid[:h, :w]
    inside = np.minimum(np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y))
    if cross:
        inside = np.where((x > w - 100) & (y < 100), 0, inside)
    k = smooth((inside - (BAND - SOFT)) / SOFT)[..., None]
    rgb = edge[..., :3] * (1 - k) + cloth(w, h) * k
    alpha = np.where(inside < BAND, edge[..., 3], 255)
    if gold:
        thread = stitches(rgb)[..., None]
        light = rgb.mean(2, keepdims=True)
        edge = ndimage.distance_transform_edt(np.pad(alpha > 128, 1))[1:-1, 1:-1, None]
        round_off = 1 - 0.45 * np.exp(-edge / 5)  # darker towards the edge, like the golden ticket of the menus
        rgb = GOLD * np.clip(1 + (light / np.median(light) - 1) * 0.5, 0.55, 1.14) * round_off  # not brighter: the rim of the blue cloth would turn to lemon
        rgb = np.clip(rgb, 0, 255) * (1 - thread) + INK * thread
    return np.dstack([rgb, alpha])


def stitches(rgb):
    """How much every point belongs to the pale thread or to the red cross."""
    mx, mn = rgb.max(2), rgb.min(2)
    red = (rgb[..., 0] > 90) & (rgb[..., 0] > 1.8 * rgb[..., 1])
    return np.maximum(smooth((mx - 105) / 60) * (rgb[..., 0] > rgb[..., 2] * 0.98), red)


def sewn(picture, w, h, size=1.0, focus=(0.5, 0.5), close=1.0, rim=15, notch=False, cross=False):
    """A picture sewn onto a sheet: a rim of cloth, the picture, and the thread that holds it. size: how big the stitches are."""
    W, H = round(w / size), round(h / size)
    under = sheet(W, H, notch, cross)
    picture = Image.open(picture).convert("RGB")
    pw = min(picture.width, picture.height * w / h) / close
    ph = pw * h / w
    x, y = (picture.width - pw) * focus[0], (picture.height - ph) * focus[1]
    picture = np.asarray(picture.resize((w, h), Image.Resampling.LANCZOS, box=(x, y, x + pw, y + ph))).astype(np.float32)
    big = lambda a: ndimage.zoom(a, (h / H, w / W) + (1,) * (a.ndim - 2), order=1, mode="nearest", grid_mode=True)[:h, :w]
    solid = np.pad(under[..., 3] > 128, 1)
    deep = big(ndimage.distance_transform_edt(solid)[1:-1, 1:-1])
    thread = big(stitches(under[..., :3]) * (ndimage.distance_transform_edt(solid)[1:-1, 1:-1] > 9))
    rgb, alpha = big(under[..., :3]), big(under[..., 3])
    on = smooth((deep - rim) / 2.5 + 0.5)[..., None]
    shade = 1 - 0.45 * np.exp(-np.maximum(deep - rim, 0) / 7)[..., None]          # the picture sinks a little into the cloth at its edge
    drop = np.clip(ndimage.gaussian_filter(np.roll(thread, 2, 0), 2.2) * 1.3, 0, 0.7)[..., None]
    out = rgb * (1 - on) + picture * shade * on
    out = out * (1 - drop * on) * (1 - thread[..., None]) + rgb * thread[..., None]
    return np.dstack([out, alpha])


def save(name, a):
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(os.path.join(src, name + ".webp"), quality=93, method=5)
    print("sewn:", name, a.shape[1], "x", a.shape[0])


at = lambda name: os.path.join(src, name + ".webp")
painted = lambda name: os.path.join(root, "art/itch", name + ".png")
logo = Image.open(os.path.join(root, "game/Assets/_Rei/UI/Pieces/Logo_Night.png")).convert("RGBA")  # as the title of the game shows it


def key_art(name, w, h, top, wide, sky, size, logo_wide, logo_top, **more):
    """A painting sewn onto a sheet, with the logo in its sky. The sky goes on above the painting, and the ground below it: the feet stand above the thread."""
    whole = Image.new("RGB", (w, h), sky)
    picture = Image.open(painted(name)).convert("RGB")
    picture = picture.resize((wide, round(picture.height * wide / picture.width)), Image.Resampling.LANCZOS)
    fade = Image.fromarray((smooth(np.arange(picture.height) / 150) * 255).astype(np.uint8)[:, None].repeat(wide, 1)) if top > 0 else None
    whole.paste(picture, ((w - wide) // 2, top), fade)
    low = top + picture.height
    if low < h:
        ground = picture.crop((0, picture.height - 24, wide, picture.height))  # below the feet, mirrored again and again. The hem covers most of it
        for k in range(-(-(h - low) // 24)):
            whole.paste(ground.transpose(Image.Transpose.FLIP_TOP_BOTTOM) if k % 2 == 0 else ground, ((w - wide) // 2, low + 24 * k))
    whole.save(at("whole"), quality=95)
    done = Image.fromarray(np.clip(sewn(at("whole"), w, h, size, **more), 0, 255).astype(np.uint8))
    os.remove(at("whole"))
    letters = logo.resize((logo_wide, round(logo.height * logo_wide / logo.width)), Image.Resampling.LANCZOS)
    done.alpha_composite(letters, ((w - logo_wide) // 2, logo_top))
    return np.asarray(done).astype(np.float32)


if __name__ == "__main__":
    # the top of the page and the picture of the game in every list on itch.io
    save("art-banner", key_art("banner", 1880, 1040, -236, 1880, "#023640", 1.6, 720, 50, rim=15, cross=True))
    save("art-cover", key_art("cover", 1260, 1000, 116, 1264, "#023640", 1.7, 624, 46, rim=12, cross=True))
    # the sheets and tickets that build.mjs writes on
    save("sheet-dangers", sheet(1240, 1430, cross=True))
    save("sheet-you", sheet(1240, 760))
    save("sheet-key", sheet(606, 520, notch=False))
    save("ticket", sheet(1240, 345))
    save("ticket-gold", sheet(1240, 345, gold=True))
    # pictures sewn onto a sheet
    save("sewn-light", sewn(at("light"), 520, 640, 0.8, (0.67, 0), rim=13))
    save("sewn-friend", sewn(painted("follower"), 520, 640, 0.8, (0.72, 0.35), 1.12, rim=13))
    for place in ("village", "grass", "gorge", "cave", "road"):
        save("sewn-" + place, sewn(at(place), 508, 286, 0.52, rim=11))
    save("sewn-bus", sewn(painted("bus"), 1240, 827, 1.2, cross=True))
    save("sewn-share", sewn(at("shot-village"), 620, 500, 0.9, (0.62, 0.5)))
    # the cloth of the rabbit for the letters of the headlines, and the dark cloth behind the page: it fits to itself on all sides
    plain = cloth(682, 524)
    light = plain.mean(2, keepdims=True) / plain.mean() - 1
    save("ivory", IVORY * (1 + light * 0.16))
    save("night", np.array((11, 33, 41), np.float32) * (1 + light * 0.55))
