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
    /// Shared pieces for the U001 experiment builders: rigged mannequins, plain rooms with their acoustics, materials made in code, and the player.
    public static class Lab
    {
        public const int MirrorOnly = 31;

        // ---------------------------------------------------------------- materials made here
        public static Material Mat(string name, Color c, float smooth, float metal = 0, Color? emit = null, bool twoSided = false, string tex = null, float tile = 1)
        {
            var m = MaterialBuilder.Get($"Assets/Art/Materials/Custom/{name}.mat"); m.shader = Shader.Find("HDRP/Lit"); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal);
            if (tex != null) { var surf = MaterialBuilder.Find(tex); if (surf) { foreach (var p in new[] { "_BaseColorMap", "_NormalMap", "_MaskMap" }) m.SetTexture(p, surf.GetTexture(p)); m.SetFloat("_SmoothnessRemapMax", smooth); m.SetFloat("_SmoothnessRemapMin", 0); m.SetTextureScale("_BaseColorMap", Vector2.one * tile); } }
            if (emit.HasValue) { m.EnableKeyword("_EMISSIVE_COLOR_MAP"); m.SetColor("_EmissiveColor", emit.Value); m.SetColor("_EmissiveColorLDR", emit.Value); m.SetFloat("_UseEmissiveIntensity", 0); } else m.SetColor("_EmissiveColor", Color.black);
            if (twoSided) { m.SetFloat("_DoubleSidedEnable", 1); m.doubleSidedGI = true; }
            m.enableInstancing = true; HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); return m;
        }
        public static void Materials()
        {
            Mat("mannequin_skin", new Color(.74f, .70f, .64f), .5f); Mat("mannequin_old", new Color(.62f, .58f, .52f), .32f); Mat("mannequin_child", new Color(.78f, .74f, .7f), .55f);
            Mat("mannequin_glow", new Color(.66f, .72f, .7f), .62f, 0, new Color(.16f, .3f, .27f) * 2.2f); Mat("silhouette", new Color(.012f, .012f, .013f), .08f);
            Mat("spider_chitin", new Color(.05f, .035f, .025f), .48f); Mat("dust_grain", new Color(.02f, .018f, .016f), .15f); Mat("grit_fall", new Color(.42f, .4f, .36f), .1f);
            Mat("blanket_burn", new Color(.55f, .5f, .43f), .08f, 0, null, true, "hessian_230", .7f); Mat("balloon_red", new Color(.55f, .02f, .02f), .82f); Mat("clown_nose", new Color(.6f, .03f, .03f), .7f);
            Mat("rope_hemp", new Color(.52f, .42f, .3f), .15f, 0, null, false, "hessian_230", 2); Mat("mattress_soft", new Color(.78f, .74f, .66f), .1f, 0, null, true, "rough_linen", 1.2f); Mat("bedsheet_old", new Color(.82f, .8f, .74f), .12f, 0, null, true, "cotton_jersey", 1.5f);
            Mat("glow_chalk", new Color(.5f, .55f, .5f), .1f, 0, new Color(.12f, .16f, .14f) * 1.4f); Mat("carnival_bulb", new Color(1, .8f, .5f), .6f, 0, new Color(4, 2.6f, 1.2f)); Mat("water_dark", new Color(.04f, .06f, .05f), .95f); Mat("far_ground", new Color(.07f, .09f, .055f), .15f);
        }

        // ---------------------------------------------------------------- mannequins
        static readonly string[] Main = { "Pelvis", "Torso", "Neck", "Head", "UpperArm_L", "Forearm_L", "Hand_L", "UpperArm_R", "Forearm_R", "Hand_R", "Thigh_L", "Shin_L", "Foot_L", "Thigh_R", "Shin_R", "Foot_R" };
        static readonly string[] Fing = { "Finger0_1", "Finger0_2", "Finger1_1", "Finger1_2", "Finger2_1", "Finger2_2", "Finger3_1", "Finger3_2", "Thumb_1", "Thumb_2" };
        /// kind: male, female, child. Every joint is rebuilt to rest at identity facing +Z, the meshes hung under them unchanged.
        public static Mannequin Figure(string kind, Vector3 at, float yaw, Transform parent, string mat = "mannequin_skin", float scale = 1, int pose = -1, float seed = 0)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Art/Models/Mannequins/mannequin_{kind}.fbx"); var inst = (GameObject)PrefabUtility.InstantiatePrefab(src); PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            var old = inst.GetComponentsInChildren<Transform>().Where(t => t != inst.transform).ToList(); var parentOf = old.ToDictionary(t => t.name, t => t.parent == inst.transform ? null : t.parent.name);
            var root = new GameObject("mannequin " + kind); var J = new Dictionary<string, Transform>();
            Transform Joint(string n) { if (J.TryGetValue(n, out var j)) return j; var o = old.First(x => x.name == n); var g = new GameObject(n).transform; var pn = parentOf[n]; g.SetParent(pn == null || pn == "Mannequin" ? root.transform : Joint(pn), false); g.position = o.position; g.rotation = Quaternion.identity; return J[n] = g; }
            foreach (var o in old) if (o.GetComponent<MeshFilter>()) Joint(o.name);
            foreach (var o in old) o.SetParent(null, true); foreach (var o in old) { if (o.GetComponent<MeshFilter>()) { o.SetParent(J[o.name], true); o.name = o.name + " mesh"; } else Object.DestroyImmediate(o.gameObject); } Object.DestroyImmediate(inst);
            var m = root.AddComponent<Mannequin>(); for (int i = 0; i < Main.Length; i++) m.joints[i] = J.TryGetValue(Main[i], out var t) ? t : null;
            m.fingersL = Fing.Select(f => J.TryGetValue(f + "_L", out var t) ? t : null).ToArray(); m.fingersR = Fing.Select(f => J.TryGetValue(f + "_R", out var t) ? t : null).ToArray(); m.pelvisRest = m.joints[0].localPosition; m.startPose = pose; m.lifeSeed = seed; m.scale = scale;
            var mt = MaterialBuilder.Find(mat); foreach (var r in root.GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterial = mt; r.shadowCastingMode = ShadowCastingMode.On; r.receiveGI = ReceiveGI.LightProbes; }
            root.transform.SetParent(parent ? parent : Stage.Root, false); root.transform.localPosition = at; root.transform.localRotation = Quaternion.Euler(0, yaw, 0); root.transform.localScale = Vector3.one * scale;
            // a pose that reads in the editor too
            var pz = pose >= 0 ? MPose.Display(pose) : MPose.Stand(seed); for (int i = 0; i < Main.Length; i++) if (m.joints[i]) m.joints[i].localRotation = Quaternion.Euler(pz.r[i]); return m;
        }

        // ---------------------------------------------------------------- rooms
        /// A plain box room, x0..x1 by z0..z1, walls visible from inside. opens: south, east, north, west (distance along each wall from its start
        /// going round anticlockwise from (x0,z0)). Builds the matching acoustic boxes too.
        public static void Room(Transform p, float x0, float z0, float x1, float z1, float h, (float, string)[] band, string floor, string ceiling, Geo.Damage dmg, SurfaceKind kind,
            O[] south = null, O[] east = null, O[] north = null, O[] west = null, string acoustic = "Plaster", string acousticFloor = "Ceramic", float step = .3f, float bow = .012f, bool lid = true, float y = 0)
        {
            var g = new Geo(); Vector3 V0 = V(x0, y, z0), V1 = V(x1, y, z0), V2 = V(x1, y, z1), V3 = V(x0, y, z1);
            g.Wall(V0, V1, h, band, south, dmg, .2f, null, step, bow); g.Wall(V1, V2, h, band, east, dmg, .2f, null, step, bow); g.Wall(V2, V3, h, band, north, dmg, .2f, null, step, bow); g.Wall(V3, V0, h, band, west, dmg, .2f, null, step, bow); g.Build("walls", p);
            if (floor != null) { var f = new Geo(); f.Sheet(floor, x0, z0, x1, z1, y, true, dmg, .4f); f.Build("floor", p, true, kind); }
            if (lid && ceiling != null) { var c = new Geo(); c.Sheet(ceiling, x0, z0, x1, z1, y + h, false, dmg, .4f); c.Build("ceiling", p); }
            var t = Group("acoustics", p); AcousticWall(acoustic, V0 - V(0, 0, .1f), V1 - V(0, 0, .1f), h, south, t); AcousticWall(acoustic, V1 + V(.1f, 0, 0), V2 + V(.1f, 0, 0), h, east, t); AcousticWall(acoustic, V3 + V(0, 0, .1f), V2 + V(0, 0, .1f), h, Flip(north, x1 - x0), t); AcousticWall(acoustic, V0 - V(.1f, 0, 0), V3 - V(.1f, 0, 0), h, Flip(west, z1 - z0), t);
            Acoustic(acousticFloor, V((x0 + x1) / 2, y - .1f, (z0 + z1) / 2), V(x1 - x0 + .4f, .2f, z1 - z0 + .4f), t); if (lid) Acoustic(acoustic, V((x0 + x1) / 2, y + h + .1f, (z0 + z1) / 2), V(x1 - x0 + .4f, .2f, z1 - z0 + .4f), t);
        }
        static O[] Flip(O[] o, float len) => o?.Select(x => new O(len - x.at, x.width, x.bottom, x.top)).ToArray();
        public static Geo.Damage Wear(float h, float seed, float general = .4f) => Ward.Wear(h, seed, general);

        // ---------------------------------------------------------------- the player and the environment
        public static EnvironmentRoot Player(EnvironmentId id, Vector3 spawn, float yaw)
        {
            var e = Experiments.Of(id).Value; var pc = Stage.Player(spawn, yaw); pc.cam.cullingMask &= ~(1 << MirrorOnly); var env = Root_(id, e.title, pc, spawn, yaw); env.door = e.door; return env;
        }
        public static Light Moon(Transform p, Vector3 euler, float lux, float kelvin, bool shadows = true)
        {
            var g = new GameObject("Moon"); g.transform.SetParent(p); g.transform.rotation = Quaternion.Euler(euler); var l = g.AddComponent<Light>(); l.type = LightType.Directional; var h = g.AddComponent<HDAdditionalLightData>(); l.lightUnit = LightUnit.Lux; l.intensity = lux; l.useColorTemperature = true; l.colorTemperature = kelvin; l.color = Color.white; l.shadows = shadows ? LightShadows.Soft : LightShadows.None; h.SetShadowResolutionOverride(false); h.SetShadowResolutionLevel(2); h.angularDiameter = .6f; l.lightmapBakeType = LightmapBakeType.Mixed; return l;
        }
        public static GameObject Quad(string name, Transform p, Vector3 at, Vector3 facing, Vector2 size, string mat, bool collide = false)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); if (!collide) Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = name; q.transform.SetParent(p, false); q.transform.localPosition = at; q.transform.localRotation = Quaternion.LookRotation(-facing); q.transform.localScale = new Vector3(size.x, size.y, 1); q.GetComponent<MeshRenderer>().sharedMaterial = MaterialBuilder.Find(mat); return q;
        }
        public static GameObject Prim(PrimitiveType t, string name, Transform p, Vector3 at, Vector3 size, string mat, bool collide = false, Quaternion rot = default)
        {
            var q = GameObject.CreatePrimitive(t); if (!collide) Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = name; q.transform.SetParent(p, false); q.transform.localPosition = at; q.transform.localRotation = rot == default ? Quaternion.identity : rot; q.transform.localScale = size; q.GetComponent<MeshRenderer>().sharedMaterial = MaterialBuilder.Find(mat); return q;
        }
        /// Her reflection for a mirror at `at` (facing the room along `facing`), seen only by the mirror's own planar probe.
        public static void Mirror(Transform p, Vector3 at, Vector3 facing, Vector2 size, string paintOn = null, GameObject frame = null, string figurePaint = null)
        {
            var me = Put("claire_reflection", at + facing * .6f, 0, p, 1, -1, 'n', default, true); foreach (var x in me.GetComponentsInChildren<Transform>()) x.gameObject.layer = MirrorOnly; foreach (var x in me.GetComponentsInChildren<Renderer>()) x.shadowCastingMode = ShadowCastingMode.Off;
            if (figurePaint != null) Paint(me, "terry", figurePaint); if (frame && paintOn != null) Paint(frame, paintOn, "mirror_claire");
            var d = new GameObject("reflection").AddComponent<MirrorDouble>(); d.transform.SetParent(p, false); d.figure = me.transform;
            var pg = new GameObject("mirror probe"); pg.transform.SetParent(p, false); pg.transform.localPosition = at; pg.transform.localRotation = Quaternion.LookRotation(Vector3.Cross(facing, Vector3.up), facing) ; var pp = pg.AddComponent<PlanarReflectionProbe>(); pp.mode = ProbeSettings.Mode.Realtime; pp.realtimeMode = ProbeSettings.RealtimeMode.EveryFrame; pp.influenceVolume.shape = InfluenceShape.Box; pp.influenceVolume.boxSize = V(size.x + .1f, .14f, size.y + .1f); pp.settingsRaw.cameraSettings.culling.cullingMask = ~0;
        }
        public static void End(Transform probesParent, Vector3 centre, Vector3 size, float spacing = .5f) { Bake.Probes(centre, size, probesParent, spacing); Stage.End(); }
    }
}
