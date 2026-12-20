using UnityEngine;

namespace UnwrittenMemories
{
    /// One slow breath drives the sky, the green on the snow and the green in the air, so the light on the ground belongs to the light above it.
    [ExecuteAlways]
    public class Aurora : MonoBehaviour
    {
        public Light cast; public float lux = .04f, quiet = .45f; static readonly int Id = Shader.PropertyToID("_UMAurora"); public float Level { get; private set; } = 1;
        void Update()
        {
            float t = Application.isPlaying ? Time.time : 40, n = Mathf.PerlinNoise(t * .021f, 4.7f), f = Mathf.PerlinNoise(t * .13f, 1.3f); Level = quiet + (1 - quiet) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.2f, .8f, n)) + (f - .5f) * .14f;
            Shader.SetGlobalVector(Id, new Vector4(t, Level, 0, 0)); if (!cast) return; cast.intensity = lux * Level; cast.transform.rotation = Quaternion.Euler(58 + 5 * Mathf.Sin(t * .017f), 158 + 16 * Mathf.Sin(t * .011f), 0);
        }
    }
}
