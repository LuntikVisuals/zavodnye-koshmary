// A small immediate-mode emulation of the HTML Canvas 2D API on top of UI Toolkit (Painter2D + custom meshes + DrawText),
// so the original HUD / minigame / menu drawing code can be ported line by line and stays vector-sharp at any resolution.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;

namespace WW
{
    /// a canvas fillStyle/strokeStyle value: CSS colour string, Color, or gradient
    public struct Paint
    {
        public Color c; public Grad g;
        public static implicit operator Paint(string s) => new Paint { c = JS.col(s) };
        public static implicit operator Paint(Color c) => new Paint { c = c };
        public static implicit operator Paint(Grad g) => new Paint { g = g };
    }
    public class Grad
    {
        public bool radial; public float x0, y0, r0, x1, y1, r1; public List<Cv.Stop> st = new List<Cv.Stop>();
        Vector2 d0, d1; float dr0, dr1; Cv.Stop[] arr;
        public void addColorStop(float o, Paint c) { st.Add(new Cv.Stop(o, c.c)); arr = null; }
        internal void Fix(Cv cv) { d0 = cv.Tp(x0, y0); d1 = cv.Tp(x1, y1); float k = cv.ScP; dr0 = r0 * k; dr1 = r1 * k; }
        internal Color Mid() => st.Count > 0 ? st[0].c : Color.clear;
        internal Color At(Vector2 p)
        {
            if (arr == null) { st.Sort((a, b) => a.o.CompareTo(b.o)); arr = st.ToArray(); }
            if (arr.Length == 0) return Color.clear; float t;
            if (radial)
            {   // exact two-circle canvas radial gradient: |p - c(t)| = r(t), largest t with r(t) >= 0
                Vector2 cd = d1 - d0, pd = p - d0; float dr = dr1 - dr0;
                float a = Vector2.Dot(cd, cd) - dr * dr, b = Vector2.Dot(pd, cd) + dr0 * dr, c = Vector2.Dot(pd, pd) - dr0 * dr0;
                if (Mathf.Abs(a) < 1e-4f) t = Mathf.Abs(b) > 1e-6f ? c / (2 * b) : 0;
                else { float disc = b * b - a * c; if (disc < 0) return Color.clear; float sq = Mathf.Sqrt(disc); t = (b + sq) / a; if (dr0 + t * dr < 0) t = (b - sq) / a; }
            }
            else { var ax = d1 - d0; float L = ax.sqrMagnitude; t = L > 1e-6f ? Vector2.Dot(p - d0, ax) / L : 0; }
            return Cv.Sample(arr, Mathf.Clamp01(t));
        }
    }
    public class Cv
    {
        struct St { public float a, b, c, d, e, f; public Color fill, stroke; public Grad gfill; public float lw, alpha; public string font, align, baseline; public bool round; public Rect? clip; }
        St s; readonly Stack<St> stack = new Stack<St>();
        public MeshGenerationContext mgc; Painter2D p;
        readonly List<List<Vector2>> path = new List<List<Vector2>>(); readonly List<bool> closed = new List<bool>(); List<Vector2> cur; Vector2 last;
        public static Dictionary<string, FontAsset> fonts = new Dictionary<string, FontAsset>();
        public float scale = 1; // device px per css px (root)
        public El canvasEl; public El canvas => canvasEl;

        public void Begin(MeshGenerationContext m, float rootScale)
        {
            mgc = m; p = m.painter2D; scale = rootScale; stack.Clear();
            s = new St { a = rootScale, d = rootScale, fill = Color.black, stroke = Color.black, lw = 1, alpha = 1, font = "10px sans-serif", align = "start", baseline = "alphabetic" };
            path.Clear(); closed.Clear(); cur = null;
        }
        // ---- state ----
        public Color fillStyle { get => s.fill; set => s.fill = value; }
        public Color strokeStyle { get => s.stroke; set => s.stroke = value; }
        public Paint fillCol { set { s.gfill = value.g; if (value.g != null) { value.g.Fix(this); } else s.fill = value.c; } }
        public Paint strokeCol { set => s.stroke = value.g != null ? value.g.Mid() : value.c; }
        public string globalCompositeOperation { get; set; } = "source-over";
        public float shadowBlur { get; set; }
        public Paint shadowColor { set { } }
        public Grad createRadialGradient(float x0, float y0, float r0, float x1, float y1, float r1) => new Grad { radial = true, x0 = x0, y0 = y0, r0 = r0, x1 = x1, y1 = y1, r1 = r1 };
        public Grad createLinearGradient(float x0, float y0, float x1, float y1) => new Grad { x0 = x0, y0 = y0, x1 = x1, y1 = y1 };
        internal Vector2 Tp(float x, float y) => T(x, y); internal float ScP => Sc;
        public float lineWidth { get => s.lw; set => s.lw = value; }
        public float globalAlpha { get => s.alpha; set => s.alpha = value; }
        public string font { get => s.font; set => s.font = value; }
        public string textAlign { get => s.align; set => s.align = value; }
        public string textBaseline { get => s.baseline; set => s.baseline = value; }
        public string lineCap { set => s.round = value == "round"; }
        public void save() => stack.Push(s);
        public void restore() { if (stack.Count > 0) s = stack.Pop(); }
        public void translate(float x, float y) { s.e += s.a * x + s.c * y; s.f += s.b * x + s.d * y; }
        public void scaleBy(float sx, float sy) { s.a *= sx; s.b *= sx; s.c *= sy; s.d *= sy; }
        public void rotate(float r) { float cs = Mathf.Cos(r), sn = Mathf.Sin(r); float a = s.a * cs + s.c * sn, b = s.b * cs + s.d * sn, c = -s.a * sn + s.c * cs, d = -s.b * sn + s.d * cs; s.a = a; s.b = b; s.c = c; s.d = d; }
        public void setTransform(float a, float b, float c, float d, float e, float f) { s.a = a * scale; s.b = b * scale; s.c = c * scale; s.d = d * scale; s.e = e * scale; s.f = f * scale; }
        /// rectangular clip (axis aligned, in current transform) — used instead of canvas clip()
        /// canvas clip(): axis-aligned bbox of the current path (all WW clips are rects)
        public void clip() { float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; foreach (var l in path) foreach (var v in l) { x0 = Mathf.Min(x0, v.x); y0 = Mathf.Min(y0, v.y); x1 = Mathf.Max(x1, v.x); y1 = Mathf.Max(y1, v.y); } if (x1 >= x0) s.clip = Rect.MinMaxRect(x0, y0, x1, y1); }
        public void clipRect(float x, float y, float w, float h) { var p0 = T(x, y); var p1 = T(x + w, y + h); s.clip = Rect.MinMaxRect(Mathf.Min(p0.x, p1.x), Mathf.Min(p0.y, p1.y), Mathf.Max(p0.x, p1.x), Mathf.Max(p0.y, p1.y)); }
        Vector2 T(float x, float y) => new Vector2(s.a * x + s.c * y + s.e, s.b * x + s.d * y + s.f);
        float Sc => Mathf.Sqrt(Mathf.Abs(s.a * s.d - s.b * s.c));
        Color A(Color c) { c.a *= s.alpha; return c; }
        // ---- path ----
        public void beginPath() { path.Clear(); closed.Clear(); cur = null; }
        public void moveTo(float x, float y) { cur = new List<Vector2> { T(x, y) }; path.Add(cur); closed.Add(false); last = new Vector2(x, y); }
        public void lineTo(float x, float y) { if (cur == null) { moveTo(x, y); return; } cur.Add(T(x, y)); last = new Vector2(x, y); }
        public void closePath() { if (cur != null) { closed[closed.Count - 1] = true; var f = cur[0]; cur = new List<Vector2> { f }; path.Add(cur); closed.Add(false); } }
        public void arc(float x, float y, float r, float a0, float a1, bool ccw = false)
        {
            float sweep = a1 - a0;
            if (!ccw) { if (sweep >= Mathf.PI * 2) sweep = Mathf.PI * 2; else { sweep %= Mathf.PI * 2; if (sweep < 0) sweep += Mathf.PI * 2; } }
            else { if (-sweep >= Mathf.PI * 2) sweep = -Mathf.PI * 2; else { sweep %= Mathf.PI * 2; if (sweep > 0) sweep -= Mathf.PI * 2; } }
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(sweep) * Mathf.Sqrt(Mathf.Max(1, r * Sc)) * 1.6f), 4, 160);
            for (int i = 0; i <= n; i++) { float a = a0 + sweep * i / n; float px = x + Mathf.Cos(a) * r, py = y + Mathf.Sin(a) * r; if (cur == null) moveTo(px, py); else lineTo(px, py); }
        }
        public void ellipse(float x, float y, float rx, float ry, float rot, float a0, float a1, bool ccw = false)
        {
            float sweep = a1 - a0; if (Mathf.Abs(sweep) > Mathf.PI * 2) sweep = Mathf.Sign(sweep) * Mathf.PI * 2; if (ccw && sweep > 0) sweep -= Mathf.PI * 2;
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Abs(sweep) * Mathf.Sqrt(Mathf.Max(1, Mathf.Max(rx, ry) * Sc)) * 1.6f), 6, 160);
            float cr = Mathf.Cos(rot), sr = Mathf.Sin(rot);
            for (int i = 0; i <= n; i++) { float a = a0 + sweep * i / n; float ex = Mathf.Cos(a) * rx, ey = Mathf.Sin(a) * ry; float px = x + ex * cr - ey * sr, py = y + ex * sr + ey * cr; if (cur == null) moveTo(px, py); else lineTo(px, py); }
        }
        public void rect(float x, float y, float w, float h) { moveTo(x, y); lineTo(x + w, y); lineTo(x + w, y + h); lineTo(x, y + h); closePath(); }
        public void rrect(float x, float y, float w, float h, float r)
        {
            r = Mathf.Min(r, Mathf.Min(Mathf.Abs(w), Mathf.Abs(h)) / 2);
            moveTo(x + r, y); lineTo(x + w - r, y); arcRaw(x + w - r, y + r, r, -Mathf.PI / 2, 0); lineTo(x + w, y + h - r); arcRaw(x + w - r, y + h - r, r, 0, Mathf.PI / 2);
            lineTo(x + r, y + h); arcRaw(x + r, y + h - r, r, Mathf.PI / 2, Mathf.PI); lineTo(x, y + r); arcRaw(x + r, y + r, r, Mathf.PI, Mathf.PI * 1.5f); closePath();
        }
        void arcRaw(float x, float y, float r, float a0, float a1) { int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max(1, r * Sc)) * 2.5f), 3, 40); for (int i = 0; i <= n; i++) { float a = a0 + (a1 - a0) * i / n; lineTo(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r); } }
        public void bezierCurveTo(float c1x, float c1y, float c2x, float c2y, float x, float y)
        {
            var p0 = last; int n = 20;
            for (int i = 1; i <= n; i++) { float t = i / (float)n, u = 1 - t; float px = u * u * u * p0.x + 3 * u * u * t * c1x + 3 * u * t * t * c2x + t * t * t * x; float py = u * u * u * p0.y + 3 * u * u * t * c1y + 3 * u * t * t * c2y + t * t * t * y; lineTo(px, py); }
        }
        public void quadraticCurveTo(float cx, float cy, float x, float y)
        {
            var p0 = last; int n = 14;
            for (int i = 1; i <= n; i++) { float t = i / (float)n, u = 1 - t; lineTo(u * u * p0.x + 2 * u * t * cx + t * t * x, u * u * p0.y + 2 * u * t * cy + t * t * y); }
        }
        bool Clipped(out Rect cr) { cr = s.clip ?? default; return s.clip.HasValue; }
        public void fill()
        {
            if (s.gfill != null) { FillGrad(); return; }
            var col = A(s.fill); if (col.a <= 0.001f) return;
            p.fillColor = col; p.BeginPath(); bool any = false;
            for (int i = 0; i < path.Count; i++) { var l = ClipPoly(path[i]); if (l.Count < 3) continue; p.MoveTo(l[0]); for (int j = 1; j < l.Count; j++) p.LineTo(l[j]); p.ClosePath(); any = true; }
            if (any) p.Fill(FillRule.NonZero);
        }
        public void stroke()
        {
            var col = A(s.stroke); if (col.a <= 0.001f) return;
            p.strokeColor = col; p.lineWidth = Mathf.Max(0.5f, s.lw * Sc); p.lineCap = s.round ? LineCap.Round : LineCap.Butt; p.lineJoin = LineJoin.Round; p.BeginPath(); bool any = false;
            for (int i = 0; i < path.Count; i++) { var l = path[i]; if (l.Count < 2) continue; p.MoveTo(l[0]); for (int j = 1; j < l.Count; j++) p.LineTo(l[j]); if (closed[i]) p.ClosePath(); any = true; }
            if (any) p.Stroke();
        }
        List<Vector2> ClipPoly(List<Vector2> l)
        {
            if (!s.clip.HasValue) return l; var r = s.clip.Value; var o = l;
            o = ClipEdge(o, v => v.x >= r.xMin, (a, b) => Lx(a, b, r.xMin)); o = ClipEdge(o, v => v.x <= r.xMax, (a, b) => Lx(a, b, r.xMax));
            o = ClipEdge(o, v => v.y >= r.yMin, (a, b) => Ly(a, b, r.yMin)); o = ClipEdge(o, v => v.y <= r.yMax, (a, b) => Ly(a, b, r.yMax)); return o;
        }
        static Vector2 Lx(Vector2 a, Vector2 b, float x) { float t = (x - a.x) / (b.x - a.x); return new Vector2(x, a.y + (b.y - a.y) * t); }
        static Vector2 Ly(Vector2 a, Vector2 b, float y) { float t = (y - a.y) / (b.y - a.y); return new Vector2(a.x + (b.x - a.x) * t, y); }
        static List<Vector2> ClipEdge(List<Vector2> l, Func<Vector2, bool> ins, Func<Vector2, Vector2, Vector2> isect)
        {
            var o = new List<Vector2>(); if (l.Count == 0) return o; var S = l[l.Count - 1];
            foreach (var E in l) { if (ins(E)) { if (!ins(S)) o.Add(isect(S, E)); o.Add(E); } else if (ins(S)) o.Add(isect(S, E)); S = E; }
            return o;
        }
        public void fillRect(float x, float y, float w, float h)
        {
            if (s.gfill != null) { beginPath(); rect(x, y, w, h); FillGrad(); beginPath(); return; }
            var col = A(s.fill); if (col.a <= 0.001f) return;
            if (s.b == 0 && s.c == 0) { var p0 = T(x, y); var p1 = T(x + w, y + h); Quad(p0.x, p0.y, p1.x, p1.y, col, col, col, col); return; }
            beginPath(); rect(x, y, w, h); fill(); beginPath();
        }
        public void strokeRect(float x, float y, float w, float h) { beginPath(); rect(x, y, w, h); stroke(); beginPath(); }
        public void clearRect(float x, float y, float w, float h) { }
        // ---- gradients (exact, via vertex colours) ----
        public void Quad(float x0, float y0, float x1, float y1, Color c00, Color c10, Color c11, Color c01)
        {
            if (x1 < x0) { (x0, x1) = (x1, x0); (c00, c10) = (c10, c00); (c01, c11) = (c11, c01); }
            if (y1 < y0) { (y0, y1) = (y1, y0); (c00, c01) = (c01, c00); (c10, c11) = (c11, c10); }
            if (s.clip.HasValue) { var r = s.clip.Value; float nx0 = Mathf.Max(x0, r.xMin), ny0 = Mathf.Max(y0, r.yMin), nx1 = Mathf.Min(x1, r.xMax), ny1 = Mathf.Min(y1, r.yMax); if (nx1 <= nx0 || ny1 <= ny0) return; x0 = nx0; y0 = ny0; x1 = nx1; y1 = ny1; }
            var md = mgc.Allocate(4, 6);
            md.SetNextVertex(new Vertex { position = new Vector3(x0, y0, Vertex.nearZ), tint = c00 });
            md.SetNextVertex(new Vertex { position = new Vector3(x1, y0, Vertex.nearZ), tint = c10 });
            md.SetNextVertex(new Vertex { position = new Vector3(x1, y1, Vertex.nearZ), tint = c11 });
            md.SetNextVertex(new Vertex { position = new Vector3(x0, y1, Vertex.nearZ), tint = c01 });
            md.SetNextIndex(0); md.SetNextIndex(1); md.SetNextIndex(2); md.SetNextIndex(0); md.SetNextIndex(2); md.SetNextIndex(3);
        }
        public struct Stop { public float o; public Color c; public Stop(float o, string c) { this.o = o; this.c = JS.col(c); } public Stop(float o, Color c) { this.o = o; this.c = c; } }
        /// fill rect x,y,w,h with a vertical (dir 1) or horizontal (dir 0) linear gradient from g0 to g1 (in local units)
        public void fillLinear(float x, float y, float w, float h, bool vertical, float g0, float g1, params Stop[] st)
        {
            // split into bands at stops
            var cuts = new List<float> { 0, 1 }; foreach (var q in st) { float pos = (g0 + (g1 - g0) * q.o - (vertical ? y : x)) / (vertical ? h : w); if (pos > 0 && pos < 1) cuts.Add(pos); }
            cuts.Sort();
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float u0 = cuts[i], u1 = cuts[i + 1]; if (u1 - u0 < 1e-4f) continue;
                Color ca = A(Sample(st, ((vertical ? y + h * u0 : x + w * u0) - g0) / (g1 - g0))), cb = A(Sample(st, ((vertical ? y + h * u1 : x + w * u1) - g0) / (g1 - g0)));
                if (vertical) { var p0 = T(x, y + h * u0); var p1 = T(x + w, y + h * u1); Quad(p0.x, p0.y, p1.x, p1.y, ca, ca, cb, cb); }
                else { var p0 = T(x + w * u0, y); var p1 = T(x + w * u1, y + h); Quad(p0.x, p0.y, p1.x, p1.y, ca, cb, cb, ca); }
            }
        }
        public static Color Sample(Stop[] st, float t)
        {
            if (t <= st[0].o) return st[0].c; if (t >= st[st.Length - 1].o) return st[st.Length - 1].c;
            for (int i = 0; i + 1 < st.Length; i++) if (t <= st[i + 1].o) { float k = (t - st[i].o) / Mathf.Max(1e-5f, st[i + 1].o - st[i].o); return Color.Lerp(st[i].c, st[i + 1].c, k); }
            return st[st.Length - 1].c;
        }
        /// radial gradient disc (r0 inner radius of gradient start, r1 outer) — like createRadialGradient(x,y,r0,x,y,r1) filled over arc(x,y,R)
        public void fillRadial(float x, float y, float r0, float r1, float R, params Stop[] st)
        {
            int seg = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(Mathf.Max(1, R * Sc)) * 4), 16, 96);
            var rings = new List<float> { 0 }; foreach (var q in st) { float rr = r0 + (r1 - r0) * q.o; if (rr > 0 && rr < R) rings.Add(rr); }
            for (int i = 1; i <= 6; i++) { float rr = r0 + (r1 - r0) * i / 7f; if (rr > 0 && rr < R) rings.Add(rr); }
            rings.Add(R); rings.Sort();
            int nr = rings.Count; var md = mgc.Allocate(nr * seg, (nr - 1) * seg * 6);
            for (int ri = 0; ri < nr; ri++)
            {
                float rr = rings[ri]; var c = A(Sample(st, r1 - r0 > 0 ? (rr - r0) / (r1 - r0) : 1));
                for (int k = 0; k < seg; k++) { float a = k * Mathf.PI * 2 / seg; var pt = T(x + Mathf.Cos(a) * rr, y + Mathf.Sin(a) * rr); md.SetNextVertex(new Vertex { position = new Vector3(pt.x, pt.y, Vertex.nearZ), tint = c }); }
            }
            for (int ri = 0; ri + 1 < nr; ri++) for (int k = 0; k < seg; k++)
                {
                    ushort a0 = (ushort)(ri * seg + k), a1 = (ushort)(ri * seg + (k + 1) % seg), b0 = (ushort)((ri + 1) * seg + k), b1 = (ushort)((ri + 1) * seg + (k + 1) % seg);
                    md.SetNextIndex(a0); md.SetNextIndex(b0); md.SetNextIndex(b1); md.SetNextIndex(a0); md.SetNextIndex(b1); md.SetNextIndex(a1);
                }
        }
        // ---- gradient fills: fan-triangulate each subpath (device space) and colour a subdivided grid by sampling the gradient ----
        void FillGrad()
        {
            var g = s.gfill; float al = s.alpha;
            for (int i = 0; i < path.Count; i++)
            {
                var l = ClipPoly(path[i]); int n = l.Count; if (n < 3) continue;
                Vector2 c0 = Vector2.zero; foreach (var v in l) c0 += v; c0 /= n;
                int sub = g.radial ? 5 : 3; // grid subdivision per triangle
                int per = (sub + 1) * (sub + 2) / 2; var md = mgc.Allocate(per * n, sub * sub * 3 * n);
                int baseV = 0;
                for (int k = 0; k < n; k++)
                {
                    Vector2 A0 = c0, B0 = l[k], C0 = l[(k + 1) % n];
                    for (int r = 0; r <= sub; r++) for (int q = 0; q <= sub - r; q++)
                        {
                            float u = r / (float)sub, v = q / (float)sub; var pt = A0 + (B0 - A0) * u + (C0 - A0) * v;
                            var col = g.At(pt); col.a *= al; md.SetNextVertex(new Vertex { position = new Vector3(pt.x, pt.y, Vertex.nearZ), tint = col });
                        }
                    int Id(int r, int q) { int idx = 0; for (int rr = 0; rr < r; rr++) idx += sub + 1 - rr; return baseV + idx + q; }
                    for (int r = 0; r < sub; r++) for (int q = 0; q < sub - r; q++)
                        {
                            md.SetNextIndex((ushort)Id(r, q)); md.SetNextIndex((ushort)Id(r + 1, q)); md.SetNextIndex((ushort)Id(r, q + 1));
                            if (q < sub - r - 1) { md.SetNextIndex((ushort)Id(r + 1, q)); md.SetNextIndex((ushort)Id(r + 1, q + 1)); md.SetNextIndex((ushort)Id(r, q + 1)); }
                            else { md.SetNextIndex((ushort)Id(r, q)); md.SetNextIndex((ushort)Id(r, q)); md.SetNextIndex((ushort)Id(r, q)); }
                        }
                    baseV += per;
                }
            }
        }
        // ---- images ----
        /// drawImage(img, dx,dy,dw,dh) with optional source uv rect (0..1, y from top)
        public void drawImage(Texture tex, float x, float y, float w, float h, float u0 = 0, float v0 = 0, float u1 = 1, float v1 = 1)
        {
            if (tex == null) return; var col = new Color(1, 1, 1, s.alpha); if (col.a <= 0.001f) return;
            var p00 = T(x, y); var p10 = T(x + w, y); var p11 = T(x + w, y + h); var p01 = T(x, y + h);
            var md = mgc.Allocate(4, 6, tex);
            Vector2 UV(float u, float v) => new Vector2(u, 1 - v); // renderer remaps atlas regions itself
            md.SetNextVertex(new Vertex { position = new Vector3(p00.x, p00.y, Vertex.nearZ), tint = col, uv = UV(u0, v0) });
            md.SetNextVertex(new Vertex { position = new Vector3(p10.x, p10.y, Vertex.nearZ), tint = col, uv = UV(u1, v0) });
            md.SetNextVertex(new Vertex { position = new Vector3(p11.x, p11.y, Vertex.nearZ), tint = col, uv = UV(u1, v1) });
            md.SetNextVertex(new Vertex { position = new Vector3(p01.x, p01.y, Vertex.nearZ), tint = col, uv = UV(u0, v1) });
            md.SetNextIndex(0); md.SetNextIndex(1); md.SetNextIndex(2); md.SetNextIndex(0); md.SetNextIndex(2); md.SetNextIndex(3);
        }
        /// image centred at (x,y) of world size w×h (e.g. baked sprite drawn like the canvas original)
        public void drawImageC(Texture tex, float x, float y, float w, float h) => drawImage(tex, x - w / 2, y - h / 2, w, h);
        public void setLineDash(float[] d) { }
        // ---- text ----
        public static FontAsset FA(string key)
        {
            if (fonts.TryGetValue(key, out var f) && f != null) return f;
            var ttf = Resources.Load<Font>("Fonts/" + key);
            f = FontAsset.CreateFontAsset(ttf); f.atlasPopulationMode = AtlasPopulationMode.Dynamic; fonts[key] = f; return f;
        }
        (FontAsset fa, float px) ParseFont()
        {
            string fnt = s.font; float px = 10; bool bold = fnt.Contains("bold") || fnt.Contains("800") || fnt.Contains("900") || fnt.Contains("700");
            var m = System.Text.RegularExpressions.Regex.Match(fnt, @"([\d.]+)px"); if (m.Success) px = float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            string key = fnt.Contains("monospace") ? "DejaVuSansMono" : fnt.Contains("Impact") || fnt.Contains("Black") ? "DejaVuSans-Bold" : fnt.Contains("serif") && !fnt.Contains("sans") ? "NotoSerif-Bold" : bold ? "Roboto-700" : "Roboto-400";
            return (FA(key), px);
        }
        public float measureText(string t) { var (fa, px) = ParseFont(); return Measure(fa, t, px); }
        static float Measure(FontAsset fa, string t, float px)
        {
            if (string.IsNullOrEmpty(t)) return 0; fa.TryAddCharacters(t, out _);
            float k = px / fa.faceInfo.pointSize, w = 0;
            foreach (var ch in t) { if (fa.characterLookupTable.TryGetValue(ch, out var c)) w += c.glyph.metrics.horizontalAdvance * k; else w += px * 0.5f; }
            return w;
        }
        public void fillText(string t, float x, float y)
        {
            if (string.IsNullOrEmpty(t)) return; var col = A(s.fill); if (col.a <= 0.001f) return;
            var (fa, px) = ParseFont(); float w = Measure(fa, t, px);
            float dx = s.align == "center" ? -w / 2 : (s.align == "right" || s.align == "end") ? -w : 0;
            var fi = fa.faceInfo; float k = px / fi.pointSize; float asc = fi.ascentLine * k, desc = -fi.descentLine * k;
            // DrawText positions the top of the line box; convert from canvas baselines
            float top = s.baseline == "top" ? 0 : s.baseline == "middle" ? -(asc + desc) / 2 + (asc - fi.capLine * k) * 0.0f - (asc - desc) * 0.0f : s.baseline == "bottom" ? -(asc + desc) : -asc;
            if (s.baseline == "middle") top = -asc + (fi.capLine * k) / 2 + 0.5f * px * 0.0f;
            var p0 = T(x + dx, y + top); float sc = Sc;
            mgc.DrawText(t, p0, px * sc, col, fa);
        }
    }
}
