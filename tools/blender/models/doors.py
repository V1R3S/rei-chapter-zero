"""The doors of the gates between the places. (0, 0, 0) is the middle of the foot. The sizes are the same as in MakeGates() in tools/world/Rules.cs."""
import math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Model, mix
from road import tube, bolts, IRON, OLD, DARK

VIEWS = {}


def wood_door(name, seed, wide, tall, sign):
    """Two wings of boards under a round row of iron. From one side you see the bus, from the other an open eye: somebody warns you."""
    m = Model(name, seed)
    half = wide / 2
    m.box((0, tall / 2, 0), (wide - 0.04, tall, 0.12), DARK, bevel=0, crooked=0)
    for f in (0, 180):
        m.push((0, 0, 0), (0, f, 0))
        for s in (-1, 1):
            m.planks(0.03 if s > 0 else -half + 0.03, half - 0.03 if s > 0 else -0.03, 0.05, tall - 0.02, -0.11, "wood2" if (s > 0) == (f == 0) else mix("wood2", "wood", 0.35), 4 if wide < 4.5 else 5, thick=0.14)
            for h in (0.13, 0.86):
                m.box((s * half / 2, tall * h, -0.20), (half - 0.12, 0.26, 0.08), IRON, bevel=0.03, crooked=0.012)
                bolts(m, [(s * (0.25 + (half - 0.5) / 3 * i), tall * h, -0.25) for i in range(4)], 0.09, OLD)
            tube(m, [(s * 0.34 + math.sin(math.radians(a)) * 0.17, 1.42 + math.cos(math.radians(a)) * 0.17, -0.27) for a in range(0, 361, 45)], 0.03, "metal", sides=4)
            m.box((s * 0.34, 1.64, -0.24), (0.13, 0.15, 0.08), OLD, bevel=0.02)
        y, r = tall * 0.56, min(half * 0.62, 1.35)
        if f == 0:  # an eye, painted with a wide brush
            lid = [(math.sin(math.radians(a)) * r * 0.98, y + math.cos(math.radians(a)) * r * 0.50 * (1 if abs(a) < 90 else 1), -0.19) for a in range(-90, 91, 18)]
            tube(m, lid, 0.055, "hero2", sides=4)
            tube(m, [(x, 2 * y - v, z) for x, v, z in lid], 0.055, "hero2", sides=4)
            tube(m, [(math.sin(math.radians(a)) * r * 0.27, y + math.cos(math.radians(a)) * r * 0.27, -0.19) for a in range(0, 361, 30)], 0.06, "hero2", sides=4)
            for a in (-50, -17, 17, 50):
                x, v = math.sin(math.radians(a)), math.cos(math.radians(a))
                tube(m, [(x * r * 0.86, y + v * r * 0.62, -0.19), (x * r * 1.05, y + v * r * 0.92, -0.19)], 0.045, "hero2", sides=4)
        else:  # the other side: braces, and a patch of new boards
            for s in (-1, 1):
                m.box((s * half / 2, tall * 0.5, -0.17), (0.24, math.hypot(half * 0.8, tall * 0.66), 0.07), "wood", rot=(0, 0, -s * math.degrees(math.atan2(half * 0.8, tall * 0.66))), bevel=0.03)
            m.box((0.5, tall * 0.5, -0.22), (1.5, 0.28, 0.06), "stone", rot=(0, 0, 9), bevel=0.02), m.box((0.4, tall * 0.42, -0.22), (1.3, 0.26, 0.06), "stone", rot=(0, 0, -5), bevel=0.02)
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


MODELS = [Gate_Door_2a, Gate_Door_2b, Gate_Door_3, Stone_Door]
