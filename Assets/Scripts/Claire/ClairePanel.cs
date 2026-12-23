using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// F7: everything about Claire that can be tried by hand. Developer tool of the character prototype, not part of the game. T sits and stands without opening it.
    public class ClairePanel : MonoBehaviour
    {
        public Claire claire; public ClaireView view; VisualElement panel, body; Label state, said; bool open, locked; CursorLockMode was; string page = "Face"; float next; Vector2 drag; bool dragging;
        static readonly Color Ink = new(.92f, .86f, .8f), Dim = new(.92f, .86f, .8f, .6f), Warn = new(1, .72f, .42f); PlayerController P => PlayerController.I; public bool Open => open;
        static readonly (string name, ClaireView.Portrait p)[] Looks = {
            ("Face", new() { around = 0, up = 2, away = .62f, fov = 32 }), ("Face, three quarters", new() { around = 38, up = 2, away = .62f, fov = 32 }), ("Profile", new() { around = 90, up = 2, away = .7f, fov = 32 }), ("Eyes", new() { around = 6, up = 0, away = .36f, fov = 22 }), ("Hair, from behind", new() { around = 180, up = 6, away = 1, fov = 40 }),
            ("Head to waist", new() { around = 22, up = 3, away = 1.25f, height = 1.25f, fov = 42 }), ("Whole body", new() { around = 20, up = 5, away = 2.6f, height = .85f, fov = 44 }), ("Side", new() { around = 90, up = 5, away = 2.6f, height = .85f, fov = 44 }), ("From behind", new() { around = 180, up = 6, away = 2.6f, height = .85f, fov = 44 }), ("Hands and hips", new() { around = 40, up = 8, away = 1.1f, height = .95f, fov = 38 }), ("Feet", new() { around = 45, up = 18, away = 1.1f, height = .15f, fov = 40 }) };
        public static bool Portrait(string name, out ClaireView.Portrait p) { foreach (var l in Looks) if (l.name == name) { p = l.p; return true; } p = default; return false; }

        void Update()
        {
            var kb = Keyboard.current; bool story = P && P.gameObject.activeInHierarchy && !Game.I.Busy; if (kb == null) return;
            if (kb.f7Key.wasPressedThisFrame && (open || story && !Game.I.UI.Paused && Game.I.UI.Screen == "" && !P.Locked)) Show(!open); if (open && (kb.escapeKey.wasPressedThisFrame || !story)) Show(false);
            if (!open && story && !P.Locked && PlayerController.Captured && kb.tKey.wasPressedThisFrame) { var no = claire.Motion.SitOrStand(); if (no != null) Game.I.UI.Title(no); }
            if (!open) return; var ms = Mouse.current; if (ms != null) { bool outside = ms.position.ReadValue().x < Screen.width * .66f; if (ms.leftButton.wasPressedThisFrame && outside) dragging = true; if (!ms.leftButton.isPressed) dragging = false; if (dragging) view.Orbit += ms.delta.ReadValue() * new Vector2(.25f, -.18f); float w = ms.scroll.ReadValue().y; if (outside && Mathf.Abs(w) > .01f) { if (view.Fixed is ClaireView.Portrait f) { f.away = Mathf.Clamp(f.away * Mathf.Pow(.9f, Mathf.Sign(w)), .25f, 5); view.Fixed = f; } else view.distance = Mathf.Clamp(view.distance * Mathf.Pow(.9f, Mathf.Sign(w)), view.range.x, view.range.y); } }
            if (Time.unscaledTime > next) { next = Time.unscaledTime + .2f; state.text = Status(); }
        }
        void OnDestroy() => panel?.RemoveFromHierarchy();
        public string Status() { var m = claire.Motion; return $"{m.Doing}, {m.Speed:0.0} m/s   view: {(view.Fixed.HasValue ? "fixed" : view.kind == ClaireView.Kind.First ? "first person" : $"third person, {view.Away:0.0} m")}\nface: {claire.Face.mood} {claire.Face.intensity * 100:0}%   joint shapes at work: {claire.Joints.Active}   hair swing {claire.Hair.Swing:0}°"; }

        void Show(bool on)
        {
            if (on == open) return; open = on; if (panel == null) { var root = Game.I.GetComponent<UIDocument>().rootVisualElement; panel = new VisualElement(); var s = panel.style; s.position = Position.Absolute; s.right = 0; s.top = 0; s.bottom = 0; s.width = Length.Percent(33); s.backgroundColor = new Color(.035f, .025f, .02f, .92f); s.paddingLeft = s.paddingRight = 22; s.paddingTop = 16; root.Add(panel); }
            panel.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; if (on) { was = UnityEngine.Cursor.lockState; locked = P.Locked; P.Locked = true; UnityEngine.Cursor.lockState = CursorLockMode.None; UnityEngine.Cursor.visible = true; if (view.kind == ClaireView.Kind.First && !view.Fixed.HasValue) view.kind = ClaireView.Kind.Third; Build(); }
            else { if (P && !Game.I.Holding) P.Locked = locked; UnityEngine.Cursor.lockState = was; UnityEngine.Cursor.visible = was == CursorLockMode.None; view.Fixed = null; view.LookAtCamera = false; claire.Motion.Treadmill = -1; view.Orbit = Vector2.zero; dragging = false; }
        }
        void Say(string s) { said.text = s ?? ""; }

        // ---------------------------------------------------------------- the panel
        void Build()
        {
            panel.Clear(); var h = Text(24, Ink); h.text = "Claire"; panel.Add(h); var n = Text(14, Warn); n.text = "Character prototype. F7 or Esc closes. Drag on the picture to turn around her, wheel for distance."; panel.Add(n); state = Text(15, Ink); state.style.whiteSpace = WhiteSpace.Pre; state.style.marginTop = 6; state.text = Status(); panel.Add(state); said = Text(15, Warn); said.style.minHeight = 20; panel.Add(said);
            var tabs = Line(panel); foreach (var t in new[] { "Face", "Shapes", "Speech", "Movement", "Camera", "House" }) { var q = t; var b = Button(tabs, t, () => { page = q; Build(); }); if (page == t) b.style.color = Color.white; } var sc = new ScrollView(ScrollViewMode.Vertical); sc.style.flexGrow = 1; sc.style.marginTop = 6; panel.Add(sc); body = sc;
            var f = claire.Face; var m = claire.Motion;
            switch (page)
            {
                case "Face":
                    Head("Expression"); { var r = Line(body); foreach (Mood e in Enum.GetValues(typeof(Mood))) { var k = e; var b = Button(r, k == Mood.SubtleSmile ? "Subtle smile" : k.ToString(), () => { f.Free(); f.Feel(k, f.intensity); Build(); }); if (f.mood == k) b.style.color = Color.white; } }
                    Bar("Intensity", () => f.intensity, v => f.intensity = v, 0, 1); Bar("Seconds to change", () => f.ease, v => f.ease = v, .05f, 3); Head("Eyes"); { var r = Line(body); Button(r, f.blinking ? "Blinking: on" : "Blinking: off", () => { f.blinking = !f.blinking; Build(); }); Button(r, "Blink now", f.Blink); Button(r, f.darting ? "Restless eyes: on" : "Restless eyes: off", () => { f.darting = !f.darting; Build(); }); Button(r, view.LookAtCamera ? "Looks at the camera: on" : "Looks at the camera: off", () => { view.LookAtCamera = !view.LookAtCamera; Build(); }); }
                    Head("Look at her from"); Portraits(5); break;
                case "Shapes": Head("Single shapes, held over the expression"); Button(Line(body), "Let all of them go", () => { f.Free(); Build(); }); foreach (var id in f.Names) { var k = id; bool two = f.channels.First(c => c.id == k).parts.Any(p => p.neg >= 0); Bar(k, () => f[k], v => f.Force(k, v), two ? -1 : 0, 1); } break;
                case "Speech": Head("Lip-sync groundwork. Mouth shapes, one at a time"); { var r = Line(body); foreach (Viseme v in Enum.GetValues(typeof(Viseme))) { var k = v; Button(r, k.ToString(), () => claire.Lips.Hold(k)); } }
                    Bar("Strength", () => claire.Lips.strength, v => claire.Lips.strength = v, 0, 2); Head("Claire's recorded lines, followed by ear (loudness and brightness, not phonemes)"); foreach (var id in Lines) { var k = id; Button(Line(body), "“" + Dialogue.I.Text(k) + "”", () => Dialogue.I.Claire(k)); }
                    Head("A timed track of mouth shapes, as authored dialogue would bring it"); Button(Line(body), "Play the test track", () => claire.Lips.Play(Track())); break;
                case "Movement": Head("On the spot, to look at"); { var r = Line(body); void T(string t, float v, bool low) => Button(r, t, () => { if (m.Sitting) { Say("She is sitting."); return; } m.TreadmillLow = low; m.Treadmill = v; }); T("Stand", 0, false); T("Slow walk", .8f, false); T("Walk", 1.6f, false); T("Run", 2.7f, false); T("Crouch", 0, true); T("Crouched walk", .85f, true); Button(r, "Off", () => m.Treadmill = -1); }
                    Head("In the house (closes the panel)"); { var r = Line(body); Button(r, m.Sitting ? "Stand up" : "Sit on the nearest seat (T)", () => { Show(false); var no = m.SitOrStand(6); if (no != null) { Show(true); Say(no); } }); foreach (var a in new[] { -90, 90, 180 }) { int k = a; Button(r, $"Turn {k}°", () => P.Look(P.Yaw + k, P.Pitch)); } }
                    Head("Layers"); { var r = Line(body); void On(string t, Func<bool> g, Action<bool> s) => Button(r, $"{t}: {(g() ? "on" : "off")}", () => { s(!g()); Build(); }); On("Hair movement", () => claire.Hair.moving, v => claire.Hair.moving = v); On("Joint shapes", () => claire.Joints.correct, v => claire.Joints.correct = v); On("Feet on the ground", () => m.Rig.footIK, v => m.Rig.footIK = v); On("Feet stay put", () => m.Rig.footLocking, v => m.Rig.footLocking = v); On("Breathing", () => m.Rig.breathing, v => m.Rig.breathing = v); On("Looking around", () => m.Rig.lookAt, v => m.Rig.lookAt = v); }
                    Bar("Depth of breath", () => m.Rig.breathDepth, v => m.Rig.breathDepth = v, 0, 3); Head("Look at her from"); Portraits(Looks.Length); break;
                case "Camera": Head("Look at her from"); Portraits(Looks.Length); Head("Third person"); Bar("Distance", () => view.distance, v => view.distance = v, view.range.x, view.range.y); Bar("Shoulder", () => view.shoulder, v => view.shoulder = v, 0, .8f); Bar("Field of view", () => view.fovThird, v => view.fovThird = v, 30, 75); Head("First person"); Bar("Movement of the head", () => view.headMotion, v => view.headMotion = v, 0, 1); Bar("Field of view ", () => view.fovFirst, v => view.fovFirst = v, 50, 90); break;
                case "House": Head("Go to"); { var r = Line(body); foreach (var (t, node, look) in Places) { var (a, b) = (node, look); Button(r, t, () => Put(a, b)); } } Head("Light"); { var r = Line(body); Button(r, "All lamps on", () => Lamps(true)); Button(r, "All lamps off", () => Lamps(false)); }
                    Head("The evening"); if (ClaireStage.I && ClaireStage.I.Quiet) { Button(Line(body), "Let the family and the house's events begin", () => { Show(false); ClaireStage.I.Wake(); }); Note("Off when this scene opens, so that she can be looked at in peace. Nothing is saved either way."); } else Note("Running. The game's own developer tools (Settings, then F8) control it."); break;
            }
        }
        public static readonly (string, string, string)[] Places = { ("Living room", "living_in", "table_d"), ("Kitchen", "k_in", "stove"), ("Hall", "hall", "hall_front"), ("Bathroom", "bath", "bath"), ("Bedroom", "bedroom_in", "parents_bed"), ("Emily's room", "emily_in", "emily_desk"), ("Landing", "landing", "emily_in"), ("Toolshed", "shed_in", "bench"), ("Snow, by the porch", "yard", "porch") };
        static readonly string[] Lines = { "c_wake_1", "c_wake_2", "c_bf_1", "c_hall_1", "c_plate_1", "c_cold_1" };
        static List<ClaireLips.Key> Track() { var l = new List<ClaireLips.Key>(); float t = .1f; foreach (var v in new[] { Viseme.M, Viseme.AA, Viseme.EE, Viseme.F, Viseme.OW, Viseme.AA, Viseme.M, Viseme.EE, Viseme.OW, Viseme.Rest }) { l.Add(new() { time = t, shape = v, weight = v == Viseme.Rest ? 0 : .85f }); t += .22f; } return l; }
        public static void Lamps(bool on) { foreach (var l in FindObjectsByType<Lamp>(FindObjectsSortMode.None)) l.Snap(on); }
        public static void Put(string node, string look) { Vector3 at = House.I.At(node), d = House.I.At(look) - at; PlayerController.I.Place(at + Vector3.up * .08f, d.sqrMagnitude < .1f ? 180 : Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }

        // ---- small parts
        void Portraits(int n) { var r = Line(body); Button(r, "Her shoulder", () => { view.Fixed = null; view.Orbit = Vector2.zero; }); for (int i = 0; i < n; i++) { var k = Looks[i]; Button(r, k.name, () => { view.Fixed = k.p; view.Orbit = Vector2.zero; }); } }
        void Head(string s) { var l = Text(16, Dim); l.text = s; l.style.marginTop = 10; l.style.marginBottom = 4; body.Add(l); }
        void Note(string s) { var l = Text(14, Dim); l.text = s; l.style.marginBottom = 6; body.Add(l); }
        static Label Text(int size, Color c) { var l = new Label { pickingMode = PickingMode.Ignore }; l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; return l; }
        static VisualElement Line(VisualElement p) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.flexWrap = Wrap.Wrap; r.style.flexShrink = 0; p.Add(r); return r; }
        static Label Button(VisualElement p, string text, Action act)
        {
            var b = Text(16, Ink); b.text = text; b.pickingMode = PickingMode.Position; var s = b.style; s.paddingLeft = s.paddingRight = 9; s.paddingTop = s.paddingBottom = 4; s.marginRight = 5; s.marginBottom = 5; s.backgroundColor = new Color(1, 1, 1, .07f);
            b.RegisterCallback<PointerEnterEvent>(_ => b.style.backgroundColor = new Color(1, 1, 1, .2f)); b.RegisterCallback<PointerLeaveEvent>(_ => b.style.backgroundColor = new Color(1, 1, 1, .07f)); b.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) act(); }); p.Add(b); return b;
        }
        void Bar(string name, Func<float> get, Action<float> set, float lo, float hi)
        {
            var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.flexShrink = 0; body.Add(r); var l = Text(15, Ink); l.text = name.Replace("expr_", ""); l.style.width = Length.Percent(36); r.Add(l); var track = new VisualElement(); track.style.flexGrow = 1; track.style.height = 16; track.style.backgroundColor = new Color(1, 1, 1, .08f); var fill = new VisualElement { pickingMode = PickingMode.Ignore }; fill.style.height = Length.Percent(100); fill.style.backgroundColor = new Color(.75f, .42f, .25f, .8f); track.Add(fill); r.Add(track); var v = Text(15, Color.white); v.style.width = 48; v.style.unityTextAlign = TextAnchor.MiddleRight; r.Add(v);
            void W(float x) { fill.style.width = Length.Percent(Mathf.InverseLerp(lo, hi, x) * 100); v.text = $"{x:0.00}"; } void At(Vector2 p) { float x = Mathf.Lerp(lo, hi, p.x / Mathf.Max(1, track.resolvedStyle.width)); if (lo < 0 && Mathf.Abs(x) < .04f) x = 0; set(x); W(x); }
            track.RegisterCallback<PointerDownEvent>(e => { track.CapturePointer(e.pointerId); At(e.localPosition); }); track.RegisterCallback<PointerMoveEvent>(e => { if (track.HasPointerCapture(e.pointerId)) At(e.localPosition); }); track.RegisterCallback<PointerUpEvent>(e => track.ReleasePointer(e.pointerId)); W(get());
        }
    }
}
