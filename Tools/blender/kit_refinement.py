# U004-R1 props. Executed by build_kit.py inside its own namespace (box, lathe, cyl, tube, grid, cloth, finish, @kit).
def shell(prof, m, seg=40, thick=.0015, **k):
    """a lathe with its end caps off: shades, skirts"""
    o = lathe(prof, m, seg, **k); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if len(f.verts) > 4], context='FACES_ONLY'); bm.to_mesh(o.data); bm.free(); mod(o, 'SOLIDIFY', thickness=thick, offset=0); return apply(o)
def blob(c, r, rot=None):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=4, radius=1); me = bpy.data.meshes.new('s'); bm.to_mesh(me); bm.free(); o = add(me, 'x', smooth=180); r = r if isinstance(r, tuple) else (r, r, r)
    o.matrix_world = Matrix.Translation(c) @ (rot or Matrix()) @ Matrix.Diagonal((*r, 1)); return o
def paint(o, m): o.data.materials.clear(); o.data.materials.append(mat(m)); return o
def fuse(parts, m, vox=.006, fur=0, seed=1, length=.009):
    """one sewn skin over several balls; short pile stands on it"""
    for p in parts: sel(p); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    sel(*parts)
    if len(parts) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; mod(o, 'REMESH', mode='VOXEL', voxel_size=vox); mod(o, 'SMOOTH', factor=.6, iterations=5); apply(o); paint(o, m); o['ang'] = 180
    for p in o.data.polygons: p.use_smooth = True; p.material_index = 0
    for v in o.data.vertices: v.co += v.normal*noise.noise(v.co*38+Vector((seed, 0, 0)))*.0022
    if not fur: return [o]
    r = random.Random(seed); P = list(o.data.polygons); bm = bmesh.new()
    for p in r.choices(P, weights=[p.area for p in P], k=fur):
        n = p.normal.copy(); t = n.orthogonal().normalized(); t.rotate(Matrix.Rotation(r.uniform(0, 6.28), 3, n)); d = (n+t*r.uniform(-.5, .5)+Vector((0, 0, -.35))).normalized()*length*r.uniform(.6, 1.25); s = n.cross(t)*.0011; c = p.center-n*.001
        bm.faces.new([bm.verts.new(c-s), bm.verts.new(c+s), bm.verts.new(c+d)])
    me = bpy.data.meshes.new('fur'); bm.to_mesh(me); bm.free(); return [o, add(me, m, smooth=180)]

# ------------------------------------------------ the stove in the living room
@kit
def stove_cast():     # Norwegian cast-iron stove .62 x .44 x .80, flue collar on top at y .09
    m = 'cast_iron'; o = []; W, D, z0, z1 = .56, .38, .17, .74
    o += [box((0, 0, z0+.015), (W+.03, D+.03, .03), m, .008, 3), box((0, 0, z1+.016), (W+.08, D+.07, .032), m, .012, 4), box((0, 0, z1-.01), (W+.04, D+.035, .02), m, .006, 3), box((0, D/2-.012, (z0+z1)/2), (W, .024, z1-z0), m, .004)]
    for s in (-1, 1):
        o.append(box((s*(W/2-.012), 0, (z0+z1)/2), (.024, D, z1-z0), m, .004)); x = s*(W/2+.003)     # side plates with a raised field and ribs
        for dy, dz, sy, sz in ((0, .2, D-.08, .016), (0, -.2, D-.08, .016), (D/2-.05, 0, .016, .4), (-D/2+.05, 0, .016, .4)): o.append(box((x, dy, (z0+z1)/2+dz), (.012, sy, sz), m, .004, 3))
        for k in range(5): o.append(box((x, (k-2)*.045, (z0+z1)/2), (.01, .012, .3-.05*abs(k-2)), m, .004, 3))
        for y in (-1, 1):
            o.append(tube([(s*(W/2-.05), y*(D/2-.05), z0+.01), (s*(W/2-.01), y*(D/2-.02), z0-.05), (s*(W/2), y*(D/2-.005), .06), (s*(W/2+.03), y*(D/2+.015), .012)], .017, m, 14))
            o.append(lathe([(0, 0), (.026, 0), (.028, .008), (.018, .018), (0, .02)], m, 18, (s*(W/2+.032), y*(D/2+.017), 0)))
    f = -D/2-.004
    for s in (-1, 1): o.append(box((s*(W/2-.035), f+.012, (z0+z1)/2), (.07, .026, z1-z0), m, .004))
    o += [box((0, f+.012, z0+.05), (W, .026, .1), m, .004), box((0, f+.012, z1-.03), (W, .026, .06), m, .004)]
    dz0, dz1, dw = z0+.105, z1-.065, .40                                                         # the door: frame, glass, two bars
    for s in (-1, 1): o.append(box((s*(dw/2-.02), f-.012, (dz0+dz1)/2), (.045, .03, dz1-dz0), m, .006, 3))
    o += [box((0, f-.012, dz0+.022), (dw, .03, .045), m, .006, 3), box((0, f-.012, dz1-.022), (dw, .03, .045), m, .006, 3), box((0, f-.004, (dz0+dz1)/2), (dw-.07, .004, dz1-dz0-.07), 'glass_stove', 0)]
    for x in (-.055, .055): o.append(box((x, f-.016, (dz0+dz1)/2), (.011, .014, dz1-dz0-.08), m, .003, 3))
    for z in (dz0+.06, dz1-.06): o.append(cyl((-dw/2-.012, f-.016, z-.028), (-dw/2-.012, f-.016, z+.028), .011, m, 14))
    o += [cyl((dw/2-.012, f-.02, .46), (dw/2-.012, f-.055, .46), .007, 'steel_worn', 12), tube([(dw/2-.012, f-.055, .46), (dw/2-.01, f-.066, .44), (dw/2-.01, f-.068, .37)], .006, 'steel_worn')]
    for k in range(9): o.append(lathe([(.0085, 0), (.0115, .003), (.0085, .006)], 'steel_worn', 14, (dw/2-.01, f-.068, .365+k*.007)))      # sprung handle
    o += [box((0, f-.05, z0+.06), (.44, .1, .016), m, .006, 3), lathe([(.03, 0), (.032, .005), (.012, .009), (.012, .02), (0, .022)], 'steel_worn', 24, (0, f, z0+.083), rot=Matrix.Rotation(PI/2, 4, 'X'))]
    o += [lathe([(.095, 0), (.095, .012), (.082, .016), (.082, .05)], m, 32, (0, .09, z1+.03))]
    for s in (-1, 1): o.append(box((s*(W/2-.045), 0, .42), (.035, D-.07, .42), 'firebrick', .003))
    o += [box((0, D/2-.045, .44), (W-.06, .035, .46), 'firebrick', .003), box((0, 0, z0+.065), (W-.06, D-.06, .05), 'firebrick', .003), box((0, 0, z1-.05), (W-.06, D-.06, .02), 'void_black', 0)]
    return o
@kit
def stove_fire():     # what burns in it: same origin
    r = random.Random(4); o = []
    for i in range(46):
        s = r.uniform(.012, .028); o.append(box((r.gauss(0, .075), r.uniform(-.1, .07), .262+r.uniform(0, .018)), (s*1.3, s, s*.7), 'ember' if r.random() < .6 else 'charred', s*.2, 1, Matrix.Rotation(r.uniform(0, 6), 4, 'Z') @ Matrix.Rotation(r.uniform(-.5, .5), 4, 'X'), wob=s*.2))
    for a, b, q in (((-.17, -.03, .30), (.15, .02, .315), .035), ((-.12, .05, .315), (.18, -.05, .335), .03), ((-.09, -.07, .36), (.1, .07, .375), .028)):
        c = cyl(a, b, q, 'charred', 18); c.data.materials.append(mat('ember'))
        bm = bmesh.new(); bm.from_mesh(c.data); bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > .05], cuts=14); bm.to_mesh(c.data); bm.free()
        for p in c.data.polygons: p.material_index = 1 if noise.noise(p.center*34+Vector((q*90, 0, 0))) > .17 else 0
        o.append(c)
    for i, (x, y, h, w) in enumerate(((-.085, .0, .15, .032), (-.02, .03, .2, .036), (.05, -.01, .16, .03), (.1, .03, .11, .024), (-.13, .03, .09, .02), (.015, -.04, .1, .022))):
        g = grid(8, 12, lambda u, v: Vector((x+(u-.5)*2*w*math.sin(min(1, v*.82+.18)*PI)**.8*(1-v*.55)+.014*math.sin(v*5+i*2)*v, y+.012*math.sin(u*PI)+.01*math.sin(v*4+i), .325+h*v)), 'flame_low'); g['ang'] = 180; o.append(g)
    return o

# ------------------------------------------------ what people wear on their feet
def shoe(side, L, W, m, sole, lining, kind, at, yaw=0):
    """t runs heel 0 .. toe 1 along -y"""
    slip = kind == 'slipper'; sh = .012 if slip else .022; t0 = .46 if slip else .50
    def hw(t): return W/2*max(0, 1-abs(2*t-1)**(3.2 if t > .5 else 4))**.5*(.74+.26*math.sin(min(1, t*1.45)*PI/2)**2) if 0 < t < 1 else 0
    def cx(t): return side*(.010*math.sin(t*PI)-.016*max(0, t-.55)*1.6)
    def y(t): return L*(.5-t)
    def hh(t): return (.055 if slip else .062)*(1-((t-t0)/(1-t0))**2.4*.62) if t >= t0 else 0
    o = []; n = 30; T = lambda i: .5-.5*math.cos(i/n*PI)
    def slab(z, s, mm, th):
        ring = [(cx(T(i))+hw(T(i))*s, y(T(i))) for i in range(n+1)]+[(cx(T(i))-hw(T(i))*s, y(T(i))) for i in range(n-1, 0, -1)]; bm = bmesh.new(); A = [bm.verts.new((a, b, z)) for a, b in ring]; B = [bm.verts.new((a, b, z+th)) for a, b in ring]
        bm.faces.new(A[::-1]); bm.faces.new(B)
        for i in range(len(ring)): j = (i+1) % len(ring); bm.faces.new((A[i], A[j], B[j], B[i]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('s'); bm.to_mesh(me); bm.free(); return add(me, mm, smooth=40)
    s1 = slab(0, 1.05, sole, sh)
    if not slip:                                                              # a separate heel
        for v in s1.data.vertices:
            if v.co.z < .001 and .28 < .5-v.co.y/L < .42: v.co.z = .011
    o.append(s1); o.append(slab(sh, .97, lining, .006))
    cap = grid(22, 16, lambda u, v: (lambda t, k: Vector((cx(t)+hw(t)*k*1.02, y(t), sh-.002+hh(t)*(1-abs(k)**2.6)**.75)))(t0+(1-t0)*(v*.998), 2*u-1), m); o.append(cap)
    top = (lambda t: .030) if slip else (lambda t: .046+.016*(1-min(1, t/.28)))
    def wall(u, v):
        a = 2*u-1; t = t0*abs(a)**.75*1.04; s = 1 if a > 0 else -1; return Vector((cx(t)+s*(hw(max(t, .002)) if abs(a) > .001 else 0)*(1.02-.10*v*v), y(t), sh-.002+v*top(t)))
    b = grid(44, 6, wall, m); o.append(b)
    for q in (cap, b): mod(q, 'SOLIDIFY', thickness=.006 if slip else .0035, offset=0); mod(q, 'SUBSURF', levels=1); apply(q); q['ang'] = 180
    trim = lining if slip else m; o.append(tube([wall(i/18, 1) for i in range(19)], .007 if slip else .0034, trim, 8))
    o.append(tube([Vector((cx(t0)+hw(t0)*k*1.02, y(t0)+.001, sh+hh(t0)*(1-abs(k)**2.6)**.75)) for k in [i/10*1.84-.92 for i in range(11)]], .006 if slip else .0034, trim, 8))
    if kind == 'laced':
        for k in range(4): t = t0+.035+k*.05; zz = sh+hh(t)+.0015; o.append(tube([(cx(t)-.021, y(t), zz-.006), (cx(t), y(t)-.004, zz+.002), (cx(t)+.021, y(t), zz-.006)], .0019, 'lace', 8))
        for s in (-1, 1):
            t = t0+.02; c = Vector((cx(t), y(t), sh+hh(t)+.003)); o.append(tube([c, c+Vector((s*.018, .012, .004)), c+Vector((s*.032, .002, -.004)), c+Vector((s*.02, -.006, 0)), c], .0018, 'lace', 8)); o.append(tube([c, c+Vector((s*.015, -.012, 0)), c+Vector((s*.034, -.024, -.016))], .0018, 'lace', 8))
    M = Matrix.Translation(at) @ Matrix.Rotation(yaw, 4, 'Z')
    for q in o: q.matrix_world = M @ q.matrix_world
    return o
@kit
def slippers_felt(): return shoe(1, .27, .098, 'felt_grey', 'sole_tan', 'fleece_cream', 'slipper', (-.07, 0, 0), .06)+shoe(-1, .27, .098, 'felt_grey', 'sole_tan', 'fleece_cream', 'slipper', (.066, .025, 0), -.11)
@kit
def shoes_leather(): return shoe(1, .295, .102, 'leather_brown', 'sole_dark', 'leather_lining', 'laced', (-.072, 0, 0), .04)+shoe(-1, .295, .102, 'leather_brown', 'sole_dark', 'leather_lining', 'laced', (.07, -.018, 0), -.06)

# ------------------------------------------------ Emily's things
def face(eyes, r, nose):
    return [lathe([(0, 0), (r, 0), (r*1.05, r*.35), (r*.6, r*.75), (0, r*.8)], 'button_black', 18, (x, y, z), rot=Vector((x*1.2, -1, .1)).to_track_quat('Z', 'Y').to_matrix().to_4x4()) for x, y, z in eyes]+[paint(blob(nose, (.0105, .007, .0075)), 'button_black')]
def ry(a): return Matrix.Rotation(a, 4, 'Y')
def rz(a): return Matrix.Rotation(a, 4, 'Z')
@kit
def plush_bear_white():   # sits; .33 high
    b = fuse([blob((0, 0, .105), (.082, .07, .1)), blob((0, -.008, .232), (.072, .066, .066)), blob((-.056, 0, .288), (.026, .014, .026)), blob((.056, 0, .288), (.026, .014, .026)), blob((-.086, -.032, .125), (.028, .03, .062), ry(.5)), blob((.086, -.032, .125), (.028, .03, .062), ry(-.5)), blob((-.06, -.09, .04), (.036, .075, .036), rz(-.25)), blob((.062, -.09, .04), (.036, .075, .036), rz(.25))], 'plush_white', fur=9000, seed=3)
    b += fuse([blob((0, -.068, .216), (.034, .026, .026))], 'plush_cream', .004, 700, 5, .005)+face([(-.026, -.068, .245), (.026, -.068, .245)], .0068, (0, -.094, .226))
    for s in (-1, 1): b += [tube([(0, -.096, .219), (0, -.0955, .208), (s*.011, -.0925, .203)], .0011, 'button_black', 6), paint(blob((s*.079, -.161, .04), (.021, .006, .023), rz(s*.25)), 'plush_cream')]
    b += [tube([(math.cos(a*PI/5)*.056, math.sin(a*PI/5)*.05-.004, .176+.004*math.sin(a*2)) for a in range(10)], .0085, 'wool_red', 10, True), box((.03, -.07, .14), (.026, .008, .07), 'wool_red', .003, 2, ry(-.16))]; return b
@kit
def plush_bear_brown():   # older, flatter, one ear bent
    b = fuse([blob((0, 0, .1), (.078, .06, .098)), blob((.006, -.012, .222), (.066, .058, .058)), blob((-.05, 0, .268), (.024, .012, .022)), blob((.062, -.006, .262), (.024, .014, .018), ry(.7)), blob((-.088, -.02, .1), (.026, .028, .066), ry(.22)), blob((.084, -.03, .12), (.026, .028, .062), ry(-.6)), blob((-.058, -.09, .034), (.032, .08, .032), rz(-.4)), blob((.052, -.092, .034), (.032, .08, .032), rz(.12))], 'plush_brown', fur=6500, seed=8, length=.007)
    b += fuse([blob((.006, -.064, .206), (.03, .026, .022))], 'plush_tan', .004, 500, 2, .004)+face([(-.02, -.066, .232), (.032, -.066, .232)], .0062, (.006, -.09, .214)); b.append(box((.03, -.058, .105), (.034, .006, .036), 'wool_blue', .002, 1, ry(.15))); return b
@kit
def plush_rabbit():       # long ears, knitted waistcoat
    b = fuse([blob((0, 0, .095), (.06, .052, .092)), blob((0, -.006, .212), (.05, .048, .052)), blob((-.024, .004, .30), (.015, .009, .062), ry(-.16)), blob((.04, -.012, .278), (.015, .01, .05), ry(.75)), blob((-.066, -.022, .11), (.02, .022, .058), ry(.4)), blob((.066, -.022, .11), (.02, .022, .058), ry(-.4)), blob((-.04, -.085, .028), (.026, .078, .026), rz(-.2)), blob((.04, -.085, .028), (.026, .078, .026), rz(.2))], 'plush_grey', fur=7500, seed=11, length=.008)
    b += face([(-.02, -.05, .222), (.02, -.05, .222)], .0055, (0, -.055, .206)); paint(b[-1], 'doll_blush')
    v = shell([(.068, .045), (.071, .08), (.067, .12), (.054, .155)], 'wool_blue', 36, .004, sy=.92); v['ang'] = 180; b.append(v); return b
@kit
def doll_cloth():         # a sewn doll with yarn plaits and a printed dress, sitting
    o = fuse([blob((0, 0, .262), (.05, .046, .054)), blob((0, .002, .2), (.018, .018, .03))], 'doll_skin', .005)
    for s in (-1, 1):
        o += fuse([blob((s*.074, -.03, .155), (.016, .016, .05), ry(-s*.75) @ Matrix.Rotation(-.4, 4, 'X')), blob((s*.104, -.05, .12), (.015, .015, .017))], 'doll_skin', .004)
        o.append(shell([(.027, -.036), (.025, 0), (.015, .03)], 'doll_dress', 22, .002, c=(s*.06, -.02, .17), rot=ry(-s*.75)))
        o.append(cyl((s*.032, -.06, .03), (s*.04, -.16, .026), .0165, 'doll_stocking', 18, .0145)); o += fuse([blob((s*.042, -.178, .034), (.018, .016, .03))], 'leather_brown', .004); o.append(tube([(s*.042-.018, -.172, .046), (s*.042, -.196, .048), (s*.042+.018, -.172, .046)], .002, 'brass_aged', 6))
    def skirt(u, v): a = u*2*PI; r = .036+.075*v**.8+.009*v*math.sin(a*11); front = max(0, -math.sin(a)); return Vector((math.cos(a)*r, math.sin(a)*r*(.82+.45*front*v), .165-.135*v+.03*front*v*v))
    d = grid(72, 14, skirt, 'doll_dress'); mod(d, 'WELD', merge_threshold=.0006); mod(d, 'SOLIDIFY', thickness=.0025); apply(d); d['ang'] = 180; o.append(d); o.append(shell([(.037, .155), (.042, .175), (.036, .2), (.022, .212)], 'doll_dress', 34, .002, sy=.85))
    ap = grid(10, 10, lambda u, v: (lambda a, r: Vector((math.sin(a)*r, -math.cos(a)*r*(.84+.45*v), .170-.1*v+.032*v*v)))((u-.5)*1.0, .05+.07*v**.8), 'linen_white', .0015); ap['ang'] = 180; o.append(ap); o.append(tube([(math.cos(a*PI/5)*.025, math.sin(a*PI/5)*.023, .211) for a in range(10)], .004, 'linen_white', 8, True))
    for i in range(46):                                                     # yarn, parted in the middle
        a = -1.25+i/45*(PI+2.5); s = 1 if math.cos(a) > 0 else -1; c, q = math.cos(a), math.sin(a)
        if q > -.52: o.append(tube([(s*.002, .018*q+.004, .3175), (c*.036, q*.034+.002, .3), (c*.0545, q*.05+.002, .268), (s*.051, .012+.006*q, .236)], .0037, 'yarn_hair', 6, res=5))
    for i in range(9): k = (i-4)/4; o.append(tube([(k*.004, -.004, .3185), (k*.026, -.036, .303), (k*.042, -.0475, .284)], .0034, 'yarn_hair', 6, res=5))
    for s in (-1, 1):
        for k in range(8): o.append(paint(blob((s*(.056+.004*math.sin(k)), .006-.004*k, .232-k*.0135), (.0105-.0003*k, .0105, .0105), ry(.6*(1 if k % 2 else -1))), 'yarn_hair'))
        o.append(tube([(s*.054-.011, -.02, .13), (s*.054, -.034, .13), (s*.054+.011, -.02, .13), (s*.054, -.012, .13)], .0032, 'gift_red', 8, True))
        o += [face([(s*.0175, -.0435, .268)], .0047, (0, 0, .26))[0], paint(blob((s*.028, -.0385, .25), (.008, .0035, .006), rz(s*.6)), 'doll_blush'), tube([(s*.011, -.0445, .279), (s*.0175, -.0445, .2815), (s*.024, -.041, .2795)], .0009, 'yarn_hair', 6)]
    o += [paint(blob((0, -.0475, .256), (.0035, .0035, .0035)), 'doll_blush'), tube([(-.010, -.0445, .2415), (0, -.0455, .238), (.010, -.0445, .2415)], .0012, 'gift_red', 6)]; return o
@kit
def lamp_desk():          # green enamel gooseneck; bulb centre (0, -.185, .335)
    o = [lathe([(0, 0), (.082, 0), (.086, .006), (.08, .018), (.03, .028), (.014, .034), (.012, .05)], 'enamel_lamp', 44), lathe([(.009, 0), (.011, .004), (.007, .012), (0, .013)], 'brass_aged', 16, (.045, -.02, .022)), tube([(0, 0, .04), (0, .012, .18), (0, .004, .32), (0, -.06, .425), (0, -.135, .425), (0, -.168, .395)], .0065, 'brass_aged', 14)]
    R = Matrix.Translation((0, -.185, .335)) @ Matrix.Rotation(math.radians(-20), 4, 'X')
    for q in (shell([(.018, .062), (.026, .056), (.034, .04), (.05, .02), (.072, -.008), (.084, -.036), (.087, -.04)], 'enamel_lamp', 48, .002), lathe([(0, .078), (.014, .078), (.02, .07), (.02, .05), (0, .05)], 'brass_aged', 24), lathe([(.011, .05), (.013, .03), (.026, .006), (.028, -.008), (.018, -.026), (0, -.031)], 'bulb_warm', 24)): q.matrix_world = R; o.append(q)
    o.append(tube([(0, .08, .008), (.02, .16, .004), (-.02, .25, .004), (.01, .33, .003)], .003, 'rubber_dark', 6)); return o
@kit
def radio_table():        # walnut case, cloth front, round dial
    X = Matrix.Rotation(PI/2, 4, 'X'); o = [box((0, 0, .118), (.36, .16, .22), 'walnut', .022, 5), box((0, -.079, .125), (.325, .008, .18), 'walnut', .003, 3), box((-.055, -.0835, .13), (.19, .005, .145), 'hessian_gold', .002)]
    for i in range(4): o.append(box((-.12+i*.043, -.0875, .13), (.007, .008, .148), 'walnut', .0025, 3))
    o += [lathe([(0, 0), (.045, 0), (.047, .004), (.044, .009), (.04, .006), (0, .006)], 'brass_aged', 40, (.103, -.083, .155), rot=X), lathe([(0, .0065), (.0385, .0065), (.0385, .0068), (0, .0069)], 'plastic_cream', 40, (.103, -.083, .155), rot=X), box((.103, -.0905, .168), (.0016, .001, .03), 'gift_red', 0)]
    for a in range(11): b = (a-5)*.42; o.append(box((.103+math.sin(b)*.032, -.0901, .155+math.cos(b)*.032), (.0011, .0008, .006), 'coal', 0, rot=ry(b)))
    for x in (.078, .128): o.append(lathe([(.014, 0), (.015, .004), (.013, .016), (0, .017)], 'bakelite', 24, (x, -.083, .072), rot=X))
    for x in (-.14, .14):
        for y in (-.055, .055): o.append(cyl((x, y, 0), (x, y, .01), .011, 'rubber_dark', 14))
    return o

# ------------------------------------------------ beds
@kit
def bed_gothic_linen():   # fits GothicBed_01: slats at .44, between a headboard at +y and a footboard at -y; nothing crosses either
    hit = [box((0, -.92, .6), (1.6, .12, 1.3), 'x', 0), box((0, 1.0, .7), (1.6, .1, 1.5), 'x', 0), box((0, 0, -.02), (4, 4, .04), 'x', 0)]+[box((s*.745, 0, .3), (.08, 2, .36), 'x', 0) for s in (-1, 1)]
    m = box((0, .045, .525), (1.36, 1.8, .17), 'linen_cream', .05, 5, wob=.006); ps = pillow(.64, .44, .16, Matrix.Translation((-.33, .70, .695)) @ rz(.08) @ Matrix.Rotation(.14, 4, 'X'), 'linen_white', 1)+pillow(.64, .44, .15, Matrix.Translation((.33, .71, .69)) @ rz(-.12) @ Matrix.Rotation(.16, 4, 'X'), 'linen_white', 5)
    hump = box((.3, -.1, .6), (.46, .8, .14), 'x', .05, 4)
    duvet = cloth(1.56, 1.22, 58, 46, 'duvet', Matrix.Translation((.02, -.16, .84)), [m, hump]+hit, 60, stiff=14, thick=.035, wrinkle=.13, seed=9, crease=-.05)
    throw = cloth(.95, .62, 44, 30, 'wool_throw', Matrix.Translation((-.22, -.42, .98)) @ rz(.12), [m, duvet]+hit, 60, stiff=4, thick=.006, wrinkle=.08, seed=14)
    for q in (duvet, throw):
        for v in q.data.vertices: v.co.y = max(v.co.y, -.838)
    for x in hit+[hump]: bpy.data.objects.remove(x)
    return [m, duvet, throw]+ps
@kit
def bed_pine():           # a plain wooden guest bed, 1.0 x 2.06, made up and left; head +y
    o = []; m = 'wood_pine'; hy, fy = 1.0, -1.0
    for s in (-1, 1): o += [box((s*.47, hy, .48), (.065, .065, .96), m, .01, 3), box((s*.47, fy, .33), (.065, .065, .66), m, .01, 3), lathe([(.02, 0), (.034, .012), (.036, .035), (.02, .056), (0, .06)], m, 22, (s*.47, hy, .955)), lathe([(.02, 0), (.034, .012), (.036, .035), (.02, .056), (0, .06)], m, 22, (s*.47, fy, .655)), box((s*.475, 0, .3), (.03, 1.95, .15), m, .006, 3)]
    for y, z0, z1 in ((hy, .42, .9), (fy, .3, .6)):
        o += [box((0, y, z1), (.9, .035, .085), m, .012, 3), box((0, y, z0), (.9, .03, .07), m, .008, 3)]
        for i in range(7): o.append(box(((i-3)*.118, y, (z0+z1)/2), (.055, .016, z1-z0), m, .004))
    for i in range(12): o.append(box((0, -.88+i*.16, .355), (.92, .08, .018), m, .003))
    mt = box((0, 0, .44), (.88, 1.9, .15), 'ticking', .045, 5, wob=.005); p = pillow(.58, .42, .14, Matrix.Translation((.01, .70, .585)) @ rz(.06) @ Matrix.Rotation(.12, 4, 'X'), 'linen_white', 2); hit = [box((0, -1.0, .4), (1.2, .09, .6), 'x', 0), box((0, 0, -.02), (4, 4, .04), 'x', 0)]+[box((s*.475, 0, .3), (.05, 2, .16), 'x', 0) for s in (-1, 1)]
    sh = cloth(1.02, 1.86, 44, 76, 'linen_cream', Matrix.Translation((0, 0, .56)), [mt]+hit, 45, stiff=1.6, thick=.003, wrinkle=.03, seed=5); bl = cloth(1.16, 1.26, 50, 54, 'wool_plaid', Matrix.Translation((0, -.26, .68)), [mt, sh]+hit, 60, stiff=5, thick=.008, wrinkle=.07, seed=17)
    for v in bl.data.vertices: v.co.z += .016 if abs(v.co.x) < .46 else 0; v.co.x *= 1.025   # clear of the sheet it lies on
    for q in (sh, bl):
        for v in q.data.vertices: v.co.y = max(v.co.y, -.955)
    for x in hit: bpy.data.objects.remove(x)
    return o+[mt, sh, bl]+p

# ------------------------------------------------ kitchen
@kit
def counter_plain():      # 1.72 wide, solid worktop, no sink; wall at +y
    w, n, m = 1.72, 3, 'paint_cabinet'; o = [box((0, 0, .88), (w, .64, .045), 'wood_counter', .008, 3, wob=.001), box((0, .02, .05), (w-.08, .5, .1), m, .003), box((0, .01, .48), (w-.02, .56, .77), m, .003)]; c = (w-.02)/n; R = Matrix.Rotation(PI/2, 4, 'X'); K_ = [(.006, 0), (.006, .012), (.015, .018), (.014, .028), (0, .031)]
    for i in range(n):
        x = -w/2+.01+c*(i+.5); o += [box((x, -.282, .73), (c-.03, .02, .16), m, .004), lathe(K_, 'brass_aged', 18, (x, -.292, .73), rot=R), box((x, -.28, .37), (c-.03, .012, .52), m, .002)]
        for s in (-1, 1): o += [box((x+s*(c/2-.04), -.288, .37), (.05, .014, .52), m, .003), box((x, -.288, .37+s*.235), (c-.03, .014, .05), m, .003)]
        o.append(lathe(K_, 'brass_aged', 18, (x+(c/2-.06)*(1 if i % 2 == 0 else -1), -.295, .5), rot=R))
    return o

# ------------------------------------------------ outdoors, shed and garage
@kit
def woodpile():           # 3.6 long, tight, with the snow that has settled in it
    r = random.Random(12); o = []; L = 3.6; rows = 9; px, pz = .124, .104; meshes = []; bm = bmesh.new(); seg = 12
    for j in range(rows):
        for i in range(int(L/px)-(j % 2)):
            x = -L/2+px*(.5+i+(j % 2)*.5); rr = r.uniform(.063, .070); cut = r.random() < .5; a0 = r.uniform(0, 6.28); P = []
            for k in range(seg):
                a = k/seg*2*PI; q = rr*(1+.05*math.sin(a*3+i)); p = Vector((math.cos(a)*q, math.sin(a)*q))
                if cut: h = Vector((math.cos(a0), math.sin(a0))); p -= h*max(0, p.dot(h)-rr*.45)
                P.append(p)
            e = r.uniform(-.018, .018); z = .066+j*pz; A = [bm.verts.new((x+p.x, -.19+e, z+p.y)) for p in P]; B = [bm.verts.new((x+p.x, .19+e, z+p.y)) for p in P]
            for k in range(seg): bm.faces.new((A[k], A[(k+1) % seg], B[(k+1) % seg], B[k]))
            for f in (bm.faces.new(A[::-1]), bm.faces.new(B)): f.material_index = 1
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('w'); bm.to_mesh(me); bm.free(); w = add(me, 'bark_log', smooth=40); me.materials.append(mat('wood_cut')); o.append(w)
    H = .066+(rows-1)*pz; o.append(box((0, 0, H/2), (L-.16, .3, H-.02), 'bark_log', 0))               # nothing to see through
    for s in (-1, 1):
        for y in (-.13, .13): o.append(cyl((s*(L/2+.04), y, -.25), (s*(L/2+.05), y, H+.16), .034, 'bark_log', 12))
    def snow(u, v):
        x = -(L/2+.02)+(L+.04)*u; y = -.235+.47*v; k = (x+L/2-px*(.5+((rows-1) % 2)*.5))/px; d = (k-round(k))*px; bump = math.sqrt(max(0, .066**2-d*d*.75)); e = max(0, min(1, min(v, 1-v)*7, min(u, 1-u)*40))
        n = noise.noise(Vector((x*1.7, y*3, 1)))*.035+noise.noise(Vector((x*5, y*6, 4)))*.014; return Vector((x, y, H+bump*(1-.55*e**.5)+(.075+n)*e**.45-.05*(1-e)**2))
    s = grid(260, 22, snow, 'snow'); s['ang'] = 180; o.append(s)
    for j in range(2, rows, 2):                                                                  # a little has blown in between the ends
        for i in range(11): o.append(paint(blob((r.uniform(-L/2+.1, L/2-.1), -.178, .066+j*pz-.05), (r.uniform(.03, .07), .018, .014)), 'snow'))
    return o
@kit
def chopping_block():     # .44 across, .42 high
    b = lathe([(.235, -.12), (.232, .0), (.222, .1), (.218, .25), (.222, .405)], 'bark_log', 56); t = lathe([(0, .414), (.08, .415), (.16, .413), (.208, .41), (.2185, .402)], 'wood_cut', 56)
    for q in (b, t):
        for v in q.data.vertices: a = math.atan2(v.co.y, v.co.x); k = 1+.035*math.sin(a*3+1)+.02*math.sin(a*7); v.co.x *= k; v.co.y *= k
    return [b, t]+[box((x, x*.4, .4155), (l, .004, .003), 'void_black', 0, rot=rz(a)) for a, l, x in ((.3, .2, .03), (1.5, .16, -.06), (2.4, .13, .07))]
def ski(L, w, m, x):
    """stands on its tail, sole towards +y, tip curling to -y"""
    def prof(t): return w/2*(1-.16*math.sin(min(1, max(0, (t-.05)/.8))*PI))*(1 if t < .9 else max(0, 1-((t-.9)/.1)**2.2)**.55)*(1 if t > .02 else .8+10*t)
    def y(t): return -.13*max(0, (t-.86)/.14)**2*(L/2)-.012*math.sin(t*PI)
    o = []
    for off, mm, th in ((0, m, .008), (.0055, 'ski_base', .003)):
        g = grid(4, 70, lambda u, v: Vector((x+(2*u-1)*max(.0008, prof(v)), y(v)+off, v*L)), mm); mod(g, 'SOLIDIFY', thickness=th, offset=0); apply(g); g['ang'] = 40; o.append(g)
    for s in (-1, 1): o.append(grid(1, 30, lambda u, v: Vector((x+s*w*.22+(u-.5)*.004, y(.2+v*.6)-.0046, (.2+v*.6)*L)), 'ski_stripe', .0006))
    z = L*.47; k = min(1, L/1.9)                                                                # three-pin binding and heel plate
    o += [box((x, y(.47)-.009, z), (w*.95, .008, .075*k), 'steel_worn', .002), box((x, y(.4)-.007, z-.19*k), (w*.8, .005, .07*k), 'rubber_dark', .002), tube([(x-w*.5, y(.47)-.01, z-.02), (x-w*.52, y(.47)-.035, z+.015), (x, y(.47)-.042, z+.042), (x+w*.52, y(.47)-.035, z+.015), (x+w*.5, y(.47)-.01, z-.02)], .003, 'steel_worn', 8)]; return o
def pole(L, x):
    o = [cyl((x, 0, .03), (x, 0, L-.1), .0075, 'ski_pole', 14, .0065), cyl((x, 0, 0), (x, 0, .04), .002, 'steel_worn', 10, .005), lathe([(.011, 0), (.0145, .01), (.013, .05), (.0145, .09), (.016, .115), (.01, .125), (0, .126)], 'leather_brown', 18, (x, 0, L-.125))]
    o.append(tube([(x+math.cos(a*PI/4)*.045, math.sin(a*PI/4)*.045, .085) for a in range(8)], .004, 'plastic_cream', 8, True)); o += [cyl((x, 0, .085), (x+math.cos(b)*.045, math.sin(b)*.045, .085), .0024, 'leather_brown', 8) for b in (0, PI/2, PI, PI*1.5)]
    o.append(grid(24, 2, lambda u, v: Vector((x+.03*math.sin(u*PI*2)*(1-.3*math.sin(u*PI)), -.012-.022*math.sin(u*PI)+(v-.5)*.012, L-.03-.15*math.sin(u*PI))), 'leather_brown', .0015)); return o
@kit
def skis_adult_blue(): return ski(2.02, .058, 'ski_blue', -.045)+ski(2.02, .058, 'ski_blue', .045)
@kit
def skis_adult_red(): return ski(1.88, .056, 'ski_red', -.043)+ski(1.88, .056, 'ski_red', .043)
@kit
def skis_child(): return ski(1.18, .05, 'ski_yellow', -.038)+ski(1.18, .05, 'ski_yellow', .038)
@kit
def ski_poles(): return pole(1.42, -.06)+pole(1.42, .06)
@kit
def ski_poles_child(): return pole(.86, -.055)+pole(.86, .055)
@kit
def ski_rack():           # 1.5 m board with pegs, wall at +y
    return [box((0, 0, 0), (1.5, .022, .12), 'wood_trim', .005, 3)]+[cyl((-.7+i*.14, -.01, .01), (-.7+i*.14, -.125, .03), .010, 'wood_trim', 14) for i in range(11)]
@kit
def tube_light_caged():   # 1.28 long on two chains; tube axis at z -.30, long axis x
    o = [box((0, 0, -.235), (1.26, .095, .05), 'enamel_worn', .01, 3), box((0, 0, -.262), (1.2, .06, .012), 'enamel_white', .003)]
    for s in (-1, 1):
        o += [box((s*.585, 0, -.288), (.022, .034, .05), 'plastic_cream', .004), cyl((s*.574, 0, -.3), (s*.555, 0, -.3), .0135, 'steel_worn', 20)]
        for k in range(8): q = k % 2; o.append(tube([(s*.42+math.cos(a*PI/4)*(.006 if q else .0005), math.cos(a*PI/4)*(.0005 if q else .006), -.205+k*.0285+.018*math.sin(a*PI/4)) for a in range(8)], .0017, 'steel_worn', 6, True, 3))
    o += [cyl((-.556, 0, -.3), (.556, 0, -.3), .0127, 'tube_garage', 24)]
    for i in range(9): x = (i-4)*.145; o.append(tube([(x, -.046, -.23), (x, -.062, -.275), (x, -.048, -.333), (x, 0, -.352), (x, .048, -.333), (x, .062, -.275), (x, .046, -.23)], .0018, 'steel_worn', 8, res=5))
    for y, z in ((-.062, -.28), (.062, -.28), (-.037, -.342), (.037, -.342), (0, -.3535)): o.append(cyl((-.6, y, z), (.6, y, z), .0018, 'steel_worn', 8))
    o.append(tube([(.5, 0, -.21), (.52, .03, -.12), (.46, .02, 0)], .0035, 'rubber_dark', 8)); return o
