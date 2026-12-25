# Links to the assets of other makers

The big downloads are not in this repository. This page says where to get each of them again. It names **what is really used in the game**, and two more things: three models that are only stand-ins now (the well, the mushroom and the mine cart), and three textures of the desert scene for the trailer. What was tried and thrown away is not here.

What the licenses allow, and which file in the game comes from which model: [LICENSE-ASSETS.md](../LICENSE-ASSETS.md). Everything AI-made and everything not ours: [asset-log.csv](asset-log.csv).

## 3D models (Sketchfab)

All of them are under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/): free to use with the name of the maker. All of them were changed by Team Rei (size, fewer triangles, smaller pictures, colors of our night).

| Title | Maker | License | Used for |
|---|---|---|---|
| [Stylized Well](https://sketchfab.com/3d-models/stylized-well-bc11fc89daa3483ebe4261daa3a9dea6) | misiek13 (Michał Solarek) | CC BY 4.0 | Not shown any more. It was the well on the market until 25 December 2026. A Tripo model stands there now, and this file stays in the repository as a stand-in |
| [Stylized Mushroom (2)](https://sketchfab.com/3d-models/stylized-mushroom-2-8ce597d39bc44bcd9a12db1d48fa3c1f) | a_wilczek (Agata Wilczek) | CC BY 4.0 | Not shown any more. It was the big mushrooms in the cave until 25 December 2026. A Tripo model stands there now, and this file stays in the repository as a stand-in |
| [Stylized Minecart](https://sketchfab.com/3d-models/stylized-minecart-e9b653438dc54c41adc2ded0fd1dfcea) | Skylar Muffin | CC BY 4.0 | Not shown any more. It was the mine cart in the cave until 25 December 2026. A Tripo model stands there now, and this file stays in the repository as a stand-in |
| [Stylized Crystals](https://sketchfab.com/3d-models/stylized-crystals-dda6045d4c384b60a0b3659a86398126) | Citron Legacy | CC BY 4.0 | The crystals in the cave |
| [Handpainted Tree Pack](https://sketchfab.com/3d-models/handpainted-tree-pack-d246b8b4439d44c6adc854ebc5ffc5ba) | rudolfs | CC BY 4.0 | Pines, spruces and a dead tree in the village, the forest and the high grass |
| [Stylized Rocks and Cliffs Pack - Game Ready](https://sketchfab.com/3d-models/stylized-rocks-and-cliffs-pack-game-ready-fd45191815c14261b873dcd8e32ed376) | 3dmarkus.art | CC BY 4.0 | Boulders in the village, the gorge and on the road |
| [Medieval Market Asset Pack](https://sketchfab.com/3d-models/medieval-market-asset-pack-006ffc4ac5f34a1782f567b07e6605f2) | vmatthew | CC BY 4.0 | On the market and in the gardens of the village |
| [Stylized Medieval House \| FREE](https://sketchfab.com/3d-models/stylized-medieval-house-free-92cedcbac4f84083b04e10a6df6ef0f3) | Sem | CC BY 4.0 | One tall house up on the rocks above the village, where no way leads |

**To build them again:** download each model as `.glb`, put it into the folder `new-assets/` (Git ignores it) under the path that stands in `tools/blender/foreign_list.py`, and run `tools/blender/foreign.py`. You do not need them to open the game: the finished small models are in `game/Assets/_Rei/Art/Models/`.

## Textures (Poly Haven)

23 sets, all [CC0](https://creativecommons.org/publicdomain/zero/1.0/): free for any use, no credit needed. We name them anyway. `node tools/get-textures.mjs` downloads them, `tools/blender/textures.py` packs them into the 24 materials of the game.

| Texture | Our material |
|---|---|
| [bark_brown_02](https://polyhaven.com/a/bark_brown_02) | bark |
| [brown_leather](https://polyhaven.com/a/brown_leather) | leather |
| [clay_roof_tiles_02](https://polyhaven.com/a/clay_roof_tiles_02) | tiles |
| [damaged_plaster](https://polyhaven.com/a/damaged_plaster) | plaster |
| [distressed_painted_planks](https://polyhaven.com/a/distressed_painted_planks) | paint |
| [forrest_ground_01](https://polyhaven.com/a/forrest_ground_01) | earth |
| [grass_path_2](https://polyhaven.com/a/grass_path_2) | mud |
| [hessian_380](https://polyhaven.com/a/hessian_380) | cloth |
| [knitted_fleece](https://polyhaven.com/a/knitted_fleece) | knit |
| [leafy_grass](https://polyhaven.com/a/leafy_grass) | leaf |
| [medieval_blocks_05](https://polyhaven.com/a/medieval_blocks_05) | stone |
| [medieval_red_brick](https://polyhaven.com/a/medieval_red_brick) | brick |
| [mossy_cobblestone](https://polyhaven.com/a/mossy_cobblestone) | cobble |
| [mossy_rock](https://polyhaven.com/a/mossy_rock) | mossrock |
| [rock_face_03](https://polyhaven.com/a/rock_face_03) | rock |
| [roof_slates_02](https://polyhaven.com/a/roof_slates_02) | slates |
| [rusty_metal_02](https://polyhaven.com/a/rusty_metal_02) | metal |
| [rusty_painted_metal](https://polyhaven.com/a/rusty_painted_metal) | paintmetal |
| [slate_floor_02](https://polyhaven.com/a/slate_floor_02) | slab |
| [thatch_roof_angled](https://polyhaven.com/a/thatch_roof_angled) | thatch |
| [weathered_brown_planks](https://polyhaven.com/a/weathered_brown_planks) | wood |
| [worn_asphalt](https://polyhaven.com/a/worn_asphalt) | asphalt |
| [worn_cracked_plaster](https://polyhaven.com/a/worn_cracked_plaster) | plaster2 |

Three more, also CC0, only for the ground of stage 2. That is the desert scene for the trailer, and it is in no build. They lie in `game/Assets/_Rei/Art/Land/`.

| Texture | Used for |
|---|---|
| [aerial_beach_01](https://polyhaven.com/a/aerial_beach_01) | sand |
| [mud_cracked_dry_03](https://polyhaven.com/a/mud_cracked_dry_03) | clay |
| [sandstone_cracks](https://polyhaven.com/a/sandstone_cracks) | sandstone |

## Sounds (freesound.org)

56 recordings, all CC0. The full list with checksums and with every sound they became is [audio/licenses.csv](../audio/licenses.csv).

| Maker | Recordings |
|---|---|
| 6polnic | [hamp rope creaks](https://freesound.org/s/231438/) |
| aardsreal | [water drip free](https://freesound.org/s/842164/) |
| am7 | [bus closing door](https://freesound.org/s/520753/) |
| anthousai | [glass singing wine glass full 02](https://freesound.org/s/447778/) |
| bassimat | [warm lo fi drone](https://freesound.org/s/858803/) |
| benjaminnelan | [wooden click](https://freesound.org/s/321083/) |
| bini_trns | [stone scratching over rock close up h6](https://freesound.org/s/354094/) |
| calgre | [flags flapping](https://freesound.org/s/467125/) |
| dynamique | [quiet respiration woman](https://freesound.org/s/554735/) |
| felixblume | [electric post singing in the wind](https://freesound.org/s/217394/) |
| flumpytripod | [dry grasses in wind](https://freesound.org/s/845415/) |
| folkman | [music box f 1](https://freesound.org/s/70173/), [music box a 2](https://freesound.org/s/70176/), [music box b 2](https://freesound.org/s/70178/), [music box d 1](https://freesound.org/s/70181/), [music box d 2](https://freesound.org/s/70182/), [music box e 1](https://freesound.org/s/70184/), [music box e 2](https://freesound.org/s/70185/), [music box f 2](https://freesound.org/s/70187/), [music box g 2](https://freesound.org/s/70188/) |
| fthgurdy | [gentle wind](https://freesound.org/s/528944/) |
| giddster | [breathing calm mouth exhale](https://freesound.org/s/336532/), [phone hanging up](https://freesound.org/s/360528/) |
| hmtsccsound | [bec low bell solo](https://freesound.org/s/554655/) |
| housed1j | [moaning chair](https://freesound.org/s/175410/) |
| ienba | [fabric flapping](https://freesound.org/s/701647/), [generic footsteps](https://freesound.org/s/702399/), [soft fabric rustle](https://freesound.org/s/850705/) |
| khenshom | [foley cotton clothes rustling fabric movement sound](https://freesound.org/s/481075/) |
| kyles | [room tone small space quiet](https://freesound.org/s/637808/) |
| lewisemmott5 | [creaky chair sit](https://freesound.org/s/732163/) |
| mincedbeats | [cushion impacts](https://freesound.org/s/593948/) |
| owstu | [2 notes female humming](https://freesound.org/s/727698/) |
| partiels | [partiels wind mountain drome](https://freesound.org/s/688899/) |
| pcwvdmark | [inside a traditional dutch windmill 2](https://freesound.org/s/345846/) |
| peoplearehappy | [soft impact3](https://freesound.org/s/841274/) |
| pnwheeler | [diesel bus pulling away](https://freesound.org/s/831721/) |
| realsquink | [wooden gate](https://freesound.org/s/788015/) |
| reg7783 | [wooden gate](https://freesound.org/s/322192/) |
| richerlandtv | [fluorescent light](https://freesound.org/s/824571/) |
| risto_alcinov | [residential staircase window rattle](https://freesound.org/s/371256/) |
| rmutt | [boat ramp](https://freesound.org/s/147266/) |
| ross_sinc | [sliding wooden shutter with a clunk](https://freesound.org/s/444793/) |
| royalrose | [glass clink1](https://freesound.org/s/560298/) |
| sandwichbill | [wooden creaking door](https://freesound.org/s/842232/) |
| securesubset | [footsteps dirt grass ground nature](https://freesound.org/s/813621/), [footsteps stone rock concrete cement](https://freesound.org/s/813622/) |
| smoseson | [a3](https://freesound.org/s/48024/) |
| soundandmelodies | [sfx dry grasshaymovement](https://freesound.org/s/776155/) |
| soupods | [umbrella opening](https://freesound.org/s/676091/) |
| spookymodem | [wood thud underfoot](https://freesound.org/s/202106/) |
| stondi | [floorboards creaking](https://freesound.org/s/248258/) |
| trebblofang | [deepbassdrone](https://freesound.org/s/719853/) |
| valentinpetiteau | [finger slide wood tap](https://freesound.org/s/567861/) |
| yoyodaman234 | [distant waterfall 1](https://freesound.org/s/348824/) |
| zerolagtime | [car horn 2x](https://freesound.org/s/66586/) |

## Letters (Google Fonts)

Both under the [SIL Open Font License 1.1](https://openfontlicense.org/).

| Font | Used for |
|---|---|
| [Baloo Bhaijaan 2](https://github.com/google/fonts/tree/main/ofl/baloobhaijaan2) | All English and Arabic texts |
| [ZCOOL KuaiLe](https://github.com/google/fonts/tree/main/ofl/zcoolkuaile) | All Chinese texts |
