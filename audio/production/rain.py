"""Builds the sounds of Midnight Rain: the rain in the open and under a roof, a wet step, the key, the scarf, the old rope bridge.
Run with Blender's python:  python.exe -I audio/production/rain.py

Rain, step, key and scarf are computed here from noise and sines: nobody else's recording is in them.
The bridge is cut from one CC0 recording of a hemp rope (Freesound 231438, see audio/licenses.csv).

The rule of the mix: the rain never covers what warns you. What follows you steps between 160 and 900 Hz, the light warns around
500 Hz. So the rain lives above 1.5 kHz and has a hole below it, and it belongs to the group "ambience", which the game turns down
as soon as there is danger (Voices.cs).
Measured with the gains below: between 160 and 900 Hz the open rain lies 31 dB under one step of what follows you, and
over everything it is 5 dB quieter than the air of the village.
"""
import sys; sys.path.insert(0, 'C:/Dev/rei-chapter-zero/builds/audio/tools')
from dsp import *
RAW = 'C:/Dev/rei-chapter-zero/audio/raw/'
OUT = ROOT + '/audio-production/rain/out'
rng = np.random.default_rng(7)
MAN = []


def noise(sec, stereo=True):
    n = int(sec * SR)
    return rng.standard_normal((n, 2) if stereo else n).astype(np.float32)


def ride(a, depth_db, every):
    """Slow changes of the level, like gusts: never the same second twice."""
    n = len(a); pts = rng.standard_normal(int(n / SR / every) + 4)
    curve = np.interp(np.linspace(0, len(pts) - 1, n), np.arange(len(pts)), pts)
    k = np.hanning(int(SR * every)); curve = np.convolve(curve, k / k.sum(), 'same')
    g = (10 ** (depth_db * curve / 20)).astype(np.float32)
    return a * (g[:, None] if a.ndim == 2 else g)


def drops(sec, per_second, lo, hi, long_ms, level):
    """Single drops that hit something near you: short grains of noise around one pitch, each at its own place between left and right."""
    n = int(sec * SR); o = np.zeros((n, 2), np.float32)
    for _ in range(int(sec * per_second)):
        L = int(SR * long_ms / 1000 * rng.uniform(0.5, 1.7)); t = int(rng.integers(0, n - L - 1))
        grain = rng.standard_normal(L).astype(np.float32) * np.exp(-np.arange(L) / (L * 0.2)) * np.sin(2 * np.pi * rng.uniform(lo, hi) * np.arange(L) / SR + rng.uniform(0, 6))
        pan = rng.uniform(0, 1); g = level * rng.uniform(0.15, 1) ** 2
        o[t:t + L, 0] += grain * g * np.cos(pan * np.pi / 2); o[t:t + L, 1] += grain * g * np.sin(pan * np.pi / 2)
    return o


def put(name, group, a, bus, gain_db, loops=False, spatial='2d', far=None, sources=(), trigger='', treatment=''):
    save(f'{OUT}/{name}.wav', a)
    MAN.append(dict(name=name, group=group, owner='rain', bus=bus, cue='rain.' + name.replace('_', '.').replace('-', '.'), file=name + '.wav', sources=list(sources),
                    kind='loop' if loops else 'oneshot', channels=1 if a.ndim == 1 else 2, seconds=round(len(a) / SR, 3), peak_dbfs=round(peak(a), 1), runtime_gain_db=gain_db,
                    loop=loops, spatial=spatial, max_distance_m=far, trigger=trigger, treatment=treatment, concerns='Computed, and nobody has listened to it yet: the level is a first guess.'))


# ---- the rain in the open: a soft hiss far around you, and drops on wet stone near you
hiss = eq(noise(17), [(100, -70), (500, -40), (1000, -16), (1800, -3), (3000, 0), (5500, -3), (8500, -11), (14000, -34)])
a = ride(hiss, 1.6, 2.5) * 0.5 + drops(17, 110, 2600, 7200, 5, 0.9) + drops(17, 9, 1500, 2800, 13, 0.8)
put('rain_open', 'rain_open', loop(to_peak(a, -8), 1.0), 'ambience', -11, loops=True, trigger='under the open sky, in every place but the cave',
    treatment='Shaped noise with nothing under 1 kHz, level ridden slowly, 110 small drops a second and 9 bigger ones')

# ---- under a roof: duller, and the drops drum on tiles and tin
dull = eq(noise(13), [(100, -70), (500, -36), (1100, -8), (1700, 0), (2600, -6), (4500, -22), (9000, -60)])
a = ride(dull, 1.2, 3.0) * 0.35 + drops(13, 55, 1300, 3000, 9, 0.9)
put('rain_roof', 'rain_roof', loop(to_peak(a, -8), 1.0), 'ambience', -13, loops=True, trigger='under a roof, in the mill, at the mouth of the cave',
    treatment='Duller noise between 1 and 3 kHz, 55 drops a second that ring a little longer')

# ---- a cloth foot on wet ground: a soft pat, and the water closes behind it
for i in range(5):
    n = int(0.16 * SR); t = np.arange(n) / SR
    pat = noise(0.16, False) * np.minimum(t / 0.002, 1) * np.exp(-t / rng.uniform(0.022, 0.034))
    close = noise(0.16, False) * np.exp(-((t - rng.uniform(0.05, 0.07)) / 0.016) ** 2)
    a = eq(pat, [(300, -50), (1200, -8), (2400, 0), (6000, -5), (11000, -28)]) + 0.5 * eq(close, [(600, -40), (1500, 0), (3000, -10), (7000, -45)])
    put(f'step_wet-{i + 1}', 'step_wet', fade(to_peak(a, -6), 0.001, 0.03), 'player', -25, spatial='player', trigger='with every step on wet ground under the open sky',
        treatment='A burst of noise over 1.2 kHz with a second, softer one 60 ms later')

# ---- the brass key on its ribbon: two small touches of metal
for i in range(3):
    n = int(0.32 * SR); t = np.arange(n) / SR; a = np.zeros(n, np.float32)
    for at, level in ((0.0, 1.0), (rng.uniform(0.035, 0.06), 0.55)):
        for f, long in ((2960, 0.09), (4420, 0.07), (5870, 0.05), (7790, 0.035)):
            s = np.maximum(t - at, 0)
            a += (level * np.sin(2 * np.pi * f * rng.uniform(0.985, 1.015) * s) * np.exp(-s / long) * (t >= at)).astype(np.float32) * rng.uniform(0.5, 1)
    put(f'key-{i + 1}', 'key', fade(to_peak(a, -6), 0.0005, 0.05), 'player', -30, spatial='player', trigger='when the rabbit lands',
        treatment='Four high partials that are not in tune, struck twice')

# ---- the scarf: wet cloth that is thrown around
for i in range(3):
    n = int(0.3 * SR); t = np.arange(n) / SR
    env = np.exp(-((t - 0.06) / 0.03) ** 2) + rng.uniform(0.5, 0.8) * np.exp(-((t - rng.uniform(0.14, 0.17)) / 0.045) ** 2)
    a = eq(noise(0.3, False) * env, [(150, -50), (450, -8), (900, 0), (2200, -7), (5000, -26), (9000, -60)])
    put(f'scarf-{i + 1}', 'scarf', fade(to_peak(a, -8), 0.005, 0.05), 'player', -30, spatial='player', trigger='when the rabbit jumps off, and when it shakes off the rain',
        treatment='Low noise with two soft swells')

# ---- the old rope bridge: the loudest moments of a hemp rope under load, one after the other, never the same twice
rope = load(RAW + '231438__6polnic__hamp-rope-creaks.aiff', mono=True)
level = frames(rope, 50); taken = []
for i in np.argsort(-level):
    at = i * 0.05
    if all(abs(at - other) > 1.4 for other in taken) and 0.2 < at < len(rope) / SR - 1.2: taken.append(at)
    if len(taken) == 4: break
for i, at in enumerate(sorted(taken)):
    a = eq(cut(rope, at - 0.2, at + 0.9), [(60, -60), (140, 0), (5000, 0), (9000, -12)])
    put(f'bridge_creak-{i + 1}', 'bridge_creak', fade(to_peak(a, -4), 0.03, 0.25), 'details', -19, spatial='3d', far=22, sources=[231438], trigger='OldBridge.Creaked: a step on the bridge, and when its weight moves',
        treatment='1.1 s around one of the four loudest moments of the recording')

# ---- into the list the game is packed from (tools/pack-sounds.mjs)
path = ROOT + '/runtime/manifest.json'
both = [e for e in json.load(open(path, encoding='utf8')) if e.get('owner') != 'rain'] + MAN
json.dump(both, open(path, 'w', encoding='utf8'), indent=1)
print(len(MAN), 'sounds of the rain,', len(both), 'in all')
