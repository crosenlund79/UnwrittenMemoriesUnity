using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    static class Look
    {
        /// The player has control: the scene has been entered and the fade has begun.
        public static bool Ready => PlayerController.I && !PlayerController.I.Locked && Game.I && !Game.I.Busy;
        public static Transform Cam => PlayerController.I ? PlayerController.I.cam.transform : null;
        public static float Angle(Vector3 at) { var c = Cam; return c ? Vector3.Angle(c.forward, at - c.position) : 180; }
        public static float Flat(Vector3 at) { var p = PlayerController.I; if (!p) return 999; var d = at - p.transform.position; d.y = 0; return d.magnitude; }
        /// line of sight from the eye; the thing being looked at (self) does not block the view of itself
        public static bool Clear(Vector3 at, Transform self = null) { var c = Cam; return c && (!Physics.Linecast(c.position, at, out var hit, ~((1 << 2) | (1 << 31)), QueryTriggerInteraction.Ignore) || self && hit.transform.IsChildOf(self)); }
        public static void Say(string cue, float delay = 0) { if (Sound.I) Sound.I.StartCoroutine(SayLater(cue, delay)); }
        static IEnumerator SayLater(string cue, float d) { if (d > 0) yield return new WaitForSeconds(d); Sound.I.Speak(cue, null); }
    }

}
