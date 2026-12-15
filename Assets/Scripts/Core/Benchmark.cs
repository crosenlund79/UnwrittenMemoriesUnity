using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

namespace UnwrittenMemories
{
    /// "Unwritten Memories.exe" -um-bench <folder>: visits every environment at every preset, writes bench.csv and a picture of each, then quits. Leaves the player's settings alone.
    public class Benchmark : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-um-bench"); if (i < 0 || i + 1 >= a.Length) return;
            var b = Game.I.gameObject.AddComponent<Benchmark>(); b.folder = a[i + 1]; GraphicsOptions.Volatile = true;
        }
        string folder;

        IEnumerator Start()
        {
            Directory.CreateDirectory(folder); var log = new StringBuilder("environment,preset,view,width,height,fps,worst ms,cpu ms,gpu ms\n"); var o = GraphicsOptions.I; o.Data.vsync = false; o.Data.fpsCap = 0; var perf = GetComponent<PerformanceOverlay>();
            yield return new WaitForSeconds(3); while (Game.I.Busy) yield return null; yield return new WaitForSeconds(8);
            yield return Measure("Menu"); yield return Shot("menu");
            foreach (var id in new[] { EnvironmentId.Woodland, EnvironmentId.Hall, EnvironmentId.HospitalRoom })
            {
                Game.I.Go(id, PlayMode.Showcase); yield return null; while (Game.I.Busy) yield return null; yield return new WaitForSeconds(5);
                (Vector3 at, Vector3 look)[] views = id == EnvironmentId.Woodland ? new[] { (new Vector3(-3, 1.3f, -12), new Vector3(4, 3, 4)), (new Vector3(-14, 2, 10), new Vector3(-20, 3, 30)), (PlayerController.I.transform.position, PlayerController.I.transform.position + PlayerController.I.transform.forward * 4 + Vector3.up * 1.4f) }
                    : id == EnvironmentId.Hall ? new[] { (new Vector3(0, .02f, 1.2f), new Vector3(0, 1.5f, 12)), (new Vector3(4.8f, .02f, 22), new Vector3(22, 1.3f, 22)) } : new[] { (new Vector3(1.55f, .02f, .75f), new Vector3(-.2f, 1.2f, 5)) };
                for (int v = 0; v < views.Length; v++)
                {
                    var pc = PlayerController.I; var cc = pc.GetComponent<CharacterController>(); pc.Locked = true; cc.enabled = false; pc.transform.position = views[v].at; cc.enabled = true; var d = views[v].look - (views[v].at + Vector3.up * 1.62f); pc.Look(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg); yield return new WaitForSeconds(3);
                    yield return Measure(id.ToString(), v); yield return Shot($"{id}_{v}");
                }
            }
            File.WriteAllText(Path.Combine(folder, "bench.csv"), log.ToString()); Game.I.Quit();

            IEnumerator Measure(string env, int view = 0)
            {
                for (int q = 0; q < 4; q++) { o.SetPreset(q); yield return new WaitForSeconds(4); perf.ResetStats(); yield return new WaitForSeconds(5); /* a preset change rebuilds pipeline states: let it settle */ var s = o.Data; log.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5:0},{6:0.0},{7:0.0},{8:0.0}", env, GraphicsOptions.Presets[q], view, Screen.width, Screen.height, perf.Fps, perf.Worst, perf.Cpu, perf.Gpu)); }
            }
            IEnumerator Shot(string n) { Game.I.UI.Hidden(true); yield return new WaitForSeconds(.5f); ScreenCapture.CaptureScreenshot(Path.Combine(folder, n + ".png")); yield return new WaitForSeconds(.5f); Game.I.UI.Hidden(false); }
        }
    }
}
