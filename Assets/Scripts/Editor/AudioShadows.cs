namespace UnwrittenMemories.EditorTools
{
    /// The Shadows of Death's cues (tools/generate_u001_shadow_audio.py, manifest Docs/audio_u001_manifest.csv).
    /// Whispers at her ear, the tinnitus and the blow are in the voice group, so they survive the silence that ducks everything else.
    public static partial class AudioSetup
    {
        static void Shadows()
        {
            const string U = "Assets/Audio/Generated/U001/";
            // the detector, in her hand
            foreach (var n in new[] { "ping", "chirp", "tick" }) Add("det_" + n, U + $"det_{n}_*", n == "tick" ? .35f : .5f, true, .3f, 6, SoundGroup.Effects, .015f, 1, false, 4, false);
            Add("det_trill", U + "det_trill_*", .45f, true, .3f, 6, SoundGroup.Effects, .02f, 1, false, 1, false); Add("det_static", U + "det_static_*", .5f, true, .3f, 6, SoundGroup.Effects, .03f, 1, false, 2, false); Add("det_ghost", U + "det_ghost_*", .5f, true, .3f, 6, SoundGroup.Effects, .03f, 1, false, 1, false);
            Near("det_raise", U + "det_raise_*", .5f); Near("det_lower", U + "det_lower_*", .45f); Near("det_power_on", U + "det_power_on_*", .4f); Add("det_hum", U + "det_hum_loop_1", .16f, true, .3f, 4, SoundGroup.Effects, 0, 1, false, 1, false);
            // the shadows
            Fx("shadow_crawl", U + "shadow_crawl_*", .7f, 1, 22, true, .08f, 1, 3); Fx("shadow_ceiling", U + "shadow_ceiling_*", .7f, 1, 22, true, .08f, 1, 3); Fx("shadow_leaves", U + "shadow_leaves_*", .7f, 1, 26, false, .08f, 1, 3);
            Fx("shadow_joint", U + "shadow_joint_*", .75f, .6f, 14, true, .1f, 1, 3); Fx("shadow_bend", U + "shadow_bend_*", .6f, .6f, 12, true, .08f, 1, 2); Fx("shadow_slide", U + "shadow_slide_*", .55f, .6f, 12, true, .06f);
            Fx("shadow_step", U + "shadow_step_*", .55f, .8f, 16, true, .06f, 1, 3); Fx("shadow_knock", U + "shadow_knock_*", .7f, 1, 25); Fx("shadow_click", U + "shadow_click_*", .55f, .6f, 12, true, .08f, 1, 2);
            Near("shadow_breath", U + "shadow_breath_*", .6f, .3f, 6); Fx("shadow_whispers_many", U + "shadow_whispers_many_*", .6f, 1, 16, true, .03f, 1, 2); Add("shadow_whisper", U + "shadow_whisper_*", .55f, true, .5f, 10, SoundGroup.Effects, .03f, 1, true, 2);
            Fx("shadow_rush", U + "shadow_rush_*", .95f, 1, 30, false, .05f, 1, 2); Near("shadow_dissolve", U + "shadow_dissolve_*", .8f, .4f, 10);
            Add("shadow_whisper_ear", U + "shadow_whisper_*", .6f, true, .25f, 4, SoundGroup.Voice, .03f, 1, false, 2, false);
            Add("vo_shadow_claire", U + "vo_shadow_claire_*", .55f, true, .25f, 4, SoundGroup.Voice, 0, 1, false, 1, false); Add("vo_shadow_who", U + "vo_shadow_who_*", .55f, true, .25f, 4, SoundGroup.Voice, 0, 1, false, 1, false);
            Add("blackout_hit", U + "blackout_hit_*", .9f, false, 1, 10, SoundGroup.Voice, .02f); Add("silence_ring", U + "silence_ring_loop_1", .3f, false, 1, 10, SoundGroup.Voice, 0); Add("shadow_presence", U + "shadow_presence_loop_1", .45f, false, 1, 10, SoundGroup.Effects, 0);
            // Claire
            foreach (var n in new[] { "ceiling", "not_there", "dont_turn", "where_am_i", "so_quiet" }) Vo("vo_claire_" + n, U + "vo_claire_" + n + "_*");
        }
    }
}
