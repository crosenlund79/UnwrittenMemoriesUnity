using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Emily's snowman. Almost always only a snowman.
    /// Rarely, when Claire is badly frightened outside, it leans towards her and comes, gliding, no legs, no walking. While she looks away it follows, and she hears it grind through the snow behind her.
    /// When she faces it, it howls and bursts into a blast of snow that goes past her. When she looks back at its place, it is standing there as it always was.
    /// It never touches her, never takes her view or her legs.
    public class Snowman : MonoBehaviour
    {
        public Material flake; public Collider body; public GameObject[] parts;
        public bool Busy { get; private set; }
        Vector3 home; Quaternion rest; PlayerController P => PlayerController.I; LoopHandle roll;
        void Awake() { home = transform.localPosition; rest = transform.localRotation; }
        Vector3 Home => transform.parent.TransformPoint(home);
        public bool Looked(Vector3 at, float cone) { if (!P) return false; var c = P.cam.transform; var d = at + Vector3.up * .9f - c.position; return Vector3.Angle(c.forward, d) < cone && !Physics.Raycast(c.position, d.normalized, d.magnitude - .6f, ~(1 << 2), QueryTriggerInteraction.Ignore); }
        public float Distance => P ? Vector3.Distance(P.transform.position, transform.position) : 1e9f;

        /// test: a developer's look at it, which leaves the journal alone.
        public void Begin(bool test = false) { if (!Busy && P) { this.test = test; StartCoroutine(Run()); } } bool test;
        IEnumerator Run()
        {
            Busy = true; if (body) body.enabled = false; var c = P.cam.transform; float lookFor = 0, speed = 0, start = Time.time; bool burst = false;
            // the lean: wrong, slow, towards her
            Sound.I.Play("snow_fall", transform.position + Vector3.up, .5f, 0, .7f); Vector3 dir = Flat(P.transform.position - transform.position); var lean = Quaternion.AngleAxis(17, Vector3.Cross(Vector3.up, dir));
            Quaternion r0 = transform.rotation; for (float t = 0; t < 1; t += Time.deltaTime / 1.5f) { transform.rotation = Quaternion.Slerp(r0, lean * r0, t * t * (3 - 2 * t)); yield return null; }
            roll = Sound.I.Loop("snow_roll", transform.position, .6f); roll.Volume = .35f;
            while (Time.time < start + 30 && House.I.Claire == House.Outside)
            {
                float dt = Time.deltaTime; Vector3 to = P.transform.position - transform.position; float d = Flat(to).magnitude, mine = Flat(P.Velocity).magnitude; dir = Flat(to).normalized;
                bool facing = Looked(transform.position, 40); lookFor = facing ? lookFor + dt : 0;
                // standing her ground lets it come all the way; turning back on it ends it at once
                if (facing && (d < 3.2f || lookFor > .35f && Time.time > start + 3.5f && d < 9)) { burst = true; break; }
                float want = facing ? 4.8f : Mathf.Clamp(mine + .35f, 1.2f, 3.6f); if (d < (facing ? 2.6f : 1.8f)) want = 0; speed = Mathf.MoveTowards(speed, want, (want > speed ? 2.4f : 5) * dt);
                Vector3 p = transform.position + dir * speed * dt; p.y = Ground(p); transform.position = p; transform.rotation = Quaternion.AngleAxis(17 + speed * 1.5f, Vector3.Cross(Vector3.up, dir)) * Quaternion.LookRotation(dir);
                if (roll?.Source) { roll.Source.transform.position = p + Vector3.up * .4f; roll.Volume = Mathf.Lerp(roll.Volume, speed > .3f ? (facing ? .55f : 1) : .15f, 1 - Mathf.Exp(-5 * dt)); roll.Source.pitch = .85f + speed * .06f; }
                yield return null;
            }
            roll?.Stop(burst ? .15f : 1.5f); roll = null;
            if (burst) yield return Burst(); else { while (Looked(transform.position, 50)) yield return null; Show(false); }
            // put back, unseen: it is only ever found where it belongs
            while (Looked(Home, 62) && Vector3.Distance(P.transform.position, Home) < 40) yield return null;
            transform.localPosition = home; transform.localRotation = rest; Show(true); if (body) body.enabled = true; Busy = false;
            float until = Time.time + 300; while (Time.time < until && !(Looked(Home, 25) && Distance < 25)) yield return null; if (Time.time < until && Journal.I && !test) Journal.I.Resolve("snowman");
        }
        IEnumerator Burst()
        {
            var c = P.cam.transform; Vector3 at = transform.position + Vector3.up * .9f; Sound.I.Play("snowman_howl", at); if (Stress.I) Stress.I.Add(.6f); yield return new WaitForSeconds(.55f);
            Show(false); Sound.I.Play("snow_burst", at); Sound.I.Play("snow_burst", c.position - c.forward * 2.5f + Vector3.up * .3f, .7f, .28f); Sound.I.Play("snow_gust", c.position - c.forward * 6, .6f, .35f); Blast(at, c.position);
            if (Journal.I && !test) Journal.I.Note("snowman"); yield return new WaitForSeconds(3);
        }
        void Show(bool on) { foreach (var g in parts) if (g) g.SetActive(on); }
        /// The snow comes at her and goes past: a dense fast spray aimed at her eyes, and a slower cloud that hangs and settles.
        void Blast(Vector3 at, Vector3 eye)
        {
            void One(int n, Vector2 speed, Vector2 size, Vector2 life, float spread, float drag)
            {
                var g = new GameObject("snow burst"); g.transform.position = at; g.transform.rotation = Quaternion.LookRotation(eye + Vector3.down * .2f - at); var s = g.AddComponent<ParticleSystem>(); s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var m = s.main; m.loop = false; m.duration = .2f; m.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y); m.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y); m.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y); m.gravityModifier = .35f; m.maxParticles = n; m.simulationSpace = ParticleSystemSimulationSpace.World; m.playOnAwake = false;
                var e = s.emission; e.rateOverTime = 0; e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)n) }); var sh = s.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = spread; sh.radius = .45f;
                var l = s.limitVelocityOverLifetime; l.enabled = true; l.limit = 1.2f; l.dampen = drag; var ns = s.noise; ns.enabled = true; ns.strength = .6f; ns.frequency = .8f;
                var col = s.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.8f, .6f), new GradientAlphaKey(0, 1) }); col.color = gr;
                var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = flake; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.maxParticleSize = 1.5f; s.Play(); Destroy(g, life.y + .5f);
            }
            One(1400, new Vector2(7, 17), new Vector2(.015f, .05f), new Vector2(1.1f, 2.2f), 24, .03f); One(260, new Vector2(1.5f, 5), new Vector2(.12f, .5f), new Vector2(2.5f, 4.5f), 50, .12f);
        }
        float Ground(Vector3 p) { foreach (var h in Physics.RaycastAll(p + Vector3.up * 3, Vector3.down, 8, ~(1 << 2), QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(transform) && h.collider.GetComponent<TerrainCollider>()) return h.point.y; return p.y; }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        /// Developer tools: stop whatever it is doing and put it back.
        public void Restore() { StopAllCoroutines(); roll?.Stop(.3f); roll = null; transform.localPosition = home; transform.localRotation = rest; Show(true); if (body) body.enabled = true; Busy = false; }
    }
}
