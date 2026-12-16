using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  06  The Balancing Act
    /// A rope across a room. A third of the way over, the floor goes. Very hard to fall off unless she wants to (hold F).
    public class RopeWalk : MonoBehaviour, IMotion
    {
        public Transform a, b; public float height = .6f, dropAt = .33f, below = 350; public Transform[] floorPanels = new Transform[0]; public GameObject farWorld;
        float s, balance, vel, wind, gust, stepAcc; bool dropped, falling, done; LoopHandle windLoop, birds; PlayerController pc; float holdF;
        void Start() { pc = PlayerController.I; farWorld.SetActive(false); StartCoroutine(Begin()); }
        IEnumerator Begin() { yield return new WaitUntil(() => Look.Ready); pc = PlayerController.I; pc.Motion = this; Place(); }
        Vector3 Point(float k) => Vector3.Lerp(a.position, b.position, k);
        void Place() { var p = Point(s); pc.Teleport(p + Vector3.up * .02f); }
        public void Move(PlayerController p, Vector2 input, bool fast, bool crouch, float dt)
        {
            if (falling || done) return; float len = Vector3.Distance(a.position, b.position); float fwd = input.y; var dir = (b.position - a.position).normalized; if (Vector3.Dot(p.cam.transform.forward, dir) < 0) fwd = -fwd;
            float move = Mathf.Clamp(fwd, -1, 1) * .55f * dt; s = Mathf.Clamp01(s + move / len); stepAcc += Mathf.Abs(move); if (stepAcc > .42f) { stepAcc = 0; Sound.I.Play("rope_strain", Point(s), .55f + Random.value * .3f); }
            // balance: a wobble that grows with speed and wind, pulled back hard by an invisible hand; A and D lean
            gust = Mathf.MoveTowards(gust, (Mathf.PerlinNoise(Time.time * .25f, 3) - .45f) * (dropped ? 1.6f : .6f), dt); float push = (Mathf.PerlinNoise(Time.time * .9f, 7) - .5f) * (.8f + Mathf.Abs(move) / dt * 2) + gust - input.x * 1.6f;
            vel += (push * 1.4f - balance * 5.5f - vel * 2.8f) * dt; balance += vel * dt; float lim = 1;
            holdF = Keyboard.current != null && Keyboard.current.fKey.isPressed ? holdF + dt : 0; if (holdF > 0) { vel += 3.5f * dt * Mathf.Sign(balance == 0 ? 1 : balance); }
            p.Roll = balance * 14; p.Offset = new Vector3(balance * .12f, 0, 0); Place();
            if (!dropped && s > dropAt) StartCoroutine(Drop());
            if (Mathf.Abs(balance) > lim && dropped) StartCoroutine(Fall()); else if (Mathf.Abs(balance) > lim) { balance = 0; vel = 0; Sound.I.Play("rope_strain", Point(s), 1); }
            if (s >= .999f) { done = true; p.Motion = null; p.Roll = 0; p.Offset = Vector3.zero; p.Teleport(b.position + dir * 1.2f); windLoop?.Stop(3); }
        }
        IEnumerator Drop()
        {
            dropped = true; Sound.I.Play("floor_open", Point(.6f) - Vector3.up * .5f); farWorld.SetActive(true); Perception.I.Pulse(Sense.Shake, .6f, .05f, .6f, 1.5f);
            var from = new Quaternion[floorPanels.Length]; for (int i = 0; i < floorPanels.Length; i++) from[i] = floorPanels[i].localRotation;
            for (float t = 0; t < 1.6f; t += Time.deltaTime) { for (int i = 0; i < floorPanels.Length; i++) { float k = Mathf.Clamp01((t - i * .05f) / 1.1f); floorPanels[i].localRotation = from[i] * Quaternion.Euler(k * k * 96 * (i % 2 == 0 ? 1 : -1), 0, 0); } yield return null; }
            windLoop = Sound.I.Loop("wind_height", Point(.6f) - Vector3.up * 30, 3); birds = Sound.I.Loop("birds_below", Point(.5f) - Vector3.up * below * .5f, 6); Sound.I.Play("wind_gust", Point(.5f) - Vector3.up * 10);
            Perception.I.farStart = 60; Perception.I.farEnd = 900; yield return new WaitForSeconds(.8f); Look.Say("vo_claire_dont_look_down");
        }
        IEnumerator Fall()
        {
            falling = true; pc.Motion = new Plunge(); Sound.I.Play("fall_rush", pc.cam.transform.position); Sound.I.Duck(SoundGroup.Voice, 0, .2f); windLoop?.Stop(.5f); var rush = Sound.I.Loop("wind_height", pc.cam.transform.position, .3f); if (rush != null) rush.Follow = pc.cam.transform;
            Perception.I.Set(Sense.Fov, 22, 1.5f); Perception.I.Set(Sense.Shake, 1, 1); Perception.I.Set(Sense.Aberration, .6f, 2); Perception.I.Set(Sense.Distort, .3f, 2);
            Sound.I.Play("claire_gasp", pc.cam.transform.position); yield return new WaitForSeconds(6.2f); StartCoroutine(Game.I.UI.Fade(1, .8f)); yield return new WaitForSeconds(.9f); Game.I.Restart();
        }
        /// Free fall: she tips forwards and down; she can still look.
        class Plunge : IMotion
        {
            float vy, roll; public void Move(PlayerController p, Vector2 i, bool f, bool c, float dt) { vy = Mathf.Max(vy - 9.81f * dt * 1.2f, -52); roll += dt * 9; p.Roll = Mathf.Sin(roll * .3f) * 24; p.Body.enabled = false; p.transform.position += new Vector3(0, vy * dt, 0) + p.transform.forward * dt * .8f; p.Look(p.Yaw, Mathf.MoveTowards(p.Pitch, 58, dt * 30)); }
        }
        void OnDestroy() { if (pc) { pc.Motion = null; pc.Roll = 0; pc.Offset = Vector3.zero; } }
    }
}
