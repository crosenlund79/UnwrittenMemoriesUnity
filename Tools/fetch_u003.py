"""The U003 additions from Poly Haven (CC0): snow, the family's furniture, the garage and the tool shed.
usage: python fetch_u003.py <dest>, then convert_props.py (Blender) and pack_textures.py as before."""
import sys, os, concurrent.futures as cf
import fetch_polyhaven as ph
ph.MODELS = {'1k': """vintage_microwave sofa_02 vintage_grandfather_clock_01 chess_set carved_wooden_elephant rubber_duck_toy food_apple_01 wooden_stool_01 old_tyre
 adjustable_wrench cross_pein_hammer handsaw_wood hand_plane_no4 bench_vice_01 metal_toolbox metal_jerrycan_green wooden_ladder rusted_spade_01 lightbulb_01 plastic_thermos
 dining_chair_02 decorative_book_set_01 wooden_bowl_02 garden_gnome hanging_industrial_lamp fancy_picture_frame_01 football carved_wooden_plate""".split()}
ph.TEXTURES = 'snow_02 snow_03 snow_floor asphalt_snow'.split(); ph.HDRIS = []
d = sys.argv[1]; os.makedirs(d, exist_ok=True); js = ph.jobs(d); print(len(js), 'files', sum(j[2] for j in js) >> 20, 'MB')
with cf.ThreadPoolExecutor(10) as ex: list(ex.map(lambda j: ph.fetch(*j), js))
