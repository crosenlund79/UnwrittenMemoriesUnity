using UnityEngine;

namespace UnwrittenMemories
{
    /// Touch something: a sound, perhaps a thought. Claire says it once and does not repeat herself.
    public class Examine : Interactable
    {
        public string cue, line, flag; public float rest = 1.2f; float next;
        public override bool Available => enabled && Time.time >= next;
        public override void Use() { next = Time.time + rest; if (!string.IsNullOrEmpty(cue)) Sound.I.Play(cue, transform.position); if (!string.IsNullOrEmpty(flag)) Game.I.State.Once(flag); if (Game.I.State.Once("seen " + line)) Dialogue.I.Claire(line); }
    }
}
