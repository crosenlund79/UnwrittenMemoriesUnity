"""Turns the needle-by-needle scanned firs (Poly Haven, CC0) into game trees:
needles are clustered per branch, the fullest branches are baked to an atlas, and every branch is
rebuilt as bent cards that follow its real droop, on the scanned trunk. LOD0-2 + a billboard LOD3.
usage: blender -b -P build_conifers.py -- <ph models dir> <out dir> <asset> <prefix>"""
import bpy, sys, os, numpy as np
from mathutils import kdtree, Vector
src, out, asset, prefix = sys.argv[sys.argv.index('--')+1:][:4]
os.makedirs(out, exist_ok=True)
rng = np.random.default_rng(4711)
TILES = 8; TW, TH = 1024, 512            # branch tiles, 2 x 4 in a 2048 x 2048 atlas

def islands(nv, tri):
    lab = np.arange(nv, dtype=np.int64); e = np.concatenate([tri[:, [0, 1]], tri[:, [1, 2]]])
    while True:
        m = np.minimum(lab[e[:, 0]], lab[e[:, 1]]); l2 = lab.copy()
        np.minimum.at(l2, e[:, 0], m); np.minimum.at(l2, e[:, 1], m); l2 = l2[l2]; l2 = l2[l2]
        if (l2 == lab).all(): return lab
        lab = l2

class Tri:
    """one material's triangles: positions, uvs, normals per corner, island ids"""
    def __init__(s, me, co, t, loops, uv, nr, sel):
        s.v = t[sel]; s.uv = uv[loops[sel]]; s.n = nr[loops[sel]]; s.co = co
        u, inv = np.unique(s.v, return_inverse=True); inv = inv.reshape(-1, 3)
        l = islands(len(u), inv)[inv[:, 0]]; _, s.isl = np.unique(l, return_inverse=True)
        s.p = co[s.v]; s.c = s.p.mean(1)

def load(o):
    me = o.data; me.calc_loop_triangles(); n = len(me.loop_triangles)
    t = np.empty(n*3, np.int32); me.loop_triangles.foreach_get('vertices', t); t = t.reshape(-1, 3)
    lp = np.empty(n*3, np.int32); me.loop_triangles.foreach_get('loops', lp); lp = lp.reshape(-1, 3)
    mi = np.empty(n, np.int32); me.loop_triangles.foreach_get('material_index', mi)
    co = np.empty(len(me.vertices)*3, np.float32); me.vertices.foreach_get('co', co); co = co.reshape(-1, 3)
    uv = np.empty(len(me.loops)*2, np.float32); me.uv_layers[0].data.foreach_get('uv', uv); uv = uv.reshape(-1, 2)
    nr = np.empty(len(me.loops)*3, np.float32); me.corner_normals.foreach_get('vector', nr); nr = nr.reshape(-1, 3)
    return {m.name: Tri(me, co, t, lp, uv, nr, mi == k) for k, m in enumerate(me.materials)}

def mesh(name, P, UV, mats, mi, N=None, col=None):
    """P (n,3,3) triangles -> object; welded by position+uv"""
    me = bpy.data.meshes.new(name); n = len(P)
    key = np.round(np.concatenate([P.reshape(-1, 3), UV.reshape(-1, 2)], 1), 5)
    _, first, inv = np.unique(key, axis=0, return_index=True, return_inverse=True); inv = inv.ravel()
    me.vertices.add(len(first)); me.vertices.foreach_set('co', P.reshape(-1, 3)[first].ravel())
    me.loops.add(n*3); me.loops.foreach_set('vertex_index', inv.astype(np.int32))
    me.polygons.add(n); me.polygons.foreach_set('loop_start', np.arange(0, n*3, 3, dtype=np.int32))
    me.polygons.foreach_set('material_index', mi.astype(np.int32)); me.polygons.foreach_set('use_smooth', np.ones(n, bool))
    me.uv_layers.new(name='UVMap').data.foreach_set('uv', UV.reshape(-1, 2).astype(np.float32).ravel())
    if col is not None:
        a = me.color_attributes.new('Wind', 'FLOAT_COLOR', 'CORNER')
        a.data.foreach_set('color', np.concatenate([col.reshape(-1, 3), np.ones((n*3, 1))], 1).astype(np.float32).ravel())
    for m in mats: me.materials.append(m)
    me.update(); me.validate()
    if N is not None:
        v = np.empty(len(me.loops), np.int32); me.loops.foreach_get('vertex_index', v)
        me.normals_split_custom_set(N.reshape(-1, 3).tolist())
    o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o

def emission(name, tex=None, alpha=None, normal=False, flat=None):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    o = nt.nodes.new('ShaderNodeOutputMaterial'); e = nt.nodes.new('ShaderNodeEmission'); nt.links.new(e.outputs[0], o.inputs[0])
    if normal:
        g = nt.nodes.new('ShaderNodeNewGeometry'); f = nt.nodes.new('ShaderNodeVectorMath'); f.operation = 'MULTIPLY_ADD'
        f.inputs[1].default_value = (.5,)*3; f.inputs[2].default_value = (.5,)*3
        nt.links.new(g.outputs['Normal'], f.inputs[0]); nt.links.new(f.outputs[0], e.inputs[0])
    elif tex:
        i = nt.nodes.new('ShaderNodeTexImage'); i.image = tex; nt.links.new(i.outputs[0], e.inputs[0])
    return m

def render(objs, w, h, width, path, cam_loc, cam_rot):
    sc = bpy.context.scene
    for o in bpy.data.objects: o.hide_render = o not in objs
    cam = bpy.data.objects.get('BakeCam')
    if not cam:
        cam = bpy.data.objects.new('BakeCam', bpy.data.cameras.new('BakeCam')); sc.collection.objects.link(cam)
    cam.hide_render = False; cam.data.type = 'ORTHO'; cam.data.ortho_scale = width; cam.data.clip_end = 500
    cam.location = cam_loc; cam.rotation_euler = cam_rot; sc.camera = cam
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 24; sc.cycles.use_denoising = False; sc.cycles.max_bounces = 0
    sc.render.film_transparent = True; sc.render.resolution_x = w; sc.render.resolution_y = h; sc.render.resolution_percentage = 100
    sc.view_settings.view_transform = 'Raw' if path.endswith('_n.png') else 'Standard'
    sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'; sc.render.filepath = path
    bpy.ops.render.render(write_still=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=f'{src}/{asset}/{asset}.gltf')
trees = sorted([o for o in bpy.data.objects if o.type == 'MESH'], key=lambda o: o.name)
def is_twig(n): return 'twig' in n
def is_branch(n): return n.endswith('bark') or n.endswith('branches')
images = {m.name: next((n.image for n in m.node_tree.nodes if n.type == 'TEX_IMAGE' and ('diff' in n.image.name)), None) for m in bpy.data.materials if m.use_nodes}
bake_col = {n: emission('c_'+n, tex=i) for n, i in images.items()}
bake_nrm = emission('n_all', normal=True)

all_br = []; data = []
for ti, o in enumerate(trees):
    parts = load(o); o.hide_render = True
    tw = next(v for k, v in parts.items() if is_twig(k)); br = next(v for k, v in parts.items() if is_branch(k))
    # primary branches: long bark islands
    prim = []
    for i in range(br.isl.max()+1):
        p = br.p[br.isl == i].reshape(-1, 3); r = np.hypot(p[:, 0], p[:, 1]); a, b = p[r.argmin()], p[r.argmax()]
        L = np.linalg.norm(b-a)
        if L > (.1 if asset == 'fir_sapling' else .3 if 'sapling' in asset else .5): prim.append((a, b, L, p))
    kd = kdtree.KDTree(sum(len(range(0, len(q[3]), 6)) for q in prim)); ids = []
    for i, q in enumerate(prim):
        for p in q[3][::6]: kd.insert(Vector(p), len(ids)); ids.append(i)
    kd.balance()
    nisl = tw.isl.max()+1; cnt = np.bincount(tw.isl); ic = np.stack([np.bincount(tw.isl, tw.c[:, k])/cnt for k in range(3)], 1)
    own = np.array([ids[kd.find(Vector(c))[1]] for c in ic])
    cen = {}
    order = np.argsort(own); bounds = np.searchsorted(own[order], np.arange(len(prim)+1))
    branches = []
    for i, (a, b, L, p) in enumerate(prim):
        isl = order[bounds[i]:bounds[i+1]]
        if len(isl) < 40: continue
        c = ic[isl]; x = c.mean(0)-a; x /= np.linalg.norm(x); y = np.cross([0, 0, 1], x); y /= np.linalg.norm(y); z = np.cross(x, y)
        q = (c-a) @ np.stack([x, y, z], 1)
        lo, hi = np.percentile(q[:, 0], [2, 98.5]); w = np.percentile(np.abs(q[:, 1]), 98)*2.1
        xs = np.linspace(lo, hi, 5); zs = [np.median(q[np.abs(q[:, 0]-s) < (hi-lo)/6, 2]) if (np.abs(q[:, 0]-s) < (hi-lo)/6).sum() > 5 else 0 for s in xs]
        branches.append(dict(tree=ti, a=a, x=x, y=y, z=z, lo=lo, hi=hi, w=w, xs=xs, zs=np.array(zs), n=len(isl), isl=isl))
    data.append((o, parts, tw, br, branches)); all_br += branches
    print('TREE', o.name, 'primaries', len(prim), 'branches', len(branches))

# ---- bake the best-filled branches, spread over sizes
score = lambda b: b['n']/max(.2, (b['hi']-b['lo'])*b['w'])
q60 = np.quantile([b['hi']-b['lo'] for b in all_br], .6)
pool = sorted([b for b in all_br if b['hi']-b['lo'] > q60 and .28 < b['w']/(b['hi']-b['lo']) < 1.1], key=score, reverse=True)[:max(TILES*2, len(all_br)//10)]
pool.sort(key=lambda b: b['hi']-b['lo']); pick = [pool[int(k)] for k in np.linspace(0, len(pool)-1, TILES)]
for k, b in enumerate(pick):
    o, parts, tw, br, _ = data[b['tree']]
    sel = np.isin(tw.isl, b['isl']); R = np.stack([b['x'], b['y'], b['z']], 1)
    P = (tw.p[sel]-b['a']) @ R
    ob = mesh(f'tile{k}', P, tw.uv[sel], [bake_col[next(n for n in parts if is_twig(n))]], np.zeros(len(P)))
    near = np.linalg.norm(br.c-b['a'], axis=1) < b['hi']*1.2
    Pb = (br.p[near]-b['a']) @ R; keep = (np.abs(Pb.mean(1)[:, 1]) < b['w']*.5) & (Pb.mean(1)[:, 0] > b['lo']) & (np.abs(Pb.mean(1)[:, 2]) < .3)
    obs = [ob]
    if keep.any(): obs.append(mesh(f'tileb{k}', Pb[keep], br.uv[near][keep], [bake_col[next(n for n in parts if is_branch(n))]], np.zeros(keep.sum())))
    L = b['hi']-b['lo']
    for s in obs: s.scale = (TW/L/1000, TH/b['w']/1000, 1)     # normalised to the tile
    loc = ((b['lo']+L/2)*TW/L/1000, 0, 20)
    render(obs, TW, TH, TW/1000, f'{out}/tile{k}.png', loc, (0, 0, 0))
    for s in obs:
        for m in range(len(s.data.materials)): s.data.materials[m] = bake_nrm
    render(obs, TW, TH, TW/1000, f'{out}/tile{k}_n.png', loc, (0, 0, 0))
    for s in obs: bpy.data.objects.remove(s)

# ---- billboards: each whole tree from two sides
for ti, (o, parts, tw, br, _) in enumerate(data):
    H = o.dimensions.z*1.02; o.location = (0, 0, 0)
    saved = [m for m in o.data.materials]
    for a in range(2):
        rot = (np.pi/2, 0, a*np.pi/2); loc = (0, -40, H/2) if a == 0 else (40, 0, H/2)
        for i, m in enumerate(saved): o.data.materials[i] = bake_col[m.name]
        render([o], 512, 1024, H, f'{out}/bb{ti}_{a}.png', loc, rot)
        for i, m in enumerate(saved): o.data.materials[i] = bake_nrm
        render([o], 512, 1024, H, f'{out}/bb{ti}_{a}_n.png', loc, rot)
    for i, m in enumerate(saved): o.data.materials[i] = m
    o['bbH'] = H

# ---- rebuild
M = {n: bpy.data.materials.new(f'{prefix}_{n}') for n in ('bark', 'cards', 'billboard')}
trunk_mats = {}
def tmat(n):
    if n not in trunk_mats: trunk_mats[n] = bpy.data.materials.new(n)
    return trunk_mats[n]

def cards(branches, crown_c, crown_r, H, nx, planes, keep, grow):
    P, UV, N, C = [], [], [], []
    if keep < 1:
        o_ = sorted(branches, key=lambda b: -(b['hi']-b['lo'])*b['w']*rng.uniform(.5, 1)); branches = o_[:max(8, int(len(o_)*keep))]
    for b in branches:
        k = rng.integers(TILES); flip = rng.random() < .5; L = (b['hi']-b['lo'])*grow; W = b['w']*grow; ph = rng.random()
        s = np.linspace(0, 1, nx+1); zc = np.interp(s, np.linspace(0, 1, 5), b['zs'])
        u0, v0 = (k % 2)*.5, 1-(k//2+1)*.25
        for ang in planes:
            ca, sa = np.cos(ang), np.sin(ang); t = np.array([-1, 0, 1.])
            fold = -.16*W if len(planes) == 1 else -.08*W
            X = b['lo']+s*L
            G = np.zeros((nx+1, 3, 3)); Y = t*W/2*1.0
            G[..., 0] = X[:, None]; G[..., 1] = (Y*ca)[None]; G[..., 2] = zc[:, None] + (Y*sa)[None] + (np.abs(t)*fold)[None]
            V = b['a'] + G[..., :1]*b['x'] + G[..., 1:2]*b['y'] + G[..., 2:]*b['z']
            uv = np.zeros((nx+1, 3, 2)); uv[..., 0] = u0+.5*(.002+.996*s)[:, None]; vv = (t+1)/2; vv = 1-vv if flip else vv; uv[..., 1] = v0+.25*(.004+.992*vv)[None]
            # crown-shaped shading normals: soft volume instead of flat cards
            d = V-(crown_c*np.array([1, 1, 0])+V*np.array([0, 0, 1])); d[..., 2] = np.linalg.norm(d[..., :2], axis=-1)*.75+.15
            n = d/np.linalg.norm(d, axis=-1, keepdims=True)
            w = np.zeros((nx+1, 3, 3)); w[..., 0] = ph; w[..., 1] = (s**1.5)[:, None]; w[..., 2] = np.clip(V[..., 2]/H, 0, 1)
            for i in range(nx):
                for j in range(2):
                    for q in ((0, 0), (1, 0), (1, 1)), ((0, 0), (1, 1), (0, 1)):
                        idx = [(i+a, j+c) for a, c in q]
                        P.append([V[e] for e in idx]); UV.append([uv[e] for e in idx]); N.append([n[e] for e in idx]); C.append([w[e] for e in idx])
    return map(np.array, (P, UV, N, C))

def solid(parts, H, ratio, names):
    obs = []
    for n in names:
        t = parts[n]; w = np.zeros((len(t.p), 3, 3)); w[..., 2] = np.clip(t.p[..., 2]/H, 0, 1)
        ob = mesh('s', t.p, t.uv, [tmat(n)], np.zeros(len(t.p)), N=None, col=w)
        if ratio < 1:
            m = ob.modifiers.new('d', 'DECIMATE'); m.ratio = ratio if 'trunk' in n or is_branch(n) else max(ratio, .3); bpy.context.view_layer.objects.active = ob
            for x in bpy.data.objects: x.select_set(x == ob)
            bpy.ops.object.modifier_apply(modifier='d')
        obs.append(ob)
    return obs

def join(name, obs):
    for x in bpy.data.objects: x.select_set(x in obs)
    bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); obs[0].name = name; obs[0].data.name = name; return obs[0]

nt = len(data)
for ti, (o, parts, tw, br, branches) in enumerate(data):
    H = float(o['bbH']); r = max(o.dimensions.x, o.dimensions.y)/2; cc = tw.c.mean(0)
    letter = 'abc'[ti]; final = []
    others = [n for n in parts if not is_twig(n)]
    big = [n for n in others if 'trunk' in n or 'sapling' in n and is_branch(n)]
    specs = [(0, 4, (.45, -.45), 1, 1.0, .22, others), (1, 3, (0,), 1, 1.06, .06, [n for n in others if 'dead' not in n]), (2, 1, (0,), .45, 1.45, .015, big)]
    for lod, nx, pl, keep, grow, ratio, names in specs:
        P, UV, N, C = cards(branches, cc, r, H, nx, pl, keep, grow)
        ob = mesh('cards', P, UV, [M['cards']], np.zeros(len(P)), N=N, col=C)
        final.append(join(f'{prefix}_{letter}_LOD{lod}', [ob]+solid(parts, H, ratio, names)))
    P, UV, N, C = [], [], [], []; W = H/2
    for a in range(2):
        ax = np.array([1, 0, 0.]) if a == 0 else np.array([0, 1, 0.]); nn = np.array([0, -.8, .6]) if a == 0 else np.array([.8, 0, .6])
        col = ti*2+a; u0, u1 = col/(nt*2), (col+1)/(nt*2)
        c = [-ax*W/2, ax*W/2, ax*W/2+[0, 0, H], -ax*W/2+[0, 0, H]]; uv = [(u0, 0), (u1, 0), (u1, 1), (u0, 1)]
        for q in ((0, 1, 2), (0, 2, 3)):
            P.append([c[i] for i in q]); UV.append([uv[i] for i in q]); N.append([nn]*3); C.append([[0, 0, uv[i][1]] for i in q])
    P, UV, N, C = map(np.array, (P, UV, N, C))
    final.append(mesh(f'{prefix}_{letter}_LOD3', P, UV, [M['billboard']], np.zeros(len(P)), N=N, col=C))
    for x in bpy.data.objects: x.select_set(x in final)
    for f in final: print('OUT', f.name, sum(len(p.vertices)-2 for p in f.data.polygons), [m.name for m in f.data.materials])
    bpy.ops.export_scene.fbx(filepath=f'{out}/{prefix}_{letter}.fbx', use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, axis_forward='-Z', axis_up='Y', colors_type='LINEAR', mesh_smooth_type='OFF', add_leaf_bones=False)
