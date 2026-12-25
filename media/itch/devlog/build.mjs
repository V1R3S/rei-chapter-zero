// Draws the pictures of the devlog posts on itch.io, in the look of the page itself.
//   node media/itch/devlog/build.mjs        all posts
//   node media/itch/devlog/build.mjs 07     only the posts whose folder name contains "07"
// Every post also gets cover.jpg, 1280 x 720, for the field "Cover image" of the post.
// The colors, the letters, the cream frame and the browser that takes the picture come from media/itch/build.mjs, so a new look there is a new look here.
// The pictures inside the frames come from site/assets/devlog/.
import { spawn } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const here = dirname(fileURLToPath(import.meta.url)), itch = join(here, ".."), shots = join(itch, "../../site/assets/devlog");

// ---- What we borrow from the page. That script draws everything as soon as it is loaded, so we read only two parts of it
const source = readFileSync(join(itch, "build.mjs"), "utf8");
function part(from, to) {
  const a = source.indexOf(from), b = source.indexOf(to, a);
  if (a < 0 || b < 0) throw new Error(`media/itch/build.mjs changed: "${a < 0 ? from : to}" is gone. Change the call of part() in media/itch/devlog/build.mjs`);
  return source.slice(a, b);
}
const { css, fat, card, key, text, PANEL, DEEP, MIST, IVORY, NIGHT, crooked } = new Function(part("const PAGE =", "const pictures =") + "return { css, fat, card, key, text, PANEL, DEEP, MIST, IVORY, NIGHT, crooked: (n) => { seed = n; } };")();
const url = (...path) => { const file = join(...path); if (!existsSync(file)) throw new Error("There is no " + file); return pathToFileURL(file).href; };

// ---- The pieces. Each one gets its height on the panel and gives back [drawing, how tall it is]
const W = 1280, LEFT = 32, WIDE = 1216, HALF = 578, RIGHT = LEFT + 638; // the same columns as in 4-five-places.jpg
const shadow = `text-shadow:0 3px 0 ${DEEP}`;
const line = (x, y, w, words, size) => `<div class="abs line" style="left:${x}px;top:${y}px;width:${w}px;text-align:center;white-space:nowrap;font-size:${size}px;line-height:1.12;${shadow}">${words}</div>`;
// A picture from the entry fills the upper part of a card. at: which part stays when it has to be cut (0 left or top, 1 right or bottom). zoom: closer, so that a clock or a line of the test scene is not cut in half
function picture(file, w, h, { at: [ax, ay] = [0.5, 0.5], zoom = 1, shape = 16 / 9 } = {}) {
  const href = url(shots, file + ".jpg"), iw = Math.max(w + 24, (h + 24) * shape) * zoom, ih = iw / shape;
  return `<svg x="-12" y="-12" width="${w + 24}" height="${h + 12}"><image href="${href}" x="${-(iw - w - 24) * ax}" y="${-(ih - h - 24) * ay}" width="${iw}" height="${ih}"/></svg>`;
}
const band = (w, y, h) => `<rect x="-20" y="${y}" width="${w + 40}" height="${h}" fill="${DEEP}"/>`;
const ready = (...files) => files.map((f) => `<img src="${url(shots, f + ".jpg")}" style="display:none">`).join(""); // the browser waits for these before it takes the picture

const title = (number, name, date, size) => (y) => [
  `<div class="abs" style="left:0;top:${y - 4}px;width:${W}px;text-align:center">${fat(name, size)}</div>` +
  `<div class="abs" style="left:0;top:${y + size + 34}px;width:${W}px;height:80px;display:flex;justify-content:center;align-items:center;gap:26px;font-size:44px"><span style="zoom:.84">${key("Devlog " + number, 300)}</span><span>${date}</span></div>`, size + 112];

// One picture over the whole width, one line below it. label: "Before" or "After" in the corner, like the numbers of the five places. tall: for a picture that is not 16 to 9
const wide = (file, words, { label = "", bend = 9, tall = 684, ...cut } = {}) => (y) => {
  const h = tall, all = h + 84;
  return [ready(file) + card(LEFT, y, WIDE, all, picture(file, WIDE, h, cut) + band(WIDE, h, 140), { bend }) +
    (label ? `<div class="abs" style="left:${LEFT + 22}px;top:${y + 20}px;height:70px;padding:0 28px;border-radius:35px;background:${IVORY};color:${NIGHT};border:5px solid ${DEEP};display:grid;place-items:center;font-weight:800;font-size:42px;line-height:1">${label}</div>` : "") +
    line(LEFT, y + h + 19, WIDE, words, 42), all];
};
// Two cards side by side, with a name and one line, exactly like the five places on the page
const pair = (...two) => (y) => {
  let s = "", h = 0;
  two.forEach(([file, name, words, { x = 0, w = HALF, tall = 326, ...cut } = {}], i) => {
    const left = x || (i ? RIGHT : LEFT); h = tall + 124;
    s += ready(file) + card(left, y, w, h, picture(file, w, tall, cut) + band(w, tall, 160), { bend: 9 }) +
      `<div class="abs" style="left:${left}px;top:${y + tall - 20}px;width:${w}px;text-align:center">${fat(name, 74)}</div>` + line(left, y + tall + 62, w, words, 39);
  });
  return [s, h];
};
// Entry 01 has no picture of the game. It is about the name, so it shows the logo
const logo = (words) => (y) => {
  const h = 560, all = h + 84, back = `<rect x="-20" y="-20" width="${WIDE + 40}" height="${all}" fill="${PANEL}"/>${[330, 220].map((r) => `<circle cx="608" cy="270" r="${r}" fill="${MIST}" opacity=".23"/>`).join("")}`;
  return [card(LEFT, y, WIDE, all, back + band(WIDE, h, 140), { bend: 9 }) + `<img class="abs" src="${url(itch, "src/logo.svg")}" style="left:340px;top:${y + 38}px;width:600px;height:484px;object-fit:contain">` + line(LEFT, y + h + 19, WIDE, words, 42), all];
};

// ---- The posts: folder, then file name and pieces of every panel
const closer = { zoom: 1.15, at: [0.5, 0.57] }; // the test scene has a clock at the top and a line of text at the bottom
const whole = { zoom: 0.985, at: [0.5, 0.43], bend: 2 }; // for menus and clocks that touch the edge: the picture just fills a card that is hardly crooked
const low = { zoom: 1.05, at: [0, 1] }; // the numbers for the builders at the top stay out
const feet = { zoom: 1.08, at: [0.4, 1.4] }; // the picture slides up a little, so that the name does not stand on the rabbit's feet
const posts = {
  "00-an-empty-world": {
    "1-title": [title("00", "An empty world", "22 December 2026", 124), wide("00-first-build", "Our first web build. None of this will be in the game.", { shape: 1.6 })],
  },
  "01-finding-the-first-idea": {
    "1-title": [title("01", "Finding the first idea", "22 to 23 December 2026", 108), logo("The new name of the game. Rei is still the name of the team.")],
  },
  "02-fun-with-plain-cubes": {
    "1-title": [title("02", "Fun with plain cubes", "24 December 2026", 112), wide("02-cubes-field", "The high grass in boxes. The white box is you.", low)],
  },
  "03-choosing-the-look": {
    "1-title": [title("03", "Choosing the look", "24 December 2026", 120), wide("03-before", "The village street in plain boxes.", { label: "Before", ...low }), wide("03-after", "The walls to hide behind stand where the boxes stood.", { label: "After", ...low })],
  },
  "04-one-finished-corner": {
    "1-title": [title("04", "One finished corner", "24 December 2026", 116), wide("04-corner", "The market square. A picture from the running game.")],
  },
  "05-start-to-end": {
    "1-title": [title("05", "Start to end", "24 December 2026", 132), wide("05-village", "The village. Here you hide behind houses.")],
    "2-places": [pair(["05-clouds", "The gorge", "Hide in drifting clouds."], ["05-cave", "The cave", "Nowhere to hide here."]), wide("05-road", "What follows you has a body only while you look at it.")],
    "3-before-after": [wide("05-before", "The gorge in plain boxes.", { label: "Before" }), wide("05-gorge", "The same gorge. The rocks you land on did not move.", { label: "After" })],
  },
  "06-polish": {
    "1-title": [title("06", "Polish", "24 December 2026", 140), wide("06-before", "The last metres. The bus is empty.", { label: "Before" }), wide("06-after", "The same spot. Now you see who you run for.", { label: "After" })],
  },
  "07-midnight-rain": {
    "1-title": [title("07", "Midnight Rain", "24 December 2026", 132), wide("07-before", "The street with the washing line, in the old look.", { label: "Before" }), wide("07-after", "Nearly the same spot. Both are from the running game.", { label: "After" })],
    "2-places": [pair(["07-village", "The village", "Wet ground, warm windows."], ["07-gorge", "The gorge", "Clouds to hide in."]), pair(["07-cave", "The cave", "Still nowhere to hide."], ["07-road", "The road", "The beam shows the way."]), wide("07-title", "The title screen on 24 December.", whole)],
  },
  "08-what-khaled-saw": {
    "1-title": [title("08", "What Khaled saw", "24 December 2026", 124), wide("08-street-before", "The first street at 18:20.", { label: "Before" }), wide("08-street-after", "The same street at 20:44, cut a little closer.", { label: "After" })],
    "2-market": [wide("08-market-before", "The market at 18:20.", { label: "Before" }), wide("08-market-after", "The market at 20:44, with goods on the moon stall.", { label: "After" })],
    "3-storm": [wide("08-storm", "The lift in the gorge: a storm that carries you up.")],
  },
  "09-khaleds-35-points": {
    "1-title": [title("09", "Khaled’s 35 points", "25 December 2026", 120), wide("09-last-run", "The last run. The edge of the light is ragged now.")],
    "2-street": [wide("08-street-after", "The first street on the evening of 24 December.", { label: "Before" }), wide("09-street", "The same street, shortly after midnight.", { label: "After", ...whole })],
    "3-gorge": [wide("08-storm", "The lift as a storm.", { label: "Before" }), wide("09-gorge-air", "The lift as rising air: the thin pale lines on the right.", { label: "After" })],
  },
  "10-borrowed-shade": {
    "1-title": [title("10", "Borrowed shade", "25 December 2026", 126), wide("10-title", "The new title. Only the green light and the rain move.", whole)],
    "2-pause": [wide("10-pause-before", "The pause, shortly after midnight.", { label: "Before", ...whole }), wide("10-pause-after", "The pause, about an hour and a half later.", { label: "After", ...whole })],
    "3-desert": [wide("10-caravan", "The caravan. The shadow you walk in is walking too.", closer), pair(["10-market", "The market", "Stand still and you sink.", closer], ["10-storm", "The storm", "The giant is blind. You too.", closer]), pair(["10-clock", "The clock", "Its one hand still ticks.", closer], ["10-stage-2-end", "The ship", "The end of the test scene.", { ...closer, at: [1, 0.57] }])],
  },
  "11-the-first-model-from-tripo": {
    "1-title": [title("11", "The first model from Tripo", "25 December 2026", 94), wide("11-in-game", "From the running game: the rabbit beside the box.")],
    "2-how": [pair(["11-picture", "The picture", "Painted by ChatGPT.", { w: 430, tall: 645, shape: 1024 / 1536 }], ["11-tripo-studio", "The model", "Made from it in Tripo Studio.", { x: 512, w: 736, tall: 645, shape: 1790 / 947, zoom: 1.2, at: [0.614, 0.38] }])],
    "3-before-after": [wide("11-phone-box-before", "Our stand-in, built by a Blender script.", { label: "Before" }), wide("11-phone-box-after", "The model from Tripo. Same spot, same camera.", { label: "After" })],
  },
  "12-thirty-nine-models-from-tripo": {
    "1-title": [title("12", "Thirty-nine models from Tripo", "25 December 2026", 82), wide("12-twelve-of-them", "The rabbit stands beside each model as a measure.", { tall: 499, shape: 1920 / 810, bend: 4 })],
    "2-in-the-game": [wide("12-clock-tower", "The clock tower with the moon face, in the village."), pair(["12-van", "The van", "Open at the back, a bed inside."], ["12-mushrooms", "Mushrooms", "The big ones are from Tripo.", feet])],
    "3-desert": [wide("12-ship", "The tin ship. It stands only in the desert, a scene for the trailer.")],
  },
};

// ---- The cover of every post: itch.io wants 16 to 9, and it cuts a taller picture in half. One card, 1280 x 720:
// the picture of the entry (for a "before and after" the one after), the number in the corner, the name on the dark band below it.
const COVER = 486, chip = (number) => `<div class="abs" style="left:${LEFT + 22}px;top:48px;height:70px;padding:0 28px;border-radius:35px;background:${IVORY};color:${NIGHT};border:5px solid ${DEEP};display:grid;place-items:center;font-weight:800;font-size:42px;line-height:1">Devlog ${number}</div>`;
const named = (name, size) => `<div class="abs" style="left:${LEFT}px;top:${28 + COVER + 14 + (152 - size * 1.5) / 2}px;width:${WIDE}px;text-align:center">${fat(name, size)}</div>`;
const cover = (number, name, size, file, cut = {}) => (y) => [ready(file) + card(LEFT, y, WIDE, 638, picture(file, WIDE, COVER, cut) + band(WIDE, COVER, 200), { bend: 4 }) + chip(number) + named(name, size), 638];
const coverLogo = (number, name, size) => (y) => [card(LEFT, y, WIDE, 638, `<rect x="-20" y="-20" width="${WIDE + 40}" height="700" fill="${PANEL}"/>${[300, 200].map((r) => `<circle cx="608" cy="236" r="${r}" fill="${MIST}" opacity=".23"/>`).join("")}` + band(WIDE, COVER, 200), { bend: 4 }) +
  `<img class="abs" src="${url(itch, "src/logo.svg")}" style="left:365px;top:${y + 24}px;width:550px;height:440px;object-fit:contain">` + chip(number) + named(name, size), 638];
const lower = (ay) => ({ at: [0.5, ay] }); // the card is flatter than the picture: keep the ground, where the rabbit stands
const covers = {
  "00-an-empty-world": cover("00", "An empty world", 100, "00-first-build", { shape: 1.6 }),
  "01-finding-the-first-idea": coverLogo("01", "Finding the first idea", 88),
  "02-fun-with-plain-cubes": cover("02", "Fun with plain cubes", 92, "02-cubes-field", low),
  "03-choosing-the-look": cover("03", "Choosing the look", 98, "03-after", low),
  "04-one-finished-corner": cover("04", "One finished corner", 94, "04-corner", lower(0.9)),
  "05-start-to-end": cover("05", "Start to end", 104, "05-village", lower(0.95)),
  "06-polish": cover("06", "Polish", 108, "06-after"),
  "07-midnight-rain": cover("07", "Midnight Rain", 104, "07-after", lower(0.9)),
  "08-what-khaled-saw": cover("08", "What Khaled saw", 100, "08-street-after", lower(0.95)),
  "09-khaleds-35-points": cover("09", "Khaled’s 35 points", 98, "09-last-run"),
  "10-borrowed-shade": cover("10", "Borrowed shade", 102, "10-caravan", closer),
  "11-the-first-model-from-tripo": cover("11", "The first model from Tripo", 78, "11-phone-box-after"),
  "12-thirty-nine-models-from-tripo": cover("12", "Thirty-nine models from Tripo", 70, "12-twelve-of-them", { shape: 1920 / 810 }),
};
for (const [folder, piece] of Object.entries(covers)) posts[folder].cover = [piece];

// ---- Drawing, with the browser part of the page's script. Its half-finished page lies in a folder of its own
const desk = mkdtempSync(join(tmpdir(), "rei-devlog-")); mkdirSync(join(desk, "src"));
const AsyncFunction = (async () => {}).constructor;
const { draw, send, app, profile, sleep } = await new AsyncFunction("spawn", "existsSync", "writeFileSync", "tmpdir", "join", "pathToFileURL", "here", "css", part("const browser =", "for (const [name") + "return { draw, send, app, profile, sleep };")(
  spawn, existsSync, writeFileSync, tmpdir, join, pathToFileURL, desk, css.replace("url(BalooBhaijaan2.ttf)", `url(${url(itch, "src/BalooBhaijaan2.ttf")})`));
const problems = [], want = process.argv[2] ?? "";
try {
  for (const [folder, panels] of Object.entries(posts)) {
    if (!folder.includes(want)) continue;
    mkdirSync(join(here, folder), { recursive: true });
    for (const [i, [name, pieces]] of Object.entries(panels).entries()) {
      crooked(7 + Number(folder.slice(0, 2)) * 31 + i * 5);
      let y = 28, s = "";
      for (const piece of pieces) { const [html, tall] = piece(y); s += html; y += tall + 54; }
      const file = join(here, folder, name + ".jpg"), jpg = await draw(W, y, s, "jpg");
      writeFileSync(file, jpg);
      // Words that are wider than their card, or a title that touches the edge
      const wideWords = (await send("Runtime.evaluate", { returnByValue: true, expression: `[...document.querySelectorAll(".line")].filter((e) => { const r = document.createRange(); r.selectNodeContents(e); return r.getBoundingClientRect().width > e.clientWidth - 40; }).map((e) => e.textContent).concat([...document.querySelectorAll(".fat")].filter((e) => [...e.querySelectorAll("i")].some((l) => { const r = l.getBoundingClientRect(); return r.left < 24 || r.right > ${W - 24}; }) || e.offsetHeight > parseFloat(getComputedStyle(e).fontSize) * 1.5).map((e) => "title " + e.lastChild.textContent))` })).result.value;
      for (const words of wideWords) problems.push(`${folder}/${name}.jpg: too wide: ${words}`);
      if (jpg.length > 1e6) problems.push(`${folder}/${name}.jpg has more than 1 MB`);
      console.log(`${folder}/${name}.jpg  ${W} x ${y}  ${Math.round(jpg.length / 1000)} KB`);
    }
  }
} finally {
  await send("Browser.close"); app.kill(); await sleep(300);
  for (const folder of [desk, profile]) try { rmSync(folder, { recursive: true, force: true }); } catch {}
}
console.log(problems.length ? "\n" + problems.join("\n") : "\nEvery line fits, every picture is under 1 MB.");
process.exit(problems.length ? 1 : 0);
