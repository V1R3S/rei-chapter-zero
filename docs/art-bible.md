# Art bible: Midnight Rain

**Status:** rewritten on 2026-12-24 for the new look that Khaled ordered: "Midnight Rain". It replaces the violet clay night. Khaled's ten target pictures are private (`builds/next-level/target/`, not in Git). Where this page and an older document disagree, this page wins. Corrected on 2026-12-25 after Khaled played a whole run: much less shine, a calmer golden beam, no bus signs, no feather.

Every choice needs a "because". The reason helps more than the rule when a new situation comes up.

- **Style, in one sentence:** A beautiful nightmare in a handmade toy world: a rainy night in dark teal and blue, real worn materials on slightly crooked, hand-designed shapes, because Khaled wants it creepy AND colorful, rich and between toy and real
- **Light story:** It is dark and it rains. Warm windows and lanterns lead the way, and between them it is dark. One tall golden beam marks the goal. One pale green light searches, and it turns red when it sees you, because the player must know way, goal and danger at once
- **Depth:** Near things are sharp, far things sink into teal mist and are darker than what is near. Big dark cloud banks drift through, hide things and open again, because that makes the world deep and uncertain
- **Shapes:** Thick, a little crooked, designed by hand. Every wall leans, every plank is different. Not a box with a lid, and not plain low-poly, because straight lines and copies look like a machine made them
- **A repaired world:** Rocks held together by brass staples, houses mended with odd planks, sewn windmill sails, trees in old bandages, machines fixed with toy parts, because the world is made like the rabbit: sewn, patched, kept
- **Materials:** Real ones: worn cloth, wet stone, cracked plaster, old wood, moss, brass. Wet stone glints a little, wood and cloth are mostly matte, and a lamp lies in wet ground only as a short soft smear, because a mirror as strong as the light itself hides the giant's light. Not photo-real: the materials are simplified and painted in our colors, because "between toy and real" is the sweet spot
- **Rain:** Always, outside. Rain in the air, small splashes on the ground, drips from roofs, some puddles. Rings only inside real puddles, never on grass. Under a roof and in the cave it does not rain, it drips. No pale specks in the air
- **Fog:** A thin mist everywhere that takes on the color of the light near it, and dark banks that drift. Near the hero the air is clear: the hero, the next step, the danger and the edge of a cliff are always readable
- **Camera:** Behind and a little above the hero, with a narrow lens, slow and heavy like in a film. The mouse turns it all the way around, because looking back is part of the game. The lens never pumps when you jump, glide or land
- **Movement:** A cloth toy with weight: clear steps, a body that leans, ears, scarf, key and tail that are always a little late, because that gives a small shape a character
- **Sound:** Rain, soft cloth steps on wet stone, small sounds and one deep danger sound, never arcade beeps. The rain is never louder than the follower's steps or the warning of the light
- **Text:** Round and friendly, like the letters on a toy box: Baloo Bhaijaan 2 for Latin and Arabic, ZCOOL KuaiLe for Chinese, both under the Open Font License. The logo keeps its own fat round letters. A finer type (Cormorant Garamond, Noto Naskh Arabic, Noto Serif SC) is an open proposal: it was not built
- **Menus:** Sewn, from the one sheet of pieces Khaled made (`art/ui/menu-kit.webp`), in the colors of this page. No wooden boards, no cloth patches, nothing hangs crooked, nothing shines.
  - A screen is one sheet of night-blue cloth with a pale stitched hem. Under its headline runs a short seam with a red cross. The red cross in its corner closes it.
  - A button is a ticket. **One golden ticket on every screen:** the start, or the button you are on. Every other button is the same ticket in night-blue. The language you have chosen is a small golden one.
  - Dark letters on gold, ivory letters on night-blue.
  - A life is a small lantern. The clock, the cards and the label for skipping are small night-blue tickets, so the golden beam stays the only gold while you play. One exception since 2026-12-25: the card that tells you about the glide is golden, until you have glided once.
  - The logo keeps its own look. The names of the team and of the jam stand in the credits and nowhere else.
- **Where the eye goes first in a normal frame:** The hero, then the danger, then the gold

## Colors are words

| Word | Color | Where, and only there |
|---|---|---|
| Goal and way | Gold `#ffc24a` | The beam over the bus (thin and calm, it never shines over the whole picture), the exit of the cave. Warm windows and lanterns are its softer sisters (`#ffab45`) |
| The giant searches | Pale green `#7dffb0` | The giant's lamp and its beam. Nothing else in the world is this green or this bright |
| It sees you | Glowing red `#ff3b3b` | The same lamp, the moment it has you |
| You | Worn ivory cloth `#e6d9bd` | The hero. Its scarf is dark crimson cloth `#8a1f26` and never glows |
| The night | Dark teal and blue | Everything else. So the night leans to blue, and green stays the giant's word |

Moss and grass are dark and bluish green, never pale: they must not be mistaken for the giant's light. The mushrooms of the cave glow cyan and the crystals violet, and only there.

## Materials

Every surface is one of these. The model says which one (a number in every point), the color comes from `art/palette.json`, and one shader draws them all.

| Material | Looks like | Used for |
|---|---|---|
| Cobble | Rounded dark stones, moss in the joints, water between them | Streets, market |
| Stone | Cut blocks with chipped edges | Walls, well, tower, gate |
| Rock | Big cracked slabs | Cliffs, the gorge, the cave, the giant |
| Plaster | Cracked, with patches where it fell off | House walls |
| Wood | Old planks with grain, darker when wet | Beams, doors, fences, bridge, wagons |
| Tiles | Overlapping clay or slate tiles, some missing | Roofs |
| Cloth | Coarse weave, stitches | The rabbit, the follower, sails, awnings, washing, scarecrows |
| Metal | Brass and rusty iron | Staples, lanterns, key, rails, the bus |
| Earth and grass | Wet soil, short wet grass | Meadows, terraces |
| Bark | Rough, with bandages | Trees |
| Paint | Flaking color on wood or metal | The bus, signs, shutters, the phone box |
| Glow | Light from inside | Windows, lanterns, mushrooms |

Wet: horizontal stone under the open sky is wet and glints, a few puddles collect in the low spots, walls are damp. Grass, earth, wood and cloth stay dull. Under roofs and in the cave it is drier. Not everything is soaked: rough, dull and dry patches are what makes the wet ones look wet.

## Characters

| Who | What it is | Because |
|---|---|---|
| The hero | A small rabbit of worn ivory cloth: a seam down the back of the head, black button eyes, a crimson knitted scarf, a golden key on its back, one ear mended with red cross-stitches, a leather patch on the hip, a small tail of the same cloth as the body, so you see its feet move. It glides on its ears | It is Khaled's picture `00-new-rabbit`. A toy cannot fight, so hiding feels right |
| The giant | A seated mountain of dark wet stone, built from cut boulders, mossy, with heavy hands. Its head is a lamp that opens and narrows like an eye. It moves: the head turns with weight, shoulders and fingers shift, dust and rain fall off it. It never walks | It does not chase, it only looks. But it is alive |
| The one behind you | The dark twin of the hero, sewn wrong: too tall, the seams in the wrong places, button eyes that do not match, stuffing that shows. It never moves while you look, and stands in a new pose each time you look back | It looks like the hero. "Don't look away" is what it wishes for too |
| The people | Shadows behind warm windows. Someone sews, rocks a chair, winds a clock, then stops and slowly turns the head towards you | You are never sure that you are alone |

## How the five places differ

One world, five characters. A small black-and-white picture must be enough to tell them apart.

| Place | Outline | Ground | Its own light | Its own story |
|---|---|---|---|---|
| 1 Village | Crooked roofs, chimneys, the moon clock tower, a washing line across the street | Wet cobbles, mossy walls, small gardens | Warm windows and lanterns | A village of tailors and menders: thread, scissors, cloth everywhere |
| 2 High grass | A wide dark field, the mill with sewn sails, scarecrows | Wet grass taller than you, mud paths, hay | The glow from the mill's door | Somebody dressed the scarecrows to keep something away |
| 3 Gorge | Tall needles of rock held by brass staples, ruins, nothing below | Islands of rock with grass on top, a sea of fog | Small lanterns on the islands, mist lit from below | Somebody tried to keep the mountain together |
| 4 Cave | A low roof, pillars, old mine machines | Dark rough stone, a few puddles | Cyan mushrooms, violet crystals, gold through the cracks from the exit | The mine that made the brass |
| 5 Road | Rails, wagons, bent street lamps with wires, a phone box, the giant right above | Wet slabs and asphalt, luggage left behind | One street lamp that flickers, then the golden beam and the bus | Everybody left in a hurry |

## Never

- A surface with one flat color and no material
- A wall, roof or door that dissolves into dots or torn edges. What covers the hero stays whole, and the hero shows through as a soft outline
- A hero you cannot find
- Anything pale green or bright red that is not the giant's light
- Gold that does not mean goal or way
- A dry street under the open sky, or rain under a roof
- Fog as a flat grey wall, or fog that hides the next step or the edge of a cliff
- Pure black on large areas near the player: dark is deep teal, and the ground near you always shows its form
- Models from different styles or detail levels in one frame
- Large flat ground with nothing on it, or props spread out evenly
- The same thing twice next to each other without a reason. No two houses alike
- Default font, sky, light, material, button or particle
- Movement that starts and stops at a constant speed
- Placeholder text or numbers in anything we show to people
- A stand-in model that is called a Tripo model

**Key image:** the new one is taken from the running game when the first view (the village street, like Khaled's main target) is finished. Until then `art/concept/key-image.png` shows the old violet look.

Every color of the models is in `art/palette.json`, every color of a material in `tools/world/Paints.cs`.
