using UnityEngine;

namespace UnwrittenMemories
{
    /// A hanging cloth (towel, curtain, scarf) that is simulated only while Claire is near it, and then only to be brushed by her.
    /// No wind indoors, no world acceleration: when the house is moved in the fog, nothing flaps. Far away it is a still mesh in its resting shape.
    [RequireComponent(typeof(Cloth))]
    public class Fabric : MonoBehaviour
    {
        public float wake = 3.2f; Cloth cloth; static CapsuleCollider body; float check; bool on;
        void Awake() { cloth = GetComponent<Cloth>(); cloth.enabled = false; }
        /// The part of Claire that cloth can feel: a soft capsule round her, which touches nothing else.
        static CapsuleCollider Body()
        {
            var p = PlayerController.I; if (!p) return null; if (body && body.transform.parent == p.transform) return body;
            var g = new GameObject("what cloth feels") { layer = p.gameObject.layer }; g.transform.SetParent(p.transform, false); body = g.AddComponent<CapsuleCollider>(); body.isTrigger = true; body.radius = .26f; body.height = 1.7f; body.center = Vector3.up * .9f; return body;
        }
        void Update()
        {
            if (Time.time < check) return; check = Time.time + .25f + Random.value * .1f; var p = PlayerController.I;
            float d = p ? (p.transform.position + Vector3.up - transform.position).sqrMagnitude : 1e9f; bool want = d < wake * wake || on && d < (wake + 1) * (wake + 1);
            if (want == on) return; on = want; if (on) { var b = Body(); cloth.capsuleColliders = b ? new[] { b } : new CapsuleCollider[0]; cloth.ClearTransformMotion(); } cloth.enabled = on;
        }
    }
}
