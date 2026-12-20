using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    public enum Hear { Clear, Muffled, Nothing }

    /// The authoritative plan of the property: its rooms, the doors between them, and the points the family walks by.
    public class House : MonoBehaviour
    {
        public static House I { get; private set; }
        [Serializable] public class Room { public string name; public Bounds[] boxes; }
        [Serializable] public class Way { public string a, b; public Door door; }
        [Serializable] public class Node { public string name; public Vector3 at; public SurfaceKind floor; }
        [Serializable] public class Edge { public int a, b; public Door door; }
        public Room[] rooms; public Way[] ways; public Node[] nodes; public Edge[] edges;
        public const string Outside = "outside";
        Dictionary<string, int> index;

        void Awake() { I = this; index = null; }
        void OnDestroy() { if (I == this) I = null; }
        /// How far the whole property has been moved since the scene was loaded. Anything that remembers a point across frames adds the difference.
        public Vector3 Offset { get; private set; }
        public void Shift(Vector3 d) { Offset += d; foreach (var n in nodes) n.at += d; foreach (var r in rooms) for (int i = 0; i < r.boxes.Length; i++) r.boxes[i].center += d; }
        public int Find(string n) { if (index == null) { index = new(); for (int i = 0; i < nodes.Length; i++) index[nodes[i].name] = i; } if (index.TryGetValue(n, out int k)) return k; Debug.LogWarning("no place called " + n); return 0; }
        public Vector3 At(string n) => nodes[Find(n)].at;

        public string RoomAt(Vector3 p) { foreach (var r in rooms) foreach (var b in r.boxes) if (b.Contains(p)) return r.name; return Outside; }
        public string Claire => PlayerController.I ? RoomAt(PlayerController.I.transform.position + Vector3.up) : Outside;
        public bool Indoors(Vector3 p) => RoomAt(p) != Outside;

        /// Speech carries through a room and through open doors. Walls and shut doors leave the voice and take the words.
        public Hear Hears(Vector3 from)
        {
            var cam = Camera.main; if (!cam) return Hear.Nothing; Vector3 ear = cam.transform.position; float d = Vector3.Distance(ear, from); string a = RoomAt(from), b = RoomAt(ear);
            if (a == b) return d < (a == Outside ? 13 : 15) ? Hear.Clear : d < 26 ? Hear.Muffled : Hear.Nothing;
            if (d < 7.5f && Open(a, b, 2)) return Hear.Clear;
            return d < 13 ? Hear.Muffled : Hear.Nothing;
        }
        /// Can one walk from a to b through no more than n open doorways?
        bool Open(string a, string b, int n) { if (a == b) return true; if (n == 0) return false; foreach (var w in ways) { if (w.door && !w.door.Ajar) continue; if (w.a == a && Open(w.b, b, n - 1) || w.b == a && Open(w.a, b, n - 1)) return true; } return false; }

        /// Shortest walk between two places, as node indices.
        public List<int> Path(int from, int to)
        {
            int n = nodes.Length; var dist = new float[n]; var prev = new int[n]; var done = new bool[n]; for (int i = 0; i < n; i++) { dist[i] = 1e9f; prev[i] = -1; } dist[from] = 0;
            for (int k = 0; k < n; k++)
            {
                int u = -1; for (int i = 0; i < n; i++) if (!done[i] && (u < 0 || dist[i] < dist[u])) u = i; if (u < 0 || dist[u] > 1e8f || u == to) break; done[u] = true;
                foreach (var e in edges) { int v = e.a == u ? e.b : e.b == u ? e.a : -1; if (v < 0) continue; float d = dist[u] + Vector3.Distance(nodes[u].at, nodes[v].at); if (d < dist[v]) { dist[v] = d; prev[v] = u; } }
            }
            var r = new List<int>(); for (int i = to; i >= 0; i = prev[i]) r.Add(i); r.Reverse(); return r;
        }
        public Edge Between(int a, int b) { foreach (var e in edges) if (e.a == a && e.b == b || e.a == b && e.b == a) return e; return null; }
        public int Nearest(Vector3 p) { int k = 0; float m = 1e9f; for (int i = 0; i < nodes.Length; i++) { float d = (nodes[i].at - p).sqrMagnitude; if (d < m) { m = d; k = i; } } return k; }
    }
}
