// Windup Wonderland (Unity): player loop. Boots the natively compiled game (Assets/Scripts/Gen, runtime WWJS), pumps input, renders the Skia layers
// (game canvas + DOM/UI layer) and composites them with the GPU.
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using WWJS;
using SkiaSharp;
using UnityEngine;
using UnityEngine.Networking;

namespace WW
{
    public class Boot : MonoBehaviour
    {
        public static Boot I; public static bool ForceTouch;
        static V G(string n) => Realm.Global.Get(PK.Of(n));
        static V CallG(string n, params V[] a) { try { return R.CallA(G(n), V.Undef, a); } finally { Realm.RunMicrotasks(); } }
        static void jsInput(string j) => CallG("__input", j);
        static bool jsBack() => R.T(CallG("__back"));
        static string jsFrame() => R.ToStr(CallG("__frame"));
        static string jsEval(string src) => R.ToStr(CallG("__evalJSON", src));
        bool booted, reloadReq; float dpr = 1; int lastW, lastH; Rect lastSafe;
        Material mat;
        readonly Layer game = new Layer(), ui = new Layer(), world = new Layer();
        readonly List<string> evq = new List<string>();
        string[] args;
        int evalPort = -1; double fixedFps = 0; long frameNo;
        public static double FrameMs, JsMs, UploadMs, SkMs, MeasMs; public static int MeasN; double fpsAcc; int fpsN; public static double Fps;
        bool audioCallbacks; double lastAudioPump;

        class Layer { public Texture2D tex; public RenderTexture rt; public SKSurface rts; public int cid, ver = -1, lastCid = -1; public Rect rect; public bool visible; public Texture Tex => (Texture)rt ?? tex; }

        // ----------------------------------------------------------- startup
        void Awake()
        {
            I = this; args = Environment.GetCommandLineArgs();
            Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Input.multiTouchEnabled = true; Input.simulateMouseWithTouches = false;
            if (Application.isMobilePlatform) { Screen.fullScreen = true; Screen.orientation = ScreenOrientation.AutoRotation; Screen.autorotateToPortrait = false; Screen.autorotateToPortraitUpsideDown = false; Screen.autorotateToLandscapeLeft = true; Screen.autorotateToLandscapeRight = true; }
            evalPort = ArgInt("-evalport", -1);
            fixedFps = ArgDouble("-fixedfps", 0);
            ForceTouch = Has("-touch");
            Host.TestMode = Has("-test");
            var sh = Resources.Load<Shader>("WWComposite"); mat = new Material(sh);
            var cam = Camera.main; if (cam != null) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(8, 4, 10, 255); }
            BuildOverlay();
            WW.Gfx.GfxWorld.Enabled = !Has("-nogfx"); WW.Gfx.GfxWorld.Art = Arg("-gfxart") ?? WW.Gfx.GfxWorld.DiscoverArt(); WW.Gfx.GfxWorld.Maps = Arg("-gfxmaps") ?? "pizza,castle,park,winslow,aqua,anime"; WW.Gfx.GfxQuality.Parse(Arg("-gfxq"));
            WW.Gfx.GfxWorld.Create(cam);
            WWAudio.Rate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
            var al = FindObjectOfType<AudioListener>(); if (al == null) (cam != null ? cam.gameObject : gameObject).AddComponent<AudioListener>();
            var tap = (cam != null ? cam.gameObject : gameObject).AddComponent<AudioTap>();
            if (!Has("-cpu")) Gpu.TryInit();
            GcPrewarm(ArgInt("-gcprewarm", 0)); // off by default: measured no gain without a held ballast
            if (evalPort > 0) StartEvalServer(evalPort);
            Debug.Log("WW_START unity=" + Application.unityVersion + " platform=" + Application.platform + " screen=" + Screen.width + "x" + Screen.height + " dpi=" + Screen.dpi + " audioRate=" + WWAudio.Rate + " skia=" + Gpu.Info + " threading=" + SystemInfo.renderingThreadingMode);
        }
        // Boehm GC (Mono & IL2CPP) collects whenever allocation since the last GC exceeds a fraction of the heap; the
        // compiled JS allocates a lot per frame, so a small heap means a collection every few frames (profiled: ~half the
        // frame in GC_mark). Growing the heap once at boot makes collections rarer. Pure engine tuning, no game logic.
        static byte[][] ballast;
        void GcPrewarm(int mb)
        {
            if (mb <= 0) return;
            var t = System.Diagnostics.Stopwatch.StartNew();
            var hold = new byte[mb][];
            for (int i = 0; i < mb; i++) hold[i] = new byte[1 << 20];
            if (Has("-gcballast")) ballast = hold; hold = null; GC.Collect();
            Debug.Log("WW_GC prewarm " + mb + "MB in " + t.ElapsedMilliseconds + "ms total=" + (GC.GetTotalMemory(false) >> 20) + "MB");
        }
        void OnDestroy() { Host.StoreFlush(true); Lan.Shutdown(); }
        bool Has(string a) => Array.IndexOf(args, a) >= 0;
        string Arg(string a) { int i = Array.IndexOf(args, a); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        int ArgInt(string a, int d) => int.TryParse(Arg(a), out var v) ? v : d;
        double ArgDouble(string a, double d) => double.TryParse(Arg(a), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d;

        IEnumerator Start()
        {
            // 1. game files
            string src = Path.Combine(Application.streamingAssetsPath, "ww");
            if (Application.platform == RuntimePlatform.Android) { yield return ExtractAndroid(src); }
            else Host.Root = Arg("-root") ?? src;
            Host.StorePath = Path.Combine(Arg("-datadir") ?? Application.persistentDataPath, "ww_localstorage.json");
            Directory.CreateDirectory(Path.GetDirectoryName(Host.StorePath));
            if (Has("-freshsave") && File.Exists(Host.StorePath)) File.Delete(Host.StorePath);
            WWAudio.Loader = Host.ReadBytes; Fonts.Loader = Host.ReadBytes;
            // 2. one-time migration of the 4.x WebView save on Android (same package id → same app data dir)
            if (Application.platform == RuntimePlatform.Android) yield return Migration.Run();
            Gpu.Begin(); try { BootJs(); } finally { Gpu.End(); }
        }

        IEnumerator ExtractAndroid(string src)
        {
            string dst = Path.Combine(Application.persistentDataPath, "ww_assets");
            var mreq = UnityWebRequest.Get(src + "/manifest.txt"); yield return mreq.SendWebRequest();
            string manifest = mreq.result == UnityWebRequest.Result.Success ? mreq.downloadHandler.text : "";
            string stamp = Path.Combine(dst, ".manifest");
            if (manifest.Length > 0 && (!File.Exists(stamp) || File.ReadAllText(stamp) != manifest))
            {
                Debug.Log("WW_EXTRACT start");
                foreach (var line in manifest.Split('\n'))
                {
                    var rel = line.Split('\t')[0].Trim(); if (rel.Length == 0) continue;
                    var r = UnityWebRequest.Get(src + "/" + rel); yield return r.SendWebRequest();
                    if (r.result != UnityWebRequest.Result.Success) { Debug.LogError("WW_EXTRACT failed " + rel + " " + r.error); continue; }
                    var outp = Path.Combine(dst, rel); Directory.CreateDirectory(Path.GetDirectoryName(outp)); File.WriteAllBytes(outp, r.downloadHandler.data);
                }
                File.WriteAllText(stamp, manifest); Debug.Log("WW_EXTRACT done");
            }
            Host.Root = dst;
        }

        void BootJs()
        {
            var t0 = Time.realtimeSinceStartupAsDouble;
            try
            {
                Realm.Init();
                Realm.G("__WWHost", HostJs.Create());
                Realm.G("__gfxWant", WW.Gfx.GfxWorld.Enabled ? V.True : V.False); Realm.G("__gfxArt", WW.Gfx.GfxWorld.Art); Realm.G("__gfxMaps", WW.Gfx.GfxWorld.Maps);
                Realm.EvalHook = NativeEval.Eval;
                Realm.UnhandledRejection = m => Host.Log(2, "Uncaught (in promise) " + m);
                var html = Host.ReadFile("index.html");
                if (html == null) { Debug.LogError("WW_BOOT missing game files in " + Host.Root); return; }
                WWGen.Scripts.Run_S_platform(); Realm.RunMicrotasks();
                SendResize(true);
                CallG("__boot", html, "file:///android_asset/index.html", Host.TestMode);
                WWGen.Scripts.Run_S_game(); Realm.RunMicrotasks();
                if (Host.TestMode) { WWGen.Scripts.Run_S_testkit(); Realm.RunMicrotasks(); }
                CallG("__bootDone");
                booted = true;
                Debug.Log("WW_BOOT ok in " + ((Time.realtimeSinceStartupAsDouble - t0) * 1000).ToString("0") + "ms root=" + Host.Root);
            }
            catch (Exception e) { Debug.LogError("WW_BOOT_FAIL " + NativeEval.Describe(e)); }
        }

        // The game never reloads the page (location.reload is unused by the game); a reload request is only logged.
        public void RequestReload() { Debug.LogWarning("WW_RELOAD ignored in the native build"); }

        // ----------------------------------------------------------- per frame
        void Update()
        {
            Gpu.Begin();
            try { UpdateInner(); } finally { Gpu.End(); }
        }
        void UpdateInner()
        {
            ProcessEvalQueue();
            if (!booted) return;
            var t0 = Time.realtimeSinceStartupAsDouble;
            frameNo++;
            if (fixedFps > 0) { Host.ClockOverrideMs = frameNo * 1000.0 / fixedFps; }
            // audio clock fallback when no device delivers callbacks (headless runs)
            double now = Time.realtimeSinceStartupAsDouble;
            if (!AudioTap.Active) { double dt = fixedFps > 0 ? 1.0 / fixedFps : Math.Min(0.25, now - lastAudioPump); if (lastAudioPump > 0 || fixedFps > 0) WWAudio.PumpSilent(dt); }
            lastAudioPump = now;
            try
            {
                SendResize(false);
                CollectInput();
                if (evq.Count > 0) { var j = "[" + string.Join(",", evq) + "]"; evq.Clear(); jsInput(j); }
                if (Application.platform == RuntimePlatform.Android && Input.GetKeyDown(KeyCode.Escape)) { if (!jsBack()) { Host.StoreFlush(true); Application.Quit(); } }
                var t1 = Time.realtimeSinceStartupAsDouble;
                Host.ExecMs = 0; Host.MeasureMs = 0; Host.MeasureN = 0; Host.ExecN = 0;
                FinN += Realm.RunFinalizers();   // FinalizationRegistry cleanups (frees native canvases of collected <canvas> elements)
                var info = jsFrame();
                SkMs = Host.ExecMs; MeasMs = Host.MeasureMs; MeasN = Host.MeasureN;
                JsMs = (Time.realtimeSinceStartupAsDouble - t1) * 1000;
                var p = info.Split(',');
                game.cid = int.Parse(p[0]); game.rect = new Rect(F(p[1]), F(p[2]), F(p[3]), F(p[4])); ui.cid = int.Parse(p[5]); game.visible = p[7] == "1";
                ui.visible = true; ui.rect = new Rect(0, 0, Screen.width / dpr, Screen.height / dpr);
                var t2 = Time.realtimeSinceStartupAsDouble;
                if (game.visible) Upload(game); Upload(ui);
                var gw = WW.Gfx.GfxWorld.I;
                if (gw != null)
                {
                    gw.GameRectPx = new Rect(game.rect.x * dpr, game.rect.y * dpr, game.rect.width * dpr, game.rect.height * dpr);
                    int wc = game.visible ? gw.Poll() : 0;
                    if (wc > 0) { world.cid = wc; world.visible = true; Upload(world); gw.SetWorldTexture(world.visible ? world.Tex : null); } else gw.SetWorldTexture(null);
                }
                UploadMs = (Time.realtimeSinceStartupAsDouble - t2) * 1000;
            }
            catch (Exception e) { Debug.LogError("WW_FRAME_FAIL " + NativeEval.Describe(e)); }
            Host.StoreFlush(false);
            FrameMs = (Time.realtimeSinceStartupAsDouble - t0) * 1000;
            { double dt = Time.unscaledDeltaTime * 1000; wN++; wSum += dt; if (dt > wMax) wMax = dt; if (dt > 50) wSlow++; }
            fpsAcc += Time.unscaledDeltaTime; fpsN++; if (fpsAcc >= 1) { Fps = fpsN / fpsAcc; fpsAcc = 0; fpsN = 0; }
        }
        public static int FinN; static double wSum, wMax; static int wN, wSlow;
        static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

        void Upload(Layer L)
        {
            var c = SkiaExec.Get(L.cid); if (c == null || c.surf == null) { L.visible = false; return; }
            if (L.lastCid != L.cid) { L.lastCid = L.cid; L.ver = -1; }
            if (c.gpu) { UploadGpu(L, c); return; }
            if (L.rt != null) { L.rts?.Dispose(); L.rts = null; L.rt.Release(); Destroy(L.rt); L.rt = null; }
            if (L.tex == null || L.tex.width != c.w || L.tex.height != c.h)
            {
                if (L.tex != null) Destroy(L.tex);
                L.tex = new Texture2D(c.w, c.h, TextureFormat.RGBA32, false, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 0 };
                L.ver = -1;
            }
            if (c.ver == L.ver) return;
            L.ver = c.ver;
            c.surf.Canvas.Flush();
            var pm = c.surf.PeekPixels(); if (pm == null) return;
            L.tex.LoadRawTextureData(pm.GetPixels(), c.w * c.h * 4); L.tex.Apply(false, false);
        }

        void UploadGpu(Layer L, Cv c)
        {
            if (L.tex != null) { Destroy(L.tex); L.tex = null; }
            if (L.rt == null || L.rt.width != c.w || L.rt.height != c.h || L.rts == null)
            {
                L.rts?.Dispose(); L.rts = null; if (L.rt != null) { L.rt.Release(); Destroy(L.rt); }
                L.rt = new RenderTexture(c.w, c.h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, useMipMap = false, autoGenerateMips = false };
                L.rt.Create();
                uint glId = (uint)L.rt.GetNativeTexturePtr().ToInt64();
                var bt = new GRBackendTexture(c.w, c.h, false, new GRGlTextureInfo(0x0DE1, glId, 0x8058));
                L.rts = SKSurface.Create(Gpu.Ctx, bt, GRSurfaceOrigin.TopLeft, SKColorType.Rgba8888);
                if (L.rts == null) Debug.LogError("WW_GPU wrap of layer texture failed " + c.w + "x" + c.h);
                L.ver = -1;
            }
            if (L.rts == null || c.ver == L.ver) return;
            L.ver = c.ver;
            var img = c.Snap(); if (img == null) return;
            var cc = L.rts.Canvas; cc.ResetMatrix();
            using (var p = new SKPaint { BlendMode = SKBlendMode.Src }) cc.DrawImage(img, 0, 0, p);
            cc.Flush();
        }
        // Composite: the two Skia layers are shown by a screen-space overlay canvas (drawn by URP after the world camera and
        // its post-processing), premultiplied blending (WW/Composite). Same placement as the old GL quads.
        UnityEngine.UI.RawImage gameImg, uiImg;
        void BuildOverlay()
        {
            var go = new GameObject("WWOverlay"); DontDestroyOnLoad(go);
            var cvs = go.AddComponent<Canvas>(); cvs.renderMode = RenderMode.ScreenSpaceOverlay; cvs.sortingOrder = 1000; cvs.pixelPerfect = false;
            gameImg = MkImg(go.transform, "game"); uiImg = MkImg(go.transform, "ui");
        }
        UnityEngine.UI.RawImage MkImg(Transform parent, string n)
        {
            var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(parent, false);
            var im = g.AddComponent<UnityEngine.UI.RawImage>(); im.material = mat; im.raycastTarget = false; im.uvRect = new Rect(0, 1, 1, -1);
            var rt = im.rectTransform; rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1); im.enabled = false;
            return im;
        }
        void PlaceImg(UnityEngine.UI.RawImage im, Layer L, bool show)
        {
            show = show && L.Tex != null; if (im.enabled != show) im.enabled = show; if (!show) return;
            if (im.texture != L.Tex) im.texture = L.Tex;
            var rt = im.rectTransform; var c = im.canvas; float k = c != null && c.scaleFactor > 0 ? 1f / c.scaleFactor : 1f;
            rt.anchoredPosition = new Vector2(L.rect.x * dpr * k, -L.rect.y * dpr * k); rt.sizeDelta = new Vector2(L.rect.width * dpr * k, L.rect.height * dpr * k);
        }
        void LateUpdate()
        {
            if (gameImg == null) return;
            PlaceImg(gameImg, game, booted && game.visible && !WW.Gfx.GfxWorld.Dbg.Contains("nogame")); PlaceImg(uiImg, ui, booted && !WW.Gfx.GfxWorld.Dbg.Contains("noui"));
        }

        // ----------------------------------------------------------- viewport
        float ComputeDpr()
        {
            var a = ArgDouble("-dpr", 0); if (a > 0) return (float)a;
            if (Application.isMobilePlatform) { float d = Screen.dpi > 0 ? Screen.dpi / 160f : 2f; return Mathf.Clamp(d, 1f, 4f); }
            return 1f;
        }
        void SendResize(bool force)
        {
            var sa = Screen.safeArea;
            if (!force && Screen.width == lastW && Screen.height == lastH && sa == lastSafe) return;
            lastW = Screen.width; lastH = Screen.height; lastSafe = sa; dpr = ComputeDpr();
            float w = Screen.width / dpr, h = Screen.height / dpr;
            float st = (Screen.height - sa.yMax) / dpr, sb = sa.yMin / dpr, sl = sa.xMin / dpr, sr = (Screen.width - sa.xMax) / dpr;
            var j = string.Format(System.Globalization.CultureInfo.InvariantCulture, "[[\"rs\",{0},{1},{2},{3},{4},{5},{6}]]", w, h, dpr, st, sr, sb, sl);
            jsInput(j);
        }

        // ----------------------------------------------------------- input
        readonly Dictionary<int, Vector2> touchPos = new Dictionary<int, Vector2>();
        Vector2 lastMouse = new Vector2(-1, -1); bool[] mouseDown = new bool[3];
        static string Num(float v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        Vector2 Css(Vector2 p) => new Vector2(p.x / dpr, (Screen.height - p.y) / dpr);
        void CollectInput()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i); var c = Css(t.position); int id = t.fingerId + 10;
                switch (t.phase)
                {
                    case TouchPhase.Began: evq.Add("[\"pd\"," + id + "," + Num(c.x) + "," + Num(c.y) + ",0,0]"); touchPos[id] = c; break;
                    case TouchPhase.Moved: if (!touchPos.TryGetValue(id, out var o) || (o - c).sqrMagnitude > 0.01f) { evq.Add("[\"pm\"," + id + "," + Num(c.x) + "," + Num(c.y) + ",0,0]"); touchPos[id] = c; } break;
                    case TouchPhase.Ended: evq.Add("[\"pu\"," + id + "," + Num(c.x) + "," + Num(c.y) + ",0,0]"); touchPos.Remove(id); break;
                    case TouchPhase.Canceled: evq.Add("[\"pc\"," + id + "]"); touchPos.Remove(id); break;
                }
            }
            if (!Application.isMobilePlatform && Input.mousePresent)
            {
                var m = Css(Input.mousePosition);
                bool moved = (m - lastMouse).sqrMagnitude > 0.01f;
                for (int b = 0; b < 3; b++)
                {
                    if (Input.GetMouseButtonDown(b) && !mouseDown[b]) { mouseDown[b] = true; evq.Add("[\"pd\",1," + Num(m.x) + "," + Num(m.y) + ",1," + (b == 1 ? 2 : b == 2 ? 1 : 0) + "]"); moved = false; }
                }
                if (moved) evq.Add("[\"pm\",1," + Num(m.x) + "," + Num(m.y) + ",1,0]");
                for (int b = 0; b < 3; b++) if (Input.GetMouseButtonUp(b) && mouseDown[b]) { mouseDown[b] = false; evq.Add("[\"pu\",1," + Num(m.x) + "," + Num(m.y) + ",1," + (b == 1 ? 2 : b == 2 ? 1 : 0) + "]"); }
                lastMouse = m;
                var sd = Input.mouseScrollDelta; if (sd.sqrMagnitude > 0) evq.Add("[\"wh\"," + Num(m.x) + "," + Num(m.y) + "," + Num(-sd.x * 100) + "," + Num(-sd.y * 100) + "]");
            }
            Keys();
            Keyboard();
        }

        static readonly (KeyCode k, string key, string code)[] keyMap = BuildKeys();
        static (KeyCode, string, string)[] BuildKeys()
        {
            var l = new List<(KeyCode, string, string)>();
            for (char c = 'a'; c <= 'z'; c++) l.Add(((KeyCode)c, c.ToString(), "Key" + char.ToUpperInvariant(c)));
            for (int d = 0; d <= 9; d++) l.Add((KeyCode.Alpha0 + d, d.ToString(), "Digit" + d));
            l.Add((KeyCode.Space, " ", "Space")); l.Add((KeyCode.Return, "Enter", "Enter")); l.Add((KeyCode.KeypadEnter, "Enter", "NumpadEnter"));
            l.Add((KeyCode.Escape, "Escape", "Escape")); l.Add((KeyCode.Backspace, "Backspace", "Backspace")); l.Add((KeyCode.Tab, "Tab", "Tab"));
            l.Add((KeyCode.LeftShift, "Shift", "ShiftLeft")); l.Add((KeyCode.RightShift, "Shift", "ShiftRight")); l.Add((KeyCode.LeftControl, "Control", "ControlLeft")); l.Add((KeyCode.RightControl, "Control", "ControlRight"));
            l.Add((KeyCode.LeftAlt, "Alt", "AltLeft")); l.Add((KeyCode.UpArrow, "ArrowUp", "ArrowUp")); l.Add((KeyCode.DownArrow, "ArrowDown", "ArrowDown")); l.Add((KeyCode.LeftArrow, "ArrowLeft", "ArrowLeft")); l.Add((KeyCode.RightArrow, "ArrowRight", "ArrowRight"));
            for (int f = 1; f <= 12; f++) l.Add((KeyCode.F1 + f - 1, "F" + f, "F" + f));
            l.Add((KeyCode.Minus, "-", "Minus")); l.Add((KeyCode.Equals, "=", "Equal")); l.Add((KeyCode.Comma, ",", "Comma")); l.Add((KeyCode.Period, ".", "Period")); l.Add((KeyCode.Slash, "/", "Slash"));
            return l.ToArray();
        }
        string Mods() => "{\"sh\":" + (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 1 : 0) + ",\"ct\":" + (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) ? 1 : 0) + ",\"al\":" + (Input.GetKey(KeyCode.LeftAlt) ? 1 : 0) + "}";
        void Keys()
        {
            if (Application.platform == RuntimePlatform.Android) return; // back button handled separately; soft keyboard via TouchScreenKeyboard
            bool text = Host.KeyboardWanted; string mods = null;
            foreach (var (k, key, code) in keyMap)
            {
                bool printable = key.Length == 1;
                if (text && printable) continue; // typed characters come from inputString below
                string kk = key; if (printable && char.IsLetter(kk[0]) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))) kk = kk.ToUpperInvariant();
                if (Input.GetKeyDown(k)) { mods = mods ?? Mods(); var sb = new StringBuilder("[\"kd\","); Host.Q(sb, kk); sb.Append(','); Host.Q(sb, code); sb.Append(",0,").Append(mods).Append(']'); evq.Add(sb.ToString()); }
                if (Input.GetKeyUp(k)) { mods = mods ?? Mods(); var sb = new StringBuilder("[\"ku\","); Host.Q(sb, kk); sb.Append(','); Host.Q(sb, code); sb.Append(",0,").Append(mods).Append(']'); evq.Add(sb.ToString()); }
            }
            if (text)
            {
                foreach (var ch in Input.inputString)
                {
                    if (ch == '\b' || ch == '\n' || ch == '\r' || ch < 0x20) continue;
                    var sb = new StringBuilder("[\"kd\","); Host.Q(sb, ch.ToString()); sb.Append(",\"\",0,{}]"); evq.Add(sb.ToString());
                    sb = new StringBuilder("[\"ku\","); Host.Q(sb, ch.ToString()); sb.Append(",\"\",0,{}]"); evq.Add(sb.ToString());
                }
            }
        }
        TouchScreenKeyboard kb; string kbLast;
        public void OpenKeyboard()
        {
            if (!TouchScreenKeyboard.isSupported) return;
            TouchScreenKeyboard.hideInput = false;
            kb = TouchScreenKeyboard.Open(Host.KeyboardValue, TouchScreenKeyboardType.Default, false, false, false, false, Host.KeyboardPlaceholder, Host.KeyboardMax > 0 ? Host.KeyboardMax : 0);
            kbLast = Host.KeyboardValue;
        }
        public void CloseKeyboard() { if (kb != null) { kb.active = false; kb = null; } }
        void Keyboard()
        {
            if (kb == null) return;
            if (kb.text != kbLast) { kbLast = kb.text; var sb = new StringBuilder("[\"tx\","); Host.Q(sb, kbLast ?? ""); sb.Append(']'); evq.Add(sb.ToString()); }
            if (kb.status == TouchScreenKeyboard.Status.Done) { evq.Add("[\"te\"]"); kb = null; }
            else if (kb.status == TouchScreenKeyboard.Status.Canceled || kb.status == TouchScreenKeyboard.Status.LostFocus) { evq.Add("[\"tc\"]"); kb = null; }
        }

        // ----------------------------------------------------------- lifecycle
        void OnApplicationPause(bool paused)
        {
            Host.StoreFlush(true); WWAudio.Running = !paused;
            if (booted) try { jsInput("[[\"vis\"," + (paused ? 0 : 1) + "]]"); } catch (Exception) { }
        }
        void OnApplicationFocus(bool f) { if (!f) Host.StoreFlush(true); }
        void OnApplicationQuit() { Host.StoreFlush(true); Lan.Shutdown(); }

        // ----------------------------------------------------------- automation (tests only, enabled by -evalport)
        sealed class Req { public string cmd; public string reply; public ManualResetEventSlim done = new ManualResetEventSlim(); public int waitFrames; }
        readonly ConcurrentQueue<Req> reqs = new ConcurrentQueue<Req>(); readonly List<Req> waiting = new List<Req>();
        void StartEvalServer(int port)
        {
            var l = new TcpListener(IPAddress.Loopback, port); l.Start(); Debug.Log("WW_EVAL listening on " + port);
            var t = new Thread(() =>
            {
                while (true)
                {
                    TcpClient c; try { c = l.AcceptTcpClient(); } catch (Exception) { return; }
                    new Thread(() =>
                    {
                        try
                        {
                            using (c) using (var s = c.GetStream()) using (var rd = new StreamReader(s, new UTF8Encoding(false))) using (var wr = new StreamWriter(s, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" })
                            {
                                string line;
                                while ((line = rd.ReadLine()) != null)
                                {
                                    var r = new Req { cmd = line }; reqs.Enqueue(r); r.done.Wait();
                                    wr.WriteLine(r.reply.Replace("\n", "\\n"));
                                }
                            }
                        }
                        catch (Exception) { }
                    }) { IsBackground = true }.Start();
                }
            }) { IsBackground = true }; t.Start();
        }
        void ProcessEvalQueue()
        {
            for (int i = waiting.Count - 1; i >= 0; i--) { var w = waiting[i]; if (--w.waitFrames <= 0) { waiting.RemoveAt(i); w.reply = Stats(); w.done.Set(); } }
            while (reqs.TryDequeue(out var r))
            {
                try
                {
                    int sp = r.cmd.IndexOf(' '); string op = sp < 0 ? r.cmd : r.cmd.Substring(0, sp), arg = sp < 0 ? "" : r.cmd.Substring(sp + 1);
                    switch (op)
                    {
                        case "eval": r.reply = booted ? jsEval(arg) : "{\"ok\":false,\"err\":\"not booted\"}"; break;
                        case "input": evq.Add(arg.Trim().TrimStart('[').TrimEnd(']').Length == 0 ? "" : arg.Trim().Substring(1, arg.Trim().Length - 2)); evq.RemoveAll(string.IsNullOrEmpty); r.reply = "{\"ok\":true}"; break;
                        case "wait": r.waitFrames = Math.Max(1, int.Parse(arg)); waiting.Add(r); continue;
                        case "stats": r.reply = Stats(); break;
                        case "skprof": if (arg == "on") { SkiaExec.Prof = true; SkiaExec.ProfDump(); r.reply = "{}"; } else { r.reply = SkiaExec.ProfDump(); if (arg == "off") SkiaExec.Prof = false; } break;
                        case "shot": StartCoroutine(Shot(arg, r)); continue;
                        case "skshot": r.reply = SkShot(arg); break;
                        case "back": r.reply = "{\"ok\":true,\"v\":" + (jsBack() ? "true" : "false") + "}"; break;
                        case "pause": OnApplicationPause(arg == "1"); r.reply = "{\"ok\":true}"; break;
                        case "resize": { var a = arg.Split(' '); Screen.SetResolution(int.Parse(a[0]), int.Parse(a[1]), false); r.reply = "{\"ok\":true}"; break; }
                        case "quit": r.reply = "{\"ok\":true}"; r.done.Set(); Host.StoreFlush(true); Application.Quit(); return;
                        default: r.reply = "{\"ok\":false,\"err\":\"unknown op\"}"; break;
                    }
                }
                catch (Exception e) { r.reply = "{\"ok\":false,\"err\":" + Q(e.ToString()) + "}"; }
                r.done.Set();
            }
        }
        static string Q(string s) { var sb = new StringBuilder(); Host.Q(sb, s); return sb.ToString(); }
        string Stats() => string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "{{\"ok\":true,\"fps\":{0:0.0},\"frameMs\":{1:0.00},\"jsMs\":{2:0.00},\"uploadMs\":{3:0.00},\"errors\":{4},\"warns\":{5},\"frame\":{6},\"screen\":\"{7}x{8}\",\"dpr\":{9},\"game\":\"{10}x{11}\",\"ui\":\"{12}x{13}\",\"audioNodes\":{14},\"mem\":{15},\"skiaMs\":{16:0.00},\"measureMs\":{17:0.00},\"measureN\":{18},\"skia\":\"{19}\",\"canvases\":{20},\"finalized\":{21},\"win\":{22}}}",
            Fps, FrameMs, JsMs, UploadMs, Host.ErrorCount, Host.WarnCount, frameNo, Screen.width, Screen.height, dpr,
            game.Tex ? game.Tex.width : 0, game.Tex ? game.Tex.height : 0, ui.Tex ? ui.Tex.width : 0, ui.Tex ? ui.Tex.height : 0, WWAudio.NodeCount, GC.GetTotalMemory(false) / 1048576, SkMs, MeasMs, MeasN, Gpu.Info, SkiaExec.CanvasCount, FinN, Win());
        // frame-time window since the previous stats call: avg/max dt, frames over 50ms, GC count
        static string Win() { var r = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{{\"n\":{0},\"avgMs\":{1:0.0},\"maxMs\":{2:0.0},\"slow50\":{3},\"gc\":{4}}}", wN, wN > 0 ? wSum / wN : 0, wMax, wSlow, GC.CollectionCount(0)); wN = 0; wSum = 0; wMax = 0; wSlow = 0; return r; }
        IEnumerator Shot(string path, Req r)
        {
            yield return new WaitForEndOfFrame();
            try
            {
                var t = ScreenCapture.CaptureScreenshotAsTexture(); var png = t.EncodeToPNG(); Destroy(t);
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))); File.WriteAllBytes(path, png); r.reply = "{\"ok\":true}";
            }
            catch (Exception e) { r.reply = "{\"ok\":false,\"err\":" + Q(e.Message) + "}"; }
            r.done.Set();
        }
        // CPU composite of the two Skia layers (exactly what the GPU shows, without driver differences)
        string SkShot(string path)
        {
            int W = Screen.width, H = Screen.height;
            using (var surf = SKSurface.Create(new SKImageInfo(W, H, SKColorType.Rgba8888, SKAlphaType.Premul)))
            {
                var c = surf.Canvas; c.Clear(new SKColor(8, 4, 10));
                using (var p = new SKPaint { FilterQuality = SKFilterQuality.Medium })
                {
                    foreach (var L in new[] { game, ui })
                    {
                        if (!L.visible && L == game) continue; var cv = SkiaExec.Get(L.cid); if (cv?.surf == null) continue;
                        using (var img0 = cv.surf.Snapshot()) using (var img = img0.ToRasterImage()) c.DrawImage(img, new SKRect(L.rect.x * dpr, L.rect.y * dpr, (L.rect.x + L.rect.width) * dpr, (L.rect.y + L.rect.height) * dpr), p);
                    }
                }
                using (var img = surf.Snapshot()) using (var d = img.Encode(SKEncodedImageFormat.Png, 100))
                { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))); File.WriteAllBytes(path, d.ToArray()); }
            }
            return "{\"ok\":true}";
        }
    }

    // Receives the audio callback on the listener and renders the WebAudio graph.
    public class AudioTap : MonoBehaviour
    {
        public static volatile bool Active; static double lastCall;
        void OnAudioFilterRead(float[] data, int channels) { Active = true; WWAudio.Render(data, channels); }
    }
}
