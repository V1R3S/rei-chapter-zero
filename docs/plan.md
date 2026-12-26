# Plan

**Current gate: 2. Grey-box, waiting for people.** In the night to 2026-12-24 Khaled let Claude work past it, up to the preparation of gate 7. On 2026-12-24 the look was rebuilt as Midnight Rain on the branch `midnight-rain`: all five places, the rabbit, the giant, the follower, the menus, the ending and the rain. In the evening a second round followed after Khaled's complaints (bark on trunks, a storm in the gorge, no rings on grass, no specks), more models of other makers went in, and every document was carried over to the new look. Since that day the Windows download build is the main one, and the web build stays. **Late that evening Khaled played the whole game and recorded it. His 35 points come before everything else now** (last lines of `docs/decisions.md`). On 2026-12-25 most of them are built and played by the virtual player. **Open: 15 and 16 (the ground of the high grass, the field of view; the far distance has a first answer), 19 (the gorge: it has a new answer since 2026-12-26, see below), 26 (voices, they will be made with ElevenLabs) and the rest of 32 (things without a meaning).** In the same night came new menus, a key to look behind you, and stage 2 as a test scene of its own (`docs/stage-2.md`, not part of the entry for the jam). Two picture reviewers gave scores from 7 (menus) to 3 (what follows you), and their biggest points are fixed. What is left of them stands in `docs/handoff.md`. Khaled has not seen the result yet. **In the night to 2026-12-26 Khaled ordered places 3, 4 and 5 again,** because they did not carry the idea far enough (two dangers, one pair of eyes). All three are built: the cave has nine figures that look like what follows you, the road is a run to a bus that pulls you, and the gorge has narrow walkways and broken bridges, with something behind you and without the glide. The virtual player finishes the whole game in 2:41. No person has played it. **Later on 2026-12-26 Khaled decided to keep the new gorge,** without the glide, and ordered three more things, which are built: two walkways of the gorge that fall under you, four pieces of old planks that hide you only for five seconds, and a small story on top (one thought of the rabbit in each gate, and a last picture in which only the rabbit turns its head). No person has played those either. Where it stands is in `docs/handoff.md`. Waiting for players who do not know the game, and for the Tripo models that are not fitted yet: Khaled made 39 on 2026-12-25, and 23 of them stand in the game (`tripo/README.md`, the list is `docs/tripo-list.md`).

**Test first, then commit.** Nothing is final before its gate has tested it: not the story, not the look, not one number.

## Gates

- [x] **0. Setup:** Unity project opens, and an empty web build runs in a browser (2026-12-22, Unity 6000.6.9f1, 9.6 MB zipped). The newest sizes of the web and the Windows build are in `docs/handoff.md`. The jam allows 100 MB for a web ZIP (`submission/checklist.md`)
- [ ] **1. [Pitch](steps/1-pitch.md):** written in `pitch.md`, and a stranger understands it. The six answers are chosen by Claude for now, waiting for Khaled
- [ ] **2. [Grey-box](steps/2-grey-box.md):** fun with plain cubes
  - [ ] Cube test 1: moving. Built and measured, waiting for Khaled to play it
  - [ ] Cube test 2: the light. Built, measured and seen in a browser, waiting for Khaled and one person who does not know the game
  - [ ] Cube test 3: what follows you. Built, waiting for five people (`docs/playtests/five-people.md`). Pass marks: 4 of 5 new players look back by themselves (the game now shows them once what follows, only looks after that count), 3 of 5 start again by themselves
  - [ ] The whole game in cubes: title, village, high grass, gorge, cave, road, bus, ending, end screen, pause. Built on 2026-12-23, a virtual player finishes it. Khaled played the whole game on 2026-12-24, already in the new look. Most of his 35 points, the new menus and the key to look behind you are built since 2026-12-25, waiting for him to play it again
- [ ] **3. [Style lock](steps/3-style-lock.md):** the art bible is rewritten for Midnight Rain. The new key image is not taken yet: the old one shows the violet look. Waiting for Khaled
- [ ] **4. [Beauty corner](steps/4-beauty-corner.md):** the village is finished, with its sounds. Waiting for Khaled: play it and listen to it
- [ ] **5. [Full game](steps/5-full-game.md):** all five places, the bus and the ending stand in their real look and have their sounds. Waiting for Khaled and for players
  - [ ] The gorge, the cave, the road and the ending, built again in the night to 2026-12-26. Checked by scripts only. Decided by Khaled on 2026-12-26: the new gorge stays, the glide stays off (`Map.GorgeOld`), and it is in the bus every time, also after a perfect game. Waiting for Khaled: he plays them
  - [ ] What gives way (walkways, old planks) and the story on top (four lines, the last picture), built later on 2026-12-26. Checked by scripts only. Waiting for Khaled: he plays them, rewrites the four lines if he wants (`docs/texts-to-check.md`), and says if five seconds behind the planks feel right
- [ ] **6. [Polish](steps/6-polish.md):** visual review passed. Fresh reviewers judge pictures from all over the map (`Map.Sweep`), and the look does not reach the target pictures yet
- [ ] **7. [Submission](steps/7-submission.md):** every checklist item uploaded and tested

Steps 3 to 7 and the trailer plan were rewritten on 2026-12-24 for the five places. The old valley with four runs is gone.

## Extras that lift the entry

Start these only when the game itself is on track.

- [ ] Submit an early playable version before January 15 for the wishlist Top 10
- [ ] English, Arabic and Simplified Chinese. Built. The Arabic and the Chinese will change later: every text stands in `docs/texts-to-check.md`
- [ ] Playtests with at least five people who have never seen the game
- [ ] Original logo and animated logo intro
- [ ] Making-of film from devlog clips
- [ ] Press kit page with trailer, screenshots and facts
- [ ] Controller support (the right stick has to turn the view; the left shoulder button already looks behind you). The volume sliders are in, and the camera does not shake
- [ ] Roadmap to a Steam release
- [ ] Stage 2, "Borrowed Shade": on Khaled's order the test scene was built again from nothing on 2026-12-25, as five places on real land. A pilot plays it from the bus to the ship. It is only there to be watched: Khaled looks at it and asks for improvements. The second picture review gave 5.5 of 10. What is weak stands in `docs/stage-2.md`. It is not part of the entry for the jam and in no build: its pictures are for the trailer

## Dates that matter (UAE time)

| | |
|---|---|
| Submissions open | December 31, 8:00 PM |
| Midpoint wishlist count | January 15, 7:59 PM |
| Submissions close | January 31, 7:59 PM |
