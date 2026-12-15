using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories.EditorTools
{
    /// Mesh writer for architecture. Units are metres, uv0 is metres, vertex colour R = paint loss and G = damp.
    public class Geo
    {
        public struct Open { public float at, width, bottom, top; public Open(float a, float w, float b, float t) { at = a; width = w; bottom = b; top = t; } }
        public delegate Color Damage(Vector3 p);
        readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(); readonly List<Color> c = new(); readonly Dictionary<string, List<int>> tris = new(); readonly List<string> order = new();
        public static Damage None = _ => new Color(.0f, .0f, .25f, 1);
        List<int> T(string m) { if (!tris.TryGetValue(m, out var l)) { tris[m] = l = new(); order.Add(m); } return l; }
        static readonly System.Random rng = new(5); public static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

        /// a, b, c, d counter-clockwise seen from the front
        public void Quad(string m, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector2 u0, Vector2 u1, Vector2 u2, Vector2 u3, Damage dmg = null)
        {
            int i = v.Count; Vector3 nn = Vector3.Cross(p2 - p0, p1 - p0).normalized; v.Add(p0); v.Add(p1); v.Add(p2); v.Add(p3); for (int k = 0; k < 4; k++) n.Add(nn); uv.Add(u0); uv.Add(u1); uv.Add(u2); uv.Add(u3); dmg ??= None; c.Add(dmg(p0)); c.Add(dmg(p1)); c.Add(dmg(p2)); c.Add(dmg(p3)); T(m).AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
        }
        static List<float> Cuts(float a, float b, float step, IEnumerable<float> must)
        {
            var l = new SortedSet<float>(must.Where(x => x > a + .001f && x < b - .001f)) { a, b }; var r = new List<float>(); float prev = a; foreach (var x in l) { if (x > a) { int k = Mathf.Max(1, Mathf.CeilToInt((x - prev) / step)); for (int i = 1; i <= k; i++) r.Add(prev + (x - prev) * i / k); } else r.Add(a); prev = x; } return r;
        }
        /// Wall from a to b, visible from its left-hand side (walking a to b, the room is on the left). bands: (up to height, material).
        public void Wall(Vector3 a, Vector3 b, float height, (float top, string mat)[] bands, Open[] opens = null, Damage dmg = null, float reveal = .2f, string revealMat = null, float step = .28f, float bow = 0)
        {
            opens ??= System.Array.Empty<Open>(); Vector3 dir = (b - a).normalized, left = Vector3.Cross(dir, Vector3.up); float len = (b - a).magnitude, off = R(0, 7);
            var us = Cuts(0, len, step, opens.SelectMany(o => new[] { o.at - o.width / 2, o.at + o.width / 2 })); var ys = Cuts(0, height, step, opens.SelectMany(o => new[] { o.bottom, o.top }).Concat(bands.Select(x => x.top)));
            Vector3 P(float u, float y) => a + dir * u + Vector3.up * y + left * (bow * (Mathf.PerlinNoise(u * .6f + off, y * .7f) - .5f) * Mathf.Clamp01(Mathf.Min(u, len - u) * 3) * Mathf.Clamp01(Mathf.Min(y, height - y) * 3) * (opens.Any(o => Mathf.Abs(u - o.at) < o.width / 2 + .35f && y > o.bottom - .35f && y < o.top + .35f) ? 0 : 1));
            for (int i = 0; i < us.Count - 1; i++) for (int j = 0; j < ys.Count - 1; j++)
            {
                float u = (us[i] + us[i + 1]) / 2, y = (ys[j] + ys[j + 1]) / 2; if (opens.Any(o => Mathf.Abs(u - o.at) < o.width / 2 && y > o.bottom && y < o.top)) continue; string m = bands.First(x => y < x.top || x.top >= height - .001f).mat;
                // the room is on the left of a->b: front-facing order
                Quad(m, P(us[i + 1], ys[j]), P(us[i], ys[j]), P(us[i], ys[j + 1]), P(us[i + 1], ys[j + 1]), new(us[i + 1] + off, ys[j]), new(us[i] + off, ys[j]), new(us[i] + off, ys[j + 1]), new(us[i + 1] + off, ys[j + 1]), dmg);
            }
            if (reveal <= 0) return;
            foreach (var o in opens)
            {
                string m = revealMat ?? bands[^1].mat; Vector3 l = a + dir * (o.at - o.width / 2), r = a + dir * (o.at + o.width / 2), back = -left * reveal, b0 = Vector3.up * o.bottom, t0 = Vector3.up * o.top; float h = o.top - o.bottom;
                Quad(m, l + back + b0, l + b0, l + t0, l + back + t0, new(0, 0), new(reveal, 0), new(reveal, h), new(0, h), dmg); Quad(m, r + b0, r + back + b0, r + back + t0, r + t0, new(0, 0), new(reveal, 0), new(reveal, h), new(0, h), dmg);
                Quad(m, l + t0, r + t0, r + back + t0, l + back + t0, new(0, 0), new(o.width, 0), new(o.width, reveal), new(0, reveal), dmg); if (o.bottom > .01f) Quad(m, r + b0, l + b0, l + back + b0, r + back + b0, new(0, 0), new(o.width, 0), new(o.width, reveal), new(0, reveal), dmg);
            }
        }
        /// Horizontal sheet. up = floor, otherwise ceiling. height(x,z) may warp it.
        public void Sheet(string m, float x0, float z0, float x1, float z1, float y, bool up, Damage dmg = null, float step = .4f, System.Func<float, float, float> warp = null, bool turn = false)
        {
            var xs = Cuts(x0, x1, step, new float[0]); var zs = Cuts(z0, z1, step, new float[0]); Vector3 P(float x, float z) => new(x, y + (warp?.Invoke(x, z) ?? 0), z); Vector2 U(float x, float z) => turn ? new(z, x) : new(x, z);
            for (int i = 0; i < xs.Count - 1; i++) for (int j = 0; j < zs.Count - 1; j++)
            {
                float a = xs[i], b = xs[i + 1], c0 = zs[j], d = zs[j + 1];
                if (!up) Quad(m, P(b, c0), P(a, c0), P(a, d), P(b, d), U(b, c0), U(a, c0), U(a, d), U(b, d), dmg); else Quad(m, P(a, c0), P(b, c0), P(b, d), P(a, d), U(a, c0), U(b, c0), U(b, d), U(a, d), dmg);
            }
        }
        public void Box(string m, Vector3 centre, Vector3 size, Quaternion rot = default, float tile = 1, bool along = true)
        {
            if (rot == default) rot = Quaternion.identity; Vector3 h = size / 2; float o = R(0, 5);
            void F(Vector3 nrm, Vector3 r, Vector3 u, float w, float hh, float d) { Vector3 C = centre + rot * (nrm * d); r = rot * r * (w / 2); u = rot * u * (hh / 2); bool flip = along && hh > w; Vector2 Q(float a, float b) => flip ? new(b * hh * tile + o, a * w * tile) : new(a * w * tile + o, b * hh * tile); Quad(m, C - r - u, C + r - u, C + r + u, C - r + u, Q(0, 0), Q(1, 0), Q(1, 1), Q(0, 1)); }
            F(Vector3.forward, Vector3.left, Vector3.up, size.x, size.y, h.z); F(Vector3.back, Vector3.right, Vector3.up, size.x, size.y, h.z); F(Vector3.right, Vector3.forward, Vector3.up, size.z, size.y, h.x); F(Vector3.left, Vector3.back, Vector3.up, size.z, size.y, h.x); F(Vector3.up, Vector3.right, Vector3.forward, size.x, size.z, h.y); F(Vector3.down, Vector3.left, Vector3.forward, size.x, size.z, h.y);
        }
        /// A real log: slightly bent, tapering, knotted, with sawn ends.
        public void Log(string bark, string cut, Vector3 a, Vector3 b, float r, int sides = 14, float rough = .012f, float uvAcross = 1)
        {
            Vector3 d = b - a; float len = d.magnitude; if (len < .02f) return; Quaternion q = Quaternion.LookRotation(d / len, Mathf.Abs(d.normalized.y) > .9f ? Vector3.right : Vector3.up); int rings = Mathf.Max(2, Mathf.CeilToInt(len / .22f) + 1); float s = R(0, 50), taper = R(-.04f, .04f), o = R(0, 6); int start = v.Count; var t = T(bark);
            for (int i = 0; i < rings; i++)
            {
                float f = i / (rings - 1f), z = f * len; Vector3 mid = a + d * f + q * new Vector3((Mathf.PerlinNoise(s, z * .5f) - .5f) * rough * 1.6f, (Mathf.PerlinNoise(s + 9, z * .5f) - .5f) * rough * 1.2f, 0);
                for (int k = 0; k <= sides; k++) { float an = k / (float)sides * Mathf.PI * 2; Vector3 dirv = q * new Vector3(Mathf.Cos(an), Mathf.Sin(an)); float rr = r * (1 + taper * (f - .5f)) + (Mathf.PerlinNoise(s + Mathf.Cos(an) * 1.3f + 5, z * 2.2f + Mathf.Sin(an) * 1.3f) - .5f) * rough * 2; v.Add(mid + dirv * rr); n.Add(dirv); uv.Add(new(z + o, k / (float)sides * Mathf.PI * 2 * r * uvAcross + o)); c.Add(new Color(0, 0, .3f, 1)); }
            }
            for (int i = 0; i < rings - 1; i++) for (int k = 0; k < sides; k++) { int p = start + i * (sides + 1) + k, p2 = p + sides + 1; t.AddRange(new[] { p, p + 1, p2, p + 1, p2 + 1, p2 }); }
            if (cut == null) return; foreach (var e in new[] { 0, rings - 1 }) { int c0 = v.Count; Vector3 nn = q * (e == 0 ? Vector3.back : Vector3.forward); Vector3 m = e == 0 ? a : b; void A(Vector3 p) { v.Add(p); n.Add(nn); var l = Quaternion.Inverse(q) * (p - m); uv.Add(new(l.x + o, l.y)); c.Add(new Color(0, 0, .3f, 1)); } A(m); for (int k = 0; k <= sides; k++) A(v[start + e * (sides + 1) + k]); var tc = T(cut); for (int k = 0; k < sides; k++) tc.AddRange(e > 0 ? new[] { c0, c0 + 1 + k, c0 + 2 + k } : new[] { c0, c0 + 2 + k, c0 + 1 + k }); }
        }

        public void Warp(System.Func<Vector3, Vector3> f) { for (int i = 0; i < v.Count; i++) v[i] = f(v[i]); }
        public Mesh ToMesh(string name)
        {
            var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetColors(c); m.subMeshCount = order.Count; for (int i = 0; i < order.Count; i++) m.SetTriangles(tris[order[i]], i); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
        public GameObject Build(string name, Transform parent, bool collide = true, SurfaceKind? surface = null)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false); var mesh = Stage.Keep(ToMesh(name)); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = order.Select(x => { var m = MaterialBuilder.Find(x); if (!m) Debug.LogWarning("no material " + x); return m; }).ToArray(); r.shadowCastingMode = ShadowCastingMode.TwoSided;
            if (collide) g.AddComponent<MeshCollider>().sharedMesh = mesh; if (surface.HasValue) g.AddComponent<Surface>().kind = surface.Value; GameObjectUtility.SetStaticEditorFlags(g, (StaticEditorFlags)~0 & ~StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccluderStatic); return g;
        }
    }
}
