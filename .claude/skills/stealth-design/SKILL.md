---
name: stealth-design
description: Use when judging, planning or changing hiding places, cover, shadows, open stretches or what the giant's light can reach in Don't Look Away, and when Khaled says that hiding is too easy, unfair, boring or crowded.
---

# Stealth design

Hiding is a decision, not a wall. A good spot is dark, shows you the next dark spot, and gives you a reason to leave.

## Measure first

Never estimate a shadow from a picture or from the code. The Editor has to be open. Only one session or agent drives it at a time.

| Question | Command from the repo root | Read |
|---|---|---|
| How much ground is dark? Where are the open stretches of each way? | `bash tools/world/run.sh 'Map.Shade("shade-village.png", -34, 56, -12, 116)'` | The text, and `builds/check/shade-village.png`: yellow open, blue dark |
| Is every planned hiding place really dark? | `bash tools/world/run.sh 'Map.Check()'` | "dark for the lamp" |
| Does the camera have room there? | `bash tools/world/run.sh 'Map.Logic()'` | "squeezed" |
| What does the player see from the spot? | `bash tools/world/run.sh 'Map.Look("spot", "x,z", "0,90,180,270")'` | `builds/check/look-spot.png`. Under a roof or a floor add the height to start from: `"x,z,y"` |

The village on 2026-12-23: 23% of the open ground is dark, the safe way is in the open for 68%. `Map.Shade` looks from above, so it skips the ground under roofs: check those spots with `Map.Look`. If the Editor is closed or busy, say so and mark every number as an estimate.

## Every hiding place: five questions

1. Is it dark at the feet, the middle and the head? The game itself only asks if the ground under the feet is dark (`LightSight.IsOpen`), in the middle of the body, so behind a trunk thinner than 0.7 m you count as hidden while your sides are lit. Low cover works only close to it. The shade for a whole hero reaches (height of the thing − 1 m) × distance to the lamp ÷ height of the lamp above you. For 1.3 m that is about 1.3 m at the start and half a metre at the tower.
2. **Does it look like what it is?** Whatever looks like cover must hide, whatever does not hide must not look like cover. The hero is 1 m tall: things on the layer `Cover` are 1.3 m or higher, decoration stays under 0.5 m. List every object that breaks this. A model of another maker never adds cover: it replaces the look of a thing whose block already stands there, or it stands where nobody can go.
3. From inside, can you see the spot of the light and the next dark place?
4. Does the camera stay at least 5 m behind the hero?
5. What makes you leave? Where the follower is active, it gains 4.5 m every second (4.0 in the high grass) and starts 15 m behind you: three seconds. In the village only the wish to go on does it, so the spots there must be further apart.

## Every open stretch: one row

| From, to | Metres | Seconds: metres ÷ 5.4, plus 0.35 for each throw | Free time the light gives | Wait before it | Verdict |
|---|---|---|---|---|---|

Fair means: free time is longer than the crossing, nobody waits more than 3 s, and the first crossing of the game is always safe. As long as the light does not run in the scene, write "needs the light" in the last three columns. A guess there is worse than an empty cell.

**Too easy** looks like this: one way is dark nearly all the time, two dark places are closer than 8 m, or the light never looks at a spot. **Unfair** looks like this: you are caught by something you could not see from the last dark place.

## Fix in this order

1. The points the light looks at, and how long it holds there. This costs nothing to undo.
2. Move or turn one thing that already stands there.
3. Take cover away.
4. Add cover. Khaled found the first village too crowded and too easy to hide in, so this comes last.

After each change run `Map.Shade` and `Map.Check` again and give the numbers before and after.

Each place hides you in its own way, and a new spot has to follow it: village behind things, grass inside it while standing still, gorge behind what stands on the islands (nothing hides you in the air), cave nowhere, road beside rolling wagons.

## Result

The table of open stretches, the hiding places that fail a question, at most three changes in the order above, and one line on what was not measured.
