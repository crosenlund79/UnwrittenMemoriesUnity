using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnwrittenMemories.EditorTools.Stage;

namespace UnwrittenMemories.EditorTools
{
    /// Pieces the corridor and the ward have in common.
    public static class Ward
    {
        public const float DoorW = 1.04f, DoorH = 2.13f;
        public struct Leak { public Vector3 at; public float r, paint, damp; public Leak(float x, float y, float z, float rad, float p, float d) { at = new(x, y, z); r = rad; paint = p; damp = d; } }

        /// Wear that has a reason: scuffed low, stained under the ceiling, badly broken only around the leaks.
        public static Geo.Damage Wear(float height, float seed, float general, params Leak[] leaks) => p =>
        {
            float n = Mathf.PerlinNoise(p.x * .55f + p.z * .61f + seed, p.y * .7f + seed * 2), n2 = Mathf.PerlinNoise(p.x * 1.9f + p.z * 1.7f + seed, p.y * 2.1f), low = Mathf.Clamp01((.45f - p.y) / .45f), high = Mathf.Clamp01((p.y - height + .6f) / .6f); float paint = general * (.1f + .75f * n) + low * .22f * n2 + high * .2f * n, damp = .12f + low * .3f + high * .25f * n;
            foreach (var l in leaks) { float d = Vector3.Distance(Vector3.Scale(p, new(1, .6f, 1)), Vector3.Scale(l.at, new(1, .6f, 1))), k = Mathf.SmoothStep(1, 0, d / l.r); paint = Mathf.Lerp(paint, Mathf.Max(paint, l.paint * (.6f + .6f * n2)), k); damp = Mathf.Lerp(damp, Mathf.Max(damp, l.damp), k); } return new Color(Mathf.Clamp01(paint), Mathf.Clamp01(damp), .25f, 1);
        };

        /// centre = floor point of the opening on the wall plane; into = the way the corridor lies.
        public static Door DoorSet(Transform p, Vector3 centre, Vector3 into, string number, bool ajarView = false, string model = "door_ward", float signSide = 1)
        {
            var g = new GameObject("doorway " + number).transform; g.SetParent(p, false); g.localPosition = centre; g.localRotation = Quaternion.LookRotation(-into); // local +z runs into the wall, +x is to the right seen from the corridor
            Put("door_frame", V(0, 0, .1f), 180, g); var d = WoodlandBuilder.DoorAt(g, model, V(-.5f, .012f, .07f), 0, 94, false, "Door " + number, true); if (number != "") d.memoryId = number;
            var back = new Geo(); back.Box("void_black", V(0, DoorH / 2, .72f), V(1.5f, DoorH + .4f, .02f)); back.Box("void_black", V(-.7f, DoorH / 2, .45f), V(.02f, DoorH + .4f, .6f)); back.Box("void_black", V(.7f, DoorH / 2, .45f), V(.02f, DoorH + .4f, .6f)); back.Build("behind", g); Sign(g, V(signSide * .79f, 1.74f, -.006f), number == "" ? "sign_blank" : "sign_" + number); Sign(g, V(signSide * .79f, 1.59f, -.006f), "sign_blank"); return d;
        }
        static void Sign(Transform g, Vector3 at, string face)
        {
            Put("sign_plate", at, 180, g, 1.05f); var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = face; q.transform.SetParent(g, false); q.transform.localPosition = at + V(0, 0, -.0085f); q.transform.localScale = V(.345f, .124f, 1); var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = MaterialBuilder.Find(face); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveGI = ReceiveGI.LightProbes;
        }
        public static Renderer Glow(Transform p, Vector3 at, Vector3 size, string mat, PrimitiveType t = PrimitiveType.Cylinder, Quaternion rot = default)
        {
            var b = GameObject.CreatePrimitive(t); Object.DestroyImmediate(b.GetComponent<Collider>()); b.name = "glow"; b.transform.SetParent(p, false); b.transform.localPosition = at; b.transform.localRotation = rot == default ? Quaternion.identity : rot; b.transform.localScale = size; var r = b.GetComponent<MeshRenderer>(); r.sharedMaterial = MaterialBuilder.Find(mat); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveGI = ReceiveGI.LightProbes; return r;
        }
        /// Fluorescent batten, 1.25 m. lumen 0 = dead.
        public static Lamp Batten(Transform p, Vector3 at, bool alongX, float lumen, Lamp.Character c, float seed, float kelvin = 4300, float sag = 0, float range = 8)
        {
            var g = new GameObject("batten").transform; g.SetParent(p, false); g.localPosition = at; g.localRotation = Quaternion.Euler(0, alongX ? 90 : 0, 0) * Quaternion.Euler(sag, 0, 0); var b = new Geo(); b.Box("enamel_worn", V(0, -.03f, 0), V(.11f, .06f, 1.28f)); b.Box("enamel_worn", V(0, -.085f, .615f), V(.05f, .07f, .03f)); b.Box("enamel_worn", V(0, -.085f, -.615f), V(.05f, .07f, .03f)); if (sag != 0) b.Log("iron_dark", null, V(0, 0, .6f), V(0, .35f, .6f), .004f, 6, 0); b.Build("body", g, false);
            var r = Glow(g, V(0, -.097f, 0), V(.034f, .6f, .034f), lumen > 0 ? "tube_cold" : "tube_dead", PrimitiveType.Cylinder, Quaternion.Euler(90, 0, 0)); if (lumen <= 0) return null;
            var main = Spot("down", V(0, -.14f, 0), V(0, -2, 0), lumen, kelvin, range, 150, g, .12f, true, 1.1f); var fill = Stage.Point("up", V(0, -.2f, 0), lumen * .12f, kelvin, 4, g, .2f, false, 0); var l = g.gameObject.AddComponent<Lamp>(); l.lights = new[] { main, fill }; l.glow = r; l.character = c; l.seed = seed; l.hum = "tube_hum"; return l;
        }
        public static void Pipe(Geo g, string mat, float r, params Vector3[] pts) { for (int i = 0; i < pts.Length - 1; i++) { g.Log(mat, null, pts[i], pts[i + 1], r, 14, .0008f); if (i > 0) g.Log(mat, null, pts[i] - (pts[i] - pts[i - 1]).normalized * .05f, pts[i] + (pts[i + 1] - pts[i]).normalized * .001f, r * 1.35f, 14, 0); } for (int i = 0; i < pts.Length - 1; i++) { Vector3 d = pts[i + 1] - pts[i]; float len = d.magnitude; for (float u = 1.1f; u < len - .4f; u += 2.3f) g.Log("iron_dark", "iron_dark", pts[i] + d / len * u, pts[i] + d / len * (u + .03f), r * 1.4f, 12, 0); } }
        public static Volume_ Air(string n, float mfp, float min, float max, float comp, Color fog) => new() { n = n, mfp = mfp, min = min, max = max, comp = comp, fog = fog };
        public struct Volume_ { public string n; public float mfp, min, max, comp; public Color fog; }
        public static void Apply(Volume_ a) => Stage.Volume(a.n, v =>
        {
            v.Add<VisualEnvironment>(x => { x.skyType.Override((int)SkyType.Gradient); x.skyAmbientMode.Override(SkyAmbientMode.Dynamic); }); v.Add<GradientSky>(x => { x.top.Override(new Color(.03f, .045f, .07f)); x.middle.Override(new Color(.05f, .07f, .09f)); x.bottom.Override(new Color(.01f, .012f, .014f)); x.skyIntensityMode.Override(SkyIntensityMode.Multiplier); x.multiplier.Override(.04f); });
            v.Add<Fog>(x => { x.enabled.Override(true); x.colorMode.Override(FogColorMode.ConstantColor); x.color.Override(Color.black); x.meanFreePath.Override(a.mfp); x.baseHeight.Override(10); x.maximumHeight.Override(40); x.enableVolumetricFog.Override(true); x.albedo.Override(a.fog); x.anisotropy.Override(.25f); x.depthExtent.Override(32); x.sliceDistributionUniformity.Override(.7f); x.globalLightProbeDimmer.Override(.35f); x.denoisingMode.Override(FogDenoisingMode.Gaussian); });
            v.Add<Exposure>(x => { x.mode.Override(ExposureMode.AutomaticHistogram); x.limitMin.Override(a.min); x.limitMax.Override(a.max); x.compensation.Override(a.comp); x.adaptationSpeedDarkToLight.Override(1.4f); x.adaptationSpeedLightToDark.Override(.8f); }); WoodlandBuilder.Grade(v, -3, -16, 11); v.Add<HDShadowSettings>(x => x.maxShadowDistance.Override(40)); v.Add<MicroShadowing>(x => x.enable.Override(true));
        });
        /// A picture of somewhere else, hung far enough behind the glass to hold parallax.
        public static void View(Transform p, Vector3 at, Vector3 facing, float w, float h, string mat) { var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = "view"; q.transform.SetParent(p, false); q.transform.localPosition = at; q.transform.localRotation = Quaternion.LookRotation(-facing); q.transform.localScale = V(w, h, 1); var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = MaterialBuilder.Find(mat); r.shadowCastingMode = ShadowCastingMode.Off; }
    }
}
