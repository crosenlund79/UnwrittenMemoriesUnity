using UnityEngine;

namespace UnwrittenMemories
{
    /// A sink tap: squeak, water, and a drip that never quite stops.
    public class Tap : Interactable
    {
        public Transform spout; public GameObject stream; LoopHandle run; bool on;
        void Start() { prompt = "Turn"; if (stream) stream.SetActive(false); }
        public override void Use()
        {
            on = !on; Sound.I.Play("tap_squeak", spout.position); if (stream) stream.SetActive(on);
            if (on) run = Sound.I.Loop("tap_run", spout.position, .4f); else { run?.Stop(.3f); run = null; }
        }
        void OnDisable() { run?.Stop(0); run = null; }
    }
}
