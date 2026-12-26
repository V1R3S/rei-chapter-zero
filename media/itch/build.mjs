// Draws every picture of the itch.io page from src/: real pictures of the game, its models, the logo, its font, and four pictures painted with ChatGPT (art/itch/).
//   node media/itch/build.mjs          all pictures
//   node media/itch/build.mjs cards    only those whose name contains "cards"
// New screenshots? Replace the file in src/ and run it again.
import { spawn } from "node:child_process";
import { existsSync, mkdirSync, writeFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
// Midnight Rain, from docs/art-bible.md. The page is dark teal, and a color is a word: gold is goal and way, pale green is the giant's light.
const PAGE = "#0f2a33"; // the page color on itch.io ("Background 2"): every picture melts into it
const NIGHT = "#0b2129"; // behind the page, and the ink on ivory
const DEEP = "#071a21"; // the dark edge of letters and cards, darker than the page
const PANEL = "#1a4450"; // a little lighter than the page: an empty card, the way between the places
const MIST = "#5f9199"; // the teal side of letters and cards, as in the logo
const IVORY = "#f1e7d0"; // the face of the letters, rims, keys and speech bubbles
const TEXT = "#efe6cf";
const GOLD = "#ffc24a"; // what matters in a sentence
// ONE LINE BRINGS THE GLIDE BACK ONTO THE CARDS: true, when Map.GorgeOld is true in the game again (tools/world/Gorge.cs). Khaled switched the glide off on 2026-12-26 and decided the same day to keep the new gorge.
const GLIDE = false;
const WARM = "#ffab45"; // windows and lanterns
const SEARCH = "#7dffb0"; // the giant's light

const css = `
@font-face { font-family: Baloo; src: url(BalooBhaijaan2.ttf); font-weight: 400 800; }
* { box-sizing: border-box; margin: 0; }
body { width: var(--w); height: var(--h); position: relative; overflow: hidden; background: ${PAGE}; color: ${TEXT}; font: 600 44px/1.22 Baloo; }
.abs { position: absolute; }
.fat { position: relative; font-weight: 800; line-height: .98; letter-spacing: .5px; }
.fat > span { display: block; position: absolute; inset: 0; }
.fat > span:last-child { position: relative; color: ${IVORY}; }
.fat i { font-style: normal; display: inline-block; }
.frame { position: absolute; overflow: visible; }
b { color: ${GOLD}; font-weight: 700; }
.ink { color: ${NIGHT}; }
`;
// The fat letters of the logo: ivory face, teal side, dark edge. Every letter stands a little crooked.
let seed = 1;
const rnd = () => ((seed = (seed * 16807) % 2147483647) / 2147483647) * 2 - 1;
function fat(text, size, style = "", tilt = 3) {
  const letters = text.split("\n").map((line) => `<div>${line.split(" ").map((word) => `<span style="white-space:nowrap;display:inline-block">${[...word].map((c) => `<i style="transform:rotate(${(rnd() * tilt).toFixed(1)}deg) translateY(${(rnd() * size * 0.02).toFixed(1)}px)">${c}</i>`).join("")}</span>`).join(" ")}</div>`).join("");
  const k = size / 100, layer = (dy, color, stroke) => `<span aria-hidden="true" style="color:${color};-webkit-text-stroke:${stroke}px ${color};transform:translateY(${dy}px)">${letters}</span>`;
  let out = "";
  for (let y = 14; y >= 0; y -= 2) out += layer(y * k, DEEP, 17 * k);
  for (let y = 7; y >= 0; y--) out += layer(y * k, MIST, 3 * k);
  return `<div class="fat" style="font-size:${size}px;${style}">${out}<span>${letters}</span></div>`;
}
// A crooked card with round corners, built like the letters. inner is SVG or an image, cut to the card.
let cards = 0;
function frame(x, y, w, h, d, inner, { tilt = 0, rim = 9, fill = PANEL } = {}) {
  const id = "c" + ++cards;
  const deep = Array.from({ length: 8 }, (_, i) => `<path d="${d}" transform="translate(0 ${(8 - i) * 2.6})" fill="${DEEP}" stroke="${DEEP}" stroke-width="${rim * 2 + 12}"/>`).join("");
  const side = Array.from({ length: 5 }, (_, i) => `<path d="${d}" transform="translate(0 ${(5 - i) * 2.2})" fill="${MIST}" stroke="${MIST}" stroke-width="${rim * 2}"/>`).join("");
  return `<svg class="frame" style="left:${x}px;top:${y}px;transform:rotate(${tilt}deg)" width="${w}" height="${h}" stroke-linejoin="round"><defs><clipPath id="${id}"><path d="${d}"/></clipPath></defs>${deep}${side}<path d="${d}" fill="${fill}" stroke="${IVORY}" stroke-width="${rim * 2}"/><g clip-path="url(#${id})">${inner}</g></svg>`;
}
function card(x, y, w, h, inner, { r = 34, bend = 12, ...more } = {}) {
  const p = [[rnd() * bend, rnd() * bend], [w + rnd() * bend, rnd() * bend], [w + rnd() * bend, h + rnd() * bend], [rnd() * bend, h + rnd() * bend]];
  let d = "";
  p.forEach((q, i) => {
    const a = p[(i + 3) % 4], c = p[(i + 1) % 4], to = (m) => { const l = Math.hypot(m[0] - q[0], m[1] - q[1]); return [(q[0] + ((m[0] - q[0]) * r) / l).toFixed(1), (q[1] + ((m[1] - q[1]) * r) / l).toFixed(1)]; };
    d += `${i ? "L" : "M"}${to(a)}Q${q[0].toFixed(1)} ${q[1].toFixed(1)} ${to(c)}`;
  });
  return frame(x, y, w, h, d + "Z", inner, more);
}
// The same frame in the shape of an eye, as on the picture for links.
const eye = (x, y, w, h, inner, more) => frame(x, y, w, h, `M0 ${h / 2}C${w * 0.2} ${-h * 0.14} ${w * 0.8} ${-h * 0.14} ${w} ${h / 2}C${w * 0.8} ${h * 1.14} ${w * 0.2} ${h * 1.14} 0 ${h / 2}Z`, inner, more);
// Every picture of a place in src/ has the shape 1448 to 847 (shots.py cuts it so).
const photo = (file, w, h, { zoom = 1, x = 0.5, y = 0.5, extra = "" } = {}) => { const W = Math.max(w + 40, ((h + 40) * 1448) / 847) * zoom, H = (W * 847) / 1448; return `<image href="${file}.webp" x="${-(W - w) * x}" y="${-(H - h) * y}" width="${W}" height="${H}" preserveAspectRatio="xMidYMid slice" ${extra}/>`; };
const inside = (file, x, y, h, extra = "") => `<image href="${file}.webp" x="${x}" y="${y}" height="${h}" ${extra}/>`;
const shine = (x, y, r, color, a) => `<radialGradient id="g${x}"><stop stop-color="${color}" stop-opacity="${a}"/><stop offset="1" stop-color="${color}" stop-opacity="0"/></radialGradient><circle cx="${x}" cy="${y}" r="${r}" fill="url(#g${x})"/>`;
const img = (file, x, y, h, style = "") => `<img class="abs" src="${file}.webp" style="left:${x}px;top:${y}px;height:${h}px;${style}">`;
const text = (x, y, w, html, style = "") => `<div class="abs" style="left:${x}px;top:${y}px;width:${w}px;${style}">${html}</div>`;
const glow = (x, y, r, color, a = 0.6) => `<div class="abs" style="left:${x - r}px;top:${y - r}px;width:${r * 2}px;height:${r * 2}px;border-radius:50%;background:radial-gradient(${color},transparent 68%);opacity:${a}"></div>`;
const drop = `filter:drop-shadow(0 14px 0 ${DEEP}88);`;
const key = (label, w = 92) => `<span style="display:inline-grid;place-items:center;width:${w}px;height:86px;margin-right:10px;border-radius:20px;background:${IVORY};color:${NIGHT};font-weight:800;font-size:42px;box-shadow:0 10px 0 ${MIST},0 16px 0 5px ${DEEP},0 0 0 5px ${DEEP}">${label}</span>`;
// A real picture of the game over the whole width, with the logo on a dark patch. On itch.io it melts into the page below and at the sides.
const wideView = (w, top, logo, melt = true) => `<img class="abs" src="wide.webp" style="left:0;top:${top}px;width:${w}px">${melt ? `<div class="abs" style="inset:0;background:linear-gradient(transparent 62%,${PAGE} 95%),linear-gradient(90deg,${PAGE},transparent 9% 91%,${PAGE})"></div>` : ""}
    <div class="abs" style="left:${logo[0] - 50}px;top:${logo[1] - 36}px;width:${logo[2] * 1.36}px;height:${logo[2] * 0.97}px;background:radial-gradient(closest-side,${PAGE}b0,transparent)"></div><img class="abs" src="logo.svg" style="left:${logo[0]}px;top:${logo[1]}px;width:${logo[2]}px">`;

// A picture painted with ChatGPT, from art/itch/ (1536 x 1024). It keeps its shape: only the width is given.
const painting = (name, x, y, w) => `<image href="../../../art/itch/${name}.png" x="${x}" y="${y}" width="${w}" height="${(w * 2) / 3}"/>`;

const pictures = {
  // ---- Top of the page
  // Painted. The logo stands in the sky. The feet of the rabbit end just above the lower edge, so the melting starts late
  banner: [1920, 1060, "jpg", () => `<svg class="abs" width="1920" height="1060">${painting("banner", 0, -220, 1920)}</svg>
    <div class="abs" style="inset:0;background:linear-gradient(transparent 93%,${PAGE} 99.6%),linear-gradient(90deg,${PAGE},transparent 9% 91%,${PAGE})"></div><img class="abs" src="logo.svg" style="left:585px;top:24px;width:750px">`],
  // Painted. The sky goes on above the painting, so that the logo has room
  cover: [1260, 1000, "png", () => `<svg class="abs" width="1260" height="1000" style="background:#023640">${painting("cover", -30, 120, 1320)}<linearGradient id="sky" x2="0" y2="1"><stop offset=".55" stop-color="#023640"/><stop offset="1" stop-color="#023640" stop-opacity="0"/></linearGradient><rect width="1260" height="240" fill="url(#sky)"/></svg><img class="abs" src="logo.svg" style="left:300px;top:8px;width:660px">`],
  background: [1200, 1200, "png", () => {
    const eye = (x, y, s, r) => `<g transform="translate(${x} ${y}) rotate(${r}) scale(${s})" fill="none" stroke="${PANEL}" stroke-width="9"><path d="M-90 0C-50-52 50-52 90 0C50 52-50 52-90 0Z" stroke-linejoin="round"/><circle r="24"/></g>`;
    const bunny = (x, y, s, r) => `<g transform="translate(${x} ${y}) rotate(${r}) scale(${s})" fill="none" stroke="${PANEL}" stroke-width="9" stroke-linejoin="round"><path d="M-30-24C-62-108-18-128-8-40Q0-43 8-40C18-128 62-108 30-24C62 8 44 52 0 52S-62 8-30-24Z"/><path d="M-18 6h.1M18 6h.1" stroke-width="15" stroke-linecap="round"/></g>`;
    const stitch = (x, y, r) => `<path transform="translate(${x} ${y}) rotate(${r})" d="M-90 0H90" stroke="${PANEL}" stroke-width="9" stroke-dasharray="22 16" stroke-linecap="round"/>`;
    return `<svg width="1200" height="1200" style="background:${NIGHT}">${eye(200, 180, 1, -8)}${bunny(620, 220, 1, 8)}${eye(980, 420, 0.8, 10)}${stitch(980, 130, 24)}${stitch(260, 480, -14)}${bunny(300, 760, 1.1, -10)}${eye(660, 660, 1.15, 4)}${stitch(980, 760, -20)}${bunny(960, 1010, 0.9, 12)}${eye(420, 1050, 0.85, -12)}${stitch(690, 990, 14)}</svg>`;
  }],

  // ---- Who is out tonight: you and the giant side by side, the old friend wide below. One picture, so nobody has to scroll far
  "1-characters": [1280, 1240, "jpg", () => {
    const W = 578, H = 566, dark = (id, w, h, from, to) => `<linearGradient id="${id}" x2="0" y2="1"><stop offset="${from}" stop-color="${DEEP}" stop-opacity="0"/><stop offset="${to}" stop-color="${DEEP}" stop-opacity=".88"/></linearGradient><rect x="-20" y="-20" width="${w + 40}" height="${h + 40}" fill="url(#${id})"/>`;
    const words = (x, title, lines) => `<div class="abs" style="left:${x}px;top:318px;width:${W}px;text-align:center">${fat(title, 98)}</div>` + text(x, 434, W, lines, `text-align:center;font-size:42px;line-height:1.14;text-shadow:0 3px 0 ${DEEP}`);
    const you = card(32, 28, W, H, photo("shot-village", W, H, { zoom: 1.1, x: 0.35, y: 0.6, extra: 'style="filter:blur(7px) brightness(.7)"' }) + shine(289, 180, 330, WARM, 0.55) + dark("d1", W, H, 0.45, 0.75)) + img("hero", 160, 46, 296, drop) + words(32, "You", "One small rabbit.<br>No weapon. No plan.<br><b>Excellent ears.</b>");
    const giant = card(670, 28, W, H, photo("grass", W, H, { zoom: 1.1, x: 0.1, y: 0.2, extra: 'style="filter:blur(7px) brightness(.55)"' }) + `<path d="M284 112L-40 330V640H330Z" fill="${SEARCH}" opacity=".26"/>` + inside("giant", 5, 20, 590) + dark("d2", W, H, 0.4, 0.72)) + glow(958, 139, 100, SEARCH, 0.9) + `<div class="abs" style="left:932px;top:113px;width:52px;height:52px;border-radius:50%;background:#d2ffe6"></div>` + words(670, "The giant", "Never stands up.<br>Never sleeps.<br>Only wants <b>to look at you.</b>");
    const friend = card(32, 660, 1216, 530, painting("follower", -205, -140, 1440) + dark("d3", 1216, 530, 0.5, 0.95)) + `<div class="abs" style="left:84px;top:700px;width:560px">${fat("Your old\nfriend", 104)}</div>` + text(0, 1012, 1196, "Very polite.<br>Stands perfectly still<br><b>while you look at it.</b>", `text-align:right;font-size:43px;line-height:1.14;text-shadow:0 3px 0 ${DEEP}`);
    return you + giant + friend;
  }],

  // ---- The way down: two and two side by side, the road with the bus wide below
  "4-five-places": [1280, 1690, "jpg", () => {
    // Since 2026-12-26 the gorge is a narrow way with something behind you, and the cave is full of figures that look like it. GLIDE (below) brings the old lines and pictures back.
    const P = [["shot-village", "The village", "Hide behind it.", 0.5], ["grass", "The high grass", "Hide inside it.<br>Do not wiggle.", 0.3], GLIDE ? ["shot-gorge-glide", "The gorge", "Two ears.<br>One long way down.", 0.62] : ["shot-gorge", "The gorge", "One thin way.<br>It comes along.", 0.5], GLIDE ? ["cave-before", "The cave", "No light here.<br>Also nowhere to hide.", 0.55] : ["cave", "The cave", "No light here.<br>Which one is real?", 0.5], ["road", "The road", "Run.", 0.5]];
    let s = `<div class="abs" style="left:0;top:24px;width:1280px;text-align:center">${fat("Five places, one night", 104)}</div>`;
    P.forEach(([file, name, line, across], i) => {
      const last = i === 4, x = 32 + (i % 2) * 638, y = 176 + (i >> 1) * 514, w = last ? 1216 : 578, h = last ? 420 : 460;
      const night = `<linearGradient id="n${i}" ${last ? "" : 'x2="0" y2="1"'}><stop offset="${last ? 0 : 0.4}" stop-color="${DEEP}" stop-opacity="${last ? 0.8 : 0}"/><stop offset="${last ? 0.55 : 0.8}" stop-color="${DEEP}" stop-opacity="${last ? 0 : 0.9}"/></linearGradient><rect x="-20" y="${last ? -20 : 324}" width="${w + 40}" height="${h + 40}" fill="${last ? `url(#n${i})` : DEEP}"/>`;
      s += card(x, y, w, h, photo(file, w, last ? h : 326, { x: across, y: last ? 0.88 : 0.9, extra: 'style="filter:brightness(1.25)"' }) + night, { bend: 9 });
      s += `<div class="abs" style="left:${x + 22}px;top:${y + 20}px;width:66px;height:66px;border-radius:50%;background:${IVORY};color:${NIGHT};border:5px solid ${DEEP};display:grid;place-items:center;font-weight:800;font-size:42px">${i + 1}</div>`;
      s += `<div class="abs" style="left:${last ? x + 60 : x}px;top:${last ? y + 142 : y + 284}px;width:${last ? 460 : w}px;${last ? "" : "text-align:center"}">${fat(name, last ? 100 : 74)}<div style="margin-top:${last ? 14 : 6}px;font-size:${last ? 56 : 39}px;line-height:1.12;text-shadow:0 3px 0 ${DEEP}">${line}</div></div>`;
    });
    return s + img("bus_cut", 742, 1460, 190, drop);
  }],

  // ---- Keys
  // One tile for every key: the rabbit does it, the big word says it. The words are the ones of the game (Texts.cs)
  "5-how-to-play": [1280, 1200, "jpg", () => {
    const mouse = (arrows) => `<svg width="${arrows ? 250 : 80}" height="96" viewBox="${arrows ? "0 0 250" : "85 0 80"} 96" fill="none" stroke-linecap="round" stroke-linejoin="round"><rect x="91" y="5" width="68" height="86" rx="34" fill="${IVORY}"/>${arrows ? "" : `<path d="M125 5q34 0 34 37h-34z" fill="${GOLD}"/>`}<path d="M125 8v34M94 42h62" stroke="${DEEP}" stroke-width="6"/><rect x="91" y="5" width="68" height="86" rx="34" stroke="${DEEP}" stroke-width="7"/>${arrows ? `<path d="M66 48H14M32 28L12 48l20 20M184 48h52M218 28l20 20-20 20" stroke="${GOLD}" stroke-width="12"/>` : ""}</svg>`;
    // The glide is switched off in the game since 2026-12-26 (Map.GorgeOld in tools/world/Gorge.cs). With GLIDE its tile is back, and the last row is as it was.
    const tiles = [
      ["run", "Run", `${key("W")}${key("A")}${key("S")}${key("D")}`, "or the arrow keys"],
      ["jump", "Jump", key("Space", 260), GLIDE ? "a short press" : "over every gap"],
      ...(GLIDE ? [["glide", "Glide", key("Hold Space", 330), "in the air, later on"]] : []),
      ["look", "Look around", mouse(true), "with the mouse"],
    ];
    const wide = GLIDE ? 452 : 246; // the wide tile: beside the fourth one, or alone in the middle
    const back = (w) => `<rect x="-20" y="-20" width="${w + 40}" height="520" fill="${PANEL}"/><circle cx="188" cy="${w > 400 ? 226 : 130}" r="230" fill="${MIST}" opacity=".22"/><circle cx="188" cy="${w > 400 ? 226 : 130}" r="150" fill="${MIST}" opacity=".25"/>`;
    const row = (html) => `<div style="zoom:.8;height:104px;display:flex;justify-content:center;align-items:center;margin-left:5px">${html}</div>`;
    const bright = 'style="filter:brightness(1.22)"', w = 376, h = 452;
    let s = `<div class="abs" style="left:0;top:22px;width:1280px;text-align:center">${fat("How to play", 116)}</div>`;
    tiles.forEach(([pose, word, keys, more], i) => {
      const x = 40 + (i % 3) * 412, y = 178 + (i > 2 ? 506 : 0);
      s += card(x, y, w, h, back(w) + `<image href="${pose}.webp" x="0" y="18" width="${w}" height="212" preserveAspectRatio="xMidYMid meet" ${bright}/>`, { r: 30, bend: 7 }) +
        `<div class="abs" style="left:${x}px;top:${y + 238}px;width:${w}px;text-align:center">${fat(word, 56)}</div><div class="abs" style="left:${x}px;top:${y + 306}px;width:${w}px">${row(keys)}</div>` + text(x, y + 395, w, more, "text-align:center;font-size:35px");
    });
    // The key nobody can guess gets the wide tile
    return s + card(wide, 684, 788, h, back(788) + `<image href="back.webp" x="8" y="62" width="360" height="330" preserveAspectRatio="xMidYMid meet" ${bright}/>`, { r: 30, bend: 7 }) +
      `<div class="abs" style="left:${wide + 348}px;top:738px;width:430px;text-align:center">${fat("Look\nbehind you", 72)}</div>` +
      `<div class="abs" style="left:${wide + 348}px;top:912px;width:430px"><div style="display:flex;justify-content:center;align-items:center;gap:14px;font-size:44px">Hold ${key("Q")}or ${mouse(false)}</div></div>` + text(wide + 348, 1036, 430, "<b>You keep running.</b>", "text-align:center;font-size:40px");
  }],

  // ---- Help, in the words of the players
  "6-stuck": [1280, 1290, "jpg", () => {
    // Question, answer, how wide the bubble is. The bubbles switch sides, like in a chat
    const Q = [["It always sees me!", "It cannot see through walls.<br>Watch where the light goes, then run <b>behind</b> it.", 490], ["I stood in the grass and it still found me!", "You did not stand. <b>You wiggled.</b>", 940], ["It was right behind me!", "It was. <b>Look back more often.</b>", 586], ["Where do I go?", "Forward, down the mountain.<br>Run towards <b>the yellow beam of light.</b>", 420]];
    let s = `<div class="abs" style="left:0;top:24px;width:1280px;text-align:center">${fat("Stuck?", 140)}</div>`, y = 226;
    Q.forEach(([q, a, w], i) => {
      const right = i % 2 === 1, x = right ? 1214 - w : 66;
      s += card(x, y, w, 96, `<rect width="1300" height="200" fill="${IVORY}"/>`, { rim: 4, r: 36, bend: 6, fill: IVORY }) + text(x, y + 18, w, "“" + q + "”", `text-align:center;color:${NIGHT};font-weight:700;font-size:46px`) + text(76, y + 134, 1128, a, "font-size:46px;line-height:1.16" + (right ? ";text-align:right" : ""));
      y += a.includes("<br>") ? 296 : 244;
    });
    return s;
  }],

  // ---- Screenshots for the gallery, each with the small logo
  ...Object.fromEntries(["village", "grass", "gorge", "cave", "friend", "bus"].map((f, i) => ["shot-" + (i + 1) + "-" + f, [1440, 810, "jpg", () => `<img class="abs" src="shot-${f}.webp" style="left:0;top:0;width:1440px"><img class="abs" src="logo.svg" style="right:26px;bottom:22px;width:170px">`]])),

  // ---- The end of the page
  // ---- What the game needs and how it starts, in the words of every store page: Minimum and Recommended above, the two ways to play below
  "8-requirements": [1280, 1056, "jpg", () => {
    const back = (w, h) => `<rect x="-20" y="-20" width="${w + 40}" height="${h + 40}" fill="${PANEL}"/><circle cx="${w - 90}" cy="70" r="210" fill="${MIST}" opacity=".16"/>`;
    const box = (x, y, w, h, name, html) => card(x, y, w, h, back(w, h), { r: 30, bend: 7 }) + `<div class="abs" style="left:${x}px;top:${y + 18}px;width:${w}px;text-align:center">${fat(name, 62)}</div>` + text(x + 34, y + 122, w - 68, html, "text-align:center;font-size:37px;line-height:1.32");
    return `<div class="abs" style="left:0;top:22px;width:1280px;text-align:center">${fat("Requirements", 116)}</div>` +
      box(34, 182, 592, 350, "Minimum", "Windows 10 or 11, 64-bit<br>4 cores, 8 GB of memory<br>Graphics from 2016 or newer<br>500 MB of free space") +
      box(654, 182, 592, 350, "Recommended", "Windows 10 or 11, 64-bit<br>4 cores, 8 GB of memory<br><b>GeForce GTX 1060 or better</b><br>500 MB of free space") +
      box(34, 572, 592, 420, "In browser", "A computer with a keyboard and a mouse.<br>Chrome, Edge or Firefox.<br><b>Not for phones or tablets.</b><br>Click “Run game”, then go fullscreen.") +
      box(654, 572, 592, 420, "On Windows", "Download the zip and unpack it.<br>Start <b>DontLookAway.exe</b>.<br>Windows warns you? Click “More info”, then “Run anyway”.");
  }],
  "7-the-bus": [1280, 960, "jpg", () => card(34, 30, 1206, 804, painting("bus", -16, -12, 1238)) + `<div class="abs" style="left:0;top:792px;width:1280px;text-align:center">${fat("The bus is waiting", 116)}</div>`],

  // ---- The joke of the whole game: every time you blink, it is closer. Becomes a GIF
  blink: [960, 490, "gif", null],

  // ---- Not for itch.io: the banner of the README and the picture that a link to the website shows
  "readme-banner": [2172, 724, "png", () => wideView(2172, -190, [150, 154, 640], false)],
  share: [1200, 630, "jpg", () => `<img class="abs" src="logo.svg" style="left:66px;top:146px;width:520px">` + eye(640, 150, 500, 330, inside("village", -64, 0, 330), { rim: 8 })],
};
// [how close the follower is, how open the eye is, words, how long in 1/100 s]
const far = [0.30, 432], near = [0.62, 420], here2 = [1.55, 440];
const shut = [0.72, 0.36, 0.08], open = [0.3, 0.75];
const blinkFrames = [
  [far, 1, "It stands still while you look.", 190], ...shut.map((o) => [far, o, "It stands still while you look.", 5]), [far, 0, "Blink.", 55],
  ...open.map((o) => [near, o, "", 5]), [near, 1, "It was over there, right?", 170], ...shut.map((o) => [near, o, "", 5]), [near, 0, "Blink.", 55],
  ...open.map((o) => [here2, o, "", 5]), [here2, 1, "", 130], [here2, 0, "Don’t look away.", 160], ...open.map((o) => [far, o, "", 5]),
];
function blinkFrame([[size, x], lid, words]) {
  const H = 490, tall = 330 * size, foot = size > 1 ? 565 : 300 + 62 * size, half = 204 * lid, wide = size > 1 ? 480 : x + 60;
  return `<div class="abs" style="inset:0"><img class="abs" src="corridor.webp" style="left:-48px;top:-166px;height:594px">
    ${img("follower", wide - tall * 0.21, foot - tall, tall, `filter:drop-shadow(0 0 ${size > 1 ? 26 : 10}px ${MIST})` + (size > 1 ? "" : " brightness(.92)"))}${size > 1 ? "" : img("back", 96, 206, 250, drop)}</div>
    <svg class="abs" width="960" height="${H}"><path fill="${PAGE}" fill-rule="evenodd" d="M0 0H960V${H}H0Z M6 212Q480 ${212 - half * 2} 954 212Q480 ${212 + half * 2} 6 212Z"/></svg>
    ${lid === 0 ? `<div class="abs" style="left:0;top:${words.length > 8 ? 170 : 160}px;width:960px;text-align:center">${fat(words, words.length > 8 ? 104 : 120, "", 0)}</div>` : words ? text(0, 428, 960, words, `text-align:center;font-weight:700;font-size:38px;text-shadow:0 0 12px ${DEEP},0 3px 0 ${DEEP},0 0 3px ${DEEP}`) : ""}`;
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
async function draw(w, h, body, format) {
  writeFileSync(page, `<!DOCTYPE html><meta charset="utf-8"><style>${css}</style><body style="--w:${w}px;--h:${h}px">${body}`);
  await send("Emulation.setDeviceMetricsOverride", { width: w, height: h, deviceScaleFactor: 1, mobile: false });
  await send("Page.navigate", { url: pathToFileURL(page).href }); await sleep(150);
  await send("Runtime.evaluate", { awaitPromise: true, expression: "document.fonts.load('800 40px Baloo').then(()=>document.fonts.ready).then(()=>Promise.all([...document.images].map(i=>i.decode().catch(()=>{}))))" }); await sleep(120);
  return Buffer.from((await send("Page.captureScreenshot", format === "jpg" ? { format: "jpeg", quality: 92 } : { format: "png" })).data, "base64");
}
for (const [name, [w, h, format, body]] of Object.entries(pictures)) {
  if (!name.includes(want)) continue;
  seed = 7;
  if (format !== "gif") { writeFileSync(join(here, `${name}.${format}`), await draw(w, h, body(), format)); continue; }
  const dir = join(here, "frames"); mkdirSync(dir, { recursive: true });
  rmSync(dir, { recursive: true, force: true }); mkdirSync(dir);
  for (const [i, f] of blinkFrames.entries()) { seed = 7; writeFileSync(join(dir, `${String(i).padStart(2, "0")}-${f[3]}.png`), await draw(w, h, blinkFrame(f), "png")); }
}
await send("Browser.close"); app.kill(); rmSync(page); await sleep(300); try { rmSync(profile, { recursive: true, force: true }); } catch {}
process.exit();
