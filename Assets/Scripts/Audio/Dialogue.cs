using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Everything anyone says. The family speaks from where it stands, and is understood only where it can be heard; Claire is close, inside her own head.
    /// One family voice at a time. Claire never talks over a line, and the family never notices that it waited for her.
    public class Dialogue : MonoBehaviour
    {
        public static Dialogue I { get; private set; }
        class Line { public string text; } readonly Dictionary<string, Line> lines = new();
        AudioSource claire; float claireUntil, familyUntil, captionUntil, mutterAt; string queued; float queuedUntil; string shown;
        public bool ClaireSpeaking => Time.time < claireUntil; public bool FamilySpeaking => Time.time < familyUntil;
        /// The line the family is saying now, and how well Claire hears it (for checks and for staging).
        public string Now { get; private set; } public Hear Heard { get; private set; } = Hear.Nothing;

        void Awake()
        {
            I = this; var t = Resources.Load<TextAsset>("Dialogue"); if (!t) { Debug.LogWarning("Dialogue.txt is missing"); return; }
            foreach (var raw in t.text.Split('\n')) { var f = raw.TrimEnd('\r').Split('|'); if (raw.StartsWith("#") || f.Length < 3) continue; lines[f[0]] = new Line { text = f[2] }; }
        }
        public string Text(string id) => lines.TryGetValue(id, out var l) ? l.text : "";
        float Length(string id, AudioClip c) => c ? c.length : Mathf.Clamp(Text(id).Length * .065f, 1.6f, 7);

        // ---- the family
        /// Plays a line from a mouth that may move. Yields until it is over.
        public IEnumerator Family(string id, Transform mouth, float volume = 1)
        { if (Journal.I) Journal.I.Heard(id);
            float patience = Time.time + 9; while ((ClaireSpeaking || FamilySpeaking) && Time.time < patience) yield return null;
            var src = Sound.I.Play("vo_" + id, mouth.position, volume); float len = Length(id, src ? src.clip : null), end = Time.time + len; familyUntil = end; Now = id; bool emily = id[0] == 'e';
            AudioLowPassFilter lp = null; if (src) { lp = src.GetComponent<AudioLowPassFilter>(); if (!lp) lp = src.gameObject.AddComponent<AudioLowPassFilter>(); }
            float cut = -1, look = 0; bool clear = false;
            while (Time.time < end)
            {
                if (src) src.transform.position = mouth.position;
                if (Time.time >= look)
                {
                    look = Time.time + .2f; var h = House.I ? House.I.Hears(mouth.position) : Hear.Clear; Heard = h;
                    if (h == Hear.Clear && !clear) { clear = true; Caption(Text(id), end - Time.time + .4f); }
                    else if (h == Hear.Muffled && !clear && Time.time > mutterAt) { mutterAt = Time.time + 14; Caption(emily ? "[A child's voice, somewhere in the house]" : "[A man's voice, through the walls]", 2.6f); }
                }
                float want = Heard == Hear.Clear ? 22000 : 620; cut = cut < 0 ? want : Mathf.Lerp(cut, want, 1 - Mathf.Exp(-5 * Time.deltaTime)); if (lp) { lp.enabled = cut < 18000; lp.cutoffFrequency = cut; lp.lowpassResonanceQ = 1; }
                yield return null;
            }
            Now = null; Heard = Hear.Nothing;
        }

        // ---- Claire
        /// Says it as soon as nobody else is talking, or not at all if the moment has passed.
        public void Claire(string id, float patience = 5) { if (string.IsNullOrEmpty(id)) return; if (FamilySpeaking || ClaireSpeaking) { queued = id; queuedUntil = Time.time + patience; return; } Speak(id); }
        /// Says it and waits for the end.
        public IEnumerator ClaireNow(string id) { while (FamilySpeaking || ClaireSpeaking) yield return null; Speak(id); while (ClaireSpeaking) yield return null; yield return new WaitForSeconds(.25f); }
        void Speak(string id)
        {
            queued = null; if (Journal.I) Journal.I.Heard(id); var c = Game.I.Bank.Find("vo_" + id); var clip = c?.Pick(); float len = Length(id, clip); claireUntil = Time.time + len + .15f;
            if (clip) { var g = new GameObject("Claire"); g.transform.SetParent(transform, false); claire = g.AddComponent<AudioSource>(); claire.spatialBlend = 0; claire.clip = clip; claire.volume = c.volume * Sound.I.Group(SoundGroup.Voice); claire.Play(); Destroy(g, len + .3f); }
            Caption(Text(id), len + .4f);
        }
        public void Caption(string s, float seconds) { shown = s; captionUntil = Time.time + seconds; Game.I.UI.Subtitle(s); }
        public void Clear() { StopAllCoroutines(); claireUntil = familyUntil = 0; queued = null; Now = null; if (claire) Destroy(claire.gameObject); if (shown != null) { shown = null; Game.I.UI.Subtitle(null); } }
        void Update()
        {
            if (shown != null && Time.time > captionUntil) { shown = null; Game.I.UI.Subtitle(null); }
            if (queued != null && !FamilySpeaking && !ClaireSpeaking) { var q = queued; queued = null; if (Time.time < queuedUntil) Speak(q); }
        }
    }
}
