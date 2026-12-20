using System;
using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Someone Claire cannot see, who is nevertheless exactly somewhere: it walks the house's own paths, opens its doors, and has a place to speak from.
    public class Presence : MonoBehaviour
    {
        public Transform mouth; public string step = "step_man", snowStep = "step_snow_man"; public float speed = 1.05f, stride = .68f, weight = 1; public bool prints = true;
        public int Node { get; private set; } public bool Walking { get; private set; } public Vector3 Facing { get; private set; } = Vector3.forward;
        /// He has just walked through her.
        public event Action Crossed; float along, crossedAt = -99; bool left; int trip;

        public void PutAt(string place) { trip++; Walking = false; Node = House.I.Find(place); transform.position = House.I.nodes[Node].at; }
        public bool IsAt(string place) => !Walking && Node == House.I.Find(place);
        public string Room => House.I.RoomAt(transform.position + Vector3.up);

        /// Walks there by the shortest way. A later order replaces an earlier one.
        public IEnumerator Go(string place, float hurry = 1)
        {
            int to = House.I.Find(place), mine = ++trip; if (Node == to && !Walking) yield break; Walking = true; var path = House.I.Path(Node, to); Door shut = null; float shutAfter = 0;
            for (int i = 1; i < path.Count; i++)
            {
                var n = House.I.nodes[path[i]]; var e = House.I.Between(path[i - 1], path[i]);
                if (e?.door && !e.door.open && !e.door.locked) { e.door.Set(true, transform.position, weight); yield return new WaitForSeconds(.75f); shut = e.door; shutAfter = 1.1f; if (mine != trip) yield break; }
                Vector3 off = House.I.Offset, a = transform.position, d = n.at - a; float len = d.magnitude; if (len < .01f) { Node = path[i]; continue; } bool stairs = Mathf.Abs(d.y) / len > .25f; float v = speed * hurry * (stairs ? .72f : 1); d.y = 0; if (d.sqrMagnitude > .01f) Facing = d.normalized;
                for (float t = 0; t < 1; t += Time.deltaTime * v / len)
                {
                    transform.position = Vector3.Lerp(a + House.I.Offset - off, n.at, t); along += v * Time.deltaTime; if (along > (stairs ? .34f : stride)) { along = 0; Foot(stairs, n.floor); }
                    if (shut) { shutAfter -= v * Time.deltaTime; if (shutAfter <= 0) { if (shut.open) shut.Set(false, transform.position, weight); shut = null; } }
                    var p = PlayerController.I; if (p && !p.Locked && Time.time > crossedAt + 25) { Vector3 q = p.transform.position - transform.position; if (Mathf.Abs(q.y) < 1.2f && q.x * q.x + q.z * q.z < .3f) { crossedAt = Time.time; Crossed?.Invoke(); } }
                    yield return null; if (mine != trip) yield break;
                }
                transform.position = n.at; Node = path[i];
            }
            if (shut && shut.open) shut.Set(false, transform.position, weight); Walking = false;
        }
        void Foot(bool stairs, SurfaceKind floor)
        {
            left = !left; bool snow = floor == SurfaceKind.Snow; Sound.I.Play(stairs ? "stair" : snow ? snowStep : step, transform.position + Vector3.up * .05f, weight * (floor == SurfaceKind.Rug ? .55f : 1));
            if (snow && prints && Footprints.I) Footprints.I.Press(transform.position + Vector3.Cross(Vector3.up, Facing) * (left ? -.1f : .1f), Facing, left);
        }
    }
}
