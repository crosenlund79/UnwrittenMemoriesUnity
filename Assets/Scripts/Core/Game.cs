using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnwrittenMemories
{
    /// The only persistent object. One property, one scene: the menu looks at the same cabin the story happens in.
    public class Game : MonoBehaviour
    {
        public static Game I { get; private set; }
        public GameState State { get; private set; }
        public PlayMode Mode { get; set; } = PlayMode.Menu;
        public bool Busy { get; private set; }
        /// The evening has ended badly: nothing may be saved until it is taken up again.
        public bool Holding { get; set; }
        public Property Property { get; set; }
        public ScreenUI UI { get; private set; }
        public SoundBank Bank { get; private set; }
        public const string Scene = "Cabin";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Create() { if (I) return; var go = new GameObject("Game"); DontDestroyOnLoad(go); go.AddComponent<Game>(); }

        void Awake()
        {
            I = this; State = GameState.Load(); Bank = Resources.Load<SoundBank>("SoundBank"); if (!Bank) Bank = ScriptableObject.CreateInstance<SoundBank>();
            Application.wantsToQuit -= QuietFirst; Application.wantsToQuit += QuietFirst;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged -= Leaving; UnityEditor.EditorApplication.playModeStateChanged += Leaving;
#endif
            gameObject.AddComponent<GraphicsOptions>(); gameObject.AddComponent<Sound>(); gameObject.AddComponent<Dialogue>(); UI = gameObject.AddComponent<ScreenUI>(); gameObject.AddComponent<PerformanceOverlay>(); gameObject.AddComponent<CheatMenu>(); gameObject.AddComponent<Journal>(); gameObject.AddComponent<Chapter>(); gameObject.AddComponent<Stress>();
        }
        IEnumerator Start() { yield return null; if (SceneManager.GetActiveScene().name == "Boot") Load(PlayMode.Menu); }

        public void NewGame() { State = new GameState { started = true }; State.Save(); if (Property && Mode == PlayMode.Menu) Property.Arrive(); else Load(PlayMode.Story); }
        public void Continue() => Load(PlayMode.Story);
        public void ToMenu() { Remember(); Load(PlayMode.Menu); }
        /// Back to where the evening was last kept: near the house, before the trees.
        public void Retry() { State = GameState.Load(); State.refusals = 0; State.Save(); Load(PlayMode.Story); }
        public void Load(PlayMode mode) { if (!Busy) StartCoroutine(Travel(mode)); }

        IEnumerator Travel(PlayMode mode)
        {
            Busy = true; if (Unsaved) { Unsaved = false; State = GameState.Load(); } Time.timeScale = 1; UI.CloseAll(); if (PlayerController.I) PlayerController.I.Locked = true;
            Sound.I.FadeWorld(0, .9f); yield return UI.Fade(1, .9f);
            Dialogue.I.Clear(); Sound.I.StopAll();                                  // every voice ends before its scene does
            yield return new WaitForSecondsRealtime(.35f); yield return SceneManager.LoadSceneAsync("Transit", LoadSceneMode.Single);
            yield return null; yield return Resources.UnloadUnusedAssets(); System.GC.Collect(); Mode = mode;
            var op = SceneManager.LoadSceneAsync(Scene, LoadSceneMode.Single); op.allowSceneActivation = false;
            while (op.progress < .9f) yield return null;
            op.allowSceneActivation = true; while (!op.isDone) yield return null;
            Holding = false; GraphicsOptions.I.Apply(); if (Property) Property.Enter(mode);
            for (int i = 0; i < 20; i++) yield return null;                        // fog history, shadows and the acoustic scene settle behind black
            Busy = false; Sound.I.FadeWorld(1, 2.5f); yield return UI.Fade(0, mode == PlayMode.Menu ? 3.2f : 2.2f);
        }

        /// Set while something other than her evening is being played (the character prototype): nothing is written, and leaving it reads her own evening back.
        public bool Unsaved { get; set; }
        /// Keeps the place and the hour, so Continue wakes up where she was.
        public void Remember()
        {
            if (Unsaved || Mode != PlayMode.Story || !State.started || Holding) return; var p = PlayerController.I; if (p && !p.Locked && Property && Property.evening.forest.Keep(out var at, out float yaw)) { State.at = at; State.yaw = yaw; State.placed = true; }
            if (HouseTime.I) State.minutes = HouseTime.I.Minutes; State.Save();
        }
        void OnApplicationQuit() => Remember();

        static bool QuietFirst() { if (!Application.isEditor) { AudioListener.volume = 0; Sound.Drain(); } return true; }
#if UNITY_EDITOR
        static void Leaving(UnityEditor.PlayModeStateChange s) { if (s == UnityEditor.PlayModeStateChange.ExitingPlayMode) Sound.Drain(); }
#endif
        public void Quit()
        {
            Remember();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
