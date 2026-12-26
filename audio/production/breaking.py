"""What gives way under you and in front of you (2026-12-26): a slab of a walkway cracks and drops, a rotten board breaks.
Run with Blender's python:  python.exe -I audio/production/breaking.py

Computed here from noise and a few sines: nobody else's recording is in it. Two takes of each, the game picks one.

  stone_crack   a dry crack in old stone when you step on a loose slab: the warning. Short, bright, with a small knock under it.
  stone_falls   the slab goes: a low rumble that sinks away, and grit after it.
  wood_breaks   a rotten board gives up: two or three cracks of wood and a flat thud when it lies on the ground.

The rule of the mix (see rain.py): what follows you steps between 160 and 900 Hz and the light warns around 500 Hz. The cracks
are warnings themselves, so they may be heard there, but they are short. The rumble lies below 160 Hz and the grit above 2 kHz.
"""
import wave, os
import numpy as np

SR = 44100
OUT = 'C:/Dev/rei-chapter-zero/game/Assets/_Rei/Audio/'


def band(a, low, high, steep=6):
    spec = np.fft.rfft(a); f = np.fft.rfftfreq(len(a), 1 / SR)
    keep = 1 / (1 + (low / np.maximum(f, 1)) ** steep) / (1 + (f / high) ** steep)
    return np.fft.irfft(spec * keep, len(a))


def burst(rng, n, at, long, low, high, loud):
    """One click of noise with a fast start and a dying tail, at this second."""
    m = int(long * SR); a = rng.standard_normal(m) * np.exp(-np.arange(m) / (m * 0.22))
    a = band(np.pad(a, (0, 512)), low, high); out = np.zeros(n); k = int(at * SR); a = a[:max(0, n - k)]
    out[k:k + len(a)] = a * loud / max(np.abs(a).max(), 1e-9)
    return out


def knock(n, at, hz, long, loud):
    t = np.arange(n) / SR - at; on = t >= 0
    return np.where(on, np.sin(2 * np.pi * hz * t) * np.exp(-np.maximum(t, 0) / long), 0) * loud


def stone_crack(seed):
    rng = np.random.default_rng(seed); n = int(0.5 * SR); a = np.zeros(n)
    a += burst(rng, n, 0.0, 0.03, 900, 7000, 1.0) + knock(n, 0.0, rng.uniform(170, 220), 0.03, 0.5)
    for i in range(rng.integers(2, 5)):      # it runs on through the stone
        a += burst(rng, n, rng.uniform(0.03, 0.2), rng.uniform(0.006, 0.02), 1800, 9000, rng.uniform(0.2, 0.55))
    return a


def stone_falls(seed):
    rng = np.random.default_rng(seed); n = int(1.4 * SR); t = np.arange(n) / SR
    rumble = band(rng.standard_normal(n), 35, 150) * np.exp(-t / 0.42) * np.minimum(1, t / 0.02)
    rumble *= 1 + 0.5 * np.sin(2 * np.pi * rng.uniform(9, 14) * t)      # it grinds
    a = rumble / np.abs(rumble).max() * 0.9 + burst(rng, n, 0.0, 0.04, 500, 5000, 0.7)
    for i in range(rng.integers(8, 13)):     # grit after it
        at = rng.uniform(0.05, 0.9); a += burst(rng, n, at, rng.uniform(0.005, 0.02), 2400, 9000, (1 - at) * rng.uniform(0.15, 0.4))
    return a


def wood_breaks(seed):
    rng = np.random.default_rng(seed); n = int(0.95 * SR); a = np.zeros(n)
    at = 0.0
    for i in range(rng.integers(2, 4)):      # the boards go one after the other
        a += burst(rng, n, at, rng.uniform(0.025, 0.05), 450, 3600, rng.uniform(0.6, 1.0)) + knock(n, at, rng.uniform(260, 420), 0.02, 0.35)
        at += rng.uniform(0.06, 0.14)
    land = at + rng.uniform(0.22, 0.3)       # and it lies flat
    a += knock(n, land, rng.uniform(85, 110), 0.07, 0.9) + burst(rng, n, land, 0.05, 200, 1800, 0.5)
    return a


for name, make in (('stone_crack', stone_crack), ('stone_falls', stone_falls), ('wood_breaks', wood_breaks)):
    for number in (1, 2):
        a = make({'stone_crack': 61, 'stone_falls': 71, 'wood_breaks': 81}[name] + number)
        n = len(a); a = a * np.minimum(1, (n - np.arange(n)) / (0.03 * SR)); a = a / np.abs(a).max() * 0.7
        path = OUT + '%s-%d.wav' % (name, number); w = wave.open(path, 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
        w.writeframes(np.round(a * 32767).astype('<i2').tobytes()); w.close()
        print(os.path.basename(path), '%.2f s' % (n / SR))
