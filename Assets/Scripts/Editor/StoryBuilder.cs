using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using static UnwrittenMemories.EditorTools.Stage;
using O = UnwrittenMemories.EditorTools.Geo.Open;

namespace UnwrittenMemories.EditorTools
{
    /// U002, The Unwritten Life: the story kit, the Sunday memory (E12), and its photographs, taken in the scene itself with figures
    /// the author never got round to giving faces. Order on a clean checkout: Kit, Sunday, Photos, Kit (now with photos), Bake.
    public static class StoryBuilder
    {
        const string Scene = "E12_Sunday", Mats = "Assets/Art/Materials/Custom", PhotoDir = "Assets/Resources/Story", Words = "Assets/Art/Textures/Story";
        static readonly string[] PhotoNames = { "photo_family_a", "photo_family_b", "photo_couple" };

        // ---------------------------------------------------------------- materials and the runtime kit
        static Material TexMat(string name, Texture2D tex, Color c, float smooth, bool clip = false, Color? emit = null, bool exposureFree = false)
        {
            var m = MaterialBuilder.Get($"{Mats}/{name}.mat"); m.shader = Shader.Find("HDRP/Lit"); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", 0); if (tex) m.SetTexture("_BaseColorMap", tex);
            if (clip) { m.SetFloat("_AlphaCutoffEnable", 1); m.SetFloat("_AlphaCutoff", .4f); m.SetFloat("_DoubleSidedEnable", 1); }
            if (emit.HasValue) { m.SetColor("_EmissiveColor", emit.Value); m.SetColor("_EmissiveColorLDR", emit.Value); m.SetFloat("_UseEmissiveIntensity", 0); if (tex && clip) { m.SetTexture("_EmissiveColorMap", tex); m.EnableKeyword("_EMISSIVE_COLOR_MAP"); } } else m.SetColor("_EmissiveColor", Color.black);
            m.SetFloat("_EmissiveExposureWeight", exposureFree ? 0 : 1);
            m.enableInstancing = true; HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); return m;
        }
        static Texture2D Tex(string path, bool alpha = false)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter; if (ti == null) return null;
            bool dirty = false; if (ti.alphaIsTransparency != alpha) { ti.alphaIsTransparency = alpha; dirty = true; } if (ti.mipmapEnabled != true) { ti.mipmapEnabled = true; dirty = true; } if (ti.textureCompression != TextureImporterCompression.CompressedHQ) { ti.textureCompression = TextureImporterCompression.CompressedHQ; dirty = true; }
            if (dirty) ti.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        static void Materials()
        {
            Lab.Materials(); AssetDatabase.Refresh();
            foreach (var n in PhotoNames) TexMat(n, Tex($"{PhotoDir}/{n}.png"), Color.white, .55f);
            TexMat("void_white", null, new Color(.97f, .96f, .93f), 0, false, new Color(1, .985f, .95f) * 1400);   // about as bright as sunlit paper, so exposure stays where the garden is
            for (int i = 0; i < 10; i++) TexMat("void_words_" + i, Tex($"{Words}/void_words_{i}.png", true), new Color(.2f, .19f, .18f), 0, true);
            Lab.Mat("lawn", new Color(.55f, .78f, .38f), .12f, 0, null, false, "forrest_ground_01", 3); Lab.Mat("icing", new Color(.95f, .9f, .86f), .45f); Lab.Mat("sponge", new Color(.86f, .7f, .48f), .2f);
            Lab.Mat("candle_wax", new Color(.93f, .88f, .8f), .5f); Lab.Mat("candle_flame", new Color(1, .75f, .4f), .3f, 0, new Color(6, 3.4f, 1.2f)); Lab.Mat("ribbon_blue", new Color(.18f, .3f, .55f), .45f); Lab.Mat("gift_paper", new Color(.75f, .62f, .4f), .3f, 0, null, false, "fabric_pattern_05", 2);
            Lab.Mat("tablecloth", new Color(.96f, .95f, .92f), .15f, 0, null, true, "rough_linen", 2);
        }
        [MenuItem("Unwritten Memories/Build/Story/Kit")]
        public static string Kit()
        {
            Materials(); var page = AssetDatabase.FindAssets("page t:Model", new[] { "Assets/Art" }).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == "page");
            var k = AssetDatabase.LoadAssetAtPath<StoryKit>("Assets/Resources/StoryKit.asset"); if (!k) { k = ScriptableObject.CreateInstance<StoryKit>(); AssetDatabase.CreateAsset(k, "Assets/Resources/StoryKit.asset"); }
            k.page = page == null ? null : AssetDatabase.LoadAssetAtPath<GameObject>(page); k.typed = MaterialBuilder.Find("paper_typed"); k.notes = MaterialBuilder.Find("paper_notes"); k.signBlank = MaterialBuilder.Find("sign_blank");
            k.photos = PhotoNames.Select(n => AssetDatabase.LoadAssetAtPath<Material>($"{Mats}/{n}.mat")).ToArray(); EditorUtility.SetDirty(k); AssetDatabase.SaveAssets();
            return $"story kit: page {(k.page ? "ok" : "MISSING")}, photos {k.photos.Count(m => m && m.GetTexture("_BaseColorMap"))}/{PhotoNames.Length}";
        }

        static void ArtTo(GameObject frame, string mat) { var m = AssetDatabase.LoadAssetAtPath<Material>($"{Mats}/{mat}.mat"); foreach (var r in frame.GetComponentsInChildren<Renderer>()) { var s = r.sharedMaterials; for (int i = 0; i < s.Length; i++) if (s[i] && (s[i].name.Contains("artwork") || s[i].name.Contains("photo"))) s[i] = m; r.sharedMaterials = s; } }
        static Fragment Frag(GameObject g, string id, bool take, string prompt) => Use<Fragment>(g, prompt, f => { f.id = id; f.take = take; });

        // ---------------------------------------------------------------- Sunday
        [MenuItem("Unwritten Memories/Build/Story/Sunday scene")]
        public static void Sunday()
        {
            Kit(); Begin(Scene); var r = Group("Sunday"); const float H = 2.7f;
            (float, string)[] band = { (.95f, "distressed_painted_planks"), (9, "beige_wall_001") }; Geo.Damage clean = p => new Color(.02f, .05f, .2f, 1);
            // the house: one warm room, a kitchen along the east wall, the garden door in the north wall between two windows
            Lab.Room(Group("House", r), 0, 0, 8, 6, H, band, "old_wood_floor", "plastered_wall_03", clean, SurfaceKind.Wood, north: new[] { new O(4, 1.3f, 0, 2.25f), new O(1.8f, 1.25f, .9f, 2.1f), new O(6.2f, 1.25f, .9f, 2.1f) }, acoustic: "Wood", acousticFloor: "Wood");
            var ext = new Geo(); (float, string)[] outside = { (.5f, "rustic_stone_wall"), (9, "painted_plaster_wall") };
            ext.Wall(V(-.22f, 0, 6.22f), V(8.22f, 0, 6.22f), H + .35f, outside, new[] { new O(4.22f, 1.3f, 0, 2.25f), new O(2.02f, 1.25f, .9f, 2.1f), new O(6.42f, 1.25f, .9f, 2.1f) }, Geo.None, 0, null, .3f, 0);
            ext.Wall(V(8.22f, 0, 6.22f), V(8.22f, 0, -.22f), H + .35f, outside, null, Geo.None, 0, null, .3f, 0); ext.Wall(V(-.22f, 0, -.22f), V(-.22f, 0, 6.22f), H + .35f, outside, null, Geo.None, 0, null, .3f, 0);
            foreach (var x in new[] { 4f, 1.8f, 6.2f }) { float w = x == 4 ? 1.3f : 1.25f, y0 = x == 4 ? 0 : .9f, y1 = x == 4 ? 2.25f : 2.1f; foreach (int s in new[] { -1, 1 }) ext.Box("wood_trim", V(x + s * (w / 2 + .04f), (y0 + y1) / 2, 6.11f), V(.08f, y1 - y0, .26f)); ext.Box("wood_trim", V(x, y1 + .04f, 6.11f), V(w + .16f, .08f, .26f)); if (y0 > 0) ext.Box("wood_trim", V(x, y0 - .03f, 6.16f), V(w + .2f, .06f, .36f)); }
            ext.Box("grey_roof_01", V(4, H + .5f, 3), V(9.2f, .22f, 7.4f)); ext.Box("wood_trim", V(4, H + .36f, 6.62f), V(9.2f, .2f, .06f)); ext.Build("outside", r, true);
            foreach (var x in new[] { 1.8f, 6.2f }) Lab.Quad("window glass", r, V(x, 1.5f, 6.1f), Vector3.back, new Vector2(1.25f, 1.2f), "glass_window");
            // the way back: the door she came in by, in the south wall
            var b = new GameObject("door back").transform; b.SetParent(r, false); b.localPosition = V(4, 0, 0); b.localRotation = Quaternion.Euler(0, 180, 0);
            var back = WoodlandBuilder.DoorAt(b, "door_flush", V(-.44f, .012f, .03f), 0, 90, false, "Door 4712", false); back.travels = true; back.destination = EnvironmentId.Hall; back.entry = "from 4712";
            var t = new Geo(); foreach (int s in new[] { -1, 1 }) t.Box("wood_trim", V(s * .505f, 1.06f, -.012f), V(.09f, 2.12f, .03f)); t.Box("wood_trim", V(0, 2.125f, -.012f), V(1.1f, .09f, .03f)); t.Box("void_black", V(0, 1.1f, .2f), V(1.4f, 2.4f, .02f)); t.Build("trim", b);

            var g = Group("Room", r);
            Put("rug", V(3.2f, .003f, 2.9f), 0, g, 1.3f); Tint(Put("ArmChair_01", V(1.2f, 0, 2.2f), 70, g, 1, -1, 'b'), "9A7A5C"); Put("Rockingchair_01", V(1.4f, 0, 4.3f), 120, g, 1, -1, 'b'); Put("throw_pillows_01", V(1.2f, .45f, 2.2f), 70, g, .6f, 0);
            var side = Put("side_table_01", V(.55f, 0, 3.25f), 90, g, 1, -1, 'b'); float sy = Top(side).y; Glow(Put("lamp_table", V(.55f, sy, 3.3f), 30, g, .85f)); Point("table lamp", V(.55f, sy + .38f, 3.3f), 380, 2700, 5, g, .05f, true, .4f); Point("afternoon fill", V(4, 2.2f, 3.4f), 1100, 3300, 9, g, .3f, false, 0); Point("kitchen fill", V(6.6f, 2.1f, 4.6f), 450, 3400, 6, g, .3f, false, 0); Put("book_encyclopedia_set_01", V(.6f, sy, 3.05f), 80, g, 1, 2, 'n', V(0, 0, 90));
            Put("wooden_display_shelves_01", V(.25f, 0, 1.0f), 90, g, 1, -1, 'b'); var low = Put("round_wooden_table_01", V(3.1f, 0, 2.8f), 10, g, .72f, -1, 'b'); float ly = Top(low).y; Put("tea_set_01", V(3.15f, ly, 2.9f), 20, g, 1, 2); Put("wooden_bowl_01", V(2.9f, ly, 2.65f), 0, g, .7f);
            var sideboard = Put("painted_wooden_cabinet_02", V(5.4f, 0, .32f), 0, g, .92f, -1, 'b'); float by = Top(sideboard).y;
            var radio = Tint(Put("radio", V(4.95f, by, .33f), 10, g), "9C8466"); Put("ceramic_vase_01", V(5.95f, by, .32f), 0, g, .5f); Put("potted_plant_02", V(7.4f, 0, 1.2f), 40, g, .9f, 0, 'b'); Put("potted_plant_04", V(.5f, sy, 3.55f), 0, g, .6f);
            Put("mantel_clock_01", V(3.4f, 1.75f, .16f), 0, g); Put("wall_clock", V(7.9f, 2.0f, 3.8f), -90, g);
            // the kitchen corner
            Put("counter", V(7.55f, 0, 4.0f), -90, g, 1, -1, 'b'); Put("electric_stove", V(7.55f, 0, 5.3f), -90, g, 1, -1, 'b'); Put("vintage_electric_kettle", V(7.6f, .905f, 3.5f), 230, g); Put("wooden_cutting_board", V(7.6f, .905f, 4.2f), 260, g); Put("jug_01", V(7.65f, .905f, 4.6f), 0, g); Put("shelf_wall", V(7.92f, 1.6f, 4.3f), -90, g, .85f); Put("brass_pan_01", V(7.9f, 1.5f, 5.4f), 0, g, 1, -1, 'n', V(-90, -90, 0));
            Put("painted_wooden_table", V(6.2f, 0, 4.2f), 90, g, .85f, -1, 'b'); foreach (var (x, z, y) in new[] { (5.7f, 3.7f, 80f), (6.7f, 4.7f, 260f) }) Tint(Put("painted_wooden_chair_01", V(x, 0, z), y, g, 1, -1, 'b'), "8A7458");
            Curtains(g, V(1.8f, 2.25f, 5.96f)); Curtains(g, V(6.2f, 2.25f, 5.96f));
            // shared fragments: the card on the sideboard, by a present nobody has opened
            var card = Put("postcard_set_01", V(5.4f, by, .45f), 170, g, .7f); Frag(card, "card", true, "Read");
            var gift = Lab.Prim(PrimitiveType.Cube, "present", g, V(5.85f, by + .1f, .42f), V(.28f, .2f, .22f), "gift_paper", true); Lab.Prim(PrimitiveType.Cube, "ribbon", gift.transform, V(0, 0, 0), V(.18f, 1.03f, 1.03f), "ribbon_blue"); Lab.Prim(PrimitiveType.Cube, "ribbon", gift.transform, V(0, 0, 0), V(1.03f, 1.03f, .2f), "ribbon_blue");

            // ---- the two drafts of the same afternoon
            var A = Group("Draft A", r); var B = Group("Draft B", r);
            Tint(Put("coat_hung", V(4.9f, 1.82f, .1f), 0, A), "4E4438"); var radioLoop = Emit("radio_waltz", radio.transform.position + V(0, .15f, 0), .8f, A);
            var famA = Put("standing_picture_frame_01", V(6.25f, by, .36f), 190, A); ArtTo(famA, "photo_family_a"); Frag(famA, "photo_family", false, "Look");
            var famB = Put("standing_picture_frame_01", V(6.25f, by, .36f), 190, B); ArtTo(famB, "photo_family_b"); Frag(famB, "photo_family_b", false, "Look");
            ArtTo(Put("hanging_picture_frame_01", V(.13f, 1.65f, 4.6f), 90, A, .9f), "photo_family_a"); ArtTo(Put("hanging_picture_frame_01", V(.13f, 1.65f, 4.6f), 90, B, .9f), "photo_family_b");
            ArtTo(Put("hanging_picture_frame_02", V(7.87f, 1.7f, 1.4f), -90, r, .8f), "photo_couple");

            // ---- the garden: lawn, hedges, a table laid for a birthday
            var gd = Group("Garden", r); var lawn = new Geo(); lawn.Sheet("lawn", -.6f, 6.22f, 8.6f, 20, 0, true, Geo.None, .5f); lawn.Build("lawn", gd, true, SurfaceKind.Forest);
            var beyond = new Geo(); beyond.Sheet("lawn", -40, -30, -.6f, 20, -.02f, true, Geo.None, 2); beyond.Sheet("lawn", 8.6f, -30, 48, 20, -.02f, true, Geo.None, 2); beyond.Sheet("lawn", -.6f, -30, 8.6f, -.25f, -.02f, true, Geo.None, 2); beyond.Build("fields", gd, false);
            // a board fence down both sides, cut off as cleanly as the lawn
            var fence = new Geo(); foreach (float fx in new[] { -.7f, 8.7f }) { for (float z = 6.3f; z < 19.95f; z += 1.8f) { float len = Mathf.Min(1.78f, 20 - z); fence.Box("weathered_planks", V(fx, .8f, z + len / 2), V(.05f, 1.55f, len)); fence.Box("wood_trim", V(fx, .8f, z), V(.1f, 1.7f, .1f)); } fence.Box("wood_trim", V(fx, 1.45f, 13.1f), V(.07f, .08f, 13.7f)); } fence.Build("fence", gd, true);
            var path = new Geo(); for (float z = 6.6f; z < 10.4f; z += .62f) path.Box("rustic_stone_wall", V(4 + Geo.R(-.08f, .08f), .01f, z), V(.55f, .04f, .42f), Quaternion.Euler(0, Geo.R(-6, 6), 0)); path.Build("stepping stones", gd, true, SurfaceKind.Tile);
            var rng = new System.Random(12); float Rf(float a, float c) => a + (float)rng.NextDouble() * (c - a);
            for (int i = 0; i < 420; i++) { float x = Rf(-.5f, 8.5f), z = Rf(6.4f, 19.9f); if (Mathf.Abs(x - 4) < .45f && z < 10.6f || new Vector2(x - 4, z - 11.6f).magnitude < 1.8f) continue; { bool one = rng.Next(2) == 0; Put(one ? "grass_medium_01" : "grass_medium_02", V(x, 0, z), Rf(0, 360), gd, Rf(.6f, 1f), rng.Next(one ? 17 : 5)); } }
            foreach (int side2 in new[] { -1, 1 }) for (float z = 6.6f; z < 20; z += 1.15f) { int k = rng.Next(4); string n = k < 2 ? (k == 0 ? "shrub_01" : "shrub_04") : (k == 2 ? "shrub_02" : "shrub_03"); Put(n, V(side2 < 0 ? -.75f : 8.75f, 0, z), Rf(0, 360), gd, Rf(1.3f, 1.6f), k < 2 ? -1 : rng.Next(4), 'n'); }
            foreach (var (x, z) in new[] { (-4.5f, 8f), (-5.5f, 15f), (12.5f, 9f), (13f, 16.5f), (-3.5f, 3f), (11.5f, 2.5f), (-9f, 11f), (-12f, 4f), (16f, 12f), (18f, 5f), (-7.5f, -3f), (14.5f, -4f), (-15f, 16f), (20f, 17f), (2f, -9f), (9f, -11f) }) Put(rng.Next(2) == 0 ? "Fir_a" : "Fir_b", V(x, 0, z), Rf(0, 360), gd, Rf(.8f, 1.05f));
            Wallblock(V(-.9f, 1.5f, 13.2f), V(.4f, 3, 14.4f), gd); Wallblock(V(8.9f, 1.5f, 13.2f), V(.4f, 3, 14.4f), gd); Wallblock(V(4, 1.5f, 24), V(14, 3, .4f), gd);
            var table = Put("painted_wooden_table", V(4, 0, 11.6f), 0, gd, .95f, -1, 'b'); float ty = Top(table).y; Lab.Prim(PrimitiveType.Cube, "tablecloth", gd, V(4, ty + .004f, 11.6f), V(1.5f, .008f, .95f), "tablecloth");
            var cake = new GameObject("cake").transform; cake.SetParent(gd, false); cake.localPosition = V(4, ty + .012f, 11.6f);
            Lab.Prim(PrimitiveType.Cylinder, "stand", cake, V(0, .02f, 0), V(.34f, .02f, .34f), "porcelain"); Lab.Prim(PrimitiveType.Cylinder, "sponge", cake, V(0, .1f, 0), V(.26f, .06f, .26f), "sponge"); Lab.Prim(PrimitiveType.Cylinder, "icing", cake, V(0, .165f, 0), V(.265f, .012f, .265f), "icing");
            var lit = Group("lit", cake); for (int i = 0; i < 7; i++) { float a = i / 7f * Mathf.PI * 2; var at = V(Mathf.Cos(a) * .085f, .2f, Mathf.Sin(a) * .085f); Lab.Prim(PrimitiveType.Cylinder, "candle", cake, at, V(.008f, .03f, .008f), "candle_wax"); Lab.Prim(PrimitiveType.Sphere, "flame", lit, at + V(0, .042f, 0), V(.008f, .016f, .008f), "candle_flame"); }
            lit.SetParent(A, true); Point("candles", V(4, ty + .3f, 11.6f), 30, 1900, 2.5f, lit, .05f, false, .3f);
            foreach (var (x, z, y) in new[] { (3.25f, 11.6f, 90f), (4.75f, 11.6f, 270f), (4f, 12.35f, 180f), (4f, 10.85f, 0f) }) { var parent = (x, z) == (4f, 10.85f) ? A : gd; Tint(Put("painted_wooden_chair_01", V(x, 0, z), y, parent, 1, -1, 'b'), "C9C2B0"); }
            foreach (var (x, z) in new[] { (3.55f, 11.6f), (4.45f, 11.6f), (4f, 11.95f), (4f, 11.25f) }) Lab.Prim(PrimitiveType.Cylinder, "plate", gd, V(x, ty + .012f, z), V(.2f, .005f, .2f), "porcelain");
            Put("tea_set_01", V(4.5f, ty + .01f, 11.95f), 30, gd, 1, 3); Put("jug_01", V(3.5f, ty + .01f, 11.3f), 0, gd, .9f);
            foreach (var (x, h2) in new[] { (3.05f, 1.75f), (3.1f, 1.95f) }) { var bl = Lab.Prim(PrimitiveType.Sphere, "balloon", A, V(x, h2, 11.2f), V(.26f, .32f, .26f), "balloon_red"); var s = new Geo(); s.Log("linen_white", null, V(x, h2 - .16f, 11.2f), V(3.25f, .45f, 11.55f), .002f, 4, 0); s.Build("string", A, false); }
            var candles = Put("page", V(4.35f, ty + .014f, 11.3f), 20, B); Paint(candles, "", "paper_typed"); Frag(candles, "candles", true, "Read");

            // ---- where the garden stops: nothing has been written past here
            var edge = Group("The unwritten", r); Lab.Prim(PrimitiveType.Cube, "white floor", edge, V(4, -.05f, 42), V(120, .1f, 44), "void_white", true);
            foreach (var (c, s) in new[] { (V(4, 30, 66), V(140, 80, 1)), (V(-60, 30, 43), V(1, 80, 46)), (V(68, 30, 43), V(1, 80, 46)) }) Lab.Prim(PrimitiveType.Cube, "white", edge, c, s, "void_white");
            foreach (var w in edge.GetComponentsInChildren<MeshRenderer>()) { w.shadowCastingMode = ShadowCastingMode.Off; w.receiveShadows = false; }   // nothing there to cast a shadow
            var words = Enumerable.Range(0, 10).Select(i => { var q = Lab.Quad("words " + i, edge, V(Geo.R(-1.5f, 9.5f), Geo.R(.6f, 3.2f), Geo.R(23.2f, 31)), Vector3.back, Vector2.one, "void_words_" + i); var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Words}/void_words_{i}.png"); float w = tex ? tex.width / 160f * .32f : 2; q.transform.localScale = V(w, .32f, 1); q.transform.Rotate(0, Geo.R(-18, 18), Geo.R(-4, 4)); return q.transform; }).ToArray();

            // ---- light: a warm late afternoon, the sun low over the garden and straight in through the door
            var L = Group("Light", r); var sun = Lab.Moon(L, new Vector3(33, 198, 0), 30000, 4800); sun.name = "Sun";
            Stage.Volume("Afternoon", v =>
            {
                v.Add<VisualEnvironment>(x => { x.skyType.Override((int)SkyType.PhysicallyBased); x.cloudType.Override((int)CloudType.CloudLayer); x.skyAmbientMode.Override(SkyAmbientMode.Dynamic); }); v.Add<PhysicallyBasedSky>(x => { }); v.Add<CloudLayer>(x => { x.opacity.Override(.35f); });
                v.Add<Fog>(x => { x.enabled.Override(true); x.colorMode.Override(FogColorMode.SkyColor); x.meanFreePath.Override(320); x.baseHeight.Override(2); x.maximumHeight.Override(40); x.maxFogDistance.Override(900); x.enableVolumetricFog.Override(true); x.albedo.Override(new Color(.95f, .9f, .82f)); x.anisotropy.Override(.65f); x.depthExtent.Override(60); });
                v.Add<Exposure>(x => { x.mode.Override(ExposureMode.AutomaticHistogram); x.limitMin.Override(-1); x.limitMax.Override(15); x.compensation.Override(.9f); x.adaptationSpeedDarkToLight.Override(1.1f); x.adaptationSpeedLightToDark.Override(1); });
                WoodlandBuilder.Grade(v, 9, 2, 6); v.Add<HDShadowSettings>(x => { x.maxShadowDistance.Override(90); x.cascadeShadowSplitCount.Override(4); }); v.Add<MicroShadowing>(x => x.enable.Override(true));
            }, L);
            Reflection("room", V(4, H / 2, 3), V(8, H, 6), L); Reflection("garden", V(4, 1.5f, 13), V(10, 3, 14), L);
            // sound: the room, the garden, and the quiet past the edge
            var sd = Group("Sound", r); Zone("room", V(4, 1.35f, 3), V(8, 2.7f, 6), 2, sd, ("sunday_room", .8f)); Zone("garden", V(4, 1.5f, 13), V(10, 3, 14.2f), 1, sd, ("sunday_garden", .85f)); Zone("edge", V(4, 2, 24), V(30, 6, 8), 3, sd, ("void", .9f), ("sunday_garden", .18f));
            Emit("wall_clock", V(7.85f, 2.0f, 3.8f), .6f, sd);
            var voices = Point("voices", V(-2.6f, 1.5f, 13.5f), sd);
            var spawn = V(4, .02f, 1.25f); var pc = Player(spawn, 0); var env = Root_(EnvironmentId.Sunday, "Sunday", pc, spawn, 0); env.door = "4712";
            var mem = r.gameObject.AddComponent<SundayMemory>(); mem.draftA = A.gameObject; mem.draftB = B.gameObject; mem.voices = voices; mem.returnTo = Point("returned", V(4, .02f, 16.5f), r, 180); mem.words = words; mem.edgeZ = 20; mem.cake = cake;
            B.gameObject.SetActive(false);
            Lab.End(r, V(4, 1.7f, 10), V(10.4f, 4, 21), .6f);
            var list = EditorBuildSettings.scenes.ToList(); string sp = $"Assets/Scenes/{Scene}.unity"; if (!list.Any(x => x.path == sp)) { list.Add(new EditorBuildSettingsScene(sp, true)); EditorBuildSettings.scenes = list.ToArray(); }
        }
        static void Curtains(Transform g, Vector3 at) { Put("curtain_rod", at, 0, g); Put("curtain_cabin", at + V(-.6f, -1.43f, 0), 0, g); Put("curtain_cabin_b", at + V(.62f, -1.43f, 0), 3, g); }

        [MenuItem("Unwritten Memories/Build/Story/Bake Sunday")]
        public static async void BakeMenu() => Debug.Log(await BakeSunday());
        public static async Task<string> BakeSunday() { EditorSceneManager.OpenScene($"Assets/Scenes/{Scene}.unity"); var B = GameObject.Find("Draft B"); if (B) B.SetActive(true); var o = await ExperimentBuilder.BakeOne(Scene); return o; }

        // ---------------------------------------------------------------- the photographs
        /// Taken at the garden table with stand-in figures, then aged: warm fade, vignette, grain, and every face but hers smeared,
        /// because nobody has decided what they look like. Saved into Resources so the reader can hold them up.
        [MenuItem("Unwritten Memories/Build/Story/Photographs")]
        public static async void PhotosMenu() => Debug.Log(await Photos());
        public static async Task<string> Photos()
        {
            var scene = EditorSceneManager.OpenScene($"Assets/Scenes/{Scene}.unity"); Directory.CreateDirectory(PhotoDir); string o = "";
            var set = new GameObject("photo set").transform; set.position = Vector3.zero; foreach (var n in new[] { "Draft B" }) GameObject.Find(n)?.SetActive(false);
            Mannequin Fig(string kind, Vector3 at, float yaw, string mat, bool sit, float seed) { var m = Lab.Figure(kind, at, yaw, set, mat, 1, -1, seed); if (sit) { var p = MPose.Sit(); for (int i = 0; i < m.joints.Length; i++) if (m.joints[i]) m.joints[i].localRotation = Quaternion.Euler(p.r[i]); m.joints[0].localPosition = m.pelvisRest + p.hip; } return m; }
            async Task Shot(string name, (Mannequin m, bool sharp)[] people, Vector3 from, Vector3 at, float fov)
            {
                const int W = 960, Hh = 640; var rt = new RenderTexture(W, Hh, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var go = new GameObject("photo camera") { hideFlags = HideFlags.HideAndDontSave }; var cam = go.AddComponent<Camera>(); var d = go.AddComponent<HDAdditionalCameraData>(); d.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing; d.hasPersistentHistory = true;
                cam.fieldOfView = fov; cam.nearClipPlane = .05f; cam.farClipPlane = 400; cam.targetTexture = rt; go.transform.position = from; go.transform.rotation = Quaternion.LookRotation(at - from);
                for (int i = 0; i < 60; i++) { cam.Render(); await Task.Delay(12); } var sw = System.Diagnostics.Stopwatch.StartNew(); while (ShaderUtil.anythingCompiling && sw.Elapsed.TotalSeconds < 120) { await Task.Delay(250); } for (int i = 0; i < 40; i++) { cam.Render(); await Task.Delay(12); }
                RenderTexture.active = rt; var t = new Texture2D(W, Hh, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, Hh), 0, 0); RenderTexture.active = null;
                var px = t.GetPixels(); var blur = new System.Collections.Generic.List<(Vector2 c, float r)>();
                foreach (var (m, sharp) in people) { if (sharp) continue; var head = m.joints[3].position + Vector3.up * .06f; var v = cam.WorldToViewportPoint(head); float rad = .2f / (v.z * Mathf.Tan(fov * .5f * Mathf.Deg2Rad) * 2) * Hh; blur.Add((new Vector2(v.x * W, v.y * Hh), rad)); }
                px = Age(px, W, Hh, blur, name.GetHashCode()); t.SetPixels(px); t.Apply(); File.WriteAllBytes($"{PhotoDir}/{name}.png", t.EncodeToPNG()); Object.DestroyImmediate(t); cam.targetTexture = null; Object.DestroyImmediate(go); rt.Release(); Object.DestroyImmediate(rt); o += name + " ";
            }
            foreach (var ch in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude).Where(t => t.name.StartsWith("painted_wooden_chair") && (t.position - V(4, 0, 12.35f)).sqrMagnitude < .1f)) ch.gameObject.SetActive(false);   // the chair in front of the lens
            var claire = Fig("female", V(4, 0, 10.85f), 0, "mannequin_skin", true, .2f); claire.transform.localPosition = V(4, .02f, 10.85f);
            var mum = Fig("female", V(3.35f, 0, 10.45f), 15, "mannequin_old", false, .6f); var dad = Fig("male", V(4.7f, 0, 10.4f), -12, "mannequin_old", false, 1.3f);
            var cam1 = V(4.15f, 1.42f, 14.9f); var look = V(4, 1.02f, 10.8f);
            await Shot("photo_family_a", new[] { (claire, true), (mum, false), (dad, false) }, cam1, look, 38);
            dad.gameObject.SetActive(false); await Shot("photo_family_b", new[] { (claire, true), (mum, false) }, cam1, look, 38);
            Object.DestroyImmediate(set.gameObject); set = new GameObject("photo set").transform;
            var her = Fig("female", V(3.7f, 0, 14.6f), 8, "mannequin_skin", false, .9f); var him = Fig("male", V(4.35f, 0, 14.55f), -6, "mannequin_old", false, 2.1f);
            await Shot("photo_couple", new[] { (her, true), (him, false) }, V(4.1f, 1.55f, 18.4f), V(4, 1.25f, 14.4f), 36);
            Object.DestroyImmediate(set.gameObject); EditorSceneManager.OpenScene(scene.path); AssetDatabase.Refresh(); return "photos: " + o;
        }
        static Color[] Age(Color[] px, int w, int h, System.Collections.Generic.List<(Vector2 c, float r)> blur, int seed)
        {
            var src = (Color[])px.Clone(); var rng = new System.Random(seed);
            foreach (var (c, r) in blur)
            {
                int R = Mathf.CeilToInt(r * 1.5f), k = Mathf.Max(4, Mathf.RoundToInt(r * .55f));
                for (int y = Mathf.Max(0, (int)c.y - R); y < Mathf.Min(h, (int)c.y + R); y++) for (int x = Mathf.Max(0, (int)c.x - R); x < Mathf.Min(w, (int)c.x + R); x++)
                {
                    float d = new Vector2(x - c.x, (y - c.y) * .8f).magnitude / r; if (d > 1.5f) continue; Color s = Color.black; int n = 0;
                    for (int j = -k; j <= k; j += 3) for (int i = -k; i <= k; i += 3) { int xx = Mathf.Clamp(x + i + (j % 2) * 2, 0, w - 1), yy = Mathf.Clamp(y + j + i / 3, 0, h - 1); s += src[yy * w + xx]; n++; }
                    px[y * w + x] = Color.Lerp(px[y * w + x], s / n, Mathf.SmoothStep(1, 0, (d - .7f) / .8f));
                }
            }
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                var c = px[y * w + x]; float l = c.r * .3f + c.g * .59f + c.b * .11f; var sep = new Color(l * 1.07f + .05f, l * .95f + .04f, l * .78f + .03f);
                c = Color.Lerp(c, sep, .5f); c = Color.Lerp(new Color(.09f, .07f, .06f), c, .9f); c = Color.Lerp(c, new Color(.95f, .9f, .78f), .06f);
                float vx = x / (float)w - .5f, vy = y / (float)h - .5f, vig = 1 - Mathf.Clamp01((vx * vx + vy * vy) * 1.5f - .05f) * .55f; float grain = ((float)rng.NextDouble() - .5f) * .07f;
                px[y * w + x] = new Color(c.r * vig + grain, c.g * vig + grain, c.b * vig + grain, 1);
            }
            return px;
        }
    }
}
