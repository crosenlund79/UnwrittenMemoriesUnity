using UnityEngine;

namespace UnwrittenMemories
{
    /// Sparse snow around whoever is looking, and none of it indoors.
    [RequireComponent(typeof(ParticleSystem))]
    public class SnowAir : MonoBehaviour
    {
        public Bounds[] dry; ParticleSystem s; ParticleSystem.Particle[] p;
        void Awake() { s = GetComponent<ParticleSystem>(); p = new ParticleSystem.Particle[s.main.maxParticles]; }
        void LateUpdate()
        {
            var c = Camera.main; if (!c) return; transform.position = c.transform.position; int n = s.GetParticles(p); bool any = false;
            for (int i = 0; i < n; i++) { var q = p[i].position; foreach (var b in dry) if (b.Contains(q)) { p[i].remainingLifetime = -1; any = true; break; } } if (any) s.SetParticles(p, n);
        }
    }
}
