"""Khaled's models from Tripo 3D that tools/blender/adopt.py makes game-ready. Read by adopt.py, not run by itself.

    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- look art/models/raw/Phone_Box.glb   what is in the file
    blender -b --factory-startup --disable-autoexec -P tools/blender/adopt.py -- tripo Phone_Box                     makes Tripo_Phone_Box.fbx

The name of an entry is the name of our stand-in that it replaces. The file is what Khaled exported from Tripo Studio into art/models/raw/.
link: the page of the project in Tripo Studio. It is the proof the jam asks for, so no entry goes into the game without it.
An entry whose file is not there is skipped, so this list may name models that are still to come. The sizes are those of docs/tripo-list.md.
The rabbit, the bus, the giant and the twin (1 to 4 of that list) are not here: they have bones or parts that move, and get a way of their own.
"""
RAW = "art/models/raw/"
BEFORE = "Tripo_"  # the file is written as Tripo_<name>.fbx, so tools/blender/build.py can never write over it

MODELS = {
    "Phone_Box": dict(file=RAW + "Phone_Box.glb", link="", height=2.5, tris=4000, cut=0.25, glass=False),
    "Clock_Tower": dict(file=RAW + "Clock_Tower.glb", link="", height=16.0, tris=9000, cut=0.6),
    "Scarecrow_1": dict(file=RAW + "Scarecrow_1.glb", link="", height=2.1, tris=2500, cut=0.2, glass=False),
    "Scarecrow_2": dict(file=RAW + "Scarecrow_2.glb", link="", height=2.3, tris=2500, cut=0.2, glass=False),
}
