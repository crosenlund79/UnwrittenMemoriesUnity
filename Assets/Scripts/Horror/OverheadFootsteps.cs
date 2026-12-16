using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Someone walking about upstairs; then faster, heavier, deeper, until it is pounding straight overhead; then nothing at all.
    /// The steps travel along points above the ceiling, so Steam Audio passes them through the ceiling's material.
    public class OverheadFootsteps : MonoBehaviour
    {
        public Transform[] path = new Transform[0]; public Transform above; [Tooltip("Lamps that swing and dip on the heavy blows.")] public Transform[] swing = new Transform[0]; public Material grit;
        public string light = "step_above", heavy = "step_above_heavy", strain = "ceiling_strain", sift = "dust_trickle";
        public bool Running { get; private set; } readonly List<(Vector3 p, Vector3 v, float age)> dust = new(); Mesh speck; Matrix4x4[] m = new Matrix4x4[400];

        public void Play() { if (!Running) StartCoroutine(Run()); }
        Vector3 Along(float k) { if (path.Length == 0) return transform.position; float f = Mathf.Clamp01(k) * (path.Length - 1); int i = Mathf.Min((int)f, path.Length - 2); return path.Length == 1 ? path[0].position : Vector3.Lerp(path[i].position, path[i + 1].position, f - i); }
        IEnumerator Run()
        {
            Running = true;
            // ordinary: someone crossing the room upstairs
            for (int i = 0; i < 9; i++) { Sound.I.Play(light, Along(i / 18f), .75f, 0, Random.Range(.97f, 1.03f)); yield return new WaitForSeconds(Random.Range(.58f, .7f)); }
            yield return new WaitForSeconds(1.8f); Sound.I.Play(strain, Along(.5f), .6f); yield return new WaitForSeconds(2.4f);
            // faster and heavier, walking back the way it came and coming round to stand above her
            int n = 22; for (int i = 0; i < n; i++)
            {
                float k = i / (n - 1f), gap = Mathf.Lerp(.55f, .15f, k * k); Vector3 at = Vector3.Lerp(Along(1 - k), above ? above.position : Along(.5f), k * k);
                Sound.I.Play(light, at, Mathf.Lerp(.8f, .5f, k), 0, Mathf.Lerp(1, .78f, k)); if (k > .2f) Sound.I.Play(heavy, at, Mathf.Lerp(.25f, 1, k), 0, Mathf.Lerp(1.05f, .82f, k));
                if (k > .45f) { Blow(at, k); }
                yield return new WaitForSeconds(gap);
            }
            // pounding straight overhead
            Vector3 top = above ? above.position : Along(.5f);
            for (int i = 0; i < 11; i++) { Sound.I.Play(heavy, top + Random.insideUnitSphere * .25f, 1, 0, Random.Range(.74f, .82f)); Sound.I.Play(heavy, top, .7f, .02f, .6f); Blow(top, 1); yield return new WaitForSeconds(Random.Range(.11f, .14f)); }
            // and then the air itself goes
            Sound.I.Duck(SoundGroup.Ambience, 0, 0); Sound.I.Duck(SoundGroup.Effects, .15f, .05f); yield return new WaitForSeconds(3.2f);
            Sound.I.Duck(SoundGroup.Effects, 1, 1.5f); yield return new WaitForSeconds(2.5f); Sound.I.Duck(SoundGroup.Ambience, 1, 6); Running = false;
        }
        void Blow(Vector3 at, float k)
        {
            if (Perception.I) Perception.I.Pulse(Sense.Shake, .25f + .5f * k, .02f, .05f, .25f);
            foreach (var s in swing) if (s) StartCoroutine(Swing(s, k));
            Vector3 below = new(at.x, Mathf.Min(at.y, transform.position.y), at.z); if (Random.value < .35f + .5f * k) { Sound.I.Play(sift, below, .4f * k); for (int i = 0; i < 25 * k; i++) dust.Add((below + new Vector3(Random.Range(-.6f, .6f), -.03f, Random.Range(-.6f, .6f)), Vector3.down * Random.Range(0, .3f), 0)); }
        }
        IEnumerator Swing(Transform s, float k) { var q = s.localRotation; float a = Random.Range(2f, 5f) * k, ph = Random.value * 6; for (float t = 0; t < 2.5f; t += Time.deltaTime) { s.localRotation = q * Quaternion.Euler(Mathf.Sin(t * 5 + ph) * a * (1 - t / 2.5f), 0, Mathf.Cos(t * 4.3f + ph) * a * (1 - t / 2.5f)); yield return null; } s.localRotation = q; }
        void Update()
        {
            if (dust.Count == 0 || !grit) return; if (!speck) { speck = new Mesh(); speck.SetVertices(new[] { new Vector3(-.5f, 0, -.3f), new Vector3(.5f, 0, -.3f), new Vector3(0, 0, .6f), new Vector3(0, .5f, 0) }); speck.SetTriangles(new[] { 0, 2, 1, 0, 1, 3, 1, 2, 3, 2, 0, 3 }, 0); speck.RecalculateNormals(); }
            float dt = Time.deltaTime; int c = 0; for (int i = dust.Count - 1; i >= 0; i--) { var d = dust[i]; d.v += Vector3.down * 9.81f * dt * .3f; d.p += d.v * dt + new Vector3(Mathf.Sin(d.age * 9 + i) * .05f, 0, 0) * dt; d.age += dt; if (d.age > 2.5f || d.p.y < 0) { dust.RemoveAt(i); continue; } dust[i] = d; if (c < m.Length) m[c++] = Matrix4x4.TRS(d.p, Quaternion.Euler(i * 40, i * 77, 0), Vector3.one * .004f); }
            if (c > 0) Graphics.RenderMeshInstanced(new RenderParams(grit) { shadowCastingMode = ShadowCastingMode.Off, worldBounds = new Bounds(transform.position, Vector3.one * 40) }, speck, 0, m, c);
        }
    }
}
