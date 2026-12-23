// Reused unchanged from Naughty (M003 Motion Lab, FrogBox Games).
using UnityEngine;

namespace Naughty.Motion
{
    /// <summary>Analytic two-bone IK (thigh-shin-foot, upper arm-forearm-hand) that keeps the bend in the plane of a hint.</summary>
    public static class TwoBoneIK
    {
        /// <summary>
        /// Rotates <paramref name="a"/> and <paramref name="b"/> so that <paramref name="c"/> reaches the target.
        /// <paramref name="bendHint"/> is the direction the middle joint should point (knee forward, elbow back);
        /// the current bend is kept when it is clear. The end bone keeps its world rotation.
        /// </summary>
        public static void Solve(Transform a, Transform b, Transform c, Vector3 target, Vector3 bendHint, float weight)
        {
            if (weight <= 0f || !a || !b || !c) return;
            Vector3 aP = a.position, bP = b.position, cP = c.position;
            Vector3 t = Vector3.Lerp(cP, target, Mathf.Clamp01(weight));
            float lab = (bP - aP).magnitude, lcb = (cP - bP).magnitude;
            if (lab < 1e-4f || lcb < 1e-4f) return;
            float lat = Mathf.Clamp((t - aP).magnitude, Mathf.Abs(lab - lcb) + 1e-3f, (lab + lcb) * 0.9995f);

            Vector3 ac = cP - aP;
            if (ac.sqrMagnitude < 1e-8f) return;
            ac.Normalize();
            Vector3 ab = (bP - aP).normalized, bc = (cP - bP).normalized, at = (t - aP).normalized;

            // bend direction: the current knee/elbow offset from the a-c line, or the hint when the limb is nearly straight
            Vector3 d = Vector3.ProjectOnPlane(bP - aP, ac);
            Vector3 h = Vector3.ProjectOnPlane(bendHint, ac);
            if (d.magnitude < 0.08f * lab && h.sqrMagnitude > 1e-6f) d = h;
            else if (h.sqrMagnitude > 1e-6f && Vector3.Dot(d, h) < 0f) d = h;   // never bend against the hint
            if (d.sqrMagnitude < 1e-8f) return;
            Vector3 axis0 = Vector3.Cross(ac, d).normalized;

            float acab0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(ac, ab), -1f, 1f));
            float babc0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(-ab, bc), -1f, 1f));
            float acat0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot(ac, at), -1f, 1f));
            float acab1 = Mathf.Acos(Mathf.Clamp((lcb * lcb - lab * lab - lat * lat) / (-2f * lab * lat), -1f, 1f));
            float babc1 = Mathf.Acos(Mathf.Clamp((lat * lat - lab * lab - lcb * lcb) / (-2f * lab * lcb), -1f, 1f));

            var endRot = c.rotation;
            var r0 = Quaternion.AngleAxis((acab1 - acab0) * Mathf.Rad2Deg, axis0);
            var r1 = Quaternion.AngleAxis((babc1 - babc0) * Mathf.Rad2Deg, axis0);
            Vector3 axis1 = Vector3.Cross(ac, at);
            var r2 = axis1.sqrMagnitude > 1e-10f ? Quaternion.AngleAxis(acat0 * Mathf.Rad2Deg, axis1.normalized) : Quaternion.identity;

            b.rotation = r1 * b.rotation;
            a.rotation = r2 * r0 * a.rotation;
            c.rotation = endRot;
        }
    }
}
