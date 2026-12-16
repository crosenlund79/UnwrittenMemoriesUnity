using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;

namespace UnwrittenMemories.EditorTools
{
    /// U001 experiments 1-5. Each scene stands alone: its own room, light, sound and encounter.
    public static partial class ExperimentBuilder
    {
        static readonly (float, string)[] Tiled = { (1.62f, "wall_tile"), (9, "wall_ward") }, Ward_ = { (1.28f, "wall_dado"), (9, "wall_ward") };
        /// The room's own door leads back into the Hall, arriving at this experiment's door.
        static Door Exit(Transform r, Vector3 at, Vector3 into, string number) { var d = Ward.DoorSet(r, at, into, number); d.memoryId = number; d.travels = true; d.destination = EnvironmentId.Hall; d.entry = "from " + number; d.gameObject.name = "Door to the hall"; return d; }

        // =========================================================================== 01 The Sink
        [MenuItem("Unwritten Memories/Build/Experiments/01 The Sink")]
        public static void Sink()
        {
            Begin("E01_Sink"); var r = Group("Bathroom"); const float H = 2.7f;
            var w = Lab.Wear(H, 7, .55f); Lab.Room(r, -1.7f, 0, 1.7f, 3.6f, H, Tiled, "floor_bath", "ceiling_ward", w, SurfaceKind.Tile, south: new[] { new O(1.7f, Ward.DoorW, 0, Ward.DoorH) }, acoustic: "Ceramic");
            Exit(r, V(0, 0, 0), Vector3.forward, "4718");
            // the sink on the far wall, its mirror, and the cubicle beside it
            var sink = Put("sink_wall", V(.35f, 0, 3.6f - .215f), 180, r, 1, -1, 'm'); Paint(Put("mirror_cabinet", V(.35f, 1.26f, 3.6f - .01f), 180, r), "mirror_old", "mirror_claire");
            Put("toiletries", V(.35f, 1.207f, 3.6f - .065f), 180, r); Put("toilet", V(-1.3f, 0, 3.25f), 90, r, 1, -1, 'b'); Put("rail_towel", V(1.69f, 1.15f, 2.6f), -90, r); Paint(Put("towel_hung", V(1.62f, 1.15f, 2.6f), -90, r, .9f), "", "linen_stained"); Put("bleach_bottle", V(1.5f, 0, 3.4f), 200, r); Put("plaster_rubble", V(-1.4f, 0, .5f), 20, r, .5f); Put("wooden_bucket_02", V(1.4f, 0, .4f), 0, r, .5f, 0); Put("dustpan", V(-.8f, .02f, 1.4f), 40, r);
            var p = new Geo(); Ward.Pipe(p, "pipe_old", .022f, V(.2f, 0, 3.56f), V(.2f, .62f, 3.56f)); Ward.Pipe(p, "pipe_old", .022f, V(.5f, 0, 3.56f), V(.5f, .62f, 3.56f)); Ward.Pipe(p, "pipe_old", .03f, V(-1.66f, 2.4f, .1f), V(-1.66f, 2.4f, 3.55f), V(1.66f, 2.4f, 3.55f)); p.Build("pipes", r);
            Lab.Mirror(r, V(.35f, 1.6f, 3.6f - .12f), Vector3.back, new Vector2(.5f, .7f));
            Decal("mould", V(-1.7f, 2.2f, 3.0f), Vector3.left, 1.6f, 1.2f, 0, .9f, r); Decal("streaks", V(.35f, 1.0f, 3.6f), Vector3.forward, 1, 1.6f, 0, .8f, r); Decal("floor_stain", V(.3f, 0, 2.9f), Vector3.down, 1.4f, 1.2f, 30, .9f, r); Decal("ceiling_leak", V(.6f, H, 2.6f), Vector3.up, 1.8f, 1.6f, 0, .9f, r); Decal("water_stain", V(1.7f, 1.4f, 1.2f), Vector3.right, 1.2f, 1.6f, 0, .6f, r); Decal("dust", V(0, 0, 1.4f), Vector3.down, 2.6f, 2, 0, .6f, r);
            // light: one failing globe, one bare bulb over the mirror
            Put("lamp_globe", V(0, H, 1.7f), 0, r, .8f); var l = Point("globe", V(0, H - .42f, 1.7f), 240, 3100, 6, r, .1f, true, .8f); var lamp = l.gameObject.AddComponent<Lamp>(); lamp.lights = new[] { l }; lamp.character = Lamp.Character.Tired; lamp.seed = 4;
            Put("pull_chain_light_socket", V(.35f, 2.15f, 3.55f), 0, r); Point("mirror bulb", V(.35f, 2.02f, 3.42f), 160, 2800, 4, r, .04f, true, .5f); Reflection("bath", V(0, H / 2, 1.8f), V(3.4f, H, 3.6f), r);
            // the drain: found on the basin itself
            Physics.SyncTransforms(); var top = sink.transform.TransformPoint(V(0, 1.2f, .02f)); var drainAt = Physics.Raycast(top, Vector3.down, out var hit, 1.2f) ? hit.point : sink.transform.TransformPoint(V(0, .78f, .02f));
            var drain = Point("drain", r.InverseTransformPoint(drainAt), r); drain.up = hit.normal.sqrMagnitude > .5f ? hit.normal : Vector3.up;
            var sw = new GameObject("spiders").AddComponent<SpiderSwarm>(); sw.transform.SetParent(r, false); sw.drain = drain; sw.chitin = MaterialBuilder.Find("spider_chitin"); sw.count = 26;
            var ev = r.gameObject.AddComponent<SinkEncounter>(); ev.mirror = Point("mirror centre", V(.35f, 1.6f, 3.55f), r); ev.drain = drain; ev.swarm = sw; ev.lamp = lamp;
            var s = Group("Sound", r); Zone("bath", V(0, 1.4f, 1.8f), V(3.4f, 2.8f, 3.6f), 1, s, ("bath_air", .9f), ("hall_deep", .5f)); Now("drip", 4, 11, .8f, 0, s, drainAt + V(0, .05f, 0)); Now("pipes", 30, 70, .7f, 0, s, V(-1.6f, 2.4f, 2), V(1.6f, 2.4f, 3.5f)); Now("whispers", 60, 120, .5f, 3, s, V(0, 1.4f, -2));
            var env = Lab.Player(EnvironmentId.Sink, V(-.2f, .02f, .6f), 8); Ward.Apply(Ward.Air("Bathroom air", 24, -1.4f, 3, .3f, new Color(.78f, .84f, .86f))); Lab.End(r, V(0, 1.5f, 1.8f), V(4, 3.4f, 4.2f), .4f);
        }

        // =========================================================================== 02 The Carnival
        [MenuItem("Unwritten Memories/Build/Experiments/02 The Carnival")]
        public static void Carnival()
        {
            Begin("E02_Carnival"); var r = Group("Day room"); const float H = 3.0f, X = 3.2f, D = 7.5f;
            var w = Lab.Wear(H, 12, .45f); Lab.Room(r, -X, -3.5f, X, D - 3.5f, H, Ward_, "floor_lino", "ceiling_ward", w, SurfaceKind.Lino, north: new[] { new O(X + .2f, 1.44f, .86f, 2.56f) }, south: new[] { new O(X, Ward.DoorW, 0, Ward.DoorH) });
            Put("window_ward", V(-.2f, .9f, 4.1f), 180, r); Exit(r, V(0, 0, -3.5f), Vector3.forward, "4712");
            // the day room: chairs facing nothing, a table, a television
            var g = Group("Room", r); Tint(Put("painted_wooden_chair_01", V(-1.6f, 0, 1.6f), 20, g, 1, -1, 'b'), "8A8874"); Tint(Put("painted_wooden_chair_01", V(1.2f, 0, 2.2f), -30, g, 1, -1, 'b'), "6E5C48"); Put("SchoolChair_01", V(-2.4f, 0, -1.2f), 70, g, 1, -1, 'b'); Put("wooden_table_02", V(-1.8f, 0, -.4f), 8, g, 1, -1, 'b'); Put("Television_01", V(2.7f, 0, -2.5f), -120, g, 1, -1, 'b'); Put("radiator", V(1.6f, 0, 3.87f), 180, g, 1, -1, 'b'); Put("bench_ward", V(-2.9f, 0, 1.8f), 90, g, 1, -1, 'b'); Put("page", V(-1.7f, .8f, -.3f), 30, g); Put("teddy", V(-2.9f, .46f, 1.6f), 70, g); Put("plaster_rubble", V(2.5f, 0, 3.5f), 0, g, .5f);
            Decal("water_stain", V(-X, 2.2f, .5f), Vector3.left, 1.6f, 1.4f, 0, .6f, g); Decal("dust", V(0, 0, 1), Vector3.down, 4, 3, 0, .5f, g); Decal("drag_marks", V(.4f, 0, -1), Vector3.down, .8f, 3, 12, .4f, g); Decal("mould", V(2.6f, 2.6f, 4), Vector3.forward, 1.6f, 1, 0, .8f, g);
            Ward.Batten(g, V(0, H, 0), true, 0, Lamp.Character.Steady, 0); Ward.Batten(g, V(0, H - .02f, -2.4f), true, 260, Lamp.Character.Tired, 9, 4300, 0, 6); Reflection("room", V(0, H / 2, .25f), V(6.4f, H, 7.5f), g);
            // outside: a wet lot, a carnival's lights at the trees, then a balloon
            var o = Group("Outside", r); var ground = Lab.Prim(PrimitiveType.Plane, "lot", o, V(0, -.6f, 30), V(10, 1, 6), "terrain"); Ward.View(o, V(0, 6, 60), Vector3.back, 160, 40, "view_forest");
            var ev = r.gameObject.AddComponent<CarnivalEncounter>(); var lights = new System.Collections.Generic.List<Light>(); var bulbs = new System.Collections.Generic.List<Renderer>();
            for (int i = 0; i < 3; i++) { var at = V(-7 + i * 7, 4 + i % 2 * 1.5f, 24 + i * 3); var l = Point("carnival " + i, at, 90000, 6500, 60, o, 2.5f, false, 3); lights.Add(l); }
            for (int i = 0; i < 26; i++) { float t = i / 25f; var at = V(-14 + 28 * t, 5.2f + Mathf.Sin(t * Mathf.PI * 3) * .7f, 26 + Mathf.Sin(t * 5) * 2); var b = Ward.Glow(o, at, V(.18f, .18f, .18f), "carnival_bulb", PrimitiveType.Sphere); bulbs.Add(b); }
            var bal = Group("balloon", o); bal.localPosition = V(.4f, 1.1f, 7.3f); var bb = Lab.Prim(PrimitiveType.Sphere, "balloon", bal, V(0, .9f, 0), V(.29f, .34f, .29f), "balloon_red"); var str = new Geo(); str.Log("iron_dark", null, V(0, 0, 0), V(.02f, .72f, 0), .0025f, 5, .001f); str.Build("string", bal, false);
            var bl = Spot("balloon back", V(.4f, 2.6f, 9.6f), V(.4f, 2, 7.3f), 1800, 2200, 6, 30, o, .1f, false, 2); bl.color = new Color(1, .15f, .1f); bl.useColorTemperature = false;
            ev.lights = lights.ToArray(); ev.bulbs = bulbs.ToArray(); ev.window = Point("window", V(-.2f, 1.5f, 3.95f), r); ev.window.forward = Vector3.forward; ev.balloon = bal; ev.balloonLight = bl; ev.roomBack = -3.0f;
            var m = Lab.Figure("male", V(0, -1.75f, -1), 0, r, "mannequin_old", 1, 5, 2); var nose = Lab.Prim(PrimitiveType.Sphere, "clown nose", m[Mannequin.J.Head], V(0, .09f, .105f), V(.045f, .045f, .045f), "clown_nose"); ev.figure = m;
            var s = Group("Sound", r); Zone("room", V(0, 1.5f, .25f), V(6.4f, 3, 7.5f), 1, s, ("room_air", .8f), ("window_wind", .55f)); Now("building", 40, 90, .6f, 3, s, V(-4, 2.6f, 0), V(4, 2.6f, -3)); Now("metal_settle", 30, 60, .6f, 0, s, V(1.6f, .4f, 3.8f));
            Lab.Player(EnvironmentId.Carnival, V(-.3f, .02f, -2.7f), 0); Ward.Apply(Ward.Air("Day room air", 30, -1.6f, 3.4f, .4f, new Color(.78f, .84f, .9f))); Lab.End(r, V(0, 1.5f, .25f), V(7, 3.4f, 8.2f), .5f);
        }

        // =========================================================================== 03 The Burn Ward
        [MenuItem("Unwritten Memories/Build/Experiments/03 The Burn Ward")]
        public static void BurnWard()
        {
            Begin("E03_BurnWard"); var r = Group("Burn ward"); const float H = 3.1f, X = 3.4f, D = 9f;
            var w = Lab.Wear(H, 31, .5f); Lab.Room(r, -X, 0, X, D, H, Ward_, "floor_lino", "ceiling_ward", w, SurfaceKind.Lino, south: new[] { new O(X, Ward.DoorW, 0, Ward.DoorH) }, north: new[] { new O(X - 1.9f, 1.3f, .95f, 2.6f), new O(X + 1.9f, 1.3f, .95f, 2.6f) });
            Exit(r, V(0, 0, 0), Vector3.forward, "5224"); foreach (float x in new[] { -1.9f, 1.9f }) Put("window_ward", V(x, .95f, D + .1f), 180, r); Ward.View(r, V(0, 2, D + 6), Vector3.back, 24, 12, "view_forest");
            var g = Group("Ward", r); string[] curtains = { "curtain_ward", "curtain_ward_b" };
            // three stripped beds, and hers by the window
            for (int i = 0; i < 3; i++) { float z = 1.9f + i * 2.4f; Put("old_bed_frame", V(-2.4f, 0, z), 90, g, 1, -1, 'b'); Put(i == 1 ? "mattress_bare" : "mattress", V(-2.4f, .42f, z), 90, g); if (i == 0) Put("sheet_crumpled", V(-2.2f, .6f, z), 80, g, .6f); Put("locker_bedside", V(-3.2f, 0, z + 1.1f), 90, g, 1, -1, 'b'); }
            Put("old_bed_frame", V(2.2f, 0, 6.6f), -90, g, 1, -1, 'b'); var mat = Put("mattress_bare", V(2.2f, .42f, 6.6f), -90, g); Put("iv_stand", V(1.4f, 0, 7.6f), 0, g, 1, -1, 'b'); Put("oxygen_cylinder", V(3.1f, 0, 5.4f), 0, g, 1, -1, 'b'); Put("rail_curtain", V(2.2f, 2.15f, 5.4f), 0, g, .98f); Put("curtain_ward_b", V(1.0f, .17f, 5.4f), 2, g); Put("trolley", V(.6f, 0, 3.4f), 70, g, 1, -1, 'b'); Put("instruments", V(.6f, .86f, 3.4f), 60, g); Put("bedpan", V(1.4f, 0, 6.3f), 0, g); Put("wheelchair_01", V(2.4f, 0, 1.4f), 200, g, 1, -1, 'b'); Put("extinguisher", V(3.3f, 0, .5f), -90, g, 1, -1, 'b');
            Decal("soot", V(X, 2.2f, 6.6f), Vector3.right, 2.6f, 2, 0, .9f, g); Decal("soot", V(2.2f, H, 6.6f), Vector3.up, 2.6f, 2.4f, 0, .8f, g); Decal("floor_stain", V(2, 0, 6.6f), Vector3.down, 2.6f, 2.4f, 0, .8f, g); Decal("ceiling_leak", V(-2, H, 4), Vector3.up, 2.4f, 2, 0, .9f, g); Decal("mould", V(-X, 2.6f, 7), Vector3.left, 2, 1, 0, .8f, g); Decal("drag_marks", V(1, 0, 4.5f), Vector3.down, 1, 3, -20, .4f, g); Decal("dust", V(0, 0, 4.5f), Vector3.down, 5, 7, 0, .5f, g);
            // the blanket over somebody who is never seen
            var bodyRoot = Group("under the blanket", g); bodyRoot.localPosition = V(2.2f, .55f, 6.6f); bodyRoot.localRotation = Quaternion.Euler(0, -90, 0); var parts = new System.Collections.Generic.List<Transform>(); var bones = new System.Collections.Generic.List<ClothSheet.Bone>();
            (string n, Vector3 a, Vector3 b, float rad)[] B = { ("head", V(0, .1f, .78f), V(0, .1f, .78f), .12f), ("chest", V(0, .1f, .45f), V(0, .1f, .1f), .17f), ("hips", V(0, .08f, -.05f), V(0, .08f, -.25f), .15f), ("arm L", V(-.24f, .07f, .42f), V(-.3f, .2f, .05f), .06f), ("arm R", V(.24f, .07f, .42f), V(.32f, .14f, .0f), .06f), ("leg L", V(-.1f, .07f, -.35f), V(-.13f, .14f, -.85f), .08f), ("leg R", V(.1f, .07f, -.35f), V(.16f, .1f, -.85f), .08f) };
            foreach (var x in B) { var a = Point(x.n, x.a, bodyRoot); var b = Point(x.n + " end", x.b - x.a, a); parts.Add(a); bones.Add(new ClothSheet.Bone { a = a, b = b, radius = x.rad }); }
            var cloth = new GameObject("burn blanket"); cloth.transform.SetParent(g, false); cloth.transform.localPosition = V(2.2f, 0, 6.6f); cloth.transform.localRotation = Quaternion.Euler(0, -90, 0); var cs = cloth.AddComponent<ClothSheet>(); cs.GetComponent<MeshRenderer>().sharedMaterial = MaterialBuilder.Find("blanket_burn"); cs.mattressTop = .55f; cs.mattressHalf = new Vector2(.44f, .97f); cs.size = new Vector2(1.7f, 2.1f); cs.bones = bones.ToArray(); cs.floor = 0;
            var ev = r.gameObject.AddComponent<BurnEncounter>(); ev.bed = Point("bed", V(2.2f, .5f, 6.6f), g); ev.body = parts.ToArray(); ev.blanket = cs;
            ev.fire = Point("fire glow", V(2.8f, .6f, 7.8f), 9000, 1900, 9, g, .6f, true, 2); ev.fire.useColorTemperature = true;
            Ward.Batten(g, V(0, H, 2.4f), false, 0, Lamp.Character.Steady, 0); Ward.Batten(g, V(0, H - .02f, 6.2f), false, 520, Lamp.Character.Failing, 5, 4100, 3, 7); foreach (float x in new[] { -1.9f, 1.9f }) Spot("moon " + x, V(x, 4.2f, D + 3.4f), V(x * .5f, 0, 5.4f), 2600, 8200, 14, 40, g, .2f, true, 1.4f); Reflection("ward", V(0, H / 2, D / 2), V(6.8f, H, D), g);
            var s = Group("Sound", r); Zone("ward", V(0, 1.5f, D / 2), V(6.8f, 3, D), 1, s, ("room_air", .8f), ("hall_deep", .6f)); Emit("fire_crackle", V(3.2f, .3f, 8.6f), .35f, s); Now("pipes", 40, 80, .6f, 0, s, V(-X, 2.8f, 4)); Now("metal_settle", 30, 70, .5f, 0, s, V(-2.4f, .5f, 4.3f));
            Lab.Player(EnvironmentId.BurnWard, V(-.2f, .02f, .7f), 10); Ward.Apply(Ward.Air("Ward air", 18, -1.8f, 3, .1f, new Color(.82f, .78f, .74f))); Lab.End(r, V(0, 1.6f, D / 2), V(7.4f, 3.6f, D + .6f), .5f);
        }

        // =========================================================================== 04 The Walking Cane
        [MenuItem("Unwritten Memories/Build/Experiments/04 The Walking Cane")]
        public static void Cane()
        {
            Begin("E04_Cane"); var r = Group("Corridor"); const float H = 3.2f, X = 1.8f, L = 22;
            var w = Lab.Wear(H, 44, .45f); Lab.Room(r, -X, 0, X, L, H, Ward_, "floor_lino", "ceiling_ward", w, SurfaceKind.Lino, north: new[] { new O(X, 2.2f, 0, 2.5f) }, south: new[] { new O(X, Ward.DoorW, 0, Ward.DoorH) });
            Exit(r, V(0, 0, 0), Vector3.forward, "4714");
            // the exit: a pair of heavy doors that will not open
            var ex = Group("exit", r); ex.localPosition = V(0, 0, L); var leafL = Put("door_ward", V(-1.08f, .01f, .05f), 180, ex, 1.03f, -1, 'b'); var leafR = Put("door_ward", V(1.08f, .01f, .05f), 0, ex, 1.03f, -1, 'b'); var frame = new Geo(); frame.Box("paint_trim", V(0, 2.27f, .05f), V(2.3f, .14f, .26f)); frame.Box("paint_trim", V(-1.13f, 1.1f, .05f), V(.1f, 2.3f, .26f)); frame.Box("paint_trim", V(1.13f, 1.1f, .05f), V(.1f, 2.3f, .26f)); frame.Box("void_black", V(0, 1.2f, .5f), V(2.6f, 2.6f, .04f)); frame.Build("exit frame", ex); Put("sign_plate", V(0, 2.55f, -.01f), 180, ex, 1.4f);
            Point("exit sign", V(0, 2.48f, -.2f), 40, 6500, 3, ex, .05f, false, .2f).color = new Color(.4f, 1, .5f);
            // benches along the wall; the cane leaning on one
            var g = Group("Corridor things", r); for (int i = 0; i < 3; i++) Put("bench_ward", V(-1.5f, 0, 3.4f + i * 5.6f), 90, g, 1, -1, 'b'); Put("wheelchair_01", V(1.3f, 0, 12), 160, g, 1, -1, 'b'); Put("trolley", V(1.35f, 0, 6.5f), 10, g, 1, -1, 'b'); Put("radiator", V(1.68f, 0, 15.5f), -90, g, 1, -1, 'b'); Put("vintage_suitcase", V(-1.4f, 0, 14), 80, g, 1, 0, 'b'); Put("coat_hung", V(-1.79f, 1.7f, 9.2f), 90, g); Put("page", V(.3f, .003f, 10), 20, g); Put("page", V(-.6f, .003f, 16), 140, g); Put("shoes", V(.8f, 0, 18.6f), 40, g);
            var cane = Put("cane", V(-1.32f, 0, 9.0f), 90, g, 1, -1, 'n', V(0, 0, -12)); var ev = Use<CaneEncounter>(cane, "Take the cane");
            Decal("drag_marks", V(0, 0, 17), Vector3.down, 1.4f, 5, 0, .5f, g); Decal("footprints", V(.2f, 0, 14), Vector3.down, 1, 8, 0, .4f, g); Decal("water_stain", V(X, 2.3f, 8), Vector3.right, 1.6f, 1.6f, 0, .6f, g); Decal("mould", V(-X, 2.7f, 19), Vector3.left, 2.4f, 1, 0, .8f, g); Decal("dust", V(0, 0, 11), Vector3.down, 3.4f, 20, 0, .4f, g); Decal("ceiling_leak", V(0, H, 13), Vector3.up, 2.4f, 2.4f, 0, .9f, g);
            for (int i = 0; i < 5; i++) Ward.Batten(g, V(0, H, 2 + i * 4.6f), false, i == 1 || i == 4 ? 600 : 0, i == 4 ? Lamp.Character.Tired : Lamp.Character.Steady, i, 4300, 0, 9); Reflection("corridor", V(0, H / 2, L / 2), V(3.6f, H, L), g);
            // the runners: a man, a woman, a child. Hidden until the cane is taken
            var men = new[] { Lab.Figure("male", V(-.4f, 0, 8.2f), 0, g, "mannequin_old", 1, -1, 1), Lab.Figure("female", V(.5f, 0, 7.6f), 0, g, "mannequin_old", 1, -1, 2), Lab.Figure("child", V(-.1f, 0, 7.0f), 0, g, "mannequin_child", 1, -1, 3) };
            ev.runners = men; ev.starts = new[] { Point("start man", V(.9f, 0, 5.6f), g), Point("start woman", V(1.2f, 0, 6.6f), g), Point("start child", V(.5f, 0, 6.2f), g) };
            ev.doors = new[] { Point("pound", V(-.45f, 0, L - .42f), g), Point("pull", V(.55f, 0, L - .55f), g), Point("reach", V(.05f, 0, L - .34f), g) }; foreach (var t in ev.doors) t.rotation = Quaternion.identity; ev.doorLeaf = leafL.transform;
            var s = Group("Sound", r); Zone("corridor", V(0, 1.6f, L / 2), V(3.6f, 3.2f, L), 1, s, ("hall_air", .9f), ("hall_deep", .6f)); Now("far_steps", 50, 110, .5f, 6, s, V(0, .2f, L + 6)); Now("building", 40, 90, .6f, 4, s, V(-3, 2.8f, 12), V(3, 2.8f, 4));
            Lab.Player(EnvironmentId.Cane, V(0, .02f, .8f), 0); Ward.Apply(Ward.Air("Corridor air", 26, -1.6f, 3.2f, .2f, new Color(.80f, .84f, .88f))); Lab.End(r, V(0, 1.6f, L / 2), V(4.2f, 3.6f, L + .6f), .6f);
        }

        // =========================================================================== 05 The Mannequin Maze
        [MenuItem("Unwritten Memories/Build/Experiments/05 The Mannequin Maze")]
        public static void Maze()
        {
            Begin("E05_MannequinMaze"); var r = Group("Store room"); const float H = 3.6f, X = 9, Z = 18;
            var w = Lab.Wear(H, 52, .35f); Lab.Room(r, -X, 0, X, Z, H, new[] { (9f, "wall_ward") }, "floor_lino", "ceiling_ward", w, SurfaceKind.Lino, south: new[] { new O(X, Ward.DoorW, 0, Ward.DoorH) });
            Exit(r, V(0, 0, 0), Vector3.forward, "5213");
            // partitions: hung dust sheets on frames, a winding way from the door to a far bay
            var pg = new Geo(); var parts = new (float x0, float z0, float x1, float z1)[] { (-9, 3, -2, 3), (2, 3, 9, 3), (-5, 3, -5, 8), (-2, 6, 6, 6), (6, 6, 6, 11), (-9, 9, 2, 9), (2, 9, 2, 12), (-6, 12, 4.5f, 12), (4.5f, 12, 4.5f, 15), (-2, 15, 7, 15), (-6, 12, -6, 18) };
            foreach (var p in parts) { var a = V(p.x0, 0, p.z0); var b = V(p.x1, 0, p.z1); pg.Wall(a, b, 2.6f, new[] { (9f, "curtain_ward") }, null, Geo.None, .2f, null, .3f, .03f); pg.Wall(b, a, 2.6f, new[] { (9f, "curtain_ward") }, null, Geo.None, .2f, null, .3f, .03f); pg.Log("steel_worn", null, a + V(0, 2.62f, 0), b + V(0, 2.62f, 0), .018f, 8, 0); Acoustic("Carpet", (a + b) / 2 + V(0, 1.3f, 0), V(Mathf.Abs(p.x1 - p.x0) + .05f, 2.6f, Mathf.Abs(p.z1 - p.z0) + .05f), r); }
            pg.Build("partitions", r);
            // the camera on a crate by the door
            var g = Group("Things", r); Put("wooden_crate_01", V(1.2f, 0, 1.3f), 10, g, 1, -1, 'b'); var cam = Put("antique_camera", V(1.2f, .62f, 1.3f), 200, g, 1.4f); var vf = Use<Viewfinder>(cam, "Pick up the camera");
            Put("steel_frame_shelves_01", V(-8.5f, 0, 1.2f), 90, g, 1, -1, 'b'); Put("cardboard_box_01", V(-7.5f, 0, .8f), 20, g, 1, -1, 'b'); Put("cardboard_box_01", V(8, 0, 4.5f), 70, g, 1, -1, 'b'); Put("industrial_storage_cart", V(7.6f, 0, 10), 90, g, 1, -1, 'b'); Put("sheet_crumpled", V(-3, 0, 7), 30, g, .7f); Put("worn_metal_rack", V(-8.4f, 0, 14), 90, g, 1, -1, 'b');
            Decal("dust", V(0, 0, 9), Vector3.down, 18, 18, 0, .55f, g); Decal("drag_marks", V(-1, 0, 4.5f), Vector3.down, 1.2f, 3, 80, .4f, g); Decal("ceiling_leak", V(3, H, 13), Vector3.up, 3, 3, 0, .9f, g); Decal("water_stain", V(-X, 2.4f, 10), Vector3.left, 2, 2, 0, .6f, g);
            // the figures: first a group by the door to learn on, then along the way, then the one at the end
            (string k, float x, float z, float yaw, int pose)[] F = { ("female", -1.4f, 2.0f, 150, 1), ("male", -3.4f, 1.5f, 120, 0), ("female", 3.2f, 2.2f, -150, 3), ("male", -6.5f, 4.6f, 95, 2), ("child", -3.6f, 7.2f, 160, 5), ("female", 0, 7.6f, -170, 4), ("male", 4.4f, 7.6f, -120, 0), ("female", 7.8f, 8.2f, -100, 1), ("male", -1.5f, 10.4f, 180, 3), ("female", 3.4f, 10.8f, 200, 2), ("male", -4.2f, 13.6f, 120, 5), ("child", 1.5f, 13.4f, 190, 1), ("female", 6.6f, 13.6f, -160, 4) };
            var figs = F.Select((f, i) => Lab.Figure(f.k, V(f.x, 0, f.z), f.yaw, g, f.k == "child" ? "mannequin_child" : "mannequin_skin", 1, f.pose, i * .7f)).ToArray();
            var glow = Lab.Figure("male", V(3.6f, 0, 17.3f), 190, g, "mannequin_glow", 1.02f, -1, 9); Point("glow", V(3.6f, 1.2f, 16.8f), 25, 7000, 2.2f, g, .3f, false, 0).color = new Color(.6f, 1, .9f);
            var ev = r.gameObject.AddComponent<MannequinMaze>(); ev.figures = figs; ev.glowing = glow; ev.deep = glow.transform; ev.dustMaterial = MaterialBuilder.Find("dust_grain");
            for (int i = 0; i < 4; i++) for (int j = 0; j < 2; j++) Ward.Batten(g, V(-6 + i * 4, H, 4.5f + j * 9), true, (i + j) % 3 == 0 ? 380 : 0, Lamp.Character.Tired, i * 3 + j, 4200, 0, 9); Point("door light", V(0, 2.6f, .6f), 380, 3400, 6, g, .1f, true, .8f); Reflection("store", V(0, H / 2, Z / 2), V(18, H, 18), g);
            var s = Group("Sound", r); Zone("store", V(0, 1.8f, Z / 2), V(18, 3.6f, 18), 1, s, ("maze_air", .8f), ("hall_deep", .5f)); Now("building", 40, 80, .6f, 4, s, V(-8, 3, 15), V(8, 3, 2)); Now("mannequin_creak", 50, 110, .5f, 5, s, V(-7, 1.4f, 15), V(7, 1.4f, 11));
            Lab.Player(EnvironmentId.MannequinMaze, V(0, .02f, .7f), 0); Ward.Apply(Ward.Air("Store air", 22, -1.8f, 3, .1f, new Color(.8f, .82f, .84f))); Lab.End(r, V(0, 1.8f, Z / 2), V(18.6f, 4, 18.6f), .8f);
        }
    }
}
