"""Stage 2, "Borrowed Shade": a dried-out sea of sewn sand with a sunken toy town in it. The idea and the sizes are in docs/stage-2.md.
A test world: nothing of the five places uses these models. (0, 0, 0) is the point on the ground, the side towards the player is -z.

The sun stands low behind the giant, far away at +z, so the player sees the shaded side of everything. That is why the outlines are
strong and the colors a little lighter than they look in the sand. What hides you is closed down to the ground: no light under a belly."""
import math
from kit import BVHTree, Matrix, Mixed, Model, V, Vector, mix, noise, rgb

VIEWS, MODELS = {}, []


def dye(color, material):
    """A color that knows what it is made of, so no shape can forget its material."""
    c = Mixed(rgb(color))
    c.made_of = material
    return c


# ---------------------------------------------------------------- the colors of this world
SAND, SAND_LIT, SAND_DEEP = dye("#c08a50", "cloth"), dye("#dba96a", "cloth"), dye("#96663f", "cloth")
STONE, STONE2, STONE_DARK = dye("#b58c62", "stone"), dye("#c9a274", "stone"), dye("#7d5c46", "stone")
BONE, BONE2 = dye("#bda98f", "plaster"), dye("#a08a78", "plaster")  # greyer than the rabbit: ivory stays the word for "you"
TIN, TIN2 = dye("#4f8c90", "paintmetal"), dye("#6ba09c", "paintmetal")  # bluer and duller than the giant's green
RUST, IRON, BRASS = dye("#94532f", "metal"), dye("#5b4a45", "metal"), dye("#a8813a", "metal")
INDIGO, INDIGO2 = dye("#3a3a72", "cloth"), dye("#54528c", "cloth")
PLUM, FADED, CREAM = dye("#7b3a4a", "cloth"), dye("#b0714a", "cloth"), dye("#d0b88c", "cloth")
CLAY, CLAY2 = dye("#a8623f", "plaster"), dye("#8a4a38", "plaster")
WOOD, WOOD2 = dye("#6b4c38", "wood"), dye("#96745a", "wood")  # bleached by the sun
LEAF, LEAF2 = dye("#40695f", "cloth"), dye("#5b8472", "cloth")
THREAD, THREAD2, ROPE = dye("#4a2f2c", "knit"), dye("#d8c49a", "knit"), dye("#a58a5e", "knit")
GOLD, DARK = "#ffc24a", dye("#1d1b36", "plain")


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
                m = Model(name, 131 + 17 * i)
                f(m, name.rsplit("_", 1)[1])
                return m
            one.__name__ = name
            MODELS.append(one)
            VIEWS[name] = list(views) or [(28, 12), (90, 6)]
    return put


# ---------------------------------------------------------------- small tools
def done(m, reach=0.8, strength=0.42, ground=0.0, **more):
    """The last step of every model: the painted shadows. Weaker than in the night, because this world lies in the sun."""
    return m.occlude(reach=reach, strength=strength, ground=ground, **more)


def tube(m, pts, radii, color, sides=8, up=(0, 1, 0), wobble=0.03, ribs=0.0, spin=0.0, **more):
    """A body along a path. radii: one number for every point, or (sideways, upwards). ribs: every second edge lies deeper, like a cactus."""
    pts, n = [Vector(p) for p in pts], len(pts)
    radii = [r if isinstance(r, tuple) else (r, r) for r in radii]
    own = [(1 + m.r(-wobble, wobble)) * (1 - ribs if k % 2 else 1) for k in range(sides)]
    verts, faces, side = [], [], None
    for i, p in enumerate(pts):
        t = (pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized()
        if side is None:
            side = t.cross(Vector(up))
            if side.length < 0.05:
                side = t.cross(Vector((0, 0, 1)))
        side = (side - t * side.dot(t)).normalized()
        high = side.cross(t)
        for k in range(sides):
            a = math.radians(spin) + k * 2 * math.pi / sides
            verts.append(tuple(p + side * math.cos(a) * radii[i][0] * own[k] + high * math.sin(a) * radii[i][1] * own[k]))
    for i in range(n - 1):
        faces += [(i * sides + k, i * sides + (k + 1) % sides, (i + 1) * sides + (k + 1) % sides, (i + 1) * sides + k) for k in range(sides)]
    faces += [tuple(range(sides)), tuple(range((n - 1) * sides, n * sides))]
    return m.add(verts, faces, color, **more)


def curve(points, count):
    """A soft line through a few points (Catmull-Rom)."""
    p = [Vector(q) for q in points]
    p = [p[0] * 2 - p[1]] + p + [p[-1] * 2 - p[-2]]
    out = []
    for i in range(count + 1):
        t = i / count * (len(p) - 3)
        k = min(int(t), len(p) - 4)
        t -= k
        a, b, c, d = p[k:k + 4]
        out.append(((b * 2) + (c - a) * t + (a * 2 - b * 5 + c * 4 - d) * t * t + (b * 3 - a - c * 3 + d) * t ** 3) * 0.5)
    return out


def plate(m, pts, z0, z1, color, **more):
    """A flat shape in the x-y plane with a thickness."""
    n = len(pts)
    verts = [(x, y, z0) for x, y in pts] + [(x, y, z1) for x, y in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return m.add(verts, faces, color, **more)


def caster(m):
    """Shoots lines at the part we are working on: hit(start, way) gives (point, normal) in the numbers we are using now, or None."""
    r, o, s = m.stack[-1]
    bm = m.now["bm"]
    bm.verts.index_update()
    tree = BVHTree.FromPolygons([v.co + V(m.now["pivot"]) for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces])
    back = r.transposed()

    def hit(start, way, reach=20.0):
        d = V(r @ Vector(way)).normalized()
        p, n, _, _ = tree.ray_cast(V(o + r @ (Vector(start) * s)), d, reach)
        if p is None:
            return None
        if n.dot(d) > 0:
            n = -n
        return back @ (Vector((-p.x, p.z, -p.y)) - o) / s, back @ Vector((-n.x, n.z, -n.y))
    return hit


def stick(m, a, b, r, color, sides=3):
    """A stitch, a thorn, a thread."""
    return m.log(tuple(a), tuple(b), r, color, sides=sides, bevel=0, wobble=0, vary=0.03)


def patch(m, at, way, w, h, color, spin=0.0, lift=0.03, n=3, thread=THREAD, every=0.19, long=0.07, thick=0.02, hit=None, mat=None):
    """A piece of cloth or tin sewn onto what is already there. at: a point in front of the surface, way: from there to the surface.
    thread: the color of the stitches, None: no stitches."""
    hit = hit or caster(m)
    way = Vector(way).normalized()
    up = Vector((0, 1, 0)) if abs(way.y) < 0.9 else Vector((0, 0, 1))
    sx = up.cross(way).normalized()
    sy = way.cross(sx)
    c, s = math.cos(math.radians(spin)), math.sin(math.radians(spin))
    sx, sy = sx * c + sy * s, sy * c - sx * s
    at = Vector(at)
    mid = hit(at, way)
    if mid is None:
        print("  a patch of", m.name, "hit nothing at", tuple(at))
        return m
    deep = (mid[0] - at).dot(way)
    rows = []
    for i in range(n + 1):
        row = []
        for j in range(n + 1):
            q = at + sx * (i / n - 0.5) * w * m.r(0.94, 1.06) + sy * (j / n - 0.5) * h * m.r(0.94, 1.06)
            g = hit(q, way)
            d = (g[0] - q).dot(way) if g else deep
            row.append(q + way * ((d if abs(d - deep) < max(w, h) * 0.6 else deep) - lift))
        rows.append(row)
    m.sheet(lambda u, v: rows[round(u * n)][round(v * n)], n, n, color, thick=-thick, vary=0.03, facevary=0.03, **({"mat": mat} if mat else {}))
    if thread is not None:
        rim = [(rows[i][0], -sy) for i in range(n + 1)] + [(rows[n][j], sx) for j in range(n + 1)] + [(rows[i][n], sy) for i in range(n, -1, -1)] + [(rows[0][j], -sx) for j in range(n, -1, -1)]
        left = every * 0.5
        for (p, d), (q, e) in zip(rim, rim[1:]):
            far = (q - p).length
            while left < far:
                x, out = p.lerp(q, left / far), (d if d == e else (d + e).normalized())
                stick(m, x - out * long * 0.55 - way * 0.012, x + out * long * 0.6 + way * lift * 0.6, 0.013, thread)
                left += every * m.r(0.85, 1.2)
            left -= far
    return m


def seam(m, pts, up, color=THREAD, every=0.3, wide=0.16, r=0.018):
    """Stitches across a line: here two pieces were sewn together."""
    left = every * 0.5
    up = Vector(up)
    for p, q in zip(pts, pts[1:]):
        p, q = Vector(p), Vector(q)
        far = (q - p).length
        side = (q - p).normalized().cross(up).normalized()
        while left < far:
            x = p.lerp(q, left / far) + up * r * 0.6
            lean = (q - p).normalized() * wide * m.r(-0.25, 0.25)
            stick(m, x - side * wide / 2 - lean, x + side * wide / 2 + lean, r, color)
            left += every * m.r(0.8, 1.2)
        left -= far
    return m


def staple(m, a, b, n, r=0.035):
    """A brass staple over a crack, from a to b. n: away from the wall."""
    a, b, n = Vector(a), Vector(b), Vector(n).normalized()
    m.log(tuple(a + n * r), tuple(b + n * r), r, BRASS, sides=5, bevel=0, wobble=0.02)
    for p in (a, b):
        m.log(tuple(p + n * r * 1.6), tuple(p - n * 0.08), r * 1.05, BRASS, sides=5, bevel=0, wobble=0.02)


def rope(m, a, b, sag, r=0.025, parts=8, color=ROPE):
    a, b = Vector(a), Vector(b)
    pts = [a.lerp(b, k / parts) - Vector((0, math.sin(k / parts * math.pi) * sag, 0)) for k in range(parts + 1)]
    tube(m, pts, [r] * len(pts), color, sides=4, vary=0.05)
    return pts


def wrap(m, a, b, r, turns=3, color=ROPE, thick=0.03):
    """A rope wound around a pole between a and b. r: how thick the pole is there, or (across, along z) if it is not round."""
    a, b = Vector(a), Vector(b)
    d = (b - a).normalized()
    r = r if isinstance(r, tuple) else (r, r)
    u = d.cross(Vector((0, 0, 1)))
    u = u.normalized() if u.length > 0.05 else Vector((1, 0, 0))
    w = u.cross(d)
    n, start = turns * 8, m.r(0, 6.28)
    line = [a.lerp(b, k / n) + (u * math.cos(start + k * 0.7854) * (r[0] + thick * 0.5) + w * math.sin(start + k * 0.7854) * (r[1] + thick * 0.5)) * m.r(0.985, 1.02) for k in range(n + 1)]
    tube(m, line, [thick] * (n + 1), color, sides=4, up=tuple(d), vary=0.03)


def tint(m, func):
    """Lays a second color over what is painted, softly from point to point. func(p) gives (color, how much) by the place in Unity metres."""
    for part in m.parts.values():
        col, pivot = part["bm"].loops.layers.color["Col"], V(part["pivot"])
        for f in part["bm"].faces:
            for loop in f.loops:
                c, q = loop[col], loop.vert.co + pivot
                if c[3] > 0.5:
                    continue
                color, t = func(Vector((-q.x, q.z, -q.y)))
                t, color = max(0.0, min(1.0, t)), rgb(color)
                loop[col] = tuple(c[i] + (color[i] - c[i]) * t for i in range(3)) + (c[3],)
    return m


def heap(m, at, rx, rz, h, color=SAND, sides=14, turn_=0.0, lit=SAND_LIT):
    """Sand that the wind has laid against something: round, low, never the same."""
    m.push(at, (0, turn_, 0))
    own = [m.r(0.86, 1.14) for _ in range(sides)]
    rows = ((1.0, -0.06), (0.80, 0.16), (0.52, 0.55), (0.24, 0.90))
    verts = [(math.cos(k * 6.2832 / sides) * rx * f * own[k], h * y + (0.0 if y > 0 else 0.0), math.sin(k * 6.2832 / sides) * rz * f * own[k]) for f, y in rows for k in range(sides)] + [(0, h, 0)]
    faces = [(i * sides + k, i * sides + (k + 1) % sides, (i + 1) * sides + (k + 1) % sides, (i + 1) * sides + k) for i in range(3) for k in range(sides)]
    faces += [(3 * sides + k, 3 * sides + (k + 1) % sides, 4 * sides) for k in range(sides)]
    m.add(verts, faces, color, smooth=True, vary=0.03, facevary=0.0)
    return m.pop()


def button(m, at, r, color, rot=(0, 0, 0)):
    """A button that lies on the local x-z plane and looks up."""
    m.push(at, rot)
    m.lathe((0, 0, 0), [(r * 0.9, 0), (r, r * 0.12), (r, r * 0.24), (r * 0.80, r * 0.30), (r * 0.72, r * 0.20), (0, r * 0.18)], color, sides=12, mat="plain")
    for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
        m.lathe((x * r * 0.24, r * 0.17, z * r * 0.24), [(r * 0.12, 0), (r * 0.11, r * 0.035), (0, r * 0.035)], DARK, sides=5, vary=0, mat="plain")
    return m.pop()


def block_row(m, x0, x1, y0, y1, z0, z1, color, long=0.95, skip=0.0, bevel=0.055, other=None):
    """One course of cut stones. They touch, so no light falls through the joints."""
    if x1 - x0 < 0.12:
        return
    count = max(1, round((x1 - x0) / long))
    cuts = [0.0]
    for _ in range(count):
        cuts.append(cuts[-1] + m.r(0.7, 1.35))
    cuts = [x0 + (x1 - x0) * c / cuts[-1] for c in cuts]
    for p, q in zip(cuts, cuts[1:]):
        if m.rnd.random() < skip:
            continue
        out = m.r(-0.035, 0.035)
        m.box(((p + q) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (q - p + 0.012, y1 - y0 + 0.012, z1 - z0 + out), other if other and m.rnd.random() < 0.25 else color, bevel=bevel, crooked=0.018, vary=0.08)


def jar(m, at, r, h, color, neck=0.45, lip=0.62, rot=(0, 0, 0), handles=0, band=None, sides=11, lid=None, turn_=0.0):
    """Clay from the wheel. handles: 1 or 2. band: a painted stripe. lid: a cloth tied over the mouth."""
    m.push(at, rot).push((0, 0, 0), (0, turn_, 0))
    body = [(r * 0.42, 0), (r * 0.78, h * 0.14), (r, h * 0.40), (r * 0.92, h * 0.58), (r * (neck + 0.12), h * 0.76), (r * neck, h * 0.84), (r * neck, h * 0.90), (r * lip, h * 0.96), (r * lip, h), (r * neck * 0.8, h * 0.985)]
    m.lathe((0, 0, 0), body, color, sides=sides, wobble=0.015, smooth=True, foot=0.12)
    m.lathe((0, h * 0.955, 0), [(r * neck * 0.92, 0), (0, 0.004)], DARK, sides=sides, vary=0, mat="plain")
    if band:
        m.lathe((0, h * 0.47, 0), [(r * 0.99, 0), (r * 1.025, h * 0.02), (r * 0.99, h * 0.09), (r * 0.94, h * 0.10)], band, sides=sides, wobble=0.01, mat="plaster")
    for k in range(handles):
        s = 1 - 2 * k
        tube(m, curve([(s * r * neck, h * 0.88, 0), (s * r * (neck + 0.42), h * 0.86, 0), (s * r * (neck + 0.50), h * 0.72, 0), (s * r * 0.90, h * 0.58, 0)], 6), [r * 0.10] * 7, color, sides=5, up=(0, 0, 1))
    if lid is not None:
        rr = r * lip * 1.12
        m.lathe((0, h * 0.86, 0), [(rr * 1.22, 0), (rr * 1.0, h * 0.06), (rr * 1.03, h * 0.14), (rr * 0.72, h * 0.185), (0, h * 0.20)], lid, sides=9, wobble=0.09)
        m.lathe((0, h * 0.915, 0), [(rr * 1.0, 0), (rr * 1.09, h * 0.015), (rr * 1.0, h * 0.03)], ROPE, sides=9)
    return m.pop().pop()


def wheel(m, at, r, wide=0.15, color=RUST, spokes=5):
    """A tin wheel. Its axle lies along x."""
    m.push(at, (0, 0, 90))
    m.lathe((0, -wide / 2, 0), [(r * 0.66, 0.02), (r * 0.94, 0), (r, wide * 0.2), (r, wide * 0.8), (r * 0.94, wide), (r * 0.66, wide - 0.02)], color, sides=14, wobble=0.01)
    for s in (-1, 1):
        m.lathe((0, s * (wide / 2 - 0.012), 0), [(r * 0.30, -0.02), (r * 0.27, s * 0.045), (0, s * 0.055)], BRASS, sides=8)
    for k in range(spokes):
        a = k * 6.2832 / spokes + 0.3
        for s in (-1, 1):
            m.push((math.cos(a) * r * 0.5, s * (wide / 2 - 0.018), math.sin(a) * r * 0.5), (0, -math.degrees(a), 0)).box((0, 0, 0), (r * 0.62, 0.02, r * 0.20), TIN2, bevel=0, crooked=0.004).pop()
    return m.pop()


# ---------------------------------------------------------------- 1. the caravan
def big_key(m, at, r):
    """A wind-up key like the one on the rabbit's back. The shaft lies along z, the handle is at -z."""
    x, y, z = at
    m.log((x, y, z + 0.12), (x, y, z - 0.42), 0.075, BRASS, sides=8, bevel=0.01, wobble=0)
    m.log((x, y, z - 0.02), (x, y, z - 0.10), 0.15, RUST, sides=8, bevel=0.02, wobble=0)
    for s in (-1, 1):
        c = Vector((x + s * r * 0.98, y, z - 0.42))
        ring = [c + Vector((math.cos(k * math.pi / 5) * r, math.sin(k * math.pi / 5) * r * 0.86, 0)) for k in range(10)]
        for a, b in zip(ring, ring[1:] + ring[:1]):
            m.log(tuple(a - (b - a) * 0.12), tuple(b + (b - a) * 0.12), 0.062, BRASS, sides=5, bevel=0, wobble=0, vary=0.02)
    m.ball((x, y, z - 0.42), (0.12, 0.12, 0.10), BRASS, detail=1)


@model((62, 8), (90, 2), (205, 14))
def Desert_Camel():
    """A wind-up camel of tin on four wheels, 2.7 m tall and 3.9 m long, it looks along +z. The key and the wheels are their own parts:
    Camel_Key turns around z, Camel_Wheel_1 to 4 turn around x. The long saddle cloth closes the belly, so its shadow has no hole."""
    m = Model("Desert_Camel", 101)
    # ---- the body: two pressed halves of tin
    spine = [(0, 1.46, -1.20), (0, 1.52, -1.10), (0, 1.56, -0.80), (0, 1.58, -0.2), (0, 1.58, 0.45), (0, 1.52, 0.95), (0, 1.46, 1.15)]
    belly = lambda p, n: RUST if p.y < 1.22 and abs(p.z) < 1.1 else None
    tube(m, spine, [(0.20, 0.20), (0.36, 0.36), (0.47, 0.46), (0.50, 0.50), (0.50, 0.48), (0.38, 0.40), (0.18, 0.20)], TIN, sides=12, wobble=0.01, smooth=True, tone=belly)
    m.ball((0, 1.98, -0.02), (0.38, 0.50, 0.46), TIN, detail=2)
    # ---- neck and head
    neck = curve([(0, 1.42, 0.92), (0, 1.30, 1.36), (0, 1.62, 1.72), (0, 2.18, 1.80), (0, 2.44, 1.90)], 9)
    tube(m, neck, [0.30, 0.28, 0.25, 0.22, 0.20, 0.185, 0.175, 0.17, 0.17, 0.16], TIN, sides=9, wobble=0.01, smooth=True)
    tube(m, [(0, 2.46, 1.66), (0, 2.50, 1.74), (0, 2.52, 1.95), (0, 2.45, 2.20), (0, 2.37, 2.42), (0, 2.34, 2.50)], [(0.10, 0.11), (0.20, 0.20), (0.22, 0.22), (0.16, 0.16), (0.165, 0.15), (0.11, 0.10)], TIN, sides=9, wobble=0.01, smooth=True)
    tube(m, [(0, 2.27, 2.08), (0, 2.22, 2.28), (0, 2.21, 2.43)], [(0.10, 0.05), (0.13, 0.06), (0.09, 0.045)], RUST, sides=7)  # the lower jaw, it hangs a little
    for s in (-1, 1):
        m.ball((s * 0.17, 2.66, 1.74), (0.05, 0.15, 0.085), TIN2, rot=(-18, 0, s * -24), detail=1)
        button(m, (s * 0.205, 2.55, 2.00), 0.075, DARK, rot=(0, 0, s * -84))
        m.box((s * 0.225, 2.645, 1.99), (0.05, 0.05, 0.22), TIN2, rot=(12, 0, 0), bevel=0.01)  # a sleepy eyelid
        m.ball((s * 0.09, 2.42, 2.475), (0.025, 0.03, 0.03), DARK, detail=1, mat="plain")
    # ---- a halter and a bell, so you hear shade coming
    m.push((0, 2.42, 2.25), (68, 0, 0)).lathe((0, 0, 0), [(0.165, 0), (0.185, 0.02), (0.165, 0.045)], PLUM, sides=10).pop()
    m.push((0, 1.60, 1.70), (22, 0, 0)).lathe((0, 0, 0), [(0.235, 0), (0.262, 0.03), (0.235, 0.07)], PLUM, sides=10).pop()
    m.lathe((0, 1.23, 1.93), [(0.14, 0), (0.115, 0.05), (0.085, 0.17), (0.03, 0.22), (0.02, 0.32)], BRASS, sides=8)
    # ---- legs, with a round joint like a tin toy, and the axles
    for sz in (-1, 1):
        for sx in (-1, 1):
            x = sx * 0.36
            tube(m, [(x * 0.92, 1.44, sz * 0.92), (x, 0.92, sz * 1.02), (x, 0.38, sz * 1.02)], [(0.16, 0.19), (0.095, 0.11), (0.075, 0.085)], TIN, sides=7, up=(0, 0, 1))
            m.push((x, 0.92, sz * 1.02), (0, 0, 90)).lathe((0, -0.10, 0), [(0.09, 0), (0.13, 0.02), (0.13, 0.18), (0.09, 0.20)], RUST, sides=8).pop()
        m.log((-0.62, 0.38, sz * 1.02), (0.62, 0.38, sz * 1.02), 0.05, IRON, sides=6, bevel=0)
    # ---- the tail: a rope with a knot
    tube(m, curve([(0, 1.66, -1.14), (0.10, 1.42, -1.38), (0.16, 1.02, -1.36)], 5), [0.03] * 6, ROPE, sides=5)
    m.lathe((0.16, 0.80, -1.36), [(0.03, 0), (0.09, 0.03), (0.055, 0.16), (0.03, 0.26)], ROPE, sides=6)
    # ---- the saddle cloth: over the hump and down to the wheels on both sides
    def cloth(u, v):
        s, z = u * 2 - 1, -0.80 + 1.60 * v
        hump = math.exp(-((z + 0.02) / 0.50) ** 2)
        top = 2.13 + 0.42 * hump
        line = [(0.0, top), (0.22, top - 0.05), (0.42, 1.92 + 0.22 * hump), (0.555, 1.62), (0.60, 1.10), (0.655 + 0.02 * math.sin(z * 9), 0.36 + 0.05 * math.sin(z * 7 + s))]
        t = abs(s) * (len(line) - 1)
        k = min(int(t), len(line) - 2)
        (x0, y0), (x1, y1) = line[k], line[k + 1]
        return (math.copysign(x0 + (x1 - x0) * (t - k), s), y0 + (y1 - y0) * (t - k), z)
    def woven(p, n):
        if abs(abs(p.z) - 0.70) < 0.115:
            return CREAM
        return INDIGO if p.y > 1.0 else (FADED if p.y > 0.72 else INDIGO)
    m.sheet(cloth, 10, 8, PLUM, thick=0.035, tone=woven, vary=0.02, facevary=0.04)
    hit = caster(m)
    patch(m, (2, 1.38, -0.22), (-1, 0, 0), 0.52, 0.46, FADED, spin=8, thread=THREAD2, hit=hit)
    patch(m, (-2, 1.30, 0.24), (1, 0, 0), 0.60, 0.40, CREAM, spin=-10, hit=hit)
    patch(m, (-2, 0.86, -0.28), (1, 0, 0), 0.34, 0.36, PLUM, spin=6, thread=THREAD2, hit=hit)
    patch(m, (2, 1.50, 1.02), (-1, 0, 0), 0.30, 0.26, RUST, spin=14, thread=BRASS, long=0.02, every=0.13, hit=hit)  # riveted tin
    for s in (-1, 1):
        for k in range(8):
            z = -0.72 + k * 0.205
            m.lathe((s * 0.665, 0.17 + m.r(-0.02, 0.02), z), [(0.055, 0), (0.05, 0.10), (0.022, 0.14), (0.03, 0.20)], CREAM if k % 2 else PLUM, sides=5, mat="knit")
    # ---- a little saddle of wood on the hump, and a rolled blanket
    for z, tilt in ((-0.30, 24), (0.30, -24)):
        m.box((0, 2.52, z), (0.46, 0.30, 0.07), WOOD2, rot=(-tilt, 0, 0), bevel=0.03, taper=0.6)
    m.log((-0.52, 2.12, -0.56), (0.52, 2.15, -0.58), 0.13, FADED, sides=9, bevel=0.03, cut=CREAM)
    for x in (-0.28, 0.27):
        m.log((x - 0.03, 2.13, -0.57), (x + 0.03, 2.14, -0.57), 0.145, ROPE, sides=9, bevel=0)
    # ---- the parts that move
    m.part("Camel_Key", (0, 1.66, -1.12))
    big_key(m, (0, 1.66, -1.10), 0.27)
    for k, (sx, sz) in enumerate(((-1, 1), (1, 1), (-1, -1), (1, -1))):
        m.part(f"Camel_Wheel_{k + 1}", (sx * 0.53, 0.38, sz * 1.02))
        wheel(m, (sx * 0.53, 0.38, sz * 1.02), 0.38)
    return done(m, 0.6, 0.40)


# ---------------------------------------------------------------- 2. the sinking market
@family(["Desert_Stall_a", "Desert_Stall_b", "Desert_Stall_c"], (24, 10), (100, 6))
def stall(m, kind):
    """A market stall, 4 m wide. The sun is low, so the roof alone would throw its shadow seven metres away: the cloth wall at the back (+z)
    reaches down to the sand and makes the shade in which you stand. a: turquoise, the potter. b: plum, the weaver, its roof is mended.
    c: indigo, one post has broken and the roof hangs down."""
    one, two = {"a": (dye(mix(TIN, CREAM, 0.15), "cloth"), CREAM), "b": (PLUM, FADED), "c": (INDIGO, dye(mix(BONE, CREAM, 0.4), "cloth"))}[kind]
    back, front = 2.30, 2.75
    low = {"a": (0.0, 0.0), "b": (0.0, -0.12), "c": (0.0, -1.30)}[kind]  # how far the front corners have sunk: left, right
    # ---- crooked posts
    feet = [(-1.85, -1.15, front + low[0]), (1.85, -1.15, front + low[1]), (-1.90, 1.25, back), (1.90, 1.25, back)]
    for i, (x, z, h) in enumerate(feet):
        w = [m.r(-0.10, 0.10) for _ in range(4)]
        tube(m, [(x + w[0], -0.2, z + w[1]), (x + w[2], h * 0.5, z + w[3]), (x, h + 0.16, z)], [0.085, 0.075, 0.065], WOOD2, sides=6, mat="bark")
        wrap(m, (x, h - 0.06, z), (x, h + 0.07, z), 0.07, 2, thick=0.028)
        heap(m, (x, 0, z), 0.40, 0.36, 0.16, sides=8)
    if kind == "c":  # the piece that broke off lies in the sand, a rope still holds it
        m.log((1.15, 0.10, -2.0), (2.35, 0.16, -1.65), 0.07, WOOD2, sides=6, mat="bark", cut=CREAM)
    # ---- the roof: strips of cloth, each one torn in its own way
    n = 9
    cut = {"a": {6: 0.62, 7: 0.40}, "b": {3: 0.80}, "c": {1: 0.70, 7: 0.86}}[kind]
    def height(x, z):
        f = (z + 1.45) / 2.95
        a = front + low[0] + (low[1] - low[0]) * (x + 2.05) / 4.1
        return a + (back - a) * f + 0.13 - 0.20 * math.sin(math.pi * min(1, max(0, f))) * (0.5 + 0.5 * math.sin(math.pi * (x + 2.05) / 4.1))
    for i in range(n):
        x0, x1 = -2.05 + 4.1 * i / n, -2.05 + 4.1 * (i + 1) / n
        z0 = 1.50 - 2.95 * cut.get(i, 1.0)
        own, dip = m.r(-0.02, 0.02), m.r(0.02, 0.05)
        m.sheet(lambda u, v: (x0 + (x1 - x0) * u, height(x0 + (x1 - x0) * u, 1.50 + (z0 - 1.50) * v) + own * v - dip * math.sin(math.pi * u), 1.50 + (z0 - 1.50) * v - (m.r(0.0, 0.16) if v == 1 and i in cut else 0)), 2, 5, two if i % 2 else one, thick=0.04, vary=0.02, facevary=0.04)
        if i not in cut:  # the tongue that hangs in front
            tall = 0.34 + m.r(-0.04, 0.05)
            y0, y1 = height(x0, z0), height(x1, z0)
            plate(m, [(x0 + 0.005, y0 + 0.02), (x0 + 0.03, y0 - tall * 0.7), ((x0 + x1) / 2 + m.r(-0.05, 0.05), (y0 + y1) / 2 - tall), (x1 - 0.03, y1 - tall * 0.7), (x1 - 0.005, y1 + 0.02)], z0 - 0.045, z0, two if i % 2 else one, vary=0.03)
        else:  # threads hang from the tear
            for _ in range(2):
                x = m.r(x0 + 0.05, x1 - 0.05)
                y = height(x, z0)
                stick(m, (x, y, z0 - 0.02), (x + m.r(-0.05, 0.05), y - m.r(0.2, 0.5), z0 - m.r(0.02, 0.1)), 0.012, two if i % 2 else one)
    for sx in (-1, 1):
        a = feet[0 if sx < 0 else 1]
        b = feet[2 if sx < 0 else 3]
        m.log((a[0], a[2] + 0.03, a[1] - 0.1), (b[0], b[2] + 0.03, b[1] + 0.1), 0.05, WOOD, sides=6, bevel=0, mat="bark")
    # ---- the cloth wall that makes the shade: heavy, in folds, its foot lies in the sand
    def wall(u, v):
        x = -1.98 + 3.96 * u
        f = math.sin(u * 23 + 1) * 0.05 + math.sin(u * 9) * 0.05
        return (x, 2.36 - 2.42 * v - 0.05 * math.sin(math.pi * u * 4) ** 2 * (1 - v), 1.30 + f * (0.4 + v) + (0.10 * v * v))
    m.sheet(wall, 14, 4, two, thick=0.04, vary=0.02, facevary=0.05, tone=lambda p, q: one if p.y < 0.42 or (kind != "b" and abs(p.x) > 1.66) else None)
    hit = caster(m)
    if kind == "a":
        patch(m, (-0.6, 1.35, -3), (0, 0, 1), 0.70, 0.62, FADED, spin=9, hit=hit)
        patch(m, (-1.1, 6, 0.2), (0, -1, 0), 0.60, 0.60, FADED, spin=8, hit=hit)
    elif kind == "b":
        patch(m, (0.7, 1.45, -3), (0, 0, 1), 0.55, 0.75, INDIGO2, spin=-7, thread=THREAD2, hit=hit)
        patch(m, (-0.42, 6, -0.75), (0, -1, 0), 0.95, 0.85, INDIGO2, spin=5, thread=THREAD2, hit=hit)
        patch(m, (1.2, 6, 0.3), (0, -1, 0), 0.55, 0.60, CREAM, spin=-12, hit=hit)
    else:
        patch(m, (-0.7, 1.2, -3), (0, 0, 1), 0.80, 0.55, PLUM, spin=12, thread=THREAD2, hit=hit)
        patch(m, (-1.0, 6, -0.3), (0, -1, 0), 0.70, 0.62, FADED, spin=-8, hit=hit)
    # ---- the table: boards on two blocks, half sunk
    m.push((-0.25 if kind != "c" else -0.75, -0.10, 0.55), (0, m.r(-5, 5), {"a": 4, "b": -5, "c": 9}[kind]))
    for x in (-0.85, 0.80):
        m.box((x, 0.32, 0), (0.30, 0.72, 0.62), STONE, bevel=0.05)
    for z in (-0.25, 0.02, 0.28):
        m.box((m.r(-0.05, 0.05), 0.74, z), (2.35 + m.r(-0.1, 0.1), 0.075, 0.25), WOOD2, bevel=0.02, crooked=0.012, vary=0.10)
    top = 0.78
    if kind == "a":
        jar(m, (-0.85, top, 0.05), 0.20, 0.44, CLAY, band=CREAM, handles=1)
        jar(m, (-0.35, top, -0.05), 0.15, 0.34, CLAY2, neck=0.6, lip=0.8)
        jar(m, (0.15, top, 0.08), 0.22, 0.30, TIN2, neck=0.75, lip=0.9)
        m.pop()
        jar(m, (1.35, 0, -0.55), 0.36, 0.92, CLAY, neck=0.55, lid=FADED, rot=(4, 0, -7))
        jar(m, (0.78, 0, -1.05), 0.25, 0.55, CLAY2, neck=0.6, lip=0.75, band=CREAM, rot=(-6, 0, 5))
    elif kind == "b":  # rolls of cloth
        for k, (z, c) in enumerate(((-0.22, FADED), (0.02, INDIGO2), (0.26, CREAM))):
            m.log((-0.95 + k * 0.08, top + 0.12, z), (0.45 + k * 0.1, top + 0.12, z + 0.02), 0.115, c, sides=9, bevel=0.02, cut=mix(c, CREAM, 0.4))
        m.log((-0.80, top + 0.32, -0.10), (0.55, top + 0.32, -0.06), 0.11, PLUM, sides=9, bevel=0.02, cut=FADED)
        m.pop()
        for k, (x, c, tilt) in enumerate(((1.15, INDIGO2, 12), (1.42, FADED, 7), (1.68, CREAM, 3))):  # and rolls that lean at the back
            m.log((x, 0, 0.35), (x + 0.05, 1.45 - 0.12 * k, 0.95), 0.12, c, sides=8, bevel=0.02, cut=mix(c, CREAM, 0.4))
        # a carpet hangs out over the front edge: the firm ground in the light begins like this
        m.sheet(lambda u, v: (-1.45 + 1.0 * u, 0.045 + 0.02 * math.sin(v * 8), -1.2 - 1.5 * v), 3, 6, PLUM, thick=0.03, tone=lambda p, q: CREAM if abs(p.x + 0.95) > 0.33 else None, vary=0.02)
    else:
        for k in range(3):
            m.lathe((-0.55 + k * 0.45, top, m.r(-0.1, 0.1)), [(0.11, 0), (0.16, 0.05), (0.13, 0.17), (0.05, 0.21)], (RUST, TIN, BRASS)[k], sides=7)
        m.pop()
        # tin bells hang from the low side of the roof
        for x in (-1.3, -0.75, -0.15):
            y = height(x, -1.2)
            stick(m, (x, y, -1.2), (x, y - 0.42, -1.2), 0.01, ROPE)
            m.lathe((x, y - 0.60, -1.2), [(0.10, 0), (0.08, 0.04), (0.06, 0.13), (0.02, 0.18)], BRASS if x < -1 else RUST, sides=8)
    heap(m, (0.5, 0, 1.45), 2.1, 0.55, 0.34, sides=14)
    done(m, 0.8, 0.40)


@family(["Desert_Jar_a", "Desert_Jar_b", "Desert_Jar_c"], (28, 14), (90, 6))
def jars(m, kind):
    """a: a tall amphora, 1.6 m. b: a fat jar with a cloth lid, 1.35 m: big enough to hide behind. c: a broken one on its side."""
    if kind == "a":
        heap(m, (0, 0, 0.05), 0.75, 0.70, 0.24, sides=12)
        jar(m, (0, -0.10, 0), 0.42, 1.72, CLAY, neck=0.42, lip=0.60, handles=2, band=CREAM, rot=(-5, 0, 6), turn_=20, sides=13)
        hit = caster(m)
        c = hit((0.1, 0.62, -3), (0, 0, 1))[0]
        for a, b in (((-0.10, 0.30), (0.02, 0.12)), ((0.02, 0.12), (-0.04, -0.05)), ((-0.04, -0.05), (0.10, -0.22))):  # a crack, held by two staples
            p, q = (hit((c.x + x, c.y + y, -3), (0, 0, 1))[0] for x, y in (a, b))
            stick(m, p, q, 0.014, DARK)
        for y in (0.20, -0.10):
            p, q = (hit((c.x + x, c.y + y, -3), (0, 0, 1))[0] for x in (-0.14, 0.13))
            staple(m, p, q, (0, 0, -1), 0.018)
    elif kind == "b":
        heap(m, (0.05, 0, 0), 0.98, 0.90, 0.22, sides=12)
        jar(m, (0, -0.12, 0), 0.68, 1.42, CLAY2, neck=0.55, lip=0.66, lid=PLUM, band=TIN2, rot=(3, 0, -5), sides=14)
        patch(m, (0.18, 0.95, -3), (0, 0, 1), 0.34, 0.30, FADED, spin=12, every=0.13)
    else:
        m.push((-0.30, 0.26, 0), (0, 24, 72))
        jar(m, (0, -0.35, 0), 0.38, 1.15, CLAY, neck=0.50, lip=0.66, handles=1, band=CREAM, turn_=80)
        m.pop()
        patch(m, (-0.34, 3, -0.55), (0, -1, 0.22), 0.36, 0.42, DARK, spin=25, thread=None, lift=0.012, thick=0.004)  # the hole
        for x, z, a, s in ((0.55, -0.55, 20, 0.30), (0.95, -0.15, 70, 0.22), (0.30, -0.80, 120, 0.18)):  # shards
            m.push((x, 0.04, z), (-12, a, 14))
            m.sheet(lambda u, v: ((u - 0.5) * s * 1.4 * (1 - 0.4 * v), 0.10 * s * math.sin(math.pi * u), (v - 0.5) * s), 3, 2, CLAY, thick=0.035, vary=0.04)
            m.pop()
        heap(m, (-0.35, 0, 0.25), 0.95, 0.55, 0.26, sides=12)
    done(m, 0.6, 0.42)


@model((22, 12), (80, 6))
def Desert_Jars():
    """Five jars that have stood together for a long time, 2.8 m wide. The tall ones hide you."""
    m = Model("Desert_Jars", 171)
    jar(m, (-0.75, -0.10, 0.25), 0.50, 1.55, CLAY, neck=0.45, lip=0.60, handles=2, band=CREAM, rot=(4, 0, 5), turn_=10, sides=12)
    jar(m, (0.18, -0.12, 0.10), 0.64, 1.30, CLAY2, neck=0.55, lip=0.66, lid=INDIGO, rot=(0, 0, -3), sides=13)
    jar(m, (1.02, -0.08, 0.30), 0.36, 1.12, TIN2, neck=0.5, lip=0.7, band=CLAY, rot=(-4, 0, -9), turn_=40)
    jar(m, (-0.28, -0.05, -0.62), 0.32, 0.66, CLAY, neck=0.66, lip=0.82, band=TIN2, rot=(-7, 0, 6))
    jar(m, (0.92, 0.16, -0.48), 0.27, 0.72, CLAY2, neck=0.5, lip=0.66, rot=(0, 40, -78), handles=1)
    rope(m, (-0.60, 1.18, -0.10), (0.02, 0.98, -0.32), 0.14, r=0.02)
    heap(m, (0, 0, 0.35), 1.75, 0.85, 0.30, sides=16)
    patch(m, (0.20, 0.72, -4), (0, 0, 1), 0.36, 0.32, FADED, spin=-10, every=0.14)
    return done(m, 0.7, 0.45)


# ---------------------------------------------------------------- plants
def palm_leaf(m, at, turn_, long, wide, color, rise=0.42, fall=0.95, stop=1.0, roll=0.0):
    """One stiff leaf of cloth: folded along the middle, cut in teeth, a stick sewn into it. stop: where it is torn off."""
    m.push(at, (0, turn_, roll))
    n = 9
    def way(t):
        return long * (t - 0.16 * t * t), long * (rise * t - fall * t * t)
    def leaf(u, v):
        t = u * stop
        z, y = way(t)
        w = wide * max(0.02, math.sin(math.pi * min(1, t * 0.90 + 0.10))) ** 0.7
        i, s = round(u * n), v * 2 - 1
        if abs(s) > 0.9 and i % 2:
            w *= 0.62
        return (s * w, y - abs(s) * w * 0.42, z - abs(s) * w * 0.25)
    m.sheet(leaf, n, 2, color, thick=0.035, vary=0.05, facevary=0.05, tone=lambda p, q: mix(color, INDIGO, 0.35) if q.y < -0.2 else None)
    line = [Vector((0, way(k / 6 * stop)[1] + 0.02, way(k / 6 * stop)[0])) for k in range(7)]
    tube(m, line, [0.045, 0.040, 0.035, 0.030, 0.025, 0.02, 0.015], WOOD2, sides=4, mat="bark")
    for k in range(1, 6, 2):
        p = line[k]
        stick(m, p + Vector((-0.09, -0.02, 0.03)), p + Vector((0.09, -0.02, -0.03)), 0.013, THREAD2)
        stick(m, p + Vector((0, 0.03, -0.05)), p + Vector((0, 0.03, 0.05)), 0.013, THREAD2)
    m.pop()


@family(["Desert_Palm_a", "Desert_Palm_b"], (28, 8), (100, 4))
def palm(m, kind):
    """A toy palm: the trunk is a tower of wooden thread spools, the leaves are stiff cloth. a: 5.8 m. b: 3.6 m, it leans far and lost some leaves."""
    if kind == "a":
        way, count, r = [(0, -0.3, 0), (0.10, 1.5, 0), (0.45, 3.2, 0.05), (1.05, 4.75, 0.0)], 8, 0.30
    else:
        way, count, r = [(0, -0.3, 0), (0.45, 0.9, 0), (1.15, 1.9, -0.1), (1.95, 2.60, -0.1)], 6, 0.27
    line = curve(way, count)
    yarn = [FADED, INDIGO2, CREAM, PLUM]
    for i, (p, q) in enumerate(zip(line, line[1:])):
        d, rr = q - p, r * (1 - 0.42 * i / count)
        tilt = Vector((0, 1, 0)).rotation_difference(d.normalized()).to_euler("YXZ")
        h = d.length
        m.push(tuple(p), (math.degrees(tilt.x) + m.r(-3, 3), 0, math.degrees(tilt.z) + m.r(-4, 4)))
        m.lathe((0, 0, 0), [(rr * 1.22, 0), (rr * 1.30, h * 0.06), (rr * 1.20, h * 0.15), (rr * 0.84, h * 0.22), (rr * 0.84, h * 0.80), (rr * 1.16, h * 0.87), (rr * 1.22, h * 0.95), (rr * 1.05, h * 1.0)], WOOD2 if i % 2 else mix(WOOD2, WOOD, 0.4), sides=10, wobble=0.03, mat="bark")
        if i % 3 == 1:  # some spools still have their yarn
            m.lathe((0, h * 0.21, 0), [(rr * 0.98, 0), (rr * 1.10, h * 0.10), (rr * 1.12, h * 0.48), (rr * 0.98, h * 0.60)], yarn[(i // 3 + (kind == "b") * 2) % 4], sides=10, wobble=0.03, mat="knit")
        m.pop()
    top = line[-1]
    m.ball(tuple(top + Vector((0.02, 0.08, 0))), (0.30, 0.26, 0.30), WOOD, detail=1, mat="knit")
    leaves = {"a": [(8, 3.3, 1.0), (55, 2.9, 1.0), (103, 3.4, 1.0), (150, 2.8, 0.62), (196, 3.3, 1.0), (243, 3.0, 1.0), (290, 3.4, 1.0), (330, 2.7, 1.0)],
              "b": [(75, 2.2, 1.0), (118, 1.9, 1.0), (20, 2.0, 1.0), (200, 2.0, 0.55), (262, 2.1, 1.0), (318, 1.8, 1.0)]}[kind]
    for k, (a, long, stop) in enumerate(leaves):
        palm_leaf(m, tuple(top + Vector((0, 0.16 + 0.03 * (k % 3), 0))), a, long, 0.50, LEAF2 if k % 3 == 1 else LEAF, rise=0.62 + 0.12 * (k % 2), fall=0.96 + 0.12 * (k % 3), stop=stop, roll=m.r(-10, 10))
    for a in (0.5, 2.4, 4.6):  # balls of yarn instead of nuts
        c = top + Vector((math.cos(a) * 0.28, -0.14, math.sin(a) * 0.28))
        m.ball(tuple(c), (0.17, 0.17, 0.17), (PLUM, FADED, PLUM)[int(a) % 3], detail=2, mat="knit")
    if kind == "a":  # a bandage, because somebody cared
        p, q = line[3], line[4]
        wrap(m, tuple(p.lerp(q, 0.05)), tuple(p.lerp(q, 0.9)), r * 0.86, 4, CREAM, 0.07)
    heap(m, (0.05, 0, 0), 1.05, 0.95, 0.30, sides=12)
    done(m, 0.8, 0.42)


@family(["Desert_Cactus_a", "Desert_Cactus_b"], (28, 12), (90, 6))
def cactus(m, kind):
    """Stuffed cloth. The thorns of a are sewing needles, b is a pincushion. A button is the flower."""
    if kind == "a":  # 2.7 m, two arms
        body = curve([(0, -0.2, 0), (0.04, 0.9, 0), (-0.05, 1.8, 0.02), (0.06, 2.55, 0)], 9)
        tube(m, body, [0.34, 0.41, 0.44, 0.45, 0.44, 0.43, 0.41, 0.37, 0.28, 0.10], LEAF, sides=16, ribs=0.20, wobble=0.02, up=(0, 0, 1))
        arms = [[(-0.25, 0.95, 0), (-0.85, 0.98, -0.05), (-1.02, 1.35, -0.05), (-0.98, 1.95, 0.0)], [(0.25, 1.35, 0), (0.72, 1.40, 0.02), (0.88, 1.68, 0.0), (0.83, 2.08, 0.03)]]
        for k, arm in enumerate(arms):
            tube(m, curve(arm, 8), [0.20, 0.215, 0.225, 0.23, 0.23, 0.225, 0.215, 0.18, 0.06], LEAF2 if k else LEAF, sides=12, ribs=0.18, wobble=0.02, up=(0, 0, 1))
        hit = caster(m)
        for x, y0, y1 in ((0.0, 0.35, 2.30), (-0.99, 1.30, 1.80), (0.86, 1.62, 1.98)):  # the seam you see
            y = y0
            while y < y1:
                g = hit((x, y, -3), (0, 0, 1))
                if g:
                    p = g[0] + Vector((0, 0, -0.012))
                    stick(m, p + Vector((-0.075, -0.035, 0)), p + Vector((0.075, 0.035, 0)), 0.014, THREAD2)
                y += 0.17
        for _ in range(26):
            a, y = m.r(0, 6.28), m.r(0.45, 2.35)
            g = hit((math.cos(a) * 3, y, math.sin(a) * 3), (-math.cos(a), 0, -math.sin(a)))
            if g:
                d = (g[1] + Vector((0, m.r(0.1, 0.6), 0))).normalized()
                stick(m, g[0] - d * 0.03, g[0] + d * 0.19, 0.010, BONE)
        patch(m, (0.16, 0.80, -3), (0, 0, 1), 0.38, 0.40, FADED, spin=8, every=0.14)
        button(m, (0.07, 2.55, -0.02), 0.20, PLUM, rot=(-24, 0, -8))
        button(m, (-0.98, 1.95, -0.02), 0.13, FADED, rot=(-18, 0, 10))
        heap(m, (0, 0, 0), 0.85, 0.75, 0.22, sides=12)
    else:  # the pincushion, 1.2 m tall
        tube(m, [(0, -0.15, 0), (0, 0.18, 0), (0, 0.50, 0), (0, 0.78, 0), (0, 0.98, 0), (0, 1.04, 0)], [0.55, 0.76, 0.82, 0.68, 0.36, 0.08], LEAF2, sides=18, ribs=0.17, wobble=0.02, up=(0, 0, 1))
        tube(m, [(0.80, -0.1, -0.35), (0.82, 0.16, -0.36), (0.83, 0.36, -0.37), (0.83, 0.50, -0.37), (0.83, 0.54, -0.37)], [0.26, 0.36, 0.34, 0.20, 0.05], LEAF, sides=14, ribs=0.16, wobble=0.02, up=(0, 0, 1))
        hit = caster(m)
        heads = [PLUM, CREAM, TIN2, FADED]
        for k in range(17):
            a, up = k * 2.4, m.r(0.15, 1.1)
            d = Vector((math.cos(a) * math.cos(up), math.sin(up), math.sin(a) * math.cos(up)))
            g = hit(tuple(Vector((0, 0.45, 0)) + d * 3), tuple(-d))
            if g:
                far = m.r(0.16, 0.30)
                stick(m, g[0] - d * 0.05, g[0] + d * far, 0.011, IRON)
                m.ball(tuple(g[0] + d * far), (0.045, 0.045, 0.045), heads[k % 4], detail=1, mat="plain")
        button(m, (0.03, 1.02, -0.03), 0.23, PLUM, rot=(-14, 20, 5))
        button(m, (0.83, 0.52, -0.38), 0.12, CREAM, rot=(-10, 0, -8))
        patch(m, (-0.25, 0.50, -3), (0, 0, 1), 0.36, 0.34, FADED, spin=-14, every=0.13, hit=hit)
        heap(m, (0.15, 0, 0), 1.25, 1.05, 0.18, sides=14)
    done(m, 0.6, 0.42)


# ---------------------------------------------------------------- 3. the storm wall: bones and ruins
def vertebra(m, at, s, rot=(0, 0, 0), color=BONE):
    """The bone in which two ribs meet: a round body, a fin on top."""
    m.push(at, rot, s)
    m.push((0, 0, 0), (0, 0, 90)).lathe((0, -0.40, 0), [(0.36, 0), (0.46, 0.07), (0.37, 0.24), (0.36, 0.52), (0.46, 0.72), (0.38, 0.80)], color, sides=10, wobble=0.04, bevel=0.015).pop()
    m.hull([(-0.24, 0.28, -0.12), (0.24, 0.28, -0.12), (-0.24, 0.28, 0.12), (0.24, 0.28, 0.12), (-0.30, 1.0, -0.06), (0.06, 1.12, -0.07), (-0.30, 1.0, 0.06), (0.06, 1.12, 0.07), (0.14, 0.72, 0.09), (0.14, 0.72, -0.09)], color, bevel=0.05)
    return m.pop()


@model((24, 8), (90, 4))
def Desert_Rib_Arch():
    """Two ribs and the bone that joins them: an arch, 6.2 m wide and 5 m tall. Several in a row are the way through the storm."""
    m = Model("Desert_Rib_Arch", 191)
    for s in (-1, 1):
        high = 1 if s < 0 else 0.985
        line = curve([(s * 2.25, -0.5, 0.05), (s * 2.95, 1.2, 0.10 * s), (s * 2.75, 2.8, 0), (s * 1.65, 4.05 * high, -0.05), (s * 0.30, 4.42, 0)], 12)
        tube(m, line, [(0.17 + 0.10 * math.sin(k / 12 * math.pi * 0.9 + 0.35), 0.24 + 0.14 * math.sin(k / 12 * math.pi * 0.9 + 0.35)) for k in range(13)], BONE, sides=8, wobble=0.05, up=(0, 0, 1), bevel=0.0)
        heap(m, (s * 2.45, 0, 0.05), 0.95, 0.85, 0.40, sides=12)
        if s < 0:  # it broke once: a rope and two staples hold it
            wrap(m, tuple(line[5]), tuple(line[6]), (0.275, 0.39), 6, ROPE, 0.045)
        else:
            p = line[3]
            stick(m, p + Vector((-0.34, 0.16, -0.24)), p + Vector((0.34, -0.10, -0.24)), 0.022, DARK)
            for dx in (-0.14, 0.14):
                staple(m, p + Vector((dx, 0.20, -0.30)), p + Vector((dx, -0.18, -0.30)), (0, 0, -1), 0.03)
    vertebra(m, (0, 4.45, 0), 0.72, rot=(0, 90, 0))
    # a strip of cloth got caught and shows where the wind goes
    m.sheet(lambda u, v: (-0.95 + 0.26 * v + 0.06 * math.sin(u * 7), 4.02 - 1.25 * u, 0.02 + 0.22 * math.sin(u * 5) * u), 6, 1, PLUM, thick=0.02, vary=0.03)
    return done(m, 0.9, 0.42)


@model((28, 10), (90, 6))
def Desert_Rib():
    """One rib that stands alone and points the way, 3.6 m."""
    m = Model("Desert_Rib", 193)
    line = curve([(0, -0.5, 0), (0.55, 1.0, 0.05), (0.55, 2.3, 0), (-0.25, 3.45, -0.1)], 9)
    tube(m, line, [(0.20, 0.28), (0.24, 0.34), (0.25, 0.35), (0.24, 0.34), (0.22, 0.31), (0.20, 0.27), (0.17, 0.23), (0.13, 0.17), (0.09, 0.11), (0.03, 0.04)], BONE, sides=8, wobble=0.05, up=(0, 0, 1))
    wrap(m, tuple(line[4]), tuple(line[4].lerp(line[5], 0.8)), (0.225, 0.315), 4, ROPE, 0.045)
    m.sheet(lambda u, v: (0.72 + 1.05 * u, 1.92 - 0.16 * v - 0.22 * u * u, 0.05 + 0.12 * math.sin(u * 6)), 5, 1, PLUM, thick=0.02, vary=0.03)  # a rag in the wind
    heap(m, (0.1, 0, 0), 0.95, 0.80, 0.36, sides=12)
    return done(m, 0.8, 0.42)


@model((24, 14), (75, 8))
def Desert_Spine():
    """A piece of a back that comes out of the sand and goes down again, 6.4 m wide and 2 m tall, with its ribs. Sand lies under it up to
    0.8 m, so it is real cover for the legs too."""
    m = Model("Desert_Spine", 197)
    bones = [(-2.75, 0.30, 0.78, 24), (-1.95, 0.72, 0.96, 20), (-1.02, 1.00, 1.08, 9), (-0.02, 1.10, 1.12, 1), (0.98, 1.02, 1.05, -9), (1.88, 0.74, 0.92, -20), (2.62, 0.34, 0.76, -30)]
    for k, (x, y, s, tilt) in enumerate(bones):
        color = BONE2 if k in (1, 4) else BONE
        m.push((x, y, m.r(-0.04, 0.04)), (m.r(-4, 4), m.r(-4, 4), tilt), s)
        m.push((0, 0, 0), (0, 0, 90)).lathe((0, -0.45, 0), [(0.30, 0), (0.40, 0.05), (0.40, 0.13), (0.29, 0.26), (0.29, 0.62), (0.40, 0.76), (0.40, 0.85), (0.30, 0.90)], color, sides=11, wobble=0.03).pop()
        if k != 4:  # one fin has broken off
            m.hull([(-0.22, 0.22, -0.09), (0.22, 0.22, -0.09), (-0.22, 0.22, 0.09), (0.22, 0.22, 0.09), (0.16, 0.92, -0.05), (0.42, 0.98, -0.05), (0.16, 0.92, 0.05), (0.42, 0.98, 0.05), (0.40, 0.70, 0.06), (0.40, 0.70, -0.06)], color, bevel=0.04)
        else:
            m.hull([(-0.20, 0.22, -0.09), (0.20, 0.22, -0.09), (-0.20, 0.22, 0.09), (0.20, 0.22, 0.09), (-0.10, 0.46, 0), (0.16, 0.40, 0)], color, bevel=0.03)
        m.pop()
        if 0 < k < 6:
            for z in (-1, 1):
                if (k, z) == (2, -1):
                    continue  # and one rib
                far = 0.80 + 0.36 * s
                rib = curve([(x, y + 0.06, z * 0.30 * s), (x + 0.05, y + 0.12, z * 0.75 * far), (x + 0.12, y * 0.45, z * 1.08 * far), (x + 0.10, -0.25, z * 0.96 * far)], 6)
                tube(m, rib, [(0.10, 0.13), (0.10, 0.14), (0.10, 0.14), (0.095, 0.13), (0.09, 0.12), (0.075, 0.10), (0.06, 0.08)], color, sides=6, wobble=0.04)
    p = Vector((0.48, 1.08, 0))
    wrap(m, tuple(p - Vector((0.16, 0, 0))), tuple(p + Vector((0.16, 0, 0))), 0.36, 4, ROPE, 0.04)  # two bones are tied together
    heap(m, (0, 0, 0.0), 3.5, 1.05, 0.85, sides=20)
    heap(m, (-1.9, 0, -0.75), 1.5, 0.75, 0.30, sides=12)
    return done(m, 0.9, 0.45)


@model((24, 10), (90, 6))
def Desert_Ruin_Wall():
    """A piece of a house wall with an empty window, 4.6 m wide, 3.1 m tall. The light falls through the window: do not stand there."""
    m = Model("Desert_Ruin_Wall", 211)
    row, tops = 0.46, lambda x: 3.05 if x < -0.9 else 2.65 if x < 0.9 else 2.1 if x < 1.7 else 1.25
    for i in range(7):
        y0, y1 = i * row - 0.10, (i + 1) * row - 0.10
        x = -2.3
        right = 2.3
        while tops(right - 0.2) < y1 - 0.1 and right > x:
            right -= 0.15
        hole = 2 <= i <= 4
        for a, b in (((x, -0.55), (0.45, right)) if hole else ((x, right),)):
            block_row(m, a, b, y0, y1, -0.30, 0.30, STONE, other=STONE2)
    m.box((-0.05, 5 * row - 0.02, 0), (1.62, 0.20, 0.74), WOOD, bevel=0.03, crooked=0.02)  # the beam over the window
    m.box((-0.05, 2 * row - 0.10, -0.06), (1.40, 0.16, 0.80), STONE2, bevel=0.04, crooked=0.02)
    m.box((0.33, 1.42, -0.42), (0.52, 0.98, 0.06), TIN, rot=(0, -58, 5), bevel=0.02, crooked=0.02)  # one shutter left
    stick(m, (-1.05, 2.75, -0.335), (-0.86, 2.10, -0.335), 0.02, DARK)
    stick(m, (-0.86, 2.10, -0.335), (-1.02, 1.62, -0.335), 0.02, DARK)
    for y in (2.48, 1.92):
        staple(m, (-1.20, y, -0.33), (-0.70, y - 0.04, -0.33), (0, 0, -1), 0.032)
    for x, z, s in ((2.0, -0.75, 0.42), (1.45, -1.05, 0.30), (2.65, 0.1, 0.36)):  # what fell down
        m.box((x, s * 0.36, z), (s * 1.6, s, s * 1.2), STONE, rot=(m.r(-14, 14), m.r(0, 60), m.r(-16, 16)), bevel=0.05)
    heap(m, (0.7, 0, 0.30), 2.6, 0.80, 0.50, sides=16)
    heap(m, (-1.5, 0, -0.30), 1.2, 0.60, 0.28, sides=12)
    return done(m, 0.8, 0.45)


@model((24, 8), (90, 4))
def Desert_Ruin_Arch():
    """An arch that stands alone, 4.8 m wide, 4.4 m tall. You walk through 2.6 m."""
    m = Model("Desert_Ruin_Arch", 213)
    for s in (-1, 1):
        for i in range(5):
            w = 1.02 + m.r(-0.05, 0.05)
            m.box((s * (1.82 + m.r(-0.03, 0.03)), i * 0.46 + 0.12, m.r(-0.03, 0.03)), (w, 0.475, 0.92 + m.r(-0.05, 0.05)), STONE if (i + (s > 0)) % 2 else STONE2, bevel=0.06, crooked=0.02, vary=0.08)
        m.box((s * 1.80, 2.32, 0), (1.22, 0.20, 1.06), STONE2, bevel=0.05, crooked=0.02)
    n, r0, r1 = 9, 1.30, 2.18
    for k in range(n):
        if k == 6:
            r = 1.95
        else:
            r = r1 + m.r(-0.05, 0.08)
        a0, a1 = math.pi * k / n + 0.008, math.pi * (k + 1) / n - 0.008
        if k == 4:  # the key stone slipped a little
            m.push((0, -0.14, 0))
        pts = [(math.cos(a) * q, 2.42 + math.sin(a) * q) for a, q in ((a0, r0), (a0, r), ((a0 + a1) / 2, r * 1.02), (a1, r), (a1, r0))]
        plate(m, pts, -0.42 + m.r(-0.03, 0.03), 0.42 + m.r(-0.03, 0.03), STONE2 if k % 3 == 1 else STONE, bevel=0.06, vary=0.08)
        if k == 4:
            m.pop()
    staple(m, (-0.50, 4.30, -0.44), (0.02, 4.24, -0.44), (0, 0, -1), 0.045)
    staple(m, (0.12, 3.95, -0.44), (0.62, 4.06, -0.44), (0, 0, -1), 0.045)
    for k, (x, c) in enumerate(((-1.52, PLUM), (-1.98, CREAM))):  # two strips of cloth nailed to the pillar
        m.sheet(lambda u, v: (x + 0.30 * v, 2.18 - (1.15 + 0.3 * k) * u, -0.55 - 0.05 * math.sin(u * 6 + k)), 5, 1, c, thick=0.02, vary=0.03)
    heap(m, (-1.9, 0, 0.1), 1.1, 1.0, 0.45, sides=12)
    heap(m, (1.95, 0, 0), 1.25, 0.95, 0.65, sides=12)
    return done(m, 0.9, 0.45)


@model((28, 12), (90, 6))
def Desert_Ruin_Pillar():
    """A broken pillar, 2.9 m tall and 1.3 m thick, and the piece that fell off."""
    m = Model("Desert_Ruin_Pillar", 217)
    m.box((0, 0.12, 0), (1.55, 0.40, 1.55), STONE2, rot=(0, 8, 2), bevel=0.07, crooked=0.03)
    y, spin = 0.30, 0
    for k, h in enumerate((0.72, 0.66, 0.70)):
        tube(m, [(0.03 * k, y, 0), (0.03 * k + 0.01, y + 0.05, 0), (0.03 * k + 0.02, y + h - 0.05, 0.01), (0.03 * k + 0.02, y + h, 0.01)], [0.54, 0.58, 0.565, 0.53], STONE if k != 1 else STONE2, sides=16, ribs=0.07, wobble=0.015, up=(0, 0, 1), spin=k * 9, mat="stone")
        y += h - 0.01
    m.hull([(math.cos(a) * 0.53 + 0.08, y - 0.02, math.sin(a) * 0.53) for a in (0, 0.8, 1.6, 2.4, 3.2, 4.0, 4.8, 5.6)] + [(-0.36, y + 0.62, 0.05), (-0.18, y + 0.52, -0.32), (-0.30, y + 0.38, 0.36), (0.30, y + 0.16, 0.2), (0.34, y + 0.12, -0.2)], STONE, bevel=0.04, mat="stone")
    wrap(m, (0.05, 0.92, 0), (0.05, 1.20, 0), 0.575, 4, ROPE, 0.045)
    m.push((1.30, 0.40, -0.62), (0, 32, 84))
    tube(m, [(0, -0.42, 0), (0, -0.37, 0), (0, 0.34, 0), (0, 0.40, 0)], [0.50, 0.54, 0.53, 0.48], STONE2, sides=16, ribs=0.07, wobble=0.015, up=(0, 0, 1), mat="stone")
    m.pop()
    heap(m, (0.1, 0, 0.2), 1.35, 1.1, 0.42, sides=14)
    heap(m, (1.35, 0, -0.45), 0.9, 0.7, 0.24, sides=12)
    return done(m, 0.8, 0.45)


@model((32, 16), (90, 8))
def Desert_Ruin_Stairs():
    """Six steps that lead nowhere any more, 2.4 m wide, 1.8 m tall. They go up towards +z: you can stand on top and jump."""
    m = Model("Desert_Ruin_Stairs", 219)
    for i in range(6):
        y1 = (i + 1) * 0.30
        z0 = -1.35 + i * 0.44
        block_row(m, -1.2, 1.2, y1 - 0.32, y1, z0, 1.42, STONE if i % 2 else STONE2, long=0.85, other=STONE2)
        if i > 0:
            block_row(m, -1.17, 1.17, y1 - 0.62, y1 - 0.32, z0 + 0.10, 1.40, STONE_DARK, long=1.2)
    m.box((0.62, 0.93, -0.07), (0.55, 0.06, 0.46), WOOD2, rot=(0, 4, 0), bevel=0.02)  # a board over a broken step
    m.sheet(lambda u, v: (-0.72 + 0.86 * v, 1.83 - 1.72 * u + 0.05 * math.sin(u * 37), 1.05 - 2.55 * u), 12, 1, PLUM, thick=0.03, vary=0.02, facevary=0.06, tone=lambda p, q: CREAM if abs(p.z + 0.1) < 0.12 or p.z > 0.85 else None)  # an old carpet
    heap(m, (-1.35, 0, 0.4), 0.75, 1.5, 0.75, sides=14)
    heap(m, (1.4, 0, -0.3), 0.6, 1.3, 0.35, sides=12)
    return done(m, 0.8, 0.45)


@model((28, 26), (90, 10))
def Desert_Ruin_Floor():
    """Slabs of an old floor, about 4 x 3.6 m, almost flat. In the market this is firm ground: here you do not sink."""
    m = Model("Desert_Ruin_Floor", 223)
    spots = [(-1.35, -1.05, 1.25, 1.35), (0.10, -1.20, 1.45, 1.05), (1.45, -0.85, 1.05, 1.60), (-1.30, 0.45, 1.40, 1.40), (0.15, 0.10, 1.25, 1.35), (1.40, 0.80, 1.20, 1.35), (-0.05, 1.30, 1.35, 0.85)]
    for k, (x, z, w, d) in enumerate(spots):
        tone = STONE2 if k % 3 == 0 else STONE
        m.box((x, 0.02 + m.r(-0.02, 0.03), z), (w, 0.20, d), tone, rot=(m.r(-2.5, 2.5), m.r(-6, 6), m.r(-2.5, 2.5)), bevel=0.05, crooked=0.05, vary=0.08, mat="slab")
    p = (-1.35, 0.14, 0.45)  # a sun is scratched into one of them
    for k in range(8):
        a = k * math.pi / 4 + 0.2
        stick(m, (p[0] + math.cos(a) * 0.24, 0.145, p[2] + math.sin(a) * 0.24), (p[0] + math.cos(a) * 0.42, 0.145, p[2] + math.sin(a) * 0.42), 0.016, STONE_DARK)
    m.lathe(p, [(0.16, -0.02), (0.15, 0.012), (0.12, 0.012), (0.11, -0.01)], STONE_DARK, sides=10)
    for a, b in (((-0.62, 0.14, -0.55), (-0.42, 0.14, -0.90)), ((0.78, 0.14, 0.20), (0.92, 0.14, -0.22))):
        staple(m, a, b, (0, 1, 0), 0.028)
    heap(m, (1.9, 0, 1.4), 0.9, 0.7, 0.22, sides=12)
    heap(m, (-1.95, 0, -0.4), 0.55, 1.0, 0.18, sides=12)
    return done(m, 0.5, 0.42)


# ---------------------------------------------------------------- the sand itself
@family(["Desert_Drift_a", "Desert_Drift_b", "Desert_Drift_c"], (28, 16), (90, 6))
def drift(m, kind):
    """Sand that leans against something at its back (+z, it ends at z = 0). a: 2.4 m wide, 0.7 m tall. b: 4.4 m, 1.3 m: it hides you.
    c: 7.5 m, 2.2 m. It is sewn cloth, so it has a seam and a patch."""
    w, d, h = {"a": (2.4, 1.5, 0.7), "b": (4.4, 2.7, 1.3), "c": (7.5, 4.4, 2.2)}[kind]
    lean = {"a": 0.12, "b": -0.15, "c": 0.10}[kind]
    off = m.r(0, 9)
    def ground(x, z):  # x from -1 to 1, z from -1 (thin edge) to 0 (the wall)
        ridge = max(0.0, 1 - abs(x - lean * (1 + z)) ** 2.2)
        rise = (1 + z) ** 1.7
        return ridge * rise * (1 + 0.10 * noise(Vector((x * 2 + off, z * 2, 0)))) + 0.018 * math.sin(z * 26 + x * 5) * ridge * (1 + z)
    def top(u, v):
        x, z = u * 2 - 1, v - 1
        edge = 1 + 0.10 * noise(Vector((x * 3, off, 1)))
        return (x * w / 2, h * ground(x, z) - 0.04, z * d * math.sqrt(max(0.05, 1 - (x * 0.92) ** 2)) * edge)
    nu, nv = {"a": (12, 8), "b": (16, 10), "c": (22, 14)}[kind]
    m.sheet(top, nu, nv, SAND, vary=0.02, facevary=0.012, smooth=True)
    # the back, closed
    line = [top(i / nu, 1.0) for i in range(nu + 1)]
    m.add(line + [(x, -0.1, z) for x, y, z in line], [(i, i + 1, nu + 2 + i, nu + 1 + i) for i in range(nu)], SAND_DEEP, vary=0)
    s = {"a": -0.25, "b": 0.30, "c": -0.30}[kind]
    seam(m, [Vector(top((s + 1) / 2 + 0.03 * math.sin(k), 0.25 + 0.72 * k / 8)) for k in range(9)], (0, 0.86, -0.5), THREAD, every=0.26 * h ** 0.5, wide=0.17 * h ** 0.5, r=0.014 * (1 + h * 0.3))
    if kind != "a":
        patch(m, (-s * w * 0.42, h * 0.55 + 2, -d * 0.42 - 1.0), (0, -0.9, 0.45), h * 0.62, h * 0.55, SAND_DEEP if kind == "b" else FADED, spin=16, every=0.22, long=0.10, lift=0.025)
    done(m, 0.6, 0.25)
    tint(m, lambda p: (SAND_LIT, 0.65 * max(0, p.y / h - 0.25)))


@model((0, 7), (35, 14))
def Desert_Dune_Ridge():
    """The far horizon: 40 m wide, 7 m tall. Both ends have the same height, so it can stand in a row (every 40 m along x).
    Seams as long as a street run over it."""
    m = Model("Desert_Dune_Ridge", 229)
    def crest(x):
        a = x / 40 * 2 * math.pi
        return 4.6 + 1.7 * math.cos(a + 0.6) + 1.1 * math.sin(2 * a), 1.6 * math.sin(a) + 0.7 * math.cos(3 * a)
    def front(u, v):
        x = -20 + 40 * u
        h, z = crest(x)
        a = x / 40 * 2 * math.pi
        f = v ** 1.45
        return (x, -0.8 + (h + 0.8) * f + 0.16 * math.sin(6 * a + v * 9) * math.sin(math.pi * v), -13 + (13 + z) * v)
    def rear(u, v):
        x = -20 + 40 * u
        h, z = crest(x)
        return (x, h - (h + 0.8) * v ** 0.8, z + 4.5 * v)
    m.sheet(front, 26, 8, SAND, smooth=True, vary=0, facevary=0.012)
    m.sheet(rear, 26, 2, SAND_DEEP, vary=0, facevary=0.012, smooth=True)
    for u0, u1 in ((0.14, 0.20), (0.56, 0.47), (0.82, 0.88)):
        seam(m, [Vector(front(u0 + (u1 - u0) * k / 10, 0.10 + 0.88 * k / 10)) for k in range(11)], (0, 0.9, -0.43), THREAD, every=0.95, wide=0.75, r=0.06)
    patch(m, (-5.0, 12, -8), (0, -1, 0.35), 5.2, 4.6, mix(SAND, FADED, 0.5), spin=12, every=0.95, long=0.55, lift=0.10, n=5, thick=0.08)
    return tint(m, lambda p: (SAND_LIT, 0.75 * (p.y - 1.5) / 5) if p.y > 1.5 else (INDIGO, 0.22 * (1.5 - p.y) / 2.3))


# ---------------------------------------------------------------- 4. the sundial
@model((20, 14), (-32, 26))
def Desert_Tower_Fallen():
    """The clock tower. It fell over and has been lying here since: 17 m long along x, 4.6 m thick, its roof at +x.
    The round hole is where its face was (Desert_Clock_Face lies in the square)."""
    m = Model("Desert_Tower_Fallen", 233)
    m.push((0, 1.55, 0), (-7, 0, -3))
    s, x0, course = 2.05, -8.0, 0.98
    m.box((-2.9, 0, 0), (9.9, s * 2 - 0.35, s * 2 - 0.35), STONE_DARK, bevel=0, crooked=0)
    hole = (-0.2, 0.15, 1.55)  # the middle of the clock (x, y) and its radius
    for i in range(10):
        a, b = x0 + i * course, x0 + (i + 1) * course
        ragged = i == 0
        for side in range(4):  # 0: towards the player, 1: top, 2: back, 3: below
            if side == 3 and i > 1:
                continue  # nobody sees it, it lies in the sand
            cuts = [-s]
            while cuts[-1] < s - 0.2:
                cuts.append(min(s, cuts[-1] + m.r(0.75, 1.25)))
            if s - cuts[-2] < 0.45:
                cuts.pop(-2)
            for p, q in zip(cuts, cuts[1:]):
                if ragged and m.rnd.random() < 0.45:
                    continue
                mid = (p + q) / 2
                if side == 0 and math.hypot((a + b) / 2 - hole[0], mid - hole[1]) < hole[2] + 0.12:
                    continue
                if side in (0, 2) and i == 3 and abs(mid) < 0.75:
                    continue  # a window
                out = m.r(-0.03, 0.04)
                at = {0: ((a + b) / 2, mid, -s - out), 1: ((a + b) / 2, s + out, mid), 2: ((a + b) / 2, mid, s + out), 3: ((a + b) / 2, -s - out, mid)}[side]
                size = (b - a + 0.012, q - p + 0.012, 0.40) if side in (0, 2) else (b - a + 0.012, 0.40, q - p + 0.012)
                m.box(at, size, STONE2 if m.rnd.random() < 0.28 else STONE, bevel=0.055, crooked=0.018, vary=0.08)
    # ---- bands of dark wood where the floors were
    for x in (-5.25, 1.95):
        for side, (y, z, h, d) in enumerate(((0, -s - 0.24, 2 * s + 0.62, 0.16), (s + 0.24, 0, 0.16, 2 * s + 0.62), (0, s + 0.24, 2 * s + 0.62, 0.16))):
            m.box((x, y, z), (0.34, h, d), WOOD, bevel=0.04, crooked=0.03)
    # ---- the hole of the clock: a tin ring, and the wheels inside
    m.push((hole[0], hole[1], -s - 0.10), (-90, 0, 0))
    n = 14
    for k in range(n):
        if k == 5:
            continue  # one piece of the ring is gone
        a0, a1 = k * 2 * math.pi / n + 0.02, (k + 1) * 2 * math.pi / n - 0.02
        v = [(math.cos(a) * r, y, math.sin(a) * r) for y in (-0.10, 0.26) for a, r in ((a0, 1.50), (a1, 1.50), (a1, 1.86), (a0, 1.86))]
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], TIN if k % 4 else TIN2, bevel=0.03, vary=0.06)
    m.lathe((0, -0.24, 0), [(1.52, 0), (0, 0.01)], DARK, sides=16, vary=0, mat="plain")
    def gear(x, z, r, teeth, color, y):
        pts = []
        for k in range(teeth * 2):
            a = (k + 0.5) * math.pi / teeth
            pts.append((x + math.cos(a) * r * (1.0 if k % 2 else 0.84), z + math.sin(a) * r * (1.0 if k % 2 else 0.84)))
        v = [(px, y, pz) for px, pz in pts] + [(px, y + 0.10, pz) for px, pz in pts]
        c = len(pts)
        m.add(v, [tuple(range(c)), tuple(range(c, 2 * c))] + [(k, (k + 1) % c, c + (k + 1) % c, c + k) for k in range(c)], color, vary=0.05)
        m.lathe((x, y + 0.06, z), [(r * 0.24, 0), (r * 0.22, 0.14), (0, 0.16)], IRON, sides=8)
    gear(-0.42, 0.30, 0.86, 13, BRASS, -0.20)
    gear(0.66, -0.52, 0.62, 10, RUST, -0.10)
    gear(0.72, 0.66, 0.44, 8, IRON, -0.17)
    m.pop()
    # ---- window: dark, with a shutter that hangs
    wx = x0 + 3.5 * course
    m.box((wx, 0, -s - 0.02), (course - 0.05, 1.5, 0.12), DARK, bevel=0, mat="plain")
    for y in (-0.86, 0.86):
        m.box((wx, y, -s - 0.16), (1.15, 0.18, 0.34), WOOD, bevel=0.03)
    m.box((wx - 0.62, -0.05, -s - 0.42), (0.07, 1.45, 0.62), TIN, rot=(8, 24, 0), bevel=0.02)
    # ---- the roof: a pointed hat of old tin, seams and dents, and a bent sun on its tip
    eave, tip = 1.95, 8.6
    levels = [(eave - 0.05, 2.62), (eave + 0.55, 2.28), (eave + 2.2, 1.55), (eave + 4.2, 0.80), (tip, 0.12)]
    for j in range(4):  # each side its own colors, in courses that lap over each other
        m.push((0, 0, 0), (j * 90, 0, 0))
        for k, ((xa, ra), (xb, rb)) in enumerate(zip(levels, levels[1:])):
            parts = (4, 3, 3, 2)[k]
            for q in range(parts):
                u0, u1 = q / parts * 2 - 1, (q + 1) / parts * 2 - 1
                lift = 0.07 + m.r(0, 0.05)
                v = [(xa, ra + lift, ra * u0), (xa, ra + lift, ra * u1), (xb + 0.10, rb + 0.02, rb * u1), (xb + 0.10, rb + 0.02, rb * u0),
                     (xa, ra - 0.05, ra * u0), (xa, ra - 0.05, ra * u1), (xb + 0.10, rb - 0.12, rb * u1), (xb + 0.10, rb - 0.12, rb * u0)]
                old = m.rnd.random()
                m.add(v, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], RUST if old < 0.16 else TIN2 if old < 0.42 else TIN, bevel=0.025, vary=0.05, mat="paintmetal")
        m.pop()
    m.box((eave - 0.05, 0, 0), (0.12, 5.0, 5.0), DARK, bevel=0, mat="plain")
    m.log((tip - 0.2, 0, 0), (tip + 1.0, 0.10, 0), 0.05, IRON, sides=6, bevel=0)
    m.push((tip + 0.55, 0.06, 0), (0, 0, 14))
    m.lathe((0, 0, 0), [(0.02, -0.03), (0.24, -0.03), (0.24, 0.03), (0.02, 0.03)], BRASS, sides=12, rot=(90, 0, 0))
    for k in range(8):
        a = k * math.pi / 4
        stick(m, (math.cos(a) * 0.28, math.sin(a) * 0.28, 0), (math.cos(a) * 0.46, math.sin(a) * 0.46, 0), 0.03, BRASS)
    m.pop()
    # ---- a crack over the top, with staples as big as arms
    hit = caster(m)
    line = [(-6.6, 1.5), (-6.1, 0.7), (-6.4, -0.1), (-5.95, -1.0)]
    for (xa, ya), (xb, yb) in zip(line, line[1:]):
        p, q = hit((xa, ya, -6), (0, 0, 1)), hit((xb, yb, -6), (0, 0, 1))
        if p and q:
            stick(m, p[0] - Vector((0, 0, 0.01)), q[0] - Vector((0, 0, 0.01)), 0.045, DARK)
    for y in (1.15, 0.30, -0.55):
        x = -6.3
        p, q = hit((x - 0.45, y, -6), (0, 0, 1)), hit((x + 0.45, y + 0.05, -6), (0, 0, 1))
        if p and q:
            staple(m, p[0], q[0], (0, 0, -1), 0.06)
    patch(m, (4.4, 0.9, -6), (0, 0, 1), 1.0, 0.85, RUST, spin=18, thread=BRASS, long=0.03, every=0.22, lift=0.06, hit=hit)
    m.pop()
    # ---- the sand has climbed up on it
    heap(m, (-5.0, 0, -2.1), 3.6, 1.5, 0.95, sides=18)
    heap(m, (3.6, 0, -2.3), 3.4, 1.4, 0.80, sides=18)
    heap(m, (-1.0, 0, 2.4), 7.6, 2.0, 1.7, sides=22)
    heap(m, (-8.4, 0, 0), 1.6, 2.6, 0.7, sides=16)
    for x, z, s_ in ((-9.4, -1.2, 0.6), (-8.9, -2.7, 0.45), (-10.0, 0.6, 0.5)):
        m.box((x, s_ * 0.35, z), (s_ * 1.5, s_, s_ * 1.2), STONE, rot=(m.r(-15, 15), m.r(0, 80), m.r(-15, 15)), bevel=0.06)
    return done(m, 1.2, 0.45)


@model((28, 34), (90, 12))
def Desert_Clock_Face():
    """The face of the clock, 9 m across. It lies flat in the sand and you walk on it: its top is at y = 0.10. Twelve o'clock is +z.
    All its numbers have fallen off: they stand in the sand around it (Desert_Hour_3, _7, _9)."""
    m = Model("Desert_Clock_Face", 239)
    def ring(r0, r1, y1, count, color, other, gap=0.7, bevel=0.045, start=0.0):
        for k in range(count):
            a0, a1 = math.radians(start + k * 360 / count + gap), math.radians(start + (k + 1) * 360 / count - gap)
            y = y1 + m.r(-0.012, 0.012)
            pts = [(a, r) for a, r in ((a0, r0), (a1, r0), (a1, r1), ((a0 + a1) / 2, r1 * 1.004), (a0, r1))]
            v = [(math.sin(a) * r, h, math.cos(a) * r) for h in (y - 0.30, y) for a, r in pts]
            n = 5
            m.add(v, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], other if k % 3 == 1 else color, bevel=bevel, vary=0.05)
    enamel, enamel2 = dye("#c9b48e", "plaster"), dye("#bda27c", "plaster")
    m.lathe((0, -0.25, 0), [(4.42, 0), (4.42, 0.24), (0, 0.24)], STONE_DARK, sides=32)
    ring(3.98, 4.50, 0.13, 24, TIN, TIN2)
    ring(2.70, 3.95, 0.10, 12, enamel, enamel2, gap=0.5, start=15)
    ring(1.18, 2.67, 0.10, 8, enamel2, enamel, gap=0.8, start=8)
    ring(0.52, 1.15, 0.11, 6, TIN2, TIN, gap=1.6)
    # ---- the marks of the hours, and one big one at twelve
    for k in range(12):
        big = k % 3 == 0
        m.push((0, 0, 0), (0, k * 30, 0))
        m.box((0, 0.115, 3.34), (0.24 if big else 0.13, 0.045, 0.92 if big else 0.62), INDIGO, bevel=0.012, crooked=0.01, mat="paint")
        m.pop()
    for k in range(60):
        if k % 5:
            a = math.radians(k * 6)
            m.box((math.sin(a) * 3.80, 0.108, math.cos(a) * 3.80), (0.05, 0.03, 0.14), INDIGO, rot=(0, k * 6, 0), bevel=0, crooked=0, mat="paint")
    # ---- a crack through it, held by staples
    line = [(-3.9, 1.2), (-2.6, 0.7), (-1.7, 1.25), (-0.9, 0.75)]
    for (xa, za), (xb, zb) in zip(line, line[1:]):
        stick(m, (xa, 0.105, za), (xb, 0.105, zb), 0.03, DARK)
    for (x, z) in ((-3.2, 0.95), (-2.15, 0.98), (-1.3, 1.0)):
        staple(m, (x - 0.10, 0.10, z - 0.30), (x + 0.08, 0.10, z + 0.32), (0, 1, 0), 0.034)
    m.lathe((0, 0.02, 0), [(0.50, 0), (0.46, 0.16), (0.20, 0.20), (0.20, 0.42), (0, 0.44)], BRASS, sides=14)  # the hand turns on this pin
    for a, r, w in ((40, 4.6, 1.3), (130, 4.7, 1.0), (215, 4.55, 1.5), (300, 4.75, 1.1)):
        heap(m, (math.sin(math.radians(a)) * r, 0, math.cos(math.radians(a)) * r), w, 0.6, 0.20, sides=12, turn_=a)
    return done(m, 0.4, 0.35)


@model((62, 10), (90, 3))
def Desert_Clock_Hand():
    """The one hand that still turns: 14.2 m long and nowhere lower than 2.1 m before its tip (4 m at the sun), it stands on its edge like a wall, so it throws a shadow. (0, 0, 0) is the pin it turns on,
    it points to +z. Closed down to the ground, no hole in it: what looks like cover is cover. A small wheel carries its tip."""
    m = Model("Desert_Clock_Hand", 241)
    m.push((0, 0, 0), (0, -90, 0))  # from here on x runs along the hand, and the far side of the blade is -z
    top = [(-1.9, 1.5), (-1.45, 2.15), (-0.95, 1.80), (-0.6, 2.35), (0.0, 2.62), (0.6, 2.35), (1.2, 2.25), (4.4, 2.20), (7.3, 2.25), (7.9, 3.05), (9.0, 4.05), (10.1, 3.05), (10.7, 2.25), (12.0, 2.15), (12.35, 3.10), (13.3, 1.80), (14.2, 0.35)]
    def high(x):
        for (xa, ya), (xb, yb) in zip(top, top[1:]):
            if xa <= x <= xb:
                return ya + (yb - ya) * (x - xa) / (xb - xa)
        return top[-1][1]
    joints = [-1.9, -0.95, 0.75, 2.6, 4.4, 6.1, 7.6, 9.0, 10.4, 12.0, 14.2]
    for k, (a, b) in enumerate(zip(joints, joints[1:])):
        inner = [p for p in top if a < p[0] < b]
        out = 0.035 * (k % 2)
        pts = [(a - 0.03, 0.05 + m.r(0, 0.03)), (b + 0.03, 0.05 + m.r(0, 0.03))] + [(b + 0.03, high(min(14.2, b + 0.03)))] + [(p[0], p[1]) for p in reversed(inner)] + [(a - 0.03, high(max(-1.9, a - 0.03)))]
        plate(m, pts, -0.14 - out, 0.14 + out, (TIN, INDIGO, TIN2, TIN, TIN)[k % 5] if k != 6 else TIN2, bevel=0.03, vary=0.06, mat="paintmetal")
    # ---- a frame of iron along the top, straps with rivets over the joints
    line = [Vector((x, y + 0.03, 0)) for x, y in top]
    for p, q in zip(line, line[1:]):
        m.log(tuple(p), tuple(q), 0.10, RUST, sides=6, bevel=0, wobble=0.02)
    for x in joints[1:-1]:
        h = high(x)
        for s in (-1, 1):
            m.box((x, h / 2 + 0.03, s * 0.205), (0.20, h - 0.12, 0.05), IRON, rot=(0, 0, m.r(-1, 1)), bevel=0.012, crooked=0.01)
            for y in (0.35, h * 0.5, h - 0.35):
                m.lathe((x, y, s * 0.23), [(0.055, 0), (0.035, s * 0.035), (0, s * 0.045)], BRASS, sides=6, rot=(90, 0, 0))
    # ---- a sun on the wide part, on both sides
    for s in (-1, 1):
        m.push((9.0, 2.05, s * 0.19), (s * 90, 0, 0), 1.18)
        m.lathe((0, 0, 0), [(0.62, 0), (0.62, 0.08), (0.50, 0.11), (0.44, 0.06), (0, 0.10)], BRASS, sides=16)
        for k in range(10):
            a = k * math.pi / 5
            m.push((math.cos(a) * 0.86, 0.03, math.sin(a) * 0.86), (0, -math.degrees(a), 0)).box((0, 0, 0), (0.34, 0.06, 0.13), BRASS, bevel=0, crooked=0.01, taper=1.0).pop()
        m.pop()
    hit = caster(m)
    for x, y, s, c in ((3.4, 1.15, -1, RUST), (5.5, 1.35, 1, RUST), (11.3, 1.0, -1, TIN2), (1.9, 1.2, 1, TIN2)):
        patch(m, (x, y, s * 3), (0, 0, -s), 0.9, 0.75, c, spin=m.r(-18, 18), thread=BRASS, long=0.03, every=0.2, lift=0.04, hit=hit, mat="paintmetal")
    # ---- the hub, and a wheel under the tip
    m.lathe((0, 0.02, 0), [(0.62, 0), (0.62, 0.30), (0.46, 0.40), (0.46, 2.45), (0.56, 2.55), (0.50, 2.78), (0, 2.95)], BRASS, sides=14)
    for y in (0.75, 1.45, 2.1):
        m.lathe((0, y, 0), [(0.46, 0), (0.52, 0.03), (0.52, 0.10), (0.46, 0.13)], RUST, sides=14)
    for s in (-1, 1):
        m.push((12.2, 0.36, s * 0.34), (0, 90, 0))
        wheel(m, (0, 0, 0), 0.36, 0.14, IRON)
        m.pop()
    m.log((12.2, 0.36, -0.45), (12.2, 0.36, 0.45), 0.05, IRON, sides=6, bevel=0)
    m.pop()
    return done(m, 0.7, 0.38)


def stroke(m, pts, w, z0, z1, color, **more):
    """A thick line in the x-y plane, like a number cut out of a board."""
    p = [Vector((x, y, 0)) for x, y in pts]
    left, right = [], []
    for i in range(len(p)):
        d = (p[min(i + 1, len(p) - 1)] - p[max(i - 1, 0)]).normalized()
        side = Vector((-d.y, d.x, 0)) * w / 2
        left.append(p[i] + side)
        right.append(p[i] - side)
    n = len(p)
    v = [(q.x, q.y, z) for z in (z0, z1) for q in left + right]
    k = 2 * n
    faces = []
    for i in range(n - 1):
        a, b, c, d = i, i + 1, n + i + 1, n + i
        faces += [(a, b, c, d), (k + d, k + c, k + b, k + a), (a, b, k + b, k + a), (d, c, k + c, k + d)]
    faces += [(0, n, k + n, k), (n - 1, 2 * n - 1, k + 2 * n - 1, k + n - 1)]
    return m.add(v, faces, color, **more)


@family(["Desert_Hour_3", "Desert_Hour_7", "Desert_Hour_9"], (24, 10), (90, 6))
def hour(m, kind):
    """The numbers that fell off the clock. 2.8 m tall, 0.7 m thick, they stand in the sand and hide you when you miss the shadow."""
    color, w = {"3": INDIGO, "7": TIN, "9": PLUM}[kind], 0.52
    arc = lambda cx, cy, rx, ry, a0, a1, n: [(cx + math.cos(math.radians(a0 + (a1 - a0) * i / n)) * rx, cy + math.sin(math.radians(a0 + (a1 - a0) * i / n)) * ry) for i in range(n + 1)]
    lean = {"3": (-6, 14, 7), "7": (5, -10, -9), "9": (-7, 8, -5)}[kind]
    m.push((0, -0.28, 0), lean, 1.32)
    lines = {"3": [arc(-0.02, 1.70, 0.50, 0.46, 168, -88, 8), arc(-0.04, 0.72, 0.60, 0.56, 92, -122, 8)],
             "7": [[(-0.68, 2.08), (0.0, 2.10), (0.56, 2.08), (0.36, 1.55), (0.12, 0.95), (-0.10, 0.10)]],
             "9": [arc(0.0, 1.62, 0.48, 0.50, -6, 186, 8), arc(0.0, 1.62, 0.48, 0.50, 174, 366, 8), [(0.48, 1.66), (0.47, 1.12), (0.25, 0.52), (-0.25, 0.08)]]}[kind]
    paint_ = dye(color, "paint")
    for k, line in enumerate(lines):
        stroke(m, line, w, -0.25 + 0.012 * k, 0.25 - 0.012 * k, paint_, bevel=0.045, vary=0.03, tone=lambda p, n: mix(WOOD2, color, 0.25) if abs(n.z) < 0.55 else None)
    hit = caster(m)
    x, y = {"3": (0.44, 1.66), "7": (0.20, 1.20), "9": (-0.46, 1.6)}[kind]
    for d in (-0.13, 0.13):  # nailed boards hold it together
        p = hit((x, y + d, -3), (0, 0, 1))
        if p:
            m.box((p[0].x, p[0].y, p[0].z - 0.02), (0.66, 0.13, 0.05), WOOD2, rot=(0, 0, 12 + d * 40), bevel=0.012, crooked=0.01)
            for dx in (-0.2, 0.2):
                m.lathe((p[0].x + dx, p[0].y + dx * 0.25, p[0].z - 0.04), [(0.022, 0), (0, -0.02)], IRON, sides=5, rot=(90, 0, 0))
    m.pop()
    heap(m, (0.05, 0, 0.12), 1.45, 0.95, 0.50, sides=14)
    done(m, 0.7, 0.42)


@model((22, 8), (90, 4))
def Desert_Sundial_Gate():
    """The gate behind the clock: two leaning towers and half a sundial on top, 8 m wide, 7.2 m tall. The way through is 3.4 m wide and 3.8 m tall.
    The door is its own part, Gate_Door: it sinks into the sand (move it 3.8 m down)."""
    m = Model("Desert_Sundial_Gate", 251)
    for s in (-1, 1):
        for i in range(9):
            y0, f = i * 0.50 - 0.15, i / 9
            half, deep = 1.12 - 0.30 * f, 1.05 - 0.24 * f
            x = s * (2.86 - 0.14 * f)
            cut = m.r(-0.35, 0.35)
            for a, b in ((-half, cut), (cut, half)):
                m.box((x + (a + b) / 2, y0 + 0.25, m.r(-0.03, 0.03)), (b - a + 0.01, 0.512, deep * 2 + m.r(-0.05, 0.05)), STONE2 if (i * 3 + (a < cut)) % 4 == 0 else STONE, bevel=0.06, crooked=0.02, vary=0.08)
        m.box((s * 2.70, 4.45, 0), (2.05, 0.28, 2.0), STONE2, bevel=0.06, crooked=0.03)
        heap(m, (s * 3.2, 0, -0.35), 1.6, 1.5, 0.75 if s < 0 else 0.5, sides=14)
    m.box((-0.98, 4.12, 0), (2.10, 0.62, 1.45), STONE, rot=(0, 0, -2.5), bevel=0.07, crooked=0.02)
    m.box((1.02, 4.10, 0), (2.06, 0.62, 1.45), STONE2, rot=(0, 0, 2), bevel=0.07, crooked=0.02)
    for x in (-0.28,):
        staple(m, (x, 4.18, -0.73), (0.34, 4.14, -0.73), (0, 0, -1), 0.055)
    # ---- half a sundial: seven pieces like the rays of a sun, the pointer in the middle
    m.push((0, 4.62, 0), (0, 0, 1.5))
    for k in range(7):
        a0, a1 = math.pi * k / 7 + 0.012, math.pi * (k + 1) / 7 - 0.012
        r = (2.25, 2.45)[k % 2] if k != 5 else 1.75  # one is broken
        plate(m, [(math.cos(a) * q, math.sin(a) * q) for a, q in ((a0, 0.62), (a0, r), ((a0 + a1) / 2, r * 1.10 if k != 5 else r * 0.92), (a1, r), (a1, 0.62))], -0.24, 0.24, (TIN, STONE2, TIN2, STONE)[k % 4], bevel=0.05, vary=0.06)
        a = (a0 + a1) / 2
        m.box((math.cos(a) * 1.50, math.sin(a) * 1.50, -0.26), (0.62, 0.12, 0.05), INDIGO, rot=(0, 0, math.degrees(a)), bevel=0.01, mat="paint")
    plate(m, [(math.cos(math.pi * k / 8) * 0.60, math.sin(math.pi * k / 8) * 0.60) for k in range(9)], -0.30, 0.30, BRASS, bevel=0.03)
    m.hull([(-0.06, 0.05, -0.28), (0.06, 0.05, -0.28), (-0.06, 0.62, -0.28), (0.06, 0.62, -0.28), (0, 0.10, -1.05), (0, 0.18, -1.05)], BRASS, bevel=0.012)
    m.pop()
    # ---- flags of cloth on both sides
    for s, c in ((-1, PLUM), (1, INDIGO)):
        m.sheet(lambda u, v: (s * 2.78 + (v - 0.5) * 0.86 * (1 - 0.12 * u), 3.95 - 2.3 * u - (0.28 * (1 - abs(v - 0.5) * 2) if u == 1 else 0), -1.10 - 0.05 * math.sin(u * 7) - 0.06 * u), 7, 2, c, thick=0.03, vary=0.02, facevary=0.05, tone=lambda p, n: CREAM if 2.05 < p.y < 2.35 else None)
        m.log((s * 2.78 - 0.55, 3.98, -1.08), (s * 2.78 + 0.55, 3.98, -1.08), 0.045, WOOD2, sides=6, bevel=0, mat="bark")
    patch(m, (-2.75, 3.3, -4), (0, 0, 1), 0.42, 0.42, FADED, spin=10, thread=THREAD2, every=0.15)
    # ---- the door
    m.part("Gate_Door", (0, 0, 0.25))
    m.push((0, 0, 0.25))
    for k, x in enumerate((-1.30, -0.44, 0.44, 1.30)):
        m.box((x, 1.90, 0), (0.88, 3.86, 0.26), TIN if k % 2 else TIN2, bevel=0.035, crooked=0.012, vary=0.05)
    for y in (0.55, 3.25):
        m.box((0, y, -0.16), (3.44, 0.26, 0.08), IRON, bevel=0.015, crooked=0.01)
    m.push((0, 1.95, -0.14), (-90, 0, 0))
    m.lathe((0, 0, 0), [(0.62, 0), (0.62, 0.10), (0.50, 0.14), (0.42, 0.06), (0, 0.08)], BRASS, sides=16)
    m.pop()
    for k in range(12):
        a = k * math.pi / 6
        m.box((math.cos(a) * 0.86, 1.95 + math.sin(a) * 0.86, -0.16), (0.34, 0.11, 0.07), BRASS, rot=(0, 0, math.degrees(a)), bevel=0.01, crooked=0.008)
    m.pop()
    return done(m, 1.0, 0.45)


# ---------------------------------------------------------------- the goal
@model((18, 7), (-55, 12), (18, 40))
def Desert_Ship():
    """The stranded ship of tin, 13 m long along x, its bow at +x, 10 m to the top of the mast. It has tipped towards the player (-z).
    The open hatch at (-0.6, 0.9, -2) is where you throw yourself in. The brass plate beside it has a keyhole, and you carry a key.
    The golden lantern (Desert_Ship_Lantern) hangs from the hook of the mast: the builder gets the place from docs/stage-2.md."""
    m = Model("Desert_Ship", 257)
    m.push((0, 0.55, 0.25), (-11, 0, 4.5))
    def shape(u):
        """half width, keel, deck at u from 0 (stern) to 1 (bow)"""
        b = 2.15 * (math.sin(math.pi * min(1, u * 0.80 + 0.20)) ** 0.60)
        if u < 0.02:
            b = 1.35
        deck = 2.35 + 1.25 * (2 * u - 1) ** 2 + (0.55 * u ** 4)
        keel = -0.85 + 2.2 * max(0, u - 0.72) ** 1.6 * 4.2
        return max(0.05, b), keel, deck
    def hull(u, v):
        x = -6.2 + 12.4 * u
        b, keel, deck = shape(u)
        a = v * math.pi  # from the -z side under the keel to the +z side
        y = deck - (deck - keel) * abs(math.sin(a)) ** 0.62
        z = -b * math.copysign(abs(math.cos(a)) ** 0.72, math.cos(a))
        flare = 1.0 + 0.10 * (y - keel) / max(0.1, deck - keel)
        return (x + 0.55 * u * u * (y - keel) / 4.0, y, z * flare)
    def paint_(p, n):
        r = m.stack[-1]
        q = r[0].transposed() @ (p - r[1])
        belt = 1.15 + 0.9 * ((q.x / 6.2) ** 2) * 0.6
        if q.y < belt - 0.45:
            return RUST
        return CREAM_TIN if q.y < belt else (TIN if int((q.x + 20) / 1.55) % 3 else TIN2)
    CREAM_TIN = dye("#c4a97c", "paintmetal")
    m.sheet(hull, 16, 12, TIN, thick=0.10, tone=paint_, vary=0.0, facevary=0.05, mat="paintmetal")
    # ---- straps over the joints, a rail along the edge
    for i in range(2, 16, 2):
        u = i / 16
        line = [Vector(hull(u, k / 12)) for k in range(0, 13)]
        mid = Vector((line[0].x, 1.2, 0))
        for part in (line[0:6], line[7:13]):
            part = [p + (p - mid).normalized() * 0.03 for p in part]
            tube(m, part, [(0.09, 0.035)] * len(part), IRON, sides=4, spin=45, up=(1, 0, 0), wobble=0)
    for v in (0.0, 1.0):
        line = [Vector(hull(k / 14, v)) + Vector((0, 0.05, 0)) for k in range(15)]
        tube(m, line, [0.10] * 15, WOOD, sides=6, mat="bark")
    tube(m, [Vector(hull(0.0, k / 10)) + Vector((-0.02, 0.0, 0)) for k in range(11)], [0.09] * 11, IRON, sides=5, up=(1, 0, 0))
    m.add([hull(0.0, k / 12) for k in range(13)], [tuple(range(13))], TIN2, mat="paintmetal", vary=0)  # the flat stern
    tube(m, [Vector(hull(1.0, 0)) + Vector((0.05, 0.18, 0)), Vector(hull(1.0, 0.25)) + Vector((0.12, 0, 0.1)), Vector(hull(1.0, 0.5)) + Vector((0.05, 0, 0))], [0.16, 0.14, 0.12], BRASS, sides=6)
    # ---- the deck
    n = 9
    for k in range(n):
        f0, f1 = -1 + 2 * k / n, -1 + 2 * (k + 1) / n
        def board(u, v, f0=f0, f1=f1):
            uu = 0.03 + 0.93 * u
            b, keel, deck = shape(uu)
            return (-6.2 + 12.4 * uu + 0.2, deck - 0.42, b * 0.99 * (f0 + (f1 - f0) * (0.03 + 0.94 * v)))
        m.sheet(board, 7, 1, WOOD2 if k % 2 else mix(WOOD2, WOOD, 0.35), thick=0.06, vary=0.05)
    # ---- the cabin at the stern, with a chimney and a round window
    m.push((-3.9, 2.32, 0), (0, 0, 3))
    m.box((0, 0.85, 0), (2.3, 1.7, 2.1), CREAM_TIN, bevel=0.07, crooked=0.04, mat="paintmetal")
    m.box((0.05, 1.80, 0), (2.75, 0.18, 2.55), RUST, rot=(0, 0, -2), bevel=0.05, crooked=0.03)
    for x in (-0.55, 0.45):
        m.push((x, 1.0, -1.06), (-90, 0, 0)).lathe((0, 0, 0), [(0.33, 0), (0.33, 0.08), (0.24, 0.10), (0.23, 0.03), (0, 0.03)], BRASS, sides=12).lathe((0, 0.035, 0), [(0.23, 0), (0, 0.004)], DARK, sides=12, mat="plain", vary=0).pop()
    m.box((1.17, 0.78, 0.1), (0.08, 1.45, 0.8), WOOD, bevel=0.02)
    tube(m, [(-0.6, 1.8, 0.3), (-0.62, 2.5, 0.32), (-0.45, 2.95, 0.32), (-0.05, 3.08, 0.32)], [0.17, 0.16, 0.16, 0.17], IRON, sides=8)
    m.pop()
    # ---- the mast, its yard and what is left of the sail
    foot, tip = Vector((0.9, 2.0, 0)), Vector((0.55, 9.1, -0.05))
    tube(m, [foot, foot.lerp(tip, 0.5) + Vector((0.08, 0, 0)), tip], [0.20, 0.17, 0.11], WOOD2, sides=8, mat="bark")
    wrap(m, tuple(foot.lerp(tip, 0.42)), tuple(foot.lerp(tip, 0.48)), 0.18, 4, ROPE, 0.045)
    m.log((-2.0, 7.55, -0.22), (3.35, 7.95, -0.22), 0.10, WOOD2, sides=7, r1=0.08, mat="bark")
    m.lathe((0.60, 8.15, 0), [(0.36, 0), (0.50, 0.10), (0.56, 0.62), (0.60, 0.62), (0.60, 0.74), (0.50, 0.74), (0.44, 0.14), (0, 0.12)], RUST, sides=10)  # the crow's nest is a pot
    cloths = [CREAM, FADED, CREAM, INDIGO2, CREAM, PLUM, CREAM]
    drop = [2.6, 3.7, 3.9, 3.4, 3.9, 2.1, 3.0]
    for k in range(7):
        x0, x1 = -1.75 + k * 0.70, -1.75 + (k + 1) * 0.70
        def sail(u, v, x0=x0, x1=x1, k=k):
            x = x0 + (x1 - x0) * u
            y = 7.52 + (x + 2.0) * 0.075 - drop[k] * v
            return (x + 0.03 * v, y + (0.16 * (u if k % 2 else 1 - u) if v == 1 else 0), -0.30 - 0.65 * math.sin(math.pi * min(1, v * 0.9)) * math.sin(math.pi * (0.12 + 0.76 * (x + 1.75) / 4.9)))
        m.sheet(sail, 2, 6, cloths[k], thick=0.035, vary=0.02, facevary=0.04)
        if k:
            for j in range(4):
                p = Vector(sail(0, 0.12 + 0.2 * j)) + Vector((0, 0, -0.03))
                stick(m, p + Vector((-0.10, 0.03, 0)), p + Vector((0.10, -0.03, 0)), 0.018, THREAD)
    for end in ((5.9, 3.9, 0), (-5.6, 4.0, -1.0), (-5.6, 4.0, 1.0)):
        rope(m, tuple(tip + Vector((0, -0.35, 0))), end, 0.12, r=0.028, parts=5)
    # ---- the hook for the lantern: an arm on the mast, towards the player and the bow
    m.log((0.62, 6.9, -0.05), (1.9, 7.15, -1.25), 0.06, IRON, sides=6, bevel=0)
    m.log((0.70, 6.2, -0.1), (1.35, 7.02, -0.75), 0.045, IRON, sides=6, bevel=0)
    # ---- patches of tin, and rivets
    hit = caster(m)
    for x, y, w, h, c, a in ((2.9, 1.75, 1.15, 0.90, RUST, 9), (-4.8, 1.3, 1.0, 0.85, CREAM_TIN, -12), (3.9, 0.95, 0.8, 0.7, TIN2, 20), (-3.1, 0.55, 0.9, 0.6, IRON, 5)):
        patch(m, (x, y, -7), (0, 0, 1), w, h, c, spin=a, thread=BRASS, long=0.04, every=0.21, lift=0.05, hit=hit, mat="paintmetal")
    patch(m, (0.6, 1.9, -7), (0, 0, 1), 0.7, 0.5, FADED, spin=-6, every=0.17, lift=0.05, hit=hit)  # cloth on tin: whoever mended this had only cloth left
    # ---- the open hatch: warm light, this is where you want to go
    g = hit((-0.75, 0.95, -7), (0, 0, 1))
    # It stands a hand out of the hull: sunk into the curved plates, half of its light was hidden behind them.
    # And it is a room, not a sheet: a bright floor, a dim ceiling, and the dark outline of a crate somebody left inside.
    m.push(tuple(g[0] + Vector((0, 0, -0.30))), (8, 0, 0))
    m.box((0, 0.05, 0.02), (1.66, 1.66, 0.06), "#ff9c3c", bevel=0, crooked=0, vary=0, glow=0.75)
    m.box((0, 0.62, -0.02), (1.66, 0.52, 0.03), "#b4571f", bevel=0, crooked=0, vary=0, glow=0.38)
    m.box((0, 0.26, -0.02), (1.66, 0.22, 0.03), "#de7a2c", bevel=0, crooked=0, vary=0, glow=0.55)
    m.box((0, -0.60, -0.02), (1.66, 0.36, 0.03), "#ffd27a", bevel=0, crooked=0, vary=0, glow=0.95)
    for x in (-0.42, 0.08, 0.5):
        m.box((x, -0.60, -0.04), (0.025, 0.36, 0.02), "#7a3c14", bevel=0, crooked=0, vary=0, glow=0.2)
    m.box((0.46, -0.20, -0.05), (0.44, 0.46, 0.03), "#2a140c", bevel=0, crooked=0.02, vary=0)
    m.box((0.36, 0.13, -0.05), (0.26, 0.22, 0.03), "#2a140c", bevel=0, crooked=0.03, vary=0)
    for s in (-1, 1):
        m.box((s * 0.88, 0.05, 0.05), (0.18, 1.95, 0.75), BRASS, bevel=0.03, crooked=0.015)
        m.box((0, 0.05 + s * 0.90, 0.05), (1.90, 0.18, 0.75), BRASS, bevel=0.03, crooked=0.015)
    m.box((-1.36, 0.10, -0.62), (0.10, 1.60, 1.30), TIN2, rot=(0, 22, 0), bevel=0.03, crooked=0.02, mat="paintmetal")  # its door stands open
    m.pop()
    # ---- the keyhole
    g = hit((-2.95, 1.55, -7), (0, 0, 1))
    m.push(tuple(g[0]), (-82, 0, 0))
    m.lathe((0, -0.05, 0), [(0.52, 0), (0.52, 0.12), (0.44, 0.17), (0, 0.17)], BRASS, sides=16)
    m.lathe((0, 0.115, 0.12), [(0.15, 0), (0.15, 0.012), (0, 0.012)], DARK, sides=10, vary=0, mat="plain")
    m.box((0, 0.121, -0.12), (0.13, 0.012, 0.36), DARK, bevel=0, crooked=0, vary=0, mat="plain")
    m.pop()
    m.pop()
    # ---- a plank up to the hatch, and the sand
    m.box((-0.55, 0.28, -2.95), (0.85, 0.09, 1.9), WOOD2, rot=(-13, 7, 0), bevel=0.025, crooked=0.02)
    heap(m, (-4.4, 0, -1.2), 3.0, 1.7, 0.95, sides=18)
    heap(m, (4.4, 0, -0.9), 3.2, 1.6, 0.85, sides=18)
    heap(m, (0.3, 0, 1.9), 6.6, 1.9, 1.5, sides=22)
    return done(m, 1.2, 0.42)


@model((28, 4), (90, 4))
def Desert_Ship_Lantern():
    """The golden lantern of the ship, 1.5 m tall. (0, 0, 0) is the hook: it hangs below. The only gold in this world."""
    m = Model("Desert_Ship_Lantern", 263)
    m.lathe((0, -0.16, 0), [(0.02, 0), (0.10, 0.02), (0.10, 0.06), (0.03, 0.14)], BRASS, sides=8)
    tube(m, [(-0.16, -0.30, 0), (-0.13, -0.12, 0), (0, -0.05, 0), (0.13, -0.12, 0), (0.16, -0.30, 0)], [0.028] * 5, IRON, sides=5, up=(0, 0, 1))
    m.lathe((0, -0.62, 0), [(0.50, 0), (0.52, 0.05), (0.34, 0.20), (0.16, 0.27), (0.14, 0.34), (0, 0.37)], BRASS, sides=8, bevel=0.012)
    m.lathe((0, -1.22, 0), [(0.27, 0), (0.33, 0.12), (0.34, 0.42), (0.29, 0.60)], GOLD, sides=8, glow=1.0, vary=0)
    for k in range(8):
        a = k * math.pi / 4
        c, s = math.cos(a), math.sin(a)
        tube(m, [(c * 0.30, -1.24, s * 0.30), (c * 0.365, -1.08, s * 0.365), (c * 0.375, -0.80, s * 0.375), (c * 0.33, -0.60, s * 0.33)], [0.022] * 4, IRON, sides=4)
    m.lathe((0, -1.42, 0), [(0.10, 0), (0.24, 0.05), (0.38, 0.12), (0.40, 0.20), (0.30, 0.22)], BRASS, sides=8, bevel=0.012)
    m.ball((0, -1.46, 0), (0.07, 0.09, 0.07), BRASS, detail=1)
    return done(m, 0.3, 0.35, ground=None)


# ---------------------------------------------------------------- what people left behind
@model((22, 12), (-60, 14))
def Desert_Tent():
    """A wide, low tent of many cloths on two poles, 5.6 m wide, 4.2 m deep, 3.3 m tall. Open towards the player, its back goes down to the
    sand: inside it is dark and safe."""
    m = Model("Desert_Tent", 269)
    colors = [INDIGO, CREAM, PLUM, FADED, CREAM, INDIGO2, PLUM]
    def ridge(x):
        return 1.92 + 0.98 * max(math.exp(-((x - 1.25) / 0.72) ** 2), 0.84 * math.exp(-((x + 1.20) / 0.78) ** 2))
    def roof(u, v):
        x = -2.8 + 5.6 * u
        if v <= 0.5:
            t = v * 2
            y, z = ridge(x) * t ** 1.12 - 0.04, 2.15 * (1 - t)
        else:
            t = v * 2 - 1
            y, z = ridge(x) + (1.92 - ridge(x)) * t ** 0.75 - 0.10 * math.sin(math.pi * t), -2.0 * t
        out = max(0.0, (abs(x) - 1.95) / 0.85)
        y *= 1 - out ** 1.25
        return (x + 0.03 * math.sin(v * 9), y + 0.03 * math.sin(u * 44) * min(1, y), z * (1 - 0.10 * out))
    m.sheet(roof, 14, 10, CREAM, thick=0.045, vary=0.0, facevary=0.05, tone=lambda p, n: mix(colors[max(0, min(6, int((p.x + 2.8) / 0.8)))], DARK, 0.45 if n.y < -0.1 else 0.0))
    for k in range(1, 7):  # every joint is sewn
        line = [Vector(roof(k / 7, j / 10)) for j in range(1, 11)]
        seam(m, line, (0, 0.8, 0.5) if k % 2 else (0, 0.9, 0.3), THREAD2 if k % 2 else THREAD, every=0.36, wide=0.17, r=0.015)
    for k in range(5):  # tongues over the way in
        x0, x1 = -1.95 + 0.78 * k, -1.95 + 0.78 * (k + 1)
        y0, y1 = roof((x0 + 2.8) / 5.6, 1.0)[1], roof((x1 + 2.8) / 5.6, 1.0)[1]
        tall = 0.40 + m.r(-0.06, 0.06) if k != 3 else 0.18
        plate(m, [(x0 + 0.01, y0 + 0.02), (x0 + 0.04, y0 - tall * 0.65), ((x0 + x1) / 2, (y0 + y1) / 2 - tall), (x1 - 0.04, y1 - tall * 0.65), (x1 - 0.01, y1 + 0.02)], -2.06, -2.02, (PLUM, CREAM)[k % 2], vary=0.03)
    for x, h in ((1.25, 3.30), (-1.20, 3.08)):  # the two poles come through the cloth
        m.log((x + 0.06, -0.2, 0.02), (x, h, 0), 0.065, WOOD2, sides=6, bevel=0, mat="bark")
        wrap(m, (x, h - 0.42, 0), (x, h - 0.26, 0), 0.075, 3, ROPE, 0.028)
    m.sheet(lambda u, v: (1.25 + 0.62 * u, 3.26 - 0.08 * u - (0.26 - 0.10 * u) * v, 0.10 * math.sin(u * 5)), 4, 1, FADED, thick=0.02)
    for s in (-1, 1):  # posts and ropes in front
        m.log((s * 2.02, -0.15, -2.05), (s * 1.93, 2.04, -1.98), 0.06, WOOD2, sides=6, bevel=0, mat="bark")
        rope(m, (s * 1.93, 1.98, -2.0), (s * 2.75, 0.06, -3.05), 0.04, r=0.02, parts=3)
        m.log((s * 2.70, 0.24, -3.10), (s * 2.80, -0.1, -2.98), 0.045, WOOD, sides=5, bevel=0, mat="bark")
    m.sheet(lambda u, v: (-0.75 + 1.5 * u, 0.05 + 0.02 * math.sin(v * 9), 0.9 - 3.6 * v), 4, 10, PLUM, thick=0.03, vary=0.02, tone=lambda p, q: CREAM if abs(p.x) > 0.40 else (INDIGO2 if int((p.z + 9) / 0.36) % 2 else None))
    for x, z, c, a in ((-1.25, 0.35, FADED, 20), (-1.35, -0.35, INDIGO2, -15), (1.35, 0.30, CREAM, 35)):
        m.ball((x, 0.17, z), (0.36, 0.19, 0.30), c, rot=(0, a, 0), detail=2)  # cushions
    hit = caster(m)
    patch(m, (-0.4, 1.2, 5), (0, 0, -1), 0.72, 0.62, FADED, spin=10, hit=hit)
    patch(m, (0.42, 6, -1.1), (0, -1, 0.1), 0.72, 0.62, INDIGO, spin=-9, thread=THREAD2, hit=hit)
    patch(m, (-1.75, 6, -0.9), (0, -1, 0.1), 0.52, 0.58, FADED, spin=14, hit=hit)
    heap(m, (-1.0, 0, 2.2), 2.4, 0.75, 0.42, sides=16)
    heap(m, (2.45, 0, 0.6), 0.75, 1.4, 0.32, sides=12)
    return done(m, 1.0, 0.42)


@model((14, 8), (60, 8))
def Desert_Flags():
    """Two crooked posts and a rope with small flags, 6 m wide, 2.9 m tall. It marks the way, and it shows when the wind begins."""
    m = Model("Desert_Flags", 271)
    tops = []
    for s, h in ((-1, 2.85), (1, 2.55)):
        x = s * 3.0
        line = [(x + s * 0.12, -0.3, 0), (x - s * 0.06, h * 0.5, 0.05), (x + s * 0.10, h, 0)]
        tube(m, line, [0.10, 0.085, 0.07], WOOD2, sides=6, mat="bark")
        m.ball((line[2][0], h + 0.05, 0), (0.12, 0.11, 0.12), BRASS if s < 0 else RUST, detail=1)
        wrap(m, (line[2][0], h - 0.34, 0), (line[2][0], h - 0.18, 0), 0.08, 2, ROPE, 0.03)
        heap(m, (x, 0, 0), 0.62, 0.55, 0.24, sides=10)
        tops.append((line[2][0], h - 0.24, 0))
    m.box((-2.98, 1.05, -0.02), (0.24, 0.50, 0.10), WOOD, rot=(0, 0, 6), bevel=0.02)  # a splint
    pts = rope(m, tops[0], tops[1], 0.55, r=0.022, parts=16)
    colors = [PLUM, CREAM, INDIGO2, FADED, CREAM, dye(TIN, "cloth"), PLUM]
    for k in range(1, 16):
        if k in (6, 11):
            continue  # two are lost
        p, c = pts[k], colors[k % 7]
        w, h, fly = 0.175, m.r(0.46, 0.62), m.r(0.02, 0.16)
        m.add([(p.x - w, p.y, 0.012), (p.x + w, p.y, 0.012), (p.x + m.r(-0.04, 0.04), p.y - h, -fly), (p.x - w, p.y, -0.012), (p.x + w, p.y, -0.012), (p.x, p.y - h, -fly - 0.024)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], c, vary=0.05)
    return done(m, 0.5, 0.40)


@model((28, 14), (90, 8))
def Desert_Milestone():
    """A milestone without a sign, 1.35 m tall. The iron that held the board is still there. Somebody tied a rag around it."""
    m = Model("Desert_Milestone", 277)
    m.push((0, -0.15, 0), (4, -12, 8))
    m.hull([(x * 0.36, 0, z * 0.27) for x in (-1, 1) for z in (-1, 1)] + [(x * 0.32, 1.08, z * 0.23) for x in (-1, 1) for z in (-1, 1)] + [(math.cos(a) * 0.32, 1.08 + math.sin(a) * 0.34, z * 0.21) for a in (0.5, 1.05, 1.6, 2.1, 2.65) for z in (-1, 1)], STONE2, bevel=0.05, mat="stone")
    for y in (0.72, 1.02):
        m.box((0, y, -0.265), (0.50, 0.05, 0.03), IRON, bevel=0.008, crooked=0.008)
        for x in (-0.21, 0.21):
            m.lathe((x, y, -0.275), [(0.03, 0), (0, -0.025)], RUST, sides=6, rot=(90, 0, 0))
    m.box((0.02, 0.87, -0.252), (0.40, 0.26, 0.012), dye("#d6b487", "stone"), bevel=0, crooked=0.01)  # paler where the board was
    m.lathe((0, 0.38, 0), [(0.41, 0), (0.44, 0.03), (0.43, 0.14), (0.40, 0.17)], PLUM, sides=8, wobble=0.05)
    m.sheet(lambda u, v: (0.30 + 0.12 * v + 0.30 * u, 0.50 - 0.45 * u, -0.30 - 0.06 * u), 3, 1, PLUM, thick=0.02)
    m.pop()
    for k, (r, x) in enumerate(((0.16, 0.62), (0.11, 0.66), (0.075, 0.64))):  # stones on each other: somebody was here
        m.rock((x, (0.08, 0.24, 0.36)[k], -0.30), (r * 2.4, r * 1.3, r * 2.1), STONE if k % 2 else STONE2, points=12, bevel=0.015, mat="rock")
    heap(m, (0, 0, 0.08), 0.95, 0.75, 0.28, sides=12)
    return done(m, 0.5, 0.42)


@model((70, 10), (105, 4))
def Desert_Carousel_Horse():
    """A horse from a carousel, up to its belly in the sand, it still jumps. 3 m long, 3.4 m tall with its pole, it looks along +z."""
    m = Model("Desert_Carousel_Horse", 281)
    coat, dark = dye("#a9958a", "paint"), dye("#7a5a56", "paint")  # greyish, so nobody takes it for the hero
    m.push((0, 0.12, 0), (-21, 0, 7))
    tube(m, [(0, 0.52, -1.25), (0, 0.60, -1.08), (0, 0.66, -0.65), (0, 0.62, -0.1), (0, 0.66, 0.40), (0, 0.76, 0.72), (0, 0.80, 0.86)], [(0.14, 0.16), (0.34, 0.36), (0.42, 0.42), (0.37, 0.36), (0.39, 0.42), (0.30, 0.36), (0.14, 0.18)], coat, sides=12, wobble=0.015, smooth=True)
    neck = curve([(0, 0.86, 0.50), (0, 1.28, 0.84), (0, 1.72, 0.98), (0, 1.92, 1.02)], 6)
    tube(m, neck, [(0.22, 0.36), (0.20, 0.33), (0.18, 0.29), (0.16, 0.25), (0.15, 0.21), (0.14, 0.18), (0.12, 0.14)], coat, sides=10, wobble=0.015, smooth=True, up=(1, 0, 0), spin=90)
    tube(m, [(0, 1.96, 0.86), (0, 2.00, 0.98), (0, 1.90, 1.22), (0, 1.72, 1.45), (0, 1.62, 1.58), (0, 1.60, 1.63)], [(0.10, 0.12), (0.17, 0.20), (0.15, 0.18), (0.11, 0.125), (0.115, 0.12), (0.07, 0.07)], coat, sides=9, wobble=0.015, smooth=True)
    for s in (-1, 1):
        m.push((s * 0.10, 2.13, 0.90), (-14, 0, s * -14)).lathe((0, 0, 0), [(0.06, 0), (0.05, 0.12), (0, 0.24)], coat, sides=5).pop()
        button(m, (s * 0.155, 1.97, 1.16), 0.055, DARK, rot=(0, 0, s * -84))
        m.ball((s * 0.075, 1.66, 1.58), (0.025, 0.03, 0.03), DARK, detail=1, mat="plain")
        # front legs: one stretched, one bent
        leg = [(s * 0.20, 0.55, 0.62), (s * 0.21, 0.42, 1.02), (s * 0.21, 0.55 if s > 0 else 0.10, 1.42 if s > 0 else 1.20), (s * 0.21, 0.42 if s > 0 else -0.05, 1.72 if s > 0 else 0.92)]
        tube(m, curve(leg, 6), [0.17, 0.145, 0.115, 0.09, 0.08, 0.075, 0.085], coat, sides=7, wobble=0.02, smooth=True)
        m.push(leg[3], (62 if s > 0 else 150, 0, 0)).lathe((0, -0.02, 0), [(0.085, 0), (0.12, 0.13), (0, 0.13)], dark, sides=8).pop()
        tube(m, curve([(s * 0.22, 0.52, -0.95), (s * 0.24, 0.10, -1.20), (s * 0.24, -0.45, -1.30)], 4), [0.20, 0.17, 0.12, 0.10, 0.09], coat, sides=7, smooth=True)
    # ---- the mane: tongues of wood, painted
    for k in range(7):
        p = Vector((0, 0.98 + 0.165 * k, 0.40 + 0.075 * k))
        m.hull([tuple(p + Vector((x, y, z))) for x in (-0.05, 0.05) for y, z in ((0.10, 0.02), (-0.10, 0.02), (-0.16, -0.24 - 0.05 * (k % 2)), (-0.04, -0.20))], PLUM, bevel=0.02, mat="paint")
    m.hull([(x, y, z) for x in (-0.05, 0.05) for y, z in ((2.18, 0.98), (2.10, 1.18), (1.92, 1.30), (2.04, 0.96))], PLUM, bevel=0.02, mat="paint")
    tube(m, curve([(0, 0.72, -1.18), (0, 0.92, -1.42), (0, 0.62, -1.72), (0, 0.18, -1.74)], 6), [0.07, 0.11, 0.13, 0.12, 0.10, 0.07, 0.02], PLUM, sides=7, mat="paint")
    # ---- saddle, blanket, straps
    def blanket(u, v):
        a, z = math.radians(-20 + 220 * u), -0.62 + 0.82 * v
        return (math.cos(a) * 0.44, 0.65 + math.sin(a) * 0.45 - (0.10 if u in (0, 1) else 0), z)
    m.sheet(blanket, 8, 4, INDIGO, thick=0.03, vary=0.02, tone=lambda p, n: None, facevary=0.05)
    m.sheet(lambda u, v: (math.cos(math.radians(10 + 160 * u)) * 0.40, 0.70 + math.sin(math.radians(10 + 160 * u)) * 0.46 + 0.10 * abs(v - 0.5) * 2, -0.52 + 0.58 * v), 6, 3, FADED, thick=0.07, vary=0.02, mat="leather")
    for a, b in (((0, 0.72, 0.66), 0.42), ((0, 1.80, 1.36), 0.17)):
        m.push(a, (76 if b > 0.3 else 42, 0, 0)).lathe((0, 0, 0), [(b, 0), (b + 0.025, 0.02), (b, 0.06)], PLUM, sides=12).pop()
    patch(m, (3, 0.72, 0.36), (-1, 0, 0), 0.30, 0.30, FADED, spin=14, every=0.11)
    # ---- the twisted pole goes right through it
    m.log((0, -0.7, -0.22), (0, 3.05, -0.22), 0.062, BRASS, sides=8, bevel=0, wobble=0)
    twist = [Vector((math.cos(k * 0.9) * 0.062, 1.12 + k * 0.075, -0.22 + math.sin(k * 0.9) * 0.062)) for k in range(26)]
    tube(m, twist, [0.022] * 26, CREAM, sides=4)
    m.ball((0, 3.12, -0.22), (0.12, 0.12, 0.12), RUST, detail=2)
    m.pop()
    heap(m, (0.05, 0, -0.62), 1.45, 1.75, 0.80, sides=18)
    heap(m, (0.25, 0, 0.75), 0.85, 0.75, 0.24, sides=12)
    return done(m, 0.7, 0.42)
