using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object = UnityEngine.Object;

namespace UnwrittenMemories.EditorTools
{
    /// Makes Claire from the staged local content (Tools/claire/stage_claire.py): avatar, HDRP materials, meshes, the prefab, the test scene and the test build.
    /// Everything it writes goes to the git-ignored Assets/DazLocal/Claire; only this code is committed. Rig and avatar rules follow Naughty's DazImporter (FrogBox Games).
    public static class ClaireBuilder
    {
        const string Root = ClaireImport.Local, Clip = ClaireImport.Clips; public const string Prefab = Root + "/Claire.prefab", Scene = Root + "/Scenes/Cabin.unity", Product = "Unwritten Memories - Claire Prototype";
        /// Hue 5%, saturation 85%, brightness 55%: the owner's setting, read the way the Character Lab reads it.
        static readonly Color HairColour = Color.HSVToRGB(.05f, .85f, .55f);
        static Dictionary<string, object> spec; static readonly Dictionary<string, Material> mats = new();

        [MenuItem("Unwritten Memories/Claire prototype/1 Build Claire (local content)")]
        public static string Build()
        {
            if (!File.Exists(Root + "/claire.json")) return "No staged content: run Tools/claire/stage_claire.py first."; AssetDatabase.Refresh(); spec = (Dictionary<string, object>)MiniJson.Parse(File.ReadAllText(Root + "/claire.json")); string body = Root + "/Models/Claire_Body.fbx"; TPose(body);
            foreach (var d in new[] { "Materials", "Meshes", "Scenes" }) Directory.CreateDirectory(Root + "/" + d); AssetDatabase.Refresh(); mats.Clear(); foreach (var (k, v) in spec.D("materials")) mats[k] = Paint(v);
            var g = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(body)); g.name = "Claire"; var o = new GameObject("Claire"); try { var say = Assemble(o, g); AssetDatabase.SaveAssets(); return say; } finally { Object.DestroyImmediate(o); AssetDatabase.SaveAssets(); }
        }

        // ---------------------------------------------------------------- avatar
        static readonly (string bone, string human)[] Map = Bones().ToArray();
        static IEnumerable<(string, string)> Bones()
        {
            foreach (var p in new[] { ("hip", "Hips"), ("spine1", "Spine"), ("spine3", "Chest"), ("spine4", "UpperChest"), ("neck1", "Neck"), ("head", "Head") }) yield return p;
            foreach (var (s, side) in new[] { ("l_", "Left"), ("r_", "Right") })
            {
                foreach (var (b, h) in new[] { ("shoulder", "Shoulder"), ("upperarm", "UpperArm"), ("forearm", "LowerArm"), ("hand", "Hand"), ("thigh", "UpperLeg"), ("shin", "LowerLeg"), ("foot", "Foot"), ("toes", "Toes") }) yield return (s + b, side + h);
                foreach (var (b, h) in new[] { ("thumb", "Thumb"), ("index", "Index"), ("mid", "Middle"), ("ring", "Ring"), ("pinky", "Little") }) { yield return ($"{s}{b}1", $"{side} {h} Proximal"); yield return ($"{s}{b}2", $"{side} {h} Intermediate"); yield return ($"{s}{b}3", $"{side} {h} Distal"); }
            }
        }
        internal static HumanDescription Description(SkeletonBone[] skeleton) => new() { human = Map.Select(p => new HumanBone { boneName = p.bone, humanName = p.human, limit = new HumanLimit { useDefaultValues = true } }).ToArray(), skeleton = skeleton, upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f, armStretch = .05f, legStretch = .05f };
        internal static string Stamp(string path) { var f = new FileInfo(path); return $"tpose {f.Length} {f.LastWriteTimeUtc.Ticks}"; }
        /// The figure is exported with lowered arms; the avatar needs them straight out.
        static void TPose(string path)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(path); if (mi.userData == Stamp(path)) return; var model = AssetDatabase.LoadAssetAtPath<GameObject>(path); var go = Object.Instantiate(model);
            try
            {
                var t = Index(go.transform); var side = new Vector3(Mathf.Sign(t["l_upperarm"].position.x - t["r_upperarm"].position.x), 0, 0);
                foreach (var (s, dir) in new[] { ("l_", side), ("r_", -side) }) { Align(t[s + "upperarm"], t[s + "forearm"].position, dir); Align(t[s + "forearm"], t[s + "hand"].position, dir); Align(t[s + "hand"], t[s + "mid1"].position, dir); }
                mi.humanDescription = Description(go.GetComponentsInChildren<Transform>(true).Select(x => new SkeletonBone { name = x == go.transform ? model.name : x.name, position = x.localPosition, rotation = x.localRotation, scale = x.localScale }).ToArray()); mi.userData = Stamp(path); mi.SaveAndReimport();
            }
            finally { Object.DestroyImmediate(go); }
        }
        static void Align(Transform bone, Vector3 child, Vector3 dir) { var c = child - bone.position; if (c.sqrMagnitude > 1e-10f) bone.rotation = Quaternion.FromToRotation(c.normalized, dir) * bone.rotation; }
        static Dictionary<string, Transform> Index(Transform root) => root.GetComponentsInChildren<Transform>(true).GroupBy(x => x.name).ToDictionary(g => g.Key, g => g.First());

        // ---------------------------------------------------------------- materials
        static Material Paint(object v)
        {
            string name = v.S("name"), type = v.S("type"), path = $"{Root}/Materials/{name}.mat"; bool hair = type == "hair", see = type is "wet" or "blend"; var package = "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipelineResources/";
            var shader = hair ? AssetDatabase.LoadAssetAtPath<Shader>(package + "ShaderGraph/Hair.shadergraph") : Shader.Find("HDRP/Lit"); var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (!m) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); } else { m.shader = shader; m.shaderKeywords = new string[0]; }
            Texture2D T(string k) => v.S(k) is string p ? AssetDatabase.LoadAssetAtPath<Texture2D>(p) : null; var c = v.L("color"); var col = c == null ? Color.white : new Color((float)(double)c[0], (float)(double)c[1], (float)(double)c[2]);
            if (hair)
            {
                m.SetColor("_BaseColor", col * HairColour); m.SetTexture("_BaseColorMap", T("base")); float cut = name == "Claire_HairCap" ? .13f : .35f; /* the scalp layer is a third opaque all over */ foreach (var k in new[] { "_AlphaClipThreshold", "_AlphaClipThresholdDepthPrepass", "_AlphaThresholdShadow" }) m.SetFloat(k, cut); m.SetFloat("_SmoothnessMin", .25f); m.SetFloat("_SmoothnessMax", .5f); m.SetColor("_SpecularColor", Color.Lerp(HairColour, Color.white, .35f)); m.SetFloat("_Specular", .35f); m.SetFloat("_SecondarySpecular", .3f); m.SetColor("_TransmissionColor", HairColour * .5f); m.SetFloat("_TransmissionRim", .15f);
                HDMaterial.SetSurfaceType(m, false); HDMaterial.SetAlphaClipping(m, true); if (m.HasProperty("_DoubleSidedEnable")) m.SetFloat("_DoubleSidedEnable", 1); HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); return m;
            }
            m.SetColor("_BaseColor", col); m.SetTexture("_BaseColorMap", T("base")); var n = T("normal"); m.SetTexture("_NormalMap", n); m.SetFloat("_NormalScale", type == "skin" ? .85f : 1); var mask = T("mask"); m.SetTexture("_MaskMap", mask); m.SetFloat("_Metallic", 0); m.SetFloat("_Smoothness", (float)v.N("smoothness", .5)); m.SetFloat("_SmoothnessRemapMin", 0); m.SetFloat("_SmoothnessRemapMax", 1); m.SetFloat("_MetallicRemapMin", 0); m.SetFloat("_MetallicRemapMax", 1);
            if (type is "skin" or "mouth") { HDMaterial.SetMaterialType(m, MaterialId.LitSSS); HDMaterial.SetDiffusionProfile(m, AssetDatabase.LoadAssetAtPath<DiffusionProfileSettings>(package + "SkinDiffusionProfile.asset")); m.SetFloat("_SubsurfaceMask", 1); m.SetFloat("_TransmissionEnable", 0); } else HDMaterial.SetMaterialType(m, MaterialId.LitStandard);
            if (type == "cloth") m.SetFloat("_DoubleSidedEnable", 1); if (type == "mouth") m.SetFloat("_SmoothnessRemapMax", .55f);
            if (type == "wet") { m.SetColor("_BaseColor", new Color(1, 1, 1, .015f)); m.SetFloat("_Smoothness", .96f); }
            HDMaterial.SetSurfaceType(m, see); if (see) { m.SetFloat("_BlendMode", 0); m.SetFloat("_EnableBlendModePreserveSpecularLighting", type == "wet" ? 1 : 0); m.SetFloat("_TransparentSortPriority", type == "wet" ? 1 : 0); m.SetFloat("_ReceivesSSRTransparent", 0); if (type == "blend") { m.SetFloat("_DoubleSidedEnable", 1); m.SetFloat("_TransparentZWrite", 0); } }
            HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); return m;
        }

        // ---------------------------------------------------------------- meshes
        static string Plain(string n) { int d = n.LastIndexOf('.'); return d > 0 && n[(d + 1)..].All(char.IsDigit) ? n[..d] : n; }
        static bool Wanted(string shape) => shape.StartsWith("expr_") || spec.L("correctives").Any(c => c.S("shape") == shape);
        /// A copy with some of the surfaces, without the skin that clothing covers, and without the shapes that Claire has no use for.
        static Mesh Take(Mesh s, int[] subs, string name, HashSet<int> hide, Dictionary<string, Vector3[]> extra = null, HashSet<int> skip = null)
        {
            var ids = new List<Vector2>(); if (hide != null) s.GetUVs(1, ids); bool Covered(int v) => hide != null && hide.Contains(Mathf.RoundToInt(ids[v].x)); var tris = subs.Select(i => { var t = s.GetTriangles(i); var k = new List<int>(t.Length); for (int a = 0; a < t.Length; a += 3) if (!(skip != null && skip.Contains(t[a])) && !(Covered(t[a]) && Covered(t[a + 1]) && Covered(t[a + 2]))) { k.Add(t[a]); k.Add(t[a + 1]); k.Add(t[a + 2]); } return k; }).ToArray();
            var to = new int[s.vertexCount]; Array.Fill(to, -1); var from = new List<int>(); foreach (var t in tris) for (int i = 0; i < t.Count; i++) { if (to[t[i]] < 0) { to[t[i]] = from.Count; from.Add(t[i]); } t[i] = to[t[i]]; } T[] Pick<T>(T[] a) => a.Length == 0 ? a : from.Select(i => a[i]).ToArray();
            var m = new Mesh { name = name, indexFormat = from.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.vertices = Pick(s.vertices); bool cards = name == "Claire_Hair"; var weld = cards ? null : Weld(s.vertices); var faces = s.triangles; var flat = cards ? s.normals : Normals(s.vertices, faces, weld); m.normals = Pick(flat); m.uv = Pick(s.uv); m.boneWeights = Pick(s.boneWeights); m.bindposes = s.bindposes; m.subMeshCount = tris.Length; for (int i = 0; i < tris.Length; i++) m.SetTriangles(tris[i], i);
            var real = m.vertices; m.vertices = real.Select(p => p * Large).ToArray(); m.RecalculateTangents(); m.vertices = real;   // large: small triangles are skipped otherwise
            Vector3[] rest = s.vertices, bent = new Vector3[s.vertexCount]; Vector3[] dv = new Vector3[s.vertexCount], dn = new Vector3[s.vertexCount], dt = new Vector3[s.vertexCount]; for (int b = 0; b < s.blendShapeCount; b++) { string n = s.GetBlendShapeName(b); n = n[(n.LastIndexOf('.') + 1)..]; if (!Wanted(n) || extra != null && extra.ContainsKey(n)) continue; s.GetBlendShapeFrameVertices(b, s.GetBlendShapeFrameCount(b) - 1, dv, dn, dt); var v = Pick(dv); if (v.All(x => x.sqrMagnitude < 1e-12f)) continue; if (!cards) { for (int i = 0; i < bent.Length; i++) bent[i] = rest[i] + dv[i]; var nb = Normals(bent, faces, weld); for (int i = 0; i < nb.Length; i++) dn[i] = nb[i] - flat[i]; } m.AddBlendShapeFrame(n, 100, v, Pick(dn), null); }
            if (extra != null) foreach (var (n, d) in extra) m.AddBlendShapeFrame(n, 100, Pick(d), null, null); m.RecalculateBounds(); string path = $"{Root}/Meshes/{name}.asset"; if (File.Exists(path) && !AssetDatabase.DeleteAsset(path)) throw new Exception("cannot replace " + path);   // copying over an existing mesh asset silently kept the old one
            var wanted = m.normals; AssetDatabase.CreateAsset(m, path); AssetDatabase.SaveAssetIfDirty(m); var kept = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (!kept || !kept.normals.SequenceEqual(wanted)) throw new Exception(path + " was not written as computed"); return kept;
        }
        const float Large = 1e5f;
        /// Vertices in the same place (texture seams) share one normal.
        static int[] Weld(Vector3[] v) { var seen = new Dictionary<Vector3, int>(); return v.Select((p, i) => { if (seen.TryGetValue(p, out int k)) return k; seen[p] = i; return i; }).ToArray(); }
        /// Smooth normals, weighted by area and angle. Unity's own calculation leaves out very small triangles: most of the eyes, teeth, lashes and brows, which then shine like chrome.
        static Vector3[] Normals(Vector3[] v, int[] t, int[] weld)
        {
            var own = new Vector3[v.Length]; var all = new Vector3[v.Length]; var sum = new float[v.Length];
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]] * Large, b = v[t[i + 1]] * Large, c = v[t[i + 2]] * Large, f = Vector3.Cross(b - a, c - a); if (f == default) continue;
                for (int k = 0; k < 3; k++) { var (p, q, r) = k == 0 ? (a, b, c) : k == 1 ? (b, c, a) : (c, a, b); var w = f * (Vector3.Angle(q - p, r - p) * Mathf.Deg2Rad); int j = t[i + k]; own[j] += w; all[weld[j]] += w; sum[weld[j]] += w.magnitude; }
            }
            Vector3 Unit(Vector3 x) { float l = x.magnitude; return l > 1e-12f ? x / l : Vector3.up; }
            return Enumerable.Range(0, v.Length).Select(i => Unit(all[weld[i]].magnitude > .2f * sum[weld[i]] ? all[weld[i]] : own[i])).ToArray();   // two sheets back to back keep their own sides
        }
        /// Ribbons that stand more than 3.7 cm off the skull: a single flyaway loop on the crown, which as a ribbon reads as wire.
        static HashSet<int> Stray(SkinnedMeshRenderer hair, SkinnedMeshRenderer skin, out int count)
        {
            var m = hair.sharedMesh; var v = m.vertices.Select(hair.transform.TransformPoint).ToArray(); float top = v.Max(p => p.y); var skull = skin.sharedMesh.vertices.Select(skin.transform.TransformPoint).Where(p => p.y > top - .12f).ToArray(); var up = Enumerable.Range(0, v.Length).ToArray(); int Find(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; }
            for (int s = 0; s < m.subMeshCount; s++) { var t = m.GetTriangles(s); for (int i = 0; i < t.Length; i += 3) { up[Find(t[i])] = Find(t[i + 1]); up[Find(t[i + 1])] = Find(t[i + 2]); } }
            var bad = Enumerable.Range(0, v.Length).Where(i => v[i].y > top - .03f && skull.Min(p => (p - v[i]).sqrMagnitude) > .037f * .037f).Select(Find).ToHashSet(); count = bad.Count; return Enumerable.Range(0, v.Length).Where(i => bad.Contains(Find(i))).ToHashSet();
        }
        /// The brow cards come without expressions: each hair takes over the movement of the skin it grows from.
        static Dictionary<string, Vector3[]> FollowSkin(SkinnedMeshRenderer hairs, SkinnedMeshRenderer skin)
        {
            var S = skin.sharedMesh; var H = hairs.sharedMesh; var a = skin.localToWorldMatrix; var b = hairs.localToWorldMatrix; var back = b.inverse; var sv = S.vertices.Select(v => a.MultiplyPoint3x4(v)).ToArray(); var hv = H.vertices.Select(v => b.MultiplyPoint3x4(v)).ToArray(); var box = new Bounds(hv[0], Vector3.zero); foreach (var v in hv) box.Encapsulate(v); box.Expand(.03f); var near = Enumerable.Range(0, sv.Length).Where(i => box.Contains(sv[i])).ToArray();
            var who = new (int i, float w)[hv.Length][]; for (int i = 0; i < hv.Length; i++) { var p = hv[i]; var k = near.Select(j => (j, d: (sv[j] - p).sqrMagnitude)).OrderBy(x => x.d).Take(6).Select(x => (x.j, w: 1 / (x.d + 1e-7f))).ToArray(); float sum = k.Sum(x => x.w); who[i] = k.Select(x => (x.j, x.w / sum)).ToArray(); }
            var o = new Dictionary<string, Vector3[]>(); var dv = new Vector3[S.vertexCount]; for (int s = 0; s < S.blendShapeCount; s++) { string n = S.GetBlendShapeName(s); n = n[(n.LastIndexOf('.') + 1)..]; if (!n.StartsWith("expr_")) continue; S.GetBlendShapeFrameVertices(s, S.GetBlendShapeFrameCount(s) - 1, dv, null, null); var d = new Vector3[hv.Length]; float most = 0; for (int i = 0; i < d.Length; i++) { Vector3 x = default; foreach (var (j, w) in who[i]) x += dv[j] * w; d[i] = back.MultiplyVector(a.MultiplyVector(x)); most = Mathf.Max(most, x.sqrMagnitude); } if (most > 1e-10f) o[n] = d; } return o;
        }

        // ---------------------------------------------------------------- the prefab
        static string Assemble(GameObject o, GameObject g)
        {
            string say = ""; g.name = "Model"; g.transform.SetParent(o.transform, false); var bones = Index(g.transform); var all = new List<SkinnedMeshRenderer>(); var face = new List<SkinnedMeshRenderer>(); var hide = new HashSet<int>(spec.L("hideBodyVertices").Select(x => (int)(double)x));
            var anim = g.GetComponent<Animator>(); if (!anim || !anim.avatar || !anim.avatar.isValid || !anim.avatar.isHuman) return "FAILED: the avatar is not a valid humanoid"; anim.cullingMode = AnimatorCullingMode.AlwaysAnimate; anim.applyRootMotion = true; anim.updateMode = AnimatorUpdateMode.Normal;
            string[] Surfaces(SkinnedMeshRenderer r) => r.sharedMaterials.Select(x => Plain(x.name)).ToArray();
            SkinnedMeshRenderer Add(SkinnedMeshRenderer src, string part, string name, Func<string, bool> which, bool ofFace, bool shadow = true, HashSet<int> cover = null, Dictionary<string, Vector3[]> extra = null, HashSet<int> skip = null)
            {
                var names = Surfaces(src); var subs = Enumerable.Range(0, names.Length).Where(i => which(names[i])).ToArray(); if (subs.Length == 0) throw new Exception($"{part}: no surface for {name} among {string.Join(", ", names)}"); var h = new GameObject(name) { layer = 2 }; h.transform.SetParent(g.transform, false); var top = src.transform; while (top.parent) top = top.parent; if (src.transform.IsChildOf(g.transform)) top = g.transform; h.transform.SetLocalPositionAndRotation(top.InverseTransformPoint(src.transform.position), Quaternion.Inverse(top.rotation) * src.transform.rotation); h.transform.localScale = src.transform.lossyScale; var r = h.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = Take(src.sharedMesh, subs, "Claire_" + name, cover, extra, skip);
                r.sharedMaterials = subs.Select(i => mats.TryGetValue(part + "/" + names[i], out var x) ? x : throw new Exception($"no material for {part}/{names[i]}")).ToArray(); r.bones = src.bones.Select(b => Bone(b, bones, src.transform.root)).ToArray(); r.rootBone = bones["hip"]; r.localBounds = Around(r); r.quality = SkinQuality.Bone4; r.updateWhenOffscreen = false; r.skinnedMotionVectors = true; r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.BlendProbes; all.Add(r); if (ofFace) face.Add(r); return r;
            }
            var own = g.GetComponentsInChildren<SkinnedMeshRenderer>(true).ToDictionary(r => r.name); SkinnedMeshRenderer skin = own["G9_body"];
            Add(skin, "body", "Head", n => n is "Head" or "Mouth Cavity", true); Add(skin, "body", "Body", n => n is not ("Head" or "Mouth Cavity"), false, true, hide); var eyes = Add(own["G9_eyes"], "eyes", "Eyes", n => !n.Contains("Moisture"), true); Add(own["G9_eyes"], "eyes", "Eyes Wet", n => n.Contains("Moisture"), true, false); Add(own["G9_mouth"], "mouth", "Mouth", _ => true, true); Add(own["G9_tear"], "tear", "Tear", _ => true, true, false);
            var temp = new List<GameObject>();
            foreach (var (part, file) in spec.D("models"))
            {
                if (part == "body") continue; var w = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Models/{file}")); w.transform.SetPositionAndRotation(g.transform.position, g.transform.rotation); temp.Add(w); var r = w.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
                float off = r.bones.Max(b => bones.TryGetValue(b.name, out var x) ? (x.position - b.position).magnitude : 0); if (off > .002f) say += $"\n{part}: rest pose differs by {off * 1000:0.0} mm";
                if (part == "Hair") { Add(r, part, "Hair", n => n == "HairCards", true, true, null, null, Stray(r, skin, out int gone)); say += $"\n{gone} stray ribbon left out of the hair"; Add(r, part, "Hair Cap", n => n != "HairCards", true, false); } else Add(r, part, part, _ => true, part is "Lashes" or "Brows", part is not ("Lashes" or "Brows"), null, part == "Brows" ? FollowSkin(r, skin) : null);
            }
            foreach (var t in temp) Object.DestroyImmediate(t); foreach (var r in own.Values) Object.DestroyImmediate(r.gameObject);

            var c = o.AddComponent<Claire>(); c.animator = anim; c.model = g.transform; c.head = bones["head"]; c.neck = bones["neck1"]; c.leftEye = bones["l_eye"]; c.rightEye = bones["r_eye"]; c.face = face.ToArray(); c.body = all.Except(face).ToArray();
            o.AddComponent<Naughty.Motion.MotionPlayer>(); o.AddComponent<Naughty.Motion.MotionRig>(); var mo = o.AddComponent<ClaireMotion>(); say += Clips(mo, anim); mo.sole = -c.body.First(r => r.name == "Shoes").sharedMesh.vertices.Min(v => c.body.First(r => r.name == "Shoes").transform.TransformPoint(v).y); say += $"\nsole {mo.sole * 100:0.0} cm";
            c.eyeHeight = (c.leftEye.position.y + c.rightEye.position.y) / 2 + mo.sole; Face(o.AddComponent<ClaireFace>(), all, eyes, c); o.AddComponent<ClaireLips>(); say += Rig(o.AddComponent<ClaireCorrectives>(), g, bones, all); say += Hair(o.AddComponent<ClaireHair>(), bones, all.First(r => r.name == "Hair"));
            foreach (var t in o.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2; PrefabUtility.SaveAsPrefabAsset(o, Prefab);
            return $"Claire: {all.Count} meshes, {all.Sum(r => r.sharedMesh.vertexCount)} vertices, {all.Sum(r => Enumerable.Range(0, r.sharedMesh.subMeshCount).Sum(i => (int)r.sharedMesh.GetIndexCount(i)) / 3)} triangles, eyes at {c.eyeHeight:0.000} m, face channels {o.GetComponent<ClaireFace>().channels.Length}, lids {o.GetComponent<ClaireFace>().lidsPerDegree:0.0000} per degree" + say;
        }
        static Transform Bone(Transform b, Dictionary<string, Transform> bones, Transform root)
        {
            if (bones.TryGetValue(b.name, out var x)) return x; var up = Bone(b.parent, bones, root); var n = new GameObject(b.name).transform; n.SetParent(up, false); n.localPosition = b.localPosition; n.localRotation = b.localRotation; n.localScale = b.localScale; return bones[b.name] = n;
        }
        /// Generous: arms up, seated or crouched, she is never culled while part of her is in view.
        static Bounds Around(SkinnedMeshRenderer r) => new(Vector3.zero, Vector3.one * 2.6f / Mathf.Max(1e-4f, r.rootBone.lossyScale.x));

        static string Clips(ClaireMotion m, Animator a)
        {
            var clips = AssetDatabase.LoadAllAssetsAtPath(Clip + "/UAL1_Standard_RM.fbx").OfType<AnimationClip>().Where(c => !c.name.StartsWith("__")).ToDictionary(c => c.name[(c.name.LastIndexOf('|') + 1)..]); AnimationClip G(string n) => clips.TryGetValue(n, out var c) ? c : throw new Exception("no clip " + n + " among " + string.Join(", ", clips.Keys));
            m.idle = G("Idle_Loop"); m.walk = G("Walk_Loop"); m.run = G("Jog_Fwd_Loop"); m.crouchIdle = G("Crouch_Idle_Loop"); m.crouchWalk = G("Crouch_Fwd_Loop"); m.sitEnter = G("Sitting_Enter"); m.sitIdle = G("Sitting_Idle_Loop"); m.sitExit = G("Sitting_Exit"); m.hands = AssetDatabase.LoadAssetAtPath<AnimationClip>(Clip + "/Hands_Relaxed.anim");
            var temp = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Models/Claire_Body.fbx")); float Pace(AnimationClip c) { temp.transform.position = Vector3.zero; c.SampleAnimation(temp, 0); var from = temp.transform.position; c.SampleAnimation(temp, c.length); return Vector3.ProjectOnPlane(temp.transform.position - from, Vector3.up).magnitude / c.length; } m.walkPace = Pace(m.walk); m.runPace = Pace(m.run); m.crouchPace = Pace(m.crouchWalk); Object.DestroyImmediate(temp); return $"\nhuman scale {a.humanScale:0.000}, pace: walk {m.walkPace:0.00}, run {m.runPace:0.00}, crouched {m.crouchPace:0.00} m/s; looping {m.walk.isLooping}/{m.idle.isLooping}, sit {m.sitEnter.length:0.0}+{m.sitExit.length:0.0} s";
        }
        static void Face(ClaireFace f, List<SkinnedMeshRenderer> all, SkinnedMeshRenderer eyes, Claire c)
        {
            var l = new List<ClaireFace.Channel>(); foreach (var e in spec.L("expressions"))
            {
                string id = e.S("id")["expr_".Length..]; var parts = new List<ClaireFace.Part>(); foreach (var r in all) { if (id.StartsWith("EyeLook") && r.name.StartsWith("Eyes")) continue; int I(string n) => n == null ? -1 : r.sharedMesh.GetBlendShapeIndex(n); int p = I(e.S("pos")), q = I(e.S("neg")); if (p >= 0 || q >= 0) parts.Add(new() { mesh = r, pos = p, neg = q }); }
                if (parts.Count > 0) l.Add(new() { id = id, parts = parts.ToArray() }); else Debug.LogWarning("[Claire] no mesh carries " + id);
            }
            f.channels = l.ToArray();
            // how far the figure's own "look up/down" turns the eye: the lids then follow the eye bones by the same measure
            var m = eyes.sharedMesh; int s = m.GetBlendShapeIndex("expr_EyeLookUpDown__pos"); if (s < 0) return; var dv = new Vector3[m.vertexCount]; m.GetBlendShapeFrameVertices(s, 0, dv, null, null); var v = m.vertices; var t = eyes.transform; int front = 0; float best = -1e9f; for (int i = 0; i < v.Length; i++) { float z = t.TransformPoint(v[i]).z; if (z > best) { best = z; front = i; } }
            var p0 = t.TransformPoint(v[front]); var pivot = p0.x * c.leftEye.position.x > 0 ? c.leftEye.position : c.rightEye.position; var p1 = p0 + t.TransformVector(dv[front]); float deg = (Mathf.Asin((p1 - pivot).normalized.y) - Mathf.Asin((p0 - pivot).normalized.y)) * Mathf.Rad2Deg; if (Mathf.Abs(deg) > 3) f.lidsPerDegree = 1 / deg;
        }
        static string Rig(ClaireCorrectives k, GameObject g, Dictionary<string, Transform> bones, List<SkinnedMeshRenderer> all)
        {
            var fit = Fit(g.transform, spec.D("bonesDaz"), bones, out float miss); var root = g.transform; var ids = new Dictionary<string, int>(); var frames = new List<ClaireCorrectives.Frame>();
            foreach (var (name, j) in spec.D("joints"))
            {
                if (!bones.TryGetValue(name, out var b)) continue; var a = j.L("orientation"); float D(int i) => (float)(double)a[i]; Vector3 Axis(Vector3 v) => fit.MultiplyVector(Turn(2, D(2), Turn(1, D(1), Turn(0, D(0), v)))).normalized; ids[name] = frames.Count; var q = Quaternion.Inverse(root.rotation);
                frames.Add(new() { bone = b, rest = q * b.rotation, parentRest = q * b.parent.rotation, x = Axis(Vector3.right), y = Axis(Vector3.up), z = Axis(Vector3.forward), order = j.S("order") });
            }
            k.frames = frames.ToArray(); k.twists = spec.L("twists").Where(t => ids.ContainsKey(t.S("bone")) && ids.ContainsKey(t.S("source"))).Select(t => new ClaireCorrectives.Twist { bone = ids[t.S("bone")], source = ids[t.S("source")], factor = (float)t.N("factor", 1) }).ToArray(); int lost = 0;
            k.shapes = spec.L("correctives").Select(s => new ClaireCorrectives.Shape { name = s.S("shape"), targets = all.Select(r => new ClaireCorrectives.Target { mesh = r, index = r.sharedMesh.GetBlendShapeIndex(s.S("shape")) }).Where(t => t.index >= 0).ToArray(), terms = s.L("terms").Select(t => { if (!ids.TryGetValue(t.S("bone"), out int i)) { i = -1; lost++; } return new ClaireCorrectives.Term { joint = i, axis = (int)t.N("axis"), keys = t.L("keys").Select(x => (List<object>)x).Select(x => new Vector2((float)(double)x[0], (float)(double)x[1])).ToArray() }; }).ToArray() }).Where(s => s.targets.Length > 0).ToArray();
            return $"\njoints {frames.Count} (fit within {miss * 1000:0.0} mm), twists {k.twists.Length}, joint shapes {k.shapes.Length}, terms without a bone {lost}";
        }
        static Vector3 Turn(int axis, float degrees, Vector3 v) { float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad); int i = (axis + 1) % 3, j = (axis + 2) % 3; var r = v; r[i] = c * v[i] - s * v[j]; r[j] = s * v[i] + c * v[j]; return r; }
        /// Least-squares map from the source application's space to the model's, from the joints both know.
        static Matrix4x4 Fit(Transform root, Dictionary<string, object> theirs, Dictionary<string, Transform> bones, out float miss)
        {
            var p = theirs.Where(x => bones.ContainsKey(x.Key)).Select(x => { var a = (List<object>)x.Value; return (b: new Vector3((float)(double)a[0], (float)(double)a[1], (float)(double)a[2]), u: root.InverseTransformPoint(bones[x.Key].position)); }).ToList(); Vector3 bc = default, uc = default; foreach (var x in p) { bc += x.b / p.Count; uc += x.u / p.Count; }
            var S = new double[3, 3]; var U = new double[3, 3]; foreach (var x in p) for (int r = 0; r < 3; r++) for (int c = 0; c < 3; c++) { S[r, c] += (double)(x.b - bc)[r] * (x.b - bc)[c]; U[r, c] += (double)(x.u - uc)[r] * (x.b - bc)[c]; }
            double det = 0; var inv = new double[3, 3]; for (int i = 0; i < 3; i++) det += S[0, i] * (S[1, (i + 1) % 3] * S[2, (i + 2) % 3] - S[1, (i + 2) % 3] * S[2, (i + 1) % 3]); for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) inv[j, i] = (S[(i + 1) % 3, (j + 1) % 3] * S[(i + 2) % 3, (j + 2) % 3] - S[(i + 1) % 3, (j + 2) % 3] * S[(i + 2) % 3, (j + 1) % 3]) / det;
            var m = Matrix4x4.identity; for (int r = 0; r < 3; r++) for (int c = 0; c < 3; c++) { double v = 0; for (int k = 0; k < 3; k++) v += U[r, k] * inv[k, c]; m[r, c] = (float)v; } var t = uc - m.MultiplyVector(bc); m.SetColumn(3, new Vector4(t.x, t.y, t.z, 1)); miss = p.Max(x => (m.MultiplyPoint3x4(x.b) - x.u).magnitude); return m;
        }
        static string Hair(ClaireHair h, Dictionary<string, Transform> bones, SkinnedMeshRenderer r)
        {
            var mesh = r.sharedMesh; var w = mesh.boneWeights; var v = mesh.vertices; var sum = new Dictionary<Transform, (Vector3 p, float w)>(); for (int i = 0; i < w.Length; i++) foreach (var (b, k) in new[] { (w[i].boneIndex0, w[i].weight0), (w[i].boneIndex1, w[i].weight1), (w[i].boneIndex2, w[i].weight2), (w[i].boneIndex3, w[i].weight3) }) { if (k < .2f) continue; var t = r.bones[b]; if (!t.name.StartsWith("PLSH")) continue; sum.TryGetValue(t, out var s); sum[t] = (s.p + r.transform.TransformPoint(v[i]) * k, s.w + k); }
            var strands = bones.Values.Where(b => b && b.name.StartsWith("PLSH")).ToHashSet(); var chains = new List<ClaireHair.Chain>(); foreach (var b in strands.Where(b => !strands.Contains(b.parent) || b.parent.Cast<Transform>().First(strands.Contains) != b)) { var c = new List<Transform>(); for (var x = b; x; x = x.Cast<Transform>().FirstOrDefault(strands.Contains)) c.Add(x); var last = c[^1]; Vector3 tip = sum.TryGetValue(last, out var s) ? last.position + (s.p / s.w - last.position) * 1.8f : last.position + Vector3.down * .08f; chains.Add(new() { bones = c.ToArray(), tip = last.InverseTransformPoint(tip) }); }
            h.chains = chains.ToArray(); ClaireHair.Ball B(string n, Vector3 off, float rad) => new() { bone = bones[n], offset = bones[n].InverseTransformPoint(bones[n].position + off), radius = rad };
            h.balls = new[] { B("neck1", new(0, .02f, .01f), .058f), B("neck2", new(0, .02f, .01f), .056f), B("spine4", new(0, -.03f, .03f), .115f), B("l_upperarm", new(0, -.01f, 0), .062f), B("r_upperarm", new(0, -.01f, 0), .062f), B("spine3", new(.06f, .02f, .06f), .095f), B("spine3", new(-.06f, .02f, .06f), .095f) }; return "\nhair chains: " + string.Join("; ", chains.Select(c => string.Join(">", c.bones.Select(b => b.name["PLSH_".Length..]))));
        }

        // ---------------------------------------------------------------- the test scene
        [MenuItem("Unwritten Memories/Claire prototype/2 Build the test scene")]
        public static string TestScene()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab); if (!prefab) return "Build Claire first."; Directory.CreateDirectory(Root + "/Scenes"); AssetDatabase.DeleteAsset(Scene); if (!AssetDatabase.CopyAsset($"Assets/Scenes/{Game.Scene}.unity", Scene)) return "The cabin scene could not be copied."; var s = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
            var home = Object.FindFirstObjectByType<Property>(FindObjectsInactive.Include); home.enabled = false; var pc = home.player; var body = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, pc.transform)).GetComponent<Claire>(); body.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); pc.eye = body.eyeHeight; pc.crouchEye = 1; pc.cam.transform.localPosition = Vector3.up * pc.eye;
            var view = pc.gameObject.AddComponent<ClaireView>(); view.claire = body; var stage = new GameObject("Claire stage").AddComponent<ClaireStage>(); stage.claire = body; stage.view = view; var panel = stage.gameObject.AddComponent<ClairePanel>(); panel.claire = body; panel.view = view; var house = Object.FindFirstObjectByType<House>(FindObjectsInactive.Include); var at = house.nodes.First(n => n.name == "liv_a").at; var st = new GameObject("Start").transform; st.SetParent(stage.transform); st.SetPositionAndRotation(at + Vector3.up * .08f, Quaternion.Euler(0, 0, 0)); stage.start = st;
            string say = Seats(body.GetComponent<ClaireMotion>()); EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); return "scene saved, start " + at + say;
        }
        /// Finds where one can sit on each piece of furniture from its own shape: the back is the high side, the seat the level in front of it.
        static string Seats(ClaireMotion m)
        {
            string say = ""; m.seats.Clear(); foreach (var f in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(t => new[] { "sofa_02", "ArmChair_01", "painted_wooden_bench", "painted_wooden_chair_01" }.Any(n => t.name.StartsWith(n)) && t.GetComponentInChildren<MeshFilter>() && !(t.parent && t.parent.name.StartsWith(t.name[..5]))).OrderBy(t => t.name).ThenBy(t => t.position.x))
            {
                var temp = new List<MeshCollider>(); foreach (var mf in f.GetComponentsInChildren<MeshFilter>()) { if (!mf.sharedMesh || mf.name.Contains("LOD1") || mf.name.Contains("LOD2")) continue; var c = mf.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = mf.sharedMesh; temp.Add(c); }
                try
                {
                    Physics.SyncTransforms(); if (temp.Count == 0) continue; var box = new Bounds(f.position, Vector3.zero); foreach (var r in f.GetComponentsInChildren<MeshRenderer>()) box.Encapsulate(r.bounds); float Top(Vector3 p) { float best = float.NaN; foreach (var c in temp) if (c.Raycast(new Ray(new Vector3(p.x, box.max.y + .1f, p.z), Vector3.down), out var h, 3) && (float.IsNaN(best) || h.point.y > best)) best = h.point.y; return best; }
                    Vector3 mid = new(box.center.x, 0, box.center.z), back = default; float seat = Top(mid), high = -1; foreach (var d in new[] { f.right, -f.right, f.forward, -f.forward }) { var dir = Vector3.ProjectOnPlane(d, Vector3.up).normalized; float reach = Mathf.Abs(Vector3.Dot(box.extents, new Vector3(Mathf.Abs(dir.x), 0, Mathf.Abs(dir.z)))), y = -1; for (float k = .6f; k < .99f; k += .05f) { float q = Top(mid + dir * reach * k); if (!float.IsNaN(q)) y = Mathf.Max(y, q); } if (y - box.min.y > high) { high = y - box.min.y; back = dir; } }
                    if (float.IsNaN(seat)) { say += $"\n{f.name}: no surface in the middle"; continue; } float edge = 0; for (float k = 0; k < 1; k += .01f) { float y = Top(mid - back * k); if (float.IsNaN(y) || y < seat - .09f) break; edge = k; } float rear = 0; for (float k = 0; k < 1; k += .01f) { float y = Top(mid + back * k); if (float.IsNaN(y) || y > seat + .12f) break; rear = k; } var hips = mid - back * (edge - Mathf.Min(.3f, (edge + rear) - .12f)); hips.y = Top(hips); if (float.IsNaN(hips.y)) hips.y = seat; float up = hips.y - box.min.y;
                    var feet = hips - back * .5f; feet.y = box.min.y; var mine = temp.Cast<Collider>().Concat(f.GetComponentsInChildren<Collider>()).ToHashSet(); var inWay = Physics.OverlapCapsule(feet + Vector3.up * .3f, feet + Vector3.up * 1.3f, .14f, ~(1 << 2), QueryTriggerInteraction.Ignore).Where(x => !mine.Contains(x)).ToArray(); bool ok = up is > .3f and < .62f && inWay.Length == 0; say += $"\n{(ok ? "seat" : "not used")}: {f.name} at {hips.x:0.0} {hips.y:0.00} {hips.z:0.0}, {up * 100:0} cm high{(inWay.Length > 0 ? ", blocked by " + inWay[0].name : "")}"; if (ok) m.seats.Add(new() { name = f.name, on = f, point = f.InverseTransformPoint(hips), facing = f.InverseTransformDirection(-back) });
                }
                finally { foreach (var c in temp) Object.DestroyImmediate(c); }
            }
            return say;
        }

        // ---------------------------------------------------------------- the test build
        /// A separate program with its own name, so that its save and settings never touch the game's.
        public static string Player(string folder)
        {
            string was = PlayerSettings.productName; try
            {
                PlayerSettings.productName = Product; Directory.CreateDirectory(folder); var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene, "Assets/Scenes/Transit.unity" }, locationPathName = $"{folder}/{Product}.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.CompressWithLz4HC });
                string t = $"[Claire] build {r.summary.result}: {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} errors, {r.summary.totalTime.TotalMinutes:0.0} min, {r.summary.outputPath}"; Debug.Log(t); return t;
            }
            finally { PlayerSettings.productName = was; AssetDatabase.SaveAssets(); }
        }
    }
}
