# Art bible

**Status:** proposal, final at gate 3 with the key image

Every choice needs a "because". The reason helps more than the rule when a new situation comes up.

- **Style, in one sentence:** A toy-like valley at night: big simple shapes, soft edges, painted clay, because simple shapes hide the differences between AI models and stay readable when small
- **Light story:** A violet night, warm orange only where someone lives, and one pale green light that turns red when it sees you, because the player must know home from danger at once
- **Shapes:** Round, chunky, a little crooked, because thin parts break in Tripo and disappear in a small picture
- **Materials:** Matte, three steps of light, because shiny surfaces look like plastic in a browser
- **Camera:** Behind and a little above the hero, with a narrow lens, slow and heavy like in a film. The mouse turns it all the way around, because looking back is part of the game
- **Movement:** Light and a little bouncy, floating when gliding, because gliding is the reward
- **Sound:** Small soft sounds and one deep danger sound, never arcade beeps, because the night should feel quiet
- **Text:** `TODO-FILL` with the key image. Idea: Baloo Bhaijaan 2 (English, Arabic) and ZCOOL KuaiLe (Chinese)
- **Where the eye goes first in a normal frame:** The hero, then the light, then the prize

## References

Three to five. Take one exact thing from each, and never copy a whole look. Pictures go in `art/references/`, which stays out of Git.

| Reference | What we take | What we leave |
|---|---|---|
| Skittering Pines | Purple night, orange windows, white hero | The moth, the ghosts, the photography |
| Panoptic | You can see where the giant looks | VR and the crowd |
| A Short Hike | High camera, big simple shapes, gliding as the prize | The bird, the island, the pixels |
| Sheepy | The hero is the brightest thing, dark shapes in front | The 2D pixels and the black |
| Fragments of Euclid | One color means "you can use this" | The pencil lines |

## Colors

Most of the frame stays quiet. The accent appears only where we want the player to look.

| Job | Color | Because |
|---|---|---|
| Ground | `#463b80` | The night is purple and blue, never black |
| Structures | `#8472c4` | Lighter than the ground, so hiding places are easy to find |
| Main character | `#fff3df` | Always the lightest shape in the picture |
| Second character color | `#d9cdf5` | A pale purple, so the hero still belongs to this night |
| Props | `#6a5bab` | Between ground and houses, so small things stay quiet |
| Shadows | `#1f1850` | Dark is a color, not black |
| Accent (goals and rewards only) | `#ffb347` | Home, prize or goal. Nothing else |

Every color of the models is in `art/palette.json`.

## Never

These make a 3D game look machine-made. Add ours below.

- Models from different styles or detail levels in one frame
- Shadows painted into textures
- Large flat ground with nothing on it, or props spread out evenly
- The same smooth, slightly shiny material on everything
- Bloom, fog or particles used to hide that nothing is happening
- Default font, sky, light, material, button or particle
- Movement that starts and stops at a constant speed
- Placeholder text or numbers in anything we show to people
- More than 5% orange in the picture
- Near-black on more than a third of the picture
- A second light with shadows

**Key image:** `art/concept/key-image.png`. Every asset and every capture is compared with it.
