"""The feather. The rabbit and the twin that follows it are in toys.py."""
import math
from kit import Model, Vector, mix

VIEWS = {"Feather": [(10, 10), (60, 20)]}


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


def Feather():
    """The only prize: a golden feather, bent like a sail. 1 m."""
    m = Model("Feather", 4)
    spine = lambda t: Vector((0.17 * math.sin(t * 2.6) - 0.06, -0.50 + t * 0.98, 0.05 * math.sin(t * 3)))
    edge = lambda t: 0.25 * max(0.0, math.sin(min(1, max(0, (t - 0.16) / 0.84)) ** 0.8 * math.pi)) ** 0.6
    for i in range(8):
        m.log(spine(i / 8), spine((i + 1) / 8), 0.021 - i * 0.0017, "#ffe9b0", r1=0.0193 - i * 0.0017, sides=6, bevel=0, glow=0.5, vary=0)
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
            m.add(verts, faces, "accent" if (i + s) % 2 else "#ffc24a", edge="#ffe08a", bevel=0.007, glow=0.4, vary=0.03)
    return m


MODELS = [Feather]
