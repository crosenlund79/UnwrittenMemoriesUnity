using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Runs after animation and IK: spreads limb twist and drives the figure's own joint-corrective shapes from the final pose, on skin and clothes.
    /// Adapted from Naughty's RigCorrectives (FrogBox Games); the rules are data, read from the local Daz export.
    [DefaultExecutionOrder(2000)]
    public class ClaireCorrectives : MonoBehaviour
    {
        /// The source application's joint axes, in the model's rest space. order: the first axis is the twist axis.
        [Serializable] public class Frame { public Transform bone; public Quaternion rest, parentRest; public Vector3 x, y, z; public string order; }
        [Serializable] public class Twist { public int bone, source; public float factor; }
        [Serializable] public class Term { public int joint; public int axis; public Vector2[] keys; }
        [Serializable] public class Shape { public string name; public Term[] terms; public Target[] targets; }
        [Serializable] public class Target { public SkinnedMeshRenderer mesh; public int index; }
        public Frame[] frames; public Twist[] twists; public Shape[] shapes; public bool correct = true;

        class Joint
        {
            public Transform t, parent; public Quaternion rest, parentRest; public Vector3[] axes; public int a, b, c; public float parity, handed; public Vector3 euler;
            public Quaternion Delta() => parentRest * Quaternion.Inverse(parent.rotation) * t.rotation * Quaternion.Inverse(rest);
            public void SetDelta(Quaternion d) => t.rotation = parent.rotation * Quaternion.Inverse(parentRest) * d * rest;
            public void Measure()
            {
                var d = Delta(); Vector3 da = d * axes[a], db = d * axes[b];
                euler[a] = Mathf.Atan2(parity * Vector3.Dot(axes[c], db), Vector3.Dot(axes[c], d * axes[c])) * Mathf.Rad2Deg;
                euler[b] = Mathf.Asin(Mathf.Clamp(-parity * Vector3.Dot(axes[c], da), -1f, 1f)) * Mathf.Rad2Deg;
                euler[c] = Mathf.Atan2(parity * Vector3.Dot(axes[b], da), Vector3.Dot(axes[a], da)) * Mathf.Rad2Deg;
            }
            public Quaternion Around(int axis, float degrees) => Quaternion.AngleAxis(degrees * handed, axes[axis]);
        }
        Joint[] joints; float[] weights; bool[] measured;

        void Awake()
        {
            joints = new Joint[frames.Length]; measured = new bool[frames.Length]; weights = new float[shapes.Length];
            for (int i = 0; i < joints.Length; i++)
            {
                var f = frames[i]; var j = new Joint { t = f.bone, parent = f.bone.parent, rest = f.rest, parentRest = f.parentRest, axes = new[] { f.x, f.y, f.z }, a = f.order[0] - 'X', b = f.order[1] - 'X', c = f.order[2] - 'X' };
                j.parity = (j.b - j.a + 3) % 3 == 1 ? 1 : -1; j.handed = Mathf.Sign(Vector3.Dot(Vector3.Cross(f.x, f.y), f.z)); joints[i] = j;
            }
            foreach (var t in twists) measured[t.source] = true; foreach (var s in shapes) foreach (var t in s.terms) if (t.joint >= 0) measured[t.joint] = true;
        }
        void LateUpdate()
        {
            for (int i = 0; i < joints.Length; i++) if (measured[i]) joints[i].Measure();
            foreach (var t in twists) { var b = joints[t.bone]; var s = joints[t.source]; b.SetDelta(b.Around(b.a, s.euler[s.a] * t.factor)); }
            for (int i = 0; i < shapes.Length; i++)
            {
                float w = correct ? 1 : 0; foreach (var t in shapes[i].terms) { if (w <= 0) break; w *= t.joint < 0 ? 0 : Evaluate(t.keys, joints[t.joint].euler[t.axis]); }
                if (Mathf.Abs(w - weights[i]) < .004f && (w > 0 || weights[i] == 0)) continue; weights[i] = w; foreach (var g in shapes[i].targets) g.mesh.SetBlendShapeWeight(g.index, w * 100);
            }
        }
        static float Evaluate(Vector2[] k, float x)
        {
            if (x <= k[0].x) return Mathf.Clamp01(k[0].y);
            for (int i = 1; i < k.Length; i++) if (x <= k[i].x) return Mathf.Clamp01(Mathf.Lerp(k[i - 1].y, k[i].y, (x - k[i - 1].x) / (k[i].x - k[i - 1].x)));
            return Mathf.Clamp01(k[^1].y);
        }
        /// For the developer panel and the automated check: how many correctives are at work now.
        public int Active { get { int n = 0; foreach (var w in weights) if (w > .02f) n++; return n; } }
    }
}
