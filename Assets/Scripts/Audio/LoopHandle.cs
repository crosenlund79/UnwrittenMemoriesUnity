using UnityEngine;

namespace UnwrittenMemories
{
    /// A running loop. Stop() is safe at any time, including after a transition has already removed the voice.
    public class LoopHandle
    {
        public AudioSource Source; public float Volume = 1; internal float gain, rate, goal = 1; internal Cue cue; internal float baseVolume; public Transform Follow;
        public bool Alive => Source;
        public void Stop(float fade) { goal = 0; rate = fade <= 0 ? 1e6f : 1 / fade; if (fade <= 0 && Source) { Sound.Retire(Source.gameObject); Source = null; } }
        public void MoveTo(Vector3 p) { if (Source) Source.transform.position = p; }
    }
}
