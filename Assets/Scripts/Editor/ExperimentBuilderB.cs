using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;

namespace UnwrittenMemories.EditorTools
{
    /// U001 experiments 6-10.
    public static partial class ExperimentBuilder
    {
        // =========================================================================== 06 The Balancing Act
        [MenuItem("Unwritten Memories/Build/Experiments/06 The Balancing Act")]
        public static void Balancing()
        {
            Begin("E06_Balancing"); var r = Group("Loft"); const float H = 4.2f, X = 3, L = 16, A = 2, B = 14, Drop = 6;
            var w = Lab.Wear(H, 61, .4f); Lab.Room(r, -X, 0, X, L, H, new[] { (9f, "log_wall") }, null, "cabin_ceiling", w, SurfaceKind.Wood, acoustic: "Wood", acousticFloor: "Wood");
            // floor: solid at both ends and for the first third; panels over the drop; the shaft below
            var f = new Geo(); f.Sheet("cabin_floor", -X, 0, X, Drop, 0, true, w, .4f); f.Sheet("cabin_floor", -X, B, X, L, 0, true, w, .4f); f.Build("floor", r, true, SurfaceKind.Wood);
            var panels = new List<Transform>(); for (int i = 0; i < (int)(B - Drop); i++) { bool even = i % 2 == 0; var h = Point("hinge " + i, V(0, 0, even ? Drop + i : Drop + i + 1), r); var pg = new Geo(); pg.Box("cabin_floor", V(0, -.03f, even ? .5f : -.5f), V(2 * X - .02f, .05f, .98f), default, 1); pg.Build("panel", h, true, SurfaceKind.Wood); panels.Add(h); }
            var shaft = new Geo(); foreach (var (a, b) in new[] { (V(-X, -14, Drop), V(X, -14, Drop)), (V(X, -14, B), V(-X, -14, B)), (V(-X, -14, B), V(-X, -14, Drop)), (V(X, -14, Drop), V(X, -14, B)) }) shaft.Wall(a, b, 14, new[] { (14f, "chimney_stone") }, null, w, .2f, null, .5f, .05f); shaft.Build("shaft", r, false);
            var shell = new Geo(); shell.Box("void_black", V(0, H + .35f, L / 2), V(2 * X + 1.4f, .5f, L + 1.4f)); shell.Box("void_black", V(-X - .35f, H / 2 - 7, L / 2), V(.5f, H + 14, L + 1.4f)); shell.Box("void_black", V(X + .35f, H / 2 - 7, L / 2), V(.5f, H + 14, L + 1.4f)); shell.Box("void_black", V(0, H / 2 - 7, -.35f), V(2 * X + 1.4f, H + 14, .5f)); shell.Box("void_black", V(0, H / 2 - 7, L + .35f), V(2 * X + 1.4f, H + 14, .5f)); shell.Box("void_black", V(0, -.35f, Drop / 2), V(2 * X + 1.4f, .5f, Drop + .7f)); shell.Box("void_black", V(0, -.35f, (B + L) / 2), V(2 * X + 1.4f, .5f, L - B + .7f)); shell.Build("shell", r, false);
            // the rope and its posts
            var rp = new Geo(); rp.Log("rope_hemp", null, V(0, .6f, A), V(0, .6f, B), .016f, 8, .002f); foreach (float z in new[] { A - .15f, B + .15f }) { rp.Box("wood_trim", V(0, .4f, z), V(.12f, .8f, .12f)); } rp.Build("rope", r, false);
            var rw = r.gameObject.AddComponent<RopeWalk>(); rw.a = Point("rope start", V(0, .6f, A), r); rw.b = Point("rope end", V(0, .6f, B), r); rw.floorPanels = panels.ToArray(); rw.dropAt = (Drop - A) / (B - A) + .02f;
            // far below: a forest in morning light
            var far = Group("Far below", r); var sun = Lab.Moon(far, new Vector3(28, 60, 0), 9000, 5600); sun.GetComponent<HDAdditionalLightData>().interactsWithSky = false; Lab.Prim(PrimitiveType.Plane, "valley floor", far, V(0, -352, 8), V(400, 1, 400), "far_ground");
            var ff = Group("firs", far).gameObject.AddComponent<FarForest>(); ff.transform.localPosition = V(0, 0, 8); var meshes = new List<Mesh>(); var mats = new List<Material>();
            foreach (var n in new[] { "Fir_a", "Fir_b", "FirYoung_a" }) { var src = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.FindAssets(n + " t:Model").Select(AssetDatabase.GUIDToAssetPath).First(x => System.IO.Path.GetFileNameWithoutExtension(x) == n)); var all = src.GetComponentsInChildren<MeshRenderer>().OrderBy(x => x.name).ToArray(); var mr = all[Mathf.Min(2, all.Length - 1)]; meshes.Add(mr.GetComponent<MeshFilter>().sharedMesh); var m = mr.sharedMaterials[0]; m.enableInstancing = true; EditorUtility.SetDirty(m); mats.Add(m); }
            ff.meshes = meshes.ToArray(); ff.materials = mats.ToArray(); ff.count = 6000; ff.radius = 800; ff.y = -350; rw.farWorld = far.gameObject;
            // the loft: lamps on chains, rubbish along the walls
            var g = Group("Loft things", r); foreach (float z in new[] { 3f, 9f, 15f }) { Put("caged_hanging_light", V(0, H, z), 0, g); Point("lamp " + z, V(0, H - .75f, z), 380, 2900, 9, g, .06f, true, 1); } Put("wooden_crate_01", V(-2.4f, 0, .8f), 20, g, 1, -1, 'b'); Put("cardboard_box_01", V(2.3f, 0, 1.2f), -10, g, 1, -1, 'b'); Put("wooden_bucket_01", V(-2.5f, 0, 15.3f), 0, g, 1, -1, 'b'); Put("firewood", V(2.4f, 0, 15.2f), 80, g, 1, -1, 'b'); Put("wooden_broom", V(-2.9f, 0, 2.2f), 90, g, 1, -1, 'n', V(-8, 0, 0));
            Reflection("loft", V(0, H / 2, L / 2), V(6, H, L), g);
            var s = Group("Sound", r); Zone("loft", V(0, 2, L / 2), V(6, 4.2f, L), 1, s, ("attic_air", .9f), ("wind_muffled", .7f)); Now("cabin_creak", 12, 30, .7f, 0, s, V(-3, 3.5f, 8), V(3, 3.5f, 4));
            Lab.Player(EnvironmentId.Balancing, V(0, .02f, 1.2f), 0); var v = Stage.Volume("Loft air", p =>
            {
                p.Add<VisualEnvironment>(x => { x.skyType.Override((int)SkyType.Gradient); x.skyAmbientMode.Override(SkyAmbientMode.Dynamic); }); p.Add<GradientSky>(x => { x.top.Override(new Color(.45f, .58f, .75f)); x.middle.Override(new Color(.75f, .78f, .8f)); x.bottom.Override(new Color(.35f, .4f, .36f)); x.skyIntensityMode.Override(SkyIntensityMode.Multiplier); x.multiplier.Override(1.2f); });
                p.Add<Fog>(x => { x.enabled.Override(true); x.colorMode.Override(FogColorMode.SkyColor); x.meanFreePath.Override(520); x.baseHeight.Override(-300); x.maximumHeight.Override(60); x.maxFogDistance.Override(2000); x.enableVolumetricFog.Override(true); x.albedo.Override(new Color(.85f, .88f, .9f)); x.depthExtent.Override(40); });
                p.Add<Exposure>(x => { x.mode.Override(ExposureMode.AutomaticHistogram); x.limitMin.Override(-1.5f); x.limitMax.Override(12); x.compensation.Override(.2f); x.adaptationSpeedDarkToLight.Override(.8f); x.adaptationSpeedLightToDark.Override(.6f); }); WoodlandBuilder.Grade(p, -2, -14, 9); p.Add<HDShadowSettings>(x => x.maxShadowDistance.Override(600));
            }, r);
            Lab.End(r, V(0, 2, L / 2), V(6.6f, 4.6f, L + .6f), .6f);
        }

        // =========================================================================== 07 The Drowning
        [MenuItem("Unwritten Memories/Build/Experiments/07 The Drowning")]
        public static void Drowning()
        {
            Begin("E07_Drowning"); var r = Group("Cistern"); var w = Lab.Wear(3, 71, .6f); (float, string)[] brick = { (9f, "chimney_stone") };
            // a pump room, a long narrowing culvert, a drowned stretch, and a chamber with air at the top
            Lab.Room(r, -2.2f, 0, 2.2f, 4, 3.2f, brick, "floor_bath", "ceiling_ward", w, SurfaceKind.Tile, south: new[] { new O(2.2f, Ward.DoorW, 0, Ward.DoorH) }, north: new[] { new O(2.2f, 1.9f, 0, 2.6f) }, acoustic: "Concrete", acousticFloor: "Concrete");
            Exit(r, V(0, 0, 0), Vector3.forward, "6012");
            const int N = 14; for (int i = 0; i < N; i++) { float k = i / (N - 1f), z0 = 4 + i * 1.2f, half = Mathf.Lerp(.95f, .55f, k), h = Mathf.Lerp(2.6f, 1.3f, Mathf.SmoothStep(0, 1, k * 1.3f)); var c = Group("culvert " + i, r); Lab.Room(c, -half, z0, half, z0 + 1.2f, h, brick, "floor_bath", "chimney_stone", w, SurfaceKind.Tile, north: new[] { new O(half, 2 * half, 0, h) }, south: new[] { new O(half, 2 * half, 0, h) }, acoustic: "Concrete", acousticFloor: "Concrete", step: .4f); }
            float zE = 4 + N * 1.2f; Lab.Room(r, -2, zE, 2, zE + 4.5f, 4.4f, brick, "floor_bath", "ceiling_ward", w, SurfaceKind.Tile, south: new[] { new O(2, 1.1f, 0, 1.3f) }, acoustic: "Concrete", acousticFloor: "Concrete");
            var st = new Geo(); for (int i = 0; i < 9; i++) st.Box("chimney_stone", V(1.2f, .15f + i * .3f, zE + 1.6f + i * .3f), V(1.4f, .3f + i * .6f, .3f)); st.Box("chimney_stone", V(1.2f, 1.4f, zE + 4.3f), V(1.4f, 2.8f, .4f)); st.Build("steps", r, true, SurfaceKind.Tile);
            var g = Group("Things", r); Put("utility_box_01", V(-2.1f, 1.4f, 1.5f), 90, g); Put("fuse_box", V(-2.1f, 1.5f, 2.6f), 90, g); Put("wooden_crate_01", V(1.6f, 0, .8f), 30, g, 1, -1, 'b'); Put("metal_trash_can", V(-1.6f, 0, 3.4f), 0, g, 1, -1, 'b');
            var pp = new Geo(); Ward.Pipe(pp, "pipe_old", .06f, V(-2.1f, 2.6f, 0), V(-2.1f, 2.6f, 4), V(-.8f, 2.4f, 4.1f)); Ward.Pipe(pp, "pipe_old", .04f, V(2.1f, .3f, .2f), V(2.1f, .3f, 3.8f)); pp.Build("pipes", g);
            Decal("mould", V(-2.2f, 2.2f, 2), Vector3.left, 2.6f, 1.4f, 0, .9f, g); Decal("streaks", V(0, 1.6f, 4), Vector3.forward, 2, 2.4f, 0, .9f, g); Decal("water_stain", V(2.2f, 1.2f, 2), Vector3.right, 3, 2, 0, .9f, g);
            Put("caged_hanging_light", V(0, 3.2f, 2), 0, g); var l0 = Point("pump lamp", V(0, 2.5f, 2), 420, 3100, 8, g, .05f, true, 1); var lamp = l0.gameObject.AddComponent<Lamp>(); lamp.lights = new[] { l0 }; lamp.character = Lamp.Character.Tired; lamp.seed = 2;
            for (int i = 1; i < N; i += 4) Point("culvert lamp " + i, V(0, 1.2f, 4.6f + i * 1.2f), 70, 2700, 3, g, .03f, true, .9f); Point("air light", V(0, 4, zE + 2.5f), 160, 6200, 6, g, .2f, true, 1.5f); Point("under light", V(0, .3f, zE + 1), 50, 5200, 4, g, .1f, false, 1);
            // the water
            var wg = new GameObject("Water"); wg.transform.SetParent(r, false); wg.transform.localPosition = V(0, .05f, 12); wg.transform.localScale = V(6, 1, 32); var ws = wg.AddComponent<WaterSurface>(); ws.surfaceType = WaterSurfaceType.Pool; ws.geometryType = WaterGeometryType.Quad; ws.ripples = true; ws.ripplesWindSpeed = 1.4f; ws.refractionColor = new Color(.08f, .1f, .08f); ws.scatteringColor = new Color(.01f, .015f, .012f); ws.absorptionDistance = 1.2f; ws.maxRefractionDistance = .4f; ws.caustics = false; ws.startSmoothness = .96f; ws.endSmoothness = .9f; ws.underWater = true; var bc = wg.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = V(1, 12, 1); bc.center = V(0, -6, 0); ws.volumeBounds = bc;
            var ev = r.gameObject.AddComponent<Drowning>(); ev.water = wg.transform; ev.start = Point("start", V(0, 0, 3), r); ev.end = Point("end", V(0, 0, zE + 2.4f), r); ev.air = Point("air", V(1.2f, 3.0f, zE + 3.6f), r); ev.floorAt = 0; ev.endLevel = 2.55f;
            var s = Group("Sound", r); Zone("pump room", V(0, 1.6f, 2), V(4.4f, 3.2f, 4), 1, s, ("room_air", .6f), ("hall_deep", .7f)); Zone("culvert", V(0, 1.2f, 4 + N * .6f), V(2, 2.6f, N * 1.2f), 2, s, ("hall_deep", .9f)); Now("pipe_groan", 18, 40, .8f, 0, s, V(-2.1f, 2.6f, 2), V(0, 1.2f, 12)); Now("drip", 3, 8, .7f, 0, s, V(.6f, 2, 6), V(-.4f, 1.4f, 10));
            Lab.Player(EnvironmentId.Drowning, V(0, .02f, .9f), 0); Ward.Apply(Ward.Air("Cistern air", 16, -2.2f, 3, .3f, new Color(.7f, .76f, .74f))); Lab.End(r, V(0, 1.8f, zE / 2 + 2), V(5, 4.6f, zE + 5), .6f);
        }

        // =========================================================================== 08 The Sound Maze
        [MenuItem("Unwritten Memories/Build/Experiments/08 The Sound Maze")]
        public static void SoundMaze()
        {
            Begin("E08_SoundMaze"); var r = Group("Maze"); const int N = 6; const float C = 2.4f, H = 2.7f; Vector3 o = V(-N * C / 2, 0, 0);
            // carve a 6x6 maze, depth first, seed 61017 (the Godot maze)
            bool[,] east = new bool[N, N], north = new bool[N, N]; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) east[i, j] = north[i, j] = true; var seen = new bool[N, N]; var rng = new System.Random(61017); var stack = new Stack<Vector2Int>(); stack.Push(new(0, 0)); seen[0, 0] = true;
            while (stack.Count > 0) { var c = stack.Peek(); var n = new List<Vector2Int>(); foreach (var d in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down }) { var q = c + d; if (q.x >= 0 && q.y >= 0 && q.x < N && q.y < N && !seen[q.x, q.y]) n.Add(q); } if (n.Count == 0) { stack.Pop(); continue; } var t = n[rng.Next(n.Count)]; var dd = t - c; if (dd.x == 1) east[c.x, c.y] = false; if (dd.x == -1) east[t.x, t.y] = false; if (dd.y == 1) north[c.x, c.y] = false; if (dd.y == -1) north[t.x, t.y] = false; seen[t.x, t.y] = true; stack.Push(t); }
            bool Open(Vector2Int a, Vector2Int b) { var d = b - a; if (d.x == 1) return !east[a.x, a.y]; if (d.x == -1) return !east[b.x, b.y]; if (d.y == 1) return !north[a.x, a.y]; return !north[b.x, b.y]; }
            var prev = new Dictionary<Vector2Int, Vector2Int>(); var qq = new Queue<Vector2Int>(); qq.Enqueue(new(0, 0)); prev[new(0, 0)] = new(-1, -1); var exit = new Vector2Int(N - 1, N - 1);
            while (qq.Count > 0) { var c = qq.Dequeue(); foreach (var d in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down }) { var q = c + d; if (q.x < 0 || q.y < 0 || q.x >= N || q.y >= N || prev.ContainsKey(q) || !Open(c, q)) continue; prev[q] = c; qq.Enqueue(q); } }
            var path = new List<Vector2Int>(); for (var c = exit; c.x >= 0; c = prev[c]) path.Add(c); path.Reverse();
            Vector3 Centre(Vector2Int c) => o + V((c.x + .5f) * C, 0, (c.y + .5f) * C);
            var w = Lab.Wear(H, 81, .5f); var walls = new Geo(); var ac = Group("acoustics", r);
            void Seg(Vector3 a, Vector3 b) { var m = (a + b) / 2; var d = b - a; bool alongX = Mathf.Abs(d.x) > .1f; walls.Box("damaged_plaster", m + V(0, H / 2, 0), alongX ? V(d.magnitude + .2f, H, .2f) : V(.2f, H, d.magnitude + .2f), default, .5f); Acoustic("Plaster", m + V(0, H / 2, 0), alongX ? V(d.magnitude + .2f, H, .2f) : V(.2f, H, d.magnitude + .2f), ac); }
            for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { var p0 = o + V(i * C, 0, j * C); if (east[i, j] && i < N - 1) Seg(p0 + V(C, 0, 0), p0 + V(C, 0, C)); if (north[i, j] && j < N - 1) Seg(p0 + V(0, 0, C), p0 + V(C, 0, C)); }
            Seg(o, o + V(C / 2 - .6f, 0, 0)); Seg(o + V(C / 2 + .6f, 0, 0), o + V(N * C, 0, 0)); Seg(o + V(0, 0, N * C), o + V(N * C, 0, N * C)); Seg(o, o + V(0, 0, N * C)); Seg(o + V(N * C, 0, 0), o + V(N * C, 0, N * C)); walls.Build("walls", r);
            var fl = new Geo(); fl.Sheet("floor_tile", o.x, 0, -o.x, N * C, 0, true, w, .5f); fl.Build("floor", r, true, SurfaceKind.Tile); var cl = new Geo(); cl.Sheet("ceiling_ward", o.x, 0, -o.x, N * C, H, false, w, .5f); cl.Build("ceiling", r); Acoustic("Ceramic", V(0, -.1f, N * C / 2), V(N * C, .2f, N * C), ac); Acoustic("Plaster", V(0, H + .1f, N * C / 2), V(N * C, .2f, N * C), ac);
            var start = Centre(new(0, 0)); Exit(r, V(start.x, 0, 0), Vector3.forward, "6017");
            // chalk marks low on the walls along the way out, barely there
            var g = Group("Chalk", r); for (int i = 1; i < path.Count; i++) { var a = Centre(path[i - 1]); var b = Centre(path[i]); var d = (b - a).normalized; var side = Vector3.Cross(Vector3.up, d); var at = a + d * (C * .5f) + side * .35f * (i % 2 == 0 ? 1 : -1) + V(0, .004f, 0); var q = Lab.Quad("chalk", g, at, Vector3.up, new Vector2(.035f, .28f), "glow_chalk"); q.transform.rotation = Quaternion.LookRotation(Vector3.down, Quaternion.Euler(0, 14 * (i % 3 - 1), 0) * d); }
            var ev = r.gameObject.AddComponent<SoundMaze>(); ev.size = new(N, N); ev.cell = C; ev.origin = o; ev.exit = exit; ev.beacon = Point("music box", Centre(exit) + V(.6f, .9f, .6f), r); Put("standing_picture_frame_01", Centre(exit) + V(.6f, .8f, .9f), 200, g); Put("side_table_01", Centre(exit) + V(.6f, 0, .7f), 0, g, 1, -1, 'b');
            ev.exitLight = Point("exit light", Centre(exit) + V(0, 2.2f, 0), 400, 2800, 6, g, .1f, true, 1);
            var off = Enumerable.Range(0, N * N).Select(k => new Vector2Int(k % N, k / N)).Where(c => !path.Contains(c)).ToList(); var pick = new System.Random(5);
            Vector3[] Spots(int n, float y) => Enumerable.Range(0, n).Select(_ => Centre(off[pick.Next(off.Count)]) + V(0, y, 0)).ToArray();
            ev.whisperSpots = Spots(4, 1.5f); ev.cryingSpots = Spots(3, .8f); ev.laughSpots = Spots(3, 1.1f); ev.clownSpot = Centre(off.OrderBy(c => Vector2.Distance(c, path[path.Count / 2])).First()) + V(0, 1.6f, 0);
            var dim = new System.Random(17); for (int k = 0; k < 7; k++) { var c = off[dim.Next(off.Count)]; Point("faint " + k, Centre(c) + V(Geo.R(-.6f, .6f), H - .15f, Geo.R(-.6f, .6f)), 40, 7400, 3.6f, g, .05f, true, .6f); } Point("faint door", start + V(0, H - .2f, -.6f), 30, 3200, 3, g, .05f, true, .5f);
            var s = Group("Sound", r); Zone("maze", V(0, 1.4f, N * C / 2), V(N * C, H, N * C), 1, s, ("maze_air", .9f));
            Lab.Player(EnvironmentId.SoundMaze, start + V(0, .02f, -.4f), 0); Ward.Apply(Ward.Air("Maze air", 12, -4.2f, -4.2f, 0, new Color(.6f, .62f, .66f))); Lab.End(r, V(0, 1.4f, N * C / 2), V(N * C + .6f, 3, N * C + .6f), .8f);
        }

        // =========================================================================== 09 Sleep Paralysis
        [MenuItem("Unwritten Memories/Build/Experiments/09 Sleep Paralysis")]
        public static void Sleep()
        {
            Begin("E09_SleepParalysis"); var r = Group("Bedroom"); const float H = 2.6f, X = 2.2f, D = 4.6f;
            var w = Lab.Wear(H, 91, .25f); Lab.Room(r, -X, 0, X, D, H, new[] { (.9f, "wood_trim"), (9f, "decrepit_wallpaper") }, "old_wood_floor", "cabin_ceiling", w, SurfaceKind.Wood, south: new[] { new O(X + 1.3f, .92f, 0, 2.05f) }, east: new[] { new O(2.6f, 1.1f, .9f, 2.2f) }, acoustic: "Plaster", acousticFloor: "Wood");
            var door = WoodlandBuilder.DoorAt(r, "door_cabin", V(1.3f - .46f, .01f, 0), 180, 28, true, "Bedroom door", false); door.locked = true; Put("window_cabin", V(X + .1f, .9f, 2.6f), -90, r); Ward.View(r, V(X + 8, 1.6f, 2.6f), Vector3.left, 22, 12, "view_forest");
            // the bed: an iron frame, a mattress and blanket that give
            var g = Group("Bed", r); var bedAt = V(-.9f, 0, 3.55f); Put("GothicBed_01", bedAt, 180, g, 1, -1, 'b'); var mt = new GameObject("mattress"); mt.transform.SetParent(g, false); mt.transform.localPosition = bedAt + V(0, .42f, 0); mt.AddComponent<MeshRenderer>().sharedMaterial = MaterialBuilder.Find("mattress_soft"); var sm = mt.AddComponent<SoftBed>(); sm.size = new Vector2(1.36f, 1.95f); sm.thickness = .2f;
            var bl = new GameObject("blanket"); bl.transform.SetParent(g, false); bl.transform.localPosition = bedAt + V(0, .63f, -.25f); bl.AddComponent<MeshRenderer>().sharedMaterial = MaterialBuilder.Find("bedsheet_old"); var sb = bl.AddComponent<SoftBed>(); sb.size = new Vector2(1.5f, 1.5f); sb.thickness = .07f; sb.radius = .4f;
            Paint(Put("throw_pillows_01", bedAt + V(0, .62f, .72f), 180, g, .9f), "", "linen_cream");
            // her head on the pillow, looking up; she can turn her eyes and a little of her head
            var head = Point("head", bedAt + V(0, .78f, .62f), g); head.rotation = Quaternion.LookRotation(Vector3.up, Vector3.forward);
            Put("ClassicNightstand_01", V(-1.95f, 0, 3.9f), 90, g, 1, -1, 'b'); Put("alarm_clock_01", V(-1.95f, .7f, 3.95f), 120, g); Put("lamp_table", V(-1.95f, .7f, 3.75f), 90, g); Put("vintage_cabinet_01", V(1.7f, 0, 4.3f), 180, g, 1, -1, 'b'); Put("WoodenChair_01", V(1.4f, 0, .9f), 200, g, 1, -1, 'b'); Put("coat_hung", V(-.5f, 1.7f, .03f), 0, g); Put("rug", V(.2f, 0, 2.4f), 90, g); Put("hanging_picture_frame_01", V(-.9f, 1.6f, D - .02f), 180, g); Put("shoes", V(-.1f, 0, 1.6f), 30, g);
            Decal("water_stain", V(-X, 2.1f, 1.2f), Vector3.left, 1.4f, 1.4f, 0, .6f, g); Decal("dust", V(0, 0, 2.3f), Vector3.down, 3.6f, 4, 0, .4f, g); Decal("ceiling_leak", V(.4f, H, 3.2f), Vector3.up, 1.8f, 1.6f, 30, .7f, g);
            Spot("moon", V(X + 3, 3.4f, 2.4f), V(-.6f, .6f, 2.4f), 2800, 8400, 10, 36, g, .15f, true, 1.6f); Point("night", V(0, 2.2f, 2.3f), 12, 7000, 6, g, .4f, false, 0);
            // whatever comes in: its steps, the seat it takes, a figure that only casts a shadow
            var steps = new[] { V(1.3f, .02f, -.3f), V(1.3f, .02f, .6f), V(1.0f, .02f, 1.5f), V(.7f, .02f, 2.4f), V(.4f, .02f, 3.1f) }.Select((p, i) => Point("step " + i, p, g)).ToArray(); var seat = Point("seat", bedAt + V(.55f, .62f, .1f), g);
            var fig = Lab.Figure("male", bedAt + V(.75f, 0, .1f), -90, g, "silhouette", 1, -1, 4); foreach (var rr in fig.GetComponentsInChildren<Renderer>()) rr.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            var ev = r.gameObject.AddComponent<SleepParalysis>(); ev.head = head; ev.door = Point("door", V(1.3f, 1.2f, 0), g); ev.seat = seat; ev.figure = fig.transform; ev.mattress = sm; ev.blanket = sb; ev.path = steps; ev.standAt = Point("stand", V(.3f, .02f, 2.4f), g, 180);
            var s = Group("Sound", r); Zone("bedroom", V(0, 1.3f, D / 2), V(4.4f, 2.6f, D), 1, s, ("bedroom_night", 1f), ("window_wind", .4f)); Emit("clock", V(-1.95f, .75f, 3.95f), .5f, s); Now("cabin_creak", 25, 60, .5f, 0, s, V(-2, 2.4f, 1), V(2, 2.4f, 4));
            Reflection("bedroom", V(0, H / 2, D / 2), V(4.4f, H, D), g);
            Lab.Player(EnvironmentId.SleepParalysis, V(.3f, .02f, 2.4f), 180); Ward.Apply(Ward.Air("Bedroom air", 20, -3.2f, 2.4f, .2f, new Color(.7f, .76f, .86f))); Lab.End(r, V(0, 1.3f, D / 2), V(5, 3, 5.2f), .4f);
        }

        // =========================================================================== 10 The Forest
        static float Loop(float x, float z) { float dx = x / 30, dz = (z - 52) / 40, t = Mathf.Atan2(dz, dx); float wob = 3 * Mathf.Sin(3 * t) + 2 * Mathf.Sin(7 * t + 1); var on = new Vector2((30 + wob) * Mathf.Cos(t), 52 + (40 + wob) * Mathf.Sin(t)); return Vector2.Distance(new(x, z), on); }
        static Vector3 OnLoop(float deg) { float t = deg * Mathf.Deg2Rad, wob = 3 * Mathf.Sin(3 * t) + 2 * Mathf.Sin(7 * t + 1); float x = (30 + wob) * Mathf.Cos(t), z = 52 + (40 + wob) * Mathf.Sin(t); return new(x, NatureBuilder.Height(x, z), z); }
        [MenuItem("Unwritten Memories/Build/Experiments/10 The Forest")]
        public static void Forest()
        {
            Begin("E10_Forest"); var nature = Group("Nature"); NatureBuilder.ExtraPath = (x, z) => Mathf.Min(Loop(x, z), z > 2 && z < 14 && Mathf.Abs(x) < 1.6f ? 0 : 99);
            try { NatureBuilder.Ground(nature, "E10_Forest"); Scatter(nature); } finally { NatureBuilder.ExtraPath = null; }
            // the day: a sun that will not stay
            var sun = Lab.Moon(nature, new Vector3(48, 140, 0), 22000, 5600); var day = new GameObject("Wind").AddComponent<WindController>(); day.transform.SetParent(nature); day.strength = .5f;
            Stage.Volume("Day", v =>
            {
                v.Add<VisualEnvironment>(x => { x.skyType.Override((int)SkyType.PhysicallyBased); x.cloudType.Override((int)CloudType.CloudLayer); x.skyAmbientMode.Override(SkyAmbientMode.Dynamic); }); v.Add<PhysicallyBasedSky>(x => { }); v.Add<CloudLayer>(x => { x.opacity.Override(.45f); });
                v.Add<Fog>(x => { x.enabled.Override(true); x.colorMode.Override(FogColorMode.SkyColor); x.meanFreePath.Override(260); x.baseHeight.Override(4); x.maximumHeight.Override(60); x.maxFogDistance.Override(900); x.enableVolumetricFog.Override(true); x.albedo.Override(new Color(.9f, .92f, .95f)); x.anisotropy.Override(.6f); x.depthExtent.Override(80); });
                v.Add<Exposure>(x => { x.mode.Override(ExposureMode.AutomaticHistogram); x.limitMin.Override(-1); x.limitMax.Override(15); x.compensation.Override(.3f); x.adaptationSpeedDarkToLight.Override(1.2f); x.adaptationSpeedLightToDark.Override(1); }); WoodlandBuilder.Grade(v, 2, -6, 8); v.Add<HDShadowSettings>(x => { x.maxShadowDistance.Override(140); x.cascadeShadowSplitCount.Override(4); }); v.Add<MicroShadowing>(x => x.enable.Override(true));
            }, nature);
            var duskGo = new GameObject("Dusk"); duskGo.transform.SetParent(nature); var dusk = duskGo.AddComponent<Volume>(); dusk.isGlobal = true; dusk.priority = 5; dusk.weight = 0; var dp = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(dp, "Assets/Scenes/E10_Forest/Dusk.asset"); dusk.sharedProfile = dp;
            dp.Add<Fog>(x => { x.enabled.Override(true); x.colorMode.Override(FogColorMode.ConstantColor); x.color.Override(new Color(.05f, .06f, .08f)); x.meanFreePath.Override(55); x.albedo.Override(new Color(.5f, .55f, .62f)); }); dp.Add<Exposure>(x => { x.mode.Override(ExposureMode.AutomaticHistogram); x.limitMin.Override(-2.5f); x.limitMax.Override(4); x.compensation.Override(-.6f); }); dp.Add<ColorAdjustments>(x => { x.saturation.Override(-45); x.contrast.Override(14); }); dp.Add<WhiteBalance>(x => x.temperature.Override(-18)); AssetDatabase.SaveAssets();
            var ev = nature.gameObject.AddComponent<ForestDay>(); ev.sun = sun; ev.dusk = dusk;
            // the shed, the mirror in it, and what the mirror shows standing in the doorway
            var hutAt = OnLoop(100) + V(5.5f, 0, 0); var hut = Group("Hut", null); hut.position = new Vector3(hutAt.x, NatureBuilder.Height(hutAt.x, hutAt.z) + .15f, hutAt.z); hut.rotation = Quaternion.Euler(0, 90, 0);
            Lab.Room(hut, -1.6f, 0, 1.6f, 3, 2.3f, new[] { (9f, "weathered_planks") }, "weathered_brown_planks", "wood_planks_grey", Lab.Wear(2.3f, 5, .6f), SurfaceKind.Wood, south: new[] { new O(1.6f, .9f, 0, 1.95f) }, east: new[] { new O(1.8f, .6f, 1.1f, 1.6f) }, acoustic: "Wood", acousticFloor: "Wood");
            var hg = new Geo(); hg.Box("shingle", V(0, 2.4f, 1.5f), V(3.6f, .1f, 3.4f)); hg.Box("weathered_planks", V(0, -.5f, 1.5f), V(3.2f, 1, 3)); hg.Build("roof and footing", hut, true, SurfaceKind.Wood);
            var mf = new Geo(); mf.Box("wood_trim", V(-1.585f, 1.45f, 1.9f), V(.03f, 1.3f, .82f)); mf.Build("mirror frame", hut, false); Lab.Quad("mirror glass", hut, V(-1.565f, 1.45f, 1.9f), Vector3.right, new Vector2(.7f, 1.18f), "mirror_claire"); Lab.Mirror(hut, V(-1.564f, 1.45f, 1.9f), Vector3.right, new Vector2(.7f, 1.18f));
            Put("wooden_table_02", V(.9f, 0, 2.3f), 90, hut, 1, -1, 'b'); Put("WoodenChair_01", V(.4f, 0, 2.0f), 60, hut, 1, -1, 'b'); Put("wooden_lantern_01", V(.9f, .8f, 2.4f), 0, hut); Put("wicker_basket_01", V(1.2f, 0, .4f), 0, hut, 1, -1, 'b'); Put("wooden_axe", V(-1.3f, 0, .3f), 30, hut, 1, -1, 'n', V(0, 0, 70)); Put("papers", V(.9f, .8f, 2.1f), 20, hut);
            var behind = Lab.Figure("male", V(1.15f, 0, 2.6f), 225, hut, "silhouette", 1.03f, -1, 6); foreach (var t in behind.GetComponentsInChildren<Transform>()) t.gameObject.layer = Lab.MirrorOnly; foreach (var rr in behind.GetComponentsInChildren<Renderer>()) rr.shadowCastingMode = ShadowCastingMode.Off;
            var turn = hut.gameObject.AddComponent<TurnToward>(); turn.source = Point("creak", V(-1.4f, 1.6f, 2.4f), hut); turn.inside = Point("inside", V(0, .1f, 1.4f), hut); turn.cue = "cabin_creak"; Reflection("hut", V(0, 1.15f, 1.5f), V(3.2f, 2.3f, 3), hut); Point("hut window", V(1.4f, 1.4f, 1.8f), 60, 6000, 4, hut, .3f, false, 0);
            // landmarks that turn up again further on, and figures at the edge of sight
            var wc = Put("wheelchair_01", OnLoop(205) + V(2.2f, 0, 0), 30, null, 1, -1, 'b'); var boat = Put("rowboat", OnLoop(300) + V(-3, .1f, 0), 70, null, 1, -1, 'b');
            ev.landmarks = new[] { wc.transform, boat.transform }; ev.landmarkMoves = new[] { Point("wheelchair again", OnLoop(250) + V(2.4f, 0, 0), null, 30), Point("boat again", OnLoop(20) + V(-3.2f, .1f, 0), null, 70) };
            var sil = Group("Silhouettes", null); foreach (var (a, b, k) in new[] { (155f, 170f, 0), (230f, 245f, 1), (330f, 345f, 2) }) { var p0 = OnLoop(a); var p1 = OnLoop(b); var outw = (p0 - V(0, p0.y, 52)).normalized * 16; var m = Lab.Figure(k == 1 ? "female" : "male", p0 + outw, 0, sil, "silhouette", 1, -1, k); var fs = m.gameObject.AddComponent<FleetingSilhouette>(); fs.figure = m; fs.path = new[] { Point("from", p0 + outw, sil), Point("to", p1 + outw * 1.1f, sil) }; foreach (var t in fs.path) t.position = new Vector3(t.position.x, NatureBuilder.Height(t.position.x, t.position.z), t.position.z); fs.minDistance = 8; fs.zone = 40; }
            var focus = nature.gameObject.AddComponent<SelectiveFocus>(); focus.start = 18; focus.span = 60;
            var s = Group("Sound", nature); Now("crow_far", 30, 70, .7f, 40, s, V(-60, 20, 80), V(70, 25, 30)); Now("woodpecker", 25, 60, .7f, 40, s, V(50, 10, 100), V(-50, 10, 20));
            var spawn = V(0, NatureBuilder.Height(0, 10) + .05f, 10); Lab.Player(EnvironmentId.Forest, spawn, 0); Stage.End();   // outdoors: lit by the sun and sky alone, no probe bake
        }
        /// Trees and undergrowth from the woodland's own prefabs, kept off the loop path.
        static void Scatter(Transform parent)
        {
            var rng = new System.Random(1010); float R(float a, float b) => a + (float)rng.NextDouble() * (b - a); var data = ScriptableObject.CreateInstance<ScatterData>(); var layers = new Dictionary<string, ScatterField.Layer>();
            void Add(string n, float x, float z, float s, float sink = .05f) { if (!layers.TryGetValue(n, out var l)) { var pf = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Art/Prefabs/Nature/{n}.prefab"); if (!pf) return; layers[n] = l = new ScatterField.Layer { prefab = pf }; } l.items.Add(new ScatterField.Item { position = new(x, NatureBuilder.Height(x, z) - sink, z), yaw = R(0, 360), scale = s, tilt = new(R(-2, 2), R(-2, 2)) }); }
            string Abc() => "abc"[rng.Next(3)].ToString();
            for (float gz = -20; gz < 140; gz += 3.6f) for (float gx = -80; gx < 80; gx += 3.6f)
            {
                float x = gx + R(-1.6f, 1.6f), z = gz + R(-1.6f, 1.6f); if (NatureBuilder.Shore(x, z) < 4 || NatureBuilder.Path(x, z) < 2.4f || Mathf.Abs(x) < 6 && z > -4 && z < 14) continue; if (Mathf.Abs(x - (OnLoop(100).x + 5.5f)) < 4.5f && Mathf.Abs(z - OnLoop(100).z) < 4.5f) continue;
                double r = rng.NextDouble(); if (r < .62) Add("FirNear_" + Abc(), x, z, R(.75f, 1.3f), .12f); else if (r < .7) Add("shrubA_" + rng.Next(3), x, z, R(1, 1.6f), .02f);
            }
            for (int i = 0; i < 9000; i++)
            {
                float x = R(-70, 70), z = R(-10, 130), p = NatureBuilder.Path(x, z); if (p < .8f || NatureBuilder.Shore(x, z) < 1) continue; double r = rng.NextDouble(); float near = Mathf.Clamp01(1 - p / 14);
                if (r < .3 + near * .3) Add((rng.Next(2) == 0 ? "grassA_" : "grassB_") + rng.Next(4), x, z, R(.7f, 1.3f), .02f); else if (r < .6) Add("fern_" + rng.Next(4), x, z, R(.6f, 1.1f), .03f); else if (r < .66) Add("shrubA_" + rng.Next(3), x, z, R(.7f, 1.2f), .02f); else if (r < .7) Add("branches_" + rng.Next(3), x, z, R(.7f, 1.2f), .02f); else if (r < .72) Add("log_" + rng.Next(2), x, z, R(.8f, 1.3f), .05f); else if (r < .74) Add("stump_" + rng.Next(2), x, z, R(.6f, 1), .06f); else if (r < .76) Add((rng.Next(2) == 0 ? "rockA_" : "rockB_") + rng.Next(6), x, z, R(.4f, .9f), .15f);
            }
            data.layers = layers.Values.ToList(); string dp = "Assets/Scenes/E10_Forest/Scatter.asset"; AssetDatabase.DeleteAsset(dp); AssetDatabase.CreateAsset(data, dp); var f = new GameObject("Forest"); f.transform.SetParent(parent, false); var sf = f.AddComponent<ScatterField>(); sf.data = data; sf.Build();
        }
    }
}
