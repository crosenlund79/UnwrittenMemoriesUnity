using System.Linq;
using UnityEngine;

namespace UnwrittenMemories
{
    /// What Claire understands, as the game remembers it. Stage follows her, never the other way round:
    /// 1 something is wrong, 2 contradictions, 3 someone is writing, 4 she is written (end of chapter one), 5 she writes back (later chapters).
    public static class Story
    {
        static GameState S => Game.I.State;
        public static bool Active => Game.I && Game.I.Mode == PlayMode.Story;
        public static int Stage => Game.I ? S.stage : 0;
        public static bool Has(string id) => Game.I && S.found.Contains(id);
        public static int Found => Game.I ? S.found.Count(id => Chapter.All.Any(f => f.id == id)) : 0;
        /// True exactly once per playthrough. Outside the story nothing is remembered, so everything is the first time.
        public static bool Once(string flag) { if (!Active) return true; if (S.flags.Contains(flag)) return false; S.flags.Add(flag); S.Save(); return true; }
        public static bool Did(string flag) => Game.I && S.flags.Contains(flag);

        public static void Begin() { S.stage = 1; S.found.Clear(); S.flags.Clear(); S.introSeen = false; S.hospitalEventSeen = false; S.Save(); }
        public static bool CanContinue => Game.I && S.stage > 0 && S.introSeen;

        /// She has read it. It goes into the manuscript, she reacts, and the world may move on a stage.
        public static void Collect(FragmentDef f, bool speak = true)
        {
            bool fresh = !Active || !S.found.Contains(f.id);
            if (Active && fresh) { S.found.Add(f.id); S.Save(); if (f.id != Chapter.Next.id) Game.I.UI.Note($"Added to the manuscript  ·  {Found} of {Chapter.Count}"); }
            if (!fresh) return;
            if (speak && !string.IsNullOrEmpty(f.subtitle)) Sound.I.Speak(f.voice, f.subtitle);
            After(f.after); Advance();
        }
        /// The old drafts notice when she learns something about them.
        static void After(string what)
        {
            var cam = PlayerController.I ? PlayerController.I.cam.transform : null;
            if (what == "shadow") { if (cam) Sound.I.Play("shadow_whisper_ear", cam.position + cam.right * .4f, .8f, 2.5f); if (ShadowHaunt.I && ShadowHaunt.I.Ready) ShadowHaunt.I.Spawn(Personality.Watcher, true); }
            else if (what == "ghost" && Detector.I) Detector.I.Ghost(Detector.GhostKind.OnYou, 5);
        }

        public static void Advance()
        {
            if (!Active) return; int was = S.stage;
            if (S.stage == 1 && Has("photo_family") && Found >= 4) S.stage = 2;
            if (S.stage == 2 && Has("candles") && new[] { "start_again", "not_decided", "alt_opening" }.Count(Has) >= 2) S.stage = 3;
            if (S.stage != was) { S.Save(); Debug.Log($"Story: stage {was} -> {S.stage}"); }
        }
        public static void Finish() { if (S.stage < 4) { S.stage = 4; S.Save(); } }
        public static void Visited(string door) { if (Active && !string.IsNullOrEmpty(door) && !S.flags.Contains("visited_" + door)) { S.flags.Add("visited_" + door); S.Save(); } }
    }

    /// The manuscript on the cabin desk: everything she has recovered, in the author's order, with the gaps left showing.
    public class ManuscriptDesk : Interactable
    {
        public override void Use() { Sound.I.Play("paper", transform.position); Game.I.UI.ShowManuscript(); }
    }
}
