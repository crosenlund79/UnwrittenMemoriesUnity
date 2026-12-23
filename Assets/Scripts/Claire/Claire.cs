using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Claire's body: one authored person, no options. The prefab is built locally by ClaireBuilder from Daz content that is never committed.
    /// Put it under anything that moves and turns (the player); ClaireMotion follows that parent.
    public class Claire : MonoBehaviour
    {
        public Animator animator; public Transform model, head, neck, leftEye, rightEye;
        [Tooltip("Everything that would be in front of her own eyes: head, hair, lashes, brows, eyes, mouth.")] public SkinnedMeshRenderer[] face;
        public SkinnedMeshRenderer[] body;
        [Tooltip("Height of her eyes above the ground, in shoes, standing (metres).")] public float eyeHeight = 1.52f;
        public ClaireMotion Motion { get; private set; } public ClaireFace Face { get; private set; } public ClaireLips Lips { get; private set; } public ClaireHair Hair { get; private set; } public ClaireCorrectives Joints { get; private set; }
        void Awake() { Motion = GetComponent<ClaireMotion>(); Face = GetComponent<ClaireFace>(); Lips = GetComponent<ClaireLips>(); Hair = GetComponent<ClaireHair>(); Joints = GetComponent<ClaireCorrectives>(); }

        /// Midpoint between the eyes, on the surface of the face.
        public Vector3 Eyes => (leftEye.position + rightEye.position) * .5f;

        /// How much of her the current camera sees. What it does not see still casts its shadow.
        public enum Seen { All, WithoutHead, Nothing }
        Seen seen = Seen.All;
        public Seen Visible
        {
            get => seen;
            set
            {
                if (seen == value) return; seen = value;
                foreach (var r in face) Set(r, value == Seen.All ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly, value != Seen.Nothing);
                foreach (var r in body) Set(r, ShadowCastingMode.On, value != Seen.Nothing);
            }
        }
        static void Set(Renderer r, ShadowCastingMode m, bool on) { if (r.shadowCastingMode == ShadowCastingMode.Off) on &= m == ShadowCastingMode.On; else r.shadowCastingMode = m; r.enabled = on; }
    }
}
