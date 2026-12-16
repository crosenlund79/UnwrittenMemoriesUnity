using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// A figure coming apart into fine black grit that keeps its momentum. The grains are taken from the figure's own surface,
    /// flow around the listener like air round a post (potential flow round a vertical cylinder), slow, sink and are gone.
    /// Drawn as instanced lit grains, with a puff of dark volumetric haze travelling with the cloud.
    public class GrainBurst : MonoBehaviour
    {
        public Material grain; public int count = 7000; public float radius = .55f, life = 4.2f;
        Vector3[] p, v, u; float[] age, max, size; Matrix4x4[] m; int n; Transform around; Mesh tetra; LocalVolumetricFog haze; float t0, hazeLife = 3.5f; bool running;
        public bool Running => running;

        public void Burst(IEnumerable<Renderer> from, Vector3 velocity, Transform around)
        {
            this.around = around; Mesh(); var pts = new List<Vector3>(); var src = new List<(Vector3[] v, Matrix4x4 m)>();
            foreach (var r in from) { var f = r.GetComponent<MeshFilter>(); if (f && f.sharedMesh && f.sharedMesh.isReadable) src.Add((f.sharedMesh.vertices, r.localToWorldMatrix)); }
            n = count; p = new Vector3[n]; v = new Vector3[n]; u = new Vector3[n]; age = new float[n]; max = new float[n]; size = new float[n]; m = new Matrix4x4[n]; Vector3 c = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                Vector3 x = transform.position + Random.insideUnitSphere * .3f + Vector3.up; if (src.Count > 0) { var s = src[Random.Range(0, src.Count)]; if (s.v.Length > 0) x = s.m.MultiplyPoint3x4(s.v[Random.Range(0, s.v.Length)]); }
                p[i] = x + Random.insideUnitSphere * .012f; c += p[i];
            }
            c /= n;
            for (int i = 0; i < n; i++)
            {
                Vector3 out_ = (p[i] - c); u[i] = velocity * Random.Range(.8f, 1.12f) + out_ * Random.Range(.6f, 2.2f) + Random.insideUnitSphere * .5f; v[i] = u[i];
                age[i] = 0; max[i] = life * Random.Range(.55f, 1.05f); size[i] = Random.value < .9f ? Random.Range(.0015f, .0045f) : Random.Range(.005f, .011f);
            }
            t0 = Time.time; running = true;
            var hg = new GameObject("dust haze"); hg.transform.SetParent(transform, false); hg.transform.position = c; haze = hg.AddComponent<LocalVolumetricFog>(); var q = haze.parameters; q.size = new Vector3(2.4f, 2.4f, 2.4f); q.albedo = new Color(.025f, .022f, .02f); q.meanFreePath = 1.2f; q.falloffMode = LocalVolumetricFogFalloffMode.Exponential; q.positiveFade = q.negativeFade = new Vector3(.45f, .45f, .45f); haze.parameters = q;
        }

        void Update()
        {
            if (!running) return; float dt = Mathf.Min(Time.deltaTime, .033f), T = Time.time - t0; Vector3 o = around ? around.position : transform.position; int live = 0; Vector3 c = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                if (age[i] >= max[i]) continue; age[i] += dt; live++;
                // the stream bends round the body: free stream u, cylinder of radius a at the listener
                Vector3 r = p[i] - o; r.y = 0; float rr = Mathf.Max(r.sqrMagnitude, .0004f), a2 = radius * radius; Vector3 U = new(u[i].x, 0, u[i].z), rh = r / Mathf.Sqrt(rr);
                Vector3 flow = U - a2 / rr * (2 * Vector3.Dot(U, rh) * rh - U); if (rr < a2) flow += rh * (a2 / rr - 1) * 6;
                float near = Mathf.Clamp01(1.6f - Mathf.Sqrt(rr) / radius * .55f); flow.y = u[i].y + (p[i].y - (o.y - .4f)) * .9f * near;   // over and under her, as well as round
                Vector3 swirl = new(Mathf.PerlinNoise(p[i].y * 3 + T, p[i].z * 3) - .5f, Mathf.PerlinNoise(p[i].x * 3, p[i].z * 3 + T) - .5f, Mathf.PerlinNoise(p[i].x * 3 + T, p[i].y * 3) - .5f);
                v[i] = Vector3.Lerp(v[i], flow + swirl * (1.2f + T), 1 - Mathf.Exp(-(3 + near * 5) * dt)); v[i].y -= .35f * dt; p[i] += v[i] * dt;
                u[i] *= Mathf.Exp(-.55f * dt); c += p[i];
                float s = size[i] * Mathf.Clamp01((max[i] - age[i]) / .9f); m[i] = Matrix4x4.TRS(p[i], Quaternion.Euler(i * 37 + T * 400 % 360, i * 91, 0), Vector3.one * s);
            }
            if (live == 0) { running = false; if (haze) Destroy(haze.gameObject); return; }
            if (haze) { haze.transform.position = Vector3.Lerp(haze.transform.position, c / live, dt * 6); var q = haze.parameters; q.meanFreePath = Mathf.Lerp(1.2f, 40, T / hazeLife); q.size = Vector3.one * (2.4f + T * 1.2f); haze.parameters = q; if (T > hazeLife) { Destroy(haze.gameObject); haze = null; } }
            var rp = new RenderParams(grain) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, worldBounds = new Bounds(o, Vector3.one * 30) };
            for (int k = 0; k < n; k += 1023) Graphics.RenderMeshInstanced(rp, tetra, 0, m, Mathf.Min(1023, n - k), k);
        }

        void Mesh()
        {
            if (tetra) return; tetra = new Mesh { name = "grain" }; var a = new[] { new Vector3(1, 1, 1), new(-1, -1, 1), new(-1, 1, -1), new(1, -1, -1) };
            var vs = new List<Vector3>(); var ts = new List<int>(); int[][] f = { new[] { 0, 1, 2 }, new[] { 0, 3, 1 }, new[] { 0, 2, 3 }, new[] { 1, 3, 2 } }; foreach (var x in f) { foreach (var i in x) { ts.Add(vs.Count); vs.Add(a[i] * .5f); } }
            tetra.SetVertices(vs); tetra.SetTriangles(ts, 0); tetra.RecalculateNormals(); tetra.RecalculateBounds();
        }
    }
}
