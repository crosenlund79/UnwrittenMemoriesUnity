"""Godot HorrorHospital mannequins and cane (glb, one rigid mesh per joint) -> FBX for Unity, hierarchy and pivots kept.
usage: blender -b -P convert_mannequins.py -- <out dir> <file.glb> [...]   joints stay separate objects so they can be posed and ragdolled."""
import bpy, sys, os
a = sys.argv[sys.argv.index('--')+1:]; out = a[0]; os.makedirs(out, exist_ok=True)
KEEP = {'Head': .6, 'Hand_L': .35, 'Hand_R': .35}
for f in a[1:]:
    n = os.path.splitext(os.path.basename(f))[0]
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=f); tot = 0
    for o in [o for o in bpy.data.objects if o.type == 'MESH']:
        t = sum(len(p.vertices)-2 for p in o.data.polygons); key = o.name.split('.')[0]
        r = KEEP.get(key, .12 if key.startswith(('Finger', 'Thumb')) else .3)
        if n == 'cane' or t < 1200: r = 1
        if r < 1:
            if o.data.users > 1: o.data = o.data.copy()
            bpy.context.view_layer.objects.active = o
            for x in bpy.data.objects: x.select_set(x == o)
            m = o.modifiers.new('d', 'DECIMATE'); m.ratio = r; bpy.ops.object.modifier_apply(modifier='d')
            bpy.ops.object.shade_smooth()
        tot += sum(len(p.vertices)-2 for p in o.data.polygons)
    for x in bpy.data.objects: x.select_set(True)
    bpy.ops.export_scene.fbx(filepath=f'{out}/{n}.fbx', use_selection=True, object_types={'MESH', 'EMPTY'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=False, axis_forward='-Z', axis_up='Y', add_leaf_bones=False, bake_anim=False, mesh_smooth_type='FACE')
    print('CONV', n, tot)
