using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;
using Object = UnityEngine.Object;

namespace UnwrittenMemories.EditorTools
{
    /// U004-R2: the illusion of home. The dormer nook, what a family leaves lying about, cloth that moves, and the first signs that the house has been shut up for a long time.
    public static partial class CabinBuilder
    {
        // ---------------------------------------------------------------- the dormer over the landing, looking at the lake
        const float DY = 5.35f, DTan = .1405f, DX0 = X1 - .1f, DX1 = X2 + .1f, NookWin = 6.2f;
        static float DormerRoof(float z) => DY + (z + .35f) * DTan;
        static float MainRoof(float z) => Ridge + .12f - (Mid - z) * Tan;
        static float DZ => (DY + .35f * DTan - (Ridge + .12f - Mid * Tan)) / (Tan - DTan);
        static readonly O Nook = new(NookWin - X1, 1.2f, 3.62f - Up, 4.72f - Up);
        /// A triangle (or a quad with p3) facing the given way, uv projected on the plane it faces.
        static void Face(Geo g, string m, Vector3 facing, Vector3 a, Vector3 b, Vector3 c, Vector3? d = null)
        {
            Vector3 dd = d ?? c; if (Vector3.Dot(Vector3.Cross(c - a, b - a), facing) < 0) { if (d.HasValue) (b, dd) = (dd, b); else { (b, c) = (c, b); dd = c; } }
            Vector2 U(Vector3 p) => Mathf.Abs(facing.x) > .5f ? new(p.z, p.y) : Mathf.Abs(facing.z) > .5f ? new(p.x, p.y) : new(p.x, p.z); g.Quad(m, a, b, c, dd, U(a), U(b), U(c), U(dd));
        }
        static void Dormer()
        {
            var r = new Geo(); float dz = DZ; const int n = 10;
            // the cheeks, from the main roof up to the dormer's own; and its face with the window
            foreach (var (x, f) in new[] { (DX0, Vector3.left), (DX1, Vector3.right) }) for (int i = 0; i < n; i++) { float z0 = dz * i / n, z1 = dz * (i + 1) / n; Face(r, "plank_red", f, V(x, MainRoof(z0), z0), V(x, MainRoof(z1), z1), V(x, DormerRoof(z1), z1), V(x, DormerRoof(z0), z0)); }
            float y0 = MainRoof(0) - .02f; r.Wall(V(DX1, y0, -.04f), V(DX0, y0, -.04f), DormerRoof(0) - y0, new[] { (9f, "plank_red") }, new[] { new O(DX1 - NookWin, 1.2f, 3.62f - y0, 4.72f - y0) }, null, 0, null, .5f);
            foreach (float x in new[] { DX0, DX1 }) r.Box("wood_trim", V(x, (y0 + DormerRoof(0)) / 2, -.06f), V(.12f, DormerRoof(0) - y0, .06f));
            var q = Quaternion.Euler(-Mathf.Atan(DTan) * Mathf.Rad2Deg, 0, 0); float za = -.38f, zb = dz + .12f, len = (zb - za) / Mathf.Cos(Mathf.Atan(DTan)); Vector3 c = V((DX0 + DX1) / 2, DormerRoof((za + zb) / 2), (za + zb) / 2);
            r.Box("shingle", c + q * Vector3.up * .06f, V(DX1 - DX0 + .3f, .07f, len), q, 1, false); r.Box("deck", c - q * Vector3.up * .01f, V(DX1 - DX0 + .26f, .05f, len - .04f), q, .5f); r.Box("wood_trim", V(c.x, DormerRoof(za) - .01f, za), V(DX1 - DX0 + .34f, .16f, .035f), q);
            r.Build("dormer", C, false); Put("window_cabin", V(NookWin, 3.62f, 0), 0, C);
            Drape("dormer snow", "snow", C, 16, 14, (u, v) => { float x = Mathf.Lerp(DX0 - .17f, DX1 + .17f, u), z = Mathf.Lerp(za, zb - .05f, v), e = Mathf.Min(1, Mathf.Min(u, 1 - u) * 14) * Mathf.Min(1, v * 10 + .25f); return V(x, DormerRoof(z) + .095f + Mathf.Sqrt(e) * (.15f + Nz(x, z, .8f) * .08f), z); });
            // inside: a flat ceiling, the face with its window, the two sides
            var k = new Geo(); float f0 = Mid - (Ridge - Flat) / Tan; k.Sheet("cabin_ceiling", X1, .14f, X2, f0, Flat, false, null, .8f, null, true); k.Wall(V(X1, Up, .15f), V(X2, Up, .15f), Flat - Up, new[] { (9f, "wall_cream") }, new[] { Nook }, null, .19f, "wood_trim", .6f);
            foreach (var (x, f) in new[] { (X1 + .05f, Vector3.right), (X2 - .05f, Vector3.left) })
            {
                Face(k, "cabin_partition", f, V(x, Up, .15f), V(x, Up, .7f), V(x, Flat, .7f), V(x, Flat, .15f));
                for (int i = 0; i < n; i++) { float z0 = Mathf.Lerp(.7f, f0, i / (float)n), z1 = Mathf.Lerp(.7f, f0, (i + 1f) / n); Face(k, "cabin_partition", f, V(x, Under(z0), z0), V(x, Under(z1), z1), V(x, Flat, z1), V(x, Flat, z0)); }
            }
            k.Build("nook lining", C, false); Solid(V(X1, 0, .1f), V(X2, 0, .1f), Up, Flat, .1f);
        }
        static void NookFurniture(Transform g)
        {
            Bx("window seat", "wood_light", g, V(NookWin, Up + .21f, .43f), V(2.24f, .42f, .52f), 0, true); Bx("seat lip", "wood_trim", g, V(NookWin, Up + .4f, .695f), V(2.26f, .04f, .03f)); Bx("seat cushion", "cushion_sage", g, V(NookWin, Up + .47f, .42f), V(2.14f, .1f, .46f));
            Pillow(g, "cushion_red", V(5.4f, Up + .52f, .34f), 12, -18); Pillow(g, "cushion_sage", V(5.7f, Up + .52f, .32f), -8, -12); Pillow(g, "cushion_red", V(7.0f, Up + .52f, .34f), 4, -16); Paint(Put("sheet_crumpled", V(6.8f, Up + .52f, .5f), 70, g, .45f), "", "wool_plaid");
            Put("book_encyclopedia_set_01", V(6.15f, Up + .52f, .55f), 100, g, 1, 2, 'n', V(0, 0, 90)); Point_("nook", V(NookWin, Up + .02f, 1.15f), 180); Point_("nook_window", V(NookWin, Up + 1.2f, .1f));
            Curtains(g, V(NookWin, 4.86f, .32f), 180, .52f, 1.42f);
        }
        static void Pillow(Transform g, string mat, Vector3 at, float yaw, float lean) { var p = Paint(Put("throw_pillows_01", at, yaw, g, .62f, mat == "cushion_red" ? 0 : 1, 'n', V(lean, 0, 0)), "", mat); p.name = "pillow"; p.transform.position += Vector3.up * (g.TransformPoint(at).y - Bounds(p).min.y - .03f); }

        // ---------------------------------------------------------------- resting things on what they stand on
        /// The height of the first surface of onto under (x, z), from above, in C's metres.
        static float SurfaceY(GameObject onto, float x, float z, float from = 9)
        {
            var temp = new List<MeshCollider>(); foreach (var f in onto.GetComponentsInChildren<MeshFilter>()) if (f.sharedMesh) { var mc = f.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = f.sharedMesh; temp.Add(mc); }
            Physics.SyncTransforms(); var o = C.TransformPoint(V(x, from, z)); float best = float.NaN;
            foreach (var h in Physics.RaycastAll(o, Vector3.down, from + 3, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) if (temp.Contains(h.collider)) { best = h.point.y - C.position.y; break; }
            foreach (var m in temp) Object.DestroyImmediate(m); return best;
        }
        /// Moves g so that its lowest point rests on onto under its own centre.
        static GameObject RestOn(GameObject g, GameObject onto, float sink = .002f) { var b = Bounds(g); var lp = C.InverseTransformPoint(b.center); float y = SurfaceY(onto, lp.x, lp.z, b.max.y - C.position.y + .5f); if (!float.IsNaN(y)) g.transform.position += Vector3.up * (y - (b.min.y - C.position.y) - sink); else Debug.LogWarning("[UM] nothing under " + g.name); return g; }
        /// A model laid over (on its side, on its back) so that it rests on the floor at the given height.
        static GameObject Lay(string n, Vector3 at, float yaw, Vector3 tilt, Transform p, float s = 1) { var o = Put(n, at, yaw, p, s, -1, 'n', tilt); o.transform.position += Vector3.up * (p.TransformPoint(at).y - Bounds(o).min.y); return o; }

        // ---------------------------------------------------------------- cloth
        /// A hanging sheet of cloth, pinned along its top, with a few soft folds; simulated only near Claire (Fabric).
        static GameObject Hang(string name, string mat, Transform p, Vector3 top, float yaw, float w, float h, float folds, float depth = .035f, int nu = 14, int nv = 18, float swing = .35f)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); float ph = Geo.R(0, 6);
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { float u = i / (float)nu, k = j / (float)nv, x = (u - .5f) * w * (1 - .06f * k); v.Add(V(x, -k * h, Mathf.Sin(u * folds * Mathf.PI * 2 + ph) * depth * (.6f + .4f * k))); uv.Add(new(u * w, 1 - k * h)); }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = j * (nu + 1) + i, b = a + nu + 1; t.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b }); }
            var m = new Mesh { name = name }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); Keep(m);
            var g = new GameObject(name); g.transform.SetParent(p, false); g.transform.localPosition = top; g.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var r = g.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = m; r.sharedMaterial = MaterialBuilder.Find(mat); r.rootBone = g.transform; r.updateWhenOffscreen = false; r.shadowCastingMode = ShadowCastingMode.TwoSided; r.localBounds = new Bounds(V(0, -h / 2, 0), V(w + .6f, h + .4f, .8f));
            var c = g.AddComponent<Cloth>(); c.useGravity = true; c.worldVelocityScale = 0; c.worldAccelerationScale = 0; c.damping = .35f; c.stretchingStiffness = .95f; c.bendingStiffness = .25f; c.friction = .6f; c.sleepThreshold = .02f; c.useTethers = true;
            var co = new ClothSkinningCoefficient[c.vertices.Length]; var cv = c.vertices; for (int i = 0; i < co.Length; i++) { float down = -cv[i].y / h; co[i].maxDistance = down < .02f ? 0 : swing * Mathf.Clamp01(down * 1.4f); co[i].collisionSphereDistance = .01f; } c.coefficients = co;
            g.AddComponent<Fabric>(); return g;
        }
        /// Curtains on a rod: two cloth panels, gathered, clear of the frame and the sill.
        static void Curtains(Transform g, Vector3 at, float yaw, float panel = .52f, float drop = 1.5f)
        {
            var q = Quaternion.Euler(0, yaw, 0); Put("curtain_rod", at, yaw, g);
            foreach (int s in new[] { -1, 1 }) Hang("curtain", "curtain_linen", g, at + q * V(s * (.6f + panel * .1f), -.03f, 0), yaw, panel, drop, 3.5f, .03f);
        }
        static void Towel(Transform g, string mat, Vector3 top, float yaw, float w = .42f, float h = .62f) { Hang("towel", mat, g, top, yaw, w, h, 1.2f, .012f, 10, 12, .2f); var k = new Geo(); k.Box(mat, V(0, .006f, -.012f), V(w, .03f, .05f)); var o = k.Build("towel fold", g, false); o.transform.localPosition = top; o.transform.localRotation = Quaternion.Euler(0, yaw, 0); }

        // ---------------------------------------------------------------- things on tables
        static void Plate(Geo k, Vector3 at, float r = .115f) { k.Log("china_white", "china_white", at, at + V(0, .012f, 0), r, 20, 0); k.Log("china_white", "china_white", at + V(0, .012f, 0), at + V(0, .02f, 0), r * .98f, 20, 0); }
        static void Glass(Geo k, Vector3 at) { k.Log("glass_window", "glass_window", at, at + V(0, .11f, 0), .033f, 12, 0); }
        static void Cutlery(Geo k, Vector3 at, float yaw) { var q = Quaternion.Euler(0, yaw, 0); k.Box("cutlery", at + q * V(-.13f, .003f, 0), V(.016f, .005f, .19f), q); k.Box("cutlery", at + q * V(.13f, .003f, 0), V(.014f, .005f, .2f), q); }
        static void Napkin(Geo k, Vector3 at, float yaw, string mat = "linen_white") => k.Box(mat, at + V(0, .006f, 0), V(.12f, .012f, .18f), Quaternion.Euler(0, yaw, 0));
        static void Paper(Geo k, Vector3 at, float yaw) { var q = Quaternion.Euler(0, yaw, 0); k.Box("newsprint", at + V(0, .005f, 0), V(.3f, .01f, .42f), q); k.Box("newsprint", at + q * V(.02f, .012f, -.03f), V(.28f, .004f, .4f), q * Quaternion.Euler(0, 4, 0)); }
        static void Toothbrushes(Transform g, Vector3 at)
        {
            var k = new Geo(); k.Log("glass_frosted", "glass_frosted", at, at + V(0, .095f, 0), .03f, 12, 0); string[] c = { "plastic_blue", "plastic_red", "plastic_green" };
            for (int i = 0; i < 3; i++) { var q = Quaternion.Euler(-14 + i * 4, i * 120 + 20, 0); Vector3 b = at + V(0, .02f, 0), e = b + q * V(0, .18f, 0); k.Log(c[i], c[i], b, e, .0055f, 6, 0); k.Box("bristle", e + q * V(0, -.012f, .008f), V(.011f, .026f, .012f), q); }
            k.Build("toothbrushes", g, false);
        }
        static void Bottles(Geo k, Vector3 at, int n, int seed)
        {
            var rng = new System.Random(seed); string[] m = { "plastic_white", "plastic_blue", "glass_brown", "plastic_green", "ceramic_cream" };
            for (int i = 0; i < n; i++) { float h = .08f + (float)rng.NextDouble() * .1f, r = .02f + (float)rng.NextDouble() * .018f; var b = at + V(i * .075f, 0, (float)rng.NextDouble() * .03f); string mm = m[rng.Next(m.Length)]; k.Log(mm, mm, b, b + V(0, h, 0), r, 10, 0); k.Log("plastic_white", "plastic_white", b + V(0, h, 0), b + V(0, h + .02f, 0), r * .55f, 8, 0); }
        }
        static void Cobweb(Transform g, Vector3 at, float yaw, float roll, float s = .5f) => Card("cobweb", Geo.R(0, 1) < .5f ? "cobweb_a" : "cobweb_b", g, at, yaw, s, s, 0, roll);
        static void Hamper(Transform g, Vector3 at)
        {
            var k = new Geo(); k.Log("wicker", "wicker", at, at + V(0, .52f, 0), .2f, 16, .004f); k.Log("wicker", "wicker", at + V(0, .52f, 0), at + V(0, .56f, 0), .215f, 16, .002f); k.Build("laundry basket", g, true);
            Paint(Put("sheet_crumpled", at + V(.04f, .5f, .05f), 40, g, .34f), "", "terry");
        }

        // ---------------------------------------------------------------- what is lying about, and what has gathered
        static void Home()
        {
            var g = Group("Lived in", C);
            // the window seat in the living room
            var wb = GameObject.Find("Living room").transform.Find("painted_wooden_bench").gameObject; float seat = SurfaceY(wb, 3.4f, .7f, 2); Bx("bench cushion", "cushion_red", g, V(3.4f, seat + .035f, .7f), V(1.0f, .07f, .4f)); Pillow(g, "cushion_sage", V(2.98f, seat + .07f, .56f), 8, -16); Pillow(g, "cushion_red", V(3.8f, seat + .07f, .58f), -10, -14);
            // the hall: a runner, winter things, pictures, a wardrobe behind the kitchen door
            var run = Bx("hall runner", "runner_rag", g, V(6.72f, .004f, 4.35f), V(.72f, .008f, 3.9f)); var rc = new GameObject("runner step"); rc.transform.SetParent(g, false); rc.transform.localPosition = V(6.72f, .005f, 4.35f); rc.AddComponent<BoxCollider>().size = V(.72f, .012f, 3.9f); rc.AddComponent<Surface>().kind = SurfaceKind.Rug;
            Tint(Put("painted_wooden_cabinet_02", V(X1 + .34f, 0, 6.15f), 90, g, .84f, -1, 'b'), "A3AE96"); Put("hanging_picture_frame_03", V(X2 - .052f, 1.62f, 7.55f), -90, g, 1, -1, 'n', V(0, 0, 3)); Put("fancy_picture_frame_02", V(6.04f, 1.92f, 5.15f), 90, g, .7f);
            Put("garden_gloves_01", V(7.12f, .45f, 7.6f), 70, g, .9f); var hat = Ball("wool hat", "wool_blue", g, V(7.15f, .49f, 7.95f), .1f); hat.transform.localScale = V(.2f, .13f, .2f); Bx("scarf", "wool_red", g, V(7.16f, .43f, 8.1f), V(.2f, .03f, .5f), 8);
            // the kitchen: what was left after breakfast, and what is always out
            var tab = GameObject.Find("Kitchen").transform.Find("painted_wooden_table"); float ty = TopOf(tab.gameObject); var k = new Geo();
            Plate(k, V(2.2f, ty, 5.6f)); Cutlery(k, V(2.2f, ty, 5.6f), 0); Napkin(k, V(1.99f, ty, 5.6f), 4);             // her place, laid and not used
            Plate(k, V(3.22f, ty, 5.42f)); Cutlery(k, V(3.22f, ty, 5.42f), 92); Glass(k, V(3.1f, ty, 5.62f)); Paper(k, V(3.0f, ty, 5.65f), 74); Napkin(k, V(3.3f, ty, 5.15f), 30, "linen_stained");
            Glass(k, V(2.42f, ty, 5.1f)); k.Build("table things", g, false); Put("croissant", V(3.24f, ty + .02f, 5.44f), 30, g, .8f); Put("croissant", V(2.5f, ty, 5.32f), -40, g, .9f); Put("carrot_cake", V(2.62f, ty, 5.15f), 0, g, .85f);
            var sink = new Geo(); for (int i = 0; i < 4; i++) Plate(sink, V(1.52f, .905f + i * .022f, D - .36f), .1f); sink.Log("china_white", "china_white", V(1.75f, .905f, D - .5f), V(1.75f, 1.0f, D - .5f), .045f, 12, 0); Bottles(sink, V(.82f, .905f, D - .2f), 2, 7); sink.Build("dishes", g, false);
            Put("bananas", V(1.9f, .905f, D - .3f), 160, g, .55f); Put("lemon", V(3.36f, .905f, D - .5f), 0, g); Put("yellow_onion", V(3.45f, .905f, D - .44f), 40, g); Put("yellow_onion", V(3.4f, .905f, D - .36f), 120, g);
            Put("long_life_food", V(3.3f, 1.633f, D - .22f), 180, g, .8f, 0); Put("russian_food_cans_01", V(3.68f, 1.633f, D - .2f), 0, g, 1, 1);
            var fl = new GameObject("flies over the apples").AddComponent<Flies>(); fl.transform.SetParent(g, false); fl.transform.localPosition = V(2.95f, ty + .06f, 5.3f); fl.material = MaterialBuilder.Find("fly_body");
            // the living room
            var lv = new Geo(); Paper(lv, V(3.32f, .42f, 3.55f), 110); lv.Build("paper on the sofa", g, false); for (int i = 0; i < 3; i++) Put("book_encyclopedia_set_01", V(1.34f, .001f + i * .045f, 1.86f), 20 + i * 14, g, 1, 6 + i, 'n', V(0, 0, 90)); Put("wooden_candlestick", V(4.6f, Levels(GameObject.Find("Living room").transform.Find("wooden_bookshelf_worn").gameObject, C).Last(), 2.82f), 0, g);
            // the bathroom: shelves with what everyone uses, a basket for washing
            var bg = GameObject.Find("Bathroom").transform; Put("shelf_wall", V(2.4f, 1.62f, 2.5f - .11f), 180, bg, .8f); var bs = new Geo(); Bottles(bs, V(2.14f, 1.62f, 2.42f), 5, 3); bs.Log("linen_white", "linen_white", V(2.62f, 1.62f, 2.4f), V(2.62f, 1.72f, 2.4f), .055f, 12, 0); bs.Build("bottles", bg, false); Toothbrushes(bg, V(1.32f, 1.187f, .12f)); var soap = new Geo(); soap.Box("soap", V(1.6f, 1.2f, .12f), V(.08f, .025f, .05f)); soap.Build("soap", bg, false); Hamper(bg, V(.42f, .012f, 2.2f));
            // the storage room has the boxes that were upstairs
            var st = GameObject.Find("Storage").transform; foreach (var (x, z, y, r) in new[] { (8.72f, .3f, 0f, 6f), (8.7f, .32f, .34f, 18f), (10.95f, 1.45f, 0f, 90f) }) Sit("cardboard_box_01", V(x, y, z), r, st, 1, -1, y > 0 ? 'n' : 'b');
            // dust and webs: nobody has been up a ladder in this house for a long time
            foreach (var (at, yaw, roll) in new[] { (V(.2f, H - .2f, .2f), 45f, 0f), (V(W - .2f, H - .2f, D - .2f), -135f, 90f), (V(X1 - .14f, H - .14f, D - .16f), -45f, 0f), (V(X2 + .16f, H - .16f, .16f), 135f, 90f), (V(W - .17f, H - .16f, 4.3f), -135f, 180f), (V(.2f, Up + 1.0f, D - .75f), 45f, 0f), (V(W - .18f, Up + 1.0f, D - .75f), -45f, 90f), (V(X2 - .12f, H - .12f, .14f), -135f, 0f), (V(X1 + .15f, Flat - .15f, .2f), 45f, 90f) }) Cobweb(g, at, yaw, roll);
            foreach (var (at, w, h) in new[] { (V(9.7f, 0, 7.9f), .9f, .6f), (V(11.0f, Up, 1.25f), .9f, .7f), (V(8.9f, 0, .45f), .8f, .5f), (V(.55f, 0, 7.9f), .7f, .5f), (V(2.0f, Up, 4.15f), .6f, .5f) }) Decal("dust", at + V(0, .2f, 0), Vector3.down, w, h, Geo.R(0, 360), .55f, g, .5f);
            var bench = GameObject.Find("Hall").transform.Find("painted_wooden_bench").gameObject; foreach (var n in new[] { "garden_gloves_01", "wool hat", "scarf" }) RestOn(g.Find(n).gameObject, bench);
            var sofa = GameObject.Find("Living room").transform.Find("sofa_02").gameObject; RestOn(g.Find("paper on the sofa").gameObject, sofa);
        }
    }
}
