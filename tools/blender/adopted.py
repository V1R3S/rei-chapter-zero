"""Models that other people made and that tools/blender/adopt.py makes into ours. Read by adopt.py, not run by itself.

Every entry: the file (on Khaled's computer in new-assets/, which is not in Git), who made it, its license and its page,
and how it becomes ours: size, which way it looks, what is made of what.
CC BY means: we may change it and pass it on, and we must name the author: docs/asset-log.csv, the credits in the game and the store page.
None of these is a Tripo model. Where Khaled's Tripo model arrives, it replaces the file of the same name.
"""
SK = "new-assets/high-assets/"
LOW = "new-assets/low-assets/"

MODELS = {
    "Adopted_House": dict(file=SK + "stylized_medieval_house__free.glb", by="Sem (Sem-Hofstede)", license="CC BY 4.0",
                          page="https://sketchfab.com/3d-models/stylized-medieval-house-free-92cedcbac4f84083b04e10a6df6ef0f3", height=7.0, tris=9000, cut=0.6),
    "Adopted_Clocktower": dict(file=SK + "gothic_clocktower.glb", by="Ishan Choudhury", license="CC BY 4.0",
                               page="https://sketchfab.com/3d-models/gothic-clocktower-10ec68d2b90d4d3abb34759ea42bd6ca", height=17.0, tris=14000, cut=0.8),
    "Adopted_Well": dict(file=SK + "stylized_well.glb", by="misiek13", license="CC BY 4.0",
                         page="https://sketchfab.com/3d-models/stylized-well-bc11fc89daa3483ebe4261daa3a9dea6", height=3.4, tris=5000, cut=0.4),
    "Adopted_Bus": dict(file=SK + "free_1940s_city_buscoach_white_motor_co..glb", by="Libau Media (robinmikart)", license="CC BY 4.0",
                        page="https://sketchfab.com/3d-models/free-1940s-city-buscoach-white-motor-co-3c9c813fedba4f5caf3fe8cefee1bd0c", height=3.3, tris=22000, cut=0.7),
    "Adopted_Windmill": dict(file=SK + "-game_ready-_stylized_fox_village_windmill.glb", by="LisaRichter", license="CC BY 4.0",
                             page="https://sketchfab.com/3d-models/game-ready-stylized-fox-village-windmill-29d7de4a599047b9b9c85ae64153f916", height=13.0, cut=0.6),
}
