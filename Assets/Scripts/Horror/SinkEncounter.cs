using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    // =====================================================================================  01  The Sink
    /// She looks into the mirror; the room tilts; something climbs out of the drain. Everything at the edges smears, the basin stays sharp.
    public class SinkEncounter : MonoBehaviour
    {
        public Transform mirror, drain, lookFrom; public SpiderSwarm swarm; public Lamp lamp; bool done; float gaze;
        void Update()
        {
            if (done || !Look.Ready || Game.I.UI.Paused) return; var cam = Look.Cam; bool near = Look.Flat(drain.position) < 1.5f;
            if (near && (Look.Angle(mirror.position) < 22 || Look.Angle(drain.position) < 25)) gaze += Time.deltaTime; else gaze = Mathf.Max(0, gaze - Time.deltaTime * .5f);
            if (gaze > 1.1f) { done = true; StartCoroutine(Run()); }
        }
        IEnumerator Run()
        {
            var pc = PlayerController.I; Sound.I.Play("drain_gurgle", drain.position); if (lamp) lamp.character = Lamp.Character.Failing; yield return new WaitForSeconds(1.4f);
            pc.Frozen = true; var woozy = Sound.I.Loop("woozy", pc.cam.transform.position, 2.5f); woozy.Follow = pc.cam.transform; Sound.I.Duck(SoundGroup.Ambience, .35f, 3);
            var per = Perception.I; per.Set(Sense.Distort, .55f, 3); per.Set(Sense.Aberration, .7f, 3); per.Set(Sense.Sway, 1, 3); per.Set(Sense.Tunnel, .55f, 3); per.Set(Sense.Desaturate, .35f, 4);
            per.focusDistance = Vector3.Distance(pc.cam.transform.position, drain.position); per.Set(Sense.Focus, 1, 2.5f); per.Set(Sense.Blur, 1, 2.5f);
            for (float t = 0; t < 2.2f; t += Time.deltaTime) { pc.Steer(drain.position, 2.2f * Time.deltaTime); per.focusDistance = Vector3.Distance(pc.cam.transform.position, drain.position); yield return null; }
            Sound.I.Play("drain_scratch", drain.position); yield return new WaitForSeconds(1.1f); Sound.I.Play("drain_gurgle", drain.position, .7f); yield return new WaitForSeconds(.8f);
            swarm.Release(); pc.LookGain = .35f; float stop = Time.time + swarm.count * .1f + 8.5f;
            while (Time.time < stop) { per.focusDistance = Mathf.Lerp(per.focusDistance, Vector3.Distance(pc.cam.transform.position, drain.position), Time.deltaTime * 2); yield return null; }
            // perception comes back; when it has, they are gone
            per.Set(Sense.Distort, 0, 4); per.Set(Sense.Aberration, 0, 4); per.Set(Sense.Sway, 0, 4); per.Set(Sense.Desaturate, 0, 5); per.Set(Sense.Blur, 0, 4); per.Set(Sense.Focus, 0, 4); woozy.Stop(4);
            yield return new WaitForSeconds(2.6f); per.Pulse(Sense.Dark, 1, .18f, .12f, .5f); yield return new WaitForSeconds(.24f); swarm.Vanish(); if (lamp) lamp.character = Lamp.Character.Tired;
            yield return new WaitForSeconds(1.2f); per.Set(Sense.Tunnel, 0, 3); pc.LookGain = 1; pc.Frozen = false; Sound.I.Duck(SoundGroup.Ambience, 1, 4); yield return new WaitForSeconds(2); Look.Say("vo_claire_sink_after");
        }
    }
}
