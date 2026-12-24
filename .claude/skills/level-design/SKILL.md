---
name: level-design
description: Use when planning, building or changing one of the places or the way through it - route, gaps, ledges, gates, pacing, landmarks, where a rule is taught and where it is tested - or when players get lost, bored or stuck. For cover and sightlines use stealth-design, for what stands around the way use environment-composition.
---

# Level design

> **In this project:** The map is planned in `docs/map.md` and in the map table of `docs/game-design.md`. `tools/world/` builds and measures it, so the measuring scripts of the original were replaced by ours.

A level is a sequence of intended experiences delivered through space. The order that works:
measure the character, block out with primitives, check reachability and pacing, get playtest
reports, then dress.

## When to use

- Planning a level's structure: critical path, optional branches, gating order, encounters, and
  where a mechanic is taught versus tested.
- Building a blockout and checking that every required jump and gate is possible.
- Reviewing a level that confuses, bores or soft-locks players.

## Core workflow

1. **Use the measured limits, not memory.** They are in the numbers table of `docs/game-design.md`
   (a throw reaches 6.75 m and 2.1 m up at most). Measure again with the virtual player after
   every change to `MoveSettings.asset`.
2. **Block out the whole place** with the building blocks of `tools/world/Kit.cs` at true scale,
   one file per place, so it can be built again at any time.
3. **Write the beat list** (what the player meets, how tense it should be) before building.
4. **Lay the critical path, then the golden path** (the route most players will take), then
   optional branches that rejoin it.
5. **Pace and teach.** Intensity rises in a sawtooth with a rest before each spike. Each
   mechanic appears first where failure is cheap, then under pressure.
6. **Gate with intent** using keys, abilities and one-way drops. Guide with light, leading
   lines and landmarks rather than walls.
7. **Run the checks** (see "Check it"), play the route and fix the blockout.
8. **Dress last**, and re-run the checks after any geometry change.

## Check it

1. **Built right:** `bash tools/world/run.sh 'Map.Check()'` and `Map.Logic("<place>", "<way>")` say GOOD.
   They find jumps that are too far, floating things, doors nobody can reach and squeezed cameras.
2. **Reachable:** in Play mode `await Player.Run("safe")` and the other ways end with COMPLETED, falls
   bring the hero back, and `Player.Run("wild", 60, <seed>, 2)` never gets stuck.
3. **Pacing:** the beat list opens with something to learn, never has more than two tense beats in a
   row, and has a rest right before the climax.
4. **Play the route cold.** Try reaching the goal without debug aids, then take a wrong
   turn and recover. Record the first confusing fork, repeated failures and time spent
   without a decision. Map the evidence to rooms and change the blockout. A recording
   or feedback from an uncoached player can reveal assumptions a self-test misses.

## Gotchas

- **Dressing before it plays.** Art on an unvalidated blockout is the most expensive work on the
  layout most likely to change.
- **Metrics from formulas only.** The ideal arc overstates or understates the real reach
  depending on the step, fall gravity and collider. Measure the real controller.
- **Validating connectivity but not order.** A flood fill says every room is connected while
  the key still sits behind its own door. We have no key: the glide comes when you enter the gorge.
- **Flat pacing.** Wall-to-wall combat or wall-to-wall calm numbs players. Alternate, and put a
  rest and a save before the climax.
- **Testing a mechanic before teaching it.** The first meeting with a hazard should be safe.
- **Guidance by wall.** Lost players usually need a sightline, light or landmark, not a barrier.
- **One-way drops with no signposting** strand or surprise players. Telegraph irreversible moves.

## References

- `references/pacing-and-flow.md`: read when shaping the tension curve, designing the
  introduce-develop-twist-test loop for a new mechanic, choosing gating tools, guiding players
  through 2D or 3D space, or running a blockout review.
