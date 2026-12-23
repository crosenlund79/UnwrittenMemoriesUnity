using System;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Long hair that lags, swings and settles. Works on the bone chains the hair was made with; the strands themselves are untouched.
    /// Each bone is a pulled point that wants its authored place, keeps its length and stays out of the neck, shoulders and chest.
    [DefaultExecutionOrder(2500)]
    public class ClaireHair : MonoBehaviour
    {
        [Serializable] public class Chain { public Transform[] bones; public Vector3 tip; }      // tip: end of the last bone, in its own space
        [Serializable] public class Ball { public Transform bone; public Vector3 offset; public float radius; }
        public Chain[] chains; public Ball[] balls; [Range(0, 1)] public float stiffness = .22f, damping = .16f; public bool moving = true;
        class Point { public Vector3 at, was; public float length; } Point[][] points; Quaternion[][] rest; Vector3 rootWas; bool ready;
        public float Swing { get; private set; }

        void Awake() { rest = new Quaternion[chains.Length][]; points = new Point[chains.Length][]; for (int c = 0; c < chains.Length; c++) { var b = chains[c].bones; rest[c] = new Quaternion[b.Length]; points[c] = new Point[b.Length]; for (int i = 0; i < b.Length; i++) { rest[c][i] = b[i].localRotation; points[c][i] = new Point(); } } }
        void OnEnable() => ready = false;
        Vector3 End(int c, int i) { var b = chains[c].bones; return i + 1 < b.Length ? b[i + 1].position : b[i].TransformPoint(chains[c].tip); }
        void LateUpdate()
        {
            for (int c = 0; c < chains.Length; c++) for (int i = 0; i < chains[c].bones.Length; i++) chains[c].bones[i].localRotation = rest[c][i];
            float dt = Time.deltaTime; if (!moving || dt <= 0) { ready &= moving; return; }
            if ((transform.position - rootWas).magnitude > .8f) ready = false; rootWas = transform.position; Swing = 0; int steps = Mathf.Clamp(Mathf.CeilToInt(dt * 90), 1, 4); float h = dt / steps, spring = 1 - Mathf.Pow(1 - stiffness, h * 60), keep = Mathf.Pow(1 - damping, h * 60);
            for (int c = 0; c < chains.Length; c++)
            {
                var b = chains[c].bones; for (int i = 0; i < b.Length; i++)
                {
                    // the parent is already in its final place, so this is where the bone would end if the hair were stiff
                    Vector3 want = End(c, i); var p = points[c][i]; if (!ready) { p.at = p.was = want; p.length = (want - b[i].position).magnitude; continue; }
                    float soft = Mathf.Lerp(1.6f, .8f, b.Length < 2 ? 0 : i / (b.Length - 1f)); Vector3 root = b[i].position;
                    for (int s = 0; s < steps; s++)
                    {
                        Vector3 v = (p.at - p.was) * keep; p.was = p.at; p.at += Vector3.ClampMagnitude(v, .12f) + (want - p.at) * Mathf.Clamp01(spring * soft);
                        foreach (var o in balls) { Vector3 m = o.bone.TransformPoint(o.offset), d = p.at - m; float r = o.radius; if ((want - m).magnitude < r) r = (want - m).magnitude; if (d.magnitude < r) p.at = m + d.normalized * r; }
                        p.at = root + (p.at - root).normalized * p.length;
                    }
                    var turn = Quaternion.FromToRotation(want - root, p.at - root); turn.ToAngleAxis(out float a, out var axis); if (a > 180) a -= 360; if (Mathf.Abs(a) > 38) { turn = Quaternion.AngleAxis(Mathf.Clamp(a, -38, 38), axis); p.at = root + turn * (want - root); }
                    b[i].rotation = turn * b[i].rotation; Swing = Mathf.Max(Swing, Mathf.Abs(a));
                }
            }
            ready = true;
        }
    }
}
