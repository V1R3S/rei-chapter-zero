"""The big things and the end: the giant, the bus from outside and inside, who sits in it, the tunnel, the village from far away.
The numbers are the same as in tools/world/Frame.cs and tools/world/End.cs."""
import math, os, random, sys
import bmesh, bpy
import numpy as np
from mathutils import Matrix, Vector, noise
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import hero
from hero import ear, seam, stitch
from kit import Model, V, mix, rgb, turn

VIEWS = {}


# ================================================================ the giant
def chiseled(rnd, cuts, deep=(0.66, 0.86), keep=()):
    """A block of the size -1..1 with its edges and corners struck off by a chisel: a few big flat faces. keep: sides that stay whole."""
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=2.0)
    ways = [(x, y, z) for x in (-1, 0, 1) for y in (-1, 0, 1) for z in (-1, 0, 1) if abs(x) + abs(y) + abs(z) >= 2]
    rnd.shuffle(ways)
    ways = [w for w in ways if not any(w[a] == s for a, s in keep)][:cuts]
    for w in ways:
        d = Vector([c + rnd.uniform(-0.38, 0.38) for c in w]).normalized()
        far = abs(d.x) + abs(d.y) + abs(d.z)
        cut(bm, d * far * rnd.uniform(*deep), d)
    return bm


def cut(bm, at, normal):
    """Everything on the side of the normal goes away, the hole is closed."""
    geom = list(bm.verts) + list(bm.edges) + list(bm.faces)
    bmesh.ops.bisect_plane(bm, geom=geom, dist=1e-4, plane_co=at, plane_no=normal, clear_outer=True)
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if len(e.link_faces) == 1])


GIANT, GIANT2, DEEP = rgb("giant"), rgb("giant2"), rgb("#303a3e")


def tidy(pts, near):
    """Corners that nearly touch become one, or the painted edges would be too thin to see."""
    out = []
    for p in pts:
        for i, (q, n) in enumerate(out):
            if (q / n - p).length < near:
                out[i] = (q + p, n + 1)
                break
        else:
            out.append((p.copy(), 1))
    return [q / n for q, n in out]


def crack_line(m, points, way, wide, color=DEEP, lift=0.16):
    """A crack that is only a dark wedge on the skin: it begins wide and ends in nothing. points: where it goes, looking along `way`."""
    way, fine = Vector(way).normalized(), [Vector(points[0])]
    for a, b in zip(points, points[1:]):
        a, b = Vector(a), Vector(b)
        k = max(1, int((b - a).length / 0.8))
        fine += [a.lerp(b, (i + 1) / k) for i in range(k)]
    n, rows = len(fine), []
    for i, p in enumerate(fine):  # both rims lie on the skin, so it follows every bump
        side = (fine[min(i + 1, n - 1)] - fine[max(i - 1, 0)]).cross(way).normalized() * wide * (1 - i / (n - 0.6))
        hits = [m.skin(tuple(p + side * t), tuple(way), 90.0) for t in (-1, 0, 1)]
        if all(hits):
            rows.append([tuple(Vector(q) + Vector(no) * lift) for q, no in hits])
    v = [q for row in rows for q in row]
    # one side only: the skin is behind it
    for i in range(len(rows) - 1):
        for k in (0, 1):
            face(m, [v[i * 3 + k], v[i * 3 + k + 1], v[i * 3 + k + 4], v[i * 3 + k + 3]], tuple(-way), color, vary=0, facevary=0)


def small_pine(m, at, tall, lean=(0, 0, 0)):
    m.push(at, lean)
    m.log((0, -0.4, 0), (0, tall * 0.3, 0), tall * 0.055, "wood", sides=5, bevel=0)
    for i, (r, y0, y1) in enumerate([(0.29, 0.18, 0.58), (0.22, 0.44, 0.80), (0.15, 0.66, 1.0)]):
        m.lathe((0, 0, 0), [(r * tall, y0 * tall), (r * tall * 0.93, (y0 - 0.035) * tall), (0, y1 * tall)], "tree" if i else "tree2", sides=6, rot=(0, i * 25, 0), wobble=0.10)
    m.pop()


# ---- soft shapes: a few round things that grow into each other, like clay. Every shape says how far a point is from its skin
def egg(at, radii):
    c, r = np.array(at, float), np.array(radii, float)

    def far(p):
        q = p - c
        a = np.sqrt(((q / r) ** 2).sum(-1))
        b = np.sqrt(((q / (r * r)) ** 2).sum(-1))
        return a * (a - 1) / np.maximum(b, 1e-6)
    return far


def limb(*way):
    """way: (x, y, z, radius) from joint to joint."""
    def far(p):
        best = None
        for a, b in zip(way, way[1:]):
            a3, d = np.array(a[:3], float), np.array(b[:3], float) - np.array(a[:3], float)
            t = np.clip(((p - a3) @ d) / (d @ d), 0, 1)
            e = np.linalg.norm(p - a3 - t[..., None] * d, axis=-1) - (a[3] + (b[3] - a[3]) * t)
            best = e if best is None else grow(best, e, 1.0)
        return best
    return far


def grow(a, b, soft):
    """Two shapes become one. soft: how many metres wide the seam between them is."""
    h = np.maximum(soft - np.abs(a - b), 0) / soft
    return np.minimum(a, b) - h * h * soft * 0.25


def clay(soft, *shapes):
    def far(p):
        d = shapes[0](p)
        for s in shapes[1:]:
            d = grow(d, s(p), soft)
        return d
    return far


def knead(m, far, low, high, cell, count, paint, lumps=0.5, inside=None):
    """Makes the skin of a soft shape and adds it to the part. count: about how many triangles stay. inside: leave away what is hidden in this shape."""
    n = [int((b - a) / cell) + 2 for a, b in zip(low, high)]
    grid = np.stack(np.meshgrid(*[a + np.arange(k) * cell for a, k in zip(low, n)], indexing="ij"), -1)
    d = far(grid)
    full = d < 0
    corner = [full[i:n[0] - 1 + i, j:n[1] - 1 + j, k:n[2] - 1 + k] for i in (0, 1) for j in (0, 1) for k in (0, 1)]
    amount = sum(c.astype(int) for c in corner)
    cells = np.argwhere((amount > 0) & (amount < 8))
    ids = -np.ones([k - 1 for k in n], int)
    ids[tuple(cells.T)] = np.arange(len(cells))
    # one point for every cell that the skin goes through: the middle of the places where it crosses an edge
    total, hits = np.zeros((len(cells), 3)), np.zeros(len(cells))
    for axis in range(3):
        for u in (0, 1):
            for v in (0, 1):
                a = np.zeros(3, int)
                a[(axis + 1) % 3], a[(axis + 2) % 3] = u, v
                b = a.copy()
                b[axis] = 1
                da, db = d[tuple((cells + a).T)], d[tuple((cells + b).T)]
                cross = (da < 0) != (db < 0)
                t = np.where(cross, da / np.where(cross, da - db, 1), 0)
                total += np.where(cross[:, None], cells + a + (b - a) * t[:, None], 0)
                hits += cross
    points = np.array(low) + total / hits[:, None] * cell
    faces = []
    for axis in range(3):
        i, j = (axis + 1) % 3, (axis + 2) % 3
        step = np.zeros(3, int)
        step[axis] = 1
        a = full[tuple(slice(0, n[k] - step[k]) for k in range(3))]
        b = full[tuple(slice(step[k], n[k]) for k in range(3))]
        for e in np.argwhere(a != b):
            if e[i] < 1 or e[j] < 1 or e[i] > n[i] - 2 or e[j] > n[j] - 2:
                continue
            di, dj = np.eye(3, dtype=int)[i], np.eye(3, dtype=int)[j]
            faces.append([ids[tuple(e - x)] for x in (0 * di, di, di + dj, dj)])
    mesh = bpy.data.meshes.new("clay")
    mesh.from_pydata([V(p) for p in points], [], faces)
    ob = bpy.data.objects.new("clay", mesh)
    bpy.context.scene.collection.objects.link(ob)
    less = ob.modifiers.new("less", "DECIMATE")
    less.ratio = min(1.0, count / (2 * len(faces)))
    bm = bmesh.new()
    bm.from_object(ob, bpy.context.evaluated_depsgraph_get())
    bpy.data.objects.remove(ob)
    bpy.data.meshes.remove(mesh)
    bm.normal_update()
    off = Vector((m.r(-50, 50), m.r(-50, 50), m.r(-50, 50)))
    for v in bm.verts:  # never perfect: stone that rain has been rounding for a very long time
        v.co += v.normal * noise.noise((v.co + off) / 9.0) * lumps
    if inside:
        hidden = {v for v in bm.verts if inside(np.array([[-v.co.x, v.co.z, -v.co.y]]))[0] < -0.9}
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if all(v in hidden for v in f.verts)], context="FACES")
    bm.verts.index_update()
    to = m.now["bm"]
    before = len(to.faces)
    m.add([(-v.co.x, v.co.z, -v.co.y) for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces], GIANT, smooth=True, vary=0, facevary=0)
    bm.free()
    to.faces.ensure_lookup_table()
    to.normal_update()
    col, pivot = to.loops.layers.color["Col"], Vector(m.now["pivot"])
    for f in to.faces[before:]:
        for loop in f.loops:
            c, k = loop.vert.co, loop.vert.normal
            loop[col] = (*rgb(paint(Vector((-c.x, c.z, -c.y)) + pivot, Vector((-k.x, k.z, -k.y)))), 0.0)
    return m


MOON = Vector((0.12, 0.66, -0.74)).normalized()  # it stands high behind the player


def moonlit(p, n):
    return mix(GIANT, GIANT2, 0.80 * max(0.0, n.dot(MOON)) ** 1.3)


def ledge(m, at, wide, pines, turned=0.0):
    """A flat place where grass has grown. From below you see its edge and the trees."""
    m.push(at, (m.r(-3, 3), turned, m.r(-3, 3)))
    m.lathe((0, 0, 0), [(wide * 0.25, -wide * 1.15), (wide * 0.66, -wide * 0.62), (wide * 0.86, -0.35), (0, 0.0)], GIANT, sides=11, wobble=0.09, smooth=True, tone=lambda p, n: mix(GIANT, GIANT2, 0.35))
    n, ring = 18, []
    for i in range(n):
        a, r = 2 * math.pi * i / n, wide * (1.0 + 0.10 * math.sin(i * 1.9) + m.r(-0.04, 0.04))
        ring.append((math.cos(a) * r, math.sin(a) * r))
    v = [(0, 0.55, 0)] + [(x * 0.93, 0.45, z * 0.93) for x, z in ring] + [(x * 1.04, -0.1, z * 1.04) for x, z in ring] + [(x * 1.03, -0.75 - (0.85 if i % 2 else 0.0) - m.r(0, 0.35), z * 1.03) for i, (x, z) in enumerate(ring)]
    f = [(0, 1 + (i + 1) % n, 1 + i) for i in range(n)]
    for k in (0, 1):
        f += [(1 + k * n + i, 1 + k * n + (i + 1) % n, 1 + (k + 1) * n + (i + 1) % n, 1 + (k + 1) * n + i) for i in range(n)]
    f += [tuple(1 + 2 * n + i for i in range(n))]
    m.add(v, f, "grass2", vary=0.02, tone=lambda p, no: "grass" if no.y > 0.35 else None)
    for x, z, tall in pines:
        small_pine(m, (x * wide, 0.4, z * wide), tall, (0, x * 90, x * -5))
    m.pop()


def boulder(m, seed, at, size, rot=(0, 0, 0), cuts=8, deep=(0.70, 0.88), crack=None, soft=0.42, keep=(), flat=None):
    """One of the big stones that the giant is made of, struck by a chisel, with worn light edges.
    crack: (point, normal, gap) in parts of its half size. The stone is broken there, and you look into the dark.
    flat: (point, normal) in metres from its middle: one more straight cut."""
    b = chiseled(random.Random(seed), cuts, deep, keep)
    half = Vector((size[0] / 2, size[1] / 2, size[2] / 2))
    grow_to = lambda v: Vector((v.x * half.x, v.y * half.y, v.z * half.z))
    pieces = [(b, Vector((0, 0, 0)))]
    if crack:
        point, normal, gap = Vector(crack[0]), Vector(crack[1]).normalized(), crack[2]
        other = b.copy()
        cut(b, point, normal)
        cut(other, point, -normal)
        pieces = [(b, -normal * gap / 2), (other, normal * gap / 2)]
    m.push(at, rot)
    for piece, off in pieces:
        if flat:
            cut(piece, Vector((flat[0][0] / half.x, flat[0][1] / half.y, flat[0][2] / half.z)), Vector(flat[1]))
        pts = tidy([grow_to(v.co) + off for v in piece.verts], min(size) * 0.07)
        m.hull(pts, GIANT, bevel=soft * 0.8, light=0.26, vary=0.04, facevary=0.05, tone=moonlit)
        piece.free()
    if crack:  # the dark inside
        m.box((0, 0, 0), (size[0] * 0.72, size[1] * 0.72, size[2] * 0.72), DEEP, bevel=0, crooked=0, vary=0, facevary=0)
    m.pop()


def Giant():
    """A mountain that has sat down: cut boulders with worn edges, heavy arms, big hands on its knees, one round lamp for a head."""
    m = Model("Giant", 21)
    # The bus drives through here at the end: between the legs, up to 4.3 m to each side and 56.2 m high, there may be nothing
    boulder(m, 1, (0, 65.5, 18), (31, 17.5, 25), (4, 5, 0), 7, keep=((1, -1),))
    boulder(m, 2, (0.6, 79.0, 15.5), (35, 21, 26), (-7, -3, 2), 8, (0.68, 0.84), crack=((0.20, 0, 0), (0.92, 0.34, 0.1), 0.95))
    boulder(m, 3, (1.0, 84.0, 28.0), (38, 19, 21), (9, 4, -3), 8)
    for s in (-1, 1):
        k = 0 if s < 0 else 40  # the two sides are not the same stones
        boulder(m, 10 + k, (s * 14.6, 57.0, 20), (18, 21, 25), (0, s * 6, 0), 6, keep=((0, -s),))  # hips
        boulder(m, 11 + k, (s * 15.4, 63.4, 5.5), (16.5, 13.5, 24), (6, s * -5, s * 3), 8)  # thigh
        boulder(m, 12 + k, (s * 16.4, 55.6, -3.6), (16.5, 24, 16.5), (-5, s * 4, s * -2), 9, crack=((0.05, -0.1, 0), (0.80, s * 0.55 if s > 0 else 0.9, 0.0), 0.8) if s > 0 else None)  # shin and knee
        boulder(m, 13 + k, (s * 16.2, 47.2, -8.2), (19, 10.5, 21), (9, s * 3, 0), 7, (0.66, 0.82))  # foot
        for i, (x, w, z, tall) in enumerate(((8.9, 4.9, -18.6, 7.2), (13.7, 4.3, -20.0, 6.7), (18.1, 4.0, -19.7, 6.2), (22.2, 3.7, -18.0, 5.7))):
            boulder(m, 20 + i + k, (s * x, 42.4 + tall / 2, z), (w, tall, 7.4), (4, s * (i - 1.5) * -5, 0), 7, (0.74, 0.88), soft=0.36)
        # Shoulder, arm and hand are a part of their own: the giant shifts its weight (GiantLife.cs). Every finger is one too.
        arm = "Arm_1" if s < 0 else "Arm_2"
        m.part(arm, (s * 19.0, 88.0, 20.0))
        boulder(m, 14 + k, (s * 20.6, 85.0, 18.5), (20, 16, 21), (0, s * 12, s * -17), 9, (0.66, 0.84))  # shoulder
        boulder(m, 15 + k, (s * 26.0, 76.6, 13.5), (13.5, 17, 15), (-14, 0, s * 9), 8, (0.68, 0.86))  # upper arm
        boulder(m, 16 + k, (s * 23.2, 71.6, 3.8), (13.5, 12, 17), (8, s * -32, s * 5), 8, (0.68, 0.86))  # lower arm
        # The hands lie on the knees. The right one is flat, the left one holds on
        boulder(m, 17 + k, (s * 16.6, 72.4, -7.6), (17.5, 8.4, 13.5), (17, s * -8, s * -3), 7, (0.72, 0.88), keep=((1, -1),))
        for i, (x, long, w) in enumerate(((10.9, 9.6, 4.7), (16.0, 10.8, 4.9), (21.0, 9.4, 4.5))):
            lean = (-6 if s > 0 else 9) + i * 2
            m.part(f"Finger_{1 if s < 0 else 2}{i + 1}", (s * x, 71.8, -13.0))
            boulder(m, 30 + i + k, (s * x, 70.4 - long / 2 + 1.6, -14.6 + 0.5 * i + (0.6 if s < 0 else 0)), (w, long, 5.0), (lean, s * (i - 1) * -5, s * (i - 1) * 3), 7, (0.76, 0.90), soft=0.36)
        m.part(arm)
        boulder(m, 34 + k, (s * 7.6, 69.6, -8.2), (4.6, 7.8, 6.4), (-12, s * 12, s * 16), 7, (0.74, 0.88), soft=0.36)  # thumb
        m.part("Giant")
    # The collar in which the head turns
    m.lathe((-1.9, 87.6, 11.5), [(8.4, -4.0), (10.2, -3.4), (10.6, 0.0), (10.0, 0.9), (8.2, 1.0), (7.6, 0.0)], mix(GIANT, GIANT2, 0.35), sides=22, bevel=0, smooth=False, vary=0)
    # What it sits on: a heap of rock that goes down into the clouds. On the road it is under the ground
    for i, (x, y, z, w, h, d, yaw) in enumerate(((-15, 38.4, -7, 27, 15, 29, 6), (16, 38.2, -6, 25, 15.4, 31, -8), (0.5, 33.5, 4, 24, 15, 30, 12), (-14, 39, 21, 24, 13.6, 22, -14), (14, 39, 22, 25, 13.4, 21, 9), (-29, 33.5, 5, 17, 14, 24, 20), (29.5, 34, 3, 18, 14, 22, -18))):
        b = chiseled(random.Random(400 + i), 7, (0.62, 0.86))
        m.push((x, y - 0.6, z), (0, yaw, 0))
        m.hull(tidy([Vector((v.co.x * w / 2, v.co.y * h / 2, v.co.z * d / 2)) for v in b.verts], 0.8), mix("rock2", DEEP, 0.35), bevel=0.45 if i < 2 else 0, light=0.10, vary=0.05, tone=lambda p, n: mix("rock2", DEEP, 0.10) if n.y > 0.6 else None)
        b.free()
        m.pop()
    # Grass and trees have come while it sat still. Nobody knows for how long
    for x, z, wide, pines, turned in ((21.6, 17.0, 5.4, ((0.35, 0.1, 5.4), (-0.4, -0.25, 4.2), (0.1, 0.55, 3.4)), 0), (-23.0, 16.0, 4.4, ((-0.2, 0.0, 5.2), (0.45, -0.3, 3.4)), 40)):
        m.part("Arm_2" if x > 0 else "Arm_1")  # the trees stand on its shoulders and move with them
        p = m.skin((x, 120, z), (0, -1, 0), 90.0)[0]
        ledge(m, (p[0], p[1] - 0.2, p[2]), wide, pines, turned)
        m.part("Giant")
    p = m.skin((70, 58.0, -4.5), (-1, 0, 0), 90.0)[0]
    ledge(m, (p[0] - 1.6, p[1], p[2]), 4.6, ((0.35, -0.2, 5.2), (0.45, 0.45, 3.2)))

    # Between its legs it is only dark. The bus drives through here: the ending switches this part off
    m.part("Belly", (0, 0, 0))
    m.box((0, 51.2, 14.5), (9.4, 11.4, 2.0), DEEP, bevel=0, crooked=0, vary=0)

    # ---- the head: a round stone with one round eye. It turns around the point where the light comes from
    m.part("Head", (-2, 96, 0))
    rnd, pts = random.Random(77), []
    for ring, (up, wide, n, turned) in enumerate(((0.97, 0.30, 5, 0.3), (0.62, 0.80, 8, 0.0), (0.08, 1.02, 9, 0.35), (-0.50, 0.87, 8, 0.1), (-0.93, 0.44, 6, 0.5))):
        for i in range(n):
            a = 2 * math.pi * (i + turned) / n + rnd.uniform(-0.10, 0.10)
            r = wide * rnd.uniform(0.96, 1.03)
            pts.append(Vector((math.cos(a) * r * 12.4, (up + rnd.uniform(-0.03, 0.03)) * 12.6, math.sin(a) * r * 12.4)))
    whole = bmesh.new()
    for p in pts:
        whole.verts.new(p)
    bmesh.ops.convex_hull(whole, input=whole.verts)
    bmesh.ops.delete(whole, geom=[v for v in whole.verts if not v.link_faces], context="VERTS")
    middle = Vector((-2, 96.3, 11.0))
    cut(whole, Vector((0, 0, 2.2 - middle.z)), Vector((0, 0, -1)))  # the flat side with the eye
    for side in (1, -1):  # broken once, a long time ago
        half, way = whole.copy(), Vector((0.86, -0.50, 0.10)).normalized() * side
        cut(half, Vector((3.4, 5.6, 0)), way)
        m.push(tuple(middle - way * 0.30), (0, 0, 0))
        m.hull(tidy([v.co for v in half.verts], 1.0), GIANT, bevel=0.34, light=0.26, vary=0.0, facevary=0.05, tone=moonlit)
        m.pop()
        half.free()
    whole.free()
    m.ball(tuple(middle), (10.4, 10.6, 8.2), DEEP, detail=2, vary=0)
    m.lathe((-2, 96, 0), [(8.0, -2.6), (8.1, -0.2), (7.5, 0.5), (5.9, 0.9), (5.0, 0.7), (4.2, 0.1), (3.76, -0.6), (3.72, -2.0)], mix(GIANT, GIANT2, 0.75), sides=28, rot=(-90, 0, 0), smooth=True, vary=0, tone=lambda p, n: DEEP if p.z > 1.9 else None)
    # Two lids of stone slide in the ring, from above and from below: the lamp opens and narrows like an eye (GiantLife.cs).
    # Open they are hidden in the stone of the ring. (0, 0, 0) of each is the middle of the lamp.
    for name, side in (("Lid_Up", 1), ("Lid_Down", -1)):
        m.part(name, (-2, 96, 0))
        arc = [(-2 + math.cos(a) * 3.74, 96 + side * math.sin(a) * 3.74) for a in [math.pi * i / 12 for i in range(13)]]
        verts = [(x, y, 0.02) for x, y in arc] + [(x, y, 0.5) for x, y in arc]
        n = len(arc)
        faces = [tuple(range(n))[::side], tuple(range(n, 2 * n))[::-side]] + [((i, (i + 1) % n, n + (i + 1) % n, n + i))[::side] for i in range(n)]
        m.add(verts, faces, DEEP, vary=0, mat="rock")
        m.box((-2, 96 + side * 0.16, 0.0), (7.3, 0.32, 0.5), mix(GIANT, GIANT2, 0.6), bevel=0.08, crooked=0.03, mat="rock")  # its worn edge
    m.part("Head")
    # The head turns: a shadow of the shoulders painted on it would turn with it, so it only gets its own
    face_part = m.parts["Head"]
    clean, every = face_part["bm"].copy(), m.parts
    m.occlude(reach=6.0, strength=0.50, rays=26, ground=46.0)
    face_part["bm"] = clean
    m.parts = {"Head": face_part}
    m.occlude(reach=2.6, strength=0.40, rays=26)
    m.parts = every
    return m


VIEWS["Giant"] = [(8, 4), (-38, 6), (60, 12), (196, 22)]

# ================================================================ tools for round tin and cloth
def loft(m, rings, color, closed=True, caps=(False, False), skip=None, **more):
    """Skin over rings with the same number of points. skip(ring, point) leaves a hole."""
    n, verts, faces = len(rings[0]), [tuple(p) for r in rings for p in r], []
    for i in range(len(rings) - 1):
        for k in range(n if closed else n - 1):
            if skip and skip(i, k):
                continue
            j = (k + 1) % n
            faces.append((i * n + k, i * n + j, (i + 1) * n + j, (i + 1) * n + k))
    if caps[0]:
        faces.append(tuple(range(n)))
    if caps[1]:
        faces.append(tuple(range((len(rings) - 1) * n, len(rings) * n)))
    return m.add(verts, faces, color, **{"vary": 0.02, "facevary": 0.0, **more})


def round_rect(w, h, r, seg=3):
    """Points of a rectangle with round corners around (0, 0), against the clock."""
    out = []
    for cx, cy, a0 in ((w / 2 - r, h / 2 - r, 0), (-w / 2 + r, h / 2 - r, 90), (-w / 2 + r, -h / 2 + r, 180), (w / 2 - r, -h / 2 + r, 270)):
        for i in range(seg + 1):
            a = math.radians(a0 + 90 * i / seg)
            out.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    return out


def frame(m, w, h, r, wide, out, color, seg=3, back=0.02, **more):
    """A thick round window frame in the x-y plane, it looks to -z."""
    rings = []
    for grow, z in [(0.0, back), (0.0, -out * 0.75), (wide * 0.35, -out), (wide * 0.8, -out * 0.8), (wide, back)]:
        rings.append([(x, y, z) for x, y in round_rect(w + 2 * grow, h + 2 * grow, r + grow, seg)])
    return loft(m, rings, color, **more)


def face(m, pts, to, color, **more):
    """One flat face that looks along to. Unity does not draw its back."""
    bm = m.now["bm"]
    before = len(bm.faces)
    m.add([tuple(p) for p in pts], [tuple(range(len(pts)))], color, **{"vary": 0.0, "facevary": 0.0, **more})
    d = V(m.stack[-1][0] @ Vector(to))
    bm.faces.ensure_lookup_table()
    for f in bm.faces[before:]:
        f.normal_update()
        if f.normal.dot(d) < 0:
            f.normal_flip()
    return m


def plate(m, pts, z, color, **more):
    """A flat piece in the x-y plane that looks to -z."""
    return face(m, [(x, y, z) for x, y in pts], (0, 0, -1), color, **more)


def tube(m, pts, r, color, sides=6, closed=False, **more):
    """A bent pipe through the points."""
    pts, rings, up = [Vector(p) for p in pts], [], Vector((0.02, 1, 0.03)).normalized()
    n = len(pts)
    for i, p in enumerate(pts):
        a, b = (pts[i - 1], pts[(i + 1) % n]) if closed else (pts[max(0, i - 1)], pts[min(n - 1, i + 1)])
        d = (b - a).normalized()
        side = (d.cross(up) if abs(d.dot(up)) < 0.95 else d.cross(Vector((1, 0, 0)))).normalized()
        top = side.cross(d)
        rings.append([tuple(p + (side * math.cos(k * 2 * math.pi / sides) + top * math.sin(k * 2 * math.pi / sides)) * r) for k in range(sides)])
    if closed:
        rings.append(rings[0])
    return loft(m, rings, color, caps=(not closed, not closed), smooth=True, **more)


# ================================================================ the bus from outside
TIN, TIN2, TRIM = rgb("bus"), rgb("plum"), mix("cream", "#9c7b7d", 0.30)
DOOR0, DOOR1 = -3.23, -1.87
GLOWING = "#ffb445"
from road import round_


def Bus():
    m = Model("Bus", 12)
    X0, X1, Z0, Z1 = -3.72, 5.46, -0.38, 2.30
    MID = (Z0 + Z1) / 2

    def ring(y, inset, r=0.46, x0=X0, x1=X1, seg=4):
        """The outline of the bus from above at one height. The front is bent like the bow of a boat."""
        a, b, c, d = x0 + inset, x1 - inset, Z0 + inset, Z1 - inset
        pts = []
        for cx, cz, a0 in ((a + r, c + r, 180), (b - r, c + r, 270), (b - r, d - r, 0), (a + r, d - r, 90)):
            for i in range(seg + 1):
                t = math.radians(a0 + 90 * i / seg)
                pts.append((cx + math.cos(t) * r, y, cz + math.sin(t) * r))
            if a0 == 180:
                pts += [(max(x, a + r), y, c) for x in (DOOR0, DOOR1, -0.01, 1.69, 3.42)]  # between the windows
        pts.append((a - 0.16, y, MID))
        return pts
    hole = lambda i, k: k == 5  # between the two points of the door
    dirty = lambda p, n: mix(TIN2, "#333c40", max(0.0, 0.34 - 0.55 * max(0.0, p.y - 0.42))) if p.y < 1.04 else TIN2
    # plum below, orange above, a cream line around
    loft(m, [ring(0.42, 0.07), ring(0.60, 0.0), ring(1.24, 0.0)], TIN2, skip=hole, smooth=True, tone=dirty)
    loft(m, [ring(1.24, 0.0), ring(1.40, 0.0), ring(1.72, 0.01), ring(2.30, 0.03), ring(2.86, 0.055), ring(3.06, 0.07)], TIN, skip=hole, smooth=True, glow=0.10)
    for y, h, out in ((1.24, 0.07, 0.030), (1.56, 0.12, 0.050)):
        loft(m, [ring(y - h / 2, 0.0), ring(y - h * 0.32, -out), ring(y + h * 0.32, -out), ring(y + h / 2, 0.0)], TRIM, skip=hole, facevary=0.02)
    # the roof: old cream tin, a gutter around it, a little shade over the driver
    R = lambda y, inset, r: ring(y, inset, r, x0=X0 - 0.16)
    old = lambda p, n: mix("cream", "#9f8486", max(0.16, min(0.60, 0.50 - 0.9 * (p.y - 3.12))))
    loft(m, [R(3.02, 0.02, 0.5), R(3.02, -0.09, 0.56), R(3.10, -0.12, 0.58), R(3.17, -0.07, 0.56)], TRIM, facevary=0.02)
    loft(m, [R(3.15, -0.05, 0.54), R(3.33, 0.03, 0.56), R(3.49, 0.22, 0.60), R(3.59, 0.52, 0.52), R(3.64, 0.90, 0.40)], "cream", caps=(False, True), smooth=True, tone=old)
    # under it only darkness and iron
    m.box((0.1, 0.36, 1.0), (10.4, 0.30, 2.0), "shadow", bevel=0, crooked=0)

    # ---- the nose
    rings = []
    for x, w, h, low in ((-5.60, 0.40, 1.52, 0.62), (-5.52, 0.54, 1.68, 0.56), (-5.10, 0.64, 1.82, 0.5), (-4.50, 0.72, 1.90, 0.5), (-3.62, 0.84, 1.99, 0.5)):
        arch = []
        for i in range(9):
            c = math.cos(math.pi * i / 8)
            arch.append((x, h - 0.46 + 0.46 * math.sin(math.pi * i / 8), MID - w * math.copysign(abs(c) ** 0.75, c)))
        rings.append([(x, low, MID - w), *arch, (x, low, MID + w)])
    loft(m, rings, TIN2, closed=False, caps=(True, False), smooth=True)
    m.box((-4.55, 1.90, MID), (1.75, 0.07, 0.09), TRIM, rot=(0, 0, 5), bevel=0.02, crooked=0)
    for s, zc in ((-1, Z0), (1, Z1)):  # s: the side it looks to
        # fender: a thick round eyelid over the front wheel
        rings = []
        for i in range(10):
            a = math.radians(-14 + 208 * i / 9)
            rings.append([(-4.62 - math.cos(a) * r * 1.04, 0.56 + math.sin(a) * r, zc - s * dz) for r, dz in ((0.66, 0.0), (0.72, -0.10), (0.86, -0.12), (1.00, -0.02), (1.04, 0.22), (0.98, 0.60))])
        loft(m, rings, TIN2, closed=False, smooth=True, tone=dirty)
        # wheels: fat tyre, a tin cap that begins to rust
        for wx in (-4.62, 3.40):
            m.push((wx, 0.55, zc + s * 0.03), (s * 90, 0, 0))
            m.lathe((0, 0, 0), [(0.50, -0.17), (0.555, -0.12), (0.555, 0.10), (0.50, 0.155), (0.36, 0.165), (0.33, 0.12)], "#343b3e", sides=14, tone=lambda p, n: "#474f52" if abs(n.z) < 0.3 and int((math.atan2(p.y - 0.55, p.x - wx) + 9) * 7) % 2 else None)
            m.lathe((0, 0.05, 0), [(0.33, 0.0), (0.31, 0.07), (0.20, 0.10), (0.18, 0.15), (0.0, 0.18)], "metal", sides=10, tone=lambda p, n: "rust" if p.y < 0.36 else None)
            m.pop()
        # the lip over the rear wheel
        lip = []
        for i in range(9):
            a = math.radians(-8 + 196 * i / 8)
            lip.append([(3.40 - math.cos(a) * r, 0.55 + math.sin(a) * r, zc + s * dz) for r, dz in ((0.66, -0.06), (0.66, 0.10), (0.78, 0.12), (0.86, 0.0))])
        loft(m, lip, mix("plum", "cream", 0.12), closed=False)
        if s < 0:
            plate(m, [(3.40 - math.cos(math.radians(a)) * 0.68, 0.42 + math.sin(math.radians(a)) * 0.80) for a in range(0, 181, 20)], Z0 - 0.012, "shadow")
    # grille, bumpers, head lamps
    m.push((-5.62, 1.06, MID), (0, 90, 0))
    plate(m, round_rect(0.66, 0.92, 0.22, 3), 0.0, "shadow")
    frame(m, 0.62, 0.88, 0.20, 0.09, 0.08, "metal")
    for i in range(5):
        m.box((0, -0.32 + i * 0.16, -0.03), (0.62, 0.055, 0.06), "metal", bevel=0.015, crooked=0.006, rot=(0, 0, 5 if i == 3 else 0))
    m.pop()
    for x, s in ((-5.80, -1), (5.62, 1)):
        m.box((x, 0.56, MID), (0.17, 0.27, 3.0), "metal", bevel=0.05, crooked=0.015)
        m.box((x - s * 0.22, 0.56, Z0 - 0.13), (0.52, 0.25, 0.15), "metal", rot=(0, 0, s * -2), bevel=0.05, crooked=0.015)
        for z in (MID - 0.6, MID + 0.6):
            m.box((x + s * 0.03, 0.60, z), (0.22, 0.42, 0.17), "metal", bevel=0.05, crooked=0.01)
    for z, yaw, dip in ((Z0 + 0.10, 28, 0), (Z1 - 0.10, -28, -9)):
        m.push((-5.42, 1.30, z), (dip, yaw, 90))
        m.lathe((0, 0, 0), [(0.10, -0.20), (0.22, -0.08), (0.27, 0.06), (0.27, 0.14), (0.21, 0.16)], "metal", sides=12)
        m.part("Lamp_glass").lathe((0, 0, 0), [(0.21, 0.13), (0.17, 0.22), (0.08, 0.27), (0, 0.28)], GLOWING, sides=10, vary=0, glow=1.0).part("Bus")
        m.pop()
    # tail lamp at the corner, small
    m.box((5.34, 1.02, Z0 - 0.03), (0.17, 0.26, 0.10), "metal", bevel=0.03)
    m.part("Lamp_glass").box((5.34, 1.02, Z0 - 0.08), (0.11, 0.19, 0.06), GLOWING, bevel=0, crooked=0, vary=0, glow=1.0).part("Bus")
    # windshield: two panes that meet in the middle, wipers that have stopped somewhere
    for s in (-1, 1):
        a, b = Vector((X0 - 0.13, 0, MID + s * 0.10)), Vector((X0 + 0.05, 0, MID + s * 0.98))
        c, way = (a + b) / 2, (b - a) * s
        m.push((c.x - 0.10, 2.46, c.z), (0, math.degrees(math.atan2(-way.z, way.x)), 0))
        frame(m, 0.74, 0.80, 0.16, 0.09, 0.06, TRIM)
        m.part("Window_1_glass")
        plate(m, round_rect(0.76, 0.82, 0.16, 3), -0.015, GLOWING, glow=1.0)
        m.part("Bus")
        m.log((0.18 * s, -0.36, -0.06), (-0.05, 0.05 + 0.1 * s, -0.05), 0.022, "shadow", sides=4, bevel=0)
        m.pop()

    # ---- windows: seats behind them, one is mended with tape, the last one has a curtain
    def pane(name, x, w, seats, y=2.30, h=1.16):
        m.push((x, y, Z0 + 0.03), (0, 0, m.r(-0.6, 0.6)))
        frame(m, w, h, 0.20, 0.10, 0.075, TRIM)
        m.part(name)
        plate(m, round_rect(w + 0.03, h + 0.03, 0.20, 3), -0.022, GLOWING, glow=1.0)
        m.part("Bus")
        for sx, sw, sh in seats:
            x0, x1, low = max(-w / 2, sx - sw / 2), min(w / 2, sx + sw / 2), -h / 2
            plate(m, [(x0, low), (x0, low + sh - 0.10), (x0 + 0.05, low + sh - 0.02), (x0 + 0.14, low + sh), (x1 - 0.14, low + sh), (x1 - 0.05, low + sh - 0.02), (x1, low + sh - 0.10), (x1, low)], -0.030, "#7a3a3f", glow=0.25)

    def rider(n, x, y, r, kind):
        """Somebody from house n already sits there: only a dark shape in the light. Each one is a part of its own (BusRiders.cs)."""
        m.part(f"Rider_{n}")
        z, c = -0.026, "#421f21"
        plate(m, [(x - r * 1.25, -0.56), (x - r * 1.2, y - r * 1.5), (x - r * 0.6, y - r * 0.9), (x + r * 0.6, y - r * 0.9), (x + r * 1.3, y - r * 1.5), (x + r * 1.4, -0.56)], z, c)
        plate(m, round_(x, y, r, r * 0.96, 12), z, c), plate(m, round_(x - r * 0.95, y - r * 0.2, r * 0.28, r * 0.24, 7), z, c)  # they look to the front
        if kind == "hat":
            plate(m, [(x - r * 1.7, y + r * 0.55), (x - r * 0.8, y + r * 0.75), (x - r * 0.7, y + r * 1.6), (x + r * 0.7, y + r * 1.7), (x + r * 0.85, y + r * 0.75), (x + r * 1.6, y + r * 0.5), (x, y + r * 0.35)], z, c)
        elif kind == "round":
            plate(m, round_(x - r * 0.35, y + r * 0.95, r * 0.36, r * 0.36, 9), z, c), plate(m, round_(x + r * 0.7, y + r * 0.8, r * 0.36, r * 0.36, 9), z, c)
        elif kind == "long":
            plate(m, round_(x + r * 0.1, y + r * 1.55, r * 0.26, r * 0.9, 9, 8), z, c), plate(m, round_(x + r * 0.8, y + r * 1.25, r * 0.26, r * 0.85, 9, -28), z, c)
        elif kind == "pointed":
            plate(m, [(x - r * 0.75, y + r * 0.5), (x - r * 0.35, y + r * 1.75), (x + r * 0.15, y + r * 0.8)], z, c), plate(m, [(x + r * 0.2, y + r * 0.8), (x + r * 0.75, y + r * 1.65), (x + r * 0.9, y + r * 0.3)], z, c)
        elif kind == "bobble":
            plate(m, [(x - r * 1.02, y + r * 0.2), (x - r * 0.75, y + r * 1.0), (x + r * 0.1, y + r * 1.5), (x + r * 0.85, y + r * 0.9), (x + r * 1.02, y + r * 0.15)], z, c), plate(m, round_(x + r * 0.15, y + r * 1.62, r * 0.3, r * 0.3, 8), z, c)
        elif kind == "bun":
            plate(m, round_(x + r * 0.95, y + r * 0.6, r * 0.45, r * 0.42, 9), z, c)
        m.part("Bus")
    pane("Window_2_glass", -0.86, 1.24, [(-0.36, 0.40, 0.40), (0.34, 0.42, 0.36)])
    rider(1, -0.33, 0.02, 0.155, "hat"), rider(2, 0.33, -0.09, 0.125, "round")
    m.pop()
    pane("Window_3_glass", 0.84, 1.24, [(-0.10, 0.44, 0.38), (0.62, 0.40, 0.40)])
    rider(3, -0.12, 0.05, 0.15, "bun"), rider(4, 0.42, 0.0, 0.145, "pointed")
    for a in (38, -46):  # somebody has mended the crack with two strips
        m.box((0.26, 0.20, -0.045), (0.62, 0.085, 0.015), "stone2", rot=(0, 0, a), bevel=0, crooked=0.006)
    m.pop()
    pane("Window_4_glass", 2.54, 1.24, [(0.12, 0.44, 0.37)])
    rider(5, -0.36, 0.06, 0.15, "long"), rider(6, 0.16, 0.05, 0.16, "hat")
    m.pop()
    pane("Window_5_glass", 4.29, 1.42, [(-0.30, 0.42, 0.40)])
    rider(7, -0.24, -0.08, 0.125, "bobble"), rider(8, 0.24, 0.03, 0.15, "round")
    for s, reach in ((-1, 0.24), (1, 0.40)):
        x = s * 0.71
        plate(m, [(x, 0.55), (x - s * reach, 0.56), (x - s * reach * 0.9, 0.2), (x - s * reach * 0.45, -0.18), (x - s * reach * 0.6, -0.34), (x, -0.40)], -0.034, "#784043", glow=0.15)
        m.box((x - s * reach * 0.42, -0.17, -0.045), (reach * 0.95, 0.07, 0.03), TRIM, bevel=0, crooked=0.01, rot=(0, 0, s * 9))
    m.pop()

    # ---- the back window, through which the end looks at the road (Bus_Inside). The back seat stands behind it
    m.push((X1 - 0.055, 2.28, MID), (0, -90, 0.5))
    frame(m, 1.62, 1.02, 0.24, 0.11, 0.075, TRIM)
    m.part("Window_5_glass")
    plate(m, round_rect(1.65, 1.05, 0.24, 3), -0.022, GLOWING, glow=1.0)
    m.part("Bus")
    plate(m, [(-0.70, -0.51), (-0.68, -0.20), (-0.58, -0.12), (0.58, -0.12), (0.68, -0.20), (0.70, -0.51)], -0.030, "#7a3a3f", glow=0.25)
    m.pop()

    # ---- the open door: warm inside, three steps, a pole, the first seats
    m.push(((DOOR0 + DOOR1) / 2, 0, Z0))
    w, left, right, deep, top = DOOR1 - DOOR0, -0.80, 1.95, 2.52, 2.98
    face(m, [(left, 0.5, deep), (right, 0.5, deep), (right, top, deep), (left, top, deep)], (0, 0, -1), "#d87a2f", glow=0.72)
    for x, to in ((left, 1), (right, -1)):
        face(m, [(x, 0.5, 0.06), (x, 0.5, deep), (x, top, deep), (x, top, 0.06)], (to, 0, 0), "#c96f33", glow=0.62)
    face(m, [(left, top, 0.06), (right, top, 0.06), (right, top, deep), (left, top, deep)], (0, -1, 0), "#d98a45", glow=0.62)
    for x0, x1 in ((left, -w / 2), (w / 2, right)):
        face(m, [(x0, 0.5, 0.07), (x1, 0.5, 0.07), (x1, top, 0.07), (x0, top, 0.07)], (0, 0, 1), "#8a4030", glow=0.5)
    for i, (high, z0, z1) in enumerate(((0.46, -0.02, 0.36), (0.73, 0.34, 0.68), (1.00, 0.66, 2.52))):
        m.box((0.57 if i == 2 else 0, high - 0.14, (z0 + z1) / 2), (2.7 if i == 2 else w + 0.02, 0.27, z1 - z0), "wood2", bevel=0.02, crooked=0, tone=lambda p, n: "#a8623f" if n.y > 0.7 else "#52282b", glow=0.18)
        m.box((0, high - 0.005, z0 + 0.02), (w + 0.02, 0.05, 0.07), TRIM, bevel=0.015, crooked=0.004, glow=0.12)
    for x, z in ((-0.62, 1.95), (0.62, 1.95), (0.90, 1.18)):  # seats
        m.box((x, 1.72, z), (0.12, 0.86, 0.74), "#5c282c", bevel=0.05, glow=0.25)
        m.box((x - 0.26, 1.36, z), (0.50, 0.16, 0.74), "#5c282c", bevel=0.05, glow=0.25)
        m.box((x - 0.24, 1.14, z), (0.12, 0.30, 0.5), "#401c1e", bevel=0, glow=0.15)
    m.log((0.48, 0.98, 0.86), (0.48, 2.98, 0.86), 0.036, "#d9a05c", sides=6, bevel=0, glow=0.35)
    m.part("Door_glass")
    for x in (-0.56, 0.42, 1.36):
        m.push((x, 2.26, 2.50))
        plate(m, round_rect(0.76, 0.84, 0.15, 2), 0, GLOWING, glow=1.0)
        m.pop()
    m.lathe((0, 2.98, 1.3), [(0, -0.14), (0.17, -0.10), (0.20, 0)], GLOWING, sides=8, vary=0, glow=1.0)
    m.part("Bus")
    # frame, a folded leaf on each side, the handle that every hand has polished
    path = [(-w / 2, 0.42), (-w / 2, 2.72), (-w / 2 + 0.07, 2.90), (-w / 2 + 0.25, 2.98), (w / 2 - 0.25, 2.98), (w / 2 - 0.07, 2.90), (w / 2, 2.72), (w / 2, 0.42)]
    rings = []
    for grow, z in ((-0.02, 0.10), (-0.02, -0.05), (0.03, -0.08), (0.10, -0.06), (0.12, 0.02)):
        rings.append([(x + (grow if x > 0 else -grow), y + (grow if y > 2.71 else 0), z) for x, y in path])
    loft(m, rings, TRIM, closed=False, facevary=0.02)
    for s in (-1, 1):  # the two upper corners, so the frame is round but the wall is closed
        plate(m, [(s * (w / 2 + 0.02), 2.68), (s * (w / 2 + 0.02), 3.06), (0, 3.06), (0, 2.99), (s * (w / 2 - 0.25), 2.99), (s * (w / 2 - 0.05), 2.90)], 0.03, TIN)
    for s, side in ((-1, "left"), (1, "right")):  # each turns around its own hinge, and together they close the door (BusDoor.cs)
        m.part("Leaf_" + side, ((DOOR0 + DOOR1) / 2 + s * (w / 2 + 0.03), 0, Z0 - 0.02))
        m.push((s * (w / 2 + 0.03), 0, -0.02))
        for k, z in enumerate((-0.185, -0.53)):
            m.box((s * 0.012 * k, 1.68, z), (0.075, 2.42, 0.335), "plum", bevel=0.025, crooked=0.006)
            for f in (-1, 1):
                m.box((s * 0.012 * k + f * 0.040, 2.18, z), (0.012, 0.95, 0.20), "#c9803f", bevel=0, crooked=0, glow=0.22)
        for y in (0.85, 2.55):
            m.box((s * 0.006, y, -0.357), (0.12, 0.15, 0.08), "metal", bevel=0.02, crooked=0)
        m.pop()
    m.part("Bus")
    x = w / 2 + 0.24
    tube(m, [(x, 1.18, 0.0), (x, 1.24, -0.13), (x, 1.6, -0.15), (x, 2.0, -0.13), (x, 2.06, 0.0)], 0.034, "metal")
    # the step that folds out
    m.box((0, 0.20, -0.42), (1.42, 0.10, 0.52), "wood2", bevel=0.03, crooked=0.012, light=0.32)
    m.box((0, 0.205, -0.66), (1.46, 0.13, 0.07), TRIM, bevel=0.02, crooked=0.006)
    for x in (-0.55, 0.55):
        m.box((x, 0.29, -0.16), (0.08, 0.10, 0.50), "metal", rot=(16, 0, 0), bevel=0.02, crooked=0)
    m.pop()

    # ---- on the roof: what the village has packed
    for i in range(6):
        m.box((2.05, 3.76, 0.28 + i * 0.27), (4.9 + m.r(-0.12, 0.12), 0.07, 0.235), "rust", bevel=0.02, crooked=0.01, vary=0.12)
    for x in (-0.2, 1.3, 2.8, 4.3):
        m.box((x, 3.68, MID), (0.13, 0.10, 1.75), "metal", bevel=0.02, crooked=0)
    tube(m, [(2.05 + x, 4.12, MID + z) for x, z in round_rect(5.1, 1.78, 0.34, 3)], 0.045, "metal", closed=True)
    for x, z in [(x, MID + s * 0.89) for s in (-1, 1) for x in (-0.1, 1.35, 2.75, 4.2)] + [(-0.5, MID), (4.6, MID)]:
        m.log((x, 3.62, z), (x, 4.12, z), 0.042, "metal", sides=5, bevel=0)
    # a trunk, a mattress with a rope around it, a chair upside down: nobody knows for how long they will be gone
    m.push((0.75, 3.80, 0.95), (0, 7, 0)).box((0, 0.27, 0), (1.10, 0.54, 0.72), "wood2", bevel=0.06, crooked=0.02)
    m.box((0, 0.56, 0), (1.14, 0.12, 0.76), "roof2", bevel=0.05, crooked=0.02)
    for x in (-0.34, 0.34):
        m.box((x, 0.31, 0), (0.12, 0.64, 0.78), "rust", bevel=0.02, crooked=0.005)
    m.pop()
    m.push((2.35, 4.10, 0.98), (0, -5, 0))
    spiral = lambda u, v: ((v - 0.5) * 1.25, math.sin(u * 13.5) * (0.33 - 0.20 * u), math.cos(u * 13.5) * (0.33 - 0.20 * u))
    m.sheet(spiral, 20, 1, "#87939a", thick=0.055)
    for x in (-0.36, 0.36):
        m.lathe((x, 0, 0), [(0.33, -0.03), (0.355, -0.03), (0.355, 0.03), (0.33, 0.03)], "hay", sides=12, rot=(0, 0, 90))
    m.pop()
    m.push((3.75, 3.82, 0.90), (0, 24, 0)).box((0, 0.44, 0), (0.62, 0.09, 0.60), "stone", bevel=0.03, crooked=0.015)
    m.box((0, 0.20, 0.27), (0.60, 0.42, 0.08), "stone", bevel=0.03, crooked=0.015)
    for x, z, t in ((-0.25, -0.24, 0.46), (0.25, -0.24, 0.50), (-0.25, 0.24, 0.48), (0.25, 0.24, 0.26)):  # one leg is broken
        m.log((x, 0.46, z), (x * 1.12, 0.46 + t, z * 1.12), 0.05, "stone2", sides=5, bevel=0.01)
    m.pop()
    # mirror
    tube(m, [(-3.42, 1.95, Z0), (-3.62, 1.98, Z0 - 0.26), (-3.72, 2.22, Z0 - 0.32), (-3.72, 2.34, Z0 - 0.32)], 0.03, "metal", sides=5)
    m.ball((-3.74, 2.52, Z0 - 0.33), (0.07, 0.24, 0.18), "metal", detail=1, smooth=False)

    # ---- what the years have done: a new piece of tin that never got its color, a flap, bitten edges
    m.push((0, 0, Z0))
    m.box((-0.72, 0.90, -0.012), (1.02, 0.54, 0.03), "#774043", bevel=0.012, crooked=0.01)
    for x in (-1.15, -0.72, -0.29):
        for y in (0.68, 1.11):
            m.box((x, y, -0.035), (0.05, 0.05, 0.03), "metal", bevel=0.012, crooked=0)
    m.box((1.62, 0.84, -0.012), (0.92, 0.46, 0.03), "plum", bevel=0.015, crooked=0.006, light=0.35)
    m.box((1.24, 0.84, -0.04), (0.09, 0.12, 0.04), "metal", bevel=0.01, crooked=0)
    rnd = random.Random(6)
    for x, y, a, b in ((-1.45, 0.62, 0.20, 0.05), (0.45, 0.64, 0.34, 0.05), (0.62, 1.245, 0.24, 0.05), (-0.10, 0.62, 0.13, 0.05), (4.72, 0.64, 0.42, 0.06), (4.55, 1.25, 0.30, 0.05), (2.62, 1.23, 0.16, 0.06), (3.05, 1.56, 0.13, 0.04), (4.9, 1.56, 0.12, 0.05)):
        pts = [(x + math.cos(t * 2 * math.pi / 7) * a * rnd.uniform(0.6, 1.1), y + math.sin(t * 2 * math.pi / 7) * b * rnd.uniform(0.6, 1.15)) for t in range(7)]
        plate(m, pts, -0.054 if y == 1.56 else -0.036 if y > 1.2 else -0.004, "rust")
    # a child has waited here with a piece of chalk, and has drawn a rabbit
    def line(pts, wide=0.012):
        for a, b in zip(pts, pts[1:]):
            dx, dy = b[0] - a[0], b[1] - a[1]
            k = wide / math.hypot(dx, dy)
            plate(m, [(a[0] + dy * k, a[1] - dx * k), (b[0] + dy * k, b[1] - dx * k), (b[0] - dy * k, b[1] + dx * k), (a[0] - dy * k, a[1] + dx * k)], -0.006, "crystal")
    line([(2.36 + 0.11 * math.cos(t * 0.785), 0.92 + 0.10 * math.sin(t * 0.785)) for t in range(9)])
    line([(2.30, 1.00), (2.20, 1.02), (2.13, 0.90), (2.13, 0.76), (2.19, 0.74), (2.26, 0.88)])
    line([(2.42, 1.00), (2.52, 1.03), (2.60, 0.92), (2.61, 0.78), (2.55, 0.75), (2.47, 0.88)])
    m.pop()
    m.occlude(reach=0.7, strength=0.45, rays=22, ground=0.0)
    return m


VIEWS["Bus"] = [(-6, 6), (24, 10)]

# ================================================================ the bus from inside
def tufted(m, x, z, color="giant2", patch=None):
    """One seat for two small people. x, z: like in End.cs; you sit at a height of 1.02 and look to +z."""
    c = lambda k: mix(color, "shadow", k)
    for i in (-1, 0, 1):
        m.box((x + i * 0.25, 1.385, z - 0.385), (0.245, 0.62, 0.15), c(0.10 + 0.05 * abs(i)), bevel=0.05, crooked=0.008, vary=0.03, glow=0.08, edge=mix(color, "#a2b1b8", 0.45))
        m.box((x + i * 0.25, 0.945, z - 0.03), (0.245, 0.15, 0.62), c(0.05 * abs(i)), bevel=0.05, crooked=0.008, vary=0.03, glow=0.08, edge=mix(color, "#a2b1b8", 0.45))
    m.box((x, 1.37, z - 0.455), (0.74, 0.66, 0.04), "wood2", bevel=0, crooked=0.004, glow=0.08)
    m.box((x, 1.715, z - 0.40), (0.80, 0.06, 0.13), "wood2", bevel=0.02, crooked=0.004, glow=0.08)
    tube(m, [(x - 0.20, 1.73, z - 0.40), (x - 0.18, 1.80, z - 0.40), (x + 0.18, 1.80, z - 0.40), (x + 0.20, 1.73, z - 0.40)], 0.018, "metal", sides=5)
    m.box((x, 0.85, z - 0.03), (0.78, 0.06, 0.62), "wood2", bevel=0, crooked=0.004, glow=0.08)
    for s in (-1, 1):
        m.box((x + s * 0.27, 0.72, z - 0.06), (0.09, 0.24, 0.42), "wood", bevel=0, crooked=0.004, glow=0.05)
    if patch:
        px, py, col = patch
        m.push((x + px, py, z - 0.303))
        m.box((0, 0, 0), (0.17, 0.15, 0.012), col, rot=(0, 0, 9), bevel=0, crooked=0.01, glow=0.08)
        for a in range(4):
            m.push((0, 0, 0.004), (0, 0, 9 + a * 90))
            for k in (-0.045, 0.045):
                m.box((k, 0.078, 0), (0.010, 0.040, 0.012), "hay", bevel=0, crooked=0)
            m.pop()
        m.pop()


def Bus_Inside():
    """The room you look back from. The middle of the bus is x = 0, it drives to +z."""
    m = Model("Bus_Inside", 5)
    POSTS, wall, low = (-4.6, -2.9, -1.5, -0.1, 1.3, 2.7, 4.6), mix("bus", "#693236", 0.35), mix("plum", "#693236", 0.3)
    # floor: long boards, and a runner that many feet have worn
    for i in range(6):
        x = -1.35 + (i + 0.5) * 0.45
        cut_at = m.r(-2.5, 2.8)
        for a, b in ((-4.6, cut_at), (cut_at, 4.8)):
            m.box((x, 0.55, (a + b) / 2), (0.435, 0.10, b - a - 0.02), "wood2", bevel=0, crooked=0.003, vary=0.12, glow=0.06)
    face(m, [(-1.35, 0.56, -4.6), (1.35, 0.56, -4.6), (1.35, 0.56, 4.8), (-1.35, 0.56, 4.8)], (0, 1, 0), "shadow")
    for i in range(6):
        z0, z1 = -3.6 + i * 1.4, -3.6 + (i + 1) * 1.4
        m.box((0.01 * (i % 2), 0.607, (z0 + z1) / 2), (0.60 - 0.02 * (i % 2), 0.02, z1 - z0), mix("plum", "rust", 0.25 + 0.1 * (i % 3)), bevel=0, crooked=0.008, vary=0.05, glow=0.06)
    # ceiling: a warm vault, brighter where a lamp hangs
    LAMPS = (-2.2, 1.2)
    rows = [-4.6 + 9.4 * i / 14 for i in range(15)]
    for a, b in zip(rows, rows[1:]):
        near = max(0.0, 1 - min(abs((a + b) / 2 - l) for l in LAMPS) / 1.5)
        for i in range(8):
            q = lambda k: (-1.36 + 2.72 * k / 8, 2.74 + 0.27 * math.sin(math.pi * k / 8) ** 0.7)
            (x0, y0), (x1, y1) = q(i), q(i + 1)
            mid = 1 - abs(i - 3.5) / 4.5
            face(m, [(x0, y0, a), (x1, y1, a), (x1, y1, b), (x0, y0, b)], (0, -1, 0), mix("#774d50", "#ffc070", near * mid * 0.85), glow=0.16 + 0.50 * near * mid)
    for z in POSTS[1:-1]:
        rib = [(-1.36 + 2.72 * k / 8, 2.74 + 0.27 * math.sin(math.pi * k / 8) ** 0.7 - 0.02) for k in range(9)]
        for (x0, y0), (x1, y1) in zip(rib, rib[1:]):
            m.log((x0, y0, z + 0.08), (x1, y1, z + 0.08), 0.045, "wood2", sides=4, bevel=0, wobble=0, glow=0.08)
    for s in (-1, 1):
        x = s * 1.35
        m.box((x, 0.98, 0.1), (0.10, 0.96, 9.4), low, bevel=0, crooked=0, glow=0.06)
        for i in range(6):  # panels between the posts, and the rail under the windows
            z0, z1 = POSTS[i] + 0.16, POSTS[i + 1]
            m.box((x - s * 0.055, 0.98, (z0 + z1) / 2), (0.03, 0.62, z1 - z0 - 0.12), mix(low, "plum", 0.5), bevel=0.02, crooked=0.004, glow=0.06)
            m.push((x - s * 0.02, 2.025, (z0 + z1) / 2), (0, s * 90, 0))
            frame(m, z1 - z0 - 0.10, 1.05, 0.17, 0.07, 0.05, mix(TRIM, "#8a5b5e", 0.35), back=0.04, glow=0.10)
            for a in range(4):  # the round corners are closed
                r, w, h = 0.17, (z1 - z0) / 2 + 0.02, 0.60
                sx, sy = (1, 1, -1, -1)[a], (1, -1, -1, 1)[a]
                cx, cy = (z1 - z0 - 0.10) / 2 - r, 1.05 / 2 - r
                arc = [(sx * (cx + math.cos(math.radians(t)) * r), sy * (cy + math.sin(math.radians(t)) * r)) for t in (0, 30, 60, 90)]
                plate(m, [(sx * w, sy * cy)] + arc + [(sx * cx, sy * h), (sx * w, sy * h)], 0.03, wall, glow=0.12)
            m.pop()
        m.box((x - s * 0.05, 1.445, 0.1), (0.16, 0.08, 9.4), "wood2", bevel=0.02, crooked=0.004, glow=0.08)
        m.box((x, 2.74, 0.1), (0.10, 0.30, 9.4), wall, bevel=0, crooked=0, glow=0.12)
        for z in POSTS:
            m.box((x, 2.03, z + 0.08), (0.10, 1.22, 0.18), wall, bevel=0.02, crooked=0.004, glow=0.12)
        # a rail for hands under the ceiling, with loops of leather
        m.log((s * 0.42, 2.80, -4.4), (s * 0.42, 2.80, 4.7), 0.022, "metal", sides=6, bevel=0, wobble=0, glow=0.10)
        for i, z in enumerate((-3.2, -1.9, -0.5, 0.75) if s < 0 else (-3.7, -2.4, -1.1, 0.35)):
            m.push((s * 0.42, 2.80, z), (0, 0, s * (3 + i * 2)))
            m.box((0, -0.10, 0), (0.035, 0.20, 0.03), "rust", bevel=0, crooked=0.003, glow=0.10)
            tube(m, [(0, -0.19, 0), (0, -0.25, -0.06), (0, -0.33, -0.05), (0, -0.35, 0), (0, -0.33, 0.05), (0, -0.25, 0.06)], 0.014, "hay", sides=4, closed=True, glow=0.10)
            m.pop()
        # the pole to hold on
        m.log((s * 0.42, 0.98, 1.385), (s * 0.42, 2.98, 1.385), 0.026, "hay", sides=8, bevel=0, wobble=0, glow=0.10)
        for y in (1.0, 2.80):
            m.lathe((s * 0.42, y, 1.385), [(0.045, -0.03), (0.045, 0.03)], "metal", sides=8, glow=0.10)
    # the back: a wall with the big window, a shelf, a long bench
    m.box((0, 0.93, -4.56), (2.7, 0.86, 0.12), low, bevel=0, crooked=0, glow=0.06)
    m.box((0, 2.88, -4.56), (2.7, 0.28, 0.12), wall, bevel=0, crooked=0, glow=0.12)
    for s in (-1, 1):
        m.box((s * 1.225, 2.06, -4.56), (0.29, 1.42, 0.12), wall, bevel=0, crooked=0, glow=0.12)
    m.push((0, 2.06, -4.50), (0, 180, 0))
    frame(m, 2.10, 1.32, 0.24, 0.10, 0.07, mix(TRIM, "#8a5b5e", 0.30), seg=4, back=0.05, glow=0.10)
    for sx in (-1, 1):
        for sy in (-1, 1):
            arc = [(sx * (0.81 + math.cos(math.radians(t)) * 0.24), sy * (0.42 + math.sin(math.radians(t)) * 0.24)) for t in (0, 22, 45, 68, 90)]
            plate(m, [(sx * 1.1, sy * 0.42)] + arc + [(sx * 0.81, sy * 0.70), (sx * 1.1, sy * 0.70)], 0.03, wall, glow=0.12)
    m.pop()
    m.box((0, 1.325, -4.47), (2.3, 0.07, 0.24), "wood2", bevel=0.02, crooked=0.006, glow=0.08)
    m.box((0, 0.74, -4.08), (2.64, 0.28, 0.74), "wood", bevel=0.02, crooked=0.004, glow=0.05)
    for i in range(6):
        m.box((-1.08 + i * 0.432, 0.945, -4.09), (0.425, 0.16, 0.80), mix("giant2", "shadow", 0.05 * (i % 3)), bevel=0.055, crooked=0.008, vary=0.03, glow=0.08, edge=mix("giant2", "#a2b1b8", 0.45))
    # eight seats, in the order in which the houses go dark
    patches = {1: (-0.12, 1.47, "tree"), 4: (0.16, 1.30, "plum"), 6: (0.05, 1.50, "hay")}
    for i in range(8):
        tufted(m, 0.8 if i % 2 == 0 else -0.8, 2.0 - i // 2 * 1.4, patch=patches.get(i))
    # above the windows: a net with what was too good for the roof
    for s, z0, z1 in ((-1, -2.8, 1.2), (1, -4.2, -0.2)):
        for x, y in ((s * 0.98, 2.60), (s * 1.26, 2.56)):
            m.log((x, y, z0), (x, y, z1), 0.018, "metal", sides=5, bevel=0, wobble=0, glow=0.10)
        n = 8
        for i in range(n + 1):
            z = z0 + (z1 - z0) * i / n
            m.log((s * 0.98, 2.60, z), (s * 1.28, 2.56, z), 0.012, "metal", sides=4, bevel=0, wobble=0, glow=0.10)
    m.box((-1.12, 2.68, 0.45), (0.24, 0.17, 0.52), "rust", rot=(0, 4, 6), bevel=0.03, crooked=0.01, glow=0.10)
    m.box((-1.12, 2.68, 0.45), (0.25, 0.18, 0.05), "hay", rot=(0, 4, 6), bevel=0.01, crooked=0.004, glow=0.10)
    m.lathe((-1.12, 2.60, -1.4), [(0.15, 0), (0.15, 0.14), (0.165, 0.14), (0.165, 0.19), (0, 0.20)], "wall2", sides=12, glow=0.10)
    m.box((1.12, 2.67, -2.2), (0.22, 0.16, 0.60), "tree2", rot=(0, -3, -6), bevel=0.05, crooked=0.02, glow=0.10)
    m.log((1.14, 2.63, -0.95), (1.10, 2.62, -0.25), 0.045, "plum", r1=0.015, sides=6, bevel=0, glow=0.10)
    # a ball has rolled under a seat. Whose?
    m.ball((-0.62, 0.70, -1.05), (0.09, 0.09, 0.09), "rust", detail=1, smooth=True, glow=0.06)
    # lamps: glass bowls in a tin ring
    for z in LAMPS:
        m.lathe((0, 3.0, z), [(0.21, -0.10), (0.23, -0.05), (0.20, 0.0)], "metal", sides=12, glow=0.15)
        m.part("Lamps_glass").lathe((0, 3.0, z), [(0, -0.20), (0.11, -0.175), (0.18, -0.12), (0.195, -0.08)], GLOWING, sides=12, vary=0, glow=1.0).part("Bus_Inside")
    m.occlude(reach=0.55, strength=0.42, rays=20, ignore=("Lamps_glass",))
    return m


VIEWS["Bus_Inside"] = [(0, 10), (200, 30)]


# ================================================================ who sits in it
def lantern(m, at, big=1.0, lit="Lantern_glass"):
    """The light of a house, carried away from it."""
    home = m.name
    m.push(at, (0, m.r(-20, 20), m.r(-4, 4)), big)
    m.lathe((0, 0, 0), [(0.085, -0.13), (0.100, -0.115), (0.100, -0.085), (0.080, -0.075)], "plum", sides=8, bevel=0.006)
    m.lathe((0, 0, 0), [(0.080, 0.075), (0.108, 0.085), (0.100, 0.115), (0.050, 0.150), (0.020, 0.155)], "plum", sides=8, bevel=0.006)
    for i in range(4):
        a = math.radians(45 + i * 90)
        m.box((math.cos(a) * 0.080, 0, math.sin(a) * 0.080), (0.018, 0.16, 0.018), "plum", rot=(0, -45 - i * 90, 0), bevel=0, crooked=0)
    tube(m, [(math.cos(math.radians(t)) * 0.042, 0.195 + math.sin(math.radians(t)) * 0.045, 0) for t in range(0, 360, 60)], 0.011, "plum", sides=4, closed=True)
    m.part(lit).lathe((0, 0, 0), [(0.066, -0.078), (0.074, 0), (0.066, 0.078)], GLOWING, sides=8, vary=0, glow=1.0).part(home)
    m.pop()


def bead(m, x, y, r=0.026, start=1.0):
    """A black glass eye with a small white light, sewn on where the face is."""
    p, n = m.skin((x, y, start), (0, 0, -1))
    m.ball(p, (r, r * 1.15, r * 0.62), "#1d2326", detail=1, vary=0)
    m.ball((p[0] + r * 0.3, p[1] + r * 0.42, p[2] + r * 0.50), (r * 0.27, r * 0.29, r * 0.18), "#ffffff", detail=1, vary=0, glow=0.9)
    return p


def sewn(m, a, b, color="hay", start=1.0, wide=0.007, high=0.008):
    """One thread mark on the front between two points (x, y)."""
    p, q = m.skin((*a, start), (0, 0, -1)), m.skin((*b, start), (0, 0, -1))
    if p and q:
        stitch(m, p, q, color, wide=wide, high=high)


def sitting(name, seed, coat, fur, tall, paws=None, body=(0.25, 0.31, 0.215), fine=False):
    """The part all of them share: a cloth body on a seat, short legs that do not reach the floor, arms around the lantern. fine: it sits next to the camera."""
    m, limb = Model(name, seed), 2 if fine else 1
    m.push(scale=tall)
    m.ball((0, 0.29, -0.05), body, coat, detail=3 if fine else 2, vary=0, shape=lambda p: (p.x * (1 - 0.20 * p.y), max(p.y, -0.9), p.z * (1 - 0.16 * p.y)))
    seam(m, (0, 0.30, -0.05), 200, 130, 3, color="hay", wide=0.008)
    for s in (-1, 1):
        m.ball((s * 0.115, 0.095, 0.19), (0.095, 0.092, 0.185), coat, detail=limb, vary=0)
        m.ball((s * 0.120, 0.045, 0.375), (0.080, 0.105, 0.075), paws or fur, detail=limb, vary=0, rot=(-12, s * 8, 0))
        m.ball((s * 0.205, 0.385, 0.115), (0.066, 0.070, 0.165), coat, detail=2, vary=0, rot=(14, s * -24, 0))
        m.ball((s * 0.115, 0.350, 0.275), (0.060, 0.058, 0.066), paws or fur, detail=limb, vary=0)
    return m


def finish(m, tall, high=0.375):
    m.pop()
    lantern(m, (0, high * tall, 0.345 * tall), max(0.9, tall))
    m.occlude(reach=0.16, strength=0.42, rays=24, ignore=("Lantern_glass",))
    return m


def head(m, fur, at=(0, 0.75, 0.0), size=(0.205, 0.195, 0.190), detail=2, **more):
    m.ball(at, size, fur, detail=detail, vary=0, **more)
    return at


def brim_hat(m, at, color, band, lean, r=0.17):
    m.push(at, lean)
    m.lathe((0, 0, 0), [(r * 1.75, 0.0), (r * 1.80, 0.018), (r * 1.0, 0.035), (r * 0.96, 0.10), (r * 0.99, 0.19), (r * 0.60, 0.225), (0, 0.205)], color, sides=12, bevel=0.007, wobble=0.03)
    m.lathe((0, 0, 0), [(r * 1.03, 0.036), (r * 1.01, 0.080)], band, sides=12)
    m.pop()


def Guest_1():
    """The mole from the first house. It has put on its good hat, and it cannot see you without its glasses."""
    fur = "#636e73"
    m = sitting("Guest_1", 61, "wall2", fur, 1.0, paws="#91676a", fine=True)
    head(m, fur, detail=3, shape=lambda p: (p.x, p.y, p.z * (1.15 if p.z > 0 else 1.0)))
    m.ball((0, 0.70, 0.205), (0.085, 0.075, 0.115), mix(fur, "#91676a", 0.35), detail=2, vary=0)
    m.ball((0, 0.715, 0.315), (0.040, 0.034, 0.030), "#a56d71", detail=1, vary=0)
    for s in (-1, 1):
        p = bead(m, s * 0.082, 0.790, 0.017)
        tube(m, [(p[0] + math.cos(math.radians(t)) * 0.052, p[1] + math.sin(math.radians(t)) * 0.052, p[2] + 0.022 + (-0.02 * abs(math.cos(math.radians(t))) if math.cos(math.radians(t)) * s > 0 else 0)) for t in range(0, 360, 45)], 0.009, "metal", sides=4, closed=True)
    m.log((-0.034, 0.795, 0.196), (0.034, 0.795, 0.196), 0.008, "metal", sides=4, bevel=0)
    seam(m, (0, 0.75, 0), 40, 60, 1, color="hay", wide=0.008)
    brim_hat(m, (0.01, 0.885, -0.02), "roof2", "rust", (-7, 0, 6))
    m.ball((0.15, 0.985, 0.06), (0.012, 0.075, 0.030), "tree", detail=1, vary=0, rot=(20, 0, -24))  # a leaf from its garden
    for y in (0.44, 0.30):
        p = m.skin((0.0, y + 0.10, 1), (0, 0, -1))
        m.ball(p[0], (0.022, 0.022, 0.012), "hay", detail=1, vary=0)
    return finish(m, 1.0)


def Guest_2():
    """The youngest: a mouse, with ears that are too big. Somebody has mended one of them."""
    fur, t = "#82888b", 0.76
    m = sitting("Guest_2", 62, "tree", fur, t, body=(0.23, 0.29, 0.20), fine=True)
    head(m, fur, (0, 0.76, 0.0), (0.225, 0.205, 0.200), detail=3)
    m.ball((0, 0.715, 0.180), (0.070, 0.055, 0.075), mix(fur, "#cfc3a6", 0.35), detail=1, vary=0)
    m.ball((0, 0.735, 0.250), (0.026, 0.022, 0.020), "#975357", detail=1, vary=0)
    for s in (-1, 1):
        bead(m, s * 0.095, 0.785, 0.030)
        m.push((s * 0.185, 0.925, -0.03), (-8, s * -18, s * -22))
        m.ball((0, 0.05, 0), (0.150, 0.155, 0.032), fur, detail=2, vary=0)
        m.ball((0, 0.05, 0.020), (0.108, 0.112, 0.020), "#9f6e71", detail=1, vary=0)
        if s > 0:
            m.box((0.055, 0.125, 0.026), (0.105, 0.09, 0.016), "wall", rot=(0, 0, -18), bevel=0, crooked=0.006)
            for k in range(3):
                m.box((0.022 + k * 0.033, 0.072 + k * -0.010, 0.036), (0.009, 0.034, 0.010), "stitch", rot=(0, 0, -18), bevel=0, crooked=0)
        m.pop()
    seam(m, (0, 0.76, 0), 45, 205, 6, wide=0.008)
    tube(m, [(0.16, 0.06, -0.16), (0.30, 0.05, -0.02), (0.31, 0.07, 0.18), (0.24, 0.02, 0.30), (0.26, -0.10, 0.36)], 0.016, "#9f6e71", sides=5)
    return finish(m, t)


def Guest_3():
    """The owl who kept the clock. One eye is only a button now."""
    fur, t = "#6d787d", 1.04
    m = sitting("Guest_3", 63, fur, "hay", t, body=(0.275, 0.34, 0.235))
    head(m, fur, (0, 0.74, 0.0), (0.245, 0.205, 0.205), shape=lambda p: (p.x * (1 + 0.10 * p.y), p.y * (1 - 0.10 * abs(p.x)), p.z))
    for s in (-1, 1):
        m.lathe((s * 0.155, 0.885, -0.01), [(0.062, 0), (0.0, 0.135)], mix(fur, "shadow", 0.25), sides=5, rot=(0, 20, s * -26))
        p, n = m.skin((s * 0.098, 0.770, 1), (0, 0, -1))
        m.push(p, (0, s * 20, 0))
        m.lathe((0, 0, 0), [(0.108, -0.03), (0.104, 0.012), (0.060, 0.030), (0.0, 0.034)], "stone2", sides=12, rot=(90, 0, 0), edge="stone2", bevel=0)
        if s < 0:
            m.ball((0, 0, 0.040), (0.040, 0.044, 0.022), "#1d2326", detail=1, vary=0)
            m.ball((0.012, 0.018, 0.058), (0.011, 0.012, 0.007), "#ffffff", detail=1, vary=0, glow=0.9)
        else:
            m.lathe((0, 0, 0.022), [(0.046, 0), (0.046, 0.016), (0.036, 0.020), (0.0, 0.014)], "rust", sides=10, rot=(90, 0, 0))
            for a in (45, -45):
                m.box((0, 0, 0.042), (0.040, 0.009, 0.008), "stitch", rot=(0, 0, a), bevel=0, crooked=0)
        m.pop()
        m.ball((s * 0.265, 0.33, -0.01), (0.060, 0.215, 0.140), mix(fur, "shadow", 0.28), detail=2, vary=0, rot=(-14, 0, s * 9))  # wings over the arms
    m.lathe((0, 0.735, 0.195), [(0.036, 0), (0.0, 0.085)], "rust", sides=5, rot=(118, 0, 0))
    for i, y in enumerate((0.485, 0.435)):  # a scarf, twice around
        m.lathe((0, y + 0.085, -0.02), [(0.175 + i * 0.012, -0.030), (0.215 + i * 0.012, -0.012), (0.215 + i * 0.012, 0.018), (0.170 + i * 0.012, 0.034)], "tree2", sides=12, rot=(6, 0, 3 - i * 6), wobble=0.04)
    m.box((0.13, 0.36, 0.200), (0.105, 0.25, 0.030), "tree2", rot=(-8, 12, 6), bevel=0.010, crooked=0.01)
    return finish(m, t)


def Guest_4():
    """The hedgehog. An apple leaf and a clothes peg still sit on its back."""
    fur, t = "#998082", 0.95
    m = sitting("Guest_4", 64, "plum", fur, t)
    head(m, fur, (0, 0.72, 0.02), (0.185, 0.180, 0.180))
    m.ball((0, 0.690, 0.195), (0.066, 0.058, 0.085), fur, detail=1, vary=0)
    m.ball((0, 0.705, 0.280), (0.030, 0.026, 0.024), "#242a2d", detail=1, vary=0)
    for s in (-1, 1):
        bead(m, s * 0.080, 0.755, 0.024)
        m.ball((s * 0.155, 0.845, 0.045), (0.050, 0.055, 0.028), fur, detail=1, vary=0, rot=(0, s * 20, 0))
    m.ball((0, 0.735, -0.075), (0.225, 0.215, 0.185), "wood2", detail=2, vary=0)
    rnd = random.Random(9)
    for i in range(58):  # evenly around, but not where the face is
        y = 1 - (i + 0.5) / 58 * 1.45
        a = i * 2.39996
        q = math.sqrt(max(0, 1 - y * y))
        d = Vector((math.cos(a) * q, y, math.sin(a) * q))
        if d.z > 0.30 - 0.25 * max(0, d.y):
            continue
        p = Vector((d.x * 0.200, 0.735 + d.y * 0.19, -0.075 + d.z * 0.165))
        turn_to = Vector((0, 1, 0)).rotation_difference((d + Vector((0, 0.10, -0.25))).normalized()).to_euler("YXZ")
        m.lathe(tuple(p), [(0.062, -0.01), (0.0, 0.140 * rnd.uniform(0.85, 1.15))], mix("wood2", "stone", rnd.uniform(0.0, 0.42)), sides=4, rot=tuple(math.degrees(v) for v in (turn_to.x, turn_to.y, turn_to.z)))
    m.ball((0.11, 0.965, 0.02), (0.050, 0.010, 0.032), "grass", detail=1, vary=0, rot=(10, 30, -20))
    m.box((0, 0.30, 0.150), (0.24, 0.20, 0.03), "stone", rot=(-6, 0, 0), bevel=0.012, crooked=0.01)  # its apron
    return finish(m, t)


def Guest_5():
    """The badger, the baker of the village. A sleeve is patched, one button is gone."""
    dark, pale, t = "#535d62", "#929a9e", 1.02
    m = sitting("Guest_5", 65, "rust", dark, t, body=(0.275, 0.325, 0.235))
    at = (0, 0.755, 0.0)
    def stripes(p, n):
        x = abs(p.x) / t
        return pale if x < 0.034 or x > 0.128 else None
    head(m, dark, at, (0.205, 0.195, 0.195), detail=3, tone=stripes)
    m.ball((0, 0.700, 0.185), (0.082, 0.068, 0.110), pale, detail=2, vary=0)
    m.ball((0, 0.720, 0.292), (0.036, 0.030, 0.026), "#1f2629", detail=1, vary=0)
    for s in (-1, 1):
        bead(m, s * 0.082, 0.785, 0.022)
        m.ball((s * 0.150, 0.925, -0.02), (0.058, 0.060, 0.032), dark, detail=1, vary=0, rot=(0, 0, s * -20))
        m.ball((s * 0.150, 0.925, 0.004), (0.034, 0.036, 0.020), pale, detail=1, vary=0, rot=(0, 0, s * -20))
    # apron with a bib and flour on it
    m.box((0, 0.44, 0.160), (0.22, 0.17, 0.024), "stone2", rot=(-10, 0, 0), bevel=0.010, crooked=0.008)
    for x, y in ((-0.085, 0.50), (0.085, 0.50)):
        m.ball((x, y, 0.166), (0.016, 0.016, 0.010), "hay" if x < 0 else "rust", detail=1, vary=0)
    m.box((0.255, 0.420, 0.12), (0.018, 0.085, 0.095), "tree", rot=(14, -24, 0), bevel=0, crooked=0.006)
    # a round cap, dented
    m.ball((0.02, 0.945, -0.03), (0.155, 0.070, 0.145), "stone", detail=2, vary=0, lumps=0.25, rot=(-10, 0, 9))
    return finish(m, t)


def Guest_6():
    """The fox plays the fiddle on Sundays. Its tail lies around it like a blanket."""
    fur, pale, t = "#9b5a63", "#949b9e", 1.08
    m = sitting("Guest_6", 66, "tree2", "#3e474b", t, body=(0.235, 0.33, 0.20))
    head(m, fur, (0, 0.765, 0.0), (0.195, 0.180, 0.180), tone=lambda p, n: pale if n.y < -0.25 and n.z > -0.2 else None)
    m.ball((0, 0.725, 0.190), (0.062, 0.050, 0.130), fur, detail=2, vary=0, tone=lambda p, n: pale if n.y < 0.05 else None, shape=lambda p: (p.x * (1 - 0.30 * p.z), p.y * (1 - 0.25 * p.z), p.z))
    m.ball((0, 0.735, 0.318), (0.026, 0.022, 0.020), "#1f2629", detail=1, vary=0)
    for s in (-1, 1):
        bead(m, s * 0.078, 0.800, 0.022)
        m.push((s * 0.120, 0.890, -0.015), (-6, s * -10, s * -12))
        m.lathe((0, 0, 0), [(0.078, -0.02), (0.060, 0.09), (0.0, 0.215)], fur, sides=4, rot=(0, 45, 0), tone=lambda p, n: "#3e474b" if p.y > (0.765 + 0.245) * t else None)
        m.lathe((0, 0.005, 0.030), [(0.050, 0.0), (0.0, 0.150)], "#3e474b", sides=4, rot=(4, 45, 0))
        m.pop()
    seam(m, (0, 0.765, 0), 45, 100, 2, wide=0.008)
    # the tail comes around from behind and ends in its lap
    path = [(-0.10, 0.10, -0.20), (-0.28, 0.12, -0.10), (-0.34, 0.15, 0.08), (-0.27, 0.18, 0.24), (-0.10, 0.17, 0.33), (0.02, 0.19, 0.35)]
    rad = [0.050, 0.085, 0.105, 0.105, 0.075, 0.012]
    rings = []
    for i, (p, r) in enumerate(zip(path, rad)):
        a, b = Vector(path[max(0, i - 1)]), Vector(path[min(5, i + 1)])
        d = (b - a).normalized()
        side = d.cross(Vector((0, 1, 0))).normalized()
        rings.append([tuple(Vector(p) + (side * math.cos(k * math.pi / 4) + side.cross(d) * math.sin(k * math.pi / 4)) * r) for k in range(8)])
    loft(m, rings, fur, caps=(True, True), smooth=True, tone=lambda p, n: pale if p.x > -0.17 * t and p.z > 0.2 * t else None)
    m.lathe((0, 0.555, -0.01), [(0.150, -0.045), (0.205, -0.022), (0.200, 0.020), (0.140, 0.045)], "plum", sides=12, rot=(8, 0, -3), wobble=0.04)
    m.box((-0.10, 0.455, 0.175), (0.095, 0.20, 0.028), "plum", rot=(-10, -10, -9), bevel=0.010, crooked=0.01)
    return finish(m, t)


def Guest_7():
    """The frog from the well house, the smallest one, in a cap that somebody knitted too long."""
    fur, t = "#3e6557", 0.74
    m = sitting("Guest_7", 67, "wall", fur, t, body=(0.25, 0.28, 0.215))
    head(m, fur, (0, 0.70, 0.01), (0.250, 0.170, 0.200), shape=lambda p: (p.x * (1 - 0.12 * max(0, p.y)), p.y, p.z))
    for s in (-1, 1):
        m.ball((s * 0.128, 0.838, 0.070), (0.074, 0.074, 0.070), fur, detail=2, vary=0)
        bead(m, s * 0.128, 0.846, 0.036)
    for i in range(9):  # a wide mouth, sewn
        x = (i - 4) * 0.040
        y = 0.660 + 0.0016 * (i - 4) ** 2 * 1.4
        sewn(m, (x - 0.014, y), (x + 0.014, y + 0.0045 * (1 if i > 4 else -1 if i < 4 else 0)), "#204236", wide=0.008)
    # the cap hangs down on one side and ends in a wool ball
    path, rad = [(0, 0.835, -0.05), (0.01, 0.930, -0.07), (0.05, 1.010, -0.08), (0.14, 1.030, -0.06), (0.235, 0.950, -0.02), (0.275, 0.850, 0.02)], [0.150, 0.128, 0.092, 0.064, 0.044, 0.028]
    rings = []
    for i, (p, r) in enumerate(zip(path, rad)):
        a, b = Vector(path[max(0, i - 1)]), Vector(path[min(5, i + 1)])
        d = (b - a).normalized()
        side = d.cross(Vector((0, 0, 1))).normalized()
        rings.append([tuple(Vector(p) + (side * math.cos(k * math.pi / 5) + side.cross(d) * math.sin(k * math.pi / 5)) * r) for k in range(10)])
    for i in range(5):
        loft(m, rings[i:i + 2], ("plum", "hay")[i % 2], caps=(False, i == 4), smooth=True)
    m.ball((0.282, 0.800, 0.03), (0.050, 0.050, 0.050), "hay", detail=1, lumps=0.4, vary=0, smooth=False)
    return finish(m, t, 0.35)


def Guest_8():
    """Grandmother sheep from the house at the top. She has gone first in everything, only not tonight."""
    wool, face_c, t = "#8f989d", "#4b5459", 0.98
    m = sitting("Guest_8", 68, "stone", face_c, t, body=(0.275, 0.32, 0.235))
    head(m, face_c, (0, 0.735, 0.04), (0.155, 0.180, 0.180), shape=lambda p: (p.x * (1 - 0.18 * max(0, -p.y)), p.y, p.z))
    m.ball((0, 0.680, 0.165), (0.074, 0.062, 0.070), mix(face_c, wool, 0.35), detail=1, vary=0)
    for x in (-0.020, 0.020):
        sewn(m, (x, 0.700), (x * 0.5, 0.682), "#242a2d")
    for s in (-1, 1):
        bead(m, s * 0.072, 0.765, 0.022)
        sewn(m, (s * 0.105, 0.822), (s * 0.050, 0.828), wool, wide=0.010)  # old eyebrows
        pts = []
        for i in range(9):  # horns, curled once around
            a = math.radians(70 - i * 44)
            r = 0.105 - i * 0.0085
            pts.append((s * (0.165 + i * 0.013), 0.815 + math.sin(a) * r, -0.035 + math.cos(a) * r * 0.9))
        for i, (a, b) in enumerate(zip(pts, pts[1:])):
            m.log(a, b, 0.040 - i * 0.0040, "hay" if i % 2 else mix("hay", "rust", 0.35), r1=0.0365 - i * 0.0040, sides=6, bevel=0, wobble=0)
        m.ball((s * 0.215, 0.720, 0.06), (0.080, 0.030, 0.045), face_c, detail=1, vary=0, rot=(0, 0, s * -26))
    for x, y, z, r in ((0, 0.930, -0.02, 0.115), (-0.105, 0.905, -0.05, 0.090), (0.105, 0.900, -0.05, 0.092), (0, 0.880, -0.135, 0.120), (0.045, 0.925, 0.075, 0.068), (-0.050, 0.918, 0.080, 0.062), (-0.10, 0.760, -0.13, 0.110), (0.10, 0.760, -0.13, 0.110)):
        m.ball((x, y, z), (r, r * 0.92, r), wool, detail=1, lumps=0.20, vary=0.04, smooth=True)
    # a shawl over the shoulders, held by a brooch
    m.sheet(lambda u, v: (math.sin((u - 0.5) * 5.0) * (0.17 + 0.16 * v), 0.575 - 0.25 * v ** 0.8 - 0.03 * math.cos((u - 0.5) * 5.0), -0.05 + -math.cos((u - 0.5) * 5.0) * (0.13 + 0.13 * v)), 10, 3, "roof2", thick=0.018)
    m.ball((0, 0.520, 0.165), (0.030, 0.030, 0.014), "crystal", detail=1, vary=0)
    return finish(m, t)


GUESTS = [Guest_1, Guest_2, Guest_3, Guest_4, Guest_5, Guest_6, Guest_7, Guest_8]
for g in GUESTS:
    VIEWS[g.__name__] = [(180, 12), (145, 10)]


def posed(src, name, moves):
    """The same figure in another position, all of it in one part. moves: part -> (euler degrees, metres), around the turning point of the part."""
    m = Model(name, 1)
    to = m.now["bm"]
    col2, sm2 = to.loops.layers.color["Col"], to.faces.layers.int["smooth"]
    for key, part in src.parts.items():
        if key == src.name or key not in moves and not part["bm"].faces:
            continue
        rot, off = moves.get(key, ((0, 0, 0), (0, 0, 0)))
        r, pivot, bm = turn(rot), part["pivot"], part["bm"]
        col, sm = bm.loops.layers.color["Col"], bm.faces.layers.int["smooth"]
        place = {v: to.verts.new(V(pivot + Vector(off) + r @ Vector((-v.co.x, v.co.z, -v.co.y)))) for v in bm.verts}
        for f in bm.faces:
            g = to.faces.new([place[v] for v in f.verts])
            g[sm2] = f[sm]
            for a, b in zip(g.loops, f.loops):
                a[col2] = b[col]
    to.normal_update()
    return m


def Follower_Sitting():
    """It sits like everybody else. Only the seat is much too small, and nobody has asked it to come."""
    d = (0, -0.70, -0.02)
    head_at = (0, -0.70, 0.02)
    # what hangs on the head turns with the head
    tilt = (7, 0, 9)
    r, neck = turn(tilt), Vector((0, 1.60, 0.10))
    def with_head(root):
        return tuple(neck + r @ (Vector(root) - neck) - Vector(root) + Vector(head_at))
    m = posed(hero.Follower(), "Follower_Sitting", {
        "Body": ((0, 0, 0), d), "Head": (tilt, head_at),
        "Ear left": ((-3, 0, -4), with_head((-0.11, 2.11, 0.06))), "Ear right": ((-6, 0, 2), with_head((0.11, 2.11, 0.06))),
        "Arm left": ((-39, 6, 3), d), "Arm right": ((-37, -6, -3), d),
        "Leg left": ((0, 0, 0), (0, -99, 0)), "Leg right": ((0, 0, 0), (0, -99, 0))})
    bm = m.now["bm"]
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < -20], context="VERTS")
    fur, worn = "#3f484c", "#586266"
    ragged = lambda p, n: worn if (math.sin(p.y * 8 + p.x * 13) + math.sin(p.z * 15 + p.y * 5)) > 1.1 else fur
    thin = lambda p: (p.x * (1 - 0.15 * p.y), p.y, p.z * (1 - 0.15 * p.y))
    for s in (-1, 1):  # knees too high, feet flat on the floor
        m.ball((s * 0.155, 0.170, 0.280), (0.092, 0.300, 0.098), fur, detail=2, vary=0, tone=ragged, lumps=0.1, shape=thin, rot=(72, s * 9, 0))
        m.ball((s * 0.195, -0.080, 0.545), (0.078, 0.330, 0.082), fur, detail=2, vary=0, tone=ragged, lumps=0.1, rot=(4, 0, s * 3))
        m.ball((s * 0.210, -0.355, 0.615), (0.105, 0.062, 0.170), fur, detail=2, vary=0)
    return m


def Hero_Sitting():
    """The hero kneels on the last bench with its paws on the window. It looks to +z."""
    d = (0, -0.115, 0)
    r, neck = turn((-4, 0, 0)), Vector((0, 0.50, 0))
    def with_head(root):
        return tuple(neck + r @ (Vector(root) - neck) - Vector(root) + Vector(d))
    m = posed(hero.Hero(), "Hero_Sitting", {
        "Body": ((3, 0, 0), d), "Head": ((-4, 0, 0), d),
        "Ear left": ((2, 0, 0), with_head((-0.085, 0.905, -0.015))), "Ear right": ((2, 0, 0), with_head((0.085, 0.905, -0.015))),
        "Arm left": ((-104, 10, 0), d), "Arm right": ((-104, -10, 0), d),
        "Leg left": ((78, 6, 0), (0, -0.115, 0.02)), "Leg right": ((78, -6, 0), (0, -0.115, 0.02))})
    bm = m.now["bm"]
    col = bm.loops.layers.color["Col"]
    for f in bm.faces:  # a little light of its own, so you find it in the tunnel
        for loop in f.loops:
            c = loop[col]
            loop[col] = (c[0], c[1], c[2], max(c[3], 0.14))
    return m


VIEWS["Follower_Sitting"] = [(180, 12), (140, 10)]
VIEWS["Hero_Sitting"] = [(0, 10), (150, 10)]

# ================================================================ the way out
def Tunnel_Mouth():
    """Somebody has built a gate under the giant while it slept. (0, 0, 0) is the road in the opening, the road comes from -z."""
    m = Model("Tunnel_Mouth", 31)
    old = lambda p, n: mix("stone", "shadow", max(0.0, 0.34 - 0.30 * max(0, p.y))) if p.y < 1.1 else None
    for s in (-1, 1):
        y = -0.25
        for i, h in enumerate((1.18, 0.95, 1.12, 0.98)):
            wide = (1.42, 1.18, 1.34, 1.16)[(i + (s > 0)) % 4]
            m.box((s * (2.46 + wide / 2), y + h / 2, 0.02 * i), (wide, h - 0.03, 1.75 + 0.18 * ((i + (s > 0)) % 2)), "stone", rot=(0, m.r(-2, 2), 0), bevel=0.10, crooked=0.035, vary=0.09, tone=old)
            y += h
        # what carries the pillar: one flat stone, sunk on the outside
        m.box((s * 3.25, 0.02, -0.15), (2.0, 0.34, 2.5), "stone2", rot=(0, s * 3, s * -2.5), bevel=0.09, crooked=0.03)
    n, r0, mid = 7, 2.46, 3.95
    for i in range(n):  # the arch
        a, b = math.pi * i / n + 0.004, math.pi * (i + 1) / n - 0.004
        key = i == n // 2
        r1 = 4.25 if key else 3.68 + m.r(-0.06, 0.14)
        front, back = (-1.08 if key else -0.86 - 0.10 * (i % 2)), 0.9
        v = [(math.cos(t) * r + m.r(-0.02, 0.02), mid + math.sin(t) * r * 0.98 + m.r(-0.02, 0.02), z) for z in (front, back) for t, r in ((a, r0), (b, r0), (b, r1), (a, r1))]
        m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2" if key else "stone", bevel=0.10, vary=0.09)
    # the sign on the middle stone: one round eye. The people here knew very well what sits above them
    for r, h, w, c in ((0.42, 0.09, 12, "stone"), (0.31, 0.10, 12, "shadow"), (0.15, 0.13, 8, "stone")):
        m.lathe((0, 7.28, -1.04), [(r, 0.0), (r * 0.96, h), (0.0, h + 0.004)], c, sides=w, rot=(-90, 0, 0))
    # rock on both sides and above: the giant sits on it
    for s in (-1, 1):
        k = 0 if s < 0 else 40
        for i, (x, y, z, w, h, d, yaw) in enumerate(((5.0, 1.5, 1.7, 3.2, 4.6, 4.4, 8), (6.9, 0.9, 0.5, 2.6, 3.0, 3.2, -14), (4.9, 4.7, 2.4, 3.0, 3.4, 4.0, -6), (3.3, 7.0, 2.7, 3.6, 2.6, 4.0, 12))):
            rnd = random.Random(700 + i + k)
            b = chiseled(rnd, 9, (0.60, 0.84))
            m.push((s * x, y, z), (m.r(-5, 5), s * yaw, m.r(-5, 5)))
            shade = rnd.uniform(0.0, 0.5)
            m.hull(tidy([Vector((v.co.x * w / 2, v.co.y * h / 2, v.co.z * d / 2)) for v in b.verts], 0.40), mix("rock2", "rock", shade), bevel=0.11, vary=0.04, tone=lambda p, n, q=shade: mix(mix("rock2", "rock", q), "stone", max(0.0, n.y) * 0.35))
            b.free()
            m.pop()
    m.hull(tidy([Vector((v.co.x * 2.5, 8.6 + v.co.y * 1.15, 2.9 + v.co.z * 1.9)) for v in chiseled(random.Random(77), 9, (0.62, 0.86)).verts], 0.40), "rock2", bevel=0.11)
    # the barrier is broken: they have not stopped for it, and nobody has asked for a ticket
    m.push((-3.55, 0, -2.6), (0, 6, 4)).box((0, 0.55, 0), (0.30, 1.30, 0.30), "wood2", bevel=0.05, crooked=0.02)
    m.box((0, 1.24, 0), (0.42, 0.14, 0.42), "metal", bevel=0.04, crooked=0.01)
    for i in range(3):
        m.box((0.38 + i * 0.36, 1.02 + 0.035 * i, -0.20), (0.35, 0.17, 0.10), "stone2" if i % 2 else "rust", rot=(0, 0, 5.5), bevel=0.02, crooked=0.012)
    m.pop()
    m.push((-4.6, 0.10, -4.3), (3, 38, 2))
    for i in range(5):
        m.box((-0.9 + i * 0.44, 0.0, 0), (0.43, 0.17, 0.10), "rust" if i % 2 else "stone2", rot=(8, 0, 0), bevel=0.02, crooked=0.012)
    m.pop()
    # the lamp of the gate has gone out long ago
    m.box((3.02, 3.55, -1.18), (0.14, 0.14, 0.62), "metal", bevel=0.03)
    m.lathe((3.02, 3.02, -1.42), [(0.15, 0.0), (0.18, 0.05), (0.16, 0.38), (0.24, 0.42), (0.05, 0.56)], "metal", sides=8, tone=lambda p, n: "shadow" if 3.09 < p.y < 3.38 else None)
    for x, z, h in ((4.05, -1.35, 0.42), (4.32, -1.12, 0.28), (3.86, -1.52, 0.20)):  # a little of the cave has come out with them
        m.log((x, 0.05, z), (x + 0.03, h, z), 0.035, "cloth", sides=5, bevel=0, glow=0.15)
        m.lathe((x + 0.03, h - 0.02, z), [(0.16, 0.0), (0.12, 0.09), (0.0, 0.14)], "mushroom", sides=7, glow=0.40)
    m.occlude(reach=1.3, strength=0.5, rays=24, ground=0.0)
    return m


def rib(name, seed, lit):
    """One arch of the tunnel, 5.2 m wide and 6.1 m high inside. It stands into the tunnel, the walls are behind it."""
    m = Model(name, seed)
    for s in (-1, 1):
        y = 0.0
        for i, h in enumerate((1.5, 1.35, 1.45)):
            m.box((s * (2.50 - 0.03 * (i % 2)), y + h / 2, 0), (0.46, h - 0.03, 0.62 - 0.08 * (i % 2)), "rock", bevel=0.06, crooked=0.02, vary=0.08)
            y += h
        m.box((s * 2.18, 4.98, 0), (0.50, 1.55, 0.58), "rock", rot=(0, 0, s * 36), bevel=0.06, crooked=0.02, vary=0.08)
    m.box((-0.74, 5.80, 0), (1.9, 0.50, 0.56), "rock", rot=(0, 0, 4), bevel=0.06, crooked=0.02, vary=0.08)
    m.box((0.92, 5.80, 0), (1.5, 0.50, 0.58), "rock", rot=(0, 0, -4), bevel=0.06, crooked=0.02, vary=0.08)
    for s in (-1, 1):  # one lamp on each side, but not every one still burns
        m.box((s * 2.20, 3.42, 0), (0.18, 0.12, 0.30), "metal", bevel=0.02)
        m.box((s * 2.20, 2.98, 0), (0.18, 0.08, 0.30), "metal", bevel=0.02)
        if s == lit or lit == 2:
            m.part("Lamp_glass").box((s * 2.19, 3.19, 0), (0.13, 0.34, 0.22), GLOWING, bevel=0, crooked=0.01, glow=1.0).part(name)
        else:
            m.box((s * 2.21, 3.12, 0.02), (0.10, 0.20, 0.20), "shadow", bevel=0, crooked=0.04)
    m.occlude(reach=0.7, strength=0.4, rays=16)
    return m


def Tunnel_Rib_a():
    return rib("Tunnel_Rib_a", 41, 1)


def Tunnel_Rib_b():
    return rib("Tunnel_Rib_b", 43, -1)


VIEWS["Tunnel_Mouth"] = [(8, 5), (-35, 10)]


# ================================================================ the village from far away: only what you can see from there
def far_house(name, seed, w, tall, color, roof, chimney, extra=None):
    """The gable with the window looks to +z. The window is a thing of its own: Houses switches it off."""
    m = Model(name, seed)
    d, rise = w * 0.8, w * 0.50
    a, b = w / 2, d / 2
    m.add([(-a, -1, b), (a, -1, b), (a * 1.03, tall, b), (0.25, tall + rise, b), (-a * 1.03, tall, b), (-a, -1, -b), (a, -1, -b), (a * 1.03, tall, -b), (0.25, tall + rise, -b), (-a * 1.03, tall, -b)],
          [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5), (1, 0, 5, 6), (2, 1, 6, 7), (4, 9, 5, 0)], color, vary=0, tone=lambda p, n: mix(color, "stone2", 0.25) if n.z > 0.8 else None)
    for s in (-1, 1):  # the roof hangs too low and bends up at its end
        pts = [(0.25, tall + rise + 0.55), (s * a * 0.62, tall + rise * 0.42 + 0.50), (s * (a + 1.15), tall - 0.75)]
        low = [(0.25, tall + rise - 0.10), (s * a * 0.62, tall + rise * 0.42 - 0.15), (s * (a + 1.05), tall - 1.35)]
        rings = [[(x, y, z) for x, y in pts] + [(x, y, z) for x, y in reversed(low)] for z in (-b - 0.6, b + 0.9)]
        loft(m, rings, roof, caps=(True, True), facevary=0.05, tone=lambda p, n: mix(roof, "crystal", 0.22) if n.z > 0.8 else mix(roof, "crystal", 0.10) if n.y > 0.3 else None)
    m.box((0, tall * 0.52, b + 0.05), (w * 0.34 + 0.9, tall * 0.52 + 0.9, 0.5), "plum", bevel=0, crooked=0.08)
    x, z = chimney
    m.box((x, tall + rise * 0.75, z), (1.25, 3.4, 1.25), "stone", bevel=0, crooked=0.08)
    m.box((x, tall + rise * 0.75 + 1.75, z), (1.65, 0.5, 1.65), "stone2", bevel=0, crooked=0.08)
    if extra:
        extra(m, a, b, tall)
    return m


def Far_House_a():
    return far_house("Far_House_a", 51, 9, 6.4, "wall", "roof", (-2.4, -1.0))


def Far_House_b():
    def bay(m, a, b, tall):  # a small house leans against it
        m.box((a + 0.9, 1.1, 0.5), (2.6, 4.2, 4.6), "wall2", bevel=0, crooked=0.1)
        m.box((a + 1.0, 3.5, 0.5), (3.4, 0.6, 5.6), "roof2", rot=(0, 0, -17), bevel=0, crooked=0.08)
    return far_house("Far_House_b", 52, 9, 7, "wall2", "roof2", (2.3, 0.6), bay)


def Far_House_c():
    def porch(m, a, b, tall):  # a roof over the door
        m.box((-a * 0.62, 2.7, b + 0.9), (2.6, 0.45, 2.2), "roof2", rot=(16, 0, 0), bevel=0, crooked=0.08)
        m.box((-a * 0.62, 0.8, b + 0.05), (1.5, 3.4, 0.5), "shadow", bevel=0, crooked=0.05)
    return far_house("Far_House_c", 53, 9, 6, "wall", "roof2", (-1.9, 1.4), porch)


def Far_Tower():
    """The clock tower: the clock looks to +z."""
    m = Model("Far_Tower", 54)
    loft(m, [[(x * k + off, y, z * k) for x, z in ((-3, -3), (3, -3), (3, 3), (-3, 3))] for y, k, off in ((-1, 1.12, 0), (15, 0.94, 0.1), (15.2, 1.10, 0.1), (24, 1.04, 0.25))], "wall", caps=(True, True), tone=lambda p, n: mix("wall", "stone2", 0.3) if n.z > 0.8 else "wall2" if abs(n.x) > 0.8 else None)
    m.box((0.1, 15.1, 0), (7.2, 0.8, 7.2), "stone", bevel=0, crooked=0.06)
    loft(m, [[(x * k + off, y, z * k) for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, k, off in ((23.3, 4.6, 0.25), (24.4, 4.3, 0.25), (27.4, 2.2, 0.35), (33.2, 0.12, 0.9))], "roof", caps=(True, True), facevary=0.06)
    m.lathe((0.18, 19.5, 3.05), [(2.35, 0), (2.25, 0.35), (1.85, 0.35), (0.0, 0.25)], "plum", sides=9, rot=(90, 0, 0), tone=lambda p, n: "cloth" if n.z > 0.7 and math.hypot(p.x - 0.18, p.y - 19.5) < 1.7 else None)
    m.box((0.18, 20.2, 3.45), (0.26, 1.5, 0.1), "shadow", bevel=0, crooked=0)
    m.box((0.70, 19.55, 3.45), (1.1, 0.26, 0.1), "shadow", rot=(0, 0, 12), bevel=0, crooked=0)
    return m


def Far_Pine():
    m = Model("Far_Pine", 55)
    m.log((0, -0.6, 0), (0, 1.2, 0), 0.42, "wood", sides=5, bevel=0)
    for i, (r, y0, y1) in enumerate(((2.3, 0.8, 3.7), (1.75, 2.6, 5.2), (1.15, 4.3, 7.0))):
        m.lathe((0.08 * i, 0, 0), [(r * 0.55, y0 + 0.25), (r, y0), (0, y1)], "tree2" if i == 0 else "tree", sides=7, rot=(0, i * 23, 0), wobble=0.12, facevary=0.08)
    return m


for n in ("Far_House_a", "Far_House_b", "Far_House_c", "Far_Tower", "Far_Pine"):
    VIEWS[n] = [(200, 12)]

MODELS = [Giant, Bus, Bus_Inside, *GUESTS, Follower_Sitting, Hero_Sitting, Tunnel_Mouth, Tunnel_Rib_a, Tunnel_Rib_b, Far_House_a, Far_House_b, Far_House_c, Far_Tower, Far_Pine]
