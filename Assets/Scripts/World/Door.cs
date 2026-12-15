using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace UnwrittenMemories
{
    /// Hinged door: opens away from the player, refuses when locked, or leads to another environment.
    public class Door : Interactable
    {
        public Transform leaf; public float angle = 96, seconds = 1.5f; public bool locked, open, heavy;
        public bool travels; public EnvironmentId destination; public string entry; public string lockedVoice; [TextArea] public string lockedSubtitle; public string memoryId;
        public UnityEvent onTried; bool moving, said; float now;
        public override bool Available => enabled && !moving;

        void Start() { if (open) Set(angle); prompt = travels ? "Enter" : open ? "Close" : "Open"; }
        void Set(float a) { now = a; leaf.localRotation = Quaternion.Euler(0, a, 0); }

        public override void Use()
        {
            if (locked) { StartCoroutine(Rattle()); return; }
            if (travels) { StartCoroutine(Leave()); return; }
            float side = 1; if (PlayerController.I) side = transform.InverseTransformPoint(PlayerController.I.transform.position).z > 0 ? 1 : -1;
            StartCoroutine(Swing(open ? 0 : Mathf.Abs(angle) * side, seconds)); open = !open; prompt = open ? "Close" : "Open";
        }
        public void SetOpen(bool o, float s) { if (o != open) { open = o; prompt = o ? "Close" : "Open"; StartCoroutine(Swing(o ? angle : 0, s)); } }

        IEnumerator Swing(float to, float s)
        {
            moving = true; bool closing = Mathf.Approximately(to, 0); Vector3 p = leaf.position + leaf.right * .5f + Vector3.up;
            Sound.I.Play(closing ? "door_creak" : "door_open", p, closing ? .5f : 1); if (!closing && heavy) Sound.I.Play("door_creak", p, .8f);
            float from = now; for (float t = 0; t < 1; t += Time.deltaTime / s) { float e = t * t * (3 - 2 * t); Set(Mathf.Lerp(from, to, e)); yield return null; }
            Set(to); if (closing) Sound.I.Play("door_close", p); moving = false;
        }
        IEnumerator Rattle()
        {
            moving = true; Sound.I.Play("door_locked", transform.position + Vector3.up); if (!string.IsNullOrEmpty(memoryId)) Game.I.State.Memory(memoryId);
            for (float t = 0; t < .5f; t += Time.deltaTime) { leaf.localRotation = Quaternion.Euler(0, now + Mathf.Sin(t * 52) * .5f * (1 - t * 2), 0); yield return null; }
            Set(now); onTried?.Invoke(); if (!said && !string.IsNullOrEmpty(lockedSubtitle)) { said = true; yield return new WaitForSeconds(.5f); Sound.I.Speak(lockedVoice, lockedSubtitle); }
            yield return new WaitForSeconds(.4f); moving = false;
        }
        IEnumerator Leave()
        {
            moving = true; Sound.I.Play("door_open", transform.position + Vector3.up); if (leaf && !open) StartCoroutine(Swing(angle, seconds));
            yield return new WaitForSeconds(.7f); Game.I.Go(destination, Game.I.Mode == PlayMode.Menu ? PlayMode.Showcase : Game.I.Mode, entry);
        }
    }
}
