using System;
using System.Collections;
using System.Collections.Generic;
using Naughty.Motion;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Turns what the player does (position, heading, crouch) into a walking body. The player stays in charge of where Claire is; this never moves her,
    /// except the last step in front of a seat. Clips play at the pace of the ground passing under her, so that the feet stay where they are put.
    [DefaultExecutionOrder(100), RequireComponent(typeof(MotionPlayer), typeof(MotionRig))]
    public class ClaireMotion : MonoBehaviour
    {
        [Header("Clips (root motion measured, not applied)")] public AnimationClip idle; public AnimationClip walk, run, crouchIdle, crouchWalk, sitEnter, sitIdle, sitExit, hands;
        [Header("Pace of each clip at normal speed (m/s), at her size")] public float walkPace = 1.3f; public float runPace = 3, crouchPace = .8f; [Tooltip("Standing: how far apart the feet are, relative to the clip's broad stance.")] public float stance = .55f; [Tooltip("How far the walk's stride may be stretched, and the jog's shortened.")] public float longest = 1.35f, shortest = .47f;
        [Tooltip("Above this speed she runs.")] public float runFrom = 2.05f;
        [Header("Seat, in units of the animator's human scale")] public float hipsBehindFeet = .466f; public LayerMask ground = ~(1 << 2);
        [Tooltip("Thickness of her shoe soles (metres).")] public float sole = .025f; [Tooltip("Crouched, the head comes forward: how far the body stays back, so that her face does not go through walls (metres).")] public float crouchBack = .16f;

        [Serializable] public class Seat { public string name; public Transform on; public Vector3 point, facing; public Vector3 At => on.TransformPoint(point); public Vector3 Way { get { var v = on.TransformDirection(facing); v.y = 0; return v.normalized; } } }
        public List<Seat> seats = new();

        public MotionPlayer Player { get; private set; } public MotionRig Rig { get; private set; }
        public float Speed { get; private set; } public string Doing { get; private set; } = "standing"; public bool Sitting { get; private set; } public bool Seated { get; private set; }
        /// Where she looks. The view sets it every frame; without a view she looks straight ahead.
        public Vector3? LookAt { get; set; } public float LookBody { get; set; } = .6f;
        /// Developer panel: walk, run or crouch on the spot. Below zero: off.
        public float Treadmill { get; set; } = -1; public bool TreadmillLow { get; set; }

        Claire me; Transform anchor; PlayerController pc; Vector3 last, vel, seatBase, slide, settle; float low01; float yaw, yawRate, y, yVel; bool turning, was, back; Coroutine act; Seat seat;

        void Awake() { me = GetComponent<Claire>(); Player = GetComponent<MotionPlayer>(); Rig = GetComponent<MotionRig>(); Player.RootMotion += (dp, dq) => { if (Sitting) { dp.y = 0; slide += dp; } }; }
        void Start()
        {
            anchor = transform.parent; pc = GetComponentInParent<PlayerController>(); Rig.groundMask = ground; Rig.soleExtra = sole; Player.Bind(me.animator); Player.Play(idle, 0, 1, UnityEngine.Random.value * idle.length, true); Player.SetHands(hands, .85f, 0); Rig.Bind(me.animator, transform); Snap();
        }
        void OnEnable() { was = false; }
        void OnDisable() { if (act != null) { StopCoroutine(act); act = null; } End(); }

        Vector3 Anchor => anchor ? anchor.position : transform.position; float Heading => anchor ? anchor.eulerAngles.y : transform.eulerAngles.y;
        /// Puts the body straight under the player: after a teleport, or when she appears.
        public void Snap() { settle = Vector3.zero; last = Anchor; vel = Vector3.zero; yaw = Heading; y = Anchor.y; yVel = 0; turning = false; was = true; if (Rig && Rig.Ready) Rig.ResetState(); }

        void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0) return; Vector3 p = Anchor, d = p - last; last = p;
            if (!was || d.magnitude > 1.2f) { if (Sitting) Leave(); Snap(); d = Vector3.zero; }
            if (Sitting) { if (pc && (p - seatBase).sqrMagnitude > .0004f) { pc.Teleport(seatBase); last = seatBase; } transform.SetPositionAndRotation(seatBase + slide, Quaternion.Euler(0, yaw, 0)); if (pc && !pc.Frozen && act == null) Leave(); Look(); return; }
            d.y = 0; vel = Vector3.Lerp(vel, d / dt, 1 - Mathf.Exp(-16 * dt)); bool mill = Treadmill >= 0; Speed = mill ? Treadmill : vel.magnitude; bool low = mill ? TreadmillLow : pc && pc.Height < pc.eye - .15f;
            Rig.footLocking = !mill; float want = Heading, off = 0, turn = Mathf.DeltaAngle(yaw, want); bool moving = Speed > .16f;
            if (moving && !mill)
            {
                // the legs go where she goes: sideways the hips turn that way, backwards the walk is played in reverse
                float a = Mathf.DeltaAngle(want, Mathf.Atan2(vel.x, vel.z) * Mathf.Rad2Deg); back = Mathf.Abs(a) > (back ? 94 : 112); if (back) a = Mathf.DeltaAngle(180, a); off = Mathf.Clamp(a, -72, 72);
                turn = Mathf.DeltaAngle(yaw, want + off); yaw += turn * (1 - Mathf.Exp(-9 * dt)); turning = false; yawRate = 0;
            }
            else
            {
                back = false; float far = Mathf.Abs(turn); if (far > 48) turning = true; if (far < 3) turning = false;
                yawRate = Mathf.MoveTowards(yawRate, turning ? Mathf.Lerp(70, 260, Mathf.InverseLerp(20, 110, far)) : 0, 900 * dt); yaw += Mathf.Clamp(turn, -yawRate * dt, yawRate * dt); float rest = Mathf.DeltaAngle(yaw, want); if (Mathf.Abs(rest) > 100) yaw = want - Mathf.Sign(rest) * 100;
            }
            y = Mathf.Abs(p.y - y) > .5f ? p.y : Mathf.SmoothDamp(y, p.y, ref yVel, .075f); low01 = Mathf.MoveTowards(low01, low ? 1 : 0, 2.5f * dt); settle = Vector3.Lerp(settle, Vector3.zero, 1 - Mathf.Exp(-5 * dt)); var facing = Quaternion.Euler(0, yaw, 0); transform.SetPositionAndRotation(new Vector3(p.x, y, p.z) + settle - facing * Vector3.forward * (crouchBack * Mathf.SmoothStep(0, 1, low01)), facing);
            Rig.allowSteps = !moving; Rig.exertion = Mathf.Max(Rig.exertion, Mathf.InverseLerp(2, 6, Speed)); Choose(moving, low); Look();
        }
        void Choose(bool moving, bool low)
        {
            AnimationClip c; float pace; bool still = !moving && !low && !turning; Rig.stepError = still ? .04f : .13f; Rig.straighten = Mathf.MoveTowards(Rig.straighten, moving || low ? 0 : 1, 3 * Time.deltaTime); Rig.stanceScale = Mathf.MoveTowards(Rig.stanceScale, moving || low ? 1 : stance, 2 * Time.deltaTime); if (!moving) { c = low ? crouchIdle : idle; pace = 0; Doing = low ? "crouching" : turning ? "turning" : "standing"; }
            else if (low) { c = crouchWalk; pace = crouchPace; Doing = "crouched walk"; } else { bool fast = !back && Speed > (Player.Current == run ? runFrom - .25f : runFrom); c = fast ? run : walk; pace = fast ? runPace : walkPace; Doing = fast ? "running" : back ? "walking backwards" : "walking"; }
            // longer steps rather than hurried ones: the clip's own stride is stretched (walk) or shortened (jog) to what suits the speed
            float reach = c == walk ? Mathf.Lerp(1, longest, Mathf.InverseLerp(.8f, 1.6f, Speed)) : c == run ? Mathf.Lerp(shortest, 1, Mathf.InverseLerp(2.4f, 4.6f, Speed)) : c == crouchWalk ? 1.1f : c == idle ? stance : 1; Rig.strideScale = Mathf.MoveTowards(Rig.strideScale, reach, 2.5f * Time.deltaTime);
            float s = pace <= 0 ? 1 : Mathf.Clamp(Speed / (pace * Rig.strideScale), .45f, 1.75f) * (back ? -1 : 1);
            if (Player.Current == c) { Player.SetCurrentSpeed(s); return; }
            // from one gait to another at the same point of the stride; a long way into the loop, so that playing backwards never reaches its start
            bool gait = Player.Current == walk || Player.Current == run || Player.Current == crouchWalk; float t = pace > 0 ? c.length * (400 + (gait ? Player.CurrentNormalized : 0)) : 0; Player.Play(c, moving ? gait ? .28f : .22f : .32f, s, t, true);
        }
        void Look() { if (LookAt.HasValue) Rig.LookAt(LookAt.Value, 1, Sitting ? .5f : LookBody); else Rig.ClearLook(); }

        // ---------------------------------------------------------------- sitting
        public Seat Nearest(float within) { Seat best = null; float m = within; foreach (var s in seats) { if (!s.on || !s.on.gameObject.activeInHierarchy) continue; var v = s.At - Anchor; if (Mathf.Abs(v.y) > 1.2f) continue; v.y = 0; if (v.magnitude < m) { m = v.magnitude; best = s; } } return best; }
        /// Sits on the nearest seat, or stands up again. Says why not, if not.
        public string SitOrStand(float within = 1.7f)
        {
            if (act != null) return "She is on her way."; if (Sitting) { act = StartCoroutine(Rise()); return null; } if (!pc || pc.Locked || pc.Frozen) return "She cannot move now.";
            var s = Nearest(within); if (s == null) return "There is nothing to sit on within reach."; act = StartCoroutine(Down(s)); return null;
        }
        IEnumerator Down(Seat s)
        {
            seat = s; pc.Frozen = true; float hs = me.animator.humanScale; Vector3 way = s.Way, stand = s.At + way * (hipsBehindFeet * hs); if (Physics.Raycast(stand + Vector3.up * .3f, Vector3.down, out var h, 1.4f, ground, QueryTriggerInteraction.Ignore)) stand.y = h.point.y;
            // the last step, at walking pace, then round with her back to it
            Vector3 from = pc.transform.position; float len = Vector3.Distance(from, stand); for (float t = 0; t < 1; t += Time.deltaTime / Mathf.Max(.15f, len / 1.1f)) { pc.Teleport(Vector3.Lerp(from, stand, t)); yield return null; } pc.Teleport(stand);
            float to = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, start = pc.Yaw, k = Mathf.Abs(Mathf.DeltaAngle(start, to)); for (float t = 0; t < 1; t += Time.deltaTime / Mathf.Max(.1f, k / 170)) { pc.Look(Mathf.LerpAngle(start, to, Mathf.SmoothStep(0, 1, t)), Mathf.Lerp(pc.Pitch, 0, t)); yield return null; }
            for (float t = 0; t < 1.4f && Mathf.Abs(Mathf.DeltaAngle(yaw, to)) > 2; t += Time.deltaTime) { yaw = Mathf.MoveTowardsAngle(yaw, to, 150 * Time.deltaTime); yield return null; }
            yaw = to; seatBase = new Vector3(stand.x, stand.y, stand.z); slide = Vector3.zero; Sitting = true; Doing = "sitting down"; Rig.allowSteps = false; Rig.planted.Clear(); Rig.planted.Add(Limb.LeftFoot); Rig.planted.Add(Limb.RightFoot); Rig.rest.Clear(); Rig.rest.Add(HumanBodyBones.Hips); Rig.seatHeight = s.At.y; Rig.contactWeight = 0; Rig.contactsActive = true; Player.Play(sitEnter, .3f, 1, 0, true);
            while (!Player.CurrentFinished) { Rig.contactWeight = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, .9f, Player.CurrentNormalized)); yield return null; }
            Rig.contactWeight = 1; Player.Play(sitIdle, .35f, 1, 0, true); Seated = true; Doing = "sitting"; act = null;
        }
        IEnumerator Rise()
        {
            Seated = false; Doing = "standing up"; Player.Play(sitExit, .3f, 1, 0, true); while (!Player.CurrentFinished) { Rig.contactWeight = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.05f, .4f, Player.CurrentNormalized)); yield return null; }
            Leave(); act = null; if (pc) pc.Frozen = false;
        }
        /// Something else has taken charge of the player: on her feet at once.
        void Leave() { var here = transform.position; End(); y = Anchor.y; settle = here - Anchor; settle.y = 0; if (settle.magnitude > .5f) settle = Vector3.zero; Player.Play(idle, .3f, 1, 0, true); }
        void End() { Sitting = Seated = false; seat = null; if (!Rig) return; Rig.contactsActive = false; Rig.contactWeight = 1; Rig.seatHeight = null; Rig.rest.Clear(); Rig.planted.Clear(); }
    }
}
