"""Khaled's models from Tripo 3D that tools/blender/tripo.py makes game-ready. Read by tripo.py, not run by itself.

    blender -b --factory-startup --disable-autoexec -P tools/blender/tripo.py -- Phone_Box      makes Tripo_Phone_Box.fbx and its two pictures

The name of an entry is the name of our stand-in that it replaces (game/Assets/_Rei/Art/Models/<name>.fbx).
file: what Khaled exported from Tripo Studio. It lies in tripo/<name>/original.glb and is not in Git (far too big).
link: the page of the model in Tripo Studio. It is the proof the jam asks for, so no entry goes into the game without it.
tall: metres. tris: the most triangles the game model may have. yaw: degrees it is turned, so its front looks the way our stand-in looks.
texture: points of its pictures (1024, a hero 2048). reach: how far the bake looks for the high model, as a part of its height (0.02).
recolor: a function on its colors (numbers from 0 to 1), if one of them does not belong into our night.
An entry whose file is not there is skipped, so this list may name models that are still to come. The sizes are those of docs/tripo-list.md.
The proof for people is tripo/README.md: picture, Tripo Studio, the game, for every model.
"""
MODELS = {
    "Phone_Box": dict(file="tripo/Phone_Box/original.glb", link="https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5", tall=2.5, tris=4000, yaw=180),  # its open side looks to the player who comes, like our stand-in
    "Clock_Tower": dict(file="tripo/Clock_Tower/original.glb", link="", tall=16.0, tris=9000),
    "Scarecrow_1": dict(file="tripo/Scarecrow_1/original.glb", link="", tall=2.1, tris=2500),
    "Scarecrow_2": dict(file="tripo/Scarecrow_2/original.glb", link="", tall=2.3, tris=2500),
}
