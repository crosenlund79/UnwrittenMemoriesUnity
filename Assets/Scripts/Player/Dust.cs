using UnityEngine;

namespace UnwrittenMemories
{
    /// Fine dust in the air round Claire's head, indoors. Lit like everything else, so it shows in lamplight and disappears in the dark.
    public class Dust : MonoBehaviour
    {
        public Material material; ParticleSystem ps; ParticleSystem.EmissionModule em; PlayerController p;
        void Start()
        {
            p = GetComponent<PlayerController>(); if (!material) return; var g = new GameObject("dust in the air"); g.transform.SetParent(p.cam.transform, false); ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main; m.loop = true; m.prewarm = true; m.startLifetime = new ParticleSystem.MinMaxCurve(9, 16); m.startSpeed = 0; m.startSize = new ParticleSystem.MinMaxCurve(.0025f, .0065f); m.maxParticles = 500; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = -.0004f; m.playOnAwake = true;
            em = ps.emission; em.rateOverTime = 34; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(4.5f, 2.6f, 4.5f); sh.position = new Vector3(0, -.2f, 1.6f);
            var n = ps.noise; n.enabled = true; n.strength = .035f; n.frequency = .22f; n.scrollSpeed = .05f; n.quality = ParticleSystemNoiseQuality.Medium;
            var c = ps.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(1, .8f), new GradientAlphaKey(0, 1) }); c.color = gr;
            var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = material; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = true; r.maxParticleSize = .004f; ps.Play();
        }
        /// Out of doors the snow takes over; indoors the dust.
        void Update() { if (!ps) return; bool inside = House.I && House.I.Claire != House.Outside; em.rateOverTime = inside ? 34 : 0; }
    }
}
