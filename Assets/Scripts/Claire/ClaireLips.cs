using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Speech on the face. Three ways in: a timed track of mouth shapes (for authored dialogue), an audio source to listen to, or nothing at all:
    /// then it follows whatever line Claire is saying in the game. Listening is an estimate from loudness and brightness, not phoneme recognition.
    [DefaultExecutionOrder(1400)]
    public class ClaireLips : MonoBehaviour
    {
        [Serializable] public struct Key { public float time; public Viseme shape; [Range(0, 1)] public float weight; }
        public AudioSource source; [Range(0, 2)] public float strength = 1;
        Claire me; List<Key> track; float t; readonly float[] wave = new float[512], spec = new float[256], mouths = new float[6]; float level, peak = .05f, bright, jaw, wasLevel; Viseme held; float heldFor;
        public float Level => level; public bool Speaking => track != null || Voice && Voice.isPlaying;
        AudioSource found; float search; AudioSource Voice { get { if (source) return source; if (!found && Time.time > search && Dialogue.I) { search = Time.time + .1f; var g = Dialogue.I.transform.Find("Claire"); found = g ? g.GetComponent<AudioSource>() : null; } return found; } }
        void Awake() => me = GetComponent<Claire>();
        /// Plays an authored track (times in seconds, ascending); start it together with its clip.
        public void Play(List<Key> keys) { track = keys != null && keys.Count > 0 ? keys : null; t = 0; }
        /// Holds one shape (developer panel). Rest lets it go.
        public void Hold(Viseme v, float seconds = 1.2f) { held = v; heldFor = seconds; }

        void LateUpdate()
        {
            float dt = Time.deltaTime; if (!me.Face || dt <= 0) return; Span<float> want = stackalloc float[6]; float open = 0;
            if (heldFor > 0) { heldFor -= dt; want[(int)held] = strength; open = held is Viseme.AA ? .3f : held is Viseme.OW ? .15f : held is Viseme.EE ? .08f : 0; }
            else if (track != null)
            {
                t += dt; int i = track.FindLastIndex(k => k.time <= t); if (i >= 0) { var a = track[i]; want[(int)a.shape] = a.weight; if (a.shape == Viseme.AA) open = .3f * a.weight; if (i == track.Count - 1 && t > a.time + .3f) track = null; }
            }
            else if (Voice && Voice.isPlaying)
            {
                Voice.GetOutputData(wave, 0); float e = 0; foreach (var s in wave) e += s * s; e = Mathf.Sqrt(e / wave.Length) / Mathf.Max(.05f, Voice.volume); peak = Mathf.Max(peak * Mathf.Exp(-dt * .25f), e, .02f); float l = Mathf.Clamp01(e / peak * 1.25f);
                Voice.GetSpectrumData(spec, 0, FFTWindow.Hanning); float lo = 0, mid = 0, hi = 0, hz = AudioSettings.outputSampleRate / 2f / spec.Length; for (int i = 1; i < spec.Length; i++) { float f = i * hz; if (f < 700) lo += spec[i]; else if (f < 2600) mid += spec[i]; else if (f < 9000) hi += spec[i]; }
                float sum = lo + mid + hi + 1e-6f; bright = Mathf.Lerp(bright, (mid + 2 * hi) / sum, 1 - Mathf.Exp(-22 * dt)); level = Mathf.Lerp(level, l, 1 - Mathf.Exp(-30 * dt)); float v = level * strength;
                float ee = Mathf.InverseLerp(.32f, .75f, bright), ow = Mathf.InverseLerp(.3f, .1f, bright); want[1] = v * .75f * (1 - Mathf.Max(ee, ow) * .7f); want[2] = v * .7f * ee; want[3] = v * .75f * ow; if (level < .16f && wasLevel > level) want[4] = .55f; if (hi / sum > .42f && level < .45f) want[5] = .5f; open = v * .34f * (1 - .45f * ee); wasLevel = level;
            }
            else level = 0;
            float k = 1 - Mathf.Exp(-20 * dt); for (int i = 0; i < 6; i++) mouths[i] = Mathf.Lerp(mouths[i], want[i], k); jaw = Mathf.Lerp(jaw, open, k); if (jaw < .002f) jaw = 0; me.Face.Say(mouths, jaw);
        }
    }
}
