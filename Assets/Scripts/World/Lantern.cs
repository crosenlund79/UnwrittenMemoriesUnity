using UnityEngine;

namespace UnwrittenMemories
{
    /// A candle in a lantern, lit and put out by hand like any lamp: the little door, the match, the breath.
    public class Lantern : Interactable
    {
        public Lamp lamp;
        void Start() => prompt = lamp && lamp.Lit ? "Put out the lantern" : "Light the lantern";
        public override void Use()
        {
            if (!lamp) return; bool on = !lamp.Lit; Sound.I.Play(on ? "lantern_on" : "lantern_off", transform.position + Vector3.up * .2f); if (on) lamp.Flare(.5f); lamp.Set(on, on);
            prompt = on ? "Put out the lantern" : "Light the lantern";
        }
    }
}
