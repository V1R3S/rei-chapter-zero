#!/usr/bin/env bash
# Makes every picture of the itch.io page new, from the game's models, the pieces of its menus and a folder of captures.
#   bash media/itch/remake.sh builds/next-level/progress/set-4
# It stops at the first step that fails. Which capture becomes which picture is written at the top of shots.py.
set -eo pipefail
cd "$(dirname "$0")/../.."
captures="${1:?Say where the captures are, for example: bash media/itch/remake.sh builds/next-level/progress/set-4}"
models="${2:-game/Assets/_Rei/Art/Models}"
blender="$(command -v blender || echo "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe")"

"$blender" -b --factory-startup --python-exit-code 1 -P media/itch/models.py -- "$models" media/itch/src | { grep -E "WARNING|Error" || true; }
uv run --with pillow --with numpy --with opencv-python-headless python media/itch/shots.py "$captures" media/itch/src
uv run --with pillow --with numpy --with scipy python media/itch/sheets.py media/itch/src
node media/itch/build.mjs
uv run --with pillow python media/itch/blink.py
echo "Done. Now look at every picture: open media/itch/preview.html"
