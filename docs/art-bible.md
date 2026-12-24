# Art bible

**Status:** final for the jam. Decided by Claude overnight on 2026-12-24 from Khaled's own concept pictures, Khaled can change it.

Every choice needs a "because". The reason helps more than the rule when a new situation comes up.

- **Style, in one sentence:** A blue and violet night in a handmade toy world: big simple shapes, thick and a little crooked, matte like painted clay, because that is what Khaled's concept pictures show and because it stays readable in a small picture
- **Light story:** The moon stands behind you and paints everything in calm steps. Warm orange only where somebody lives, and one pale green light that turns red when it sees you, because the player must know home from danger at once
- **Depth:** Near things are violet, far things turn blue and melt into the sky, because the way is long and the giant must look big
- **Shapes:** Round, chunky, crooked. Every wall leans a little, every plank is different, because straight lines and copies look like a machine made them
- **Edges:** The edge of a thing is a little lighter than its side, like paint that has worn off, because it lets you read the shape without a black line
- **Materials:** One matte paint for everything. The color is in the model itself, with soft dark where two things meet, because shiny surfaces look like plastic and pictures on top would make the download big
- **Camera:** Behind and a little above the hero, with a narrow lens, slow and heavy like in a film. The mouse turns it all the way around, because looking back is part of the game
- **Movement:** Soft like a toy with stuffing: it squashes, stretches, and the ears are always a little late, because that gives a small cream shape a character
- **Sound:** Small soft sounds and one deep danger sound, never arcade beeps, because the night should feel quiet
- **Text:** Baloo Bhaijaan 2 (English and Arabic) and ZCOOL KuaiLe (Chinese), because they are round and thick like our shapes and their license is open
- **Where the eye goes first in a normal frame:** The hero, then the light, then the prize

## Characters

| Who | What it is | Because |
|---|---|---|
| The hero | A small cream rabbit made of cloth, with brown stitches and long ears. It glides on its ears | It is Khaled's drawing. A toy cannot fight, so hiding feels right |
| The giant | A seated mountain of dark blue stone, built from cut boulders with worn, lighter edges and heavy hands. Its head is a lamp | It is Khaled's drawing. It does not chase, it only looks |
| The one behind you | A big old rabbit that somebody lost: long, torn, one eye hangs on a thread. It never moves while you look, and stands in a new pose each time you look back | It looks like the hero. "Don't look away" is what it wishes for too |

## References

Three to five. Take one exact thing from each, and never copy a whole look. Pictures go in `art/references/`, which stays out of Git.

| Reference | What we take | What we leave |
|---|---|---|
| Khaled's five concept pictures | Everything: colors, shapes, rabbit, giant, bus, depth | Nothing |
| Skittering Pines | Purple night, orange windows, white hero | The moth, the ghosts, the photography |
| Panoptic | You can see where the giant looks | VR and the crowd |
| A Short Hike | Big simple shapes, gliding as the prize | The bird, the island, the pixels |
| Sheepy | The hero is the brightest thing, dark shapes in front | The 2D pixels and the black |

## Colors

Most of the frame stays quiet. The accent appears only where we want the player to look. The numbers were measured in the concept pictures, not guessed.

| Job | Color | Because |
|---|---|---|
| Sky, low and high | `#5a67c0`, `#363287` | The blue behind everything. Fog has the low blue, so far things melt into it |
| Ground beside the way | `#472f88` | The night is violet and blue, never black |
| Raised ground, meadows | `#3f8a80` | Green on top of a wall says: this is higher than you |
| Path | `#7655ae`, its stones `#8a68bf` | Lighter than the ground: it leads you without a word |
| Walls | `#9c7bce` | Houses stand out from the ground |
| Roofs | `#57296f` | The darkest big shape, so a warm window glows |
| Rock | `#6a549f`, `#58468f` | Between ground and walls, so it stays quiet |
| Trees, grass | `#1f6d80`, `#52908f` | The only cool green-blue near you. It is never as pale as the giant's light |
| Hero | `#f8e9dd` | Always the lightest shape in the picture |
| Giant | `#403a80` | Dark against the blue sky, so you always find it |
| Shadows | `#2c1c4e` | Dark is a color, not black |
| Accent | `#ffb02e` | Home, prize or way out. Nothing else |
| The light searches, the light sees you | `#8ff2a6`, `#ff4d5e` | Two colors that appear nowhere else |

Every color of the models is in `art/palette.json`, every color of a material in `tools/world/Paints.cs`.

## How the five places differ

A small black-and-white picture must be enough to tell them apart.

| Place | Outline | Ground | Rhythm | Its light |
|---|---|---|---|---|
| 1 Village | Pointed roofs, chimneys, a clock tower | Terraces, steps, a pale path | Houses left and right of an open street | Warm windows |
| 2 High grass | One wide field, a mill, scarecrows | Soft hills under grass | Open, then hidden, then open | The moon on the tips of the grass |
| 3 Gorge | Tall needles, nothing below | Islands of rock. Where you can land, a green edge of grass hangs over it. The far cliffs are bluer | Ledge, jump, ledge | Soft mist from below, round clouds with a lit top, thin golden ribbons in the warm air |
| 4 Cave | A low roof, pillars | Flat dark stone, a still lake | Narrow, wide, narrow | Mushrooms and crystals |
| 5 Road | Rails, wagons, a tunnel mouth | One long straight line | Wagon, gap, wagon | The headlights of the bus |

## Never

These make a 3D game look machine-made. Add ours below.

- Models from different styles or detail levels in one frame
- A hero you cannot find. Behind grass or an edge it shines through, a little bluer
- Hard shadows from the moon. In this game a dark patch means "here you are safe", so only the giant's light throws shadows
- Large flat ground with nothing on it, or props spread out evenly
- The same thing twice next to each other without a reason
- The same smooth, slightly shiny material on everything
- Bloom, fog or particles used to hide that nothing is happening
- Default font, sky, light, material, button or particle
- Movement that starts and stops at a constant speed
- Placeholder text or numbers in anything we show to people
- More than 5% orange in the picture
- Near-black on more than a third of the picture
- A second light with shadows

**Key image:** `art/concept/key-image.png`, a picture from the running game. Every asset and every capture is compared with it and with Khaled's concept pictures. Compared on 2026-12-24 side by side with the view down the valley: same blue-violet sky, plum roofs, lit windows, green beam with a clear spot, white rabbit as the lightest shape. Different on purpose: more things tell a story, and the street is made of cobbles.
