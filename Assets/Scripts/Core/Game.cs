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
            gameObject.AddComponent<GraphicsOptions>(); gameObject.AddComponent<Sound>(); gameObject.AddComponent<Dialogue>(); UI = gameObject.AddComponent<ScreenUI>(); gameObject.AddComponent<PerformanceOverlay>();
        }
        IEnumerator Start() { yield return null; if (SceneManager.GetActiveScene().name == "Boot") Load(PlayMode.Menu); }

        public void NewGame() { State = new GameState { started = true }; State.Save(); if (Property && Mode == PlayMode.Menu) Property.Arrive(); else Load(PlayMode.Story); }
        public void Continue() => Load(PlayMode.Story);
        public void ToMenu() { Remember(); Load(PlayMode.Menu); }
        public void Load(PlayMode mode) { if (!Busy) StartCoroutine(Travel(mode)); }

        IEnumerator Travel(PlayMode mode)
        {
            Busy = true; Time.timeScale = 1; UI.CloseAll(); if (PlayerController.I) PlayerController.I.Locked = true;
            Sound.I.FadeWorld(0, .9f); yield return UI.Fade(1, .9f);
            Dialogue.I.Clear(); Sound.I.StopAll();                                  // every voice ends before its scene does
            yield return new WaitForSecondsRealtime(.35f); yield return SceneManager.LoadSceneAsync("Transit", LoadSceneMode.Single);
            yield return null; yield return Resources.UnloadUnusedAssets(); System.GC.Collect(); Mode = mode;
            var op = SceneManager.LoadSceneAsync(Scene, LoadSceneMode.Single); op.allowSceneActivation = false;
            while (op.progress < .9f) yield return null;
            op.allowSceneActivation = true; while (!op.isDone) yield return null;
            GraphicsOptions.I.Apply(); if (Property) Property.Enter(mode);
            for (int i = 0; i < 20; i++) yield return null;                        // fog history, shadows and the acoustic scene settle behind black
            Busy = false; Sound.I.FadeWorld(1, 2.5f); yield return UI.Fade(0, mode == PlayMode.Menu ? 3.2f : 2.2f);
        }

        /// Keeps the place and the hour, so Continue wakes up where she was.
        public void Remember()
        {
            if (Mode != PlayMode.Story || !State.started) return; var p = PlayerController.I; if (p && !p.Locked) { State.at = p.transform.position; State.yaw = p.Yaw; State.placed = true; }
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
