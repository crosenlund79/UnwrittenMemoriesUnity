using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// A light, its glowing shade and its soft bounce. Two people may disagree about whether it is lit:
    /// Lit is what Claire sees; FamilyLit is what Daniel believes. Switches normally change both.
    public class Lamp : MonoBehaviour
    {
        public enum Character { Steady, Tired, Fire }
        public Light[] lights; public Renderer[] glow; public Character character; public bool startsOn = true; public string hum; public float seed;
        public bool Lit { get; private set; } public bool FamilyLit { get; private set; }
        float[] full; Color[] emission; MaterialPropertyBlock mpb; LoopHandle loop; float level, flare; HDAdditionalLightData[] hd; bool ready;
        static readonly int Em = Shader.PropertyToID("_EmissiveColor");

        void Awake()
        {
            full = new float[lights.Length]; hd = new HDAdditionalLightData[lights.Length]; for (int i = 0; i < lights.Length; i++) { full[i] = lights[i].intensity; hd[i] = lights[i].GetComponent<HDAdditionalLightData>(); }
            mpb = new(); emission = new Color[glow.Length]; for (int i = 0; i < glow.Length; i++) emission[i] = glow[i].sharedMaterial.GetColor(Em); Lit = FamilyLit = startsOn; level = Lit ? 1 : 0; ready = true; Show();
        }
        void OnEnable() => Door.Moved += Redraw;
        void OnDisable() { Door.Moved -= Redraw; loop?.Stop(0); loop = null; }
        void Redraw(Vector3 at) { if (level < .01f) return; for (int i = 0; i < lights.Length; i++) if (hd[i] && lights[i].shadows != LightShadows.None && hd[i].shadowUpdateMode == ShadowUpdateMode.OnDemand && (lights[i].transform.position - at).sqrMagnitude < 90) hd[i].RequestShadowMapRendering(); }

        public void Set(bool claire, bool family) { Lit = claire; FamilyLit = family; }
        public void Snap(bool on) { Lit = FamilyLit = on; level = on ? 1 : 0; if (ready) Show(); }
        /// A fresh log, a surge: brighter for a while.
        public void Flare(float k) => flare = k;

        void Update()
        {
            float t = Time.time + seed * 17, k = 1; if (character == Character.Tired) k = .9f + .1f * Mathf.PerlinNoise(t * .6f, 3) - .05f * Mathf.PerlinNoise(t * 7, 9);
            else if (character == Character.Fire) k = .55f + .35f * Mathf.PerlinNoise(t * 1.7f, 3) + .22f * Mathf.PerlinNoise(t * 5.3f, 9) + flare;
            flare = Mathf.MoveTowards(flare, 0, Time.deltaTime * .05f); float was = level; level = Mathf.MoveTowards(level, Lit ? 1 : 0, Time.deltaTime * (Lit ? 9 : 14)); if (level > 0 || was > 0) Show(k);
            if (!string.IsNullOrEmpty(hum)) { if (Lit && loop == null && !Game.I.Busy) loop = Sound.I.Loop(hum, transform.position, 1); if (loop != null) loop.Volume = level; }
        }
        void Show(float k = 1)
        {
            float v = level * k; for (int i = 0; i < lights.Length; i++) { lights[i].intensity = full[i] * v; lights[i].enabled = v > .004f; }
            for (int i = 0; i < glow.Length; i++) { glow[i].GetPropertyBlock(mpb); mpb.SetVector(Em, (Vector4)emission[i] * v); glow[i].SetPropertyBlock(mpb); }
        }
    }
}
