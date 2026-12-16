using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// A one-shot trigger volume: the player walks in, something happens.
    public class TriggerZone : MonoBehaviour
    {
        public UnityEngine.Events.UnityEvent onEnter; public bool once = true; public bool Inside { get; private set; } bool fired;
        void Update()
        {
            if (!PlayerController.I) return; var b = GetComponent<BoxCollider>(); if (!b) return; var p = transform.InverseTransformPoint(PlayerController.I.transform.position + Vector3.up) - b.center; var h = b.size / 2;
            bool now = Mathf.Abs(p.x) < h.x && Mathf.Abs(p.y) < h.y && Mathf.Abs(p.z) < h.z; if (now && !Inside && (!once || !fired)) { fired = true; onEnter?.Invoke(); } Inside = now;
        }
    }
}
