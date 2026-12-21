using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteamAudio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;
using Object = UnityEngine.Object;
using Material = UnityEngine.Material;

namespace UnwrittenMemories.EditorTools
{
    /// Set dressing helpers shared by the scene builders.
    public static class Stage
    {
        static string sceneName, meshPath; static bool first; static readonly Dictionary<string, string> paths = new(); public static Transform Root;
        public static void Begin(string scene)
        {
            SaveOpenScenes(); sceneName = scene; Directory.CreateDirectory("Assets/Scenes/" + scene); meshPath = $"Assets/Scenes/{scene}/{scene}_Geometry.asset"; AssetDatabase.DeleteAsset(meshPath); first = true; kept.Clear(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Root = null; paths.Clear();
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art" })) { var p = AssetDatabase.GUIDToAssetPath(g); var n = Path.GetFileNameWithoutExtension(p); if (p.Contains("/Legacy/")) n = paths.ContainsKey(n) ? "legacy_" + n : n; paths[n] = p; }
            RenderSettings.fog = false;
        }
        static readonly List<Mesh> kept = new();
        public static Mesh Keep(Mesh m) { MeshUtility.Optimize(m); if (first) { AssetDatabase.CreateAsset(m, meshPath); first = false; } else AssetDatabase.AddObjectToAsset(m, meshPath); kept.Add(m); return m; }
        /// Nothing edited by hand is lost, and no "save changes?" question is asked, when a builder moves to another scene.
        public static void SaveOpenScenes()
        {
            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++) { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); if (s.isDirty && !string.IsNullOrEmpty(s.path)) EditorSceneManager.SaveScene(s); }
        }
        public static void End() { AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"Assets/Scenes/{sceneName}.unity"); }
        public static Transform Group(string n, Transform p = null) { var g = new GameObject(n).transform; g.SetParent(p ? p : Root, false); return g; }
        public static Vector3 V(float x, float y, float z) => new(x, y, z);

        /// Place a model. child picks one piece out of a set and recentres it on its own footprint. col: b = box, m = mesh, n = none.
        public static GameObject Put(string name, Vector3 at, float yaw = 0, Transform parent = null, float scale = 1, int child = -1, char col = 'n', Vector3 tilt = default, bool moving = false)
        {
            if (!paths.TryGetValue(name, out var path)) { Debug.LogWarning("no model " + name); return new GameObject("MISSING " + name); } var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); GameObject g;
            var rot = Quaternion.Euler(tilt.x, yaw, tilt.z);
            if (child < 0) { g = (GameObject)PrefabUtility.InstantiatePrefab(prefab); g.transform.SetParent(parent ? parent : Root, false); g.transform.localPosition = at; g.transform.localRotation = rot * prefab.transform.localRotation; g.transform.localScale = prefab.transform.localScale * scale; }
            else
            {
                var src = prefab.transform.GetChild(child % prefab.transform.childCount); g = new GameObject(name + "_" + child); var k = Object.Instantiate(src.gameObject, g.transform); k.name = src.name; k.transform.localPosition = Vector3.zero; k.transform.localRotation = src.localRotation; k.transform.localScale = src.localScale;
                var b = Bounds(g); k.transform.localPosition = -new Vector3(b.center.x, b.min.y, b.center.z); g.transform.SetParent(parent ? parent : Root, false); g.transform.localPosition = at; g.transform.localRotation = rot; g.transform.localScale = Vector3.one * scale;
            }
            g.name = name; if (col == 'b') { var q = g.transform.rotation; g.transform.rotation = Quaternion.identity; var b = Bounds(g); var bc = g.AddComponent<BoxCollider>(); bc.center = g.transform.InverseTransformPoint(b.center); var s = g.transform.lossyScale; bc.size = new Vector3(b.size.x / s.x, b.size.y / s.y, b.size.z / s.z); g.transform.rotation = q; }
            else if (col == 'm') foreach (var f in g.GetComponentsInChildren<MeshFilter>()) f.gameObject.AddComponent<MeshCollider>().sharedMesh = f.sharedMesh;
            if (!moving) foreach (var t in g.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic);
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) r.receiveGI = ReceiveGI.LightProbes; return g;
        }
        public static Bounds Bounds(GameObject g) { var r = g.GetComponentsInChildren<Renderer>(); if (r.Length == 0) return new Bounds(g.transform.position, Vector3.zero); var b = r[0].bounds; foreach (var x in r) b.Encapsulate(x.bounds); return b; }
        /// Heights of the level boards of a shelf or rack, in the given frame: every upward face that covers a fair part of the footprint.
        public static float[] Levels(GameObject g, Transform frame)
        {
            var bins = new SortedDictionary<int, float>(); var b = Bounds(g); foreach (var f in g.GetComponentsInChildren<MeshFilter>()) { var m = f.sharedMesh; var v = m.vertices.Select(f.transform.TransformPoint).ToArray(); for (int s = 0; s < m.subMeshCount; s++) { var t = m.GetTriangles(s); for (int i = 0; i < t.Length; i += 3) { Vector3 n = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]); float a = n.magnitude / 2; if (a < 1e-7f || n.y / (2 * a) < .93f) continue; int k = Mathf.RoundToInt((v[t[i]].y + v[t[i + 1]].y + v[t[i + 2]].y) / 3 * 100); bins.TryGetValue(k, out float o); bins[k] = o + a; } } }
            float need = b.size.x * b.size.z * .3f; var r = new List<float>(); int last = -99; float area = 0, sum = 0; void Close() { if (area > need) r.Add(sum / area / 100 - frame.position.y); area = sum = 0; } foreach (var (k, a) in bins) { if (k - last > 3) Close(); area += a; sum += a * k; last = k; } Close(); return r.ToArray();
        }
        public static Vector3 Top(GameObject g, float dx = 0, float dz = 0) { var b = Bounds(g); return new(b.center.x + dx, b.max.y, b.center.z + dz); }
        /// Repaint every slot whose current material name contains the key (or all when key is empty).
        public static GameObject Paint(GameObject g, string key, string mat) { var m = MaterialBuilder.Find(mat); if (!m) Debug.LogWarning("no material " + mat); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(x => key == "" || !x || x.name.Contains(key) ? m : x).ToArray(); return g; }

        /// Age a model by multiplying its own colour; the tinted copies are kept as assets.
        public static GameObject Tint(GameObject g, string hex, float smooth = 1)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterials = r.sharedMaterials.Select(x => { if (!x || x.name.Contains("_tint_")) return x; string p = $"Assets/Art/Materials/Custom/{x.name}_tint_{hex}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(x); AssetDatabase.CreateAsset(m, p); } m.SetColor("_BaseColor", c); if (m.HasProperty("_SmoothnessRemapMax")) m.SetFloat("_SmoothnessRemapMax", x.GetFloat("_SmoothnessRemapMax") * smooth); return m; }).ToArray(); return g;
        }
        /// Cloth and paper shades pass light instead of cutting it into a cone.
        public static GameObject Glow(GameObject g) { foreach (var r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; return g; }

        // ---- light
        public static Light Point(string n, Vector3 at, float lumen, float kelvin, float range, Transform p = null, float radius = .04f, bool shadows = true, float fog = 1)
        {
            var g = new GameObject(n); g.transform.SetParent(p ? p : Root, false); g.transform.localPosition = at; var l = g.AddComponent<Light>(); l.type = LightType.Point; Common(l, lumen, kelvin, range, radius, shadows, fog); return l;
        }
        public static Light Spot(string n, Vector3 at, Vector3 aim, float lumen, float kelvin, float range, float angle, Transform p = null, float radius = .04f, bool shadows = true, float fog = 1)
        {
            var g = new GameObject(n); g.transform.SetParent(p ? p : Root, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.LookRotation(aim - at, Mathf.Abs((aim - at).normalized.y) > .95f ? Vector3.forward : Vector3.up); var l = g.AddComponent<Light>(); l.type = LightType.Spot; l.spotAngle = angle; l.innerSpotAngle = angle * .35f; Common(l, lumen, kelvin, range, radius, shadows, fog); return l;
        }
        static void Common(Light l, float lumen, float kelvin, float range, float radius, bool shadows, float fog)
        {
            var h = l.gameObject.GetComponent<HDAdditionalLightData>(); if (!h) h = l.gameObject.AddComponent<HDAdditionalLightData>(); l.useColorTemperature = true; l.colorTemperature = kelvin; l.color = Color.white; l.lightUnit = LightUnit.Lumen; l.intensity = LightUnitUtils.ConvertIntensity(l, lumen, LightUnit.Lumen, LightUnitUtils.GetNativeLightUnit(l.type)); l.range = range; l.shapeRadius = radius; h.volumetricDimmer = fog; h.affectsVolumetric = fog > 0;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None; h.SetShadowResolutionOverride(false); h.SetShadowResolutionLevel(1); h.shadowNearPlane = .05f; h.normalBias = .4f; h.fadeDistance = 60; h.shadowFadeDistance = 30; h.volumetricFadeDistance = 40; l.lightmapBakeType = LightmapBakeType.Realtime; if (shadows) { h.shadowUpdateMode = ShadowUpdateMode.OnDemand; h.onDemandShadowRenderOnPlacement = true; h.updateUponLightMovement = false; } l.bounceIntensity = 1;
        }
        public static DecalProjector Decal(string name, Vector3 at, Vector3 into, float w, float h, float roll = 0, float opacity = 1, Transform p = null, float depth = .25f)
        {
            var g = new GameObject("decal " + name); g.transform.SetParent(p ? p : Root, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.LookRotation(into, Mathf.Abs(into.y) > .9f ? Vector3.forward : Vector3.up) * Quaternion.Euler(0, 0, roll); var d = g.AddComponent<DecalProjector>(); d.material = MaterialBuilder.Find("decal_" + name); d.size = new Vector3(w, h, depth); d.pivot = new Vector3(0, 0, 0); d.fadeFactor = opacity; d.drawDistance = 40; d.startAngleFade = 60; d.endAngleFade = 88; return d;
        }

        // ---- sound geometry: plain boxes, so the acoustic scene stays tiny and watertight
        public static void Acoustic(string material, Vector3 centre, Vector3 size, Transform p, Quaternion rot = default)
        {
            var g = new GameObject("acoustic " + material); g.transform.SetParent(p, false); g.transform.localPosition = centre; g.transform.localRotation = rot == default ? Quaternion.identity : rot; g.transform.localScale = size; g.AddComponent<MeshFilter>().sharedMesh = Cube; var a = g.AddComponent<SteamAudioGeometry>(); a.material = Resources.Load<SteamAudioMaterial>("Materials/" + material);
        }
        static Mesh cube; static Mesh Cube { get { if (!cube) { cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); } return cube; } }
        /// Wall as acoustic boxes around its openings.
        public static void AcousticWall(string material, Vector3 a, Vector3 b, float height, Geo.Open[] opens, Transform p, float thick = .16f)
        {
            Vector3 d = (b - a).normalized; float len = (b - a).magnitude; var q = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)); void B(float u0, float u1, float y0, float y1) { if (u1 - u0 > .02f && y1 - y0 > .02f) Acoustic(material, a + d * ((u0 + u1) / 2) + Vector3.up * ((y0 + y1) / 2), new(u1 - u0, y1 - y0, thick), p, q); }
            float u = 0; foreach (var o in (opens ?? Array.Empty<Geo.Open>()).OrderBy(x => x.at)) { B(u, o.at - o.width / 2, 0, height); B(o.at - o.width / 2, o.at + o.width / 2, 0, o.bottom); B(o.at - o.width / 2, o.at + o.width / 2, o.top, height); u = o.at + o.width / 2; } B(u, len, 0, height);
        }
        public static Transform Point(string n, Vector3 at, Transform p = null, float yaw = 0) { var t = new GameObject(n).transform; t.SetParent(p ? p : Root, false); t.localPosition = at; t.localRotation = Quaternion.Euler(0, yaw, 0); return t; }
        public static AmbienceZone Zone(string n, Vector3 centre, Vector3 size, int priority, Transform p, params (string cue, float vol)[] beds) { var z = Point("air: " + n, centre, p).gameObject.AddComponent<AmbienceZone>(); z.size = size; z.priority = priority; z.beds = beds.Select(b => new AmbienceZone.Bed { cue = b.cue, volume = b.vol }).ToArray(); return z; }
        public static Occasional Now(string cue, float min, float max, float vol, float away, Transform p, params Vector3[] at) { var g = Point("event: " + cue, Vector3.zero, p); var o = g.gameObject.AddComponent<Occasional>(); o.cue = cue; o.every = new(min, max); o.volume = vol; o.keepAway = away; o.places = at.Select((x, i) => Point("at " + i, x, g)).ToArray(); return o; }
        public static Emitter Emit(string cue, Vector3 at, float vol, Transform p) { var e = Point("loop: " + cue, at, p).gameObject.AddComponent<Emitter>(); e.cue = cue; e.volume = vol; return e; }
        public static void Reflection(string n, Vector3 centre, Vector3 size, Transform p, float near = .1f)
        {
            var g = new GameObject("reflection " + n); g.transform.SetParent(p, false); g.transform.localPosition = centre; g.AddComponent<ReflectionProbe>(); var h = g.GetComponent<HDAdditionalReflectionData>() ?? g.AddComponent<HDAdditionalReflectionData>(); h.mode = ProbeSettings.Mode.Realtime; h.realtimeMode = ProbeSettings.RealtimeMode.OnEnable; h.influenceVolume.shape = InfluenceShape.Box; h.influenceVolume.boxSize = size; h.influenceVolume.boxBlendDistancePositive = h.influenceVolume.boxBlendDistanceNegative = Vector3.one * .25f; h.settingsRaw.cameraSettings.frustum.nearClipPlaneRaw = near;
        }

        // ---- player, volumes
        public static PlayerController Player(Vector3 spawn, float yaw, float near = .05f)
        {
            var g = new GameObject("Player") { layer = 2, tag = "Player" }; g.transform.position = spawn; var cc = g.AddComponent<CharacterController>(); cc.radius = .24f; cc.height = 1.76f; cc.center = Vector3.up * .88f; cc.stepOffset = .36f; cc.slopeLimit = 46; cc.skinWidth = .02f; var pc = g.AddComponent<PlayerController>(); g.AddComponent<Interactor>(); g.AddComponent<Footsteps>(); g.AddComponent<Voice>(); g.AddComponent<NearLight>();
            var c = Cam("Eyes", g.transform, 66, near); c.transform.localPosition = Vector3.up * 1.62f; pc.cam = c; g.AddComponent<Dust>().material = MaterialBuilder.Find("dust_mote"); return pc;
        }
        public static Camera Cam(string n, Transform p, float fov, float near = .05f)
        {
            var g = new GameObject(n) { tag = "MainCamera" }; g.transform.SetParent(p, false); var c = g.AddComponent<Camera>(); c.fieldOfView = fov; c.nearClipPlane = near; c.farClipPlane = 900; g.AddComponent<AudioListener>(); g.AddComponent<SteamAudioListener>(); var h = g.GetComponent<HDAdditionalCameraData>(); if (!h) h = g.AddComponent<HDAdditionalCameraData>(); h.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing; h.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.High; h.taaSharpenStrength = .45f; h.allowDynamicResolution = true; h.dithering = true; h.stopNaNs = true; return c;
        }
        public static VolumeProfile Volume(string n, Action<VolumeProfile> fill, Transform p = null, Vector3? centre = null, Vector3? size = null, float blend = 1, float priority = 0)
        {
            string path = $"Assets/Scenes/{sceneName}/{n}.asset"; AssetDatabase.DeleteAsset(path); var pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, path); fill(pr); foreach (var c in pr.components) { c.name = c.GetType().Name; AssetDatabase.AddObjectToAsset(c, pr); } EditorUtility.SetDirty(pr);
            var g = new GameObject("Volume " + n); g.transform.SetParent(p ? p : Root, false); var v = g.AddComponent<Volume>(); v.sharedProfile = pr; v.priority = priority; v.isGlobal = !centre.HasValue; if (centre.HasValue) { g.layer = 0; g.transform.localPosition = centre.Value; var b = g.AddComponent<BoxCollider>(); b.isTrigger = true; b.size = size.Value; v.blendDistance = blend; g.layer = 2; } return pr;
        }
        public static T Add<T>(this VolumeProfile p, Action<T> f) where T : VolumeComponent { var c = p.Add<T>(false); f(c); return c; }
        public static void Wallblock(Vector3 c, Vector3 s, Transform p) { var g = new GameObject("limit"); g.transform.SetParent(p, false); g.transform.localPosition = c; g.layer = 2; g.AddComponent<BoxCollider>().size = s; }
        public static T Use<T>(GameObject g, string prompt, Action<T> f = null) where T : Interactable { var t = g.AddComponent<T>(); t.prompt = prompt; f?.Invoke(t); if (!g.GetComponentInChildren<Collider>()) { var b = Bounds(g); var h = new GameObject("touch"); h.transform.SetParent(g.transform, false); h.transform.position = b.center; h.transform.rotation = Quaternion.identity; var bc = h.AddComponent<BoxCollider>(); bc.isTrigger = true; var s = h.transform.lossyScale; bc.size = new(b.size.x / s.x, b.size.y / s.y, b.size.z / s.z); } return t; }
    }
}
