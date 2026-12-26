# Game design

Name: Don't Look Away. New direction from Khaled on 2026-12-23: one map with five different places, something that follows you, and a bus out. It replaces the valley you play four times (last version: commit a211da4). In this file "you" is the player. How the parts fit together is in `docs/tech-spec.md`.

**You are small, it is night, and the last bus leaves from the bottom of the mountain. In front of you a giant searches with its light. Behind you something follows, and it only stops while you look at it. Two dangers, one pair of eyes.**

Khaled decided: the village on top of the mountain, five connected places that all look and hide differently, something that follows you, the jump as a throw, no dash, the bus at the end. Everything else here is Claude’s proposal. Khaled played it once from start to end (2026-12-24) and ordered 35 changes. The rules on this page are the ones after them, with what he answered in the night to 2026-12-25: a key to look behind you, a view that turns to what has caught you, a tease on the end card. In the night to 2026-12-26 places 3, 4 and 5 changed on his order, because they did not carry the idea far enough (two dangers, one pair of eyes): the gorge has narrow ways and something follows you there, the cave is full of figures that look like it, the road is a run, and it slips into the bus behind you. No person has played that yet. Later on 2026-12-26 he decided to keep the new gorge and ordered three more things: walkways that fall, cover that breaks, and a small story on top of the game. No person has played those either. No stranger has played the game. The cube tests of gate 2 decide.

## Khaled’s rules

Khaled's own words from 2026-12-22. Every gate is judged against them. If a change breaks one of them, stop and tell Khaled.

| His rule | How the game keeps it | Tested at |
|---|---|---|
| Fully 3D | Everything is a 3D model, also the hero and the giant. No flat sprites. | Gate 4 |
| Distinctive stylized art direction | A rainy teal night, gold only for the goal and the way, one pale green light. Real worn materials on crooked toy shapes. | Gate 3 |
| One immediately understandable objective | Get to the bus. A golden beam stands over it, and you see it from every open place. | Gate 2 |
| Two or three interconnected mechanics | Three: the light in front, the thing behind, and how you move. You can watch only one danger at a time. | Gate 2 |
| Satisfying movement | Run and throw yourself. Tested alone in a grey room before anything else. The glide is switched off since 2026-12-26, and Khaled keeps the new gorge: see "Numbers". | Gate 2 |
| Three to five minutes of interesting gameplay | Five places of 35 to 45 seconds for a new player, then the bus. An estimate, not measured. | Gate 5 |
| A meaningful ending | The bus takes everyone whose light still burns. You see the empty seats. In the last picture only the rabbit turns its head to what came along. | Gate 5 |
| Enjoyable even without understanding the story | You can play without reading a word. The rules are light, dark, and what is behind you. Whoever misses the four lines in the gates misses no rule. | Gate 2 |
| Expandable into a larger game | Chapter Zero is the first mountain. The bus drives to the next place. | Gate 7 |
| Feasible for a solo developer | Few rules, one giant that never walks, and no animation files: the rabbit and its twin have a real skeleton, and code turns the bones (`ToyRig.cs`). The places are rich in things, not in rules. Khaled brings models, Claude builds the simple ones in Blender, and the best-looking free models of other makers are taken with credit (`LICENSE-ASSETS.md`): `docs/assets-wanted.md`. | Gate 4 |
| English and Simplified Chinese, with Arabic preferred | About forty short texts in one table, in all three languages. A native reader still has to check Chinese and Arabic. | Gate 5 |
| Runs smoothly on an ordinary laptop in a browser | Only two places are switched on at a time, one light with shadows, and a picture that gets coarser by itself on a slow computer (`Quality.cs`). Since 2026-12-24 the Windows download is the main build, and the web build stays and must keep working. Measured on 2026-12-24 on a strong computer, to be measured once more at the end: the web build has 63.1 MB and 64 pictures per second with the processor four times slower, which is at the limit. An ordinary laptop is not tested. | Gate 4 |
| There has to be a motivation: losing means losing the city | Every mistake costs one of your eight lives, and a life is a house: one window of the village goes dark. When you look back, you see it on the mountain. | Gate 2 |
| An existing thing, applied in a different environment | Every part comes from one of your games and stands in a new place. | Gate 1 |
| It needs to look cool, also with cheap tricks | Night and fog end the world early. A gate between two places hides the change. Code turns the bones of the hero, so no animation file can look wrong. | Gate 4 |

## Rules

- **Goal:** get down the mountain and into the bus.
- **The light in front:** about a second in it and you are caught. In every place the time gets a little shorter: 1 s in the village, 0.6 s on the road. Whoever stands in the open for 4 s draws it closer.
- **The thing behind:** it walks exactly where you walked. What you can see of it never moves: it has a body only while you look at it. Look away and it is gone, and only its footprints come closer, left and right, with a little dust. (One exception: in the cave the real one stands at its place, for everybody to see, until you have walked past it.) From 12 m on the edge of the picture darkens, a little more with every step, so you also notice it without sound. Every time you look back it stands nearer, in another pose. If it touches you, you are caught.
- **Hiding helps only against the light.** While you hide, the other one comes closer. So nobody can wait for ever. Four pieces of cover do not last at all, and two walkways fall under you: see “More rules”.
- **Caught:** if it was the thing behind you, the view first swings round to it in 0.26 s, so you see what has you (`GameFlow.Caught`). Then a round eye closes around you, a small sign shows who it was (a red lamp, or the two eyes of the twin), one house in the village goes dark, and within two seconds you are back at your last safe place.
- **You have eight lives,** shown as eight lanterns in the corner. They are hidden while you play. When you lose one they come down, one lantern flickers and goes out, and after about 4.5 seconds they are gone again (`LightsLeft.cs`). Each life is also a house of the village and a seat in the bus.
- **No life left:** the night wins, and the place you are in starts again with four lives.
- **You never go back.** Each place ends at a gate, and behind it the next place begins.
- **At the end** you see your time and up to three stars: three under 2:00, two under 3:00, one for arriving (`Result.cs`).

### More rules

- **The giant never walks.** But behind every gate it sits somewhere else, closer to the bus. You never see it move.
- **Which house goes dark:** always the next one in a fixed order, so the lights on the mountain go out one after the other.
- **Water, or a fall:** one second later you are back at your last safe place. No life is lost.
- **Walkways that fall** (Khaled, 2026-12-26: “Standing still must cost something. On a bridge you cannot stop to look behind you.”). Two walkways of the gorge are rows of loose slabs. A slab cracks when you step on it: dust, a sound, and it trembles. A second and a half later it drops. Every slab counts for itself, so whoever runs across without stopping gets over. After a fall or a catch every slab lies there again. What follows you is not stopped: it walks on your way and needs no ground (`LooseSlab.cs`).
- **Cover that breaks** (Khaled: “Behind weak cover you cannot camp.”). Four pieces of cover are only old wooden planks on two posts: two in the gorge, two on the road. They hide you like every cover, for 5 seconds. In the last second and a half they creak and shake and bits fall. Then they fall over, and the light can see you there. Only the time counts in which they really stand between you and the lamp. When you leave, they forget it again, half as fast. They stand again after a catch, after a fall and when the place starts again. **You see which cover is weak:** old planks of wood. Everything that holds is stone, rock, cloth on a frame or a vehicle (`WeakCover.cs`).
- **Last safe place:** the last point on the ground where the light would not see you standing, for half a second, or the last gate. So high grass counts, also when you ran through it. In the cave it is the last hall you entered. A dark wall or house within 10 m that you ran past counts too, even when you did not stop there. A loose slab never counts (`SafePlace.cs`).
- **After a catch** the light looks elsewhere for 1.5 s, at a point at least 22 m from where it caught you, and the follower starts again behind you, 15 m, on the road 12 m, in the cave 10.5 m, always on the way you came (`Trail.CutBack`), never in front of you or beside you. If you wake up in the cave before the place where it stands first, it stands there again. If it catches you in the last sprint, the red chase ends too. Light and follower both wait until you have walked one metre, after a catch and at the start of every place. Behind a gate they also wait until the thought of the rabbit is gone (see “The story on top”). So you can always look around in peace first, and nobody loses a life while the hero just stands there.
- **On a slow computer everything slows down together.** No picture counts as more than 0.05 s (`GameFlow`), so the light and the follower never gain on a hero who runs.
- **The clock** starts with the first key press and ends when you are in the bus.
- **Best result:** the shorter time. How many lives are left does not count any more: the timer is for racing friends (Khaled).
- **The clock is hidden in your first game.** After one finished game it is shown small in the top right corner.
- **“Play again”** starts in the village without the four seconds of the opening.

## The five places

One map, always downhill. Every place has its own ground, its own things, and its own way to hide. You learn one new thing in each.

**The walk through all five, in words, is in [`docs/map.md`](map.md).** It says what you see, what stands where, the safe way and the fast way.

| Run | Place | How you hide | Light | Follower | What is new | How it ends |
|---|---|---|---|---|---|---|
| 1 | **The village** on top of the mountain. Stone and warm windows. | **Behind** houses and walls | Slow | No | The light, and that dark is safe | The village gate. You hear steps behind you |
| 2 | **The high grass.** Terraces of grass taller than you, scarecrows, a mill. | **Inside** the grass, but only while you stand still. On the last terrace in the turning shadows of the mill | Normal | Yes, for the first time | The follower. Standing still is safe from one and dangerous with the other | A mill at the cliff |
| 3 | **The gorge.** Broken stone bridges and narrow walkways between rock towers, a temple and a huge stone hand, above a sea of mist. | **Behind what stands beside the way:** a rock, a stretched bed sheet, the last post of a bridge, the wall of the temple, a finger, a nail. Two sets of old planks hide you too, but only for five seconds | Normal | Yes. It comes out of the mill behind you | An edge: you run along it while you look behind you. On the two walkways that fall you cannot stop for that. A fall costs a second and no life. The light never reaches the first bridge: a short time to breathe, and the most beautiful picture | The mouth of the cave |
| 4 | **The cave.** Glowing mushrooms, deep cracks, and nine figures that look exactly like what follows you. | **You cannot hide.** You can only look at it | None. The giant cannot see in here | Yes, and here it is at home. It stands between two of the figures until you have walked past it | Which one is real? The figures never move, and it does not move while you look at it. Every corner breaks your view, and then it walks | The old mine door |
| 5 | **The road.** Rails, rusty wagons, a dead petrol station, and the giant right above you. | **Beside wagons** that roll. The hiding place moves. Two old barriers of planks hold for five seconds | Fast, and faster from the middle on | Yes, a little faster and closer than before | Both at once, with no time left. Then 40 m without any cover | At the door you have to look forward, and you climb into the bus |

**The bus.** It stands across the road, so you see its warm windows and the open door in front of you. It pulls you from the first step: the warm light of its door lies on the wet road, you hear its engine from the mine door on, and it honks once when you step out. The light sweeps after you down the road, right behind your heels as long as you run.

**At the door the title pays off** (Khaled, 2026-12-26). To climb in you have to look forward, for about two seconds: a hop onto the step, a moment, the dive. That is when what follows you slips into the bus behind you. You hear its steps come up the road to the door and see a little dust, never itself. From the door on nothing can catch you. The door closes, and the bus drives between the giant’s feet out of the haunted place.

**The ending:** you look out of the back window. On the mountain the windows burn that you have not lost. Everyone who lived behind one of them sits in the bus. For every house that went dark a seat stays empty. In the lower dark bar of the film stands one sentence about the seats, where it means something. When the bus drives into the tunnel, what follows you sits down in one of the empty seats. The one beside it does not react. If you still have all eight lives, there is no free seat for it. Then the passengers greet you: one lantern after the other jumps up, from the last row to the first, twice. After that it stands at the end of the aisle, a step behind the rabbit, and they greet once more while it stands there. Nobody looks at it. The sentence says “Everyone is on the bus”.

**Nobody else sees it** (Khaled, 2026-12-26). The last picture is the same in both endings: the rabbit at the back window, seen from the aisle. It turns its head round to what came along (1.3 s), looks at it (2 s), and the picture closes. When it begins to turn, its fifth thought comes: “Nobody else can see it.” (see “The story on top”). It is the only one in the bus that turns. With all eight lives you see what it looks at. With a lost life that one sits behind the camera. No reflection in the window, no second twist.

**It is in the bus every time.** Until 2026-12-26 the perfect game was the only one in which you really escaped, because with all eight lives it stayed behind on the road. That was Claude’s proposal. Khaled’s order for the story has it in the aisle, so this question is answered. **Khaled still has to say:** with a lost life the one in the seat turns its head to the camera before the rabbit turns. It did so before, and it still does.

## The story on top

Khaled’s decision of 2026-12-26: “What follows the rabbit is not a monster that hunts it. It is the part of itself that it wants to leave behind on the mountain. Only the rabbit can see it. That is why it stands still when you face it and comes closer when you look away.” **The game never says what it is.** The player works it out. No key, no rule and no screen is new: only what the rules mean.

It is told in the four gates, and once more in the last picture of the bus. In each gate the rabbit thinks one line (`Thoughts.cs`): small, ivory, low in the picture, without a box, like the sentence in the bus. It comes once in a game and goes by itself, and you keep the controls the whole time. The village has no line, because nothing follows you there yet.

| Gate | When | The line (Khaled’s first draft) | How long |
|---|---|---|---|
| 1 The village gate | You hear steps for the first time | “Nobody is there. Nobody is ever there.” | 3.6 s |
| 2 The mill | You have seen it in the grass | “It only stands still while I look.” | 3.3 s |
| 3 The mouth of the cave | It has followed you across the gorge | “It knows every step I take.” | 2.9 s |
| 4 The mine door | After the cave | “If I reach the bus, it stays here.” | 3.3 s |
| 5 No gate: the bus | The last picture, when the rabbit turns its head to what came along | “Nobody else can see it.” (Claude’s first draft) | 2.7 s |

- **The safety of a gate lasts as long as its line** (Claude’s change to the idea). A gate is only about 1.2 s of running, and a line needs about three seconds to be read. So a line cannot end inside its gate, and whoever stopped behind the door to read could be caught while reading. Now the light does not look and what follows does not walk until the line is gone. The price: up to about 2.5 s more safety at the start of three places, once in a game. (In the cave the real one waits at its place anyway.)
- **The fifth line is for players who did not get it** (Khaled, 2026-12-26, after seeing the story: “let him make the meaning clear for the players just in case they don't get it”). It says the rule in plain words and still gives the thing no name. It stands in the picture just above the low bar, so the sentence of the ending stays as it is. Nothing waits for it, because nothing can catch anybody in the bus. The last picture is half a second longer for it.
- **Open for Khaled, Claude’s proposals:** the wording of the fifth line. If it should be clearer still, there are two stronger ways, both not built: another sentence under the picture for the ending with all eight lives, or a short line on the result card. Claude’s opinion: the fifth line is enough. Anything that names the thing breaks the rule that the game never says what it is.
- **How long a line stays:** 1.3 s and 0.06 s for each letter of its English text, the same in every language.
- **A voice can come later without new code** (ElevenLabs, not made yet): a sound with the name `thought_1` to `thought_5` in `audio/cues.tsv`, or `thought_1_ar` and `thought_1_zh` for the other languages. Then the line stays as long as the voice speaks and half a second more. The last picture of the bus waits for its line too, up to five seconds longer, so a voice for the fifth line is not cut off.
- **One line of code turns all five off:** `Thoughts.On`.

## The first minute

| When | What happens |
|---|---|
| Before the click | The title over the living village, soft and still (only the giant’s green light and the rain move), with the logo, settings, credits and one golden ticket: “Click to start”. With the click the picture gets sharp. Browsers block sound, keys and catching the mouse until the first click. |
| 0 to 4 s | Far below, the row of warm bus windows switches on under its golden beam and the bus honks. Then the light sweeps over a small empty hut, and its window dies. Now everybody knows where to go and what is dangerous, without a word. The hut is a ninth one and does not count. |
| 4 s | The game begins: from now on the light can catch you. You could already run before. No card says how to walk, jump or look around: everybody knows these keys (Khaled). |
| About 8 s | The first crossing. The light never reaches it, so nobody is caught in the first seconds. |
| About 12 to 35 s | Real crossings from house to house. |
| About 40 s | The village gate. It closes behind you. Then steps, and nobody there when you look. In the grass the rabbit turns around by itself, and it is there. |

## The follower

- It walks along the trail that the hero leaves. So it needs no path finding and can never get stuck, and it is simple to build.
- **Seen** means: the hero looks towards it, it is inside the picture, and at least two of four points on its body are free to the camera or to the eyes of the hero. What you have found once you do not lose behind a post. Around a corner it walks. Only looking back stops it. Looking at one of the figures in the cave does not. When you run and the camera sees the way behind the hero, you see its footprints there, never itself.
- **It never falls back further than 15 m,** on the road 12 m, in the cave 10.5 m. When it is further away it hurries, and nobody sees that. So standing still is just as dangerous after a long run as at the start, and in the cave you have less than two seconds.
- **It only stands on ground.** Where your way goes through the air, it waits at the edge and is on the other side a moment later. So it crosses every ledge and every gap of the gorge. It never stands right in front of the camera. In a new place it comes through the closed door behind you, and only when you are far enough ahead. The cave is the one exception.
- **In the cave it does not come in behind you: “which one is real?”** (Khaled, 2026-12-26). Nine figures stand there that look exactly like it. They never move, make no sound and cannot catch you (`Likeness.cs`). The real one stands behind the first crack between two of them. It starts only when you are about ten metres of your way past it and it is not in the picture. Near it you may stand as long as you like. In the cave the real one only stands in three quiet poses, the same as the figures (`TwinStance.cs`): straight, the head on its shoulder, one arm a little raised. One figure leans on a wall, the real one never does. So only the place tells you which one it is.
- **In the grass it is a little slower** (4.0 m/s), because there you meet it for the first time, together with the light. In the cave it is a little faster than you (5.6 m/s, you run 5.4), because there it is the only danger: who runs without a mistake gets through, one stumble and you have to look back. In the gorge it has its normal speed (4.5 m/s). On the road it is a tenth faster than that (4.95 m/s) and stays closer.
- **The mine door makes you look back.** At the end of the cave stands an old, heavy door. It wakes up when you are 14.5 m away and creeps up by 24 cm a second. Warm light falls out below it, over the pillars behind you. The follower is faster than the door: you have to turn round and hold it with your eyes, and the light on the pillars tells you when you can go. After about 4 seconds there is room for you. It opens again from the start after a catch.
- It is slower than you, except in the cave. Whoever runs gets away, whoever hides or hesitates does not.
- **The first time, the game shows it to you** (`GameFlow.Notice`). In the high grass, when it comes nearer than 13 m, which happens the first time you stop or hide, the rabbit stops. Two dark bars close in like in a film, the view turns to what stands behind you, holds for a second and turns back: about two seconds in all. Nothing can catch you meanwhile, and the light stands still. After that it is dangerous. It happens once in a game. Who has already looked at it from near does not get it.
- **This is an exception, ordered by Khaled,** to the rule that the game never takes the camera away between the opening and the ending. It replaces the old card "Look behind you", because a scene says it better than a card. There is no other exception while you play. (When it catches you the view turns to it too, but then the game already stands still.)
- **Right after it, one card names the key:** "Hold to look behind you", Q. It stays for 8 seconds at most, and goes as soon as you have used the key (`Hints.cs`). It comes only after this scene, so once in a game.
- After that only one thought of the rabbit says it once more, in the mill (“It only stands still while I look.”), and the old door at the end of the cave cannot be passed without looking back. If new players understand that, only the test with people can say.
- **In the high grass you hear it rustle,** also when you stand still yourself.
- **You must hear it.** You cannot see both dangers, so its steps get louder when it is near and stop when it stops. In the gorge they are 1.5 times as loud, because the wind is wide and you look forward to jump. The light has its own tone. Without sound this idea does not work.
- It is the dark twin of the rabbit, sewn wrong: 2.2 m high and too thin, the seam across its face, button eyes that do not match, one ear too long and one torn off, stuffing that shows.

## Numbers

Tune them in the settings asset while playing, then correct them here. **Changed on 2026-12-25:** Khaled found the rabbit too fast and its jump too long for something so small. It is a tenth slower now, and what follows and the giant's light became a tenth slower with it, to keep every way as fair as it was. A virtual player has played every way with the new numbers and was not caught. No person has played them yet. **Changed again on 2026-12-26:** the gorge, the cave and the road, and later that day the walkways that fall, the cover that breaks and the four lines. The tool that measures how fair the light is still let the rabbit run 6 m/s until that night: see "Where the light looks".

| What | Value | Why |
|---|---|---|
| Hero | 1 m tall, 0.7 m wide | Houses are 5 to 6 m, the lamp is 36 m above the ground where the giant sits |
| Run | 5.4 m/s, full speed after 0.12 s, stops in 0.08 s | It was 6. The rabbit is small, so it moves like something small |
| Throw: a jump with a direction | 8.0 m/s forward (it was 8.5), 1.35 m high after a crouch of 0.06 s, in the air for 0.73 s, lands after about 5.8 m on flat ground (computed). In the air you steer only a fifth as well. Pulling back lands it after 3.4 m (computed) | You throw your whole body. It is a decision, not a hop. After the landing you slide a little on your belly, but never into a hole deeper than 4 m |
| Getting up | 0.35 s on the belly, slides 1.5 m. No jump until you stand. A press in that time is remembered | Without it, jumping would always beat running. Throw after throw is about 6.6 m/s (computed), so good players get a little more speed |
| Jump without a direction | Straight up, 1.35 m. A short press gives 78% of it | For ledges. Lower and softer since Midnight Rain: Khaled asked for it |
| Limits for building | Ledges up to 1.0 m are easy, from 1.3 m on impossible. Gaps up to 4.2 m are easy, more than 5.2 m is hard (computed) | The measured limits belong to the throw of 8.5 m/s: 4.5 m easy, 5.5 m hard, 5.1 m that ends 1.0 m higher works every time, 1.28 m up over 4.6 m does not. With 8.0 m/s every throw is 6% shorter. The virtual player still gets over every gap of the map. Measure again before you build a longer one |
| Forgiveness | A jump still works 0.10 s after the edge, and a press 0.12 s too early counts | Players never notice it. They only feel good |
| Narrow ways in the gorge | Walkways 1.7 to 1.8 m wide, bridges 2.2 to 2.6 m. They carry you 22 cm further on each side than you see. Eight jumps of 2.4 to 3 m. Each goes along the piece you land on, and that piece is 4 m long or more (`tools/world/Ledges.cs`) | They look narrower than they are. A throw flies 3.4 to 5.8 m, and then the rabbit slides. The first draft had ledges across the jump, and the virtual player flew over them |
| Walkways that fall | Two in the gorge: from the first tower to the second (5 slabs) and the last one before the cave (4 slabs). A slab drops 1.5 s after the first step on it (measured 1.52 s). No slab is longer than 2.5 m. After a fall the rabbit is back on the ground after 0.85 to 0.87 s | 2.5 m is half a second of running. For a whole walkway 1.5 s would not be enough: the last one is 8.6 m long and takes 1.6 s, and the landing of the jump comes before it (Claude’s finding) |
| Cover that breaks | Holds 5 s while it hides you, the warning of 1.5 s included (measured: the first creak after 3.5 s, it falls after 5.0 s). Forgets at half the speed when you leave | In the gorge you wait 2.7 s at most for a clean run (see “Where the light looks”). On the road between hiding places 1 and 2 it can be 4.3 s, so there five seconds leave little room. A proposal: nobody has played it |
| A thought in a gate | 2.9 to 3.6 s on the screen. So long nothing can catch you | See “The story on top” |
| Glide. **Switched off since 2026-12-26** | The switch is `Map.GorgeOld` in `tools/world/Gorge.cs`: set it to true and run `tools/world/all.sh`, and the old gorge, the key, the golden card and the rising air are back. Khaled decided on 2026-12-26 to keep the new gorge, so it stays off. With the switch on: hold Space in the air, falls 1.6 m/s, flies 8 m/s, from the gorge on (`GameFlow.Enter`) | 5 m forward for every metre down. No object gives it: a feather on a stone said nothing to the player (Khaled) |
| Rising air (in the code: `WarmAir`). **Switched off with the glide** | Four columns with 2.5 m radius in the old gorge, lift you at 7 m/s | You need them there. You see thin pale lines that climb, nothing else: "literally just air" (Khaled) |
| Light | A real cone, 3 to 4.5 m to each side. It falls flat, so the spot is about four times as long. Its rim on the ground is ragged and drifts a little, but what catches you is still the clean cone. Holds 0.2 to 1.6 s, then moves 10.8 to 16.2 m/s, on the second half of the road 19.8 m/s, with a soft start and stop: the speed of the place times 0.9 (`LightSettings.pace`) | It searches the part where you are |
| Caught by the light | Village 1 s, high grass 0.9 s, gorge 0.8 s, road 0.6 s. In the dark the counter empties twice as fast | The first 40% of that time it is only suspicious: that is your warning. In the first part of the village everything takes 2.5 s, until the light has once passed near you while you stood still in the dark. Only the ground under you counts: where it is dark you are safe, also when your ears look over the wall |
| Standing in the open | After 4 s the light comes to look at that spot, then it goes on with its round | Nobody waits for ever in the middle of a path |
| It has lost you | It looks where it saw you last, where you ran, and at two hiding places beside it. 2.5 s, with the follower 1.5 s | You can stay in the dark or double back |
| Follower | 4.5 m/s, in the grass 4.0 m/s (0.88 of it), in the cave 5.6 m/s (1.24 of it), on the road 4.95 m/s (1.1 of it). Starts 15 m behind you, on the road 12 m, in the cave 10.5 m, never falls back further, catches at 1.2 m. You see it only in steps of 1.9 m, each with a new pose | You can stand still for about 3 s, in the grass 3.5 s, on the road 2.2 s, in the cave 1.7 s (computed) |
| Grass | Hides you when you are slower than 0.5 m/s. Islands of 5 to 7 m, 1.4 to 1.8 m high | Taller than you, so you see that it can hide you |
| Wagons | 3 m long, 2.2 m high, roll at 4 m/s | Slower than you run, so you have to wait beside them |
| Look behind you | Hold Q, the right mouse button or the left shoulder button of a gamepad. The view swings round in 0.16 s, and back when you let go (`MouseLook.cs`) | Only the view turns. The rabbit keeps running where it ran, so nobody runs back into what follows. While you hold the key it does not run over an edge: it goes on along the edge or stops. A throw still works (`HeroMove.AwayFromTheEdge`, since 2026-12-26). It is as good as turning the mouse: what the view sees stands still |
| Last 40 m | The light comes after you. While you run, its edge stays 1.6 to 2.7 m behind you. When you stop, it comes at 4.6 m/s | It feels like the end, but whoever keeps running makes it |
| Climbing into the bus | About two seconds: the view turns to the door in 0.3 s, a hop onto the step 0.5 s, a moment there 0.45 s, the dive 0.5 s (`GameFlow.DriveOut`) | You have to look forward, and that is when it slips in behind you. Nothing can catch you any more |
| Stars | Three under 2:00, two under 3:00, one for arriving | A reason to race. Khaled's own run took under four minutes. If two minutes is right, only players can say |
| Caught from behind | The view turns to it in 0.26 s, before the dark closes | You see what has caught you. The way back still takes under two seconds in all |
| Return | Under 2 s | A mistake costs a life, not your patience |
| Help nobody sees | Caught three times in one place: light and follower get 15% slower there, and the light begins its rounds far from where it saw you last | Without the second part, whoever runs off at once meets the light at the same spot again and again |  |

## Map

Metres. x is right, y is up, z is forward, always towards the giant and the bus. Hero start (0, 60, 1). The path swings about 15 m to the left and right, so nobody sees the whole place at once.

| Part | z | Height | Path | Where the lamp is | How many hiding places |
|---|---|---|---|---|---|
| 1 Village | 0 to 104 | 60 to 47.5 in four steps: top 60, street down to the market at 54, ravine of 6 m, lower village 50, tower square 47.5 | Two streets, one big open market, a bridge with a gap of 2.8 m. Forest on the right at x 22 to 52, rocks and the summit on the left | (48, 104, 176) | 11, plus the tree trunks |
| Gate: village gate with a dark passage | 104 to 114 | 47.5 to 45.5 | 4 m, at x -14 to -10 |  |  |
| 2 High grass | 114 to 194 | 45.5 to 33.5, six terraces of 2 m, then a ramp to the mill | Open slope, 30 m wide, its middle at about x -14. The left half of the last terrace has slid into the gorge | (14, 80, 249) | 9 grass islands, a big hay ball, then the shadows of the sails |
| Gate: the mill | 194 to 206 | 33.5 | 5.4 m |  |  |
| 3 Gorge | 206 to 314 | 33.5 to 20 | A broken bridge from the mill, a walkway with a bend, a long broken bridge to the temple, short pieces of walkway to the hand and the broken finger, a last walkway to the mouth. The walkway with the bend and the last one fall under you. Between them two rock towers, the temple tower and the stone hand, as before | (18, 60, 372) | 6: a rock, a bed sheet, the last post of the long bridge, the wall of the temple, a finger, a nail. `Map.DarkOn("gorge")` checks that they are dark. Weak cover does not count: old planks on the long bridge and on the way to the hand |
| Gate: the mouth of the cave | 314 to 325 | 20 | 5 m |  |  |
| 4 Cave | 325 to 404 | 20 to 4 | Three halls, corridors of 5 m (7.5 m where they go sideways, so the camera has room), a corner every 15 to 20 m, a crack of 4 m and a hall without a floor with four broken pillars. Nine figures: two beside the real one behind the first crack, two at the ends of corridors, two on shelves in the walls of the deep hall, three in the last hall | None | None |
| Gate: the mine door | 404 to 414 | 4 to 2 | 4 m |  |  |
| 5 Road | 414 to 504 | 2 to 0 | Road 6 m wide, rails beside it. No cover from z 464 on | (0, 36, 554) | 5 wagons, 2 broken walls, a car. Weak cover does not count: two old barriers of planks on the left half, at about z 435 and z 462 |
| Bus | 504 | 0 | Stands across the road, the open door towards the player |  |  |

- **The gates do six jobs:** they hide that the giant moves, they switch the last place off and the next one on, they change color, fog and sound, they are a safe place (nobody is caught while a door closes, or while a line stands there), they let you breathe, and in each of them the rabbit thinks one line.
- **The village street is 7.2 m of wet stone,** as wide as the space between its terraces.
- **The village is mostly open.** Khaled’s first look at the cubes: too many houses, too easy to hide. In the first version the lamp could not reach 39% of the ground, now it is 23%. Whoever takes the safe way is in the open for 68% of it instead of 46%.
- **The stretches in the open get longer:** 6 m at the start, 14 m on the market, 20 m over the bridge, 16 m on the tower square. The last hiding place is 19 m before the gate.
- **Three ways through the village:** on the ground from shade to shade (34 s without waiting), over the roofs and the water channel (26 s, 14 jumps, nearly no shade), and through the forest (30 s, only thin trunks, over a fallen tree). These times were measured when the rabbit ran 6 m/s. Now they are about a tenth longer.
- **You are on a mountain, so nearly every other top is lower than you.** Below the edge are clouds. Only the summit behind the village and the giant are higher.
- **You see the village from everywhere except the cave.** It stands on the top, so every light that goes out is visible when you look back. That gives looking back a second reason. From the road it is 450 m away, so there it is drawn 1.9 times as big and a little to the side, or nobody could count the windows.
- **Keep the view to the bus free.** You see its windows from the first second, exactly through the first street. So near x 0 nothing in the later places may be higher than `64 - 0.12 × (z + 9)`: 49 at z 114, 39 at z 194, 25 at z 314, 14 at z 404. Higher things stand left of x -4. That is why the lamp stands on the right.
- **Distances between two hiding places:** 8 to 20 m. The broken bridge is longer: 24 m. Since 2026-12-26 the longest is in the gorge, over the walkway that falls to the second tower: about 28 m of way (computed), 5.6 s in the open.
- **Two ways through every place:** a safe one on the ground and a fast one higher up. This makes the places rich without a new rule or a new key. The new gorge has only one way so far.
- **No signs show the way.** The golden beam over the bus and the lanterns do (Khaled had the bus signs taken away, and the last one, the lit board over the village gate, is gone too). The timetable at the gate stays: it tells of the one bus and does not point anywhere.
- **Everything that stands somewhere has a reason,** or it goes. Taken away on 2026-12-25: lantern posts in the cave (one stays in the mine) and on the road, crystals on walls, loose flower pots, two of three far houses, firs on stone cubes beside the high grass, the pale plates on the gorge islands, a washing line that hung twice.
- **The exact place of every cube** is set while building, one place at a time, and tested by playing it.

## Where the light looks

Each part has its own list of points. The light holds at a point, moves to the next one, and starts again after the last one. The points are moved by a script until every stretch is fair: at most about two seconds of waiting, and a run that never looks is caught in part of the cases.

**Measured on 2026-12-26 with the true speed of the rabbit** (`Map.Fair`):

| Stretch | Caught in 100 blind runs | Longest wait for a run that gets through | Longest wait for a clean run |
|---|---|---|---|
| Gorge, start to hiding place 1 (the first bridge) | 0, the light never reaches it | 0 s | 0 s |
| Gorge, 1 to 2 (the walkway that falls, 5.6 s in the open) | 35 | not written down | 2.3 s |
| Gorge, 2 to 3 (the long bridge) | 36 | not written down | 2.7 s |
| Gorge, 3 to 4 | 0 | 0 s | not written down |
| Gorge, 4 to 5 | 19 | not written down | 2.1 s |
| Gorge, 5 to 6 | 42 | not written down | 2.7 s |
| Gorge, 6 to the mouth (the last walkway) | 33 | not written down | 2.3 s |
| Road, start to hiding place 1 | 0 | 0 s | not written down |
| Road, hiding place 1 to 2 | 45 | 1.9 s | 4.3 s (in the middle 0.4 s) |
| Road, hiding place 2 to the last cover | 42 | 2.0 s | 2.4 s |
| Road, over the wagons | 25 | not written down | not written down |

“Gets through” means: seen perhaps, but not caught. “Clean” means: never longer in the light than a glimpse. The numbers of the gorge are from later that day, after two walkways had become loose and their two hiding places were gone. Before, the first bridge had 0 and the other stretches up to the last hiding place 30 to 42 of 100, with at most 2.3 s of waiting for a run that gets through. The weak cover on the road changed none of its numbers.

**In the gorge the tool’s light is one metre wider than the real one** (`Wider` in `tools/world/Time.cs`). A throw carries the rabbit up to 1.3 m above the walkway, and the beam comes from high in front, so up there it reaches further. The tool had said “not lit” where the rabbit in the air was lit. The light there is also tuned for clean runs now, for somebody who waits and watches (`Map.Tune`, the parameter `clean`).

**The older numbers were too kind, in every place.** The tool (`tools/world/Time.cs`) still let the rabbit run 6 m/s after it had become slower (5.4 m/s) on 2026-12-25. This page used to say "20 to 45 of 100" for all places. **The village and the high grass were measured with the true speed later that night, and nothing was changed there.** The village, on its safe way: 0 to 44 of 100 blind runs are caught, and you wait 2.9 s at most. The high grass: 0 to 47 of 100, and on one stretch, from hiding place 2 to 3, you may wait up to 3.5 s. That is more than the two seconds we want.

**The light turns to the next part only while you are hidden.** Otherwise it would jump at you in the middle of an open stretch, and nobody could have seen that coming.

| Place | Half width | Speed | What it does |
|---|---|---|---|
| 1 Village | 3.4 m | 10.8 m/s | Searches street by street, seven parts with three to five points each. The start and the first crossing are never lit |
| 2 High grass | 4.5 m | 12.6 m/s | Seven parts with four points each |
| 3 Gorge | 4.4 m | 14.4 m/s | Six parts with four points each (seven, until two hiding places went on 2026-12-26). Sweeps the walkways and bridges and looks into the gaps between them. The first bridge is never lit. The last stretch before the mouth is lit since the light was tuned again on 2026-12-26 (33 of 100 blind runs are caught there) |
| 5 Road | 3 m | 16.2 m/s, from hiding place 2 (z 442) on 19.8 m/s | Three parts with four points each. Runs up and down the road, pale green while it searches. All its stops of one round together take 1.7 and 1.9 s in the first two parts and 1.2 s in the last one, before 2026-12-26 it was 2.4 to 2.7 s. After z 464 it comes after you |

In the builder (`tools/world/`) these speeds stand as 12, 14, 16, 18 and 22. The game multiplies them by 0.9.

## Camera

Behind and a little above the hero. Without the mouse it looks towards the giant. The mouse turns it all the way around, a little behind your hand like a heavy film camera, and W runs where you look. Khaled chose this after playing the test room. When you stand still and look behind you, the rabbit turns around and looks there too, and a jump goes where it looks. The key for looking back (Q, right mouse button, left shoulder button) is something else: it turns only the view, for as long as you hold it, and the rabbit runs on, but not over an edge. At the door of the bus the view turns forward by itself and stays there while the rabbit climbs in. When a house or a wall is in the way, it rises and looks over it, or it stays behind the house, and the hero shows through it as a pale outline (`Ghost.shader`). Nothing is cut open or dissolves into dots: only what hangs within 0.85 m of the lens is cut away, with one clean edge (`SeeThrough.hlsl`). Only where both do not help, as in the cave, it comes in over the shoulder. Under the roofs of the market hall and the tree house it ducks and looks out from below.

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
| Gliding (switched off since 2026-12-26) | 10% further | 10% higher | tilts 3° in turns | the same: the lens never changes for a jump, a glide or a landing |
| With the mouse | the same | the same | 15° up, 10° down, all the way around, 0.22 s behind the hand | the same |

The narrow lens has a price: in the gorge and on the road you do not always see the lamp. The beam and its spot on the ground stay visible. Watch in the test with players if they understand where the light comes from.

## Screens

- **While you play:** nothing. The eight lanterns in the top left corner are your lives, and they only come down for a few seconds when you lose one. From the second game on a small clock stands in the top right corner. One card is shown, and it goes for ever once you have done it: “Hold to look behind you” with the key Q, a small night-blue ticket in the lower left corner, right after the scene in which the rabbit sees what follows it (8 seconds at most). A second card belongs to the glide and is **switched off with it** since 2026-12-26. With the switch on it comes when you enter the gorge: a **golden** card in the upper middle of the screen. Over it stands “New: your ears can carry you”, on it the key Space and “Hold in the air to glide”. It stays until you have glided for half a second (Khaled had not noticed that he could glide). In each of the four gates one thought of the rabbit stands low in the picture for about three seconds, once in a game: small, ivory, no box.
- **Something follows you:** two dark film bars for about two seconds, no text (see “The follower”).
- **Title:** the living village, soft, seen by a camera that stands still while the giant’s green light searches it, so the letters are the sharpest thing in the picture. The logo (a picture, the same in every language, without strings), “Click to start” as the one golden ticket, and settings (sound, music, mouse speed, language, and how fine the picture is: chooses by itself, fine or fast) and credits as small night-blue ones. The Windows build also has “Quit” here, and in the settings a switch between full screen and window. The languages stand bottom right. **No name of the team and no name of the jam:** both are only in the credits (Khaled).
- **Credits:** five short lines: who made it and for which jam, which AI did what, every maker of a model by name, textures and sounds, and where everything stands in full. A sixth line names the models made with Tripo 3D that are really in the game (`Texts.TripoModels`), since 2026-12-25. Under them the addresses of the GitHub repository and the website.
- **Pause:** continue, start again, back to the title, sound, music, mouse speed, language. The camera never shakes and nothing flashes, so there is no switch for it. “Sound” makes everything quieter, “Music” only the music.
- **How the menus look:** a sheet of night-blue cloth with a stitched hem, tickets as buttons, and a short seam with a red cross under every headline. One ticket on each screen is golden: the start, or the button you are on (and the language you have chosen). The red cross in the corner of a sheet closes it. The rules are in `docs/art-bible.md`.
- **No life left:** the last window of the village. Its light dies, and somebody else looks out of it. Then you are back in your place with four lives.
- **In the bus:** the drive out is a film between two dark bars. They close in when the door shuts: the climb before it is still the game. First you see the bus drive off, from the empty road, then the mountain out of the back window, then the seats, and last the rabbit at its window, which turns its head. There its fifth thought stands in the picture, just above the lower bar. From the door to the end card it takes about 26.5 s with all eight lives and 22.3 s with fewer (measured, more than four seconds longer than before the last picture). In the lower bar stands one sentence, from about ten seconds after you have reached the door to the end: “Everyone is on the bus”, “An empty seat never stays empty” or “Most of the windows are dark”.
- **End:** the village from above with the windows that still burn, and a small card: up to three stars, your time, the best time, “Play again”, “Back to the title”, and under them “Chapter Zero. More is coming.” and in gold “Next stop: Borrowed Shade.” That is the name of stage 2 (`docs/stage-2.md`).

## Texts

The Arabic and Chinese were written by Claude and still need a native reader. All of them side by side: `docs/texts-to-check.md`.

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
| glideNew (over the golden card, not shown while the glide is switched off) | New: your ears can carry you | 新能力：耳朵能带你飞 | جديد: أذناك تحملانك |
| glide (on the golden card, not shown while the glide is switched off) | Hold in the air to glide | 在空中按住即可滑翔 | اضغط مطولًا في الهواء لتحلّق |
| lookBack | Hold to look behind you | 按住回头看 | اضغط مطولاً لتنظر خلفك |
| space (the key on the golden card, not shown either) | Space | 空格 | المسافة |
| paused | Paused | 已暂停 | توقف مؤقت |
| goOn | Continue | 继续 | متابعة |
| startAgain | Start again | 重新开始 | ابدأ من جديد |
| sound | Sound | 声音 | الصوت |
| music | Music | 音乐 | الموسيقى |
| mouseSpeed | Mouse speed | 鼠标速度 | سرعة الفأرة |
| sure | Sure? Press again | 确定吗？再按一次 | متأكد؟ اضغط مرة أخرى |
| nightWon | The night won | 黑夜赢了 | انتصر الليل |
| everyWindowDark | Every window is dark | 所有的窗户都黑了 | كل النوافذ مظلمة |
| everyoneThere (in the bus, 8 lives. It still stands there when it stands in the aisle) | Everyone is on the bus | 大家都上车了 | الجميع في الحافلة |
| emptySeat (in the bus, 4 to 7) | An empty seat never stays empty | 空座位不会一直空着 | المقعد الفارغ لا يبقى فارغًا |
| mostDark (in the bus, 1 to 3) | Most of the windows are dark | 大多数窗户都黑了 | معظم النوافذ مظلمة |
| playAgain | Play again | 再玩一次 | العب مرة أخرى |
| comingSoon | Chapter Zero. More is coming. | 第零章。更多内容即将到来。 | الفصل صفر. القادم أكثر. |
| tease | Next stop: Borrowed Shade. | 下一站：借来的阴影。 | المحطة التالية: ظلّ مُستعار. |
| time | Time | 时间 | الوقت |
| best | Best | 最佳 | الأفضل |
| newBest | Your best so far | 你的最好成绩 | أفضل نتيجة لك حتى الآن |
| thought1 (the village gate) | Nobody is there. Nobody is ever there. | 那里没有人。从来都没有人。 | لا أحد هناك. لا أحد هناك أبدًا. |
| thought2 (the mill) | It only stands still while I look. | 只有我看着它，它才不动。 | لا يقف ساكنًا إلا وأنا أنظر إليه. |
| thought3 (the mouth of the cave) | It knows every step I take. | 我走的每一步，它都知道。 | يعرف كل خطوة أخطوها. |
| thought4 (the mine door) | If I reach the bus, it stays here. | 只要我赶到巴士，它就会留在这里。 | إن وصلتُ إلى الحافلة، سيبقى هنا. |
| thought5 (the last picture in the bus) | Nobody else can see it. | 除了我，谁也看不见它。 | لا أحد غيري يراه. |

This table is a copy of `Scripts/UI/Texts.cs`, which the game uses. The lines of the credits are only there. The texts of the cards that are gone (walk, jump, look, pause, the old "Look behind you") and "Lights saved" still lie in that file, but nothing shows them. The same is true for the three texts of the glide card, as long as the glide is switched off.

## Stage 2

"Borrowed Shade" is a second stage in another world: a dried-out sea of sand in the last minutes before night. On 2026-12-25 it was built again from nothing, as five places on real land with dark passages and doors between them: the caravan road, the sunken town, the bone sea, the works of a clock under the ground, and the sundial on the shore.

The two dangers and the buttons are the ones of stage 1. The one new idea: here the hiding places do not last. Camels roll on, soft sand swallows you when you stand still, a storm comes and goes, the hand of a clock jumps. In the works you cannot hide at all, you can only look back.

It is a test scene of its own, in no build and connected to nothing. It is only there to be watched, for the trailer. The plan, what is built and what is weak: `docs/stage-2.md`. The rules and numbers on this page are for stage 1.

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
