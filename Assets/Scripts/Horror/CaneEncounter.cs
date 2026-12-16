using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    // =====================================================================================  04  The Walking Cane
    /// A cane by a bench. Taking it sets everyone running: screams, feet, the doors. When she gets near, there are only mannequins on the floor.
    public class CaneEncounter : Interactable
    {
        public Mannequin[] runners = new Mannequin[0]; public Transform[] starts = new Transform[0], doors = new Transform[0]; public float[] speeds = { 4.6f, 4.3f, 3.8f }; public string[] screams = { "shout_man", "scream_woman", "scream_child" }; public string[] feet = { "run_adult", "run_adult", "run_child" };
        public Transform doorLeaf; bool used, fallen; int arrived; readonly MPose[] poses = { new(), new(), new() }; int at;
        public override bool Available => !used;
        void Start() { foreach (var r in runners) r.gameObject.SetActive(false); }
        public override void Use() { used = true; Sound.I.Play("cane_take", transform.position); foreach (var x in GetComponentsInChildren<Renderer>()) x.enabled = false; StartCoroutine(Run()); }
        IEnumerator Run()
        {
            Perception.I.Pulse(Sense.Dark, 1, .04f, .08f, .25f); yield return new WaitForSeconds(.05f); Sound.I.Duck(SoundGroup.Ambience, .4f, .3f);
            for (int i = 0; i < runners.Length; i++) { runners[i].transform.SetPositionAndRotation(starts[i].position, starts[i].rotation); runners[i].gameObject.SetActive(true); StartCoroutine(Runner(i)); }
            Perception.I.Pulse(Sense.Aberration, .5f, .05f, .5f, 2);
            yield return new WaitUntil(() => fallen);
        }
        IEnumerator Runner(int i)
        {
            var m = runners[i]; var p = poses[i]; float ph = Random.value * 6, sp = speeds[i % speeds.Length], stride = i == 2 ? 1.25f : 1.75f, nextScream = Time.time + i * .35f, lastStep = 0; var target = doors[i % doors.Length];
            while (!fallen)
            {
                Vector3 d = target.position - m.transform.position; d.y = 0; if (d.magnitude < .12f) { arrived++; break; } var step = d.normalized * Mathf.Min(d.magnitude, sp * Time.deltaTime);
                m.transform.position += step; m.transform.rotation = Quaternion.Slerp(m.transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 8); ph += sp / stride * Mathf.PI * Time.deltaTime; MPose.Run(p, ph, 1.3f, Time.time * 1.5f + i * 9); m.Drive(p);
                if (Mathf.Sin(ph) * Mathf.Sin(ph - sp / stride * Mathf.PI * Time.deltaTime) <= 0 && Time.time - lastStep > .12f) { lastStep = Time.time; Sound.I.Play(feet[i], m.transform.position, .9f); }
                if (Time.time > nextScream) { Sound.I.Play(screams[i], m.transform.position + Vector3.up * 1.5f); nextScream = Time.time + Random.Range(1.6f, 2.6f); }
                yield return null;
            }
            // at the doors: beating, hauling, reaching, and screaming at them
            float t0 = Time.time, a = Random.value, b = Random.value + .4f; m.transform.rotation = target.rotation;
            while (!fallen)
            {
                float t = Time.time - t0; if (i == 0) { float pa = a + t * 2.1f, pb = b + t * 2.4f; MPose.Pound(p, pa % 1, pb % 1, t); if ((int)pa != (int)(pa - 2.1f * Time.deltaTime) || (int)pb != (int)(pb - 2.4f * Time.deltaTime)) { Sound.I.Play("door_pound", target.position + Vector3.up * 1.3f); Shake(); } }
                else if (i == 1) { float pc = t * .8f; MPose.Pull(p, pc % 1, t); if ((int)pc != (int)(pc - .8f * Time.deltaTime)) { Sound.I.Play("door_yank", target.position + Vector3.up); Shake(); } }
                else MPose.Reach(p, t * 1.3f % 1, t);
                m.Drive(p); if (Time.time > nextScream) { Sound.I.Play(screams[i], m.transform.position + Vector3.up * 1.4f, .9f); nextScream = Time.time + Random.Range(1.9f, 3.2f); }
                if (Near(m)) { Fall(); yield break; } yield return null;
            }
        }
        bool Near(Mannequin m) => arrived > 0 && Look.Flat(m.transform.position) < 2.0f;
        void Shake() { if (doorLeaf) StartCoroutine(Rattle()); }
        IEnumerator Rattle() { var q = doorLeaf.localRotation; for (float t = 0; t < .2f; t += Time.deltaTime) { doorLeaf.localRotation = q * Quaternion.Euler(0, Random.Range(-.8f, .8f), 0); yield return null; } doorLeaf.localRotation = q; }
        void Fall()
        {
            if (fallen) return; fallen = true; StopAllCoroutines(); Sound.I.Duck(SoundGroup.Effects, 1, 0); Sound.I.Duck(SoundGroup.Ambience, 0, .05f);
            foreach (var m in runners) { if (!m.gameObject.activeSelf) continue; m.Collapse(m.transform.forward * .6f + Random.insideUnitSphere * .5f, .6f); Sound.I.Play("mannequin_collapse", m.transform.position + Vector3.up * .8f); }
            StartCoroutine(After());
        }
        IEnumerator After() { yield return new WaitForSeconds(4); Sound.I.Duck(SoundGroup.Ambience, 1, 8); Look.Say("vo_claire_cane_after"); }
    }
}
