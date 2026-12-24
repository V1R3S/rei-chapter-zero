"""Place 3, the gorge: towers like cakes, a stone hand, a small temple, and a mouth. The sizes are the same as in tools/world/Gorge.cs.
Towers, hand and cliffs have their (0, 0, 0) on the flat top where you land."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Model, Vector, mix, rgb
from meadow import DARKWOOD, STRAW, blade, board, canopy, ease, flour_sack, loft, paint, spikes, stack, tuft

VIEWS = {}
DEEP = mix("cliff", "shadow", 0.35)


# ---------------------------------------------------------------- shapes of this place
def star(half, turn_):
    """The top of a tower: two squares on each other, turned by 45 degrees. This is exactly where you can stand."""
    pts = []
    for k in range(16):
        a = math.radians(turn_ + 45 + k * 22.5)
        r = half * (1.40 if k % 2 == 0 else 1.10)
        pts.append((math.cos(a) * r, math.sin(-a) * r))
    return pts


def dense(pts, step, m, wild=0.05):
    """More points along an outline, every one a little off."""
    out = []
    for (x0, z0), (x1, z1) in zip(pts, pts[1:] + pts[:1]):
        n = max(1, round(math.hypot(x1 - x0, z1 - z0) / step))
        for i in range(n):
            t = (i + (m.r(-0.2, 0.2) if i else 0)) / n
            out.append((x0 + (x1 - x0) * t + m.r(-wild, wild), z0 + (z1 - z0) * t + m.r(-wild, wild)))
    return out


def turf(m, outline, y=0.0, drop=(0.30, 0.75), rim=0.32, step=0.42, color="grass", light=None, thick=0.10, hem=True):
    """Grass on a rock: flat, with a light edge, and it hangs over in points. The edge tells you where you can land."""
    p = dense(outline, step, m)
    if len(p) % 2:
        p.append(((p[-1][0] + p[0][0]) / 2, (p[-1][1] + p[0][1]) / 2))
    n = len(p)
    cx, cz = sum(q[0] for q in p) / n, sum(q[1] for q in p) / n
    def ring(grow, h):
        out = []
        for i, (x, z) in enumerate(p):
            d = Vector((x - cx, 0, z - cz))
            far = d.length
            d = d / far * (far + grow)
            out.append((cx + d.x, h(i), cz + d.z))
        return out
    a = ring(-rim, lambda i: y)
    b = ring(0.0, lambda i: y - 0.015)
    c = ring(0.06, lambda i: y - (m.r(*drop) if i % 2 else m.r(0.10, 0.20)))
    d = ring(-0.16, lambda i: y - thick)
    faces = []
    for r0, r1 in ((0, 1), (1, 2), (2, 3), (3, 0)):
        faces += [(r0 * n + i, r0 * n + (i + 1) % n, r1 * n + (i + 1) % n, r1 * n + i) for i in range(n)]
    light = light or mix(color, "stone2", 0.42)
    side = mix(color, "grass2", 0.45)
    # Earth with grass in it, like the lawns of the village: a flat green plate looked like paper (Khaled). The light rim stays, it shows where you can land.
    m.add(a + b + c + d, faces, side, vary=0.02, facevary=0.05, tone=lambda q, v: light if v.y > 0.8 else DEEP if v.y < -0.75 else None, mat="earth")
    low = [(x, y - 0.06, z) for x, _, z in a]
    m.add(a + low, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], mix(color, "ground2", 0.45) if color == "grass" else color, vary=0.02, mat="earth")


def patches(m, spots, y=0.0, color=None):
    """Flat stones that look out of the grass, and short blades around them, so a big flat top is not empty. Nobody trips over them."""
    for x, z, r in spots:
        for k in range(0):  # the pale flat plates looked like cut paper on every island: only the blades stay
            a = m.r(0, 6.28)
            d, w = r * (0.0 if k == 0 else m.r(0.75, 1.0)), r * (0.42 if k == 0 else m.r(0.16, 0.26))
            px, pz, n = x + math.cos(a) * d, z + math.sin(a) * d, 6
            ring = [(px + math.cos(a + i * 6.283 / n) * w * m.r(0.8, 1.2), pz + math.sin(a + i * 6.283 / n) * w * 0.8 * m.r(0.8, 1.2)) for i in range(n)]
            v = [(q[0], y + 0.035, q[1]) for q in ring] + [(q[0], y - 0.05, q[1]) for q in ring]
            m.add(v, [tuple(range(n)), tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], color or mix("grass", "stone", 0.55), bevel=0.02, light=0.12, vary=0.04)
        for k in range(3):
            a = m.r(0, 6.28)
            tuft(m, x + math.cos(a) * r * 0.62, y, z + math.sin(a) * r * 0.62, m.r(0.13, 0.22), 4)


def layer(m, c, y0, y1, r, blocks, color, rz=None, span=(0.0, 6.2832), wild=0.07, inner=0.35, bevel=0.13, light=0.20, step=0.62, start=None, foot=1.0):
    """One layer of the cake: a few big stones around the middle c, with cracks between them. foot: how much wider it is below."""
    rz = rz or r
    whole = span[1] - span[0] > 6.2
    a = (m.r(0, 6.28) if start is None else start) if whole else span[0]
    cuts = [0.0]
    for _ in range(blocks):
        cuts.append(cuts[-1] + m.r(0.7, 1.3))
    cuts = [a + (span[1] - span[0]) * q / cuts[-1] for q in cuts]
    for a0, a1 in zip(cuts, cuts[1:]):
        out = m.r(-0.035, 0.035)
        gap = 0.05 / max(r, 0.5)
        n = max(2, round((a1 - a0) / step))
        own = [1 + m.r(-wild, wild) + out for _ in range(n + 1)]
        pts = []
        for y, f in ((y0, foot), (y0 + (y1 - y0) * m.r(0.55, 0.8), (1 + foot) / 2 + m.r(0.0, 0.03)), (y1, m.r(0.95, 0.99))):
            for i in range(n + 1):
                q = a0 + gap + (a1 - a0 - 2 * gap) * i / n
                pts.append((c[0] + math.cos(q) * r * own[i] * f, y, c[1] + math.sin(q) * rz * own[i] * f))
        for y in (y0, y1):
            for q in (a0 + gap, (a0 + a1) / 2, a1 - gap):
                pts.append((c[0] + math.cos(q) * r * inner, y, c[1] + math.sin(q) * rz * inner))
        m.hull(pts, color, bevel=bevel, light=light, vary=0.07)


def core(m, rings, color=DEEP, sides=9):
    """The dark inside, so nobody looks through the cracks. rings: (x, y, z, r)"""
    loft(m, [(x, y, z, r, r) for x, y, z, r in rings], color, sides=sides, wobble=0.04, vary=0, facevary=0)


def cells(m, outline, seeds, y0, y1, color, bevel=0.06, gap=0.05, light=0.24, lift=0.02):
    """A flat stone that has cracked into plates, one around every seed (x, z)."""
    for i, (sx, sz) in enumerate(seeds):
        poly = list(outline)
        for j, (ox, oz) in enumerate(seeds):
            if i == j:
                continue
            nx, nz = ox - sx, oz - sz
            far = math.hypot(nx, nz)
            nx, nz = nx / far, nz / far
            limit = (sx + nx * far / 2) * nx + (sz + nz * far / 2) * nz - gap / 2
            new = []
            for (x0, z0), (x1, z1) in zip(poly, poly[1:] + poly[:1]):
                d0, d1 = x0 * nx + z0 * nz - limit, x1 * nx + z1 * nz - limit
                if d0 <= 0:
                    new.append((x0, z0))
                if d0 * d1 < 0:
                    t = d0 / (d0 - d1)
                    new.append((x0 + (x1 - x0) * t, z0 + (z1 - z0) * t))
            poly = new
            if len(poly) < 3:
                break
        if len(poly) < 3:
            continue
        up = m.r(-lift, 0.0)
        m.add([(x, y0, z) for x, z in poly] + [(x, y1 + up, z) for x, z in poly],
              [tuple(range(len(poly))), tuple(range(len(poly), 2 * len(poly)))] + [(k, (k + 1) % len(poly), len(poly) + (k + 1) % len(poly), len(poly) + k) for k in range(len(poly))], color, bevel=bevel, light=light, vary=0.06)


def crooked(m, points, r0, r1, color, sides=6, **more):
    """A branch through several points."""
    n = len(points) - 1
    for i in range(n):
        a, b = r0 + (r1 - r0) * i / n, r0 + (r1 - r0) * (i + 1) / n
        m.log(points[i], tuple(Vector(points[i + 1]) + (Vector(points[i + 1]) - Vector(points[i])).normalized() * b * 0.4), a, color, r1=b, sides=sides, bevel=min(0.03, b * 0.3), light=0.13, wobble=0.04, **more)


def roots(m, spots, y=0.0):
    """Roots that hang out of the grass, over the edge."""
    for x, z, dx, dz, long in spots:
        crooked(m, [(x, y - 0.12, z), (x + dx, y - long * 0.35, z + dz), (x + dx * 1.15 + m.r(-0.1, 0.1), y - long, z + dz * 1.15)], 0.075, 0.02, "wood2", sides=5)


ROCKS = ("rock", "rock2", mix("rock", "stone", 0.45), "rock", mix("rock2", "cliff", 0.3))


def cake(m, plan, middle=(0.0, 0.0), first=0):
    """plan: (top, bottom, radius, x, z, stones) from above to below. A thin dark layer lies between two thick ones."""
    for i, (y1, y0, r, x, z, n) in enumerate(plan):
        c = (middle[0] + x, middle[1] + z)
        thin = y1 - y0 < 0.85
        layer(m, c, y0, y1 - (0.0 if thin else 0.05), r, n, ROCKS[(i + first) % 5] if not thin else "cliff", bevel=0.07 if thin else 0.14, foot=m.r(0.93, 1.05), wild=0.05 if thin else 0.075)
    core(m, [(middle[0] + x, y0 - 0.02, middle[1] + z, r * 0.80) for y1, y0, r, x, z, n in reversed(plan)] + [(middle[0] + plan[0][3], plan[0][0] - 0.1, middle[1] + plan[0][4], plan[0][2] * 0.80)])


# ---------------------------------------------------------------- the towers
def Rock_Tower_1():
    """The first landing. It leans to the left like a pile of plates that nobody dares to touch."""
    m = Model("Rock_Tower_1", 811)
    top = star(4.48, 11)
    turf(m, top, drop=(0.35, 0.95))
    stack(m, [[(x * 0.90, -1.55, z * 0.90) for x, z in top], [(x * 0.985, -0.95, z * 0.985) for x, z in top], [(x * 0.965, -0.08, z * 0.965) for x, z in top]], mix("rock", "stone", 0.5), bevel=0.10, vary=0.02)
    cake(m, [(-1.5, -2.1, 4.3, 0.1, 0.1, 4), (-2.1, -4.5, 4.75, -0.1, 0.1, 5), (-4.5, -5.1, 3.9, -0.4, 0.1, 3), (-5.1, -7.6, 4.35, -0.65, 0.0, 4), (-7.6, -10.6, 3.85, -1.1, 0.2, 4), (-10.6, -11.3, 3.2, -1.4, 0.1, 3),
             (-11.3, -14.4, 3.9, -1.75, 0.0, 4), (-14.4, -18.2, 4.4, -2.3, 0.2, 5), (-18.2, -18.9, 3.9, -2.6, 0.1, 3), (-18.9, -24.0, 5.0, -2.9, 0.0, 5), (-24.0, -33.0, 6.2, -3.3, 0.2, 5)])
    # one plate has slid out to the right, a stone fell on it
    m.hull([(3.0, -7.4, -1.9), (5.25, -7.7, -1.5), (5.4, -7.65, 0.6), (3.2, -7.3, 1.5), (3.0, -8.2, -1.7), (4.9, -8.35, -1.2), (4.9, -8.3, 0.4), (3.1, -8.2, 1.2)], mix("rock", "stone", 0.6), bevel=0.10)
    m.rock((4.5, -7.35, -0.5), (1.0, 0.8, 0.9), "rock2", points=12)
    tuft(m, 4.9, -7.62, 0.2, 0.5, 4)
    roots(m, ((1.4, -4.7, 0.1, -0.35, 1.7), (4.6, 1.2, 0.35, 0.05, 1.4), (-2.6, 4.4, -0.1, 0.35, 2.0)))
    patches(m, ((-1.6, -1.2, 1.5), (2.0, 1.4, 1.2), (0.6, -3.0, 0.9)))
    for x, z, s in ((3.9, -2.6, 0.50), (4.3, -1.9, 0.36), (-3.8, 2.6, 0.46), (-4.3, 1.8, 0.34), (-1.2, 4.6, 0.42), (2.6, 3.9, 0.40), (-2.9, -3.7, 0.36), (1.9, -4.4, 0.32)):
        tuft(m, x, 0, z, s, 5)
    m.occlude(reach=1.8, rays=20)
    return m


def Rock_Tower_2():
    """Lightning split it. Above it is still one, below it stands on two legs, and you see the sky between them."""
    m = Model("Rock_Tower_2", 822)
    top = star(4.15, 2)
    turf(m, top, drop=(0.35, 0.90))
    stack(m, [[(x * 0.88, -1.7, z * 0.88) for x, z in top], [(x * 0.99, -1.0, z * 0.99) for x, z in top], [(x * 0.965, -0.08, z * 0.965) for x, z in top]], mix("rock", "stone", 0.5), bevel=0.10, vary=0.02)
    cake(m, [(-1.65, -2.2, 3.9, 0, 0, 3), (-2.2, -4.0, 4.3, 0.05, 0, 5)], first=1)
    # the left leg is straight, the right one is broken at the knee
    cake(m, [(-4.0, -6.2, 2.05, -2.15, 0.1, 3), (-6.2, -6.8, 1.65, -2.25, 0.1, 3), (-6.8, -10.0, 2.0, -2.4, 0.1, 3), (-10.0, -13.4, 2.2, -2.55, 0.0, 3), (-13.4, -14.0, 1.9, -2.6, 0.0, 3), (-14.0, -17.4, 2.45, -2.5, 0.0, 3)], first=2)
    cake(m, [(-4.0, -5.7, 1.70, 2.15, -0.1, 3), (-5.7, -8.3, 1.45, 2.45, -0.1, 3), (-8.3, -8.9, 1.2, 2.65, -0.1, 3), (-8.9, -12.2, 1.65, 2.45, 0.0, 3), (-12.2, -14.8, 2.0, 2.15, 0.1, 3), (-14.8, -17.4, 2.5, 1.9, 0.1, 3)], first=0)
    cake(m, [(-17.4, -18.1, 4.1, -0.2, 0, 4), (-18.1, -22.5, 4.9, -0.2, 0, 5), (-22.5, -30.0, 5.9, -0.2, 0.1, 5)], first=3)
    # a stone hangs between the legs since that night
    m.rock((0.0, -9.6, 0.0), (1.55, 1.9, 1.5), mix("rock", "stone", 0.3), points=15, rot=(12, 30, 9), square=0.5)
    m.rock((0.35, -17.0, 0.2), (1.7, 1.0, 1.5), "rock2", points=13).rock((-0.5, -17.1, -0.7), (0.9, 0.7, 0.8), "rock", points=11)
    roots(m, ((-1.2, -4.35, -0.1, -0.3, 1.9), (3.6, -2.5, 0.25, -0.15, 1.5), (0.8, 4.4, 0.0, 0.35, 1.8)))
    patches(m, ((1.4, -1.4, 1.4), (-1.8, 1.6, 1.0), (-1.0, -3.0, 0.8)))
    for x, z, s in ((3.7, -2.0, 0.46), (-3.6, -2.5, 0.50), (-4.1, -1.7, 0.34), (3.0, 3.2, 0.44), (0.6, 4.4, 0.36), (-2.6, 3.5, 0.36), (1.0, -4.2, 0.34)):
        tuft(m, x, 0, z, s, 5)
    m.occlude(reach=1.8, rays=20)
    return m


def Rock_Tower_3():
    """The temple stands on it: a plate as wide as a square on a thin neck, much too heavy for it."""
    m = Model("Rock_Tower_3", 833)
    top = star(5.31, 13)
    turf(m, top, drop=(0.35, 1.0))
    stack(m, [[(x * 0.86, -1.9, z * 0.86) for x, z in top], [(x * 0.99, -1.1, z * 0.99) for x, z in top], [(x * 0.97, -0.08, z * 0.97) for x, z in top]], mix("rock", "stone", 0.5), bevel=0.11, vary=0.02)
    cake(m, [(-1.85, -2.5, 5.2, 0, 0, 4), (-2.5, -4.1, 5.1, 0.1, 0, 6), (-4.1, -4.7, 3.9, 0.15, 0, 4), (-4.7, -6.3, 3.85, 0.2, 0.1, 4), (-6.3, -8.6, 2.9, 0.25, 0.1, 4), (-8.6, -9.2, 2.45, 0.3, 0, 3), (-9.2, -12.0, 2.75, 0.3, 0, 4),
             (-12.0, -14.6, 3.4, 0.2, 0, 4), (-14.6, -15.3, 3.3, 0.1, 0, 3), (-15.3, -19.5, 4.6, 0.0, 0, 5), (-19.5, -28.0, 6.0, -0.1, 0, 5)], first=2)
    roots(m, ((-3.0, -5.6, -0.1, -0.35, 2.3), (0.7, -6.0, 0.05, -0.3, 1.6), (6.0, 1.0, 0.35, 0.05, 2.4), (-5.8, 1.6, -0.35, 0.1, 1.8)))
    patches(m, ((-4.4, -1.6, 1.1), (4.2, -2.6, 1.2), (4.6, 1.6, 0.9)))
    for x, z, s in ((4.8, -3.2, 0.50), (5.2, -2.4, 0.36), (-4.9, -2.9, 0.48), (-5.4, -2.1, 0.36), (-5.6, 1.8, 0.42), (5.0, 3.4, 0.44), (0.4, 5.9, 0.4), (-3.2, 5.0, 0.4), (-1.0, -5.6, 0.36), (2.4, -5.1, 0.34)):
        tuft(m, x, 0, z, s, 5)
    m.occlude(reach=2.0, rays=20)
    return m


def Rock_Tower_4():
    """The needle with the eye. Nobody lands here, its head is sharp. (0, 0, 0) is the middle of the hole."""
    m = Model("Rock_Tower_4", 844)
    cake(m, [(-3.0, -5.4, 4.3, 0, 0, 5), (-5.4, -6.1, 3.7, 0, 0, 3), (-6.1, -10.0, 4.1, 0.2, 0, 4), (-10.0, -10.7, 3.6, 0.2, 0, 3), (-10.7, -16.0, 4.8, 0.3, 0, 5), (-16.0, -26.0, 6.2, 0.3, 0, 5)], first=1)
    # stones around the eye
    n = 9
    for i in range(n):
        a0, a1 = i * 2 * math.pi / n + 0.1, (i + 0.94) * 2 * math.pi / n + 0.1
        mid = (a0 + a1) / 2
        wide = 1.75 + 0.45 * math.sin(mid * 2 + 0.6) + (0.7 if math.sin(mid) < -0.6 else 0.0)
        pts = [(math.cos(a) * r * k, math.sin(a) * r * 1.12 * k, z * d) for a in (a0, mid, a1) for r, k, d in ((2.1, m.r(0.98, 1.05), 1.25), (2.1 + wide, m.r(0.94, 1.04), 1.55)) for z in (-1, 1)]
        m.hull(pts, ROCKS[i % 5], bevel=0.13, light=0.2)
    # the sharp head
    for y0, y1, r, x in ((3.6, 5.6, 2.3, 0.3), (5.6, 7.5, 1.7, 0.6), (7.5, 9.6, 1.05, 1.0)):
        layer(m, (x, 0), y0, y1, r, 3, ROCKS[int(y0) % 5], rz=r * 0.72, foot=1.08, bevel=0.12)
    m.hull([(0.5, 9.5, -0.5), (1.8, 9.5, -0.4), (1.7, 9.5, 0.5), (0.6, 9.5, 0.5), (1.5, 11.6, 0.0), (1.75, 11.4, 0.1)], "rock", bevel=0.09)
    core(m, [(0.3, 3.2, 0, 1.2), (0.6, 7.4, 0, 0.9), (1.0, 9.4, 0, 0.5)], sides=7)
    for x, y, z, s in ((-3.7, -2.95, -0.8, 0.6), (3.4, -2.95, -0.9, 0.7), (-1.2, 3.5, -1.0, 0.45), (0.5, -2.35, -0.2, 0.5), (2.2, 5.6, -0.6, 0.4)):
        tuft(m, x, y, z, s, 5)
    m.occlude(reach=1.8, rays=18)
    return m


for n in (1, 2, 3):
    VIEWS[f"Rock_Tower_{n}"] = [(20, 14)]
VIEWS["Rock_Tower_4"] = [(20, 6)]


# ---------------------------------------------------------------- the hand
def Stone_Hand():
    """There was another giant once. (0, 0, 0) is the middle of the palm. The far side is four fingers, on the left the thumb."""
    m = Model("Stone_Hand", 851)
    pale, mid = mix("stone", "rock", 0.30), mix("rock", "stone", 0.35)
    palm = [(-4.55, -4.2), (4.45, -4.2), (4.8, -3.85), (4.8, 3.85), (4.5, 4.2), (-4.5, 4.2), (-4.8, 3.85), (-4.8, -3.95)]
    # flat plates with cracks: the lines of a hand
    cells(m, palm, [(-3.4, -2.9), (-0.9, -3.3), (2.4, -2.8), (-1.9, -0.9), (0.8, -0.8), (3.6, -0.2), (-3.8, 1.6), (-0.9, 1.7), (1.9, 1.9), (3.9, 3.2), (0.4, 3.7), (-2.6, 3.7)], -0.62, 0.0, "stone", bevel=0.07, gap=0.09, light=0.26)
    flat = lambda k, y, dx=0.0, dz=0.0: [(x * k + dx, y, z * k + dz) for x, z in palm]
    stack(m, [flat(0.96, -0.95), flat(0.96, -0.12)], DEEP, vary=0, facevary=0)
    n = 0
    for y1, y0, k, stones in ((-0.60, -1.45, 1.0, 7), (-1.45, -2.35, 0.94, 6), (-2.35, -3.2, 0.86, 5), (-3.2, -4.3, 0.72, 5)):
        n += 1
        sides = []  # the edge of the palm in layers, each a row of big stones
        for (x0, z0), (x1, z1) in zip(palm, palm[1:] + palm[:1]):
            sides.append(((x0, z0), (x1, z1)))
        for (x0, z0), (x1, z1) in sides:
            length = math.hypot(x1 - x0, z1 - z0)
            count = max(1, round(length / 2.6))
            cuts = [0.0] + sorted((j + m.r(-0.2, 0.2)) / count for j in range(1, count)) + [1.0]
            for a, b in zip(cuts, cuts[1:]):
                p, q = Vector((x0 + (x1 - x0) * a, 0, z0 + (z1 - z0) * a)), Vector((x0 + (x1 - x0) * b, 0, z0 + (z1 - z0) * b))
                g = (q - p).normalized() * 0.03
                p, q = p + g, q - g
                pts = []
                for y, f in ((y1 - 0.02, m.r(0.985, 1.005)), ((y0 + y1) / 2, m.r(1.0, 1.02)), (y0 + 0.02, m.r(0.93, 0.97))):
                    for s in (p, q):
                        pts.append((s.x * k * f - (1 - k) * 0.9, y + m.r(-0.03, 0.03), s.z * k * f + (1 - k) * 0.6))
                for y in (y0 + 0.02, y1 - 0.02):
                    for s in (p, q):
                        pts.append((s.x * k * 0.6, y, s.z * k * 0.6))
                m.hull(pts, (mid, "rock", "rock2", "rock")[n % 4], bevel=0.12 if n < 3 else 0, light=0.2, vary=0.08)
    # the wrist goes down into the mist, a little to the side
    plan = [(-4.2, -7.0, 3.3, -0.75, 0.4, 5), (-7.0, -7.6, 2.95, -0.85, 0.5, 4), (-7.6, -11.6, 3.35, -0.95, 0.7, 5), (-11.6, -16.4, 3.6, -1.2, 1.1, 5), (-16.4, -17.0, 3.2, -1.4, 1.3, 4), (-17.0, -28.0, 4.2, -1.7, 1.7, 5)]
    cake(m, plan, first=1)
    # the ball of the thumb: a tilted block of 3.4 x 3 x 5 m
    m.push((-5.0, -1.0, -1.6), (0, 0, 14))
    for z0, z1, c in ((-2.5, -0.55, pale), (-0.55, 1.1, mid), (1.1, 2.5, pale)):
        m.hull([(x * sx, y, z) for z in (z0 + 0.04, z1 - 0.04) for y, sx in ((-1.45, 0.8), (0.75, 1.0), (1.47, 0.86)) for x in (-1.70 + m.r(0, 0.08), 1.70 - m.r(0, 0.08))], c, bevel=0.17, light=0.22)
    m.box((0, -0.1, 0), (3.0, 2.4, 4.7), DEEP, bevel=0, crooked=0, vary=0)
    m.pop()
    m.hull([(-6.2, -2.2, -3.6), (-6.5, -2.4, 0.4), (-3.5, -2.6, -3.9), (-3.4, -2.6, 0.8), (-4.6, -4.6, -2.0), (-3.0, -5.0, -0.2), (-3.2, -4.8, -2.4)], "rock2", bevel=0.14)
    def segments(size, cuts, colors, bevel=0.20):
        """A finger bone after the other along y, with a crack at every joint."""
        w, t, d = size
        for (a, b), c in zip(zip(cuts, cuts[1:]), colors):
            y0, y1 = -t / 2 + t * a, -t / 2 + t * b
            pts = []
            for y, k in ((y0 + 0.03, 0.90), (y0 + (y1 - y0) * 0.25, 1.0), (y0 + (y1 - y0) * 0.75, 0.985), (y1 - 0.03, 0.90)):
                for sx, sz in ((-1, -0.55), (-1, 0.55), (1, -0.55), (1, 0.55), (-0.6, -1), (0.6, -1), (-0.6, 1), (0.6, 1)):
                    pts.append((sx * w / 2 * k * m.r(0.97, 1.03), y, sz * d / 2 * k * m.r(0.97, 1.03)))
            m.hull(pts, c, bevel=bevel * 0.7, light=0.22, vary=0.06)
        m.box((0, 0, 0), (w * 0.8, t * 0.94, d * 0.8), DEEP, bevel=0, crooked=0, vary=0)
    for i, (x, tall, tilt) in enumerate(((-3.6, 4.4, 7), (-1.2, 6.2, 3), (1.2, 5.4, -2), (3.4, 3.6, -9))):
        m.push((x, tall / 2 - 0.4, 3.0), (5, 0, tilt))
        segments((1.98, tall + 0.8, 2.04), (0, 0.42, 1.0) if tall < 5 else (0, 0.30, 0.66, 1.0), (pale, mid, pale) if i % 2 else (mid, pale, mid))
        m.pop()
        tx = x - math.sin(math.radians(tilt)) * tall
        m.push((tx, tall + 0.1, 2.2), (28, 0, tilt))
        m.hull([(sx * 0.9 * kx * m.r(0.97, 1.03), y, z) for z, kx, y0, y1 in ((-1.47, 0.72, -0.50, 0.42), (-1.15, 0.94, -0.80, 0.74), (0.5, 1.0, -0.85, 0.86), (1.45, 0.86, -0.72, 0.66)) for sx in (-1, 1) for y in (y0, y1)], (pale, mid)[i % 2], bevel=0.15, light=0.24)
        # the nail, one is missing
        if i != 3:
            m.hull([(sx * w, y, z) for z, w, y in ((-1.44, 0.40, 0.50), (-1.10, 0.58, 0.84), (-0.35, 0.56, 0.95), (-0.12, 0.42, 0.94)) for sx in (-1, 1)] + [(0, 0.6, -0.5)], "stone2", bevel=0.05, light=0.3)
        m.pop()
    m.push((-6.9, 1.4, -2.4), (-6, 0, 26))
    segments((2.24, 4.6, 2.34), (0, 0.55, 1.0), (mid, pale))
    m.hull([(sx * w, y, -1.17 - o) for y, w, o in ((0.75, 0.55, 0.0), (1.1, 0.68, 0.10), (1.9, 0.62, 0.10), (2.2, 0.40, -0.02)) for sx in (-1, 1)] + [(0, 1.4, -0.9)], "stone2", bevel=0.05, light=0.3)
    m.pop()
    # the ring. Its stone is gone
    gold = mix("metal", "hay", 0.45)
    m.push((-1.2, 2.2, 3.05), (5, 0, 3))
    for sx, sz, w, d in ((0, -1.10, 2.36, 0.20), (0, 1.10, 2.36, 0.20), (-1.08, 0, 0.20, 2.2), (1.08, 0, 0.20, 2.2)):
        m.box((sx, 0, sz), (w, 0.50, d), gold, bevel=0.05, crooked=0.01, light=0.3)
        m.box((sx * 1.03, 0.0, sz * 1.03), (w * 0.98 if w > 1 else w, 0.10, d * 0.98 if d > 1 else d), mix(gold, "shadow", 0.45), bevel=0, crooked=0)
    m.box((0, 0.05, -1.24), (0.95, 0.80, 0.16), gold, bevel=0.06, light=0.3)
    m.lathe((0, 0.05, -1.30), [(0.30, 0.0), (0.30, 0.06), (0.22, 0.06), (0.20, 0.01), (0.0, 0.01)], "shadow", sides=8, rot=(-90, 0, 0))
    m.pop()
    # grass has come back into the cracks
    for x, z, s in ((-2.65, -2.1, 0.40), (0.75, -2.2, 0.34), (2.4, 0.7, 0.42), (-2.4, 0.5, 0.36), (4.4, 1.6, 0.46), (-0.2, 2.6, 0.40), (2.3, 3.0, 0.44), (-4.4, 2.8, 0.46), (4.0, -3.4, 0.36)):
        tuft(m, x, -0.03, z, s, 5)
    for x, y, z, s in ((-3.6, 4.4, 3.9, 0.4), (1.2, 5.6, 3.7, 0.45), (-7.7, 3.6, -2.0, 0.42)):
        tuft(m, x, y, z, s, 4)
    m.occlude(reach=1.6, rays=22)
    return m


def Stone_Finger():
    """The finger that broke off stands alone in the mist. You land on its tip, the nail (2.7 x 1.9 x 0.5 m) hides you."""
    m = Model("Stone_Finger", 861)
    pale, mid = mix("stone", "rock", 0.30), mix("rock", "stone", 0.35)
    tip = star(2.6, 8)
    turf(m, [(x * 0.99, z * 0.99) for x, z in tip], drop=(0.35, 0.95))  # grass has grown over the tip, like on every tower you can land on
    patches(m, ((-1.5, -1.3, 0.9), (1.9, -0.7, 0.7), (-1.9, 1.3, 0.6)))
    stack(m, [[(x * 0.90, -1.9, z * 0.90) for x, z in tip], [(x * 0.985, -1.0, z * 0.985) for x, z in tip], [(x * 0.96, -0.30, z * 0.96) for x, z in tip]], mid, bevel=0.12, vary=0.02)
    # long bones, thick knuckles with folds, like a finger that points up
    cake(m, [(-1.8, -5.2, 2.95, 0.0, 0, 4), (-5.2, -5.8, 2.6, 0.05, 0, 3), (-5.8, -7.4, 3.25, 0.1, 0, 5), (-7.4, -8.0, 2.75, 0.1, 0, 3), (-8.0, -13.0, 3.05, 0.25, 0.1, 4), (-13.0, -13.7, 2.8, 0.35, 0.1, 3), (-13.7, -15.4, 3.55, 0.4, 0.1, 5), (-15.4, -24.0, 3.6, 0.6, 0.2, 5)], first=0)
    # the nail
    m.hull([(x, y, z) for x, y in ((-1.0, -0.6), (1.7, -0.6), (1.71, 0.62), (0.98, 1.80), (0.35, 1.93), (-0.72, 1.74), (-1.02, 1.2)) for z in (0.90, 1.40)] + [(0.35, 0.4, 1.50), (0.35, 1.2, 1.48)], "stone2", bevel=0.09, light=0.28)
    # one corner has broken off and hangs a little lower
    m.hull([(x + 0.06, y - 0.07, z) for x, y in ((1.71, 0.72), (1.74, 1.15), (1.42, 1.66), (1.10, 1.79)) for z in (0.95, 1.38)], "stone2", bevel=0.06, light=0.28)
    m.hull([(0.35 + math.cos(k * 0.449) * 0.86, 0.12 + math.sin(k * 0.449) * 0.52, z) for k in range(8) for z in (0.86, 0.95)], mix("stone2", "cloth", 0.35), bevel=0.03, light=0.2)  # the pale moon of a nail
    m.hull([(-1.25, -0.02, 0.80), (2.0, -0.02, 0.80), (-1.15, 0.20, 0.92), (1.85, 0.20, 0.92), (-1.25, -0.02, 1.6), (2.0, -0.02, 1.6), (-1.1, 0.16, 1.46), (1.8, 0.16, 1.46)], mid, bevel=0.05)
    for x, z, s in ((-2.3, -1.6, 0.42), (2.4, -1.4, 0.36), (-2.7, 0.5, 0.34), (1.2, -2.6, 0.30), (2.6, 1.2, 0.36), (0.1, -0.9, 0.24)):
        tuft(m, x, -0.02, z, s, 5)
    m.occlude(reach=1.5, rays=20)
    return m


VIEWS["Stone_Hand"] = [(-14, 20), (30, 8)]
VIEWS["Stone_Finger"] = [(20, 14)]


# ---------------------------------------------------------------- the temple
def Temple():
    """Small, and most of its roof is gone. On the back wall a hand with a lamp in it: people here knew the giants.
    (0, 0, 0) is the middle of the third tower."""
    m = Model("Temple", 871)
    pale = mix("stone2", "stone", 0.4)
    cells(m, [(-3.6, -2.4), (3.4, -2.4), (3.4, 4.2), (-3.6, 4.2)], [(-2.6, -1.7), (-0.6, -1.6), (1.5, -1.9), (2.9, -0.9), (-2.8, 0.4), (-1.0, 0.7), (0.9, 0.3), (2.6, 1.1), (-2.3, 2.5), (0.0, 2.6), (2.0, 2.9), (-3.0, 3.9), (0.9, 3.9), (3.2, 3.8)], -0.2, 0.24, "stone", bevel=0.045, gap=0.06, lift=0.015)
    m.box((-0.1, -0.02, 0.9), (6.8, 0.36, 6.4), DEEP, bevel=0, crooked=0, vary=0)
    def column(x, z, h, whole):
        m.box((x, 0.36, z), (1.08, 0.26, 1.08), "stone", bevel=0.05, crooked=0.03, rot=(0, m.r(-4, 4), 0))
        y, i = 0.46, 0
        end = 0.2 + h - (0.42 if whole else 0.0)
        while y < end - 0.05:
            t = min(m.r(0.85, 1.25), end - y)
            if end - y - t < 0.35:
                t = end - y
            last = not whole and y + t >= end - 0.05
            r = 0.44 - 0.012 * y
            if last:
                m.hull([(math.cos(a * 0.785) * r, 0, math.sin(a * 0.785) * r) for a in range(8)] + [(math.cos(a * 0.785) * r * 0.97, t * (1.0 if a in (0, 1, 2) else 0.62 if a in (3, 7) else 0.40), math.sin(a * 0.785) * r * 0.97) for a in range(8)], pale, bevel=0.04) if False else m.push((x, y, z)).hull([(math.cos(a * 0.785) * r, 0, math.sin(a * 0.785) * r) for a in range(8)] + [(math.cos(a * 0.785) * r * 0.97, t * (1.0 if a in (0, 1, 2, 3) else 0.72), math.sin(a * 0.785) * r * 0.97) for a in range(8)], pale, bevel=0.04).pop()
            else:
                m.lathe((x + m.r(-0.03, 0.03), y, z + m.r(-0.03, 0.03)), [(r, 0.0), (r * 1.01, t * 0.5), (r * 0.98, t - 0.03)], pale, sides=8, rot=(0, m.r(0, 45), 0), wobble=0.02, bevel=0.045, vary=0.07)
            y += t
            i += 1
        if whole:
            m.box((x, 0.2 + h - 0.32, z), (0.98, 0.22, 0.98), "stone", bevel=0.05, crooked=0.02).box((x, 0.2 + h - 0.12, z), (1.22, 0.24, 1.16), pale, bevel=0.05, crooked=0.02)
    column(-2.8, 3.4, 4.4, True), column(2.6, 3.4, 4.4, True), column(-0.1, 3.4, 4.4, True), column(2.6, -1.6, 2.9, False), column(-2.8, -1.6, 1.5, False)
    # the beam has a crack, the gable has lost its right corner
    for a, b, tilt in ((-3.6, -0.9, 0.4), (-0.86, 1.5, -0.3), (1.54, 3.4, -1.2)):
        m.box(((a + b) / 2, 4.84, 3.4), (b - a, 0.62, 1.12), "stone", bevel=0.07, crooked=0.025, rot=(0, 0, tilt))
    m.hull([(-3.75, 5.16, z) for z in (2.86, 3.94)] + [(-3.75, 5.36, z) for z in (2.86, 3.94)] + [(-0.2, 6.62, z) for z in (2.9, 3.9)] + [(1.05, 6.22, z) for z in (2.9, 3.9)] + [(1.35, 5.16, z) for z in (2.86, 3.94)], pale, bevel=0.08)
    m.hull([(1.45, 5.16, 2.9), (1.45, 5.16, 3.9), (2.35, 5.16, 2.9), (2.2, 5.16, 3.8), (1.40, 5.95, 3.0), (1.45, 5.85, 3.8), (1.95, 5.6, 3.3)], "stone", bevel=0.06)
    m.lathe((-0.9, 5.72, 2.90), [(0.44, 0.0), (0.44, 0.07), (0.32, 0.07), (0.30, 0.02), (0.0, 0.02)], "stone", sides=10, rot=(-90, 0, 0), bevel=0.015)
    # two plates of the roof still lie on the beam and look out to the front
    m.box((-2.35, 5.05, 2.35), (2.5, 0.24, 2.3), pale, rot=(4, 2, 1), bevel=0.06, crooked=0.05)
    m.hull([(-1.0, 4.98, 2.9), (1.1, 4.98, 2.9), (-0.95, 5.2, 2.9), (1.1, 5.2, 2.9), (-0.9, 4.86, 1.75), (0.0, 4.88, 1.35), (0.7, 4.92, 2.1), (-0.9, 5.06, 1.75), (0.0, 5.08, 1.35), (0.7, 5.12, 2.1)], "stone", bevel=0.05)
    # the back wall, x -2.4 to 0.8
    m.masonry(-2.4, 0.8, 0.2, 3.1, 2.9, 3.3, "stone", row=0.72, bevel=0.05, loose=0.02)
    cut = mix("stone2", "cloth", 0.10)
    m.push((-0.8, 1.72, 2.87))
    # cut out of the wall in the same way as the big hand below: square fingers in three pieces, bent at the tip, the thumb apart
    for x, h, tilt, w in ((-0.42, 0.70, 8, 0.23), (-0.15, 0.92, 2, 0.25), (0.13, 0.84, -3, 0.25), (0.39, 0.60, -9, 0.22)):
        m.push((x, 0.36, 0), (0, 0, tilt))
        for k, (y0, y1, out) in enumerate(((0.0, 0.42, 0.0), (0.42, 0.76, -0.015), (0.76, 1.0, -0.05))):
            m.box((0, (y0 + y1) / 2 * h, out), (w - 0.012 * k, (y1 - y0) * h - 0.025, 0.12 + k * 0.03), cut, bevel=0.035, crooked=0.008, light=0.3)
        m.pop()
    m.box((-0.24, 0.05, 0), (0.50, 0.58, 0.11), cut, bevel=0.05, crooked=0.02, light=0.3).box((0.27, 0.06, 0), (0.48, 0.56, 0.11), cut, bevel=0.05, crooked=0.02, light=0.3)
    m.box((-0.62, 0.10, 0), (0.24, 0.34, 0.12), cut, rot=(0, 0, 30), bevel=0.04, light=0.3).box((-0.80, 0.38, -0.02), (0.21, 0.30, 0.14), cut, rot=(0, 0, 18), bevel=0.04, light=0.3)
    m.box((0.02, -0.46, 0), (0.74, 0.40, 0.11), cut, bevel=0.05, crooked=0.02, light=0.3).box((0.02, -0.80, 0), (0.86, 0.22, 0.15), cut, bevel=0.05, crooked=0.02, light=0.3)
    m.lathe((0, 0.06, -0.04), [(0.27, 0.0), (0.27, 0.05), (0.18, 0.05), (0.16, 0.0), (0.0, 0.0)], "stone", sides=10, rot=(-90, 0, 0), bevel=0.012)
    m.pop()
    # what people brought here: a bowl, three candles that burned down, a button like an eye
    m.box((-0.8, 0.40, 2.50), (1.7, 0.32, 0.55), pale, bevel=0.05, crooked=0.03)
    m.lathe((-0.95, 0.56, 2.48), [(0.10, 0.0), (0.20, 0.10), (0.22, 0.16), (0.16, 0.13), (0.05, 0.06)], "rust", sides=9)
    for x, h in ((-1.45, 0.16), (-1.30, 0.09), (-0.45, 0.13)):
        m.log((x, 0.55, 2.46), (x, 0.56 + h, 2.46), 0.045, "hay", sides=6, bevel=0.01)
    m.lathe((-0.20, 0.555, 2.45), [(0.075, 0.0), (0.08, 0.02), (0.05, 0.03)], "shadow", sides=8)
    # the part of the roof that came down: 2.6 x 0.5 x 1.4 m
    m.push((4.0, 0.7, 1.4), (0, 24, -28))
    m.box((-0.42, 0, 0), (1.72, 0.5, 1.4), pale, bevel=0.07, crooked=0.05).box((0.88, -0.02, 0.0), (0.82, 0.46, 1.34), "stone", bevel=0.07, crooked=0.06, rot=(0, 4, 3))
    m.pop()
    m.rock((3.1, 0.38, 0.35), (0.6, 0.36, 0.5), "stone", points=11).rock((5.1, 0.10, 0.8), (0.5, 0.36, 0.45), pale, points=11)
    for x, z, s in ((-3.7, -0.9, 0.4), (-1.6, -2.5, 0.34), (3.5, -0.2, 0.4), (1.0, 2.4, 0.28), (-3.5, 3.9, 0.4), (0.4, -0.55, 0.22)):
        tuft(m, x, 0.02 if abs(x) > 3.4 or z < -2.4 else 0.20, z, s, 5)
    m.part("Bell", (1.3, 4.50, 3.4))
    m.log((1.3, 4.55, 3.4), (1.3, 4.05, 3.4), 0.03, STRAW, sides=4, bevel=0)
    m.lathe((1.3, 3.42, 3.4), [(0.36, 0.0), (0.33, 0.08), (0.24, 0.24), (0.20, 0.48), (0.10, 0.62), (0.03, 0.66)], mix("metal", "hay", 0.45), sides=10, bevel=0.015)
    m.ball((1.3, 3.40, 3.4), (0.07, 0.10, 0.07), "metal", detail=1)
    m.occlude(reach=1.0, rays=22, ground=0.0)
    return m


VIEWS["Temple"] = [(-24, 14), (28, 14)]


# ---------------------------------------------------------------- small things on the towers
def bent(name, seed, points, leaves, fat):
    m = Model(name, seed)
    bark = mix("wood", "wood2", 0.55)
    crooked(m, points, fat, fat * 0.36, bark, sides=7)
    for a, long in ((35, 1.0), (150, 0.8), (265, 1.1)):
        d = Vector((math.cos(math.radians(a)), 0, math.sin(math.radians(a))))
        m.log(tuple(d * 0.08 + Vector((0, 0.22, 0))), tuple(d * long * fat * 3.4 + Vector((0, -0.10, 0))), fat * 0.55, bark, r1=0.03, sides=5, bevel=0.015, light=0.13)
    for branch, (x, y, z, rx, rz, tall, tilt) in leaves:
        a, b = Vector(branch), Vector((x, y + tall * 0.35, z))
        m.log(tuple(a), tuple(b), fat * 0.38, bark, r1=fat * 0.16, sides=5, bevel=0.01, light=0.13)
        canopy(m, (x, y, z), rx, rz, tall, mix("tree", "grass2", m.r(0.1, 0.4)), lobes=6, tilt=(0, m.r(0, 60), tilt))
    m.occlude(reach=0.8, rays=20, ground=0.0)
    return m


def Bent_Tree_a():
    """The wind has bent it for a hundred years: it leans to +x, and so do its leaves. 4.4 m."""
    return bent("Bent_Tree_a", 41, [(0, -0.2, 0), (0.10, 0.9, 0.05), (0.55, 1.9, 0.0), (1.35, 2.7, -0.05), (2.35, 3.15, 0.0)],
                [((1.2, 2.6, 0), (0.95, 3.10, -0.45, 1.00, 0.72, 0.62, -9)), ((1.9, 2.95, 0), (2.05, 3.35, 0.45, 1.20, 0.80, 0.70, -8)), ((2.3, 3.1, 0), (3.20, 3.00, -0.15, 1.15, 0.75, 0.60, -14)), ((0.4, 1.6, 0), (1.15, 1.75, 0.55, 0.62, 0.45, 0.40, -12))], 0.22)


def Bent_Tree_b():
    """Its smaller sister has two trunks, one of them is dead. 3.2 m."""
    m = bent("Bent_Tree_b", 43, [(0, -0.2, 0), (-0.12, 0.7, 0), (0.12, 1.45, 0.05), (0.75, 2.05, 0.05), (1.55, 2.30, 0.0)],
             [((0.6, 1.9, 0), (0.35, 2.30, 0.35, 0.80, 0.60, 0.52, -6)), ((1.4, 2.2, 0), (1.70, 2.40, -0.15, 1.05, 0.70, 0.60, -13))], 0.17)
    return m


def flag(name, seed, tall, long, wide, colors, tails=True):
    """A pole and a long cloth in three pieces that hang on each other. It points to +z, where the wind goes."""
    m = Model(name, seed)
    m.log((0, -0.4, 0), (0.06, tall, -0.10), 0.075, DARKWOOD, r1=0.05, sides=6, bevel=0.015)
    m.ball((0.06, tall + 0.07, -0.10), (0.10, 0.12, 0.10), "metal", detail=1, smooth=False)
    for i, (x, z) in enumerate(((0.22, 0.1), (-0.16, 0.18), (-0.05, -0.22), (0.12, -0.2))):
        m.rock((x, 0.06, z), (0.32, 0.26, 0.28), "stone", points=10)
    for y in (tall - 0.18, tall - 0.18 - wide * 0.9):
        m.lathe((0.05, y, -0.09), [(0.085, -0.04), (0.095, 0.0), (0.085, 0.04)], STRAW, sides=6)
    parts, y = 3, tall - 0.16
    height = lambda t: y - 0.35 * t * t * 1.6 + 0.10 * math.sin(t * 7)
    side = lambda t: 0.05 + 0.13 * math.sin(t * 8.5)
    width = lambda t: wide * (1 - 0.42 * t)
    for i in range(parts):
        t0, t1 = i / parts, (i + 1) / parts
        m.part(f"Cloth_{i + 1}", (side(t0), height(t0) - width(t0) / 2, long * t0))
        n = 4
        for k in range(n):
            a, b = t0 + (t1 - t0) * k / n, t0 + (t1 - t0) * (k + 1) / n
            c = colors[(i * n + k) // 2 % len(colors)]
            low0, low1 = height(a) - width(a) - (0.05 if k % 2 else 0), height(b) - width(b) - (0.05 if not k % 2 else 0)
            end = tails and i == parts - 1 and k == n - 1
            pts = [(side(a), height(a), long * a), (side(b), height(b), long * b)] + ([(side(b) - 0.02, height(b) - width(b) * 0.5, long * (b - 0.10))] if end else []) + [(side(b), low1, long * b), (side(a), low0, long * a)]
            q = len(pts)
            m.add([(p[0] - 0.018, p[1], p[2]) for p in pts] + [(p[0] + 0.018, p[1], p[2]) for p in pts], [tuple(range(q)), tuple(range(q, 2 * q))] + [(j, (j + 1) % q, q + (j + 1) % q, q + j) for j in range(q)], c, vary=0.04)
    m.occlude(reach=0.3, strength=0.3, rays=12, ground=0.0)
    return m


def Wind_Flags_a():
    return flag("Wind_Flags_a", 51, 4.6, 4.6, 0.85, (mix("plum", "wall2", 0.25), mix("hay", "wall2", 0.35)))


def Wind_Flags_b():
    return flag("Wind_Flags_b", 57, 5.0, 3.9, 0.70, (mix("tree", "wall2", 0.45), mix("crystal", "wall2", 0.55), mix("tree", "wall2", 0.45)), tails=False)


def planks_on_ropes(m, line, gone, wide=2.3):
    """Planks between two ropes that follow a line of points."""
    pts = [Vector(p) for p in line]
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        way = (b - a).normalized()
        for s in (-1, 1):
            m.log(tuple(a + Vector((s * wide * 0.44, 0, 0))), tuple(b + Vector((s * wide * 0.44, 0, 0))), 0.04, STRAW, sides=4, bevel=0, vary=0.03)
        if i in gone:
            continue
        c = (a + b) / 2
        tilt = math.degrees(math.atan2(way.z, -way.y))  # hangs along its rope
        m.box(tuple(c), (wide + m.r(-0.15, 0.15), 0.36, 0.09), "wood2", bevel=0.025, crooked=0.025, rot=(-tilt, m.r(-4, 4), m.r(-7, 7) + (24 if i + 1 in gone else 0)), vary=0.14)


def Rope_Bridge():
    """It has torn and hangs down the first tower. (0, 0, 0) is the edge of the tower between its two posts, it hangs at -z."""
    m = Model("Rope_Bridge", 61)
    for s in (-1, 1):
        m.log((s * 1.2, -0.7, 0.35), (s * 1.24, 1.30, 0.10), 0.13, DARKWOOD, r1=0.11, sides=7, bevel=0.025, cut="wood2")
        for y in (0.75, 0.95):
            m.lathe((s * 1.23, y, 0.17), [(0.15, -0.05), (0.17, 0.0), (0.15, 0.05)], STRAW, sides=7, rot=(0, 0, 8 * s))
        m.log((s * 1.22, 0.85, 0.10), (s * 1.05, 0.05, -0.62), 0.045, STRAW, sides=4, bevel=0)
    planks_on_ropes(m, [(0, 0.06, -0.25), (0, 0.04, -0.62), (0.02, -0.28, -0.86), (0.05, -0.72, -0.90), (0.08, -1.18, -0.92), (0.10, -1.64, -0.95), (0.13, -2.10, -0.98), (0.12, -2.56, -0.96), (0.10, -3.02, -0.95), (0.06, -3.48, -0.98), (0.0, -3.94, -1.0), (-0.08, -4.40, -0.98), (-0.16, -4.86, -0.95), (-0.22, -5.3, -0.95)], gone=(5, 9, 10))
    for s, long in ((-1, 2.2), (1, 1.3)):
        m.log((-0.22 + s * 1.01, -5.3, -0.95), (-0.35 + s * 1.05, -5.3 - long, -0.92), 0.04, STRAW, r1=0.02, sides=4, bevel=0)
    m.occlude(reach=0.6, rays=16)
    return m


def Rope_Bridge_End():
    """The other end, at the back door of the mill: two posts, one plank, and ropes that lead nowhere. It looks to +z."""
    m = Model("Rope_Bridge_End", 63)
    for s, tilt in ((-1, 0.16), (1, 0.30)):
        m.log((s * 1.2, -0.7, -0.10), (s * 1.24, 1.32, tilt), 0.13, DARKWOOD, r1=0.11, sides=7, bevel=0.025, cut="wood2")
        for y in (0.78, 0.98):
            m.lathe((s * 1.23, y, tilt * 0.6), [(0.15, -0.05), (0.17, 0.0), (0.15, 0.05)], STRAW, sides=7, rot=(6, 0, 5 * s))
    crooked(m, [(-1.22, 0.86, 0.2), (-1.18, 0.10, 0.55), (-1.16, -1.1, 0.62), (-1.10, -2.4, 0.60)], 0.045, 0.02, STRAW, sides=4)
    crooked(m, [(1.22, 0.86, 0.3), (1.16, 0.05, 0.60), (1.20, -0.7, 0.66)], 0.045, 0.02, STRAW, sides=4)
    m.box((-0.55, -0.55, 0.62), (1.7, 0.34, 0.09), "wood2", bevel=0.025, crooked=0.02, rot=(4, 3, -52), vary=0.1)
    m.box((0.05, 0.05, 0.12), (2.3, 0.10, 0.36), "wood2", bevel=0.025, crooked=0.02, rot=(0, 2, 0))
    m.occlude(reach=0.5, rays=16)
    return m


def Camp():
    """Somebody waited here for a friend who had no feather: a cold fire, two blankets, two cups. One of them is still full."""
    m = Model("Camp", 67)
    for i in range(8):
        a = i * 0.785 + m.r(-0.12, 0.12)
        m.rock((math.cos(a) * 0.56, 0.06, math.sin(a) * 0.56), (m.r(0.24, 0.36), 0.24, 0.26), "stone", points=10, rot=(0, -math.degrees(a), 0))
    m.ball((0, 0.0, 0), (0.42, 0.06, 0.42), "shadow", detail=1, smooth=False)
    for a in (20, 95, 160):
        d = Vector((math.cos(math.radians(a)), 0, math.sin(math.radians(a))))
        m.log(tuple(d * 0.44 + Vector((0, 0.06, 0))), tuple(-d * 0.18 + Vector((0, 0.30, 0))), 0.065, mix("wood", "shadow", 0.5), sides=5, bevel=0.012, cut="shadow")
    for z, c, yaw in ((-1.35, mix("plum", "wall2", 0.25), 20), (-0.35, mix("tree", "wall2", 0.5), 28)):
        m.push((1.55, 0, z), (0, yaw, 0))
        m.box((0.05, 0.06, 0), (1.55, 0.12, 0.66), c, bevel=0.04, crooked=0.03)
        for x in (-0.35, 0.05, 0.45):
            m.box((x, 0.065, 0), (0.09, 0.128, 0.672), mix(c, "hay", 0.6), bevel=0, crooked=0.0)
        m.log((-0.66, 0.17, -0.30), (-0.66, 0.17, 0.30), 0.12, mix("hay", "wall2", 0.4), sides=7, bevel=0.03)
        m.pop()
    m.lathe((0.75, 0.0, 0.32), [(0.07, 0.0), (0.085, 0.13), (0.06, 0.12)], "metal", sides=8).lathe((0.95, 0.03, 0.62), [(0.07, 0.0), (0.085, 0.13), (0.06, 0.03)], "metal", sides=8, rot=(78, 30, 0))
    # his bag, packed and never used
    m.push((-0.95, 0, -0.75), (0, -30, -8))
    m.ball((0, 0.30, 0), (0.30, 0.34, 0.22), mix("rust", "wood2", 0.55), detail=2, smooth=False, lumps=0.12, shape=lambda p: (p.x, max(p.y, -0.86), p.z))
    m.box((0, 0.44, -0.15), (0.40, 0.26, 0.14), mix("rust", "wood2", 0.75), bevel=0.04).log((-0.32, 0.68, 0.0), (0.32, 0.68, 0.0), 0.10, mix("hay", "wall2", 0.4), sides=7, bevel=0.025)
    m.pop()
    m.occlude(reach=0.5, rays=20, ground=0.0)
    return m


def Lean_To():
    """The roof of somebody who waited for the wind: two forked poles, a bed sheet with patches, and stones that hold it down. -z is the side where one sleeps.
    It fills a slanting block of 3.4 x 2.1 x 0.5 m that hides you from the light. The marks on the pole are nights."""
    m = Model("Lean_To", 68)
    sheet_, back = mix("plum", "wall2", 0.35), mix("plum", "shadow", 0.45)
    m.push((0, 0, 0.0), (-14, 0, 0))
    for x, lean, tall in ((-1.62, 3, 2.42), (1.60, -4, 2.30)):
        top = (x + math.tan(math.radians(lean)) * tall * -1, tall, 0.02)
        m.log((x, -0.25, 0.0), top, 0.085, "wood", r1=0.065, sides=6, bevel=0.015, cut="wood2")
        for s in (-1, 1):
            m.log((top[0], top[1] - 0.12, 0.02), (top[0] + s * 0.13, top[1] + 0.16, 0.02), 0.05, "wood", r1=0.035, sides=5, bevel=0.01, cut="wood2")
    m.log((-2.02, 2.22, 0.0), (1.98, 2.12, 0.0), 0.075, "wood2", sides=6, bevel=0.015, cut="hay", rings=3, bend=-0.05)
    # the sheet hangs over the pole and is stretched to the ground
    def cloth(off):
        return lambda u, v: (-1.72 + 3.44 * u + 0.05 * math.sin(v * 5), 2.26 - 0.10 * u - v * 2.34 + (0.05 * math.sin(u * 11) if v > 0.9 else 0), off + 0.10 * math.sin(math.pi * v) * (0.6 + 0.4 * math.sin(u * 7)) - 0.03 * math.cos(u * 14) * v)
    m.sheet(cloth(0.10), 14, 8, sheet_, thick=0.03)
    m.sheet(cloth(0.05), 14, 8, back, thick=0.02)
    m.sheet(lambda u, v: (-1.70 + 3.40 * u, 2.27 - 0.10 * u - v * (0.42 + 0.10 * (int(u * 6.99) % 2)), -0.10 - 0.03 * math.sin(u * 13) * v), 14, 2, sheet_, thick=0.03)
    for x, y, w, h, c, turned in ((-0.92, 1.45, 0.52, 0.46, mix("tree", "wall2", 0.45), 8), (0.74, 0.86, 0.60, 0.50, mix("hay", "wall2", 0.4), -7), (0.32, 1.72, 0.34, 0.30, mix("rust", "wall2", 0.4), 14)):
        for z in (0.215, -0.005):
            m.box((x, y, z), (w, h, 0.03), c, rot=(0, 0, turned), bevel=0.008, crooked=0.02)
            for s in (-1, 1):
                for i in range(3):
                    m.box((x + s * w * 0.46, y - h * 0.3 + i * h * 0.3, z), (0.09, 0.022, 0.045), "hay", rot=(0, 0, turned), bevel=0, vary=0)
    m.pop()
    for i, x in enumerate((-1.75, -1.18, -0.45, 0.30, 1.02, 1.70)):  # stones on the hem
        m.rock((x, 0.14, 0.62 - 0.05 * (i % 2)), (m.r(0.42, 0.64), m.r(0.32, 0.46), m.r(0.36, 0.48)), "stone" if i % 2 else "rock", points=12, rot=(0, i * 40, 0))
    # seventeen nights
    m.push((1.60, 0.95, -0.24), (-14, 0, -4))
    for i in range(17):
        k = i // 5
        if i % 5 == 4:
            m.box((0, 0.30 - k * 0.24, -0.085), (0.13, 0.018, 0.02), "hay", rot=(0, 0, 40), bevel=0, vary=0)
        else:
            m.box((-0.045 + (i % 5) * 0.03, 0.30 - k * 0.24, -0.085), (0.014, 0.13, 0.02), "hay", bevel=0, vary=0)
    m.pop()
    # a line with one sock
    m.log((-1.95, 2.10, -0.52), (-2.85, 1.02, -0.9), 0.012, STRAW, sides=4, bevel=0).log((-2.85, -0.2, -0.9), (-2.85, 1.1, -0.9), 0.045, "wood", sides=5, bevel=0.01, cut="wood2")
    m.box((-2.35, 1.40, -0.70), (0.13, 0.32, 0.05), mix("rust", "cloth", 0.35), bevel=0.02, crooked=0.02).box((-2.30, 1.24, -0.76), (0.13, 0.12, 0.20), mix("rust", "cloth", 0.35), bevel=0.02, crooked=0.02)
    m.occlude(reach=0.8, rays=20, ground=0.0)
    return m


VIEWS["Lean_To"] = [(-24, 14), (200, 14)]


def Flour_Sacks():
    """The last delivery stands at the edge, nobody came for it. Together they fill a block of 3.3 x 1.7 x 0.9 m."""
    m = Model("Flour_Sacks", 71)
    m.mat = "cloth"  # sackcloth, and no green: green belongs to the giant
    c = [mix("hay", "wall", 0.35), mix("hay", "ivory", 0.5), mix("hay", "wall", 0.15)]
    def sack(x, y, z, rx, ry, rz, color, tilt=0, yaw=0, neck=True):
        m.push((x, y, z), (0, yaw, tilt))
        m.ball((0, 0, 0), (rx, ry, rz), color, detail=2, lumps=0.05, smooth=False, vary=0.05, shape=lambda p: (math.copysign(abs(p.x) ** 0.72, p.x), math.copysign(abs(p.y) ** 0.72, p.y), math.copysign(abs(p.z) ** 0.8, p.z)))
        if neck:
            m.lathe((0, ry * 0.93, 0), [(0.15, 0.0), (0.09, 0.07), (0.17, 0.17), (0.12, 0.16)], color, sides=8, wobble=0.12).lathe((0, ry * 0.93 + 0.05, 0), [(0.10, 0.0), (0.12, 0.03), (0.10, 0.06)], "wood2", sides=7)
        m.pop()
    sack(-1.08, 0.47, 0.0, 0.63, 0.50, 0.46, c[0], 2, 3, False), sack(0.0, 0.47, 0.0, 0.62, 0.50, 0.46, c[1], -2, -4, False), sack(1.08, 0.47, 0.0, 0.63, 0.50, 0.46, c[2], 1, 5, False)
    sack(-1.05, 1.27, 0.0, 0.66, 0.46, 0.43, c[2], 3, -5, False), sack(0.05, 1.28, 0.0, 0.60, 0.46, 0.43, c[0], -3, 4, False), sack(1.08, 1.24, 0.02, 0.62, 0.47, 0.42, c[1], -5, 8)
    m.log((-1.80, 1.30, 0.0), (-1.62, 1.29, 0.0), 0.16, c[2], r1=0.09, sides=7)
    # one has a hole, and what was in it lies in front
    m.lathe((0.18, 0.0, -0.40), [(0.34, 0.0), (0.22, 0.09), (0.06, 0.17), (0.0, 0.18)], mix("hay", "stone2", 0.5), sides=9, wobble=0.1)
    # a list is nailed to the first one. Everything is crossed out
    m.box((-1.08, 0.60, -0.445), (0.30, 0.38, 0.02), "hay", rot=(4, 3, -6), bevel=0, crooked=0.01)
    for k in range(4):
        m.box((-1.09 + 0.004 * k, 0.72 - k * 0.075, -0.465), (0.20, 0.016, 0.012), "shadow", rot=(4, 3, -6), bevel=0, crooked=0.002)
    m.occlude(reach=0.6, rays=20, ground=0.0)
    return m


VIEWS["Bent_Tree_a"] = [(0, 8)]
VIEWS["Bent_Tree_b"] = [(0, 8)]
VIEWS["Wind_Flags_a"] = [(-70, 6)]
VIEWS["Wind_Flags_b"] = [(-70, 6)]
VIEWS["Rope_Bridge"] = [(25, 8)]
VIEWS["Rope_Bridge_End"] = [(200, 10)]
VIEWS["Camp"] = [(-30, 30)]
VIEWS["Flour_Sacks"] = [(20, 14)]


# ---------------------------------------------------------------- the edges of the gorge
def Mill_Cliff():
    """What the mill stands on. (0, 0, 0) is the middle of the ledge behind its back door: 16 x 4.4 m, the gorge begins at +z."""
    m = Model("Mill_Cliff", 81)
    top = [(-8.0, -1.82), (8.0, -1.82), (8.0, 1.4), (6.6, 2.2), (3.2, 2.05), (0.8, 2.25), (-2.4, 2.1), (-5.2, 2.25), (-7.2, 2.15), (-8.0, 1.2)]
    turf(m, top, drop=(0.35, 1.05), rim=0.30, step=0.45)
    stack(m, [[(x * 0.96, -1.6, z * 0.90) for x, z in top], [(x * 0.99, -0.9, z * 0.97) for x, z in top], [(x * 0.98, -0.08, z * 0.95) for x, z in top]], mix("rock", "stone", 0.5), bevel=0.10, vary=0.02)
    half = (0.05, 3.09)
    plan = [(-1.55, -2.2, 8.6, 3.6, 0.2, 5), (-2.2, -5.0, 10.6, 5.3, -0.3, 6), (-5.0, -5.8, 9.8, 4.4, 0.0, 5), (-5.8, -9.0, 11.8, 5.9, -0.5, 7), (-9.0, -12.6, 13.0, 5.4, 0.2, 6), (-12.6, -13.5, 12.0, 4.8, 0.3, 5),
            (-13.5, -17.6, 14.0, 6.4, 0.0, 7), (-17.6, -22.0, 15.4, 6.2, -0.4, 6), (-22.0, -23.0, 14.6, 5.6, 0.0, 5), (-23.0, -34.0, 17.0, 7.6, 0.0, 7)]
    for i, (y1, y0, rx, rz, x, n) in enumerate(plan):
        thin = y1 - y0 < 1.1
        layer(m, (x, -2.2), y0, y1 - 0.04, rx, n, "cliff" if thin else ROCKS[i % 5], rz=rz, span=half, bevel=0.08 if thin else 0.17, foot=m.r(0.96, 1.04), wild=0.05, inner=0.6, step=0.34)
    m.box((0, -18, -1.9), (15.5, 31, 3.6), DEEP, bevel=0, crooked=0, vary=0)
    roots(m, ((-3.6, 2.2, -0.1, 0.45, 2.6), (1.9, 2.2, 0.15, 0.4, 1.8), (5.4, 2.2, 0.1, 0.4, 3.0), (-6.6, 2.1, -0.2, 0.35, 1.6)))
    # small ledges with grass, where only birds land
    for x, y, z, r in ((-7.6, -5.0, 1.8, 1.4), (6.4, -9.0, 2.3, 1.7), (-3.4, -13.4, 3.3, 1.5), (8.8, -17.5, 2.0, 1.9)):
        turf(m, [(x + math.cos(a * 0.785) * r, z + math.sin(a * 0.785) * r * 0.55) for a in range(8)], y=y + 0.10, drop=(0.25, 0.6), rim=0.22, step=0.55)
        tuft(m, x + 0.4, y + 0.1, z + 0.1, 0.55, 5)
    # boards from the door to where the bridge was
    for i in range(6):
        m.box((-1.15 + m.r(-0.08, 0.08), 0.02, -1.75 + i * 0.62), (2.0 + m.r(-0.2, 0.2), 0.07, 0.44), "wood2", bevel=0.018, crooked=0.02, vary=0.14, rot=(0, m.r(-5, 5), 0))
    patches(m, ((4.6, -0.4, 1.3), (-6.2, 0.2, 1.0)))
    for x, z, s in ((7.3, 0.9, 0.5), (6.6, 1.5, 0.36), (3.6, 1.7, 0.42), (-7.2, 1.3, 0.48), (-6.5, 1.7, 0.36), (-3.9, 1.8, 0.4), (7.5, -1.6, 0.44), (-7.4, -1.2, 0.4)):
        tuft(m, x, 0, z, s, 5)
    m.occlude(reach=2.2, rays=20)
    return m


def Waterfall_Lip():
    """Where the water leaves the wall: a worn lip between two shoulders of rock. It falls to +x, (0, 0, 0) is its edge."""
    m = Model("Waterfall_Lip", 85)
    m.hull([(-4.5, -0.25, -2.4), (-4.5, -0.25, 2.4), (0.35, -0.30, -2.2), (0.35, -0.30, 2.2), (0.6, -0.8, -1.8), (0.6, -0.8, 1.8), (-0.6, -2.8, -2.0), (-0.6, -2.8, 2.0), (-4.5, -3.0, -2.4), (-4.5, -3.0, 2.4)], "rock2", bevel=0.2)
    m.box((-2.2, -0.16, 0), (4.6, 0.12, 3.4), "water", bevel=0.03, crooked=0.05)
    for s, tall in ((-1, 3.4), (1, 2.3)):
        for i in range(9 if s < 0 else 8):  # they stand on the wall: block on block, down to the ledge
            y1, r = tall - i * 2.0, 2.0 + min(i, 2) * 0.32 + 0.12 * (i % 3 == 1)
            layer(m, (-1.9 - 0.16 * i, s * (3.6 + 0.22 * i)), y1 - 1.95, y1, r, 3, ROCKS[(i + 2) % 5], rz=r * 0.82, bevel=0.15)
        core(m, [(-3.0, -13.0, s * 5.2, 1.6), (-1.9, tall - 0.2, s * 3.6, 1.4)])
        turf(m, [(-1.9 + math.cos(a * 0.785) * 2.0, s * 3.6 + math.sin(a * 0.785) * 1.66) for a in range(8)], y=tall + 0.06, drop=(0.35, 0.9), rim=0.3, step=0.5)
        tuft(m, -1.2, tall + 0.06, s * 3.4, 0.8, 5), tuft(m, -2.4, tall + 0.06, s * 4.2, 0.6, 4)
    m.rock((0.1, -0.15, -1.55), (1.1, 1.0, 0.9), "rock", points=13).rock((0.05, -0.25, 0.75), (0.7, 0.6, 0.6), "rock", points=12).rock((0.15, -0.2, 1.75), (0.9, 0.9, 0.7), "rock2", points=12)
    m.occlude(reach=1.5, rays=18)
    return m


def pile(m, x, top, plan, lean=0.0, z=0.0):
    """A needle: plates of different width that stand on each other, never twice the same. plan: (height, radius, shift)"""
    y, spine = top, []
    for i, (h, r, dx) in enumerate(plan):
        cx = x + dx + lean * (top - y)
        thin = h < 0.9
        layer(m, (cx, z + 0.25 * math.sin(i * 2.1) * r), y - h, y - 0.03, r, 2 if r < 1.2 else 3, "cliff" if thin else ROCKS[(i + int(top)) % 5], rz=r * m.r(0.74, 0.95), bevel=0.07 if thin else 0.13, foot=m.r(0.88, 1.16), wild=0.12, start=i * 1.3)
        spine.append((cx, y - h, z, r * 0.62))
        y -= h
    core(m, spine[::-1] + [(x, top - 0.2, z, plan[0][1] * 0.5)], sides=7)


def Rock_Needle_a():
    """Thin rocks far out in the mist, for the wide view. Their heads are sharp: nobody lands on them. (0, 0, 0) is the head."""
    m = Model("Rock_Needle_a", 87)
    m.hull([(-1.5, -0.2, -0.8), (1.3, -0.1, -0.9), (1.6, -0.3, 0.6), (-1.2, -0.3, 0.9), (-1.0, -1.1, -0.6), (1.0, -1.2, -0.6), (1.1, -1.1, 0.5), (-0.9, -1.1, 0.6), (0.9, 1.3, 0.1), (0.3, 1.0, -0.3)], mix("rock", "stone", 0.4), bevel=0.12)
    pile(m, 0.0, -1.1, ((1.7, 0.62, 0.0), (0.6, 0.95, 0.1), (2.6, 1.15, -0.15), (0.5, 0.95, 0.0), (3.2, 1.55, 0.25), (0.8, 1.75, 0.2), (4.4, 1.85, -0.2), (0.7, 1.7, 0.0), (11.0, 2.8, 0.1)), lean=-0.05)
    tuft(m, -0.9, -0.3, -0.4, 0.5, 5), tuft(m, 1.3, -8.2, -1.0, 0.6, 5)
    m.occlude(reach=1.3, rays=16)
    return m


def Rock_Needle_b():
    """Two needles that hold a stone between them."""
    m = Model("Rock_Needle_b", 89)
    m.hull([(-2.6, -0.2, -0.7), (-0.9, -0.2, -0.6), (-0.8, -0.2, 0.6), (-2.5, -0.2, 0.6), (-1.4, 1.9, 0.0), (-1.9, 1.2, 0.2)], "rock2", bevel=0.1)
    pile(m, -1.7, 0.0, ((2.4, 0.85, 0.0), (0.5, 0.65, 0.0), (3.6, 1.15, 0.1), (0.6, 1.3, 0.0), (4.4, 1.35, -0.2), (0.7, 1.2, 0.0), (10.0, 2.2, 0.1)), lean=0.05)
    m.hull([(1.0, -4.0, -0.6), (2.6, -4.2, -0.6), (2.7, -4.1, 0.6), (1.1, -4.1, 0.6), (2.1, -2.5, 0.1)], "rock", bevel=0.09)
    pile(m, 1.8, -4.0, ((2.0, 0.75, 0.0), (0.5, 1.0, 0.1), (3.2, 0.95, 0.0), (0.6, 1.25, 0.1), (3.4, 1.35, 0.0), (8.5, 1.9, -0.2)), lean=-0.06)
    m.rock((0.15, -6.4, 0.0), (1.9, 1.5, 1.6), mix("rock", "stone", 0.35), points=14, rot=(10, 0, 20))
    tuft(m, 0.1, -5.7, -0.2, 0.55, 5)
    m.occlude(reach=1.3, rays=16)
    return m


VIEWS["Mill_Cliff"] = [(200, 14)]
VIEWS["Waterfall_Lip"] = [(-60, 12)]
VIEWS["Rock_Needle_a"] = [(20, 6)]
VIEWS["Rock_Needle_b"] = [(20, 6)]


def Cave_Mouth():
    """The mountain opens its mouth. (0, 0, 0) is the middle of the lower lip: the hole is 5 m wide and 5 m high, the tongue 6 x 9.4 m
    and flat, it reaches out to -z. Two dark caves above look like eyes, but only when you look twice."""
    m = Model("Cave_Mouth", 91)
    tongue_, gum = mix("rock", "plum", 0.30), mix("rock", "plum", 0.14)
    edge = [(-3.0, 0.5), (-3.0, -8.75), (-2.55, -9.35), (-0.8, -9.55), (0.9, -9.55), (2.6, -9.35), (3.0, -8.75), (3.0, 0.5)]
    # the tongue: long plates left and right of a groove, light at the edge
    for s in (-1, 1):
        cuts = [0.5, -1.7, -4.3, -6.7, -9.4]
        for a, b in zip(cuts, cuts[1:]):
            tip = b < -9
            pts = [(s * 0.05, a - 0.04), (s * 2.98, a - 0.04)] + ([(s * 3.0, -8.75), (s * 2.58, -9.34), (s * 0.85, -9.55), (s * 0.05, -9.46)] if tip else [(s * 3.0, b + 0.04), (s * 0.05, b + 0.04)])
            k = len(pts)
            m.add([(x, -0.75, z) for x, z in pts] + [(x, 0.0 - (0.05 if abs(x) < 0.2 else 0.0), z) for x, z in pts], [tuple(range(k)), tuple(range(k, 2 * k))] + [(i, (i + 1) % k, k + (i + 1) % k, k + i) for i in range(k)], tongue_, bevel=0.09, light=0.30, vary=0.05)
    under = lambda k, y, dz: [(x * k, y, z * k + dz) for x, z in edge]
    stack(m, [under(0.55, -4.6, 1.2), under(0.82, -2.6, 0.6), under(0.97, -1.3, 0.1), under(0.96, -0.5, 0.0)], mix(tongue_, "cliff", 0.35), bevel=0.14, vary=0.02)
    # lips: big round stones around the hole
    def lip(points, color, bevel=0.22):
        m.hull(points, color, bevel=bevel, light=0.2, vary=0.05)
    for s in (-1, 1):
        lip([(s * x, y, z) for x, y, z in ((2.52, -1.6, 0.4), (2.55, -1.4, -0.9), (3.6, -1.5, -1.9), (5.6, -1.2, -1.2), (6.0, -1.0, 0.8), (2.5, 1.5, 0.4), (2.6, 1.3, -0.9), (3.8, 1.6, -2.0), (5.5, 1.5, -1.3), (5.8, 1.4, 0.8))], gum)
        lip([(s * x, y, z) for x, y, z in ((2.5, 1.45, 0.4), (2.65, 1.5, -0.9), (4.0, 1.5, -1.8), (5.4, 1.5, -1.0), (5.6, 1.6, 0.8), (2.45, 4.4, 0.4), (2.6, 4.3, -1.1), (3.9, 4.6, -2.2), (5.7, 4.4, -1.3), (6.1, 4.2, 0.8))], "rock")
        if s > 0:
            lip([(x, y, z) for x, y, z in ((-2.5, 4.55, 0.6), (-2.6, 4.35, -1.6), (-1.2, 4.95, -2.1), (0.6, 5.0, -2.2), (2.6, 4.3, -1.6), (2.5, 4.5, 0.6), (-3.0, 6.0, -2.4), (-1.3, 6.5, -3.0), (0.9, 6.6, -3.1), (3.1, 6.1, -2.5), (-2.6, 7.2, -1.7), (0.0, 7.7, -2.0), (2.7, 7.4, -1.8), (-2.6, 7.4, 0.6), (2.7, 7.6, 0.6))], gum, 0.24)
        lip([(s * x, y, z) for x, y, z in ((2.75, 4.35, 0.6), (2.85, 4.30, -1.5), (3.2, 6.1, -2.3), (3.0, 7.1, -1.6), (3.0, 7.2, 0.6), (5.9, 3.5, 0.6), (5.8, 3.6, -1.3), (5.5, 6.0, -1.7), (4.9, 7.3, -0.9), (5.0, 7.4, 0.6))], gum)
        # cheeks and forehead
        lip([(s * x, y, z) for x, y, z in ((5.4, -1.2, 0.8), (5.5, -1.0, -1.1), (8.0 + s * 0.5, -0.8, -0.2), (8.8, -0.6, 1.0), (5.4, 3.6, -1.4), (8.2, 3.2 + s * 0.5, -0.8), (8.8, 3.0, 1.0), (5.6, 4.6, 0.8), (7.2, 5.2, -0.4))], "rock2", 0.25)
        lip([(s * x, y, z) for x, y, z in ((4.3, 7.0, 0.8), (4.6, 6.6, -1.4), (7.4, 4.8, -0.6), (8.4, 4.6, 0.8), (4.9, 9.4, -0.9), (7.4, 8.6, -0.4), (8.0, 8.4, 0.9), (4.6, 10.2, 0.8))], "rock", 0.25)
        if s > 0:
            lip([(-1.4, 7.3, -1.8), (1.3, 7.4, -1.9), (0.1, 7.3, -2.3), (-1.6, 7.3, 0.8), (1.6, 7.3, 0.8), (-1.3, 9.0, -1.5), (1.2, 9.2, -1.6), (-1.7, 9.2, 0.8), (1.6, 9.4, 0.8)], mix("rock", "stone", 0.35), 0.22)
            lip([(-1.5, 9.1, -1.3), (1.3, 9.3, -1.4), (-1.9, 9.2, 0.8), (1.8, 9.4, 0.8), (-1.0, 11.3, -0.9), (0.9, 12.0, -0.8), (-1.2, 12.0, 0.8), (1.4, 12.9, 0.8)], "rock", 0.22)
        # the eye: a dark cave under a heavy brow
        m.ball((s * 3.1, 8.7, 0.25), (1.40, 0.95, 0.8), mix("shadow", "cliff", 0.22), detail=2, vary=0)
        lip([(s * x, y, z) for x, y, z in ((1.5, 9.9, -1.5), (1.4, 10.9, 0.6), (3.2, 9.7, -1.7), (5.0, 9.0, -1.3), (5.4, 9.9, 0.7), (3.2, 11.2, -0.8), (3.3, 11.8, 0.7), (1.6, 11.4, -0.5))], "rock2", 0.2)
        lip([(s * x, y, z) for x, y, z in ((3.0, -1.5, 0.8), (3.1, -1.6, -1.8), (6.6, -1.2, 0.8), (6.4, -1.2, -1.4), (3.4, -5.2 - s, -0.8), (3.2, -6.0, 0.8), (5.8, -5.0, 0.8), (5.6, -4.4, -0.7), (6.6, -3.0, -0.4))], "rock2", 0.25)
    # teeth of stone. The big ones hang, the small ones stand beside the way
    def tooth(x, z, y, long, wide, lean=0.0):
        s = 1 if long > 0 else -1
        ring = lambda h, r: [(x + lean * h + math.cos(a) * r, y + h * s, z + math.sin(a) * r * 0.8) for a in (0.3, 1.3, 2.4, 3.5, 4.5, 5.5)]
        m.hull(ring(-0.3, wide * 0.95) + ring(abs(long) * 0.35, wide) + ring(abs(long) * 0.78, wide * 0.52) + [(x + lean * abs(long), y + long, z)], "stone2", bevel=0.07, light=0.3, vary=0.05)
    for x, long, wide, lean in ((-2.05, -1.55, 0.44, 0.05), (-1.10, -2.15, 0.50, 0.03), (-0.05, -1.25, 0.42, 0.0), (0.95, -2.0, 0.50, -0.04), (1.98, -1.35, 0.42, -0.06)):
        tooth(x, -1.35 + 0.12 * abs(x), 5.15 - 0.05 * abs(x), long, wide, lean)
    for x, long, wide in ((-3.05, 1.65, 0.46), (3.10, 1.35, 0.44), (-4.1, 1.05, 0.40), (4.15, 0.95, 0.40)):
        tooth(x, -1.65 - (0.35 if abs(x) < 3.5 else 0.0), 1.35 if abs(x) > 3.5 else -0.1, long, wide, 0.0)
    # moss in the corners of the mouth, like a beard under the lip
    for x, y, z, s in ((-3.6, 1.6, -1.6, 0.6), (4.6, 1.5, -1.2, 0.5), (-2.4, 7.25, -1.9, 0.4), (1.5, 10.9, -0.5, 0.6), (6.6, 4.9, -0.5, 0.6), (-2.85, 0.0, -5.6, 0.34), (2.75, 0.0, -3.0, 0.34), (2.4, 0.0, -8.3, 0.3)):
        tuft(m, x, y, z, s, 5)
    for x, z, y, long in ((-3.4, -2.0, -1.5, 1.3), (-4.3, -1.8, -1.3, 1.8), (3.6, -2.0, -1.5, 1.6), (4.6, -1.6, -1.2, 1.2), (-2.4, -5.8, -1.2, 1.1), (2.2, -4.6, -1.2, 1.5), (0.6, -8.6, -0.9, 1.2)):
        crooked(m, [(x, y, z), (x + m.r(-0.1, 0.1), y - long * 0.5, z - 0.12), (x, y - long, z - 0.05)], 0.09, 0.02, "grass2", sides=5)
    m.occlude(reach=2.0, rays=22)
    return m


VIEWS["Cave_Mouth"] = [(0, 10), (35, 16)]

MODELS = [Rock_Tower_1, Rock_Tower_2, Rock_Tower_3, Rock_Tower_4, Stone_Hand, Stone_Finger, Temple, Bent_Tree_a, Bent_Tree_b, Wind_Flags_a, Wind_Flags_b, Rope_Bridge, Rope_Bridge_End, Camp, Lean_To, Flour_Sacks,
          Mill_Cliff, Waterfall_Lip, Rock_Needle_a, Rock_Needle_b, Cave_Mouth]
