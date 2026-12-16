using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories.EditorTools
{
    /// Lake basin, hills, ground layers, and every tree, fern, stone and root.
    public static class NatureBuilder
    {
        public const float Size = 600, Water = 0, CabinY = 2.65f; const string Pre = "Assets/Art/Prefabs/Nature/";
        static float N(float x, float z, float f, float o = 0) => Mathf.PerlinNoise(x * f + 137.3f + o, z * f + 71.9f - o);
        /// metres beyond the shoreline (negative = over water)
        public static float Shore(float x, float z)
        {
            float dx = x - 12, dz = z + 138, a = Mathf.Atan2(dz, dx), r = Mathf.Sqrt(dx * dx + dz * dz); float R = 1 / Mathf.Sqrt(Mathf.Pow(Mathf.Cos(a) / 150, 2) + Mathf.Pow(Mathf.Sin(a) / 114, 2));
            R += 11 * Mathf.Sin(a * 3 + .7f) + 7 * Mathf.Sin(a * 5 + 2.1f) + 4 * Mathf.Sin(a * 9) + (N(x, z, .06f) - .5f) * 9; float ease = Mathf.Exp(-Mathf.Pow((x - 1) / 26, 2)) * (dz > 0 ? 1 : 0); R = Mathf.Lerp(R, (115 + 1.4f * Mathf.Sin(x * .4f)) / Mathf.Max(.2f, Mathf.Sin(a)), ease * .85f); return r - R;
        }
        public static float Height(float x, float z)
        {
            float d = Shore(x, z), h; if (d < 0) h = -Mathf.Min(9, .06f * -d + .004f * d * d) - .05f; else h = Mathf.Min(d, 9) * .105f + Mathf.Max(0, d - 9) * .05f * Mathf.Clamp01((60 - d) / 60 + .4f);
            float land = Mathf.SmoothStep(0, 1, d / 14); h += land * ((N(x, z, .028f) - .5f) * 3.4f + (N(x, z, .09f, 5) - .5f) * 1.2f + (N(x, z, .35f, 9) - .5f) * .32f); float hill = Mathf.SmoothStep(0, 1, (d - 45) / 190); h += hill * (16 + 44 * N(x, z, .0075f, 3)) * (z > 0 ? 1 : .75f); if (z < -150) h += Mathf.SmoothStep(0, 1, (d - 5) / 44) * (17 + 14 * N(x, z, .014f, 7)) * Mathf.Clamp01((-150 - z) / 50);
            float c = Mathf.Sqrt(Mathf.Pow(Mathf.Max(0, Mathf.Abs(x) - 5.4f), 2) + Mathf.Pow(Mathf.Max(0, Mathf.Abs(z - 2.8f) - 5.2f), 2)); h = Mathf.Lerp(CabinY - .42f + (N(x, z, .5f, 2) - .5f) * .1f, h, Mathf.SmoothStep(0, 1, c / 9)); return h;
        }

        public static Terrain Ground(Transform parent, string scene)
        {
            const int res = 1025; string path = $"Assets/Scenes/{scene}/TerrainData.asset"; AssetDatabase.DeleteAsset(path); var td = new TerrainData { heightmapResolution = res, alphamapResolution = 1024, baseMapResolution = 1024 }; const float lo = -12, span = 110; td.size = new Vector3(Size, span, Size); AssetDatabase.CreateAsset(td, path);
            var h = new float[res, res]; for (int j = 0; j < res; j++) for (int i = 0; i < res; i++) h[j, i] = (Height(i / (res - 1f) * Size - Size / 2, j / (res - 1f) * Size - Size / 2) - lo) / span; td.SetHeights(0, 0, h);
            (string n, float tile, Color tint, float smooth)[] L = { ("forest_leaves_03", 3.2f, new(.62f, .56f, .46f), .35f), ("mud_forest", 4.1f, new(1.0f, .86f, .72f), .6f), ("brown_mud_leaves_01", 3.6f, new(.58f, .56f, .42f), .4f), ("forrest_ground_01", 4.6f, new(.42f, .46f, .30f), .3f), ("rocks_ground_01", 2.8f, new(.50f, .50f, .48f), .6f), ("river_small_rocks", 3.4f, new(.36f, .36f, .32f), .9f) };
            Directory.CreateDirectory("Assets/Art/TerrainLayers"); td.terrainLayers = L.Select(l => { string lp = $"Assets/Art/TerrainLayers/{l.n}.terrainlayer"; var t = AssetDatabase.LoadAssetAtPath<TerrainLayer>(lp); if (!t) { t = new TerrainLayer(); AssetDatabase.CreateAsset(t, lp); } string s = "Assets/Art/Surfaces/" + l.n; t.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_BaseColor.jpg"); t.normalMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_Normal.jpg"); t.maskMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_Mask.png"); t.tileSize = Vector2.one * l.tile; t.diffuseRemapMax = new Vector4(l.tint.r, l.tint.g, l.tint.b, .75f) * 1.35f; t.maskMapRemapMax = new Vector4(0, 1, 1, l.smooth); t.normalScale = 1.3f; EditorUtility.SetDirty(t); return t; }).ToArray();
            int am = td.alphamapResolution; var a = new float[am, am, L.Length]; var w = new float[L.Length];
            for (int j = 0; j < am; j++) for (int i = 0; i < am; i++)
            {
                float x = (i + .5f) / am * Size - Size / 2, z = (j + .5f) / am * Size - Size / 2, d = Shore(x, z), n1 = N(x, z, .11f, 4), n2 = N(x, z, .33f, 8), n3 = N(x, z, .05f, 12); float path2 = Path(x, z), cab = Mathf.Max(Mathf.Abs(x) - 7, Mathf.Abs(z - 2.8f) - 6);
                w[0] = .9f + n1; w[1] = Mathf.SmoothStep(0, 1, (n2 - .52f) * 5) * .9f + 3.2f * Mathf.SmoothStep(1, 0, (path2 - .35f) / .9f) + 1.1f * Mathf.SmoothStep(1, 0, cab / 2.5f); w[2] = Mathf.SmoothStep(0, 1, (n3 - .45f) * 4) * 1.1f; w[3] = Mathf.SmoothStep(0, 1, (n1 - .55f) * 5) * Mathf.SmoothStep(1, 0, (d - 30) / 40) * 1.3f; w[4] = 4 * Mathf.SmoothStep(1, 0, Mathf.Abs(d - .6f - n2 * 2) / 2.6f); w[5] = d < .4f ? 7 : 0;
                float sum = 0; for (int k = 0; k < w.Length; k++) { w[k] = w[k] * w[k]; sum += w[k]; } for (int k = 0; k < w.Length; k++) a[j, i, k] = w[k] / sum;
            }
            td.SetAlphamaps(0, 0, a); td.SetDetailResolution(16, 16); var g = Terrain.CreateTerrainGameObject(td); g.name = "Ground"; GameObjectUtility.SetStaticEditorFlags(g, 0); g.transform.SetParent(parent, false); g.transform.localPosition = new Vector3(-Size / 2, lo, -Size / 2); var ter = g.GetComponent<Terrain>(); string mp = "Assets/Art/Materials/Custom/terrain.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!mat) { mat = new Material(Shader.Find("HDRP/TerrainLit")); AssetDatabase.CreateAsset(mat, mp); } mat.EnableKeyword("_TERRAIN_BLEND_HEIGHT"); mat.SetFloat("_EnableHeightBlend", 1); mat.SetFloat("_HeightTransition", .35f); ter.materialTemplate = mat; ter.heightmapPixelError = 3; ter.basemapDistance = 160; ter.drawInstanced = true; ter.shadowCastingMode = ShadowCastingMode.TwoSided; var s2 = g.AddComponent<Surface>(); s2.kind = SurfaceKind.Forest; s2.pebblesBelow = .42f; return ter;
        }
        /// distance from the worn path: porch steps down to the pier
        /// A further worn path for scenes that reuse this ground (the U001 forest); null for the woodland itself.
        public static System.Func<float, float, float> ExtraPath;
        public static float Path(float x, float z) => Mathf.Min(PierPath(x, z), ExtraPath?.Invoke(x, z) ?? 99);
        static float PierPath(float x, float z) { if (z > -1.5f || z < -25) return 99; float px = -2.4f + 1.5f * Mathf.Sin(z * .16f) + (z + 1.5f) * -.14f; return Mathf.Abs(x - px); }

        // ---- prefabs
        static GameObject Prefab(string name, string model, int child, float cull, bool shadows, float radius = 0, float yoff = 0)
        {
            Directory.CreateDirectory(Pre); var src = AssetDatabase.LoadAssetAtPath<GameObject>(model); if (!src) { Debug.LogWarning("no nature model " + model); return null; } var root = new GameObject(name); GameObject k;
            bool tree = model.Contains("/Conifers/");
            if (child >= 0) { var s = src.transform.GetChild(child % src.transform.childCount); k = Object.Instantiate(s.gameObject, root.transform); k.transform.localPosition = Vector3.zero; k.transform.localRotation = s.localRotation; k.transform.localScale = s.localScale; var b = Stage.Bounds(root); k.transform.localPosition = -new Vector3(b.center.x, b.min.y - yoff, b.center.z); }
            else { k = Object.Instantiate(src, root.transform); k.transform.localPosition = Vector3.zero; }
            foreach (var g in k.GetComponentsInChildren<LODGroup>()) Object.DestroyImmediate(g); var rs = root.GetComponentsInChildren<MeshRenderer>(); foreach (var r in rs) { r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveGI = ReceiveGI.LightProbes; r.gameObject.layer = 0; }
            var lg = root.AddComponent<LODGroup>(); lg.fadeMode = LODFadeMode.CrossFade; lg.animateCrossFading = true;
            if (tree) { float[] h = { .62f, .26f, .13f, .006f }; var lods = new List<LOD>(); for (int i = 0; i < 4; i++) { var lr = rs.Where(r => r.name.EndsWith("LOD" + i)).ToArray(); if (i == 3) foreach (var r in lr) r.shadowCastingMode = ShadowCastingMode.On; if (lr.Length > 0) lods.Add(new LOD(h[i], lr)); } lg.SetLODs(lods.ToArray()); }
            else lg.SetLODs(new[] { new LOD(cull, rs) });
            lg.RecalculateBounds(); if (radius > 0) { var c = root.AddComponent<CapsuleCollider>(); c.radius = radius; c.height = 5; c.center = Vector3.up * 2; } var p = PrefabUtility.SaveAsPrefabAsset(root, Pre + name + ".prefab"); Object.DestroyImmediate(root); return p;
        }

        /// Several sprigs merged into one plant-sized clump, with a thinned far version.
        static GameObject Clump(string name, string[] models, int count, float radius, float s0, float s1, float lean, int seed)
        {
            Directory.CreateDirectory(Pre); var rng = new System.Random(seed); float R(float a, float b) => a + (float)rng.NextDouble() * (b - a); var parts = new List<CombineInstance>(); var small = new List<CombineInstance>(); var sparse = new List<CombineInstance>(); Material mat = null; float y0 = 0;
            for (int i = 0; i < count; i++)
            {
                var src = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/" + models[0]); var kids = src.GetComponentsInChildren<MeshFilter>(); var mf = kids[rng.Next(kids.Length)]; mat ??= mf.GetComponent<MeshRenderer>().sharedMaterial; float an = R(0, 6.283f), r = radius * Mathf.Sqrt(R(0, 1)), sc = R(s0, s1) * Mathf.Lerp(1.15f, .6f, r / radius); var b = mf.sharedMesh.bounds; var m0 = Matrix4x4.TRS(Vector3.zero, mf.transform.rotation, mf.transform.lossyScale); Vector3 c = m0.MultiplyPoint(b.center), e = m0.MultiplyVector(b.extents); y0 = c.y - Mathf.Abs(e.y);
                var outw = Quaternion.AngleAxis(R(.3f, 1) * lean * (.4f + r / radius), new Vector3(Mathf.Sin(an), 0, -Mathf.Cos(an))); var m = Matrix4x4.TRS(new Vector3(Mathf.Cos(an) * r, -.012f, Mathf.Sin(an) * r), outw * Quaternion.Euler(0, R(0, 360), 0), Vector3.one * sc) * Matrix4x4.Translate(new Vector3(-c.x, -y0, -c.z)) * m0; var ci = new CombineInstance { mesh = mf.sharedMesh, transform = m }; parts.Add(ci); if (i % 3 == 0) small.Add(ci); if (i % 12 == 0) sparse.Add(new CombineInstance { mesh = mf.sharedMesh, transform = Matrix4x4.Scale(new Vector3(1.7f, 1, 1.7f)) * m });
            }
            Mesh Merge(List<CombineInstance> l, string n) { var m = new Mesh { name = n, indexFormat = IndexFormat.UInt32 }; m.CombineMeshes(l.ToArray(), true, true); m.RecalculateBounds(); MeshUtility.Optimize(m); Directory.CreateDirectory("Assets/Art/Meshes/Nature"); string p = $"Assets/Art/Meshes/Nature/{n}.asset"; AssetDatabase.DeleteAsset(p); AssetDatabase.CreateAsset(m, p); return m; }
            var root = new GameObject(name); Renderer L(Mesh m, string n, bool sh) { var g = new GameObject(n); g.transform.SetParent(root.transform); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.receiveGI = ReceiveGI.LightProbes; r.shadowCastingMode = sh ? ShadowCastingMode.On : ShadowCastingMode.Off; return r; }
            var lg = root.AddComponent<LODGroup>(); lg.fadeMode = LODFadeMode.CrossFade; lg.animateCrossFading = true; var a0 = L(Merge(parts, name + "_0"), "LOD0", true); var a1 = L(Merge(small, name + "_1"), "LOD1", false); var a2 = L(Merge(sparse, name + "_2"), "LOD2", false);
            // a blade is thinner than a pixel beyond some 25 m: a few broad sprigs read the same and cost a tenth
            lg.SetLODs(new[] { new LOD(.14f, new[] { a0 }), new LOD(.06f, new[] { a1 }), new LOD(.03f, new[] { a2 }) }); lg.RecalculateBounds(); Debug.Log($"[UM] {name}: {parts.Sum(x => (int)x.mesh.GetIndexCount(0) / 3)} tris, far {small.Sum(x => (int)x.mesh.GetIndexCount(0) / 3)}"); var pf = PrefabUtility.SaveAsPrefabAsset(root, Pre + name + ".prefab"); Object.DestroyImmediate(root); return pf;
        }

        public static void Forest(Transform parent, string scene)
        {
            var rng = new System.Random(41); float R(float a, float b) => a + (float)rng.NextDouble() * (b - a); string M = "Assets/Art/Models/"; var data = ScriptableObject.CreateInstance<ScatterData>(); var layers = new Dictionary<string, ScatterField.Layer>();
            void Reg(string n, string model, int child, float cull, bool shadow, float rad = 0, float yo = 0) { var p = Prefab(n, M + model, child, cull, shadow, rad, yo); if (p) layers[n] = new ScatterField.Layer { prefab = p }; }
            foreach (var v in new[] { "a", "b", "c" }) { Reg("Fir_" + v, $"Conifers/Fir_{v}.fbx", -1, 0, true); Reg("FirNear_" + v, $"Conifers/Fir_{v}.fbx", -1, 0, true, .26f); Reg("FirYoung_" + v, $"Conifers/FirYoung_{v}.fbx", -1, 0, true, .12f); Reg("FirTiny_" + v, $"Conifers/FirTiny_{v}.fbx", -1, 0, true); }
            string F(string n) => $"{n}/{n}.fbx"; void Cl(string n, string model, int count, float rad, float s0, float s1, float lean, int seed) { var p = Clump(n, new[] { F(model) }, count, rad, s0, s1, lean, seed); layers[n] = new ScatterField.Layer { prefab = p }; }
            for (int i = 0; i < 4; i++) { Cl("fern_" + i, "fern_02", 5 + i * 2, .22f + i * .08f, 1.1f, 1.9f, 16, 10 + i); Cl("grassA_" + i, "grass_medium_01", 26, .42f, 1.1f, 2.3f, 20, 20 + i); Cl("grassB_" + i, "grass_medium_02", 20, .36f, 1.2f, 2.1f, 18, 30 + i); } for (int i = 0; i < 3; i++) { Cl("shrubA_" + i, "shrub_03", 9, .34f, 1.3f, 2.4f, 24, 40 + i); Cl("nettle_" + i, "nettle_plant", 12, .4f, 2.4f, 4.2f, 10, 50 + i); Cl("sorrel_" + i, "shrub_sorrel_01", 22, .5f, 1.6f, 3f, 14, 60 + i); Cl("weed_" + i, "weed_plant_02", 8, .45f, 1.4f, 2.6f, 8, 70 + i); Cl("moss_" + i, "moss_01", 30, .4f, 2.5f, 5, 6, 80 + i); }
            for (int i = 0; i < 6; i++) { Reg("rockA_" + i, F("rock_moss_set_01"), i, .005f, true); Reg("rockB_" + i, F("rock_moss_set_02"), i, .005f, true); } Reg("boulder_0", F("boulder_01"), -1, .005f, true); Reg("boulder_1", F("namaqualand_boulder_02"), -1, .005f, true); Reg("stone_0", F("stone_01"), -1, .005f, false); for (int i = 0; i < 3; i++) Reg("branches_" + i, F("dry_branches_medium_01"), i, .005f, true); for (int i = 0; i < 4; i++) Reg("bark_" + i, F("bark_debris_01"), i, .005f, false); Reg("log_0", F("dead_tree_trunk"), -1, .005f, true); Reg("log_1", F("dead_tree_trunk_02"), -1, .005f, true); Reg("stump_0", F("tree_stump_01"), -1, .005f, true); Reg("stump_1", F("tree_stump_02"), -1, .005f, true); Reg("roots_0", F("pine_roots"), -1, .005f, true); Reg("roots_1", F("root_cluster_01"), -1, .005f, true); Reg("roots_2", F("single_root"), -1, .005f, true);

            void Add(string n, float x, float z, float s, float sink = 0, float tilt = 3, bool follow = false, float yaw = -1) { if (!layers.TryGetValue(n, out var l)) return; Vector2 t = new(R(-tilt, tilt), R(-tilt, tilt)); if (follow) { float e = .5f; t = Vector2.zero; float gx = (Height(x + e, z) - Height(x - e, z)) / (2 * e), gz = (Height(x, z + e) - Height(x, z - e)) / (2 * e); float yy = yaw < 0 ? R(0, 360) : yaw; var q = Quaternion.FromToRotation(Vector3.up, new Vector3(-gx, 1, -gz).normalized) * Quaternion.Euler(0, yy, 0); var eu = q.eulerAngles; l.items.Add(new ScatterField.Item { position = new(x, Height(x, z) - sink, z), yaw = eu.y, scale = s, tilt = new(eu.x, eu.z) }); return; } l.items.Add(new ScatterField.Item { position = new(x, Height(x, z) - sink, z), yaw = yaw < 0 ? R(0, 360) : yaw, scale = s, tilt = t }); }
            string Abc() => "abc"[rng.Next(3)].ToString(); bool Cabin(float x, float z, float m) => Mathf.Abs(x) < 5.2f + m && z > -4.2f - m && z < 8.2f + m; bool View(float x, float z) => z < -2 && Mathf.Abs(x + 1) < 6 + -z * .42f && z > -40;  // the gap that keeps cabin and lake in sight of one another
            var trunks = new List<Vector2>();
            for (float gz = -298; gz < 298; gz += 4.3f) for (float gx = -298; gx < 298; gx += 4.3f)
            {
                float x = gx + R(-2, 2), z = gz + R(-2, 2), d = Shore(x, z); if (d < 3.2f + R(0, 3) || Cabin(x, z, 4.2f) || View(x, z) || Path(x, z) < 2.2f) continue; float near = new Vector2(x, z - 2).magnitude, dens = N(x, z, .03f, 20) * .7f + N(x, z, .12f, 31) * .5f; if (dens < .42f || d > 110 && rng.NextDouble() < .35) continue;
                double r = rng.NextDouble(); if (d < 14 && r < .35 || r < .14) Add("FirYoung_" + Abc(), x, z, R(.7f, 1.25f), .05f, 2.5f); else if (r < .2) Add("FirTiny_" + Abc(), x, z, R(.8f, 1.7f), .03f); else { string v = rng.NextDouble() < .45 ? "a" : rng.NextDouble() < .5 ? "b" : "c"; Add((near < 60 ? "FirNear_" : "Fir_") + v, x, z, R(.82f, 1.32f) * (d > 120 ? 1.15f : 1), .12f, 2); trunks.Add(new(x, z)); }
            }
            // understorey around the playable clearing, thinning with distance
            for (int i = 0; i < 15000; i++)
            {
                float an = R(0, 6.283f), rad = Mathf.Pow(R(0, 1), .62f) * 58, x = Mathf.Cos(an) * rad, z = -4 + Mathf.Sin(an) * rad, d = Shore(x, z); if (d < .7f || Cabin(x, z, .3f)) continue; float p = Path(x, z); if (p < .75f + R(0, .5f)) continue; float patch = N(x, z, .14f, 44), patch2 = N(x, z, .22f, 61); double r = rng.NextDouble(); bool open = d < 24;
                if (d < 2.6f) { if (r < .5) Add("grassB_" + rng.Next(4), x, z, R(.9f, 1.6f), .02f, 5); continue; }
                if (patch > .55f && r < .62) Add("fern_" + rng.Next(4), x, z, R(.55f, 1.05f), .03f, 8); else if (patch2 > .42f && r < .8) Add((rng.Next(2) == 0 ? "grassA_" + rng.Next(4) : "grassB_" + rng.Next(4)), x, z, R(.7f, open ? 1.35f : 1f), .02f, 6); else if (r > .965) Add("shrubA_" + rng.Next(3), x, z, R(.7f, 1.2f), .02f); else if (r > .92) Add("nettle_" + rng.Next(3), x, z, R(.7f, 1.2f), .01f); else if (r > .86) Add("sorrel_" + rng.Next(3), x, z, R(.8f, 1.2f), .005f, 2, true); else if (r > .81) Add("weed_" + rng.Next(3), x, z, R(.8f, 1.4f), .005f, 2, true);
            }
            foreach (var t in trunks.Where(t => new Vector2(t.x, t.y - 2).magnitude < 46)) { if (rng.NextDouble() < .3) Add("roots_" + (rng.NextDouble() < .7 ? 0 : 2), t.x + R(-.2f, .2f), t.y + R(-.2f, .2f), R(.7f, 1.1f), .05f, 0, true); for (int k = 0; k < 3; k++) { float a = R(0, 6.28f), q = R(.4f, 1.8f), x = t.x + Mathf.Cos(a) * q, z = t.y + Mathf.Sin(a) * q; if (Cabin(x, z, .4f)) continue; double r = rng.NextDouble(); if (r < .4) Add("moss_" + rng.Next(3), x, z, R(.6f, 1.2f), .005f, 0, true); else if (r < .7) Add("bark_" + rng.Next(4), x, z, R(.6f, 1), 0, 0, true); else Add("branches_" + rng.Next(3), x, z, R(.5f, 1), .02f, 0, true); } }
            for (int i = 0; i < 420; i++) { float a = R(0, 6.283f), q = 8 + Mathf.Pow(R(0, 1), .7f) * 52, x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q, d = Shore(x, z); if (d < 1 || Cabin(x, z, 1.4f) || Path(x, z) < 1.4f) continue; double r = rng.NextDouble(); if (r < .46) Add("branches_" + rng.Next(3), x, z, R(.7f, 1.3f), .02f, 0, true); else if (r < .62) Add((rng.Next(2) == 0 ? "rockA_" : "rockB_") + rng.Next(6), x, z, R(.35f, .9f), .16f, 0, true); else if (r < .72) Add("log_" + rng.Next(2), x, z, R(.8f, 1.5f), .05f, 0, true); else if (r < .8) Add("stump_" + rng.Next(2), x, z, R(.6f, .95f), .06f, 0, true); else if (r < .85) Add("roots_1", x, z, R(.5f, .8f), .1f, 0, true); else Add("FirTiny_" + Abc(), x, z, R(.5f, 1.3f), .03f); }
            // the waterline: boulders and broken stone, half drowned, all round the visible shore
            for (int i = 0; i < 5200; i++) { float x = R(-190, 200), z = R(-280, 0), d = Shore(x, z); if (d < -2.6f || d > 2.4f || Mathf.Abs(x + 5.2f) < 2.2f && z > -60) continue; bool close = z > -60 && Mathf.Abs(x) < 60; double r = rng.NextDouble(); if (r < .2) Add((rng.Next(2) == 0 ? "rockA_" : "rockB_") + rng.Next(6), x, z, R(.25f, .8f), R(.12f, .3f), 12); else if (r < .25) Add("boulder_" + rng.Next(2), x, z, R(.4f, 1), R(.2f, .5f), 10); else if (close && r < .75) Add("stone_0", x, z, R(.8f, 2.6f), .02f, 20); else if (close && r < .8) Add("log_" + rng.Next(2), x, z, R(.6f, 1.1f), .1f, 0, true); }
            data.layers = layers.Values.ToList(); string dp = $"Assets/Scenes/{scene}/Scatter.asset"; AssetDatabase.DeleteAsset(dp); AssetDatabase.CreateAsset(data, dp); var f = new GameObject("Forest"); f.transform.SetParent(parent, false); var sf = f.AddComponent<ScatterField>(); sf.data = data; sf.Build(); Debug.Log("[UM] scatter: " + data.layers.Sum(l => l.items.Count) + " objects, " + data.layers.Where(l => l.prefab.name.StartsWith("Fir")).Sum(l => l.items.Count) + " trees");
        }
    }
}
