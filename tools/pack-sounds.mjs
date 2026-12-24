// Puts the finished sounds into the game: node tools/pack-sounds.mjs <folder with the finished WAV files and runtime/>
//
// The browser gets AAC. Its encoder adds about 10 ms of silence in front of every file, so a file that simply starts
// again ticks at every round. That is why every loop gets 0.25 s of its own end in front and 0.25 s of its own beginning
// behind. The game (Scripts/Sound/Loop.cs) starts the next round early and fades across. Short loops are laid behind
// each other a few times first, so that this happens rarely.
// It also writes audio/cues.tsv: all numbers the game needs. tools/world/Sound.cs makes the SoundBank of it.
import fs from 'node:fs';
import path from 'node:path';

const from = process.argv[2], to = 'game/Assets/_Rei/Audio', SEAM = 0.25, LONG = 10;
if (!from) throw new Error('Which folder?');
const manifest = JSON.parse(fs.readFileSync(path.join(from, 'runtime/manifest.json'), 'utf8'));
const VARIES = /^(step_|grass_run|jump|land|breath|cave_drop|village_washing|village_shutter|key|scarf|bridge_creak)/; // only noises, never tones or warnings
const REPEATS = /^(light_search|light_seen|glide|wagon_roll|bus_engine)$/;
const WAITS = /^(bus_leave|bus_drive|tunnel|light_saved-\d)$/; // besides music and air: only in memory near the end
const FULL = { follower_step: 3 };                              // metres up to which it stays as loud as beside you

function read(file) {
  const b = fs.readFileSync(file);
  if (b.toString('latin1', 0, 4) !== 'RIFF') throw new Error(file + ' is no WAV');
  let at = 12, format, data;
  while (at + 8 <= b.length) {
    const name = b.toString('latin1', at, at + 4), size = b.readUInt32LE(at + 4);
    if (name === 'fmt ') format = { code: b.readUInt16LE(at + 8), channels: b.readUInt16LE(at + 10), rate: b.readUInt32LE(at + 12), bits: b.readUInt16LE(at + 22) };
    if (name === 'data') data = b.subarray(at + 8, at + 8 + size);
    at += 8 + size + (size & 1);
  }
  if (!format || !data || format.bits !== 16) throw new Error(file + ': only 16 bit');
  return { ...format, frame: format.channels * 2, data };
}

function write(file, s, data) {
  const head = Buffer.alloc(44);
  head.write('RIFF', 0); head.writeUInt32LE(36 + data.length, 4); head.write('WAVEfmt ', 8); head.writeUInt32LE(16, 16);
  head.writeUInt16LE(1, 20); head.writeUInt16LE(s.channels, 22); head.writeUInt32LE(s.rate, 24); head.writeUInt32LE(s.rate * s.frame, 28);
  head.writeUInt16LE(s.frame, 32); head.writeUInt16LE(16, 34); head.write('data', 36); head.writeUInt32LE(data.length, 40);
  fs.writeFileSync(file, Buffer.concat([head, data]));
}

const lines = [['file', 'cue', 'group', 'loops', 'inSpace', 'far', 'full', 'gainDb', 'seconds', 'varies', 'waits'].join('\t')];
let bytes = 0;
for (const e of manifest) {
  const s = read(path.join(from, 'audio-production', e.owner, 'out', e.file));
  let data = s.data, seconds = data.length / s.frame / s.rate;
  if (e.loop) {
    const times = REPEATS.test(e.name) ? Math.ceil(LONG / seconds) : 1, seam = Math.round(SEAM * s.rate) * s.frame;
    data = Buffer.concat([s.data.subarray(s.data.length - seam), ...Array(times).fill(s.data), s.data.subarray(0, seam)]);
    seconds *= times;
  }
  write(path.join(to, e.name + '.wav'), s, data);
  bytes += data.length;
  const cue = e.group === 'light_saved' ? e.name : e.group; // each of its notes has its own moment
  lines.push([e.name, cue, e.bus, e.loop ? 1 : 0, e.spatial === '3d' ? 1 : 0, e.max_distance_m ?? 0, FULL[cue] ?? 0, e.runtime_gain_db, seconds.toFixed(6),
    VARIES.test(e.name) ? 1 : 0, WAITS.test(e.name) || e.bus === 'music' || e.bus === 'ambience' ? 1 : 0].join('\t'));
}
fs.mkdirSync('audio', { recursive: true });
fs.writeFileSync('audio/cues.tsv', lines.join('\n') + '\n');
console.log(`${manifest.length} sounds, ${(bytes / 1e6).toFixed(1)} MB as WAV`);
