"""glTF/GLB -> FBX in Unity axes, object names kept, very dense scans decimated.
usage: blender -b -P convert_props.py -- <out dir> <file> [<file> ...]"""
import bpy, sys, os
a = sys.argv[sys.argv.index('--')+1:]; out = a[0]; os.makedirs(out, exist_ok=True)
BUDGET = {'root_cluster_01': 14000, 'root_cluster_02': 10000, 'pine_roots': 5000, 'single_root': 4000, 'bark_debris_01': 6000, 'boulder_01': 9000,
          'namaqualand_boulder_02': 9000, 'dead_tree_trunk': 8000, 'dead_tree_trunk_02': 9000, 'shrub_01': 9000, 'shrub_04': 9000, 'stone_01': 1200,
          'nettle_plant': 1600, 'tree_stump_01': 8000, 'tree_stump_02': 9000, 'grass_medium_01': 1500, 'book_encyclopedia_set_01': 9000}
for f in a[1:]:
    n = os.path.splitext(os.path.basename(f))[0]
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=f)
    ms = [o for o in bpy.data.objects if o.type == 'MESH']; tot = 0
    for o in ms:
        bpy.context.view_layer.objects.active = o
        for x in bpy.data.objects: x.select_set(x == o)
        t = sum(len(p.vertices)-2 for p in o.data.polygons); b = BUDGET.get(n, 30000)
        if t > b:
            if o.data.users > 1: o.data = o.data.copy()
            m = o.modifiers.new('d', 'DECIMATE'); m.ratio = b/t; bpy.ops.object.modifier_apply(modifier='d')
        tot += sum(len(p.vertices)-2 for p in o.data.polygons)
    for x in bpy.data.objects: x.select_set(True)
    bpy.ops.export_scene.fbx(filepath=f'{out}/{n}.fbx', use_selection=True, object_types={'MESH', 'EMPTY', 'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, axis_forward='-Z', axis_up='Y', add_leaf_bones=False, bake_anim=False)
    print('CONV', n, len(ms), tot)
