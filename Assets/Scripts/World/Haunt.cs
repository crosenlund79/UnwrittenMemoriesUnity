using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using Random = UnityEngine.Random;

namespace UnwrittenMemories
{
    /// What happens in the house that nobody in the family does. Each thing has its conditions, its rarity and a quiet after it; none of them takes Claire's legs or eyes.
    /// The knock, the shadows passing through the building, the dog in the garage, the shape under the window, the steps overhead that turn to stamping, the snowman,
    /// and between them the restless house: a door that moves on its own, a light step above, a creak.
    /// Anything can also be played from the developer tools, without leaving a mark on the story (no flags, no notebook).
    public class Haunt : MonoBehaviour
    {
        [Serializable] public class Route { public Transform[] path; [Tooltip("Its forward points into the wall it goes into.")] public Transform wall; public bool rises = true; }
        public Door[] knockable; public Door garageDoor; public Transform garageDog; public Transform[] windows; public Renderer[] shades; public Route[] routes; public Material tendril; public Snowman snowman;
        [Header("Rarity, real seconds")] public Vector2 knockEvery = new(240, 420), shadowEvery = new(260, 520), stepsEvery = new(420, 720), restlessEvery = new(55, 140), quiet = new(70, 130);
        public static Haunt I { get; private set; }
        public string Doing { get; private set; } = "";
        PlayerController P => PlayerController.I; GameState S => Game.I.State; Evening E => Game.I.Property ? Game.I.Property.evening : null;
        float knockNext, shadowNext, stepsNext, restlessNext, snowNext, windowNext, calm, lookOut, check; int knocks, windowsSeen, snowmen; Door knocked; readonly HashSet<Door> passed = new(); bool testing;

        void Awake() { I = this; float t = Time.time; knockNext = t + 150; shadowNext = t + 200; stepsNext = t + 300; restlessNext = t + 60; snowNext = t + 120; }
        void OnEnable() => Door.Used += Opened;
        void OnDisable() => Door.Used -= Opened;
        void Opened(Door d) { if (d == knocked && Journal.I) { knocked = null; StartCoroutine(Later(1.2f, () => Journal.I.Resolve("knock"))); } }
        static IEnumerator Later(float s, Action a) { yield return new WaitForSeconds(s); a(); }
        bool Live => Game.I.Mode == PlayMode.Story && P && P.isActiveAndEnabled && !P.Locked && !Game.I.Holding && !Game.I.Busy && E && E.forest.phase == Forest.Phase.Home;
        bool Quiet => Time.time > calm && !Dialogue.I.FamilySpeaking && Doing == "";
        void Settle() => calm = Time.time + Random.Range(quiet.x, quiet.y);
        void Fright(float k, string note) { if (Stress.I) Stress.I.Add(k); if (!testing && note != null && Journal.I) Journal.I.Note(note); }

        void Update()
        {
            if (!Live || Time.time < check) return; check = Time.time + .2f; int st = S.stage; string room = House.I.Claire; float t = Time.time;
            // the garage, the first time she is all the way in
            if (room == "garage" && garageDoor && !S.Has("garage dog") && Doing == "" && (P.transform.position - garageDoor.transform.position).magnitude > 1.7f) { S.Once("garage dog"); StartCoroutine(Run("garage", Garage())); return; }
            if (!Quiet) return;
            if (st >= 2 && t > knockNext && knocks < 4 && room != House.Outside) foreach (var d in knockable) { if (!d || d.open || d.Moving || d.locked) continue; float near = Flat(Mid(d) - P.transform.position).magnitude; if (near > 1.5f) { passed.Remove(d); continue; } if (Flat(P.Velocity).magnitude < .35f || passed.Contains(d) || Family(Mid(d), 3)) continue; passed.Add(d); if (Random.value < .55f) { Knock(d); return; } }
            if (st >= 3 && t > windowNext && windowsSeen < 2 && Window(out int w)) { lookOut += .2f; if (lookOut > 1.3f) { lookOut = 0; StartCoroutine(Run("window", Rise(w))); return; } } else lookOut = 0;
            if (st >= 5 && snowman && !snowman.Busy && t > snowNext && snowmen < 2 && room == House.Outside && Stress.I && Stress.I.Value > .42f && snowman.Distance is > 6 and < 24 && snowman.Looked(snowman.transform.position, 35)) { snowNext = t + 10; if (Random.value < .35f) { snowmen++; snowNext = t + 600; StartCoroutine(Run("snowman", Snow())); return; } }
            if (st >= 3 && t > shadowNext) { var r = Pick(false); if (r != null) { shadowNext = t + Random.Range(shadowEvery.x, shadowEvery.y); StartCoroutine(Run("shadows", Pass(r))); return; } shadowNext = t + 30; }
            if ((st >= 4 && st != 7) && t > stepsNext && Downstairs() && !Family(House.I.At("landing2"), 6, true)) { stepsNext = t + Random.Range(stepsEvery.x, stepsEvery.y); StartCoroutine(Run("steps", Escalate(16, "stomping"))); return; }
            if (st >= 2 && t > restlessNext) { restlessNext = t + Random.Range(restlessEvery.x, restlessEvery.y); Restless(); }
        }
        IEnumerator Run(string what, IEnumerator e) { Doing = what; yield return e; Doing = ""; testing = false; Settle(); }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        static Vector3 Mid(Door d) => d.transform.TransformPoint(new Vector3(.47f, 1, 0));
        bool Family(Vector3 at, float r, bool flat = false) { foreach (var p in new[] { E.daniel, E.emily }) { var d = p.transform.position - at; if (flat) d.y *= .2f; if (d.magnitude < r) return true; } return false; }
        bool Downstairs() { var r = House.I.Claire; return r is "living" or "guest" or "bath" or "storage" || r == "hall" && P.transform.position.y < House.I.At("hall").y + 1.5f; }

        // ---------------------------------------------------------------- the knock
        void Knock(Door d) { knockNext = Time.time + Random.Range(knockEvery.x, knockEvery.y); knocks++; knocked = testing ? null : d; d.Knock(P.transform.position); Fright(.4f, "knock"); Settle(); }

        // ---------------------------------------------------------------- the dog that is not there, and the door
        IEnumerator Garage()
        {
            if (!garageDoor.open) garageDoor.Snap(true); yield return new WaitForSeconds(.35f); var src = Sound.I.Play("dog_bark", garageDog.position); Fright(.5f, "dog"); if (!src) yield break;
            float len = src.clip.length / Mathf.Max(.1f, src.pitch), started = Time.time; while (Time.time < started + len - .17f) yield return null;
            garageDoor.Slam(1); if (Stress.I) Stress.I.Add(.25f); yield return new WaitForSeconds(1);
            if (!testing) { while (House.I.Claire == "garage") yield return null; if (Journal.I) Journal.I.Resolve("dog"); }
        }

        // ---------------------------------------------------------------- the shape that rises under the window
        bool Window(out int which)
        {
            which = -1; if (!(House.I.Claire is "landing" or "emily" or "bedroom")) return false; var c = P.cam.transform;
            for (int i = 0; i < windows.Length; i++) { var w = windows[i]; var d = Flat(w.position - c.position); if (d.magnitude < 1.7f && Vector3.Dot(Flat(c.forward).normalized, w.forward) > .8f && Vector3.Dot(d, w.forward) > 0) { which = i; return true; } }
            return false;
        }
        IEnumerator Rise(int i)
        {
            windowsSeen++; windowNext = Time.time + (testing ? 0 : 900); var r = shades[i]; var w = windows[i]; var t = r.transform; var mpb = new MaterialPropertyBlock(); r.gameObject.SetActive(true); Vector3 low = new(0, -2.3f, .42f), high = new(0, -.15f, .42f); var col = Shader.PropertyToID("_UnlitColor");
            void Alpha(float a) { r.GetPropertyBlock(mpb); mpb.SetColor(col, new Color(0, 0, 0, a)); r.SetPropertyBlock(mpb); }
            for (float k = 0; k < 1; k += Time.deltaTime / 7) { float e = k * k * (3 - 2 * k); t.localPosition = Vector3.Lerp(low, high, e) + new Vector3(Mathf.Sin(Time.time * .9f) * .05f, 0, 0); t.localScale = new Vector3(.82f + .05f * Mathf.Sin(Time.time * 1.3f), 2.1f, 1); Alpha(1); yield return null; }
            yield return new WaitForSeconds(.6f); for (float k = 0; k < 1; k += Time.deltaTime / .35f) { Alpha(1 - k); yield return null; } r.gameObject.SetActive(false);
            var c = P.cam.transform; Sound.I.Play("whispers", c.position - c.forward * .55f + c.right * .12f + Vector3.up * .03f); Fright(.5f, "window"); yield return new WaitForSeconds(5);
        }

        // ---------------------------------------------------------------- shadows passing through the building
        Route Pick(bool any)
        {
            Route best = null; float score = -1e9f; var c = P.cam.transform;
            foreach (var r in routes)
            {
                if (r.path == null || r.path.Length == 0) continue; Vector3 a = r.path[0].position, m = r.path[r.path.Length / 2].position; float dy = Mathf.Abs(m.y - P.transform.position.y), d = Flat(m - P.transform.position).magnitude; if (!any && (dy > 1.6f || d < 2.5f || d > 11)) continue;
                float s = -Vector3.Angle(Flat(c.forward), Flat(m - c.position)) - d * 2 - dy * 20 + Random.value * 30; if (s > score) { score = s; best = r; }
            }
            return best;
        }
        DecalProjector Arm(Transform p) { var g = new GameObject("shadow passing"); g.transform.SetParent(p, true); var d = g.AddComponent<DecalProjector>(); d.material = tendril; d.pivot = Vector3.zero; d.drawDistance = 40; d.fadeFactor = 0; d.startAngleFade = 180; d.endAngleFade = 180; return d; }
        IEnumerator Pass(Route r)
        {
            var parent = r.path[0].parent; var arms = new List<DecalProjector>(); for (int i = 0; i < 3; i++) arms.Add(Arm(parent)); var wall = Arm(parent); float[] w = { 1.05f, .8f, .65f }, lag = { 0, .9f, 1.6f };
            var pts = new List<Vector3>(); foreach (var p in r.path) pts.Add(p.position); pts.Add(r.wall.position); float total = 0; for (int i = 1; i < pts.Count; i++) total += Vector3.Distance(pts[i - 1], pts[i]);
            Vector3 At(float s) { s = Mathf.Clamp(s, 0, total); for (int i = 1; i < pts.Count; i++) { float l = Vector3.Distance(pts[i - 1], pts[i]); if (s <= l) return Vector3.Lerp(pts[i - 1], pts[i], s / Mathf.Max(.01f, l)); s -= l; } return pts[^1]; }
            var voice = Sound.I.Play("shadow_pass", pts[0] + Vector3.up * .3f); Sound.I.Play("shadow_groan", pts[0], .35f, .8f, .8f); Fright(.3f, "shadow"); const float speed = 1.05f; float head = 0;
            while (head < total + 2.4f)
            {
                head += speed * Time.deltaTime; float fade = Mathf.Clamp01(head / 1.2f);
                for (int i = 0; i < 3; i++)
                {
                    float s = head - lag[i], into = Mathf.Max(0, s - total); Vector3 a = At(s), b = At(s - 1.6f); var dir = Flat(a - b); if (dir.sqrMagnitude < .001f) dir = r.wall.forward; float len = Mathf.Max(.05f, 2.2f - into * 1.5f) * (s < 0 ? 0 : 1);
                    var side = Vector3.Cross(Vector3.up, dir.normalized) * Mathf.Sin(Time.time * 1.6f + i * 2) * .18f; arms[i].transform.SetPositionAndRotation((a + b) / 2 + side + Vector3.up * .55f, Quaternion.LookRotation(Vector3.down, dir.normalized));
                    arms[i].size = new Vector3(w[i] * (.9f + .1f * Mathf.Sin(Time.time * 2.3f + i)), len, 1.7f); arms[i].fadeFactor = s < 0 ? 0 : fade * (into > 0 ? Mathf.Clamp01(1 - into / 1.4f) : 1) * .95f;
                }
                // reaching the wall, it goes into it and on, up through the house or down beneath it
                float k = Mathf.Clamp01((head - total + .6f) / 2.6f); if (k > 0) { float h = 2.5f * k, y = r.rises ? h / 2 : 2.5f - h / 2; wall.transform.SetPositionAndRotation(r.wall.position + Vector3.up * y - r.wall.forward * .25f, Quaternion.LookRotation(r.wall.forward, Vector3.up)); wall.size = new Vector3(.95f, Mathf.Max(.05f, h), .7f); wall.fadeFactor = Mathf.Sin(k * Mathf.PI) * .9f; }
                if (voice) voice.transform.position = (head < total ? At(head) : r.wall.position + Vector3.up * (r.rises ? 1 : -1) * (head - total) * 1.4f) + Vector3.up * .3f;
                yield return null;
            }
            foreach (var a in arms) Destroy(a.gameObject); Destroy(wall.gameObject);
        }

        // ---------------------------------------------------------------- steps above, light, then heavier, then stamping
        static readonly string[] Above = { "bedroom_in", "landing3", "landing2", "landing", "emily_in", "emily_desk2" };
        /// n steps over her head that grow from a light tread to someone stamping. note: what she writes about it.
        public IEnumerator Escalate(int n, string note)
        {
            Vector3 me = P ? P.transform.position : House.I.At("hall"); int at = 0; float best = 1e9f; for (int i = 0; i < Above.Length; i++) { float d = Flat(House.I.At(Above[i]) - me).magnitude; if (d < best) { best = d; at = i; } } int dir = at > Above.Length / 2 ? -1 : 1;
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)(n - 1); string cue = k < .3f ? "step_above_light" : k < .68f ? "step_above_slow" : "stomp_above"; Vector3 p = Vector3.Lerp(House.I.At(Above[at]), House.I.At(Above[Mathf.Clamp(at + dir, 0, Above.Length - 1)]), (i % 3) / 3f) + Vector3.up * .1f;
                Sound.I.Play(cue, p, Mathf.Lerp(.5f, 1.35f, k)); if (k >= .68f) { Sound.I.Play("cabin_creak", p + Vector3.down * .2f, .6f, .05f); if (Stress.I) Stress.I.Add(.05f); }
                if (i % 3 == 2) { at += dir; if (at <= 0 || at >= Above.Length - 1) dir = -dir; at = Mathf.Clamp(at, 0, Above.Length - 1); }
                yield return new WaitForSeconds(Mathf.Lerp(1.45f, .62f, Mathf.Pow(k, 1.2f)));
            }
            if (note == null) yield break; Fright(.25f, note); if (testing || note != "stomping") yield break;
            float until = Time.time + 90; while (Time.time < until && !(House.I.Claire is "landing" or "emily" or "bedroom")) yield return null; if (Time.time < until) Journal.I?.Resolve("stomping");
        }

        // ---------------------------------------------------------------- the snowman
        IEnumerator Snow() { snowman.Begin(testing); while (snowman.Busy) yield return null; }

        // ---------------------------------------------------------------- the restless house: small, ordinary, a little wrong
        void Restless()
        {
            var me = P.transform.position; int pick = Random.Range(0, 3);
            if (pick == 0) { Door best = null; float score = 1e9f; foreach (var d in FindObjectsByType<Door>()) { if (d.locked || d.Moving || d == garageDoor || d.name == "Front door") continue; float dist = (Mid(d) - me).magnitude; if (dist < 4 || dist > 13 || Family(Mid(d), 3)) continue; float s = Mathf.Abs(dist - 7) + Random.value * 4; if (s < score) { score = s; best = d; } } if (best) { best.Set(!best.open, Mid(best) + best.transform.forward * (Random.value < .5f ? 1 : -1), .8f); return; } }
            if (pick <= 1 && Downstairs() && !Family(House.I.At("landing2"), 6, true)) { StartCoroutine(Run("steps", Escalate(Random.Range(3, 5), null))); return; }
            Sound.I.Play(Random.value < .5f ? "cabin_creak" : "house_frost", me + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * Random.Range(4, 8) + Vector3.up * 2.2f);
        }

        // ---------------------------------------------------------------- developer tools
        public string Test(string what)
        {
            if (!P || P.Locked) return "Claire cannot move now."; if (Doing != "") return "Something is already happening: " + Doing + "."; testing = true; string no = null;
            switch (what)
            {
                case "knock": { Door best = null; float m = 7; foreach (var d in knockable) if (d && !d.locked) { float x = (Mid(d) - P.transform.position).magnitude; if (x < m) { m = x; best = d; } } if (!best) no = "Stand near an interior door first (within 7 m)."; else { if (best.open) best.Snap(false); Knock(best); } break; }
                case "shadows": { var r = Pick(true); if (r == null) no = "No shadow routes in this scene."; else StartCoroutine(Run("shadows", Pass(r))); break; }
                case "garage": StartCoroutine(Run("garage", Garage())); break;
                case "window": { int best = -1; float m = 4; for (int i = 0; i < windows.Length; i++) { float x = Flat(windows[i].position - P.transform.position).magnitude; if (x < m && Mathf.Abs(windows[i].position.y - P.cam.transform.position.y) < 2) { m = x; best = i; } } if (best < 0) no = "Stand at an upstairs window first (Places)."; else StartCoroutine(Run("window", Rise(best))); break; }
                case "snowman": if (House.I.Claire != House.Outside) no = "Claire has to be out of doors, with the snowman in sight."; else { snowman.Restore(); StartCoroutine(Run("snowman", Snow())); } break;
                case "steps": StartCoroutine(Run("steps", Escalate(16, "stomping"))); break;
                default: no = "Unknown event."; break;
            }
            if (no != null) testing = false; return no;
        }
        /// Developer tools: stop anything running and leave the house as it was.
        public void Calm() { StopAllCoroutines(); Doing = ""; testing = false; foreach (var s in shades) if (s) s.gameObject.SetActive(false); foreach (var d in GetComponentsInChildren<DecalProjector>()) Destroy(d.gameObject); if (snowman) snowman.Restore(); calm = Time.time + 5; }
    }
}
