using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Hundreds of firs a long way down, drawn instanced.
    public class FarForest : MonoBehaviour
    {
        public Mesh[] meshes; public Material[] materials; public int count = 3500; public float radius = 700, y = -350; Matrix4x4[][] m;
        void OnEnable()
        {
            if (meshes == null || meshes.Length == 0) return; var rng = new System.Random(1606); m = new Matrix4x4[meshes.Length][]; var lists = new List<Matrix4x4>[meshes.Length]; for (int i = 0; i < meshes.Length; i++) lists[i] = new();
            for (int i = 0; i < count; i++) { float r = Mathf.Sqrt((float)rng.NextDouble()) * radius, a = (float)rng.NextDouble() * Mathf.PI * 2; var p = transform.position + new Vector3(Mathf.Cos(a) * r, y + Mathf.PerlinNoise(r * .01f, a) * 14, Mathf.Sin(a) * r); lists[rng.Next(meshes.Length)].Add(Matrix4x4.TRS(p, Quaternion.Euler(0, (float)rng.NextDouble() * 360, 0), Vector3.one * (1.6f + (float)rng.NextDouble() * 1.4f))); }
            for (int i = 0; i < meshes.Length; i++) m[i] = lists[i].ToArray();
        }
        void Update()
        {
            if (m == null) return; for (int i = 0; i < meshes.Length; i++) { var rp = new RenderParams(materials[i]) { worldBounds = new Bounds(transform.position + Vector3.up * y, Vector3.one * radius * 2.2f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows = true };
                for (int k = 0; k < m[i].Length; k += 1023) Graphics.RenderMeshInstanced(rp, meshes[i], 0, m[i], Mathf.Min(1023, m[i].Length - k), k); }
        }
    }
}
