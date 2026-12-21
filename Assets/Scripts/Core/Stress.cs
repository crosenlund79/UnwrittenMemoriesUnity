using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// How frightened Claire is, 0 to 1. Not a meter and never shown as one: it narrows the edges of her sight a little, and some things only happen when it is high.
    /// Frights raise it at once; it settles slowly towards what the surroundings justify (the depth of the forest, the dark). It never kills anyone.
    public class Stress : MonoBehaviour
    {
        public static Stress I { get; private set; }
        public float Value { get; private set; }
        /// Developer tools: hold it at a value for a look; below zero, it lives again.
        public float Held { get; set; } = -1;
        float lastFright = -999; Volume vol; VolumeProfile p; Vignette vig; LensDistortion lens; ColorAdjustments col; FilmGrain grain;
        public float SinceFright => Time.time - lastFright;

        void Awake()
        {
            I = this; p = ScriptableObject.CreateInstance<VolumeProfile>(); vol = gameObject.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 60; vol.sharedProfile = p; vol.weight = 0;
            vig = p.Add<Vignette>(); vig.intensity.Override(.43f); vig.smoothness.Override(.72f); vig.color.Override(new Color(.01f, .012f, .012f));
            lens = p.Add<LensDistortion>(); lens.intensity.Override(0); lens.scale.Override(1);
            col = p.Add<ColorAdjustments>(); col.saturation.Override(-38); col.contrast.Override(18);
            grain = p.Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin2); grain.intensity.Override(.34f); grain.response.Override(.75f);
        }
        /// A fright. Larger ones also make the next one easier.
        public void Add(float k) { Value = Mathf.Clamp01(Value + k * (1 - Value * .35f)); lastFright = Time.time; }

        void Update()
        {
            bool story = Game.I.Mode == PlayMode.Story && PlayerController.I && !Game.I.Busy; float dt = Time.deltaTime;
            if (Held >= 0) Value = Held;
            else if (story)
            {
                var ev = Game.I.Property ? Game.I.Property.evening : null; float floor = ev ? ev.forest.Depth * .55f + (ev.forest.refusals >= ev.forest.presses ? .3f : 0) : 0;
                float rate = Value > floor ? (SinceFright < 12 ? .004f : .011f) : .05f; Value = Mathf.MoveTowards(Value, floor, rate * dt);
            }
            else Value = Mathf.MoveTowards(Value, 0, dt * .5f);
            float m = GraphicsOptions.I ? GraphicsOptions.I.Data.cameraMotion : 1, w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.18f, .95f, Value));
            vol.weight = story ? w : 0; lens.intensity.value = -(.05f + .045f * Mathf.Sin(Time.time * 1.7f)) * w * m;   // the room breathes in a little at the edges, slowly
        }
    }
}
