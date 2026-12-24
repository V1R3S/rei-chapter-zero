"""The doors of the gates between the places. (0, 0, 0) is the middle of the foot. The sizes are the same as in MakeGates() in tools/world/Rules.cs."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Model, mix
from road import tube, bolts, IRON, OLD, DARK

VIEWS = {}


def wood_door(name, seed, wide, tall, sign):
    """A gate that hangs on two chains and falls down: thick boards with points at their feet, held by three bands of iron.
    From one side you see the bus, from the other an open eye: somebody warns you."""
    m = Model(name, seed)
    half, tip = wide / 2, 0.42
    m.box((0, (tall + tip) / 2, 0), (wide - 0.10, tall - tip, 0.12), DARK, bevel=0, crooked=0)
    n = 6 if wide < 4.5 else 8
    w = (wide - 0.04) / n
    for f in (0, 180):
        m.push((0, 0, 0), (0, f, 0))
        for i in range(n):
            x, c = -half + 0.02 + (i + 0.5) * w, mix("wood2", "wood", m.r(0.0, 0.5))
            top = tall - (m.r(0.0, 0.10) if 0 < i < n - 1 else 0)
            m.box((x, (top + tip) / 2, -0.12), (w - 0.05, top - tip, 0.15), c, bevel=0.035, crooked=0.014, vary=0.08)
            m.hull([(x + sx * (w / 2 - 0.03), tip + 0.02, -0.12 + sz * 0.07) for sx in (-1, 1) for sz in (-1, 1)] + [(x + m.r(-0.04, 0.04), m.r(0.0, 0.05), -0.12)], IRON, bevel=0.015)
        for h in (0.17, 0.50, 0.87):
            m.box((0, tall * h, -0.23), (wide - 0.16, 0.25, 0.08), IRON, rot=(0, 0, m.r(-0.6, 0.6)), bevel=0.03, crooked=0.012)
            bolts(m, [(-half + 0.02 + (i + 0.5) * w, tall * h, -0.28) for i in range(n)], 0.08, OLD)
        y, r = tall * 0.68, min(half * 0.52, 1.15)
        if f == 0:  # an eye, painted with a wide brush
            lid = [(math.sin(math.radians(a)) * r * 0.98, y + math.cos(math.radians(a)) * r * 0.50, -0.215) for a in range(-90, 91, 18)]
            tube(m, lid, 0.055, "hero2", sides=4)
            tube(m, [(x, 2 * y - v, z) for x, v, z in lid], 0.055, "hero2", sides=4)
            tube(m, [(math.sin(math.radians(a)) * r * 0.27, y + math.cos(math.radians(a)) * r * 0.27, -0.215) for a in range(0, 361, 30)], 0.06, "hero2", sides=4)
        else:  # the other side: a patch of new boards
            m.box((0.5, y, -0.23), (1.5, 0.28, 0.06), "stone", rot=(0, 0, 9), bevel=0.02), m.box((0.4, y - tall * 0.09, -0.23), (1.3, 0.26, 0.06), "stone", rot=(0, 0, -5), bevel=0.02)
        m.pop()
    for s in (-1, 1):  # two chains hold it
        for k in range(5):
            y = tall + 0.10 + k * 0.26
            m.push((s * half * 0.62, y, 0), (0, 90 * (k % 2), 0))
            tube(m, [(math.sin(math.radians(a)) * 0.10, math.cos(math.radians(a)) * 0.17, 0) for a in range(0, 361, 60)], 0.035, "metal", sides=4)
            m.pop()
    m.split(1.8)
    m.occlude(reach=0.7, strength=0.45, rays=16)
    return m


def Gate_Door_2a(): return wood_door("Gate_Door_2a", 3, 4.0, 4.67, "eye")
def Gate_Door_2b(): return wood_door("Gate_Door_2b", 5, 4.0, 6.45, "eye")
def Gate_Door_3(): return wood_door("Gate_Door_3", 8, 5.4, 6.0, "eye")


def Stone_Door():
    """The stone in the throat of the cave: big blocks, and a closed eye that a hand has cut into them."""
    m = Model("Stone_Door", 4)
    wide, tall = 5.0, 5.0
    m.box((0, tall / 2, 0), (wide - 0.06, tall, 0.2), DARK, bevel=0, crooked=0)
    rows = [0.0, 1.35, 2.95, 4.1, 5.0]
    cuts = [(-2.5, -0.6, 1.1, 2.5), (-2.5, -1.5, 1.4, 2.5), (-2.5, -0.9, 0.7, 2.5), (-2.5, -1.2, 0.9, 2.5)]
    for f in (0, 180):
        m.push((0, 0, 0), (0, f, 0))
        for i in range(4):
            for a, b in zip(cuts[i], cuts[i][1:]):
                m.box(((a + b) / 2, (rows[i] + rows[i + 1]) / 2, -0.14), (b - a - 0.06, rows[i + 1] - rows[i] - 0.06, 0.26 + m.r(-0.05, 0.05)), mix("rock", "stone", 0.35), bevel=0.09, crooked=0.05, vary=0.08)
        lid = [(math.sin(math.radians(a)) * 1.15, 2.45 - math.cos(math.radians(a)) * 0.55, -0.31) for a in range(-90, 91, 18)]
        tube(m, lid, 0.07, "giant", sides=5)
        for a in (-55, -20, 20, 55):
            x, v = math.sin(math.radians(a)), math.cos(math.radians(a))
            tube(m, [(x * 1.12, 2.45 - v * 0.58, -0.31), (x * 1.38, 2.45 - v * 0.95, -0.31)], 0.055, "giant", sides=5)
        m.pop()
    m.split(1.8)
    m.occlude(reach=0.7, strength=0.45, rays=16)
    return m


def Wall_Lantern():
    """A lantern on an arm of wood beside a front door. The wall is at z = 0, it sticks out to -z. Its glass is a model of its own, because it is switched with the house."""
    m = Model("Wall_Lantern", 21)
    m.box((0, -0.05, -0.04), (0.20, 0.95, 0.10), "wood2", bevel=0.03, crooked=0.02)
    m.box((0, 0.30, -0.62), (0.12, 0.13, 1.20), "wood2", rot=(-4, 0, 0), bevel=0.03, crooked=0.02)
    m.log((0, -0.32, -0.08), (0, 0.24, -0.66), 0.05, "wood2", sides=5, bevel=0.01)
    tube(m, [(0, 0.27, -1.06), (0, 0.06, -1.06)], 0.02, IRON, sides=4)
    m.lathe((0, -0.10, -1.06), [(0.20, 0), (0.25, 0.04), (0.10, 0.17), (0.04, 0.20)], IRON, sides=8)
    m.lathe((0, -0.52, -1.06), [(0.13, 0), (0.17, 0.03), (0.17, 0.08), (0.12, 0.10)], IRON, sides=8)
    for k in range(4):
        a = math.radians(45 + 90 * k)
        m.log((math.cos(a) * 0.15, -0.46, -1.06 + math.sin(a) * 0.15), (math.cos(a) * 0.19, -0.08, -1.06 + math.sin(a) * 0.19), 0.018, IRON, sides=4, bevel=0)
    m.occlude(reach=0.4, strength=0.4, rays=16)
    return m


def Wall_Lantern_glass():
    m = Model("Wall_Lantern_glass", 22)
    m.lathe((0, -0.44, -1.06), [(0.12, 0), (0.15, 0.14), (0.165, 0.32), (0.10, 0.36)], "#ffb445", sides=8, vary=0, glow=1.0)
    return m


MODELS = [Gate_Door_2a, Gate_Door_2b, Gate_Door_3, Stone_Door, Wall_Lantern, Wall_Lantern_glass]
