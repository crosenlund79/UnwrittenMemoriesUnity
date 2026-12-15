using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// The one thing that happens in the hospital room. A trolley rolls past in the corridor and stops outside.
    /// Later, with the bathroom door shut, someone tries its handle. Nothing is ever there.
    public class HospitalEvent : MonoBehaviour
    {
        public Transform trolleyFrom, trolleyTo, bathroomDoor; public Door bathroom; public Lamp lamp; public UnseenShift shift; public Transform curtain;
        public float firstDelay = 38; public bool Finished { get; private set; } public int Stage { get; private set; }
        public void Begin() => StartCoroutine(Run());
        IEnumerator Run()
        {
            yield return new WaitForSeconds(firstDelay); Stage = 1;
            var h = Sound.I.Loop("trolley_roll", trolleyFrom.position, 2.5f); float len = 11;
            for (float t = 0; t < len; t += Time.deltaTime) { float k = t / len; h.MoveTo(Vector3.Lerp(trolleyFrom.position, trolleyTo.position, 1 - (1 - k) * (1 - k))); h.Volume = Mathf.Lerp(1, .6f, Mathf.InverseLerp(.8f, 1, k)); yield return null; }
            h.Stop(.15f); Sound.I.Play("trolley_stop", trolleyTo.position); if (lamp) lamp.Dip(.16f); if (shift) shift.Arm(); Stage = 2;
            yield return new WaitForSeconds(Random.Range(16f, 22f));
            float wait = 0; while (wait < 45 && PlayerController.I && Near(bathroomDoor.position, 1.4f)) { wait += Time.deltaTime; yield return null; } // never in the player's face
            Stage = 3; if (bathroom.open) { Sound.I.Play("curtain", curtain ? curtain.position : bathroomDoor.position); }
            else { Sound.I.Play("handle_turn", bathroomDoor.position); }
            yield return new WaitForSeconds(7); Sound.I.Play("fabric_shift", bathroomDoor.position, .7f); Finished = true; Stage = 4; if (Game.I.Mode == PlayMode.Story) { Game.I.State.hospitalEventSeen = true; Game.I.State.Save(); }
        }
        static bool Near(Vector3 p, float d) => (PlayerController.I.transform.position + Vector3.up - p).magnitude < d;
    }
}
