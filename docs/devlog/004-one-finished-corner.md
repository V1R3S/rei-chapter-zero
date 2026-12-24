# Devlog 004: One finished corner

- **Date:** 2026-12-24
- **Gate:** 4
- **What changed:** The village with models, animation, effects, menus and hints. Tested as a web build: 27.9 MB, 280 pictures per second, 105 with a processor four times slower.
- **What went wrong, and how we fixed it:** Cave and village walls repeated like planks: they are computed now, no two alike. Unity saved computed meshes as binary files, and Git would have broken them: rule in `.gitattributes`.
- **AI tools or outside assets used:** Models by Blender scripts, written with Claude Code with Claude Opus 5.6. No Tripo model yet.
- **Screenshot or clip:** `site/assets/devlog/04-corner.jpg`
- **Post link:** https://v1r3s.github.io/rei-chapter-zero/devlog/04-one-finished-corner.html
