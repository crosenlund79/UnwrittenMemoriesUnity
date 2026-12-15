using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// A space with its own air. The innermost zone around the listener wins; beds cross-fade as you walk between them.
    public class AmbienceZone : MonoBehaviour
    {
        [System.Serializable] public class Bed { public string cue; public float volume = 1; }
        public Vector3 size = new(4, 3, 4); public int priority; public Bed[] beds; public float fade = 1.1f;
        static readonly List<AmbienceZone> all = new(); static AmbienceZone current; static readonly Dictionary<string, LoopHandle> running = new(); static int frame = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { all.Clear(); running.Clear(); current = null; frame = -1; }
        void OnEnable() => all.Add(this);
        void OnDisable() { all.Remove(this); if (current == this) current = null; if (all.Count == 0) { foreach (var h in running.Values) h.Stop(.5f); running.Clear(); } }
        bool Holds(Vector3 p) { p = transform.InverseTransformPoint(p); return Mathf.Abs(p.x) < size.x / 2 && Mathf.Abs(p.y) < size.y / 2 && Mathf.Abs(p.z) < size.z / 2; }

        void Update()
        {
            if (frame == Time.frameCount) return; frame = Time.frameCount; var cam = Camera.main; if (!cam || Game.I.Busy) return; AmbienceZone best = null;
            foreach (var z in all) if (z.Holds(cam.transform.position) && (!best || z.priority > best.priority)) best = z;
            if (!best) return; current = best;
            foreach (var b in best.beds) { if (!running.TryGetValue(b.cue, out var h) || !h.Alive) { h = Sound.I.Loop(b.cue, Vector3.zero, .01f); h.Volume = 0; running[b.cue] = h; } }
            foreach (var kv in running) { float want = 0; foreach (var b in best.beds) if (b.cue == kv.Key) want = b.volume; kv.Value.Volume = Mathf.MoveTowards(kv.Value.Volume, want, Time.deltaTime / best.fade); }
        }
        void OnDrawGizmosSelected() { Gizmos.matrix = transform.localToWorldMatrix; Gizmos.color = new Color(.4f, .8f, 1, .4f); Gizmos.DrawWireCube(Vector3.zero, size); }
    }
}
