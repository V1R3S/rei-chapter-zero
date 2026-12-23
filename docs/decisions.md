# Decisions

| Date | Decision | Why |
|---|---|---|
| 2026-12-22 | Unity 6 with URP, web build first | Unity is familiar, and the jam recommends web games that open without a download |
| 2026-12-22 | Stylized look, not photorealism | It fits the 100 MB limit and keeps AI-made models consistent |
| 2026-12-22 | Private repository | The game may be sold, and some assets may not be shared publicly |
| 2026-12-22 | Unfilled details are marked `TODO-FILL` | One search finds everything that still needs an answer |
| 2026-12-22 | The jam version is free, and this repository is public | Replaces the private repository decision above. We are not selling it |
| 2026-12-22 | Rei is the team name, not the game's name | The game gets its name with the pitch |
| 2026-12-22 | Code is open under the MIT license, art is not | People can learn from the code, and some assets are not ours to give away |
| 2026-12-22 | The website looks like ink on paper, with one band of night | It carries our banner's lake and gold into something that looks handmade. It does not decide the game's look, which is gate 3 |
| 2026-12-22 | Devlog entries live on the website, one per gate | `site/devlog/`. Readers can follow each step from 00 to 07 |
| 2026-12-22 | Captures are reviewed by a separate agent before visible work counts as done | Whoever built it sees what they meant, not what is there |
| 2026-12-23 | The trailer mixes short animations drawn in code by Fable 5.2 with real scenes from the game | A test scene showed it can do light and story well. The trailer animations are made new for our game, and labeled as concept footage as the jam asks |
| 2026-12-23 | Rules for AI tools live once, in `AGENTS.md`. `CLAUDE.md` imports it and adds only what Claude Code needs | Codex saw none of our rules before. One copy cannot disagree with itself. No symlinks, because Git on Windows breaks them |
| 2026-12-23 | One script, `tools/check.mjs`, proves that the project works | It replaces long lists of commands and works the same for Claude Code, Codex and people |
| 2026-12-23 | Direction "The light hunts you", judged by replay and mastery | It takes one thing from each of five references. One valley, real stakes, testable with cubes. Plan B: the same valley as a race, without hiding |
| 2026-12-23 | The camera always looks towards the giant | No mouse needed, the goal is always visible, and the backs of models stay hidden until the ride |
| 2026-12-23 | Eight lit houses are the health bar and the score | Every mistake is visible in the world |
| 2026-12-23 | The danger is a real spot light with shadows, and the same cone decides who is seen | What the player sees is the rule |
| 2026-12-23 | A quality level "Web" with shadows for additional lights | The web build uses the Mobile level, where they are off. Hiding would make no sense in the browser |
| 2026-12-23 | One palette picture and one material for all models | It makes AI models from different days look like one set, and the download stays small |
| 2026-12-23 | Hero and giant are moved by code, without a skeleton | AI models are weakest at hands, legs and skeletons |
| 2026-12-23 | Menus in UI Toolkit with Advanced Text Generator, texts in our own table | It joins Arabic letters, and its files are plain text. Twenty texts do not need the Localization package |
| 2026-12-23 | Test first, then commit: nothing is final before its gate | Khaled’s rule. We have seven gates, and each one tests something before we build on it |
| 2026-12-23 | The game is fully 3D. Hero and giant are 3D models, never 2D drawings | Khaled’s first rule. A flat picture also throws a wrong shadow in a game about shadows |
| 2026-12-23 | No keys and no locked gate | A key hunt would lose the rule from RE:RUN that every prize sends you back |
| 2026-12-23 | The six story answers are proposals until gate 3 | Khaled chose to keep the cubes and to test before he decides |
| 2026-12-23 | Working title: Lampshy | Khaled asked for an invented name from two words. Two searches found no game with this name. Final at gate 7 |
| 2026-12-23 | A pixel filter gets one test in step 10 | A Short Hike does it and it is one setting. Khaled decides from two captures |
| 2026-12-23 | Footprints from earlier runs are optional and the first thing to cut | From Moss Moss: your path stays visible |
| 2026-12-23 | Prizes wake in order, and the giant’s side of the gap is a wall with one opening | Without them a glide could skip the bridge |
| 2026-12-23 | The map and the light live in `tools/level-check/level.mjs` | One source for the check, the cubes and the documents |
