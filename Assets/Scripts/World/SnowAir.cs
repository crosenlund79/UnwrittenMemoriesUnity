using UnityEngine;

namespace UnwrittenMemories
{
    /// Sparse snow around whoever is looking, none of it indoors, and none so near the eye that it would catch her own faint light.
    [RequireComponent(typeof(ParticleSystem))]
    public class SnowAir : MonoBehaviour
    {
        public Bounds[] dry; ParticleSystem s; ParticleSystem.Particle[] p;
        public void Shift(Vector3 d) { for (int i = 0; i < dry.Length; i++) dry[i].center += d; }
        void Awake() { s = GetComponent<ParticleSystem>(); p = new ParticleSystem.Particle[s.main.maxParticles]; }
        void LateUpdate()
        {
            var c = Camera.main; if (!c) return; transform.position = c.transform.position; int n = s.GetParticles(p); bool any = false;
            for (int i = 0; i < n; i++) { var q = p[i].position; if ((q - transform.position).sqrMagnitude < .85f) { p[i].remainingLifetime = -1; any = true; continue; } foreach (var b in dry) if (b.Contains(q)) { p[i].remainingLifetime = -1; any = true; break; } } if (any) s.SetParticles(p, n);
        }
    }
}
