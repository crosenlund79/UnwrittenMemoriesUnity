using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnwrittenMemories.EditorTools.Stage;
using Object = UnityEngine.Object;

namespace UnwrittenMemories.EditorTools
{
    /// Where things are, for people who walk by memory: rooms, doorways, the family's paths, and the pieces the evening moves.
    public static partial class CabinBuilder
    {
        static readonly List<House.Node> nodes = new(); static readonly List<House.Edge> edges = new();
        static void N(string name, float x, float z, float y = 0, SurfaceKind floor = SurfaceKind.Wood) => nodes.Add(new House.Node { name = name, at = C.TransformPoint(V(x, y, z)), floor = floor });
        static void Snow(string name, float x, float z) => N(name, x, z, Ground(x, z), SurfaceKind.Snow);
        static void E(string a, string b, string door = null) => edges.Add(new House.Edge { a = nodes.FindIndex(n => n.name == a), b = nodes.FindIndex(n => n.name == b), door = door == null ? null : doors[door] });
        static void Chain(params string[] n) { for (int i = 0; i < n.Length - 1; i++) E(n[i], n[i + 1]); }

        static void Family()
        {
            nodes.Clear(); edges.Clear(); var root = new GameObject("Property"); var pr = root.AddComponent<Property>(); var h = root.AddComponent<House>(); root.AddComponent<HouseTime>(); var ev = root.AddComponent<Evening>();
            // ground floor
            N("living_in", 4.35f, 1.0f); N("window", 3.5f, 1.05f); N("liv_a", 4.1f, 2.4f); N("liv_b", 4.1f, 4.2f); N("liv_c", 2.5f, 4.15f); N("fire", 1.4f, 4.1f); N("armchair", 1.45f, 2.5f, 0, SurfaceKind.Rug); N("table_d", 4.2f, 5.35f); N("table_e", 2.2f, 4.5f); N("table_e2", 1.55f, 4.75f); N("k_b", 1.2f, 6.2f); N("k_mid", 2.6f, 6.9f); N("k_in", 4.4f, 7.2f); N("sink", 1.2f, 7.35f); N("stove", 2.5f, 7.35f); N("microwave", 3.8f, 7.35f);
            N("hall_l", 5.6f, 1.0f); N("hall_front", 6.25f, .65f, 0, SurfaceKind.Rug); N("hall_switch", 6.9f, 1.5f); N("hall", 6.7f, 3.2f); N("hall_c", 6.7f, 4.6f); N("hall_d", 6.7f, 6.4f); N("hall_k", 5.8f, 7.2f); N("storage", 8.3f, .95f); N("bath", 8.3f, 3.1f, 0, SurfaceKind.Tile); N("guest_in", 8.2f, 6.4f); N("guest_bed", 9.3f, 6.0f);
            N("stair0", 5.5f, 1.75f); N("stair1", 5.5f, 5.75f, Up); N("landing", 5.9f, 6.3f, Up); N("landing2", 6.7f, 5.6f, Up); N("landing3", 6.7f, 4.0f, Up); N("emily_in", 4.3f, 6.05f, Up); N("emily_desk", 1.35f, 5.2f, Up); N("emily_desk2", 2.0f, 5.0f, Up); N("emily_bed", 1.5f, 6.75f, Up); N("emily_bed2", 2.1f, 6.2f, Up); N("bedroom_in", 8.3f, 4.0f, Up); N("parents_bed", 9.2f, 4.55f, Up); N("landing4", 6.7f, 1.7f, Up); N("nook", 6.2f, 1.1f, Up);
            N("porch", 6.2f, -1.1f, -.01f); Snow("steps", 6.2f, -2.9f); Snow("yard", 9.6f, -2.4f); Snow("corner", 12.7f, -1.4f); Snow("side", 12.9f, 2.2f); N("shed_in", 14.9f, 2.2f, GY); N("bench", 17.1f, 2.1f, GY); Snow("chop", 12.7f, 5.4f);
            Chain("living_in", "liv_a", "liv_b", "liv_c", "fire"); Chain("living_in", "window"); Chain("fire", "armchair"); Chain("liv_c", "table_e", "table_e2", "k_b", "sink", "stove", "microwave", "k_in"); Chain("k_b", "k_mid", "stove"); Chain("k_mid", "sink"); Chain("k_mid", "microwave"); Chain("k_mid", "k_in"); Chain("liv_b", "table_d", "k_in"); Chain("table_e2", "fire");
            E("living_in", "hall_l", "living"); E("k_in", "hall_k", "kitchen"); Chain("hall_l", "hall_front", "hall_switch", "hall", "hall_c", "hall_d", "hall_k"); Chain("hall_l", "stair0", "stair1", "landing", "landing2", "landing3"); Chain("hall_l", "hall_switch"); E("hall_switch", "storage", "storage"); E("hall", "bath", "bath"); E("hall_d", "guest_in", "guest"); Chain("guest_in", "guest_bed");
            E("landing", "emily_in", "emily"); Chain("emily_in", "emily_desk2", "emily_desk"); Chain("emily_in", "emily_bed2", "emily_bed"); Chain("emily_bed2", "emily_desk2"); E("landing3", "bedroom_in", "bedroom"); Chain("bedroom_in", "parents_bed"); Chain("landing3", "landing4", "nook"); E("hall_front", "porch", "front"); Chain("porch", "steps", "yard", "corner", "side", "chop"); E("side", "shed_in", "shed"); Chain("shed_in", "bench"); h.nodes = nodes.ToArray(); h.edges = edges.ToArray();
            House.Room R(string n, params (float x0, float x1, float y0, float y1, float z0, float z1)[] b) => new() { name = n, boxes = b.Select(q => { var r = new Bounds(); r.SetMinMax(C.TransformPoint(V(q.x0, q.y0, q.z0)), C.TransformPoint(V(q.x1, q.y1, q.z1))); return r; }).ToArray() };
            h.rooms = new[] { R("living", (0, X1, -.3f, 2.7f, 0, D)), R("landing", (X1, X2, 2.7f, 6.8f, 0, D)), R("hall", (X1, X2, -.3f, 2.7f, 0, D)), R("storage", (X2, W, -.3f, 2.7f, 0, 1.7f)), R("bath", (X2, W, -.3f, 2.7f, 1.7f, 4.2f)), R("guest", (X2, W, -.3f, 2.7f, 4.2f, D)), R("emily", (0, X1, 2.7f, 6, 3.7f, D)), R("bedroom", (X2, W, 2.7f, 6, 0, D)), R("shed", (GX0, GX1, -.6f, 4, GZ0, GZm)), R("garage", (GX0, GX1, -.6f, 4, GZm, GZ1)) };
            House.Way Wy(string a, string b, string d = null) => new() { a = a, b = b, door = d == null ? null : doors[d] }; h.ways = new[] { new House.Way { a = "living", b = "hall", door = doors["living"] }, Wy("living", "hall", "kitchen"), Wy("hall", "landing"), Wy("hall", "storage", "storage"), Wy("hall", "bath", "bath"), Wy("hall", "guest", "guest"), Wy("landing", "emily", "emily"), Wy("landing", "bedroom", "bedroom"), Wy("hall", House.Outside, "front"), Wy("shed", House.Outside, "shed"), Wy("shed", "garage", "garage") };

            Presence P(string n, float mouth, string step, float speed, float stride, float weight) { var g = new GameObject(n); g.transform.SetParent(root.transform); var p = g.AddComponent<Presence>(); p.mouth = Point("mouth", V(0, mouth, 0), g.transform); p.step = step; p.speed = speed; p.stride = stride; p.weight = weight; p.prints = true; return p; }
            ev.daniel = P("Daniel", 1.62f, "step_man", 1.1f, .70f, 1); ev.emily = P("Emily", 1.05f, "step_child", 1.15f, .46f, .8f); ev.microwave = microwave; ev.wake = points["wake"]; ev.resume = Point("resume", C.TransformPoint(V(6.7f, .02f, 5.2f)), root.transform, 200); ev.microwaveStand = Point("at the microwave", C.TransformPoint(V(3.75f, 0, 7.4f)), root.transform);
            ev.plate = plate; ev.plateTable = points["plate table"]; ev.plateCounter = points["plate counter"]; ev.mug = mug; ev.mugTable = points["mug table"]; ev.mugCounter = points["mug counter"]; ev.chairDaniel = chairDaniel; ev.chairEmily = chairEmily; ev.drawing = drawing; ev.hall = lamps["hall"]; ev.hallSwitch = hallSwitch; ev.porchSwitch = porchSwitch; ev.living = lamps["living"]; ev.porch = lamps["porch"]; ev.stove = lamps["stove"];
            var fp = new GameObject("Footprints").AddComponent<Footprints>(); fp.transform.SetParent(root.transform); fp.material = MaterialBuilder.Find("print_boot"); var fo = new GameObject("Forest return").AddComponent<Forest>(); fo.transform.SetParent(root.transform); fo.home = Point("home", C.TransformPoint(V(8.5f, 0, 3.5f)), fo.transform); fo.thick = thick; ev.forest = fo; fo.night = GameObject.Find("Volume Night").GetComponent<UnityEngine.Rendering.Volume>(); fo.tendril = MaterialBuilder.Find("tendril"); fo.trees = Object.FindFirstObjectByType<ScatterField>(); fo.ground = Object.FindFirstObjectByType<Terrain>(); fo.snow = Object.FindFirstObjectByType<SnowAir>(); fo.water = GameObject.Find("open water").transform;
            fo.world = new[] { "Nature", "Cabin", "Sound", "Acoustics", "Property" }.Select(n => GameObject.Find(n).transform).ToArray(); Glade(Object.FindFirstObjectByType<WrongMirror>(), fo.trees, root.transform);
            Haunting(root.transform);
            // the first wrong thing a light switch does
            var an = new GameObject("Switch anomaly: the chair").AddComponent<SwitchAnomaly>(); an.transform.SetParent(root.transform); an.id = "anomaly chair"; an.trigger = livingSwitch; an.from = 7; an.line = "c_chair_1"; an.lineAfter = 2.2f; an.changes = new[] { new SwitchAnomaly.Change { thing = chairClaire, becomes = Point("chair, turned", C.TransformPoint(V(2.35f, 0, .92f)), an.transform, 93) } };

            var pc = Player(points["wake"].position, points["wake"].eulerAngles.y); pr.player = pc; pr.evening = ev; pr.menu = Cam("Menu camera", root.transform, 42, .1f); pr.menu.transform.position = C.TransformPoint(V(-3.4f, .62f, -8.4f)); pr.menu.transform.rotation = Quaternion.LookRotation(C.TransformPoint(V(1.5f, 2.35f, 0)) - pr.menu.transform.position);
            pr.menuTo = Point("menu glide", C.TransformPoint(V(3.2f, 1.62f, -1.35f)), root.transform); pr.menuTo.rotation = Quaternion.LookRotation(C.TransformPoint(V(2.9f, 1.25f, 4)) - pr.menuTo.position); pc.gameObject.SetActive(false);
            // the open water is the one edge that is simply an edge
            var edge = Group("edge", root.transform);
            for (int x = -130; x < 140; x += 6) Wallblock(new Vector3(x, 2, -38 + 5 * Mathf.Sin(x * .05f)), new Vector3(6.4f, 8, .5f), edge); fo.shore = edge.Cast<Transform>().Select(t => t.gameObject).ToArray();
        }
        /// What happens in the house that nobody in it does: where things can knock, where the shadows go, the windows something rises under, the dog that is not in the garage.
        static void Haunting(Transform root)
        {
            var h = new GameObject("Haunt").AddComponent<Haunt>(); h.transform.SetParent(root, false); var t = h.transform;
            h.knockable = new[] { "front", "living", "kitchen", "storage", "bath", "guest", "emily", "bedroom" }.Select(k => doors[k]).ToArray(); h.garageDoor = doors["garage"]; h.garageDog = Point("the dog", C.TransformPoint(V(16.4f, GY + .45f, 8.7f)), t);
            h.snowman = Object.FindFirstObjectByType<Snowman>(); h.tendril = MaterialBuilder.Find("tendril");
            // the windows upstairs: a marker in the glass looking out, and the shape below it
            var win = new List<Transform>(); var shades = new List<Renderer>();
            foreach (var (at, yaw) in new[] { (V(.2f, 4.17f, LoftLeft.at), -90f), (V(W - .2f, 4.17f, LoftRight.at), 90f), (V(NookWin, 4.17f, .1f), 180f) })
            { var w = Point("window, looking out", C.TransformPoint(at), t, yaw); var c = Card("the shape outside", "shade_rise", w, V(0, -2.3f, .42f), 180, 1, 1); c.SetActive(false); win.Add(w); shades.Add(c.GetComponent<Renderer>()); }
            h.windows = win.ToArray(); h.shades = shades.ToArray();
            // where the shadows cross: along a floor, then into a wall (forward points into it)
            Haunt.Route R(bool rises, (float x, float y, float z) wall, float wallYaw, params (float x, float y, float z)[] path) { var r = Group("shadow route", t); return new Haunt.Route { path = path.Select(p => Point("over", C.TransformPoint(V(p.x, p.y, p.z)), r)).ToArray(), wall = Point("into", C.TransformPoint(V(wall.x, wall.y, wall.z)), r, wallYaw), rises = rises }; }
            h.routes = new[]
            {
                R(true, (.14f, 0, 3.1f), -90, (3.6f, 0, 1.3f), (2.6f, 0, 2.2f), (1.2f, 0, 3.0f)), R(false, (X1 - .06f, 0, 6.0f), 90, (1.5f, 0, 6.7f), (3.2f, 0, 6.5f), (4.3f, 0, 6.1f)),
                R(true, (X2 - .06f, 0, 5.6f), 90, (6.7f, 0, 1.5f), (6.7f, 0, 3.6f), (6.9f, 0, 5.0f)), R(true, (9.6f, 0, D - .15f), 0, (8.2f, 0, 5.0f), (9.0f, 0, 6.3f), (9.5f, 0, 7.6f)),
                R(false, (X2 - .06f, Up, 6.6f), 90, (6.7f, Up, 3.0f), (6.7f, Up, 4.6f), (6.9f, Up, 6.0f)), R(true, (2.2f, Up, 3.76f), 180, (3.8f, Up, 6.5f), (2.9f, Up, 5.2f), (2.3f, Up, 4.1f)),
                R(true, (W - .15f, Up, 3.1f), 90, (8.2f, Up, 3.6f), (9.4f, Up, 3.4f), (10.8f, Up, 3.2f))
            };
        }
        /// Finds the mirror its piece of forest: a spot with room in front of the pane, trunks standing at several distances behind that, and nothing of the house in sight.
        static void Glade(WrongMirror m, ScatterField f, Transform root)
        {
            var trunks = f.data.layers.Where(l => l.prefab.name.StartsWith("Fir") && !l.prefab.name.StartsWith("FirTiny")).SelectMany(l => l.items).Select(i => new Vector2(i.position.x, i.position.z)).ToArray(); Vector3 best = default; float yaw = 0, top = -1e9f;
            for (int i = 0; i < 2600; i++)
            {
                float an = Geo.R(0, 6.283f), r = Geo.R(52, 96), x = Mathf.Cos(an) * r, z = Mathf.Sin(an) * r, y = Geo.R(0, 360); if (z < 8 || NatureBuilder.Shore(x, z) < 20) continue; var p = new Vector2(x, z); var d = new Vector2(Mathf.Sin(y * Mathf.Deg2Rad), Mathf.Cos(y * Mathf.Deg2Rad)); if (Vector2.Dot(d, -p.normalized) > -.1f) continue; float s = 0; bool bad = false;
                foreach (var t in trunks) { var q = t - p; float a = Vector2.Dot(q, d), side = Mathf.Abs(q.x * d.y - q.y * d.x); if (q.sqrMagnitude < 2.4f || a > 0 && a < 4.6f && side < 1.7f + a * .12f) { bad = true; break; } if (a > 4.6f && a < 24 && side < a * .42f) s += a < 9 ? 2.2f : a < 15 ? 1.2f : .5f; } if (bad) continue; float rise = NatureBuilder.Height(x + d.x * 9, z + d.y * 9) - NatureBuilder.Height(x, z); s = -Mathf.Abs(s - 9) - Mathf.Abs(rise - .3f); if (s > top) { top = s; best = new Vector3(x, NatureBuilder.Height(x, z) + 1.42f, z); yaw = y; }
            }
            var g = Point("what the mirror sees", best, root, yaw + 180); m.place = g; Debug.Log($"[UM] mirror looks from {best} towards {yaw:0}, score {top:0.0}");
        }
    }
}
