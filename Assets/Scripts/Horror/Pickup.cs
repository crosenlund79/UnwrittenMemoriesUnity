using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Picks something up: it disappears from the world and tells whoever is listening.
    public class Pickup : Interactable
    {
        public string cue = "paper"; public UnityEngine.Events.UnityEvent onTake;
        public override void Use() { Sound.I.Play(cue, transform.position); onTake?.Invoke(); gameObject.SetActive(false); }
    }
}
