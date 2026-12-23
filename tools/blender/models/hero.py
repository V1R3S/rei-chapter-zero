"""The hero: a small cloth rabbit, and the big one that follows it."""
import math
from kit import Model, Vector, mix

VIEWS = {"Hero": [(200, 8), (20, 12), (110, 5)], "Follower": [(180, 4), (150, 6), (80, 4)], "Feather": [(10, 10), (60, 20)]}


def stitch(m, a, b, color="stitch", wide=0.011, high=0.010, sink=0.010):
    """One thread mark from a to b. Both are (point, normal) on the cloth."""
    (a, na), (b, nb) = a, b
    a, b, n = Vector(a), Vector(b), (Vector(na) + Vector(nb)).normalized()
    side = (b - a).cross(n).normalized() * wide
    p = [a - side, a + side, b + side, b - side]
    verts = [tuple(v - n * sink) for v in p] + [tuple(v + n * high) for v in p]
    m.add(verts, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], color, vary=0, facevary=0)


def seam(m, center, a0, a1, marks, **more):
    """A row of thread marks around the middle, 0 = front, 90 = top. It finds the skin by itself."""
    line = []
    for i in range(marks * 2):
        a = math.radians(a0 + (a1 - a0) * i / (marks * 2 - 1))
        d = Vector((0, math.sin(a), math.cos(a)))
        hit = m.skin(Vector(center) + d * 2, -d)
        line.append(hit)
    for a, b in zip(line[::2], line[1::2]):
        if a and b:
            stitch(m, a, b, **more)


def ear(m, sign, long, wide, thick, outside, inside, detail=3, bend=0.0, fold=0.35):
    """Hangs down from its root at (0, 0, 0), narrow at the root, wide below, round at the end."""
    def shape(p):
        t = (1 - p.y) / 2  # 0 at the root, 1 at the tip
        w = 0.50 + 0.62 * t ** 0.9
        x = p.x * (0.62 if p.x * sign < 0 else 1.0) * (0.8 + 0.3 * t)
        return (x + sign * bend * math.sin(t * math.pi) / thick, p.y, p.z * w)
    soft = lambda p, n: mix(outside, inside, 0.8) if n.x * sign < -0.5 else outside
    m.ball((0, -long / 2 + 0.05, 0), (thick, long / 2, wide), outside, detail=detail, shape=shape, tone=soft, vary=0)


def Hero():
    m = Model("Hero", 3)
    skin = "hero"
    body = lambda p: (p.x * (1 - 0.26 * max(0, p.y)), p.y, p.z * (1 - 0.20 * max(0, p.y)))
    m.part("Body", (0, 0.24, 0))
    m.ball((0, 0.325, 0), (0.190, 0.205, 0.170), skin, detail=3, shape=body, vary=0)
    seam(m, (0, 0.33, 0), -62, 52, 5)
    seam(m, (0, 0.33, 0), 232, 128, 5)
    m.ball((0, 0.255, -0.190), (0.078, 0.076, 0.072), "#fff6ee", detail=2, lumps=0.3, vary=0)
    m.part("Head", (0, 0.50, 0))
    m.ball((0, 0.700, 0.0), (0.228, 0.226, 0.212), skin, detail=3, vary=0, shape=lambda p: (p.x * (1.0 + 0.06 * max(0, -p.y)), p.y * (0.93 if p.y < 0 else 1.0), p.z))
    seam(m, (0, 0.70, 0), 22, 212, 11)
    for s in (-1, 1):
        p, n = m.skin((s * 0.108, 0.690, 1), (0, 0, -1))
        m.ball(p, (0.031, 0.038, 0.020), "#1a1030", detail=2, vary=0, rot=(0, s * 24, 0))
        m.ball((p[0] + 0.010, p[1] + 0.014, p[2] + 0.015), (0.009, 0.010, 0.006), "#ffffff", detail=1, vary=0, glow=0.9)
    # Ears: they start on top, right beside the seam, and hang over the sides of the head
    for s, name in ((-1, "Ear left"), (1, "Ear right")):
        root = (s * 0.085, 0.905, -0.015)
        m.part(name, root)
        m.push(root, (0, 0, s * 27))
        ear(m, s, 0.70, 0.118, 0.050, skin, "#cf9fb0", bend=0.075)
        line = [m.skin((s * 1, -0.05 - 0.062 * i, 0), (-s, 0, 0)) for i in range(10)]
        for a, b in zip(line[::2], line[1::2]):
            if a and b:
                stitch(m, a, b)
        m.pop()
    for s, name in ((-1, "Arm left"), (1, "Arm right")):
        m.part(name, (s * 0.120, 0.440, 0.0))
        m.ball((s * 0.172, 0.350, 0.015), (0.056, 0.112, 0.060), skin, rot=(0, 0, s * 24), detail=2, vary=0, shape=lambda p: (p.x * (1 - 0.22 * p.y), p.y, p.z * (1 - 0.22 * p.y)))
    for s, name in ((-1, "Leg left"), (1, "Leg right")):
        m.part(name, (s * 0.088, 0.20, 0.0))
        m.ball((s * 0.094, 0.100, 0.014), (0.076, 0.108, 0.082), skin, detail=2, vary=0, shape=lambda p: (p.x, max(p.y, -0.93), p.z * (1.15 if p.z > 0 and p.y < 0.2 else 1.0)))
    m.occlude(reach=0.20, strength=0.40, rays=32)
    return m


def Follower():
    """What the night made of a rabbit that nobody looked at any more. 2.2 m, thin, one ear drags on the ground."""
    m = Model("Follower", 8)
    fur, worn, inner, thread = "#46315f", "#6a4d80", "#170d2a", "#b59ac4"
    ragged = lambda p, n: worn if (math.sin(p.y * 8 + p.x * 13) + math.sin(p.z * 15 + p.y * 5)) > 1.1 else fur
    m.part("Body", (0, 0.95, 0))
    m.ball((0, 1.17, 0.0), (0.27, 0.47, 0.21), fur, detail=3, vary=0, tone=ragged, lumps=0.12, shape=lambda p: (p.x * (1.10 - 0.34 * p.y), p.y, p.z * (1.1 - 0.25 * p.y) + 0.20 * p.y * p.y))
    # an open seam: the stuffing is gone, only dark is inside
    line = [m.skin((0.02 * math.sin(i * 1.7), 1.50 - i * 0.050, 2), (0, 0, -1)) for i in range(13)]
    for a, b in zip(line[1:9], line[2:10]):
        stitch(m, a, b, inner, wide=0.034, high=0.006)
    for i in range(12):
        y = 1.50 - i * 0.052
        a, b = m.skin((-0.055 - 0.02 * (i % 3), y + 0.012, 2), (0, 0, -1)), m.skin((0.055 + 0.02 * (i % 2), y - 0.012, 2), (0, 0, -1))
        if a and b:
            stitch(m, a, b, thread, wide=0.007, high=0.018)
    m.part("Head", (0, 1.60, 0.10))
    m.ball((0, 1.86, 0.15), (0.275, 0.285, 0.250), fur, detail=3, vary=0, tone=ragged, lumps=0.08, shape=lambda p: (p.x * (1 - 0.14 * p.y), p.y, p.z))
    # One eye still sits, the other one hangs on its thread. Both are pale: you know them in the dark.
    p, n = m.skin((-0.112, 1.895, 2), (0, 0, -1))
    m.ball(p, (0.062, 0.066, 0.026), "#f3ecff", detail=2, vary=0, glow=1.0, rot=(0, -20, 0))
    m.ball((p[0] - 0.004, p[1], p[2] + 0.026), (0.015, 0.015, 0.008), inner, detail=1, vary=0)
    q, n = m.skin((0.112, 1.920, 2), (0, 0, -1))
    m.ball(q, (0.040, 0.044, 0.014), inner, detail=1, vary=0)
    m.log(q, (0.150, 1.760, q[2] + 0.035), 0.007, thread, sides=4, bevel=0)
    m.ball((0.152, 1.715, q[2] + 0.040), (0.058, 0.062, 0.026), "#f3ecff", detail=2, vary=0, glow=1.0, rot=(12, 16, 8))
    m.ball((0.158, 1.712, q[2] + 0.067), (0.015, 0.015, 0.008), inner, detail=1, vary=0)
    # a stitched mouth, much too wide
    for i in range(9):
        x, y = (i - 4) * 0.043, 1.700 + 0.0030 * (i - 4) ** 2
        a, b = m.skin((x - 0.006, y + 0.030, 2), (0, 0, -1)), m.skin((x + 0.006, y - 0.030, 2), (0, 0, -1))
        if a and b:
            stitch(m, a, b, thread, wide=0.007, high=0.012)
    seam(m, (0, 1.86, 0.15), 40, 200, 9, color=thread, wide=0.010, high=0.014)
    for s, name, long, lean in ((-1, "Ear left", 1.90, 9), (1, "Ear right", 1.30, 13)):
        root = (s * 0.11, 2.11, 0.06)
        m.part(name, root)
        m.push(root, (4, 0, s * lean))
        ear(m, s, long, 0.150, 0.055, fur, "#7a4468", bend=0.12)
        m.pop()
    for s, name in ((-1, "Arm left"), (1, "Arm right")):
        m.part(name, (s * 0.200, 1.52, 0.06))
        m.ball((s * 0.300, 1.02, 0.12), (0.066, 0.54, 0.072), fur, detail=2, vary=0, tone=ragged, lumps=0.12, rot=(-5, 0, s * 9), shape=lambda p: (p.x * (1 - 0.34 * p.y), p.y, p.z * (1 - 0.34 * p.y)))
    for s, name in ((-1, "Leg left"), (1, "Leg right")):
        m.part(name, (s * 0.12, 0.86, 0))
        m.ball((s * 0.130, 0.44, 0.0), (0.090, 0.45, 0.095), fur, detail=2, vary=0, tone=ragged, lumps=0.1, shape=lambda p: (p.x * (1 - 0.15 * p.y), p.y, p.z * (1 - 0.15 * p.y)))
        m.ball((s * 0.140, 0.065, 0.07), (0.115, 0.068, 0.180), fur, detail=2, vary=0)
    m.occlude(reach=0.4, strength=0.38, rays=24)
    return m


def Feather():
    """The only prize: a golden feather, bent like a sail. 1 m."""
    m = Model("Feather", 4)
    spine = lambda t: Vector((0.17 * math.sin(t * 2.6) - 0.06, -0.50 + t * 0.98, 0.05 * math.sin(t * 3)))
    edge = lambda t: 0.25 * max(0.0, math.sin(min(1, max(0, (t - 0.16) / 0.84)) ** 0.8 * math.pi)) ** 0.6
    for i in range(8):
        m.log(spine(i / 8), spine((i + 1) / 8), 0.021 - i * 0.0017, "#fff0b8", r1=0.0193 - i * 0.0017, sides=6, bevel=0, glow=0.5, vary=0)
    cuts = {-1: [0.18, 0.40, 0.62, 0.66, 0.84, 1.0], 1: [0.18, 0.30, 0.52, 0.56, 0.78, 1.0]}  # a few big vanes with a gap where one is torn
    for s in (-1, 1):
        for i, (t0, t1) in enumerate(zip(cuts[s], cuts[s][1:])):
            if t1 - t0 < 0.05:
                continue
            rim = [spine(t0 + (t1 - t0) * k / 4) + Vector((s * edge(t0 + (t1 - t0) * k / 4), 0.10 * (0.5 + k / 4), 0.025)) for k in range(5)]
            flat = [spine(t0), *rim, spine(t1)]
            up = Vector((0, 0, 0.017))
            verts, n = [tuple(p - up) for p in flat] + [tuple(p + up) for p in flat], len(flat)
            faces = [tuple(range(n)), tuple(range(n, 2 * n))] + [(k, (k + 1) % n, n + (k + 1) % n, n + k) for k in range(n)]
            m.add(verts, faces, "accent" if (i + s) % 2 else "#ffbf4a", edge="#ffe594", bevel=0.007, glow=0.4, vary=0.03)
    return m


MODELS = [Hero, Follower, Feather]
