using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// There is nowhere to go. Far from the house the air closes, straight lines bend, and the first light through the trees is the one she left.
    /// Nothing is ever taken from the player's hands: the turn only happens while walking forward and not steering, and steps outward simply gain less and less ground.
    public class Forest : MonoBehaviour
    {
        public Transform home; public Volume thick; public float near = 30, far = 78, turn = 11; public string[] lines = { "c_forest_1", "c_forest_2" };
        float deepest, sounded; int returns; PlayerController p; public float Depth { get; private set; }

        void LateUpdate()
        {
            p = PlayerController.I; if (!p) { thick.weight = 0; return; } p.Bend = Bend; Vector3 d = home.position - p.transform.position; d.y = 0; float r = d.magnitude; bool inside = House.I && House.I.Claire != House.Outside;
            Depth = inside ? 0 : Mathf.InverseLerp(near, far, r); thick.weight = Mathf.MoveTowards(thick.weight, inside ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(near - 6, far - 22, r)), Time.deltaTime * .25f); deepest = Mathf.Max(deepest, r);
            float off = Mathf.DeltaAngle(p.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), want = Depth <= 0 ? 0 : Mathf.Sign(off) * turn * Mathf.SmoothStep(0, 1, Depth * 1.6f) * Mathf.InverseLerp(6, 40, Mathf.Abs(off)) * Mathf.InverseLerp(.12f, 1.1f, p.SinceLook);
            p.Drift = Mathf.MoveTowards(p.Drift, p.Locked ? 0 : want, Time.deltaTime * 7);
            if (Depth > .25f && Time.time > sounded) { sounded = Time.time + Random.Range(16, 34); Vector3 at = p.transform.position + Quaternion.Euler(0, Random.Range(-70, 70) + p.Yaw + 180, 0) * Vector3.forward * Random.Range(9, 17) + Vector3.up; Sound.I.Play(Random.value < .5f ? "trunk_crack" : "snow_fall", at); }
            if (r < near + 4 && deepest > 50 && Mathf.Abs(off) < 55 && !p.Locked) { deepest = 0; if (returns < lines.Length && Game.I.State.Once("returned " + returns)) Dialogue.I.Claire(lines[returns], 12); returns++; }
            else if (inside) deepest = 0;
        }
        void OnDisable() { if (p) { p.Bend = null; p.Drift = 0; } }
        Vector3 Bend(Vector3 v)
        {
            Vector3 o = p.transform.position - home.position; o.y = 0; float r = o.magnitude; if (r < near) return v; o /= r; float k = Vector3.Dot(v, o); if (k <= 0) return v;
            return v - o * (k * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(near + 12, far, r)));        // outward pace fades to nothing; sideways stays
        }
    }
}
