---
name: environment-composition
description: Use before adding, moving or removing props, plants, houses or decoration in Don't Look Away, and when Khaled wants a place richer, more alive or less empty, or says that it is crowded, repetitive, random or looks machine-made.
---

# Environment composition

Rich means more to discover, not more things. Every group of things answers one question: who was here, and what happened?

## 1. Look first

1. `bash tools/world/run.sh 'Map.Look("before", "x,z;x,z;x,z", "0,90,180,270")'` with three points on the way. Open `builds/check/look-before.png`. If the Editor is closed or not yours, use the newest `builds/check/look-*.png` and say so.
2. For each view write down: the big thing, the place where the eye rests, and what appears twice.
3. Read the place in `docs/map.md`. It already has small stories, for example eight plates and nobody there. Build a missing one before you invent a new one.

## 2. Plan groups, not objects

Every addition is a row in this table. A row without a sentence or without a last cell is not built.

| Where (x, z) | The sentence it tells | One big, two or three middle, a few small | It leans on or belongs to | Hides you? | What is taken away or stays empty for it |
|---|---|---|---|---|---|

Good sentence: "Somebody packed in a hurry": an open chest, two bags, one shoe on the way to the road. Bad sentence: "decoration at the house".

- **At most three new groups for a place in one round.** Then look again.
- **Every house is different.** Give a thing to one house because of who lives there. If the same set stands at two houses, one of them goes.
- **A repeated thing needs a reason to be in a row:** a fence, graves, a washing line. Then break the row once: one leans, one is missing, one is bigger. Otherwise the same object appears at most twice in one view.
- **Uneven distances.** Full corners, empty middle. About a third of every picture stays quiet: ground, sky or a plain wall.
- **Life is movement:** one or two slow things in a view (cloth, swing, water, smoke) do more than twenty objects.
- **Orange is not decoration.** It means home, prize or way out, and it stays under 5% of the picture. More of it makes the bus and the houses weaker. For all colors use `art-director`.

## 3. Protect the game

- Things on the layer `Cover` are 1.3 m or higher and really hide you. Decoration is under 0.5 m, or it hangs, or it is clearly thin. Whatever is in between gets a decision, and the hiding numbers get measured again with `stealth-design`.
- The middle of the market, the ways, and the line of sight to the bus near x 0 stay free.
- The place is built by its file in `tools/world/`. Change the file, not the scene, or the next build throws your work away.

## 4. Check

1. `Map.Logic()` and `Map.Check()` stay good: nothing floats, sticks in something else or blocks a door.
2. Take the same views again and put them beside the first ones. Shrink them to a quarter in your mind: do you find the hero, the way and the goal within a second? If a new group is the first thing you see, it is too loud.
3. Take one thing away in every round, and say which.

## Result

The table, the two pictures, what was taken away, and the shade numbers before and after if anything on `Cover` changed.
