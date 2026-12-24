# Game design

Name: Don't Look Away. New direction from Khaled on 2026-12-23: one map with five different places, something that follows you, and a bus out. It replaces the valley you play four times (last version: commit a211da4). In this file "you" is the player. How the parts fit together is in `docs/tech-spec.md`.

**You are small, it is night, and the last bus leaves from the bottom of the mountain. In front of you a giant searches with its light. Behind you something follows, and it only stops while you look at it. Two dangers, one pair of eyes.**

Khaled decided: the village on top of the mountain, five connected places that all look and hide differently, something that follows you, the jump as a throw, no dash, the bus at the end. Everything else here is Claude’s proposal. Khaled played it once from start to end (2026-12-24), no stranger has. The cube tests of gate 2 decide.

## Khaled’s rules

Khaled's own words from 2026-12-22. Every gate is judged against them. If a change breaks one of them, stop and tell Khaled.

| His rule | How the game keeps it | Tested at |
|---|---|---|
| Fully 3D | Everything is a 3D model, also the hero and the giant. No flat sprites. | Gate 4 |
| Distinctive stylized art direction | A rainy teal night, gold only for the goal and the way, one pale green light. Real worn materials on crooked toy shapes. | Gate 3 |
| One immediately understandable objective | Get to the bus. A golden beam stands over it, and you see it from every open place. | Gate 2 |
| Two or three interconnected mechanics | Three: the light in front, the thing behind, and how you move. You can watch only one danger at a time. | Gate 2 |
| Satisfying movement | Run, throw yourself, glide. Tested alone in a grey room before anything else. | Gate 2 |
| Three to five minutes of interesting gameplay | Five places of 35 to 45 seconds for a new player, then the bus. An estimate, not measured. | Gate 5 |
| A meaningful ending | The bus takes everyone whose light still burns. You see the empty seats. | Gate 5 |
| Enjoyable even without understanding the story | You can play without reading a word. The rules are light, dark, and what is behind you. | Gate 2 |
| Expandable into a larger game | Chapter Zero is the first mountain. The bus drives to the next place. | Gate 7 |
| Feasible for a solo developer | Few rules, one giant that never walks, and no animation files: the rabbit and its twin have a real skeleton, and code turns the bones (`ToyRig.cs`). The places are rich in things, not in rules. Khaled brings models, Claude builds the simple ones in Blender, and the best-looking free models of other makers are taken with credit (`LICENSE-ASSETS.md`): `docs/assets-wanted.md`. | Gate 4 |
| English and Simplified Chinese, with Arabic preferred | About forty short texts in one table, in all three languages. A native reader still has to check Chinese and Arabic. | Gate 5 |
| Runs smoothly on an ordinary laptop in a browser | Only two places are switched on at a time, one light with shadows, and a picture that gets coarser by itself on a slow computer (`Quality.cs`). Since 2026-12-24 the Windows download is the main build, and the web build stays and must keep working. Measured on 2026-12-24 on a strong computer, to be measured once more at the end: the web build has 63.1 MB and 64 pictures per second with the processor four times slower, which is at the limit. An ordinary laptop is not tested. | Gate 4 |
| There has to be a motivation: losing means losing the city | Every mistake turns one house of the village dark. When you look back, you see it on the mountain. | Gate 2 |
| An existing thing, applied in a different environment | Every part comes from one of your games and stands in a new place. | Gate 1 |
| It needs to look cool, also with cheap tricks | Night and fog end the world early. A gate between two places hides the change. Code turns the bones of the hero, so no animation file can look wrong. | Gate 4 |

## Rules

- **Goal:** get down the mountain and into the bus.
- **The light in front:** about a second in it and you are caught. In every place the time gets a little shorter: 1 s in the village, 0.6 s on the road. Whoever stands in the open for 4 s draws it closer.
- **The thing behind:** it walks exactly where you walked. What you can see of it never moves: it has a body only while you look at it. Look away and it is gone, and only its footprints come closer, left and right, with a little dust. From 12 m on the edge of the picture darkens, a little more with every step, so you also notice it without sound. Every time you look back it stands nearer, in another pose. If it touches you, you are caught.
- **Hiding helps only against the light.** While you hide, the other one comes closer. So nobody can wait for ever.
- **Caught:** a round eye closes around you, a small sign shows who it was (a red lamp, or the two eyes of the twin), one house in the village goes dark, and within two seconds you are back at your last safe place.
- **Eight houses are your score.** If all eight are dark, the night wins and the place you are in starts again with four lights.
- **You never go back.** Each place ends at a gate, and behind it the next place begins.
- **At the end** you see two numbers: lights saved and time.

### More rules

- **The giant never walks.** But behind every gate it sits somewhere else, closer to the bus. You never see it move.
- **Which house goes dark:** always the next one in a fixed order, so the lights on the mountain go out one after the other.
- **Water, or a fall:** one second later you are back at your last safe place. No house is lost.
- **Last safe place:** the last point on the ground where the light would not see you standing, for half a second, or the last gate. So high grass counts, also when you ran through it. In the cave it is the last hall you entered. A dark wall or house within 10 m that you ran past counts too, even when you did not stop there.
- **After a catch** the light looks elsewhere for 1.5 s, at a point at least 22 m from where it caught you, and the follower starts again behind you, 15 m, in the cave 10.5 m, always on the way you came (`Trail.CutBack`), never in front of you or beside you. If it catches you in the last sprint, the red chase ends too. Light and follower both wait until you have walked one metre, after a catch and at the start of every place. So you can always look around in peace first, and nobody loses lights while the hero just stands there.
- **On a slow computer everything slows down together.** No picture counts as more than 0.05 s (`GameFlow`), so the light and the follower never gain on a hero who runs.
- **The clock** starts with the first key press and ends when you are in the bus.
- **Best result:** more lights first. With the same lights, the shorter time.
- **The clock is hidden in your first game.** After one finished game it is shown small in the top right corner.
- **“Play again”** starts in the village without the four seconds of the opening.

## The five places

One map, always downhill. Every place has its own ground, its own things, and its own way to hide. You learn one new thing in each.

**The walk through all five, in words, is in [`docs/map.md`](map.md).** It says what you see, what stands where, the safe way and the fast way.

| Run | Place | How you hide | Light | Follower | What is new | How it ends |
|---|---|---|---|---|---|---|
| 1 | **The village** on top of the mountain. Stone and warm windows. | **Behind** houses and walls | Slow | No | The light, and that dark is safe | The village gate. You hear steps behind you |
| 2 | **The high grass.** Terraces of grass taller than you, scarecrows, a mill. | **Inside** the grass, but only while you stand still. On the last terrace in the turning shadows of the mill | Normal | Yes, for the first time | The follower. Standing still is safe from one and dangerous with the other | A mill at the cliff. Inside lies the feather |
| 3 | **The gorge.** Rock towers and a huge stone hand above a sea of mist. | **In clouds** that drift past while you fly | Normal | No. It cannot fly | The feather: hold Space to glide. A short time to breathe, and the most beautiful picture | The mouth of the cave |
| 4 | **The cave.** Glowing mushrooms, deep cracks. | **You cannot hide.** You can only look at it | None. The giant cannot see in here | Yes, and here it is at home | Being alone with it. Every corner breaks your view, and then it walks | The old mine door |
| 5 | **The road.** Rails, rusty wagons, a dead petrol station, and the giant right above you. | **Beside wagons** that roll. The hiding place moves | Fast | Yes | Both at once. Then 40 m without any cover | You throw yourself into the bus |

**The bus.** It stands across the road, so you see its warm windows and the open door in front of you. The engine runs. The light sweeps after you down the road, a little slower than you run. You throw yourself in, the door closes, and the bus drives between the giant’s feet out of the haunted place.

**The ending, a proposal:** you look out of the back window. On the mountain the lights that you saved still burn. Everyone who lived behind one of them sits in the bus. For every house that went dark a seat stays empty. When the bus drives into the tunnel, something sits down in one of the empty seats. If all eight lights burn, there is no free seat for it. So the perfect game is the only one in which you really escape. Then the passengers greet you: one lantern after the other jumps up, from the last row to the first, twice.

## The first minute

| When | What happens |
|---|---|
| Before the click | The title over the living village with the logo, settings, credits and one big board: “Click to start”. Browsers block sound, keys and catching the mouse until the first click. |
| 0 to 4 s | Far below, the row of warm bus windows switches on under its golden beam and the bus honks. Then the light sweeps over a small empty hut, and its window dies. Now everybody knows where to go and what is dangerous, without a word. The hut is a ninth one and does not count. |
| 4 s | You can move. Small key pictures in the lower left corner say how, and fade once you have used them. |
| About 8 s | The first crossing. The light never reaches it, so nobody is caught in the first seconds. |
| About 12 to 35 s | Real crossings from house to house. |
| About 40 s | The village gate. It closes behind you. Then steps, and nobody there when you look. In the grass you look again, and it is there. |

## The follower

- It walks along the trail that the hero leaves. So it needs no path finding and can never get stuck, and it is simple to build.
- **Seen** means: the hero looks towards it, it is inside the picture, and at least two of four points on its body are free to the camera or to the eyes of the hero. What you have found once you do not lose behind a post. Around a corner it walks. Only looking back stops it. When you run and the camera sees the way behind the hero, you see its footprints there, never itself.
- **It never falls back further than 15 m,** in the cave 10.5 m. When it is further away it hurries, and nobody sees that. So standing still is just as dangerous after a long run as at the start, and in the cave you have only a second and a half.
- **It only stands on ground.** Where your way goes through the air, it waits at the edge and is on the other side a moment later. It never stands right in front of the camera. In a new place it comes through the closed door behind you, and only when you are far enough ahead.
- **In the grass it is a little slower** (4.4 m/s), because there you meet it for the first time, together with the light. In the cave it is a little faster than you (6.2 m/s), because there it is the only danger: who runs without a mistake gets through, one stumble and you have to look back. On the road it has its normal speed.
- **The mine door makes you look back.** At the end of the cave stands an old, heavy door. It wakes up when you are 14.5 m away and creeps up by 24 cm a second. Warm light falls out below it, over the pillars behind you. The follower is faster than the door: you have to turn round and hold it with your eyes, and the light on the pillars tells you when you can go. After about 4 seconds there is room for you. It opens again from the start after a catch.
- It is slower than you. Whoever runs gets away, whoever hides or hesitates does not.
- **The first time it does you no harm.** In the high grass it walks up to 4.5 m behind you and waits there for up to 8 seconds, and "Look behind you" appears. As soon as you have looked at it from near, it is dangerous. After those 8 seconds too. If it ever catches you, the hint comes back until you have looked at it once: the old door at the end of the cave cannot be passed without looking back.
- **In the high grass you hear it rustle,** also when you stand still yourself.
- **You must hear it.** You cannot see both dangers, so its steps get louder when it is near and stop when it stops. The light has its own tone. Without sound this idea does not work.
- It is the dark twin of the rabbit, sewn wrong: 2.2 m high and too thin, the seam across its face, button eyes that do not match, one ear too long and one torn off, stuffing that shows.

## Numbers

Starting values. Tune them in the settings asset while playing, then correct them here. All of them are in the cube version. A virtual player has played with them, and Khaled once (2026-12-24): too far and too fast for something so small.

| What | Value | Why |
|---|---|---|
| Hero | 1 m tall, 0.7 m wide | Houses are 5 to 6 m, the lamp is 36 m above the ground where the giant sits |
| Run | 6 m/s, full speed after 0.12 s, stops in 0.08 s |  |
| Throw: a jump with a direction | 8.5 m/s forward, 1.35 m high after a crouch of 0.06 s, in the air for 0.73 s, lands after about 6 m on flat ground (computed). In the air you steer only a fifth as well. Pulling back lands it after 3.8 m | You throw your whole body. It is a decision, not a hop. After the landing you slide a little on your belly, but never into a hole deeper than 4 m |
| Getting up | 0.35 s on the belly, slides 1.5 m. No jump until you stand. A press in that time is remembered | Without it, jumping would always beat running. Throw after throw is about 7.3 m/s, so good players get a little more speed |
| Jump without a direction | Straight up, 1.35 m. A short press gives 78% of it | For ledges. Lower and softer since Midnight Rain: Khaled asked for it |
| Limits for building | Ledges up to 1.0 m are easy, from 1.3 m on impossible. Gaps up to 4.5 m are easy, more than 5.5 m is hard | Measured with the new jump: steps of 1.0 m and a throw of 5.1 m that ends 1.0 m higher work every time, 1.28 m up over 4.6 m does not |
| Forgiveness | A jump still works 0.10 s after the edge, and a press 0.12 s too early counts | Players never notice it. They only feel good |
| Glide | Falls 1.6 m/s, flies 8 m/s | 5 m forward for every metre down |
| Storm columns (in the code: `WarmAir`) | Columns with 2.5 m radius, lift you at 7 m/s | You need them in the gorge. Each looks like a storm that winds upwards, with leaves and a thread of gold, because gold means the way |
| Light | A real cone, 3 to 4.5 m to each side. It falls flat, so the spot is about four times as long. Holds 0.3 to 0.8 s, then moves 12 to 18 m/s with a soft start and stop | It searches the part where you are |
| Caught by the light | Village 1 s, high grass 0.9 s, gorge 0.8 s, road 0.6 s. In the dark the counter empties twice as fast | The first 40% of that time it is only suspicious: that is your warning. In the first part of the village everything takes 2.5 s, until the light has once passed near you while you stood still in the dark. Only the ground under you counts: where it is dark you are safe, also when your ears look over the wall |
| Standing in the open | After 4 s the light comes to look at that spot, then it goes on with its round | Nobody waits for ever in the middle of a path |
| It has lost you | It looks where it saw you last, where you ran, and at two hiding places beside it. 2.5 s, with the follower 1.5 s | You can stay in the dark or double back |
| Follower | 5 m/s, in the grass 4.4 m/s, in the cave 6.2 m/s. Starts 15 m behind you, in the cave 10.5 m, never falls back further, catches at 1.2 m. You see it only in steps of 1.9 m, each with a new pose | You can stand still for about 3 s, in the cave 1.5 s |
| Grass | Hides you when you are slower than 0.5 m/s. Islands of 5 to 7 m, 1.4 to 1.8 m high | Taller than you, so you see that it can hide you |
| Clouds | 10 m wide, 6 m high, drift 5 to 6 m to each side at 2 to 3 m/s. They hide you inside and behind them | The gorge is also fair without a single cloud (measured) |
| Wagons | 3 m long, 2.2 m high, roll at 4 m/s | Slower than you run, so you have to wait beside them |
| Last 40 m | The light comes after you at 5.8 m/s | It feels like the end, but whoever keeps running makes it |
| Return | Under 2 s | A mistake costs a house, not your patience |
| Help nobody sees | Caught three times in one place: light and follower get 15% slower there, and the light begins its rounds far from where it saw you last | Without the second part, whoever runs off at once meets the light at the same spot again and again |  |

## Map

Metres. x is right, y is up, z is forward, always towards the giant and the bus. Hero start (0, 60, 1). The path swings about 15 m to the left and right, so nobody sees the whole place at once.

| Part | z | Height | Path | Where the lamp is | How many hiding places |
|---|---|---|---|---|---|
| 1 Village | 0 to 104 | 60 to 47.5 in four steps: top 60, street down to the market at 54, ravine of 6 m, lower village 50, tower square 47.5 | Two streets, one big open market, a bridge with a gap of 2.8 m. Forest on the right at x 22 to 52, rocks and the summit on the left | (48, 104, 176) | 11, plus the tree trunks |
| Gate: village gate with a dark passage | 104 to 114 | 47.5 to 45.5 | 4 m, at x -14 to -10 |  |  |
| 2 High grass | 114 to 194 | 45.5 to 33.5, six terraces of 2 m, then a ramp to the mill | Open slope, 30 m wide, its middle at about x -14. The left half of the last terrace has slid into the gorge | (14, 80, 249) | 9 grass islands, a big hay ball, then the shadows of the sails |
| Gate: the mill, with the feather on the millstone | 194 to 206 | 33.5 | 5.4 m |  |  |
| 3 Gorge | 206 to 314 | 33.5 to 20 | Six landing places: four rock towers and two fingers of the stone hand. Four storm columns that lift you | (18, 60, 372) | 6 clouds that keep drifting |
| Gate: the mouth of the cave | 314 to 325 | 20 | 5 m |  |  |
| 4 Cave | 325 to 404 | 20 to 4 | Three halls, corridors of 5 m (7.5 m where they go sideways, so the camera has room), a corner every 15 to 20 m, a crack of 4 m and a hall without a floor with four broken pillars | None | None |
| Gate: the mine door | 404 to 414 | 4 to 2 | 4 m |  |  |
| 5 Road | 414 to 504 | 2 to 0 | Road 6 m wide, rails beside it. No cover from z 464 on | (0, 36, 554) | 5 wagons, 2 broken walls, a car |
| Bus | 504 | 0 | Stands across the road, the open door towards the player |  |  |

- **The gates do five jobs:** they hide that the giant moves, they switch the last place off and the next one on, they change color, fog and sound, they are a safe place (nobody is caught while a door closes), and they let you breathe.
- **The village street is 7.2 m of wet stone,** as wide as the space between its terraces.
- **The village is mostly open.** Khaled’s first look at the cubes: too many houses, too easy to hide. In the first version the lamp could not reach 39% of the ground, now it is 23%. Whoever takes the safe way is in the open for 68% of it instead of 46%.
- **The stretches in the open get longer:** 6 m at the start, 14 m on the market, 20 m over the bridge, 16 m on the tower square. The last hiding place is 19 m before the gate.
- **Three ways through the village:** on the ground from shade to shade (34 s without waiting), over the roofs and the water channel (26 s, 14 jumps, nearly no shade), and through the forest (30 s, only thin trunks, over a fallen tree).
- **You are on a mountain, so nearly every other top is lower than you.** Below the edge are clouds. Only the summit behind the village and the giant are higher.
- **You see the village from everywhere except the cave.** It stands on the top, so every light that goes out is visible when you look back. That gives looking back a second reason. From the road it is 450 m away, so there it is drawn 1.9 times as big and a little to the side, or nobody could count the windows.
- **Keep the view to the bus free.** You see its windows from the first second, exactly through the first street. So near x 0 nothing in the later places may be higher than `64 - 0.12 × (z + 9)`: 49 at z 114, 39 at z 194, 25 at z 314, 14 at z 404. Higher things stand left of x -4. That is why the lamp stands on the right.
- **Distances between two hiding places:** 8 to 20 m. Only the broken bridge is longer: 24 m.
- **Two ways through every place:** a safe one on the ground and a fast one higher up. This makes the places rich without a new rule or a new key.
- **A small sign with a bus, lit in gold,** shows the way in every place.
- **The exact place of every cube** is set while building, one place at a time, and tested by playing it.

## Where the light looks

Each part has its own list of points. The light holds at a point, moves to the next one, and starts again after the last one. The points were moved by a script until every stretch was fair: at most about two seconds of waiting, and a blind run is caught in 20 to 45 of 100 cases.

**The light turns to the next part only while you are hidden.** Otherwise it would jump at you in the middle of an open stretch, and nobody could have seen that coming.

| Place | Half width | Speed | What it does |
|---|---|---|---|
| 1 Village | 3.4 m | 12 m/s | Searches street by street, seven parts with three to five points each. The start and the first crossing are never lit |
| 2 High grass | 4.5 m | 14 m/s | Seven parts with four points each |
| 3 Gorge | 4.4 m | 16 m/s | Five parts. Jumps from tower to tower and looks into the gaps between the clouds |
| 5 Road | 3 m | 18 m/s | Runs up and down the road. After z 464 it comes after you |

## Camera

Behind and a little above the hero. Without the mouse it looks towards the giant. The mouse turns it all the way around, a little behind your hand like a heavy film camera, and W runs where you look. Khaled chose this after playing the test room. When a house or a wall is in the way, it rises and looks over it, or it stays behind the house, and the hero shows through it as a pale outline (`Ghost.shader`). Nothing is cut open or dissolves into dots: only what hangs within 0.85 m of the lens is cut away, with one clean edge (`SeeThrough.hlsl`). Only where both do not help, as in the cave, it comes in over the shoulder. Under the roofs of the market hall and the tree house it ducks and looks out from below.

| Where | Behind the hero | Above | Looks | Lens |
|---|---|---|---|---|
| First street of the village | 10 m | 4 m | 4° down | 44° |
| High grass | 10 m | 4.7 m | 6° down, so no terrace edge hides you | 46° |
| Road | 10 m | 4 m | 1.5° down | 46° |
| Under the giant | 10.5 m, so you see the edge of the light behind you | 3.2 m | 5° up | 57° |
| In the gates | 6 m | 2.7 to 3 m | nearly straight | 50 to 54° |
| Market | 10 m | 4 m | 2° down | 45° |
| From the bridge to the gate | 9 m | 3.3 m | 3.4° up, so the lamp stays in the picture | 51° |
| Gorge | 9.5 m | 3.5 m | 1.5° down | 47° |
| Cave | 8 m | 2.7 m | 3° up | 58° |
| Gliding | 10% further | 10% higher | tilts 3° in turns | the same: the lens never changes for a jump, a glide or a landing |
| With the mouse | the same | the same | 15° up, 10° down, all the way around, 0.22 s behind the hand | the same |

The narrow lens has a price: in the gorge and on the road you do not always see the lamp. The beam and its spot on the ground stay visible. Watch in the test with players if they understand where the light comes from.

## Screens

- **While you play:** eight small windows in the top left corner. They go dark with the houses. Key pictures appear only the first time.
- **Title:** the living village, the logo (a picture, the same in every language), “Click to start”, settings (sound, music, mouse speed, language, and how fine the picture is: chooses by itself, fine or fast) and credits (who made the game, how AI was used, every model of another maker, textures, sounds, letters). The Windows build also has “Quit” here, and in the settings a switch between full screen and window. Bottom left only "Team Rei" with the seal.
- **Pause:** continue, start again, back to the title, sound, music, mouse speed, language. The camera never shakes and nothing flashes, so there is no switch for it. “Sound” makes everything quieter, “Music” only the music.
- **All lights lost:** the last window of the village. Its light dies, and somebody else looks out of it. Then you are back in your place with four lights.
- **End:** the village from above with the lights that still burn, and a card: lights saved, one sentence about the seats in the bus, time, best result, “Play again”, “Back to the title”.

## Texts

The Arabic and Chinese were written by Claude and still need a native reader.

| Key | English | Simplified Chinese | Arabic |
|---|---|---|---|
| start | Click to start | 点击开始 | انقر للبدء |
| skip | Hold to skip | 长按跳过 | اضغط مطولًا للتخطي |
| settings | Settings | 设置 | الإعدادات |
| credits | Credits | 制作人员 | الشكر والمصادر |
| back | Back | 返回 | رجوع |
| picture | Picture | 画面 | الصورة |
| pictureAuto | Chooses by itself | 自动 | تلقائي |
| pictureFine | Fine | 精细 | دقيقة |
| pictureFast | Fast | 流畅 | سريعة |
| quit (Windows) | Quit | 退出 | خروج |
| toTitle | Back to the title | 返回标题 | العودة إلى البداية |
| screen (Windows) | Screen | 屏幕 | الشاشة |
| screenFull | Full | 全屏 | كاملة |
| screenWindow | Window | 窗口 | نافذة |
| behind | Look behind you | 看看身后 | انظر خلفك |
| move | Move | 移动 | تحرّك |
| jump | Jump | 跳跃 | اقفز |
| look | Look around | 环顾四周 | انظر حولك |
| glide | Hold to glide | 按住滑翔 | اضغط مطولًا لتحلّق |
| space | Space | 空格 | المسافة |
| mouse | Mouse | 鼠标 | الفأرة |
| paused | Paused | 已暂停 | توقف مؤقت |
| goOn | Continue | 继续 | متابعة |
| startAgain | Start again | 重新开始 | ابدأ من جديد |
| sound | Sound | 声音 | الصوت |
| music | Music | 音乐 | الموسيقى |
| mouseSpeed | Mouse speed | 鼠标速度 | سرعة الفأرة |
| sure | Sure? Press again | 确定吗？再按一次 | متأكد؟ اضغط مرة أخرى |
| pause | Pause | 暂停 | إيقاف مؤقت |
| nightWon | The night won | 黑夜赢了 | انتصر الليل |
| everyWindowDark | Every window is dark | 所有的窗户都黑了 | كل النوافذ مظلمة |
| everyoneThere (8 lights) | Everyone is on the bus | 大家都上车了 | الجميع في الحافلة |
| emptySeat (4 to 7) | An empty seat never stays empty | 空座位不会一直空着 | المقعد الفارغ لا يبقى فارغًا |
| mostDark (1 to 3) | Most of the windows are dark | 大多数窗户都黑了 | معظم النوافذ مظلمة |
| playAgain | Play again | 再玩一次 | العب مرة أخرى |
| lightsSaved | Lights saved | 留住的灯光 | الأضواء التي أنقذتها |
| time | Time | 时间 | الوقت |
| best | Best | 最佳 | الأفضل |
| newBest | Your best so far | 你的最好成绩 | أفضل نتيجة لك حتى الآن |

This table is a copy of `Scripts/UI/Texts.cs`, which the game uses. The longer texts of the credits (who made it, how AI was used, the models of other makers, textures, sounds, letters) are only there.

## If time gets short

Khaled decided on 2026-12-23: all five places stay, and they are as rich as possible. What can still go, in this order:

1. The second drawn moment in the trailer
2. The four music layers: one track is enough. (Not needed: they are in)
3. The fast way through a place, when the safe one is not finished yet

Never cut these: the five places, the bus, the shadows of the light, the lights on the mountain that go out, sound, and the test of both builds: the Windows download and the web build in a real browser.

## Similar games

- **The parts are known.** Things that stop while you look at them: the Weeping Angels from Doctor Who, SCP-173, the ghosts in Super Mario. [My Little Bunny](https://xoridof.itch.io/mylittlebunnychapter1) is a horror game with a rabbit that you scare off by looking at it. [A Long Walk Home](https://basalttower.itch.io/a-long-walk-home) has a dark way and a bus. Big creatures that search with a light: [Sky: Children of the Light](https://sky-children-of-the-light.fandom.com/wiki/Creatures) and the Eyes in Little Nightmares.
- **The mix is ours, as far as we know.** Two short searches on 2026-12-23 found no game with one danger in front that you must hide from and one behind that you must look at. We have not played the games above. Search again before we say it in public.
- **When someone says “this is like the Weeping Angels”,** the answer is: you cannot just stare at it, because the light is behind your back then. Protect that.
