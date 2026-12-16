using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  10  The Forest
    /// A day in the woods that ends far too soon. The birds stop. Something keeps pace off the path. Landmarks are where they should not be.
    public class ForestDay : MonoBehaviour
    {
        public Light sun; public float dayLux = 22000, duskLux = 2, dayKelvin = 5600, duskKelvin = 9000, length = 210, startAfter = 25; public Vector3 dayEuler = new(48, 140, 0), duskEuler = new(-3, 230, 0);
        public UnityEngine.Rendering.Volume dusk; public Transform[] snapSpots = new Transform[0]; public Transform[] landmarks = new Transform[0]; public Transform[] landmarkMoves = new Transform[0];
        float t0; LoopHandle birds, wind, still; bool silent; float nextSnap; int moved; float[] watchedAt;
        IEnumerator Start() { yield return new WaitUntil(() => Look.Ready); t0 = Time.time; birds = Sound.I.Loop("forest_birds", Look.Cam ? Look.Cam.position : transform.position, 2); if (birds != null && Look.Cam) birds.Follow = Look.Cam; wind = Sound.I.Loop("forest_wind", transform.position, 2); if (wind != null && Look.Cam) wind.Follow = Look.Cam; nextSnap = Time.time + 999; watchedAt = new float[landmarks.Length]; }
        void Update()
        {
            if (!Look.Ready || watchedAt == null) return; float k = Mathf.Clamp01((Time.time - t0 - startAfter) / length), e = k * k * (3 - 2 * k);
            sun.intensity = Mathf.Exp(Mathf.Lerp(Mathf.Log(dayLux), Mathf.Log(duskLux), e)); sun.colorTemperature = Mathf.Lerp(dayKelvin, duskKelvin, e); sun.transform.rotation = Quaternion.Slerp(Quaternion.Euler(dayEuler), Quaternion.Euler(duskEuler), e); if (dusk) dusk.weight = e;
            if (birds != null) birds.Volume = Mathf.Clamp01(1 - k * 2.2f); if (k > .45f && !silent) { silent = true; birds?.Stop(.6f); Sound.I.Duck(SoundGroup.Ambience, .25f, 1.5f); still = Sound.I.Loop("forest_still", transform.position, 6); if (still != null) still.Follow = Look.Cam; nextSnap = Time.time + 6; }
            if (silent && Time.time > nextSnap) { nextSnap = Time.time + Random.Range(14, 30); Snap(); }
            // a landmark that has been seen is moved ahead once she has lost sight of it and is far away
            for (int i = 0; i < landmarks.Length && i < landmarkMoves.Length; i++)
            {
                var l = landmarks[i]; if (!l || !landmarkMoves[i]) continue; bool seen = Look.Angle(l.position + Vector3.up) < 35 && Look.Flat(l.position) < 25 && Look.Clear(l.position + Vector3.up, l); if (seen) watchedAt[i] = Time.time;
                if (watchedAt[i] > 0 && Time.time - watchedAt[i] > 8 && k > .15f && Look.Angle(landmarkMoves[i].position) > 70 && Look.Flat(l.position) > 20 && Look.Flat(landmarkMoves[i].position) > 18) { l.SetPositionAndRotation(landmarkMoves[i].position, landmarkMoves[i].rotation); landmarkMoves[i] = null; moved++; if (moved == 1) Look.Say("vo_claire_been_here", 4); }
            }
        }
        void Snap()
        {
            var c = Look.Cam; var back = Vector3.ProjectOnPlane(-c.forward, Vector3.up).normalized; var at = c.position + back * Random.Range(6, 11) + Vector3.Cross(Vector3.up, back) * Random.Range(-3, 3f); at.y = c.position.y - 1.4f;
            if (Physics.Raycast(at + Vector3.up * 20, Vector3.down, out var h, 40, ~(1 << 2))) at = h.point + Vector3.up * .2f; Sound.I.Play("branch_snap", at);
        }
    }
}
