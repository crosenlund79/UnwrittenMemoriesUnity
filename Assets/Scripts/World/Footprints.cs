using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// Prints pressed into the snow by somebody who is not there. Claire leaves none; nothing points this out.
    public class Footprints : MonoBehaviour
    {
        public static Footprints I { get; private set; }
        public Material material; public int most = 70; DecalProjector[] pool; int next;
        void Awake() { I = this; pool = new DecalProjector[most]; }
        void OnDestroy() { if (I == this) I = null; }
        public void Press(Vector3 at, Vector3 forward, bool left)
        {
            if (!material) return; var d = pool[next];
            if (!d) { var g = new GameObject("Print"); g.transform.SetParent(transform, false); d = pool[next] = g.AddComponent<DecalProjector>(); d.material = material; d.size = new Vector3(.17f, .36f, .7f); d.pivot = Vector3.zero; d.drawDistance = 22; d.fadeScale = .7f; }
            next = (next + 1) % most; if (Physics.Raycast(at + Vector3.up * .8f, Vector3.down, out var h, 2.5f, ~0, QueryTriggerInteraction.Ignore)) at = h.point;
            d.transform.SetPositionAndRotation(at, Quaternion.LookRotation(Vector3.down, forward) * Quaternion.Euler(0, 0, left ? 5 : -5)); d.uvScale = new Vector2(left ? -1 : 1, 1); d.uvBias = new Vector2(left ? 1 : 0, 0);
        }
    }
}
