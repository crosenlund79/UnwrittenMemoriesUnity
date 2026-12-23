using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// V: through her eyes, or over her shoulder. Only the camera changes; where she is, where she faces and what she is doing are never touched.
    /// Third person: wheel for distance, Q for the other shoulder, hold Alt to look at her from all sides while she stays as she is.
    [DefaultExecutionOrder(3000)]
    public class ClaireView : MonoBehaviour
    {
        public enum Kind { First, Third }
        public Claire claire; public Kind kind; public float distance = 1.9f; public Vector2 range = new(.4f, 4.5f); public float shoulder = .4f, fovFirst = 66, fovThird = 52; [Range(0, 1), Tooltip("How much of the head's own movement the eyes pass on.")] public float headMotion = .35f; [Tooltip("Metres the eyes hold back when she looks at her feet.")] public float lookDownBack = .07f;
        /// Set by the developer panel: a fixed look from outside, in degrees around her and metres. Null: the player's own camera.
        public struct Portrait { public float around, up, away, height, fov; } public Portrait? Fixed { get => fixedOn; set { fixedOn = value; detour = float.NaN; } } Portrait? fixedOn; float detour;
        public bool Orbiting { get; private set; } public Vector2 Orbit; public float Away { get; private set; } = 1.9f;
        PlayerController pc; Camera cam; Transform near; Light nearLight; Vector3 steady, lastPos; Quaternion lastRot = Quaternion.identity; float side = 1, sideWant = 1, pivotY, checkSide; bool other; Vector3 aim; bool ready; float keptYaw, keptPitch, orbitBlend;

        void Awake() { pc = GetComponent<PlayerController>(); cam = pc.cam; var g = gameObject.AddComponent<ClaireGaze>(); g.view = this; var o = gameObject.AddComponent<ClaireOrbit>(); o.view = this; }
        void OnEnable() => ready = false;
        void OnDisable() { if (claire) claire.Visible = Claire.Seen.Nothing; if (cam) cam.fieldOfView = fovFirst; }
        /// The game's own scripted moments (waking on the floor, being taken by the snow) are told through her eyes and move no body.
        bool Scripted => pc.Held > 0;
        bool Playing => !pc.Locked && PlayerController.Captured;

        public void Switch() { kind = kind == Kind.First ? Kind.Third : Kind.First; Fixed = null; Orbit = Vector2.zero; }
        /// Eyes of the body, or of the player when there is no body.
        Vector3 Eyes => transform.TransformPoint(steady);
        internal void ToEyes()
        {
            if (!ready || kind == Kind.First || Scripted || Time.deltaTime <= 0) return; Vector3 e = Eyes, d = aim - e; cam.transform.SetPositionAndRotation(e, d.sqrMagnitude > .01f && !Orbiting ? Quaternion.LookRotation(d) : Quaternion.Euler(pc.Pitch, pc.Yaw, 0));
        }
        internal void Turn()
        {
            var kb = Keyboard.current; var ms = Mouse.current; bool live = Playing && kb != null; if (live && kb.vKey.wasPressedThisFrame) Switch();
            bool was = Orbiting; Orbiting = live && kind == Kind.Third && kb.leftAltKey.isPressed; if (live && kind == Kind.Third && kb.qKey.wasPressedThisFrame) sideWant = -sideWant;
            if (live && kind == Kind.Third && ms != null) { float w = ms.scroll.ReadValue().y; if (Mathf.Abs(w) > .01f) distance = Mathf.Clamp(distance * Mathf.Pow(.88f, Mathf.Sign(w)), range.x, range.y); }
            if (Orbiting && was) { Orbit.x += Mathf.DeltaAngle(keptYaw, pc.Yaw); Orbit.y = Mathf.Clamp(Orbit.y + pc.Pitch - keptPitch, -70, 70); pc.Look(keptYaw, keptPitch); transform.rotation = Quaternion.Euler(0, keptYaw, 0); } else { keptYaw = pc.Yaw; keptPitch = pc.Pitch; }
            if (!Orbiting && kind == Kind.Third && !Fixed.HasValue) Orbit = Vector2.Lerp(Orbit, Vector2.zero, 1 - Mathf.Exp(-7 * Time.deltaTime));
        }
        void LateUpdate()
        {
            float dt = Time.deltaTime; if (Scripted) { claire.Visible = Claire.Seen.Nothing; cam.fieldOfView = fovFirst; ready = false; if (claire.Motion) claire.Motion.LookAt = null; return; }
            if (dt <= 0) { if (ready) cam.transform.SetPositionAndRotation(lastPos, lastRot); return; }
            // where her eyes are, without the shaking
            var local = transform.InverseTransformPoint(claire.Eyes); if (!ready) { steady = local; pivotY = transform.position.y; Away = distance; }
            steady = Vector3.Lerp(steady, local, 1 - Mathf.Exp(-Mathf.Lerp(5, 22, headMotion) * dt)); steady.y = Mathf.Clamp(steady.y, local.y - .06f, local.y + .06f); pivotY = Mathf.Abs(pivotY - transform.position.y) > .6f ? transform.position.y : Mathf.Lerp(pivotY, transform.position.y, 1 - Mathf.Exp(-11 * dt));
            var look = Quaternion.Euler(pc.Pitch, pc.Yaw, 0); Vector3 e = Eyes; if (!near) { near = cam.transform.Find("near light"); nearLight = near ? near.GetComponent<Light>() : null; }
            if (kind == Kind.First && !Fixed.HasValue)
            {
                // looking down, the camera stays over the chest instead of running ahead with the head, or she would never see herself
                e -= Quaternion.Euler(0, pc.Yaw, 0) * Vector3.forward * (lookDownBack * Mathf.InverseLerp(20, 75, pc.Pitch));
                // never through a wall she leans towards
                Vector3 axis = new(transform.position.x, e.y, transform.position.z), d = e - axis; if (d.sqrMagnitude > 1e-4f && Physics.SphereCast(axis, .07f, d.normalized, out var h, d.magnitude, Mask, QueryTriggerInteraction.Ignore)) e = axis + d.normalized * h.distance;
                claire.Visible = Claire.Seen.WithoutHead; Put(e, transform.rotation * cam.transform.localRotation, fovFirst); aim = e + look * Vector3.forward * 12;
            }
            else
            {
                Quaternion turn; Vector3 pivot; float want, fov = fovThird; side = Mathf.MoveTowards(side, other ? -sideWant : sideWant, 3.5f * dt); orbitBlend = Mathf.MoveTowards(orbitBlend, Orbiting || Orbit.sqrMagnitude > 4 ? 1 : 0, 4 * dt);
                if (Fixed is Portrait f) { turn = Quaternion.Euler(f.up + Orbit.y, claire.transform.eulerAngles.y + 180 + f.around + Orbit.x, 0); var b = claire.transform.position; pivot = f.height <= 0 ? claire.head.position + Vector3.up * .07f : new Vector3(b.x, b.y + f.height, b.z); want = f.away; fov = f.fov;
                    if (float.IsNaN(detour))     // furniture in the way: the nearest angle around her with a clear view
                    {
                        float most = -1; foreach (float d in new[] { 0f, 20, -20, 40, -40, 60, -60, 85, -85, 110, -110 }) { float room = Physics.SphereCast(pivot, .13f, Quaternion.Euler(0, d, 0) * turn * Vector3.back, out var x, want, Mask, QueryTriggerInteraction.Ignore) ? x.distance : want; if (room > most + .05f) { most = room; detour = d; } if (room >= want * .97f) break; }
                    }
                    turn = Quaternion.Euler(0, detour, 0) * turn; }
                else
                {
                    turn = Quaternion.Euler(Mathf.Clamp(pc.Pitch + Orbit.y, -70, 78), pc.Yaw + Orbit.x, 0); var o = steady; o.x *= .3f; o.z *= .3f; pivot = transform.TransformPoint(o); pivot.y += pivotY - transform.position.y; want = distance; float s = shoulder * side * (1 - orbitBlend) * Mathf.InverseLerp(.2f, 1.2f, distance); Vector3 r = turn * Vector3.right; r.y = 0;
                    if (Time.time > checkSide && !Orbiting)     // squeezed against a wall: the other shoulder, if there is more room behind it
                    {
                        checkSide = Time.time + .25f; float Room(float k) { var d = r.normalized * k; if (Physics.SphereCast(pivot, .13f, d, out var x, shoulder, Mask, QueryTriggerInteraction.Ignore)) return -1; return Physics.SphereCast(pivot + d * shoulder, .13f, turn * Vector3.back, out x, distance, Mask, QueryTriggerInteraction.Ignore) ? x.distance : distance; }
                        float mine = Room(sideWant), theirs = Room(-sideWant); other = other ? mine < distance * .8f && theirs > mine : mine < .8f && theirs > mine + .4f;
                    }
                    pivot.y -= .1f * orbitBlend * Mathf.InverseLerp(.6f, 2, distance); if (Mathf.Abs(s) > .01f) { var dir = r.normalized * Mathf.Sign(s); float room = Physics.SphereCast(pivot, .13f, dir, out var hs, Mathf.Abs(s), Mask, QueryTriggerInteraction.Ignore) ? hs.distance : Mathf.Abs(s); pivot += dir * room; }
                }
                Vector3 back = turn * Vector3.back; float free = Physics.SphereCast(pivot, .13f, back, out var hb, want, Mask, QueryTriggerInteraction.Ignore) ? Mathf.Max(.02f, hb.distance) : want;
                Away = free < Away ? Mathf.Lerp(Away, free, 1 - Mathf.Exp(-30 * dt)) : Mathf.Lerp(Away, free, 1 - Mathf.Exp(-5 * dt)); if (Away > free + .02f && Physics.CheckSphere(pivot + back * Away, .1f, Mask, QueryTriggerInteraction.Ignore)) Away = free; if (Fixed.HasValue) { Away = free; fov = Mathf.Min(Mathf.Max(fov, 75), 2 * Mathf.Rad2Deg * Mathf.Atan(Mathf.Tan(fov * .5f * Mathf.Deg2Rad) * want / Mathf.Max(.1f, Away))); }
                Vector3 at = pivot + back * Away; float face = Vector3.Distance(at, claire.Eyes); claire.Visible = face < .24f ? Claire.Seen.WithoutHead : Claire.Seen.All; Put(at, turn, fov);
                var ray = new Ray(at + turn * Vector3.forward * Mathf.Max(0, Away - .1f), turn * Vector3.forward); aim = Fixed.HasValue || orbitBlend > .5f ? e + look * Vector3.forward * 12 : Physics.Raycast(ray, out var ha, 12, Mask, QueryTriggerInteraction.Ignore) ? ha.point : ray.GetPoint(12); if (Vector3.Dot(aim - e, look * Vector3.forward) < .4f) aim = e + look * Vector3.forward * 4;
            }
            if (nearLight) nearLight.enabled = kind == Kind.First && !Fixed.HasValue; ready = true;
            // what she looks at; the eyes wander a little around it
            if (claire.Motion) { if (LookAtCamera) claire.Motion.LookAt = cam.transform.position; else { var j = claire.Face ? claire.Face.Dart : Vector2.zero; Vector3 d = aim - e; float m = Mathf.Max(3, d.magnitude); claire.Motion.LookAt = e + Quaternion.Euler(0, j.x, 0) * d.normalized * m + Vector3.up * (Mathf.Tan(j.y * Mathf.Deg2Rad) * m); } }
        }
        /// Developer panel: she follows the camera with her eyes and head.
        public bool LookAtCamera { get; set; }
        int Mask => ~(1 << 2);
        void Put(Vector3 p, Quaternion q, float fov) { lastPos = p; lastRot = q; cam.transform.SetPositionAndRotation(p, q); cam.fieldOfView = fov; }
    }
}
