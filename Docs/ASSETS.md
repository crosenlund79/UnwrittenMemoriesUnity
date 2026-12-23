# Asset register

Everything in this repository is free to use commercially in Unity. Nothing was purchased for it.

| Source | What | Licence | Notes |
|---|---|---|---|
| [Poly Haven](https://polyhaven.com) | Models, surfaces, sky (full list below) | CC0 1.0 | No attribution required. Credited anyway. |
| Made for this project | Everything in `Assets/Art/Kit`, `Assets/Art/Models/Conifers`, `Assets/Art/Meshes`, custom textures | Project-owned | Built by `Tools/blender` and `Tools/*.py`. The conifers are rebuilt from Poly Haven's `fir_tree_01` and fir saplings. The mirror figure uses the head of `marble_bust_01`. |
| HorrorHospital (Godot) | `Assets/Audio/Legacy`, and `Derived` clips cut from it | Project-owned | See the open question below. Per-file source in `audio_catalogue.csv`. |
| ElevenLabs | `Assets/Audio/Generated` | Commercial use granted to output made on a paid plan | Made on the project's existing account. No extra credits were bought. AI-generated: declare it on the Steam content survey. |
| ElevenLabs, U003/U004 | `Assets/Audio/Generated/U003` (273 clips, from `Tools/generate_u003_audio.py` and `prepare_u003_audio.py`; raw takes in `Tools/audio_raw/u003`) | As ElevenLabs above | Voices: Claire `zwXJekcXXhKWo2NhxDc5`, Daniel `nL9QAA04HcMzDcJGoAyN`, Emily `rYEwTT6Fkd9hp6h3uz0H`. Prompt and credits per file in `audio_u003_manifest.csv`. |
| ElevenLabs, U004-R1 | `c_forest_3`, `shadow_groan`, `shadow_seize`, `snow_drag`, `snow_gust` in `Assets/Audio/Generated/U003` | As ElevenLabs above | 547 credits. Listed in `audio_u003_manifest.csv`. |
| Made for this project, U004-R1 | The theme (`theme_main_1`, `theme_broken_1`, `theme_close_1`), from `Tools/compose_theme.py` | Project-owned | An original motif, synthesised in code. No samples, no generated music. |
| Made for this project, U004-R1 | 22 new kit models (stove, beds, soft toys, doll, shoes, skis, woodpile, lamps and more) from `Tools/blender/kit_refinement.py`; `tendril`, `print_cotton`, `plaid_wool` in `Assets/Art/Story` from `Tools/make_refinement_textures.py` | Project-owned | |
| Made for this project, U003 | `Assets/Art/Story` (map, calendar, drawings, dials, gift tag, footprints, mirror plate), from `Tools/make_story_textures.py` and the game's own forest | Project-owned | The map is an invented drawing that uses real place names; it is not traced from a published map. |
| [Steam Audio 4.8.1](https://github.com/ValveSoftware/steam-audio) | `Assets/Plugins/SteamAudio` | Apache 2.0 | Unmodified. |
| [Universal Animation Library](https://quaternius.com) (Quaternius) | `Assets/Animation/Claire/UAL1_Standard_RM.fbx`: idle, walk, jog, crouch, sit. Claire prototype | CC0 1.0 | Licence text beside it. `Hands_Relaxed.anim` is project-owned. |
| Daz 3D and its artists, Claire prototype | Elena 9 HD, Megan Straight Hair, Card Brows 06, Genesis 9 Eyelashes, base shirt, Viking trousers, Worker boots, G9 Iris 09 | Daz EULA. **Not in this repository and not distributable** without Interactive Licenses | Local only, in the git-ignored `Assets/DazLocal`. See `CLAIRE_PROTOTYPE.md`. |
| EB Garamond | Font | SIL OFL 1.1 | Licence text beside the font. |
| [Kalam](https://github.com/google/fonts/tree/main/ofl/kalam) (Indian Type Foundry) | `Assets/Resources/Fonts/Kalam.ttf`, Claire's journal hand | SIL OFL 1.1 | Licence text beside the font (`Kalam-OFL.txt`). |
| ElevenLabs, U004-R2 | Sound effects in `Assets/Audio/Generated/U003`: cloth brush, dog bark, door bump/knock/latch/slam/strain, flies, journal, lantern on/off, pencil, shadow pass, snow burst/roll, snowman howl, light steps and stomping overhead, whispers (raw takes in `Tools/audio_raw/u003`) | As ElevenLabs above | 1,506 credits of the approved 4,000. Sound effects only, no new voices. Listed in `audio_u003_manifest.csv`. |
| Made for this project, U004-R2 | Journal paper, 14 pencil sketches and the window figure in `Assets/Resources/Journal` (`Tools/make_journal_art.py`); rag runner and rug, cushion weaves, cobwebs, dust mote and newsprint in `Assets/Art/Home` (`Tools/make_home_textures.py` and the builder); painted panel doors, cloth curtains and towels, flies, the dormer, built in code | Project-owned | |

**Open question.** The old repository says the provenance of the recordings in its `assets/audio/_inbox` is held by the project owner. Most of those recordings left the project with the hospital in U003; what remains is in `Assets/Audio/Legacy` and `Derived`. Confirm those sources before a commercial release.

## Poly Haven

Used or kept in reserve. Assets that only the retired scenes used were removed in U003.

| Asset | Kind | Author |
|---|---|---|
| [ArmChair_01](https://polyhaven.com/a/ArmChair_01) | model 2k | Kirill Sannikov |
| [ClassicNightstand_01](https://polyhaven.com/a/ClassicNightstand_01) | model 1k | Kirill Sannikov |
| [GothicBed_01](https://polyhaven.com/a/GothicBed_01) | model 2k | Kirill Sannikov |
| [GothicCabinet_01](https://polyhaven.com/a/GothicCabinet_01) | model 1k | Kirill Sannikov |
| [GothicCommode_01](https://polyhaven.com/a/GothicCommode_01) | model 1k | Kirill Sannikov |
| [Rockingchair_01](https://polyhaven.com/a/Rockingchair_01) | model 1k | Jorge Camacho |
| [adjustable_wrench](https://polyhaven.com/a/adjustable_wrench) | model 1k | Mateusz Sadek |
| [alarm_clock_01](https://polyhaven.com/a/alarm_clock_01) | model 1k | Yann Kervran, James Ray Cock |
| [asphalt_snow](https://polyhaven.com/a/asphalt_snow) | texture 2k | eye-candy.xyz |
| [bananas](https://polyhaven.com/a/bananas) | model 1k | Alexander Shulha |
| [bark_debris_01](https://polyhaven.com/a/bark_debris_01) | model 1k | Greg Zaal, Jenelle van Heerden |
| [barrel_stove](https://polyhaven.com/a/barrel_stove) | model 2k | MP |
| [bench_vice_01](https://polyhaven.com/a/bench_vice_01) | model 1k | Antanas Kep, Yann Kervran |
| [book_encyclopedia_set_01](https://polyhaven.com/a/book_encyclopedia_set_01) | model 1k | John Malcolm |
| [boulder_01](https://polyhaven.com/a/boulder_01) | model 2k | Rico Cilliers |
| [brass_candleholders](https://polyhaven.com/a/brass_candleholders) | model 1k | Tina |
| [brass_goblets](https://polyhaven.com/a/brass_goblets) | model 1k | Tina |
| [brass_pan_01](https://polyhaven.com/a/brass_pan_01) | model 1k | Rico Cilliers |
| [brown_mud_leaves_01](https://polyhaven.com/a/brown_mud_leaves_01) | texture 2k | Rob Tuytel |
| [caged_hanging_light](https://polyhaven.com/a/caged_hanging_light) | model 1k | Ulan Cabanilla |
| [cardboard_box_01](https://polyhaven.com/a/cardboard_box_01) | model 1k | Rahul Chaudhary |
| [carrot_cake](https://polyhaven.com/a/carrot_cake) | model 1k | Greg Zaal, James Ray Cock |
| [carved_wooden_elephant](https://polyhaven.com/a/carved_wooden_elephant) | model 1k | Greg Zaal |
| [carved_wooden_plate](https://polyhaven.com/a/carved_wooden_plate) | model 1k | Jan Martens |
| [ceramic_vase_01](https://polyhaven.com/a/ceramic_vase_01) | model 1k | James Ray Cock |
| [chess_set](https://polyhaven.com/a/chess_set) | model 1k | Riley Queen |
| [cleaner_tin_01](https://polyhaven.com/a/cleaner_tin_01) | model 1k | Tom Phillips |
| [clipboard](https://polyhaven.com/a/clipboard) | model 1k | ProgrammerOnCoffee |
| [concrete_floor_worn_001](https://polyhaven.com/a/concrete_floor_worn_001) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [cotton_jersey](https://polyhaven.com/a/cotton_jersey) | texture 2k | Rico Cilliers, colormass |
| [croissant](https://polyhaven.com/a/croissant) | model 1k | Greg Zaal, Dario Barresi |
| [cross_pein_hammer](https://polyhaven.com/a/cross_pein_hammer) | model 1k | Tics |
| [damaged_plaster](https://polyhaven.com/a/damaged_plaster) | texture 2k | Amal Kumar |
| [dark_wood](https://polyhaven.com/a/dark_wood) | texture 2k | Dario Barresi, Dimitrios Savva, Rico Cilliers |
| [dead_tree_trunk](https://polyhaven.com/a/dead_tree_trunk) | model 2k | Rob Tuytel |
| [dead_tree_trunk_02](https://polyhaven.com/a/dead_tree_trunk_02) | model 2k | Jenelle van Heerden, Rico Cilliers |
| [desk_lamp_arm_01](https://polyhaven.com/a/desk_lamp_arm_01) | model 1k | Kuutti Siitonen, Yann Kervran |
| [dining_chair_02](https://polyhaven.com/a/dining_chair_02) | model 1k | James Ray Cock |
| [dirty_concrete](https://polyhaven.com/a/dirty_concrete) | texture 2k | Rob Tuytel |
| [distressed_painted_planks](https://polyhaven.com/a/distressed_painted_planks) | texture 2k | Rob Tuytel |
| [drawer_cabinet](https://polyhaven.com/a/drawer_cabinet) | model 2k | Ulan Cabanilla |
| [dry_branches_medium_01](https://polyhaven.com/a/dry_branches_medium_01) | model 1k | Rico Cilliers |
| [dustpan](https://polyhaven.com/a/dustpan) | model 1k | Balen |
| [electric_stove](https://polyhaven.com/a/electric_stove) | model 2k | Kuutti Siitonen |
| [fancy_picture_frame_01](https://polyhaven.com/a/fancy_picture_frame_01) | model 1k | Rico Cilliers, Rob Tuytel |
| [fancy_picture_frame_02](https://polyhaven.com/a/fancy_picture_frame_02) | model 1k | Rob Tuytel, Rico Cilliers |
| [fern_02](https://polyhaven.com/a/fern_02) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_sapling](https://polyhaven.com/a/fir_sapling) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_sapling_medium](https://polyhaven.com/a/fir_sapling_medium) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_tree_01](https://polyhaven.com/a/fir_tree_01) | model 2k | Rico Cilliers, Rob Tuytel |
| [fire_alarm](https://polyhaven.com/a/fire_alarm) | model 1k | Slinc |
| [floor_tiles_06](https://polyhaven.com/a/floor_tiles_06) | texture 2k | Rob Tuytel |
| [floral_jacquard](https://polyhaven.com/a/floral_jacquard) | texture 2k | Rico Cilliers, colormass |
| [food_apple_01](https://polyhaven.com/a/food_apple_01) | model 1k | Oliver Harries |
| [football](https://polyhaven.com/a/football) | model 1k | Amal Kumar |
| [forest_leaves_03](https://polyhaven.com/a/forest_leaves_03) | texture 2k | Dimitrios Savva, Rob Tuytel |
| [forrest_ground_01](https://polyhaven.com/a/forrest_ground_01) | texture 2k | Rob Tuytel |
| [garden_gloves_01](https://polyhaven.com/a/garden_gloves_01) | model 1k | Satyaki Mandal |
| [garden_gnome](https://polyhaven.com/a/garden_gnome) | model 1k | Bhargav Kubal |
| [grass_medium_01](https://polyhaven.com/a/grass_medium_01) | model 1k | Rico Cilliers, Rob Tuytel |
| [grass_medium_02](https://polyhaven.com/a/grass_medium_02) | model 1k | Rico Cilliers |
| [grey_plaster](https://polyhaven.com/a/grey_plaster) | texture 2k | Rob Tuytel |
| [grey_plaster_02](https://polyhaven.com/a/grey_plaster_02) | texture 2k | Rob Tuytel |
| [grey_roof_01](https://polyhaven.com/a/grey_roof_01) | texture 2k | Rob Tuytel |
| [hand_plane_no4](https://polyhaven.com/a/hand_plane_no4) | model 1k | Satyaki Mandal |
| [handsaw_wood](https://polyhaven.com/a/handsaw_wood) | model 1k | Konrad Szałankiewicz |
| [hanging_picture_frame_01](https://polyhaven.com/a/hanging_picture_frame_01) | model 1k | James Ray Cock |
| [hanging_picture_frame_02](https://polyhaven.com/a/hanging_picture_frame_02) | model 1k | James Ray Cock |
| [hanging_picture_frame_03](https://polyhaven.com/a/hanging_picture_frame_03) | model 1k | James Ray Cock |
| [hessian_230](https://polyhaven.com/a/hessian_230) | texture 2k | Rico Cilliers, colormass |
| [industrial_wall_lamp](https://polyhaven.com/a/industrial_wall_lamp) | model 1k | Kuutti Siitonen |
| [jug_01](https://polyhaven.com/a/jug_01) | model 1k | Kuutti Siitonen |
| [kloppenheim_02_puresky](https://polyhaven.com/a/kloppenheim_02_puresky) | hdri 4k | Greg Zaal, Jarod Guest |
| [knitted_fleece](https://polyhaven.com/a/knitted_fleece) | texture 2k | Rico Cilliers, colormass |
| [korean_fire_extinguisher_01](https://polyhaven.com/a/korean_fire_extinguisher_01) | model 1k | UM JOORIN |
| [lemon](https://polyhaven.com/a/lemon) | model 1k | Kuutti Siitonen |
| [linoleum_brown](https://polyhaven.com/a/linoleum_brown) | texture 2k | Rob Tuytel |
| [long_life_food](https://polyhaven.com/a/long_life_food) | model 1k | Mia Pecina Zorko |
| [long_white_tiles](https://polyhaven.com/a/long_white_tiles) | texture 2k | Jenelle van Heerden, Sergej Majboroda |
| [mantel_clock_01](https://polyhaven.com/a/mantel_clock_01) | model 1k | Yann Kervran, Rico Cilliers |
| [medical_box](https://polyhaven.com/a/medical_box) | model 1k | Ulan Cabanilla |
| [metal_jerrycan_green](https://polyhaven.com/a/metal_jerrycan_green) | model 1k | Ulan Cabanilla |
| [metal_jug](https://polyhaven.com/a/metal_jug) | model 1k | Anzor Lezhava |
| [metal_toolbox](https://polyhaven.com/a/metal_toolbox) | model 1k | Mateusz Sadek |
| [modular_wooden_pier](https://polyhaven.com/a/modular_wooden_pier) | model 2k | Rico Cilliers |
| [moss_01](https://polyhaven.com/a/moss_01) | model 1k | Rob Tuytel |
| [moss_wood](https://polyhaven.com/a/moss_wood) | texture 2k | Rob Tuytel |
| [mossy_rock](https://polyhaven.com/a/mossy_rock) | texture 2k | Rob Tuytel |
| [mud_forest](https://polyhaven.com/a/mud_forest) | texture 2k | eye-candy.xyz |
| [namaqualand_boulder_02](https://polyhaven.com/a/namaqualand_boulder_02) | model 2k | Greg Zaal, Rico Cilliers |
| [nettle_plant](https://polyhaven.com/a/nettle_plant) | model 1k | Rico Cilliers, Rob Tuytel |
| [office_notepads](https://polyhaven.com/a/office_notepads) | model 1k | Ulan Cabanilla |
| [old_bed_frame](https://polyhaven.com/a/old_bed_frame) | model 2k | Luca B |
| [old_tyre](https://polyhaven.com/a/old_tyre) | model 1k | MP |
| [old_wood_floor](https://polyhaven.com/a/old_wood_floor) | texture 2k | Guillaume Monsergent |
| [ornate_mirror_01](https://polyhaven.com/a/ornate_mirror_01) | model 2k | James Ray Cock |
| [painted_plaster_wall](https://polyhaven.com/a/painted_plaster_wall) | texture 2k | Amal Kumar |
| [painted_wooden_bench](https://polyhaven.com/a/painted_wooden_bench) | model 2k | Kirill Sannikov |
| [painted_wooden_cabinet](https://polyhaven.com/a/painted_wooden_cabinet) | model 2k | Kirill Sannikov |
| [painted_wooden_cabinet_02](https://polyhaven.com/a/painted_wooden_cabinet_02) | model 2k | Kirill Sannikov |
| [painted_wooden_chair_01](https://polyhaven.com/a/painted_wooden_chair_01) | model 1k | Kuutti Siitonen |
| [painted_wooden_nightstand](https://polyhaven.com/a/painted_wooden_nightstand) | model 1k | Kirill Sannikov |
| [painted_wooden_shelves](https://polyhaven.com/a/painted_wooden_shelves) | model 1k | Kirill Sannikov |
| [painted_wooden_stool](https://polyhaven.com/a/painted_wooden_stool) | model 1k | Kirill Sannikov |
| [painted_wooden_table](https://polyhaven.com/a/painted_wooden_table) | model 1k | Kirill Sannikov |
| [pine_bark](https://polyhaven.com/a/pine_bark) | texture 2k | Dimitrios Savva |
| [pine_roots](https://polyhaven.com/a/pine_roots) | model 2k | Rob Tuytel |
| [plastic_thermos](https://polyhaven.com/a/plastic_thermos) | model 1k | PierreB3D |
| [poly_wool_herringbone](https://polyhaven.com/a/poly_wool_herringbone) | texture 2k | Rico Cilliers, colormass |
| [postcard_set_01](https://polyhaven.com/a/postcard_set_01) | model 1k | James Ray Cock, Jurita Burger |
| [pot_enamel_01](https://polyhaven.com/a/pot_enamel_01) | model 1k | Kuutti Siitonen |
| [potted_plant_02](https://polyhaven.com/a/potted_plant_02) | model 1k | Rico Cilliers |
| [potted_plant_04](https://polyhaven.com/a/potted_plant_04) | model 1k | James Ray Cock |
| [power_box_01](https://polyhaven.com/a/power_box_01) | model 1k | Rico Cilliers, Yann Kervran |
| [pull_chain_light_socket](https://polyhaven.com/a/pull_chain_light_socket) | model 1k | Josh Dean |
| [raw_wooden_floor_01](https://polyhaven.com/a/raw_wooden_floor_01) | texture 2k | Charlotte Baglioni |
| [river_small_rocks](https://polyhaven.com/a/river_small_rocks) | texture 2k | Rico Cilliers, Rob Tuytel |
| [rock_moss_set_01](https://polyhaven.com/a/rock_moss_set_01) | model 2k | Kless Gyzen |
| [rock_moss_set_02](https://polyhaven.com/a/rock_moss_set_02) | model 2k | Kless Gyzen |
| [rocks_ground_01](https://polyhaven.com/a/rocks_ground_01) | texture 2k | Rob Tuytel |
| [root_cluster_01](https://polyhaven.com/a/root_cluster_01) | model 2k | Jenelle van Heerden, Rico Cilliers |
| [root_cluster_02](https://polyhaven.com/a/root_cluster_02) | model 2k | Jenelle van Heerden |
| [rough_linen](https://polyhaven.com/a/rough_linen) | texture 2k | Rico Cilliers, colormass |
| [rough_plaster_broken](https://polyhaven.com/a/rough_plaster_broken) | texture 2k | Rob Tuytel |
| [round_spectacles](https://polyhaven.com/a/round_spectacles) | model 1k | Sean Buckley |
| [rubber_boots](https://polyhaven.com/a/rubber_boots) | model 1k | L |
| [rubber_duck_toy](https://polyhaven.com/a/rubber_duck_toy) | model 1k | Plat251 |
| [russian_food_cans_01](https://polyhaven.com/a/russian_food_cans_01) | model 1k | Kosan Aziz |
| [rusted_spade_01](https://polyhaven.com/a/rusted_spade_01) | model 1k | Blemonade |
| [rustic_stone_wall](https://polyhaven.com/a/rustic_stone_wall) | texture 2k | Dimitrios Savva |
| [shrub_01](https://polyhaven.com/a/shrub_01) | model 1k | Rico Cilliers |
| [shrub_02](https://polyhaven.com/a/shrub_02) | model 1k | Rico Cilliers |
| [shrub_03](https://polyhaven.com/a/shrub_03) | model 1k | Rico Cilliers |
| [shrub_04](https://polyhaven.com/a/shrub_04) | model 1k | Rico Cilliers |
| [shrub_sorrel_01](https://polyhaven.com/a/shrub_sorrel_01) | model 1k | Rico Cilliers |
| [side_table_01](https://polyhaven.com/a/side_table_01) | model 1k | James Ray Cock |
| [side_table_tall_01](https://polyhaven.com/a/side_table_tall_01) | model 1k | James Ray Cock |
| [single_root](https://polyhaven.com/a/single_root) | model 1k | Jenelle van Heerden |
| [snow_02](https://polyhaven.com/a/snow_02) | texture 2k | Rob Tuytel |
| [snow_03](https://polyhaven.com/a/snow_03) | texture 2k | Rob Tuytel |
| [snow_floor](https://polyhaven.com/a/snow_floor) | texture 2k | eye-candy.xyz |
| [sofa_02](https://polyhaven.com/a/sofa_02) | model 1k | Kirill Sannikov |
| [square_tiles_03](https://polyhaven.com/a/square_tiles_03) | texture 2k | Charlotte Baglioni |
| [standing_picture_frame_01](https://polyhaven.com/a/standing_picture_frame_01) | model 1k | James Ray Cock |
| [standing_picture_frame_02](https://polyhaven.com/a/standing_picture_frame_02) | model 1k | James Ray Cock |
| [stationery_supplies](https://polyhaven.com/a/stationery_supplies) | model 1k | Mateusz Sadek |
| [stone_01](https://polyhaven.com/a/stone_01) | model 1k | Dario Barresi, Rico Cilliers |
| [strawberry_chocolate_cake](https://polyhaven.com/a/strawberry_chocolate_cake) | model 1k | Kuutti Siitonen |
| [tea_set_01](https://polyhaven.com/a/tea_set_01) | model 1k | James Ray Cock, Jurita Burger, Rico Cilliers |
| [terry_cloth](https://polyhaven.com/a/terry_cloth) | texture 2k | Rico Cilliers, colormass |
| [throw_pillows_01](https://polyhaven.com/a/throw_pillows_01) | model 1k | Serhii Khromov |
| [tree_stump_01](https://polyhaven.com/a/tree_stump_01) | model 2k | Rob Tuytel |
| [tree_stump_02](https://polyhaven.com/a/tree_stump_02) | model 2k | Rob Tuytel |
| [vintage_crutches_01](https://polyhaven.com/a/vintage_crutches_01) | model 1k | James Ray Cock |
| [vintage_day_bed](https://polyhaven.com/a/vintage_day_bed) | model 2k | Aron Łyczek |
| [vintage_electric_kettle](https://polyhaven.com/a/vintage_electric_kettle) | model 1k | SV Garip |
| [vintage_grandfather_clock_01](https://polyhaven.com/a/vintage_grandfather_clock_01) | model 1k | James Ray Cock, Yann Kervran |
| [vintage_microwave](https://polyhaven.com/a/vintage_microwave) | model 1k | Adam Nekola |
| [vintage_oil_lamp](https://polyhaven.com/a/vintage_oil_lamp) | model 1k | Monsta3D |
| [vintage_suitcase](https://polyhaven.com/a/vintage_suitcase) | model 1k | Maximilian Schuster |
| [vintage_telephone_wall_clock](https://polyhaven.com/a/vintage_telephone_wall_clock) | model 1k | Adrian C |
| [vintage_wooden_drawer_01](https://polyhaven.com/a/vintage_wooden_drawer_01) | model 1k | James Ray Cock |
| [wall_clock](https://polyhaven.com/a/wall_clock) | model 1k | PierreB3D |
| [weathered_brown_planks](https://polyhaven.com/a/weathered_brown_planks) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [weathered_planks](https://polyhaven.com/a/weathered_planks) | texture 2k | Dario Barresi, Dimitrios Savva |
| [weed_plant_02](https://polyhaven.com/a/weed_plant_02) | model 1k | Rico Cilliers, Rob Tuytel |
| [wheelchair_01](https://polyhaven.com/a/wheelchair_01) | model 2k | Garreth Dean |
| [white_rough_plaster](https://polyhaven.com/a/white_rough_plaster) | texture 2k | Rob Tuytel |
| [wicker_basket_01](https://polyhaven.com/a/wicker_basket_01) | model 1k | Kuutti Siitonen |
| [wicker_basket_02](https://polyhaven.com/a/wicker_basket_02) | model 1k | Kuutti Siitonen |
| [wine_bottles_01](https://polyhaven.com/a/wine_bottles_01) | model 1k | Jurita Burger, Rico Cilliers |
| [wood_floor_worn](https://polyhaven.com/a/wood_floor_worn) | texture 2k | Dimitrios Savva |
| [wood_planks](https://polyhaven.com/a/wood_planks) | texture 2k | Amal Kumar |
| [wood_planks_grey](https://polyhaven.com/a/wood_planks_grey) | texture 2k | Rob Tuytel |
| [wood_table_worn](https://polyhaven.com/a/wood_table_worn) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [wooden_axe](https://polyhaven.com/a/wooden_axe) | model 1k | Ulan Cabanilla |
| [wooden_bookshelf_worn](https://polyhaven.com/a/wooden_bookshelf_worn) | model 2k | Ulan Cabanilla |
| [wooden_bowl_01](https://polyhaven.com/a/wooden_bowl_01) | model 1k | Oliver Harries |
| [wooden_bowl_02](https://polyhaven.com/a/wooden_bowl_02) | model 1k | Kuutti Siitonen |
| [wooden_broom](https://polyhaven.com/a/wooden_broom) | model 1k | Balen |
| [wooden_bucket_01](https://polyhaven.com/a/wooden_bucket_01) | model 1k | James Ray Cock |
| [wooden_bucket_02](https://polyhaven.com/a/wooden_bucket_02) | model 1k | James Ray Cock |
| [wooden_candlestick](https://polyhaven.com/a/wooden_candlestick) | model 1k | Josh Dean |
| [wooden_crate_01](https://polyhaven.com/a/wooden_crate_01) | model 1k | James Ray Cock |
| [wooden_cutting_board](https://polyhaven.com/a/wooden_cutting_board) | model 1k | Kuutti Siitonen |
| [wooden_display_shelves_01](https://polyhaven.com/a/wooden_display_shelves_01) | model 1k | James Ray Cock |
| [wooden_ladder](https://polyhaven.com/a/wooden_ladder) | model 1k | Miroslav Turura |
| [wooden_lantern_01](https://polyhaven.com/a/wooden_lantern_01) | model 1k | James Ray Cock |
| [wooden_spoon](https://polyhaven.com/a/wooden_spoon) | model 1k | Ronnie Barter |
| [wooden_stool_01](https://polyhaven.com/a/wooden_stool_01) | model 1k | Kuutti Siitonen |
| [wooden_table_02](https://polyhaven.com/a/wooden_table_02) | model 2k | Serhii Khromov |
| [wool_boucle](https://polyhaven.com/a/wool_boucle) | texture 2k | Rico Cilliers, colormass |
| [worn_metal_rack](https://polyhaven.com/a/worn_metal_rack) | model 2k | Luca B |
| [worn_tile_floor](https://polyhaven.com/a/worn_tile_floor) | texture 2k | Dimitrios Savva |
| [yellow_onion](https://polyhaven.com/a/yellow_onion) | model 1k | Kuutti Siitonen |
