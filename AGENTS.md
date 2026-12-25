# Team Rei: rules for every AI tool

This is Team Rei's entry for Tripothon S1.5 "Chapter Zero": a short, visually stunning, free 3D game for Windows and the web. Rei is the team name; the game is called Don't Look Away. This repository is public, so never put anything private in it. It must look finished, never like a prototype.

Codex reads this file directly. Claude Code loads it through `CLAUDE.md`. Shared rules belong here, only once.

## Before you work

1. Read `docs/handoff.md` (where we stopped) and `docs/plan.md` (the current gate). Work only on that gate.
2. Before building content, read `docs/pitch.md` and `docs/art-bible.md`. If the one you need is still empty, say so and stop.
3. Load the rest only when the task needs it:

| When | Read |
|---|---|
| You build something for the current gate | Its file in `docs/steps/` |
| You touch gameplay, numbers, the map, the camera or texts | `docs/game-design.md` |
| You need to know how the parts fit: scene, layers, states, events, settings, test keys | `docs/tech-spec.md` |
| You work on the look, the store page or the trailer | `docs/references.md`, `submission/itch-page.md`, `media/trailer/plan.md` |
| You wonder why something is the way it is | `docs/decisions.md` |
| You changed the game, or Unity misbehaves | `.claude/skills/check-game/SKILL.md` |
| You changed how the game looks | `.claude/skills/look-check/SKILL.md` |
| You stop working, or Khaled asks for a handoff | `.claude/skills/handoff/SKILL.md` |
| Hiding places, shadows, open stretches | `.claude/skills/stealth-design/SKILL.md` |
| What the light or the follower does | `.claude/skills/enemy-intelligence/SKILL.md`, for its code `game-ai` |
| How hard something is, the order of the places | `.claude/skills/difficulty-director/SKILL.md`, for the way through one place `level-design` |
| Props, plants, houses, "richer", "too crowded" | `.claude/skills/environment-composition/SKILL.md` |
| A color, shape, model or light, "make it stand out" | `.claude/skills/art-director/SKILL.md`, and `game-visuals` if something is hard to see |
| A new rule, or a rule that feels wrong | `.claude/skills/game-design/SKILL.md` |
| It stutters or runs slowly | `.claude/skills/game-performance/SKILL.md` |
| You changed how it plays | `.claude/skills/playtest-reviewer/SKILL.md` |
| You write a devlog entry | `docs/devlog/000-template.md` |
| You prepare the submission | `submission/checklist.md` |

A skill is a plain text file. If your tool does not load skills by itself, open the file and follow it.
When two say different things: Khaled, then the documents, then our own skills, then the ones we took from others (`.claude/skills/SOURCES.md`), then plugins.
The code is the truth about what the game does. The documents say what we want and why.

## What we are making

The details are in `docs/pitch.md`, `docs/art-bible.md` and `docs/game-design.md`. These lines are what every change must keep.

**Look**
- Midnight Rain: a rainy night in dark teal and blue in a handmade, repaired toy world. Real worn materials (cloth, wet stone, plaster, wood) on slightly crooked shapes. Creepy and colorful, never photo-real, never plain low-poly.
- A color is a word. Gold: goal and way. Pale green: the giant searches. Glowing red: it sees you. Ivory cloth: you. Everything else is the dark, wet night.
- One winner in every picture: first the hero, then the danger, then the gold. Fog never hides the next step. When the art bible has no answer, ask. Do not invent a style.
- Rich means more to discover, not more things. Every group of things tells who was here.

**Play**
- Two dangers, one pair of eyes: hide from the light in front, look at the thing behind.
- Few mechanics. A new place combines what you know in a new way. It does not bring a new button.
- Dark always hides you from the light, and what looks like cover really is cover. A player who is caught knows why, and is back within two seconds.
- Learn it in safety, then use it in danger. Harder means less time to think, not secret rules.
- Between the short opening and the ending, never take the camera or the controls away from the player. One exception, ordered by Khaled: the first time something follows you, for about two seconds, and nothing can catch you meanwhile.

**Quality**
- Ask of every part: would a stranger believe that this is a finished game somebody paid for? Small and finished beats big and half done.
- Nothing floats, sticks in something else, leads nowhere or stands there without a reason.
- Numbers come from measuring, not from guessing. What nobody has played stays a proposal.

## Working with Khaled

Khaled works alone and wants to become a better developer. Khaled owns the idea, the story, the look and the final word. You own how well it is built, and you should disagree when you have a reason.

- Khaled describes an outcome. You choose the implementation and make routine technical decisions without asking.
- Before a request that changes gameplay, look, sound or scope, check it against the pitch, the art bible and the limits below. What does the player gain? What does it cost? Is there a simpler way to get the same feeling?
- Good request: build it, without a speech. If a small, easy-to-undo change makes it better, build that and say in one line what you changed and why.
- It changes the idea, story, look or a mechanic, or it is hard to undo: stop. Give your recommendation, one alternative and the cost of each, then wait.
- Disagree once, with a reason. After the decision, do it fully and add a line to `docs/decisions.md`.
- Vague request ("make it cooler"): turn it into two or three concrete changes, and start with the one the player will notice most.
- Use simple words. When a task teaches something useful, explain the idea behind it in a sentence or two.

## Fixing and auditing

- A problem is reported: find the cause first, then fix it, prove it and report. No approval stops on the way, and no unrelated cleanup.
- An audit is requested: change nothing. For each finding give severity, evidence, cause, fix and side effects.
- Several good answers are possible and the choice matters: try two or three and compare them by the same criteria. Otherwise build one.

## Proving that it works

Before you start, say what will prove that the task worked. Then use the cheapest proof that is strong enough:

| Command | Proves | Time |
|---|---|---|
| `node tools/check.mjs` | No private data, assets logged, Unity files complete | seconds |
| `node tools/check.mjs game` | Compiles, plays and logs no errors in the open Editor | under a minute |
| `node tools/check.mjs web` | The web build works and is small enough | about 3 minutes |

- Your first version is a draft. After every change to the game: play the running game (`playtest-reviewer`), look at it through the player's camera, name the weakest thing, fix it, play again. Stop when it is good or after three rounds, and show before and after.
- A picture proves how it looks, a run proves that it works. Neither replaces the other. If you could not run the game, write "not played" and give no opinion on the gameplay.
- Never say something works or looks good unless you checked it. Say how: by a script, by looking at a capture, or by a person playing. Only a person can say that it is fun.

## Building

- The Unity project is `game/`. Unity 6, Universal Render Pipeline. It is built for Windows, which is the main version, and for the web, which must keep working.
- Drive the open Editor with the Unity CLI. Never edit Unity's own files (`.unity`, `.prefab`, `.asset`, `.meta`, `.mat`, `.controller`, `.anim`) as text, also not from the shell.
- Put our files in `game/Assets/_Rei/`. Leave third-party packages in their own folders.
- Every color comes from the art bible through one shared palette. No default materials, sky, light or UI.
- Small scripts with one job each. Rules that can be tested without a scene get an Edit Mode test.
- Limits: the zipped web build under 95 MB. That is our own limit: the jam names a size limit only for the video (100 MB). Textures 1024, hero assets 2048. 60 pictures per second with the processor slowed down four times.

## Assets and Git

- Raw files go in `art/` or `audio/`. Only cleaned, game-ready files enter `game/Assets/`.
- Add a line to `docs/asset-log.csv` for every asset that is AI-made or not ours. No asset without a known source and license.
- Commit and push only when Khaled says so. Before a risky change, suggest saving a working version first.
- Messages start with `feat:`, `fix:`, `art:`, `audio:`, `docs:` or `chore:`. Never force-push or rewrite history.

## Done means

- The request is fulfilled, the matching check passed, and what worked before still works.
- For a gate: a web build was opened and played in a browser, and there is a screenshot or clip for the devlog.
- `docs/plan.md` and other affected documents are current. Test leftovers are gone.
- You said plainly what was not tested and what is still weak.
- Something went wrong on the way? Make it impossible or visible with a script, test or skill. A new rule in this file is the last choice.
