using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// The mannequins of the maze. Seen through the camera they live a little; never come nearer while watched. One of them does not move at all.
    public class MannequinMaze : MonoBehaviour
    {
        public Mannequin[] figures = new Mannequin[0]; public Mannequin glowing; public Transform deep; public float stepNearer = .35f, maxNearer = 1.6f;
        readonly HashSet<Mannequin> seenMoving = new(); float watched, glowWatch, saidAt = -1; bool armed, sprung, wasObserving; Vector3[] home; float[] nextStep; Plane[] frustum = new Plane[6];
        void Start() { home = new Vector3[figures.Length]; nextStep = new float[figures.Length]; for (int i = 0; i < figures.Length; i++) { home[i] = figures[i].transform.position; nextStep[i] = Time.time + Random.Range(8, 20); } }
        bool InFrame(Component c, float within) { var cam = PlayerController.I.cam; GeometryUtility.CalculateFrustumPlanes(cam, frustum); var b = new Bounds(c.transform.position + Vector3.up * 1, new Vector3(.5f, 1.8f, .5f)); return GeometryUtility.TestPlanesAABB(frustum, b) && Vector3.Distance(cam.transform.position, b.center) < within && Look.Clear(b.center + Vector3.up * .5f, c.transform); }
        void Update()
        {
            if (!Look.Ready || sprung) return; bool obs = Viewfinder.Observing; if (obs) watched += Time.deltaTime;
            for (int i = 0; i < figures.Length; i++)
            {
                var m = figures[i]; bool inView = InFrame(m, 16); m.life = Mathf.MoveTowards(m.life, obs && inView ? 1 : 0, Time.deltaTime * (obs ? .8f : 3));
                if (obs && inView && m.life > .6f) { seenMoving.Add(m); if (saidAt < 0 && watched > 2.5f) { saidAt = Time.time; Look.Say("vo_claire_they_moved", .6f); } if (Random.value < Time.deltaTime * .35f) Sound.I.Play(Random.value < .5f ? "mannequin_creak" : "mannequin_fingers", m.transform.position + Vector3.up * 1.2f, .7f); }
                // unseen and some way off, one shuffles a little nearer
                if (!inView && Time.time > nextStep[i] && Look.Flat(m.transform.position) > 3.2f && Look.Flat(m.transform.position) < 11 && Vector3.Distance(m.transform.position, home[i]) < maxNearer)
                { var to = PlayerController.I.transform.position - m.transform.position; to.y = 0; if (!Physics.Raycast(m.transform.position + Vector3.up, to.normalized, stepNearer + .4f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { m.transform.position += to.normalized * stepNearer; m.transform.rotation = Quaternion.Slerp(m.transform.rotation, Quaternion.LookRotation(to), .3f); Sound.I.Play("mannequin_step", m.transform.position, .45f); } nextStep[i] = Time.time + Random.Range(10, 24); }
            }
            armed = armed || (watched > 6 && seenMoving.Count >= 2);
            if (glowing && armed)
            {
                bool g = obs && InFrame(glowing, 12) && Look.Angle(glowing.transform.position + Vector3.up * 1.3f) < 14; if (g) glowWatch += Time.deltaTime;
                if (wasObserving && !obs && glowWatch > 1.2f) StartCoroutine(Lunge());
            }
            wasObserving = obs;
        }
        IEnumerator Lunge()
        {
            sprung = true; var m = glowing; var cam = Look.Cam; Sound.I.Play("wood_crack", m.transform.position + Vector3.up * 1.2f); Sound.I.Play("lunge_rush", m.transform.position + Vector3.up); m.Snap(MPose.Lunge());
            Perception.I.Pulse(Sense.Aberration, .7f, .03f, .3f, 1);
            Vector3 dir = Vector3.zero; float speed = 0; foreach (var f in figures) f.life = 0;
            while (true)
            {
                Vector3 to = cam.position - (m.transform.position + Vector3.up * 1.45f); float d = to.magnitude; dir = to / d; speed = Mathf.Min(17, speed + 90 * Time.deltaTime);
                m.transform.position += dir * speed * Time.deltaTime; m.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, Vector3.up)); if (d < 1.35f) break; yield return null;
            }
            var burst = new GameObject("dust").AddComponent<GrainBurst>(); burst.transform.position = m.transform.position; burst.grain = dustMaterial; burst.Burst(m.GetComponentsInChildren<Renderer>(), dir * speed * .85f, PlayerController.I.transform);
            m.gameObject.SetActive(false); Sound.I.Play("dust_rush", cam.position + dir * .5f); Sound.I.Play("dust_rush", cam.position - dir * 1.5f, .6f, .35f); Perception.I.Pulse(Sense.Shake, .5f, .02f, .2f, .8f); Perception.I.Pulse(Sense.Dark, .45f, .06f, .3f, 1.2f);
            yield return new WaitForSeconds(3); Sound.I.Play("dust_settle", cam.position + Vector3.down, .5f);
        }
        public Material dustMaterial;
    }
}
