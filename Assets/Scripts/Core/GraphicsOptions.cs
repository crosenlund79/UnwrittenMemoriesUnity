using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// Presets map to quality levels; individual controls sit on top as a high-priority volume and turn the preset into Custom.
    public class GraphicsOptions : MonoBehaviour
    {
        public static GraphicsOptions I { get; private set; }
        public static readonly string[] Presets = { "Performance", "Medium", "High", "Ultra", "Custom" };
        [Serializable] public class Settings
        {
            public int preset = 2, baseLevel = 2, width, height, shadows = 2, reflections = 2, volumetrics = 2, post = 2, fpsCap; public float renderScale = 1, gamma = 0, sensitivity = 1, cameraMotion = 1, master = .9f, music = .7f, effects = 1, voice = 1; public bool fullscreen = true, vsync = true, subtitles = true, cheats, cheatOverlay, chapters = true;
        }
        public Settings Data { get; private set; } = new(); public event Action Changed;
        static readonly int[,] Table = { { 0, 0, 0, 0 }, { 1, 1, 1, 1 }, { 2, 2, 2, 2 }, { 3, 3, 3, 2 } }; static readonly float[] Scale = { .58f, .8f, 1, 1 };
        Volume volume; VolumeProfile p; static float scale = 100; string FilePath => Path.Combine(Application.persistentDataPath, "settings.json");

        void Awake()
        {
            I = this; try { if (File.Exists(FilePath)) Data = JsonUtility.FromJson<Settings>(File.ReadAllText(FilePath)) ?? new(); } catch (Exception e) { Debug.LogWarning("Settings not read: " + e.Message); }
            if (Data.width <= 0) { Data.width = Display.main.systemWidth; Data.height = Display.main.systemHeight; Data.renderScale = Scale[Data.baseLevel] * Fit(); }
            p = ScriptableObject.CreateInstance<VolumeProfile>(); volume = gameObject.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 100; volume.sharedProfile = p;
            DynamicResolutionHandler.SetDynamicResScaler(() => scale, DynamicResScalePolicyType.ReturnsPercentage);
            if (!Application.isEditor) Screen.SetResolution(Data.width, Data.height, Data.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed); Apply();
        }
        public void SetPreset(int i) { Data.preset = i; if (i < 4) { Data.baseLevel = i; Data.shadows = Table[i, 0]; Data.reflections = Table[i, 1]; Data.volumetrics = Table[i, 2]; Data.post = Table[i, 3]; Data.renderScale = Scale[i] * Fit(); } Commit(); }
        /// Presets are tuned for about 2.5 million pixels; wider displays render fewer and STP upscales, so a preset feels the same on any screen.
        float Fit() => Mathf.Clamp(Mathf.Sqrt(2.6e6f / Mathf.Max(1, Data.width * Data.height)), .6f, 1);
        public void Customise() { Data.preset = 4; Commit(); }
        public void ApplyScreen() { Screen.SetResolution(Data.width, Data.height, Data.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed); if (Data.preset < 4) Data.renderScale = Scale[Data.preset] * Fit(); Commit(); }
        public static bool Volatile; public void Commit() { Apply(); if (!Volatile) try { File.WriteAllText(FilePath, JsonUtility.ToJson(Data, true)); } catch (Exception e) { Debug.LogWarning("Settings not saved: " + e.Message); } Changed?.Invoke(); }

        T Get<T>() where T : VolumeComponent { if (!p.TryGet(out T c)) c = p.Add<T>(); return c; }
        public void Apply()
        {
            if (QualitySettings.GetQualityLevel() != Data.baseLevel) QualitySettings.SetQualityLevel(Data.baseLevel, true);
            QualitySettings.vSyncCount = Data.vsync ? 1 : 0; Application.targetFrameRate = Data.vsync || Data.fpsCap == 0 ? -1 : Data.fpsCap; scale = Data.renderScale * 100;
            var ssr = Get<ScreenSpaceReflection>(); ssr.enabled.Override(Data.reflections > 0); ssr.quality.Override(Mathf.Clamp(Data.reflections - 1, 0, 2));
            var fog = Get<Fog>(); if (Data.volumetrics == 0) fog.enableVolumetricFog.Override(false); else fog.enableVolumetricFog.overrideState = false; fog.quality.Override(Mathf.Clamp(Data.volumetrics - 1, 0, 2));
            var ao = Get<ScreenSpaceAmbientOcclusion>(); ao.quality.Override(Mathf.Clamp(Data.post, 0, 2)); var cs = Get<ContactShadows>(); if (Data.shadows < 1) cs.enable.Override(false); else cs.enable.overrideState = false;
            var sh = Get<HDShadowSettings>(); if (Data.shadows < 2) sh.maxShadowDistance.Override(Data.shadows == 0 ? 35 : 65); else sh.maxShadowDistance.overrideState = false;
            var dof = Get<DepthOfField>(); var bloom = Get<Bloom>(); var grain = Get<FilmGrain>(); if (Data.post == 0) { dof.focusMode.Override(DepthOfFieldMode.Off); grain.intensity.Override(0); } else { dof.focusMode.overrideState = false; grain.intensity.overrideState = false; } bloom.quality.Override(Mathf.Clamp(Data.post, 0, 2));
            var gain = Get<LiftGammaGain>(); gain.gamma.Override(new Vector4(1, 1, 1, Data.gamma));
            foreach (var c in FindObjectsByType<HDAdditionalCameraData>(FindObjectsInactive.Include)) c.allowDynamicResolution = true;
        }
    }
}
