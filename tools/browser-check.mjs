// Opens the web build in its own browser window with an empty profile, plays a few seconds and says how fast it runs.
//   node tools/browser-check.mjs            needs a web build in builds/web
//   REI_PROFILE=1 node tools/browser-check.mjs   also says where the processor time goes
// The pictures land in builds/check/browser-*.png. It uses the real graphics card, unlike most test browsers.
import { spawn } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const root = join(dirname(fileURLToPath(import.meta.url)), "..");
const url = process.env.REI_URL ?? "http://localhost:8129";
const browser = ["C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe", "C:/Program Files/Google/Chrome/Application/chrome.exe", "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome", "/usr/bin/google-chrome"].find(existsSync);
if (!browser) { console.error("No Edge or Chrome found"); process.exit(1); }
const wait = ms => new Promise(done => setTimeout(done, ms));

const server = process.env.REI_URL ? null : spawn(process.execPath, [join(root, "tools/serve-web-build.mjs"), join(root, "builds/web"), "8129"], { stdio: "ignore" });
const profile = mkdtempSync(join(tmpdir(), "rei-browser-"));
const app = spawn(browser, ["--headless=new", `--user-data-dir=${profile}`, "--remote-debugging-port=0", "--window-size=1920,1080", "--no-first-run", "--mute-audio", "--autoplay-policy=no-user-gesture-required", "about:blank"], { stdio: "ignore" });
let failed = false;
try {
  const portFile = join(profile, "DevToolsActivePort");
  for (let i = 0; i < 60 && !existsSync(portFile); i++) await wait(250);
  const port = readFileSync(portFile, "utf8").split("\n")[0];
  const page = (await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(t => t.type === "page");
  const socket = new WebSocket(page.webSocketDebuggerUrl);
  await new Promise(done => socket.addEventListener("open", done, { once: true }));
  let id = 0; const open = new Map(); const problems = []; const dialogs = [];
  socket.addEventListener("message", ({ data }) => {
    const m = JSON.parse(data);
    if (m.id) { open.get(m.id)?.(m.result ?? m.error); open.delete(m.id); return; }
    if (m.method === "Runtime.exceptionThrown") problems.push(m.params.exceptionDetails.exception?.description ?? m.params.exceptionDetails.text);
    if (m.method === "Runtime.consoleAPICalled" && m.params.type === "error") problems.push(m.params.args.map(a => a.value ?? a.description).join(" "));
    if (m.method === "Page.javascriptDialogOpening") { dialogs.push(m.params.message); send("Page.handleJavaScriptDialog", { accept: true }); }
  });
  const send = (method, params = {}) => new Promise(done => { open.set(++id, done); socket.send(JSON.stringify({ id, method, params })); });
  const run = async expression => (await send("Runtime.evaluate", { expression, awaitPromise: true, returnByValue: true, userGesture: true })).result?.value;
  const shot = async name => { mkdirSync(join(root, "builds/check"), { recursive: true }); writeFileSync(join(root, `builds/check/browser-${name}.png`), Buffer.from((await send("Page.captureScreenshot", { format: "png" })).data, "base64")); };
  const key = (type, code, letter) => send("Input.dispatchKeyEvent", { type, code, key: letter, windowsVirtualKeyCode: letter === " " ? 32 : letter.toUpperCase().charCodeAt(0) });
  const click = async () => { for (const type of ["mousePressed", "mouseReleased"]) await send("Input.dispatchMouseEvent", { type, x: 900, y: 500, button: "left", clickCount: 1 }); };
  // "work" is what one picture costs the processor, in milliseconds. It hardly changes when other programs are busy, "pictures" does.
  const speed = async seconds => { await run("window.__work = [], 1"); const r = await speedOld(seconds); const w = await run("(() => { const a = window.__work.filter(x => x > 0.3).sort((p, q) => p - q); return { half: a[a.length >> 1], p95: a[Math.floor(a.length * 0.95)], n: a.length }; })()"); return { pictures: r, work: w }; };
  const speedOld = seconds => run(`new Promise(done => { const all = []; let last = performance.now(), first = last; const step = t => { all.push(t - last); last = t; if (t - first < ${seconds * 1000}) requestAnimationFrame(step); else { all.sort((a, b) => a - b); done({ perSecond: Math.round(all.length / ((t - first) / 1000)), middle: +all[all.length >> 1].toFixed(1), worst1in100: +all[Math.floor(all.length * 0.99)].toFixed(1), worst: +all[all.length - 1].toFixed(1) }); } }; requestAnimationFrame(step); })`);

  await send("Page.enable"); await send("Page.addScriptToEvaluateOnNewDocument", { source: "(() => { const raf = window.requestAnimationFrame.bind(window); window.__work = []; window.requestAnimationFrame = f => raf(t => { const a = performance.now(); f(t); window.__work.push(performance.now() - a); }); })()" }); await send("Runtime.enable");
  await send("Emulation.setDeviceMetricsOverride", { width: 1920, height: 1080, deviceScaleFactor: 1, mobile: false });
  const start = Date.now(); await send("Page.navigate", { url });
  let loaded = false;
  for (let i = 0; i < 100 && !loaded; i++) { await wait(250); loaded = await run("(() => { const bar = document.querySelector('#unity-loading-container, #loading'); return !!document.querySelector('canvas') && !!bar && getComputedStyle(bar).display === 'none'; })()"); }
  console.log(loaded ? `loaded in ${((Date.now() - start) / 1000).toFixed(1)} s from this computer` : "it never finished loading"); failed ||= !loaded; if (!loaded) throw new Error("nothing to measure");
  console.log("graphics:", await run("(() => { const g = document.createElement('canvas').getContext('webgl2'); return g.getParameter(g.getExtension('WEBGL_debug_renderer_info').UNMASKED_RENDERER_WEBGL); })()"));
  await wait(6000); await click(); await wait(400); await shot("start");
  console.log("mouse caught:", await run("!!document.pointerLockElement"));
  console.log("standing:", JSON.stringify(await speed(4)));
  await key("keyDown", "KeyW", "w"); console.log("running:", JSON.stringify(await speed(5))); await shot("run"); await key("keyUp", "KeyW", "w");
  // REI_PROFILE=1: where the processor time of a picture goes. Names that start with _gl or _emscripten_gl are orders to the graphics card,
  // wasm-function is the game and the engine themselves.
  if (process.env.REI_PROFILE) {
    await send("Profiler.enable"); await send("Profiler.setSamplingInterval", { interval: 200 }); await send("Profiler.start");
    await key("keyDown", "KeyW", "w"); await wait(4000); await key("keyUp", "KeyW", "w");
    const { profile: taken } = await send("Profiler.stop"); const by = new Map(); let all = 0;
    for (const node of taken.nodes) { const name = node.callFrame.functionName || "(no name)"; by.set(name, (by.get(name) ?? 0) + (node.hitCount ?? 0)); all += node.hitCount ?? 0; }
    console.log("profile, share of the samples:", [...by].sort((a, b) => b[1] - a[1]).slice(0, 28).map(([name, hits]) => `${name.slice(0, 44)} ${(hits / all * 100).toFixed(1)}%`).join(" | "));
  }
  // A hint about ordinary laptops: the same, with a processor four times slower. The graphics card stays as fast as it is.
  await send("Emulation.setCPUThrottlingRate", { rate: 4 }); await wait(500);
  await key("keyDown", "KeyW", "w"); console.log("running, processor 4 times slower:", JSON.stringify(await speed(5))); await key("keyUp", "KeyW", "w");
  await send("Emulation.setCPUThrottlingRate", { rate: 1 });
  // Whoever clicks right after Esc is refused by the browser. That must not end in an error box.
  await run("document.exitPointerLock()"); await click(); await wait(300); await click(); await wait(800);
  if (dialogs.length) { failed = true; console.log("ERROR BOX:", dialogs[0].slice(0, 300)); }
  if (problems.length) { failed = true; console.log(`${problems.length} errors:`, [...new Set(problems)].slice(0, 5).map(p => p.slice(0, 260)).join("\n  ")); }
  if (!failed) console.log("no errors, no error box");
  await send("Browser.close");
} finally {
  await wait(500); app.kill(); server?.kill();
  try { rmSync(profile, { recursive: true, force: true, maxRetries: 5, retryDelay: 300 }); } catch { console.log("could not remove the test profile", profile); }
}
process.exit(failed ? 1 : 0);
