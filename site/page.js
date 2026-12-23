// Small touches for the page: the red brushstroke in the menu, the wobbling logo, the eye, and things arriving as you scroll.
const calm = matchMedia("(prefers-reduced-motion: reduce)");

// ---- The brushstroke sits under the page part you are in, and glides to the link you point at.
const nav = document.querySelector("nav");
const brush = nav.querySelector(".brush");
const links = [...nav.querySelectorAll("a")];
const parts = [...document.querySelectorAll("#top, main > section[id]")];

function moveBrush(link) {
  brush.classList.toggle("away", !link); // at the top of the page no part is underlined
  if (!link) return;
  brush.style.width = link.offsetWidth + 10 + "px";
  brush.style.translate = link.offsetLeft - 5 + "px 0";
}
const restBrush = () => moveBrush(nav.querySelector("[aria-current]"));

function onScroll() {
  document.body.classList.toggle("scrolled", scrollY > 40);
  if (!parts.length) return;
  const here = parts.filter((part) => part.getBoundingClientRect().top < 160).at(-1) || parts[0];
  const link = links.find((a) => a.dataset.for?.split(" ").includes(here.id));
  if (link === links.find((a) => a.hasAttribute("aria-current"))) return;
  links.forEach((a) => a.removeAttribute("aria-current"));
  link?.setAttribute("aria-current", "true");
  restBrush();
}
for (const link of links) {
  link.addEventListener("pointerenter", () => moveBrush(link));
  link.addEventListener("focus", () => moveBrush(link));
}
nav.addEventListener("pointerleave", restBrush);
nav.addEventListener("focusout", restBrush);
addEventListener("scroll", onScroll, { passive: true });
addEventListener("resize", restBrush);
document.fonts.ready.then(restBrush);
onScroll();
restBrush();
// Let it land first, then allow it to glide.
requestAnimationFrame(() => requestAnimationFrame(() => brush.classList.add("ready")));

// ---- The logo is soft like jelly: slow waves run through it and bend its lines. Every point of the drawing is moved
// by the same waves, so the words bend together and no gap can open between them. No filter, so it is quick in every browser.
const logo = document.querySelector(".logo svg");
if (logo) {
  const WAVE = 2.2; // how far a point moves, in units of the drawing (840 wide)
  const lines = [...logo.querySelectorAll("path")].map((path) => {
    const still = path.getAttribute("d");
    const letters = still.match(/[MLCZ]/g);
    return { path, still, letters, spots: still.match(/-?[\d.]+/g).map(Number) };
  });
  const amount = { M: 1, L: 1, C: 3, Z: 0 }; // points after each letter
  let frame = 0;
  let begin = 0;

  function bend(now) {
    begin ||= now;
    const t = (now - begin) / 1000;
    const size = WAVE * Math.min(t / 1.5, 1); // starts from the still drawing
    for (const { path, letters, spots } of lines) {
      let d = "";
      let i = 0;
      for (const letter of letters) {
        d += letter;
        for (let n = amount[letter]; n > 0; n--) {
          const x = spots[i++];
          const y = spots[i++];
          const right = x + size * (Math.sin(y * 0.021 + t * 1.8) + 0.6 * Math.sin(x * 0.017 - y * 0.012 + t * 2.4));
          const down = y + size * (Math.sin(x * 0.016 - t * 2) + 0.6 * Math.sin(x * 0.011 + y * 0.024 + t * 1.5));
          d += right.toFixed(1) + " " + down.toFixed(1) + " ";
        }
      }
      path.setAttribute("d", d);
    }
    frame = requestAnimationFrame(bend);
  }

  // It rests while nobody can see it, and stays still for people who ask for less motion.
  let visible = false;
  function wobble() {
    const go = visible && !calm.matches;
    if (go && !frame) frame = requestAnimationFrame(bend);
    if (go || !frame) return;
    cancelAnimationFrame(frame);
    frame = 0;
    if (calm.matches) {
      begin = 0;
      for (const { path, still } of lines) path.setAttribute("d", still);
    }
  }
  new IntersectionObserver(([entry]) => {
    visible = entry.isIntersecting;
    wobble();
  }).observe(logo);
  calm.addEventListener("change", wobble);
}

// ---- The eye opens once. Only its lids move: the picture behind them keeps its shape. Meanwhile the giant's light
// searches the ground, almost finds the hero, and stops where the drawing has it.
const eye = document.querySelector(".eye");
if (eye && !calm.matches && !document.documentElement.classList.contains("back")) {
  const lens = eye.querySelector("#lens");
  const open = lens.getAttribute("d");
  const [beam, spot, lamp] = [".beam", ".spot", ".lamp"].map((part) => eye.querySelector(part));
  const MIDDLE = 313; // height of the corners of the eye
  const START = 0.3, OPENING = 1.1, SEARCH = 2.4; // seconds
  // Where the light is on the ground: [share of the search, place]. The last place is the drawn one.
  const STOPS = [[0, 60], [0.55, 345], [0.68, 345], [1, 311]];

  const lids = (share) => {
    let n = 0;
    return open.replace(/-?[\d.]+/g, (number) => (n++ % 2 ? (MIDDLE + (number - MIDDLE) * share).toFixed(1) : number));
  };
  const soft = (x) => x * x * (3 - 2 * x);
  function light(share) {
    const next = Math.max(1, STOPS.findIndex(([at]) => at >= share));
    const [[from, a], [to, b]] = [STOPS[next - 1], STOPS[next]];
    const x = a + (b - a) * soft((share - from) / (to - from));
    spot.setAttribute("cx", x);
    beam.setAttribute("d", `M566 186 ${x - 121} 470 ${x + 121} 520 604 200Z`);
    lamp.setAttribute("cx", 584 + (x - 311) / 40); // the lamp looks where the light goes
  }

  lens.setAttribute("d", lids(0.02));
  light(0);
  let began = 0;
  requestAnimationFrame(function wake(now) {
    began ||= now;
    const t = (now - began) / 1000 - START;
    const x = Math.min(Math.max(t / OPENING, 0), 1) ** 1.4 - 1; // starts gently
    lens.setAttribute("d", x < 0 ? lids(Math.max(0.02, 1 + 2.2 * x ** 3 + 1.2 * x ** 2)) : open); // a little too wide, then right
    light(Math.min(Math.max(t / SEARCH, 0), 1));
    if (t < SEARCH) requestAnimationFrame(wake);
  });
}

// ---- The dark figure in the hills follows the rule of the game: it comes closer, but never while you look at it.
// Your pointer is where you look. Once it has come all the way it waits, sinks into the ground and starts again far away.
const follower = document.querySelector(".follower");
if (follower) {
  const hills = follower.closest("svg");
  const NEAR = 170; // pixels: a pointer closer than this counts as looking
  const WALK = 16, WAIT = 4, SINK = 1; // seconds
  let time = 0, before = 0, frame = 0, visible = false;
  let look = { x: -9999, y: -9999 };

  function place() {
    const way = Math.min(time / WALK, 1);
    const sink = Math.max(0, time - WALK - WAIT) / SINK;
    const rise = Math.max(0, 1 - time / SINK);
    const size = 0.5 + 0.75 * way;
    const step = way < 1 ? Math.sin(time * 5) : 0;
    const x = 770 + 35 * way;
    const y = 226 + 54 * way - Math.abs(step) * 5 * size + (sink + rise) * 130;
    follower.setAttribute("style", `transform: translate(${x}px, ${y}px) rotate(${step * 3}deg) scale(${size})`);
  }
  function creep(now) {
    const passed = Math.min((now - before) / 1000, 0.1);
    before = now;
    const box = follower.getBoundingClientRect();
    const away = Math.hypot(look.x - box.x - box.width / 2, look.y - box.y - box.height / 2);
    if (away > NEAR) {
      time = (time + passed) % (WALK + WAIT + SINK);
      place();
    }
    frame = requestAnimationFrame(creep);
  }
  function follow() {
    cancelAnimationFrame(frame);
    follower.removeAttribute("style");
    if (!visible || calm.matches) return;
    place();
    before = performance.now();
    frame = requestAnimationFrame(creep);
  }
  addEventListener("pointermove", (event) => { if (event.pointerType === "mouse") look = { x: event.clientX, y: event.clientY }; }, { passive: true });
  document.documentElement.addEventListener("pointerleave", () => { look = { x: -9999, y: -9999 }; });
  calm.addEventListener("change", follow);
  new IntersectionObserver(([entry]) => { visible = entry.isIntersecting; follow(); }).observe(hills);
}

// ---- Parts below the opening wait until you reach them, then arrive. How each one moves is in motion.css.
const arrivals = document.querySelectorAll(
  ".log > div, .log li, .pitch, .trailer, .plays > div, .shots, #press > h2, .facts > div, #making, #beyond, .hero ~ footer",
);
if (!calm.matches) {
  const watcher = new IntersectionObserver(
    (entries) => {
      const together = new Map(); // how many neighbours are already arriving, so they take turns
      for (const { isIntersecting, target } of entries) {
        if (!isIntersecting) continue;
        const turn = together.get(target.parentElement) ?? 0;
        together.set(target.parentElement, turn + 1);
        target.style.setProperty("--d", turn * 0.08 + "s");
        target.classList.replace("wait", "in");
        watcher.unobserve(target);
      }
    },
    { rootMargin: "0px 0px -60px 0px" },
  );
  for (const part of arrivals) {
    if (part.getBoundingClientRect().top < innerHeight - 60) continue; // already on screen: leave it alone
    part.classList.add("wait");
    watcher.observe(part);
  }
}
