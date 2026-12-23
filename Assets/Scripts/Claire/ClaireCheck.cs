using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace UnwrittenMemories
{
    /// "... .exe" -claire-check <folder>: the prototype walks, runs, turns, crouches, sits and makes every face by itself, through the same keys a player presses,
    /// measures what can be measured, leaves pictures of both views, and quits. In the Editor: ClaireCheck.Begin(folder) in Play Mode.
    public class ClaireCheck : MonoBehaviour
    {
        string dir; StreamWriter log; int errors, failed; public static bool Running { get; private set; } public static string Only = "";
        Claire C => ClaireStage.I.claire; ClaireView V => ClaireStage.I.view; PlayerController P => PlayerController.I; ClaireMotion M => C.Motion;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Auto() { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-claire-check"); if (i >= 0 && i + 1 < a.Length) { int o = Array.IndexOf(a, "-claire-only"); Only = o >= 0 && o + 1 < a.Length ? a[o + 1] : ""; Begin(a[i + 1]); } }
        public static void Begin(string folder) { if (!ClaireStage.I) return; var c = new GameObject("Claire check").AddComponent<ClaireCheck>(); c.dir = folder; Running = true; }
        static bool Part(string p) => Only == "" || Only.Contains(p);

        void L(string s) { log.WriteLine($"{Time.realtimeSinceStartup,6:0.0}  {s}"); log.Flush(); }
        void Expect(bool ok, string what) { if (!ok) failed++; L((ok ? "ok    " : "FAIL  ") + what); }
        static void Keys(params Key[] k) => InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(k));
        static WaitForSeconds W(float s) => new(s);
        IEnumerator Shot(string name) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png")); yield return null; yield return null; }
        IEnumerator Press(Key k) { Keys(k); yield return null; yield return null; Keys(); yield return null; }
        IEnumerator Look(string portrait, string name, float settle = 1) { if (ClairePanel.Portrait(portrait, out var p)) V.Fixed = p; yield return W(settle); yield return Shot(name); }

        IEnumerator Start()
        {
            Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; if (Keyboard.current == null) InputSystem.AddDevice<Keyboard>(); Directory.CreateDirectory(dir); log = new StreamWriter(Path.Combine(dir, "check.txt"));
            string kept = Evening_(); GraphicsOptions.Volatile = true; int preset = GraphicsOptions.I.Data.preset; Application.logMessageReceived += Heard; while (!P || P.Locked || Game.I.Busy) yield return null;
#if UNITY_EDITOR
            PlayerController.Automated = true;
#endif
            Game.I.UI.Hidden(true); yield return W(3); L($"{Application.version} on {SystemInfo.graphicsDeviceName}, {Screen.width}x{Screen.height}, preset {GraphicsOptions.Presets[GraphicsOptions.I.Data.preset]}, cursor {Cursor.lockState}");
            GraphicsOptions.I.SetPreset(0); yield return W(1); if (Part("views")) yield return Views(); if (Part("move")) yield return Moving(); if (Part("sit")) yield return Sitting(); GraphicsOptions.I.SetPreset(Mathf.Min(preset, 3)); yield return W(1); if (Part("face")) yield return Faces(); if (Part("light")) yield return Lights();
            Game.I.Remember(); Expect(Evening_() == kept, "the kept evening is untouched" + (kept == null ? " (there is none)" : "")); Application.logMessageReceived -= Heard; Expect(errors == 0, $"{errors} errors in the log"); L(failed == 0 ? "RESULT passed" : $"RESULT {failed} failed"); log.Close(); Running = false; Game.I.UI.Hidden(false);
#if !UNITY_EDITOR
            Application.Quit(failed == 0 ? 0 : 1);
#endif
        }
        static string Evening_() => File.Exists(GameState.FilePath) ? File.ReadAllText(GameState.FilePath) : null;
        void Heard(string m, string s, LogType t) { if (t is LogType.Error or LogType.Exception or LogType.Assert && errors++ < 20) L($"!! {m} {(s ?? "").Split('\n')[0]}"); }

        IEnumerator Views()
        {
            V.kind = ClaireView.Kind.First; ClairePanel.Put("liv_a", "table_d"); yield return W(1.5f); yield return Shot("01_first_ahead"); P.Look(P.Yaw, 62); yield return W(1.2f); yield return Shot("02_first_down"); P.Look(P.Yaw, 0); yield return W(.6f);
            float eye = P.cam.transform.position.y - P.transform.position.y; Expect(Mathf.Abs(eye - C.eyeHeight) < .06f, $"first person at eye height ({eye:0.00} m, hers {C.eyeHeight:0.00} m)"); Expect(C.Visible == Claire.Seen.WithoutHead, "own head hidden from the camera, shadow kept");
            // V in the middle of a step: nothing but the camera may change
            Keys(Key.W); yield return W(.7f); Vector3 at = P.transform.position; float yaw = P.Yaw, phase = M.Player.CurrentNormalized; var clip = M.Player.Current; string doing = M.Doing; float since = Time.time; Keys(Key.W, Key.V); float stride = 0; for (int i = 0; i < 3; i++) { stride += Time.deltaTime * M.Player.CurrentSpeed / clip.length; yield return null; } since = Time.time - since; Keys(Key.W); float moved = (P.transform.position - at).magnitude, step = Mathf.Repeat(M.Player.CurrentNormalized - phase, 1);
            Expect(V.kind == ClaireView.Kind.Third, "V switches to third person"); Expect(moved < P.walk * (since + .1f) && Mathf.Abs(Mathf.DeltaAngle(yaw, P.Yaw)) < .01f && clip == M.Player.Current && Mathf.Abs(step - stride) < .12f, $"state kept through the switch: walked on {moved * 100:0} cm in {since * 1000:0} ms, heading the same, {doing} at {phase:0.00} then +{step:0.00} of the stride ({stride:0.00} expected)");
            Keys(); yield return W(1.6f); Expect(C.Visible == Claire.Seen.All, "whole body visible in third person"); yield return Shot("03_third_living"); yield return Press(Key.V); yield return W(.3f); Expect(V.kind == ClaireView.Kind.First, "V switches back"); yield return Press(Key.V);
            // walls behind her
            int inside = 0, n = 0; foreach (var (_, node, look) in ClairePanel.Places) { ClairePanel.Put(node, look); yield return W(.8f); for (int i = 0; i < 12; i++) { P.Look(P.Yaw + 30, 10); yield return W(.09f); n++; if (Physics.CheckSphere(P.cam.transform.position, .06f, ~(1 << 2), QueryTriggerInteraction.Ignore)) inside++; } } Expect(inside <= n / 50, $"camera clear of walls and furniture in {n - inside} of {n} directions, nine places");
        }
        IEnumerator Moving()
        {
            V.kind = ClaireView.Kind.Third; ClairePanel.Put("yard", "corner"); yield return W(1.2f); yield return Look("Whole body", "10_stand", 1.5f);
            foreach (var (name, v, low) in new[] { ("walk", 1.6f, false), ("run", 2.7f, false), ("crouch", 0f, true), ("crouch_walk", .85f, true) }) { M.TreadmillLow = low; M.Treadmill = v; yield return Look("Side", "11_" + name + "_a", 1.2f); yield return W(.21f); yield return Shot("11_" + name + "_b"); if (low) yield return Look("Whole body", "11_" + name + "_c", .4f); }
            M.Treadmill = -1; V.Fixed = null; ClairePanel.Put("living_in", "table_d"); yield return W(1);
            foreach (var (name, keys, s) in new[] { ("walking", new[] { Key.W }, 1.6f), ("running", new[] { Key.W, Key.LeftShift }, 1.6f), ("backwards", new[] { Key.S }, 1.4f), ("sideways", new[] { Key.D }, 1.2f), ("crouched", new[] { Key.W, Key.LeftCtrl }, 2.4f) })
            {
                P.Place(House.I.At("hall") + Vector3.up * .08f, 0); Vector3 best = Vector3.forward; float far = 0; for (int i = 0; i < 24; i++) { var d = Quaternion.Euler(0, i * 15, 0) * Vector3.forward; float r = Physics.SphereCast(P.transform.position + Vector3.up * .8f, .25f, d, out var h, 9, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.distance : 9; if (r > far) { far = r; best = d; } }
                float yaw = Mathf.Atan2(best.x, best.z) * Mathf.Rad2Deg + (name == "backwards" ? 180 : name == "sideways" ? -90 : 0); P.Look(yaw, 6); yield return W(1.4f); M.Rig.ResetSlip(); Keys(keys); float t = 0, top = 0, pose = 0; string doing = ""; while (t < s) { yield return null; t += Time.deltaTime; if (M.Speed > top) { top = M.Speed; doing = M.Doing; } pose = Mathf.Max(pose, Vector3.Distance(new(C.transform.position.x, 0, C.transform.position.z), new(P.transform.position.x, 0, P.transform.position.z))); if (t > s * .55f && t - Time.deltaTime <= s * .55f) StartCoroutine(Shot("12_" + name)); }
                Keys(); float slip = M.Rig.SlipSeconds > 0 ? M.Rig.SlipSolved / M.Rig.SlipSeconds * 100 : 0, raw = M.Rig.SlipSeconds > 0 ? M.Rig.SlipRaw / M.Rig.SlipSeconds * 100 : 0; Expect(top > .5f && pose < .35f, $"{name}: {doing}, up to {top:0.0} m/s, planted feet slide {slip:0.0} cm/s (clip alone {raw:0.0}), body within {pose * 100:0} cm of the player"); yield return W(.9f);
            }
            float was = C.transform.eulerAngles.y; P.Look(P.Yaw + 120, 0); yield return W(.35f); yield return Shot("13_turning"); yield return W(1.6f); Expect(Mathf.Abs(Mathf.DeltaAngle(C.transform.eulerAngles.y, P.Yaw)) < 55, $"turned on the spot by {Mathf.Abs(Mathf.DeltaAngle(was, C.transform.eulerAngles.y)):0} of 120 degrees; head and eyes cover the rest");
        }
        IEnumerator Sitting()
        {
            V.kind = ClaireView.Kind.Third; Expect(M.seats.Count > 0, $"{M.seats.Count} seats known"); int k = 0;
            foreach (var s in M.seats)
            {
                if (!s.on || k >= 3) continue; Vector3 at = s.At + s.Way * .95f; at.y = House.I.At("living_in").y + .08f; if (Mathf.Abs(s.At.y - at.y) > 1.2f || s.name == "") continue; k++; P.Place(at, Mathf.Atan2(-s.Way.x, -s.Way.z) * Mathf.Rad2Deg); yield return W(1); string no = M.SitOrStand(); if (no != null) { Expect(false, s.name + ": " + no); continue; } float t = 0; while (!M.Seated && t < 9) { t += Time.deltaTime; yield return null; } yield return W(.8f);
                float gap = M.Rig.Hips.position.y - s.At.y; Expect(M.Seated && gap is > .03f and < .22f, $"{s.name}: seated after {t:0.0} s, hip joints {gap * 100:0} cm above the seat"); V.Fixed = new() { around = 40, up = 10, away = 2.1f, height = .7f, fov = 46 }; yield return W(.5f); yield return Shot($"20_sit_{k}"); V.Fixed = null; if (k == 1) { V.kind = ClaireView.Kind.First; P.Look(P.Yaw, 45); yield return W(.6f); yield return Shot("21_sit_first"); V.kind = ClaireView.Kind.Third; }
                M.SitOrStand(); t = 0; while (M.Sitting && t < 6) { t += Time.deltaTime; yield return null; } yield return W(.5f); Expect(!M.Sitting && !P.Frozen, $"{s.name}: standing again after {t:0.0} s");
            }
        }
        /// The spot in the living room with the most room around it.
        static Vector3 Open()
        {
            Vector3 best = House.I.At("liv_a"); float most = 0; Bounds b = default; foreach (var r in House.I.rooms) if (r.name == "living") b = r.boxes[0]; float y = best.y + .08f; for (float x = b.min.x + .6f; x < b.max.x - .5f; x += .3f) for (float z = b.min.z + .6f; z < b.max.z - .5f; z += .3f) { var p = new Vector3(x, y, z); if (Physics.CheckCapsule(p + Vector3.up * .3f, p + Vector3.up * 1.5f, .28f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue; float near = 1.4f; foreach (float h in new[] { .8f, 1.5f }) for (int i = 0; i < 16; i++) if (Physics.Raycast(p + Vector3.up * h, Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward, out var hit, 1.4f, ~(1 << 2), QueryTriggerInteraction.Ignore)) near = Mathf.Min(near, hit.distance); if (near > most) { most = near; best = p; } } return best;
        }
        IEnumerator Faces()
        {
            V.kind = ClaireView.Kind.Third; P.Place(Open(), 0); C.Face.blinking = false; yield return W(1); yield return Look("Face", "30_neutral_front", 1.5f); yield return Look("Face, three quarters", "30_neutral_quarter"); yield return Look("Profile", "30_neutral_profile"); yield return Look("Eyes", "30_eyes"); yield return Look("Hair, from behind", "30_hair_behind"); yield return Look("Head to waist", "30_waist"); yield return Look("Feet", "30_feet"); float apart = Vector3.ProjectOnPlane(M.Rig.FootPosition(true) - M.Rig.FootPosition(false), Vector3.up).magnitude; Expect(apart < .3f, $"standing with her ankles {apart * 100:0} cm apart"); yield return Look("Hands and hips", "30_hands");
            foreach (Mood m in Enum.GetValues(typeof(Mood))) { C.Face.Feel(m, 1, .2f); yield return Look("Face", $"31_{(int)m:00}_{m}", 1.1f); } C.Face.Feel(Mood.Fear, .4f, .2f); yield return Look("Face", "32_fear_40_percent"); C.Face.Feel(Mood.Neutral, 1, .45f); yield return W(1);
            C.Face.blinking = true; int blinks = C.Face.Blinks; float t = 0, was = 0; while (t < 12) { yield return null; t += Time.deltaTime; } blinks = C.Face.Blinks - blinks; Expect(blinks is >= 1 and <= 8, $"{blinks} blinks in 12 s"); C.Face.blinking = false;
            foreach (var v in new[] { Viseme.AA, Viseme.EE, Viseme.OW, Viseme.M, Viseme.F }) { C.Lips.Hold(v, 1.2f); yield return Look("Face", "33_mouth_" + v, .6f); } yield return W(1);
            Dialogue.I.Claire("c_cold_1"); float jaw = 0; int moves = 0; was = 0; t = 0; while (t < 3.5f) { yield return null; t += Time.deltaTime; float j = C.Face["JawOpen"]; jaw = Mathf.Max(jaw, j); if (j > .08f && was <= .08f) moves++; was = j; } Expect(jaw > .08f && moves >= 2, $"mouth follows a recorded line: jaw to {jaw * 100:0}%, opened {moves} times in 3.5 s");
            // the eyes lead, the head follows
            V.Fixed = null; ClairePanel.Portrait("Face", out var p); V.Fixed = p; P.Look(P.Yaw + 28, -10); yield return W(1); yield return Shot("34_look_aside"); P.Look(P.Yaw - 28, 25); yield return W(1); yield return Shot("34_look_down"); C.Face.blinking = true; V.Fixed = null;
        }
        IEnumerator Lights()
        {
            V.kind = ClaireView.Kind.Third; foreach (var (name, node, look, lamps) in new[] { ("dark_hall", "hall", "hall_front", false), ("dark_living", "living_in", "table_d", false), ("snow", "yard", "corner", true), ("bath", "bath", "bath", true) }) { ClairePanel.Lamps(lamps); if (!lamps) Game.I.Property.evening.stove.Snap(true); ClairePanel.Put(node, look); yield return W(2.5f); yield return Shot("40_" + name + "_third"); yield return Look("Head to waist", "40_" + name + "_front", 1.5f); V.Fixed = null; V.kind = ClaireView.Kind.First; P.Look(P.Yaw, 40); yield return W(1); yield return Shot("40_" + name + "_first"); V.kind = ClaireView.Kind.Third; }
            ClairePanel.Lamps(true); int n = 0; float t = 0; foreach (var third in new[] { false, true }) { V.kind = third ? ClaireView.Kind.Third : ClaireView.Kind.First; ClairePanel.Put("living_in", "table_d"); yield return W(3); n = 0; t = 0; while (t < 5) { yield return null; n++; t += Time.unscaledDeltaTime; } L($"      living room, {(third ? "third" : "first")} person: {n / t:0.0} frames per second"); }
            foreach (var r in C.GetComponentsInChildren<Renderer>(true)) r.gameObject.SetActive(false); yield return W(1.5f); n = 0; t = 0; while (t < 5) { yield return null; n++; t += Time.unscaledDeltaTime; } L($"      the same without her body: {n / t:0.0} frames per second"); foreach (var r in C.GetComponentsInChildren<Renderer>(true)) r.gameObject.SetActive(true);
        }
    }
}
