// WW engine graphics: characters with engine art. Sheets are baked from the original drawing code (same design and
// colours) with added material detail and normal maps; frames are picked from the game state (walk/run phase, attack swing,
// stun, downed), rotated by the facing, lit by the WW light buffer.
using System.Collections.Generic;
using UnityEngine;
namespace WW.Gfx
{
    public class GfxChars
    {
        class Sheet { public Material mat; public int cols, rows; public float size; public Dictionary<string, int> frames = new Dictionary<string, int>(); }
        class Inst { public GameObject go, shadow; public MeshRenderer mr, sr; public MaterialPropertyBlock mpb = new MaterialPropertyBlock(); public bool used; public string id; public GameObject carry; public MeshRenderer cmr; public MaterialPropertyBlock cmpb = new MaterialPropertyBlock(); }
        readonly Transform root; readonly Dictionary<string, Sheet> sheets = new Dictionary<string, Sheet>();
        readonly List<Inst> pool = new List<Inst>(); int used;
        static Texture2D blob; static Material shadowMat;
        static readonly int ID_UV = Shader.PropertyToID("_UVRect"), ID_Col = Shader.PropertyToID("_Color");
        public GfxChars(Transform parent) { root = new GameObject("chars").transform; root.SetParent(parent, false); }
        Sheet Get(string id)
        {
            if (sheets.TryGetValue(id, out var s)) return s;
            var ta = Resources.Load<TextAsset>("gfx/chars/" + id); if (ta == null) { sheets[id] = null; Debug.LogWarning("WW_GFX no sheet " + id); return null; }
            var j = JsonUtility.FromJson<SheetJson>(ta.text.Replace("\"frames\":", "\"framesRaw\":"));
            s = new Sheet { mat = GfxRes.Mat("chars/" + id), cols = j.cols, rows = j.rows, size = j.size };
            // frames: {"name": index, ...}
            var t = ta.text; int a = t.IndexOf("\"frames\""); a = t.IndexOf('{', a) + 1; int b = t.IndexOf('}', a);
            foreach (var kv in t.Substring(a, b - a).Split(',')) { var p = kv.Split(':'); if (p.Length == 2) s.frames[p[0].Trim().Trim('"')] = int.Parse(p[1].Trim()); }
            s.mat.SetFloat("_Relief", 0.8f);
            sheets[id] = s; return s;
        }
        [System.Serializable] class SheetJson { public int cols, rows; public float size; }
        Vector4 UV(Sheet s, string frame)
        {
            if (!s.frames.TryGetValue(frame, out int i)) i = s.frames.TryGetValue("idle_0", out int k) ? k : 0;
            int y = i / s.cols, x = i % s.cols; float w = 1f / s.cols, h = 1f / s.rows;
            return new Vector4(x * w, 1 - (y + 1) * h, w, h);   // texture v grows upwards; row 0 is the top row of the sheet
        }
        public void Preload(string art)
        {
            if (string.IsNullOrEmpty(art)) return;
            // load base sheets at boot; skin sheets (id__skinId) stay lazy so 286 extras do not hitch start-up
            foreach (var raw in art.Split(','))
            {
                var id = raw.Trim();
                if (id.Length == 0 || id.IndexOf("__") >= 0) continue;
                Get(id);
            }
        }
        public void Begin() { used = 0; }
        Inst Take()
        {
            if (used >= pool.Count)
            {
                var it = new Inst();
                it.go = GfxRes.MeshObj("char", root, GfxRes.Quad, GfxRes.Plain("white", GfxRes.White, false), 40); it.mr = it.go.GetComponent<MeshRenderer>();
                if (blob == null) { blob = MakeBlob(); shadowMat = GfxRes.Plain("charshadow", blob, false); shadowMat.color = new Color(0, 0, 0, 0.5f); }
                it.shadow = GfxRes.MeshObj("shadow", root, GfxRes.Quad, shadowMat, 39); it.sr = it.shadow.GetComponent<MeshRenderer>();
                it.carry = GfxRes.MeshObj("carried", it.go.transform, GfxRes.Quad, GfxRes.Plain("white", GfxRes.White, false), 41); it.cmr = it.carry.GetComponent<MeshRenderer>();
                pool.Add(it);
            }
            var r = pool[used++]; r.go.SetActive(true); r.shadow.SetActive(true); return r;
        }
        static Texture2D MakeBlob()
        {
            int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float dx = (x + 0.5f) / n * 2 - 1, dy = (y + 0.5f) / n * 2 - 1; float d = Mathf.Sqrt(dx * dx + dy * dy); byte a = (byte)(255 * Mathf.Clamp01(1 - d) * Mathf.Clamp01(1 - d) * 1.4f > 255 ? 255 : 255 * Mathf.Clamp01(1 - d) * Mathf.Clamp01(1 - d) * 1.4f); px[y * n + x] = new Color32(255, 255, 255, a); }
            t.SetPixels32(px); t.Apply(); return t;
        }
        void Place(Inst it, Sheet s, string frame, float x, float y, float face, float alpha, float scale, int order, float shW, float shH, Color? tint = null)
        {
            it.mr.sharedMaterial = s.mat; it.mpb.SetVector(ID_UV, UV(s, frame)); it.mpb.SetColor(ID_Col, tint ?? new Color(1, 1, 1, alpha)); it.mr.SetPropertyBlock(it.mpb);
            it.mr.sortingOrder = order; it.sr.sortingOrder = order - 1;
            it.go.transform.localPosition = GfxRes.P(x, y); it.go.transform.localRotation = Quaternion.Euler(0, 0, -face * Mathf.Rad2Deg);
            it.go.transform.localScale = new Vector3(s.size * scale, s.size * scale, 1);
            it.shadow.transform.localPosition = GfxRes.P(x + 1, y + 4); it.shadow.transform.localScale = new Vector3(shW, shH, 1);
            shadowMat.color = new Color(0, 0, 0, 0.5f * alpha);
            it.carry.SetActive(false);
        }
        public void Surv(string id, float x, float y, float face, int st, bool moving, bool sprint, int hp, float alpha, bool busy, float burst, bool you, float t)
        {
            var s = Get(id); if (s == null) return; var it = Take();
            string fr; float sc = 1;
            if (st == 1 || st == 2) fr = "downed_0";
            else if (burst > 0 && s.frames.ContainsKey("hurt_0")) fr = "hurt_0";
            else if (moving) fr = (sprint ? "run_" : "walk_") + (Mathf.FloorToInt(t * (sprint ? 18 : 12) / (Mathf.PI * 2) * 8) & 7);
            else { fr = "idle_0"; sc = 1 + 0.012f * Mathf.Sin(t * 2.2f); }
            Color tint = burst > 0 ? new Color(1f, 0.65f, 0.65f, alpha) : new Color(1, 1, 1, alpha);
            Place(it, s, fr, x, y, face, alpha, sc, 40 + Mathf.Clamp((int)(y / 4), 0, 20000), 26, 18, tint);
        }
        public void Killer(string id, float x, float y, float face, bool moving, float alpha, float swing, float lunge, float wipe, float stun, bool you, string carry, float t)
        {
            var s = Get(id); if (s == null) return; var it = Take();
            string fr; float sc = 1;
            if (swing > 0) fr = "attack_" + Mathf.Clamp((int)((1 - swing / 0.25f) * 6), 0, 5);
            else if (stun > 0) fr = "stun_0";
            else if (wipe > 0 && s.frames.ContainsKey("kill_0")) fr = "kill_" + Mathf.Clamp((int)((1f - Mathf.Clamp01(wipe)) * 6), 0, 5);
            else if (wipe > 0.65f && !moving) fr = "attack_5";   // follow-through held right after a landed hit
            else if (moving) fr = "walk_" + (Mathf.FloorToInt(t * 9 / (Mathf.PI * 2) * 8) & 7);
            else { fr = "idle_0"; sc = 1 + 0.01f * Mathf.Sin(t * 1.7f); }
            float jit = moving ? Mathf.Sin(t * 20) * 0.04f : 0;
            GfxAttack.Motion(swing, wipe, face, out float ox, out float oy, out _, out float flashK, out _);
            x += ox; y += oy;
            if (lunge > 0 || swing > 0 || (wipe > 0 && wipe < 1f)) sc *= 1.05f + 0.04f * flashK;
            Place(it, s, fr, x, y, face + jit, alpha, sc, 40 + Mathf.Clamp((int)(y / 4), 0, 20000), 40, 28);
            if (carry != null)
            {
                var cs = Get(carry); if (cs == null) return;
                it.carry.SetActive(true); it.cmr.sharedMaterial = cs.mat; it.cmpb.SetVector(ID_UV, UV(cs, "downed_0")); it.cmpb.SetColor(ID_Col, Color.white); it.cmr.SetPropertyBlock(it.cmpb);
                // carried over the shoulder: across the killer's back, as the original drawCarried
                float k = cs.size / s.size; it.carry.transform.localScale = new Vector3(k * 0.9f, k * 0.9f, 1); it.carry.transform.localPosition = new Vector3(-0.03f, 0, 0); it.carry.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
        }
        public void End() { for (int i = used; i < pool.Count; i++) { if (pool[i].go.activeSelf) { pool[i].go.SetActive(false); pool[i].shadow.SetActive(false); } } }
        // drop unused id__skinId sheets when a match ends (bases stay). Owned but unequipped skins never load.
        public void ReleaseSkins()
        {
            var drop = new List<string>();
            foreach (var kv in sheets) if (kv.Key != null && kv.Key.IndexOf("__") >= 0) drop.Add(kv.Key);
            for (int i = 0; i < drop.Count; i++)
            {
                var id = drop[i];
                var s = sheets[id];
                sheets.Remove(id);
                if (s != null && s.mat != null) GfxRes.Evict("chars/" + id);
            }
            // do not call Resources.UnloadUnusedAssets here: it can drop floor/char textures that GfxRes still caches
        }
    }

    public static class GfxAttack
    {
        public const float Wind = 0.18f, Hit = 0.58f;
        public static void Motion(float swing, float wipe, float face, out float ox, out float oy, out float slashK, out float flashK, out float sweep)
        {
            ox = oy = slashK = flashK = sweep = 0f;
            float phase = -1f;
            if (swing > 0f) phase = Mathf.Clamp01(1f - swing / 0.25f);
            else if (wipe > 0f) phase = Mathf.Clamp01(1f - Mathf.Clamp01(wipe));
            if (phase < 0f) return;
            float dx;
            if (phase <= Wind)
            {
                float u = phase / Wind;
                dx = -50f * u;
                sweep = Mathf.Lerp(-30f, -22f, u);
            }
            else if (phase <= Hit)
            {
                float u = (phase - Wind) / (Hit - Wind);
                float u2 = Mathf.Pow(u, 1.2f);
                dx = Mathf.Lerp(-50f, 80f, u2);
                slashK = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.02f) / 0.32f));
                if (u > 0.70f) flashK = Mathf.Clamp01((u - 0.70f) / 0.22f);
                sweep = Mathf.Lerp(-22f, 4f, u2);
            }
            else
            {
                float u = (phase - Hit) / (1f - Hit);
                dx = Mathf.Lerp(80f, 16f, u);
                slashK = Mathf.Max(0.55f, Mathf.Clamp01(1f - u * 0.85f));
                flashK = Mathf.Clamp01(1f - u / 0.32f);
                sweep = Mathf.Lerp(4f, 30f, u);
            }
            ox = Mathf.Cos(face) * dx;
            oy = Mathf.Sin(face) * dx;
        }
    }
}
