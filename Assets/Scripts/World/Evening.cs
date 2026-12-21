using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UnwrittenMemories
{
    /// The twentieth of December, in order. Each stage waits a fair while for Claire and then goes on without her: the family does not know that she is there.
    /// A stage can be resumed from its beginning; Stand() puts the house in the state that stage expects.
    public class Evening : MonoBehaviour
    {
        public const int Free = 8; public static readonly string[] Names = { "waking", "breakfast", "hall", "upstairs", "plate", "clock", "outside", "above", "free" };
        public Presence daniel, emily; public Forest forest; public DigitalClock microwave;
        [Header("Places")] public Transform wake; public Transform resume, microwaveStand;
        [Header("Things")] public Transform plate; public Transform plateTable, plateCounter, mug, mugTable, mugCounter, chairDaniel, chairEmily; public GameObject drawing;
        [Header("Light")] public Lamp hall; public WallSwitch hallSwitch, porchSwitch; public Lamp living, porch, stove;
        public string Doing { get; private set; } = "";
        PlayerController P => PlayerController.I; GameState S => Game.I.State; Dialogue Say => Dialogue.I; Vector3 restD, restE; Vector3 chairD => chairDaniel.parent.TransformPoint(restD); Vector3 chairE => chairEmily.parent.TransformPoint(restE); Vector3 Off => House.I.Offset; float clockRest = -999; bool clockBroken;

        // ---- beginning and resuming
        void Awake() { restD = chairDaniel.localPosition; restE = chairEmily.localPosition; }
        public void Begin() { S.started = true; StopAllCoroutines(); HouseTime.I.Set(S.minutes); daniel.Crossed -= Cold; daniel.Crossed += Cold; StartCoroutine(Run()); }
        IEnumerator Run()
        {
            yield return null; Stand(S.stage);
            bool here = keep; keep = false; if (S.stage > 0 && !here) { if (S.placed) P.Place(S.at + Vector3.up * .05f, S.yaw); else P.Place(resume); P.Locked = false; Game.I.UI.ShowGame(); }
            while (true)
            {
                Doing = Names[Mathf.Min(S.stage, Free)];
                yield return S.stage switch { 0 => Waking(), 1 => Breakfast(), 2 => HallLight(), 3 => Upstairs(), 4 => Plate(), 5 => Clock(), 6 => Outside(), 7 => Above(), _ => Life() };
                S.stage = Mathf.Min(S.stage + 1, Free); if (S.stage == 7 && Journal.I) Journal.I.Note("lost"); Game.I.Remember();
            }
        }
        // ---- the developer's hand
        static readonly float[] Hours = { 8.67f, 8.9f, 9.5f, 10.2f, 11.5f, 12.4f, 14, 16.2f, 18.2f };
        /// What he is doing, in a word or two.
        public string Activity => daniel.Walking ? "walking" : House.I.nodes[daniel.Node].name switch { "sink" => "at the sink", "stove" => "cooking", "table_d" => "at the table", "armchair" => "reading", "fire" => "at the stove", "bench" => "at the workbench", "chop" => "chopping wood", "parents_bed" => "in bed", "microwave" => "setting the clock", "emily_desk2" => "with Emily", "window" => "at the window", _ => "standing" };
        /// The hour alone. What was missed in between stays missed; in the open evening the family takes up what belongs to the new hour.
        public void SetTime(float minutes) { HouseTime.I.Set(minutes); S.minutes = minutes; lastMeal = minutes - 179; if (S.stage >= Free) Restart(null); }
        /// A whole stage: the hour, the house and what has been said are set as that stage expects to find them.
        public void Select(int stage)
        {
            foreach (var f in stage switch { <= 4 => new[] { "clock mine", "mum", "log", "singing", "cold", "theme" }, <= 5 => new[] { "clock mine", "log" }, _ => new string[0] }) S.flags.Remove(f); if (stage < 7) foreach (var a in FindObjectsByType<SwitchAnomaly>(FindObjectsSortMode.None)) a.Undo();
            lastMeal = -999; HouseTime.I.Set(HouseTime.I.Day * 1440 + Hours[stage] * 60); S.minutes = HouseTime.I.Minutes; S.stage = stage; Restart(null); if (stage > 0 && P) { P.Held = -1; P.Frozen = false; P.Locked = false; P.Shiver = 0; Game.I.UI.ShowGame(); StartCoroutine(Game.I.UI.Fade(0, .4f)); Sound.I.Muffle(22000, .3f); } Game.I.Remember();
        }
        public static readonly (string name, string note)[] EventNames = {
            ("Microwave clock fails", "The digits break, midnight blinks, Daniel comes and sets it."), ("Something has moved", "The light switch anomaly: the chair at the window."), ("Daniel alone in the toolshed", "What he says when nobody is supposed to hear. Be within earshot of the bench."), ("Breakfast talk", "Daniel and Emily at the table."), ("The drawing", "Daniel and Emily at her desk."), ("Dinner talk", "Daniel and Emily at the table, later."), ("Footsteps overhead", "Slow steps on the loft floor."), ("Emily almost answers", "One word, from her room."), ("He walks through her", "The cold, and what he feels of it."), ("The theme, broken", "The short version of the main theme.") };
        /// Plays one event by name. Returns why not, or null.
        public string Trigger(string name)
        {
            if (name == "Something has moved") { var a = FindFirstObjectByType<SwitchAnomaly>(); if (!a) return "There is no such thing in this scene."; a.Force(); return null; } if (name == "He walks through her") { S.flags.Remove("cold"); Cold(); return null; } if (name == "The theme, broken") { Sound.I.Play("theme_broken", P.transform.position); return null; } if (S.stage == 0) return "Claire is still waking. Choose a later stage first.";
            IEnumerator e = name switch { "Microwave clock fails" => Broken(), "Daniel alone in the toolshed" => Talk("bench", null, "d_gar_1", "d_gar_2", "d_gar_3", "d_gar_4", "d_gar_5"), "Breakfast talk" => Talk("table_d", "table_e", "d_bf_1", "e_bf_1", "d_bf_2", "e_bf_2", "e_bf_3", "d_bf_3", "d_bf_4"), "The drawing" => Talk("emily_desk2", "emily_desk", "d_up_2", "e_up_2", "d_up_3", "e_up_3", "d_up_4", "d_up_5"), "Dinner talk" => Talk("table_d", "table_e", "d_end_1", "e_end_1", "d_end_2"), "Footsteps overhead" => Overhead_(), "Emily almost answers" => Talk(null, "emily_desk", "e_mum"), _ => null }; if (e == null) return "Unknown event."; Restart(e); return null;
        }
        IEnumerator Broken() { yield return Glitch(); yield return D("d_clock_1"); yield return daniel.Go("microwave"); yield return D("d_clock_2"); yield return microwave.Reset(); clockBroken = false; yield return D("d_clock_3"); }
        IEnumerator Talk(string d, string e, params string[] ids) { if (d != null) daniel.PutAt(d); if (e != null) emily.PutAt(e); yield return Wait(.8f); foreach (var id in ids) { yield return id[0] == 'e' ? E(id) : D(id); yield return Wait(.7f); } }
        IEnumerator Overhead_() { foreach (var p in Overhead) { At("step_above_slow", p, 1, .1f); yield return Wait(1.5f); } }
        /// Ends whatever was going on, cleanly, plays e if there is one, and takes the stage up from its beginning.
        void Restart(IEnumerator e) { StopAllCoroutines(); Dialogue.I.Clear(); S.placed = false; clockBroken = false; microwave.Show(DigitalClock.Mode.Time); StartCoroutine(After(e)); }
        IEnumerator After(IEnumerator e) { if (e != null) { Doing = "event"; yield return e; } keep = true; yield return Run(); }
        bool keep;
        /// For checks: go straight to a stage.
        public void Jump(int stage) { StopAllCoroutines(); Dialogue.I.Clear(); S.stage = stage; S.placed = false; StartCoroutine(Run()); }
        void Stand(int s)
        {
            daniel.PutAt(s <= 1 ? "stove" : s == 2 ? "table_d" : s == 3 ? "hall" : s == 4 ? "emily_desk2" : s <= 6 ? "sink" : s == 7 ? "chop" : "table_d"); emily.PutAt(s <= 2 || s >= Free ? "table_e" : "emily_desk");
            Set(plate, s is >= 2 and <= 4 ? plateTable : plateCounter); Set(mug, s is >= 2 and <= 4 ? mugTable : mugCounter); drawing.SetActive(s >= 4); hall.Set(false, s >= 3); chairDaniel.position = chairD + (s == 2 ? Pull(chairDaniel) : Vector3.zero); chairEmily.position = chairE;
            porch.Snap(s >= Free); living.Snap(s != 7); clockBroken = false; microwave.Show(DigitalClock.Mode.Time);
        }
        static void Set(Transform t, Transform at) => t.SetPositionAndRotation(at.position, at.rotation);
        static Vector3 Pull(Transform chair) => chair.forward * -.28f;

        // ---- small verbs
        string Where => House.I.Claire; bool Near(Vector3 p, float r) => P && (P.transform.position - p).magnitude < r; bool Downstairs => Where == "living" || Where == "hall" && P.transform.position.y < House.I.At("hall").y + 1.5f;
        static IEnumerator Wait(float s) { yield return new WaitForSeconds(s); }
        /// Waits for her, but not for ever. Little things go on happening meanwhile.
        static IEnumerator Until(Func<bool> ready, float patience, Func<IEnumerator> meanwhile = null) { float end = Time.time + patience; while (Time.time < end && !ready()) { if (meanwhile != null) yield return meanwhile(); else yield return new WaitForSeconds(.25f); } }
        IEnumerator D(string id) => Say.Family(id, daniel.mouth);
        IEnumerator E(string id) => Say.Family(id, emily.mouth);
        static void At(string cue, string place, float v = 1, float up = .95f) => Sound.I.Play(cue, House.I.At(place) + Vector3.up * up, v);
        /// Carried by somebody: lifted, held at the height of a hand, set down.
        IEnumerator Carry(Transform thing, Transform to, string place, string cue)
        {
            Vector3 off = Off, a = thing.position; Quaternion r = thing.rotation; Vector3 Hand() => daniel.transform.position + daniel.Facing * .34f + Vector3.up * 1.06f;
            for (float t = 0; t < 1; t += Time.deltaTime / .7f) { thing.position = Vector3.Lerp(a + Off - off, Hand(), t * t * (3 - 2 * t)); yield return null; }
            StartCoroutine(daniel.Go(place, .85f)); yield return null; while (daniel.Walking) { thing.position = Vector3.Lerp(thing.position, Hand() + Vector3.up * (Mathf.Sin(Time.time * 5) * .012f), 1 - Mathf.Exp(-9 * Time.deltaTime)); yield return null; }
            off = Off; a = thing.position; for (float t = 0; t < 1; t += Time.deltaTime / .8f) { float e = t * t * (3 - 2 * t); thing.SetPositionAndRotation(Vector3.Lerp(a + Off - off, to.position, e), Quaternion.Slerp(r, to.rotation, e)); yield return null; }
            Set(thing, to); Sound.I.Play(cue, to.position);
        }
        IEnumerator Slide(Transform t, Vector3 to, float s = .9f) { Vector3 off = Off, a = t.position; if ((a - to).sqrMagnitude < .001f) yield break; Sound.I.Play("chair_scrape", a); for (float k = 0; k < 1; k += Time.deltaTime / s) { t.position = Vector3.Lerp(a, to, k * k * (3 - 2 * k)) + Off - off; yield return null; } t.position = to + Off - off; }
        IEnumerator Sit() { yield return Slide(chairDaniel, chairD + Pull(chairDaniel)); At("sit_down", "table_d", 1, .5f); yield return Wait(.6f); }
        IEnumerator Rise() => Slide(chairDaniel, chairD);
        void Cold() => StartCoroutine(ColdRun());
        IEnumerator ColdRun()
        {
            var p = P; Sound.I.Play("pass_through", p.transform.position + Vector3.up * 1.4f); for (float k = 0; k < 1; k += Time.deltaTime / 1.6f) { p.Shiver = .22f * Mathf.Sin(k * Mathf.PI); yield return null; } p.Shiver = 0;
            if (S.stage < 2) yield break; if (S.Once("cold")) { if (!Say.FamilySpeaking) yield return D("d_cold_1"); Say.Claire("c_cold_1", 9); } else Sound.I.Play("sniff", daniel.mouth.position, .6f);
        }
        /// She called. Once, upstairs, somebody small almost answers.
        public void Answer(string id) { if (id.StartsWith("c_call_e") && S.stage >= 4 && emily.Room == "emily" && Near(emily.transform.position, 7) && S.Once("mum")) StartCoroutine(Mum()); }
        IEnumerator Mum() { yield return Wait(3.4f); yield return E("e_mum"); }

        // ---- stage 0
        IEnumerator Waking()
        {
            P.Place(wake); float yaw = wake.eulerAngles.y; P.Look(yaw, -24); P.Held = .78f; P.Locked = true; Game.I.UI.ShowCinema(); Sound.I.Muffle(900, .01f);
            var morning = StartCoroutine(Morning()); yield return Wait(4.5f); Sound.I.Muffle(22000, 7); yield return Wait(3); yield return Say.ClaireNow("c_wake_1"); Sound.I.Play("bed_creak", P.transform.position + Vector3.up * .4f);
            for (float t = 0; t < 1; t += Time.deltaTime / 3.2f) { float e = t * t * (3 - 2 * t); P.Held = Mathf.Lerp(.78f, P.eye, e); P.Look(yaw + Mathf.Sin(t * Mathf.PI) * 5, Mathf.Lerp(-24, 2, e)); yield return null; }
            P.Held = -1; P.Locked = false; Game.I.UI.ShowGame(); Say.Claire("c_wake_2"); yield return Wait(3); Game.I.UI.Title("F   call out"); yield return morning;
        }
        IEnumerator Morning() { At("kettle_boil", "stove", .7f); yield return Wait(2); At("cutlery", "sink"); yield return Wait(2.5f); yield return D("d_pre_1"); yield return Wait(.6f); yield return E("e_g_5"); At("cutlery", "stove"); yield return Wait(2); yield return D("d_pre_2"); }
        IEnumerator Cooking()
        {
            switch (Random.Range(0, 5)) { case 0: At("cutlery", "stove"); break; case 1: At("dishes", "sink", .7f); break; case 2: At("pour", "stove"); break; case 3: Sound.I.Play("step_child", emily.transform.position, .5f); break; default: At("mug_down", "sink"); break; }
            yield return Wait(Random.Range(2.2f, 4.5f));
        }
        // ---- stage 1: breakfast
        IEnumerator Breakfast()
        {
            yield return Until(() => Where == "living", 100, Cooking); yield return Wait(1); yield return Carry(plate, plateTable, "table_e2", "plate_down"); yield return D("d_bf_1"); yield return E("e_bf_1"); yield return Wait(.4f); yield return D("d_bf_2"); yield return E("e_bf_2");
            yield return daniel.Go("sink"); yield return Carry(mug, mugTable, "table_d", "mug_down"); yield return Sit(); At("cutlery", "table_e", .7f, .8f); yield return E("e_bf_3"); yield return Wait(1.6f); At("cutlery", "table_d", .5f, .8f); yield return D("d_bf_3"); yield return Wait(1.4f); yield return D("d_bf_4"); yield return Wait(.8f);
            bool here = Where == "living"; if (here) yield return Say.ClaireNow("c_bf_1"); yield return Wait(.9f); yield return D("d_bf_5"); At("cutlery", "table_e", .7f, .8f); yield return Wait(1.8f); if (here) yield return Say.ClaireNow("c_bf_2");
            yield return Wait(1.2f); yield return E("e_bf_4"); yield return Wait(.5f); yield return D("d_bf_6"); yield return Wait(1); if (here) yield return Say.ClaireNow("c_bf_3"); yield return Wait(2.5f); At("cutlery", "table_d", .6f, .8f); yield return Wait(2);
        }
        // ---- stage 2: the hall light
        IEnumerator HallLight()
        {
            yield return Slide(chairEmily, chairE + Pull(chairEmily), .6f); StartCoroutine(EmilyUp()); yield return Wait(1.2f); yield return Rise(); yield return daniel.Go("hall_switch"); yield return D("d_up_1"); yield return Wait(.8f); yield return D("d_hall_1");
            hallSwitch.Family(true, false); yield return Wait(1); yield return D("d_hall_2"); yield return Wait(1.2f); if (!hall.Lit && Near(House.I.At("hall_switch"), 7) && Downstairs) yield return Say.ClaireNow("c_hall_1"); StartCoroutine(Slide(chairEmily, chairE));
        }
        IEnumerator EmilyUp() { yield return emily.Go("landing", 1.9f); At("child_run_above", "emily_in", 1, .2f); yield return E("e_up_1"); yield return emily.Go("emily_desk", 1.6f); }
        // ---- stage 3: the drawing
        IEnumerator Upstairs()
        {
            yield return daniel.Go("emily_desk2"); yield return Until(() => Where is "emily" or "landing", 80, Drawing); yield return Wait(.6f); At("page_turn", "emily_desk"); yield return D("d_up_2"); yield return E("e_up_2"); yield return Wait(.7f); yield return D("d_up_3"); yield return E("e_up_3"); yield return Wait(1.7f); yield return D("d_up_4");
            drawing.SetActive(true); At("page_turn", "emily_desk"); yield return Wait(.8f); yield return D("d_up_5"); if (Where is "emily" or "landing" && S.Once("theme")) { yield return Wait(2.5f); Sound.I.Play("theme_broken", P.transform.position); yield return Wait(9); } yield return Wait(1);
        }
        IEnumerator Drawing() { At("crayon", "emily_desk", 1, .75f); yield return Wait(Random.Range(2.5f, 5)); if (Random.value < .2f) { yield return E("e_g_4"); if (S.Once("singing")) yield return D("d_am_4"); } }
        // ---- stage 4: the plate
        IEnumerator Plate()
        {
            yield return daniel.Go("table_e2"); if (Where == "living") { Say.Claire("c_plate_1"); yield return Wait(1.5f); } yield return D("d_plate_1"); yield return Wait(.8f); yield return Carry(plate, plateCounter, "sink", "plate_down"); yield return D("d_plate_2"); yield return Dishes(4);
            yield return daniel.Go("table_d"); yield return Carry(mug, mugCounter, "sink", "mug_down"); yield return Wait(1); yield return Fire();
        }
        IEnumerator Dishes(int n) { yield return daniel.Go("sink"); for (int i = 0; i < n; i++) { At("dishes", "sink"); yield return Wait(Random.Range(1.8f, 3.4f)); } }
        IEnumerator Fire() { yield return daniel.Go("fire"); At("stove_door", "fire", 1, .5f); yield return Wait(1.1f); At("log_in", "fire", 1, .5f); stove.Flare(.8f); yield return Wait(1.3f); At("stove_close", "fire", 1, .5f); if (S.Once("log")) yield return D("d_am_1"); yield return Wait(1); }
        IEnumerator Reading() { if (!daniel.IsAt("armchair")) { yield return daniel.Go("armchair"); At("sit_down", "armchair", 1, .5f); } yield return Wait(Random.Range(3, 6)); At("page_turn", "armchair", 1, .8f); }
        // ---- stage 5: the clock
        bool Disturbing => Near(microwaveStand.position, 1.45f);
        IEnumerator Clock()
        {
            yield return Until(() => Disturbing, 130, Reading); bool hers = Near(microwaveStand.position, 3); yield return Glitch(); yield return D("d_clock_1"); yield return daniel.Go("microwave"); yield return D("d_clock_2"); yield return microwave.Reset(); clockBroken = false;
            yield return D("d_clock_3"); yield return Wait(1.8f); yield return D("d_clock_4"); yield return Wait(1); if (hers && Where == "living") yield return Say.ClaireNow("c_clock_2"); yield return Wait(3);
        }
        IEnumerator Glitch()
        {
            clockBroken = true; clockRest = Time.time; microwave.Show(DigitalClock.Mode.Broken); Sound.I.Play("clock_glitch", microwave.Place); yield return Wait(2.1f); microwave.Show(DigitalClock.Mode.Midnight); Sound.I.Play("beep", microwave.Place);
            if (Near(microwaveStand.position, 3) && S.Once("clock mine")) yield return Say.ClaireNow("c_clock_1"); else yield return Wait(1);
        }
        // ---- stage 6: the garage
        IEnumerator Outside()
        {
            yield return daniel.Go("hall"); yield return D("d_out_1"); yield return E("e_out_1"); yield return D("d_out_2"); yield return daniel.Go("bench"); At("tools", "bench");
            yield return Until(() => Near(House.I.At("bench"), 8.5f) && Where is "garage" or "shed", 170, Pottering); yield return Wait(1.4f); yield return D("d_gar_1"); At("tools", "bench", .5f); yield return Wait(2.2f); yield return D("d_gar_2"); yield return Wait(1.5f); At("sit_down", "bench", 1, .4f); yield return Wait(1.8f); yield return D("d_gar_3"); yield return Wait(1);
            bool here = Near(House.I.At("bench"), 9); if (here) yield return Say.ClaireNow("c_gar_1"); yield return D("d_gar_4"); yield return Wait(1.6f); if (here) yield return Say.ClaireNow("c_gar_2"); yield return Wait(2.4f); At("sniff", "bench", 1, 1.2f); yield return D("d_gar_5"); yield return Wait(1.4f); yield return daniel.Go("chop");
        }
        IEnumerator Pottering() { At("tools", "bench", .8f); yield return Wait(Random.Range(3.5f, 7)); if (Random.value < .25f) { At("sniff", "bench", .8f, 1.4f); yield return Wait(2); } }
        // ---- stage 7: above
        static readonly string[] Overhead = { "bedroom_in", "landing", "landing2", "emily_in" };
        IEnumerator Above()
        {
            living.Snap(false); var chopping = StartCoroutine(Chopping()); yield return Until(() => Downstairs, 150); yield return Wait(6);
            for (int lap = 0; lap < 3; lap++)
            {
                for (int i = 0; i < Overhead.Length; i++) { At("step_above_slow", Overhead[lap % 2 == 0 ? i : Overhead.Length - 1 - i], 1, .1f); yield return Wait(Random.Range(1.2f, 1.7f)); }
                if (lap == 0) { yield return Wait(1); Say.Claire("c_steps_1"); yield return Wait(4.5f); At("chop", "chop", 1.3f, .5f); yield return Wait(1.6f); } else if (lap == 1) { Say.Claire("c_steps_2"); yield return Wait(5); }
            }
            bool Up() => Where is "landing" or "emily" or "bedroom"; yield return Until(Up, 70); if (Up()) { yield return Wait(2.2f); Sound.I.Play("dread_swell", P.transform.position - P.transform.forward * 3); yield return Wait(1.5f); yield return Say.ClaireNow("c_steps_3"); }
            yield return Lose(17 * 60 + 35); StopCoroutine(chopping); yield return Home();
        }
        /// Time that nobody saw pass.
        IEnumerator Lose(float until)
        {
            P.Frozen = true; Sound.I.Play("room_gone", P.transform.position + Vector3.up); yield return Game.I.UI.Fade(1, .5f); HouseTime.I.Reach(until); emily.PutAt("table_e"); Set(plate, plateTable); daniel.PutAt("yard"); yield return Wait(2.6f); P.Frozen = false; yield return Game.I.UI.Fade(0, 2.5f); yield return Wait(1.5f);
        }
        IEnumerator Home()
        {
            yield return daniel.Go("hall_front"); yield return D("d_back_1"); yield return daniel.Go("living_in"); if (!living.Lit) { living.Set(true, true); At("switch", "living_in", 1, 1.1f); } yield return Fire(); yield return daniel.Go("table_d"); yield return Sit();
            yield return Until(() => Where == "living", 90, Dinner); yield return Wait(2); yield return D("d_end_1"); yield return Wait(1.4f); At("cutlery", "table_e", .5f, .8f); yield return Wait(1); yield return E("e_end_1"); yield return Wait(2); yield return D("d_end_2"); yield return Wait(1.2f);
            if (Where == "living" || Near(House.I.At("table_d"), 8)) yield return Say.ClaireNow("c_end_1"); yield return Wait(2); yield return Rise(); yield return daniel.Go("hall_front"); yield return D("d_end_3"); porchSwitch.Family(true); yield return Wait(2.6f); yield return Say.ClaireNow("c_end_2"); yield return Wait(2.2f);
            S.stage = Free; Game.I.Remember(); P.Locked = true; Sound.I.Play("theme_close", P.transform.position); Sound.I.FadeWorld(.35f, 3); yield return Game.I.UI.Fade(1, 3.2f); yield return Game.I.UI.Card("Unwritten Memories", 5); Sound.I.FadeWorld(1, 4); yield return Game.I.UI.Fade(0, 3); P.Locked = false; Game.I.UI.ShowGame();
        }
        static IEnumerator Chopping() { while (true) { for (int i = 0, n = Random.Range(2, 5); i < n; i++) { At("chop", "chop", 1, .5f); yield return new WaitForSeconds(Random.Range(1.7f, 2.6f)); } At("logs_stack", "chop", 1, .3f); yield return new WaitForSeconds(Random.Range(5, 9)); } }
        IEnumerator Dinner() { At("cutlery", Random.value < .6f ? "table_d" : "table_e", .6f, .8f); yield return Wait(Random.Range(2.5f, 5)); if (Random.value < .25f) At("mug_down", "table_d", .7f, .8f); }

        // ---- afterwards: the house goes on living
        int turn; float lastMeal = -999;
        IEnumerator Life()
        {
            yield return Rise();
            while (true)
            {
                if (Disturbing && !clockBroken && Time.time > clockRest + 150) { yield return Wait(1.5f); if (Disturbing) yield return Glitch(); }
                if (clockBroken) { yield return D("d_clock_1"); yield return daniel.Go("microwave"); yield return microwave.Reset(); clockBroken = false; yield return Wait(1); }
                float h = HouseTime.I.OfDay / 60; turn++; Doing = $"free {h:0.0}";
                if (h >= 21.3f || h < 7) yield return Night(h); else if ((h is > 7 and < 8.8f or > 12 and < 13.2f or > 17 and < 18.6f) && HouseTime.I.Minutes > lastMeal + 180) { lastMeal = HouseTime.I.Minutes; yield return Meal(h); } else yield return Between(turn % 6);
                yield return Wait(Random.Range(3, 9)); Game.I.Remember();
            }
        }
        IEnumerator Between(int what)
        {
            switch (what)
            {
                case 0: yield return Fire(); for (int i = 0; i < 5; i++) yield return Reading(); break;
                case 1: yield return Dishes(5); break;
                case 2: yield return daniel.Go("window"); yield return Wait(4); if (S.Once("green")) yield return D("d_am_9"); yield return Wait(10); break;
                case 3: if (emily.Room != "emily") StartCoroutine(emily.Go("emily_desk", 1.5f)); yield return daniel.Go("emily_desk2"); for (int i = 0; i < 4; i++) yield return Drawing(); if (S.Once("look")) yield return E("e_g_1"); break;
                case 4: yield return daniel.Go("bench"); for (int i = 0; i < 4; i++) yield return Pottering(); if (Near(House.I.At("bench"), 10) && S.Once("shed")) yield return D("d_shed_1"); yield return daniel.Go("chop"); for (int i = 0; i < 4; i++) { At("chop", "chop", 1, .5f); yield return Wait(2.2f); } yield return daniel.Go("hall_front"); break;
                default: yield return daniel.Go("bath"); yield return Wait(8); yield return daniel.Go("storage"); At("tools", "storage", .4f); yield return Wait(6); break;
            }
        }
        IEnumerator Meal(float h)
        {
            yield return daniel.Go("stove"); for (int i = 0; i < 4; i++) yield return Cooking(); if (emily.Room != "living") { yield return daniel.Go("hall"); yield return D(h < 15 ? "d_am_2" : "d_am_8"); yield return emily.Go("table_e", 1.3f); } yield return daniel.Go("table_d"); yield return Sit(); for (int i = 0; i < 7; i++) yield return Dinner();
            if (S.Once("good" + (int)h)) { yield return D("d_am_3"); yield return E("e_g_5"); } for (int i = 0; i < 4; i++) yield return Dinner(); yield return Rise(); if (Random.value < .5f) yield return E("e_g_3"); StartCoroutine(emily.Go("emily_desk", 1.4f)); yield return Dishes(4);
        }
        IEnumerator Night(float h)
        {
            if (h >= 21) { if (!emily.IsAt("emily_bed")) { if (Random.value < .7f) yield return E("e_g_2"); yield return emily.Go("emily_bed"); } if (S.Once("bed" + HouseTime.I.Day)) { yield return daniel.Go("emily_bed2"); yield return D("d_am_5"); yield return E("e_g_6"); yield return Wait(3); yield return D("d_am_6"); } }
            if (!daniel.IsAt("parents_bed")) { yield return daniel.Go("parents_bed", .8f); At("bed_creak", "parents_bed", 1, .4f); yield return Wait(12); if (S.Once("night" + HouseTime.I.Day)) yield return D("d_am_7"); }
            yield return Wait(45); if (Random.value < .3f) At("bed_creak", "parents_bed", .7f, .4f);
        }
    }
}
