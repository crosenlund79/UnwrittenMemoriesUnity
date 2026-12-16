using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    // =====================================================================================  05  The Mannequin Maze
    /// An old camera. Hold the right mouse button to look through it.
    public class Viewfinder : Interactable
    {
        public static Viewfinder I; public static bool Observing => I && I.held && I.raised > .95f;
        public bool held; float raised; /// automated checks raise the camera without a mouse
        public static bool Automated; LoopHandle whir; Texture2D white; float hint;
        void Awake() { I = this; }
        public override bool Available => !held;
        public override void Use() { held = true; Sound.I.Play("camera_take", transform.position); foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false; foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false; hint = Time.time + 6; Game.I.UI.Subtitle("Hold the right mouse button to look through the camera."); }
        void Update()
        {
            if (!held || !PlayerController.I) return; bool want = (Automated || Mouse.current != null && Mouse.current.rightButton.isPressed) && !Game.I.UI.Paused; float was = raised;
            raised = Mathf.MoveTowards(raised, want ? 1 : 0, Time.deltaTime / (want ? .28f : .2f)); if (was < .5f && raised >= .5f) { Sound.I.Play("camera_raise", Look.Cam.position); whir = Sound.I.Loop("viewfinder_whir", Look.Cam.position, .3f); if (whir != null) whir.Follow = Look.Cam; } if (was >= .5f && raised < .5f) { Sound.I.Play("camera_lower", Look.Cam.position); whir?.Stop(.15f); whir = null; }
            PlayerController.I.FovOffset = -24 * raised; Perception.I.Set(Sense.Tunnel, .85f * raised, 0); Perception.I.Set(Sense.Grain, raised, 0); Perception.I.Set(Sense.Desaturate, .7f * raised, 0); PlayerController.I.LookGain = 1 - .45f * raised;
            if (hint > 0 && Time.time > hint) { hint = 0; Game.I.UI.Subtitle(null); }
        }
        void OnGUI()
        {
            if (raised < .02f) return; if (!white) white = Texture2D.whiteTexture; float w = Screen.width, h = Screen.height, a = raised;
            GUI.color = new Color(0, 0, 0, a); float bx = w * .12f, by = h * .1f; GUI.DrawTexture(new Rect(0, 0, w, by), white); GUI.DrawTexture(new Rect(0, h - by, w, by), white); GUI.DrawTexture(new Rect(0, 0, bx, h), white); GUI.DrawTexture(new Rect(w - bx, 0, bx, h), white);
            GUI.color = new Color(.9f, .9f, .85f, .55f * a); float L = h * .06f, t = 2; Rect r = new(bx + h * .04f, by + h * .04f, w - 2 * bx - h * .08f, h - 2 * by - h * .08f);
            void C(float x, float y, float sx, float sy) { GUI.DrawTexture(new Rect(x, y, sx * L, t), white); GUI.DrawTexture(new Rect(x, y, t, sy * L), white); }
            GUI.DrawTexture(new Rect(r.xMin, r.yMin, L, t), white); GUI.DrawTexture(new Rect(r.xMin, r.yMin, t, L), white); GUI.DrawTexture(new Rect(r.xMax - L, r.yMin, L, t), white); GUI.DrawTexture(new Rect(r.xMax - t, r.yMin, t, L), white);
            GUI.DrawTexture(new Rect(r.xMin, r.yMax - t, L, t), white); GUI.DrawTexture(new Rect(r.xMin, r.yMax - L, t, L), white); GUI.DrawTexture(new Rect(r.xMax - L, r.yMax - t, L, t), white); GUI.DrawTexture(new Rect(r.xMax - t, r.yMax - L, t, L), white);
            GUI.DrawTexture(new Rect(w / 2 - 9, h / 2, 18, 1), white); GUI.DrawTexture(new Rect(w / 2, h / 2 - 9, 1, 18), white);
            if ((Time.time * 1.2f) % 1 < .6f) { GUI.color = new Color(.85f, .1f, .08f, .8f * a); GUI.DrawTexture(new Rect(r.xMax - L * .9f, r.yMin + L * .5f, 9, 9), white); } GUI.color = Color.white;
        }
        void OnDestroy() { if (I == this) I = null; if (PlayerController.I) { PlayerController.I.FovOffset = 0; PlayerController.I.LookGain = 1; } }
    }
}
