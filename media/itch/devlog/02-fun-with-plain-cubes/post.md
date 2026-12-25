# Devlog 02: Fun with plain cubes

Date of the entry: 24 December 2026

## Summary

Before anything looked good, we built the whole game out of boxes: five places, the light, the thing behind you, the bus and the ending. A box takes a minute to move. A finished house takes a day.

## Text

[picture: 1-title.jpg]

Everything already works, and nothing is pretty.

### What went wrong

- **The first village was too crowded.** There was a wall to hide behind everywhere, so hiding meant nothing. We built it again with four times the ground.
- **The mountain looked like a valley.** Now the summit is behind you and the clouds are below you.
- **The light was unfair.** It caught a test player 19 times at one spot. After a catch it now starts its round somewhere else.
- **The thing behind you never moved.** It stops while you look at it, and the camera always saw it. Now it counts what the hero sees.
- **The bus drove through the giant.** It takes a tunnel now.

### Who tested it

Not people yet. A small program plays the game for us. It tells us that every place can be finished. It cannot tell us if it is fun.

### Made with

Unity 6. Claude Code wrote the code. The sounds are stand-ins made by a script.

The whole entry: https://v1r3s.github.io/rei-chapter-zero/devlog/02-fun-with-plain-cubes.html
