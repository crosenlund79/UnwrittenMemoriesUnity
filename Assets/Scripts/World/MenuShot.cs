using UnityEngine;

namespace UnwrittenMemories
{
    /// The real cabin across the real lake. The camera barely drifts, as if on the water.
    public class MenuShot : MonoBehaviour
    {
        public Camera cam; public Vector3 drift = new(1.6f, .12f, .8f); public float period = 46; Vector3 p; Quaternion q; float t0; LoopHandle music;
        void Awake() { p = cam.transform.localPosition; q = cam.transform.localRotation; }
        public void Begin() { t0 = Time.time; music = Sound.I.Loop("music_menu", transform.position, 5); }
        void OnDisable() { music?.Stop(1.5f); music = null; }
        void Update()
        {
            float t = (Time.time - t0) / period * Mathf.PI * 2; cam.transform.localPosition = p + new Vector3(Mathf.Sin(t) * drift.x, Mathf.Sin(t * 2.3f) * drift.y, Mathf.Sin(t * .6f) * drift.z);
            cam.transform.localRotation = q * Quaternion.Euler(Mathf.Sin(t * 1.7f) * .22f, -Mathf.Sin(t) * .5f, Mathf.Sin(t * 2.1f) * .18f);
        }
    }
}
