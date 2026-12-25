// Draws every picture of the itch.io page and its preview. The look is the one of the menus: sewn sheets, tickets, small lanterns, a seam with one red cross.
//   node media/itch/build.mjs          all pictures, then preview.html
//   node media/itch/build.mjs five     only the pictures whose name contains "five", then preview.html
// It takes from src/: captures (shots.py), models (models.py) and sewn cloth (sheets.py). New captures? Run remake.sh, it does all of it.
import { spawn } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
// Midnight Rain, from docs/art-bible.md. A color is a word: gold is goal and way, pale green is the giant's light, red is the cross.
const PAGE = "#0f2a33"; // the page color on itch.io ("Background 2"): every picture ends in it
const NIGHT = "#0b2129"; // behind the page
const DEEP = "#071a21"; // the dark edge of the letters
const MIST = "#5f9199"; // the teal side of the letters, as in the logo
const SOFT = "#9fc0c2"; // small words
const IVORY = "#efe6cf"; // words
const INK = "#2a1c10"; // words and thread on gold
const GOLD = "#ffc24a"; // what matters in a sentence
const KIT = "../../../game/Assets/_Rei/UI/Pieces/";

const css = `
@font-face { font-family: Baloo; src: url(BalooBhaijaan2.ttf); font-weight: 400 800; }
* { box-sizing: border-box; margin: 0; }
body { width: var(--w); height: var(--h); position: relative; overflow: hidden; background: ${PAGE}; color: ${IVORY}; font: 600 46px/1.18 Baloo; }
.abs { position: absolute; }
.name { display: flow-root; position: relative; font-weight: 800; line-height: 1; letter-spacing: .5px; white-space: nowrap; }
.name > span { display: block; position: absolute; inset: 0; }
.name > span:last-child { position: relative; color: transparent; background: url(ivory.webp) 50% 0 / 420px; -webkit-background-clip: text; background-clip: text; padding: .1em 0; margin: -.1em 0; }
.ink .name > span:last-child { color: ${INK}; background: none; }
.ink { color: ${INK}; }
b { color: ${GOLD}; font-weight: 700; }
.ink b { color: ${INK}; font-weight: 800; }
.soft { color: ${SOFT}; }
`;
// ---- Pieces
/** The letters of a headline: ivory cloth, a teal side and a dark edge, like the logo. They stand straight. */
function name(text, size, style = "") {
  const words = text.replaceAll("\n", "<br>"), k = size / 100;
  const layer = (dy, color, stroke) => `<span aria-hidden="true" style="color:${color};-webkit-text-stroke:${stroke}px ${color};transform:translateY(${dy}px)">${words}</span>`;
  let out = "";
  for (let y = 9; y >= 0; y -= 1.5) out += layer(y * k, DEEP, 11 * k);
  for (let y = 5; y >= 0; y--) out += layer(y * k, MIST, 1.5 * k);
  return `<div class="name" style="font-size:${size}px;${style}">${out}<span>${words}</span></div>`;
}
/** Dark letters on gold need no edge. */
const inked = (text, size) => `<div class="name" style="font-size:${size}px"><span>${text}</span></div>`;
const text = (x, y, w, html, style = "") => `<div class="abs" style="left:${x}px;top:${y}px;width:${w}px;${style}">${html}</div>`;
const img = (file, x, y, h, style = "") => `<img class="abs" src="${file}.webp" style="left:${x}px;top:${y}px;height:${h}px;${style}">`;
const piece = (file, x, y, h, style = "") => `<img class="abs" src="${KIT}${file}.png" style="left:${x}px;top:${y}px;height:${h}px;${style}">`;
/** The seam with the red cross, as it runs under every headline of the menus. */
const seam = (y, w = 400) => `<img class="abs" src="${KIT}Kit_Seam.png" style="left:${640 - w / 2}px;top:${y}px;width:${w}px">`;
const headline = (words, y, size) => text(0, y, 1280, name(words, size), "text-align:center") + seam(y + size * (words.split("\n").length) + 16);
/** A small ticket of any width, in the cloth of the night or in gold. */
function ticket(x, y, w, h, html, gold = false) {
  const k = h / 202, one = w / k, file = (gold ? "Kit_Ticket" : "Kit_Ticket_Dark") + (one < 660 ? "" : one < 1080 ? "_Wide" : "_Long");
  return `<div class="abs" style="left:${x}px;top:${y}px;width:${w}px;height:${h}px;border-style:solid;border-width:0;border-image:url(${KIT}${file}.png) 60 84 fill / ${60 * k}px ${84 * k}px stretch;display:grid;place-items:center;text-align:center;white-space:nowrap;padding-bottom:${4 * k}px">${html}</div>`;
}
/** A key as on the cards in the game: ivory, with a darker lower edge. */
const key = (label, w = 88) => `<span style="display:inline-grid;place-items:center;width:${w}px;height:84px;margin:0 6px;border-radius:15px;background:#e6d9bd;color:${INK};font-weight:700;font-size:40px;box-shadow:inset 0 -8px 0 #b9ab8c,0 5px 10px #0006">${label}</span>`;
const mouse = (right, color = "#e6d9bd") => `<svg width="66" height="88" viewBox="0 0 66 88" style="vertical-align:middle;margin:0 8px"><rect x="4" y="4" width="58" height="80" rx="29" fill="${color}" stroke="${INK}" stroke-width="5"/>${right ? `<path d="M33 6.500H35A26 26 0 0 1 59.500 33V37H33Z" fill="#a3242b"/>` : ""}<path d="M33 5V37M5 37H61" stroke="${INK}" stroke-width="5"/></svg>`;
const arrow = (left) => `<svg width="46" height="40" viewBox="0 0 46 40" style="vertical-align:middle" fill="none" stroke="#e6d9bd" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"><path d="${left ? "M42 20H6M20 6L6 20l14 14" : "M4 20H40M26 6l14 14-14 14"}"/></svg>`;
const drop = `filter:drop-shadow(0 12px 10px #0009);`;
const signed = (x, y, w) => `<img class="abs" src="${KIT}Logo_Night.png" style="left:${x}px;top:${y}px;width:${w}px">`; // the logo as the title of the game shows it

const PLACES = [["village", "The village", "Hide behind it."], ["grass", "The high grass", "Hide inside it.<br>Do not wiggle."], ["gorge", "The gorge", "Two ears.<br>One long way down."], ["cave", "The cave", "No light here.<br>Also nowhere to hide."], ["road", "The road", "Run."]];

const pictures = {
  // ---- Top of the page and the lists of itch.io
  banner: [1920, 1080, "jpg", () => img("art-banner", 20, 20, 1040)],
  cover: [1260, 1000, "png", () => img("art-cover", 0, 0, 1000), 0.5], // 630 x 500, as itch.io wants it
  background: [1364, 1048, "jpg", () => {
    // Sewn into the cloth behind the page with a thread you hardly see
    const thread = `fill="none" stroke="#1b4653" stroke-linecap="round" stroke-linejoin="round" stroke-width="6" stroke-dasharray="19 13"`;
    const put = (x, y, s, r, d) => `<g transform="translate(${x} ${y}) rotate(${r}) scale(${s})">${d}</g>`;
    const eye = `<path d="M-90 0C-50-56 50-56 90 0C50 56-50 56-90 0Z"/><circle r="22"/>`;
    const bunny = `<path d="M-32-24C-66-112-20-132-9-42Q0-45 9-42C20-132 66-112 32-24C66 8 46 54 0 54S-66 8-32-24Z"/>`;
    const lantern = `<path d="M-30-34H30V44H-30ZM-38-34H38M-38 44H38M0-34V-56"/><circle cy="-70" r="13"/>`;
    const cross = `<path stroke="#4a1f28" stroke-width="10" stroke-dasharray="none" d="M-16-16L16 16M16-16L-16 16"/>`;
    return `<div class="abs" style="inset:0;background:url(night.webp)"></div><svg class="abs" width="1364" height="1048"><g ${thread}>${put(210, 190, 1, -8, eye)}${put(690, 250, 1, 7, bunny)}${put(1120, 200, 0.95, -5, lantern)}${put(440, 470, 1, 0, cross)}${put(960, 500, 0.85, 9, eye)}${put(220, 760, 0.95, 6, lantern)}${put(660, 720, 1.1, -4, eye)}${put(1160, 800, 1, -9, bunny)}${put(910, 900, 1, 0, cross)}</g></svg>`;
  }],

  // ---- What the game is
  "1-two-dangers": [1280, 1470, "jpg", () => {
    const side = (x, where, picture, who, lines) => text(x, 372, 520, where, "text-align:center;font-size:44px;font-weight:700") + img(picture, x, 436, 640, drop) +
      text(x, 1098, 520, name(who, 74), "text-align:center") + text(x - 20, 1194, 560, lines, "text-align:center;line-height:1.2");
    return img("sheet-dangers", 20, 20, 1430) + headline("Two dangers,\none pair of eyes", 82, 100) +
      side(86, "In front of you", "sewn-light", "The giant", "Never stands up.<br>Never sleeps. Only wants<br><b>to look at you.</b>") +
      side(674, "Behind you", "sewn-friend", "Your old friend", "Very polite.<br>Stands perfectly still<br><b>while you look at it.</b>") +
      `<img class="abs" src="${KIT}Kit_Seam.png" style="left:${640 - 225}px;top:${756 - 41}px;width:450px;transform:rotate(90deg);${drop}">`;
  }],
  "2-you": [1280, 800, "jpg", () => {
    const lights = Array.from({ length: 8 }, (_, i) => piece(i === 0 ? "Lantern_Off" : "Lantern_On", 96 + i * 72, 480, 118, i ? `filter:drop-shadow(0 0 16px #ffab4588)` : "")).join("");
    return img("sheet-you", 20, 20, 760) + text(92, 84, 600, name("You", 150)) +
      text(96, 262, 640, "One small rabbit.<br>No weapon. No plan.<br><b>Excellent ears.</b>", "font-size:54px") + lights +
      text(96, 624, 660, "Eight lanterns, eight lives.<br>Get caught, and one goes out.") + img("hero", 664, 176, 520, drop);
  }],
  // ---- The way down: a strip of tickets, one for every place, and the golden one for the bus
  "3-five-places": [1280, 2430, "jpg", () => headline("Five places, one night", 40, 104) + PLACES.map(([file, place, line], i) => {
    const y = 262 + i * 353;
    return img("ticket", 20, y, 345) + img("sewn-" + file, 74, y + 29, 286) + text(630, y, 580, `<div class="soft" style="font-size:36px;margin-bottom:2px">Stop ${i + 1}</div>${name(place, 76)}<div style="margin-top:16px">${line}</div>`, "height:345px;display:flex;flex-direction:column;justify-content:center");
  }).join("") + img("ticket-gold", 20, 262 + 5 * 353, 345) + img("bus_cut", 74, 262 + 5 * 353 + 34, 232, `transform:scaleX(-1);${drop}`) +
    text(660, 262 + 5 * 353, 560, `${inked("The last bus", 76)}<div style="margin-top:12px">Leaves tonight.</div>`, "height:345px;display:flex;flex-direction:column;justify-content:center").replace("class=\"abs\"", "class=\"abs ink\"")],

  // ---- Keys. The words are the ones of the game (Texts.cs). One ticket is golden: the key nobody can guess
  "4-how-to-play": [1280, 1790, "jpg", () => {
    const tiles = [
      ["run", "Run", key("W") + key("A") + key("S") + key("D"), "or the arrow keys"],
      ["jump", "Jump", key("Space", 240), "a short press"],
      ["glide", "Glide", `Hold&nbsp;${key("Space", 220)}`, "in the air, later in the game"],
      ["look", "Look around", arrow(true) + mouse(false) + arrow(false), "with the mouse"],
    ];
    const y0 = 262 + 2 * 536 + 4;
    return headline("How to play", 40, 116) + tiles.map(([pose, word, keys, more], i) => {
      const x = 20 + (i % 2) * 634, y = 262 + (i >> 1) * 536;
      return img("sheet-key", x, y, 520) + `<img class="abs" src="${pose}.webp" style="left:${x + 153}px;top:${y + 42}px;width:300px;height:190px;object-fit:contain;filter:brightness(1.12) drop-shadow(0 8px 8px #0008)">` +
        text(x, y + 240, 606, name(word, 72), "text-align:center") + text(x, y + 324, 606, keys, "text-align:center;font-size:42px;font-weight:700;height:92px;display:flex;justify-content:center;align-items:center") + text(x, y + 424, 606, more, "text-align:center;font-size:36px");
    }).join("") + img("ticket-gold", 20, y0, 345) + img("back", 74, y0 + 60, 226, drop) +
      text(392, y0, 850, `${inked("Look behind you", 84)}<div style="margin-top:14px;display:flex;align-items:center;font-size:40px;font-weight:700">Hold ${key("Q")} or the right button ${mouse(true)}</div><div style="margin-top:12px;font-size:36px">You keep running. It has to stop.</div>`, "height:345px;display:flex;flex-direction:column;justify-content:center").replace("class=\"abs\"", "class=\"abs ink\"") +
      text(0, y0 + 362, 1280, "Esc is the pause.", "text-align:center;font-size:38px").replace("class=\"abs\"", "class=\"abs soft\"");
  }],

  // ---- Help, in the words of the players
  "5-stuck": [1280, 1330, "jpg", () => {
    const Q = [["It always sees me!", 520, "It cannot see through walls.<br>Watch where the light goes, then run <b>behind</b> it."], ["I stood in the grass and it still found me!", 1010, "You did not stand. <b>You wiggled.</b>"], ["It was right behind me!", 650, "It was. <b>Look back more often.</b>"], ["Where do I go?", 470, "Forward, down the mountain.<br>Run towards <b>the yellow beam of light.</b>"]];
    let y = 266;
    return headline("Stuck?", 40, 124) + Q.map(([q, w, a], i) => {
      const right = i % 2 === 1, x = right ? 1240 - w : 40, top = y;
      y += a.includes("<br>") ? 282 : 228;
      return ticket(x, top, w, 126, "“" + q + "”") + text(70, top + 134, 1140, a, right ? "text-align:right" : "");
    }).join("");
  }],

  // ---- The end of the page. Up to three stars for the time (Result.cs)
  "6-the-bus": [1280, 1276, "jpg", () => {
    const star = (x) => `<svg class="abs" style="left:${x}px;top:1182px" width="60" height="60" viewBox="-50 -50 100 100"><path d="${Array.from({ length: 10 }, (_, i) => { const r = i % 2 ? 22 : 44, a = (i * Math.PI) / 5; return `${i ? "L" : "M"}${(r * Math.sin(a)).toFixed(1)} ${(-r * Math.cos(a)).toFixed(1)}`; }).join("")}Z" fill="${GOLD}" stroke="${GOLD}" stroke-width="8" stroke-linejoin="round"/></svg>`;
    return img("sewn-bus", 20, 20, 827) + text(0, 872, 1280, name("The bus is waiting", 124), "text-align:center") + seam(1016) +
      text(0, 1108, 1280, "It has a seat for everyone who still has a light on.", "text-align:center;font-size:48px") + star(226) + star(292) + star(358) +
      text(436, 1186, 760, "Up to three stars. Race a friend.", "font-size:46px");
  }],
  "7-credits": [1280, 236, "jpg", () => headline("Credits", 40, 112)],

  // ---- Screenshots for the gallery, each with the small logo
  ...Object.fromEntries(["village", "grass", "gorge", "cave", "friend", "bus"].map((f, i) => [`shot-${i + 1}-${f}`, [1440, 810, "jpg", () => img("shot-" + f, 0, 0, 810) + signed(1250, 684, 166)]])),

  // ---- The joke of the whole game: every time you blink, it is closer. Becomes a GIF
  blink: [960, 490, "gif", null],

  // ---- Not for itch.io: a banner for the README and the picture that a link to the website shows
  "readme-banner": [1440, 480, "jpg", () => img("shot-gorge", 0, -96, 810) + `<div class="abs" style="inset:0;background:linear-gradient(90deg,${DEEP}cc,transparent 52%)"></div>` + signed(70, 74, 512)],
  share: [1200, 630, "jpg", () => `<div class="abs" style="inset:0;background:url(night.webp)"></div>` + signed(34, 148, 510) + img("sewn-share", 560, 65, 500)],
};

// [how close the follower is, how open the eye is, words, how long in 1/100 s]
const far = [0.36, 520], near = [0.72, 530], here2 = [1.55, 440];
const shut = [0.72, 0.36, 0.08], open = [0.3, 0.75];
const blinkFrames = [
  [far, 1, "It stands still while you look.", 190], ...shut.map((o) => [far, o, "It stands still while you look.", 5]), [far, 0, "Blink.", 55],
  ...open.map((o) => [near, o, "", 5]), [near, 1, "It was over there, right?", 170], ...shut.map((o) => [near, o, "", 5]), [near, 0, "Blink.", 55],
  ...open.map((o) => [here2, o, "", 5]), [here2, 1, "", 130], [here2, 0, "Don’t look away.", 160], ...open.map((o) => [far, o, "", 5]),
];
function blinkFrame([[size, x], lid, words]) {
  const H = 490, tall = 330 * size, foot = size > 1 ? 565 : 300 + 62 * size, half = 204 * lid, wide = size > 1 ? 480 : x;
  const eye = `M6 212Q480 ${212 - half * 2} 954 212Q480 ${212 + half * 2} 6 212Z`;
  return `<div class="abs" style="inset:0">${img("corridor", -48, -166, 594)}
    <div class="abs" style="left:${wide - tall * 0.27}px;top:${foot - tall * 0.05}px;width:${tall * 0.42}px;height:${tall * 0.08}px;border-radius:50%;background:#02090ccc;filter:blur(${3 + size * 3}px)"></div>${img("follower", wide - tall * 0.27, foot - tall, tall, `filter:drop-shadow(0 0 ${size > 1 ? 24 : 9}px ${MIST})`)}${size > 1 ? "" : img("back", 84, 196, 262, drop)}</div>
    <svg class="abs" width="960" height="${H}"><path fill="${PAGE}" fill-rule="evenodd" d="M0 0H960V${H}H0Z ${eye}"/>${lid ? `<path d="${eye}" fill="none" stroke="#e6d9bd" stroke-width="5" stroke-linecap="round" stroke-dasharray="17 12"/>` : words.length > 8 ? "" : `<path d="M330 292H610" stroke="#e6d9bd" stroke-width="5" stroke-linecap="round" stroke-dasharray="17 12"/>`}</svg>
    ${lid === 0 ? text(0, words.length > 8 ? 160 : 150, 960, name(words, words.length > 8 ? 104 : 120), "text-align:center") : words ? text(0, 432, 960, words, "text-align:center;font-weight:700;font-size:38px") : ""}`;
}

// ---- Drawing
const want = process.argv[2] ?? "";
const browser = ["C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe", "C:/Program Files/Google/Chrome/Application/chrome.exe"].find(existsSync);
const profile = join(tmpdir(), "rei-itch-" + process.pid), port = 9400 + (process.pid % 500);
const app = spawn(browser, ["--headless=new", `--remote-debugging-port=${port}`, "--user-data-dir=" + profile, "--no-first-run", "--hide-scrollbars", "--allow-file-access-from-files", "about:blank"], { stdio: "ignore" });
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
let tabs; for (let i = 0; i < 60 && !tabs; i++) { await sleep(200); tabs = await fetch(`http://127.0.0.1:${port}/json`).then((r) => r.json()).catch(() => 0); }
const ws = new WebSocket(tabs.find((t) => t.type === "page").webSocketDebuggerUrl); await new Promise((r) => (ws.onopen = r));
let n = 0; const wait = {}; ws.onmessage = (e) => { const m = JSON.parse(e.data); wait[m.id]?.(m.result ?? m.error); };
const send = (method, params = {}) => new Promise((r) => { wait[++n] = r; ws.send(JSON.stringify({ id: n, method, params })); });
const page = join(here, "src", `_page-${process.pid}.html`);
async function draw(w, h, body, format, scale = 1) {
  writeFileSync(page, `<!DOCTYPE html><meta charset="utf-8"><style>${css}</style><body style="--w:${w}px;--h:${h}px">${body}`);
  await send("Emulation.setDeviceMetricsOverride", { width: w, height: h, deviceScaleFactor: scale, mobile: false });
  await send("Page.navigate", { url: pathToFileURL(page).href }); await sleep(150);
  const { result } = await send("Runtime.evaluate", { awaitPromise: true, returnByValue: true, expression: "document.fonts.load('800 40px Baloo').then(()=>document.fonts.ready).then(()=>Promise.all([...document.images].map(i=>i.decode().then(()=>'',()=>i.getAttribute('src'))))).then(m=>m.filter(Boolean).join(', '))" });
  if (result?.value) throw new Error("These pictures are missing: " + result.value);
  await sleep(120);
  return Buffer.from((await send("Page.captureScreenshot", format === "jpg" ? { format: "jpeg", quality: 90 } : { format: "png" })).data, "base64");
}
let failed;
try {
  for (const [file, [w, h, format, body, scale]] of Object.entries(pictures)) {
    if (!file.includes(want)) continue;
    if (format !== "gif") { writeFileSync(join(here, `${file}.${format}`), await draw(w, h, body(), format, scale)); continue; }
    const dir = join(here, "frames"); rmSync(dir, { recursive: true, force: true }); mkdirSync(dir);
    for (const [i, f] of blinkFrames.entries()) writeFileSync(join(dir, `${String(i).padStart(2, "0")}-${f[3]}.png`), await draw(w, h, blinkFrame(f), "png"));
  }
} catch (e) { failed = e; }
await send("Browser.close"); app.kill(); rmSync(page, { force: true }); await sleep(300); try { rmSync(profile, { recursive: true, force: true }); } catch {}
if (failed) { console.error(failed.message); process.exit(1); }

// ---- The preview: the page as itch.io will roughly lay it out. The names of the parts (inner_column, formatted_description ...) are the ones of itch.io, so custom.css works on both
const read = (file) => readFileSync(join(here, file), "utf8").trim();
const marked = (html) => html.replace(/TODO-FILL[^<]*/g, "<mark>$&</mark>"); // still to fill in: you cannot miss it
const panels = Object.keys(pictures).filter((f) => /^\d-/.test(f)), shots = Object.keys(pictures).filter((f) => f.startsWith("shot-"));
const say = { "0": "An eye blinks. Every time it opens, a torn cloth rabbit stands closer.", "1": "Two dangers, one pair of eyes. In front of you: the giant. Behind you: your old friend.", "2": "You: one small rabbit, eight lanterns, eight lives.", "3": "Five places, one night: the village, the high grass, the gorge, the cave, the road. Then the last bus.", "4": "How to play", "5": "Stuck?", "6": "The bus is waiting", "7": "Credits" };
const picture = (file) => `<p><img src="${file}" alt="${say[file[0]]}"></p>`;
writeFileSync(join(here, "preview.html"), `<!DOCTYPE html>
<html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width">
<title>Preview of the itch.io page</title>
<!-- Made by build.mjs. Do not change it here: change description.html, credits.html or custom.css and run "node media/itch/build.mjs preview" -->
<style>
/* What itch.io does by itself with the values of "Edit theme". Only roughly */
* { box-sizing: border-box; } html { scroll-padding-top: 60px; }
body { margin: 0; background: ${NIGHT} url(background.jpg) 50% 0; color: ${IVORY}; font: 16px/1.5 Lato, "Segoe UI", sans-serif; }
.wrapper { padding: 40px 0 60px; } .inner_column { width: 960px; max-width: 100%; margin: auto; background: ${PAGE}; }
.header img, .formatted_description img { display: block; width: 100%; } a { color: ${GOLD}; } h2 { margin: 26px 0 12px; font-size: 24px; } h3 { margin: 6px 0 14px; padding: 0 24px; font-size: 20px; line-height: 1.5; }
.game_frame { position: relative; display: grid; place-items: center; aspect-ratio: 16 / 9; background: url(shot-1-village.jpg) 50% / cover; } .game_frame::before { content: ""; position: absolute; inset: 0; background: ${NIGHT}b0; }
.button { position: relative; display: inline-block; padding: 8px 14px; border: 0; border-radius: 4px; background: ${GOLD}; color: ${NIGHT}; font: 700 16px/1.4 Lato, "Segoe UI", sans-serif; cursor: pointer; }
.columns { display: flex; } .left_col { flex: 1; min-width: 0; } .right_col { width: 335px; padding: 20px 20px 20px 0; } .screenshot_list img { display: block; width: 100%; margin-bottom: 14px; }
.formatted_description p { margin: 0 0 16px; padding: 0 24px; } .formatted_description p:has(img) { padding: 0; margin-bottom: 8px; } .uploads { padding: 0 24px 24px; } .upload { display: flex; align-items: center; gap: 18px; margin-bottom: 12px; } .upload small { opacity: .7; }
/* The bar and the note are not part of the page */
.bar { position: sticky; top: 0; z-index: 9; display: flex; flex-wrap: wrap; gap: 6px 26px; align-items: center; padding: 10px 20px; background: #e6d9bd; color: ${INK}; font: 600 14px/1.4 "Segoe UI", sans-serif; } .bar label { cursor: pointer; } .bar span { opacity: .75; font-weight: 400; }
mark { background: #a3242b; color: #fff; padding: 2px 6px; } .list { width: 960px; max-width: 100%; margin: 50px auto 0; padding: 0 20px; display: flex; flex-wrap: wrap; gap: 24px; align-items: center; } .list div { flex: 1; min-width: 260px; } .list img { width: 315px; height: 250px; }
body.narrow .wrapper { width: 390px; margin: auto; padding-top: 0; } body.narrow .columns { display: block; } body.narrow .right_col { width: auto; padding: 14px; } body.wide .right_col { display: none; }
@media (max-width: 700px) { .columns { display: block; } .right_col { width: auto; padding: 14px; } }
</style>
<link rel="stylesheet" href="custom.css" id="sewn" disabled>
<body class="wide">
<div class="bar"><b>Preview, not the real page.</b>
<label><input type="checkbox" id="css"> with Custom CSS <span>(only when itch.io has unlocked it)</span></label>
<label><input type="checkbox" id="side"> screenshots at the side</label>
<label><input type="checkbox" id="phone"> phone</label></div>
<div class="wrapper"><div class="inner_column">
<div class="header"><img src="banner.jpg" alt="Don't Look Away"></div>
<div class="game_frame"><button class="button load_iframe_btn">Run game</button></div>
<div class="columns"><div class="left_col column"><div class="formatted_description user_formatted" style="padding-top:20px;text-align:center">
${picture("0-blink.gif")}
${read("description.html")}
${panels.map((f) => picture(f + ".jpg")).join("\n")}
${marked(read("credits.html"))}
</div>
<div class="uploads"><h2>Download</h2><div class="upload"><a class="button">Download</a><div><b>dont-look-away-windows.zip</b> <small>Windows</small></div></div></div>
</div><div class="right_col column"><div class="screenshot_list">${shots.map((f) => `<a href="${f}.jpg"><img src="${f}.jpg" alt=""></a>`).join("")}</div></div></div>
</div>
<div class="list"><img src="cover.png" alt=""><div><b>Don't Look Away</b><br>The last bus leaves tonight. Don't look away.<br><small>Not part of the page: this is the cover, as itch.io shows it in its lists.</small></div></div>
</div>
<script>
const on = (id, f) => { const box = document.getElementById(id); box.checked = location.hash.includes(id); const set = () => f(box.checked); box.onchange = set; set(); };
on("css", (v) => { document.getElementById("sewn").disabled = !v; });
on("side", (v) => document.body.classList.toggle("wide", !v));
on("phone", (v) => document.body.classList.toggle("narrow", v));
</script></html>
`);
process.exit();
