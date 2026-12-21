using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UnwrittenMemories
{
    /// The chapter of the evening, from its story stage. At a new chapter its name rises gently in the middle of the picture, then settles small in a corner.
    /// Names say nothing about what is true. It can be switched off in Settings.
    public class Chapter : MonoBehaviour
    {
        public static readonly (int from, string number, string name)[] Chapters = { (0, "I", "Morning"), (2, "II", "The Holiday"), (5, "III", "Afternoon Light"), (7, "IV", "Dusk"), (Evening.Free, "V", "The Long Evening") };
        public static int Of(int stage) { int k = 0; for (int i = 0; i < Chapters.Length; i++) if (stage >= Chapters[i].from) k = i; return k; }
        VisualElement root; Label big, small; Font serif; int shown = -1; Coroutine running;
        static readonly Color Ivory = new(.88f, .85f, .76f);

        void Start()
        {
            root = GetComponent<UIDocument>()?.rootVisualElement; if (root == null) return; serif = Resources.Load<Font>("Fonts/EBGaramond");
            big = Text(46, 2600); big.style.left = 0; big.style.right = 0; big.style.top = Length.Percent(38); big.style.unityTextAlign = TextAnchor.MiddleCenter; big.style.letterSpacing = 3;
            small = Text(18, 1800); small.style.left = Length.Percent(3.2f); small.style.top = Length.Percent(4); small.style.letterSpacing = 1.5f;
        }
        Label Text(int size, int ms)
        {
            var l = new Label { pickingMode = PickingMode.Ignore }; var s = l.style; s.position = Position.Absolute; s.fontSize = size; s.color = Ivory; s.opacity = 0; if (serif) s.unityFontDefinition = new StyleFontDefinition(serif);
            s.transitionProperty = new List<StylePropertyName> { "opacity" }; s.transitionDuration = new List<TimeValue> { new(ms, TimeUnit.Millisecond) }; s.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 8, color = new Color(0, 0, 0, .9f) }; root.Add(l); return l;
        }
        bool Playing => Game.I.Mode == PlayMode.Story && !Game.I.Busy && PlayerController.I && !PlayerController.I.Locked && Game.I.UI.Screen == "" && !(Journal.I && Journal.I.Open);
        void Update()
        {
            if (root == null) return; bool on = GraphicsOptions.I.Data.chapters, play = Playing; var st = Game.I.State;
            if (!on || Game.I.Mode != PlayMode.Story) { big.style.opacity = 0; small.style.opacity = 0; shown = -1; return; }
            if (!play) { small.style.opacity = 0; if (running == null) big.style.opacity = 0; return; }
            int c = Of(st.stage); if (c != shown && running == null) { bool fresh = c != st.chapterSeen; shown = c; st.chapterSeen = c; running = StartCoroutine(Announce(c, fresh)); }
            if (running == null) small.style.opacity = .42f;
        }
        /// A new chapter is announced in full; one already seen (Continue) only returns to its corner.
        IEnumerator Announce(int c, bool fresh)
        {
            var (_, n, name) = Chapters[c]; small.text = $"{n}  ·  {name}"; small.style.opacity = 0;
            if (fresh) { big.text = $"{n}\n<size=60%>{name}</size>"; yield return new WaitForSeconds(1.2f); big.style.opacity = 1; yield return new WaitForSeconds(5.5f); big.style.opacity = 0; yield return new WaitForSeconds(2.2f); }
            running = null;
        }
    }
}
