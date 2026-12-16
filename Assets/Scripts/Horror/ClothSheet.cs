using UnityEngine;

namespace UnwrittenMemories
{
    /// A heavy blanket as a small Verlet cloth over a mattress, pushed from underneath by moving capsules (a body nobody sees).
    /// Local space of this transform: x across the bed, z along it, y up; the mattress top is at mattressTop.
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class ClothSheet : MonoBehaviour
    {
        [System.Serializable] public class Bone { public Transform a, b; public float radius = .1f; }
        public int nx = 30, nz = 20; public Vector2 size = new(1.9f, 2.15f); public float mattressTop = .6f, floor = 0, thickness = .02f, gravity = 9.81f, damping = .985f, friction = .6f, stiffness = 1;
        public Vector2 mattressHalf = new(.46f, 1.0f); public Bone[] bones = new Bone[0]; public int iterations = 6;
        Vector3[] p, q; Vector2Int[] links; float[] rest; Mesh mesh; float acc; Vector3[] bA, bB;

        void Awake()
        {
            int n = nx * nz; p = new Vector3[n]; q = new Vector3[n]; var uv = new Vector2[n]; var tris = new int[(nx - 1) * (nz - 1) * 6];
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { int i = z * nx + x; p[i] = q[i] = new Vector3((x / (nx - 1f) - .5f) * size.x, mattressTop + .5f, (z / (nz - 1f) - .5f) * size.y); uv[i] = new Vector2(x / (nx - 1f) * size.x, z / (nz - 1f) * size.y); }
            int t = 0; for (int z = 0; z < nz - 1; z++) for (int x = 0; x < nx - 1; x++) { int i = z * nx + x; tris[t++] = i; tris[t++] = i + nx; tris[t++] = i + 1; tris[t++] = i + 1; tris[t++] = i + nx; tris[t++] = i + nx + 1; }
            var l = new System.Collections.Generic.List<Vector2Int>();
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++)
            {
                int i = z * nx + x; void L(int dx, int dz) { int X = x + dx, Z = z + dz; if (X >= 0 && X < nx && Z < nz) l.Add(new Vector2Int(i, Z * nx + X)); }
                L(1, 0); L(0, 1); L(1, 1); L(-1, 1); L(2, 0); L(0, 2);
            }
            links = l.ToArray(); rest = new float[links.Length]; for (int k = 0; k < links.Length; k++) rest[k] = Vector3.Distance(p[links[k].x], p[links[k].y]);
            mesh = new Mesh { name = "blanket" }; mesh.MarkDynamic(); mesh.vertices = p; mesh.uv = uv; mesh.triangles = tris; mesh.RecalculateNormals(); mesh.RecalculateTangents(); GetComponent<MeshFilter>().sharedMesh = mesh;
            bA = new Vector3[bones.Length]; bB = new Vector3[bones.Length]; Bones(); for (int s = 0; s < 360; s++) Step(1 / 120f); Upload();
        }
        void Bones() { for (int i = 0; i < bones.Length; i++) { bA[i] = transform.InverseTransformPoint(bones[i].a.position); bB[i] = bones[i].b ? transform.InverseTransformPoint(bones[i].b.position) : bA[i]; } }

        void Update()
        {
            acc += Mathf.Min(Time.deltaTime, .05f); if (acc < 1 / 120f) return; Bones();
            while (acc >= 1 / 120f) { Step(1 / 120f); acc -= 1 / 120f; }
            Upload();
        }
        void Upload() { mesh.vertices = p; mesh.RecalculateNormals(); mesh.RecalculateBounds(); }

        void Step(float dt)
        {
            Vector3 g = transform.InverseTransformDirection(Vector3.down) * gravity * dt * dt;
            for (int i = 0; i < p.Length; i++) { var v = (p[i] - q[i]) * damping; q[i] = p[i]; p[i] += v + g; }
            for (int it = 0; it < iterations; it++)
            {
                for (int k = 0; k < links.Length; k++)
                {
                    int a = links[k].x, b = links[k].y; var d = p[b] - p[a]; float m = d.magnitude; if (m < 1e-6f) continue; float diff = (m - rest[k]) / m * .5f * stiffness;
                    if (diff < 0) diff *= .2f; p[a] += d * diff; p[b] -= d * diff;   // cloth resists stretching far more than bunching
                }
                for (int i = 0; i < p.Length; i++) Collide(i);
            }
        }
        void Collide(int i)
        {
            var x = p[i]; float t = thickness;
            for (int k = 0; k < bA.Length; k++)
            {
                Vector3 a = bA[k], ab = bB[k] - a; float u = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(x - a, ab) / ab.sqrMagnitude) : 0; Vector3 c = a + ab * u, d = x - c; float r = bones[k].radius + t, m = d.magnitude;
                if (m < r) { x = c + (m > 1e-5f ? d / m : Vector3.up) * r; q[i] = Vector3.Lerp(q[i], x, .3f); }
            }
            // the mattress, a box from the floor to its top
            float top = mattressTop + t; if (Mathf.Abs(x.x) < mattressHalf.x + t && Mathf.Abs(x.z) < mattressHalf.y + t && x.y < top)
            {
                float dx = mattressHalf.x + t - Mathf.Abs(x.x), dz = mattressHalf.y + t - Mathf.Abs(x.z), dy = top - x.y;
                if (dy <= dx && dy <= dz) { x.y = top; var v = x - q[i]; q[i] += new Vector3(v.x, 0, v.z) * friction; } else if (dx < dz) x.x = Mathf.Sign(x.x) * (mattressHalf.x + t); else x.z = Mathf.Sign(x.z) * (mattressHalf.y + t);
            }
            if (x.y < floor + t) { x.y = floor + t; q[i] = Vector3.Lerp(q[i], x, .5f); }
            p[i] = x;
        }
    }
}
