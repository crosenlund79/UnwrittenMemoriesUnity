using UnityEngine;
using UnityEngine.Events;

namespace UnwrittenMemories
{
    /// One per environment scene: where the player stands, and what starts in menu, story or showcase mode.
    public class EnvironmentRoot : MonoBehaviour
    {
        public EnvironmentId id;
        public string displayName; [Tooltip("Hall door number this environment is entered by, for Return to the Hall.")] public string door;
        public PlayerController player;
        public Transform spawn; [Tooltip("Named arrivals, e.g. the door one came back through.")] public Transform[] entries = System.Array.Empty<Transform>();
        public MenuShot menuShot;
        public IntroDirector intro;
        public Objective[] thoughts;
        [System.Serializable] public class Objective { public string cue; [TextArea] public string subtitle; public float delay = 3; }
        public UnityEvent onPlay;

        void Awake() { if (Game.I) Game.I.Environment = this; }
        void OnDestroy() { if (Game.I && Game.I.Environment == this) Game.I.Environment = null; }
        void Start() { if (Game.I && !Game.I.Busy && Time.frameCount < 10) Enter(Application.isEditor ? PlayMode.Showcase : PlayMode.Menu, null); } // pressing Play on the scene itself

        public void Enter(PlayMode mode, string entry)
        {
            if (menuShot) menuShot.gameObject.SetActive(mode == PlayMode.Menu);
            if (mode == PlayMode.Menu) { player.gameObject.SetActive(false); menuShot.Begin(); Game.I.UI.ShowMenu(); return; }
            if (mode == PlayMode.Story && intro && !Game.I.State.introSeen) { player.gameObject.SetActive(false); intro.Begin(); return; }
            foreach (var e in entries) if (e && e.name == entry) spawn = e;
            Play();
            if (mode == PlayMode.Showcase) Game.I.UI.Title(displayName);
        }

        public void Play()
        {
            player.gameObject.SetActive(true); player.Place(spawn); player.Locked = false; Game.I.UI.ShowGame(); onPlay?.Invoke(); ShadowHaunt.Inhabit(this);
            if (Game.I.Mode == PlayMode.Story) foreach (var t in thoughts) StartCoroutine(Say(t));
        }
        System.Collections.IEnumerator Say(Objective t) { yield return new WaitForSeconds(t.delay); Sound.I.Speak(t.cue, t.subtitle); }
    }
}
