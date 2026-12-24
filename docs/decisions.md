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
| 2026-12-23 | The six story answers are proposals until gate 3 | Khaled chose to keep the cubes and to test before deciding |
| 2026-12-23 | Working title: Lampshy (replaced, see the line about the name Don't Look Away) | Khaled asked for an invented name from two words. Two searches found no game with this name. Final at gate 7 |
| 2026-12-23 | A pixel filter gets one test in step 10 | A Short Hike does it and it is one setting. Khaled decides from two captures |
| 2026-12-23 | Footprints from earlier runs are optional and the first thing to cut | From Moss Moss: your path stays visible |
| 2026-12-23 | Prizes wake in order, and the giant’s side of the gap is a wall with one opening | Without them a glide could skip the bridge |
| 2026-12-23 | The map and the light live in `tools/level-check/level.mjs` | One source for the check, the cubes and the documents |
| 2026-12-23 | Cinemachine 6.6.0 and ProBuilder 6.1.4 are in the project | Agreed in the plan of step 2. In this Editor Cinemachine 3 has the version number of the Editor |
| 2026-12-23 | The mouse turns the view all the way around, a little behind the hand, with a narrow lens. W runs where you look | Replaces “the camera always looks towards the giant”. Khaled played the room and wanted it cinematic and scary. The price: the game needs a mouse or a right stick, and near the giant you must look up to see the lamp |
| 2026-12-23 | No dash | Khaled finds it unnecessary and does not want many mechanics. It is gone from the code |
| 2026-12-23 | A jump with a direction is a throw: far, hard to steer, and you land on your belly | Khaled: “I want the jump to be like throwing yourself”. Without a direction it stays a normal jump, because ledges need it |
| 2026-12-23 | One map with five connected places, from the village on the mountain down to a bus. Nobody is thrown back to the start | Khaled’s new direction. Replaces the valley you play four times, the three prizes, the bridge and the ride in the light. |
| 2026-12-23 | Something follows you and stands still only while you look at it | Khaled chose it. It gives looking back a reason and makes hiding for ever impossible. The idea itself is known from the Weeping Angels, the mix with the light is ours |
| 2026-12-23 | Every place hides you in another way: behind, inside, in a cloud, not at all, beside something that moves | Khaled: every place must be totally different. This is how they also play differently, without a new button |
| 2026-12-23 | The giant never walks, but behind every gate it sits somewhere else | One giant is enough for 500 m, the light needs a range of only 200 m, and it is scarier than walking |
| 2026-12-23 | The eight houses stay the score. You see them on the mountain when you look back | Keeps “losing means losing the city” although the village is only the first place |
| 2026-12-23 | One ground texture for each place, plus the shared palette for all models | Changes “one material for all models”. Khaled wants different textures in every place |
| 2026-12-23 | Build order in cubes: village, road, cave, gorge, high grass | With the village and the road the game has a start and an end early, so it can be tested as a whole |
| 2026-12-23 | All five places stay, as rich as possible, with no limit on models. Khaled brings models, Claude builds simple ones in Blender | Khaled’s decision. Replaces a limit of 6 models for each place that Claude had proposed. What stays: the download under 60 MB and smooth in a browser |
| 2026-12-23 | Rich means more to see and two ways through every place, not more rules | Khaled wants rich places and few mechanics |
| 2026-12-23 | The bus stands across the road | You see its warm windows and the open door from the front, and it can still drive away from you |
| 2026-12-23 | The map is described in words, ChatGPT makes the pictures | Khaled did not like the drawing made in code |
| 2026-12-23 | The village is steeper (60 to 52) and the lamp stands at x 40 instead of 0 | Otherwise houses, slope and giant hide the bus. Alternative: move the road and the bus far to the right |
| 2026-12-23 | A leaning wall is never ground. After a fall the hero comes back only to a place with ground on all sides | A random test player hung at crooked walls and fell again and again from narrow edges |
| 2026-12-23 | Collections before single models, and Tripo for the big ones: rabbit, giant, follower, bus, stone hand | One style, and the credits go where the player looks. List: `docs/assets-wanted.md` |
| 2026-12-23 | The village is rebuilt: four times the ground, still eight houses, a big open market, a ravine, a forest on the right | Khaled: too crowded, too easy to hide, only houses. The lamp cannot reach 22% of the ground instead of 39% |
| 2026-12-23 | The summit stands behind the village, clouds lie below it, and nearly all other tops are lower than the player | Khaled: it does not look like a mountain. High mountains all around had made it look like a valley |
| 2026-12-23 | The bridge has a gap, so the safe way needs one throw | Everybody learns the throw in the first place. Alternative: a whole bridge and no lesson |
| 2026-12-23 | The lamp of the village stands higher and further away: (48, 104, 176) | Shorter shadows, and it stays in the picture up to the market. Price: the light needs a range of 200 m instead of 160 |
| 2026-12-23 | Five skills from other people and six of our own for hiding, enemies, difficulty, scenery, look and playtests | Khaled asked for them. Only what fits Unity and is not there twice. Sources: `.claude/skills/SOURCES.md` |
| 2026-12-23 | Direction, play, quality and the loop “play, look, fix, play again” stand in `AGENTS.md`, and `CLAUDE.md` loads it | Khaled asked for them in `CLAUDE.md`. This way Codex reads the same rules and nothing stands there twice |
| 2026-12-23 | The light can get suspicious, and it remembers where it lost you | Khaled said yes to both. A glimpse makes it stop and look, and after it has lost you it searches the last place, your direction and the hiding places beside it. Dark stays safe |
| 2026-12-23 | The light of the village reaches 3.4 m to each side instead of 4 | It falls flat on the ground, so the bright spot is about four times as long as it is wide. With 4 m it lit the start |
| 2026-12-23 | The bright spot covers the violet of the ground instead of adding to it | Pale green on violet became blue, and then the color says nothing any more |
| 2026-12-23 | The music is a creepy lullaby, and the cave has none | Khaled wants goosebumps. In the cave you must hear the steps behind you, and after the silence the full music on the road feels bigger |
| 2026-12-23 | What follows you stops only when the figure looks at it, not when it is somewhere in the picture | The camera is behind the hero, so it saw the follower all the time and it never moved. The eyes of the hero count too, because a hay ball can stand in front of the camera |
| 2026-12-23 | The light turns to the next part of a place only while you are hidden | It changed its points in the middle of the road and caught a careful player 23 times. Nobody could have seen that coming |
| 2026-12-23 | In the high grass the follower walks at three quarters of its speed | You meet it there for the first time, together with the light. Learn it first, then full speed in the cave |
| 2026-12-23 | The left half of the last terrace has slid into the gorge | Otherwise the shadow of the mill itself covers the whole way, and nobody needs the turning shadows of the sails |
| 2026-12-23 | The bus drives through a tunnel under the giant, between its feet | On the ground it drove through the belly of the sitting giant |
| 2026-12-23 | Inside the mountain there is no moon, only small lights without shadows | The mushrooms and crystals make the picture there. Real lights would cost too much in a browser |
| 2026-12-24 | The game is called Don't Look Away. The title and the pause show Khaled's logo as a picture, not typed text | Khaled’s decision. Replaces the working title Lampshy. The team name Rei stays |
| 2026-12-24 | After three catches in one place the light also begins its rounds far from where it saw you last | A test player who ran off at once was caught 19 times at the same spot, because the light always came back at the same moment. Slower alone did not help |
| 2026-12-24 | High grass counts as a safe place to wake up, also when you ran through it | You wake up standing, and standing in the grass you are hidden. Before, a catch in the grass threw you back up to 54 m |
| 2026-12-24 | Nobody can be caught while a gate closes | You woke up on the wrong side of the door, once even without a way out |
| 2026-12-24 | Small parts are put together into few meshes while the game is built | With the processor made four times slower the browser shows about 100 pictures per second instead of 38. The scene in the Editor stays as it is |
| 2026-12-24 | The lanterns in the bus really shine | The more lights you save, the warmer the ride home. It says the same as the score |
| 2026-12-24 | The look follows Khaled's five concept pictures. Colors were measured there and are in `art/palette.json` | Decided by Claude overnight, Khaled can change it. The pictures show clearly what Khaled wants, and measuring beats guessing |
| 2026-12-24 | The follower is a big old rabbit that somebody lost | Decided by Claude overnight, Khaled can change it. It looks like the hero, so "Don't look away" is a threat and a wish at the same time |
| 2026-12-24 | The story answers are the ones proposed in `docs/pitch.md` | Decided by Claude overnight, Khaled can change it. They fit what the game already does and need no text |
| 2026-12-24 | The cubes stay as invisible bodies. Painted models stand exactly on them | Decided by Claude overnight, Khaled can change it. All measured ways, hiding places and shadows stay true, and a model can be swapped without breaking the game |
| 2026-12-24 | All models carry their colors in themselves and share one material. No pictures on them | Decided by Claude overnight, Khaled can change it. One style by construction, a small download, few orders for the browser |
| 2026-12-24 | The moon throws no hard shadows. Only a soft dark lies under and beside things | Decided by Claude overnight, Khaled can change it. A dark patch means "you are safe" in this game, so nothing may lie about that |
| 2026-12-24 | The moon stands behind you, and far things turn blue | Decided by Claude overnight, Khaled can change it. What you walk towards is lit, and the moon is a reward for looking back |
| 2026-12-24 | The fonts are Baloo Bhaijaan 2 and ZCOOL KuaiLe, both with an open license (OFL) | Decided by Claude overnight, Khaled can change it. Round and thick like the shapes, and they cover English, Arabic and Chinese |
| 2026-12-24 | A catch ends with a sign: the closing picture shows a lamp or two button eyes | Decided by Claude overnight, Khaled can change it. Who is caught must know why (`AGENTS.md`). The sign takes 0.4 seconds and needs no text |
| 2026-12-24 | The game speaks English, Arabic and Simplified Chinese. Arabic and Chinese are marked "needs a native reader" | Decided by Claude overnight, Khaled can change it. All letters join and show correctly, checked in pictures. Nobody who speaks them has read them yet |
| 2026-12-24 | Walls, cobbles, cliffs, meadow edges and the rock of the cave are computed from the invisible blocks | Decided by Claude overnight, Khaled can change it. They always fit the block that hides or carries you, no two look the same, and one command builds them again |
| 2026-12-24 | Raised ground is green, the ground beside the street is dark, the street is lighter | Decided by Claude overnight, Khaled can change it. You see at a glance what is above you and where the way goes. It is like that in Khaled's picture of the valley |
| 2026-12-24 | The giant sinks into the blue less than the mountains do, and it breathes | Decided by Claude overnight, Khaled can change it. It must be seen from everywhere, and it must feel alive before its light has found you |
| 2026-12-24 | While the bus leaves, the light stands on the one that followed you | Decided by Claude overnight, Khaled can change it. The last picture shows who stays behind. Before, the light shone into the bus and made everything white |
| 2026-12-24 | In the first part of the village the light takes 5 times longer to be sure (first 2.6, still too short), until it has once passed near you while you hid | Decided by Claude overnight, Khaled can change it. A critic was caught 3.5 seconds after the start, before the game had shown its rule |
| 2026-12-24 | After a catch you wake up at the last solid hiding place you passed, and the light first looks at least 22 metres away | Decided by Claude overnight, Khaled can change it. A catch at the market sent you back to the start, or caught you again at once |
| 2026-12-24 | When a house is in the way, the camera rises or looks through it. It comes close only when both do not help | Decided by Claude overnight, Khaled can change it. Looking back is half of the game, and it showed only the back of a head |
| 2026-12-24 | Under the roofs of the market hall and the tree house the camera ducks and looks out from below | Decided by Claude overnight, Khaled can change it. You must always see where the light is. A roof with a hole in it looked broken, so this replaced it |
| 2026-12-24 | The hints for looking and jumping go away by themselves. "Jump" comes back at the first gap | Decided by Claude overnight, Khaled can change it. A hint is only useful where you need it |
| 2026-12-24 | The gates are drop gates on chains with pointed boards | Decided by Claude overnight, Khaled can change it. They always moved from above, but looked like doors with hinges |
| 2026-12-24 | Who falls off an edge comes back while the light looks elsewhere, and the picture closes as soon as you are below the edge | Decided by Claude overnight, Khaled can change it. You came back in the open and were caught at once, and saw a wall for a second |
| 2026-12-24 | In every lit window of the village stands its inhabitant as a shadow, and ducks when the light comes near | Decided by Claude overnight, Khaled can change it. The village felt empty. They are the same eight who sit in the bus at the end, so a lost light is somebody you know |
| 2026-12-24 | The bus grows with the distance, up to 2.4 times, and has a warm shine. From 150 m on it is as big as it is | Decided by Claude overnight, Khaled can change it. The way out is half a kilometre away. It was a row of 20 pixels at the start, now you see it |
| 2026-12-24 | The light goes from green to red through the dark | Decided by Claude overnight, Khaled can change it. In between lay a yellow, and yellow means home |
| 2026-12-24 | Only the ground under your feet decides if the light sees you | Decided by Claude overnight, Khaled can change it. A critic stood on dark ground and was caught because its head looked over a wall. "Dark is safe" must have no exception |
| 2026-12-24 | In the rest of the village the light needs 1 s to catch you, after that less in every place: 0.9, 0.8, 0.6 s | Decided by Claude overnight, Khaled can change it. From the first street to the market it went from 2.5 s to 0.5 s from one step to the next |
| 2026-12-24 | Behind the result you see the village, with the lights that you have saved, and the giant's light searches far away | Decided by Claude overnight, Khaled can change it. Before it was an empty blue picture, and the lights are what you played for |
| 2026-12-24 | After a catch the light is already somewhere else when the picture opens | Decided by Claude overnight, Khaled can change it. It lay at your feet for half a second and looked like the next catch |
| 2026-12-24 | The first meeting with the follower is safe: it waits 4.5 m behind you until you look back, at most 8 seconds | Decided by Claude overnight, Khaled can change it. A critic was caught 5.9 seconds after the start of the high grass and did not know by what. Learn it in safety, then use it in danger |
| 2026-12-24 | The beam of the giant is computed in the air instead of being an object. The clouds are soft | Decided by Claude overnight, Khaled can change it. The old cone drew hard green discs on walls, and the clouds looked like balloons |
| 2026-12-24 | The gorge starts beside the door of the mill, and the door frames the view | Decided by Claude overnight, Khaled can change it. Boards and sacks covered the most beautiful picture of the game |
| 2026-12-24 | The feather answers with a warm swelling light, sparks and open ears | Decided by Claude overnight, Khaled can change it. It is the only new power in the game, and nothing happened when you took it |
| 2026-12-24 | The roofs of the village stay a way that needs good timing, and the forest stays slow | Decided by Claude overnight, Khaled can change it. A critic wanted both easier or faster. But they are choices: roofs for the brave, forest for the careful, and the street works for everybody |
| 2026-12-24 | The light comes to look at whoever stands in the open for 4 seconds | Decided by Claude overnight, Khaled can change it. A critic stood on the open path of the high grass and nothing ever happened. The game's name is a warning, so standing still in the open must feel wrong |
| 2026-12-24 | Nobody ever sees the follower move. It only stands closer, in another pose | Decided by Claude overnight, Khaled can change it. A critic saw it slide through the picture. What you do not see is worse, and it fits "Don't look away" |
| 2026-12-24 | The hero shines a little through high grass | Decided by Claude overnight, Khaled can change it. Hidden, it was a dark dot in a dark spot. You must always know where you are |
| 2026-12-24 | The giant is built from cut boulders with worn edges | Decided by Claude overnight, Khaled can change it. It is closer to Khaled's picture of the giant. Before, it was one soft lump |
| 2026-12-24 | The rock on the far side of the gorge is bluer, and every tower you can land on has a green edge | Decided by Claude overnight, Khaled can change it. The last third of the gorge was one violet. Now you see at once where you can land |
| 2026-12-24 | Through a gap in the cliff the light also reaches the last glide of the gorge | Decided by Claude overnight, Khaled can change it. From the hand on nothing could happen to you any more |
| 2026-12-24 | On the second tower a stretched bed sheet hides you instead of the same boulder as on the first | Decided by Claude overnight, Khaled can change it. Somebody waited there for the wind: a cold fire, two cups, seventeen marks on a pole |
| 2026-12-24 | The follower never falls back further than 15 m, in the cave 9 m | Decided by Claude overnight, Khaled can change it. A critic ran through the grass without ever needing to look back: whoever ran left it far behind. Now every stop counts the same, and in the cave it is close, as the pitch promises |
| 2026-12-24 | The hero also shines through the edge of a terrace, and the camera looks down steeper when you stand right below one | Decided by Claude overnight, Khaled can change it. A critic was caught while the hero could not be seen |
| 2026-12-24 | In the gorge the light looks at the landing places more often | Decided by Claude overnight, Khaled can change it. Whoever never looked at the light got through. Now about every third blind crossing is caught, and you never wait longer than about 3 s |
