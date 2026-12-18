using UnityEngine;
using UnityEngine.InputSystem;

namespace UnwrittenMemories
{
    /// Developer controls for the Shadows of Death (F8): spawn by personality, clear, freeze, pace, detection range, dread,
    /// trigger any encounter or detector lie, and an optional overlay of where they can hold and what each is doing.
    public class ShadowConsole : MonoBehaviour
    {
        public static ShadowConsole I { get; private set; }
        bool open, overlay; Personality pick = Personality.Stalker; bool inView = true; Vector2 scroll; GUIStyle box, small;
        public static void Ensure() { if (I || !Game.I) return; I = Game.I.gameObject.AddComponent<ShadowConsole>(); }
        void Awake() => I = this;

        void Update()
        {
            var kb = Keyboard.current; if (kb == null) return;
            if (kb.f8Key.wasPressedThisFrame && ShadowHaunt.I) Toggle(!open);
            if (open && (!ShadowHaunt.I || !PlayerController.I)) Toggle(false);
        }
        void Toggle(bool o)
        {
            open = o; var pc = PlayerController.I; if (!pc) return;
            if (o) { pc.Locked = true; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } else { pc.Locked = false; Game.I.UI.ShowGame(); }
        }

        void OnGUI()
        {
            var h = ShadowHaunt.I; if (!h) return;
            box ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, fontSize = 13 }; small ??= new GUIStyle(GUI.skin.label) { fontSize = 12, normal = { textColor = new Color(.85f, .78f, 1f) } };
            if (overlay && Look.Cam) Overlay(h);
            if (!open) { GUI.Label(new Rect(10, Screen.height - 24, 400, 20), "F8  Shadows of Death controls", small); return; }
            GUILayout.BeginArea(new Rect(16, 16, 380, Screen.height - 32), GUI.skin.window); scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label($"<b>Shadows of Death</b>   {h.env}   places {h.lurks.Count}", new GUIStyle(GUI.skin.label) { richText = true, fontSize = 15 });
            GUILayout.Label($"phase {h.phase}   dread {h.dread:0.00}   shadows {h.shadows.Count}   last {h.LastEncounter?.ToString() ?? "-"}");
            GUILayout.Space(6); GUILayout.Label("Spawn");
            GUILayout.BeginHorizontal(); foreach (Personality p in System.Enum.GetValues(typeof(Personality))) if (GUILayout.Toggle(pick == p, p.ToString(), "Button")) pick = p; GUILayout.EndHorizontal();
            inView = GUILayout.Toggle(inView, "appear where she is looking (else: unseen, by its own rules)");
            GUILayout.BeginHorizontal(); if (GUILayout.Button("Spawn " + pick)) h.Spawn(pick, inView); if (GUILayout.Button("Clear all")) { foreach (var s in h.shadows.ToArray()) h.Remove(s); } GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal(); h.frozen = GUILayout.Toggle(h.frozen, "Freeze all"); overlay = GUILayout.Toggle(overlay, "Overlay"); ShadowHaunt.Enabled = GUILayout.Toggle(ShadowHaunt.Enabled, "Haunts on (next scene)"); GUILayout.EndHorizontal();
            GUILayout.Space(6); GUILayout.Label("Pacing");
            GUILayout.BeginHorizontal(); foreach (ShadowHaunt.Phase p in System.Enum.GetValues(typeof(ShadowHaunt.Phase))) if (GUILayout.Toggle(h.phase == p, p.ToString(), "Button")) if (h.phase != p) h.Force(p); GUILayout.EndHorizontal();
            GUILayout.Label($"Dread {h.dread:0.00}"); h.dread = GUILayout.HorizontalSlider(h.dread, 0, 1);
            GUILayout.Label($"Detection range {Detector.Range:0} m"); Detector.Range = Mathf.Round(GUILayout.HorizontalSlider(Detector.Range, 5, 40));
            GUILayout.Space(6); GUILayout.Label("Encounters (by the nearest shadow)");
            int n = 0; GUILayout.BeginHorizontal();
            foreach (Encounter e in System.Enum.GetValues(typeof(Encounter))) { if (GUILayout.Button(e.ToString())) Fire(h, e); if (++n % 3 == 0) { GUILayout.EndHorizontal(); GUILayout.BeginHorizontal(); } }
            GUILayout.EndHorizontal();
            GUILayout.Label("Detector lies"); GUILayout.BeginHorizontal(); foreach (Detector.GhostKind k in System.Enum.GetValues(typeof(Detector.GhostKind))) if (GUILayout.Button(k.ToString()) && Detector.I) Detector.I.Ghost(k, 6); GUILayout.EndHorizontal();
            GUILayout.Label("Each shadow"); foreach (var s in h.shadows.ToArray())
            {
                if (!s) continue; GUILayout.BeginHorizontal(); GUILayout.Label($"{s.State}  {s.Distance:0.0} m{(s.Seen ? "  seen" : "")}{(s.Looked ? " LOOKED" : "")}", GUILayout.Width(250));
                if (GUILayout.Button("hunt", GUILayout.Width(44))) s.Hunt(); if (GUILayout.Button("x", GUILayout.Width(22))) h.Remove(s); GUILayout.EndHorizontal();
            }
            GUILayout.Space(8); if (GUILayout.Button("Close (F8)")) Toggle(false);
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
        void Fire(ShadowHaunt h, Encounter e)
        {
            Shadow best = null; float bd = 1e9f; foreach (var s in h.shadows) if (s && s.Shown && s.Distance < bd) { bd = s.Distance; best = s; }
            Toggle(false); ShadowEncounter.Abort(); ShadowEncounter.Run(e, best);
        }
        void Overlay(ShadowHaunt h)
        {
            var cam = PlayerController.I ? PlayerController.I.cam : null; if (!cam) return;
            foreach (var l in h.lurks) { var v = cam.WorldToScreenPoint(l.pos); if (v.z < 0 || v.z > 25) continue; GUI.color = Color.Lerp(new Color(1, .9f, .5f), new Color(.5f, .2f, 1), l.dark); GUI.Label(new Rect(v.x - 4, Screen.height - v.y - 8, 20, 16), l.kind == LurkKind.Ceiling ? "^" : l.kind == LurkKind.Corner ? "+" : "·"); }
            GUI.color = Color.white;
            foreach (var s in h.shadows) { if (!s || !s.Shown) continue; var v = cam.WorldToScreenPoint(s.Head + Vector3.up * .3f); if (v.z < 0) continue; GUI.Label(new Rect(v.x - 80, Screen.height - v.y - 20, 220, 20), s.State, small); }
        }
    }
}
