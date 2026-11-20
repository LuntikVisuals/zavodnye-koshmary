// Bootstrap + frame loop + input (j_ui.js joystick/buttons/keyboard) + the single full-screen Cv canvas (UI Toolkit).
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static WW.JS;

namespace WW
{
    public class CvView : VisualElement
    {
        public System.Action<MeshGenerationContext> draw;
        public CvView() { style.position = Position.Absolute; style.left = 0; style.top = 0; style.right = 0; style.bottom = 0; pickingMode = PickingMode.Ignore; generateVisualContent += m => draw?.Invoke(m); }
    }

    public class Main : MonoBehaviour
    {
        public static Main I; public static string mode = "boot";
        public static Game G => Game.G;
        Camera cam; UIDocument doc; CvView view; readonly Cv cv = new Cv();
        float acc; const float STEP = 1 / 60f; Texture dark;
        // autotest (command line):  -wwauto <role s|k> -wwmap <id> -wwshots <dir> -wwframes <n> -wwspeed <x>
        public static bool auto; static string autoRole = "s", autoMap = "pizza", shotDir; static int shotEvery = 0, maxFrames = 0, frame; static float speed = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I == null) new GameObject("WW_Main").AddComponent<Main>(); }

        void Awake()
        {
            I = this; DontDestroyOnLoad(gameObject);
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture; CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0; Screen.sleepTimeout = SleepTimeout.NeverSleep;
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-wwauto") { auto = true; autoRole = args[i + 1]; }
                if (args[i] == "-wwmap") autoMap = args[i + 1];
                if (args[i] == "-wwshots") shotDir = args[i + 1];
                if (args[i] == "-wwshotevery") shotEvery = int.Parse(args[i + 1]);
                if (args[i] == "-wwframes") maxFrames = int.Parse(args[i + 1]);
                if (args[i] == "-wwspeed") speed = float.Parse(args[i + 1], CultureInfo.InvariantCulture);
            }
            cam = new GameObject("Cam").AddComponent<Camera>(); cam.transform.SetParent(transform); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.orthographic = true; cam.cullingMask = 0;
            gameObject.AddComponent<AudioListener>(); gameObject.AddComponent<AU>();
            var ps = ScriptableObject.CreateInstance<PanelSettings>(); ps.scaleMode = PanelScaleMode.ConstantPixelSize; ps.scale = 1; ps.clearColor = false;
            var theme = Resources.Load<ThemeStyleSheet>("UI/WWTheme"); if (theme != null) ps.themeStyleSheet = theme;
            doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = ps;
            Save.Load(); DB.Load();
            StartRound(auto ? autoRole[0] : 's', auto ? autoMap : "pizza");
        }
        void Start() { view = new CvView(); view.draw = Draw; doc.rootVisualElement.Add(view); }

        public static void StartRound(char role, string map)
        {
            M.Load(map); var g = Game.NewRound(role, false, false, Save.SelH, Save.SelK);
            Dr.G = g; if (auto) g.you.bot = true;
            mode = "game"; I.SetupButtons(role);
        }

        // ---------- buttons (j_ui.js BTN_ROLE + CSS #b1..#b6) ----------
        class Btn { public string id, name, label; public float r, right, bottom, cd; public bool off, hot, hidden, down; public int count; public HashSet<int> ptr = new HashSet<int>(); public float X => Dr.W - right - r; public float Y => Dr.H - bottom - r; }
        readonly List<Btn> btns = new List<Btn>();
        void SetupButtons(char role)
        {
            btns.Clear();
            void B(string id, float size, float right, float bottom) => btns.Add(new Btn { id = id, r = size / 2, right = right, bottom = bottom });
            B("b1", 84, 22, 24); B("b2", 62, 118, 18); B("b3", 62, 30, 120); B("b4", 58, 108, 96); B("b5", 54, 190, 40); B("b6", 52, 176, 158);
            var m = role == 's' ? new[] { "act", "run", "abl", "item", "none", "none" } : new[] { "atk", "lunge", "pow", "act", "pow2", "pow3" };
            var lab = role == 's' ? new[] { "Действие", "Бег", "Умение", "Предмет", "", "" } : new[] { "Удар", "Рывок", "Сила", "Действие", "Сила 2", "Приказ" };
            var ch = G.you.ch;
            for (int i = 0; i < 6; i++) { btns[i].name = m[i]; btns[i].label = lab[i]; }
            btns[4].hidden = !(role == 'k' && ch.raw.ContainsKey("pow2") || role == 's' && ch.raw.ContainsKey("abil2"));
            btns[5].hidden = !(role == 'k' && ch.raw.ContainsKey("pow3") || role == 's' && ch.raw.ContainsKey("abil3"));
            btns[3].hidden = role == 's' && ch.noItems;
        }
        void UpdateButtons()
        {
            void Set(int i, string label, float cd, bool off, bool hot, int count = 0) { var b = btns[i]; b.label = label; b.cd = clamp(cd, 0, 1); b.off = off; b.hot = hot; b.count = count; }
            if (G.role == 's')
            {
                var Y = (Surv)G.you; var c = Y.ctx; string l1 = c != null ? c.label : "Действие"; if (Y.state == "hidden") l1 = "Выйти"; if (Y.state == "carried") l1 = "Вырваться!"; if (Y.act != null) l1 = Y.act.type == "brace" ? "Держу дверь!" : "Держи…";
                Set(0, l1, 0, c == null && Y.state == "normal" && Y.act == null, c != null || Y.state == "carried");
                Set(1, Y.exhausted ? "Устал" : "Бег", Y.exhausted ? 1 - Y.stamina / 0.4f : 0, Y.exhausted, IN.B("run"));
                var chn = Y.chan; Set(2, chn != null && chn.type == "cross" ? "Ставлю…" : Y.ch.abil.name, Y.abCd / Y.ch.abil.cd, Y.abCd > 0 || chn != null, Y.abCd <= 0 && Y.state == "normal" && chn == null);
                Set(3, Y.item != null ? DB.ITEMS[Y.item.type].name : "Пусто", 0, Y.item == null, false, Y.item != null ? Y.item.uses : 0);
            }
            else
            {
                var Y = (Killer)G.you; var c = Y.ctx;
                Set(0, "Удар", Y.atkCd / 1.6f, Y.atkCd > 0 || Y.carry != null, false);
                Set(1, "Рывок", Y.lungeCd / 3.5f, Y.lungeCd > 0 || Y.carry != null, false);
                Set(2, Y.ch.pow.name, Y.powCd / Y.ch.pow.cd, Y.powCd > 0, Y.powCd <= 0);
                Set(3, c != null ? c.label : "Действие", 0, c == null || c.type == "none", c != null && c.type != "none");
            }
        }
        void DrawButtons(Cv c)
        {
            foreach (var b in btns)
            {
                if (b.hidden) continue; float x = b.X, y = b.Y, r = b.r;
                c.globalAlpha = b.off ? 0.55f : 1;
                var g = c.createRadialGradient(x - r * 0.2f, y - r * 0.4f, 0, x, y, r);
                if (b.id == "b1") { g.addColorStop(0, "rgba(200,60,70,.85)"); g.addColorStop(1, "rgba(80,10,20,.85)"); } else { g.addColorStop(0, "rgba(74,18,34,.85)"); g.addColorStop(1, "rgba(34,6,15,.85)"); }
                c.fillCol = g; c.beginPath(); c.arc(x, y, r, 0, TAU); c.fill();
                if (b.cd > 0) { c.fillCol = "rgba(0,0,0,.55)"; c.beginPath(); c.moveTo(x, y); c.arc(x, y, r, -Mathf.PI / 2, -Mathf.PI / 2 + TAU * b.cd); c.closePath(); c.fill(); }
                c.strokeCol = b.hot ? "#ffd23a" : "#b8323f"; c.lineWidth = b.hot ? 3 : 2; c.beginPath(); c.arc(x, y, r, 0, TAU); c.stroke();
                if (b.down) { c.fillCol = "rgba(255,255,255,.12)"; c.beginPath(); c.arc(x, y, r, 0, TAU); c.fill(); }
                c.fillCol = "#ffe9c9"; c.textAlign = "center"; c.textBaseline = "middle"; c.font = "bold " + (b.r > 35 ? 11 : 9.5f) + "px sans-serif";
                WrapText(c, b.label.ToUpperInvariant(), x, y + 2, r * 1.7f);
                if (b.count > 0) { c.fillCol = "#ffd23a"; c.beginPath(); c.arc(x + r * 0.7f, y - r * 0.7f, 8, 0, TAU); c.fill(); c.fillCol = "#000"; c.font = "bold 10px sans-serif"; c.fillText("" + b.count, x + r * 0.7f, y - r * 0.7f + 0.5f); }
                c.globalAlpha = 1;
            }
            c.textBaseline = "alphabetic";
            // joystick (#joy / #joyk)
            float jx = joyId >= 0 ? joyX : 70, jy = joyId >= 0 ? joyY : Dr.H - 80; c.globalAlpha = joyId >= 0 ? 1 : 0.55f;
            c.fillCol = "rgba(255,255,255,.05)"; c.beginPath(); c.arc(jx, jy, 60, 0, TAU); c.fill(); c.strokeCol = "rgba(255,255,255,.22)"; c.lineWidth = 2; c.stroke();
            var kg = c.createRadialGradient(jx + joyDX - 5, jy + joyDY - 8, 0, jx + joyDX, jy + joyDY, 26); kg.addColorStop(0, "rgba(255,255,255,.55)"); kg.addColorStop(1, "rgba(160,160,180,.25)");
            c.fillCol = kg; c.beginPath(); c.arc(jx + joyDX, jy + joyDY, 26, 0, TAU); c.fill(); c.strokeCol = "rgba(255,255,255,.4)"; c.stroke(); c.globalAlpha = 1;
        }
        static void WrapText(Cv c, string t, float x, float y, float maxW)
        {
            if (c.measureText(t) <= maxW || !t.Contains(" ")) { c.fillText(t, x, y); return; }
            int sp = t.LastIndexOf(' ', t.Length / 2 + 2); if (sp < 0) sp = t.IndexOf(' '); c.fillText(t.Substring(0, sp), x, y - 6); c.fillText(t.Substring(sp + 1), x, y + 6);
        }

        // ---------- input ----------
        int joyId = -1; float joyX, joyY, joyDX, joyDY;
        static readonly Dictionary<KeyCode, string> KS = new Dictionary<KeyCode, string> { { KeyCode.LeftShift, "run" }, { KeyCode.RightShift, "run" }, { KeyCode.E, "act" }, { KeyCode.Q, "abl" }, { KeyCode.R, "abl2" }, { KeyCode.T, "abl3" }, { KeyCode.Space, "item" }, { KeyCode.F, "item" }, { KeyCode.Return, "act" } };
        static readonly Dictionary<KeyCode, string> KK = new Dictionary<KeyCode, string> { { KeyCode.Space, "atk" }, { KeyCode.J, "atk" }, { KeyCode.LeftShift, "lunge" }, { KeyCode.RightShift, "lunge" }, { KeyCode.Q, "pow" }, { KeyCode.E, "act" }, { KeyCode.F, "act" }, { KeyCode.Return, "act" }, { KeyCode.R, "pow2" }, { KeyCode.T, "pow3" } };
        readonly HashSet<string> keyBtn = new HashSet<string>();
        void PollInput()
        {
            float dpr = UI.DPR;
            var map = G.role == 's' ? KS : KK; keyBtn.Clear();
            foreach (var kv in map) { if (Input.GetKey(kv.Key)) keyBtn.Add(kv.Value); if (Input.GetKeyDown(kv.Key)) IN.pressed.Add(kv.Value); }
            IN.kx = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
            IN.ky = (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0) - (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0);
            // pointers
            var pts = new List<(int id, Vector2 p, TouchPhase ph)>();
            if (Input.touchSupported && Input.touchCount > 0) foreach (var t in Input.touches) pts.Add((t.fingerId, new Vector2(t.position.x / dpr, (Screen.height - t.position.y) / dpr), t.phase));
            else if (Input.mousePresent) { var p = new Vector2(Input.mousePosition.x / dpr, (Screen.height - Input.mousePosition.y) / dpr); if (Input.GetMouseButtonDown(0)) pts.Add((99, p, TouchPhase.Began)); else if (Input.GetMouseButton(0)) pts.Add((99, p, TouchPhase.Moved)); else if (Input.GetMouseButtonUp(0)) pts.Add((99, p, TouchPhase.Ended)); }
            foreach (var (id, p, ph) in pts)
            {
                if (Minigame.MG != null) { if (ph == TouchPhase.Began) Minigame.MG.Down(p.x, p.y, id); else if (ph == TouchPhase.Moved || ph == TouchPhase.Stationary) Minigame.MG.Move(p.x, p.y, id); else Minigame.MG.Up(p.x, p.y, id); continue; }
                if (ph == TouchPhase.Began)
                {
                    var b = btns.FirstOrDefault(q => !q.hidden && dxy(p.x, p.y, q.X, q.Y) < q.r + 6);
                    if (b != null) { b.ptr.Add(id); b.down = true; if (b.name != "none") IN.pressed.Add(b.name); AU.init(); }
                    else if (p.x < Dr.W * 0.48f && joyId < 0) { joyId = id; joyX = p.x; joyY = p.y; joyDX = joyDY = 0; }
                }
                else if (ph == TouchPhase.Moved || ph == TouchPhase.Stationary)
                {
                    if (id == joyId) { const float R = 48; float dx = p.x - joyX, dy = p.y - joyY; float d = hypot(dx, dy); if (d > R) { dx = dx / d * R; dy = dy / d * R; } joyDX = dx; joyDY = dy; float sens = Save.Set("sens", 1); float mx = dx / R * sens * 1.15f, my = dy / R * sens * 1.15f; float m = hypot(mx, my); if (m > 1) { mx /= m; my /= m; } if (m < 0.12f) { mx = 0; my = 0; } IN.mx = mx; IN.my = my; }
                }
                else
                {
                    if (id == joyId) { joyId = -1; IN.mx = IN.my = 0; joyDX = joyDY = 0; }
                    foreach (var b in btns) if (b.ptr.Remove(id) && b.ptr.Count == 0) b.down = false;
                }
            }
            IN.btn.Clear(); foreach (var k in keyBtn) IN.btn.Add(k); foreach (var b in btns) if (b.down && b.name != "none") IN.btn.Add(b.name);
        }

        // ---------- frame ----------
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && Application.platform != RuntimePlatform.Android) { }
            Dr.Resize(Screen.width / UI.DPR, Screen.height / UI.DPR);
            if (mode == "game" && G != null)
            {
                if (!auto) PollInput();
                float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f) * speed; acc += dt; int n = 0;
                while (acc >= STEP && n < 8 * Mathf.CeilToInt(speed)) { G.Tick(STEP * G.timeScale); IN.pressed.Clear(); acc -= STEP; n++; }
                if (Minigame.MG != null) Minigame.Update(dt);
                UpdateButtons();
                var V = Dr.Prepare(dt);
                dark = Dark.Build(G, V, Dr.vis, Dr.camX, Dr.camY, Dr.x0, Dr.y0, Dr.vw, Dr.vh, Screen.width, Screen.height);
                if (G.over && auto && maxFrames == 0) { Debug.Log("WW_AUTO round over win=" + G.resultWin + " t=" + G.t); Application.Quit(); }
            }
            view?.MarkDirtyRepaint();
            frame++;
            if (shotDir != null && shotEvery > 0 && frame % shotEvery == 0) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shotDir, "f" + frame.ToString("00000") + ".png"));
            if (maxFrames > 0 && frame >= maxFrames) { Debug.Log("WW_AUTO done frames=" + frame + " t=" + (G != null ? G.t : 0) + " over=" + (G != null && G.over)); Application.Quit(); }
        }
        void Draw(MeshGenerationContext m)
        {
            float dpr = UI.DPR; cv.Begin(m, dpr);
            if (mode == "game" && G != null && dark != null)
            {
                Dr.renderGame(cv, dark);
                cv.setTransform(1, 0, 0, 1, 0, 0);
                if (Minigame.MG != null) Minigame.MG.Render(cv, Time.realtimeSinceStartup); else if (!auto) DrawButtons(cv);
                if (UI.toastText != null && Time.unscaledTime < UI.toastUntil) { cv.font = "bold 14px sans-serif"; cv.textAlign = "center"; cv.textBaseline = "middle"; float w = cv.measureText(UI.toastText) + 28; cv.fillCol = "rgba(0,0,0,.75)"; cv.beginPath(); cv.rrect(Dr.W / 2 - w / 2, Dr.H * 0.3f - 16, w, 32, 10); cv.fill(); cv.fillCol = "#ffe9c9"; cv.fillText(UI.toastText, Dr.W / 2, Dr.H * 0.3f); cv.textBaseline = "alphabetic"; }
            }
        }
    }
}
