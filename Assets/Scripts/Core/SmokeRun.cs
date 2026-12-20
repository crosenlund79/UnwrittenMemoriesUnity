#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnwrittenMemories
{
    /// "Unwritten Memories.exe" -um-smoke <folder>: the build plays a short check of itself, leaves pictures and frame rates in the folder, puts the save back and quits.
    /// Also says so in words when Windows gives the game a graphics device it has no shaders for, instead of staying black.
    static class SmokeRun
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int MessageBoxW(System.IntPtr h, string text, string title, uint type);
        static StreamWriter log; static string dir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Direct3D12) { Debug.LogWarning("[UM] no DirectX 12 device: " + SystemInfo.graphicsDeviceName); MessageBoxW(System.IntPtr.Zero, "Unwritten Memories needs a DirectX 12 graphics card with at least 4 GB of video memory.\n\nFound: " + SystemInfo.graphicsDeviceName, "Unwritten Memories", 0x10); Application.Quit(1); return; }
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-um-smoke"); if (i < 0 || i + 1 >= a.Length) return; dir = a[i + 1]; Directory.CreateDirectory(dir); Game.I.StartCoroutine(Run());
        }
        static void L(string s) { log.WriteLine($"{Time.realtimeSinceStartup,6:0.0}  {s}"); log.Flush(); }
        static IEnumerator Shot(string name, float settle = 2.5f)
        {
            yield return new WaitForSecondsRealtime(settle); int n = 0; float t = 0, worst = 0; while (t < 3) { yield return null; n++; t += Time.unscaledDeltaTime; worst = Mathf.Max(worst, Time.unscaledDeltaTime); }
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png")); yield return null; yield return null; var p = PlayerController.I; L($"{name}: {n / t:0.0} fps, worst {worst * 1000:0} ms, claire {(p && House.I ? House.I.Claire : "-")}, doing {(Game.I.Property ? Game.I.Property.evening.Doing : "-")}");
        }
        static IEnumerator Stand(string node, string look, string name, float up = 1.3f)
        {
            var p = PlayerController.I; p.Place(House.I.At(node) + Vector3.up * .05f, 0); var d = House.I.At(look) + Vector3.up * up - p.transform.position - Vector3.up * 1.6f; p.Look(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg); yield return Shot(name);
        }
        static IEnumerator Run()
        {
            string save = GameState.FilePath, kept = File.Exists(save) ? File.ReadAllText(save) : null; Application.runInBackground = true; log = new StreamWriter(Path.Combine(dir, "smoke.txt")); int errors = 0; Application.logMessageReceived += (m, s, t) => { if (t is LogType.Error or LogType.Exception or LogType.Assert && errors++ < 20) L($"!! {m} {(s ?? "").Split('\n')[0]}"); };
            L($"{Application.version} on {SystemInfo.graphicsDeviceName}, {Screen.width}x{Screen.height}, preset {GraphicsOptions.Presets[GraphicsOptions.I.Data.preset]}"); while (!Game.I.Property || Game.I.Busy) yield return null; yield return Shot("1_menu", 5); Game.I.NewGame(); while (Game.I.Mode != PlayMode.Story || PlayerController.I == null || PlayerController.I.Locked) yield return null; yield return Shot("2_waking", .5f);
            var e = Game.I.Property.evening; e.Jump(1); yield return null; yield return Stand("living_in", "table_d", "3_living"); yield return Stand("k_in", "stove", "4_kitchen"); e.Jump(3); yield return null; yield return Stand("emily_in", "emily_desk", "5_emily", .9f); yield return Stand("hall_l", "stair1", "6_stairs"); e.Jump(6); yield return null; yield return Stand("shed_in", "bench", "7_shed", .9f); e.Jump(Evening.Free); yield return null; yield return Stand("yard", "porch", "8_yard", 1.8f); yield return Stand("chop", "corner", "9_woods");
            var glass = Object.FindFirstObjectByType<WrongMirror>(); if (glass) { var p = PlayerController.I; p.Place(House.I.At("bath") + Vector3.up * .05f, 0); yield return null; var d = glass.transform.position - p.cam.transform.position; p.Look(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg); yield return Shot("11_mirror"); }
            // the forest: the house is brought round in front of her, then the fifth refusal, then the way back
            var f = e.forest; { var p = PlayerController.I; Vector3 q = f.home.position + new Vector3(8, 0, 52); q.y = f.ground.SampleHeight(q) + f.ground.transform.position.y + .1f; p.Place(q, 10); yield return new WaitForSecondsRealtime(3); Vector3 was = p.transform.position; float yaw = p.Yaw; bool ok = f.Force(1); float end = Time.realtimeSinceStartup + 40; while (f.Busy && Time.realtimeSinceStartup < end) yield return null; var h = f.home.position + Vector3.up * 1.5f - p.cam.transform.position; L($"forest: {(ok ? "moved" : "refused")}, house {f.distance:0} m away and {Vector3.Angle(new Vector3(h.x, 0, h.z), p.transform.forward):0} degrees off her heading, she moved {(p.transform.position - was).magnitude:0.00} m and turned {Mathf.Abs(Mathf.DeltaAngle(yaw, p.Yaw)):0.0}, fog {f.thick.weight:0.00}"); yield return Shot("12_forest", 4); Vector3 near = f.home.position + (p.transform.position - f.home.position).normalized * 36; near.y = f.ground.SampleHeight(near) + f.ground.transform.position.y + .1f; p.Place(near, p.Yaw); yield return Shot("13_forest_house", 6); f.Force(f.takes); yield return Shot("14_shadows", 4); end = Time.realtimeSinceStartup + 60; while (Game.I.UI.Screen != "taken" && Time.realtimeSinceStartup < end) yield return null; yield return Shot("15_taken", 1); L("after the snow: screen '" + Game.I.UI.Screen + "'"); Game.I.Retry(); yield return null; while (Game.I.Busy) yield return null; yield return Shot("16_retry"); L($"retry: stage {Game.I.State.stage}, refusals {Game.I.State.refusals}, offset {House.I.Offset}"); e = Game.I.Property.evening; }
            float at = HouseTime.I.Minutes; Game.I.Remember(); Game.I.Continue(); yield return null; while (Game.I.Busy) yield return null; yield return Shot("17_continued"); L($"continue: stage {Game.I.State.stage}, clock {at:0} then {HouseTime.I.Minutes:0}"); L($"errors {errors}"); log.Close();
            Game.I.Mode = PlayMode.Menu; if (kept != null) File.WriteAllText(save, kept); else if (File.Exists(save)) File.Delete(save); Application.Quit();
        }
    }
}
#endif
