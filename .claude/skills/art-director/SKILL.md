---
name: art-director
description: Use before choosing a color, material, shape, light, effect, font or model for Don't Look Away, when a new asset arrives, and when something should stand out, look nicer or fit better to the rest. Keeps the look consistent. Judging finished pictures is look-check.
---

# Art director

One rainy night, one hand. `docs/art-bible.md` decides the look and `art/palette.json` the colors. This page says how to use them when a new wish arrives.

## A color is a word

| Color | Says | Only for |
|---|---|---|
| Gold `gold` | Goal and way | The beam over the bus (thin and calm), the exit of the cave |
| Warm `accent` | Somebody lives here | Windows and lanterns: the softer sisters of the gold. They lead the way |
| Pale green `search` | The giant is searching | Its lamp, beam and spot. Nothing else is this green or this bright |
| Glowing red `seen` | It sees you | The same light, while it sees you |
| Ivory cloth `hero` | This is you | The hero. Its scarf is dark crimson `scarf` and never glows |
| Dark teal and blue | The wet night | Everything else. Moss and grass are dark and bluish, never pale |

Every color comes from `art/palette.json`, or from this table for the light. When you name a color, write its name from the file. A color without a name there does not exist. If nothing fits, that is a decision for Khaled: show the best answer with our colors first, then the new color, its meaning and its price.

## When something has to stand out

Go down this list and stop at the first step that is enough. Say which step you used.

1. Quiet what is around it: take things away, make the ground behind it plain.
2. Contrast of light and dark with palette colors, for example `wall` in front of `cliff`.
3. Shape: a clear outline against sky or mist, different from its neighbours.
4. Place: at the end of a path, a rail or a row.
5. Movement, slow and only there.
6. Light: a lantern or a window that has a reason. Between the lights it stays dark.

A lantern is a `Glow` (the shader shows the eight nearest), warm, small, and on wet stone it leaves only a short soft smear. It is never pale green, so nobody takes it for the giant's spot. In the night of Chapter Zero only the giant's light has shadows. The desert of stage 2 has a low sun that throws shadows too (`docs/stage-2.md`).

In each view one thing wins. Ask what it wins against: near the end, nothing may compete with the bus.

## A new model or texture

Put it beside the hero and one house in the same picture, from the normal camera. It belongs if you can say yes to all:

- **Shape:** thick, a little crooked, designed by hand, and you know it as a black outline. Not a box with a lid.
- **Size:** right beside a hero of 1 m.
- **Surface:** one of the materials of `docs/art-bible.md` (a layer in `tools/blender/kit.py`, `mat=`), never one flat color. Round wood wears bark, never planks. Stone under the open sky is wet and glints a little, wood, cloth and grass are mostly matte. "Everything wet and shiny" is no longer wanted: a reflection never competes with a light that means something, and no lamp or window lies on the ground as a line. Our own models have no texture of their own.
- **A model of another maker** keeps the picture its maker painted (`tools/blender/foreign.py`), and our shader lays wetness, moss, lamps and mist over it. Take the best-looking one. Allowed: CC0, CC BY, CC BY-NC. Not allowed: NoDerivatives, "Editorial", no clear license, or a license that forbids passing the files on. It replaces the look of a thing that already stands there, or stands where nobody can go: it never adds cover.
- **Detail:** the same amount as its neighbours. A detailed thing between simple ones looks wrong, even when it is prettier.
- **Color:** palette names only.
- **Repaired:** where it fits, it shows a mend: a staple, an odd plank, a patch, a stitch.
- **Reason:** it belongs to this place and its story in `docs/map.md`.

Something fails: fix the thing, not the art bible. Then `docs/asset-log.csv`. A model of another maker is also credited in `LICENSE-ASSETS.md`, the README, the credits in the game (`Texts.cs`), the website and `submission/credits-to-paste.md`.

## Five places, one world

Each place has its own ground, main shape and fog, so you know it from one small picture. The hero, the giant's light, the gold, the rain and the materials never change. For a new place write one line first: "You know it by ...".

## Result

What the thing says, the palette names, the step that made it stand out, and one picture beside its neighbours. After it is built, `look-check` gives the independent opinion.
