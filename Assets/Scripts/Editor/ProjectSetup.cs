using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories.EditorTools
{
    /// Creates the HDRP assets (one per quality tier) and the project-wide rendering defaults.
    public static class ProjectSetup
    {
        static readonly string[] Tiers = { "Low", "Medium", "High", "Ultra" };

        [MenuItem("Unwritten Memories/Setup/Rendering")]
        public static string Rendering()
        {
            var assets = new List<HDRenderPipelineAsset>();
            for (int i = 0; i < Tiers.Length; i++)
            {
                string path = $"Assets/Settings/HDRP/HDRP_{Tiers[i]}.asset";
                var a = AssetDatabase.LoadAssetAtPath<HDRenderPipelineAsset>(path);
                if (!a) { a = ScriptableObject.CreateInstance<HDRenderPipelineAsset>(); AssetDatabase.CreateAsset(a, path); }
                Configure(a, i); assets.Add(a);
            }
            GraphicsSettings.defaultRenderPipeline = assets[2];
            QualityLevels(assets);
            PlayerSettings.companyName = "Unwritten Memories"; PlayerSettings.productName = "Unwritten Memories";
            PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.bundleVersion = "0.3.1-U004-R1";
            PlayerSettings.enableFrameTimingStats = true; PlayerSettings.runInBackground = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D12 });
            AssetDatabase.SaveAssets();
            return "ok " + GraphicsSettings.currentRenderPipeline;
        }

        static void Configure(HDRenderPipelineAsset a, int t)
        {
            var so = new SerializedObject(a); const string R = "m_RenderPipelineSettings.";
            void B(string p, bool v) { var q = so.FindProperty(R + p); if (q == null) Debug.LogWarning("no " + p); else q.boolValue = v; }
            void I(string p, int v) { var q = so.FindProperty(R + p); if (q == null) Debug.LogWarning("no " + p); else if (q.propertyType == SerializedPropertyType.Enum) q.intValue = v; else q.intValue = v; }
            void F(string p, float v) { var q = so.FindProperty(R + p); if (q == null) Debug.LogWarning("no " + p); else q.floatValue = v; }
            B("supportSSR", true); B("supportSSRTransparent", true); B("supportSSAO", true); B("supportSSGI", t >= 3); B("supportSubsurfaceScattering", true);
            B("supportVolumetrics", true); B("supportVolumetricClouds", false); B("supportLightLayers", true); B("supportWater", true);
            I("waterSimulationResolution", t >= 2 ? 256 : 128); B("supportDecals", true); B("supportDecalLayers", true); B("supportDistortion", true);
            B("supportTransparentBackface", true); B("supportTransparentDepthPrepass", true); B("supportMotionVectors", true);
            B("supportDitheringCrossFade", true); B("supportTerrainHole", false); B("supportRayTracing", false); B("supportCustomPass", true);
            I("supportedLitShaderMode", (int)RenderPipelineSettings.SupportedLitShaderMode.DeferredOnly);
            I("lightProbeSystem", (int)RenderPipelineSettings.LightProbeSystem.AdaptiveProbeVolumes);
            I("probeVolumeSHBands", (int)ProbeVolumeSHBands.SphericalHarmonicsL2);
            I("probeVolumeMemoryBudget", (int)ProbeVolumeTextureMemoryBudget.MemoryBudgetMedium);
            B("dynamicResolutionSettings.enabled", true); F("dynamicResolutionSettings.minPercentage", 50); F("dynamicResolutionSettings.maxPercentage", 100);
            I("dynamicResolutionSettings.dynResType", (int)DynamicResolutionType.Hardware); { var up = so.FindProperty("m_RenderPipelineSettings.dynamicResolutionSettings.advancedUpscalersByPriority"); up.arraySize = 1; up.GetArrayElementAtIndex(0).intValue = (int)AdvancedUpscalers.STP; }
            int[] atlas = { 2048, 4096, 4096, 8192 };
            I("hdShadowInitParams.punctualLightShadowAtlas.shadowAtlasResolution", atlas[t]);
            I("hdShadowInitParams.areaLightShadowAtlas.shadowAtlasResolution", t < 2 ? 1024 : 2048);
            I("hdShadowInitParams.cachedPunctualLightShadowAtlas", t < 2 ? 2048 : 4096);
            I("hdShadowInitParams.punctualShadowFilteringQuality", t == 0 ? 0 : t == 3 ? 2 : 1);
            I("hdShadowInitParams.directionalShadowFilteringQuality", t == 0 ? 0 : t == 3 ? 2 : 1);
            I("hdShadowInitParams.maxDirectionalShadowMapResolution", 4096); I("hdShadowInitParams.maxPunctualShadowMapResolution", 2048);
            I("decalSettings.atlasWidth", 4096); I("decalSettings.atlasHeight", 4096); B("decalSettings.perChannelMask", true); I("decalSettings.drawDistance", 60);
            I("gpuResidentDrawerSettings.mode", (int)GPUResidentDrawerMode.InstancedDrawing); B("gpuResidentDrawerSettings.enableOcclusionCullingInCameras", true);
            F("gpuResidentDrawerSettings.smallMeshScreenPercentage", .1f);
            so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a);
        }

        static void QualityLevels(List<HDRenderPipelineAsset> assets)
        {
            var qs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]; var so = new SerializedObject(qs);
            var arr = so.FindProperty("m_QualitySettings"); arr.arraySize = Tiers.Length;
            for (int i = 0; i < Tiers.Length; i++)
            {
                var q = arr.GetArrayElementAtIndex(i);
                q.FindPropertyRelative("name").stringValue = Tiers[i];
                q.FindPropertyRelative("customRenderPipeline").objectReferenceValue = assets[i];
                q.FindPropertyRelative("lodBias").floatValue = new[] { .7f, 1f, 1.4f, 2f }[i];
                var hd = new SerializedObject(assets[i]); var lb = hd.FindProperty("m_RenderPipelineSettings.lodBias.m_Values"); for (int k = 0; k < lb.arraySize; k++) lb.GetArrayElementAtIndex(k).floatValue = new[] { .6f, .8f, 1f, 1.35f }[i]; hd.ApplyModifiedPropertiesWithoutUndo(); // HDRP reads this one and ignores the line above
                q.FindPropertyRelative("vSyncCount").intValue = 1;
                q.FindPropertyRelative("anisotropicTextures").intValue = 2;
                var mip = q.FindPropertyRelative("globalTextureMipmapLimit"); if (mip != null) mip.intValue = i == 0 ? 1 : 0;
                q.FindPropertyRelative("terrainDetailDistance").floatValue = new[] { 25f, 40f, 60f, 80f }[i];
                var ex = q.FindPropertyRelative("excludedTargetPlatforms"); if (ex != null) ex.arraySize = 0;
            }
            so.FindProperty("m_CurrentQuality").intValue = 2; so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
