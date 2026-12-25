# Picture prompts for Khaled

**The README does not wait for these pictures any more (Khaled's decision, 2026-12-25).** It shows the pictures of the itch.io page from `media/itch/`. The prompts stay here only in case somebody wants to paint one after all. What is said below about places in the README is no longer true.

Claude cannot paint. These prompts are for your image tool (ChatGPT). They match the look of the game, `docs/art-bible.md`. The old prompts in `prompts/chatgpt-images.md` belong to the violet look from before 2026-12-24: do not use them for new pictures.

**How to do it**

1. Attach the pictures named under "Attach". They matter more than the words.
2. Paste the block "The look" first, then the prompt.
3. No letters in the picture. The logo is laid over it afterwards, so it stays sharp.
4. Look at it small, like a thumbnail. You must find the rabbit first, then the light, then the gold.
5. Save it under the name that is given, and say so. Claude cuts it, makes it small and adds the line to `docs/asset-log.csv`.

**Be honest with it:** a painted picture is never called "from the running game". Under it stands "Painted with ChatGPT". The jam wants real gameplay in the video and in the screenshots, so painted pictures are only for the banner and the share card.

## The look (paste this first, every time)

```
A rainy night in a handmade toy world, like a stop-motion film set photographed at night. Dark teal and deep blue, never purple, never black. Real worn materials on slightly crooked, hand-built shapes: wet cobbles, cracked plaster, old wood, patched cloth, brass. Creepy and beautiful, between toy and real. Not photo-real, not plastic, not low-poly.

Colors are words, and only these glow:
- Gold (#ffc24a): the goal and the way. One tall thin golden beam far away, and softer warm light in windows and lanterns.
- Pale green (#7dffb0): only the lamp of the giant and its beam.
- Ivory cloth (#e6d9bd): the rabbit, the lightest shape in the picture.
Everything else is the dark wet night.

The hero is a small worn cloth rabbit, seen from behind: coarse beige hessian with a weave you can see, long thick ears that hang down, a crooked dark seam down the back of the head, two red cross-stitches on one ear, a dark crimson knitted scarf, a small brass wind-up key on its back, a small tail of the same cloth as its body. It does not glow.

The giant is a seated mountain of dark wet boulders held together with brass staples. Its head is one round lamp. It never stands up.

Fine rain, a little mist between the houses, clear air around the rabbit. Puddles only in low spots, dull mud and rough dry-looking stone between them: not everything shines.
No text, no logo, no watermark, no border, no extra characters.
```

## 1. The hero banner of the README

- **Goes to:** the top of `README.md`, marked PICTURE 1. File `.github/assets/hero.jpg`, 1600 x 800. Also good behind the title of the website later.
- **Attach:** `site/assets/devlog/07-after.jpg` (the moment), `site/assets/devlog/08-street-after.jpg` (the rabbit and the street as they are now), and your own picture of the rabbit.

```
A very wide picture, 2 to 1. The main street of a small crooked village on top of a mountain, going downhill away from us. In the lower left third the small cloth rabbit presses itself against a pile of logs with bark, seen from behind, looking around the logs down the street. From the upper right the seated stone giant leans over the roofs, huge, half lost in the rain, and its pale green beam lies across the wet street only one step in front of the rabbit. Far away in the middle, below the village, stands one thin golden beam that reaches into the clouds. Warm windows on both sides, in one of them the dark outline of somebody who watches. A washing line with a child's socks across the street.
Leave the upper left quarter calm and dark: a logo goes there.
The feeling: hold your breath, it has not seen you yet.
```

## 2. The share card

- **Goes to:** `site/assets/share.jpg`, 1200 x 630, the picture people see when somebody posts the link. The same file fits the "Social preview" in the settings of the GitHub repository, which only you can set. Today a drawn card with the logo and the eye stands there, already in the new colors.
- **Attach:** your picture of the rabbit, your target picture of the twin, `site/assets/devlog/07-road.jpg`.

```
A wide picture, about 1.9 to 1. Seen from the front and a little from above: the small cloth rabbit walks towards us through the rain on a wet road and looks back over its shoulder. Close behind it, much too close, stands its dark twin, perfectly still: the same rabbit, but twice as tall and too thin, sewn together wrong from black-teal cloth, one ear far too long and one torn off, two pale button eyes of different size, a crooked row of pale stitches across the face. It does not attack. It only stands there and waits until nobody looks. Behind both, far away and small, the pale green lamp of the giant. On the right edge a warm golden shine from something we do not see.
Put both figures in the right half. Leave the left half calm, dark teal and nearly empty: the logo goes there.
It must still read when it is as small as a stamp.
```

## 3. Three small pictures for "Your goal, In front of you, Behind you"

- **Goes to:** the small table under the hero picture in `README.md`, one picture over each column. Files `.github/assets/goal.jpg`, `giant.jpg`, `twin.jpg`, 600 x 600 each. Make them in one conversation, so they look like one set.
- **Attach:** the finished picture 1, so that the style stays the same.

```
A square picture. A round old country bus at the end of a dark wet road, cream above and dark red below, luggage tied to its roof, all windows warm. One tall thin golden beam stands over it and goes up into the clouds. Nobody is there. It waits.
```

```
A square picture. The head of the stone giant, very close, from below: one big round lamp with brass lids like an eye, half closed. Its pale green light falls past us to the left. Rain runs over the stone. On the lower edge, tiny, the tips of two cloth ears.
```

```
A square picture. A dark cave passage, one amber lantern on a post. At the edge of the lantern light stands the tall dark twin of the rabbit, still, its head a little to one side. On the ground in front of it, coming towards us, wet footprints: more of them than it could have made by standing.
```

## Not needed as painted pictures

- **The five places.** New captures from the running game are better proof, also for the jam. The high grass still needs its first good one.
- **The cover on itch.io.** It has its own steps in `submission/itch-steps.md`.
