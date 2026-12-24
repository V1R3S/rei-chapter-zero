---
name: look-check
description: Captures the running game, gets an independent art review against the art bible and key image, and fixes the biggest problems. Use after any visible change to a scene, model, light, effect or UI in the game, and when Khaled says something in the game looks cheap, flat, empty or wrong. Not for the website in site/.
---

# Look check

At gate 2 (grey-box) plain shapes are correct. Check only two things there: can a stranger see the goal, and can they see what just happened?

From gate 3 on:

1. Read `docs/art-bible.md` and open the key image. If one is missing, say so, and do not guess the style. Since 2026-12-24 the look is Midnight Rain and `art/concept/key-image.png` still shows the old violet look: until the art bible names a new one, judge by the art bible alone, and on Khaled's computer beside the private target pictures.
2. Capture three frames in Play mode: the normal play view, the main character up close, and the busiest moment. Start Play mode with `unity command editor.playmode start` and stop it afterwards. If you have the Unity plugin, its `visual-scorecard` guide has more tips. Save them outside `Assets/`, for example with `unity command capture game_view --output-path ../builds/look-check/01-play.png`, run from `game/`. Chosen views are not enough (Khaled's order): also give the reviewer pictures from all over the map. `bash tools/world/run.sh 'Map.Sweep(1)' 300` photographs place 1 through the player's camera every 6 m in four directions, and `Map.Portraits("name", "Thing;Thing", "Village")` shows one thing from four sides. The sheets land in the folder `check` under `builds`.
3. Give the `art-reviewer` agent the paths of the captures, the art bible and the key image, and one line on what the scene is for. Do not tell it what you changed or what you hope to hear. If your tool has no such agent, open a separate new session and let it follow `.claude/agents/art-reviewer.md`. If that is not possible either, review by that file yourself and tell Khaled that the review was not independent.
4. Fix the top three problems, the biggest first. Usual order of effect: composition and light, then color, shapes, movement, small details.
5. Capture the same views again and review again. Stop after three rounds. If a whole round raises no score, the direction is probably wrong, not the details: stop and tell Khaled.
6. Show Khaled the before and after captures, the scores, and what still looks weak.

Pass: every line is 3 or more. The cover, the first minute and the ending aim for 5.
If a fix makes the Windows build or the web build slower or bigger, say by how much.
