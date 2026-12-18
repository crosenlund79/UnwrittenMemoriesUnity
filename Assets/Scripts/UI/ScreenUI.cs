using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// The whole interface, built in code: quiet type on the left, nothing over the picture that does not need to be there.
    public partial class ScreenUI : MonoBehaviour
    {
        VisualElement root, fade, page, shade, skipBar, skip; Label subtitle, prompt, title, perf; VisualElement dot; Font serif, type; bool paused; string screen = ""; Coroutine titling; Action back;
        static readonly Color Ink = new(.86f, .84f, .78f), Dim = new(.86f, .84f, .78f, .55f);
        public void Hidden(bool h) { if (root != null) root.style.visibility = h ? Visibility.Hidden : Visibility.Visible; }
        public bool Paused => paused; public string Screen => screen;

        void Awake()
        {
            var settings = Resources.Load<PanelSettings>("PanelSettings"); serif = Resources.Load<Font>("Fonts/EBGaramond"); type = Resources.Load<Font>("Fonts/SpecialElite"); var doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = settings; root = doc.rootVisualElement; if (root == null) return;
            root.style.flexGrow = 1; root.pickingMode = PickingMode.Ignore; if (serif) root.style.unityFontDefinition = new StyleFontDefinition(serif); root.style.color = Ink;
            shade = Layer(new Color(.01f, .012f, .012f, .0f)); page = Layer(Color.clear); dot = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(dot, 50, 50); dot.style.width = dot.style.height = 3; dot.style.marginLeft = dot.style.marginTop = -1.5f; dot.style.backgroundColor = new Color(1, 1, 1, .35f); Round(dot, 2); dot.style.display = DisplayStyle.None; root.Add(dot);
            prompt = Text(20, new Color(.9f, .88f, .82f, .9f)); Abs(prompt, 0, 54.5f); prompt.style.width = Length.Percent(100); prompt.style.unityTextAlign = TextAnchor.UpperCenter; prompt.style.opacity = 0; Ease(prompt, 160); root.Add(prompt);
            fade = Layer(Color.black); subtitle = Text(27, new Color(.94f, .92f, .87f)); subtitle.style.position = Position.Absolute; subtitle.style.bottom = Length.Percent(9.5f); subtitle.style.left = Length.Percent(20); subtitle.style.right = Length.Percent(20); subtitle.style.unityTextAlign = TextAnchor.LowerCenter; subtitle.style.whiteSpace = WhiteSpace.Normal; subtitle.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 6, color = new Color(0, 0, 0, .9f) }; subtitle.style.opacity = 0; Ease(subtitle, 280); root.Add(subtitle);
            title = Text(34, Ink); title.style.position = Position.Absolute; title.style.left = Length.Percent(7); title.style.bottom = Length.Percent(9); title.style.opacity = 0; Ease(title, 1400); root.Add(title);
            skip = new VisualElement { pickingMode = PickingMode.Ignore }; skip.style.position = Position.Absolute; skip.style.right = 64; skip.style.bottom = 52; skip.style.width = 150; skip.style.opacity = 0; Ease(skip, 300); var sl = Text(17, Dim); sl.text = "Hold Space to skip"; sl.style.unityTextAlign = TextAnchor.MiddleRight; skip.Add(sl); var track = new VisualElement(); track.style.height = 1; track.style.marginTop = 6; track.style.backgroundColor = new Color(1, 1, 1, .16f); skipBar = new VisualElement(); skipBar.style.height = 1; skipBar.style.width = 0; skipBar.style.backgroundColor = Ink; track.Add(skipBar); skip.Add(track); root.Add(skip);
            perf = Text(15, new Color(.8f, .95f, .8f, .9f)); Abs(perf, 0, 0); perf.style.left = 18; perf.style.top = 14; perf.style.whiteSpace = WhiteSpace.Pre; perf.style.textShadow = new TextShadow { offset = Vector2.one, blurRadius = 2, color = Color.black }; root.Add(perf);
        }
        VisualElement Layer(Color c) { var v = new VisualElement { pickingMode = PickingMode.Ignore }; v.style.position = Position.Absolute; v.style.left = v.style.right = v.style.top = v.style.bottom = 0; v.style.backgroundColor = c; root.Add(v); return v; }
        static void Abs(VisualElement v, float l, float t) { v.style.position = Position.Absolute; v.style.left = Length.Percent(l); v.style.top = Length.Percent(t); }
        static void Round(VisualElement v, float r) { v.style.borderTopLeftRadius = v.style.borderTopRightRadius = v.style.borderBottomLeftRadius = v.style.borderBottomRightRadius = r; }
        static void Ease(VisualElement v, int ms) { v.style.transitionProperty = new List<StylePropertyName> { "opacity" }; v.style.transitionDuration = new List<TimeValue> { new(ms, TimeUnit.Millisecond) }; }
        static Label Text(int size, Color c) { var l = new Label { pickingMode = PickingMode.Ignore }; l.style.fontSize = size; l.style.color = c; return l; }

        // ---- in-game layer
        public void Subtitle(string s) { if (subtitle == null) return; if (string.IsNullOrEmpty(s) || !GraphicsOptions.I.Data.subtitles) { subtitle.style.opacity = 0; return; } subtitle.text = s; subtitle.style.opacity = 1; }
        public void Prompt(string s) { if (prompt == null) return; dot.style.backgroundColor = new Color(1, 1, 1, s == null ? .28f : .85f); if (s == null) { prompt.style.opacity = 0; return; } prompt.text = s; prompt.style.opacity = 1; }
        public void Performance(string s) { if (perf != null) perf.text = s ?? ""; }
        public void Skip(float k, bool visible) { if (skip == null) return; skip.style.opacity = visible ? 1 : 0; skipBar.style.width = Length.Percent(k * 100); }
        public void Title(string s) { if (titling != null) StopCoroutine(titling); titling = StartCoroutine(TitleRun(s)); }
        IEnumerator TitleRun(string s) { title.text = s; yield return new WaitForSeconds(1.6f); title.style.opacity = 1; yield return new WaitForSeconds(4.2f); title.style.opacity = 0; }
        public IEnumerator Fade(float to, float seconds)
        {
            if (fade == null) yield break; float from = fade.resolvedStyle.opacity; if (float.IsNaN(from)) from = 1 - to; for (float t = 0; t < 1; t += Mathf.Min(Time.unscaledDeltaTime, .05f) / seconds) { fade.style.opacity = Mathf.Lerp(from, to, t * t * (3 - 2 * t)); yield return null; } fade.style.opacity = to;
        }
        void Cursor_(bool free) { UnityEngine.Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked; UnityEngine.Cursor.visible = free; }
        public void ShowGame() { CloseAll(); Cursor_(false); dot.style.display = DisplayStyle.Flex; }
        public void ShowCinema() { CloseAll(); Cursor_(false); dot.style.display = DisplayStyle.None; }
        public void CloseAll() { if (page == null) return; page.Clear(); paperClose = null; paperTurn = null; Backdrop(0); paused = false; Time.timeScale = 1; screen = ""; dot.style.display = DisplayStyle.None; prompt.style.opacity = 0; title.style.opacity = 0; Skip(0, false); back = null; }
        void Backdrop(float a) => shade.style.backgroundColor = new Color(.012f, .014f, .014f, a);

        // ---- pages
        VisualElement Column(string heading, string id, float backdrop)
        {
            page.Clear(); screen = id; Backdrop(backdrop); var c = new VisualElement(); c.style.position = Position.Absolute; c.style.left = Length.Percent(7); c.style.top = Length.Percent(id == "menu" ? 30 : 12); c.style.width = 760; page.Add(c);
            var h = Text(id == "menu" ? 66 : 40, Ink); h.text = heading; h.style.marginBottom = id == "menu" ? 46 : 26; if (id == "menu" && type) h.style.unityFontDefinition = new StyleFontDefinition(type); h.style.textShadow = new TextShadow { blurRadius = 10, color = new Color(0, 0, 0, .6f) }; c.Add(h); return c;
        }
        Label Item(VisualElement parent, string text, Action act, string note = null)
        {
            var b = Text(30, Dim); b.pickingMode = PickingMode.Position; b.focusable = true; b.text = text; b.style.paddingTop = b.style.paddingBottom = 7; b.style.alignSelf = Align.FlexStart; b.style.transitionProperty = new List<StylePropertyName> { "color", "translate" }; b.style.transitionDuration = new List<TimeValue> { new(130, TimeUnit.Millisecond) };
            void On(bool o) { b.style.color = o ? Color.white : Dim; b.style.translate = new Translate(o ? 8 : 0, 0); }
            b.RegisterCallback<PointerEnterEvent>(_ => b.Focus()); b.RegisterCallback<FocusInEvent>(_ => On(true)); b.RegisterCallback<FocusOutEvent>(_ => On(false)); b.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) act(); }); b.RegisterCallback<NavigationSubmitEvent>(_ => act()); parent.Add(b);
            if (note != null) { var l = Text(19, new Color(.86f, .84f, .78f, .42f)); l.text = note; l.style.marginTop = -6; l.style.marginBottom = 10; l.style.marginLeft = 2; l.style.whiteSpace = WhiteSpace.Normal; parent.Add(l); }
            return b;
        }
        public void ShowMenu()
        {
            CloseAll(); Cursor_(true); var c = Column("Unwritten Memories", "menu", .0f); Label f = null; if (Story.CanContinue) f = Item(c, "Continue", () => { var at = Game.I.State.environment; Game.I.Go(at == EnvironmentId.Woodland || at == EnvironmentId.Hall ? at : EnvironmentId.Hall, PlayMode.Story, at == EnvironmentId.Woodland ? "bathroom" : null); }, $"{Chapter.Title}, {Chapter.Subtitle}   ·   {Story.Found} of {Chapter.Count} recovered");
            var ng = Item(c, "New Game", () => { Story.Begin(); Game.I.Go(EnvironmentId.Woodland, PlayMode.Story); }); f ??= ng;
            Item(c, "Environment Showcase", ShowShowcase); Item(c, "Settings", () => ShowSettings(ShowMenu)); Item(c, "Quit", () => Game.I.Quit()); f.schedule.Execute(() => f.Focus()).ExecuteLater(50);
        }
        void ShowShowcase()
        {
            var c = Column("Environment Showcase", "showcase", .35f); back = ShowMenu;
            Item(c, "Woodland Cabin", () => Game.I.Go(EnvironmentId.Woodland, PlayMode.Showcase), "The lake, the forest, and the house she writes in."); Item(c, "Hall of Memories", () => Game.I.Go(EnvironmentId.Hall, PlayMode.Showcase), "Eleven numbered doors, and a map that does not agree."); Item(c, "Hospital Room", () => Game.I.Go(EnvironmentId.HospitalRoom, PlayMode.Showcase), "Wait a while."); Item(c, "Horror Experiments", ShowExperiments, "Ten proofs of concept, each on its own.").style.marginTop = 10; Item(c, "Shadows of Death", () => Game.I.Go(EnvironmentId.ShadowLab, PlayMode.Showcase), "A laboratory for what holds to the walls. Q for the detector, F8 for the controls."); Item(c, "Sunday", () => Game.I.Go(EnvironmentId.Sunday, PlayMode.Showcase), "U002. A birthday in the garden, and where the garden stops. Each visit is another draft."); Item(c, "Back", ShowMenu).style.marginTop = 24;
        }
        void ShowExperiments()
        {
            var c = Column("Horror Experiments", "experiments", .5f); back = ShowShowcase; c.style.top = Length.Percent(7); c.style.width = 1500; var grid = new VisualElement(); grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap; c.Add(grid); Label first = null;
            foreach (var e in Experiments.All) { var cell = new VisualElement(); cell.style.width = 700; cell.style.marginRight = 30; grid.Add(cell); var id = e.id; var b = Item(cell, $"{e.number:00}  {e.title}", () => Game.I.Go(id, PlayMode.Showcase), $"Door {e.door}. {e.note}"); b.style.fontSize = 27; first ??= b; }
            Item(c, "Back", ShowShowcase).style.marginTop = 14; first?.schedule.Execute(() => first.Focus()).ExecuteLater(50);
        }
        void ShowPause() { Time.timeScale = 0; paused = true; Cursor_(true); dot.style.display = DisplayStyle.None; var c = Column("Paused", "pause", .62f); back = Resume; Item(c, "Continue", Resume); if (Game.I.Environment && Game.IsExperiment(Game.I.Environment.id)) { Item(c, "Restart experiment", () => Game.I.Restart()); Item(c, "Return to the Hall", () => Game.I.ReturnToHall()); } Item(c, "Settings", () => ShowSettings(ShowPause)); Item(c, "Main Menu", () => Game.I.Go(EnvironmentId.Woodland, PlayMode.Menu)); Item(c, "Quit", () => Game.I.Quit()); }
        void Resume() => ShowGame();

        void ShowSettings(Action ret)
        {
            var d = GraphicsOptions.I.Data; var o = GraphicsOptions.I; var c = Column("Settings", "settings", .72f); back = ret; void Redo() { o.Customise(); ShowSettings(ret); } string[] lv = { "Off", "Low", "Medium", "High" }, sh = { "Low", "Medium", "High", "Ultra" }, po = { "Minimal", "Medium", "Full" };
            Row(c, "Quality preset", GraphicsOptions.Presets[d.preset], s => { o.SetPreset((d.preset + s + 5) % 5); ShowSettings(ret); });
            var res = Screen_.Where(r => r.x >= 1280).ToList(); int ri = Mathf.Max(0, res.FindIndex(r => r.x == d.width && r.y == d.height)); Row(c, "Resolution", $"{d.width} × {d.height}", s => { if (res.Count == 0) return; var r = res[(ri + s + res.Count) % res.Count]; d.width = r.x; d.height = r.y; o.ApplyScreen(); ShowSettings(ret); });
            Row(c, "Full screen", d.fullscreen ? "On" : "Off", _ => { d.fullscreen = !d.fullscreen; o.ApplyScreen(); ShowSettings(ret); }); Row(c, "Vertical sync", d.vsync ? "On" : "Off", _ => { d.vsync = !d.vsync; o.Commit(); ShowSettings(ret); });
            Row(c, "Render scale", $"{d.renderScale * 100:0}%", s => { d.renderScale = Mathf.Clamp(Mathf.Round(d.renderScale * 20 + s) / 20, .5f, 1); Redo(); }); Row(c, "Shadows", sh[d.shadows], s => { d.shadows = Mathf.Clamp(d.shadows + s, 0, 3); Redo(); }); Row(c, "Reflections", lv[d.reflections], s => { d.reflections = Mathf.Clamp(d.reflections + s, 0, 3); Redo(); }); Row(c, "Volumetric fog", lv[d.volumetrics], s => { d.volumetrics = Mathf.Clamp(d.volumetrics + s, 0, 3); Redo(); }); Row(c, "Post-processing", po[d.post], s => { d.post = Mathf.Clamp(d.post + s, 0, 2); Redo(); });
            Gap(c); Slide(c, "Brightness", -.3f, .3f, d.gamma, v => { d.gamma = v; }); Slide(c, "Mouse sensitivity", .2f, 3, d.sensitivity, v => d.sensitivity = v); Slide(c, "Camera motion", 0, 1, d.cameraMotion, v => d.cameraMotion = v);
            Gap(c); Slide(c, "Master volume", 0, 1, d.master, v => d.master = v); Slide(c, "Music", 0, 1, d.music, v => d.music = v); Slide(c, "Effects and ambience", 0, 1, d.effects, v => d.effects = v); Slide(c, "Voice", 0, 1, d.voice, v => d.voice = v); Row(c, "Subtitles", d.subtitles ? "On" : "Off", _ => { d.subtitles = !d.subtitles; o.Commit(); ShowSettings(ret); });
            var b = Item(c, "Back", ret); b.style.marginTop = 18;
        }
        static List<Vector2Int> Screen_ { get { var l = UnityEngine.Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)).Distinct().ToList(); return l; } }
        static void Gap(VisualElement c) { var g = new VisualElement(); g.style.height = 16; c.Add(g); }
        static VisualElement Line(VisualElement c, string name) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.height = 35; var l = Text(22, Ink); l.text = name; l.style.width = 330; r.Add(l); c.Add(r); return r; }
        void Row(VisualElement c, string name, string value, Action<int> step)
        {
            var r = Line(c, name); Label B(string t, int s) { var b = Text(24, Dim); b.text = t; b.pickingMode = PickingMode.Position; b.style.width = 34; b.style.unityTextAlign = TextAnchor.MiddleCenter; b.RegisterCallback<PointerEnterEvent>(_ => b.style.color = Color.white); b.RegisterCallback<PointerLeaveEvent>(_ => b.style.color = Dim); b.RegisterCallback<PointerDownEvent>(_ => step(s)); return b; }
            r.Add(B("‹", -1)); var v = Text(22, Color.white); v.text = value; v.style.width = 210; v.style.unityTextAlign = TextAnchor.MiddleCenter; r.Add(v); r.Add(B("›", 1));
        }
        void Slide(VisualElement c, string name, float lo, float hi, float val, Action<float> set) { var r = Line(c, name); var s = new Slider(lo, hi) { value = val }; s.style.width = 270; s.RegisterValueChangedCallback(e => { set(e.newValue); GraphicsOptions.I.Commit(); }); r.Add(s); }

        void Update()
        {
            if (Game.I.Busy || root == null) return; if (PaperInput()) return; bool esc = Keyboard.current?.escapeKey.wasPressedThisFrame == true || Gamepad.current?.startButton.wasPressedThisFrame == true; if (!esc) return;
            if (back != null) { var b = back; b(); } else if (screen == "" && PlayerController.I && !PlayerController.I.Locked) ShowPause();
        }
        void OnApplicationFocus(bool f) { if (!f && !Application.isEditor && screen == "" && PlayerController.I && !PlayerController.I.Locked && !Game.I.Busy) ShowPause(); }
    }
}
