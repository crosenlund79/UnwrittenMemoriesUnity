using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// F9: frame rate, frame time, CPU and GPU cost, environment, voices.
    public class PerformanceOverlay : MonoBehaviour
    {
        public static bool Visible; readonly FrameTiming[] ft = new FrameTiming[8]; readonly float[] ring = new float[240]; int n; float next; string text = ""; ProfilerRecorder draws, tris, vram; public double Cpu { get; private set; } public double Gpu { get; private set; } public float Fps { get; private set; } public float Worst { get; private set; }
        void OnEnable() { draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"); tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"); vram = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx Used Memory"); }
        public void ResetStats() { n = 0; }
        void OnDisable() { draws.Dispose(); tris.Dispose(); vram.Dispose(); }
        void Update()
        {
            if (Keyboard.current?.f9Key.wasPressedThisFrame == true) Visible = !Visible; FrameTimingManager.CaptureFrameTimings(); ring[n++ % ring.Length] = Time.unscaledDeltaTime;
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + .4f; int c = (int)FrameTimingManager.GetLatestTimings(8, ft); Cpu = Gpu = 0; for (int i = 0; i < c; i++) { Cpu += ft[i].cpuMainThreadFrameTime; Gpu += ft[i].gpuFrameTime; } if (c > 0) { Cpu /= c; Gpu /= c; }
            float sum = 0, worst = 0; int m = Mathf.Min(n, ring.Length); for (int i = 0; i < m; i++) { sum += ring[i]; worst = Mathf.Max(worst, ring[i]); } Fps = m / Mathf.Max(sum, 1e-4f); Worst = worst * 1000;
            if (!Visible) { Game.I.UI.Performance(null); return; } var g = GraphicsOptions.I.Data; string env = Game.I.Property ? Game.I.Property.evening.Doing + (HouseTime.I ? $"  {(int)HouseTime.I.OfDay / 60:00}:{(int)HouseTime.I.OfDay % 60:00}" : "") : "—";
            text = $"{Fps:0} fps   {1000 / Mathf.Max(Fps, .1f):0.0} ms   worst {Worst:0.0} ms\nCPU {Cpu:0.0} ms   GPU {Gpu:0.0} ms\n{env}   {GraphicsOptions.Presets[g.preset]}   {Screen.width}×{Screen.height} @ {g.renderScale * 100:0}%\n{Mathf.Max(0, draws.LastValue)} draws   {Mathf.Max(0, tris.LastValue) / 1e6:0.0} M tris   {vram.LastValue / 1048576f:0} MB gfx\n{Sound.I.ActiveVoices} voices   {Sound.I.ActiveLoops} loops"; Game.I.UI.Performance(text);
        }
    }
}
