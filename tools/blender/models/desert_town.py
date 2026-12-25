"""Stage 2, "Borrowed Shade": the sunken town and the passages between the places (docs/stage-2.md, places 2 and 3).
Written like desert.py and with its tools and colors. (0, 0, 0) is the point on the ground, the side towards the player is -z.

The sandstone of the town is warm and dry and built of real blocks: you see every joint, a few blocks have fallen out, and where a wall
cracked, brass staples hold it. To keep the houses cheap, a wall is a skin: only what one sees of each block (stones()).
The sand has half swallowed the town. A house stands on its real foot at y = 0: the game sets it 1 to 2 m into the ground."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bmesh
from kit import MAT, Model, V, Vector, made_of, mix, noise, rgb
from desert import (dye, done, tube, curve, plate, caster, stick, patch, seam, rope, tint, heap,
                    SAND, SAND_LIT, SAND_DEEP, STONE, STONE2, STONE_DARK, TIN, TIN2, RUST, IRON, BRASS, INDIGO, INDIGO2, PLUM, FADED, CREAM,
                    CLAY, CLAY2, WOOD, WOOD2, THREAD, THREAD2, ROPE, DARK)

VIEWS, MODELS = {}, []
SHADE, SHADE2 = dye(mix(STONE_DARK, DARK, 0.45), "stone"), dye(mix(STONE_DARK, DARK, 0.72), "stone")  # sandstone where no sun comes
HOLE = dye(mix(STONE_DARK, DARK, 0.30), "stone")  # where a block fell out
WARM = (0.96, 0.86, 0.70)  # what the last light does to an edge
ROOF = dye("#a98462", "plaster")  # trodden clay on a flat roof
ENAMEL, ENAMEL2 = dye("#c9b48e", "plaster"), dye("#bda27c", "plaster")  # the face of a clock
WEED = dye("#7f8a70", "stone")  # dry green-grey: where water stood for a long time


def model(*views):
    """Puts a function into the list. views: from where the picture is taken (turn, height)."""
    def put(f):
        MODELS.append(f)
        VIEWS[f.__name__] = list(views) or [(28, 12), (90, 6)]
        return f
    return put


def family(names, *views):
    """One function that makes several sisters. It gets (model, letter)."""
    def put(f):
        for i, name in enumerate(names):
            def one(name=name, i=i):
                m = Model(name, 431 + 17 * i)
                f(m, name.rsplit("_", 1)[1])
                return m
            one.__name__ = name
            MODELS.append(one)
            VIEWS[name] = list(views) or [(28, 12), (90, 6)]
    return put


# ---------------------------------------------------------------- walls of cut stone, cheap
def seen(m, pts, eye, color, mat=None, vary=0.02, facevary=0.02, tone=None):
    """One flat piece that is looked at from `eye` (a point, in the numbers we are using now). The game draws only that side of it.
    (m.add turns a lonely face whichever way it likes, so this one goes into the part by itself.)"""
    r, o, s = m.stack[-1]
    bm = bmesh.new()
    f = bm.faces.new([bm.verts.new(V(o + r @ (Vector(p) * s))) for p in pts])
    f.normal_update()
    if f.normal.dot(V(o + r @ (Vector(eye) * s)) - f.calc_center_median()) < 0:
        f.normal_flip()
    k = 1 + m.r(-vary, vary)
    base = tuple(c * k for c in rgb(color))
    m._take(bm, base, base, set(), 0.0, False, 0.0, 0.0, 1.0, tone, facevary, MAT[mat or m.mat or made_of(color) or "plain"])
    bm.free()
    return m


def stones(m, w, y0, y1, row=0.70, lay=1.9, out=0.05, bevel=0.06, color=STONE, other=STONE2, holes=(), cuts=(), floor=None, ceil=None, gone=0.0,
           ends=(False, False), backing=STONE_DARK, deep=0.42, levels=None, inner=DARK, reveal=SHADE):
    """A wall of cut sandstone: of each block only what one sees (10 triangles). It looks along the local -z, x runs from 0 to w.
    holes: (x0, x1, y0, y1) are windows and doors, their sides go `deep` metres in and end in the dark. floor(x), ceil(x): the wall begins
    or ends there (an arch, a broken top). cuts: joints that must be there. gone: how many blocks have fallen out. ends: the wall goes
    round a corner there, so its last block has no joint. backing: the color in the joints, None: somebody else closes the wall."""
    back = m.stack[-1][0].transposed()
    if levels is None:
        n = max(1, round((y1 - y0) / row))
        levels = [y0 + (y1 - y0) * i / n for i in range(n + 1)]
    if backing is not None:
        xs = sorted({0.0, float(w)} | {float(x) for h in holes for x in h[:2] if 0 < x < w})
        for xa, xb in zip(xs, xs[1:]):
            y = y0
            for h in sorted((h for h in holes if h[0] <= xa + 1e-4 and h[1] >= xb - 1e-4), key=lambda h: h[2]):
                if h[2] > y + 0.01:
                    seen(m, [(xa, y, 0.07), (xb, y, 0.07), (xb, h[2], 0.07), (xa, h[2], 0.07)], ((xa + xb) / 2, y, -9), backing, vary=0)
                y = max(y, h[3])
            if y1 > y + 0.01:
                seen(m, [(xa, y, 0.07), (xb, y, 0.07), (xb, y1, 0.07), (xa, y1, 0.07)], ((xa + xb) / 2, y, -9), backing, vary=0)
        for x0, x1, ya, yb in holes:
            mid = ((x0 + x1) / 2, (ya + yb) / 2, deep * 0.5)
            for a, b in (((x0, ya), (x0, yb)), ((x1, ya), (x1, yb)), ((x0, yb), (x1, yb))) + ((((x0, ya), (x1, ya)),) if ya > y0 + 0.05 else ()):
                seen(m, [(a[0], a[1], 0.07), (b[0], b[1], 0.07), (b[0], b[1], deep), (a[0], a[1], deep)], mid, reveal, vary=0.03)
            seen(m, [(x0, ya, deep), (x1, ya, deep), (x1, yb, deep), (x0, yb, deep)], mid, inner, vary=0, mat="plain")
    for ya, yb in zip(levels, levels[1:]):
        h = yb - ya
        n = max(1, round(w / (max(h, 0.45) * m.r(lay * 0.85, lay * 1.2))))
        cs = [0.0]
        for _ in range(n):
            cs.append(cs[-1] + m.r(0.7, 1.35))
        cs = [0.0] + [w * c / cs[-1] for c in cs[1:-1]] + [float(w)]
        fixed = {0.0, float(w)}
        for f in list(cuts) + [x for hole in holes if hole[2] < yb - 0.05 and hole[3] > ya + 0.05 for x in hole[:2]]:
            if not 0.05 < f < w - 0.05 or f in fixed:
                continue
            free = [i for i in range(1, len(cs) - 1) if cs[i] not in fixed]
            near = min(free, key=lambda i: abs(cs[i] - f)) if free else None
            if near is not None and abs(cs[near] - f) < 0.32:
                cs[near] = f
            else:
                cs.append(f)
            cs.sort()
            fixed.add(f)
        cs = [c for i, c in enumerate(cs) if c in fixed or (c - cs[i - 1] > 0.24 and cs[i + 1] - c > 0.24)]
        for k, (a, b) in enumerate(zip(cs, cs[1:])):
            parts = [(ya, yb)]
            for hole in holes:
                if hole[0] < (a + b) / 2 < hole[1]:
                    parts = [q for p0, p1 in parts for q in ((p0, min(p1, hole[2])), (max(p0, hole[3]), p1)) if q[1] - q[0] > 0.10]
            for p0, p1 in parts:
                la, lb = (max(p0, floor(a + 0.01)), max(p0, floor(b - 0.01))) if floor else (p0, p0)
                ha, hb = (min(p1, ceil(a + 0.01)), min(p1, ceil(b - 0.01))) if ceil else (p1, p1)
                if ha - la < 0.10 and hb - lb < 0.10:
                    continue
                ha, hb = max(ha, la + 0.04), max(hb, lb + 0.04)
                whole = (la, lb, ha, hb) == (ya, ya, yb, yb)
                if whole and 0 < k < len(cs) - 2 and m.rnd.random() < gone:  # the block fell out: a dark hole
                    seen(m, [(a, ya, 0.05), (b, ya, 0.05), (b, yb, 0.05), (a, yb, 0.05)], (a, ya, -9), HOLE, vary=0)
                    continue
                first, last = ends[0] and k == 0, ends[1] and k == len(cs) - 2
                xa, xb = a - (0.05 if first else -0.02), b + (0.05 if last else -0.02)
                ia, ib = (xa if first else a + bevel), (xb if last else b - bevel)
                j = lambda: m.r(-0.015, 0.015)
                fa, fb = min(bevel, (ha - la) * 0.4), min(bevel, (hb - lb) * 0.4)
                z = -m.r(0.3, 1.0) * out
                v = [(xa, la + 0.02, 0.09), (xb, lb + 0.02, 0.09), (xb, hb - 0.02, 0.09), (xa, ha - 0.02, 0.09),
                     (ia + j() * (not first), la + fa + j(), z), (ib + j() * (not last), lb + fb + j(), z), (ib + j() * (not last), hb - fb + j(), z), (ia + j() * (not first), ha - fa + j(), z)]
                c = other if m.rnd.random() < 0.22 else color
                light, under = mix(c, WARM, 0.22), mix(c, STONE_DARK, 0.55)
                m.add(v, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], c, bevel=0, vary=0.08,
                      tone=lambda p, q, light=light, under=under: None if (back @ q).z < -0.8 else (under if (back @ q).y < -0.25 else light))
    return m


def around(m, w, d, y0, y1, sides=None, **more):
    """Four walls around a house that is w wide and d deep, its middle at x = z = 0. sides: what is special at "front" (-z), "right" (+x),
    "back" and "left": a dict for stones(). The x of a hole runs from left to right as you stand in front of that wall."""
    sides = sides or {}
    for name, at, yaw, long in (("front", (-w / 2, 0, -d / 2), 0, w), ("right", (w / 2, 0, -d / 2), -90, d), ("back", (w / 2, 0, d / 2), 180, w), ("left", (-w / 2, 0, d / 2), 90, d)):
        m.push(at, (0, yaw, 0))
        stones(m, long, y0, y1, **{"ends": (True, True), **more, **sides.get(name, {})})
        m.pop()
    return m


def cut(m, at, size, color, rot=(0, 0, 0), worn=0.08, crooked=0.025):
    """A loose block, cheap (18 triangles): no underside, and its upper edges are worn."""
    x, y, z = (a / 2 for a in size)
    j = lambda: m.r(-crooked, crooked)
    ring = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    v = [(sx * x + j(), -y, sz * z + j()) for sx, sz in ring] + [(sx * x + j(), y - worn + j(), sz * z + j()) for sx, sz in ring] + [(sx * (x - worn) + j(), y + j(), sz * (z - worn) + j()) for sx, sz in ring]
    faces = [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 9, 8), (5, 6, 10, 9), (6, 7, 11, 10), (7, 4, 8, 11), (8, 9, 10, 11)]
    light = mix(color, WARM, 0.25)
    m.push(at, rot)
    m.add(v, faces, color, bevel=0, vary=0.08, tone=lambda p, n: light if 0.25 < n.y < 0.93 else None)
    return m.pop()


def arch(m, r0, r1, n=11, z0=-0.13, z1=0.45, key=0.16, color=STONE, other=STONE2, gone=()):
    """The stones of a round arch around (0, 0) of the place we are in, it looks along -z. The key stone is bigger. gone: stones that fell out."""
    back = m.stack[-1][0].transposed()
    for k in range(n):
        if k in gone:
            continue
        a0, a1 = math.pi * k / n + 0.006, math.pi * (k + 1) / n - 0.006
        big = k == n // 2
        ro, zf, bv = r1 + (key if big else m.r(-0.05, 0.05)), z0 - (0.08 if big else m.r(0.0, 0.03)), 0.07
        da = bv / r0
        P = lambda a, r, z: (math.cos(a) * r, math.sin(a) * r, z)
        v = [P(a0, r0, zf + bv), P(a1, r0, zf + bv), P(a1, ro, zf + bv), P(a0, ro, zf + bv),
             P(a0 + da, r0 + bv, zf), P(a1 - da, r0 + bv, zf), P(a1 - da, ro - bv, zf), P(a0 + da, ro - bv, zf),
             P(a0, r0, z1), P(a1, r0, z1), P(a1, ro, z1), P(a0, ro, z1)]
        c = other if (k % 3 == 1 or big) else color
        light, under = mix(c, WARM, 0.22), mix(c, STONE_DARK, 0.45)
        m.add(v, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 9, 8), (1, 2, 10, 9), (2, 3, 11, 10), (3, 0, 8, 11)], c, bevel=0, vary=0.08,
              tone=lambda p, q, light=light, under=under: None if (back @ q).z < -0.8 else (light if (back @ q).z < -0.2 else under))
    return m


def arch_wall(m, w, y0, y1, cx, r0, spring, color=STONE_DARK):
    """What closes a wall around a round opening, behind its stones: x from 0 to w, the opening around cx."""
    eye = (cx, spring, -9)
    for a, b in ((0, cx - r0), (cx + r0, w)):
        seen(m, [(a, y0, 0.07), (b, y0, 0.07), (b, y1, 0.07), (a, y1, 0.07)], eye, color, vary=0)
    n = 10
    xs = [cx - r0 * math.cos(math.pi * k / n) for k in range(n + 1)]
    top = lambda x: spring + math.sqrt(max(0.0, r0 * r0 - (x - cx) ** 2))
    for a, b in zip(xs, xs[1:]):
        seen(m, [(a, top(a), 0.07), (b, top(b), 0.07), (b, y1, 0.07), (a, y1, 0.07)], eye, color, vary=0)


def vault(m, r, y, z0, z1, color, n=8, parts=3, a0=0.0, a1=math.pi):
    """The inside of a round roof over a way along z: around (0, y), seen from below."""
    for i in range(parts):
        za, zb = z0 + (z1 - z0) * i / parts, z0 + (z1 - z0) * (i + 1) / parts
        for k in range(n):
            b0, b1 = a0 + (a1 - a0) * k / n, a0 + (a1 - a0) * (k + 1) / n
            seen(m, [(math.cos(b0) * r, y + math.sin(b0) * r, za), (math.cos(b1) * r, y + math.sin(b1) * r, za), (math.cos(b1) * r, y + math.sin(b1) * r, zb), (math.cos(b0) * r, y + math.sin(b0) * r, zb)],
                 (0, y, (za + zb) / 2), color, vary=0.03)


def paving(m, x0, x1, z0, z1, y, row=1.8, lay=1.2, **more):
    """A level top of slabs, seen from above. You walk on it: its highest point is y."""
    m.push((x0, y - 0.03, z0), (90, 0, 0))
    stones(m, x1 - x0, 0, z1 - z0, row=row, lay=lay, out=0.03, bevel=0.07, **more)
    return m.pop()


def clamp(m, a, b, n, r=0.03, color=BRASS):
    """A brass staple over a crack, from a to b, cheap. n: away from the wall."""
    a, b, n = Vector(a), Vector(b), Vector(n).normalized()
    m.log(tuple(a + n * r), tuple(b + n * r), r, color, sides=4, bevel=0, wobble=0.02)
    for p in (a, b):
        m.log(tuple(p + n * r * 1.7), tuple(p - n * 0.06), r * 1.05, color, sides=3, bevel=0, wobble=0.02)


def crack(m, line, n, staples=(), r=0.022, wide=0.34):
    """A crack along a line of points, and the staples that hold it. n: away from the wall. staples: where along the line (0 to 1)."""
    pts, n = [Vector(p) for p in line], Vector(n).normalized()
    for p, q in zip(pts, pts[1:]):
        stick(m, p + n * 0.012, q + n * 0.012, r, DARK)
    for t in staples:
        k = min(int(t * (len(pts) - 1)), len(pts) - 2)
        p, q = pts[k], pts[k + 1]
        c = p.lerp(q, t * (len(pts) - 1) - k)
        side = (q - p).normalized().cross(n).normalized() * wide / 2
        clamp(m, c - side, c + side, n, r * 1.5)


def key(m, at, long, color, spin=0.0, lean=0.0, string=0.14, nail=True):
    """A key that hangs on a nail by a thread: `at` is the nail. Its bow is open, so you see the wall through it."""
    m.push(at, (0, spin, lean))
    if nail:
        stick(m, (0, 0.01, 0.06), (0, -0.01, -0.07), 0.016, IRON)
    stick(m, (0, 0, -0.05), (0, -string, -0.05), 0.009, THREAD)
    b, y = long * 0.20, -string
    tube(m, [(0, y, -0.05), (b, y - b * 1.05, -0.05), (0, y - b * 2.1, -0.05), (-b, y - b * 1.05, -0.05), (0, y, -0.05)], [long * 0.052] * 5, color, sides=3, up=(0, 0, 1), wobble=0, vary=0.06)
    stick(m, (0, y - b * 1.9, -0.05), (0, y - long, -0.05), long * 0.05, color)
    m.box((long * 0.10, y - long * 0.90, -0.05), (long * 0.21, long * 0.19, long * 0.07), color, bevel=0, crooked=0.004, vary=0.06)
    return m.pop()


def pot(m, at, r, h, color, rot=(0, 0, 0), neck=0.5, band=None, sides=6):
    """A jar from the wheel, cheap."""
    m.push(at, rot)
    m.lathe((0, 0, 0), [(r * 0.45, 0), (r * 0.95, h * 0.30), (r, h * 0.52), (r * neck, h * 0.84), (r * (neck + 0.14), h), (r * neck * 0.8, h * 0.97)], color, sides=sides, wobble=0.02, smooth=True, foot=0.12,
            tone=(lambda p, n: band if abs((p.y - m.stack[-1][1].y) / h - 0.50) < 0.07 else None) if band else None)
    m.lathe((0, h * 0.955, 0), [(r * neck * 0.82, 0), (0, 0.003)], DARK, sides=sides, vary=0, mat="plain")
    return m.pop()


def shutter(m, x, y, w, h, color, swing=0.0, sag=0.0, left=True, z=-0.05):
    """One wooden shutter of a window, in the frame of its wall (the wall looks along -z). x: where its hinge is. swing: how far it stands open."""
    s = 1 if left else -1
    m.push((x, y, z), (0, -s * swing, s * sag))
    for k in range(2):
        m.box((s * w * (0.25 + 0.5 * k), m.r(-0.02, 0.02), 0), (w * 0.5 - 0.012, h + m.r(-0.03, 0.03), 0.05), color if k else mix(color, WOOD, 0.35), bevel=0, crooked=0.012, vary=0.10)
    m.box((s * w * 0.5, h * 0.28, -0.04), (w * 0.94, 0.09, 0.035), mix(color, WOOD, 0.6), rot=(0, 0, s * 4), bevel=0, crooked=0.008)
    return m.pop()


# ---------------------------------------------------------------- the passages
@model((20, 9), (0, 3), (-158, 14))
def Desert_Gate_House():
    """The gate house of the town: a sandstone wall 16 m wide, 10 m thick and 7 m tall with its battlements (you can walk on it at 6.15 m),
    and ONE dark passage through it, 4.4 m wide and 4.6 m high under a round arch. (0, 0, 0) is the middle of the passage floor where you
    enter (-z), the wall goes on to z = 10, like Village_Gate. It reaches 2 m into the ground, so the way may fall towards the far side.
    Every traveller left a key: they hang on nails above the arch, and a few on the beams inside."""
    m = Model("Desert_Gate_House", 301)
    W, D, TOP, LOW, r0, spring = 8.0, 10.0, 6.15, -2.0, 2.2, 2.4
    levels = [LOW, -0.36] + [-0.36 + (TOP + 0.36) * i / 8 for i in range(1, 9)]
    hole = lambda x: spring + math.sqrt(max(0.0, (r0 + 0.25) ** 2 - (x - W) ** 2)) if abs(x - W) < r0 - 0.005 else -99
    # ---- the two fronts, with the arch
    for at, yaw, lost in (((-W, 0, 0), 0, (8,)), ((W, 0, D), 180, ())):
        m.push(at, (0, yaw, 0))
        arch_wall(m, 2 * W, LOW, TOP, W, r0, spring)
        stones(m, 2 * W, LOW, TOP, levels=levels, lay=2.05, floor=hole, cuts=(W - r0, W - 1.1, W, W + 1.1, W + r0), gone=0.02, ends=(True, True), backing=None)
        m.push((W, spring, 0))
        arch(m, r0, r0 + 0.62, 11, gone=lost)
        m.pop().pop()
    # ---- the two ends, and the top you can walk on
    for at, yaw in (((W, 0, 0), -90), ((-W, 0, D), 90)):
        m.push(at, (0, yaw, 0))
        stones(m, D, LOW, TOP, levels=levels, lay=3.2, gone=0.02, ends=(True, True))
        m.pop()
    paving(m, -W, W, 0, D, TOP, row=3.3, lay=1.1, ends=(True, True))
    # ---- inside: dark stone, a round roof, two beams
    for at, yaw in (((-r0, 0, 0), -90), ((r0, 0, D), 90)):
        m.push(at, (0, yaw, 0))
        stones(m, D, LOW, spring, levels=[LOW, -0.7, 0.85, spring], lay=1.7, color=SHADE, other=dye(mix(SHADE, STONE, 0.25), "stone"), backing=SHADE2, ends=(True, True))
        m.pop()
    vault(m, r0 - 0.045, spring, 0.05, D - 0.05, SHADE2, n=8, parts=3)  # a little inside the stones of the arches, so none of them looks through
    for z, tilt in ((1.05, 2), (8.55, -3)):
        m.box((0, 4.22, z), (2.9, 0.26, 0.26), WOOD, rot=(0, tilt, 0), bevel=0, crooked=0.03, vary=0.08)
    # ---- battlements: crooked, one broken, one gone
    for zz, lean in ((0.52, -1), (D - 0.52, 1)):
        for i in range(7):
            x = -6.9 + i * 2.3 + m.r(-0.06, 0.06)
            if (zz < 1 and i == 5) or (zz > 1 and i == 1):
                continue
            h = 0.86 + m.r(-0.05, 0.05)
            if zz < 1 and i == 2:  # this one broke: half of it lies behind it on the wall
                cut(m, (x - 0.18, TOP + 0.21, zz), (0.85, 0.44, 0.98), STONE2, rot=(0, 5, 3))
                cut(m, (x + 0.55, TOP + 0.20, zz + 1.25), (0.72, 0.42, 0.95), STONE, rot=(7, 38, 0))
                continue
            cut(m, (x, TOP + h / 2 - 0.02, zz), (1.34, h, 1.0), STONE2 if i % 3 == 1 else STONE, rot=(m.r(-2, 2) + lean * 1.5, m.r(-4, 4), m.r(-2.5, 2.5)), worn=0.10)
    for s in (-1, 1):
        for z in (2.9, 5.0, 7.1):
            cut(m, (s * 7.48, TOP + 0.40, z + m.r(-0.08, 0.08)), (1.0, 0.84, 1.3), STONE if z != 5.0 else STONE2, rot=(m.r(-2, 2), m.r(-4, 4), m.r(-2, 2)), worn=0.10)
    # ---- the keys: a board with nails above the arch, and every key hangs as low as its thread is long
    m.box((0, 5.74, -0.16), (6.6, 0.17, 0.10), WOOD2, rot=(0, 0, 0.8), bevel=0, crooked=0.02, vary=0.08)
    colors = [BRASS, IRON, TIN2, RUST, BRASS, TIN, IRON, BRASS, RUST, TIN2, BRASS, IRON, TIN]
    for k in range(13):
        x = -2.94 + k * 0.49 + m.r(-0.05, 0.05)
        room = 5.72 - (spring + math.sqrt(max(0.0, r0 ** 2 - x * x)) + 0.06 if abs(x) < r0 else 3.6)  # never into the way
        long = m.r(0.52, 0.78) if k != 5 else 0.36  # one is a child's
        key(m, (x, 5.70 + 0.008 * x, -0.21), long, colors[k], spin=m.r(-28, 28), lean=m.r(-6, 6), string=max(0.05, min(m.r(0.08, 1.0), room - long)), nail=False)
    for x, z, long, c in ((-0.45, 1.05, 0.50, BRASS), (0.35, 1.05, 0.62, IRON), (0.2, 8.55, 0.55, RUST)):
        key(m, (x, 4.12, z - 0.12), long, c, spin=m.r(-30, 30), lean=m.r(-6, 6), string=m.r(0.12, 0.3), nail=False)
    # ---- on the side of the town two old cloths are nailed beside the arch
    for k, (x, c, far) in enumerate(((-3.55, PLUM, 2.6), (3.6, INDIGO2, 2.1))):
        m.sheet(lambda u, v: (x + (v - 0.5) * 0.95 * (1 - 0.10 * u), 5.6 - far * u - (0.22 * (1 - abs(v - 0.5) * 2) if u == 1 else 0), D + 0.13 + 0.05 * math.sin(u * 6 + k)), 4, 2, c, thick=0.03, vary=0.02, facevary=0.05,
                tone=lambda p, n, y=5.6 - far * 0.72: CREAM if abs(p.y - y) < 0.14 else None)
        m.box((x, 5.62, D + 0.16), (1.2, 0.10, 0.08), WOOD2, rot=(0, 0, m.r(-2, 2)), bevel=0, crooked=0.015)
    # ---- a crack beside the arch, held by staples, and the sand that lies against the wall
    crack(m, [(4.1, 5.9, -0.06), (4.45, 5.0, -0.06), (4.2, 4.1, -0.06), (4.6, 3.2, -0.06), (4.4, 2.5, -0.06)], (0, 0, -1), staples=(0.2, 0.5, 0.8), r=0.022, wide=0.55)
    crack(m, [(-5.6, 3.6, -0.06), (-5.3, 2.7, -0.06), (-5.55, 1.9, -0.06)], (0, 0, -1), staples=(0.5,), r=0.022, wide=0.5)
    heap(m, (-5.6, 0, -0.5), 2.6, 1.3, 1.0, sides=12)
    heap(m, (6.2, 0, -0.4), 2.0, 1.1, 0.7, sides=10)
    return done(m, 1.2, 0.45, ground=None, rays=20)


# ---------------------------------------------------------------- the houses of the town
def wall(m, w, d, name):
    """Goes to one wall of a house (w wide, d deep, its middle at x = z = 0): from here x runs along the wall from left to right as you
    stand in front of it, and the wall looks along -z. "front" is the side towards the player. Leave it with m.pop()."""
    at, yaw = {"front": ((-w / 2, 0, -d / 2), 0), "right": ((w / 2, 0, -d / 2), -90), "back": ((w / 2, 0, d / 2), 180), "left": ((-w / 2, 0, d / 2), 90)}[name]
    return m.push(at, (0, yaw, 0))


def around(m, w, d, y0, y1, sides=None, **more):
    """Four walls of cut stone around a house. sides: what is special at "front", "right", "back" or "left": a dict for stones()."""
    sides = sides or {}
    for name, long in (("front", w), ("right", d), ("back", w), ("left", d)):
        wall(m, w, d, name)
        stones(m, long, y0, y1, **{"ends": (True, True), **more, **sides.get(name, {})})
        m.pop()
    return m


def flat_roof(m, w, d, y, color=ROOF, n=3):
    """The roof you run over: level at y, trodden clay."""
    for i in range(n):
        for j in range(n):
            x0, x1, z0, z1 = -w / 2 + 0.05 + (w - 0.1) * i / n, -w / 2 + 0.05 + (w - 0.1) * (i + 1) / n, -d / 2 + 0.05 + (d - 0.1) * j / n, -d / 2 + 0.05 + (d - 0.1) * (j + 1) / n
            seen(m, [(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], (0, y + 9, 0), color, vary=0.035, facevary=0.0)


def roof_wall(m, w, d, y, h, thick=0.44, gone=(), low=(), color=STONE):
    """The low wall around a flat roof: loose blocks, crooked, no two the same. gone: the numbers of the blocks that fell off, low: broken ones."""
    k = 0
    for name, long in (("front", w), ("right", d), ("back", w), ("left", d)):
        wall(m, w, d, name)
        n = max(2, round((long - thick) / 1.3))
        cs = [0.0]
        for _ in range(n):
            cs.append(cs[-1] + m.r(0.8, 1.25))
        cs = [(long - thick) * c / cs[-1] for c in cs]
        for i, (a, b) in enumerate(zip(cs, cs[1:])):
            k += 1
            if k in gone:
                continue
            tall = h * (0.5 if k in low else 1.0) + (0.10 if i == 0 else m.r(-0.05, 0.04))
            cut(m, ((a + b) / 2, y + tall / 2 - 0.02, thick / 2 - 0.04), (b - a - 0.015, tall, thick), STONE2 if m.rnd.random() < 0.3 else color, rot=(m.r(-2, 2), m.r(-2.5, 2.5), m.r(-1.5, 1.5)), worn=0.07)
        m.pop()


def window(m, x0, x1, y0, y1, left=None, right=None, color=WOOD2, sill=True):
    """What belongs to a window in the wall we are at (stones() makes its hole): a beam above, a sill, shutters.
    left, right: None, or (how far that shutter stands open, how far it hangs down)."""
    mid, w = (x0 + x1) / 2, x1 - x0
    m.box((mid, y1 + 0.09, -0.02), (w + 0.5, 0.19, 0.24), WOOD, rot=(0, 0, m.r(-1.5, 1.5)), bevel=0, crooked=0.02, vary=0.08)
    if sill:
        cut(m, (mid, y0 - 0.07, -0.07), (w + 0.36, 0.16, 0.32), STONE2, worn=0.04, crooked=0.015)
    if left:
        shutter(m, x0 - 0.02, (y0 + y1) / 2, w / 2, y1 - y0, color, swing=left[0], sag=left[1], left=True)
    if right:
        shutter(m, x1 + 0.02, (y0 + y1) / 2, w / 2, y1 - y0, color, swing=right[0], sag=right[1], left=False)


def door(m, x0, x1, y0, y1, color=WOOD2, band=IRON, ajar=0.0):
    """A door of boards in the wall we are at (stones() makes its hole), with the beam above it."""
    w = x1 - x0
    m.box(((x0 + x1) / 2, y1 + 0.12, -0.03), (w + 0.7, 0.26, 0.30), WOOD, rot=(0, 0, m.r(-1.5, 1.5)), bevel=0.03, crooked=0.025, vary=0.08)
    m.push((x0, 0, 0.20), (0, -ajar, 0))
    for k in range(3):
        m.box((w * (k + 0.5) / 3, (y0 + y1) / 2, 0), (w / 3 - 0.015, y1 - y0 + m.r(-0.03, 0.0), 0.07), color if k != 1 else mix(color, WOOD, 0.4), bevel=0, crooked=0.012, vary=0.10)
    for y in (y0 + (y1 - y0) * 0.55, y1 - 0.28):
        m.box((w / 2, y, -0.05), (w - 0.06, 0.11, 0.03), band, rot=(0, 0, m.r(-1, 1)), bevel=0, crooked=0.008)
    m.lathe((w * 0.80, y0 + (y1 - y0) * 0.70, -0.045), [(0.07, 0), (0.07, 0.03), (0, 0.045)], BRASS, sides=6, rot=(-90, 0, 0))
    return m.pop()


def ladder(m, foot, top, wide=0.56, rungs=8, color=WOOD2, lost=()):
    """A ladder from foot to top (the middle between its two poles). lost: rungs that are gone."""
    a, b = Vector(foot), Vector(top)
    side = (b - a).cross(Vector((0, 1, 0)))
    side = (side if side.length > 0.01 else Vector((1, 0, 0))).normalized() * wide / 2
    for s in (-1, 1):
        m.log(tuple(a + side * s * 1.08), tuple(b + side * s * 0.92 + (b - a).normalized() * m.r(0.2, 0.45)), 0.05, color, sides=5, bevel=0, mat="bark")
    for k in range(rungs):
        if k in lost:
            continue
        p = a.lerp(b, (k + 0.7) / (rungs + 0.4))
        stick(m, p - side * 1.15 + Vector((0, m.r(-0.03, 0.03), 0)), p + side * 1.15, 0.03, mix(color, WOOD, 0.3))


def beam_ends(m, xs, y, far=0.55, r=0.10, color=WOOD2):
    """The roof beams look out of the wall we are at."""
    for x in xs:
        m.log((x, y + m.r(-0.03, 0.03), 0.25), (x + m.r(-0.04, 0.04), y + m.r(-0.05, 0.02), -far * m.r(0.75, 1.1)), r * m.r(0.85, 1.1), color, sides=6, bevel=0, mat="bark", cut=mix(color, CREAM, 0.45))


def over_wall(m, x, wide, top, far, color, stripe=None, thick=0.46, lift=0.0):
    """A cloth laid over the roof wall of the wall we are at: it hangs down outside by `far` metres. stripe: a second color near its end."""
    way = [(top - 0.42, thick + 0.10), (top + 0.045, thick - 0.02), (top + 0.05, -0.09), (top - far * 0.35, -0.13 - lift * 0.4), (top - far * 0.7, -0.14 - lift * 0.8), (top - far, -0.15 - lift)]
    skew, wave = m.r(-0.08, 0.08), m.r(0, 6)
    def f(u, v):
        t = u * (len(way) - 1)
        k = min(int(t), len(way) - 2)
        (ya, za), (yb, zb) = way[k], way[k + 1]
        y, z = ya + (yb - ya) * (t - k), za + (zb - za) * (t - k)
        return (x + (v - 0.5) * wide * (1 - 0.06 * u) + skew * u, y - (0.12 * abs(v - 0.5) * 2 if u == 1 else 0), z - 0.04 * math.sin(v * 5 + wave) * max(0, u - 0.4))
    m.sheet(f, len(way) - 1, 2, color, thick=0.03, vary=0.02, facevary=0.05, tone=(lambda p, n: stripe if top - far * 0.86 < p.y < top - far * 0.66 else None) if stripe else None)


def clock(m, at, r, rot=(0, 0, 0), rim=TIN, sides=12, marks=12, face=ENAMEL):
    """The face of a clock WITHOUT hands: only the bare pin is left. It lies on the local x-z plane and looks up: turn it with rot."""
    m.push(at, rot)
    def paint_(p, n):
        r_, o, s = m.stack[-1]
        q = r_.transposed() @ (p - o)
        return face if math.hypot(q.x, q.z) < r * 0.88 * s and q.y > 0.0 else None
    m.lathe((0, 0, 0), [(r, -0.07), (r, 0.05), (r * 0.91, 0.09), (r * 0.87, 0.045), (0, 0.055)], rim, sides=sides, tone=paint_, vary=0.04)
    for k in range(marks):
        a, big = k * 2 * math.pi / marks, k % 3 == 0
        c, s, w = math.cos(a), math.sin(a), r * (0.045 if big else 0.024)
        r0, r1 = r * (0.56 if big else 0.66), r * 0.80
        seen(m, [(s * r0 - c * w, 0.062, c * r0 + s * w), (s * r0 + c * w, 0.062, c * r0 - s * w), (s * r1 + c * w, 0.062, c * r1 - s * w), (s * r1 - c * w, 0.062, c * r1 + s * w)], (0, 9, 0), INDIGO, mat="paint", vary=0.0)
    m.lathe((0, 0.05, 0), [(r * 0.075, 0), (r * 0.05, r * 0.07), (0, r * 0.08)], BRASS, sides=5)
    return m.pop()


@family(["Desert_House_a", "Desert_House_b", "Desert_House_c"], (26, 15), (208, 15))
def house(m, kind):
    """Three flat-roofed sandstone houses of the sunken town. They stand on their real foot at y = 0 and are made to be set 1 to 2 m into the
    sand (a 1.6 m, b 2.1 m, c 1.1 m): then the door is half buried and the sand stands at the window sills. You run over the roof: it is level.
    a, the potter: 7 x 6 m, roof at 4.0 m, its wall to 4.5 m. Jars and a wheel on the roof, under a sun roof of cloth, and a ladder.
    b, the weaver: 6.6 x 6.2 m, roof at 4.9 m, its wall to 5.5 m. Dyed cloths hang over the roof wall and on a rack. Set it 3.6 m deep and only they look out.
    c, the clock maker: 7.2 x 5.6 m, roof at 5.4 m, its wall to 6.0 m. Clock faces without hands lean at the wall, on a bench and on the roof."""
    w, d, roof, rim = {"a": (7.0, 6.0, 4.0, 0.5), "b": (6.6, 6.2, 4.9, 0.6), "c": (7.2, 5.6, 5.4, 0.6)}[kind]
    row, lay = {"a": (0.667, 2.0), "b": (0.70, 2.5), "c": (0.77, 2.45)}[kind]
    low = [0.0, 1.0] if kind != "c" else [0.0]  # nobody sees the lowest metre: one row of big blocks
    levels = low + [low[-1] + (roof - low[-1]) * i / round((roof - low[-1]) / row) for i in range(1, round((roof - low[-1]) / row) + 1)]
    if kind == "a":
        holes = {"front": [(2.9, 4.1, 0, 2.5), (0.9, 1.7, 2.3, 3.15), (5.25, 5.9, 2.45, 3.15)], "right": [(2.5, 3.3, 2.3, 3.1)], "back": [(4.6, 5.3, 2.4, 3.1)], "left": []}
    elif kind == "b":
        holes = {"front": [(0.9, 2.1, 0.6, 3.2), (3.3, 4.1, 3.3, 4.2), (4.95, 5.7, 3.3, 4.2)], "right": [(1.2, 2.0, 3.3, 4.15)], "back": [(2.8, 3.6, 3.3, 4.1)], "left": []}
    else:
        holes = {"front": [(4.7, 5.9, 0, 2.3), (1.2, 2.0, 1.75, 2.55), (1.1, 1.9, 3.75, 4.65), (3.3, 4.1, 3.75, 4.65)], "right": [(2.3, 3.1, 3.75, 4.55)], "back": [(1.4, 2.2, 3.75, 4.55)], "left": []}
    around(m, w, d, 0, roof, levels=levels, lay=lay, gone=0.012, sides={k: {"holes": v} for k, v in holes.items()})
    flat_roof(m, w, d, roof)
    roof_wall(m, w, d, roof, rim, gone={"a": (9,), "b": (), "c": (4,)}[kind], low={"a": (3,), "b": (13,), "c": (15, 16)}[kind])
    if kind == "a":
        wall(m, w, d, "front")
        door(m, 2.9, 4.1, 0, 2.5)
        window(m, 0.9, 1.7, 2.3, 3.15, left=(0, 0), right=(28, 24), color=dye(mix(TIN, WOOD2, 0.4), "wood"))
        window(m, 5.25, 5.9, 2.45, 3.15, right=(165, 0), color=dye(mix(TIN, WOOD2, 0.4), "wood"))
        beam_ends(m, (0.55, 1.75, 2.95, 4.15, 5.3, 6.45), roof - 0.36)
        crack(m, [(4.75, 3.95, -0.06), (4.55, 3.3, -0.06), (4.8, 2.7, -0.06), (4.6, 1.9, -0.06)], (0, 0, -1), staples=(0.25, 0.7), wide=0.5)
        m.pop()
        wall(m, w, d, "right")
        window(m, 2.5, 3.3, 2.3, 3.1, left=(0, 0), right=(0, 0))
        m.pop()
        wall(m, w, d, "back")
        window(m, 4.6, 5.3, 2.4, 3.1, left=(150, 0))
        beam_ends(m, (0.55, 1.75, 2.95, 4.15, 5.3, 6.45), roof - 0.36, far=0.35)
        m.pop()
        ladder(m, (2.55, 0, -4.55), (2.7, roof + rim + 0.1, -3.12), rungs=9, lost=(6,))
        # ---- on the roof: jars set out to dry under a sun roof, and the wheel they were turned on
        posts = [(-3.0, -0.2, 1.95), (-0.55, -0.1, 2.05), (-3.0, 2.5, 1.70), (-0.5, 2.55, 1.80)]
        for x, z, h in posts:
            m.log((x + m.r(-0.08, 0.08), roof - 0.05, z + m.r(-0.08, 0.08)), (x, roof + h + 0.12, z), 0.05, WOOD2, sides=5, bevel=0, mat="bark")
        def shade(u, v):
            a, b = Vector((-3.1 + 2.7 * u, roof + posts[0][2] + (posts[1][2] - posts[0][2]) * u, -0.3)), Vector((-3.1 + 2.7 * u, roof + posts[2][2] + (posts[3][2] - posts[2][2]) * u, 2.65))
            p = a.lerp(b, v)
            return (p.x, p.y - 0.26 * math.sin(math.pi * u) * math.sin(math.pi * v), p.z)
        m.sheet(shade, 4, 4, FADED, thick=0.035, vary=0.02, facevary=0.05, tone=lambda p, n: CREAM if int((p.x + 9) / 0.45) % 3 == 0 else None)
        pot(m, (-2.45, roof, 0.35), 0.34, 0.86, CLAY, band=CREAM, rot=(0, 20, 2))
        pot(m, (-1.55, roof, 0.75), 0.26, 0.60, CLAY2, neck=0.6)
        pot(m, (-2.2, roof, 1.65), 0.40, 0.70, CLAY, neck=0.62, band=TIN2)
        pot(m, (-1.2, roof, 1.85), 0.22, 0.48, CLAY2, neck=0.55, band=CREAM)
        pot(m, (1.75, roof + 0.21, -1.45), 0.25, 0.66, CLAY, rot=(0, 35, 82))  # one rolled away
        pot(m, (2.55, roof, 1.6), 0.30, 0.74, CLAY2, neck=0.5, band=CREAM)
        m.lathe((0.75, roof, 1.25), [(0.30, 0), (0.30, 0.07), (0.07, 0.10), (0.07, 0.52), (0.40, 0.55), (0.40, 0.62), (0, 0.63)], WOOD2, sides=8, mat="wood")  # the wheel
        m.lathe((0.75, roof + 0.62, 1.25), [(0.14, 0), (0.17, 0.10), (0.15, 0.20), (0.11, 0.21), (0, 0.06)], CLAY, sides=6)  # and the last bowl, never finished
    elif kind == "b":
        wall(m, w, d, "front")
        door(m, 0.9, 2.1, 0.6, 3.2, color=dye(mix(PLUM, WOOD2, 0.45), "wood"))
        window(m, 3.3, 4.1, 3.3, 4.2, left=(160, 0), right=(0, 0))
        window(m, 4.95, 5.7, 3.3, 4.2, left=(0, 0), right=(35, 26))
        for k, (h, wd, dp) in enumerate(((1.25, 1.5, 1.15), (1.15, 1.35, 0.9), (1.05, 1.2, 0.62))):  # a foot that holds the corner up
            cut(m, (6.0, sum(q[0] for q in ((1.25,), (1.15,), (1.05,))[:k]) + h / 2, -dp / 2 + 0.05), (wd, h, dp), STONE if k != 1 else STONE2, rot=(0, m.r(-3, 3), 0), worn=0.12)
        over_wall(m, 1.3, 1.15, roof + rim, 2.2, PLUM, CREAM)
        over_wall(m, 3.0, 1.0, roof + rim, 1.5, CREAM, FADED)
        over_wall(m, 4.75, 1.2, roof + rim, 2.6, INDIGO, CREAM)
        crack(m, [(2.75, 4.7, -0.06), (2.55, 4.0, -0.06), (2.8, 3.3, -0.06), (2.6, 2.6, -0.06)], (0, 0, -1), staples=(0.3, 0.72), wide=0.5)
        m.pop()
        wall(m, w, d, "right")
        window(m, 1.2, 2.0, 3.3, 4.15, left=(0, 0), right=(0, 0))
        over_wall(m, 3.2, 1.1, roof + rim, 1.9, FADED, PLUM)
        m.pop()
        wall(m, w, d, "back")
        window(m, 2.8, 3.6, 3.3, 4.1, left=(0, 0))
        over_wall(m, 1.4, 1.2, roof + rim, 2.4, INDIGO2, CREAM)
        over_wall(m, 5.1, 1.0, roof + rim, 1.7, PLUM, FADED)
        m.pop()
        wall(m, w, d, "left")
        for k, (x, c) in enumerate(((0.9, PLUM), (1.75, FADED), (2.6, INDIGO2))):  # poles out of the wall, with the yarn that was drying
            m.log((x, 4.35, 0.2), (x + m.r(-0.05, 0.05), 4.42 + m.r(-0.05, 0.05), -1.25), 0.055, WOOD2, sides=5, bevel=0, mat="bark")
            if k != 1:
                m.lathe((x, 3.62, -0.85 - 0.1 * k), [(0.05, 0.74), (0.13, 0.60), (0.16, 0.30), (0.12, 0.06), (0.03, 0)], c, sides=6, wobble=0.06, mat="knit")
        m.pop()
        # ---- on the roof: a rack with the last two cloths, and balls of yarn
        for x in (-1.9, 1.5):
            m.log((x + m.r(-0.1, 0.1), roof - 0.05, 1.3), (x, roof + 1.95, 1.2), 0.055, WOOD2, sides=5, bevel=0, mat="bark")
        m.log((-2.2, roof + 1.86, 1.22), (1.8, roof + 1.92, 1.18), 0.045, WOOD2, sides=5, bevel=0, mat="bark")
        for x, c, far, stripe in ((-1.15, INDIGO, 1.55, CREAM), (0.55, FADED, 1.25, PLUM)):
            m.sheet(lambda u, v: (x + (v - 0.5) * 1.1, roof + 1.90 + 0.02 * (x + 2) - far * u, 1.14 + 0.05 * math.sin(u * 5 + x) + 0.10 * u * u), 3, 2, c, thick=0.03, vary=0.02, facevary=0.05,
                    tone=lambda p, n, y=roof + 1.9 - far * 0.75: stripe if abs(p.y - y) < 0.12 else None)
        for x, z, c, r in ((-2.4, -1.6, PLUM, 0.24), (-2.0, -1.9, CREAM, 0.17)):
            m.ball((x, roof + r * 0.9, z), (r, r * 0.92, r), c, detail=1, mat="knit")
    else:
        wall(m, w, d, "front")
        door(m, 4.7, 5.9, 0, 2.3, color=dye(mix(TIN, WOOD2, 0.5), "wood"))
        window(m, 1.2, 2.0, 1.75, 2.55, left=(0, 0), right=(0, 0))
        window(m, 1.1, 1.9, 3.75, 4.65, left=(155, 0), right=(30, 22))
        window(m, 3.3, 4.1, 3.75, 4.65, left=(0, 0))
        clock(m, (5.3, 3.55, -0.13), 0.62, rot=(-90, 0, 0), rim=RUST, sides=10)  # his sign
        m.box((5.3, 4.28, -0.10), (0.10, 0.34, 0.06), IRON, bevel=0, crooked=0.01)
        for x, wd in ((2.55, 1.5), (3.95, 1.2)):  # a bench of two blocks, and on it what he could not sell
            cut(m, (x, 0.42, -0.42), (wd, 0.86, 0.78), STONE2 if x < 3 else STONE, rot=(0, m.r(-3, 3), 0), worn=0.10)
        clock(m, (2.85, 1.95, -0.50), 1.14, rot=(-74, 0, 4), rim=TIN, sides=14)
        clock(m, (4.02, 1.50, -0.70), 0.70, rot=(-66, 0, -9), rim=TIN2, sides=10, marks=4)
        crack(m, [(0.55, 5.2, -0.06), (0.75, 4.4, -0.06), (0.5, 3.6, -0.06), (0.72, 2.9, -0.06)], (0, 0, -1), staples=(0.3, 0.75), wide=0.5)
        m.pop()
        wall(m, w, d, "right")
        window(m, 2.3, 3.1, 3.75, 4.55, left=(0, 0), right=(0, 0))
        beam_ends(m, (0.6, 1.7, 3.9, 5.0), 3.05, far=0.75, r=0.09)
        m.pop()
        wall(m, w, d, "back")
        window(m, 1.4, 2.2, 3.75, 4.55, right=(160, 0))
        m.pop()
        wall(m, w, d, "left")
        m.pop()
        ladder(m, (-4.75, 0, 0.9), (-3.68, roof + rim + 0.1, 1.0), rungs=11, lost=(4, 8))
        # ---- on the roof: one more face, and wheels of clocks laid out in a row, big to small
        clock(m, (1.9, roof + 0.50, d / 2 - 0.72), 0.60, rot=(-64, 0, 5), rim=TIN, sides=10, marks=4)
        for k, (x, r, c) in enumerate(((-2.3, 0.36, BRASS), (-1.5, 0.27, RUST), (-0.9, 0.19, IRON))):
            teeth = 8 - k
            pts = [(math.cos((i + 0.5) * math.pi / teeth) * r * (1.0 if i % 2 else 0.80), math.sin((i + 0.5) * math.pi / teeth) * r * (1.0 if i % 2 else 0.80)) for i in range(teeth * 2)]
            m.push((x, roof + 0.03, -1.5 + 0.1 * k), (90, 0, m.r(0, 40)))
            plate(m, pts, -0.035, 0.035, c, vary=0.05)
            m.pop()
    done(m, 1.0, 0.42)


@model((22, 8), (112, 8), (205, 10))
def Desert_Tower_Leaning():
    """The clock tower of the town, its landmark: a slim square tower of sandstone, 4 x 4 m and 15 m tall, and it leans (to -x and a little
    towards the player). Near its top it has a big clock face WITHOUT hands on three sides (not on -x), below it a wooden gallery runs around,
    and under its tin hat hangs a bell. Its foot reaches 0.6 m into the ground. The fallen tower of the shore (Desert_Tower_Fallen) was its sister."""
    m = Model("Desert_Tower_Leaning", 311)
    w, top = 4.0, 11.6
    m.push((0, -0.55, 0), (-3.0, 0, 5.0))
    holes = {"front": [(1.4, 2.6, 0, 2.6), (1.75, 2.25, 5.0, 6.4)], "right": [(1.75, 2.25, 3.3, 4.7)], "back": [(1.75, 2.25, 5.6, 7.0)], "left": [(1.75, 2.25, 4.2, 5.6), (1.2, 2.8, 9.1, 10.7)]}
    around(m, w, w, 0, top, row=0.725, lay=1.8, gone=0.015, sides={k: {"holes": v} for k, v in holes.items()})
    for name in ("front", "right", "back", "left"):
        wall(m, w, w, name)
        long, x0 = (w + 1.9, -0.95) if name in ("front", "back") else (w, 0.0)
        # ---- the gallery: boards on slanting beams, posts and a rail
        for k, (z, c) in enumerate(((-0.24, WOOD2), (-0.72, mix(WOOD2, WOOD, 0.4)))):
            m.box((w / 2, 7.60 + 0.012 * k, z), (long, 0.10, 0.47), c, bevel=0, crooked=0.015, vary=0.08)
        for x in (0.55, 3.45):
            m.log((x, 6.45, 0.05), (x + m.r(-0.05, 0.05), 7.54, -0.84), 0.075, WOOD, sides=4, bevel=0, mat="bark")
        for x in ((-0.86, 2.0, 4.86) if name in ("front", "back") else (2.0,)):
            m.log((x, 7.62, -0.86), (x + m.r(-0.04, 0.04), 8.68 + m.r(-0.05, 0.05), -0.88), 0.05, WOOD2, sides=4, bevel=0, mat="bark")
        if name == "front":  # here the rail broke: one half hangs down
            m.log((2.0, 8.60, -0.88), (4.9, 8.62, -0.88), 0.045, WOOD2, sides=4, bevel=0, mat="bark")
            m.log((2.0, 8.58, -0.90), (0.45, 7.78, -0.98), 0.045, WOOD2, sides=4, bevel=0, mat="bark")
        else:
            m.log((-0.9, 8.60, -0.88), (4.9, 8.63, -0.88), 0.045, WOOD2, sides=4, bevel=0, mat="bark")
        # ---- the face of the clock: no hands, on three sides. On the fourth only its dark hole is left
        if name != "left":
            clock(m, (w / 2, 9.9, -0.13), 1.25, rot=(-90, 0, m.r(-4, 4)), sides=14, rim=TIN if name != "back" else TIN2)
        if name == "front":
            door(m, 1.4, 2.6, 0, 2.6, color=dye(mix(TIN, WOOD2, 0.55), "wood"))
            crack(m, [(0.7, 8.9, -0.06), (0.95, 7.9, -0.06), (0.7, 6.9, -0.06), (1.0, 5.9, -0.06), (0.8, 4.9, -0.06), (1.05, 3.9, -0.06)], (0, 0, -1), staples=(0.12, 0.38, 0.62, 0.88), r=0.03, wide=0.7)
        if name == "right":
            m.sheet(lambda u, v: (1.1 + (v - 0.5) * 0.95, 8.66 - 1.3 * u - (0.12 * abs(v - 0.5) * 2 if u == 1 else 0), -0.94 - 0.05 * math.sin(u * 5)), 3, 2, PLUM, thick=0.03, vary=0.02, facevary=0.05,
                    tone=lambda p, n: CREAM if 7.5 < p.y < 7.75 else None)
        m.pop()
    # ---- the top: a ledge, four broken teeth, a bell under a hat of old tin
    roof_wall(m, w + 0.36, w + 0.36, top, 0.48, thick=0.62)
    flat_roof(m, w + 0.2, w + 0.2, top + 0.44, n=2)
    for k, (sx, sz) in enumerate(((-1, -1), (1, -1), (1, 1), (-1, 1))):
        h = 0.86 if k != 2 else 0.42
        cut(m, (sx * 1.62, top + 0.44 + h / 2, sz * 1.62), (0.98, h, 0.98), STONE if k % 2 else STONE2, rot=(m.r(-3, 3), m.r(-5, 5), m.r(-3, 3)), worn=0.10)
        m.log((sx * 1.62, top + 0.44 + h - 0.05, sz * 1.62), (sx * 1.75, top + 1.95, sz * 1.75), 0.07, WOOD, sides=4, bevel=0, mat="bark")
    hat = top + 1.86
    m.lathe((0, hat, 0), [(3.0, 0), (3.05, 0.10), (1.65, 0.72), (0.28, 1.28), (0, 1.30)], TIN, sides=4, rot=(0, 45, 0), vary=0.03, mat="paintmetal",
            tone=lambda p, n: RUST if noise(p * 0.8 + Vector((3, 1, 7))) > 0.22 else (TIN2 if noise(p * 0.8) > 0.05 else None))
    m.log((-1.9, hat - 0.05, 0), (1.9, hat - 0.02, 0.05), 0.07, WOOD, sides=4, bevel=0, mat="bark")
    stick(m, (0, hat - 0.05, 0.02), (0, hat - 0.40, 0.02), 0.02, ROPE)
    m.lathe((0, hat - 1.02, 0.02), [(0.40, 0), (0.34, 0.10), (0.28, 0.44), (0.15, 0.60), (0, 0.63)], BRASS, sides=7)
    stick(m, (0, hat + 1.25, 0), (0.06, hat + 1.95, 0), 0.03, IRON)
    m.box((0.30, hat + 1.74, 0), (0.50, 0.22, 0.03), TIN2, rot=(0, 0, -8), bevel=0, crooked=0.01, mat="paintmetal")
    m.pop()
    return done(m, 1.2, 0.42, ground=None, rays=20)


def rib(m, r0, r1, z0, z1, n=9, color=STONE, other=STONE2):
    """An arch that stands free over a way: whole stones, cheap. Around (0, 0) of the place we are in."""
    for k in range(n):
        a0, a1 = math.pi * k / n + 0.004, math.pi * (k + 1) / n - 0.004
        ro = r1 + m.r(-0.04, 0.05) + (0.12 if k == n // 2 else 0)
        j = lambda: m.r(-0.015, 0.015)
        v = [(math.cos(a) * r + j(), math.sin(a) * r + j(), z + j()) for z in (z0, z1) for a, r in ((a0, r0), (a1, r0), (a1, ro), (a0, ro))]
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], other if k % 3 == 1 else color, bevel=0, vary=0.08)
    return m


@model((20, 12), (0, 3), (-158, 16))
def Desert_Arcade():
    """The covered street of the bazaar, the passage out of the town: 16 m wide, 10 m long, 5.5 m tall with its roof wall (roofs at 5.0 m).
    The way through it is 4.4 m wide and 4.2 m high under round arches. At both ends a thick arch closes it (1.5 m deep, the doors stand in
    them), between them the street is open to the sky: beams lie across it and old cloths on the beams, with gaps, so the light falls in stripes.
    Three shops on each side, their shutters down. (0, 0, 0) is the middle of the way where you enter (-z), like the gate house; it reaches
    2 m into the ground."""
    m = Model("Desert_Arcade", 317)
    W, D, TOP, LOW, r0, spring, E = 8.0, 10.0, 5.0, -2.0, 2.2, 2.0, 1.5
    levels = [LOW, -0.36] + [-0.36 + (TOP + 0.36) * i / 7 for i in range(1, 8)]
    hole = lambda c: (lambda x: spring + math.sqrt(max(0.0, (r0 + 0.25) ** 2 - (x - c) ** 2)) if abs(x - c) < r0 - 0.005 else -99)
    # ---- the two fronts with their arches
    for at, yaw in (((-W, 0, 0), 0), ((W, 0, D), 180)):
        m.push(at, (0, yaw, 0))
        arch_wall(m, 2 * W, LOW, TOP, W, r0, spring)
        stones(m, 2 * W, LOW, TOP, levels=levels, lay=2.4, floor=hole(W), cuts=(W - r0, W - 1.1, W, W + 1.1, W + r0), gone=0.02, ends=(True, True), backing=None)
        m.push((W, spring, 0))
        arch(m, r0, r0 + 0.58, 11)
        m.pop().pop()
    for at, yaw in (((W, 0, 0), -90), ((-W, 0, D), 90)):
        m.push(at, (0, yaw, 0))
        stones(m, D, LOW, TOP, levels=[LOW, 0.4, 1.55, 2.7, 3.85, TOP], lay=2.6, gone=0.02, ends=(True, True))
        m.pop()
    # ---- the thick arches at the ends, seen from the street
    for at, yaw, z in (((r0, 0, E), 180, E), ((-r0, 0, D - E), 0, D - E)):
        m.push(at, (0, yaw, 0))
        arch_wall(m, 2 * r0, spring, TOP, r0, r0, spring)
        stones(m, 2 * r0, spring, TOP, levels=[y for y in levels if y > spring + 0.3], floor=hole(r0), cuts=(1.1, 2.2, 3.3), backing=None)
        m.pop()
    for z0, z1 in ((E - 0.42, E + 0.10), (D - E - 0.10, D - E + 0.42), (3.58, 4.08), (5.92, 6.42)):
        m.push((0, spring, 0))
        rib(m, r0, r0 + 0.55, z0, z1, n=8)
        m.pop()
    vault(m, r0 - 0.045, spring, 0.05, E + 0.08, SHADE2, n=8, parts=1)
    vault(m, r0 - 0.045, spring, D - E - 0.08, D - 0.05, SHADE2, n=8, parts=1)
    # ---- the two walls of the street: three shops each, shut
    inside, inside2 = dye(mix(STONE, STONE_DARK, 0.45), "stone"), dye(mix(STONE2, STONE_DARK, 0.30), "stone")
    shops = [(1.85, 3.45, LOW, 2.45), (4.2, 5.8, LOW, 2.45), (6.55, 8.15, LOW, 2.45)]
    for side, (at, yaw) in enumerate((((-r0, 0, 0), -90), ((r0, 0, D), 90))):
        m.push(at, (0, yaw, 0))
        stones(m, D, LOW, TOP, levels=[LOW, -0.6] + levels[2:], lay=2.7, color=inside, other=inside2, holes=shops, deep=0.55, cuts=(E, D - E), ceil=lambda x: TOP if E < x < D - E else spring, ends=(True, True))
        for k, (x0, x1, _, y1) in enumerate(shops):
            wd, how = x1 - x0, ("boards", "tin", "cloth", "tin", "boards", "gap")[side * 3 + k]
            m.box(((x0 + x1) / 2, y1 + 0.13, -0.02), (wd + 0.5, 0.24, 0.26), WOOD, rot=(0, 0, m.r(-1.5, 1.5)), bevel=0, crooked=0.025, vary=0.08)
            if how in ("boards", "gap"):
                for i in range(4):
                    if how == "gap" and i == 2:
                        continue  # one board is gone: behind it, nothing
                    m.box((x0 + wd * (i + 0.5) / 4, 0.62 + m.r(-0.03, 0.0), 0.24), (wd / 4 - 0.015, 3.6, 0.06), WOOD2 if i % 2 else mix(WOOD2, WOOD, 0.4), bevel=0, crooked=0.012, vary=0.10)
                m.box(((x0 + x1) / 2, 1.45, 0.19), (wd - 0.06, 0.12, 0.035), IRON, rot=(0, 0, m.r(-1, 1)), bevel=0, crooked=0.008)
            elif how == "tin":  # a shutter of tin that rolls down. This one stopped half way
                first = 2 if k == 1 else 0
                for i in range(first, 5):
                    m.box(((x0 + x1) / 2, 2.42 - 0.36 - i * 0.72, 0.22 + 0.02 * (i % 2)), (wd - 0.03, 0.73, 0.05), TIN if i % 2 else TIN2, bevel=0, crooked=0.012, vary=0.06)
                m.box(((x0 + x1) / 2, 2.30, 0.10), (wd, 0.26, 0.22), RUST, bevel=0, crooked=0.012)
            else:  # only a curtain
                m.sheet(lambda u, v: (x0 + 0.03 + (wd - 0.06) * u, 2.40 - 3.3 * v, 0.20 + 0.05 * math.sin(u * 13) * (0.3 + v)), 4, 3, PLUM, thick=0.03, vary=0.02, facevary=0.05, tone=lambda p, n: FADED if 1.5 < p.y < 1.85 else None)
        m.pop()
    # ---- the roofs, and a low wall on them along both fronts
    for x0, x1, z0, z1 in ((-W, -r0, 0, D), (r0, W, 0, D), (-r0, r0, 0, E), (-r0, r0, D - E, D)):
        paving(m, x0, x1, z0, z1, TOP, row=3.3, lay=1.15, ends=(True, True))
    for zz in (0.26, D - 0.26):
        for i in range(8):
            if (i, zz < 1) in ((6, True), (2, False)):
                continue
            x = -7.0 + i * 2.0 + m.r(-0.05, 0.05)
            cut(m, (x, TOP + 0.22, zz), (1.7 if i != 3 else 0.9, 0.5 + m.r(-0.05, 0.04), 0.5), STONE2 if i % 3 == 1 else STONE, rot=(m.r(-2, 2), m.r(-3, 3), m.r(-2, 2)), worn=0.08)
    # ---- the roof of the street: beams from roof to roof, one broke. Cloths lie on them, and between the cloths is the sky
    for k in range(9):
        z = E + 0.48 + k * 0.76
        if k == 5:
            m.log((-2.9, TOP + 0.09, z), (-0.7, TOP + 0.02, z + 0.1), 0.09, WOOD2, sides=5, bevel=0, mat="bark", cut=mix(WOOD2, CREAM, 0.4))
            continue
        m.log((-2.9 + m.r(-0.2, 0.2), TOP + 0.09, z + m.r(-0.06, 0.06)), (2.9 + m.r(-0.2, 0.2), TOP + 0.09 + m.r(-0.02, 0.04), z + m.r(-0.06, 0.06)), 0.09 * m.r(0.9, 1.1), WOOD2 if k % 3 else WOOD, sides=5, bevel=0, mat="bark")
    for xc, wd, z0, z1, c, hang in ((-1.45, 1.0, 1.75, 5.35, PLUM, 1), (-0.15, 0.9, 3.1, 8.25, INDIGO, 0), (1.2, 1.1, 1.75, 4.3, CREAM, 1), (1.3, 1.0, 5.75, 8.25, FADED, -1), (-1.5, 0.9, 6.55, 8.25, INDIGO2, 0)):
        def lie(u, v, xc=xc, wd=wd, z0=z0, z1=z1, hang=hang):
            t = u if hang >= 0 else 1 - u
            z, y = z0 + (z1 - z0) * u, TOP + 0.20 + 0.03 * math.sin(u * 9 + xc)
            if hang and t > 0.79:  # its end slipped off the beams and hangs into the street
                y -= (t - 0.79) / 0.21 * 1.15
                z = (z1 - 0.72 if hang > 0 else z0 + 0.72) + hang * 0.10 * (t - 0.79) / 0.21
            return (xc + (v - 0.5) * wd * (1 - 0.15 * max(0, t - 0.79) / 0.21 * abs(hang)), y - (0.14 * abs(v - 0.5) if hang and t == 1 else 0), z)
        m.sheet(lie, 5, 1, c, thick=0.035, vary=0.02, facevary=0.05, tone=lambda p, n, c=c: mix(c, DARK, 0.4) if n.y < -0.5 else None)
    heap(m, (-5.2, 0, -0.5), 2.4, 1.2, 0.9, sides=12)
    heap(m, (5.9, 0, -0.4), 1.8, 1.0, 0.6, sides=10)
    return done(m, 1.2, 0.45, ground=None, rays=20)


# ---------------------------------------------------------------- the market
@family(["Desert_Awning_a", "Desert_Awning_b"], (24, 12), (118, 8), (204, 14))
def awning(m, kind):
    """A cloth awning on crooked poles over soft sand, 5 m wide and 4 m deep, 3 m high at its front (-z). Nothing stands under it.
    The sun is low, so the roof alone throws its shadow far away: the cloth WALL at the back (z = +1.9, 4.8 m wide, 2.5 m tall) reaches
    down into the sand and makes the shade you stand in. a: plum with straw stripes, mended. b: indigo, one front pole has given way, and
    a cloth closes its left side too."""
    one, two = {"a": (PLUM, CREAM), "b": (INDIGO, FADED)}[kind]
    front, back = 3.0, 2.5
    drop = {"a": (0.0, -0.12), "b": (-0.05, -1.05)}[kind]  # how far the front corners hang: left, right
    feet = [(-2.38, -1.9, front + drop[0]), (2.38, -1.9, front + drop[1]), (-2.42, 1.9, back), (2.42, 1.9, back + 0.08)]
    for i, (x, z, h) in enumerate(feet):
        w = [m.r(-0.13, 0.13) for _ in range(4)]
        if kind == "b" and i == 1:  # it broke: the stump stands, the rest lies in the sand
            tube(m, [(x + 0.1, -0.2, z), (x + 0.02, h * 0.5, z + 0.05), (x - 0.12, h + 0.1, z)], [0.09, 0.08, 0.07], WOOD2, sides=5, mat="bark")
            m.log((x - 0.5, 0.09, z - 0.9), (x + 0.9, 0.14, z - 0.35), 0.07, WOOD2, sides=5, bevel=0, mat="bark", cut=CREAM)
        else:
            tube(m, [(x + w[0], -0.2, z + w[1]), (x + w[2], h * 0.5, z + w[3]), (x, h + 0.18, z)], [0.09, 0.08, 0.065], WOOD2, sides=5, mat="bark")
        m.lathe((x, h - 0.08, z), [(0.075, 0), (0.105, 0.03), (0.105, 0.13), (0.075, 0.16)], ROPE, sides=5, mat="knit")
        heap(m, (x, 0, z), 0.42, 0.38, 0.15, sides=7)
    def height(x, z):
        f = (z + 2.0) / 3.9
        a = front + drop[0] + (drop[1] - drop[0]) * (x + 2.5) / 5.0
        return a + (back - a) * f + 0.12 - 0.26 * math.sin(math.pi * min(1, max(0, f))) * (0.45 + 0.55 * math.sin(math.pi * (x + 2.5) / 5.0))
    stripe = lambda p, n: mix(two if int((p.x + 2.5) / 0.5) % 2 else one, DARK, 0.30 if n.y < -0.2 else 0.0)
    m.sheet(lambda u, v: (-2.5 + 5.0 * u, height(-2.5 + 5.0 * u, 1.95 - 3.9 * v), 1.95 - 3.9 * v), 10, 4, one, thick=0.04, vary=0.0, facevary=0.04, tone=stripe)
    for i in range(10):  # tongues hang in front, some are torn off
        if (kind, i) in (("a", 3), ("b", 6), ("b", 8)):
            continue
        x0, x1 = -2.5 + 0.5 * i, -2.0 + 0.5 * i
        y0, y1, tall = height(x0, -1.95), height(x1, -1.95), 0.36 + m.r(-0.05, 0.06)
        plate(m, [(x0 + 0.005, y0 + 0.01), (x0 + 0.03, y0 - tall * 0.7), ((x0 + x1) / 2 + m.r(-0.05, 0.05), (y0 + y1) / 2 - tall), (x1 - 0.03, y1 - tall * 0.7), (x1 - 0.005, y1 + 0.01)], -1.99, -1.95, two if i % 2 else one, vary=0.03)
    for a, b in ((0, 2), (1, 3), (0, 1), (2, 3)):
        (xa, za, ha), (xb, zb, hb) = feet[a], feet[b]
        m.log((xa, ha + 0.04, za), (xb, hb + 0.04, zb), 0.05, WOOD, sides=4, bevel=0, mat="bark")
    # ---- the cloth wall that makes the shade: heavy, in folds, its foot lies in the sand
    def wall_(u, v):
        f = math.sin(u * 21 + 1) * 0.05 + math.sin(u * 8) * 0.06
        return (-2.42 + 4.84 * u, back + 0.06 + 0.08 * u - (back + 0.16 + 0.08 * u) * v - 0.05 * math.sin(math.pi * u * 4) ** 2 * (1 - v), 1.93 + f * (0.4 + v) + 0.10 * v * v)
    m.sheet(wall_, 12, 4, one, thick=0.04, vary=0.02, facevary=0.05, tone=lambda p, q: two if 0.55 < p.y < 1.25 and abs(p.x) < 2.05 else None)
    hit = caster(m)
    if kind == "a":
        patch(m, (-0.9, 1.3, -4), (0, 0, 1), 0.85, 0.75, FADED, spin=9, hit=hit, every=0.26)
        patch(m, (1.2, 7, -0.2), (0, -1, 0), 0.80, 0.80, INDIGO2, spin=-8, thread=THREAD2, hit=hit, every=0.26)
        rope(m, (-2.38, front + 0.1, -1.9), (-3.3, 0.05, -3.0), 0.05, r=0.022, parts=3)
        m.log((-3.24, 0.22, -3.06), (-3.36, -0.1, -2.94), 0.045, WOOD, sides=4, bevel=0, mat="bark")
    else:
        patch(m, (0.9, 1.25, -4), (0, 0, 1), 0.9, 0.7, PLUM, spin=-10, thread=THREAD2, hit=hit, every=0.26)
        patch(m, (-1.1, 7, 0.3), (0, -1, 0), 0.75, 0.80, CREAM, spin=12, hit=hit, every=0.26)
        m.sheet(lambda u, v: (-2.44 - 0.05 * math.sin(u * 9) * (0.4 + v) - 0.12 * v * v, height(-2.5, 1.9 - 2.3 * u) - 0.02 - (height(-2.5, 1.9 - 2.3 * u) + 0.08) * v, 1.9 - 2.3 * u), 5, 3, one, thick=0.04, vary=0.02, facevary=0.05,
                tone=lambda p, q: two if p.y < 0.45 else None)
    heap(m, (0.4, 0, 2.05), 2.5, 0.6, 0.34, sides=12)
    done(m, 0.8, 0.40)


def arc_block(m, a0, a1, r0, r1, y0, y1, color, bevel=0.05):
    """One stone of a round wall: only its outer face, like stones()."""
    da, z = bevel / r1, r1 + m.r(0.01, 0.045)
    P = lambda a, r, y: (math.cos(a) * r, y, math.sin(a) * r)
    j = lambda: m.r(-0.012, 0.012)
    v = [P(a0, r1 - 0.06, y0), P(a1, r1 - 0.06, y0), P(a1, r1 - 0.06, y1), P(a0, r1 - 0.06, y1),
         P(a0 + da, z, y0 + bevel + j()), P(a1 - da, z, y0 + bevel + j()), P(a1 - da, z, y1 - bevel + j()), P(a0 + da, z, y1 - bevel + j())]
    light, under = mix(color, WARM, 0.22), mix(color, STONE_DARK, 0.55)
    return m.add(v, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], color, bevel=0, vary=0.08, tone=lambda p, n: under if n.y < -0.5 else (light if n.y > 0.5 or abs(n.y) < 0.2 and n.dot(Vector((p.x, 0, p.z)).normalized()) < 0.8 else None))


@model((28, 22), (112, 8))
def Desert_Well_Dry():
    """The well in the middle of the market, dry: a round wall of sandstone, 2.6 m across, its rim at 1.1 m, a crooked wooden frame
    3 m tall. The well is full of sand to 20 cm under the rim, and the rope goes down into the sand. A bucket still stands on the rim."""
    m = Model("Desert_Well_Dry", 331)
    R, inner, n = 1.30, 0.90, 8
    for course, (y0, y1) in enumerate(((-0.10, 0.44), (0.44, 0.92))):
        for k in range(n):
            a0, a1 = (k + 0.5 * course) * 2 * math.pi / n + 0.012, (k + 1 + 0.5 * course) * 2 * math.pi / n - 0.012
            arc_block(m, a0, a1, inner, R, y0, y1, STONE2 if (k + course) % 4 == 1 else STONE)
    for k in range(n):  # the rim: flat slabs, one has fallen off
        a0, a1 = (k + 0.25) * 2 * math.pi / n + 0.01, (k + 1.25) * 2 * math.pi / n - 0.01
        j = lambda: m.r(-0.015, 0.015)
        v = [(math.cos(a) * r + j(), y + j(), math.sin(a) * r + j()) for y in (0.90, 1.10) for a, r in ((a0, inner), (a1, inner), (a1, R + 0.07), (a0, R + 0.07))]
        if k == 6:
            m.push((-1.75, 0.02, -0.95), (0, 40, 12))
            m.add([(x + 1.0, y - 0.95, z + 0.75) for x, y, z in v], [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], STONE2, bevel=0, vary=0.08)
            m.pop()
            continue
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], STONE2 if k % 3 else STONE, bevel=0, vary=0.08)
    for k in range(n):  # what closes the wall behind its stones, and what you see of the shaft
        a0, a1 = k * 2 * math.pi / n, (k + 1) * 2 * math.pi / n
        ring = lambda r, y: [(math.cos(a0) * r, y, math.sin(a0) * r), (math.cos(a1) * r, y, math.sin(a1) * r)]
        seen(m, ring(R - 0.065, -0.10) + ring(R - 0.065, 0.925)[::-1], (math.cos(a0) * 9, 0.4, math.sin(a0) * 9), STONE_DARK, vary=0)
        seen(m, ring(R - 0.065, 0.925) + ring(inner, 0.925)[::-1], (0, 9, 0), STONE_DARK, vary=0)
        seen(m, [(math.cos(a0) * inner, 0.80, math.sin(a0) * inner), (math.cos(a1) * inner, 0.80, math.sin(a1) * inner), (math.cos(a1) * inner, 0.95, math.sin(a1) * inner), (math.cos(a0) * inner, 0.95, math.sin(a0) * inner)], (0, 0.9, 0), SHADE)
    m.lathe((0, 0, 0), [(inner + 0.02, 0.84), (inner * 0.55, 0.90), (0, 0.885)], SAND, sides=n, smooth=True, vary=0.02)
    # ---- the frame: two crooked posts, a beam, the roller with its handle
    tops = []
    for s, h in ((-1, 2.95), (1, 2.70)):
        line = [(s * 1.52 + m.r(-0.05, 0.05), -0.2, 0.05), (s * 1.44, h * 0.5, m.r(-0.06, 0.06)), (s * 1.50 - s * 0.05, h, 0)]
        tube(m, line, [0.10, 0.09, 0.075], WOOD2, sides=5, mat="bark")
        tops.append(line[2])
    m.log((tops[0][0] - 0.3, tops[0][1] - 0.12, 0), (tops[1][0] + 0.3, tops[1][1] - 0.10, 0.02), 0.075, WOOD, sides=5, bevel=0, mat="bark")
    m.log((-1.46, 2.02, 0), (1.62, 1.96, 0), 0.085, WOOD2, sides=6, bevel=0, mat="bark")
    m.push((0.05, 1.99, 0), (0, 0, 91)).lathe((0, -0.26, 0), [(0.09, 0), (0.15, 0.05), (0.16, 0.42), (0.10, 0.50)], ROPE, sides=6, mat="knit").pop()
    stick(m, (1.62, 1.96, 0), (1.66, 1.62, 0.12), 0.03, IRON)
    stick(m, (1.66, 1.62, 0.12), (1.98, 1.62, 0.14), 0.03, IRON)
    tube(m, [(0.10, 1.86, 0.10), (0.16, 1.3, 0.06), (0.12, 0.80, 0.02)], [0.028] * 3, ROPE, sides=4, vary=0.05)
    # ---- the bucket on the rim, and the sand against the wall
    m.push((-0.72, 1.10, -0.85), (0, 30, 0))
    m.lathe((0, 0, 0), [(0.17, 0), (0.22, 0.36), (0.24, 0.38), (0.19, 0.37), (0.16, 0.06), (0, 0.06)], TIN2, sides=7, mat="paintmetal", tone=lambda p, n: RUST if 1.22 < p.y < 1.30 and n.y > -0.5 and abs(n.y) < 0.6 else None)
    tube(m, [(-0.21, 0.36, 0), (-0.14, 0.26, 0.10), (0.14, 0.26, 0.10), (0.21, 0.36, 0)], [0.014] * 4, IRON, sides=3, up=(0, 0, 1))
    m.pop()
    heap(m, (0.5, 0, 1.25), 1.6, 0.8, 0.42, sides=8)
    return done(m, 0.6, 0.42)


@model((28, 26), (100, 10))
def Desert_Tea_Table():
    """A low round table laid for tea, and nobody came back: a pot and five glasses on a tray, and the sand lies on the table up to the
    rims of the glasses. Four cushions around it, half under sand. 2.4 m across, the table itself 1.2 m."""
    m = Model("Desert_Tea_Table", 337)
    m.lathe((0, 0, 0), [(0.60, 0.16), (0.62, 0.27), (0, 0.27)], WOOD2, sides=9, mat="wood", vary=0.05)
    m.lathe((0, 0.27, 0), [(0.46, 0), (0.48, 0.045), (0.43, 0.045)], BRASS, sides=8)
    m.lathe((0, 0.27, 0), [(0.44, 0.03), (0.33, 0.15), (0, 0.17)], SAND, sides=8, smooth=True, vary=0.02)  # the sand on the tray
    glass = dye(mix(TIN2, CREAM, 0.35), "plain")
    for k, (a, r, tilt) in enumerate(((0.3, 0.29, 0), (1.5, 0.33, 0), (2.9, 0.28, 0), (4.1, 0.33, 16), (5.3, 0.27, 0))):
        m.push((math.cos(a) * r, 0.275, math.sin(a) * r), (tilt, k * 50, tilt * 0.5))
        m.lathe((0, 0, 0), [(0.056, 0.0), (0.068, 0.185), (0.052, 0.185), (0, 0.166)], glass, sides=5, vary=0.04, tone=lambda p, n: SAND if n.y > 0.4 else None)
        m.pop()
    # ---- the pot: dull brass, up to its belly in the sand
    m.push((0.03, 0.33, -0.04), (0, 35, 3))
    m.lathe((0, 0, 0), [(0.14, 0), (0.22, 0.10), (0.21, 0.22), (0.085, 0.34), (0.10, 0.40), (0, 0.43)], BRASS, sides=7, smooth=True)
    tube(m, [(0.19, 0.15, 0), (0.33, 0.22, 0), (0.41, 0.36, 0)], [0.045, 0.034, 0.022], BRASS, sides=4)
    tube(m, [(-0.11, 0.34, 0), (-0.28, 0.33, 0), (-0.31, 0.19, 0), (-0.20, 0.11, 0)], [0.024] * 4, BRASS, sides=3, up=(0, 0, 1))
    m.lathe((0, 0.42, 0), [(0.045, 0), (0.04, 0.05), (0, 0.06)], RUST, sides=4)
    m.pop()
    # ---- cushions, as people left them
    for x, z, c, a, deep, c2 in ((0.95, 0.15, PLUM, 10, 0.02, CREAM), (-0.25, 0.95, INDIGO, 80, 0.08, None), (-0.92, -0.25, FADED, 25, 0.11, PLUM), (0.25, -0.95, INDIGO2, -15, 0.0, CREAM)):
        cut(m, (x, 0.10 - deep, z), (0.62, 0.26, 0.56), c, rot=(m.r(-6, 6), a, m.r(-6, 6)), worn=0.11, crooked=0.02)
        if c2:
            m.lathe((x, 0.235 - deep, z), [(0.075, 0), (0.055, 0.03), (0, 0.035)], c2, sides=4, mat="plain")
    heap(m, (-0.75, 0, 0.55), 0.95, 0.80, 0.22, sides=8)
    heap(m, (0.55, 0, -0.80), 0.75, 0.55, 0.15, sides=7)
    return done(m, 0.4, 0.40)


def shoe(m, at, long, color, yaw=0.0, roll=0.0, sole=WOOD):
    """A slipper with a pointed toe that curls up. It points along the local +z."""
    w = long * 0.19
    m.push(at, (0, yaw, roll))
    tube(m, [(0, long * 0.10, -long * 0.50), (0, long * 0.115, -long * 0.20), (0, long * 0.10, long * 0.22), (0, long * 0.24, long * 0.50)], [(w * 0.80, long * 0.10), (w, long * 0.115), (w * 0.92, long * 0.10), (w * 0.15, long * 0.03)], color, sides=5, wobble=0.02, vary=0.05, spin=-90,
         tone=lambda p, n: sole if n.y < -0.55 else None)
    seen(m, [(-w * 0.55, long * 0.222, -long * 0.42), (w * 0.55, long * 0.222, -long * 0.42), (w * 0.62, long * 0.232, -long * 0.08), (-w * 0.62, long * 0.232, -long * 0.08)], (0, 9, 0), DARK, mat="plain", vary=0)
    return m.pop()


@model((20, 26), (75, 12))
def Desert_Shoes():
    """Seven pairs of shoes in a row on a mat, 3 m long, as they were left in front of a door (the door is at +z, the toes point to it).
    One pair is very small. One shoe has fallen over. Nobody came out again."""
    m = Model("Desert_Shoes", 341)
    m.box((0, 0.012, 0.02), (3.0, 0.035, 0.62), dye(mix(CREAM, SAND_DEEP, 0.5), "thatch"), rot=(0, 1.5, 0), bevel=0, crooked=0.02, vary=0.04)
    pairs = [(-1.25, 0.42, PLUM), (-0.84, 0.38, dye(mix(TIN, CREAM, 0.2), "cloth")), (-0.44, 0.44, FADED), (-0.06, 0.20, PLUM), (0.30, 0.40, INDIGO), (0.73, 0.36, CREAM), (1.16, 0.43, dye(WOOD2, "leather"))]
    for k, (x, long, c) in enumerate(pairs):
        gap = long * 0.24
        for s in (-1, 1):
            if (k, s) == (4, 1):  # this one lies on its side
                shoe(m, (x + gap + 0.07, long * 0.19 + 0.03, m.r(-0.03, 0.03) - 0.05), long, c, yaw=m.r(8, 20), roll=-86)
            else:
                shoe(m, (x + s * gap, 0.03, m.r(-0.05, 0.05)), long, c, yaw=m.r(-9, 9) + s * 3)
    heap(m, (-1.5, 0, 0.25), 0.5, 0.45, 0.10, sides=7)
    return done(m, 0.25, 0.40)


@model((24, 8), (118, 4))
def Desert_Bird_Cage():
    """A bird cage on a pole, 2.2 m tall. Its little door stands open, and it is empty: only the swing is left."""
    m = Model("Desert_Bird_Cage", 347)
    tube(m, [(0.06, -0.2, 0.02), (-0.04, 0.6, 0), (0.03, 1.26, 0)], [0.06, 0.05, 0.045], WOOD2, sides=5, mat="bark")
    heap(m, (0.02, 0, 0), 0.42, 0.38, 0.14, sides=7)
    m.push((0.03, 1.24, 0), (2, 0, -3))
    m.lathe((0, 0, 0), [(0.10, 0), (0.33, 0.04), (0.35, 0.09), (0.31, 0.10), (0, 0.10)], TIN, sides=10, mat="paintmetal")
    r, n = 0.30, 10
    for k in range(n):
        if k in (0, 9):  # here is the door
            continue
        a = (k + 0.5) * 2 * math.pi / n - math.pi / 2 - math.pi / n
        c, s = math.cos(a), math.sin(a)
        tube(m, [(c * r, 0.09, s * r), (c * r, 0.56, s * r), (c * r * 0.62, 0.78, s * r * 0.62), (c * 0.03, 0.86, s * 0.03)], [0.012] * 4, BRASS, sides=3, wobble=0, vary=0.04)
    ring = lambda y, rr: [(math.cos(k * 2 * math.pi / n) * rr, y, math.sin(k * 2 * math.pi / n) * rr) for k in range(n + 1)]
    tube(m, ring(0.56, r + 0.005), [0.014] * (n + 1), BRASS, sides=3, wobble=0, up=(0, 1, 0))
    m.lathe((0, 0.84, 0), [(0.07, 0), (0.05, 0.05), (0.015, 0.07), (0.015, 0.12)], BRASS, sides=6)
    tube(m, [(0.05 * math.cos(k * math.pi / 3), 0.99 + 0.05 * math.sin(k * math.pi / 3), 0) for k in range(7)], [0.012] * 7, BRASS, sides=3, wobble=0, up=(0, 0, 1))
    # ---- the door: its frame in the cage, the door itself swung wide open
    a0 = -math.pi / 2 - 2 * math.pi / n * 0.95
    a1 = -math.pi / 2 + 2 * math.pi / n * 0.95
    p0, p1 = (math.cos(a0) * r, math.sin(a0) * r), (math.cos(a1) * r, math.sin(a1) * r)
    stick(m, (p0[0], 0.40, p0[1]), (p1[0], 0.40, p1[1]), 0.012, BRASS)
    m.push((p1[0], 0, p1[1]), (0, 112, 0))
    wide = math.hypot(p1[0] - p0[0], p1[1] - p0[1])
    for a, b in (((0, 0.11), (0, 0.39)), ((0, 0.39), (-wide, 0.39)), ((-wide, 0.39), (-wide, 0.11)), ((-wide, 0.11), (0, 0.11)), ((-wide / 2, 0.11), (-wide / 2, 0.39))):
        stick(m, (a[0], a[1], 0), (b[0], b[1], 0), 0.012, IRON)
    m.pop()
    # ---- the swing
    for s in (-1, 1):
        stick(m, (s * 0.09, 0.80, 0), (s * 0.10, 0.42, 0.02), 0.006, THREAD)
    stick(m, (-0.13, 0.42, 0.02), (0.13, 0.42, 0.02), 0.014, WOOD2)
    m.pop()
    return done(m, 0.4, 0.38)


@model((0, 4), (40, 10))
def Desert_Cloth_Line():
    """Long dyed cloths on a rope across a street, from house to house: 9 m wide. (0, 0, 0) is the middle between the two knots: lift it to
    where the rope is tied. The rope sags 0.35 m, the cloths are 3.0 to 3.6 m long and end 3.3 to 3.9 m below the knots. They hang in the
    x-y plane and hide you. Each cloth is a part of its own, Cloth_1 to Cloth_5 from left to right, its turning point on the rope: the
    game lets them sway. No poles: the rope ends hang free."""
    m = Model("Desert_Cloth_Line", 353)
    sag = lambda x: -0.35 * (1 - (x / 4.5) ** 2)
    line = [Vector((-4.5 + 9.0 * k / 12, sag(-4.5 + 9.0 * k / 12), 0)) for k in range(13)]
    tube(m, line, [0.028] * 13, ROPE, sides=4, vary=0.05)
    for s in (-1, 1):  # a knot, and the end that hangs down
        m.ball((s * 4.5, 0, 0), (0.07, 0.07, 0.07), ROPE, detail=1, mat="knit")
        tube(m, [(s * 4.52, -0.02, 0.03), (s * 4.58, -0.35, 0.05), (s * 4.53, -0.62 - 0.2 * (s > 0), 0.04)], [0.026, 0.024, 0.03], ROPE, sides=4, vary=0.05)
    cloths = [(-3.35, 1.45, 3.2, PLUM, CREAM, 0.50), (-1.72, 1.30, 3.6, INDIGO, FADED, 0.36), (-0.12, 1.55, 3.0, FADED, PLUM, 0.62), (1.52, 1.30, 3.5, CREAM, INDIGO2, 0.44), (3.18, 1.50, 3.1, INDIGO2, CREAM, 0.55)]
    for k, (x, wide, long, c, c2, flap) in enumerate(cloths):
        top = sag(x)
        m.part(f"Cloth_{k + 1}", (x, top, 0))
        wave, lean = m.r(0, 6), m.r(-0.04, 0.04)
        # (down from the rope, z): a short flap behind, then the long cloth. The rows near its end are where the stripes are woven in
        way = [(-flap, 0.075), (-0.10, 0.07), (0.045, 0.0), (-0.10, -0.07), (-long * 0.38, -0.08), (-long * 0.66, -0.09), (-long * 0.74, -0.09), (-long * 0.86, -0.095), (-long, -0.10)]
        band = (lambda f: 0.74 < f < 0.86) if k % 2 else (lambda f: 0.66 < f < 0.74 or f > 0.86)
        def hang(u, v, x=x, wide=wide, top=top, way=way, wave=wave, lean=lean, long=long):
            t = u * (len(way) - 1)
            i = min(int(t), len(way) - 2)
            (ya, za), (yb, zb) = way[i], way[i + 1]
            y, z = ya + (yb - ya) * (t - i), za + (zb - za) * (t - i)
            far = max(0.0, -y / long)
            px = x + (v - 0.5) * wide * (1 - 0.07 * far) + lean * far * 3
            return (px, top + sag(px) - sag(x) + y - (0.16 * abs(math.sin(v * 7 + wave)) if u == 1 else 0), z + 0.07 * math.sin(v * 4 + wave) * far)
        m.sheet(hang, len(way) - 1, 2, c, thick=0.03, vary=0.02, facevary=0.05, tone=lambda p, n, top=top, long=long, c2=c2, band=band: c2 if p.z < 0.03 and band((top - p.y) / long) else None)
    m.part("Desert_Cloth_Line")
    return done(m, 0.5, 0.30, ground=None)


# ---------------------------------------------------------------- where the town ends: the old harbour
def tide(m, floor, sides=lambda p: True):
    """Dry green-grey lines where the water stood, 2.3 m, 3.5 m and 4.4 m above the floor of the sea, and everything below them a little greyer."""
    def mark(p):
        if not sides(p):
            return WEED, 0.0
        h = p.y - floor + 0.10 * noise(Vector((p.x * 0.35, p.z * 0.35, 4.0)))
        t = max(0.78 * math.exp(-((h - 3.5) / 0.30) ** 2), 0.55 * math.exp(-((h - 2.3) / 0.24) ** 2), 0.45 * math.exp(-((h - 4.4) / 0.20) ** 2))
        return WEED, max(t, 0.24 if h < 3.5 else 0.0)
    return tint(m, mark)


@model((22, 10), (200, 12), (60, 30))
def Desert_Quay():
    """A piece of the old harbour wall, of big sandstone blocks: 12 m long (x), 3 m thick, 7.5 m tall. Its top is level, you walk on it
    (y = 7.5). (0, 0, 0) is the middle of its foot, it reaches 1 m into the ground. The side that looked at the water is -z: iron rings,
    rungs to climb, and the dry green-grey lines where the water stood. A bollard stands on top. Pieces can stand in a row."""
    m = Model("Desert_Quay", 359)
    W, T, TOP, LOW = 6.0, 1.5, 7.5, -1.0
    levels = [LOW, 0.0] + [TOP * i / 8 for i in range(1, 9)]
    m.push((-W, 0, -T))
    stones(m, 2 * W, LOW, TOP, levels=levels, lay=2.0, bevel=0.08, out=0.07, gone=0.02, ends=(True, True))
    # ---- three iron rings for the ropes of ships, and rungs up the wall
    for x, y, tilt in ((2.2, 5.75, 6), (6.9, 5.80, -4), (10.6, 5.70, 9)):
        clamp(m, (x - 0.2, y + 0.42, -0.06), (x + 0.2, y + 0.42, -0.06), (0, 0, -1), 0.06, IRON)
        m.push((x, y + 0.40, -0.14), (-8, 0, tilt))
        tube(m, [(math.sin(k * math.pi / 4) * 0.50, -0.50 + math.cos(k * math.pi / 4) * 0.50, 0) for k in range(9)], [0.07] * 9, RUST if x > 3 else IRON, sides=4, up=(0, 0, 1), wobble=0.02)
        m.pop()
    for k in range(7):
        clamp(m, (4.15 + m.r(-0.02, 0.02), 0.95 + k * 0.92, -0.06), (4.75 + m.r(-0.02, 0.02), 0.95 + k * 0.92 + m.r(-0.03, 0.03), -0.06), (0, 0, -1), 0.04, IRON if k % 3 else RUST)
    crack(m, [(8.6, 7.2, -0.08), (8.9, 6.3, -0.08), (8.55, 5.4, -0.08), (8.85, 4.5, -0.08), (8.7, 3.8, -0.08)], (0, 0, -1), staples=(0.2, 0.55, 0.85), r=0.03, wide=0.7)
    # ---- two piles of wood the ships lay against, and a fender of knitted rope that still hangs from a ring
    for x, h, lean in ((0.95, 6.5, 0.10), (7.85, 5.6, -0.16)):
        m.log((x - lean, -0.6, -0.30), (x + lean, h, -0.25), 0.21, WOOD, r1=0.17, sides=6, bevel=0, mat="bark", cut=mix(WOOD2, CREAM, 0.3))
        for y in (h - 0.7, h * 0.45):
            m.box((x + lean * (2 * y / h - 1) * 0.9, y, -0.36), (0.50, 0.13, 0.36), IRON if y > 3 else RUST, rot=(0, 0, m.r(-3, 3)), bevel=0, crooked=0.01)
    stick(m, (10.62, 5.15, -0.16), (10.66, 4.45, -0.24), 0.022, ROPE)
    m.ball((10.66, 4.10, -0.36), (0.30, 0.42, 0.30), PLUM, detail=1, mat="knit", smooth=False)
    m.pop()
    m.push((W, 0, T), (0, 180, 0))  # the side of the land: rough
    stones(m, 2 * W, LOW, TOP, levels=[LOW, 0.5, 1.9, 3.3, 4.7, 6.1, TOP], lay=1.7, bevel=0.08, out=0.07, ends=(True, True))
    m.pop()
    for at, yaw in (((W, 0, -T), -90), ((-W, 0, T), 90)):
        m.push(at, (0, yaw, 0))
        stones(m, 2 * T, LOW, TOP, levels=levels, lay=1.7, bevel=0.08, out=0.07, ends=(True, True))
        m.pop()
    paving(m, -W, W, -T, T, TOP, row=1.5, lay=1.35, ends=(True, True))
    # ---- the bollard, with what is left of a rope
    m.push((3.4, TOP - 0.02, -0.45), (3, 0, -4), 1.4)
    m.lathe((0, 0, 0), [(0.34, 0), (0.30, 0.10), (0.23, 0.50), (0.36, 0.64), (0.36, 0.78), (0.20, 0.88), (0, 0.90)], IRON, sides=8, tone=lambda p, n: RUST if noise(p * 2.3) > 0.12 else None)
    m.lathe((0, 0.20, 0), [(0.27, 0), (0.31, 0.04), (0.30, 0.15), (0.26, 0.18)], ROPE, sides=8, wobble=0.04, mat="knit")
    m.pop()
    tube(m, [(3.80, TOP + 0.36, -0.4), (4.3, TOP + 0.06, -0.75), (4.7, TOP + 0.05, -1.2), (4.82, TOP + 0.04, -1.58), (4.85, TOP - 0.7, -1.66)], [0.04] * 5, ROPE, sides=4, vary=0.05)
    done(m, 1.0, 0.42, ground=None, rays=20)
    return tide(m, 0.0, lambda p: p.z < 1.3 and p.y < 7.3)


@model((150, 14), (90, 8), (200, 30))
def Desert_Quay_Stairs():
    """The stairs down the harbour wall to the floor of the sea: 4 m wide, 7.5 m down over 18 m, thirty steps of 0.25 x 0.6 m, worn
    hollow in the middle by all the feet. (0, 0, 0) is the middle of the top edge, level with the top of the quay; the stairs go down
    towards +z and end at y = -7.5, z = 18. Their sides are walls of the same blocks and reach 1 m below the last step. The water lines of
    the quay run over them at the same heights."""
    m = Model("Desert_Quay_Stairs", 367)
    wide, rise, run, n = 2.0, 0.25, 0.6, 30
    worn = dye(mix(STONE2, CREAM, 0.35), "stone")
    for i in range(n):
        y, z0, z1 = -rise * (i + 1), run * i, run * (i + 1)
        cuts = [-wide, -0.75 + m.r(-0.25, 0.25), 0.75 + m.r(-0.25, 0.25), wide]
        for k, (a, b) in enumerate(zip(cuts, cuts[1:])):
            mid = k == 1
            if (i, k) in ((11, 2), (21, 0)):  # a stone of a step is gone
                seen(m, [(a, y - 0.16, z0), (b, y - 0.16, z0), (b, y - 0.16, z1), (a, y - 0.16, z1)], (0, 99, 0), HOLE, vary=0)
                seen(m, [(a, y - 0.16, z0), (b, y - 0.16, z0), (b, y + rise, z0), (a, y + rise, z0)], (0, 0, 99), HOLE, vary=0)
                continue
            dip, back_ = (m.r(0.035, 0.07), m.r(0.03, 0.08)) if mid else (m.r(0.0, 0.015), m.r(0.0, 0.02))  # the middle is trodden down, its edge worn back
            c = (worn if mid else STONE2) if (i + k) % 3 else STONE
            top = [(a + 0.012, y + m.r(-0.01, 0.01), z0), (b - 0.012, y + m.r(-0.01, 0.01), z0), (b - 0.012, y - dip, z1 - 0.07 - back_), (a + 0.012, y - dip, z1 - 0.07 - back_)]
            seen(m, top, (0, 99, 0), c, vary=0.07)
            nose = [top[3], top[2], (b - 0.012, y - 0.07 - dip, z1 - back_ * 0.4), (a + 0.012, y - 0.07 - dip, z1 - back_ * 0.4)]
            seen(m, nose, (0, 99, 99), mix(c, WARM, 0.25), vary=0.04)
            seen(m, [nose[3], nose[2], (b - 0.012, y - rise - 0.02, z1), (a + 0.012, y - rise - 0.02, z1)], (0, 0, 99), mix(c, STONE_DARK, 0.30), vary=0.06)
        for s in (-1, 1):  # the end of the step, seen from the side
            seen(m, [(s * wide, y, z0), (s * wide, y, z1), (s * wide, y - rise, z1)], (s * 99, y, z0), STONE if i % 2 else STONE2, vary=0.06)
    low = n * -rise - 1.0
    line = lambda z: -rise - z * rise / run
    seen(m, [(-wide, -rise - 0.03, 0), (wide, -rise - 0.03, 0), (wide, line(n * run) - 0.03, n * run), (-wide, line(n * run) - 0.03, n * run)], (0, 99, 0), SHADE, vary=0)  # under the steps: no light through the joints
    for at, yaw, f in (((-wide, 0, n * run), 90, lambda x: line(n * run - x)), ((wide, 0, 0), -90, line)):
        m.push(at, (0, yaw, 0))
        stones(m, n * run, low, 0.0, row=0.85, lay=2.1, bevel=0.08, out=0.06, ceil=f, gone=0.02, ends=(True, True), backing=None)
        seen(m, [(0, low, 0.07), (n * run, low, 0.07), (n * run, f(n * run), 0.07), (0, f(0), 0.07)], (0, 0, -99), STONE_DARK, vary=0)
        m.pop()
    m.push((-wide, 0, 0))  # the back, where the stairs lean against the quay
    stones(m, 2 * wide, low, -rise, row=1.4, lay=1.5, bevel=0.08, ends=(True, True))
    m.pop()
    m.push((wide, 0, n * run), (0, 180, 0))
    stones(m, 2 * wide, low, n * -rise, row=1.0, lay=1.6, bevel=0.08, ends=(True, True))
    m.pop()
    # ---- sand has blown onto the lowest steps, and somebody laid a board over a missing stone
    m.box((1.35, -rise * 12 + 0.02, run * 11.5), (1.15, 0.06, 0.52), WOOD2, rot=(0, 6, 0), bevel=0, crooked=0.02, vary=0.08)
    heap(m, (-1.2, -rise * 29, run * 28.6), 0.85, 0.6, 0.30, sides=8)
    heap(m, (0.9, -rise * 27, run * 26.6), 0.7, 0.45, 0.22, sides=8)
    heap(m, (-1.45, -rise * 24, run * 23.5), 0.5, 0.4, 0.2, sides=7)
    done(m, 0.8, 0.40, ground=None, rays=20)
    return tide(m, -7.5)


def link(m, at, rot, long, wide, r, color):
    """One link of a chain: an oval that stands in the local x-y plane."""
    m.push(at, rot)
    pts = [(math.sin(k * math.pi / 4) * wide / 2 * (1.0 if k % 4 else 0.88), math.cos(k * math.pi / 4) * long / 2 * (1.0 if k % 2 == 0 else 0.92), 0) for k in range(9)]
    tube(m, pts, [r] * 9, color, sides=4, up=(0, 0, 1), wobble=0.03, vary=0.05, tone=lambda p, n: RUST if noise(p * 1.9) > 0.05 else None)
    return m.pop()


@model((24, 10), (-70, 8), (200, 22))
def Desert_Anchor():
    """An anchor as big as a house, left where the sea went away: 9 m long (x), 4.4 m to the tip of its upper arm. It lies on its side: the
    lower arm and the crown are in the ground, one end of the cross bar too, and three links of its chain hang from the ring and lie in the
    sand. Old iron, more rust than iron, one tin patch riveted on. It lies right at y = 0: do not set it deeper than 0.3 m."""
    m = Model("Desert_Anchor", 373)
    rusty = lambda p, n: RUST if noise(p * 0.9) > 0.02 else (dye(mix(IRON, RUST, 0.45), "metal") if noise(p * 2.1 + Vector((5, 0, 0))) > 0.1 else None)
    m.push((0.15, 0.86, 0.1), (22, 0, -5))
    tube(m, [(-3.95, 0, 0), (-1.0, 0, 0), (2.4, 0, 0), (4.05, 0, 0)], [(0.25, 0.30), (0.29, 0.35), (0.33, 0.42), (0.37, 0.48)], IRON, sides=6, up=(0, 0, 1), wobble=0.03, tone=rusty)
    arms = curve([(2.15, 3.55, 0), (2.55, 2.75, 0), (3.35, 1.55, 0), (4.10, 0, 0), (3.35, -1.55, 0), (2.55, -2.75, 0), (2.15, -3.55, 0)], 12)
    tube(m, arms, [(0.15 + 0.28 * math.sin(k / 12 * math.pi) ** 0.8, 0.12 + 0.24 * math.sin(k / 12 * math.pi) ** 0.8) for k in range(13)], IRON, sides=6, up=(0, 0, 1), wobble=0.03, tone=rusty)
    for s in (-1, 1):  # the two flukes
        tip, t = Vector((2.2, s * 3.45, 0)), Vector((-0.42, s * 0.91, 0)).normalized()
        nn = Vector((t.y, -t.x, 0)) * s
        outline = [(0.62, 0), (0.0, 0.66), (-0.95, 0.80), (-1.15, 0), (-0.95, -0.80), (0.0, -0.66)]
        v = [tuple(tip + t * a + Vector((0, 0, b)) + nn * d) for d in (-0.07, 0.07) for a, b in outline]
        m.add(v, [tuple(range(6)), tuple(range(11, 5, -1))] + [(i, (i + 1) % 6, 6 + (i + 1) % 6, 6 + i) for i in range(6)], IRON, bevel=0, vary=0.05, tone=rusty)
    for s in (-1, 1):  # the cross bar, a ball on each end
        m.log((-3.55, 0, s * 0.1), (-3.55 + m.r(-0.05, 0.05), 0, s * 2.45), 0.24, IRON, r1=0.15, sides=6, bevel=0, wobble=0.04, tone=rusty)
        m.ball((-3.55, 0, s * 2.52), (0.25, 0.25, 0.25), RUST, detail=1, smooth=False)
    m.lathe((-3.55, -0.30, 0), [(0.33, 0), (0.36, 0.08), (0.36, 0.52), (0.33, 0.60)], RUST, sides=6)
    ring = [(-4.50 + math.cos(k * math.pi / 5) * 0.52, math.sin(k * math.pi / 5) * 0.52, 0) for k in range(11)]
    tube(m, ring, [0.085] * 11, IRON, sides=5, up=(0, 0, 1), wobble=0.03, tone=rusty)
    hit = caster(m)
    patch(m, (0.9, 3, 0.02), (0, -1, 0), 0.95, 0.46, TIN2, spin=4, thread=BRASS, long=0.03, every=0.24, lift=0.04, hit=hit, mat="paintmetal")
    r, o, s_ = m.stack[-1]
    hook = o + r @ Vector((-4.72, -0.46, 0))  # the lowest point of the ring, in the world
    m.pop()
    # ---- the chain: one link hangs, one lies, one is half gone in the sand
    link(m, (hook.x - 0.02, hook.y - 0.36, hook.z), (0, 70, 4), 0.95, 0.56, 0.075, IRON)
    link(m, (hook.x - 0.45, 0.07, hook.z + 0.35), (86, 25, 0), 0.95, 0.56, 0.075, IRON)
    link(m, (hook.x - 1.10, 0.05, hook.z + 0.62), (38, 60, 20), 0.95, 0.56, 0.075, RUST)
    heap(m, (3.9, 0, 0.0), 1.9, 1.5, 0.62, sides=12)
    heap(m, (-3.3, 0, 2.3), 1.2, 0.9, 0.38, sides=9)
    return done(m, 0.9, 0.42)


@model((22, 10), (118, 8), (205, 14))
def Desert_Stable():
    """A low stable of cloth and poles for the wind-up camels, 6 m wide, 4 m tall, 5 m deep. Its front (-z) is open like a mouth, 4.6 m wide
    and 3.2 m high, with a row of cloth teeth and a curtain of cloth strips behind them: the camels roll in through the strips and are
    gone. Inside everything is dark, and its back wall is dark. A tin key hangs over the mouth, and an oil can stands beside it."""
    m = Model("Desert_Stable", 379)
    half = [(3.0, -0.12), (2.95, 1.55), (2.45, 2.85), (1.35, 3.62), (0.0, 3.92)]
    line = [(-x, y) for x, y in half] + [(x, y) for x, y in reversed(half[:-1])]
    def across(t, z):
        """the outline of the tent at z, t from 0 (left foot) to 1 (right foot): it is lower and narrower at the back"""
        f = (z + 2.4) / 4.9
        p = curve([(x, y, 0) for x, y in line], 20)[round(t * 20)]
        return (p.x * (1 - 0.12 * f), p.y * (1 - 0.16 * f) + 0.10 * math.sin(math.pi * f) * (p.y / 3.9), z)
    colors = [INDIGO, CREAM, PLUM, INDIGO, FADED, PLUM, INDIGO]
    def skin(p, n):
        if n.dot(Vector((p.x, max(0.0, p.y - 1.0) * 1.2, 0))) < 0:  # it looks inwards: dark
            return DARK
        return colors[max(0, min(6, int((p.z + 2.45) / 0.70)))]
    m.sheet(lambda u, v: across(u, -2.4 + 4.9 * v), 10, 4, INDIGO, thick=0.05, vary=0.0, facevary=0.04, tone=skin)
    back = [across(k / 20, 2.5)[:2] for k in range(21)]
    plate(m, back, 2.44, 2.52, INDIGO2, vary=0.03, tone=lambda p, n: DARK if n.z < -0.5 else None)
    # ---- the mouth: a thick rolled lip, teeth, and the strips
    lip = [Vector(across(k / 20, -2.42)) for k in range(21)]
    tube(m, lip, [0.13] * 21, PLUM, sides=5, up=(0, 0, 1), wobble=0.04, vary=0.03)
    top = lambda x: next(a.y + (b.y - a.y) * (x - a.x) / (b.x - a.x) for a, b in zip(lip, lip[1:]) if a.x <= x <= b.x and b.x - a.x > 1e-4 and a.y > 1.0 or b.y > 1.0 and a.x <= x <= b.x and b.x - a.x > 1e-4)
    for k in range(9):
        x = -2.0 + k * 0.5
        if k == 6:
            continue  # one tooth is missing
        y, tall = top(x) - 0.08, 0.42 + m.r(-0.06, 0.08)
        plate(m, [(x - 0.19, y + 0.05), (x + m.r(-0.04, 0.04), y - tall), (x + 0.19, y + 0.05)], -2.56, -2.50, CREAM, vary=0.04)
    strips = [INDIGO2, PLUM, FADED, INDIGO2, CREAM, PLUM, INDIGO2, FADED, PLUM, INDIGO2]
    for k in range(10):
        x0, x1 = -2.42 + k * 0.485, -2.42 + (k + 1) * 0.485 - 0.05
        if k == 3:
            continue  # and a strip: there you look into the dark
        y0, y1, foot = top(x0 + 0.02) - 0.05, top(x1 - 0.02) - 0.05, m.r(0.12, 0.40) if k != 7 else 1.3
        sway = m.r(0, 6)
        m.sheet(lambda u, v: (x0 + (x1 - x0) * u + 0.03 * math.sin(v * 3 + sway) * v, (y0 + (y1 - y0) * u) * (1 - v) + foot * v, -2.22 + 0.06 * math.sin(v * 4 + sway) * v), 1, 3, mix(strips[k], DARK, 0.22), thick=0.03, vary=0.03, facevary=0.05)
    seen(m, [(-2.6, 0, -2.0), (2.6, 0, -2.0), (2.25, 2.6, -2.0), (1.2, 3.35, -2.0), (-1.2, 3.35, -2.0), (-2.25, 2.6, -2.0)], (0, 1, -99), DARK, mat="plain", vary=0)  # behind the strips: nothing to see
    # ---- poles and ropes
    m.log((0, 4.05, -3.0), (0.05, 3.42, 2.95), 0.07, WOOD2, sides=5, bevel=0, mat="bark")
    for s in (-1, 1):
        tube(m, [(s * 3.12, -0.2, -2.5), (s * 3.02, 1.3, -2.55), (s * 3.10, 2.75, -2.5)], [0.09, 0.08, 0.065], WOOD2, sides=5, mat="bark")
        m.lathe((s * 3.06, 1.72, -2.52), [(0.08, 0), (0.11, 0.03), (0.11, 0.14), (0.08, 0.17)], ROPE, sides=5, mat="knit")
        rope(m, (s * 3.08, 2.6, -2.5), (s * 4.0, 0.05, -3.5), 0.05, r=0.022, parts=3)
        m.log((s * 3.94, 0.24, -3.56), (s * 4.06, -0.1, -3.44), 0.045, WOOD, sides=4, bevel=0, mat="bark")
        rope(m, (s * 2.6, 1.9, 2.3), (s * 3.7, 0.05, 3.1), 0.04, r=0.022, parts=3)
        m.log((s * 3.64, 0.22, 3.14), (s * 3.76, -0.1, 3.06), 0.045, WOOD, sides=4, bevel=0, mat="bark")
    for z in (-1.02, 0.38):  # the cloths are sewn together
        seam(m, [Vector(across(k / 20, z)) for k in range(3, 18)], (0, 0.9, -0.2), THREAD2, every=0.62, wide=0.20, r=0.016)
    hit = caster(m)
    patch(m, (1.75, 7, -0.2), (-0.35, -1, 0), 0.85, 0.75, FADED, spin=12, every=0.28, hit=hit)
    patch(m, (-2.2, 7, 1.2), (0.45, -1, 0), 0.7, 0.8, CREAM, spin=-9, every=0.28, hit=hit)
    # ---- the sign: a key like the ones in their backs. And what a camel of tin drinks
    key(m, (0, 4.02, -2.96), 1.15, TIN2, spin=14, lean=5, string=0.10, nail=False)
    m.push((3.75, 0, -2.6), (0, 30, 4))
    m.lathe((0, 0, 0), [(0.22, 0), (0.24, 0.34), (0.09, 0.46), (0.06, 0.52), (0, 0.52)], RUST, sides=7, tone=lambda p, n: TIN if 0.10 < p.y < 0.22 else None)
    tube(m, [(0.07, 0.44, 0), (0.30, 0.58, 0), (0.62, 0.86, 0)], [0.035, 0.028, 0.014], RUST, sides=4)
    tube(m, [(-0.08, 0.46, 0), (-0.30, 0.42, 0), (-0.26, 0.14, 0)], [0.02] * 3, IRON, sides=3, up=(0, 0, 1))
    m.pop()
    heap(m, (-3.0, 0, 0.4), 0.8, 2.3, 0.5, sides=10)
    heap(m, (3.05, 0, 1.0), 0.7, 1.8, 0.4, sides=9)
    heap(m, (0.4, 0, 2.6), 2.6, 0.7, 0.45, sides=10)
    return done(m, 1.0, 0.40)
