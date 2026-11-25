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
        public static GfxWorld I; public static bool Enabled = true; public static string Art = "";
        public bool Active { get; private set; }
        public int WorldCid { get; private set; }
        Camera cam; UniversalAdditionalCameraData camData; Volume vol; Vignette vig; FilmGrain grain; Bloom bloom; ColorAdjustments cadj; ChromaticAberration chrom;
        Transform root; GfxMap map; int mapVer = -1; string mapId;
        double[] pk; string[] str = new string[0]; int pn, pi;
        public float cx, cy, sc, cvW, cvH, T; public bool roleK;
        Light2D global, explored, own, ownNear; Texture2D expTex; byte[] expBuf, expPrev; Color32[] expPix;
        readonly List<Light2D> lampPool = new List<Light2D>(), spotPool = new List<Light2D>(), glowPool = new List<Light2D>();
        MeshRenderer worldQuad; Mesh worldMesh; Material worldMat;
        public GfxProps props; public GfxChars chars; public GfxFx fx;

        public static void Create(Camera cam)
        {
            var go = new GameObject("WWGfx"); I = go.AddComponent<GfxWorld>(); I.cam = cam;
            I.camData = cam.GetUniversalAdditionalCameraData(); I.camData.renderPostProcessing = false;
            I.root = new GameObject("world").transform; I.root.SetParent(go.transform, false); I.root.gameObject.SetActive(false);
            I.BuildVolume(); I.BuildLights();
            I.props = new GfxProps(I.root); I.chars = new GfxChars(I.root); I.fx = new GfxFx(I.root);
            Debug.Log("WW_GFX create pipeline=" + (GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline.name : "none"));
        }

        void BuildVolume()
        {
            var vgo = new GameObject("pp"); vgo.transform.SetParent(transform, false);
            vol = vgo.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 1;
            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = p.Add<Bloom>(true); bloom.threshold.Override(0.72f); bloom.intensity.Override(0.9f); bloom.scatter.Override(0.65f); bloom.highQualityFiltering.Override(false);
            vig = p.Add<Vignette>(true); vig.intensity.Override(0.42f); vig.smoothness.Override(0.55f); vig.color.Override(Color.black); vig.rounded.Override(false);
            grain = p.Add<FilmGrain>(true); grain.type.Override(FilmGrainLookup.Medium3); grain.intensity.Override(0.32f); grain.response.Override(0.75f);
            cadj = p.Add<ColorAdjustments>(true); cadj.contrast.Override(14f); cadj.saturation.Override(-14f); cadj.postExposure.Override(0f); cadj.colorFilter.Override(new Color(1f, 0.97f, 0.93f));
            chrom = p.Add<ChromaticAberration>(true); chrom.intensity.Override(0.12f);
            vol.profile = p; vol.enabled = false;
        }
        static FieldInfo fNQ, fND;
        public static Light2D MkLight(Transform parent, string name, Light2D.LightType type, bool shadows)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var l = go.AddComponent<Light2D>();
            var ls = SortingLayer.layers; var ids = new int[ls.Length]; for (int i = 0; i < ls.Length; i++) ids[i] = ls[i].id;
            typeof(Light2D).GetField("m_ApplyToSortingLayers", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(l, ids);
            l.lightType = type;
            fNQ = fNQ ?? typeof(Light2D).GetField("m_NormalMapQuality", BindingFlags.Instance | BindingFlags.NonPublic);
            fND = fND ?? typeof(Light2D).GetField("m_NormalMapDistance", BindingFlags.Instance | BindingFlags.NonPublic);
            if (type != Light2D.LightType.Global) { fNQ?.SetValue(l, Light2D.NormalMapQuality.Accurate); fND?.SetValue(l, 36f); }
            l.overlapOperation = Light2D.OverlapOperation.Additive;
            l.shadowsEnabled = shadows; l.shadowIntensity = 1f; l.shadowSoftness = 0.25f; l.falloffIntensity = 0.55f;
            return l;
        }
        void BuildLights()
        {
            global = MkLight(root, "global", Light2D.LightType.Global, false); global.intensity = 0.03f;
            own = MkLight(root, "vision", Light2D.LightType.Point, true); ownNear = MkLight(root, "vision_near", Light2D.LightType.Point, true);
            explored = MkLight(root, "explored", Light2D.LightType.Sprite, false);
        }
        Light2D Pool(List<Light2D> pool, int i, string n, bool shadows)
        {
            while (pool.Count <= i) pool.Add(MkLight(root, n + pool.Count, Light2D.LightType.Point, shadows));
            var l = pool[i]; if (!l.enabled) l.enabled = true; return l;
        }
        static void Trim(List<Light2D> pool, int used) { for (int i = used; i < pool.Count; i++) if (pool[i].enabled) pool[i].enabled = false; }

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
            return Dbg.Contains("nowc") ? 0 : WorldCid;
        }
        void SetActive(bool on)
        {
            Active = on; root.gameObject.SetActive(on); vol.enabled = on; camData.renderPostProcessing = on;
            if (!on) { cam.orthographicSize = 5; cam.transform.position = new Vector3(0, 0, -10); cam.rect = new Rect(0, 0, 1, 1); }
        }
        void RebuildMap()
        {
            if (map != null && map.root != null) Destroy(map.root.gameObject);
            map = GfxMap.Load(GfxJs.Call("__gfxMap")); mapId = map.id; map.Build(root);
            props.Build(map); fx.Reset(map);
            expTex = new Texture2D(map.MW, map.MH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            expPix = new Color32[map.MW * map.MH]; expPrev = null;
            explored.lightCookieSprite = Sprite.Create(expTex, new Rect(0, 0, map.MW, map.MH), new Vector2(0, 1), 1f / map.TS, 0, SpriteMeshType.FullRect);
            explored.transform.localPosition = new Vector3(0, 0, 0);
            Debug.Log("WW_GFX map " + mapId + " " + map.MW + "x" + map.MH);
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
            global.intensity = (1 - bas) * 1.6f; global.color = roleK ? new Color(1f, 0.55f, 0.6f) : new Color(0.75f, 0.8f, 1f);
            explored.intensity = (0.10f + 0.06f * br) * 1.1f; explored.color = roleK ? new Color(1f, 0.8f, 0.8f) : new Color(0.85f, 0.88f, 1f);
            UpdateExplored(g);
            // own vision: cone (flashlight / killer sight) + near circle, real shadows from walls and closed doors
            Cone(own, vx, vy, vf, len, half, 1f, vk ? new Color(1f, 0.86f, 0.86f) : new Color(1f, 0.93f, 0.8f));
            ownNear.transform.localPosition = GfxRes.P(vx, vy); ownNear.pointLightOuterRadius = near * 1.25f; ownNear.pointLightInnerRadius = 0; ownNear.intensity = vk ? 0.85f : 0.8f;
            ownNear.pointLightInnerAngle = ownNear.pointLightOuterAngle = 360; ownNear.color = vk ? new Color(1f, 0.85f, 0.85f) : new Color(0.95f, 0.92f, 0.88f); ownNear.falloffIntensity = 0.6f;
            // lamps
            int nl = (int)N(); int li = 0;
            for (int i = 0; i < nl; i++)
            {
                float x = F(), y = F(), rr = F(), cur = F(); int col = (int)N();
                if (cur < 0.03f || Mathf.Abs(x - cx) > cvW / sc / 2 + rr || Mathf.Abs(y - cy) > cvH / sc / 2 + rr) continue;
                var l = Pool(lampPool, li++, "lamp", true); l.transform.localPosition = GfxRes.P(x, y); l.pointLightOuterRadius = rr * 1.05f; l.pointLightInnerRadius = rr * 0.08f;
                l.intensity = Mathf.Min(1f, cur * br * 0.78f) * 1.25f; l.color = Color.Lerp(Color.white, GfxRes.Int(col), 0.55f); l.falloffIntensity = 0.62f;
            }
            Trim(lampPool, li);
            int gi = 0; int ng = (int)N();
            for (int i = 0; i < ng; i++) { float x = F(), y = F(), rr = F(), ii = F(); var l = Pool(glowPool, gi++, "glow", false); l.transform.localPosition = GfxRes.P(x, y); l.pointLightOuterRadius = rr; l.pointLightInnerRadius = 0; l.intensity = ii * 1.6f; l.color = props.GlowColor(x, y); }
            // generators (body by props; light: done = strong green, working = small amber)
            int ngen = (int)N();
            for (int i = 0; i < ngen; i++)
            {
                float x = F(), y = F(), tx = F(), ty = F(), prog = F(); bool done = N() > 0, rep = N() > 0;
                props.Gen(i, (int)tx, (int)ty, prog, done, rep, T);
                if (done || rep || prog > 0) { var l = Pool(glowPool, gi++, "glow", false); l.transform.localPosition = GfxRes.P(x, y); l.pointLightOuterRadius = done ? 95 : 40; l.pointLightInnerRadius = 0; l.intensity = done ? 0.75f : 0.4f; l.color = done ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.85f, 0.4f); }
            }
            props.GensUsed(ngen);
            int nd = (int)N(); for (int i = 0; i < nd; i++) { float x = F(), y = F(); bool vert = N() > 0; float anim = F(); bool broken = N() > 0; float sinceHit = F(); bool open = N() > 0; props.Door(i, (int)x, (int)y, vert, anim, broken, sinceHit, open, T); }
            props.DoorsUsed(nd);
            int nh = (int)N(); for (int i = 0; i < nh; i++) { bool locker = N() > 0; int tx = (int)N(), ty = (int)N(); bool shk = N() > 0; if (locker) props.Locker(tx, ty, shk, T); }
            int ngt = (int)N(); for (int i = 0; i < ngt; i++) { int tx = (int)N(), ty = (int)N(); float side = F(), anim = F(); bool open = N() > 0; float lx = F(), ly = F(), prog = F(); props.Gate(i, tx, ty, side, anim, open, lx, ly, prog, power, T);
                if (power) { var l = Pool(glowPool, gi++, "glow", false); l.transform.localPosition = GfxRes.P(lx, ly); l.pointLightOuterRadius = 130; l.pointLightInnerRadius = 0; l.intensity = open ? 0.8f : 0.45f * (0.6f + 0.4f * Mathf.Sin(T * 6)); l.color = open ? new Color(0.5f, 1f, 0.6f) : new Color(1f, 0.35f, 0.3f); } }
            // characters
            chars.Begin();
            int ne = (int)N();
            for (int i = 0; i < ne; i++)
            {
                int kind = (int)N(); string id = S((int)N()); float x = F(), y = F(), face = F();
                if (kind == 0) { int st = (int)N(); bool mv = N() > 0, sp = N() > 0; int hp = (int)N(); float a = F(); bool busy = N() > 0; float burst = F(); pi += 3; bool you = N() > 0; chars.Surv(id, x, y, face, st, mv, sp, hp, a, busy, burst, you, T); }
                else { pi++; bool mv = N() > 0; pi += 2; float a = F(), swing = F(), lunge = F(), wipe = F(), stun = F(); bool you = N() > 0; int cs = (int)N(); int cstr = (int)N(); bool cown = N() > 0; chars.Killer(id, x, y, face, mv, a, swing, lunge, wipe, stun, you, cs >= 0 && cown ? S(cstr) : null, T); }
            }
            chars.End();
            // other survivors' flashlights
            int no = (int)N(); int si = 0;
            for (int i = 0; i < no; i++) { float x = F(), y = F(), f = F(), ln = F(), hf = F(); var l = Pool(spotPool, si++, "spot", true); Cone(l, x, y, f, ln, hf, 0.7f, new Color(1f, 0.93f, 0.8f));
                var c = Pool(spotPool, si++, "spot", true); c.transform.localPosition = GfxRes.P(x, y); c.pointLightOuterRadius = 40; c.pointLightInnerRadius = 0; c.pointLightInnerAngle = c.pointLightOuterAngle = 360; c.intensity = 0.5f; c.color = new Color(1f, 0.95f, 0.85f); }
            // fx: flashes and stun cones light the dark; hits spill blood
            int nf = (int)N();
            for (int i = 0; i < nf; i++)
            {
                int ty = (int)N(); float x = F(), y = F(), t = F(), rr = F(), a = F();
                if (ty == 1) { float k = Mathf.Max(0, 1 - t / 0.5f); if (k > 0) { var l = Pool(spotPool, si++, "spot", false); l.transform.localPosition = GfxRes.P(x, y); l.pointLightOuterRadius = rr > 0 ? rr : 150; l.pointLightInnerRadius = 0; l.pointLightInnerAngle = l.pointLightOuterAngle = 360; l.intensity = k * 1.5f; l.color = Color.white; } }
                else if (ty == 2) { float k = Mathf.Max(0, 1 - t / 0.4f); if (k > 0) { var l = Pool(spotPool, si++, "spot", true); Cone(l, x, y, a, 260, 0.5f, k * 1.4f, Color.white); } }
                fx.Event(ty, x, y, t);
            }
            Trim(spotPool, si); Trim(glowPool, gi);
            int ns = (int)N(); fx.BeginSurv(); for (int i = 0; i < ns; i++) { float x = F(), y = F(); int st = (int)N(), hp = (int)N(); bool mv = N() > 0; fx.Surv(i, x, y, st, hp, mv, T); }
            fx.Frame(T, Time.deltaTime);
            // screen look (replaces the canvas vignette / grain of the original): injured = red vignette, killer = harsher
            vig.color.Override(inj ? new Color(0.32f, 0f, 0f) : Color.black); vig.intensity.Override(inj ? 0.52f : 0.42f);
            chrom.intensity.Override(0.12f + Mathf.Min(0.5f, shake * 0.6f + red * 0.4f));
            cadj.saturation.Override(roleK ? -22f : -14f);
        }
        public static string Dbg = ""; bool dumped, stdDone;
        void DebugToggles()
        {
            if (Dbg.Contains("dump") && !dumped)
            {
                dumped = true; var sb = new System.Text.StringBuilder("WW_GFX dump cam=" + cam.transform.position + " size=" + cam.orthographicSize + " rect=" + cam.rect + "\n");
                foreach (var l in root.GetComponentsInChildren<Light2D>(false)) sb.Append(l.name + " ov=" + l.overlapOperation + " nq=" + l.normalMapQuality + " type=" + l.lightType + " en=" + l.isActiveAndEnabled + " I=" + l.intensity + " col=" + l.color + " pos=" + l.transform.position + " layers=" + l.targetSortingLayers.Length + " blend=" + l.blendStyleIndex + "\n");
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) if (r.name.StartsWith("floor") || r.name.StartsWith("wall")) sb.Append(r.name + " order=" + r.sortingOrder + " layer=" + r.sortingLayerID + " bounds=" + r.bounds + " mat=" + r.sharedMaterial.shader.name + " tex=" + r.sharedMaterial.mainTexture + "\n");
                Debug.Log(sb.ToString());
            }
            if (Dbg.Contains("onlyfloor")) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) if (!r.name.StartsWith("floor")) r.enabled = false;
            if (Dbg.Contains("unlitfloor")) { var um = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default")); foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) if (r.name.StartsWith("floor")) { var m2 = new Material(um); m2.mainTexture = r.sharedMaterial.mainTexture; r.sharedMaterial = m2; } }
            if (Dbg.Contains("onlyglobal")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) if (l != global) l.enabled = false;
            if (Dbg.Contains("flatnormal")) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) r.sharedMaterial.SetTexture("_NormalMap", null);
            if (Dbg.Contains("nonpass")) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) r.sharedMaterial.SetShaderPassEnabled("NormalsRendering", false);
            if (Dbg.Contains("stdlit") && !stdDone) { stdDone = true; var sh = Shader.Find("Universal Render Pipeline/2D/Mesh2D-Lit-Default"); Debug.Log("WW_GFX stdlit shader " + sh); if (sh != null) foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false)) if (r.name.StartsWith("floor")) { var m2 = new Material(sh); m2.SetTexture("_MainTex", r.sharedMaterial.GetTexture("_MainTex")); m2.SetTexture("_NormalMap", r.sharedMaterial.GetTexture("_NormalMap")); r.sharedMaterial = m2; } }
            if (Dbg.Contains("allnoshadow")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) l.shadowsEnabled = false;
            if (Dbg.Contains("nolnorm")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) fNQ.SetValue(l, Light2D.NormalMapQuality.Disabled);
            if (Dbg.Contains("onlyvision")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) if (l != global && l != own) l.enabled = false;
            if (Dbg.Contains("onlynear")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) if (l != global && l != ownNear) l.enabled = false;
            if (Dbg.Contains("onlyexp")) foreach (var l in root.GetComponentsInChildren<Light2D>(false)) if (l != global && l != explored) l.enabled = false;
            if (Dbg.Contains("conerot0")) own.transform.localRotation = Quaternion.identity;
            if (Dbg.Contains("cone360")) { own.pointLightOuterAngle = 360; own.pointLightInnerAngle = 360; }
            if (Dbg.Contains("conehard")) { own.pointLightInnerAngle = own.pointLightOuterAngle - 1; }
            if (Dbg.Contains("own0")) own.intensity = 0.001f;
            if (Dbg.Contains("ownplain")) { own.shadowsEnabled = false; fNQ.SetValue(own, Light2D.NormalMapQuality.Disabled); }
            if (Dbg.Contains("ownalpha")) own.overlapOperation = Light2D.OverlapOperation.AlphaBlend; else own.overlapOperation = Light2D.OverlapOperation.Additive;
            if (Dbg.Contains("noexp")) explored.intensity = 0; if (Dbg.Contains("noglobal")) global.intensity = 0; if (Dbg.Contains("fullbright")) global.intensity = 1;
            if (Dbg.Contains("noown")) { own.intensity = 0; ownNear.intensity = 0; }
            if (Dbg.Contains("nopp")) camData.renderPostProcessing = false; else camData.renderPostProcessing = true;
            if (Dbg.Contains("noshadow")) { own.shadowsEnabled = false; ownNear.shadowsEnabled = false; } else { own.shadowsEnabled = true; ownNear.shadowsEnabled = true; }
        }
        string S(int i) => i >= 0 && i < str.Length ? str[i] : "";
        static void Cone(Light2D l, float x, float y, float face, float len, float half, float k, Color col)
        {
            l.transform.localPosition = GfxRes.P(x, y); l.transform.localRotation = Quaternion.Euler(0, 0, -face * Mathf.Rad2Deg - 90f);
            float deg = half * 2 * Mathf.Rad2Deg; l.pointLightOuterAngle = Mathf.Min(360, deg + 8); l.pointLightInnerAngle = Mathf.Max(0, deg - 14);
            l.pointLightOuterRadius = len; l.pointLightInnerRadius = len * 0.05f; l.intensity = k * 1.15f; l.color = col; l.falloffIntensity = 0.5f;
        }
        void UpdateExplored(V g)
        {
            var e = GfxJs.Bytes(GfxJs.Get(g, "explored"), ref expBuf); if (e == null || map == null || e.Length != map.MW * map.MH) return;
            bool ch = expPrev == null; if (!ch) for (int i = 0; i < e.Length; i++) if (e[i] != expPrev[i]) { ch = true; break; }
            if (!ch) return; expPrev = (byte[])e.Clone();
            for (int y = 0; y < map.MH; y++) for (int x = 0; x < map.MW; x++) { byte b = e[y * map.MW + x] != 0 ? (byte)255 : (byte)0; expPix[(map.MH - 1 - y) * map.MW + x] = new Color32(b, b, b, 255); }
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
