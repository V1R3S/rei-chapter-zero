---
name: art-director
description: Use before choosing a color, material, shape, light, effect, font or model for Don't Look Away, when a new asset arrives, and when something should stand out, look nicer or fit better to the rest. Keeps the look consistent. Judging finished pictures is look-check.
---

# Art director

One night, one hand. `docs/art-bible.md` decides the look and `art/palette.json` the colors. This page says how to use them when a new wish arrives.

## A color is a word

| Color | Says | Only for |
|---|---|---|
| Orange `accent` | Home, prize, way out | Windows, the bus, the bus signs. Under 5% of the picture |
| Pale green `#d2fbe8` | The giant is searching | Its lamp, beam and spot |
| Red `#ff4d6d` | It sees you | The same light, while it sees you |
| Cream `hero` | This is you | The hero. Nothing else is this light |
| Pale purple `hero2` | Still you, softer | The hero. In small spots also cloth and water, never close to the way |
| All violets and blues | The quiet night | Everything else |

Every color comes from `art/palette.json`, or from this table for the light. When you name a color, write its name from the file. A color without a name there does not exist. If nothing fits, that is a decision for Khaled: show the best answer with our colors first, then the new color, its meaning and its price.

## When something has to stand out

Go down this list and stop at the first step that is enough. Say which step you used.

1. Quiet what is around it: take things away, make the ground behind it plain.
2. Contrast of light and dark with palette colors, for example `wall` in front of `cliff`.
3. Shape: a clear outline against sky or mist, different from its neighbours.
4. Place: at the end of a path, a rail or a row.
5. Movement, slow and only there.
6. Light that is already there: the moon, the giant's beam, a window that has a reason.

A new lamp is not on the list. If Khaled asks for a light, paint it: a glowing surface in a palette color, like the windows, small and without a pool on the ground, so nobody takes it for the giant's spot. Only the giant's light has shadows, and at most two more real lights are allowed, near the hero.

In each view one thing wins. Ask what it wins against: near the end, nothing may compete with the bus.

## A new model or texture

Put it beside the hero and one house in the same picture, from the normal camera. It belongs if you can say yes to all:

- **Shape:** big, round, a little crooked, and you know it as a black outline. No parts thinner than about 8 cm.
- **Size:** right beside a hero of 1 m.
- **Surface:** matte, three steps of light, no painted shadows, no shine, no photo texture.
- **Detail:** the same amount as its neighbours. A detailed thing between simple ones looks wrong, even when it is prettier.
- **Color:** palette names only.
- **Reason:** it belongs to this place and its story in `docs/map.md`.

Something fails: fix the thing, not the art bible. Then `docs/asset-log.csv`.

## Five places, one world

Each place has its own ground, main shape and fog, so you know it from one small picture. The hero, the light, the orange, the outline style and the surface never change. For a new place write one line first: "You know it by ...".

At gate 2 everything is cubes. Decide colors, sizes and outlines there, and leave the surface for gate 3 and 4.

## Result

What the thing says, the palette names, the step that made it stand out, and one picture beside its neighbours. After it is built, `look-check` gives the independent opinion.
