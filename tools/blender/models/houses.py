"""The houses of the village. Every one is made for its own place: the numbers are the same as in tools/world/Village.cs.
Next to every house stands its glass as a file of its own (…_glass), because the lights go out one by one."""
import math
from kit import Model, Vector, mix

PITCH, SLAB, EAVE, GABLE = 32.0, 0.35, 0.7, 0.6
TAN, COS = math.tan(math.radians(PITCH)), math.cos(math.radians(PITCH))
VIEWS = {}


def on_wall(m, w, d, face, along, y, out=0.0):
    """From here on x runs along that wall, y is up and -z looks out of it."""
    if face == "N":
        return m.push((along, y, -d / 2 - out))
    if face == "S":
        return m.push((along, y, d / 2 + out), (0, 180, 0))
    if face == "E":
        return m.push((w / 2 + out, y, along), (0, -90, 0))
    return m.push((-w / 2 - out, y, along), (0, 90, 0))


def timber(m, w, d, wall_h, rise, ridge_z, blocked, wood="wood", low=1.05):
    """A frame of old beams in front of the plaster: posts at the corners, a rail around the middle and one under the roof,
    studs between them, and one brace in every wall that has room for it. No two beams are quite straight."""
    t, out = 0.20, 0.035
    for face, size in (("N", w), ("S", w), ("E", d), ("W", d)):
        mid = low + (wall_h - low) * m.r(0.44, 0.5)
        for sx in (-1, 1):
            on_wall(m, w, d, face, sx * (size / 2 - t / 2 + 0.03), (low + wall_h) / 2).box((0, 0, -out), (t + 0.04, wall_h - low + 0.1, 0.16), wood, rot=(0, 0, m.r(-1.2, 1.2)), bevel=0.03, crooked=0.02, vary=0.10).pop()
        for y, thick in ((low, t), (mid, t * 0.85), (wall_h - 0.12, t)):
            x = -size / 2 + 0.1
            while x < size / 2 - 0.15:
                step = min(m.r(0.9, 1.6), size / 2 - 0.1 - x)
                if not blocked(face, x + step / 2, y, -0.12) and step > 0.3:
                    on_wall(m, w, d, face, x + step / 2, y).box((0, 0, -out), (step + 0.03, thick, 0.14), wood, rot=(0, 0, m.r(-0.8, 0.8)), bevel=0.03, crooked=0.015, vary=0.10).pop()
                x += step
        studs = max(1, round(size / 1.7))
        braced = False
        for i in range(1, studs):
            x = -size / 2 + i * size / studs + m.r(-0.12, 0.12)
            for y0, y1 in ((low, mid), (mid, wall_h - 0.12)):
                y = (y0 + y1) / 2
                if blocked(face, x, y, 0.0):
                    continue
                on_wall(m, w, d, face, x, y).box((0, 0, -out), (t * 0.8, y1 - y0, 0.13), wood, rot=(0, 0, m.r(-2, 2)), bevel=0.03, crooked=0.015, vary=0.10).pop()
                # a brace leans against a stud where nothing is in its way: the house was pushed straight again
                bx = x + (size / studs) * 0.5
                if not braced and y0 == mid and not blocked(face, bx, y, 0.1) and abs(bx) < size / 2 - 0.5:
                    on_wall(m, w, d, face, bx, y).box((0, 0, -out + 0.01), (t * 0.7, (y1 - y0) * 1.25, 0.12), wood, rot=(0, 0, m.r(32, 40) * (1 if i % 2 else -1)), bevel=0.03, crooked=0.015, vary=0.10).pop()
                    braced = True
        if (face in "NS") == ridge_z:
            # the gable: a king post and two struts under the roof
            if not blocked(face, 0, wall_h + rise * 0.45, 0.0):
                on_wall(m, w, d, face, 0, wall_h + rise * 0.45).box((0, 0, -out), (t * 0.85, rise * 0.86, 0.13), wood, bevel=0.03, crooked=0.02, vary=0.10).pop()
            for sx in (-1, 1):
                if not blocked(face, sx * size * 0.2, wall_h + rise * 0.3, 0.0):
                    on_wall(m, w, d, face, sx * size * 0.2, wall_h + rise * 0.30).box((0, 0, -out), (t * 0.7, rise * 0.62, 0.12), wood, rot=(0, 0, sx * -28), bevel=0.03, crooked=0.02, vary=0.10).pop()


def lantern(m, g, w, d, face, along, y, brass="brass"):
    """A small lantern on an iron arm beside the door. Its glass belongs to the lights of the house: it goes out with them."""
    for q in (m, g):
        on_wall(q, w, d, face, along, y, 0.02)
    m.box((0, 0.30, -0.26), (0.06, 0.06, 0.52), "metal", bevel=0.015, crooked=0.005, mat="metal")
    m.box((0, 0.16, -0.10), (0.05, 0.30, 0.05), "metal", rot=(38, 0, 0), bevel=0.012, crooked=0.005, mat="metal")
    m.log((0, 0.30, -0.46), (0, 0.16, -0.46), 0.012, "metal", sides=4, bevel=0, mat="metal")
    m.lathe((0, -0.20, -0.46), [(0.07, 0), (0.11, 0.03), (0.105, 0.07)], brass, sides=6, mat="metal")
    m.lathe((0, 0.10, -0.46), [(0.13, 0), (0.07, 0.07), (0.02, 0.10), (0.03, 0.14), (0, 0.15)], brass, sides=6, mat="metal")
    for k in range(4):
        a = k * math.pi / 2 + math.pi / 4
        m.box((math.cos(a) * 0.095, -0.03, -0.46 + math.sin(a) * 0.095), (0.022, 0.24, 0.022), brass, bevel=0.005, crooked=0, mat="metal")
    g.lathe((0, -0.13, -0.46), [(0.085, 0), (0.092, 0.11), (0.085, 0.22)], "#ffb445", sides=6, glow=1.0, vary=0)
    m.pop(), g.pop()


def mends(m, w, d, wall_h, count, blocked, colors=("wood2", "#8a7a5a", "#6a5a4a", "teal", "plum")):
    """Odd planks nailed over what broke: none fits the wall, every one has another color. The world is mended like the rabbit."""
    for i in range(count):
        face = "NSEW"[(i * 3 + m.rnd.randrange(4)) % 4]
        size = w if face in "NS" else d
        a, y = m.r(-size / 2 + 0.8, size / 2 - 0.8), m.r(1.3, wall_h - 0.5)
        if blocked(face, a, y, 0.15):
            continue
        on_wall(m, w, d, face, a, y)
        tilt = m.r(-24, 24)
        for k in range(m.rnd.randrange(2, 4)):
            long = m.r(0.55, 1.0)
            m.box((m.r(-0.06, 0.06), (k - 1) * 0.19, -0.075 - 0.01 * k), (long, 0.16, 0.05), colors[(i + k) % len(colors)], rot=(0, 0, tilt + m.r(-7, 7)), bevel=0.015, crooked=0.01, vary=0.12, mat="wood" if k % 2 else "paint")
            for sx in (-1, 1):
                m.ball((sx * (long / 2 - 0.07), (k - 1) * 0.19, -0.11), (0.018, 0.018, 0.012), "brass", detail=1, vary=0, mat="metal")
        m.pop()


def house(name, w, d, wall_h, ridge_z, color, windows, doors, chimneys=(), seed=1, roof="roof", extras=None, foot=3.0, patch=6,
          wall_mat=None, roof_mat="slab", frame=True, trim="plum", lamp=True, mended=3, chimney="stone", lattice=False):
    """windows: (wall, metres along it, middle height, width, height). doors: (wall, along, bottom, open).
    Every house is its own: color and material of its wall and roof, a timber frame or none, the color of its window frames,
    how often it was mended. No two are alike."""
    m, g = Model(name, seed), Model(name + "_glass", seed)
    span, length = (w, d) if ridge_z else (d, w)
    rise = span / 2 * TAN
    # ---- walls: a crooked clay body with the triangle under the roof in one piece
    sec = [(-span / 2, -foot), (span / 2, -foot), (span / 2 + 0.04, wall_h), (m.r(-0.06, 0.06), wall_h + rise), (-span / 2 - 0.04, wall_h)]
    def at(a, y, l):
        return (a, y, l) if ridge_z else (l, y, a)
    verts = [at(a + m.r(-0.03, 0.03), y, -length / 2) for a, y in sec] + [at(a + m.r(-0.03, 0.03), y, length / 2) for a, y in sec]
    # brighter near the top, a little dirt where it meets the ground
    clay = lambda p, n: mix(color, "#67757d", max(0.0, 0.45 - 0.5 * max(0, p.y))) if p.y < 0.9 else None
    m.add(verts, [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5), (0, 5, 6, 1), (1, 6, 7, 2), (2, 7, 8, 3), (3, 8, 9, 4), (4, 9, 5, 0)], color, bevel=0.09, segments=2, vary=0.03, tone=clay, mat=wall_mat or "plaster")
    # ---- foundation stones: big ones at the corners, a few between
    for sx in (-1, 1):
        for sz in (-1, 1):
            for lay in range(2 + (seed + sx + sz) % 2):
                s = m.r(0.42, 0.62)
                m.box((sx * (w / 2 - 0.02), 0.20 + lay * 0.40, sz * (d / 2 - 0.02)), (s + 0.25 * (lay % 2), 0.40, s + 0.25 * ((lay + 1) % 2)), "stone", rot=(0, m.r(-7, 7), 0), bevel=0.07, crooked=0.03, vary=0.10)
    def blocked(face, along, y, room=0.75):
        for f, a, by, ww, hh in windows:
            if f == face and abs(a - along) < ww / 2 + room and abs(by - y) < hh / 2 + room * 0.75:
                return True
        return any(f == face and abs(a - along) < 1.0 + room * 0.6 and y < b + 2.9 for f, a, b, o in doors)
    for face, size in (("N", w), ("S", w), ("E", d), ("W", d)):
        x = -size / 2 + 0.75
        while x < size / 2 - 0.7:
            step = m.r(0.5, 0.95)
            if not blocked(face, x + step / 2, 0.2, 0.3):
                on_wall(m, w, d, face, x + step / 2, 0.16).box((0, 0, 0), (step - 0.05, m.r(0.30, 0.46), 0.26), "stone", bevel=0.06, crooked=0.03, vary=0.10).pop()
            x += step
        # single stones that look out of the clay, in twos: the wall was mended by hand
        for _ in range(patch // 3):
            a, y = m.r(-size / 2 + 0.7, size / 2 - 0.7), m.r(1.1, wall_h - 0.6)
            if not blocked(face, a, y):
                on_wall(m, w, d, face, a, y)
                m.box((0, 0, 0), (m.r(0.45, 0.62), 0.27, 0.11), "stone2", rot=(0, 0, m.r(-5, 5)), bevel=0.04, crooked=0.02)
                if m.rnd.random() < 0.6:
                    m.box((m.r(-0.25, 0.25), -0.32, 0), (m.r(0.35, 0.5), 0.25, 0.10), "stone", rot=(0, 0, m.r(-5, 5)), bevel=0.04, crooked=0.02)
                m.pop()
    if frame:
        timber(m, w, d, wall_h, rise, ridge_z, blocked)
    mends(m, w, d, wall_h, mended, blocked)
    # ---- roof: thick tiles in rows, every one a little different. It hangs down in the middle and bends up at its ends
    run = span / 2 + EAVE
    half = length / 2 + GABLE
    rows = max(6, round(run / COS / 0.62))
    top = SLAB / COS + 0.02
    for s in (-1, 1):
        for i in range(rows):
            u0, u1 = i / rows, (i + 1) / rows + 0.05
            boards = max(5, round(length / 0.72)) + (i % 2)
            cuts = [0.0]
            for _ in range(boards):
                cuts.append(cuts[-1] + m.r(0.55, 0.9))
            cuts = [-half + 2 * half * c / cuts[-1] for c in cuts]
            for l0, l1 in zip(cuts, cuts[1:]):
                def pt(u, l, lift):
                    sag = -0.13 * math.cos(l / half * math.pi / 2) * (1 - abs(u - 0.45))
                    kick = 0.16 * max(0, u - 0.62) / 0.38
                    return at(s * run * u, wall_h + rise - run * u * TAN + sag + kick + lift, l)
                over = 0.02 if 0 < i else 0.0
                lift = top + m.r(-0.015, 0.035)
                low = 0.16 if i == rows - 1 else 0.10
                g0, g1 = l0 + 0.02, l1 - 0.02
                k = m.r(-0.02, 0.09)
                v = [pt(u0, g0, lift - low), pt(u1 + k / run, g0, lift + over - low), pt(u1 + k / run, g1, lift + over - low), pt(u0, g1, lift - low),
                     pt(u0, g0, lift - 0.03), pt(u1 + k / run, g0, lift + 0.09), pt(u1 + k / run, g1, lift + 0.09), pt(u0, g1, lift - 0.03)]
                if m.rnd.random() < 0.035 and 0 < i < rows - 1:
                    continue  # a tile is gone. Under it you see the dark boards
                tile = roof if m.rnd.random() > 0.08 else ("moss" if m.rnd.random() < 0.5 else "wood2")  # some were replaced by what was at hand
                m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], tile, bevel=0.03, vary=0.13, light=0.12, mat=roof_mat if tile == roof else "wood")
        # the underside, so nobody looks into the roof
        a = [at(s * run * u, wall_h + rise - run * u * TAN + top - 0.12 + (0.14 * max(0, u - 0.62) / 0.38), l) for u in (0, 1) for l in (-half + 0.08, half - 0.08)]
        b = [(p[0], p[1] - 0.12, p[2]) for p in a]
        m.add(a + b, [(0, 1, 3, 2), (4, 6, 7, 5), (0, 2, 6, 4), (1, 5, 7, 3), (0, 4, 5, 1), (2, 3, 7, 6)], "wood", vary=0)
        # the thick bent board at each gable, the strongest line of the house
        for e in (-1, 1):
            n = 6
            for i in range(n):
                def edge(u, dy, dl):
                    kick = 0.22 * max(0, u - 0.60) / 0.40
                    return at(s * run * u, wall_h + rise - run * u * TAN + kick + dy, e * (half + dl))
                u0, u1 = i / n * 1.02, (i + 1) / n * 1.02
                v = [edge(u0, top - 0.46, -0.10), edge(u1, top - 0.44, -0.10), edge(u1, top - 0.44, 0.12), edge(u0, top - 0.46, 0.12), edge(u0, top + 0.10, -0.10), edge(u1, top + 0.10, -0.10), edge(u1, top + 0.10, 0.12), edge(u0, top + 0.10, 0.12)]
                m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], mix(roof, "wood", 0.6), bevel=0.03, vary=0.05, mat="wood")
    ridge = wall_h + rise + top
    n = max(3, round(length / 1.3))
    for i in range(n):
        l = -half + (i + 0.5) * 2 * half / n
        sag = -0.13 * math.cos(l / half * math.pi / 2) * 0.55
        size = (0.66, 0.24, 2 * half / n + 0.06) if ridge_z else (2 * half / n + 0.06, 0.24, 0.66)
        m.box(at(0, ridge + sag + 0.02, l), size, mix(roof, "wood", 0.35), rot=(m.r(-2, 2), m.r(-2, 2), m.r(-2, 2)), bevel=0.07, crooked=0.03, vary=0.08, mat=roof_mat)
    # ---- beams under the eaves: the heavy brackets of the key picture
    for s in (-1, 1):
        count = max(2, round(length / 2.6))
        for i in range(count):
            l = -length / 2 + 0.35 + i * (length - 0.7) / (count - 1)
            face = ("E" if s > 0 else "W") if ridge_z else ("S" if s > 0 else "N")
            if blocked(face, l, wall_h - 0.5, 0.18):
                continue
            m.log(at(s * (span / 2 - 0.05), wall_h - 0.85, l), at(s * (span / 2 + 0.48), wall_h - 0.22, l), 0.13, "wood", sides=4, bevel=0.03)
            m.box(at(s * (span / 2 + 0.06), wall_h - 0.55, l), (0.24, 1.0, 0.24), "wood", bevel=0.04)
    for e in (-1, 1):
        # one beam sticks out below the ridge, one lies across the gable
        m.box(at(0, wall_h + rise - 0.42, e * (length / 2 + 0.22)), at(0.30, 0.34, 0.62), "wood", bevel=0.05, crooked=0.02)
        face = ("S" if e > 0 else "N") if ridge_z else ("E" if e > 0 else "W")
        if not blocked(face, 0, wall_h + 0.02, 0.1) and not any(f == face and abs(y - wall_h) < hh / 2 + 0.25 for f, a, y, ww, hh in windows):
            m.box(at(0, wall_h + 0.02, e * (length / 2 + 0.03)), at(span - 0.1, 0.24, 0.16), "wood", bevel=0.04, crooked=0.02)
    # ---- windows: a thick frame, a sill, a cross. One has a flower box, one a crooked shutter
    for i, (face, a, y, ww, hh) in enumerate(windows):
        for q in (m, g):
            on_wall(q, w, d, face, a, y, 0.06)  # the wall is crooked: the window stands a little in front of it
        t = 0.19
        tilt = m.r(-1.5, 1.5)
        m.push((0, 0, 0), (0, 0, tilt))
        m.box((-ww / 2 - t / 2, 0, -0.06), (t, hh + 0.1, 0.24), trim, bevel=0.045, crooked=0.012, mat="paint")
        m.box((ww / 2 + t / 2, 0, -0.06), (t, hh + 0.1, 0.24), trim, bevel=0.045, crooked=0.012, mat="paint")
        m.box((0, hh / 2 + t / 2, -0.07), (ww + 2 * t + 0.10, t + 0.02, 0.28), trim, bevel=0.045, crooked=0.012, mat="paint")
        m.box((0, -hh / 2 - t / 2, -0.10), (ww + 2 * t + 0.16, t, 0.36), trim, bevel=0.045, crooked=0.012, mat="paint")
        if lattice:
            # small panes in lead: three across, four up
            for k in (-1, 1):
                m.box((k * ww / 6, 0, -0.105), (0.035, hh, 0.035), "metal", bevel=0, crooked=0, mat="metal")
            for k in (-1, 0, 1):
                m.box((0, k * hh / 4, -0.105), (ww, 0.035, 0.035), "metal", bevel=0, crooked=0, mat="metal")
        else:
            m.box((0, 0, -0.07), (0.10, hh, 0.10), trim, bevel=0.02, crooked=0, mat="paint")
            m.box((0, 0.02, -0.07), (ww, 0.10, 0.10), trim, bevel=0.02, crooked=0, mat="paint")
        m.box((0, 0, 0.0), (ww + 0.1, hh + 0.1, 0.04), "shadow", bevel=0, crooked=0)
        if i == seed % max(1, len(windows)):
            m.box((0, -hh / 2 - 0.36, -0.27), (ww + 0.1, 0.26, 0.32), "wood2", bevel=0.04)
            for k in range(5):
                m.ball((-ww / 2 + 0.12 + k * ww / 5, -hh / 2 - 0.15 + 0.05 * (k % 2), -0.28), (0.14, 0.12, 0.13), "grass" if k % 2 else "tree", detail=1, lumps=0.4, smooth=False)
        elif i == (seed + 1) % max(1, len(windows)) and ww < 1.2:
            m.push((ww / 2 + t + 0.30, 0, -0.10), (0, m.r(-22, -8), m.r(-3, 3)))
            m.planks(-0.27, 0.27, -hh / 2, hh / 2, 0, "wood2", 3, thick=0.06)
            m.box((0, hh * 0.28, -0.05), (0.52, 0.11, 0.05), "wood", bevel=0.02).box((0, -hh * 0.28, -0.05), (0.52, 0.11, 0.05), "wood", bevel=0.02)
            m.pop()
        m.pop()
        # the panes: warmer in the middle, never one flat square
        g.push((0, 0, 0), (0, 0, tilt))
        for sx in (-1, 1):
            for sy in (-1, 1):
                g.box((sx * ww / 4, sy * hh / 4, -0.075), (ww / 2 - 0.05, hh / 2 - 0.05, 0.03), "#ffb445" if sy < 0 else "#ff9c35", bevel=0, crooked=0.01, vary=0.05, glow=1.0)
        g.pop()
        m.pop(), g.pop()
    # ---- doors: planks in a round frame of stones, one step before it
    for face, a, b, opened in doors:
        on_wall(m, w, d, face, a, b)
        hw, side = 0.62, 1.38
        m.box((0, 0.95, 0.0), (2 * hw, 1.9, 0.06), "shadow", bevel=0, crooked=0)
        pts = 7
        for i in range(pts):
            t0, t1 = math.pi * i / pts, math.pi * (i + 1) / pts
            inner, outer = hw - 0.02, hw + 0.36
            y = lambda t, r: side + math.sin(t) * r * 0.92
            v = [(math.cos(t0) * inner, y(t0, inner), 0.02), (math.cos(t1) * inner, y(t1, inner), 0.02), (math.cos(t1) * outer, y(t1, outer), 0.02), (math.cos(t0) * outer, y(t0, outer), 0.02)]
            v += [(p[0], p[1], -0.20 - 0.03 * (i % 2)) for p in v]
            m.add(v, [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], "stone2", bevel=0.045, vary=0.10)
        for s in (-1, 1):
            for i in range(3):
                m.box((s * (hw + 0.17 + 0.05 * (i % 2)), 0.24 + i * 0.44, -0.09), (0.40 + 0.10 * (i % 2), 0.42, 0.25), "stone2", bevel=0.05, crooked=0.02, vary=0.10)
        def leaf():
            for i in range(5):
                x = -hw + 0.03 + (i + 0.5) * (2 * hw - 0.06) / 5
                tall = side + 0.90 * math.sqrt(max(0, hw * hw - x * x)) - 0.05
                m.box((x, tall / 2, -0.04), ((2 * hw - 0.06) / 5 - 0.015, tall, 0.10), "#546168", bevel=0.025, crooked=0.008, vary=0.10)
            for y in (0.42, 1.42):
                m.box((0, y, -0.105), (2 * hw - 0.12, 0.13, 0.05), "wood", bevel=0.02)
            m.ball((hw - 0.24, 0.98, -0.16), (0.07, 0.07, 0.06), "#975357", detail=1)
        if opened:
            m.push((-hw, 0, -0.06), (0, 112, 0)).push((hw, 0, 0))
            leaf()
            m.pop().pop()
        else:
            leaf()
        m.box((0.03, 0.07 - max(0, b), -0.52), (1.7, 0.18 + max(0, b), 0.72), "stone", bevel=0.06, crooked=0.03, rot=(0, m.r(-3, 3), 0))
        m.pop()
    # ---- chimneys: three or four big stones, wider at the foot
    for cx, cz in chimneys:
        top_y, y, i = wall_h + rise + 1.4, wall_h + 0.2, 0
        while y < top_y - 0.05:
            h = min(m.r(0.55, 0.8), top_y - y)
            wide = 1.24 - 0.20 * (y - wall_h) / (top_y - wall_h)
            m.box((cx + m.r(-0.03, 0.03), y + h / 2, cz + m.r(-0.03, 0.03)), (wide, h - 0.02, wide), chimney, rot=(0, m.r(-5, 5), m.r(-1.5, 1.5)), bevel=0.07, crooked=0.03, vary=0.08)
            if i % 2 == 1:  # a brass staple holds two stones together
                m.box((cx, y + 0.02, cz - wide / 2 - 0.02), (0.34, 0.08, 0.05), "brass", rot=(0, 0, m.r(-8, 8)), bevel=0.015, crooked=0, mat="metal")
            y += h
            i += 1
        m.box((cx, top_y + 0.13, cz), (1.52, 0.30, 1.52), "stone2", rot=(0, m.r(-4, 4), m.r(-2, 2)), bevel=0.08, crooked=0.03)
        m.box((cx, top_y + 0.29, cz), (0.72, 0.06, 0.72), "shadow", bevel=0, crooked=0)
    if lamp and doors:
        face, a, b, _ = doors[0]
        lantern(m, g, w, d, face, a + (1.25 if a < 0.3 else -1.25), b + 2.15)
    if extras:
        extras(m, g, w, d, wall_h, rise)
    m.split(1.9)
    m.occlude(reach=1.3, strength=0.50, rays=20, ground=0.0)
    return m, g


SPECS = {}


def spec(name, *args, **more):
    SPECS[name] = (args, more)
    VIEWS[name] = [(28, 16), (-62, 16)]


def W(face, along, y=2.4, w=1.1, h=1.3):
    return (face, along, y, w, h)


# No two alike: every house has its own wall, roof, frame and trim. Sizes, windows and doors are the ones of tools/world/Village.cs and must stay.
spec("Hut", 4, 4, 2.7, False, "#8c8f86", [W("N", -0.9, 1.6, 0.9, 0.9)], [("N", 0.9, 0.0, True)], seed=2, roof="#5a4a3a", roof_mat="wood", patch=3, wall_mat="wood", frame=False, trim="wood", lamp=False, mended=5)
spec("House_1", 7, 8, 4.4, True, "#c9b07c", [W("N", 0.9, 2.7), W("E", -2.2, 2.5), W("E", 2.0, 2.0), W("S", -1.3, 2.6)], [("E", 0.0, 0.0, False)], [(-1.8, 1.6)], seed=5, roof="roof", trim="#7a2d3a", lattice=True, mended=2)
spec("House_2", 6, 6, 3.9, False, "#4f8580", [W("N", -1.3, 2.7), W("N", 1.4, 2.7), W("W", 0.9, 2.2), W("S", 1.0, 2.3)], [("W", -1.2, 0.2, False)], [(1.7, -1.5)], seed=9, roof="#7a3a30", wall_mat="plaster2", trim="#d9c9a3", chimney="brick", mended=4)
spec("House_3", 5, 5.5, 6.6, False, "#b9a98c", [W("N", 0, 5.0), W("E", -1.0, 5.0), W("E", 1.2, 2.4), W("S", -0.5, 4.7)], [("E", -1.0, 0.2, False)], [(1.4, 1.2)], seed=13, patch=9, roof="slate", roof_mat="slates", trim="#3d5364", lattice=True, mended=3)
spec("House_4", 7.5, 5.5, 3.2, False, "#8a8f8a", [W("W", 0, 2.0), W("N", -1.8, 2.0), W("N", 1.6, 2.0), W("S", 1.5, 1.9)], [("N", 0.0, 0.0, False)], [(2.4, 1.2)], seed=17, roof="#6a5a34", roof_mat="thatch", wall_mat="stone", frame=False, trim="wood2", mended=2)
spec("House_5", 7, 9, 4.8, True, "#b5805c", [W("N", 0.6, 3.0), W("E", 1.8, 2.6, 0.9, 1.1), W("E", -2.4, 2.4), W("S", 1.2, 2.8)], [("E", -0.3, 0.0, False)], [(-1.8, -1.2)], seed=21, patch=9, roof="#4a5a64", roof_mat="slates", wall_mat="plaster2", trim="#2f6e6a", chimney="brick", mended=5)
spec("House_6", 6.5, 6, 4.2, True, "#d6cba8", [W("N", 0.3, 2.9), W("W", -1.4, 2.6), W("W", 1.4, 2.0), W("S", -0.8, 2.4)], [("N", -1.7, 0.0, False)], [(1.5, 1.3)], seed=25, roof="#8f3b30", trim="#5a4030", lattice=True, mended=3)
spec("House_7", 6, 7, 4.4, True, "#8c4a38", [W("N", 1.2, 3.2), W("E", 0.9, 2.4), W("S", 1.2, 1.8)], [("E", -1.4, 0.0, False)], [(-1.7, 1.4)], seed=29, roof="#3d4a52", roof_mat="slates", wall_mat="brick", frame=False, trim="#d9c9a3", mended=4)
spec("House_8", 5.5, 5, 3.0, True, "#7f9a78", [W("N", -1.2, 1.9), W("W", -0.9, 1.9), W("E", 0, 1.9), W("S", 0.9, 1.8)], [("N", 1.1, 0.0, False)], [(1.2, -1.0)], seed=33, roof="#7a4a2e", patch=3, wall_mat="plaster", trim="#7a2d3a", mended=6)


def maker(name):
    args, more = SPECS[name]
    make = lambda: house(name, *args, **more)
    make.__name__ = name
    return make


MODELS = [maker(n) for n in SPECS]
