using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Four seven-segment digits and a colon on the microwave. It is the only clock in the house that Claire can disturb.
    public class DigitalClock : MonoBehaviour
    {
        [Tooltip("28 segments, digit by digit: a b c d e f g.")] public Renderer[] segments; public Renderer colon; public Light spill;
        public enum Mode { Time, Broken, Midnight, Setting } public Mode State { get; private set; } int shown = -1, setting; float next; float full;
        static readonly int[] Font = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };
        void Awake() { if (spill) full = spill.intensity; }
        public Vector3 Place => transform.position;
        public void Show(Mode m) { State = m; shown = -1; }
        void Write(int hhmm, bool dots) { int[] d = { hhmm / 1000, hhmm / 100 % 10, hhmm / 10 % 10, hhmm % 10 }; for (int i = 0; i < 4; i++) for (int k = 0; k < 7; k++) segments[i * 7 + k].enabled = (Font[d[i]] >> k & 1) == 1; colon.enabled = dots; }
        void Blank() { foreach (var s in segments) s.enabled = false; colon.enabled = false; }
        static int Now { get { int m = (int)HouseTime.I.OfDay; return m / 60 * 100 + m % 60; } }
        void Update()
        {
            if (!HouseTime.I) return; float glow = 1;
            switch (State)
            {
                case Mode.Time: Write(Now, true); break;
                case Mode.Midnight: bool on = Time.time % 1.2f < .7f; if (on) Write(0, true); else Blank(); glow = on ? 1 : .05f; break;
                case Mode.Setting: Write(setting, true); break;
                case Mode.Broken: if (Time.time >= next) { next = Time.time + Random.Range(.03f, .16f); foreach (var s in segments) s.enabled = Random.value < .55f; colon.enabled = Random.value < .5f; shown = Random.Range(2, 14); } glow = shown * .1f; break;
            }
            if (spill) spill.intensity = full * glow;
        }
        /// Someone stands here and presses the button until the hour is right.
        public IEnumerator Reset()
        {
            State = Mode.Setting; int target = Now, h = target / 100, m = target % 100; setting = 0;
            for (int i = 1; i <= h; i++) { setting = i * 100; Sound.I.Play("beep", Place, .7f); yield return new WaitForSeconds(i < 4 ? .34f : .19f); }
            yield return new WaitForSeconds(.5f); for (int i = 0; i <= m; i += m > 12 ? 10 : 1) { setting = h * 100 + Mathf.Min(i, m); Sound.I.Play("beep", Place, .55f); yield return new WaitForSeconds(.22f); }
            setting = h * 100 + m; yield return new WaitForSeconds(.4f); Sound.I.Play("beep", Place, 1); State = Mode.Time;
        }
    }
}
