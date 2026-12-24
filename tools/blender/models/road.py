"""The road at the foot of the mountain: the last wagons, a dead petrol station, a car without wheels.
The numbers are the same as in tools/world/Road.cs. Everybody left from here, so everything was left in the middle of something."""
import math
from kit import Model, Vector, mix

VIEWS = {}
DARK = "shadow"
IRON = mix("metal", "rock", 0.30)
RUST = "rust"
OLD = mix("rust", "plum", 0.45)
BOARD = "wood2"
BEAM = "wood"
TYRE = mix("shadow", "wood", 0.45)
TARP = mix("cloth", "wall2", 0.85)
CARD = mix("hay", "wood2", 0.25)
PAPER = mix("cream", "wall", 0.60)
FLAKE = mix("rust", "wood", 0.50)


# ---------------------------------------------------------------- small helpers
def plate(m, pts, z, color, deep=0.02, bevel=0.0, **more):
    """A flat painted shape in the x-y plane that looks to -z. pts: its outline."""
    n = len(pts)
    verts = [(x, y, z) for x, y in pts] + [(x, y, z + deep) for x, y in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(i, n + i, n + (i + 1) % n, (i + 1) % n) for i in range(n)]
    return m.add(verts, faces, color, bevel=bevel, **{"vary": 0.03, "facevary": 0.0, **more})


def round_(x, y, rx, ry, n=12, turn=0.0):
    c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn))
    out = []
    for i in range(n):
        a = i * 2 * math.pi / n
        p, q = math.cos(a) * rx, math.sin(a) * ry
        out.append((x + p * c - q * s, y + p * s + q * c))
    return out


def rag(m, x, y, rx, ry, n=8, rough=0.3):
    """The outline of a flake of rust or a patch of peeled paint."""
    return [(x + math.cos(i * 2 * math.pi / n) * rx * m.r(1 - rough, 1 + rough), y + math.sin(i * 2 * math.pi / n) * ry * m.r(1 - rough, 1 + rough)) for i in range(n)]


def stroke(m, pts, wide, z, color, deep=0.015):
    """A line drawn by hand: chalk, paint or a scratch."""
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        dx, dy = x1 - x0, y1 - y0
        l = math.hypot(dx, dy) or 1
        ax, ay = dx / l * wide * 0.4, dy / l * wide * 0.4
        nx, ny = -dy / l * wide / 2, dx / l * wide / 2
        plate(m, [(x0 - ax + nx, y0 - ay + ny), (x0 - ax - nx, y0 - ay - ny), (x1 + ax - nx, y1 + ay - ny), (x1 + ax + nx, y1 + ay + ny)], z, color, deep, vary=0.06)


def tube(m, pts, r, color, sides=5, **more):
    """A rope, a hose or a cable through many points."""
    pts = [Vector(p) for p in pts]
    verts, faces = [], []
    up = Vector((0.13, 0.31, 0.94)).normalized()
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        a = d.cross(up)
        a = (a if a.length > 0.1 else d.cross(Vector((1, 0, 0)))).normalized()
        b = d.cross(a)
        for k in range(sides):
            t = k * 2 * math.pi / sides
            verts.append(tuple(p + a * math.cos(t) * r + b * math.sin(t) * r))
    for i in range(len(pts) - 1):
        for k in range(sides):
            n = (k + 1) % sides
            faces.append((i * sides + k, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + k))
    faces += [tuple(range(sides)), tuple(range((len(pts) - 1) * sides, len(pts) * sides))]
    return m.add(verts, faces, color, smooth=True, **{"vary": 0.03, "facevary": 0, **more})


def bolts(m, spots, size, color, axis="x"):
    for x, y, z in spots:
        s = (0.05, size, size) if axis == "x" else (size, size, 0.05) if axis == "z" else (size, 0.05, size)
        m.box((x, y, z), s, color, bevel=0, crooked=0, vary=0.06)


def tyre(m, at, r=0.44, w=0.26, rot=(0, 0, 0), sides=12, color=TYRE):
    """Lies flat on y = 0. A thick ring with a hole."""
    q = r * 0.52
    m.push(at, rot)
    rows = [(q, 0.03), (q * 1.12, 0.0), (r * 0.92, 0.0), (r, w * 0.24), (r, w * 0.76), (r * 0.92, w), (q * 1.12, w), (q, w - 0.03)]
    verts, faces, n = [], [], len(rows)
    for k in range(sides):
        a = k * 2 * math.pi / sides
        for rad, h in rows:
            f = rad * (1 + (0.03 if k % 2 and rad > r * 0.95 else 0))
            verts.append((math.cos(a) * f, h, math.sin(a) * f))
    tone = lambda p, nrm: None
    for k in range(sides):
        for i in range(n):
            j = (i + 1) % n
            faces.append((k * n + i, k * n + j, ((k + 1) % sides) * n + j, ((k + 1) % sides) * n + i))
    m.add(verts, faces, color, bevel=0, vary=0.05, facevary=0.05)
    m.pop()


def tuft(m, x, z, size=0.3, blades=6, y=0.0, color="grass"):
    """Grass that grows where nobody drives any more. Call it inside a part that ends in _wind."""
    for i in range(blades):
        a = m.r(0, 6.28)
        d, h = m.r(0.02, 0.35) * size, m.r(0.55, 1.1) * size
        cx, cz = x + math.cos(a) * d, z + math.sin(a) * d
        lx, lz = math.cos(a) * h * 0.45, math.sin(a) * h * 0.45
        w = size * 0.13
        sx, sz = -math.sin(a) * w, math.cos(a) * w
        v = [(cx - sx, y - 0.03, cz - sz), (cx + sx, y - 0.03, cz + sz), (cx + math.cos(a) * w * 0.8, y - 0.03, cz + math.sin(a) * w * 0.8), (cx + lx, y + h, cz + lz)]
        m.add(v, [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], mix(color, "grass2", m.r(0, 0.8)), vary=0.08)


# ---------------------------------------------------------------- the wagons: 1.9 x 1.82 x 3 m, you ride on their backs
def wheels(m, name, z, r=0.36):
    """One axle with two wheels, a part of its own: it turns."""
    y = 0.19 + r
    m.part(name, (0, y, z))
    m.log((-0.86, y, z), (0.86, y, z), 0.07, IRON, sides=6, bevel=0)
    for s in (-1, 1):
        m.push((s * 0.92, y, z), (0, 0, -90 * s))
        m.lathe((0, 0, 0), [(r + 0.06, 0.0), (r + 0.06, 0.05), (r, 0.07), (r, 0.22), (r - 0.09, 0.22), (r - 0.09, 0.16)], IRON, sides=10, facevary=0.05)
        m.lathe((0, 0.155, 0), [(0.11, 0), (0.08, 0.11)], OLD, sides=6)
        for i in range(3):
            m.box((0, 0.17, 0), (2 * r - 0.14, 0.05, 0.095), "metal", rot=(0, i * 60 + 11, 0), bevel=0, crooked=0.004)
        m.pop()
    m.part(m.name)


def chassis(m):
    """What all wagons share: a frame of old beams, bumpers, a hook and a ring."""
    m.box((0, 0.52, 0), (1.66, 0.30, 2.96), DARK, bevel=0, crooked=0)
    for s in (-1, 1):
        m.box((s * 0.80, 0.47, 0), (0.24, 0.24, 3.12), BEAM, bevel=0.04, crooked=0.015)
        for e in (-1, 1):
            m.log((s * 0.55, 0.52, e * 1.48), (s * 0.55, 0.52, e * 1.62), 0.09, IRON, sides=5, bevel=0)
            m.log((s * 0.55, 0.52, e * 1.60), (s * 0.55, 0.52, e * 1.71), 0.17, "metal", sides=8, bevel=0)
    m.box((0, 0.52, -1.60), (0.12, 0.10, 0.24), IRON, bevel=0)
    m.box((0, 0.44, -1.69), (0.12, 0.20, 0.08), IRON, bevel=0)
    m.lathe((0, 0.44, 1.66), [(0.13, -0.03), (0.13, 0.03), (0.07, 0.03), (0.07, -0.03)], IRON, sides=8, rot=(78, 0, 0))
    wheels(m, "Axle_front", 0.95), wheels(m, "Axle_back", -0.95)


def tub(m, color, rim, ribs, top=2.2, crooked=0.02):
    """Riveted iron: thick rim, thick ribs, plates that have seen a lot of stones."""
    m.box((0, 1.33, 0), (1.80, 1.42, 2.90), color, bevel=0.05, crooked=0.02, foot=0.25)
    for s in (-1, 1):
        n = len(ribs) - 1
        for a, b in zip(ribs, ribs[1:]):
            m.box((s * 0.905, 1.30 + m.r(-0.02, 0.02), (a + b) / 2), (0.05, 1.12, b - a - 0.26), mix(color, "metal", 0.22), bevel=0.02, crooked=0.015, vary=0.08, foot=0.2)
        for z in ribs:
            m.box((s * 0.93, 1.30, z), (0.14, 1.52, 0.18), rim, bevel=0.035, crooked=0.012)
            bolts(m, [(s * 1.005, y, z) for y in (0.78, 1.72)], 0.07, "metal")
        m.box((s * 0.95, top - 0.12, 0), (0.18, 0.24, 3.10), rim, bevel=0.05, crooked=0.018)
    for e in (-1, 1):
        for x in (-0.55, 0.55):
            m.box((x, 1.30, e * 1.47), (0.18, 1.52, 0.10), rim, bevel=0.03, crooked=0.012)
        m.box((0, top - 0.12, e * 1.50), (2.02, 0.24, 0.18), rim, bevel=0.05, crooked=0.018)


def Wagon_a():
    """Full of stone that nobody will ever unload. The miner left his pick in it."""
    m = Model("Wagon_a", 3)
    chassis(m)
    red = RUST
    tub(m, red, OLD, (-1.36, -0.46, 0.46, 1.36))
    m.box((0, 2.0, 0), (1.70, 0.22, 2.80), "rock2", bevel=0, crooked=0)
    for i in range(9):
        x, z = (-0.50, 0.04, 0.54)[i % 3] + m.r(-0.08, 0.08), -1.12 + i * 0.28
        m.rock((x, 2.06, z), (m.r(0.78, 0.98), 0.44, m.r(0.80, 1.0)), "stone" if i % 3 else "rock", rot=(0, m.r(0, 360), 0), points=9, flat=0.9, bevel=0.03 if i % 2 else 0)
    # a corner once hit a wall, and rust eats the lower edge
    for s in (-1, 1):
        m.push((0, 0, 0), (0, 90 * s, 0))
        for x, y, a, b in ((-1.10, 0.78, 0.26, 0.10), (0.15, 0.74, 0.34, 0.08), (0.95, 1.62, 0.16, 0.12)):
            plate(m, rag(m, x, y, a, b), -0.945, FLAKE)
        m.pop()
    # chalk: how many loads that day. The last bundle was never finished.
    m.push((0, 0, 0), (0, 90, 0))
    for i in range(4):
        stroke(m, [(-0.24 + i * 0.09, 1.28), (-0.22 + i * 0.09, 1.54)], 0.028, -0.945, "wall")
    stroke(m, [(-0.30, 1.32), (0.12, 1.50)], 0.028, -0.955, "wall")
    for i in range(2):
        stroke(m, [(0.22 + i * 0.09, 1.28), (0.24 + i * 0.09, 1.54)], 0.028, -0.945, "wall")
    m.pop()
    m.occlude(reach=0.7, strength=0.5, rays=20, ground=0.0)
    return m


def Wagon_b():
    """Made of boards, mended with one that is too light, closed with a lid."""
    m = Model("Wagon_b", 11)
    chassis(m)
    m.box((0, 1.32, 0), (1.70, 1.50, 2.80), DARK, bevel=0, crooked=0)
    for s in (-1, 1):
        m.push((0, 0, 0), (0, 90 * s, 0))
        y = 0.62
        for i, h in enumerate((0.40, 0.36, 0.42, 0.34)):
            new = s > 0 and i == 2
            m.box((m.r(-0.02, 0.02), y + h / 2, -0.875 - m.r(0, 0.02)), (2.94, h - 0.025, 0.10), mix("wood2", "hay", 0.95) if new else mix(BOARD, "rust", m.r(0.0, 0.3)), bevel=0.03, crooked=0.018, vary=0.08)
            if new:
                bolts(m, [(x, y + h / 2 + d, -0.945) for x in (-1.32, 1.30) for d in (-0.09, 0.1)], 0.05, IRON, "z")
            y += h
        for x in (-1.38, -0.48, 0.48, 1.38):
            m.box((x, 1.36, -0.955), (0.17, 1.60, 0.08), OLD, bevel=0.03, crooked=0.012)
            bolts(m, [(x, yy, -1.0) for yy in (0.76, 1.55)], 0.07, "metal", "z")
        m.pop()
        m.box((s * 0.955, 2.09, 0), (0.14, 0.18, 3.08), BEAM, bevel=0.04, crooked=0.015)
    for e in (-1, 1):
        m.push((0, 0, 0), (0, 0 if e < 0 else 180, 0))
        m.planks(-0.90, 0.90, 0.62, 2.10, -1.44, BOARD, 5, thick=0.10)
        m.box((0, 0.98, -1.52), (1.86, 0.15, 0.08), OLD, bevel=0.03), m.box((0, 1.74, -1.52), (1.86, 0.15, 0.08), OLD, bevel=0.03)
        m.pop()
    # the lid: one board is loose
    z = -1.50
    for i, w in enumerate((0.44, 0.38, 0.47, 0.40, 0.45, 0.42, 0.44)):
        m.box((m.r(-0.03, 0.03), 2.16, z + w / 2), (2.06, 0.09, w - 0.03), mix(BOARD, "wood2", m.r(0, 0.6)), rot=(0, 5 if i == 4 else m.r(-1, 1), 0), bevel=0.025, crooked=0.01, vary=0.08)
        z += w
    # a child drew the bus on it with chalk
    m.push((0, 0, 0), (0, 90, 0))
    k, c, q = -0.965, "wall", 0.03
    stroke(m, [(-0.36, 0.98), (-0.36, 1.26), (0.24, 1.29), (0.38, 1.10), (0.36, 0.98), (-0.36, 0.98)], q, k, c)
    for x in (-0.24, -0.05, 0.13):
        stroke(m, [(x, 1.11), (x + 0.11, 1.115), (x + 0.11, 1.20), (x, 1.20), (x, 1.11)], 0.02, k, c)
    for x in (-0.18, 0.18):
        plate(m, round_(x, 0.95, 0.065, 0.065, 8), k - 0.01, c)
    m.pop()
    m.occlude(reach=0.7, strength=0.5, rays=20, ground=0.0)
    return m


def Wagon_c():
    """Something lies under a cloth, tied down in a hurry."""
    m = Model("Wagon_c", 23)
    chassis(m)
    tub(m, mix("metal", "wall2", 0.45), "metal", (-1.36, 0.02, 1.36))
    side = [(-1.07, 1.62), (-1.09, 1.95), (-1.05, 2.17), (-0.72, 2.21), (-0.25, 2.24), (0.25, 2.22), (0.72, 2.21), (1.05, 2.17), (1.09, 1.95), (1.07, 1.60)]
    hem = [m.r(-0.10, 0.10) for _ in range(12)]
    def cloth(u, v):
        i = min(int(u * 9), 8)
        t = u * 9 - i
        x, y = side[i][0] + (side[i + 1][0] - side[i][0]) * t, side[i][1] + (side[i + 1][1] - side[i][1]) * t
        j = round(v * 11)
        drop = abs(x) > 1.0 and y < 1.9
        z = -1.66 + v * 3.32
        wave = 0.03 * math.sin(v * 25 + (0 if x < 0 else 2))
        if v in (0.0, 1.0) and not drop:
            y -= 0.10
        return (x + (wave if abs(x) > 1.0 else 0), y + (hem[j] if drop else 0.02 * math.sin(v * 17 + x * 3)), z)
    fold = lambda p, n: mix(TARP, "rock2", 0.35) if n.y < 0.4 and math.sin(p.z * 7.5) > 0.2 else None
    m.sheet(cloth, 9, 11, TARP, thick=0.05, tone=fold, bevel=0.0, facevary=0.01)
    for e in (-1, 1):  # the cloth hangs over both ends too
        m.sheet(lambda u, v, e=e: ((-1.06 + 2.12 * u) * e, 2.07 - v * (0.46 + 0.07 * math.sin(u * 19)), e * (1.63 + 0.02 * math.sin(u * 14))), 8, 1, TARP, thick=0.05, facevary=0.05)
    for z in (-0.92, 0.10, 0.98):
        tube(m, [(-1.10, 0.92, z), (-1.14, 1.60, z), (-1.10, 2.19, z), (-0.5, 2.265, z), (0.2, 2.27, z), (0.8, 2.255, z), (1.10, 2.19, z), (1.14, 1.60, z), (1.10, 0.92, z)], 0.035, "hay", sides=4)
        for s in (-1, 1):
            m.box((s * 1.0, 0.92, z), (0.26, 0.11, 0.13), OLD, bevel=0.02)
    m.ball((-0.18, 2.29, 0.10), (0.09, 0.055, 0.08), "hay", detail=1)
    # one stitched patch: somebody mends cloth the same way everywhere on this mountain
    m.push((0, 0, 0), (0, 90, 0)), m.push((0.62, 1.88, -1.135), (4, 0, 7))
    plate(m, [(-0.19, -0.16), (0.18, -0.15), (0.20, 0.16), (-0.18, 0.17)], 0, mix("plum", "wall2", 0.45), deep=0.03)
    for a, b in (((-0.24, -0.08), (-0.14, -0.08)), ((-0.24, 0.07), (-0.14, 0.08)), ((0.14, -0.07), (0.24, -0.08)), ((0.15, 0.08), (0.25, 0.07)), ((-0.06, 0.21), (-0.06, 0.11)), ((0.08, 0.21), (0.08, 0.11)), ((-0.06, -0.21), (-0.05, -0.10)), ((0.09, -0.21), (0.08, -0.10))):
        stroke(m, [a, b], 0.022, -0.02, "stitch")
    m.pop(), m.pop()
    m.occlude(reach=0.7, strength=0.5, rays=20, ground=0.0)
    return m


# ---------------------------------------------------------------- rails. y = 0 is the ground, the top of the rail lies 0.12 above it
GAUGE, PIECE = 1.02, 4.53


def rail(m, a, b, x, y=0.0, color="metal"):
    m.box((x, 0.055 + y, (a + b) / 2), (0.075, 0.12, b - a), IRON, bevel=0, crooked=0)
    m.box((x, 0.105 + y, (a + b) / 2), (0.13, 0.055, b - a), color, bevel=0.018, crooked=0.004)


def sleeper(m, z, x=0.0, yaw=0.0, long=2.7, color=BEAM):
    m.box((x, 0.0, z), (long + m.r(-0.18, 0.18), 0.13, m.r(0.34, 0.44)), mix(color, BOARD, m.r(0, 0.6)), rot=(m.r(-1, 1), yaw + m.r(-4, 4), m.r(-1.5, 1.5)), bevel=0.03, crooked=0.02, vary=0.08)


def straight(name, seed, broken):
    m = Model(name, seed)
    for s in (-1, 1):
        rail(m, -PIECE / 2, PIECE / 2, s * GAUGE)
    for i, z in enumerate((-1.70, -0.52, 0.62, 1.74)):
        if broken and i == 2:
            m.box((-0.72, 0.0, z), (1.15, 0.13, 0.38), BEAM, rot=(0, 13, 2), bevel=0.03, crooked=0.02)
            m.box((0.98, -0.005, z + 0.1), (0.66, 0.12, 0.36), "wood2", rot=(0, -9, -3), bevel=0.03, crooked=0.02)
            continue
        sleeper(m, z)
        for s in (-1, 1):
            m.box((s * GAUGE, 0.075, z), (0.30, 0.03, 0.20), OLD, bevel=0, crooked=0.01)
    m.rock((0.35, 0.02, 1.15 if broken else -1.15), (0.30, 0.14, 0.24), "rock", points=8, bevel=0.02)
    if broken:
        m.rock((0.12, 0.01, 0.70), (0.22, 0.12, 0.2), "rock2", points=8, bevel=0.02)
        m.part("Weeds_wind"), tuft(m, 0.28, 0.45, 0.30, 5), tuft(m, -0.05, 0.90, 0.2, 4), m.part(name)
    m.occlude(reach=0.5, strength=0.45, rays=16, ground=0.0)
    return m


def Rail_Straight_a(): return straight("Rail_Straight_a", 2, False)
def Rail_Straight_b(): return straight("Rail_Straight_b", 7, True)


def bow(radius, angle, off):
    """A point on a bow to the right. off: metres right of its middle."""
    a = math.radians(angle)
    return (radius - math.cos(a) * (radius - off), math.sin(a) * (radius - off))


def Rail_Curve():
    """The old side track. Nobody has turned the switch for years."""
    m = Model("Rail_Curve", 5)
    R, END, N = 9.0, 46.0, 7
    for s in (-1, 1):
        for i in range(N):
            (x0, z0), (x1, z1) = bow(R, END * i / N, s * GAUGE), bow(R, END * (i + 1) / N, s * GAUGE)
            yaw = math.degrees(math.atan2(x1 - x0, z1 - z0))
            m.push(((x0 + x1) / 2, -0.012, (z0 + z1) / 2), (0, yaw, 0))
            rail(m, -math.hypot(x1 - x0, z1 - z0) / 2 - 0.02, math.hypot(x1 - x0, z1 - z0) / 2 + 0.02, 0, color=mix("metal", "rust", 0.4))
            m.pop()
    for i in range(2, 7):
        a = END * (i + 0.4) / 7
        x, z = bow(R, a, 0)
        sleeper(m, z, x, a)
    m.part("Weeds_wind")
    for a, o, s in ((20, 0.3, 0.26), (31, -0.5, 0.34), (34, -0.2, 0.24), (43, 0.4, 0.36)):
        x, z = bow(R, a, o)
        tuft(m, x, z, s, 5)
    m.part("Rail_Curve")
    m.occlude(reach=0.5, strength=0.45, rays=16, ground=0.0)
    return m


def Rail_End():
    """Here the work stopped: the rails bend up like two reeds, and the last sleeper lies across."""
    m = Model("Rail_End", 9)
    for s, lift, long in ((-1, 0.75, 2.3), (1, 0.34, 1.7)):
        last = Vector((s * GAUGE, 0.06, 0))
        for i in range(1, 6):
            t = i / 5
            p = Vector((s * GAUGE + (0.35 * t ** 2 if s < 0 else 0.15 * t ** 2), 0.06 + lift * t ** 2.4, long * t))
            d = p - last
            mid = (p + last) / 2
            m.push(tuple(mid), (-math.degrees(math.atan2(d.y, math.hypot(d.x, d.z))), math.degrees(math.atan2(d.x, d.z)), 0))
            m.box((0, 0.045, 0), (0.13, 0.055, d.length + 0.03), mix("metal", "rust", 0.35 + 0.5 * t), bevel=0.018, crooked=0.004)
            m.box((0, -0.01, 0), (0.075, 0.10, d.length + 0.02), IRON, bevel=0, crooked=0)
            m.pop()
            last = p
    sleeper(m, 0.35), sleeper(m, 1.25, 0.1, 9), m.box((0.55, 0.05, 2.35), (2.3, 0.13, 0.36), "wood2", rot=(0, 34, 3), bevel=0.03, crooked=0.02)
    for x, z, s in ((-0.4, 0.8, 0.34), (0.5, 1.75, 0.26), (0.2, 1.9, 0.2)):
        m.rock((x, s * 0.2, z), (s, s * 0.7, s), "rock", points=8, bevel=0.02)
    m.part("Weeds_wind"), tuft(m, -0.7, 1.6, 0.4, 7), tuft(m, 1.2, 2.2, 0.3, 5), m.part("Rail_End")
    m.occlude(reach=0.5, strength=0.45, rays=16, ground=0.0)
    return m


# ---------------------------------------------------------------- the first hiding place: a wall that is falling apart
def small_bus(m, x, y, s, z, body, dark, wheel):
    """The bus as everybody paints it here: on signs, posters and walls."""
    plate(m, [(x - 0.50 * s, y - 0.17 * s), (x + 0.50 * s, y - 0.17 * s), (x + 0.52 * s, y + 0.02 * s), (x + 0.42 * s, y + 0.20 * s), (x - 0.44 * s, y + 0.22 * s), (x - 0.50 * s, y + 0.14 * s)], z, body)
    for i in range(3):
        plate(m, [(x + (-0.40 + i * 0.27) * s, y + 0.01 * s), (x + (-0.20 + i * 0.27) * s, y + 0.01 * s), (x + (-0.20 + i * 0.27) * s, y + 0.14 * s), (x + (-0.40 + i * 0.27) * s, y + 0.14 * s)], z - 0.012, dark)
    for q in (-0.28, 0.28):
        plate(m, round_(x + q * s, y - 0.18 * s, 0.10 * s, 0.10 * s, 9), z - 0.012, wheel)


def Broken_Wall_a():
    """4 x 0.6 m, 2.3 m high, broken at both ends. On it hangs the last poster of the bus."""
    m = Model("Broken_Wall_a", 4)
    m.masonry(-2.0, 2.0, -0.45, 2.24, -0.30, 0.30, "stone", row=0.66, loose=0.04)
    m.masonry(2.02, 2.72, -0.45, 1.68, -0.30, 0.30, "stone", row=0.66, loose=0.04)
    m.masonry(-2.90, -2.02, -0.45, 1.43, -0.30, 0.30, "stone", row=0.66, loose=0.04)
    for x, w, h in ((-1.55, 0.72, 0.16), (-0.62, 0.55, 0.12), (1.45, 0.84, 0.15)):  # what is left of the cap
        m.box((x, 2.24 + h / 2, 0), (w, h, 0.72), "stone2", rot=(0, m.r(-4, 4), m.r(-3, 3)), bevel=0.05, crooked=0.03)
    m.box((2.34, 1.76, 0.02), (0.42, 0.22, 0.44), "stone2", rot=(0, 24, 6), bevel=0.05, crooked=0.04)
    for x, z, s in ((3.25, -0.42, 0.38), (3.62, 0.38, 0.27), (-3.35, 0.05, 0.36), (3.05, 0.2, 0.2)):
        m.box((x, s * 0.33, z), (s * 1.35, s * 0.8, s), "stone", rot=(8, x * 40, 9), bevel=0.05, crooked=0.04, vary=0.09)
    # the poster: one corner hangs down
    m.push((-0.45, 1.28, -0.345), (0, 0, -3))
    plate(m, [(-0.56, -0.66), (0.54, -0.68), (0.56, 0.38), (0.26, 0.66), (-0.55, 0.64)], 0, PAPER, deep=0.03)
    m.add([(0.565, 0.38, 0.0), (0.265, 0.66, 0.0), (0.20, 0.33, -0.10), (0.215, 0.35, -0.12)], [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], "hay")
    plate(m, round_(-0.02, 0.10, 0.40, 0.33, 14), -0.014, mix("wall2", "plum", 0.35))
    small_bus(m, -0.02, 0.06, 0.72, -0.028, mix("bus", "plum", 0.30), PAPER, DARK)
    for i, (a, b) in enumerate(((-0.40, 0.36), (-0.38, 0.22), (-0.40, 0.05))):
        stroke(m, [(a, -0.36 - i * 0.11), (b, -0.37 - i * 0.11)], 0.045, -0.014, "plum")
    m.pop()
    m.part("Weeds_wind")
    for x, z, s in ((-2.3, -0.42, 0.36), (-1.2, -0.38, 0.22), (1.75, -0.40, 0.30), (2.9, -0.2, 0.36), (-3.0, 0.3, 0.3)):
        tuft(m, x, z, s, 6)
    m.part("Broken_Wall_a")
    m.split(1.2)
    m.occlude(reach=0.9, strength=0.5, rays=20, ground=0.0)
    return m


def Broken_Wall_b():
    """Only its foot is left, lower than your knee: here the wall once went on. No place to hide, and it does not look like one."""
    m = Model("Broken_Wall_b", 8)
    x = -1.9
    for i, w in enumerate((0.72, 0.55, 0.80, 0.0, 0.62, 0.74)):
        if w:
            h = (0.26, 0.17, 0.30, 0, 0.14, 0.22)[i]
            m.box((x + w / 2, h / 2 - 0.06, m.r(-0.05, 0.05)), (w - 0.03, h + 0.12, 0.58), "stone", rot=(m.r(-3, 3), m.r(-5, 5), m.r(-3, 3)), bevel=0.06, crooked=0.04, vary=0.1)
        x += w or 0.5
    for x, z, s in ((-1.4, -0.75, 0.26), (0.15, 0.62, 0.30), (1.7, -0.6, 0.22), (0.2, -0.3, 0.18)):
        m.box((x, s * 0.25, z), (s * 1.4, s * 0.7, s), "stone2", rot=(6, x * 70, 9), bevel=0.04, crooked=0.04, vary=0.1)
    m.part("Weeds_wind"), tuft(m, 0.22, 0.05, 0.42, 9), tuft(m, -0.85, -0.4, 0.3, 6), tuft(m, 1.95, 0.2, 0.34, 6), m.part("Broken_Wall_b")
    m.occlude(reach=0.7, strength=0.5, rays=20, ground=0.0)
    return m


# ---------------------------------------------------------------- the car: a round old van on four piles of bricks. Somebody slept in it
def Car():
    m = Model("Car", 6)
    top, low, trim = mix("wall2", "metal", 0.35), "plum", "hay"
    # the back part is a shell, so you look into it
    for s in (-1, 1):
        m.box((s * 0.965, 1.42, -0.40), (0.17, 1.98, 3.20), top, bevel=0.05, crooked=0.012, vary=0.02)
        m.box((s * 1.00, 0.76, -0.40), (0.16, 0.78, 3.22), low, bevel=0.045, crooked=0.012, vary=0.02)
        m.box((s * 1.045, 1.17, -0.40), (0.09, 0.09, 3.16), trim, bevel=0.025, crooked=0.008)
    m.box((0, 2.34, -0.40), (2.10, 0.25, 3.24), top, bevel=0.11, segments=2, crooked=0.015, vary=0.02)
    m.box((0, 0.47, -0.40), (1.80, 0.24, 3.16), low, bevel=0.03)
    m.box((0, 1.40, 0.10), (1.80, 1.66, 2.16), DARK, bevel=0, crooked=0)
    # the nose
    m.box((0, 0.93, 1.84), (1.66, 1.14, 1.32), low, bevel=0.20, segments=2, crooked=0.02, vary=0.02)
    m.ball((0, 1.42, 1.72), (0.62, 0.20, 0.74), low, detail=2, vary=0.02)
    for s in (-1, 1):
        m.ball((s * 0.82, 0.98, 1.76), (0.27, 0.46, 0.80), low, detail=2, vary=0.02)
        m.box((s * 0.80, 0.56, 1.84), (0.36, 0.36, 1.20), low, bevel=0.08, crooked=0.02, vary=0.02)
    m.push((0, 0, 0), (0, 180, 0))  # what you see from the front
    for i in range(5):
        m.box((0, 0.66 + i * 0.13, -2.515), (0.72 - 0.05 * i, 0.055, 0.06), "metal", bevel=0.012, crooked=0.006)
    plate(m, [(-0.40, 0.58), (0.40, 0.58), (0.30, 1.28), (-0.30, 1.28)], -2.500, DARK)
    for s in (-1, 1):
        m.lathe((s * 0.76, 1.02, -2.46), [(0.21, 0), (0.24, 0.09), (0.17, 0.13)], "metal", sides=10, rot=(-90, 0, 0))
        if s > 0:
            m.lathe((s * 0.76, 1.02, -2.58), [(0.165, 0), (0.10, 0.07), (0, 0.09)], trim, sides=10, rot=(-90, 0, 0))
        else:  # one eye is gone, its wire hangs out
            m.lathe((s * 0.76, 1.02, -2.585), [(0.15, 0), (0.15, 0.005)], DARK, sides=10, rot=(-90, 0, 0))
            tube(m, [(s * 0.76, 1.0, -2.55), (s * 0.78, 0.92, -2.68), (s * 0.74, 0.76, -2.70), (s * 0.70, 0.70, -2.66)], 0.022, DARK, sides=4)
    m.log((-1.02, 0.50, -2.60), (0.98, 0.34, -2.66), 0.095, "metal", sides=6, bevel=0.03, rings=2, bend=-0.04)
    # windscreen in two halves, one is cracked
    m.box((0, 1.90, -1.20), (1.86, 0.86, 0.10), top, bevel=0.03)
    for s in (-1, 1):
        plate(m, [(s * 0.06 if s > 0 else -0.84, 1.62), (0.84 if s > 0 else -0.06, 1.62), (0.80 if s > 0 else -0.06, 2.20), (0.06 if s > 0 else -0.80, 2.20)], -1.27, mix("shadow", "water", 0.25))
    for a, b in (((0.42, 1.90), (0.12, 2.12)), ((0.42, 1.90), (0.70, 2.10)), ((0.42, 1.90), (0.76, 1.78)), ((0.42, 1.90), (0.30, 1.66))):
        stroke(m, [a, ((a[0] + b[0]) / 2 + 0.03, (a[1] + b[1]) / 2 - 0.03), b], 0.02, -1.285, "metal")
    m.log((-0.5, 1.60, -1.30), (-0.2, 1.78, -1.31), 0.018, DARK, sides=4, bevel=0)
    m.pop()
    # sides: a door, a window, two empty wheel holes with bare hubs
    for s in (-1, 1):
        m.push((0, 0, 0), (0, -90 * s, 0))
        k = lambda z: z * s  # along the car
        plate(m, [(k(0.30), 1.52), (k(1.02), 1.52), (k(0.92), 2.12), (k(0.30), 2.12)][::s], -1.075, mix("shadow", "water", 0.2), deep=0.03)
        for a, b in (((0.24, 1.46), (1.10, 1.46)), ((0.24, 2.18), (0.98, 2.18)), ((0.24, 1.46), (0.24, 2.18)), ((1.10, 1.46), (0.98, 2.18))):
            stroke(m, [(k(a[0]), a[1]), (k(b[0]), b[1])], 0.07, -1.085, trim, deep=0.05)
        m.box((k(0.40), 1.30, -1.09), (0.18, 0.05, 0.06), "metal", bevel=0.015)
        for z in (-1.20, 1.66):
            plate(m, [(k(z) + math.cos(t * math.pi / 8) * 0.47, 0.42 + math.sin(t * math.pi / 8) * 0.47) for t in range(9)], -1.105, DARK, deep=0.10)
            tube(m, [(k(z) + math.cos(t * math.pi / 7) * 0.53, 0.42 + math.sin(t * math.pi / 7) * 0.53, -1.09) for t in range(8)], 0.075, low, sides=5)
            m.lathe((k(z), 0.55, -1.09), [(0.20, 0), (0.20, 0.05), (0.08, 0.06), (0.06, 0.13)], "metal", sides=8, rot=(-90, 0, 0))
        for x, y, a, b in ((-1.75, 0.62, 0.22, 0.14), (0.42, 0.55, 0.30, 0.10), (-0.35, 1.75, 0.12, 0.09), (1.05, 1.02, 0.12, 0.10)):
            plate(m, rag(m, k(x), y, a, b), -1.092, "rust", deep=0.02)
        m.pop()
    # bricks and beams under it: the wheels were the only thing of value
    for x, z in ((-0.72, -1.25), (0.74, -1.20), (-0.70, 1.70), (0.70, 1.62)):
        for i in range(3):
            m.box((x + m.r(-0.03, 0.03), 0.055 + i * 0.125, z + m.r(-0.03, 0.03)), (0.44, 0.115, 0.30) if i % 2 else (0.32, 0.115, 0.46), "rust" if i != 1 else "stone", rot=(0, m.r(-9, 9), 0), bevel=0.02, crooked=0.012, vary=0.12)
    m.box((0, 0.13, -0.3), (1.7, 0.30, 2.6), DARK, bevel=0, crooked=0)
    # back doors: one lies against the side, one has fallen down
    def door():
        m.box((0.45, 0, 0), (0.90, 1.78, 0.09), top, bevel=0.03, crooked=0.012)
        m.box((0.45, -0.52, -0.02), (0.88, 0.70, 0.09), low, bevel=0.03)
        m.box((0.45, 0.40, -0.045), (0.56, 0.50, 0.03), DARK, bevel=0)
        m.box((0.12, -0.06, -0.07), (0.05, 0.22, 0.05), "metal", bevel=0.012)
    m.push((-1.10, 1.42, -1.98), (0, -87, 0)), door(), m.pop()
    m.push((1.02, 0.09, -2.42), (84, 28, 0)), door(), m.pop()
    # who slept here: a blanket, a pillow, and a picture of the family on the wall
    m.box((0.02, 0.66, -1.44), (1.62, 0.16, 0.86), "hay", bevel=0.05, crooked=0.03)
    m.box((0.22, 0.79, -1.46), (1.18, 0.14, 0.84), mix("plum", "wall2", 0.35), bevel=0.05, crooked=0.05, rot=(0, 4, 2))
    m.box((0.26, 0.88, -1.62), (0.90, 0.10, 0.44), mix("plum", "wall2", 0.6), bevel=0.04, crooked=0.05, rot=(0, -7, -3))
    m.ball((-0.60, 0.84, -1.42), (0.20, 0.11, 0.28), TARP, detail=1, lumps=0.2)
    m.push((-0.30, 1.62, -0.99), (0, 0, 5))
    plate(m, [(-0.24, -0.19), (0.24, -0.19), (0.24, 0.19), (-0.24, 0.19)], 0, PAPER)
    for x, h, w in ((-0.13, 0.20, 0.05), (0.0, 0.17, 0.045), (0.11, 0.09, 0.035)):
        plate(m, round_(x, -0.15 + h / 2, w, h / 2, 8), -0.012, "plum")
        for e in (-1, 1):
            stroke(m, [(x + e * w * 0.5, -0.17 + h), (x + e * w * 0.9, -0.10 + h)], 0.02, -0.012, "plum")
    m.pop()
    for s in (-1, 1):  # the rack on the roof is empty: they took what was on it
        m.log((s * 0.80, 2.56, -1.80), (s * 0.80, 2.56, 0.90), 0.045, "metal", sides=5, bevel=0)
        for z in (-1.5, -0.4, 0.7):
            m.box((s * 0.80, 2.50, z), (0.07, 0.12, 0.07), "metal", bevel=0, crooked=0)
    for z in (-1.60, -0.75, 0.05):
        m.log((-0.82, 2.57, z), (0.82, 2.57, z + m.r(-0.06, 0.06)), 0.04, "metal", sides=5, bevel=0)
    m.split(1.4)
    m.occlude(reach=0.9, strength=0.5, rays=20, ground=0.0)
    return m


def Moving_Box_a():
    m = Model("Moving_Box_a", 2)
    m.box((0, 0.22, 0), (0.58, 0.44, 0.44), CARD, bevel=0.025, crooked=0.008)
    m.box((0, 0.443, 0), (0.09, 0.012, 0.46), mix("hay", "cloth", 0.3), bevel=0, crooked=0), m.box((0.02, 0.36, -0.224), (0.09, 0.17, 0.012), mix("hay", "cloth", 0.3), bevel=0, crooked=0)
    stroke(m, [(-0.16, 0.12), (-0.16, 0.34)], 0.025, -0.236, "plum"), stroke(m, [(-0.21, 0.28), (-0.16, 0.35), (-0.11, 0.28)], 0.025, -0.238, "plum")  # this side up
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


def Moving_Box_b():
    """Open, on its side. A cup and a frame without a picture have rolled out."""
    m = Model("Moving_Box_b", 3)
    c = mix(CARD, "wood2", 0.2)
    for at, size in (((0, 0.03, 0), (0.52, 0.05, 0.42)), ((0, 0.41, 0), (0.52, 0.05, 0.42)), ((0.245, 0.22, 0), (0.05, 0.40, 0.42)), ((-0.245, 0.22, 0), (0.05, 0.40, 0.42)), ((0, 0.22, 0.2), (0.50, 0.40, 0.04))):
        m.box(at, size, c, bevel=0.012, crooked=0.012)
    m.box((0, 0.22, 0.17), (0.42, 0.34, 0.01), DARK, bevel=0, crooked=0)
    m.box((0.02, 0.02, -0.32), (0.50, 0.03, 0.24), c, rot=(5, 3, 0), bevel=0.01, crooked=0.02), m.box((0, 0.50, -0.27), (0.50, 0.03, 0.22), c, rot=(38, 0, 0), bevel=0.01, crooked=0.02)
    m.lathe((0.34, 0.07, -0.52), [(0.05, 0), (0.07, 0.02), (0.075, 0.13), (0.055, 0.13), (0.05, 0.03)], "stone2", sides=8, rot=(80, 40, 0))
    m.push((-0.22, 0.03, -0.58), (0, 24, 0))
    for at, size in (((0, 0, -0.12), (0.30, 0.04, 0.05)), ((0, 0, 0.12), (0.30, 0.04, 0.05)), ((-0.13, 0, 0), (0.05, 0.04, 0.24)), ((0.13, 0, 0), (0.05, 0.04, 0.24))):
        m.box(at, size, OLD, bevel=0.01, crooked=0.004)
    m.pop()
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


# ---------------------------------------------------------------- the petrol station
STATION = mix("wall", "wall2", 0.4)


def rounded(w, d, r, n=4):
    """A rectangle with round corners, seen from above."""
    out = []
    for cx, cz, a0 in ((w / 2 - r, d / 2 - r, 0), (-w / 2 + r, d / 2 - r, 90), (-w / 2 + r, -d / 2 + r, 180), (w / 2 - r, -d / 2 + r, 270)):
        for i in range(n + 1):
            a = math.radians(a0 + 90 * i / n)
            out.append((cx + math.cos(a) * r, cz + math.sin(a) * r))
    return out


def lying(m, pts, y0, y1, color, bevel=0.0, **more):
    """An outline (x, z) with a thickness: slabs, roofs, islands."""
    n = len(pts)
    verts = [(x, y0, z) for x, z in pts] + [(x, y1, z) for x, z in pts]
    faces = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(i, n + i, n + (i + 1) % n, (i + 1) % n) for i in range(n)]
    return m.add(verts, faces, color, bevel=bevel, **more)


def Petrol_Station():
    """A roof like a big hat on four thick pillars, and the island for the pumps. One corner is broken."""
    m = Model("Petrol_Station", 14)
    lying(m, rounded(8.40, 8.40, 0.8), 4.02, 4.50, STATION, bevel=0.10, vary=0.02)
    lying(m, rounded(8.62, 8.62, 0.9), 4.10, 4.36, OLD, bevel=0.05, vary=0.02)
    lying(m, rounded(8.0, 8.0, 0.7), 3.90, 4.06, mix("wall2", "rock", 0.5), bevel=0.04)
    for i in (-2.3, 0.4, 2.6):  # seams of the sheets on top, one of them was mended
        m.box((i, 4.50, 0), (0.14, 0.05, 8.1), "wall2", bevel=0, crooked=0.01)
    m.box((1.5, 4.505, -1.9), (1.7, 0.05, 1.2), OLD, rot=(0, 7, 0), bevel=0.015, crooked=0.02)
    for i in range(-1, 2):  # boards below the roof
        m.box((i * 2.6, 3.90, 0), (0.20, 0.14, 7.4), BEAM, bevel=0.03)
    # the paint has come off the edge, and a piece of it hangs
    for face, x, w in ((0, -1.2, 0.5), (0, 2.6, 0.35), (90, 1.6, 0.6), (-90, -2.0, 0.45), (180, 0.8, 0.5)):
        m.push((0, 0, 0), (0, face, 0)), plate(m, rag(m, x, 4.21, w, 0.10), -4.325, STATION, deep=0.02), m.pop()
    m.box((3.55, 3.98, -4.32), (1.35, 0.24, 0.07), OLD, rot=(0, 0, -24), bevel=0.03, crooked=0.02)
    for x, z in ((-2.8, -2.8), (2.8, -2.8), (-2.8, 2.8), (2.8, 2.8)):
        m.lathe((x, 0, z), [(0.34, -0.25), (0.34, 0.16), (0.24, 0.26), (0.21, 1.6), (0.21, 3.2), (0.30, 3.62), (0.52, 3.92)], "stone2", sides=10, wobble=0.02, foot=0.25)
        m.lathe((x, 0, z), [(0.235, 1.08), (0.235, 1.30)], OLD, sides=10)
    m.lathe((2.8, 0, -2.8), [(0.232, 1.42), (0.232, 1.50)], OLD, sides=10)
    lying(m, rounded(2.20, 6.0, 0.55), -0.30, 0.20, "stone", bevel=0.06)
    lying(m, rounded(2.32, 6.12, 0.6), -0.30, 0.07, "rock", bevel=0.04)
    # lamps under the roof: one is still in its place, one hangs on its cable
    m.lathe((0, 3.70, 1.5), [(0.36, 0.0), (0.42, 0.06), (0.20, 0.20), (0.06, 0.26)], "metal", sides=10), m.lathe((0, 3.695, 1.5), [(0.29, 0), (0.29, 0.02)], DARK, sides=10)
    tube(m, [(0, 3.92, -1.6), (0.05, 3.6, -1.62), (0.02, 3.2, -1.55)], 0.03, DARK, sides=4)
    m.lathe((0.02, 2.96, -1.55), [(0.34, 0.0), (0.40, 0.06), (0.19, 0.19), (0.06, 0.26)], "metal", sides=10, rot=(8, 0, 21))
    # an oil can and a bucket for the windows, left on the island
    m.lathe((0.62, 0.20, -2.45), [(0.15, 0), (0.15, 0.30), (0.05, 0.40), (0.04, 0.50)], "rust", sides=8, bevel=0.0)
    m.lathe((-0.55, 0.20, 2.5), [(0.13, 0), (0.18, 0.28), (0.15, 0.28), (0.12, 0.05)], "metal", sides=9)
    m.split(2.0)
    m.occlude(reach=1.4, strength=0.5, rays=20, ground=0.0)
    return m


def pump(name, seed, color, broken):
    """1.1 x 1.95 x 0.8 m, with a round face. The needle stands on empty."""
    m = Model(name, seed)
    n = 9
    arch = lambda w, foot, r: [(-w, foot), (w, foot)] + [(math.cos(math.pi * i / n) * w, r + math.sin(math.pi * i / n) * w) for i in range(n + 1)]
    m.push((0, 0, 0), (0, 0, 1.5 if broken else -1))
    plate(m, arch(0.52, 0.10, 1.38), -0.36, color, deep=0.72, bevel=0.07, vary=0.02, facevary=0.02)
    m.box((0, 0.16, 0), (1.14, 0.22, 0.84), "metal", bevel=0.05, crooked=0.02)
    m.box((0, 0.74, 0), (1.10, 0.10, 0.80), "metal", bevel=0.03, crooked=0.01)
    for f in (0, 180):
        m.push((0, 0, 0), (0, f, 0))
        m.lathe((0, 1.38, -0.355), [(0.40, 0), (0.42, 0.05), (0.33, 0.08)], "metal", sides=14, rot=(-90, 0, 0))
        plate(m, round_(0, 1.38, 0.335, 0.335, 14), -0.436, "hay", deep=0.03)
        for i in range(5):
            a = math.radians(205 - i * 57)
            stroke(m, [(math.cos(a) * 0.24, 1.38 + math.sin(a) * 0.24), (math.cos(a) * 0.29, 1.38 + math.sin(a) * 0.29)], 0.035, -0.448, "plum")
        stroke(m, [(0.03, 1.40), (-0.20, 1.27)], 0.04, -0.460, "rust"), plate(m, round_(0, 1.38, 0.05, 0.05, 8), -0.468, "metal")
        if broken and f == 0:
            for b in ((-0.18, 1.62), (0.16, 1.60), (0.28, 1.36)):
                stroke(m, [(0.05, 1.42), ((0.05 + b[0]) / 2 + 0.03, 1.50), b], 0.016, -0.455, "rock")
        plate(m, rag(m, -0.22 if f else 0.24, 0.40, 0.16, 0.10), -0.372, FLAKE)
        m.box((0, 0.91, -0.37), (0.62, 0.05, 0.04), "metal", bevel=0.0)
        m.pop()
    # the glass ball on its head: dead, or in pieces
    m.lathe((0, 1.86, 0), [(0.18, 0), (0.18, 0.08), (0.13, 0.10)], "metal", sides=10)
    if broken:
        for i in range(3):
            a = i * 2.1 + 0.3
            m.add([(math.cos(a) * 0.12, 1.94, math.sin(a) * 0.12), (math.cos(a + 0.9) * 0.12, 1.94, math.sin(a + 0.9) * 0.12), (math.cos(a + 0.4) * 0.20, 2.06 + 0.05 * i, math.sin(a + 0.4) * 0.20), (math.cos(a + 0.4) * 0.10, 1.96, math.sin(a + 0.4) * 0.10)], [(0, 1, 2), (0, 2, 3), (1, 3, 2), (0, 3, 1)], TARP)
    else:
        m.ball((0, 2.12, 0), (0.24, 0.24, 0.24), "wall", detail=2)
    m.pop()
    m.box((0.57, 1.02, -0.05), (0.10, 0.30, 0.20), "metal", bevel=0.025)
    if broken:  # the hose lies on the ground, as if somebody ran away in the middle of it
        tube(m, [(0.56, 0.62, 0.1), (0.70, 0.56, 0.08), (0.80, 0.28, 0.0), (0.92, 0.06, -0.12), (1.25, 0.05, -0.30), (1.45, 0.05, -0.08), (1.30, 0.05, 0.22), (1.55, 0.05, 0.42), (1.86, 0.06, 0.34)], 0.045, DARK, sides=6)
        m.push((1.98, 0.06, 0.29), (0, 100, 0))
    else:
        tube(m, [(0.56, 0.58, 0.18), (0.68, 0.42, 0.18), (0.74, 0.26, 0.10), (0.74, 0.30, -0.02), (0.72, 0.60, -0.06), (0.70, 0.92, -0.05)], 0.045, DARK, sides=6)
        m.push((0.68, 1.02, -0.05), (-80, 0, 0))
    m.box((0, 0, 0), (0.09, 0.12, 0.26), "metal", bevel=0.025), m.log((0, 0.02, 0.10), (0, -0.04, 0.34), 0.03, "metal", sides=5, bevel=0)
    m.pop()
    m.occlude(reach=0.7, strength=0.5, rays=20, ground=0.2)
    return m


def Petrol_Pump_a(): return pump("Petrol_Pump_a", 3, "rust", False)
def Petrol_Pump_b(): return pump("Petrol_Pump_b", 8, "plum", True)


def Petrol_Shop():
    """The little shop. Its front looks to +x. The door hangs on one hinge, boards over the window, dark behind."""
    m = Model("Petrol_Shop", 17)
    m.box((0, 1.2, 0), (4.0, 4.4, 7.2), STATION, bevel=0.10, segments=2, crooked=0.02, vary=0.02, tone=lambda p, n: mix(STATION, "#6d4f9c", 0.5) if p.y < 0.6 and abs(n.y) < 0.5 else None)
    for i in range(9):  # stones at the foot, on the two sides you can see
        z = -3.3 + i * 0.82
        if not 0.9 < z < 2.3:
            m.box((2.03, 0.10, z + m.r(-0.08, 0.08)), (0.26, m.r(0.36, 0.52), 0.76), "stone", bevel=0.05, crooked=0.03, vary=0.1)
    for i in range(5):
        m.box((-1.7 + i * 0.84, 0.10, -3.63), (0.78, m.r(0.36, 0.52), 0.26), "stone", bevel=0.05, crooked=0.03, vary=0.1)
    # flat roof with a thick bent edge
    lying(m, rounded(4.80, 8.0, 0.35, 2), 3.40, 3.62, "roof2", bevel=0.05)
    for z in range(6):
        m.box((0, 3.68, -3.32 + z * 1.33), (4.70, 0.13, 1.30), "roof" if z % 2 else mix("roof", "roof2", 0.6), rot=(m.r(-1, 1), 0, m.r(-1, 1)), bevel=0.04, crooked=0.02, vary=0.08)
    m.box((2.40, 3.52, 0.0), (0.16, 0.42, 8.06), "roof2", bevel=0.05, crooked=0.03), m.box((0, 3.52, -4.0), (4.86, 0.42, 0.16), "roof2", bevel=0.05, crooked=0.03)
    m.lathe((-0.9, 3.7, 1.8), [(0.17, 0), (0.17, 0.55), (0.26, 0.60), (0.20, 0.76)], "metal", sides=8)
    m.push((2.0, 0, 0), (0, -90, 0))  # now x runs along the front, -z looks out of it. x = z of the shop
    plate(m, [(-2.80, 1.06), (-0.40, 1.06), (-0.40, 2.42), (-2.80, 2.42)], -0.012, DARK)
    for x, tall in ((-2.55, 0.42), (-2.2, 0.55), (-1.05, 0.34)):  # tins that nobody bought
        plate(m, [(x - 0.12, 1.06), (x + 0.12, 1.06), (x + 0.12, 1.06 + tall), (x - 0.12, 1.06 + tall)], -0.024, mix(DARK, "rock2", 0.45))
    for x0, y0, w, h in ((-1.60, 2.50, 2.70, 0.20), (-1.60, 0.98, 2.80, 0.22), (-2.88, 1.74, 0.19, 1.5), (-0.32, 1.74, 0.19, 1.5), (-1.60, 1.74, 0.11, 1.36)):
        m.box((x0, y0, -0.06), (w, h, 0.22), "plum", bevel=0.045, crooked=0.012)
    m.box((-1.75, 1.62, -0.19), (2.55, 0.24, 0.07), BOARD, rot=(0, 0, 13), bevel=0.025, crooked=0.015), m.box((-1.45, 1.98, -0.23), (2.50, 0.22, 0.07), mix(BOARD, "hay", 0.4), rot=(0, 0, -9), bevel=0.025, crooked=0.015)
    # a torn blind over the window
    for i in range(7):
        long = (0.62, 0.58, 0.62, 0.34, 0.16, 0.55, 0.62)[i]
        x = -2.95 + i * 0.385
        v = [(x, 2.92, -0.05), (x + 0.385, 2.92, -0.05), (x + 0.385, 2.92 - long * 0.62, -0.05 - long * 0.95), (x, 2.92 - long * 0.62 - m.r(0, 0.03), -0.05 - long * 0.95)]
        m.add(v + [(p[0], p[1] - 0.04, p[2]) for p in v], [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "plum" if i % 2 else "hay", vary=0.04)
    # the way in: black, and the door hangs in front of it
    plate(m, [(1.0, -0.05), (2.2, -0.05), (2.2, 2.35), (1.0, 2.35)], -0.012, DARK)
    for x0, y0, w, h in ((1.60, 2.44, 1.56, 0.20), (0.92, 1.15, 0.18, 2.4), (2.28, 1.15, 0.18, 2.4)):
        m.box((x0, y0, -0.05), (w, h, 0.22), "plum", bevel=0.045, crooked=0.012)
    m.push((2.22, 0.02, -0.12), (0, 122, -5))
    m.planks(-1.12, 0.0, 0.0, 2.24, 0, BOARD, 4, thick=0.09), m.box((-0.56, 0.45, -0.07), (1.05, 0.14, 0.06), BEAM, bevel=0.02), m.box((-0.56, 1.80, -0.07), (1.05, 0.14, 0.06), BEAM, bevel=0.02)
    m.pop()
    m.box((1.60, 0.02, -0.36), (1.6, 0.16, 0.6), "stone", bevel=0.05, crooked=0.03)
    m.pop()
    # the wall you see first: a drop that smiled once, painted by hand
    m.push((0.15, 1.95, -3.615))
    plate(m, [(0.0, 1.05), (0.22, 0.62), (0.50, 0.18), (0.62, -0.20), (0.52, -0.58), (0.24, -0.82), (-0.10, -0.86), (-0.42, -0.72), (-0.60, -0.36), (-0.56, 0.04), (-0.34, 0.42)], 0, mix("rust", "wall", 0.30), deep=0.03)
    plate(m, round_(-0.22, -0.10, 0.07, 0.11, 8), -0.014, "plum"), plate(m, round_(0.20, -0.08, 0.07, 0.11, 8), -0.014, "plum")
    stroke(m, [(-0.28, -0.40), (-0.12, -0.52), (0.10, -0.52), (0.28, -0.38)], 0.06, -0.014, "plum")
    for x, y, a, b in ((0.34, 0.12, 0.17, 0.26), (-0.42, -0.62, 0.20, 0.13), (0.10, 0.74, 0.10, 0.12)):
        plate(m, rag(m, x, y, a, b), -0.016, STATION)
    m.pop()
    m.split(1.8)
    m.occlude(reach=1.3, strength=0.5, rays=20, ground=0.0)
    return m


def Old_Bench():
    """0.6 x 0.46 x 2 m, it looks to +x. One board is missing, a hat lies on it."""
    m = Model("Old_Bench", 5)
    for z in (-0.78, 0.74):
        m.box((0, 0.20, z), (0.50, 0.42, 0.14), "metal", bevel=0.04, crooked=0.02), m.box((-0.27, 0.62, z), (0.10, 0.62, 0.12), "metal", rot=(0, 0, 9), bevel=0.03)
    for i, x in enumerate((-0.20, 0.0, 0.20)):
        m.box((x, 0.43, 0.0 if i != 1 else -0.42), (0.17, 0.07, 2.0 if i != 1 else 1.15), BOARD, rot=(0, m.r(-1, 1), 0), bevel=0.02, crooked=0.012, vary=0.1)
    for y in (0.62, 0.84):
        m.box((-0.27 - (y - 0.6) * 0.16, y, 0), (0.06, 0.16, 2.0), BOARD, rot=(m.r(-1, 1), 0, 9), bevel=0.02, crooked=0.012, vary=0.1)
    m.lathe((0.04, 0.465, 0.45), [(0.21, 0), (0.21, 0.02), (0.125, 0.03), (0.13, 0.10), (0.09, 0.15)], "plum", sides=9, rot=(0, 0, 4))
    m.occlude(reach=0.6, strength=0.5, rays=16, ground=0.0)
    return m


def letter(m, which, x, y, h, z, color, deep=0.10):
    w, t = h * 0.60, h * 0.22
    B = lambda cx, cy, sx, sy: m.box((x + cx * w, y + cy * h, z), (sx * w, sy * h, deep), color, bevel=0.03, crooked=0.01, vary=0.06)
    k = t / w
    if which in "FEL":
        B(-0.5 + k / 2, 0, k, 1.0)
    if which in "FE":
        B(0.08, 0.5 - 0.11, 0.84, 0.22), B(0.02, 0.02, 0.62, 0.20)
    if which in "EL":
        B(0.08, -0.5 + 0.11, 0.84, 0.22)
    if which == "U":
        B(-0.5 + k / 2, 0.08, k, 0.84), B(0.5 - k / 2, 0.08, k, 0.84), B(0, -0.5 + 0.12, 0.86, 0.24)


def Petrol_Sign():
    """FU_L. The E has fallen down. The pole stands at (0, 0, 0)."""
    m = Model("Petrol_Sign", 12)
    m.lathe((0, 0, 0), [(0.42, -0.2), (0.42, 0.14), (0.26, 0.30), (0.21, 1.0), (0.18, 5.4)], "metal", sides=9, wobble=0.02, foot=0.2)
    m.push((0, 6.1, 0), (0, 0, -3.5))
    m.box((0, 0, 0.02), (3.62, 1.84, 0.22), OLD, bevel=0.07, crooked=0.03, vary=0.02)
    for x, y, w, h in ((0, 0.90, 3.76, 0.16), (0, -0.90, 3.76, 0.16), (-1.82, 0, 0.16, 1.9), (1.82, 0, 0.16, 1.9)):
        m.box((x, y, 0), (w, h, 0.34), "metal", bevel=0.04, crooked=0.02)
    for x, w in ((-1.31, "F"), (-0.45, "U"), (1.31, "L")):
        m.push((x, 0, -0.14), (0, 0, m.r(-3, 3))), letter(m, w, 0, 0, 1.02, 0, "wall"), m.pop()
    for x, y in ((0.24, 0.40), (0.24, -0.40), (0.62, 0.40), (0.50, 0.0)):  # where the E was: four holes
        m.box((x, y, -0.11), (0.07, 0.07, 0.03), DARK, bevel=0, crooked=0)
    plate(m, rag(m, 0.95, -0.55, 0.36, 0.16), -0.105, FLAKE), plate(m, rag(m, -1.4, 0.68, 0.28, 0.12), -0.105, FLAKE)
    m.pop()
    m.box((-0.62, 5.0, 0), (0.12, 0.9, 0.12), "metal", rot=(0, 0, 52), bevel=0.02), m.box((0.62, 5.0, 0), (0.12, 0.9, 0.12), "metal", rot=(0, 0, -52), bevel=0.02)
    m.split(1.6)
    m.occlude(reach=0.9, strength=0.45, rays=20, ground=0.0)
    return m


def Letter_E():
    """It lies where it fell. Flat, you run over it."""
    m = Model("Letter_E", 2)
    m.push((0, 0.05, 0), (86, 0, 4)), letter(m, "E", 0, 0, 1.02, 0, "wall"), m.pop()
    m.occlude(reach=0.4, strength=0.4, rays=16, ground=0.0)
    return m


# ---------------------------------------------------------------- somebody was still talking
def Phone_Box():
    """1.05 x 2.5 x 1.05 m. Closed on three sides, open to -z. The receiver is a part of its own and swings."""
    m = Model("Phone_Box", 9)
    c, d = mix("plum", "rust", 0.25), mix("plum", "wall2", 0.35)
    m.box((0, 1.20, 0.08), (0.84, 2.36, 0.72), DARK, bevel=0, crooked=0)
    m.box((0, 0.06, 0), (1.12, 0.22, 1.12), "stone", bevel=0.05, crooked=0.02)
    for sx in (-1, 1):
        for sz in (-1, 1):
            m.box((sx * 0.455, 1.24, sz * 0.455), (0.17, 2.36, 0.17), c, bevel=0.04, crooked=0.012, vary=0.03)
    for f in (90, 180, 270):  # the panes are gone: boards and old papers
        m.push((0, 0, 0), (0, f, 0))
        m.box((0, 0.46, -0.46), (0.78, 0.62, 0.08), c, bevel=0.03), m.box((0, 0.86, -0.47), (0.80, 0.12, 0.12), d, bevel=0.03), m.box((0, 2.29, -0.47), (0.80, 0.26, 0.12), c, bevel=0.03)
        m.planks(-0.38, 0.38, 0.92, 2.16, -0.45, BOARD, 3, thick=0.06)
        m.pop()
    m.push((0, 0, 0), (0, 90, 0)), m.push((0.05, 1.56, -0.50), (0, 0, 6)), plate(m, [(-0.24, -0.30), (0.24, -0.30), (0.22, 0.30), (-0.24, 0.28)], 0, PAPER), small_bus(m, 0, 0.05, 0.36, -0.013, mix("bus", "plum", 0.35), PAPER, DARK), m.pop(), m.pop()
    m.box((0, 2.27, -0.47), (0.80, 0.30, 0.13), c, bevel=0.03, crooked=0.012)
    plate(m, round_(0, 2.24, 0.085, 0.085, 10), -0.55, "hay"), stroke(m, [(-0.03, 2.27), (0.03, 2.21)], 0.03, -0.562, "plum")
    m.box((0, 2.50, 0), (1.24, 0.17, 1.24), c, bevel=0.06, crooked=0.02)
    m.lathe((0, 2.57, 0), [(0.60, 0), (0.50, 0.12), (0.22, 0.20), (0, 0.22)], d, sides=8, rot=(0, 22.5, 0))
    # inside: the telephone, a shelf, a book that somebody opened
    m.box((0.05, 1.62, -0.28), (0.40, 0.50, 0.14), "metal", bevel=0.04, crooked=0.01)
    m.lathe((0.05, 1.56, -0.35), [(0.13, 0), (0.12, 0.04), (0.05, 0.05)], "hay", sides=10, rot=(-90, 0, 0))
    m.box((0.05, 1.84, -0.37), (0.30, 0.06, 0.10), IRON, bevel=0.015)
    m.box((0.02, 0.98, -0.34), (0.74, 0.06, 0.30), BOARD, bevel=0.02)
    m.box((0.20, 1.03, -0.36), (0.30, 0.05, 0.20), PAPER, rot=(0, 14, 0), bevel=0.012), m.box((0.20, 1.06, -0.36), (0.02, 0.02, 0.20), "plum", rot=(0, 14, 0), bevel=0)
    m.split(1.0)
    m.part("Receiver", (-0.24, 1.78, -0.46))
    pts = []
    for i in range(15):  # a cord with curls
        t = i / 14
        pts.append((-0.24 + 0.035 * math.cos(i * 2.2), 1.78 - 0.74 * t, -0.46 + 0.035 * math.sin(i * 2.2)))
    tube(m, pts, 0.017, IRON, sides=4)
    m.push((-0.24, 0.90, -0.46), (0, 0, 14))
    m.box((0, 0, 0), (0.075, 0.24, 0.07), "metal", bevel=0.02), m.box((0.035, 0.13, 0), (0.13, 0.09, 0.10), "metal", bevel=0.025), m.box((0.035, -0.13, 0), (0.13, 0.09, 0.10), "metal", bevel=0.025)
    m.pop(), m.part("Phone_Box")
    m.occlude(reach=0.8, strength=0.5, rays=20, ground=0.0, ignore=("Receiver",))
    return m


# ---------------------------------------------------------------- lamps, poles and wires
def lamp(name, seed, way, hood, glass=False):
    """way: the points of its bent neck. hood: (position, turn) of its hat."""
    m = Model(name, seed)
    m.lathe((0, 0, 0), [(0.30, -0.15), (0.30, 0.10), (0.20, 0.22), (0.17, 0.75), (0.12, 0.85)], IRON, sides=8, bevel=0.0, foot=0.2)
    m.box((0.0, 0.48, -0.15), (0.15, 0.28, 0.07), OLD, bevel=0.02)
    tube(m, way, 0.095, IRON, sides=7)
    m.push(*hood)
    m.lathe((0, -0.16, 0), [(0.40, 0.0), (0.44, 0.05), (0.27, 0.19), (0.12, 0.27), (0.10, 0.36)], OLD, sides=10)
    if glass:
        m.part("Lamp_glass"), m.ball((0, -0.17, 0), (0.24, 0.17, 0.24), "accent", detail=2, vary=0, glow=1.0), m.part(name)
    else:
        m.lathe((0, -0.158, 0), [(0.33, 0), (0.33, 0.01)], DARK, sides=10)
        m.ball((0, -0.17, 0), (0.17, 0.11, 0.17), "metal", detail=1)
    m.pop()
    m.occlude(reach=0.7, strength=0.45, rays=16, ground=0.0)
    return m


def Street_Lamp_a():
    return lamp("Street_Lamp_a", 3, [(0, 0.8, 0), (0.02, 2.4, 0), (-0.04, 4.0, 0.02), (0.06, 4.9, 0), (0.42, 5.32, 0), (0.95, 5.34, 0), (1.22, 5.18, 0)], ((1.25, 5.02, 0), (0, 0, 4)))


def Street_Lamp_b():
    """Something big walked past it."""
    return lamp("Street_Lamp_b", 5, [(0, 0.8, 0), (0.05, 1.8, 0.02), (0.22, 2.9, 0.06), (0.62, 3.8, 0.1), (1.18, 4.26, 0.14), (1.62, 4.10, 0.16), (1.84, 3.70, 0.16)], ((1.90, 3.52, 0.16), (0, 0, 17)))


def Street_Lamp_c():
    """The only one that still tries."""
    return lamp("Street_Lamp_c", 7, [(0, 0.8, 0), (-0.05, 2.2, 0), (-0.16, 3.7, -0.03), (-0.02, 4.7, -0.04), (0.36, 5.14, -0.04), (0.86, 5.12, -0.04), (1.12, 4.92, -0.04)], ((1.14, 4.77, -0.04), (0, 0, -5)), glass=True)


def Street_Lamp_d():
    """It lies beside the road. Lower than 0.3 m: nobody can hide behind it."""
    m = Model("Street_Lamp_d", 9)
    m.lathe((0, 0.0, 0), [(0.30, -0.12), (0.30, 0.10), (0.20, 0.16), (0.14, 0.18)], IRON, sides=8)
    tube(m, [(0.05, 0.12, 0.1), (0.08, 0.13, 0.45), (0.14, 0.10, 1.6), (0.10, 0.09, 3.0), (0.18, 0.09, 4.1), (0.46, 0.09, 4.62), (0.90, 0.10, 4.75)], 0.09, IRON, sides=7)
    m.box((0.98, 0.10, 4.80), (0.56, 0.18, 0.44), OLD, rot=(0, 24, 5), bevel=0.07, crooked=0.05)
    for x, z in ((1.35, 4.55), (1.22, 5.18), (1.52, 4.95)):
        m.add([(x, 0.0, z), (x + 0.13, 0.0, z + 0.03), (x + 0.05, 0.0, z + 0.13), (x + 0.07, 0.06, z + 0.05)], [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], TARP)
    m.part("Weeds_wind"), tuft(m, 0.3, 0.35, 0.3, 5), tuft(m, -0.1, 2.3, 0.28, 5), m.part("Street_Lamp_d")
    m.occlude(reach=0.5, strength=0.45, rays=16, ground=0.0)
    return m


def pole(m, tall, cross, tilt):
    """Local (0, 0, 0) is its foot. cross: height and width of every crossbar."""
    m.push((0, 0, 0), tilt)
    m.log((0, -0.3, 0), (0.05, tall, 0.02), 0.19, BEAM, 0.13, sides=7, bevel=0.03, rings=2, bend=0.06, cut="hay", foot=0.2)
    m.lathe((0, 0, 0), [(0.225, 0.75), (0.225, 0.95)], OLD, sides=8), m.lathe((0, 0, 0), [(0.18, tall - 1.25), (0.18, tall - 1.12)], OLD, sides=8)
    for y, w in cross:
        m.box((0.03, y, -0.17), (w, 0.17, 0.15), BEAM, rot=(0, 0, m.r(-4, 4)), bevel=0.035, crooked=0.02)
        for s in (-1, 1):
            m.lathe((s * (w / 2 - 0.14), y + 0.07, -0.17), [(0.05, 0), (0.09, 0.05), (0.05, 0.10), (0.085, 0.15), (0.03, 0.21)], "hay", sides=7)
    m.pop()


def Wire_Pole_a():
    m = Model("Wire_Pole_a", 3)
    pole(m, 6.6, ((6.0, 1.9), (5.2, 1.4)), (0, 0, -3))
    m.rock((0.38, 0.08, -0.2), (0.5, 0.36, 0.42), "rock", points=9), m.rock((-0.32, 0.05, 0.18), (0.4, 0.3, 0.4), "rock2", points=9)
    m.occlude(reach=0.8, strength=0.45, rays=16, ground=0.0)
    return m


def Wire_Pole_b():
    """It wants to fall and somebody has put a beam under it. Its wires are cut and hang to the ground."""
    m = Model("Wire_Pole_b", 6)
    pole(m, 6.2, ((5.6, 1.9),), (0, 0, 10))
    m.log((-1.75, -0.1, 0.05), (-0.52, 3.1, 0.02), 0.12, BOARD, sides=6, bevel=0.025, cut="hay")
    m.box((-1.85, 0.02, 0.05), (0.7, 0.16, 0.5), BOARD, rot=(0, 12, -6), bevel=0.03)
    for pts in ([(-0.18, 5.86, -0.17), (0.10, 4.6, -0.26), (0.16, 2.9, -0.32), (0.10, 1.3, -0.36), (0.26, 0.32, -0.44), (0.72, 0.04, -0.60), (1.2, 0.04, -0.42)], [(-1.72, 5.56, -0.17), (-1.86, 4.7, -0.2), (-1.82, 3.7, -0.24), (-1.98, 3.0, -0.3)]):
        tube(m, pts, 0.032, DARK, sides=5)
    m.occlude(reach=0.8, strength=0.45, rays=16, ground=0.0)
    return m


# The wires come out of the mountain and end at the second pole: there they are cut. The first pole stands at (0, 0, 0). Road.cs puts both poles where these numbers say.
WIRE_LINES = [
    ((-1.5, 7.2, -8.6), (-0.80, 6.14, -0.17), 0.9), ((-0.3, 7.5, -8.8), (0.98, 6.14, -0.17), 1.0),
    ((-0.80, 6.14, -0.17), (-1.62, 5.12, 18.83), 1.2), ((0.98, 6.14, -0.17), (-0.08, 5.42, 18.83), 1.0),
]


def Wires():
    m = Model("Wires", 1)
    for a, b, sag in WIRE_LINES:
        a, b = Vector(a), Vector(b)
        n = 12 if (b - a).length > 16 else 7
        tube(m, [tuple(a.lerp(b, i / n) - Vector((0, sag * 4 * (i / n) * (1 - i / n), 0))) for i in range(n + 1)], 0.035, DARK, sides=4)
    # old shoes on the wire: tied together and thrown up, before all this
    a, b, sag = WIRE_LINES[2]
    p = Vector(a).lerp(Vector(b), 0.42) - Vector((0, sag * 4 * 0.42 * 0.58, 0))
    for s, l in ((-1, 0.42), (1, 0.60)):
        tube(m, [tuple(p), tuple(p + Vector((s * 0.05, -l, s * 0.03)))], 0.015, "hay", sides=3)
        q = p + Vector((s * 0.05, -l - 0.06, s * 0.03))
        m.box(tuple(q), (0.11, 0.14, 0.13), OLD, bevel=0.03), m.box(tuple(q + Vector((0, -0.05, -0.11))), (0.11, 0.08, 0.18), OLD, bevel=0.03)
    return m


# ---------------------------------------------------------------- the family
def rabbit(m, x, y, s, fur, coat, z, wave=1, ears=1.0, smile=True):
    """Painted with the few shapes a sign painter needs. y: the ground under its feet."""
    P = lambda pts: [(x + a * s, y + b * s) for a, b in pts]
    for e in (-1, 1):  # ears hang to both sides
        plate(m, round_(x + e * 0.30 * s, y + (1.30 + 0.02 * ears) * s, 0.115 * s, 0.33 * s * ears, 10, e * 24), z, fur)
        plate(m, round_(x + e * 0.13 * s, y + 0.07 * s, 0.12 * s, 0.09 * s, 9), z, fur)
    plate(m, P([(-0.26, 0.10), (0.26, 0.10), (0.21, 0.62), (0.12, 0.84), (-0.12, 0.84), (-0.21, 0.62)]), z - 0.012, coat)
    stroke(m, P([(wave * 0.17, 0.70), (wave * 0.40, 0.86), (wave * 0.46, 1.08)]), 0.12 * s, z - 0.012, fur)
    stroke(m, P([(-wave * 0.18, 0.70), (-wave * 0.36, 0.48)]), 0.12 * s, z - 0.012, fur)
    plate(m, round_(x, y + 1.14 * s, 0.30 * s, 0.32 * s, 14), z - 0.024, fur)
    if smile:
        for e in (-1, 1):
            plate(m, round_(x + e * 0.115 * s, y + 1.18 * s, 0.035 * s, 0.05 * s, 7), z - 0.036, DARK)
        stroke(m, P([(-0.11, 1.05), (-0.04, 1.00), (0.04, 1.00), (0.11, 1.05)]), 0.032 * s, z - 0.036, DARK)


def Family_Sign():
    """5.2 x 3 m, 2.6 m above the ground. Everybody smiles. The face of the tallest one is scratched out."""
    m = Model("Family_Sign", 21)
    for x in (-1.75, 1.70):
        m.box((x, 2.55, 0.22), (0.34, 5.7, 0.32), BEAM, rot=(0, 0, 1.2 if x < 0 else -0.8), bevel=0.05, crooked=0.03, foot=0.2)
        m.log((x, 0.1, 1.55), (x, 2.7, 0.36), 0.13, BOARD, sides=6, bevel=0.03)
        m.rock((x + 0.12, 0.05, 0.1), (0.75, 0.40, 0.7), "rock", points=10)
    m.push((0, 4.10, 0), (0, 0, -1.6))
    y = -1.50
    for i, h in enumerate((0.42, 0.38, 0.44, 0.40, 0.46, 0.42, 0.48)):  # the boards behind the picture
        gone = i == 6
        m.box((-0.45 if gone else m.r(-0.05, 0.05), y + h / 2, 0.02), (4.35 if gone else 5.24, h - 0.02, 0.12), BOARD, bevel=0.03, crooked=0.02, vary=0.08)
        y += h
    sky, hill, hill2 = "wall", mix("grass2", "wall2", 0.45), mix("grass", "wall", 0.45)
    z = -0.062
    plate(m, [(-2.48, -1.36), (2.44, -1.34), (2.46, 0.55), (1.86, 0.98), (1.52, 1.34), (-2.46, 1.36)], z, sky)
    plate(m, [(-2.48, -1.36), (2.44, -1.34), (2.45, -0.30), (1.7, -0.02), (0.9, -0.24), (0.0, 0.10), (-1.1, -0.26), (-1.9, 0.02), (-2.48, -0.18)], z - 0.012, hill2)
    plate(m, [(-2.48, -1.36), (2.44, -1.34), (2.44, -0.86), (1.2, -0.70), (-0.4, -0.86), (-2.48, -0.72)], z - 0.024, hill)
    for x, hy, s in ((-2.05, -0.10, 0.44), (-1.52, -0.24, 0.36)):  # two houses on the hill, their windows are painted orange
        plate(m, [(x - 0.4 * s, hy), (x + 0.4 * s, hy), (x + 0.4 * s, hy + 0.6 * s), (x - 0.4 * s, hy + 0.6 * s)], z - 0.024, "wall2")
        plate(m, [(x - 0.55 * s, hy + 0.55 * s), (x + 0.55 * s, hy + 0.55 * s), (x + 0.08 * s, hy + 1.1 * s), (x - 0.08 * s, hy + 1.1 * s)], z - 0.036, "roof2")
        plate(m, [(x - 0.12 * s, hy + 0.16 * s), (x + 0.12 * s, hy + 0.16 * s), (x + 0.12 * s, hy + 0.42 * s), (x - 0.12 * s, hy + 0.42 * s)], z - 0.036, mix("accent", "wall2", 0.35))
    fur = [mix("cream", "wall", 0.55), "hay", mix("cream", "wall", 0.40), "rust"]
    rabbit(m, -0.62, -1.22, 1.42, fur[1], "plum", z - 0.040, wave=-1, ears=1.25, smile=False)
    rabbit(m, 0.62, -1.24, 1.16, fur[0], "rust", z - 0.040, wave=1)
    rabbit(m, 0.02, -1.26, 0.60, fur[2], "water", z - 0.090, wave=1)
    rabbit(m, 1.48, -1.22, 0.74, fur[3], "roof2", z - 0.040, wave=-1, ears=0.8)
    # scratched out, with force, by somebody who had to climb up here
    k, cx, cy = z - 0.090, -0.62, 0.40
    for a, b in (((-0.42, 0.30), (0.36, -0.34)), ((-0.36, -0.30), (0.44, 0.32)), ((-0.50, 0.06), (0.46, -0.10)), ((-0.30, 0.38), (0.10, -0.40)), ((-0.05, 0.42), (0.38, -0.12)), ((-0.46, -0.12), (0.20, 0.40)), ((-0.20, -0.36), (0.30, 0.10))):
        stroke(m, [(cx + a[0], cy + a[1]), (cx + (a[0] + b[0]) / 2 + m.r(-0.05, 0.05), cy + (a[1] + b[1]) / 2 + m.r(-0.05, 0.05)), (cx + b[0], cy + b[1])], m.r(0.05, 0.085), k, DARK)
        k -= 0.006
    # paper that comes off, and the frame
    for x, yy, a, b in ((2.0, -0.92, 0.32, 0.26), (-2.15, 1.02, 0.28, 0.24), (1.05, 0.98, 0.24, 0.16)):
        plate(m, rag(m, x, yy, a, b, 9), z - 0.055, BOARD)
    m.add([(2.46, 0.55, z), (1.52, 1.34, z), (1.62, 0.52, z - 0.26), (1.66, 0.56, z - 0.29)], [(0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0)], "hay")
    for x, yy, w, h in ((0, -1.52, 5.4, 0.16), (-2.62, -0.05, 0.16, 2.98), (2.62, -0.35, 0.16, 2.4)):
        m.box((x, yy, -0.04), (w, h, 0.26), BEAM, bevel=0.045, crooked=0.03)
    for x, a in ((-1.5, 0), (1.35, 26)):  # two lamps that once lit it at night
        tube(m, [(x, 1.30, 0.05), (x, 1.72, -0.15), (x, 1.80, -0.55), (x + a * 0.004, 1.66 - a * 0.008, -0.85)], 0.045, IRON, sides=5)
        m.lathe((x + a * 0.004, 1.52 - a * 0.012, -0.90), [(0.24, 0), (0.12, 0.16), (0.05, 0.20)], OLD, sides=8, rot=(28, 0, a))
    m.pop()
    m.split(1.6)
    m.occlude(reach=0.8, strength=0.45, rays=18, ground=0.0)
    return m


def Bus_Stop():
    """It looks to -z. A bench, two posts and what is left of a roof: you see at once that it hides nobody."""
    m = Model("Bus_Stop", 13)
    for x, t in ((-1.12, 3), (1.12, -2)):
        m.box((x, 1.15, 0.42), (0.19, 2.5, 0.19), BEAM, rot=(0, 0, t), bevel=0.04, crooked=0.02)
        m.box((x, 2.34, 0.02), (0.15, 0.17, 1.35), BEAM, rot=(-9, 0, 0), bevel=0.035, crooked=0.02), m.box((x, 1.98, 0.22), (0.11, 0.62, 0.11), BEAM, rot=(-46, 0, 0), bevel=0.02)
    for i, (x, w) in enumerate(((-1.18, 0.34), (-0.80, 0.36), (0.62, 0.32), (1.10, 0.36))):
        m.box((x, 2.47, 0.0 + (0.12 if i == 1 else 0)), (w, 0.08, 1.5 if i != 1 else 1.0), "roof2", rot=(-9, m.r(-2, 2), m.r(-3, 3)), bevel=0.025, crooked=0.015, vary=0.1)
    m.box((-0.05, 2.32, 0.52), (2.6, 0.13, 0.11), BEAM, bevel=0.03), m.box((-0.02, 2.44, -0.50), (2.6, 0.12, 0.10), BEAM, rot=(0, 0, -1), bevel=0.03)
    m.box((0.35, 0.60, 0.73), (0.30, 0.06, 1.3), "roof2", rot=(70, 0, 4), bevel=0.02)  # one board has come down
    for x in (-0.78, 0.76):
        m.box((x, 0.20, 0.18), (0.14, 0.44, 0.44), "stone", bevel=0.04, crooked=0.02)
    for z in (0.04, 0.24):
        m.box((0, 0.45, z), (1.94, 0.08, 0.18), BOARD, rot=(0, m.r(-1, 1), m.r(-1, 1)), bevel=0.025, crooked=0.012, vary=0.1)
    m.box((0, 0.86, 0.46), (2.1, 0.17, 0.07), BOARD, rot=(0, 0, 2), bevel=0.025, crooked=0.012)
    # the sign on its own post
    m.log((-1.72, -0.1, -0.35), (-1.64, 2.62, -0.35), 0.065, "metal", sides=6, bevel=0), m.lathe((-1.72, 0, -0.35), [(0.22, -0.05), (0.22, 0.08), (0.09, 0.14)], "stone", sides=8)
    m.push((-1.64, 2.42, -0.43), (0, 0, 7))
    plate(m, round_(0, 0, 0.42, 0.42, 16), 0, "metal", deep=0.07, bevel=0.02), plate(m, round_(0, 0, 0.35, 0.35, 16), -0.014, "roof2")
    small_bus(m, 0, 0.0, 0.52, -0.028, mix("accent", "bus", 0.4), "roof2", mix("accent", "bus", 0.4))
    m.pop()
    m.push((-1.66, 1.42, -0.43), (0, 0, -4)), m.box((0, 0, 0), (0.44, 0.56, 0.05), BEAM, bevel=0.015), plate(m, [(-0.17, -0.23), (0.17, -0.23), (0.17, 0.23), (-0.17, 0.23)], -0.04, PAPER)
    for i in range(5):  # all buses are crossed out but the last one
        stroke(m, [(-0.12, 0.17 - i * 0.085), (0.11, 0.17 - i * 0.085)], 0.028, -0.052, "plum")
        if i < 4:
            stroke(m, [(-0.15, 0.15 - i * 0.085), (0.14, 0.19 - i * 0.085)], 0.018, -0.062, "rust")
    m.pop()
    m.box((0.52, 0.56, 0.12), (0.34, 0.16, 0.22), "rust", rot=(0, 16, 0), bevel=0.03), m.log((0.44, 0.66, 0.10), (0.60, 0.66, 0.15), 0.02, "wood", sides=4, bevel=0)  # a lunch box: somebody still waits
    m.part("Weeds_wind"), tuft(m, -1.45, -0.2, 0.34, 7), tuft(m, 1.0, 0.7, 0.36, 7), tuft(m, 0.2, 0.62, 0.26, 5), m.part("Bus_Stop")
    m.occlude(reach=0.9, strength=0.5, rays=20, ground=0.0)
    return m


# ---------------------------------------------------------------- where the wagons vanish
def Loading_Station():
    """5 x 4.6 m, open to -z, black inside. (0, 0, 0) lies on the ground between the rails, 2.3 m behind its front."""
    m = Model("Loading_Station", 31)
    # the black inside: the wagons roll into it
    m.box((0, 1.25, 1.1), (4.02, 2.9, 1.08), DARK, bevel=0, crooked=0)
    for s in (-1, 1):
        # a foot of big stones, boards above it
        if s < 0:
            m.masonry(-2.52, -2.0, -0.5, 1.16, -2.1, 2.3, "stone", row=0.58, loose=0.03)
        else:
            m.masonry(2.0, 2.52, -0.5, 1.16, -2.1, 2.3, "stone", row=0.58, loose=0.03)
        m.box((s * 2.24, 2.36, 0.1), (0.42, 2.5, 4.30), DARK, bevel=0, crooked=0)
        m.push((0, 0, 0), (0, 90 * s, 0))
        m.planks(-2.22 if s > 0 else -2.1, 2.1 if s > 0 else 2.22, 1.14, 3.60, -2.46, BOARD, 9, thick=0.12)
        m.box((0, 1.24, -2.54), (4.5, 0.20, 0.16), BEAM, bevel=0.04, crooked=0.02), m.box((0, 3.36, -2.54), (4.5, 0.20, 0.16), BEAM, bevel=0.04, crooked=0.02)
        m.box((-0.2, 2.30, -2.54), (0.18, 2.72, 0.12), BEAM, rot=(0, 0, 38 * s), bevel=0.035, crooked=0.02)
        m.pop()
        m.box((s * 1.93, 1.3, -0.8), (0.08, 2.7, 2.6), "rock2", bevel=0, crooked=0.0)  # its inner side
        m.box((s * 2.25, 1.75, -2.16), (0.36, 3.9, 0.36), BEAM, rot=(0, 0, s * 1.5), bevel=0.06, crooked=0.03, foot=0.2)
        m.box((s * 1.72, 2.36, -2.14), (0.18, 0.95, 0.20), BEAM, rot=(0, 0, s * 46), bevel=0.04, crooked=0.02)
    m.planks(-2.1, 2.1, 2.64, 3.62, -2.06, BOARD, 7, thick=0.14)
    m.box((0, 3.1, -1.78), (4.1, 0.96, 0.46), DARK, bevel=0, crooked=0)
    m.box((0, 2.66, -2.14), (4.9, 0.32, 0.38), BEAM, rot=(0, 0, 1.2), bevel=0.06, crooked=0.03)
    m.push((0, 0, 0), (0, 180, 0)), m.planks(-2.45, 2.45, -0.4, 3.62, -2.32, BOARD, 9, thick=0.12), m.pop()
    # hammer and pick over the hole, cut out of iron
    m.push((0, 3.20, -2.17))
    for s in (-1, 1):
        m.push((0, 0, 0 if s < 0 else -0.03), (0, 0, s * 42)), m.box((0, -0.04, 0), (0.09, 0.78, 0.06), "hay", bevel=0.02)
        if s < 0:
            m.box((0, 0.34, 0), (0.40, 0.17, 0.07), "metal", bevel=0.03)
        else:
            m.add([(-0.34, 0.26, -0.035), (0, 0.44, -0.04), (0.34, 0.26, -0.035), (0, 0.31, -0.04), (-0.34, 0.26, 0.035), (0, 0.44, 0.04), (0.34, 0.26, 0.035), (0, 0.31, 0.04)], [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 3, 1), (1, 3, 2), (4, 5, 7), (5, 6, 7)], "metal")
        m.pop()
    m.pop()
    # the roof is a big old hat: low in front, one board is gone
    m.push((0, 3.95, 0.1), (-6, 0, 0))
    m.box((0, -0.12, 0), (5.8, 0.12, 5.4), DARK, bevel=0, crooked=0)
    m.box((0, -0.44, 0.06), (4.86, 0.66, 4.5), mix(BOARD, "shadow", 0.35), bevel=0, crooked=0)
    x = -3.0
    for i, w in enumerate((0.72, 0.60, 0.70, 0.64, 0.72, 0.60, 0.74, 0.62, 0.66)):
        long, off = (2.9, 1.3) if i == 2 else (5.6 + m.r(-0.12, 0.16), m.r(-0.05, 0.05))
        m.box((x + w / 2, 0.02 + 0.03 * (i % 2), off), (w - 0.03, 0.24, long), "roof" if i % 2 else "roof2", rot=(m.r(-0.6, 0.6), 0, m.r(-1.5, 1.5)), bevel=0.05, crooked=0.03, vary=0.07)
        x += w
    for x, z in ((-1.6, -1.7), (-1.55, -0.6)):
        m.box((x, -0.02, z), (0.80, 0.12, 0.13), BEAM, bevel=0.02)
    m.box((0, -0.10, -2.74), (6.06, 0.30, 0.16), "roof2", bevel=0.05, crooked=0.03)
    for s in (-1, 1):
        m.box((s * 3.02, -0.04, 0), (0.16, 0.34, 5.66), "roof2", bevel=0.05, crooked=0.03)
    m.pop()
    # the funnel on the roof: here the stones once fell in
    m.box((0, 4.52, 0.2), (1.50, 0.95, 1.50), BOARD, bevel=0.05, crooked=0.04, taper=1.34)
    m.box((0, 5.00, 0.2), (2.16, 0.18, 2.16), OLD, bevel=0.05, crooked=0.03), m.box((0, 5.06, 0.2), (1.80, 0.10, 1.80), DARK, bevel=0, crooked=0)
    m.box((0, 4.35, 0.2), (1.66, 0.14, 1.66), OLD, bevel=0.04, crooked=0.02)
    m.rock((-0.35, 5.08, 0.0), (0.7, 0.42, 0.6), "stone", points=10), m.rock((0.32, 5.06, 0.45), (0.6, 0.36, 0.66), "rock", points=10)
    # the bin behind it: the wagons come to rest in here, and nobody sees it
    m.masonry(-1.46, 1.46, -0.7, 1.05, 2.42, 4.10, "stone", row=0.58, loose=0.03)
    m.box((0, 1.72, 3.24), (2.84, 1.44, 1.60), DARK, bevel=0, crooked=0)
    for a, w, d in ((0, 2.9, 0.84), (90, 1.72, 1.45), (-90, 1.72, 1.45)):
        m.push((0, 0, 3.26), (0, a + 180, 0)), m.planks(-w / 2, w / 2, 1.05, 2.42, -d, BOARD, 5, thick=0.10), m.pop()
    m.box((0, 2.56, 3.28), (3.3, 0.20, 2.0), "roof2", rot=(9, 0, 1), bevel=0.06, crooked=0.04)
    for x, z, s in ((-2.75, -2.55, 0.34), (-3.0, -1.7, 0.24), (2.9, -2.3, 0.3)):  # what fell beside it
        m.rock((x, s * 0.25, z), (s * 1.3, s * 0.9, s), "stone", points=10)
    m.split(1.7)
    m.occlude(reach=1.3, strength=0.5, rays=20, ground=0.0)
    return m


def Strip_Curtain():
    """Old rubber strips in the hole of the station: the wagons push through, and nobody sees where they go.
    4 m wide. (0, 0, 0) lies on the ground, it hangs from 2.75 m."""
    m = Model("Strip_Curtain", 53)
    m.box((0, 2.68, 0), (3.9, 0.14, 0.14), IRON, bevel=0.03, crooked=0.01)
    m.box((0, 1.35, 0.16), (3.86, 2.7, 0.05), DARK, bevel=0, crooked=0)  # behind the strips it is black
    x, i = -1.93, 0
    while x < 1.86:
        w = min(m.r(0.36, 0.50), 1.97 - x)
        long = 2.62 - (0.55 if i == 3 else 0.12 * (i % 3))  # one is torn off
        m.box((x + w / 2, 2.66 - long / 2, -0.03 - 0.045 * (i % 2)), (w + 0.05, long, 0.045), mix("shadow", "metal", 0.22 + 0.13 * (i % 2)), rot=(m.r(-1.2, 1.2), 0, m.r(-1.0, 1.0)), bevel=0.015, crooked=0.02, vary=0.06)
        x, i = x + w, i + 1
    m.occlude(reach=0.8, strength=0.4, rays=16, ground=0.0)
    return m


def Crane():
    """It stands beside the station and holds its hook over the rails. The hook is a part of its own and swings.
    Its arm points to -z and a little to -x."""
    m = Model("Crane", 27)
    top, tip = 7.4, Vector((-3.1, 6.6, -4.0))
    m.box((0, 0.10, 0), (1.05, 0.40, 1.05), "stone", bevel=0.08, crooked=0.04)
    m.box((0, top / 2, 0), (0.42, top, 0.42), BEAM, rot=(1, 0, 1), bevel=0.07, crooked=0.03, foot=0.2)
    for y in (0.55, 2.4, 5.0, 7.0):
        m.box((0.0, y, 0), (0.52, 0.17, 0.52), OLD, bevel=0.03, crooked=0.01)
    for a, b, r in (((0.05, 5.4, -0.1), tuple(tip), 0.20), ((0.0, 3.3, -0.1), (-1.55, 5.95, -2.05), 0.13)):
        m.log(a, b, r, BEAM, r * 0.75, sides=4, bevel=0.04, cut="hay")
    tube(m, [(0.02, 7.25, -0.05), (-1.5, 6.98, -1.95), tuple(tip + Vector((0.12, 0.12, 0.14)))], 0.045, IRON, sides=5)
    m.lathe((0.05, top - 0.02, 0.05), [(0.30, 0), (0.24, 0.16), (0, 0.24)], OLD, sides=6)
    m.push(tuple(tip), (0, 38, 0))  # the wheel at the end
    m.lathe((-0.07, -0.02, -0.06), [(0.26, 0), (0.26, 0.04), (0.18, 0.07), (0.26, 0.10), (0.26, 0.14)], "metal", sides=10, rot=(0, 0, -90))
    m.pop()
    # the winch: its handle points up, somebody let go of it
    m.lathe((-0.42, 1.35, -0.30), [(0.30, 0), (0.30, 0.07), (0.17, 0.09), (0.17, 0.55), (0.30, 0.57), (0.30, 0.64)], "metal", sides=10, rot=(0, 0, -90))
    m.log((0.22, 1.35, -0.30), (0.40, 1.35, -0.30), 0.05, IRON, sides=5, bevel=0), m.box((0.40, 1.52, -0.30), (0.07, 0.42, 0.07), IRON, bevel=0.015), m.log((0.38, 1.70, -0.30), (0.62, 1.70, -0.30), 0.045, "hay", sides=5, bevel=0)
    tube(m, [(-0.10, 1.52, -0.30), (-0.10, 5.2, -0.34), tuple(tip + Vector((0.0, 0.24, 0.0)))], 0.035, DARK, sides=4)
    # a small nest where the arm meets the mast
    m.lathe((-0.28, 5.62, -0.34), [(0.12, 0), (0.25, 0.10), (0.20, 0.16), (0.10, 0.08)], "hay", sides=8, wobble=0.12)
    m.split(1.8)
    p = tip + Vector((-0.16, -0.05, -0.20))
    m.part("Hook", tuple(p))
    m.push(tuple(p))
    for i in range(6):
        m.box((0, -0.10 - i * 0.15, 0), (0.09, 0.19, 0.045) if i % 2 else (0.045, 0.19, 0.09), IRON, bevel=0.012, crooked=0.004)
    m.box((0, -1.05, 0), (0.24, 0.26, 0.16), OLD, bevel=0.04)
    tube(m, [(0, -1.12, 0), (0, -1.30, 0), (0.11, -1.42, 0), (0.12, -1.56, 0), (0.0, -1.66, 0), (-0.14, -1.58, 0), (-0.16, -1.46, 0)], 0.05, "metal", sides=6)
    m.pop(), m.part("Crane")
    m.occlude(reach=0.9, strength=0.45, rays=18, ground=0.0, ignore=("Hook",))
    return m


# ---------------------------------------------------------------- the broken road. All of it is flat: nobody stumbles, nobody can hide
def slab(name, seed, pieces, weeds):
    """pieces: outlines (x, z), height of each. Between them the road is open."""
    m = Model(name, seed)
    for pts, h, tilt in pieces:
        cx, cz = sum(p[0] for p in pts) / len(pts), sum(p[1] for p in pts) / len(pts)
        m.push((cx, h, cz), (tilt[0], 0, tilt[1]))
        lying(m, [(x - cx, z - cz) for x, z in pts], -0.10, 0.0, "path", bevel=0.025, vary=0.07, light=0.16)
        m.pop()
    m.part("Weeds_wind")
    for x, z, s in weeds:
        tuft(m, x, z, s, 5)
    m.part(name)
    m.occlude(reach=0.4, strength=0.5, rays=16, ground=-0.02)
    return m


def Road_Slab_a():
    return slab("Road_Slab_a", 4, [([(-1.5, -0.9), (-0.25, -1.1), (-0.10, -0.2), (-0.45, 0.75), (-1.35, 0.6)], 0.07, (1.5, -1)), ([(-0.12, -1.1), (1.1, -0.95), (1.45, 0.1), (0.05, -0.12)], 0.05, (-1, 2)),
                                   ([(0.06, 0.02), (1.42, 0.26), (1.0, 1.15), (-0.30, 0.86)], 0.08, (2, 1))], ((-0.02, -0.1, 0.30), (-0.32, 0.82, 0.22), (0.9, 0.18, 0.18)))


def Road_Slab_b():
    return slab("Road_Slab_b", 9, [([(-1.0, -1.5), (0.35, -1.35), (0.55, -0.25), (-0.75, -0.05)], 0.06, (1, 2)), ([(-0.70, 0.10), (0.62, -0.10), (0.95, 0.95), (0.10, 1.55), (-0.85, 1.05)], 0.09, (-2, -1))], ((-0.1, 0.0, 0.34), (0.45, -0.15, 0.2), (0.75, -0.9, 0.24), (-0.95, 0.4, 0.26)))


def Road_Slab_c():
    return slab("Road_Slab_c", 15, [([(-0.8, -0.5), (0.1, -0.7), (0.3, 0.1), (-0.55, 0.45)], 0.05, (2, -2)), ([(0.42, -0.45), (1.0, -0.2), (0.8, 0.5), (0.42, 0.25)], 0.06, (-2, 2))], ((0.35, -0.1, 0.26), (-0.2, 0.42, 0.2)))


def crack(name, seed, line, weeds):
    """A dark opening with torn edges."""
    m = Model(name, seed)
    left, right = [], []
    for i, (x, z, w) in enumerate(line):
        left.append((x - w * m.r(0.7, 1.2), z + m.r(-0.06, 0.06))), right.append((x + w * m.r(0.7, 1.2), z + m.r(-0.06, 0.06)))
    lying(m, left + right[::-1], -0.03, 0.012, DARK, vary=0, facevary=0)
    for side, sgn in ((left, -1), (right, 1)):
        for (x0, z0), (x1, z1) in zip(side, side[1:]):
            if m.rnd.random() < 0.72:
                o = m.r(0.07, 0.16) * sgn
                lying(m, [(x0, z0), (x1, z1), (x1 + o, z1), (x0 + o * 0.8, z0)][::1 if sgn < 0 else -1], -0.03, m.r(0.025, 0.05), "path", vary=0.08)
    m.part("Weeds_wind")
    for x, z, s in weeds:
        tuft(m, x, z, s, 5)
    m.part(name)
    return m


def Road_Crack_a():
    return crack("Road_Crack_a", 3, [(-0.2, -2.6, 0.01), (0.0, -1.9, 0.07), (-0.35, -1.2, 0.10), (-0.10, -0.5, 0.16), (0.30, 0.1, 0.12), (0.10, 0.8, 0.17), (0.45, 1.5, 0.09), (0.35, 2.3, 0.01)], ((-0.1, -0.5, 0.28), (0.12, 0.75, 0.34), (-0.33, -1.2, 0.2)))


def Road_Crack_b():
    return crack("Road_Crack_b", 8, [(-1.0, -1.6, 0.01), (-0.55, -1.0, 0.08), (-0.45, -0.3, 0.13), (0.05, 0.1, 0.18), (0.20, 0.7, 0.10), (0.75, 1.2, 0.07), (0.95, 1.7, 0.01)], ((0.0, 0.1, 0.3), (-0.5, -0.5, 0.22)))


def line(name, seed, bits):
    """Old paint in the middle of the road, 2.2 m long, with holes."""
    m = Model(name, seed)
    for z0, z1, w0, w1 in bits:
        n = 4
        edge = [(-0.11 + m.r(0, w0), z0 + (z1 - z0) * i / n) for i in range(n + 1)] + [(0.11 - m.r(0, w1), z1 - (z1 - z0) * i / n) for i in range(n + 1)]
        lying(m, edge, 0.0, 0.012, mix("path", "cloth", 0.40), vary=0.06)
    return m


def Road_Line_a(): return line("Road_Line_a", 3, ((-1.1, -0.35, 0.03, 0.06), (-0.27, 0.62, 0.05, 0.02), (0.72, 1.1, 0.07, 0.05)))
def Road_Line_b(): return line("Road_Line_b", 8, ((-1.1, 0.12, 0.02, 0.08), (0.36, 1.05, 0.09, 0.03)))


def Concrete_a():
    """A block from the edge of the road, sunk in and lower than a knee."""
    m = Model("Concrete_a", 5)
    m.box((0, 0.10, 0), (1.35, 0.40, 0.52), "stone", rot=(0, 0, 5), bevel=0.06, crooked=0.03, taper=0.9)
    for x in (-0.36, 0.36):
        plate(m, [(x - 0.09, 0.02), (x + 0.03, 0.02), (x + 0.13, 0.25), (x + 0.01, 0.25)], -0.262, "rust")
    m.rock((0.82, 0.05, 0.12), (0.34, 0.2, 0.3), "stone", points=9)
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


def Concrete_b():
    m = Model("Concrete_b", 6)
    m.box((-0.42, 0.08, 0.02), (0.72, 0.36, 0.52), "stone", rot=(3, 6, -8), bevel=0.06, crooked=0.04), m.box((0.42, 0.04, -0.06), (0.62, 0.34, 0.50), "stone", rot=(-4, -11, 13), bevel=0.06, crooked=0.04)
    for z in (-0.12, 0.08):
        tube(m, [(-0.15, 0.17, z), (0.02, 0.25, z + 0.02), (0.20, 0.19, z)], 0.018, "rust", sides=4)
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


def Tyre_a():
    m = Model("Tyre_a", 1)
    tyre(m, (0, 0, 0), 0.46, 0.24)
    m.part("Weeds_wind"), tuft(m, 0.02, 0.05, 0.42, 7), m.part("Tyre_a")
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


def Tyre_b():
    m = Model("Tyre_b", 2)
    tyre(m, (0, 0, 0), 0.50, 0.27), tyre(m, (0.07, 0.27, -0.04), 0.46, 0.25, (2, 20, -3)), tyre(m, (0.62, 0.02, -0.52), 0.48, 0.26, (0, 0, 0))
    m.occlude(reach=0.6, strength=0.5, rays=16, ground=0.0)
    return m


def Suitcase_a():
    """Closed, it fell on its side. 0.26 m high."""
    m = Model("Suitcase_a", 4)
    m.box((0, 0.125, 0), (0.84, 0.23, 0.54), mix("rust", "hay", 0.35), bevel=0.05, crooked=0.02, segments=2)
    m.box((0, 0.125, 0), (0.86, 0.035, 0.56), "wood2", bevel=0, crooked=0.004)
    for x in (-0.24, 0.24):
        m.box((x, 0.125, 0), (0.075, 0.25, 0.565), "wood2", bevel=0.012, crooked=0.005), m.box((x, 0.14, -0.29), (0.10, 0.09, 0.03), "metal", bevel=0.01)
    tube(m, [(-0.11, 0.13, -0.28), (-0.10, 0.12, -0.37), (0.10, 0.12, -0.37), (0.11, 0.13, -0.28)], 0.022, "wood2", sides=5)
    m.occlude(reach=0.4, strength=0.5, rays=16, ground=0.0)
    return m


def Suitcase_b():
    """It burst open while somebody ran. Everything lies flat."""
    m = Model("Suitcase_b", 7)
    c = mix("plum", "hay", 0.3)
    m.box((0, 0.03, 0), (0.84, 0.05, 0.56), c, bevel=0.015, crooked=0.01)
    for at, size in (((0, 0.10, 0.27), (0.84, 0.17, 0.04)), ((0, 0.10, -0.27), (0.84, 0.17, 0.04)), ((0.41, 0.10, 0), (0.04, 0.17, 0.52)), ((-0.41, 0.10, 0), (0.04, 0.17, 0.52))):
        m.box(at, size, c, bevel=0.012, crooked=0.01)
    m.push((0, 0.05, 0.60), (4, 0, 0)), m.box((0, 0.0, 0), (0.84, 0.06, 0.56), c, bevel=0.02, crooked=0.01), m.box((0, 0.034, 0), (0.74, 0.01, 0.46), "hay", bevel=0, crooked=0.004), m.pop()
    m.box((-0.14, 0.13, 0.02), (0.44, 0.10, 0.40), "wall2", rot=(0, 9, 3), bevel=0.04, crooked=0.03), m.box((0.24, 0.12, -0.03), (0.26, 0.11, 0.36), "hay", rot=(0, -12, -4), bevel=0.04, crooked=0.03)
    # a shirt with its arms open, and a sock
    lying(m, [(x * 0.9 - 0.55, z * 0.9 - 0.68) for x, z in ((-0.17, -0.30), (0.17, -0.30), (0.17, 0.08), (0.40, -0.06), (0.47, 0.10), (0.18, 0.32), (-0.18, 0.32), (-0.47, 0.14), (-0.42, -0.02), (-0.17, 0.10))], 0.0, 0.03, mix("water", "wall2", 0.6), vary=0.02)
    lying(m, [(0.52, -0.62), (0.64, -0.60), (0.62, -0.36), (0.76, -0.24), (0.68, -0.15), (0.50, -0.30)], 0.0, 0.03, "rust", vary=0.02)
    m.occlude(reach=0.35, strength=0.5, rays=16, ground=0.0)
    return m


def Shoe():
    """One. The other one ran on."""
    m = Model("Shoe", 3)
    m.box((0, 0.025, 0.0), (0.17, 0.05, 0.40), "wood", bevel=0.02, crooked=0.008)
    m.ball((0, 0.075, 0.11), (0.085, 0.065, 0.12), "rust", detail=2), m.box((0, 0.11, -0.09), (0.15, 0.14, 0.19), "rust", bevel=0.035, crooked=0.01), m.box((0, 0.175, -0.09), (0.09, 0.02, 0.12), DARK, bevel=0, crooked=0.004)
    for z in (0.0, 0.045):
        m.log((-0.06, 0.145 - z * 0.6, z), (0.06, 0.145 - z * 0.6, z + 0.012), 0.010, "hay", sides=4, bevel=0)
    tube(m, [(0.05, 0.14, 0.0), (0.13, 0.05, 0.03), (0.21, 0.015, -0.03), (0.28, 0.015, 0.05)], 0.010, "hay", sides=4)
    m.occlude(reach=0.25, strength=0.45, rays=16, ground=0.0)
    return m


def bush(name, seed, arms):
    m = Model(name, seed)
    for a, lean, long in arms:
        d = Vector((math.cos(math.radians(a)) * lean, 1, math.sin(math.radians(a)) * lean)).normalized()
        p, q = Vector((d.x * 0.05, -0.04, d.z * 0.05)), d * long
        m.log(tuple(p), tuple(q), 0.055, mix("tree2", "wood2", 0.45), 0.03, sides=5, bevel=0, vary=0.1)
        k = q + (d + Vector((m.r(-0.8, 0.8), 0.1, m.r(-0.8, 0.8)))).normalized() * long * 0.55
        m.log(tuple(q * 0.97), tuple(k), 0.036, mix("tree2", "wood2", 0.35), 0.012, sides=4, bevel=0, vary=0.1)
        j = q * 0.62 + (d + Vector((m.r(-1, 1), 0.2, m.r(-1, 1)))).normalized() * long * 0.42
        m.log(tuple(q * 0.6), tuple(j), 0.03, mix("tree2", "wood2", 0.35), 0.012, sides=4, bevel=0, vary=0.1)
    m.occlude(reach=0.4, strength=0.45, rays=16, ground=0.0)
    return m


def Dead_Bush_a(): return bush("Dead_Bush_a", 3, ((10, 0.55, 0.42), (95, 0.35, 0.50), (170, 0.7, 0.36), (250, 0.45, 0.46), (320, 0.9, 0.34)))
def Dead_Bush_b(): return bush("Dead_Bush_b", 12, ((40, 1.0, 0.44), (150, 0.4, 0.36), (285, 0.8, 0.40)))


# ---------------------------------------------------------------- the last metres: people have waited here, and then they ran
def trunk(m, at, size, color, rot=(0, 0, 0), straps=2, band="wood2"):
    """A suitcase that is closed. at: the middle of its underside."""
    w, h, d = size
    m.push(at, rot)
    m.box((0, h / 2, 0), (w, h, d), color, bevel=0.05, crooked=0.025, segments=2, vary=0.03)
    m.box((0, h * 0.62, 0), (w + 0.02, 0.035, d + 0.02), band, bevel=0, crooked=0.005)
    for i in range(straps):
        x = (i - (straps - 1) / 2) * w * 0.5
        m.box((x, h / 2, 0), (0.07, h + 0.02, d + 0.03), band, bevel=0.012, crooked=0.006), m.box((x, h * 0.62, -d / 2 - 0.02), (0.10, 0.09, 0.03), "metal", bevel=0.01)
    tube(m, [(-0.11, h * 0.5, -d / 2), (-0.10, h * 0.5, -d / 2 - 0.09), (0.10, h * 0.5, -d / 2 - 0.09), (0.11, h * 0.5, -d / 2)], 0.022, band, sides=5)
    m.pop()


def Luggage_Heap_a():
    """What did not fit into the bus any more. 3.6 m wide, higher than you can jump."""
    m = Model("Luggage_Heap_a", 31)
    c = [mix("rust", "hay", 0.35), mix("plum", "hay", 0.3), mix("wall2", "rust", 0.25), mix("wood", "hay", 0.4), mix("cloth", "wood2", 0.35), mix("plum", "shadow", 0.3)]
    for x, y, z, w, h, d, ry, rz, k in ((-1.25, 0, 0.05, 1.10, 0.62, 0.80, 8, 0, 0), (-0.05, 0, 0.0, 1.20, 0.72, 0.86, -5, 0, 1), (1.15, 0, 0.08, 1.05, 0.55, 0.78, 12, 0, 3), (-0.75, 0.62, 0.05, 1.00, 0.48, 0.70, -14, 1, 2), (0.42, 0.72, 0.0, 1.12, 0.44, 0.74, 6, 0, 5),
                                       (1.32, 0.55, 0.05, 0.78, 0.40, 0.58, -20, -2, 0), (-0.55, 1.10, 0.05, 0.86, 0.40, 0.60, 10, 0, 4), (0.45, 1.16, 0.02, 0.80, 0.50, 0.56, -11, 2, 0), (-0.05, 1.58, 0.05, 0.72, 0.30, 0.50, 24, 5, 3), (-1.45, 0, -0.72, 0.80, 0.26, 0.54, 38, 0, 5), (0.70, 0, -0.80, 0.84, 0.24, 0.56, -28, 0, 2)):
        trunk(m, (x, y, z), (w, h, d), c[k], rot=(0, ry, rz), straps=2 if w > 0.75 else 1, band="wood2" if k != 5 else "hay")
    # A rolled carpet leans on it, an umbrella sticks out, and on top stands a birdcage. Its door is open
    m.log((-1.72, 0.05, -0.35), (-1.30, 1.75, 0.02), 0.15, mix("rust", "plum", 0.5), sides=8, bevel=0.02), m.log((-1.40, 1.35, -0.07), (-1.36, 1.50, -0.03), 0.165, "hay", sides=8, bevel=0)
    tube(m, [(1.05, 0.98, -0.20), (1.75, 1.42, -0.32)], 0.035, "wood2"), tube(m, [(1.75, 1.42, -0.32), (1.86, 1.47, -0.34), (1.88, 1.36, -0.36)], 0.028, "wood2")
    m.push((0.62, 1.66, 0.02), (0, 20, 0))
    m.lathe((0, 0, 0), [(0.21, 0.0), (0.21, 0.05), (0.0, 0.05)], "metal", sides=10)
    for i in range(9):
        a = i * 2 * math.pi / 9
        if i != 6:
            tube(m, [(math.cos(a) * 0.19, 0.04, math.sin(a) * 0.19), (math.cos(a) * 0.19, 0.34, math.sin(a) * 0.19), (math.cos(a) * 0.12, 0.47, math.sin(a) * 0.12), (0, 0.52, 0)], 0.013, "metal", sides=4)
    m.ball((0, 0.55, 0), (0.035, 0.035, 0.035), "metal", detail=1)
    m.pop()
    m.occlude(reach=0.7, strength=0.5, rays=18, ground=0.0)
    return m


def Luggage_Heap_b():
    """A handcart that somebody has pulled over the whole mountain, still loaded. 3.4 m long."""
    m = Model("Luggage_Heap_b", 37)
    m.box((0, 0.62, 0), (2.3, 0.12, 1.15), "wood", bevel=0.03, crooked=0.03)
    for x in (-1.10, 1.10):
        m.box((x, 0.86, 0), (0.09, 0.42, 1.10), "wood2", rot=(0, 0, -6 if x > 0 else 6), bevel=0.02, crooked=0.02)
    for x, z in ((-0.65, 0.66), (0.65, 0.66), (-0.65, -0.66), (0.65, -0.66)):
        m.push((x, 0.42, z), (90, 0, 0)), m.lathe((0, -0.05, 0), [(0.42, 0.0), (0.42, 0.10), (0.30, 0.10), (0.30, 0.0), (0.42, 0.0)], "wood2", sides=12)
        for i in range(3):
            m.box((0, 0, 0), (0.70, 0.06, 0.07), "wood", rot=(0, i * 60 + 12, 0), bevel=0.01)
        m.pop(), m.ball((x, 0.42, z + (0.08 if z > 0 else -0.08)), (0.08, 0.08, 0.05), "metal", detail=1)
    tube(m, [(-1.15, 0.56, 0.0), (-1.9, 0.30, 0.03), (-2.4, 0.06, 0.04)], 0.045, "wood2"), tube(m, [(-2.42, 0.06, -0.22), (-2.40, 0.06, 0.30)], 0.04, "wood2")
    c = [mix("rust", "hay", 0.35), mix("plum", "hay", 0.3), mix("wood", "hay", 0.4), mix("cloth", "wood2", 0.35)]
    for x, y, z, w, h, d, ry, rz, k in ((-0.55, 0.68, 0.05, 1.0, 0.55, 0.82, 4, 0, 1), (0.55, 0.68, -0.04, 1.05, 0.70, 0.86, -7, 0, 0), (-0.45, 1.23, 0.02, 0.86, 0.42, 0.62, -16, 0, 2), (0.50, 1.38, 0.02, 0.80, 0.36, 0.56, 13, 1, 3)):
        trunk(m, (x, y, z), (w, h, d), c[k], rot=(0, ry, rz), straps=2)
    # a clock that has stopped, tied on top
    m.push((-0.42, 1.66, 0.0), (-12, 8, 84)), m.box((0, 0, 0), (0.34, 0.95, 0.26), "wood2", bevel=0.05, crooked=0.02), m.pop()
    plate(m, round_(-0.10, 1.70, 0.12, 0.12, 12), -0.20, "cream", deep=0.03), stroke(m, [(-0.10, 1.70), (-0.10, 1.78)], 0.02, -0.225, "shadow"), stroke(m, [(-0.10, 1.70), (-0.04, 1.67)], 0.02, -0.225, "shadow")
    tube(m, [(-0.75, 0.70, -0.62), (-0.60, 1.82, -0.24), (-0.52, 1.84, 0.24), (-0.62, 0.70, 0.62)], 0.022, "hay"), tube(m, [(0.70, 0.70, -0.62), (0.62, 1.76, -0.30), (0.62, 1.76, 0.30), (0.70, 0.70, 0.62)], 0.022, "hay")
    m.occlude(reach=0.7, strength=0.5, rays=18, ground=0.0)
    return m


def Cold_Fire():
    """They waited for many nights: a ring of stones, burnt wood, a pot, a blanket, two suitcases to sit on. Lower than 0.45 m."""
    m = Model("Cold_Fire", 41)
    lying(m, round_(0, 0, 0.52, 0.48, 12), -0.03, 0.02, mix("shadow", "rock", 0.3), vary=0)
    for i in range(9):
        a = i * 2 * math.pi / 9 + m.r(-0.12, 0.12)
        m.rock((math.cos(a) * 0.60, 0.05, math.sin(a) * 0.56), (m.r(0.20, 0.30), m.r(0.15, 0.22), m.r(0.18, 0.26)), "stone" if i % 3 else "stone2", points=9, bevel=0.02)
    for a in (20, 95, 160):
        r = math.radians(a)
        m.log((math.cos(r) * 0.34, 0.06, math.sin(r) * 0.34), (-math.cos(r) * 0.30, 0.13, -math.sin(r) * 0.30), 0.055, mix("shadow", "wood2", 0.35), sides=6, bevel=0)
    m.push((0.92, 0, -0.55), (0, 30, 0)), m.lathe((0, 0, 0), [(0.13, 0.0), (0.16, 0.05), (0.16, 0.17), (0.18, 0.19), (0.13, 0.18), (0.12, 0.05), (0.0, 0.04)], "metal", sides=10), m.pop()
    trunk(m, (-1.25, 0, 0.25), (0.80, 0.36, 0.52), mix("rust", "hay", 0.35), rot=(0, 72, 0)), trunk(m, (0.25, 0, 1.25), (0.86, 0.32, 0.56), mix("cloth", "wood2", 0.35), rot=(0, -12, 0))
    lying(m, [(0.95, 0.35), (1.95, 0.10), (2.15, 1.05), (1.72, 1.30), (1.12, 1.18)], 0.0, 0.045, mix("plum", "hay", 0.35), bevel=0.02, vary=0.02), lying(m, [(1.02, 0.52), (2.0, 0.28), (2.03, 0.42), (1.05, 0.66)], 0.0, 0.055, "hay", vary=0)
    m.occlude(reach=0.45, strength=0.5, rays=18, ground=0.0)
    return m


def Chalk_Game():
    """Children waited too. A game to hop, in chalk, and at its end they have drawn the bus."""
    m = Model("Chalk_Game", 43)
    chalk = mix("cream", "stone2", 0.55)
    def ring(pts):
        for (ax, az), (bx, bz) in zip(pts, pts[1:] + pts[:1]):
            dx, dz = bx - ax, bz - az; n = math.hypot(dx, dz); ux, uz = dx / n * 0.02, dz / n * 0.02
            lying(m, [(ax - uz - ux, az + ux - uz), (ax + uz - ux, az - ux - uz), (bx + uz + ux, bz - ux + uz), (bx - uz + ux, bz + ux + uz)], 0.0, 0.008, chalk, vary=0.05)
    j = lambda: m.r(-0.025, 0.025)
    for cx, cz in ((0, 0), (0, 0.56), (-0.29, 1.12), (0.29, 1.12), (0, 1.68), (-0.29, 2.24), (0.29, 2.24)):
        ring([(cx - 0.26 + j(), cz - 0.25 + j()), (cx + 0.26 + j(), cz - 0.25 + j()), (cx + 0.26 + j(), cz + 0.25 + j()), (cx - 0.26 + j(), cz + 0.25 + j())])
    ring([(-0.62, 2.78), (0.50, 2.78), (0.62, 2.95), (0.58, 3.38), (-0.60, 3.38)])
    for x in (-0.38, -0.08, 0.22):
        ring([(x - 0.09, 3.08), (x + 0.10, 3.08), (x + 0.10, 3.27), (x - 0.09, 3.27)])
    for x in (-0.34, 0.32):
        ring([(x + math.cos(a) * 0.11, 2.74 + math.sin(a) * 0.11) for a in (i * math.pi / 4 for i in range(8))])
    m.rock((0.05, 0.03, 0.62), (0.11, 0.05, 0.09), "stone2", points=8)  # the stone they threw
    return m


def Street_Lamp_e():
    """The last lamp has fallen across the road, onto a broken block. You have to throw yourself over it, or go around its broken head. Lies along x, 5 m."""
    m = Model("Street_Lamp_e", 47)
    for x, w, h, turn_ in ((-1.35, 0.62, 0.36, 12), (1.05, 0.78, 0.50, -9)):  # what it fell on
        m.box((x, h / 2 - 0.05, 0.04), (w, h + 0.1, 0.72), "stone" if x > 0 else "stone2", rot=(0, turn_, 0), bevel=0.07, crooked=0.05)
    m.push((-2.6, 0.02, 0), (0, 0, 5.2)), m.push((2.6, 0, 0))
    m.push((-2.55, 0.27, 0), (0, 0, -90)), m.lathe((0, 0, 0), [(0.34, -0.10), (0.34, 0.14), (0.22, 0.22), (0.17, 0.26)], IRON, sides=8), m.pop()
    tube(m, [(-2.40, 0.27, 0.0), (-1.2, 0.26, 0.05), (0.2, 0.25, 0.02), (1.4, 0.24, -0.04), (2.0, 0.24, -0.16), (2.35, 0.23, -0.46)], 0.125, IRON, sides=8)
    m.box((2.42, 0.20, -0.72), (0.52, 0.34, 0.60), OLD, rot=(0, 20, 8), bevel=0.08, crooked=0.05)
    for x in (-0.55, 0.75):
        m.lathe((x, 0.255, 0.02), [(0.0, -0.05), (0.16, -0.05), (0.16, 0.05), (0.0, 0.05)], OLD, sides=8)
    m.pop(), m.pop()
    for x, z, s in ((2.9, -1.05, 0.12), (2.62, -1.22, 0.09), (3.05, -0.72, 0.07), (2.2, -1.15, 0.06)):
        m.rock((x, 0.015, z), (s, 0.03, s * 0.7), mix("hay", "cream", 0.4), points=6)
    m.rock((-2.75, 0.02, 0.38), (0.5, 0.22, 0.4), "stone", points=10), m.rock((-2.98, 0.0, -0.32), (0.34, 0.16, 0.3), "stone2", points=9)
    m.occlude(reach=0.5, strength=0.5, rays=16, ground=0.0)
    return m


MODELS = [Luggage_Heap_a, Luggage_Heap_b, Cold_Fire, Chalk_Game, Street_Lamp_e, Wagon_a, Wagon_b, Wagon_c, Rail_Straight_a, Rail_Straight_b, Rail_Curve, Rail_End, Broken_Wall_a, Broken_Wall_b, Car, Moving_Box_a, Moving_Box_b,
          Petrol_Station, Petrol_Pump_a, Petrol_Pump_b, Petrol_Shop, Old_Bench, Petrol_Sign, Letter_E, Phone_Box,
          Street_Lamp_a, Street_Lamp_b, Street_Lamp_c, Street_Lamp_d, Wire_Pole_a, Wire_Pole_b, Wires, Family_Sign, Bus_Stop,
          Loading_Station, Strip_Curtain, Crane, Road_Slab_a, Road_Slab_b, Road_Slab_c, Road_Crack_a, Road_Crack_b, Road_Line_a, Road_Line_b, Concrete_a, Concrete_b, Tyre_a, Tyre_b,
          Suitcase_a, Suitcase_b, Shoe, Dead_Bush_a, Dead_Bush_b]
VIEWS.update({"Wagon_a": [(50, 24), (215, 10)], "Wagon_b": [(-50, 24), (215, 10)], "Wagon_c": [(-50, 24), (30, 40)]})
