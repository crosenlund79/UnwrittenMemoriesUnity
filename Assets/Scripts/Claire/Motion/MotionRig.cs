// Reused from Naughty (M003 Motion Lab, FrogBox Games). Changes here: soleExtra, seatHeight, strideScale, stanceScale, stepError, straighten, ground probe height.
using System.Collections.Generic;
using UnityEngine;

namespace Naughty.Motion
{
    public enum Limb { LeftFoot, RightFoot, LeftHand, RightHand }

    /// <summary>
    /// Procedural layer applied after the Humanoid animation each frame:
    /// <list type="bullet">
    /// <item>ground-adaptive feet (stairs, slopes) with pelvis lowering;</item>
    /// <item>foot locking (no sliding while a foot is planted) and procedural steps when the body turns or settles;</item>
    /// <item>a contact solver for sitting and floor poses (body rests on what is below it; planted hands and feet touch);</item>
    /// <item>breathing, look-at (spine, neck, head and eyes share the turn) and hand IK to targets.</item>
    /// </list>
    /// Works with any Humanoid Animator; the character root is the transform that moves through the world.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class MotionRig : MonoBehaviour
    {
        [Header("Features")]
        public bool footIK = true;
        public bool footLocking = true;
        public bool lookAt = true;
        public bool breathing = true;
        public bool handIK = true;

        [Header("Ground")]
        public LayerMask groundMask = ~0;
        [Tooltip("Procedural steps: set by the behaviour layer while standing (turning in place, settling after a stop).")]
        public bool allowSteps = true;

        [Tooltip("Thickness of the shoe sole below the bare foot (metres).")]
        public float soleExtra;
        [Tooltip("Length of the steps relative to the clip.")]
        public float strideScale = 1f;
        [Tooltip("Distance between the feet relative to the clip (1 = as made).")]
        public float stanceScale = 1f;
        [Tooltip("Standing: how far a planted foot may be from where it belongs before it takes a step (metres).")]
        public float stepError = 0.13f;
        [Tooltip("0..1: raises the pelvis until the legs are nearly straight.")]
        public float straighten;
        /// <summary>World height of the seat while sitting; replaces the raycast below the pelvis (furniture colliders are plain boxes).</summary>
        public float? seatHeight;

        [Header("Breathing")]
        public float breathsPerMinute = 14f;
        public float breathDepth = 1f;
        [Tooltip("0..1, raises rate and depth after effort (stairs); decays by itself.")]
        public float exertion;

        public Animator Animator { get; private set; }
        public Transform Root { get; private set; }
        /// <summary>Size relative to a 1.7 m adult (Humanoid human scale / 0.9).</summary>
        public float Scale { get; private set; } = 1f;
        public bool Ready => Animator && _hips;
        public float LegLength { get; private set; } = 0.85f;
        /// <summary>Direction the character faces, measured from the skeleton (models may face -Z or +Z of their root).</summary>
        public Vector3 Forward => Root ? Root.rotation * _facingLocal : Vector3.forward;
        public Vector3 Right => Vector3.Cross(Vector3.up, Forward);
        public Quaternion FacingRotation => Quaternion.LookRotation(Forward, Vector3.up);
        Vector3 _facingLocal = Vector3.forward;
        /// <summary>Raised for one frame when a foot plants (useful to time a stop on a step).</summary>
        public bool LeftJustPlanted => _l != null && _l.justPlanted;
        public bool RightJustPlanted => _r != null && _r.justPlanted;
        /// <summary>Diagnostics: horizontal foot travel while the animated foot is in stance (on the ground), before and after the rig.</summary>
        public float SlipRaw { get; private set; }
        public float SlipSolved { get; private set; }
        public float SlipSeconds { get; private set; }
        public void ResetSlip() { SlipRaw = SlipSolved = SlipSeconds = 0f; }
        public bool AnyStepping => (_l != null && _l.stepping) || (_r != null && _r.stepping);

        // ------------------------------------------------------------------ contacts (sitting, floor poses)

        /// <summary>When true, the body is lowered or raised so it rests on what is beneath it and planted limbs touch.</summary>
        public bool contactsActive;
        /// <summary>Limbs held on the surface below them by IK while contacts are active.</summary>
        public readonly HashSet<Limb> planted = new();
        /// <summary>Body parts that should rest on the surface (pelvis on a seat, chest on the mat, ...).</summary>
        public readonly HashSet<HumanBodyBones> rest = new();
        /// <summary>0..1: how strongly rest parts and planted limbs are pulled to the surface (penetration is always prevented).</summary>
        public float contactWeight = 1f;

        // ------------------------------------------------------------------ look-at and hands

        Transform _lookTarget;
        Vector3? _lookPoint;
        float _lookWeight, _lookWeightTarget, _lookBodyShare = 1f;
        Vector3 _lookDir;

        class Arm
        {
            public Transform upper, lower, hand, middle;
            public Transform target;
            public Vector3 targetPos, offset;
            public Quaternion? targetRot;
            public float weight, weightTarget, rate = 3f;
            public float Length => (lower.position - upper.position).magnitude + (hand.position - lower.position).magnitude;
        }

        class Leg
        {
            public Transform upper, lower, foot, toes;
            public float sole;
            public Quaternion footLocalLevel;           // foot rotation (relative to root) when standing flat
            public Vector3 animPos, prevAnimPos;
            public Quaternion animRot;
            public float groundY;
            public Vector3 normal = Vector3.up;
            public bool grounded;
            public Vector3 desired;
            public Quaternion desiredRot;
            public bool locked, stepping, justPlanted, wasStance;
            public Vector3 lockPos;
            public Quaternion lockRot;
            public float lockWeight, stepT, stepDuration;
            public Vector3 stepFrom;
            public Quaternion stepFromRot;
            public Vector3 final, prevFinal;
            public Quaternion finalRot;
            public float Length => (lower.position - upper.position).magnitude + (foot.position - lower.position).magnitude;
        }

        Leg _l, _r;
        Arm _la, _ra;
        Transform _hips, _spine, _chest, _upperChest, _neck, _head, _leftEye, _rightEye;
        Transform _lShoulder, _rShoulder;
        Quaternion _headLocalFwdToRoot;
        Vector3 _headFwdLocal, _leftEyeFwdLocal, _rightEyeFwdLocal;
        float _pelvisOffset, _pelvisVel, _contactOffset, _contactVel, _breathPhase;
        bool _first = true;

        // ================================================================= setup

        /// <summary>Binds to a Humanoid Animator. Call while the character stands in a neutral pose (idle).</summary>
        public void Bind(Animator animator, Transform root)
        {
            Animator = animator;
            Root = root ? root : transform;
            _first = true;
            if (!animator || !animator.isHuman) { _hips = null; return; }
            Scale = Mathf.Max(0.3f, animator.humanScale / 0.9f);
            Transform B(HumanBodyBones b) => animator.GetBoneTransform(b);
            _hips = B(HumanBodyBones.Hips);
            _spine = B(HumanBodyBones.Spine);
            _chest = B(HumanBodyBones.Chest);
            _upperChest = B(HumanBodyBones.UpperChest);
            _neck = B(HumanBodyBones.Neck);
            _head = B(HumanBodyBones.Head);
            _lShoulder = B(HumanBodyBones.LeftShoulder);
            _rShoulder = B(HumanBodyBones.RightShoulder);
            _leftEye = B(HumanBodyBones.LeftEye) ?? FindDeep(animator.transform, "l_eye", "lEye", "eye.L", "LeftEye", "eye_l");
            _rightEye = B(HumanBodyBones.RightEye) ?? FindDeep(animator.transform, "r_eye", "rEye", "eye.R", "RightEye", "eye_r");
            _l = MakeLeg(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, animator.leftFeetBottomHeight);
            _r = MakeLeg(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes, animator.rightFeetBottomHeight);
            _la = new Arm { upper = B(HumanBodyBones.LeftUpperArm), lower = B(HumanBodyBones.LeftLowerArm), hand = B(HumanBodyBones.LeftHand), middle = B(HumanBodyBones.LeftMiddleProximal) };
            _ra = new Arm { upper = B(HumanBodyBones.RightUpperArm), lower = B(HumanBodyBones.RightLowerArm), hand = B(HumanBodyBones.RightHand), middle = B(HumanBodyBones.RightMiddleProximal) };
            LegLength = _l.Length;
            var across = _r.upper.position - _l.upper.position;
            var fwd = Vector3.Cross(across, Vector3.up); fwd.y = 0f;
            _facingLocal = fwd.sqrMagnitude > 1e-6f ? Quaternion.Inverse(Root.rotation) * fwd.normalized : Vector3.forward;
            CalibrateNeutral();

            Leg MakeLeg(HumanBodyBones u, HumanBodyBones lo, HumanBodyBones f, HumanBodyBones t, float sole) =>
                new Leg { upper = B(u), lower = B(lo), foot = B(f), toes = B(t), sole = (sole > 0.01f ? sole : 0.07f * Scale) + soleExtra };
        }

        /// <summary>Re-measures neutral directions (head and eye forward, flat foot). Call when the character stands in idle.</summary>
        public void CalibrateNeutral()
        {
            if (!Ready) return;
            var fwd = Forward;
            if (_head) _headFwdLocal = Quaternion.Inverse(_head.rotation) * fwd;
            if (_leftEye) _leftEyeFwdLocal = Quaternion.Inverse(_leftEye.rotation) * fwd;
            if (_rightEye) _rightEyeFwdLocal = Quaternion.Inverse(_rightEye.rotation) * fwd;
            foreach (var leg in new[] { _l, _r })
                leg.footLocalLevel = Quaternion.Inverse(Root.rotation) * leg.foot.rotation;
            _lookDir = fwd;
        }

        static Transform FindDeep(Transform t, params string[] names)
        {
            foreach (var n in names) if (t.name == n) return t;
            for (int i = 0; i < t.childCount; i++) { var r = FindDeep(t.GetChild(i), names); if (r) return r; }
            return null;
        }

        /// <summary>Forget locks and smoothing (after teleporting or changing behaviour abruptly).</summary>
        public void ResetState()
        {
            _first = true;
            foreach (var leg in new[] { _l, _r })
                if (leg != null) { leg.locked = false; leg.stepping = false; leg.lockWeight = 0f; }
        }

        // ================================================================= public controls

        public void LookAt(Transform target, float weight = 1f, float bodyShare = 1f)
        {
            _lookTarget = target; _lookPoint = null; _lookWeightTarget = weight; _lookBodyShare = bodyShare;
        }

        public void LookAt(Vector3 point, float weight = 1f, float bodyShare = 1f)
        {
            _lookTarget = null; _lookPoint = point; _lookWeightTarget = weight; _lookBodyShare = bodyShare;
        }

        public void ClearLook() => _lookWeightTarget = 0f;
        public bool HasLookTarget => _lookWeightTarget > 0f;
        public Vector3? LookPoint => _lookTarget ? _lookTarget.position : _lookPoint;

        /// <summary>Moves a hand to a target (a moving transform, e.g. a door handle) with a weight that fades in over 1/rate seconds.</summary>
        public void Reach(bool right, Transform target, Vector3 offset, float weight = 1f, float rate = 2.5f, Quaternion? rotation = null)
        {
            var a = right ? _ra : _la;
            if (a == null) return;
            a.target = target; a.offset = offset; a.weightTarget = weight; a.rate = rate; a.targetRot = rotation;
        }

        public void Reach(bool right, Vector3 point, float weight = 1f, float rate = 2.5f)
        {
            var a = right ? _ra : _la;
            if (a == null) return;
            a.target = null; a.targetPos = point; a.weightTarget = weight; a.rate = rate; a.targetRot = null;
        }

        public void Release(bool right, float rate = 3f)
        {
            var a = right ? _ra : _la;
            if (a == null) return;
            a.weightTarget = 0f; a.rate = rate;
        }

        public float ReachWeight(bool right) => (right ? _ra : _la)?.weight ?? 0f;
        public float ArmLength(bool right) => (right ? _ra : _la)?.Length ?? 0.6f;
        public Transform Hand(bool right) => (right ? _ra : _la)?.hand;
        public Transform Shoulder(bool right) => (right ? _ra : _la)?.upper;
        public Transform Head => _head;
        public Transform Hips => _hips;
        public Vector3 FootPosition(bool right) => (right ? _r : _l).final;

        // ================================================================= frame

        void LateUpdate()
        {
            if (!Ready || !Animator.isActiveAndEnabled) return;
            float dt = Mathf.Max(Time.deltaTime, 1e-4f);
            StretchStride();
            ReadLegs();
            if (footIK || contactsActive) ApplyBodyHeight(dt);
            if (footIK || contactsActive) SolveLegs(dt);
            if (breathing) Breathe(dt);
            if (lookAt) ApplyLook(dt);
            if (handIK || contactsActive) SolveArms(dt);
            foreach (var leg in new[] { _l, _r }) leg.prevAnimPos = leg.animPos;
            _first = false;
        }

        // ------------------------------------------------------------------ legs

        /// <summary>Longer or shorter steps than the clip was made with: the feet's reach ahead of and behind the hips is scaled.</summary>
        void StretchStride()
        {
            if (contactsActive || Mathf.Abs(strideScale - 1f) < 0.01f && Mathf.Abs(stanceScale - 1f) < 0.01f) return;
            var fwd = Forward; var across = Right;
            foreach (var leg in new[] { _l, _r })
            {
                var rot = leg.foot.rotation;
                float reach = Vector3.Dot(leg.foot.position - _hips.position, fwd);
                var knee = Vector3.ProjectOnPlane(leg.lower.position - leg.upper.position, leg.foot.position - leg.upper.position) * 4f + fwd * 0.2f;
                TwoBoneIK.Solve(leg.upper, leg.lower, leg.foot, leg.foot.position + fwd * (reach * (strideScale - 1f)) + across * (Vector3.Dot(leg.foot.position - _hips.position, across) * (stanceScale - 1f)), knee, 1f);
                leg.foot.rotation = rot;
            }
        }

        void ReadLegs()
        {
            foreach (var leg in new[] { _l, _r })
            {
                leg.animPos = leg.foot.position;
                leg.animRot = leg.foot.rotation;
                if (_first) leg.prevAnimPos = leg.animPos;
                float floor = Root.position.y;
                leg.grounded = Ground(leg.animPos, out float gy, out Vector3 n);
                if (leg.toes && Ground(leg.toes.position, out float ty, out _)) { gy = leg.grounded ? Mathf.Max(gy, ty) : ty; leg.grounded = true; }
                leg.groundY = leg.grounded ? gy : floor;
                leg.normal = leg.grounded ? n : Vector3.up;
                // the animation is authored on a flat floor at the root height: keep its lift, follow the real ground
                float rel = leg.animPos.y - floor;
                leg.desired = new Vector3(leg.animPos.x, leg.groundY + rel, leg.animPos.z);
                float liftAboveSole = rel - leg.sole;
                float flat = Mathf.Clamp01(1f - liftAboveSole / (0.06f * Scale));
                var level = Quaternion.FromToRotation(Vector3.up, leg.normal);
                leg.desiredRot = Quaternion.Slerp(leg.animRot, level * leg.animRot, flat);
            }
        }

        bool Ground(Vector3 p, out float y, out Vector3 normal)
        {
            float up = 0.28f;   // no higher than a stair: the feet do not climb furniture
            if (Physics.Raycast(p + Vector3.up * up, Vector3.down, out var hit, up + 0.8f * Scale, groundMask, QueryTriggerInteraction.Ignore))
            {
                y = hit.point.y; normal = hit.normal; return true;
            }
            y = 0f; normal = Vector3.up; return false;
        }

        void ApplyBodyHeight(float dt)
        {
            // legs: lower the pelvis when a foot must reach lower than the animation's floor (stairs down, uneven ground)
            float need = 0f;
            if (footIK && !contactsActive)
                foreach (var leg in new[] { _l, _r }) need = Mathf.Min(need, leg.desired.y - leg.animPos.y);
            need = Mathf.Max(need, -0.35f * LegLength);
            if (footIK && !contactsActive && straighten > 0f)
            {
                float rise = 0.12f * Scale;
                foreach (var leg in new[] { _l, _r })
                {
                    var d = leg.upper.position - (leg.locked ? leg.lockPos : leg.desired); float level = d.x * d.x + d.z * d.z, reach = leg.Length * 0.985f;
                    rise = Mathf.Min(rise, Mathf.Sqrt(Mathf.Max(0f, reach * reach - level)) - d.y);
                }
                need += Mathf.Max(0f, rise) * straighten;
            }
            _pelvisOffset = _first ? need : Mathf.SmoothDamp(_pelvisOffset, need, ref _pelvisVel, 0.09f, Mathf.Infinity, dt);

            // contacts: rest on the surface below, let planted limbs reach, never sink into it
            float target = 0f;
            if (contactsActive) target = ContactOffset();
            _contactOffset = _first ? target : Mathf.SmoothDamp(_contactOffset, target, ref _contactVel, 0.12f, Mathf.Infinity, dt);

            _hips.position += Vector3.up * (_pelvisOffset + _contactOffset);
        }

        static readonly (HumanBodyBones bone, float radius)[] BodySpheres =
        {
            (HumanBodyBones.Hips, 0.10f), (HumanBodyBones.Spine, 0.11f), (HumanBodyBones.Chest, 0.11f), (HumanBodyBones.UpperChest, 0.11f),
            (HumanBodyBones.Neck, 0.06f), (HumanBodyBones.Head, 0.10f),
            (HumanBodyBones.LeftUpperLeg, 0.09f), (HumanBodyBones.RightUpperLeg, 0.09f),
            (HumanBodyBones.LeftLowerLeg, 0.055f), (HumanBodyBones.RightLowerLeg, 0.055f),
            (HumanBodyBones.LeftFoot, 0.06f), (HumanBodyBones.RightFoot, 0.06f), (HumanBodyBones.LeftToes, 0.025f), (HumanBodyBones.RightToes, 0.025f),
            (HumanBodyBones.LeftLowerArm, 0.045f), (HumanBodyBones.RightLowerArm, 0.045f),
            (HumanBodyBones.LeftHand, 0.03f), (HumanBodyBones.RightHand, 0.03f),
        };

        /// <summary>Vertical body offset: lower until resting parts and planted limbs touch, but never into the surface.</summary>
        float ContactOffset()
        {
            float lowerWanted = 0f, lowerAllowed = float.MaxValue;
            foreach (var (bone, r) in BodySpheres)
            {
                var t = Animator.GetBoneTransform(bone);
                if (!t) continue;
                if (IsPlantedBone(bone) || IsFreeStraightLeg(bone)) continue;
                Vector3 p = t.position;
                float radius = r * Scale;
                if (bone == HumanBodyBones.LeftUpperLeg || bone == HumanBodyBones.RightUpperLeg)
                {
                    var knee = Animator.GetBoneTransform(bone == HumanBodyBones.LeftUpperLeg ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
                    if (knee) p = Vector3.Lerp(p, knee.position, 0.5f);   // mid-thigh
                }
                if (!Ground(p, out float gy, out _)) gy = Root.position.y;
                if (seatHeight.HasValue)
                {
                    if (bone != HumanBodyBones.Hips) continue;
                    gy = seatHeight.Value;
                }
                float clearance = p.y - radius - gy;
                lowerAllowed = Mathf.Min(lowerAllowed, clearance);
                if (rest.Contains(bone)) lowerWanted = Mathf.Max(lowerWanted, clearance);
            }
            foreach (var limb in planted)
            {
                float h = LimbClearance(limb, out float slack);
                lowerWanted = Mathf.Max(lowerWanted, h - slack);
            }
            if (lowerAllowed == float.MaxValue) lowerAllowed = 0f;
            return -Mathf.Min(lowerWanted * Mathf.Clamp01(contactWeight), lowerAllowed);
        }

        /// <summary>Diagnostics: approximate gap (metres) between a limb's contact point and the surface below it.</summary>
        public float Clearance(Limb limb) => Ready ? LimbClearance(limb, out _) : 0f;

        /// <summary>Diagnostics: approximate skin gap (metres, from bone spheres) between a body part and the surface below it.</summary>
        public float Clearance(HumanBodyBones bone)
        {
            if (!Ready) return 0f;
            foreach (var (b, r) in BodySpheres)
            {
                if (b != bone) continue;
                var t = Animator.GetBoneTransform(b);
                if (!t) return 0f;
                var p = t.position;
                if (b == HumanBodyBones.LeftUpperLeg || b == HumanBodyBones.RightUpperLeg)
                {
                    var knee = Animator.GetBoneTransform(b == HumanBodyBones.LeftUpperLeg ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
                    if (knee) p = Vector3.Lerp(p, knee.position, 0.5f);
                }
                if (!Ground(p, out float gy, out _)) gy = Root.position.y;
                return p.y - r * Scale - gy;
            }
            return 0f;
        }

        /// <summary>Diagnostics: the body part closest to (or deepest into) the surface below it.</summary>
        public float LowestClearance(out HumanBodyBones part)
        {
            float best = float.MaxValue; part = HumanBodyBones.Hips;
            foreach (var (b, _) in BodySpheres)
            {
                float c = Clearance(b);
                if (c < best) { best = c; part = b; }
            }
            return best;
        }

        /// <summary>Sitting or lying with straight legs: the pelvis decides the height and the legs are lifted onto the floor by IK,
        /// because how steeply a pose points the legs down differs between figures.</summary>
        bool IsFreeStraightLeg(HumanBodyBones b)
        {
            Leg leg;
            Limb limb;
            switch (b)
            {
                case HumanBodyBones.LeftUpperLeg: case HumanBodyBones.LeftLowerLeg: case HumanBodyBones.LeftFoot: case HumanBodyBones.LeftToes: leg = _l; limb = Limb.LeftFoot; break;
                case HumanBodyBones.RightUpperLeg: case HumanBodyBones.RightLowerLeg: case HumanBodyBones.RightFoot: case HumanBodyBones.RightToes: leg = _r; limb = Limb.RightFoot; break;
                default: return false;
            }
            return rest.Contains(HumanBodyBones.Hips) && !planted.Contains(limb) && (leg.foot.position - leg.upper.position).magnitude > leg.Length * 0.94f;
        }

        bool IsPlantedBone(HumanBodyBones b) =>
            (planted.Contains(Limb.LeftFoot) && (b == HumanBodyBones.LeftFoot || b == HumanBodyBones.LeftToes)) ||
            (planted.Contains(Limb.RightFoot) && (b == HumanBodyBones.RightFoot || b == HumanBodyBones.RightToes)) ||
            (planted.Contains(Limb.LeftHand) && b == HumanBodyBones.LeftHand) ||
            (planted.Contains(Limb.RightHand) && b == HumanBodyBones.RightHand);

        /// <summary>Height of a limb's contact point above the surface below it, and how far the limb could still extend.</summary>
        float LimbClearance(Limb limb, out float slack)
        {
            if (limb == Limb.LeftFoot || limb == Limb.RightFoot)
            {
                var leg = limb == Limb.LeftFoot ? _l : _r;
                float h = leg.foot.position.y - leg.sole - leg.groundY;
                if (leg.toes) h = Mathf.Min(h, leg.toes.position.y - 0.025f * Scale - leg.groundY);
                slack = Mathf.Max(0f, (leg.Length * 0.995f - (leg.foot.position - leg.upper.position).magnitude) * 0.9f);
                return h;
            }
            var arm = limb == Limb.LeftHand ? _la : _ra;
            if (!Ground(arm.hand.position, out float gy, out _)) gy = Root.position.y;
            slack = Mathf.Max(0f, (arm.Length * 0.995f - (arm.hand.position - arm.upper.position).magnitude) * 0.9f);
            return arm.hand.position.y - 0.03f * Scale - gy;
        }

        void SolveLegs(float dt)
        {
            foreach (var leg in new[] { _l, _r })
            {
                var other = leg == _l ? _r : _l;
                bool isPlantedLimb = contactsActive && planted.Contains(leg == _l ? Limb.LeftFoot : Limb.RightFoot);
                // after the pelvis moved, re-read the animated foot (it moved with the body)
                Vector3 anim = leg.foot.position;
                Vector3 desired = new Vector3(anim.x, leg.desired.y, anim.z);
                if (contactsActive && !isPlantedLimb)
                {
                    desired = anim;   // free legs in poses follow the body, but not into the floor
                    float low = Mathf.Min(anim.y - 0.06f * Scale, leg.toes ? leg.toes.position.y - 0.025f * Scale : float.MaxValue);
                    if (rest.Contains(HumanBodyBones.Hips) && low < leg.groundY) desired += Vector3.up * ((leg.groundY - low) * Mathf.Clamp01(contactWeight));
                }
                if (isPlantedLimb)
                {
                    float lowest = Mathf.Min(anim.y - leg.sole, leg.toes ? leg.toes.position.y - 0.025f * Scale : float.MaxValue);
                    desired = anim + Vector3.up * ((leg.groundY - lowest) * Mathf.Clamp01(contactWeight));
                }

                float rel = leg.animPos.y - Root.position.y - leg.sole;
                Vector3 vel = (leg.animPos - leg.prevAnimPos) / dt;
                vel.y = 0f;
                bool stance = rel < 0.035f * Scale && (allowSteps || vel.magnitude < 0.45f * Scale);
                if (contactsActive) stance = false;
                leg.justPlanted = stance && !leg.wasStance && !_first;
                leg.wasStance = stance;

                Vector3 pos = desired;
                Quaternion rot = leg.desiredRot;
                if (footLocking && !contactsActive)
                {
                    if (leg.stepping)
                    {
                        leg.stepT += dt / leg.stepDuration;
                        float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(leg.stepT));
                        pos = Vector3.Lerp(leg.stepFrom, desired, s) + Vector3.up * (Mathf.Sin(Mathf.Clamp01(leg.stepT) * Mathf.PI) * 0.07f * Scale);
                        rot = Quaternion.Slerp(leg.stepFromRot, leg.desiredRot, s);
                        if (leg.stepT >= 1f) { leg.stepping = false; leg.locked = true; leg.lockPos = desired; leg.lockRot = leg.desiredRot; leg.lockWeight = 1f; }
                    }
                    else if (leg.locked)
                    {
                        Vector3 dev = desired - leg.lockPos; dev.y = 0f;
                        float yaw = Quaternion.Angle(leg.lockRot, leg.desiredRot);
                        bool idleStep = allowSteps && (dev.magnitude > stepError * Scale || yaw > 28f) && !other.stepping && (other.locked || !other.wasStance) && rel < 0.05f * Scale;
                        if (idleStep)
                        {
                            leg.stepping = true; leg.stepT = 0f; leg.stepFrom = leg.lockPos; leg.stepFromRot = leg.lockRot;
                            leg.stepDuration = Mathf.Lerp(0.3f, 0.42f, Mathf.Clamp01(dev.magnitude / (0.4f * Scale)));
                            leg.locked = false;
                        }
                        else if (!stance || dev.magnitude > 0.35f * Scale) leg.locked = false;
                        else leg.lockPos.y = desired.y;
                    }
                    else if (stance && !_first)
                    {
                        leg.locked = true;
                        leg.lockPos = leg.lockWeight > 0f ? Vector3.Lerp(desired, leg.final, leg.lockWeight) : desired;
                        leg.lockRot = leg.desiredRot;
                    }
                    if (!leg.stepping)
                    {
                        leg.lockWeight = Mathf.MoveTowards(leg.lockWeight, leg.locked ? 1f : 0f, dt / 0.12f);
                        pos = Vector3.Lerp(desired, leg.lockPos, leg.lockWeight);
                        rot = Quaternion.Slerp(leg.desiredRot, leg.lockRot, leg.lockWeight);
                    }
                }
                else { leg.locked = false; leg.stepping = false; leg.lockWeight = 0f; }

                if (isPlantedLimb && contactWeight > 0.5f)
                {
                    // flat foot on the mat, keep the animated heading
                    var level = Quaternion.FromToRotation(Vector3.up, leg.normal);
                    var flat = level * Root.rotation * leg.footLocalLevel;
                    var fwdAnim = Vector3.ProjectOnPlane(leg.animRot * (Quaternion.Inverse(leg.footLocalLevel) * Vector3.forward), leg.normal);
                    var fwdFlat = Vector3.ProjectOnPlane(flat * (Quaternion.Inverse(leg.footLocalLevel) * Vector3.forward), leg.normal);
                    rot = Quaternion.Slerp(leg.animRot, Quaternion.FromToRotation(fwdFlat, fwdAnim) * flat, 0.6f);
                }

                if (stance && !_first && !leg.stepping)
                {
                    var da = leg.animPos - leg.prevAnimPos; da.y = 0f;
                    var ds = pos - leg.prevFinal; ds.y = 0f;
                    SlipRaw += da.magnitude; SlipSolved += ds.magnitude; SlipSeconds += dt * 0.5f;
                }
                leg.prevFinal = pos;
                leg.final = pos;
                leg.finalRot = rot;
                var kneeHint = Forward + Vector3.up * 0.05f;
                if (leg.lower) kneeHint = Vector3.ProjectOnPlane(leg.lower.position - leg.upper.position, (leg.foot.position - leg.upper.position)) * 4f + Forward * 0.2f;
                TwoBoneIK.Solve(leg.upper, leg.lower, leg.foot, pos, kneeHint, 1f);
                leg.foot.rotation = rot;
            }
        }

        // ------------------------------------------------------------------ breathing

        void Breathe(float dt)
        {
            exertion = Mathf.MoveTowards(exertion, 0f, dt / 25f);
            float bpm = breathsPerMinute * (1f + exertion * 0.9f);
            _breathPhase += dt * bpm / 60f * Mathf.PI * 2f;
            // inhale slightly quicker than exhale
            float s = Mathf.Sin(_breathPhase);
            float b = (s > 0 ? s : s * 0.85f) * breathDepth * (1f + exertion * 0.8f);
            var right = Right;
            if (_chest) _chest.rotation = Quaternion.AngleAxis(-0.9f * b, right) * _chest.rotation;
            if (_upperChest) _upperChest.rotation = Quaternion.AngleAxis(-0.7f * b, right) * _upperChest.rotation;
            if (_neck) _neck.rotation = Quaternion.AngleAxis(1.2f * b, right) * _neck.rotation;   // keep the gaze steady
            var fwd = Forward;
            if (_lShoulder) _lShoulder.rotation = Quaternion.AngleAxis(0.6f * b, fwd) * _lShoulder.rotation;
            if (_rShoulder) _rShoulder.rotation = Quaternion.AngleAxis(-0.6f * b, fwd) * _rShoulder.rotation;
        }

        // ------------------------------------------------------------------ look-at

        void ApplyLook(float dt)
        {
            _lookWeight = Mathf.MoveTowards(_lookWeight, _lookWeightTarget, dt * 1.6f);
            if (_lookWeight <= 0.001f || !_head) return;
            Vector3? point = _lookTarget ? _lookTarget.position : _lookPoint;
            if (point == null) return;

            Vector3 eyes = _head.position + Root.up * 0.08f * Scale;
            Vector3 want = (point.Value - eyes).normalized;
            // limit to what a person does without turning the feet: 80 degrees sideways, 40 up/down
            Vector3 local = Quaternion.Inverse(FacingRotation) * want;
            float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(local.y, -1f, 1f)) * Mathf.Rad2Deg;
            yaw = Mathf.Clamp(yaw, -80f, 80f);
            pitch = Mathf.Clamp(pitch, -40f, 35f);
            want = FacingRotation * (Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward);
            if (_lookDir == Vector3.zero) _lookDir = Forward;
            _lookDir = Vector3.Slerp(_lookDir, want, 1f - Mathf.Exp(-dt * 6f)).normalized;

            // distribute the turn over the spine chain, the head takes the largest share
            var chain = new (Transform t, float share)[] { (_spine, 0.08f * _lookBodyShare), (_chest, 0.12f * _lookBodyShare), (_upperChest, 0.12f * _lookBodyShare), (_neck, 0.3f), (_head, 1f) };
            foreach (var (t, share) in chain)
            {
                if (!t) continue;
                Vector3 headFwd = _head.rotation * _headFwdLocal;
                var full = Quaternion.FromToRotation(headFwd, _lookDir);
                t.rotation = Quaternion.Slerp(Quaternion.identity, full, share * _lookWeight) * t.rotation;
            }
            foreach (var (eye, fwdLocal) in new[] { (_leftEye, _leftEyeFwdLocal), (_rightEye, _rightEyeFwdLocal) })
            {
                if (!eye) continue;
                Vector3 to = (point.Value - eye.position).normalized;
                Vector3 cur = eye.rotation * fwdLocal;
                var turn = Quaternion.FromToRotation(cur, to);
                turn.ToAngleAxis(out float ang, out Vector3 axis);
                if (ang > 180f) ang -= 360f;
                ang = Mathf.Clamp(ang, -22f, 22f) * _lookWeight;
                eye.rotation = Quaternion.AngleAxis(ang, axis) * eye.rotation;
            }
        }

        // ------------------------------------------------------------------ arms

        void SolveArms(float dt)
        {
            foreach (var arm in new[] { _la, _ra })
            {
                if (arm == null || !arm.hand) continue;
                var limb = arm == _la ? Limb.LeftHand : Limb.RightHand;
                if (contactsActive && planted.Contains(limb))
                {
                    if (!Ground(arm.hand.position, out float gy, out _)) gy = Root.position.y;
                    var target = arm.hand.position + Vector3.up * (gy + 0.03f * Scale - arm.hand.position.y);
                    TwoBoneIK.Solve(arm.upper, arm.lower, arm.hand, target, -Forward - Root.up, Mathf.Clamp01(contactWeight));
                    continue;
                }
                if (!handIK) { arm.weight = 0f; continue; }
                arm.weight = Mathf.MoveTowards(arm.weight, arm.weightTarget, dt * arm.rate);
                if (arm.weight <= 0.001f) continue;
                Vector3 goal = arm.target ? arm.target.TransformPoint(arm.offset) : arm.targetPos;
                // the goal is where the palm goes: move the wrist target back by the current wrist-to-palm offset
                if (arm.middle) goal -= Vector3.Lerp(Vector3.zero, arm.middle.position - arm.hand.position, 0.55f);
                var startRot = arm.hand.rotation;
                float w = Mathf.SmoothStep(0f, 1f, arm.weight);
                var side = arm == _ra ? Right : -Right;
                TwoBoneIK.Solve(arm.upper, arm.lower, arm.hand, goal, -Forward * 0.6f + side * 0.5f - Root.up * 0.6f, w);
                if (arm.targetRot.HasValue) arm.hand.rotation = Quaternion.Slerp(startRot, arm.targetRot.Value, w);
            }
        }
    }
}
