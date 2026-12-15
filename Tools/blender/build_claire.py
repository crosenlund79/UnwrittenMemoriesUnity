"""The figure behind the steam in the opening mirror: head from Poly Haven's marble_bust_01 (CC0), with hair and a robe. Seen only as a blurred reflection.
usage: blender -b -P build_claire.py -- bust.gltf out.fbx [preview.png]"""
import bpy, bmesh, sys, math, random
from mathutils import Vector, Matrix, noise
from mathutils.bvhtree import BVHTree
a = sys.argv[sys.argv.index('--')+1:]; rnd = random.Random(4); bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; bpy.ops.import_scene.gltf(filepath=a[0])
def mat(n, c): m = bpy.data.materials.get(n) or bpy.data.materials.new(n); m.diffuse_color = (*c, 1); return m
def add(name, verts, faces, m): me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.materials.append(m); me.shade_smooth(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
skin, hair, robe, dark, lip = mat('skin_claire', (.55, .4, .32)), mat('hair_claire', (.035, .022, .016)), mat('terry', (.5, .48, .44)), mat('eye_claire', (.05, .035, .03)), mat('lip_claire', (.38, .2, .18))
head = [o for o in sc.objects if o.type == 'MESH'][0]; head.data.transform(head.matrix_world); head.parent = None; head.matrix_world.identity(); head.data.transform(Matrix.Rotation(math.radians(13), 4, 'Z')); sk = [v.co for v in head.data.vertices if v.co.z > .41]; X0 = (min(v.x for v in sk)+max(v.x for v in sk))/2; Y0 = (min(v.y for v in sk)+max(v.y for v in sk))/2; head.data.transform(Matrix.Translation((-X0, -Y0, 0)))
bm = bmesh.new(); bm.from_mesh(head.data); bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0, 0, .2), plane_no=(0, 0, 1), clear_inner=True); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < .29 and v.co.x**2+v.co.y**2 > .0075], context='VERTS'); bm.to_mesh(head.data); bvh = BVHTree.FromBMesh(bm); bm.free(); head.data.materials.clear(); head.data.materials.append(skin); head.data.shade_smooth()
def face(x, z): h = bvh.ray_cast(Vector((x, -.5, z)), Vector((0, 1, 0))); return h[0], h[1]
obs = [head]
def blob(x, z, w, h, m, t=.004, tilt=0):      # a thin patch lying on the face
    n, r = 14, 5; V, F = [], []
    for j in range(r+1):
        for i in range(n):
            q = i/n*2*math.pi; k = j/r; dx, dz = math.cos(q)*w*k, math.sin(q)*h*k; p, no = face(x+dx*math.cos(tilt)-dz*math.sin(tilt), z+dx*math.sin(tilt)+dz*math.cos(tilt)); V.append(p-Vector((0, t*(1-k*k)+.0006, 0)))
    for j in range(r):
        for i in range(n): F.append((j*n+i, j*n+(i+1) % n, (j+1)*n+(i+1) % n, (j+1)*n+i))
    obs.append(add('p', V, F, m))
nose = min((v.co for v in head.data.vertices if .32 < v.co.z < .37), key=lambda v: v.y).x; print('NOSE', nose); ex = [(nose-.029, .3875), (nose+.029, .3875)]
for k, (x, z) in enumerate(ex): blob(x, z-.0005, .0125, .0048, dark, .0015); blob(x+(-.002 if k == 0 else .002), z+.019, .019, .0032, hair, .002, (.12 if k == 0 else -.12))
blob(nose, .3105, .019, .0062, lip, .002)
cx, cy = 0, 0
def strand(phi, seed):      # from the parting, over the skull, down past the jaw to the collarbone
    w = noise.noise(Vector((phi*2.3, seed, 0)))*.012; pts = []; s, c = math.sin(phi), math.cos(phi); fr = max(0, -c)      # c = -1 is the face
    end = .11+rnd.uniform(0, .07)
    for t in [0, .12, .26, .42, .6, .8, 1]:
        if t <= .42: q = t/.42*math.pi/2; rx, ry, z = math.sin(q)*.098, math.sin(q)*.122, .425+math.cos(q)*.1
        else: q = (t-.42)/.58; rx, ry, z = .098-.012*math.sin(q*math.pi)+.02*q, .122-.034*q, .425+(end-.425)*q
        pts.append(Vector((cx+s*(rx+w*t)+rnd.uniform(-.003, .003), cy+c*(ry+w*t)+rnd.uniform(-.003, .003), z)))
    f = max(0, -c-.15)*rnd.uniform(.5, 1)
    for i, k in enumerate((1, .95, .7, .3)): pts[i] += Vector((0, -.088*k*f, -.022*k*f*(1 if i < 2 else .4)))      # the parting runs forward to the hairline
    return pts
cu = bpy.data.curves.new('hair', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = .0052; cu.bevel_resolution = 1; cu.resolution_u = 4; cu.materials.append(hair)
for i in range(420):
    phi = -math.pi+.60+(2*math.pi-1.20)*rnd.random(); P = strand(phi, i % 9); sp = cu.splines.new('BEZIER'); sp.bezier_points.add(len(P)-1)
    for b, p in zip(sp.bezier_points, P): b.co = p; b.handle_left_type = b.handle_right_type = 'AUTO'; b.radius = rnd.uniform(.6, 1.15)
    sp.bezier_points[-1].radius = .25
ho = bpy.data.objects.new('hair', cu); sc.collection.objects.link(ho); bpy.context.view_layer.objects.active = ho; ho.select_set(True); bpy.ops.object.convert(target='MESH'); obs.append(bpy.context.view_layer.objects.active)
V, F, n = [], [], 48; R = [(.235, .066, .066), (.215, .08, .075), (.198, .115, .085), (.175, .16, .097), (.14, .197, .108), (.06, .215, .115), (-.05, .22, .12), (-.2, .225, .13), (-.5, .235, .14)]
for z, rx, ry in R:
    for i in range(n): q = i/n*2*math.pi; k = 1+.035*noise.noise(Vector((math.cos(q)*3, math.sin(q)*3, z*7))); V.append((cx+math.cos(q)*rx*k, cy+.01+math.sin(q)*ry*k-(.012 if z > .18 else 0), z-.03*abs(math.sin(q))*(z > .15 and math.sin(q) < 0)))
for j in range(len(R)-1):
    for i in range(n): F.append((j*n+i, (j+1)*n+i, (j+1)*n+(i+1) % n, j*n+(i+1) % n))
t = add('robe', V, F, robe); m = t.modifiers.new('s', 'SUBSURF'); m.levels = 2; obs.append(t)
bpy.ops.object.select_all(action='DESELECT')
for o in obs:
    if not o.data.uv_layers: o.data.uv_layers.new(name='UVMap')
    o.select_set(True); bpy.context.view_layer.objects.active = o
    for md in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=md.name)
bpy.context.view_layer.objects.active = head; bpy.ops.object.join(); head = bpy.context.view_layer.objects.active; head.name = 'claire_reflection'
for v in head.data.vertices: v.co = (v.co-Vector((0, 0, .385)))*.88      # origin between the eyes, life size
bpy.ops.export_scene.fbx(filepath=a[1], use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, axis_forward='-Z', axis_up='Y', mesh_smooth_type='OFF', bake_anim=False); print('CLAIRE', len(head.data.polygons), [round(x, 2) for x in head.dimensions])
if len(a) > 2:
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.location = (0, -1.5, -.02); cam.rotation_euler = (math.pi/2, 0, 0); cam.data.lens = 75; cam.data.clip_start = .01; sc.render.engine = 'BLENDER_WORKBENCH'; sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'; sc.render.resolution_x = sc.render.resolution_y = 640; sc.render.filepath = a[2]; bpy.ops.render.render(write_still=True)
