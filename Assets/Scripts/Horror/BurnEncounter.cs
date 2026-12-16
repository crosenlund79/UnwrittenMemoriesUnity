using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    // =====================================================================================  03  The Burn Ward
    /// Somebody under a burn blanket, struggling; the fire somewhere close. She never sees who. When she gets to the bed there is nobody there.
    public class BurnEncounter : MonoBehaviour
    {
        public Transform bed; public Transform[] body = new Transform[0]; public Light fire; public float flareMin = 18, flareMax = 45; public ClothSheet blanket;
        Vector3[] rest; float intensity, nextFlare, fireBase, nextScream; bool emptied, started; LoopHandle breath, roar; int screams;
        void Start() { rest = new Vector3[body.Length]; for (int i = 0; i < body.Length; i++) rest[i] = body[i].localPosition; fireBase = fire ? fire.intensity : 0; if (fire) fire.intensity = 0; nextFlare = Time.time + 6; }
        void Update()
        {
            if (!Look.Ready || emptied) return; float d = Look.Flat(bed.position);
            if (!started && d < 6.5f) { started = true; breath = Sound.I.Loop("breath_blanket", bed.position + Vector3.up * .7f, 2); roar = Sound.I.Loop("fire_roar_far", bed.position + new Vector3(0, 1.5f, 4.5f), 4); nextScream = Time.time + 1.2f; }
            if (!started) { Squirm(.12f); return; }
            intensity = Mathf.MoveTowards(intensity, Mathf.Lerp(.35f, 1, Mathf.InverseLerp(6, 1.6f, d)), Time.deltaTime * .5f); Squirm(intensity);
            if (breath != null) breath.Volume = .4f + .6f * intensity; if (roar != null) roar.Volume = .3f + .5f * intensity;
            if (Time.time > nextScream && screams < 6) { Sound.I.Play("scream_blanket", bed.position + Vector3.up * .6f, .7f + .3f * intensity); Sound.I.Play("blanket_struggle", bed.position + Vector3.up * .5f); screams++; nextScream = Time.time + (screams < 3 ? new[] { 3.8f, 4f }[screams % 2] : Random.Range(7f, 13f)); }
            if (Time.time > nextFlare && fire) { StartCoroutine(Flare()); nextFlare = Time.time + Random.Range(flareMin, flareMax); }
            if (d < 1.05f) StartCoroutine(Empty());
        }
        void Squirm(float k)
        {
            float t = Time.time; for (int i = 0; i < body.Length; i++)
            {
                float a = (Mathf.PerlinNoise(t * (.6f + k * 1.8f), i * 3.1f) - .5f), b = (Mathf.PerlinNoise(i * 7.3f, t * (.5f + k * 1.6f)) - .5f), jerk = Mathf.Pow(Mathf.PerlinNoise(t * 2.4f, i + 20), 4) * 2;
                body[i].localPosition = rest[i] + new Vector3(a * .16f, Mathf.Max(-.02f, b * .2f + jerk * .15f), a * b * .2f) * k;
            }
        }
        IEnumerator Flare() { Sound.I.Play("fire_flare", fire.transform.position); float dur = Random.Range(1.6f, 3.4f); for (float t = 0; t < dur; t += Time.deltaTime) { float e = Mathf.Sin(t / dur * Mathf.PI); fire.intensity = fireBase * e * (.75f + .25f * Mathf.PerlinNoise(t * 9, 0)); yield return null; } fire.intensity = 0; }
        IEnumerator Empty()
        {
            emptied = true; breath?.Stop(.05f); roar?.Stop(.2f); Sound.I.Duck(SoundGroup.Ambience, 0, .05f); if (fire) fire.intensity = 0;
            var from = new Vector3[body.Length]; for (int i = 0; i < body.Length; i++) from[i] = body[i].localPosition;
            for (float t = 0; t < .5f; t += Time.deltaTime) { for (int i = 0; i < body.Length; i++) body[i].localPosition = Vector3.Lerp(from[i], rest[i] - Vector3.up * .5f, t / .5f); yield return null; }
            foreach (var b in body) b.gameObject.SetActive(false); yield return new WaitForSeconds(3.5f); Sound.I.Duck(SoundGroup.Ambience, 1, 8); Look.Say("vo_claire_burn_after");
        }
    }
}
