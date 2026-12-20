using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Weighty but responsive: raw mouse look, accelerated movement, a breath of camera motion tied to the real stride.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController I { get; private set; }
        public Camera cam;
        public float walk = 1.6f, brisk = 2.7f, accel = 7.5f, decel = 10f, stride = .74f, eye = 1.62f, crouchEye = 1.0f;
        public bool Locked { get; set; } = true;
        /// Looking still works, walking does not.
        public bool Frozen { get; set; }
        /// What the forest does to a straight line: degrees per second of unnoticed turning, and where a step really lands.
        public float Drift { get; set; } public System.Func<Vector3, Vector3> Bend { get; set; }
        /// Eye height while something else has charge of the body (waking); below zero it is her own.
        public float Held { get; set; } = -1;
        /// Seconds since the mouse last turned the head on purpose.
        public float SinceLook { get; private set; } = 9;
        public float Yaw => yaw; public float Pitch => pitch; public float Height => height; public bool Grounded => cc.isGrounded; public CharacterController Body => cc;
        public Vector2 LastInput { get; private set; }
        public Vector3 Velocity { get; private set; }
        public event System.Action<float> Step;

        CharacterController cc; public float Shiver { get; set; } float yaw, pitch, travelled, vy, bob, height, sway, roll; Vector3 planar; bool foot;

        void Awake() { cc = GetComponent<CharacterController>(); height = eye; }
        void OnEnable() { I = this; }
        void OnDisable() { if (I == this) I = null; }

        public void Place(Transform t) { Place(t.position, t.eulerAngles.y); }
        public void Place(Vector3 p, float y) { cc.enabled = false; transform.position = p; yaw = y; pitch = 0; transform.rotation = Quaternion.Euler(0, yaw, 0); planar = Vector3.zero; vy = 0; cc.enabled = true; Apply(0); }
        public void Look(float y, float p) { yaw = y; pitch = p; Apply(0); }
        /// Turns the head a little towards a point each frame (k per second), as when something pulls the eye.
        public void Steer(Vector3 at, float k)
        {
            var d = at - cam.transform.position; if (d.sqrMagnitude < 1e-4f) return; var e = Quaternion.LookRotation(d).eulerAngles; float wy = e.y, wp = e.x > 180 ? e.x - 360 : e.x;
            yaw = Mathf.LerpAngle(yaw, wy, 1 - Mathf.Exp(-k * Time.deltaTime)); pitch = Mathf.Lerp(pitch, wp, 1 - Mathf.Exp(-k * Time.deltaTime));
        }
        public void Teleport(Vector3 p) { cc.enabled = false; transform.position = p; cc.enabled = true; }

#if UNITY_EDITOR
        public static bool Automated;       // an unfocused Editor cannot lock the cursor; automated checks set this instead
        public static bool Captured => Automated || Cursor.lockState == CursorLockMode.Locked;
#else
        public static bool Captured => Cursor.lockState == CursorLockMode.Locked;
#endif

        void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0) return;
            bool live = !Locked && Captured; var kb = Keyboard.current; var ms = Mouse.current; var gp = Gamepad.current; Vector2 move = default;
            bool fast = false, crouch = false;
            if (live)
            {
                float s = (GraphicsOptions.I ? GraphicsOptions.I.Data.sensitivity : 1); Vector2 look = ms != null ? ms.delta.ReadValue() * (.065f * s) : default;
                if (gp != null) { var r = gp.rightStick.ReadValue(); look += r * (r.magnitude * 150 * s * dt); move += gp.leftStick.ReadValue(); fast |= gp.leftStickButton.isPressed; crouch |= gp.buttonEast.isPressed; }
                SinceLook = Mathf.Abs(look.x) > .12f ? 0 : SinceLook + dt; yaw += look.x; pitch = Mathf.Clamp(pitch - look.y, -82, 82);
                if (kb != null)
                {
                    move.x += (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1 : 0) - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1 : 0);
                    move.y += (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1 : 0) - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1 : 0);
                    fast |= kb.leftShiftKey.isPressed; crouch |= kb.leftCtrlKey.isPressed || kb.cKey.isPressed;
                }
                move = Vector2.ClampMagnitude(move, 1);
            }
            LastInput = move; if (move.y > .3f) yaw += Drift * dt;
            if (Frozen) move = Vector2.zero;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            bool low = height < eye - .15f; float speed = (crouch || low ? .85f : fast ? brisk : walk) * (move.y < -.1f ? .8f : 1);
            Vector3 want = transform.rotation * new Vector3(move.x, 0, move.y) * speed; if (Bend != null) want = Bend(want); planar = Vector3.MoveTowards(planar, want, (want.sqrMagnitude > .01f ? accel : decel) * dt);
            vy = cc.isGrounded ? -2 : vy - 14 * dt; Vector3 before = transform.position; cc.Move((planar + Vector3.up * vy) * dt);
            Vector3 d = transform.position - before; d.y = 0; Velocity = d / dt; float v = Velocity.magnitude; if (v < planar.magnitude * .5f) planar = Vector3.Lerp(planar, Velocity, 10 * dt);

            bool room = !Physics.SphereCast(transform.position + Vector3.up * .6f, .2f, Vector3.up, out _, eye - .55f, ~0, QueryTriggerInteraction.Ignore);
            height = Mathf.MoveTowards(height, crouch || (low && !room) ? crouchEye : eye, 1.9f * dt); if (Held > 0) height = Held; cc.height = height + .14f; cc.center = Vector3.up * (cc.height / 2);
            if (cc.isGrounded && v > .2f) StepAlong(d.magnitude, v);
            sway = Mathf.Lerp(sway, Mathf.Clamp01(v / walk), 6 * dt); roll = Mathf.Lerp(roll, -move.x * .35f, 4 * dt); Apply(sway);
        }
        /// Advances the stride and raises Step, for motions that walk (the rope, wading).
        public void StepAlong(float distance, float speed)
        {
            travelled += distance; float len = stride * Mathf.Lerp(.82f, 1.14f, Mathf.InverseLerp(.8f, 2.4f, speed));
            bob = travelled / len; if (travelled >= len) { travelled -= len; foot = !foot; Step?.Invoke(speed); }
        }

        void Apply(float w)
        {
            if (!cam) return; float m = GraphicsOptions.I ? GraphicsOptions.I.Data.cameraMotion : 1, ph = bob * Mathf.PI, side = foot ? 1 : -1, t = Time.time;
            float px = pitch + Mathf.Sin(t * .9f) * .07f * m, py = Mathf.Sin(t * .63f) * .06f * m, pz = (roll + Mathf.Sin(ph) * side * .16f * w) * m + Shiver * Mathf.Sin(t * 61) * m;
            Vector3 off = new(Mathf.Sin(ph) * side * .011f * w, -Mathf.Cos(ph * 2) * .012f * w + Mathf.Sin(t * 1.5f) * .0022f, 0);
            cam.transform.localPosition = Vector3.up * height + off * m;
            cam.transform.localRotation = Quaternion.Euler(px, py, pz);
        }
    }
}
