using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// Developer tools. Off unless switched on in Settings; then F8 opens them. Every button drives a system that exists; what cannot be done now says why.
    public class CheatMenu : MonoBehaviour
    {
        VisualElement panel, body; Label overlay, state, said; string page = "Time and story"; bool open; float held; CursorLockMode was; bool locked;
        static readonly Color Ink = new(.82f, .9f, .84f), Dim = new(.82f, .9f, .84f, .6f), Warn = new(1, .72f, .42f);
        static GraphicsOptions.Settings D => GraphicsOptions.I.Data; static Evening E => Game.I.Property ? Game.I.Property.evening : null; static bool Story => Game.I.Mode == PlayMode.Story && E && PlayerController.I && !Game.I.Busy;
        public bool Open => open;

        void Start()
        {
            var root = GetComponent<UIDocument>()?.rootVisualElement; if (root == null) return; overlay = Text(15, Ink); overlay.style.position = Position.Absolute; overlay.style.right = 18; overlay.style.top = 14; overlay.style.unityTextAlign = TextAnchor.UpperRight; overlay.style.whiteSpace = WhiteSpace.Pre; overlay.style.textShadow = new TextShadow { offset = Vector2.one, blurRadius = 2, color = Color.black }; root.Add(overlay);
            panel = new VisualElement(); var s = panel.style; s.position = Position.Absolute; s.right = 0; s.top = 0; s.bottom = 0; s.width = 600; s.backgroundColor = new Color(.02f, .03f, .025f, .93f); s.paddingLeft = s.paddingRight = 26; s.paddingTop = 20; s.display = DisplayStyle.None; root.Add(panel);
        }
        static Label Text(int size, Color c) { var l = new Label { pickingMode = PickingMode.Ignore }; l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; return l; }

        void Update()
        {
            if (panel == null) return; bool allowed = D.cheats; if (!allowed && open) Show(false); overlay.style.display = allowed && D.cheatOverlay && Story ? DisplayStyle.Flex : DisplayStyle.None; if (allowed && Keyboard.current?.f8Key.wasPressedThisFrame == true && (open || Story && !Game.I.UI.Paused && Game.I.UI.Screen == "")) Show(!open);
            if (open && (Keyboard.current?.escapeKey.wasPressedThisFrame == true || !Story)) Show(false); held -= Time.unscaledDeltaTime; if (held > 0 || !allowed || !Story) return; held = .25f; overlay.text = Status(); if (state != null && open) state.text = Status();
        }
        public static string Status()
        {
            var t = HouseTime.I; var f = E.forest; int m = (int)t.OfDay; var d = E.daniel;
            return $"{20 + t.Day} December, {m / 60:00}:{m % 60:00}{(t.Held ? "  (stopped)" : "")}\nStage {Game.I.State.stage}: {E.Doing}\nDaniel: {E.Activity}, {d.Room}{(Dialogue.I.Now != null ? $", saying {Dialogue.I.Now}" : "")}\nEmily: {E.emily.Room}\nClaire: {House.I.Claire}\nForest: {f.phase}, {f.distance:0} m, refusals {f.refusals}/{f.takes}, cabin moved {f.Moves}×";
        }
        void Show(bool on)
        {
            if (on == open) return; open = on; panel.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; var p = PlayerController.I; if (on) { was = UnityEngine.Cursor.lockState; locked = p.Locked; p.Locked = true; UnityEngine.Cursor.lockState = CursorLockMode.None; UnityEngine.Cursor.visible = true; Build(); }
            else { if (p && !Game.I.Holding) p.Locked = locked; UnityEngine.Cursor.lockState = was; UnityEngine.Cursor.visible = was == CursorLockMode.None; }
        }
        /// Closes first, so that what happens is seen from inside the game.
        void Do(string what, Func<string> act) { Show(false); string no = act(); if (no != null) { Show(true); Say(no); } else Debug.Log("[UM] developer tool: " + what); }
        void Say(string s) { if (said != null) { said.text = s; said.style.color = Warn; } }

        // ---------------------------------------------------------------- the panel
        void Build()
        {
            panel.Clear(); var h = Text(26, Ink); h.text = "Developer tools"; panel.Add(h); var n = Text(15, Warn); n.text = "Not part of the game. These change the evening you are playing. F8 or Esc closes."; n.style.marginBottom = 10; panel.Add(n); state = Text(16, Ink); state.style.whiteSpace = WhiteSpace.Pre; state.style.marginBottom = 8; state.text = Status(); panel.Add(state); said = Text(16, Warn); said.style.minHeight = 22; panel.Add(said);
            var tabs = Line(panel); foreach (var t in new[] { "Time and story", "Events", "Haunting", "Forest", "Places" }) { var q = t; var b = Button(tabs, t, () => { page = q; Build(); }); if (page == t) b.style.color = Color.white; } body = new ScrollView(ScrollViewMode.Vertical); body.style.flexGrow = 1; body.style.marginTop = 8; panel.Add(body);
            switch (page) { case "Events": Events(); break; case "Haunting": Haunting(); break; case "Forest": Woods(); break; case "Places": Places(); break; default: Times(); break; }
            panel.Query<Label>().Where(x => x.focusable).First()?.Focus();
        }
        void Times()
        {
            var t = HouseTime.I; Head("Time. Every clock in the house follows it"); var r = Line(body); foreach (var (n, m) in new[] { ("+10 min", 10), ("+1 h", 60), ("+3 h", 180), ("+1 day", 1440) }) { int k = m; Button(r, n, () => { E.SetTime(t.Minutes + k); Say("Moved on. Nothing that was missed is played back."); }); }
            r = Line(body); foreach (int hour in new[] { 7, 9, 12, 15, 18, 21, 23 }) { int k = hour; Button(r, $"{k:00}:00", () => E.SetTime(t.Day * 1440 + k * 60)); } r = Line(body); Button(r, t.Held ? "Let time run" : "Stop time", () => { t.Held = !t.Held; Build(); });
            Head("Story stage. The house is set as that stage expects it"); r = Line(body); Button(r, "Next stage", () => Do("next stage", () => { E.Select(Mathf.Min(Evening.Free, Game.I.State.stage + 1)); return null; })); for (int i = 0; i < Evening.Names.Length; i++) { int k = i; if (i % 4 == 0) r = Line(body); Button(r, $"{i} {Evening.Names[i]}", () => Do("stage " + k, () => { E.Select(k); return null; })); }
            Head("Display"); r = Line(body); Button(r, "Corner display: " + (D.cheatOverlay ? "on" : "off"), () => { D.cheatOverlay = !D.cheatOverlay; GraphicsOptions.I.Commit(); Build(); });
        }
        void Events() { Head("Plays now, wherever the family is; the evening then goes on from the stage it was at"); foreach (var (name, note) in Evening.EventNames) { var n = name; Button(Line(body), name, () => Do(n, () => E.Trigger(n))); Note(note); } }
        void Haunting()
        {
            var h = Haunt.I; Head("The house's own events. A test writes nothing in her journal and leaves the evening where it was");
            void T(string n, string key, string note) { Button(Line(body), n, () => Do(n, () => h ? h.Test(key) : "Not in this scene.")); Note(note); }
            T("The knock", "knock", "On the nearest interior door, within 7 m."); T("Passing shadows", "shadows", "Along a wall near her, then into it."); T("Garage: bark and slam", "garage", "Anywhere: the garage door is snapped open, the dog heard, the door slammed.");
            T("Window apparition", "window", "Stand at an upstairs window (Places → Bedroom, Emily's room or Window nook)."); T("Snowman pursuit", "snowman", "Out of doors, with the snowman in sight."); T("Escalating footsteps", "steps", "Light, then slow, then stomping, overhead.");
            Button(Line(body), "Calm everything", () => { if (h) h.Calm(); Say("Stopped. The house is as it was."); });
            Head("Stress. What she feels changes the picture: vignette, grain, the room breathing at its edges"); var s = Stress.I;
            if (s) { var r = Line(body); foreach (var v in new[] { 0f, .25f, .5f, .75f, 1f }) { float k = v; Button(r, $"Hold at {k:0.00}", () => { s.Held = k; Build(); }); } Button(Line(body), s.Held >= 0 ? $"Held at {s.Held:0.00}: let it go" : $"Now {s.Value:0.00}: lives on its own", () => { s.Held = -1; Build(); }); Button(Line(body), "A fright (+0.3)", () => { s.Add(.3f); Build(); }); }
            Head("The hidden room. For looking only: no line, no chapter, nothing in the story moves"); var c = FindObjectsByType<Door>().FirstOrDefault(d => d.name == "Cupboard under the stairs");
            if (c) { var r = Line(body); Button(r, c.Overridden ? "Restore its lock" : "Unlock the cupboard under the stairs", () => { c.Override(!c.Overridden); Build(); }); Button(r, "Go there", () => Do("cupboard", () => { var t = c.transform; Put(t.position + t.forward * -1.4f + t.right * .4f, t.position + t.right * .4f); return null; })); }
            Head("Journal"); var j = Line(body); Button(j, "Clear the journal", () => { Game.I.State.journal.Clear(); Say("Empty. Entries come back as she meets things again."); });
        }
        void Woods()
        {
            var f = E.forest; string Out() => House.I.Claire != House.Outside ? "Claire has to be out of doors. Places → In the trees." : f.Busy ? "The forest is already busy." : null; Head("The forest's loop. Claire must be out of doors");
            void B(string n, string note, Func<string> a) { Button(Line(body), n, () => Do(n, () => Out() ?? a())); Note(note); } string Go(int k) => f.Force(k) ? null : "Not now: Claire cannot move.";
            B("The cabin lies ahead", "The first return: no refusal counted.", () => Go(0)); B("Third refusal", "The cabin again, and Claire says so when she sees it.", () => Go(3)); B("Fourth refusal", "The ground begins to move at the edge of sight.", () => Go(4)); B("Fifth refusal", "The end of the loop.", () => Go(5)); Button(Line(body), "Forget the refusals", () => { f.Forget(); Build(); });
            Head("Distances (metres), for this session"); Step("Cabin returns at", () => f.ahead, v => f.ahead = Mathf.Clamp(v, 58, 110), 4); Step("Walked away at", () => f.far, v => f.far = Mathf.Clamp(v, 52, f.ahead - 4), 2); Step("Counts as seen within", () => f.seen, v => f.seen = Mathf.Clamp(v, 30, f.far - 8), 2); Step("Fog closed at", () => f.closed, v => f.closed = Mathf.Clamp(v, 40, f.far - 2), 2);
        }
        void Places() { Head("Puts Claire somewhere. A developer's shortcut; the game itself never moves her"); var r = Line(body); int i = 0; foreach (var (n, node, look) in new[] { ("Living room", "living_in", "table_d"), ("Kitchen", "k_in", "stove"), ("Hall", "hall", "hall_front"), ("Bathroom", "bath", "bath"), ("Bedroom", "bedroom_in", "parents_bed"), ("Emily's room", "emily_in", "emily_desk"), ("Guest room", "guest_in", "guest_bed"), ("Window nook", "nook", "nook_window"), ("Toolshed", "shed_in", "bench"), ("Porch", "steps", "porch"), ("Chopping block", "side", "chop") }) { if (i++ % 4 == 0) r = Line(body); string a = node, b = look; Button(r, n, () => Do(n, () => { Put(House.I.At(a), House.I.At(b)); return null; })); } Button(Line(body), "In the trees", () => Do("trees", () => { var f = E.forest; Vector3 o = f.home.position + new Vector3(-8, 0, 46); o.y = f.ground.SampleHeight(o) + f.ground.transform.position.y; Put(o, o + new Vector3(-2, 0, 10)); return null; })); }
        static void Put(Vector3 at, Vector3 look) { var d = look - at; PlayerController.I.Place(at + Vector3.up * .08f, d.sqrMagnitude < .1f ? 180 : Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }

        // ---- small parts
        void Head(string s) { var l = Text(17, Dim); l.text = s; l.style.marginTop = 12; l.style.marginBottom = 4; body.Add(l); }
        void Note(string s) { var l = Text(14, Dim); l.text = s; l.style.marginTop = -4; l.style.marginBottom = 6; l.style.marginLeft = 6; body.Add(l); }
        static VisualElement Line(VisualElement p) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.flexWrap = Wrap.Wrap; p.Add(r); return r; }
        static Label Button(VisualElement p, string text, Action act)
        {
            var b = Text(18, Ink); b.text = text; b.pickingMode = PickingMode.Position; b.focusable = true; var s = b.style; s.paddingLeft = s.paddingRight = 10; s.paddingTop = s.paddingBottom = 5; s.marginRight = 6; s.marginBottom = 6; s.backgroundColor = new Color(1, 1, 1, .06f);
            void On(bool o) => b.style.backgroundColor = new Color(1, 1, 1, o ? .2f : .06f); b.RegisterCallback<PointerEnterEvent>(_ => b.Focus()); b.RegisterCallback<FocusInEvent>(_ => On(true)); b.RegisterCallback<FocusOutEvent>(_ => On(false)); b.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) act(); }); b.RegisterCallback<NavigationSubmitEvent>(_ => act()); p.Add(b); return b;
        }
        void Step(string name, Func<float> get, Action<float> set, float by) { var r = Line(body); r.style.alignItems = Align.Center; var l = Text(17, Ink); l.text = name; l.style.width = 230; r.Add(l); var v = Text(17, Color.white); void W() => v.text = $"{get():0}"; Button(r, "−", () => { set(get() - by); W(); }); v.style.width = 46; v.style.unityTextAlign = TextAnchor.MiddleCenter; r.Add(v); Button(r, "+", () => { set(get() + by); W(); }); W(); }
    }
}
