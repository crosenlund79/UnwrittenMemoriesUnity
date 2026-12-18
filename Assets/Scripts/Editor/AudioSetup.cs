using System.Collections.Generic;
using System.Linq;
using SteamAudio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// The sound bank, Steam Audio's settings and each scene's acoustic geometry. Volumes are the mix: clips are already level-matched.
    public static partial class AudioSetup
    {
        static List<Cue> cues; const string G = "Assets/Audio/Generated/", D = "Assets/Audio/Derived/", L = "Assets/Audio/Legacy/";
        static Cue Add(string name, string files, float volume, bool world, float min, float max, SoundGroup group, float pitchJitter = .04f, float pitch = 1, bool reflect = false, int limit = 4, bool occlude = true)
        {
            var clips = new List<AudioClip>();
            foreach (var f in files.Split(' ')) { int cut = f.LastIndexOf('/'); string dir = f.Substring(0, cut), pat = f.Substring(cut + 1); foreach (var p in System.IO.Directory.GetFiles(dir, pat + ".ogg").Concat(System.IO.Directory.GetFiles(dir, pat + ".wav")).OrderBy(x => x)) { var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p.Replace('\\', '/')); if (c) clips.Add(c); } }
            if (clips.Count == 0) Debug.LogWarning("cue without a recording: " + name);
            var q = new Cue { name = name, clips = clips.ToArray(), group = group, volume = volume, volumeJitter = group == SoundGroup.Effects ? .12f : 0, pitch = pitch, pitchJitter = pitchJitter, min = min, max = max, world = world, occlude = occlude, reflect = reflect, limit = limit }; cues.Add(q); return q;
        }
        static void Fx(string n, string f, float v, float min, float max, bool reflect = true, float jitter = .04f, float pitch = 1, int limit = 4) => Add(n, f, v, true, min, max, SoundGroup.Effects, jitter, pitch, reflect, limit);
        static void Bed(string n, string f, float v) => Add(n, f, v, false, 1, 10, SoundGroup.Ambience, 0);
        static void Src(string n, string f, float v, float min, float max, float pitch = 1, bool reflect = false) => Add(n, f, v, true, min, max, SoundGroup.Ambience, .01f, pitch, reflect);

        public static void Build()
        {
            AssetDatabase.Refresh(); cues = new();
            // movement
            Fx("step_wood", G + "step_wood_*", .42f, 1, 18, limit: 5); Fx("step_forest", G + "step_forest_*", .40f, 1, 18, false, .07f, limit: 5); Fx("step_pebble", G + "step_pebble_*", .42f, 1, 18, false, .06f, limit: 5); Fx("step_rug", G + "step_rug_*", .30f, 1, 14, limit: 5); Fx("step_grit", G + "step_grit_*", .40f, 1, 22, limit: 5);
            Fx("step_tile", D + "step_tile_*", .46f, 1, 22, limit: 5); Fx("step_lino", D + "step_lino_*", .46f, 1, 22, limit: 5); Fx("cloth", D + "cloth_*", .10f, 1, 6, false);
            // hands
            Fx("door_open", D + "door_open_*", .62f, 1.2f, 25); Fx("door_close", D + "door_close_*", .75f, 1.2f, 30); Fx("door_creak", D + "door_creak_*", .38f, 1.2f, 25, true, .08f); Fx("door_locked", D + "door_locked_*", .62f, 1.2f, 22); Fx("drawer", G + "drawer_open", .55f, 1, 14, true, .07f); Fx("paper", G + "paper_rustle", .42f, 1, 8, false, .08f); Fx("switch", G + "light_switch", .45f, 1, 14);
            Fx("tap_squeak", G + "tap_squeak", .34f, 1, 14, true, .08f); Src("tap_run", G + "tap_run_loop", .55f, 1, 16, 1, true);
            // Claire
            Add("breath_tired", D + "breath_tired", .9f, false, 1, 10, SoundGroup.Voice, 0); Add("vo_claire_opening_bathroom", G + "vo_claire_opening_bathroom_1", 1, false, 1, 10, SoundGroup.Voice, 0); Add("vo_claire_not_cabin", G + "vo_claire_opening_not_cabin_1", .9f, false, 1, 10, SoundGroup.Voice, 0); Add("vo_claire_map_who", G + "vo_claire_map_who_is_claire_1", .9f, false, 1, 10, SoundGroup.Voice, 0);
            // woodland
            Bed("wind_outside", G + "wind_conifers_loop", .55f); Bed("forest_night", D + "bed_forest_night", .26f); Bed("wind_muffled", D + "bed_wind_muffled", .42f); Bed("cabin_air", D + "bed_cabin_air", .16f);
            Src("lake_lap", G + "lake_lap_loop", .62f, 3, 38); Src("pier_water", G + "lake_pier_loop", .6f, 1.5f, 18); Src("stove", G + "stove_fire_loop", .62f, 1, 12); Src("clock", G + "clock_tick_loop", .26f, .7f, 8, 1, true);
            Fx("branches", G + "branches_creak_*", .45f, 4, 60, false, .1f); Fx("twig", G + "twig_snap_*", .34f, 4, 55, false, .12f); Fx("owl", G + "owl_far", .5f, 9, 140, false, .03f); Fx("loon", G + "loon_far", .55f, 14, 260, false, .03f); Fx("cabin_creak", D + "cabin_creak_*", .34f, 1.2f, 16, true, .1f);
            // hospital
            Bed("hall_air", D + "bed_room_tone", .20f); Bed("hall_deep", D + "bed_drone_low", .20f); Bed("window_wind", D + "bed_window_wind", .20f); Bed("room_air", D + "bed_room_tone", .17f); Bed("bath_air", D + "bed_room_tone", .15f);
            Src("wall_clock", G + "clock_tick_loop", .30f, .8f, 14, .93f, true); Src("tube_hum", G + "fluorescent_loop", .20f, .8f, 9); Fx("tube_tick", G + "fluorescent_ticks_*", .30f, 1, 14, true, .1f);
            Src("trolley_roll", G + "trolley_roll", .85f, 2, 45, 1, true); Fx("trolley_stop", G + "trolley_stop", .85f, 2, 45); Fx("far_trolley", G + "trolley_roll", .62f, 3, 60, true, .06f, .96f, 1); Fx("pipes", D + "pipes_*", .55f, 2, 45, true, .08f); Fx("whispers", D + "whispers_*", .16f, 2, 24, true, .03f, .97f, 1); Fx("far_steps", D + "far_steps_*", .60f, 2.5f, 45, true, .05f, 1, 1);
            Fx("drip", D + "drip_puddle_*", .34f, 1.2f, 22, true, .12f); Fx("tap_drip", G + "tap_drip_*", .34f, 1, 16, true, .08f); Fx("metal_settle", G + "metal_settle_*", .42f, 1.2f, 25, true, .1f); Fx("curtain", G + "curtain_rings", .55f, 1.2f, 22); Fx("curtain_move", G + "fabric_shift", .24f, 1, 12, true, .1f); Fx("handle_turn", G + "handle_turn", .72f, 1.2f, 22, true, .02f); Fx("fabric_shift", G + "fabric_shift", .34f, 1, 12); Fx("building", D + "building_creak_*", .4f, 3, 45, true, .1f);
            // music
            Add("music_menu", L + "Music/mus_ward_2", .34f, false, 1, 10, SoundGroup.Music, 0); Add("music_intro", L + "Music/mus_ward_1", .26f, false, 1, 10, SoundGroup.Music, 0);

            U001(); Shadows(); U002();
            var bank = Asset<SoundBank>("Assets/Resources/SoundBank.asset"); bank.cues = cues; EditorUtility.SetDirty(bank); Engine(); AssetDatabase.SaveAssets(); Debug.Log($"sound bank: {cues.Count} cues, {cues.Sum(c => c.clips.Length)} clips");
        }
        internal static T Asset<T>(string path) where T : ScriptableObject { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)); var a = AssetDatabase.LoadAssetAtPath<T>(path); if (!a) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); } return a; }

        static void Engine()
        {
            var am = new UnityEditor.SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset")[0]); am.FindProperty("m_SpatializerPlugin").stringValue = "Steam Audio Spatializer"; am.FindProperty("m_AmbisonicDecoderPlugin").stringValue = "Steam Audio Ambisonic Decoder"; am.FindProperty("m_RealVoiceCount").intValue = 48; am.ApplyModifiedPropertiesWithoutUndo();
            var s = SteamAudioSettings.Singleton; s.audioEngine = AudioEngineType.Unity; s.sceneType = SceneType.Embree; s.maxOcclusionSamples = 16; s.realTimeRays = 4096; s.realTimeBounces = 8; s.realTimeDuration = 1.2f; s.realTimeAmbisonicOrder = 1; s.realTimeMaxSources = 24; s.realTimeCPUCoresPercentage = 12; s.reflectionEffectType = ReflectionEffectType.Convolution; s.simulationUpdateInterval = .1f; EditorUtility.SetDirty(s);
        }

        /// Writes a scene's acoustic boxes to Assets/Scenes/<scene>/<scene>_Acoustics.asset. The asset is attached before exporting:
        /// Steam Audio opens a save panel for any scene that has none. An existing asset is updated in place, so its GUID and references hold.
        public static string Export(string scene)
        {
            string at = $"Assets/Scenes/{scene}.unity"; var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene(); if (sc.path != at) { Stage.SaveOpenScenes(); sc = EditorSceneManager.OpenScene(at); }
            SteamAudioStaticMesh mesh = null; foreach (var r in sc.GetRootGameObjects()) if (!mesh) mesh = r.GetComponentInChildren<SteamAudioStaticMesh>(true); if (!mesh) { var g = new GameObject("Steam Audio Static Mesh"); UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(g, sc); mesh = g.AddComponent<SteamAudioStaticMesh>(); }
            if (!mesh.asset) mesh.asset = Asset<SerializedData>($"Assets/Scenes/{scene}/{scene}_Acoustics.asset"); mesh.sceneNameWhenExported = scene; EditorUtility.SetDirty(mesh);
            SteamAudioManager.ExportScene(sc, false); EditorUtility.SetDirty(mesh.asset); EditorSceneManager.MarkSceneDirty(sc); if (!EditorSceneManager.SaveScene(sc)) throw new System.Exception("not saved: " + at); AssetDatabase.SaveAssets();
            var m = Object.FindFirstObjectByType<SteamAudioStaticMesh>(); return $"{scene}: acoustic mesh {(m && m.asset ? m.asset.name + " " + m.asset.data.Length + " B" : "MISSING")}, geometry {Object.FindObjectsByType<SteamAudioGeometry>(FindObjectsSortMode.None).Length}";
        }
    }
}
