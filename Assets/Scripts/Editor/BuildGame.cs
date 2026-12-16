using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    public static class BuildGame
    {
        public const string Folder = "Builds/UnwrittenMemories-U001";
        [MenuItem("Unwritten Memories/Build Windows x64")]
        public static string Windows()
        {
            Stage.SaveOpenScenes(); AssetDatabase.SaveAssets(); if (System.IO.Directory.Exists(Folder)) System.IO.Directory.Delete(Folder, true);
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), locationPathName = Folder + "/Unwritten Memories.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.CompressWithLz4HC });
            string t = $"[UM] build {r.summary.result}: {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} errors, {r.summary.totalTime.TotalMinutes:0.0} min"; Debug.Log(t); return t;
        }
    }
}
