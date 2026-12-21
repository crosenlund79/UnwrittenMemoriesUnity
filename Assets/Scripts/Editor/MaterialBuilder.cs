using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories.EditorTools
{
    /// Builds HDRP/Lit materials from Assets/Art/materials.json and remaps every imported model to them.
    public static class MaterialBuilder
    {
        [Serializable] class Item { public string asset, name, dir, mode, color, normal, mask; public float[] factor; public float rough = 1, metal; public bool glass, alpha, surface; }
        [Serializable] class Root { public Item[] items; }
        public const string Dir = "Assets/Art/Materials/";
        static readonly Shader Lit = Shader.Find("HDRP/Lit");

        public static Material Get(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)); var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Lit); AssetDatabase.CreateAsset(m, path); }
            return m;
        }
        static Texture2D T(string p) => AssetDatabase.LoadAssetAtPath<Texture2D>(p);

        [MenuItem("Unwritten Memories/Setup/Materials")]
        public static string Build()
        {
            var r = JsonUtility.FromJson<Root>(File.ReadAllText("Assets/Art/materials.json")); int n = 0;
            AssetDatabase.StartAssetEditing();
            try { foreach (var i in r.items) { One(i); n++; } } finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.SaveAssets();
            return n + " materials, " + Remap() + " models remapped";
        }

        static void One(Item i)
        {
            string d = "Assets/" + i.dir.Replace("Assets/", "") + "/"; var m = Get((i.surface ? Dir + "Surfaces/" : Dir + "Models/") + i.name + ".mat"); m.shader = Lit;
            if (!string.IsNullOrEmpty(i.color)) m.SetTexture("_BaseColorMap", T(d + i.color));
            if (!string.IsNullOrEmpty(i.normal)) { m.SetTexture("_NormalMap", T(d + i.normal)); m.SetFloat("_NormalScale", 1); }
            if (!string.IsNullOrEmpty(i.mask)) { m.SetTexture("_MaskMap", T(d + i.mask)); m.SetFloat("_SmoothnessRemapMin", 0); m.SetFloat("_SmoothnessRemapMax", .92f); m.SetFloat("_AORemapMin", 0); m.SetFloat("_AORemapMax", 1); }
            else { m.SetFloat("_Smoothness", 1 - i.rough); m.SetFloat("_Metallic", i.metal); }
            if (i.factor != null && i.factor.Length == 4) m.SetColor("_BaseColor", new Color(i.factor[0], i.factor[1], i.factor[2], 1).gamma);
            bool foliage = i.mode != "OPAQUE" && new[] { "fern", "grass", "shrub", "nettle", "weed", "moss_01", "potted" }.Any(i.asset.StartsWith);
            if (i.glass || i.name.Contains("_glass")) Glass(m);
            else if (i.alpha)
            {
                m.SetFloat("_AlphaCutoffEnable", 1); m.SetFloat("_AlphaCutoff", foliage ? .35f : .5f);
                if (foliage) { m.SetFloat("_DoubleSidedEnable", 1); m.doubleSidedGI = true; }
            }
            m.enableInstancing = true; HDMaterial.ValidateMaterial(m); EditorUtility.SetDirty(m);
        }

        public static void Glass(Material m, float alpha = .12f)
        {
            HDMaterial.SetSurfaceType(m, true); m.SetFloat("_BlendMode", 0); m.SetFloat("_EnableBlendModePreserveSpecularLighting", 1);
            m.SetTexture("_BaseColorMap", null); m.SetColor("_BaseColor", new Color(.5f, .55f, .52f, alpha)); m.SetTexture("_MaskMap", null);
            m.SetFloat("_Smoothness", .93f); m.SetFloat("_Metallic", 0); m.SetFloat("_TransparentDepthPrepassEnable", 0);
        }

        public static Material Find(string name)
        {
            foreach (var sub in new[] { "Models/", "Surfaces/", "Custom/" }) { var m = AssetDatabase.LoadAssetAtPath<Material>(Dir + sub + name + ".mat"); if (m) return m; }
            return null;
        }

        public static int Remap()
        {
            int c = 0;
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art/Models", "Assets/Art/Kit" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(g); var imp = (ModelImporter)AssetImporter.GetAtPath(p); bool dirty = false;
                foreach (var m in AssetDatabase.LoadAllAssetsAtPath(p).OfType<Material>().Select(x => x.name).Concat(Names(p)).Distinct().ToList())
                {
                    string n = System.Text.RegularExpressions.Regex.Replace(m, @"\.\d{3}$", ""); if (n == "fir_tree_01_trunk_c") n = "fir_tree_01_trunk_b";
                    var t = Find(n) ?? Find(m); if (!t) { Debug.LogWarning($"{p}: no material {n}"); continue; }
                    var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), m);
                    if (imp.GetExternalObjectMap().TryGetValue(id, out var cur) && cur == t) continue;
                    imp.AddRemap(id, t); dirty = true;
                }
                if (dirty) { imp.SaveAndReimport(); c++; }
            }
            return c;
        }
        static IEnumerable<string> Names(string p) => ((ModelImporter)AssetImporter.GetAtPath(p)).GetExternalObjectMap().Keys.Where(k => k.type == typeof(Material)).Select(k => k.name);
    }
}
