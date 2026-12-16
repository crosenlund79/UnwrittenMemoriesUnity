using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  07  The Drowning
    /// The passage narrows and the water comes up with her. Below the surface sound goes thick and slow, and she has to swim.
    public class Drowning : MonoBehaviour, IMotion
    {
        public Transform water, start, end, air; public float rise = 1.6f, floorAt = 0, endLevel = 2.6f; public float[] gates = { .2f, .45f, .7f };
        float level, progress; bool under, swimming, out_; LoopHandle inflow, uw, tunnel; float nextBubble, panicAt; PlayerController pc; Vector3 v;
        bool begun; void Begin() { begun = true; pc = PlayerController.I; level = water.position.y; inflow = Sound.I.Loop("water_inflow", start.position + Vector3.up, 3); tunnel = Sound.I.Loop("tunnel_water", (start.position + end.position) / 2, 4); }
        void Update()
        {
            if (!Look.Ready || out_) return; if (!begun) Begin(); pc = PlayerController.I; var cam = pc.cam.transform;
            Vector3 se = end.position - start.position; progress = Mathf.Clamp01(Vector3.Dot(pc.transform.position - start.position, se) / se.sqrMagnitude);
            // the water keeps a little ahead of her: atmospheric, not a race
            float want = floorAt + Mathf.Lerp(.05f, endLevel, Mathf.SmoothStep(0, 1, progress * 1.15f)); level = Mathf.Max(level, Mathf.MoveTowards(level, want, Time.deltaTime * .12f)); level = Mathf.MoveTowards(level, Mathf.Max(level, floorAt + Time.timeSinceLevelLoad * .004f), Time.deltaTime);
            var wp = water.position; wp.y = level; water.position = wp; if (inflow != null) inflow.MoveTo(new Vector3(cam.position.x, level, cam.position.z) + se.normalized * 4);
            float depth = level - (pc.transform.position.y); bool deep = depth > 1.25f; if (deep != swimming) { swimming = deep; pc.Motion = deep ? this : null; if (deep) v = Vector3.zero; }
            bool u = cam.position.y < level - .03f; if (u != under) { under = u; Under(u); }
            if (!under && depth > .9f && Time.time > panicAt) { panicAt = Time.time + Random.Range(5, 9); Sound.I.Play("breath_panic", cam.position, .8f); }
            if (under && Time.time > nextBubble) { nextBubble = Time.time + Random.Range(2.2f, 4.5f); Sound.I.Play("bubbles", cam.position + cam.forward * .2f); }
            if (air && Vector3.Distance(cam.position, air.position) < 1.4f && !under && progress > .9f) StartCoroutine(Out());
        }
        void Under(bool u)
        {
            if (u) { Sound.I.Play("submerge", Look.Cam.position); Sound.I.Muffle(650, .25f); Perception.I.Set(Sense.Underwater, 1, .3f); Perception.I.Set(Sense.Tunnel, .5f, 1); uw = Sound.I.Loop("underwater", Look.Cam.position, .5f); if (uw != null) uw.Follow = Look.Cam; Sound.I.Duck(SoundGroup.Ambience, .3f, .4f); }
            else { Sound.I.Play("surface_gasp", Look.Cam.position); Sound.I.Muffle(22000, .4f); Perception.I.Set(Sense.Underwater, 0, .4f); Perception.I.Set(Sense.Tunnel, 0, 1.5f); uw?.Stop(.4f); Sound.I.Duck(SoundGroup.Ambience, 1, 1); }
        }
        public void Move(PlayerController p, Vector2 input, bool fast, bool crouch, float dt)
        {
            var cam = p.cam.transform; Vector3 want = (cam.forward * input.y + cam.right * input.x) * (fast ? 1.5f : 1.05f); if (Keyboard.current != null) { if (Keyboard.current.spaceKey.isPressed) want.y += 1; if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.cKey.isPressed) want.y -= 1; }
            float headroom = level - (p.transform.position.y + p.eye); if (headroom < .15f && want.y > 0) want.y *= Mathf.Clamp01(headroom / .15f);   // floats up to the surface and no further
            v = Vector3.Lerp(v, want, 1 - Mathf.Exp(-2.2f * dt)); v.y += (headroom > .3f ? .25f : -.15f) * dt; p.Body.Move(v * dt);
        }
        IEnumerator Out() { out_ = true; pc.Motion = null; inflow?.Stop(3); tunnel?.Stop(5); Perception.I.Set(Sense.Underwater, 0, .5f); Sound.I.Muffle(22000, .5f); yield return new WaitForSeconds(1.5f); Look.Say("vo_claire_need_air"); }
        void OnDestroy() { if (PlayerController.I) PlayerController.I.Motion = null; }
    }
}
