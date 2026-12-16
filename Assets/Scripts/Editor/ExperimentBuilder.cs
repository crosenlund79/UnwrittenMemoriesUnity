using System.Threading.Tasks;
using UnityEditor;

namespace UnwrittenMemories.EditorTools
{
    public static partial class ExperimentBuilder
    {
        public static readonly string[] Scenes = { "E01_Sink", "E02_Carnival", "E03_BurnWard", "E04_Cane", "E05_MannequinMaze", "E06_Balancing", "E07_Drowning", "E08_SoundMaze", "E09_SleepParalysis", "E10_Forest" };
        static readonly System.Action[] Builders = { Sink, Carnival, BurnWard, Cane, Maze, Balancing, Drowning, SoundMaze, Sleep, Forest };

        /// Materials, sounds, the ten scenes, the Hall's doors and the build list. Acoustics and light probes: BakeAll.
        [MenuItem("Unwritten Memories/Build/Experiments/All U001 experiments")]
        public static void BuildAll() { Lab.Materials(); AssetDatabase.SaveAssets(); AudioSetup.Build(); foreach (var b in Builders) b(); HallBuilder.Build(); GameSetup.Build(); }
        public static void BuildOne(int n) { Lab.Materials(); AssetDatabase.SaveAssets(); Builders[n - 1](); }

        [MenuItem("Unwritten Memories/Build/Experiments/Bake U001 acoustics and probes")]
        public static async void BakeAllMenu() => UnityEngine.Debug.Log(await BakeAll());
        public static async Task<string> BakeAll() { string o = ""; foreach (var s in Scenes) o += await BakeOne(s) + "\n"; o += AudioSetup.Export("Hall") + "\n" + await Bake.Scene("Hall"); return o; }
        /// Acoustic export always; the probe bake only where the scene has a probe volume outside its nature (the forest has none).
        public static async Task<string> BakeOne(string s)
        {
            string a = AudioSetup.Export(s); bool probes = false; foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (r.name != "Nature" && r.GetComponentInChildren<UnityEngine.Rendering.ProbeVolume>(true)) probes = true;
            return a + " | " + (probes ? await Bake.Scene(s) : "no probe volume, not baked");
        }
    }
}
