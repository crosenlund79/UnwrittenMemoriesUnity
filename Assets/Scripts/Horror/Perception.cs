using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    public enum Sense { Distort, Aberration, Tunnel, Dark, Desaturate, Blur, Focus, Grain, Sway, Shake, Fov, Underwater }

    /// What is wrong with Claire's eyes right now. One global volume, under the player's own graphics settings, and a few numbers
    /// the camera reads (sway, shake, field of view). Every channel eases to its goal; a scene change clears them all.
    public class Perception : MonoBehaviour
    {
        public static Perception I { get; private set; }
        readonly float[] v = new float[12], goal = new float[12], rate = new float[12];
        /// The distance that stays sharp while Focus is up (the thing she cannot stop looking at).
        public float focusDistance = 1.2f;
        /// Selective focus: far blur that is always there in a scene, set by SelectiveFocus. Zero start = none.
        public float farStart, farEnd, farBlur;
        public Color underwaterTint = new(.35f, .55f, .5f);
        Volume vol; VolumeProfile p; LensDistortion lens; ChromaticAberration ca; Vignette vig; DepthOfField dof; ColorAdjustments col; FilmGrain grain;

        void Awake()
        {
            I = this; p = ScriptableObject.CreateInstance<VolumeProfile>(); vol = gameObject.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 80; vol.sharedProfile = p;
            lens = p.Add<LensDistortion>(); ca = p.Add<ChromaticAberration>(); vig = p.Add<Vignette>(); dof = p.Add<DepthOfField>(); col = p.Add<ColorAdjustments>(); grain = p.Add<FilmGrain>();
            for (int i = 0; i < rate.Length; i++) rate[i] = 1;
        }
        public float this[Sense s] => v[(int)s];
        public void Set(Sense s, float to, float seconds) { int i = (int)s; goal[i] = to; rate[i] = Mathf.Abs(to - v[i]) / Mathf.Max(.001f, seconds); if (seconds <= 0) v[i] = to; }
        public Coroutine Pulse(Sense s, float peak, float rise, float hold, float fall) => StartCoroutine(PulseRun(s, peak, rise, hold, fall));
        IEnumerator PulseRun(Sense s, float peak, float rise, float hold, float fall) { float back = goal[(int)s]; Set(s, peak, rise); yield return new WaitForSeconds(rise + hold); Set(s, back, fall); }
        public void Clear() { StopAllCoroutines(); for (int i = 0; i < v.Length; i++) { v[i] = goal[i] = 0; } farStart = farEnd = farBlur = 0; focusDistance = 1.2f; }

        // what the camera reads
        public float Roll => (Mathf.Sin(Time.time * .7f) * 2.2f + Mathf.Sin(Time.time * 1.13f) * 1.1f) * v[(int)Sense.Sway] + (Mathf.PerlinNoise(Time.time * 18, 3) - .5f) * 3 * v[(int)Sense.Shake];
        public Vector2 Wobble { get { float s = v[(int)Sense.Sway], k = v[(int)Sense.Shake], t = Time.time; return new Vector2(Mathf.Sin(t * .53f) * 1.6f * s + (Mathf.PerlinNoise(t * 17, 9) - .5f) * 2.2f * k, Mathf.Sin(t * .41f) * 1.1f * s + (Mathf.PerlinNoise(t * 15, 4) - .5f) * 1.6f * k); } }
        public float Fov => v[(int)Sense.Fov] + Mathf.Sin(Time.time * .9f) * 2.5f * v[(int)Sense.Distort];

        void Update()
        {
            float dt = Time.unscaledDeltaTime; for (int i = 0; i < v.Length; i++) v[i] = Mathf.MoveTowards(v[i], goal[i], rate[i] * dt);
            float d = v[(int)Sense.Distort], a = v[(int)Sense.Aberration] + d * .5f, t = v[(int)Sense.Tunnel], dk = v[(int)Sense.Dark], ds = v[(int)Sense.Desaturate], b = v[(int)Sense.Blur], f = v[(int)Sense.Focus], gr = v[(int)Sense.Grain], uw = v[(int)Sense.Underwater];
            bool On(VolumeParameter x, bool on) { x.overrideState = on; return on; }
            if (On(lens.intensity, d > .001f)) { lens.intensity.value = -.42f * d * (.75f + .25f * Mathf.Sin(Time.time * 1.3f)); lens.scale.Override(1 + .12f * d); lens.xMultiplier.Override(1); lens.yMultiplier.Override(.85f + .15f * Mathf.Sin(Time.time * .8f)); } else { lens.scale.overrideState = false; }
            if (On(ca.intensity, a > .001f)) ca.intensity.value = Mathf.Clamp01(a);
            if (On(vig.intensity, t > .001f || uw > .001f)) { vig.intensity.value = .2f + .45f * t + .25f * uw; vig.smoothness.Override(.45f + .3f * t); vig.color.Override(Color.black); } else { vig.smoothness.overrideState = vig.color.overrideState = false; }
            if (On(col.postExposure, dk > .001f)) col.postExposure.value = -3.5f * dk;
            if (On(col.saturation, ds > .001f || uw > .001f)) col.saturation.value = Mathf.Lerp(-12, -100, Mathf.Clamp01(ds + uw * .3f));
            if (On(col.colorFilter, uw > .001f)) col.colorFilter.value = Color.Lerp(Color.white, underwaterTint, uw);
            if (On(grain.intensity, gr > .001f)) { grain.intensity.value = Mathf.Clamp01(gr); grain.type.Override(FilmGrainLookup.Medium4); } else grain.type.overrideState = false;
            // depth of field: the scene's own far blur, then a sharp distance, then everything gone soft
            bool any = farStart > 0 || f > .001f || b > .001f || uw > .001f; dof.focusMode.Override(any ? DepthOfFieldMode.Manual : DepthOfFieldMode.Off); dof.focusMode.overrideState = any;
            if (any)
            {
                float fs = farStart > 0 ? farStart : 400, fe = farStart > 0 ? farEnd : 800, ns = 0, ne = 0, near = 0;
                if (f > .001f) { fs = Mathf.Lerp(fs, focusDistance * 1.25f, f); fe = Mathf.Lerp(fe, focusDistance * 2.4f, f); ne = focusDistance * .55f * f; near = 6 * f; }
                if (uw > .001f) { fs = Mathf.Lerp(fs, 1.4f, uw); fe = Mathf.Lerp(fe, 6, uw); }
                if (b > .001f) { fs = Mathf.Lerp(fs, .12f, b); fe = Mathf.Lerp(fe, .9f, b); ne = Mathf.Lerp(ne, .1f, b); }
                dof.farFocusStart.Override(fs); dof.farFocusEnd.Override(Mathf.Max(fs + .05f, fe));
                if (ne <= .011f) { ns = 0; ne = .01f; } dof.nearFocusStart.Override(0); dof.nearFocusEnd.Override(ne); dof.quality.Override(farBlur > 1 ? 2 : 1);   // blur radii come from the player's quality tier
            }
        }
    }
}
