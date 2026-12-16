using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// The U001 experiments' cues: ElevenLabs takes in Generated/U001 (see Docs/audio_u001_manifest.csv) and the Godot project's recordings in Legacy.
    public static partial class AudioSetup
    {
        const string U = "Assets/Audio/Generated/U001/", LE = "Assets/Audio/Legacy/Effects/", LA = "Assets/Audio/Legacy/Ambience/", LV = "Assets/Audio/Legacy/Voice/", LB = "Assets/Audio/Legacy/Body/";
        static void Vo(string n, string f, float v = 1) => Add(n, f, v, false, 1, 10, SoundGroup.Voice, 0);
        static void Near(string n, string f, float v, float min = .4f, float max = 8) => Add(n, f, v, true, min, max, SoundGroup.Effects, .03f, 1, false, 3, false);

        static void U001()
        {
            // Claire
            Vo("vo_claire_sink_after", LV + "vo_claire_sink_after_*"); Vo("vo_claire_carnival_after", LV + "vo_claire_carnival_after_*"); Vo("vo_claire_cane_after", LV + "vo_claire_cane_after_*"); Vo("vo_claire_burn_after", U + "vo_claire_nobody_here_*");
            foreach (var n in new[] { "hear_that", "cant_move", "go_away", "dont_look_down", "need_air", "been_here", "they_moved" }) Vo("vo_claire_" + n, U + "vo_claire_" + n + "_*");
            Fx("claire_gasp", LB + "claire_gasp_*", .7f, .5f, 6, false); Near("claire_wake", LB + "claire_wake_*", .6f); Near("breath_panic", U + "breath_panic_*", .55f);
            // shared
            Fx("step_above", U + "step_above_?", .9f, 2, 30, true, .05f, 1, 6); Fx("step_above_heavy", U + "step_above_heavy_*", 1, 2, 40, true, .05f, 1, 6); Fx("ceiling_strain", U + "ceiling_strain_*", .7f, 2, 25); Fx("dust_trickle", U + "dust_trickle_*", .5f, 1, 10);
            Fx("mannequin_knock", LE + "mq_collapse_clatter_* " + LE + "mannequin_settle_*", .55f, 1, 18, true, .1f, 1, 6);
            Fx("mannequin_creak", U + "mannequin_joint_creak_* " + LE + "mannequin_creak_*", .45f, .8f, 14, true, .08f); Fx("mannequin_fingers", U + "mannequin_fingers_*", .4f, .6f, 10, true, .08f); Fx("mannequin_step", LE + "mannequin_step_*", .5f, 1, 16, true, .06f);
            Fx("mannequin_collapse", U + "mannequin_collapse_* " + LE + "mq_collapse_heavy_*", .95f, 1.2f, 30, true, .05f, 1, 4); Fx("mannequin_shoot", U + "mannequin_shoot_up_*", 1, 1, 20);
            Fx("whispers_close", U + "whispers_close_*", .5f, 1, 18, true, .03f); Near("whisper_ear", U + "whisper_ear_*", .55f, .3f, 4); Near("breath_behind", U + "breath_behind_*", .6f, .3f, 5); Fx("breath_close", U + "breath_close_*", .6f, .3f, 5, false);
            Fx("child_crying", U + "child_crying_* " + LA + "amb_sobbing", .55f, 2, 30, true, .03f); Fx("girl_giggle", U + "girl_giggle_far_* " + LA + "amb_child_laughter", .5f, 3, 40, true, .03f);
            // 01 sink
            Fx("drain_gurgle", U + "drain_gurgle_* " + LE + "enc_drain_gurgle_*", .75f, .5f, 12); Fx("drain_scratch", LE + "enc_drain_scratch_*", .7f, .4f, 10); Fx("spiders_rise", U + "spiders_drain_rise_*", .85f, .4f, 10); Src("spiders_mass", U + "spiders_porcelain_mass_*", .75f, .4f, 8);
            Fx("spider_skitter", U + "spider_skitter_* " + LE + "spider_skitter_*", .45f, .3f, 6, true, .1f, 1, 6); Add("woozy", U + "woozy_drone_loop_1", .55f, false, 1, 10, SoundGroup.Effects, 0);
            // 02 carnival
            Src("carnival_buzz", U + "carnival_lights_buzz_loop_1", .5f, 2, 20); Src("carnival_music", "Assets/Audio/Legacy/Music/carnival_music_loop_1", .38f, 8, 90, 1, true); Fx("carnival_cut", U + "carnival_power_cut_*", 1, 2, 40);
            Fx("carnival_far_laugh", U + "carnival_far_laugh_* " + LE + "carnival_laughter_clown_distant", .8f, 6, 120, true, .02f); Fx("clown_horn", U + "clown_horn_close_* " + LE + "carnival_mannequin_horn", 1, .6f, 25); Fx("clown_laugh", U + "clown_laugh_close_* " + LE + "carnival_mannequin_laugh", 1, .6f, 25);
            // 03 burn ward
            Src("breath_blanket", U + "breath_under_blanket_*", .65f, .6f, 9); Src("fire_roar_far", U + "fire_roar_behind_loop_1", .6f, 3, 30); Fx("scream_blanket", U + "scream_under_blanket_* " + LE + "enc_scream_muffled_*", .85f, 1, 25, true, .03f);
            Fx("blanket_struggle", U + "blanket_struggle_*", .6f, .6f, 10); Fx("fire_flare", U + "fire_flare_* " + LE + "enc_fire_ignite_*", .75f, 2, 30); Src("fire_crackle", LE + "enc_fire_crackle_*", .4f, 2, 20);
            // 04 cane
            Fx("cane_take", LE + "cane_interact " + U + "cane_tap_*", .7f, .6f, 10); Fx("shout_man", U + "shout_man_run_* " + LE + "enc_scream_man_*", 1, 2, 45, true, .03f, 1, 2); Fx("scream_woman", U + "scream_woman_run_* " + LE + "enc_scream_woman_*", 1, 2, 45, true, .03f, 1, 2); Fx("scream_child", U + "scream_child_run_* " + LE + "enc_scream_child_*", 1, 2, 45, true, .03f, 1, 2);
            Fx("run_adult", U + "run_step_adult_*", .8f, 1.5f, 35, true, .06f, 1, 8); Fx("run_child", U + "run_step_child_*", .7f, 1.5f, 30, true, .06f, 1, 6); Fx("door_pound", U + "door_pound_* " + "Assets/Audio/Legacy/Doors/door_pound_*", 1, 2, 45, true, .05f, 1, 4); Fx("door_yank", U + "door_yank_*", .95f, 2, 40, true, .05f);
            // 05 maze
            Fx("camera_take", U + "camera_raise_1", .5f, .5f, 6, false); Near("camera_raise", U + "camera_raise_1", .45f); Near("camera_lower", U + "camera_lower_1", .45f); Add("viewfinder_whir", U + "viewfinder_whir_loop_1", .18f, false, 1, 10, SoundGroup.Effects, 0);
            Fx("wood_crack", U + "wood_crack_violent_*", 1, 2, 50, true, .03f); Fx("lunge_rush", U + "lunge_rush_*", 1, 1, 30); Near("dust_rush", U + "dust_rush_past_*", 1, .5f, 10); Fx("dust_settle", U + "dust_settle_1", .6f, .5f, 8);
            Bed("maze_air", U + "dark_air_loop_1", .35f);
            // 06 balancing
            Near("rope_strain", U + "rope_strain_* " + LE + "m1_rope_strain_*", .6f, .5f, 6); Fx("floor_open", U + "floor_drop_open_*", 1, 3, 60); Src("wind_height", U + "wind_height_loop_1", .8f, 5, 120); Src("birds_below", U + "birds_far_below_loop_1", .6f, 60, 600);
            Fx("wind_gust", LE + "m1_gust_*", .8f, 5, 80, false); Near("fall_rush", U + "fall_rush_1 " + LE + "m1_fall_rush_1", 1, .5f, 8); Bed("attic_air", D + "bed_wind_muffled", .3f);
            // 07 drowning
            Src("water_inflow", U + "water_inflow_loop_1", .7f, 2, 30); Src("tunnel_water", U + "tunnel_water_loop_1", .5f, 3, 40, 1, true); Add("underwater", U + "underwater_loop_1", .7f, false, 1, 10, SoundGroup.Effects, 0); Near("bubbles", U + "bubbles_exhale_* " + LE + "m5_bubbles_*", .6f);
            Near("submerge", U + "submerge_1", .8f); Near("surface_gasp", U + "surface_gasp_*", .8f); Fx("wade_step", U + "wade_step_*", .5f, 1, 14, true, .06f, 1, 5); Fx("pipe_groan", U + "pipe_groan_*", .7f, 3, 40);
            // 08 sound maze
            Src("music_box", U + "music_box_loop_1", .8f, 1, 26, 1, true); Fx("bare_step", U + "bare_step_* " + "Assets/Audio/Legacy/Footsteps/m6_bare_step_*", .55f, 1, 18, true, .05f, 1, 4); Fx("clown_beep", U + "vo_clown_beep_beep_*", 1, 1, 30, true, 0, 1, 1);
            // 09 sleep paralysis
            Bed("bedroom_night", U + "bedroom_night_loop_1", .35f); Src("pressure_drone", U + "pressure_drone_loop_1", .55f, 1, 10); Fx("bedroom_step", U + "bedroom_step_*", .75f, 1, 18, true, .04f); Fx("mattress_sit", U + "mattress_sit_*", .9f, .5f, 8); Fx("mattress_rise", U + "mattress_rise_1", .7f, .5f, 8);
            // 10 forest
            Add("forest_birds", U + "forest_day_birds_loop_1", .55f, false, 1, 10, SoundGroup.Ambience, 0); Add("forest_wind", U + "forest_day_wind_loop_1", .45f, false, 1, 10, SoundGroup.Ambience, 0); Add("forest_still", U + "forest_dusk_still_loop_1", .4f, false, 1, 10, SoundGroup.Ambience, 0);
            Fx("branch_snap", U + "branch_snap_behind_*", .85f, 3, 50, false, .08f); Fx("crow_far", U + "crow_far_1", .5f, 10, 150, false); Fx("woodpecker", U + "woodpecker_far_1", .45f, 10, 150, false);
        }
    }
}
