# Team Rei: rules for every AI tool

This is Team Rei's entry for Tripothon S1.5 "Chapter Zero": a short, visually stunning, free 3D web game. Rei is the team name; the game's working title is Lampshy. This repository is public, so never put anything private in it. It must look finished, never like a prototype.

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
| You write a devlog entry | `docs/devlog/000-template.md` |
| You prepare the submission | `submission/checklist.md` |

A skill is a plain text file. If your tool does not load skills by itself, open the file and follow it.
The code is the truth about what the game does. The documents say what we want and why.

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

- Your first version is a draft. Look at it, fix the weak parts, check again.
- Never say something works or looks good unless you checked it. Say how: by a script, by looking at a capture, or by a person playing. Only a person can say that it is fun.
- In each scene choose one place where the eye should land, and quiet everything else. When the art bible has no answer, ask. Do not invent a style.

## Building

- The Unity project is `game/`. Unity 6, Universal Render Pipeline, Web target.
- Drive the open Editor with the Unity CLI. Never edit Unity's own files (`.unity`, `.prefab`, `.asset`, `.meta`, `.mat`, `.controller`, `.anim`) as text, also not from the shell.
- Put our files in `game/Assets/_Rei/`. Leave third-party packages in their own folders.
- Every color comes from the art bible through one shared palette. No default materials, sky, light or UI.
- Small scripts with one job each. Rules that can be tested without a scene get an Edit Mode test.
- Limits: web build under 100 MB (jam rule), ours under 60, better under 30. Textures 1024, hero assets 2048. Smooth on an ordinary laptop.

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
