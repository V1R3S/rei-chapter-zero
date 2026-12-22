# Rules for Claude in this repo

This is Team Rei's entry for Tripothon S1.5 "Chapter Zero": a short, visually stunning, free 3D web game. Rei is the team name; the game has no name yet. This repository is public, so never put anything private in it. It must look finished, never like a prototype.

## Before you work

1. Read `docs/plan.md` to see the current gate. Work only on that gate.
2. Read `docs/pitch.md` and `docs/art-bible.md`. If the one you need is still empty, say so and stop before building content.
3. For Unity work, load the Unity plugin's skill and follow the guide that fits the task. If the `game-art-director` skill is available, follow it too.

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

- No console errors, and the change was seen working in Play mode.
- For a gate: a web build was made and opened in a browser.
- `docs/plan.md` is updated, and there is a screenshot or clip for the devlog.
- Say plainly what was not tested.
