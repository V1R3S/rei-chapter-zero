"""The cave: mushrooms that glow, broken pillars that somebody built once, and an old mine where work stopped at lunch.
The numbers are the same as in tools/world/Cave.cs. Nothing here gets light from the moon: only what glows is bright."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Model, Vector, mix
from road import plate, round_, rag, stroke, tube, bolts, tuft, lying, sleeper, IRON, OLD, DARK, PAPER

VIEWS = {}
CAVE = mix("cliff", "giant", 0.45)
CAVE2 = mix("rock2", "giant", 0.40)
CUT = mix("rock", "stone", 0.35)  # stone that a hand has worked on
SKIN = mix("cloth", "wall2", 0.70)
BOARD, BEAM = "wood2", "wood"


def hull(m, pts, color, bevel=0.06, **more):
    return m.hull(pts, color, bevel=bevel, **more)


# ---------------------------------------------------------------- mushrooms
def mushroom(m, x, z, tall, wide, lean=(0.0, 0.0), sides=12, hat="teal", dots=5, y=0.0, droop=0.30):
    """A fat stem that bends, a wide hat, gills that glow. lean: how far its head stands beside its foot."""
    top = Vector((x + lean[0], y + tall * 0.80, z + lean[1]))
    foot = Vector((x, y - 0.05, z))
    fat = 0.055 * tall + 0.05 + wide * 0.06
    n, rows, rad = max(6, sides - 4), 5, []
    verts, faces = [], []
    for i in range(rows):
        t = i / (rows - 1)
        p = foot.lerp(top, t) + Vector((lean[0], 0, lean[1])) * (t * t - t) * 0.9
        r = fat * (1.35 - 1.0 * t + 0.55 * t * t) * (1.18 if i == 0 else 1)
        for k in range(n):
            a = k * 2 * math.pi / n + i * 0.15
            verts.append((p.x + math.cos(a) * r, p.y, p.z + math.sin(a) * r))
    for i in range(rows - 1):
        for k in range(n):
            faces.append((i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k))
    faces += [tuple(range(n)), tuple(range((rows - 1) * n, rows * n))]
    m.add(verts, faces, SKIN, smooth=True, foot=0.40, vary=0.05, facevary=0.0)
    # the hat sits a little crooked, towards the side it leans to
    d = math.hypot(*lean) / tall
    tilt = (math.degrees(math.atan(lean[1] / tall)) * 0.8 + m.r(-4, 4), m.r(0, 360), -math.degrees(math.atan(lean[0] / tall)) * 0.8 + m.r(-4, 4))
    m.push(tuple(top), (tilt[0], 0, tilt[2]))
    h = wide * 0.62
    c0, c1 = mix(hat, "mushroom", 0.35), mix(hat, "mushroom", 0.80)  # the hat glows from inside, most where it looks up: the mushrooms are the lamps of the cave
    m.lathe((0, 0, 0), [(fat * 0.6, wide * 0.13), (wide * 0.60, wide * 0.06), (wide * 0.92, -droop * wide * 0.55), (wide, -droop * wide * 0.40), (wide * 0.97, -droop * wide * 0.05), (wide * 0.78, h * 0.42), (wide * 0.45, h * 0.80), (wide * 0.15, h * 0.97), (0, h)], c0, sides=sides, wobble=0.035,
            glow=0.26, bevel=0.0, vary=0.04, facevary=0.04, tone=lambda p, nrm, c0=c0, c1=c1: mix(c0, c1, max(0, min(1, nrm.y))) if nrm.y > 0.1 else None)
    # below: gills. They are the lamp
    m.lathe((0, 0, 0), [(fat * 0.6, wide * 0.09), (wide * 0.60, wide * 0.02), (wide * 0.93, -droop * wide * 0.50), (wide * 0.60, -droop * wide * 0.10), (fat * 0.6, wide * 0.04)], "mushroom", sides=sides, glow=0.85, vary=0, facevary=0.0)
    ribs = sides if tall > 0.9 else 0
    for k in range(ribs):
        a = (k + 0.5) * 2 * math.pi / ribs
        c, s = math.cos(a), math.sin(a)
        r0, r1 = wide * 0.90, fat * 1.1
        w = wide * 0.022
        y0, y1 = -droop * wide * 0.50, wide * 0.02
        v = [(c * r0 - s * w, y0, s * r0 + c * w), (c * r0 + s * w, y0, s * r0 - c * w), (c * r1, y1 + 0.01, s * r1), (c * r0 * 0.62, y0 * 0.55 - wide * 0.07, s * r0 * 0.62)]
        m.add(v, [(0, 1, 3), (1, 2, 3), (2, 0, 3), (0, 2, 1)], mix("mushroom", "tree", 0.55), glow=0.25, vary=0.0)
    if tall > 1.0:  # a ring of skin around the neck
        m.lathe((0, -tall * 0.13, 0), [(fat * 0.75, 0.0), (fat * 1.55, -0.07 * tall * 0.6), (fat * 1.45, -0.09 * tall * 0.6), (fat * 0.75, -0.03)], mix(SKIN, "mushroom", 0.18), sides=n, wobble=0.10)
    for i in range(dots):
        a = i * 2.4 + tall * 3
        q = (0.30 + 0.17 * (i % 3)) * wide
        hit = m.skin((math.cos(a) * q, h * 2 + 0.2, math.sin(a) * q), (0, -1, 0))
        if hit:
            size = wide * (0.13, 0.085, 0.105)[i % 3]
            p, nrm = hit
            q_ = Vector((0, 1, 0)).rotation_difference(Vector(nrm)).to_euler("XYZ")
            m.push(p, tuple(math.degrees(v) for v in q_))
            m.ball((0, 0, 0), (size, size * 0.35, size), mix("mushroom", "cloth", 0.25), detail=1, glow=0.55, vary=0.02)
            m.pop()
    m.pop()


def Mushroom_a():
    """An umbrella, 3 m high. A small one stands under it."""
    m = Model("Mushroom_a", 3)
    mushroom(m, 0, 0, 3.0, 1.42, (0.18, -0.10), sides=14, dots=7)
    mushroom(m, 0.55, -0.42, 0.62, 0.30, (0.06, -0.05), sides=8, dots=3)
    mushroom(m, -0.48, 0.32, 0.36, 0.17, (-0.04, 0.03), sides=7, dots=0)
    m.occlude(reach=0.9, strength=0.45, rays=18, ground=0.0)
    return m


def Mushroom_b():
    """Two that lean on each other."""
    m = Model("Mushroom_b", 5)
    mushroom(m, -0.42, 0.05, 2.35, 1.02, (0.05, 0.02), sides=13, dots=6)
    mushroom(m, 0.78, -0.10, 1.62, 0.80, (-0.22, 0.02), sides=12, dots=5, hat="teal")
    mushroom(m, 0.30, -0.62, 0.40, 0.20, (0.05, -0.05), sides=7, dots=2)
    m.occlude(reach=0.9, strength=0.45, rays=18, ground=0.0)
    return m


def Mushroom_c():
    """A family: two big ones, and two small ones between them."""
    m = Model("Mushroom_c", 8)
    mushroom(m, -0.55, 0.20, 1.85, 0.78, (0.05, -0.02), sides=12, dots=5, hat="teal")
    mushroom(m, 0.62, 0.12, 1.50, 0.70, (-0.05, -0.03), sides=12, dots=4)
    mushroom(m, 0.02, -0.38, 0.82, 0.36, (-0.05, -0.05), sides=9, dots=3)
    mushroom(m, 0.44, -0.55, 0.52, 0.24, (-0.09, 0.0), sides=8, dots=2)
    m.occlude(reach=0.8, strength=0.45, rays=18, ground=0.0)
    return m


def Mushroom_d():
    """It bends far over, as if it looks for something on the ground."""
    m = Model("Mushroom_d", 11)
    mushroom(m, 0, 0, 1.18, 0.58, (0.46, -0.16), sides=11, dots=4, droop=0.42)
    mushroom(m, -0.36, 0.14, 0.60, 0.29, (-0.10, 0.02), sides=8, dots=3)
    m.occlude(reach=0.7, strength=0.45, rays=18, ground=0.0)
    return m


def Mushroom_e():
    m = Model("Mushroom_e", 14)
    for x, z, t, w, l in ((0, 0, 0.58, 0.27, (0.03, 0.0)), (0.32, -0.16, 0.42, 0.21, (0.08, -0.03)), (-0.30, -0.10, 0.36, 0.18, (-0.07, -0.02)), (0.12, -0.40, 0.25, 0.13, (0.0, -0.04)), (-0.22, 0.28, 0.46, 0.20, (-0.05, 0.05))):
        mushroom(m, x, z, t, w, l, sides=8, dots=2 if t > 0.4 else 0, hat="teal")
    m.occlude(reach=0.5, strength=0.45, rays=18, ground=0.0)
    return m


def Mushroom_f():
    """Very small ones. They grow in a bow, around something that lay there."""
    m = Model("Mushroom_f", 17)
    for i in range(6):
        a = math.radians(-30 + i * 38 + m.r(-6, 6))
        t = m.r(0.17, 0.32)
        mushroom(m, math.cos(a) * m.r(0.48, 0.6), math.sin(a) * m.r(0.48, 0.6), t, t * 0.52, (math.cos(a) * 0.03, math.sin(a) * 0.03), sides=6, dots=0)
    m.occlude(reach=0.4, strength=0.4, rays=16, ground=0.0)
    return m


# ---------------------------------------------------------------- crystals
def shard(m, at, way, r, long, color="crystal", glow=0.30):
    """A prism with a pointed end that is never in its middle."""
    d = Vector(way).normalized()
    q = Vector((0, 1, 0)).rotation_difference(d)
    p, n = Vector(at), 5
    spin = m.r(0, 6)
    own = [m.r(0.82, 1.12) for _ in range(n)]
    ring = lambda h, f: [tuple(p + q @ Vector((math.cos(spin + k * 2 * math.pi / n) * r * own[k] * f, h * long, math.sin(spin + k * 2 * math.pi / n) * r * own[k] * f))) for k in range(n)]
    tip = tuple(p + q @ Vector((r * m.r(-0.35, 0.35), long, r * m.r(-0.35, 0.35))))
    verts = ring(-0.05, 0.75) + ring(0.70 + m.r(-0.05, 0.05), 1.0) + [tip]
    faces = [tuple(range(n))] + [(k, (k + 1) % n, n + (k + 1) % n, n + k) for k in range(n)] + [(n + k, n + (k + 1) % n, 2 * n) for k in range(n)]
    m.add(verts, faces, color, bevel=r * 0.10, glow=glow, light=0.22, facevary=0.12, vary=0.05, foot=0.45)


def crystals(name, seed, list_, stones):
    m = Model(name, seed)
    for at, way, r, long in list_:
        shard(m, at, way, r, long, mix("crystal", "wall2", m.r(0.30, 0.75)), glow=0.32)
    for x, z, s in stones:
        m.rock((x, s * 0.16, z), (s * 1.3, s * 0.7, s), CAVE2, points=10, bevel=0.03)
    m.occlude(reach=0.6, strength=0.45, rays=16, ground=0.0)
    return m


def Crystal_a():
    return crystals("Crystal_a", 3, [((0, 0, 0), (0.10, 1, -0.05), 0.21, 1.70), ((0.24, 0, -0.10), (0.55, 1, -0.30), 0.15, 1.05), ((-0.22, 0, 0.02), (-0.50, 1, 0.10), 0.14, 1.20), ((0.05, 0, -0.26), (0.05, 1, -0.95), 0.12, 0.72), ((-0.10, 0, 0.22), (-0.2, 1, 0.7), 0.12, 0.85)], ((0.42, 0.22, 0.42), (-0.46, -0.26, 0.36)))


def Crystal_b():
    return crystals("Crystal_b", 7, [((0, 0, 0), (-0.35, 1, -0.10), 0.18, 1.15), ((0.18, 0, 0.02), (0.75, 1, -0.05), 0.15, 0.95), ((-0.05, 0, -0.18), (-0.2, 1, -0.9), 0.11, 0.60)], ((0.32, -0.26, 0.32),))


def Crystal_c():
    """It grows out of a wall or a pillar: its back is at z = 0 and it points to -z."""
    m = crystals("Crystal_c", 12, [((0, 0.30, 0.10), (0.15, 0.55, -1), 0.16, 0.95), ((0.12, 0.22, 0.0), (0.62, 0.02, -1), 0.13, 0.62), ((-0.14, 0.24, 0.0), (-0.65, 0.45, -1), 0.12, 0.66), ((0.02, 0.44, 0.0), (-0.1, 1.2, -0.7), 0.11, 0.58)], ())
    m.rock((0, 0.28, 0.10), (0.92, 0.88, 0.52), mix(CAVE2, "crystal", 0.22), points=13, bevel=0.05)
    return m


# ---------------------------------------------------------------- stone that grows
def drip(name, seed, long, r, up, extra=()):
    m = Model(name, seed)
    for x, z, l, rr in ((0, 0, long, r),) + tuple(extra):
        n, prof = 5, []
        for i in range(n):
            t = i / n
            prof.append((rr * (1 - t) ** 1.25 * (1.06 if i % 2 else 0.94) + 0.02, t * l))
        prof.append((0.0, l))
        sgn = 1 if up else -1
        m.lathe((x, -0.25 * sgn, z), [(a, h * sgn) for a, h in prof], CAVE2, sides=7, wobble=0.13, rot=(m.r(-3, 3), m.r(0, 90), m.r(-3, 3)), vary=0.06, facevary=0.09,
                tone=lambda p, nrm, l=l: mix(CAVE2, "wall2", 0.35) if abs(p.y) > l * 0.72 else None)
    m.occlude(reach=0.7, strength=0.45, rays=16, ground=0.0 if up else None)
    return m


def Stalactite_a(): return drip("Stalactite_a", 3, 1.6, 0.42, False, ((0.48, 0.12, 0.8, 0.24),))
def Stalactite_b(): return drip("Stalactite_b", 5, 2.5, 0.58, False, ((-0.60, 0.20, 1.2, 0.32), (0.30, -0.55, 0.7, 0.24)))
def Stalactite_c(): return drip("Stalactite_c", 9, 0.95, 0.30, False, ((0.36, 0.15, 0.6, 0.2), (-0.20, 0.34, 0.45, 0.17)))
def Stalagmite_a(): return drip("Stalagmite_a", 13, 1.25, 0.40, True, ((0.50, -0.16, 0.65, 0.26),))
def Stalagmite_b(): return drip("Stalagmite_b", 17, 0.80, 0.34, True, ((-0.42, 0.10, 0.5, 0.22), (0.24, 0.34, 0.38, 0.18)))
def Stalagmite_c(): return drip("Stalagmite_c", 21, 2.1, 0.52, True, ((0.55, 0.2, 1.0, 0.30), (-0.40, -0.35, 0.6, 0.24)))


# ---------------------------------------------------------------- folded rock for the walls: 2.5 m wide, 6 m high, its back at z = 0.35, it looks to -z
def fold(m, x0, x1, y0, y1, deep, color, bevel=0.07):
    """One block of a wall: a ridge that runs down crooked, flat faces on both sides."""
    ridge = m.r(0.28, 0.72)
    pts = []
    slant = m.r(-0.35, 0.35)  # no line of rock is level
    for y, f in ((y0, m.r(0.80, 1.0)), ((y0 + y1) / 2 + m.r(-0.5, 0.5), m.r(0.9, 1.05)), (y1, m.r(0.45, 1.0))):
        xr = x0 + (x1 - x0) * min(0.85, max(0.15, ridge + m.r(-0.32, 0.32)))
        pts += [(x0 + m.r(-0.08, 0.08), y - slant, 0.40), (x1 + m.r(-0.08, 0.08), y + slant, 0.40), (xr, y + m.r(-0.15, 0.15), -deep * f), (x0 + m.r(0.0, 0.12), y - slant, -deep * f * 0.16), (x1 - m.r(0.0, 0.12), y + slant, -deep * f * 0.13)]
    hull(m, pts, color, bevel=bevel, vary=0.09, facevary=0.09, light=0.18)


def cave_wall(name, seed, blocks):
    m = Model(name, seed)
    for x0, x1, y0, y1, deep, c in blocks:
        fold(m, x0, x1, y0, y1, deep, (CAVE, CAVE2, mix(CAVE, "shadow", 0.35))[c])
    m.box((0, 2.9, 0.38), (2.6, 6.6, 0.1), DARK, bevel=0, crooked=0)
    m.occlude(reach=1.0, strength=0.55, rays=18)
    return m


def Cave_Wall_a(): return cave_wall("Cave_Wall_a", 3, ((-1.40, -0.15, -0.6, 2.8, 0.36, 0), (-1.38, -0.35, 2.6, 6.4, 0.66, 1), (-0.35, 1.40, -0.6, 4.2, 0.30, 1), (-0.50, 1.40, 3.9, 6.4, 0.78, 0)))
def Cave_Wall_b(): return cave_wall("Cave_Wall_b", 7, ((-1.40, 0.35, -0.6, 2.6, 0.32, 1), (-1.38, 0.10, 2.3, 6.4, 0.58, 0), (0.15, 1.40, -0.6, 4.7, 0.36, 0), (0.05, 1.38, 4.4, 6.4, 0.80, 1)))
def Cave_Wall_c(): return cave_wall("Cave_Wall_c", 12, ((-1.40, -0.45, -0.6, 6.4, 0.36, 2), (-0.75, 0.70, -0.6, 3.4, 0.27, 0), (-0.60, 0.62, 3.1, 6.4, 0.68, 1), (0.40, 1.40, -0.6, 6.4, 0.35, 1)))


def ceiling(name, seed, blocks):
    """5 x 5 m of a ceiling. y = 0 is the flat stone above it, everything hangs down."""
    m = Model(name, seed)
    for x, z, w, d, down, c in blocks:
        pts = []
        for sx in (-1, 1):
            for sz in (-1, 1):
                pts.append((x + sx * w / 2, 0.25, z + sz * d / 2)), pts.append((x + sx * w * m.r(0.40, 0.52), -down * m.r(0.25, 0.55), z + sz * d * m.r(0.40, 0.52)))
        for _ in range(4):
            pts.append((x + m.r(-0.26, 0.26) * w, -down * m.r(0.8, 1.0), z + m.r(-0.26, 0.26) * d))
        hull(m, pts, (CAVE, CAVE2, mix(CAVE, "shadow", 0.35))[c], bevel=0.08, vary=0.07, facevary=0.05, light=0.14)
    m.occlude(reach=1.0, strength=0.5, rays=18)
    return m


def Cave_Ceiling_a(): return ceiling("Cave_Ceiling_a", 4, ((-1.4, -1.3, 2.6, 2.8, 0.75, 0), (1.2, -1.5, 3.0, 2.4, 0.45, 1), (-1.1, 1.4, 3.1, 2.6, 0.50, 1), (1.6, 1.1, 2.3, 3.2, 1.05, 0)))
def Cave_Ceiling_b(): return ceiling("Cave_Ceiling_b", 9, ((-0.9, -1.0, 3.6, 3.4, 1.25, 1), (1.7, -0.6, 2.0, 4.0, 0.55, 0), (-1.5, 1.7, 2.4, 2.2, 0.60, 2), (0.7, 1.7, 2.8, 2.2, 0.40, 1)))
def Cave_Ceiling_c(): return ceiling("Cave_Ceiling_c", 15, ((-1.6, 0, 2.2, 5.2, 0.60, 1), (0.4, -1.6, 2.4, 2.2, 0.95, 0), (0.6, 1.0, 2.6, 3.2, 0.42, 0), (2.0, -0.3, 1.5, 4.6, 0.80, 2)))


# ---------------------------------------------------------------- the edge of a hole: worked stones and moss that glows. The hole is on the side of +z
def moss(m, x0, x1, z, down, seed_dots=5, y=0.0):
    """Hangs over an edge that runs along x. Its lower line is ragged like the grass in the key picture."""
    # Thick round cushions, the biggest in the middle. From some of them a drop of moss hangs down.
    n = max(3, round((x1 - x0) / 0.21))
    for i in range(n):
        t = (i + 0.5) / n
        x, big = x0 + (x1 - x0) * t + m.r(-0.04, 0.04), 0.55 + 0.45 * math.sin(t * math.pi)
        w = big * m.r(0.15, 0.21)
        m.ball((x, y + 0.005, z - 0.06 - m.r(0.0, 0.07)), (w, w * m.r(0.42, 0.60), w * m.r(0.95, 1.25)), mix("mushroom", "tree", 0.25 + 0.4 * m.r(0, 1)), detail=1, glow=0.42, vary=0.05)
        if i % 2 or n < 4:
            d = down * big * m.r(0.55, 1.05)
            m.ball((x + m.r(-0.03, 0.03), y - d * 0.42, z + 0.025), (w * 0.62, d * 0.62, 0.075), mix("mushroom", "tree", 0.45 + 0.25 * m.r(0, 1)), detail=1, glow=0.36, vary=0.05)
    for i in range(seed_dots):
        m.ball((m.r(x0, x1), y + 0.07, z - m.r(0.05, 0.30)), (0.035, 0.035, 0.035), mix("mushroom", "cloth", 0.3), detail=1, glow=0.9, vary=0)


def crack_edge(name, seed, stones, green):
    m = Model(name, seed)
    x = -1.1
    for w, deep, h in stones:
        m.box((x + w / 2, h - 0.17, 0.10 - deep / 2), (w - 0.03, 0.34, deep), CUT, rot=(m.r(-1.5, 1.5), m.r(-3, 3), m.r(-1.5, 1.5)), bevel=0.045, crooked=0.02, vary=0.09, light=0.32)
        x += w
    for x0, x1, d in green:
        moss(m, x0, x1, 0.12, d, 4, 0.045)
    m.occlude(reach=0.5, strength=0.45, rays=16)
    return m


def Crack_Edge_a(): return crack_edge("Crack_Edge_a", 3, ((0.70, 0.55, 0.06), (0.62, 0.42, 0.04), (0.86, 0.60, 0.07)), ((-0.95, -0.10, 0.34),))
def Crack_Edge_b(): return crack_edge("Crack_Edge_b", 8, ((0.95, 0.46, 0.05), (0.50, 0.60, 0.07), (0.74, 0.44, 0.04)), ((-0.30, 0.45, 0.26), (0.70, 1.05, 0.18)))
def Crack_Edge_c(): return crack_edge("Crack_Edge_c", 13, ((0.55, 0.48, 0.07), (0.88, 0.58, 0.05), (0.76, 0.50, 0.06)), ((0.15, 1.05, 0.40),))


# ---------------------------------------------------------------- pillars: somebody built this once, for the one with the round eye
def sign_eye(m, x, y, s, z, c):
    """The giant, as they cut it into stone: a round eye with rays."""
    plate(m, round_(x, y, 0.20 * s, 0.20 * s, 10), z, c, deep=0.05), plate(m, round_(x, y, 0.11 * s, 0.11 * s, 8), z - 0.012, DARK)
    for i in range(5):
        a = math.radians(18 + i * 36)
        stroke(m, [(x + math.cos(a) * 0.27 * s, y - math.sin(a) * 0.27 * s), (x + math.cos(a) * 0.40 * s, y - math.sin(a) * 0.40 * s)], 0.055 * s, z, c, deep=0.05)


def sign_ears(m, x, y, s, z, c):
    """And below it the small ones with long ears."""
    plate(m, round_(x, y - 0.12 * s, 0.13 * s, 0.13 * s, 8), z, c, deep=0.05)
    for e in (-1, 1):
        plate(m, round_(x + e * 0.11 * s, y + 0.13 * s, 0.055 * s, 0.19 * s, 7, -e * 16), z, c, deep=0.05)


def drum(m, y0, y1, r, color, at=(0, 0), sides=8, turn_=0.0, bevel=0.06, broken=0.0):
    """One round of a pillar. broken: how ragged its top is (or its foot, if negative)."""
    verts = []
    for y, f in ((y0, 1.0), (y1, 0.985)):
        for k in range(sides):
            a = math.radians(turn_) + (k + 0.5) * 2 * math.pi / sides
            j = m.r(-abs(broken), abs(broken) * 0.2) if (broken > 0 and y == y1) or (broken < 0 and y == y0) else m.r(-0.015, 0.015)
            q = r * f * m.r(0.975, 1.02)
            verts.append((at[0] + math.cos(a) * q, y + (j if broken >= 0 else -j), at[1] + math.sin(a) * q))
    n = sides
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(k, n + k, n + (k + 1) % n, (k + 1) % n) for k in range(n)]
    m.add(verts, faces, color, bevel=bevel, vary=0.07, facevary=0.05, light=0.18)


def pillar(name, seed, size, rows, green):
    """size x size on top, y = 0 is where you land. It stands 20 m high in the dark."""
    m = Model(name, seed)
    h = size / 2
    m.box((0, -0.24, 0), (size + 0.02, 0.48, size + 0.02), CUT, bevel=0.07, crooked=0.018, vary=0.03, light=0.36)
    c = mix(CUT, CAVE2, 0.45)
    m.box((0, -1.02, 0), (size - 0.14, 1.12, size - 0.14), c, bevel=0.06, crooked=0.02, vary=0.03)
    m.box((0, -1.74, 0), (size - 0.02, 0.34, size - 0.02), CUT, bevel=0.06, crooked=0.02, vary=0.04)
    marks = max(1, round(size / 0.95))
    for f in range(4):  # the carved band
        m.push((0, 0, 0), (0, f * 90, 0))
        for i in range(marks):
            x = (i - (marks - 1) / 2) * (size - 0.35) / marks
            (sign_eye if (i + f) % 2 else sign_ears)(m, x, -0.98, 0.95 if size > 2 else 1.1, -h + 0.045, mix(CUT, "wall", 0.25))
        m.pop()
    y, r, i = -1.9, h * 0.94, 0
    while y > -20.2:
        t = m.r(1.5, 2.7)
        dark = min(0.75, -y / 22)
        col = mix(c if i % 2 else CAVE2, "shadow", dark)
        if i % rows == rows - 1:
            drum(m, y - 0.42, y, r * 1.10, mix(CUT, "shadow", dark), turn_=m.r(-4, 4), bevel=0.05)
            y -= 0.42
        drum(m, y - t, y - 0.02, r * m.r(0.95, 1.0), col, at=(m.r(-0.05, 0.05), m.r(-0.05, 0.05)), turn_=m.r(-6, 6))
        y -= t
        i += 1
    for f, x0, x1, d in green:
        m.push((0, 0, 0), (0, f, 0)), moss(m, x0, x1, h - 0.02, d, 4, 0.0), m.pop()
    m.split(3.2)
    m.occlude(reach=1.1, strength=0.5, rays=18)
    return m


def Pillar_a(): return pillar("Pillar_a", 3, 3.1, 3, ((180, -1.35, -0.20, 0.55), (180, 0.55, 1.30, 0.32), (90, -0.9, 0.2, 0.42), (0, 0.5, 1.4, 0.4), (-90, -1.3, -0.5, 0.35)))
def Pillar_b(): return pillar("Pillar_b", 6, 3.0, 4, ((180, -0.60, 0.75, 0.62), (90, 0.4, 1.35, 0.36), (-90, -0.4, 0.9, 0.5), (0, -1.3, -0.3, 0.38)))
def Pillar_c(): return pillar("Pillar_c", 10, 3.0, 2, ((180, -1.30, -0.65, 0.35), (180, 0.10, 1.30, 0.58), (90, -1.2, -0.2, 0.45), (0, -0.4, 0.8, 0.4), (-90, 0.2, 1.3, 0.4)))
def Pillar_d(): return pillar("Pillar_d", 15, 1.8, 3, ((180, -0.75, 0.30, 0.42), (90, -0.2, 0.75, 0.32), (0, -0.7, 0.1, 0.3), (-90, -0.6, 0.5, 0.36)))


def upper(name, seed, r, long):
    """The other half still hangs from the ceiling. y = 0 is the ceiling."""
    m = Model(name, seed)
    m.box((0, -0.10, 0), (r * 2.5, 0.9, r * 2.5), CUT, bevel=0.08, crooked=0.03)
    y, i = -0.55, 0
    while y > -long + 1.6:
        t = m.r(1.0, 1.7)
        drum(m, y - t, y, r * m.r(0.96, 1.02), CAVE2 if i % 2 else mix(CUT, CAVE2, 0.45), turn_=m.r(-5, 5))
        y -= t
        i += 1
    drum(m, y - 0.36, y, r * 1.12, CUT, bevel=0.05)
    drum(m, -long + 0.35, y - 0.36, r * 0.97, CAVE2, broken=-0.65)
    for k in range(3):  # torn stone
        a = k * 2.2 + seed
        hull(m, [(math.cos(a) * r * 0.4 + m.r(-0.35, 0.35), -long + 0.7 + m.r(-0.1, 0.3), math.sin(a) * r * 0.4 + m.r(-0.35, 0.35)) for _ in range(6)] + [(math.cos(a) * r * 0.45, -long + m.r(-0.15, 0.2), math.sin(a) * r * 0.45)], CAVE2, bevel=0.04)
    m.occlude(reach=1.0, strength=0.5, rays=18)
    return m


def Pillar_Upper_a(): return upper("Pillar_Upper_a", 4, 1.35, 5.6)
def Pillar_Upper_b(): return upper("Pillar_Upper_b", 9, 1.25, 4.4)


def scratched(m, y, z):
    """Somebody did not want to see this sign any more: four long scratches where it was."""
    for i, (x, tall, lean_) in enumerate(((-0.20, 0.52, 9), (-0.07, 0.66, 12), (0.07, 0.60, 7), (0.21, 0.44, 14))):
        a = math.radians(lean_)
        stroke(m, [(x - math.sin(a) * tall / 2, y + tall / 2), (x + math.sin(a) * tall / 2, y - tall / 2)], 0.045, z, DARK, deep=0.02)


def hall_pillar(name, seed, lean, signs, ring=1.62, first=1.75, bands=(0, 3), broken=0.0):
    """1 m thick, 12.6 m high, on a floor at y = 0. A forest of these stands before the door. Its foot is a model of its own.
    signs: one letter for each side. e: the eye, r: the small one with ears, x: scratched out, -: nothing. broken: here it has snapped, and the upper part hangs over it"""
    m = Model(name, seed)
    drum(m, 0.40, 0.72, 1.02, mix(CUT, CAVE2, 0.4), bevel=0.05)
    y, i = 0.70, 0
    c = mix(CUT, CAVE2, 0.55)
    at = lambda y: (lean[0] * y, lean[1] * y)
    while y < 12.2:
        t = first if i == 0 else m.r(1.3, 2.4)
        t = min(t, 12.6 - y)
        color = c if i % 2 else mix(c, CAVE2, 0.5)
        if broken and y < broken < y + t:
            drum(m, y, broken, 0.96, color, at=at(y), turn_=2, broken=0.5)
            y = broken + 2.6
            drum(m, y, y + 1.5, 0.96, mix(c, CAVE2, 0.5), at=at(y), turn_=-3, broken=-0.6)
            y += 1.48
            i += 1
            continue
        drum(m, y, y + t - 0.02, 0.96 * m.r(0.96, 1.02), color, at=at(y), turn_=m.r(-5, 5) if i else 0)
        y += t
        if i in bands:
            drum(m, y, y + 0.30, 1.05, CUT, at=at(y), bevel=0.05)
            y += 0.30
        i += 1
    for f, sign in enumerate(signs):  # the carved ring
        m.push((0, ring, 0), (0, f * 45, 0))
        if sign == "x":
            scratched(m, 0, -0.93)
        elif sign != "-":
            (sign_eye if sign == "e" else sign_ears)(m, 0, 0, 0.92, -0.925, mix(CUT, "wall", 0.25))
        m.pop()
    m.occlude(reach=1.0, strength=0.5, rays=18, ground=0.0)
    return m


def hall_foot(name, seed, crack_, rubble=False):
    """It stays when the pillar goes away in front of the camera. So you still see that something stands there."""
    m = Model(name, seed)
    drum(m, -0.5, 0.42, 1.10, CUT, bevel=0.08)
    c = mix(CUT, CAVE2, 0.55)
    if crack_:  # a piece has broken out
        m.push((0, 0, 0), (0, crack_, 0))
        m.rock((0.35, 0.05, -1.25), (0.62, 0.30, 0.42), c, points=10), m.rock((-0.2, 0.0, -1.38), (0.3, 0.2, 0.26), CUT, points=8)
        m.pop()
    if rubble:  # what fell down when it snapped
        m.rock((1.42, 0.12, 0.35), (0.62, 0.46, 0.55), c, rot=(12, 30, 20), points=10), m.rock((1.75, 0.02, -0.25), (0.36, 0.26, 0.32), CUT, points=8), m.rock((0.95, 0.02, 1.15), (0.44, 0.30, 0.4), c, rot=(0, 60, 14), points=9)
    m.occlude(reach=0.8, strength=0.45, rays=18, ground=0.0)
    return m


def Hall_Pillar_a(): return hall_pillar("Hall_Pillar_a", 3, (0.010, 0.0), "rererere")
def Hall_Pillar_b(): return hall_pillar("Hall_Pillar_b", 7, (-0.012, 0.008), "xexe-exe", bands=(0, 2))
def Hall_Pillar_c(): return hall_pillar("Hall_Pillar_c", 12, (0.0, -0.012), "e---e---", ring=2.75, first=3.2, bands=(1, 4))
def Hall_Pillar_d(): return hall_pillar("Hall_Pillar_d", 17, (0.006, 0.006), "-r-xr--r", first=2.1, bands=(0,), broken=5.2)
def Hall_Foot_a(): return hall_foot("Hall_Foot_a", 3, 0)
def Hall_Foot_b(): return hall_foot("Hall_Foot_b", 7, 200)
def Hall_Foot_c(): return hall_foot("Hall_Foot_c", 12, 120)
def Hall_Foot_d(): return hall_foot("Hall_Foot_d", 17, 0, True)


# ---------------------------------------------------------------- water, roots, moss
def puddle(name, seed, outline, stones):
    m = Model(name, seed)
    for _ in range(2):  # water has no corners
        outline = [p for (ax, az), (bx, bz) in zip(outline, outline[1:] + outline[:1]) for p in ((ax * 0.75 + bx * 0.25, az * 0.75 + bz * 0.25), (ax * 0.25 + bx * 0.75, az * 0.25 + bz * 0.75))]
    s = lambda f, dx=0, dz=0: [(x * f + dx, z * f + dz) for x, z in outline]
    # A flat skin of water: the wet stone around it, the water, and the light of the mushrooms in it
    for f, dx, dz, y, c, g in ((1.16, 0, 0, 0.004, mix(CAVE, "water", 0.16), 0.0), (1.0, 0, 0, 0.007, mix(CAVE, "water", 0.55), 0.10), (0.66, 0.10, -0.06, 0.010, mix(CAVE, "water", 0.72), 0.14), (0.26, 0.24, -0.12, 0.013, mix("water", "mushroom", 0.35), 0.22)):
        o = s(f, dx, dz)
        m.add([(x, y, z) for x, z in o], [tuple(range(len(o)))[::-1]], c, glow=g, vary=0, facevary=0)
    for x, z, q in stones:
        m.rock((x, q * 0.12, z), (q * 1.4, q * 0.6, q), CAVE2, points=9, bevel=0.02)
    return m


def Puddle_a(): return puddle("Puddle_a", 3, [(-1.4, -0.2), (-1.05, -0.75), (-0.2, -0.95), (0.6, -0.70), (1.35, -0.35), (1.45, 0.25), (0.75, 0.65), (0.1, 0.95), (-0.75, 0.80), (-1.25, 0.40)], ((1.42, -0.5, 0.30), (-1.35, 0.55, 0.36), (-1.1, 0.8, 0.2)))
def Puddle_b(): return puddle("Puddle_b", 6, [(-0.8, 0.0), (-0.55, -0.5), (0.1, -0.62), (0.75, -0.35), (0.85, 0.2), (0.3, 0.55), (-0.4, 0.48)], ((0.8, 0.42, 0.24),))


def root(name, seed, lines):
    """Roots of the high grass, far above. They hang down from y = 0."""
    m = Model(name, seed)
    for pts, r in lines:
        n = len(pts) - 1
        for i in range(n):
            t0, t1 = i / n, (i + 1) / n
            m.log(pts[i], pts[i + 1], r * (1 - t0 * 0.75), mix("wood2", CAVE2, 0.4), r * (1 - t1 * 0.75), sides=5, bevel=0, vary=0.08)
    return m


def Root_a(): return root("Root_a", 3, [([(0, 0.3, 0), (0.12, -0.6, -0.05), (-0.10, -1.3, -0.12), (0.05, -2.1, -0.08), (-0.12, -2.7, -0.15)], 0.13), ([(0.06, -0.5, -0.05), (0.45, -0.9, -0.1), (0.55, -1.5, -0.12)], 0.07), ([(-0.5, 0.3, 0.1), (-0.42, -0.5, 0.05), (-0.62, -1.2, 0.0)], 0.08)])
def Root_b(): return root("Root_b", 8, [([(0, 0.3, 0), (-0.2, -0.7, 0.05), (0.05, -1.2, 0.02), (-0.25, -1.9, 0.10)], 0.11), ([(-0.12, -0.8, 0.05), (0.35, -1.3, 0.1), (0.30, -1.8, 0.05)], 0.06), ([(0.6, 0.3, -0.1), (0.52, -0.4, -0.1), (0.75, -0.9, -0.12)], 0.09)])


# ---------------------------------------------------------------- who came here before
EAR = mix("hero2", CAVE2, 0.42)


def Lost_Ear():
    """One long ear of cloth, torn off at its seam. Not the hero's."""
    m = Model("Lost_Ear", 4)
    lying(m, [(-0.055, -0.30), (0.06, -0.31), (0.12, -0.10), (0.135, 0.12), (0.10, 0.30), (0.02, 0.37), (-0.08, 0.31), (-0.125, 0.12), (-0.105, -0.10)], 0.0, 0.055, EAR, bevel=0.02, vary=0.02)
    lying(m, [(-0.03, -0.20), (0.03, -0.20), (0.07, 0.0), (0.075, 0.18), (0.01, 0.27), (-0.06, 0.18), (-0.06, 0.0)], 0.05, 0.062, mix(EAR, "plum", 0.30), vary=0)
    for i in range(5):  # threads that stick out
        x = -0.05 + i * 0.026
        tube(m, [(x, 0.03, -0.30), (x + m.r(-0.02, 0.02), 0.045, -0.36), (x + m.r(-0.05, 0.05), 0.01, -0.41)], 0.007, "stitch", sides=3)
    for i in range(4):
        m.box((0.105 - 0.01 * (i == 0), 0.057, -0.12 + i * 0.12), (0.04, 0.012, 0.018), "stitch", rot=(0, 20, 0), bevel=0, crooked=0)
    m.occlude(reach=0.2, strength=0.4, rays=14, ground=0.0)
    return m


def Lost_Buttons():
    """Three black eyes, sewn off, in a small row on a flat stone. Somebody put them there."""
    m = Model("Lost_Buttons", 6)
    m.rock((0, 0.03, 0), (0.62, 0.22, 0.44), CUT, points=12, flat=0.95, bevel=0.025)
    for x, z, r, c in ((-0.15, 0.02, 0.060, "plum"), (0.01, -0.03, 0.066, DARK), (0.17, 0.03, 0.055, "rust")):
        m.lathe((x, 0.105, z), [(r, 0), (r, 0.018), (r * 0.72, 0.022), (r * 0.70, 0.014)], c, sides=10, rot=(m.r(-6, 6), 0, m.r(-6, 6)), light=0.4)
        for s in (-1, 1):
            m.box((x + s * r * 0.24, 0.121, z), (0.012, 0.006, 0.012), "hay", bevel=0, crooked=0)
    tube(m, [(0.17, 0.125, 0.03), (0.22, 0.13, 0.08), (0.27, 0.09, 0.06), (0.33, 0.02, 0.10)], 0.006, "stitch", sides=3)
    m.occlude(reach=0.2, strength=0.4, rays=14, ground=0.0)
    return m


def Old_Bridge_a():
    """This side: two posts, and the planks hang down into the crack on their ropes. The hole is at +z."""
    m = Model("Old_Bridge_a", 5)
    for x, t in ((-1.30, (9, 0, 5)), (1.30, (6, 0, -4))):
        m.push((x, 0, -0.30), t)
        m.log((0, -0.2, 0), (0, 1.22, 0), 0.13, BEAM, 0.105, sides=6, bevel=0.03, cut="hay"), m.lathe((0, 0, 0), [(0.15, 0.80), (0.15, 0.96)], "hay", sides=7, wobble=0.05)
        m.pop()
        tube(m, [(x, 0.86, -0.22), (x * 0.96, 0.62, 0.02), (x * 0.90, 0.10, 0.14), (x * 0.86, -1.4, 0.16), (x * 0.83, -3.4, 0.15), (x * 0.84, -3.75, 0.2)], 0.04, "hay", sides=5)
    for i, y in enumerate((-0.30, -0.95, -1.48, -2.30, -2.92)):
        if i == 3:  # this one hangs on one rope only
            m.box((-0.62, y - 0.34, 0.16), (0.30, 1.9, 0.08), BOARD, rot=(0, 0, -11), bevel=0.02, crooked=0.02)
            continue
        m.box((m.r(-0.05, 0.05), y, 0.16), (2.55, 0.34, 0.09), BOARD, rot=(0, 0, (4, -7, 3, 0, -5)[i]), bevel=0.025, crooked=0.02, vary=0.1)
    m.occlude(reach=0.6, strength=0.45, rays=16)
    return m


def Old_Bridge_b():
    """The other side: the same posts, the ropes cut with a knife."""
    m = Model("Old_Bridge_b", 8)
    for x, t, l in ((-1.25, (-7, 0, -5), 0.5), (1.32, (-14, 0, 8), 0.8)):
        m.push((x, 0, -0.30), (-t[0], 0, t[2]))
        m.log((0, -0.2, 0), (0, 1.16 if x < 0 else 0.86, 0), 0.13, BEAM, 0.105, sides=6, bevel=0.03, cut="hay"), m.lathe((0, 0, 0), [(0.15, 0.60), (0.15, 0.76)], "hay", sides=7, wobble=0.05)
        m.pop()
        tube(m, [(x, 0.68, -0.22), (x + 0.12, 0.42, -0.02), (x + 0.16, 0.06, 0.02), (x + 0.10, -l, 0.14)], 0.04, "hay", sides=5)
    m.occlude(reach=0.6, strength=0.45, rays=16)
    return m


# ---------------------------------------------------------------- the mine
def Mine_Support_a():
    """5 m wide, 4.4 m to the beam. Its lamp is dead, a part of its own, and swings."""
    m = Model("Mine_Support_a", 3)
    for s in (-1, 1):
        m.box((s * 2.18, 1.9, 0), (0.42, 5.0, 0.40), BEAM, rot=(0, 0, s * 2), bevel=0.06, crooked=0.03, foot=0.2)
        m.box((s * 1.72, 3.86, 0), (0.24, 1.25, 0.24), BOARD, rot=(0, 0, s * 44), bevel=0.04, crooked=0.02)
        m.box((s * 2.19, 0.60, 0), (0.50, 0.15, 0.48), OLD, rot=(0, 0, s * 2), bevel=0.025)
        for z in (-0.21, 0.21):
            m.box((s * 2.05, 4.25, z * 1.05), (0.24, 0.40, 0.05), OLD, bevel=0.015)
    m.box((0, 4.42, 0), (5.1, 0.44, 0.46), BEAM, rot=(0, 0, 0.8), bevel=0.07, crooked=0.03)
    stroke(m, [(-0.72, 4.33), (-0.72, 4.52)], 0.05, -0.245, "wall2"), stroke(m, [(-0.58, 4.33), (-0.58, 4.52)], 0.05, -0.245, "wall2"), stroke(m, [(-0.44, 4.33), (-0.44, 4.52)], 0.05, -0.245, "wall2")
    m.part("Lamp", (0.25, 4.20, 0))
    m.push((0.25, 4.20, 0))
    tube(m, [(0, 0.02, 0), (0, -0.30, 0)], 0.022, IRON, sides=4)
    lantern(m, -0.72)
    m.pop(), m.part("Mine_Support_a")
    m.occlude(reach=0.9, strength=0.45, rays=16, ground=0.0, ignore=("Lamp",))
    return m


def lantern(m, y, glass=mix(DARK, "metal", 0.35), glow=0.0):
    """Old and empty. y: its foot."""
    m.lathe((0, y, 0), [(0.15, 0), (0.17, 0.05), (0.12, 0.08)], OLD, sides=8), m.lathe((0, y + 0.07, 0), [(0.10, 0), (0.115, 0.12), (0.09, 0.22)], glass, sides=8, glow=glow)
    m.lathe((0, y + 0.28, 0), [(0.13, 0), (0.17, 0.03), (0.08, 0.12), (0.04, 0.14)], OLD, sides=8)
    for k in range(3):
        a = k * 2.094 + 0.4
        m.log((math.cos(a) * 0.135, y + 0.06, math.sin(a) * 0.135), (math.cos(a) * 0.125, y + 0.30, math.sin(a) * 0.125), 0.016, OLD, sides=4, bevel=0)


def Mine_Support_b():
    """The mountain was stronger: the beam has cracked, a second post holds it. Still 3 m of air below it."""
    m = Model("Mine_Support_b", 7)
    m.box((-2.18, 1.9, 0), (0.42, 5.0, 0.40), BEAM, rot=(0, 0, -2), bevel=0.06, crooked=0.03, foot=0.2)
    m.box((2.20, 1.7, 0), (0.42, 4.6, 0.40), BEAM, rot=(0, 0, 4), bevel=0.06, crooked=0.03, foot=0.2)
    m.box((1.72, 1.55, 0.06), (0.30, 4.3, 0.30), BOARD, rot=(0, 0, -6), bevel=0.05, crooked=0.03)
    m.box((-1.18, 4.24, 0), (2.75, 0.44, 0.46), BEAM, rot=(0, 0, -7), bevel=0.07, crooked=0.03)
    m.box((1.28, 4.02, 0.03), (2.45, 0.44, 0.44), BEAM, rot=(0, 0, 8), bevel=0.07, crooked=0.03)
    for i, (dx, dy, r) in enumerate(((0.0, 0.10, 30), (0.10, -0.02, 8), (0.02, -0.16, -18), (-0.06, 0.0, -34))):  # splinters
        m.box((0.10 + dx, 3.98 + dy, (i - 1.5) * 0.10), (0.46, 0.06, 0.07), "hay", rot=(0, m.r(-10, 10), r), bevel=0.01, crooked=0.02)
    m.box((-1.72, 3.74, 0), (0.24, 1.15, 0.24), BOARD, rot=(0, 0, -44), bevel=0.04, crooked=0.02)
    m.box((-2.19, 0.60, 0), (0.50, 0.15, 0.48), OLD, rot=(0, 0, -2), bevel=0.025)
    for x, z, s in ((1.9, -0.45, 0.4), (2.25, 0.42, 0.34), (1.62, 0.34, 0.22)):
        m.rock((x, s * 0.2, z), (s * 1.3, s * 0.8, s), CAVE2, points=9)
    m.occlude(reach=0.9, strength=0.45, rays=16, ground=0.0)
    return m


def rails(m, a, b, gauge=0.6, bent=None):
    for s in (-1, 1):
        n = 1 if not (bent and s == bent) else 5
        last = Vector((s * gauge, 0.14, a))
        for i in range(1, n + 1):
            t = i / n
            p = Vector((s * gauge + (0.28 * t ** 3 if n > 1 else 0), 0.14 + (0.42 * t ** 3 if n > 1 else 0), a + (b - a) * t))
            d, mid = p - last, (p + last) / 2
            m.push(tuple(mid), (-math.degrees(math.atan2(d.y, math.hypot(d.x, d.z))), math.degrees(math.atan2(d.x, d.z)), 0))
            m.box((0, 0, 0), (0.11, 0.055, d.length + 0.02), mix("metal", "rust", 0.35), bevel=0.016, crooked=0.003), m.box((0, -0.055, 0), (0.06, 0.09, d.length + 0.01), IRON, bevel=0, crooked=0)
            m.pop()
            last = p


def Rails_Old():
    """5 m of the first rails, narrow and rusty. One sleeper is missing."""
    m = Model("Rails_Old", 4)
    rails(m, -2.5, 2.5)
    for z in (-2.15, -1.05, 1.0, 2.05):
        sleeper(m, z, 0, m.r(-3, 3), 1.75)
    m.rock((0.2, 0.03, -0.1), (0.34, 0.18, 0.28), CAVE2, points=9, bevel=0.02), m.rock((-0.25, 0.02, 0.25), (0.22, 0.13, 0.2), CAVE, points=8, bevel=0.015)
    m.occlude(reach=0.4, strength=0.45, rays=16, ground=0.0)
    return m


def Rails_Old_End():
    m = Model("Rails_Old_End", 9)
    rails(m, -1.2, 1.3, bent=1)
    sleeper(m, -0.75, 0, 2, 1.75), sleeper(m, 0.15, 0.05, -7, 1.7), sleeper(m, 1.35, -0.5, 38, 1.5)
    m.occlude(reach=0.4, strength=0.45, rays=16, ground=0.0)
    return m


def Mine_Cart():
    """1.3 x 0.9 x 1.9 m on a floor at y = 0. It never left: one wheel is off, and crystals grow in it."""
    m = Model("Mine_Cart", 6)
    m.box((0, 0.74, 0), (1.24, 0.88, 1.84), "wood2", bevel=0.04, crooked=0.02, foot=0.2, taper=1.05)
    m.box((0, 1.16, 0), (1.12, 0.10, 1.70), DARK, bevel=0, crooked=0)
    for s in (-1, 1):
        for y in (0.52, 0.80, 1.05):
            m.box((s * 0.645, y, 0), (0.06, 0.24, 1.90), BOARD, bevel=0.018, crooked=0.012, vary=0.1), m.box((0, y, s * 0.945), (1.30, 0.24, 0.06), BOARD, bevel=0.018, crooked=0.012, vary=0.1)
        for z in (-0.62, 0.62):
            m.box((s * 0.69, 0.76, z), (0.06, 0.94, 0.15), OLD, bevel=0.018, crooked=0.01), bolts(m, [(s * 0.725, 0.45, z), (s * 0.725, 1.05, z)], 0.06, "metal")
        m.box((s * 0.66, 1.19, 0), (0.12, 0.10, 1.98), OLD, bevel=0.025, crooked=0.01), m.box((0, 1.19, s * 0.96), (1.40, 0.10, 0.12), OLD, bevel=0.025, crooked=0.01)
        for z in (-0.6, 0.6):
            gone = s > 0 and z < 0
            at, rot = ((0.98, 0.02, -1.05), (3, 0, 5)) if gone else ((s * 0.60, 0.25, z), (0, 0, -90 * s))
            m.push(at, rot)
            m.lathe((0, 0, 0), [(0.27, 0), (0.27, 0.05), (0.22, 0.06), (0.22, 0.16), (0.08, 0.16), (0.07, 0.21)], IRON, sides=9, facevary=0.06)
            m.pop()
    m.box((0.45, 0.10, -0.60), (0.34, 0.22, 0.30), "stone", bevel=0.04, crooked=0.03)
    for at, way, r, l in (((-0.15, 1.12, 0.35), (-0.2, 1, 0.15), 0.12, 0.52), ((0.18, 1.12, 0.18), (0.4, 1, -0.2), 0.10, 0.40), ((0.05, 1.12, -0.38), (-0.1, 1, -0.4), 0.09, 0.36)):
        shard(m, at, way, r, l, mix("crystal", "wall2", m.r(0.3, 0.6)), glow=0.32)
    for x, z, s in ((-0.32, -0.15, 0.36), (0.30, -0.50, 0.32), (0.28, 0.58, 0.34), (-0.30, 0.66, 0.30)):
        m.rock((x, 1.18, z), (s * 1.3, s * 0.7, s), CAVE2, points=9, bevel=0.025)
    m.occlude(reach=0.6, strength=0.45, rays=16, ground=0.0)
    return m


def Miner_Lunch():
    """A crate of 0.9 m as a table for two. One cup is full, one bread is bitten. They only wanted to look quickly."""
    m = Model("Miner_Lunch", 8)
    m.box((0, 0.44, 0), (0.80, 0.82, 0.80), DARK, bevel=0, crooked=0)
    for f in range(4):
        m.push((0, 0, 0), (0, f * 90, 0)), m.planks(-0.42, 0.42, 0.04, 0.84, -0.405, BOARD, 3, thick=0.05, upright=False)
        for s in (-1, 1):
            m.box((s * 0.385, 0.44, -0.425), (0.13, 0.88, 0.05), BEAM, bevel=0.015, crooked=0.008)
        m.pop()
    m.planks(-0.45, 0.45, -0.45, 0.45, 0, BOARD, 4, thick=0.06, rot=(90, 0, 0), at=(0, 0.87, 0))
    y = 0.90
    lying(m, [(-0.36, -0.30), (0.16, -0.34), (0.20, 0.20), (-0.30, 0.26)], y, y + 0.014, mix("plum", "wall2", 0.4), vary=0.02)  # a cloth
    for x, z, h in ((-0.24, 0.02, 0.13), (0.30, 0.22, 0.13)):
        m.lathe((x, y, z), [(0.055, 0), (0.065, h), (0.050, h), (0.045, h * 0.8)], "metal", sides=8)
    m.lathe((-0.24, y + 0.10, 0.02), [(0.05, 0), (0.05, 0.012)], mix("water", "plum", 0.5), sides=8)
    m.box((-0.05, y + 0.06, -0.14), (0.24, 0.10, 0.15), "hay", rot=(0, 18, 0), bevel=0.035, crooked=0.012), m.box((0.09, y + 0.05, -0.09), (0.05, 0.08, 0.13), mix("hay", "cream", 0.35), rot=(0, 40, 0), bevel=0.015, crooked=0.015)
    # two helmets: one on the table, one on the ground
    for at, rot in (((0.20, y, -0.16), (0, 30, 0)), ((0.68, 0.03, -0.22), (0, -40, 158))):
        m.push(at, rot)
        if rot[2] > 90:
            m.push((0, -0.18, 0))
        helmet(m)
        if rot[2] > 90:
            m.pop()
        m.pop()
    m.occlude(reach=0.5, strength=0.45, rays=16, ground=0.0)
    return m


def helmet(m):
    m.ball((0, 0.02, 0), (0.17, 0.17, 0.19), "rust", detail=2, shape=lambda p: (p.x, max(p.y, 0), p.z)), m.lathe((0, 0, 0), [(0.21, 0), (0.22, 0.02), (0.16, 0.05)], "rust", sides=12), m.box((0, 0.11, -0.17), (0.09, 0.08, 0.07), "metal", rot=(-20, 0, 0), bevel=0.018)


def Pickaxe():
    """It leans at a wall: foot at (0, 0, 0), the wall at +z."""
    m = Model("Pickaxe", 3)
    m.log((0, 0, 0), (0, 1.18, 0), 0.045, "hay", 0.038, sides=6, bevel=0.01, rings=2, bend=0.02)
    for s in (-1, 1):
        m.add([(0, 1.05, -0.05), (0, 1.05, 0.05), (0, 1.19, 0.05), (0, 1.19, -0.05), (s * 0.24, 1.07, -0.035), (s * 0.24, 1.07, 0.035), (s * 0.24, 1.16, 0.035), (s * 0.24, 1.16, -0.035), (s * 0.48, 0.94, 0.0)], [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 8), (5, 6, 8), (6, 7, 8), (7, 4, 8), (0, 3, 2, 1)], "metal", bevel=0.012)
    m.box((0, 1.12, 0), (0.12, 0.17, 0.12), IRON, bevel=0.02)
    return m


def Bucket():
    """It stands below a drop that still falls."""
    m = Model("Bucket", 4)
    m.lathe((0, 0, 0), [(0.16, 0), (0.23, 0.36), (0.20, 0.36), (0.17, 0.26)], BOARD, sides=9), m.lathe((0, 0, 0), [(0.185, 0.07), (0.20, 0.12)], OLD, sides=9), m.lathe((0, 0, 0), [(0.218, 0.26), (0.232, 0.31)], OLD, sides=9)
    m.lathe((0, 0.27, 0), [(0.185, 0), (0.185, 0.012)], mix("water", "mushroom", 0.3), sides=9, glow=0.35, vary=0)
    tube(m, [(-0.22, 0.33, 0), (-0.21, 0.20, -0.14), (0.0, 0.13, -0.24), (0.21, 0.20, -0.14), (0.22, 0.33, 0)], 0.018, IRON, sides=4)
    m.occlude(reach=0.3, strength=0.4, rays=16, ground=0.0)
    return m


def Old_Lamp():
    m = Model("Old_Lamp", 5)
    lantern(m, 0.0), tube(m, [(-0.10, 0.40, 0), (-0.09, 0.52, 0), (0.0, 0.57, 0), (0.09, 0.52, 0), (0.10, 0.40, 0)], 0.018, IRON, sides=4)
    m.occlude(reach=0.3, strength=0.4, rays=16, ground=0.0)
    return m


def Lit_Lamp():
    """The only one that still burns: whoever ran to the bus last has put it down behind the door."""
    m = Model("Lit_Lamp", 6)
    lantern(m, 0.0, "#ffb445", 1.0), tube(m, [(-0.10, 0.40, 0), (-0.09, 0.52, 0), (0.0, 0.57, 0), (0.09, 0.52, 0), (0.10, 0.40, 0)], 0.018, IRON, sides=4)
    m.occlude(reach=0.3, strength=0.3, rays=16, ground=0.0)
    return m


# ---------------------------------------------------------------- the door between the mountain and the road
def door_frame(name, seed, tall, wide=4.0, outside=False):
    """Timber around a hole of 4 m. (0, 0, 0) is the middle of the threshold; the wood stands at -z of it (outside: at +z)."""
    m = Model(name, seed)
    z = 0.22 if outside else -0.22
    m.push((0, 0, z))
    for s in (-1, 1):
        x = s * (wide / 2 + 0.22)
        m.box((x, tall / 2 - 0.25, 0), (0.52, tall + 0.5, 0.52), BEAM, rot=(0, 0, s * 0.8), bevel=0.07, crooked=0.03, foot=0.2)
        for y in (0.45, tall * 0.52, tall - 0.40):
            m.box((x, y, 0), (0.60, 0.18, 0.60), OLD, bevel=0.03, crooked=0.012)
        m.box((x + s * 0.02, 0.05, 0), (0.86, 0.46, 0.76), CUT, bevel=0.07, crooked=0.03)
        m.box((s * (wide / 2 - 0.36), tall - 0.42, 0.02 if outside else -0.02), (0.26, 1.15, 0.28), BOARD, rot=(0, 0, s * 45), bevel=0.04, crooked=0.02)
    m.box((0, tall + 0.24, 0), (wide + 1.55, 0.56, 0.60), BEAM, rot=(0, 0, -0.9), bevel=0.08, crooked=0.03)
    m.pop()
    return m


def crossed_picks(m, y, z):
    for s in (-1, 1):
        m.push((0, y, z - 0.05 * (s > 0)), (0, 0, s * 40))
        m.log((0, -0.75, 0), (0, 0.72, 0), 0.055, "hay", sides=6, bevel=0.015)
        m.add([(-0.52, 0.42, 0), (0, 0.72, -0.06), (0.52, 0.42, 0), (0, 0.52, -0.06), (0, 0.72, 0.06), (0, 0.52, 0.06)], [(0, 1, 3), (1, 2, 3), (0, 5, 4), (4, 5, 2), (0, 4, 1), (1, 4, 2), (0, 3, 5), (3, 2, 5)], "metal", bevel=0.012)
        m.pop()


def Mine_Door_Frame_a():
    """The side of the cave: 3.8 m high. (0, 0, 0) is the middle of the threshold."""
    m = door_frame("Mine_Door_Frame_a", 3, 3.72)
    for i in range(4):  # everybody who went through made a mark. The lowest one is small
        stroke(m, [(2.10, 1.0 + i * 0.28), (2.32, 1.03 + i * 0.28)], 0.045, -0.50, "wall2")
    m.occlude(reach=0.9, strength=0.45, rays=16, ground=0.0)
    return m


def Mine_Door_Frame_b():
    """The side of the road: 5.7 m high, with the sign of the mine over it."""
    m = door_frame("Mine_Door_Frame_b", 6, 4.95, outside=True)
    for x, h in ((-1.1, 0.95), (-0.2, 1.05), (0.75, 0.9)):  # boards over the beam
        m.box((x, 5.75, 0.10), (0.92, h - 0.1, 0.12), BOARD, rot=(0, 0, m.r(-2, 2)), bevel=0.03, crooked=0.02, vary=0.1)
    crossed = 6.05
    m.push((0, 0, 0), (0, 180, 0)), plate(m, round_(0, crossed, 0.62, 0.62, 12), -0.30, OLD, deep=0.10, bevel=0.03), crossed_picks(m, crossed, -0.40), m.pop()
    m.occlude(reach=0.9, strength=0.45, rays=16, ground=0.0)
    return m


def Rail_Hole_Frame():
    """Around the hole of the wagons: 3.6 m wide, 3.1 m high. It looks to +z."""
    m = door_frame("Rail_Hole_Frame", 11, 3.02, 3.6, outside=True)
    m.push((0, 0, 0), (0, 180, 0))
    m.box((0.35, 3.30, -0.56), (1.30, 0.34, 0.07), BOARD, rot=(0, 0, 4), bevel=0.02, crooked=0.02)  # a board with wagons: how many a day
    for i in range(4):
        stroke(m, [(0.0 + i * 0.2, 3.22), (0.02 + i * 0.2, 3.40)], 0.04, -0.605, "wall2")
    m.pop()
    m.occlude(reach=0.9, strength=0.45, rays=16, ground=0.0)
    return m


def Helmet_Board():
    """Five hooks, three helmets. It hangs on the rock and looks to +z. (0, 0, 0) is the middle of the board."""
    m = Model("Helmet_Board", 9)
    m.push((0, 0, 0), (0, 180, 0))
    m.box((0, 0, -0.05), (2.85, 0.30, 0.10), BOARD, bevel=0.03, crooked=0.02)
    for i in range(4):
        x = -1.12 + i * 0.75
        m.log((x, -0.02, -0.08), (x, 0.05, -0.27), 0.03, IRON, sides=5, bevel=0)
        if i == 1:  # his hook is empty, but his scarf is there
            m.add([(x - 0.10, -0.02, -0.18), (x + 0.12, -0.02, -0.18), (x + 0.08, -0.62, -0.14), (x - 0.13, -0.55, -0.15), (x - 0.08, 0.0, -0.24), (x + 0.08, 0.0, -0.24), (x + 0.05, -0.60, -0.19), (x - 0.10, -0.53, -0.20)], [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "plum")
            continue
        m.push((x, -0.16, -0.22), (18, (0, 0, -25, 14)[i], (4, 0, -9, 6)[i])), helmet(m), m.pop()
    m.pop()
    m.occlude(reach=0.4, strength=0.45, rays=16)
    return m


def mine_door(name, seed, tall):
    """Two wings, 4 m wide. (0, 0, 0) is the middle of its foot. Wood, iron bands, two rings, a gap that never closes."""
    m = Model(name, seed)
    m.box((0, tall / 2, 0), (3.96, tall, 0.12), DARK, bevel=0, crooked=0)
    for s in (-1, 1):
        for f in (0, 180):
            m.push((0, 0, 0), (0, f, 0))
            q = s if f == 0 else -s
            m.planks(0.03 if q > 0 else -1.97, 1.97 if q > 0 else -0.03, 0.05, tall - 0.02, -0.11, BOARD, 5, thick=0.14)
            for h in (0.17, 0.5, 0.83):
                m.box((q * 1.0, tall * h, -0.20), (1.88, 0.24, 0.08), IRON, bevel=0.03, crooked=0.012), bolts(m, [(q * (0.25 + 0.5 * i), tall * h, -0.25) for i in range(4)], 0.09, OLD, "z")
            m.box((q * 1.0, tall * 0.335, -0.17), (0.22, math.hypot(1.6, tall * 0.33), 0.07), BEAM, rot=(0, 0, -q * math.degrees(math.atan2(1.6, tall * 0.33))), bevel=0.03)
            tube(m, [(q * 0.32 + math.sin(math.radians(a)) * 0.15, 1.52 + math.cos(math.radians(a)) * 0.15, -0.27) for a in range(0, 361, 45)], 0.026, "metal", sides=4)
            m.box((q * 0.32, 1.72, -0.24), (0.12, 0.14, 0.08), OLD, bevel=0.02)
            m.pop()
    m.split(1.8)
    m.occlude(reach=0.7, strength=0.45, rays=16)
    return m


def Mine_Door_a(): return mine_door("Mine_Door_a", 3, 3.85)
def Mine_Door_b(): return mine_door("Mine_Door_b", 7, 5.60)


MODELS = [Mushroom_a, Mushroom_b, Mushroom_c, Mushroom_d, Mushroom_e, Mushroom_f, Crystal_a, Crystal_b, Crystal_c,
          Stalactite_a, Stalactite_b, Stalactite_c, Stalagmite_a, Stalagmite_b, Stalagmite_c, Cave_Wall_a, Cave_Wall_b, Cave_Wall_c, Cave_Ceiling_a, Cave_Ceiling_b, Cave_Ceiling_c,
          Crack_Edge_a, Crack_Edge_b, Crack_Edge_c, Pillar_a, Pillar_b, Pillar_c, Pillar_d, Pillar_Upper_a, Pillar_Upper_b, Hall_Pillar_a, Hall_Pillar_b, Hall_Pillar_c, Hall_Pillar_d, Hall_Foot_a, Hall_Foot_b, Hall_Foot_c, Hall_Foot_d,
          Puddle_a, Puddle_b, Root_a, Root_b, Lost_Ear, Lost_Buttons, Old_Bridge_a, Old_Bridge_b,
          Mine_Support_a, Mine_Support_b, Rails_Old, Rails_Old_End, Mine_Cart, Miner_Lunch, Pickaxe, Bucket, Old_Lamp, Lit_Lamp,
          Mine_Door_Frame_a, Mine_Door_Frame_b, Rail_Hole_Frame, Helmet_Board, Mine_Door_a, Mine_Door_b]
VIEWS.update({"Cave_Ceiling_a": [(25, -30), (120, -30)], "Cave_Ceiling_b": [(25, -30), (120, -30)], "Cave_Ceiling_c": [(25, -30), (120, -30)], "Crack_Edge_a": [(200, 24)], "Crack_Edge_b": [(200, 24)], "Crack_Edge_c": [(200, 24)],
              "Mushroom_a": [(25, -10), (205, 25)], "Puddle_a": [(20, 40)], "Puddle_b": [(20, 40)], "Lost_Ear": [(20, 45)], "Lost_Buttons": [(20, 35)], "Mine_Door_Frame_b": [(200, 8)], "Rail_Hole_Frame": [(200, 8)], "Helmet_Board": [(200, 5)],
              "Old_Bridge_a": [(200, 12)], "Old_Bridge_b": [(200, 12)], "Pickaxe": [(20, 8)], "Bucket": [(20, 25)], "Old_Lamp": [(20, 14)], "Cave_Wall_a": [(20, 5)], "Cave_Wall_b": [(20, 5)], "Cave_Wall_c": [(20, 5)]})
