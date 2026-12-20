using UnityEngine;

namespace UnwrittenMemories
{
    /// Places each step at the feet as a world source, so rooms answer it. The material under the foot picks the recording.
    public class Footsteps : MonoBehaviour
    {
        PlayerController pc; CharacterController cc; float cloth;
        void OnEnable() { pc = GetComponent<PlayerController>(); cc = GetComponent<CharacterController>(); pc.Step += OnStep; }
        void OnDisable() { pc.Step -= OnStep; }
        void OnStep(float speed)
        {
            var kind = SurfaceKind.Wood; Vector3 p = transform.position;
            if (Physics.Raycast(p + Vector3.up * .3f, Vector3.down, out var hit, 1.2f, ~(1 << gameObject.layer), QueryTriggerInteraction.Ignore))
            { var s = hit.collider.GetComponentInParent<Surface>(); if (s) kind = s.At(hit.point); p = hit.point; }
            float v = Mathf.Lerp(.55f, 1, Mathf.InverseLerp(.7f, 2.3f, speed)); Sound.I.Play(kind == SurfaceKind.Stair ? "stair" : "step_" + kind.ToString().ToLowerInvariant(), p + Vector3.up * .05f, v);
            if ((cloth += 1) >= 3) { cloth = Random.Range(0, 2); Sound.I.Play("cloth", p + Vector3.up, .5f); }
        }
    }
}
