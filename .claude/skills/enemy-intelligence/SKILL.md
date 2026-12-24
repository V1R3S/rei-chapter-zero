---
name: enemy-intelligence
description: Use when designing, building or changing what the giant's light or the follower does in Don't Look Away - searching, suspicion, pursuit, losing the player, giving up - and when one of them feels dumb, unfair, random or too simple.
---

# Enemy intelligence

An enemy is smart when the player can say afterwards why it did that. So it has to be readable, predictable and possible to trick. Surprise comes from the place, not from cheating.

The states of today are in `docs/tech-spec.md` ("The light, state by state", "The follower, state by state"). Start from them. For the code itself use `game-ai`.

## Fill in one row for every state

| State | What it knows | What it does | What the player sees | What the player hears | How the player gets out | Ends when |
|---|---|---|---|---|---|---|

No empty cell. A state that the player can neither see nor hear does not exist for them: join it with another one.

A light that hunts better has this shape: **search → suspicious → seen → lost you → search.** "Lost you" is where it feels smart: it stays on the last place it saw you, sweeps the way you were running, looks at the edges of the nearest cover, and goes back to its points.

## What it may know

- Only what it saw: the last place, the direction and speed there, and the time. After it lost you, it never reads the hero's real position. In code, only the sight test touches the hero. Everything else gets the last seen place.
- Dark is always safe. The light may stop right in front of your hiding place. It may not reach inside.
- The follower knows your trail and if it is seen. Nothing else.

## Limits that keep it fair

- The player gets 0.5 s in the light, times the patience of the place: 1 s in the village, 0.9 in the high grass, 0.8 in the gorge, 0.6 on the road. A warning counts inside this time, so it comes within the first 0.2 s (times the same patience) and must be seen and heard at once. All states outside this half second last at least 0.3 s.
- Going into a state and out of it have different limits, so nothing flickers.
- The hero runs 5.4 m/s. Whatever hunts is slower, today 4.6 m/s at most: the light follows somebody it sees at 4.5 m/s, and in the last sprint it comes at 4.6 m/s when you stop. One exception, decided on 2026-12-24: in the cave the follower walks a little faster than the hero (5.6 m/s), because there it is the only danger and looking back stops it.
- Every movement starts and stops softly. The giant never walks, and nothing appears or jumps inside the picture.
- **Count the price at the follower.** The two dangers work together: each second the light keeps you in the dark brings the follower 4.5 m closer (4.0 in the high grass), and it starts at 15 m (in the cave 10.5 m). After a catch it always starts behind the hero on the way the hero came (`Trail.CutBack`). More than 2.5 s of extra waiting near a hiding place needs a way out.

## Whose decision is it?

- It only changes how the light searches: build it and say so in one line.
- It changes a rule the player learns, for example 0.5 s until caught, dark is safe, looking stops the follower, or a new state with its own rule: recommend it, name a cheaper alternative and the cost of both, and wait for Khaled.

## Prove it

1. The decisions work without a scene and have Edit Mode tests: loses sight, sees again during "lost you", hero stands exactly at the edge.
2. Write down each change of state with its time while the virtual player walks (`Player.Run("safe")` and `"wild"`). More than two changes in one second is flicker.
3. Take one picture of every state from the player's camera. Somebody who does not know the game should name the state without help.
4. Then `stealth-design` for the open stretches and `playtest-reviewer` for the whole.

## Result

The filled table, the new numbers and the settings asset they belong to, what it costs at the follower, what has been tested and what only a player can answer.
