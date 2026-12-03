// WW engine graphics: per-frame scene driven by the game state packet (window.__gfx). Read-only towards the game.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using WWJS;
namespace WW.Gfx
{
    public class GfxWorld : MonoBehaviour
    {
        public static GfxWorld I; public static bool Enabled = true; public static string Art = ""; public static string Maps = "pizza,castle,park,winslow,aqua,anime";
        public bool Active { get; private set; }
        public int WorldCid { get; private set; }
        Camera cam; UniversalAdditionalCameraData camData; Volume vol; Vignette vig; FilmGrain grain; Bloom bloom; ColorAdjustments cadj; ChromaticAberration chrom;
        Transform root; GfxMap map; int mapVer = -1; string mapId;
        double[] pk; string[] str = new string[0]; int pn, pi;
        public float cx, cy, sc, cvW, cvH, T; public bool roleK;
        const int EX = 4; float[] expF, expT;
        public GfxLight L; Texture2D expTex; byte[] expBuf, expPrev; Color32[] expPix; Vector2 mainL; float mainR, mainK;
        MeshRenderer worldQuad; Mesh worldMesh; Material worldMat;
        public GfxProps props; public GfxChars chars; public GfxFx fx; GfxWeather weather;

        public static void Create(Camera cam)
        {
            var go = new GameObject("WWGfx"); I = go.AddComponent<GfxWorld>(); I.cam = cam;
            I.camData = cam.GetUniversalAdditionalCameraData(); I.camData.renderPostProcessing = false;
            I.root = new GameObject("world").transform; I.root.SetParent(go.transform, false); I.root.gameObject.SetActive(false);
            I.BuildVolume(); I.L = new GfxLight();
            I.props = new GfxProps(I.root); I.chars = new GfxChars(I.root); I.fx = new GfxFx(I.root); I.fx.Attach(cam); I.weather = new GfxWeather();
            if (!string.IsNullOrEmpty(Art)) I.chars.Preload(Art);
            Debug.Log("WW_GFX create pipeline=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "none") + " art=" + Art + " maps=" + Maps);
        }

        void BuildVolume()
        {
            var vgo = new GameObject("pp"); vgo.transform.SetParent(transform, false);
            vol = vgo.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 1;
            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = p.Add<Bloom>(true); bloom.threshold.Override(0.88f); bloom.intensity.Override(0.38f); bloom.scatter.Override(0.50f); bloom.highQualityFiltering.Override(false);
            vig = p.Add<Vignette>(true); vig.intensity.Override(0.42f); vig.smoothness.Override(0.55f); vig.color.Override(Color.black); vig.rounded.Override(false);
            grain = p.Add<FilmGrain>(true); grain.type.Override(FilmGrainLookup.Medium3); grain.intensity.Override(0.32f); grain.response.Override(0.75f);
            cadj = p.Add<ColorAdjustments>(true); cadj.contrast.Override(8f); cadj.saturation.Override(-14f); cadj.postExposure.Override(0f); cadj.colorFilter.Override(new Color(1f, 0.97f, 0.93f));
            chrom = p.Add<ChromaticAberration>(true); chrom.intensity.Override(0.12f);
            bloom.active = GfxQuality.Bloom; grain.active = GfxQuality.Grain; chrom.active = GfxQuality.Chroma;
            vol.profile = p; vol.enabled = false;
        }
        // ---------------------------------------------------------------- per frame (after the game frame ran)
        // returns the world canvas id when the engine renders this frame's world, 0 otherwise
        public int Poll()
        {
            var g = GfxJs.Global("__gfx");
            bool on = Enabled && g.IsObj && GfxJs.Bool(g, "on");
            if (on) { var w = GfxJs.Get(g, "wcv"); WorldCid = w.IsObj ? (int)GfxJs.Num(w, "_cid") : 0; } else WorldCid = 0;
            if (on != Active) SetActive(on);
            if (!on) return 0;
            int n = (int)GfxJs.Num(g, "n"); pn = GfxJs.Packet(GfxJs.Get(g, "pk"), n, ref pk); str = GfxJs.Strs(GfxJs.Get(g, "str"));
            if (pn < 28) return 0;
            int mv = (int)pk[27];
            if (map == null || mv != mapVer || mapId == null) { RebuildMap(); mapVer = mv; }
            var dv = GfxJs.Global("__gfxDbg"); Dbg = dv.IsUndef ? "" : R.ToStr(dv);
            Apply(g);
            if (Dbg.Length > 0) DebugToggles();
            pendingLight = true;
            return Dbg.Contains("nowc") ? 0 : WorldCid;
        }
        bool pendingLight;
        // the light buffer is drawn outside the Skia GPU section (Skia shares the GL context; Unity's state cache is valid again here)
        public static string DiscoverArt()
        {
            var ta = Resources.LoadAll<TextAsset>("gfx/chars");
            var ids = new List<string>(ta.Length);
            foreach (var t in ta) ids.Add(t.name);
            ids.Sort();
            return string.Join(",", ids);
        }
        // build the map during the killer intro (loadMap sets window.__gfxWarm) so the first gameplay frame is not a hitch
        public void TryWarm()
        {
            if (!Enabled) return;
            var w = GfxJs.Global("__gfxWarm");
            if (w.IsUndef || !(w.IsObj || w.IsStr)) return;
            try
            {
                string id = w.IsStr ? R.ToStr(w) : GfxJs.Str(w, "id");
                int ver = w.IsStr ? mapVer : (int)GfxJs.Num(w, "ver");
                if (string.IsNullOrEmpty(id)) return;
                if (map != null && mapId == id && mapVer == ver) return;
                RebuildMap(); mapVer = ver;
            }
            catch (Exception e) { Debug.LogWarning("WW_GFX warm " + e.Message); }
        }
        void LateUpdate()
        {
            TryWarm();
            if (!Active || !pendingLight) return; pendingLight = false;
            L.Render(cam, mainL, mainR, mainK);
            if (weather != null) weather.Tick(T);
            if (Dbg.Contains("dumplight")) { dumpedL = true; var prev = RenderTexture.active; RenderTexture.active = L.rt; var t2 = new Texture2D(L.rt.width, L.rt.height, TextureFormat.RGBAFloat, false); t2.ReadPixels(new Rect(0, 0, L.rt.width, L.rt.height), 0, 0); t2.Apply(); Debug.Log("WW_GFX px dbg=" + Shader.GetGlobalFloat("_WWLightDbg") + " c=" + t2.GetPixel(L.rt.width / 2, L.rt.height / 2) + " c2=" + t2.GetPixel(L.rt.width / 2 + 20, L.rt.height / 2 + 20) + " c3=" + t2.GetPixel(L.rt.width / 2 - 40, L.rt.height / 2 - 40)); RenderTexture.active = prev;  Debug.Log("WW_GFX dumped light " + L.Dbg() + " " + L.count + " amb=" + L.ambient); }
        }
        void SetActive(bool on)
        {
            Active = on; root.gameObject.SetActive(on); vol.enabled = on; camData.renderPostProcessing = on; if (fx != null) fx.SetOverlay(on);
            if (!on) { cam.orthographicSize = 5; cam.transform.position = new Vector3(0, 0, -10); cam.rect = new Rect(0, 0, 1, 1); if (chars != null) chars.ReleaseSkins(); }
        }
        void RebuildMap()
        {
            if (map != null && map.root != null) Destroy(map.root.gameObject);
            map = GfxMap.Load(GfxJs.Call("__gfxMap")); mapId = map.id;
            if (map.full) { map.Build(root); props.Build(map); }
            fx.Reset(map); weather.Reset(map, root);
            expTex = new Texture2D(map.MW * EX, map.MH * EX, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            expPix = new Color32[map.MW * map.MH * EX * EX]; expF = new float[expPix.Length]; expT = new float[expPix.Length]; expPrev = null;
            L.SetMap(map); L.expTex = expTex;
            Debug.Log("WW_GFX map " + mapId + " " + map.MW + "x" + map.MH + (map.full ? " full" : " fallback"));
        }
        double N() => pk[pi++];
        float F() => (float)pk[pi++];

        public Rect GameRectPx = new Rect(0, 0, Screen.width, Screen.height);
        void Apply(V g)
        {
            pi = 2; cx = F(); cy = F(); sc = F(); cvW = F(); cvH = F(); pi += 2; roleK = N() > 0; T = F(); float br = F(); float outage = F(); bool power = N() > 0; pi += 3;
            float vx = F(), vy = F(), vf = F(), near = F(), len = F(), half = F(); bool vk = N() > 0; bool inj = N() > 0; float shake = F(), red = F(); pi++;
            // camera = the canvas transform of renderGame (same centre incl. shake, same scale)
            cam.orthographic = true; cam.orthographicSize = cvH / sc / 2f; cam.transform.position = new Vector3(cx, -cy, -10);
            var r = GameRectPx; cam.rect = new Rect(r.x / Screen.width, 1 - (r.y + r.height) / Screen.height, r.width / Screen.width, r.height / Screen.height);
            // darkness: base veil as renderDark (brightness setting), killer view tinted red-black
            float bas = Mathf.Clamp(0.975f - (br - 1) * 0.16f, 0.82f, 0.995f);
            L.Begin();
            float amb = (1 - bas) * 1.4f; L.ambient = roleK ? new Color(amb * 1.3f, amb * 0.7f, amb * 0.75f) : new Color(amb * 0.8f, amb * 0.85f, amb * 1.1f);
            float ek = (0.10f + 0.06f * br) * 1.1f;
            // moonlight in outdoor rooms (castle/anime/park): floors and hedges stay readable in the rain, still night
            if (map != null && map.rooms != null)
            {
                bool outdoorLit = false; float ts = map.TS;
                for (int i = 0; i < map.rooms.Length; i++)
                {
                    var rm = map.rooms[i]; if (rm == null || !rm.outdoor) continue;
                    float rx = (rm.x + rm.w * 0.5f) * ts, ry = (rm.y + rm.h * 0.5f) * ts;
                    float rr = Mathf.Sqrt(rm.w * rm.w + rm.h * rm.h) * ts * 0.6f;
                    if (Mathf.Abs(rx - cx) > cvW / sc / 2 + rr || Mathf.Abs(ry - cy) > cvH / sc / 2 + rr) continue;
                    outdoorLit = true;
                    L.Add(rx, ry, rr, roleK ? new Color(0.70f, 0.50f, 0.52f) : new Color(0.55f, 0.62f, 0.78f), 0.30f, 0, -1, 0, 1.15f);
                }
                if (outdoorLit)
                {
                    L.ambient += roleK ? new Color(0.09f, 0.055f, 0.06f) : new Color(0.08f, 0.09f, 0.13f);
                    ek = Mathf.Max(ek * 1.85f, 0.28f);
                }
            }
            L.expColor = roleK ? new Color(1f, 0.75f, 0.75f, ek) : new Color(0.8f, 0.86f, 1f, ek);
            UpdateExplored(g);
            // doors first (they block light)
            int dpos = pi; SkipTo(ref dpos, 3); // lamps, glows, gens precede doors
            { int q = dpos; int nd0 = (int)pk[q++]; for (int i = 0; i < nd0; i++) { int dx = (int)pk[q], dy = (int)pk[q + 1]; bool broken = pk[q + 4] > 0, open = pk[q + 6] > 0; L.SetDoor(dx, dy, !open && !broken); q += 7; } }
            // own vision: cone (flashlight / killer sight) + near circle, real shadows from walls and closed doors
            Color ownCol = vk ? new Color(1f, 0.86f, 0.86f) : new Color(1f, 0.93f, 0.8f);
            L.Add(vx, vy, len, ownCol, 0.92f, vf, half, 1, 1.45f, 0.08f, 12f);
            L.Add(vx, vy, near * 1.25f, vk ? new Color(1f, 0.85f, 0.85f) : new Color(0.95f, 0.92f, 0.88f), 0.48f, 0, -1, 1, 1.7f);
            mainL = new Vector2(vx, -vy); mainR = len; mainK = 1;
            // lamps
            int nl = (int)N(); int lampN = 0;
            for (int i = 0; i < nl; i++)
            {
                float x = F(), y = F(), rr = F(), cur = F(); int colI = (int)N();
                if (cur < 0.03f || lampN >= GfxQuality.MaxLamps || Mathf.Abs(x - cx) > cvW / sc / 2 + rr || Mathf.Abs(y - cy) > cvH / sc / 2 + rr) continue;
                lampN++; L.Add(x, y, rr * 1.05f, Color.Lerp(Color.white, GfxRes.Int(colI), 0.55f), Mathf.Min(0.85f, cur * br * 0.70f), 0, -1, 2, 1.65f);
            }
            int ng = (int)N();
            for (int i = 0; i < ng; i++) { float x = F(), y = F(), rr = F(), ii = F(); L.Add(x, y, rr, props.GlowColor(x, y), ii * 1.4f, 0, -1, 0, 1.8f); }
            // generators (body by props; light: done = strong green, working = small amber)
            int ngen = (int)N();
            for (int i = 0; i < ngen; i++)
            {
                float x = F(), y = F(), tx = F(), ty = F(), prog = F(); bool done = N() > 0, rep = N() > 0;
                props.Gen(i, (int)tx, (int)ty, prog, done, rep, T);
                if (done || rep || prog > 0) L.Add(x, y, done ? 95 : 40, done ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.85f, 0.4f), done ? 0.75f : 0.4f, 0, -1, 2, 1.6f);
            }
            props.GensUsed(ngen);
            int nd = (int)N(); for (int i = 0; i < nd; i++) { float x = F(), y = F(); bool vert = N() > 0; float anim = F(); bool broken = N() > 0; float sinceHit = F(); bool open = N() > 0; props.Door(i, (int)x, (int)y, vert, anim, broken, sinceHit, open, T); }
            props.DoorsUsed(nd);
            int nh = (int)N(); for (int i = 0; i < nh; i++) { bool locker = N() > 0; int tx = (int)N(), ty = (int)N(); bool shk = N() > 0; if (locker) props.Locker(tx, ty, shk, T); }
            int ngt = (int)N(); for (int i = 0; i < ngt; i++) { int tx = (int)N(), ty = (int)N(); float side = F(), anim = F(); bool open = N() > 0; float lx = F(), ly = F(), prog = F(); props.Gate(i, tx, ty, side, anim, open, lx, ly, prog, power, T);
                if (power) L.Add(lx, ly, 130, open ? new Color(0.5f, 1f, 0.6f) : new Color(1f, 0.35f, 0.3f), open ? 0.8f : 0.45f * (0.6f + 0.4f * Mathf.Sin(T * 6)), 0, -1, 2, 1.6f); }
            // characters
            chars.Begin(); fx.BeginSlash();
            int ne = (int)N();
            for (int i = 0; i < ne; i++)
            {
                int kind = (int)N(); string id = S((int)N()); float x = F(), y = F(), face = F();
                if (kind == 0) { int st = (int)N(); bool mv = N() > 0, sp = N() > 0; int hp = (int)N(); float a = F(); bool busy = N() > 0; float burst = F(); pi += 3; bool you = N() > 0; chars.Surv(id, x, y, face, st, mv, sp, hp, a, busy, burst, you, T); }
                else { pi++; bool mv = N() > 0; pi += 2; float a = F(), swing = F(), lunge = F(), wipe = F(), stun = F(); bool you = N() > 0; int cs = (int)N(); int cstr = (int)N(); bool cown = N() > 0; chars.Killer(id, x, y, face, mv, a, swing, lunge, wipe, stun, you, cs >= 0 && cown ? S(cstr) : null, T); if (a > 0.05f) { GfxAttack.Motion(swing, wipe, face, out float ox, out float oy, out float slashK, out float flashK, out float sweep); float ix = x + ox + Mathf.Cos(face) * 16f, iy = y + oy + Mathf.Sin(face) * 16f; fx.Slash(id, ix, iy, face, slashK, flashK, sweep); if (flashK > 0.05f) L.Add(ix, iy, 110, new Color(1f, 0.93f, 0.8f), flashK * 1.7f, 0, -1, 1, 1.15f); fx.WeaponDrip(x + ox, y + oy, face, wipe, Time.deltaTime); } }
            }
            chars.End(); fx.EndSlash();
            // other survivors' flashlights
            int no = (int)N();
            for (int i = 0; i < no; i++) { float x = F(), y = F(), f = F(), ln = F(), hf = F(); L.Add(x, y, ln, new Color(1f, 0.93f, 0.8f), 0.8f, f, hf, 1, 1.25f, 0.05f, 12f); L.Add(x, y, 40, new Color(1f, 0.95f, 0.85f), 0.5f, 0, -1, 1, 1.4f); }
            // fx: flashes and stun cones light the dark; hits spill blood
            int nf = (int)N();
            for (int i = 0; i < nf; i++)
            {
                int ty = (int)N(); float x = F(), y = F(), t = F(), rr = F(), a = F();
                if (ty == 1) { float k = Mathf.Max(0, 1 - t / 0.5f); if (k > 0) L.Add(x, y, rr > 0 ? rr : 150, Color.white, k * 1.5f, 0, -1, 1, 1.2f); }
                else if (ty == 2) { float k = Mathf.Max(0, 1 - t / 0.4f); if (k > 0) L.Add(x, y, 260, Color.white, k * 1.4f, a, 0.5f, 1, 1.1f); }
                fx.Event(ty, x, y, t);
            }
            int ns = (int)N(); fx.BeginSurv(roleK); for (int i = 0; i < ns; i++) { float x = F(), y = F(); int st = (int)N(), hp = (int)N(); bool mv = N() > 0; fx.Surv(i, x, y, st, hp, mv, T); }
            int ncr = (int)N(); for (int i = 0; i < ncr; i++) { float x = F(), y = F(), a = F(); L.Add(x, y, 190, new Color(1f, 0.95f, 0.85f), a, 0, -1, 1, 1.0f); }
            fx.Frame(T, Time.deltaTime); fx.Dust(cx, cy, cvW / sc / 2 + 20, cvH / sc / 2 + 20, T, Time.deltaTime);
            // screen look (replaces the canvas vignette / grain of the original): injured = red vignette, killer = harsher
            vig.color.Override(inj ? new Color(0.32f, 0f, 0f) : Color.black); vig.intensity.Override(inj ? 0.52f : 0.42f);
            chrom.intensity.Override(0.12f + Mathf.Min(0.5f, shake * 0.6f + red * 0.4f));
            cadj.saturation.Override(roleK ? -22f : -14f);
        }
        public static string Dbg = ""; bool dumpedL; 
        void DebugToggles()
        {
            if (Dbg.Contains("qhigh")) GfxQuality.Parse("high"); else if (Dbg.Contains("qmed")) GfxQuality.Parse("medium"); else if (Dbg.Contains("qlow")) GfxQuality.Parse("low");
            if (bloom != null) { bloom.active = GfxQuality.Bloom; grain.active = GfxQuality.Grain; chrom.active = GfxQuality.Chroma; }
            if (Dbg.Contains("fullbright")) L.ambient = Color.white;
            GfxLight.DebugTex = Dbg.Contains("lighttex"); if (Dbg.Contains("ldr")) GfxLight.ForceLDR = true; Shader.SetGlobalFloat("_WWLightDbg", Dbg.Contains("ld1") ? 1 : Dbg.Contains("ld2") ? 2 : Dbg.Contains("ld3") ? 3 : 0);
            if (Dbg.Contains("nopp")) camData.renderPostProcessing = false; else camData.renderPostProcessing = true;
            if (Dbg.Contains("flip")) Shader.SetGlobalVector(GfxLight.ID_Flip, Vector4.one); else Shader.SetGlobalVector(GfxLight.ID_Flip, Vector4.zero);
        }
        string S(int i) => i >= 0 && i < str.Length ? str[i] : "";
        // skips n counted sections (count followed by fixed-size records) from position q
        void SkipTo(ref int q, int n)
        {
            int[] rec = { 5, 4, 7 }; for (int k = 0; k < n; k++) { int c = (int)pk[q++]; q += c * rec[k]; }
        }
        void UpdateExplored(V g)
        {
            var e = GfxJs.Bytes(GfxJs.Get(g, "explored"), ref expBuf); if (e == null || map == null || e.Length != map.MW * map.MH) return;
            bool ch = expPrev == null; if (!ch) for (int i = 0; i < e.Length; i++) if (e[i] != expPrev[i]) { ch = true; break; }
            if (!ch) return; expPrev = (byte[])e.Clone();
            // explored memory per tile (as the original), upsampled x4 and softened so the remembered area has no hard tile steps
            int W = map.MW * EX, H = map.MH * EX;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) expF[y * W + x] = e[(y / EX) * map.MW + x / EX] != 0 ? 1f : 0f;
            const int R = 2; float inv = 1f / (2 * R + 1);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { float a = 0; for (int k = -R; k <= R; k++) a += expF[y * W + Mathf.Clamp(x + k, 0, W - 1)]; expT[y * W + x] = a * inv; }
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { float a = 0; for (int k = -R; k <= R; k++) a += expT[Mathf.Clamp(y + k, 0, H - 1) * W + x]; byte b = (byte)(a * inv * 255); expPix[(H - 1 - y) * W + x] = new Color32(b, b, b, 255); }
            expTex.SetPixels32(expPix); expTex.Apply(false);
        }

        // world canvas (items, notes, fx, characters without engine art, info bars) shown lit inside the scene
        public void SetWorldTexture(Texture t)
        {
            if (!Active || t == null) { if (worldQuad != null) worldQuad.enabled = false; return; }
            if (worldQuad == null)
            {
                worldMat = GfxRes.Plain("worldcanvas", t, true);
                var b = new MB(); b.Quad(-0.5f, -0.5f, 0.5f, 0.5f, 0, 0, 1, 1, Color.white); worldMesh = b.Build("worldquad");
                worldQuad = GfxRes.MeshObj("worldcanvas", root, worldMesh, worldMat, 50).GetComponent<MeshRenderer>();
            }
            worldQuad.enabled = true; if (worldMat.mainTexture != t) worldMat.mainTexture = t;
            worldQuad.transform.localPosition = new Vector3(cx, -cy, 0); worldQuad.transform.localScale = new Vector3(cvW / sc, cvH / sc, 1);
        }
    }
}
