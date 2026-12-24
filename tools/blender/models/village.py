"""The small and big things of the village, and the small things that several places share.
The numbers are the same as in tools/world/Village.cs and Kit.cs. (0, 0, 0) is the point on the ground that the code uses."""
import math
from mathutils.kdtree import KDTree
from kit import Model, Vector, mix, rgb

VIEWS, MODELS = {}, []
BARK, BARK2, CUT = "wood", "wood2", mix("hay", "wood2", 0.30)
LEAF_EDGE = mix("tree", "#799e91", 0.30)
IRON = mix("metal", "wood", 0.35)


def model(*views):
    """Puts a function into the list. views: from where the picture is taken."""
    def put(f):
        MODELS.append(f)
        if views:
            VIEWS[f.__name__] = list(views)
        return f
    return put


def family(names, *views):
    """One function that makes several sisters: Name_a, Name_b ... The function gets (model, letter)."""
    def put(f):
        for i, name in enumerate(names):
            def one(name=name, i=i):
                m = Model(name, 11 + 7 * i)
                f(m, name.rsplit("_", 1)[1])
                return m
            one.__name__ = name
            MODELS.append(one)
            if views:
                VIEWS[name] = list(views)
    return put


# -------------------------------------------------------------------- small tools
def done(m, reach=0.7, strength=0.55, ground=0.0, **more):
    """The last step of every model: the painted shadows."""
    return m.occlude(reach=reach, strength=strength, ground=ground, **more)


def painted(m, verts, faces, colors, **more):
    """Like m.add, but every face has its own color. Only for shapes without a bevel."""
    r, o, s = m.stack[-1]
    tree = KDTree(len(faces))
    for i, f in enumerate(faces):
        c = Vector((0, 0, 0))
        for k in f:
            c += Vector(verts[k])
        tree.insert(o + r @ (c / len(f) * s), i)
    tree.balance()
    more = {"vary": 0.03, **more}
    return m.add(verts, faces, colors[0], tone=lambda p, n: colors[tree.find(p)[1]], bevel=0, **more)


def plate(m, pts, z0, z1, color, **more):
    """A flat shape in the x-y plane with a thickness."""
    n = len(pts)
    verts = [(x, y, z0) for x, y in pts] + [(x, y, z1) for x, y in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return m.add(verts, faces, color, **more)


def arc_stone(m, a0, a1, r0, r1, y0, y1, color, bevel=0.05, crooked=0.02, **more):
    """One stone of a ring. Angles in degrees around y, 0 is x."""
    v = []
    for y in (y0, y1):
        for a, r in ((a0, r0), (a1, r0), (a1, r1), (a0, r1)):
            a = math.radians(a)
            v.append((math.cos(a) * r + m.r(-crooked, crooked), y + m.r(-crooked, crooked), math.sin(a) * r + m.r(-crooked, crooked)))
    return m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], color, bevel=bevel, **{"vary": 0.10, **more})


def ring(m, r0, r1, y0, y1, count, color, turn=0.0, gap=1.2, **more):
    cuts = [0.0]
    for _ in range(count):
        cuts.append(cuts[-1] + m.r(0.8, 1.25))
    for a, b in zip(cuts, cuts[1:]):
        arc_stone(m, turn + a / cuts[-1] * 360 + gap, turn + b / cuts[-1] * 360 - gap, r0, r1 + m.r(-0.03, 0.03), y0, y1, color, **more)


def wheel(m, at, r, rot=(0, 0, 0), thick=0.15, spokes=5, color=BARK2, broken=()):
    """A cart wheel. Its axle is the local z. broken: numbers of the spokes that are gone."""
    m.push(at, rot)
    n, inner, v, f, c = 10, r * 0.74, [], [], []
    edge = mix(color, (0.86, 0.8, 1.0), 0.25)
    for k in range(n):
        a = k * 2 * math.pi / n
        w = 1 + m.r(-0.02, 0.02)
        for rad, z in ((inner, -thick / 2), (r * w, -thick / 2), (r * w, thick / 2), (inner, thick / 2)):
            v.append((math.cos(a) * rad, math.sin(a) * rad, z))
    for k in range(n):
        a, b = k * 4, (k + 1) % n * 4
        for i, col in ((0, color), (1, edge), (2, color), (3, "shadow")):
            f.append((a + i, a + (i + 1) % 4, b + (i + 1) % 4, b + i))
            c.append(col)
    painted(m, v, f, c)
    for i in range(spokes):
        if i in broken:
            continue
        a = i * 360 / spokes + 11
        m.push((0, 0, 0), (0, 0, a)).box((0, r * 0.45, 0), (0.12, r * 0.72, thick * 0.55), color, bevel=0, crooked=0.01).pop()
    m.lathe((0, 0, -thick * 0.75), [(r * 0.24, 0), (r * 0.27, thick * 0.4), (r * 0.27, thick * 1.1), (r * 0.2, thick * 1.5)], IRON, sides=7, rot=(90, 0, 0))
    return m.pop()


def cut_end(m, at, r, rot=(0, 0, 0)):
    """The rings of a tree on a cut: painted, two flat discs in front of the end. It looks along the local -z."""
    m.push(at, rot)
    for k, (part, col) in enumerate(((0.62, mix(CUT, "wood2", 0.35)), (0.44, CUT), (0.16, mix(CUT, "wood", 0.5)))):
        a0 = m.r(0, 6)
        pts = [(math.cos(a0 + i * math.pi / 3.5) * r * part * m.r(0.93, 1.07), math.sin(a0 + i * math.pi / 3.5) * r * part * m.r(0.93, 1.07)) for i in range(7)]
        m.add([(x, y, -0.006 - 0.006 * k) for x, y in pts] + [(0, 0, 0.004)], [tuple(range(7))] + [(i, (i + 1) % 7, 7) for i in range(7)], col, vary=0.02)
    return m.pop()


def root(m, angle, r0, r1, h, w, color=BARK):
    """One root: high at the trunk, runs out flat on the ground. angle in radians."""
    c, s = math.cos(angle), math.sin(angle)
    p = lambda r, side, y: (c * r - s * side, y, s * r + c * side)
    bend = m.r(-0.25, 0.25) * w
    mid = (r0 + r1) / 2
    v = [p(r0 * 0.7, -w, -0.1), p(r0 * 0.7, w, -0.1), p(r0 * 0.7, 0, h), p(mid, -w * 0.7 + bend, -0.1), p(mid, w * 0.7 + bend, -0.1), p(mid, bend, h * 0.36), p(r1, bend * 2, -0.08), p(r1 * 0.97, bend * 2, 0.03)]
    return m.add(v, [(0, 1, 2), (0, 2, 5, 3), (1, 4, 5, 2), (3, 5, 7, 6), (4, 6, 7, 5), (0, 3, 6, 4, 1)], color, vary=0.10, facevary=0.05, mat="bark")


def turf(m, pts, y, hang=0.20, thick=0.055, color="grass"):
    """Grass and moss on top of a stone. Its edge hangs down in one of three ways, so no two stones wear the same cap. pts: (x, z) around it."""
    rim, kind, begin = [], m.rnd.randrange(3), m.r(0, 9)
    for (x0, z0), (x1, z1) in zip(pts, pts[1:] + pts[:1]):
        long, t = math.hypot(x1 - x0, z1 - z0), 0.0
        while t < 1:
            rim.append((x0 + (x1 - x0) * t, z0 + (z1 - z0) * t))
            t += m.r(0.09, 0.30) / max(long, 0.01)
            if t > 1 - 0.08 / max(long, 0.01):
                break
    cx, cz, n = sum(p[0] for p in rim) / len(rim), sum(p[1] for p in rim) / len(rim), len(rim)
    v, f, c = [], [], []
    top, side = color, mix(color, "tree", 0.45)
    for i, (x, z) in enumerate(rim):
        d = math.hypot(x - cx, z - cz) or 1
        ox, oz = (x - cx) / d, (z - cz) / d
        way = begin + (x - z) * 2.6 + (x + z) * 1.1
        if kind == 0:  # a few long beards, almost nothing between them
            low = hang * (0.16 + 1.25 * max(0.0, math.sin(way * 1.4)) ** 3) * m.r(0.8, 1.15)
        elif kind == 1:  # short and ragged
            low = hang * m.r(0.12, 0.62)
        else:  # soft lobes
            low = hang * (0.30 + 0.45 * (0.5 + 0.5 * math.sin(way))) * m.r(0.9, 1.1)
        v += [(x - ox * 0.05, y + thick, z - oz * 0.05), (x + ox * 0.045, y + thick * 0.55, z + oz * 0.045), (x + ox * 0.055, y - low, z + oz * 0.055)]
    for i in range(n):
        a, b = i * 3, (i + 1) % n * 3
        f += [(a, b, b + 1, a + 1), (a + 1, b + 1, b + 2, a + 2)]
        c += [mix(top, "#8da39b", 0.25), side]
    f.append(tuple(i * 3 for i in range(n)))
    c.append(top)
    f.append(tuple(i * 3 + 2 for i in range(n)))
    c.append("shadow")
    return painted(m, v, f, c, vary=0.02, facevary=0.05)


def tuft(m, at, size=0.3, blades=5, color="grass"):
    """Some thick blades in a corner."""
    m.push(at)
    for i in range(blades):
        a = i * 2.4 + m.r(0, 1)
        d, h, w = m.r(0.1, 0.4) * size, size * m.r(0.6, 1.1), size * 0.17
        x, z, lx, lz = math.cos(a) * d, math.sin(a) * d, math.cos(a) * size * 0.45, math.sin(a) * size * 0.45
        sx, sz = -math.sin(a) * w, math.cos(a) * w
        m.add([(x - sx, -0.02, z - sz), (x + sx, -0.02, z + sz), (x + math.cos(a) * w * 0.9, -0.02, z + math.sin(a) * w * 0.9), (x + lx, h, z + lz)], [(0, 1, 2), (0, 1, 3), (1, 2, 3), (2, 0, 3)], color, vary=0.12)
    return m.pop()


def straws(m, places, size=0.5, color=None):
    """Thick straws that stick out of hay. places: (point, turn): the straws grow along the turned y."""
    for at, rot in places:
        m.push(at, rot)
        tuft(m, (0, 0, 0), size * m.r(0.8, 1.2), 5, color or mix("hay", "stone2", m.r(0.05, 0.4)))
        m.pop()


def skirt(m, y, h, r, n, twist, top_r, color="tree", edge=LEAF_EDGE, lean=(0, 0), thick=0.05, ragged=0.07):
    """One layer of a pine: a bell with drooping points and a thick light edge."""
    v, f, c = [], [], []
    cx, cz = lean
    mid = [r * m.r(0.52, 0.60) for _ in range(n)]
    tip = [r * m.r(1 - ragged, 1 + ragged) for _ in range(n)]
    drop = [m.r(-0.10, 0.02) * h for _ in range(n)]
    for i in range(n):
        a = twist + i * 2 * math.pi / n
        v.append((cx + math.cos(a) * top_r, y + h, cz + math.sin(a) * top_r))
    for t, name in ((0.44, "mid"), (0.0, "rim"), (0.0, "low")):
        for k in range(2 * n):
            i, valley = k // 2, k % 2
            a = twist + k * math.pi / n
            if name == "mid":
                rad, yy = (mid[i] if not valley else (mid[i] + mid[(i + 1) % n]) / 2 * 0.90), y + h * t
            else:
                rad = tip[i] if not valley else (tip[i] + tip[(i + 1) % n]) / 2 * 0.80
                yy = y + drop[i] if not valley else y + h * 0.11
                if name == "low":
                    rad, yy = rad * 0.965, yy - thick
            v.append((cx * (0.6 + 0.4 * t) + math.cos(a) * rad, yy, cz * (0.6 + 0.4 * t) + math.sin(a) * rad))
    v.append((cx * 0.6, y + h * 0.20, cz * 0.6))
    v.append((cx, y + h + top_r * 0.8 + 0.001, cz))
    M, R, L, U, T = n, 3 * n, 5 * n, 7 * n, 7 * n + 1
    dark = mix(color, "tree2", 0.7)
    for i in range(n):
        j = (i + 1) % n
        k0, k1, k2 = 2 * i, 2 * i + 1, (2 * i + 2) % (2 * n)
        shade = mix(color, edge, m.r(0, 0.16))
        f += [(i, M + k0, M + k1), (i, M + k1, j), (j, M + k1, M + k2), (i, j, T)]
        c += [shade, dark if top_r > 0.02 else shade, shade, dark]
        for a, b in ((k0, k1), (k1, k2)):
            f += [(M + a, R + a, R + b, M + b), (R + a, L + a, L + b, R + b), (L + a, U, L + b)]
            c += [shade, edge, mix("tree2", "shadow", 0.35)]
    return painted(m, v, f, c, vary=0.03, facevary=0.05)


def cabbage(m, at, r, seedling=False):
    m.push(at, (m.r(-12, 12), m.r(0, 360), m.r(-12, 12)))
    m.ball((0, r * 0.62, 0), (r * 0.62, r * 0.60, r * 0.62), mix("grass", "#cfe6c8", 0.10), detail=1, smooth=True)
    for i in range(9):
        inner = i > 4
        a = i * 90 + 30 if inner else i * 72 + m.r(-14, 14)
        m.push((0, r * 0.22 if inner else 0, 0), (-16 if inner else 0, a, 0), 0.78 if inner else 1.0)
        v = [(-0.10 * r, 0.05 * r, 0.25 * r), (0.10 * r, 0.05 * r, 0.25 * r), (0.62 * r, 0.42 * r, 0.80 * r), (-0.62 * r, 0.42 * r, 0.80 * r), (0.0, 0.98 * r, 1.04 * r), (0, 0.30 * r, 0.92 * r)]
        m.add(v, [(0, 1, 5), (1, 2, 5), (0, 5, 3), (5, 2, 4), (3, 5, 4), (0, 3, 1), (1, 3, 2), (3, 4, 2)], mix("grass", "#cfe6c8", 0.16 + 0.05 * (i % 2)) if inner else "grass" if i % 2 else mix("grass", "grass2", 0.6), vary=0.06)
        m.pop()
    return m.pop()


def rabbit(m, at, s, color, rot=(0, 0, 0), detail=1, patch=None):
    """The toy of the village: everybody up here had one."""
    m.push(at, rot, s)
    m.ball((0, 0.30, 0), (0.20, 0.28, 0.17), color, detail=detail, vary=0.02)
    m.ball((0, 0.68, 0.0), (0.22, 0.21, 0.20), color, detail=detail, vary=0.02)
    for sx in (-1, 1):
        m.ball((sx * 0.25, 0.63, 0.02), (0.055, 0.27, 0.095), color, rot=(0, 0, sx * (15 if sx > 0 else 24)), detail=1, vary=0.02)
        m.ball((sx * 0.21, 0.34, -0.03), (0.06, 0.15, 0.06), color, rot=(0, 0, sx * 28), detail=1, vary=0.02)
        m.ball((sx * 0.10, 0.05, -0.05), (0.085, 0.07, 0.13), color, detail=1, vary=0.02)
        m.ball((sx * 0.085, 0.70, -0.185), (0.032, 0.036, 0.02), "shadow", detail=1, vary=0)
    if patch:
        m.box((0.06, 0.32, -0.165), (0.14, 0.13, 0.02), patch, rot=(0, -12, 8), bevel=0)
    return m.pop()


def jug(m, at, r, h, color, neck=0.45, sides=8, lip=0.55, handle=False):
    m.lathe(at, [(r * 0.62, 0), (r, h * 0.38), (r * 0.92, h * 0.62), (r * neck, h * 0.84), (r * lip, h), (r * lip * 0.7, h * 0.985), (0, h * 0.9)], color, sides=sides, wobble=0.02, vary=0.05, smooth=False)
    if handle:
        x, y, z = at
        m.box((x + r * 0.95, y + h * 0.75, z), (r * 0.5, h * 0.09, 0.05), color, bevel=0).box((x + r * 1.15, y + h * 0.6, z), (0.05, h * 0.3, 0.05), color, bevel=0)
    return m


# -------------------------------------------------------------------- the first corner
@model((14, 9), (-38, 14), (196, 12))
def Stone_Gate():
    """Once every traveller came through here. The left half still stands, the right half lies where it fell."""
    m = Model("Stone_Gate", 4)
    def pillar(x, top, broken=False):
        y, i = -3.0, 0
        while y < top - 0.05:
            h = 3.0 if y < 0 else min(m.r(0.82, 1.12), top - y)
            if top - y - h < 0.35:
                h = top - y
            foot = 0.0 <= y < 0.5
            w, d = 2.1 + (0.18 if foot else 0), 1.9 + (0.18 if foot else 0)
            if y < 0:
                m.box((x, y + h / 2, 0.95), (2.1, h, 1.9), "stone", bevel=0.05)
            elif i % 2:
                k = m.r(-0.35, 0.35)
                m.box((x - 0.5 - 0.02 + k / 2, y + h / 2, 0.95), (w / 2 + k - 0.03, h - 0.03, d + m.r(-0.03, 0.05)), "stone", bevel=0.09, crooked=0.03, vary=0.09)
                m.box((x + 0.5 + 0.02 + k / 2, y + h / 2, 0.95), (w / 2 - k - 0.03, h - 0.03 - (0.25 if broken and top - y - h < 0.4 else 0), d + m.r(-0.03, 0.05)), "stone", bevel=0.09, crooked=0.03, vary=0.09)
            else:
                m.box((x + m.r(-0.03, 0.03), y + h / 2, 0.95), (w, h - 0.03, d), "stone2" if foot else "stone", rot=(0, m.r(-2, 2), 0), bevel=0.10, crooked=0.03, vary=0.09)
            y += h
            i += 1
    pillar(-7.25, 7.90)
    # the start of the arch: wedges that still hold each other
    m.box((-7.2, 6.42, 0.95), (2.45, 0.30, 2.25), "stone2", bevel=0.07, crooked=0.03)
    m.push((-5.5, 7.2, 0.95), (0, 0, -3))
    for x0, x1, t0, t1, low, high in ((-1.35, -0.36, -1.5, -0.46, -0.72, 0.74), (-0.33, 0.74, -0.42, 0.78, -0.66, 0.76), (0.77, 1.62, 0.82, 1.92, -0.58, 0.70)):
        d = 1.05 + m.r(-0.03, 0.05)
        v = [(x0, low, -d), (x1, low + 0.05, -d), (x1, low + 0.05, d), (x0, low, d), (t0, high, -d), (t1, high + m.r(-0.05, 0.08), -d), (t1, high + 0.04, d), (t0, high, d)]
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2", bevel=0.09, vary=0.08)
    m.pop()
    m.box((-7.25, 8.08, 0.95), (2.75, 0.42, 2.5), "stone2", rot=(1, 2, 1.5), bevel=0.10, crooked=0.04)
    turf(m, [(-8.5, -0.2), (-7.2, -0.28), (-6.4, 0.3), (-6.7, 1.5), (-7.4, 2.1), (-8.55, 1.9)], 8.30, hang=0.34)
    # the ring where the lantern hung, and somebody who counted the evenings without a bus
    m.box((-6.55, 5.45, -0.10), (0.20, 0.42, 0.10), IRON, bevel=0.03).log((-6.55, 5.5, -0.12), (-6.55, 5.42, -0.62), 0.05, IRON, sides=5)
    m.lathe((-6.55, 5.30, -0.56), [(0.10, -0.03), (0.16, 0), (0.10, 0.03)], IRON, sides=8, rot=(0, 0, 90))
    for k in range(9):
        x = -7.95 + k * 0.13 + (0.12 if k > 4 else 0)
        if k == 4:
            m.box((-7.75, 1.66, -0.075), (0.62, 0.055, 0.05), "shadow", rot=(0, 0, 24), bevel=0, crooked=0)
        else:
            m.box((x, 1.66 + m.r(-0.03, 0.03), -0.07), (0.05, 0.42, 0.05), "shadow", rot=(0, 0, m.r(-7, 7)), bevel=0, crooked=0.004)
    # the old wall beside it, its top is no straight line any more
    m.masonry(-15.5, -8.36, -0.6, 2.05, 0.32, 1.68, "stone", row=0.88, bevel=0.09)
    x = -15.5
    while x < -8.5:
        w = min(m.r(0.9, 1.5), -8.38 - x)
        if w < 0.35:
            break
        m.box((x + w / 2, 2.34 + m.r(-0.05, 0.05), 1.0), (w - 0.03, 0.50, 1.55), "stone2", rot=(m.r(-2, 2), m.r(-3, 3), m.r(-2, 2)), bevel=0.09, crooked=0.04, vary=0.09)
        x += w
    turf(m, [(-15.5, 0.25), (-13.9, 0.22), (-12.8, 0.35), (-12.6, 1.5), (-14.2, 1.78), (-15.5, 1.7)], 2.56, hang=0.38)
    turf(m, [(-9.9, 0.24), (-8.5, 0.24), (-8.5, 0.9), (-9.6, 0.8)], 2.56, hang=0.30)
    m.box((-15.2, -1.8, 1.0), (0.6, 2.4, 1.3), "stone", bevel=0.06)
    tuft(m, (-8.5, 0, -0.25), 0.42), tuft(m, (-11.2, 0, 0.1), 0.36), tuft(m, (-6.2, 0, 0.0), 0.34, 4)
    # ---- the right side: a part of its own, so the first look to the bus stays free between them
    m.part("Stone_Gate_right")
    pillar(7.25, 2.3, True)
    m.push((7.2, 2.75, 0.9), (0, 17, 3)).box((0, 0, 0), (1.6, 0.9, 1.6), "stone2", bevel=0.11, crooked=0.05).pop()
    turf(m, [(7.55, 0.02), (8.3, 0.0), (8.33, 1.2), (7.95, 1.4)], 2.26, hang=0.30)
    for at, rot, (w, h, d), t in (((9.9, 0.6, -1.4), (6, 28, 7), (2.6, 1.4, 2.1), 0.80), ((12.4, 0.5, 1.8), (-8, 71, 5), (1.7, 1.3, 2.0), 0.84)):
        m.push(at, rot).box((0, 0, 0), (w, h, d), "stone2", bevel=0.12, crooked=0.05, taper=t, vary=0.03).pop()
    # little pieces that broke off, always close to the big ones
    for x, z, s in ((11.35, -2.0, 0.42), (11.7, -1.45, 0.26), (8.9, 0.1, 0.34), (9.05, 0.75, 0.22), (12.3, 3.1, 0.30), (6.0, -0.35, 0.24)):
        m.rock((x, s * 0.28, z), (s * 1.2, s * 0.9, s), "stone", rot=(0, m.r(0, 90), 0), points=11)
    tuft(m, (8.45, 0, -0.35), 0.40), tuft(m, (11.0, 0, -0.35), 0.46, 6), tuft(m, (12.9, 0, 0.7), 0.36), tuft(m, (6.1, 0, 2.1), 0.32)
    return done(m, reach=1.1, strength=0.5, ground=0.0)


@model((8, 16), (-40, 20))
def Log_Pile():
    """The winter wood of the village, stacked in the middle of the street, because nobody was left to carry it in."""
    m = Model("Log_Pile", 6)
    m.box((0, 0.64, 0.04), (2.6, 1.6, 0.80), "shadow", bevel=0)
    r = 0.375
    def one(x, y, rad):
        z0, z1 = -0.58 - m.r(0, 0.09), 0.56 + m.r(0, 0.06)
        m.log((x, y, z0), (x + m.r(-0.02, 0.02), y, z1), rad, BARK if m.rnd.random() < 0.55 else BARK2, sides=8, bevel=0.04, cut=CUT, vary=0.12)
        cut_end(m, (x, y, z0), rad)
    for i in range(4):
        one(-1.125 + i * 0.75 + m.r(-0.02, 0.02), 0.125, r + m.r(-0.02, 0.01))
    for i in range(3):
        one(-0.75 + i * 0.75, 0.775, r)
    one(-1.31, 0.62, 0.20), one(-1.30, 1.00, 0.19), one(1.30, 0.66, 0.21), one(1.32, 1.04, 0.18)
    for i, x in enumerate((-1.10, -0.36, 0.40, 1.12)):
        one(x, 1.43 + (0.03 if i % 2 else -0.02), r - 0.01 * i)
    for s in (-1, 1):
        m.log((s * 1.64, -0.35, -0.24), (s * 1.60, 2.02 - 0.12 * s, -0.20), 0.125, BARK2, r1=0.105, sides=7, cut=CUT)
        m.log((s * 1.62, -0.35, 0.30), (s * 1.61, 1.80, 0.28), 0.115, BARK2, sides=6, cut=CUT)
    # the axe still sticks in the top log, a split piece lies in front
    m.push((0.42, 1.86, -0.30), (0, 0, 0))
    m.log((0.0, 0.05, 0.02), (0.30, 0.86, -0.10), 0.055, CUT, sides=6, bevel=0.01)
    m.box((-0.03, 0.02, 0.02), (0.16, 0.42, 0.13), "metal", rot=(0, 0, 72), bevel=0.02, taper=0.6)
    m.pop()
    m.push((-1.95, 0.02, -0.75), (0, 34, 0)).box((0, 0.10, 0), (0.62, 0.22, 0.24), BARK2, bevel=0.04, rot=(8, 0, 0), taper=0.4, edge=CUT).pop()
    tuft(m, (-1.75, -0.05, -0.45), 0.34), tuft(m, (1.80, -0.05, -0.40), 0.30, 4)
    return done(m, reach=0.7, strength=0.55, ground=0.0)


@family(["Pine_a", "Pine_b", "Pine_c"], (20, 10))
def pine(m, kind):
    """Branches to the ground. One metre of size is 4.5 m of tree, as wide as its three cones in the code."""
    n, layers, lean = {"a": (7, 4, (0.05, 0.03)), "b": (8, 4, (-0.10, 0.02)), "c": (7, 5, (0.03, -0.09))}[kind]
    m.log((0, -0.15, 0), (0, 0.9, 0), 0.24, BARK2, r1=0.17, sides=7, bevel=0)
    for i in range(3):
        a = i * 2.1 + 0.4
        m.log((math.cos(a) * 0.12, 0.16, math.sin(a) * 0.12), (math.cos(a) * 0.36, -0.10, math.sin(a) * 0.36), 0.09, BARK2, sides=5, bevel=0)
    top = 4.55
    for i in range(layers):
        t = i / (layers - 1)
        r = 1.20 * (1 - t) + (0.50 if kind != "c" else 0.44) * t
        y = 0.30 + t * (2.95 if kind != "b" else 2.80)
        h = (top - y) if i == layers - 1 else 1.55 - 0.15 * i
        k = t * 1.0
        skirt(m, y, h, r, n if i < layers - 1 else n - 1, i * 0.7 + m.r(0, 0.4), 0.0 if i == layers - 1 else 0.10, lean=(lean[0] * k * 2, lean[1] * k * 2), thick=0.06, color="tree" if i % 2 == 0 else mix("tree", "tree2", 0.35))
    done(m, reach=0.7, strength=0.45, ground=0.0)


@family(["Tall_Pine_a", "Tall_Pine_b", "Tall_Pine_c", "Tall_Pine_d", "Tall_Pine_e"], (20, 6))
def tall_pine(m, kind):
    """13 m high, stretched to 10 to 16 in the code. The bare trunk hides you. Copied about 80 times, so it is very simple.
    a to c are whole, d has two crowns, lightning has struck e."""
    if kind in "de":
        return old_pine(m, kind)
    lean, n = {"a": (0.10, 6), "b": (-0.22, 5), "c": (0.30, 6)}[kind]
    m.log((0, -0.5, 0), (lean, 7.4, 0), 0.60, BARK, r1=0.46, sides=7, bevel=0, bend=0.10 if kind == "b" else -0.06, rings=2, facevary=0.09)
    for i in range(3):
        root(m, i * 2.1 + {"a": 0.2, "b": 1.1, "c": 0.7}[kind] + m.r(-0.2, 0.2), 0.55, m.r(0.9, 1.15), m.r(0.6, 0.9), 0.20, mix(BARK, BARK2, 0.5))
    for i, (y, a, l) in enumerate({"a": ((4.1, 0.5, 0.42), (5.2, 3.3, 0.55)), "b": ((3.6, 2.2, 0.50), (5.6, 5.0, 0.6)), "c": ((4.6, 4.2, 0.62),)}[kind]):
        m.log((math.cos(a) * 0.35, y, math.sin(a) * 0.35), (math.cos(a) * (0.5 + l), y + 0.22, math.sin(a) * (0.5 + l)), 0.13, BARK, r1=0.07, sides=4, bevel=0, cut=CUT)
    for i, (y, h, r) in enumerate(((6.4, 3.0, 2.55), (8.55, 2.8, 2.0), (10.6, 2.75, 1.45))):
        r *= {"a": 1.0, "b": 1.06, "c": 0.92}[kind]
        k = 1 + i * 0.35
        skirt(m, y + m.r(-0.15, 0.15), h, r, n - (1 if i == 2 and n > 5 else 0), i * 0.8 + m.r(0, 0.5), 0.0 if i == 2 else 0.22, lean=(lean * k, m.r(-0.08, 0.08)), thick=0.13, ragged=0.10, color="tree" if (i + ord(kind)) % 2 == 0 else mix("tree", "tree2", 0.6))
    done(m, reach=1.6, strength=0.5, rays=20, ground=0.0)


def old_pine(m, kind):
    c2 = mix(BARK, BARK2, 0.5)
    if kind == "d":  # a fork: the trunk splits above your head
        m.log((0, -0.5, 0), (-0.12, 4.3, 0.05), 0.66, BARK, r1=0.52, sides=7, bevel=0, rings=1, facevary=0.09)
        m.log((-0.12, 4.0, 0.05), (-1.15, 8.6, 0.2), 0.36, BARK, r1=0.24, sides=6, bevel=0, bend=0.12, rings=1, facevary=0.09)
        m.log((-0.08, 3.9, 0.0), (0.95, 8.0, -0.25), 0.34, BARK, r1=0.22, sides=6, bevel=0, bend=-0.12, rings=1, facevary=0.09)
        for (x, z, y, k) in ((-1.15, 0.2, 7.3, 1.0), (0.95, -0.25, 6.6, 0.86)):
            for i, (dy, h, r) in enumerate(((0, 2.4, 1.75), (1.75, 2.2, 1.35), (3.3, 2.1, 0.95))):
                m.push((x, 0, z))
                skirt(m, y + dy * k, h * k, r * k, 6 - (i == 2), i * 0.9 + x, 0.0 if i == 2 else 0.2, lean=(x * 0.10, 0), thick=0.12, ragged=0.10, color="tree" if i % 2 else mix("tree", "grass", 0.18))
                m.pop()
        m.box((0.02, 2.15, -0.56), (0.30, 0.42, 0.10), "shadow", rot=(3, 0, 8), bevel=0.05)  # an old knot hole
    else:  # struck by lightning: a black split, a broken top, one side still green
        m.log((0, -0.5, 0), (0.18, 6.2, 0), 0.62, BARK, r1=0.47, sides=7, bevel=0, rings=2, facevary=0.09)
        for k in range(5):
            a = k * 1.256 + 0.3
            h = m.r(0.5, 1.7)
            m.hull([(0.18 + math.cos(a + s) * 0.44, 6.0, math.sin(a + s) * 0.44) for s in (-0.5, 0.5)] + [(0.18 + math.cos(a) * 0.12, 6.0, math.sin(a) * 0.12), (0.18 + math.cos(a) * 0.40, 6.2 + h, math.sin(a) * 0.40)], CUT if k % 2 else BARK2, bevel=0)
        m.box((0.12, 4.3, -0.50), (0.16, 3.4, 0.10), "shadow", rot=(2, 0, 3), bevel=0.03, taper=0.5)
        for y, a, l in ((3.4, 2.6, 0.9), (4.6, 0.4, 1.3), (5.3, 3.6, 1.1)):
            m.log((math.cos(a) * 0.3, y, math.sin(a) * 0.3), (math.cos(a) * (0.5 + l), y + 0.5, math.sin(a) * (0.5 + l)), 0.15, BARK, r1=0.06, sides=5, bevel=0, cut=CUT)
        m.push((1.15, 0, 0.45))
        skirt(m, 4.9, 1.5, 1.05, 6, 0.4, 0.15, lean=(0.10, 0), thick=0.12, ragged=0.12, color="tree")
        m.pop()
    for i in range(4):
        root(m, i * 1.57 + m.r(-0.3, 0.3), 0.58, m.r(0.8, 1.3), m.r(0.6, 1.0), 0.21, c2)
    done(m, reach=1.6, strength=0.5, rays=20, ground=0.0)


@family(["Fern_a", "Fern_b"], (20, 16))
def fern(m, kind):
    """Low leaves in the shade of the trees. Nobody can hide behind them."""
    n = 7 if kind == "a" else 5
    for i in range(n):
        a, l, up = i * 360 / n + m.r(-14, 14), m.r(0.55, 0.85), m.r(0.30, 0.50)
        m.push((0, 0, 0), (0, a, 0))
        # one leaf: it rises, bends over and ends in a tip. Every piece begins where the last one ends.
        spine = [(0.02, 0.02, 0.03), (up * 0.75, l * 0.32, 0.10), (up, l * 0.62, 0.15), (up * 0.82, l * 0.86, 0.10), (up * 0.52, l, 0.012)]
        tone = mix("tree", "meadow", 0.25 + 0.5 * m.rnd.random())
        for (y0, z0, w0), (y1, z1, w1) in zip(spine, spine[1:]):
            m.hull([(-w0, y0 - w0 * 0.3, z0), (w0, y0 - w0 * 0.3, z0), (0, y0 + 0.012, z0), (-w1, y1 - w1 * 0.3, z1), (w1, y1 - w1 * 0.3, z1), (0, y1 + 0.012, z1)], tone, bevel=0)
        m.pop()
    done(m, reach=0.4, strength=0.5)


@family(["Root_a", "Root_b"], (20, 20))
def big_root(m, kind):
    """It crosses the path like a sleeping snake. 6 cm high: you run over it."""
    last = (-1.5, 0.0, 0.0)
    for i in range(1, 7):
        at = (-1.5 + i * 0.5, 0.055 * math.sin(i * 1.05), 0.22 * math.sin(i * (1.3 if kind == "a" else 0.9)) + m.r(-0.06, 0.06))
        m.log(last, at, 0.10 - 0.010 * (i - 1), BARK, r1=0.09 - 0.010 * (i - 1), sides=6, bevel=0)
        last = at
    m.log((0.0, 0.05, 0.1), (0.55, -0.02, 0.62), 0.06, BARK, r1=0.03, sides=5, bevel=0)
    done(m, reach=0.3, strength=0.5)


@model((20, 30), (-60, 24))
def Pool_Rim():
    """Flat stones around the water that falls from the broken channel. Somebody has put a bucket under it once."""
    m = Model("Pool_Rim", 97)
    n = 12
    for i in range(n):
        if i == 8:
            continue  # here it runs away between the cobbles
        a, s = math.tau * i / n + m.r(-0.08, 0.08), m.r(0.62, 0.86)
        r = 1.50 + m.r(-0.05, 0.10)
        m.push((math.cos(a) * r, 0.05, math.sin(a) * r), (m.r(-5, 5), 90 - math.degrees(a) + m.r(-9, 9), m.r(-5, 5))).box((0, 0, 0), (s, m.r(0.14, 0.24), m.r(0.34, 0.50)), mix("stone", "rock", m.r(0, 0.5)), bevel=0.05, crooked=0.05).pop()
    a = math.tau * 8 / n
    m.box((math.cos(a) * 1.9, 0.02, math.sin(a) * 1.9), (0.42, 0.03, 1.2), mix("shadow", "rock2", 0.4), rot=(0, 90 - math.degrees(a) + 90, 0), bevel=0.01, crooked=0.10)
    m.push((-1.75, 0.02, -0.75), (0, 20, 84)).lathe((0, 0, 0), [(0.16, 0), (0.21, 0.36), (0.19, 0.36), (0.14, 0.04)], BARK2, sides=9).pop()
    for x, z in ((1.75, 0.5), (-1.1, 1.65), (0.6, -1.8)):
        tuft(m, (x, 0, z), 0.26)
    return done(m, 0.5, 0.5)


@family(["Bus_Sign_left", "Bus_Sign_straight", "Bus_Sign_right"], (12, 6), (200, 10))
def bus_sign(m, way):
    """The same small sign in every place of the game: a bus and an arrow, under a roof of its own."""
    k = {"left": -1, "straight": 0, "right": 1}[way]
    m.log((0.02, -0.25, 0.10), (-0.02 + 0.03 * k, 2.42, 0.10), 0.115, BARK2, r1=0.095, sides=7, bevel=0.03, cut=CUT)
    for i in range(3):
        a = i * 2.2 + k
        s = m.r(0.24, 0.34)
        m.rock((math.cos(a) * 0.20, s * 0.22, 0.10 + math.sin(a) * 0.19), (s, s * 0.8, s), "stone", points=10, bevel=0.02)
    m.push((0, 1.95, 0), (0, 0, 2.0 * (1 if k == 0 else -k)))
    # three boards on two battens
    y = -0.44
    for h, dx in ((0.30, 0.03), (0.29, -0.02), (0.27, 0.015)):
        m.box((dx, y + h / 2, 0), (1.16 + m.r(-0.04, 0.03), h - 0.02, 0.09), BARK, bevel=0.03, crooked=0.012, vary=0.10)
        y += h
    m.box((0, -0.01, 0.045), (1.02, 0.78, 0.03), "shadow", bevel=0, crooked=0)
    for sx in (-0.40, 0.40):  # they carry the roof too
        m.box((sx, 0.06, 0.075), (0.13, 0.98, 0.08), BARK2, bevel=0.02)
    # the little roof
    for s in (-1, 1):
        m.box((s * 0.335, 0.555, 0.0), (0.82, 0.12, 0.42), "roof2" if s < 0 else "roof", rot=(0, 0, -s * 20), bevel=0.035, crooked=0.015)
    m.box((0, 0.70, 0.0), (0.20, 0.12, 0.47), "roof2", bevel=0.04)
    if way == "left":  # it was mended once
        m.box((0.43, -0.28, -0.055), (0.24, 0.13, 0.03), BARK2, rot=(0, 0, -18), bevel=0.01)
    m.pop()
    done(m, reach=0.35, strength=0.5, ground=0.0)
    m.part(m.name + "_glass")
    m.push((0, 1.95, 0), (0, 0, 2.0 * (1 if k == 0 else -k)))
    z0, z1 = -0.085, -0.040
    B = 0.155  # the bus: a round roof, posts between dark windows, a heavy belly, two wheels
    plate(m, [(-0.34, B + 0.10), (0.34, B + 0.10), (0.33, B + 0.165), (0.26, B + 0.195), (-0.26, B + 0.195), (-0.33, B + 0.165)], z0, z1, "accent", vary=0, glow=1)
    for x, w in ((-0.315, 0.05), (-0.115, 0.045), (0.085, 0.045), (0.29, 0.10)):
        m.box((x, B + 0.035, (z0 + z1) / 2), (w, 0.15, z1 - z0), "accent", bevel=0, crooked=0, vary=0, glow=1)
    plate(m, [(-0.35, B - 0.13), (0.35, B - 0.13), (0.355, B - 0.02), (0.34, B - 0.02 + 0.005), (-0.34, B - 0.015), (-0.355, B - 0.03)], z0, z1, "accent", vary=0, glow=1)
    for x in (-0.20, 0.20):
        plate(m, [(x + math.cos(a * math.pi / 4) * 0.078, B - 0.155 + math.sin(a * math.pi / 4) * 0.078) for a in range(8)], z0 - 0.012, z1, "accent", vary=0, glow=1)
    # the arrow
    arrow = [(-0.26, 0.045), (-0.26, -0.045), (0.05, -0.045), (0.05, -0.115), (0.26, 0.0), (0.05, 0.115), (0.05, 0.045)]
    if k == 0:
        arrow = [(-y * 1.15, x * 0.44) for x, y in arrow]
    elif k < 0:
        arrow = [(-x, y) for x, y in reversed(arrow)]
    plate(m, [(x, y - 0.245 if k else y - 0.255) for x, y in arrow], z0, z1, "accent", vary=0, glow=1)
    m.pop()


@family(["Flower_Pot_a", "Flower_Pot_b"], (20, 22))
def flower_pot(m, kind):
    clay = mix("plum", "stone", 0.45)
    a = kind == "a"
    m.push((0, 0, 0), (0, 0, 2 if a else -5))
    m.lathe((0, -0.02, 0), [(0.17, 0), (0.235, 0.30), (0.285, 0.31), (0.29, 0.42), (0.235, 0.425), (0.215, 0.36), (0, 0.36)] if a else [(0.20, 0), (0.27, 0.16), (0.25, 0.30), (0.30, 0.36), (0.25, 0.37), (0, 0.31)], clay if a else "stone", sides=9, wobble=0.03, vary=0.04)
    if a:
        for i in range(6):
            q = i * 1.05
            m.ball((math.cos(q) * 0.15, 0.52 + 0.10 * (i % 2), math.sin(q) * 0.15), (0.16, 0.15, 0.16), "grass" if i % 2 else "grass2", detail=1, lumps=0.5, smooth=False, facevary=0.06)
        m.ball((0, 0.68, 0), (0.17, 0.15, 0.17), "grass", detail=1, lumps=0.5, smooth=False, facevary=0.06)
        for x, y, z in ((-0.13, 0.72, -0.12), (0.14, 0.66, -0.17), (0.03, 0.83, -0.03), (0.20, 0.72, 0.08), (-0.20, 0.62, 0.02)):
            m.ball((x, y, z), (0.05, 0.045, 0.05), "crystal", detail=1, smooth=False)
    else:  # nobody waters it
        for i in range(7):
            q = i * 0.9
            top = (math.cos(q) * 0.36, 0.48 + 0.22 * (i % 3) * 0.6, math.sin(q) * 0.36)
            m.log((math.cos(q) * 0.05, 0.28, math.sin(q) * 0.05), (math.cos(q) * 0.20, 0.66 + 0.05 * (i % 3), math.sin(q) * 0.20), 0.028, "grass2", sides=4, bevel=0)
            v0 = Vector((math.cos(q) * 0.20, 0.66 + 0.05 * (i % 3), math.sin(q) * 0.20))
            side = Vector((-math.sin(q), 0, math.cos(q))) * 0.085
            mid = (v0 + Vector(top)) / 2 + Vector((0, 0.05, 0))
            m.add([tuple(v0), tuple(mid + side), tuple(top), tuple(mid - side), tuple(mid - Vector((0, 0.05, 0)))], [(0, 1, 2, 3), (0, 4, 1), (1, 4, 2), (2, 4, 3), (3, 4, 0)], mix("hay", "grass2", 0.35 + 0.3 * (i % 2)), vary=0.08)
        m.box((0.27, 0.20, -0.07), (0.012, 0.22, 0.03), "shadow", rot=(20, 15, 0), bevel=0, crooked=0)
    m.pop()
    done(m, reach=0.35, strength=0.5, ground=0.0)


@family(["Barrel_a", "Barrel_b"], (20, 20))
def barrel(m, kind):
    """0.52 m to each side and 1.34 m high, like its block."""
    n, a = 11, kind == "a"
    m.push((0, 0, 0), (0, 0, 1.0 if a else -1.2))
    prof = [(0.43, 0.0), (0.505, 0.33), (0.53, 0.67), (0.505, 1.0), (0.44, 1.32), (0.375, 1.32), (0.37, 1.24)]
    v, f, c = [], [], []
    own = [mix(BARK2, BARK, m.r(0, 0.75)) for _ in range(n)]
    for rad, y in prof:
        for k in range(n):
            q = k * 2 * math.pi / n
            v.append((math.cos(q) * rad, y + (0.03 * ((k * 7) % 3) if y > 1.2 else 0), math.sin(q) * rad))
    for i in range(len(prof) - 1):
        for k in range(n):
            j = (k + 1) % n
            f.append((i * n + k, i * n + j, (i + 1) * n + j, (i + 1) * n + k))
            c.append(own[k] if i < 4 else mix(own[k], (0.86, 0.8, 1), 0.25))
    f += [tuple(range(n)), tuple(range((len(prof) - 1) * n, len(prof) * n))]
    c += [BARK, "water" if not a else BARK2]
    painted(m, v, f, c)
    for y, r0, r1 in ((0.20, 0.472, 0.50), (0.94, 0.515, 0.497)):
        m.lathe((0, y, 0), [(r0 - 0.04, -0.01), (r0 + 0.028, 0), (r1 + 0.028, 0.14), (r1 - 0.04, 0.15)], IRON if a else "rust", sides=n, vary=0.03)
    if a:  # a lid with a stone, against the wind
        for i, x in enumerate((-0.27, -0.09, 0.10, 0.28)):
            m.box((x, 1.31, 0), (0.17, 0.06, 2 * math.sqrt(0.155 - x * x)), BARK2 if i % 2 else BARK, bevel=0.012, vary=0.08)
        m.rock((0.06, 1.42, -0.04), (0.36, 0.24, 0.30), "stone", points=12, rot=(0, 20, 0))
    else:  # rain water, a ladle in it
        m.log((0.10, 1.16, 0.05), (0.40, 1.62, -0.12), 0.032, CUT, sides=5, bevel=0)
    m.pop()
    done(m, reach=0.5, strength=0.5, ground=0.0)


# The cloth hangs head down in this file: y is metres BELOW the line. The code turns it round, so that the hem moves
# in the wind and the line does not (the wind moves a point more, the further it is above the origin).
def cloth_make(name, kind, seed):
    m = Model(name, seed)
    lilac, plum, teal = mix("cloth", "wall", 0.62), mix("plum", "wall", 0.35), mix("grass2", "wall", 0.30)
    def piece(z0, z1, y0, y1, color, narrow=0.0, fold=0.05, spots=None, nu=4, nv=3):
        def at(u, v):
            z = z0 + (z1 - z0) * u
            mid = (z0 + z1) / 2
            return (math.sin(u * math.pi * 2.2 + seed) * fold * (0.35 + v), y0 + (y1 - y0) * v + 0.03 * math.sin(u * math.pi) * (1 if v == 0 else 0), mid + (z - mid) * (1 - narrow * v))
        m.sheet(at, nu, nv, color, thick=0.035, vary=0.02, facevary=0.04, tone=spots)
    if kind == "a":  # a sheet with two dark borders
        piece(-0.42, 0.42, -0.03, 0.92, lilac, spots=lambda p, n: mix("plum", "wall", 0.45) if p.y > 0.70 else None, nv=4)
    elif kind == "b":  # a shirt, it hangs by its hem and the arms hang down
        piece(-0.27, 0.27, -0.03, 0.62, teal, narrow=-0.12)
        for s in (-1, 1):
            m.box((0.0, 0.60, s * 0.42), (0.05, 0.50, 0.17), teal, rot=(s * -20, 0, 0), bevel=0.02, crooked=0.01)
        m.box((0.03, 0.58, 0), (0.03, 0.10, 0.16), "shadow", bevel=0)
    elif kind == "c":  # a blanket of patches
        colors = [plum, lilac, mix("roof2", "wall", 0.25), mix("hay", "wall", 0.4)]
        piece(-0.40, 0.40, -0.03, 0.72, plum, spots=lambda p, n: colors[(int((p.z + 0.4) / 0.2) * 2 + int((p.y + 0.03) / 0.25) * 3) % 4])
    else:  # two long socks, one of them longer
        for z, tall in ((-0.17, 0.56), (0.15, 0.68)):
            m.box((0, tall / 2 - 0.02, z), (0.055, tall, 0.17), mix("hay", "wall", 0.25), bevel=0.02, crooked=0.01)
            m.box((0, tall - 0.06, z - 0.12), (0.055, 0.15, 0.24), mix("hay", "wall", 0.25), bevel=0.02, crooked=0.01)
            for y in (0.10, 0.22):
                m.box((0, y, z), (0.066, 0.05, 0.18), plum, bevel=0, crooked=0)
    for z in ((-0.30, 0.28) if kind in "ac" else (-0.18, 0.18)):
        m.box((0, -0.02, z), (0.09, 0.16, 0.06), CUT, bevel=0.015, crooked=0.005)
    return m


for _i, _k in enumerate("abcd"):
    _n = f"Cloth_{_k}_wind"
    _f = (lambda n=_n, k=_k, s=21 + _i: cloth_make(n, k, s))
    _f.__name__ = _n
    MODELS.append(_f)
    VIEWS[_n] = [(70, 6)]


@model((80, 4))
def Rope_Line():
    """One metre long (z), hangs through by one metre in the middle. The code stretches both."""
    m = Model("Rope_Line", 1)
    n, v, f = 10, [], []
    for i in range(n + 1):
        t = i / n
        y = -4 * t * (1 - t)
        for dx, dy in ((-0.028, 0), (0, 0.055), (0.028, 0), (0, -0.055)):
            v.append((dx, y + dy, t - 0.5))
    for i in range(n):
        for k in range(4):
            j = (k + 1) % 4
            f.append((i * 4 + k, i * 4 + j, i * 4 + 4 + j, i * 4 + 4 + k))
    f += [(0, 1, 2, 3), tuple(n * 4 + k for k in range(4))]
    return m.add(v, f, BARK2, vary=0)


@model((24, 14), (200, 24))
def Well():
    """The heart of the market. The bucket stands on the rim as if somebody had only turned round for a moment."""
    m = Model("Well", 8)
    ring(m, 0.90, 1.27, -0.12, 0.52, 8, "stone", 4, bevel=0.07)
    ring(m, 0.90, 1.25, 0.54, 1.06, 9, "stone", 27, bevel=0.07)
    ring(m, 0.86, 1.33, 1.08, 1.30, 8, "stone2", 11, bevel=0.06, crooked=0.025)
    m.lathe((0, -0.1, 0), [(1.14, 0), (1.14, 1.14), (0.96, 1.14), (0.96, 0.80)], "shadow", sides=12, vary=0)
    m.lathe((0, 0.84, 0), [(0.97, 0), (0.97, 0.04)], mix("water", "shadow", 0.35), sides=12, vary=0)
    for s in (-1, 1):
        m.log((s * 1.12, 0.9, 0.0), (s * 1.07, 3.12, 0.0), 0.135, BARK2, r1=0.115, sides=6, bevel=0.03)
        m.log((s * 1.08, 2.45, 0.0), (s * 0.62, 2.98, 0.0), 0.075, BARK, sides=5, bevel=0.02)
        for z in (-1, 1):
            m.log((s * 1.08, 2.55, 0.0), (s * 1.08, 3.05, z * 0.70), 0.075, BARK, sides=5, bevel=0.02)
        m.box((s * 1.08, 3.06, 0), (0.16, 0.16, 1.66), BARK, bevel=0.03)
    # the roof: thick boards in two rows on each side, one has slipped
    for s in (-1, 1):
        for row in range(2):
            x = -1.55
            while x < 1.5:
                w = min(m.r(0.55, 0.85), 1.56 - x)
                if w < 0.3:
                    w = 1.56 - x
                slip = 0.14 if s < 0 and row == 0 and -0.3 < x < 0.45 else 0
                u = 0.30 + row * 0.52 + (0.06 if row else 0)
                m.push((x + w / 2, 3.78 - u * 0.60 + (0.05 if row == 0 else 0), s * u * 0.98), (s * 31, 0, m.r(-1.5, 1.5)))
                m.box((0, 0, s * slip), (w - 0.03, 0.10, 0.76), "slate" if m.rnd.random() < 0.8 else "moss", bevel=0.03, crooked=0.015, vary=0.12)  # dark mossy shingles: a bright red roof was the loudest thing on the market
                m.pop()
                x += w
    m.box((0, 3.80, 0), (3.2, 0.17, 0.32), "roof2", rot=(0, 0, 1), bevel=0.05, crooked=0.03)
    # the winch, the rope and the bucket on the rim
    m.log((-1.36, 2.30, 0), (1.42, 2.30, 0), 0.10, BARK2, sides=7, bevel=0.02, cut=CUT)
    m.log((-0.26, 2.30, 0), (0.22, 2.30, 0), 0.15, mix("hay", "wood2", 0.4), sides=8, bevel=0.03)
    m.box((1.42, 2.10, 0), (0.09, 0.48, 0.10), BARK2, bevel=0.02).log((1.40, 1.90, 0), (1.66, 1.90, 0), 0.05, CUT, sides=6, bevel=0.01)
    m.log((0.10, 2.20, -0.12), (0.42, 1.68, -0.86), 0.028, mix("hay", "wood2", 0.4), sides=4, bevel=0)
    m.push((0.46, 1.29, -1.02), (0, 25, 3))
    m.lathe((0, 0, 0), [(0.15, 0), (0.205, 0.32), (0.165, 0.33), (0.13, 0.12), (0, 0.12)], BARK2, sides=8, vary=0.05)
    m.lathe((0, 0.20, 0), [(0.18, 0), (0.205, 0.01), (0.212, 0.06), (0.19, 0.07)], IRON, sides=8, vary=0)
    m.box((0, 0.42, 0), (0.05, 0.05, 0.30), IRON, bevel=0).box((0, 0.36, 0.17), (0.05, 0.13, 0.035), IRON, bevel=0).box((0, 0.36, -0.17), (0.05, 0.13, 0.035), IRON, bevel=0)
    m.pop()
    tuft(m, (-0.95, 0, -1.05), 0.36), tuft(m, (1.30, 0, 0.55), 0.34), tuft(m, (0.2, 0, 1.45), 0.30, 4)
    m.rock((1.32, 0.10, -0.72), (0.42, 0.34, 0.36), "stone", points=11)
    return done(m, reach=0.8, strength=0.5, ground=0.0)


@family(["Stall_a", "Stall_b", "Stall_c", "Stall_d"], (18, 12), (-150, 14))
def stall(m, kind):
    """a: the potter. b: the gardener. c: the toy maker, who made a rabbit for every child and one bus for himself.
    d: the moon stall. A dark red roof with a tin moon. What lies on its counter comes from the market pack by vmatthew
    (tools/world/Kit.cs puts it there)."""
    one, two = {"a": (mix("plum", "roof2", 0.3), mix("wall", "wall2", 0.35)), "b": (mix("grass2", "tree", 0.3), mix("wall", "wall2", 0.35)), "c": (mix("rust", "roof2", 0.35), mix("hay", "wall", 0.75)),
                "d": (mix("plum", "roof2", 0.55), mix("plum", "roof2", 0.25))}[kind]
    # posts and counter
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.log((sx * 1.82, -0.1, sz * 1.32), (sx * 1.78, 2.42 + (0.17 if sz > 0 else 0), sz * 1.30), 0.095, BARK2, sides=6, bevel=0.02)
        m.box((sx * 1.80, 2.44, 0), (0.13, 0.14, 2.86), BARK, rot=(-6, 0, 0), bevel=0.03)
    if True:
        m.box((0, 0.66, -1.25), (2.86, 1.26, 0.56), BARK, bevel=0.0)
        m.planks(-1.5, 1.5, -0.02, 1.22, -1.56, BARK2, 7, thick=0.08)
        m.planks(-1.5, 1.5, -0.02, 1.22, -0.94, BARK2, 6, thick=0.08)
        for s in (-1, 1):
            m.box((s * 1.46, 0.60, -1.25), (0.09, 1.22, 0.62), BARK2, bevel=0.02)
        m.box((0, 0.93, -1.62), (3.02, 0.13, 0.06), BARK, bevel=0.02, rot=(0, 0, 0.6))
        for i, (z, d) in enumerate(((-1.45, 0.38), (-1.06, 0.37))):
            m.box((0, 1.285, z), (3.16, 0.13, d), mix(BARK2, "hay", 0.25), rot=(0, 0, 0.3 * (1 - 2 * i)), bevel=0.035, crooked=0.015)
    # the cloth: stripes, it hangs through between the posts, its front edge is cut in tongues
    stripe = lambda p, n: (one if int((p.x + 2.06) / 0.4584) % 2 else two)
    m.push((0, 2.62, 0), (-6, 0, 0))
    torn = kind == "c"
    def roof(u, v):
        x, z = -2.06 + 4.12 * u, -1.52 + 3.04 * v
        sag = -0.17 * math.sin(math.pi * min(1, max(0, (x + 1.8) / 3.6))) * math.sin(math.pi * v)
        return (x, 0.10 + sag - 0.10 * max(0, abs(x) - 1.8) / 0.26, z)
    m.sheet(roof, 9, 3, one, thick=0.07, tone=stripe, vary=0, facevary=0.05, mat="cloth")
    for i in range(9):
        x0, x1 = -2.06 + 4.1256 * i / 9, -2.06 + 4.1256 * (i + 1) / 9
        tall = 0.40 + m.r(-0.03, 0.03)
        if torn and i in (6, 7):
            tall = 0.14 if i == 6 else 0.24
        w = m.r(-0.03, 0.03)
        pts = [(x0 + 0.004, 0.165), (x0 + 0.02 + w, 0.10 - tall * 0.72), ((x0 + x1) / 2 + w, 0.10 - tall), (x1 - 0.02 + w, 0.10 - tall * 0.72), (x1 - 0.004, 0.165)]
        plate(m, list(reversed(pts)), -1.56, -1.515, one if i % 2 else two, vary=0.02, mat="cloth")
    m.pop()
    top = 1.35
    if kind == "d":
        # a moon of old tin, cut by hand and painted ivory, hangs from the front beam on two threads and turns a little to one side
        m.push((0.0, 1.98, -1.62), (0, 6, -7))
        horn = lambda r, cx, a: (cx + math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r)
        moon = [horn(0.42, 0.0, a) for a in range(50, 311, 20)] + [horn(0.345, 0.19, a) for a in range(292, 67, -25)]
        plate(m, moon, -0.02, 0.02, mix("ivory", "hay", 0.2), vary=0.02, mat="paintmetal")
        for x in (-0.12, 0.10):
            m.log((x, 0.36, 0), (x * 0.9, 0.62, 0.02), 0.012, "shadow", sides=4, bevel=0)
        m.pop()
    elif kind == "a":
        jug(m, (-1.15, top, -1.28), 0.21, 0.46, mix("plum", "stone", 0.4), handle=True)
        jug(m, (-0.72, top, -1.12), 0.16, 0.30, "stone2", neck=0.7, lip=0.8)
        jug(m, (0.05, top, -1.30), 0.25, 0.34, mix("water", "stone", 0.45), neck=0.8, lip=0.9)
        jug(m, (0.52, top, -1.10), 0.14, 0.42, mix("plum", "stone", 0.55), neck=0.4)
        for i in range(3):  # bowls in each other
            m.lathe((1.10, top + i * 0.07, -1.25), [(0.10, 0), (0.22, 0.12), (0.18, 0.12), (0, 0.05)], "stone2" if i % 2 else "stone", sides=9)
        m.push((2.05, 0.10, -1.55), (0, 30, 78))  # one fell down
        jug(m, (0, 0, 0), 0.19, 0.42, mix("plum", "stone", 0.4))
        m.pop()
        for x, z in ((1.72, -1.95), (1.92, -2.02)):
            m.box((x, 0.03, z), (0.17, 0.04, 0.12), mix("plum", "stone", 0.4), rot=(6, m.r(0, 90), 9), bevel=0)
        jug(m, (-1.2, 0, 0.75), 0.34, 0.80, mix("plum", "stone", 0.45), neck=0.55, lip=0.65)
        jug(m, (-0.55, 0, 0.95), 0.26, 0.56, "stone", neck=0.7, lip=0.8)
    elif kind == "b":
        m.push((2.3, 0.5, 1.0), (0, 18, 0))  # the crate that hides you beside the stall
        crate_boards(m, 1.0, BARK2, BARK)
        m.pop()
        for i, x in enumerate((-0.98, 0.0, 1.02)):  # flat boxes, they lean to the buyer
            m.push((x, top + 0.09, -1.28), (-14, m.r(-5, 5), 0))
            m.box((0, 0, 0), (0.80, 0.05, 0.46), BARK, bevel=0)
            for dz in (-0.23, 0.23):
                m.box((0, 0.07, dz), (0.84, 0.18, 0.05), BARK2, bevel=0.015)
            for dx in (-0.40, 0.40):
                m.box((dx, 0.07, 0), (0.05, 0.18, 0.48), BARK2, bevel=0.015)
            if i == 0:
                for k in range(3):
                    cabbage(m, (-0.24 + k * 0.24, 0.06, m.r(-0.05, 0.05)), 0.155)
            elif i == 1:  # roots
                for k in range(6):
                    m.log((-0.28 + k * 0.11, 0.09, -0.16), (-0.30 + k * 0.115, 0.13, 0.12), 0.055, mix("rust", "hay", 0.25), r1=0.015, sides=5, bevel=0)
                    m.ball((-0.29 + k * 0.115, 0.13, -0.19), (0.05, 0.045, 0.07), "grass", detail=1, smooth=False)
            else:
                for k in range(7):
                    m.ball((-0.27 + (k % 4) * 0.18, 0.10, -0.10 + (k // 4) * 0.19), (0.085, 0.08, 0.085), mix("plum", "rust", 0.4), detail=1, smooth=False)
            m.pop()
        for x, y, z, r in ((-1.25, 0.24, 0.70, 0.36), (-0.55, 0.19, 0.98, 0.28), (-1.35, 0.16, 1.28, 0.24)):  # big round ones on the floor
            m.ball((x, y, z), (r, r * 0.74, r), mix("rust", "stone", 0.35), detail=1, smooth=False, shape=lambda p: p * (1 + 0.07 * math.cos(math.atan2(p.z, p.x) * 5)))
            m.log((x, y + r * 0.6, z), (x + 0.05, y + r * 0.98, z + 0.02), 0.04, "grass2", sides=4, bevel=0)
    else:
        soft = [mix("cloth", "wall", 0.45), mix("plum", "wall", 0.45), mix("grass2", "wall", 0.4)]
        rabbit(m, (-1.16, top, -1.24), 0.42, soft[0], (0, 14, 0))
        rabbit(m, (-0.76, top, -1.18), 0.36, soft[1], (0, -10, 0))
        rabbit(m, (-0.42, top + 0.10, -1.26), 0.40, soft[2], (-84, 40, 0))  # fell over
        m.push((0.62, top, -1.27), (0, -14, 0))  # the wooden bus: rust, not orange, because it is no way out
        m.box((0, 0.17, 0), (0.62, 0.17, 0.28), "rust", bevel=0.03).box((0.0, 0.30, 0), (0.58, 0.13, 0.25), "shadow", bevel=0).box((0, 0.395, 0), (0.64, 0.07, 0.30), mix("hay", "rust", 0.35), bevel=0.03)
        for x in (-0.27, -0.10, 0.08, 0.27):
            m.box((x, 0.30, 0), (0.045, 0.14, 0.27), "rust", bevel=0)
        for x in (-0.18, 0.18):
            m.log((x, 0.085, -0.17), (x, 0.085, 0.17), 0.085, BARK, sides=8, bevel=0.01, cut=CUT)
        m.pop()
        m.box((1.22, top + 0.10, -1.22), (0.26, 0.20, 0.26), mix("plum", "wall", 0.3), rot=(0, 20, 0), bevel=0.02).box((1.24, top + 0.29, -1.20), (0.19, 0.17, 0.19), mix("grass2", "wall", 0.3), rot=(0, 48, 0), bevel=0.02)
        # the work bench behind: a block, a half finished rabbit and shavings
        m.log((-0.9, -0.05, 0.75), (-0.9, 0.52, 0.75), 0.34, BARK, sides=8, bevel=0.03, cut=CUT)
        m.ball((-0.92, 0.72, 0.75), (0.15, 0.20, 0.13), CUT, detail=1, smooth=False)
        for i in range(5):
            m.box((-0.9 + math.cos(i * 1.4) * 0.50, 0.03, 0.75 + math.sin(i * 1.4) * 0.45), (0.14, 0.03, 0.06), CUT, rot=(m.r(-10, 10), i * 50, 0), bevel=0)
    done(m, reach=0.7, strength=0.5, ground=0.0)


def crate_boards(m, s, color, frame, open_top=False):
    """A box of boards around its middle, exactly s wide."""
    h = s / 2
    m.box((0, -0.02 if open_top else 0, 0), (s - 0.14, s - (0.18 if open_top else 0.12), s - 0.14), "shadow", bevel=0, crooked=0)
    n = 4
    for k, rot in enumerate(((0, 0, 0), (0, 90, 0), (0, 180, 0), (0, 270, 0))):
        m.push((0, 0, 0), rot)
        for i in range(n):
            y = -h + (i + 0.5) * s / n
            m.box((m.r(-0.012, 0.012), y, -h + 0.055), (s - 0.33, s / n - 0.03, 0.06), color, bevel=0.015, crooked=0.008, vary=0.12)
        for x in (-1, 1):
            m.box((x * (h - 0.085), 0, -h + 0.012), (0.15, s - 0.01, 0.055), frame, bevel=0.018, crooked=0.008, vary=0.06)
        m.pop()
    if not open_top:
        for i in range(n):
            m.box((0, h - 0.02, -h + (i + 0.5) * s / n), (s - 0.02, 0.06, s / n - 0.025), color, bevel=0.015, crooked=0.008, vary=0.12)


# -------------------------------------------------------------------- things to hide behind, and what farmers leave outside
@family(["Crate_a", "Crate_b"], (28, 20))
def crate(m, kind):
    """A cube of one metre around (0, 0.5, 0), the code makes it bigger."""
    m.push((0, 0.5, 0))
    crate_boards(m, 1.0, BARK2 if kind == "a" else mix(BARK2, "hay", 0.18), BARK, open_top=kind == "b")
    if kind == "a":
        for k in (0, 90):
            m.push((0, 0, 0), (0, k, 0)).box((0, 0, -0.485), (0.92, 0.12, 0.05), BARK, rot=(0, 0, 38 if k else -38), bevel=0.015, crooked=0.006).pop()
        m.log((0.18, 0.55, 0.10), (-0.22, 0.55, 0.16), 0.03, IRON, sides=5, bevel=0)
    else:  # a blanket hangs out: somebody had packed already
        c = mix("plum", "wall", 0.35)
        m.ball((-0.05, 0.42, 0.02), (0.36, 0.13, 0.34), c, detail=1, lumps=0.5, smooth=False, facevary=0.05)
        m.sheet(lambda u, v: (-0.30 + 0.42 * u, 0.50 - (0.44 * max(0, v - 0.28)) + 0.015 * math.sin(u * 7), -0.36 - 0.17 * min(1, v * 3.4) - 0.012 * math.sin(u * 9)), 4, 4, c, thick=0.03, tone=lambda p, n: mix("cloth", "wall", 0.6) if p.y < 0.24 else None)
        m.box((0.40, 0.49, 0.0), (0.12, 0.06, 0.9), BARK2, rot=(3, 5, 9), bevel=0.015)
    m.pop()
    done(m, 0.4, 0.38)


@family(["Hay_Bale_a", "Hay_Bale_b"], (25, 18))
def hay_bale(m, kind):
    """One metre, stands on the ground, the code makes it 0.8 to 1.6 m."""
    a = kind == "a"
    hay = mix("hay", "wall2", 0.18)
    m.push((0, 0.5, 0))
    pts = []
    for x in (-1, 1):
        for y in (-1, 1):
            for z in (-1, 1):
                for k in range(3):
                    p = [x * 0.5, y * 0.5, z * 0.5]
                    p[k] *= 0.76
                    pts.append([c * m.r(0.95, 1.02) for c in p])
    m.hull(pts, hay, bevel=0.035, edge=mix(hay, "#e8d6e6", 0.35), vary=0.02)
    for x in (-0.23, 0.25):
        for y in (-0.495, 0.505):
            m.box((x, y, 0), (0.075, 0.05, 0.86), BARK2, bevel=0.012, rot=(0, m.r(-3, 3), 0))
        for z in (-0.505, 0.505):
            m.box((x, 0, z), (0.075, 0.88, 0.05), BARK2, bevel=0.012, rot=(0, 0, m.r(-3, 3)))
        m.box((x, 0.50, -0.49), (0.13, 0.10, 0.10), BARK, bevel=0.02)
    # the layers it was pressed from, and one corner that comes loose
    for z in (-1, 1):
        for i, y in enumerate((-0.28, -0.06, 0.20)):
            x0, x1 = -0.44 + m.r(0, 0.25), 0.44 - m.r(0, 0.25)
            m.box(((x0 + x1) / 2, y + m.r(-0.03, 0.03), z * 0.492), (x1 - x0, 0.045, 0.03), mix(hay, "wall2", 0.45), rot=(0, 0, m.r(-3, 3)), bevel=0.01, crooked=0.008)
    if not a:
        m.ball((0.40, -0.42, -0.36), (0.24, 0.12, 0.22), hay, detail=2, lumps=0.35, smooth=True, facevary=0.05)
        m.ball((-0.12, 0.50, 0.20), (0.26, 0.09, 0.20), hay, detail=2, lumps=0.35, smooth=True, facevary=0.05)
    m.pop()
    done(m, 0.4, 0.45)


@model((14, 12), (-60, 16))
def Hay_Barn():
    """Around the middle of its block: 4.6 x 4.12 x 2.8 m. Its roof is level, because the way to the roofs goes over it."""
    m = Model("Hay_Barn", 12)
    lo = -2.06
    m.box((0, -0.1, 0), (4.36, 3.96, 2.56), "shadow", bevel=0)
    for rot, w, d, n in ((0, 4.6, 1.40, 9), (180, 4.6, 1.40, 8), (90, 2.8, 2.30, 6), (-90, 2.8, 2.30, 6)):
        m.push((0, 0, 0), (0, rot, 0))
        if rot == 0:  # boards leave the door and the hatch free
            m.planks(-2.3, -1.52, lo - 0.6, 1.94, -d + 0.05, BARK2, 2, thick=0.10)
            m.planks(1.52, 2.3, lo - 0.6, 1.94, -d + 0.05, BARK2, 2, thick=0.10)
            m.planks(-1.50, -0.72, 0.52, 1.94, -d + 0.05, BARK2, 2, thick=0.10)
            m.planks(0.72, 1.50, 0.52, 1.94, -d + 0.05, BARK2, 2, thick=0.10)
        else:
            m.planks(-w / 2, w / 2, lo - 0.6, 1.94, -d + 0.05, BARK2, n, thick=0.10)
            m.box((0, 0.35, -d + 0.02), (w - 0.1, 0.18, 0.09), BARK, bevel=0.03, rot=(0, 0, m.r(-1, 1)))
        m.pop()
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((sx * 2.24, -0.35, sz * 1.34), (0.26, 4.5, 0.26), BARK, bevel=0.05)
    # two doors with their cross, one stands open a hand wide
    for s in (-1, 1):
        m.push((s * 1.46, -0.80, -1.45), (0, 0 if s < 0 else -9, 0)).push((-s * 0.72, 0, 0))
        m.planks(-0.70, 0.70, -1.28, 1.26, 0, mix(BARK2, "roof", 0.35), 4, thick=0.09)
        for y in (-1.08, 1.05):
            m.box((0, y, -0.06), (1.40, 0.17, 0.07), BARK, bevel=0.02)
        m.box((0, -0.01, -0.06), (0.16, 2.35, 0.06), BARK, rot=(0, 0, s * 29), bevel=0.02)
        m.box((-s * 0.52, 0.05, -0.12), (0.07, 0.30, 0.06), IRON, bevel=0.015)
        m.pop().pop()
    m.box((0, 0.56, -1.44), (3.2, 0.24, 0.22), BARK, bevel=0.05)
    # the hatch above, hay looks out of it
    m.box((0, 1.24, -1.36), (1.40, 1.30, 0.06), "shadow", bevel=0)
    for x in (-0.72, 0.72):
        m.box((x, 1.26, -1.42), (0.16, 1.36, 0.20), BARK, bevel=0.03)
    for x, y, r in ((-0.40, 0.86, 0.30), (0.05, 0.80, 0.36), (0.44, 0.88, 0.27)):
        m.ball((x, y, -1.40), (r, r * 0.66, 0.26), mix("hay", "wall2", 0.18), detail=2, lumps=0.3, smooth=True, facevary=0.05)
    straws(m, [((-0.30, 0.56, -1.62), (-150, 0, 6)), ((0.10, 0.46, -1.64), (-155, 0, 0)), ((0.42, 0.60, -1.62), (-150, 0, -6))], 0.30, mix("hay", "stone2", 0.3))
    for x, y, w, h in ((-0.30, 0.62, 0.17, 0.22), (0.10, 0.54, 0.20, 0.30), (0.42, 0.66, 0.14, 0.17)):
        m.ball((x, y, -1.60), (w, h, 0.09), mix("hay", "wall2", 0.10), detail=2, lumps=0.3, smooth=True, facevary=0.05)
    m.log((0, 1.86, -1.2), (0, 1.90, -2.05), 0.10, BARK, sides=6, cut=CUT)  # the arm that lifts the bales
    m.log((0, 1.86, -1.92), (0, 1.25, -1.92), 0.03, mix("hay", "wood2", 0.4), sides=4, bevel=0)
    m.box((0, 1.18, -1.92), (0.16, 0.08, 0.05), IRON, bevel=0.02).box((0.06, 1.24, -1.92), (0.05, 0.16, 0.05), IRON, bevel=0.01)
    # the roof: level boards, thick at the edge
    for i in range(6):
        x = -2.55 + (i + 0.5) * 5.1 / 6
        m.box((x, 2.04, m.r(-0.03, 0.03)), (5.1 / 6 - 0.03, 0.13, 3.36), "roof" if i % 3 else "roof2", bevel=0.035, crooked=0.012, vary=0.12)
    for z in (-1.66, 1.66):
        m.box((0, 1.95, z), (5.16, 0.24, 0.12), "roof2", bevel=0.04, crooked=0.02)
    for x in (-2.56, 2.56):
        m.box((x, 1.95, 0), (0.12, 0.22, 3.36), "roof2", bevel=0.04, crooked=0.02)
    return done(m, 0.9, 0.5, ground=-1.56)


@model((25, 16), (205, 16))
def Cart():
    """A hand cart, half packed: somebody wanted to take all of this to the bus."""
    m = Model("Cart", 14)
    m.box((0, 0.56, 0), (2.16, 0.12, 1.22), BARK, bevel=0.02)
    for s in (-1, 1):
        m.planks(-1.10, 1.10, 0.52, 1.28, s * 0.61, BARK2, 2, thick=0.09, upright=False)
        for x in (-0.95, 0.0, 0.95):
            m.box((x, 0.92, s * 0.675), (0.11, 0.84, 0.07), BARK, bevel=0.02)
        m.push((s * 1.06, 0, 0), (0, 90, 0)).planks(-0.58, 0.58, 0.52, 1.24 + 0.05 * s, 0, BARK2, 2, thick=0.09, upright=False).pop()
    m.box((0, 0.78, 0), (2.0, 0.6, 1.12), "shadow", bevel=0)
    wheel(m, (0.3, 0.55, -0.78), 0.57), wheel(m, (0.3, 0.55, 0.78), 0.57, rot=(0, 180, 0), broken=(2,))
    m.log((0.3, 0.55, -0.8), (0.3, 0.55, 0.8), 0.07, BARK, sides=6, bevel=0)
    for s in (-1, 1):
        m.log((-0.85, 0.62, s * 0.42), (-2.62, 0.96, s * 0.34), 0.065, BARK2, sides=6, bevel=0.015, cut=CUT)
    m.log((-2.50, 0.94, -0.44), (-2.50, 0.94, 0.44), 0.05, CUT, sides=6, bevel=0.01)
    m.log((-0.95, 0.60, 0.0), (-1.0, 0.03, 0.0), 0.07, BARK, sides=6, bevel=0.01)
    # the luggage
    c = mix("plum", "wall", 0.25)
    m.box((-0.52, 1.24, -0.10), (0.78, 0.44, 0.54), c, rot=(0, 9, 2), bevel=0.05).box((-0.52, 1.24, -0.385), (0.15, 0.16, 0.05), IRON, rot=(0, 9, 2), bevel=0.02)
    for x in (-0.76, -0.28):
        m.box((x, 1.25, -0.10), (0.09, 0.47, 0.58), BARK, rot=(0, 9, 2), bevel=0.02)
    m.ball((0.46, 1.22, 0.06), (0.52, 0.30, 0.46), mix("hay", "wall", 0.4), detail=2, lumps=0.35, smooth=False, facevary=0.04)
    m.log((0.46, 1.36, 0.06), (0.52, 1.66, 0.08), 0.08, mix("hay", "wall", 0.4), r1=0.13, sides=7, bevel=0.02)
    m.lathe((0.47, 1.45, 0.065), [(0.11, 0), (0.125, 0.03), (0.11, 0.06)], BARK2, sides=7)
    return done(m, 0.7, 0.5)


@model((20, 14), (-60, 18))
def Hay_Wagon():
    """Two metres of hay on wheels: just high enough to hide behind. The hay is 3 x 1.8 x 1.6 m, from 0.5 to 2.3 m."""
    m = Model("Hay_Wagon", 16)
    hay = mix("hay", "wall2", 0.18)
    m.box((0, 0.60, 0), (3.36, 0.16, 1.74), BARK, bevel=0.03)
    for s in (-1, 1):
        m.box((0, 0.72, s * 0.86), (3.44, 0.17, 0.12), BARK2, bevel=0.03, rot=(0, 0, s * 0.8))
        for x in (-1.46, -0.5, 0.52, 1.48):
            m.log((x, 0.55, s * 0.84), (x + 0.03, 1.58, s * 0.97), 0.065, BARK2, sides=6, bevel=0.015, cut=CUT)
        m.box((0, 1.36, s * 0.96), (3.30, 0.13, 0.08), BARK2, bevel=0.03, rot=(0, 0, -s * 1.2))
        m.box((s * 1.0, 0.55, 0), (0.16, 0.16, 1.8), BARK, bevel=0.02)
    core = lambda p: Vector((p.x, p.y, p.z)) / max(abs(p.x), abs(p.y) * 0.9, abs(p.z)) ** 0.62
    m.ball((0, 1.38, 0), (1.42, 0.80, 0.74), hay, detail=3, lumps=0.10, shape=core, smooth=True, facevary=0.03)
    for x, y, z, r, h in ((-0.95, 1.98, -0.12, 0.62, 0.36), (0.05, 2.10, 0.10, 0.80, 0.40), (0.98, 1.95, -0.05, 0.58, 0.34), (-0.6, 1.45, -0.74, 0.50, 0.40), (0.55, 1.52, -0.72, 0.60, 0.44), (-0.2, 1.50, 0.76, 0.66, 0.42), (1.0, 1.42, 0.72, 0.44, 0.36)):
        m.ball((x, y, z), (r, h, r if abs(z) < 0.5 else 0.26), mix(hay, "hay", m.r(0, 1)), detail=2, lumps=0.3, smooth=True, facevary=0.05, rot=(0, m.r(0, 90) if abs(z) < 0.5 else 0, 0))
    straws(m, [((-1.38, 1.60, -0.30), (-20, 0, 118)), ((1.36, 1.62, 0.20), (20, 0, -118)), ((-0.75, 1.30, -0.96), (-118, 0, 10)), ((0.75, 1.36, -0.96), (-122, 0, -10)), ((-0.10, 1.40, 0.98), (120, 0, 0))], 0.36, mix("hay", "stone2", 0.3))
    # the fork is still in it
    m.log((0.72, 2.05, -0.15), (1.20, 3.05, -0.42), 0.045, CUT, sides=6, bevel=0.01)
    for sx in (-1, 1):
        for sz in (-1, 1):
            wheel(m, (sx, 0.56, sz * 1.0), 0.58, rot=(0, 0 if sz < 0 else 180, 0), broken=(1,) if sx > 0 and sz > 0 else ())
    m.log((1.60, 0.58, 0), (3.45, 0.10, 0.06), 0.075, BARK2, sides=6, bevel=0.02, cut=CUT)
    m.box((3.25, 0.17, 0.05), (0.12, 0.12, 0.62), BARK2, rot=(0, 0, -14), bevel=0.03)
    return done(m, 0.8, 0.5)


@model((12, 16), (190, 16))
def Turned_Wagon():
    """Fell on its side. Around the middle of its block (3.2 x 2 x 1.7 m): the floor looks uphill, the load lies behind it."""
    m = Model("Turned_Wagon", 18)
    m.box((0, 0, -0.50), (3.0, 1.8, 0.5), mix("shadow", BARK, 0.55), bevel=0)
    m.planks(-1.60, 1.60, -1.0, 1.0, -0.78, BARK2, 5, thick=0.11, upright=False)
    for s in (-1, 1):
        m.push((0, s * 0.95, 0.03), (90, 0, 0)).planks(-1.6, 1.6, -0.84, 0.84, 0, BARK2, 3, thick=0.10, upright=False).pop()
        m.push((s * 1.55, 0, 0.03), (0, 90, 0)).planks(-0.82, 0.82, -0.94, 0.94, 0, mix(BARK2, BARK, 0.4), 4, thick=0.10, upright=False).pop()
        m.box((s * 1.0, 0.05, -0.90), (0.18, 1.7, 0.15), BARK, bevel=0.03)
        m.box((s * 1.0, 0.0, -0.98), (0.14, 0.14, 0.2), IRON, bevel=0.02)
    # its wheels: one hangs, one has rolled away and leans against it
    wheel(m, (1.0, 0.36, -1.05), 0.60, thick=0.15, broken=(3,))
    wheel(m, (-1.18, -0.42, -1.12), 0.60, rot=(-13, 0, 0), thick=0.15)
    m.log((1.62, -0.55, -0.7), (2.9, -0.90, -0.45), 0.075, BARK2, sides=6, bevel=0.02, cut=CUT)
    for x, r, c in ((-0.9, 0.17, mix("grass", "tree", 0.3)), (-0.55, 0.14, "grass"), (2.05, 0.15, "grass")):
        m.ball((x, -1.0 + r * 0.75, 1.10 if x < 2 else 0.2), (r, r * 0.9, r), c, detail=1, smooth=False, facevary=0.06)
    m.box((0.55, -0.76, 1.02), (0.62, 0.46, 0.40), mix("plum", "wall", 0.25), rot=(0, 16, 0), bevel=0.04)  # a trunk that burst open
    m.box((0.62, -0.42, 1.24), (0.62, 0.06, 0.40), mix("plum", "wall", 0.35), rot=(-58, 16, 0), bevel=0.02)
    return done(m, 0.8, 0.5, ground=-1.0)


@family(["Beehive_a", "Beehive_b", "Beehive_c"], (25, 14))
def beehive(m, kind):
    """0.9 x 1.2 x 0.9 m plus a lid. a and b are boxes, c is an old basket under a board."""
    if kind == "c":
        for s in (-1, 1):
            m.box((s * 0.30, 0.14, 0), (0.14, 0.32, 0.74), BARK, bevel=0.03)
        m.box((0, 0.32, 0), (0.96, 0.09, 0.96), BARK2, bevel=0.025)
        straw = mix("hay", "wall2", 0.25)
        for i, (r, y) in enumerate(((0.44, 0.36), (0.455, 0.52), (0.43, 0.68), (0.37, 0.84), (0.27, 0.99), (0.14, 1.11))):
            m.lathe((0, y, 0), [(r * 0.90, 0), (r, 0.05), (r, 0.12), (r * 0.88, 0.175)], mix(straw, "hay", 0.5 * (i % 2)), sides=11, wobble=0.015)
        m.lathe((0, 0.50, -0.455), [(0.10, 0), (0.10, 0.03)], "shadow", sides=8, rot=(-90, 0, 0))
        m.box((0.04, 1.33, 0), (1.10, 0.09, 1.02), "roof", rot=(5, 12, 4), bevel=0.03)
    else:
        for sx in (-1, 1):
            for sz in (-1, 1):
                m.box((sx * 0.34, 0.10, sz * 0.34), (0.14, 0.26, 0.14), BARK, bevel=0.02)
        y, tones = 0.20, (mix("wall2", "wood2", 0.45), mix("grass2", "wall2", 0.45), mix("plum", "wall2", 0.5))
        for i, h in enumerate((0.36, 0.33, 0.30) if kind == "a" else (0.40, 0.56)):
            m.box((m.r(-0.02, 0.02), y + h / 2, 0), (0.90, h - 0.02, 0.90), tones[(i + (kind == "b")) % 3], rot=(0, m.r(-3, 3), 0), bevel=0.035, crooked=0.012, vary=0.06)
            m.box((0, y + h * 0.62, -0.46), (0.26, 0.07, 0.05), "shadow" if i else BARK, bevel=0.01)
            y += h
        m.box((0, 0.26, -0.50), (0.46, 0.05, 0.16), BARK2, bevel=0.015)
        m.box((0, 0.305, -0.455), (0.32, 0.06, 0.03), "shadow", bevel=0)
        for s in (-1, 1):
            m.box((s * 0.28, y + 0.11, 0), (0.70, 0.09, 1.16), "roof" if s < 0 else "roof2", rot=(0, 0, -s * 16 + (4 if kind == "b" else 0)), bevel=0.03)
        if kind == "a":
            m.rock((0.05, y + 0.27, 0.1), (0.34, 0.22, 0.28), "stone", points=11)
    done(m, 0.5, 0.5)


@family(["Vegetable_Bed_a", "Vegetable_Bed_b", "Vegetable_Bed_c", "Vegetable_Bed_d"], (12, 34))
def vegetable_bed(m, kind):
    """a to c are 5 x 1.1 m, d is 3.8 x 1 m. In b somebody has pulled out the best ones, in c only sticks are left."""
    w, d = (3.8, 1.0) if kind == "d" else (5.0, 1.1)
    soil = mix("shadow", "plum", 0.45)
    for s in (-1, 1):
        x = -w / 2
        for part in (0.55, 0.45) if s < 0 else (0.42, 0.58):
            m.box((x + w * part / 2, 0.06, s * (d / 2 - 0.05)), (w * part - 0.03, 0.30, 0.11), BARK2, rot=(0, m.r(-0.8, 0.8), m.r(-1, 1)), bevel=0.025, vary=0.12)
            x += w * part
        m.box((s * (w / 2 - 0.05), 0.06, 0), (0.11, 0.28, d - 0.05), BARK2, bevel=0.025, vary=0.12)
        for x in (-w / 2 + 0.02, -0.1, w / 2 - 0.03):
            m.box((x, 0.10, s * (d / 2 + 0.02)), (0.12, 0.40, 0.10), BARK, bevel=0.02)
    m.sheet(lambda u, v: (-w / 2 + 0.05 + (w - 0.1) * u, 0.13 + 0.05 * math.sin(v * math.pi) + 0.025 * math.sin(u * 23 + v * 4), -d / 2 + 0.05 + (d - 0.1) * v), 8, 3, soil, thick=0.10, facevary=0.08)
    n = 4 if kind == "d" else 5
    for i in range(n):
        x = -w / 2 + (i + 0.5) * w / n + m.r(-0.12, 0.12)
        z = m.r(-0.10, 0.10)
        if kind == "b" and i in (1, 2):
            m.lathe((x, 0.155, z), [(0.24, 0), (0.17, 0.055), (0.08, 0.0), (0, -0.03)], mix(soil, "plum", 0.4), sides=8, wobble=0.12)
            continue
        if kind == "c":
            h = m.r(0.55, 0.8)
            m.log((x, 0.10, z), (x + m.r(-0.06, 0.06), h, z), 0.03, CUT, sides=5, bevel=0)
            for k in range(3):
                a = m.r(0, 6)
                m.ball((x + math.cos(a) * 0.08, 0.22 + k * 0.16, z + math.sin(a) * 0.08), (0.13 - 0.02 * k, 0.07, 0.10), "grass2" if k % 2 else mix("grass", "hay", 0.35), detail=1, lumps=0.6, smooth=False)
            continue
        cabbage(m, (x, 0.13, z), m.r(0.25, 0.34))
    if kind == "b":  # one lies beside the bed
        cabbage(m, (0.35, 0.02, -d / 2 - 0.42), 0.22)
    if kind == "a":
        m.log((2.62, 0.02, -0.75), (2.25, 1.35, -0.42), 0.035, CUT, sides=6, bevel=0.01)  # the hoe
        m.box((2.64, 0.05, -0.86), (0.26, 0.06, 0.22), IRON, rot=(25, 0, 0), bevel=0.015)
    if kind == "d":
        m.lathe((1.62, 0.14, 0.24), [(0.10, 0), (0.15, 0.22), (0.16, 0.25), (0.12, 0.24), (0, 0.10)], mix("plum", "stone", 0.4), sides=8)
    done(m, 0.4, 0.5)


@family(["Fence_a", "Fence_b", "Fence_c", "Fence_d"], (60, 14))
def fence(m, kind):
    """Two metres along z with the post at its start. a and b are whole, c has lost a rail, in d somebody leaned too long."""
    lean = {"a": 3, "b": -4, "c": 6, "d": -11}[kind]
    m.push((0, 0, 0), (lean * 0.5, 0, lean))
    m.box((0, 0.42, 0), (0.19, 1.24, 0.19), BARK2 if kind in "ad" else BARK, bevel=0.035, crooked=0.02, taper=0.9)
    m.pop()
    rail = lambda y0, y1, z0, z1, x, c: m.box((x, (y0 + y1) / 2, (z0 + z1) / 2), (0.085, 0.16, math.hypot(z1 - z0, y1 - y0)), c, rot=(-math.degrees(math.atan2(y1 - y0, z1 - z0)), 0, 0), bevel=0.025, crooked=0.012, vary=0.08)
    if kind == "a":
        rail(0.80, 0.77, -0.12, 2.08, 0.03, BARK2), rail(0.38, 0.43, -0.10, 2.06, 0.02, BARK)
    elif kind == "b":
        rail(0.74, 0.83, -0.08, 2.10, -0.03, BARK2), rail(0.44, 0.35, -0.12, 2.05, 0.02, BARK2)
        m.box((0.02, 0.58, 1.05), (0.06, 0.74, 0.17), BARK, rot=(4, 0, 0), bevel=0.02)
    elif kind == "c":
        rail(0.80, 0.80, -0.10, 2.08, 0.03, BARK2), rail(0.40, 0.03, -0.10, 1.75, 0.10, BARK)
    else:
        rail(0.78, 0.58, -0.08, 0.98, 0.04, BARK2), rail(0.60, 0.80, 1.02, 2.08, 0.02, BARK2), rail(0.40, 0.38, -0.10, 2.06, 0.0, BARK)
        m.box((0.05, 0.60, 1.0), (0.13, 0.20, 0.16), mix("hay", "wood2", 0.4), rot=(0, 0, 8), bevel=0.03)
    if kind in "ac":
        tuft(m, (0.02, 0, 0.12), 0.26, 3)
    done(m, 0.4, 0.45)


@model((60, 14))
def Fence_End():
    m = Model("Fence_End", 3)
    m.box((0, 0.42, 0), (0.20, 1.26, 0.20), BARK2, rot=(2, 6, -4), bevel=0.035, crooked=0.02, taper=0.9)
    return done(m, 0.4, 0.45)


@family(["Channel_Piece_a", "Channel_Piece_b", "Channel_Piece_c"], (55, 24))
def channel_piece(m, kind):
    """1.8 m of the water channel along z, starts at 0. You run on it: its floor is at y 0, the walls are 0.36 m high."""
    L = 1.8
    m.box((0, -0.16, L / 2), (1.24, 0.24, L + 0.02), BARK, bevel=0.03, crooked=0.012)
    for s in (-1, 1):
        rot = (0, 0, -s * (4 + m.r(-1, 2)))
        m.box((s * 0.65, -0.02, L / 2), (0.12, 0.40, L - 0.02), BARK2, rot=rot, bevel=0.03, crooked=0.015, vary=0.10)
        broken = kind == "b" and s > 0
        m.box((s * 0.68, 0.25, (L / 2 if not broken else 0.52)), (0.12, 0.20, (L - 0.02 if not broken else 1.0)), mix(BARK2, "hay", 0.12), rot=(0, m.r(-1, 1), -s * 7), bevel=0.035, crooked=0.015, vary=0.10)
    for z in ((0.32, 1.40) if kind != "c" else (0.9,)):
        m.box((0, -0.32, z), (1.62, 0.15, 0.17), BARK2, bevel=0.03, rot=(0, m.r(-3, 3), 0))
        for s in (-1, 1):
            m.box((s * 0.79, -0.02, z), (0.10, 0.62, 0.15), BARK2, rot=(0, 0, -s * 5), bevel=0.025)
    if kind == "c":  # moss where it leaks
        turf(m, [(0.60, 0.30), (0.78, 0.30), (0.78, 1.05), (0.60, 1.05)], 0.33, hang=0.30, thick=0.05)
    done(m, 0.5, 0.45, ground=None)


@model((-130, 34))
def Channel_Corner():
    """1.2 m of the channel along z, where the water of the spring comes in from the left (-x): no wall there, but one at its start."""
    m, L = Model("Channel_Corner", 10), 1.2
    m.box((0, -0.16, L / 2), (1.24, 0.24, L + 0.02), BARK, bevel=0.03, crooked=0.012)
    m.box((0.65, -0.02, L / 2), (0.12, 0.40, L - 0.02), BARK2, rot=(0, 0, -5), bevel=0.03, crooked=0.015, vary=0.10)
    m.box((0.68, 0.25, L / 2), (0.12, 0.20, L - 0.02), mix(BARK2, "hay", 0.12), rot=(0, 1, -7), bevel=0.035, crooked=0.015, vary=0.10)
    m.box((0, -0.02, -0.03), (1.36, 0.40, 0.12), BARK2, rot=(-4, 0, 0), bevel=0.03, crooked=0.015, vary=0.10)
    m.box((0.02, 0.27, -0.05), (1.44, 0.20, 0.12), mix(BARK2, "hay", 0.12), rot=(-6, 0, 2), bevel=0.035, crooked=0.015, vary=0.10)
    m.box((0, -0.32, 0.62), (1.62, 0.15, 0.17), BARK2, bevel=0.03, rot=(0, 2, 0))
    m.box((0.79, -0.02, 0.62), (0.10, 0.62, 0.15), BARK2, rot=(0, 0, -5), bevel=0.025)
    return done(m, 0.5, 0.45, ground=None)


@model((25, 10))
def Channel_Legs():
    """One metre high, the code stretches it: two logs that lean, and a board across. (0, 0, 0) is the foot."""
    m = Model("Channel_Legs", 9)
    for s in (-1, 1):
        m.log((s * 0.98, -0.03, 0), (s * 0.70, 1.0, 0), 0.15, BARK if s < 0 else BARK2, r1=0.125, sides=7, bevel=0.0, facevary=0.06)
    m.box((0.0, 0.52, -0.10), (1.70, 0.045, 0.08), BARK2, rot=(0, 0, 11), bevel=0.008, crooked=0.004)
    m.box((0.0, 0.52, 0.10), (1.70, 0.045, 0.08), BARK, rot=(0, 0, -9), bevel=0.008, crooked=0.004)
    return done(m, 0.4, 0.45)


@model((25, 10))
def Channel_Top():
    """The beam on top of the legs, not stretched. (0, 0, 0) is where the channel lies on it."""
    m = Model("Channel_Top", 9)
    m.log((-1.10, -0.13, 0.0), (1.10, -0.10, 0.0), 0.135, BARK2, sides=7, bevel=0.03, cut=CUT)
    for s in (-1, 1):
        m.lathe((s * 0.74, -0.32, 0), [(0.165, 0), (0.175, 0.02), (0.175, 0.07), (0.165, 0.09)], mix("hay", "wood2", 0.4), sides=7)
    return done(m, 0.4, 0.45, ground=None)


@family(["Channel_Stump_a", "Channel_Stump_b"], (25, 10))
def channel_stump(m, kind):
    """What is left of the legs where the channel broke."""
    h, lean = (2.55, 0.42) if kind == "a" else (1.3, -0.34)
    m.log((0, -0.25, 0), (0.12, h, lean), 0.155, BARK2, r1=0.13, sides=7, bevel=0.02, bend=0.04, rings=2)
    for i in range(4):  # splinters
        a = i * 1.6
        m.log((0.12 + math.cos(a) * 0.07, h - 0.12, lean + math.sin(a) * 0.07), (0.13 + math.cos(a) * 0.09, h + m.r(0.10, 0.34), lean * 1.05 + math.sin(a) * 0.09), 0.055, CUT, r1=0.012, sides=4, bevel=0)
    tuft(m, (0.2, 0, -0.12), 0.32, 4)
    done(m, 0.5, 0.45)


@family(["Bush_a", "Bush_b", "Bush_c"], (20, 16))
def bush(m, kind):
    """About one metre wide, flat enough that nobody thinks of hiding in it."""
    leaf = {"a": "tree", "b": mix("tree", "grass2", 0.5), "c": "tree2"}[kind]
    for i in range({"a": 4, "b": 5, "c": 3}[kind]):
        a = i * 2.3 + ord(kind)
        d, r = (0.0 if i == 0 else 0.30), (0.36 if i == 0 else m.r(0.22, 0.29))
        m.ball((math.cos(a) * d, r * 0.62, math.sin(a) * d), (r, r * 0.86, r), leaf if i % 2 else mix(leaf, LEAF_EDGE, 0.3), detail=2, lumps=0.45, smooth=False, facevary=0.08, foot=0.25)
    if kind == "b":
        for x, y in ((0.10, 0.42), (-0.22, 0.30), (0.33, 0.28), (-0.05, 0.22), (0.02, 0.55)):
            hit = m.skin((x, y, -2), (0, 0, 1))
            if hit:
                m.ball(hit[0], (0.045, 0.045, 0.045), mix("plum", "crystal", 0.35), detail=1, smooth=False)
    done(m, 0.5, 0.45)


@family(["Tree_Stump_a", "Tree_Stump_b"], (20, 26))
def tree_stump(m, kind):
    """Radius 0.5 m, 0.6 m high. The code makes it as wide as its block."""
    a = kind == "a"
    m.log((0, -0.15, 0), (0, 0.60, 0), 0.53, BARK, r1=0.48, sides=9, bevel=0.035, cut=CUT, wobble=0.05, facevary=0.08)
    m.push((0, 0.60, 0), (90, 0, 0))
    cut_end(m, (0.03, 0.02, 0), 0.46)
    m.pop()
    for i in range(5):
        root(m, i * 1.26 + (0.3 if a else 0.9) + m.r(-0.2, 0.2), 0.50, m.r(0.72, 0.92), m.r(0.26, 0.42), 0.15)
    if a:  # the splinter where the tree broke before the saw was through
        m.box((0.36, 0.72, 0.10), (0.16, 0.30, 0.34), CUT, rot=(0, 20, 8), bevel=0.02, taper=0.4)
    else:
        for x, z, s in ((-0.50, -0.26, 0.10), (-0.58, -0.10, 0.07), (-0.44, -0.40, 0.075)):  # three little mushrooms
            m.log((x, 0.02, z), (x, s * 1.5, z), s * 0.35, "hay", sides=5, bevel=0)
            m.lathe((x, s * 1.4, z), [(s, 0), (s * 0.75, s * 0.55), (0, s * 0.8)], mix("plum", "stone", 0.3), sides=7)
    done(m, 0.5, 0.5)


# -------------------------------------------------------------------- the forest
@model((15, 14), (-60, 16))
def Log_Pile_big():
    """Whole trunks, 5 m long along x, for the next winter. 2.4 m high, 1.6 m deep."""
    m = Model("Log_Pile_big", 22)
    m.box((0, 1.15, 0), (4.5, 2.0, 1.0), "shadow", bevel=0)
    for row in range(3):
        for i, z in enumerate((-0.40, 0.42)):
            x0, x1, y = -2.5 - m.r(0, 0.22), 2.5 + m.r(0, 0.22), 0.36 + row * 0.79
            r = 0.415 - 0.02 * row
            m.log((x0, y, z + m.r(-0.03, 0.03)), (x1, y + m.r(-0.02, 0.02), z), r, BARK if (row + i) % 2 else BARK2, r1=r * 0.95, sides=9, bevel=0.04, cut=CUT, vary=0.12)
            cut_end(m, (x0, y, z), r, (0, 90, 0)), cut_end(m, (x1, y, z), r * 0.95, (0, -90, 0))
    for x in (-1.75, 1.60):
        for s in (-1, 1):
            m.log((x, -0.25, s * 0.96), (x + 0.05, 2.62 + 0.1 * s, s * 0.92), 0.12, BARK2, sides=7, bevel=0.03, cut=CUT)
        m.box((x, 2.44, 0), (0.12, 0.09, 1.8), mix("hay", "wood2", 0.4), bevel=0.02)
    for x, y, a in ((-0.4, 0.95, 0.4), (1.0, 1.8, -0.3)):  # stubs of branches
        m.log((x, y, -0.70), (x + a * 0.3, y + 0.16, -1.0), 0.085, BARK2, sides=5, bevel=0.01, cut=CUT)
    turf(m, [(-1.2, -0.72), (-0.1, -0.74), (0.1, -0.2), (-1.1, -0.25)], 2.30, hang=0.24, thick=0.06, color=mix("grass", "tree", 0.4))
    tuft(m, (-2.2, 0, -0.95), 0.4), tuft(m, (0.6, 0, -0.95), 0.34)
    return done(m, 0.8, 0.5)


@model((20, 16), (-120, 14))
def Fallen_Trunk():
    """The storm took this one. 7 m along x, 1.1 m high."""
    m = Model("Fallen_Trunk", 24)
    m.log((-3.5, 0.52, 0), (3.45, 0.50, 0.05), 0.60, BARK, r1=0.50, sides=9, bevel=0.0, rings=3, bend=0.05, cut=CUT, facevary=0.07)
    cut_end(m, (3.45, 0.50, 0.05), 0.50, (0, -90, 0))
    for i in range(6):  # the plate of roots
        a = i * 1.05 + 0.2
        r = m.r(0.80, 1.15)
        m.log((-3.42, 0.55 + math.sin(a) * 0.3, math.cos(a) * 0.3), (-3.95 + m.r(-0.1, 0.15), max(0.05, 0.62 + math.sin(a) * r), math.cos(a) * r), 0.27, mix(BARK, "shadow", 0.15), r1=0.09, sides=6, bevel=0, bend=m.r(-0.12, 0.12), rings=2)
    m.ball((-3.70, 0.55, 0), (0.24, 0.62, 0.66), mix("shadow", "plum", 0.45), detail=2, lumps=0.4, smooth=False)
    for x, z, l, up in ((-1.2, -1, 0.5, 0.35), (0.6, -1, 0.34, 0.2), (1.9, 1, 0.55, 0.4), (2.4, -1, 0.42, 0.45)):
        m.log((x, 0.72, z * 0.35), (x + 0.22, 0.75 + up, z * (0.45 + l)), 0.12, BARK, r1=0.07, sides=6, bevel=0.015, cut=CUT)
    turf(m, [(-2.4, -0.40), (-0.6, -0.42), (-0.3, 0.1), (-0.9, 0.44), (-2.2, 0.40)], 1.06, hang=0.34, thick=0.07, color=mix("grass", "tree", 0.35))
    for x, s in ((0.95, 0.16), (1.18, 0.12), (1.36, 0.14)):  # mushrooms like little shelves
        m.lathe((x, 0.60 + s, -0.50), [(s * 0.6, 0), (s * 1.3, s * 0.25), (s, s * 0.55), (0, s * 0.7)], mix("plum", "stone", 0.45), sides=8)
    tuft(m, (-0.4, 0, -0.62), 0.42), tuft(m, (2.9, 0, -0.55), 0.36)
    return done(m, 0.7, 0.5)


@model((16, 12), (-130, 14))
def Tent():
    """The woodcutter has not slept here for a while. 3 x 2 x 3.4 m, like its block."""
    m = Model("Tent", 28)
    cloth, two = mix("hay", "wall2", 0.45), mix("plum", "wall2", 0.4)
    for s in (-1, 1):
        def side(u, v):
            z = -1.72 + 3.44 * u
            sag = 0.13 * math.sin(math.pi * v) * (0.4 + 0.6 * math.sin(math.pi * u))
            top = 1.93 - 0.10 * math.sin(math.pi * u)
            return (s * (0.03 + 1.50 * v - sag), -0.10 + (top + 0.10) * (1 - v) - sag * 0.6 + 0.03 * math.sin(u * 14) * v, z)
        m.sheet(side, 5, 4, cloth, thick=0.06, facevary=0.05, tone=lambda p, n: two if p.y < 0.34 else None)
        hit = m.skin((s * 4, 0.95, 0.55 * s), (-s, 0, 0))  # a patch
        m.push(hit[0], (0, 0, -s * 54)).box((0, 0.0, 0), (0.55, 0.035, 0.6), mix("wall", "hay", 0.3), bevel=0.01).pop()
    m.add([(-1.36, -0.05, 1.60), (1.36, -0.05, 1.60), (0, 1.80, 1.60)], [(0, 1, 2), (2, 1, 0)], cloth)
    m.add([(-1.12, -0.08, -1.0), (1.12, -0.08, -1.0), (0, 1.40, -1.0), (-1.12, -0.08, 1.5), (1.12, -0.08, 1.5), (0, 1.40, 1.5)], [(0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)], "shadow", vary=0)
    for s in (-1, 1):  # the two halves of the front, one is thrown back
        inner = 0.12 if s < 0 else 0.62
        m.add([(s * 1.28, -0.04, -1.66), (s * inner, -0.04, -1.74 - 0.08 * (s > 0)), (s * 0.02, 1.84, -1.62), (s * 1.28, -0.04, -1.60), (s * inner, -0.04, -1.66), (s * 0.02, 1.84, -1.56)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], mix(cloth, "wall", 0.25))
    for z in (-1.78, 1.78):
        m.log((0.0, -0.1, z), (0.02, 2.22, z), 0.07, BARK2, sides=6, bevel=0.015, cut=CUT)
    m.log((0, 2.00, -1.92), (0, 1.98, 1.92), 0.06, BARK2, sides=6, bevel=0.015, cut=CUT)
    for s in (-1, 1):
        for z in (-1.6, 1.5):
            m.box((s * 1.76, 0.06, z), (0.09, 0.30, 0.09), BARK2, rot=(0, 0, -s * 24), bevel=0.02)
            m.log((s * 1.75, 0.16, z), (s * 0.95, 0.86, z), 0.022, mix("hay", "wood2", 0.4), sides=4, bevel=0)
    m.ball((0.30, 0.10, -1.25), (0.42, 0.13, 0.30), mix("plum", "wall", 0.25), detail=2, lumps=0.4, smooth=False)  # his blanket
    return done(m, 0.8, 0.5)


@model((20, 24))
def Campfire():
    """Cold for a long time. The three stones around it are blocks of the game."""
    m = Model("Campfire", 30)
    m.lathe((0, 0, 0.1), [(0.55, -0.05), (0.46, 0.035), (0, 0.05)], mix("shadow", "metal", 0.35), sides=9, wobble=0.12)
    for i in range(4):
        a = i * 1.5 + 0.4
        m.log((math.cos(a) * 0.44, 0.05, 0.1 + math.sin(a) * 0.44), (math.cos(a) * 0.05, 0.15, 0.1 + math.sin(a) * 0.05), 0.07, mix("shadow", BARK, 0.35), sides=6, bevel=0.01)
    for x in (-0.62, 0.60):
        m.log((x, -0.05, 0.12), (x * 0.96, 0.92, 0.12), 0.055, BARK2, sides=6, bevel=0.01)
        m.log((x * 0.96, 0.86, 0.12), (x * 0.96 + 0.10, 1.06, 0.12), 0.04, BARK2, sides=5, bevel=0).log((x * 0.96, 0.86, 0.12), (x * 0.96 - 0.10, 1.06, 0.12), 0.04, BARK2, sides=5, bevel=0)
    m.log((-0.85, 0.97, 0.12), (0.82, 0.98, 0.12), 0.05, BARK, sides=6, bevel=0.01)
    m.log((0, 0.97, 0.12), (0, 0.66, 0.12), 0.02, IRON, sides=4, bevel=0)
    m.lathe((0, 0.32, 0.12), [(0.12, 0), (0.23, 0.10), (0.21, 0.27), (0.24, 0.31), (0.19, 0.31), (0, 0.24)], IRON, sides=9)
    return done(m, 0.5, 0.5)


@model((20, 16))
def Axe():
    """Sticks in the chopping block. (0, 0, 0) is the cut."""
    m = Model("Axe", 32)
    m.log((0.02, 0.10, 0), (0.62, 0.72, 0.05), 0.05, CUT, r1=0.058, sides=6, bevel=0.012)
    m.push((0.02, 0.06, 0), (0, 0, -44)).box((0, 0, 0), (0.14, 0.46, 0.12), "metal", bevel=0.02, taper=0.8).box((-0.0, -0.22, 0), (0.24, 0.10, 0.05), "metal", bevel=0.01).pop()
    for x, z in ((-0.32, 0.22), (0.22, -0.34)):
        m.box((x, 0.03, z), (0.13, 0.04, 0.06), CUT, rot=(0, m.r(0, 90), 0), bevel=0)
    return done(m, 0.3, 0.4, ground=None)


@model((-70, 16), (70, 16))
def Lookout_Bench():
    """Looks to +x, over the clouds. Two sat here often: the seat is worn in two places."""
    m = Model("Lookout_Bench", 34)
    for z in (-0.72, 0.74):
        m.box((0.02, 0.14, z), (0.60, 0.48, 0.44), "stone", rot=(0, z * 9, 0), bevel=0.07, crooked=0.04)
    m.box((0.02, 0.42, 0), (0.68, 0.16, 2.06), BARK2, bevel=0.05, crooked=0.02, edge=CUT)
    for z in (-0.46, 0.48):
        m.lathe((0.04, 0.503, z), [(0.22, 0.0), (0.17, 0.006), (0, 0.007)], mix(BARK2, "hay", 0.22), sides=9)
    for z in (-0.80, 0.82):
        m.box((-0.30, 0.62, z), (0.11, 0.78, 0.13), BARK, rot=(0, 0, 9), bevel=0.025)
    m.box((-0.36, 0.86, 0), (0.09, 0.26, 2.12), BARK2, rot=(1, 0, 9), bevel=0.04, crooked=0.02, edge=CUT)
    m.box((0.02, 0.535, 0.88), (0.50, 0.09, 0.30), mix("plum", "wall", 0.3), rot=(0, 6, 0), bevel=0.03)  # a folded blanket
    m.box((0.02, 0.60, 0.88), (0.48, 0.06, 0.28), mix("grass2", "wall", 0.3), rot=(0, -3, 0), bevel=0.02)
    m.lathe((0.16, 0.50, 0.0), [(0.05, 0), (0.06, 0.12), (0.045, 0.12), (0, 0.03)], "stone2", sides=8)
    tuft(m, (0.35, 0, -0.95), 0.36), tuft(m, (-0.2, 0, 1.0), 0.32)
    return done(m, 0.6, 0.5)


# -------------------------------------------------------------------- the feast that nobody finished
def chair(m, at, yaw, color, tall=0.98, tipped=False, cushion=None):
    m.push(at, (0, yaw, 0))
    if tipped:
        m.push((0, 0.20, 0.35), (92, 0, 6))
    s = 0.21
    m.box((0, 0.44, 0), (0.46, 0.07, 0.44), color, bevel=0.018, crooked=0.01, vary=0.08)
    for x in (-s + 0.02, s - 0.02):
        m.box((x, 0.20, -s + 0.03), (0.07, 0.44, 0.07), color, bevel=0, crooked=0.008)
        m.box((x, tall / 2 - 0.02, s - 0.02), (0.075, tall, 0.07), color, bevel=0, crooked=0.01)
    for y in (tall - 0.12, tall - 0.33):
        m.box((0, y, s - 0.03), (0.44, 0.13, 0.05), color, bevel=0.015, crooked=0.01, vary=0.08)
    if cushion:
        m.box((0, 0.50, -0.01), (0.38, 0.07, 0.36), cushion, bevel=0.03)
    if tipped:
        m.pop()
    m.pop()


@model((20, 22), (-28, 40))
def Table_for_Eight():
    """Eight plates. Seven chairs are pushed back, one has fallen over. The smallest place has a cushion."""
    m = Model("Table_for_Eight", 36)
    for i, z in enumerate((-0.37, 0.0, 0.37)):
        m.box((m.r(-0.03, 0.03), 0.72, z), (3.5, 0.10, 0.355), mix(BARK2, "hay", 0.18), bevel=0.03, crooked=0.012, vary=0.08)
    for x in (-1.25, 1.25):
        m.box((x, 0.64, 0), (0.14, 0.09, 1.0), BARK, bevel=0.02)
        for s in (-1, 1):
            m.box((x, 0.32, s * 0.30), (0.12, 0.70, 0.13), BARK, rot=(s * -14, 0, 0), bevel=0.02)
    m.box((0, 0.24, 0), (2.5, 0.10, 0.09), BARK, bevel=0.02)
    plate_c, cup_c = "stone2", mix("plum", "stone", 0.4)
    for i in range(8):
        x, z = -1.25 + (i % 4) * 0.83 + m.r(-0.05, 0.05), -0.36 if i < 4 else 0.36
        small = i == 6
        r = 0.13 if small else 0.18
        m.lathe((x, 0.77, z), [(r * 0.6, 0), (r, 0.03), (r * 0.94, 0.04), (0, 0.018)], plate_c, sides=10, vary=0.06)
        if i in (1, 4, 6):  # not eaten up
            m.ball((x + 0.02, 0.81, z), (0.075, 0.045, 0.06), mix("rust", "hay", 0.4), detail=1, smooth=False)
        if i == 6:
            continue
        cx, cz = x + 0.24, z * 0.62
        if i == 2:  # a cup that fell, and what was in it
            m.push((cx, 0.82, cz), (0, 40, 82)).lathe((0, -0.05, 0), [(0.05, 0), (0.06, 0.12), (0.045, 0.12), (0, 0.03)], cup_c, sides=7).pop()
            m.lathe((cx - 0.02, 0.772, cz - 0.16), [(0.13, 0), (0.12, 0.008), (0, 0.008)], mix("plum", "shadow", 0.4), sides=8, wobble=0.2)
        else:
            m.lathe((cx, 0.77, cz), [(0.05, 0), (0.06, 0.13), (0.045, 0.13), (0, 0.03)], cup_c, sides=7)
    m.lathe((-0.42, 0.77, 0.02), [(0.14, 0), (0.24, 0.10), (0.22, 0.24), (0.25, 0.28), (0.20, 0.28), (0, 0.22)], IRON, sides=10)  # the soup
    m.log((-0.34, 0.98, 0.02), (-0.14, 1.28, -0.10), 0.022, CUT, sides=5, bevel=0)
    m.ball((0.55, 0.83, 0.0), (0.26, 0.085, 0.12), mix("rust", "hay", 0.55), detail=2, lumps=0.2, smooth=False, rot=(0, 16, 0))  # bread
    m.box((0.05, 0.80, 0.02), (0.05, 0.10, 0.05), mix("hay", "stone2", 0.4), bevel=0.01)  # a candle, burned down
    m.lathe((0.05, 0.768, 0.02), [(0.09, 0), (0.08, 0.02), (0, 0.02)], IRON, sides=8)
    tones = [BARK2, mix(BARK2, "roof2", 0.4), mix(BARK2, "hay", 0.2), BARK]
    for i, (x, z, yaw, tip) in enumerate(((-1.28, -1.08, 188, 0), (-0.44, -1.20, 158, 0), (0.42, -1.02, 181, 0), (1.30, -1.35, 148, 0), (-1.22, 1.12, 8, 0), (-0.40, 1.30, -24, 1), (0.42, 0.98, 2, 0), (1.24, 1.22, 22, 0))):
        chair(m, (x, 0, z), yaw, tones[i % 4], tall=(0.98, 1.06, 0.92, 1.02)[i % 4], tipped=tip, cushion=mix("plum", "wall", 0.3) if i == 6 else None)
    m.box((-0.75, 0.02, 1.62), (0.34, 0.03, 0.26), mix("cloth", "wall", 0.65), rot=(0, 28, 0), bevel=0)  # a napkin on the floor
    return done(m, 0.5, 0.5)


def lantern(m, at, s=1.0):
    """The lantern of the key picture, but nobody lit it."""
    m.push(at, (0, m.r(0, 60), m.r(-5, 5)), s)
    c = mix("plum", "roof2", 0.3)
    m.lathe((0, -0.12, 0), [(0.05, 0), (0.10, 0.0), (0.10, 0.03), (0.05, 0.03)], c, sides=8, rot=(90, 0, 0))
    m.lathe((0, -0.30, 0), [(0.21, 0), (0.22, 0.05), (0.12, 0.13), (0.05, 0.17)], c, sides=8)
    m.lathe((0, -0.60, 0), [(0.135, 0), (0.155, 0.15), (0.135, 0.30)], mix("shadow", "plum", 0.45), sides=8)
    for k in range(4):
        a = k * math.pi / 2 + 0.4
        m.box((math.cos(a) * 0.155, -0.45, math.sin(a) * 0.155), (0.04, 0.32, 0.04), c, rot=(0, -math.degrees(a), 0), bevel=0)
    m.lathe((0, -0.70, 0), [(0.15, 0), (0.19, 0.03), (0.19, 0.08), (0.14, 0.11)], c, sides=8)
    return m.pop()


@model((20, 12), (-35, 26))
def Market_Hall():
    """A wide roof on six posts. It was decorated for a feast. You run over it, so its top is level: 7 x 5.6 m, 4.95 m high."""
    m = Model("Market_Hall", 38)
    for x in (-3.2, 3.2):
        for z in (-2.5, 0.0, 2.5):
            m.box((x, 0.16, z), (0.56, 0.42, 0.56), "stone", rot=(0, m.r(-8, 8), 0), bevel=0.08, crooked=0.03)
            m.box((x, 2.35, z), (0.34, 4.1, 0.34), BARK2, rot=(0, m.r(-4, 4), m.r(-0.8, 0.8)), bevel=0.05, crooked=0.02)
            for s in (-1, 1):
                if abs(z + s) < 3.2:
                    m.log((x, 3.35, z + s * 0.12), (x, 4.22, z + s * 0.86), 0.11, BARK, sides=4, bevel=0.02)
            m.log((x - math.copysign(0.12, x), 3.35, z), (x - math.copysign(0.9, x), 4.24, z), 0.11, BARK, sides=4, bevel=0.02)
        m.box((x, 4.34, 0), (0.32, 0.32, 5.9), BARK2, bevel=0.05, crooked=0.02)
    for z in (-2.5, 0.0, 2.5):
        m.box((0, 4.52, z), (7.2, 0.28, 0.30), BARK, bevel=0.05, crooked=0.02)
    # the level part, and heavy boards that hang down around it
    cuts = 8
    for i in range(cuts):
        x = -3.5 + (i + 0.5) * 7.0 / cuts
        for z0, z1 in ((-2.82, 0.3 * (-1) ** i), (0.3 * (-1) ** i, 2.82)):
            m.box((x, 4.79, (z0 + z1) / 2), (7.0 / cuts - 0.03, 0.31, z1 - z0 - 0.03), "roof" if (i * 3 + (z0 > -1)) % 4 else "roof2", bevel=0.035, crooked=0.012, vary=0.11)
    for rot, w, d in ((0, 7.0, 2.80), (180, 7.0, 2.80), (90, 5.6, 3.50), (-90, 5.6, 3.50)):
        m.push((0, 0, 0), (0, rot, 0))
        n = round(w / 0.85)
        for i in range(n):
            x0, x1 = -w / 2 + w * i / n, -w / 2 + w * (i + 1) / n
            flare = lambda x: x * (1 + 0.52 / (w / 2) * (abs(x) > w / 2 - 0.02))
            k, low = m.r(-0.03, 0.04), m.r(-0.03, 0.02)
            v = [(x0 + 0.015, 4.80, -d + 0.02), (x1 - 0.015, 4.80, -d + 0.02), (flare(x1) - 0.015, 4.42 + low, -d - 0.46 - k), (flare(x0) + 0.015, 4.42 + low, -d - 0.46 - k)]
            v += [(p[0], p[1] + 0.15, p[2]) for p in v]
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "roof", bevel=0.035, vary=0.12)
        m.pop()
    # little flags from post to post, one string has come down
    tones = [mix("plum", "wall", 0.25), mix("grass2", "wall", 0.25), mix("wall", "cloth", 0.25), mix("rust", "wall", 0.35)]
    def flags(a, b, sag, n, seed):
        a, b = Vector(a), Vector(b)
        pts = [a + (b - a) * (i / n) - Vector((0, 4 * sag * (i / n) * (1 - i / n), 0)) for i in range(n + 1)]
        flat = (b - a).normalized()
        yaw = math.degrees(math.atan2(-flat.z, flat.x))
        for i in range(n):
            p, q = pts[i], pts[i + 1]
            m.log(tuple(p), tuple(q), 0.022, BARK, sides=4, bevel=0)
            c = (p + q) / 2
            m.push(tuple(c), (m.r(-14, 14), yaw, 0))
            plate(m, [(-0.15, 0.01), (0.0, -0.36), (0.15, 0.01)], -0.012, 0.012, tones[(i + seed) % 4], vary=0.04)
            m.pop()
    flags((-3.05, 3.95, -2.5), (3.05, 3.95, -2.5), 0.55, 11, 0)
    flags((3.2, 3.9, -2.35), (3.2, 3.9, 0.0), 0.30, 5, 1)
    flags((-3.05, 3.95, 2.5), (1.4, 0.35, 2.62), 0.25, 9, 2)
    lantern(m, (-1.2, 4.36, 0.0), 1.25), lantern(m, (1.35, 4.36, 0.0), 1.25)
    m.split(2.2)
    return done(m, 1.0, 0.5, rays=22)


# -------------------------------------------------------------------- the old tree
def clump(m, at, r, color, detail=2, flat=0.42, scallops=7, **more):
    """A cloud of leaves: round on top, its lower edge hangs down in soft teeth like the pines of the key picture."""
    turn_ = m.r(0, 6)
    def shape(p):
        a = math.atan2(p.z, p.x)
        y = p.y
        if y < -flat * 0.4:
            y = -flat * 0.4 + (y + flat * 0.4) * 0.35 - 0.12 * math.sin(a * scallops + turn_) * (1 - abs(p.y) ** 3)
        k = 1 + 0.045 * math.sin(a * 5 + turn_ + p.y * 4)
        return Vector((p.x * k, y, p.z * k))
    lit = mix(color, "grass", 0.30)
    return m.ball(at, (r, r * 0.80, r), color, detail=detail + 1, shape=shape, smooth=True, rot=(m.r(-7, 7), 0, m.r(-7, 7)), facevary=0.02, tone=lambda p, n: lit if n.y > 0.72 else None, **more)


@model((14, 10), (-130, 12), (60, 30))
def Old_Tree():
    """Everybody of the village sat under it. Trunk 1 m thick, 10 m high, a round bench, a tree house and a swing."""
    m = Model("Old_Tree", 41)
    m.lathe((0, 0, 0), [(1.42, -0.3), (1.22, 0.45), (1.06, 1.4), (1.02, 3.4), (1.04, 6.0), (1.10, 8.6), (0.9, 10.2)], BARK2, sides=11, wobble=0.05, bevel=0.05, facevary=0.07, vary=0.08)
    for i in range(6):
        root(m, i * 1.05 + m.r(-0.2, 0.2), 1.1, m.r(1.55, 1.72), m.r(0.7, 1.2), 0.30, BARK2)
    for a, e, l, r in ((0.3, 0.9, 3.6, 0.52), (2.2, 0.75, 3.2, 0.46), (3.9, 0.95, 3.0, 0.42), (5.2, 0.7, 3.0, 0.42)):  # the arms into the crown
        m.log((math.cos(a) * 0.4, 8.0, math.sin(a) * 0.4), (math.cos(a) * l * 0.75, 8.0 + l * e, math.sin(a) * l * 0.75), r, BARK2, r1=0.2, sides=7, bevel=0.03, bend=0.15, rings=2)
    # a knothole with a letter in it
    m.lathe((-0.30, 2.05, -1.04), [(0.27, -0.03), (0.30, 0.05), (0.20, 0.08), (0.17, 0.02), (0, 0.015)], BARK, sides=9, rot=(-90, 0, 0))
    m.lathe((-0.30, 2.05, -1.075), [(0.17, 0.0), (0, 0.012)], "shadow", sides=9, rot=(-90, 0, 0))
    m.box((-0.27, 2.02, -1.13), (0.22, 0.14, 0.03), mix("cloth", "wall", 0.5), rot=(0, 5, 14), bevel=0)
    # the round bench, its boards are worn; one is new
    for i in range(10):
        a = i * 36
        m.push((0, 0, 0), (0, a, 0))
        m.box((0, 0.09, -1.46), (0.70, 0.34, 0.30), "stone", bevel=0.05, crooked=0.03, vary=0.09)
        m.pop()
        arc_stone(m, a + 1.2, a + 34.8, 1.20, 1.74, 0.235, 0.315, mix(BARK2, "hay", 0.42 if i == 3 else 0.12), bevel=0.02, crooked=0.01)
    # the tree house: floor
    for i in range(9):
        x0, x1 = -2.7 + i * 6.6 / 9, -2.7 + (i + 1) * 6.6 / 9
        near = m.r(-2.86, -2.70)
        m.box(((x0 + x1) / 2, 4.72, (near + 2.8) / 2), (x1 - x0 - 0.04, 0.26, 2.8 - near), BARK2 if i % 3 else mix(BARK2, "hay", 0.25), bevel=0.04, crooked=0.015, vary=0.10)
    for z in (-2.1, 2.2):
        m.box((0.6, 4.48, z), (6.9, 0.26, 0.26), BARK, bevel=0.05, crooked=0.02)
    for dx, dz in ((-1.6, 0), (1.9, 0), (0, -1.6), (0, 1.6)):
        m.log((dx * 0.55, 2.5, dz * 0.55), (dx * 1.45, 4.45, dz * 1.3), 0.15, BARK, sides=6, bevel=0.025)
    # its walls: boards of every length the children could find
    def wall(p0, p1, y0, y1, color, holes=()):
        p0, p1 = Vector((p0[0], 0, p0[1])), Vector((p1[0], 0, p1[1]))
        way = p1 - p0
        l = way.length
        yaw = math.degrees(math.atan2(-way.z, way.x))
        n = max(2, round(l / 0.42))
        m.push(tuple(p0), (0, yaw, 0))
        for i in range(n):
            a, b = i * l / n, (i + 1) * l / n
            parts = [(y0, y1 + m.r(-0.03, 0.06))]
            for h0, h1, hy0, hy1 in holes:
                if a < h1 - 0.05 and b > h0 + 0.05:
                    parts = [(q0, q1) for p in parts for q0, q1 in ((p[0], min(p[1], hy0)), (max(p[0], hy1), p[1])) if q1 - q0 > 0.08]
            for q0, q1 in parts:
                m.box(((a + b) / 2, (q0 + q1) / 2, 0), (b - a - 0.025, q1 - q0, 0.13), color if m.rnd.random() < 0.75 else mix(color, "plum", 0.4), rot=(0, 0, m.r(-0.8, 0.8)), bevel=0.025, crooked=0.012, vary=0.12)
        m.pop()
    w = mix("wood2", "wall2", 0.30)
    m.box((2.35, 5.78, 0.1), (2.26, 1.86, 3.74), "shadow", bevel=0)
    wall((1.16, -1.84), (3.54, -1.84), 4.84, 6.76, w)
    wall((1.16, 2.04), (3.54, 2.04), 4.84, 6.76, w)
    wall((1.16, -1.90), (1.16, 2.10), 4.84, 6.76, w, holes=[(2.6, 3.4, 4.8, 6.2)])
    wall((3.54, -1.90), (3.54, 2.10), 4.84, 6.76, w, holes=[(1.55, 2.45, 5.5, 6.2)])
    for s in (-1, 1):  # gables
        m.add([(0.95, 6.66, 0.1 + s * 2.0), (3.75, 6.66, 0.1 + s * 2.0), (2.35, 7.52, 0.1 + s * 2.0), (0.95, 6.66, 0.1 + s * 1.86), (3.75, 6.66, 0.1 + s * 1.86), (2.35, 7.52, 0.1 + s * 1.86)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], mix(w, "plum", 0.35), bevel=0)
    for s in (-1, 1):  # the roof, one board has slipped
        for i in range(6):
            z0, z1 = -2.32 + i * 0.807, -2.32 + (i + 1) * 0.807
            slip = 0.16 if (s, i) == (-1, 1) else 0
            m.box((2.35 + s * (0.86 + slip * 0.8), 7.22 - slip * 0.5, (z0 + z1) / 2), (1.98 + m.r(-0.05, 0.05), 0.13, z1 - z0 - 0.03), "roof" if (i + s) % 3 else "roof2", rot=(0, m.r(-1, 1), -s * 30), bevel=0.03, crooked=0.015, vary=0.11)
    m.box((2.35, 7.72, 0.1), (0.24, 0.13, 4.9), "roof2", bevel=0.04, crooked=0.02)
    # door curtain, window cross, and the sign: nobody taller than this
    m.sheet(lambda u, v: (1.04 - 0.05 * math.sin(u * 15), 6.24 - v * m.r(1.15, 1.22), 0.72 + u * 0.55), 6, 2, mix("grass2", "plum", 0.35), thick=0.03)
    m.box((1.02, 6.26, 1.12), (0.09, 0.09, 1.1), BARK, bevel=0.02)
    m.box((3.60, 5.85, 0.10), (0.07, 0.72, 0.07), BARK, bevel=0.01).box((3.60, 5.85, 0.10), (0.07, 0.07, 0.86), BARK, bevel=0.01).box((3.62, 5.46, 0.10), (0.16, 0.08, 1.06), BARK, bevel=0.02)
    m.box((1.06, 5.70, -0.45), (0.05, 0.42, 0.62), mix("hay", "wall2", 0.4), rot=(4, 0, 0), bevel=0.02)
    rabbit(m, (0, 0, 0), 0.001, "wall")
    m.push((1.02, 5.56, -0.45), (0, 90, 0), 0.30)
    plate(m, [(-0.3, 0), (0.3, 0), (0.34, 0.5), (0.2, 0.75), (0.34, 1.3), (0.14, 1.3), (0.05, 0.8), (-0.05, 0.8), (-0.14, 1.3), (-0.34, 1.3), (-0.2, 0.75), (-0.34, 0.5)], -0.10, 0.0, mix("plum", "wood", 0.3))
    m.pop()
    # railing on the side of the swing, and a tin on a string: the telephone to house 4
    for z in (-2.6, -0.9):
        m.log((-2.5, 4.8, z), (-2.52, 5.62, z), 0.07, BARK, sides=6, bevel=0.015)
    m.log((-2.5, 5.52, -2.7), (-2.53, 5.45, -0.7), 0.055, BARK, sides=5, bevel=0)
    m.lathe((-2.30, 4.86, -1.9), [(0.09, 0), (0.09, 0.2), (0.075, 0.2), (0, 0.04)], "metal", sides=8)
    # the ladder, one rung is gone
    m.push((4.15, 2.35, -1.0), (0, 0, 5))
    for s in (-1, 1):
        m.log((0, -2.5, s * 0.30), (0, 2.62, s * 0.27), 0.065, BARK, sides=6, bevel=0.015)
    for i in range(9):
        if i != 5:
            m.log((0, -2.1 + i * 0.52, -0.36), (0.01, -2.1 + i * 0.52 + m.r(-0.03, 0.03), 0.36), 0.048, mix(BARK2, "hay", 0.25), sides=5, bevel=0)
    m.pop()
    # the crown
    dark, light = "tree2", mix("tree", "tree2", 0.35)
    for x, y, z, r, c, d in ((0.6, 12.4, 0.4, 3.5, light, 3), (-1.9, 11.6, 1.6, 2.6, dark, 3), (3.0, 11.3, 1.6, 2.6, light, 3), (0.8, 11.0, -1.9, 2.5, light, 3), (-2.1, 11.3, -1.3, 2.3, dark, 2), (3.1, 10.8, -0.9, 1.9, dark, 2), (0.2, 10.6, 3.2, 2.0, dark, 2), (0.0, 14.4, 0.9, 2.2, light, 2), (2.0, 14.0, -0.6, 1.8, light, 2), (-3.6, 10.7, 0.4, 1.5, light, 2), (4.6, 10.3, 0.8, 1.3, light, 2)):
        clump(m, (x, y, z), r, c, detail=d, scallops=8 if d == 3 else 6)
    m.split(1.45)
    done(m, 1.4, 0.5, rays=20)
    m.part("Swing", (2.35, 4.58, 1.9))
    for s in (-1, 1):
        m.log((2.35 + s * 0.35, 1.28, 1.9), (2.35 + s * 0.33, 4.62, 1.9), 0.035, mix("hay", "wood2", 0.35), sides=5, bevel=0)
        m.ball((2.35 + s * 0.35, 1.25, 1.9), (0.075, 0.075, 0.075), mix("hay", "wood2", 0.35), detail=1, smooth=False)
    m.box((2.35, 1.33, 1.9), (0.96, 0.08, 0.36), mix(BARK2, "hay", 0.3), bevel=0.025, crooked=0.015)
    return m.occlude(reach=0.4, strength=0.4)


# -------------------------------------------------------------------- the broken bridge
def bridge_deck(m, z0, y0, z1, y1, rows, half=1.8, thick=0.7, ragged=0):
    """Big paving stones whose tops lie exactly on the slope from (z0, y0) to (z1, y1)."""
    l = math.hypot(z1 - z0, y1 - y0)
    m.push((0, y0, z0), (math.degrees(math.atan2(y0 - y1, z1 - z0)), 0, 0))
    d = l / rows
    for i in range(rows):
        n = 3 if i % 2 else 4
        cuts = [0]
        for _ in range(n):
            cuts.append(cuts[-1] + m.r(0.8, 1.25))
        cuts = [-half + 2 * half * c / cuts[-1] for c in cuts]
        for a, b in zip(cuts, cuts[1:]):
            far = d * (i + 1)
            if ragged and i == (rows - 1 if ragged > 0 else 0):
                far += m.r(0.02, 0.24)
            near = d * i
            if ragged < 0 and i == 0:
                near, far = -m.r(0.02, 0.24), d
            m.box(((a + b) / 2, -thick / 2 + m.r(-0.012, 0.008), (near + far) / 2), (b - a - 0.035, thick, far - near - 0.035), "stone" if m.rnd.random() < 0.6 else mix("stone", "stone2", 0.5), bevel=0.06, crooked=0.018, vary=0.08)
    m.pop()


def bridge_side(m, z0, y0, z1, y1, x, h=0.72, thick=0.36, count=3):
    """The low wall beside the way, made of leaning stones."""
    slope = math.degrees(math.atan2(y0 - y1, z1 - z0))
    for i in range(count):
        a, b = i / count, (i + 1) / count
        ya, yb, za, zb = y0 + (y1 - y0) * a, y0 + (y1 - y0) * b, z0 + (z1 - z0) * a, z0 + (z1 - z0) * b
        m.box((x, (ya + yb) / 2 + h / 2 - 0.02, (za + zb) / 2), (thick + m.r(-0.02, 0.03), h + m.r(-0.03, 0.04), zb - za - 0.03), "stone2" if i % 2 else "stone", rot=(slope + m.r(-1.5, 1.5), 0, 0), bevel=0.07, crooked=0.025, vary=0.08)


def bridge_pillar(m, x, y, z, h):
    m.box((x, y + h / 2 - 0.25, z), (0.62, h + 0.5, 0.62), "stone", rot=(0, m.r(-4, 4), 0), bevel=0.08, crooked=0.025)
    m.box((x, y + h + 0.10, z), (0.80, 0.26, 0.80), "stone2", rot=(m.r(-2, 2), m.r(-5, 5), m.r(-2, 2)), bevel=0.08, crooked=0.025)


def pier(m, z0, z1, top, low, half=1.4):
    y, i = top, 0
    while y > low:
        h = m.r(0.85, 1.1) if i < 8 else 2.6
        w = half + 0.02 * i
        if i % 2 and i < 9:
            c = m.r(-0.4, 0.4)
            m.box(((c - w) / 2, y - h / 2, (z0 + z1) / 2), (w + c - 0.03, h - 0.03, z1 - z0 + m.r(0, 0.06)), "stone", bevel=0.09, crooked=0.03, vary=0.09)
            m.box(((c + w) / 2, y - h / 2, (z0 + z1) / 2), (w - c - 0.03, h - 0.03, z1 - z0 + m.r(0, 0.06)), "stone", bevel=0.09, crooked=0.03, vary=0.09)
        else:
            m.box((0, y - h / 2, (z0 + z1) / 2), (2 * w, h - 0.03, z1 - z0), "stone", bevel=0.10, crooked=0.03, vary=0.09)
        y -= h
        i += 1


@model((40, 20), (150, 14))
def Bridge_Up():
    """The half of the bridge you come from. (0, 0, 0) is where it leaves the ground."""
    m = Model("Bridge_Up", 44)
    bridge_deck(m, 0, 0, 2.7, -0.8, 4, ragged=1)
    pier(m, 0.2, 1.8, -0.62, -34)
    for i, (z, y, d) in enumerate(((1.95, -1.05, 0.60), (2.42, -1.05, 0.40))):  # the arch still holds two of its stones
        for x0, x1 in ((-1.55, -0.2), (-0.17, 1.5)) if i == 0 else ((-1.3, -0.1),):
            m.box(((x0 + x1) / 2, y - d / 2 + 0.05, z), (x1 - x0 - 0.03, d + 0.2, 0.46), "stone2", rot=(-22 - 14 * i, 0, 0), bevel=0.07, crooked=0.03, vary=0.08)
    for x in (-1.72, 1.72):
        bridge_pillar(m, x, 0, 0.02, 0.95)
        bridge_side(m, 0.36, -0.10, 1.95 if x < 0 else 2.3, -0.58 if x < 0 else -0.68, x, count=2)
    turf(m, [(-1.95, 0.5), (-1.62, 0.45), (-1.56, 1.5), (-1.94, 1.6)], 0.42, hang=0.36, thick=0.10)
    tuft(m, (1.2, -0.02, 0.05), 0.30), tuft(m, (-1.3, -0.05, 0.12), 0.26)
    return done(m, 1.0, 0.5, ground=None)


@model((40, 20), (150, 14))
def Bridge_Down():
    """The half you have to reach. (0, 0, 0) is where it meets the ground of the lower village."""
    m = Model("Bridge_Down", 45)
    bridge_deck(m, -5.7, 2.1, 0, 0, 8, ragged=-1)
    pier(m, -5.0, -3.6, 1.18, -30)
    # what is left of the second arch: a row of wedges from the pier to the rock
    n = 7
    for k in range(n):
        a0, a1 = math.pi * k / n, math.pi * (k + 1) / n
        def p(a, r):
            return (-1.95 - math.cos(a) * r * 1.5, -1.05 + math.sin(a) * r * 1.0)
        q = [p(a0 + 0.02, 0.96), p(a1 - 0.02, 0.96), p(a1 - 0.02, 1.38), p(a0 + 0.02, 1.38)]
        for s in (-1, 1):
            m.add([(s * 1.30, y - z * 0.0, z) for z, y in q] + [(s * 1.78, y, z) for z, y in q], [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2" if k % 2 else "stone", bevel=0.05, vary=0.08)
        m.add([(-1.32, y, z) for z, y in q] + [(1.32, y, z) for z, y in q], [(0, 1, 5, 4), (0, 3, 2, 1), (4, 5, 6, 7)], mix("stone", "shadow", 0.35), vary=0.05)
    pier(m, -0.50, 0.40, -0.66, -4.2, half=1.62)
    for x in (-1.72, 1.72):
        bridge_pillar(m, x, 0.02, -0.05, 0.85)
        z = -5.1 if x > 0 else -4.3
        bridge_side(m, z, -z * 0.3684, -0.42, 0.155, x, count=6 if x > 0 else 5)
    bridge_pillar(m, 1.72, 1.80, -5.18, 0.72)
    turf(m, [(1.52, -3.2), (1.95, -3.25), (1.96, -1.9), (1.55, -1.85)], 1.62, hang=0.40, thick=0.10)
    tuft(m, (-1.25, 0.0, -0.05), 0.30), tuft(m, (1.3, 0.0, -0.02), 0.32)
    return done(m, 1.0, 0.5, ground=None)


# -------------------------------------------------------------------- the clock tower
def relief(m, w, y0, y1, row, color, dark=None, seed=0, lay=1.75, out=0.05, bevel=0.07, skip=None, other="stone2"):
    """A front of big stones, cheap: only what one can see of each stone. It looks along the local -z, x from 0 to w."""
    rows = max(1, round((y1 - y0) / row))
    h = (y1 - y0) / rows
    for i in range(rows):
        n = max(1, round(w / (h * m.r(lay * 0.85, lay * 1.2))))
        cuts = [0.0]
        for _ in range(n):
            cuts.append(cuts[-1] + m.r(0.7, 1.35))
        cuts = [w * c / cuts[-1] for c in cuts]
        for a, b in zip(cuts, cuts[1:]):
            y = y0 + i * h
            if skip and skip((a + b) / 2, y + h / 2):
                continue
            z = -m.r(0.3, 1.0) * out
            j = lambda: m.r(-0.02, 0.02)
            o = [(a + 0.02, y + 0.02), (b - 0.02, y + 0.02), (b - 0.02, y + h - 0.02), (a + 0.02, y + h - 0.02)]
            k = [(a + bevel + j(), y + bevel + j()), (b - bevel + j(), y + bevel + j()), (b - bevel + j(), y + h - bevel + j()), (a + bevel + j(), y + h - bevel + j())]
            v = [(x, yy, 0.09) for x, yy in o] + [(x, yy, z) for x, yy in k]
            c = other if m.rnd.random() < 0.18 else color
            light = mix(c, (0.87, 0.82, 1.0), 0.16)
            under = mix(c, "shadow", 0.35)
            painted(m, v, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], [c, under, light, light, light], vary=0.09)
    if dark:
        m.add([(0, y0, 0.085), (w, y0, 0.085), (w, y1, 0.085), (0, y1, 0.085)], [(0, 1, 2, 3)], dark, vary=0)
    return m


def spire(m, half, y0, h, rows, lean=(0, 0), color="roof", color2="roof2", curve=0.62, first=5):
    """A steep roof of four sides, rows of thick boards, a little bent like a witch's hat."""
    def at(t):  # half width and middle at height t (0..1)
        return half * ((1 - t) ** (1 / curve) * 0.35 + (1 - t) * 0.65), lean[0] * t * t, lean[1] * t * t
    for side in range(4):
        m.push((0, y0, 0), (0, side * 90, 0))
        r = m.stack[-1][0]
        for i in range(rows):
            t0, t1 = i / rows - (0.03 if i else 0), (i + 1) / rows
            (h0, lx0, lz0), (h1, lx1, lz1) = at(max(t0, 0)), at(t1)
            back = r.transposed()
            a, b = back @ Vector((lx0, 0, lz0)), back @ Vector((lx1, 0, lz1))
            n = max(1, first - i * (first - 1) // max(1, rows - 1))
            for k in range(n):
                u0, u1 = -1 + 2 * k / n, -1 + 2 * (k + 1) / n
                drop = m.r(0.0, 0.10) if i else m.r(-0.02, 0.05)
                g = 0.012
                v = [(a.x + u0 * h0 + g, t0 * h - drop, a.z - h0 - 0.10), (a.x + u1 * h0 - g, t0 * h - drop + m.r(-0.02, 0.02), a.z - h0 - 0.10), (b.x + u1 * h1 - g, t1 * h, b.z - h1 - 0.01), (b.x + u0 * h1 + g, t1 * h, b.z - h1 - 0.01)]
                v += [(p[0], p[1], p[2] + 0.13) for p in v]
                m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], color2 if m.rnd.random() < 0.28 else color, bevel=0.03, vary=0.13)
        m.pop()
    return m


@model((10, 8), (-42, 6), (-42, 24))
def Clock_Tower():
    """The highest thing on the mountain. Its clock has stopped at five to twelve, and nobody rings the bell."""
    m = Model("Clock_Tower", 47)
    m.box((0, 9, 0.3), (4.36, 18, 4.36), mix("wall2", "wall", 0.25), bevel=0, crooked=0, vary=0)
    m.split(1.7)
    # strong corners
    y, i = 1.6, 0
    while y < 17.9:
        h = min(m.r(0.98, 1.28), 18.0 - y)
        if 18.0 - y - h < 0.4:
            h = 18.0 - y
        for cx, cz in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            long_x = (i + (cx * cz > 0)) % 2 == 0
            wx, wz = (1.05, 0.62) if long_x else (0.62, 1.05)
            m.box((cx * (2.27 - wx / 2), y + h / 2, 0.3 + cz * (2.27 - wz / 2)), (wx, h - 0.03, wz), "stone" if m.rnd.random() < 0.7 else "stone2", bevel=0.06, crooked=0.02, vary=0.09)
        y += h
        i += 1
    # the plaster fell off here and there, and one crack
    for side, x, yy, w, hh in ((0, 0.45, 6.2, 1.0, 0.5), (0, -0.55, 5.6, 0.8, 0.45), (0, 0.2, 10.9, 0.9, 0.5), (1, -0.2, 8.2, 1.0, 0.5), (1, 0.55, 7.6, 0.8, 0.45), (1, -0.5, 3.9, 0.9, 0.5), (3, 0.3, 9.4, 1.0, 0.5), (2, 0.1, 7.0, 0.9, 0.5)):
        m.push((0, 0, 0.3), (0, -90 * side, 0)).box((x, yy, -2.19), (w, hh, 0.14), "stone", bevel=0.045, crooked=0.025).pop()
    for side, yy in ((0, 8.3), (1, 11.3), (0, 12.2), (1, 5.6)):  # narrow windows, always dark
        m.push((0, 0, 0.3), (0, -90 * side, 0))
        x = -0.35 if yy < 9 else 0.45
        m.box((x, yy, -2.19), (0.42, 1.25, 0.06), "shadow", bevel=0)
        for dx in (-0.31, 0.31):
            m.box((x + dx, yy, -2.22), (0.20, 1.35, 0.22), "stone2", bevel=0.04, crooked=0.02)
        m.box((x, yy + 0.77, -2.24), (0.95, 0.24, 0.28), "stone2", bevel=0.05, crooked=0.02).box((x, yy - 0.75, -2.27), (0.92, 0.18, 0.36), "stone2", bevel=0.04, crooked=0.02)
        m.pop()
    # the two clocks
    dial, dark = mix("cloth", "wall", 0.25), mix("shadow", "roof", 0.25)
    for at, yaw, gone in (((0, 15.2, -1.95), 0, 7), ((2.25, 15.2, 0.3), -90, 2)):
        m.push(at, (0, yaw, 0))
        m.lathe((0, 0, 0.02), [(1.66, 0), (1.66, 0.10), (1.38, 0.105), (0.8, 0.11), (0, 0.11)], dial, sides=20, rot=(-90, 0, 0), vary=0.01, facevary=0)
        for k in range(12):
            a0, a1 = k * 30 + 1.2, k * 30 + 28.8
            v = []
            for z in (-0.24, 0.10):
                for a, r in ((a0, 1.55), (a1, 1.55), (a1, 1.98), (a0, 1.98)):
                    v.append((math.cos(math.radians(a)) * r, math.sin(math.radians(a)) * r, z + m.r(-0.02, 0.02)))
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2" if k % 3 else "stone", bevel=0.05, vary=0.07)
        for k in range(1, 13):
            if k == gone:
                continue
            a = math.radians(90 - k * 30)
            big = k % 3 == 0
            m.push((math.cos(a) * 1.30, math.sin(a) * 1.30, -0.11), (0, 0, math.degrees(a) - 90)).box((0, 0, 0), (0.15 if big else 0.09, 0.34 if big else 0.22, 0.05), dark, bevel=0, crooked=0).pop()
        for deg, l, w in ((357.5, 0.86, 0.20), (330, 1.28, 0.14)):  # five to twelve
            m.push((0, 0, 0), (0, 0, -deg))
            plate(m, [(-w * 0.35, -0.24), (w * 0.35, -0.24), (w * 0.8, l * 0.62), (0, l), (-w * 0.8, l * 0.62)], -0.20, -0.14, dark, vary=0)
            m.pop()
        m.lathe((0, 0, -0.13), [(0.15, 0), (0.12, 0.10), (0, 0.12)], IRON, sides=10, rot=(-90, 0, 0))
        # a nest on the frame of the clock
        if yaw == 0:
            m.lathe((0.95, 1.72, -0.12), [(0.12, 0), (0.30, 0.10), (0.26, 0.18), (0, 0.08)], mix("hay", "wood", 0.45), sides=9, wobble=0.12)
        m.pop()
    # the wide head on wooden brackets
    for side in range(4):
        m.push((0, 0, 0.3), (0, 90 * side, 0))
        for x in (-1.75, -0.6, 0.6, 1.75):
            m.log((x, 17.05, -2.20), (x, 17.98, -2.68), 0.16, BARK, sides=4, bevel=0.03)
        m.box((0, 18.12, -2.62), (5.6, 0.30, 0.36), BARK2, bevel=0.05, crooked=0.02)
        n = 5
        for k in range(n):  # a skirt of roof boards
            u0, u1 = -1 + 2 * k / n, -1 + 2 * (k + 1) / n
            v = [(u0 * 3.05 + 0.015, 18.20 + m.r(-0.05, 0.03), -3.05), (u1 * 3.05 - 0.015, 18.20, -3.05), (u1 * 2.0 - 0.015, 19.08, -1.95), (u0 * 2.0 + 0.015, 19.08, -1.95)]
            v += [(p[0], p[1] + 0.15, p[2]) for p in v]
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "roof" if k % 3 else "roof2", bevel=0.035, vary=0.12)
        # the belfry: open on four sides
        m.box((-1.72, 20.2, -1.72), (0.46, 2.5, 0.46), BARK2, bevel=0.05, crooked=0.02)
        m.box((0, 19.32, -1.78), (3.1, 0.50, 0.22), mix("wood2", "wall2", 0.3), bevel=0.04, crooked=0.02)
        m.log((-1.55, 20.55, -1.78), (-0.85, 21.25, -1.78), 0.11, BARK, sides=4, bevel=0.02).log((1.55, 20.55, -1.78), (0.85, 21.25, -1.78), 0.11, BARK, sides=4, bevel=0.02)
        m.box((0, 21.36, -1.80), (4.0, 0.30, 0.36), BARK, bevel=0.05, crooked=0.02)
        m.pop()
    m.box((0, 18.9, 0.3), (3.9, 0.3, 3.9), BARK, bevel=0)
    m.box((0, 21.3, 0.3), (3.6, 0.2, 3.6), mix("shadow", "wood", 0.5), bevel=0)
    m.log((-1.7, 21.0, 0.3), (1.7, 21.0, 0.3), 0.14, BARK, sides=6, bevel=0.02)
    m.lathe((0.05, 19.72, 0.3), [(0.78, 0), (0.74, 0.10), (0.56, 0.42), (0.46, 0.86), (0.28, 1.08), (0, 1.14)], mix("rust", "metal", 0.45), sides=12, rot=(0, 0, 3), smooth=False)
    m.ball((0.05, 19.72, 0.3), (0.15, 0.18, 0.15), IRON, detail=1)
    m.push((0, 0, 0.3))
    spire(m, 2.62, 21.5, 6.2, 5, lean=(0.34, 0.10))
    # on the tip turns a little bus instead of a rooster
    m.log((0.33, 27.2, 0.10), (0.36, 28.75, 0.10), 0.05, IRON, r1=0.03, sides=6, bevel=0)
    m.push((0.36, 28.35, 0.10), (0, 24, 0))
    v = [(-0.62, 0), (0.62, 0), (0.64, 0.34), (0.50, 0.56), (-0.58, 0.56), (-0.64, 0.34)]
    plate(m, v, -0.035, 0.035, IRON)
    for x in (-0.38, -0.02, 0.34):
        m.box((x, 0.36, 0), (0.24, 0.18, 0.085), "shadow", bevel=0)
    for x in (-0.36, 0.36):
        plate(m, [(x + math.cos(a * math.pi / 4) * 0.15, -0.02 + math.sin(a * math.pi / 4) * 0.15) for a in range(8)], -0.05, 0.05, IRON)
    m.pop()
    m.pop()
    return done(m, 1.5, 0.5, ground=None, rays=22)


@model((14, 10), (-45, 24))
def Tower_Foot():
    """Here lived the man who opened the gate in the morning. (0, 0, 0) is the middle of the tower on the ground."""
    m = Model("Tower_Foot", 48)
    m.box((3.0, 1.2, 0), (13.1, 3.36, 5.9), mix("wall2", "wall", 0.4), bevel=0, crooked=0, vary=0)
    m.split(1.5)
    holes = lambda x, y: abs(x - 3.6) < 0.95 and y < 2.4
    for (at, yaw, w) in (((-3.6, 0, -3.0), 0, 13.2), ((9.6, 0, -3.0), -90, 6.0), ((-3.6, 0, 3.0), 90, 6.0)):
        m.push(at, (0, yaw, 0))
        relief(m, w, -0.5, 0.85, 0.62, "stone", out=0.09, bevel=0.06, lay=1.9, skip=(lambda x, y: abs(x - 3.6) < 1.0) if yaw == 0 else None)
        for k in range(4):  # corners
            for x, s in ((0, 1), (w, -1)):
                l = 0.75 if (k + (s > 0)) % 2 else 0.45
                m.box((x + s * l / 2 - s * 0.03, 1.05 + k * 0.45, 0.05), (l, 0.42, 0.24), "stone2" if k % 2 else "stone", bevel=0.05, crooked=0.02)
        for x, y in ((6.1, 2.1), (8.4, 1.2), (11.9, 2.2)) if yaw == 0 else ((2.2, 1.9), (4.1, 1.4)):
            m.box((x, y, -0.02), (m.r(0.6, 0.9), 0.36, 0.12), "stone", bevel=0.045, crooked=0.025)
        m.pop()
    # the flat roof with a lip of boards
    for i in range(12):
        x = -3.6 + (i + 0.5) * 1.1
        m.box((x, 2.80, 0), (1.07, 0.20, 6.1), "roof" if i % 4 else "roof2", bevel=0.03, crooked=0.012, vary=0.10)
        m.box((x, 2.72, -3.16), (1.07, 0.32, 0.20), "roof2" if i % 5 == 2 else "roof", rot=(-14, 0, 0), bevel=0.035, crooked=0.015, vary=0.10)
    for i in range(5):
        m.box((9.76, 2.72, -2.4 + i * 1.2), (0.20, 0.32, 1.17), "roof", rot=(0, 0, -14), bevel=0.035, crooked=0.015, vary=0.10)
    # the door, its lintel, the step, the nail for the big key
    m.box((0, 1.2, -3.04), (1.30, 2.36, 0.10), "shadow", bevel=0)
    for i in range(4):
        m.box((-0.47 + i * 0.313, 1.17, -3.09), (0.30, 2.30, 0.10), BARK2, bevel=0.025, crooked=0.01, vary=0.10)
    for y in (0.55, 1.75):
        m.box((-0.05, y, -3.16), (1.05, 0.15, 0.05), IRON, bevel=0.015)
    m.lathe((0.44, 1.15, -3.15), [(0.09, 0), (0.09, 0.07), (0, 0.09)], IRON, sides=8, rot=(-90, 0, 0))
    for s in (-1, 1):
        for k, hh in enumerate((0.85, 0.75, 0.8)):
            m.box((s * 0.85, 0.42 + k * 0.80, -3.07), (0.42 if k % 2 else 0.34, hh - 0.03, 0.34), "stone2" if k % 2 else "stone", bevel=0.05, crooked=0.02)
    m.box((0, 2.52, -3.10), (2.15, 0.30, 0.40), "stone2", rot=(0, 0, 1), bevel=0.06, crooked=0.02)
    m.box((0, 0.06, -3.42), (1.9, 0.22, 0.80), "stone2", bevel=0.06, crooked=0.03)
    m.log((1.32, 1.72, -3.02), (1.32, 1.76, -3.26), 0.03, IRON, sides=5, bevel=0)
    m.lathe((1.32, 1.58, -3.20), [(0.09, -0.02), (0.15, 0.0), (0.09, 0.02)], "metal", sides=9, rot=(90, 0, 0))
    m.box((1.32, 1.22, -3.20), (0.06, 0.46, 0.05), "metal", bevel=0).box((1.41, 1.06, -3.20), (0.16, 0.14, 0.05), "metal", bevel=0)
    # two dark windows with shutters, one hangs on one hinge
    for x, bad in ((3.8, False), (7.0, True)):
        m.box((x, 1.70, -3.02), (1.02, 0.80, 0.10), mix("shadow", "giant", 0.3), bevel=0)
        m.box((x, 1.70, -3.10), (0.08, 0.80, 0.06), BARK, bevel=0).box((x, 1.72, -3.10), (1.0, 0.08, 0.06), BARK, bevel=0)
        for s in (-1, 1):
            m.box((x + s * 0.55, 1.70, -3.08), (0.12, 0.94, 0.16), BARK, bevel=0.025)
            tilt = -9 if bad and s > 0 else 0
            m.push((x + s * 0.90, 1.70 - (0.08 if tilt else 0), -3.10), (0, 0, tilt))
            for k in range(2):
                m.box((-0.13 + k * 0.27, 0, 0), (0.255, 0.92, 0.07), mix("plum", "roof2", 0.4), bevel=0.02, crooked=0.01)
            for yy in (-0.28, 0.28):
                m.box((0, yy, -0.05), (0.50, 0.09, 0.05), BARK2, bevel=0.012)
            m.pop()
        m.box((x, 2.18, -3.08), (1.30, 0.14, 0.18), BARK, bevel=0.03).box((x, 1.20, -3.12), (1.36, 0.14, 0.28), "stone2", bevel=0.04)
    # his chair, still outside
    chair(m, (1.95, 0, -3.62), 176, mix(BARK2, "hay", 0.15), cushion=mix("plum", "wall", 0.3))
    tuft(m, (5.3, 0, -3.2), 0.36), tuft(m, (8.9, 0, -3.25), 0.42), tuft(m, (-2.4, 0, -3.2), 0.36)
    return done(m, 1.0, 0.5, rays=22)


# -------------------------------------------------------------------- the square and the graves
STATUE = mix("stone2", "path", 0.45)


@model((14, 10), (-50, 12), (160, 12))
def Statue():
    """Somebody who once waved goodbye, with a suitcase. The head lies in the grass."""
    m = Model("Statue", 51)
    m.box((0, 0.16, 0), (2.2, 0.62, 2.2), "stone", bevel=0.09, crooked=0.03)
    m.box((0, 0.92, 0), (1.92, 1.02, 1.92), mix("stone", "stone2", 0.3), bevel=0.08, crooked=0.025)
    m.box((0, 1.60, 0), (2.18, 0.40, 2.18), "stone2", bevel=0.09, crooked=0.03)
    for x, z in ((-0.55, 0), (0.55, 0)):
        pass
    m.box((0, 0.95, -0.965), (1.15, 0.52, 0.06), IRON, rot=(0, 0, -2), bevel=0.02)
    for k, w in enumerate((0.8, 0.55)):
        m.box((-0.06 if k else 0, 1.05 - k * 0.2, -1.0), (w, 0.07, 0.02), mix("metal", "stone2", 0.6), rot=(0, 0, -2), bevel=0, crooked=0)
    turf(m, [(0.45, -1.10), (1.10, -1.10), (1.10, -0.35), (0.7, -0.5)], 1.80, hang=0.32)
    m.push((0, 1.80, 0), (0, -14, 0))
    c = STATUE
    for s in (-1, 1):
        m.box((s * 0.21, 0.10, -0.05), (0.32, 0.22, 0.52), c, bevel=0.06, crooked=0.02)
        m.box((s * 0.20, 0.44, 0.02), (0.30, 0.66, 0.34), c, bevel=0.06, crooked=0.02)
    # a long coat, blown to one side by the wind of a bus that drove away
    m.hull([(-0.52, 0.52, -0.32), (0.56, 0.56, -0.34), (0.72, 0.50, 0.40), (-0.46, 0.50, 0.38), (-0.42, 1.05, -0.28), (0.42, 1.05, -0.30), (0.44, 1.05, 0.30), (-0.42, 1.05, 0.28), (-0.52, 1.70, -0.24), (0.52, 1.72, -0.24), (0.52, 1.72, 0.26), (-0.52, 1.70, 0.24), (-0.30, 1.90, -0.18), (0.30, 1.92, -0.18), (0.30, 1.92, 0.18), (-0.30, 1.90, 0.18)], c, bevel=0.07)
    m.box((0.02, 1.02, 0), (0.98, 0.13, 0.70), mix(c, "stone", 0.7), bevel=0.03, crooked=0.02)
    for y in (0.78, 1.28, 1.52):
        m.box((0.05, y, -0.33 if y < 1 else -0.29), (0.08, 0.08, 0.06), mix(c, "stone", 0.8), bevel=0.015)
    m.push((0.03, 1.94, 0), (8, 20, 6)).box((0, 0, 0), (0.34, 0.18, 0.32), c, bevel=0.03, crooked=0.05).pop()
    m.log((-0.52, 1.66, 0), (-0.72, 0.90, -0.04), 0.17, c, r1=0.13, sides=7, bevel=0.04)
    m.box((-0.73, 0.80, -0.05), (0.18, 0.20, 0.22), c, bevel=0.05)
    m.box((-0.74, 0.36, -0.06), (0.26, 0.52, 0.80), mix(c, "stone", 0.55), rot=(2, 0, 0), bevel=0.06, crooked=0.02)  # the suitcase
    m.box((-0.74, 0.68, -0.06), (0.08, 0.12, 0.30), mix(c, "stone", 0.55), bevel=0.02)
    for z in (-0.28, 0.16):
        m.box((-0.74, 0.36, z), (0.29, 0.54, 0.07), mix(c, "stone2", 0.6), rot=(2, 0, 0), bevel=0.015)
    m.log((0.50, 1.64, 0), (0.82, 2.16, -0.02), 0.17, c, r1=0.15, sides=7, bevel=0.04)
    m.log((0.80, 2.10, -0.02), (0.86, 2.66, -0.06), 0.15, c, r1=0.12, sides=7, bevel=0.04)
    m.box((0.87, 2.80, -0.07), (0.30, 0.30, 0.14), c, rot=(0, 10, -6), bevel=0.05)
    for k in range(3):
        m.box((0.78 + k * 0.095, 2.99 - abs(k - 1) * 0.03, -0.07), (0.085, 0.20, 0.11), c, rot=(0, 0, 8 - k * 9), bevel=0.03)
    m.box((0.68, 2.80, -0.07), (0.18, 0.09, 0.10), c, rot=(0, 0, -28), bevel=0.03)
    m.pop()
    tuft(m, (-1.15, 0, -0.9), 0.36), tuft(m, (1.18, 0, 0.6), 0.40)
    return done(m, 0.8, 0.5)


@model((10, 14), (-60, 16))
def Statue_Head():
    """It looks up at the clock now. Its face still smiles. (0, 0, 0) is the ground."""
    m = Model("Statue_Head", 52)
    m.push((0, 0.34, 0), (26, 0, 14))
    m.ball((0, 0.02, 0), (0.42, 0.44, 0.40), STATUE, detail=2, smooth=False, facevary=0.03)
    m.box((0, -0.02, -0.41), (0.11, 0.17, 0.10), STATUE, bevel=0.03)
    for s in (-1, 1):
        m.lathe((s * 0.16, 0.07, -0.375), [(0.05, 0), (0.05, 0.035), (0, 0.035)], "shadow", sides=8, rot=(-90, 0, 0), vary=0)
        m.box((s * 0.16, 0.17, -0.37), (0.14, 0.045, 0.06), mix(STATUE, "stone", 0.7), rot=(0, 0, s * 10), bevel=0.012)
    for x, r in ((-0.12, -28), (0.0, 0), (0.12, 28)):
        m.box((x, -0.185 + abs(x) * 0.3, -0.375 + abs(x) * 0.12), (0.13, 0.04, 0.05), "shadow", rot=(0, 0, r), bevel=0, crooked=0)
    m.lathe((0, 0.17, 0), [(0.60, 0.0), (0.61, 0.06), (0.41, 0.10), (0.37, 0.36), (0.31, 0.42), (0, 0.40)], mix(STATUE, "stone", 0.6), sides=11, wobble=0.03)
    m.lathe((0, 0.25, 0), [(0.42, 0.0), (0.415, 0.09)], mix(STATUE, "stone2", 0.6), sides=11)
    m.pop()
    for i in range(3):
        m.rock((-0.52 + i * 0.13, 0.03, 0.30 + i * 0.16), (0.2, 0.14, 0.16), STATUE, points=10, bevel=0.01)
    tuft(m, (0.42, 0, -0.22), 0.34), tuft(m, (-0.45, 0, -0.18), 0.30)
    return done(m, 0.4, 0.5)


@family(["Grave_a", "Grave_b", "Grave_c", "Grave_d"], (14, 12))
def grave(m, kind):
    """A stone 0.95 x 1.7 x 0.3 m. (0, 0, 0) is the middle of its block, the ground is 0.1 m above its lower edge."""
    c = {"a": "stone", "b": mix("stone", "stone2", 0.4), "c": mix("stone", "rock", 0.3), "d": "stone"}[kind]
    w, top = 0.475, 0.85
    if kind == "a":  # round shoulders
        pts = [(-w, -top)] + [(w, -top), (w, 0.55), (0.42, 0.74), (0.26, 0.86), (0, 0.92), (-0.26, 0.86), (-0.42, 0.74), (-w, 0.55)]
    elif kind == "b":  # a little roof
        pts = [(-w, -top), (w, -top), (w, 0.72), (0, 0.98), (-w, 0.72)]
    elif kind == "c":  # broken at one corner
        pts = [(-w, -top), (w, -top), (w, 0.62), (0.30, 0.78), (0.12, 0.76), (-0.05, 0.90), (-w, 0.86)]
    else:
        pts = [(-w, -top), (w, -top), (w, 0.80), (0.36, 0.86), (-0.36, 0.86), (-w, 0.80)]
    m.add([(x, y, -0.15) for x, y in pts] + [(x, y, 0.15) for x, y in pts], [tuple(range(len(pts))), tuple(range(2 * len(pts) - 1, len(pts) - 1, -1))] + [(i, (i + 1) % len(pts), len(pts) + (i + 1) % len(pts), len(pts) + i) for i in range(len(pts))], c, bevel=0.05, vary=0.03)
    dark = mix("shadow", c, 0.35)
    if kind == "b":
        for s in (-1, 1):
            m.box((s * 0.28, 0.93, 0), (0.70, 0.11, 0.46), "stone2", rot=(0, 0, -s * 28), bevel=0.03)
        rows, y0 = (0.44, 0.30), 0.10
        m.lathe((0, 0.40, -0.155), [(0.15, 0), (0.15, 0.02), (0.10, 0.02), (0.10, 0.0)], dark, sides=10, rot=(-90, 0, 0))
    elif kind == "a":  # one who drove a bus
        rows, y0 = (0.46, 0.34), 0.05
        plate(m, [(-0.21, 0.34), (0.21, 0.34), (0.215, 0.46), (0.17, 0.55), (-0.19, 0.55), (-0.215, 0.46)], -0.168, -0.14, dark)
        for x in (-0.12, 0.12):
            m.lathe((x, 0.34, -0.14), [(0.055, 0), (0.055, 0.035), (0, 0.035)], dark, sides=8, rot=(-90, 0, 0))
    elif kind == "c":
        rows, y0 = (0.52, 0.52, 0.30), 0.30
        m.box((0.40, -0.70, -0.42), (0.30, 0.20, 0.22), c, rot=(10, 30, 20), bevel=0.04)
    else:  # a leaf, and something somebody left here
        rows, y0 = (0.40,), 0.05
        plate(m, [(0, 0.28), (0.13, 0.42), (0.10, 0.56), (0, 0.68), (-0.10, 0.56), (-0.13, 0.42)], -0.168, -0.14, dark)
        m.box((0, 0.44, -0.17), (0.025, 0.30, 0.02), c, bevel=0)
        m.box((0, -0.62, -0.10), (1.10, 0.26, 0.52), "stone2", bevel=0.05, crooked=0.02)
    for i, l in enumerate(rows):
        m.box((m.r(-0.02, 0.02), y0 - i * 0.14, -0.155), (l, 0.055, 0.03), dark, rot=(0, 0, m.r(-1.5, 1.5)), bevel=0, crooked=0.004)
    tuft(m, (-0.42, -0.75, -0.22), 0.28, 4), tuft(m, (0.36, -0.75, 0.22), 0.26, 4)
    done(m, 0.5, 0.45, ground=-0.75)


@family(["Grave_Mound_a", "Grave_Mound_b"], (14, 30))
def grave_mound(m, kind):
    """0.95 x 1.6 m, low. Somebody put flowers here once."""
    m.hull([(x * 0.46, 0.0, z * 0.78) for x in (-1, 1) for z in (-1, 1)] + [(x * 0.34, 0.17 + m.r(-0.02, 0.02), z * 0.60) for x in (-1, 1) for z in (-1, 0, 1)], mix("ground", "grass2", 0.45), bevel=0.05, vary=0.06, facevary=0.04)
    for i, (x, z) in enumerate(((-0.45, -0.60), (-0.48, -0.1), (-0.46, 0.42), (0.46, -0.5), (0.47, 0.05), (0.45, 0.55), (0.0, -0.80))):
        if (i + (kind == "b") * 3) % 7 != 2:
            m.box((x, 0.05, z), (0.22, 0.17, 0.30), "stone" if i % 2 else "stone2", bevel=0.035, crooked=0.03, rot=(0, m.r(-14, 14) + (90 if z < -0.7 else 0), 0))
    if kind == "a":
        m.lathe((0.05, 0.13, 0.42), [(0.06, 0), (0.09, 0.12), (0.07, 0.17), (0.055, 0.17), (0, 0.05)], "metal", sides=8)
        for a, l, c in ((0.4, 0.34, "plum"), (2.4, 0.30, "crystal"), (4.4, 0.26, "plum")):
            tip = (0.05 + math.cos(a) * 0.12, 0.25 + l * 0.6, 0.42 + math.sin(a) * 0.12)
            m.log((0.05, 0.25, 0.42), tip, 0.014, "grass2", sides=4, bevel=0)
            m.ball(tip, (0.055, 0.045, 0.055), mix(c, "wall", 0.35), detail=1, smooth=False)
    else:
        for x, z, s in ((-0.12, -0.2, 0.26), (0.14, 0.28, 0.30)):
            tuft(m, (x, 0.14, z), s, 4, "grass")
    done(m, 0.4, 0.45)


@model((12, 14), (-42, 24), (150, 20))
def Chapel():
    """Its roof fell in long ago. The bench for the last prayer is an altar with a burned candle. Middle of the floor."""
    m = Model("Chapel", 54)
    wall = dict(color="wall2", row=0.72, bevel=0.07, back=mix("shadow", "wall2", 0.35))
    m.masonry(-2.6, 2.6, -0.4, 4.6, 1.5, 2.1, **wall)
    # gable, in steps
    y, half = 4.6, 2.6
    while y < 6.72:
        h = 0.71
        w0, w1 = half * (6.8 - y) / 2.2, max(0.06, half * (6.8 - y - h) / 2.2)
        n = max(1, round(2 * w0 / 1.3))
        for i in range(n):
            a, b = -1 + 2 * i / n, -1 + 2 * (i + 1) / n
            v = []
            for z in (1.49, 2.11):
                v += [(a * w0 + 0.015, y + 0.015, z), (b * w0 - 0.015, y + 0.015, z), (b * w1 - 0.015, y + h - 0.015, z), (a * w1 + 0.015, y + h - 0.015, z)]
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "wall2", bevel=0.06, vary=0.09)
        y += h
    m.add([(-2.3, 4.5, 1.62), (2.3, 4.5, 1.62), (0, 6.5, 1.62), (-2.3, 4.5, 1.98), (2.3, 4.5, 1.98), (0, 6.5, 1.98)], [(0, 1, 2), (3, 5, 4)], mix("shadow", "wall2", 0.35), vary=0)
    for s in (-1, 1):  # coping stones
        for i in range(4):
            t0, t1 = i / 4, (i + 1) / 4
            m.push((s * (2.72 - 2.72 * (t0 + t1) / 2), 4.72 + 2.28 * (t0 + t1) / 2, 1.8), (0, 0, -s * 40)).box((0, 0, 0), (0.86, 0.20, 0.82), "stone2", bevel=0.05, crooked=0.025).pop()
    m.masonry(2.0, 2.6, -0.4, 2.6, -2.1, 1.5, **wall)
    m.masonry(-2.6, -2.0, -0.4, 1.3, -0.9, 1.5, **wall)
    m.masonry(1.0, 2.0, -0.4, 2.9, -2.1, -1.5, **wall)
    m.masonry(-2.6, -1.1, -0.4, 1.0, -2.1, -1.5, **wall)
    for x, y, z, w, d, r in ((2.3, 2.72, -0.9, 0.72, 0.9, 6), (2.3, 2.70, 0.5, 0.70, 0.7, -8), (-2.3, 1.42, 0.7, 0.72, 0.9, 9), (1.45, 3.02, -1.8, 0.8, 0.72, -5), (-1.9, 1.10, -1.8, 0.9, 0.70, 7)):
        m.box((x, y, z), (w, 0.26, d), "stone2", rot=(m.r(-3, 3), r, m.r(-3, 3)), bevel=0.06, crooked=0.03)
    # the round window without glass: behind it only the dark
    m.lathe((0, 4.9, 1.47), [(0.72, 0), (0, 0.01)], mix("shadow", "giant", 0.3), sides=16, rot=(-90, 0, 0), vary=0)
    for k in range(9):
        a0, a1 = k * 40 + 1.5, k * 40 + 38.5
        v = [(math.cos(math.radians(a)) * r, 4.9 + math.sin(math.radians(a)) * r, z) for z in (1.34, 1.56) for a, r in ((a0, 0.68), (a1, 0.68), (a1, 1.0), (a0, 1.0))]
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2", bevel=0.045, vary=0.08)
    m.box((0, 4.9, 1.42), (0.09, 1.36, 0.10), "stone2", bevel=0.02).box((0.33, 4.9, 1.42), (0.66, 0.09, 0.10), "stone2", bevel=0.02)
    # altar
    m.box((0, 0.36, 0.8), (1.45, 0.86, 0.58), "stone", bevel=0.06, crooked=0.02)
    m.box((0, 0.84, 0.8), (1.80, 0.17, 0.76), "stone2", bevel=0.05, crooked=0.02)
    m.lathe((-0.45, 0.92, 0.78), [(0.12, 0), (0.10, 0.03), (0.05, 0.05), (0.055, 0.17), (0.03, 0.19), (0, 0.17)], mix("hay", "stone2", 0.5), sides=8)
    m.lathe((0.38, 0.92, 0.80), [(0.08, 0), (0.12, 0.14), (0.08, 0.20), (0, 0.10)], mix("plum", "stone", 0.4), sides=8)
    for a in (0.5, 2.3, 4.2):
        m.log((0.38, 1.08, 0.80), (0.38 + math.cos(a) * 0.24, 1.20, 0.80 + math.sin(a) * 0.16), 0.014, "hay", sides=4, bevel=0)
    # what is left of the roof
    m.push((-0.6, 0.5, -0.6), (-16, 24, 0)).box((0, 0, 0), (0.24, 0.24, 3.0), BARK2, bevel=0.05, crooked=0.02, edge=CUT).pop()
    m.push((2.0, 3.0, 0.1), (0, 0, 32)).box((0, 0, 0), (1.3, 0.20, 0.22), BARK2, bevel=0.04, crooked=0.02, edge=CUT).pop()
    m.push((1.2, 0.10, -0.2), (3, 48, 0)).box((0, 0, 0), (0.20, 0.18, 1.5), BARK, bevel=0.04, crooked=0.02, edge=CUT).pop()
    for x, z, s in ((-1.5, 0.2, 0.36), (-1.25, 0.55, 0.24), (1.5, -1.0, 0.30), (-1.4, -1.15, 0.28)):
        m.rock((x, s * 0.25, z), (s * 1.2, s * 0.8, s), "wall2", points=11, bevel=0.02, rot=(0, m.r(0, 90), 0))
    turf(m, [(-2.62, -0.6), (-1.98, -0.6), (-1.96, 0.3), (-2.6, 0.35)], 1.36, hang=0.36)
    turf(m, [(-2.62, 1.48), (-1.5, 1.46), (-1.9, 2.14), (-2.62, 2.14)], 4.66, hang=0.45)
    tuft(m, (-0.5, 0, 1.25), 0.34), tuft(m, (2.75, 0, -1.4), 0.40), tuft(m, (-1.0, 0, -2.2), 0.34), tuft(m, (1.7, 0, 1.2), 0.36)
    return done(m, 1.0, 0.5, rays=22)


@model((14, 8), (-60, 10))
def Dead_Tree():
    """(0, 0, 0) is the middle of its trunk, 2.5 m above the ground. Three ribbons, each for a wish."""
    m = Model("Dead_Tree", 55)
    m.log((0, -2.7, 0), (0.06, 1.2, 0), 0.46, BARK2, r1=0.36, sides=8, bevel=0.04, rings=3, bend=0.05, facevary=0.07)
    for i in range(5):
        m.push((0, -2.45, 0))
        root(m, i * 1.26 + 0.2, 0.42, m.r(0.75, 1.05), m.r(0.45, 0.7), 0.17, BARK2)
        m.pop()
    limbs = [((0.05, 1.0, 0), (-0.95, 2.35, 0.1), 0.26), ((0.05, 0.9, 0), (0.75, 2.75, -0.1), 0.28), ((0.0, 0.2, 0), (0.95, 0.95, 0.35), 0.17), ((-0.1, -0.35, 0), (-0.85, 0.35, -0.3), 0.15)]
    for a, b, r in limbs:
        m.log(a, b, r, BARK2, r1=r * 0.55, sides=7, bevel=0.025, rings=2, bend=0.10, cut=CUT if r < 0.2 else None)
    for a, b, r in (((-0.95, 2.35, 0.1), (-1.75, 2.85, 0.25), 0.14), ((-0.85, 2.2, 0.1), (-0.95, 3.35, -0.2), 0.13), ((0.75, 2.75, -0.1), (1.55, 3.55, 0.0), 0.15), ((0.72, 2.6, -0.1), (0.25, 3.75, 0.2), 0.14), ((1.2, 3.2, -0.05), (1.95, 3.25, 0.25), 0.08)):
        m.log(a, b, r, BARK2, r1=r * 0.4, sides=6, bevel=0.015, bend=0.08, rings=2)
    m.lathe((-0.98, 2.42, 0.08), [(0.14, 0), (0.34, 0.12), (0.30, 0.20), (0, 0.10)], mix("hay", "wood", 0.4), sides=9, wobble=0.1)  # an empty nest
    for (x, y, z), c, l in (((0.62, 0.72, 0.22), "plum", 0.55), ((-0.62, 0.12, -0.22), "grass2", 0.45), ((1.75, 3.2, 0.18), "wall", 0.5)):
        c = mix(c, "wall", 0.3)
        m.box((x, y, z), (0.13, 0.13, 0.13), c, bevel=0)
        for s in (-1, 1):
            plate(m, [(x + s * 0.02, y), (x + s * 0.10, y), (x + s * 0.16, y - l), (x + s * 0.05, y - l + 0.05)], z - 0.01, z + 0.01, c)
    tuft(m, (0.6, -2.5, -0.5), 0.40), tuft(m, (-0.65, -2.5, -0.3), 0.36)
    return done(m, 0.8, 0.5, ground=-2.5)


# -------------------------------------------------------------------- the old cable car
@model((-30, 14), (140, 10))
def Cable_Car_Station():
    """From here one could float to the other mountain. (0, 0, 0) is between the masts on the platform."""
    m = Model("Cable_Car_Station", 57)
    n = 20
    for i in range(n):
        x0, x1 = -4 + 12 * i / n, -4 + 12 * (i + 1) / n
        a, b = -3.2 - max(0, m.r(-0.05, 0.1)), 3.2 + max(0, m.r(-0.05, 0.1))
        m.box(((x0 + x1) / 2, -0.10 + m.r(-0.012, 0.004), (a + b) / 2), (x1 - x0 - 0.03, 0.20, b - a), BARK2 if m.rnd.random() < 0.8 else mix(BARK2, "hay", 0.3), bevel=0.03, crooked=0.012, vary=0.11)
    for z in (-2.9, 0, 2.9):
        m.box((2, -0.38, z), (12.0, 0.36, 0.34), BARK, bevel=0.05, crooked=0.02, edge=CUT)
    for x in (-3.4, 0.0, 3.6, 7.5):
        m.box((x, -0.70, 0), (0.34, 0.34, 6.3), BARK, bevel=0.05, crooked=0.02, edge=CUT)
    for x in (4.1, 5.9):
        for z in (-2.6, 2.6):
            m.push((x, -5.9, z), (0, 0, -18)).box((0, 0, 0), (0.42, 11.2, 0.42), BARK, bevel=0.06, crooked=0.03).pop()
    for z in (-2.6, 2.6):
        m.log((2.6, -4.2, z), (6.6, -4.2, z), 0.16, BARK2, sides=6, bevel=0.03, cut=CUT)
        m.log((2.3, -8.2, z), (6.2, -1.2, z), 0.13, BARK2, sides=6, bevel=0.03, cut=CUT)
    for z in (-2.4, 2.4):  # the masts
        m.box((0, 4.5, z), (0.72, 9.6, 0.72), BARK2, bevel=0.07, crooked=0.02, edge=CUT)
        m.box((0, 0.16, z), (1.0, 0.36, 1.0), "stone", bevel=0.07, crooked=0.03)
        for y in (2.6, 6.6):
            m.box((0, y, z), (0.80, 0.24, 0.80), IRON, bevel=0.03)
        m.log((0, 6.9, z), (0, 8.7, z - math.copysign(1.5, z)), 0.15, BARK, sides=4, bevel=0.03)
        m.log((-0.1, 5.0, z), (-1.9, 0.05, z), 0.16, BARK, sides=5, bevel=0.03)
    m.box((0, 9.05, 0), (1.0, 0.70, 6.5), BARK2, bevel=0.08, crooked=0.03, edge=CUT)
    for s in (-1, 1):  # a little roof over the wheel
        for i in range(6):
            m.box((s * 0.62, 9.62, -2.95 + i * 1.18), (1.35, 0.13, 1.14), "roof" if (i + s) % 3 else "roof2", rot=(0, m.r(-2, 2), -s * 24), bevel=0.035, crooked=0.02, vary=0.11)
    m.box((0, 9.92, 0), (0.30, 0.16, 7.2), "roof2", bevel=0.04, crooked=0.02)
    # steps of the man who oiled the wheel, and his can
    for i in range(12):
        m.box((-0.46, 0.75 + i * 0.62, -2.4), (0.24, 0.07, 0.42), IRON, bevel=0.015)
    m.lathe((-0.75, 0.0, -2.75), [(0.13, 0), (0.13, 0.20), (0.04, 0.30), (0.03, 0.42), (0, 0.42)], "metal", sides=8)
    # a round sign: the cabin
    m.push((-0.40, 2.05, 2.4), (0, 90, 0))
    m.lathe((0, 0, 0), [(0.42, 0), (0.42, 0.06), (0, 0.06)], mix("grass2", "wall", 0.25), sides=12, rot=(-90, 0, 0))
    m.log((-0.32, 0.20, -0.08), (0.32, 0.28, -0.08), 0.02, "cloth", sides=4, bevel=0)
    m.box((0, 0.12, -0.08), (0.03, 0.22, 0.03), mix("cloth", "wall", 0.4), bevel=0).box((0, -0.08, -0.08), (0.32, 0.24, 0.03), mix("cloth", "wall", 0.4), bevel=0.02)
    m.pop()
    # rope wheel for the hand, coil of rope
    m.lathe((1.2, 0.0, -2.75), [(0.45, 0), (0.48, 0.12), (0.44, 0.24), (0.24, 0.24), (0.22, 0.05)], mix("hay", "wood2", 0.35), sides=12)
    m.lathe((1.25, 0.22, -2.72), [(0.36, 0), (0.39, 0.10), (0.35, 0.18), (0.20, 0.18), (0.18, 0.02)], mix("hay", "wood2", 0.25), sides=12)
    m.split(1.7)
    done(m, 0.8, 0.42, ground=None, rays=20)
    m.part("Wheel", (0, 8.3, 0))
    m.lathe((0, 8.3, 0), [(1.20, -0.13), (1.52, -0.14), (1.44, 0.0), (1.52, 0.14), (1.20, 0.13)], mix("rust", "metal", 0.35), sides=18)
    m.lathe((0, 8.3, 0), [(1.20, 0.13), (1.18, 0.0), (1.20, -0.13)], mix("rust", "shadow", 0.35), sides=18)
    for i in range(5):
        m.push((0, 8.3, 0), (0, i * 72, 0)).box((0.62, 0, 0), (1.25, 0.12, 0.20), mix("rust", "metal", 0.35), bevel=0.02).pop()
    m.lathe((0, 8.3, 0), [(0.26, -0.22), (0.26, 0.22), (0.16, 0.42), (0, 0.42)], IRON, sides=9)
    m.log((0, 8.3, 0), (0, 8.85, 0), 0.12, IRON, sides=8, bevel=0)
    return m.occlude(reach=0.6, strength=0.4)


@model((28, 6), (205, 8))
def Cable_Cabin():
    """It still hangs on its rope, crooked and dark. (0, 0, 0) is the rope."""
    m = Model("Cable_Cabin", 58)
    c, two = mix("grass2", "wall2", 0.30), mix("plum", "wall2", 0.25)
    m.box((0, -0.05, 0), (0.34, 0.34, 1.0), IRON, bevel=0.05)
    for z in (-0.32, 0.32):
        m.lathe((0.0, 0.06, z), [(0.20, -0.09), (0.15, 0), (0.20, 0.09)], "metal", sides=10, rot=(0, 0, 90))
    m.box((0, -0.92, 0), (0.24, 1.75, 0.30), IRON, bevel=0.04)
    m.hull([(x * 1.52, -1.90, z * 2.02) for x in (-1, 1) for z in (-1, 1)] + [(x * 1.45, -1.72, z * 1.95) for x in (-1, 1) for z in (-1, 1)] + [(x * 0.75, -1.44, z * 1.25) for x in (-1, 1) for z in (-1, 1)], "roof", bevel=0.09)
    m.hull([(x * 1.32, y, z * 1.82) for x in (-1, 1) for z in (-1, 1) for y in (-1.92, -3.0)] + [(x * 1.40, y, z * 1.90) for x in (-1, 1) for z in (-1, 1) for y in (-3.05, -3.9)] + [(x * 1.05, -4.52, z * 1.5) for x in (-1, 1) for z in (-1, 1)], c, bevel=0.10)
    dark = mix("shadow", "giant", 0.35)
    m.box((0, -3.34, 0), (2.90, 0.20, 3.92), two, bevel=0.05, crooked=0.015)
    m.box((0, -4.02, 0), (2.92, 0.14, 3.94), two, bevel=0.04, crooked=0.015)
    for s in (-1, 1):
        for z in (-1.0, 0.95):
            m.box((s * 1.36, -2.62, z), (0.07, 1.02, 1.42), dark, bevel=0.04)
            for y in (-2.08, -3.16):
                m.box((s * 1.38, y, z), (0.12, 0.11, 1.62), two, bevel=0.025)
            for dz in (-0.76, 0.76):
                m.box((s * 1.38, -2.62, z + dz), (0.12, 1.14, 0.11), two, bevel=0.025)
        m.box((s * 0.0, -2.62, s * 1.86), (1.9, 1.02, 0.07), dark, bevel=0.04)
        for y in (-2.08, -3.16):
            m.box((0, y, s * 1.88), (2.10, 0.11, 0.12), two, bevel=0.025)
        for dx in (-1.0, 1.0):
            m.box((dx, -2.62, s * 1.88), (0.11, 1.14, 0.12), two, bevel=0.025)
    # a crack in one pane, a number, and a scarf that got caught in the door
    for a, b in (((1.405, -2.3, -1.3), (1.405, -2.7, -0.9)), ((1.405, -2.7, -0.9), (1.405, -2.95, -1.35)), ((1.405, -2.7, -0.9), (1.405, -2.55, -0.45))):
        m.log(a, b, 0.014, mix("cloth", "wall", 0.5), sides=3, bevel=0)
    m.box((0.35, -3.68, -1.90), (0.42, 0.36, 0.05), mix("cloth", "wall", 0.5), bevel=0.03)
    m.box((0.35, -3.68, -1.93), (0.08, 0.24, 0.03), "shadow", bevel=0)
    m.sheet(lambda u, v: (-1.42 - 0.05 * math.sin(v * 7), -3.45 - v * 0.95, -0.2 + u * 0.26 + 0.10 * math.sin(v * 4)), 1, 5, mix("rust", "wall", 0.3), thick=0.025)
    return done(m, 0.8, 0.5, ground=None)


@model((14, 12), (-40, 20))
def Ticket_Booth():
    """'Back in five minutes' hangs in the window since then. (0, 0, 0) is the middle of its floor."""
    m = Model("Ticket_Booth", 59)
    w = mix("wall2", "wood2", 0.35)
    m.box((0, 1.18, 0), (1.62, 2.36, 1.22), "shadow", bevel=0)
    for (at, yaw, l) in (((-0.9, 0, -0.66), 0, 1.8), ((0.9, 0, -0.7), -90, 1.4), ((-0.9, 0, 0.7), 90, 1.4), ((0.9, 0, 0.66), 180, 1.8)):
        m.push(at, (0, yaw, 0))
        n = round(l / 0.3)
        for i in range(n):
            x = (i + 0.5) * l / n
            hole = yaw == 0 and 0.28 < x < 1.52
            for y0, y1 in ((0, 1.06), (1.92, 2.38)) if hole else ((0, 2.38),):
                m.box((x, (y0 + y1) / 2, 0), (l / n - 0.02, y1 - y0, 0.09), w if i % 3 else mix(w, "plum", 0.35), bevel=0.02, crooked=0.01, vary=0.10)
        m.pop()
    for x in (-0.88, 0.88):
        for z in (-0.66, 0.66):
            m.box((x, 1.2, z), (0.14, 2.42, 0.14), BARK, bevel=0.03)
    m.box((0, 1.09, -0.80), (1.42, 0.09, 0.40), BARK2, bevel=0.03, crooked=0.015, edge=CUT)
    m.box((0, 1.95, -0.73), (1.42, 0.11, 0.12), BARK, bevel=0.025)
    for i in range(3):  # the shutter came down half way and stuck
        m.box((0, 1.84 - i * 0.13, -0.68), (1.20, 0.125, 0.06), mix("plum", "roof2", 0.4), rot=(0, 0, 2), bevel=0.015)
    m.box((0.22, 1.30, -0.72), (0.36, 0.24, 0.03), mix("cloth", "wall", 0.5), rot=(0, 0, -8), bevel=0)
    for k in range(2):
        m.box((0.22, 1.34 - k * 0.08, -0.74), (0.24 - k * 0.06, 0.03, 0.01), "shadow", rot=(0, 0, -8), bevel=0, crooked=0)
    m.lathe((-0.42, 1.14, -0.84), [(0.07, 0), (0.07, 0.10), (0.02, 0.10)], mix("hay", "stone2", 0.4), sides=9)
    for i in range(4):
        m.box((-0.87 + i * 0.58, 2.47 + m.r(-0.01, 0.02), -0.08), (0.56, 0.13, 2.05), "roof" if i % 3 else "roof2", rot=(-5, 0, 0), bevel=0.035, crooked=0.015, vary=0.11)
    m.box((-0.74, 1.55, -0.78), (0.05, 0.26, 0.10), IRON, bevel=0)
    m.lathe((-0.74, 1.30, -0.80), [(0.10, 0), (0.06, 0.09), (0, 0.13)], mix("rust", "metal", 0.4), sides=8)  # the bell for the next guest
    m.split(0.8)
    return done(m, 0.5, 0.42)


# -------------------------------------------------------------------- small things of the lower village
@model((-30, 24))
def Toy_Rabbit():
    """Somebody ran, and it fell. It lies on its back and looks at the sky. Its belly was mended with another cloth."""
    m = Model("Toy_Rabbit", 61)
    rabbit(m, (0, 0.12, 0), 0.66, mix("wall", "crystal", 0.35), rot=(83, 0, 6), detail=2, patch=mix("plum", "wall", 0.35))
    return done(m, 0.25, 0.4)


@model((20, 26))
def Trough():
    """Cut out of one trunk. 1.8 x 0.7 x 0.8 m."""
    m = Model("Trough", 62)
    for s in (-1, 1):
        m.box((0, 0.36, s * 0.33), (1.8, 0.60, 0.15), BARK2, rot=(s * 7, 0, 0), bevel=0.04, crooked=0.02, edge=CUT)
        m.box((s * 0.83, 0.36, 0), (0.15, 0.62, 0.62), BARK2, bevel=0.04, crooked=0.02, edge=CUT)
        m.box((s * 0.55, 0.06, 0), (0.22, 0.16, 0.92), "stone", bevel=0.04, crooked=0.02)
        for t in (-0.42, 0.42):
            m.box((t, 0.35, s * 0.415), (0.08, 0.66, 0.05), IRON, rot=(s * 7, 0, 0), bevel=0.012)
    m.box((0, 0.14, 0), (1.6, 0.14, 0.55), BARK, bevel=0)
    done(m, 0.4, 0.5)
    m.box((0, 0.55, 0), (1.55, 0.02, 0.52), "water", bevel=0, crooked=0)
    m.box((0.30, 0.565, 0.04), (0.30, 0.02, 0.20), mix("tree", "grass", 0.4), rot=(0, 30, 0), bevel=0, crooked=0.03)
    return m


@model((20, 26), (-50, 24))
def Wash_Basin():
    """The channel filled it, and here everybody told the news. 2.4 x 0.8 x 1.6 m."""
    m = Model("Wash_Basin", 63)
    for x0, x1, z0, z1 in ((-1.2, 1.2, -0.8, -0.56), (-1.2, 1.2, 0.56, 0.8), (-1.2, -0.94, -0.56, 0.56), (0.94, 1.2, -0.56, 0.56)):
        m.masonry(x0, x1, -0.3, 0.68, z0, z1, "stone", row=0.45, bevel=0.05)
    for x, z, w, d in ((-0.62, -0.68, 1.16, 0.32), (0.60, -0.68, 1.18, 0.32), (0, 0.68, 2.44, 0.32), (-1.07, 0, 0.32, 1.02), (1.07, 0, 0.32, 1.02)):
        m.box((x, 0.735, z), (w, 0.13, d), "stone2", bevel=0.04, crooked=0.02)
    m.box((0, 0.2, 0), (2.0, 0.5, 1.2), "shadow", bevel=0)
    m.push((0.62, 0.80, -0.52), (-34, 4, 0)).box((0, 0.10, 0), (0.44, 0.72, 0.06), BARK2, bevel=0.02, edge=CUT)  # the washboard
    for i in range(5):
        m.box((0, -0.10 + i * 0.10, -0.045), (0.34, 0.04, 0.04), "metal", bevel=0)
    m.pop()
    m.sheet(lambda u, v: (-0.75 + u * 0.6, 0.83 - max(0, v - 0.35) ** 1.3 * 0.75 + 0.012 * math.sin(u * 12), -0.60 - v * 0.30 + 0.02 * math.sin(u * 9)), 4, 4, mix("cloth", "wall", 0.55), thick=0.03)  # one shirt was never finished
    m.lathe((1.5, 0, -0.55), [(0.17, 0), (0.24, 0.34), (0.21, 0.34), (0.16, 0.05)], BARK2, sides=9, wobble=0.02)
    tuft(m, (-1.3, 0, -0.75), 0.36), tuft(m, (1.25, 0, 0.85), 0.38)
    done(m, 0.6, 0.5)
    m.box((0, 0.60, 0), (1.95, 0.03, 1.18), "water", bevel=0, crooked=0)
    return m


@model((20, 14))
def Washing_Post():
    """2.6 m, holds the end of a washing line."""
    m = Model("Washing_Post", 64)
    m.log((0, -0.3, 0), (0.05, 2.60, 0), 0.12, BARK2, r1=0.095, sides=7, bevel=0.03, cut=CUT)
    m.box((0.04, 2.36, 0), (0.12, 0.13, 0.75), BARK, rot=(5, 0, 0), bevel=0.03)
    m.log((0.03, 1.60, 0), (0.45, -0.1, 0.1), 0.07, BARK, sides=6, bevel=0.02)
    for i in range(3):
        m.rock((math.cos(i * 2.1) * 0.2, 0.06, math.sin(i * 2.1) * 0.2), (0.28, 0.22, 0.26), "stone", points=10, bevel=0.02)
    m.lathe((-0.42, 0, -0.25), [(0.24, 0), (0.30, 0.26), (0.27, 0.26), (0.2, 0.06), (0, 0.06)], mix("hay", "wood2", 0.45), sides=10, wobble=0.03)  # the basket
    m.ball((-0.42, 0.20, -0.25), (0.22, 0.12, 0.22), mix("cloth", "wall", 0.6), detail=2, lumps=0.5, smooth=False)
    return done(m, 0.5, 0.5)


@family(["Stair_Step_a", "Stair_Step_b", "Stair_Step_c"], (20, 26))
def stair_step(m, kind):
    """One step: 4.8 m wide along x, 0.62 m deep, its top is at 0, its front edge (the way down) at z = 0.62."""
    n = {"a": 3, "b": 4, "c": 3}[kind]
    cuts = [0]
    for _ in range(n):
        cuts.append(cuts[-1] + m.r(0.7, 1.35))
    for i in range(n):
        a, b = -2.4 + 4.8 * cuts[i] / cuts[-1], -2.4 + 4.8 * cuts[i + 1] / cuts[-1]
        worn = 0.03 if a < 0.2 < b else 0
        m.box(((a + b) / 2, -0.22 - worn / 2, 0.32), (b - a - 0.03, 0.44 - worn, 0.70 + m.r(-0.03, 0.04)), "stone2" if m.rnd.random() < 0.45 else "stone", rot=(0, m.r(-0.8, 0.8), 0), bevel=0.055, crooked=0.018, vary=0.09)
    m.box((0, -1.3, 0.30), (4.7, 1.9, 0.60), "stone", bevel=0)
    if kind == "b":
        turf(m, [(-2.42, 0.02), (-1.95, 0.05), (-2.0, 0.58), (-2.42, 0.60)], 0.02, hang=0.2, thick=0.05)
    elif kind == "c":
        tuft(m, (1.95, -0.02, 0.10), 0.26, 4)
        m.rock((2.2, 0.05, 0.30), (0.24, 0.18, 0.2), "stone", points=10, bevel=0.015)
    done(m, 0.4, 0.45, ground=None)


# -------------------------------------------------------------------- the gate out of the village
@model((12, 12), (-32, 14), (192, 10))
def Village_Gate():
    """A wall between the village and the high grass, 10 m thick, with one dark passage. Its end broke off.
    (0, 0, 0) is the middle of the opening on the ground, on the side of the village."""
    m = Model("Village_Gate", 67)
    dark = mix("shadow", "stone", 0.30)
    # bodies behind the stones
    for x0, x1, y0, y1, z0, z1 in ((-34, -2.12, -7.5, 9.8, 0.1, 9.9), (2.12, 7, -7.5, 9.8, 0.1, 9.9), (-1.92, 1.92, 4.72, 11.7, 0.1, 9.9)):
        m.box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), (x1 - x0, y1 - y0, z1 - z0), dark, bevel=0, crooked=0, vary=0)
    m.split(4)
    hole = lambda side: (lambda x, y: False)
    # the front to the village and the front to the grass
    for at, yaw, w, y0, y1 in (((-34, 0, 0), 0, 31.95, -0.7, 10.0), ((2.05, 0, 0), 0, 4.95, -0.7, 10.0), ((-2.05, 0, 0), 0, 4.10, 4.6, 11.9),
                               ((34 - 34 + 7, 0, 10), 180, 4.95, -2.8, 10.0), ((-2.05, 0, 10), 180, 31.95, -2.8, 10.0), ((2.05, 0, 10), 180, 4.10, 4.6, 11.9)):
        m.push(at, (0, yaw, 0))
        relief(m, w, y0, y1, 1.38, "stone", bevel=0.12, out=0.08, lay=1.65)
        m.pop()
    # The two sides of the passage: the same stones as outside. Without them you walked between bare smooth blocks, right beside
    # worked stone: "two kinds of bricks in one view feel like two games" (Khaled).
    for at, yaw in (((-2.12, 0, 0), -90), ((2.12, 0, 10), 90)):
        m.push(at, (0, yaw, 0))
        relief(m, 10, -2.8, 4.75, 1.3, "stone", bevel=0.12, out=0.06)
        m.pop()
    m.push((7.0, 0, 0), (0, -90, 0))  # where the wall broke, above the first step
    relief(m, 10, 6.2, 10.0, 1.3, "stone", bevel=0.12, out=0.06)
    m.pop()
    for x in (-8.6, -17.4, -26.2):  # flat buttresses, so the long wall has a rhythm
        for zz, yaw, low in ((0.0, 0, -0.7), (10.0, 180, -2.8)):
            if x == -17.4 and zz == 0:  # there stands the tower
                continue
            m.push((x, 0, zz), (0, yaw, 0))
            y, k = low, 0
            while y < 8.3:
                h = min(m.r(1.1, 1.5), 8.7 - y)
                m.box((m.r(-0.03, 0.03), y + h / 2, 0.02), (1.65 if k % 2 else 1.4, h - 0.03, 0.46), "stone2" if k % 3 == 1 else mix("stone", "stone2", 0.35), bevel=0.09, crooked=0.03, vary=0.08)
                y += h
                k += 1
            m.box((0, 8.9, 0.02), (1.5, 0.42, 0.42), "stone2", rot=(-20, 0, 0), bevel=0.07, crooked=0.03)
            m.pop()
    for zz in (0.0, 10.0):  # a ledge under the battlements, one piece is missing
        x = -34.0
        while x < 6.6:
            w = min(m.r(2.0, 3.2), 7.0 - x)
            if not (-2.3 < x + w / 2 < 2.3) and not (-14 < x < -11.5):
                m.box((x + w / 2, 9.55, zz), (w - 0.03, 0.34, 0.44), "stone2", bevel=0.07, crooked=0.025, vary=0.08)
            x += w
    turf(m, [(-13.9, -0.05), (-11.7, -0.05), (-11.9, 1.3), (-13.6, 1.2)], 10.05, hang=0.95, thick=0.12)
    turf(m, [(4.9, -0.04), (6.6, -0.04), (6.6, 1.0), (5.2, 0.9)], 10.05, hang=0.75, thick=0.12)
    turf(m, [(-24.0, 9.2), (-21.6, 9.1), (-21.8, 10.05), (-23.8, 10.05)], 10.05, hang=0.95, thick=0.12)
    # the raised part over the passage has sides too, and everything has a top of heavy slabs
    for at, yaw in (((-2, 0, 10), 90), ((2, 0, 0), -90)):
        m.push(at, (0, yaw, 0))
        relief(m, 10, 10.0, 11.9, 0.95, "stone", bevel=0.12, out=0.05, lay=2.4)
        m.pop()
    for x0, x1, y, n in ((-34, -2.1, 9.86, 11), (2.1, 7.0, 9.86, 2), (-2.1, 2.1, 11.76, 2)):
        for i in range(n):
            for z0, z1 in ((0, 3.4), (3.4, 6.7), (6.7, 10)):
                a, b = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
                v = [(a + 0.02, y, z0 + 0.02), (b - 0.02, y, z0 + 0.02), (b - 0.02, y, z1 - 0.02), (a + 0.02, y, z1 - 0.02)]
                k = 0.10
                v += [(a + k, y + 0.14, z0 + k), (b - k, y + 0.14 + m.r(-0.03, 0.03), z0 + k), (b - k, y + 0.14, z1 - k), (a + k, y + 0.14, z1 - k)]
                painted(m, v, [(4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], ["stone"] + [mix("stone", (0.87, 0.82, 1), 0.16)] * 4, vary=0.09)
    # battlements, some have fallen
    for i in range(-6, 6):
        x = -16.2 + i * 2.6
        if i == 2:
            m.box((x + 0.3, 10.20, 0.9), (1.2, 0.42, 1.0), "stone2", rot=(4, 24, 5), bevel=0.09, crooked=0.05)
            continue
        m.box((x, 10.52, 0.62), (1.58, 1.06 - (0.35 if i == -1 else 0), 1.18), "stone" if i % 3 else "stone2", rot=(0, m.r(-2, 2), m.r(-1, 1)), bevel=0.10, crooked=0.035, vary=0.08)
        if i in (3, 4, 0):
            m.box((x, 11.10, 0.62), (1.76, 0.20, 1.34), "stone2", rot=(0, m.r(-3, 3), 0), bevel=0.06, crooked=0.03)
    for x in (4.6,):
        m.box((x, 10.45, 0.62), (1.55, 0.92, 1.18), "stone", rot=(0, 3, 2), bevel=0.10, crooked=0.035)
    for x in (-1.62, 0.02, 1.64):
        m.box((x, 12.32, 0.62), (0.98, 0.98, 1.18), "stone", rot=(0, m.r(-3, 3), 0), bevel=0.10, crooked=0.035)
        m.box((x, 12.88, 0.62), (1.14, 0.18, 1.34), "stone2", rot=(0, m.r(-3, 3), 0), bevel=0.05, crooked=0.025)
    # the arch on both sides: heavy blocks, a flat curve, a keystone
    for zz, yaw, low in ((0.0, 0, 0.0), (10.0, 180, -2.0)):
        m.push((0, 0, zz), (0, yaw, 0))
        for s in (-1, 1):
            y = low - 0.4
            k = 0
            while y < 4.35:
                h = min(m.r(0.78, 1.0), 4.42 - y)
                if 4.42 - y - h < 0.3:
                    h = 4.42 - y
                w = 0.86 if k % 2 else 0.62
                m.box((s * (1.97 + w / 2), y + h / 2, 0.0), (w, h - 0.03, 0.62), "stone2" if k % 2 else mix("stone", "stone2", 0.4), bevel=0.08, crooked=0.025, vary=0.08)
                y += h
                k += 1
        n = 7
        curve = lambda x: 4.62 - 0.42 * (abs(x) / 2.0) ** 2.2
        for i in range(n):
            x0, x1 = -2.62 + 5.24 * i / n, -2.62 + 5.24 * (i + 1) / n
            f0, f1 = x0 * 1.16, x1 * 1.16
            tall = 0.95 if i == n // 2 else 0.72
            top = 0.40 if i == n // 2 else 0.33
            v = []
            for z in (-top, 0.35):
                v += [(x0 + 0.015, curve(x0), z), (x1 - 0.015, curve(x1), z), (f1 - 0.015, curve(x1) + tall, z), (f0 + 0.015, curve(x0) + tall, z)]
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2" if i % 2 else mix("stone", "stone2", 0.4), bevel=0.08, vary=0.08)
        m.pop()
    # inside: you see little, but it is no smooth box
    inner = mix("shadow", "stone", 0.42)
    for at, yaw in (((-2, 0, 0.3), -90), ((2, 0, 9.7), 90)):
        m.push(at, (0, yaw, 0))
        relief(m, 9.4, -2.2, 4.7, 1.3, inner, dark=mix("shadow", "stone", 0.12), bevel=0.09, out=0.05, other=mix("shadow", "stone", 0.55))
        m.pop()
    m.add([(-2.1, 4.62, 0.2), (2.1, 4.62, 0.2), (2.1, 4.62, 9.8), (-2.1, 4.62, 9.8)], [(3, 2, 1, 0)], mix("shadow", "stone", 0.15))
    for z in (1.4, 3.2, 5.0, 6.8, 8.6):
        m.box((0, 4.52, z), (4.1, 0.30, 0.34), mix(BARK, "shadow", 0.3), rot=(0, m.r(-3, 3), 0), bevel=0.05, crooked=0.03)
    done(m, 1.4, 0.5, ground=None, rays=20)
    # the end that broke off
    m.part("Village_Gate_end")
    m.box((8.1, -5.2, 4.85), (2.4, 4.6, 7.4), "stone", bevel=0)
    m.masonry(7.0, 8.3, -3.0, 7.0, 0.7, 9.0, "stone", row=1.38, bevel=0.11)
    m.masonry(8.3, 9.4, -3.0, 3.0, 1.2, 8.4, "stone", row=1.38, bevel=0.11)
    for x, y, z, w, h, d, r in ((7.6, 7.25, 2.2, 1.3, 0.6, 2.2, 5), (7.7, 7.2, 5.9, 1.2, 0.5, 2.6, -7), (8.9, 3.2, 3.0, 1.1, 0.5, 1.8, 8), (8.8, 3.15, 6.4, 1.0, 0.4, 2.2, -6)):
        m.box((x, y, z), (w, h, d), "stone2", rot=(m.r(-4, 4), r, m.r(-6, 6)), bevel=0.10, crooked=0.05)
    turf(m, [(7.0, 3.6), (8.2, 3.7), (8.1, 5.0), (7.1, 5.1)], 7.50, hang=0.5)
    turf(m, [(8.4, 1.3), (9.35, 1.3), (9.3, 2.0), (8.5, 2.1)], 3.02, hang=0.45)
    return done(m, 1.2, 0.5, ground=None, rays=20)


@model((12, 8))
def Gate_Board():
    """The sign over the gate: down there is the bus. 1.8 x 1.0 m, its back is at z = 0."""
    m = Model("Gate_Board", 68)
    for y, h, dx in ((-0.33, 0.33, 0.02), (0.0, 0.32, -0.03), (0.33, 0.32, 0.02)):
        m.box((dx, y, -0.10), (1.86, h - 0.02, 0.12), BARK2, bevel=0.035, crooked=0.015, vary=0.10, edge=CUT)
    for x in (-0.7, 0.7):
        m.box((x, 0.02, -0.18), (0.14, 1.10, 0.07), BARK, bevel=0.02)
        m.box((x, 0.80, -0.10), (0.06, 0.62, 0.06), IRON, bevel=0)
    done(m, 0.4, 0.45, ground=None)
    m.part("Gate_Board_glass")
    B, k = 0.06, 1.45
    m.push((0, 0, -0.19), (0, 0, -2), k)
    z0, z1 = -0.03, 0.02
    plate(m, [(-0.34, B + 0.10), (0.34, B + 0.10), (0.33, B + 0.165), (0.26, B + 0.195), (-0.26, B + 0.195), (-0.33, B + 0.165)], z0, z1, "accent", vary=0, glow=1)
    for x, w in ((-0.315, 0.05), (-0.115, 0.045), (0.085, 0.045), (0.29, 0.10)):
        m.box((x, B + 0.035, (z0 + z1) / 2), (w, 0.15, z1 - z0), "accent", bevel=0, crooked=0, vary=0, glow=1)
    plate(m, [(-0.35, B - 0.13), (0.35, B - 0.13), (0.355, B - 0.02), (0.34, B - 0.015), (-0.34, B - 0.015), (-0.355, B - 0.03)], z0, z1, "accent", vary=0, glow=1)
    for x in (-0.20, 0.20):
        plate(m, [(x + math.cos(a * math.pi / 4) * 0.078, B - 0.155 + math.sin(a * math.pi / 4) * 0.078) for a in range(8)], z0 - 0.012, z1, "accent", vary=0, glow=1)
    m.pop()
    return m


@model((12, 8))
def Timetable():
    """Once twelve buses a day. Eleven are crossed out, one is left. 1.2 x 1.5 m, its back is at z = 0."""
    m = Model("Timetable", 69)
    m.box((0, 0, -0.05), (1.22, 1.56, 0.10), BARK2, bevel=0.035, crooked=0.015, edge=CUT)
    m.box((0, 0.0, -0.11), (1.00, 1.30, 0.03), mix("cloth", "wall2", 0.62), bevel=0.01, crooked=0.01)
    for s in (-1, 1):
        m.box((s * 0.34, 0.88, -0.14), (0.80, 0.10, 0.36), "roof2" if s < 0 else "roof", rot=(0, 0, -s * 16), bevel=0.03, crooked=0.015)
    ink = mix("shadow", "wall2", 0.35)
    m.box((0, 0.52, -0.13), (0.62, 0.09, 0.02), ink, bevel=0, crooked=0)
    for i in range(6):
        y = 0.36 - i * 0.165
        if i == 4:
            continue
        for x, w in ((-0.28, 0.24), (0.14, 0.42)):
            m.box((x, y, -0.13), (w * m.r(0.75, 1.0), 0.05, 0.015), ink, bevel=0, crooked=0.004)
        m.box((0, y, -0.142), (0.94, 0.028, 0.012), mix("plum", "shadow", 0.2), rot=(0, 0, m.r(-4, 4)), bevel=0, crooked=0)
    done(m, 0.3, 0.4, ground=None)
    m.part("Timetable_glass")
    y = 0.36 - 4 * 0.165
    for x, w in ((-0.28, 0.24), (0.14, 0.42)):
        m.box((x, y, -0.135), (w, 0.07, 0.025), "accent", bevel=0, crooked=0, vary=0, glow=1)
    return m


@model((200, 14), (150, 18))
def Rockfall():
    """The road to the summit, buried since the night came down. A cart was on it. 15 m wide, the way you came from is behind it."""
    m = Model("Rockfall", 91)
    big = [(-6.6, 1.5, 1.6, 4.4, 3.8, 3.6, 12, 8), (-3.4, 1.7, 2.0, 4.0, 4.6, 3.4, -16, -14), (0.6, 2.2, 2.6, 5.0, 5.4, 3.8, 24, 10), (4.4, 1.5, 1.9, 3.6, 4.0, 3.4, -8, 17), (7.2, 1.7, 2.3, 4.2, 4.4, 3.6, 30, -9), (-1.2, 4.2, 3.4, 4.2, 3.2, 3.0, 8, -20), (3.4, 4.0, 3.6, 4.0, 3.0, 3.0, -30, 12)]
    for x, y, z, w, h, d, yaw, roll in big:
        m.rock((x, y, -z), (w, h, d), mix("rock", "rock2", m.r(0, 0.7)), rot=(m.r(-10, 10), yaw, roll), square=0.62, points=14)
    for x, y, z, w, h, yaw in ((-5.0, 1.2, 3.4, 5.0, 4.6, 40), (-1.6, 1.6, 3.8, 5.6, 5.4, 10), (2.6, 1.4, 4.2, 5.6, 5.0, -22), (6.2, 1.2, 3.8, 4.8, 4.8, 55), (-2.0, 0.6, 1.5, 3.0, 2.4, 70), (3.0, 0.6, 1.4, 2.6, 2.2, 15), (8.4, 0.9, 1.6, 2.8, 2.8, 20), (-8.4, 0.8, 1.8, 2.8, 2.6, -30)):
        m.rock((x, y, -z), (w, h, 3.6), mix("rock", "rock2", m.r(0.3, 1)), rot=(m.r(-6, 6), yaw, m.r(-6, 6)), square=0.8, points=15)
    # slabs that slid down last lie flat and lean on the others
    for x, y, z, w, yaw, pitch in ((-4.9, 0.75, -0.15, 2.5, 20, -32), (2.2, 0.8, 0.1, 2.9, -12, -36), (6.0, 0.6, 0.2, 2.1, 34, -28)):
        m.box((x, y, -z), (w, 0.55, 1.9), mix("rock", "stone", 0.25), rot=(pitch, yaw, m.r(-6, 6)), bevel=0.12, crooked=0.16)
    for _ in range(26):  # rubble: the further away, the smaller
        far = m.rnd.random() ** 1.6
        s = m.r(0.55, 0.9) * (1.05 - far * 0.8)
        m.rock((m.r(-7.4, 7.4) * (1 - far * 0.25), s * 0.3, 0.4 + far * 2.6), (s * 1.2, s, s), mix("rock", "stone", m.r(0, 0.4)), rot=(m.r(-20, 20), m.r(0, 180), m.r(-20, 20)), points=9, square=0.5, bevel=0.03)
    # the cart: one wheel in the air, its shafts broken
    m.push((-1.7, 0.75, 0.55), (-26, 24, 19))
    m.planks(-1.15, 1.15, -0.10, 0.62, -0.62, BARK2, 2, thick=0.09, upright=False)
    m.box((0, 0, 0), (2.3, 0.14, 1.25), BARK, bevel=0.03)
    wheel(m, (0.25, 0.10, 0.86), 0.62, broken=(1, 3))
    m.log((-1.0, 0.05, 0.4), (-2.1, 0.35, 0.55), 0.07, BARK2, sides=6, bevel=0.015, cut=CUT)
    m.pop()
    m.push((-3.3, 0.10, 1.75), (86, 30, 0)), wheel(m, (0, 0, 0), 0.62), m.pop()
    m.box((-0.4, 0.09, 2.0), (0.62, 0.42, 0.44), mix("plum", "wall", 0.25), rot=(0, 34, 0), bevel=0.05)  # one suitcase was thrown clear
    m.log((5.0, 0.5, 0.7), (2.9, 2.9, -1.6), 0.24, BARK, r1=0.14, sides=7, bevel=0.03, cut=CUT)  # and a tree came with the stones
    tuft(m, (-5.6, 0, 1.9), 0.34), tuft(m, (3.4, 0, 2.2), 0.30)
    m.split(2.2)
    return done(m, 1.4, 0.55)


@model((20, 16), (-60, 18))
def Barrow():
    """A wheelbarrow that somebody let go of on the slope. Its cabbages rolled on without him."""
    m = Model("Barrow", 92)
    m.push((0, 0.40, 0), (76, 0, 7))
    m.box((0, 0, 0), (1.0, 0.10, 0.80), BARK, bevel=0.02)
    for s in (-1, 1):
        m.planks(-0.52, 0.52, 0.02, 0.40, s * 0.42, BARK2, 2, thick=0.08, upright=False)
        m.log((-0.40, -0.04, s * 0.32), (-1.45, 0.16, s * 0.36), 0.055, BARK2, sides=6, bevel=0.012, cut=CUT)
        m.box((-0.42, -0.24, s * 0.32), (0.10, 0.42, 0.09), BARK, bevel=0.02)
    m.box((0.53, 0.20, 0), (0.08, 0.42, 0.80), BARK2, bevel=0.02)
    wheel(m, (0.86, -0.12, 0), 0.34, thick=0.11, spokes=4)
    m.pop()
    return done(m, 0.6, 0.5)


def cabbage_head(m, kind):
    """a is whole, b has lost some leaves, c lies in two halves."""
    c, dark = mix("meadow", "grass", 0.4), mix("tree", "meadow", 0.5)
    for half in ((0,) if kind != "c" else (-1, 1)):
        m.push((half * 0.17, 0.17, 0), (0, 40 * half, 62 * half))
        m.ball((0, 0, 0), (0.17, 0.155 if not half else 0.10, 0.17), c, detail=2, lumps=0.22, smooth=False, facevary=0.06)
        for i in range(5 if kind != "b" else 3):
            a = i * 72 + m.r(-14, 14)
            m.push((0, -0.02, 0), (0, a, 0)).ball((0, -0.01, 0.135), (0.125, 0.145, 0.03), mix(dark, c, m.r(0, 0.5)), rot=(-22, 0, m.r(-12, 12)), detail=1, lumps=0.2, smooth=False, facevary=0.05).pop()
        m.pop()
    if kind == "b":
        m.box((0.30, 0.025, 0.12), (0.22, 0.03, 0.18), dark, rot=(4, 30, 5), bevel=0.01, crooked=0.03)
    return done(m, 0.25, 0.5)


for _k in "abc":
    def _f(k=_k):
        return cabbage_head(Model("Cabbage_" + k, 93 + ord(k)), k)
    _f.__name__ = "Cabbage_" + _k
    MODELS.append(_f)


@family(["Shade_1", "Shade_2", "Shade_3", "Shade_4", "Shade_5", "Shade_6", "Shade_7", "Shade_8", "Shade_9"], (0, 0))
def shade(m, who):
    """The inhabitants of the eight houses as shadows behind their windows: flat, dark, with eyes. The same ones who sit in the bus at the end (Guest_1 to 8 in big.py). Number 9 lives nowhere. It looks out of the last window when the night has won."""
    dark, z = "shadow" if who != "9" else mix("shadow", "giant2", 0.62), 0.012

    def disc(x, y, rx, ry, rot=0, color=dark):
        m.ball((x, y, 0), (rx, ry, z), color, detail=2, vary=0, rot=(0, 0, rot))

    def flat(points, color=dark):
        m.hull([(x, y, s * z * 0.8) for x, y in points for s in (-1, 1)], color, bevel=0)

    def eyes(x, y, r):
        for s in (-1, 1):
            m.ball((s * x, y, -z), (r, r * 1.15, 0.006), "accent", detail=1, vary=0, glow=0.95)

    big = {"1": 1.0, "2": 0.78, "3": 1.04, "4": 0.94, "5": 1.04, "6": 1.02, "7": 0.80, "8": 0.98, "9": 1.0}[who]
    m.push(scale=big)
    flat([(-0.27, 0), (0.27, 0), (0.24, 0.18), (0.12, 0.27), (-0.12, 0.27), (-0.24, 0.18)])  # shoulders
    if who == "9":  # the one who follows you: long torn ears, one bent, and an eye on its thread
        disc(0, 0.40, 0.165, 0.18)
        flat([(-0.14, 0.50), (-0.04, 0.55), (-0.07, 0.80), (-0.17, 0.79)]), flat([(-0.17, 0.79), (-0.07, 0.80), (-0.20, 0.71), (-0.33, 0.60), (-0.36, 0.67)])
        flat([(0.04, 0.55), (0.14, 0.50), (0.21, 0.76), (0.15, 0.83), (0.08, 0.80)])
        m.box((0.075, 0.375, -z - 0.004), (0.010, 0.11, 0.004), "cloth", bevel=0)
        for x, y, r in ((-0.070, 0.43, 0.052), (0.080, 0.315, 0.057)):
            m.ball((x, y, -z), (r, r, 0.008), "cloth", detail=2, vary=0, glow=0.9)
            m.ball((x + 0.004, y - 0.008, -z - 0.008), (r * 0.36, r * 0.36, 0.005), "shadow", detail=1, vary=0)
    elif who == "1":  # the mole with its hat
        disc(0, 0.40, 0.19, 0.17); disc(0, 0.34, 0.07, 0.06)
        flat([(-0.27, 0.50), (0.27, 0.52), (0.26, 0.55), (-0.26, 0.53)]); flat([(-0.15, 0.52), (0.16, 0.53), (0.13, 0.70), (-0.11, 0.69)])
        eyes(0.075, 0.42, 0.030)
    elif who == "2":  # the mouse
        disc(0, 0.40, 0.18, 0.165)
        for s in (-1, 1):
            disc(s * 0.19, 0.57, 0.125, 0.135, s * -20)
        eyes(0.075, 0.42, 0.028)
    elif who == "3":  # the owl
        disc(0, 0.41, 0.22, 0.19)
        for s in (-1, 1):
            flat([(s * 0.10, 0.54), (s * 0.21, 0.48), (s * 0.20, 0.70)])
        eyes(0.085, 0.43, 0.046)
    elif who == "4":  # the hedgehog
        disc(0, 0.40, 0.18, 0.17)
        for i in range(11):
            a = math.radians(-14 + i * 20.8)
            c, s_ = math.cos(a), math.sin(a)
            flat([(c * 0.15 - s_ * 0.045, 0.42 + s_ * 0.14 + c * 0.045), (c * 0.15 + s_ * 0.045, 0.42 + s_ * 0.14 - c * 0.045), (c * 0.30, 0.42 + s_ * 0.28)])
        eyes(0.070, 0.41, 0.026)
    elif who == "5":  # the badger with its cap
        disc(0, 0.40, 0.18, 0.18); disc(0.02, 0.57, 0.17, 0.08, 8)
        for s in (-1, 1):
            disc(s * 0.17, 0.53, 0.055, 0.06)
        eyes(0.075, 0.43, 0.027)
    elif who == "6":  # the fox
        flat([(-0.18, 0.46), (0.18, 0.46), (0.10, 0.32), (0, 0.25), (-0.10, 0.32), (0.13, 0.55), (-0.13, 0.55)])
        for s in (-1, 1):
            flat([(s * 0.05, 0.53), (s * 0.19, 0.47), (s * 0.18, 0.75)])
        eyes(0.080, 0.44, 0.027)
    elif who == "7":  # the frog with its long cap
        disc(0, 0.37, 0.23, 0.14)
        for s in (-1, 1):
            disc(s * 0.12, 0.49, 0.07, 0.07)
        flat([(-0.10, 0.50), (0.11, 0.50), (0.12, 0.66), (0.02, 0.68)]); flat([(0.06, 0.60), (0.12, 0.68), (0.27, 0.56), (0.24, 0.50)]); disc(0.27, 0.49, 0.05, 0.05)
        eyes(0.12, 0.49, 0.034)
    else:  # grandmother sheep
        disc(0, 0.38, 0.14, 0.16)
        for x, y, r in ((0, 0.55, 0.11), (-0.11, 0.51, 0.09), (0.11, 0.51, 0.09)):
            disc(x, y, r, r)
        for s in (-1, 1):
            disc(s * 0.22, 0.42, 0.075, 0.085); disc(s * 0.20, 0.34, 0.07, 0.03, s * -26)
        eyes(0.060, 0.40, 0.025)
    m.pop()
    done(m, reach=0.01, strength=0.0)


@family(["Lantern_Post_a", "Lantern_Post_b", "Lantern_Post_c"], (20, 8), (200, 8))
def lantern_post(m, k):
    """A crooked post with an iron arm and a lantern that hangs on a chain. Each one was mended in its own way.
    The lantern hangs at (0.62, 2.55, 0): the code puts its light there."""
    tall = {"a": 3.3, "b": 3.0, "c": 3.5}[k]
    lean = {"a": (2, 0, -3), "b": (-3, 0, 2), "c": (1, 0, 4)}[k]
    m.push((0, 0, 0), lean)
    m.log((0, -0.2, 0), (0.03, tall * 0.55, 0), 0.105, BARK, r1=0.09, sides=7, bevel=0.02)
    m.log((0.03, tall * 0.55, 0), (0, tall, 0), 0.09, BARK, r1=0.075, sides=7, bevel=0.02)
    for i in range(3):  # stones hold its foot
        a = i * 2.1 + 0.4
        m.rock((math.cos(a) * 0.19, 0.07, math.sin(a) * 0.19), (0.26, 0.20, 0.24), "stone", points=9)
    if k == "a":   # a splint of two odd planks and rope around a crack
        m.box((0.10, tall * 0.5, 0.02), (0.05, 0.62, 0.13), "wood2", rot=(0, 0, 3), bevel=0.012, mat="wood")
        m.box((-0.09, tall * 0.52, -0.03), (0.05, 0.5, 0.12), "teal", rot=(0, 0, -4), bevel=0.012, mat="paint")
        for y in (tall * 0.5 - 0.2, tall * 0.5 + 0.18):
            m.lathe((0.0, y, 0), [(0.135, -0.03), (0.15, 0), (0.135, 0.03)], "cloth", sides=8, mat="cloth")
    elif k == "b":  # brass staples over a split
        for y in (1.2, 1.45, 1.7):
            m.box((0, y, -0.10), (0.20, 0.035, 0.03), "brass", rot=(0, 0, m.r(-10, 10)), bevel=0.008, crooked=0, mat="metal")
    else:           # a bandage of cloth
        m.lathe((0.01, 1.9, 0), [(0.10, -0.16), (0.115, -0.05), (0.11, 0.06), (0.10, 0.16)], "cloth", sides=8, mat="cloth")
    arm_y = tall - 0.28
    m.box((0.33, arm_y, 0), (0.72, 0.05, 0.05), IRON, bevel=0.012, crooked=0.004, mat="metal")
    m.box((0.22, arm_y - 0.20, 0), (0.05, 0.50, 0.05), IRON, rot=(0, 0, -48), bevel=0.012, crooked=0.004, mat="metal")
    m.lathe((0.70, arm_y, 0), [(0.02, -0.02), (0.05, 0), (0.02, 0.02)], IRON, sides=6, rot=(0, 0, 90), mat="metal")
    m.pop()
    # the lantern hangs straight down, whatever the post does
    x, top = 0.62 + lean[2] * -0.05, 2.90
    m.log((x, arm_y - 0.03, 0), (x, top, 0), 0.012, IRON, sides=4, bevel=0, mat="metal")
    m.lathe((x, top - 0.12, 0), [(0.16, 0), (0.09, 0.07), (0.03, 0.10), (0.04, 0.14), (0, 0.15)], "brass", sides=6, mat="metal")
    m.lathe((x, top - 0.52, 0), [(0.08, 0), (0.13, 0.03), (0.125, 0.08)], "brass", sides=6, mat="metal")
    for i in range(6):
        a = i * math.pi / 3
        m.box((x + math.cos(a) * 0.115, top - 0.28, math.sin(a) * 0.115), (0.022, 0.34, 0.022), "brass", bevel=0.005, crooked=0, mat="metal")
    m.lathe((x, top - 0.44, 0), [(0.10, 0), (0.108, 0.16), (0.10, 0.32)], "#ffb445", sides=6, glow=1.0, vary=0)
    done(m, reach=0.3, strength=0.4)


@family(["Play_1", "Play_2", "Play_3", "Play_4", "Play_5", "Play_6", "Play_7", "Play_8"], (0, 0))
def shadow_play(m, who):
    """The people of the eight houses at their evening work, seen from the side: shadow puppets behind the warm glass, cut out of dark paper,
    with a joint at the neck and one at the shoulder. Dweller.cs moves them. The one who looks at you is Shade_1 to 8: the same person from the front.
    (0, 0, 0) is the middle of the window sill, x runs along the window, the puppet looks to +x.
    1 mole sews, 2 mouse rocks in its chair, 3 owl winds a clock, 4 hedgehog stirs a pot, 5 badger hammers a shoe, 6 fox cuts cloth, 7 frog reads, 8 sheep spins wool."""
    dark, z = "shadow", 0.010

    def flat(points, color=dark, depth=1.0):
        m.hull([(x, y, s * z * depth) for x, y in points for s in (-1, 1)], color, bevel=0)

    def disc(x, y, rx, ry=None, rot=0):
        m.ball((x, y, 0), (rx, ry or rx, z), dark, detail=2, vary=0, rot=(0, 0, rot))

    big = {"1": 1.0, "2": 0.80, "3": 1.0, "4": 0.92, "5": 1.04, "6": 1.02, "7": 0.82, "8": 0.98}[who]
    seat = {"2": 0.0}.get(who, 0.0)
    m.push((-0.10, seat, 0), scale=big)
    # ---- the body: it sits bent over its work
    m.part("Body", (-0.10, 0, 0))
    flat([(-0.17, 0), (0.15, 0), (0.14, 0.14), (0.10, 0.27), (-0.02, 0.31), (-0.13, 0.27), (-0.19, 0.14)])
    # ---- the head, on a neck joint
    m.part("Head", (-0.10 + 0.03 * big, seat + 0.29 * big, 0))
    hx, hy = 0.05, 0.43
    disc(hx, hy, 0.15, 0.145)
    if who == "1":    # mole: a long nose and its hat
        flat([(0.15, 0.46), (0.33, 0.39), (0.16, 0.34)]); flat([(-0.14, 0.53), (0.24, 0.55), (0.24, 0.58), (-0.14, 0.56)]); flat([(-0.07, 0.55), (0.14, 0.56), (0.11, 0.72), (-0.05, 0.71)])
    elif who == "2":  # mouse: one big round ear, a thin nose
        disc(-0.03, 0.61, 0.105); flat([(0.15, 0.45), (0.30, 0.40), (0.16, 0.36)]); disc(0.30, 0.40, 0.018)
    elif who == "3":  # owl: a small hooked beak and two tufts
        flat([(0.17, 0.45), (0.25, 0.41), (0.19, 0.37)]); flat([(-0.06, 0.54), (-0.02, 0.68), (0.03, 0.56)]); flat([(0.07, 0.56), (0.14, 0.67), (0.15, 0.53)])
    elif who == "4":  # hedgehog: a pointed nose, and spines all down its back
        flat([(0.15, 0.47), (0.31, 0.42), (0.16, 0.35)])
        for i in range(6):
            a = math.radians(100 + i * 26)
            bx, by = hx + math.cos(a) * 0.13, hy + math.sin(a) * 0.13
            flat([(bx - math.sin(a) * 0.035, by + math.cos(a) * 0.035), (bx + math.cos(a) * 0.10, by + math.sin(a) * 0.10), (bx + math.sin(a) * 0.035, by - math.cos(a) * 0.035)])
    elif who == "5":  # badger: a strong nose and a flat cap
        flat([(0.14, 0.48), (0.31, 0.43), (0.31, 0.38), (0.15, 0.34)]); flat([(-0.12, 0.54), (0.20, 0.55), (0.30, 0.52), (0.30, 0.55), (0.12, 0.62), (-0.08, 0.61)])
    elif who == "6":  # fox: a long fine nose, a tall ear
        flat([(0.14, 0.48), (0.36, 0.40), (0.15, 0.35)]); flat([(-0.08, 0.53), (-0.02, 0.74), (0.08, 0.56)])
    elif who == "7":  # frog: a wide mouth, an eye on top, the long cap hangs down its back
        flat([(0.12, 0.47), (0.25, 0.44), (0.25, 0.39), (0.12, 0.35)]); disc(0.10, 0.575, 0.05)
        flat([(-0.10, 0.50), (0.02, 0.57), (-0.16, 0.62), (-0.30, 0.50), (-0.33, 0.36), (-0.28, 0.36)]); disc(-0.31, 0.34, 0.035)
    else:             # grandmother sheep: curls and a bun
        for x, y, r in ((-0.06, 0.55, 0.08), (0.05, 0.58, 0.075), (0.13, 0.52, 0.06), (-0.12, 0.46, 0.07), (-0.15, 0.60, 0.055)):
            disc(x, y, r)
        flat([(0.16, 0.45), (0.27, 0.41), (0.27, 0.37), (0.16, 0.36)])
    # ---- the arm, on a shoulder joint. It reaches forward to the work
    m.part("Arm", (-0.10 + 0.06 * big, seat + 0.235 * big, 0))
    flat([(0.03, 0.26), (0.10, 0.24), (0.27, 0.165), (0.31, 0.13), (0.27, 0.10), (0.20, 0.13), (0.04, 0.19)])
    disc(0.30, 0.135, 0.04)
    if who == "1":    # a needle in the hand
        flat([(0.30, 0.13), (0.31, 0.13), (0.37, 0.27), (0.36, 0.27)])
    elif who == "5":  # a hammer
        flat([(0.29, 0.12), (0.32, 0.12), (0.37, 0.33), (0.34, 0.33)]); flat([(0.30, 0.31), (0.43, 0.34), (0.42, 0.40), (0.29, 0.37)])
    elif who == "4":  # a long spoon
        flat([(0.29, 0.14), (0.31, 0.14), (0.34, -0.06), (0.32, -0.06)])
    m.pop()
    # ---- what they work on. It has its own joint where it turns or swings
    if who == "1":    # the cloth hangs from its lap, with the thread that runs up to the needle
        m.part("Prop", (0.20, 0.08, 0))
        flat([(0.02, 0.10), (0.30, 0.13), (0.34, -0.02), (0.22, -0.04), (0.12, 0.02), (0.00, -0.02)])
    elif who == "2":  # the rocking chair: the mouse rocks with it
        m.part("Prop", (-0.10, 0.0, 0))
        flat([(-0.34, -0.02), (-0.20, 0.02), (0.02, 0.03), (0.16, -0.02), (0.14, 0.02), (-0.02, 0.07), (-0.22, 0.06)])
        flat([(-0.30, 0.05), (-0.26, 0.05), (-0.31, 0.52), (-0.36, 0.52)]); flat([(-0.37, 0.52), (-0.28, 0.52), (-0.28, 0.56), (-0.37, 0.56)])
    elif who == "3":  # a clock on the wall with a pendulum. Prop is the pendulum
        m.part("Body")
        m.ball((0.33, 0.50, 0), (0.12, 0.12, z), dark, detail=2, vary=0); flat([(0.26, 0.36), (0.40, 0.36), (0.40, 0.40), (0.26, 0.40)])
        m.part("Prop", (0.33, 0.38, 0))
        flat([(0.322, 0.38), (0.338, 0.38), (0.338, 0.16), (0.322, 0.16)]); m.ball((0.33, 0.14, 0), (0.04, 0.04, z), dark, detail=2, vary=0)
    elif who == "4":  # a pot on three legs
        m.part("Prop", (0.26, 0.0, 0))
        flat([(0.12, 0.02), (0.40, 0.02), (0.43, 0.10), (0.41, 0.19), (0.11, 0.19), (0.09, 0.10)]); flat([(0.08, 0.19), (0.44, 0.19), (0.44, 0.215), (0.08, 0.215)])
    elif who == "5":  # a shoe on its last
        m.part("Prop", (0.30, 0.0, 0))
        flat([(0.28, 0.0), (0.33, 0.0), (0.32, 0.07), (0.29, 0.07)]); flat([(0.20, 0.07), (0.44, 0.07), (0.45, 0.11), (0.38, 0.13), (0.32, 0.20), (0.24, 0.20), (0.21, 0.12)])
    elif who == "6":  # scissors: Prop is the blade that moves, the other one stays in the hand
        m.part("Arm")
        m.push((-0.10, 0, 0), scale=big)
        flat([(0.30, 0.125), (0.31, 0.145), (0.50, 0.19), (0.50, 0.175)])
        m.pop()
        m.part("Prop", (-0.10 + 0.31 * big, 0.135 * big, 0))
        m.push((-0.10, 0, 0), scale=big)
        flat([(0.30, 0.145), (0.31, 0.125), (0.50, 0.09), (0.50, 0.105)]); disc(0.275, 0.10, 0.028)
        m.pop()
    elif who == "7":  # a book. Prop is the page that turns
        m.part("Body")
        flat([(0.12, 0.10), (0.36, 0.17), (0.35, 0.20), (0.11, 0.13)])
        m.part("Prop", (0.24, 0.15, 0))
        flat([(0.235, 0.15), (0.245, 0.15), (0.30, 0.31), (0.29, 0.31)])
    else:             # the spinning wheel
        m.part("Prop", (0.36, 0.17, 0))
        for i in range(8):
            a = i * math.pi / 8
            flat([(0.36 + math.cos(a) * 0.15 - math.sin(a) * 0.008, 0.17 + math.sin(a) * 0.15 + math.cos(a) * 0.008), (0.36 + math.cos(a) * 0.15 + math.sin(a) * 0.008, 0.17 + math.sin(a) * 0.15 - math.cos(a) * 0.008),
                  (0.36 - math.cos(a) * 0.15 + math.sin(a) * 0.008, 0.17 - math.sin(a) * 0.15 - math.cos(a) * 0.008), (0.36 - math.cos(a) * 0.15 - math.sin(a) * 0.008, 0.17 - math.sin(a) * 0.15 + math.cos(a) * 0.008)])
        for i in range(16):
            a0, a1 = i * math.pi / 8, (i + 1) * math.pi / 8
            flat([(0.36 + math.cos(a0) * 0.15, 0.17 + math.sin(a0) * 0.15), (0.36 + math.cos(a1) * 0.15, 0.17 + math.sin(a1) * 0.15), (0.36 + math.cos(a1) * 0.17, 0.17 + math.sin(a1) * 0.17), (0.36 + math.cos(a0) * 0.17, 0.17 + math.sin(a0) * 0.17)])
        m.part("Body")
        flat([(0.30, 0.0), (0.33, 0.0), (0.37, 0.17), (0.35, 0.17)]); flat([(0.39, 0.0), (0.42, 0.0), (0.37, 0.17), (0.35, 0.17)])
    done(m, reach=0.01, strength=0.0)


@model((60, 20), (150, 12), (20, 30))
def Old_Bridge():
    """The bridge over the ravine in the forest: old, crooked, and mended many times. Two halves of a fallen tree carry it,
    odd planks lie across them, and two ropes hang between four posts as a rail. (0, 0, 0) is the middle of the way you walk on:
    14.2 m along z, 1.4 m wide, flat (the block under it is flat, and feet must not sink in). OldBridge.cs lets it sway a little."""
    m = Model("Old_Bridge", 61)
    long, half = 14.24, 0.70
    # ---- the two beams: a tree trunk, split, with its bark still on
    for s in (-1, 1):
        m.log((s * 0.56, -0.26, -long / 2 - 0.5), (s * 0.60, -0.24, long / 2 + 0.5), 0.21, BARK, r1=0.17, sides=8, bevel=0.03, bend=s * 0.05, rings=6, wobble=0.08)
    # one beam is cracked in the middle: a splint of two boards, rope around it, and three brass staples
    m.box((-0.80, -0.24, 0.6), (0.06, 0.30, 1.5), "wood2", rot=(0, 2, 0), bevel=0.015, mat="wood")
    for z in (0.05, 0.6, 1.15):
        m.box((-0.835, -0.24, z), (0.03, 0.36, 0.07), "brass", bevel=0.008, crooked=0, mat="metal")
    for z in (-0.1, 1.3):
        m.lathe((-0.58, -0.25, z), [(0.25, -0.04), (0.265, 0), (0.25, 0.04)], "cloth", sides=9, rot=(90, 0, 0), mat="cloth")
    # ---- the planks: no two from the same house. A door, a shutter, a sign and a bed all ended here
    kinds = ["wood", "wood2", "#6f6456", "#8a7a5a", "#5a4a3c", "teal", "#7a2d3a", "#8c8f86"]
    z, i = -long / 2 + 0.05, 0
    while z < long / 2 - 0.1:
        deep = m.r(0.26, 0.46)
        color = kinds[m.rnd.randrange(3)] if m.rnd.random() < 0.72 else kinds[3 + m.rnd.randrange(5)]
        over = m.r(0.06, 0.26)
        m.box((m.r(-0.05, 0.05), -0.034 + m.r(-0.006, 0.006), z + deep / 2), (2 * half + over, 0.068, deep - m.r(0.015, 0.045)), color, rot=(0, m.r(-3.5, 3.5), m.r(-0.6, 0.6)), bevel=0.014, crooked=0.01, vary=0.13,
              mat="paint" if color in ("teal", "#7a2d3a") else "wood")
        for s in (-1, 1):  # every plank is nailed down
            m.ball((s * 0.57 + m.r(-0.03, 0.03), 0.004, z + deep / 2), (0.022, 0.012, 0.022), "metal", detail=1, vary=0, mat="metal")
        if i in (9, 23):   # a plank broke: a short board lies across the crack
            m.box((m.r(-0.3, 0.3), 0.012, z + deep / 2), (0.55, 0.035, deep + 0.22), "wood2", rot=(0, m.r(60, 80), 0), bevel=0.01, mat="wood")
        z += deep
        i += 1
    # ---- four posts, each leaning its own way, with a bandage, a staple or a rope where they split
    tops = {}
    for e in (-1, 1):
        for s in (-1, 1):
            foot, tall = (s * 1.02, -0.5, e * (long / 2 - 0.35)), m.r(2.0, 2.45)
            top = (foot[0] + m.r(-0.10, 0.10), tall, foot[2] + e * m.r(-0.05, 0.14))
            m.log(foot, top, 0.115, BARK, r1=0.085, sides=7, bevel=0.02, bend=m.r(-0.05, 0.05))
            m.lathe((top[0], top[1] - 0.02, top[2]), [(0.10, 0), (0.12, 0.03), (0.07, 0.09), (0, 0.11)], "wood2", sides=7, mat="wood")
            tops[e, s] = top
            if (e, s) == (-1, -1):
                m.lathe((foot[0] + 0.02, 1.1, foot[2]), [(0.125, -0.12), (0.14, 0), (0.125, 0.12)], "cloth", sides=8, mat="cloth")
            elif (e, s) == (1, 1):
                for y in (0.8, 1.05):
                    m.box((foot[0] + 0.10, y, foot[2]), (0.03, 0.05, 0.22), "brass", bevel=0.008, crooked=0, mat="metal")
            # a strut holds each post against the beam
            m.log((foot[0], 0.9, foot[2]), (s * 0.62, -0.18, foot[2] - e * 0.9), 0.05, BARK2, sides=5, bevel=0.01)
    # ---- the rope rails: they sag between the posts, and short ropes hang down to the beams
    def rope(a, b, sag, thick=0.028, parts=14, hang=True):
        pts = [Vector(a).lerp(Vector(b), k / parts) - Vector((0, math.sin(k / parts * math.pi) * sag, 0)) for k in range(parts + 1)]
        for p, q in zip(pts, pts[1:]):
            m.log(tuple(p), tuple(q), thick, "cloth", sides=5, bevel=0, wobble=0.1, vary=0.1, mat="cloth")
        if hang:
            for k in range(2, parts - 1, 2):
                p = pts[k]
                m.log(tuple(p), (p.x * 0.60 / abs(p.x) if abs(p.x) > 0.01 else 0, -0.12, p.z + m.r(-0.08, 0.08)), 0.013, "cloth", sides=4, bevel=0, mat="cloth")
                m.ball(tuple(p), (0.04, 0.035, 0.04), "cloth", detail=1, vary=0.1, mat="cloth")  # a knot
    for s in (-1, 1):
        a, b = tops[-1, s], tops[1, s]
        rope((a[0], a[1] - 0.25, a[2]), (b[0], b[1] - 0.25, b[2]), 1.05)
        rope((a[0], a[1] - 0.9, a[2]), (b[0], b[1] - 0.9, b[2]), 0.42, thick=0.02, parts=10, hang=False)
    # ---- a lantern on the first post and one on the last, so you find the bridge in the dark and see where it ends
    for e, s in ((-1, 1), (1, -1)):
        x, y, z = tops[e, s]
        m.box((x - s * 0.20, y - 0.30, z), (0.44, 0.045, 0.045), IRON, bevel=0.01, crooked=0.004, mat="metal")
        lx = x - s * 0.40
        m.log((lx, y - 0.31, z), (lx, y - 0.48, z), 0.011, IRON, sides=4, bevel=0, mat="metal")
        m.lathe((lx, y - 0.56, z), [(0.14, 0), (0.08, 0.06), (0.03, 0.09), (0, 0.11)], "brass", sides=6, mat="metal")
        m.lathe((lx, y - 0.86, z), [(0.07, 0), (0.115, 0.03), (0.11, 0.07)], "brass", sides=6, mat="metal")
        m.lathe((lx, y - 0.80, z), [(0.09, 0), (0.097, 0.12), (0.09, 0.24)], "#ffb445", sides=6, glow=1.0, vary=0)
    # ---- a rag is tied to one rope, and somebody hung a toy wheel on a post as a charm
    m.box((0.98, 0.95, -1.2), (0.02, 0.34, 0.22), "#7a2d3a", rot=(0, 0, 8), bevel=0.006, crooked=0.02, mat="cloth")
    m.lathe((tops[1, 1][0] + 0.02, 1.45, tops[1, 1][2] + 0.14), [(0.03, -0.02), (0.15, -0.02), (0.17, 0), (0.15, 0.02), (0.03, 0.02)], "teal", sides=10, rot=(90, 0, 0), mat="paint")
    return done(m, 0.8, 0.45, ground=None)
