---
name: playtest-reviewer
description: Use after every change to gameplay, a place, the camera or an enemy in Don't Look Away, before saying that it plays well, and when Khaled asks for a playtest, a critical opinion or what is weak. Plays the running game and judges it from the player's view.
---

# Playtest reviewer

A picture does not play. A review needs the running game, and only a person can say that it is fun.

## 1. Before you play

Write two lines: what changed, and what could have become worse because of it. The second line decides what you play.

If Unity is closed, or another session uses it, or you may not run it: write **NOT PLAYED** as the first words of the review and use the short result at the end. No verdict on the gameplay. Old results count only if they are newer than the last change to the scene and the scripts.

## 2. Play

1. `node tools/check.mjs game`: it compiles, runs and logs no errors.
2. Start Play mode: from `game/`, `unity command editor.playmode start`, then `unity command editor set_auto_tick --enabled true`. Afterwards stop Play mode and set auto tick back to false.
3. Let the virtual player go: `bash tools/world/run.sh 'await Player.Run("safe")'`, then `"fast"`, `"forest"`, `"falls"`, `"camera"`, and `"wild", 60, <new number>, 2`. Always run the parts that did not change too. Write down times, falls, "stuck" and camera numbers beside the old ones.
4. Take a row of pictures from the player's camera while it moves (`"shots"`, `"shots2"`): the first look, the first crossing, the changed part, the end. Open them. For the final word before a gate, run the Windows build, which is the main version (`node tools/windows-check.mjs`, then open its pictures), and play the web build in a browser.

## 3. Judge as somebody who has never seen it

Go through the pictures in order. At each one answer from what is on the screen only, without the documents:

- Where do I go now?
- What is dangerous, and where is it?
- What did my last action do? Did the game answer?
- If I fail here, do I know why, and what I would do differently?
- What do I want to do here that does not work?
- No card explains walking, jumping or looking around any more. Do I still understand them?
- Two cards are left (`Hints.cs`): the glide, and "Hold to look behind you" right after something follows you for the first time. Does each one come at the moment I need it, can I read it, and does it go when I have used the key?

Then the hard questions: where is nothing to decide for longer than 5 s? Which moment would nobody miss? Where does the camera, a wall or the dark take the decision away from me?

The person who built it does not see its mistakes. Before a gate, give a fresh agent only the pictures, the numbers and the five questions, without telling it what you hope for.

## 4. Fix and play again

Take the weakest moment, fix it, and run the same runs with the same numbers. Stop after three rounds. If two rounds change nothing, the idea is the problem and not the numbers: tell Khaled.

## Result

Use exactly these parts:

1. **Played:** which runs and pictures, with numbers before and after.
2. **The three weakest moments:** where (x, z or second), what the player feels, why, and the fix. Three, also when it is going well.
3. **Got worse:** compared with before, or "nothing, compared with ...".
4. **Works, keep it.** One or two lines.
5. **Only a person can say:** two or three questions for Khaled that can be answered after two minutes of playing. For other players use `docs/playtests/template.md`.

**Short result when NOT PLAYED:** why it was not played, what the newest pictures show (only about finding the way and seeing things), the runs and questions that a playtest has to answer, and part 5.

Hiding numbers belong to `stealth-design`, the curve to `difficulty-director`, the look to `look-check`. Name the skill and the finding, do not do their work twice.
