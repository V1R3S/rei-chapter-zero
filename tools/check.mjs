// Proves that the project still works. Any person or AI tool can run it from any folder.
//   node tools/check.mjs         the repo: files, asset log, private data (seconds)
//   node tools/check.mjs game    + the open Unity Editor: compile, play, errors, one picture (under a minute)
//   node tools/check.mjs web     + a real web build into builds/web, with its size (about 3 minutes)
// It ends with "All checks passed." or a list of problems and exit code 1.
import { execFileSync, spawnSync } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const root = dirname(dirname(fileURLToPath(import.meta.url)));
const game = join(root, "game");
const mode = process.argv[2] ?? "repo";
const problems = [], warnings = [];
const problem = text => problems.push(text);
const ok = text => console.log("  ok    " + text);
const wait = ms => new Promise(done => setTimeout(done, ms));
const git = (...args) => execFileSync("git", ["-c", "core.quotepath=off", ...args], { cwd: root, encoding: "utf8", maxBuffer: 1e8 });
const read = file => readFileSync(join(root, file), "utf8");

/* ---------- the repo ---------- */

function checkRepo() {
  console.log("Repo");
  const before = problems.length;
  // Everything Git has or would add, without files that were deleted.
  const files = [...new Set(git("ls-files", "-co", "--exclude-standard").split("\n"))].filter(f => f && existsSync(join(root, f)));

  // Files that must never reach the public repo
  const banned = /^(builds|game\/(Library|Temp|Logs|Data|UserSettings))\/|^game\/Assets\/_Recovery|^art\/references\/(?!README\.md$)|(^|\/)\.env|\.(pem|keystore)$/i;
  files.filter(f => banned.test(f)).forEach(f => problem(`${f} must not be in Git`));
  files.filter(f => statSync(join(root, f)).size > 50e6).forEach(f => problem(`${f} is over 50 MB`));

  // Private data in text files: a home folder path, a personal email address, a key
  const isText = /\.(md|csv|json|m?js|css|html|cs|ya?ml|txt|uxml|uss|py)$/i;
  const secrets = [[/[A-Z]:[\\/]+Users[\\/]+\w/i, "a home folder path"], [/[\w.+-]+@(gmail|outlook|hotmail|yahoo|icloud)\.\w+/i, "a personal email address"],
    [/\b(sk-[\w-]{20,}|gh[pousr]_\w{20,}|AKIA[A-Z0-9]{16}|AIza[\w-]{30,})/, "something that looks like a key"]];
  for (const f of files.filter(f => isText.test(f))) {
    const text = read(f);
    for (const [pattern, name] of secrets) if (pattern.test(text)) problem(`${f} contains ${name}`);
  }

  // Unity: every file and folder needs its .meta partner, or references break on the next computer
  const visible = files.filter(f => f.startsWith("game/Assets/") && !f.split("/").some(part => part.startsWith(".") || part.endsWith("~")));
  const all = new Set(files), folders = new Set();
  for (const f of visible) for (let d = dirname(f); d !== "game/Assets"; d = dirname(d)) folders.add(d);
  for (const f of [...visible.filter(f => !f.endsWith(".meta")), ...folders]) if (!all.has(f + ".meta")) problem(`${f} has no .meta file (let Unity import it first)`);
  for (const f of visible.filter(f => f.endsWith(".meta"))) if (!existsSync(join(root, f.slice(0, -5)))) problem(`${f} belongs to a file that is gone`);

  // Every picture, model and sound needs a line in the asset log
  const log = read("docs/asset-log.csv").split(/\r?\n/).map(line => line.split(",")[0]).filter(Boolean);
  const isAsset = /\.(png|jpe?g|webp|tga|psd|exr|hdr|fbx|obj|glb|gltf|blend|wav|mp3|ogg|flac|ttf|otf)$/i;
  files.filter(f => /^(art|audio|game\/Assets\/_Rei)\//.test(f) && isAsset.test(f))
    .filter(f => !log.some(entry => entry === f || (entry.endsWith("/") && f.startsWith(entry))))
    .forEach(f => problem(`${f} has no line in docs/asset-log.csv`));

  // A Tripo model in the game needs its proof in the same commit: the jam asks for it, and a missing declaration can cost the entry
  const tripo = files.filter(f => /^game\/Assets\/_Rei\/Art\/Models\/Tripo_[^/]+\.fbx$/.test(f));
  if (tripo.length) {
    const rows = read("docs/asset-log.csv").split(/\r?\n/);
    for (const f of tripo) if (!rows.some(row => row.startsWith(f + ",") && row.includes("tripo3d.ai"))) problem(`${f} has no line of its own in docs/asset-log.csv with its Tripo Studio link`);
    if (/tripoModels\s*=\s*\{\s*\}/i.test(read("game/Assets/_Rei/Scripts/UI/Texts.cs"))) problem(`${tripo.length} Tripo model(s) in the game, but Texts.TripoModels is empty: the credits do not name them`);
    for (const doc of ["submission/declaration.md", "README.md", "site/index.html", "submission/itch-page.md"])
      if (/no (Tripo )?model (made with Tripo 3D )?is in the game|Tripo[^\n|]*\|\s*Nothing yet|Tripo 3D: none yet/i.test(read(doc))) problem(`${doc} still says that no Tripo model is in the game`);
  }

  // The rules load in every session, so they stay short, and what they point to must exist
  const rules = ["AGENTS.md", "CLAUDE.md", ...files.filter(f => /^\.claude\/.*\.md$/.test(f))];
  const lines = read("AGENTS.md").split("\n").length + read("CLAUDE.md").split("\n").length;
  if (lines > 130) problem(`AGENTS.md and CLAUDE.md have ${lines} lines together. Keep them under 130`);
  if (!/^@AGENTS\.md\s*$/m.test(read("CLAUDE.md"))) problem("CLAUDE.md does not import AGENTS.md, so Claude Code misses the shared rules");
  const notAlways = ["art/concept/key-image.png", "game/Assets/_Recovery"]; // made at gate 3, and only after a crash
  for (const f of rules) for (const [, path] of read(f).matchAll(/`((?:docs|art|audio|site|tools|submission|prompts|media|\.claude|game\/Assets)\/[\w./-]*)`/g))
    if (!notAlways.includes(path) && !existsSync(join(root, path))) problem(`${f} points to ${path}, which does not exist`);

  if (problems.length === before) ok(`${files.length} files: no private data, .meta files paired, assets logged, rules ${lines} lines`);
  const todo = files.filter(f => isText.test(f) && !/^(tools|\.claude|submission)\/|^docs\/(decisions|handoff)/.test(f)).reduce((n, f) => n + read(f).split("TODO-FILL").length - 1, 0);
  console.log(`  info  ${todo} TODO-FILL marks left (must be 0 before submission)`);
}

/* ---------- Unity ---------- */

// Runs one Unity CLI command in the open Editor and returns its answer as an object.
function unity(...args) {
  const run = spawnSync("unity", ["--json", "command", ...args], { cwd: game, encoding: "utf8", timeout: 60000 });
  if (run.error) throw new Error(run.error.code === "ENOENT" ? "The Unity CLI is not installed or not on the PATH" : `unity ${args.join(" ")}: ${run.error.message}`);
  if (run.status === 0 && !run.stdout.trim()) return {}; // some commands succeed without a word
  let answer;
  try { answer = JSON.parse(run.stdout); } catch { throw new Error(`unity ${args.join(" ")}: ${(run.stdout + run.stderr).trim().slice(0, 300)}`); }
  if (answer?.success === false) throw new Error(answer.errors?.[0]?.code === "EDITOR_NOT_RUNNING"
    ? "Unity is not open. Run: unity open game" : answer.errors?.map(e => e.message).join(" ") || `unity ${args.join(" ")} failed`);
  return answer;
}
const settings = () => git("status", "--porcelain", "--", "game/ProjectSettings", "game/Packages") + git("diff", "--", "game/ProjectSettings", "game/Packages");

// Waits until Unity has nothing left to import or compile. While it reloads the code it cannot answer.
async function ready(seconds = 90) {
  for (let i = 0; i < seconds; i++) {
    let s = null;
    try { s = unity("editor", "status"); } catch (error) { if (i === 0) throw error; }
    if (s && !s.compiling && !s.domainReloadInProgress && ["ready", "playing", "paused"].includes(s.status)) return s;
    await wait(1000);
  }
  throw new Error("Unity was still busy after " + seconds + " seconds");
}

async function checkGame() {
  console.log("Game in the Editor");
  const before = problems.length, start = await ready();
  if (start.playMode !== "stopped") throw new Error("The game is already playing in Unity. Stop it first, so nobody loses a running test");
  const cursor = unity("console", "status");
  const oldSettings = settings();

  // Compile first. Unity remembers a request to play while the code is broken and starts by itself later.
  unity("asset", "refresh");
  await wait(1000);
  await ready();
  if (unity("console", "status").groundTruth.compilationFailed) problem("The scripts do not compile");
  else {
    try {
      unity("editor.playmode", "start");
      let state, first = null, moved = false;
      for (let i = 0; i < 45; i++) {
        await wait(1000);
        state = await ready();
        if (state.playMode !== "playing") continue;
        first ??= { frame: state.frameCount, second: i };
        moved = state.frameCount > first.frame;
        if (moved && i - first.second >= 5) break; // about five seconds of play
      }
      if (state.playMode !== "playing") problem("The game did not start in the Editor");
      else if (!moved) problem("The game started, but it stands still");
      else {
        mkdirSync(join(root, "builds/check"), { recursive: true });
        const picture = join(root, "builds/check/play.png");
        rmSync(picture, { force: true });
        unity("capture", "game_view", "--output-path", picture);
        if (existsSync(picture)) {
          ok("plays, picture in builds/check/play.png (open it, a script cannot judge it)");
          // A shader that does not compile paints the world in Unity's pink error color. Once a whole set of pictures was taken like that.
          const pink = unity("script", "eval", `var t = new UnityEngine.Texture2D(2, 2); UnityEngine.ImageConversion.LoadImage(t, System.IO.File.ReadAllBytes(@"${picture.replaceAll("\\", "/")}")); var p = t.GetPixels32(); int n = 0; for (int i = 0; i < p.Length; i += 5) if (p[i].r > 225 && p[i].g < 70 && p[i].b > 225) n++; UnityEngine.Object.DestroyImmediate(t); return n * 5f / p.Length;`);
          if (typeof pink !== "number") problem("The picture could not be tested for the pink error color");
          else if (pink > 0.02) problem(`${Math.round(pink * 100)}% of the picture is pink: a shader is broken`);
          else ok("no pink error color in the picture");
        } else problem("No picture of the game could be taken");
      }
    } finally {
      try { unity("editor.playmode", "stop"); } catch (error) { problem("Play mode could not be stopped: " + error.message); }
    }
    await ready();
  }

  const news = unity("console", "get", "--level", "warn", "--tail", "50", "--since", String(cursor.cursor), "--since-session", cursor.session);
  for (const e of news.entries) {
    const text = String(e.message ?? e.text ?? JSON.stringify(e)).split("\n")[0].slice(0, 200);
    /warn/i.test(e.level ?? e.type ?? "") ? warnings.push(text) : problem("Console: " + text);
  }
  if (settings() !== oldSettings) problem("Playing changed a file in game/ProjectSettings or game/Packages. Look at git diff");
  if (problems.length === before) ok(`no console errors, ${warnings.length} warnings`);
}

async function checkWeb() {
  console.log("Web build (about 3 minutes)");
  const before = problems.length, oldSettings = settings();
  const out = join(root, "builds/web");
  // Once a build passed that held only an old test scene.
  const scenes = [...readFileSync(join(root, "game/ProjectSettings/EditorBuildSettings.asset"), "utf8").matchAll(/enabled: (\d)\s+path: (.+)/g)].filter(m => m[1] === "1").map(m => m[2].trim());
  if (scenes[0] !== "Assets/_Rei/Scenes/Game.unity") return problem(`The web build would start with ${scenes[0] ?? "no scene"} instead of Game.unity. Fix the scene list in Unity's build profile`);
  // The options must be a JSON list. Without them the build takes over the Editor's development settings.
  const { buildId } = unity("build", "run", "--target", "WebGL", "--output-path", out, "--options", '["DetailedBuildReport"]', "--confirm", "true");
  if (!buildId) throw new Error("Unity did not accept the build");
  let s, started = false;
  for (let i = 0; i < 180; i++) {
    await wait(5000);
    // Unity cannot always answer while it builds, so one missing answer is not a failure.
    try { s = unity("build", "status", "--id", buildId); } catch { continue; }
    if (s.status === "building") started = true;
    if (["completed", "refused", "superseded"].includes(s.status)) break;
    if (!started && i > 11 && ["idle", "queued"].includes(s.status)) throw new Error("The build never started. Read the Unity console");
  }
  if (s?.status !== "completed" || s.failed || s.result !== "Succeeded")
    return problem(`The web build failed: ${s?.status ?? "no answer"} ${s?.result ?? ""} ${(s?.errors ?? []).map(e => e.message ?? e).join(" | ").slice(0, 400)}`);

  const size = dir => readdirSync(dir, { withFileTypes: true }).reduce((n, e) => n + (e.isDirectory() ? size(join(dir, e.name)) : statSync(join(dir, e.name)).size), 0);
  const mb = size(out) / 1e6;
  if (mb > 100) problem(`The build is ${mb.toFixed(1)} MB. The jam allows 100 MB`);
  else if (mb > 95) warnings.push(`The build is ${mb.toFixed(1)} MB. Our own limit is 95 MB zipped (AGENTS.md); this is the size before zipping`);
  if (settings() !== oldSettings) problem("Building changed a file in game/ProjectSettings or game/Packages. Look at git diff");
  if (problems.length === before) ok(`built in ${Math.round(s.buildTimeMs / 1000)} seconds, ${mb.toFixed(1)} MB`);
  console.log("  next  node tools/serve-web-build.mjs, then play it at http://localhost:8123");
}

/* ---------- run ---------- */

if (!["repo", "game", "web"].includes(mode)) {
  console.log("Use: node tools/check.mjs [repo | game | web]");
  process.exit(1);
}
try {
  if (mode !== "repo") await checkGame(); // first, because Unity makes missing .meta files while it imports
  checkRepo();
  if (mode === "web" && !problems.length) await checkWeb();
} catch (error) {
  problem(error.message);
}
warnings.forEach(w => console.log("  warn  " + w));
problems.forEach(p => console.log("  FAIL  " + p));
console.log(problems.length ? `\n${problems.length} problem${problems.length > 1 ? "s" : ""}.` : "\nAll checks passed.");
process.exit(problems.length ? 1 : 0);
