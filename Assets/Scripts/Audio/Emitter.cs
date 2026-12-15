using UnityEngine;

namespace UnwrittenMemories
{
    /// A looping source in the world: water under the pier, a tube's hum, the stove.
    public class Emitter : MonoBehaviour
    {
        public string cue; public float volume = 1, fade = 2; LoopHandle h;
        void OnEnable() { if (Sound.I && Game.I && !Game.I.Busy) Begin(); }
        void Start() => Begin();
        void Begin() { if (h == null || !h.Alive) { h = Sound.I.Loop(cue, transform.position, fade); h.Volume = volume; } }
        void Update() { if (h != null) h.Volume = volume; }
        void OnDisable() { h?.Stop(.4f); h = null; }
    }
}
