using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Finds the interactable under the gaze, with a little forgiveness, and keeps the prompt quiet otherwise.
    public class Interactor : MonoBehaviour
    {
        public float reach = 1.9f; Interactable now; PlayerController pc;
        void Awake() => pc = GetComponent<PlayerController>();
        void OnDisable() { now = null; if (Game.I && Game.I.UI) Game.I.UI.Prompt(null); }
        void Update()
        {
            Interactable hit = null;
            if (!pc.Locked && PlayerController.Captured)
            {
                var r = new Ray(pc.cam.transform.position, pc.cam.transform.forward); int mask = ~(1 << gameObject.layer);
                if (Physics.Raycast(r, out var h, reach, mask, QueryTriggerInteraction.Collide)) hit = h.collider.GetComponentInParent<Interactable>();
                if (!hit && Physics.SphereCast(r, .09f, out h, reach, mask, QueryTriggerInteraction.Collide)) hit = h.collider.GetComponentInParent<Interactable>();
                if (hit && !hit.Available) hit = null;
            }
            if (hit != now) { now = hit; Game.I.UI.Prompt(now ? now.prompt : null); }
            if (now && (Keyboard.current?.eKey.wasPressedThisFrame == true || Mouse.current?.leftButton.wasPressedThisFrame == true || Gamepad.current?.buttonSouth.wasPressedThisFrame == true))
            { now.Use(); Game.I.UI.Prompt(now && now.Available ? now.prompt : null); }
        }
    }
}
