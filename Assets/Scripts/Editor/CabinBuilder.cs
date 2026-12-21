using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;
using Object = UnityEngine.Object;

namespace UnwrittenMemories.EditorTools
{
    /// The whole property: shell and stairs here, rooms in CabinRooms, snow, garage, sky and light in CabinGrounds, the family's map and the evening in CabinFamily.
    /// Local metres: x to the right and z away from the lake; the front door is at z = 0. Ground floor 11.6 x 8.4, loft 11.6 x 7, garage and toolshed beside the house.
    public static partial class CabinBuilder
    {
        const float W = 11.6f, D = 8.4f, H = 2.55f, Up = 2.8f, Knee = 3.3f, Ridge = 6.82f, Mid = 4.2f, Tan = .839f, Flat = 5.2f, LogR = .135f, Pitch = .235f;
        const float X1 = 5, X2 = 7.4f;           // living | hall | small rooms
        static Transform C; static Transform solid;

        [MenuItem("Unwritten Memories/Build/Cabin")]
        public static void Build()
        {
            Begin(Game.Scene); lamps.Clear(); var nature = Group("Nature"); NatureBuilder.Ground(nature, Game.Scene); NatureBuilder.Forest(nature, Game.Scene);
            C = Group("Cabin"); C.localPosition = new Vector3(-W / 2, NatureBuilder.CabinY, 0); solid = Group("Solid", C);
            Shell(); Roof(); Dormer(); Floors(); Partitions(); Stairs(); Rooms(); Garage(); Grounds(nature); Night(nature); Home(); SoundScape(); Acoustics(); Family(); End();
        }

        // ---------------------------------------------------------------- helpers
        static float Under(float z) => Ridge - Mathf.Abs(z - Mid) * Tan;
        static float LoftCeiling(float z) => Mathf.Min(Flat, Under(z));
        static void Solid(Vector3 a, Vector3 b, float y0, float y1, float thick, params O[] doors)
        {
            Vector3 d = (b - a).normalized; float len = (b - a).magnitude, u = 0; var q = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up));
            void B(float u0, float u1, float lo, float hi) { if (u1 - u0 < .02f || hi - lo < .02f) return; var g = new GameObject("wall"); g.transform.SetParent(solid, false); g.transform.localPosition = a + d * ((u0 + u1) / 2) + Vector3.up * ((lo + hi) / 2); g.transform.localRotation = q; g.AddComponent<BoxCollider>().size = V(u1 - u0, hi - lo, thick); }
            foreach (var o in doors.OrderBy(x => x.at)) { B(u, o.at - o.width / 2, y0, y1); B(o.at - o.width / 2, o.at + o.width / 2, y0 + o.top, y1); u = o.at + o.width / 2; } B(u, len, y0, y1);
        }
        static O[] Flip(O[] o, float len) => o.Select(x => new O(len - x.at, x.width, x.bottom, x.top)).ToArray();
        static void Logs(Geo g, Vector3 a, Vector3 b, O[] opens, float phase, float height, float over = .3f)
        {
            Vector3 d = (b - a).normalized; float len = (b - a).magnitude; int n = Mathf.CeilToInt(height / Pitch);
            for (int i = 0; i < n + 1; i++)
            {
                float y = .06f + (i + phase) * Pitch; if (y > height + .12f) continue; float u = -over - Geo.R(0, .06f), end = len + over + Geo.R(0, .06f);
                foreach (var o in opens.Where(o => y > o.bottom - .06f && y < o.top + .06f).OrderBy(o => o.at)) { g.Log("log_wall", "wood_cut", a + d * u + Vector3.up * y, a + d * (o.at - o.width / 2 - .01f) + Vector3.up * y, LogR); u = o.at + o.width / 2 + .01f; }
                g.Log("log_wall", "wood_cut", a + d * u + Vector3.up * y, a + d * end + Vector3.up * y, LogR);
            }
            foreach (var o in opens) Reveal(g, a + d * o.at, Quaternion.LookRotation(Vector3.Cross(d, Vector3.up)), o);
            Vector3 left = Vector3.Cross(d, Vector3.up) * .068f; g.Wall(a + left, b + left, height + .1f, new[] { (height + .2f, "chinking") }, opens, null, 0, null, .6f); g.Wall(b - left, a - left, height + .1f, new[] { (height + .2f, "chinking") }, Flip(opens, len), null, 0, null, .6f);
        }
        /// Sawn boards round a hole in the logs: the round logs leave a hollow there that nothing else closes.
        static void Reveal(Geo g, Vector3 at, Quaternion q, O o)
        {
            float w = o.width + .10f; void B(float x, float y, float sx, float sy) => g.Box("wood_trim", at + q * V(x, 0, 0) + Vector3.up * y, V(sx, sy, .272f), q); if (o.bottom > .1f) B(0, o.bottom - .10f, w + .14f, .20f); B(0, o.top + .10f, w + .14f, .20f); foreach (int e in new[] { -1, 1 }) B(e * (o.width / 2 + .035f), (o.bottom + o.top) / 2, .07f, o.top - o.bottom + .02f);
        }
        /// A wall across the x axis whose top follows a line (a gable, the side of a stair). to: +1 is seen from +x, -1 from -x.
        static void Sloped(Geo g, string mat, float x, float z0, float z1, float y0, Func<float, float> top, int to, params O[] opens)
        {
            var cut = new SortedSet<float> { z0, z1 }; for (float z = z0; z < z1; z += .25f) cut.Add(z); foreach (var o in opens) { cut.Add(o.at - o.width / 2); cut.Add(o.at + o.width / 2); } var zs = cut.Where(z => z >= z0 && z <= z1).ToList();
            void Q(float a, float b, float ya0, float yb0, float ya1, float yb1) { if (ya1 - ya0 < .005f && yb1 - yb0 < .005f) return; if (to < 0) { (a, b) = (b, a); (ya0, yb0) = (yb0, ya0); (ya1, yb1) = (yb1, ya1); } g.Quad(mat, V(x, ya0, a), V(x, yb0, b), V(x, yb1, b), V(x, ya1, a), new(a, ya0), new(b, yb0), new(b, yb1), new(a, ya1)); }
            for (int i = 0; i < zs.Count - 1; i++) { float a = zs[i], b = zs[i + 1], m = (a + b) / 2, ta = Mathf.Max(y0, top(a)), tb = Mathf.Max(y0, top(b)); var o = opens.FirstOrDefault(p => Mathf.Abs(m - p.at) < p.width / 2); if (o.width > 0) { Q(a, b, y0, y0, o.bottom, o.bottom); Q(a, b, o.top, o.top, Mathf.Max(o.top, ta), Mathf.Max(o.top, tb)); } else Q(a, b, y0, y0, ta, tb); }
        }
        /// A sheet seen from below between two heights.
        static void Slope(Geo g, string mat, float x0, float x1, float za, float ya, float zb, float yb) { if (za < zb) { (za, zb) = (zb, za); (ya, yb) = (yb, ya); } float l = Mathf.Sqrt((za - zb) * (za - zb) + (ya - yb) * (ya - yb)); g.Quad(mat, V(x0, ya, za), V(x1, ya, za), V(x1, yb, zb), V(x0, yb, zb), new(0, x0), new(0, x1), new(l, x1), new(l, x0)); }
        /// Soft ground: one smooth sheet over a grid, uv in metres.
        static GameObject Drape(string name, string mat, Transform p, int nu, int nv, Func<float, float, Vector3> at, bool collide = false, SurfaceKind? kind = null)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { var q = at(i / (float)nu, j / (float)nv); v.Add(q); uv.Add(new(q.x + q.y * .3f, q.z + q.y * .3f)); }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = j * (nu + 1) + i, b = a + nu + 1; t.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); }
            var m = new Mesh { name = name, indexFormat = IndexFormat.UInt32 }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals(); if (m.normals.Average(n => n.y) < 0) { t.Reverse(); m.SetTriangles(t, 0); m.RecalculateNormals(); } m.RecalculateTangents(); m.RecalculateBounds(); Keep(m);
            var g = new GameObject(name); g.transform.SetParent(p, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = MaterialBuilder.Find(mat); r.shadowCastingMode = ShadowCastingMode.TwoSided; if (collide) g.AddComponent<MeshCollider>().sharedMesh = m; if (kind.HasValue) g.AddComponent<Surface>().kind = kind.Value; return g;
        }
        static float Nz(float a, float b, float f = 1) => Mathf.PerlinNoise(a * f + 31.7f, b * f + 12.9f) - .5f;
        static GameObject Empty(string n, Transform p, Vector3 at, Vector3 size) { var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = at; var b = g.AddComponent<BoxCollider>(); b.size = size; b.isTrigger = true; return g; }
        static GameObject Ball(string n, string mat, Transform p, Vector3 at, float r, bool shadow = true) { var b = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(b.GetComponent<Collider>()); b.name = n; b.transform.SetParent(p, false); b.transform.localPosition = at; b.transform.localScale = Vector3.one * r * 2; var q = b.GetComponent<Renderer>(); q.sharedMaterial = MaterialBuilder.Find(mat); q.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; return b; }
        /// A flat picture facing its +z.
        static GameObject Card(string n, string mat, Transform p, Vector3 at, float yaw, float w, float h, float pitch = 0, float roll = 0)
        {
            var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(pitch, yaw, roll); var m = new Mesh { name = n }; m.vertices = new[] { V(w / 2, -h / 2, 0), V(-w / 2, -h / 2, 0), V(-w / 2, h / 2, 0), V(w / 2, h / 2, 0) }; m.uv = new Vector2[] { new(0, 0), new(1, 0), new(1, 1), new(0, 1) }; m.triangles = new[] { 0, 2, 1, 0, 3, 2 }; m.RecalculateNormals(); if (m.normals[0].z < 0) { m.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m.RecalculateNormals(); } m.RecalculateTangents(); m.RecalculateBounds(); Keep(m);
            g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = MaterialBuilder.Find(mat); r.shadowCastingMode = ShadowCastingMode.Off; return g;
        }
        static GameObject Bx(string n, string mat, Transform p, Vector3 at, Vector3 size, float yaw = 0, bool collide = false, float tile = 1) { var g = new Geo(); g.Box(mat, Vector3.zero, size, default, tile); var b = g.Build(n, p, collide); b.transform.localPosition = at; b.transform.localRotation = Quaternion.Euler(0, yaw, 0); GameObjectUtility.SetStaticEditorFlags(b, 0); return b; }

        // ---- lamps and switches
        static readonly Dictionary<string, Lamp> lamps = new();
        static Lamp LampOf(string name, Transform p, Light[] lights, GameObject[] glow = null, Lamp.Character how = Lamp.Character.Steady, bool on = true, string hum = null)
        {
            var g = new GameObject("lamp: " + name); g.transform.SetParent(p, false); g.transform.position = lights[0].transform.position; var l = g.AddComponent<Lamp>(); l.lights = lights; l.character = how; l.startsOn = on; l.hum = hum; l.seed = lamps.Count * .37f; foreach (var x in lights) { x.intensity *= x.shadows == LightShadows.None ? 2.6f : 1.75f; x.colorTemperature += how == Lamp.Character.Fire ? 150 : 480; }   // one place for how far lamplight carries
            l.glow = (glow ?? new GameObject[0]).SelectMany(x => x.GetComponentsInChildren<Renderer>()).Where(r => r.sharedMaterials.Any(m => m && m.HasProperty("_EmissiveColor") && m.GetColor("_EmissiveColor").maxColorComponent > .01f)).ToArray(); lamps[name] = l; return l;
        }
        static WallSwitch Switch(string name, Transform p, Vector3 at, float yaw, params Lamp[] l) { var g = Put("light_switch", at, yaw, p, 1.15f, -1, 'n', default, true); g.name = "switch: " + name; var s = Use<WallSwitch>(g, "Light"); s.lamps = l; var t = g.transform.Find("touch"); if (t) t.GetComponent<BoxCollider>().size = t.GetComponent<BoxCollider>().size * 2.2f; return s; }

        // ---- doors: the leaf runs from the hinge along its own right
        public static Door DoorAt(Transform p, string model, Vector3 hinge, float yaw, string name, bool open = false, bool heavy = false, float angle = 92)
        {
            var r = new GameObject(name).transform; r.SetParent(p, false); r.localPosition = hinge; var leaf = new GameObject("leaf").transform; leaf.SetParent(r, false); Vector3 size;
            if (model.StartsWith("panel:")) size = PanelLeaf(leaf, model[6..]); else { var m = Put(model, Vector3.zero, 180, leaf, 1, -1, 'n', default, true); m.transform.localPosition = Vector3.zero; size = Bounds(m).size; }
            var bc = leaf.gameObject.AddComponent<BoxCollider>(); bc.center = V(size.x / 2, size.y / 2, 0); bc.size = V(size.x - .02f, size.y, .05f); r.localRotation = Quaternion.Euler(0, yaw, 0); var d = r.gameObject.AddComponent<Door>(); d.leaf = leaf; d.angle = angle; d.open = open; d.heavy = heavy; d.rustic = !model.StartsWith("panel:"); return d;
        }
        /// A painted Scandinavian door: two stiles, three rails, two recessed panels with a small moulding round each, a brass lever on both faces and two hinges.
        static Vector3 PanelLeaf(Transform leaf, string paint)
        {
            const float w = .93f, h = 2.02f, t = .04f, st = .115f, top = .12f, mid = .17f, bot = .22f, my = .98f; var g = new Geo();
            foreach (float x in new[] { st / 2, w - st / 2 }) g.Box(paint, V(x, h / 2, 0), V(st, h, t));
            foreach (var (y, hh) in new[] { (h - top / 2, top), (my, mid), (bot / 2, bot) }) g.Box(paint, V(w / 2, y, 0), V(w - 2 * st, hh, t));
            foreach (var (y0, y1) in new[] { (bot, my - mid / 2), (my + mid / 2, h - top) })
            {
                float cx = w / 2, cy = (y0 + y1) / 2, pw = w - 2 * st, ph = y1 - y0; g.Box(paint, V(cx, cy, 0), V(pw, ph, .016f));   // the panel, set back
                foreach (int s in new[] { -1, 1 }) { g.Box(paint, V(cx, cy, s * .0125f), V(pw - .07f, ph - .07f, .012f)); foreach (var (a, b, sx, sy) in new[] { (cx, y0 + .008f, pw, .016f), (cx, y1 - .008f, pw, .016f), (st + .008f, cy, .016f, ph), (w - st - .008f, cy, .016f, ph) }) g.Box(paint, V(a, b, s * .016f), V(sx, sy, .012f)); }
            }
            foreach (int s in new[] { -1, 1 }) { g.Box("brass_knob", V(w - .075f, my, s * .027f), V(.035f, .11f, .008f)); g.Box("brass_knob", V(w - .12f, my + .025f, s * .05f), V(.11f, .018f, .02f)); g.Log("brass_knob", "brass_knob", V(w - .075f, my + .025f, s * .02f), V(w - .075f, my + .025f, s * .052f), .009f, 8, 0); g.Box("brass_knob", V(w - .075f, my - .07f, s * .0215f), V(.014f, .022f, .004f)); }
            foreach (float y in new[] { .26f, h - .26f }) g.Box("brass_knob", V(.004f, y, 0), V(.016f, .1f, t + .006f));
            g.Build("painted leaf", leaf, false); return V(w, h, t);
        }

        // ---------------------------------------------------------------- walls
        static readonly O FrontDoor = new(6.2f, .98f, 0, 2.04f);
        static readonly O[] Front = { new(1.5f, 1.2f, .92f, 2.02f), new(3.5f, 1.2f, .92f, 2.02f), FrontDoor }, Back = { new(1.35f, 1.2f, 1.02f, 2.12f), new(9.6f, 1.2f, .92f, 2.02f) }, Left = { new(2.4f, 1.2f, .92f, 2.02f) }, Right = { new(3.0f, .7f, 1.34f, 2.04f), new(6.3f, 1.2f, .92f, 2.02f) };
        static readonly O LoftLeft = new(5.3f, 1.2f, 3.62f, 4.72f), LoftRight = new(4.2f, 1.2f, 3.62f, 4.72f);
        static void Shell()
        {
            var g = new Geo(); Logs(g, V(W, 0, 0), V(0, 0, 0), Flip(Front, W), 0, Knee); Logs(g, V(0, 0, D), V(W, 0, D), Back, 0, Knee); Logs(g, V(0, 0, 0), V(0, 0, D), Left, .5f, Knee); Logs(g, V(W, 0, D), V(W, 0, 0), Flip(Right, D), .5f, Knee); g.Build("logs", C, false);
            var r = new Geo(); foreach (var (x, o) in new[] { (0f, LoftLeft), (W, LoftRight) })
            {
                for (int i = 0; i < 16; i++) { float y = Knee + .07f + i * Pitch, half = (Ridge - y) / Tan; if (half < .25f) break; float z0 = Mid - half + .06f, z1 = Mid + half - .06f; if (y > o.bottom - .06f && y < o.top + .06f) { r.Log("log_wall", "wood_cut", V(x, y, z0), V(x, y, o.at - o.width / 2), LogR); r.Log("log_wall", "wood_cut", V(x, y, o.at + o.width / 2), V(x, y, z1), LogR); } else r.Log("log_wall", "wood_cut", V(x, y, z0), V(x, y, z1), LogR); }
                Reveal(r, V(x, 0, o.at), Quaternion.Euler(0, 90, 0), o);
                foreach (int s in new[] { -1, 1 }) Sloped(r, "chinking", x + s * .068f, .05f, D - .05f, Knee, Under, s, o);
            }
            r.Build("gables", C, false);
            Solid(V(0, 0, 0), V(W, 0, 0), 0, 4.2f, .34f, FrontDoor); Solid(V(0, 0, D), V(W, 0, D), 0, 4.2f, .34f); Solid(V(0, 0, 0), V(0, 0, D), 0, 7, .34f); Solid(V(W, 0, 0), V(W, 0, D), 0, 7, .34f);
            void Win(string n, Vector3 at, float yaw) => Put(n, at, yaw, C); foreach (var o in Front.Take(2)) Win("window_cabin", V(o.at, o.bottom, 0), 0); foreach (var o in Back) Win("window_cabin", V(o.at, o.bottom, D), 180); Win("window_cabin", V(0, .92f, 2.4f), 90); Win("window_small", V(W, 1.34f, 3), -90); Win("window_cabin", V(W, .92f, 6.3f), -90); Win("window_cabin", V(0, LoftLeft.bottom, LoftLeft.at), 90); Win("window_cabin", V(W, LoftRight.bottom, LoftRight.at), -90);
            var t = new Geo(); foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -.16f, .16f }) t.Box("wood_trim", V(FrontDoor.at + s * .535f, 1.04f, z), V(.1f, 2.14f, .03f)); foreach (float z in new[] { -.16f, .16f }) t.Box("wood_trim", V(FrontDoor.at, 2.1f, z), V(1.2f, .12f, .035f)); t.Box("wood_trim", V(FrontDoor.at, .005f, 0), V(1, .04f, .34f));
            foreach (var (at, s) in new[] { (V(W / 2, -.3f, 0), V(W + .3f, .56f, .34f)), (V(W / 2, -.3f, D), V(W + .3f, .56f, .34f)), (V(0, -.3f, D / 2), V(.34f, .56f, D + .3f)), (V(W, -.3f, D / 2), V(.34f, .56f, D + .3f)) }) t.Box("chimney_stone", at, s, default, 1, false); t.Build("trim and footing", C, false);
        }
        static void Roof()
        {
            var r = new Geo(); const float eave = .75f, slope = 40; float run = (D / 2 + eave) / Mathf.Cos(slope * Mathf.Deg2Rad);
            foreach (int s in new[] { -1, 1 })
            {
                var q = Quaternion.Euler(s * slope, 0, 0); Vector3 mid = V(W / 2, Ridge + .12f, Mid) + q * V(0, 0, s * run / 2); float cos = Mathf.Cos(slope * Mathf.Deg2Rad);
                void Part(float x0, float x1, float u0, float u1) { Vector3 c = V((x0 + x1) / 2, Ridge + .12f, Mid) + q * V(0, 0, s * (u0 + u1) / 2); r.Box("shingle", c + q * Vector3.up * .06f, V(x1 - x0, .07f, u1 - u0), q, 1, false); r.Box("deck", c - q * Vector3.up * .01f, V(x1 - x0 - (x0 < 0 || x1 > W ? .04f : 0), .05f, u1 - u0 - .04f), q, .5f); }
                // the front slope is open where the dormer stands
                float uj = (Mid - DZ) / cos, uf = Mid / cos; if (s > 0) Part(-.75f, W + .75f, 0, run); else { Part(-.75f, DX0, 0, run); Part(DX1, W + .75f, 0, run); Part(DX0, DX1, 0, uj + .05f); Part(DX0, DX1, uf - .03f, run); }
                foreach (float x in new[] { -.72f, W + .72f }) r.Box("wood_trim", V(x, mid.y, mid.z) + q * Vector3.up * -.02f, V(.04f, .2f, run + .02f), q); r.Box("wood_trim", V(W / 2, Ridge + .12f, Mid) + q * V(0, -.02f, s * run), V(W + 1.48f, .16f, .035f), q);
                foreach (float x in new[] { -.55f, -.3f, W + .3f, W + .55f }) r.Box("wood_trim", V(x, mid.y, mid.z) - q * Vector3.up * .1f, V(.07f, .14f, run - .06f), q);
                // what the winter has left there: thick, sagging over the eaves, thin along the ridge
                int side = s; void Snow(float xa, float xb, float va, float vb, int nu, int nv) => Drape("roof snow", "snow", C, nu, nv, (u, v) => { float x = Mathf.Lerp(xa, xb, u), vv = Mathf.Lerp(va, vb, v), z = vv * (run + .1f), e = Mathf.Min(1, Mathf.Min(u, 1 - u) * 22 * (xb - xa) / (W + 1.6f)) * Mathf.Min(1, (1 - vv) * 12) * (va > 0 ? Mathf.Min(1, (vv - va) * 30 + .3f) : 1); return V(x, Ridge + .12f, Mid) + q * V(0, .135f + Mathf.Sqrt(Mathf.Max(0, e)) * (.16f + .12f * vv + Nz(x, z * side, .6f) * .12f) - (vv > .999f ? .02f : 0), side * z); });
                if (s > 0) Snow(-.8f, W + .8f, 0, 1, 60, 26); else { float vj = uj / (run + .1f), vf = uf / (run + .1f); Snow(-.8f, DX0 - .02f, 0, 1, 28, 26); Snow(DX1 + .02f, W + .8f, 0, 1, 28, 26); Snow(DX0, DX1, 0, vj, 12, 8); Snow(DX0, DX1, vf, 1, 12, 6); }
            }
            for (float y = -.5f; y < 7.9f; y += .6f) { bool low = y < 2.2f; r.Box("chimney_stone", V(-.5f, y + .3f, Mid) + V(Geo.R(-.015f, .015f), 0, Geo.R(-.015f, .015f)), V(low ? .95f : .62f, .61f, low ? 1.3f : .66f), default, 1, false); }
            r.Build("roof", C, false); Drape("chimney snow", "snow", C, 8, 8, (u, v) => V(-.83f + u * .66f, 8.21f + .1f * Mathf.Sin(u * 3.14f) * Mathf.Sin(v * 3.14f), Mid - .35f + v * .7f));
            // the attic seen from inside
            var c = new Geo(); foreach (var (x0, x1) in new[] { (.05f, W - .05f) }) { float f0 = Mid - (Ridge - Flat) / Tan, f1 = Mid + (Ridge - Flat) / Tan; c.Sheet("cabin_ceiling", x0, f0, x1, f1, Flat, false, null, .8f, null, true); Slope(c, "cabin_ceiling", x0, X1, .68f, Under(.68f), f0, Flat); Slope(c, "cabin_ceiling", X2, x1, .68f, Under(.68f), f0, Flat); Slope(c, "cabin_ceiling", x0, x1, f1, Flat, D - .68f, Under(.68f)); foreach (var (z, a, b) in new[] { (.7f, V(x0, Up, .7f), V(X1, Up, .7f)), (.7f, V(X2, Up, .7f), V(x1, Up, .7f)), (D - .7f, V(x1, Up, D - .7f), V(x0, Up, D - .7f)) }) c.Wall(a, b, Under(.7f) - Up, new[] { (9f, "cabin_partition") }, null, null, 0, null, .8f); }
            c.Build("loft lining", C, false); Solid(V(0, 0, .6f), V(X1, 0, .6f), Up, Flat, .2f); Solid(V(X2, 0, .6f), V(W, 0, .6f), Up, Flat, .2f); Solid(V(0, 0, D - .6f), V(W, 0, D - .6f), Up, Flat, .2f);
        }
        static readonly (float x0, float z0, float x1, float z1)[] HallDeck = { (X1, .05f, X2, 2.0f), (6.0f, 2.0f, X2, 5.6f), (X1, 5.6f, X2, D - .05f) };
        static void Floors()
        {
            var f = new Geo(); f.Sheet("cabin_floor", .05f, .05f, X2, D - .05f, 0, true, null, .6f); f.Sheet("cabin_floor", X2, 4.2f, W - .05f, D - .05f, 0, true, null, .6f); f.Sheet("cabin_floor", X2, .05f, W - .05f, 1.7f, 0, true, null, .6f); f.Build("floor", C, true, SurfaceKind.Wood);
            var b = new Geo(); b.Sheet("cabin_bathtile", X2, 1.7f, W - .05f, 4.2f, .008f, true, null, .6f); b.Build("bath floor", C, true, SurfaceKind.Tile);
            var u = new Geo(); u.Sheet("cabin_floor", .05f, .6f, X1, D - .6f, Up, true, null, .6f, null, true); u.Sheet("cabin_floor", X2, .6f, W - .05f, D - .6f, Up, true, null, .6f, null, true); foreach (var h in HallDeck) u.Sheet("cabin_floor", h.x0, Mathf.Max(h.z0 < .1f ? .14f : .6f, h.z0), h.x1, Mathf.Min(D - .6f, h.z1), Up, true, null, .6f, null, true); u.Build("loft floor", C, true, SurfaceKind.Wood);
            var c = new Geo(); c.Sheet("cabin_ceiling", .02f, .02f, X1, D - .02f, H, false, null, .8f, null, true); c.Sheet("cabin_ceiling", X2, .02f, W - .02f, D - .02f, H, false, null, .8f, null, true); foreach (var h in HallDeck) c.Sheet("cabin_ceiling", h.x0, h.z0, h.x1, h.z1, H, false, null, .8f, null, true);
            foreach (var (at, s) in new[] { (V(6.0f, 2.675f, 3.8f), V(.04f, .3f, 3.64f)), (V(5.5f, 2.675f, 2.0f), V(1.0f, .3f, .04f)), (V(5.5f, 2.66f, 5.6f), V(1.0f, .27f, .04f)) }) c.Box("wood_trim", at, s);
            c.Box("wood_trim", V(X1, 2.675f, 3.8f), V(.112f, .30f, 3.68f));   // between the two storeys, above the stairs: here there is no ceiling to hide the joint
            for (int i = 0; i < 6; i++) c.Log("log_wall", null, V(.05f, H - .07f, .7f + i * 1.4f), V(X1 - .03f, H - .07f, .7f + i * 1.4f), .085f, 12); c.Build("ceiling", C, false);
        }
        // ---------------------------------------------------------------- inside walls
        static readonly O LivingDoor = new(1.0f, .98f, 0, 2.04f), KitchenDoor = new(7.2f, .98f, 0, 2.04f), StoreDoor = new(.95f, .98f, 0, 2.04f), BathDoor = new(3.2f, .98f, 0, 2.04f), ParentsDoor = new(6.4f, .98f, 0, 2.04f), EmilyDoor = new(6.05f, .98f, 0, 2.04f), AtticDoor = new(4.0f, .98f, 0, 2.04f);
        static void Across(Geo g, float x, O[] o, string west, string east) { g.Wall(V(x - .05f, 0, .05f), V(x - .05f, 0, D - .05f), H, new[] { (9f, west) }, o.Select(k => new O(k.at - .05f, k.width, 0, k.top)).ToArray(), null, .1f, "wood_trim", .6f); g.Wall(V(x + .05f, 0, D - .05f), V(x + .05f, 0, .05f), H, new[] { (9f, east) }, o.Select(k => new O(D - .05f - k.at, k.width, 0, k.top)).ToArray(), null, 0, null, .6f); Solid(V(x, 0, 0), V(x, 0, D), 0, Up, .1f, o); Frames(g, x, 0, o); }
        static void Frames(Geo g, float x, float y, O[] o) { foreach (var k in o) foreach (float s in new[] { -.062f, .062f }) { foreach (int e in new[] { -1, 1 }) g.Box("wood_trim", V(x + s, y + 1.04f, k.at + e * (k.width / 2 + .045f)), V(.025f, 2.1f, .09f)); g.Box("wood_trim", V(x + s, y + k.top + .045f, k.at), V(.025f, .09f, k.width + .18f)); } }
        static void Partitions()
        {
            var g = new Geo(); Across(g, X1, new[] { LivingDoor, KitchenDoor }, "cabin_partition", "wall_pale"); Across(g, X2, new[] { StoreDoor, BathDoor, ParentsDoor }, "wall_pale", "wall_pale");
            (float, string)[] tile = { (1.28f, "tile_wall"), (9, "wall_blue") };
            g.Wall(V(W - .07f, 0, 1.64f), V(X2 + .05f, 0, 1.64f), H, new[] { (9f, "cabin_partition") }, null, null, 0, null, .6f); g.Wall(V(X2 + .05f, 0, 1.75f), V(W - .07f, 0, 1.75f), H, tile, null, null, 0, null, .6f); g.Wall(V(W - .07f, 0, 4.15f), V(X2 + .05f, 0, 4.15f), H, tile, null, null, 0, null, .6f); g.Wall(V(X2 + .05f, 0, 4.25f), V(W - .07f, 0, 4.25f), H, new[] { (9f, "wall_blue") }, null, null, 0, null, .6f);
            g.Wall(V(X2 + .056f, 0, 4.15f), V(X2 + .056f, 0, 1.75f), H, tile, new[] { new O(4.15f - BathDoor.at, .98f, 0, 2.04f) }, null, 0, null, .6f); g.Wall(V(W - .145f, 0, 1.75f), V(W - .145f, 0, 4.15f), H, tile, new[] { new O(3.0f - 1.75f, .7f, 1.34f, 2.04f) }, null, .1f, "wood_trim", .6f);
            foreach (float z in new[] { 1.7f, 4.2f }) Solid(V(X2, 0, z), V(W, 0, z), 0, Up, .1f);
            // loft
            O Lift(O o) => new(o.at, o.width, Up, Up + o.top); Sloped(g, "wall_blue", X1 - .05f, .7f, D - .7f, Up, LoftCeiling, -1, Lift(EmilyDoor)); Sloped(g, "cabin_partition", X1 + .05f, .7f, D - .7f, Up, LoftCeiling, 1, Lift(EmilyDoor)); Sloped(g, "cabin_partition", X2 - .05f, .7f, D - .7f, Up, LoftCeiling, -1, Lift(AtticDoor)); Sloped(g, "cabin_partition", X2 + .05f, .7f, D - .7f, Up, LoftCeiling, 1, Lift(AtticDoor));
            Frames(g, X1, Up, new[] { EmilyDoor }); Frames(g, X2, Up, new[] { AtticDoor }); g.Wall(V(.07f, Up, 3.7f), V(X1 - .05f, Up, 3.7f), Flat - Up, new[] { (9f, "wall_blue") }, null, null, 0, null, .6f); Solid(V(0, 0, 3.65f), V(X1, 0, 3.65f), Up, Flat, .1f); Solid(V(X1, 0, 0), V(X1, 0, D), Up, Flat, .1f, EmilyDoor); Solid(V(X2, 0, 0), V(X2, 0, D), Up, Flat, .1f, AtticDoor);
            foreach (var (a, b) in new[] { (V(.16f, .05f, 2.5f), V(.03f, .1f, 4.8f)), (V(2.5f, .05f, .16f), V(4.7f, .1f, .03f)) }) g.Box("wood_trim", a, b); foreach (int s in new[] { 1, 2 }) g.Box("wood_trim", V((X2 + W) / 2, 1.29f, s == 1 ? 1.765f : 4.135f), V(W - X2 - .1f, .05f, .03f)); g.Build("partitions", C, false);
            var door = C; doors["front"] = DoorAt(door, "panel:paint_door_red", V(FrontDoor.at - .465f, .02f, -.02f), 0, "Front door", false, true); void In(string k, O o, float x, float y, bool open = false, string paint = "paint_door_cream") { doors[k] = DoorAt(door, "panel:" + paint, V(x, y + .01f, o.at - .465f), -90, k + " door", open); }
            In("living", LivingDoor, X1, 0, true); In("kitchen", KitchenDoor, X1, 0, true); In("storage", StoreDoor, X2, 0, false, "paint_door_sage"); In("bath", BathDoor, X2, 0, false, "paint_door_sage"); In("guest", ParentsDoor, X2, 0); In("emily", EmilyDoor, X1, Up, false, "paint_door_blue"); In("bedroom", AtticDoor, X2, Up);
        }
        static Vector3 With(this Vector3 v, float z) => new(v.x, v.y, z);
        static readonly Dictionary<string, Door> doors = new();

        // ---------------------------------------------------------------- stairs, and what is under them
        static void Stairs()
        {
            const int n = 14; const float z0 = 2, z1 = 5.6f, rise = Up / n, go = (z1 - z0) / n; var g = new Geo(); for (int i = 0; i < n; i++) { float y = (i + 1) * rise, z = z0 + i * go; if (i < n - 1) g.Box("wood_trim", V(5.52f, y - .02f, z + go / 2 - .015f), V(.94f, .04f, go + .04f)); g.Box("cabin_partition", V(5.52f, y - rise / 2 - .02f, z + .012f), V(.94f, rise, .02f), default, .5f); }
            float ang = Mathf.Atan2(Up, z1 - z0) * Mathf.Rad2Deg, len = Mathf.Sqrt(Up * Up + (z1 - z0) * (z1 - z0)); var q = Quaternion.Euler(-ang, 0, 0); foreach (float x in new[] { 5.07f, 6.0f }) g.Box("wood_trim", V(x, Up / 2 + .02f, (z0 + z1) / 2), V(.05f, .26f, len), q); g.Build("stairs", C, false);
            var ramp = new GameObject("stair ramp"); ramp.transform.SetParent(C, false); ramp.transform.localPosition = V(5.5f, Up / 2 + .02f, (z0 + z1) / 2) - q * Vector3.up * .05f; ramp.transform.localRotation = q; ramp.AddComponent<BoxCollider>().size = V(.96f, .1f, len + .06f); ramp.AddComponent<Surface>().kind = SurfaceKind.Stair;
            O cup = new(4.85f, .72f, 0, 1.52f); var p = new Geo(); Sloped(p, "cabin_partition", 6.02f, z0, z1, 0, z => Mathf.Min(H, (z - z0) / (z1 - z0) * Up), 1, cup); p.Wall(V(X1, 0, z1 + .02f), V(6.02f, 0, z1 + .02f), H, new[] { (9f, "cabin_partition") }, null, null, 0, null, .6f); foreach (int e in new[] { -1, 1 }) p.Box("wood_trim", V(6.035f, .76f, cup.at + e * .395f), V(.03f, 1.6f, .07f)); p.Box("wood_trim", V(6.035f, 1.56f, cup.at), V(.03f, .08f, .86f)); p.Build("stair side", C, false); Solid(V(6.0f, 0, z0 + .9f), V(6.0f, 0, z1), 0, 2.5f, .06f); Solid(V(X1, 0, z1), V(6, 0, z1), 0, 2.5f, .06f);
            // a low door that has never opened. Nothing is decided about what is below; the cold is.
            var r = new GameObject("Cupboard under the stairs").transform; r.SetParent(C, false); r.localPosition = V(6.03f, .015f, cup.at - .36f); r.localRotation = Quaternion.Euler(0, -90, 0); var leaf = new GameObject("leaf").transform; leaf.SetParent(r, false); var l = new Geo(); for (int i = 0; i < 5; i++) l.Box("wood_door", V(.072f + i * .144f, .75f, 0), V(.139f, 1.5f, .028f), Quaternion.Euler(0, 0, Geo.R(-.2f, .2f))); foreach (float y in new[] { .28f, 1.22f }) l.Box("wood_trim", V(.36f, y, -.022f), V(.66f, .1f, .02f)); l.Box("iron_dark", V(.63f, .78f, -.03f), V(.035f, .16f, .02f)); l.Build("planks", leaf, true); var d = r.gameObject.AddComponent<Door>(); d.leaf = leaf; d.locked = true; d.rustic = true; d.lockedLine = "c_cupboard"; doors["cupboard"] = d;
            // balustrade
            var b = new Geo(); for (float z = z0; z <= z1 + .01f; z += .3f) b.Box("wood_trim", V(6.0f, Up + .45f, z), V(.035f, .9f, .035f)); for (float x = 5.1f; x < 6; x += .3f) b.Box("wood_trim", V(x, Up + .45f, z0), V(.035f, .9f, .035f)); b.Box("wood_trim", V(6, Up + .92f, (z0 + z1) / 2), V(.06f, .05f, z1 - z0 + .06f)); b.Box("wood_trim", V(5.5f, Up + .92f, z0), V(1, .05f, .06f)); b.Log("wood_trim", null, V(6.02f, .95f, z0 + .1f), V(6.02f, Up + .92f, z1), .026f, 10, .002f); for (int i = 1; i < 7; i++) { float z = z0 + i * .5f, y = (z - z0) / (z1 - z0) * Up; b.Box("wood_trim", V(6.02f, y + .5f, z), V(.03f, .92f, .03f)); } b.Build("balustrade", C, false);
            Solid(V(6, 0, z0), V(6, 0, z1), Up, Up + 1.0f, .06f); Solid(V(X1, 0, z0), V(6, 0, z0), Up, Up + 1, .06f); Solid(V(6.02f, 0, z0 + .55f), V(6.02f, 0, z1), 1.4f, Up, .05f);
        }
    }
}
