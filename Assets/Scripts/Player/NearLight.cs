using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// What little Claire can make out at arm's length in full darkness. It has no direction, casts nothing, adds nothing to the fog and never reaches a room, the snow at her feet or a lamp's state.
    public class NearLight : MonoBehaviour
    {
        [Range(.5f, 2)] public float reach = 1.15f; [Range(0, 120), Tooltip("Lumens. 0 is off; at 40 the grain of a dark wall shows at arm's length and nothing else does.")] public float lumen = 40; public Color colour = new(.78f, .86f, 1);
        Light l; PlayerController p; float near = 1;
        void Start()
        {
            p = GetComponent<PlayerController>(); var g = new GameObject("near light"); g.transform.SetParent(p.cam.transform, false); g.transform.localPosition = new Vector3(0, -.12f, .06f); l = g.AddComponent<Light>(); l.type = LightType.Point; var h = g.AddComponent<HDAdditionalLightData>(); l.useColorTemperature = false; l.shadows = LightShadows.None; l.shapeRadius = .12f; h.affectsVolumetric = false; h.affectSpecular = false; h.applyRangeAttenuation = true; h.fadeDistance = 6; Set();
        }
        void Set() { l.color = colour; l.range = reach; l.lightUnit = UnityEngine.Rendering.LightUnit.Candela; l.intensity = lumen / (4 * Mathf.PI) * near; }
        /// Something held right up to the eye must not glare: the closer it is, the less there is.
        void LateUpdate() { if (!l) return; float d = Physics.Raycast(p.cam.transform.position, p.cam.transform.forward, out var h, reach, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.distance : reach; float want = p.Locked && p.cam.transform.position.y - transform.position.y < 1.3f ? 0 : Mathf.Lerp(.15f, 1, Mathf.Clamp01(d / reach)); near = Mathf.Lerp(near, want, 1 - Mathf.Exp(-9 * Time.deltaTime)); Set(); }
    }
}
