using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories.EditorTools
{
    /// Hand-tuned materials: the modelled kit, conifers, layered walls, decals and glass.
    public static class MaterialLibrary
    {
        const string A = "Assets/Art/Authored/", S = "Assets/Art/Surfaces/", L = "Assets/Art/Legacy/Textures/", C = MaterialBuilder.Dir + "Custom/";
        static Texture2D T(string p) { var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (!t) Debug.LogWarning("missing texture " + p); return t; }
        static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

        // name | source (surface, @authored or -) | tint | tiles per metre | smoothness max | metallic | normal strength
        const string Table = @"
paint_door|@enamel_green|BDB8AC|.8|.62|0|1
paint_trim|@enamel_green|A19F96|1|.55|0|1
wood_door|weathered_brown_planks|B9A189|.55|.8|0|1.3
paint_window|@enamel_cream|A8A79C|1.2|.6|0|1
wood_trim|old_wood_floor|B79D82|.8|.75|0|1
paint_steel|@enamel_green|B4BBAE|1.2|.6|0|1
paint_radiator|@enamel_cream|BDB7A4|1.4|.62|0|1
tile_sill|long_white_tiles|C9C4B4|1.4|.95|0|1
porcelain|@porcelain|FFFFFF|.9|1|0|.6
chrome_aged|@steel|E6E6E4|1.6|1.15|1|.5
steel_worn|@steel|BDBBB5|1.3|.9|1|.8
steel_tray|@steel|D8D9D8|2|1.1|1|.4
brass_aged|@steel|C2A066|2|1|1|.6
iron_dark|@steel|4A4744|1.5|.62|1|1
rubber_dark|-|1C1B1A|1|.35|0|0
pipe_old|@enamel_cream|9E9A8A|1.4|.5|0|1
wood_seat|dark_wood|6E4A38|1.5|1|0|.6
enamel_white|@enamel_white|F2F1EA|1.6|1|0|.7
enamel_worn|@enamel_worn|E4E8DC|1.1|.95|0|1
enamel_shade|@enamel_green|6C8A78|1.4|1|0|.6
plastic_red|-|7E2A24|1|.62|0|0
plastic_cream|-|CFC4A4|1|.6|0|0
soap|-|D3C7A0|1|.55|0|0
ceramic_green|@porcelain|5F7565|3|1|0|.4
ceramic_cream|@porcelain|CFC3A6|4|.95|0|.4
bakelite|-|241A15|1|.72|0|0
linen_cream|rough_linen|*CDBFA2|3|.35|0|1.2
linen_white|rough_linen|*D9D4C6|3.4|.35|0|1.1
linen_stained|rough_linen|*B5AB92|3|.3|0|1.2
duvet|cotton_jersey|*8E978C|2.4|.3|0|1
wool_throw|wool_boucle|A68D7C|2.2|.3|0|1.4
blanket_grey|poly_wool_herringbone|8D8A80|2.4|.25|0|1.4
terry|terry_cloth|*A8A28E|2.6|.2|0|1.6
knit_wool|knitted_fleece|A4785E|2|.2|0|1.8
curtain_linen|hessian_230|9A8468|3.4|.25|0|1
curtain_ward|rough_linen|*858878|2.4|.3|0|1
rug|floral_jacquard|D49A84|1|.2|0|1.6
linoleum_top|linoleum_brown|8C7A62|1.6|.85|0|1
paint_cylinder|@enamel_green|2E3A36|1.2|.75|0|1
wood_bench|wood_table_worn|9C8068|1.3|.85|0|1
plaster_chunk|grey_plaster|D8D2C4|1.5|.3|0|1.4
paint_boat|distressed_painted_planks|7F9191|.7|.7|0|1.3
wood_boat|weathered_planks|A79A88|1.2|.6|0|1.2
wood_counter|wood_table_worn|B08E6A|.9|.95|0|1
paint_cabinet|distressed_painted_planks|A9B09C|.8|.6|0|1
bark_log|pine_bark|9C8A78|1.6|.3|0|1.4
wood_cut|raw_wooden_floor_01|B89C78|2.6|.4|0|.8
log_wall|old_wood_floor|D8B994|.7|.6|0|1.6
chinking|rough_plaster_broken|968C7A|.9|.3|0|1.2
shingle|grey_roof_01|8C8A80|.32|.5|0|1.6
cabin_floor|wood_floor_worn|8F8A66|.5|.95|0|1.2
cabin_ceiling|wood_planks|9A8068|.5|.6|0|1.1
cabin_partition|weathered_brown_planks|D9BE9E|.42|.6|0|1.2
cabin_bathtile|square_tiles_03|B9B4A8|.8|1|0|1
deck|wood_planks_grey|A9A198|.5|.6|0|1.4
chimney_stone|rustic_stone_wall|A09888|.45|.5|0|1.8
typewriter_body|@steel|20241F|1.5|.85|0|.6
ticking|-|D6CDB8|1|.25|0|1
paper_edge|-|CFC5A8|1|.18|0|0
bulb_off|-|B9B4A4|1|.85|0|0
tea|-|2A140A|1|.96|0|0
skirting|@enamel_green|5E6E62|1|.6|0|1
tile_wall|long_white_tiles|C6C8B8|.5|1|0|1.3
cast_iron|@steel|2B2B2C|1.8|.6|1|1.2
firebrick|rustic_stone_wall|8A6A54|1.4|.25|0|1.2
charred|pine_bark|2A2422|2.4|.35|0|1.6
felt_grey|knitted_fleece|*6E6C68|3.2|.12|0|.9
sole_tan|-|8A6C4C|1|.35|0|0
fleece_cream|knitted_fleece|*CFC4AE|2.6|.12|0|1.8
leather_brown|dark_wood|7A4A30|.7|.95|0|.25
sole_dark|-|17120F|1|.45|0|0
leather_lining|-|9A7A58|1|.3|0|0
lace|rough_linen|*3A2A20|4|.25|0|1
plush_white|wool_boucle|*D8D3C8|5|.1|0|1.2
plush_cream|wool_boucle|*C9B795|6|.1|0|.9
plush_brown|wool_boucle|*74492C|5|.1|0|1.2
plush_tan|wool_boucle|*B08A5E|6|.1|0|.9
plush_grey|wool_boucle|*8C8984|5|.1|0|1.2
button_black|-|0A0908|1|.92|0|0
wool_blue|knitted_fleece|*33506E|3|.2|0|1.6
doll_skin|cotton_jersey|*D2AB8E|5|.2|0|.6
doll_stocking|cotton_jersey|*D6D0C0|6|.2|0|.8
yarn_hair|wool_boucle|*9A6A2C|6|.15|0|1.6
doll_blush|-|B8685A|1|.15|0|0
enamel_lamp|@enamel_green|5C8472|1.6|1.1|0|.5
walnut|dark_wood|8A6448|1.1|1.15|0|.5
hessian_gold|hessian_230|A88C58|6|.25|0|1
wood_pine|raw_wooden_floor_01|C9A878|.9|.75|0|.7
ski_blue|-|24507C|1|.82|0|0
ski_red|-|8C2A22|1|.82|0|0
ski_yellow|-|C69A30|1|.8|0|0
ski_base|-|1B1B1D|1|.55|0|0
ski_stripe|-|D8D2C2|1|.8|0|0
ski_pole|-|A88C58|1|.7|0|0";

        [MenuItem("Unwritten Memories/Setup/Material library")]
        public static string Build()
        {
            int n = 0;
            foreach (var line in Table.Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0))
            {
                var f = line.Split('|'); float F(int i) => float.Parse(f[i], CultureInfo.InvariantCulture);
                Simple(f[0], f[1], f[2], F(3), F(4), F(5), F(6)); n++;
            }
            Cloth("ticking", L + "template_ticking_albedo.jpg", new Vector2(1.1f, 1.1f));
            foreach (var c in new[] { "curtain_linen", "curtain_ward", "lampshade", "linen_cream", "linen_white", "linen_stained" }) if (c != "lampshade") TwoSided(c);
            foreach (var c in new[] { "duvet", "wool_throw", "blanket_grey", "terry", "knit_wool", "rug", "paper_edge", "plush_white", "plush_cream", "plush_brown", "plush_tan", "plush_grey", "yarn_hair", "felt_grey", "fleece_cream", "leather_brown" }) TwoSided(c);

            Glass("glass_window", new Color(.42f, .46f, .42f, .10f), .95f); Glass("glass_brown", new Color(.16f, .075f, .02f, .80f), .92f); Glass("glass_frosted", new Color(.50f, .54f, .50f, .82f), .55f);
            var gd = Glass("glass_dirty", Color.white, 1f); gd.SetTexture("_BaseColorMap", T(A + "glassdirt_BaseColor.png")); gd.SetTexture("_MaskMap", T(A + "glassdirt_Mask.png")); gd.SetFloat("_SmoothnessRemapMax", 1); Done(gd);

            var mir = Simple("mirror_old", "@mirror", "FFFFFF", 1, 1, 1, .4f); mir.SetTextureScale("_BaseColorMap", new Vector2(1 / .46f, 1 / .66f)); mir.SetTextureOffset("_BaseColorMap", new Vector2(.5f, 0)); Done(mir);
            // everything that has lain outside wears the snow of the foliage shader
            foreach (var rn in new[] { "tree_stump_01", "tree_stump_02", "rock_moss_set_01", "rock_moss_set_02", "boulder_01", "boulder_02", "namaqualand_boulder_02", "dry_branches_medium_01", "dead_tree_trunk", "dead_tree_trunk_02", "stone_01" }) { var k = MaterialBuilder.Find(rn); if (!k) continue; k.shader = Shader.Find("Unwritten/Foliage"); k.SetColor("_BaseColor", new Color(.50f, .52f, .56f)); k.SetFloat("_Anisotropy", -1); k.DisableKeyword("_WIND_HEIGHT"); Done(k); }   // -1: no wind moves it
            Cabin(); Refinement(); Home();
            Emissive("bulb_warm", new Color(1f, .62f, .32f), 260); Emissive("bulb_cold", new Color(.80f, .93f, .86f), 900); Emissive("opal_glass", new Color(1f, .83f, .60f), 24); Emissive("opal_glass_off", Color.white, 0); Emissive("fire", new Color(1f, .36f, .10f), 46);
            var sh = Simple("lampshade", "hessian_230", "D9B98A", 5, .2f, 0, .8f); sh.SetColor("_EmissiveColor", new Color(1f, .56f, .26f) * 13); sh.SetTexture("_EmissiveColorMap", T(S + "hessian_230_BaseColor.jpg")); TwoSided("lampshade"); Done(sh);
            Simple("void_black", "-", "040404", 1, 0, 0, 0); Emissive("tube_cold", new Color(.86f, .95f, 1f), 2600); Simple("tube_dead", "-", "B9B8AE", 1, .7f, 0, 0);
            Simple("lampshade_trim", "-", "6B4A33", 1, .3f, 0, 0);

            foreach (var p in new[] { "Fir", "FirYoung", "FirTiny" }) { Leaf(p + "_cards", p); Leaf(p + "_billboard", p); }
            foreach (var n2 in new[] { "fir_sapling_branches", "fir_sapling_medium_branches", "fir_tree_01_bark", "fir_tree_01_trunk_a", "fir_tree_01_trunk_b" }) Bend(MaterialBuilder.Find(n2), false);
            foreach (var n3 in new[] { "fir_tree_01_bark", "fir_tree_01_trunk_a", "fir_tree_01_trunk_b" }) { var m = MaterialBuilder.Find(n3); m.SetTexture("_BaseColorMap", T(S + "pine_bark_BaseColor.jpg")); m.SetTexture("_NormalMap", T(S + "pine_bark_Normal.jpg")); m.SetTexture("_MaskMap", T(S + "pine_bark_Mask.png")); m.SetColor("_BaseColor", new Color(.46f, .44f, .42f)); m.SetFloat("_NormalScale", 1.6f); m.SetFloat("_SmoothnessRemapMax", .4f); m.SetFloat("_UVBase", 5); m.SetFloat("_TexWorldScale", .85f); m.SetFloat("_ObjectSpaceUVMapping", 1); m.SetFloat("_DoubleSidedEnable", 1); Done(m); m.EnableKeyword("_MAPPING_TRIPLANAR"); EditorUtility.SetDirty(m); }
            foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { MaterialBuilder.Dir + "Models" }))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
                if (new[] { "fern", "grass_medium", "shrub", "nettle", "weed_plant" }.Any(m.name.StartsWith)) Bend(m, true);
            }

            foreach (var d in new[] { "dust", "floor_stain", "soot", "streaks", "water_stain" }) Decal(d);
            AssetDatabase.SaveAssets(); return n + " table materials";
        }

        static Material New(string name, string shader = "HDRP/Lit") { var m = MaterialBuilder.Get(C + name + ".mat"); m.shader = Shader.Find(shader); m.enableInstancing = true; return m; }
        static void Done(Material m) { HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); }

        // A * before the tint neutralises a strongly coloured scan (blue towel, pink jersey): colour comes from the tint alone.
        static Material Simple(string name, string src, string tint, float tile, float smooth, float metal, float normal)
        {
            var m = New(name); bool flat = tint[0] == '*'; m.SetColor("_BaseColor", Hex(tint.TrimStart('*')));
            if (src == "-") { m.SetTexture("_BaseColorMap", null); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); Done(m); return m; }
            string p = src[0] == '@' ? A + src[1..] : S + src; string ext = src[0] == '@' ? ".png" : ".jpg";
            m.SetTexture("_BaseColorMap", flat ? null : T(p + "_BaseColor" + ext)); m.SetTexture("_NormalMap", T(p + "_Normal" + ext)); m.SetTexture("_MaskMap", T(p + "_Mask.png"));
            m.SetFloat("_NormalScale", normal); m.SetFloat("_SmoothnessRemapMin", Mathf.Max(0, smooth - 1)); m.SetFloat("_SmoothnessRemapMax", Mathf.Min(1, smooth)); m.SetFloat("_MetallicRemapMin", 0); m.SetFloat("_MetallicRemapMax", metal); m.SetFloat("_AORemapMin", 0); m.SetFloat("_AORemapMax", 1);
            m.SetTextureScale("_BaseColorMap", Vector2.one * tile); Done(m); return m;
        }
        static void TwoSided(string name) { var m = MaterialBuilder.Find(name); m.SetFloat("_DoubleSidedEnable", 1); m.SetFloat("_DoubleSidedNormalMode", 1); m.doubleSidedGI = true; Done(m); }
        static void Cloth(string name, string tex, Vector2 scale) { var m = New(name); m.SetColor("_BaseColor", new Color(.72f, .68f, .58f)); m.SetTexture("_BaseColorMap", T(tex)); m.SetTextureScale("_BaseColorMap", scale); m.SetTexture("_NormalMap", T(S + "rough_linen_Normal.jpg")); m.SetFloat("_NormalScale", .8f); m.SetFloat("_Smoothness", .2f); Done(m); }
        static Material Paper(string name, string tex) { var m = New(name); m.SetColor("_BaseColor", new Color(.86f, .84f, .78f)); m.SetTexture("_BaseColorMap", T(tex)); m.SetFloat("_Smoothness", .2f); m.SetFloat("_DoubleSidedEnable", 1); m.doubleSidedGI = true; Done(m); return m; }
        static Material Glass(string name, Color c, float smooth) { var m = New(name); MaterialBuilder.Glass(m, c.a); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_DoubleSidedEnable", 1); m.SetFloat("_TransparentSortPriority", 0); Done(m); m.SetShaderPassEnabled("ShadowCaster", false); EditorUtility.SetDirty(m); return m; }
        static void Emissive(string name, Color c, float nits) { var m = New(name); m.SetColor("_BaseColor", new Color(.8f, .78f, .72f)); m.SetFloat("_Smoothness", .8f); m.SetColor("_EmissiveColor", c.linear * nits); m.SetFloat("_AlbedoAffectEmissive", 0); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; Done(m); }

        static void Leaf(string name, string prefix)
        {
            var m = New(name, "Unwritten/Foliage"); string p = "Assets/Art/Models/Conifers/" + name; m.SetTexture("_BaseColorMap", T(p + "_BaseColor.png")); m.SetTexture("_NormalMap", T(p + "_Normal.png"));
            m.SetColor("_BaseColor", new Color(.62f, .68f, .58f)); m.SetFloat("_NormalScale", .9f); m.SetFloat("_Smoothness", .38f); m.SetFloat("_AlphaCutoffEnable", 1); m.SetFloat("_AlphaCutoff", name.EndsWith("billboard") ? .46f : .5f); Translucent(m); Crown(m, prefix == "Fir" ? 2.7f : prefix == "FirYoung" ? 1.5f : .5f);
        }
        static void Bend(Material m, bool height)
        {
            if (!m) return; m.shader = Shader.Find("Unwritten/Foliage"); if (height) m.EnableKeyword("_WIND_HEIGHT"); else m.DisableKeyword("_WIND_HEIGHT");
            if (height || m.name.EndsWith("branches")) { m.SetFloat("_AlphaCutoffEnable", 1); m.SetFloat("_AlphaCutoff", .5f); m.SetColor("_BaseColor", new Color(.66f, .68f, .60f)); Translucent(m);  Crown(m, height ? 0 : .8f); } else Done(m);
        }
        static void Crown(Material m, float r) { m.SetFloat("_Anisotropy", r * .1f); if (m.name.EndsWith("billboard")) m.SetColor("_BaseColor", new Color(.44f, .48f, .45f)); EditorUtility.SetDirty(m); }
        static void Translucent(Material m)
        {
            m.SetFloat("_DoubleSidedEnable", 1); m.SetFloat("_DoubleSidedNormalMode", 0); m.doubleSidedGI = true; m.SetFloat("_MaterialID", 5); m.SetFloat("_TransmissionEnable", 1); m.SetFloat("_Thickness", .35f); m.SetFloat("_TransmissionMask", .6f);
            var d = Diffusion(); HDMaterial.SetDiffusionProfile(m, d); Done(m); m.SetShaderPassEnabled("MotionVectors", true);
        }
        static DiffusionProfileSettings Diffusion()
        {
            var g = AssetDatabase.FindAssets("t:DiffusionProfileSettings Foliage"); return g.Length > 0 ? AssetDatabase.LoadAssetAtPath<DiffusionProfileSettings>(AssetDatabase.GUIDToAssetPath(g[0])) : null;
        }

        const string Y = "Assets/Art/Story/";
        static void Cabin()
        {
            foreach (var n in new[] { "map_porsanger", "calendar", "drawing_window", "drawing_family", "drawing_snowman", "drawing_forest", "gift_tag", "dial_cream", "dial_white" }) Paper(n, Y + n + ".jpg");
            Simple("snow", "snow_02", "D3DDEC", .45f, .42f, 0, 1.2f); Simple("snow_packed", "snow_02", "A9B4C6", .8f, .6f, 0, 1.1f); var ice = Simple("ice", "snow_02", "5E6F7E", .16f, .9f, 0, .5f); ice.SetFloat("_SmoothnessRemapMin", .45f); Done(ice);
            Simple("lake_black", "-", "010203", 1, .2f, 0, 0); Simple("concrete_floor", "concrete_floor_worn_001", "8E8C88", .5f, .6f, 0, 1); Simple("plank_red", "distressed_painted_planks", "7C3C32", .5f, .4f, 0, 1.3f); Simple("plank_wall", "weathered_planks", "A89A88", .5f, .4f, 0, 1.2f); Simple("wall_pale", "wood_planks", "C2B8A4", .5f, .45f, 0, 1.1f); Simple("wall_blue", "wood_planks", "8FA0A6", .5f, .45f, 0, 1.1f);
            foreach (var (n, c) in new[] { ("gift_red", "7A1F1E"), ("gift_green", "28452F"), ("gift_gold", "A88A4A"), ("gift_blue", "2D4460") }) Simple(n, "-", c, 1, .55f, 0, 0); Simple("wool_red", "knitted_fleece", "*8A2A26", 2.4f, .2f, 0, 1.8f); Simple("carrot", "-", "B8561C", 1, .4f, 0, 0); Simple("coal", "-", "0C0C0D", 1, .3f, 0, 0); Simple("candle_wax", "-", "D8CDB4", 1, .5f, 0, 0);
            foreach (var (n, c, v) in new[] { ("fairy_light", new Color(1f, .60f, .26f), 90f), ("paper_star", new Color(1f, .46f, .22f), 7f), ("led_green", new Color(.25f, 1f, .55f), 26f), ("flame", new Color(1f, .62f, .25f), 150f) }) { Emissive(n, c, v); }
            var off = Simple("led_back", "-", "050806", 1, .9f, 0, 0); var mv = New("mirror_forest", "HDRP/Unlit"); mv.SetTexture("_UnlitColorMap", T(Y + "mirror_forest.jpg")); mv.SetColor("_UnlitColor", Color.white * 3f); Done(mv);
            foreach (var (n, refl) in new[] { ("aurora", false), ("aurora_water", true) }) { var m = New(n, "Unwritten/Aurora"); m.SetFloat("_Strength", refl ? 1.6f : 1.5f); m.SetFloat("_Ripple", .05f); m.SetFloat("_Reflected", refl ? 1 : 0); if (refl) m.EnableKeyword("_REFLECTED"); else m.DisableKeyword("_REFLECTED"); m.renderQueue = -1; EditorUtility.SetDirty(m); }
            var fp = MaterialBuilder.Get(C + "print_boot.mat"); fp.shader = Shader.Find("HDRP/Decal"); fp.SetTexture("_BaseColorMap", T(Y + "print_BaseColor.png")); fp.SetTexture("_NormalMap", T(Y + "print_Normal.png")); fp.SetFloat("_AffectAlbedo", 1); fp.SetFloat("_AffectNormal", 1); fp.SetFloat("_AffectSmoothness", 1); fp.SetFloat("_AffectMetal", 0); fp.SetFloat("_AffectAO", 0); fp.SetFloat("_Smoothness", .5f); fp.SetFloat("_NormalBlendSrc", 0); HDMaterial.ValidateMaterial(fp); EditorUtility.SetDirty(fp);
            var fl = New("snowflake"); HDMaterial.SetSurfaceType(fl, true); fl.SetFloat("_BlendMode", 0); fl.SetTexture("_BaseColorMap", T(Y + "flake.png")); fl.SetColor("_BaseColor", new Color(.85f, .9f, 1f, .75f)); fl.SetFloat("_Smoothness", 0); fl.SetFloat("_DoubleSidedEnable", 1); Done(fl); fl.SetShaderPassEnabled("ShadowCaster", false);
        }

        /// U004-R1: the stove, the toys, the tube, what lies on the snow.
        static void Refinement()
        {
            Glass("glass_stove", new Color(.10f, .045f, .015f, .34f), .9f); Emissive("ember", new Color(1f, .24f, .05f), 34); Emissive("flame_low", new Color(1f, .42f, .12f), 60); TwoSided("flame_low"); Emissive("tube_garage", new Color(.80f, .91f, 1f), 75);
            foreach (var (n, t) in new[] { ("doll_dress", "print_cotton"), ("wool_plaid", "plaid_wool") }) { var m = Simple(n, n == "doll_dress" ? "cotton_jersey" : "poly_wool_herringbone", "E6E2DA", 4.2f, .2f, 0, 1); m.SetTexture("_BaseColorMap", T(Y + t + ".jpg")); Done(m); TwoSided(n); }
            var s = MaterialBuilder.Get(C + "tendril.mat"); s.shader = Shader.Find("HDRP/Decal"); s.SetTexture("_BaseColorMap", T(Y + "tendril.png")); s.SetColor("_BaseColor", Color.white); s.SetFloat("_AffectAlbedo", 1); s.SetFloat("_AffectNormal", 0); s.SetFloat("_AffectSmoothness", 1); s.SetFloat("_AffectMetal", 0); s.SetFloat("_AffectAO", 0); s.SetFloat("_Smoothness", .05f); s.SetFloat("_DrawOrder", 5); s.enableInstancing = true; HDMaterial.ValidateMaterial(s); EditorUtility.SetDirty(s);
            var mf = MaterialBuilder.Find("mirror_forest"); mf.SetTexture("_UnlitColorMap", null); mf.SetColor("_UnlitColor", new Color(.002f, .003f, .003f)); Done(mf);   // the picture is live: until it is, the glass is dark
        }

        /// U004-R2: the colours of a home (cream, sage, Nordic red), woven textiles, and what a closed-up house gathers.
        static void Home()
        {
            const string H = "Assets/Art/Home/";
            Simple("paint_door_cream", "@enamel_cream", "E2D9C4", 1, .5f, 0, .35f); Simple("paint_door_sage", "@enamel_green", "A9B49E", 1, .5f, 0, .35f); Simple("paint_door_red", "@enamel_cream", "8A2F27", 1, .45f, 0, .35f); Simple("paint_door_blue", "@enamel_cream", "5E7182", 1, .45f, 0, .35f);
            Simple("wall_cream", "wood_planks", "D3C7AC", .5f, .45f, 0, 1.0f); Simple("wall_sage", "wood_planks", "98A68E", .5f, .45f, 0, 1.0f); Simple("wall_red", "wood_planks", "8C3A30", .5f, .4f, 0, 1.0f);
            Simple("wood_dark", "dark_wood", "6A4A36", 1, .45f, 0, 1); Simple("wood_light", "raw_wooden_floor_01", "D8BC94", 1, .45f, 0, 1); Simple("brass_knob", "@steel", "B8954E", 1, .75f, 1, .2f);
            Simple("plastic_blue", "-", "3D6A8E", 1, .55f, 0, 0); Simple("plastic_green", "-", "5E8C6A", 1, .55f, 0, 0); Simple("plastic_white", "-", "E6E2D8", 1, .55f, 0, 0); Simple("bristle", "-", "EDEAE0", 1, .2f, 0, 0); var np = Simple("newsprint", "-", "FFFFFF", 1, .15f, 0, 0); np.SetTexture("_BaseColorMap", T(H + "newsprint.png")); Done(np); Simple("china_white", "@porcelain", "F0EDE4", 1, .85f, 0, .2f); Simple("cutlery", "@steel", "D6D6D2", 1, .8f, 1, .2f); Simple("wicker", "hessian_230", "B08C58", 2.5f, .25f, 0, 1.4f); Simple("cardboard", "-", "A8865A", 1, .2f, 0, 0); Simple("fly_body", "-", "080807", 1, .7f, 0, 0);
            foreach (var (n, t, tile) in new[] { ("runner_rag", "runner_rag", 1f), ("rug_rag", "rug_rag", 1f), ("cushion_red", "cushion_weave", 2f), ("cushion_sage", "cushion_sage", 2f) }) { var m = Simple(n, "-", "FFFFFF", 1, .18f, 0, 0); m.SetTexture("_BaseColorMap", T(H + t + ".png")); m.SetTextureScale("_BaseColorMap", Vector2.one * tile); m.SetTexture("_NormalMap", T(S + "rough_linen_Normal.jpg")); m.SetFloat("_NormalScale", .9f); Done(m); TwoSided(n); }
            foreach (var w in new[] { "cobweb_a", "cobweb_b" }) { var m = New(w); HDMaterial.SetSurfaceType(m, true); m.SetFloat("_BlendMode", 0); m.SetTexture("_BaseColorMap", T(H + w + ".png")); m.SetColor("_BaseColor", new Color(.75f, .75f, .72f, .55f)); m.SetFloat("_Smoothness", .3f); m.SetFloat("_DoubleSidedEnable", 1); Done(m); m.SetShaderPassEnabled("ShadowCaster", false); }
            var d = New("dust_mote"); HDMaterial.SetSurfaceType(d, true); d.SetFloat("_BlendMode", 1); d.SetTexture("_BaseColorMap", T(H + "dust_mote.png")); d.SetColor("_BaseColor", new Color(1f, .95f, .86f, .5f)); d.SetFloat("_Smoothness", 0); d.SetFloat("_DoubleSidedEnable", 1); Done(d); d.SetShaderPassEnabled("ShadowCaster", false);
            var sr = New("shade_rise", "HDRP/Unlit"); HDMaterial.SetSurfaceType(sr, true); sr.SetTexture("_UnlitColorMap", T("Assets/Resources/Journal/shade_rise.png")); sr.SetColor("_UnlitColor", new Color(0, 0, 0, .92f)); sr.SetFloat("_DoubleSidedEnable", 1); Done(sr);
        }
        static void Decal(string d)
        {
            var m = MaterialBuilder.Get(C + "decal_" + d + ".mat"); m.shader = Shader.Find("HDRP/Decal"); m.SetTexture("_BaseColorMap", T(L + $"template_decal_{d}.png")); m.SetFloat("_AffectAlbedo", 1); m.SetFloat("_AffectSmoothness", 1); m.SetFloat("_AffectMetal", 0); m.SetFloat("_AffectAO", 0);
            if (d == "brick") { m.SetTexture("_NormalMap", T(L + "template_decal_brick_normal.png")); m.SetFloat("_AffectNormal", 1); } else m.SetFloat("_AffectNormal", 0);
            m.SetFloat("_Smoothness", d is "water_stain" or "ceiling_leak" or "floor_stain" ? .55f : .15f); m.enableInstancing = true; HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m);
        }
    }
}
