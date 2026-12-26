# For Khaled

## Good morning (2026-12-25)

**Look at this first**

1. **Your game, with a real mouse.** Title, first street, high grass. The new things: the menus from your sheet, hold **Q** or the right mouse button to look behind you, and the view that turns to what has caught you.
2. **The third film of stage 2**, sent to you in the app. Forget the first two: in the first the camels had no shadows, in the second the rabbit is under the ground from second 33 on (a fault of the soft sand, repaired).
3. **Stage 2:** open `Assets/_Rei/Scenes/Stage2.unity`, press Play. It plays alone, and you only watch it: it is for the trailer, nobody will play it. Tell Claude what to improve. **R**: again.

**What was done**

- New menus from your sheet. The title stands still. Team and jam stand only in the credits.
- The flicker: the cause is found and repaired. Paths lay at exactly the height of the street. Tell me if you still see it anywhere.
- Your four open questions are answered and built. From your list: 13, 17, 22, 23, 24, 25, and a first answer to 16 and 19: far away lies one dark haze, not a bright sheet.
- A real bug: the first time something followed you, the game would have paused itself. Repaired, but nobody has tried it with a real mouse.
- **Two strict reviewers (AI) gave scores** for "would a stranger believe somebody paid for this", before the last fixes:
  menus 7, village 6, road and bus 6, gorge 5, cave 5, high grass 4, stage 2 without shadows 4, **what follows you 3**.
- "Borrowed Shade", a desert where the hiding places move: camels, sinking sand, a storm, the hand of a clock. In no build, connected to nothing.

**Only you can decide** (I would keep all of it)

| Question | My advice |
|---|---|
| Keep the look-back key, and its card? | Yes. If the card annoys you, take only the card away |
| Keep the view that turns to what caught you? | Yes, it is a quarter of a second. If it makes you dizzy, it goes |
| The name "Borrowed Shade"? It already stands on the end card | Yes. Other names are in `docs/stage-2.md` |
| Which ideas of stage 2 are worth it? | The camels and the clock |
| Dark blue buttons, or another color? | Dark blue. Then the golden one wins |

**Today, together:** 1. The Tripo models: all 39 are made, 23 stand in the game and 6 in the desert (`tripo/README.md`). See part 2 below. 2. The voices, below. 3. Both builds were measured again: the numbers stand in `docs/handoff.md`.

**Still weak:** what follows you (gaps at ears and arms, no colored light on it). The gorge. The high grass: plain ground, a path like a flat strip. The giant has no texture. The stones in the gate look like smooth blocks. Rain falls inside the gate, the mill and the cave mouth. In the cave: light without a lamp, and moss as pale as mint. No person has tried anything from this night.

---

The two lists below are from 2026-12-24 and still hold.

## 1. Voices

**The idea behind it:** a child once owned the rabbit. You never see it and nobody talks about it. You only hear it, from far away, like a game of hide-and-seek that never ended. Few words, long gaps. No line says what happens in the bus.

| # | Who speaks | The line | Where it plays | How long | Why |
|---|---|---|---|---|---|
| 1 | The child, behind a closed door, friendly, already walking away | "Wait here. I'll be right back." | The opening, before the rabbit moves for the first time | 3 s | One sentence, and everybody knows why a toy stands alone in the rain |
| 2 | The bus driver, an old loudspeaker, tired and kind | "Last bus. Last bus tonight." | The village, when you first see the golden beam. Again from closer on the road | 3 s | The goal, without a sign and without a card: the bus signs beside the way are gone now |
| 3 | An old woman behind a lit window. She hums, stops, and speaks quietly to somebody in the room | "There is still one outside." | The village, at the window where the shadow stops and turns its head to you | 3 s | The shadow is already there. Now it means you |
| 4 | The child, half sung, like a counting rhyme | "Look at me, and I stand still. Look away, and then I will." | The very short scene in the high grass where the rabbit turns around (built on 2026-12-25). The scene lasts two seconds: the line begins there and goes on while you run | 5 s | It is the rule of the game, and nobody has to read it. It is also the line people will remember |
| 5 | The giant. No word, one deep breath through stone | "Hm?" | When its light stops close to your hiding place | 1 s | Until now it is a lamp. With this it is somebody |
| 6 | The thing behind you. No words: it hums the tune of the music box, wrong | (four notes) | The cave, when it is close. It stops in the moment you look | 4 s | You hear with your own ears that looking stops it. The best scare of the game costs one take |
| 7 | The child again, thin, out of a telephone receiver | "Hello? ... Are you still there?" | The telephone box on the road, only for those who walk up to it | 4 s | The receiver already swings there and says nothing. A small reward for curious players, just before the last run |
| 8 | The bus driver, close now, without the loudspeaker | "Sit anywhere." | The bus, in the dark right after the door falls shut | 2 s | Kind, and a little wrong. It says nothing about the seats, and you will think of it later |

**If you only record three:** 4, 1 and 8. Your point 14 is built without a voice, number 4 would make it stronger.

**One warning.** The rules for our sounds say "no whispered words" (`docs/steps/4-beauty-corner.md`), because words are heard once and then again in every new try. So each line plays only once in a run, never after a catch, and never while the light sees you. If you say yes to voices, this rule changes.

**What Claude needs from you**

- One file for each line: WAV, one voice, no music, no echo (the game adds rain, door and loudspeaker). Three takes, one of them slower than you like.
- Numbers 1, 4, 6 and 7 are the same voice.
- **Languages:** the words need Arabic and Chinese too, spoken or as one small line of text. Without that, choose 5 and 6 first: they need no translation.
- Where the voice comes from: you decided on 2026-12-25 for ElevenLabs, and your plan allows it, you say. A person would have to say yes in writing. Both get a line in `docs/asset-log.csv` and in the credits. For a real child the parents have to say yes: a grown-up with a small voice is easier.

## 2. What would make the entry stronger

### What the jam asks for, and where we are

The official page and the dates are in `submission/checklist.md` and `docs/plan.md`. It closes on January 31 at 7:59 PM in the UAE.

| The jam wants | Today | Who |
|---|---|---|
| A game that can be played | Built for Windows and the web. Nothing is uploaded | Khaled uploads, the steps are in `submission/itch-steps.md` |
| A web ZIP (recommended), or a Windows ZIP behind a drive link with system requirements and launch instructions | Web 71.9 MB before zipping. Windows ZIP 120.6 MB. The event page asks for a web ZIP under 100 MB and names no size for a Windows ZIP behind a link. The two texts are written, with estimated numbers (`submission/itch-paste.md`) | Khaled chooses which one goes into the form. Claude corrects the numbers after a test on an ordinary laptop |
| **Proof that Tripo was used** | **39 models are made: 23 in the game, 6 only in the desert scene, 10 not fitted yet. The page to show is `tripo/README.md`, and "Made with Tripo" stands at the top of the README and on the website. The links open without signing in: you tried it on 2026-12-25** | **The 10 that are left: you try Segment, Fill Parts and Rig on them first, then Claude fits them. See below** |
| Gameplay video under 100 MB, real play only | None yet | Khaled plays and records once the gorge and the high grass are done. Claude makes it small |
| Trailer, 30 to 90 seconds, with labels | A plan, `media/trailer/plan.md`. Nothing is filmed | Khaled records, Claude cuts it and draws the white-line scenes |
| Cover | Done for itch.io: the moving cover, `media/itch/cover.gif`. The still one is `media/itch/cover.png` | Look at the jam form in January: does it take a moving picture? |
| Devlog with tools and outside files | Entries 00 to 14, index in `docs/devlog/README.md`. The event page asks for "Text, screenshots or video (social links accepted)" | Nothing: our devlog counts as it is |

### The most important thing: Tripo

This is a jam about Tripo, and Claude cannot make the models: it needs your account. **You made 39 of them on 2026-12-25, the whole list, so "more than 30 models made with Tripo" is true now.** The status of every number: `docs/tripo-list.md`.

1. **In the game, 23:** the telephone box, the clock tower, six scarecrows, the lantern post, the moon stall, the well, the statue and its head, the lost toy rabbit, the tree with the swing, the temple, the petrol pump, the mine cart, the mushroom, the ticket booth, the heap of luggage, the hay wagon, the old van. **Only in the desert, 6:** ship, jar, cactus, palm, carousel horse, fallen tower.
2. **Made, but not in the game yet, 10:** the rabbit, what follows you, the giant, the bus, the mole, the owl, the grandmother sheep, the stone hand, the camel, the gate of the sundial. They need moving parts, or parts of ours, cut and fitted. You try Tripo Studio's Segment, Fill Parts and Rig when you are back, then Claude fits them.
3. **Nothing on the list is left for you to make.** You made the cactus twice: the first one is used. What comes after the list: "What comes next" in `docs/tripo-list.md`.
4. **If you make another one:** picture, model, GLB and one screenshot of Tripo Studio into a folder `tripo/<name>/`, and the link to Claude. Claude does the rest and writes it into every place.
5. **Not measured yet:** how big the web build is with all these models. The next build shows it.

### After that, sorted by what it brings

1. **Five people who have never seen it.** Sit beside them and say nothing (`docs/playtests/five-people.md`). So far only you, scripts and AI have judged the game, and all three know too much.
2. **One ordinary laptop.** Every number we have comes from a very fast computer. The first round judges the build: if it stutters there, nothing else counts.
3. **Upload early, before January 15.** On that day the wishlists are counted.
4. **Listen to it once with headphones** (`docs/playtests/listening.md`). Your 35 points say nothing about sound, and for a horror game it is half of the fear.
5. **The Arabic and the Chinese.** You want to change them later. All 73 texts of the game stand in `docs/texts-to-check.md`, with an empty column for your notes. A native reader for the Chinese would still help.
6. **A making-of in ten seconds:** the same street as boxes, in violet and in the rain. The three pictures already exist (`site/assets/devlog/`), and people love to share this.
7. **GitHub, two clicks that only you can do:** a share picture as "Social preview" in the settings (`media/itch/share.jpg` has the right size), and one line with the link to the website under "About".
8. **Ask on Discord:** the first round is blind. (The devlog question is answered by the event page since 2026-12-26: text and screenshots count.) "Team Rei" is off the title since tonight. May it stand in the credits inside the game?
9. **Rights, settled on 2026-12-25:** the terms of OpenAI and of Anthropic give you what ChatGPT and Claude made, and name no limit on commercial use. Both pages stand in `docs/asset-log.csv`. Only the line for Tripo is still open.

### What we would not do

No new place, no new enemy, no new button in the entry itself. (The key to look behind you is no new power, the mouse could always do it. Stage 2 stays outside.) The game is long enough for the jam, and every hour on Tripo, players and the trailer brings more.
