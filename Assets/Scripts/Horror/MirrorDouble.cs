using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// Her reflection: a figure only the mirror's own probe can see, standing where she stands and turning as she turns.
    public class MirrorDouble : MonoBehaviour
    {
        public Transform figure; public float eyeToTop = .14f, lean = .35f; float top;
        void Start() { if (!figure) return; var rs = figure.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); top = b.max.y - figure.position.y; }
        void LateUpdate()
        {
            var pc = PlayerController.I; if (!figure || !pc) return; var cam = pc.cam.transform; Vector3 at = cam.position - Vector3.up * (top - eyeToTop);
            figure.SetPositionAndRotation(at - Quaternion.Euler(0, cam.eulerAngles.y, 0) * Vector3.forward * .06f, Quaternion.Euler(Mathf.DeltaAngle(0, cam.eulerAngles.x) * lean * .4f, cam.eulerAngles.y, cam.eulerAngles.z));
        }
    }
}
