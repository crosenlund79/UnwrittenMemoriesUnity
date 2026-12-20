using System;
using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// An authored beat: on one chosen flick of one switch, the room that returns with the light differs from the one that went dark. Never random, never twice, kept in the save.
    /// Add a component, a switch, a story stage and the things that change.
    public class SwitchAnomaly : MonoBehaviour
    {
        [Serializable] public class Change { public Transform thing; public Transform becomes; public GameObject vanish, appear; }
        public string id = "anomaly"; public WallSwitch trigger; [Tooltip("Story stages in which it may happen.")] public int from = 6, to = 99; public Change[] changes; public string line; public float lineAfter = 1.4f;
        bool done; readonly System.Collections.Generic.List<(Transform t, Vector3 p, Quaternion r)> before = new();
        void OnEnable() => WallSwitch.Flicked += Flick;
        void OnDisable() => WallSwitch.Flicked -= Flick;
        void Start() { if (Game.I.Mode == PlayMode.Story && Game.I.State.Has(id)) { done = true; Apply(); } }
        void Flick(WallSwitch s, bool on)
        {
            if (done || s != trigger || !on || Game.I.Mode != PlayMode.Story || Game.I.State.stage < from || Game.I.State.stage > to) return;
            done = true; Game.I.State.Once(id); Apply(); StartCoroutine(After());   // the bulb needs a moment to warm: the change is already there when it does
        }
        void Apply() { before.Clear(); foreach (var c in changes) { if (c.thing) before.Add((c.thing, c.thing.localPosition, c.thing.localRotation)); if (c.thing && c.becomes) c.thing.SetPositionAndRotation(c.becomes.position, c.becomes.rotation); if (c.vanish) c.vanish.SetActive(false); if (c.appear) c.appear.SetActive(true); } }
        public bool Done => done;
        /// Developer tools: make it happen now, or as though it never had.
        public void Force() { if (done) Undo(); done = true; Game.I.State.Once(id); Apply(); StartCoroutine(After()); }
        public void Undo() { if (!done) return; done = false; Game.I.State.flags.Remove(id); foreach (var (t, p, r) in before) { t.localPosition = p; t.localRotation = r; } foreach (var c in changes) { if (c.vanish) c.vanish.SetActive(true); if (c.appear) c.appear.SetActive(false); } }
        IEnumerator After() { Sound.I.Play("room_gone", trigger.transform.position, .5f); yield return new WaitForSeconds(lineAfter); Dialogue.I.Claire(line, 6); }
    }
}
