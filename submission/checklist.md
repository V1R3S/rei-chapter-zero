# Submission checklist

**Hand in here:** https://studio.tripo3d.ai/event/gamejam-2027. The version on this page at the deadline is the one that counts. The [itch.io page of the jam](https://itch.io/jam/tripo-game-jam-chapter-zero) is extra, for updates.

| When | Time in the UAE |
|---|---|
| Submissions open on itch.io | December 31, 2026, 8:00 PM |
| The form on the event page opens | January 1, 2027. Until then nobody knows its exact fields |
| **Submissions close** | **January 31, 2027, 7:59 PM** (23:59 UTC+8). Until then we may change the entry, afterwards nothing is accepted |
| Awards are announced | March 15, 2027 |

What stands under "Required" follows the rules on the itch.io page of the jam, as Khaled copied them on 2026-12-25, and the event page itself, as Khaled showed it on 2026-12-26. Where the two differ, the event page counts: it is where we hand in.

**What the event page adds (2026-12-26):**

- **The web version is the one people play.** Approved games stand in the "Global Arcade", where players play "directly on the official event website without downloads or external redirects". Players' Choice is decided there. A Windows ZIP is "Option 2", for a game that is "not suitable for web deployment". Claude recommends handing in the web version and giving it the same care as the Windows one. Khaled decides when the form opens.
- **Handing in early helps.** First Play Fest "opens with submissions" on January 1 and runs to February 17. An early entry collects player votes for longer, and it may be changed until January 31.
- **Peer review, February 4 to 17:** team representatives review other games, 3 to 15 minutes each with written feedback. Expect to be given about eight.
- **Not for us:** the HolyMolly co-jam (registration closed on 2026-12-25, and it wants the game built with their tool). Optional: $10 for a post with 100 likes or more, $200 at most, through Khaled's own accounts.

## Required

- [ ] **Devlog:** "Text, screenshots or video (social links accepted) documenting the development journey and third-party usage", so the main steps and every framework, outside asset and AI tool. The text about the AI tools is ready to paste: `submission/declaration.md`
  - [x] The old question for Discord is answered by the event page: text and screenshots count, so our devlog on the website, in the repository and on itch.io is enough. Social posts are extra
- [ ] **The game, one of these two.** Khaled chooses which one goes into the form: the rules recommend the web, our main version since 2026-12-24 is Windows
  - [ ] **Web ZIP** (recommended). `index.html` at the top of the ZIP, under 95 MB (our own limit, `AGENTS.md`). The web build had 71.9 MB on 2026-12-25, measured before zipping. It is older than the card for the glide: build and measure again
  - [ ] **Windows ZIP** behind a drive link. On 2026-12-25 it had 120.6 MB as Windows counts (126,508,020 bytes)
  - [ ] **System requirements and launch instructions for the Windows ZIP.** The rules ask for both. The text is written since 2026-12-25 and ready to paste: `submission/itch-paste.md`, "How to start it, and what it needs". Its numbers are an estimate, because the game was only measured on one strong computer (RTX 3080). Still open: test an ordinary laptop, then correct the numbers
  - [ ] The event page asks for a web ZIP "under 100 MB". It names no size for a Windows ZIP behind a link. Look at the form when it opens
- [ ] **Gameplay video,** real gameplay only, "captured directly from your submitted game". The itch.io page of the jam names 100 MB at most, the event page names no size: stay under 100 MB
- [ ] **Game information:** title, cover image, one main track (`docs/pitch.md` says Action & Adventure), description, core gameplay, target players
  - [ ] The event page recommends a concept description "within 150 words" (not characters, as this list said before). The first sentence in `submission/itch-page.md` has 152 characters, the short description 45, so there is room for more
- [ ] **"Beyond Chapter Zero" trailer,** 30 to 90 seconds, with gameplay and concept footage labeled. The desert of stage 2 is only there to be watched in it: nobody will play that scene
- [ ] **Tripo Usage Proof:** the event page says "Select the 3D assets used in your game directly from Tripo Studio", so the models are picked inside the form. Hand in with the Tripo account that made them, and delete no model from it. Our own proof is extra on top: which features we used, what we made, "screenshots or other evidence", and the links of the models in Tripo Studio. On 2026-12-25 there are 39 models: 23 in the game, 6 only in the desert scene for the trailer, 10 not fitted yet. The page to show is `tripo/README.md`: pictures, link and numbers of every model. The website has one too: https://v1r3s.github.io/rei-chapter-zero/tripo.html. The links open without signing in: Khaled tried it signed out, in a private window, on 2026-12-25. The table with all links is in `submission/declaration.md`. The list, the prompts and every place to write a new model into: `docs/tripo-list.md`

## Optional

- [ ] Roadmap or publishing plans
- [ ] Special awards that could fit us: "Best Use of Tripo", "Best Solo Developer" and "Best First Game". The rules add: "development documentation required"
- [ ] Better World Award box, if the game fits

## Before uploading

- [ ] Search the repo for `TODO-FILL`: no open mark may be left (`node tools/check.mjs` counts them)
- [ ] The voices are in: "will be made with ElevenLabs" became "were made" in `submission/declaration.md`, `submission/credits-to-paste.md`, `README.md` and `media/itch/credits.html`. Every voice file has a line in `docs/asset-log.csv`. ElevenLabs stands in the credits in the game (`Texts.cs`), in `LICENSE-ASSETS.md` and on the website
- [ ] The Windows download build played start to end, and `node tools/windows-check.mjs` passes
- [ ] The web build played start to end in Chrome, Edge and Firefox
- [ ] Played on an ordinary laptop
- [ ] Someone who has never seen it finished it without help
- [ ] No console errors
- [ ] What was made before the event (nothing) and every AI tool is declared, in the form (`submission/declaration.md`, its last part says what goes where) and on the store page (`media/itch/credits.html`). Read it again on that day, and fill what the Tripo table still leaves open
- [ ] Shadows of the giant's light are visible in the uploaded build
- [ ] Played once with a real mouse, in the download and in the browser: the game must not pause by itself when the rabbit first sees what follows it. Hold the right mouse button in the browser too: no browser menu may open
- [ ] English, Simplified Chinese and Arabic read by a native reader. All texts of the game stand in `docs/texts-to-check.md`, with a column for corrections. Khaled will change the Arabic and the Chinese later (new since 2026-12-25: the card for looking behind you, the card for the glide with its line "New: your ears can carry you", the line about Borrowed Shade, the line about Tripo, and in it the names of the models)
- [ ] Asked on Discord if the team name may appear inside the game, because the first round is blind. Since 2026-12-25 it stands only in the credits, not on the title: ask if the credits are fine too
- [ ] Store page follows `submission/itch-page.md` and the steps in `submission/itch-steps.md` (since 2026-12-25 its description is done, its release date is right and the moving cover is in use), trailer follows `media/trailer/plan.md`
- [ ] Every model of another maker is credited on the store page (`media/itch/credits.html` links to the full list), in the jam form and under the video (`submission/credits-to-paste.md`). The truth is `LICENSE-ASSETS.md`
- [ ] The name was searched on Steam and itch.io again before the page went public
- [ ] Uploaded version downloaded again and tested

## After the deadline

- [ ] Complete the assigned peer reviews, February 4 to 17
