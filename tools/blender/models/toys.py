"""The rabbit of Midnight Rain: worn ivory cloth, a seam down the back of its head, button eyes, a crimson scarf,
a golden key on its back, one mended ear, a patch and a fluffy tail. And its dark twin, sewn wrong.

Both are ONE skinned mesh with a real skeleton (kit.Model.skeleton). They are stand-ins until Khaled's Tripo models arrive:
a model that replaces one of them must have the same size, stand on (0, 0, 0), look along +z and bring bones with the same names.
Unity moves the bones by code (ToyRig.cs), so no animation is stored in the file.
"""
import math
from kit import Model, Vector, mix

VIEWS = {"Rabbit": [(180, 6), (0, 6), (270, 4), (215, 14)], "Twin": [(180, 4), (0, 4), (270, 4), (215, 10)]}


# ---------------------------------------------------------------- the skeleton. Left is -x: the rabbit looks along +z.
def bones(k=1.0, ear=1.0):
    """k: how tall it is (the twin is taller). The names are the contract with ToyRig.cs."""
    b = [("Root", None, (0, 0, 0), (0, 0.10, 0)),
         ("Hips", "Root", (0, 0.20, 0), (0, 0.38, 0)),
         ("Chest", "Hips", (0, 0.38, 0), (0, 0.52, 0)),
         ("Head", "Chest", (0, 0.52, 0), (0, 0.93, 0)),
         ("Tail", "Hips", (0, 0.24, -0.15), (0, 0.24, -0.27)),
         ("Key", "Chest", (0, 0.478, -0.172), (0, 0.278, -0.200)),
         ("Scarf_1", "Chest", (0.150, 0.505, -0.085), (0.225, 0.455, -0.105)),
         ("Scarf_2", "Scarf_1", (0.225, 0.455, -0.105), (0.290, 0.385, -0.115)),
         ("Scarf_3", "Scarf_2", (0.290, 0.385, -0.115), (0.335, 0.300, -0.120))]
    for s, side in ((-1, "L"), (1, "R")):
        e = ear_spine(s, ear)
        b += [(f"Ear_{side}_1", "Head", e(0.0), e(0.34)), (f"Ear_{side}_2", f"Ear_{side}_1", e(0.34), e(0.67)), (f"Ear_{side}_3", f"Ear_{side}_2", e(0.67), e(1.0)),
              (f"Arm_{side}", "Chest", (s * 0.165, 0.455, 0.0), (s * 0.215, 0.360, 0.005)), (f"Hand_{side}", f"Arm_{side}", (s * 0.215, 0.360, 0.005), (s * 0.245, 0.255, 0.012)),
              (f"Leg_{side}", "Hips", (s * 0.092, 0.200, 0.0), (s * 0.096, 0.085, 0.004)), (f"Foot_{side}", f"Leg_{side}", (s * 0.096, 0.085, 0.004), (s * 0.098, 0.020, 0.075))]
    grow = lambda p: (p[0] * (0.75 + 0.25 * k), p[1] * k, p[2] * (0.75 + 0.25 * k))
    return [(name, parent, grow(head), grow(tail)) for name, parent, head, tail in b]


BIND = {"Body": ["Hips", "Chest"], "Head": "Head", "Scarf": "Chest", "ScarfEnd": ["Scarf_1", "Scarf_2", "Scarf_3"], "Key": "Key", "Tail": "Tail",
        "Ear_L": ["Ear_L_1", "Ear_L_2", "Ear_L_3"], "Ear_R": ["Ear_R_1", "Ear_R_2", "Ear_R_3"], "Arm_L": ["Arm_L", "Hand_L"], "Arm_R": ["Arm_R", "Hand_R"],
        "Leg_L": ["Leg_L", "Foot_L"], "Leg_R": ["Leg_R", "Foot_R"]}


def ear_spine(s, long=1.0, lift=8.0, droop=88.0):
    """The middle line of an ear, from its root (t = 0) to its tip (t = 1): out of the head sideways, then it hangs."""
    def at(t, steps=24):
        p = Vector((s * 0.150, 0.858, -0.012))  # out of the side of the head, not out of its top
        for i in range(max(1, round(t * steps))):
            u = (i + 0.5) / steps
            a = math.radians(lift - (lift + droop) * u ** 0.72)  # it turns down early and hangs: past the chin, not out like wings
            p += Vector((s * math.cos(a), math.sin(a), -0.045 * u)) * (0.60 * long / steps)
        return tuple(p)
    return at


# ---------------------------------------------------------------- shapes
def tube(m, rings, color, sides=10, closed=False, **more):
    """A soft tube. rings: (middle, wide direction * half width, thin direction * half thickness). Its ends are round, or it bites its own tail (closed)."""
    verts, faces = [], []
    for c, wide, thin in rings:
        c, wide, thin = Vector(c), Vector(wide), Vector(thin)
        for k in range(sides):
            a = k * 2 * math.pi / sides
            verts.append(tuple(c + wide * math.cos(a) + thin * math.sin(a)))
    n = len(rings)
    for i in range(n if closed else n - 1):
        j = (i + 1) % n
        for k in range(sides):
            l = (k + 1) % sides
            faces.append((i * sides + k, i * sides + l, j * sides + l, j * sides + k))
    if not closed:
        faces += [tuple(range(sides)), tuple(range((n - 1) * sides, n * sides))]
    return m.add(verts, faces, color, smooth=True, **{"facevary": 0.0, "vary": 0.0, **more})


def stitch(m, a, b, color="stitch", wide=0.008, high=0.007, sink=0.006):
    """One thread mark from a to b. Both are (point, normal) on the cloth."""
    (a, na), (b, nb) = a, b
    a, b, n = Vector(a), Vector(b), (Vector(na) + Vector(nb)).normalized()
    side = (b - a).cross(n).normalized() * wide
    p = [a - side, a + side, b + side, b - side]
    verts = [tuple(v - n * sink) for v in p] + [tuple(v + n * high) for v in p]
    m.add(verts, [(0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], color, vary=0, facevary=0, mat="knit")


def ear(m, s, long, cloth, inside, mended=False, torn=0.0):
    """A long paddle that grows out of the head sideways and hangs. Its broad side looks to the front and to the back."""
    spine, n, rings = ear_spine(s, long), 15, []
    for i in range(n + 1):
        t = i / n
        c, ahead = Vector(spine(t)), Vector(spine(min(1.0, t + 0.04))) - Vector(spine(max(0.0, t - 0.04)))
        ahead.normalize()
        across = Vector((0, 0, 1)).cross(ahead).normalized()  # in the flat of the ear, across its length
        # Long, wide and thick like a stuffed ear, and it swells towards a round tip. Thin flat paddles made it a snowman with spoons.
        width = 0.050 + 0.026 * math.sin(min(1.0, t * 1.02) ** 0.85 * math.pi) ** 0.7 + 0.040 * t ** 1.2
        thick = 0.040 + 0.006 * math.sin(t * math.pi)
        if i == 0:
            width, thick = width * 0.6, thick * 0.6
        if i == n:
            width, thick = width * 0.62, thick * 0.66  # a round tip
        if torn and t > 0.86:
            width *= 1 - torn * (0.5 + 0.5 * math.sin(t * 60))  # a ragged tip
        rings.append((c, across * width, Vector((0, 0, 1)) * thick))
    tube(m, rings, cloth, sides=12, mat="cloth", tone=lambda p, nrm: inside if nrm.z > 0.55 else None)
    if mended:
        # Two red crosses near the tip, on the back and on the front: somebody has sewn this ear on again.
        for face in (-1, 1):
            for t in (0.74, 0.86):
                c, ahead = Vector(spine(t)), (Vector(spine(t + 0.03)) - Vector(spine(t - 0.03))).normalized()
                across = Vector((0, 0, 1)).cross(ahead).normalized()
                surface, normal = c + Vector((0, 0, face * 0.040)), (0, 0, face)
                for d in (1, -1):
                    a, b = surface + (ahead + across * d) * 0.030, surface - (ahead + across * d) * 0.030
                    stitch(m, (tuple(a), normal), (tuple(b), normal), "scarf", wide=0.009, high=0.010, sink=0.014)


def back_seam(m, center, radius, a0, a1, marks, thread="stitch", wide=0.044):
    """The seam down the back of the head: one long thread with short ones across it, like a ladder. 90 is the top, 180 the back."""
    line = []
    for i in range(marks * 3 + 1):
        a = math.radians(a0 + (a1 - a0) * i / (marks * 3))
        d = Vector((0, math.sin(a), math.cos(a)))
        line.append(m.skin(Vector(center) + d * radius * 3, -d))
    for a, b in zip(line, line[1:]):
        if a and b:
            stitch(m, a, b, thread, wide=0.0075, high=0.008)
    for i in range(marks):
        a = math.radians(a0 + (a1 - a0) * (i + 0.5) / marks)
        d = Vector((0, math.sin(a), math.cos(a)))
        left, right = m.skin(Vector(center) + d * radius * 3 + Vector((-wide, 0, 0)), -d), m.skin(Vector(center) + d * radius * 3 + Vector((wide, 0, 0)), -d)
        if left and right:
            stitch(m, left, right, thread, wide=0.0095, high=0.014)


def button(m, at, normal_yaw, tilt, size, color="#17181c", holes="#4a4640", thread="stitch", glow=0.0):
    """A button with four holes, sewn on with a cross of thread."""
    r = size
    m.lathe(at, [(0, -0.006), (r * 0.94, -0.006), (r, 0.003), (r * 0.96, 0.013), (r * 0.80, 0.017), (r * 0.68, 0.011), (0, 0.009)], color, sides=20, rot=(90 - tilt, normal_yaw, 0), smooth=True, vary=0, mat="paintmetal", glow=glow)  # a raised rim, glossy like horn
    m.push(at, (90 - tilt, normal_yaw, 0))
    for x, z in ((1, 1), (-1, 1), (-1, -1), (1, -1)):
        m.ball((x * r * 0.26, 0.0105, z * r * 0.26), (r * 0.13, 0.003, r * 0.13), holes, detail=1, vary=0, mat="plain")
    for a, b in (((1, 1), (-1, -1)), ((-1, 1), (1, -1))):
        m.log((a[0] * r * 0.26, 0.0125, a[1] * r * 0.26), (b[0] * r * 0.26, 0.0125, b[1] * r * 0.26), r * 0.06, thread, sides=4, bevel=0, vary=0, mat="knit")
    m.pop()


def patch(m, middle, way, size, turn, color, thread="stitch", grid=4):
    """A square of other cloth, sewn on where the old cloth gave way. way: from the middle of the body to the patch."""
    way = Vector(way).normalized()
    side = Vector((0, 1, 0)).cross(way).normalized()
    up = way.cross(side).normalized()
    a = math.radians(turn)
    side, up = side * math.cos(a) + up * math.sin(a), up * math.cos(a) - side * math.sin(a)
    hit = {}
    for i in range(grid + 1):
        for j in range(grid + 1):
            off = side * ((i / grid - 0.5) * size) + up * ((j / grid - 0.5) * size)
            hit[i, j] = m.skin(Vector(middle) + off + way * 2, -way)
    if any(h is None for h in hit.values()):
        return
    top = {k: Vector(p) + Vector(n) * 0.006 for k, (p, n) in hit.items()}
    low = {k: Vector(p) - Vector(n) * 0.004 for k, (p, n) in hit.items()}
    idx = {k: n for n, k in enumerate(hit)}
    verts = [tuple(top[k]) for k in hit] + [tuple(low[k]) for k in hit]
    count, faces = len(hit), []
    for i in range(grid):
        for j in range(grid):
            faces.append((idx[i, j], idx[i + 1, j], idx[i + 1, j + 1], idx[i, j + 1]))
    rim = [(i, 0) for i in range(grid)] + [(grid, j) for j in range(grid)] + [(i, grid) for i in range(grid, 0, -1)] + [(0, j) for j in range(grid, 0, -1)]
    for a2, b2 in zip(rim, rim[1:] + rim[:1]):
        faces.append((idx[b2], idx[a2], count + idx[a2], count + idx[b2]))
    m.add(verts, faces, color, smooth=True, vary=0, facevary=0, mat="leather")
    # Short stitches over the edge, all around.
    for a2, b2 in zip(rim, rim[1:] + rim[:1]):
        (p, n), (q, _) = hit[a2], hit[b2]
        mid = (Vector(p) + Vector(q)) / 2
        out = (mid - (Vector(hit[grid // 2, grid // 2][0])))
        out = (out - Vector(n) * out.dot(Vector(n))).normalized() * 0.011   # along the cloth, never out of it
        stitch(m, (tuple(mid + Vector(n) * 0.005 - out), n), (tuple(mid + Vector(n) * 0.001 + out), n), thread, wide=0.004, high=0.004, sink=0.002)


def key(m, top, long, gold="brass", thread="scarf", k=1.0):
    """An old key that hangs on a ring: a round bow, a shaft with two collars, a bit with two teeth. k: how heavy it is built."""
    x, y, z = top
    r = 0.030 * k
    ring = [((x + math.cos(i * math.pi / 7) * r, y - r + math.sin(i * math.pi / 7) * r, z), (math.cos(i * math.pi / 7) * 0.0085 * k, math.sin(i * math.pi / 7) * 0.0085 * k, 0), (0, 0, 0.0085 * k)) for i in range(14)]
    tube(m, ring, gold, sides=8, closed=True, mat="metal")
    m.log((x, y - 2 * r + 0.004, z - 0.004), (x, y - long, z - 0.022), 0.0105 * k, gold, sides=8, bevel=0, vary=0, wobble=0, mat="metal", smooth=True)
    for h in (2 * r + 0.008, 2 * r + 0.022):
        m.lathe((x, y - h, z - 0.005), [(0.0095 * k, -0.005), (0.016 * k, -0.002), (0.016 * k, 0.002), (0.0095 * k, 0.005)], gold, sides=10, smooth=True, vary=0, mat="metal")
    m.box((x + 0.019 * k, y - long + 0.034 * k, z - 0.02), (0.030 * k, 0.014 * k, 0.011 * k), gold, bevel=0.002, crooked=0, vary=0, mat="metal")
    m.box((x + 0.024 * k, y - long + 0.011 * k, z - 0.02), (0.040 * k, 0.016 * k, 0.011 * k), gold, bevel=0.002, crooked=0, vary=0, mat="metal")
    m.box((x + 0.013 * k, y - long + 0.022 * k, z - 0.02), (0.016 * k, 0.014 * k, 0.011 * k), gold, bevel=0.002, crooked=0, vary=0, mat="metal")
    # A red thread is wound around its neck: the same wool as the scarf.
    for h in (2 * r + 0.034, 2 * r + 0.042, 2 * r + 0.050):
        m.lathe((x, y - h, z - 0.007), [(0.0095 * k, -0.004), (0.0145 * k, 0), (0.0095 * k, 0.004)], thread, sides=8, smooth=True, vary=0, mat="knit")


def sewn_on(m, center, axis, radius, count=8, thread="stitch"):
    """Where an arm, a leg or an ear is sewn on: a ring of short stitches across the seam, around `axis` through `center`."""
    axis = Vector(axis).normalized()
    side = axis.orthogonal().normalized()
    up = axis.cross(side)
    for i in range(count):
        a = i * 2 * math.pi / count + 0.35
        d = side * math.cos(a) + up * math.sin(a)
        p = Vector(center) + d * radius
        lean = d.cross(axis) * 0.004 * (1 if i % 2 else -1)  # none of them is quite straight
        stitch(m, (tuple(p - axis * 0.015 + lean), tuple(d)), (tuple(p + axis * 0.015 - lean), tuple(d)), thread, wide=0.0055, high=0.007, sink=0.006)


def scarf(m, cloth, y=0.505, rx=0.158, rz=0.150, sew=None):
    """Wound twice around the neck and knotted behind the right shoulder. The loose end is its own part: it hangs on three bones."""
    for lap, (dy, grow, tilt) in enumerate(((0.0, 1.0, 5), (0.036, 0.93, -4))):
        ring = []
        for i in range(20):
            a = i * 2 * math.pi / 20
            wave = 1 + 0.035 * math.sin(a * 3 + lap * 2)
            c = Vector((math.sin(a) * rx * grow * wave, y + dy + math.sin(a + 1.0) * 0.012 * (tilt / 5), math.cos(a) * rz * grow * wave))
            out = Vector((math.sin(a), 0, math.cos(a)))
            ring.append((c, out * 0.047, Vector((0, 0.037, 0))))  # thick knitted wool
        tube(m, ring, cloth, sides=10, closed=True, mat="knit", vary=0.06)
    m.ball((0.150, y + 0.010, -0.100), (0.064, 0.056, 0.058), cloth, detail=2, lumps=0.22, mat="knit", vary=0.06)  # the knot


def scarf_end(m, cloth, spec):
    """The loose end: a flat band that follows its three bones, with a fringe."""
    joints = [Vector(spec[n][0]) for n in ("Scarf_1", "Scarf_2", "Scarf_3")] + [Vector(spec["Scarf_3"][1])]
    rings, n = [], 12
    for i in range(n + 1):
        t = i / n * 3
        k = min(2, int(t))
        c = joints[k].lerp(joints[k + 1], t - k)
        ahead = (joints[k + 1] - joints[k]).normalized()
        flat = ahead.cross(Vector((0.25, 0.1, 1))).normalized()   # the broad side looks backwards and a little up
        thin = ahead.cross(flat).normalized()
        w = 0.056 + 0.007 * math.sin(i * 1.3)
        rings.append((c, flat * (w if 0 < i < n else w * 0.8), thin * (0.019 if 0 < i < n else 0.011)))
    tube(m, rings, cloth, sides=8, mat="knit", vary=0.04)
    end, ahead = joints[3], (joints[3] - joints[2]).normalized()
    flat = ahead.cross(Vector((0.25, 0.1, 1))).normalized()
    for i in range(6):
        a = end + flat * ((i - 2.5) * 0.019)
        b = a + ahead * (0.060 + 0.016 * ((i * 7) % 3)) + flat * ((i - 2.5) * 0.008)
        m.log(tuple(a - ahead * 0.01), tuple(b), 0.0075, cloth, r1=0.0045, sides=5, bevel=0, vary=0.06, wobble=0, mat="knit", smooth=True)


def Rabbit():
    m = Model("Rabbit", 3)
    # Worn beige hessian, warmer and darker than plain ivory: Khaled saw a snowman in the white one.
    cloth = mix("ivory", "#b8935f", 0.45)
    inside, dirt = mix(cloth, "#8f7350", 0.4), mix(cloth, "#5e4a36", 0.75)
    spec = {name: (head, tail) for name, parent, head, tail in bones()}
    dirty = lambda low, high: (lambda p, nrm: mix(dirt, cloth, max(0.0, min(1.0, (p.y - low) / (high - low)))) if p.y < high else None)  # feet and hands have walked through the wet

    m.part("Body")
    pear = lambda p: (p.x * (1 - 0.27 * max(0, p.y) + 0.05 * max(0, -p.y)), p.y, p.z * (1 - 0.22 * max(0, p.y) + 0.06 * max(0, -p.y)))
    m.ball((0, 0.335, 0), (0.186, 0.212, 0.168), cloth, detail=4, shape=pear, vary=0, mat="cloth")
    patch(m, (0, 0.27, 0), (0.74, -0.22, -0.64), 0.136, 18, "leather")
    for s in (-1, 1):  # arms and legs are sewn on: you see the thread
        sewn_on(m, (s * 0.150, 0.468, 0.0), (s * 0.5, -0.86, 0.05), 0.050)
        sewn_on(m, (s * 0.094, 0.196, 0.010), (0, -1, 0.04), 0.080, 9)

    m.part("Tail")
    # A small tuft of the same cloth as the body. The big white pompom hid the feet from behind, so nobody saw them move (Khaled).
    m.ball((0, 0.262, -0.176), (0.058, 0.056, 0.054), cloth, detail=3, lumps=0.14, vary=0.04, mat="cloth", smooth=True)

    m.part("Head")
    face = lambda p: (p.x * (1.0 + 0.075 * max(0, -p.y)), p.y * (0.93 if p.y < 0 else 1.0), p.z * (1.0 + 0.03 * max(0, -p.y)))
    m.ball((0, 0.700, 0), (0.236, 0.226, 0.224), cloth, detail=4, shape=face, vary=0, mat="cloth")
    back_seam(m, (0, 0.700, 0), 0.24, 76, 222, 10)
    for s in (-1, 1):
        # Big glossy buttons, wide apart and a little below the middle of the head.
        p, n = m.skin((s * 0.124, 0.684, 1), (0, 0, -1))
        button(m, (p[0] + n[0] * 0.004, p[1] + n[1] * 0.004, p[2] + n[2] * 0.004), s * 31, 2, 0.054, color="#0c0c0f")
        sewn_on(m, ear_spine(s)(0.035), Vector(ear_spine(s)(0.07)) - Vector(ear_spine(s)(0.0)), 0.052, 7)
    p, n = m.skin((0, 0.640, 1), (0, 0, -1))
    nose = [(-0.026, 0.014, 0.009), (0.026, 0.014, 0.009), (0, -0.021, 0.011), (-0.026, 0.014, -0.01), (0.026, 0.014, -0.01), (0, -0.021, -0.01)]
    m.push(p)
    m.add(nose, [(0, 1, 2), (3, 5, 4), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], "leather", bevel=0.004, vary=0, mat="leather")
    m.pop()

    m.part("Ear_L")
    ear(m, -1, 1.0, cloth, inside)
    m.part("Ear_R")
    ear(m, 1, 1.0, cloth, inside, mended=True, torn=0.10)

    for s, side in ((-1, "L"), (1, "R")):
        m.part("Arm_" + side)
        a, b, c = Vector(spec["Arm_" + side][0]), Vector(spec["Hand_" + side][0]), Vector(spec["Hand_" + side][1])
        rings = []
        for i in range(9):
            t = i / 8
            mid = a.lerp(b, t * 2) if t < 0.5 else b.lerp(c, t * 2 - 1)
            r = (0.030 + 0.030 * math.sin(min(1, t * 1.15) * math.pi) ** 0.6 + 0.016 * t) * (0.5 if i in (0, 8) else 1)
            rings.append((mid + Vector((s * 0.012, 0, 0)), Vector((r, 0, 0)), Vector((0, 0, r * 1.05))))
        tube(m, rings, cloth, sides=10, mat="cloth", tone=dirty(0.24, 0.33))
        m.part("Leg_" + side)
        foot = lambda p: (p.x, max(p.y, -0.90), p.z * (1.22 if p.z > 0 and p.y < 0.1 else 1.0) + (0.20 if p.y < -0.2 else 0.0) * max(0, p.z))
        m.ball((s * 0.094, 0.104, 0.012), (0.080, 0.112, 0.086), cloth, detail=3, shape=foot, vary=0, mat="cloth", tone=dirty(0.0, 0.075))

    m.part("Scarf")
    scarf(m, "scarf")
    m.part("ScarfEnd")
    scarf_end(m, "scarf", spec)
    m.part("Key")
    key(m, spec["Key"][0], 0.200, k=1.3)  # big and old: it ends just above the tail

    m.occlude(reach=0.16, strength=0.42, rays=28)
    return m.skeleton(bones(), BIND)


def Twin():
    """What follows you: the dark twin of the rabbit, sewn wrong. Too tall and too thin, the seam runs across its face, the eyes do not match,
    one ear is too long and one is torn off, and its stuffing shows. The same bones as the rabbit (2.2 times as tall), so it can stand in any pose.
    Follower.cs never lets it move while you look."""
    k = 2.2
    m = Model("Twin", 8)
    cloth, worn, inside, thread, pale = "#232830", "#39414b", "#12151a", "#8d949c", "#e9e2cf"
    ragged = lambda p, n: worn if (math.sin(p.y * 17 + p.x * 23) + math.sin(p.z * 29 + p.y * 11)) > 1.15 else None
    spec = {name: (head, tail) for name, parent, head, tail in bones()}

    m.part("Body")
    pear = lambda p: (p.x * (1 - 0.34 * max(0, p.y) + 0.02 * max(0, -p.y)), p.y, p.z * (1 - 0.30 * max(0, p.y)) + 0.10 * p.y * p.y)
    m.ball((0, 0.335, 0), (0.150, 0.215, 0.135), cloth, detail=4, shape=pear, vary=0, mat="cloth", tone=ragged, lumps=0.06)
    # an open seam down its belly: the stuffing looks out, grey like old snow
    line = [m.skin((0.015 * math.sin(i * 1.9), 0.47 - i * 0.022, 1), (0, 0, -1)) for i in range(11)]
    for a, b in zip(line[1:8], line[2:9]):
        if a and b:
            stitch(m, a, b, inside, wide=0.016, high=0.002, sink=0.004)
    for i in (2, 4, 5, 7):
        if line[i]:
            p, n = line[i]
            m.ball((p[0] + 0.004 * (i % 3 - 1), p[1], p[2] + 0.006), (0.016, 0.014, 0.012), "#9aa0a4", detail=1, lumps=0.4, vary=0.1, mat="knit")
    for i in range(1, 9):
        y = 0.47 - i * 0.022 + 0.011
        a, b = m.skin((-0.026 - 0.008 * (i % 3), y + 0.006, 1), (0, 0, -1)), m.skin((0.026 + 0.008 * (i % 2), y - 0.006, 1), (0, 0, -1))
        if a and b and i % 3:
            stitch(m, a, b, thread, wide=0.003, high=0.007)

    for s in (-1, 1):  # the shoulders: lumps where the arms were sewn on, one higher than the other
        m.ball((s * 0.125, 0.452 + s * 0.008, 0.0), (0.052, 0.040, 0.048), cloth, detail=2, lumps=0.2, vary=0, mat="cloth")
    m.part("Tail")  # only the thread is left, and a knot
    m.log((0, 0.25, -0.14), (0.01, 0.20, -0.21), 0.004, thread, sides=4, bevel=0, mat="knit")
    m.ball((0.01, 0.195, -0.215), (0.022, 0.02, 0.02), cloth, detail=1, lumps=0.3, mat="knit")

    m.part("Head")
    face = lambda p: (p.x * (0.92 + 0.10 * max(0, -p.y)), p.y * (0.90 if p.y < 0 else 1.06), p.z)
    m.ball((0, 0.700, 0), (0.205, 0.215, 0.200), cloth, detail=4, shape=face, vary=0, mat="cloth", tone=ragged, lumps=0.04)
    # The seam is in the wrong place: from above one eye across the face down to the jaw
    cut = [m.skin((-0.13 + i * 0.026, 0.83 - i * 0.030, 1), (0, 0, -1)) for i in range(11)]
    for a, b in zip(cut, cut[1:]):
        if a and b:
            stitch(m, a, b, thread, wide=0.0035, high=0.006)
    for i in range(1, 10, 2):
        if cut[i]:
            p, n = cut[i]
            stitch(m, ((p[0] + 0.022, p[1] + 0.018, p[2]), n), ((p[0] - 0.022, p[1] - 0.018, p[2]), n), thread, wide=0.004, high=0.009)
    # One eye is a big pale button. The other is small and hangs on its thread. Both are pale: you know them in the dark
    p, n = m.skin((-0.085, 0.735, 1), (0, 0, -1))
    button(m, (p[0], p[1], p[2] + 0.004), -22, 4, 0.050, color=pale, holes=inside, thread=inside, glow=0.75)
    q, n = m.skin((0.095, 0.705, 1), (0, 0, -1))
    m.ball(q, (0.018, 0.02, 0.008), inside, detail=1, vary=0, mat="plain")
    m.log(q, (q[0] + 0.012, q[1] - 0.075, q[2] + 0.018), 0.0028, thread, sides=4, bevel=0, mat="knit")
    button(m, (q[0] + 0.013, q[1] - 0.098, q[2] + 0.02), 14, -8, 0.028, color=pale, holes=inside, thread=inside, glow=0.75)
    # a stitched mouth, much too wide
    for i in range(9):
        x, y = (i - 4) * 0.030, 0.612 + 0.0045 * (i - 4) ** 2
        a, b = m.skin((x - 0.004, y + 0.020, 1), (0, 0, -1)), m.skin((x + 0.004, y - 0.020, 1), (0, 0, -1))
        if a and b:
            stitch(m, a, b, thread, wide=0.003, high=0.007)

    m.part("Ear_L")
    ear(m, -1, 1.45, cloth, inside)                    # too long: it drags behind
    m.part("Ear_R")
    ear(m, 1, 0.55, cloth, inside, torn=0.5)           # torn off in the middle
    for s, side in ((-1, "L"), (1, "R")):
        m.part("Arm_" + side)
        a, b, c = Vector(spec["Arm_" + side][0]), Vector(spec["Hand_" + side][0]), Vector(spec["Hand_" + side][1])
        rings = []
        for i in range(9):
            t = i / 8
            mid = a.lerp(b, t * 2) if t < 0.5 else b.lerp(c, t * 2 - 1)
            r = (0.022 + 0.018 * math.sin(min(1, t * 1.15) * math.pi) ** 0.6 + 0.012 * t) * (0.5 if i in (0, 8) else 1)
            rings.append((mid + Vector((s * 0.008, 0, 0)), Vector((r, 0, 0)), Vector((0, 0, r * 1.05))))
        tube(m, rings, cloth, sides=9, mat="cloth", tone=ragged)
        m.part("Leg_" + side)
        foot = lambda p: (p.x, max(p.y, -0.92), p.z * (1.3 if p.z > 0 and p.y < 0.1 else 1.0) + (0.25 if p.y < -0.2 else 0.0) * max(0, p.z))
        m.ball((s * 0.090, 0.104, 0.012), (0.058, 0.112, 0.070), cloth, detail=3, shape=foot, vary=0, mat="cloth", tone=ragged)
    m.part("Scarf")  # what is left of a scarf: one grey lap, frayed
    ring = []
    for i in range(16):
        a = i * 2 * math.pi / 16
        ring.append((Vector((math.sin(a) * 0.125, 0.512 + math.sin(a * 2) * 0.012, math.cos(a) * 0.118)), Vector((math.sin(a), 0, math.cos(a))) * 0.022, Vector((0, 0.020, 0))))
    tube(m, ring, "#4a4f57", sides=8, closed=True, mat="knit", vary=0.08)
    m.part("ScarfEnd")
    m.log(spec["Scarf_1"][0], spec["Scarf_2"][0], 0.012, "#4a4f57", r1=0.006, sides=5, bevel=0, mat="knit")
    m.part("Key")  # the ring is still there. The key is not
    x, y, z = spec["Key"][0]
    tube(m, [((x + math.cos(i * math.pi / 5) * 0.022, y - 0.022 + math.sin(i * math.pi / 5) * 0.022, z), (math.cos(i * math.pi / 5) * 0.005, math.sin(i * math.pi / 5) * 0.005, 0), (0, 0, 0.005)) for i in range(10)], "#5a5a52", sides=6, closed=True, mat="metal")
    m.occlude(reach=0.16, strength=0.42, rays=24)
    # Stretched like something that was pulled too long: 2.2 times as tall, but hardly wider.
    for part in m.parts.values():
        for v in part["bm"].verts:
            v.co.x *= 0.75 + 0.25 * k
            v.co.y *= 0.75 + 0.25 * k
            v.co.z *= k
    return m.skeleton(bones(k), BIND)


MODELS = [Rabbit, Twin]
