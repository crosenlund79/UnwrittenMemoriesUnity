using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnwrittenMemories
{
    /// The only persistent object. Owns state and moves between environments: fade, silence, unload to the empty Transit scene, load.
    public class Game : MonoBehaviour
    {
        public static Game I { get; private set; }
        public GameState State { get; private set; }
        public PlayMode Mode { get; private set; } = PlayMode.Menu;
        public bool Busy { get; private set; }
        public EnvironmentRoot Environment { get; set; }
        public ScreenUI UI { get; private set; }
        public SoundBank Bank { get; private set; }
        public static readonly string[] SceneNames = { "Woodland", "Hall", "HospitalRoom", "E01_Sink", "E02_Carnival", "E03_BurnWard", "E04_Cane", "E05_MannequinMaze", "E06_Balancing", "E07_Drowning", "E08_SoundMaze", "E09_SleepParalysis", "E10_Forest", "E11_ShadowLab", "E12_Sunday" };
        public static bool IsExperiment(EnvironmentId id) => (int)id >= (int)EnvironmentId.Sink;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Create()
        {
            if (I) return; var go = new GameObject("Game"); DontDestroyOnLoad(go); go.AddComponent<Game>();
        }

        void Awake()
        {
            I = this; State = GameState.Load(); Bank = Resources.Load<SoundBank>("SoundBank"); if (!Bank) Bank = ScriptableObject.CreateInstance<SoundBank>();
            Application.wantsToQuit -= QuietFirst; Application.wantsToQuit += QuietFirst;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.playModeStateChanged -= Leaving; UnityEditor.EditorApplication.playModeStateChanged += Leaving;
#endif
            gameObject.AddComponent<GraphicsOptions>(); gameObject.AddComponent<Sound>(); gameObject.AddComponent<Perception>(); UI = gameObject.AddComponent<ScreenUI>(); gameObject.AddComponent<PerformanceOverlay>();
        }

        IEnumerator Start()
        {
            yield return null;
            if (SceneManager.GetActiveScene().name == "Boot") Go(EnvironmentId.Woodland, PlayMode.Menu);
        }

        public void Go(EnvironmentId id, PlayMode mode, string entry = null) { if (!Busy) StartCoroutine(Travel(id, mode, entry)); }

        IEnumerator Travel(EnvironmentId id, PlayMode mode, string entry)
        {
            Busy = true; Time.timeScale = 1; UI.CloseAll(); if (PlayerController.I) PlayerController.I.Locked = true;
            Sound.I.FadeWorld(0, .9f); yield return UI.Fade(1, .9f);
            Sound.I.StopAll(); Perception.I.Clear();                              // every voice ends before its scene does, and every disturbance with it
            yield return new WaitForSecondsRealtime(.35f); yield return SceneManager.LoadSceneAsync("Transit", LoadSceneMode.Single); // releases the old geometry and acoustic scene
            yield return null; yield return Resources.UnloadUnusedAssets(); System.GC.Collect();
            Mode = mode; if (mode == PlayMode.Story) { State.environment = id; State.Save(); }   // only the story remembers where she was
            var op = SceneManager.LoadSceneAsync(SceneNames[(int)id], LoadSceneMode.Single); op.allowSceneActivation = false;
            while (op.progress < .9f) yield return null;
            op.allowSceneActivation = true; while (!op.isDone) yield return null;
            GraphicsOptions.I.Apply();
            for (int i = 0; i < 12; i++) yield return null;                        // exposure, fog history and the acoustic scene settle behind black
            Busy = false; Sound.I.FadeWorld(1, 2.2f); if (Environment) Environment.Enter(mode, entry);
            yield return UI.Fade(0, 1.6f);
        }

        /// Replays the current environment from a fresh load, so every encounter starts from its authored state.
        public void Restart() { if (Environment) Go(Environment.id, Mode == PlayMode.Menu ? PlayMode.Showcase : Mode); }
        /// Back to the Hall of Memories, in front of the door this experiment belongs to.
        public void ReturnToHall() { string door = Environment ? Environment.door : null; Go(EnvironmentId.Hall, Mode == PlayMode.Story ? PlayMode.Story : PlayMode.Showcase, string.IsNullOrEmpty(door) ? null : "from " + door); }

        static bool QuietFirst() { if (!Application.isEditor) { AudioListener.volume = 0; Sound.Drain(); } return true; }
#if UNITY_EDITOR
        static void Leaving(UnityEditor.PlayModeStateChange s) { if (s == UnityEditor.PlayModeStateChange.ExitingPlayMode) Sound.Drain(); }
#endif

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
