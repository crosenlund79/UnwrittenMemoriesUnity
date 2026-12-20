using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Thousands of plants and stones stored as compact placements and instantiated on load, so the scene file stays small.
    [ExecuteAlways]
    public class ScatterField : MonoBehaviour
    {
        public ScatterData data; readonly List<GameObject> live = new(); public IReadOnlyList<GameObject> Live => live;
        void OnEnable() => Build();
        void OnDisable() => Clear();
        public void Clear() { foreach (var g in live) if (g) { if (Application.isPlaying) Destroy(g); else DestroyImmediate(g); } live.Clear(); }
        public void Build()
        {
            Clear(); if (!data) return;
            foreach (var l in data.layers)
            {
                if (!l.prefab) continue;
                foreach (var i in l.items)
                {
                    var g = Instantiate(l.prefab, i.position, Quaternion.Euler(i.tilt.x, i.yaw, i.tilt.y), transform); g.transform.localScale = l.prefab.transform.localScale * i.scale;
                    if (!Application.isPlaying) foreach (var t in g.GetComponentsInChildren<Transform>()) t.gameObject.hideFlags = HideFlags.DontSave | HideFlags.NotEditable; live.Add(g);
                }
            }
        }
        [Serializable] public struct Item { public Vector3 position; public float yaw, scale; public Vector2 tilt; }
        [Serializable] public class Layer { public GameObject prefab; public List<Item> items = new(); }
    }
}
