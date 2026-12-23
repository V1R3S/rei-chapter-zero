# Game design

Skeleton decided on 2026-12-23. Working title: Lampshy. The six answers in `docs/pitch.md` are proposals, not decisions, so the hero, the giant and the houses here are stand-ins. In this file "you" is the player. How the parts fit together is in `docs/tech-spec.md`.

**You cross a small valley at night while a giant searches for you with a beam of light. Every prize makes you stronger and throws you back to the start, so the same valley gets faster and wilder each time.**

## Khaled’s rules

His own words from 2026-12-22. Every gate is judged against them. If a change breaks one of them, stop and tell him.

| His rule | How the game keeps it | Tested at |
|---|---|---|
| Fully 3D | Everything is a 3D model, also the hero and the giant. No flat sprites. | Gate 4 |
| Distinctive stylized art direction | A purple night, orange only for home and prizes, one pale green light. Toy-like shapes with painted colors. | Gate 3 |
| One immediately understandable objective | Reach the giant’s lamp. It is in the picture from the first second. | Gate 2 |
| Two or three interconnected mechanics | Hide from the light, move through the valley, come back stronger. Each one changes the other two. | Gate 2 |
| Satisfying movement | Run, jump, glide and dash. Tested alone in a grey room before anything else. | Gate 2 |
| Three to five minutes of interesting gameplay | About four minutes for a new player in the simulation. A perfect game takes about 2 minutes 20 seconds. | Gate 5 |
| A meaningful ending | The light that hunted you carries you, and you see every house you saved. What you do at the lamp is still open. | Gate 5 |
| Enjoyable even without understanding the story | You can play without reading a word. The rules are light, dark and eight windows. | Gate 2 |
| Expandable into a larger game | Chapter Zero is one valley and one giant. More valleys, giants and powers can follow. | Gate 7 |
| Feasible for a solo developer | One valley, one hero, one giant that never walks, about 23 models, no skeletons. | Gate 4 |
| English and Simplified Chinese, with Arabic preferred | Twenty short texts in one table, in all three languages. A native reader still has to check Chinese and Arabic. | Gate 5 |
| Runs smoothly on an ordinary laptop in a browser | One light with shadows, five materials, and a download under 30 MB as the goal, 60 MB at most. | Gate 4 |
| There has to be a motivation: losing means losing the city | Every mistake turns one house dark. If all eight are dark, the night wins. | Gate 2 |
| An existing thing, applied in a different environment | Every part comes from one of your games and stands in a new place. | Gate 1 |
| It needs to look cool, also with cheap tricks | Night and fog end the world early. The camera hides the backs of the models. Code moves the hero, so no skeleton can look wrong. | Gate 4 |

## Rules

- **Goal:** reach the giant’s lamp.
- **Dark is safe, light is danger.** Half a second in the light and you are caught.
- **Caught:** the nearest house goes dark, and within two seconds you are back at your last hiding place.
- **Eight houses are your score.** If all eight are dark, the night wins and the run starts again with four lights.
- **A prize** gives you a new power and throws you back to the start.
- **At the end** you see two numbers: lights saved and time.

### More rules

- **Prizes wake in order.** A prize that is not the next one is dim and cannot be taken.
- **Water, or a fall out of the world:** one second later you are back at your last hiding place. No house is lost.
- **Caught in the air** counts like caught on the ground.
- **The bridge rule counts in runs 1 to 3.** Whenever the hero passes z 108, the light goes to the bridge and stays there.
- **The giant’s side of the gap is a wall 12 m high** across the whole valley, with one opening 7 m wide at the end of the bridge. So nobody glides around the light.
- **The clock** starts with the first key press of run 1. It stops while a prize throws you back. It ends when the ride begins.
- **Best result:** more lights first. With the same lights, the shorter time.
- **The clock is hidden in your first game.** After one finished game it is shown small in the top right corner.
- **“The night won”:** the current run starts again with four lights. The clock keeps running.
- **“Play again”** starts at run 1 without the four seconds of the opening.
- **Footprints:** your path from earlier runs stays on the ground as faint marks. This is the first thing to cut.

I added these rules because Claude Code would have to guess them. They are my reasoning and nobody has played them. The wall and the order of the prizes close a hole: without them a glide from a roof could skip the bridge.

## The four runs

| Run | Name | What happens | Prize | Perfect time |
|---|---|---|---|---|
| 1 | Hide | You can only run and jump. Move from house to house while the light looks away, then climb the hill. | Prize: you can glide. | 18 s |
| 2 | Fly | Warm air lifts you over the roofs. Glide across the river to the island and climb the dark side of the tower. | Prize: you can dash. | 35 s |
| 3 | Break through | The light stands still on the bridge. Only a dash gets you through. Under the giant it is dark and quiet. | Prize: the light cannot hurt you any more. | 36 s |
| 4 | Ride | Now you walk into the light on purpose. It lifts you over the valley, and you see every house you saved. | Then the ending. That part is yours. | 13 s |

## The first minute

| When | What happens |
|---|---|
| Before the click | The title over the living valley and one button: “Click to start”. Browsers block sound and keys until the first click. |
| 0 to 4 s | The light sweeps over a small empty hut and its window dies. Now everybody knows what the light does, without a word. The hut is a ninth one and does not count. |
| 4 s | You can move. Two small key pictures float next to the hero and fade once you have used them. |
| About 8 s | The first crossing. The light never reaches it, so nobody is caught in the first seconds. |
| About 12 to 40 s | Real crossings. Someone who does not look up is caught in about one of three. |
| About 45 s | The first prize. A big 0 fills the screen, you fly back to the start, and now you have wings. |

## Numbers

Starting values. Tune them in the settings asset while playing, then correct them here.

| What | Value | Why |
|---|---|---|
| Hero | 1 m tall, 0.7 m wide | Houses are 5 to 6 m, the lamp is 36 m high |
| Run | 6 m/s, full speed after 0.12 s, stops in 0.08 s |  |
| Jump | 1.8 m high, 0.40 s up, then 1.5 times the gravity | Covers 4.4 m. So gaps up to 3.2 m and ledges up to 1.4 m |
| Forgiveness | A jump still works 0.10 s after the edge, and a press 0.12 s too early counts | Players never notice it. They only feel good |
| Short jump | Letting go of Space early cuts the way up in half |  |
| Glide | Falls 1.6 m/s, flies 8 m/s | 5 m forward for every metre down. From the hill to the island is 46 m, and you arrive with 9 m to spare |
| Warm air | Two columns, 2.5 m radius, lift you at 7 m/s to 10 m and 17 m | They also give run 2 its shortcut |
| Dash | 7 m in 0.2 s, again after 0.8 s, once in the air | The light cannot catch you while you dash |
| Light | A real cone, 4 to 5 m to each side. Holds 0.3 to 0.8 s, then moves 14 to 16 m/s with a soft start and stop | It searches the part of the valley where you are |
| Caught | After 0.5 s in the light. In the dark the counter empties twice as fast |  |
| Return | Under 2 s. The light looks elsewhere for 1.5 s | A mistake costs a house, not your patience |
| Help nobody sees | Caught three times in one part: the light gets 15% slower there |  |

### What the simulation showed

- **84%** of players who never look up are caught at least once in run 1.
- **2.4 seconds** is the longest wait for a safe moment.
- **Lights left at the end:** 3 for someone who never looks, 6 for someone who looks half of the time, 7 for a careful player.
- **About 4 minutes** for a new player, if runs 1 to 3 take them twice as long as a perfect player. A perfect game takes about 2 minutes 20 seconds.

These come from a small simulation: the real light cone, the walls that block it, and a hero that runs from hiding place to hiding place. It can show that the numbers are fair. It cannot show that they are fun. The cube tests do that.

## Map

Metres. x is right, y is up, z is forward, towards the giant. Hero start (0, 0, 1). Lamp (0, 36, 128). Picture from above: `art/references/guide-map.jpg`, start on the left, giant on the right.

Ground: village at height 0 up to z 52. Hill around (15, 44) with terraces at 5, 9 and 12 m, joined by ramps or steps of at most 1.4 m. River from z 52 to 86, water at -3. Island at height 1 from z 86 to 113. Gap from z 113 to 121. The giant sits from z 121. The sides of the valley rise from 22 m left and right. The giant’s side of the gap is a wall 12 m high with one opening from x -1.8 to 5.2 at the end of the bridge. The empty hut of the first minute stands at (-11, 0, 6) and is 2.4 m wide and 2.2 m high. It is not a hiding place. The same numbers, ready for code, are in `tools/level-check/level.mjs`.

**Things that hide you.** Position is the middle of the thing. Width goes along x, depth along z.

| Thing | x | z | Stands at | Width | Depth | Height |
|---|---|---|---|---|---|---|
| Gate at the start | 0 | 2.6 | 0 | 7 | 0.8 | 3.2 |
| House 1 | -5 | 12 | 0 | 6.5 | 5 | 5 |
| House 2 | 5.5 | 22 | 0 | 6 | 5 | 5.5 |
| House 3 | -10 | 27 | 0 | 6 | 5 | 4.5 |
| House 4 | 15 | 13 | 0 | 5.5 | 5 | 4.8 |
| Low wall at the foot of the hill | 9.5 | 31.2 | 0 | 5 | 0.8 | 2.4 |
| Low wall, first terrace | 19 | 37 | 5 | 4 | 0.8 | 2.2 |
| Low wall, second terrace | 10.5 | 42.2 | 9 | 4 | 0.8 | 2.2 |
| Big rock on the island | -3 | 90.5 | 1 | 5 | 2.5 | 3.4 |
| House 5 | 6 | 97 | 1 | 5.5 | 5 | 5.2 |
| Tower | -6 | 102 | 1 | 6 | 6 | 14 |
| House 6 | 9.5 | 106.5 | 1 | 5 | 4.5 | 5 |
| Arch with a roof, before the bridge | 1.5 | 111 | 1 | 5 | 4 | 4.2 |
| House 7 (no hiding place, only a light) | -17 | 40 | 1 | 6 | 5 | 4.6 |
| House 8 (no hiding place, only a light) | -15.5 | 95 | 1 | 6 | 5 | 4.6 |

**Prizes and warm air**

| Thing | x | y | z | Note |
|---|---|---|---|---|
| Prize 1 | 15 | 12 | 45.5 | On the hill |
| Prize 2 | -6 | 15 | 102 | On top of the tower |
| Prize 3 | 2.5 | 10 | 126 | On the giant’s lap |
| Warm air 1 | -1.2 | 0 | 14 | Lifts to 10 m, radius 2.5 m |
| Warm air 2 | 6 | 0 | 27.5 | Lifts to 17 m, radius 2.5 m |

**Hiding spots in order**

- Run 1: (0, 0, 1.2) → (-5, 0, 8.6) → (5.5, 0, 18.6) → (9.5, 0, 30) → (19, 5, 35.8) → (10.5, 9, 41) → (15, 12, 45.5)
- Run 2 on the island: (-3, 1, 88.2) → (6, 1, 93.6) → (-6, 1, 98)
- Run 3 on the island: (-3, 1, 88.2) → (6, 1, 93.6) → (9.5, 1, 103.4) → (1.5, 1, 109.4)

If you move something, keep the distance between two hiding spots between 8 and 19 m, and run `node tools/level-check/check.mjs`.

## Where the light looks

Each part of the valley has its own list. The light holds at a point, moves to the next one, and starts again after the last one.

| Part | Hero at z | Half width | Speed | Points (x, y, z) and stop |
|---|---|---|---|---|
| A village | below 24 | 4 m | 14 m/s | (-6.7, 0, 7) 0.5 s; (-12.3, 0, 23.7) 0.3 s; (-3, 0, 18) 0.8 s; (14.7, 0, 17) 0.5 s |
| B hill | 24 to 50 | 4 m | 14 m/s | (7.7, 0, 25.8) 0.5 s; (13, 2.5, 32) 0.7 s; (16.7, 7, 37.2) 0.5 s; (1, 0, 32.5) 0.3 s |
| C river | 50 to 86 | 5 m | 16 m/s | (9, 0, 56) 0.6 s; (2, 0, 70) 0.6 s; (-9, 0, 84) 0.6 s; (10, 0, 80) 0.3 s |
| D island | 86 to 100 | 4.5 m | 14 m/s | (1.5, 1, 90) 0.7 s; (-1, 1, 96) 0.7 s; (-12, 1, 93) 0.3 s; (11, 1, 99.5) 0.6 s |
| E bridge | above 100 | 4.5 m | 15 m/s | (1, 1, 101) 0.7 s; (11.5, 1, 100.5) 0.7 s; (6, 1, 107.5) 0.8 s; (-3, 1, 109) 0.3 s |

## Camera

The camera always looks towards the giant. You never turn it, so the game needs no mouse and works on a laptop trackpad. The goal is always in the picture. And the backs of the models stay hidden, which is where AI models look worst. Only the ride looks back, from high above.

| Where | Behind the hero | Above | Looks | Lens |
|---|---|---|---|---|
| Village | 12 m | 7 m | 7° down | 50° |
| Island | 11 m | 5.5 m | 2° down | 54° |
| Under the giant | 9 m | 3 m | 10° up | 66° |
| Gliding | 20% further | 20% higher | tilts 3° in turns | 6° wider |
| The ride | In front of you | above | looks back at the valley | 56° |

## Screens

- **While you play:** eight small windows in the top left corner. They go dark with the houses. Key pictures appear only the first time.
- **Title:** the living valley, the name (working title: Lampshy, the same in every language), “Click to start”, the language, sound.
- **Pause:** continue, start again, music, sound, camera shake, flashes, language.
- **End:** the valley from above, lights saved, time, best result, “Play again”.

## Texts

The Arabic and Chinese were written by Claude and still need a native reader.

| Key | English | Simplified Chinese | Arabic |
|---|---|---|---|
| start | Click to start | 点击开始 | انقر للبدء |
| move | Move | 移动 | تحرّك |
| jump | Jump | 跳跃 | اقفز |
| glide | Hold to glide | 按住滑翔 | اضغط باستمرار للتحليق |
| dash | Dash | 冲刺 | اندفع |
| skip | Skip | 跳过 | تخطي |
| paused | Paused | 已暂停 | متوقف مؤقتًا |
| continue | Continue | 继续 | متابعة |
| restart | Start again | 重新开始 | ابدأ من جديد |
| music | Music | 音乐 | الموسيقى |
| sound | Sound | 音效 | الأصوات |
| shake | Camera shake | 镜头晃动 | اهتزاز الكاميرا |
| flashes | Flashes | 闪光 | الومضات |
| language | Language | 语言 | اللغة |
| lost | The night won | 黑夜赢了 | انتصر الليل |
| again | Play again | 再玩一次 | العب مرة أخرى |
| saved | Lights saved | 守住的灯火 | الأنوار الناجية |
| time | Time | 用时 | الوقت |
| best | Best | 最佳 | الأفضل |
| credits | Credits | 制作名单 | فريق العمل |

## If time gets short

Cut in this order:

1. The footprints from earlier runs
2. The five small things that tell the story
3. The four music layers: one track is enough
4. Run 3 with the bridge: the third prize moves to the tower
5. The second drawn moment in the trailer

Never cut these: the shadows of the light, the houses that go dark, the ride in run 4, sound, and the test in a real browser.

## Similar games

- **The parts are known.** [Sky: Children of the Light](https://sky-children-of-the-light.fandom.com/wiki/Creatures) has big dark creatures that search with a light, and you fly there too. Journey has stone creatures that hunt you. [SCHiM](https://store.steampowered.com/app/1519710/SCHiM/) is about jumping from shadow to shadow. Little Nightmares has the Eyes. [Pale Dots](https://finalweapon.net/2025/11/09/the-exit-8-developer-kotake-create-pale-dots-previously-strange-shadow/), from the maker of The Exit 8, is about hiding from giants. [STAREDOWN](https://store.steampowered.com/app/4978140) is a 2D game with a giant eye, planned for 2027.
- **The mix is ours.** I found no game that plays the same valley four times with a new power each time, and then turns the enemy’s light into your ride. When someone says “this is like Sky”, the fourth run is the answer. Protect it.
