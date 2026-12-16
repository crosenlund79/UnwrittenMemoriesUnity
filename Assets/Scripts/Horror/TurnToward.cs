using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Something heard from a corner of a small room, so she turns that way. Plays once when she has come inside.
    public class TurnToward : MonoBehaviour
    {
        public Transform source, inside; public string cue = "cabin_creak"; public float delay = 3.5f; bool done; float inAt = -1;
        void Update()
        {
            if (done || !PlayerController.I) return; bool i = Vector3.Distance(PlayerController.I.transform.position, inside.position) < 1.8f; if (i && inAt < 0) inAt = Time.time; if (!i) inAt = -1;
            if (inAt > 0 && Time.time - inAt > delay && Look.Angle(source.position) > 100) { done = true; Sound.I.Play(cue, source.position); }
        }
    }
}
