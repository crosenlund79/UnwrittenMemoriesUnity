using UnityEngine;

namespace UnwrittenMemories
{
    /// A light with its glowing mesh. Character: steady, tired (slow sag) or failing (fluorescent dropouts with ticks).
    public class Lamp : Interactable
    {
        public enum Character { Steady, Tired, Failing }
        public Light[] lights; public Renderer glow; public int glowSlot; public Character character; public bool switchable; public float seed;
        public string hum; float[] full; Color emission; MaterialPropertyBlock mpb; LoopHandle loop; float level = 1, target = 1, nextEvent; bool on = true;
        static readonly int Em = Shader.PropertyToID("_EmissiveColor");
        public override bool Available => enabled && switchable;

        void Start()
        {
            prompt = "Light"; full = new float[lights.Length]; for (int i = 0; i < lights.Length; i++) full[i] = lights[i].intensity;
            if (glow) { mpb = new MaterialPropertyBlock(); emission = glow.sharedMaterials[glowSlot].GetColor(Em); }
            if (!string.IsNullOrEmpty(hum)) loop = Sound.I.Loop(hum, transform.position, 1); nextEvent = Time.time + 2 + seed % 5;
        }
        void OnDisable() { loop?.Stop(0); loop = null; }
        public override void Use() { on = !on; Sound.I.Play("switch", transform.position); }
        public void Dip(float seconds) { target = .05f; nextEvent = Time.time + seconds; }
        void Update()
        {
            float t = Time.time + seed;
            if (character == Character.Failing)
            {
                if (Time.time >= nextEvent)
                {
                    if (target > .5f) { target = Random.Range(0, .35f); nextEvent = Time.time + Random.Range(.04f, .18f); if (Random.value < .5f) Sound.I.Play("tube_tick", transform.position, .6f); }
                    else { target = 1; nextEvent = Time.time + (Random.value < .55f ? Random.Range(.05f, .3f) : Random.Range(3, 11)); }
                }
                level = Mathf.MoveTowards(level, target, Time.deltaTime * 26);
            }
            else { if (target < 1 && Time.time >= nextEvent) target = 1; float sag = character == Character.Tired ? .88f + .12f * Mathf.PerlinNoise(t * .6f, 3) - .06f * Mathf.PerlinNoise(t * 7, 9) : 1; level = Mathf.MoveTowards(level, target * sag, Time.deltaTime * 5); }
            float k = on ? level : 0; for (int i = 0; i < lights.Length; i++) { lights[i].intensity = full[i] * k; lights[i].enabled = k > .01f; }
            if (glow) { glow.GetPropertyBlock(mpb, glowSlot); mpb.SetVector(Em, (Vector4)emission * k); glow.SetPropertyBlock(mpb, glowSlot); } if (loop != null) loop.Volume = on ? .35f + .65f * level : 0;
        }
    }
}
