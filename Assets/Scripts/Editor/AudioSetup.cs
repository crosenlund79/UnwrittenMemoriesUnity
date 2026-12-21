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
        static List<Cue> cues; const string G = "Assets/Audio/Generated/", D = "Assets/Audio/Derived/", N = "Assets/Audio/Generated/U003/";
        static Cue Add(string name, string files, float volume, bool world, float min, float max, SoundGroup group, float pitchJitter = .04f, float pitch = 1, bool reflect = false, int limit = 4, bool occlude = true)
        {
            var clips = new List<AudioClip>();
            foreach (var f in files.Split(' ')) { int cut = f.LastIndexOf('/'); string dir = f.Substring(0, cut), pat = f.Substring(cut + 1); string rx = "^" + pat.Replace("*", ".*") + "$"; foreach (var p in System.IO.Directory.GetFiles(dir).Where(x => x.EndsWith(".ogg") || x.EndsWith(".wav")).Where(x => System.Text.RegularExpressions.Regex.IsMatch(System.IO.Path.GetFileNameWithoutExtension(x), rx)).OrderBy(x => x)) { var c = AssetDatabase.LoadAssetAtPath<AudioClip>(p.Replace('\\', '/')); if (c) clips.Add(c); } }
            if (clips.Count == 0) Debug.LogWarning("cue without a recording: " + name);
            var q = new Cue { name = name, clips = clips.ToArray(), group = group, volume = volume, volumeJitter = group == SoundGroup.Effects ? .12f : 0, pitch = pitch, pitchJitter = pitchJitter, min = min, max = max, world = world, occlude = occlude, reflect = reflect, limit = limit }; cues.Add(q); return q;
        }
        static void Fx(string n, string f, float v, float min, float max, bool reflect = true, float jitter = .04f, float pitch = 1, int limit = 4) => Add(n, f, v, true, min, max, SoundGroup.Effects, jitter, pitch, reflect, limit);
        static void Bed(string n, string f, float v) => Add(n, f, v, false, 1, 10, SoundGroup.Ambience, 0);
        static void Src(string n, string f, float v, float min, float max, float pitch = 1, bool reflect = false) => Add(n, f, v, true, min, max, SoundGroup.Ambience, .01f, pitch, reflect);

        public static void Build()
        {
            AssetDatabase.Refresh(); cues = new();
            // Claire's feet and hands
            Fx("step_wood", G + "step_wood_*", .42f, 1, 18, limit: 5); Fx("step_pebble", G + "step_pebble_*", .42f, 1, 18, false, .06f, limit: 5); Fx("step_rug", G + "step_rug_*", .30f, 1, 14, limit: 5); Fx("step_grit", G + "step_grit_*", .40f, 1, 22, limit: 5); Fx("step_tile", D + "step_tile_*", .46f, 1, 22, limit: 5); Fx("step_snow", N + "step_snow_[0-9]", .34f, 1, 18, false, .06f, limit: 5); Fx("stair", N + "stair_*", .5f, 1.2f, 24, limit: 5); Fx("cloth", D + "cloth_*", .10f, 1, 6, false);
            Fx("door_open", D + "door_open_*", .62f, 1.2f, 25); Fx("door_close", D + "door_close_*", .75f, 1.2f, 30); Fx("door_creak", D + "door_creak_*", .38f, 1.2f, 25, true, .08f); Fx("door_locked", D + "door_locked_*", .62f, 1.2f, 22); Fx("drawer", G + "drawer_open", .55f, 1, 14, true, .07f); Fx("paper", G + "paper_rustle", .42f, 1, 8, false, .08f); Fx("switch", G + "light_switch", .55f, 1, 18); Fx("bulb_on", N + "bulb_on_*", .3f, 1, 12);
            Fx("tap_squeak", G + "tap_squeak", .34f, 1, 14, true, .08f); Src("tap_run", G + "tap_run_loop", .55f, 1, 16, 1, true); Fx("tap_drip", G + "tap_drip_*", .34f, 1, 16, true, .08f);
            // the family
            Fx("step_man", N + "step_man_*", .95f, 1.6f, 30, limit: 4); Fx("step_child", N + "step_child_*", .85f, 1.5f, 24, limit: 4); Fx("step_snow_man", N + "step_snow_man_*", .62f, 1.5f, 30, false, limit: 4); Fx("step_above_slow", N + "step_above_slow_*", 1.1f, 2.4f, 34, true, .03f); Fx("child_run_above", N + "child_run_above_*", .9f, 2.2f, 32);
            foreach (var (n, v, min, max) in new[] { ("chair_scrape", .6f, 1.4f, 26f), ("sit_down", .4f, 1.2f, 16), ("plate_down", .5f, 1.2f, 20), ("cutlery", .4f, 1.2f, 18), ("mug_down", .45f, 1.2f, 18), ("pour", .4f, 1.2f, 16), ("dishes", .5f, 1.4f, 24), ("kettle_boil", .4f, 1.4f, 24), ("stove_door", .6f, 1.4f, 24), ("stove_close", .6f, 1.4f, 24), ("log_in", .6f, 1.4f, 22), ("page_turn", .4f, 1, 12), ("crayon", .45f, 1, 14), ("tools", .6f, 1.6f, 30), ("chop", 1, 3.2f, 70), ("logs_stack", .7f, 2, 42), ("bed_creak", .5f, 1.2f, 18), ("sniff", .5f, 1.2f, 16), ("beep", .34f, 1.2f, 20) }) Fx(n, N + n + "_[0-9]", v, min, max, limit: 3);
            // what is wrong with the house
            Fx("clock_glitch", N + "clock_glitch_*", .55f, 1.2f, 20); Fx("pass_through", N + "pass_through_*", .8f, 1.2f, 14, false); Fx("room_gone", N + "room_gone_*", .8f, 2, 24, false); Add("dread_swell", N + "dread_swell_*", .5f, false, 1, 10, SoundGroup.Effects, .02f); Add("end_tone", N + "end_tone_*", .7f, false, 1, 10, SoundGroup.Music, 0);
            Fx("house_frost", N + "house_frost_*", .6f, 2, 34, true, .07f); Fx("cabin_creak", D + "cabin_creak_*", .38f, 1.4f, 20, true, .1f); Fx("pipes", D + "pipes_*", .4f, 2, 30, true, .08f);
            // air and weather
            Bed("winter_forest", N + "winter_forest_loop*", .62f); Bed("forest_deep", N + "forest_deep_loop*", .8f); Bed("house_night", N + "house_night_loop*", .5f); Bed("loft_air", N + "loft_loop*", .55f); Bed("garage_air", N + "garage_loop*", .5f); Bed("wind_muffled", D + "bed_wind_muffled", .36f); Add("menu", N + "menu_loop*", .26f, false, 1, 10, SoundGroup.Ambience, 0);
            // the theme: whole in the menu, remembered wrongly once in the house, and at the end of the evening. Replace a recording and nothing else changes
            Add("theme", N + "theme_main_*", .62f, false, 1, 10, SoundGroup.Music, 0, limit: 1); Add("theme_broken", N + "theme_broken_*", .34f, false, 1, 10, SoundGroup.Music, 0, limit: 1); Add("theme_close", N + "theme_close_*", .6f, false, 1, 10, SoundGroup.Music, 0, limit: 1);
            // what is in the trees
            Fx("shadow_groan", N + "shadow_groan_*", .95f, 2.2f, 46, true, .07f, limit: 4); Fx("shadow_seize", N + "shadow_seize_*", 1, 2, 30, false, 0); Fx("snow_drag", N + "snow_drag_*", 1, 2, 30, false, 0); Fx("snow_gust", N + "snow_gust_*", .8f, 4, 60, false);
            // U004-R2: doors with a voice of their own, the new events, the journal
            Fx("door_latch", N + "door_latch_*", .5f, 1, 18); Fx("door_strain", N + "door_strain_*", .42f, 1.2f, 24, true, .08f); Fx("door_slam", N + "door_slam_*", 1.15f, 2.4f, 48, true, .05f, limit: 2); Fx("door_bump", N + "door_bump_*", .5f, 1, 18); Fx("door_knock", N + "door_knock_*", 1.3f, 2.6f, 40, true, .03f, limit: 1);
            Fx("dog_bark", N + "dog_bark_*", 1.25f, 3, 60, true, .02f, limit: 1); Fx("stomp_above", N + "stomp_above_*", 1.2f, 2.6f, 40, true, .04f); Fx("step_above_light", N + "step_above_light_*", .7f, 2, 28, true, .04f);
            Fx("snowman_howl", N + "snowman_howl_*", 1.2f, 3, 70, false, .04f, limit: 1); Fx("snow_burst", N + "snow_burst_*", 1.1f, 2.5f, 50, false, .04f, limit: 2); Src("snow_roll", N + "snow_roll_*", 1, 2, 45); Fx("shadow_pass", N + "shadow_pass_*", .9f, 2.2f, 34, true, .06f, limit: 2);
            Add("whispers", N + "whispers_behind_*", .5f, true, .6f, 6, SoundGroup.Effects, .03f, 1, false, 1, false); Src("flies", N + "flies_loop_*", .32f, .35f, 5.5f);
            Fx("lantern_on", N + "lantern_on_*", .5f, 1, 12); Fx("lantern_off", N + "lantern_off_*", .45f, 1, 12); Fx("cloth_brush", N + "cloth_brush_*", .22f, .8f, 7, false, .08f);
            Add("pencil", N + "pencil_*", .32f, false, 1, 10, SoundGroup.Effects, .05f); Add("journal_open", N + "journal_open_*", .4f, false, 1, 10, SoundGroup.Effects, .04f); Add("journal_page", N + "page_turn_[0-9]", .4f, false, 1, 10, SoundGroup.Effects, .05f);
            Src("stove", G + "stove_fire_loop", .62f, 1.1f, 14); Src("clock", G + "clock_tick_loop", .34f, .8f, 11, 1, true); Src("clock_deep", G + "clock_tick_loop", .5f, 1, 15, .62f, true); Src("bulb_hum", N + "bulb_hum_loop*", .22f, .7f, 8); Src("draught", N + "draught_loop*", .42f, .8f, 9); Src("open_water", N + "open_water_loop*", .6f, 5, 60);
            Fx("trunk_crack", N + "trunk_crack_*", .6f, 4, 70, false, .08f); Fx("snow_fall", N + "snow_fall_*", .55f, 3, 50, false, .08f); Fx("roof_snow", N + "roof_snow_*", .7f, 2.5f, 40, false); Fx("ice_boom", N + "ice_boom_*", .9f, 14, 260, false, .06f); Fx("ice_tick", N + "ice_tick_*", .5f, 3, 40, false); Fx("branches", G + "branches_creak_*", .45f, 4, 60, false, .1f);
            // voices: Claire is close; the others are in the room
            foreach (var id in System.IO.File.ReadAllLines("Assets/Resources/Dialogue.txt").Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('|')[0])) { if (id[0] == 'c') Add("vo_" + id, N + "vo_" + id + "_[0-9]", .85f, false, 1, 10, SoundGroup.Voice, 0); else Add("vo_" + id, N + "vo_" + id + "_[0-9]", id[0] == 'e' ? 1.5f : 1.25f, true, 1.7f, 30, SoundGroup.Voice, 0, 1, true, 1); }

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
// the house can be moved (see Forest), so its acoustic boxes are a dynamic object, not part of a static scene
            foreach (var old in Object.FindObjectsByType<SteamAudioStaticMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Object.DestroyImmediate(old.gameObject);
            var body = Object.FindFirstObjectByType<SteamAudioDynamicObject>(); if (!body) return scene + ": nothing to export"; if (!body.asset) body.asset = Asset<SerializedData>($"Assets/Scenes/{scene}/{scene}_Acoustics.asset"); EditorUtility.SetDirty(body);
            SteamAudioManager.ExportDynamicObject(body, false); EditorUtility.SetDirty(body.asset); EditorSceneManager.MarkSceneDirty(sc); if (!EditorSceneManager.SaveScene(sc)) throw new System.Exception("not saved: " + at); AssetDatabase.SaveAssets();
            return $"{scene}: acoustic body {body.asset.name} {body.asset.data.Length} B, geometry {Object.FindObjectsByType<SteamAudioGeometry>(FindObjectsSortMode.None).Length}";
        }
    }
}
