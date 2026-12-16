using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Spiders that come up out of a drain. Each has eight two-segment legs solved by IK, an alternating tetrapod gait,
    /// and keeps to whatever surface is under it (the basin, its rim, the wall), with real spider timing: dash, freeze, dash.
    public class SpiderSwarm : MonoBehaviour
    {
        public Transform drain; public Material chitin; public int count = 26; public Vector2 size = new(1.15f, 1.9f), interval = new(.04f, .16f);
        public float wander = 1.1f; [Tooltip("Spiders that get this far from the drain stop and wait.")] public float range = .75f;
        public string massCue = "spiders_mass", skitterCue = "spider_skitter";
        readonly List<Spider> all = new(); LoopHandle mass; int mask; public int Alive => all.Count; public bool Done { get; private set; }

        static Mesh ellipsoid, segment;
        void Awake() { mask = ~((1 << 2) | (1 << 31)); Meshes(); }

        public void Release() { StartCoroutine(Run()); }
        IEnumerator Run()
        {
            Sound.I.Play("spiders_rise", drain.position - drain.up * .1f); yield return new WaitForSeconds(1.2f); mass = Sound.I.Loop(massCue, drain.position, .4f);
            for (int i = 0; i < count; i++) { all.Add(new Spider(this, Random.Range(size.x, size.y))); yield return new WaitForSeconds(Random.Range(interval.x, interval.y)); }
        }
        /// Gone, all of them, in one frame. Do it while she cannot see.
        public void Vanish() { StopAllCoroutines(); foreach (var s in all) s.Destroy(); all.Clear(); mass?.Stop(1.2f); mass = null; Done = true; }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); Vector3 c = Vector3.zero; int moving = 0;
            for (int i = all.Count - 1; i >= 0; i--) { var s = all[i]; s.Tick(dt); c += s.p; if (s.speed > .05f) moving++; }
            if (mass != null && all.Count > 0) { mass.MoveTo(c / all.Count); mass.Volume = Mathf.Lerp(mass.Volume, Mathf.Clamp01(.25f + moving / 10f), dt * 3); }
        }

        // ---------------------------------------------------------------- one spider
        class Spider
        {
            readonly SpiderSwarm w; readonly Transform body, abdomen; readonly Transform[] femur = new Transform[8], tibia = new Transform[8]; readonly GameObject root;
            readonly Vector3[] hip = new Vector3[8], rest = new Vector3[8], foot = new Vector3[8], from = new Vector3[8], to = new Vector3[8]; readonly float[] swing = new float[8];
            public Vector3 p, n, f; public float speed; readonly float s, L1, L2, stride; float want, timer, turn, emerge = .45f, seed; bool pausing = true, airborne; Vector3 vel;
            static readonly float[] Angle = { 32, 72, 108, 146 };

            public Spider(SpiderSwarm sw, float scale)
            {
                w = sw; s = scale * .01f; L1 = 1.55f * s; L2 = 2.05f * s; stride = 1.7f * s; seed = Random.value * 100;
                root = new GameObject("spider"); root.transform.SetParent(w.transform, false);
                body = new GameObject("body").transform; body.SetParent(root.transform, false); Part("cephalothorax", ellipsoid, body, new Vector3(.44f, .34f, .56f) * s, Vector3.zero); abdomen = Part("abdomen", ellipsoid, body, new Vector3(.6f, .5f, .82f) * s, new Vector3(0, .12f, -.95f) * s);
                Part("chelicerae", ellipsoid, body, new Vector3(.22f, .2f, .18f) * s, new Vector3(0, -.08f, .5f) * s);
                for (int i = 0; i < 8; i++)
                {
                    int side = i < 4 ? -1 : 1, k = i % 4; float a = Angle[k] * Mathf.Deg2Rad; hip[i] = new Vector3(side * .3f, .02f, .32f - k * .2f) * s; rest[i] = hip[i] + new Vector3(side * Mathf.Sin(a), -.9f, Mathf.Cos(a)) * (2.55f * s) * (k == 0 ? 1.12f : k == 3 ? 1.05f : 1);
                    femur[i] = Seg(root.transform, .13f * s); tibia[i] = Seg(root.transform, .1f * s);
                }
                p = w.drain.position - w.drain.up * .03f; n = w.drain.up; f = Vector3.ProjectOnPlane(Random.onUnitSphere, n).normalized; timer = Random.Range(.05f, .25f); turn = Random.Range(-1f, 1f);
                Orient(); for (int i = 0; i < 8; i++) foot[i] = to[i] = body.TransformPoint(rest[i]); Legs();
            }
            Transform Part(string name, Mesh m, Transform parent, Vector3 scale, Vector3 at) { var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = scale; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = w.chitin; g.AddComponent<MeshFilter>().sharedMesh = m; r.shadowCastingMode = ShadowCastingMode.On; return g.transform; }
            Transform Seg(Transform parent, float r) { var g = new GameObject("leg"); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = segment; var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = w.chitin; g.transform.localScale = new Vector3(r, r, 1); return g.transform; }
            public void Destroy() => Object.Destroy(root);

            public void Tick(float dt)
            {
                if (emerge > 0) { emerge -= dt; p += n * dt * .075f; Orient(); Legs(dt); return; }
                timer -= dt; if (timer <= 0) { pausing = !pausing; timer = pausing ? Random.Range(.15f, 1.1f) : Random.Range(.25f, 1.3f); want = pausing ? 0 : Random.Range(.09f, .26f) * (s * 100 / 1.5f); turn = Random.Range(-1f, 1f); if (!pausing && Random.value < .3f) Sound.I.Play(w.skitterCue, p, .55f); }
                float far = Vector3.Distance(p, w.drain.position); if (far > w.range && !pausing) { want *= .5f; if (far > w.range * 1.4f) want = 0; }
                speed = Mathf.MoveTowards(speed, want, dt * (want > speed ? 3.5f : 6));
                // steer: away from the drain, wandering, never straight
                Vector3 away = Vector3.ProjectOnPlane(p - w.drain.position, n); if (away.sqrMagnitude > 1e-6f) f = Vector3.Slerp(f, away.normalized, dt * .8f); f = Quaternion.AngleAxis((turn * w.wander + (Mathf.PerlinNoise(seed, Time.time * .8f) - .5f) * 2) * 70 * dt, n) * f;
                if (airborne) { vel += Physics.gravity * dt; Vector3 q = p + vel * dt; if (Physics.Linecast(p, q, out var h, w.mask, QueryTriggerInteraction.Ignore)) { p = h.point; n = h.normal; airborne = false; vel = Vector3.zero; } else p = q; Orient(); Legs(dt); return; }
                Vector3 step = f * speed * dt;
                if (step.sqrMagnitude > 0 && Physics.Raycast(p + n * .004f, f, out var hit, step.magnitude + .012f, w.mask, QueryTriggerInteraction.Ignore)) { n = hit.normal; p = hit.point + n * .001f; }   // a wall ahead: climb it
                else
                {
                    Vector3 q = p + step;
                    if (Physics.Raycast(q + n * .02f, -n, out hit, .045f, w.mask, QueryTriggerInteraction.Ignore)) { p = hit.point; n = Vector3.Slerp(n, hit.normal, Mathf.Clamp01(dt * 18)).normalized; }
                    else if (Physics.Raycast(q - n * .012f, -f, out hit, .05f, w.mask, QueryTriggerInteraction.Ignore)) { p = hit.point; n = hit.normal; }   // over an edge: wrap round it
                    else { airborne = true; vel = f * speed; }
                }
                f = Vector3.ProjectOnPlane(f, n).normalized; if (f.sqrMagnitude < .5f) f = Vector3.ProjectOnPlane(Random.onUnitSphere, n).normalized;
                Orient(); Legs(dt);
            }
            void Orient() { body.SetPositionAndRotation(p + n * (.32f * s + Mathf.Sin(Time.time * 30 + seed) * .02f * s * Mathf.Clamp01(speed * 8)), Quaternion.LookRotation(f, n)); abdomen.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 3 + seed) * 3, Mathf.Sin(Time.time * 2.3f + seed) * 4 - turn * 6 * Mathf.Clamp01(speed * 6), 0); }
            void Legs(float dt = 0)
            {
                // a leg steps when it lags its rest spot by half a stride, and only while the opposite tetrapod is down
                for (int i = 0; i < 8; i++)
                {
                    Vector3 ideal = body.TransformPoint(rest[i] + Vector3.forward * (speed > .01f ? .35f * stride : 0));
                    if (Physics.Raycast(ideal + n * (1.4f * s), -n, out var h, 3.2f * s, w.mask, QueryTriggerInteraction.Ignore)) ideal = h.point;
                    if (swing[i] > 0) { swing[i] = Mathf.Max(0, swing[i] - dt / Mathf.Lerp(.09f, .045f, Mathf.Clamp01(speed * 5))); float k = 1 - swing[i]; to[i] = ideal; foot[i] = Vector3.Lerp(from[i], to[i], k) + n * Mathf.Sin(k * Mathf.PI) * .55f * s; continue; }
                    int group = (i % 2) ^ (i < 4 ? 0 : 1); bool otherUp = false; for (int j = 0; j < 8; j++) if (((j % 2) ^ (j < 4 ? 0 : 1)) != group && swing[j] > 0) otherUp = true;
                    if (!otherUp && (Vector3.Distance(foot[i], ideal) > stride * .5f || airborne)) { swing[i] = 1; from[i] = foot[i]; }
                }
                for (int i = 0; i < 8; i++)
                {
                    Vector3 a = body.TransformPoint(hip[i]), d = foot[i] - a; float dist = Mathf.Clamp(d.magnitude, .2f * s, L1 + L2 - .001f); Vector3 dn = d.normalized, up = Vector3.ProjectOnPlane(n, dn).normalized; if (up.sqrMagnitude < .5f) up = n;
                    float x = (L1 * L1 - L2 * L2 + dist * dist) / (2 * dist), hgt = Mathf.Sqrt(Mathf.Max(0, L1 * L1 - x * x)); Vector3 knee = a + dn * x + up * hgt, end = a + dn * dist;
                    Place(femur[i], a, knee, n); Place(tibia[i], knee, end, n);
                }
            }
            static void Place(Transform t, Vector3 a, Vector3 b, Vector3 up) { var d = b - a; t.SetPositionAndRotation(a, Quaternion.LookRotation(d, up)); var ls = t.localScale; t.localScale = new Vector3(ls.x, ls.y, d.magnitude); }
        }

        // ---------------------------------------------------------------- meshes, made once
        static void Meshes()
        {
            if (ellipsoid) return; ellipsoid = new Mesh { name = "spider ellipsoid" }; var v = new List<Vector3>(); var t = new List<int>(); int R = 10, S = 14;
            for (int i = 0; i <= R; i++) for (int j = 0; j <= S; j++) { float a = Mathf.PI * i / R, b = Mathf.PI * 2 * j / S; v.Add(new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b))); }
            for (int i = 0; i < R; i++) for (int j = 0; j < S; j++) { int q = i * (S + 1) + j; t.AddRange(new[] { q, q + 1, q + S + 1, q + 1, q + S + 2, q + S + 1 }); }
            ellipsoid.SetVertices(v); ellipsoid.SetTriangles(t, 0); ellipsoid.RecalculateNormals(); ellipsoid.RecalculateBounds();
            segment = new Mesh { name = "spider leg" }; v.Clear(); t.Clear(); const int K = 6;
            for (int e = 0; e < 2; e++) for (int j = 0; j <= K; j++) { float b = Mathf.PI * 2 * j / K, r = e == 0 ? 1 : .7f; v.Add(new Vector3(Mathf.Cos(b) * r, Mathf.Sin(b) * r, e)); }
            for (int j = 0; j < K; j++) t.AddRange(new[] { j, j + K + 1, j + 1, j + 1, j + K + 1, j + K + 2 });
            segment.SetVertices(v); segment.SetTriangles(t, 0); segment.RecalculateNormals(); segment.bounds = new Bounds(new Vector3(0, 0, .5f), new Vector3(2, 2, 1.2f));
        }
    }
}
