using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories.EditorTools
{
    /// Lake basin, hills, snow, and every tree, stone and stump under it.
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
            float c = Mathf.Sqrt(Mathf.Pow(Mathf.Max(0, Mathf.Abs(x - 3) - 10.6f), 2) + Mathf.Pow(Mathf.Max(0, Mathf.Abs(z - 3.6f) - 7.4f), 2)); if (d > 2) h += (N(x, z, .17f, 21) - .5f) * .34f * land; h = Mathf.Lerp(CabinY - .36f + (N(x, z, .5f, 2) - .5f) * .07f + (N(x, z, .16f, 6) - .5f) * .1f, h, Mathf.SmoothStep(0, 1, c / 9)); if (z > -26) h -= .09f * Mathf.SmoothStep(1, 0, Trodden(x, z) / .7f); return h;
        }

        public static Terrain Ground(Transform parent, string scene)
        {
            const int res = 1025; string path = $"Assets/Scenes/{scene}/TerrainData.asset"; AssetDatabase.DeleteAsset(path); var td = new TerrainData { heightmapResolution = res, alphamapResolution = 1024, baseMapResolution = 1024 }; const float lo = -12, span = 110; td.size = new Vector3(Size, span, Size); AssetDatabase.CreateAsset(td, path);
            var h = new float[res, res]; for (int j = 0; j < res; j++) for (int i = 0; i < res; i++) h[j, i] = (Height(i / (res - 1f) * Size - Size / 2, j / (res - 1f) * Size - Size / 2) - lo) / span; td.SetHeights(0, 0, h);
            (string key, string n, float tile, Color tint, float smooth)[] L = { ("snow_deep", "snow_02", 3.4f, new(.80f, .87f, .97f), .42f), ("snow_trodden", "snow_02", 1.3f, new(.55f, .61f, .70f), .62f), ("snow_thin", "snow_03", 2.6f, new(.62f, .66f, .70f), .4f), ("snow_rock", "rocks_ground_01", 2.8f, new(.42f, .46f, .52f), .6f), ("snow_road", "asphalt_snow", 2.2f, new(.62f, .66f, .74f), .5f) };
            Directory.CreateDirectory("Assets/Art/TerrainLayers"); td.terrainLayers = L.Select(l => { string lp = $"Assets/Art/TerrainLayers/{l.key}.terrainlayer"; var t = AssetDatabase.LoadAssetAtPath<TerrainLayer>(lp); if (!t) { t = new TerrainLayer(); AssetDatabase.CreateAsset(t, lp); } string s = "Assets/Art/Surfaces/" + l.n; t.diffuseTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_BaseColor.jpg"); t.normalMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_Normal.jpg"); t.maskMapTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(s + "_Mask.png"); t.tileSize = Vector2.one * l.tile; t.diffuseRemapMax = new Vector4(l.tint.r, l.tint.g, l.tint.b, .75f) * 1.35f; t.maskMapRemapMax = new Vector4(0, 1, 1, l.smooth); t.normalScale = 1.3f; EditorUtility.SetDirty(t); return t; }).ToArray();
            int am = td.alphamapResolution; var a = new float[am, am, L.Length]; var w = new float[L.Length];
            for (int j = 0; j < am; j++) for (int i = 0; i < am; i++)
            {
                float x = (i + .5f) / am * Size - Size / 2, z = (j + .5f) / am * Size - Size / 2, d = Shore(x, z), n1 = N(x, z, .11f, 4), n2 = N(x, z, .33f, 8); float trod = Trodden(x, z), road = Road(x, z);
                w[0] = 1.5f; w[1] = 2.6f * Mathf.SmoothStep(1, 0, trod / .55f); w[2] = Mathf.SmoothStep(0, 1, (n2 * .6f + n1 * .5f - .62f) * 5) * .9f; w[3] = 2.4f * Mathf.SmoothStep(1, 0, Mathf.Abs(d - .4f - n2) / 1.3f); w[4] = 1.5f * Mathf.SmoothStep(1, 0, Mathf.Abs(Mathf.Abs(road) - .78f) / .3f) * (.5f + n2);
                float sum = 0; for (int k = 0; k < w.Length; k++) { w[k] = w[k] * w[k]; sum += w[k]; } for (int k = 0; k < w.Length; k++) a[j, i, k] = w[k] / sum;
            }
            td.SetAlphamaps(0, 0, a); td.SetDetailResolution(16, 16); var g = Terrain.CreateTerrainGameObject(td); g.name = "Ground"; GameObjectUtility.SetStaticEditorFlags(g, 0); g.transform.SetParent(parent, false); g.transform.localPosition = new Vector3(-Size / 2, lo, -Size / 2); var ter = g.GetComponent<Terrain>(); string mp = "Assets/Art/Materials/Custom/terrain.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!mat) { mat = new Material(Shader.Find("HDRP/TerrainLit")); AssetDatabase.CreateAsset(mat, mp); } mat.EnableKeyword("_TERRAIN_BLEND_HEIGHT"); mat.SetFloat("_EnableHeightBlend", 1); mat.SetFloat("_HeightTransition", .35f); ter.materialTemplate = mat; ter.heightmapPixelError = 3; ter.basemapDistance = 160; ter.drawInstanced = true; ter.shadowCastingMode = ShadowCastingMode.TwoSided; var s2 = g.AddComponent<Surface>(); s2.kind = SurfaceKind.Snow; return ter;
        }
        /// Metres from the middle of the drive that leaves the garage and goes into the trees.
        public static float Road(float x, float z) => z < 8.5f ? 99 : x - (10.4f + 5 * Mathf.Sin((z - 9) * .045f) + (z - 9) * .05f);
        /// Metres from ground that feet keep open: porch to lake, porch to toolshed, the yard.
        static readonly Vector2[][] Ways = { new Vector2[] { new(.4f, -2.2f), new(-1.2f, -7), new(-3.6f, -13), new(-5.2f, -25) }, new Vector2[] { new(.4f, -2.2f), new(4, -2.6f), new(7, -1.4f), new(7.1f, 2.2f), new(8.2f, 2.2f) }, new Vector2[] { new(7.1f, 2.2f), new(7.1f, 5.2f), new(6.6f, 7.4f) } };
        public static float Trodden(float x, float z) { float m = 99; var p = new Vector2(x + (N(x, z, .4f, 3) - .5f) * .5f, z); foreach (var w in Ways) for (int i = 0; i < w.Length - 1; i++) { Vector2 a = w[i], d = w[i + 1] - a; m = Mathf.Min(m, (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude); } return m; }
        static float Path(float x, float z) => Mathf.Min(Trodden(x, z), Mathf.Abs(Road(x, z)) - 1.1f);

        // ---- lying on the ground
        static readonly Dictionary<GameObject, Vector3[]> soles = new();
        /// The underside of a prop, as points in its own space: the lowest vertex in each small cell of its footprint.
        static Vector3[] Sole(GameObject p)
        {
            if (soles.TryGetValue(p, out var s)) return s; var b = Stage.Bounds(p); float c = Mathf.Max(b.size.x, b.size.z) / 14; var low = new Dictionary<(int, int), Vector3>(); foreach (var f in p.GetComponentsInChildren<MeshFilter>()) { var m = p.transform.worldToLocalMatrix * f.transform.localToWorldMatrix; foreach (var v in f.sharedMesh.vertices) { var q = m.MultiplyPoint3x4(v); var k = (Mathf.RoundToInt(q.x / c), Mathf.RoundToInt(q.z / c)); if (!low.TryGetValue(k, out var o) || q.y < o.y) low[k] = q; } } return soles[p] = low.Values.ToArray();
        }
        static float Reach(GameObject p) { var b = Stage.Bounds(p); return Mathf.Max(b.extents.x, b.extents.z); }
        /// Height at which most of the underside is in the snow: nothing hangs, and no more is buried than has to be.
        static float Rest(GameObject p, float x, float z, Quaternion q, float s) { var gaps = Sole(p).Select(v => { var w = q * (v * s); return Height(x + w.x, z + w.z) - w.y; }).OrderBy(g => g).ToArray(); return gaps[(int)(gaps.Length * .22f)]; }

        // ---- prefabs
        static readonly Dictionary<Mesh, Mesh> pruned = new();
        /// The conifers came with stray faces: flat solid triangles, up to a metre and a half across, far out among the branches, where a twig was simplified away. By aurora light they hang in the air. They are left out.
        static void Prune(MeshFilter f)
        {
            var m = f.sharedMesh; var r = f.GetComponent<MeshRenderer>(); if (!m || !r) return; if (pruned.TryGetValue(m, out var done)) { f.sharedMesh = done; return; } var v = m.vertices; var uv = m.uv; Vector3 sc = f.transform.lossyScale; var keep = new List<int>[m.subMeshCount]; int cut = 0;
            for (int s = 0; s < m.subMeshCount; s++)
            {
                var mat = r.sharedMaterials[Mathf.Min(s, r.sharedMaterials.Length - 1)]; var t = m.GetTriangles(s); keep[s] = new List<int>(t); if (!mat || mat.name.Contains("cards")) continue; bool holes = mat.HasProperty("_AlphaCutoffEnable") && mat.GetFloat("_AlphaCutoffEnable") > 0; float th = holes ? mat.GetFloat("_AlphaCutoff") : 0; Texture2D alpha = null;
                if (holes && mat.GetTexture("_BaseColorMap") is Texture tx) { var rt = RenderTexture.GetTemporary(512, 512, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); Graphics.Blit(tx, rt); var was = RenderTexture.active; RenderTexture.active = rt; alpha = new Texture2D(512, 512, TextureFormat.RGBA32, false, true); alpha.ReadPixels(new Rect(0, 0, 512, 512), 0, 0); alpha.Apply(); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); }
                keep[s].Clear(); for (int i = 0; i < t.Length; i += 3)
                {
                    Vector3 a = Vector3.Scale(v[t[i]], sc), b = Vector3.Scale(v[t[i + 1]], sc), c = Vector3.Scale(v[t[i + 2]], sc), e = (a + b + c) / 3; float wide = Mathf.Max((a - b).magnitude, Mathf.Max((b - c).magnitude, (a - c).magnitude)), across = Vector3.Cross(b - a, c - a).magnitude / Mathf.Max(wide, 1e-4f); bool stray = across > .12f && e.y > (holes ? .3f : 1.5f) && new Vector2(e.x, e.z).magnitude > .42f;
                    if (stray && alpha) { int solid = 0; for (int k = 0; k < 28; k++) { float x = (k * 37 % 28 + .5f) / 28, y = (k + .5f) / 28; if (x + y > 1) { x = 1 - x; y = 1 - y; } var q = uv[t[i]] * (1 - x - y) + uv[t[i + 1]] * x + uv[t[i + 2]] * y; if (alpha.GetPixelBilinear(q.x - Mathf.Floor(q.x), q.y - Mathf.Floor(q.y)).a > th) solid++; } stray = solid > 22; }
                    if (stray) cut++; else { keep[s].Add(t[i]); keep[s].Add(t[i + 1]); keep[s].Add(t[i + 2]); }
                }
                if (alpha) Object.DestroyImmediate(alpha);
            }
            if (cut == 0) { pruned[m] = m; return; } var n = Object.Instantiate(m); n.name = m.name; for (int s = 0; s < keep.Length; s++) n.SetTriangles(keep[s], s, false); Directory.CreateDirectory("Assets/Art/Meshes/Nature"); string path = $"Assets/Art/Meshes/Nature/{m.name}.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(n, path); pruned[m] = n; f.sharedMesh = n; Debug.Log($"[UM] {m.name}: {cut} stray faces left out");
        }
        static GameObject Prefab(string name, string model, int child, float cull, bool shadows, float radius = 0, float yoff = 0)
        {
            Directory.CreateDirectory(Pre); var src = AssetDatabase.LoadAssetAtPath<GameObject>(model); if (!src) { Debug.LogWarning("no nature model " + model); return null; } var root = new GameObject(name); GameObject k;
            bool tree = model.Contains("/Conifers/");
            if (child >= 0) { var s = src.transform.GetChild(child % src.transform.childCount); k = Object.Instantiate(s.gameObject, root.transform); k.transform.localPosition = Vector3.zero; k.transform.localRotation = s.localRotation; k.transform.localScale = s.localScale; var b = Stage.Bounds(root); k.transform.localPosition = -new Vector3(b.center.x, b.min.y - yoff, b.center.z); }
            else { k = Object.Instantiate(src, root.transform); k.transform.localPosition = Vector3.zero; }
            foreach (var g in k.GetComponentsInChildren<LODGroup>()) Object.DestroyImmediate(g); var rs = root.GetComponentsInChildren<MeshRenderer>(); foreach (var r in rs) { r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveGI = ReceiveGI.LightProbes; r.gameObject.layer = 0; }
            var lg = root.AddComponent<LODGroup>(); lg.fadeMode = LODFadeMode.CrossFade; lg.animateCrossFading = true;
            if (tree) foreach (var f in root.GetComponentsInChildren<MeshFilter>()) Prune(f);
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
                var outw = Quaternion.AngleAxis(R(.3f, 1) * lean * (.4f + r / radius), new Vector3(Mathf.Sin(an), 0, -Mathf.Cos(an))); var m = Matrix4x4.TRS(new Vector3(Mathf.Cos(an) * r, -.012f, Mathf.Sin(an) * r), outw * Quaternion.Euler(0, R(0, 360), 0), Vector3.one * sc) * Matrix4x4.Translate(new Vector3(-c.x, -y0, -c.z)) * m0; var ci = new CombineInstance { mesh = mf.sharedMesh, transform = m }; parts.Add(ci); if (i % 3 == 0) small.Add(ci); if (i % 5 == 0) sparse.Add(ci);
            }
            Mesh Merge(List<CombineInstance> l, string n) { var m = new Mesh { name = n, indexFormat = IndexFormat.UInt32 }; m.CombineMeshes(l.ToArray(), true, true); m.RecalculateBounds(); MeshUtility.Optimize(m); Directory.CreateDirectory("Assets/Art/Meshes/Nature"); string p = $"Assets/Art/Meshes/Nature/{n}.asset"; AssetDatabase.DeleteAsset(p); AssetDatabase.CreateAsset(m, p); return m; }
            var root = new GameObject(name); Renderer L(Mesh m, string n, bool sh) { var g = new GameObject(n); g.transform.SetParent(root.transform); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.receiveGI = ReceiveGI.LightProbes; r.shadowCastingMode = sh ? ShadowCastingMode.On : ShadowCastingMode.Off; return r; }
            var lg = root.AddComponent<LODGroup>(); lg.fadeMode = LODFadeMode.CrossFade; lg.animateCrossFading = true; var a0 = L(Merge(parts, name + "_0"), "LOD0", true); var a1 = L(Merge(small, name + "_1"), "LOD1", false); var a2 = L(Merge(sparse, name + "_2"), "LOD2", false);
            // the far versions are the same sprigs, fewer of them, never widened: a stretched one hangs in the air as a dark triangle and is gone when one comes near
            lg.SetLODs(new[] { new LOD(.12f, new[] { a0 }), new LOD(.055f, new[] { a1 }), new LOD(.036f, new[] { a2 }) }); lg.RecalculateBounds(); Debug.Log($"[UM] {name}: {parts.Sum(x => (int)x.mesh.GetIndexCount(0) / 3)} tris, far {small.Sum(x => (int)x.mesh.GetIndexCount(0) / 3)}"); var pf = PrefabUtility.SaveAsPrefabAsset(root, Pre + name + ".prefab"); Object.DestroyImmediate(root); return pf;
        }

        public static void Forest(Transform parent, string scene)
        {
            soles.Clear(); pruned.Clear();
            var rng = new System.Random(41); float R(float a, float b) => a + (float)rng.NextDouble() * (b - a); string M = "Assets/Art/Models/"; var data = ScriptableObject.CreateInstance<ScatterData>(); var layers = new Dictionary<string, ScatterField.Layer>();
            void Reg(string n, string model, int child, float cull, bool shadow, float rad = 0, float yo = 0) { var p = Prefab(n, M + model, child, cull, shadow, rad, yo); if (p) layers[n] = new ScatterField.Layer { prefab = p }; }
            foreach (var v in new[] { "a", "b", "c" }) { Reg("Fir_" + v, $"Conifers/Fir_{v}.fbx", -1, 0, true); Reg("FirNear_" + v, $"Conifers/Fir_{v}.fbx", -1, 0, true, .26f); Reg("FirYoung_" + v, $"Conifers/FirYoung_{v}.fbx", -1, 0, true, .12f); Reg("FirTiny_" + v, $"Conifers/FirTiny_{v}.fbx", -1, 0, true); }
            string F(string n) => $"{n}/{n}.fbx"; void Cl(string n, string model, int count, float rad, float s0, float s1, float lean, int seed) { var p = Clump(n, new[] { F(model) }, count, rad, s0, s1, lean, seed); layers[n] = new ScatterField.Layer { prefab = p }; }
            for (int i = 0; i < 4; i++) Cl("grassB_" + i, "grass_medium_02", 12, .36f, 1.2f, 2.1f, 22, 30 + i); for (int i = 0; i < 3; i++) Cl("shrubA_" + i, "shrub_03", 9, .34f, 1.3f, 2.4f, 24, 40 + i);
            for (int i = 0; i < 6; i++) { Reg("rockA_" + i, F("rock_moss_set_01"), i, .005f, true); Reg("rockB_" + i, F("rock_moss_set_02"), i, .005f, true); } Reg("boulder_0", F("boulder_01"), -1, .005f, true); Reg("boulder_1", F("namaqualand_boulder_02"), -1, .005f, true); Reg("stone_0", F("stone_01"), -1, .005f, false); for (int i = 0; i < 3; i++) Reg("branches_" + i, F("dry_branches_medium_01"), i, .005f, true); Reg("log_0", F("dead_tree_trunk"), -1, .005f, true); Reg("log_1", F("dead_tree_trunk_02"), -1, .005f, true); Reg("stump_0", F("tree_stump_01"), -1, .005f, true); Reg("stump_1", F("tree_stump_02"), -1, .005f, true);

            void Add(string n, float x, float z, float s, float sink = 0, float tilt = 3, bool follow = false, float yaw = -1) { if (!layers.TryGetValue(n, out var l)) return; Vector2 t = new(R(-tilt, tilt), R(-tilt, tilt)); if (follow) { float e = Mathf.Clamp(Reach(l.prefab) * s * .8f, .15f, 2.5f); t = Vector2.zero; float gx = (Height(x + e, z) - Height(x - e, z)) / (2 * e), gz = (Height(x, z + e) - Height(x, z - e)) / (2 * e); float yy = yaw < 0 ? R(0, 360) : yaw; var q = Quaternion.FromToRotation(Vector3.up, new Vector3(-gx, 1, -gz).normalized) * Quaternion.Euler(0, yy, 0); var eu = q.eulerAngles; l.items.Add(new ScatterField.Item { position = new(x, Rest(l.prefab, x, z, q, s) - sink * .4f, z), yaw = eu.y, scale = s, tilt = new(eu.x, eu.z) }); return; } l.items.Add(new ScatterField.Item { position = new(x, Height(x, z) - sink, z), yaw = yaw < 0 ? R(0, 360) : yaw, scale = s, tilt = t }); }
            string Abc() => "abc"[rng.Next(3)].ToString(); bool Cabin(float x, float z, float m) => x > -6.6f - m && x < 13f + m && z > -3.4f - m && z < 10.4f + m; bool View(float x, float z) => z < -2 && Mathf.Abs(x + 1) < 7 + -z * .3f && z > -40;  // the gap that keeps cabin and lake in sight of one another
            var trunks = new List<Vector2>();
            for (float gz = -298; gz < 298; gz += 3.7f) for (float gx = -298; gx < 298; gx += 3.7f)
            {
                float x = gx + R(-1.75f, 1.75f), z = gz + R(-1.75f, 1.75f), d = Shore(x, z); if (d < 3.2f + R(0, 3) || Cabin(x, z, 4.2f) || View(x, z) || Path(x, z) < 2.2f) continue; float near = new Vector2(x, z - 2).magnitude, dens = N(x, z, .03f, 20) * .7f + N(x, z, .12f, 31) * .5f; if (dens < .36f || near > 105 && rng.NextDouble() < .62) continue;
                double r = rng.NextDouble(); if (d < 14 && r < .35 || r < .14) Add("FirYoung_" + Abc(), x, z, R(.7f, 1.25f), .05f, 2.5f); else if (r < .2) Add("FirTiny_" + Abc(), x, z, R(.8f, 1.7f), .03f); else { string v = rng.NextDouble() < .45 ? "a" : rng.NextDouble() < .5 ? "b" : "c"; Add((near < 92 ? "FirNear_" : "Fir_") + v, x, z, R(.82f, 1.32f) * (d > 120 ? 1.15f : 1), .12f, 2); trunks.Add(new(x, z)); }
            }
            // what the snow has not covered: a few stiff shrubs and grass heads
            for (int i = 0; i < 2100; i++) { float an = R(0, 6.283f), rad = 7 + Mathf.Pow(R(0, 1), .7f) * 66, x = Mathf.Cos(an) * rad, z = Mathf.Sin(an) * rad, d = Shore(x, z); if (d < 1 || Cabin(x, z, .3f) || Path(x, z) < .9f || N(x, z, .14f, 44) < .45f) continue; double r = rng.NextDouble(); if (r < .5) Add("grassB_" + rng.Next(4), x, z, R(.5f, 1f), .06f, 8); else if (r < .82) Add("shrubA_" + rng.Next(3), x, z, R(.7f, 1.3f), .06f); else Add("FirTiny_" + Abc(), x, z, R(.4f, 1.2f), .06f); }
            foreach (var t in trunks.Where(t => new Vector2(t.x, t.y - 2).magnitude < 40)) if (rng.NextDouble() < .22) Add("branches_" + rng.Next(3), t.x + R(-1.4f, 1.4f), t.y + R(-1.4f, 1.4f), R(.5f, 1), .04f, 0, true);
            for (int i = 0; i < 420; i++) { float a = R(0, 6.283f), q = 8 + Mathf.Pow(R(0, 1), .7f) * 52, x = Mathf.Cos(a) * q, z = Mathf.Sin(a) * q, d = Shore(x, z); if (d < 1 || Cabin(x, z, 1.4f) || Path(x, z) < 1.4f) continue; double r = rng.NextDouble(); if (r < .2) Add("branches_" + rng.Next(3), x, z, R(.7f, 1.3f), .02f, 0, true); else if (r < .5) Add((rng.Next(2) == 0 ? "rockA_" : "rockB_") + rng.Next(6), x, z, R(.4f, 1.1f), .16f, 0, true); else if (r < .72) Add("log_" + rng.Next(2), x, z, R(.8f, 1.5f), .05f, 0, true); else if (r < .8) Add("stump_" + rng.Next(2), x, z, R(.6f, .95f), .06f, 0, true); else Add("FirTiny_" + Abc(), x, z, R(.5f, 1.3f), .03f); }
            // the waterline: boulders and broken stone, half drowned, all round the visible shore
            for (int i = 0; i < 2600; i++) { float x = R(-120, 130), z = R(-160, 0), d = Shore(x, z); if (d < -2.6f || d > 2.4f || Mathf.Abs(x + 5.2f) < 2.2f && z > -60) continue; bool close = z > -60 && Mathf.Abs(x) < 60; double r = rng.NextDouble(); if (r < .2) Add((rng.Next(2) == 0 ? "rockA_" : "rockB_") + rng.Next(6), x, z, R(.25f, .8f), R(.12f, .3f), 12); else if (r < .25) Add("boulder_" + rng.Next(2), x, z, R(.4f, 1), R(.2f, .5f), 10); else if (close && r < .75) Add("stone_0", x, z, R(.8f, 2.6f), .02f, 20); else if (close && r < .8) Add("log_" + rng.Next(2), x, z, R(.6f, 1.1f), .1f, 0, true); }
            data.layers = layers.Values.ToList(); string dp = $"Assets/Scenes/{scene}/Scatter.asset"; AssetDatabase.DeleteAsset(dp); AssetDatabase.CreateAsset(data, dp); var f = new GameObject("Forest"); f.transform.SetParent(parent, false); var sf = f.AddComponent<ScatterField>(); sf.data = data; sf.Build(); Debug.Log("[UM] scatter: " + data.layers.Sum(l => l.items.Count) + " objects, " + data.layers.Where(l => l.prefab.name.StartsWith("Fir")).Sum(l => l.items.Count) + " trees");
        }
    }
}
