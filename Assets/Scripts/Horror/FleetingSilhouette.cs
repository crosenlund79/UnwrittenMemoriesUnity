using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Someone barely there, crossing into the dark at the edge of sight. Shows itself once, only to the corner of the eye, and is gone.
    public class FleetingSilhouette : MonoBehaviour
    {
        public Mannequin figure; public Transform[] path = new Transform[0]; public float speed = 1.1f, minDistance = 7, maxDistance = 40; public Vector2 peripheral = new(16, 50); public float zone = 30; public bool repeat; public float cooldown = 60;
        float ready; bool walking; MPose pose = new();
        void Start() { if (figure) figure.gameObject.SetActive(false); }
        void Update()
        {
            if (walking || !figure || path.Length < 2 || Time.time < ready || !PlayerController.I) return; var cam = PlayerController.I.cam.transform; Vector3 a = path[0].position + Vector3.up * 1.2f, d = a - cam.position; float dist = d.magnitude;
            if (dist < minDistance || dist > maxDistance || Vector3.Distance(cam.position, transform.position) > zone) return; float ang = Vector3.Angle(cam.forward, d);
            if (ang > peripheral.x && ang < peripheral.y && !Physics.Linecast(cam.position, a, ~(1 << 2), QueryTriggerInteraction.Ignore)) StartCoroutine(Walk());
        }
        IEnumerator Walk()
        {
            walking = true; figure.gameObject.SetActive(true); float ph = 0;
            for (int i = 0; i < path.Length - 1; i++)
            {
                Vector3 a = path[i].position, b = path[i + 1].position; float len = Vector3.Distance(a, b);
                for (float s = 0; s < len; s += speed * Time.deltaTime) { figure.transform.SetPositionAndRotation(Vector3.Lerp(a, b, s / len), Quaternion.LookRotation(Vector3.ProjectOnPlane(b - a, Vector3.up))); ph += Time.deltaTime * speed * 4.2f; MPose.Walk(pose, ph); figure.Drive(pose); yield return null; }
            }
            figure.gameObject.SetActive(false); walking = false; ready = repeat ? Time.time + cooldown : float.MaxValue;
        }
    }
}
