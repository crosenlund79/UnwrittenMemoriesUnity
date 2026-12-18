using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// Claire's handheld proximity detector. A scuffed little instrument with a violet phosphor display: a forward fan with range
    /// arcs, a sweep on every ping, contacts that glow as the sweep passes and fade before the next, a rear band that only says
    /// "behind", a distance readout, and an elevation strip that is right only most of the time. It finds them moving or still.
    /// It never marks anything in the world: everything it knows is on its own screen and in its own beeps.
    public class Detector : MonoBehaviour
    {
        public static Detector I { get; private set; }
        public static float Range = 20;
        public enum GhostKind { OnYou, Swarm, Behind, Blank, Echo, Static }
        public struct Contact { public Vector3 world; public bool moving, ghost; public float lit; public int id; }
        public readonly List<Contact> Contacts = new();
        public bool Raised => raised; public bool Focused => raised && focus > .5f;

        Transform cam, rig, screenT; Renderer screenR, ledR; Material screenM, ledM; Light glowL; Texture2D tex; Color32[] px, bg; const int W = 256, Hh = 184, OX = 128, OY = 26, R = 148;
        bool raised; float raise, raiseV, focus, focusV, nextPing, sweepT = 9, sweepDur = .5f, period = 2, drawAt, pingGlow, tickAt, trillAt, staticAmt, blankUntil, ghostUntil; GhostKind ghostKind;
        readonly List<(Vector3 off, Vector3 vel)> ghosts = new(); readonly Dictionary<int, float> lit = new(); readonly HashSet<int> chirped = new(); readonly Dictionary<int, Queue<Vector2>> trails = new();
        Vector2 lag, lagV; Quaternion lastCam; float bobPh, kick, kickV, nearest = 99, elevShown = -1, elevNoiseAt; int elevClass; LoopHandle hum; static bool hinted;
        PlayerController pc;

        public static void Ensure()
        {
            var p = PlayerController.I; if (!p || !p.cam) return; if (I && I.cam == p.cam.transform) return; if (I) Destroy(I.gameObject);
            var g = new GameObject("Detector"); g.transform.SetParent(p.cam.transform, false); g.AddComponent<Detector>().Init(p);
        }

        void Init(PlayerController p)
        {
            I = this; pc = p; cam = p.cam.transform; lastCam = cam.rotation; rig = new GameObject("held").transform; rig.SetParent(transform, false);
            Build(); tex = new Texture2D(W, Hh, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "detector display" }; px = new Color32[W * Hh]; bg = Background();
            if (screenM) { screenM.SetTexture("_EmissiveColorMap", tex); screenM.EnableKeyword("_EMISSIVE_COLOR_MAP"); screenM.SetColor("_BaseColor", Color.black); screenM.SetFloat("_EmissiveExposureWeight", 0); screenM.SetFloat("_Smoothness", .35f); }   // a lit screen reads the same in any light
            if (ledM) ledM.SetFloat("_EmissiveExposureWeight", 0);
            pc.Step += OnStep; raise = 0; Pose(0);
            if (!hinted) { hinted = true; Game.I.UI.Subtitle("Q raises the detector.  Hold the right mouse button to read it closely."); Invoke(nameof(Unhint), 6); }
        }
        void Unhint() { if (Game.I) Game.I.UI.Subtitle(null); }
        void OnDestroy() { if (I == this) I = null; if (pc) pc.Step -= OnStep; hum?.Stop(.2f); if (tex) Destroy(tex); if (screenM) Destroy(screenM); if (ledM) Destroy(ledM); }
        void OnStep(float speed) { kickV -= .012f * Mathf.Clamp01(speed / 2); }

        // ---------------------------------------------------------------- the object
        void Build()
        {
            var k = ShadowKit.I; Material M(Material m) => m ? m : null;
            Material body = M(k ? k.deviceBody : null), rub = M(k ? k.deviceRubber : null), met = M(k ? k.deviceMetal : null);
            screenM = k && k.deviceScreen ? new Material(k.deviceScreen) : null; ledM = k && k.deviceLed ? new Material(k.deviceLed) : null;
            Part("housing", MeshKit.Box(new Vector3(.13f, .05f, .17f), .013f), body, new Vector3(0, 0, .02f));
            Part("bumper front", MeshKit.Box(new Vector3(.136f, .056f, .028f), .011f), rub, new Vector3(0, 0, .1f));
            Part("bumper back", MeshKit.Box(new Vector3(.136f, .056f, .026f), .011f), rub, new Vector3(0, 0, -.058f));
            Part("bezel", MeshKit.Box(new Vector3(.1f, .008f, .082f), .004f), rub, new Vector3(0, .023f, .018f));
            screenT = Part("screen", MeshKit.Quad(.09f, .065f), screenM, new Vector3(0, .0275f, .018f)).transform; screenR = screenT.GetComponent<Renderer>();
            if (k && k.deviceGlass) Part("glass", MeshKit.Quad(.094f, .069f), k.deviceGlass, new Vector3(0, .0285f, .018f));
            Part("sensor", MeshKit.Cylinder(.031f, .042f, 28), met, new Vector3(0, -.002f, .128f), Quaternion.Euler(90, 0, 0));
            Part("sensor grille", MeshKit.Cylinder(.025f, .006f, 28), rub, new Vector3(0, -.002f, .15f), Quaternion.Euler(90, 0, 0));
            for (int i = 0; i < 3; i++) Part("sensor ring", MeshKit.Cylinder(.0325f, .003f, 28), rub, new Vector3(0, -.002f, .113f + i * .012f), Quaternion.Euler(90, 0, 0));
            Part("antenna", MeshKit.Cylinder(.0035f, .095f, 10), met, new Vector3(.052f, .06f, .085f), Quaternion.Euler(-30, 0, 0));
            Part("antenna tip", MeshKit.Box(Vector3.one * .009f, .0045f), rub, new Vector3(.052f, .1f, .109f));
            Part("antenna boot", MeshKit.Cylinder(.008f, .016f, 14), rub, new Vector3(.052f, .028f, .072f), Quaternion.Euler(-30, 0, 0));
            Part("range dial", MeshKit.Cylinder(.011f, .014f, 18), met, new Vector3(.071f, .004f, .03f), Quaternion.Euler(0, 0, 90));
            Part("power knob", MeshKit.Cylinder(.008f, .012f, 14), rub, new Vector3(.07f, .004f, -.02f), Quaternion.Euler(0, 0, 90));
            Part("grip", MeshKit.Box(new Vector3(.04f, .105f, .046f), .015f), rub, new Vector3(0, -.062f, -.03f), Quaternion.Euler(22, 0, 0));
            Part("trigger", MeshKit.Box(new Vector3(.012f, .03f, .016f), .005f), met, new Vector3(0, -.035f, .005f), Quaternion.Euler(22, 0, 0));
            Part("battery door", MeshKit.Box(new Vector3(.09f, .004f, .1f), .002f), body, new Vector3(0, -.026f, .025f));
            foreach (var x in new[] { -.056f, .056f }) foreach (var z in new[] { -.05f, .088f }) Part("screw", MeshKit.Cylinder(.0032f, .003f, 8), met, new Vector3(x, .0255f, z));
            Part("plate", MeshKit.Box(new Vector3(.05f, .0015f, .012f), .0006f), met, new Vector3(-.02f, .0255f, -.042f));
            for (int i = 0; i < 3; i++) { var l = Part("led", MeshKit.Box(Vector3.one * .0055f, .0027f), ledM, new Vector3(.03f + i * .009f, .026f, -.041f)); if (i == 0) ledR = l.GetComponent<Renderer>(); }
            var lg = new GameObject("glow"); lg.transform.SetParent(rig, false); lg.transform.localPosition = new Vector3(0, .07f, .16f); glowL = lg.AddComponent<Light>(); glowL.type = LightType.Point; lg.AddComponent<HDAdditionalLightData>();
            glowL.color = new Color(.52f, .3f, 1f); glowL.range = 2.8f; glowL.shadows = LightShadows.None; glowL.useColorTemperature = false; Lumen(2);
            foreach (var r in rig.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = ShadowCastingMode.Off; r.gameObject.layer = 2; }
        }
        void Lumen(float lm) { if (glowL) glowL.intensity = LightUnitUtils.ConvertIntensity(glowL, lm, LightUnit.Lumen, LightUnitUtils.GetNativeLightUnit(glowL.type)); }
        GameObject Part(string n, Mesh m, Material mat, Vector3 at, Quaternion rot = default)
        {
            var g = new GameObject(n); g.transform.SetParent(rig, false); g.transform.localPosition = at; g.transform.localRotation = rot == default ? Quaternion.identity : rot; g.AddComponent<MeshFilter>().sharedMesh = m;
            var r = g.AddComponent<MeshRenderer>(); if (mat) r.sharedMaterial = mat; return g;   // runtime-built: no lightmap UVs, so light probes are the default
        }

        // ---------------------------------------------------------------- handling
        void Update()
        {
            if (!pc || !cam) return; float dt = Time.deltaTime; bool live = !pc.Locked && PlayerController.Captured && !Game.I.UI.Paused && Game.I.UI.Screen == "";
            var kb = Keyboard.current; var ms = Mouse.current; var gp = Gamepad.current;
            if (live && (kb != null && kb.qKey.wasPressedThisFrame || gp != null && gp.leftShoulder.wasPressedThisFrame)) { raised = !raised; Sound.I.Play(raised ? "det_raise" : "det_lower", rig.position, .8f); if (raised && Random.value < .3f) Sound.I.Play("det_power_on", rig.position, .5f, .25f); }
            bool wantFocus = raised && live && (ms != null && ms.rightButton.isPressed || gp != null && gp.leftTrigger.ReadValue() > .5f);
            raise = Mathf.SmoothDamp(raise, raised ? 1 : 0, ref raiseV, .2f); focus = Mathf.SmoothDamp(focus, wantFocus ? 1 : 0, ref focusV, .16f);
            if (Perception.I) { Perception.I.focusDistance = .32f; if (wantFocus || focus > .02f) Perception.I.Set(Sense.Focus, focus * .9f, .05f); }
            Sense_(dt); Beeps(dt);
        }

        void LateUpdate()
        {
            if (!pc || !cam) return; Pose(Time.deltaTime);
            if (Time.unscaledTime > drawAt) { drawAt = Time.unscaledTime + 1 / 30f; Draw(); }
        }

        void Pose(float dt)
        {
            float e = raise * raise * (3 - 2 * raise), f = focus * focus * (3 - 2 * focus);
            Vector3 low = new(.19f, -.5f, .2f), up = new(.12f, -.205f, .37f), near = new(.025f, -.13f, .27f);
            Quaternion qLow = Quaternion.Euler(18, -24, -32), qUp = Quaternion.Euler(-31, -10, -5), qNear = Quaternion.Euler(-48, -2, -1);
            var p = Vector3.Lerp(Vector3.Lerp(low, up, e), near, f); var q = Quaternion.Slerp(Quaternion.Slerp(qLow, qUp, e), qNear, f);
            if (dt > 0)
            {
                // it lags the head a little, as a held thing does
                var d = Quaternion.Inverse(lastCam) * cam.rotation; lastCam = cam.rotation; var de = d.eulerAngles; var look = new Vector2(Mathf.DeltaAngle(0, de.y), Mathf.DeltaAngle(0, de.x));
                lag = Vector2.SmoothDamp(lag, -look * 6, ref lagV, .09f, 400, dt); lag = Vector2.ClampMagnitude(lag, 30);
                var v = pc.Velocity; v.y = 0; float sp = Mathf.Clamp01(v.magnitude / 1.6f); bobPh += v.magnitude * dt * 4.4f;
                kickV += -kick * 90 * dt - kickV * 10 * dt; kick += kickV * dt * 60;
            }
            float t = Time.time, dread = ShadowHaunt.I ? ShadowHaunt.I.dread : 0, close = Mathf.Clamp01((4 - nearest) / 4), tr = .0006f + dread * .003f + close * .002f, vsp = Mathf.Clamp01(new Vector2(pc.Velocity.x, pc.Velocity.z).magnitude / 1.6f);
            p += new Vector3(lag.x * .0011f, lag.y * .0009f, 0) + new Vector3(Mathf.Sin(bobPh) * .005f, -Mathf.Abs(Mathf.Cos(bobPh)) * .007f, 0) * vsp * (1 - f * .6f) + Vector3.up * (Mathf.Sin(t * 1.7f) * .0017f + kick * .3f);
            p += new Vector3(Mathf.PerlinNoise(t * 9, 1) - .5f, Mathf.PerlinNoise(t * 9, 2) - .5f, 0) * tr * 2;
            q *= Quaternion.Euler(lag.y * .3f + Mathf.Sin(t * 1.7f) * .3f + (Mathf.PerlinNoise(t * 11, 5) - .5f) * tr * 600, lag.x * .35f, -lag.x * .45f);
            // a wall in front: drawn in, not pushed through it
            if (Physics.Raycast(cam.position, cam.forward, out var h, .55f, ShadowHaunt.Mask, QueryTriggerInteraction.Ignore)) { float k = (.55f - h.distance) / .55f; p += new Vector3(.02f * k, -.07f * k, -.13f * k); q *= Quaternion.Euler(-14 * k, 0, 0); }
            rig.localPosition = p; rig.localRotation = q; rig.gameObject.SetActive(raise > .015f);
        }

        // ---------------------------------------------------------------- sensing
        public void Ghost(GhostKind k, float seconds)
        {
            ghostKind = k; ghostUntil = Time.time + seconds; ghosts.Clear(); var f = cam.forward; f.y = 0; f.Normalize();
            switch (k)
            {
                case GhostKind.OnYou: ghosts.Add((f * .25f, Vector3.zero)); break;
                case GhostKind.Swarm: for (int i = 0; i < 12; i++) { var a = Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * Range * Random.Range(.6f, .95f); ghosts.Add((a + Vector3.up * Random.Range(-1, 2.5f), -a.normalized * Random.Range(1f, 2.4f))); } break;
                case GhostKind.Behind: ghosts.Add((-f * 7, f * (6.5f / seconds))); break;
                case GhostKind.Blank: blankUntil = Time.time + seconds; Sound.I.Play("det_static", rig.position, .7f); break;
                case GhostKind.Static: staticAmt = 1; Sound.I.Play("det_static", rig.position, .9f); break;
                case GhostKind.Echo: break;
            }
            if (k != GhostKind.Blank && k != GhostKind.Static && Random.value < .5f) Sound.I.Play("det_ghost", rig.position, .6f);
        }

        void Sense_(float dt)
        {
            Contacts.Clear(); var h = ShadowHaunt.I; var eye = cam.position; nearest = 99; bool ghosting = Time.time < ghostUntil;
            if (h) foreach (var s in h.shadows) if (s && s.Shown) { var c = s.Chest; if ((c - eye).sqrMagnitude < Range * Range) Contacts.Add(new Contact { world = c, moving = s.Velocity.sqrMagnitude > .03f, id = s.Id }); }
            if (ghosting)
            {
                if (ghostKind == GhostKind.Echo) { int n = Contacts.Count; for (int i = 0; i < n; i++) { var c = Contacts[i]; var rel = cam.InverseTransformPoint(c.world); rel.x = -rel.x; Contacts.Add(new Contact { world = cam.TransformPoint(rel), moving = c.moving, ghost = true, id = 9000 + i }); } }
                for (int i = 0; i < ghosts.Count; i++)
                {
                    var g = ghosts[i]; g.off += g.vel * dt + new Vector3(Mathf.PerlinNoise(Time.time, i) - .5f, 0, Mathf.PerlinNoise(i, Time.time) - .5f) * dt * 1.5f; if (g.off.magnitude < .3f) g.vel = Vector3.zero; ghosts[i] = g;
                    Contacts.Add(new Contact { world = eye + g.off, moving = g.vel.sqrMagnitude > .01f || ghostKind == GhostKind.OnYou, ghost = true, id = 8000 + i });
                }
            }
            else ghosts.Clear();
            if (Time.time < blankUntil) Contacts.Clear();
            foreach (var c in Contacts) { var d = c.world - eye; d.y = 0; nearest = Mathf.Min(nearest, d.magnitude); }
            staticAmt = Mathf.MoveTowards(staticAmt, 0, dt * .8f);
        }

        void Beeps(float dt)
        {
            bool any = Contacts.Count > 0 && Time.time >= blankUntil; float close = any ? Mathf.Clamp01(1 - nearest / Range) : 0, vol = raised ? 1 : .3f;
            period = any ? Mathf.Lerp(2.1f, .26f, Mathf.Pow(close, 1.3f)) : 3.2f;
            if (hum == null || !hum.Alive) hum = Sound.I.Loop("det_hum", rig.position, .5f); if (hum != null) { hum.Volume = Time.time < blankUntil ? .1f : raised ? .55f + close * .4f : .12f; hum.MoveTo(rig.position + cam.forward * .1f); }
            if (Time.time >= nextPing)
            {
                nextPing = Time.time + period * Random.Range(.96f, 1.04f);
                if (Time.time < blankUntil) { }
                else if (any) { sweepT = 0; sweepDur = Mathf.Min(.55f, period * .7f); chirped.Clear(); pingGlow = 1; if (raised || nearest < 5) Sound.I.Play("det_ping", rig.position, vol * (.7f + .3f * close), 0, 1 + close * .12f); }
                else if (Time.time > tickAt) { tickAt = Time.time + 3; sweepT = 0; sweepDur = .6f; chirped.Clear(); pingGlow = .5f; if (raised) Sound.I.Play("det_tick", rig.position, .35f); }
                if (any && nearest < 2.6f && Time.time > trillAt && (raised || nearest < 1.5f)) { trillAt = Time.time + 1.7f; Sound.I.Play("det_trill", rig.position, vol * .8f); }
                // the elevation strip: right most of the time
                if (any) { var n0 = Near(); float dy = n0.world.y - cam.position.y; int truth = dy > 1.1f ? 2 : dy < -.8f ? 0 : 1; elevClass = Random.value < .65f ? truth : Random.Range(0, 3); }
            }
            if (sweepT < 1)
            {
                float prev = sweepT; sweepT = Mathf.Min(1, sweepT + dt / sweepDur); int chirps = 0;
                foreach (var c in Contacts)
                {
                    float r = Flat(c.world) / Range; if (r > prev && r <= sweepT && !chirped.Contains(c.id)) { chirped.Add(c.id); lit[c.id] = 1; if (chirps++ < 2 && (raised || r < .25f)) Sound.I.Play("det_chirp", rig.position, vol * (.45f + .5f * (1 - r)), 0, Mathf.Lerp(1.45f, .85f, r)); if (r < .2f) kickV += .006f; }
                }
            }
            var keys = new List<int>(lit.Keys); foreach (var k in keys) { lit[k] -= dt / Mathf.Max(.4f, period * 1.1f); if (lit[k] <= 0) lit.Remove(k); }
            pingGlow = Mathf.MoveTowards(pingGlow, 0, dt * 2.2f);
            float lm = raise * (.5f + pingGlow * 2.2f + close * 2) + (Time.time < blankUntil ? 0 : .2f); Lumen(lm * (1 - staticAmt * .5f * Random.value));
            if (ledR && ledM) { var b = new MaterialPropertyBlock(); b.SetColor("_EmissiveColor", new Color(.6f, .35f, 1f) * (pingGlow > .5f || nearest < 2.6f && Mathf.Repeat(Time.time * 6, 1) < .5f ? .9f : .15f)); ledR.SetPropertyBlock(b); }
            if (screenM) screenM.SetColor("_EmissiveColor", Color.white * (.75f + pingGlow * .25f) * (Time.time < blankUntil ? .5f : 1));
        }
        Contact Near() { Contact b = default; float bd = 1e9f; foreach (var c in Contacts) { float d = Flat(c.world); if (d < bd) { bd = d; b = c; } } return b; }
        float Flat(Vector3 w) { var d = w - cam.position; d.y = 0; return d.magnitude; }

        // ---------------------------------------------------------------- the display
        static readonly Color32 Bg = new(9, 3, 16, 255), Grid = new(30, 12, 48, 255), Ring_ = new(64, 34, 104, 255), Sweep = new(150, 100, 230, 255), Blip = new(205, 178, 242, 255), Text = new(178, 146, 226, 255);
        Color32[] Background()
        {
            var b = new Color32[W * Hh];
            for (int y = 0; y < Hh; y++) for (int x = 0; x < W; x++)
            {
                float vx = (x - W / 2f) / (W / 2f), vy = (y - Hh / 2f) / (Hh / 2f), v = Mathf.Clamp01(1.15f - (vx * vx * .5f + vy * vy * .6f)), s = y % 2 == 0 ? 1 : .82f;
                b[y * W + x] = new Color32((byte)(Bg.r * v * s), (byte)(Bg.g * v * s), (byte)(Bg.b * v * s), 255);
            }
            void P(int x, int y, Color32 c, float a) { if (x < 0 || y < 0 || x >= W || y >= Hh) return; int i = y * W + x; var o = b[i]; b[i] = new Color32((byte)Mathf.Min(255, o.r + c.r * a), (byte)Mathf.Min(255, o.g + c.g * a), (byte)Mathf.Min(255, o.b + c.b * a), 255); }
            for (int k = 1; k <= 3; k++) { float rr = R * k / 3f; for (float a = -Mathf.PI / 2; a <= Mathf.PI / 2; a += .6f / rr) P(OX + (int)(Mathf.Sin(a) * rr), OY + (int)(Mathf.Cos(a) * rr), Ring_, k == 3 ? .9f : .6f); }
            foreach (var deg in new[] { -60, -30, 0, 30, 60 }) { float a = deg * Mathf.Deg2Rad; for (float r = 8; r < R; r += 3) P(OX + (int)(Mathf.Sin(a) * r), OY + (int)(Mathf.Cos(a) * r), Grid, .8f); }
            for (int x = 6; x < W - 6; x += 2) P(x, 14, Grid, .7f);
            for (int i = 0; i < 3; i++) for (int y = 0; y < 14; y++) for (int x = 0; x < 6; x++) P(W - 14 + x, 70 + i * 22 + y, Grid, .9f);
            return b;
        }
        void Add(int x, int y, Color32 c, float a)
        {
            if (x < 0 || y < 0 || x >= W || y >= Hh || a <= 0) return; int i = y * W + x; var o = px[i];
            px[i] = new Color32((byte)Mathf.Min(255, o.r + c.r * a), (byte)Mathf.Min(255, o.g + c.g * a), (byte)Mathf.Min(255, o.b + c.b * a), 255);
        }
        void Disc(float cx, float cy, float r, Color32 c, float a, bool hollow = false)
        {
            int x0 = (int)(cx - r - 2), x1 = (int)(cx + r + 2), y0 = (int)(cy - r - 2), y1 = (int)(cy + r + 2);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)); float k = hollow ? Mathf.Clamp01(1 - Mathf.Abs(d - r) / 1.3f) : Mathf.Clamp01((r + 1 - d) / (r * .7f + 1)); Add(x, y, c, k * k * a); }
        }
        void Arc(float rr, Color32 c, float a, float width)
        {
            for (float ang = -Mathf.PI / 2; ang <= Mathf.PI / 2; ang += .5f / Mathf.Max(rr, 1)) for (float w = -width; w <= width; w += 1) { float r = rr + w; Add(OX + (int)(Mathf.Sin(ang) * r), OY + (int)(Mathf.Cos(ang) * r), c, a * (1 - Mathf.Abs(w) / (width + 1))); }
        }
        static readonly string[] Font = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111", "000000000000010", "000000111000000" };
        void Print(string s, int x, int y, Color32 c, float a)
        {
            foreach (char ch in s) { int g = ch >= '0' && ch <= '9' ? ch - '0' : ch == '.' ? 10 : 11; var f = Font[g]; for (int r = 0; r < 5; r++) for (int k = 0; k < 3; k++) if (f[r * 3 + k] == '1') for (int dy = 0; dy < 2; dy++) for (int dx = 0; dx < 2; dx++) Add(x + k * 2 + dx, y + (4 - r) * 2 + dy, c, a); x += ch == '.' ? 5 : 8; }
        }

        void Draw()
        {
            if (!raised && raise < .02f) return; System.Array.Copy(bg, px, px.Length); bool blank = Time.time < blankUntil;
            Disc(OX, OY - 4, 2.2f, Blip, .8f); Add(OX - 3, OY - 7, Blip, .6f); Add(OX + 3, OY - 7, Blip, .6f);
            if (!blank)
            {
                if (sweepT < 1) { Arc(sweepT * R, Sweep, .9f * (1 - sweepT * .6f), 2); if (sweepT > .08f) Arc(sweepT * R - 6, Sweep, .25f, 3); }
                var yaw = Quaternion.Euler(0, -cam.eulerAngles.y, 0);
                foreach (var c in Contacts)
                {
                    var rel = yaw * (c.world - cam.position); float dist = new Vector2(rel.x, rel.z).magnitude, ang = Mathf.Atan2(rel.x, rel.z), r = Mathf.Min(1, dist / Range) * R, dy = c.world.y - cam.position.y;
                    float l = lit.TryGetValue(c.id, out var lv) ? lv : 0; float a = (c.moving ? .35f : .18f) + l * (c.moving ? 1 : .7f); if (dist < 1.2f) a = Mathf.Max(a, .6f + .4f * Mathf.Repeat(Time.time * 5, 1));
                    if (Mathf.Abs(ang) > Mathf.PI / 2)
                    {   // behind: only a glow along the bottom band, wider and vaguer the further round
                        float k = (Mathf.Abs(ang) - Mathf.PI / 2) / (Mathf.PI / 2), x = OX + Mathf.Sign(ang) * (1 - k) * 118, spread = 10 + 22 * k;
                        for (int i = -(int)spread; i <= spread; i++) for (int y = 2; y < 12; y++) Add((int)(x + i), y, Blip, a * .55f * (1 - Mathf.Abs(i) / (spread + 1)) * (1 - r / R * .7f));
                        continue;
                    }
                    float cx = OX + Mathf.Sin(ang) * r, cy = OY + Mathf.Cos(ang) * r, size = c.moving ? 4.6f : 3.2f;
                    if (!trails.TryGetValue(c.id, out var tq)) trails[c.id] = tq = new Queue<Vector2>(); if (c.moving) { tq.Enqueue(new Vector2(cx, cy)); if (tq.Count > 8) tq.Dequeue(); } else tq.Clear();
                    int ti = 0; foreach (var p in tq) { Disc(p.x, p.y, size * .55f, Blip, a * .12f * ++ti / 8f); }
                    if (dy > 1.1f) { Disc(cx, cy, size + 1, Blip, a, true); Disc(cx + (Mathf.PerlinNoise(Time.time * 3, c.id) - .5f) * 3, cy + 5, size, Blip, a * .45f, true); }   // above? or not
                    else if (dy < -.8f) { for (int i = -2; i <= 2; i++) Disc(cx + i * 2.2f, cy, size * .8f, Blip, a * .45f); }
                    else Disc(cx, cy, size, Blip, a);
                }
                if (Contacts.Count > 0) { var s = Mathf.Min(99.9f, nearest).ToString("00.0", System.Globalization.CultureInfo.InvariantCulture); Print(s, 8, Hh - 18, Text, .9f); } else Print("--.-", 8, Hh - 18, Text, .45f);
                if (Contacts.Count > 0) { if (Time.time > elevNoiseAt) { elevNoiseAt = Time.time + Random.Range(.08f, .4f); elevShown = Random.value < .85f ? elevClass : Random.Range(0, 3); } for (int y = 0; y < 14; y++) for (int x = 0; x < 6; x++) Add(W - 14 + x, 70 + (int)elevShown * 22 + y, Blip, .75f); }
                // range scale
                Print(((int)Range).ToString(), W - 30, Hh - 18, Text, .5f);
            }
            float st = blank ? .9f : staticAmt + (ShadowHaunt.I ? ShadowHaunt.I.dread * .05f : 0);
            if (st > .01f) for (int i = 0; i < 2600 * st; i++) { int x = Random.Range(0, W), y = Random.Range(0, Hh); Add(x, y, Sweep, Random.value * st); }
            tex.SetPixels32(px); tex.Apply(false);
        }
    }

    /// Small procedural meshes for handheld things: rounded boxes, cylinders, quads.
    public static class MeshKit
    {
        public static Mesh Box(Vector3 size, float r, int seg = 4)
        {
            var h = size * .5f; r = Mathf.Min(r, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * .99f); var vs = new List<Vector3>(); var ns = new List<Vector3>(); var uv = new List<Vector2>(); var ts = new List<int>();
            float[] Coords(float hh) { var l = new List<float>(); for (int i = 0; i <= seg; i++) l.Add(-hh + r * i / seg); l.Add(0); for (int i = seg; i >= 0; i--) l.Add(hh - r * i / seg); return l.ToArray(); }
            Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };
            for (int ax = 0; ax < 3; ax++) for (int sg = -1; sg <= 1; sg += 2)
            {
                Vector3 nrm = axes[ax] * sg, u = axes[(ax + 1) % 3], v = axes[(ax + 2) % 3]; var cu = Coords(Vector3.Dot(h, u)); var cv = Coords(Vector3.Dot(h, v)); int b = vs.Count;
                for (int j = 0; j < cv.Length; j++) for (int i = 0; i < cu.Length; i++)
                {
                    var q = nrm * Vector3.Dot(h, axes[ax]) + u * cu[i] + v * cv[j]; var inner = new Vector3(Mathf.Clamp(q.x, -h.x + r, h.x - r), Mathf.Clamp(q.y, -h.y + r, h.y - r), Mathf.Clamp(q.z, -h.z + r, h.z - r));
                    var d = q - inner; var nn = d.sqrMagnitude > 1e-12f ? d.normalized : nrm; vs.Add(inner + nn * r); ns.Add(nn); uv.Add(new Vector2(i / (float)(cu.Length - 1), j / (float)(cv.Length - 1)));
                }
                for (int j = 0; j < cv.Length - 1; j++) for (int i = 0; i < cu.Length - 1; i++)
                {
                    int a = b + j * cu.Length + i, c = a + 1, d = a + cu.Length, e = d + 1; bool flip = Vector3.Dot(Vector3.Cross(u, v), nrm) < 0;
                    if (flip) { ts.Add(a); ts.Add(d); ts.Add(c); ts.Add(c); ts.Add(d); ts.Add(e); } else { ts.Add(a); ts.Add(c); ts.Add(d); ts.Add(c); ts.Add(e); ts.Add(d); }
                }
            }
            var m = new Mesh { name = "rounded box" }; m.SetVertices(vs); m.SetNormals(ns); m.SetUVs(0, uv); m.SetTriangles(ts, 0); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
        /// Along Y, centred.
        public static Mesh Cylinder(float r, float len, int n)
        {
            var vs = new List<Vector3>(); var ns = new List<Vector3>(); var uv = new List<Vector2>(); var ts = new List<int>(); float y = len / 2;
            for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); vs.Add(d * r + Vector3.up * y); vs.Add(d * r - Vector3.up * y); ns.Add(d); ns.Add(d); uv.Add(new Vector2(i / (float)n, 1)); uv.Add(new Vector2(i / (float)n, 0)); }
            for (int i = 0; i < n; i++) { int a = i * 2; ts.Add(a); ts.Add(a + 2); ts.Add(a + 1); ts.Add(a + 1); ts.Add(a + 2); ts.Add(a + 3); }
            foreach (int s in new[] { 1, -1 })
            {
                int c = vs.Count; vs.Add(Vector3.up * y * s); ns.Add(Vector3.up * s); uv.Add(new Vector2(.5f, .5f));
                for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n; vs.Add(new Vector3(Mathf.Cos(a) * r, y * s, Mathf.Sin(a) * r)); ns.Add(Vector3.up * s); uv.Add(new Vector2(.5f + Mathf.Cos(a) * .5f, .5f + Mathf.Sin(a) * .5f)); }
                for (int i = 0; i < n; i++) { if (s > 0) { ts.Add(c); ts.Add(c + i + 2); ts.Add(c + i + 1); } else { ts.Add(c); ts.Add(c + i + 1); ts.Add(c + i + 2); } }
            }
            var m = new Mesh { name = "cylinder" }; m.SetVertices(vs); m.SetNormals(ns); m.SetUVs(0, uv); m.SetTriangles(ts, 0); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
        /// Facing +Y, u along +X, v along +Z.
        public static Mesh Quad(float w, float d)
        {
            var m = new Mesh { name = "quad" }; m.SetVertices(new[] { new Vector3(-w / 2, 0, -d / 2), new Vector3(w / 2, 0, -d / 2), new Vector3(-w / 2, 0, d / 2), new Vector3(w / 2, 0, d / 2) });
            m.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }); m.SetUVs(0, new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }); m.SetTriangles(new[] { 0, 2, 1, 1, 2, 3 }, 0); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
    }
}
