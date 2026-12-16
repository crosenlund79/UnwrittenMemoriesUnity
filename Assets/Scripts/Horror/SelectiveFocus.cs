using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Distance blur that eases as she nears what she is looking at: far figures stay hard to read until approached. Near things are never soft.
    public class SelectiveFocus : MonoBehaviour
    {
        public float start = 11, span = 28, follow = .6f; float now;
        void OnEnable() => now = start;
        void Update()
        {
            if (!Perception.I || !PlayerController.I) return; var cam = PlayerController.I.cam.transform; float want = start;
            if (Physics.Raycast(cam.position, cam.forward, out var h, 80, ~(1 << 2), QueryTriggerInteraction.Ignore)) want = Mathf.Clamp(h.distance * 1.35f, start, start * 2.2f);
            now = Mathf.Lerp(now, want, 1 - Mathf.Exp(-follow * Time.deltaTime)); Perception.I.farStart = now; Perception.I.farEnd = now + span;
        }
        void OnDisable() { if (Perception.I) Perception.I.farStart = Perception.I.farEnd = 0; }
    }
}
