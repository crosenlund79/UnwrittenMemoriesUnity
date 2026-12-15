"""Downloads the CC0 Poly Haven sources used by Unwritten Memories into a folder outside the project.
usage: python fetch_polyhaven.py <dest>     (idempotent; nothing here needs an account)"""
import sys, os, json, urllib.request, concurrent.futures as cf

UA = {'User-Agent': 'asset-fetch'}
MODELS = {
 '2k': """fir_tree_01 pine_roots root_cluster_01 root_cluster_02 tree_stump_01 tree_stump_02 dead_tree_trunk dead_tree_trunk_02
  rock_moss_set_01 rock_moss_set_02 boulder_01 namaqualand_boulder_02 modular_wooden_pier
  vintage_day_bed old_bed_frame wooden_bookshelf_worn ArmChair_01 barrel_stove electric_stove wooden_table_02
  painted_wooden_cabinet_02 vintage_cabinet_01 drawer_cabinet wheelchair_01 painted_wooden_cabinet metal_office_desk industrial_storage_cart
  worn_metal_rack GothicBed_01 ornate_mirror_01 mounted_fluorescent_lights modular_pipes painted_wooden_bench""".split(),
 '1k': """fir_sapling fir_sapling_medium tree_small_02 fern_02 grass_medium_01 grass_medium_02 moss_01 nettle_plant shrub_01 shrub_02 shrub_03 shrub_04
  shrub_sorrel_01 single_root dry_branches_medium_01 bark_debris_01 stone_01 wooden_axe wooden_lantern_01 weed_plant_02
  book_encyclopedia_set_01 decorative_book_set_01 vintage_electric_kettle pot_enamel_01 brass_pan_01 tea_set_01 jug_01 wooden_bowl_01
  wine_bottles_01 desk_lamp_arm_01 vintage_oil_lamp Television_01 mantel_clock_01 alarm_clock_01 round_spectacles cigarette_pack
  vintage_suitcase throw_pillows_01 painted_wooden_chair_01 painted_wooden_table painted_wooden_shelves wooden_bucket_01 wicker_basket_01
  rubber_boots standing_picture_frame_01 hanging_picture_frame_01 hanging_picture_frame_02 postcard_set_01 office_notepads stationery_supplies
  round_wooden_table_01 side_table_01 side_table_tall_01 Rockingchair_01 potted_plant_04 potted_plant_02 ceramic_vase_01
  vintage_crutches_01 modular_electric_cables medical_box metal_stool_02 painted_wooden_nightstand metal_trash_can wall_clock
  fire_alarm power_box_01 utility_box_01 caged_hanging_light industrial_wall_lamp vintage_microscope plunger wooden_bucket_02 clipboard metal_jug
  cardboard_box_01 steel_frame_shelves_01 SchoolChair_01 bleach_bottle wooden_broom dustpan tool_cart pull_chain_light_socket
  ClassicNightstand_01 korean_fire_extinguisher_01 wooden_crate_01 brass_candleholders vintage_telephone_wall_clock
  wooden_display_shelves_01 wicker_basket_02 cleaner_tin_01 wooden_spoon wooden_cutting_board WoodenChair_01""".split()}
TEXTURES = """forrest_ground_01 brown_mud_leaves_01 forest_leaves_03 mud_forest rocks_ground_01 river_small_rocks mossy_rock pine_bark
 wood_trunk_wall weathered_brown_planks weathered_planks old_wood_floor wood_floor_worn raw_wooden_floor_01 wood_planks dark_wooden_planks roof_07
 grey_roof_01 moss_wood rustic_stone_wall wood_table_worn dark_wood rough_pine_door wood_planks_grey
 rough_linen poly_wool_herringbone floral_jacquard fabric_pattern_05 knitted_fleece terry_cloth dirty_carpet hessian_230 wool_boucle cotton_jersey brown_leather leather_white
 painted_plaster_wall peeling_painted_wall worn_plaster_wall rough_plaster_broken damaged_plaster white_rough_plaster plastered_wall_03 grey_plaster grey_plaster_02 beige_wall_001
 blue_plaster_weathered decrepit_wallpaper linoleum_brown worn_tile_floor floor_tiles_06 floor_tiles_02 grey_tiles long_white_tiles square_tiles_03 terrazzo_tiles interior_tiles
 green_metal_rust rusty_metal_02 rusty_metal_04 concrete_floor_worn_001 dirty_concrete wood_peeling_paint_weathered distressed_painted_planks white_plaster_rough_02""".split()
HDRIS = ['kloppenheim_02_puresky']

def get(url, path=None):
    d = urllib.request.urlopen(urllib.request.Request(url, headers=UA), timeout=120)
    if path is None: return d.read()
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path + '.part', 'wb') as f:
        while (b := d.read(1 << 20)): f.write(b)
    os.replace(path + '.part', path)

def fetch(url, path, size):
    if os.path.exists(path) and os.path.getsize(path) == size: return
    for i in range(4):
        try: return get(url, path)
        except Exception as e: err = e
    print('FAILED', url, err)

def jobs(dest):
    meta = {}
    def info(n): return n, json.loads(get(f'https://api.polyhaven.com/files/{n}')), json.loads(get(f'https://api.polyhaven.com/info/{n}'))
    want = [(n, r, 'model') for r, l in MODELS.items() for n in l] + [(n, '2k', 'texture') for n in TEXTURES] + [(n, '4k', 'hdri') for n in HDRIS]
    with cf.ThreadPoolExecutor(8) as ex:
        got = {n: (f, i) for n, f, i in ex.map(info, [w[0] for w in want])}
    out = []
    for n, r, kind in want:
        f, i = got[n]
        if kind == 'model' and 'gltf' not in f: print('no gltf:', n, list(f)); continue
        meta[n] = dict(kind=kind, res=r, authors=sorted(i.get('authors', {})), url=f'https://polyhaven.com/a/{n}', licence='CC0-1.0')
        if kind == 'model':
            g = f['gltf'][r]['gltf']
            out.append((g['url'], f'{dest}/models/{n}/{n}.gltf', g['size']))
            for k, x in g.get('include', {}).items(): out.append((x['url'], f'{dest}/models/{n}/{k}', x['size']))
            for k in f:                       # the glTF build drops opacity maps
                if 'lpha' in k and r in f[k] and 'jpg' in f[k][r]: x = f[k][r]['jpg']; out.append((x['url'], f"{dest}/models/{n}/textures/{x['url'].split('/')[-1]}", x['size']))
        elif kind == 'texture':
            for m in ('Diffuse', 'nor_gl', 'arm'):
                if m in f: x = f[m][r]['jpg']; out.append((x['url'], f'{dest}/textures/{n}/{n}_{m}.jpg', x['size']))
                else: print('no', m, 'for', n)
        else:
            x = f['hdri'][r]['hdr']; out.append((x['url'], f'{dest}/hdris/{n}.hdr', x['size']))
    json.dump(meta, open(f'{dest}/provenance.json', 'w'), indent=1)
    return out

if __name__ == '__main__':
    dest = sys.argv[1]; os.makedirs(dest, exist_ok=True)
    js = jobs(dest); print(len(js), 'files', sum(j[2] for j in js) >> 20, 'MB')
    with cf.ThreadPoolExecutor(10) as ex: list(ex.map(lambda j: fetch(*j), js))
    print('done')
