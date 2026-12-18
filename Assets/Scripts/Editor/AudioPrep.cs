using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// Turns the cached ElevenLabs takes (Tools/audio_raw/u001/*.mp3) into game clips in Assets/Audio/Generated/U001, with Unity's own decoder:
    /// world sounds mono, trimmed and peak-matched with room for the reverb tail; loops seamless; voice level-matched. Safe to re-run.
    public static class AudioPrep
    {
        const string Stage = "Assets/Audio/Staging";
        [MenuItem("Unwritten Memories/Audio/Prepare U001 takes")]
        public static string Run() => Run("Tools/audio_raw/u001", "Assets/Audio/Generated/U001");
        [MenuItem("Unwritten Memories/Audio/Prepare U002 takes")]
        public static string RunU002() => Run("Tools/audio_raw/u002", "Assets/Audio/Generated/U002");
        public static string Run(string Raw, string Out)
        {
            if (!Directory.Exists(Raw)) return "no takes in " + Raw; Directory.CreateDirectory(Stage); Directory.CreateDirectory(Out); int n = 0, skipped = 0;
            var todo = Directory.GetFiles(Raw, "*.mp3").Select(Path.GetFileNameWithoutExtension).Where(x => !File.Exists($"{Out}/{x}.wav")).ToList(); skipped = Directory.GetFiles(Raw, "*.mp3").Length - todo.Count;
            foreach (var x in todo) File.Copy($"{Raw}/{x}.mp3", $"{Stage}/{x}.mp3", true);
            AssetDatabase.Refresh();
            try
            {
                foreach (var x in todo)
                {
                    var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Stage}/{x}.mp3"); if (!clip) { Debug.LogWarning("not decoded: " + x); continue; }
                    clip.LoadAudioData(); int ch = clip.channels, sr = clip.frequency; var d = new float[clip.samples * ch]; if (!clip.GetData(d, 0)) { Debug.LogWarning("no data: " + x); continue; }
                    bool loop = x.Contains("_loop"), voice = x.StartsWith("vo_"); float[][] c;
                    if (loop) { c = Split(d, ch, ch >= 2 ? 2 : 1); c = Seamless(c, sr, 1.2f); Level(c, rms: -24); }
                    else { c = new[] { Mono(d, ch) }; c = Trim(c, sr, voice ? -48 : -50); Fade(c, sr, .004f, voice ? .08f : .12f); if (voice) Level(c, rms: -20); else Level(c, peak: -3); c = Pad(c, sr, voice ? .05f : .6f); }
                    Wav($"{Out}/{x}.wav", c, sr); n++;
                }
            }
            finally { AssetDatabase.DeleteAsset(Stage); }
            AssetDatabase.Refresh(); return $"prepared {n}, already there {skipped}";
        }

        static float[] Mono(float[] d, int ch) { var m = new float[d.Length / ch]; for (int i = 0; i < m.Length; i++) { float s = 0; for (int k = 0; k < ch; k++) s += d[i * ch + k]; m[i] = s / ch; } return m; }
        static float[][] Split(float[] d, int ch, int keep) { int n = d.Length / ch; var r = new float[keep][]; for (int k = 0; k < keep; k++) { r[k] = new float[n]; for (int i = 0; i < n; i++) r[k][i] = d[i * ch + k]; } return r; }
        /// The tail dissolves into the head: equal-power crossfade, the first second becomes the seam.
        static float[][] Seamless(float[][] c, int sr, float seconds)
        {
            int cut = (int)(.08f * sr), s = (int)(seconds * sr); return c.Select(x => { var y = x.Skip(cut).Take(x.Length - 2 * cut).ToArray(); if (y.Length < s * 3) return y; var o = y.Skip(s).ToArray(); for (int i = 0; i < s; i++) { float t = i / (float)s; o[o.Length - s + i] = o[o.Length - s + i] * Mathf.Cos(t * Mathf.PI / 2) + y[i] * Mathf.Sin(t * Mathf.PI / 2); } return o; }).ToArray();
        }
        static float[][] Trim(float[][] c, int sr, float db)
        {
            var x = c[0]; float pk = x.Max(Mathf.Abs), th = pk * Mathf.Pow(10, db / 20); int w = sr / 200, a = 0, b = x.Length - 1;
            while (a < x.Length && Mathf.Abs(x[a]) < th) a++; while (b > a && Mathf.Abs(x[b]) < th) b--; a = Mathf.Max(0, a - w * 2); b = Mathf.Min(x.Length - 1, b + sr / 10);
            return c.Select(y => y.Skip(a).Take(b - a + 1).ToArray()).ToArray();
        }
        static void Fade(float[][] c, int sr, float i, float o) { foreach (var x in c) { int a = Mathf.Min(x.Length / 4, (int)(i * sr)), b = Mathf.Min(x.Length / 3, (int)(o * sr)); for (int k = 0; k < a; k++) x[k] *= k / (float)a; for (int k = 0; k < b; k++) x[x.Length - 1 - k] *= Mathf.Pow(k / (float)b, 1.5f); } }
        static void Level(float[][] c, float? peak = null, float? rms = null)
        {
            float g = 1; if (peak.HasValue) { float p = c.Max(x => x.Max(Mathf.Abs)); g = Mathf.Pow(10, peak.Value / 20) / Mathf.Max(1e-6f, p); }
            if (rms.HasValue) { double s = 0; long n = 0; foreach (var x in c) foreach (var v in x) { s += v * v; n++; } g = Mathf.Pow(10, rms.Value / 20) / Mathf.Max(1e-6f, (float)System.Math.Sqrt(s / Mathf.Max(1, n))); }
            foreach (var x in c) for (int i = 0; i < x.Length; i++) { float v = x[i] * g; x[i] = Mathf.Abs(v) > .95f ? (float)System.Math.Tanh(v * .9f) / .9f : v; }
        }
        static float[][] Pad(float[][] c, int sr, float s) => c.Select(x => x.Concat(new float[(int)(s * sr)]).ToArray()).ToArray();
        static void Wav(string path, float[][] c, int sr)
        {
            int ch = c.Length, n = c[0].Length; using var w = new BinaryWriter(File.Create(path));
            w.Write("RIFF".ToCharArray()); w.Write(36 + n * ch * 2); w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(sr); w.Write(sr * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16); w.Write("data".ToCharArray()); w.Write(n * ch * 2);
            for (int i = 0; i < n; i++) for (int k = 0; k < ch; k++) w.Write((short)Mathf.Clamp(Mathf.RoundToInt(c[k][i] * 32767), -32768, 32767));
        }
    }
}
