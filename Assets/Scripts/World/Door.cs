using System;
using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// A real door on real hinges, shared by everyone who lives here. Claire opens it away from herself; the family just opens it.
    public class Door : Interactable
    {
        public Transform leaf; public float angle = 92, seconds = 1.3f; public bool locked, open, heavy; public string lockedLine;
        bool moving; float now; Coroutine swing;
        /// Raised every frame a leaf moves, so that lamps nearby redraw their shadows.
        public static event Action<Vector3> Moved;
        public bool Ajar => Mathf.Abs(now) > 12; public override bool Available => enabled && !moving;
        public Vector3 Handle => leaf.position + leaf.right * .5f + Vector3.up;

        void Awake() { if (open) Set(angle); prompt = open ? "Close" : "Open"; }
        void Set(float a) { now = a; leaf.localRotation = Quaternion.Euler(0, a, 0); }
        public override void Use()
        {
            if (locked) { StartCoroutine(Rattle()); return; }
            float side = 1; if (PlayerController.I) side = transform.InverseTransformPoint(PlayerController.I.transform.position).z > 0 ? 1 : -1;
            Go(!open, Mathf.Abs(angle) * side, seconds, 1);
        }
        /// Opened or shut by someone Claire cannot see, towards the side they are coming from.
        public void Set(bool o, Vector3 from, float volume = 1) { if (o == open && !moving) return; float side = transform.InverseTransformPoint(from).z > 0 ? 1 : -1; Go(o, Mathf.Abs(angle) * side, seconds * 1.1f, volume); }
        public void Snap(bool o, float a = 0) { open = o; Set(o ? a == 0 ? angle : a : 0); prompt = o ? "Close" : "Open"; }
        void Go(bool o, float to, float s, float volume) { open = o; prompt = o ? "Close" : "Open"; if (swing != null) StopCoroutine(swing); swing = StartCoroutine(Swing(o ? to : 0, s, volume)); }

        IEnumerator Swing(float to, float s, float volume)
        {
            moving = true; bool closing = Mathf.Approximately(to, 0); Sound.I.Play(closing ? "door_creak" : "door_open", Handle, (closing ? .5f : 1) * volume); if (!closing && heavy) Sound.I.Play("door_creak", Handle, .8f * volume);
            float from = now; for (float t = 0; t < 1; t += Time.deltaTime / s) { float e = t * t * (3 - 2 * t); Set(Mathf.Lerp(from, to, e)); Moved?.Invoke(transform.position); yield return null; }
            Set(to); Moved?.Invoke(transform.position); if (closing) Sound.I.Play("door_close", Handle, volume); moving = false;
        }
        IEnumerator Rattle()
        {
            moving = true; Sound.I.Play("door_locked", Handle);
            for (float t = 0; t < .5f; t += Time.deltaTime) { leaf.localRotation = Quaternion.Euler(0, now + Mathf.Sin(t * 52) * .5f * (1 - t * 2), 0); yield return null; }
            Set(now); if (Game.I.State.Once("locked " + name)) Dialogue.I.Claire(lockedLine); yield return new WaitForSeconds(.5f); moving = false;
        }
    }
}
