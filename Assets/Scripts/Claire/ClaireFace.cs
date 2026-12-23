using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UnwrittenMemories
{
    public enum Mood { Neutral, Fear, Panic, Surprise, Suspicion, Concern, Sadness, Anger, SubtleSmile, Pain, Exhaustion }
    public enum Viseme { Rest, AA, EE, OW, M, F }

    /// Her face. Every movement is one of the figure's own expression shapes over her own neutral face, so nothing here can change who she is.
    /// Layers, in order: mood, developer overrides, speech, eyelids (blinks, and lids that follow the eyes).
    [DefaultExecutionOrder(1500)]
    public class ClaireFace : MonoBehaviour
    {
        [Serializable] public class Channel { public string id; public Part[] parts; }
        [Serializable] public class Part { public SkinnedMeshRenderer mesh; public int pos = -1, neg = -1; }
        public Channel[] channels;
        public Mood mood; [Range(0, 1)] public float intensity = 1; [Tooltip("Seconds from one expression to the next."), Range(.05f, 3)] public float ease = .45f;
        public bool blinking = true, darting = true; [Tooltip("Lid shape per degree the eyes look up (measured from the figure).")] public float lidsPerDegree = -.03f;

        struct Look { public string shapes; public float every, open, dart; }      // seconds between blinks, how open the lids stay, how restless the eyes are
        static readonly Dictionary<Mood, Look> Moods = new()
        {
            [Mood.Neutral] = new() { shapes = "", every = 4.2f, open = 1, dart = .6f },
            [Mood.Fear] = new() { shapes = "BrowInnerUp .8 BrowUp .35 BrowSqueeze .45 EyeWide .75 MouthStretch .4 MouthFrown .2 JawOpen .12 MouthLowerDown .15", every = 2.6f, open = 1, dart = 1.6f },
            [Mood.Panic] = new() { shapes = "BrowInnerUp 1 BrowUp .5 BrowSqueeze .6 EyeWide 1 MouthStretch .75 JawOpen .38 MouthLowerDown .4 MouthUpperUp .2 NoseSneer .15", every = 1.7f, open = 1, dart = 2.6f },
            [Mood.Surprise] = new() { shapes = "BrowUp .95 BrowInnerUp .4 EyeWide .8 JawOpen .32 MouthFunnel .15", every = 5.5f, open = 1, dart = .3f },
            [Mood.Suspicion] = new() { shapes = "BrowDown .7 BrowSqueeze .6 EyeSquint .75 EyeBlink .12 MouthPress .6 MouthFrown .35 MouthDimple .3", every = 5.5f, open = 1, dart = .5f },
            [Mood.Concern] = new() { shapes = "BrowInnerUp 1 BrowSqueeze .85 EyeSquint .2 MouthFrown .55 MouthPress .4", every = 3.6f, open = 1, dart = .9f },
            [Mood.Sadness] = new() { shapes = "BrowInnerUp 1 BrowSqueeze .6 EyeBlink .16 EyeSquint .25 MouthFrown 1 MouthRollLower .2 MouthPress .3 CheekSquint .3", every = 3.2f, open = 1, dart = .3f },
            [Mood.Anger] = new() { shapes = "BrowDown 1 BrowSqueeze 1 EyeWide .35 EyeSquint .6 NoseSneer .9 CheekSquint .3 MouthPress .6 MouthFrown .65 MouthUpperUp .2", every = 6, open = 1, dart = .3f },
            [Mood.SubtleSmile] = new() { shapes = "MouthSmile .42 CheekSquint .28 EyeSquint .12 MouthDimple .12", every = 4, open = 1, dart = .5f },
            [Mood.Pain] = new() { shapes = "BrowDown .6 BrowInnerUp .45 BrowSqueeze .9 EyeSquint .9 EyeBlink .3 NoseSneer .6 CheekSquint .6 MouthStretch .6 MouthUpperUp .35 JawOpen .15 MouthLowerDown .3", every = 2.4f, open = 1, dart = .4f },
            [Mood.Exhaustion] = new() { shapes = "EyeBlink .36 BrowInnerUp .35 BrowUp .1 MouthFrown .25 JawOpen .1", every = 2.8f, open = .9f, dart = .2f },
        };
        static readonly string[] Mouths = { null, "vAA", "vEE", "vOW", "vM", "vF" };

        readonly Dictionary<string, int> index = new(); float[] felt, forced, now, speech; Claire me; float blink, blinkT = -1, next = 2, dartAt; bool twice, pressed; Quaternion restL, restR; float jaw; Vector2 dart, dartTo;
        public string[] Names { get { var n = new string[channels.Length]; for (int i = 0; i < n.Length; i++) n[i] = channels[i].id; return n; } }
        /// Where the eyes wander to around what she looks at, in degrees. The view adds it to her gaze.
        public Vector2 Dart => darting ? dart : Vector2.zero;
        public float Lids => blink; public int Blinks { get; private set; } public float this[string id] => index.TryGetValue(id, out int i) ? now[i] : 0;

        void Awake()
        {
            me = GetComponent<Claire>(); int n = channels.Length; felt = new float[n]; forced = new float[n]; now = new float[n]; speech = new float[n]; for (int i = 0; i < n; i++) { index[channels[i].id] = i; forced[i] = float.NaN; }
            restL = Quaternion.Inverse(me.head.rotation) * me.leftEye.rotation; restR = Quaternion.Inverse(me.head.rotation) * me.rightEye.rotation;
        }
        public void Feel(Mood m, float strength = 1, float seconds = -1) { mood = m; intensity = Mathf.Clamp01(strength); if (seconds >= 0) ease = Mathf.Max(.05f, seconds); }
        /// Developer panel: holds one shape at a value; NaN lets it go.
        public void Force(string id, float v) { if (index.TryGetValue(id, out int i)) forced[i] = v; }
        public void Free() { for (int i = 0; i < forced.Length; i++) forced[i] = float.NaN; }
        /// Speech, set every frame by ClaireLips: how much of each mouth shape, and how far the jaw is down.
        public void Say(float[] mouths, float jawOpen) { for (int v = 1; v < Mouths.Length; v++) if (index.TryGetValue(Mouths[v], out int i)) speech[i] = mouths[v]; jaw = jawOpen; }
        public void Blink() { if (blinkT < 0) blinkT = 0; }

        float Target(string shapes, string id) { int at = 0; while ((at = shapes.IndexOf(id + " ", at, StringComparison.Ordinal)) >= 0) { if (at == 0 || shapes[at - 1] == ' ') { int s = at + id.Length + 1, e = shapes.IndexOf(' ', s); return float.Parse(e < 0 ? shapes[s..] : shapes[s..e], System.Globalization.CultureInfo.InvariantCulture); } at++; } return 0; }
        Mood read = (Mood)(-1); float[] goal;
        void LateUpdate()
        {
            float dt = Time.deltaTime; var look = Moods[mood]; if (read != mood || goal == null) { read = mood; goal ??= new float[channels.Length]; for (int i = 0; i < goal.Length; i++) goal[i] = Target(look.shapes, channels[i].id); }
            float k = 1 - Mathf.Exp(-dt * 3.2f / Mathf.Max(.05f, ease)), talking = Mathf.Clamp01(jaw * 3);
            // eyelids: down fast, up slower, now and then twice
            if (blinkT < 0 && blinking && (next -= dt) <= 0) { blinkT = 0; Blinks++; twice = Random.value < .14f; next = look.every * Random.Range(.55f, 1.6f); }
            if (blinkT >= 0) { blinkT += dt / (mood == Mood.Exhaustion ? 1.7f : 1); blink = blinkT < .075f ? blinkT / .075f : blinkT < .115f ? 1 : 1 - (blinkT - .115f) / .16f; if (blink <= 0) { blink = 0; blinkT = twice ? 0 : -1; twice = false; } blink = Mathf.SmoothStep(0, 1, blink); }
            // lids follow the eyes
            float up = Pitch(me.leftEye, restL) * .5f + Pitch(me.rightEye, restR) * .5f;
            if (Time.time > dartAt) { dartAt = Time.time + Random.Range(.35f, 2.2f) / Mathf.Max(.3f, look.dart); dartTo = Random.insideUnitCircle * (1.3f + 1.6f * look.dart); } dart = Vector2.Lerp(dart, dartTo, 1 - Mathf.Exp(-38 * dt));
            for (int i = 0; i < channels.Length; i++)
            {
                var c = channels[i]; float mouth = c.id.StartsWith("Mouth") ? 1 - .55f * talking : 1; felt[i] = Mathf.Lerp(felt[i], goal[i] * intensity, k); float v = felt[i] * mouth;
                if (c.id == "JawOpen") v = Mathf.Max(v * (1 - .7f * talking), jaw); if (!float.IsNaN(forced[i])) v = forced[i]; else if (speech[i] > 0) v = Mathf.Max(v, speech[i]);
                if (c.id == "EyeBlink") v = Mathf.Max(v, blink); else if (c.id is "EyeWide" or "EyeSquint") v *= 1 - blink; else if (c.id == "EyeLookUpDown" && float.IsNaN(forced[i])) v = Mathf.Clamp(up * lidsPerDegree, -1, 1) * (1 - blink);
                if (Mathf.Abs(v - now[i]) < .0015f && v != 0) continue; now[i] = v; foreach (var p in c.parts) { if (p.pos >= 0) p.mesh.SetBlendShapeWeight(p.pos, Mathf.Max(0, v) * 100); if (p.neg >= 0) p.mesh.SetBlendShapeWeight(p.neg, Mathf.Max(0, -v) * 100); }
            }
        }
        /// Degrees the eye looks above the way the head faces.
        float Pitch(Transform eye, Quaternion rest)
        {
            var turn = eye.rotation * Quaternion.Inverse(me.head.rotation * rest); var f = me.transform.forward; if (me.Motion && me.Motion.Rig.Ready) f = me.Motion.Rig.Forward; f = Vector3.ProjectOnPlane(f, Vector3.up).normalized; Vector3 q = turn * f; return Mathf.Asin(Mathf.Clamp(q.y, -1, 1)) * Mathf.Rad2Deg;
        }
    }
}
