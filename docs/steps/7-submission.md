# Gate 7: Submission

Made from the build guide on 2026-12-23. In these files "you" is Khaled. Inside a prompt "I" is Khaled too, everywhere else "I" is Claude in chat, who wrote the guide. The numbers are in `docs/game-design.md`. Check settings against the real project before you change them: if this file is wrong, say so and correct it here. When the gate is passed, write one devlog entry from `docs/devlog/000-template.md`.

## Step 20. Page, video, trailer and forms

The first round judges only the build. So this comes last, but it must be ready.

**The page, from top to bottom**

1. The game itself, ready to play. The button speaks in our own voice.
2. A banner from the real game that melts into the color of the page.
3. Eight seconds of play without a cut.
4. One sentence: what you do and what you can lose.
5. Three short lines with our own arrow, like Raider Kid. On a phone the second line starts under the text, not under the arrow.
6. Three blocks: one picture, one funny heading.
7. Keys and languages.
8. “Stuck?” with sentences from your real playtests, smallest hint first. The small hand-drawn map stays closed.
9. Credits, the tools we used (Tripo and AI) and the license.

**The trailer, 70 seconds**

| Time | What we see | Label |
|---|---|---|
| 0 to 5 s | The valley at night. All windows are lit. No music yet | Gameplay |
| 5 to 20 s | Run 1: hide, run, get caught once. A window dies | Gameplay |
| 20 to 23 s | White lines on black: the giant opens its lamp | Concept |
| 23 to 38 s | Glide, dash, faster cuts | Gameplay |
| 38 to 42 s | A burst of full color: what the valley was before | Concept |
| 42 to 52 s | The bridge. Then silence: the hero stops hiding and steps into the light | Gameplay |
| 52 to 57 s | White lines again: what comes after Chapter Zero | Concept |
| 57 to 60 s | Black and silent |  |
| 60 to 70 s | Name and link, long enough to read twice |  |

It follows Escaped Chasm: mostly real game, and three short drawn moments that break the style. Lines and flat shapes can be animated with code. A drawn character that acts cannot, so we leave that part of Dweller’s Empty Path.

**What the jam wants**

- A link to the game in the browser, and a ZIP under 100 MB.
- A gameplay video under 100 MB. Real play only.
- Name, cover, track (Action & Adventure), description, main actions, who it is for.
- Devlog with the tools and outside files you used.
- Proof for Tripo: the links from the asset log.
- The trailer, 30 to 90 seconds, with labels for gameplay and concept.
- Everything before January 31, 7:59 PM.

**Ask on Discord now:** the first round is blind. May the team name appear inside the game? Until they answer, show it only in the credits.

Paste into Claude Code:

```text
Do step 20 from docs/steps/7-submission.md. Draft the page and all texts from docs/pitch.md, check every line of submission/checklist.md against the real files, and tell me what is still missing.
```

**Done when**

- [ ] Every box in `submission/checklist.md` is checked.
