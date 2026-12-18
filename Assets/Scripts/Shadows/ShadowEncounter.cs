using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    public enum Encounter { Nothing, Whisper, Silence, Distort, Seize, Rush, FalseReading, Rearrange, Blackout, Expel }

    /// What happens when a shadow reaches Claire. No damage, no health: her senses, her control, the place itself, and her place in it.
    public static class ShadowEncounter
    {
        public static bool Running { get; private set; }
        public static float LastExpel = -999;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { Running = false; LastExpel = -999; }
        public static void Abort() { Running = false; var pc = PlayerController.I; if (pc) { pc.Frozen = false; pc.LookGain = 1; } }

        public static void Run(Encounter e, Shadow s) { var h = ShadowHaunt.I; if (!h || Running) return; h.StartCoroutine(Go(e, s)); }

        static IEnumerator Go(Encounter e, Shadow s)
        {
            Running = true; var h = ShadowHaunt.I; Debug.Log("[Shadows] " + e + (s ? " by " + s.State : ""));
            try
            {
                switch (e)
                {
                    case Encounter.Nothing: Nothing(s); h.dread += .04f; break;
                    case Encounter.Whisper: Whisper(s); h.dread += .08f; break;
                    case Encounter.Silence: yield return Silence(s); h.dread += .1f; break;
                    case Encounter.Distort: yield return Distort(s); h.dread += .12f; break;
                    case Encounter.Seize: yield return Seize(s); h.dread += .15f; break;
                    case Encounter.Rush: yield return Rush(s); h.dread += .15f; break;
                    case Encounter.FalseReading: FalseReading(s); h.dread += .06f; break;
                    case Encounter.Rearrange: Rearrange(h, s, false); h.dread += .05f; break;
                    case Encounter.Blackout: yield return Blackout(h, s, false); h.dread += .2f; break;
                    case Encounter.Expel: yield return Blackout(h, s, true); break;
                }
                h.dread = Mathf.Clamp01(h.dread);
            }
            finally { Running = false; }
        }

        static Transform Eye => ShadowHaunt.Eye;
        static Shadow Any(Shadow s) { if (s) return s; var h = ShadowHaunt.I; foreach (var x in h.shadows) if (x && x.mode == Shadow.Mode.Hidden) return x; return h.shadows.Count > 0 ? h.shadows[Random.Range(0, h.shadows.Count)] : h.Spawn(Personality.Watcher); }

        static void Nothing(Shadow s) { s = Any(s); if (s && !s.Beside(Random.Range(0, 3))) s.Beside(2); }

        static void Whisper(Shadow s)
        {
            int side = Random.value < .5f ? -1 : 1; var p = Eye.position + Eye.right * side * .32f - Eye.forward * .1f; float r = Random.value;
            Sound.I.Play(r < .22f ? "vo_shadow_claire" : r < .34f ? "vo_shadow_who" : "shadow_whisper_ear", p);
            if (s && s.Shown && !s.Seen) s.Hide(Random.Range(6f, 20f)); if (Detector.I && Random.value < .3f) Detector.I.Ghost(Detector.GhostKind.OnYou, 1.6f);
        }

        static IEnumerator Silence(Shadow s)
        {
            foreach (var g in new[] { SoundGroup.Ambience, SoundGroup.Effects, SoundGroup.Music }) Sound.I.Duck(g, 0, 0);
            var ring = Sound.I.Loop("silence_ring", Eye.position, 1.2f); if (Perception.I) Perception.I.Pulse(Sense.Tunnel, .35f, .2f, 5, 2.5f);
            s = Any(s); if (s && Random.value < .5f) s.Beside(2);
            yield return new WaitForSeconds(Random.Range(1.5f, 2.6f)); if (Random.value < .4f) Look.Say("vo_claire_so_quiet");
            yield return new WaitForSeconds(Random.Range(1.8f, 3f)); if (Random.value < .5f) Sound.I.Play("shadow_whisper_ear", Eye.position - Eye.forward * .3f + Eye.right * (Random.value < .5f ? .25f : -.25f));
            yield return new WaitForSeconds(Random.Range(1.5f, 3f));
            foreach (var g in new[] { SoundGroup.Ambience, SoundGroup.Effects, SoundGroup.Music }) Sound.I.Duck(g, 1, 2.8f); ring?.Stop(3);
        }

        static IEnumerator Distort(Shadow s)
        {
            var P = Perception.I; if (P) { P.Pulse(Sense.Distort, .9f, .4f, 2.6f, 3); P.Pulse(Sense.Aberration, .8f, .3f, 2.4f, 3); P.Pulse(Sense.Desaturate, .85f, .5f, 3, 3); P.Pulse(Sense.Sway, .7f, .6f, 2.5f, 2.5f); P.Pulse(Sense.Blur, .3f, .4f, 1.6f, 2); }
            for (int i = 0; i < 3; i++) { float a = Random.Range(0, Mathf.PI * 2); Sound.I.Play(i == 0 ? "shadow_whispers_many" : "shadow_joint", Eye.position + new Vector3(Mathf.Cos(a), Random.Range(-.3f, 1.2f), Mathf.Sin(a)) * 2, .9f, i * .7f); }
            if (Detector.I) Detector.I.Ghost(Detector.GhostKind.Swarm, 4.5f); if (s && s.Shown && !s.Seen) s.Hide(Random.Range(10f, 25f));
            yield return new WaitForSeconds(5);
        }

        /// Brief loss of control: the head is turned for her, toward it, or away from it towards something behind.
        static IEnumerator Seize(Shadow s)
        {
            var pc = PlayerController.I; s = Any(s); Vector3 target = Eye.position + Eye.forward * 3; var f = Eye.forward; f.y = 0; f.Normalize();
            if (s && Random.value < .6f)
            {
                var dir = Quaternion.Euler(0, Random.value < .5f ? -75 : 75, 0) * f; var p = ShadowHaunt.Feet + dir * Random.Range(2.2f, 3.2f);
                if (Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var g, 4, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(Eye.position, g.point + Vector3.up * 1.4f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) { s.Statue(g.point, ShadowHaunt.Feet - g.point); target = s.Head; }
                else if (s.Beside(2)) target = s.Head;
            }
            else { if (s) s.Beside(2); target = Eye.position - f * 3 + Vector3.up * .1f; }
            pc.Frozen = true; pc.LookGain = .05f; Sound.I.Play("shadow_breath", Eye.position - f * .5f, 1);
            if (Perception.I) { Perception.I.Pulse(Sense.Tunnel, .75f, .4f, 2.4f, 1.5f); Perception.I.Pulse(Sense.Shake, .3f, .2f, 2.4f, 1); }
            for (float t = 0; t < 2.9f; t += Time.deltaTime) { if (!pc) yield break; pc.Steer(target, 2.4f); yield return null; }
            pc.Frozen = false; pc.LookGain = 1;
        }

        static IEnumerator Rush(Shadow s)
        {
            s = Any(s); if (!s) yield break; s.Rush(); float t0 = Time.time; while (s && s.mode == Shadow.Mode.Rush && Time.time - t0 < 4.5f) yield return null;
            var P = Perception.I; if (P) { P.Pulse(Sense.Shake, .7f, .04f, .25f, .8f); P.Pulse(Sense.Dark, .45f, .05f, .1f, .9f); P.Pulse(Sense.Aberration, .7f, .05f, .2f, 1); }
            Sound.I.Play("shadow_dissolve", Eye.position + Eye.forward * .3f); if (Detector.I) Detector.I.Ghost(Detector.GhostKind.Static, 1.2f);
        }

        static void FalseReading(Shadow s)
        {
            if (!Detector.I) { Whisper(s); return; }
            var k = (Detector.GhostKind)Random.Range(0, 5); Detector.I.Ghost(k, Random.Range(4f, 7.5f)); if (s && s.Shown && !s.Seen && Random.value < .4f) s.Hide(Random.Range(8f, 20f));
        }

        /// Changes she will notice later: marks where it held, footprints across the ceiling, a lamp gone dark, a door that moved,
        /// and something standing where she stood. Nothing changes where she is looking, unless she cannot see at all.
        public static void Rearrange(ShadowHaunt h, Shadow s, bool blind)
        {
            var kit = ShadowKit.I; var feet = ShadowHaunt.Feet; bool Unseen(Vector3 p) => blind || !ShadowHaunt.InView(p, .15f);
            if (kit && kit.soot) for (int k = 0; k < 2; k++) { int i = h.Pick(l => (l.kind == LurkKind.Ceiling ? -99 : 0) + l.dark - Mathf.Abs(Vector3.Distance(l.pos, feet) - 5) * .3f - (Unseen(l.pos) ? 0 : 99)); if (i >= 0) Decal(kit.soot, h.lurks[i].pos, -h.lurks[i].normal, .5f, .7f, Random.Range(0, 360f)); }
            if (kit && kit.footprints)
            {
                int i = h.Pick(l => (l.kind == LurkKind.Ceiling ? 1 : -99) - Mathf.Abs(Vector3.Distance(l.pos, feet) - 4) * .3f - (Unseen(l.pos) ? 0 : 99));
                if (i >= 0) { var a = h.lurks[i].pos; var to = feet - a; to.y = 0; for (int k = 0; k < 3; k++) { var p = a + to.normalized * k * 2.4f; if (Physics.Raycast(p - Vector3.up * .3f, Vector3.up, out var c, 1.5f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) && Unseen(c.point)) Decal(kit.footprints, c.point, Vector3.up, .8f, 2.6f, Vector3.SignedAngle(Vector3.forward, to, Vector3.up)); } }
            }
            var lamps = Object.FindObjectsByType<Lamp>(FindObjectsSortMode.None); for (int i = lamps.Length - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (lamps[i], lamps[j]) = (lamps[j], lamps[i]); }
            foreach (var l in lamps) if (Vector3.Distance(l.transform.position, feet) < 14 && Unseen(l.transform.position) && l.enabled) { Darken(l); break; }
            if (Random.value < .5f) foreach (var d in Object.FindObjectsByType<Door>(FindObjectsSortMode.None)) if (!d.locked && !d.travels && d.leaf && Vector3.Distance(d.transform.position, feet) is > 5 and < 14 && Unseen(d.transform.position + Vector3.up)) { d.SetOpen(!d.open, 4); break; }
            if (s && h.PlaceHeld.x < 1e6f && Unseen(h.PlaceHeld + Vector3.up * 1.2f) && Vector3.Distance(h.PlaceHeld, feet) > 4) s.Statue(h.PlaceHeld, feet - h.PlaceHeld);
        }
        static void Darken(Lamp l)
        {
            l.enabled = false; foreach (var x in l.lights) if (x) x.enabled = false;
            if (l.glow) { var b = new MaterialPropertyBlock(); l.glow.GetPropertyBlock(b, l.glowSlot); b.SetVector("_EmissiveColor", Vector4.zero); l.glow.SetPropertyBlock(b, l.glowSlot); }
        }
        static void Decal(Material m, Vector3 at, Vector3 into, float w, float hgt, float roll)
        {
            var g = new GameObject("mark"); g.transform.SetParent(ShadowHaunt.I.transform, true); g.transform.position = at; g.transform.rotation = Quaternion.LookRotation(into, Mathf.Abs(into.y) > .9f ? Vector3.forward : Vector3.up) * Quaternion.Euler(0, 0, roll);
            var d = g.AddComponent<DecalProjector>(); d.material = m; d.size = new Vector3(w, hgt, .3f); d.pivot = Vector3.zero; d.fadeFactor = .9f; d.drawDistance = 40;
        }

        /// Black, and then somewhere else, and the place is not quite as it was. In the worst case, back to the Hall.
        static IEnumerator Blackout(ShadowHaunt h, Shadow s, bool expel)
        {
            var pc = PlayerController.I; var ui = Game.I.UI; pc.Locked = true;
            Sound.I.Play("blackout_hit", Eye.position); Sound.I.FadeWorld(0, .15f); if (Perception.I) Perception.I.Pulse(Sense.Shake, .8f, .02f, .2f, .4f);
            yield return ui.Fade(1, .12f);
            if (expel) { ShadowEncounter.LastExpel = Time.time; yield return new WaitForSecondsRealtime(1.6f); Game.I.ReturnToHall(); yield break; }
            yield return new WaitForSeconds(1.1f); Sound.I.Play("breath_panic", Eye.position, .8f);
            Rearrange(h, Any(s), true);
            var feet = ShadowHaunt.Feet;
            if (h.Ground(g => { float d = Vector3.Distance(g, feet); return (d < 5 || d > 24 ? -60 : 0) + h.DarkAt(g) * 2; }, out var wake))
            { var dir = feet - wake; pc.Place(wake + Vector3.up * .03f, Random.value < .5f ? Random.Range(0, 360f) : Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z) + Vector3.forward * .001f).eulerAngles.y); }
            yield return null;
            // they are standing round her when she opens her eyes, and they will not be when she looks again
            int want = Random.Range(2, 5), placed = 0; var all = new List<Shadow>(h.shadows);
            for (int i = 0; i < 20 && placed < want; i++)
            {
                Shadow x = placed < all.Count ? all[placed] : h.Spawn(Personality.Watcher); if (!x) break; float a = Random.Range(0, 360f); var p = ShadowHaunt.Feet + Quaternion.Euler(0, a, 0) * Vector3.forward * Random.Range(2.6f, 5.5f);
                if (Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var g, 4, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(ShadowHaunt.Feet + Vector3.up * 1.4f, g.point + Vector3.up * 1.4f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) { x.Statue(g.point, ShadowHaunt.Feet - g.point); placed++; }
            }
            yield return new WaitForSeconds(Random.Range(1.6f, 3f));
            Sound.I.FadeWorld(1, 4); if (Perception.I) { Perception.I.Pulse(Sense.Blur, .8f, 0, 1.8f, 3); Perception.I.Pulse(Sense.Dark, .5f, 0, 1.2f, 3.5f); }
            pc.Locked = false; yield return ui.Fade(0, 2.6f);
            if (Random.value < .55f) Look.Say("vo_claire_where_am_i", .6f);
        }
    }
}
