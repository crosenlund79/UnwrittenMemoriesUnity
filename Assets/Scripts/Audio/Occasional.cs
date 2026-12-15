using UnityEngine;

namespace UnwrittenMemories
{
    /// An authored event that happens now and then, from one of several real places, with room for long silence between.
    public class Occasional : MonoBehaviour
    {
        public string cue; public Vector2 every = new(18, 50); public Transform[] places; public float volume = 1; [Tooltip("Stay quiet when the listener is closer than this.")] public float keepAway; public int times = 0;
        public float first = -1; static float quietUntil; float next; int done;
        void OnEnable() { next = Time.time + (first >= 0 ? first : Random.Range(every.x * .4f, every.y)); quietUntil = 0; }
        void Update()
        {
            if (Time.time < next || Game.I.Busy) return; next = Time.time + Random.Range(every.x, every.y);
            if (Time.time < quietUntil) { next = quietUntil + Random.Range(2, 9); return; }          // never two events on top of one another
            Vector3 p = places != null && places.Length > 0 ? places[Random.Range(0, places.Length)].position : transform.position;
            var cam = Camera.main; if (cam && keepAway > 0 && (cam.transform.position - p).magnitude < keepAway) { next = Time.time + 4; return; }
            Sound.I.Play(cue, p, volume); quietUntil = Time.time + 5; if (times > 0 && ++done >= times) enabled = false;
        }
    }
}
