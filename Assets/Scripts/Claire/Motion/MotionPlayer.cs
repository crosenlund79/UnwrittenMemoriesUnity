// Reused unchanged from Naughty (M003 Motion Lab, FrogBox Games).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Naughty.Motion
{
    /// <summary>
    /// Plays Humanoid clips on any Animator with cross-fades (Playables API, no Animator Controller), forwards root motion
    /// and blends an optional finger pose on top (an avatar mask limited to the fingers). Engine-only: reusable in any project.
    /// </summary>
    [DisallowMultipleComponent]
    public class MotionPlayer : MonoBehaviour
    {
        [Tooltip("Global playback speed multiplier.")]
        public float speed = 1f;

        /// <summary>Root motion of the last animation step (world space delta position, delta rotation).</summary>
        public event Action<Vector3, Quaternion> RootMotion;

        public Animator Animator { get; private set; }

        class Slot
        {
            public AnimationClip clip;
            public AnimationClipPlayable playable;
            public float weight, target, fadeRate, speed = 1f;
            public bool footIK = true;
            public double time;
        }

        const int MaxSlots = 4;
        readonly List<Slot> _slots = new();
        PlayableGraph _graph;
        AnimationLayerMixerPlayable _layers;
        AnimationMixerPlayable _base;
        AnimationClipPlayable _handsPlayable;
        AnimationClip _handsClip;
        AvatarMask _handsMask;
        float _handsWeight, _handsTarget, _handsRate = 4f;
        RootMotionRelay _relay;

        /// <summary>The clip faded in last.</summary>
        public AnimationClip Current => _slots.Count > 0 ? _slots[^1].clip : null;
        /// <summary>Playback time of the current clip in seconds (not wrapped).</summary>
        public float CurrentTime => _slots.Count > 0 && _slots[^1].playable.IsValid() ? (float)_slots[^1].playable.GetTime() : 0f;
        /// <summary>Normalised time of the current clip: 0..1 for one-shot clips, wrapped for loops.</summary>
        public float CurrentNormalized
        {
            get
            {
                var c = Current;
                if (!c || c.length <= 0f) return 0f;
                float n = CurrentTime / c.length;
                return c.isLooping ? Mathf.Repeat(n, 1f) : Mathf.Clamp01(n);
            }
        }
        /// <summary>True once a one-shot clip played forward reached its end (or backwards reached its start).</summary>
        public bool CurrentFinished
        {
            get
            {
                if (_slots.Count == 0) return true;
                var s = _slots[^1];
                if (s.clip.isLooping) return false;
                return s.speed >= 0 ? CurrentTime >= s.clip.length : CurrentTime <= 0f;
            }
        }
        /// <summary>Weight of the current clip in the cross-fade (1 when the fade is complete).</summary>
        public float CurrentWeight => _slots.Count > 0 ? _slots[^1].weight : 0f;

        public void Bind(Animator animator)
        {
            Animator = animator;
            if (Animator)
            {
                Animator.applyRootMotion = true;
                _relay = Animator.GetComponent<RootMotionRelay>() ?? Animator.gameObject.AddComponent<RootMotionRelay>();
                _relay.player = this;
            }
            Rebuild();
        }

        internal void OnAnimatorMoved(Vector3 dp, Quaternion dq) => RootMotion?.Invoke(dp, dq);

        /// <summary>
        /// Cross-fades to a clip. A negative speed plays it backwards from its end. footIK applies the clip's Humanoid
        /// IK goals; turn it off for generated clips that have no goal curves (they would pull the feet to the origin).
        /// </summary>
        public void Play(AnimationClip clip, float fade = 0.3f, float clipSpeed = 1f, float startTime = -1f, bool restart = false, bool footIK = true)
        {
            if (!clip) return;
            if (!restart && _slots.Count > 0 && _slots[^1].clip == clip && _slots[^1].target >= 1f)
            {
                _slots[^1].speed = clipSpeed;
                ApplySpeeds();
                return;
            }
            foreach (var s in _slots) { s.target = 0f; s.fadeRate = 1f / Mathf.Max(0.01f, fade); }
            if (_slots.Count >= MaxSlots) _slots.RemoveAt(0);
            float t0 = startTime >= 0f ? startTime : (clipSpeed < 0 ? clip.length : 0f);
            _slots.Add(new Slot { clip = clip, weight = _slots.Count == 0 || fade <= 0f ? 1f : 0f, target = 1f, fadeRate = 1f / Mathf.Max(0.01f, fade), speed = clipSpeed, time = t0, footIK = footIK });
            Rebuild();
        }

        public float CurrentSpeed => _slots.Count > 0 ? _slots[^1].speed : 0f;
        /// <summary>Changes the playback speed of the current clip (e.g. slower walking on stairs).</summary>
        public void SetCurrentSpeed(float s)
        {
            if (_slots.Count == 0) return;
            _slots[^1].speed = s;
            ApplySpeeds();
        }

        /// <summary>Blends a finger-only pose on top of the body animation (weight 0 shows the clip's own fingers).</summary>
        public void SetHands(AnimationClip clip, float weight, float fade = 0.25f)
        {
            _handsTarget = clip ? weight : 0f;
            _handsRate = 1f / Mathf.Max(0.01f, fade);
            if (clip != _handsClip && clip)
            {
                _handsClip = clip;
                Rebuild();
            }
        }

        /// <summary>Recreates the graph on the current Animator, keeping clip times and weights (call after an avatar rebuild).</summary>
        public void Rebuild()
        {
            if (_graph.IsValid())
            {
                foreach (var s in _slots) if (s.playable.IsValid()) s.time = s.playable.GetTime();
                _graph.Destroy();
            }
            if (!Animator || _slots.Count == 0) return;

            _graph = PlayableGraph.Create("MotionPlayer");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            var output = AnimationPlayableOutput.Create(_graph, "Motion", Animator);
            _layers = AnimationLayerMixerPlayable.Create(_graph, 2);
            _base = AnimationMixerPlayable.Create(_graph, _slots.Count);
            _graph.Connect(_base, 0, _layers, 0);
            _layers.SetInputWeight(0, 1f);
            for (int i = 0; i < _slots.Count; i++)
            {
                var s = _slots[i];
                s.playable = AnimationClipPlayable.Create(_graph, s.clip);
                s.playable.SetApplyFootIK(s.footIK);
                s.playable.SetTime(s.time);
                s.playable.SetTime(s.time);
                _graph.Connect(s.playable, 0, _base, i);
            }
            if (_handsClip)
            {
                _handsPlayable = AnimationClipPlayable.Create(_graph, _handsClip);
                _handsPlayable.SetApplyFootIK(false);
                _graph.Connect(_handsPlayable, 0, _layers, 1);
                _layers.SetLayerMaskFromAvatarMask(1, HandsMask());
            }
            ApplySpeeds();
            ApplyWeights();
            output.SetSourcePlayable(_layers);
            _graph.Play();
        }

        AvatarMask HandsMask()
        {
            if (_handsMask) return _handsMask;
            _handsMask = new AvatarMask();
            for (var p = AvatarMaskBodyPart.Root; p < AvatarMaskBodyPart.LastBodyPart; p++)
                _handsMask.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers);
            return _handsMask;
        }

        void ApplySpeeds()
        {
            foreach (var s in _slots) if (s.playable.IsValid()) s.playable.SetSpeed(s.speed * speed);
        }

        void ApplyWeights()
        {
            if (!_base.IsValid()) return;
            float sum = 0f;
            foreach (var s in _slots) sum += s.weight;
            for (int i = 0; i < _slots.Count && i < _base.GetInputCount(); i++)
                _base.SetInputWeight(i, sum > 0f ? _slots[i].weight / sum : (i == _slots.Count - 1 ? 1f : 0f));
            if (_layers.IsValid() && _layers.GetInputCount() > 1) _layers.SetInputWeight(1, _handsClip ? _handsWeight : 0f);
        }

        void Update()
        {
            if (!_graph.IsValid()) return;
            float dt = Time.deltaTime;
            bool removed = false;
            for (int i = _slots.Count - 1; i >= 0; i--)
            {
                var s = _slots[i];
                s.weight = Mathf.MoveTowards(s.weight, s.target, s.fadeRate * dt);
                if (s.weight <= 0f && s.target <= 0f) { _slots.RemoveAt(i); removed = true; }
            }
            _handsWeight = Mathf.MoveTowards(_handsWeight, _handsTarget, _handsRate * dt);
            ApplySpeeds();
            if (removed) Rebuild(); else ApplyWeights();
        }

        void OnDisable()
        {
            if (_graph.IsValid())
            {
                foreach (var s in _slots) if (s.playable.IsValid()) s.time = s.playable.GetTime();
                _graph.Destroy();
            }
        }

        void OnEnable()
        {
            if (Animator && _slots.Count > 0) Rebuild();
        }

        void OnDestroy()
        {
            if (_graph.IsValid()) _graph.Destroy();
            if (_handsMask) Destroy(_handsMask);
        }
    }
}
