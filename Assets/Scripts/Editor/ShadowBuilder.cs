using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;

namespace UnwrittenMemories.EditorTools
{
    /// U001 scope expansion, the Shadows of Death: the kit (materials, figures, detector materials) and the showcase laboratory.
    /// The shadows themselves need no scene edits: ShadowSites says where they live, and they arrive with the player.
    public static class ShadowBuilder
    {
        const string Prefabs = "Assets/Art/Prefabs/Shadows";

        [MenuItem("Unwritten Memories/Build/Shadows of Death/Kit")]
        public static string Kit()
        {
            Lab.Materials();
            var skin = Lab.Mat("shadow_skin", new Color(.0022f, .002f, .0026f), .16f);
            skin.SetFloat("_MaterialID", 4); skin.SetColor("_SpecularColor", new Color(.0045f, .0042f, .005f)); skin.SetFloat("_Smoothness", .42f); UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(skin); EditorUtility.SetDirty(skin);   // almost no reflection: black, with the faintest wet glint
            var body = Lab.Mat("device_body", new Color(.085f, .08f, .092f), .4f, .15f, null, false, "grey_plaster", 6);
            var rubber = Lab.Mat("device_rubber", new Color(.05f, .047f, .052f), .25f, 0, null, false, "leather_white", 8);
            var metal = Lab.Mat("device_metal", new Color(.42f, .41f, .44f), .55f, 1);
            var screen = Lab.Mat("device_screen", Color.black, .55f, 0, Color.white);
            var led = Lab.Mat("device_led", new Color(.15f, .08f, .25f), .8f, 0, new Color(.6f, .35f, 1f) * .4f);
            var glass = Lab.Mat("device_glass", Color.white, .95f); MaterialBuilder.Glass(glass, .06f); UnityEngine.Rendering.HighDefinition.HDMaterial.ValidateMaterial(glass); EditorUtility.SetDirty(glass);
            AssetDatabase.SaveAssets(); System.IO.Directory.CreateDirectory(Prefabs);
            var bodies = new[] { ("male", 1f, 3), ("female", 1.06f, 7), ("male", 1.1f, 11) }.Select((b, i) => Figure(b.Item1, b.Item2, b.Item3, i)).ToArray();
            var kit = AudioSetup.Asset<ShadowKit>("Assets/Resources/ShadowKit.asset"); kit.bodies = bodies; kit.skin = skin; kit.grain = MaterialBuilder.Find("dust_grain"); kit.soot = MaterialBuilder.Find("decal_soot"); kit.footprints = MaterialBuilder.Find("decal_footprints");
            kit.deviceBody = body; kit.deviceRubber = rubber; kit.deviceMetal = metal; kit.deviceScreen = screen; kit.deviceLed = led; kit.deviceGlass = glass; EditorUtility.SetDirty(kit); AssetDatabase.SaveAssets();
            return $"shadow kit: {bodies.Length} figures, grain {(kit.grain ? "ok" : "MISSING")}, soot {(kit.soot ? "ok" : "MISSING")}, footprints {(kit.footprints ? "ok" : "MISSING")}";
        }
        static GameObject Figure(string kind, float scale, int seed, int i)
        {
            var root = new GameObject("Shadow"); var m = Lab.Figure(kind, Vector3.zero, 0, root.transform, "shadow_skin", scale, -1, seed); m.name = "body";
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>()) { r.shadowCastingMode = ShadowCastingMode.On; r.receiveGI = ReceiveGI.LightProbes; }
            foreach (var t in root.GetComponentsInChildren<Transform>()) t.gameObject.layer = 2;
            var s = root.AddComponent<Shadow>(); s.figure = m;
            var path = $"{Prefabs}/shadow_{i}_{kind}.prefab"; var p = PrefabUtility.SaveAsPrefabAsset(root, path); Object.DestroyImmediate(root); return p;
        }

        // ---------------------------------------------------------------- the laboratory
        const string Scene = "E11_ShadowLab";
        [MenuItem("Unwritten Memories/Build/Shadows of Death/Laboratory scene")]
        public static void Laboratory()
        {
            Kit(); Begin(Scene); var r = Group("Laboratory"); var dmg = Lab.Wear(3, 21, .45f); var dmgTall = Lab.Wear(7, 23, .55f);
            (float, string)[] band = { (1.28f, "wall_dado"), (9, "wall_ward") }, tall = { (1.5f, "wall_tile"), (2.6f, "wall_ward"), (9, "wall_ward") };
            // 1 the observation room: lit, warm, where she starts. 2 a long corridor. 3 a tall dark hall with a high window. 4 a storeroom with no light at all.
            Lab.Room(Group("Observation room", r), 0, 0, 6, 6, 3, band, "floor_lino", "ceiling_ward", dmg, SurfaceKind.Lino, north: new[] { new O(2.9f, 1.2f, 0, 2.3f) });
            Lab.Room(Group("Corridor", r), 2, 6.2f, 4.2f, 22, 3.4f, band, "floor_lino", "ceiling_ward", dmg, SurfaceKind.Lino, south: new[] { new O(1.1f, 1.2f, 0, 2.3f) }, north: new[] { new O(1.1f, 1.4f, 0, 2.6f) });
            Lab.Room(Group("Tall hall", r), -3, 22.2f, 11, 32, 7, tall, "floor_tile", "ceiling_ward", dmgTall, SurfaceKind.Tile, south: new[] { new O(6.1f, 1.4f, 0, 2.6f) }, east: new[] { new O(5.8f, 1, 0, 2.2f) }, north: new[] { new O(7, 2.4f, 4, 6.3f) });
            Lab.Room(Group("Storeroom", r), 11.2f, 26, 15, 30, 2.6f, band, "floor_lino", "ceiling_ward", dmg, SurfaceKind.Lino, west: new[] { new O(2, 1, 0, 2.2f) }, acoustic: "Plaster");
            var j = new Geo(); void Jamb(Vector3 c, bool alongZ, float w, float h) { for (int s = -1; s <= 1; s += 2) j.Box("wall_ward", c + (alongZ ? V(0, h / 2, s * (w / 2 + .06f)) : V(s * (w / 2 + .06f), h / 2, 0)), alongZ ? V(.42f, h, .12f) : V(.12f, h, .42f)); j.Box("wall_ward", c + V(0, h + .15f, 0), alongZ ? V(.42f, .3f, w + .24f) : V(w + .24f, .3f, .42f)); }
            Jamb(V(3.1f, 0, 6.1f), false, 1.2f, 2.3f); Jamb(V(3.1f, 0, 22.1f), false, 1.4f, 2.6f); Jamb(V(11.1f, 0, 28), true, 1, 2.2f);
            foreach (var (x, z) in new[] { (.6f, 25.2f), (7.4f, 25.2f), (.6f, 29), (7.4f, 29) }) j.Box("wall_ward", V(x, 3.5f, z), V(.55f, 7, .55f));   // pillars: corners all the way up
            j.Box("wall_ward", V(4, 5.0f, 25.2f), V(7.4f, .45f, .5f)); j.Box("wall_ward", V(4, 5.0f, 29), V(7.4f, .45f, .5f));                            // beams between them
            j.Build("jambs and pillars", r, true, SurfaceKind.Lino);
            var a = Group("acoustic extras", r); foreach (var (x, z) in new[] { (.6f, 25.2f), (7.4f, 25.2f), (.6f, 29), (7.4f, 29) }) Acoustic("Plaster", V(x, 3.5f, z), V(.55f, 7, .55f), a);

            var g = Group("Things", r);
            Put("painted_wooden_table", V(3, 0, 1.2f), 0, g, .9f, -1, 'b'); Tint(Put("painted_wooden_chair_01", V(3.1f, 0, 1.9f), 190, g, 1, -1, 'b'), "6E5C48"); Put("desk_lamp_arm_01", V(2.5f, .7f, 1.1f), 160, g, .8f); Put("papers", V(3.3f, .7f, 1.15f), 20, g); Put("mug", V(3.7f, .7f, 1.3f), 0, g);
            Put("old_bed_frame", V(5.1f, 0, 4.2f), 90, g, 1, -1, 'b'); Put("mattress_bare", V(5.1f, .42f, 4.2f), 90, g); Put("sheet_crumpled", V(4.9f, .55f, 4.1f), 40, g, .7f); Put("radiator", V(.12f, 0, 3), 90, g, 1, -1, 'b'); Tint(Put("wheelchair_01", V(.9f, 0, 5.1f), 140, g, 1, -1, 'b'), "8C7C6E"); Put("cabinet_medical", V(5.6f, 0, .5f), -90, g, 1, -1, 'b');
            Put("trolley", V(2.45f, 0, 9.5f), 4, g, 1, -1, 'b'); Put("bench_ward", V(3.95f, 0, 14), -90, g, 1, -1, 'b'); Put("oxygen_cylinder", V(2.3f, 0, 19.2f), 30, g, 1, -1, 'b'); Put("plaster_rubble", V(3.6f, 0, 16.5f), 40, g, .8f); Put("page", V(3, .003f, 12), 30, g); Put("pages_scattered", V(3.2f, .002f, 20), 200, g);
            Put("old_bed_frame", V(-1.6f, 0, 30.6f), 0, g, 1, -1, 'b'); Put("old_bed_frame", V(9.6f, 0, 23.8f), 90, g, 1, -1, 'b'); Put("wheelchair_01", V(4.2f, 0, 30.9f), 190, g, 1, -1, 'b'); Put("lamp_exam", V(-2.2f, 0, 23.2f), 40, g, 1, -1, 'b'); Put("bench_ward", V(4, 0, 27.1f), 90, g, 1, -1, 'b');
            Put("wooden_crate_01", V(10.2f, 0, 31.1f), 12, g, 1, 0, 'b'); Put("wooden_crate_01", V(-2.3f, 0, 26.4f), 40, g, 1, 0, 'b'); Put("cardboard_box_01", V(9.9f, 0, 30.1f), 70, g, 1, -1, 'b'); Put("plaster_rubble", V(6, 0, 30), 0, g, 1.2f); Put("pages_scattered", V(2, .002f, 26), 20, g);
            Put("wooden_crate_01", V(14.3f, 0, 29.3f), 5, g, 1, 0, 'b'); Put("wooden_crate_01", V(14.4f, .62f, 29.3f), 50, g, .8f, 0, 'b'); Put("cardboard_box_01", V(12, 0, 29.4f), 10, g, 1, -1, 'b'); Put("painted_wooden_cabinet", V(14.7f, 0, 26.8f), -90, g, .9f, -1, 'b'); Put("cardboard_box_01", V(13.4f, 0, 26.4f), 30, g, 1, -1, 'b');
            Decal("soot", V(-3, 3.2f, 27), Vector3.left, 1.2f, 2, 0, .5f, g); Decal("mould", V(11, 5.6f, 30), Vector3.right, 2.4f, 1.6f, 0, .8f, g); Decal("water_stain", V(3.1f, 3.4f, 15), Vector3.up, 2, 2.2f, 20, .7f, g); Decal("drag_marks", V(3.1f, 0, 13), Vector3.down, 1, 4.5f, 2, .5f, g); Decal("floor_stain", V(4, 0, 28), Vector3.down, 3, 3, 30, .7f, g); Decal("streaks", V(4.2f, 1.9f, 18), Vector3.right, 1.4f, 2.2f, 0, .8f, g); Decal("dust", V(3, 0, 3), Vector3.down, 3, 3, 0, .5f, g);

            // light: a warm room to start in, a failing tube, moonlight through a high window, and nothing at all in the store
            var L = Group("Lights", r); Put("lamp_globe", V(3, 3, 3.2f), 0, L, 1.1f); var warm = Point("room lamp", V(3, 2.5f, 3.2f), 820, 2800, 8, L, .12f, true, .8f); var wl = warm.gameObject.AddComponent<Lamp>(); wl.lights = new[] { warm }; wl.character = Lamp.Character.Steady;
            Point("desk lamp", V(2.55f, 1.05f, 1.05f), 140, 2700, 3, L, .03f, false, .3f);
            Ward.Batten(L, V(3.1f, 3.4f, 11), false, 520, Lamp.Character.Failing, 5, 4400); Ward.Batten(L, V(3.1f, 3.4f, 18.4f), false, 0, Lamp.Character.Steady, 0, 4300, 9);
            Ward.View(L, V(4, 5.15f, 34.5f), Vector3.back, 12, 7, "view_lake"); Spot("moon through the window", V(4.4f, 9.5f, 37), V(3.2f, 0, 26.5f), 2600, 8800, 22, 34, L, .3f, true, 1.6f);
            Reflection("room", V(3, 1.5f, 3), V(6, 3, 6), L); Reflection("corridor", V(3.1f, 1.7f, 14), V(2.2f, 3.4f, 15.8f), L); Reflection("hall", V(4, 3.5f, 27.1f), V(14, 7, 9.8f), L);
            Ward.Apply(Ward.Air("Laboratory air", 24, -1.6f, 3.4f, .1f, new Color(.74f, .73f, .86f)));
            var s = Group("Sound", r); Zone("room", V(3, 1.5f, 3), V(6, 3, 6), 2, s, ("room_air", .8f)); Zone("corridor", V(3.1f, 1.7f, 14), V(2.2f, 3.4f, 16), 1, s, ("hall_air", .8f)); Zone("hall", V(4, 3.5f, 27), V(14, 7, 10), 1, s, ("hall_air", .5f), ("hall_deep", .7f), ("window_wind", .4f)); Zone("store", V(13.1f, 1.3f, 28), V(3.8f, 2.6f, 4), 2, s, ("hall_deep", .5f));
            Emit("wall_clock", V(5.95f, 2.3f, 3), .7f, s); Now("pipes", 25, 70, 1, 0, s, V(2.1f, 3.2f, 9), V(4.1f, 3.2f, 20), V(-2.8f, 6, 30), V(14.8f, 2.4f, 27)); Now("drip", 8, 22, .8f, 0, s, V(3.1f, .1f, 15), V(6, .1f, 30)); Now("building", 30, 90, 1, 0, s, V(4, 6.5f, 27), V(13, 2.4f, 28));
            Put("wall_clock", V(5.95f, 2.3f, 3), -90, g, 1.1f);
            var spawn = V(3, .02f, 2.6f); var pc = Player(spawn, 0); var env = Root_(EnvironmentId.ShadowLab, "Shadows of Death", pc, spawn, 0); env.door = "";
            Lab.End(r, V(6, 3.6f, 16), V(21, 7.6f, 33), .7f);
            var list = EditorBuildSettings.scenes.ToList(); string path = $"Assets/Scenes/{Scene}.unity"; if (!list.Any(x => x.path == path)) { list.Add(new EditorBuildSettingsScene(path, true)); EditorBuildSettings.scenes = list.ToArray(); }
        }
        [MenuItem("Unwritten Memories/Build/Shadows of Death/Bake laboratory")]
        public static async void BakeMenu() => Debug.Log(await BakeLab());
        public static async Task<string> BakeLab() => await ExperimentBuilder.BakeOne(Scene);
    }
}
