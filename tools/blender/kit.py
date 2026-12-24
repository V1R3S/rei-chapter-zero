"""The clay kit: every model of the game is made of these chunky, slightly crooked, hand-painted shapes.

Positions are written like in Unity: x right, y up, z forward, metres. The color lives in the points (no textures),
its alpha says how much that spot glows by itself. Build models with tools/blender/build.py.
"""
import json, math, os, random, sys
import bpy, bmesh
from mathutils import Euler, Matrix, Quaternion, Vector
from mathutils.bvhtree import BVHTree
from mathutils.noise import noise

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PALETTE = json.load(open(os.path.join(ROOT, "art", "palette.json"), encoding="utf8"))

# What a thing is made of: the layers of tools/blender/textures.py, drawn by World.shader. Every point of a model carries the number.
MAT = dict(cobble=0, stone=1, rock=2, plaster=3, wood=4, tiles=5, cloth=6, metal=7, earth=8, bark=9, paint=10, thatch=11, mossrock=12, slab=13,
           knit=14, slates=15, asphalt=16, mud=17, plain=18, leaf=19, paintmetal=20, leather=21, plaster2=22, brick=23)
# A color name of the palette usually says what it is. `mat=` on a shape says it exactly.
BY_COLOR = dict(ground="earth", ground2="earth", path="slab", cliff="rock", rock="rock", rock2="rock", wall="plaster", wall2="plaster2", roof="tiles", roof2="tiles",
                wood="wood", wood2="wood", stone="stone", stone2="stone", tree="leaf", tree2="leaf", grass="leaf", grass2="leaf", meadow="earth", hero="cloth", hero2="cloth",
                stitch="knit", giant="rock", giant2="rock", bus="paintmetal", plum="cloth", cream="paint", metal="metal", brass="metal", rust="metal", cloth="cloth", hay="thatch",
                follower="cloth", scarf="knit", moss="mossrock", teal="paint", slate="slates", leather="leather", brick="brick", ivory="cloth")


def rgb(c):
    """'wall' (a name in art/palette.json) or '#8472c4' to three numbers, as you see them on a screen."""
    if not isinstance(c, str):
        return tuple(c)[:3]
    h = PALETTE.get(c, c).lstrip("#")
    return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))


class Mixed(tuple):
    """A mixed color. It remembers what it is made of, so that a shape in a mixed color does not lose its material."""
    made_of = None


def made_of(color):
    """The material a color stands for: by its name in BY_COLOR, or by what it was mixed from. None: it says nothing."""
    return BY_COLOR.get(color) if isinstance(color, str) else getattr(color, "made_of", None)


def mix(a, b, t):
    """t of the way from a to b. Two stones stay stone. A color that is only tinted by another one keeps its own material.
    Half and half of two different things says nothing: such a shape is "plain", or gets its material with mat=."""
    ma, mb = made_of(a), made_of(b)
    out = Mixed(x + (y - x) * t for x, y in zip(rgb(a), rgb(b)))
    if ma == mb:
        out.made_of = ma
    elif mb is None:
        out.made_of = ma if t <= 0.5 else None
    elif ma is None:
        out.made_of = mb if t >= 0.5 else None
    else:
        out.made_of = ma if t <= 0.25 else mb if t >= 0.75 else None
    return out


def V(p):
    """Unity to Blender. Unity gets it back with `bakeAxisConversion`."""
    return Vector((-p[0], -p[2], p[1]))


def turn(rot):
    """Euler degrees like in Unity (z, then x, then y) as a matrix that works on Unity coordinates."""
    x, y, z = (math.radians(a) for a in rot)
    return (Matrix.Rotation(y, 3, "Y") @ Matrix.Rotation(x, 3, "X") @ Matrix.Rotation(z, 3, "Z"))


class Model:
    """One file. It has one or more parts; each part is an object with its own turning point."""

    def __init__(self, name, seed=1):
        self.name, self.rnd, self.parts, self.stack = name, random.Random(seed), {}, [(Matrix.Identity(3), Vector((0, 0, 0)), 1.0)]
        self.mat = None  # the material of everything that does not say its own
        self.rig = None  # a skeleton: see skeleton()
        self.part(name)

    # ---------------------------------------------------------------- where the next shape goes
    def part(self, name, pivot=(0, 0, 0)):
        if name not in self.parts:
            bm = bmesh.new()
            bm.loops.layers.color.new("Col")
            bm.loops.layers.uv.new("Mat")
            bm.faces.layers.int.new("smooth")
            self.parts[name] = dict(bm=bm, pivot=Vector(pivot))
        self.now = self.parts[name]
        return self

    def push(self, at=(0, 0, 0), rot=(0, 0, 0), scale=1.0):
        r, o, s = self.stack[-1]
        self.stack.append((r @ turn(rot), o + r @ (Vector(at) * s), s * scale))
        return self

    def pop(self):
        self.stack.pop()
        return self

    def r(self, a, b):
        return self.rnd.uniform(a, b)

    # ---------------------------------------------------------------- the one way in for every shape
    def add(self, verts, faces, color, edge=None, glow=0.0, vary=0.05, smooth=False, bevel=0.0, light=0.22, segments=1, foot=0.0, tone=None, facevary=0.02, mat=None):
        """verts in Unity metres. bevel: soft edges, painted lighter by `light`. foot: how much darker it is at its lowest point.
        tone(p, n) gives a color for a face by its middle and normal (Unity space), or None.
        mat: what it is made of, a name of MAT. Without it the name of the color decides, then the model, then "plain"."""
        layer = MAT[mat or self.mat or made_of(color) or "plain"]
        if glow > 0.5:
            layer = MAT["plain"]
        r, o, s = self.stack[-1]
        bm = bmesh.new()
        vs = [bm.verts.new(V(o + r @ (Vector(p) * s))) for p in verts]
        for f in faces:
            try:
                bm.faces.new([vs[i] for i in f])
            except ValueError:
                pass
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        old = set(bm.faces)
        if bevel > 0:
            sharp = [e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > 0.30 or len(e.link_faces) == 1]
            made = bmesh.ops.bevel(bm, geom=sharp, offset=bevel * s, segments=segments, profile=0.6, affect="EDGES", clamp_overlap=True)
            edges = set(made["faces"])
        else:
            edges = set()
        base = rgb(color)
        k = 1 + self.r(-vary, vary)
        warm = self.r(-vary, vary) * 0.35
        base = (base[0] * (k + warm), base[1] * k, base[2] * (k - warm))
        bright = rgb(edge) if edge else mix(base, (0.84, 0.92, 0.96), light * 0.3)
        ys = [v.co.z for v in bm.verts]
        low, tall = min(ys), max(max(ys) - min(ys), 1e-4)
        self._take(bm, base, bright, edges, glow, smooth, foot, low, tall, tone, facevary, layer)
        bm.free()
        return self

    def _take(self, bm, base, bright, edges, glow, smooth, foot, low, tall, tone, facevary, layer=18):
        to = self.now["bm"]
        col, sm, place, uv = to.loops.layers.color["Col"], to.faces.layers.int["smooth"], {}, to.loops.layers.uv["Mat"]
        p = V(self.now["pivot"])
        for v in bm.verts:
            place[v] = to.verts.new(v.co - p)
        for f in bm.faces:
            c = bright if f in edges else base
            if tone and f not in edges:
                m, n = f.calc_center_median(), f.normal
                c = rgb(tone(Vector((-m.x, m.z, -m.y)), Vector((-n.x, n.z, -n.y))) or c)
            j = 1 + self.r(-facevary, facevary)
            j *= 1 + 0.05 * f.normal.z  # the sky is above
            try:
                g = to.faces.new([place[v] for v in f.verts])
            except ValueError:
                continue
            g[sm] = 1 if smooth else 0
            for a, b in zip(g.loops, f.loops):
                d = 1 - foot * (1 - min(1, (b.vert.co.z - low) / tall * 1.6))
                a[col] = (max(0, min(1, c[0] * j * d)), max(0, min(1, c[1] * j * d)), max(0, min(1, c[2] * j * d)), glow)
                a[uv].uv = (layer, 0)

    # ---------------------------------------------------------------- shapes
    def box(self, at, size, color, rot=(0, 0, 0), bevel=0.05, crooked=0.02, taper=1.0, **more):
        """Around its middle. taper: how wide the top is. crooked: metres every corner is off."""
        x, y, z = (a / 2 for a in size)
        verts = []
        for sy in (-1, 1):
            t = taper if sy > 0 else 1
            for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                verts.append((sx * x * t + self.r(-crooked, crooked), sy * y + self.r(-crooked, crooked), sz * z * t + self.r(-crooked, crooked)))
        faces = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
        self.push(at, rot)
        self.add(verts, faces, color, bevel=min(bevel, min(size) * 0.3), **more)
        return self.pop()

    def hull(self, points, color, bevel=0.06, **more):
        """The skin around a cloud of points: every stone in the game."""
        bm = bmesh.new()
        for p in points:
            bm.verts.new(p)
        out = bmesh.ops.convex_hull(bm, input=bm.verts)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
        bmesh.ops.dissolve_limit(bm, angle_limit=0.16, verts=bm.verts, edges=bm.edges)
        bm.verts.index_update()
        verts, faces = [tuple(v.co) for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces]
        bm.free()
        return self.add(verts, faces, color, bevel=bevel, **more)

    def rock(self, at, size, color="rock", rot=(0, 0, 0), points=16, flat=0.0, square=0.45, bevel=None, **more):
        """A boulder with a few big flat faces. square 0: round, 1: like a block. flat: 1 = level top."""
        pts = []
        for _ in range(points):
            d = Vector((self.rnd.gauss(0, 1), self.rnd.gauss(0, 1), self.rnd.gauss(0, 1))).normalized()
            m = max(abs(d.x), abs(d.y), abs(d.z))
            d = d * (1 - square) + d / m * square * 0.86
            d *= self.r(0.86, 1.0)
            if flat and d.y > 0:
                d.y = d.y * (1 - flat) + 0.8 * flat
            pts.append((d.x * size[0] / 2, d.y * size[1] / 2, d.z * size[2] / 2))
        self.push(at, rot)
        self.hull(pts, color, bevel=bevel if bevel is not None else min(size) * 0.055, **more)
        return self.pop()

    def _round_wood(self, color, more):
        """Round wood is a trunk, a branch, a pole or something turned: it wears bark that runs along it, never planks with nails."""
        if "mat" not in more and not self.mat and made_of(color) == "wood":
            more["mat"] = "bark"

    def log(self, a, b, r0, color, r1=None, sides=7, bevel=0.03, cut=None, bend=0.0, rings=1, wobble=0.06, **more):
        """A round beam from a to b. cut: color of its two ends."""
        self._round_wood(color, more)
        r1 = r0 if r1 is None else r1
        a, b = Vector(a), Vector(b)
        way = b - a
        q = Vector((0, 1, 0)).rotation_difference(way.normalized())
        side = q @ Vector((1, 0, 0))
        spin = self.r(0, 6.28)
        own = [1 + self.r(-wobble, wobble) for _ in range(sides)]
        verts, faces = [], []
        for i in range(rings + 1):
            t = i / rings
            c = a + way * t + side * math.sin(t * math.pi) * bend
            rad = r0 + (r1 - r0) * t
            for k in range(sides):
                ang = spin + k * 2 * math.pi / sides
                verts.append(tuple(c + q @ Vector((math.cos(ang), 0, math.sin(ang))) * rad * own[k]))
        for i in range(rings):
            for k in range(sides):
                n = (k + 1) % sides
                faces.append((i * sides + k, i * sides + n, (i + 1) * sides + n, (i + 1) * sides + k))
        faces += [tuple(range(sides)), tuple(range(rings * sides, (rings + 1) * sides))]
        if cut:
            d = way.normalized()
            more["tone"] = lambda p, n, c=cut: c if abs(n.dot(self._way(d))) > 0.93 else None
        return self.add(verts, faces, color, bevel=min(bevel, r0 * 0.4, max(r1, 0.01) * 0.6), **more)

    def _way(self, d):
        return (self.stack[-1][0] @ d).normalized()

    def lathe(self, at, profile, color, sides=12, rot=(0, 0, 0), bevel=0.0, wobble=0.0, **more):
        """Turned like on a potter's wheel. profile: (radius, height) from the foot to the top."""
        self._round_wood(color, more)
        verts, faces, rows = [], [], []
        for rad, h in profile:
            if rad <= 1e-4:
                rows.append([len(verts)])
                verts.append((0, h, 0))
                continue
            rows.append(list(range(len(verts), len(verts) + sides)))
            for k in range(sides):
                a = k * 2 * math.pi / sides
                w = rad * (1 + self.r(-wobble, wobble))
                verts.append((math.cos(a) * w, h, math.sin(a) * w))
        for low, high in zip(rows, rows[1:]):
            for k in range(sides):
                n = (k + 1) % sides
                if len(low) == 1:
                    faces.append((low[0], high[n], high[k]))
                elif len(high) == 1:
                    faces.append((low[k], low[n], high[0]))
                else:
                    faces.append((low[k], low[n], high[n], high[k]))
        for row in (rows[0], rows[-1]):
            if len(row) > 1:
                faces.append(tuple(row))
        self.push(at, rot)
        self.add(verts, faces, color, bevel=bevel, **more)
        return self.pop()

    def ball(self, at, radii, color, rot=(0, 0, 0), detail=2, lumps=0.0, shape=None, smooth=True, **more):
        """A soft round thing. shape(p) may move every point of the unit ball first."""
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=detail, radius=1.0)
        off = Vector((self.r(-9, 9), self.r(-9, 9), self.r(-9, 9)))
        verts = []
        for v in bm.verts:
            p = v.co.copy()
            if lumps:
                p *= 1 + lumps * noise(p * 1.7 + off)
            if shape:
                p = Vector(shape(p))
            verts.append((p.x * radii[0], p.y * radii[1], p.z * radii[2]))
        faces = [[v.index for v in f.verts] for f in bm.faces]
        bm.free()
        self.push(at, rot)
        self.add(verts, faces, color, smooth=smooth, **{"facevary": 0.0, **more})
        return self.pop()

    def sheet(self, func, nu, nv, color, thick=0.0, **more):
        """A surface func(u, v) -> point with u and v from 0 to 1. thick: metres, closed on all sides."""
        top = [[Vector(func(i / nu, j / nv)) for j in range(nv + 1)] for i in range(nu + 1)]
        verts, faces = [tuple(p) for row in top for p in row], []
        w = nv + 1
        for i in range(nu):
            for j in range(nv):
                faces.append((i * w + j, (i + 1) * w + j, (i + 1) * w + j + 1, i * w + j + 1))
        if thick:
            n = len(verts)
            for i in range(nu + 1):
                for j in range(nv + 1):
                    du = top[min(i + 1, nu)][j] - top[max(i - 1, 0)][j]
                    dv = top[i][min(j + 1, nv)] - top[i][max(j - 1, 0)]
                    verts.append(tuple(top[i][j] - du.cross(dv).normalized() * thick))
            faces += [tuple(n + i for i in reversed(f)) for f in list(faces)]
            rim = [(i, 0) for i in range(nu)] + [(nu, j) for j in range(nv)] + [(i, nv) for i in range(nu, 0, -1)] + [(0, j) for j in range(nv, 0, -1)]
            ids = [i * w + j for i, j in rim]
            for a, b in zip(ids, ids[1:] + ids[:1]):
                faces.append((a, b, n + b, n + a))
        return self.add(verts, faces, color, **more)

    def planks(self, x0, x1, y0, y1, z, color, count, thick=0.07, gap=0.02, upright=True, rot=(0, 0, 0), at=(0, 0, 0), **more):
        """A wall of boards in the x-y plane, every board a little different."""
        self.push(at, rot)
        cuts = [0.0]
        for _ in range(count):
            cuts.append(cuts[-1] + self.r(0.8, 1.25))
        a, b = (x0, x1) if upright else (y0, y1)
        cuts = [a + (b - a) * c / cuts[-1] for c in cuts]
        for p, q in zip(cuts, cuts[1:]):
            d, off = self.r(-0.04, 0.04), self.r(-0.015, 0.015)
            if upright:
                self.box(((p + q) / 2, (y0 + y1) / 2 + d / 2, z + off), (q - p - gap, y1 - y0 + d, thick), color, bevel=0.025, crooked=0.012, vary=0.10, **more)
            else:
                self.box(((x0 + x1) / 2 + d / 2, (p + q) / 2, z + off), (x1 - x0 + d, q - p - gap, thick), color, bevel=0.025, crooked=0.012, vary=0.10, **more)
        return self.pop()

    def masonry(self, x0, x1, y0, y1, z0, z1, color="stone", row=0.62, bevel=0.07, loose=0.03, cap=None, back="shadow", **more):
        """A wall of big cut stones, like the wall the hero hides behind in the key picture."""
        rows = max(1, round((y1 - y0) / row))
        self.box(((x0 + x1) / 2, (y0 + y1) / 2 - 0.02, (z0 + z1) / 2), (x1 - x0 - 0.16, y1 - y0 - 0.12, z1 - z0 - 0.16), back, bevel=0, crooked=0)
        along_x = (x1 - x0) >= (z1 - z0)
        a, b = (x0, x1) if along_x else (z0, z1)
        h = (y1 - y0) / rows
        for i in range(rows):
            count = max(1, round((b - a) / (h * self.r(1.5, 2.1))))
            cuts = [0.0]
            for _ in range(count):
                cuts.append(cuts[-1] + self.r(0.7, 1.35))
            cuts = [a + (b - a) * c / cuts[-1] for c in cuts]
            for p, q in zip(cuts, cuts[1:]):
                out = self.r(-loose, loose)
                m, w = (p + q) / 2, q - p - 0.03
                y = y0 + (i + 0.5) * h
                if along_x:
                    self.box((m, y, (z0 + z1) / 2), (w, h - 0.03, z1 - z0 + out), color, bevel=bevel, crooked=0.02, vary=0.09, **more)
                else:
                    self.box(((x0 + x1) / 2, y, m), (x1 - x0 + out, h - 0.03, w), color, bevel=bevel, crooked=0.02, vary=0.09, **more)
        if cap:
            self.box(((x0 + x1) / 2, y1 + 0.09, (z0 + z1) / 2), (x1 - x0 + 0.2, 0.2, z1 - z0 + 0.2), cap, bevel=0.06, crooked=0.03)
        return self

    # ---------------------------------------------------------------- finish
    def occlude(self, reach=1.0, strength=0.55, rays=28, ground=None, ignore=()):
        """Painted dark where two things meet, so everything sits instead of floats. ground: height of a floor below it."""
        verts, polys = [], []
        for name, part in self.parts.items():
            if name in ignore:
                continue
            n, p = len(verts), V(part["pivot"])
            part["bm"].normal_update()  # new faces have no direction yet, and without one the rays start inside the body
            part["bm"].verts.index_update()
            verts += [v.co + p for v in part["bm"].verts]
            polys += [[n + v.index for v in f.verts] for f in part["bm"].faces]
        if ground is not None:
            n = len(verts)
            verts += [Vector((x, y, ground)) for x, y in ((-99, -99), (99, -99), (99, 99), (-99, 99))]
            polys.append([n, n + 1, n + 2, n + 3])
        tree = BVHTree.FromPolygons(verts, polys)
        rnd = random.Random(5)
        dirs = []
        for i in range(rays):
            z = 1 - (i + 0.5) / rays
            a = i * 2.39996
            q = math.sqrt(max(0, 1 - z * z))
            dirs.append(Vector((math.cos(a) * q, math.sin(a) * q, z * 0.9 + 0.1)))
        for name, part in self.parts.items():
            bm, p = part["bm"], V(part["pivot"])
            col, sm, seen = bm.loops.layers.color["Col"], bm.faces.layers.int["smooth"], {}
            for f in bm.faces:
                mid = f.calc_center_median()
                for loop in f.loops:
                    c = loop[col]
                    if c[3] > 0.5:
                        continue
                    n = loop.vert.normal if f[sm] else f.normal
                    key = (loop.vert.index, round(n.x, 1), round(n.y, 1), round(n.z, 1))
                    if key not in seen:
                        q = Vector((0, 0, 1)).rotation_difference(n)
                        start = loop.vert.co.lerp(mid, 0.06) + p + n * 0.012
                        dark = 0
                        for d in dirs:
                            hit = tree.ray_cast(start, q @ d, reach)
                            if hit[0] is not None:
                                dark += (1 - hit[3] / reach) ** 0.7 * (0.35 + 0.65 * d.z)
                        seen[key] = min(1, dark / (rays * 0.5))
                    k = 1 - strength * seen[key]
                    # shadows are deep teal, never grey
                    loop[col] = (c[0] * k * (0.5 + 0.5 * k), c[1] * k * (0.64 + 0.36 * k), c[2] * k * (0.74 + 0.26 * k), c[3])
        return self

    def split(self, longest):
        """Cuts long edges, so painted shadows have points to live on."""
        for part in self.parts.values():
            bm = part["bm"]
            for _ in range(4):
                long = [e for e in bm.edges if e.calc_length() > longest]
                if not long:
                    break
                bmesh.ops.subdivide_edges(bm, edges=long, cuts=1, use_grid_fill=True)
        return self

    def skin(self, start, way, reach=9.0):
        """Where a line from start hits the part we are working on: (point, normal), in the numbers we are using now."""
        r, o, s = self.stack[-1]
        bm = self.now["bm"]
        bm.verts.index_update()
        tree = BVHTree.FromPolygons([v.co + V(self.now["pivot"]) for v in bm.verts], [[v.index for v in f.verts] for f in bm.faces])
        d = V(r @ Vector(way)).normalized()
        p, n, _, _ = tree.ray_cast(V(o + r @ (Vector(start) * s)), d, reach)
        if p is None:
            return None
        if n.dot(d) > 0:
            n = -n
        back = r.transposed()
        return tuple(back @ (Vector((-p.x, p.z, -p.y)) - o) / s), tuple(back @ Vector((-n.x, n.z, -n.y)))

    def skeleton(self, bones, bind, blend=0.25):
        """Makes the model one skinned mesh. bones: (name, parent or None, head, tail) in Unity metres.
        bind: the name of a part -> the bone it hangs on, or a list of bones in a row (the part bends along them).
        A model from Tripo that replaces ours must bring bones with the same names."""
        self.rig = dict(bones=bones, bind=bind, blend=blend)
        return self

    def triangles(self):
        return sum(len(f.verts) - 2 for p in self.parts.values() for f in p["bm"].faces)

    def objects(self):
        made = []
        for name, part in self.parts.items():
            bm = part["bm"]
            sm = bm.faces.layers.int["smooth"]
            for f in bm.faces:
                f.smooth = f[sm] == 1
            bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
            mesh = bpy.data.meshes.new(name)
            bm.to_mesh(mesh)
            ob = bpy.data.objects.new(name, mesh)
            ob.location = V(part["pivot"])
            bpy.context.scene.collection.objects.link(ob)
            made.append(ob)
        return made
