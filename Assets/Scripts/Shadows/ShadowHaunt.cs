using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    /// The presence in one environment. Finds where shadows can hold (walls, ceilings, corners) by sampling the free space outwards
    /// from a few seed points, keeps a running estimate of how dark each place is, paces the shadows through calm and dread, remembers
    /// where Claire felt safe, and decides what happens when one of them reaches her. Works in any scene: see ShadowSites.
    public class ShadowHaunt : MonoBehaviour
    {
        public static ShadowHaunt I { get; private set; }
        public static bool Enabled = true;
        public const int Mask = ~((1 << 2) | (1 << 31));    // shadows, the player and mirror-only figures are on these layers

        public enum Phase { Calm, Stir, Peak, Ebb }
        public ShadowSites.Site site; public EnvironmentId env;
        public readonly List<Lurk> lurks = new(); public readonly List<Vector3> open = new(), ground = new(); public readonly List<Shadow> shadows = new();
        public readonly List<Vector3> safe = new();
        public float dread; public Phase phase = Phase.Calm; public bool frozen; public bool Ready { get; private set; }
        public float Aggression => phase switch { Phase.Calm => .2f, Phase.Stir => .55f, Phase.Peak => 1, _ => .08f };
        float phaseEnd, nextEncounter, lightsAt, clairStill, sprint; Vector3 stillAt; int darkCursor; Light[] lights = new Light[0]; LoopHandle presence; readonly Queue<Encounter> recent = new();
        public Encounter? LastEncounter;

        // ---- Claire, as the shadows see her
        public static Transform Eye => Look.Cam;
        public static Vector3 Feet => PlayerController.I ? PlayerController.I.transform.position : Vector3.zero;
        public bool Sprinting => sprint > .6f; public float ClaireLux { get; private set; }
        public Vector3 PlaceHeld { get; private set; } = Vector3.positiveInfinity;   // where she stood twenty seconds ago
        readonly Queue<(float t, Vector3 p)> trail = new();

        /// Called when an environment is entered. Starts a haunt where the site table says one belongs.
        public static void Inhabit(EnvironmentRoot e)
        {
            if (I) Destroy(I.gameObject); if (!Enabled || !e || !Game.I) return;
            var s = ShadowSites.For(e.id); if (s == null || Game.I.Mode == PlayMode.Story && !s.story) return;
            var g = new GameObject("Shadows of Death"); var h = g.AddComponent<ShadowHaunt>(); h.site = s; h.env = e.id;
        }
        public static void Stop() { if (I) Destroy(I.gameObject); }

        void Awake() { I = this; ShadowEncounter.Abort(); ShadowConsole.Ensure(); }
        void OnDestroy() { if (I == this) { I = null; ShadowEncounter.Abort(); } presence?.Stop(.5f); if (Detector.I) Detector.I.Contacts.Clear(); }

        IEnumerator Start()
        {
            while (!Look.Ready) yield return null; yield return new WaitForSeconds(.5f);
            Sample(); lights = FindObjectsByType<Light>(FindObjectsSortMode.None); for (int i = 0; i < lurks.Count; i++) Darkness(i); Rank();
            Ready = true; Detector.Ensure(); safe.Add(Feet); SetPhase(Phase.Calm); nextEncounter = Time.time + 30;
            Debug.Log($"[Shadows] {env}: {lurks.Count} places to hold, {open.Count} free points");
            yield return new WaitForSeconds(site.firstDelay * Random.Range(.6f, 1.2f));
            foreach (var p in site.population) { Spawn(p); yield return new WaitForSeconds(Random.Range(4f, 14f)); }
        }

        public Shadow Spawn(Personality p, bool inView = false)
        {
            var kit = ShadowKit.I; if (!kit || kit.bodies.Length == 0) return null;
            var g = Instantiate(kit.bodies[Random.Range(0, kit.bodies.Length)]); g.name = "Shadow (" + p + ")"; g.transform.SetParent(transform, true);
            var s = g.GetComponent<Shadow>(); s.personality = s.nature = p; shadows.Add(s); s.Begin(inView); return s;
        }
        public void Remove(Shadow s) { shadows.Remove(s); if (s) Destroy(s.gameObject); }

        // ---------------------------------------------------------------- the space
        bool Inside(Vector3 p, float grow = 0) { foreach (var b in site.regions) { var x = b; x.Expand(grow); if (x.Contains(p)) return true; } return false; }
        void Sample()
        {
            var rng = new System.Random(1234 + (int)env); float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            foreach (var s0 in site.seeds)
            {
                var s = s0; if (float.IsNaN(s.y)) { if (!Physics.Raycast(new Vector3(s.x, 200, s.z), Vector3.down, out var h, 400, Mask, QueryTriggerInteraction.Ignore)) continue; s = h.point + Vector3.up * 1.3f; }
                if (!Physics.CheckSphere(s, .1f, Mask, QueryTriggerInteraction.Ignore)) { open.Add(s); if (Physics.Raycast(s, Vector3.down, out var f, 4, Mask, QueryTriggerInteraction.Ignore)) ground.Add(f.point); }
            }
            if (open.Count == 0) return; int want = site.outdoors ? 260 : 200;
            for (int it = 0; it < 6000 && open.Count < want; it++)
            {
                var o = open[rng.Next(open.Count)]; float a = R(0, Mathf.PI * 2); var d = new Vector3(Mathf.Cos(a), R(-.25f, .25f), Mathf.Sin(a)).normalized; float step = R(1, site.outdoors ? 6 : 3.5f);
                if (Physics.SphereCast(o, .18f, d, out var hit, step, Mask, QueryTriggerInteraction.Ignore)) step = hit.distance - .3f; if (step < .7f) continue;
                var p = o + d * step; if (!Physics.Raycast(p + Vector3.up * .5f, Vector3.down, out var fl, 6, Mask, QueryTriggerInteraction.Ignore)) continue;
                if (site.outdoors && fl.point.y < .3f) continue;                                         // the lake
                float hgt = p.y - fl.point.y; if (hgt < .5f || hgt > 2.6f) p.y = fl.point.y + R(.8f, 1.9f);
                if (!Inside(p) || Physics.CheckSphere(p, .14f, Mask, QueryTriggerInteraction.Ignore) || Physics.Linecast(o, p, Mask, QueryTriggerInteraction.Ignore)) continue;
                bool near = false; foreach (var q in open) if ((q - p).sqrMagnitude < (site.outdoors ? 2.2f : .8f)) { near = true; break; } if (near) continue;
                open.Add(p); ground.Add(fl.point);
            }
            var dirs = new List<Vector3> { Vector3.up, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }; for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4 + .3f; dirs.Add(new Vector3(Mathf.Cos(a), i % 2 == 0 ? .45f : -.2f, Mathf.Sin(a)).normalized); }
            var taken = new HashSet<Vector3Int>();
            foreach (var o in open) foreach (var d in dirs)
            {
                if (!Physics.Raycast(o, d, out var h, site.outdoors ? 7 : 5, Mask, QueryTriggerInteraction.Ignore) || !Inside(h.point, .4f)) continue;
                var n = h.normal; var kind = n.y < -.65f ? LurkKind.Ceiling : n.y > .65f ? LurkKind.Floor : LurkKind.Wall; if (kind == LurkKind.Floor) continue;
                var pos = h.point;
                // a junction nearby: two surfaces meeting is where they like to be
                var t1 = kind == LurkKind.Ceiling ? Vector3.right : Vector3.Cross(n, Vector3.up).normalized; var t2 = kind == LurkKind.Ceiling ? Vector3.forward : Vector3.up;
                foreach (var t in new[] { t1, -t1, t2, -t2 }) if (Physics.Raycast(pos + n * .06f, t, out var j, .9f, Mask, QueryTriggerInteraction.Ignore) && Vector3.Dot(j.normal, n) < .5f) { pos = j.point - t * .14f; if (kind == LurkKind.Wall) kind = LurkKind.Corner; break; }
                var key = Vector3Int.RoundToInt(pos / (site.outdoors ? 1.4f : .7f)); if (!taken.Add(key)) continue;
                var flat = new Vector3(n.x, 0, n.z); flat = flat.sqrMagnitude > .01f ? flat.normalized * .3f : Vector3.zero; var floor = pos; if (Physics.Raycast(pos + n * .3f, Vector3.down, out var g, 8, Mask, QueryTriggerInteraction.Ignore)) floor = g.point + flat;
                lurks.Add(new Lurk { pos = pos, normal = n, kind = kind, floor = floor });
                if (lurks.Count > 420) return;
            }
        }

        /// How much light falls on a point, roughly, in lux: every enabled light, its cone, its range, and whether anything is in the way.
        public float Lux(Vector3 p, Vector3 n)
        {
            float sum = 0; foreach (var l in lights)
            {
                if (!l || !l.isActiveAndEnabled || l.intensity <= 0) continue;
                if (l.type == LightType.Directional) { var d = -l.transform.forward; if (!Physics.Raycast(p + n * .08f, d, 120, Mask, QueryTriggerInteraction.Ignore)) sum += l.intensity * (.25f + .75f * Mathf.Max(0, Vector3.Dot(n, d))); continue; }
                var v = l.transform.position - p; float dist = v.magnitude; if (dist > l.range || dist < .01f) continue; var dir = v / dist;
                if (l.type == LightType.Spot && Vector3.Angle(l.transform.forward, -dir) > l.spotAngle / 2) continue;
                float lx = l.intensity / Mathf.Max(.09f, dist * dist) * (.3f + .7f * Mathf.Max(0, Vector3.Dot(n, dir))) * (1 - Mathf.SmoothStep(.6f, 1, dist / l.range));
                if (Physics.Linecast(p + n * .08f, l.transform.position, Mask, QueryTriggerInteraction.Ignore)) lx *= .06f; sum += lx;
            }
            return sum;
        }
        void Darkness(int i) { var l = lurks[i]; l.lux = Lux(l.pos + l.normal * .1f, l.normal); lurks[i] = l; }
        /// Darkness is relative to the place: the darkest corners of a lit hall are as dark as anything in it gets.
        void Rank()
        {
            if (lurks.Count == 0) return; var order = new List<int>(); for (int i = 0; i < lurks.Count; i++) order.Add(i); order.Sort((a, b) => lurks[b].lux.CompareTo(lurks[a].lux));
            for (int r = 0; r < order.Count; r++) { var l = lurks[order[r]]; l.dark = .55f * r / Mathf.Max(1, order.Count - 1) + .45f * (1 - Mathf.Clamp01(Mathf.Log10(1 + l.lux) / 2)); lurks[order[r]] = l; }
        }

        /// The best of a random handful of places by a score: good, never the same, never quite predictable.
        public int Pick(System.Func<Lurk, float> score, int tries = 48)
        {
            int best = -1; float bs = float.NegativeInfinity; if (lurks.Count == 0) return -1;
            for (int k = 0; k < tries; k++) { int i = Random.Range(0, lurks.Count); float s = score(lurks[i]) + Random.Range(0, .35f); if (s > bs) { bs = s; best = i; } }
            return bs > -50 ? best : -1;
        }
        /// Whether Claire could see a point right now (in front of her and nothing in the way).
        public static bool InView(Vector3 p, float margin = .08f)
        {
            var e = Eye; if (!e) return false; var cam = PlayerController.I.cam; var v = cam.WorldToViewportPoint(p);
            if (v.z < .05f || v.x < -margin || v.x > 1 + margin || v.y < -margin || v.y > 1 + margin) return false; return !Physics.Linecast(e.position, p, Mask, QueryTriggerInteraction.Ignore);
        }
        public static float Behind(Vector3 p) { var e = Eye; if (!e) return 0; var d = p - e.position; d.y = 0; var f = e.forward; f.y = 0; return Vector3.Angle(f, d) / 180; }

        // ---------------------------------------------------------------- pacing
        void SetPhase(Phase p)
        {
            phase = p; phaseEnd = Time.time + p switch { Phase.Calm => Random.Range(25f, 70f), Phase.Stir => Random.Range(20f, 50f), Phase.Peak => Random.Range(14f, 34f), _ => Random.Range(15f, 40f) };
        }
        public void Force(Phase p) => SetPhase(p);

        void Update()
        {
            if (!Ready || !Look.Ready) return; float dt = Time.deltaTime;
            if (Time.time > phaseEnd && !frozen) SetPhase(phase switch { Phase.Calm => Random.value < .8f ? Phase.Stir : Phase.Calm, Phase.Stir => Random.value < .6f ? Phase.Peak : Phase.Calm, Phase.Peak => Phase.Ebb, _ => Phase.Calm });
            // darkness follows the lamps: a few places a frame
            if (Time.time > lightsAt) { lightsAt = Time.time + 6; lights = FindObjectsByType<Light>(FindObjectsSortMode.None); }
            for (int k = 0; k < 12 && lurks.Count > 0; k++) { darkCursor = (darkCursor + 1) % lurks.Count; Darkness(darkCursor); if (darkCursor == 0) Rank(); }
            var pc = PlayerController.I; var flat = pc.Velocity; flat.y = 0; sprint = flat.magnitude > 2.05f ? sprint + dt : Mathf.Max(0, sprint - dt * 2);
            if (Time.frameCount % 15 == 0) ClaireLux = Lux(Eye.position, -Eye.forward);
            // where she lingers is where she feels safe; where she was is where they go
            if (flat.magnitude < .2f) { clairStill += dt; if (clairStill > 6 && (Feet - stillAt).sqrMagnitude > 1) { stillAt = Feet; bool near = false; foreach (var s in safe) if ((s - Feet).sqrMagnitude < 9) near = true; if (!near) { safe.Add(Feet); if (safe.Count > 6) safe.RemoveAt(0); } } } else clairStill = 0;
            if (Time.frameCount % 30 == 0) trail.Enqueue((Time.time, Feet)); while (trail.Count > 0 && Time.time - trail.Peek().t > 20) PlaceHeld = trail.Dequeue().p;
            // dread: what is near, what was seen
            float nearest = 99; foreach (var s in shadows) if (s && s.Shown) nearest = Mathf.Min(nearest, Vector3.Distance(s.Chest, Eye.position));
            dread = Mathf.Clamp01(dread + (nearest < 4 ? .009f * (4 - nearest) / 4 : -.006f) * dt); foreach (var s in shadows) if (s && s.Looked) dread = Mathf.Min(1, dread + .004f * dt);
            if (Perception.I) Perception.I.Set(Sense.Grain, dread * .22f, 1.5f);
            float pv = Mathf.Clamp01((6 - nearest) / 6) * .8f + dread * .3f;
            if (pv > .02f && presence == null) presence = Sound.I.Loop("shadow_presence", Eye.position, 3); if (presence != null) { presence.Volume = pv; presence.MoveTo(Eye.position); }
        }

        // ---------------------------------------------------------------- reaching her
        public bool MayEncounter => !frozen && Time.time > nextEncounter && !ShadowEncounter.Running;
        /// A shadow got to her. Not every time is an attack; the same thing never happens twice running.
        public void Reached(Shadow s, bool hunting = false)
        {
            if (!MayEncounter) { s.Linger(); return; }
            var kind = Choose(hunting); nextEncounter = Time.time + Random.Range(22f, 60f) * (1.2f - Aggression * .5f); ShadowEncounter.Run(kind, s);
        }
        public bool ExpelAllowed => Game.I.Mode != PlayMode.Story || env == EnvironmentId.Hall || Game.IsExperiment(env);
        Encounter Choose(bool hunting)
        {
            var w = new Dictionary<Encounter, float>();
            void W(Encounter e, float x) => w[e] = x;
            if (dread < .35f && !hunting) { W(Encounter.Nothing, 3); W(Encounter.Whisper, 3); W(Encounter.Silence, 2); W(Encounter.Distort, 1); W(Encounter.FalseReading, 1.2f); W(Encounter.Rearrange, 2); W(Encounter.Seize, .5f); }
            else if (dread < .7f) { W(Encounter.Nothing, hunting ? 0 : 2); W(Encounter.Whisper, hunting ? 0 : 2); W(Encounter.Silence, 2); W(Encounter.Distort, 2); W(Encounter.Seize, 2); W(Encounter.Rush, 2.2f); W(Encounter.FalseReading, 1.5f); W(Encounter.Rearrange, 1); W(Encounter.Blackout, hunting ? 1.6f : .8f); }
            else { W(Encounter.Nothing, hunting ? 0 : 1); W(Encounter.Silence, 1); W(Encounter.Seize, 2); W(Encounter.Rush, 3); W(Encounter.Blackout, 3); if (ExpelAllowed && Time.time - ShadowEncounter.LastExpel > 300) W(Encounter.Expel, .6f); }
            foreach (var r in recent) if (w.ContainsKey(r)) w[r] *= .15f;
            float sum = 0; foreach (var x in w.Values) sum += x; float pick = Random.value * sum; Encounter c = Encounter.Nothing; foreach (var kv in w) { pick -= kv.Value; if (pick <= 0) { c = kv.Key; break; } }
            recent.Enqueue(c); if (recent.Count > 2) recent.Dequeue(); LastEncounter = c; return c;
        }

        // ---- free floor near a point, for appearances and for waking somewhere else
        public bool Ground(System.Func<Vector3, float> score, out Vector3 at)
        {
            at = default; float bs = float.NegativeInfinity; if (ground.Count == 0) return false;
            for (int k = 0; k < 40; k++) { var g = ground[Random.Range(0, ground.Count)]; float s = score(g) + Random.Range(0, .3f); if (s > bs) { bs = s; at = g; } }
            return bs > -50;
        }
        public float DarkAt(Vector3 p) { float best = 0, bd = 9; foreach (var l in lurks) { float d = (l.pos - p).sqrMagnitude; if (d < bd) { bd = d; best = l.dark; } } return bd < 9 ? best : .5f; }
    }
}
