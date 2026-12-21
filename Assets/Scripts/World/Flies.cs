using UnityEngine;

namespace UnwrittenMemories
{
    /// A few flies over something left out too long: tiny dark bodies that circle, settle, lift again, and a buzz that belongs to them alone. Only near Claire.
    public class Flies : MonoBehaviour
    {
        public int count = 4; public float radius = .22f; public Material material; Transform[] fly; Vector3[] rest; float[] seed, landed; LoopHandle buzz; bool awake; float check;
        void Start()
        {
            var m = Resources.GetBuiltinResource<Mesh>("Sphere.fbx"); fly = new Transform[count]; rest = new Vector3[count]; seed = new float[count]; landed = new float[count];
            for (int i = 0; i < count; i++)
            {
                var g = new GameObject("fly"); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = material; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.transform.localScale = new Vector3(.006f, .004f, .009f);
                fly[i] = g.transform; seed[i] = Random.value * 100; rest[i] = new Vector3(Random.Range(-1f, 1f) * radius * .6f, 0, Random.Range(-1f, 1f) * radius * .6f); landed[i] = Random.value < .5f ? Random.Range(1, 6) : 0; g.SetActive(false);
            }
        }
        void OnDisable() { buzz?.Stop(.3f); buzz = null; }
        void Update()
        {
            var p = PlayerController.I; if (Time.time > check) { check = Time.time + .5f; bool near = p && (p.transform.position - transform.position).sqrMagnitude < 81; if (near != awake) { awake = near; foreach (var f in fly) f.gameObject.SetActive(near); if (!near) { buzz?.Stop(1); buzz = null; } } }
            if (!awake) return; if (buzz == null && !Game.I.Busy) buzz = Sound.I.Loop("flies", transform.position + Vector3.up * .15f, 2); if (buzz?.Source) buzz.Source.transform.position = transform.position + Vector3.up * .15f;
            float t = Time.time, dt = Time.deltaTime; int flying = 0;
            for (int i = 0; i < fly.Length; i++)
            {
                var f = fly[i]; float s = seed[i];
                if (landed[i] > 0) { landed[i] -= dt; f.localPosition = Vector3.Lerp(f.localPosition, rest[i], 1 - Mathf.Exp(-12 * dt)); if (landed[i] <= 0) landed[i] = -Random.Range(2, 7); continue; }
                landed[i] += dt; if (landed[i] > 0) { landed[i] = Random.Range(1.5f, 8); continue; } flying++;
                Vector3 a = new(Mathf.PerlinNoise(t * 1.9f, s) - .5f, Mathf.PerlinNoise(s, t * 1.4f) * .8f, Mathf.PerlinNoise(t * 2.3f + 7, s) - .5f); a = Vector3.Scale(a, new Vector3(radius * 2.4f, radius * 1.6f, radius * 2.4f)) + new Vector3(Mathf.Sin(t * 7 + s) * .03f, .05f, Mathf.Cos(t * 6 + s) * .03f);
                Vector3 was = f.localPosition; f.localPosition = Vector3.Lerp(was, a, 1 - Mathf.Exp(-7 * dt)); var v = f.localPosition - was; if (v.sqrMagnitude > 1e-8f) f.localRotation = Quaternion.LookRotation(v);
            }
            if (buzz != null) buzz.Volume = Mathf.Lerp(buzz.Volume, flying > 0 ? .5f + .5f * flying / fly.Length : 0, 1 - Mathf.Exp(-4 * dt));
        }
    }
}
