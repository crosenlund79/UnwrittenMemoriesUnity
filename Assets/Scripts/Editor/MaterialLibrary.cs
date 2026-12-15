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
tile_wall|long_white_tiles|C6C8B8|.5|1|0|1.3";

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
            foreach (var c in new[] { "duvet", "wool_throw", "blanket_grey", "terry", "knit_wool", "rug", "paper_edge" }) TwoSided(c);

            Glass("glass_window", new Color(.42f, .46f, .42f, .10f), .95f); Glass("glass_brown", new Color(.16f, .075f, .02f, .80f), .92f); Glass("glass_frosted", new Color(.50f, .54f, .50f, .82f), .55f);
            var gd = Glass("glass_dirty", Color.white, 1f); gd.SetTexture("_BaseColorMap", T(A + "glassdirt_BaseColor.png")); gd.SetTexture("_MaskMap", T(A + "glassdirt_Mask.png")); gd.SetFloat("_SmoothnessRemapMax", 1); Done(gd);

            var mir = Simple("mirror_old", "@mirror", "FFFFFF", 1, 1, 1, .4f); mir.SetTextureScale("_BaseColorMap", new Vector2(1 / .46f, 1 / .66f)); mir.SetTextureOffset("_BaseColorMap", new Vector2(.5f, 0)); Done(mir);
            var mc = Simple("mirror_claire", "@mirror", "FFFFFF", 1, .955f, 1, .25f); mc.SetTextureScale("_BaseColorMap", new Vector2(1 / .46f, 1 / .66f)); mc.SetTextureOffset("_BaseColorMap", new Vector2(.5f, 0)); Done(mc);
            foreach (var (nm, c, sm) in new[] { ("skin_claire", "B48E78", .38f), ("hair_claire", "1E1512", .5f), ("eye_claire", "2A1C18", .6f), ("lip_claire", "85524A", .4f) }) { var k = New(nm, "HDRP/Lit"); ColorUtility.TryParseHtmlString("#" + c, out var q); k.SetColor("_BaseColor", q); k.SetFloat("_Smoothness", sm); k.SetFloat("_Metallic", 0); Done(k); }
            foreach (var rn in new[] { "root_cluster_01", "root_cluster_02", "single_root", "pine_roots_a", "pine_roots_b", "tree_stump_01", "tree_stump_02" }) { var k = MaterialBuilder.Find(rn); if (k) { k.SetColor("_BaseColor", new Color(.50f, .56f, .58f)); EditorUtility.SetDirty(k); } }
            Emissive("bulb_warm", new Color(1f, .62f, .32f), 1500); Emissive("bulb_cold", new Color(.80f, .93f, .86f), 900); Emissive("opal_glass", new Color(1f, .83f, .60f), 130); Emissive("opal_glass_off", Color.white, 0); Emissive("fire", new Color(1f, .36f, .10f), 160);
            var sh = Simple("lampshade", "hessian_230", "D9B98A", 5, .2f, 0, .8f); sh.SetColor("_EmissiveColor", new Color(1f, .56f, .26f) * 95); sh.SetTexture("_EmissiveColorMap", T(S + "hessian_230_BaseColor.jpg")); TwoSided("lampshade"); Done(sh);
            Simple("void_black", "-", "040404", 1, 0, 0, 0); Emissive("tube_cold", new Color(.86f, .95f, 1f), 2600); Simple("tube_dead", "-", "B9B8AE", 1, .7f, 0, 0);
            foreach (var v in new[] { "lake", "forest" }) { var m = New("view_" + v, "HDRP/Unlit"); m.SetTexture("_UnlitColorMap", T(A + $"view_{v}.jpg")); m.SetColor("_UnlitColor", Color.white * 2.2f); HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m); }
            Simple("lampshade_trim", "-", "6B4A33", 1, .3f, 0, 0);

            for (int i = 0; i < 3; i++) Paper("paper_typed" + (i == 0 ? "" : "_" + i), A + $"page_{i}.jpg");
            Paper("paper_notes", A + "note.jpg"); Paper("paper_record", L + "template_record_albedo.png"); Paper("paper_manuscript", L + "template_manuscript.png"); Paper("map_claire", A + "map_claire.jpg");
            foreach (var g in AssetDatabase.FindAssets("sign_ t:Texture2D", new[] { "Assets/Art/Authored" })) { string p = AssetDatabase.GUIDToAssetPath(g); var m = Paper(System.IO.Path.GetFileNameWithoutExtension(p), p); m.SetFloat("_Smoothness", .62f); Done(m); }
            Simple("sign_enamel", "@enamel_cream", "FFFFFF", 2.6f, .9f, 0, .6f);

            foreach (var p in new[] { "Fir", "FirYoung", "FirTiny" }) { Leaf(p + "_cards", p); Leaf(p + "_billboard", p); }
            foreach (var n2 in new[] { "fir_sapling_branches", "fir_sapling_medium_branches", "fir_tree_01_bark", "fir_tree_01_trunk_a", "fir_tree_01_trunk_b" }) Bend(MaterialBuilder.Find(n2), false);
            foreach (var n3 in new[] { "fir_tree_01_bark", "fir_tree_01_trunk_a", "fir_tree_01_trunk_b" }) { var m = MaterialBuilder.Find(n3); m.SetTexture("_BaseColorMap", T(S + "pine_bark_BaseColor.jpg")); m.SetTexture("_NormalMap", T(S + "pine_bark_Normal.jpg")); m.SetTexture("_MaskMap", T(S + "pine_bark_Mask.png")); m.SetColor("_BaseColor", new Color(.46f, .44f, .42f)); m.SetFloat("_NormalScale", 1.6f); m.SetFloat("_SmoothnessRemapMax", .4f); m.SetFloat("_UVBase", 5); m.SetFloat("_TexWorldScale", .85f); m.SetFloat("_ObjectSpaceUVMapping", 1); m.SetFloat("_DoubleSidedEnable", 1); Done(m); m.EnableKeyword("_MAPPING_TRIPLANAR"); EditorUtility.SetDirty(m); }
            foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { MaterialBuilder.Dir + "Models" }))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
                if (new[] { "fern", "grass_medium", "shrub", "nettle", "weed_plant" }.Any(m.name.StartsWith)) Bend(m, true);
            }

            Wall("wall_ward", "painted_plaster_wall", "B8B9A4", "rough_plaster_broken", "B7AE9C", "grey_plaster", "6F6A52", .5f, .5f);
            Wall("wall_dado", "painted_plaster_wall", "69766B", "damaged_plaster", "A79C8C", "grey_plaster", "4A4B38", .5f, .62f);
            Wall("wall_tile", "long_white_tiles", "C3C8B8", "rough_plaster_broken", "8F8674", "grey_plaster_02", "5A5038", .5f, 1f);
            Wall("ceiling_ward", "white_rough_plaster", "BDB9AC", "damaged_plaster", "9C9484", "grey_plaster_02", "6B5A3C", .4f, .12f);
            Wall("floor_lino", "linoleum_brown", "6E7A66", "dirty_concrete", "8C8880", "worn_tile_floor", "5C564A", .6f, .95f);
            Wall("floor_tile", "floor_tiles_06", "A9A79C", "dirty_concrete", "85817A", "mud_forest", "5A5040", .55f, 1.05f);
            Wall("floor_bath", "worn_tile_floor", "B5B2A4", "dirty_concrete", "85817A", "mud_forest", "5A5040", .8f, 1.05f);

            foreach (var d in new[] { "brick", "ceiling_leak", "drag_marks", "dust", "floor_stain", "footprints", "mould", "soot", "streaks", "water_stain" }) Decal(d);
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

        /// Paint over broken plaster over damp. Vertex colour R = paint loss, G = damp: .5 follows the mask, 0 hides, 1 covers.
        static void Wall(string name, string paint, string pt, string broken, string bt, string damp, string dt, float tile, float smooth)
        {
            var m = New(name, "HDRP/LayeredLit"); m.SetFloat("_LayerCount", 3); m.SetFloat("_VertexColorMode", 2); m.SetTexture("_LayerMaskMap", T(A + "wall_Mask.png")); m.SetTextureScale("_LayerMaskMap", Vector2.one * .37f); m.SetFloat("_UVBlendMask", 0);
            void Layer(int i, string s, string tint, float t, float sm, float nrm)
            {
                m.SetTexture("_BaseColorMap" + i, T(S + s + "_BaseColor.jpg")); m.SetTexture("_NormalMap" + i, T(S + s + "_Normal.jpg")); m.SetTexture("_MaskMap" + i, T(S + s + "_Mask.png")); m.SetColor("_BaseColor" + i, Hex(tint)); m.SetTextureScale("_BaseColorMap" + i, Vector2.one * t);
                m.SetFloat("_NormalScale" + i, nrm); m.SetFloat("_SmoothnessRemapMin" + i, Mathf.Max(0, sm - 1)); m.SetFloat("_SmoothnessRemapMax" + i, Mathf.Min(1, sm)); m.SetFloat("_AORemapMin" + i, 0); m.SetFloat("_AORemapMax" + i, 1); m.SetFloat("_MetallicRemapMax" + i, 0);
            }
            Layer(0, paint, pt, tile, smooth, 1.2f); Layer(1, broken, bt, tile * .9f, .3f, 1.8f); Layer(2, damp, dt, tile * .7f, .62f, .8f); Done(m);
        }

        static void Decal(string d)
        {
            var m = MaterialBuilder.Get(C + "decal_" + d + ".mat"); m.shader = Shader.Find("HDRP/Decal"); m.SetTexture("_BaseColorMap", T(L + $"template_decal_{d}.png")); m.SetFloat("_AffectAlbedo", 1); m.SetFloat("_AffectSmoothness", 1); m.SetFloat("_AffectMetal", 0); m.SetFloat("_AffectAO", 0);
            if (d == "brick") { m.SetTexture("_NormalMap", T(L + "template_decal_brick_normal.png")); m.SetFloat("_AffectNormal", 1); } else m.SetFloat("_AffectNormal", 0);
            m.SetFloat("_Smoothness", d is "water_stain" or "ceiling_leak" or "floor_stain" ? .55f : .15f); m.enableInstancing = true; HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m);
        }
    }
}
