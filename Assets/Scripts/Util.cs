// Windup Wonderland — native Unity port. Small helpers that mirror the JS helpers of v4.0.1 (b_core.js) 1:1.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace WW
{
    public static class JS
    {
        public const float TAU = Mathf.PI * 2f;
        public const float PI = Mathf.PI;
        static System.Random R = new System.Random();
        public static void Seed(int s) { R = new System.Random(s); }
        public static float random() => (float)R.NextDouble();
        public static float rnd(float a, float b) => a + random() * (b - a);
        public static int rint(int a, int b) => (int)Math.Floor(a + random() * (b - a + 1));
        public static T pick<T>(IList<T> a) => a[(int)Math.Floor(random() * a.Count)];
        public static List<T> shuffle<T>(List<T> a) { for (int i = a.Count - 1; i > 0; i--) { int j = (int)Math.Floor(random() * (i + 1)); var t = a[i]; a[i] = a[j]; a[j] = t; } return a; }
        public static float clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
        public static float lerp(float a, float b, float t) => a + (b - a) * t;
        public static float dxy(float x1, float y1, float x2, float y2) { float dx = x2 - x1, dy = y2 - y1; return Mathf.Sqrt(dx * dx + dy * dy); }
        public static float hypot(float x, float y) => Mathf.Sqrt(x * x + y * y);
        public static float angDiff(float a, float b) { float d = (b - a) % TAU; if (d > PI) d -= TAU; if (d < -PI) d += TAU; return d; }
        public static float atan2(float y, float x) => Mathf.Atan2(y, x);
        public static int sign(float v) => v > 0 ? 1 : v < 0 ? -1 : 0;
        public static string fmtT(float s) { int v = Math.Max(0, (int)Math.Ceiling(s)); return (v / 60) + ":" + (v % 60).ToString("00"); }

        // "#rrggbb", "#rgb", "rgba(r,g,b,a)", "rgb(r,g,b)"
        static readonly Dictionary<string, Color> _cc = new Dictionary<string, Color>();
        public static Color col(string s)
        {
            if (string.IsNullOrEmpty(s)) return Color.white;
            if (_cc.TryGetValue(s, out var c)) return c;
            c = Color.white;
            try
            {
                if (s[0] == '#')
                {
                    string h = s.Substring(1);
                    if (h.Length == 3) h = "" + h[0] + h[0] + h[1] + h[1] + h[2] + h[2];
                    int n = int.Parse(h.Substring(0, 6), NumberStyles.HexNumber);
                    c = new Color(((n >> 16) & 255) / 255f, ((n >> 8) & 255) / 255f, (n & 255) / 255f, 1);
                }
                else if (s.StartsWith("rgb"))
                {
                    int a = s.IndexOf('('), b = s.IndexOf(')');
                    var p = s.Substring(a + 1, b - a - 1).Split(',');
                    c = new Color(float.Parse(p[0], CultureInfo.InvariantCulture) / 255f, float.Parse(p[1], CultureInfo.InvariantCulture) / 255f, float.Parse(p[2], CultureInfo.InvariantCulture) / 255f, p.Length > 3 ? float.Parse(p[3], CultureInfo.InvariantCulture) : 1f);
                }
            }
            catch { }
            if (_cc.Count > 6000) _cc.Clear(); _cc[s] = c; return c;
        }
        public static Color col(string s, float a) { var c = col(s); c.a = a; return c; }
        // shade() from c_map.js
        public static string hexA(string hex, float a) { var c = col(hex); return "rgba(" + (int)Mathf.Round(c.r * 255) + "," + (int)Mathf.Round(c.g * 255) + "," + (int)Mathf.Round(c.b * 255) + "," + a.ToString(CultureInfo.InvariantCulture) + ")"; }
        public static string shadeS(string hex, float f) { var c = shade(hex, f); return "#" + ColorUtility.ToHtmlStringRGB(c); }
        public static Color shade(string hex, float f)
        {
            var c = col(hex); float r = c.r * 255, g = c.g * 255, b = c.b * 255;
            if (f < 0) { r *= 1 + f; g *= 1 + f; b *= 1 + f; } else { r += (255 - r) * f; g += (255 - g) * f; b += (255 - b) * f; }
            return new Color(((int)r) / 255f, ((int)g) / 255f, ((int)b) / 255f, 1);
        }
    }

    /// Minimal JSON reader (objects → Dictionary&lt;string,object&gt;, arrays → List&lt;object&gt;, numbers → double).
    public static class Json
    {
        public static object Parse(string s) { int i = 0; return Val(s, ref i); }
        static void Ws(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
        static object Val(string s, ref int i)
        {
            Ws(s, ref i); char c = s[i];
            if (c == '{') { i++; var d = new Dictionary<string, object>(); Ws(s, ref i); if (s[i] == '}') { i++; return d; } for (; ; ) { Ws(s, ref i); string k = Str(s, ref i); Ws(s, ref i); i++; d[k] = Val(s, ref i); Ws(s, ref i); if (s[i] == ',') { i++; continue; } i++; return d; } }
            if (c == '[') { i++; var l = new List<object>(); Ws(s, ref i); if (s[i] == ']') { i++; return l; } for (; ; ) { l.Add(Val(s, ref i)); Ws(s, ref i); if (s[i] == ',') { i++; continue; } i++; return l; } }
            if (c == '"') return Str(s, ref i);
            if (s.Substring(i, Math.Min(4, s.Length - i)) == "true") { i += 4; return true; }
            if (s.Substring(i, Math.Min(5, s.Length - i)) == "false") { i += 5; return false; }
            if (s.Substring(i, Math.Min(4, s.Length - i)) == "null") { i += 4; return null; }
            int st = i; while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            return double.Parse(s.Substring(st, i - st), CultureInfo.InvariantCulture);
        }
        static string Str(string s, ref int i)
        {
            var sb = new StringBuilder(); i++;
            while (s[i] != '"')
            {
                char c = s[i++];
                if (c == '\\')
                {
                    char e = s[i++];
                    switch (e) { case 'n': sb.Append('\n'); break; case 't': sb.Append('\t'); break; case 'r': sb.Append('\r'); break; case 'b': sb.Append('\b'); break; case 'f': sb.Append('\f'); break; case 'u': sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber)); i += 4; break; default: sb.Append(e); break; }
                }
                else sb.Append(c);
            }
            i++; return sb.ToString();
        }
        public static string Write(object o) { var sb = new StringBuilder(); W(sb, o); return sb.ToString(); }
        static void W(StringBuilder sb, object o)
        {
            switch (o)
            {
                case null: sb.Append("null"); break;
                case string s: sb.Append('"'); foreach (char c in s) { if (c == '"') sb.Append("\\\""); else if (c == '\\') sb.Append("\\\\"); else if (c == '\n') sb.Append("\\n"); else if (c < 32) sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c); } sb.Append('"'); break;
                case bool b: sb.Append(b ? "true" : "false"); break;
                case IDictionary d: { sb.Append('{'); bool f = true; foreach (DictionaryEntry e in d) { if (!f) sb.Append(','); f = false; W(sb, e.Key.ToString()); sb.Append(':'); W(sb, e.Value); } sb.Append('}'); break; }
                case IList l: { sb.Append('['); for (int i = 0; i < l.Count; i++) { if (i > 0) sb.Append(','); W(sb, l[i]); } sb.Append(']'); break; }
                case double dd: sb.Append(dd.ToString("R", CultureInfo.InvariantCulture)); break;
                case float ff: sb.Append(((double)ff).ToString("R", CultureInfo.InvariantCulture)); break;
                case int ii: sb.Append(ii); break;
                case long ll: sb.Append(ll); break;
                default: sb.Append(Convert.ToDouble(o, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture)); break;
            }
        }
        // accessors
        public static Dictionary<string, object> O(object o, string k) => (o as Dictionary<string, object>)?.TryGetValue(k, out var v) == true ? v as Dictionary<string, object> : null;
        public static List<object> L(object o, string k) => (o as Dictionary<string, object>)?.TryGetValue(k, out var v) == true ? v as List<object> : null;
        public static string S(object o, string k, string def = null) => (o as Dictionary<string, object>)?.TryGetValue(k, out var v) == true && v != null ? v.ToString() : def;
        public static float F(object o, string k, float def = 0) => (o as Dictionary<string, object>)?.TryGetValue(k, out var v) == true && v is double d ? (float)d : def;
        public static bool Has(object o, string k) => (o as Dictionary<string, object>)?.ContainsKey(k) == true;
        public static int[] Pt(object o) { var l = (List<object>)o; return new[] { (int)(double)l[0], (int)(double)l[1] }; }
        public static List<int[]> Pts(object o, string k) { var r = new List<int[]>(); var l = L(o, k); if (l != null) foreach (var p in l) r.Add(Pt(p)); return r; }
    }
}
