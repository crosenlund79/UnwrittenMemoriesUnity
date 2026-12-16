# Asset register

Everything here is free to use commercially in Unity. Nothing was purchased.

| Source | What | Licence | Notes |
|---|---|---|---|
| [Poly Haven](https://polyhaven.com) | Models, surfaces, sky (full list below) | CC0 1.0 | No attribution required. Credited anyway. |
| Made for this project | Everything in `Assets/Art/Kit`, `Assets/Art/Models/Conifers`, `Assets/Art/Meshes`, custom textures | Project-owned | Built by `Tools/blender` and `Tools/*.py`. The conifers are rebuilt from Poly Haven's `fir_tree_01` and fir saplings. The mirror figure uses the head of `marble_bust_01`. |
| HorrorHospital (Godot) | `Assets/Audio/Legacy`, and `Derived` clips cut from it | Project-owned | See the open question below. Per-file source in `audio_catalogue.csv`. |
| ElevenLabs | `Assets/Audio/Generated` | Commercial use granted to output made on a paid plan | Made on the project's existing account. No extra credits were bought. AI-generated: declare it on the Steam content survey. |
| HorrorHospital (Godot), U001 | `Assets/Art/Models/Mannequins` (male, female, child mannequins, cane) | Project-owned | Modelled procedurally in Blender for the Godot project. Converted from glb to FBX by `Tools/blender/convert_mannequins.py` (hierarchy kept, decimated). |
| ElevenLabs, U001 | `Assets/Audio/Generated/U001` (183 takes) | As ElevenLabs above | Prompts, voices and credits per file in `Docs/audio_u001_manifest.csv`. Claire's voice `zwXJekcXXhKWo2NhxDc5`; the clown is the premade voice "Callum". |
| Made for this project, U001 | Spiders, the burn blanket, the dust, the mattress, all generated at run time in code | Project-owned | `Assets/Scripts/Horror`. |
| [Steam Audio 4.8.1](https://github.com/ValveSoftware/steam-audio) | `Assets/Plugins/SteamAudio` | Apache 2.0 | Unmodified. |
| EB Garamond | Font | SIL OFL 1.1 | Licence text beside the font. |
| Special Elite, Astigmatic | Font | Apache 2.0 | |

**Open question.** The old repository says the provenance of the recordings in its `assets/audio/_inbox` is held by the project owner. That includes the ward music and much of the ambience. Confirm those sources before a commercial release.

## Poly Haven

| Asset | Kind | Author |
|---|---|---|
| [ArmChair_01](https://polyhaven.com/a/ArmChair_01) | model 2k | Kirill Sannikov |
| [ClassicNightstand_01](https://polyhaven.com/a/ClassicNightstand_01) | model 1k | Kirill Sannikov |
| [GothicBed_01](https://polyhaven.com/a/GothicBed_01) | model 2k | Kirill Sannikov |
| [Rockingchair_01](https://polyhaven.com/a/Rockingchair_01) | model 1k | Jorge Camacho |
| [SchoolChair_01](https://polyhaven.com/a/SchoolChair_01) | model 1k | Ethan Place |
| [Television_01](https://polyhaven.com/a/Television_01) | model 1k | Gabriel Radić |
| [WoodenChair_01](https://polyhaven.com/a/WoodenChair_01) | model 1k | Jake Mobley |
| [alarm_clock_01](https://polyhaven.com/a/alarm_clock_01) | model 1k | James Ray Cock, Yann Kervran |
| [bark_debris_01](https://polyhaven.com/a/bark_debris_01) | model 1k | Greg Zaal, Jenelle van Heerden |
| [barrel_stove](https://polyhaven.com/a/barrel_stove) | model 2k | MP |
| [beige_wall_001](https://polyhaven.com/a/beige_wall_001) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [bleach_bottle](https://polyhaven.com/a/bleach_bottle) | model 1k | James Ray Cock |
| [blue_plaster_weathered](https://polyhaven.com/a/blue_plaster_weathered) | texture 2k | Amal Kumar |
| [book_encyclopedia_set_01](https://polyhaven.com/a/book_encyclopedia_set_01) | model 1k | John Malcolm |
| [boulder_01](https://polyhaven.com/a/boulder_01) | model 2k | Rico Cilliers |
| [brass_candleholders](https://polyhaven.com/a/brass_candleholders) | model 1k | Tina |
| [brass_pan_01](https://polyhaven.com/a/brass_pan_01) | model 1k | Rico Cilliers |
| [brown_leather](https://polyhaven.com/a/brown_leather) | texture 2k | Rob Tuytel |
| [brown_mud_leaves_01](https://polyhaven.com/a/brown_mud_leaves_01) | texture 2k | Rob Tuytel |
| [caged_hanging_light](https://polyhaven.com/a/caged_hanging_light) | model 1k | Ulan Cabanilla |
| [cardboard_box_01](https://polyhaven.com/a/cardboard_box_01) | model 1k | Rahul Chaudhary |
| [ceramic_vase_01](https://polyhaven.com/a/ceramic_vase_01) | model 1k | James Ray Cock |
| [cigarette_pack](https://polyhaven.com/a/cigarette_pack) | model 1k | Ulrich Büch |
| [cleaner_tin_01](https://polyhaven.com/a/cleaner_tin_01) | model 1k | Tom Phillips |
| [clipboard](https://polyhaven.com/a/clipboard) | model 1k | ProgrammerOnCoffee |
| [concrete_floor_worn_001](https://polyhaven.com/a/concrete_floor_worn_001) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [cotton_jersey](https://polyhaven.com/a/cotton_jersey) | texture 2k | Rico Cilliers, colormass |
| [damaged_plaster](https://polyhaven.com/a/damaged_plaster) | texture 2k | Amal Kumar |
| [dark_wood](https://polyhaven.com/a/dark_wood) | texture 2k | Dario Barresi, Dimitrios Savva, Rico Cilliers |
| [dark_wooden_planks](https://polyhaven.com/a/dark_wooden_planks) | texture 2k | Amal Kumar |
| [dead_tree_trunk](https://polyhaven.com/a/dead_tree_trunk) | model 2k | Rob Tuytel |
| [dead_tree_trunk_02](https://polyhaven.com/a/dead_tree_trunk_02) | model 2k | Jenelle van Heerden, Rico Cilliers |
| [decrepit_wallpaper](https://polyhaven.com/a/decrepit_wallpaper) | texture 2k | Rob Tuytel |
| [desk_lamp_arm_01](https://polyhaven.com/a/desk_lamp_arm_01) | model 1k | Kuutti Siitonen, Yann Kervran |
| [dirty_carpet](https://polyhaven.com/a/dirty_carpet) | texture 2k | Rohit Seervi |
| [dirty_concrete](https://polyhaven.com/a/dirty_concrete) | texture 2k | Rob Tuytel |
| [distressed_painted_planks](https://polyhaven.com/a/distressed_painted_planks) | texture 2k | Rob Tuytel |
| [drawer_cabinet](https://polyhaven.com/a/drawer_cabinet) | model 2k | Ulan Cabanilla |
| [dry_branches_medium_01](https://polyhaven.com/a/dry_branches_medium_01) | model 1k | Rico Cilliers |
| [dustpan](https://polyhaven.com/a/dustpan) | model 1k | Balen |
| [electric_stove](https://polyhaven.com/a/electric_stove) | model 2k | Kuutti Siitonen |
| [fabric_pattern_05](https://polyhaven.com/a/fabric_pattern_05) | texture 2k | Rob Tuytel |
| [fern_02](https://polyhaven.com/a/fern_02) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_sapling](https://polyhaven.com/a/fir_sapling) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_sapling_medium](https://polyhaven.com/a/fir_sapling_medium) | model 1k | Rico Cilliers, Rob Tuytel |
| [fir_tree_01](https://polyhaven.com/a/fir_tree_01) | model 2k | Rico Cilliers, Rob Tuytel |
| [fire_alarm](https://polyhaven.com/a/fire_alarm) | model 1k | Slinc |
| [floor_tiles_02](https://polyhaven.com/a/floor_tiles_02) | texture 2k | Rob Tuytel |
| [floor_tiles_06](https://polyhaven.com/a/floor_tiles_06) | texture 2k | Rob Tuytel |
| [floral_jacquard](https://polyhaven.com/a/floral_jacquard) | texture 2k | Rico Cilliers, colormass |
| [forest_leaves_03](https://polyhaven.com/a/forest_leaves_03) | texture 2k | Dimitrios Savva, Rob Tuytel |
| [forrest_ground_01](https://polyhaven.com/a/forrest_ground_01) | texture 2k | Rob Tuytel |
| [grass_medium_01](https://polyhaven.com/a/grass_medium_01) | model 1k | Rico Cilliers, Rob Tuytel |
| [grass_medium_02](https://polyhaven.com/a/grass_medium_02) | model 1k | Rico Cilliers |
| [green_metal_rust](https://polyhaven.com/a/green_metal_rust) | texture 2k | Rob Tuytel |
| [grey_plaster](https://polyhaven.com/a/grey_plaster) | texture 2k | Rob Tuytel |
| [grey_plaster_02](https://polyhaven.com/a/grey_plaster_02) | texture 2k | Rob Tuytel |
| [grey_roof_01](https://polyhaven.com/a/grey_roof_01) | texture 2k | Rob Tuytel |
| [grey_tiles](https://polyhaven.com/a/grey_tiles) | texture 2k | Amal Kumar |
| [hanging_picture_frame_01](https://polyhaven.com/a/hanging_picture_frame_01) | model 1k | James Ray Cock |
| [hanging_picture_frame_02](https://polyhaven.com/a/hanging_picture_frame_02) | model 1k | James Ray Cock |
| [hessian_230](https://polyhaven.com/a/hessian_230) | texture 2k | Rico Cilliers, colormass |
| [industrial_storage_cart](https://polyhaven.com/a/industrial_storage_cart) | model 2k | Jule Bielitz |
| [industrial_wall_lamp](https://polyhaven.com/a/industrial_wall_lamp) | model 1k | Kuutti Siitonen |
| [interior_tiles](https://polyhaven.com/a/interior_tiles) | texture 2k | Charlotte Baglioni |
| [jug_01](https://polyhaven.com/a/jug_01) | model 1k | Kuutti Siitonen |
| [kloppenheim_02_puresky](https://polyhaven.com/a/kloppenheim_02_puresky) | hdri 4k | Greg Zaal, Jarod Guest |
| [knitted_fleece](https://polyhaven.com/a/knitted_fleece) | texture 2k | Rico Cilliers, colormass |
| [korean_fire_extinguisher_01](https://polyhaven.com/a/korean_fire_extinguisher_01) | model 1k | UM JOORIN |
| [leather_white](https://polyhaven.com/a/leather_white) | texture 2k | Rob Tuytel |
| [linoleum_brown](https://polyhaven.com/a/linoleum_brown) | texture 2k | Rob Tuytel |
| [long_white_tiles](https://polyhaven.com/a/long_white_tiles) | texture 2k | Jenelle van Heerden, Sergej Majboroda |
| [mantel_clock_01](https://polyhaven.com/a/mantel_clock_01) | model 1k | Rico Cilliers, Yann Kervran |
| [marble_bust_01](https://polyhaven.com/a/marble_bust_01) | model 2k | Rico Cilliers |
| [medical_box](https://polyhaven.com/a/medical_box) | model 1k | Ulan Cabanilla |
| [metal_jug](https://polyhaven.com/a/metal_jug) | model 1k | Anzor Lezhava |
| [metal_office_desk](https://polyhaven.com/a/metal_office_desk) | model 2k | Ulan Cabanilla |
| [metal_stool_02](https://polyhaven.com/a/metal_stool_02) | model 1k | Ulan Cabanilla |
| [metal_trash_can](https://polyhaven.com/a/metal_trash_can) | model 1k | GurJas Studios |
| [modular_electric_cables](https://polyhaven.com/a/modular_electric_cables) | model 1k | Kuutti Siitonen |
| [modular_pipes](https://polyhaven.com/a/modular_pipes) | model 2k | Kuutti Siitonen |
| [modular_wooden_pier](https://polyhaven.com/a/modular_wooden_pier) | model 2k | Rico Cilliers |
| [moss_01](https://polyhaven.com/a/moss_01) | model 1k | Rob Tuytel |
| [moss_wood](https://polyhaven.com/a/moss_wood) | texture 2k | Rob Tuytel |
| [mossy_rock](https://polyhaven.com/a/mossy_rock) | texture 2k | Rob Tuytel |
| [mounted_fluorescent_lights](https://polyhaven.com/a/mounted_fluorescent_lights) | model 2k | Ulan Cabanilla |
| [mud_forest](https://polyhaven.com/a/mud_forest) | texture 2k | eye-candy.xyz |
| [namaqualand_boulder_02](https://polyhaven.com/a/namaqualand_boulder_02) | model 2k | Greg Zaal, Rico Cilliers |
| [nettle_plant](https://polyhaven.com/a/nettle_plant) | model 1k | Rico Cilliers, Rob Tuytel |
| [office_notepads](https://polyhaven.com/a/office_notepads) | model 1k | Ulan Cabanilla |
| [old_bed_frame](https://polyhaven.com/a/old_bed_frame) | model 2k | Luca B |
| [old_wood_floor](https://polyhaven.com/a/old_wood_floor) | texture 2k | Guillaume Monsergent |
| [ornate_mirror_01](https://polyhaven.com/a/ornate_mirror_01) | model 2k | James Ray Cock |
| [painted_plaster_wall](https://polyhaven.com/a/painted_plaster_wall) | texture 2k | Amal Kumar |
| [painted_wooden_bench](https://polyhaven.com/a/painted_wooden_bench) | model 2k | Kirill Sannikov |
| [painted_wooden_cabinet](https://polyhaven.com/a/painted_wooden_cabinet) | model 2k | Kirill Sannikov |
| [painted_wooden_cabinet_02](https://polyhaven.com/a/painted_wooden_cabinet_02) | model 2k | Kirill Sannikov |
| [painted_wooden_chair_01](https://polyhaven.com/a/painted_wooden_chair_01) | model 1k | Kuutti Siitonen |
| [painted_wooden_nightstand](https://polyhaven.com/a/painted_wooden_nightstand) | model 1k | Kirill Sannikov |
| [painted_wooden_shelves](https://polyhaven.com/a/painted_wooden_shelves) | model 1k | Kirill Sannikov |
| [painted_wooden_table](https://polyhaven.com/a/painted_wooden_table) | model 1k | Kirill Sannikov |
| [peeling_painted_wall](https://polyhaven.com/a/peeling_painted_wall) | texture 2k | Dimitrios Savva |
| [pine_bark](https://polyhaven.com/a/pine_bark) | texture 2k | Dimitrios Savva |
| [pine_roots](https://polyhaven.com/a/pine_roots) | model 2k | Rob Tuytel |
| [plastered_wall_03](https://polyhaven.com/a/plastered_wall_03) | texture 2k | Rob Tuytel |
| [plunger](https://polyhaven.com/a/plunger) | model 1k | James Ray Cock |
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
| [roof_07](https://polyhaven.com/a/roof_07) | texture 2k | Rob Tuytel |
| [root_cluster_01](https://polyhaven.com/a/root_cluster_01) | model 2k | Jenelle van Heerden, Rico Cilliers |
| [root_cluster_02](https://polyhaven.com/a/root_cluster_02) | model 2k | Jenelle van Heerden |
| [rough_linen](https://polyhaven.com/a/rough_linen) | texture 2k | Rico Cilliers, colormass |
| [rough_pine_door](https://polyhaven.com/a/rough_pine_door) | texture 2k | Dimitrios Savva |
| [rough_plaster_broken](https://polyhaven.com/a/rough_plaster_broken) | texture 2k | Rob Tuytel |
| [round_spectacles](https://polyhaven.com/a/round_spectacles) | model 1k | Sean Buckley |
| [round_wooden_table_01](https://polyhaven.com/a/round_wooden_table_01) | model 1k | Ulan Cabanilla |
| [rubber_boots](https://polyhaven.com/a/rubber_boots) | model 1k | L |
| [rustic_stone_wall](https://polyhaven.com/a/rustic_stone_wall) | texture 2k | Dimitrios Savva |
| [rusty_metal_02](https://polyhaven.com/a/rusty_metal_02) | texture 2k | Rob Tuytel |
| [rusty_metal_04](https://polyhaven.com/a/rusty_metal_04) | texture 2k | Amal Kumar |
| [shrub_01](https://polyhaven.com/a/shrub_01) | model 1k | Rico Cilliers |
| [shrub_02](https://polyhaven.com/a/shrub_02) | model 1k | Rico Cilliers |
| [shrub_03](https://polyhaven.com/a/shrub_03) | model 1k | Rico Cilliers |
| [shrub_04](https://polyhaven.com/a/shrub_04) | model 1k | Rico Cilliers |
| [shrub_sorrel_01](https://polyhaven.com/a/shrub_sorrel_01) | model 1k | Rico Cilliers |
| [side_table_01](https://polyhaven.com/a/side_table_01) | model 1k | James Ray Cock |
| [side_table_tall_01](https://polyhaven.com/a/side_table_tall_01) | model 1k | James Ray Cock |
| [single_root](https://polyhaven.com/a/single_root) | model 1k | Jenelle van Heerden |
| [square_tiles_03](https://polyhaven.com/a/square_tiles_03) | texture 2k | Charlotte Baglioni |
| [standing_picture_frame_01](https://polyhaven.com/a/standing_picture_frame_01) | model 1k | James Ray Cock |
| [stationery_supplies](https://polyhaven.com/a/stationery_supplies) | model 1k | Mateusz Sadek |
| [steel_frame_shelves_01](https://polyhaven.com/a/steel_frame_shelves_01) | model 1k | James Ray Cock |
| [stone_01](https://polyhaven.com/a/stone_01) | model 1k | Dario Barresi, Rico Cilliers |
| [tea_set_01](https://polyhaven.com/a/tea_set_01) | model 1k | James Ray Cock, Jurita Burger, Rico Cilliers |
| [terrazzo_tiles](https://polyhaven.com/a/terrazzo_tiles) | texture 2k | Amal Kumar |
| [terry_cloth](https://polyhaven.com/a/terry_cloth) | texture 2k | Rico Cilliers, colormass |
| [throw_pillows_01](https://polyhaven.com/a/throw_pillows_01) | model 1k | Serhii Khromov |
| [tool_cart](https://polyhaven.com/a/tool_cart) | model 1k | Savva Zakharov |
| [tree_small_02](https://polyhaven.com/a/tree_small_02) | model 1k | Rico Cilliers |
| [tree_stump_01](https://polyhaven.com/a/tree_stump_01) | model 2k | Rob Tuytel |
| [tree_stump_02](https://polyhaven.com/a/tree_stump_02) | model 2k | Rob Tuytel |
| [utility_box_01](https://polyhaven.com/a/utility_box_01) | model 1k | James Ray Cock |
| [vintage_cabinet_01](https://polyhaven.com/a/vintage_cabinet_01) | model 2k | Rico Cilliers |
| [vintage_crutches_01](https://polyhaven.com/a/vintage_crutches_01) | model 1k | James Ray Cock |
| [vintage_day_bed](https://polyhaven.com/a/vintage_day_bed) | model 2k | Aron Łyczek |
| [vintage_electric_kettle](https://polyhaven.com/a/vintage_electric_kettle) | model 1k | SV Garip |
| [vintage_microscope](https://polyhaven.com/a/vintage_microscope) | model 1k | Luis José Fernández Rodríguez |
| [vintage_oil_lamp](https://polyhaven.com/a/vintage_oil_lamp) | model 1k | Monsta3D |
| [vintage_suitcase](https://polyhaven.com/a/vintage_suitcase) | model 1k | Maximilian Schuster |
| [vintage_telephone_wall_clock](https://polyhaven.com/a/vintage_telephone_wall_clock) | model 1k | Adrian C |
| [wall_clock](https://polyhaven.com/a/wall_clock) | model 1k | PierreB3D |
| [weathered_brown_planks](https://polyhaven.com/a/weathered_brown_planks) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [weathered_planks](https://polyhaven.com/a/weathered_planks) | texture 2k | Dario Barresi, Dimitrios Savva |
| [weed_plant_02](https://polyhaven.com/a/weed_plant_02) | model 1k | Rico Cilliers, Rob Tuytel |
| [wheelchair_01](https://polyhaven.com/a/wheelchair_01) | model 2k | Garreth Dean |
| [white_plaster_rough_02](https://polyhaven.com/a/white_plaster_rough_02) | texture 2k | Rob Tuytel |
| [white_rough_plaster](https://polyhaven.com/a/white_rough_plaster) | texture 2k | Rob Tuytel |
| [wicker_basket_01](https://polyhaven.com/a/wicker_basket_01) | model 1k | Kuutti Siitonen |
| [wicker_basket_02](https://polyhaven.com/a/wicker_basket_02) | model 1k | Kuutti Siitonen |
| [wine_bottles_01](https://polyhaven.com/a/wine_bottles_01) | model 1k | Jurita Burger, Rico Cilliers |
| [wood_floor_worn](https://polyhaven.com/a/wood_floor_worn) | texture 2k | Dimitrios Savva |
| [wood_peeling_paint_weathered](https://polyhaven.com/a/wood_peeling_paint_weathered) | texture 2k | Dimitrios Savva, Rob Tuytel |
| [wood_planks](https://polyhaven.com/a/wood_planks) | texture 2k | Amal Kumar |
| [wood_planks_grey](https://polyhaven.com/a/wood_planks_grey) | texture 2k | Rob Tuytel |
| [wood_table_worn](https://polyhaven.com/a/wood_table_worn) | texture 2k | Dimitrios Savva, Rico Cilliers |
| [wood_trunk_wall](https://polyhaven.com/a/wood_trunk_wall) | texture 2k | Amal Kumar |
| [wooden_axe](https://polyhaven.com/a/wooden_axe) | model 1k | Ulan Cabanilla |
| [wooden_bookshelf_worn](https://polyhaven.com/a/wooden_bookshelf_worn) | model 2k | Ulan Cabanilla |
| [wooden_bowl_01](https://polyhaven.com/a/wooden_bowl_01) | model 1k | Oliver Harries |
| [wooden_broom](https://polyhaven.com/a/wooden_broom) | model 1k | Balen |
| [wooden_bucket_01](https://polyhaven.com/a/wooden_bucket_01) | model 1k | James Ray Cock |
| [wooden_bucket_02](https://polyhaven.com/a/wooden_bucket_02) | model 1k | James Ray Cock |
| [wooden_crate_01](https://polyhaven.com/a/wooden_crate_01) | model 1k | James Ray Cock |
| [wooden_cutting_board](https://polyhaven.com/a/wooden_cutting_board) | model 1k | Kuutti Siitonen |
| [wooden_display_shelves_01](https://polyhaven.com/a/wooden_display_shelves_01) | model 1k | James Ray Cock |
| [wooden_lantern_01](https://polyhaven.com/a/wooden_lantern_01) | model 1k | James Ray Cock |
| [wooden_spoon](https://polyhaven.com/a/wooden_spoon) | model 1k | Ronnie Barter |
| [wooden_table_02](https://polyhaven.com/a/wooden_table_02) | model 2k | Serhii Khromov |
| [wool_boucle](https://polyhaven.com/a/wool_boucle) | texture 2k | Rico Cilliers, colormass |
| [worn_metal_rack](https://polyhaven.com/a/worn_metal_rack) | model 2k | Luca B |
| [worn_plaster_wall](https://polyhaven.com/a/worn_plaster_wall) | texture 2k | Dimitrios Savva |
| [worn_tile_floor](https://polyhaven.com/a/worn_tile_floor) | texture 2k | Dimitrios Savva |
