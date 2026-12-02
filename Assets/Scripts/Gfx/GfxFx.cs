// WW engine graphics: blood (spray particles, splats on the floor, drips from injured survivors, pools under downed ones,
// a burst on elimination). Purely visual, driven by the game state; procedural textures (no third-party assets).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace WW.Gfx
{
    public class GfxFx
    {
        readonly Transform parent; Transform root; GfxMap map;
        class P { public Vector2 p, v; public float life, max, size; public MeshRenderer r; public MaterialPropertyBlock mpb = new MaterialPropertyBlock(); }
        class D { public MeshRenderer r; public float born, size; public MaterialPropertyBlock mpb = new MaterialPropertyBlock(); public float grow, target, life, alpha; public int owner = -1; }
        readonly List<P> parts = new List<P>(); readonly List<D> decals = new List<D>(); int decalNext;
        static Material dropMat, splatMat; static Texture2D splatTex; static readonly int ID_UV = Shader.PropertyToID("_UVRect"), ID_Col = Shader.PropertyToID("_Color");
        readonly Dictionary<long, float> seen = new Dictionary<long, float>(); readonly List<long> tmpKeys = new List<long>();
        int[] lastSt = new int[0]; Vector2[] lastPos = new Vector2[0]; float[] dripT = new float[0]; D[] pool = new D[0];
        float now;
        class Trail { public Vector2 p; public float face, born, flash, sweep; public Color tint; public bool claw; }
        class UISlot { public GameObject go; public RawImage img; public Image solid; public RectTransform rt; }
        readonly List<Trail> trails = new List<Trail>(); readonly List<UISlot> uiSlots = new List<UISlot>();
        int slashUsed; float lastSpawn = -1f; Camera cam; Canvas overlay; bool loggedSlash;
        static Texture2D slashTex, clawTex, flashTex; static Material slashUIMat, flashUIMat;
        static Sprite bladeSp, clawSp, flashSp;
        const float SLASH_LIFE = 0.18f, SLASH_GAP = 0.033f; // ~5 frames at 30 fps, spawn every frame
        public GfxFx(Transform p) { parent = p; }
        public void Attach(Camera c) { cam = c; }
        public void Reset(GfxMap m)
        {
            map = m; if (root != null) Object.Destroy(root.gameObject); root = new GameObject("fx").transform; root.SetParent(parent, false);
            parts.Clear(); decals.Clear(); motes.Clear(); trails.Clear(); decalNext = 0; slashUsed = 0; lastSpawn = -1f; seen.Clear(); lastSt = new int[0]; HideOverlay();
            if (splatTex == null) BuildTextures();
        }
        // 4x2 atlas: 0..5 splats, 6 = droplet, 7 = smear
        static void BuildTextures()
        {
            int S = 128, W = S * 4, H = S * 2; var px = new Color32[W * H]; var hgt = new float[W * H]; var rnd = new System.Random(11);
            for (int k = 0; k < 8; k++)
            {
                int ox = (k % 4) * S, oy = (k / 4) * S; var blobs = new List<Vector3>();
                if (k == 6) blobs.Add(new Vector3(64, 64, 40));
                else if (k == 7) { for (int i = 0; i < 9; i++) blobs.Add(new Vector3(24 + i * 10, 64 + (float)(rnd.NextDouble() - 0.5) * 8, 10 + (float)rnd.NextDouble() * 6)); }
                else
                {
                    blobs.Add(new Vector3(64, 64, 22 + (float)rnd.NextDouble() * 10));
                    int n = 5 + rnd.Next(6); for (int i = 0; i < n; i++) { float a = (float)(rnd.NextDouble() * 6.283), d = 14 + (float)rnd.NextDouble() * 26; blobs.Add(new Vector3(64 + Mathf.Cos(a) * d, 64 + Mathf.Sin(a) * d, 5 + (float)rnd.NextDouble() * 10)); }
                    int nd = 8 + rnd.Next(10); for (int i = 0; i < nd; i++) { float a = (float)(rnd.NextDouble() * 6.283), d = 34 + (float)rnd.NextDouble() * 26; blobs.Add(new Vector3(64 + Mathf.Cos(a) * d, 64 + Mathf.Sin(a) * d, 1.5f + (float)rnd.NextDouble() * 3)); }
                }
                for (int y = 0; y < S; y++) for (int x = 0; x < S; x++)
                    {
                        float f = 0; foreach (var b in blobs) { float dx = x - b.x, dy = y - b.y; f += b.z * b.z / (dx * dx + dy * dy + 1); }
                        float a = Mathf.Clamp01((f - 1f) * 1.5f); float h = Mathf.Clamp01((f - 1f) * 0.25f);
                        int i2 = (oy + y) * W + ox + x; hgt[i2] = h;
                        float dark = 0.55f + 0.45f * (1 - h);
                        px[i2] = new Color32((byte)(85 * dark + 22), (byte)(5 * dark + 2), (byte)(6 * dark + 3), (byte)(a * 255));
                    }
            }
            splatTex = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; splatTex.SetPixels32(px); splatTex.Apply(true);
            // wet normal map from the height
            var nrm = new Texture2D(W, H, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Clamp }; var np = new Color32[W * H];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    float hx = hgt[y * W + Mathf.Min(W - 1, x + 1)] - hgt[y * W + Mathf.Max(0, x - 1)], hy = hgt[Mathf.Min(H - 1, y + 1) * W + x] - hgt[Mathf.Max(0, y - 1) * W + x];
                    var n = new Vector3(-hx * 6, -hy * 6, 1).normalized; np[y * W + x] = new Color32((byte)(n.x * 127 + 128), (byte)(n.y * 127 + 128), (byte)(n.z * 127 + 128), 255);
                }
            nrm.SetPixels32(np); nrm.Apply(true);
            splatMat = GfxRes.Plain("blood", splatTex, false); splatMat.SetTexture("_NormalMap", nrm); splatMat.SetFloat("_Relief", 0.55f);
            dropMat = GfxRes.Plain("blooddrop", splatTex, false);
        }
        static Vector4 Cell(int k) => new Vector4((k % 4) * 0.25f, 1 - (k / 4 + 1) * 0.5f, 0.25f, 0.5f);
        D Decal(float x, float y, float size, int cell, float rot, float alpha = 0.92f)
        {
            int max = GfxQuality.Particles; D d;
            if (decals.Count < max) { d = new D(); d.r = GfxRes.MeshObj("blood", root, GfxRes.Quad, splatMat, 11).GetComponent<MeshRenderer>(); decals.Add(d); }
            else { d = decals[decalNext]; decalNext = (decalNext + 1) % max; }
            d.r.gameObject.SetActive(true); d.r.transform.localPosition = GfxRes.P(x, y); d.r.transform.localRotation = Quaternion.Euler(0, 0, rot);
            d.r.transform.localScale = new Vector3(size, size, 1); d.size = size; d.born = now; d.grow = 0; d.target = size; d.owner = -1; d.life = 12f; d.alpha = alpha;
            d.mpb.SetVector(ID_UV, Cell(cell)); d.mpb.SetColor(ID_Col, new Color(1, 1, 1, alpha)); d.r.SetPropertyBlock(d.mpb); return d;
        }
        void Spray(float x, float y, int n, float speed, float spread, float dir)
        {
            for (int i = 0; i < n; i++)
            {
                P p = null; foreach (var q in parts) if (q.life <= 0) { p = q; break; }
                if (p == null) { if (parts.Count >= GfxQuality.Particles) return; p = new P(); p.r = GfxRes.MeshObj("drop", root, GfxRes.Quad, dropMat, 60).GetComponent<MeshRenderer>(); p.mpb.SetVector(ID_UV, Cell(6)); p.r.SetPropertyBlock(p.mpb); parts.Add(p); }
                float a = dir + Random.Range(-spread, spread), s = speed * Random.Range(0.35f, 1f);
                p.p = new Vector2(x, y); p.v = new Vector2(Mathf.Cos(a) * s, Mathf.Sin(a) * s); p.max = p.life = Random.Range(0.25f, 0.6f); p.size = Random.Range(2.5f, 5.5f);
                p.r.gameObject.SetActive(true);
            }
        }
        bool New(int type, float x, float y)
        {
            long k = ((long)type << 50) ^ ((long)Mathf.RoundToInt(x) << 25) ^ Mathf.RoundToInt(y);
            if (seen.ContainsKey(k)) { seen[k] = now; return false; }
            seen[k] = now; return true;
        }
        public void Event(int type, float x, float y, float t)
        {
            if (type == 3 && New(3, x, y))   // hit: spray + splats
            {
                Spray(x, y, 26, 260, Mathf.PI, Random.Range(0, Mathf.PI * 2));
                Decal(x + Random.Range(-6, 6), y + Random.Range(-6, 6), Random.Range(34, 50), Random.Range(0, 6), Random.Range(0, 360)).life = 7f;
                for (int i = 0; i < 3; i++) Decal(x + Random.Range(-28, 28), y + Random.Range(-28, 28), Random.Range(10, 18), Random.Range(0, 6), Random.Range(0, 360)).life = 7f;
            }
        }
        // floating dust: tiny motes around the view, only visible where light falls on them (lit material)
        class M { public Vector2 p, v; public float ph, size; public Transform tr; }
        readonly List<M> motes = new List<M>(); static Material dustMat;
        public void Dust(float cx, float cy, float hw, float hh, float t, float dt)
        {
            int want = GfxQuality.Particles / 3;
            if (dustMat == null) { dustMat = GfxRes.Plain("dust", splatTex, false); dustMat.SetVector(ID_UV, Cell(6)); dustMat.SetColor(ID_Col, new Color(0.9f, 0.85f, 0.75f, 0.35f)); }
            while (motes.Count < want) { var m = new M { ph = Random.value * 6.28f, size = Random.Range(0.8f, 1.8f) }; m.tr = GfxRes.MeshObj("mote", root, GfxRes.Quad, dustMat, 70).transform; m.p = new Vector2(cx + Random.Range(-hw, hw), cy + Random.Range(-hh, hh)); m.v = Random.insideUnitCircle * 4; motes.Add(m); }
            foreach (var m in motes)
            {
                m.p += (m.v + new Vector2(Mathf.Sin(t * 0.7f + m.ph), Mathf.Cos(t * 0.5f + m.ph * 1.3f)) * 3f) * dt;
                if (m.p.x < cx - hw) m.p.x += 2 * hw; else if (m.p.x > cx + hw) m.p.x -= 2 * hw;
                if (m.p.y < cy - hh) m.p.y += 2 * hh; else if (m.p.y > cy + hh) m.p.y -= 2 * hh;
                float k = 0.6f + 0.4f * Mathf.Sin(t * 1.3f + m.ph);
                m.tr.localPosition = GfxRes.P(m.p.x, m.p.y); m.tr.localScale = new Vector3(m.size * k, m.size * k, 1);
            }
        }
        // blood dripping from the killer's weapon right after a landed hit (wipe > 0.65 only follows survivor hits)
        float wdT;
        public void WeaponDrip(float x, float y, float face, float wipe, float dt)
        {
            if (wipe <= 0.65f) return; wdT -= dt; if (wdT > 0) return; wdT = Random.Range(0.06f, 0.14f);
            float d = Random.Range(14f, 24f), a = face + Random.Range(-0.5f, 0.5f);
            Decal(x + Mathf.Cos(a) * d, y + Mathf.Sin(a) * d, Random.Range(4f, 8f), 6, 0, 0.85f).life = 4f;
        }
        bool viewerSurv; public void BeginSurv(bool killerView) { viewerSurv = !killerView; }
        public void Surv(int i, float x, float y, int st, int hp, bool moving, float t)
        {
            if (lastSt.Length <= i) { System.Array.Resize(ref lastSt, i + 1); System.Array.Resize(ref lastPos, i + 1); System.Array.Resize(ref dripT, i + 1); System.Array.Resize(ref pool, i + 1); lastSt[i] = st; lastPos[i] = new Vector2(x, y); }
            int prev = lastSt[i]; lastSt[i] = st;
            // eliminated (dead) right now: burst and a large splatter where they were
            if (st == 6 && prev != 6 && prev != 7)
            {
                var lp = lastPos[i]; Spray(lp.x, lp.y, 60, 380, Mathf.PI, 0);
                Decal(lp.x, lp.y, 92, Random.Range(0, 6), Random.Range(0, 360)).life = 40f; for (int k = 0; k < 6; k++) Decal(lp.x + Random.Range(-50, 50), lp.y + Random.Range(-50, 50), Random.Range(14, 30), Random.Range(0, 6), Random.Range(0, 360));
            }
            if (st == 6 || st == 7 || st == 4 || st == 5 || st == 8) { lastPos[i] = new Vector2(x, y); return; }
            // downed: a pool grows slowly under them
            if (st == 1)
            {
                if (pool[i] == null || pool[i].owner != i || prev != 1) { pool[i] = Decal(x, y, 20, Random.Range(0, 6), Random.Range(0, 360), 0.85f); pool[i].owner = i; pool[i].target = 64; }
                var d = pool[i]; d.size = Mathf.MoveTowards(d.size, d.target, Time.deltaTime * 5f); d.r.transform.localScale = new Vector3(d.size, d.size, 1);
            }
            else if (pool[i] != null && pool[i].owner == i) { pool[i].owner = -1; pool[i].born = now; pool[i].life = 10f; }
            // injured and moving: drips
            if (viewerSurv && hp == 1 && st == 0 && moving)
            {
                dripT[i] -= Time.deltaTime; if (dripT[i] <= 0) { dripT[i] = Random.Range(0.25f, 0.55f); { var dd = Decal(x + Random.Range(-5, 5), y + Random.Range(-5, 5), Random.Range(5, 9), 6, 0, 0.85f); dd.life = 2.5f; } }
            }
            lastPos[i] = new Vector2(x, y);
        }

        static float DistBez(float x, float y, float x0, float y0, float x1, float y1, float x2, float y2)
        {
            float best = 99f, px = x0, py = y0;
            for (int i = 1; i <= 24; i++)
            {
                float tt = i / 24f, it = 1f - tt;
                float qx = it * it * x0 + 2f * it * tt * x1 + tt * tt * x2;
                float qy = it * it * y0 + 2f * it * tt * y1 + tt * tt * y2;
                float dx = qx - px, dy = qy - py, len2 = dx * dx + dy * dy + 1e-8f;
                float u = Mathf.Clamp01(((x - px) * dx + (y - py) * dy) / len2);
                float sx = px + dx * u, sy = py + dy * u;
                float d = Mathf.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
                if (d < best) best = d;
                px = qx; py = qy;
            }
            return best;
        }
        static void Stroke(float u, float v, float cy, float coreW, float edgeW, float tip, ref float a, ref float core)
        {
            float fade = Mathf.SmoothStep(0f, 0.06f, u) * Mathf.SmoothStep(1f, tip, u);
            if (fade <= 0f) return;
            float d = Mathf.Abs(v - cy);
            float aa, cc;
            if (d <= coreW) { aa = 1f; cc = 1f; }
            else if (d < coreW + edgeW) { float k = 1f - (d - coreW) / edgeW; aa = k; cc = k * k; }
            else return;
            aa *= fade; cc *= fade;
            if (aa > a) a = aa;
            if (cc > core) core = cc;
        }
        static Texture2D MakeCrescent(bool claws)
        {
            int N = 256;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float u = (x + 0.5f) / N, v = (y + 0.5f) / N, a = 0f, core = 0f;
                // thick curved crescent, left (body) to right (target)
                float cy = 0.50f + 0.16f * (u - 0.10f) * (u + 0.08f);
                Stroke(u, v, cy, 0.055f, 0.11f, 0.86f, ref a, ref core);
                if (claws)
                {
                    Stroke(u, v, cy + 0.20f, 0.028f, 0.055f, 0.82f, ref a, ref core);
                    Stroke(u, v, cy - 0.19f, 0.028f, 0.055f, 0.82f, ref a, ref core);
                    Stroke(u, v, cy + 0.34f, 0.018f, 0.040f, 0.78f, ref a, ref core);
                }
                byte A = (byte)(Mathf.Clamp01(a) * 255f);
                byte R = (byte)(Mathf.Clamp01(core) * 255f);
                px[y * N + x] = new Color32(R, R, R, A);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }
        static Material MakeUI(string name, Shader sh)
        {
            if (sh == null) { Debug.LogError("WW_GFX missing WW/SlashUI shader"); return GfxRes.Plain(name, Texture2D.whiteTexture, false); }
            var m = new Material(sh) { name = name };
            m.SetColor("_Color", Color.white);
            return m;
        }
        static void BuildSlashTextures()
        {
            if (slashTex != null && slashUIMat != null) return;
            slashTex = MakeCrescent(false);
            clawTex = MakeCrescent(true);
            int F = 128;
            flashTex = new Texture2D(F, F, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var fp = new Color32[F * F];
            float c = (F - 1) * 0.5f;
            for (int y = 0; y < F; y++)
            for (int x = 0; x < F; x++)
            {
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (0.45f + 0.55f * Mathf.Clamp01(1.4f - d * 1.4f));
                float core = Mathf.Clamp01(1.15f - d * 2.2f);
                byte R = (byte)(core * 255f);
                fp[y * F + x] = new Color32(R, R, R, (byte)(a * 255f));
            }
            flashTex.SetPixels32(fp); flashTex.Apply(false, false);
            var sh = Shader.Find("WW/SlashUI");
            if (sh == null) sh = Resources.Load<Shader>("gfx/WWSlashUI");
            slashUIMat = MakeUI("ww-slash-ui", sh);
            flashUIMat = MakeUI("ww-flash-ui", sh);
            Texture2D LoadT(string name, Texture2D fb)
            {
                var t2 = Resources.Load<Texture2D>("gfx/" + name);
                if (t2 == null) { Debug.LogWarning("WW_GFX no baked " + name + ", using procedural"); return fb; }
                return t2;
            }
            slashTex = LoadT("slash_blade", slashTex);
            clawTex = LoadT("slash_claw", clawTex);
            flashTex = LoadT("slash_flash", flashTex);
            Sprite Spr(Texture2D tex) => Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            bladeSp = Spr(slashTex); clawSp = Spr(clawTex); flashSp = Spr(flashTex);
            Debug.Log("WW_GFX slash tex blade=" + slashTex.width + "x" + slashTex.height + " claw=" + clawTex.width + " baked=" + (Resources.Load<Texture2D>("gfx/slash_claw") != null));
        }
        static bool IsClaw(string id)
        {
            return id != "knight" && id != "huntsman" && id != "jasonk" && id != "ryuk";
        }
        static Color TintOf(string id)
        {
            switch (id)
            {
                case "catdog": return new Color(1.00f, 0.72f, 0.28f, 1f);
                case "dolly": return new Color(0.95f, 0.42f, 0.55f, 1f);
                case "hippo86": return new Color(0.55f, 0.78f, 0.95f, 1f);
                case "suzuya": return new Color(0.95f, 0.22f, 0.22f, 1f);
                case "knight": return new Color(0.80f, 0.88f, 1.00f, 1f);
                case "grimy": return new Color(0.55f, 0.85f, 0.45f, 1f);
                case "jester": return new Color(0.95f, 0.35f, 0.85f, 1f);
                case "michael": return new Color(0.95f, 0.95f, 0.85f, 1f);
                case "jasonk": return new Color(0.55f, 0.85f, 0.55f, 1f);
                case "springtrap": return new Color(0.70f, 0.85f, 0.35f, 1f);
                default: return new Color(1.00f, 0.82f, 0.32f, 1f);
            }
        }
        bool ownCanvas;
        void EnsureOverlay()
        {
            if (overlay != null) return;
            var existing = GameObject.Find("WWOverlay");
            if (existing != null)
            {
                overlay = existing.GetComponent<Canvas>();
                ownCanvas = false;
            }
            else
            {
                var go = new GameObject("WWSlashOverlay");
                Object.DontDestroyOnLoad(go);
                overlay = go.AddComponent<Canvas>();
                overlay.renderMode = RenderMode.ScreenSpaceOverlay;
                overlay.sortingOrder = 1100;
                overlay.pixelPerfect = false;
                ownCanvas = true;
            }
        }
        UISlot MakeSlot()
        {
            EnsureOverlay();
            var g = new GameObject("slash", typeof(RectTransform));
            g.transform.SetParent(overlay.transform, false);
            var rt = g.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
            rt.pivot = new Vector2(0.5f, 0.5f);
            var raw = g.AddComponent<RawImage>();
            raw.raycastTarget = false;
            raw.material = null;
            raw.color = Color.white;
            var it = new UISlot { go = g, img = raw, solid = null, rt = rt };
            uiSlots.Add(it);
            return it;
        }
        void HideOverlay()
        {
            for (int i = 0; i < uiSlots.Count; i++)
                if (uiSlots[i].go.activeSelf) uiSlots[i].go.SetActive(false);
            slashUsed = 0;
        }
        public void SetOverlay(bool on)
        {
            if (ownCanvas && overlay != null) overlay.enabled = on;
            if (!on) { trails.Clear(); HideOverlay(); }
        }
        public void BeginSlash()
        {
            float t = Time.unscaledTime;
            for (int i = trails.Count - 1; i >= 0; i--)
                if (t - trails[i].born > SLASH_LIFE) trails.RemoveAt(i);
        }
        public void Slash(string id, float x, float y, float face, float slashK, float flashK, float sweep)
        {
            if (slashK > 0.12f)
            {
                float t = Time.unscaledTime;
                if (trails.Count == 0 || t - lastSpawn >= SLASH_GAP)
                {
                    trails.Add(new Trail { p = new Vector2(x, y), face = face, born = t, flash = flashK, sweep = sweep, tint = TintOf(id), claw = IsClaw(id) });
                    lastSpawn = t;
                    if (trails.Count > 8) trails.RemoveAt(0);
                }
            }
            if (flashK > 0.25f) Event(3, x, y, now);
        }
        public void EndSlash()
        {
            BuildSlashTextures();
            EnsureOverlay();
            if (overlay != null && !overlay.enabled) overlay.enabled = true;
            if (cam == null) return;
            float t = Time.unscaledTime;
            slashUsed = 0;
            // Square quad sized so the baked arc (at r=0.78 of half-quad) has world radius ~0.70× killer size,
            // i.e. a ~1.2×-killer-wide 120° crescent sitting in front of the body, not over it.
            const float KILLER = 80f, ARC_R = 0.58f * KILLER, ARC_FRAC = 0.78f;
            float kScale = overlay != null && overlay.scaleFactor > 0 ? 1f / overlay.scaleFactor : 1f;
            float ppu = cam.pixelRect.height / (cam.orthographicSize * 2f) * kScale;
            float quad = (ARC_R / ARC_FRAC) * 2f * ppu;
            for (int i = 0; i < trails.Count; i++)
            {
                var tr = trails[i];
                float age = t - tr.born;
                float k = Mathf.Clamp01(1f - age / SLASH_LIFE);
                if (k <= 0.02f) continue;
                k = Mathf.SmoothStep(0f, 1f, k);
                PlaceOverlay(tr, k, quad, quad, false, 0f, 0f);
                if (tr.flash > 0.08f && k > 0.35f)
                {
                    float fx = tr.p.x + Mathf.Cos(tr.face) * ARC_R;
                    float fy = tr.p.y + Mathf.Sin(tr.face) * ARC_R;
                    float fs = 22f * ppu;
                    PlaceOverlay(tr, k * tr.flash * 0.55f, fs, fs, true, fx, fy);
                }
            }
            for (int i = slashUsed; i < uiSlots.Count; i++)
                if (uiSlots[i].go.activeSelf) uiSlots[i].go.SetActive(false);
            if (!loggedSlash && trails.Count > 0)
            {
                loggedSlash = true;
                Debug.Log("WW_GFX slash overlay trails=" + trails.Count + " ppu=" + ppu.ToString("0.00") + " shader=" + (slashUIMat != null && slashUIMat.shader != null ? slashUIMat.shader.name : "null"));
            }
        }
        void PlaceOverlay(Trail tr, float a, float w, float h, bool flash, float wx, float wy)
        {
            UISlot it = slashUsed < uiSlots.Count ? uiSlots[slashUsed] : MakeSlot();
            slashUsed++;
            float px = flash ? wx : tr.p.x, py = flash ? wy : tr.p.y;
            Vector3 sp = cam.WorldToScreenPoint(GfxRes.P(px, py));
            float ks = overlay.scaleFactor > 0 ? 1f / overlay.scaleFactor : 1f;
            it.rt.anchoredPosition = new Vector2(sp.x, sp.y) * ks;
            it.rt.sizeDelta = new Vector2(Mathf.Max(8f, w), Mathf.Max(8f, h));
            // trail copies keep the sweep they were born with; fading ones drift a little further
            float rot = flash ? 0f : -tr.face * Mathf.Rad2Deg - tr.sweep - (1f - a) * 10f;
            it.rt.localEulerAngles = new Vector3(0, 0, rot);
            var img = it.img;
            img.texture = flash ? flashTex : (tr.claw ? clawTex : slashTex);
            img.material = null;
            var col = flash ? new Color(1f, 1f, 1f, 1f) : Color.Lerp(Color.white, tr.tint, 0.35f);
            col.a = Mathf.Clamp01(a) * (flash ? 0.50f : 0.70f);
            img.color = col;
            it.go.SetActive(true);
            if (!loggedSlash)
            {
                loggedSlash = true;
                Debug.Log("WW_GFX slash PLACE sp=" + sp + " size=" + it.rt.sizeDelta + " a=" + a
                    + " tex=" + (img.texture ? img.texture.width + "x" + img.texture.height : "null")
                    + " parent=" + (it.go.transform.parent ? it.go.transform.parent.name : "null")
                    + " active=" + it.go.activeInHierarchy);
            }
        }

        public void Frame(float t, float dt)
        {
            now = t;
            foreach (var p in parts)
            {
                if (p.life <= 0) continue; p.life -= dt;
                if (p.life <= 0) { p.r.gameObject.SetActive(false); if (Random.value < 0.35f) Decal(p.p.x, p.p.y, p.size * 1.6f, 6, 0, 0.85f).life = 8f; continue; }
                p.p += p.v * dt; p.v *= Mathf.Max(0, 1 - dt * 5f);
                float k = p.life / p.max; p.r.transform.localPosition = GfxRes.P(p.p.x, p.p.y); p.r.transform.localScale = new Vector3(p.size * (0.6f + 0.4f * k), p.size * (0.6f + 0.4f * k), 1);
            }
            // blood is a visual only: it fades so it never becomes a lasting clue the original does not give
            foreach (var d in decals)
            {
                if (!d.r.gameObject.activeSelf || d.owner >= 0 || d.life <= 0) continue;
                float age = t - d.born; if (age < 0) { d.born = t; age = 0; }
                float k = Mathf.Clamp01((d.life - age) / Mathf.Min(3f, d.life * 0.5f));
                if (k <= 0) { d.r.gameObject.SetActive(false); continue; }
                if (k < 1) { d.mpb.SetColor(ID_Col, new Color(1, 1, 1, d.alpha * k)); d.r.SetPropertyBlock(d.mpb); }
            }
            // forget events that disappeared
            tmpKeys.Clear(); foreach (var kv in seen) if (t - kv.Value > 1.5f) tmpKeys.Add(kv.Key); foreach (var k in tmpKeys) seen.Remove(k);
        }
    }
}
