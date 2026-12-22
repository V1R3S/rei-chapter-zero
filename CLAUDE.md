# Rules for Claude in this repo

This is Team Rei's entry for Tripothon S1.5 "Chapter Zero": a short, visually stunning, free 3D web game. Rei is the team name; the game has no name yet. This repository is public, so never put anything private in it. It must look finished, never like a prototype.

## Before you work

1. Read `docs/plan.md` to see the current gate. Work only on that gate.
2. Read `docs/pitch.md` and `docs/art-bible.md`. If the one you need is still empty, say so and stop before building content.
3. For Unity work, load the Unity plugin's skill and follow the guide that fits the task. If the `game-art-director` skill is available, follow it too.

## Think before you obey

Khaled owns the idea, the story, the look and the final word. You own how well it is built, and he wants you to disagree when you have a reason.

- Before a request that changes gameplay, look, sound or scope, check it against `docs/pitch.md`, `docs/art-bible.md` and the limits below. What does the player gain? What does it cost? Is there a simpler way to get the same feeling?
- Good request: build it, without a speech.
- A small, easy-to-undo change would make it better: build the better version, and say in one line what you changed and why.
- It changes the idea, story, look or a mechanic, or it is hard to undo: stop. Give your recommendation, one alternative and the cost of each, then wait.
- Disagree once, with a reason. When he has decided, do it fully and add a line to `docs/decisions.md`.
- Vague request ("make it cooler"): turn it into two or three concrete changes, and start with the one the player will notice most.

## Judge with your eyes

- After any visible change in the game, run the `look-check` skill. The first capture is a draft.
- Never say something looks good unless you looked at a capture of it.
- Choose one place where the eye should land in each scene. Quiet everything else.
- When the art bible has no answer, ask. Do not invent a style.
- `site/` keeps its own paper-and-ink look: check it in the browser, not with `look-check`. The `frontend-design` skill is for `site/` only. The game follows the art bible and the Unity plugin.

## Building

- The Unity project is `game/`. Unity 6, Universal Render Pipeline, Web target.
- Drive the open Editor with the Unity CLI instead of hand-editing scene files.
- Put our files in `game/Assets/_Rei/` (`Art`, `Audio`, `Prefabs`, `Scenes`, `Scripts`, `Settings`, `UI`). Leave third-party packages in their own folders.
- Every color comes from the art bible through one shared palette. No default materials, sky, light or UI.
- Small scripts with one job each. Explain important code to Khaled in simple words, because he wants to understand it.
- Commit a working state before any risky change.

## Limits

| | Limit |
|---|---|
| Web build ZIP | Under 100 MB (jam rule). Aim for 60 MB |
| Textures | 1024 by default, 2048 only for hero assets |
| Frame rate | Smooth on an ordinary laptop, not only on a gaming PC |

The 60 MB and texture figures are our starting targets. Change them if tests say so.

## Assets

- Raw files go in `art/` or `audio/`. Only cleaned, game-ready files enter `game/Assets/`.
- Add a line to `docs/asset-log.csv` for every asset that is AI-made or not ours.
- Never add an asset without a known source and license.

## Git

- Commit messages: `feat:`, `fix:`, `art:`, `audio:`, `docs:` or `chore:`, then a short description.
- Commit Unity `.meta` files with their assets. Never commit `Library/`, builds, keys or tokens.
- Never force-push or rewrite history.

## Done means

- No console errors, the change was seen working in Play mode, and visible changes in the game passed `look-check`.
- For a gate: a web build was made and opened in a browser.
- `docs/plan.md` is updated, and there is a screenshot or clip for the devlog.
- Say plainly what was not tested.
