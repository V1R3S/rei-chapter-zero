# Devlog 014: What gives way

- **Date:** 2026-12-26 (the day after the night of entry 013)
- **Gate:** 5 again (the full game): the gorge, the road and the four gates between the places. **No person has played the new version yet.** This entry does not tell the ending.
- **What happened:** Our game has one idea: two dangers, one pair of eyes. You hide from the light in front of you, and you look at the thing behind you. But whoever stood behind cover and looked back could stay there as long as they liked. Khaled decided to keep the new gorge, and then he wrote: "Standing still must cost something. On a bridge you cannot stop to look behind you." And: "Behind weak cover you cannot camp." He also wanted a small story on top of the game.
- **What changed:**
  - **Two walkways give way.** Both are in the gorge: the one to the second tower (3 + 2 slabs) and the last one before the cave (4 slabs), nine loose slabs in all. The first bridge from the mill is not one of them, so the start stays calm. Each slab is drawn broken in two, so you see it before you step on it. When you step on it, dust comes up and it cracks. 1.5 seconds later it drops. Whoever runs across without stopping gets over. What follows you is not disturbed and still crosses. After a fall you are back in less than a second, never on a loose slab, and every slab lies there again.
  - **Some cover breaks.** Four pieces of old planks are new, two in the gorge and two on the road. There are none in the village or in the high grass, because there you learn that hiding is safe. The planks hide you for about five seconds, and only the time counts in which they are really between you and the lamp. For the last second and a half they creak and shake. Then they fall over, and the light can see the spot. They stand again after a catch, after a fall and when the place starts again. We put no planks in place of solid cover: stone, rock, cloth on a frame and wagons always hold.
  - **A thought in each gate.** Between the places stand four gates. They are dark passages in which nothing can catch you. In each of them the rabbit has one short thought now. It stands low on the screen in small ivory letters, without a box. It comes once in a game and goes by itself, and you keep the controls the whole time. The first of the four is "Nobody is there. Nobody is ever there.", the second is "It only stands still while I look." The other two we leave for the game. The village has no line, because nothing follows you there yet.
  - **What follows you still has no name.** The game never says what it is, and we do not say it here. Whoever plays has to work it out.
  - **The ending changed too.** We do not tell it here.
  - The falling walkways, the breaking planks and the lines have one switch each in the code that turns them off.
- **What went wrong, and what we learned:**
  - **One clock for a whole walkway could not work.** The order was: it drops after a second and a half, and running across always works. The last walkway is 8.6 m long and takes 1.6 s, and the landing of the jump comes before it. Both could not be true. So every slab counts for itself, and no slab is longer than 2.5 m, which is half a second of running. Learned: check two promises together, with numbers, before you build them.
  - **Two hiding places stood in the wrong spot.** Entry 013 says about the pieces of wall on the walkways: they look like cover and they are cover. But a place to wait on a walkway that falls works against the idea. So the two on these walkways are gone, and the gorge has six hiding places instead of eight. The price: on the way to the second tower you are in the open for 5.6 s, the longest stretch of the game.
  - **Our model of the light looked only at the ground.** After the first tuning the careful virtual player was caught on the last walkway. The model had said "not lit" for that spot. But the rabbit was in the air there, and 1.3 m above the ground the beam reaches further than on it. In the gorge the light of the model is 1 m wider now than the real one.
  - **Then the tool that tunes the light went wrong twice.** First it made the waits too long, because it counted runs that were only just possible, not clean ones. Then two stretches became too easy: only 4 and 8 of 100 blind runs were caught. For those two we put the old look points of the light back and tuned gently. Learned: look at every stretch after a repair, not only at the one that was broken.
  - **The thoughts vanished too early.** At first a line went away when a danger came near. But what follows you is "near" in every gate. And a gate is only about 1.2 s of running, while a line needs about three seconds to be read. Now the light and what follows you are held still until the line is gone, also when the next place has already begun.
  - **Our own tests had overwritten the best time** that is saved in the Editor. Now they put it back.
- **The numbers, before and after:**

  | | Before | After |
  |---|---|---|
  | Gorge, the careful virtual player | 30.8 s, not caught, 3.6 s of it waiting | 31.9 s, not caught, 5.7 s of it waiting, 3.2 s at once at most. Seen once for half a second, on the first loose walkway |
  | Gorge, the virtual player that never looks behind | loses 2 lights | loses 3 |
  | Gorge, blind runs caught, of 100 | the first bridge 0, the other stretches 30 to 42 | the first bridge 0, then 35, 36, 0, 19, 42 and 33 |
  | Gorge, longest wait | 2.3 s, for a run that just gets through | 2.7 s, for a clean run. This is a stricter count, so the two do not compare exactly |
  | Road, the careful virtual player | not caught | not caught |
  | Road, the one that never looks behind | loses 1 light | loses 1 |
  | Road, blind runs caught, of 100 | 0, 45 and 42, over the wagons 25 | the same |

- **How it was checked:** by scripts, and by looking at pictures through the player's camera.
  - **The walkways:** the virtual player ran through the whole gorge twice without stopping and never fell, while all nine slabs cracked and dropped behind it. When it stood still, the slab dropped after 1.52 s. After its falls the rabbit was back on the ground after 0.85 to 0.87 s.
  - **The planks:** they creak for the first time after about 3.5 s, three times in all, and fall after about 5.0 s.
  - In these two tests the light was blind and what follows could not catch anybody, because only the slabs and the planks were tested.
  - **The thoughts:** a line stays 2.9 to 3.6 s. During the four of them the rabbit was caught 0 times, what follows walked 0.0 m, and the light was never on the rabbit. That is also true when the player stands still behind every gate, which is the worst case.
  - **The whole game:** the virtual player finished it with all eight lights in 2:37 running on, and in 2:48 standing still behind each gate until the line was gone.
  - 47 rule tests and `node tools/check.mjs game` pass. **Not played by a person.** So we do not say how it feels.
- **AI tools or outside assets used:**
  - Khaled had the idea of what gives way and of the story, and he wrote the four lines. He has the last word after he has played it.
  - Claude Code with Claude Fable 5.2 built all of it, measured it and took the pictures. The Arabic and the Chinese of the lines are translated by Claude too.
  - Claude Code with Claude Opus 5.6 wrote this entry.
  - Six new sounds: stone cracks, stone falls and wood breaks, two of each. Our own script computes them (`audio/production/breaking.py`). There is no recording in them. The creaking of the planks is a sound we already had, cut from a recording on freesound.org (CC0).
  - No new models of other makers, no new model from Tripo. The planks are a model of our own that we already had, and the slabs are plain blocks that a script builds in Unity.
  - Unity 6.
- **Still weak, still open:**
  - Nobody has played it. So we do not know if five seconds behind the planks are right.
  - The careful virtual player is seen for half a second on the walkway to the second tower.
  - The loose slabs have no texture of their own. They are dark paving stones, broken in two.
  - On the road, between the first two hiding places, somebody who waits for a clean run may wait up to 4.3 s. There, five seconds behind the planks leave little room.
  - Nobody has listened to the new sounds.
  - The four lines are first drafts, and so are their Arabic and Chinese versions. Khaled still has to check them, and no native reader has read them.
  - The lines have no voice yet. Later one sound file can be added for each line, without new code.
  - There is no new build, not for the web and not for Windows. The last web build has 93.4 MB and is older than all of this.
- **Screenshot or clip:** all from 26 December, in `site/assets/devlog/`, taken in the Unity Editor through the player's camera while the virtual player played. The two with the planks come from the test of the planks, so the clock in their corner is the clock of the test and not of a normal game
  - `14-walkway-cracks.jpg`: the rabbit runs over the loose walkway to the second tower, and bits fly up
  - `14-walkway-last.jpg`: the last walkway before the mouth of the cave. You see the broken slabs before you step on them
  - `14-planks-hold.jpg` and `14-planks-gone.jpg`: the same spot on the long bridge to the temple. First the planks stand, then they have fallen over and the green light lies beside the rabbit
  - `14-thought-village-gate.jpg`: the gate after the village, with the first line
  - `14-thought-mill.jpg`: the mill, with the second line
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/14-what-gives-way.html
