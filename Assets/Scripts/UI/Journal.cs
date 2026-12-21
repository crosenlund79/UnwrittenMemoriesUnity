using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// Claire's notebook (J, or the gamepad's View button). She writes down what she has actually seen and heard, at the house's hour, in her own words, with a small pencil drawing now and then.
    /// Entries come from Resources/Journal/entries.txt; the game only says when something happened (Note) and when she has looked into it (Resolve). Kept in the save, never twice.
    public class Journal : MonoBehaviour
    {
        public static Journal I { get; private set; }
        public class Entry { public string id, title, sketch, text, after; }
        readonly Dictionary<string, Entry> entries = new(); readonly Dictionary<string, Texture2D> sketches = new();
        VisualElement root, veil, book, left, right; Label notice, hint; Font hand, serif; Texture2D paper; bool open; int spread; float noticeUntil; CursorLockMode was; bool wasLocked;
        static readonly Color Graphite = new(.2f, .19f, .18f), Ink = new(.09f, .12f, .24f), Faint = new(.2f, .19f, .18f, .55f);
        public bool Open => open;
        GameState S => Game.I.State;

        void Awake()
        {
            I = this; hand = Resources.Load<Font>("Fonts/Kalam"); serif = Resources.Load<Font>("Fonts/EBGaramond"); paper = Resources.Load<Texture2D>("Journal/paper"); var t = Resources.Load<TextAsset>("Journal/entries");
            if (t) foreach (var raw in t.text.Split('\n')) { var f = raw.TrimEnd('\r').Split('|'); if (raw.StartsWith("#") || f.Length < 4) continue; entries[f[0]] = new Entry { id = f[0], title = f[1], sketch = f[2], text = f[3], after = f.Length > 4 ? f[4] : "" }; }
        }
        void Start()
        {
            root = GetComponent<UIDocument>()?.rootVisualElement; if (root == null) return;
            notice = new Label { pickingMode = PickingMode.Ignore }; var s = notice.style; s.position = Position.Absolute; s.right = Length.Percent(5); s.bottom = Length.Percent(7); s.fontSize = 21; s.color = new Color(.86f, .84f, .78f, .75f); s.opacity = 0; if (serif) s.unityFontDefinition = new StyleFontDefinition(serif); s.unityFontStyleAndWeight = FontStyle.Italic;
            s.transitionProperty = new List<StylePropertyName> { "opacity" }; s.transitionDuration = new List<TimeValue> { new(900, TimeUnit.Millisecond) }; s.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 5, color = new Color(0, 0, 0, .9f) }; root.Add(notice);
            veil = new VisualElement { pickingMode = PickingMode.Position }; var v = veil.style; v.position = Position.Absolute; v.left = v.right = v.top = v.bottom = 0; v.backgroundColor = new Color(.005f, .006f, .006f, .82f); v.display = DisplayStyle.None; v.alignItems = Align.Center; v.justifyContent = Justify.Center; root.Add(veil);
            book = new VisualElement(); book.style.flexDirection = FlexDirection.Row; book.style.width = 1340; book.style.height = 900; veil.Add(book); left = Page(true); right = Page(false);
            hint = new Label("‹  ›   turn the page        J   close"); hint.style.position = Position.Absolute; hint.style.bottom = 26; hint.style.fontSize = 19; hint.style.color = new Color(.86f, .84f, .78f, .5f); if (serif) hint.style.unityFontDefinition = new StyleFontDefinition(serif); veil.Add(hint);
            left.RegisterCallback<PointerDownEvent>(_ => Turn(-1)); right.RegisterCallback<PointerDownEvent>(_ => Turn(1));
        }
        VisualElement Page(bool l)
        {
            var p = new VisualElement(); var s = p.style; s.width = 670; s.height = 900; s.paddingLeft = l ? 70 : 92; s.paddingRight = l ? 84 : 58; s.paddingTop = 64; s.paddingBottom = 60; s.overflow = Overflow.Hidden;
            if (paper) s.backgroundImage = new StyleBackground(paper); s.unityBackgroundImageTintColor = l ? new Color(.94f, .93f, .9f) : Color.white; book.Add(p);
            if (l) { s.borderRightWidth = 2; s.borderRightColor = new Color(0, 0, 0, .35f); } return p;
        }

        // ---------------------------------------------------------------- what the game tells it
        public bool Has(string id) => S.journal.Exists(r => r.id == id);
        /// Claire writes it down, if she has not already.
        public void Note(string id)
        {
            if (Game.I.Mode != PlayMode.Story || !entries.ContainsKey(id) || Has(id)) return; float m = HouseTime.I ? HouseTime.I.Minutes : S.minutes; S.journal.Add(new JournalRecord { id = id, minutes = m });
            Sound.I.Play("pencil", Vector3.zero, 1, 1.2f); Notify("She writes something down"); if (open) Draw();
        }
        /// What Claire says or overhears, and what she makes of it: line id -> (entry, and whether this line settles it).
        static readonly Dictionary<string, (string id, bool settles)> Lines = new()
        {
            ["c_wake_2"] = ("waking", false), ["c_bf_1"] = ("waking", true), ["c_bf_2"] = ("breakfast", false), ["c_bf_3"] = ("breakfast", false), ["c_hall_1"] = ("hall", false), ["c_up_1"] = ("drawing", true),
            ["d_plate_1"] = ("plate", false), ["c_plate_1"] = ("plate", false), ["c_clock_1"] = ("clock", false), ["c_clock_2"] = ("clock", true), ["d_clock_4"] = ("clock", false), ["c_garage"] = ("car", false),
            ["c_gar_2"] = ("toolshed", false), ["d_gar_3"] = ("toolshed", false), ["c_steps_1"] = ("footsteps", false), ["c_steps_3"] = ("footsteps", true), ["c_cupboard"] = ("cupboard", false), ["c_calendar"] = ("calendar", false),
            ["c_gift"] = ("gift", false), ["c_forest_1"] = ("forest", false), ["c_forest_3"] = ("forest_again", false), ["c_mirror"] = ("mirror", false), ["d_end_3"] = ("porch", false),
        };
        public void Heard(string line) { if (!Lines.TryGetValue(line, out var x)) return; Note(x.id); if (x.settles) Resolve(x.id); }
        /// She has looked into it. Written underneath, in ink.
        public void Resolve(string id)
        {
            var r = S.journal.Find(x => x.id == id); if (r == null || r.resolved || !entries.TryGetValue(id, out var e) || string.IsNullOrEmpty(e.after)) return; r.resolved = true; r.resolvedAt = HouseTime.I ? HouseTime.I.Minutes : S.minutes;
            Sound.I.Play("pencil", Vector3.zero, .8f, .6f); Notify("She adds a line to her notebook"); if (open) Draw();
        }
        public bool Resolved(string id) { var r = S.journal.Find(x => x.id == id); return r != null && r.resolved; }
        void Notify(string s) { if (notice == null) return; notice.text = s + "   ·   J"; notice.style.opacity = 1; noticeUntil = Time.unscaledTime + 5; }
        /// Developer tools: back to a clean notebook for testing.
        public void Forget(string id) => S.journal.RemoveAll(r => r.id == id);

        // ---------------------------------------------------------------- the notebook itself
        bool Allowed => Game.I.Mode == PlayMode.Story && !Game.I.Busy && PlayerController.I && !PlayerController.I.Locked && !Game.I.UI.Paused && Game.I.UI.Screen == "" && !(GetComponent<CheatMenu>()?.Open ?? false);
        void Update()
        {
            if (root == null) return; if (notice.resolvedStyle.opacity > 0 && Time.unscaledTime > noticeUntil) notice.style.opacity = 0;
            var kb = Keyboard.current; var gp = Gamepad.current; bool j = kb?.jKey.wasPressedThisFrame == true || gp?.selectButton.wasPressedThisFrame == true;
            if (!open) { if (j && Allowed) Show(true); return; }
            if (j || kb?.escapeKey.wasPressedThisFrame == true || gp?.buttonEast.wasPressedThisFrame == true || Game.I.Busy) { Show(false); return; }
            if (kb?.rightArrowKey.wasPressedThisFrame == true || kb?.dKey.wasPressedThisFrame == true || gp?.rightShoulder.wasPressedThisFrame == true || gp?.dpad.right.wasPressedThisFrame == true) Turn(1);
            if (kb?.leftArrowKey.wasPressedThisFrame == true || kb?.aKey.wasPressedThisFrame == true || gp?.leftShoulder.wasPressedThisFrame == true || gp?.dpad.left.wasPressedThisFrame == true) Turn(-1);
        }
        void Show(bool on)
        {
            if (on == open) return; open = on; var p = PlayerController.I;
            if (on) { wasLocked = p.Locked; p.Locked = true; was = UnityEngine.Cursor.lockState; UnityEngine.Cursor.lockState = CursorLockMode.None; UnityEngine.Cursor.visible = true; Time.timeScale = 0; spread = Mathf.Max(0, (Pages().Count - 1) / 2); Draw(); veil.style.display = DisplayStyle.Flex; Sound.I.Play("journal_open", Vector3.zero); notice.style.opacity = 0; }
            else { veil.style.display = DisplayStyle.None; Time.timeScale = 1; UnityEngine.Cursor.lockState = was == CursorLockMode.None ? CursorLockMode.Locked : was; UnityEngine.Cursor.visible = false; Sound.I.Play("journal_page", Vector3.zero, .6f); StartCoroutine(Release()); }
        }
        /// One frame later, so that the key that closed it does not also open the pause menu.
        IEnumerator Release() { yield return null; if (PlayerController.I && !Game.I.Holding) PlayerController.I.Locked = wasLocked; }
        void Turn(int d) { int n = Mathf.Max(0, (Pages().Count - 1) / 2), to = Mathf.Clamp(spread + d, 0, n); if (to == spread) return; spread = to; Sound.I.Play("journal_page", Vector3.zero); Draw(); }

        /// Entries laid out two to a page; a long one with a drawing takes a page to itself.
        List<List<JournalRecord>> Pages()
        {
            var pages = new List<List<JournalRecord>> { new() }; int room = 0;
            foreach (var r in S.journal) { if (!entries.TryGetValue(r.id, out var e)) continue; int cost = 1 + (string.IsNullOrEmpty(e.sketch) ? 0 : 1) + (e.text.Length > 190 ? 1 : 0); if (room + cost > 3 && pages[^1].Count > 0) { pages.Add(new()); room = 0; } pages[^1].Add(r); room += cost; }
            return pages;
        }
        void Draw()
        {
            var pages = Pages(); left.Clear(); right.Clear(); int a = spread * 2;
            if (S.journal.Count == 0) { Words(left, "Nothing written yet.", 26, Faint); }
            int lastDay = a > 0 && pages[a - 1].Count > 0 ? Day(pages[a - 1][^1].minutes) : -1;
            for (int k = 0; k < 2; k++) { int i = a + k; if (i >= pages.Count) break; var page = k == 0 ? left : right; foreach (var r in pages[i]) { int d = Day(r.minutes); if (d != lastDay) { Date(page, d); lastDay = d; } Write(page, r, entries[r.id]); } Folio(page, i + 1); }
        }
        static int Day(float minutes) => Mathf.FloorToInt(minutes / 1440);
        void Date(VisualElement p, int day) { string[] wd = { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" }; var l = Words(p, $"{wd[(day % 7 + 7) % 7]}, {20 + day} December", 30, Graphite); l.style.unityTextAlign = TextAnchor.MiddleRight; l.style.marginBottom = 10; }
        void Folio(VisualElement p, int n) { var l = Words(p, n.ToString(), 20, Faint); l.style.position = Position.Absolute; l.style.bottom = 26; l.style.left = 0; l.style.right = 0; l.style.unityTextAlign = TextAnchor.MiddleCenter; }
        void Write(VisualElement p, JournalRecord r, Entry e)
        {
            int m = (int)Mathf.Repeat(r.minutes, 1440); var head = Words(p, $"{m / 60:00}:{m % 60:00}  —  {e.title}", 29, Graphite); head.style.marginTop = 10; head.style.unityFontStyleAndWeight = FontStyle.Bold;
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.FlexStart; p.Add(row);
            var body = Words(row, e.text, 24, Graphite); body.style.flexGrow = 1; body.style.flexShrink = 1;
            if (!string.IsNullOrEmpty(e.sketch)) { if (!sketches.TryGetValue(e.sketch, out var tex)) sketches[e.sketch] = tex = Resources.Load<Texture2D>("Journal/sketch_" + e.sketch); if (tex) { var im = new VisualElement(); im.style.width = 190; im.style.height = 139; im.style.flexShrink = 0; im.style.marginLeft = 12; im.style.backgroundImage = new StyleBackground(tex); im.style.rotate = new Rotate(new Angle(Mathf.Repeat(e.id.GetHashCode(), 5) - 2.5f)); row.Add(im); } }
            if (string.IsNullOrEmpty(e.after)) return;
            if (r.resolved) { var after = Words(p, "Later:  " + e.after, 24, Ink); after.style.marginLeft = 18; }
            else { var q = Words(p, "(not looked into yet)", 21, Faint); q.style.marginLeft = 18; q.style.unityFontStyleAndWeight = FontStyle.Italic; }
        }
        Label Words(VisualElement p, string s, int size, Color c) { var l = new Label(s) { pickingMode = PickingMode.Ignore }; l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 4; if (hand) l.style.unityFontDefinition = new StyleFontDefinition(hand); p.Add(l); return l; }
    }
}
