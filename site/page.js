// Small touches for the page: the red brushstroke in the menu, and the paper boat.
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

// ---- "Fold here": the pencil sketch becomes a paper boat, which sails off along the line below.
const sketch = document.querySelector(".sketch");
sketch?.addEventListener("click", async () => {
  if (sketch.classList.contains("folded")) return;
  sketch.classList.add("folded");
  if (calm.matches) return;
  await new Promise((done) => setTimeout(done, 1000));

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
