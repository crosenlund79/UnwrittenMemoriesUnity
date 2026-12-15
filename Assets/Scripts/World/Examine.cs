using UnityEngine;

namespace UnwrittenMemories
{
    /// Touch something: a sound, perhaps a thought. Claire says it once and does not repeat herself.
    public class Examine : Interactable
    {
        public string cue; public string voice; [TextArea] public string subtitle; public float rest = 1.2f; bool said; float next;
        public override bool Available => enabled && Time.time >= next;
        public override void Use()
        {
            next = Time.time + rest; if (!string.IsNullOrEmpty(cue)) Sound.I.Play(cue, transform.position);
            if (!said && !string.IsNullOrEmpty(subtitle)) { said = true; Sound.I.Speak(voice, subtitle); }
        }
    }
}
