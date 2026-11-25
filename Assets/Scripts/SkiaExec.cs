// Windup Wonderland (Unity): executes the Canvas2D command stream produced by the platform layer on Skia surfaces.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace WW
{
    public sealed class FontSpec
    {
        public SKTypeface Primary; public float Size; public bool Italic; public int Weight; public string Key;
        public SKFont Font, SymFont, EmojiFont;
        public float Asc, Desc; // positive ascent/descent (font metrics)
    }

    public static class Fonts
    {
        static readonly Dictionary<string, SKTypeface> tf = new Dictionary<string, SKTypeface>();
        static readonly Dictionary<string, FontSpec> cache = new Dictionary<string, FontSpec>();
        public static Func<string, byte[]> Loader;
        static SKTypeface Load(string file)
        {
            if (tf.TryGetValue(file, out var t)) return t;
            var b = Loader("fonts/" + file); t = b != null ? SKTypeface.FromData(SKData.CreateCopy(b)) : SKTypeface.Default;
            tf[file] = t; return t;
        }
        static readonly int[] RW = { 100, 300, 400, 500, 700, 900 };
        public static SKTypeface Face(string fam, int w, bool it)
        {
            if (fam == "serif") return Load("NotoSerif-" + (w >= 600 ? (it ? "BoldItalic" : "Bold") : (it ? "Italic" : "Regular")) + ".ttf");
            if (fam == "mono") return Load("RobotoMono-" + (w >= 600 ? "Bold" : "Regular") + ".ttf");
            int best = 400, bd = 9999; foreach (var r in RW) { int d = Math.Abs(r - w); if (d < bd || (d == bd && ((w >= 400 && r > best) || (w < 400 && r < best)))) { bd = d; best = r; } }
            return Load("Roboto-" + best + (it ? "Italic" : "") + ".ttf");
        }
        public static SKTypeface Sym(int w) => Load(w >= 600 ? "DejaVuSans-Bold.ttf" : "DejaVuSans.ttf");
        public static SKTypeface Emoji() => Load("NotoColorEmoji.ttf");
        // parse CSS font shorthand: [style] [variant] [weight] size[/lh] family-list
        public static FontSpec Get(string css)
        {
            if (string.IsNullOrEmpty(css)) css = "10px sans-serif";
            if (cache.TryGetValue(css, out var fs)) return fs;
            bool it = false; int w = 400; float size = 10; string fam = "sans";
            var s = css.Trim(); int i = 0;
            // tokens until size
            while (i < s.Length)
            {
                int j = s.IndexOf(' ', i); if (j < 0) j = s.Length; var tok = s.Substring(i, j - i);
                if (tok.Length == 0) { i = j + 1; continue; }
                if (char.IsDigit(tok[0]) || tok[0] == '.')
                {
                    if (tok.Contains("px") || tok.Contains("pt") || tok.Contains("em"))
                    {
                        var sz = tok; int sl = sz.IndexOf('/'); if (sl >= 0) sz = sz.Substring(0, sl);
                        float mul = 1; if (sz.EndsWith("pt")) { mul = 4f / 3f; sz = sz.Substring(0, sz.Length - 2); } else if (sz.EndsWith("px")) sz = sz.Substring(0, sz.Length - 2); else if (sz.EndsWith("em")) { mul = 16; sz = sz.Substring(0, sz.Length - 2); }
                        float.TryParse(sz, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out size); size *= mul;
                        i = j + 1; break;
                    }
                    else { int.TryParse(tok, out w); }
                }
                else if (tok == "italic" || tok == "oblique") it = true;
                else if (tok == "bold" || tok == "bolder") w = 700;
                else if (tok == "lighter") w = 300;
                i = j + 1;
            }
            var famList = i < s.Length ? s.Substring(i) : "sans-serif";
            foreach (var f0 in famList.Split(','))
            {
                var f = f0.Trim().Trim('\'', '"').ToLowerInvariant();
                if (f == "roboto" || f == "sans-serif" || f == "system-ui" || f == "arial") { fam = "sans"; break; }
                if (f == "serif" || f == "georgia" || f == "times new roman" || f == "noto serif") { fam = "serif"; break; }
                if (f == "monospace" || f == "courier new" || f == "courier") { fam = "mono"; break; }
            }
            if (size <= 0) size = 0.01f;
            fs = new FontSpec { Size = size, Italic = it, Weight = w, Key = css };
            fs.Primary = Face(fam, w, it);
            fs.Font = new SKFont(fs.Primary, size) { Subpixel = true, Edging = SKFontEdging.Antialias, Hinting = SKFontHinting.None };
            // synthetic bold for weights the family file lacks is not needed (static instances exist)
            fs.SymFont = new SKFont(Sym(w), size) { Subpixel = true, Edging = SKFontEdging.Antialias, Hinting = SKFontHinting.None };
            fs.EmojiFont = new SKFont(Emoji(), size) { Subpixel = true, Edging = SKFontEdging.Antialias };
            var m = fs.Font.Metrics; fs.Asc = -m.Ascent; fs.Desc = m.Descent;
            if (cache.Count > 4000) cache.Clear();
            cache[css] = fs; return fs;
        }
        static bool EmojiPresentation(int cp)
        {
            return (cp >= 0x1F300 && cp <= 0x1FAFF) || (cp >= 0x1F000 && cp <= 0x1F2FF) || cp == 0x231A || cp == 0x231B || cp == 0x23F0 || cp == 0x23F3 || (cp >= 0x23E9 && cp <= 0x23EC) || cp == 0x25FD || cp == 0x25FE || (cp >= 0x2614 && cp <= 0x2615) || (cp >= 0x2648 && cp <= 0x2653) || cp == 0x267F || cp == 0x2693 || cp == 0x26A1 || cp == 0x26AA || cp == 0x26AB || cp == 0x26BD || cp == 0x26BE || cp == 0x26C4 || cp == 0x26C5 || cp == 0x26CE || cp == 0x26D4 || cp == 0x26EA || cp == 0x26F2 || cp == 0x26F3 || cp == 0x26F5 || cp == 0x26FA || cp == 0x26FD || cp == 0x2705 || cp == 0x270A || cp == 0x270B || cp == 0x2728 || cp == 0x274C || cp == 0x274E || (cp >= 0x2753 && cp <= 0x2755) || cp == 0x2757 || (cp >= 0x2795 && cp <= 0x2797) || cp == 0x27B0 || cp == 0x27BF || cp == 0x2B1B || cp == 0x2B1C || cp == 0x2B50 || cp == 0x2B55;
        }
        public struct Run { public SKFont Font; public ushort[] Glyphs; public float[] X; }
        // shape text into font runs with x positions (relative), returns total advance
        public static float Layout(FontSpec fs, string text, float ls, List<Run> runs, out SKRect bounds)
        {
            bounds = SKRect.Empty; float x = 0; runs?.Clear();
            if (string.IsNullOrEmpty(text)) return 0;
            var cps = new List<int>(text.Length);
            for (int i = 0; i < text.Length; i++) { int c = text[i]; if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length) { c = char.ConvertToUtf32(text[i], text[i + 1]); i++; } cps.Add(c); }
            SKFont cur = null; var g = new List<ushort>(); var xs = new List<float>();
            bool any = false;
            for (int k = 0; k < cps.Count; k++)
            {
                int cp = cps[k];
                if (cp == 0xFE0F || cp == 0xFE0E || cp == 0x200D || cp == 0x200B || cp == 0x200C || (cp >= 0x1F3FB && cp <= 0x1F3FF && k > 0)) continue;
                if (cp == '\n' || cp == '\r' || cp == '\t') cp = ' ';
                bool emo = EmojiPresentation(cp) || (k + 1 < cps.Count && cps[k + 1] == 0xFE0F);
                SKFont f = null; ushort gid = 0;
                if (emo) { gid = fs.EmojiFont.GetGlyph(cp); if (gid != 0) f = fs.EmojiFont; }
                if (f == null) { gid = fs.Font.GetGlyph(cp); if (gid != 0 || cp == ' ') f = fs.Font; }
                if (f == null) { gid = fs.SymFont.GetGlyph(cp); if (gid != 0) f = fs.SymFont; }
                if (f == null) { gid = fs.EmojiFont.GetGlyph(cp); if (gid != 0) f = fs.EmojiFont; }
                if (f == null) { f = fs.Font; gid = 0; }
                if (f != cur && g.Count > 0) { runs?.Add(new Run { Font = cur, Glyphs = g.ToArray(), X = xs.ToArray() }); g.Clear(); xs.Clear(); }
                cur = f;
                var gw = new float[1]; var gb = new SKRect[1]; f.GetGlyphWidths(new ushort[] { gid }, gw, gb);
                var b = gb[0]; if (!b.IsEmpty) { b.Offset(x, 0); bounds = any ? SKRect.Union(bounds, b) : b; any = true; }
                g.Add(gid); xs.Add(x); x += gw[0] + ls;
            }
            if (g.Count > 0) runs?.Add(new Run { Font = cur, Glyphs = g.ToArray(), X = xs.ToArray() });
            return x;
        }
    }

    sealed class Paint { public int kind; public SKColor col; public int id; }
    sealed class State
    {
        public SKMatrix m = SKMatrix.Identity;
        public Paint fill = new Paint { kind = 0, col = SKColors.Black }, stroke = new Paint { kind = 0, col = SKColors.Black };
        public float lw = 1, miter = 10, alpha = 1, shBlur = 0, shX = 0, shY = 0, ls = 0, dashOff = 0;
        public SKColor shCol = SKColors.Transparent;
        public SKStrokeCap cap = SKStrokeCap.Butt; public SKStrokeJoin join = SKStrokeJoin.Miter;
        public SKBlendMode blend = SKBlendMode.SrcOver; public bool unbounded;
        public string font = "10px sans-serif"; public int align = 0, baseline = 0; public float[] dash;
        public string filter = "none"; public bool smooth = true;
        public State Clone() { var s = (State)MemberwiseClone(); s.fill = new Paint { kind = fill.kind, col = fill.col, id = fill.id }; s.stroke = new Paint { kind = stroke.kind, col = stroke.col, id = stroke.id }; return s; }
    }
    sealed class Grad { public int type; public float[] a; public float[] off; public SKColor[] cols; public SKShader sh; }
    sealed class Pat { public int src; public int rep; public SKImage img; public int ver = -1; }

    public sealed class Cv
    {
        public int id, w, h; public SKSurface surf; public SKCanvas c; public bool opaque, gpu;
        internal State s = new State(); internal Stack<State> st = new Stack<State>();
        internal SKPath path = new SKPath(); internal Stack<SKPath> pstash = new Stack<SKPath>();
        public int ver; internal SKImage snap; internal int snapVer = -1; public int saveDepth;
        public SKImage Snap() { if (snap == null || snapVer != ver) { snap?.Dispose(); snap = surf?.Snapshot(); snapVer = ver; } return snap; }
    }

    public static class SkiaExec
    {
        public static readonly Dictionary<int, Cv> canvases = new Dictionary<int, Cv>();
        public static int CanvasCount => canvases.Count;
        static readonly Dictionary<int, Grad> grads = new Dictionary<int, Grad>();
        static readonly Dictionary<int, Pat> pats = new Dictionary<int, Pat>();
        static double[] buf = new double[1 << 16];
        static string[] strs = new string[0];
        static readonly List<Fonts.Run> runs = new List<Fonts.Run>();
        public static long OpsTotal; public static bool Prof; public static readonly long[] ProfT = new long[128], ProfN = new long[128]; public static long ProfShT, ProfShN;
        public static string ProfDump()
        {
            var l = new List<string>(); double f = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            for (int k = 0; k < 128; k++) if (ProfN[k] > 0) l.Add("\"" + k + "\":[" + (ProfT[k] * f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "," + ProfN[k] + "]");
            l.Add("\"shadow\":[" + (ProfShT * f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "," + ProfShN + "]");
            Array.Clear(ProfT, 0, 128); Array.Clear(ProfN, 0, 128); ProfShT = 0; ProfShN = 0;
            return "{" + string.Join(",", l) + "}";
        }

        public static Cv Get(int id) { canvases.TryGetValue(id, out var c); return c; }
        public static void Reset()
        {
            foreach (var c in canvases.Values) { c.snap?.Dispose(); c.surf?.Dispose(); }
            canvases.Clear(); foreach (var g in grads.Values) g.sh?.Dispose(); grads.Clear(); foreach (var p in pats.Values) p.img?.Dispose(); pats.Clear();
        }
        static Cv Ensure(int id)
        {
            if (!canvases.TryGetValue(id, out var c)) { c = new Cv { id = id }; canvases[id] = c; Resize(c, 300, 150); }
            return c;
        }
        static void Resize(Cv c, int w, int h)
        {
            c.snap?.Dispose(); c.snap = null; c.surf?.Dispose(); c.surf = null;
            c.w = Math.Max(0, w); c.h = Math.Max(0, h);
            if (c.w > 0 && c.h > 0 && (long)c.w * c.h < 64L * 1024 * 1024)
            {
                var info = new SKImageInfo(c.w, c.h, SKColorType.Rgba8888, SKAlphaType.Premul);
                if (Gpu.Ctx != null && c.w <= Gpu.MaxTex && c.h <= Gpu.MaxTex) { c.surf = SKSurface.Create(Gpu.Ctx, false, info); c.gpu = c.surf != null; }
                if (c.surf == null) { c.surf = SKSurface.Create(info); c.gpu = false; }
                c.c = c.surf?.Canvas;
                c.c?.Clear(c.opaque ? SKColors.Black : SKColors.Transparent);
            }
            else c.c = null;
            c.s = new State(); c.st.Clear(); c.path.Reset(); c.saveDepth = 0; c.ver++;
        }

        public static void Exec(byte[] bytes, int count, string strTable)
        {
            int n = count / 8; if (buf.Length < n) buf = new double[Math.Max(n, buf.Length * 2)];
            Buffer.BlockCopy(bytes, 0, buf, 0, n * 8);
            strs = string.IsNullOrEmpty(strTable) ? new string[0] : strTable.Split('\u0000');
            int i = 0; Cv cv = null;
            while (i < n)
            {
                int op = (int)buf[i++]; OpsTotal++;
                long pt0 = Prof ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
                try { i = Op(op, i, ref cv); }
                catch (Exception e) { UnityEngine.Debug.LogError("WW_SKIA op " + op + " at " + i + ": " + e.Message); return; }
                if (Prof && op >= 0 && op < 128) { long d = System.Diagnostics.Stopwatch.GetTimestamp() - pt0; ProfT[op] += d; ProfN[op]++; if (cv != null && cv.s.shBlur > 0 && cv.s.shCol.Alpha > 0) { ProfShT += d; ProfShN++; } }
            }
        }
        static float F(int i) => (float)buf[i];
        static string S(int i) { int k = (int)buf[i]; return k >= 0 && k < strs.Length ? strs[k] : ""; }

        static int Op(int op, int i, ref Cv cv)
        {
            switch (op)
            {
                case 1: cv = Ensure((int)buf[i]); return i + 1;
                case 2: { var c = Ensure((int)buf[i]); Resize(c, (int)buf[i + 1], (int)buf[i + 2]); cv = c; return i + 3; }
                case 3: { if (canvases.TryGetValue((int)buf[i], out var c)) { c.snap?.Dispose(); c.surf?.Dispose(); c.path.Dispose(); canvases.Remove(c.id); if (cv == c) cv = null; } return i + 1; }
                case 65: { var c = Ensure((int)buf[i]); c.opaque = true; Resize(c, c.w, c.h); return i + 1; }
            }
            if (cv == null) cv = Ensure(0);
            var s = cv.s; var cc = cv.c;
            switch (op)
            {
                case 10: cv.st.Push(s.Clone()); cc?.Save(); cv.saveDepth++; return i;
                case 11: if (cv.st.Count > 0) { cv.s = cv.st.Pop(); cc?.Restore(); cv.saveDepth--; } return i;
                case 12: s.m = new SKMatrix(F(i), F(i + 2), F(i + 4), F(i + 1), F(i + 3), F(i + 5), 0, 0, 1); return i + 6;
                case 13: s.fill = new Paint { kind = 0, col = Col(i) }; return i + 4;
                case 14: s.fill = new Paint { kind = 1, id = (int)buf[i] }; return i + 1;
                case 15: s.fill = new Paint { kind = 2, id = (int)buf[i] }; return i + 1;
                case 16: s.stroke = new Paint { kind = 0, col = Col(i) }; return i + 4;
                case 17: s.stroke = new Paint { kind = 1, id = (int)buf[i] }; return i + 1;
                case 18: s.stroke = new Paint { kind = 2, id = (int)buf[i] }; return i + 1;
                case 19: s.lw = F(i); return i + 1;
                case 20: s.cap = (int)buf[i] == 1 ? SKStrokeCap.Round : (int)buf[i] == 2 ? SKStrokeCap.Square : SKStrokeCap.Butt; return i + 1;
                case 21: s.join = (int)buf[i] == 1 ? SKStrokeJoin.Round : (int)buf[i] == 2 ? SKStrokeJoin.Bevel : SKStrokeJoin.Miter; return i + 1;
                case 22: s.miter = F(i); return i + 1;
                case 23: s.alpha = F(i); return i + 1;
                case 24: Blend(s, (int)buf[i]); return i + 1;
                case 25: s.shBlur = F(i); s.shCol = new SKColor((byte)buf[i + 1], (byte)buf[i + 2], (byte)buf[i + 3], (byte)Math.Round(Math.Max(0, Math.Min(1, buf[i + 4])) * 255)); s.shX = F(i + 5); s.shY = F(i + 6); return i + 7;
                case 26: s.font = S(i); return i + 1;
                case 27: s.align = (int)buf[i]; return i + 1;
                case 28: s.baseline = (int)buf[i]; return i + 1;
                case 29: { int k = (int)buf[i]; var d = new float[k]; for (int j = 0; j < k; j++) d[j] = F(i + 1 + j); s.dash = k > 0 ? d : null; s.dashOff = F(i + 1 + k); return i + 2 + k; }
                case 30: s.filter = S(i); return i + 1;
                case 31: s.smooth = buf[i] != 0; return i + 1;
                case 40: cv.path.Reset(); return i;
                case 41: { var p = s.m.MapPoint(F(i), F(i + 1)); cv.path.MoveTo(p); return i + 2; }
                case 42: { var p = s.m.MapPoint(F(i), F(i + 1)); if (cv.path.PointCount == 0) cv.path.MoveTo(p); else cv.path.LineTo(p); return i + 2; }
                case 43: { var a = s.m.MapPoint(F(i), F(i + 1)); var b = s.m.MapPoint(F(i + 2), F(i + 3)); if (cv.path.PointCount == 0) cv.path.MoveTo(a); cv.path.QuadTo(a, b); return i + 4; }
                case 44: { var a = s.m.MapPoint(F(i), F(i + 1)); var b = s.m.MapPoint(F(i + 2), F(i + 3)); var d = s.m.MapPoint(F(i + 4), F(i + 5)); if (cv.path.PointCount == 0) cv.path.MoveTo(a); cv.path.CubicTo(a, b, d); return i + 6; }
                case 45: Arc(cv, buf[i], buf[i + 1], buf[i + 2], buf[i + 2], 0, buf[i + 3], buf[i + 4], buf[i + 5] != 0); return i + 6;
                case 46: ArcTo(cv, F(i), F(i + 1), F(i + 2), F(i + 3), F(i + 4)); return i + 5;
                case 47: Arc(cv, buf[i], buf[i + 1], buf[i + 2], buf[i + 3], buf[i + 4], buf[i + 5], buf[i + 6], buf[i + 7] != 0); return i + 8;
                case 48: { float x = F(i), y = F(i + 1), w = F(i + 2), h = F(i + 3); var m = s.m; cv.path.MoveTo(m.MapPoint(x, y)); cv.path.LineTo(m.MapPoint(x + w, y)); cv.path.LineTo(m.MapPoint(x + w, y + h)); cv.path.LineTo(m.MapPoint(x, y + h)); cv.path.Close(); cv.path.MoveTo(m.MapPoint(x, y)); return i + 4; }
                case 49: if (cv.path.PointCount > 0) cv.path.Close(); return i;
                case 50:
                    {
                        float x = F(i), y = F(i + 1), w = F(i + 2), h = F(i + 3);
                        var rr = new SKRoundRect(); var rad = new SKPoint[4];
                        for (int k = 0; k < 4; k++) rad[k] = new SKPoint(Math.Abs(F(i + 4 + k * 2)), Math.Abs(F(i + 5 + k * 2)));
                        var rect = new SKRect(Math.Min(x, x + w), Math.Min(y, y + h), Math.Max(x, x + w), Math.Max(y, y + h));
                        rr.SetRectRadii(rect, rad);
                        using (var tp = new SKPath()) { tp.AddRoundRect(rr, SKPathDirection.Clockwise); tp.Transform(s.m); cv.path.AddPath(tp, SKPathAddMode.Append); }
                        cv.path.MoveTo(s.m.MapPoint(x, y));
                        return i + 12;
                    }
                case 51: if (cc != null) Fill(cv, cv.path, (int)buf[i] == 1); return i + 1;
                case 52: if (cc != null) Stroke(cv, cv.path); return i;
                case 53: if (cc != null) { using (var p = new SKPath(cv.path)) { p.FillType = (int)buf[i] == 1 ? SKPathFillType.EvenOdd : SKPathFillType.Winding; cc.ResetMatrix(); cc.ClipPath(p, SKClipOperation.Intersect, true); } } return i + 1;
                case 54: case 55: case 56:
                    {
                        float x = F(i), y = F(i + 1), w = F(i + 2), h = F(i + 3);
                        if (cc == null) return i + 4;
                        var mm = s.m;
                        if (op == 54 && mm.SkewX == 0 && mm.SkewY == 0 && !s.unbounded && (s.filter == null || s.filter == "none"))
                        {
                            var r0 = mm.MapRect(new SKRect(Math.Min(x, x + w), Math.Min(y, y + h), Math.Max(x, x + w), Math.Max(y, y + h)));
                            cv.ver++; cc.ResetMatrix(); bool fs = FastShadow(cv);
                            using (var pt = MakePaint(cv, s.fill, false, true, fs)) { if (fs) Shadowed(cv, pt, q => cc.DrawRect(r0, q)); else cc.DrawRect(r0, pt); }
                            return i + 4;
                        }
                        using (var p = new SKPath())
                        {
                            var m = s.m; p.MoveTo(m.MapPoint(x, y)); p.LineTo(m.MapPoint(x + w, y)); p.LineTo(m.MapPoint(x + w, y + h)); p.LineTo(m.MapPoint(x, y + h)); p.Close();
                            if (op == 54) Fill(cv, p, false);
                            else if (op == 55) Stroke(cv, p);
                            else { cc.ResetMatrix(); using (var pt = new SKPaint { BlendMode = SKBlendMode.Clear, IsAntialias = false }) cc.DrawPath(p, pt); cv.ver++; if (cv.opaque) { using (var pb = new SKPaint { Color = SKColors.Black, BlendMode = SKBlendMode.DstOver }) cc.DrawPath(p, pb); } }
                        }
                        return i + 4;
                    }
                case 57: case 58: if (cc != null) Text(cv, S(i), F(i + 1), F(i + 2), buf[i + 3] < 0 ? -1 : F(i + 3), op == 58); return i + 4;
                case 59: if (cc != null) DrawImg(cv, (int)buf[i], F(i + 1), F(i + 2), F(i + 3), F(i + 4), F(i + 5), F(i + 6), F(i + 7), F(i + 8)); return i + 9;
                case 60:
                    {
                        var g = new Grad { type = (int)buf[i + 1], a = new float[6] }; for (int k = 0; k < 6; k++) g.a[k] = F(i + 2 + k);
                        int ns = (int)buf[i + 8]; g.off = new float[ns]; g.cols = new SKColor[ns]; int b = i + 9;
                        for (int k = 0; k < ns; k++) { g.off[k] = F(b); g.cols[k] = new SKColor((byte)buf[b + 1], (byte)buf[b + 2], (byte)buf[b + 3], (byte)Math.Round(buf[b + 4] * 255)); b += 5; }
                        if (grads.TryGetValue((int)buf[i], out var og)) og.sh?.Dispose();
                        grads[(int)buf[i]] = g; return b;
                    }
                case 61: pats[(int)buf[i]] = new Pat { src = (int)buf[i + 1], rep = (int)buf[i + 2] }; return i + 3;
                case 62: cv.pstash.Push(new SKPath(cv.path)); return i;
                case 63: if (cv.pstash.Count > 0) { cv.path.Dispose(); cv.path = cv.pstash.Pop(); } return i;
                case 64: { var p = SKPath.ParseSvgPathData(S(i)); if (p != null) { p.Transform(s.m); cv.path.AddPath(p, SKPathAddMode.Append); p.Dispose(); } return i + 1; }
                case 66:
                    {
                        float a = F(i); string flt = S(i + 1);
                        cv.st.Push(s.Clone()); cv.saveDepth++;
                        if (cc != null)
                        {
                            using (var p = new SKPaint { Color = new SKColor(255, 255, 255, (byte)Math.Round(Math.Max(0, Math.Min(1, a)) * 255)) })
                            {
                                var f = CssFilter(flt, s.m, out var cf); if (f != null) p.ImageFilter = f; if (cf != null) p.ColorFilter = cf;
                                cc.SaveLayer(p); f?.Dispose(); cf?.Dispose();
                            }
                        }
                        return i + 2;
                    }
                case 67: s.ls = F(i); return i + 1;
            }
            throw new Exception("bad op " + op);
        }

        static SKColor Col(int i) => new SKColor((byte)buf[i], (byte)buf[i + 1], (byte)buf[i + 2], (byte)Math.Round(Math.Max(0, Math.Min(1, buf[i + 3])) * 255));
        static readonly SKBlendMode[] BM = {
            SKBlendMode.SrcOver, SKBlendMode.SrcIn, SKBlendMode.SrcOut, SKBlendMode.SrcATop, SKBlendMode.DstOver, SKBlendMode.DstIn, SKBlendMode.DstOut, SKBlendMode.DstATop,
            SKBlendMode.Plus, SKBlendMode.Src, SKBlendMode.Xor, SKBlendMode.Multiply, SKBlendMode.Screen, SKBlendMode.Overlay, SKBlendMode.Darken, SKBlendMode.Lighten,
            SKBlendMode.ColorDodge, SKBlendMode.ColorBurn, SKBlendMode.HardLight, SKBlendMode.SoftLight, SKBlendMode.Difference, SKBlendMode.Exclusion, SKBlendMode.Hue, SKBlendMode.Saturation, SKBlendMode.Color, SKBlendMode.Luminosity };
        static void Blend(State s, int k)
        {
            s.blend = k >= 0 && k < BM.Length ? BM[k] : SKBlendMode.SrcOver;
            s.unbounded = k == 1 || k == 2 || k == 5 || k == 7 || k == 9;
        }

        static SKMatrix Inv(SKMatrix m) { return m.TryInvert(out var r) ? r : SKMatrix.Identity; }

        static SKShader Shader(Cv cv, Paint p, SKMatrix local)
        {
            if (p.kind == 1 && grads.TryGetValue(p.id, out var g))
            {
                if (g.sh == null)
                {
                    var a = g.a;
                    if (g.off.Length == 0) return SKShader.CreateColor(SKColors.Transparent);
                    // args layout (p2_canvas.js) is [x0,y0,r0,x1,y1,r1] for every gradient type; linear ignores r0/r1
                    if (g.type == 0) g.sh = SKShader.CreateLinearGradient(new SKPoint(a[0], a[1]), new SKPoint(a[3], a[4]), g.cols, g.off, SKShaderTileMode.Clamp);
                    else if (g.type == 1) g.sh = SKShader.CreateTwoPointConicalGradient(new SKPoint(a[0], a[1]), a[2], new SKPoint(a[3], a[4]), a[5], g.cols, g.off, SKShaderTileMode.Clamp);
                    else
                    {
                        var deg = a[2] * 180f / (float)Math.PI;
                        g.sh = SKShader.CreateSweepGradient(new SKPoint(a[0], a[1]), g.cols, g.off, SKMatrix.CreateRotationDegrees(deg, a[0], a[1]));
                    }
                }
                return g.sh.WithLocalMatrix(local);
            }
            if (p.kind == 2 && pats.TryGetValue(p.id, out var pt))
            {
                var src = Get(pt.src); if (src == null || src.surf == null) return null;
                var img = src.Snap();
                var tx = pt.rep == 0 || pt.rep == 1 ? SKShaderTileMode.Repeat : SKShaderTileMode.Decal;
                var ty = pt.rep == 0 || pt.rep == 2 ? SKShaderTileMode.Repeat : SKShaderTileMode.Decal;
                return img.ToShader(tx, ty, local);
            }
            return null;
        }

        // CSS filter -> image filter + color filter; m = current matrix (for blur radius scaling)
        static SKImageFilter CssFilter(string f, SKMatrix m, out SKColorFilter cf)
        {
            cf = null; if (string.IsNullOrEmpty(f) || f == "none") return null;
            SKImageFilter imf = null; float scale = (float)Math.Sqrt(Math.Abs(m.ScaleX * m.ScaleY - m.SkewX * m.SkewY)); if (scale <= 0) scale = 1;
            int i = 0;
            while (i < f.Length)
            {
                int p = f.IndexOf('(', i); if (p < 0) break; int q = f.IndexOf(')', p); if (q < 0) break;
                var name = f.Substring(i, p - i).Trim().ToLowerInvariant(); var arg = f.Substring(p + 1, q - p - 1).Trim(); i = q + 1;
                float v = ParseAmount(arg);
                float[] cm = null;
                switch (name)
                {
                    case "blur": { float px = ParsePx(arg); if (px > 0) { var b = SKImageFilter.CreateBlur(px, px, imf); imf = b; } break; } // drawn in layer/device scale handled by caller matrix
                    case "brightness": cm = new float[] { v, 0, 0, 0, 0, 0, v, 0, 0, 0, 0, 0, v, 0, 0, 0, 0, 0, 1, 0 }; break;
                    case "contrast": { float t = (1 - v) / 2; cm = new float[] { v, 0, 0, 0, t, 0, v, 0, 0, t, 0, 0, v, 0, t, 0, 0, 0, 1, 0 }; break; }
                    case "grayscale": { float a = 1 - Math.Min(1, v); cm = new float[] { 0.2126f + 0.7874f * a, 0.7152f - 0.7152f * a, 0.0722f - 0.0722f * a, 0, 0, 0.2126f - 0.2126f * a, 0.7152f + 0.2848f * a, 0.0722f - 0.0722f * a, 0, 0, 0.2126f - 0.2126f * a, 0.7152f - 0.7152f * a, 0.0722f + 0.9278f * a, 0, 0, 0, 0, 0, 1, 0 }; break; }
                    case "saturate": { float s = v; cm = new float[] { 0.213f + 0.787f * s, 0.715f - 0.715f * s, 0.072f - 0.072f * s, 0, 0, 0.213f - 0.213f * s, 0.715f + 0.285f * s, 0.072f - 0.072f * s, 0, 0, 0.213f - 0.213f * s, 0.715f - 0.715f * s, 0.072f + 0.928f * s, 0, 0, 0, 0, 0, 1, 0 }; break; }
                    case "sepia": { float a = 1 - Math.Min(1, v); cm = new float[] { 0.393f + 0.607f * a, 0.769f - 0.769f * a, 0.189f - 0.189f * a, 0, 0, 0.349f - 0.349f * a, 0.686f + 0.314f * a, 0.168f - 0.168f * a, 0, 0, 0.272f - 0.272f * a, 0.534f - 0.534f * a, 0.131f + 0.869f * a, 0, 0, 0, 0, 0, 1, 0 }; break; }
                    case "invert": { float a = Math.Min(1, v); float k = 1 - 2 * a; cm = new float[] { k, 0, 0, 0, a, 0, k, 0, 0, a, 0, 0, k, 0, a, 0, 0, 0, 1, 0 }; break; }
                    case "opacity": cm = new float[] { 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, v, 0 }; break;
                    case "hue-rotate": { float a = ParseAngle(arg); float c = (float)Math.Cos(a), s = (float)Math.Sin(a); cm = new float[] { 0.213f + c * 0.787f - s * 0.213f, 0.715f - c * 0.715f - s * 0.715f, 0.072f - c * 0.072f + s * 0.928f, 0, 0, 0.213f - c * 0.213f + s * 0.143f, 0.715f + c * 0.285f + s * 0.140f, 0.072f - c * 0.072f - s * 0.283f, 0, 0, 0.213f - c * 0.213f - s * 0.787f, 0.715f - c * 0.715f + s * 0.715f, 0.072f + c * 0.928f + s * 0.072f, 0, 0, 0, 0, 0, 1, 0 }; break; }
                    case "drop-shadow":
                        {
                            var parts = arg.Split(' '); float ox = 0, oy = 0, bl = 0; int n = 0; SKColor col = SKColors.Black;
                            foreach (var pp in parts) { if (pp.Length == 0) continue; if (char.IsDigit(pp[0]) || pp[0] == '-' || pp[0] == '.') { float x = ParsePx(pp); if (n == 0) ox = x; else if (n == 1) oy = x; else bl = x; n++; } else col = ParseColor(arg.Substring(arg.IndexOf(pp))); }
                            imf = SKImageFilter.CreateDropShadow(ox, oy, bl / 2, bl / 2, col, imf); break;
                        }
                }
                if (cm != null)
                {
                    // CSS filters operate in linear-ish sRGB space on unpremultiplied colors; Skia color matrix is unpremul as well
                    for (int k = 4; k < 20; k += 5) cm[k] *= 1f; // translation in 0..1 units
                    var c2 = SKColorFilter.CreateColorMatrix(cm);
                    var cfi = SKImageFilter.CreateColorFilter(c2, imf); c2.Dispose(); imf = cfi;
                }
            }
            return imf;
        }
        static SKColor ParseColor(string s) { s = s.Trim(); if (SKColor.TryParse(s, out var c)) return c; return SKColors.Black; }
        static float ParseAmount(string a) { a = a.Trim(); if (a.Length == 0) return 1; if (a.EndsWith("%")) return Num(a.Substring(0, a.Length - 1)) / 100f; return Num(a); }
        static float ParsePx(string a) { a = a.Trim(); if (a.EndsWith("px")) a = a.Substring(0, a.Length - 2); return Num(a); }
        static float ParseAngle(string a) { a = a.Trim(); if (a.EndsWith("deg")) return Num(a.Substring(0, a.Length - 3)) * (float)Math.PI / 180; if (a.EndsWith("rad")) return Num(a.Substring(0, a.Length - 3)); if (a.EndsWith("turn")) return Num(a.Substring(0, a.Length - 4)) * 2 * (float)Math.PI; return Num(a) * (float)Math.PI / 180; }
        static float Num(string a) { float.TryParse(a, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v); return v; }

        // Build a paint. deviceSpace=true: geometry is in device coordinates (canvas matrix identity)
        static SKPaint MakePaint(Cv cv, Paint p, bool stroke, bool deviceSpace) => MakePaint(cv, p, stroke, deviceSpace, false);
        static bool FastShadow(Cv cv) { var s = cv.s; return !s.unbounded && (s.filter == null || s.filter == "none") && s.shCol.Alpha > 0 && (s.shBlur > 0 || s.shX != 0 || s.shY != 0); }
        static SKPaint MakePaint(Cv cv, Paint p, bool stroke, bool deviceSpace, bool noShadow)
        {
            var s = cv.s;
            var pt = new SKPaint { IsAntialias = true, Style = stroke ? SKPaintStyle.Stroke : SKPaintStyle.Fill, FilterQuality = s.smooth ? SKFilterQuality.Low : SKFilterQuality.None };
            var a = Math.Max(0, Math.Min(1, s.alpha));
            if (p.kind == 0) pt.Color = p.col.WithAlpha((byte)Math.Round(p.col.Alpha * a));
            else { pt.Color = new SKColor(0, 0, 0, (byte)Math.Round(255 * a)); var sh = Shader(cv, p, deviceSpace ? s.m : SKMatrix.Identity); if (sh != null) pt.Shader = sh; else pt.Color = SKColors.Transparent; }
            if (stroke)
            {
                pt.StrokeWidth = s.lw; pt.StrokeCap = s.cap; pt.StrokeJoin = s.join; pt.StrokeMiter = s.miter;
                if (s.dash != null && s.dash.Length > 0) { var d = s.dash; if (d.Length % 2 == 1) { var d2 = new float[d.Length * 2]; d.CopyTo(d2, 0); d.CopyTo(d2, d.Length); d = d2; } bool ok = false; foreach (var x in d) if (x > 0) ok = true; if (ok) pt.PathEffect = SKPathEffect.CreateDash(d, s.dashOff); }
            }
            if (!s.unbounded) pt.BlendMode = s.blend;
            // filter + shadow
            SKColorFilter cf = null; var imf = CssFilter(s.filter, deviceSpace ? SKMatrix.Identity : s.m, out cf);
            if (!noShadow && s.shCol.Alpha > 0 && (s.shBlur > 0 || s.shX != 0 || s.shY != 0))
            {
                float dx = s.shX, dy = s.shY, sig = s.shBlur / 2f;
                if (!deviceSpace)
                {
                    var inv = Inv(new SKMatrix(s.m.ScaleX, s.m.SkewX, 0, s.m.SkewY, s.m.ScaleY, 0, 0, 0, 1));
                    var v = inv.MapVector(dx, dy); dx = v.X; dy = v.Y;
                    float sc = (float)Math.Sqrt(Math.Abs(s.m.ScaleX * s.m.ScaleY - s.m.SkewX * s.m.SkewY)); if (sc > 0) sig /= sc;
                }
                var col = s.shCol.WithAlpha((byte)Math.Round(s.shCol.Alpha * a));
                imf = SKImageFilter.CreateDropShadow(dx, dy, sig, sig, col, imf);
            }
            if (imf != null) pt.ImageFilter = imf;
            if (cf != null) pt.ColorFilter = cf;
            return pt;
        }
        // Canvas shadow as a separate blurred pass under the shape (device-space offset and sigma), then the shape itself.
        static void Shadowed(Cv cv, SKPaint pt, Action<SKPaint> draw)
        {
            var s = cv.s; var c = cv.c;
            using (var sp = pt.Clone())
            {
                sp.Shader = null; sp.ImageFilter = null; sp.ColorFilter = null;
                float fa = pt.Shader == null ? pt.Color.Alpha / 255f : Math.Max(0, Math.Min(1, s.alpha));
                sp.Color = s.shCol.WithAlpha((byte)Math.Round(s.shCol.Alpha * fa));
                if (sp.Color.Alpha > 0)
                {
                    if (s.shBlur > 0) sp.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, s.shBlur / 2f, false);
                    var m = c.TotalMatrix; c.SetMatrix(SKMatrix.Concat(SKMatrix.CreateTranslation(s.shX, s.shY), m));
                    draw(sp); c.SetMatrix(m);
                }
            }
            draw(pt);
        }
        static void BeginUnbounded(Cv cv) { if (cv.s.unbounded) { using (var lp = new SKPaint { BlendMode = cv.s.blend }) { cv.c.ResetMatrix(); cv.c.SaveLayer(lp); } } }
        static void EndUnbounded(Cv cv) { if (cv.s.unbounded) cv.c.Restore(); }

        static void Fill(Cv cv, SKPath devPath, bool evenOdd)
        {
            var c = cv.c; cv.ver++;
            using (var p = new SKPath(devPath))
            {
                p.FillType = evenOdd ? SKPathFillType.EvenOdd : SKPathFillType.Winding;
                BeginUnbounded(cv);
                c.ResetMatrix();
                bool fs = FastShadow(cv);
                using (var pt = MakePaint(cv, cv.s.fill, false, true, fs)) { if (fs) Shadowed(cv, pt, q => c.DrawPath(p, q)); else c.DrawPath(p, pt); }
                EndUnbounded(cv);
            }
        }
        static void Stroke(Cv cv, SKPath devPath)
        {
            var s = cv.s; var c = cv.c; cv.ver++;
            if (!s.m.TryInvert(out var inv)) return;
            using (var p = new SKPath(devPath))
            {
                p.Transform(inv);
                BeginUnbounded(cv);
                c.SetMatrix(s.m);
                bool fs = FastShadow(cv);
                using (var pt = MakePaint(cv, s.stroke, true, false, fs)) { if (fs) Shadowed(cv, pt, q => c.DrawPath(p, q)); else c.DrawPath(p, pt); }
                EndUnbounded(cv);
            }
        }
        static void Arc(Cv cv, double x, double y, double rx, double ry, double rot, double a0, double a1, bool ccw)
        {
            if (rx < 0 || ry < 0) return;
            double sweep;
            double tau = Math.PI * 2;
            if (!ccw) { double d = a1 - a0; if (d >= tau) sweep = tau; else { sweep = d % tau; if (sweep < 0) sweep += tau; } }
            else { double d = a0 - a1; if (d >= tau) sweep = -tau; else { double t = d % tau; if (t < 0) t += tau; sweep = -t; } }
            var local = SKMatrix.Concat(cv.s.m, SKMatrix.Concat(SKMatrix.CreateTranslation((float)x, (float)y), SKMatrix.CreateRotation((float)rot)));
            var oval = new SKRect((float)-rx, (float)-ry, (float)rx, (float)ry);
            using (var tp = new SKPath())
            {
                float st = (float)(a0 * 180 / Math.PI), sw = (float)(sweep * 180 / Math.PI);
                if (Math.Abs(sw) < 1e-6f) { tp.MoveTo((float)(rx * Math.Cos(a0)), (float)(ry * Math.Sin(a0))); }
                else if (Math.Abs(sw) > 180) { tp.ArcTo(oval, st, sw / 2, true); tp.ArcTo(oval, st + sw / 2, sw / 2, false); }
                else tp.ArcTo(oval, st, sw, true);
                tp.Transform(local);
                if (cv.path.PointCount == 0) cv.path.AddPath(tp, SKPathAddMode.Append);
                else cv.path.AddPath(tp, SKPathAddMode.Extend);
            }
        }
        static void ArcTo(Cv cv, float x1, float y1, float x2, float y2, float r)
        {
            var s = cv.s;
            if (cv.path.PointCount == 0) { cv.path.MoveTo(s.m.MapPoint(x1, y1)); return; }
            if (!s.m.TryInvert(out var inv)) return;
            var last = cv.path.LastPoint; var p0 = inv.MapPoint(last);
            using (var tp = new SKPath())
            {
                tp.MoveTo(p0); tp.ArcTo(new SKPoint(x1, y1), new SKPoint(x2, y2), r); tp.Transform(s.m);
                cv.path.AddPath(tp, SKPathAddMode.Extend);
            }
        }

        public static float[] Measure(string font, string text, float ls)
        {
            var fs = Fonts.Get(font);
            float w = Fonts.Layout(fs, text, ls, null, out var b);
            return new float[] { w, -b.Top, b.Bottom, -b.Left, b.Right, fs.Asc, fs.Desc };
        }

        static void Text(Cv cv, string text, float x, float y, float maxW, bool stroke)
        {
            var s = cv.s; var fs = Fonts.Get(s.font); cv.ver++;
            float w = Fonts.Layout(fs, text, s.ls, runs, out var bounds);
            if (runs.Count == 0) return;
            float sx = 1; if (maxW >= 0 && w > maxW) { if (maxW <= 0) return; sx = maxW / w; }
            // align: 0 start 1 end 2 left 3 right 4 center
            float ox = 0; int al = s.align;
            if (al == 4) ox = -w / 2; else if (al == 1 || al == 3) ox = -w;
            float em = fs.Asc + fs.Desc; float ea = em > 0 ? fs.Asc / em * fs.Size : fs.Size * 0.8f; float ed = fs.Size - ea;
            float oy = 0; // 0 alphabetic 1 top 2 hanging 3 middle 4 ideographic 5 bottom
            switch (s.baseline) { case 1: oy = ea; break; case 2: oy = ea * 0.8f; break; case 3: oy = ea - fs.Size / 2; break; case 4: oy = -ed; break; case 5: oy = -ed; break; }
            using (var bld = new SKTextBlobBuilder())
            {
                foreach (var r in runs)
                {
                    var rb = bld.AllocatePositionedRun(r.Font, r.Glyphs.Length);
                    var gs = rb.GetGlyphSpan(); var ps = rb.GetPositionSpan();
                    for (int k = 0; k < r.Glyphs.Length; k++) { gs[k] = r.Glyphs[k]; ps[k] = new SKPoint(r.X[k] + ox, 0); }
                }
                using (var blob = bld.Build())
                {
                    if (blob == null) return;
                    BeginUnbounded(cv);
                    var m = SKMatrix.Concat(s.m, SKMatrix.Concat(SKMatrix.CreateTranslation(x, y + oy), SKMatrix.CreateScale(sx, 1)));
                    if (sx != 1) { m = SKMatrix.Concat(s.m, SKMatrix.CreateTranslation(x, y + oy)); m = SKMatrix.Concat(m, SKMatrix.CreateScale(sx, 1)); }
                    cv.c.SetMatrix(m);
                    bool fsh = FastShadow(cv);
                    using (var pt = MakePaint(cv, stroke ? s.stroke : s.fill, stroke, false, fsh))
                    {
                        if (s.fill.kind != 0 || (stroke && s.stroke.kind != 0)) { pt.Shader?.Dispose(); var inv = Inv(SKMatrix.Concat(SKMatrix.CreateTranslation(x, y + oy), SKMatrix.CreateScale(sx, 1))); pt.Shader = Shader(cv, stroke ? s.stroke : s.fill, inv); }
                        if (fsh) Shadowed(cv, pt, q => cv.c.DrawText(blob, 0, 0, q)); else cv.c.DrawText(blob, 0, 0, pt);
                    }
                    EndUnbounded(cv);
                }
            }
        }
        static void DrawImg(Cv cv, int srcId, float sx, float sy, float sw, float sh, float dx, float dy, float dw, float dh)
        {
            var src = Get(srcId); if (src == null || src.surf == null) return;
            var img = src == cv ? cv.surf.Snapshot() : src.Snap(); if (img == null) return;
            if (sw < 0) { sx += sw; sw = -sw; } if (sh < 0) { sy += sh; sh = -sh; }
            if (dw < 0) { dx += dw; dw = -dw; } if (dh < 0) { dy += dh; dh = -dh; }
            if (sw == 0 || sh == 0 || dw == 0 || dh == 0) { if (src == cv) img.Dispose(); return; }
            // clip source rect to image bounds, adjust destination proportionally
            float fx = dw / sw, fy = dh / sh;
            if (sx < 0) { dx -= sx * fx; dw += sx * fx; sw += sx; sx = 0; }
            if (sy < 0) { dy -= sy * fy; dh += sy * fy; sh += sy; sy = 0; }
            if (sx + sw > img.Width) { float o = sx + sw - img.Width; sw -= o; dw -= o * fx; }
            if (sy + sh > img.Height) { float o = sy + sh - img.Height; sh -= o; dh -= o * fy; }
            if (sw <= 0 || sh <= 0) { if (src == cv) img.Dispose(); return; }
            cv.ver++;
            BeginUnbounded(cv);
            cv.c.SetMatrix(cv.s.m);
            using (var pt = MakePaint(cv, new Paint { kind = 0, col = SKColors.Black }, false, false))
            {
                pt.Color = new SKColor(0, 0, 0, (byte)Math.Round(255 * Math.Max(0, Math.Min(1, cv.s.alpha))));
                pt.FilterQuality = cv.s.smooth ? SKFilterQuality.Low : SKFilterQuality.None;
                cv.c.DrawImage(img, new SKRect(sx, sy, sx + sw, sy + sh), new SKRect(dx, dy, dx + dw, dy + dh), pt);
            }
            EndUnbounded(cv);
            if (src == cv) img.Dispose();
        }

        public static byte[] GetImageData(int id, int x, int y, int w, int h)
        {
            var res = new byte[Math.Max(0, w) * Math.Max(0, h) * 4];
            var c = Get(id); if (c == null || c.surf == null || w <= 0 || h <= 0) return res;
            var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            var hnd = GCHandle.Alloc(res, GCHandleType.Pinned);
            try { c.surf.ReadPixels(info, hnd.AddrOfPinnedObject(), w * 4, x, y); } finally { hnd.Free(); }
            return res;
        }
        public static void PutImageData(int id, int x, int y, int w, int h, byte[] data)
        {
            var c = Get(id); if (c == null || c.surf == null || w <= 0 || h <= 0 || data.Length < w * h * 4) return;
            c.ver++;
            var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            var hnd = GCHandle.Alloc(data, GCHandleType.Pinned);
            try
            {
                using (var img = SKImage.FromPixelCopy(info, hnd.AddrOfPinnedObject(), w * 4))
                {
                    var cc = c.surf.Canvas; cc.Save(); cc.ResetMatrix();
                    // putImageData ignores clip, alpha, composite and shadows: plain copy
                    using (var p = new SKPaint { BlendMode = SKBlendMode.Src, FilterQuality = SKFilterQuality.None })
                    { cc.ClipRect(new SKRect(x, y, x + w, y + h), SKClipOperation.Intersect, false); cc.DrawImage(img, x, y, p); }
                    cc.Restore();
                }
            }
            finally { hnd.Free(); }
        }
        public static string ToDataURL(int id)
        {
            var c = Get(id); if (c == null || c.surf == null) return "data:,";
            using (var img0 = c.surf.Snapshot()) using (var img = img0.ToRasterImage()) using (var d = img.Encode(SKEncodedImageFormat.Png, 90)) return "data:image/png;base64," + Convert.ToBase64String(d.ToArray());
        }
    }
}
