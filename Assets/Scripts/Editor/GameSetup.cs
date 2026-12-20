using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnwrittenMemories.EditorTools
{
    /// Boot and Transit scenes, the interface's panel, and the build list.
    public static class GameSetup
    {
        public static void Build()
        {
            Stage.SaveOpenScenes(); System.IO.File.WriteAllText("Assets/Resources/Theme.tss", "@import url(\"unity-theme://default\");\n"); AssetDatabase.ImportAsset("Assets/Resources/Theme.tss");
            var p = AudioSetup.Asset<PanelSettings>("Assets/Resources/PanelSettings.asset"); p.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/Resources/Theme.tss"); p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1920, 1080); p.match = 1; p.sortingOrder = 10; EditorUtility.SetDirty(p);
            foreach (var n in new[] { "Boot", "Transit" })
            {
                var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); RenderSettings.skybox = null; var g = new GameObject("Camera") { tag = "MainCamera" }; var c = g.AddComponent<Camera>(); c.cullingMask = 0; g.AddComponent<AudioListener>();
                var h = g.AddComponent<UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData>(); h.clearColorMode = UnityEngine.Rendering.HighDefinition.HDAdditionalCameraData.ClearColorMode.Color; h.backgroundColorHDR = Color.black; h.volumeLayerMask = 0; EditorSceneManager.SaveScene(s, $"Assets/Scenes/{n}.unity");
            }
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(); foreach (var n in new[] { "Boot", "Transit", Game.Scene }) list.Add(new EditorBuildSettingsScene($"Assets/Scenes/{n}.unity", true)); EditorBuildSettings.scenes = list.ToArray(); AssetDatabase.SaveAssets();
        }
    }
}
