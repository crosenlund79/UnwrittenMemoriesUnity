using System.Collections;
using System.Collections.Generic;
using SteamAudio;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace UnwrittenMemories
{
    /// Plays cues through Steam Audio: HRTF, volumetric occlusion, per-material transmission, and room reflections where a cue asks for them.
    /// Voices belong to the current environment; StopAll() destroys them, which also returns their simulation sources.
    public class Sound : MonoBehaviour
    {
        public static Sound I { get; private set; }
        class Voice { public AudioSource src; public SteamAudioSource steam; public Cue cue; public float vol, started; }
        readonly List<Voice> voices = new(); readonly List<LoopHandle> loops = new(); Transform root; float world = 1, worldGoal = 1, worldRate = 1; AudioSource speech; Coroutine talking;
        public int ActiveVoices { get { int n = 0; foreach (var v in voices) if (v.src && v.src.isPlaying) n++; return n; } }
        public int ActiveLoops { get { int n = 0; foreach (var l in loops) if (l.Alive) n++; return n; } }

        void Awake() { I = this; NewRoot(); }
        void NewRoot() { root = new GameObject("Voices").transform; root.SetParent(transform, false); }
        float Group(SoundGroup g) { var d = GraphicsOptions.I ? GraphicsOptions.I.Data : null; float k = duck[(int)g]; if (d == null) return k; return k * d.master * (g == SoundGroup.Music ? d.music : g == SoundGroup.Voice ? d.voice : d.effects); }
        readonly float[] duck = { 1, 1, 1, 1 }, duckGoal = { 1, 1, 1, 1 }, duckRate = { 1, 1, 1, 1 }; AudioLowPassFilter muffle; float muffleGoal = 22000, muffleRate = 1e5f;
        /// Takes a whole group of sounds down (or back up) over a time. Zero seconds is a cut: the sudden disappearance of the air.
        public void Duck(SoundGroup g, float level, float seconds) { duckGoal[(int)g] = level; duckRate[(int)g] = seconds <= 0 ? 1e6f : 1 / seconds; }
        /// Low-passes everything the listener hears: water over the ears, pressure, fainting. 22000 Hz is open.
        public void Muffle(float cutoff, float seconds) { muffleGoal = cutoff; muffleRate = Mathf.Abs((muffle ? muffle.cutoffFrequency : 22000) - cutoff) / Mathf.Max(.01f, seconds); }
        public float Length(string cue) { var c = Game.I.Bank.Find(cue); return c != null && c.clips.Length > 0 && c.clips[0] ? c.clips[0].length : 0; }

        Voice Make(Cue c)
        {
            foreach (var v in voices) if (v.src && !v.src.isPlaying && v.cue.world == c.world && v.cue.reflect == c.reflect && Time.unscaledTime > v.started + .1f) { v.cue = c; Setup(v); return v; }
            if (voices.Count >= 28) return null;
            var go = new GameObject("Voice"); go.transform.SetParent(root, false); var n = new Voice { src = go.AddComponent<AudioSource>(), cue = c }; n.src.playOnAwake = false;
            if (c.world) n.steam = go.AddComponent<SteamAudioSource>(); Setup(n); voices.Add(n); return n;
        }
        static void Setup(Voice v)
        {
            var c = v.cue; var s = v.src; s.dopplerLevel = 0; s.spatialBlend = c.world ? 1 : 0; s.spatialize = c.world; s.minDistance = c.min; s.maxDistance = c.max;
            s.rolloffMode = AudioRolloffMode.Custom; s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Rolloff(c.min / c.max)); if (!c.world) return;
            var p = v.steam; p.directBinaural = true; p.interpolation = HRTFInterpolation.Bilinear; p.distanceAttenuation = true; p.distanceAttenuationInput = DistanceAttenuationInput.CurveDriven; p.airAbsorption = true;
            p.occlusion = c.occlude; p.occlusionType = OcclusionType.Volumetric; p.occlusionRadius = .35f; p.occlusionSamples = 16; p.transmission = c.occlude; p.transmissionType = TransmissionType.FrequencyDependent; p.maxTransmissionSurfaces = 3;
            p.reflections = c.reflect; p.reflectionsType = ReflectionsType.Realtime; p.useDistanceCurveForReflections = false; p.applyHRTFToReflections = false; p.reflectionsMixLevel = .9f;
        }
        static readonly Dictionary<int, AnimationCurve> curves = new();
        static AnimationCurve Rolloff(float near)   // inverse distance, eased to nothing at the edge
        {
            int key = Mathf.RoundToInt(near * 1000); if (curves.TryGetValue(key, out var c)) return c; var k = new Keyframe[14];
            for (int i = 0; i < k.Length; i++) { float x = Mathf.Pow(i / 13f, 2), g = x <= near ? 1 : near / x * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, x))); k[i] = new Keyframe(x, g); }
            c = new AnimationCurve(k); for (int i = 0; i < k.Length; i++) c.SmoothTangents(i, 0); return curves[key] = c;
        }

        public AudioSource Play(string cue, Vector3 at, float volume = 1, float delay = 0, float pitch = 1)
        {
            var c = Game.I.Bank.Find(cue); var clip = c?.Pick(); if (!clip) return null; int n = 0; foreach (var x in voices) if (x.src && x.src.isPlaying && x.cue == c) n++; if (n >= c.limit) return null;
            var v = Make(c); if (v == null) return null; v.src.transform.position = at; v.src.clip = clip; v.src.loop = false; v.src.pitch = (c.pitch + Random.Range(-c.pitchJitter, c.pitchJitter)) * pitch;
            v.vol = c.volume * volume * (1 - Random.Range(0, c.volumeJitter)); v.src.volume = v.vol * Group(c.group) * world; if (v.steam) v.steam.enabled = true; v.started = Time.unscaledTime + delay; if (delay > 0) v.src.PlayDelayed(delay); else v.src.Play(); return v.src;
        }

        public LoopHandle Loop(string cue, Vector3 at, float fade = 1.5f)
        {
            var c = Game.I.Bank.Find(cue); var clip = c?.Pick(); var h = new LoopHandle { cue = c, rate = fade <= 0 ? 1e6f : 1 / fade }; if (!clip) return h;
            var go = new GameObject("Loop " + cue); go.transform.SetParent(root, false); go.transform.position = at; var v = new Voice { src = go.AddComponent<AudioSource>(), cue = c }; v.src.playOnAwake = false; if (c.world) v.steam = go.AddComponent<SteamAudioSource>();
            Setup(v); v.src.clip = clip; v.src.loop = true; v.src.volume = 0; if (clip.loadType != AudioClipLoadType.Streaming) v.src.time = Random.Range(0, clip.length * .9f); v.src.pitch = c.pitch + Random.Range(-c.pitchJitter, c.pitchJitter); v.src.Play(); h.Source = v.src; h.baseVolume = c.volume; loops.Add(h); return h;
        }

        /// Claire, close and unspatialised. Without a recording the subtitle carries the line alone.
        public float Speak(string cue, string subtitle)
        {
            if (string.IsNullOrEmpty(subtitle) && string.IsNullOrEmpty(cue)) return 0; var c = string.IsNullOrEmpty(cue) ? null : Game.I.Bank.Find(cue); var clip = c?.Pick(); float len = clip ? clip.length : Mathf.Clamp(subtitle.Length * .065f, 1.8f, 7);
            if (talking != null) StopCoroutine(talking); if (speech) Retire(speech.gameObject);
            if (clip) { speech = new GameObject("Claire").AddComponent<AudioSource>(); speech.transform.SetParent(root, false); speech.clip = clip; speech.spatialBlend = 0; speech.volume = c.volume * Group(SoundGroup.Voice); speech.Play(); Destroy(speech.gameObject, len + .2f); }
            talking = StartCoroutine(Caption(subtitle, len)); return len;
        }
        IEnumerator Caption(string s, float len) { Game.I.UI.Subtitle(s); yield return new WaitForSeconds(len + .35f); Game.I.UI.Subtitle(null); talking = null; }

        public void FadeWorld(float to, float seconds) { worldGoal = to; worldRate = 1 / Mathf.Max(.01f, seconds); }
        /// The mixer thread may still be inside Steam Audio's spatialiser when a source stops. Its native handles are freed only after several more buffers.
        internal static void Retire(GameObject g) { foreach (var a in g.GetComponentsInChildren<AudioSource>()) a.Stop(); Destroy(g, .3f); }
        /// Before Steam Audio shuts down (quit, or leaving play mode): silence everything and let the mixer run dry. Skipping this crashes in phonon.dll.
        public static void Drain()
        {
            foreach (var a in FindObjectsByType<AudioSource>(FindObjectsInactive.Include)) a.Stop(); System.Threading.Thread.Sleep(200);
        }
        public void StopAll()
        {
            if (talking != null) { StopCoroutine(talking); talking = null; Game.I.UI.Subtitle(null); }
            foreach (var l in loops) l.Source = null; voices.Clear(); loops.Clear(); Retire(root.gameObject); NewRoot();
            for (int i = 0; i < 4; i++) { duckGoal[i] = 1; duckRate[i] = .5f; } muffleGoal = 22000; muffleRate = 1e5f;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; world = Mathf.MoveTowards(world, worldGoal, worldRate * dt); bool paused = Time.timeScale == 0;
            foreach (var v in voices)
            {
                if (!v.src) continue; bool live = v.src.isPlaying || paused || v.started > Time.unscaledTime - .5f; if (v.steam && v.steam.enabled != live) v.steam.enabled = live;   // a finished voice leaves the acoustic simulation
                if (live) v.src.volume = v.vol * Group(v.cue.group) * world;
            }
            for (int i = loops.Count - 1; i >= 0; i--)
            {
                var l = loops[i]; if (!l.Alive) { loops.RemoveAt(i); continue; }
                l.gain = Mathf.MoveTowards(l.gain, l.goal, l.rate * dt); if (l.goal <= 0 && l.gain <= 0) { Retire(l.Source.gameObject); l.Source = null; loops.RemoveAt(i); continue; }
                if (l.Follow) l.Source.transform.position = l.Follow.position; l.Source.volume = l.baseVolume * l.Volume * l.gain * l.gain * Group(l.cue.group) * world;
            }
            for (int i = 0; i < 4; i++) duck[i] = Mathf.MoveTowards(duck[i], duckGoal[i], duckRate[i] * dt);
            var lis = Camera.main ? Camera.main.GetComponent<AudioListener>() : null;
            if (lis && (!muffle || muffle.gameObject != lis.gameObject)) { muffle = lis.GetComponent<AudioLowPassFilter>(); if (!muffle) muffle = lis.gameObject.AddComponent<AudioLowPassFilter>(); muffle.cutoffFrequency = 22000; muffle.lowpassResonanceQ = 1; }
            if (muffle) { muffle.cutoffFrequency = Mathf.MoveTowards(muffle.cutoffFrequency, muffleGoal, muffleRate * dt); muffle.enabled = muffle.cutoffFrequency < 21000; }
            AudioListener.pause = paused;
        }
    }
}
