# Devlog 006: Polish

- **Date:** 2026-12-24
- **Gate:** 6 (only the part a script can check; the visual review and the players are still open)
- **What changed:** 122 sounds and the music are in the game. A slider for the music. The rabbit leaps into the bus, the windows of the bus show who you saved, and the last red light comes after you.
- **What went wrong, and how we fixed it:** Every endless sound ticked, because a browser leaves about 17 ms of silence when a file starts again. Now two voices take turns. In the browser every sound was 9 percent too fast and too high: Unity counts with 44100 samples a second there, the computer with 48000. We found it by recording the running game with a script. And the ears hung at the camera, a few metres behind the rabbit. Now they are where the rabbit stands.
- **AI tools or outside assets used:** 56 recordings from freesound.org, all CC0, chosen by Khaled (`audio/licenses.csv`). Claude Code with Claude Opus 5.6 cut, mixed and measured them with scripts and put the music together from single recorded notes (`audio/production/`).
- **Not done:** nobody has listened to it yet (`docs/playtests/listening.md`).
- **Screenshot or clip:** `site/assets/devlog/06-after.jpg`
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/06-polish.html
