using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// Reading: a page held up to the light, the manuscript on the desk, a page that types itself, a quiet note, the end of a chapter.
    public partial class ScreenUI
    {
        Label note; Coroutine noting; Action paperClose; int paperFrame; bool paperBusy; Action<int> paperTurn;
        static readonly Color PaperInk = new(.12f, .11f, .1f), Pencil = new(.36f, .19f, .15f);

        public void Note(string s)
        {
            if (root == null) return;
            if (note == null) { note = Text(20, new Color(.86f, .84f, .78f, .8f)); note.style.position = Position.Absolute; note.style.left = Length.Percent(7); note.style.bottom = Length.Percent(17); note.style.opacity = 0; Ease(note, 900); root.Add(note); }
            note.text = s; if (noting != null) StopCoroutine(noting); noting = StartCoroutine(NoteRun());
        }
        IEnumerator NoteRun() { note.style.opacity = 1; yield return new WaitForSecondsRealtime(4.8f); note.style.opacity = 0; }

        VisualElement Sheet(FragmentDef f, out Label body)
        {
            bool photo = f.kind == PaperKind.Photo, card = f.kind == PaperKind.Card; var s = new VisualElement { pickingMode = PickingMode.Ignore };
            s.style.width = photo ? 720 : card ? 560 : 640; if (!photo) s.style.minHeight = card ? 400 : 780; s.style.backgroundColor = photo ? new Color(.93f, .92f, .88f) : card ? new Color(.95f, .93f, .87f) : new Color(.9f, .87f, .79f);
            s.style.paddingLeft = s.style.paddingRight = photo ? 20 : 62; s.style.paddingTop = photo ? 20 : 58; s.style.paddingBottom = photo ? 26 : 58; s.style.rotate = new Rotate(new Angle(UnityEngine.Random.Range(-1.1f, 1.1f)));
            s.style.borderBottomWidth = s.style.borderRightWidth = 2; s.style.borderBottomColor = s.style.borderRightColor = new Color(0, 0, 0, .25f);
            if (photo) { var tex = Resources.Load<Texture2D>("Story/" + f.photo); var img = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; img.style.width = 680; img.style.height = 453; img.style.backgroundColor = new Color(.1f, .09f, .08f); s.Add(img); }
            body = Text(photo ? 25 : card ? 30 : f.kind == PaperKind.Notes ? 25 : 21, photo ? Pencil : PaperInk); body.style.whiteSpace = WhiteSpace.Normal; body.text = f.text;
            if (f.kind == PaperKind.Typed && type) body.style.unityFontDefinition = new StyleFontDefinition(type);
            if (photo || f.kind == PaperKind.Notes) body.style.unityFontStyleAndWeight = FontStyle.Italic;
            if (photo) { body.style.marginTop = 16; body.style.marginLeft = 8; } if (card) { body.style.unityTextAlign = TextAnchor.MiddleCenter; body.style.marginTop = 40; }
            s.Add(body); return s;
        }
        VisualElement Centre(float backdrop, string id)
        {
            page.Clear(); screen = id; Backdrop(backdrop); dot.style.display = DisplayStyle.None; prompt.style.opacity = 0; paperFrame = Time.frameCount;
            var c = new VisualElement { pickingMode = PickingMode.Ignore }; c.style.position = Position.Absolute; c.style.left = c.style.right = c.style.top = c.style.bottom = 0; c.style.justifyContent = Justify.Center; c.style.alignItems = Align.Center; page.Add(c);
            if (PlayerController.I) PlayerController.I.Locked = true; return c;
        }
        Label Hint(VisualElement c, string s) { var h = Text(18, Dim); h.text = s; h.style.marginTop = 26; c.Add(h); return h; }
        void Open(Action close) { paperClose = close; back = () => paperClose?.Invoke(); }
        void Put(Action done, bool freeCursor = false)
        {
            paperClose = null; paperTurn = null; back = null; page.Clear(); Backdrop(0); screen = ""; if (freeCursor) Cursor_(false); dot.style.display = DisplayStyle.Flex; StartCoroutine(Unlock()); done?.Invoke();
        }
        IEnumerator Unlock() { yield return null; if (PlayerController.I && screen == "") PlayerController.I.Locked = false; }   // the key that closed it must not reopen it

        public void ShowPaper(FragmentDef f, Action done)
        {
            var c = Centre(.74f, "paper"); c.Add(Sheet(f, out _)); Hint(c, "E   put it down"); Open(() => Put(done));
        }

        /// Everything she has recovered, in the author's order. Missing pages leave a gap in the numbering, which is the point.
        public void ShowManuscript()
        {
            var have = Chapter.All.Concat(new[] { Chapter.Next }).Where(f => Story.Has(f.id)).OrderBy(f => f.order).ToList(); int i = have.Count - 1;
            var c = Centre(.8f, "manuscript"); Cursor_(true);
            var head = Text(22, Dim); head.style.marginBottom = 18; c.Add(head); var holder = new VisualElement { pickingMode = PickingMode.Ignore }; c.Add(holder);
            var nav = new VisualElement(); nav.style.flexDirection = FlexDirection.Row; nav.style.marginTop = 20; c.Add(nav);
            Label Arrow(string t, int s) { var b = Text(34, Dim); b.text = t; b.pickingMode = PickingMode.Position; b.style.paddingLeft = b.style.paddingRight = 26; b.RegisterCallback<PointerEnterEvent>(_ => b.style.color = Color.white); b.RegisterCallback<PointerLeaveEvent>(_ => b.style.color = Dim); b.RegisterCallback<PointerDownEvent>(_ => paperTurn?.Invoke(s)); nav.Add(b); return b; }
            Arrow("‹", -1); var hint = Text(18, Dim); hint.text = "A / D  turn      E  close"; hint.style.alignSelf = Align.Center; nav.Add(hint); Arrow("›", 1);
            void Show()
            {
                holder.Clear();
                if (have.Count == 0) { head.text = "The manuscript"; var e = Text(24, Ink); e.text = "Her own pages, and nothing else yet.\nWhatever she finds out there will end up here."; e.style.unityTextAlign = TextAnchor.MiddleCenter; holder.Add(e); return; }
                head.text = $"The manuscript   ·   {i + 1} / {have.Count}   ·   {Story.Found} of {Chapter.Count} recovered"; holder.Add(Sheet(have[i], out _));
            }
            paperTurn = s => { if (have.Count == 0) return; int n = Mathf.Clamp(i + s, 0, have.Count - 1); if (n != i) { i = n; Sound.I.Play("paper", PlayerController.I ? PlayerController.I.cam.transform.position : Vector3.zero, .6f); Show(); } };
            Show(); Open(() => Put(null, true));
        }

        /// A page typed while she watches. E hurries it; once it has stopped, E puts it down.
        public void ShowTyping(string[] parts, Vector3 at, Action done)
        {
            var c = Centre(.7f, "typing"); var f = new FragmentDef("typing", 0, PaperKind.Typed, "", ""); var sheet = Sheet(f, out var body); body.style.fontSize = 22; c.Add(sheet); var hint = Hint(c, ""); paperBusy = true; bool hurry = false;
            Open(() => { if (paperBusy) hurry = true; else Put(done); });
            StartCoroutine(Type());
            IEnumerator Type()
            {
                string shown = "";
                for (int p = 0; p < parts.Length; p++)
                {
                    if (p > 0) { shown += "\n\n"; body.text = shown; if (!hurry) { yield return new WaitForSeconds(2.4f); Sound.I.Play("typewriter_bell", at, .8f); yield return new WaitForSeconds(1.2f); } }
                    foreach (char ch in parts[p])
                    {
                        shown += ch; body.text = shown + "<alpha=#00>|"; if (hurry) continue;
                        if (ch == '\n') { Sound.I.Play("typewriter_bell", at, .6f); yield return new WaitForSeconds(.9f); }
                        else if (ch != ' ' && UnityEngine.Random.value < .6f) Sound.I.Play("typewriter_key", at, .55f);
                        yield return new WaitForSeconds(ch == '.' || ch == ',' || ch == ':' ? .22f : .055f);
                    }
                }
                body.text = shown; paperBusy = false; hint.text = "E   put it down";
            }
        }

        VisualElement whiteLayer;
        /// A fade to white, for where nothing has been written.
        public IEnumerator White(float to, float seconds)
        {
            if (root == null) yield break; if (whiteLayer == null) { whiteLayer = new VisualElement { pickingMode = PickingMode.Ignore }; whiteLayer.style.position = Position.Absolute; whiteLayer.style.left = whiteLayer.style.right = whiteLayer.style.top = whiteLayer.style.bottom = 0; whiteLayer.style.backgroundColor = new Color(.97f, .96f, .93f); whiteLayer.style.opacity = 0; root.Add(whiteLayer); }
            float from = whiteLayer.resolvedStyle.opacity; if (float.IsNaN(from)) from = 1 - to; for (float t = 0; t < 1; t += Time.unscaledDeltaTime / seconds) { whiteLayer.style.opacity = Mathf.Lerp(from, to, t * t * (3 - 2 * t)); yield return null; } whiteLayer.style.opacity = to;
        }

        public IEnumerator ChapterCard(string a, string b)
        {
            yield return Fade(1, 2.6f); var card = new VisualElement { pickingMode = PickingMode.Ignore }; card.style.position = Position.Absolute; card.style.left = card.style.right = card.style.top = card.style.bottom = 0; card.style.justifyContent = Justify.Center; card.style.alignItems = Align.Center; card.style.opacity = 0; Ease(card, 1600); root.Add(card);
            var t = Text(52, Ink); t.text = a; if (type) t.style.unityFontDefinition = new StyleFontDefinition(type); card.Add(t); var s = Text(30, Dim); s.text = b; s.style.unityFontStyleAndWeight = FontStyle.Italic; s.style.marginTop = 14; card.Add(s);
            yield return null; card.style.opacity = 1; yield return new WaitForSeconds(6); card.style.opacity = 0; yield return new WaitForSeconds(1.8f); card.RemoveFromHierarchy(); yield return Fade(0, 2.6f);
        }

        /// Called first in Update: E (or click, or the pad) puts a page down; A and D turn the manuscript.
        bool PaperInput()
        {
            if (paperClose == null || Time.frameCount <= paperFrame + 1) return paperClose != null;
            var k = Keyboard.current; var g = Gamepad.current; var m = Mouse.current;
            bool put = k?.eKey.wasPressedThisFrame == true || g?.buttonSouth.wasPressedThisFrame == true || g?.buttonEast.wasPressedThisFrame == true || screen != "manuscript" && m?.leftButton.wasPressedThisFrame == true;
            if (put) { paperClose(); return true; }
            if (paperTurn != null) { if (k?.aKey.wasPressedThisFrame == true || k?.leftArrowKey.wasPressedThisFrame == true || g?.dpad.left.wasPressedThisFrame == true) paperTurn(-1); if (k?.dKey.wasPressedThisFrame == true || k?.rightArrowKey.wasPressedThisFrame == true || g?.dpad.right.wasPressedThisFrame == true) paperTurn(1); }
            return false;
        }
    }
}
