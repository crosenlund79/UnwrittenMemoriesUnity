using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  08  The Sound Maze
    /// Near-dark corridors where hearing is all she has. A music box at the way out; things in the walls, and something close behind.
    public class SoundMaze : MonoBehaviour
    {
        public Vector2Int size = new(6, 6); public float cell = 2.4f; public Vector3 origin; public Vector2Int exit; public Transform beacon; public Light exitLight;
        public Vector3[] whisperSpots = new Vector3[0], cryingSpots = new Vector3[0], laughSpots = new Vector3[0]; public Vector3 clownSpot;
        readonly HashSet<Vector2Int> visited = new(); LoopHandle box; float nextFar, nextClose, quietUntil, lastStep; bool clown, follower, out_; Queue<Vector3> trail = new(); int events;
        IEnumerator Start() { yield return new WaitUntil(() => Look.Ready); box = Sound.I.Loop("music_box", beacon.position, 3); nextFar = Time.time + 8; nextClose = Time.time + 40; if (exitLight) exitLight.intensity = 0; PlayerController.I.Step += OnStep; }
        void OnDestroy() { if (PlayerController.I) PlayerController.I.Step -= OnStep; }
        Vector2Int Cell(Vector3 p) => new(Mathf.FloorToInt((p.x - origin.x) / cell), Mathf.FloorToInt((p.z - origin.z) / cell));
        Vector3 Behind(float d, float side = 0) { var c = Look.Cam; var f = Vector3.ProjectOnPlane(c.forward, Vector3.up).normalized; return c.position - f * d + Vector3.Cross(Vector3.up, f) * side; }
        void OnStep(float v)
        {
            trail.Enqueue(PlayerController.I.transform.position); while (trail.Count > 5) trail.Dequeue();
            // footsteps that are not hers: a few strides behind, a beat late, and they stop when she does
            if (follower && trail.Count >= 4 && Time.time > quietUntil) StartCoroutine(Echo(trail.Peek()));
        }
        IEnumerator Echo(Vector3 at) { yield return new WaitForSeconds(Random.Range(.28f, .42f)); Sound.I.Play("bare_step", at, .5f); }
        void Update()
        {
            if (!Look.Ready || box == null || out_) return; var c = Cell(PlayerController.I.transform.position); if (visited.Add(c)) OnCell(c);
            if (c == exit) { StartCoroutine(Out()); return; }
            if (Time.time < quietUntil) return;
            if (Time.time > nextFar) { nextFar = Time.time + Random.Range(9, 18); int k = Random.Range(0, 3); var spots = k == 0 ? whisperSpots : k == 1 ? cryingSpots : laughSpots; if (spots.Length > 0) Sound.I.Play(k == 0 ? "whispers_close" : k == 1 ? "child_crying" : "girl_giggle", spots[Random.Range(0, spots.Length)], .9f); }
            if (Time.time > nextClose && visited.Count > 6) { nextClose = Time.time + Random.Range(28, 50); if (Random.value < .5f) Sound.I.Play("breath_behind", Behind(.55f), .8f); else Sound.I.Play("whisper_ear", Behind(.35f, Random.value < .5f ? -.25f : .25f), .8f); }
        }
        void OnCell(Vector2Int c)
        {
            int n = visited.Count;
            if (n == 5) follower = true;
            if (n == 9) StartCoroutine(Silence(7));
            if (n == 13 && !clown) { clown = true; Sound.I.Play("clown_beep", clownSpot, 1); }
            if (n == 17) { follower = false; Sound.I.Play("breath_behind", Behind(.5f), 1); }
            if (n == 21) StartCoroutine(Silence(5));
        }
        IEnumerator Silence(float s) { quietUntil = Time.time + s; Sound.I.Duck(SoundGroup.Ambience, 0, .4f); box.Volume = 0; yield return new WaitForSeconds(s); Sound.I.Duck(SoundGroup.Ambience, 1, 3); for (float t = 0; t < 3; t += Time.deltaTime) { box.Volume = t / 3; yield return null; } box.Volume = 1; }
        IEnumerator Out() { out_ = true; follower = false; box.Stop(4); Sound.I.Duck(SoundGroup.Ambience, .2f, 4); if (exitLight) { float to = 400; for (float t = 0; t < 4; t += Time.deltaTime) { exitLight.intensity = to * t / 4; yield return null; } } }
    }
}
