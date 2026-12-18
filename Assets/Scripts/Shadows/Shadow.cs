using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using J = UnwrittenMemories.Mannequin.J;

namespace UnwrittenMemories
{
    /// One Shadow of Death: an almost black, almost human figure that holds to walls, ceilings and corners. It has a personality
    /// (what it wants) and a temperament (how bold, how patient, how broken its movement is), and it never moves where it can be
    /// watched doing it, except when it does. No health, no attack: when it reaches Claire the haunt decides what that means.
    public class Shadow : MonoBehaviour
    {
        public enum Mode { Hidden, Hold, Travel, Rush, Beside, Statue }
        public enum Posture { Stand, Walk, Cling, Crawl, Flat, Huddle, Lunge }
        public Mannequin figure;
        public Personality personality, nature;
        public Mode mode = Mode.Hidden; public Posture posture = Posture.Stand;
        public bool Seen { get; private set; } public bool Looked { get; private set; } public float Stare => stare; public float Distance { get; private set; } = 99;
        public bool Shown => mode != Mode.Hidden; public Vector3 Velocity { get; private set; }
        public Vector3 Chest => figure && figure[J.Torso] ? figure[J.Torso].position + figure[J.Torso].up * .18f : transform.position + Vector3.up;
        public Vector3 Head => figure && figure[J.Head] ? figure[J.Head].position + figure[J.Head].up * .1f : transform.position + Vector3.up * 1.6f;
        public string State => $"{personality}{(nature != personality ? "→" + nature : "")} {mode} {posture}{(hunting ? " HUNT" : "")}";
        public float darkHere = .5f; public int Id { get; private set; } static int ids;

        ShadowHaunt H => ShadowHaunt.I;
        Renderer[] rends; LocalVolumetricFog haze; readonly MPose pose = new();
        float bold, patience, jerk, tilt, seed, stare, unseen, think, commitAt, hiddenUntil, ph, travelLen, burst = 1, burstAt, noiseAt, natureUntil, hop, twitchUntil, modeSince, speed;
        Vector3 pos, n = Vector3.up, fwd = Vector3.forward, goal, goalN = Vector3.up, headLook; Posture travelPosture, arrivePosture; Lurk at; bool vanishWhenUnseen, creeping, hunting, jumpBehind, wasSeen; Vector3 twitchHead;
        bool Prone(Posture p) => p == Posture.Cling || p == Posture.Crawl;

        // ---------------------------------------------------------------- life
        public void Begin(bool inView)
        {
            Id = ++ids; seed = Random.value * 100; bold = Random.Range(.2f, 1f); patience = Random.Range(1.6f, 5f); jerk = Random.Range(.15f, 1f); tilt = Random.Range(-48f, 48f); hop = Random.Range(1, 4);
            rends = GetComponentsInChildren<Renderer>(true); foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            if (!figure) figure = GetComponentInChildren<Mannequin>(); figure.life = 0;
            // wrong proportions, a little different in each of them
            if (Random.value < .55f && figure[J.Neck]) figure[J.Neck].localScale = new Vector3(.9f, Random.Range(1.2f, 1.65f), .9f);
            float arm = Random.value < .65f ? Random.Range(1.1f, 1.38f) : 1; foreach (var j in new[] { J.UpperArm_L, J.UpperArm_R }) if (figure[j]) figure[j].localScale = new Vector3(.92f, arm * (j == J.UpperArm_L && Random.value < .3f ? 1.12f : 1), .92f);
            var hg = new GameObject("haze"); hg.transform.SetParent(transform, false); hg.layer = 2; haze = hg.AddComponent<LocalVolumetricFog>(); var q = haze.parameters; q.size = new Vector3(1.1f, 2f, 1.1f); q.albedo = new Color(.008f, .008f, .01f); q.meanFreePath = .7f; q.falloffMode = LocalVolumetricFogFalloffMode.Exponential; q.positiveFade = q.negativeFade = new Vector3(.45f, .45f, .45f); haze.parameters = q;
            Hide(0); if (inView) PlaceInView();
        }

        void Show(bool on) { foreach (var r in rends) if (r) r.enabled = on; if (haze) haze.enabled = on; }
        public void Hide(float seconds) { mode = Mode.Hidden; Show(false); hiddenUntil = Time.time + seconds; hunting = creeping = vanishWhenUnseen = jumpBehind = wasSeen = false; stare = 0; Velocity = Vector3.zero; if (nature != personality && personality != Personality.Mimic) nature = personality; }

        void Update()
        {
            if (!H || !H.Ready || !Look.Ready || !figure) return; float dt = Time.deltaTime; Perceive(dt);
            if (H.frozen && mode != Mode.Hidden) { Commit(false); return; }
            if (natureUntil > 0 && Time.time > natureUntil) { natureUntil = 0; nature = personality; }
            switch (mode)
            {
                case Mode.Hidden: if (Time.time > hiddenUntil) Appear(); return;
                case Mode.Travel: TravelStep(dt); break;
                case Mode.Rush: RushStep(dt); break;
                case Mode.Beside: case Mode.Statue: StillStep(); break;
            }
            if ((mode == Mode.Hold || mode == Mode.Travel) && Time.time > think) { think = Time.time + Random.Range(.3f, 1.4f); Think(); }
            if (mode == Mode.Hold && !Seen && Distance < 9 && Time.time > noiseAt) { noiseAt = Time.time + Random.Range(9f, 30f); if (Random.value < .45f) Noise(Random.value < .5f ? "shadow_click" : "shadow_bend", .7f); }
            Commit(false);
        }

        void Perceive(float dt)
        {
            if (!Shown) { Seen = Looked = false; return; }
            var eye = ShadowHaunt.Eye.position; Distance = Vector3.Distance(Chest, eye);
            Seen = Distance < 45 && (ShadowHaunt.InView(Chest, .02f) || ShadowHaunt.InView(Head, .02f));
            Looked = Seen && Look.Angle(Chest) < Mathf.Lerp(30, 9, darkHere) * Mathf.Lerp(1.4f, 1, Distance / 12);
            stare = Looked ? stare + dt : Mathf.Max(0, stare - dt * .6f); unseen = Seen ? 0 : unseen + dt; wasSeen |= Seen;
        }

        // ---------------------------------------------------------------- where it goes
        Posture PostureFor(Lurk l)
        {
            if (l.kind == LurkKind.Ceiling) return Posture.Cling;
            switch (nature)
            {
                case Personality.Mimic: return Posture.Flat;
                case Personality.Watcher: case Personality.Intruder: return l.kind == LurkKind.Corner && Random.value < .3f ? Posture.Huddle : Posture.Stand;
                default: return l.kind == LurkKind.Corner && Random.value < .25f ? Posture.Huddle : Random.value < .65f ? Posture.Cling : Posture.Stand;
            }
        }
        static bool Hidden(Lurk l) => !ShadowHaunt.InView(l.pos + l.normal * .3f) && !ShadowHaunt.InView(l.floor + Vector3.up * 1.2f);
        static float D(Lurk l) => Vector3.Distance(l.pos, ShadowHaunt.Eye.position);

        void Appear()
        {
            if (nature == Personality.Intruder && IntrudeAppear()) return;
            int i = nature switch
            {
                Personality.Watcher => H.Pick(l => l.dark * 2 - Mathf.Abs(D(l) - 10) * .3f - (Hidden(l) ? 0 : 99)),
                Personality.Mimic => H.Pick(l => (l.kind == LurkKind.Ceiling ? -99 : 0) + l.dark * 2.2f - Mathf.Abs(D(l) - 8) * .25f - (Hidden(l) ? 0 : 99)),
                Personality.Hunter => H.Pick(l => l.dark * 2 + (l.kind == LurkKind.Ceiling ? .8f : 0) - Mathf.Abs(D(l) - 15) * .2f - (Hidden(l) ? 0 : 99)),
                _ => H.Pick(l => l.dark * 1.6f + ShadowHaunt.Behind(l.pos) - Mathf.Abs(D(l) - 9) * .25f - (Hidden(l) ? 0 : 99)),
            };
            if (i < 0) { hiddenUntil = Time.time + 2; return; }
            Hold(H.lurks[i], PostureFor(H.lurks[i]));
        }
        /// For the developer: somewhere she is looking at, not too near.
        public void PlaceInView()
        {
            int i = H.Pick(l => (ShadowHaunt.InView(l.pos + l.normal * .3f) ? 0 : -60) - Mathf.Abs(D(l) - 6) * .5f + l.dark, 120); if (i < 0) i = H.Pick(l => -Mathf.Abs(D(l) - 6));
            if (i >= 0) Hold(H.lurks[i], PostureFor(H.lurks[i]));
        }

        void Hold(Lurk l, Posture p)
        {
            at = l; darkHere = l.dark; mode = Mode.Hold; modeSince = Time.time; posture = p; Show(true); Velocity = Vector3.zero;
            var toEye = ShadowHaunt.Eye.position - l.pos; toEye.y = 0; var wallOut = new Vector3(l.normal.x, 0, l.normal.z);
            switch (p)
            {
                case Posture.Cling: pos = l.pos + l.normal * .03f; n = l.normal; fwd = l.kind == LurkKind.Ceiling ? toEye : Vector3.ProjectOnPlane(Random.value < .6f ? Vector3.up : Vector3.Cross(n, Vector3.up) * (Random.value < .5f ? 1 : -1), n); break;
                case Posture.Flat: pos = l.floor - wallOut.normalized * .27f; n = Vector3.up; fwd = wallOut.sqrMagnitude > .01f ? wallOut : toEye; break;
                default: pos = l.floor; n = Vector3.up; fwd = Random.value < .75f ? toEye : wallOut + toEye * .3f; break;
            }
            headLook = HeadToward(ShadowHaunt.Eye.position); Commit(true);
        }

        /// Moves along the surfaces it holds to; anything in the way and nobody watching, it is simply somewhere else.
        bool Go(int i, Posture travel, float sp)
        {
            if (i < 0) return false; var l = H.lurks[i]; var arrive = PostureFor(l); bool prone = Prone(travel);
            var g = prone ? l.pos + l.normal * .03f : (arrive == Posture.Flat ? l.floor - new Vector3(l.normal.x, 0, l.normal.z).normalized * .27f : l.floor);
            bool blocked = Physics.Linecast(pos + n * .3f, g + (prone ? l.normal : Vector3.up) * .3f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) || (g - pos).magnitude > 18;
            if (blocked) { if (!Seen && Hidden(l)) { Hold(l, arrive); return true; } return false; }
            at = l; goal = g; goalN = prone ? l.normal : Vector3.up; travelPosture = travel; arrivePosture = arrive; speed = sp; travelLen = Mathf.Max(.1f, (goal - pos).magnitude); mode = Mode.Travel; modeSince = Time.time; posture = travel;
            if (!prone) n = Vector3.up; return true;
        }
        void TravelStep(float dt)
        {
            if (Time.time > burstAt) { float r = Random.value; burst = r < .22f ? Random.Range(1.8f, 3.2f) : r < .38f ? 0 : 1; burstAt = Time.time + Random.Range(.12f, .7f); }
            float sp = speed * burst * (nature == Personality.Stalker && Seen && !hunting ? .3f : 1);
            var d = goal - pos; float dist = d.magnitude; if (dist < .06f) { Hold(at, arrivePosture); return; }
            var step = d / dist * Mathf.Min(dist, sp * dt); var np = pos + step;
            if (Prone(travelPosture))
            {
                var probe = Vector3.Slerp(n, goalN, 1 - Mathf.Clamp01(dist / travelLen)).normalized;
                if (Physics.Raycast(np + probe * .45f, -probe, out var h, .9f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) { np = h.point + h.normal * .03f; n = Vector3.Slerp(n, h.normal, 1 - Mathf.Exp(-12 * dt)).normalized; }
                else n = Vector3.Slerp(n, probe, 1 - Mathf.Exp(-6 * dt)).normalized;
            }
            else if (Physics.Raycast(np + Vector3.up * .7f, Vector3.down, out var f, 1.8f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) np = f.point;
            Velocity = (np - pos) / Mathf.Max(dt, 1e-4f); pos = np; if (step.sqrMagnitude > 1e-8f) fwd = step; ph += sp * dt * (Prone(travelPosture) ? 4.5f : 3.2f);
            if (sp > 0 && Time.time > noiseAt && Distance < 18) { noiseAt = Time.time + Random.Range(.4f, .9f); Noise(Prone(travelPosture) ? (n.y < -.5f ? "shadow_ceiling" : H.site.outdoors && n.y > .5f ? "shadow_leaves" : "shadow_crawl") : "shadow_step", Mathf.Clamp01(sp / 3)); if (Random.value < .15f) Noise("shadow_joint", .6f); }
        }
        public void StopHere() { if (mode != Mode.Travel) return; at.pos = pos; at.normal = n; at.floor = pos; mode = Mode.Hold; modeSince = Time.time; Velocity = Vector3.zero; }

        // ---------------------------------------------------------------- what it wants
        void Think()
        {
            float aggr = H.Aggression; var eye = ShadowHaunt.Eye.position;
            if (vanishWhenUnseen && unseen > .3f) { Hide(Random.Range(10f, 35f)); return; }
            if (jumpBehind && unseen > .8f) { jumpBehind = false; if (!Beside(2)) Hide(10); return; }
            if (mode == Mode.Hold && stare > patience) { React(); return; }
            switch (nature)
            {
                case Personality.Watcher:
                    if (!Seen && unseen > Random.Range(3f, 9f) && Random.value < .2f + .3f * aggr)
                    { int i = H.Pick(l => l.dark * 2 - Mathf.Abs(D(l) - 10) * .25f + (Physics.Linecast(eye, l.pos + l.normal * .3f, ShadowHaunt.Mask) ? 0 : 1) - (Hidden(l) ? 0 : 99)); if (i >= 0) Hold(H.lurks[i], PostureFor(H.lurks[i])); }
                    else if (aggr > .9f && !Seen && Random.value < .05f * bold) Reach();
                    break;
                case Personality.Stalker:
                    if (Looked) { StopHere(); return; }
                    if (Seen && mode == Mode.Travel && Random.value < .6f) { StopHere(); return; }
                    if (!Seen && unseen > hop)
                    {
                        hop = Random.Range(1.2f, 4.5f) / (.5f + aggr); float d0 = Distance;
                        if (d0 < 2.8f && aggr > .3f) { Reach(); return; }
                        float want = d0 - Random.Range(1.5f, 3.5f) * (.5f + aggr * bold);
                        int i = H.Pick(l => -Mathf.Abs(D(l) - want) * .5f + l.dark * 1.2f + ShadowHaunt.Behind(l.pos) * 1.6f - (Hidden(l) ? 0 : 99));
                        if (i >= 0 && !Go(i, Posture.Crawl, 2.6f * (.7f + aggr * .7f))) hop = .5f;
                    }
                    break;
                case Personality.Mimic:
                    if (mode == Mode.Hold && Looked && stare > 2.2f && Distance < 4.5f && Random.value < .3f)
                    {   // the one that moves while watched: slides along its wall, slowly
                        var me = at; int i = H.Pick(l => l.kind == LurkKind.Ceiling ? -99 : -Mathf.Abs(Vector3.Distance(l.pos, me.pos) - 2) - Vector3.Angle(l.normal, me.normal) * .05f); if (i >= 0) Go(i, Posture.Flat, .22f); return;
                    }
                    if (!Seen && Distance < 2.6f && ShadowHaunt.Behind(Chest) > .6f && Random.value < .5f)
                    { float r = Random.value; if (r < .45f) { nature = Personality.Stalker; natureUntil = Time.time + 25; hop = .3f; } else if (r < .75f) Whisper(); }
                    else if (!Seen && unseen > 30 && Random.value < .12f) { int i = H.Pick(l => (l.kind == LurkKind.Ceiling ? -99 : 0) + l.dark * 2 - Mathf.Abs(D(l) - 8) * .3f - (Hidden(l) ? 0 : 99)); if (i >= 0) Hold(H.lurks[i], Posture.Flat); }
                    break;
                case Personality.Intruder:
                    if (Looked && stare > .45f) { vanishWhenUnseen = true; return; }
                    if (creeping && !Seen && unseen > Random.Range(.8f, 2.2f))
                    {
                        var to = ShadowHaunt.Feet - pos; to.y = 0; float d = to.magnitude; if (d < 1.9f) { creeping = false; Reach(); return; }
                        var np = pos + to.normalized * Mathf.Min(d - 1.2f, Random.Range(.8f, 1.6f)); if (Physics.Raycast(np + Vector3.up, Vector3.down, out var f, 3, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) && !ShadowHaunt.InView(f.point + Vector3.up * 1.2f)) { pos = f.point; fwd = to; Velocity = Vector3.zero; Noise("shadow_step", .5f); Commit(true); }
                        unseen = 0;
                    }
                    else if (!creeping && !Seen && unseen > 20) Hide(Random.Range(5f, 15f));
                    break;
                case Personality.Hunter:
                    if (hunting) { Chase(); return; }
                    bool provoke = H.Sprinting && Distance < 20 && Random.value < .5f || stare > 3.5f || H.dread > .75f && Random.value < .05f * aggr || Detector.I && Detector.I.Focused && Distance < 14 && Random.value < .12f;
                    if (provoke && aggr > .15f) { Hunt(); return; }
                    if (!Seen && unseen > 12 && Random.value < .2f) { int i = H.Pick(l => l.dark * 2 + (l.kind == LurkKind.Ceiling ? .8f : 0) - Mathf.Abs(D(l) - 15) * .2f - (Hidden(l) ? 0 : 99)); if (i >= 0) Hold(H.lurks[i], PostureFor(H.lurks[i])); }
                    break;
            }
        }

        /// Looked at for too long.
        void React()
        {
            float r = Random.value; stare = -patience;
            switch (nature)
            {
                case Personality.Watcher: if (r < .55f) vanishWhenUnseen = Random.value < .5f; else if (r < .8f) Twitch(); else Retreat(); break;
                case Personality.Stalker: if (r < .4f) Retreat(); else if (r < .7f) jumpBehind = true; else Twitch(); break;
                case Personality.Hunter: Hunt(); break;
                case Personality.Mimic: if (r < .3f) Twitch(); break;
                default: if (r < .5f) Twitch(); break;
            }
        }
        public void Twitch() { twitchUntil = Time.time + Random.Range(1.5f, 6f); twitchHead = new Vector3(Random.Range(-40f, 50f), Random.Range(-110f, 110f), Random.Range(-75f, 75f)); Noise("shadow_joint", 1); Commit(true); }
        public void Retreat()
        {
            int i = H.Pick(l => l.dark * 1.5f + Mathf.Min(D(l), 16) * .2f + (l.kind == LurkKind.Ceiling ? .5f : 0)); if (i >= 0 && !Go(i, Posture.Crawl, 6.5f)) vanishWhenUnseen = true; Noise(n.y < -.5f ? "shadow_ceiling" : "shadow_crawl", 1);
        }
        void Reach() { if (H.MayEncounter) H.Reached(this, hunting); else Linger(); }
        /// Got close but it is not the time: it stays where it is, a while.
        public void Linger() { if (mode == Mode.Travel) StopHere(); hop = Random.Range(6f, 14f); creeping = false; }
        public void Whisper() { Sound.I.Play("shadow_whisper", Chest, .8f); }

        // ---- the hunter
        public void Hunt() { hunting = true; nature = Personality.Hunter; Noise("shadow_joint", 1); Noise(n.y < -.5f ? "shadow_ceiling" : "shadow_crawl", 1); Chase(); }
        void Chase()
        {
            if (Looked && Random.value < .12f) { Dissolve(Vector3.zero); return; }       // sometimes being looked at is enough. Not often.
            if (Distance < 5.5f || H.lurks.Count == 0) { Rush(); return; }
            int i = H.Pick(l => -D(l) * .6f + (D(l) < Distance - 1 ? 1 : -3), 60); if (i < 0 || !Go(i, Posture.Crawl, 5.8f)) Rush();
        }
        public void Rush() { if (mode == Mode.Hidden) { PlaceInView(); if (mode == Mode.Hidden) return; } mode = Mode.Rush; posture = Posture.Lunge; n = Vector3.up; Show(true); Noise("shadow_rush", 1); modeSince = Time.time; }
        void RushStep(float dt)
        {
            var eye = ShadowHaunt.Eye.position; var target = eye - Vector3.up * 1.25f; var d = target - pos; float dist = d.magnitude;
            var step = d / Mathf.Max(dist, .01f) * Mathf.Min(dist, 9.5f * dt); Velocity = step / dt; pos += step; fwd = new Vector3(d.x, 0, d.z); ph += dt * 14;
            if (Vector3.Distance(Chest, eye) < 1.0f || Time.time - modeSince > 4) { bool h = hunting; Dissolve(Velocity.normalized * 5); if (h && H.MayEncounter) H.Reached(this, true); }
        }

        // ---- beside her, and statues
        /// side: 0 left, 1 right, 2 behind. False if that place cannot be had unseen.
        public bool Beside(int side)
        {
            var e = ShadowHaunt.Eye; var f = e.forward; f.y = 0; f.Normalize(); var r = Vector3.Cross(Vector3.up, f); var off = side == 0 ? -r * .75f : side == 1 ? r * .75f : -f * .9f;
            var p = ShadowHaunt.Feet + off; if (Physics.Linecast(e.position, p + Vector3.up * 1.4f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore) || ShadowHaunt.InView(p + Vector3.up * 1.4f, -.05f) && side != 2) return false;
            if (Physics.Raycast(p + Vector3.up, Vector3.down, out var g, 2.5f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) p = g.point;
            pos = p; n = Vector3.up; fwd = ShadowHaunt.Feet - p; posture = Posture.Stand; mode = Mode.Beside; modeSince = Time.time; Show(true); headLook = HeadToward(e.position); darkHere = .3f; Commit(true); return true;
        }
        public void Statue(Vector3 at, Vector3 face) { pos = at; n = Vector3.up; fwd = face; posture = Posture.Stand; mode = Mode.Statue; modeSince = Time.time; Show(true); wasSeen = false; headLook = HeadToward(ShadowHaunt.Eye.position); darkHere = .4f; Commit(true); }
        void StillStep()
        {
            float age = Time.time - modeSince;
            if (mode == Mode.Beside) { if (Looked && stare > .3f) { if (Random.value < .5f) Dissolve(Vector3.zero); else vanishWhenUnseen = true; stare = 0; } if (vanishWhenUnseen && unseen > .2f || age > 9 && !Seen) Hide(Random.Range(15f, 40f)); if (age > 1 && Time.time > noiseAt) { noiseAt = Time.time + Random.Range(3f, 6f); Noise("shadow_breath", .7f); } }
            else if (wasSeen && unseen > .4f || age > 45 && !Seen) Hide(Random.Range(8f, 25f));
        }

        // ---- the intruder: where she felt safe
        bool IntrudeAppear()
        {
            var feet = ShadowHaunt.Feet; creeping = false;
            foreach (var s in H.safe) if ((s - feet).sqrMagnitude > 49 && !ShadowHaunt.InView(s + Vector3.up * 1.2f) && Random.value < .6f) { Statue(s, feet - s); mode = Mode.Hold; posture = Posture.Stand; creeping = Random.value < .35f; return true; }
            if (H.Ground(g => { float d = Vector3.Distance(g, feet); return -Mathf.Abs(d - 5) + ShadowHaunt.Behind(g + Vector3.up) * 2 - (ShadowHaunt.InView(g + Vector3.up * 1.2f) ? 99 : 0); }, out var at))
            { Statue(at, feet - at); mode = Mode.Hold; posture = Posture.Stand; creeping = true; return true; }
            return false;
        }

        public void Dissolve(Vector3 velocity)
        {
            if (mode == Mode.Hidden) return; var kit = ShadowKit.I;
            if (kit && kit.grain) { var g = new GameObject("shadow dissolving"); g.transform.position = Chest; var b = g.AddComponent<GrainBurst>(); b.grain = kit.grain; b.count = 4500; b.life = 3.2f; b.Burst(rends, velocity, ShadowHaunt.Eye); Destroy(g, 8); }
            Sound.I.Play("shadow_dissolve", Chest, .9f); Hide(Random.Range(20f, 60f));
        }
        void Noise(string cue, float v) => Sound.I.Play(cue, Chest, v);

        // ---------------------------------------------------------------- the body
        Vector3 HeadToward(Vector3 p)
        {
            var t = figure[J.Torso] ? figure[J.Torso] : transform; var d = t.InverseTransformDirection(p - Head); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, pitch = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
            return new Vector3(Mathf.Clamp(pitch, -60, 60), Mathf.Clamp(yaw, -150, 150), tilt);    // past where a neck would stop
        }
        void Commit(bool now)
        {
            bool moving = mode == Mode.Travel || mode == Mode.Rush;
            if (!now && Time.time < commitAt) return; commitAt = Time.time + (moving ? Mathf.Lerp(0, .16f, jerk) * Random.Range(.6f, 1.5f) : mode == Mode.Hold ? .08f : 0);
            // the head follows her only while she is not looking at it
            if (mode == Mode.Hold && !Looked && (posture == Posture.Stand || posture == Posture.Huddle || posture == Posture.Flat) && nature != Personality.Mimic) headLook = Vector3.Lerp(headLook, HeadToward(ShadowHaunt.Eye.position), jerk > .6f ? 1 : .15f);
            ShadowPose.Write(pose, posture, ph, seed, tilt, posture == Posture.Cling || posture == Posture.Crawl);
            var head = Time.time < twitchUntil ? twitchHead : headLook;
            if (posture == Posture.Stand || posture == Posture.Walk || posture == Posture.Flat || mode == Mode.Beside || mode == Mode.Statue) pose.r[(int)J.Head] = head;
            if (posture == Posture.Cling && Time.time < twitchUntil) pose.r[(int)J.Head] += twitchHead * .5f;
            figure.Drive(pose);
            var f = Vector3.ProjectOnPlane(fwd, n); if (f.sqrMagnitude < 1e-4f) f = Vector3.ProjectOnPlane(Vector3.forward, n); if (f.sqrMagnitude < 1e-4f) f = Vector3.right;
            transform.SetPositionAndRotation(pos, Quaternion.LookRotation(f, n)); var b = figure.transform;
            switch (posture)
            {
                case Posture.Cling: case Posture.Crawl: b.localRotation = Quaternion.Euler(90, 0, 0); b.localPosition = new Vector3(0, .42f, -.95f); b.localScale = new Vector3(.95f, 1.08f, .95f); break;
                case Posture.Flat: b.localRotation = Quaternion.identity; b.localPosition = new Vector3(0, 0, -.05f); b.localScale = new Vector3(1.06f, 1.17f, .06f); break;
                case Posture.Lunge: b.localRotation = Quaternion.Euler(38, 0, 0); b.localPosition = new Vector3(0, .25f, 0); b.localScale = new Vector3(.95f, 1.12f, .95f); break;
                default: b.localRotation = Quaternion.identity; b.localPosition = Vector3.zero; b.localScale = new Vector3(.93f, 1.09f, .93f); break;
            }
            if (haze) { haze.transform.localPosition = Prone(posture) ? new Vector3(0, .35f, 0) : new Vector3(0, 1, 0); haze.transform.localRotation = Prone(posture) ? Quaternion.Euler(90, 0, 0) : Quaternion.identity; }
        }
    }

    /// Postures that are nearly human. See MPose for the sign rules.
    public static class ShadowPose
    {
        public static void Write(MPose p, Shadow.Posture k, float ph, float seed, float tilt, bool prone)
        {
            for (int i = 0; i < p.r.Length; i++) p.r[i] = Vector3.zero; p.hip = Vector3.zero; float s = Mathf.Sin(ph), c = Mathf.Cos(ph), n1 = Mathf.PerlinNoise(seed, ph * .3f) - .5f;
            switch (k)
            {
                case Shadow.Posture.Stand: Stand(p, seed, tilt); break;
                case Shadow.Posture.Walk:
                    Stand(p, seed, tilt); p.Set(J.Thigh_L, -22 * s - 3).Set(J.Thigh_R, 22 * s - 3).Set(J.Shin_L, 6 + 40 * Mathf.Max(0, c)).Set(J.Shin_R, 6 + 30 * Mathf.Max(0, -c)).Set(J.Torso, 6, 5 * s, 7 * Mathf.Sin(ph * .5f)).Set(J.UpperArm_L, 3 * s, 0, -4).Set(J.UpperArm_R, -3 * s, 0, 4);
                    p.hip = new Vector3(0, -.03f + .03f * Mathf.Abs(c), 0); break;
                case Shadow.Posture.Cling: Crawl(p, seed * 3, true, n1); break;
                case Shadow.Posture.Crawl: Crawl(p, ph, false, n1); break;
                case Shadow.Posture.Flat:
                    Stand(p, seed, tilt); p.Set(J.UpperArm_L, 0, 0, -26).Set(J.UpperArm_R, 2, 0, 31).Set(J.Forearm_L, -6).Set(J.Forearm_R, 4).Set(J.Thigh_L, 0, 0, -5).Set(J.Thigh_R, 0, 0, 7).Set(J.Head, 6, 0, tilt * .8f); p.curlL = p.curlR = .3f; break;
                case Shadow.Posture.Huddle:
                    p.Set(J.Thigh_L, -118, 0, -8).Set(J.Thigh_R, -114, 0, 8).Set(J.Shin_L, 150).Set(J.Shin_R, 146).Set(J.Torso, 38).Set(J.Neck, 15).Set(J.Head, 40, 0, tilt * .4f).Set(J.UpperArm_L, -62, 0, -12).Set(J.UpperArm_R, -60, 0, 12).Set(J.Forearm_L, -95, 20).Set(J.Forearm_R, -95, -20);
                    p.hip = new Vector3(0, -.78f, 0); p.curlL = p.curlR = 1; break;
                case Shadow.Posture.Lunge:
                    p.Set(J.UpperArm_L, -105, 0, -32).Set(J.UpperArm_R, -110, 0, 32).Set(J.Forearm_L, -5).Set(J.Forearm_R, -10).Set(J.Torso, 10).Set(J.Head, -35, 0, 25).Set(J.Thigh_L, 30 + 30 * s).Set(J.Shin_L, 60).Set(J.Thigh_R, 30 - 30 * s).Set(J.Shin_R, 70); p.curlL = p.curlR = .2f; break;
            }
        }
        static void Stand(MPose p, float seed, float tilt)
        {
            float s = Mathf.Sin(seed * 12.9f);
            p.Set(J.Torso, 4, 6 * s).Set(J.Neck, 10).Set(J.Head, 6, 0, tilt).Set(J.UpperArm_L, 2, 0, -3).Set(J.UpperArm_R, 3, 0, 3).Set(J.Forearm_L, 14).Set(J.Forearm_R, 10)   // elbows the wrong way, a little
             .Set(J.Thigh_L, -2, 0, -2).Set(J.Thigh_R, 1, 0, 2).Set(J.Shin_L, 4).Set(J.Shin_R, 2).Set(J.Foot_L, 0, -12).Set(J.Foot_R, 0, 14); p.curlL = .8f; p.curlR = .65f;
        }
        /// Face down to the surface, head first: spread like an insect, or (still) with the head turned to face the room.
        static void Crawl(MPose p, float ph, bool still, float n)
        {
            float s = Mathf.Sin(ph), c = Mathf.Cos(ph), a = still ? 0 : 1;
            p.Set(J.UpperArm_L, -58 - 26 * s * a, 0, -48 - 10 * c * a).Set(J.Forearm_L, -55 - 20 * Mathf.Max(0, c) * a).Set(J.UpperArm_R, -58 + 26 * s * a, 0, 48 + 10 * c * a).Set(J.Forearm_R, -55 - 20 * Mathf.Max(0, -c) * a);
            p.Set(J.Thigh_L, -62 + 22 * s * a, 0, -52).Set(J.Shin_L, 78 - 16 * s * a).Set(J.Thigh_R, -62 - 22 * s * a, 0, 52).Set(J.Shin_R, 78 + 16 * s * a).Set(J.Foot_L, 20).Set(J.Foot_R, 20);
            p.Set(J.Torso, 4 * c * a, 8 * s * a, 0).Set(J.Neck, -25).Set(J.Head, still ? -40 : -70, still ? 160 + 30 * n : 15 * n, still ? 25 : 0); p.curlL = p.curlR = .95f;
        }
    }
}
