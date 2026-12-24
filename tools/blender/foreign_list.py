"""The models of other makers that are in the game. tools/blender/foreign.py turns each entry into a model with its pictures.

Every entry: name (the file in Art/Models), file (in new-assets/, which is not in Git), tall or wide in metres, and who made it.
Optional: pick (which pieces of the file), yaw and tip (degrees), stretch, tris (at most), texture (points), recolor (a function on its colors).
All of them are changed by Team Rei: size, fewer triangles and smaller pictures, colors pulled into our night.
The same names stand in docs/asset-log.csv, LICENSE-ASSETS.md and in the credits of the game (Credits.cs).
"""
import numpy as np

BY = "CC BY 4.0"


def to_teal(rgb):
    """The red and ochre of the mushroom become the teal of our cave. Light stays light and dark stays dark."""
    grey = rgb @ np.array([0.3, 0.55, 0.15], dtype=np.float32)
    teal = np.stack([grey * 0.42, grey * 0.95 + 0.03, grey * 1.0 + 0.05], -1)
    warm = np.clip((rgb[..., 0] - rgb[..., 2]) * 2.2, 0, 1)[..., None]  # how red or ochre a point is
    return rgb * (1 - warm) * np.array([0.7, 0.95, 1.0]) + teal * warm


def to_violet(rgb):
    """The cyan crystals become the violet ones of our cave."""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    return np.stack([r * 0.4 + b * 0.5, g * 0.32 + r * 0.2, b * 0.96], -1)


def green_to_red(rgb):
    """Green belongs to the giant. The green roof tiles of the house become the dark red ones of our village."""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    green = np.clip((g - np.maximum(r, b)) * 4.0, 0, 1)[..., None]  # how green a point is
    light = (rgb @ np.array([0.3, 0.55, 0.15], dtype=np.float32))[..., None]
    red = np.concatenate([light * 0.95 + 0.04, light * 0.30, light * 0.30], -1)
    return rgb * (1 - green) + red * green


def piece(name):
    return lambda o: o.name == name


def pieces(*starts, but=()):
    """Every piece whose name begins with one of these words, but not with one of those."""
    return lambda o: o.name.startswith(starts) and not (but and o.name.startswith(but))


TREES = dict(file="high-assets/handpainted_tree_pack.glb", title="Handpainted Tree Pack", maker="rudolfs", link="https://sketchfab.com/3d-models/handpainted-tree-pack-d246b8b4439d44c6adc854ebc5ffc5ba", license=BY)
ROCKS = dict(file="high-assets/stylized_rocks_and_cliffs_pack_-_game_ready.glb", title="Stylized Rocks and Cliffs Pack - Game Ready", maker="3dmarkus.art",
             link="https://sketchfab.com/3d-models/stylized-rocks-and-cliffs-pack-game-ready-fd45191815c14261b873dcd8e32ed376", license=BY)

MARKET = dict(file="high-assets/medieval_market_asset_pack.glb", title="Medieval Market Asset Pack", maker="vmatthew",
              link="https://sketchfab.com/3d-models/medieval-market-asset-pack-006ffc4ac5f34a1782f567b07e6605f2", license=BY)

FOREIGN = [
    # tall pines: 13 m like our own, so the same numbers place them
    dict(TREES, name="Foreign_Pine_a", pick=piece("pine_1_pine_0"), tall=13.0, pictures="Foreign_Pine"),
    dict(TREES, name="Foreign_Pine_b", pick=piece("pine_2_pine_0"), tall=13.0, pictures="Foreign_Pine"),
    dict(TREES, name="Foreign_Pine_c", pick=piece("pine_3_pine_0"), tall=13.0, pictures="Foreign_Pine"),
    # small spruces with branches down to the ground: you can hide behind them
    dict(TREES, name="Foreign_Spruce_a", pick=piece("spruce_2_spruce_0"), tall=4.6, pictures="Foreign_Spruce"),
    dict(TREES, name="Foreign_Spruce_b", pick=piece("spruce_3_spruce_0"), tall=4.6, stretch=(0.8, 0.8, 1), pictures="Foreign_Spruce"),
    dict(TREES, name="Foreign_Spruce_c", pick=piece("spruce_1_spruce_0"), tall=4.2, stretch=(0.72, 0.72, 1), pictures="Foreign_Spruce"),
    dict(TREES, name="Foreign_Dead_Tree", pick=piece("oak_dead_3_oak_0"), tall=6.0, pictures="Foreign_Oak"),
    dict(TREES, name="Foreign_Oak", pick=piece("oak_green_2_oak_0"), tall=7.0, pictures="Foreign_Oak"),
    # rocks: one metre wide, so the number that places one is its width
    dict(ROCKS, name="Foreign_Rock_a", pick=lambda o: o.name.startswith("SM_RockPack_Rock_07"), wide=1.0, pictures="Foreign_Rock"),
    dict(ROCKS, name="Foreign_Rock_b", pick=lambda o: o.name.startswith("SM_RockPack_Rock_01"), wide=1.0, pictures="Foreign_Rock"),
    dict(ROCKS, name="Foreign_Rock_c", pick=lambda o: o.name.startswith("SM_RockPack_Rock_04"), wide=1.0, pictures="Foreign_Rock"),
    dict(ROCKS, name="Foreign_Rocks_a", pick=lambda o: o.name.startswith("SM_RockPack_RockGroups_01"), wide=1.0),
    dict(ROCKS, name="Foreign_Rocks_b", pick=lambda o: o.name.startswith("SM_RockPack_RockGroups_02"), wide=1.0),
    dict(ROCKS, name="Foreign_Cliff_a", pick=lambda o: o.name.startswith("SM_RockPack_Cliff_07_B"), wide=1.0, pictures="Foreign_Cliff"),
    dict(ROCKS, name="Foreign_Cliff_b", pick=lambda o: o.name.startswith("SM_RockPack_Cliff_07_D"), wide=1.0, pictures="Foreign_Cliff"),
    # The market pack has 48 materials and 136 pictures. Each thing we take gets one new picture ("sheet"), onto which its own are painted again.
    # The goods of a stall, without its counter and its small roof: our own wide cloth roof stays, because it is the hiding place.
    # Only what lies on the counter. The counter itself is our own again: a reviewer read the dark banded body of the pack as metal blinds.
    dict(MARKET, name="Foreign_Goods", pick=pieces("Apple", "Carrot", "Shroom", "Melon", "Pottery1", "Pottery2", "Sack2.001", "Wooden Crate", but=("Wooden Crate.002",)),
         wide=2.5, stretch=(1, 0.5, 1), tris=6000, sheet=1024),
    dict(MARKET, name="Foreign_Barrel", pick=pieces("Barrel1"), tall=1.34, sheet=1024, gap=0.03),  # with 512 and no room the grey of its hoops ran along the edges of the staves as white lines
    dict(MARKET, name="Foreign_Crate", pick=pieces("Box3"), wide=1.0, stretch=(1, 1, 1.18), sheet=512),  # one metre, the number that places it is its size
    dict(MARKET, name="Foreign_Sacks", pick=pieces("Sack1", "Sack2_", "Pottery3", "Pottery4"), tall=0.72, sheet=512),  # lower than the hero: nobody takes them for cover
    dict(MARKET, name="Foreign_Bottles", pick=pieces("Bottle"), tall=0.34, sheet=256),
    dict(MARKET, name="Foreign_Handcart", pick=pieces("Handcart", "Bucket"), tall=1.9, sheet=1024),
    dict(MARKET, name="Foreign_Wheel", pick=pieces("Wheel"), tall=1.15, sheet=512),
    dict(name="Foreign_House", file="high-assets/stylized_medieval_house__free.glb", tall=9.6, recolor=green_to_red, title="Stylized Medieval House | FREE", maker="Sem",
         link="https://sketchfab.com/3d-models/stylized-medieval-house-free-92cedcbac4f84083b04e10a6df6ef0f3", license=BY),
    dict(name="Foreign_Well", file="high-assets/stylized_well.glb", tall=4.05, title="Stylized Well", maker="misiek13 (Michał Solarek)",
         link="https://sketchfab.com/3d-models/stylized-well-bc11fc89daa3483ebe4261daa3a9dea6", license=BY),
    dict(name="Foreign_Mushroom", file="high-assets/stylized_mushroom_2.glb", tall=1.0, recolor=to_teal, title="Stylized Mushroom (2)", maker="a_wilczek (Agata Wilczek)",
         link="https://sketchfab.com/3d-models/stylized-mushroom-2-8ce597d39bc44bcd9a12db1d48fa3c1f", license=BY),
    dict(name="Foreign_Minecart", file="high-assets/stylized_minecart.glb", tall=1.0, title="Stylized Minecart", maker="Skylar Muffin",
         link="https://sketchfab.com/3d-models/stylized-minecart-e9b653438dc54c41adc2ded0fd1dfcea", license=BY),
    dict(name="Foreign_Crystals", file="high-assets/stylized_crystals.glb", tall=1.0, no_floor=0.13, recolor=to_violet, title="Stylized Crystals", maker="Citron Legacy",
         link="https://sketchfab.com/3d-models/stylized-crystals-dda6045d4c384b60a0b3659a86398126", license=BY),
]
