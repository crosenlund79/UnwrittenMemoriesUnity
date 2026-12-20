"""Original models for Unwritten Memories: architecture, porcelain, textiles, lamps, paper clutter.
usage: blender -b -P build_kit.py -- <out dir> [name ...]     Fronts face -Y (Unity +Z). 1 uv = 1 m (cube projection)."""
import bpy, bmesh, sys, os, math, random
from mathutils import Vector, Matrix, noise
A = sys.argv[sys.argv.index('--')+1:]; OUT = A[0]; ONLY = A[1:]; os.makedirs(OUT, exist_ok=True)
PI = math.pi; rnd = random.Random(7)

def mat(n): return bpy.data.materials.get(n) or bpy.data.materials.new(n)
def add(me, m, name='p', smooth=35):
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); me.materials.append(mat(m))
    for p in me.polygons: p.use_smooth = True
    o['ang'] = smooth; return o
def sel(*obs):
    for x in bpy.context.scene.objects: x.select_set(x in obs)
    bpy.context.view_layer.objects.active = obs[0]
def mod(o, t, **k):
    m = o.modifiers.new(t, t)
    for a, v in k.items(): setattr(m, a, v)
    return m
def apply(o):
    sel(o); bpy.context.view_layer.update()
    for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)
    return o
def box(c, s, m, bev=.004, seg=2, rot=None, wob=0):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=s, verts=bm.verts)
    if bev: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=min(bev, min(s)*.45), segments=seg, profile=.5, affect='EDGES')
    if wob:
        for v in bm.verts: v.co += noise.noise_vector((v.co+Vector(c))*3)*wob
    me = bpy.data.meshes.new('b'); bm.to_mesh(me); bm.free(); o = add(me, m); o.matrix_world = Matrix.Translation(c) @ (rot or Matrix())
    return o
def lathe(prof, m, seg=40, c=(0, 0, 0), sx=1, sy=1, rot=None, power=2):
    """profile [(r, z)] spun round z; power > 2 squares the plan"""
    bm = bmesh.new(); rings = []
    for r, z in prof:
        ring = []
        for i in range(seg):
            a = i/seg*2*PI; ca, sa = math.cos(a), math.sin(a); k = (abs(ca)**power+abs(sa)**power)**(-1/power)
            ring.append(bm.verts.new((r*k*ca*sx, r*k*sa*sy, z)))
        rings.append(ring)
    for a, b in zip(rings, rings[1:]):
        for i in range(seg): bm.faces.new((a[i], a[(i+1) % seg], b[(i+1) % seg], b[i]))
    for ring, r in ((rings[0], prof[0][0]), (rings[-1], prof[-1][0])):
        if r > 1e-4: bm.faces.new(ring if ring is rings[-1] else ring[::-1])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new('l'); bm.to_mesh(me); bm.free(); o = add(me, m); o.matrix_world = Matrix.Translation(c) @ (rot or Matrix()); return o
def cyl(a, b, r, m, seg=20, r2=None):
    a, b = Vector(a), Vector(b); d = b-a; e = min(r*.25, .004); r2 = r if r2 is None else r2
    return lathe([(r-e, 0), (r, e), (r2, d.length-e), (max(r2-e, 1e-5), d.length)], m, seg, a, rot=d.to_track_quat('Z', 'Y').to_matrix().to_4x4())
def tube(pts, r, m, seg=12, cyc=False, res=8):
    cu = bpy.data.curves.new('c', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = r; cu.bevel_resolution = seg//4; cu.resolution_u = res; cu.use_fill_caps = True
    s = cu.splines.new('BEZIER'); s.bezier_points.add(len(pts)-1); s.use_cyclic_u = cyc
    for p, q in zip(s.bezier_points, pts): p.co = q; p.handle_left_type = p.handle_right_type = 'AUTO'
    o = bpy.data.objects.new('c', cu); bpy.context.scene.collection.objects.link(o); dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); bpy.data.objects.remove(o); me.materials.clear(); return add(me, m)
def grid(nx, ny, f, m, thick=0):
    bm = bmesh.new(); V = [[bm.verts.new(f(i/nx, j/ny)) for i in range(nx+1)] for j in range(ny+1)]; uvl = bm.loops.layers.uv.new('UVMap')
    for j in range(ny):
        for i in range(nx): bm.faces.new((V[j][i], V[j][i+1], V[j+1][i+1], V[j+1][i]))
    me = bpy.data.meshes.new('g'); bm.to_mesh(me); bm.free(); o = add(me, m)
    if thick: mod(o, 'SOLIDIFY', thickness=thick, offset=0); apply(o)
    return o
def keepuv(o, w, h, nx, ny):
    """regular-grid cloth: uv in metres from the flat cloth"""
    uv = o.data.uv_layers.active or o.data.uv_layers.new(name='UVMap'); n = (nx+1)*(ny+1)
    for l in o.data.loops:
        v = l.vertex_index % n; uv.data[l.index].uv = ((v % (nx+1))/nx*w, (v//(nx+1))/ny*h)
    o['uv'] = 1
def cloth(w, h, nx, ny, m, at, hit, frames=60, pins=None, stiff=8, thick=.006, wrinkle=.0, mass=.4, crease=0, seed=0):
    me_o = grid(nx, ny, lambda u, v: Vector(((u-.5)*w, (v-.5)*h, 0))+Vector((0, 0, (noise.noise(Vector((u*w*5+seed, v*h*5, seed)))*wrinkle))), m)
    me_o.matrix_world = at; sel(me_o); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if pins:
        g = me_o.vertex_groups.new(name='pin'); g.add([j*(nx+1)+i for j in range(ny+1) for i in range(nx+1) if pins(i/nx, j/ny)], 1, 'REPLACE')
    for c in hit:
        if not c.modifiers.get('COLLISION'): c.modifiers.new('COLLISION', 'COLLISION')
        c.collision.thickness_outer = .012; c.collision.cloth_friction = 20
    cm = mod(me_o, 'CLOTH'); s = cm.settings; s.quality = 8; s.mass = mass; s.tension_stiffness = s.compression_stiffness = 20; s.shear_stiffness = 8; s.bending_stiffness = stiff; s.air_damping = 2
    if pins: s.vertex_group_mass = 'pin'
    if crease: s.shrink_min = crease
    cm.collision_settings.distance_min = .008; cm.collision_settings.use_self_collision = True; cm.collision_settings.self_distance_min = .006; cm.point_cache.frame_end = frames
    sc = bpy.context.scene
    for f in range(1, frames+1): sc.frame_set(f)
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(me_o.evaluated_get(dg)); sc.frame_set(1)
    bpy.data.objects.remove(me_o); me.materials.clear(); o = add(me, m, smooth=180); keepuv(o, w, h, nx, ny)
    mod(o, 'SUBSURF', levels=1, render_levels=1); 
    if thick: mod(o, 'SOLIDIFY', thickness=thick, offset=1)
    for c in hit:
        if c.modifiers.get('COLLISION'): c.modifiers.remove(c.modifiers['COLLISION'])
    return apply(o)
def finish(name, obs):
    for o in obs:
        sel(o); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        if 'uv' not in o:
            if not o.data.uv_layers: o.data.uv_layers.new(name='UVMap')
            bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.cube_project(cube_size=1, correct_aspect=False, scale_to_bounds=False); bpy.ops.object.mode_set(mode='OBJECT')
        o.data.uv_layers.active.name = 'UVMap'
        if o['ang'] < 170: o.data.set_sharp_from_angle(angle=math.radians(o['ang']))
    sel(*obs)
    if len(obs) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = name; o.data.name = name; return o
def curtain(w, h, pleats, depth, m, seed, gather=1.0, wave=.35):
    r = random.Random(seed); ph = [r.uniform(0, 6) for _ in range(6)]; nx, ny = int(pleats*10), 26
    def f(u, v):
        z = h*(1-v); k = u*pleats*2*PI; am = depth*(.45+.55*v)*(1+.35*math.sin(u*9+ph[0]))
        x = (u-.5)*w*(1-(1-gather)*math.sin(v*PI)) + .012*math.sin(k*.5+v*3+ph[1]); y = am*math.sin(k+wave*math.sin(v*4+ph[2])*2+ph[3]*0)+.015*v*math.sin(u*5+ph[4])
        return Vector((x, y, z+.006*math.sin(k+1)))
    o = grid(nx, ny, f, m); keepuv(o, w*2, h, nx, ny); o['ang'] = 180; return o

K = {}
def kit(f): K[f.__name__] = f; return f

# ------------------------------------------------ doors and windows
def lever(x, y, z, s, m='brass_aged'):
    f = -1 if y < 0 else 1
    return [box((x, y+f*.004, z-.03), (.042, .008, .2), m, .003), cyl((x, y, z), (x, y+f*.055, z), .009, m), tube([(x, y+f*.05, z), (x-s*.03, y+f*.056, z), (x-s*.075, y+f*.054, z-.002), (x-s*.12, y+f*.05, z-.008)], .0085, m), lathe([(.006, 0), (.006, .004)], 'iron_dark', 12, (x, y+f*.006, z-.085), rot=Matrix.Rotation(PI/2, 4, 'X'))]
@kit
def door_ward():      # hinge at origin, leaf towards +x, 1.0 x 2.1
    W, H, T = 1.0, 2.1, .05; o = []; p = 'paint_door'
    for x in (.065, W-.065): o.append(box((x, 0, H/2), (.13, T, H), p, .004))
    for z, h in ((.12, .24), (.98, .16), (H-.065, .13)): o.append(box((W/2, 0, z), (W-.26, T, h), p, .004))
    o.append(box((W/2, 0, .57), (W-.25, .022, .68), p, .002)); 
    for x in (-.5, .5): pass
    o.append(box((W/2, 0, 1.2), (W-.25, .022, .3), p, .002)); o.append(box((W/2, 0, 1.36), (W-.26, T, .07), p, .004))
    gx, gz, gw, gh = W/2, 1.68, W-.26, .6
    for x in (gx-.12, gx+.12): o.append(box((x, 0, gz), (.028, .04, gh), p, .003))
    o.append(box((gx, 0, gz), (gw, .006, gh), 'glass_dirty', 0))
    for y in (-.028, .028):
        o.append(box((W/2, y, .13), (W-.06, .003, .22), 'steel_worn', .001))
        o.append(box((W-.065, y, 1.22), (.075, .003, .26), 'brass_aged', .001))
        o += lever(W-.065, y, 1.02, 1)
    for z in (.25, 1.05, 1.85): o.append(cyl((0, -.03, z-.05), (0, -.03, z+.05), .008, 'steel_worn', 10))
    return o
@kit
def door_flush():     # bathroom / utility leaf, .85
    W, H, T = .85, 2.08, .042; o = [box((W/2, 0, H/2), (W, T, H), 'paint_door', .003)]
    for y in (-.024, .024):
        for a in ((W/2, 1.5, W-.22, .78), (W/2, .58, W-.22, .74)):
            for dx, dz, sx, sz in ((0, a[3]/2, a[2], .022), (0, -a[3]/2, a[2], .022), (a[2]/2, 0, .022, a[3]), (-a[2]/2, 0, .022, a[3])): o.append(box((a[0]+dx, y, a[1]+dz), (sx, .012, sz), 'paint_door', .004))
        o += lever(W-.06, y, 1.0, 1)
    for z in (.25, 1.8): o.append(cyl((0, -.026, z-.045), (0, -.026, z+.045), .007, 'steel_worn', 10))
    return o
@kit
def door_frame():     # for a 1.04 x 2.13 opening centred on x, wall .2
    o = []; p = 'paint_trim'
    for s in (-1, 1):
        o.append(box((s*.51, 0, 1.065), (.03, .21, 2.13), p, .003)); o.append(box((s*.49, .02, 1.06), (.016, .04, 2.11), p, .002))
        for y in (-.112, .112): o += [box((s*.565, y, 1.08), (.095, .022, 2.17), p, .006, 3), box((s*.6, y*1.06, 1.08), (.025, .03, 2.17), p, .006, 3), box((s*.565, y, .1), (.1, .03, .2), p, .005)]
    o.append(box((0, 0, 2.115), (1.05, .21, .03), p, .003))
    for y in (-.112, .112): o += [box((0, y, 2.18), (1.23, .022, .095), p, .006, 3), box((0, y*1.06, 2.225), (1.25, .036, .028), p, .006, 3)]
    o.append(box((0, 0, .004), (1.02, .2, .012), 'brass_aged', .003)); return o
@kit
def door_cabin():     # plank door .92 x 2.0, hinge at origin
    o = []; x = 0; i = 0; ws = [.16, .14, .17, .15, .15, .15]
    for w in ws: o.append(box((x+w/2, rnd.uniform(-.002, .002), 1.0), (w-.004, .036, 2.0), 'wood_door', .004, wob=.0015)); x += w
    for z in (.3, 1.65): o.append(box((.46, .032, z), (.82, .026, .13), 'wood_door', .006))
    o.append(box((.46, .032, .97), (1.42, .024, .11), 'wood_door', .006, rot=Matrix.Rotation(math.radians(59), 4, 'Y')))
    for z in (.3, 1.65):
        o.append(box((.24, -.021, z), (.48, .006, .045), 'iron_dark', .002)); o.append(cyl((0, -.024, z-.04), (0, -.024, z+.04), .01, 'iron_dark', 12))
        for k in (.08, .24, .4): o.append(lathe([(.008, 0), (.006, .004), (0, .005)], 'iron_dark', 10, (k, -.024, z), rot=Matrix.Rotation(PI/2, 4, 'X')))
    for y in (-.02, .046): o.append(tube([(.84, y, .93), (.84, y+(-.05 if y < 0 else .045), .96), (.84, y+(-.05 if y < 0 else .045), 1.06), (.84, y, 1.09)], .008, 'iron_dark'))
    o.append(box((.84, -.021, 1.01), (.05, .005, .24), 'iron_dark', .002)); return o
def sash(w, h, cols, rows, m, g, d=.045, st=.05, mu=.022):
    o = []
    for s in (-1, 1): o += [box((s*(w/2-st/2), 0, h/2), (st, d, h), m, .004), box((0, 0, h/2+s*(h/2-st/2)), (w-st*2+.004, d, st), m, .004)]
    for i in range(1, cols): o.append(box((-w/2+st+(w-2*st)*i/cols, 0, h/2), (mu, d*.75, h-2*st), m, .004))
    for j in range(1, rows): o.append(box((0, 0, st+(h-2*st)*j/rows), (w-2*st, d*.7, mu), m, .004))
    o.append(box((0, 0, h/2), (w-st, .004, h-st), g, 0)); return o
@kit
def window_cabin():   # 1.2 x 1.1 opening, origin bottom centre, inside = +y
    o = []; m = 'paint_window'
    for s in (-1, 1):
        a = sash(.575, 1.06, 2, 3, m, 'glass_window')
        for x in a: x.location.x += s*.2885; x.location.z += .02
        o += a; o.append(box((s*.59, 0, .55), (.03, .3, 1.1), 'wood_trim', .003))
        for y in (-.16, .16): o.append(box((s*.645, y, .55), (.11, .024, 1.22), 'wood_trim', .005, wob=.002))
    o += [box((0, 0, 1.1), (1.2, .3, .03), 'wood_trim', .003), box((0, .2, -.015), (1.42, .16, .032), 'wood_trim', .006, wob=.002), box((0, -.2, -.02), (1.38, .12, .035), 'wood_trim', .006)]
    for y in (-.16, .16): o += [box((0, y, 1.165), (1.44, .026, .12), 'wood_trim', .005, wob=.002), box((0, y, -.08), (1.3, .022, .09), 'wood_trim', .005)]
    o += [box((0, .034, .55), (.016, .012, .1), 'brass_aged', .003), tube([(0, .04, .56), (.02, .056, .565), (.06, .056, .56)], .005, 'brass_aged')]; return o
@kit
def window_small():   # .7 x .7 bathroom window
    o = sash(.66, .66, 2, 2, 'paint_window', 'glass_frosted')
    for x in o: x.location.z += .02
    for s in (-1, 1):
        o.append(box((s*.34, 0, .35), (.025, .3, .7), 'wood_trim', .003))
        for y in (-.16, .16): o.append(box((s*.39, y, .35), (.1, .022, .8), 'wood_trim', .005))
    o += [box((0, 0, .7), (.7, .3, .025), 'wood_trim', .003), box((0, .19, -.012), (.9, .13, .028), 'wood_trim', .005)]
    for y in (-.16, .16): o.append(box((0, y, .76), (.9, .024, .11), 'wood_trim', .005))
    return o
@kit
def window_ward():    # steel window 1.3 x 1.7, 4 x 5 panes
    o = []; m = 'paint_steel'; W, H = 1.3, 1.7
    for s in (-1, 1): o += [box((s*(W/2-.02), 0, H/2), (.04, .05, H), m, .003), box((0, 0, H/2+s*(H/2-.02)), (W, .05, .04), m, .003)]
    for i in range(1, 4): o += [box((-W/2+W*i/4, 0, H/2), (.018, .034, H), m, .002), box((-W/2+W*i/4, 0, H/2), (.034, .008, H), m, .001)]
    for j in range(1, 5): o += [box((0, 0, H*j/5), (W, .034, .018), m, .002), box((0, 0, H*j/5), (W, .008, .034), m, .001)]
    o.append(box((0, 0, H/2), (W-.04, .004, H-.04), 'glass_dirty', 0)); o += [box((.06, .03, .72), (.02, .02, .14), 'brass_aged', .004), tube([(.06, .04, .75), (.06, .06, .77), (.06, .062, .85)], .006, 'brass_aged')]
    o.append(box((0, .14, -.02), (W+.14, .24, .045), 'tile_sill', .008)); return o

# ------------------------------------------------ porcelain
def tap(x, y, z, s=1, m='chrome_aged'):
    o = [lathe([(.022, 0), (.022, .006), (.013, .012), (.012, .05), (.016, .055), (.016, .07), (.008, .078), (.006, .1)], m, 20, (x, y, z)), tube([(x, y, z+.045), (x, y-.03*s, z+.06), (x, y-.085*s, z+.055), (x, y-.1*s, z+.025)], .0095, m)]
    for a in range(4): b = a*PI/2+.3; o.append(cyl((x, y, z+.1), (x+math.cos(b)*.027, y+math.sin(b)*.027, z+.1), .0055, m, 10))
    o.append(lathe([(.01, 0), (.011, .006), (.006, .012), (0, .013)], 'porcelain', 14, (x, y, z+.098))); return o
def basin(W, D, H, z0, m='porcelain'):
    """rounded-rectangle basin with a real bowl; back towards +y"""
    bm = bmesh.new(); n = 56; rings = []
    def ring(sx, sy, z, cy, pw):
        r = []
        for i in range(n):
            a = i/n*2*PI; ca, sa = math.cos(a), math.sin(a); k = (abs(ca)**pw+abs(sa)**pw)**(-1/pw); r.append(bm.verts.new((sx*k*ca, cy+sy*k*sa, z)))
        rings.append(r)
    w, d = W/2, D/2
    for sx, sy, z, cy, pw in [(.1, .09, z0-H, .06, 2.2), (w*.62, d*.62, z0-H+.02, .03, 2.4), (w*.9, d*.88, z0-.07, 0, 3.2), (w*.985, d*.985, z0-.045, 0, 5), (w, d, z0-.03, 0, 5), (w, d, z0-.008, 0, 5), (w*.985, d*.98, z0, 0, 5), (w*.9, d*.8, z0+.001, -d*.1, 3.6), (w*.865, d*.75, z0-.006, -d*.11, 3.2), (w*.82, d*.69, z0-.035, -d*.1, 3), (w*.68, d*.56, z0-.1, -d*.08, 2.6), (w*.4, d*.32, z0-.137, -d*.05, 2.2), (.024, .024, z0-.146, -d*.03, 2), (.02, .02, z0-.16, -d*.03, 2)]: ring(sx, sy, z, cy, pw)
    for a, b in zip(rings, rings[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i+1) % n], b[(i+1) % n], b[i]))
    bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('basin'); bm.to_mesh(me); bm.free()
    o = add(me, m, smooth=60); mod(o, 'SUBSURF', levels=1); apply(o)
    return [o, lathe([(.023, 0), (.021, .003), (.012, .0035), (.012, -.01)], 'chrome_aged', 20, (0, -d*.03, z0-.147))]
def plug(x, y, z): return [lathe([(.018, 0), (.021, .004), (.019, .012), (.004, .014), (.004, .02)], 'rubber_dark', 18, (x, y, z)), tube([(x, y, z+.018), (x+.02, y+.02, z+.03), (x+.05, y+.06, z+.012), (x+.07, y+.1, z+.03)], .0016, 'chrome_aged', 6)]
@kit
def sink_pedestal():
    o = basin(.6, .46, .2, .84); o.append(lathe([(.14, 0), (.145, .02), (.125, .05), (.09, .12), (.08, .35), (.085, .55), (.12, .66), (.13, .7)], 'porcelain', 36, (0, .04, 0), sy=.85))
    o.append(box((0, .215, .875), (.56, .03, .09), 'porcelain', .012, 4)); o += tap(-.17, .15, .84)+tap(.17, .15, .84)+plug(.05, .13, .842); return o
@kit
def sink_wall():      # hospital basin on brackets with an exposed trap
    o = basin(.56, .42, .18, .82); o.append(box((0, .2, .88), (.56, .025, .14), 'porcelain', .01, 4)); o += tap(-.16, .14, .82)+tap(.16, .14, .82)+plug(-.04, .12, .822)
    for s in (-1, 1): o += [box((s*.2, .06, .7), (.022, .3, .03), 'paint_steel', .004), tube([(s*.2, .2, .52), (s*.2, .08, .6), (s*.2, -.04, .69)], .009, 'paint_steel'), tube([(s*.16, .14, .8), (s*.16, .16, .6), (s*.16, .17, .4), (s*.16, .17, .02)], .009, 'pipe_old')]
    o.append(tube([(0, 0, .68), (0, 0, .56), (0, .0, .5), (0, .04, .455), (0, .085, .49), (0, .09, .55), (0, .13, .6), (0, .21, .6)], .02, 'chrome_aged', 16)); o.append(lathe([(.03, 0), (.03, .03)], 'chrome_aged', 20, (0, 0, .62))); o.append(lathe([(.04, 0), (.036, .008), (.022, .01)], 'chrome_aged', 20, (0, .21, .6), rot=Matrix.Rotation(PI/2, 4, 'X'))); return o
@kit
def toilet():         # high-level cistern
    o = []; b = lathe([(.1, 0), (.125, .01), (.12, .05), (.095, .12), (.1, .2), (.15, .3), (.185, .37), (.19, .4), (.182, .408), (.15, .406), (.14, .39), (.12, .32), (.07, .24), (.02, .22), (0, .22)], 'porcelain', 44, (0, -.06, 0), sy=1.22); mod(b, 'SUBSURF', levels=1); apply(b); o.append(b)
    o.append(box((0, .2, .3), (.16, .18, .17), 'porcelain', .04, 5)); s = []; n = 48
    def rim(u, v):
        a = u*2*PI; r = .125+(.2-.125)*v; return Vector((math.cos(a)*r, -.06+math.sin(a)*r*1.2, .416+.012*math.sin(v*PI)))
    seat = grid(n, 5, rim, 'wood_seat'); mod(seat, 'WELD', merge_threshold=.001); mod(seat, 'SOLIDIFY', thickness=.018); apply(seat); o.append(seat)
    lid = lathe([(0, 0), (.195, 0), (.2, .006), (.197, .014), (0, .016)], 'wood_seat', 44, (0, .2, .63), sy=1.2, rot=Matrix.Rotation(math.radians(82), 4, 'X')); o.append(lid)
    o += [box((0, .22, 1.95), (.46, .2, .3), 'porcelain', .025, 4), box((0, .22, 2.11), (.49, .22, .03), 'porcelain', .01, 3), tube([(0, .24, 1.8), (0, .25, 1.5), (0, .25, .9), (0, .25, .5), (0, .24, .4)], .016, 'pipe_old', 14)]
    for s_ in (-1, 1): o.append(tube([(s_*.17, .31, 1.6), (s_*.17, .26, 1.7), (s_*.17, .14, 1.78)], .01, 'iron_dark'))
    o += [cyl((.24, .16, 2.06), (.36, .12, 2.07), .006, 'iron_dark'), tube([(.355, .122, 2.06), (.357, .122, 1.7), (.355, .121, 1.33)], .0018, 'brass_aged', 6), lathe([(.004, .08), (.011, .07), (.014, .03), (.01, 0), (0, 0)], 'wood_seat', 16, (.355, .121, 1.25))]; return o
@kit
def bathtub():        # clawfoot, long axis x
    bm = bmesh.new(); n = 64; R = []
    P = [(.3, .13, .16), (.6, .24, .18), (.72, .32, .28), (.78, .355, .45), (.81, .375, .575), (.845, .405, .59), (.85, .41, .605), (.835, .395, .617), (.805, .37, .607), (.785, .35, .57), (.755, .33, .45), (.69, .29, .29), (.55, .2, .215), (.25, .09, .2)]
    for sx, sy, z in P:
        r = []
        for i in range(n):
            a = i/n*2*PI; ca, sa = math.cos(a), math.sin(a); k = (abs(ca)**2.7+abs(sa)**2.7)**(-1/2.7); x = sx*k*ca; slope = .1*max(0, x)*(z-.2) if z > .25 else 0; r.append(bm.verts.new((x+slope, sy*k*sa, z+(.06*max(0, x/.85)**3 if z > .57 else 0))))
        R.append(r)
    for a, b in zip(R, R[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i+1) % n], b[(i+1) % n], b[i]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('t'); bm.to_mesh(me); bm.free(); t = add(me, 'porcelain', smooth=60); mod(t, 'SUBSURF', levels=1); apply(t); o = [t]
    for sx in (-1, 1):
        for sy in (-1, 1): o += [tube([(sx*.5, sy*.2, .24), (sx*.55, sy*.27, .17), (sx*.55, sy*.28, .09), (sx*.57, sy*.3, .03)], .024, 'iron_dark'), lathe([(0, 0), (.035, .004), (.04, .025), (.028, .045), (0, .05)], 'iron_dark', 18, (sx*.575, sy*.305, 0))]
    for s in (-1, 1): o += tap(-.76, s*.09, .61, 0)+[tube([(-.8, s*.09, .6), (-.9, s*.09, .55), (-.91, s*.09, .3), (-.91, s*.09, 0)], .011, 'brass_aged')]
    o += [tube([(-.8, 0, .64), (-.76, 0, .7), (-.68, 0, .7), (-.65, 0, .64)], .014, 'chrome_aged', 16), cyl((-.8, -.09, .64), (-.8, .09, .64), .012, 'chrome_aged')]; return o
@kit
def mirror_cabinet():
    o = [box((0, .0, .33), (.46, .012, .66), 'mirror_old', .002)]
    for s in (-1, 1): o += [box((s*.245, -.004, .33), (.035, .03, .7), 'paint_window', .006, 3), box((0, -.004, .33+s*.335), (.525, .03, .035), 'paint_window', .006, 3)]
    o.append(box((0, -.05, -.06), (.52, .12, .014), 'glass_window', .003))
    for s in (-1, 1): o.append(box((s*.2, -.04, -.072), (.012, .1, .012), 'chrome_aged', .002))
    return o
@kit
def toiletries():     # on a shelf, 0 = shelf top
    o = [lathe([(.032, 0), (.034, .004), (.036, .09), (.033, .09), (.031, .008), (0, .008)], 'enamel_white', 28, (-.15, 0, 0))]
    for a, c in ((.35, 'plastic_red'), (-.25, 'plastic_cream')): o += [cyl((-.15-a*.03, 0, .012), (-.15+a*.11, .015, .18), .0045, c, 10), box((-.15+a*.115, .012, .185), (.012, .012, .026), 'plastic_cream', .002)]
    o += [lathe([(.026, 0), (.028, .004), (.028, .075), (.02, .085), (.011, .09), (.011, .1)], 'glass_brown', 22, (.02, .01, 0)), lathe([(.013, 0), (.013, .02), (0, .021)], 'plastic_cream', 18, (.02, .01, .098)), box((.13, 0, .012), (.085, .055, .024), 'soap', .011, 4), box((.13, 0, .002), (.11, .075, .004), 'porcelain', .002)]
    o += [lathe([(.016, 0), (.017, .003), (.017, .05), (.015, .055), (0, .055)], 'glass_brown', 18, (-.06, -.01, 0)), tube([(.2, .02, .008), (.215, 0, .01), (.23, -.03, .006)], .007, 'plastic_cream')]; return o

# ------------------------------------------------ heating, light
@kit
def radiator():       # 10 columns, 1.0 m wide, wall at +y
    o = []; n = 14
    for i in range(n):
        x = (i-(n-1)/2)*.068
        for y in (-.05, .05): o.append(lathe([(.02, 0), (.027, .02), (.023, .07), (.023, .5), (.027, .55), (.02, .57)], 'paint_radiator', 14, (x, y, .12), sx=1.05))
        o += [box((x, 0, .145), (.056, .15, .05), 'paint_radiator', .02, 4), box((x, 0, .67), (.056, .15, .055), 'paint_radiator', .022, 4)]
    for s in (-1, 1): o += [box((s*.4, 0, .06), (.04, .12, .13), 'paint_radiator', .01), tube([(s*.47, 0, .145), (s*.54, 0, .145), (s*.555, 0, .12), (s*.555, 0, -.02)], .013, 'pipe_old')]
    o += [lathe([(.02, 0), (.024, .01), (.022, .045), (0, .05)], 'brass_aged', 18, (.555, 0, .15)), cyl((-.5, 0, .67), (.5, 0, .67), .016, 'paint_radiator')]; return o
@kit
def lamp_table():     # fabric shade; bulb centre at .4
    o = [lathe([(.075, 0), (.078, .008), (.07, .018), (.03, .03), (.022, .05), (.04, .1), (.05, .15), (.04, .2), (.018, .235), (.014, .3)], 'ceramic_green', 40), cyl((0, 0, .3), (0, 0, .36), .012, 'brass_aged')]
    sh = lathe([(.15, .3), (.1, .5)], 'lampshade', 48)
    bm = bmesh.new(); bm.from_mesh(sh.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if len(f.verts) > 4], context='FACES_ONLY'); bm.to_mesh(sh.data); bm.free(); mod(sh, 'SOLIDIFY', thickness=.002); apply(sh); o.append(sh)
    for z, r in ((.3, .151), (.5, .101)): o.append(tube([(math.cos(a*PI/4)*r, math.sin(a*PI/4)*r, z) for a in range(8)], .0025, 'lampshade_trim', 8, True))
    o += [lathe([(.008, 0), (.013, .02), (.028, .05), (.03, .07), (.02, .095), (0, .1)], 'bulb_warm', 20, (0, 0, .35)), tube([(0, .07, .01), (.02, .14, .004), (.0, .22, .004), (.05, .3, .003)], .003, 'rubber_dark', 6)]; return o
@kit
def lamp_pendant():   # enamel shade, hangs from 0 down to -.9
    return [cyl((0, 0, -.62), (0, 0, 0), .003, 'rubber_dark', 8), lathe([(.04, 0), (.05, -.012), (.05, -.03), (0, -.032)], 'brass_aged', 24), lathe([(.02, -.6), (.03, -.64), (.05, -.67), (.17, -.76), (.19, -.79), (.187, -.792), (.165, -.765), (.045, -.678), (.02, -.65)], 'enamel_shade', 48), lathe([(.012, -.65), (.014, -.68), (.03, -.72), (.031, -.745), (.02, -.77), (0, -.775)], 'bulb_warm', 24)]
@kit
def lamp_globe():     # institutional opal globe on a short stem
    return [lathe([(.06, 0), (.065, -.015), (.03, -.03), (.012, -.035), (.012, -.3), (.05, -.315), (.055, -.35)], 'steel_worn', 28), lathe([(.05, -.34)]+[(.146*math.sin(t), -.472+.14*math.cos(t)) for t in [PI*(.12+.88*i/18) for i in range(19)]], 'opal_glass', 48)]
@kit
def lamp_exam():      # floor-standing examination lamp
    o = [lathe([(.2, 0), (.21, .012), (.19, .03), (.03, .05), (.02, .07)], 'enamel_worn', 36), cyl((0, 0, .06), (0, 0, 1.45), .012, 'chrome_aged'), lathe([(.02, 0), (.024, .01), (.024, .05), (.02, .06)], 'iron_dark', 18, (0, 0, 1.0))]
    o.append(tube([(0, 0, 1.44), (0, -.05, 1.55), (0, -.2, 1.66), (0, -.36, 1.62), (0, -.42, 1.53)], .009, 'chrome_aged')); R = Matrix.Rotation(math.radians(-28), 4, 'X')
    o += [lathe([(.02, .1), (.04, .09), (.06, .05), (.11, 0), (.115, -.01), (.108, -.006), (.055, .045), (.02, .08)], 'enamel_worn', 36, (0, -.43, 1.47), rot=R), lathe([(.012, .07), (.03, .03), (.028, .01), (0, 0)], 'bulb_off', 20, (0, -.43, 1.47), rot=R)]; return o
@kit
def light_switch(): return [lathe([(.035, 0), (.036, .006), (.03, .012), (.022, .014), (.02, .024), (0, .026)], 'bakelite', 32, rot=Matrix.Rotation(PI/2, 4, 'X')), box((0, -.03, .004), (.008, .016, .012), 'bakelite', .003)]

# ------------------------------------------------ textiles
def mattress(w, l, h, z, m): return box((0, 0, z+h/2), (w, l, h), m, min(.05, h*.35), 5, wob=.008)
def pillow(w, l, t, at, m, seed):
    nx, ny = 22, 16
    def side(s):
        def f(u, v):
            a, b = 2*u-1, 2*v-1; e = max(0, (1-a*a)*(1-b*b))**.42; pin = 1-.06*(a*a*b*b); return Vector((a*w/2*(1-.05*(1-b*b)), b*l/2*(1-.05*(1-a*a)), s*t/2*e*(1+.25*noise.noise(Vector((a*1.7+seed, b*1.7, s)))-.35*math.exp(-((a-.1)**2+b*b)*3)*(s > 0)))) * pin
        return f
    o1 = grid(nx, ny, side(1), m); o2 = grid(nx, ny, side(-1), m); keepuv(o1, w, l, nx, ny); keepuv(o2, w, l, nx, ny)
    for p in o2.data.polygons: p.flip()
    for q in (o1, o2): q.matrix_world = at; q['ang'] = 180
    return [o1, o2]
@kit
def bed_claire():     # 1.35 x 1.95 mattress top at .52, unmade; head at +y
    m = mattress(1.36, 1.95, .2, .32, 'linen_cream'); ps = pillow(.68, .46, .17, Matrix.Translation((-.33, .7, .6)) @ Matrix.Rotation(.12, 4, 'Z') @ Matrix.Rotation(.12, 4, 'X'), 'linen_white', 1)+pillow(.68, .46, .16, Matrix.Translation((.34, .72, .6)) @ Matrix.Rotation(-.2, 4, 'Z') @ Matrix.Rotation(.2, 4, 'X'), 'linen_white', 5)
    fl = box((0, 0, -.02), (4, 4, .04), 'x', 0)
    sheet = cloth(1.72, 2.2, 64, 80, 'linen_cream', Matrix.Translation((0, 0, .56)), [m, fl], 45, stiff=1.5, thick=.003, wrinkle=.03, seed=3)
    hump = box((.3, -.2, .5), (.5, .9, .12), 'x', .05, 4)
    duvet = cloth(1.85, 1.75, 60, 56, 'duvet', Matrix.Translation((.16, -.28, .78)) @ Matrix.Rotation(.1, 4, 'Z'), [m, fl, hump], 60, stiff=14, thick=.035, wrinkle=.16, seed=9, crease=-.06)
    throw = cloth(1.1, 1.5, 44, 60, 'wool_throw', Matrix.Translation((-.28, -.72, .98)) @ Matrix.Rotation(.5, 4, 'Z'), [m, fl, duvet], 60, stiff=4, thick=.006, wrinkle=.1, seed=14)
    for x in (fl, hump): bpy.data.objects.remove(x)
    return [m, sheet, duvet, throw]+ps
@kit
def bed_ward():       # bedding for the .9 x 2.0 iron frame, mattress base at .0, head +y
    m = mattress(.84, 1.88, .13, 0, 'ticking'); p = pillow(.6, .4, .12, Matrix.Translation((.03, .7, .18)) @ Matrix.Rotation(.1, 4, 'Z'), 'linen_stained', 2); fl = box((0, 0, -.5), (4, 4, .04), 'x', 0)
    sheet = cloth(1.15, 2.0, 46, 80, 'linen_stained', Matrix.Translation((0, -.06, .18)), [m, fl], 45, stiff=1.2, thick=.0025, wrinkle=.03, seed=21)
    bl = cloth(1.35, 1.25, 54, 50, 'blanket_grey', Matrix.Translation((.2, -.42, .34)) @ Matrix.Rotation(.16, 4, 'Z'), [m, fl, sheet], 60, stiff=5, thick=.006, wrinkle=.12, seed=23); bpy.data.objects.remove(fl)
    for v in bl.data.vertices: v.co.z += .022 if v.co.z > .1 else 0; v.co.x *= 1.035   # clear of the sheet at close range
    return [m, sheet, bl]+p
@kit
def mattress_bare(): return [mattress(.84, 1.88, .13, 0, 'ticking')]
@kit
def sheet_crumpled(): # linen left on a floor or a trolley
    fl = box((0, 0, -.02), (4, 4, .04), 'x', 0); b = lathe([(0, 0), (.16, 0), (.13, .1), (.05, .16), (0, .17)], 'x', 16)
    c = cloth(1.3, 1.1, 52, 44, 'linen_stained', Matrix.Translation((0, 0, .5)) @ Matrix.Rotation(1.1, 4, 'X'), [fl, b], 70, stiff=.6, thick=.003, wrinkle=.12, seed=31); bpy.data.objects.remove(fl); bpy.data.objects.remove(b); return [c]
@kit
def towel_hung():     # over a rail at z = 0 (y = 0)
    r = cyl((-.4, 0, 0), (.4, 0, 0), .013, 'x'); c = cloth(.46, .95, 24, 50, 'terry', Matrix.Translation((0, .08, .05)), [r], 70, stiff=6, thick=.006, wrinkle=.02, seed=5); bpy.data.objects.remove(r); return [c]
@kit
def rail_towel(): return [cyl((-.32, 0, 0), (.32, 0, 0), .009, 'chrome_aged')]+[tube([(s*.32, 0, 0), (s*.32, .03, 0), (s*.32, .07, 0)], .009, 'chrome_aged') for s in (-1, 1)]+[lathe([(.022, 0), (.022, .006)], 'chrome_aged', 20, (s*.32, .07, 0), rot=Matrix.Rotation(PI/2, 4, 'X')) for s in (-1, 1)]
@kit
def coat_hung():      # a knitted cardigan on a hook at 0
    h = lathe([(.0, -.01), (.05, -.03), (.12, -.1), (.15, -.2)], 'x', 20, sy=.4); c = cloth(.95, 1.15, 40, 48, 'knit_wool', Matrix.Translation((0, -.02, .02)), [h], 70, stiff=5, thick=.008, wrinkle=.05, seed=8); bpy.data.objects.remove(h)
    for v in c.data.vertices: v.co.y = min(v.co.y*.55, .0)-.02
    return [c]
@kit
def curtain_cabin(): return [curtain(.42, 1.42, 5, .026, 'curtain_linen', 1), ]
@kit
def curtain_cabin_b(): return [curtain(.36, 1.42, 5, .028, 'curtain_linen', 7, .72)]
@kit
def curtain_rod(): return [cyl((-.82, 0, 0), (.82, 0, 0), .009, 'iron_dark')]+[lathe([(.009, 0), (.018, .01), (.02, .025), (.01, .04), (0, .042)], 'iron_dark', 18, (s*.82, 0, 0), rot=Matrix.Rotation(s*PI/2, 4, 'Y')) for s in (-1, 1)]+[tube([(s*.7, 0, 0), (s*.7, .05, -.02), (s*.7, .09, -.02)], .006, 'iron_dark') for s in (-1, 1)]
@kit
def curtain_ward(): return [curtain(1.5, 1.95, 13, .04, 'curtain_ward', 3)]
@kit
def curtain_ward_b(): return [curtain(.6, 1.95, 10, .05, 'curtain_ward', 11)]
@kit
def rug():            # 2.0 x 1.4, edges slightly lifted
    g = grid(50, 36, lambda u, v: Vector(((u-.5)*2, (v-.5)*1.4, .008+.006*max(0, noise.noise(Vector((u*4, v*4, 2))))+.02*max(0, u-.94)*8*max(0, v-.7)*3)), 'rug', .008); return [g]

# ------------------------------------------------ a writer's clutter
def sheet(w, h, curl, seed, m='paper_typed', nx=10, ny=14):
    r = random.Random(seed); a, b = r.uniform(-1, 1), r.uniform(0, 6)
    o = grid(nx, ny, lambda u, v: Vector(((u-.5)*w, (v-.5)*h, .0006+curl*(max(0, u-.6)**2*2.2*(1+a)+max(0, .35-v)**2*2*(1-a))+.0015*(1+math.sin(u*5+v*4+b)))), m); uv = o.data.uv_layers.active or o.data.uv_layers.new(name='UVMap')
    for l in o.data.loops: v = l.vertex_index; uv.data[l.index].uv = ((v % (nx+1))/nx, (v//(nx+1))/ny)
    o['uv'] = 1; o['ang'] = 180; return o
@kit
def page(): return [sheet(.21, .297, .05, 1)]
@kit
def pages_scattered():
    o = []
    for i in range(7): s = sheet(.21, .297, rnd.uniform(.02, .12), i+10); s.matrix_world = Matrix.Translation((rnd.uniform(-.28, .28), rnd.uniform(-.25, .25), .001+i*.0012)) @ Matrix.Rotation(rnd.uniform(0, 6.28), 4, 'Z'); o.append(s)
    return o
@kit
def manuscript_pile():
    o = []; z = 0
    for i in range(26): t = rnd.uniform(.0015, .0035); o.append(box((rnd.gauss(0, .0025), rnd.gauss(0, .0025), z+t/2), (.21, .297, t), 'paper_edge', 0, rot=Matrix.Rotation(rnd.gauss(0, .018), 4, 'Z'))); z += t
    s = sheet(.21, .297, .03, 4); s.location = (.003, -.002, z); s.rotation_euler.z = .05; o.append(s); return o
def ball(r, seed, at):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=3, radius=r)
    for v in bm.verts:
        n = v.co.normalized(); d = abs(noise.noise(n*2.3+Vector((seed, 0, 0))))*.9+abs(noise.noise(n*5.1+Vector((0, seed, 0))))*.45; v.co = n*r*(1.18-d*.75)
    me = bpy.data.meshes.new('b'); bm.to_mesh(me); bm.free(); o = add(me, 'paper_edge', smooth=22); o.location = at; return o
@kit
def paper_balls(): return [ball(.034, 1, (0, 0, .028)), ball(.03, 5, (.09, .05, .025)), ball(.036, 9, (-.07, .1, .03))]
@kit
def paper_ball(): return [ball(.035, 3, (0, 0, .028))]
@kit
def notes_wall():     # pinned notes in a .9 x .6 field, facing -y
    o = []
    for i, (x, z, w, h, a) in enumerate([(-.32, .4, .14, .1, .06), (-.14, .42, .11, .15, -.04), (.04, .46, .15, .1, .03), (.24, .4, .21, .297, -.05), (-.34, .22, .105, .148, -.08), (-.17, .2, .15, .1, .05), (.02, .27, .105, .148, .1), (.03, .1, .14, .09, -.06), (-.2, .06, .14, .1, .02)]):
        s = sheet(w, h, .12, i+40, 'paper_notes' if w < .2 else 'paper_typed', 6, 6); s.matrix_world = Matrix.Translation((x, -.002, z)) @ Matrix.Rotation(a, 4, 'Y') @ Matrix.Rotation(PI/2, 4, 'X'); o.append(s); o.append(lathe([(.004, 0), (.004, .003), (.002, .005), (0, .006)], 'plastic_red' if i % 3 else 'brass_aged', 10, (x, -.004, z+h*.42), rot=Matrix.Rotation(PI/2, 4, 'X')))
    return o
@kit
def mug():            # tea, two thirds drunk
    return [lathe([(.03, 0), (.037, .003), (.041, .02), (.042, .092), (.04, .095), (.038, .092), (.037, .02), (.02, .008), (0, .008)], 'ceramic_cream', 40), tube([(.04, 0, .078), (.066, 0, .076), (.074, 0, .052), (.062, 0, .027), (.04, 0, .022)], .0055, 'ceramic_cream'), lathe([(.0372, .034), (0, .034)], 'tea', 32)]
@kit
def ashtray(): return [lathe([(.06, 0), (.068, .006), (.07, .028), (.064, .03), (.055, .012), (0, .01)], 'glass_brown', 36)]+[cyl((.02, -.01, .016), (.05, .03, .03), .004, 'paper_edge', 10), cyl((-.03, .01, .014), (.01, .028, .016), .004, 'paper_edge', 10)]
@kit
def pencil(): return [lathe([(.0036, 0), (.0036, .16), (.0005, .178)], 'plastic_red', 6, rot=Matrix.Rotation(PI/2, 4, 'Y'))]

# ------------------------------------------------ medical
@kit
def trolley():        # instrument trolley .75 x .45 x .86
    o = []; m = 'enamel_worn'
    for z in (.3, .82):
        o.append(box((0, 0, z), (.74, .44, .008), m, .002))
        for s in (-1, 1): o += [box((s*.37, 0, z+.014), (.005, .44, .035), m, .002), box((0, s*.22, z+.014), (.74, .005, .035), m, .002)]
    for x in (-1, 1):
        for y in (-1, 1):
            o += [cyl((x*.355, y*.205, .1), (x*.355, y*.205, .87), .011, 'chrome_aged', 14), box((x*.355, y*.205, .085), (.03, .022, .05), 'chrome_aged', .004), lathe([(.018, -.009), (.04, -.009), (.043, 0), (.04, .009), (.018, .009)], 'rubber_dark', 24, (x*.355+.015, y*.205, .043), rot=Matrix.Rotation(PI/2, 4, 'X')), lathe([(0, -.011), (.019, -.011), (.019, .011), (0, .011)], 'steel_worn', 16, (x*.355+.015, y*.205, .043), rot=Matrix.Rotation(PI/2, 4, 'X'))]
    o.append(tube([(-.36, -.2, .86), (-.43, -.19, .92), (-.45, 0, .93), (-.43, .19, .92), (-.36, .2, .86)], .009, 'chrome_aged')); return o
@kit
def instruments():    # kidney dish, bottles, syringe, gauze: for the trolley's top
    k = grid(36, 10, lambda u, v: (lambda a, r: Vector(((.11*r*math.cos(a)), .055*r*math.sin(a)+.035*(r*math.cos(a))**2-.02, .004+.036*max(0, (r-.72)/.28)**1.6)))(u*2*PI, .02+.98*v), 'steel_tray'); mod(k, 'WELD', merge_threshold=.0005); mod(k, 'SOLIDIFY', thickness=.0015); apply(k); o = [k]
    def bottle(x, y, r, h, m): return [lathe([(r*.92, 0), (r, .004), (r, h*.68), (r*.8, h*.78), (r*.38, h*.84), (r*.38, h*.95), (r*.46, h*.96), (r*.46, h)], m, 26, (x, y, 0)), lathe([(r*.4, 0), (r*.44, .012), (0, .014)], 'rubber_dark', 16, (x, y, h)), ]
    o += bottle(.2, .1, .03, .13, 'glass_brown')+bottle(.26, .06, .024, .1, 'glass_brown')+bottle(.27, .14, .028, .15, 'glass_window')+bottle(.14, .15, .02, .08, 'glass_brown')
    o += [cyl((-.02, -.03, .014), (.06, -.02, .016), .0065, 'glass_window', 14), cyl((-.06, -.034, .013), (-.02, -.03, .014), .003, 'steel_tray', 10), cyl((.06, -.02, .016), (.1, -.015, .017), .0006, 'steel_tray', 6), box((-.22, .08, .02), (.12, .09, .035), 'linen_stained', .012, 3, wob=.006), tube([(-.25, -.1, .004), (-.18, -.11, .006), (-.1, -.12, .004)], .0022, 'steel_tray'), tube([(-.25, -.12, .004), (-.18, -.112, .007), (-.1, -.105, .004)], .0022, 'steel_tray')]; return o
@kit
def cabinet_medical(): # .8 x .38 x 1.7, glazed doors
    o = []; m = 'enamel_worn'; W, D, H = .8, .38, 1.7
    o += [box((0, D/2-.006, H/2+.05), (W, .012, H-.1), m, .002), box((0, 0, H-.01), (W+.02, D+.02, .02), m, .004), box((0, 0, .12), (W, D, .02), m, .003)]
    for s in (-1, 1):
        o.append(box((s*(W/2-.008), 0, H/2+.05), (.016, D, H-.1), m, .003))
        for y in (-1, 1): o.append(cyl((s*.36, y*.15, 0), (s*.36, y*.15, .12), .016, m, 14, .02))
        x = s*W/4; w = W/2-.012; y = -D/2-.008
        for q in (-1, 1): o += [box((x+q*(w/2-.02), y, .92), (.04, .016, 1.5), m, .003), box((x, y, .92+q*.73), (w, .016, .04), m, .003)]
        o += [box((x, y, .5), (w, .016, .03), m, .003), box((x, y, .33), (w-.06, .006, .32), m, 0), box((x, y, 1.08), (w-.06, .003, 1.14), 'glass_dirty', 0), cyl((s*.035, y-.02, .95), (s*.035, y-.02, 1.07), .006, 'chrome_aged', 12)]
    for z in (.52, .82, 1.12, 1.4): o.append(box((0, 0, z), (W-.04, D-.05, .006), 'glass_window', .001))
    return o
@kit
def locker_bedside(): # .42 x .4 x .78
    o = [box((0, 0, .42), (.42, .4, .68), 'enamel_worn', .008), box((0, 0, .775), (.45, .43, .022), 'linoleum_top', .006)]
    for x in (-1, 1):
        for y in (-1, 1): o.append(cyl((x*.18, y*.17, 0), (x*.18, y*.17, .09), .014, 'enamel_worn', 12))
    o += [box((0, -.203, .69), (.38, .012, .13), 'enamel_worn', .004), box((0, -.203, .35), (.38, .012, .5), 'enamel_worn', .004), tube([(-.04, -.21, .69), (-.035, -.232, .69), (.035, -.232, .69), (.04, -.21, .69)], .004, 'chrome_aged'), tube([(.14, -.21, .4), (.14, -.23, .405), (.14, -.23, .475), (.14, -.21, .48)], .004, 'chrome_aged')]; return o
@kit
def oxygen_cylinder():
    return [lathe([(.09, 0), (.1, .01), (.1, 1.05), (.085, 1.14), (.05, 1.19), (.025, 1.2), (.025, 1.25)], 'paint_cylinder', 36), lathe([(.02, 0), (.024, .01), (.024, .06), (0, .065)], 'brass_aged', 16, (0, 0, 1.25)), lathe([(.03, 0), (.035, .006), (.035, .02), (0, .022)], 'brass_aged', 24, (0, -.03, 1.29), rot=Matrix.Rotation(PI/2, 4, 'X')), tube([(0, 0, 1.28), (.06, 0, 1.3), (.13, -.02, 1.2), (.15, -.03, .9), (.13, -.06, .4), (.2, -.12, .02), (.35, -.1, .012)], .006, 'rubber_dark')]
@kit
def bedpan(): return [lathe([(.1, 0), (.125, .01), (.14, .05), (.145, .075), (.15, .078), (.14, .07), (.13, .03), (.1, .008), (0, .007)], 'enamel_white', 40)]
@kit
def rail_curtain():   # ceiling rail 2.2 m along x with hangers
    return [box((0, 0, 0), (2.2, .018, .022), 'chrome_aged', .004)]+[cyl((x, 0, 0), (x, 0, .62), .006, 'chrome_aged', 10) for x in (-1, 0, 1)]
@kit
def bench_ward():     # slatted corridor bench 1.5 m
    o = []
    for i in range(4): o.append(box((0, -.17+i*.105, .44), (1.5, .085, .022), 'wood_bench', .006, 3, wob=.001))
    for i in range(3): o.append(box((0, .225+i*.02, .56+i*.12), (1.5, .02, .085), 'wood_bench', .006, 3, wob=.001))
    for s in (-1, 1):
        x = s*.62; o += [tube([(x, -.2, .425), (x, 0, .425), (x, .18, .43), (x, .235, .5), (x, .285, .86)], .012, 'iron_dark'), tube([(x, -.17, .42), (x, -.19, .2), (x, -.21, .0)], .012, 'iron_dark'), tube([(x, .18, .42), (x, .2, .2), (x, .24, .0)], .012, 'iron_dark'), cyl((x, -.19, .16), (x, .2, .16), .008, 'iron_dark')]
    return o
@kit
def sign_plate(): return [box((0, 0, 0), (.36, .012, .13), 'sign_enamel', .003)]+[lathe([(.006, 0), (.005, .003), (0, .004)], 'steel_worn', 10, (s*.165, -.006, 0), rot=Matrix.Rotation(PI/2, 4, 'X')) for s in (-1, 1)]
@kit
def map_frame():      # 1.3 x .86 sheet, centred
    o = [box((0, .01, 0), (1.34, .02, .9), 'wood_bench', .002)]
    for s in (-1, 1): o += [box((s*.68, -.006, 0), (.06, .04, .98), 'wood_bench', .008, 3), box((0, -.006, s*.46), (1.42, .04, .06), 'wood_bench', .008, 3)]
    return o
@kit
def plaster_rubble():
    o = []
    for i in range(46):
        r = abs(rnd.gauss(0, .22)); a = rnd.uniform(0, 6.28); s = rnd.uniform(.008, .055)*(1-r*.9 if r < .8 else .3); s = max(.006, s)
        o.append(box((r*math.cos(a), r*math.sin(a), s*.22), (s*rnd.uniform(.8, 1.8), s*rnd.uniform(.7, 1.4), s*.45), 'plaster_chunk', s*.08, 1, Matrix.Rotation(rnd.uniform(0, 6), 4, 'Z') @ Matrix.Rotation(rnd.uniform(-.4, .4), 4, 'X'), wob=s*.25))
    return o

# ------------------------------------------------ outdoors, kitchen
@kit
def rowboat():        # 3.4 m clinker boat, bow +x
    L, n, st = 3.4, 34, 7; o = []
    def hull(u, s):   # u 0 stern..1 bow, s 0 keel..1 gunwale
        b = .62*(math.sin(min(1, (u*.86+.2))*PI*.5+0)*(1-max(0, u-.45)**2.0*3.25)) if u < 1 else 0; b = max(0, b); z = -.02+.1*u**3+(.40+.16*u*u+.05*(1-u)**2)*s**1.25; y = b*(s**.5)*(1-.06*(1-s)); return Vector(((u-.5)*L+.06*s*u, y, z))
    for side in (-1, 1):
        for k in range(st):
            def f(u, v, k=k):
                s = (k+v*1.12)/st; p = hull(u, min(1, s)); p.y = (p.y+.012*(1-v)*(1 if p.y > .01 else 0))*side; return p
            g = grid(n, 2, f, 'paint_boat', .011); o.append(g)
        o.append(tube([hull(i/12, 1)*1+Vector((0, 0, 0)) if side > 0 else Vector((hull(i/12, 1).x, -hull(i/12, 1).y, hull(i/12, 1).z)) for i in range(13)], .017, 'wood_boat'))
    tr = grid(10, 6, lambda u, v: (lambda p: Vector((p.x, p.y*(2*u-1), p.z)))(hull(0, v)), 'paint_boat', .03); o.append(tr)
    for u in (.2, .5, .76): p = hull(u, .68); o.append(box((p.x, 0, p.z), (.2, p.y*2, .026), 'wood_boat', .006))
    for i in range(9): u = .1+i*.095; o += [tube([Vector((hull(u, s).x, sd*(hull(u, s).y-.012), hull(u, s).z+.006)) for s in (.0, .2, .45, .7, .96)], .011, 'wood_boat', 6) for sd in (-1, 1)]
    o.append(box((0, 0, .0), (2.9, .05, .05), 'wood_boat', .01)); o.append(tube([hull(1, s)+Vector((.015, 0, 0)) for s in (0, .3, .6, 1)], .022, 'wood_boat'))
    for s in (-1, 1): o += [cyl((-1.25, s*.2, .33), (.35, s*.14, .36), .019, 'wood_boat', 14), box((.55, s*.13, .364), (.46, .13, .012), 'wood_boat', .005, 3)]
    return o
@kit
def counter():        # kitchen run 2.0 x .6 x .9 with an enamel sink; wall at +y
    # the worktop is cut out round the bowl, and the carcass is hollow under it
    hx, hy, hw, hd = .45, -.01, .47, .37; o = [box((0, .02, .05), (1.96, .5, .1), 'paint_cabinet', .003)]; n = 4
    for x0, x1, y0, y1 in ((-1.02, hx-hw/2, -.32, .32), (hx+hw/2, 1.02, -.32, .32), (hx-hw/2, hx+hw/2, hy+hd/2, .32), (hx-hw/2, hx+hw/2, -.32, hy-hd/2)): o.append(box(((x0+x1)/2, (y0+y1)/2, .88), (x1-x0, y1-y0, .045), 'wood_counter', .0015))
    o += [box((0, .01, .395), (2.0, .56, .6), 'paint_cabinet', .003), box((0, -.262, .78), (2.0, .016, .17), 'paint_cabinet', .002), box((0, .282, .78), (2.0, .016, .17), 'paint_cabinet', .002)]+[box((s*.992, .01, .78), (.016, .56, .17), 'paint_cabinet', .002) for s in (-1, 1)]
    for i in range(n):
        x = -.75+i*.5; o += [box((x, -.282, .73), (.47, .02, .16), 'paint_cabinet', .004), lathe([(.006, 0), (.006, .012), (.015, .018), (.014, .028), (0, .031)], 'brass_aged', 18, (x, -.292, .73), rot=Matrix.Rotation(PI/2, 4, 'X'))]
        o += [box((x, -.28, .37), (.47, .012, .52), 'paint_cabinet', .002)]
        for s in (-1, 1): o += [box((x+s*.21, -.288, .37), (.05, .014, .52), 'paint_cabinet', .003), box((x, -.288, .37+s*.235), (.47, .014, .05), 'paint_cabinet', .003)]
        o.append(lathe([(.006, 0), (.006, .012), (.015, .018), (.014, .028), (0, .031)], 'brass_aged', 18, (x+(.19 if i % 2 == 0 else -.19), -.295, .5), rot=Matrix.Rotation(PI/2, 4, 'X')))
    s = basin(.52, .42, .18, .925, 'enamel_white')
    for x in s: x.location.x += .45; x.location.y -= .01
    o += s; t = tap(.45, .22, .9, 1.3); o += t; return o
@kit
def shelf_wall():     # 1.1 x .2 board on iron brackets
    return [box((0, 0, 0), (1.1, .2, .026), 'wood_trim', .005, 3, wob=.0015)]+[x for s in (-1, 1) for x in (tube([(s*.4, .09, -.17), (s*.4, .03, -.12), (s*.4, -.07, -.017)], .006, 'iron_dark'), box((s*.4, .095, -.1), (.02, .006, .2), 'iron_dark', .002))]
@kit
def firewood():       # split logs, stacked, 1.4 wide
    o = []
    for r in range(6):
        for i in range(10-(r % 2)):
            x = -.65+i*.142+(r % 2)*.07+rnd.uniform(-.012, .012); rr = rnd.uniform(.055, .076); c = rnd.random() < .55; a = rnd.uniform(0, 6); seg = 14
            bm = bmesh.new(); P = [Vector((math.cos(k/seg*(PI if c else 2*PI))*rr, math.sin(k/seg*(PI if c else 2*PI))*rr)) for k in range(seg+(1 if c else 0))]; rs = []
            for y in (-.18, .18): rs.append([bm.verts.new((p.x, y+rnd.uniform(-.004, .004), p.y)) for p in P])
            N = len(P); f1 = []; 
            for k in range(N if not c else N-1): f1.append(bm.faces.new((rs[0][k], rs[0][(k+1) % N], rs[1][(k+1) % N], rs[1][k])))
            cut = [bm.faces.new(rs[0]), bm.faces.new(rs[1][::-1])]
            if c: cut.append(bm.faces.new((rs[0][-1], rs[0][0], rs[1][0], rs[1][-1])))
            for f in cut: f.material_index = 1
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('w'); bm.to_mesh(me); bm.free(); ob = add(me, 'bark_log', smooth=40); me.materials.append(mat('wood_cut')); ob.matrix_world = Matrix.Translation((x, rnd.uniform(-.03, .03), .07+r*.118)) @ Matrix.Rotation(a, 4, 'Y'); o.append(ob)
    return o

exec(compile(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'kit_refinement.py'), encoding='utf8').read(), 'kit_refinement.py', 'exec'))

for n, f in K.items():
    if ONLY and n not in ONLY: continue
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.frame_end = 100
    try:
        o = finish(n, f()); t = sum(len(p.vertices)-2 for p in o.data.polygons); sel(o)
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{n}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, axis_forward='-Z', axis_up='Y', mesh_smooth_type='OFF', add_leaf_bones=False, bake_anim=False)
        print('KIT', n, t, [round(x, 2) for x in o.dimensions], [m.name for m in o.data.materials])
    except Exception as e:
        import traceback; traceback.print_exc(); print('KITFAIL', n, e)
