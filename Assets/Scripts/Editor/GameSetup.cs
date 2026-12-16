using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnwrittenMemories.EditorTools
{
    /// Boot and Transit scenes, the interface's panel, memory metadata and the build list.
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
            M("M001", "4716", "Balancing Act"); M("M002", "4718", "The Spider Room"); M("M003", "5213", "The Mannequin Room"); M("M004", "5224", "The Burn Room"); M("M005", "6012", "The Drowning"); M("M006", "6017", "The Sound Room"); M("M007", "4713", "Sleep Paralysis"); M("M008", "4712", "The Carnival"); M("M009", "4714", "The Walking Cane"); M("M010", "4715", "The Forest");
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(); foreach (var n in new[] { "Boot", "Transit" }.Concat(Game.SceneNames)) list.Add(new EditorBuildSettingsScene($"Assets/Scenes/{n}.unity", true)); EditorBuildSettings.scenes = list.ToArray(); AssetDatabase.SaveAssets();
        }
        static void M(string id, string door, string title) { var m = AudioSetup.Asset<MemoryDefinition>($"Assets/Data/Memories/{id}.asset"); m.id = id; m.doorNumber = door; m.title = title; EditorUtility.SetDirty(m); }
    }
}
