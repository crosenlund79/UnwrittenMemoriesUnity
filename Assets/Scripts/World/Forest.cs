using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Random = UnityEngine.Random;

namespace UnwrittenMemories
{
    /// There is nowhere to go. Nothing ever touches the player or the camera: Claire walks where she likes, as fast as she likes.
    /// Far out, when the fog has taken the cabin, the one and only property (house, yard, lake, woods, sounds, the family's paths) is moved as a single rigid piece so that it lies ahead of her.
    /// Only the ground and trees round her feet stay. What she sees is a light in the direction she was walking.
    ///
    /// Home -> (far enough, walking away) -> Ahead: the light is in front of her, not yet noticed -> (close enough to see it) -> Seen -> (far again, walking away) = one refusal -> Ahead ...
    /// Seen means seen: near enough, no hill between, and in front of her eyes. If she never saw it, walking off is not a refusal; the house is only brought round again.
    /// Going indoors, or staying on the doorstep, is a genuine return: Home, and the count is forgotten.
    public class Forest : MonoBehaviour
    {
        public enum Phase { Home, Ahead, Seen, Taken }
        [Header("The property")] public Transform home; public Transform[] world; public ScatterField trees; public Terrain ground; public Volume night, thick; public SnowAir snow; public Transform water; public GameObject[] shore; public Material tendril;
        [Header("Distances from the house, metres")] public float clear = 30; public float closed = 56, far = 66, ahead = 72, seen = 50, lost = 88, doorstep = 13;
        [Header("What counts as walking away")] public float settle = 1.3f; [Range(-1, 1)] public float outward = .35f; public float pace = .6f;
        [Header("The ground that stays")] public float core = 28; public float rim = 44;
        [Header("The shape of it")] public int speaks = 3; public int presses = 4, takes = 5; public string line = "c_forest_3"; public float glimpse = .45f;
        [Header("Read only")] public Phase phase; public int refusals; public float distance; public Vector3 shift;

        /// 0 near the house, 1 where the fog is closed. Used by anything that should know she is out there.
        public float Depth { get; private set; }
        public int Moves { get; private set; } public event Action<Vector3> Moved;
        PlayerController P => PlayerController.I; Vector3 heading; float walked, lingered, sounded, opened, pressure; bool busy; Fog veil; float veilPath;
        TerrainData wild, live; readonly List<GameObject> kept = new(); readonly List<GameObject> hidden = new(); RectInt stamped; readonly List<GameObject> props = new(); LoopHandle hush;

        void Start()
        {
            wild = ground.terrainData; live = Instantiate(wild); live.name = "ground, this evening"; ground.terrainData = live; ground.GetComponent<TerrainCollider>().terrainData = live;
            foreach (var t in world) foreach (Transform c in t) if (c.GetComponentInChildren<Collider>(true) && !c.GetComponentInChildren<TerrainCollider>(true) && !c.GetComponent<Rigidbody>()) { var rb = c.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false; rb.interpolation = RigidbodyInterpolation.None; }
            if (thick.profile.TryGet(out veil)) veilPath = veil.meanFreePath.value; if (Game.I.Mode == PlayMode.Story) refusals = Mathf.Clamp(Game.I.State.refusals, 0, takes - 1);
        }
        void OnDestroy() { hush?.Stop(0); if (live) Destroy(live); }

        // ---------------------------------------------------------------- watching her walk
        void LateUpdate()
        {
            if (!P || !P.gameObject.activeInHierarchy || phase == Phase.Taken) { if (phase != Phase.Taken) thick.weight = 0; return; }
            float dt = Time.deltaTime; Vector3 out_ = P.transform.position - home.position; out_.y = 0; distance = out_.magnitude; Vector3 away = distance > .1f ? out_ / distance : Vector3.forward; bool inside = House.I.Claire != House.Outside;
            Depth = inside ? 0 : Mathf.InverseLerp(clear, far, distance);
            // fog: closes with distance; after the house has been moved it opens a little again, so that a lit window can be the first thing she finds
            opened = Mathf.MoveTowards(opened, phase == Phase.Ahead && !busy ? glimpse : 0, dt / (phase == Phase.Ahead ? 9 : 5)); float want = inside ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(clear - 4, closed, distance)) * (1 - opened); if (!busy) thick.weight = Mathf.MoveTowards(thick.weight, want, dt * .25f);
            Vector3 v = P.Velocity; v.y = 0; heading = Vector3.Lerp(heading, v, 1 - Mathf.Exp(-2.2f * dt)); bool edge = distance > closed && Vector3.Dot(P.transform.forward, away) > outward && Edge(); if (edge) heading = P.transform.forward * (pace + .2f); bool going = edge || heading.magnitude > pace && Vector3.Dot(heading.normalized, away) > outward;   /* pressed against the open water, in closed fog, counts as walking on */ walked = going ? walked + dt : 0;

            if (inside) Return(); else if (distance < doorstep) { lingered += dt; if (lingered > 5) Return(); } else lingered = 0;
            if (phase == Phase.Ahead && distance < seen && Time.frameCount % 6 == 0 && Visible()) phase = Phase.Seen;
            if (!busy && !P.Locked && walked > settle && (phase == Phase.Ahead ? distance > lost : edge || distance > far)) Turned(phase == Phase.Seen);

            Murmur(dt); if (Time.frameCount % 20 == 0) Keep(out _, out _);
        }
        bool Edge() { Vector3 at = P.transform.position + Vector3.up; foreach (var g in shore) if (g && g.activeSelf && (g.transform.position - at).sqrMagnitude < 14) return true; return false; }
        bool Visible()
        {
            Vector3 eye = P.cam.transform.position, roof = home.position + Vector3.up * 2.2f, to = roof - eye; if (distance < seen * .5f) return true; if (Vector3.Angle(P.cam.transform.forward, to) > 48) return false;
            for (int i = 1; i < 24; i++) { Vector3 q = Vector3.Lerp(eye, roof, i / 24f); if (ground.SampleHeight(q) + ground.transform.position.y > q.y) return false; } return true;
        }
        /// She has gone back in, or stands at the door: it is over until next time.
        void Return() { lingered = 0; if (phase == Phase.Home && refusals == 0) return; phase = Phase.Home; refusals = 0; pressure = 0; if (Game.I.Mode == PlayMode.Story) Game.I.State.refusals = 0; }
        void Turned(bool refusal)
        {
            if (refusal) { refusals++; Game.I.State.refusals = Mathf.Min(refusals, takes - 1); } if (refusals >= takes) { StartCoroutine(Take()); return; }
            StartCoroutine(Bring(heading.normalized, refusal));
        }
        void Murmur(float dt)
        {
            pressure = Mathf.MoveTowards(pressure, refusals >= presses && Depth > 0 ? 1 : 0, dt * .12f);
            if (pressure > .05f && hush == null) hush = Sound.I.Loop("forest_deep", Vector3.zero, 3); if (hush != null) { hush.Volume = pressure * .8f; if (pressure <= 0) { hush.Stop(2); hush = null; } }
            if (Depth < .25f || Time.time < sounded) return; sounded = Time.time + Random.Range(14, 30) * (1 - .55f * pressure); Vector3 at = Round(Random.Range(9, 17)) + Vector3.up;
            if (pressure > .4f && Random.value < .7f) { if (Random.value < .5f) Sound.I.Play("shadow_groan", at, .32f, 0, .9f); StartCoroutine(Pass()); } else Sound.I.Play(Random.value < .5f ? "trunk_crack" : "snow_fall", at);
        }
        Vector3 Round(float r) => P.transform.position + Quaternion.Euler(0, P.Yaw + 180 + Random.Range(-80, 80), 0) * Vector3.forward * r;

        // ---------------------------------------------------------------- moving the property
        IEnumerator Bring(Vector3 dir, bool refusal)
        {
            busy = true; walked = 0; float path = veilPath; bool wet = Wet(core); if (wet) Sound.I.Play("snow_gust", P.transform.position + dir * 6 + Vector3.up * 2, .9f);
            if (heading.magnitude > .2f) dir = heading.normalized; var plan = new Plan(); StartCoroutine(Prepare(dir, plan, 14));   // the heavy part is done while the fog comes in, a little each frame
            for (float t = 0; t < 1 || !plan.ready; t += Time.deltaTime / (wet ? 3 : 1.2f)) { thick.weight = Mathf.MoveTowards(thick.weight, 1, Time.deltaTime * .8f); if (veil) veil.meanFreePath.value = Mathf.Lerp(path, wet ? 2 : 6, Mathf.Min(1, t)); yield return null; }     // near ice or water the air goes white: there is more to hide
            thick.weight = 1; Stamp(plan, true, false); yield return null; Stamp(plan, false, true); yield return null; Physics.SyncTransforms(); yield return null;   // the new ground is laid where the house will stand, out of sight, a part per frame
            Apply(plan); phase = Phase.Ahead; yield return null; Restore(plan, true, false); yield return null; Restore(plan, false, true); if (refusals == speaks && refusal) StartCoroutine(Speak());
            yield return new WaitForSeconds(wet ? 1.5f : .4f); for (float t = 0; t < 1; t += Time.deltaTime / 4) { if (veil) veil.meanFreePath.value = Mathf.Lerp(wet ? 2 : 6, path, t); yield return null; }
            if (veil) veil.meanFreePath.value = path; busy = false;
        }
        IEnumerator Speak() { float end = Time.time + 90; while (Time.time < end && phase == Phase.Ahead && distance > seen + 6) yield return null; yield return new WaitForSeconds(.8f); if (phase != Phase.Home) Dialogue.I.Claire(line, 14); }
        bool Wet(float r) { if (!water) return false; Vector3 p = P.transform.position; for (int k = 1; k <= 3; k++) for (int i = 0; i < 12; i++) { Vector3 q = p + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * (r * k / 3); if (ground.SampleHeight(q) + ground.transform.position.y < water.position.y + .25f) return true; } return false; }

        /// Everything a move needs, worked out before it happens: where the world goes, the ground and snow to set, the trees to keep as copies (made already, waiting) and those to hide.
        class Plan { public bool ready; public Vector3 d, p; public RectInt stamp, restoreAt; public float[,] heights, restore; public float[,,] snow, snowBack; public RectInt snowAt, snowBackAt; public readonly List<GameObject> copies = new(), stay = new(), hide = new(); }
        /// The whole authored world moves so that the house is `ahead` metres away along dir. Shifts are whole terrain samples, so the ground that stays is copied exactly.
        public void Relocate(Vector3 dir) { var plan = new Plan(); var e = Prepare(dir, plan, int.MaxValue); while (e.MoveNext()) { } Stamp(plan, true, true); Apply(plan); Restore(plan, true, true); }
        /// The new patch, set where it will be under her once the world has moved: before the move that place is far off in the fog.
        void Stamp(Plan plan, bool heights, bool snowy) { if (heights) { live.SetHeightsDelayLOD(plan.stamp.x, plan.stamp.y, plan.heights); live.SyncHeightmap(); } if (snowy) live.SetAlphamaps(plan.snowAt.x, plan.snowAt.y, plan.snow); }
        /// The last patch given back to the land, after the move, where it too is far off now; where it overlaps the new one, the new one stays.
        void Restore(Plan plan, bool heights, bool snowy) { if (plan.restore == null) return; if (heights) { live.SetHeightsDelayLOD(plan.restoreAt.x, plan.restoreAt.y, plan.restore); live.SyncHeightmap(); } if (snowy) live.SetAlphamaps(plan.snowBackAt.x, plan.snowBackAt.y, plan.snowBack); }
        /// perFrame: how many tree copies to make before waiting for the next frame.
        IEnumerator Prepare(Vector3 dir, Plan plan, int perFrame)
        {
            dir.y = 0; dir.Normalize(); int n = wild.heightmapResolution; float step = wild.size.x / (n - 1), lo = ground.transform.position.y, span = wild.size.y; Vector3 p = P.transform.position, o = ground.transform.position; plan.p = p;
            int pi = Mathf.RoundToInt((p.x - o.x) / step), pj = Mathf.RoundToInt((p.z - o.z) / step); Vector3 d = p + dir * ahead - home.position; int di = Mathf.RoundToInt(d.x / step), dj = Mathf.RoundToInt(d.z / step), r = Mathf.CeilToInt(rim / step) + 1, w = r * 2 + 1, qi = pi - di, qj = pj - dj;

            // the ground under her, as it is now, ice and all
            var now = new float[w, w]; float low = 1e9f; for (int j = 0; j < w; j++) for (int i = 0; i < w; i++) { int a = Mathf.Clamp(pi - r + i, 0, n - 1), b = Mathf.Clamp(pj - r + j, 0, n - 1); float h = live.GetHeight(a, b) + lo; if (water && h < water.position.y + .35f) h = Mathf.Max(h, water.position.y + .22f); { float q = new Vector2(i - r, j - r).magnitude * step; if (q < 4 && h > p.y - .02f) h = Mathf.Lerp(p.y - .02f, h, q / 4); } now[j, i] = h; if ((i - r) * (i - r) + (j - r) * (j - r) < core * core / step / step) low = Mathf.Min(low, h); }
            // the property's own height: level with what it meets out there, and never with the lake above her
            float there = 0; int m = 0; for (int k = 0; k < 16; k++) { float an = k * Mathf.PI / 8; there += wild.GetHeight(Mathf.Clamp(qi + Mathf.RoundToInt(Mathf.Cos(an) * core / step), 0, n - 1), Mathf.Clamp(qj + Mathf.RoundToInt(Mathf.Sin(an) * core / step), 0, n - 1)); m++; } there /= m; float mean = 0; for (int k = 0; k < 16; k++) { float an = k * Mathf.PI / 8; mean += now[r + Mathf.RoundToInt(Mathf.Sin(an) * core / step), r + Mathf.RoundToInt(Mathf.Cos(an) * core / step)]; } mean /= 16;
            float dy = mean - (there + lo); if (water) dy = Mathf.Min(dy, low - .5f - water.position.y); d = new Vector3(di * step, dy, dj * step); plan.d = d;
            yield return null;

            // ground: her patch set into the moved land, blended at the rim; and the last patch given back
            if (stamped.width > 0) { plan.restore = wild.GetHeights(stamped.x, stamped.y, stamped.width, stamped.height); plan.snowBack = Snow(stamped, 0, 0, 0, out plan.snowBackAt); }
            int x0 = Mathf.Clamp(qi - r, 0, n - 1), y0 = Mathf.Clamp(qj - r, 0, n - 1), x1 = Mathf.Clamp(qi + r, 0, n - 1), y1 = Mathf.Clamp(qj + r, 0, n - 1); plan.stamp = new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1); var hs = wild.GetHeights(x0, y0, plan.stamp.width, plan.stamp.height); float nlo = lo + dy;
            for (int j = 0; j < plan.stamp.height; j++) for (int i = 0; i < plan.stamp.width; i++) { int a = x0 + i - qi, b = y0 + j - qj; float q = Mathf.Sqrt(a * a + b * b) * step, k = Mathf.SmoothStep(1, 0, Mathf.InverseLerp(core, rim, q)); hs[j, i] = Mathf.Lerp(hs[j, i], (now[b + r, a + r] - nlo) / span, k); }
            plan.heights = hs; yield return null; plan.snow = Snow(plan.stamp, qi, qj, r, out plan.snowAt); yield return null;
            if (plan.restore != null)
            {
                plan.restoreAt = stamped; for (int j = 0; j < stamped.height; j++) for (int i = 0; i < stamped.width; i++) { int a = stamped.x + i - plan.stamp.x, b = stamped.y + j - plan.stamp.y; if (a >= 0 && b >= 0 && a < plan.stamp.width && b < plan.stamp.height) plan.restore[j, i] = hs[b, a]; }
                var sb = plan.snowBackAt; var sn = plan.snowAt; int layers = live.alphamapLayers; for (int j = 0; j < sb.height; j++) for (int i = 0; i < sb.width; i++) { int a = sb.x + i - sn.x, b = sb.y + j - sn.y; if (a >= 0 && b >= 0 && a < sn.width && b < sn.height) for (int l = 0; l < layers; l++) plan.snowBack[j, i, l] = plan.snow[b, a, l]; }
                yield return null;
            }

            // trees near her stay as copies, made now and shown at the move; the moved woods leave room for them
            float rr = rim * rim; bool Near(Vector3 q) { float x = q.x - p.x, z = q.z - p.z; return x * x + z * z < rr; }
            foreach (var g in kept) if (g && Near(g.transform.position)) plan.stay.Add(g);
            int made = 0; foreach (var g in trees.Live) { if (!g.activeSelf || !Near(g.transform.position)) continue; var c = Instantiate(g, g.transform.position, g.transform.rotation); plan.copies.Add(c); /* it stands exactly where its original does until the move takes the original away */ if (++made % perFrame == 0) yield return null; }
            foreach (var g in trees.Live) if (Near(g.transform.position + d)) plan.hide.Add(g); foreach (var g in shore) if (g && Near(g.transform.position + d)) plan.hide.Add(g);
            plan.ready = true;
        }
        /// The one frame in which it happens: nothing in it is worked out, only set.
        void Apply(Plan plan)
        {
            Vector3 d = plan.d, p = plan.p; float dy = d.y;
            foreach (var g in kept) if (g && !plan.stay.Contains(g)) Destroy(g); kept.Clear(); kept.AddRange(plan.stay); kept.AddRange(plan.copies);
            foreach (var g in hidden) if (g) g.SetActive(true); hidden.Clear();
            foreach (var t in world) t.position += d; shift += d;                                           // --- the one move ---
            foreach (var g in plan.hide) if (g) { g.SetActive(false); hidden.Add(g); }
            stamped = plan.stamp;
            foreach (var g in kept) if (g) { var q = g.transform.position; float e = new Vector2(q.x - p.x, q.z - p.z).magnitude; if (e > core) { q.y = ground.SampleHeight(q) + ground.transform.position.y - .06f; g.transform.position = q; } }

            // everything that remembers a place in the world
            House.I.Shift(d); if (snow) snow.Shift(d); Sound.I.Shift(d, p, rim); foreach (var v in new[] { night, thick }) if (v && v.profile.TryGet(out Fog f)) { f.baseHeight.value += dy; f.maximumHeight.value += dy; }
            Physics.SyncTransforms(); Moves++; Moved?.Invoke(d); StartCoroutine(Redraw());
        }
        /// Lamps redraw their shadows a few at a time: the house is in the fog, nobody sees them catch up.
        IEnumerator Redraw() { var all = FindObjectsByType<Lamp>(); for (int i = 0; i < all.Length; i++) { if (all[i]) all[i].Redraw(); if (i % 3 == 2) yield return null; } }
        /// Snow texture follows the shape. The patch takes deep snow; the rim goes back to what the land had.
        float[,,] Snow(RectInt h, int qi, int qj, int r, out RectInt at)
        {
            int am = live.alphamapResolution; int x = Mathf.Min(h.x, am - 1), y = Mathf.Min(h.y, am - 1), wx = Mathf.Min(h.width, am - x), wy = Mathf.Min(h.height, am - y); var a = wild.GetAlphamaps(x, y, wx, wy); at = new RectInt(x, y, wx, wy);
            if (r > 0) { float step = wild.size.x / am; int layers = live.alphamapLayers; for (int j = 0; j < wy; j++) for (int i = 0; i < wx; i++) { float q = Mathf.Sqrt((x + i - qi) * (x + i - qi) + (y + j - qj) * (y + j - qj)) * step, k = Mathf.SmoothStep(1, 0, Mathf.InverseLerp(core, rim, q)); for (int l = 0; l < layers; l++) a[j, i, l] = Mathf.Lerp(a[j, i, l], l == 0 ? 1 : 0, k); } }
            return a;
        }

        // ---------------------------------------------------------------- the shadows on the ground. They have no bodies and never had
        class Arm { public DecalProjector d; public Vector3 from, side; public float length, width, at, seed; }
        Arm Grow(Vector3 from, float width, float at) { var g = new GameObject("shadow on the snow"); var d = g.AddComponent<DecalProjector>(); d.material = tendril; d.drawDistance = 60; d.fadeFactor = 0; d.pivot = Vector3.zero; d.size = new Vector3(width, .1f, 5); d.startAngleFade = 180; d.endAngleFade = 180; props.Add(g); float s = Random.value; d.uvScale = new Vector2(s < .5f ? -1 : 1, 1); d.uvBias = new Vector2(s < .5f ? 1 : 0, 0); return new Arm { d = d, from = from, width = width, at = at, seed = Random.value * 50 }; }
        /// Lies along the ground from its root towards a point; k is how far it has come.
        static void Reach(Arm a, Vector3 to, float k, float dark)
        {
            Vector3 v = to - a.from; v.y = 0; float full = v.magnitude; if (full < .01f) return; v /= full; float len = Mathf.Max(.05f, full * k), sway = Mathf.Sin(Time.time * 1.3f + a.seed) * 4 * (1 - k); v = Quaternion.Euler(0, sway, 0) * v; a.d.size = new Vector3(Mathf.Max(a.width, Mathf.Min(len, 8) * .46f) * (.88f + .12f * Mathf.Sin(Time.time * 2.1f + a.seed)), len, 5); a.d.transform.SetPositionAndRotation(a.from + v * (len / 2), Quaternion.LookRotation(Vector3.down, v)); a.d.fadeFactor = dark;
        }
        /// Refusal four and after: one goes by, at the edge of what she can see, and takes no notice.
        IEnumerator Pass()
        {
            Vector3 f = Quaternion.Euler(0, P.Yaw + (Random.value < .5f ? -1 : 1) * Random.Range(22, 40), 0) * Vector3.forward, a = P.transform.position + f * Random.Range(6, 9), side = Vector3.Cross(Vector3.up, f) * (Random.value < .5f ? -1 : 1); var arm = Grow(a - side * 4, .9f, 0);
            for (float t = 0; t < 1 && phase != Phase.Taken; t += Time.deltaTime / 5) { arm.from = a + side * Mathf.Lerp(-5, 3, t); Reach(arm, arm.from + side * 3.2f, 1, .8f * Mathf.Sin(t * Mathf.PI)); yield return null; } props.Remove(arm.d.gameObject); Destroy(arm.d.gameObject);
        }
        /// The fifth time. The only moment in the game that takes the head out of her hands.
        IEnumerator Take()
        {
            phase = Phase.Taken; busy = true; Game.I.Holding = true; Dialogue.I.Clear(); P.Frozen = true; Sound.I.Play("room_gone", P.transform.position + Vector3.up); Sound.I.Duck(SoundGroup.Ambience, .15f, 2.5f); var arms = new List<Arm>(); Vector3 c = P.transform.position; const int n = 13;
            for (int i = 0; i < n; i++) { float an = P.Yaw + (i < 6 ? (i - 2.5f) * 17 : 70 + (i - 6) * 36); arms.Add(Grow(c + Quaternion.Euler(0, an + Random.Range(-7, 7), 0) * Vector3.forward * Random.Range(7.5f, 11), Random.Range(.7f, 1.25f), i * .28f)); }
            thick.weight = 1; float yaw = P.Yaw, pitch = P.Pitch, next = 0; int g = 0; for (float t = 0; t < 8.5f; t += Time.deltaTime)
            {
                foreach (var a in arms) { float k = Mathf.Clamp01((t - a.at) / 6.2f); Reach(a, c, k * k * (.7f + .3f * k), Mathf.Clamp01((t - a.at) * .8f)); } if (t > next && g < 4) { next = t + 1.9f; var a = arms[g++ * 3 % n]; Sound.I.Play("shadow_groan", a.from + Vector3.up * .2f, .9f + .1f * g, 0, 1 - .05f * g); }
                thick.weight = Mathf.Lerp(1, .5f, t / 4); P.Shiver = .10f * Mathf.InverseLerp(3, 8, t); yield return null;      // the fog thins a little: she is meant to see them come
            }
            P.Locked = true; yaw = P.Yaw; pitch = P.Pitch; Sound.I.Play("shadow_seize", c + Vector3.up * .3f); Sound.I.Play("snow_drag", c, 1, .9f);
            for (float t = 0; t < 1; t += Time.deltaTime / 5.2f)
            {
                float e = t * t * (3 - 2 * t); P.Held = Mathf.Lerp(P.eye, .16f, Mathf.Pow(t, 1.6f)); P.Look(yaw + Mathf.Sin(t * 9) * 3 * (1 - t), Mathf.Lerp(pitch, 58, Mathf.Min(1, e * 1.8f))); P.Shiver = .34f * (1 - t); foreach (var a in arms) { a.from = Vector3.MoveTowards(a.from, c, Time.deltaTime * .9f); a.width += Time.deltaTime * .35f; Reach(a, c + (c - a.from).normalized * 1.1f, 1, 1); }
                if (t > .45f) Sound.I.Muffle(380, 1.6f); if (t > .62f && !covered) { covered = true; StartCoroutine(Game.I.UI.Fade(1, 1.7f)); } yield return null;
            }
            yield return new WaitForSeconds(2.2f); foreach (var x in props) if (x) Destroy(x); props.Clear(); P.Shiver = 0; Game.I.UI.ShowTaken();
        }
        bool covered;

        // ---------------------------------------------------------------- what is kept
        Vector3 lastAt; float lastYaw; bool hasLast;
        /// The last place near the house, in the property as it lies when the scene is loaded. Out in the trees there is no such place, so Continue begins by the house, with the same evening.
        public bool Keep(out Vector3 at, out float yaw) { if (P && (P.transform.position - home.position).magnitude < rim * .6f) { lastAt = P.transform.position - House.I.Offset; lastYaw = P.Yaw; hasLast = true; } at = lastAt; yaw = lastYaw; return hasLast; }

        // ---------------------------------------------------------------- for the developer's hand
        /// Brings the house in front of her now, wherever she is, if she is out of doors. refusal: as though she had turned from it.
        public bool Force(int count) { if (phase == Phase.Taken || busy || !P || P.Locked) return false; refusals = Mathf.Clamp(count, 0, takes); heading = P.transform.forward * 1.5f; if (refusals >= takes) StartCoroutine(Take()); else StartCoroutine(Bring(P.transform.forward, refusals > 0)); return true; }
        public void Forget() { refusals = 0; pressure = 0; if (Game.I) Game.I.State.refusals = 0; }
        public bool Busy => busy;
    }
}
