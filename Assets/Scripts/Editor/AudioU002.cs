namespace UnwrittenMemories.EditorTools
{
    /// U002's cues (Tools/generate_u002_audio.py, manifest Docs/audio_u002_manifest.csv): Claire's chapter-one lines, the family in the garden,
    /// the typewriter, Sunday's afternoon and the white past its edge.
    public static partial class AudioSetup
    {
        static void U002()
        {
            const string U = "Assets/Audio/Generated/U002/";
            foreach (var n in new[] { "mirror", "notes", "device", "sunday_home", "photo_family", "card", "edge", "sunday_changed", "candles", "start_again", "not_decided", "in_case", "him", "not_yet", "home", "never_locked", "outside", "rooms_change", "go_home", "typewriter", "read_ahead", "said_i_would" })
                Vo("vo_u2_" + n, U + $"vo_u2_{n}_*");
            // the family: in the world, behind the hedge, carried on the afternoon air
            foreach (var n in new[] { "vo_mum_outside", "vo_dad_candles", "vo_mum_clara" }) Add(n, U + n + "_*", .55f, true, 3, 40, SoundGroup.Voice, .02f, 1, true, 1);
            Fx("party_murmur", U + "party_murmur_*", .45f, 3, 40, true, .03f, 1, 1);
            // the typewriter that types by itself, and the paper
            Fx("typewriter_keys", U + "typewriter_keys_*", .7f, .6f, 16, true, .04f, 1, 2); Fx("typewriter_bell", U + "typewriter_bell_*", .6f, .6f, 16, true, .03f, 1, 2); Fx("typewriter_key", U + "typewriter_key_*", .45f, .5f, 12, true, .08f, 1, 3);
            Near("pencil_strike", U + "pencil_strike_*", .5f); Near("photo_take", U + "photo_take_*", .5f);
            // Sunday
            Bed("sunday_garden", U + "sunday_garden_loop_1", .5f); Bed("sunday_room", U + "sunday_room_loop_1", .45f); Bed("void", U + "void_loop_1", .5f);
            Src("radio_waltz", U + "radio_waltz_loop_1", .32f, .5f, 9);
            Add("void_whiteout", U + "void_whiteout_*", .7f, false, 1, 10, SoundGroup.Voice, 0); Add("end_chord", U + "end_chord_1", .5f, false, 1, 10, SoundGroup.Music, 0);
        }
    }
}
