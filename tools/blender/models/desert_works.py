"""Stage 2, "Borrowed Shade": the bone sea (place 3), the works under it (place 4) and a few things for the shore. The idea is in docs/stage-2.md.
(0, 0, 0) is the point on the ground and the side towards the player is -z, unless a model says something else.

The bones are not an animal's. They belong to a stuffed toy as big as a ship: bleached cloth over wood and wire, grey-rose, with seams.
The works are the inside of a clock: dark stone, dull brass, old tin and iron that is nearly black. Nothing here glows: the game brings the light."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bmesh
from kit import Model, V, Vector, mix, noise, turn
from desert import (BRASS, CREAM, DARK, FADED, INDIGO, INDIGO2, IRON, PLUM, ROPE, RUST, SAND, THREAD, THREAD2, TIN, TIN2, WOOD, WOOD2,
                    caster, curve, done, dye, heap, patch, plate, seam, staple, stick, stroke, tube, vertebra, wrap)

VIEWS, MODELS = {}, []

# ---------------------------------------------------------------- the colors of these places
SKIN, SKIN2, SKIN_IN = dye("#b7a297", "cloth"), dye("#9d877f", "cloth"), dye("#94706f", "cloth")  # the cloth over the bones, and the inside of an ear
TOOTH, BUTTON = dye("#c6b79f", "cloth"), dye("#4b3d5c", "plain")
SEA = dye(mix(SAND, "#5f5676", 0.70), "cloth")  # the dust of the sea floor: change this one if the ground gets another color
STRAW = dye("#c2a878", "cloth")
BLOCK, BLOCK2, BLOCK_DARK = dye("#32304f", "stone"), dye("#3f3c62", "stone"), dye("#1c1a33", "stone")  # the dark stone of the works
OLD_BRASS, OLD_BRASS2 = dye("#8c6c32", "metal"), dye("#77592c", "metal")  # dull, never shining
BLACK_IRON = dye("#2d2b4a", "metal")
SLAB, SLAB2 = dye("#b9aa90", "slab"), dye("#a3957f", "slab")
ENAMEL, ENAMEL2, HAND = dye("#c9b48e", "plaster"), dye("#b29c7c", "plaster"), dye("#1d1b36", "plain")
BENCH, BENCH2 = dye("#4b3833", "wood"), dye("#5f483b", "wood")
FELT, LEATHER, SHOE = dye("#3c2d3e", "cloth"), dye("#7c5438", "leather"), dye("#2b2538", "leather")


def model(*views):
    """Puts a function into the list. views: from where the picture is taken (turn, height)."""
    def put(f):
        MODELS.append(f)
        VIEWS[f.__name__] = list(views) or [(28, 12), (90, 6)]
        return f
    return put


# ---------------------------------------------------------------- small tools
def frame(m):
    """Brings a point of the model back into the numbers we are using now. For a tone() inside a push."""
    r, o, s = m.stack[-1]
    back = r.transposed()
    return lambda p: back @ (Vector(p) - o) / s


def facing(n):
    """The turn that lays the local y (the axis of a lathe, the face of a button) along n. The local z then points down the slope."""
    n = Vector(n).normalized()
    return (math.degrees(math.acos(max(-1.0, min(1.0, n.y)))), math.degrees(math.atan2(n.x, n.z)), 0)


def hole(m, at, r):
    """Cuts every face out of the part we are working on whose middle lies nearer than r to this point."""
    bm, c = m.now["bm"], V(Vector(at)) - V(m.now["pivot"])
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if (f.calc_center_median() - c).length < r], context="FACES")


def turned(m, profile, color, a0=0.0, a1=360.0, sides=12, **more):
    """A ring, or a piece of one, around the local y axis. profile: the outline of its cut (radius, height), once around.
    Less than a full turn: closed at both ends. (kit's lathe closes a ring with a lid, this one does not.)"""
    n, full = len(profile), a1 - a0 >= 359.9
    cols = sides if full else sides + 1
    verts, faces = [], []
    for k in range(cols):
        a = math.radians(a0 + (a1 - a0) * k / sides)
        verts += [(math.cos(a) * r, y, math.sin(a) * r) for r, y in profile]
    for k in range(sides):
        b = (k + 1) % cols
        faces += [(k * n + i, k * n + (i + 1) % n, b * n + (i + 1) % n, b * n + i) for i in range(n)]
    if not full:
        faces += [tuple(range(n)), tuple(range(sides * n, (sides + 1) * n))]
    return m.add(verts, faces, color, **more)


def lying(m, at=(0, 0, 0), spin=0.0):
    """After this, desert.plate lies flat: its points are (x, z), and its z0, z1 are depths below `at` (0.7 is 0.7 m under it). Pop when done."""
    return m.push(at, (0, spin, 0)).push((0, 0, 0), (90, 0, 0))


def upright(m, at=(0, 0, 0)):
    """After this, desert.plate stands along the way: its points are (z, y), and its z0, z1 are -x. Pop when done."""
    return m.push(at, (0, -90, 0))


def wedge(m, a, b, tip, out, color, thick=0.03, **more):
    """A tongue of torn cloth or tin: a thin triangle. out: the way its upper side looks."""
    a, b, tip, d = Vector(a), Vector(b), Vector(tip), Vector(out).normalized() * thick
    return m.add([tuple(a), tuple(b), tuple(tip), tuple(a - d), tuple(b - d), tuple(tip - d)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], color, **more)


def sewn_line(m, pts, ups, color=THREAD, every=0.9, wide=0.8, r=0.06):
    """Big stitches across a line on a bent skin. ups: away from the skin, one for every point."""
    left = every * 0.5
    for i in range(len(pts) - 1):
        p, q = pts[i], pts[i + 1]
        far, along = (q - p).length, (q - p).normalized()
        while left < far:
            t = left / far
            up = ups[i].lerp(ups[i + 1], t).normalized()
            side = along.cross(up).normalized()
            x = p.lerp(q, t) + up * r * 0.6
            lean = along * wide * m.r(-0.22, 0.22)
            stick(m, x - side * wide / 2 - lean - up * r * 1.6, x + side * wide / 2 + lean - up * r * 1.6, r, color)
            left += every * m.r(0.85, 1.15)
        left -= far
    return m


def strap(m, pts, outs, wide, color, thick=0.14, count=14, inner=None):
    """A long flat piece of cloth along a path: an ear. outs: the way its upper side looks at every point. wide(t): half its width."""
    line, out = curve(pts, count), curve(outs, count)
    rows = []
    for i, (p, o) in enumerate(zip(line, out)):
        t = (line[min(i + 1, count)] - line[max(i - 1, 0)]).normalized()
        o = (o - t * o.dot(t)).normalized()
        rows.append((p, o, o.cross(t).normalized()))
    def top(i, v, part=1.0, lift=0.0):
        p, o, s = rows[i]
        w, e = wide(i / count) * part, abs(v * 2 - 1)
        return p + s * (v * 2 - 1) * w + o * (thick / 2 + lift - 0.08 * w * e * e)
    m.sheet(lambda u, v: top(round(u * count), v), count, 2, color, thick=thick, smooth=True, vary=0.02, facevary=0.03)
    if inner is not None:
        a, b = 1, count - 1
        m.sheet(lambda u, v: top(a + round(u * (b - a)), v, 0.60, 0.03), b - a, 2, inner, thick=0.03, smooth=True, vary=0.02, facevary=0.03)
    return rows


def windup_key(m, long, wing, r, color=OLD_BRASS, flat=False, loops=8, sides=4):
    """A wind-up key. Its shaft begins at (0, 0, 0) and runs towards -z, the two wings stand at its end like on the camel: you see them from behind.
    wing: how wide one of them is. flat: the wings lie in one plane with the shaft, like on a key that somebody lost."""
    m.log((0, 0, 0.03), (0, 0, -long), r, color, sides=6, bevel=0, wobble=0, vary=0.03)
    m.log((0, 0, -long * 0.10), (0, 0, -long * 0.24), r * 1.9, RUST, sides=6, bevel=0, wobble=0, vary=0.03)
    for s in (-1, 1):
        c = Vector((s * (wing * 0.5 + r * 0.5), 0, -long - (wing * 0.30 if flat else 0)))
        ring = []
        for k in range(loops + 1):
            a = k * 2 * math.pi / loops + (math.pi if s > 0 else 0)
            d = Vector((math.cos(a) * wing * 0.5, 0, math.sin(a) * wing * 0.42)) if flat else Vector((math.cos(a) * wing * 0.5, math.sin(a) * wing * 0.42, 0))
            ring.append(c + d)
        tube(m, ring, [r * 0.92] * len(ring), color, sides=sides, up=(0, 1, 0) if flat else (0, 0, 1), wobble=0, vary=0.03)
    m.ball((0, 0, -long), (r * 1.7, r * 1.7, r * 1.7), color, detail=1, vary=0.03)
    return m


def clock(m, at, r, hour, minute, yaw=0.0, lean=0.0, sides=10, rim=OLD_BRASS, face=ENAMEL, ticks=0, hands=2, crack=False, fine=False):
    """A small clock. Its back is at `at`, it looks to -z (yaw turns it around). hands: 2, 1 (the long one is lost) or 0. Gives back how far its face stands out."""
    d = r * (0.30 if fine else 0.34)
    m.push(at, (0, yaw, lean))
    here = frame(m)
    def enamel(p, n):
        q = here(p)
        return face if math.hypot(q.x, q.y) < r * 0.70 and q.z < -d * 0.5 else None
    line = [(r, 0), (r, d * 0.78), (r * 0.91, d), (r * 0.80, d * 0.62), (0, d * 0.62)] if fine else [(r, 0), (r * 0.94, d), (r * 0.80, d * 0.62), (0, d * 0.62)]
    m.lathe((0, 0, 0), line, rim, sides=sides, rot=(-90, 0, 0), tone=enamel, vary=0.05)
    zf = -(d * 0.62 + 0.004)
    def hand(angle, long, wide):
        c, s = math.cos(math.radians(angle)), math.sin(math.radians(angle))
        shape = [(-wide, -long * 0.18), (wide, -long * 0.18), (wide * 0.7, long * 0.74), (0, long), (-wide * 0.7, long * 0.74)] if fine else [(-wide, -long * 0.15), (wide, -long * 0.15), (0, long)]
        plate(m, [(x * c + y * s, -x * s + y * c) for x, y in shape], zf - r * 0.04, zf, HAND, vary=0.0)
    if hands:
        hand((hour % 12 + minute / 60) * 30, r * 0.46, r * 0.075)
    if hands > 1:
        hand(minute * 6, r * 0.70, r * 0.05)
    for k in range(ticks):
        a = math.radians(k * 360 / ticks)
        m.box((math.sin(a) * r * 0.66, math.cos(a) * r * 0.66, zf - 0.002), (r * 0.045, r * 0.15, 0.006), HAND, rot=(0, 0, -math.degrees(a)), bevel=0, crooked=0, vary=0)
    if crack:
        line = [(-0.50, 0.52), (-0.12, 0.16), (-0.30, -0.18), (0.04, -0.66)]
        for (xa, ya), (xb, yb) in zip(line, line[1:]):
            stick(m, (xa * r, ya * r, zf - 0.002), (xb * r, yb * r, zf - 0.002), r * 0.018, HAND)
    m.pop()
    return d * 0.62


# ================================================================ 3. THE BONE SEA
HEAD = [  # the cuts through the skull from its mouth to its back: z, half width, height, how much of the width stands on the ground, where it is widest
    (0.30, 2.50, 4.40, 1.00, 0.60), (0.00, 3.00, 4.95, 1.00, 0.58), (0.35, 3.55, 5.45, 1.00, 0.55), (1.10, 4.05, 5.90, 0.97, 0.50),
    (1.90, 4.75, 6.95, 0.93, 0.45), (2.80, 5.45, 8.05, 0.88, 0.42), (4.00, 5.85, 8.75, 0.84, 0.40), (5.50, 6.00, 9.00, 0.82, 0.38),
    (7.20, 5.95, 8.85, 0.82, 0.38), (8.80, 5.50, 8.20, 0.82, 0.38), (10.2, 4.50, 6.70, 0.84, 0.40), (11.2, 3.15, 4.70, 0.88, 0.42),
    (11.8, 1.60, 2.40, 0.92, 0.45), (12.0, 0.10, 0.15, 1.00, 0.50)]


def arch(a, top, g, k, w, low=3 / 22):
    """One cut through the head: from the ground on the left (w = 0) over the top to the ground on the right (w = 1)."""
    yc = k * top
    if w < low - 1e-6 or w > 1 - low + 1e-6:
        t = (w if w < low else 1 - w) / low * math.pi / 2
        x, y = a * (g + (1 - g) * math.sin(t)), -0.3 + (yc + 0.3) * (1 - math.cos(t))
        return (-x if w < low else x), y
    f = math.pi * (w - low) / (1 - 2 * low)
    c, s = math.cos(f), max(0.0, math.sin(f))
    return -a * math.copysign(abs(c) ** 0.85, c), yc + (top - yc) * s ** 0.85


def big_button(m, r, color=BUTTON, gap=0.05, sag=3.0, sides=8, thread=THREAD2):
    """A cracked button that lies on the local x-z plane and looks up: two halves, the crack runs along x. thread: what still holds two of its holes."""
    cut = [(0, 0), (r * 0.90, 0), (r, r * 0.10), (r, r * 0.22), (r * 0.82, r * 0.27), (r * 0.72, r * 0.17), (0, r * 0.15)]
    for s in (-1, 1):
        m.push((0, 0, s * gap / 2), (s * sag, s * 1.5, 0))
        turned(m, cut, color, 0 if s > 0 else 180, 180 if s > 0 else 360, sides=sides, vary=0.04, mat="plain")
        for x in (-1, 1):
            m.lathe((x * r * 0.25, r * 0.155, s * r * 0.25), [(r * 0.115, 0), (r * 0.105, r * 0.02), (0, r * 0.02)], DARK, sides=6, vary=0, mat="plain")
        m.pop()
    if thread is not None:  # two bars of thread over the crack, from hole to hole
        for x in (-1, 1):
            tube(m, [(x * r * 0.25, r * 0.16, -r * 0.25), (x * r * 0.25, r * 0.27, -r * 0.10), (x * r * 0.26, r * 0.27, r * 0.10), (x * r * 0.25, r * 0.16, r * 0.25)], [r * 0.045] * 4, thread, sides=4, up=(1, 0, 0), vary=0.04)
    return m


@model((0, 7), (34, 12), (-52, 16), (180, 28))
def Desert_Skull():
    """The skull of the toy, as big as a house: 14 m wide with its ears, 9 m tall, 12 m deep. It lies on the sea floor and the way goes through its open
    mouth: (0, 0, 0) is the middle of the mouth's floor at its front, the mouth is 5 m wide and 4.4 m high and goes 10 m into the dark (stairs go down there).
    It was a rabbit. One eye is an empty hole with its threads hanging out, in the other a cracked button still sits. Nothing holds it up from inside any more."""
    m = Model("Desert_Skull", 301)
    off = Vector((m.r(0, 9), m.r(0, 9), m.r(0, 9)))
    def skin(u, v):
        z, a, top, g, k = HEAD[round(u * (len(HEAD) - 1))]
        x, y = arch(a, top, g, k, v)
        if y > 3.0:  # it has sunk in on one side
            y -= 0.62 * math.exp(-((x - 2.4) ** 2 / 5.0 + (z - 7.4) ** 2 / 6.0))
        if x > 0 and y > 4.5:  # and that whole side hangs
            y -= 0.11 * (y - 4.5) * min(1.0, x / 3.0)
        f = 1 + 0.022 * noise(Vector((x, y, z)) * 0.3 + off) if z > 0.4 else 1.0
        return (x * f, y * f if y > 0 else y, z)
    m.sheet(skin, len(HEAD) - 1, 22, SKIN, smooth=True, vary=0.0, facevary=0.02, foot=0.20)
    # ---- the two eyes: holes in the cloth
    hit = caster(m)
    eyes = {s: hit((s * 3.05, 6.75, -6), (0, 0, 1)) for s in (-1, 1)}
    for s in (-1, 1):
        hole(m, eyes[s][0], 1.0)
    hit = caster(m)
    def lay(x, y, lift=0.08):
        """A point on the front of the head, a little above the cloth."""
        g = hit((x, y, -8), (0, 0, 1))
        return g[0] + g[1] * lift if g else None
    def sewn_ring(p, n, r0, r1, count=11):
        """Stitches all around an eye."""
        m.push(tuple(p), facing(n))
        for k in range(count):
            a = (k + m.r(-0.2, 0.2)) * 2 * math.pi / count
            stick(m, (math.cos(a) * r0, 0.20, math.sin(a) * r0), (math.cos(a) * r1, -0.12, math.sin(a) * r1), 0.05, THREAD)
        m.pop()
    # the empty one: a dark well, and the threads that held the button hang out of it
    p, n = eyes[-1]
    m.push(tuple(p), facing(n))
    well = frame(m)
    m.lathe((0, 0, 0), [(1.34, -0.32), (1.44, -0.02), (1.27, 0.27), (1.00, 0.20), (0.90, -0.06), (0.84, -1.05), (0, -1.05)], SKIN2, sides=14, smooth=True, vary=0.02,
            tone=lambda q, d: DARK if well(q).y < -0.07 and math.hypot(well(q).x, well(q).z) < 0.95 else None)
    m.pop()
    sewn_ring(p, n, 1.22, 1.72)
    down = (Vector((0, -1, 0)) + n * n.y).normalized()
    side = n.cross(down)
    for dx, long, color in ((-0.55, 2.7, THREAD), (-0.20, 4.0, PLUM), (0.15, 1.6, THREAD2), (0.50, 3.1, THREAD), (-0.02, 0.9, PLUM)):
        edge = p + down * 0.98 + side * dx + n * 0.34
        line, t = [p - n * 0.5 + side * dx * 0.5 + down * 0.3, edge], 0.55
        while t < long:
            q = lay(edge.x + 0.10 * math.sin(t * 2 + dx * 9) * t / long, edge.y - t, 0.07)
            line.append(q if q is not None and q.z < line[-1].z + 0.4 else Vector((line[-1].x, edge.y - t, line[-1].z)))
            t += 0.55
        tube(m, line, [0.036] * len(line), color, sides=4, wobble=0, vary=0.04, up=(1, 0, 0))
    # the other one: the button has cracked and slipped, but it holds
    p, n = eyes[1]
    m.push(tuple(p), facing(n))
    m.lathe((0, 0, 0), [(1.34, -0.32), (1.44, -0.02), (1.27, 0.25), (1.04, 0.12), (0, 0.03)], SKIN2, sides=14, smooth=True, vary=0.02)
    m.push((0.08, 0.13, 0.16), (9, 32, -6))
    big_button(m, 0.96, gap=0.11, sag=5.0, sides=9)
    m.pop().pop()
    sewn_ring(p, n, 1.22, 1.72)
    # ---- the seam over the top, from the mouth to the back, with stitches as long as an arm
    rows, n_ = len(HEAD) - 1, []
    line = [Vector(skin(i / rows, 0.5)) for i in range(1, rows)]
    for i in range(1, rows):
        t = Vector(skin(min(i + 1, rows) / rows, 0.5)) - Vector(skin((i - 1) / rows, 0.5))
        s = Vector(skin(i / rows, 0.5 + 1 / 22)) - Vector(skin(i / rows, 0.5 - 1 / 22))
        n_.append(t.cross(s).normalized())
    tube(m, [p + u * 0.01 for p, u in zip(line, n_)], [0.07] * len(line), dye(mix(SKIN2, THREAD, 0.3), "cloth"), sides=4, up=(1, 0, 0), wobble=0, vary=0.03)
    sewn_line(m, line, n_, THREAD, every=0.92, wide=0.95, r=0.062)
    # ---- flat teeth of cloth above the way in. Two are gone, one hangs by its last threads
    def lip(x):
        c = min(1.0, abs(x) / 2.5) ** (1 / 0.85)
        return 2.64 + 1.76 * math.sqrt(1 - c * c) ** 0.85
    for x, w, h, lean, drop in ((-2.02, 0.60, 1.00, 5, 0.0), (-0.53, 0.98, 1.58, -2, 0.0), (0.56, 0.92, 1.46, 11, 0.30), (1.42, 0.64, 1.10, -4, 0.0)):
        top = lip(x) + 0.32 - drop
        m.push((x, top, 0.10), (m.r(-5, 3), 0, lean))
        m.box((0, -h / 2, 0), (w, h, 0.26), TOOTH, bevel=0.09, crooked=0.035, taper=1.14, foot=0.12, vary=0.03)
        stick(m, (0.02, -0.12, -0.145), (-0.02, -h + 0.22, -0.145), 0.022, THREAD)
        if not drop:
            for dx in (-0.28, 0.0, 0.28):
                stick(m, (dx * w, 0.14, -0.10), (dx * w * 1.05, -0.20, -0.16), 0.026, THREAD)
        m.pop()
        if drop:
            for dx in (-0.3, 0.32):
                stick(m, (x + dx, lip(x + dx) + 0.2, 0.05), (x + dx * 0.9, top - 0.08, 0.0), 0.022, THREAD2)
    for x in (-1.36, -1.22, 2.02, 2.14):
        stick(m, (x, lip(x) + 0.15, 0.08), (x + m.r(-0.08, 0.08), lip(x) - m.r(0.25, 0.75), 0.02), 0.022, THREAD if x < 0 else THREAD2)
    # ---- the mouth is a dark throat with the wooden hoops of the head in it
    m.sheet(lambda u, v: (*arch(2.53, 4.43, 1.0, 0.60, v), 10.3 - 9.97 * u), 3, 12, DARK, thick=0.14, vary=0, facevary=0.012, mat="plain")
    # (A dark wall closed the throat here. The way goes on through it into the works, so it is open: the game sets a door there.)
    for z in (3.4, 6.4):
        tube(m, [Vector((*arch(2.43, 4.31, 1.0, 0.60, w), z)) for w in (0.0, 0.07, 3 / 22, 0.26, 0.38, 0.5, 0.62, 0.74, 19 / 22, 0.93, 1.0)], [0.13] * 11, dye(mix(WOOD, DARK, 0.35), "wood"), sides=4, up=(0, 0, 1))
    # ---- mended, and torn again
    m.push((0, 0, 0), (0, 0, 0), 4.0)
    hit4 = caster(m)
    def mend(x, y, w, h, color, **more):
        """A patch as big as a room, laid on the way the cloth looks there."""
        g = hit((x, y, -8), (0, 0, 1))
        patch(m, tuple((g[0] + g[1] * 3.0) / 4), tuple(-g[1]), w / 4, h / 4, color, hit=hit4, **{"every": 0.115, "long": 0.06, **more})
        return g
    mend(-4.3, 3.3, 2.2, 1.9, SKIN2, spin=8, n=4)
    mend(1.25, 7.7, 1.5, 1.25, dye(mix(PLUM, SKIN, 0.45), "cloth"), spin=-9, n=3, thread=THREAD2)
    patch(m, (2.7 / 4, 4, 7.2 / 4), (0, -1, 0), 2.9 / 4, 2.5 / 4, dye(mix(FADED, SKIN, 0.65), "cloth"), spin=14, n=4, every=0.115, long=0.06, hit=hit4)
    p, n = mend(4.6, 3.5, 1.7, 1.5, DARK, spin=-6, n=3, thread=None, lift=0.012, thick=0.004, mat="plain")  # here the cloth is gone
    m.pop()
    # and you see the wire it was built on
    m.push(tuple(p + n * 0.10), facing(n))
    for k in (-1, 0, 1):
        tube(m, [(-0.85, -0.04, 0.5 * k + 0.04), (0, 0.03, 0.5 * k), (0.85, -0.04, 0.5 * k - 0.05)], [0.03] * 3, IRON, sides=3, wobble=0, up=(0, 1, 0))
        tube(m, [(0.55 * k + 0.05, -0.02, -0.75), (0.55 * k, 0.06, 0), (0.55 * k - 0.04, -0.02, 0.75)], [0.03] * 3, IRON, sides=3, wobble=0, up=(0, 1, 0))
    wedge(m, (-0.80, -0.04, 0.66), (-0.05, -0.04, 0.72), (-0.50, 0.12, 1.85), (0, 1, 0), SKIN2, thick=0.04)  # what is left of the cloth hangs below the hole
    wedge(m, (0.30, -0.04, 0.70), (0.78, -0.04, 0.66), (0.62, 0.08, 1.12), (0, 1, 0), SKIN2, thick=0.04)
    m.pop()
    # ---- the ears hang down both sides, as on the rabbit. One reaches the ground and trails away behind, one has torn through: its end lies where it fell
    wide = lambda t: 0.80 * math.sin(math.pi * (0.16 + 0.76 * t)) ** 0.55 * (0.6 if t > 0.96 else 1.0)
    strap(m, [(-2.8, 8.42, 5.7), (-4.7, 7.62, 5.8), (-6.1, 5.6, 5.9), (-6.5, 3.4, 5.95), (-6.55, 1.5, 6.0), (-6.4, 0.34, 6.5), (-6.15, 0.17, 7.8), (-5.85, 0.15, 9.2), (-5.3, 0.13, 10.4), (-4.7, 0.11, 11.3)],
          [(-0.45, 0.9, 0), (-0.7, 0.7, 0), (-0.95, 0.3, 0), (-1, 0, 0), (-1, 0.05, 0), (-0.7, 0.7, 0), (0, 1, 0), (0, 1, 0), (0, 1, 0), (0, 1, 0)], wide, SKIN, count=15, inner=SKIN_IN)
    hit = caster(m)
    def above(x, z, lift=0.20):
        g = hit((x, 14, z), (0, -1, 0))
        return g[0] + g[1] * lift, g[1]
    top = [above(2.8, 5.7), above(4.6, 5.8)]
    strap(m, [q for q, _ in top] + [(6.02, 5.5, 5.9), (6.42, 4.1, 5.95), (6.5, 3.3, 5.97)], [u for _, u in top] + [(0.95, 0.3, 0), (1, 0, 0), (1, 0, 0)], lambda t: 0.56 + 0.26 * t, SKIN2, count=8, inner=SKIN_IN)
    for dz, long, color in ((-0.55, 0.9, THREAD), (-0.1, 1.7, THREAD2), (0.45, 0.6, THREAD)):
        tube(m, [(6.5, 3.5, 5.97 + dz), (6.56, 3.1, 5.97 + dz), (6.5 + m.r(-0.1, 0.1), 3.2 - long, 6.0 + dz * 1.1)], [0.034] * 3, color, sides=4, wobble=0, up=(0, 0, 1))
    for dz in (-0.3, 0.3):
        tube(m, [(6.5, 3.6, 5.97 + dz), (6.6, 3.0, 5.97 + dz), (6.95, 2.6, 5.97 + dz * 1.5)], [0.03] * 3, IRON, sides=3, wobble=0, up=(0, 0, 1))
    strap(m, [(6.2, 0.14, 5.0), (6.2, 0.20, 6.3), (6.1, 0.52, 7.4), (5.8, 0.16, 8.6), (5.2, 0.13, 9.9), (4.5, 0.11, 10.9)], [(0, 1, 0), (0, 1, 0), (0.1, 1, -0.2), (0, 1, 0), (0, 1, 0), (0, 1, 0)],
          lambda t: 0.80 * (1 - 0.6 * t ** 1.6), SKIN2, count=9, inner=SKIN_IN)
    # ---- the dust has begun to take it
    heap(m, (-6.3, 0, 6.7), 0.75, 1.5, 0.62, SEA, sides=12)
    heap(m, (-5.5, 0, 10.2), 1.2, 1.1, 0.34, SEA, sides=10)
    heap(m, (6.05, 0, 7.6), 0.9, 1.5, 0.40, SEA, sides=10)
    heap(m, (4.6, 0, 10.9), 1.1, 0.9, 0.36, SEA, sides=10)
    return done(m, 1.6, 0.45)


def frames(line):
    """For every point of a line in the x-y plane: the point, the way it goes, sideways, and the way that is along z."""
    out = []
    for i, p in enumerate(line):
        t = (line[min(i + 1, len(line) - 1)] - line[max(i - 1, 0)]).normalized()
        side = t.cross(Vector((0, 0, 1))).normalized()
        out.append((p, t, side, side.cross(t)))
    return out


def rag(m, at, wide, longs, color=PLUM, other=None, wave=0.0):
    """A torn rag that hangs from `at` in the x-y plane: strips of different length side by side, gathered where it is tied."""
    n = len(longs)
    for i, long in enumerate(longs):
        x0, x1, ph = -wide / 2 + wide * i / n, -wide / 2 + wide * (i + 1) / n, m.r(0, 6)
        def f(u, v, x0=x0, x1=x1, long=long, ph=ph, i=i):
            pinch, mid = 0.35 + 0.65 * min(1.0, v * 3.5), (x0 + x1) / 2
            x = (mid + (x0 + (x1 - x0) * u - mid) * (1.12 - 0.85 * v ** 1.7)) * pinch  # every strip ends in a point: it tore along the thread
            end = 0.30 * (u if i % 2 else 1 - u) if v == 1 else 0
            return (at[0] + x + 0.06 * math.sin(v * 5 + ph) * v, at[1] - long * v - end, at[2] + 0.12 * math.sin(v * 4 + ph) * v + wave * v * v)
        m.sheet(f, 1, 5, other if other is not None and i % 2 else color, thick=0.03, vary=0.03, facevary=0.05)
    return m


def rib(m, pts, torn=None, color=SKIN, count=16):
    """One giant rib along a line in the x-y plane: cloth over wood. torn: between these two points the cloth is gone and you see the wire."""
    line = curve(pts, count)
    fr = frames(line)
    def rad(k):
        f = 1 + 0.10 * math.sin(math.pi * min(1.0, k / 9))
        return (0.47 - 0.22 * k / count) * f, (0.58 - 0.26 * k / count) * f
    for a, b in ([(0, count)] if not torn else [(0, torn[0]), (torn[1], count)]):
        ends = [fr[k] for k in (a, b) if torn and k in torn]
        dark = (lambda p, n, ends=ends: DARK if any(abs(n.dot(e[1])) > 0.9 and (p - e[0]).length < 0.9 for e in ends) else None) if ends else None
        tube(m, line[a:b + 1], [rad(k) for k in range(a, b + 1)], color, sides=8, wobble=0.05, up=(0, 0, 1), tone=dark)
        front = [fr[k][0] + fr[k][3] * rad(k)[1] * (-1 if fr[k][3].z > 0 else 1) for k in range(max(a, 1), b + 1)]
        seam(m, front, (0, 0, -1), THREAD, every=0.62, wide=0.44, r=0.036)
    if torn:
        a, b = torn
        tube(m, line[a - 1:b + 2], [0.16] * (b - a + 3), WOOD2, sides=5, up=(0, 0, 1), mat="bark")
        around = lambda k, ang, f=0.94: fr[k][0] + fr[k][2] * math.cos(ang) * rad(k)[0] * f + fr[k][3] * math.sin(ang) * rad(k)[1] * f
        for k in range(a, b + 1):
            ring = [around(k, j * math.pi / 4) for j in range(9)]
            tube(m, ring, [0.028] * 9, IRON, sides=3, up=tuple(fr[k][1]), wobble=0)
        for j in range(6):
            ang = j * math.pi / 3 + 0.4
            if j == 2:  # one wire has snapped and stands out
                p = around(a, ang)
                out = (p - fr[a][0]).normalized()
                tube(m, [p, around(a + 1, ang, 1.25), around(a + 1, ang, 1.5) + fr[a][1] * 0.5 + out * 0.3], [0.028] * 3, IRON, sides=3, wobble=0)
                continue
            tube(m, [around(k, ang) for k in range(a, b + 1)], [0.028] * (b - a + 1), IRON, sides=3, wobble=0)
        for k, way in ((a, 1), (b, -1)):  # tongues of cloth around the hole
            for j in range(5):
                ang = j * 1.26 + 0.3 * k
                tip = around(k, ang, 1.06) + fr[k][1] * way * m.r(0.35, 0.8) + Vector((0, -m.r(0.05, 0.3), 0))
                wedge(m, around(k, ang - 0.36, 1.0), around(k, ang + 0.36, 1.0), tip, tip - fr[k][0], color, thick=0.035)
    return line, fr, rad


@model((14, 5), (62, 8), (194, 10))
def Desert_Rib_Giant():
    """One arch of the nave: two ribs that meet 10.2 m up under a bone of the back (11 m to its tip), 13 m wide at the ground (14 m with the dust
    at their feet). The way goes through along z.
    Rags of plum cloth hang from them. They are their own parts, Rag_1 and Rag_2, and their turning point is where they are tied: the game lifts them in the wind.
    On the right rib the cloth is torn and you see the wood and the wire the toy was built on."""
    m = Model("Desert_Rib_Giant", 307)
    way = lambda s: [(s * 6.03, -0.7, 0.05), (s * 6.22, 2.8, 0.10 * s), (s * 5.95, 6.0, 0), (s * 4.5, 8.8, -0.06 * s), (s * 2.2, 10.1, 0), (s * 0.3, 10.28, 0)]
    left, fl, rl = rib(m, way(-1))
    right, fr_, rr = rib(m, way(1), torn=(6, 9), color=SKIN2)
    vertebra(m, (0, 10.0, 0), 0.9, rot=(0, 90, 0), color=SKIN)
    wrap(m, (-0.75, 10.2, 0), (-0.45, 10.25, 0), (0.33, 0.42), 3, ROPE, 0.06)
    wrap(m, (0.45, 10.25, 0), (0.75, 10.2, 0), (0.33, 0.42), 3, ROPE, 0.06)
    # the left rib broke once: a splint of wood and rope
    p, q = left[4], left[6]
    wrap(m, tuple(p), tuple(p.lerp(left[5], 0.5)), (rl(4)[0] + 0.03, rl(4)[1] + 0.03), 3, ROPE, 0.06)
    wrap(m, tuple(left[5].lerp(q, 0.5)), tuple(q), (rl(6)[0] + 0.03, rl(6)[1] + 0.03), 3, ROPE, 0.06)
    m.log(tuple(p + Vector((-0.1, -0.3, -rl(4)[1] - 0.07))), tuple(q + Vector((-0.1, 0.3, -rl(6)[1] - 0.07))), 0.09, WOOD2, sides=5, mat="bark", cut=CREAM)
    m.push((0, 0, 0), (0, 0, 0), 2.5)
    patch(m, (-6.27 / 2.5, 1.9 / 2.5, -2), (0, 0, 1), 0.20, 0.34, dye(mix(PLUM, SKIN, 0.5), "cloth"), spin=5, n=2, every=0.13, long=0.05)
    m.pop()
    for s in (-1, 1):
        heap(m, (s * 6.08, 0, 0.05), 0.95, 1.25, 0.55, SEA, sides=12)
    # ---- the rags
    tie = left[11] + fl[11][2] * rl(11)[0] * (1 if fl[11][2].y < 0 else -1)
    wrap(m, tuple(left[11] - fl[11][1] * 0.12), tuple(left[11] + fl[11][1] * 0.12), (rl(11)[0] + 0.02, rl(11)[1] + 0.02), 2, PLUM, 0.07)
    m.part("Rag_1", tuple(tie))
    rag(m, tie, 1.9, (4.5, 3.1, 3.9, 2.2), PLUM, dye(mix(PLUM, INDIGO, 0.4), "cloth"), wave=0.03)
    tie = right[8] + fr_[8][2] * rr(8)[0] * (1 if fr_[8][2].y < 0 else -1) + Vector((0, 0, -0.2))
    m.part("Rag_2", tuple(tie))
    rag(m, tie, 1.3, (2.9, 1.7, 2.4), PLUM, dye(mix(PLUM, SKIN, 0.3), "cloth"), wave=-0.04)
    m.part("Desert_Rib_Giant")
    return done(m, 1.2, 0.42)


def bone_cut(w, h, top):
    """The cut through one bone of the back: flat on top, so that you can walk on it."""
    return [(-0.46 * w, top), (0.46 * w, top), (0.5 * w, top - 0.09 * h), (0.5 * w, top - 0.66 * h), (0.36 * w, top - 0.93 * h), (0.12 * w, top - h),
            (-0.12 * w, top - h), (-0.36 * w, top - 0.93 * h), (-0.5 * w, top - 0.66 * h), (-0.5 * w, top - 0.09 * h)]


@model((62, 14), (8, 9), (90, 58))
def Desert_Spine_Bridge():
    """The backbone of the toy lies across a crack as a bridge: 14 m long along z, 2.3 m wide (2.1 m of it flat, 3.2 m with the
    stumps of its ribs, which hang down beside it). (0, 0, 0) is its middle and y = 0 is the ground at both ends.
    You walk on its top: it lies 0.14 m above the ground at the ends and about 0.27 m in the middle, bumpy, no step higher than 0.15 m.
    The bones hang 1.2 m below that into the crack, their fins 2 m. Thirteen bones with a cushion between each two, so no foot falls through."""
    m = Model("Desert_Spine_Bridge", 311)
    n, long = 13, 0.95
    pitch = (14.0 - long) / (n - 1)
    tops, last = [], 0.14
    for k in range(n):
        want = 0.14 if k in (0, n - 1) else 0.21 if k in (1, n - 2) else 0.27 + m.r(-0.04, 0.04)
        last = max(last - 0.09, min(last + 0.09, want))
        tops.append(last)
    spot = {}
    for k in range(n):
        w, h, top = (2.3 if 0 < k < n - 1 else 2.15), 1.30 + m.r(-0.08, 0.08), tops[k]
        zc = -7.0 + k * pitch + long / 2
        color = SKIN2 if k in (2, 5, 9) else SKIN
        m.push((m.r(-0.04, 0.04), 0, zc), (0, m.r(-2.5, 2.5), m.r(-1.4, 1.4)))
        cut = bone_cut(w, h, top)
        verts, faces, c = [], [], len(cut)
        for z, s in ((-long / 2, 0.97), (-long / 2 + 0.10, 1.0), (-long / 2 + 0.24, 0.92), (long / 2 - 0.24, 0.92), (long / 2 - 0.10, 1.0), (long / 2, 0.97)):
            verts += [(x * s + m.r(-0.012, 0.012), top - (top - y) * s, z) for x, y in cut]
        for i in range(5):
            faces += [(i * c + j, i * c + (j + 1) % c, (i + 1) * c + (j + 1) % c, (i + 1) * c + j) for j in range(c)]
        faces += [tuple(range(c)), tuple(range(5 * c, 6 * c))]
        m.add(verts, faces, color, vary=0.05, facevary=0.03)
        low = top - h
        if k not in (0, 4, n - 1):  # the fin of the bone hangs down: the back lies belly up
            m.hull([(sx * 0.26, low + 0.12, sz * 0.30) for sx in (-1, 1) for sz in (-1, 1)] + [(sx * 0.08, low - 0.62, -0.18) for sx in (-1, 1)] + [(sx * 0.08, low - 0.80, 0.22) for sx in (-1, 1)] + [(sx * 0.10, low - 0.42, 0.37) for sx in (-1, 1)], color, bevel=0.04)
        if k % 2 == 0:  # every bone was sewn shut on top
            seam(m, [(-0.44 * w, top, m.r(-0.08, 0.08)), (0.44 * w, top, m.r(-0.08, 0.08))], (0, 1, 0), THREAD, every=0.34, wide=0.22, r=0.02)
        for s in {3: (1,), 7: (-1,), 8: (-1, 1), 10: (1,)}.get(k, ()):  # what is left of the ribs
            tube(m, [(s * w * 0.46, top - 0.48, 0), (s * (w / 2 + 0.24), top - 0.66, 0.04), (s * (w / 2 + 0.44), top - 1.05, 0.08)], [(0.17, 0.21), (0.14, 0.17), (0.09, 0.11)], color, sides=6, wobble=0.05)
            stick(m, (s * (w / 2 + 0.42), top - 1.0, 0.08), (s * (w / 2 + 0.60), top - 1.42, 0.16), 0.02, IRON)
        m.pop()
        spot[k] = (zc, w, h, top)
    for k in range(n - 1):  # the cushions between them
        (za, w, h, ta), (zb, _, _, tb) = spot[k], spot[k + 1]
        top = (ta + tb) / 2 - 0.06
        m.box((0, top - h * 0.40, (za + zb) / 2), (w * 0.80, h * 0.80, pitch - long + 0.12), SKIN_IN, bevel=0.05, crooked=0.02, vary=0.05)
    # ---- held together, more than once
    for k, x in ((3, 0.78), (6, -0.80), (9, 0.74)):
        zg, top = (spot[k][0] + spot[k + 1][0]) / 2, max(spot[k][3], spot[k + 1][3])
        staple(m, (x, top + 0.005, zg - 0.30), (x + 0.03, top + 0.005, zg + 0.30), (0, 1, 0), 0.035)
    zg, w = (spot[6][0] + spot[7][0]) / 2, spot[6][1]
    staple(m, (-w / 2 - 0.01, -0.25, zg - 0.32), (-w / 2 - 0.01, -0.22, zg + 0.32), (-1, 0, 0), 0.045)
    m.push((0, 0, 0), (0, 0, 0), 2.0)
    patch(m, (-0.22, 2, spot[5][0] / 2), (0, -1, 0), 0.50, 0.34, dye(mix(PLUM, SKIN, 0.45), "cloth"), spin=8, n=2, lift=0.012, thick=0.008, every=0.12, long=0.05)
    patch(m, (0.2, 2, spot[10][0] / 2), (0, -1, 0), 0.40, 0.30, dye(mix(FADED, SKIN, 0.5), "cloth"), spin=-12, n=2, lift=0.012, thick=0.008, thread=THREAD2, every=0.12, long=0.05)
    m.pop()
    for s, z in ((-1, -6.75), (1, -6.6), (-1, 6.65), (1, 6.8)):  # dust at both ends: it lies on the last metre, which is ground, not over the crack
        heap(m, (s * 1.22, 0, z), 0.55, 0.45, 0.18, SEA, sides=8)
    return done(m, 0.9, 0.42, ground=None)


@model((20, 30), (95, 8))
def Desert_Button_Big():
    """The other eye of the skull: a cracked button as big as a wheel, 2.4 m across. It lies tilted in the dust, one edge 0.9 m up.
    A rest of thick thread still goes through two of its four holes and trails away."""
    m = Model("Desert_Button_Big", 317)
    m.push((0.05, 0.30, 0), (-19, 24, 9))
    big_button(m, 1.2, gap=0.07, sag=2.5, sides=10, thread=None)
    hx = 0.30
    tube(m, [(-hx, 0.10, 0.30), (-hx, 0.30, 0.30), (-hx, 0.40, 0.10), (-hx - 0.02, 0.40, -0.10), (-hx, 0.30, -0.30), (-hx, 0.10, -0.30)], [0.06] * 6, THREAD2, sides=5, up=(1, 0, 0), vary=0.04)
    m.pop()
    # the loose end has slid off the button and lies in the dust
    spin = turn((-19, 24, 9))
    on = lambda p: Vector((0.05, 0.30, 0)) + spin @ Vector(p)
    b = on((-0.42, 0.33, -1.12))
    e = Vector((b.x + 0.85, 0.05, b.z - 0.80))
    tube(m, curve([on((-0.30, 0.20, -0.30)), on((-0.34, 0.37, -0.62)), b, (b.x - 0.12, 0.07, b.z - 0.38), (b.x + 0.28, 0.05, b.z - 0.78), e], 9), [0.06] * 9 + [0.035], THREAD2, sides=5, vary=0.04)
    for a in (-0.5, 0.2, 0.9):
        stick(m, e, e + Vector((0.24 * math.cos(a), -0.01, 0.24 * math.sin(a))), 0.014, THREAD2)
    heap(m, (0.25, 0, 0.55), 1.25, 0.8, 0.36, SEA, sides=9)
    heap(m, (-0.7, 0, -0.5), 0.6, 0.5, 0.14, SEA, sides=7)
    return done(m, 0.7, 0.42)


def deck_chair(m, at, rot=(0, 0, 0), torn=None, cloth=None):
    """An old folding beach chair of wood and striped cloth, 1 m tall and 0.7 m wide. It looks along +z. torn: this stripe of its cloth has come loose."""
    cloth = cloth or (FADED, STRAW)
    m.push(at, rot)
    bar = lambda a, b, r=0.022: m.log(a, b, r, WOOD2, sides=4, bevel=0, wobble=0.03, mat="wood", vary=0.09)
    for s in (-1, 1):
        bar((s * 0.275, 0.0, 0.44), (s * 0.275, 1.00, -0.50))  # the long frame: the back
        bar((s * 0.320, 0.0, -0.40), (s * 0.320, 0.47, 0.52))  # the short one: the seat
        bar((s * 0.230, 0.02, -0.70), (s * 0.230, 0.66, -0.19), 0.019)  # the prop behind
        m.log((s * 0.245, 0.29, 0.168), (s * 0.35, 0.29, 0.168), 0.016, RUST, sides=5, bevel=0, wobble=0)
    for (y, z), x in (((1.00, -0.50), 0.31), ((0.06, 0.385), 0.31), ((0.47, 0.52), 0.355), ((0.05, -0.30), 0.355), ((0.02, -0.70), 0.26)):
        bar((-x, y, z), (x, y, z), 0.024)
    def sling(v):
        return 1.00 - 0.53 * v - 0.25 * math.sin(math.pi * v) * (0.75 + 0.25 * v), -0.50 + 1.02 * v
    for i in range(5):
        x0, x1 = -0.25 + 0.1 * i, -0.25 + 0.1 * (i + 1)
        def f(u, v, x0=x0, x1=x1, i=i):
            x = x0 + (x1 - x0) * u
            if i == torn and v > 0.4:  # it hangs from the top bar
                y, z = sling(0.4)
                return (x + 0.03 * (v - 0.4), y - (v - 0.4) * 0.72, z - 0.10 * (v - 0.4))
            y, z = sling(v)
            return (x, y - 0.012 * math.sin(math.pi * (x + 0.25) / 0.5), z)
        m.sheet(f, 1, 5, cloth[i % 2], thick=0.014, vary=0.04, facevary=0.04)
    return m.pop()


@model((150, 14), (62, 8), (20, 12))
def Desert_Deck_Chair():
    """A beach chair that somebody left: 1 m tall, 0.7 m wide, sunk a little into the dust. It looks along +z, at the place where the water was."""
    m = Model("Desert_Deck_Chair", 323)
    deck_chair(m, (0, -0.045, 0), (-3, 4, 3))
    m.push((0, 0, 0), (0, 0, 0), 0.4)  # somebody mended its cloth once
    patch(m, (0.10 / 0.4, 2.5, 0.16 / 0.4), (0, -1, 0.35), 0.16 / 0.4, 0.14 / 0.4, dye(mix(PLUM, STRAW, 0.45), "cloth"), spin=10, n=2, thread=THREAD, every=0.13, long=0.055)
    m.pop()
    heap(m, (-0.28, 0, -0.50), 0.36, 0.42, 0.13, SEA, sides=6)
    heap(m, (0.30, 0, 0.42), 0.30, 0.30, 0.09, SEA, sides=5)
    return done(m, 0.35, 0.40)


@model((150, 14), (24, 12))
def Desert_Deck_Chairs():
    """Five beach chairs in a row along x, 7 m long. They all look along +z, at the place where the water was. One has fallen over, on one the cloth has torn."""
    m = Model("Desert_Deck_Chairs", 327)
    deck_chair(m, (-3.05, -0.04, 0.05), (-2, 5, 2))
    deck_chair(m, (-1.62, -0.06, -0.06), (-4, -3, -3), torn=3, cloth=(STRAW, FADED))
    deck_chair(m, (-0.05, 0.36, 0.20), (6, 14, 96))  # this one lies on its side
    deck_chair(m, (1.52, -0.05, 0.02), (-2, 2, 4))
    deck_chair(m, (3.02, -0.07, -0.04), (-5, -6, -2), cloth=(STRAW, FADED))
    for x, z, w in ((-3.3, -0.5, 0.40), (-1.4, 0.4, 0.34), (0.1, -0.15, 0.62), (1.8, -0.5, 0.38), (3.3, 0.35, 0.42)):
        heap(m, (x, 0, z), w, w * 0.9, 0.12, SEA, sides=7)
    return done(m, 0.35, 0.40)


@model((25, 8), (118, 2))
def Desert_Umbrella():
    """A big beach umbrella, stuck in the sea floor, open: 2.6 m tall, 2.8 m across, plum and straw. It leans, one piece of its cloth is gone and one is torn,
    so the light falls through it: it is no cover."""
    m = Model("Desert_Umbrella", 331)
    m.push((0, 0, 0), (8, 0, -13))
    top, far, drop, n = 2.50, 1.42, 0.52, 8
    m.log((0, -0.45, 0), (0, top + 0.05, 0), 0.032, WOOD2, sides=6, bevel=0, wobble=0.03, mat="wood")
    m.lathe((0, top + 0.03, 0), [(0.07, 0), (0.05, 0.05), (0.02, 0.11), (0.035, 0.15), (0, 0.19)], RUST, sides=6)
    m.lathe((0, top - 0.82, 0), [(0.05, 0), (0.06, 0.02), (0.06, 0.07), (0.05, 0.09)], RUST, sides=6)
    def roof(a, v):
        r = 0.05 + (far - 0.05) * v
        return Vector((math.cos(a) * r, top - drop * v ** 1.7, math.sin(a) * r))
    for k in range(n):
        a0, a1 = k * 2 * math.pi / n, (k + 1) * 2 * math.pi / n
        stick(m, (0, top - 0.01, 0), roof(a0, 1.0) + Vector((0, -0.012, 0)), 0.012, IRON)
        if k % 2 or k in (4, 6):
            stick(m, (0, top - 0.78, 0), roof(a0, 0.5) + Vector((0, -0.02, 0)), 0.010, IRON)
        if k == 5:
            continue  # this piece is gone
        stop, color = (0.56 if k == 2 else 1.0), (PLUM if k % 2 else STRAW)
        def cloth(u, v, a0=a0, a1=a1, stop=stop):
            out = v * stop * (1 - 0.30 * u if stop < 1 and v == 1 else 1)  # the torn edge runs crooked
            p = roof(a0 + (a1 - a0) * u, out)
            p.y -= 0.07 * math.sin(math.pi * u) * out
            return p
        m.sheet(cloth, 2, 2, color, thick=0.02, vary=0.03, facevary=0.05)
        if stop == 1:  # the tongue at the rim
            a, b = roof(a0 + 0.03, 1.0), roof(a1 - 0.03, 1.0)
            wedge(m, a, b, (a + b) / 2 + Vector((0, -0.20 + m.r(-0.03, 0.03), 0)), (a + b) / 2 - Vector((0, top, 0)), color, thick=0.018)
        else:  # what tore off hangs from the next rib
            a, b = roof(a1, 0.62), roof(a1, 1.0)
            wedge(m, a, b, (a + b) / 2 + Vector((0.05, -0.62, 0.05)), (1, 0, 0), color, thick=0.018)
    m.pop()
    heap(m, (0.02, 0, 0.02), 0.42, 0.40, 0.16, SEA, sides=6)
    return done(m, 0.5, 0.40)


# ================================================================ 4. THE WORKS
def cog(m, r_in, r_root, r_tip, teeth, z0, z1, colors, start=0.0, broken=(), bare=(), bevel=0.03):
    """The rim of a gear in the x-y plane around (0, 0): one piece for every tooth, riveted together like the ring of the clock's face.
    broken: these teeth are stumps. bare: these are gone."""
    step = 2 * math.pi / teeth
    for k in range(teeth):
        at = lambda r, f, k=k: (math.cos(start + (k + f) * step) * r, math.sin(start + (k + f) * step) * r)
        pts = [at(r_in, 0.0), at(r_root, 0.0), at(r_root, 0.22)]
        if k in broken:
            tip = r_root + (r_tip - r_root) * 0.3
            pts += [at(tip, 0.30), at(tip * 0.985, 0.52), at(tip * 1.012, 0.70)]
        elif k not in bare:
            pts += [at(r_tip, 0.33), at(r_tip, 0.67)]
        pts += [at(r_root, 0.78), at(r_root, 1.0), at(r_in, 1.0), at(r_in, 0.5)]
        plate(m, pts, z0 + m.r(-0.012, 0.012), z1 + m.r(-0.012, 0.012), colors[k % len(colors)], bevel=bevel, vary=0.06)


def rivet(m, at, r, way, color=BRASS):
    """A round head. way: 'x', '-x', 'y', '-y', 'z' or '-z', the side it looks to."""
    s = -1 if way[0] == "-" else 1
    rot = {"x": (0, 0, -90), "y": (0, 0, 0), "z": (90, 0, 0)}[way[-1]]
    return m.lathe(at, [(r, 0), (r * 0.65, s * r * 0.6), (0, s * r * 0.8)], color, sides=5, rot=rot, vary=0.05)


@model((16, 6), (72, 4))
def Desert_Gear_a():
    """A gear as high as a house: 7 m across, 0.6 m thick, its hub 1 m. It stands upright in the x-y plane and (0, 0, 0) is its axle: the game turns
    the whole model around z. 24 teeth of dull brass on spokes of black iron. One tooth broke off, and somebody tied a wooden one in its place."""
    m = Model("Desert_Gear_a", 337)
    cog(m, 2.70, 3.08, 3.50, 24, -0.30, 0.30, (OLD_BRASS, OLD_BRASS2, OLD_BRASS), bare=(5,), broken=(17,))
    m.push((0, 0, 0), (90, 0, 0))
    turned(m, [(2.56, -0.21), (2.74, -0.21), (2.74, 0.21), (2.56, 0.21)], BLACK_IRON, sides=24, vary=0.04)
    m.lathe((0, 0, 0), [(0.34, -0.50), (0.40, -0.42), (0.66, -0.38), (0.82, -0.26), (0.82, 0.26), (0.66, 0.38), (0.40, 0.42), (0.34, 0.50)], OLD_BRASS, sides=12, vary=0.04)
    m.pop()
    m.log((0, 0, -0.66), (0, 0, 0.66), 0.21, BLACK_IRON, sides=6, bevel=0.02, wobble=0)
    for k in range(6):
        m.push((0, 0, 0), (0, 0, k * 60 + 11))
        plate(m, [(0.62, -0.36), (2.62, -0.23), (2.62, 0.23), (0.62, 0.36)], -0.17, 0.17, BLACK_IRON, bevel=0.03, vary=0.05)
        for z in (-0.175, 0.175):  # a slot is cut into every spoke
            plate(m, [(1.05, -0.13), (2.30, -0.075), (2.30, 0.075), (1.05, 0.13)], z - 0.006, z + 0.006, HAND, vary=0)
        for z, way in ((-0.21, "-z"), (0.21, "z")):  # the rivets that hold it in the ring
            for y in (-0.12, 0.12):
                rivet(m, (2.65, y, z), 0.055, way)
        m.pop()
    # ---- the new tooth: a block of wood, tied on twice
    m.push((0, 0, 0), (0, 0, (5 + 0.5) * 15))
    m.box((3.27, 0, 0), (0.60, 0.50, 0.50), WOOD2, rot=(0, 0, 3), bevel=0.04, crooked=0.03, mat="wood")
    for y in (-0.15, 0.16):
        m.box((3.06, y, 0), (1.07, 0.07, 0.68), ROPE, rot=(0, 0, m.r(-3, 3)), bevel=0.02, crooked=0.01)
    m.pop()
    # ---- and a plate of tin over a crack in the ring
    a0, a1 = math.radians(196), math.radians(222)
    arc = [(math.cos(a0 + (a1 - a0) * t) * r, math.sin(a0 + (a1 - a0) * t) * r) for r, ts in ((2.78, (0, 0.5, 1)), (3.04, (1, 0.5, 0))) for t in ts]
    plate(m, arc, -0.335, -0.31, TIN, vary=0.05, mat="paintmetal")
    for x, y in (arc[0], arc[2], arc[3], arc[5]):
        rivet(m, (x * 0.99, y * 0.99, -0.335), 0.04, "-z")
    return done(m, 0.9, 0.42, ground=None)


@model((16, 6), (72, 4))
def Desert_Gear_b():
    """A smaller gear, 3.4 m across and 0.4 m thick, its hub 0.7 m. Upright in the x-y plane, (0, 0, 0) is its axle: the game turns it around z.
    14 teeth, five bent spokes of old tin. One tooth has broken off and nobody mended it."""
    m = Model("Desert_Gear_b", 341)
    cog(m, 1.22, 1.44, 1.70, 14, -0.20, 0.20, (OLD_BRASS2, OLD_BRASS), broken=(9,), bevel=0.025)
    m.push((0, 0, 0), (90, 0, 0))
    turned(m, [(1.12, -0.14), (1.27, -0.14), (1.27, 0.14), (1.12, 0.14)], TIN, sides=18, vary=0.04)
    m.lathe((0, 0, 0), [(0.17, -0.35), (0.21, -0.29), (0.36, -0.25), (0.43, -0.16), (0.43, 0.16), (0.36, 0.25), (0.21, 0.29), (0.17, 0.35)], OLD_BRASS, sides=10, vary=0.04)
    m.pop()
    m.log((0, 0, -0.46), (0, 0, 0.46), 0.11, BLACK_IRON, sides=6, bevel=0.012, wobble=0)
    for k in range(5):
        a = math.radians(k * 72 + 20)
        line = [(math.cos(a + 0.62 * t) * (0.36 + 0.82 * t), math.sin(a + 0.62 * t) * (0.36 + 0.82 * t)) for t in (0, 0.25, 0.5, 0.75, 1.0)]
        stroke(m, line, 0.25, -0.10, 0.10, TIN2 if k == 3 else TIN, bevel=0.02, vary=0.05)
        for z, way in ((-0.14, "-z"), (0.14, "z")):
            rivet(m, (line[-1][0] * 1.0, line[-1][1] * 1.0, z), 0.04, way)
        if k == 1:  # this spoke cracked, and a staple holds it
            (xa, ya), (xb, yb) = line[2], line[3]
            stick(m, ((xa + xb) / 2 - 0.10, (ya + yb) / 2 + 0.10, -0.105), ((xa + xb) / 2 + 0.09, (ya + yb) / 2 - 0.11, -0.105), 0.012, HAND)
            staple(m, (xa * 0.75 + xb * 0.25, ya * 0.75 + yb * 0.25, -0.10), (xa * 0.25 + xb * 0.75, ya * 0.25 + yb * 0.75, -0.10), (0, 0, -1), 0.022)
    return done(m, 0.6, 0.42, ground=None)


@model((20, 30), (70, 6))
def Desert_Gear_Steps():
    """A gear that lies flat like a carousel: 8 m across, 0.7 m thick. (0, 0, 0) is its axle at the height of its top, and the top is level: you ride on it,
    the game turns the whole model around y. Its ten teeth are as big as steps, 1 m wide and 0.75 m deep, and each wears a pale slab so you see where to
    put your foot. The stub of the axle in the middle stands 0.5 m high."""
    m = Model("Desert_Gear_Steps", 343)
    at = lambda r, deg: (math.cos(math.radians(deg)) * r, math.sin(math.radians(deg)) * r)
    lying(m)
    for k in range(10):
        a = k * 36
        plate(m, [at(0.85, a), at(2.45, a), at(2.45, a + 18), at(2.45, a + 36), at(0.85, a + 36), at(0.85, a + 18)], 0.0, 0.70, dye(mix(TIN, BLACK_IRON, 0.25 if k % 2 else 0.6), "paintmetal"), bevel=0.03, vary=0.05)
        b = a + 18
        plate(m, [at(2.45, b), at(3.28, b), at(3.28, b + 18), at(3.28, b + 36), at(2.45, b + 36), at(2.45, b + 18)], 0.0, 0.70, BLACK_IRON, bevel=0.03, vary=0.06)
        plate(m, [at(3.22, a + 7.5), at(4.0, a + 11), at(4.0, a + 18), at(4.0, a + 25), at(3.22, a + 28.5), at(3.22, a + 18)], 0.0, 0.70, OLD_BRASS if k % 3 else OLD_BRASS2, bevel=0.035, vary=0.06)
        plate(m, [at(3.34, a + 9.6), at(3.90, a + 12.4), at(3.90, a + 23.6), at(3.34, a + 26.4)], -0.012, 0.03, SLAB2 if k in (2, 7) else SLAB, vary=0.05)
    m.pop().pop()
    m.lathe((0, 0, 0), [(0.97, -0.03), (0.92, 0.05), (0.50, 0.09), (0.44, 0.40), (0.30, 0.46), (0, 0.48)], OLD_BRASS, sides=12, vary=0.04)
    for k in range(10):
        x, z = at(2.28, k * 36 + 9)
        rivet(m, (x, 0, z), 0.06, "y")
        x, z = at(2.28, k * 36 + 27)
        rivet(m, (x, 0, z), 0.06, "y")
    return done(m, 0.8, 0.40, ground=None)


@model((0, 0), (35, 3), (160, 3))
def Desert_Pendulum():
    """The pendulum of the clock, 11 m long. (0, 0, 0) is the pin it hangs on. It hangs down along -y and the game swings it around z.
    A rod of black iron and a heavy bob of dull brass, 2.6 m across and 0.7 m thick, with a face stamped into both sides. The face sleeps."""
    m = Model("Desert_Pendulum", 347)
    far, yc = 1.30, -9.55
    m.push((0, 0, 0), (90, 0, 0))
    turned(m, [(0.10, -0.07), (0.25, -0.07), (0.25, 0.07), (0.10, 0.07)], BLACK_IRON, sides=10, vary=0.04)
    m.pop()
    m.box((0, -0.50, 0), (0.20, 0.56, 0.12), BLACK_IRON, bevel=0.03, crooked=0.01, taper=1.35)
    for y0, y1 in ((-0.74, -3.2), (-3.2, -5.8), (-5.8, -8.45)):
        m.box((m.r(-0.008, 0.008), (y0 + y1) / 2, 0), (0.15, y0 - y1 + 0.02, 0.09), BLACK_IRON, bevel=0.02, crooked=0.01, vary=0.06)
        m.lathe((0, y1, 0), [(0.10, -0.13), (0.15, -0.08), (0.15, 0.08), (0.10, 0.13)], OLD_BRASS2, sides=8, vary=0.04)
    cut = [(0, 0.36), (0.55, 0.33), (0.95, 0.25), (1.20, 0.14), (1.30, 0.05)]
    m.lathe((0, yc, 0), [(r, -z) for r, z in cut] + [(r, z) for r, z in reversed(cut)], OLD_BRASS, sides=20, rot=(90, 0, 0), smooth=True, vary=0.03)
    m.push((0, yc, 0), (90, 0, 0))
    turned(m, [(1.25, -0.11), (1.37, -0.11), (1.37, 0.11), (1.25, 0.11)], OLD_BRASS2, sides=20, vary=0.04)
    m.pop()
    m.box((0, yc + 1.30, 0), (0.36, 0.42, 0.22), BLACK_IRON, bevel=0.04, crooked=0.012)
    m.lathe((0, yc - far - 0.05, 0), [(0.10, 0.0), (0.16, -0.03), (0.16, -0.11), (0.06, -0.14)], BLACK_IRON, sides=6)
    def on(x, y, s, lift=0.012):
        """A point on the bob. s: -1 the side towards the player, 1 the other."""
        r = min(1.29, math.hypot(x, y))
        for (ra, za), (rb, zb) in zip(cut, cut[1:]):
            if r <= rb:
                return Vector((x, yc + y, s * (za + (zb - za) * (r - ra) / (rb - ra) + lift)))
    for s in (-1, 1):
        line = lambda pts, r=0.028, s=s: tube(m, [on(x, y, s) for x, y in pts], [r] * len(pts), HAND, sides=3, wobble=0, up=(0, 0, 1), vary=0)
        for e in (-1, 1):
            m.ball(tuple(on(e * 0.46, 0.21, s, -0.035)), (0.27, 0.17, 0.07), OLD_BRASS, detail=2, vary=0)  # the lid is down: the same brass, so nobody takes it for an open eye
            line([(e * 0.20, 0.17), (e * 0.31, 0.09), (e * 0.46, 0.055), (e * 0.61, 0.09), (e * 0.73, 0.17)])
            line([(e * 0.17, 0.56), (e * 0.44, 0.52), (e * 0.78, 0.38)], 0.034)  # a brow that has given up
        line([(0.03, 0.30), (0.05, -0.02), (0.15, -0.16), (0.03, -0.22), (-0.10, -0.17)])
        line([(-0.27, -0.57), (-0.09, -0.50), (0.09, -0.50), (0.27, -0.57)], 0.03)
        line([(-0.08, -0.70), (0.08, -0.70)])
        for k in range(16):  # short rays around it, like on the sun of the clock's hand
            a = k * math.pi / 8 + 0.2
            stick(m, on(math.cos(a) * 0.98, math.sin(a) * 0.98, s), on(math.cos(a) * 1.16, math.sin(a) * 1.16, s), 0.022, HAND)
    return done(m, 0.6, 0.42, ground=None)


@model((20, 5), (110, 8), (200, 6))
def Desert_Works_Pillar():
    """A pillar of the hall: 1.6 m thick, 9 m tall. Drums of dark stone with bands of dull brass, and small round clocks set into all four sides
    at different heights. Every one shows another time, and none of them goes."""
    m = Model("Desert_Works_Pillar", 353)
    m.box((0, 0.24, 0), (1.62, 0.50, 1.62), BLOCK2, rot=(0, 2, 0), bevel=0.07, crooked=0.02)
    m.box((0, 0.61, 0), (1.52, 0.28, 1.52), BLOCK, bevel=0.06, crooked=0.02)
    y = 0.74
    for k, h in enumerate((1.50, 1.46, 1.54, 1.48, 1.50)):
        m.box((m.r(-0.015, 0.015), y + h / 2, m.r(-0.015, 0.015)), (1.40, h + 0.01, 1.40), BLOCK if k % 2 else BLOCK2, rot=(0, m.r(-1.6, 1.6), 0), bevel=0.10, crooked=0.02, vary=0.05)
        y += h
        m.box((0, y, 0), (1.52, 0.20, 1.52), OLD_BRASS if k % 2 else OLD_BRASS2, rot=(0, m.r(-1, 1), 0), bevel=0.035, crooked=0.012)
        for x in (-0.45, 0.45):
            rivet(m, (x, y, -0.76), 0.04, "-z")
            rivet(m, (x, y, 0.76), 0.04, "z")
            rivet(m, (-0.76, y, x), 0.04, "-x")
            rivet(m, (0.76, y, x), 0.04, "x")
    m.box((0, 8.50, 0), (1.50, 0.38, 1.50), BLOCK, bevel=0.07, crooked=0.02)
    m.box((0, 8.83, 0), (1.62, 0.34, 1.62), BLOCK2, rot=(0, -1.5, 0), bevel=0.07, crooked=0.02)
    side = {"f": (0, lambda o, y: (o, y, -0.665)), "l": (90, lambda o, y: (-0.665, y, o)), "r": (-90, lambda o, y: (0.665, y, o)), "b": (180, lambda o, y: (o, y, 0.665))}
    clocks = [("f", 0.05, 1.50, 0.33, 12), ("f", -0.20, 3.00, 0.22, 0), ("f", 0.16, 4.50, 0.28, 4), ("f", -0.04, 6.00, 0.36, 12), ("l", 0.10, 2.95, 0.26, 4), ("l", -0.14, 4.45, 0.30, 0),
              ("l", 0.12, 7.45, 0.20, 0), ("r", 0.0, 1.45, 0.24, 0), ("r", 0.18, 4.40, 0.34, 12), ("r", -0.10, 5.95, 0.25, 4), ("r", 0.05, 7.50, 0.20, 0), ("b", 0.0, 2.95, 0.30, 4), ("b", -0.10, 5.95, 0.26, 0)]
    for k, (where, o, y, r, ticks) in enumerate(clocks):
        yaw, place = side[where]
        clock(m, place(o, y), r, m.rnd.randrange(12), m.rnd.randrange(60), yaw=yaw, lean=m.r(-7, 7), sides=10, rim=(OLD_BRASS, TIN, OLD_BRASS2)[k % 3], face=HAND if k == 9 else ENAMEL2 if k % 4 == 1 else ENAMEL,
              ticks=0 if k == 9 else ticks, hands=1 if k == 5 else 0 if k == 9 else 2, crack=k in (2, 8), fine=True)  # one has fallen out (k = 9): only its ring is left
    # ---- a thin pipe up one corner, and a crack that somebody stapled
    tube(m, [(0.80, 0.45, -0.80), (0.81, 4.3, -0.80), (0.80, 8.32, -0.81)], [0.05] * 3, OLD_BRASS, sides=5, up=(0, 0, 1), wobble=0.02)
    for y in (2.24, 5.24, 8.22):
        m.box((0.78, y, -0.78), (0.16, 0.08, 0.16), BLACK_IRON, rot=(0, 45, 0), bevel=0, crooked=0.01)
    line = [(-0.50, 8.12), (-0.32, 7.62), (-0.46, 7.22), (-0.22, 6.90)]
    for (xa, ya), (xb, yb) in zip(line, line[1:]):
        stick(m, (xa, ya, -0.712), (xb, yb, -0.712), 0.02, HAND)
    for y in (7.85, 7.35):
        staple(m, (-0.62, y, -0.705), (-0.18, y - 0.03, -0.705), (0, 0, -1), 0.03)
    return done(m, 0.7, 0.42)


@model((0, 3), (32, 8), (205, 6))
def Desert_Works_Wall():
    """A piece of the corridor's wall: 6 m wide, 9 m tall, 0.6 m thick, its front is the -z side. Big blocks of dark stone, and between them thirty niches
    with thirty small clocks. They have all stopped, each at another time. A pipe runs along its foot and one along its top (they go on in the next piece),
    and a crack climbs down from the top, held by staples."""
    m = Model("Desert_Works_Wall", 359)
    m.box((0, 4.5, 0.05), (5.94, 8.96, 0.42), BLOCK_DARK, bevel=0, crooked=0, vary=0)
    spots, split = [], {8: 1.15, 7: 1.0, 6: 1.3}  # the crack: in these rows a stone has broken in two near this x
    for i, count in enumerate((0, 4, 5, 4, 4, 5, 4, 4, 0)):
        xs = sorted(-3 + 6 * (j + 0.5) / count + m.r(-0.15, 0.15) + (0.10 if i % 2 else -0.10) for j in range(count))
        edges = [-3.0] + [e for x in xs for e in (x - 0.36, x + 0.36)] + [3.0]
        stones = []
        for a, b in zip(edges[::2], edges[1::2]):
            n = max(1, round((b - a) / 1.4))
            cuts = [a] + [a + (b - a) * (j + m.r(-0.15, 0.15)) / n for j in range(1, n)] + [b]
            stones += list(zip(cuts, cuts[1:]))
        if i in split:  # the stone nearest to the crack breaks
            k = min(range(len(stones)), key=lambda j: abs((stones[j][0] + stones[j][1]) / 2 - split[i]) + (9 if stones[j][1] - stones[j][0] < 0.7 else 0))
            a, b = stones[k]
            c = (a + b) / 2 + m.r(-0.08, 0.08)
            stones[k:k + 1] = [(a, c - 0.07), (c + 0.07, b)]
            split[i] = c
        for a, b in stones:
            m.box(((a + b) / 2, i + 0.5, m.r(-0.012, 0.012)), (b - a + 0.01, 1.01, 0.60 + m.r(-0.02, 0.04)), BLOCK2 if m.rnd.random() < 0.3 else BLOCK, bevel=0.055, crooked=0.018, vary=0.08)
        spots += [(x, i + 0.5) for x in xs]
    for k, (x, y) in enumerate(spots):
        r = m.r(0.20, 0.285)
        clock(m, (x + m.r(-0.03, 0.03), y + m.r(-0.10, 0.12), -0.155), r, m.rnd.randrange(12), m.rnd.randrange(60), sides=8, rim=(OLD_BRASS, OLD_BRASS2, TIN, OLD_BRASS, BLACK_IRON)[k % 5],
              face=ENAMEL2 if k % 3 == 1 else ENAMEL, hands=1 if k in (4, 17, 23) else 0 if k == 11 else 2)
    # ---- the crack, and what holds it
    for i in (8, 7, 6):
        x = split[i]
        staple(m, (x - 0.30, i + 0.72, -0.315), (x + 0.30, i + 0.70, -0.315), (0, 0, -1), 0.035)
        if i != 7:
            staple(m, (x - 0.28, i + 0.26, -0.315), (x + 0.30, i + 0.29, -0.315), (0, 0, -1), 0.035)
    # ---- pipes
    for y, r in ((0.62, 0.07), (8.40, 0.05)):
        m.log((-3.0, y, -0.39), (3.0, y, -0.39), r, OLD_BRASS, sides=6, bevel=0, wobble=0.02, vary=0.04)
        for x in (-2.2, 0.1, 2.3):
            m.box((x, y, -0.36), (0.14, r * 2 + 0.10, 0.14), BLACK_IRON, bevel=0, crooked=0.01)
    tube(m, [(-1.3, 0.62, -0.39), (-1.3, 0.90, -0.39), (-1.3, 0.98, -0.30)], [0.05] * 3, OLD_BRASS2, sides=5, up=(1, 0, 0), wobble=0)
    m.push((1.55, 8.40, -0.47), (-90, 0, 0))  # a small wheel to shut it
    turned(m, [(0.12, 0.0), (0.16, 0.0), (0.16, 0.035), (0.12, 0.035)], RUST, sides=8)
    for a in (0, 90):
        m.box((0, 0.018, 0), (0.26, 0.025, 0.03), RUST, rot=(0, a, 0), bevel=0, crooked=0)
    m.pop()
    return done(m, 0.7, 0.42)


@model((20, -30), (70, -16), (10, 62))
def Desert_Works_Ceiling():
    """A piece of the ceiling of the hall: 8 x 8 m, 0.8 m thick. (0, 0, 0) is the middle of its lower side, you see it from below.
    Four heavy beams of dark stone run along x, with thinner slabs between them (0.32 m higher). ONE long crack runs through all of it along z:
    a real gap about 0.35 m wide, so the game can let red light fall through it. Two brass staples under it. One has given up."""
    m = Model("Desert_Works_Ceiling", 361)
    crack = [(-4.0, -1.30), (-3.2, -0.90), (-2.4, -1.25), (-1.5, -0.50), (-0.7, -0.75), (0.2, 0.05), (1.0, -0.20), (1.9, 0.55), (2.8, 0.30), (3.5, 0.90), (4.0, 0.70)]  # z, x
    def mid(z):
        for (za, xa), (zb, xb) in zip(crack, crack[1:]):
            if z <= zb:
                return xa + (xb - xa) * (z - za) / (zb - za)
        return crack[-1][1]
    lying(m)
    for k, (za, zb) in enumerate(zip((-4.0, -3.45, -2.55, -1.45, -0.55, 0.55, 1.45, 2.55, 3.45), (-3.45, -2.55, -1.45, -0.55, 0.55, 1.45, 2.55, 3.45, 4.0))):
        beam = k % 2 == 1
        zs = [za] + [z for z, _ in crack if za + 0.05 < z < zb - 0.05] + [zb]
        for s in (-1, 1):
            edge = [(mid(z) + s * (0.175 + m.r(-0.03, 0.07)), z) for z in zs]
            if beam:
                plate(m, [(s * 4.0, za)] + edge + [(s * 4.0, zb)], -0.80, 0.0, BLOCK2 if (k + s) % 4 == 0 else BLOCK, bevel=0.06, vary=0.06)
            else:
                cut = s * (2.1 + m.r(-0.5, 0.5))
                slab = dye(mix(BLOCK, BLOCK_DARK, 0.45), "stone")
                plate(m, [(s * 4.0, za), (cut, za), (cut, zb), (s * 4.0, zb)], -0.80, -0.32 + m.r(-0.02, 0.02), slab, bevel=0.035, vary=0.07)
                plate(m, [(cut, za)] + edge + [(cut, zb)], -0.80, -0.32 + m.r(-0.02, 0.03), slab, bevel=0.035, vary=0.07)
    m.pop().pop()
    m.box((mid(1.75) + 0.02, 0.50, 1.75), (0.52, 0.30, 0.44), BLOCK2, rot=(8, 24, 31), bevel=0.05, crooked=0.03)  # a piece broke off and got stuck in the crack
    x = mid(-1.0)
    staple(m, (x - 0.62, 0.0, -1.02), (x + 0.60, 0.0, -0.98), (0, -1, 0), 0.05)
    x = mid(3.0)
    m.log((x - 0.60, -0.05, 3.0), (x - 0.05, -0.24, 3.04), 0.05, BRASS, sides=5, bevel=0, wobble=0.02)  # this one broke and hangs
    m.log((x - 0.60, -0.10, 3.0), (x - 0.60, 0.08, 3.0), 0.052, BRASS, sides=5, bevel=0, wobble=0.02)
    m.log((x + 0.58, -0.08, 3.0), (x + 0.58, 0.08, 3.0), 0.052, BRASS, sides=5, bevel=0, wobble=0.02)
    return done(m, 0.6, 0.40, ground=None)


@model((0, 10), (150, 14), (90, 4))
def Desert_Bench():
    """A long waiting bench of dark wood: 4 m long, 0.6 m deep, 1.34 m to the knobs of its posts. (0, 0, 0) is on the floor under the middle of the seat.
    The seat is 0.5 m high and has four places, at x = -1.5, -0.5, 0.5 and 1.5: put a Desert_Sitter at the same point and it sits. Who sits here looks
    along +z, so the player comes from behind. The back is open between 0.65 and 1.0 m: the keys in their backs stick out through it and can turn."""
    m = Model("Desert_Bench", 367)
    for z in (-0.17, 0.0, 0.17):
        m.box((m.r(-0.01, 0.01), 0.47 + m.r(-0.004, 0.004), z), (4.0, 0.06, 0.162), BENCH2 if z == 0 else BENCH, bevel=0.016, crooked=0.008, vary=0.08)
    lean = lambda y: -0.27 - 0.07 * y  # where the back is at this height
    for x in (-1.94, -1.0, 0.0, 1.0, 1.94):
        m.box((x, 0.22, 0.20), (0.07, 0.44, 0.07), BENCH, bevel=0.012, crooked=0.01)
        m.box((x, 0.415, -0.03), (0.055, 0.06, 0.52), BENCH, bevel=0.01, crooked=0.008)
        m.push((x, 0, -0.27), (-4, 0, 0))
        m.box((0, 0.62, 0), (0.07, 1.24, 0.065), BENCH, bevel=0.014, crooked=0.01)
        m.lathe((0, 1.24, 0), [(0.03, 0), (0.055, 0.03), (0.045, 0.075), (0, 0.10)], BENCH2, sides=6, mat="wood")
        m.pop()
    m.box((0, 0.60, lean(0.60) - 0.045), (3.96, 0.085, 0.03), BENCH2, rot=(-4, 0, 0), bevel=0.01, crooked=0.008, vary=0.08)
    m.box((0, 1.065, lean(1.065) - 0.047), (3.96, 0.13, 0.035), BENCH, rot=(-4, 0, 0), bevel=0.012, crooked=0.008, vary=0.08)
    m.box((0, 0.15, 0.20), (3.9, 0.04, 0.04), BENCH2, bevel=0.008, crooked=0.006)
    for x in (-1.5, -0.5, 0.5, 1.5):  # a small brass plate for every place. Nothing is written on them any more
        m.box((x + m.r(-0.02, 0.02), 1.065, lean(1.065) - 0.068), (0.13, 0.07, 0.012), BRASS, rot=(-4, 0, m.r(-4, 4)), bevel=0, crooked=0.004)
    for s in (-1, 1):  # arms of black iron
        tube(m, curve([(s * 1.94, 0.80, lean(0.80) + 0.02), (s * 1.945, 0.83, -0.02), (s * 1.945, 0.77, 0.22), (s * 1.94, 0.60, 0.27), (s * 1.94, 0.46, 0.215)], 6), [0.022] * 7, BLACK_IRON, sides=5, up=(1, 0, 0), wobble=0)
    m.box((0.62, 0.60, lean(0.60) - 0.068), (0.52, 0.11, 0.018), WOOD2, rot=(-4, 0, 3), bevel=0.006, crooked=0.006)  # a rail that was mended
    for dx in (-0.2, 0.2):
        rivet(m, (0.62 + dx, 0.60 + dx * 0.05, lean(0.60) - 0.078), 0.012, "-z", IRON)
    return done(m, 0.35, 0.42)


def sitter(m, k, lean, bow, yaw, tilt, coat, legs, hands, knee=(0.118, 0.09, 0.315), ankle=(0.118, -0.19, 0.345), head=1.0, key=1.0, collar=None):
    """What the three who wait have in common: a body of cloth on a frame of tin, a head of stamped tin with its lids down, and a wind-up key in the back.
    It sits on (0, 0.5, 0) and looks along +z. k: how big it is. lean, bow: how far body and head hang forward. hands(s): where the hand of side s rests.
    The key is its own part "Key": its turning point lies on its axis, which runs along z. Leaves the model in the frame of the seat: pop once."""
    m.push((0, 0.5, 0), (0, 0, 0), k)
    turn_ = turn((lean, 0, 0))
    mid = Vector((0, 0.08, -0.10)) + turn_ @ Vector((0, 0.17, 0))
    body = []
    for y in (-0.80, -0.50, -0.10, 0.35, 0.70, 0.92, 0.985):  # a sack that is wider at the bottom, flat where it sits
        r = math.sqrt(1 - y * y)
        body.append((mid + turn_ @ Vector((0, 0.275 * y, 0)), (0.195 * r * (1 - 0.16 * y), 0.155 * r * (1 - 0.10 * y))))
    tube(m, [p for p, _ in body], [r for _, r in body], coat, sides=10, up=(0, 0, 1), wobble=0.015, smooth=True)
    nb = mid + turn_ @ Vector((0, 0.262, 0))
    m.lathe(tuple(nb - turn_ @ Vector((0, 0.035, 0))), [(0.105, 0), (0.122, 0.03), (0.07, 0.058)], collar or coat, sides=8, rot=(lean, 0, 0))
    m.log(tuple(nb), tuple(nb + turn_ @ Vector((0, 0.08, 0))), 0.024, IRON, sides=5, bevel=0, wobble=0)
    neck = (tuple(nb + turn_ @ Vector((0, 0.07, 0))), (lean + bow, yaw, tilt), head)
    # ---- the head: two halves of tin with a seam from ear to ear, the face pressed into the front one
    m.push(*neck)
    m.ball((0, 0.135, 0.012), (0.150, 0.156, 0.150), TIN, detail=2, vary=0)
    m.push((0, 0.135, 0.012), (90, 0, 0))
    turned(m, [(0.146, -0.012), (0.173, 0.0), (0.146, 0.012)], TIN2, sides=10, vary=0.03)
    m.pop()
    for s in (-1, 1):
        m.ball((s * 0.058, 0.153, 0.142), (0.047, 0.035, 0.024), TIN2, detail=1, vary=0)  # the lid is down
        stick(m, (s * 0.103, 0.139, 0.122), (s * 0.058, 0.124, 0.158), 0.006, HAND)
        stick(m, (s * 0.058, 0.124, 0.158), (s * 0.016, 0.139, 0.163), 0.006, HAND)
        stick(m, (s * 0.04, 0.066, 0.146), (s * 0.045, 0.02, 0.107), 0.005, HAND)  # the jaw of a puppet
    m.lathe((0, 0.112, 0.158), [(0.020, 0), (0.012, 0.03), (0, 0.042)], TIN, sides=5, rot=(90, 0, 0))
    stick(m, (-0.04, 0.066, 0.146), (0.04, 0.066, 0.146), 0.006, HAND)
    m.pop()
    # ---- arms and legs: a sleeve, a joint, a tube of tin
    for s in (-1, 1):
        sh, t = mid + turn_ @ Vector((s * 0.185, 0.15, 0.0)), Vector(hands(s))
        e = sh.lerp(t, 0.52) + Vector((s * 0.045, -0.02, -0.055))
        tube(m, [sh + Vector((0, 0.03, 0)), sh.lerp(e, 0.4), e], [0.042, 0.064, 0.048], coat, sides=7, wobble=0.02, smooth=True)
        m.ball(tuple(e), (0.036, 0.036, 0.036), TIN, detail=1, vary=0)
        m.log(tuple(e), tuple(t), 0.022, TIN, sides=5, bevel=0, wobble=0, vary=0.03)
        m.ball(tuple(t), (0.036, 0.028, 0.048), TIN2, detail=1, vary=0)
        kn, an = Vector((s * knee[0], knee[1], knee[2])), Vector((s * ankle[0], ankle[1], ankle[2]))
        hipj = Vector((s * 0.10, 0.075, -0.06))
        tube(m, [hipj, hipj.lerp(kn, 0.5), kn], [0.066, 0.080, 0.064], legs, sides=7, wobble=0.02, smooth=True)
        m.ball(tuple(kn), (0.05, 0.05, 0.05), TIN, detail=1, vary=0)
        m.log(tuple(kn), tuple(an), 0.024, TIN, sides=5, bevel=0, wobble=0, vary=0.03)
        if an.y < kn.y - 0.1:  # the legs hang and do not reach the floor
            m.ball(tuple(an + Vector((0, -0.025, 0.04))), (0.046, 0.036, 0.082), SHOE, detail=1, vary=0)
        else:  # too short to bend at the edge: they lie on the seat
            m.ball(tuple(an + Vector((0, 0.035, 0.02))), (0.046, 0.082, 0.040), SHOE, detail=1, vary=0)
    # ---- the key
    back = mid + turn_ @ Vector((0, 0.03, -0.150))
    m.lathe(tuple(back + Vector((0, 0, 0.02))), [(0.058, 0), (0.05, 0.04), (0, 0.045)], BRASS, sides=8, rot=(-90, 0, 0))
    pivot = back + Vector((0, 0, -0.03))
    m.part("Key", (0, 0.5 + k * pivot.y, k * pivot.z))
    m.push(tuple(pivot), (0, 0, 17), key)
    windup_key(m, (k * pivot.z + 0.48) / (k * key), 0.19, 0.019)  # long enough to reach through the back of the bench
    m.pop()
    m.part(m.name)
    return dict(mid=mid, turn=turn_, nb=nb, neck=neck, back=back)


def back_seam(m, ys, color=THREAD2):
    """Stitches down the middle of the back."""
    hit = caster(m)
    for y in ys:
        g = hit((0, y, -1), (0, 0, 1))
        if g:
            stick(m, g[0] + Vector((-0.024, -0.008, -0.002)), g[0] + Vector((0.024, 0.009, -0.002)), 0.0035, color)


def small_patch(m, x, y, w, h, color, spin=0.0, thread=THREAD2):
    """A patch on the back of one who waits. (desert.patch sews for things as big as a camel: here it works at two fifths of its size.)"""
    m.push((0, 0, 0), (0, 0, 0), 0.4)
    patch(m, (x / 0.4, y / 0.4, -2.5), (0, 0, 1), w / 0.4, h / 0.4, color, spin=spin, n=2, thread=thread, every=0.13, long=0.055)
    return m.pop()


@model((0, 8), (155, 8), (90, 4))
def Desert_Sitter_a():
    """One who waits, with a hat: 1.4 m to the top of the hat when it sits. Tin and an indigo coat, hunched, its hands on its knees, its lids down.
    (0, 0, 0) is on the floor under the seat (0.5 m high), it looks along +z: you see its back. The key in its back is the part Key and turns around z."""
    m = Model("Desert_Sitter_a", 371)
    b = sitter(m, 0.92, 20, 24, 0, 3, INDIGO, dye("#2b2946", "cloth"), lambda s: (s * 0.125, 0.165, 0.25))
    m.push(*b["neck"]).push((0.0, 0.262, -0.005), (-7, 0, 6))
    r = 0.135
    m.lathe((0, 0, 0), [(r * 1.72, 0.0), (r * 1.76, 0.016), (r * 1.0, 0.032), (r * 0.95, 0.10), (r * 0.98, 0.18), (r * 0.6, 0.21), (0, 0.20)], FELT, sides=10, wobble=0.03)
    m.lathe((0, 0, 0), [(r * 1.03, 0.034), (r * 1.01, 0.075)], FADED, sides=10)
    m.pop().pop()
    back_seam(m, (0.10, 0.16, 0.22, 0.43, 0.49))
    small_patch(m, 0.095, 0.40, 0.11, 0.10, dye(mix(PLUM, INDIGO, 0.3), "cloth"), spin=12)
    m.pop()
    return done(m, 0.2, 0.45, ground=None)


@model((0, 8), (155, 8), (90, 4))
def Desert_Sitter_b():
    """One who waits, with a suitcase on its knees and both hands on it: 1.2 m tall when it sits. Tin, a plum coat and a shawl, its head hangs low.
    (0, 0, 0) is on the floor under the seat (0.5 m high), it looks along +z: you see its back. The key in its back is the part Key and turns around z."""
    m = Model("Desert_Sitter_b", 373)
    b = sitter(m, 0.86, 27, 30, 0, -4, PLUM, dye("#3a2c3c", "cloth"), lambda s: (s * 0.15, 0.325, 0.23))
    m.lathe(tuple(b["nb"] - b["turn"] @ Vector((0, 0.10, 0))), [(0.238, -0.03), (0.246, 0.0), (0.175, 0.075), (0.10, 0.105)], dye(mix(FADED, INDIGO, 0.5), "knit"), sides=10, rot=(27, 0, 0), wobble=0.015, smooth=True)
    m.push((0, 0.24, 0.215), (4, 3, 0))
    m.box((0, 0, 0), (0.45, 0.135, 0.30), LEATHER, bevel=0.02, crooked=0.01)
    for x in (-0.12, 0.12):
        m.box((x, 0, 0), (0.036, 0.15, 0.315), SHOE, bevel=0, crooked=0.004)
        m.box((x * 1.45, 0.012, 0.153), (0.035, 0.03, 0.012), BRASS, bevel=0, crooked=0.003)
    tube(m, [(-0.07, 0, 0.15), (-0.05, 0, 0.195), (0.05, 0, 0.195), (0.07, 0, 0.15)], [0.012] * 4, SHOE, sides=4, up=(0, 1, 0), wobble=0)
    stick(m, (0.06, 0, 0.19), (0.17, -0.07, 0.165), 0.004, THREAD2)  # a tag on a thread. Nothing is written on it
    m.box((0.19, -0.10, 0.162), (0.06, 0.085, 0.006), CREAM, rot=(0, 0, -24), bevel=0, crooked=0.004)
    m.pop()
    back_seam(m, (0.10, 0.16, 0.22))
    small_patch(m, -0.09, 0.15, 0.12, 0.10, dye(mix(FADED, PLUM, 0.5), "cloth"), spin=-10)
    m.pop()
    return done(m, 0.2, 0.45, ground=None)


@model((0, 8), (155, 8), (90, 4))
def Desert_Sitter_c():
    """One who waits, small like a child: 1.05 m tall on the seat. Its legs are too short to hang down, so they lie on the bench. Its head is turned to the
    place beside it (to -x), where nobody sits. Its key is nearly as big as the others'. (0, 0, 0) is on the floor under the seat (0.5 m high), it looks
    along +z: you see its back. The key in its back is the part Key and turns around z."""
    m = Model("Desert_Sitter_c", 377)
    coat = dye(mix(FADED, CREAM, 0.25), "cloth")
    b = sitter(m, 0.60, 10, 14, -30, -8, coat, INDIGO2, lambda s: (s * 0.215, 0.03, 0.03), knee=(0.105, 0.075, 0.16), ankle=(0.105, 0.065, 0.335), head=1.2, key=1.4)
    nb, wool = b["nb"], dye(PLUM, "knit")
    m.lathe(tuple(nb + Vector((0, -0.01, 0))), [(0.10, -0.03), (0.135, -0.01), (0.135, 0.03), (0.10, 0.05)], wool, sides=8, rot=(12, 0, 4), wobble=0.05)
    m.sheet(lambda u, v: (0.075 + 0.075 * v + 0.01 * math.sin(u * 7), nb.y - 0.02 - 0.44 * u, nb.z - 0.125 - 0.075 * math.sin(u * 2.2) - 0.02 * u), 5, 1, wool, thick=0.02, vary=0.03)  # the end of its scarf hangs down its back
    back_seam(m, (0.10, 0.16, 0.22, 0.42))
    for y in (0.20, 0.30, 0.40):  # three buttons, and the lowest hangs by its thread
        g = caster(m)((0, y, 1), (0, 0, -1))
        m.ball(tuple(g[0] + Vector((0.012 if y < 0.25 else 0, -0.018 if y < 0.25 else 0, 0.004))), (0.02, 0.02, 0.012), DARK, detail=1, vary=0, mat="plain")
    m.pop()
    return done(m, 0.2, 0.45, ground=None)


@model((0, 4), (40, 12))
def Desert_Clock_Small():
    """A wall clock, 0.6 m across and 0.1 m deep. (0, 0, 0) is the middle of its back, on the wall, and its face looks to -z. The glass is gone, the face is cracked.
    The two hands are their own parts, Hand_Long and Hand_Short: both point up, at twelve, and turn around z in the middle of the face.
    Give every clock in the corridor another time."""
    m = Model("Desert_Clock_Small", 379)
    d = clock(m, (0, 0, 0), 0.30, 0, 0, sides=16, ticks=12, hands=0, crack=True, fine=True)
    m.lathe((0, 0, -d), [(0.024, 0), (0.017, 0.034), (0, 0.040)], OLD_BRASS, sides=6, rot=(-90, 0, 0))
    m.lathe((0.085, -0.105, -d - 0.002), [(0.016, 0), (0, 0.001)], HAND, sides=6, rot=(-90, 0, 0), vary=0)  # where it was wound up
    m.push((0, 0.315, -0.03), (90, 0, 0))
    turned(m, [(0.022, -0.008), (0.040, -0.008), (0.040, 0.008), (0.022, 0.008)], OLD_BRASS2, sides=8)
    m.pop()
    m.part("Hand_Short", (0, 0, -d - 0.012))
    plate(m, [(-0.026, -0.03), (0.026, -0.03), (0.019, 0.085), (0.034, 0.10), (0, 0.145), (-0.034, 0.10), (-0.019, 0.085)], -d - 0.017, -d - 0.008, HAND, vary=0)
    m.part("Hand_Long", (0, 0, -d - 0.024))
    plate(m, [(-0.017, -0.04), (0.017, -0.04), (0.012, 0.16), (0, 0.215), (-0.012, 0.16)], -d - 0.029, -d - 0.020, HAND, vary=0)
    m.part("Desert_Clock_Small")
    return done(m, 0.15, 0.40, ground=None)


# ================================================================ 5. THE SHORE
@model((24, 14), (-150, 22), (0, 55))
def Desert_Hatch_Stairs():
    """The stairs out of the works: 32 steps, 0.25 m high and 0.5 m deep, 3 m wide. They climb 8 m over 16 m towards +z, inside a shaft of dark stone lined with dull brass.
    (0, 0, 0) is the middle of the front edge of the bottom step, on the floor of the hall. The top step is the ground of the shore (y = 8).
    The shaft has a roof up to z = 7.9, then a flat one under the ground, and it ends in the round hatch: a brass ring 4.2 m wide inside, its middle at
    (0, 8, 14). Desert_Hatch_Lid closes it, or lies beside it. One step is a board: it was mended."""
    m = Model("Desert_Hatch_Stairs", 389)
    for i in range(32):
        wood = i == 11
        m.box((m.r(-0.008, 0.008), (i + 1) * 0.25 - 0.17, i * 0.5 + 0.31), (3.02, 0.34, 0.62), WOOD2 if wood else (SLAB2 if m.rnd.random() < 0.3 else SLAB), bevel=0.035, crooked=0.012, vary=0.06,
              **({"mat": "wood"} if wood else {}))
    low, high = lambda z: max(0.0, (z - 1.4) / 2), lambda z: min(8.0, 3.9 + (z + 0.3) / 2)
    cuts = [-0.3, 1.4, 3.6, 5.8, 7.9, 10.0, 12.1, 14.2, 16.3]
    upright(m)
    plate(m, [(0.5, 0.0), (1.4, 0.0), (16.3, 7.45), (16.3, 7.9)], -1.78, 1.78, BLOCK_DARK, vary=0.03)  # what the steps lie on
    for s in (-1, 1):
        for k, (a, b) in enumerate(zip(cuts, cuts[1:])):
            color = TIN if (k, s) == (2, 1) else (OLD_BRASS, OLD_BRASS2)[(k + (s > 0)) % 2]
            plate(m, [(a, low(a)), (b, low(b)), (b, high(b)), (a, high(a))], -s * 1.53, -s * 1.82, BLOCK2 if (k + (s > 0)) % 3 == 0 else BLOCK, bevel=0.035, vary=0.06)  # the stone it is cut through
            plate(m, [(a + 0.012, low(a) + 0.012), (b - 0.012, low(b) + 0.012), (b - 0.012, high(b) - 0.012), (a + 0.012, high(a) - 0.012)], -s * 1.49, -s * 1.54, color, vary=0.06)  # and its lining
        for c in cuts[1:-1]:  # a strap of iron over every joint
            m.box((c, (low(c) + high(c)) / 2, -s * 1.47), (0.16, high(c) - low(c) - 0.12, 0.05), BLACK_IRON, bevel=0, crooked=0.006)
            for f in (0.2, 0.5, 0.8):
                m.lathe((c, low(c) + (high(c) - low(c)) * f, -s * 1.445), [(0.045, 0), (0.03, s * 0.03), (0, s * 0.04)], BRASS, sides=5, rot=(90, 0, 0), vary=0.05)
    for k, (a, b) in enumerate(((-0.3, 3.8), (3.8, 7.9))):
        ya, yb = 3.6 + (a + 0.3) / 2, 3.6 + (b + 0.3) / 2
        plate(m, [(a, ya + 0.03), (b, yb + 0.03), (b, yb + 0.30), (a, ya + 0.30)], -1.82, 1.82, BLOCK if k else BLOCK2, bevel=0.035, vary=0.05)
        plate(m, [(a + 0.012, ya), (b - 0.012, yb), (b - 0.012, yb + 0.04), (a + 0.012, ya + 0.04)], -1.5, 1.5, OLD_BRASS if k else OLD_BRASS2, vary=0.05)
    m.pop()
    # ---- under the ground of the shore: a flat roof, cut round where the hatch is
    lying(m, (0, 8.0, 0))
    ring = lambda x: 14.0 - math.sqrt(max(0.0, 2.1 ** 2 - x * x))
    plate(m, [(-1.8, 7.9), (1.8, 7.9)] + [(x, ring(x)) for x in (1.8, 1.2, 0.6, 0.0, -0.6, -1.2, -1.8)], 0.0, 0.22, BLOCK, vary=0.04)
    for s in (-1, 1):
        plate(m, [(s * 2.1 * math.cos(math.radians(a)), 14.0 + 2.1 * math.sin(math.radians(a))) for a in range(-44, 45, 11)], -0.012, 0.05, OLD_BRASS2, vary=0.04)
    m.pop().pop()
    m.push((0, 8.0, 14.0))
    turned(m, [(2.06, -0.06), (2.42, -0.06), (2.42, 0.08), (2.30, 0.15), (2.14, 0.15), (2.06, 0.07)], OLD_BRASS, sides=24, vary=0.04)
    for k in range(12):
        a = math.radians(k * 30 + 15)
        rivet(m, (math.cos(a) * 2.22, 0.15, math.sin(a) * 2.22), 0.05, "y")
    for x in (-0.55, 0.55):  # the hinge of the lid
        m.box((2.50, 0.08, x), (0.26, 0.22, 0.30), BLACK_IRON, bevel=0.03, crooked=0.01)
    m.log((2.52, 0.13, -0.8), (2.52, 0.13, 0.8), 0.05, BLACK_IRON, sides=6, bevel=0, wobble=0)
    m.pop()
    # ---- a rail on both sides, and the way in with its clock
    for s in (-1, 1):
        m.log((s * 1.40, 1.25, 0.3), (s * 1.40, 7.20, 12.2), 0.04, OLD_BRASS, sides=5, bevel=0, wobble=0.02)
        for k in range(5):
            z = 0.8 + k * 2.8
            m.box((s * 1.45, 1.0 + z / 2, z), (0.10, 0.05, 0.05), BLACK_IRON, bevel=0, crooked=0.005)
    for s in (-1, 1):
        m.box((s * 1.66, 1.80, -0.35), (0.42, 3.60, 0.16), OLD_BRASS2, bevel=0.04, crooked=0.015)
    m.box((0, 3.76, -0.35), (3.90, 0.40, 0.18), OLD_BRASS, bevel=0.04, crooked=0.015)
    m.box((0, 4.42, -0.22), (1.30, 0.95, 0.34), BLOCK2, bevel=0.07, crooked=0.02)
    clock(m, (0, 4.42, -0.39), 0.38, 4, 37, sides=12, ticks=12, fine=True)
    return done(m, 0.8, 0.42)


@model((28, 30), (110, 8))
def Desert_Hatch_Lid():
    """The round lid of the hatch in the clock's face: 4.5 m across, 0.3 m thick. It was thrown open and lies beside the hole on its back, a little crooked
    because its hinge lies under it. So you see its inside: brass ribs, the bolts, and the wheel that locked it. (0, 0, 0) is its middle, on the ground."""
    m = Model("Desert_Hatch_Lid", 393)
    m.push((0, 0.10, 0), (2.6, 0, -1.8))
    here = frame(m)
    m.lathe((0, 0, 0), [(2.10, 0), (2.25, 0.06), (2.25, 0.24), (2.12, 0.30), (1.96, 0.30), (1.90, 0.22), (0, 0.22)], OLD_BRASS, sides=24, vary=0.03,
            tone=lambda p, n: OLD_BRASS2 if math.hypot(here(p).x, here(p).z) < 1.8 else None)
    turned(m, [(1.20, 0.21), (1.32, 0.21), (1.32, 0.31), (1.20, 0.31)], OLD_BRASS, sides=18, vary=0.04)
    for k in range(6):
        m.push((0, 0, 0), (0, k * 60 + 8, 0))
        m.box((1.16, 0.265, 0), (1.46, 0.10, 0.11), OLD_BRASS, bevel=0.02, crooked=0.01)
        if k % 2 == 0:  # the bolts
            m.box((1.98, 0.33, 0), (0.62, 0.08, 0.15), BLACK_IRON, bevel=0.02, crooked=0.01)
            m.box((1.78, 0.35, 0), (0.12, 0.14, 0.22), BLACK_IRON, bevel=0.02, crooked=0.01)
        m.pop()
    m.lathe((0, 0, 0), [(0.46, 0.22), (0.42, 0.34), (0.16, 0.38), (0.13, 0.62), (0, 0.63)], BLACK_IRON, sides=10)
    turned(m, [(0.56, 0.52), (0.66, 0.52), (0.66, 0.60), (0.56, 0.60)], BLACK_IRON, sides=12, vary=0.04)
    for k in range(4):
        a = math.radians(k * 90 + 30)
        m.log((math.cos(a) * 0.10, 0.56, math.sin(a) * 0.10), (math.cos(a) * 0.58, 0.56, math.sin(a) * 0.58), 0.03, BLACK_IRON, sides=5, bevel=0, wobble=0)
    for k in range(12):
        a = math.radians(k * 30)
        rivet(m, (math.cos(a) * 2.04, 0.30, math.sin(a) * 2.04), 0.05, "y")
    for x in (-0.55, 0.55):  # its half of the hinge
        m.box((x, 0.10, 2.30), (0.30, 0.20, 0.30), BLACK_IRON, bevel=0.03, crooked=0.01)
    m.pop()
    heap(m, (1.75, 0, -1.35), 1.0, 0.7, 0.20, SAND, sides=8)
    return done(m, 0.6, 0.42)


@model((30, 34), (95, 10))
def Desert_Key_Lost():
    """A wind-up key as long as the rabbit, 1 m, lying on the floor along x. It fits none of those who sit and wait.
    Somebody tied a tag to it, and nothing is written on the tag."""
    m = Model("Desert_Key_Lost", 397)
    m.push((0.36, 0.042, 0.02), (0, 84, 0))
    windup_key(m, 0.60, 0.30, 0.036, flat=True, loops=10, sides=6)
    m.box((0, 0, 0.07), (0.10, 0.10, 0.15), OLD_BRASS2, bevel=0.012, crooked=0.006)  # the square end that goes into a back
    m.box((0, 0, 0.148), (0.052, 0.052, 0.008), HAND, bevel=0, crooked=0, vary=0)
    m.pop()
    stick(m, (-0.36, 0.05, 0.17), (-0.20, 0.012, 0.40), 0.006, THREAD2)
    m.box((-0.15, 0.012, 0.46), (0.19, 0.012, 0.11), CREAM, rot=(0, 28, 0), bevel=0, crooked=0.006)
    return done(m, 0.10, 0.35)
