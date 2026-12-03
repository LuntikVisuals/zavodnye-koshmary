// WW engine graphics: shared resources (shader, materials, textures, mesh building).
using System.Collections.Generic;
using UnityEngine;
namespace WW.Gfx
{
    public static class GfxRes
    {
        static Shader lit; static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static readonly Dictionary<string, Texture2D> texs = new Dictionary<string, Texture2D>();
        public static Shader Lit => lit != null ? lit : (lit = Resources.Load<Shader>("gfx/WWLit2D"));
        public static Texture2D Tex(string name)
        {
            if (texs.TryGetValue(name, out var t)) return t;
            t = Resources.Load<Texture2D>("gfx/" + name); texs[name] = t;
            if (t == null) Debug.LogWarning("WW_GFX missing texture " + name);
            return t;
        }
        // material for a surface set: gfx/tex/<set>_c + _n
        public static Material Surface(string set) => Mat("tex/" + set);
        public static Material Mat(string basePath, bool premul = false)
        {
            string key = basePath + (premul ? "#p" : "");
            if (mats.TryGetValue(key, out var m)) return m;
            m = new Material(Lit) { name = key };
            var c = Tex(basePath + "_c"); if (c != null) m.SetTexture("_MainTex", c);
            var n = Resources.Load<Texture2D>("gfx/" + basePath + "_n"); if (n != null) m.SetTexture("_NormalMap", n);
            var e = Resources.Load<Texture2D>("gfx/" + basePath + "_e"); if (e != null) m.SetTexture("_EmisTex", e);
            if (premul) { m.SetFloat("_SrcBlend", 1); m.SetFloat("_DstBlend", 10); }
            mats[key] = m; return m;
        }
        // drop a cached surface (skin sheets) so only owned/equipped art stays in memory
        public static void Evict(string basePath)
        {
            foreach (var suf in new[] { "", "#p" })
            {
                string k = basePath + suf;
                if (mats.TryGetValue(k, out var m)) { if (m != null) Object.Destroy(m); mats.Remove(k); }
            }
            foreach (var suf in new[] { "_c", "_n", "_e" })
            {
                string k = basePath + suf;
                if (texs.TryGetValue(k, out var t))
                {
                    texs.Remove(k);
                    if (t != null) Resources.UnloadAsset(t);
                }
            }
        }
        public static Material Plain(string key, Texture tex, bool premul)
        {
            if (mats.TryGetValue(key, out var m)) { if (tex != null && m.mainTexture != tex) m.mainTexture = tex; return m; }
            m = new Material(Lit) { name = key }; if (tex != null) m.mainTexture = tex;
            if (premul) { m.SetFloat("_SrcBlend", 1); m.SetFloat("_DstBlend", 10); }
            mats[key] = m; return m;
        }
        static Texture2D white, grad;
        public static Texture2D White { get { if (white == null) { white = new Texture2D(2, 2); white.SetPixels32(new[] { new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255) }); white.Apply(); } return white; } }
        // vertical alpha gradient: v=1 opaque -> v=0 transparent
        public static Texture2D Grad { get { if (grad == null) { grad = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) { float a = Mathf.Pow(i / 63f, 1.6f); grad.SetPixel(0, i, new Color(1, 1, 1, a)); } grad.Apply(); } return grad; } }
        public static Vector3 P(float x, float y, float z = 0) => new Vector3(x, -y, z);
        public static Color Hex(string h, float a = 1)
        {
            if (string.IsNullOrEmpty(h)) return Color.gray; if (h[0] == '#') h = h.Substring(1);
            if (h.Length == 3) h = "" + h[0] + h[0] + h[1] + h[1] + h[2] + h[2];
            int n = System.Convert.ToInt32(h.Substring(0, 6), 16); return new Color(((n >> 16) & 255) / 255f, ((n >> 8) & 255) / 255f, (n & 255) / 255f, a);
        }
        public static Color Int(int n, float a = 1) => new Color(((n >> 16) & 255) / 255f, ((n >> 8) & 255) / 255f, (n & 255) / 255f, a);
        public static GameObject MeshObj(string name, Transform parent, Mesh mesh, Material m, int order)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.sortingOrder = order;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            return go;
        }
        static Mesh quad;
        // unit quad centred on the origin, uv 0..1 (v up)
        public static Mesh Quad { get { if (quad == null) { var b = new MB(); b.Quad(-0.5f, -0.5f, 0.5f, 0.5f, 0, 1, 1, 0, Color.white); quad = b.Build("quad"); } return quad; } }
    }
    // mesh builder in GAME coordinates (x right, y down); stores Unity vertices (x, -y)
    public class MB
    {
        public readonly List<Vector3> v = new List<Vector3>(); public readonly List<Vector2> uv = new List<Vector2>(); public readonly List<Color> c = new List<Color>(); public readonly List<int> t = new List<int>();
        public int Count => v.Count;
        // quad (x0,y0)-(x1,y1) with uv (u0,v0) at top-left and (u1,v1) at bottom-right
        public void Quad(float x0, float y0, float x1, float y1, float u0, float v0, float u1, float v1, Color col)
        {
            int b = v.Count;
            v.Add(new Vector3(x0, -y0)); v.Add(new Vector3(x1, -y0)); v.Add(new Vector3(x1, -y1)); v.Add(new Vector3(x0, -y1));
            uv.Add(new Vector2(u0, v0)); uv.Add(new Vector2(u1, v0)); uv.Add(new Vector2(u1, v1)); uv.Add(new Vector2(u0, v1));
            c.Add(col); c.Add(col); c.Add(col); c.Add(col);
            t.Add(b); t.Add(b + 1); t.Add(b + 2); t.Add(b); t.Add(b + 2); t.Add(b + 3);
        }
        // world-mapped quad: uv = world position / repeat (v up)
        public void QuadW(float x0, float y0, float x1, float y1, float rep, Color col, float ou = 0, float ov = 0)
            => Quad(x0, y0, x1, y1, x0 / rep + ou, -y0 / rep + ov, x1 / rep + ou, -y1 / rep + ov, col);
        public void QuadGrad(float x0, float y0, float x1, float y1, Color top, Color bottom)
        {
            int b = v.Count;
            v.Add(new Vector3(x0, -y0)); v.Add(new Vector3(x1, -y0)); v.Add(new Vector3(x1, -y1)); v.Add(new Vector3(x0, -y1));
            for (int i = 0; i < 4; i++) uv.Add(new Vector2(0.5f, 0.5f));
            c.Add(top); c.Add(top); c.Add(bottom); c.Add(bottom);
            t.Add(b); t.Add(b + 1); t.Add(b + 2); t.Add(b); t.Add(b + 2); t.Add(b + 3);
        }
        public Mesh Build(string name)
        {
            var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetColors(c); m.SetTriangles(t, 0);
            var n = new Vector3[v.Count]; var tg = new Vector4[v.Count]; for (int i = 0; i < n.Length; i++) { n[i] = new Vector3(0, 0, -1); tg[i] = new Vector4(1, 0, 0, -1); }
            m.normals = n; m.tangents = tg; m.RecalculateBounds(); return m;
        }
    }
}
