# Submission checklist

Official page: https://studio.tripo3d.ai/event/gamejam-2027
Closes January 31, 2027 at 23:59 UTC+8, which is 7:59 PM in the UAE.

## Required

- [ ] Playable web game link
- [ ] Game ZIP under 100 MB. On 2026-12-24 the web ZIP had 63.1 MB and the Windows ZIP, our main version, 109.7 MB: ask if the limit counts for a download, or make it smaller. Both numbers are older than Khaled's 35 points and the new menus: build and measure again
- [ ] Gameplay video, 100 MB maximum, real gameplay only
- [ ] Title, cover image, main track, description, core gameplay, target players
- [ ] Devlog, including outside assets and AI tools used. The text about the AI tools is ready to paste: `submission/declaration.md`
- [ ] Tripo usage proof, with assets linked from Tripo Studio. No Tripo model is in the game yet: the list and the prompts are in `docs/tripo-list.md`. When the first one is in: its name into `Texts.TripoModels` (the credits then show it), a line in `docs/asset-log.csv`, its picture and its link into the table in `submission/declaration.md`
- [ ] "Beyond Chapter Zero" trailer, 30 to 90 seconds, with gameplay and concept footage labeled

## Optional

- [ ] Roadmap
- [ ] Better World Award box, if the game fits

## Before uploading

- [ ] Search the repo for `TODO-FILL`: no open mark may be left (`node tools/check.mjs` counts them)
- [ ] The Windows download build played start to end, and `node tools/windows-check.mjs` passes
- [ ] The web build played start to end in Chrome, Edge and Firefox
- [ ] Played on an ordinary laptop
- [ ] Someone who has never seen it finished it without help
- [ ] No console errors
- [ ] What was made before the event (nothing) and every AI tool is declared, in the form and on the store page: paste `submission/declaration.md`. Read it again on that day, and change every "will" about Tripo to "was"
- [ ] Shadows of the giant's light are visible in the uploaded build
- [ ] Played once with a real mouse, in the download and in the browser: the game must not pause by itself when the rabbit first sees what follows it. Hold the right mouse button in the browser too: no browser menu may open
- [ ] English, Simplified Chinese and Arabic read by a native reader (new since 2026-12-25: the card for looking behind you, the line about Borrowed Shade, the line about Tripo)
- [ ] Asked on Discord if the team name may appear inside the game, because the first round is blind. Since 2026-12-25 it stands only in the credits, not on the title: ask if the credits are fine too
- [ ] Store page follows `submission/itch-page.md` and the steps in `submission/itch-steps.md`, trailer follows `media/trailer/plan.md`
- [ ] Every model of another maker is credited on the store page, in the jam form and under the video: the texts are in `submission/credits-to-paste.md`, the truth is `LICENSE-ASSETS.md`
- [ ] The name was searched on Steam and itch.io again before the page went public
- [ ] Uploaded version downloaded again and tested

## After the deadline

- [ ] Complete the assigned peer reviews, February 4 to 17
