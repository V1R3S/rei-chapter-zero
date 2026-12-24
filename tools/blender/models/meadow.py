"""Place 2, the high grass, and the mill at its end. The sizes are the same as in tools/world/Meadow.cs and Gorge.cs."""
import math
from kit import Model, Vector, mix, rgb

VIEWS = {}
SOIL, STRAW, SACK, NIGHT, DARKWOOD = mix("cliff", "ground", 0.35), mix("hay", "wood2", 0.22), mix("hay", "wood2", 0.45), mix("follower", "wood", 0.35), "wood"


# ---------------------------------------------------------------- small helpers of this place
def paint(m, func, part=None):
    """Goes over the finished colors once more. func(point, color) -> color, points like in Unity."""
    for name, p in m.parts.items():
        if part and name != part:
            continue
        col, o = p["bm"].loops.layers.color["Col"], p["pivot"]
        for f in p["bm"].faces:
            for l in f.loops:
                v, c = l.vert.co, l[col]
                n = func(Vector((-v.x, v.z, -v.y)) + o, (c[0], c[1], c[2]))
                l[col] = (n[0], n[1], n[2], c[3])


def ease(a, b, x):
    x = max(0.0, min(1.0, (x - a) / (b - a)))
    return x * x * (3 - 2 * x)


def blade(m, x, z, tall, wide, way, lean, color, rows=1, thick=0.38, low=-0.05):
    """One thick leaf like cut paper: three sides, pointed, bent over to `way` (degrees)."""
    a = math.radians(way)
    out, side = Vector((math.sin(a), 0, math.cos(a))), Vector((math.cos(a), 0, -math.sin(a)))
    verts, faces = [], []
    for t, w in [(0.0, 0.62), (0.45, 1.0)] if rows == 1 else [(0.0, 0.62), (0.34, 1.0), (0.70, 0.74)]:
        c = Vector((x, low + (tall - low) * t, z)) + out * lean * t * t
        verts += [tuple(c - side * wide * w / 2), tuple(c + side * wide * w / 2), tuple(c + out * wide * w * thick)]
    n = len(verts) // 3
    verts.append(tuple(Vector((x, tall, z)) + out * lean))
    for i in range(n - 1):
        for k in range(3):
            faces.append((i * 3 + k, i * 3 + (k + 1) % 3, i * 3 + 3 + (k + 1) % 3, i * 3 + 3 + k))
    for k in range(3):
        faces.append((n * 3 - 3 + k, n * 3 - 3 + (k + 1) % 3, n * 3))
    m.add(verts, faces, color, vary=0.07, facevary=0.0, smooth=True)  # soft and few points: there are thousands


def spikes(m, at, way, count, long, color, spread=0.5, thick=0.035):
    """A handful of straw."""
    for _ in range(count):
        d = (Vector(way) + Vector((m.r(-1, 1), m.r(-1, 1), m.r(-1, 1))) * spread).normalized()
        m.log(at, Vector(at) + d * long * m.r(0.7, 1.1), thick, color, r1=0.008, sides=3, bevel=0, vary=0.14)


def robe(m, rings, color, sides=9, tear=0.16, inner="shadow", crease=0.06, deep=0.5, **more):
    """A torn cloth around the middle, rings of ((x, y, z), rx, rz) from the closed top to the ragged hem. Inside it is dark."""
    verts, faces, n = [], [], len(rings)
    first, last = Vector(rings[0][0]), Vector(rings[-1][0])
    down = (last - first).normalized()
    side = down.cross(Vector((0, 0, 1))).normalized() if abs(down.z) < 0.9 else Vector((1, 0, 0))
    front = side.cross(down).normalized()
    for i, (c, rx, rz) in enumerate(rings):
        t = i / (n - 1)
        for k in range(sides):
            a = k * 2 * math.pi / sides
            fold = 1 + crease * t * (1 if k % 2 else -1) + m.r(-0.03, 0.03)
            drop = (m.r(-0.3, 1.0) * tear if k % 2 else m.r(-1.0, 0.2) * tear) if i == n - 1 else 0
            verts.append(tuple(Vector(c) + side * math.cos(a) * rx * fold + front * math.sin(a) * rz * fold + down * drop))
    faces.append(tuple(range(sides)))
    for i in range(n - 1):
        for k in range(sides):
            faces.append((i * sides + k, i * sides + (k + 1) % sides, (i + 1) * sides + (k + 1) % sides, (i + 1) * sides + k))
    verts.append(tuple(last + (Vector(rings[-2][0]) - last) * deep))
    for k in range(sides):
        faces.append(((n - 1) * sides + k, (n - 1) * sides + (k + 1) % sides, len(verts) - 1))
    d = m._way(down)
    m.add(verts, faces, color, tone=lambda p, q: inner if q.dot(d) > 0.45 else None, **more)
    return verts[(n - 2) * sides:n * sides]


def patch(m, at, size, color, rot=(0, 0, 0), thread="hay", marks=3):
    """A piece of other cloth, sewn on by hand."""
    m.push(at, rot)
    m.box((0, 0, 0), (size[0], size[1], 0.025), color, bevel=0, crooked=size[0] * 0.08)
    for i in range(marks):
        x = (i + 0.5) / marks * size[0] - size[0] / 2
        for s in (-1, 1):
            m.box((x, s * size[1] / 2, 0.008), (0.014, 0.07, 0.028), thread, bevel=0, crooked=0.004, rot=(0, 0, m.r(-20, 20)))
    m.pop()


def stone_face(m, x0, x1, y0, y1, back, front, color, soft=0.05, skew=0.03):
    """One stone of a wall that looks to +z. It has no back, and its edges are painted light."""
    j = lambda: m.r(-skew, skew)
    a = [(x0 + j() * 0.3, y0 + j() * 0.3), (x1 + j() * 0.3, y0 + j() * 0.3), (x1 + j() * 0.3, y1 + j() * 0.3), (x0 + j() * 0.3, y1 + j() * 0.3)]
    b = [(a[0][0] + soft, a[0][1] + soft), (a[1][0] - soft, a[1][1] + soft), (a[2][0] - soft, a[2][1] - soft), (a[3][0] + soft, a[3][1] - soft)]
    tilt = [m.r(-0.02, 0.02) for _ in range(4)]
    verts = [(x, y, back) for x, y in a] + [(x, y, front - soft * 0.8) for x, y in a] + [(x, y, front + t) for (x, y), t in zip(b, tilt)]
    faces = [(8, 9, 10, 11)] + [(k + 4, (k + 1) % 4 + 4, (k + 1) % 4 + 8, k + 8) for k in range(4)] + [(k, (k + 1) % 4, (k + 1) % 4 + 4, k + 4) for k in range(4)]
    way = m._way(Vector((0, 0, 1)))
    light = mix(color, (0.86, 0.80, 1.0), 0.24)
    def tone(p, n):
        d = n.dot(way)
        return None if d > 0.95 or d < 0.2 else light if n.y > -0.1 else mix(color, "shadow", 0.25)
    m.add(verts, faces, color, vary=0.09, tone=tone)


# ---------------------------------------------------------------- the grass
def grass(name, seed, leaves, stalks=0, spread=0.36):
    m = Model(name, seed)
    m.parts = {}
    m.part(name + "_wind")
    for i in range(leaves):
        big = i % 5 < 3
        a = i * 137.5 + m.r(-25, 25)
        r = spread * math.sqrt((i + 0.4) / leaves)
        tall = m.r(1.50, 1.84) if big else m.r(1.00, 1.50)
        blade(m, math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r, tall, m.r(0.17, 0.24) if big else m.r(0.12, 0.17),
              a + m.r(-35, 35), m.r(0.30, 0.56) + r * 0.6, mix(mix("grass2", "teal", m.r(0.2, 0.7)), "grass", m.r(0.0, 0.6)), rows=2 if big else 1, thick=0.26)
    # Wet night grass: nearly black-teal where the blades stand close, and only the bent tips catch a little cold light.
    tip = mix("teal", "grass", 0.45)
    paint(m, lambda p, c: mix(mix("#0d2a2e", mix(c, "#17414a", 0.35), ease(0.0, 0.9, p.y)), tip, 0.55 * ease(1.05, 1.85, p.y)))
    for i in range(stalks):
        a = math.radians(70 + i * 160 + m.r(-20, 20))
        x, z, tall = math.sin(a) * 0.16, math.cos(a) * 0.16, m.r(1.98, 2.3)
        tip = (x + math.sin(a) * 0.30, tall - 0.42, z + math.cos(a) * 0.30)
        m.log((x, 0.6, z), tip, 0.024, mix("grass", "stone2", 0.4), r1=0.018, sides=3, bevel=0, vary=0.05)
        # the seed head, silver like the moon
        end = (tip[0] + math.sin(a) * 0.22, tall, tip[2] + math.cos(a) * 0.22)
        mid = tuple(p + (q - p) * 0.35 for p, q in zip(tip, end))
        m.log(tip, mid, 0.02, mix("stone2", "grass", 0.25), r1=0.066, sides=4, bevel=0, vary=0.05)
        m.log(mid, end, 0.066, mix("stone2", "cloth", 0.15), r1=0.01, sides=4, bevel=0, vary=0.05)
    return m


def Grass_a():
    return grass("Grass_a", 3, 13)


def Grass_b():
    return grass("Grass_b", 11, 10, spread=0.30)


def Grass_c():
    return grass("Grass_c", 23, 10, stalks=2, spread=0.33)


def Grass_low():
    """Short grass on the open ground and along the walls. It hides nobody, and one sees that."""
    m = Model("Grass_low", 5)
    m.parts = {}
    m.part("Grass_low_wind")
    for i in range(6):
        a = i * 137.5
        blade(m, math.sin(math.radians(a)) * 0.10 * (i % 3), math.cos(math.radians(a)) * 0.10 * (i % 3), m.r(0.20, 0.40), m.r(0.09, 0.14), a, m.r(0.08, 0.18), mix("grass2", "grass", m.r(0, 1)))
    paint(m, lambda p, c: mix(mix("#3c494f", c, ease(0.0, 0.18, p.y)), mix("grass", "stone2", 0.5), 0.5 * ease(0.18, 0.4, p.y)))
    return m


# ---------------------------------------------------------------- the scarecrows. Their front is +z, like the one that follows you
def cross(m, tilt=0.0, tall=2.05, arms=0.95):
    m.log((0, -0.25, 0), (0.02, tall, 0), 0.075, DARKWOOD, r1=0.055, sides=6, bevel=0.015, cut="wood2")
    m.push((0, 1.62, 0.0), (0, 0, tilt))
    m.log((-arms, 0, 0.0), (arms, 0.02, 0.0), 0.06, DARKWOOD, r1=0.05, sides=6, bevel=0.012, cut="wood2")
    for s in (-1, 1):  # somebody has tied the two sticks together
        m.box((0, 0, 0), (0.05, 0.24, 0.17), STRAW, rot=(0, 0, s * 42), bevel=0.01)
    m.pop()
    for i, (x, z) in enumerate(((0.16, 0.06), (-0.13, 0.12), (0.02, -0.17))):
        m.rock((x, 0.05, z), (0.24, 0.2, 0.22), "stone", points=9, bevel=0.02)


def sleeve(m, s, tilt, color, long=0.80, wide=0.13, hand=True, hem=None):
    m.push((0, 1.62, 0), (0, 0, tilt))
    robe(m, [((s * 0.12, -0.01, 0), wide * 1.15, wide), ((s * 0.42, -0.04, 0), wide * 1.1, wide * 0.95), ((s * long, -0.07, 0), wide * 1.25, wide)], hem or color, sides=7, tear=0.09)
    if hand:
        spikes(m, (s * (long - 0.05), -0.02, 0), (s, -0.25, 0), 6, 0.32, STRAW, spread=0.35)
    m.pop()


def sack_head(m, at, size, color=SACK, tilt=(0, 0, 0), eyes=True, mouth=5):
    """A stuffed sack, tied at the neck. Two buttons, a mouth of thread."""
    m.push(at, tilt)
    m.ball((0, 0, 0), (size, size * 1.10, size * 0.95), color, detail=2, lumps=0.22, smooth=False, shape=lambda p: (p.x * (1 - 0.18 * max(0, -p.y)), p.y, p.z * (1 - 0.18 * max(0, -p.y))))
    m.lathe((0, -size * 1.28, 0), [(size * 0.78, -0.03), (size * 0.42, 0.10), (size * 0.62, 0.18)], color, sides=7, wobble=0.10)
    m.lathe((0, -size * 1.12, 0), [(size * 0.52, -0.02), (size * 0.52, 0.035)], STRAW, sides=7)
    if eyes:
        for s in (-1, 1):
            hit = m.skin((s * size * 0.42, size * 0.12, 1), (0, 0, -1))
            if hit:
                m.lathe(hit[0], [(size * 0.20, -0.02), (size * 0.20, 0.02)], NIGHT, sides=7, rot=(90 + s * 4, 0, 0))
    for i in range(mouth):
        x = (i - (mouth - 1) / 2) * size * 0.24
        hit = m.skin((x, -size * 0.36 + 0.012 * (i % 2), 1), (0, 0, -1))
        if hit:
            m.box(hit[0], (0.02, 0.075, 0.03), NIGHT, bevel=0, rot=(0, 0, m.r(-14, 14)), crooked=0.004)
    m.pop()


def felt_hat(m, at, brim, crown, tall, color, tilt, bent=0.05, band=None):
    m.push(at, tilt)
    m.lathe((0, 0, 0), [(brim * 0.98, -0.015), (brim, 0.02), (crown * 1.02, 0.055)], color, sides=11, wobble=0.09, bevel=0.012)
    m.lathe((bent, 0.03, 0), [(crown * 1.05, 0.0), (crown * 0.94, tall * 0.7), (crown * 0.72, tall), (crown * 0.3, tall * 0.94)], color, sides=9, wobble=0.05, bevel=0.015)
    if band:
        m.lathe((bent * 0.6, 0.04, 0), [(crown * 1.10, 0.0), (crown * 1.08, 0.07)], band, sides=9)
    m.pop()


def Scarecrow_1():
    """The farmer: a long coat with three buttons and the biggest hat of the village."""
    m = Model("Scarecrow_1", 101)
    coat = NIGHT
    cross(m, 3)
    robe(m, [((0, 1.80, 0), 0.10, 0.09), ((0, 1.68, 0), 0.25, 0.15), ((0, 1.25, 0.01), 0.24, 0.17), ((0.01, 0.80, 0.02), 0.31, 0.22), ((0.03, 0.40, 0.03), 0.38, 0.27)], coat, tear=0.20)
    sleeve(m, -1, 3, coat), sleeve(m, 1, 3, coat, long=0.70)
    m.box((0.0, 1.12, 0.185), (0.05, 1.05, 0.03), mix(coat, "wood2", 0.5), rot=(-3, 0, 1), bevel=0)
    for y in (1.50, 1.27, 1.04):
        m.lathe((0.05, y, 0.20 - (y - 1.0) * 0.02), [(0.036, -0.012), (0.036, 0.016)], "metal", sides=6, rot=(90, 0, 0))
    patch(m, (-0.17, 0.78, 0.235), (0.17, 0.20), "plum", rot=(-8, -24, 7))
    sack_head(m, (0.0, 2.06, 0.02), 0.19, tilt=(4, -6, 7))
    felt_hat(m, (0.0, 2.20, 0.0), 0.44, 0.20, 0.30, mix(coat, "wood2", 0.35), (-6, 0, 9), band="plum")
    spikes(m, (0.02, 1.86, 0.10), (0.1, -0.5, 1), 5, 0.20, STRAW, spread=0.7)
    m.occlude(reach=0.5, ground=0.0)
    return m


def Scarecrow_2():
    """The cook: a pot on the head, an apron, and a ladle in one hand."""
    m = Model("Scarecrow_2", 102)
    coat = mix(NIGHT, "tree2", 0.22)
    cross(m, -4, tall=1.95)
    robe(m, [((0, 1.80, 0), 0.10, 0.09), ((0, 1.66, 0), 0.27, 0.17), ((0, 1.22, 0.0), 0.29, 0.20), ((-0.02, 0.62, 0.0), 0.36, 0.26)], coat, tear=0.13)
    sleeve(m, -1, -4, coat, long=0.62), sleeve(m, 1, -4, coat, long=0.66, hand=False)
    m.sheet(lambda u, v: (-0.21 + 0.42 * u + 0.05 * (u - 0.5) * v, 1.46 - 0.78 * v - (0.06 if 0.3 < u < 0.7 else 0) * v, 0.20 + 0.09 * v + 0.03 * math.sin(u * 9)), 5, 2, mix("hay", "wall2", 0.5), thick=0.03, vary=0.02)
    m.box((0, 1.47, 0.17), (0.50, 0.05, 0.06), "plum", bevel=0.01)
    patch(m, (0.08, 0.93, 0.29), (0.15, 0.14), "plum", rot=(-7, 6, -9))
    # the ladle
    m.push((0.83, 1.55, 0.0), (0, 0, -16))
    m.log((0, 0.05, 0), (0.02, -0.52, 0.02), 0.026, "wood2", sides=5, bevel=0)
    m.lathe((0.02, -0.62, 0.02), [(0.05, 0.0), (0.11, 0.05), (0.12, 0.11), (0.09, 0.10), (0.04, 0.05)], "metal", sides=8)
    m.pop()
    sack_head(m, (0.0, 2.00, 0.02), 0.19, tilt=(0, 8, -5), mouth=4)
    m.push((0.0, 2.10, 0.0), (-10, 12, -8))
    m.lathe((0, 0, 0), [(0.255, 0.0), (0.245, 0.05), (0.225, 0.06), (0.215, 0.27), (0.17, 0.31), (0.05, 0.315)], "metal", sides=11, wobble=0.02, bevel=0.012)
    for s in (-1, 1):
        m.log((s * 0.21, 0.20, 0), (s * 0.31, 0.17, 0), 0.026, mix("metal", "shadow", 0.35), sides=5, bevel=0).log((s * 0.31, 0.17, 0), (s * 0.22, 0.12, 0), 0.026, mix("metal", "shadow", 0.35), sides=5, bevel=0)
    m.ball((0.10, 0.20, 0.20), (0.05, 0.05, 0.012), mix("metal", "shadow", 0.4), detail=1, smooth=False)  # a dent
    m.pop()
    m.occlude(reach=0.5, ground=0.0)
    return m


def Scarecrow_3():
    """The grandmother: a head scarf, a wide skirt, and an empty basket. A crow sleeps on her arm."""
    m = Model("Scarecrow_3", 103)
    coat, scarf = mix(NIGHT, "plum", 0.35), mix("plum", NIGHT, 0.25)
    cross(m, 2, tall=1.9)
    robe(m, [((0, 1.76, 0), 0.10, 0.09), ((0, 1.62, 0), 0.23, 0.15), ((0, 1.20, 0), 0.20, 0.16), ((0, 0.95, 0), 0.32, 0.25), ((0, 0.34, 0), 0.45, 0.36)], coat, sides=11, tear=0.10, crease=0.09)
    sleeve(m, -1, 2, coat, long=0.66), sleeve(m, 1, 2, coat, long=0.72)
    robe(m, [((0, 1.84, 0), 0.09, 0.09), ((0, 1.70, 0), 0.27, 0.19), ((0, 1.42, 0.02), 0.33, 0.24)], scarf, sides=8, tear=0.14, crease=0.10)
    sack_head(m, (0, 1.99, 0.045), 0.18, tilt=(8, 0, -3), mouth=5)
    m.ball((0, 2.035, -0.015), (0.225, 0.225, 0.205), scarf, detail=2, smooth=False, lumps=0.12, tone=lambda p, n: None, shape=lambda p: (p.x, p.y, p.z if p.z < 0.45 else 0.45))
    spikes(m, (0, 1.80, 0.13), (0, -0.7, 0.7), 2, 0.22, scarf, spread=0.5, thick=0.05)
    # the basket hangs from her elbow
    for z in (-0.05, 0.05):
        m.log((-0.50, 1.60, z), (-0.50, 1.24, z * 2.4), 0.016, STRAW, sides=4, bevel=0)
    m.lathe((-0.50, 0.99, 0), [(0.12, 0.0), (0.17, 0.10), (0.19, 0.22), (0.205, 0.26), (0.15, 0.24), (0.08, 0.10)], STRAW, sides=9, wobble=0.05, bevel=0.01, tone=lambda p, n: mix(STRAW, "shadow", 0.6) if n.y > 0.6 and p.y < 1.24 else None)
    crow(m, (0.52, 1.70, 0.0), 78)
    m.occlude(reach=0.5, ground=0.0)
    return m


def crow(m, at, yaw):
    """Asleep: the beak lies in the feathers."""
    c = mix("follower", "tree2", 0.12)
    m.push(at, (0, yaw, 0))
    m.ball((0, 0.13, 0), (0.095, 0.12, 0.16), c, detail=2, smooth=False, rot=(-22, 0, 0), shape=lambda p: (p.x * (1 + 0.2 * p.z), p.y, p.z))
    m.ball((0, 0.25, 0.09), (0.075, 0.075, 0.082), c, detail=1, smooth=False)
    m.log((0, 0.235, 0.15), (0, 0.17, 0.225), 0.028, "wood2", r1=0.006, sides=4, bevel=0)
    m.box((0, 0.045, -0.20), (0.10, 0.03, 0.20), c, rot=(-24, 0, 0), bevel=0.008)
    m.pop()


def Scarecrow_4():
    """The broken one: the storm took an arm and nearly the head."""
    m = Model("Scarecrow_4", 104)
    coat = mix(NIGHT, "wood2", 0.18)
    m.push((0, 0, 0), (3, 0, 6))
    cross(m, 9, tall=2.2, arms=0.55)
    robe(m, [((0, 1.82, 0), 0.09, 0.09), ((0, 1.66, 0), 0.24, 0.15), ((0, 1.25, 0.01), 0.22, 0.16), ((0.03, 0.72, 0.03), 0.29, 0.21)], coat, tear=0.30)
    sleeve(m, -1, 9, coat, long=0.60, hand=False)
    m.log((0.42, 1.68, 0), (0.55, 1.72, 0.02), 0.045, "wood2", r1=0.01, sides=5, bevel=0)
    # the broken arm hangs on its rope, the sleeve is still on it
    m.push((0.42, 1.58, 0.05), (0, 0, 97))
    m.log((-0.02, 0, 0), (-0.72, 0.0, 0.0), 0.05, DARKWOOD, sides=6, bevel=0.01, cut="wood2")
    robe(m, [((-0.05, 0, 0), 0.12, 0.11), ((-0.30, 0.0, 0), 0.12, 0.11), ((-0.58, 0.0, 0), 0.15, 0.13)], coat, sides=7, tear=0.12)
    m.pop()
    m.log((0.36, 1.70, 0.03), (0.42, 1.55, 0.05), 0.016, STRAW, sides=4, bevel=0)
    # the head looks at its own feet
    m.log((0.0, 2.12, 0.02), (0.05, 1.98, 0.17), 0.018, STRAW, sides=4, bevel=0)
    sack_head(m, (0.07, 1.74, 0.27), 0.18, tilt=(58, 10, -16), mouth=3)
    felt_hat(m, (0.0, 2.14, 0.0), 0.33, 0.16, 0.20, mix(coat, "wood2", 0.4), (12, 0, -13), band=None)
    spikes(m, (0.0, 1.78, 0.02), (0, 1, 0.3), 6, 0.22, STRAW, spread=0.6)
    m.pop()
    m.occlude(reach=0.5, ground=0.0)
    return m


def Scarecrow_5():
    """The musician: a high hat, tails, and a long scarf that only the wind still ties."""
    m = Model("Scarecrow_5", 105)
    coat = mix(NIGHT, "roof", 0.30)
    cross(m, -2, tall=2.1)
    robe(m, [((0, 1.84, 0), 0.10, 0.09), ((0, 1.70, 0), 0.26, 0.15), ((0, 1.30, 0), 0.20, 0.15), ((0, 1.02, -0.02), 0.27, 0.21)], coat, tear=0.08)
    for s in (-1, 1):  # the tails of the coat
        robe(m, [((s * 0.10, 1.12, -0.10), 0.13, 0.05), ((s * 0.13, 0.80, -0.14), 0.14, 0.05), ((s * 0.17, 0.44, -0.18), 0.10, 0.035)], coat, sides=6, tear=0.10, deep=0.2)
    sleeve(m, -1, -2, coat, long=0.86, wide=0.10), sleeve(m, 1, -2, coat, long=0.80, wide=0.10)
    sack_head(m, (0.0, 2.09, 0.01), 0.18, tilt=(-5, 14, 4), mouth=6)
    m.push((0.01, 2.25, 0.0), (-5, 0, -11))
    m.lathe((0, 0, 0), [(0.29, -0.012), (0.30, 0.015), (0.17, 0.04), (0.15, 0.30), (0.175, 0.44), (0.05, 0.43)], mix(coat, "wood2", 0.25), sides=10, wobble=0.04, bevel=0.012)
    m.lathe((0, 0.03, 0), [(0.178, 0.0), (0.172, 0.07)], "plum", sides=10)
    m.pop()
    # the scarf
    red = mix("plum", "wall2", 0.22)
    m.lathe((0, 1.80, 0), [(0.15, -0.05), (0.19, 0.0), (0.15, 0.06)], red, sides=9, wobble=0.08)
    m.sheet(lambda u, v: (-0.10 - 0.62 * u, 1.80 - 0.42 * u - 0.10 * math.sin(u * 7) - 0.15 * v, 0.17 + 0.05 * math.sin(u * 9 + 1)), 6, 1, red, thick=0.035, vary=0.02)
    m.occlude(reach=0.5, ground=0.0)
    return m


def Scarecrow_6():
    """Number six. It has a pole behind it, but it does not need one: it stands on its own two feet."""
    m = Model("Scarecrow_6", 106)
    fur, worn = "#3f484c", "#4c555a"
    ragged = lambda p, n: worn if (math.sin(p.y * 8 + p.x * 13) + math.sin(p.z * 15 + p.y * 5)) > 1.1 else None
    m.push((0, 0, -0.19), (-2, 0, 1))
    m.log((0, -0.25, 0), (0.0, 1.98, 0), 0.07, DARKWOOD, r1=0.055, sides=6, bevel=0.015, cut="wood2")
    m.log((-0.92, 1.60, 0), (0.92, 1.64, 0), 0.06, DARKWOOD, r1=0.05, sides=6, bevel=0.012, cut="wood2")
    m.pop()
    coat = mix(NIGHT, fur, 0.25)
    robe(m, [((0, 1.76, 0.02), 0.13, 0.12), ((0, 1.62, 0.02), 0.27, 0.18), ((0, 1.20, 0.03), 0.27, 0.21), ((0, 0.72, 0.03), 0.33, 0.25)], coat, tear=0.22, sides=10)
    for s in (-1, 1):
        # legs and feet, where the others have only a stick
        m.ball((s * 0.125, 0.40, 0.02), (0.085, 0.44, 0.09), fur, detail=2, vary=0, smooth=False, tone=ragged, lumps=0.1)
        m.ball((s * 0.135, 0.065, 0.09), (0.11, 0.07, 0.175), fur, detail=2, vary=0, smooth=False)
        # the arms lie on the wood, no straw comes out of them
        m.push((s * 0.22, 1.60, -0.01), (0, 0, -s * 5))
        m.ball((s * 0.30, 0.0, 0), (0.36, 0.085, 0.085), fur, detail=2, vary=0, smooth=False, tone=ragged, lumps=0.1)
        m.ball((s * 0.66, -0.05, 0.03), (0.10, 0.085, 0.09), fur, detail=2, vary=0, smooth=False)
        m.pop()
        robe(m, [((s * 0.18, 1.62, 0.01), 0.15, 0.14), ((s * 0.36, 1.585, 0.01), 0.14, 0.13), ((s * 0.52, 1.55, 0.01), 0.165, 0.145)], coat, sides=7, tear=0.08)
    head = (0.0, 1.985, 0.06)
    m.push(head, (6, 0, 8))
    m.ball((0, 0, 0), (0.225, 0.235, 0.205), fur, detail=2, vary=0, smooth=False, tone=ragged, lumps=0.1)
    # no buttons: two holes, and a mouth that is too wide
    for s in (-1, 1):
        hit = m.skin((s * 0.092, 0.035, 1), (0, 0, -1))
        m.ball(hit[0], (0.040, 0.046, 0.014), "#191f22", detail=1, vary=0)
    for i in range(9):
        x = (i - 4) * 0.037
        hit = m.skin((x, -0.105 + 0.0028 * (i - 4) ** 2, 1), (0, 0, -1))
        if hit:
            m.box(hit[0], (0.013, 0.062, 0.026), "#868f93", bevel=0, crooked=0.003, rot=(0, 0, m.r(-9, 9)))
    # long ears come out from under the hat and hang far too low
    for s, long, lean in ((-1, 1.12, 8), (1, 0.84, 12)):
        m.push((s * 0.175, 0.13, 0.10), (-7, s * 78, 0)).push((0, 0, 0), (0, 0, s * lean))
        m.ball((s * 0.03, -long / 2 + 0.05, 0), (0.05, long / 2, 0.135), fur, detail=2, vary=0, smooth=False, tone=lambda p, n: "#5c3639" if n.z > 0.75 else ragged(p, n), shape=lambda p: (p.x + 0.9 * s * math.sin((1 - p.y) / 2 * math.pi), p.y, p.z * (0.45 + 0.75 * (1 - p.y) / 2)))
        m.pop().pop()
    felt_hat(m, (0, 0.13, -0.01), 0.36, 0.19, 0.24, mix(NIGHT, "wood2", 0.3), (-3, 0, 5), band=None)
    m.pop()
    m.occlude(reach=0.5, ground=0.0)
    return m


def Empty_Stake():
    """Somebody undressed a scarecrow. The ropes are untied and not cut, coat and hat are gone, only the head lies on the ground.
    Number six wears a coat and a hat. The straw goes to -x."""
    m = Model("Empty_Stake", 131)
    cross(m, 9, tall=2.0, arms=0.9)
    for s, long in ((-1, 0.62), (1, 0.36)):
        m.lathe((s * 0.52, 1.52 - s * 0.08, 0.0), [(0.075, -0.05), (0.09, 0.0), (0.075, 0.05)], "hay", sides=7, rot=(0, 0, 90))
        m.log((s * 0.52, 1.46 - s * 0.08, 0.05), (s * 0.56, 1.46 - s * 0.08 - long, 0.10), 0.022, "hay", r1=0.012, sides=4, bevel=0)
    m.rock((0.02, 0.05, 0.04), (0.62, 0.20, 0.54), "ground2", flat=0.4)
    sack_head(m, (0.62, 0.17, 0.52), 0.19, tilt=(-62, 24, 18))
    for x, z, k in ((-0.35, 0.30, 5), (-0.80, 0.10, 4), (-1.30, 0.42, 4), (-1.95, 0.20, 3), (-2.70, 0.46, 3)):
        spikes(m, (x, 0.02, z), (-1, 0.16, 0.2), k, 0.30, STRAW, spread=0.9)
    m.occlude(reach=0.5, ground=0.0)
    return m


VIEWS["Empty_Stake"] = [(20, 14)]


def Straw():
    """Fell out of somebody who was carried away."""
    m = Model("Straw", 132)
    for x, z, k, a in ((0.0, 0.0, 6, 0.4), (0.22, -0.16, 4, 2.1), (-0.26, 0.12, 4, 4.4)):
        spikes(m, (x, 0.015, z), (math.cos(a), 0.12, math.sin(a)), k, 0.30, STRAW, spread=0.9)
    return m


VIEWS["Straw"] = [(20, 30)]


# ---------------------------------------------------------------- shapes for bigger things
def loft(m, rings, color, sides=8, wobble=0.06, spin=0.0, rough=0.02, **more):
    """A body through rings of (x, y, z, rx, rz) from the foot to the top. Every side keeps its own flat face."""
    own = [1 + m.r(-wobble, wobble) for _ in range(sides)]
    verts, faces = [], []
    for x, y, z, rx, rz in rings:
        for k in range(sides):
            a = math.radians(spin) + k * 2 * math.pi / sides
            w = own[k] * (1 + m.r(-rough, rough))
            verts.append((x + math.cos(a) * rx * w, y + m.r(-rough, rough) * rx * 0.4, z + math.sin(a) * rz * w))
    for i in range(len(rings) - 1):
        for k in range(sides):
            n = (k + 1) % sides
            faces.append((i * sides + k, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + k))
    faces += [tuple(range(sides)), tuple(range((len(rings) - 1) * sides, len(rings) * sides))]
    m._round_wood(color, more)  # a loft in a wood color is a trunk
    return m.add(verts, faces, color, **more)


def canopy(m, at, rx, rz, tall, color, lobes=7, tilt=(0, 0, 0), tear=0.22):
    """One roof of leaves with a hem of points, painted light like the skirts of the pines in the key picture."""
    m.push(at, tilt)
    k = lobes * 2
    ring = robe(m, [((0, tall, 0), rx * 0.20, rz * 0.20), ((0.03, tall * 0.72, 0), rx * 0.62, rz * 0.62), ((0, tall * 0.36, 0), rx * 0.90, rz * 0.90), ((0, 0, 0), rx, rz)],
                color, sides=k, tear=tear * tall, crease=0.07, inner=mix("tree2", "shadow", 0.55), deep=0.55, facevary=0.02, smooth=True)  # soft like a cushion of leaves: flat faces read as plates of cardboard
    low = [Vector(p) for p in ring[k:]]
    up = [p.lerp(Vector(q), 0.20) for p, q in zip(low, ring[:k])]
    grow = lambda p, f: tuple(Vector((p.x * f, p.y, p.z * f)))
    v = [grow(p, 1.012) for p in low] + [grow(p, 1.012) for p in up] + [grow(p, 0.97) for p in low]
    m.add(v, [(i, (i + 1) % k, k + (i + 1) % k, k + i) for i in range(k)] + [(i, (i + 1) % k, 2 * k + (i + 1) % k, 2 * k + i) for i in range(k)] + [(k + i, k + (i + 1) % k, 2 * k + (i + 1) % k, 2 * k + i) for i in range(k)], mix(color, "grass", 0.55), vary=0.02)
    m.pop()


def wheel(m, at, radius, rot, color="wood2", spokes=6, wide=0.13, gone=()):
    """A wheel around the x axis. gone: pieces of the rim that broke out."""
    m.push(at, rot)
    n = 12
    for i in range(n):
        if i in gone:
            continue
        a0, a1 = i * 2 * math.pi / n, (i + 0.96) * 2 * math.pi / n
        v = [(s * wide / 2, math.cos(a) * r, math.sin(a) * r) for a in (a0, a1) for r in (radius * 0.80, radius) for s in (-1, 1)]
        m.add(v, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], color, bevel=0.02, vary=0.08)
    for i in range(spokes // 2):
        a = i * 2 * math.pi / spokes + 0.2
        d = Vector((0, math.cos(a), math.sin(a))) * radius * 0.84
        m.log(-d, d, 0.038, DARKWOOD, sides=5, bevel=0)
    m.log((-wide * 0.9, 0, 0), (wide * 0.9, 0, 0), radius * 0.2, DARKWOOD, sides=7, bevel=0.015)
    m.pop()


def tuft(m, x, y, z, size=0.3, count=4):
    """Grass that stands still, on stones and in cracks."""
    for i in range(count):
        a = i * 137.5 + m.r(0, 60)
        blade(m, x + m.r(-0.08, 0.08), z + m.r(-0.08, 0.08), y + size * m.r(0.6, 1.1), size * 0.34, a, size * m.r(0.2, 0.5), mix("grass2", "grass", m.r(0.2, 1)), low=y - 0.04)


# ---------------------------------------------------------------- the tree with the swing
def Swing_Tree():
    """The only tree. Old, leaning, and somebody measured a child on it: the marks climb up the trunk."""
    m = Model("Swing_Tree", 31)
    bark = mix("wood", "wood2", 0.55)
    loft(m, [(0, -0.4, 0, 0.98, 0.98), (0, 0.05, 0, 0.86, 0.84), (0.02, 0.7, 0, 0.63, 0.62), (-0.05, 2.0, 0.02, 0.58, 0.58), (0.02, 3.2, 0.0, 0.57, 0.56), (0.10, 4.3, 0.0, 0.60, 0.58), (0.10, 5.0, 0, 0.44, 0.44)], bark, sides=9, wobble=0.07, bevel=0.05, light=0.13, vary=0.02)
    for a, long, fat in ((25, 1.55, 0.27), (118, 1.25, 0.22), (200, 1.7, 0.28), (290, 1.3, 0.24)):
        d = Vector((math.sin(math.radians(a)), 0, math.cos(math.radians(a))))
        m.log(d * 0.45 + Vector((0, 0.42, 0)), d * long + Vector((0, -0.12, 0)), fat, bark, r1=0.09, sides=6, bevel=0.03, light=0.13)
    m.log((0.15, 3.55, 0), (1.55, 4.15, 0.02), 0.27, bark, r1=0.21, sides=7, bevel=0.03, light=0.13)
    m.log((1.45, 4.12, 0.02), (3.35, 4.42, 0.0), 0.21, bark, r1=0.11, sides=7, bevel=0.03, light=0.13)
    m.log((-0.1, 3.9, 0), (-1.7, 5.6, -0.3), 0.26, bark, r1=0.12, sides=7, bevel=0.03, light=0.13)
    m.log((0.05, 4.2, 0.1), (0.3, 5.4, 1.5), 0.22, bark, r1=0.11, sides=6, bevel=0.03, light=0.13)
    m.log((0.1, 4.6, 0), (0.1, 6.4, 0), 0.36, bark, r1=0.16, sides=7, bevel=0.03, light=0.13)
    # a branch the storm took: only the pale stump is left
    m.log((-0.35, 2.75, -0.2), (-0.98, 3.12, -0.42), 0.17, bark, r1=0.14, sides=7, bevel=0.02, cut="hay", light=0.13)
    # marks of a growing child. The last one is much too high
    for y, w in ((0.52, 0.20), (0.66, 0.22), (0.79, 0.20), (0.90, 0.24), (2.18, 0.34)):
        hit = m.skin((0.0, y, -3), (0, 0, 1))
        m.box((0.0, y, hit[0][2]), (w, 0.035, 0.05), "hay", bevel=0, rot=(0, 0, m.r(-4, 4)), crooked=0.006)
    leaf, dark = mix("tree", "grass2", 0.25), mix("tree2", "tree", 0.45)
    canopy(m, (-2.75, 4.75, -0.4), 1.95, 1.75, 1.35, dark, lobes=7, tilt=(4, 10, 12))
    canopy(m, (0.45, 4.75, 2.1), 1.85, 1.6, 1.25, dark, lobes=7, tilt=(14, 40, 0))
    canopy(m, (3.05, 4.85, 0.3), 1.80, 1.70, 1.30, leaf, lobes=7, tilt=(-2, 70, -12))
    canopy(m, (0.1, 4.95, -1.75), 1.95, 1.5, 1.25, leaf, lobes=7, tilt=(-13, 15, 2))
    canopy(m, (-1.55, 5.75, 0.3), 2.25, 2.05, 1.55, leaf, lobes=8, tilt=(4, 25, 9))
    canopy(m, (1.55, 5.85, -0.1), 2.20, 2.05, 1.60, dark, lobes=8, tilt=(-3, 55, -8))
    canopy(m, (-0.25, 6.75, 0.0), 1.95, 1.75, 1.35, leaf, lobes=7, tilt=(-4, 60, 5))
    # the swing
    m.part("Swing", (2.5, 4.15, 0))
    rope = mix("hay", "wood2", 0.35)
    for k in (-1, 1):
        x = 2.5 + k * 0.32
        m.log((x, 0.72, 0), (x, 4.22, 0), 0.032, rope, sides=5, bevel=0, vary=0.02)
        m.lathe((x, 4.28 + k * 0.035, 0), [(0.23 - k * 0.02, -0.05), (0.25 - k * 0.02, 0.0), (0.23 - k * 0.02, 0.05)], rope, sides=8, rot=(0, 0, 90))
        m.ball((x, 0.60, 0), (0.06, 0.06, 0.06), rope, detail=1, smooth=False)
    m.box((2.5, 0.66, 0), (0.92, 0.09, 0.36), "wood2", bevel=0.025, crooked=0.015, rot=(0, 0, -2))
    m.split(1.6)
    m.occlude(reach=1.2, rays=20, ground=0.0)
    return m


VIEWS["Swing_Tree"] = [(25, 8), (205, 10)]


# ---------------------------------------------------------------- the pond
def Pond():
    """Nobody has cleaned it for years: reeds, leaves, a short jetty, and a toy boat that waits."""
    m = Model("Pond", 41)
    # the rim: big stones in groups, small ones between them, two gaps where animals drank
    a = 0.22
    while a < 6.05:
        gap = 1.85 < a < 2.2 or 4.25 < a < 4.62
        w = m.r(0.45, 0.95) if m.rnd.random() < 0.6 else m.r(0.26, 0.42)
        if not gap:
            r = 3.72 + m.r(-0.10, 0.14)
            m.rock((math.cos(a) * r, 0.05 + w * 0.08, math.sin(a) * r), (w, 0.30 + w * 0.22, w * 0.75), "stone" if m.rnd.random() < 0.7 else "stone2", rot=(0, -math.degrees(a) + 90 + m.r(-20, 20), 0), points=11, square=0.55, flat=0.5)
        a += w / 3.7 + m.r(0.00, 0.05)
    for a in (0.55, 1.2, 2.05, 2.9, 3.6, 4.45, 5.6):
        tuft(m, math.cos(a) * 4.02, 0, math.sin(a) * 4.02, size=0.34, count=5)
    leaf = mix("grass2", "tree", 0.35)
    for x, z, r, turn_ in ((1.35, 1.0, 0.40, 20), (1.95, 0.35, 0.28, 140), (-1.15, -1.0, 0.44, 75), (-0.55, -1.45, 0.30, 200), (0.45, 1.85, 0.36, 300)):
        n = 9
        v = [(0, 0, 0)] + [(math.cos(math.radians(turn_ + 18 + k * 324 / (n - 1))) * r, m.r(0, 0.02), math.sin(math.radians(turn_ + 18 + k * 324 / (n - 1))) * r) for k in range(n)]
        v = [(x + p[0], 0.075 + p[1], z + p[2]) for p in v]
        low = [(p[0], p[1] - 0.03, p[2]) for p in v]
        k = len(v)
        m.add(v + low, [tuple(range(k)), tuple(range(k, 2 * k))] + [(i, (i + 1) % k, k + (i + 1) % k, k + i) for i in range(k)], leaf, vary=0.08)
    for i in range(6):  # one flower
        m.ball((-1.02 + math.cos(i * 1.05) * 0.09, 0.15, -1.06 + math.sin(i * 1.05) * 0.09), (0.035, 0.10, 0.06), "crystal", detail=1, smooth=False, rot=(0, -i * 60, -32))
    # the jetty: block of 1.2 x 1 m, 24 cm high
    for i in range(4):
        m.box((3.30 + m.r(-0.03, 0.03), 0.19, -0.88 + i * 0.255), (1.24 + m.r(-0.05, 0.08), 0.10, 0.225), "wood2", bevel=0.02, crooked=0.014, vary=0.12, rot=(0, m.r(-2, 2), 0))
    for x, z, up in ((2.76, -1.03, 0.62), (2.76, 0.06, 0.30), (3.84, -1.02, 0.24), (3.84, 0.05, 0.24)):
        m.log((x, -0.3, z), (x + m.r(-0.03, 0.03), up, z), 0.075, DARKWOOD, sides=6, bevel=0.015, cut="wood2")
    m.lathe((2.76, 0.46, -1.03), [(0.085, -0.05), (0.105, 0.0), (0.085, 0.05)], STRAW, sides=7)
    # the boat hangs on that rope
    m.log((2.72, 0.45, -0.98), (2.42, 0.16, -0.72), 0.014, STRAW, sides=4, bevel=0).log((2.42, 0.16, -0.72), (2.10, 0.13, -0.62), 0.014, STRAW, sides=4, bevel=0)
    m.push((1.80, 0.08, -0.55), (4, 62, 7), 0.9)
    m.hull([(-0.12, 0.10, -0.2), (0.12, 0.10, -0.2), (-0.12, 0.10, 0.15), (0.12, 0.10, 0.15), (0, 0.13, 0.38), (-0.06, -0.05, -0.16), (0.06, -0.05, -0.16), (0, -0.05, 0.22)], "plum", bevel=0.015, light=0.3)
    m.log((0, 0.08, 0.03), (0.02, 0.52, 0.02), 0.014, "wood2", sides=4, bevel=0)
    m.add([(0.02, 0.18, 0.05), (0.02, 0.50, 0.04), (0.05, 0.20, 0.33), (0.045, 0.18, 0.05), (0.045, 0.50, 0.04), (0.075, 0.20, 0.33)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], "hay", vary=0)
    m.pop()
    # reeds in groups, with brown heads
    m.part("Reeds_wind")
    for cx, cz, count in ((-2.55, 2.1, 11), (-3.2, 1.0, 6), (-0.6, -3.15, 7)):
        for i in range(count):
            a, r = i * 2.4, 0.13 * math.sqrt(i)
            x, z, tall = cx + math.cos(a) * r * 1.5, cz + math.sin(a) * r, m.r(0.95, 1.55)
            blade(m, x, z, tall, m.r(0.11, 0.16), math.degrees(a) + 90, m.r(0.1, 0.35), mix("tree", "grass", m.r(0.2, 0.7)), rows=1, low=0)
            if i % 4 == 0:
                top = (x + m.r(-0.1, 0.1), tall + 0.25, z + m.r(-0.1, 0.1))
                m.log((x, 0, z), top, 0.018, "grass2", sides=3, bevel=0)
                m.log((top[0], top[1] - 0.30, top[2]), top, 0.052, mix("rust", "wood2", 0.5), sides=6, bevel=0.012)
    m.occlude(reach=0.6, rays=20, ground=0.0)
    return m


VIEWS["Pond"] = [(30, 28), (-60, 20)]


# ---------------------------------------------------------------- farm things on the lower steps
def Hay_Ball():
    """The roll that somebody pushed down here and never came back for. 2.4 m on every side, it has sunk a little."""
    m = Model("Hay_Ball", 51)
    straw, dark = mix("hay", "cloth", 0.30), mix("hay", "rust", 0.45)  # straw yellow, so the roll is the warm thing on the last terrace
    n, half = 16, 1.17
    def rim(k, grow=1.0):
        a = k * 2 * math.pi / n + 0.2
        c, s = math.cos(a), math.sin(a)
        p = 3.4 if s > 0 else 5.0
        r = (abs(c) ** p + abs(s) ** p) ** (-1 / p) * 1.20
        return (max(0.0, 1.20 + s * r * grow - (0.03 if s > 0 else 0)), c * r * grow)
    verts, faces = [], []
    rows = [(-half, 0.93), (-half + 0.12, 1.0), (-0.4, 1.0), (0.45, 1.005), (half - 0.12, 1.0), (half, 0.93)]
    for x, grow in rows:
        for k in range(n):
            y, z = rim(k, grow * (1 + m.r(-0.018, 0.018)))
            verts.append((x + m.r(-0.02, 0.02), y, z))
    for i in range(len(rows) - 1):
        for k in range(n):
            faces.append((i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k))
    m.add(verts, faces, straw, facevary=0.05, vary=0.0, tone=lambda p, q: dark if m.rnd.random() < 0.18 else None)
    # both ends show how it was rolled up
    for s in (-1, 1):
        for i, (r0, r1) in enumerate(((0.96, 0.78), (0.78, 0.59), (0.59, 0.40), (0.40, 0.20), (0.20, 0.0))):
            v, f = [], []
            for k in range(n):
                for r, x in ((r0, 0.0), (r1, 0.05 if i % 2 else -0.02)):
                    y, z = rim(k, r)
                    v.append((s * (half + x + 0.012), y, z))
            for k in range(n):
                q = (k + 1) % n
                f.append((k * 2, q * 2, q * 2 + 1, k * 2 + 1))
            m.add(v, f, dark if i % 2 else straw, vary=0.03, facevary=0.05)
    for x in (-0.52, 0.55):
        for k in range(n):
            (y0, z0), (y1, z1) = rim(k, 1.012), rim(k + 1, 1.012)
            m.log((x + 0.03 * math.sin(k), y0, z0), (x + 0.03 * math.sin(k + 1), y1, z1), 0.035, "wood2", sides=4, bevel=0, vary=0.04)
    for x, z, w in ((-0.95, -1.18, -1), (0.2, -1.2, -1), (1.1, -0.9, -1), (-1.15, 0.6, 1), (0.7, 1.18, 1)):
        spikes(m, (x, 0.02, z), (m.r(-0.6, 0.6), 0.35, w * 0.8), 5, 0.30, straw, spread=0.6, thick=0.04)
    # nothing on it is straight: tufts stick out everywhere, most of them at both rims
    for i in range(64):
        a = i * 2.399
        y, z = rim(a / (2 * math.pi) * n, 0.985)
        if y < 0.12:
            continue
        x = (1 if i % 2 else -1) * (half - 0.05) if i % 3 else m.r(-0.9, 0.9)
        spikes(m, (x, y, z), ((0.9 if x > 0 else -0.9) if i % 3 else m.r(-0.5, 0.5), (y - 1.2) * 0.8 - 0.30, z * 0.8), 4, m.r(0.22, 0.38), straw if i % 4 else dark, spread=0.6, thick=0.05)
    # his fork still sticks in it
    m.log((0.86, 2.02, -1.10), (1.02, 1.05, -1.42), 0.03, "wood2", sides=5, bevel=0)
    m.occlude(reach=0.8, rays=20, ground=0.0)
    return m


VIEWS["Hay_Ball"] = [(30, 12)]


def Broken_Cart():
    """It lost a wheel, somebody put it aside, and hay grew over the rest. The bed is a block of 2.2 x 0.8 x 1.3 m at 0.9 m."""
    m = Model("Broken_Cart", 61)
    m.box((0, 0.56, 0), (2.18, 0.12, 1.26), DARKWOOD, bevel=0.03)
    for s in (-1, 1):
        m.planks(-1.10, 1.10, 0.52, 1.29, s * 0.62, "wood2", 3, thick=0.07, upright=False)
        for x in (-1.0, 0.0, 1.0):
            m.box((x, 0.90, s * 0.685), (0.11, 0.86, 0.07), DARKWOOD, bevel=0.02, rot=(0, 0, m.r(-3, 3)))
    for x in (-1.09, 1.09):
        m.box((x, 0.90, 0), (0.08, 0.74, 1.22), "wood2", bevel=0.025)
    m.ball((0.0, 1.10, 0.0), (1.02, 0.42, 0.56), STRAW, detail=2, smooth=False, lumps=0.35, facevary=0.06)
    spikes(m, (0.5, 1.42, -0.2), (0.4, 1, -0.4), 6, 0.28, STRAW, spread=0.8)
    spikes(m, (-0.6, 1.36, 0.2), (-0.4, 0.8, 0.3), 5, 0.26, STRAW, spread=0.8)
    m.log((0.3, 0.55, -0.98), (0.3, 0.55, 0.92), 0.075, DARKWOOD, sides=6, bevel=0.015, cut="wood2")
    wheel(m, (0.3, 0.55, 0.80), 0.55, (0, 90, 0))
    # the lost wheel leans at the side, a piece of its rim is gone
    wheel(m, (-0.52, 0.47, -0.86), 0.55, (0, 90, 24), gone=(1, 2))
    m.rock((0.98, 0.20, -0.38), (0.44, 0.44, 0.42), "stone", points=10)
    m.log((-1.05, 0.62, -0.42), (-2.75, 0.24, -0.46), 0.06, "wood2", r1=0.045, sides=6, bevel=0.012, cut="hay")
    m.log((-1.05, 0.62, 0.42), (-1.85, 0.58, 0.47), 0.06, "wood2", r1=0.05, sides=6, bevel=0.012)
    spikes(m, (-1.83, 0.58, 0.47), (-1, 0, 0), 4, 0.20, "hay", spread=0.35, thick=0.03)
    m.occlude(reach=0.7, rays=20, ground=0.0)
    return m


VIEWS["Broken_Cart"] = [(25, 14), (205, 14)]


def hive(name, seed, color, split, lid, twist=0.0):
    """A box for bees, 1 x 1.1 x 0.9 m on four short legs. Every family has painted its own."""
    m = Model(name, seed)
    for x in (-0.40, 0.40):
        for z in (-0.34, 0.34):
            m.log((x * 1.08, -0.15, z * 1.08), (x, 0.44, z), 0.06, DARKWOOD, sides=5, bevel=0.012)
    m.box((0, 0.42, -0.04), (1.04, 0.08, 1.02), DARKWOOD, bevel=0.02)
    y = 0.46
    for i, t in enumerate(split):
        m.push((0, y + t / 2, 0), (0, twist * (i - 0.5) * 2 if i else 0, 0))
        m.box((0, 0, 0), (0.98, t - 0.02, 0.88), color if i % 2 == 0 else mix(color, "wood2", 0.35), bevel=0.035, crooked=0.018, vary=0.05)
        for s in (-1, 1):  # corner boards
            m.box((s * 0.46, 0, -0.44), (0.10, t - 0.05, 0.05), DARKWOOD, bevel=0.012, crooked=0.005)
        if i:
            m.box((0, 0.02, -0.455), (0.26, 0.07, 0.03), "shadow", bevel=0, crooked=0.004)
        m.pop()
        y += t
    m.box((0.02, 0.55, -0.450), (0.42, 0.075, 0.03), "shadow", bevel=0, crooked=0.004)
    m.box((0.02, 0.485, -0.53), (0.60, 0.05, 0.20), "wood2", bevel=0.015, rot=(8, 0, 0))
    lid(m, y)
    m.occlude(reach=0.5, rays=20, ground=0.0)
    return m


def Hive_a():
    def lid(m, y):
        m.box((0, y + 0.05, 0), (1.22, 0.12, 1.14), "roof2", bevel=0.03, crooked=0.02, rot=(5, 0, 2))
        m.rock((0.18, y + 0.20, 0.05), (0.40, 0.26, 0.34), "stone", points=11, flat=0.4)
    return hive("Hive_a", 71, mix("hay", "wall2", 0.4), (0.56, 0.48), lid)


def Hive_b():
    def lid(m, y):  # a little gabled roof, like the houses in the village
        for s in (-1, 1):
            m.box((s * 0.33, y + 0.16, 0), (0.78, 0.08, 1.16), "roof", bevel=0.025, crooked=0.015, rot=(0, 0, -s * 25))
        m.box((0, y + 0.33, 0), (0.16, 0.08, 1.2), "roof2", bevel=0.02)
        m.add([(-0.46, y, -0.42), (0.46, y, -0.42), (0, y + 0.24, -0.42), (-0.46, y, 0.42), (0.46, y, 0.42), (0, y + 0.24, 0.42)], [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], "wood2")
    return hive("Hive_b", 73, mix("wall2", "plum", 0.30), (0.38, 0.34, 0.32), lid)


def Hive_c():
    def lid(m, y):  # the lid has slipped: this one is empty
        m.box((0.16, y + 0.10, 0.08), (1.16, 0.10, 1.10), "roof2", bevel=0.03, crooked=0.02, rot=(-3, 13, -11))
        m.box((-0.30, y - 0.005, 0), (0.34, 0.02, 0.74), "shadow", bevel=0, crooked=0)
        tuft(m, 0.42, y - 0.02, -0.36, 0.22, 3)
    return hive("Hive_c", 79, mix("tree", "wall2", 0.55), (0.60, 0.44), lid, twist=5)


for n in ("Hive_a", "Hive_b", "Hive_c"):
    VIEWS[n] = [(28, 14)]


def Broken_Fence():
    """The last fence. The ground went away under it, and now it hangs over the edge on one rail."""
    m = Model("Broken_Fence", 81)
    m.log((0.25, -0.5, 2.3), (0.05, 0.95, 2.35), 0.085, DARKWOOD, sides=6, bevel=0.02, cut="wood2")
    m.log((0.10, -0.6, 0.75), (-0.42, 0.72, 0.62), 0.085, DARKWOOD, sides=6, bevel=0.02, cut="wood2")
    m.log((-0.55, -1.25, -0.75), (-1.15, 0.02, -0.95), 0.085, DARKWOOD, sides=6, bevel=0.02, cut="wood2")
    m.log((-1.05, -2.30, -2.05), (-1.75, -1.15, -2.25), 0.08, DARKWOOD, sides=6, bevel=0.02, cut="wood2")
    def rail(a, b):
        m.log(a, b, 0.055, "wood2", sides=5, bevel=0.015, cut="hay")
    rail((0.10, 0.70, 2.75), (-0.36, 0.52, 0.55)), rail((0.14, 0.32, 2.6), (-0.24, 0.12, 0.5))
    rail((-0.34, 0.60, 0.85), (-1.12, -0.18, -1.15)), rail((-0.95, -0.42, -0.75), (-1.66, -1.38, -2.45))
    m.occlude(reach=0.4, rays=16)
    return m


VIEWS["Broken_Fence"] = [(60, 14)]


# ---------------------------------------------------------------- walls
CHALK = mix("cloth", "wall", 0.45)


def Warning_Board():
    """The beekeeper wrote no words on it. A stone falls, and below it there is nothing. The front is +z."""
    m = Model("Warning_Board", 133)
    m.log((0, -0.3, -0.04), (0.05, 1.62, -0.02), 0.065, "wood", r1=0.055, sides=6, bevel=0.015, cut="wood2")
    m.push((0.03, 1.24, 0.05), (0, 0, -6))
    m.planks(-0.52, 0.52, -0.33, 0.33, 0.0, "wood2", 2, thick=0.06, gap=0.02, upright=False)
    pale = mix("hay", "cloth", 0.5)
    for x, y, w, h, turned in ((-0.29, 0.06, 0.38, 0.05, 0), (-0.10, -0.10, 0.05, 0.34, 0), (0.17, 0.12, 0.035, 0.12, 0), (0.17, -0.06, 0.035, 0.09, 0)):
        m.box((x, y, 0.036), (w, h, 0.02), pale, rot=(0, 0, turned), bevel=0, crooked=0.006, vary=0)
    m.rock((0.17, -0.20, 0.036), (0.17, 0.15, 0.03), pale, points=9, bevel=0)
    m.pop()
    m.occlude(reach=0.5, ground=0.0)
    return m


VIEWS["Warning_Board"] = [(200, 8)]


def Broken_Wall():
    """What is left of a wall at the gate. Here you wake up. 3.8 x 1.8 x 0.6 m, and somebody has counted nights on it."""
    m = Model("Broken_Wall", 91)
    m.masonry(-1.9, 1.9, -0.1, 1.80, -0.29, 0.29, "stone", row=0.62, bevel=0.06, loose=0.03)
    m.box((0.95, 2.0, 0), (1.10, 0.40, 0.60), "stone2", rot=(0, 7, 3), bevel=0.07, crooked=0.03)
    m.box((-0.15, 1.92, 0.02), (0.78, 0.24, 0.56), "stone", rot=(0, -5, -2), bevel=0.06, crooked=0.03)
    m.rock((-1.35, 1.90, 0.02), (0.55, 0.28, 0.46), "stone", points=11)
    m.rock((2.12, 0.12, -0.18), (0.42, 0.34, 0.40), "stone", points=11)
    m.rock((-2.10, 0.10, 0.16), (0.36, 0.28, 0.34), "stone2", points=11)
    for x, z in ((-1.72, -0.34), (-0.6, -0.36), (1.3, -0.37), (0.4, 0.36), (-1.2, 0.36), (1.95, 0.30)):
        tuft(m, x, 0, z, 0.32, 4)
    tuft(m, -0.72, 1.80, 0.0, 0.26, 4)
    for i in range(7):  # the nights: lines, and one across
        x = 0.35 + i * 0.085
        hit = m.skin((x, 0.95, -2), (0, 0, 1))
        m.box((x, 0.95 + 0.012 * (i % 3), hit[0][2] - 0.002), (0.022, 0.25, 0.016), CHALK, bevel=0, rot=(0, 0, m.r(-7, 7)), crooked=0.003)
    m.box((0.48, 0.95, -0.335), (0.42, 0.022, 0.03), CHALK, bevel=0, rot=(0, 0, 21), crooked=0.003)
    m.occlude(reach=0.6, rays=20, ground=0.0)
    return m


VIEWS["Broken_Wall"] = [(20, 14), (200, 14)]


def terrace(name, seed, hole=None, steps=False, drawing=False):
    """10 m of the old wall that holds a terrace: x 0 to 10, its edge is y = 0, it looks to +z and is 2.1 m high.
    hole: (from, to) where the upper rows have fallen. steps: long stones stick out like stairs, the lower ones are broken."""
    m = Model(name, seed)
    rows = [(-2.12, 0.60), (-1.52, 0.52), (-1.00, 0.46), (-0.54, 0.38)]
    free = lambda x0, x1, i: hole and i > 0 and x1 > hole[0] - i * 0.22 and x0 < hole[1] + i * 0.18
    m.add([(0, -2.15, -0.1), (10, -2.15, -0.1), (10, -0.16, -0.1), (0, -0.16, -0.1), (0, -2.15, 0.012), (10, -2.15, 0.012), (10, -0.16, 0.012), (0, -0.16, 0.012)], [(4, 5, 6, 7), (3, 7, 6, 2)], SOIL, vary=0)
    for i, (y, h) in enumerate(rows):
        x = 0.0
        while x < 9.95:
            w = m.r(0.65, 1.0) if m.rnd.random() < 0.55 else m.r(1.05, 1.6)
            if 10 - x - w < 0.45:
                w = 10 - x
            if not free(x, x + w, i):
                stone_face(m, x + 0.015, x + w - 0.015, y + 0.015, y + h - 0.015, -0.05, 0.09 + m.r(-0.03, 0.05), "stone" if m.rnd.random() < 0.72 else "stone2", soft=0.055)
            x += w
    # flat stones on the edge, grass between them
    x = 0.05
    while x < 9.8:
        w = min(m.r(0.8, 1.7), 9.98 - x)
        if free(x, x + w, 4) or m.rnd.random() < 0.16:
            tuft(m, x + w * 0.4, 0, -0.10, 0.30, 5)
        elif w > 0.4:
            m.box((x + w / 2, -0.065, -0.14), (w - 0.05, 0.20, 0.62 + m.r(-0.08, 0.08)), "stone2", bevel=0.045, crooked=0.02, vary=0.08, rot=(0, m.r(-3, 3), 0))
            if m.rnd.random() < 0.4:
                tuft(m, x, 0, -0.02, 0.26, 4)
        x += w
    if hole:
        # the earth behind it, held by roots, and the stones at the foot
        mid = (hole[0] + hole[1]) / 2
        nx, ny, x0, x1 = 12, 5, hole[0] - 1.35, hole[1] + 1.25
        v = [(x0 + (x1 - x0) * i / nx, -0.10 - 1.50 * k / ny, 0.02 + (0.20 * (k / ny) ** 1.6 + m.r(0.0, 0.09)) * (0.3 if i in (0, nx) else 1.0)) for k in range(ny + 1) for i in range(nx + 1)]
        w = nx + 1
        dirt = lambda p, n: mix("ground", "cliff", 0.30) if -0.75 < p.y < -0.45 else mix("ground", "ground2", 0.5) if p.y > -0.42 else None
        m.add(v, [f for k in range(ny) for i in range(nx) for f in ((k * w + i, (k + 1) * w + i, (k + 1) * w + i + 1), (k * w + i, (k + 1) * w + i + 1, k * w + i + 1))], "ground", vary=0.02, facevary=0.06, tone=dirt)
        for x, y, w_ in ((mid - 0.95, -0.50, 0.42), (mid + 0.80, -0.92, 0.50), (mid - 0.10, -1.22, 0.36), (mid + 0.35, -0.38, 0.26)):
            m.rock((x, y, 0.12), (w_, w_ * 0.66, 0.26), "stone", points=11, bevel=0.03)
        for a, b in (((mid - 0.5, -0.02, -0.05), (mid - 0.72, -0.95, 0.14)), ((mid + 0.1, -0.02, -0.05), (mid + 0.22, -1.25, 0.16)), ((mid + 0.55, -0.02, -0.05), (mid + 0.40, -0.70, 0.13))):
            m.log(a, b, 0.045, "wood2", r1=0.014, sides=5, bevel=0)
        for dx, z, w in ((-0.7, 0.45, 0.62), (0.05, 0.62, 0.74), (0.75, 0.42, 0.52), (0.35, 1.02, 0.36), (-1.1, 0.85, 0.30)):
            m.rock((mid + dx, -2.0 + w * 0.12, z), (w, w * 0.62, w * 0.72), "stone", points=11, rot=(m.r(-10, 10), m.r(0, 180), 0), square=0.65)
        tuft(m, mid - 0.25, -2.0, 0.95, 0.34, 5)
    if steps:
        for k in range(7):
            x, y = 2.2 + k * 0.62, -0.28 - k * 0.27
            broken = k in (3, 5)
            m.box((x, y, 0.13 if broken else 0.20), (0.60, 0.15, 0.24 if broken else 0.38), "stone2", bevel=0.035, crooked=0.025, vary=0.08, rot=(m.r(-3, 3), 0, m.r(-4, 4) + (7 if broken else 0)))
        m.rock((4.35, -1.93, 0.45), (0.50, 0.20, 0.34), "stone2", points=11, square=0.8, rot=(8, 25, 0))
    if drawing:
        # a child drew two rabbits with a piece of chalk: a small one, and a tall one behind it
        def line(pts, wide=0.022):
            for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
                hit = m.skin(((x0 + x1) / 2, (y0 + y1) / 2, 2), (0, 0, -1))
                z = max(hit[0][2] if hit else 0.1, 0.10)
                m.box(((x0 + x1) / 2, (y0 + y1) / 2, z), (math.hypot(x1 - x0, y1 - y0) + 0.01, wide, 0.02), CHALK, bevel=0, crooked=0.003, rot=(0, 0, math.degrees(math.atan2(y1 - y0, x1 - x0))))
        for cx, cy, k in ((6.35, -1.32, 0.55), (7.05, -1.18, 1.0)):
            line([(cx + math.cos(a * 0.9) * 0.15 * k, cy + math.sin(a * 0.9) * 0.15 * k) for a in range(8)])
            for s in (-1, 1):
                line([(cx + s * 0.09 * k, cy + 0.12 * k), (cx + s * 0.21 * k, cy - 0.10 * k), (cx + s * 0.20 * k, cy - 0.36 * k)])
            line([(cx - 0.05 * k, cy - 0.15 * k), (cx - 0.08 * k, cy - 0.52 * k)]), line([(cx + 0.05 * k, cy - 0.15 * k), (cx + 0.08 * k, cy - 0.52 * k)])
    for x in (0.7, 3.3, 5.2, 8.8):
        tuft(m, x + m.r(-0.4, 0.4), -2.0, 0.24, 0.32, 4)
    m.occlude(reach=0.6, rays=16, ground=-2.0)
    return m


def Terrace_Wall_a():
    return terrace("Terrace_Wall_a", 111, drawing=True)


def Terrace_Wall_b():
    return terrace("Terrace_Wall_b", 112, steps=True)


def Terrace_Wall_c():
    return terrace("Terrace_Wall_c", 113, hole=(4.6, 6.0))


for n in ("a", "b", "c"):
    VIEWS["Terrace_Wall_" + n] = [(200, 16)]


# ---------------------------------------------------------------- the mill. Its (0, 0, 0) is the middle of the floor, the way through it is 5.4 m wide and 6 m high
def board(m, tl, tr, bl, br, out, color, thick=0.09, gap=0.02, strip=0.13, vary=0.10, light=0.2):
    """One board of a wall or a roof by its four corners: thin at the top, its lower edge stands out and is painted light."""
    tl, tr, bl, br, out = (Vector(p) for p in (tl, tr, bl, br, out))
    side = (tr - tl).normalized() * gap
    k = [m.r(-0.02, 0.02) for _ in range(2)]
    tl, bl, tr, br = tl + side, bl + side + out * k[0], tr - side, br - side + out * k[1]
    a = [tl + out * 0.02, tr + out * 0.02, br.lerp(tr, strip) + out * thick, bl.lerp(tl, strip) + out * thick, br + out * thick * 0.72, bl + out * thick * 0.72, tl - out * 0.05, tr - out * 0.05, br - out * 0.05, bl - out * 0.05]
    bright = mix(color, (0.86, 0.80, 1.0), light)
    down = m._way((bl - tl).normalized())
    m.add([tuple(p) for p in a], [(0, 1, 2, 3), (3, 2, 4, 5), (5, 4, 8, 9), (6, 7, 8, 9), (0, 1, 7, 6), (0, 3, 5, 9, 6), (1, 2, 4, 8, 7)], color, vary=vary,
          tone=lambda p, n: bright if 0.25 < n.dot(down) < 0.93 else None)


def octagon(y, hx, hz, cut, ox=0.0, oz=0.0):
    p = [(hx - cut, -hz), (hx, -hz + cut), (hx, hz - cut), (hx - cut, hz), (-hx + cut, hz), (-hx, hz - cut), (-hx, -hz + cut), (-hx + cut, -hz)]
    return [(x + ox, y, z + oz) for x, z in p]


def stack(m, levels, color, **more):
    """A body through several outlines with the same number of points."""
    n = len(levels[0])
    faces = [tuple(range(n)), tuple(range((len(levels) - 1) * n, len(levels) * n))]
    for i in range(len(levels) - 1):
        faces += [(i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k) for k in range(n)]
    m.add([p for l in levels for p in l], faces, color, **more)


def dark_window(m, w, h, shutter=0, nailed=False):
    """Nobody is at home. Looks to +z like all walls of this file."""
    t = 0.17
    m.box((0, 0, 0.0), (w + 0.1, h + 0.1, 0.05), "shadow", bevel=0, crooked=0)
    for s in (-1, 1):
        m.box((s * (w / 2 + t / 2), 0, 0.06), (t, h + 0.12, 0.22), "plum", bevel=0, crooked=0.015)
    m.box((0, h / 2 + t / 2, 0.07), (w + 2 * t + 0.12, t, 0.26), "plum", bevel=0, crooked=0.015)
    m.box((0, -h / 2 - t / 2, 0.10), (w + 2 * t + 0.18, t, 0.34), "plum", bevel=0.04, crooked=0.015)
    m.box((0, 0, 0.05), (0.09, h, 0.07), "plum", bevel=0, crooked=0.01).box((0, 0.08, 0.05), (w, 0.09, 0.07), "plum", bevel=0, crooked=0.01)
    if shutter:
        m.push((shutter * (w / 2 + t + 0.02), 0, 0.12), (0, shutter * 24, shutter * -5))
        for k in range(3):
            m.box((shutter * w / 4 + (k - 1) * w / 6, m.r(-0.02, 0.02), 0), (w / 6 - 0.02, h, 0.06), "wood2", bevel=0, crooked=0.01, vary=0.12)
        m.pop()
    if nailed:
        m.box((0.02, 0.12, 0.20), (w + 0.55, 0.24, 0.05), "wood2", bevel=0, rot=(0, 0, 17)).box((-0.04, -0.22, 0.20), (w + 0.5, 0.22, 0.05), "wood2", bevel=0, rot=(0, 0, -11))


def Mill():
    """The tower at the edge, 23 m with its hat. It leans, its gallery is half gone, and its shed has torn off and slid down."""
    m = Model("Mill", 121)
    dirt = lambda p, n: mix("wall2", "#5a6970", min(0.5, max(0.0, 0.5 - 0.22 * p.y))) if p.y < 2.2 else None
    for s in (-1, 1):
        def pier(y, w, d):
            return [(s * x, y, z) for x, z in ((2.72, -6.02), (4.42 + w, -6.0 - d), (5.02 + w, -5.4), (5.02 + w, 5.45), (4.42 + w, 6.05 + d), (2.72, 6.04))]
        stack(m, [pier(-2.5, 0.14, 0.06), pier(2.6, 0.03, 0.0), pier(6.2, 0.0, 0.0)], "wall2", bevel=0.07, vary=0.02, tone=dirt)
    stack(m, [octagon(6.02, 5.02, 6.05, 0.62), octagon(8.2, 4.95, 6.03, 0.85, 0.06), octagon(10.1, 4.78, 6.02, 1.15, 0.05)], "wall2", bevel=0.07, vary=0.02)
    levels = [octagon(10.0, 4.80, 6.03, 1.15, 0.05), octagon(12.6, 4.62, 6.00, 1.45, 0.02), octagon(15.0, 4.35, 5.74, 1.75, 0.13)]
    stack(m, levels, "wood", vary=0)
    def around(y):
        a, b = (levels[0], levels[1]) if y < 12.6 else (levels[1], levels[2])
        t = (y - a[0][1]) / (b[0][1] - a[0][1])
        return [Vector(p).lerp(Vector(q), t) for p, q in zip(a, b)]
    rows = 6
    for i in range(rows):
        y0, y1 = 10.0 + i * 0.82, 10.0 + (i + 1) * 0.82 + 0.06
        low, high = around(y0), around(min(y1, 14.98))
        for k in range(8):
            q = (k + 1) % 8
            edge = low[q] - low[k]
            out = Vector((edge.z, 0, -edge.x)).normalized()
            if out.dot(low[k] - Vector((0, low[k].y, 0))) < 0:
                out = -out
            n = max(1, round(edge.length / 3.2))
            cuts = [0.0] + sorted((j + m.r(-0.22, 0.22)) / n for j in range(1, n)) + [1.0]
            for a, b in zip(cuts, cuts[1:]):
                if m.rnd.random() < 0.035:
                    continue  # a board is missing
                board(m, high[k].lerp(high[q], a), high[k].lerp(high[q], b), low[k].lerp(low[q], a), low[k].lerp(low[q], b), out, "roof" if m.rnd.random() < 0.7 else "roof2", vary=0.13)  # a hat of old red shingles
    # ---- stones: the foot of the walls, their corners, and the frame of the way through
    N, S_, E, W = (lambda x, y: ((x, y, -6.02), (0, 180, 0))), (lambda x, y: ((x, y, 6.06), (0, 0, 0))), (lambda z, y: ((5.06, y, z), (0, 90, 0))), (lambda z, y: ((-5.06, y, z), (0, -90, 0)))
    def row(face, a, b, y, h, skip=0.0, big=1.0):
        x = a
        while x < b - 0.2:
            w = min(m.r(0.8, 1.7) * big, b - x)
            if b - x - w < 0.4:
                w = b - x
            if m.rnd.random() >= skip:
                at, rot = face(x + w / 2, y)
                m.push(at, rot)
                stone_face(m, -w / 2 + 0.02, w / 2 - 0.02, 0.02, h - 0.02, -0.12, 0.12 + m.r(-0.03, 0.04), "stone" if m.rnd.random() < 0.7 else "stone2", soft=0.07)
                m.pop()
            x += w
    for face in (E, W):
        row(face, -5.45, 5.5, -1.45, 0.70, big=1.4)
    for i, (y, h, skip) in enumerate(((-0.75, 0.72, 0), (-0.03, 0.66, 0), (0.63, 0.58, 0.22), (1.21, 0.52, 0.72))):
        for face in (E, W):
            row(face, -5.45, 5.5, y, h, skip, big=1.25)
        for face in (N, S_):
            row(face, -4.6, -3.45, y, h, skip * 0.6), row(face, 3.45, 4.6, y, h, skip * 0.6)
    for s in (-1, 1):
        for z, face in ((-6.02, N), (6.06, S_)):
            for i in range(8):
                w = 0.80 if i % 2 else 0.58
                at, rot = face(s * (2.70 + w / 2), -0.1 + i * 0.76)
                m.push(at, rot)
                stone_face(m, -w / 2, w / 2, 0.015, 0.745, -0.10, 0.24, "stone2", soft=0.08)
                m.pop()
        for z in (-5.85, 5.9):
            for i in range(7):  # corners, one long, one short
                if m.rnd.random() < 0.85:
                    m.box((s * 4.86, 1.95 + i * 0.60, z * 0.955), (0.62 if i % 2 else 0.42, 0.55, 0.46 if i % 2 else 0.70), "stone", bevel=0.05 if i < 5 else 0, crooked=0.03, vary=0.10, rot=(0, s * z * -7.5, 0))
    # ---- the big beam over the door, and the ring of beams that carries the upper part
    for z in (-6.18, 6.18):
        m.box((0.0, 6.28, z), (9.2, 0.62, 0.46), DARKWOOD, bevel=0.07, crooked=0.05, rot=(0, 0, 1.2 if z < 0 else -0.8))
        for s in (-1, 1):
            m.log((s * 2.78, 4.55, z * 0.985), (s * 1.35, 6.05, z * 0.985), 0.17, DARKWOOD, sides=4, bevel=0.03)
    for s in (-1, 1):
        m.box((s * 5.08, 6.22, 0), (0.40, 0.50, 11.2), DARKWOOD, bevel=0.06, crooked=0.05)
    # the sign of the miller: a wheel of stone with a feather cut into it, long before you find the real one
    m.lathe((0, 7.55, -6.0), [(0.86, 0.0), (0.92, 0.10), (0.80, 0.17), (0.20, 0.17)], "stone2", sides=12, rot=(-90, 0, 0), wobble=0.02, bevel=0.03)
    m.log((-0.36, 7.22, -6.20), (0.40, 7.94, -6.20), 0.035, "shadow", sides=4, bevel=0)
    for i in range(4):
        x, y = -0.16 + i * 0.15, 7.40 + i * 0.145
        m.log((x, y, -6.19), (x - 0.27 + i * 0.05, y + 0.12, -6.19), 0.026, "shadow", sides=4, bevel=0).log((x, y, -6.19), (x + 0.13, y - 0.25 + i * 0.05, -6.19), 0.026, "shadow", sides=4, bevel=0)
    # ---- windows
    for face, a, y, w, h, sh, nail in ((N, 3.55, 8.35, 0.85, 1.25, 1, False), (N, -3.45, 8.6, 0.85, 1.25, 0, True), (E, -2.6, 3.7, 1.0, 1.35, -1, False), (E, 2.4, 8.3, 0.9, 1.3, 0, False), (S_, -2.3, 8.5, 0.95, 1.35, 1, False), (S_, 2.5, 8.2, 0.95, 1.35, 0, True), (W, 1.9, 8.8, 0.9, 1.2, 1, False)):
        at, rot = face(a, y)
        m.push((at[0] * (0.985 if face in (E, W) else 1), at[1], at[2]), (0, rot[1], m.r(-2, 2)))
        dark_window(m, w, h, sh, nail)
        m.pop()
    # where the shed was: its roof line, broken beams, and boards that somebody nailed over the hole
    m.push((-5.10, 0, 0), (0, -90, 0))
    m.add([(-2.9, 1.7, 0.0), (2.7, 1.6, 0.0), (2.6, 3.6, 0.0), (-0.1, 5.45, 0.0), (-2.8, 3.7, 0.0), (-2.9, 1.7, 0.05), (2.7, 1.6, 0.05), (2.6, 3.6, 0.05), (-0.1, 5.45, 0.05), (-2.8, 3.7, 0.05)], [(4, 3, 2, 1, 0), (5, 6, 7, 8, 9), (0, 1, 6, 5), (1, 2, 7, 6), (2, 3, 8, 7), (3, 4, 9, 8), (4, 0, 5, 9)], mix("wall2", "shadow", 0.62), vary=0)
    for x, y in ((-2.45, 3.45), (0.0, 4.95), (2.3, 3.35)):
        m.log((x, y, -0.1), (x + m.r(-0.1, 0.1), y - 0.08, 0.62), 0.15, DARKWOOD, r1=0.12, sides=6, bevel=0.02, cut="hay")
    for y, tilt in ((2.15, 4), (2.72, -7), (3.35, 3), (4.05, -4)):
        m.box((m.r(-0.3, 0.3), y, 0.10), (m.r(3.4, 4.6), 0.34, 0.08), "wood2", bevel=0.025, rot=(0, 0, tilt), vary=0.12)
    m.pop()
    # ---- the gallery: on the left side it still goes around, in front only half of it is left
    def deck(at, rot, length, deep, gone=()):
        m.push(at, rot)
        n = round(length / 0.62)
        for i in range(n):
            if i not in gone:
                m.box(((i + 0.5) * length / n, 0, deep / 2 + m.r(-0.03, 0.05)), (length / n - 0.035, 0.11, deep + m.r(-0.04, 0.08)), "wood2", bevel=0, crooked=0.015, vary=0.13, rot=(0, m.r(-2, 2), 0))
        for i in range(max(2, round(length / 2.6)) + 1):
            x = 0.2 + i * (length - 0.4) / max(2, round(length / 2.6))
            m.log((x, -0.95, 0.0), (x, -0.12, deep - 0.08), 0.10, DARKWOOD, sides=4, bevel=0)
        m.pop()
    m.push((-5.0, 7.0, -6.05), (0, -90, 0))  # x runs along the left wall to the back, z out of it
    deck((0, 0, 0), (0, 0, 0), 9.6, 1.45, gone=(9, 10))
    posts = [0.15, 1.75, 3.4, 5.1, 7.9, 9.45]
    for x in posts:
        m.log((x, -0.1, 1.36), (x + m.r(-0.05, 0.05), 1.02, 1.38 + m.r(-0.05, 0.05)), 0.065, DARKWOOD, sides=5, bevel=0)
    m.log((-0.1, 0.98, 1.38), (3.45, 0.95, 1.38), 0.055, "wood2", sides=5, bevel=0).log((3.35, 0.96, 1.38), (6.1, 0.42, 1.52), 0.055, "wood2", sides=5, bevel=0).log((7.8, 0.96, 1.38), (9.7, 1.0, 1.38), 0.055, "wood2", sides=5, bevel=0)
    m.log((0.0, 0.5, 1.38), (5.1, 0.5, 1.38), 0.045, "wood2", sides=5, bevel=0)
    m.pop()
    m.push((1.5, 7.0, -6.05), (0, 180, 0))  # the front: narrow, because the sails pass there
    deck((0, 0, 0), (0, 0, 0), 6.7, 0.62)
    for x in (0.12, 2.2, 4.4, 6.6):
        m.log((x, -0.1, 0.54), (x + m.r(-0.04, 0.04), 0.95, 0.56), 0.06, DARKWOOD, sides=5, bevel=0)
    m.log((0.0, 0.92, 0.55), (6.8, 0.95, 0.55), 0.05, "wood2", sides=5, bevel=0.012)
    m.pop()
    for x in (2.6, 4.2):  # only these are left on the right side
        m.log((x, 6.05, -6.05), (x, 6.88, -6.62), 0.10, DARKWOOD, sides=4, bevel=0.02)
    m.box((3.0, 6.62, -6.36), (2.1, 0.09, 0.30), "wood2", bevel=0.02, rot=(0, 3, -13))
    # ---- the arm that lifts the sacks, on the right side
    m.log((4.4, 12.6, -2.6), (6.75, 12.75, -2.6), 0.16, DARKWOOD, sides=5, bevel=0.03, cut="wood2").log((4.7, 11.5, -2.6), (5.9, 12.62, -2.6), 0.11, DARKWOOD, sides=4, bevel=0.02)
    m.lathe((6.45, 12.40, -2.68), [(0.21, 0.0), (0.15, 0.05), (0.15, 0.11), (0.21, 0.16)], "metal", sides=9, rot=(90, 0, 0))
    m.log((6.62, 12.4, -2.6), (6.62, 4.4, -2.6), 0.03, STRAW, sides=4, bevel=0)
    m.push((6.62, 3.75, -2.6), (0, 20, 4))
    flour_sack(m, 0.62)
    m.pop()
    # ---- the hat: five rows of thick shingles, too big, and its tip has given up
    ring = [(14.85, 1.02, 0.0), (16.15, 0.895, 0.05), (17.75, 0.69, 0.12), (19.35, 0.48, 0.30), (20.95, 0.275, 0.66), (22.5, 0.06, 1.30)]
    sides = 12
    def hat(i, k, lift=0.0):
        y, f, x = ring[i]
        a = (k + 0.5) * 2 * math.pi / sides
        bump = 1 + 0.035 * math.sin(k * 2.3 + i)
        return Vector((0.10 + x + math.cos(a) * 6.0 * f * bump, y + lift + 0.10 * math.sin(k * 1.7), math.sin(a) * 6.52 * f * bump))
    for i in range(5):
        shift = 0.5 if i % 2 else 0.0
        for k in range(sides):
            tl, tr, bl, br = hat(i + 1, k + shift), hat(i + 1, k + 1 + shift), hat(i, k + shift), hat(i, k + 1 + shift)
            out = (tr - tl).cross(bl - tl).normalized() if i < 4 else (br - bl).cross(tl - bl).normalized()
            if out.dot(bl - Vector((0.1 + ring[i][2], bl.y - 2, 0))) < 0:
                out = -out
            low = (bl - tl) * 0.07
            for a, b in ((0, m.r(0.42, 0.58)), (None, 1)) if i < 2 else ((0, 1),):
                a = last if a is None else a
                last = b
                drop = low * m.r(0.4, 1.9)
                board(m, tl.lerp(tr, a), tl.lerp(tr, b), bl.lerp(br, a) + drop, bl.lerp(br, b) + drop, out, "roof" if m.rnd.random() < 0.72 else "roof2", thick=0.20, gap=0.03, strip=0.10, vary=0.09)
    inner = [tuple(hat(0, k, 0.06) * 1.0) for k in range(sides)]
    m.add([(p[0] * 0.98, p[1], p[2] * 0.98) for p in inner] + [(0.2, 16.0, 0)], [tuple(range(sides))] + [(k, (k + 1) % sides, sides) for k in range(sides)], "wood", vary=0)
    for k in range(sides):  # the ends of the rafters
        p = hat(0, k + 0.5)
        m.log((p.x * 0.74, 15.22, p.z * 0.74), (p.x * 0.975, 14.74, p.z * 0.975), 0.13, DARKWOOD, sides=4, bevel=0)
    # a rabbit of iron runs on the tip and shows the wind
    m.push((1.52, 22.45, 0.0), (0, 0, -9))
    m.log((-0.1, -0.5, 0), (0, 1.25, 0), 0.05, "metal", sides=5, bevel=0)
    m.push((0, 1.25, 0), (0, 62, 0))
    iron = mix("metal", "shadow", 0.30)
    m.ball((0, 0.10, 0), (0.05, 0.20, 0.42), iron, detail=1, smooth=False, rot=(8, 0, 0)).ball((0, 0.30, 0.46), (0.05, 0.15, 0.17), iron, detail=1, smooth=False)
    m.ball((0, 0.50, 0.14), (0.04, 0.09, 0.32), iron, detail=1, smooth=False, rot=(24, 0, 0)).ball((0, -0.08, 0.46), (0.04, 0.06, 0.24), iron, detail=1, smooth=False, rot=(20, 0, 0)).ball((0, -0.04, -0.46), (0.04, 0.07, 0.26), iron, detail=1, smooth=False, rot=(-22, 0, 0))
    m.pop().pop()
    # the end of the axle
    m.log((0, 14, -5.2), (0, 14, -6.86), 0.46, DARKWOOD, r1=0.40, sides=9, bevel=0.04)
    m.box((0, 14, -6.02), (1.7, 1.6, 0.34), "stone", bevel=0.08, crooked=0.04)
    m.occlude(reach=1.2, strength=0.42, rays=20, ground=0.0)
    return m


def flour_sack(m, r, color=None):
    """Around its middle, tied at the top."""
    c = color or mix("hay", "wall", 0.35)
    m.ball((0, 0, 0), (r * 0.78, r, r * 0.66), c, detail=2, smooth=False, lumps=0.14, shape=lambda p: (p.x * (1 - 0.34 * max(0, p.y - 0.25)), max(p.y, -0.88), p.z * (1 - 0.34 * max(0, p.y - 0.25))))
    m.lathe((0, r * 0.86, 0), [(r * 0.34, 0.0), (r * 0.20, r * 0.10), (r * 0.36, r * 0.30), (r * 0.10, r * 0.24)], c, sides=7, wobble=0.12)
    m.lathe((0, r * 0.93, 0), [(r * 0.24, 0.0), (r * 0.24, r * 0.08)], "plum", sides=7)


VIEWS["Mill"] = [(-32, 10), (30, 6), (200, 8), (150, 12)]


def Mill_Shed():
    """The shed that tore off. Its open side (+x) shows broken beams. (0, 0, 0) is the middle of its floor."""
    m = Model("Mill_Shed", 125)
    w, d, h = 4.2, 5.8, 3.0
    m.box((-w / 2, h / 2 - 0.4, 0), (0.26, h + 0.8, d), "wall2", bevel=0.06, crooked=0.05)
    for s in (-1, 1):
        v = [(-w / 2, -0.8, 0), (w / 2 - 0.5, -0.8, 0), (w / 2 - 0.1, 0.9, 0), (w / 2 - 0.6, 1.7, 0), (w / 2, h - 0.2, 0), (0, h + 1.35, 0), (-w / 2, h, 0)]
        n = len(v)
        z = s * (d / 2 - 0.13)
        m.add([(x, y, z - 0.13) for x, y, _ in v] + [(x, y, z + 0.13) for x, y, _ in v], [tuple(range(n)), tuple(range(n, 2 * n))] + [(k, (k + 1) % n, n + (k + 1) % n, n + k) for k in range(n)], "wall2", bevel=0.05, vary=0.03)
    m.box((0, -0.1, 0), (w - 0.3, 0.2, d - 0.3), "wood", bevel=0.03)
    m.box((-1.0, 1.2, 0.8), (0.7, 2.4, 0.9), "wood2", bevel=0.04, crooked=0.05, rot=(0, 0, -7))
    for i in range(4):
        z = -d / 2 + 0.35 + i * (d - 0.7) / 3
        m.log((0, h + 1.28, z), (w / 2 + (0.35 if i % 2 else -0.5), h - 0.05 + (0 if i % 2 else 0.35), z), 0.11, DARKWOOD, sides=4, bevel=0.02, cut="hay")
        m.log((0, h + 1.28, z), (-w / 2 - 0.3, h - 0.1, z), 0.11, DARKWOOD, sides=4, bevel=0.02)
    for s in (-1, 1):
        for i in range(4):
            t0, t1 = i / 4, (i + 1) / 4 + 0.06
            cuts = [-d / 2 - 0.35, -d / 6 + m.r(-0.4, 0.4), d / 6 + m.r(-0.4, 0.4), d / 2 + 0.35]
            for j, (a, b) in enumerate(zip(cuts, cuts[1:])):
                if s > 0 and (i, j) in ((1, 1), (2, 1), (2, 2), (3, 1), (3, 2), (3, 0)):
                    continue
                P = lambda t, z: (s * (w / 2 + 0.45) * t, h + 1.45 - 1.72 * t, z)
                board(m, P(t0, a), P(t0, b), P(t1, a), P(t1, b), (s * 0.6, 0.8, 0), "roof" if m.rnd.random() < 0.7 else "roof2", thick=0.15, gap=0.02, strip=0.12)
    m.box((0, h + 1.52, 0.2), (0.5, 0.2, d + 0.3), "roof2", bevel=0.05, crooked=0.05)
    m.push((-w / 2 - 0.10, 1.75, -0.6), (0, -90, 0))
    dark_window(m, 0.8, 0.95, 0, True)
    m.pop()
    m.occlude(reach=1.2, rays=20)
    return m


VIEWS["Mill_Shed"] = [(28, 14), (-120, 14)]


def Mill_Sails():
    """Four sails around (0, 0, 0). The cloth of each is exactly the block that hides you: 2.4 x 6.8 m, turned by 20 + 90 degrees."""
    m = Model("Mill_Sails", 131)
    cloths = [mix("cloth", "hay", 0.25), mix("cloth", "#8f8468", 0.45), mix("cloth", "hay", 0.5), "cloth"]  # sailcloth, each sail from another bolt
    for i in range(4):
        m.push((0, 0, 0), (0, 0, i * 90 + 20))
        m.log((0, 0.1, 0), (0.0, 9.1, 0), 0.17, "wood2", r1=0.10, sides=4, bevel=0.03)
        seed = m.r(0, 6)
        def cloth(u, v, s=seed):
            rag = 0.05 * math.sin(v * 21 + s) + 0.03 * math.sin(v * 37)
            return (0.06 + (2.39 + (rag if u > 0.99 else 0)) * u, 2.20 + 6.8 * v + (0.05 * math.sin(u * 17 + s) if v in (0, 1) else 0), -0.06 - 0.12 * math.sin(math.pi * u) * (0.5 + 0.5 * abs(math.sin(v * math.pi * 3.5))))
        m.sheet(cloth, 4, 7, cloths[i], thick=0.05, vary=0.0, facevary=0.012, smooth=True, mat="cloth")
        for k in range(4):
            y = 2.42 + k * 2.10
            m.box((1.20, y, 0.04), (2.62, 0.15, 0.12), "wood2", bevel=0.025, crooked=0.02, rot=(0, 0, m.r(-2, 2)))
            m.box((1.24, y, -0.13), (2.46, 0.09, 0.05), DARKWOOD, bevel=0, crooked=0.015, rot=(0, 0, m.r(-1.5, 1.5)))
        m.box((2.36, 5.6, 0.05), (0.13, 6.85, 0.12), "wood2", bevel=0.025, crooked=0.02)
        # patches: every sail was mended with what the village had
        for x, y, w, h, c in (((1.55, 7.1, 0.95, 0.80, "plum"),), ((0.75, 3.6, 0.80, 0.95, mix("hay", "wall2", 0.3)), (1.65, 5.6, 0.62, 0.55, "plum")), ((1.2, 5.3, 1.3, 0.75, mix("wall2", "plum", 0.35)),), ((1.75, 4.4, 0.70, 1.05, mix("tree", "wall2", 0.6)),))[i]:
            front = min(m.skin((x + dx * w * 0.3, y + dy * h * 0.3, -3), (0, 0, 1))[0][2] for dx in (-1, 0, 1) for dy in (-1, 0, 1))
            m.push((x, y, front + 0.035), (0, 0, m.r(-12, 12)))
            m.box((0, 0, 0), (w, h, 0.12), c, bevel=0.015, crooked=0.0)
            for s in (-1, 1):
                for q in range(3):
                    m.box(((q - 1) * w * 0.32, s * h / 2, -0.055), (0.035, 0.17, 0.03), "hay", bevel=0, crooked=0.01, rot=(0, 0, m.r(-20, 20)))
            m.pop()
        m.pop()
    m.lathe((0, 0, 0.34), [(0.62, 0.0), (0.68, 0.14), (0.68, 0.50), (0.50, 0.68), (0.18, 0.74)], DARKWOOD, sides=10, rot=(-90, 0, 0), bevel=0.04)
    m.lathe((0, 0, 0.10), [(0.72, 0.0), (0.72, 0.16)], "metal", sides=10, rot=(-90, 0, 0), bevel=0.02)
    m.occlude(reach=0.6, rays=16)
    return m


VIEWS["Mill_Sails"] = [(0, 4), (150, 6)]


def gear(m, name, at, radius, teeth, phase=0.0, spokes=6):
    """A wheel of wood that turns around x. phase: degrees, so that the teeth of two wheels meet."""
    m.part(name, at)
    m.push(at)
    n = 16
    for i in range(n):
        a0, a1 = i * 2 * math.pi / n, (i + 1) * 2 * math.pi / n
        v = [(s * 0.13, math.cos(a) * r, math.sin(a) * r) for a in (a0, a1) for r in (radius * 0.80, radius) for s in (-1, 1)]
        m.add(v, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)], "wood2", bevel=0.025, vary=0.12)
    for i in range(spokes // 2):
        a = i * 2 * math.pi / spokes + 0.3
        m.box((0, 0, 0), (0.17, 2 * radius * 0.82, 0.24), DARKWOOD, rot=(math.degrees(a), 0, 0), bevel=0.03, crooked=0.02)
    m.log((-0.17, 0, 0), (0.24, 0, 0), radius * 0.17, "wood2", sides=8, bevel=0.03).log((-0.1, 0, 0), (0.28, 0, 0), radius * 0.07, "metal", sides=6, bevel=0.015)
    for i in range(teeth):
        a = math.radians(phase) + i * 2 * math.pi / teeth
        m.box((0, math.cos(a) * (radius + 0.10), math.sin(a) * (radius + 0.10)), (0.24, 0.30, 0.27), "roof2", rot=(math.degrees(a), 0, 0), bevel=0, crooked=0.01, vary=0.10, taper=0.8)
    m.pop()


def Mill_Inside():
    """What you see on the way through: wheels as high as a house, the millstone, a ladder. Same middle as Mill."""
    m = Model("Mill_Inside", 141)
    # the floor: everybody walked in the middle, there it is lighter
    z = -6.0
    while z < 6.3:
        w = min(m.r(0.5, 0.85), 6.4 - z)
        cut = m.r(-1.2, 1.2)
        for a, b in ((-2.72, cut), (cut, 2.72)):
            m.box(((a + b) / 2, -0.06, z + w / 2), (b - a - 0.03, 0.12, w - 0.035), mix("wood2", "path", 0.10 if abs((a + b) / 2) < 1.0 else 0.0), bevel=0.018, crooked=0.0, vary=0.12)
        z += w
    m.box((0, -0.25, 0.1), (5.4, 0.2, 12.2), "shadow", bevel=0, crooked=0)
    # walls of wide boards between posts, and a heavy ceiling
    for s in (-1, 1):
        for z in (-5.05, -1.75, 1.85, 5.15):
            m.box((s * 2.60, 3.0, z), (0.28, 6.0, 0.32), DARKWOOD, bevel=0.04, crooked=0.03)
        m.planks(-4.9, 5.0, 3.1, 5.95, 0, mix("wood2", "wood", 0.55), 4, thick=0.06, upright=False, at=(s * 2.70, 0, 0), rot=(0, 90, 0), gap=0.03)
        m.box((s * 2.63, 3.05, 0.05), (0.20, 0.22, 10.2), DARKWOOD, bevel=0.04, crooked=0.03)
    for z in (-4.3, -1.75, 1.85, 4.3):
        m.box((0, 5.72, z), (5.5, 0.42, 0.36), DARKWOOD, bevel=0.05, crooked=0.04)
    m.box((0, 5.98, -0.02), (5.4, 0.08, 10.4), "shadow", bevel=0, crooked=0)
    # the millstone, 3 m wide and 24 cm high, with the lines that cut the grain
    m.lathe((0, -0.02, -0.4), [(1.52, 0.0), (1.52, 0.17), (1.44, 0.26), (0.20, 0.26), (0.18, 0.21), (0.0, 0.21)], "stone", sides=16, wobble=0.012, bevel=0.025)
    for i in range(8):
        a = i * math.pi / 4 + 0.2
        for k, (r0, r1) in enumerate(((0.30, 1.36), (0.75, 1.30))):
            b = a + k * 0.28
            m.log((math.sin(b) * r0, 0.238, -0.4 + math.cos(b) * r0), (math.sin(b + 0.14) * r1, 0.238, -0.4 + math.cos(b + 0.14) * r1), 0.028, mix("stone", "shadow", 0.55), sides=4, bevel=0, vary=0)
    # the wooden mouth above it: the corn came from here
    m.lathe((0, 4.42, -0.4), [(0.24, 0.0), (0.30, 0.10), (0.78, 0.95), (0.84, 1.0), (0.84, 1.22)], "wood2", sides=8, bevel=0.03, wobble=0.02)
    m.box((0, 4.42, -0.4), (0.30, 0.05, 0.30), "shadow", bevel=0, crooked=0)
    # ladder to a hatch, two rungs are gone
    lean = lambda t: (2.10 - 0.02 * t, 6.0 * t, 5.05 - 0.75 * t)
    for d in (-0.26, 0.26):
        a, b = lean(0), lean(1)
        m.log((2.28 + d * 0.0, a[1], a[2] + d), (2.36, b[1], b[2] + d), 0.055, "wood2", sides=5, bevel=0.012)
    for i in range(1, 11):
        if i in (4, 8):
            continue
        t = i / 11
        x, y, z = lean(t)
        m.log((2.28 + 0.08 * t, y, z - 0.30), (2.28 + 0.08 * t, y + m.r(-0.03, 0.03), z + 0.30), 0.036, "wood2", sides=5, bevel=0)
    m.box((2.05, 5.93, 4.3), (1.0, 0.05, 1.0), "#161c1e", bevel=0, crooked=0)
    # sacks that nobody came for, one of them has burst
    for x, y, z, r, yaw, tilt in ((1.98, 0.42, -3.62, 0.47, 20, 6), (1.92, 0.36, -2.72, 0.40, -30, -5), (2.10, 1.02, -3.25, 0.36, 60, 74), (-1.95, 0.40, 4.62, 0.45, 10, -7)):
        m.push((x, y, z), (0, yaw, tilt))
        flour_sack(m, r)
        m.pop()
    m.ball((-1.70, 0.0, 4.05), (0.42, 0.10, 0.36), mix("hay", "wall", 0.55), detail=2, smooth=False, lumps=0.4)
    # a cup and a lamp without light on a shelf: his last evening
    m.box((-2.45, 1.32, -4.05), (0.34, 0.07, 1.0), "wood2", bevel=0.02)
    m.lathe((-2.42, 1.355, -4.3), [(0.05, 0.0), (0.075, 0.03), (0.08, 0.13), (0.05, 0.12)], "plum", sides=8)
    m.lathe((-2.42, 1.355, -3.85), [(0.10, 0.0), (0.09, 0.05), (0.06, 0.07), (0.08, 0.20), (0.05, 0.27), (0.02, 0.33)], "metal", sides=7)
    # the wheels: 19 and 14 teeth, they meet
    a, b = Vector((-2.53, 2.7, -2.0)), Vector((-2.53, 2.2, 2.2))
    way = math.degrees(math.atan2(b.z - a.z, b.y - a.y))  # 0 is up, turning to +z
    gear(m, "Gear_a", tuple(a), 2.3, 19, phase=way)
    gear(m, "Gear_b", tuple(b), 1.7, 14, phase=way + 180 + 180 / 14)
    gear(m, "Gear_c", (2.53, 3.0, 0.4), 2.5, 20, spokes=8)
    m.occlude(reach=1.0, rays=18)
    return m


VIEWS["Mill_Inside"] = [(0, 4), (-50, 25), (50, 25)]


for i in range(1, 7):
    VIEWS[f"Scarecrow_{i}"] = [(195, 6)]
VIEWS["Scarecrow_6"] = [(195, 6), (100, 6)]
for n in ("Grass_a", "Grass_b", "Grass_c", "Grass_low"):
    VIEWS[n] = [(20, 25)]

MODELS = [Grass_a, Grass_b, Grass_c, Grass_low, Empty_Stake, Straw, Warning_Board, Scarecrow_1, Scarecrow_2, Scarecrow_3, Scarecrow_4, Scarecrow_5, Scarecrow_6,
          Swing_Tree, Pond, Hay_Ball, Broken_Cart, Hive_a, Hive_b, Hive_c, Broken_Fence, Broken_Wall, Terrace_Wall_a, Terrace_Wall_b, Terrace_Wall_c, Mill, Mill_Shed, Mill_Sails, Mill_Inside]
