// Level check for the valley. Run it from the repo root:   node tools/level-check/check.mjs
//
// What it does: it plays the routes of tools/level-check/level.mjs many times against the real rule of the game
// (a cone of light from the lamp, walls that block it, half a second in the light and you are caught)
// and says if the numbers are still fair. It cannot say if the game is fun. Only players can.
//
//   node tools/level-check/check.mjs           the full report, then PASS or FAIL lines. Exit code 1 if something fails
//   node tools/level-check/check.mjs --json    only the level as JSON, for Unity
//
// The times here are a little shorter than in docs/game-design.md. Those come from a second-by-second trace
// with small pauses at the start and at each prize.
import { HUT, BRIDGE, EXTRA_HOUSES } from './level.mjs';
import { HERO as H, LAMP, SPOT, COVERS, RUN1, ISLAND2, ISLAND3, LOOK, LIFTS, PRIZES } from './level.mjs';
if (process.argv.includes('--json')) {
  const round = o => Object.fromEntries(Object.entries(o).map(([k, v]) => [k, Math.round(v * 1000) / 1000]));
  console.log(JSON.stringify({ units: 'metres, x right, y up, z forward towards the giant', hero: round(H), lamp: LAMP, catchAfterSeconds: SPOT.grace, covers: COVERS, extraHouses: EXTRA_HOUSES, hut: HUT, prizes: PRIZES, warmAir: LIFTS, bridge: BRIDGE,
    hidingSpots: { run1: RUN1, run2Island: ISLAND2, run3Island: ISLAND3 }, look: LOOK }, null, 1));
  process.exit(0);
}
const f = (n, d = 2) => Number(n).toFixed(d);
// ---------- the light: eased moves between look points, a short hold at each
export function light(sec) { const L = LOOK[sec], n = L.pts.length, seg = []; let T = 0;
  for (let i = 0; i < n; i++) { const a = L.pts[i], b = L.pts[(i + 1) % n], mv = Math.max(0.45, Math.hypot(b[0] - a[0], b[1] - a[1], b[2] - a[2]) / L.move); seg.push({ a, b, t0: T, hold: a[3], mv }); T += a[3] + mv; }
  return { r: L.r, T, at(t) { t = ((t % T) + T) % T; let s = seg[0]; for (const q of seg) if (t >= q.t0) s = q; const u = t - s.t0 - s.hold; if (u <= 0) return s.a.slice(0, 3); const k = Math.min(1, u / s.mv), e = k * k * (3 - 2 * k); return [0, 1, 2].map(j => s.a[j] + (s.b[j] - s.a[j]) * e); } }; }
// ---------- is the hero hidden from the lamp?
function hidden(x, y, z) {
  for (const hh of [0.15, 0.5, 0.95]) {           // feet, middle, head
    const p = [x, y + hh, z], d = [LAMP.x - p[0], LAMP.y - p[1], LAMP.z - p[2]]; let hit = false;
    for (const c of COVERS) {
      const lo = [c.x - c.w / 2, c.roof ? c.y0 + c.h - 0.6 : c.y0, c.z - c.d / 2], hi = [c.x + c.w / 2, c.y0 + c.h, c.z + c.d / 2];
      let t0 = 0.001, t1 = 1, ok = true;
      for (let k = 0; k < 3; k++) { if (Math.abs(d[k]) < 1e-9) { if (p[k] < lo[k] || p[k] > hi[k]) { ok = false; break; } continue; }
        let a = (lo[k] - p[k]) / d[k], b = (hi[k] - p[k]) / d[k]; if (a > b) [a, b] = [b, a]; t0 = Math.max(t0, a); t1 = Math.min(t1, b); if (t0 > t1) { ok = false; break; } }
      if (ok) { hit = true; break; }
    }
    if (!hit) return false;
  }
  return true;
}
// the light is a real cone from the lamp through the look point: is the hero (middle of the body) inside it?
export function inCone(p, s, r) { const a = [LAMP.x, LAMP.y, LAMP.z], ax = [s[0] - a[0], s[1] - a[1], s[2] - a[2]], D = Math.hypot(...ax), q = [p[0] - a[0], p[1] + 0.5 - a[1], p[2] - a[2]], along = (q[0] * ax[0] + q[1] * ax[1] + q[2] * ax[2]) / D; if (along <= 0) return false; const off = Math.sqrt(Math.max(0, q[0] ** 2 + q[1] ** 2 + q[2] ** 2 - along ** 2)); return off / along < r / D; }
// walk around a box if the straight line goes through it
function path(a, b) {
  const pts = [a]; 
  for (const c of COVERS) { if (c.roof) continue; const m = 0.6, x0 = c.x - c.w / 2 - m, x1 = c.x + c.w / 2 + m, z0 = c.z - c.d / 2 - m, z1 = c.z + c.d / 2 + m;
    let cut = false; for (let i = 1; i < 40; i++) { const t = i / 40, x = a[0] + (b[0] - a[0]) * t, z = a[2] + (b[2] - a[2]) * t, y = a[1] + (b[1] - a[1]) * t; if (Math.abs(y - c.y0) < 2 && x > x0 && x < x1 && z > z0 && z < z1) cut = true; }
    if (cut) { const side = b[0] > c.x ? x1 : x0; pts.push([side, a[1], z0], [side, b[1], z1]); } }
  pts.push(b); return pts;
}
const length = p => p.slice(1).reduce((s, q, i) => s + Math.hypot(q[0] - p[i][0], q[1] - p[i][1], q[2] - p[i][2]), 0);
function along(p, s) { for (let i = 1; i < p.length; i++) { const l = Math.hypot(p[i][0] - p[i - 1][0], p[i][1] - p[i - 1][1], p[i][2] - p[i - 1][2]); if (s <= l) { const t = l ? s / l : 0; return p[i].map((v, k) => p[i - 1][k] + (v - p[i - 1][k]) * t); } s -= l; } return p[p.length - 1]; }
// does this crossing get caught if it starts at time t0? (the light counts up while it sees you, and down while it does not)
function cross(p, speed, L, t0, r = L.r) { const T = length(p) / speed + H.accel; let seen = 0, worst = 0;
  for (let t = 0; t <= T; t += 0.02) { const q = along(p, t * speed), s = L.at(t0 + t); const lit = inCone(q, s, r) && !hidden(...q);
    seen = lit ? seen + 0.02 : Math.max(0, seen - 0.04); worst = Math.max(worst, seen); if (seen >= SPOT.grace) return { caught: true, T, worst }; }
  return { caught: false, T, worst }; }
const RATES = [], WAITS = [];
function study(name, route, secs) {
  console.log(`\n${name}`);
  let run = 0, waitAvg = 0, pAll = 1, worstWait = 0;
  for (let i = 1; i < route.length; i++) { const L = light(secs[i - 1]), per = L.T; const p = path(route[i - 1].slice(0, 3), route[i].slice(0, 3)); const N = 240; let caught = 0; const ok = [];
    for (let k = 0; k < N; k++) { const c = cross(p, H.run, L, per * k / N); ok.push(!c.caught); if (c.caught) caught++; }
    let w = [], big = 0; for (let k = 0; k < N; k++) { let j = 0; while (!ok[(k + j) % N] && j < N) j++; w.push(j * per / N); } const avg = w.reduce((a, b) => a + b) / N; big = Math.max(...w);
    const hid = route[i][4] ? hidden(...route[i].slice(0, 3)) : null;
    console.log(`  [${secs[i - 1]} ${f(per, 1)} s] ${route[i - 1][4]} -> ${route[i][4] || 'prize'}: ${f(length(p), 1)} m, ${f(length(p) / H.run, 1)} s, caught without looking ${f(100 * caught / N, 0)}%, wait avg ${f(avg, 1)} s, longest ${f(big, 1)} s, hidden at the end: ${hid}`);
    RATES.push([name, caught / N]); run += length(p) / H.run + H.accel; waitAvg += avg; pAll *= 1 - caught / N; worstWait = Math.max(worstWait, big); WAITS.push(big); }
  console.log(`  running ${f(run, 1)} s + waiting ${f(waitAvg, 1)} s = ${f(run + waitAvg, 1)} s. A blind runner is caught at least once in ${f(100 * (1 - pAll), 0)}% of tries. Longest wait ${f(worstWait, 1)} s`);
  return run + waitAvg; }
console.log('jump: speed', f(H.v0), 'gravity up', f(H.gUp, 1), 'down', f(H.gDown, 1), 'air time', f(H.airTime), 'distance', f(H.jumpDist, 1), 'with dash', f(H.jumpDist + H.dashDist, 1));
console.log('glide: metres forward per metre down', f(H.glideFwd / H.glideFall, 1));
const t1 = study('RUN 1 village and hill', RUN1, ['A', 'A', 'B', 'B', 'B', 'B']);
// ---------- run 2: lifts and glide
function glide(from, to, name) { const d = Math.hypot(to[0] - from[0], to[2] - from[2]), y = from[1] - d / (H.glideFwd / H.glideFall); console.log(`  ${name}: ${f(d, 1)} m in ${f(d / H.glideFwd, 1)} s, arrives at height ${f(y, 1)} (needs ${to[1]}), spare ${f((y - to[1]) * H.glideFwd / H.glideFall, 0)} m`); return { t: d / H.glideFwd, y }; }
console.log('\nRUN 2 air route');
const [L1, L2] = LIFTS; let t = Math.hypot(L1.x, L1.z - 1.2) / H.run; console.log('  start -> lift 1', f(t, 1), 's'); t += L1.top / H.liftSpeed;
let g = glide([L1.x, L1.top, L1.z], [L2.x, 0, L2.z], 'lift 1 -> lift 2'); t += g.t + (L2.top - g.y) / H.liftSpeed;
const hillStop = glide([L2.x, L2.top, L2.z], [15, 12, 45.5], 'lift 2 -> hill top (safe stop)'); const direct = glide([L2.x, L2.top, L2.z], [-3, 1, 88.2], 'lift 2 -> island (direct)');
const fromHill = glide([15, 12, 45.5], [-3, 1, 88.2], 'hill top -> island');
console.log('  start to island, direct', f(t + direct.t, 1), 's; with a stop on the hill', f(t + hillStop.t + 1 + fromHill.t, 1), 's');
function airStudy(name, from, to, sec) { const L = light(sec), per = L.T, N = 240, d = Math.hypot(to[0] - from[0], to[2] - from[2]), T = d / H.glideFwd; const ok = [];
  for (let k = 0; k < N; k++) { let seen = 0, c = false; for (let s = 0; s <= T; s += 0.02) { const u = s / T, p = [from[0] + (to[0] - from[0]) * u, from[1] - H.glideFall * s, from[2] + (to[2] - from[2]) * u]; const lit = inCone(p, L.at(per * k / N + s), L.r); seen = lit ? seen + 0.02 : Math.max(0, seen - 0.04); if (seen >= SPOT.grace) { c = true; break; } } ok.push(!c); }
  RATES.push([name, ok.filter(v => !v).length / N]); let w = []; for (let k = 0; k < N; k++) { let j = 0; while (!ok[(k + j) % N] && j < N) j++; w.push(j * per / N); }
  console.log(`  ${name}: caught without looking ${f(100 * ok.filter(v => !v).length / N, 0)}%, wait avg ${f(w.reduce((a, b) => a + b) / N, 1)} s, longest ${f(Math.max(...w), 1)} s`); }
airStudy('hill top -> island in the air', [15, 12.5, 45.5], [-3, 1, 88.2], 'C');
airStudy('lift 2 -> island in the air', [6, 17, 27.5], [-3, 1, 88.2], 'C');
const t2i = study('RUN 2 island', ISLAND2, ['D', 'D']);
const climb2 = 14 / 1.4 * 0.95; const t2 = t + direct.t + t2i + climb2; console.log('  tower climb', f(climb2, 1), 's (10 ledges of 1.4 m)');
const t3i = study('RUN 3 island and bridge', ISLAND3, ['D', 'E', 'E']);
const bridge = 11.5 / H.run, climb3 = 10 / 1.4 * 0.95; const t3 = t + direct.t + t3i + bridge + climb3;
const ride = Math.hypot(LAMP.y, LAMP.z - 4) / 11; const t4 = 1.5 + ride;
console.log('\nTOTAL for a player who knows the way: run 1', f(t1, 0), 'run 2', f(t2, 0), 'run 3', f(t3, 0), 'run 4', f(t4, 0));
const rest = 8 + 3 * 4 + 20; const known = t1 + t2 + t3 + t4 + rest;
console.log('with title move, three resets and the ending', f(known, 0), 's =', f(known / 60, 1), 'min');
for (const k of [1.5, 2, 2.5]) { const s = (t1 + t2 + t3) * k + t4 + rest; console.log('  new player at', k, 'x:', Math.floor(s / 60) + ':' + String(Math.round(s % 60)).padStart(2, '0')); }

// ---------- MONTE CARLO: how many of the 8 lights are left at the end
const useful = RATES.filter(r => !r[0].startsWith('lift 2')); const air = RATES.find(r => r[0].startsWith('lift 2'))[1]; const list = useful.map(r => r[1]).concat([air]);
console.log('\ncrossings in one full game:', list.length, list.map(v => Math.round(v * 100)).join(' '));
let seed = 11; const rnd = () => (seed = (seed * 48271) % 2147483647) / 2147483647;
for (const [who, look] of [['never looks', 0], ['looks half of the time', 0.5], ['looks 8 times out of 10', 0.8]]) { const G = 40000, left = Array(9).fill(0); for (let g = 0; g < G; g++) { let c = 0; for (const p of list) { let same = 0; while (c < 8 && rnd() > look && rnd() < p) { c++; if (++same > 6) break; } } left[8 - c]++; }
  console.log(`  a player who ${who}: average lights left ${f(left.reduce((s, n, i) => s + n * i, 0) / G, 1)}, all 8 saved ${f(100 * left[8] / G, 0)}%, city lost ${f(100 * left[0] / G, 1)}%`); }

// ---------- PASS or FAIL
const bad = [], good = [];
const need = (ok, text) => (ok ? good : bad).push(text);
for (const [name, route] of [['run 1', RUN1], ['run 2 island', ISLAND2], ['run 3 island', ISLAND3]]) {
  for (const p of route) if (p[4]) need(hidden(p[0], p[1], p[2]), `${name}: the hiding place at ${p[4]} (${p[0]}, ${p[1]}, ${p[2]}) is dark`);
  for (let i = 1; i < route.length; i++) { const d = Math.hypot(route[i][0] - route[i - 1][0], route[i][1] - route[i - 1][1], route[i][2] - route[i - 1][2]); if (route[i][4]) need(d >= 8 && d <= 19, `${name}: ${route[i - 1][4]} to ${route[i][4]} is ${f(d, 1)} m (8 to 19 m)`); }
}
need(!hidden(HUT.x, 1, HUT.z), 'the empty hut of the first seconds stands in the light');
need(RATES[0][1] <= 0.05, `the first crossing is safe (caught ${f(100 * RATES[0][1], 0)}%, at most 5%)`);
for (const [name, rate] of RATES.slice(1)) need(rate >= 0.12 && rate <= 0.45, `${name}: a runner who never looks is caught in ${f(100 * rate, 0)}% (12 to 45%)`);
need(WAITS.every(w => w <= 3), `nobody waits longer than 3 s for a safe moment (longest ${f(Math.max(...WAITS), 1)} s)`);
need(direct.y - 1 >= 1 && fromHill.y - 1 >= 1, `both glides reach the island with at least 1 m of height to spare (${f(direct.y - 1, 1)} m and ${f(fromHill.y - 1, 1)} m)`);
need(H.jumpDist >= 4 && H.jumpDist <= 5, `a jump covers ${f(H.jumpDist, 1)} m (4 to 5 m)`);
{ const lit = 2 * BRIDGE.r, rest = Math.max(0, lit - H.dashDist) / H.run; need(rest < SPOT.grace && lit / H.run > SPOT.grace, `the bridge: a dash leaves ${f(rest, 2)} s in the light, a run ${f(lit / H.run, 2)} s (limit ${SPOT.grace} s)`); }
console.log('\nCHECKS'); for (const g of good) console.log('  PASS  ' + g); for (const b of bad) console.log('  FAIL  ' + b);
console.log(bad.length ? `\n${bad.length} check(s) failed. Change the numbers in level.mjs, not the limits.` : '\nAll checks passed.');
process.exitCode = bad.length ? 1 : 0;
