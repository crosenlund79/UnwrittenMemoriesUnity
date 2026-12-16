using UnityEngine;

namespace UnwrittenMemories
{
    /// One mannequin pose: Euler angles per joint (degrees, parent space; at rest every joint is identity, the figure faces +Z),
    /// a hip offset, and how far each hand's fingers are curled (0 open, 1 fist).
    public class MPose
    {
        public readonly Vector3[] r = new Vector3[Mannequin.Count]; public Vector3 hip; public float curlL = .25f, curlR = .25f;
        public MPose Copy() { var p = new MPose { hip = hip, curlL = curlL, curlR = curlR }; System.Array.Copy(r, p.r, r.Length); return p; }
        public MPose Set(Mannequin.J j, float x, float y = 0, float z = 0) { r[(int)j] = new Vector3(x, y, z); return this; }
        public static void Lerp(MPose a, MPose b, float t, MPose into) { for (int i = 0; i < a.r.Length; i++) into.r[i] = new Vector3(Mathf.LerpAngle(a.r[i].x, b.r[i].x, t), Mathf.LerpAngle(a.r[i].y, b.r[i].y, t), Mathf.LerpAngle(a.r[i].z, b.r[i].z, t)); into.hip = Vector3.Lerp(a.hip, b.hip, t); into.curlL = Mathf.Lerp(a.curlL, b.curlL, t); into.curlR = Mathf.Lerp(a.curlR, b.curlR, t); }

        // ---- a small library. Sign rules: -X raises a limb forward, +X on shins and -X on forearms bends the joint, -Z/+Z take left/right arms outwards.
        public static MPose Stand(float seed = 0)
        {
            var p = new MPose(); float s = Mathf.Sin(seed * 12.9f), c = Mathf.Cos(seed * 7.3f);
            p.Set(Mannequin.J.UpperArm_L, -2 + 4 * s, 0, -5 - 3 * c).Set(Mannequin.J.UpperArm_R, -3 - 3 * c, 0, 5 + 2 * s).Set(Mannequin.J.Forearm_L, -10 - 6 * c).Set(Mannequin.J.Forearm_R, -8 - 8 * s);
            p.Set(Mannequin.J.Head, 3 * s, 6 * c, 2 * s).Set(Mannequin.J.Torso, 1.5f, 2 * s).Set(Mannequin.J.Thigh_L, -2, 0, -1.5f).Set(Mannequin.J.Thigh_R, 1, 0, 2).Set(Mannequin.J.Shin_L, 3).Set(Mannequin.J.Shin_R, 1); return p;
        }
        /// Shop-window poses: hand on hip, arm raised, head tilted. k picks one.
        public static MPose Display(int k)
        {
            var p = Stand(k * .37f);
            switch (k % 6)
            {
                case 0: p.Set(Mannequin.J.UpperArm_R, -10, 0, 38).Set(Mannequin.J.Forearm_R, -105, -20).Set(Mannequin.J.Head, 4, -18, 6); break;
                case 1: p.Set(Mannequin.J.UpperArm_L, -70, 10, -8).Set(Mannequin.J.Forearm_L, -40).Set(Mannequin.J.Head, -6, 22); p.curlL = .05f; break;
                case 2: p.Set(Mannequin.J.Torso, 3, -8, 3).Set(Mannequin.J.Thigh_R, -12, 0, 4).Set(Mannequin.J.Shin_R, 14).Set(Mannequin.J.Head, 10, 0, -9); break;
                case 3: p.Set(Mannequin.J.UpperArm_L, -4, 0, -30).Set(Mannequin.J.Forearm_L, -110, 25).Set(Mannequin.J.UpperArm_R, -4, 0, 30).Set(Mannequin.J.Forearm_R, -110, -25); break;
                case 4: p.Set(Mannequin.J.UpperArm_R, -150, 0, 12).Set(Mannequin.J.Forearm_R, -20).Set(Mannequin.J.Head, -12, 10); p.curlR = .1f; break;
                default: p.Set(Mannequin.J.Head, 22, 0, 14).Set(Mannequin.J.UpperArm_L, 8, 0, -3).Set(Mannequin.J.UpperArm_R, 10, 0, 3); p.curlL = p.curlR = .6f; break;
            }
            return p;
        }
        /// A running stride at phase (radians). k = how wild.
        public static void Run(MPose p, float ph, float k, float noise)
        {
            float s = Mathf.Sin(ph), c = Mathf.Cos(ph), n1 = (Mathf.PerlinNoise(noise, 1) - .5f) * 2, n2 = (Mathf.PerlinNoise(noise, 7) - .5f) * 2;
            p.Set(Mannequin.J.Thigh_L, -48 * s - 12).Set(Mannequin.J.Thigh_R, 48 * s - 12).Set(Mannequin.J.Shin_L, 30 + 70 * Mathf.Max(0, c)).Set(Mannequin.J.Shin_R, 30 + 70 * Mathf.Max(0, -c)).Set(Mannequin.J.Foot_L, -10 * s).Set(Mannequin.J.Foot_R, 10 * s);
            p.Set(Mannequin.J.UpperArm_L, 52 * s * k + 10 * n1, 0, -14).Set(Mannequin.J.UpperArm_R, -52 * s * k - 25 * Mathf.Max(0, n2) - 10, 0, 14).Set(Mannequin.J.Forearm_L, -85 - 20 * n2).Set(Mannequin.J.Forearm_R, -80 + 15 * n1);
            p.Set(Mannequin.J.Torso, 20 + 5 * Mathf.Abs(Mathf.Sin(ph * 2)) + 6 * n1 * k, 10 * s, 4 * n2).Set(Mannequin.J.Pelvis, 4, -7 * s).Set(Mannequin.J.Neck, -6).Set(Mannequin.J.Head, -14 + 10 * n2, 25 * n1 * k, 6 * n1); p.hip = new Vector3(0, -.05f + .05f * Mathf.Abs(c), 0); p.curlL = .7f; p.curlR = .55f + .4f * n1;
        }
        /// An unhurried walk at phase (radians).
        public static void Walk(MPose p, float ph)
        {
            float s = Mathf.Sin(ph), c = Mathf.Cos(ph);
            p.Set(Mannequin.J.Thigh_L, -24 * s - 3).Set(Mannequin.J.Thigh_R, 24 * s - 3).Set(Mannequin.J.Shin_L, 6 + 34 * Mathf.Max(0, c)).Set(Mannequin.J.Shin_R, 6 + 34 * Mathf.Max(0, -c)).Set(Mannequin.J.Foot_L, -6 * s).Set(Mannequin.J.Foot_R, 6 * s);
            p.Set(Mannequin.J.UpperArm_L, 18 * s, 0, -5).Set(Mannequin.J.UpperArm_R, -18 * s, 0, 5).Set(Mannequin.J.Forearm_L, -14).Set(Mannequin.J.Forearm_R, -14).Set(Mannequin.J.Torso, 3, 4 * s).Set(Mannequin.J.Pelvis, 0, -4 * s).Set(Mannequin.J.Head, 4); p.hip = new Vector3(0, -.015f + .015f * Mathf.Abs(c), 0);
        }
        /// Beating on a door with both fists: each arm has its own phase (0..1, the blow lands near 0.85).
        public static void Pound(MPose p, float a, float b, float noise)
        {
            static float Arm(float t) => t < .7f ? Mathf.SmoothStep(0, 1, t / .7f) : Mathf.Lerp(1, 0, (t - .7f) / .3f);
            float l = Arm(a), r = Arm(b), n = (Mathf.PerlinNoise(noise, 3) - .5f) * 2;
            p.Set(Mannequin.J.UpperArm_L, -95 - 65 * l, 0, -6).Set(Mannequin.J.Forearm_L, -20 - 70 * l).Set(Mannequin.J.UpperArm_R, -95 - 65 * r, 0, 6).Set(Mannequin.J.Forearm_R, -20 - 70 * r);
            p.Set(Mannequin.J.Torso, 10 + 6 * Mathf.Max(l, r) + 4 * n, 8 * (l - r)).Set(Mannequin.J.Head, 18 + 10 * n, 10 * n).Set(Mannequin.J.Thigh_L, -14).Set(Mannequin.J.Shin_L, 18).Set(Mannequin.J.Thigh_R, 10).Set(Mannequin.J.Shin_R, 6); p.curlL = p.curlR = 1; p.hip = new Vector3(0, -.03f, -.04f);
        }
        /// Hauling on a handle and throwing the weight back (t cycles 0..1).
        public static void Pull(MPose p, float t, float noise)
        {
            float y = Mathf.Sin(t * Mathf.PI * 2), n = (Mathf.PerlinNoise(noise, 5) - .5f) * 2;
            p.Set(Mannequin.J.UpperArm_L, -78 + 8 * y, 0, 6).Set(Mannequin.J.UpperArm_R, -78 + 8 * y, 0, -6).Set(Mannequin.J.Forearm_L, -12 - 18 * Mathf.Max(0, y)).Set(Mannequin.J.Forearm_R, -12 - 18 * Mathf.Max(0, y));
            p.Set(Mannequin.J.Torso, -10 - 12 * Mathf.Max(0, y) + 5 * n, 6 * n).Set(Mannequin.J.Head, 12 + 6 * n, 15 * n).Set(Mannequin.J.Thigh_L, -30).Set(Mannequin.J.Shin_L, 35).Set(Mannequin.J.Thigh_R, 15).Set(Mannequin.J.Shin_R, 20); p.hip = new Vector3(0, -.08f, -.12f * Mathf.Max(0, y)); p.curlL = p.curlR = 1;
        }
        /// A child reaching up for a handle it cannot get to.
        public static void Reach(MPose p, float t, float noise)
        {
            float y = Mathf.Sin(t * Mathf.PI * 2), n = (Mathf.PerlinNoise(noise, 2) - .5f) * 2;
            p.Set(Mannequin.J.UpperArm_L, -160 + 10 * y, 0, -4 + 6 * n).Set(Mannequin.J.UpperArm_R, -150 - 10 * y, 0, 4).Set(Mannequin.J.Forearm_L, -10).Set(Mannequin.J.Forearm_R, -25).Set(Mannequin.J.Head, -25 + 8 * n).Set(Mannequin.J.Torso, -6, 6 * n).Set(Mannequin.J.Foot_L, 25).Set(Mannequin.J.Foot_R, 25); p.hip = new Vector3(0, .025f + .02f * Mathf.Max(0, y), 0); p.curlL = .3f; p.curlR = .8f;
        }
        public static MPose Sit()
        {
            var p = new MPose(); p.Set(Mannequin.J.Thigh_L, -88, 0, -4).Set(Mannequin.J.Thigh_R, -86, 0, 5).Set(Mannequin.J.Shin_L, 92).Set(Mannequin.J.Shin_R, 88).Set(Mannequin.J.Torso, 14).Set(Mannequin.J.Head, 22, -25).Set(Mannequin.J.UpperArm_L, -20, 0, -6).Set(Mannequin.J.UpperArm_R, -24, 0, 6).Set(Mannequin.J.Forearm_L, -50).Set(Mannequin.J.Forearm_R, -55); p.hip = new Vector3(0, -.45f, 0); p.curlL = p.curlR = .5f; return p;
        }
        public static MPose Lunge()
        {
            var p = new MPose(); p.Set(Mannequin.J.UpperArm_L, -95, 0, -10).Set(Mannequin.J.UpperArm_R, -100, 0, 10).Set(Mannequin.J.Forearm_L, -8).Set(Mannequin.J.Forearm_R, -15).Set(Mannequin.J.Torso, 24).Set(Mannequin.J.Head, -18).Set(Mannequin.J.Thigh_L, -40).Set(Mannequin.J.Shin_L, 50).Set(Mannequin.J.Thigh_R, 30).Set(Mannequin.J.Shin_R, 40); p.curlL = p.curlR = .15f; p.hip = new Vector3(0, -.12f, 0); return p;
        }
    }

    /// A segmented mannequin from the Godot project, rebuilt by the scene builders so that every joint rests at identity facing +Z.
    /// Poses blend; a little life can be layered on top; Collapse() turns it into a heap of hollow parts under physics.
    public class Mannequin : MonoBehaviour
    {
        public enum J { Pelvis, Torso, Neck, Head, UpperArm_L, Forearm_L, Hand_L, UpperArm_R, Forearm_R, Hand_R, Thigh_L, Shin_L, Foot_L, Thigh_R, Shin_R, Foot_R }
        public const int Count = 16;
        public Transform[] joints = new Transform[Count]; public Transform[] fingersL = new Transform[0], fingersR = new Transform[0];
        public Vector3 pelvisRest; public float scale = 1;
        /// Life layered over the pose: head drift, fingers, weight. 0 = a thing.
        public float life; public float lifeSeed; [Tooltip("Display pose index the figure starts in; -1 stands.")] public int startPose = -1;
        public bool Fallen { get; private set; }
        public MPose Current { get; } = new(); MPose from, to; float t = 1, dur;

        void Awake() { if (to == null) { to = startPose >= 0 ? MPose.Display(startPose) : MPose.Stand(lifeSeed); from = to.Copy(); Apply(to); } }
        public void Snap(MPose p) { to = p.Copy(); from = p.Copy(); t = 1; Apply(p); }
        public void Blend(MPose p, float seconds) { from = Current.Copy(); to = p.Copy(); t = 0; dur = Mathf.Max(.01f, seconds); }
        /// For procedural cycles: the caller writes into a pose every frame.
        public void Drive(MPose p) { to = p; t = 1; Apply(p); }

        void LateUpdate()
        {
            if (Fallen) return;
            if (t < 1) { t = Mathf.Min(1, t + Time.deltaTime / dur); MPose.Lerp(from, to, t * t * (3 - 2 * t), Current); Apply(Current, false); }
            else if (life > 0) Apply(to);
        }
        void Apply(MPose p, bool copy = true)
        {
            if (copy && p != Current) { System.Array.Copy(p.r, Current.r, Count); Current.hip = p.hip; Current.curlL = p.curlL; Current.curlR = p.curlR; }
            float tt = Time.time + lifeSeed * 31, L = life;
            for (int i = 0; i < Count; i++)
            {
                if (!joints[i]) continue; var e = Current.r[i];
                if (L > 0)
                {
                    if (i == (int)J.Head) e += new Vector3((Mathf.PerlinNoise(tt * .23f, 1) - .5f) * 22, (Mathf.PerlinNoise(tt * .17f, 2) - .5f) * 70, (Mathf.PerlinNoise(tt * .2f, 3) - .5f) * 26) * L;
                    else if (i == (int)J.Torso) e += new Vector3((Mathf.PerlinNoise(tt * .11f, 4) - .5f) * 8, (Mathf.PerlinNoise(tt * .09f, 5) - .5f) * 14, (Mathf.PerlinNoise(tt * .13f, 6) - .5f) * 7) * L;
                    else if (i == (int)J.UpperArm_L || i == (int)J.UpperArm_R) e += new Vector3((Mathf.PerlinNoise(tt * .15f, i) - .5f) * 16, 0, (Mathf.PerlinNoise(tt * .12f, i + 9) - .5f) * 10) * L;
                    else if (i == (int)J.Forearm_L || i == (int)J.Forearm_R) e += new Vector3((Mathf.PerlinNoise(tt * .19f, i) - .5f) * 24, 0, 0) * L;
                }
                joints[i].localRotation = Quaternion.Euler(e);
            }
            if (joints[0]) joints[0].localPosition = pelvisRest + Current.hip * scale + (L > 0 ? new Vector3(0, 0, (Mathf.PerlinNoise(tt * .1f, 8) - .5f) * .03f * L) : Vector3.zero);
            Fingers(fingersL, Current.curlL, 1, tt, L); Fingers(fingersR, Current.curlR, -1, tt + 3, L);
        }
        static void Fingers(Transform[] f, float curl, float side, float tt, float L)
        {
            for (int i = 0; i < f.Length; i++)
            {
                if (!f[i]) continue; bool thumb = i >= 8; float twitch = L > 0 ? Mathf.Max(0, Mathf.PerlinNoise(tt * 1.7f + i * .7f, i) - .45f) * 2.4f * L : 0, c = Mathf.Clamp01(curl + twitch * (i % 2 == 0 ? .6f : 1));
                f[i].localRotation = thumb ? Quaternion.Euler(-28 * c, 0, side * 12 * c) : Quaternion.Euler(0, 0, side * (i % 2 == 0 ? 62 : 78) * c);
            }
        }

        public Transform this[J j] => joints[(int)j];

        /// Becomes a heap: every large part gets a body, every joint a loose limit, and the given push.
        public void Collapse(Vector3 push, float spin = 1)
        {
            if (Fallen) return; Fallen = true; life = 0;
            Rigidbody Body(J j, float mass, float radius, J? tip, Vector3 tipLocal = default)
            {
                var tr = joints[(int)j]; var rb = tr.gameObject.AddComponent<Rigidbody>(); rb.mass = mass; rb.linearDamping = .1f; rb.angularDamping = .3f; rb.interpolation = RigidbodyInterpolation.Interpolate; rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
                Vector3 end = tip.HasValue && joints[(int)tip.Value] ? joints[(int)tip.Value].localPosition : tipLocal; var cap = tr.gameObject.AddComponent<CapsuleCollider>();
                cap.direction = 1; float len = Mathf.Abs(end.y) + .001f; cap.radius = radius * scale; cap.height = len + radius * scale * 2; cap.center = new Vector3(end.x * .5f, end.y * .5f, end.z * .5f); return rb;
            }
            void Join(J j, J parent, float lo, float hi, float s1, float s2)
            {
                var a = joints[(int)j].GetComponent<Rigidbody>(); var b = joints[(int)parent].GetComponent<Rigidbody>(); if (!a || !b) return; var cj = a.gameObject.AddComponent<CharacterJoint>(); cj.connectedBody = b; cj.axis = Vector3.right; cj.swingAxis = Vector3.forward;
                cj.lowTwistLimit = new SoftJointLimit { limit = lo }; cj.highTwistLimit = new SoftJointLimit { limit = hi }; cj.swing1Limit = new SoftJointLimit { limit = s1 }; cj.swing2Limit = new SoftJointLimit { limit = s2 }; cj.enableProjection = true;
            }
            Body(J.Pelvis, 7, .11f, null, new Vector3(0, .12f, 0) * scale); Body(J.Torso, 9, .13f, J.Neck); Body(J.Head, 2.5f, .1f, null, new Vector3(0, .18f, 0) * scale);
            Body(J.UpperArm_L, 1.6f, .045f, J.Forearm_L); Body(J.Forearm_L, 1.3f, .04f, J.Hand_L); Body(J.UpperArm_R, 1.6f, .045f, J.Forearm_R); Body(J.Forearm_R, 1.3f, .04f, J.Hand_R);
            Body(J.Thigh_L, 4, .065f, J.Shin_L); Body(J.Shin_L, 2.6f, .05f, J.Foot_L); Body(J.Thigh_R, 4, .065f, J.Shin_R); Body(J.Shin_R, 2.6f, .05f, J.Foot_R);
            Join(J.Torso, J.Pelvis, -25, 35, 20, 25); Join(J.Head, J.Torso, -40, 40, 35, 30); Join(J.UpperArm_L, J.Torso, -100, 60, 70, 60); Join(J.UpperArm_R, J.Torso, -100, 60, 70, 60);
            Join(J.Forearm_L, J.UpperArm_L, -130, 0, 8, 8); Join(J.Forearm_R, J.UpperArm_R, -130, 0, 8, 8); Join(J.Thigh_L, J.Pelvis, -100, 30, 25, 20); Join(J.Thigh_R, J.Pelvis, -100, 30, 25, 20); Join(J.Shin_L, J.Thigh_L, 0, 130, 6, 6); Join(J.Shin_R, J.Thigh_R, 0, 130, 6, 6);
            foreach (var rb in GetComponentsInChildren<Rigidbody>()) { rb.AddForce(push * (.7f + Random.value * .6f), ForceMode.VelocityChange); rb.AddTorque(Random.insideUnitSphere * 4 * spin, ForceMode.VelocityChange); }
            gameObject.AddComponent<Knocks>();
        }

        /// Hollow fibreglass knocking on the floor as the heap settles.
        class Knocks : MonoBehaviour
        {
            float next, end; void Start() { end = Time.time + 6; foreach (var c in GetComponentsInChildren<Collider>()) if (!c.GetComponent<Relay>()) c.gameObject.AddComponent<Relay>().k = this; }
            public void Hit(Collision c) { float v = c.relativeVelocity.magnitude; if (Time.time < next || Time.time > end || v < 1.2f) return; next = Time.time + Random.Range(.06f, .16f); Sound.I.Play("mannequin_knock", c.GetContact(0).point, Mathf.Clamp01(v / 5)); }
        }
        class Relay : MonoBehaviour { public Knocks k; void OnCollisionEnter(Collision c) { if (k) k.Hit(c); } }
    }
}
