using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnwrittenMemories
{
    /// Chapter one, laid over the scenes that already exist: which Hall doors are written, what waits outside them, how the cabin changes,
    /// and the page that types itself. Runs only in story mode; the showcase keeps every room exactly as U000 and U001 left it.
    public class StoryDirector : MonoBehaviour
    {
        EnvironmentRoot env;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; }
        static void Loaded(Scene s, LoadSceneMode m)
        {
            if (!Game.I || !Story.Active) return; var e = Object.FindAnyObjectByType<EnvironmentRoot>(); if (!e) return;
            var d = new GameObject("Story").AddComponent<StoryDirector>(); d.env = e; d.Arrange();
        }

        static Transform Near(string name, Vector3 at, float within = .45f) => Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude).Where(t => t.name == name && (t.position - at).sqrMagnitude < within * within).OrderBy(t => (t.position - at).sqrMagnitude).FirstOrDefault();
        static Door DoorNamed(string name, Transform under = null) => Object.FindObjectsByType<Door>(FindObjectsInactive.Exclude).FirstOrDefault(d => d.name == name && (!under || d.transform.IsChildOf(under)));
        /// Turns a thing already in the scene into the fragment, or lays a fresh page there.
        static Fragment Make(string id, Vector3 at, float yaw, string claim = null, bool take = true, bool notes = false)
        {
            var t = claim == null ? null : Near(claim, at); if (Story.Has(id) && take) { if (t) t.gameObject.SetActive(false); return null; }
            if (!t) { var k = StoryKit.I; var g = k && k.page ? Instantiate(k.page) : GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = "story page " + id; g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); if (k) foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = notes ? k.notes : k.typed; t = g.transform; }
            var f = t.gameObject.AddComponent<Fragment>(); f.id = id; f.take = take; f.prompt = Chapter.Of(id).kind == PaperKind.Photo ? "Look" : "Read";
            var b = t.gameObject.AddComponent<BoxCollider>(); b.isTrigger = true; var bounds = Stage(t); b.center = t.InverseTransformPoint(bounds.center); b.size = Vector3.Max(Abs(t.InverseTransformVector(bounds.size)), new Vector3(.3f, .12f, .3f)); return f;
        }
        static Vector3 Abs(Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        static Bounds Stage(Transform t) { var r = t.GetComponentsInChildren<Renderer>(); if (r.Length == 0) return new Bounds(t.position, Vector3.one * .3f); var b = r[0].bounds; foreach (var x in r) b.Encapsulate(x.bounds); return b; }
        static float Floor(Vector3 above) => Physics.Raycast(above, Vector3.down, out var h, 4, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point.y : above.y - 1;

        void Arrange()
        {
            switch (env.id)
            {
                case EnvironmentId.Hall: Hall(); break;
                case EnvironmentId.Woodland: if (Game.I.State.introSeen) Cabin(); break;
                default:
                    string door = env.id == EnvironmentId.HospitalRoom ? "4711" : env.door; Story.Visited(door);
                    if (env.id == EnvironmentId.BurnWard && Story.Stage >= 4) StartCoroutine(Later(4, () => { if (Story.Once("line_5224")) Sound.I.Speak("vo_u2_said_i_would", "It said I would come here."); }));
                    break;
            }
        }
        IEnumerator Later(float s, System.Action a) { while (!PlayerController.I || PlayerController.I.Locked) yield return null; yield return new WaitForSeconds(s); a(); }

        // ------------------------------------------------------------------ the Hall: the author's index of her
        void Hall()
        {
            int stage = Story.Stage; if (!Story.Once("hall_seen")) env.thoughts = System.Array.Empty<EnvironmentRoot.Objective>();
            foreach (var d in Object.FindObjectsByType<Door>(FindObjectsInactive.Exclude).Where(d => d.name.StartsWith("Door ")))
            {
                string n = d.name.Substring(5); var to = Chapter.Door(n, stage);
                if (to.HasValue) { d.travels = true; d.locked = false; d.destination = to.Value; }
                else { d.locked = true; d.lockedSubtitle = ""; d.onTried.AddListener(() => { if (Story.Once("line_not_yet")) Sound.I.Speak("vo_u2_not_yet", "Not locked. There's just... nothing behind it yet."); }); }
            }
            // her own bathroom door, at the end of the corridor, goes home
            var back = DoorNamed("Bathroom door", GameObject.Find("doorway back")?.transform); if (back) { back.locked = false; back.travels = true; back.destination = EnvironmentId.Woodland; back.entry = "bathroom"; }
            // revised: the number on the door of the Sunday she has already been to has been rubbed out
            if (stage >= 2 && StoryKit.I) { var sign = GameObject.Find("doorway 4712")?.transform.Find("sign_4712"); if (sign) sign.GetComponent<Renderer>().sharedMaterial = StoryKit.I.signBlank; }
            Make("mirror", new Vector3(-1.12f, .475f, 2.3f), 62, "page");
            Make("notes", new Vector3(-2.3f, .75f, 19.25f), 24, "clipboard", true, true);
            // the page that waits outside a door she has been through
            foreach (var e in env.entries.Where(e => e && e.name.StartsWith("from ")))
            {
                string n = e.name.Substring(5), id = Chapter.PageAfter(n); if (id == null || !Story.Did("visited_" + n) || Story.Has(id)) continue;
                var at = e.position + e.forward * .75f; at.y = Floor(at + Vector3.up) + .003f; Make(id, at, e.eulerAngles.y + 20);
            }
            StartCoroutine(Later(3.5f, () =>
            {
                if (Story.Stage == 2 && Story.Once("line_rooms_change")) Sound.I.Speak("vo_u2_rooms_change", "The rooms keep... changing.");
                else if (Story.Stage == 3 && Story.Once("line_go_home")) Sound.I.Speak("vo_u2_go_home", "I need to go home. Something's waiting at the desk.");
            }));
        }

        // ------------------------------------------------------------------ the cabin: home, for as long as it lasts
        void Cabin()
        {
            var c = GameObject.Find("Cabin")?.transform; if (!c) return; int stage = Story.Stage; Vector3 At(float x, float y, float z) => c.TransformPoint(new Vector3(x, y, z));
            var entry = new GameObject("bathroom").transform; entry.SetParent(env.transform, true); entry.position = At(5.45f, .02f, 4.95f); entry.rotation = Quaternion.LookRotation(-c.right); env.entries = env.entries.Append(entry).ToArray();
            env.thoughts = System.Array.Empty<EnvironmentRoot.Objective>(); env.menuShot?.gameObject.SetActive(false);
            var bath = Object.FindObjectsByType<Door>(FindObjectsInactive.Exclude).FirstOrDefault(d => d.name == "Bathroom door" && d.transform.IsChildOf(c)); if (bath) { bath.travels = true; bath.destination = EnvironmentId.Hall; bath.entry = "bathroom"; bath.prompt = "Enter"; }
            // the desk: what she has found so far, and the typewriter
            float top = Floor(At(3.86f, 1.6f, .62f)); var pile = new GameObject("manuscript (story)"); pile.transform.position = new Vector3(At(3.86f, 0, .62f).x, top + .05f, At(3.86f, 0, .62f).z); var pb = pile.AddComponent<BoxCollider>(); pb.isTrigger = true; pb.size = new Vector3(.36f, .14f, .42f); pile.AddComponent<ManuscriptDesk>().prompt = "Read the manuscript";
            var tw = new GameObject("typewriter (story)").AddComponent<TypewriterScene>(); tw.transform.position = new Vector3(At(4.33f, 0, .66f).x, top + .12f, At(4.33f, 0, .66f).z); var tb = tw.gameObject.AddComponent<BoxCollider>(); tb.isTrigger = true; tb.size = new Vector3(.5f, .3f, .4f);
            Make("device", new Vector3(At(6.95f, 0, 3.6f).x, Floor(At(6.95f, 1.2f, 3.6f)) + .004f, At(6.95f, 0, 3.6f).z), 110, null, true, true);
            if (stage >= 2)
            {
                var frame = Near("hanging_picture_frame_02", At(.16f, 1.78f, 3.95f), .6f); var photo = StoryKit.I ? StoryKit.I.Photo("photo_couple") : null;
                if (frame) { if (photo) foreach (var r in frame.GetComponentsInChildren<Renderer>()) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (m[i] && m[i].name.Contains("artwork")) m[i] = photo; r.sharedMaterials = m; } Make("photo_couple", frame.position, 0, frame.name, false); }
                var bed = DoorNamed("Bedroom door", c); if (bed) { if (bed.open) bed.SetOpen(false, .01f); bed.locked = true; bed.lockedVoice = "vo_u2_never_locked"; bed.lockedSubtitle = "It's never locked."; }
                var radio = Near("radio", At(2.12f, .905f, 6.6f), .6f); Sound.I.Loop("radio_waltz", radio ? radio.position : At(2.12f, 1, 6.6f), 4);
            }
            if (stage >= 3) { var front = DoorNamed("Front door", c); if (front) { if (front.open) front.SetOpen(false, .01f); front.locked = true; front.lockedVoice = "vo_u2_outside"; front.lockedSubtitle = "There's nothing out there any more."; } }
            StartCoroutine(Later(2.2f, () => { if (Story.Once("line_home")) Sound.I.Speak("vo_u2_home", "Home. ...At least this is still home."); }));
        }
    }

    /// The page in the typewriter. At stage three it starts typing by itself when she comes near, and it is about her.
    public class TypewriterScene : Interactable
    {
        bool started, read; float next;
        public override bool Available => enabled && started && !read;
        void Awake() => prompt = "Read";
        void Update()
        {
            if (read || !PlayerController.I || Story.Stage != 3 || Story.Did("typewriter")) return;
            float d = Vector3.Distance(PlayerController.I.transform.position, transform.position);
            if (!started && d < 3.2f) started = true;
            if (started && Time.time > next) { next = Time.time + Random.Range(3.4f, 5.5f); Sound.I.Play("typewriter_keys", transform.position, .9f); if (Random.value < .5f) Sound.I.Play("typewriter_bell", transform.position, .7f, 2.6f); }
        }
        public override void Use() { read = true; Game.I.UI.ShowTyping(new[] { Chapter.Typed1, Chapter.Typed2 }, transform.position, () => StartCoroutine(End())); }
        IEnumerator End()
        {
            Story.Once("typewriter"); var f = Chapter.Of("typed"); Story.Collect(f, false); PlayerController.I.Locked = true;
            yield return new WaitForSeconds(Sound.I.Speak("vo_u2_typewriter", "That's me. ...I'm the one being written.") + 1.2f);
            yield return new WaitForSeconds(Sound.I.Speak("vo_u2_read_ahead", "Then I'll read ahead.") + .6f);
            Sound.I.Play("end_chord", transform.position); yield return Game.I.UI.ChapterCard("End of " + Chapter.Title, Chapter.Subtitle);
            Story.Finish(); PlayerController.I.Locked = false; Game.I.UI.ShowGame(); Game.I.UI.Note("Door 5224 is open");
        }
    }
}
