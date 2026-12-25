"""Khaled's models from Tripo 3D that tools/blender/tripo.py makes game-ready. Read by tripo.py, not run by itself.

    blender -b --factory-startup --disable-autoexec -P tools/blender/tripo.py -- Phone_Box      makes Tripo_Phone_Box.fbx and its two pictures

The name of an entry is the name of our stand-in that it replaces (game/Assets/_Rei/Art/Models/<name>.fbx).
file: what Khaled exported from Tripo Studio. It lies in tripo/<name>/original.glb and is not in Git (far too big).
link: the page of the model in Tripo Studio. It is the proof the jam asks for, so no entry goes into the game without it.
tall: metres. sink: metres of it that stand in the ground. tris: the most triangles the game model may have. yaw: degrees it is turned, so its front looks the way our stand-in looks.
texture: points of its pictures (1024, a hero 2048). reach: how far the bake looks for the high model, as a part of its height (0.02).
recolor: a function on its colors (numbers from 0 to 1), if one of them does not belong into our night.
An entry whose file is not there is skipped, so this list may name models that are still to come. The sizes are those of docs/tripo-list.md.
The proof for people is tripo/README.md: picture, Tripo Studio, the game, for every model.
"""
# Models that are made but not shown yet: tripo.py makes them only when they are named, so no half-fitted model gets into the world.
HELD = ['Giant', 'Bus', 'Guest_1', 'Guest_3', 'Guest_8', 'Desert_Camel', 'Desert_Sundial_Gate', 'Rabbit', 'Twin', 'Stone_Hand']
MODELS = {
    "Phone_Box": dict(file="tripo/Phone_Box/original.glb", link="https://studio.tripo3d.ai/workspace/generate/adf87fa5-d277-4078-ac55-947d715430f5", tall=2.5, tris=4000, yaw=180),  # its open side looks to the player who comes, like our stand-in
    "Desert_Jar_b": dict(file="tripo/Desert_Jar_b/original.glb", link="https://studio.tripo3d.ai/workspace/generate/f2dcc064-ad81-41c5-bf59-586b29896a80", tall=1.39, tris=3000, yaw=180),
    "Desert_Cactus_b": dict(file="tripo/Desert_Cactus_b/original.glb", link="https://studio.tripo3d.ai/workspace/generate/61e42d9f-9e79-4333-b1f3-a57e937a674b", tall=1.26, tris=4000, yaw=180),
    "Clock_Tower": dict(file="tripo/Clock_Tower/original.glb", link="https://studio.tripo3d.ai/workspace/generate/3b1fd49e-02cb-474e-84be-d5824f1c797a", tall=22.0, tris=9000, yaw=180, texture=2048),  # ours is 28.9 m tall and thin. Tripo's is stout: at 28.9 m it would be 14 m wide. At 22 m it is 10.6
    "Desert_Ship": dict(file="tripo/Desert_Ship/original.glb", link="https://studio.tripo3d.ai/workspace/generate/ada57f9b-c816-41b4-887b-54491258c5d1", tall=9.5, tris=12000, yaw=180, texture=2048),
    "Desert_Palm_a": dict(file="tripo/Desert_Palm_a/original.glb", link="https://studio.tripo3d.ai/workspace/generate/bede2cf1-59a7-4d1b-9de4-a9f4da248104", tall=5.36, tris=5000, yaw=180),
    "Desert_Carousel_Horse": dict(file="tripo/Desert_Carousel_Horse/original.glb", link="https://studio.tripo3d.ai/workspace/generate/74f905ce-daec-4fce-a709-a347829e43a5", tall=3.05, tris=6000, yaw=180),
    "Desert_Tower_Fallen": dict(file="tripo/Desert_Tower_Fallen/original.glb", link="https://studio.tripo3d.ai/workspace/generate/8bcfa9b2-8f6a-4fb3-a145-c0d3a46f6a36", tall=6.0, tris=9000, yaw=180),  # 18.7 m long, as long as the unseen wall that hides you behind it
    "Foreign_Minecart": dict(file="tripo/Foreign_Minecart/original.glb", link="https://studio.tripo3d.ai/workspace/generate/3482f2c9-9b5c-401c-bb5c-310aef7a25cd", tall=1.25, tris=4000, yaw=90),  # it stands along the rails
    "Foreign_Mushroom": dict(file="tripo/Foreign_Mushroom/original.glb", link="https://studio.tripo3d.ai/workspace/generate/ea18f5b4-7db5-475a-be94-1111c08c8e3a", tall=1.0, tris=3000, yaw=180),
    "Foreign_Well": dict(file="tripo/Foreign_Well/original.glb", link="https://studio.tripo3d.ai/workspace/generate/aab093ee-4d10-48eb-b225-b19dcebeda38", tall=4.05, tris=6000, yaw=180),
    "Toy_Rabbit": dict(file="tripo/Toy_Rabbit/original.glb", link="https://studio.tripo3d.ai/workspace/generate/70d30b17-cc7f-406e-9475-c3d11e8b2b3e", tall=0.28, tris=2000, yaw=180, lies=True),
    "Ticket_Booth": dict(file="tripo/Ticket_Booth/original.glb", link="https://studio.tripo3d.ai/workspace/generate/09817ee5-b8c2-4b1a-97ba-36e406150688", tall=2.65, tris=4000, yaw=180),
    "Temple": dict(file="tripo/Temple/original.glb", link="https://studio.tripo3d.ai/workspace/generate/ad298830-8381-433b-b8bd-87051eada650", tall=6.6, tris=9000, yaw=180),
    "Swing_Tree": dict(file="tripo/Swing_Tree/original.glb", link="https://studio.tripo3d.ai/workspace/generate/77dd21b5-19e9-4cd7-9a1a-e770af7bce9f", tall=8.14, tris=8000, yaw=180),
    "Statue": dict(file="tripo/Statue/original.glb", link="https://studio.tripo3d.ai/workspace/generate/a1cbfadb-cd9e-455f-9a6e-b166e59f2a34", tall=4.88, tris=5000, yaw=180),
    "Statue_Head": dict(file="tripo/Statue_Head/original.glb", link="https://studio.tripo3d.ai/workspace/generate/2946d07a-6a97-4e2a-90ed-a5cbb3008193", tall=1.0, tris=1500, yaw=260, sink=0.14),  # its face looks at the player who comes (at 180 it looked at the foot of the statue), and its broken neck stands a hand deep in the ground, or it hovers
    "Stall_d": dict(file="tripo/Stall_d/original.glb", link="https://studio.tripo3d.ai/workspace/generate/d93d020f-1667-4142-9215-7c99777c459d", tall=3.5, tris=5000, yaw=180),  # 4 m wide, like the stall it replaces: its roof is the hiding place
    "Petrol_Pump_a": dict(file="tripo/Petrol_Pump_a/original.glb", link="https://studio.tripo3d.ai/workspace/generate/73966973-de5d-4dab-a371-739ab0e33a84", tall=2.33, tris=3000, yaw=180),
    "Scarecrow_1": dict(file="tripo/Scarecrow_1/original.glb", link="https://studio.tripo3d.ai/workspace/generate/8256f2fe-0314-41d7-965f-1c8c88fcd3cf", tall=2.55, tris=2500, yaw=0),  # it looks the way our stand-in looks: at yaw 180 all six stood with their backs to the player
    "Scarecrow_2": dict(file="tripo/Scarecrow_2/original.glb", link="https://studio.tripo3d.ai/workspace/generate/04381b5f-71ff-4dee-a1f0-c03d35eea95f", tall=2.44, tris=2500, yaw=0),
    "Scarecrow_4": dict(file="tripo/Scarecrow_4/original.glb", link="https://studio.tripo3d.ai/workspace/generate/48f24fa2-74fb-489b-8288-0b0d74759880", tall=2.37, tris=2500, yaw=0),
    "Scarecrow_5": dict(file="tripo/Scarecrow_5/original.glb", link="https://studio.tripo3d.ai/workspace/generate/b468e945-4dff-449c-8898-6616d03f9626", tall=2.71, tris=2500, yaw=0),
    "Scarecrow_6": dict(file="tripo/Scarecrow_6/original.glb", link="https://studio.tripo3d.ai/workspace/generate/1150da53-c7bb-45eb-8ce5-5edf638cbfbc", tall=2.42, tris=2500, yaw=0),
    "Lantern_Post_a": dict(file="tripo/Lantern_Post_a/original.glb", link="https://studio.tripo3d.ai/workspace/generate/5dcd62f6-54e5-404b-9374-e067bcc39a87", tall=3.29, tris=2500, yaw=180),
    "Luggage_Heap_a": dict(file="tripo/Luggage_Heap_a/original.glb", link="https://studio.tripo3d.ai/workspace/generate/b11cbdd7-ddbd-4076-b9f8-63392a5abce5", tall=2.24, tris=7000, yaw=180),
    "Scarecrow_3": dict(file="tripo/Scarecrow_3/original.glb", link="https://studio.tripo3d.ai/workspace/generate/cd225062-0dad-4ea4-875f-c0f5ff11eb60", tall=2.27, tris=2500, yaw=0),
    "Giant": dict(file="tripo/Giant/original.glb", link="https://studio.tripo3d.ai/workspace/generate/7f9e4f4b-52ba-4327-ab68-d27073e51ba9", tall=44.0, tris=20000, yaw=180, texture=2048),  # made, not in the game yet: its head, arms and lids move
    "Bus": dict(file="tripo/Bus/original.glb", link="https://studio.tripo3d.ai/workspace/generate/d1595273-e48b-4e3e-86d6-d235d63c49a6", tall=4.77, tris=12000, yaw=180, texture=2048),  # made, not in the game yet: its door, windows and riders are parts of ours
    "Guest_1": dict(file="tripo/Guest_1/original.glb", link="https://studio.tripo3d.ai/workspace/generate/c50e7099-5a95-4d1e-a27c-6b713b36c118", tall=1.12, tris=4000, yaw=180),  # made, not in the game yet: the lantern in its lap is part of our body
    "Guest_3": dict(file="tripo/Guest_3/original.glb", link="https://studio.tripo3d.ai/workspace/generate/36b3dc14-05b9-42fe-871d-afdfd9ae3a9c", tall=1.05, tris=4000, yaw=180),  # made, not in the game yet: the lantern in its lap is part of our body
    "Guest_8": dict(file="tripo/Guest_8/original.glb", link="https://studio.tripo3d.ai/workspace/generate/1d901f9a-c585-4502-8b87-7dcb39eeae51", tall=1.0, tris=4000, yaw=180),  # made, not in the game yet: the lantern in its lap is part of our body
    "Desert_Camel": dict(file="tripo/Desert_Camel/original.glb", link="https://studio.tripo3d.ai/workspace/generate/68a2ac62-f70d-4161-aee5-4ee4b1210b85", tall=2.79, tris=6000, yaw=180),  # made, not in the game yet: key and wheels turn
    "Desert_Sundial_Gate": dict(file="tripo/Desert_Sundial_Gate/original.glb", link="https://studio.tripo3d.ai/workspace/generate/b04b419f-7cf9-4717-af05-15c5a768340c", tall=7.29, tris=9000, yaw=180),  # made, not in the game yet: its door must sink into the ground
    "Hay_Wagon": dict(file="tripo/Hay_Wagon/original.glb", link="https://studio.tripo3d.ai/workspace/generate/9b041095-b5c7-447b-a729-03ab7026635b", tall=3.07, tris=5000, yaw=180),
    "Car": dict(file="tripo/Car/original.glb", link="https://studio.tripo3d.ai/workspace/generate/d7c64ce8-ab80-40e4-97a1-25901472f8fc", tall=3.0, tris=9000, yaw=0),  # its open back looks to the player who comes
    "Rabbit": dict(file="tripo/Rabbit/original.glb", link="https://studio.tripo3d.ai/workspace/generate/90e8c59c-bc9f-45a6-8aa2-84a0f7180823", tall=1.0, tris=12000, yaw=180, texture=2048),  # made, not in the game yet: ours is many parts that move (ears, arms, legs, scarf). One body has to be cut into them first
    "Twin": dict(file="tripo/Twin/original.glb", link="https://studio.tripo3d.ai/workspace/generate/363fcbd1-391a-4a05-8d3e-40410a37110f", tall=2.1, tris=12000, yaw=180, texture=2048),  # made, not in the game yet: the same, it moves in parts
    "Stone_Hand": dict(file="tripo/Stone_Hand/original.glb", link="https://studio.tripo3d.ai/workspace/generate/c3bc71af-d6ee-40bc-ba49-c0e2364c28be", tall=7.6, tris=12000, yaw=180),  # made, not in the game yet: ours is one piece with the long arm below it, and you land on its flat palm. Tripo's palm is tilted
}
