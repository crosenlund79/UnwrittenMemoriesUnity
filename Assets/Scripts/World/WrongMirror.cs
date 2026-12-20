using UnityEngine;

namespace UnwrittenMemories
{
    /// The bathroom mirror. It is clean, it is lit, and it shows the forest. The picture slides with the eye, so it has depth behind the glass.
    public class WrongMirror : MonoBehaviour
    {
        public Renderer glass; public Vector2 size = new(.5f, .7f); public float window = .42f, aspect = 1.6f; public string line = "c_mirror"; MaterialPropertyBlock b; float seen; static readonly int St = Shader.PropertyToID("_UnlitColorMap_ST");
        void LateUpdate()
        {
            var c = Camera.main; if (!c) return; Vector3 e = transform.InverseTransformPoint(c.transform.position); float z = Mathf.Max(.25f, Mathf.Abs(e.z)); if (z > 5) return; b ??= new();
            float w = window * Mathf.Lerp(1.15f, .8f, Mathf.Clamp01(z / 3)), h = Mathf.Min(.95f, w * size.y / size.x * aspect), ox = Mathf.Clamp(-e.x * .14f, -.5f + w / 2, .5f - w / 2), oy = Mathf.Clamp(-e.y * .14f, -.5f + h / 2, .5f - h / 2);
            glass.GetPropertyBlock(b); b.SetVector(St, new Vector4(w, h, .5f - w / 2 + ox, .5f - h / 2 + oy)); glass.SetPropertyBlock(b);
            bool looking = z < 1.7f && Mathf.Abs(e.x) < .6f && Vector3.Dot(c.transform.forward, (transform.position - c.transform.position).normalized) > .93f; seen = looking ? seen + Time.deltaTime : 0;
            if (seen > 1.1f && Game.I.Mode == PlayMode.Story && Game.I.State.Once("mirror")) { Sound.I.Play("dread_swell", transform.position, .6f); Dialogue.I.Claire(line, 8); }
        }
    }
}
