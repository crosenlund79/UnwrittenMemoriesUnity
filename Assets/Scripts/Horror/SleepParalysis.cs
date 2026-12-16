using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    public class SleepParalysis : MonoBehaviour
    {
        public Transform head, door, seat, figure; public SoftBed mattress, blanket; public Light lamp; public Transform[] path = new Transform[0]; public Transform standAt;
        PlayerController pc; bool tried, released; float strain; LoopHandle room, drone;
        void Start() { StartCoroutine(Run()); }
        IEnumerator Run()
        {
            yield return new WaitUntil(() => Look.Ready); pc = PlayerController.I; pc.Anchor = head; pc.Limits = new Vector4(0, 62, -8, 70); pc.Look(0, 28); pc.Offset = Vector3.zero; if (figure) figure.gameObject.SetActive(false);
            Perception.I.Set(Sense.Dark, .5f, 0); Perception.I.Set(Sense.Dark, 0, 5); Perception.I.Set(Sense.Blur, .6f, 0); Perception.I.focusDistance = .5f; Perception.I.Set(Sense.Blur, 0, 6); Sound.I.Play("claire_wake", head.position, .8f);
            yield return new WaitForSeconds(7);
            Game.I.UI.Subtitle("She cannot move. She can only look."); yield return new WaitForSeconds(4); Game.I.UI.Subtitle(null); yield return new WaitForSeconds(3);
            // someone in the house; the door; steps across the room
            Sound.I.Play("door_creak", door.position, .7f); yield return new WaitForSeconds(2.8f); drone = Sound.I.Loop("pressure_drone", head.position + Vector3.up, 8);
            for (int i = 0; i < path.Length; i++) { Sound.I.Play("bedroom_step", path[i].position, .45f + .4f * i / path.Length); yield return new WaitForSeconds(Mathf.Lerp(1.1f, 1.6f, i / (float)path.Length)); }
            yield return new WaitForSeconds(2.5f);
            // it sits down
            Sound.I.Play("mattress_sit", seat.position); if (figure) { figure.gameObject.SetActive(true); var mq = figure.GetComponent<Mannequin>(); if (mq) mq.Snap(MPose.Sit()); } var local = mattress.transform.InverseTransformPoint(seat.position); mattress.dent = local; blanket.dent = blanket.transform.InverseTransformPoint(seat.position);
            for (float t = 0; t < .9f; t += Time.deltaTime) { float k = Mathf.SmoothStep(0, 1, t / .9f); mattress.depth = blanket.depth = .1f * k; pc.Roll = -4 * k; pc.Offset = new Vector3(-.02f, -.03f, 0) * k; yield return null; }
            Perception.I.Set(Sense.Tunnel, .5f, 6); pc.LookGain = .4f; var breath = Sound.I.Loop("breath_close", seat.position + Vector3.up * .9f, 2);
            for (float t = 0; t < 16; t += Time.deltaTime) { if (breath != null) breath.MoveTo(Vector3.Lerp(seat.position + Vector3.up * .9f, head.position + (seat.position - head.position).normalized * .4f + Vector3.up * .1f, t / 16)); if (t > 6 && t - Time.deltaTime <= 6) Sound.I.Play("whisper_ear", head.position + (seat.position - head.position).normalized * .3f, .9f); if (t > 11 && t - Time.deltaTime <= 11) Sound.I.Play("whispers_close", head.position + Vector3.up * .3f, .6f); yield return null; }
            Perception.I.Pulse(Sense.Dark, .9f, 1.5f, 1.2f, 2); yield return new WaitForSeconds(1.6f); breath?.Stop(.1f); if (figure) figure.gameObject.SetActive(false); Sound.I.Play("mattress_rise", seat.position, .6f);
            for (float t = 0; t < 1.5f; t += Time.deltaTime) { float k = 1 - t / 1.5f; mattress.depth = blanket.depth = .1f * k; pc.Roll = -4 * k; pc.Offset = new Vector3(-.02f, -.03f, 0) * k; yield return null; } mattress.depth = blanket.depth = 0;
            drone?.Stop(10); yield return new WaitForSeconds(3);
            // control returns a little at a time
            for (float t = 0; t < 8; t += Time.deltaTime) { float k = t / 8; pc.LookGain = Mathf.Lerp(.4f, 1, k); pc.Limits = new Vector4(0, Mathf.Lerp(62, 140, k), Mathf.Lerp(-8, -40, k), 80); yield return null; }
            Perception.I.Set(Sense.Tunnel, 0, 4); Game.I.UI.Subtitle("Move to get up."); released = true;
        }
        void Update()
        {
            if (!pc) return; var mv = pc.LastInput;
            if (!released && mv.sqrMagnitude > .1f) { strain += Time.deltaTime; Perception.I.Set(Sense.Shake, .15f, .1f); if (strain > .8f && !tried) { tried = true; Sound.I.Play("breath_panic", head.position, .5f); Look.Say("vo_claire_cant_move", .8f); } } else Perception.I.Set(Sense.Shake, 0, .4f);
            if (released && mv.sqrMagnitude > .1f) { released = false; Game.I.UI.Subtitle(null); StartCoroutine(GetUp()); }
        }
        IEnumerator GetUp() { Perception.I.Pulse(Sense.Dark, 1, .5f, .4f, .8f); yield return new WaitForSeconds(.55f); pc.Anchor = null; pc.Limits = null; pc.Roll = 0; pc.Offset = Vector3.zero; pc.LookGain = 1; pc.Place(standAt.position, standAt.eulerAngles.y); enabled = false; }
        void OnDestroy() { if (pc) { pc.Anchor = null; pc.Limits = null; pc.Roll = 0; pc.Offset = Vector3.zero; pc.LookGain = 1; } }
    }
}
