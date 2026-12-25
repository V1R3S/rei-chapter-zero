"""Small stones that go over an edge beside your foot: the narrow ways of the gorge (2026-12-26).
Run with Blender's python:  python.exe -I audio/production/gravel.py

Computed here from noise: nobody else's recording is in it. Three takes, each a little different, the game picks one.

The rule of the mix (see rain.py): what follows you steps between 160 and 900 Hz, the light warns around 500 Hz.
So the stones live above 2 kHz: a handful of short, dry clicks that get fewer and quieter, like grit running off a board.
"""
import wave, os
import numpy as np

SR = 44100
OUT = 'C:/Dev/rei-chapter-zero/game/Assets/_Rei/Audio/'


def band(a, low, high):
    """Keeps what lies between two frequencies, with soft edges."""
    spec = np.fft.rfft(a); f = np.fft.rfftfreq(len(a), 1 / SR)
    keep = 1 / (1 + (low / np.maximum(f, 1)) ** 6) / (1 + (f / high) ** 6)
    return np.fft.irfft(spec * keep, len(a))


def take(seed, seconds=0.75):
    rng = np.random.default_rng(seed); n = int(seconds * SR); out = np.zeros(n)
    stones = rng.integers(11, 17)
    for i in range(stones):
        # most of them fall at once, a few come late
        at = rng.random() ** 2.2 * (seconds - 0.12); long = rng.uniform(0.004, 0.022); m = int(long * SR)
        click = rng.standard_normal(m) * np.exp(-np.arange(m) / (m * rng.uniform(0.16, 0.3)))
        click = band(np.pad(click, (0, 256)), rng.uniform(2200, 3800), rng.uniform(6500, 11000))
        k = int(at * SR); loud = (1 - at / seconds) ** 1.6 * rng.uniform(0.35, 1.0)
        out[k:k + len(click)] += click[:n - k] * loud
    # the grit under them: a short dry hiss that dies at once
    hiss = band(rng.standard_normal(n), 3000, 9000) * np.exp(-np.arange(n) / (0.11 * SR)) * 0.12
    out += hiss
    out *= np.minimum(1, np.arange(n) / (0.002 * SR)) * np.minimum(1, (n - np.arange(n)) / (0.03 * SR))
    return out / np.abs(out).max() * 0.7


for number in (1, 2, 3):
    a = take(40 + number); path = OUT + 'gravel_edge-%d.wav' % number
    w = wave.open(path, 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
    w.writeframes(np.round(a * 32767).astype('<i2').tobytes()); w.close()
    print(os.path.basename(path), '%.2f s' % (len(a) / SR))
