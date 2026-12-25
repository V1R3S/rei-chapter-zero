# Devlog 013: Three places rebuilt

- **Date:** 2026-12-26 (one night, while Khaled slept)
- **Gate:** 5 again (the full game): the gorge, the cave, the road and the ending. **No person has played the new version yet.** This entry tells how the game ends.
- **What happened:** Our game has one idea: two dangers, one pair of eyes. You hide from the light in front of you, and you look at the thing behind you. Khaled saw that places 3, 4 and 5 did not carry this idea far enough. Gliding made the gorge a cheerful platformer, and nothing followed you there. In the cave the light was gone, and nothing took its place. The road felt like the village and the high grass once more. He wrote down what he wanted for each of them and went to sleep. The cave came first, then the road, then the gorge.
- **What changed:**
  - **The cave: which one is real?** Nine figures stand in it now that look exactly like what follows you. They never move, make no sound and cannot catch you. What follows you stands still while you look at it, so it looks just like them. The real one no longer comes in behind you. It stands behind the first crack in the ground, between two of the figures. You walk past it. When you are about ten metres further and do not look, it starts.
  - **The road: run.** The bus pulls you from the first step: warm light from its open door on the wet road, an engine you hear from the mine door on, one horn when you step out. From the second hiding place on the giant's light is faster. What follows you is a tenth faster there and stays 12 m behind you, not 15. From the middle on the music pulls tighter.
  - **The ending pays off the title.** To climb into the bus you have to look forward for about two seconds. That is when it slips in behind you. You hear its steps come up the road to the door, and you never see it. If you have lost a light, it sits down in the empty seat, as before. If you have saved all eight, no seat is free: it stands in the aisle, and the sentence under the picture says "Everyone is on the bus". Until this night a perfect game left it behind on the road. Khaled still has to say if he wants that back.
  - **The gorge: narrow ledges, and it follows you.** The glide is switched off, not deleted: one line brings it back. Khaled decides after he has played the new gorge. You run over broken stone bridges and ruined walkways now, with eight short jumps between them. The walkways are 1.7 m wide and carry you 22 cm further on each side than you see. What follows you comes out of the mill and takes the same way. A fall brings you back after about one second. The towers, the temple and the big stone hand are where they were, and the light never reaches the first bridge, so there is a short breath at the start.
  - **Looking behind you on a thin path.** While you hold the key for looking behind, the rabbit does not run over an edge. It goes on along the edge or stops. A jump still works.
- **What went wrong, and what we learned:**
  - **The virtual player flew over the ledges.** The first draft of the gorge had narrow ledges that lay across the jump. A throw carries the rabbit up to 5.8 m, and then it slides. Now every jump goes along the piece you land on, and that piece is at least 4 m long. Learned: measure how far a jump carries before you build the place to land.
  - **Needles of rock were no cover.** They stood beside the way, looked good and gave shadows only 2 m long. A piece of the walkway's own wall on the giant's side works: it looks like cover, and it is cover.
  - **The virtual player was caught while it waited for the light.** It hid well and forgot the other danger. Since it holds the key for looking behind while it waits, it gets through. That is the idea of the whole game, and our own tool had to learn it first. We do not know if a new player finds it alone.
  - **Our tool for fairness was wrong.** It lets a blind player run through the light a hundred times and counts how often it is caught. On 25 December the rabbit became slower, 5.4 metres a second instead of 6. The tool still used 6. So all our numbers were too kind, in every place. We found it because the careful virtual player was seen on a stretch that the tool called clean. Learned: the same number in two places will be wrong in one of them.
- **The numbers, before and after:**

  | | Before | After |
  |---|---|---|
  | Cave, the careful virtual player | not caught | not caught, 29.0 s |
  | Road, the careful virtual player | about 22 s, not caught | about 21 s, not caught, 0.3 s of it waiting |
  | Gorge, the careful virtual player | 24.3 s, nothing followed | 30.8 s, not caught, 3.6 s of it waiting |
  | Road, blind runs caught, hiding place 1 to 2 | 0 of 100, with the wrong speed | 45 of 100, at most 1.9 s of waiting |
  | Road, blind runs caught, 2 to the last cover | 46 of 100, up to 2.7 s, with the wrong speed | 42 of 100, at most 2.0 s |
  | Road, blind runs caught, over the wagons | 30 of 100, with the wrong speed | 25 of 100 |
  | Gorge, blind runs caught | not comparable: another way | the first bridge never, the other stretches 30 to 42 of 100, at most 2.3 s |

- **How it was checked:** by scripts, and by looking at pictures through the player's camera. The virtual player finishes the whole game from the first street to the bus: 2:41 on the clock, all eight lights, no errors. New tests check the promises of the cave, of the narrow ways and of the door of the bus. 47 rule tests and `node tools/check.mjs game` pass. **Not played by a person.** So we do not say how it feels.
- **AI tools or outside assets used:**
  - Khaled said what was wrong, what he wanted in each place and what must not change. He has the last word after he has played it.
  - Claude Code with Claude Fable 5.2 changed the game: the three places, the code, the ending and the tests.
  - Claude Code with Claude Opus 5.6 brought the documents in step and wrote this entry.
  - The one new sound, small stones that go over the edge beside your foot, is computed from noise by a script (`audio/production/gravel.py`). There is no recording in it.
  - The figures are our own model of what follows you. The new walkways are plain stone blocks that a script builds in Unity. No new models of other makers, no new model from Tripo.
  - Unity 6.
- **Still weak, still open:**
  - The new gorge has one way. The other places have a safe one and a fast one. Its walkways are plain blocks: no moss, no fallen stones, no story. On the last 22 m before the cave the light never comes.
  - In the cave the three figures of the first hall are dark on dark when you see them from the side. One on a shelf in the deep hall is hard to see.
  - At the door of the bus you hardly see the prints that come up behind you, because the view looks at the door. The film of the drive out begins with an empty road.
  - Nobody has listened to the new sounds yet.
  - Measured with the true speed of the rabbit for the first time, and left as they are: the village is fair, with at most 2.9 s of waiting. The high grass has one stretch where you may wait up to 3.5 s.
  - The switch for the old gorge is tried: with it the virtual player glided through the old gorge in 24.1 s, as before the night. Then the new gorge was built again.
  - The web build with all of this has 93.4 MB, and our limit is 95. It is 21.5 MB more than the last one, which was older than every Tripo model. With the processor four times slower it shows 59 pictures a second, one under our limit. The Windows build is older than these changes.
- **Screenshot or clip:** all from 26 December, in `site/assets/devlog/`, taken in the Unity Editor through the player's camera while the virtual player played
  - `13-cave-before.jpg` and `13-cave-three.jpg`: the first hall of the cave at the same spot, before and after. In the second picture the middle one of the three is the real one
  - `13-gorge-before.jpg`: the old gorge, the one with the glide
  - `13-gorge-walkway.jpg`: the new walkway from the first tower to the second
  - `13-gorge-behind-you.jpg`: the rabbit hides behind the stretched sheet and looks back. What follows it stands on the walkway
  - `13-bus-door.jpg`: the rabbit climbs into the bus
  - `13-bus-aisle.jpg`: the end with all eight lights
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/13-three-places-rebuilt.html
