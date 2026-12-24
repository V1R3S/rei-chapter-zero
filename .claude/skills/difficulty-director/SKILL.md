---
name: difficulty-director
description: Use when judging or changing how hard Don't Look Away is, the order or the tension of the five places, speeds, catch times, distances or the help after a catch, and when Khaled says that something is too easy, too hard, or should get harder.
---

# Difficulty director

Harder means that the player combines more things they already know, with less time to think. It does not mean bigger numbers.

## 1. Fill the sheet before you touch a number

One row for each place. Mark every value **m** (measured), **p** (planned in `docs/game-design.md`) or **?** (unknown).

| Place | New thing to learn | Dangers at the same time | Longest open stretch, m and s | Metres between hiding places | Time to think before something forces you | A mistake costs | Virtual player, s | Catches, only from people |
|---|---|---|---|---|---|---|---|---|

Open stretches and distances come from `stealth-design`, times from `playtest-reviewer`. Nobody knows the last column before people have played.

**If the thing you want to tune is not built or has not been played, do not change its number.** Leave the planned value, write what should be tested first, and which result would make you change it. A guess that replaces another guess is no progress.

## 2. Compare with the curve we want

| Place | Tension | Job |
|---|---|---|
| Village | Rises slowly | Learn two things, one after the other: first that dark is safe, then at the broken bridge the throw |
| High grass | High | The follower. Now hiding has a price |
| Gorge | Low, on purpose | Breathe, glide, look. Leave this dip in |
| Cave | High, quiet | Only the follower, nowhere to hide |
| Road | Highest | Both, and hiding places that move |
| Last 40 m | Peak | Only running. Looks impossible, is not |

Look for these mistakes:

- Two new things meet the player at the same moment, or the second one comes before the first was used twice.
- A thing is tested before it was met in safety.
- More than two tense parts follow each other without rest.
- A place does not ask for more than the one before it, apart from the gorge.
- Losing lives makes the next part harder, so a weak start can never be saved.

## 3. Change one knob, the cheapest first

1. What the light looks at, how long it holds, and how fast it moves in this place.
2. Where and when the follower starts.
3. Cover: move it, then take some away, then add some.
4. Length of the open stretches and the gaps. Since the slower throw of 2026-12-25 (8.0 m/s, 1.35 m high): a gap is easy up to 4.2 m and hard from 5.2 m on, and a throw on flat ground lands after about 5.8 m (computed, measure before you rely on it). A ledge is easy up to 1.0 m and impossible from 1.3 m on.
5. The place itself.

**These stay the same in all places,** because the player has learned them: run, throw, dark is safe, looking stops the follower. Two numbers have a base and a value for each place, and that is on purpose: the light catches after 0.5 s times the patience of the place (village 1 s, high grass 0.9, gorge 0.8, road 0.6), and the follower walks 4.5 m/s (4.0 in the grass, 5.6 in the cave). The hero runs 5.4 m/s. Hero, follower and `LightSettings.pace` hang together: change one, and the others have to move with it, or the measured ways are no longer fair. A rule that quietly changes feels like cheating. The help after three catches (15% slower) stays invisible.

Put the number into its settings asset and into the table in `docs/game-design.md`. Then measure the same row again.

## 4. What people tell us

Notes go into `docs/playtests/`. With at least five new players, start with these limits:

- One place has more than half of all catches: too hard, or it was not explained.
- Nobody is ever caught in the village, the grass or the road: too easy.
- Somebody is caught three times at the same spot: look at that spot, not at the numbers.
- Two or more stop playing in the same place: fix it before anything else.

## Result

The sheet, the one or two biggest breaks in the curve, one change (or the test that is missing), and the result that would prove you wrong.
