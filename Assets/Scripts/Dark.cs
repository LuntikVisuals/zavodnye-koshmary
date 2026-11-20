// renderDark (i_render.js) on the GPU: a half-res alpha mask cleared to the darkness colour, then light shapes are cut out
// with canvas 'destination-out' maths (shader WW/DarkCut, exact gradient stops). Upscaled bilinear exactly like the canvas.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static WW.JS;
using static WW.M;

namespace WW
{
    public static class Dark
    {
        public const float DKS = 0.5f;
        public static RenderTexture rt; static Mesh mesh; static Material mat; static CommandBuffer cb;
        static readonly List<Vector3> V = new List<Vector3>(); static readonly List<Vector4> U0 = new List<Vector4>(), U1 = new List<Vector4>(); static readonly List<int> T = new List<int>();
        static void Shape(List<Vector2> poly, float cx, float cy, float r, float a, int mode)
        {
            int b = V.Count; var u0 = new Vector4(cx, cy, 0, 0); var u1 = new Vector4(r, Mathf.Floor(Mathf.Clamp01(a) * 1000) + (mode == 1 ? 0.5f : 0), 0, 0);
            V.Add(new Vector3(cx, cy, 0)); U0.Add(u0); U1.Add(u1);
            foreach (var p in poly) { V.Add(new Vector3(p.x, p.y, 0)); U0.Add(u0); U1.Add(u1); }
            for (int i = 0; i < poly.Count; i++) { T.Add(b); T.Add(b + 1 + i); T.Add(b + 1 + (i + 1) % poly.Count); }
        }
        static readonly List<Vector2> tmp = new List<Vector2>();
        static List<Vector2> Circle(float x, float y, float r, int n = 40) { tmp.Clear(); for (int i = 0; i < n; i++) { float a = i * TAU / n; tmp.Add(new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r)); } return tmp; }
        static List<Vector2> Pts(List<float> p) { tmp.Clear(); for (int i = 0; i + 1 < p.Count; i += 2) tmp.Add(new Vector2(p[i], p[i + 1])); return tmp; }
        static List<Vector2> Pts(float[] p) { tmp.Clear(); for (int i = 0; i + 1 < p.Length; i += 2) tmp.Add(new Vector2(p[i], p[i + 1])); return tmp; }
        static void Flat(float x, float y, float w, float h, float a) { tmp.Clear(); tmp.Add(new Vector2(x, y)); tmp.Add(new Vector2(x + w, y)); tmp.Add(new Vector2(x + w, y + h)); tmp.Add(new Vector2(x, y + h)); Shape(tmp, x + w / 2, y + h / 2, 0, a, 0); }

        public static Texture Build(Game G, Ent Vw, Vis vis, float cx, float cy, float x0, float y0, float vw, float vh, int pw, int ph)
        {
            int w = Mathf.Max(2, Mathf.CeilToInt(pw * DKS)), h = Mathf.Max(2, Mathf.CeilToInt(ph * DKS));
            if (rt == null || rt.width != w || rt.height != h) { if (rt != null) rt.Release(); rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "WW_Dark" }; rt.Create(); }
            if (mat == null) { mat = new Material(Resources.Load<Shader>("Shaders/WWDarkCut")); mesh = new Mesh(); mesh.MarkDynamic(); cb = new CommandBuffer { name = "WW Dark" }; }
            V.Clear(); U0.Clear(); U1.Clear(); T.Clear();
            float br = Save.Set("bright", 1); float baseA = clamp(0.975f - (br - 1) * 0.16f, 0.82f, 0.995f);
            // explored memory
            float ea = 0.10f + 0.06f * br;
            int tx0 = Mathf.Max(0, Mathf.FloorToInt(x0 / TS)), ty0 = Mathf.Max(0, Mathf.FloorToInt(y0 / TS)), tx1 = Mathf.Min(MW - 1, Mathf.FloorToInt((x0 + vw) / TS)), ty1 = Mathf.Min(MH - 1, Mathf.FloorToInt((y0 + vh) / TS));
            for (int y = ty0; y <= ty1; y++) for (int x = tx0; x <= tx1; x++) if (G.explored[I(x, y)] != 0) Flat(x * TS, y * TS, TS, TS, ea);
            foreach (var l in LAMPS) { if (l.cur < 0.03f) continue; if (l.x + l.r < x0 || l.x - l.r > x0 + vw || l.y + l.r < y0 || l.y - l.r > y0 + vh) continue; Shape(Pts(l.pts), l.x, l.y, l.r, Mathf.Min(1, l.cur * br * 0.78f), 0); }
            if (G.outage <= 0) foreach (var g in STATIC_GLOW) Shape(Circle(g.x, g.y, g.z), g.x, g.y, g.z, g.w * (0.8f + 0.2f * Mathf.Sin(G.t * 7 + g.x)), 0);
            foreach (var g in G.gens) { if (g.done) Shape(Circle(g.x, g.y, 95), g.x, g.y, 95, 0.6f, 0); else if (g.rep > 0 || g.prog > 0) Shape(Circle(g.x, g.y, 40), g.x, g.y, 40, 0.3f, 0); }
            if (G.power) foreach (var g in G.gates) { float a = g.open ? 0.8f : 0.45f * (0.6f + 0.4f * Mathf.Sin(G.t * 6)); Shape(Circle(g.lx, g.ly, 130), g.lx, g.ly, 130, a, 0); }
            foreach (var f in G.fx)
            {
                if (f.type == "flash") { float a = Mathf.Max(0, 1 - f.t / 0.5f); float r = f.r != 0 ? f.r : 150; if (a > 0) Shape(Circle(f.x, f.y, r), f.x, f.y, r, a, 0); }
                if (f.type == "cone") { float a = Mathf.Max(0, 1 - f.t / 0.4f); if (a > 0) { tmp.Clear(); tmp.Add(new Vector2(f.x, f.y)); for (int i = 0; i <= 16; i++) { float an = f.a - 0.5f + i / 16f; tmp.Add(new Vector2(f.x + Mathf.Cos(an) * 260, f.y + Mathf.Sin(an) * 260)); } Shape(tmp, f.x, f.y, 260, a, 0); } }
            }
            foreach (var o in G.surv)
            {
                if (o == Vw || o.state != "normal" || (o.invis > 0 && G.role == 'k')) continue; if (dxy(o.x, o.y, cx, cy) > vw) continue;
                var ov = Dr.computeVision(o, null, 20, 0); Shape(Pts(ov.cone), o.x, o.y, ov.len, 0.7f, 0); Shape(Circle(o.x, o.y, 40), o.x, o.y, 40, 0.5f, 0);
            }
            Shape(Pts(vis.cone), Vw.x, Vw.y, vis.len, 1, 0);
            Shape(Pts(vis.circ), Vw.x, Vw.y, vis.near * 1.25f, 1, 0);
            mesh.Clear(); mesh.SetVertices(V); mesh.SetUVs(0, U0); mesh.SetUVs(1, U1); mesh.indexFormat = V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16; mesh.SetTriangles(T, 0, false);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f);
            var col = G.role == 'k' ? new Color(8 / 255f, 0, 3 / 255f, baseA) : new Color(0, 0, 0, baseA);
            cb.Clear(); cb.SetRenderTarget(rt); cb.ClearRenderTarget(false, true, col);
            var proj = GL.GetGPUProjectionMatrix(Matrix4x4.Ortho(x0, x0 + vw, y0 + vh, y0, -1, 1), true);
            cb.SetViewProjectionMatrices(Matrix4x4.identity, proj); cb.DrawMesh(mesh, Matrix4x4.identity, mat, 0, 0);
            Graphics.ExecuteCommandBuffer(cb);
            return rt;
        }
    }
}
