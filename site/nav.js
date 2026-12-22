// The navigation bar: opens the big menu, glides the highlight, and marks where you are.
const button = document.querySelector(".menu-button");
const menu = document.querySelector(".menu");
const links = document.querySelector(".links");
const glide = document.querySelector(".glide");
const items = [...links.querySelectorAll("[data-for]")];

function setOpen(open) {
  button.setAttribute("aria-expanded", open);
  menu.classList.toggle("open", open);
}
button.addEventListener("click", () => setOpen(!menu.classList.contains("open")));
menu.addEventListener("click", (event) => { if (event.target.closest("a")) setOpen(false); });
document.addEventListener("click", (event) => { if (!event.target.closest("nav")) setOpen(false); });
document.addEventListener("keydown", (event) => {
  if (event.key === "Escape" && menu.classList.contains("open")) { setOpen(false); button.focus(); }
});
document.querySelector("nav").addEventListener("focusout", (event) => {
  if (event.relatedTarget && !event.relatedTarget.closest("nav")) setOpen(false);
});

// The highlight moves to whichever link the mouse or keyboard is on.
function moveGlide(item) {
  glide.style.width = item.offsetWidth + "px";
  glide.style.translate = item.offsetLeft + "px 0";
  glide.style.opacity = 1;
}
for (const item of items) {
  item.addEventListener("pointerenter", () => moveGlide(item));
  item.addEventListener("focus", () => moveGlide(item));
}
links.addEventListener("pointerleave", () => { glide.style.opacity = 0; });
links.addEventListener("focusout", () => { glide.style.opacity = 0; });

// The section just under the bar decides which link is underlined.
const sections = [...document.querySelectorAll("main section[id]")];
function markCurrent() {
  const atEnd = innerHeight + scrollY >= document.documentElement.scrollHeight - 2;
  const passed = sections.filter((s) => s.getBoundingClientRect().top < 140);
  const current = atEnd ? sections.at(-1) : passed.at(-1);
  for (const item of items) {
    if (current && item.dataset.for.split(" ").includes(current.id)) item.setAttribute("aria-current", "true");
    else item.removeAttribute("aria-current");
  }
}
addEventListener("scroll", markCurrent, { passive: true });
addEventListener("resize", () => { glide.style.opacity = 0; markCurrent(); });
markCurrent();
