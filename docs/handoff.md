# Handoff

**Updated:** 2026-12-23. For a new session in Claude Code or Codex: read `AGENTS.md`, then this page.

## Goal right now

Gate 2, grey-box: find out with plain cubes if the game is fun. Next is step 2, cube test 1: moving.

## State

- The direction is chosen: "The light hunts you", working title Lampshy. See `docs/pitch.md`.
- Six story answers in `docs/pitch.md` are proposals. Use the stand-ins until Khaled fills the last column. Gate 3 cannot start before that.
- There is no gameplay yet. The Unity project opens, plays and builds for the web with one test scene, `game/Assets/_Rei/Scenes/SetupTest.unity`.
- The website is live and still has placeholders marked `TODO-FILL`. It does not mention the game idea yet.

## Last session

- The build guide is filed: `docs/tech-spec.md`, `docs/game-design.md`, one file per gate in `docs/steps/`, the palette, the level check and the script for Tripo models.
- The guide and its pictures are only on Khaled's computer, in `art/references/`. They hold other people's screenshots and must never be committed.
- Its notes for `CLAUDE.md` went into `AGENTS.md`, because the shared rules live there.

## Checked

- By script: the repo check, the level check and nothing changed under `game/` (2026-12-23).
- Not checked: every number of the game. They come from a small simulation, and nothing of it has run in Unity. The Blender script has not run on a real Tripo file.

## Open

- In the browser the shadows of extra lights are off (quality level "Mobile"). Step 3 fixes this first, or hiding makes no sense.
- License details marked `TODO-FILL` in `docs/asset-log.csv`.

## Next step

Do step 2 from `docs/steps/2-grey-box.md`: the room `Test_Move` with plain cubes, running, jumping, gliding and the dash. It adds the packages Cinemachine and ProBuilder. Then Khaled plays it and says how it feels.
