using UnityEngine;

namespace UnwrittenMemories
{
    /// A place that makes Claire say something, once, after she has been in it for a moment.
    public class Thought : MonoBehaviour
    {
        public Vector3 size = new(3, 2, 3); public float after = 2; public string line; public int fromStage; float inside;
        void Update()
        {
            var p = PlayerController.I; if (!p || p.Locked || Game.I.State.stage < fromStage) return; Vector3 q = transform.InverseTransformPoint(p.transform.position + Vector3.up);
            inside = Mathf.Abs(q.x) < size.x / 2 && Mathf.Abs(q.y) < size.y / 2 && Mathf.Abs(q.z) < size.z / 2 ? inside + Time.deltaTime : 0; if (inside < after || Dialogue.I.ClaireSpeaking || Dialogue.I.FamilySpeaking) return;
            enabled = false; if (Game.I.State.Once("thought " + line)) Dialogue.I.Claire(line);
        }
    }
}
