using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories.EditorTools
{
    /// Review stills from any point in the open scene, after exposure, fog history and TAA have settled.
    public static class Shots
    {
        /// list: "name x y z  tx ty tz fov; ..." in world space
        public static async Task<string> Take(string list, int frames = 48, int w = 1600, int h = 900, string dir = "Screenshots/wip")
        {
            Directory.CreateDirectory(dir); var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); string o = "";
            foreach (var raw in list.Split(';'))
            {
                var f = raw.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries); if (f.Length < 7) continue; float F(int i) => float.Parse(f[i], System.Globalization.CultureInfo.InvariantCulture);
                var g = new GameObject("shot") { hideFlags = HideFlags.HideAndDontSave }; var c = g.AddComponent<Camera>(); var d = g.AddComponent<HDAdditionalCameraData>(); d.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing; d.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.High; d.taaSharpenStrength = .45f; d.dithering = true; d.hasPersistentHistory = true;
                c.nearClipPlane = .05f; c.farClipPlane = 900; c.cullingMask &= ~(1 << 31); /* as the player sees: reflection-only figures stay in the mirror */ c.fieldOfView = f.Length > 7 ? F(7) : 60; c.targetTexture = rt; g.transform.position = new Vector3(F(1), F(2), F(3)); g.transform.rotation = Quaternion.LookRotation(new Vector3(F(4), F(5), F(6)) - g.transform.position);
                for (int pass = 0; pass < 6; pass++)
                {
                    for (int i = 0; i < frames; i++) { c.Render(); await Task.Delay(12); }
                    if (!UnityEditor.ShaderUtil.anythingCompiling) break; var sw = System.Diagnostics.Stopwatch.StartNew(); while (UnityEditor.ShaderUtil.anythingCompiling && sw.Elapsed.TotalSeconds < 90) await Task.Delay(200);
                }
                RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null; File.WriteAllBytes($"{dir}/{f[0]}.jpg", t.EncodeToJPG(90)); Object.DestroyImmediate(t); c.targetTexture = null; Object.DestroyImmediate(g); o += f[0] + " ";
            }
            rt.Release(); Object.DestroyImmediate(rt); return o;
        }
    }
}
