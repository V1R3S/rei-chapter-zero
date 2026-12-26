# Beyond Chapter Zero trailer

The jam wants 30 to 90 seconds, with gameplay and concept footage labeled.

## Plan

New on 2026-12-24, changed on 2026-12-25 (the feather is gone, so its beat has a proposal for a new one) and on 2026-12-26 for the game as it is now: the glide is gone, and the gorge, the cave and the ending have new beats. These are proposals too. The last gameplay beat shows how the game ends: Khaled says if the trailer may. Not filmed yet. The music is in the game since the same day; cut the film to it once Khaled has listened to it and likes it.

| Time | What we see | Label |
|---|---|---|
| 0 to 6 s | The village at night, all windows lit. Far below, the bus switches on its light | Gameplay |
| 6 to 16 s | The green light comes down the street. The rabbit waits behind the logs, runs, is seen. Red. A window goes dark, and one of eight lanterns in the corner goes out | Gameplay |
| 16 to 20 s | White lines on dark teal: a hand puts a toy rabbit on a stair and does not come back | Concept |
| 20 to 34 s | **Proposal:** the high grass and its scarecrows. The rabbit stands still in the grass while the green light passes over it. Two dark bars close in, the view turns around, and something stands there. The bars open, the rabbit runs. One look back: one of the scarecrows was not there before | Gameplay |
| 34 to 40 s | **Proposal:** the gorge, without a cut. The rabbit runs along a narrow walkway of loose slabs, high over the mist. Every slab cracks under its feet and drops behind it. It must not stop, also not to look back | Gameplay |
| 40 to 50 s | **Proposal:** the cave. Three tall dark figures stand side by side, and the rabbit runs past them. It looks back: nothing. Looks back again: one of them stands right there. All sound stops | Gameplay |
| 50 to 54 s | White lines: eight seats, one of them empty | Concept |
| 54 to 64 s | **Proposal:** the road. The bus honks, the last run, the throw into the bus. Steps come up to the door behind the rabbit. In the bus the empty seat is taken: what follows the rabbit sits there, and nobody looks at it. Last picture: the rabbit at the back window turns its head | Gameplay |
| 64 to 70 s | White lines: the bus leaves the tunnel, and what lies behind it. "Beyond Chapter Zero" | Concept |
| 70 to 80 s | Name and link, long enough to read twice | None |

**How to film it:** `await Player.Run("photo1")` to `"photo5"` play each place without clock, lives and the card, so every take can be repeated exactly. `await Player.Run("bus5")` plays the last metres and the drive out with five lights left, so there are empty seats. The two-second moment with the dark bars plays by itself, once in a game, the first time you stop or hide in the high grass. Real players look better than the virtual one in the cave, because only people really hesitate.

## What the two references do

- **Escaped Chasm Preview** by Temmie Chang (`trailer-escaped-chasm.jpg`, https://www.youtube.com/watch?v=f9X5MfNy3sk, 72 seconds). Most of it is the real game, all in blue. Three drawn moments of a few seconds break it: white lines on black around second 28 and again around second 51, and a burst of red and orange around second 35. Then the screen goes black, and the title stays for the last ten seconds. Copy this structure. Line drawings, silhouettes and flat shapes can be animated with code.
- **Dweller's Empty Path** by Temmie Chang (`trailer-dwellers-empty-path.jpg`, https://www.youtube.com/watch?v=QrwxUqSQTxA, 90 seconds). It opens with about 30 seconds of drawn animation. After that it keeps switching: a few seconds of the real game, always in green, then a drawn scene, again and again. Every drawn scene has its own colors: cyan and purple, orange and cream, warm red, brown. Take the switching and the new colors for every scene. Do not try this much character animation: a professional animator drew it, and code will look stiff next to it.
- In both trailers the real game keeps one palette, blue in the first and green in the second. That is why every drawn scene feels like a surprise.
