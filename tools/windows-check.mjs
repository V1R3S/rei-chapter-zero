// Looks at the Windows download build: starts it, lets it photograph and time itself in every place, and reads its log.
//   node tools/windows-check.mjs          needs builds/windows/DontLookAway.exe
//   node tools/windows-check.mjs build    builds it first in the open Unity Editor (about 2 minutes; the Editor switches to Windows)
// The pictures land in builds/check/windows-*.png. The game opens a window for about a minute and a half: do not click into it.
// The speed is measured without the limit of the screen, so it says what the machine can do, not what a player sees.
import { spawn, spawnSync } from "node:child_process";
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const exe = join(root, "builds/windows/DontLookAway.exe"), out = join(root, "builds/check/windows");
const wait = ms => new Promise(done => setTimeout(done, ms));
let failed = false;

function unity(...args) {
  const run = spawnSync("unity", ["--json", "command", ...args], { cwd: join(root, "game"), encoding: "utf8", timeout: 90000 });
  try { return JSON.parse(run.stdout); } catch { return { why: (run.error?.message ?? "") + (run.stdout ?? "") + (run.stderr ?? "") }; }
}

if (process.argv[2] === "build") {
  const asked = unity("build", "run", "--target", "StandaloneWindows64", "--output-path", exe.replaceAll("\\", "/"), "--options", '["DetailedBuildReport"]', "--confirm", "true"), buildId = asked.buildId;
  if (!buildId) { console.log("FAIL  Unity did not accept the build. Is the Editor open and not playing? " + (asked.why ?? JSON.stringify(asked)).slice(0, 300)); process.exit(1); }
  let s;
  for (let i = 0; i < 240; i++) {
    await wait(5000);
    const now = unity("build", "status", "--id", buildId); if (now.status) s = now; // Unity cannot always answer while it builds
    if (["completed", "refused", "superseded"].includes(s?.status)) break;
  }
  if (s?.status !== "completed" || s.failed || s.result !== "Succeeded") { console.log(`FAIL  the Windows build failed: ${s?.status ?? "no answer"} ${s?.result ?? ""} ${(s?.errors ?? []).map(e => e.message ?? e).join(" | ").slice(0, 400)}`); process.exit(1); }
  console.log(`  ok    built in ${Math.round(s.buildTimeMs / 1000)} seconds`);
}
if (!existsSync(exe)) { console.log("FAIL  no builds/windows/DontLookAway.exe. Run: node tools/windows-check.mjs build"); process.exit(1); }

// What a player downloads: everything but the folder Unity asks us not to ship.
const size = dir => readdirSync(dir, { withFileTypes: true }).reduce((n, e) => n + (e.name.includes("DontShipIt") ? 0 : e.isDirectory() ? size(join(dir, e.name)) : statSync(join(dir, e.name)).size), 0);
console.log(`  info  the download is ${(size(dirname(exe)) / 1e6).toFixed(1)} MB before zipping`);

rmSync(out, { recursive: true, force: true }); mkdirSync(out, { recursive: true });
const log = join(out, "player.log");
const game = spawn(exe, ["-screen-fullscreen", "0", "-screen-width", "1920", "-screen-height", "1080", "-logFile", log, "-rei-check", out], { stdio: "ignore" });
const ended = new Promise(done => game.on("exit", done));
const inTime = await Promise.race([ended.then(() => true), wait(200000).then(() => false)]);
if (!inTime) { game.kill(); failed = true; console.log("FAIL  the game did not finish its round in 200 seconds"); }

const result = join(out, "result.txt");
if (existsSync(result)) {
  const text = readFileSync(result, "utf8").trim(); console.log(text.split("\n").map(line => "  " + line.trim()).join("\n"));
  // A shader that failed in the build paints the world pink. The game counts it in its own pictures.
  const pink = Math.max(0, ...[...text.matchAll(/pink ([\d.]+)%/g)].map(m => +m[1]));
  if (pink > 2) { failed = true; console.log(`FAIL  ${pink}% of a picture is pink: a shader is broken in the build`); }
}
else { failed = true; console.log("FAIL  the game wrote no result. Is this build older than BuildCheck.cs?"); }
for (const picture of readdirSync(out).filter(f => f.endsWith(".png"))) copyFileSync(join(out, picture), join(root, "builds/check", "windows-" + picture));
console.log(`  info  ${readdirSync(out).filter(f => f.endsWith(".png")).length} pictures: builds/check/windows-*.png (open them, a script cannot judge them)`);

if (existsSync(log)) {
  const bad = readFileSync(log, "utf8").split(/\r?\n/).filter(line => /exception|^error|shader error|NullReference|is missing|failed/i.test(line) && !/CrashHandler|d3d12: failed to query info queue/i.test(line));
  if (bad.length) { failed = true; console.log(`FAIL  ${bad.length} lines in the log look like errors:\n  ${[...new Set(bad)].slice(0, 8).map(l => l.slice(0, 220)).join("\n  ")}`); }
  else console.log("  ok    no errors in the log of the game");
} else { failed = true; console.log("FAIL  the game wrote no log"); }
console.log(failed ? "\nThe Windows build has problems." : "\nThe Windows build runs.");
process.exit(failed ? 1 : 0);
