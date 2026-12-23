// Makes the simple sounds of the cube version, so the rules can be heard before the real sounds are made.
// Every sound is computed here: no recording, no other source, no license.   node tools/make-sounds.mjs
import { mkdirSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const out = join(dirname(fileURLToPath(import.meta.url)), "../game/Assets/_Rei/Audio");
const RATE = 32000, TAU = Math.PI * 2;

function save(name, seconds, wave, peak = 0.8) {
  const n = Math.round(seconds * RATE), data = new Float64Array(n);
  let top = 0;
  for (let i = 0; i < n; i++) { data[i] = wave(i / RATE, seconds); top = Math.max(top, Math.abs(data[i])); }
  const wav = Buffer.alloc(44 + n * 2);
  wav.write("RIFF", 0); wav.writeUInt32LE(36 + n * 2, 4); wav.write("WAVEfmt ", 8); wav.writeUInt32LE(16, 16);
  wav.writeUInt16LE(1, 20); wav.writeUInt16LE(1, 22); wav.writeUInt32LE(RATE, 24); wav.writeUInt32LE(RATE * 2, 28);
  wav.writeUInt16LE(2, 32); wav.writeUInt16LE(16, 34); wav.write("data", 36); wav.writeUInt32LE(n * 2, 40);
  for (let i = 0; i < n; i++) wav.writeInt16LE(Math.round(data[i] / top * peak * 32767), 44 + i * 2);
  mkdirSync(out, { recursive: true });
  writeFileSync(join(out, name + ".wav"), wav);
  console.log(name, seconds + " s", (wav.length / 1024).toFixed(0) + " KB");
}

const sin = (f, t) => Math.sin(TAU * f * t);
const fade = (t, length, start = 0.01, end = 0.05) => Math.min(1, t / start, (length - t) / end);
// The same noise in every run, softened, so nothing changes in Git without a reason.
function noise(seed, soft) { let s = seed, y = 0; return () => { s = (s * 1103515245 + 12345) & 0x7fffffff; y += (s / 0x3fffffff - 1 - y) * soft; return y; }; }
// Loops: every pitch fits a whole number of times into the length, so there is no click at the seam.
const fit = (f, length) => Math.round(f * length) / length;

{ // A deep, slowly beating hum: something big and awake
  const L = 4, a = fit(82, L), b = fit(82.5, L), c = fit(123, L), d = fit(246.5, L);
  save("light_search", L, t => sin(a, t) + 0.8 * sin(b, t) + 0.35 * sin(c, t) + 0.12 * sin(d, t) * (0.6 + 0.4 * sin(0.5, t)), 0.7);
}
{ // Two notes like a question: did I see something?
  const bell = (f, t) => t < 0 ? 0 : Math.exp(-t * 7) * Math.min(1, t / 0.008) * (sin(f, t) + 0.35 * sin(f * 2.01, t) + 0.12 * sin(f * 3.98, t));
  save("light_suspicious", 0.8, (t, l) => (bell(392, t) + bell(523.3, t - 0.13)) * fade(t, l, 0.002, 0.1), 0.7);
}
{ // It sees you: a tight, pressing tone. The game raises its pitch
  const L = 1, f = 220;
  save("light_seen", L, t => (sin(f, t) + 0.6 * sin(fit(f * 1.5, L), t) + 0.4 * sin(f * 2, t) + 0.25 * sin(f * 3, t)) * (0.72 + 0.28 * sin(12, t)), 0.7);
}
{ // It has lost you: the tone falls
  let phase = 0;
  save("light_lost", 1.1, (t, l) => { phase += (330 * Math.pow(0.45, t / l)) / RATE; return (Math.sin(TAU * phase) + 0.3 * Math.sin(TAU * phase * 2)) * Math.exp(-t * 2.4) * fade(t, l, 0.02, 0.2); }, 0.6);
}
{ // Caught: a dull blow
  let phase = 0; const n = noise(7, 0.12);
  save("caught", 0.7, (t, l) => { phase += (46 + 110 * Math.exp(-t * 22)) / RATE; return (Math.sin(TAU * phase) * Math.exp(-t * 6) + n() * 1.6 * Math.exp(-t * 18)) * fade(t, l, 0.002, 0.1); }, 0.9);
}
{ // A lamp dies: a small crackle, a ping, and the hum of the wire goes down
  let phase = 0; const n = noise(21, 0.7);
  save("house_dies", 0.9, (t, l) => { phase += (240 * Math.pow(0.3, t / l)) / RATE; const crackle = [0, 0.09, 0.17].reduce((s, a) => s + (t >= a ? Math.exp(-(t - a) * 90) : 0), 0); return (0.5 * Math.sin(TAU * phase) * Math.exp(-t * 3.2) + 0.5 * n() * crackle + 0.25 * sin(1975, t) * Math.exp(-t * 16)) * fade(t, l, 0.002, 0.15); }, 0.7);
}
{ // One step of the thing behind you: soft, heavy, without a click
  let phase = 0; const n = noise(33, 0.06);
  save("follower_step", 0.42, (t, l) => { phase += (38 + 60 * Math.exp(-t * 30)) / RATE; return (Math.sin(TAU * phase) * Math.exp(-t * 11) + n() * 2.2 * Math.exp(-t * 26)) * fade(t, l, 0.004, 0.1); }, 0.9);
}
{ // It stands because you look: a short breath that stops
  const n = noise(51, 0.25);
  save("follower_stands", 0.5, (t, l) => n() * Math.min(1, t / 0.12) * Math.exp(-Math.max(0, t - 0.12) * 11) * (0.7 + 0.3 * sin(31, t)) * fade(t, l, 0.02, 0.1), 0.5);
}
{ // The bus far below: it honks twice, friendly and a little out of tune
  save("bus_honk", 0.9, (t, l) => { const on = (t < 0.22) || (t > 0.32 && t < 0.72), u = t < 0.3 ? t : t - 0.32, d = t < 0.3 ? 0.22 : 0.4; return on ? (Math.sign(sin(311, t)) * 0.3 + Math.sign(sin(392, t)) * 0.3 + sin(156, t) * 0.4) * fade(u, d, 0.012, 0.07) : 0; }, 0.45);
}
{ // Its door: air goes out, then it falls shut
  const n = noise(71, 0.5), m = noise(72, 0.08);
  save("bus_door", 1.1, (t, l) => (t < 0.55 ? n() * 0.5 * fade(t, 0.55, 0.02, 0.2) : 0) + (t > 0.55 ? (m() * 2.4 + sin(74, t)) * Math.exp(-(t - 0.55) * 14) : 0), 0.8);
}
{ // The engine runs and waits. A loop, so everything in it fits a whole number of times into two seconds
  const n = noise(81, 0.03);
  save("bus_engine", 2, t => { const beat = 0.65 + 0.35 * sin(12, t); return (sin(37, t) * 0.6 + sin(74, t) * 0.35 + sin(111, t) * 0.15) * beat; }, 0.6);
}
{ // Somebody sits down behind you
  const n = noise(91, 0.12);
  save("guest_sits", 1.3, (t, l) => (n() * 1.6 * Math.exp(-t * 9) + sin(52, t) * Math.exp(-t * 5) + 0.16 * sin(49, t) * Math.exp(-t * 1.4)) * fade(t, l, 0.004, 0.4), 0.8);
}
{ // A heavy wooden door
  const n = noise(95, 0.07);
  save("gate_falls", 0.9, (t, l) => (n() * 2.6 * Math.exp(-t * 12) + sin(58, t) * Math.exp(-t * 8)) * fade(t, l, 0.002, 0.2), 0.9);
}
{ // The feather: four soft notes that go up
  save("feather", 1.6, (t, l) => [523, 659, 784, 1047].reduce((all, f, i) => { const u = t - i * 0.13; return u < 0 ? all : all + sin(f, u) * Math.exp(-u * 3.2) * 0.4; }, 0) * fade(t, l, 0.005, 0.3), 0.6);
}
{ // High grass that somebody walks through. A loop: the end is blended into the start
  const n = noise(101, 0.55), l = 1.6, raw = Array.from({ length: Math.ceil(l * 1.25 * RATE) }, () => n());
  const at = t => raw[Math.min(raw.length - 1, Math.floor(t * RATE))];
  save("grass_rustle", l, t => { const mix = Math.max(0, 1 - t / (l * 0.2)); return (at(t) * (1 - mix) + at(t + l) * mix) * (0.45 + 0.35 * Math.abs(Math.sin(Math.PI * t / 0.4))); }, 0.6);
}
