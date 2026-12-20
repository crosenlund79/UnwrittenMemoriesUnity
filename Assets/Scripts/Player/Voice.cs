using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// F: Claire calls out. Nobody reliably answers.
    public class Voice : MonoBehaviour
    {
        static readonly string[] Dan = { "c_call_d1", "c_call_d2", "c_call_d3" }, Em = { "c_call_e1", "c_call_e2", "c_call_e3" }, Out = { "c_call_o1", "c_call_o2" }; int d, e, o; float next;
        void Update()
        {
            if (PlayerController.I.Locked || Time.time < next || Dialogue.I.ClaireSpeaking || !(Keyboard.current?.fKey.wasPressedThisFrame == true || Gamepad.current?.buttonWest.wasPressedThisFrame == true)) return; Call();
        }
        public void Call()
        {
            next = Time.time + 2.5f; var ev = Game.I.Property.evening; Vector3 p = transform.position; string id;
            if (ev.forest.Depth > .02f) id = Out[o++ % Out.Length]; else if ((ev.emily.transform.position - p).sqrMagnitude < (ev.daniel.transform.position - p).sqrMagnitude) id = Em[e++ % Em.Length]; else id = Dan[d++ % Dan.Length];
            Dialogue.I.Claire(id, 3); ev.Answer(id);
        }
    }
}
