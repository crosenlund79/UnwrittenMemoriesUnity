using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    // =====================================================================================  02  The Carnival
    /// Lights outside the window that brighten as she nears them, then go out. A balloon in the dark. Something behind her, waiting for her to turn.
    public class CarnivalEncounter : MonoBehaviour
    {
        public Light[] lights = new Light[0]; public Renderer[] bulbs = new Renderer[0]; public Transform window, balloon, behind; public Light balloonLight; public Mannequin figure; public float roomBack = -3.2f;
        static readonly Color[] Palette = { new(1, .25f, .2f), new(1, .7f, .25f), new(.35f, .9f, .4f), new(.3f, .55f, 1), new(.85f, .35f, .95f) };
        float[] baseLumen; LoopHandle buzz, music; int stage; float near, cutAt; MaterialPropertyBlock mpb;
        IEnumerator Start()
        {
            yield return new WaitUntil(() => Look.Ready); baseLumen = new float[lights.Length]; for (int i = 0; i < lights.Length; i++) baseLumen[i] = lights[i].intensity; balloon.gameObject.SetActive(false); if (balloonLight) balloonLight.enabled = false; figure.gameObject.SetActive(false); mpb = new();
            buzz = Sound.I.Loop("carnival_buzz", window.position + window.forward * 4, 2); music = Sound.I.Loop("carnival_music", window.position + window.forward * 26, 3);
        }
        void Update()
        {
            if (!Look.Ready || baseLumen == null) return; float d = Look.Flat(window.position);
            if (stage == 0)
            {
                float k = Mathf.Lerp(.14f, 1, Mathf.InverseLerp(7, 1.45f, d)); for (int i = 0; i < lights.Length; i++) { float ph = Time.time * .45f + i * 1.7f; int a = (int)ph % Palette.Length; var c = Color.Lerp(Palette[a], Palette[(a + 1) % Palette.Length], Mathf.SmoothStep(0, 1, ph % 1)); lights[i].color = c; lights[i].intensity = baseLumen[i] * k * (.85f + .15f * Mathf.PerlinNoise(Time.time * 3, i)); }
                for (int i = 0; i < bulbs.Length; i++) { mpb.SetColor("_EmissiveColor", Palette[(i + (int)(Time.time * 2.2f)) % Palette.Length] * 6 * k); bulbs[i].SetPropertyBlock(mpb); }
                if (buzz != null) buzz.Volume = .3f + .7f * k; if (music != null) music.Volume = .2f + .5f * k;
                if (d < 1.6f) near += Time.deltaTime; if (near > 1.4f) { stage = 1; StartCoroutine(Cut()); }
            }
            else if (stage == 2)
            {
                // it waits behind her; it rises only when she turns and it enters the edge of sight
                var cam = Look.Cam; var p = PlayerController.I.transform.position; var at = new Vector3(p.x, figure.transform.position.y, Mathf.Max(roomBack, p.z - 1.15f)); if (Time.time - cutAt < 3) { figure.transform.position = at; }
                if (Time.time - cutAt > 3.5f && Look.Angle(figure.transform.position + Vector3.up * 1.4f) < 80) { stage = 3; StartCoroutine(Rise()); }
            }
        }
        IEnumerator Cut()
        {
            Sound.I.Play("carnival_cut", window.position + window.forward * 3); foreach (var l in lights) l.enabled = false; foreach (var b in bulbs) { mpb.SetColor("_EmissiveColor", Color.black); b.SetPropertyBlock(mpb); }
            buzz?.Stop(0); music?.Stop(.05f); Sound.I.Duck(SoundGroup.Ambience, .15f, .1f); yield return new WaitForSeconds(2.2f);
            balloon.gameObject.SetActive(true); if (balloonLight) { balloonLight.enabled = true; float b = balloonLight.intensity; for (float t = 0; t < 3; t += Time.deltaTime) { balloonLight.intensity = b * t / 3; yield return null; } }
            Sound.I.Play("carnival_far_laugh", window.position + window.forward * 22 + Vector3.right * 6, .8f); yield return new WaitForSeconds(5);
            if (balloonLight) for (float t = 0; t < 4; t += Time.deltaTime) { balloonLight.intensity *= 1 - Time.deltaTime; yield return null; } balloon.gameObject.SetActive(false); Sound.I.Duck(SoundGroup.Ambience, .6f, 4);
            var p = PlayerController.I.transform.position; figure.transform.position = new Vector3(p.x, -1.75f, Mathf.Max(roomBack, p.z - 1.15f)); figure.transform.rotation = Quaternion.LookRotation(Vector3.forward); figure.gameObject.SetActive(true); figure.Snap(MPose.Display(5)); cutAt = Time.time; stage = 2;
        }
        IEnumerator Rise()
        {
            var cam = Look.Cam; var f = figure.transform; Vector3 a = f.position, b = new(a.x, 0, a.z); Sound.I.Play("clown_horn", b + Vector3.up * 1.5f); Sound.I.Play("mannequin_shoot", b, 1); Perception.I.Pulse(Sense.Shake, .9f, .02f, .1f, .5f); Perception.I.Pulse(Sense.Aberration, .8f, .02f, .2f, 1.2f);
            var lunge = MPose.Display(1); lunge.Set(Mannequin.J.Head, 8, 0, 18); figure.Blend(lunge, .16f);
            for (float t = 0; t < .16f; t += Time.deltaTime) { f.position = Vector3.Lerp(a, b, 1 - (1 - t / .16f) * (1 - t / .16f)); yield return null; } f.position = b; Sound.I.Play("clown_laugh", b + Vector3.up * 1.6f, 1, .25f);
            // and leans in, slowly, to her face
            Vector3 face = cam.position; f.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(face - b, Vector3.up)); var end = face - (face - (b + Vector3.up * 1.6f)).normalized * .14f - Vector3.up * 1.6f; end.y = 0;
            for (float t = 0; t < 2.2f; t += Time.deltaTime) { f.position = Vector3.Lerp(b, Vector3.Lerp(b, end, .85f), Mathf.SmoothStep(0, 1, t / 2.2f)); yield return null; }
            yield return new WaitForSeconds(2.5f); Sound.I.Duck(SoundGroup.Ambience, 1, 6); Look.Say("vo_claire_carnival_after");
        }
    }
}
