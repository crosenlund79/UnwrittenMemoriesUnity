using UnityEngine;
using UnityEngine.Events;

namespace UnwrittenMemories
{
    /// Moves an object to its second pose, once armed, only while the player cannot see either place.
    public class UnseenShift : MonoBehaviour
    {
        public Transform second; public bool armed; public float unseenFor = 1.2f; public UnityEvent onShift; Renderer[] r; float hidden; bool done;
        void Awake() => r = GetComponentsInChildren<Renderer>();
        public void Arm() => armed = true;
        void Update()
        {
            if (!armed || done || !PlayerController.I) return; var pl = GeometryUtility.CalculateFrustumPlanes(PlayerController.I.cam); bool seen = false;
            foreach (var x in r) { var b = x.bounds; b.Expand(.3f); seen |= GeometryUtility.TestPlanesAABB(pl, b); b.center += second.position - transform.position; seen |= GeometryUtility.TestPlanesAABB(pl, b); }
            hidden = seen ? 0 : hidden + Time.deltaTime; if (hidden < unseenFor) return;
            done = true; transform.SetPositionAndRotation(second.position, second.rotation); onShift?.Invoke();
        }
    }
}
