using System;
using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// A real door on real hinges, shared by everyone who lives here. Claire opens it away from herself; the family just opens it.
    /// A leaf never passes through anything: what is in its way (furniture, another door, Claire) stops it, with the knock of wood on wood.
    /// Every movement has its sound, placed on the leaf and timed to it: latch, hinges, strain, the close or the slam.
    public class Door : Interactable
    {
        public Transform leaf; public float angle = 92, seconds = 1.3f; public bool locked, open, heavy; public string lockedLine;
        [Tooltip("Outbuildings and cupboards: an iron latch and older hinges.")] public bool rustic;
        bool moving; float now; Coroutine swing; Collider[] own; BoxCollider body; static readonly Collider[] hits = new Collider[12];
        /// Raised every frame a leaf moves, so that lamps nearby redraw their shadows.
        public static event Action<Vector3> Moved;
        /// Claire has opened or shut it herself.
        public static event Action<Door> Used;
        public bool Ajar => Mathf.Abs(now) > 12; public override bool Available => enabled && !moving; public bool Moving => moving; public float Angle => now;
        public Vector3 Handle => leaf.position + leaf.right * .5f + Vector3.up;
        /// The narrative lock as the story keeps it; developer tools may lift it for a look, and put it back.
        public bool Overridden { get; private set; } bool kept;

        void Awake() { own = GetComponentsInChildren<Collider>(true); body = leaf ? leaf.GetComponent<BoxCollider>() : null; if (open) Set(angle); prompt = open ? "Close" : "Open"; }
        void Set(float a) { now = a; leaf.localRotation = Quaternion.Euler(0, a, 0); }
        public override void Use()
        {
            if (locked) { StartCoroutine(Rattle()); return; }
            float side = 1; if (PlayerController.I) side = transform.InverseTransformPoint(PlayerController.I.transform.position).z > 0 ? 1 : -1;
            Go(!open, Mathf.Abs(angle) * side, seconds, 1, .5f); Used?.Invoke(this);
        }
        /// Opened or shut by someone Claire cannot see, towards the side they are coming from.
        public void Set(bool o, Vector3 from, float volume = 1) { if (o == open && !moving) return; float side = transform.InverseTransformPoint(from).z > 0 ? 1 : -1; Go(o, Mathf.Abs(angle) * side, seconds * 1.1f, volume, .45f); }
        public void Snap(bool o, float a = 0) { open = o; Set(o ? a == 0 ? angle : a : 0); prompt = o ? "Close" : "Open"; }
        /// Shut, hard, by nobody. force 1 is a slam that shakes the frame.
        public void Slam(float force = 1) { if (!open && !moving) return; Go(false, 0, Mathf.Lerp(.9f, .16f, force), 1, force); }
        /// Something on the other side, from where Claire is not.
        public void Knock(Vector3 claire) { float side = transform.InverseTransformPoint(claire).z > 0 ? -1 : 1; Sound.I.Play("door_knock", transform.TransformPoint(new Vector3(.45f, 1.25f, side * .25f))); StartCoroutine(Shudder(1.1f, .55f)); }
        void Go(bool o, float to, float s, float volume, float force) { open = o; prompt = o ? "Close" : "Open"; if (swing != null) StopCoroutine(swing); swing = StartCoroutine(Swing(o ? to : 0, s, volume, force)); }

        /// Would the leaf at this angle touch anything but its own frame and the floor?
        bool Blocked(float a)
        {
            if (!body) return false; Vector3 c = body.center, s = body.size; var q = transform.rotation * Quaternion.Euler(0, a, 0); Vector3 centre = leaf.parent.TransformPoint(Quaternion.Euler(0, a, 0) * new Vector3(c.x + .03f, c.y + .02f, c.z));
            Vector3 half = Vector3.Scale(new Vector3(Mathf.Max(.05f, s.x - .16f), s.y - .14f, .035f), leaf.lossyScale) / 2; int n = Physics.OverlapBoxNonAlloc(centre, half, hits, q, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var h = hits[i]; if (Array.IndexOf(own, h) >= 0 || h.name == "wall" || h.GetComponentInParent<Surface>() && h.bounds.size.y < .2f) continue; return true; } return false;   // the frame it hangs in is not in its way; walls further round are kept clear by its angle
        }
        IEnumerator Swing(float to, float s, float volume, float force)
        {
            moving = true; bool closing = Mathf.Approximately(to, 0), slam = closing && force > .8f, wasShut = !Ajar; Vector3 at = Handle;
            if (!closing && wasShut) Sound.I.Play(rustic ? "door_locked" : "door_latch", at, (rustic ? .35f : .8f) * volume);
            if (!slam) Sound.I.Play(closing ? "door_creak" : "door_open", at, (closing ? .5f : 1) * volume, wasShut ? .08f : 0, rustic ? .9f : 1);
            if ((heavy || rustic || force > .6f) && !slam) Sound.I.Play("door_strain", at, .55f * volume, .2f);
            float from = now; bool hit = false;
            for (float t = 0; t < 1; t += Time.deltaTime / s)
            {
                float e = slam ? t * t : t * t * (3 - 2 * t), a = Mathf.Lerp(from, to, e);
                if (Mathf.Abs(a) > Mathf.Abs(now) && Mathf.Abs(a) > 6 && Blocked(a)) { hit = true; break; }     // only an opening leaf can be stopped: shutting, it goes back into its own frame
                Set(a); Moved?.Invoke(transform.position); yield return null;
            }
            if (hit) { Sound.I.Play("door_bump", Handle, Mathf.Clamp01(.5f + force * .5f) * volume); open = Mathf.Abs(now) > 3; prompt = open ? "Close" : "Open"; }
            else { Set(to); Moved?.Invoke(transform.position); if (closing) { if (slam) { Sound.I.Play("door_slam", Handle, volume); StartCoroutine(Shudder(1.4f, .5f)); } else { Sound.I.Play("door_close", Handle, volume); Sound.I.Play(rustic ? "door_locked" : "door_latch", Handle, .45f * volume, .04f); } } }
            moving = false;
        }
        /// The leaf shivers in its frame after a blow.
        IEnumerator Shudder(float k, float time) { bool was = moving; moving = true; float baseA = now; for (float t = 0; t < time; t += Time.deltaTime) { leaf.localRotation = Quaternion.Euler(0, baseA + Mathf.Sin(t * 70) * k * (1 - t / time), 0); yield return null; } Set(baseA); moving = was; }
        IEnumerator Rattle()
        {
            moving = true; Sound.I.Play("door_locked", Handle);
            for (float t = 0; t < .5f; t += Time.deltaTime) { leaf.localRotation = Quaternion.Euler(0, now + Mathf.Sin(t * 52) * .5f * (1 - t * 2), 0); yield return null; }
            Set(now); if (Game.I.State.Once("locked " + name)) Dialogue.I.Claire(lockedLine); yield return new WaitForSeconds(.5f); moving = false;
        }
        /// Developer tools only: the lock lifted for a look, with no story attached; and put back as it was.
        public void Override(bool lift) { if (lift) { if (!Overridden) kept = locked; Overridden = true; locked = false; } else if (Overridden) { Overridden = false; locked = kept; if (open) Go(false, 0, seconds, .6f, .3f); } }
    }
}
