using UnityEngine;

namespace UnwrittenMemories
{
    /// Between the player and the body: while she is being looked at from all sides, the mouse turns the camera and not her.
    [DefaultExecutionOrder(50)]
    public class ClaireOrbit : MonoBehaviour { public ClaireView view; void Update() { if (view) view.Turn(); } }
}
