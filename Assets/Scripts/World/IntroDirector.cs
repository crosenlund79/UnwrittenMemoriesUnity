using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Across the lake, to the mirror, out of the wrong door. Hold to skip leaves exactly the same game state as watching it.
    public class IntroDirector : MonoBehaviour
    {
        public Camera cam; public CinemachineCamera flight, mirror, leave; public CinemachineSplineDolly flightDolly, leaveDolly; public Transform flightLook; public Vector3[] flightLookPath;
        public Transform mirrorPush, reflection; public Transform bathDoor; public GameObject beyond, bathTapStream; public Transform tap; public float flightSeconds = 25; float held; bool done; LoopHandle water, music; Vector3 reflHome;
        public string line = "Claire.... you have been stressed far too long ... you look like a zombie."; public float Progress { get; private set; }

        public void Begin() { gameObject.SetActive(true); done = false; Game.I.UI.ShowCinema(); if (beyond) beyond.SetActive(true); StartCoroutine(Run()); }
        static float Ease(float t) => t * t * (3 - 2 * t);
        void Cut(CinemachineCamera c) { foreach (var v in new[] { flight, mirror, leave }) v.Priority = v == c ? 20 : 0; }
        Vector3 LookAt(float t) { float f = t * (flightLookPath.Length - 1); int i = Mathf.Min((int)f, flightLookPath.Length - 2); return Vector3.Lerp(flightLookPath[i], flightLookPath[i + 1], Ease(f - i)); }

        IEnumerator Run()
        {
            Cut(flight); flightDolly.CameraPosition = 0; music = Sound.I.Loop("music_intro", cam.transform.position, 6);
            for (float t = 0; t < 1; t += Time.deltaTime / flightSeconds) { float e = t < .12f ? t * t / .24f : t > .86f ? 1 - (1 - t) * (1 - t) / .28f * .92f : Mathf.Lerp(.06f, .9356f, (t - .12f) / .74f); flightDolly.CameraPosition = Mathf.Clamp01(e); flightLook.position = LookAt(Mathf.Clamp01(e)); Progress = t * .5f; yield return null; }
            yield return Game.I.UI.Fade(1, 1.3f); Cut(mirror); music?.Stop(7);
            if (bathTapStream) bathTapStream.SetActive(true); water = Sound.I.Loop("tap_run", tap.position, .8f); Sound.I.Play("breath_tired", mirrorPush.position); if (reflection) reflHome = reflection.position;
            yield return new WaitForSeconds(.9f); StartCoroutine(Game.I.UI.Fade(0, 2.2f)); StartCoroutine(Push(13)); yield return new WaitForSeconds(3.2f);
            Sound.I.Play("tap_squeak", tap.position); water.Stop(.35f); if (bathTapStream) bathTapStream.SetActive(false); yield return new WaitForSeconds(1.5f);
            float len = Sound.I.Speak("vo_claire_opening_bathroom", line); Progress = .7f; yield return new WaitForSeconds(len + 1.5f);
            Cut(leave); leaveDolly.CameraPosition = 0; Sound.I.Play("door_open", bathDoor.position + Vector3.up); Sound.I.Play("door_creak", bathDoor.position + Vector3.up, .7f); float step = .55f;
            for (float t = 0; t < 1; t += Time.deltaTime / 5.6f)
            {
                bathDoor.localRotation = Quaternion.Euler(0, 104 * Ease(Mathf.Clamp01(t * 1.9f)), 0); float p = Ease(Mathf.Clamp01((t - .22f) / .78f)); leaveDolly.CameraPosition = p; Progress = .8f + t * .2f;
                if (t > .34f && (step -= Time.deltaTime) <= 0) { step = .72f; Sound.I.Play(p < .55f ? "step_tile" : "step_grit", cam.transform.position + Vector3.down * 1.55f, .8f); } yield return null;
            }
            Finish();
        }
        IEnumerator Push(float s) { Vector3 a = mirrorPush.localPosition, b = a + mirrorPush.localRotation * new Vector3(0, -.01f, .16f); for (float t = 0; t < 1 && !done; t += Time.deltaTime / s) { mirrorPush.localPosition = Vector3.Lerp(a, b, Ease(t)); if (reflection) reflection.position = reflHome + new Vector3(Mathf.Sin(Time.time * .7f) * .006f, Mathf.Sin(Time.time * 1.35f) * .005f, 0); yield return null; } }

        void Finish()
        {
            if (done) return; done = true; StopAllCoroutines(); Game.I.UI.Skip(0, false); water?.Stop(.2f); music?.Stop(1); Game.I.UI.Subtitle(null); Game.I.State.introSeen = true; Game.I.State.Save(); Game.I.Go(EnvironmentId.Hall, PlayMode.Story, "bathroom");
        }
        void Update()
        {
            if (done) return; var k = Keyboard.current; var g = Gamepad.current; bool hold = k != null && (k.spaceKey.isPressed || k.escapeKey.isPressed) || g != null && g.buttonSouth.isPressed; bool hint = hold || k != null && k.anyKey.isPressed;
            held = hold ? held + Time.unscaledDeltaTime : Mathf.Max(0, held - Time.unscaledDeltaTime * 2); Game.I.UI.Skip(Mathf.Clamp01(held / 1.1f), hint || held > 0); if (held >= 1.1f) Finish();
        }
    }
}
