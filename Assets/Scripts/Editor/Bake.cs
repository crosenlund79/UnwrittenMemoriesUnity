using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories.EditorTools
{
    /// Bounce light. Direct light stays realtime; one or two bounces are baked into adaptive probe volumes.
    public static class Bake
    {
        public static void Probes(Vector3 worldCentre, Vector3 size, Transform p, float spacing = .5f)
        {
            var g = new GameObject("Probes"); g.transform.SetParent(p); g.transform.position = worldCentre; var v = g.AddComponent<ProbeVolume>(); v.mode = ProbeVolume.Mode.Local; v.size = size; v.fillEmptySpaces = true; v.overridesSubdivLevels = true; v.lowestSubdivLevelOverride = 0; v.highestSubdivLevelOverride = 1;
        }
        public static async Task<string> Scene(string scene, float minDistance = .5f)
        {
            Stage.SaveOpenScenes(); var s = EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity"); string path = $"Assets/Scenes/{scene}/Lighting.lighting"; var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(path); if (!ls) { ls = new LightingSettings(); AssetDatabase.CreateAsset(ls, path); }
            ls.bakedGI = true; ls.realtimeGI = false; ls.mixedBakeMode = MixedLightingMode.IndirectOnly; ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU; ls.directSampleCount = 32; ls.indirectSampleCount = 512; ls.environmentSampleCount = 256; ls.maxBounces = 4; ls.ao = false; ls.albedoBoost = 1.15f; EditorUtility.SetDirty(ls); Lightmapping.lightingSettings = ls;
            // one baking set per scene so each environment loads only its own probes
            string bp = $"Assets/Scenes/{scene}/Probes.asset"; var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(bp); if (!set) { set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); AssetDatabase.CreateAsset(set, bp); }
            var so = new SerializedObject(set); var d = so.FindProperty("minDistanceBetweenProbes"); if (d != null) d.floatValue = minDistance; var lv = so.FindProperty("simplificationLevels"); if (lv != null) lv.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo();
            string guid = AssetDatabase.AssetPathToGUID(s.path); try { set.TryAddScene(guid); } catch (System.Exception e) { Debug.LogWarning(e.Message); } EditorUtility.SetDirty(set); AssetDatabase.SaveAssets(); ProbeReferenceVolume.instance.SetActiveBakingSet(set);
            // the forest never bounces light into a room, and tracing all of it needs more memory than this machine has
            var off = new System.Collections.Generic.List<GameObject>(); foreach (var r in s.GetRootGameObjects()) if (r.name == "Nature") { r.SetActive(false); off.Add(r); } Resources.UnloadUnusedAssets();
            var sw = System.Diagnostics.Stopwatch.StartNew(); bool ok = AdaptiveProbeVolumes.BakeAsync(); string why = ok ? "baked" : "refused";
            while (AdaptiveProbeVolumes.isRunning) { await Task.Delay(250); long mb = System.Diagnostics.Process.GetCurrentProcess().PrivateMemorySize64 >> 20; if (sw.Elapsed.TotalSeconds > 400 || mb > 14000) { why = $"stopped after {mb} MB at {Lightmapping.buildProgress:P0}"; AdaptiveProbeVolumes.Cancel(); break; } }
            foreach (var r in off) r.SetActive(true); EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s); AssetDatabase.SaveAssets(); return $"{scene} {why} in {sw.Elapsed.TotalSeconds:0} s";
        }
    }
}
