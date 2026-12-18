using UnityEngine;

namespace UnwrittenMemories
{
    public enum Personality { Watcher, Stalker, Mimic, Intruder, Hunter }
    public enum LurkKind { Wall, Ceiling, Corner, Floor }

    /// A place a shadow can hold: a point on a surface, the surface's normal, and how dark it is there (0 lit .. 1 black).
    public struct Lurk { public Vector3 pos, normal, floor; public LurkKind kind; public float dark, lux; }

    /// Everything the Shadows of Death and the detector need from the asset side. Made by ShadowKitBuilder; lives in Resources.
    public class ShadowKit : ScriptableObject
    {
        public GameObject[] bodies = new GameObject[0];
        public Material grain, soot, footprints, skin;
        public Material deviceBody, deviceRubber, deviceMetal, deviceScreen, deviceLed, deviceGlass;
        static ShadowKit kit; static bool looked;
        public static ShadowKit I { get { if (!looked) { looked = true; kit = Resources.Load<ShadowKit>("ShadowKit"); if (!kit) Debug.LogWarning("ShadowKit missing: Unwritten Memories > Build > Shadows of Death > Kit"); } return kit; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { kit = null; looked = false; }
    }

    /// Where the shadows live. A site is a few boxes of a scene, a few points known to be inside it (the sampler grows outwards from
    /// them), who lives there, and in which modes. New memory environments only need an entry here.
    public static class ShadowSites
    {
        public class Site { public Bounds[] regions; public Vector3[] seeds; public Personality[] population; public bool outdoors, story = true; public float firstDelay = 25; }
        const float NaN = float.NaN;   // a seed with NaN height is dropped onto the ground
        public static Site For(EnvironmentId id) => id switch
        {
            EnvironmentId.Hall => new Site
            {
                regions = new[] { new Bounds(new Vector3(0, 1.8f, 9), new Vector3(3.2f, 3.9f, 18.4f)), new Bounds(new Vector3(0, 2, 22), new Vector3(8.2f, 4.2f, 8.2f)), new Bounds(new Vector3(13, 1.8f, 22), new Vector3(18.4f, 3.9f, 3.4f)) },
                seeds = new[] { new Vector3(0, 1.4f, 2), new Vector3(0, 1.4f, 10), new Vector3(0, 1.4f, 16), new Vector3(0, 1.6f, 22), new Vector3(-2.5f, 1.6f, 24), new Vector3(8, 1.4f, 22), new Vector3(16, 1.4f, 22) },
                population = new[] { Personality.Watcher, Personality.Stalker, Personality.Mimic, Personality.Intruder }, firstDelay = 30
            },
            EnvironmentId.Woodland => new Site
            {
                regions = new[] { new Bounds(new Vector3(0, 6, 3), new Vector3(74, 18, 74)) }, outdoors = true, story = false,
                seeds = new[] { new Vector3(-1.5f, 4.05f, 2.6f), new Vector3(0, NaN, -9), new Vector3(13, NaN, 4), new Vector3(-13, NaN, 4), new Vector3(0, NaN, 17), new Vector3(16, NaN, 18), new Vector3(-16, NaN, -12) },
                population = new[] { Personality.Watcher, Personality.Stalker, Personality.Hunter, Personality.Intruder }, firstDelay = 20
            },
            EnvironmentId.HospitalRoom => new Site
            {
                regions = new[] { new Bounds(new Vector3(1.2f, 1.6f, 3), new Vector3(9.4f, 4.4f, 8.6f)) }, story = false,
                seeds = new[] { new Vector3(1.55f, 1.4f, .75f), new Vector3(0, 1.4f, 3) }, population = new[] { Personality.Mimic, Personality.Intruder }, firstDelay = 25
            },
            EnvironmentId.ShadowLab => new Site
            {
                regions = new[] { new Bounds(new Vector3(3, 1.6f, 3), new Vector3(6.4f, 3.4f, 6.4f)), new Bounds(new Vector3(3.1f, 1.8f, 14.1f), new Vector3(2.6f, 3.8f, 16.4f)), new Bounds(new Vector3(4, 3.6f, 27.1f), new Vector3(14.4f, 7.4f, 10.4f)), new Bounds(new Vector3(13.1f, 1.4f, 28), new Vector3(4.2f, 2.9f, 4.4f)) },
                seeds = new[] { new Vector3(3, 1.4f, 3), new Vector3(3.1f, 1.4f, 10), new Vector3(3.1f, 1.4f, 18), new Vector3(4, 1.5f, 27), new Vector3(0, 4, 29), new Vector3(13, 1.3f, 28) },
                population = new[] { Personality.Watcher, Personality.Stalker, Personality.Mimic }, firstDelay = 12
            },
            _ => null
        };
    }
}
