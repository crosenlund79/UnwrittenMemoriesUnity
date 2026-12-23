using UnityEngine;

namespace UnwrittenMemories
{
    /// Before anything reads the camera: puts it back in Claire's eyes, turned to what the dot is on. Reaching for things therefore works the same in both views.
    [DefaultExecutionOrder(-1000)]
    public class ClaireGaze : MonoBehaviour { public ClaireView view; void Update() { if (view) view.ToEyes(); } }
}
