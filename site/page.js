// Small touches for the page: the red brushstroke in the menu, things arriving as you scroll, and a pointless boat.
const calm = matchMedia("(prefers-reduced-motion: reduce)");

// ---- The brushstroke sits under the page part you are in, and glides to the link you point at.
const nav = document.querySelector("nav");
const brush = nav.querySelector(".brush");
const links = [...nav.querySelectorAll("a")];
const parts = [...document.querySelectorAll("#top, main > section[id]")];

function moveBrush(link) {
  brush.style.width = link.offsetWidth + 10 + "px";
  brush.style.translate = link.offsetLeft - 5 + "px 0";
}
const restBrush = () => moveBrush(nav.querySelector("[aria-current]"));

function onScroll() {
  document.body.classList.toggle("scrolled", scrollY > 40);
  if (!parts.length) return;
  const here = parts.filter((part) => part.getBoundingClientRect().top < 160).at(-1) || parts[0];
  const link = links.find((a) => a.dataset.for?.split(" ").includes(here.id));
  if (link.hasAttribute("aria-current")) return;
  links.forEach((a) => a.removeAttribute("aria-current"));
  link.setAttribute("aria-current", "true");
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

// The lake waits for its picture, so a slow connection still sees it being painted.
const lake = document.querySelector(".lake");
if (lake && !lake.complete) {
  lake.style.animationPlayState = "paused";
  const paint = () => (lake.style.animationPlayState = "");
  lake.addEventListener("load", paint, { once: true });
  lake.addEventListener("error", paint, { once: true });
}

// ---- "Fold here" is a toy that does nothing useful, and says so. The pencil sketch becomes a paper boat,
// which sails off along the line below.
const sketch = document.querySelector(".sketch");
const remark = document.querySelector(".idle");
const remarks = ["1 boat folded. Nothing happened.", "2 boats folded. Still nothing.", "3 boats folded. There is no prize."];
let folded = 0;
sketch?.addEventListener("click", async () => {
  if (sketch.classList.contains("folded")) return;
  sketch.classList.add("folded");
  await new Promise((done) => setTimeout(done, 1000));
  remark.textContent = remarks[folded++] ?? `${folded} boats folded. Honestly, impressive.`;
  if (calm.matches) return sketch.classList.remove("folded");

  const drawn = sketch.querySelector(".boat");
  const sea = document.querySelector(".sea");
  const water = document.querySelector(".hero .strip").getBoundingClientRect().top;
  const from = drawn.getBoundingClientRect();
  const page = sea.getBoundingClientRect();

  const boat = document.createElement("div");
  boat.className = "sailing";
  boat.append(drawn.cloneNode(true));
  boat.style.cssText = `left:${from.left - page.left}px; top:${from.top - page.top}px; width:${from.width}px`;
  sea.append(boat);
  sketch.classList.remove("folded");

  // The hull touches the line when its lowest point (75% down the drawing) reaches it.
  const drop = water - (from.top + from.height * 0.75) + 3;
  const away = page.right - from.left + 40;
  await boat.animate(
    [
      { translate: "0 0", easing: "cubic-bezier(.5, 0, .3, 1)" },
      { translate: `${from.width * 0.15}px ${drop}px`, offset: 0.14, easing: "cubic-bezier(.4, 0, .7, .8)" },
      { translate: `${away}px ${drop}px` },
    ],
    { duration: 5000 + away * 4, fill: "forwards" },
  ).finished;
  boat.remove();
});
