using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  09  Sleep Paralysis
    /// A mattress and blanket that give under weight.
    [RequireComponent(typeof(MeshFilter))]
    public class SoftBed : MonoBehaviour
    {
        public Vector2 size = new(1.4f, 2f); public float thickness = .22f; public int nx = 24, nz = 32; public Vector3 dent; public float depth, radius = .35f; public float lift = 0;
        Mesh mesh; Vector3[] rest, now; int top;
        void Awake()
        {
            mesh = new Mesh { name = "soft" }; mesh.MarkDynamic(); var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            for (int z = 0; z <= nz; z++) for (int x = 0; x <= nx; x++) { float fx = x / (float)nx, fz = z / (float)nz, ex = Mathf.Min(fx, 1 - fx) * size.x, ez = Mathf.Min(fz, 1 - fz) * size.y, round = Mathf.Clamp01(Mathf.Min(ex, ez) / .06f); v.Add(new Vector3((fx - .5f) * size.x, thickness * Mathf.Sqrt(round), (fz - .5f) * size.y)); uv.Add(new Vector2(fx * size.x, fz * size.y)); }
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { int i = z * (nx + 1) + x; t.AddRange(new[] { i, i + nx + 1, i + 1, i + 1, i + nx + 1, i + nx + 2 }); }
            top = v.Count; mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.RecalculateNormals(); GetComponent<MeshFilter>().sharedMesh = mesh; rest = v.ToArray(); now = v.ToArray();
        }
        void Update()
        {
            if (depth <= 0 && lift <= 0) { if (now[0] != rest[0]) Apply(); return; } Apply();
        }
        void Apply()
        {
            for (int i = 0; i < rest.Length; i++) { var p = rest[i]; float d = new Vector2(p.x - dent.x, p.z - dent.z).magnitude, k = Mathf.Exp(-d * d / (radius * radius)); float ring = Mathf.Exp(-Mathf.Pow((d - radius * 1.5f) / (radius * .5f), 2)) * .12f; now[i] = p + Vector3.up * (-depth * k + depth * ring + lift * Mathf.Sin(Time.time * 1.3f + p.x * 3) * .01f) * (p.y > .001f ? 1 : 0); }
            mesh.SetVertices(now); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        }
        /// How far the surface has sunk at a point, for whatever lies on it.
        public float Sink(Vector3 local) { float d = new Vector2(local.x - dent.x, local.z - dent.z).magnitude; return depth * Mathf.Exp(-d * d / (radius * radius)); }
    }
}
