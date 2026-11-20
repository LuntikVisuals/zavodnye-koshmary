// Helpers that give translated code the exact JS semantics (truthiness, ||, Math.round, toFixed, array helpers).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
namespace WW
{
    public class JO : Dictionary<string, object> { }
    public static class TX
    {
        public static bool jt(bool b) => b;
        public static bool jt(float f) => f != 0 && !float.IsNaN(f);
        public static bool jt(double f) => f != 0 && !double.IsNaN(f);
        public static bool jt(int i) => i != 0;
        public static bool jt(string s) => !string.IsNullOrEmpty(s);
        public static bool jt(object o) => o switch { null => false, bool b => b, float f => jt(f), double d => jt(d), int i => i != 0, string s => s.Length > 0, _ => true };
        public static float jor(float a, float b) => jt(a) ? a : b;
        public static string jor(string a, string b) => jt(a) ? a : b;
        public static T1 jor<T1>(T1 a, T1 b) where T1 : class => jt((object)a) ? a : b;
        public static float jand(bool a, float b) => a ? b : 0;
        public static float jround(float x) => Mathf.Floor(x + 0.5f);
        public static float trunc(float x) => x < 0 ? Mathf.Ceil(x) : Mathf.Floor(x);
        public static int jlen(string s) => s?.Length ?? 0;
        public static int jlen(ICollection c) => c.Count;
        public static int jlen<T1>(IReadOnlyCollection<T1> c) => c.Count;
        public static int jlen<T1>(List<T1> c) => c.Count;
        public static int jlen<T1>(T1[] c) => c.Length;
        public static void jeach<T1>(IEnumerable<T1> a, Action<T1> f) { foreach (var x in a.ToList()) f(x); }
        public static void jeach<T1>(IEnumerable<T1> a, Action<T1, int> f) { int i = 0; foreach (var x in a.ToList()) f(x, i++); }
        public static string jfixed(float v, float n) => Math.Round((decimal)v, (int)n, MidpointRounding.AwayFromZero).ToString("F" + (int)n, CultureInfo.InvariantCulture);
        public static string jstr(object o) => o switch { null => "null", float f => fstr(f), double d => fstr((float)d), bool b => b ? "true" : "false", _ => o.ToString() };
        public static string fstr(float f) { if (f == Mathf.Floor(f) && Mathf.Abs(f) < 1e15f) return ((long)f).ToString(CultureInfo.InvariantCulture); return f.ToString("R", CultureInfo.InvariantCulture); }
        public static float jnum(object o) => o switch { null => 0, float f => f, double d => (float)d, int i => i, bool b => b ? 1 : 0, string s => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : float.NaN, _ => float.NaN };
        public static float parseInt(object o) { var s = jstr(o).Trim(); int i = 0; if (i < s.Length && (s[i] == '-' || s[i] == '+')) i++; while (i < s.Length && char.IsDigit(s[i])) i++; return int.TryParse(s.Substring(0, i), out var v) ? v : float.NaN; }
        public static string jslice(string s, float a) => jslice(s, a, s.Length);
        public static string jslice(string s, float a, float b) { int n = s.Length; int i = (int)(a < 0 ? Math.Max(0, n + a) : Math.Min(a, n)), j = (int)(b < 0 ? Math.Max(0, n + b) : Math.Min(b, n)); return j > i ? s.Substring(i, j - i) : ""; }
        public static List<T1> jslice<T1>(IList<T1> s, float a) => jslice(s, a, s.Count);
        public static List<T1> jslice<T1>(IList<T1> s, float a, float b) { int n = s.Count; int i = (int)(a < 0 ? Math.Max(0, n + a) : Math.Min(a, n)), j = (int)(b < 0 ? Math.Max(0, n + b) : Math.Min(b, n)); var r = new List<T1>(); for (int k = i; k < j; k++) r.Add(s[k]); return r; }
        public static string[] jsplit(string s, string sep) => sep == "" ? s.Select(ch => ch.ToString()).ToArray() : s.Split(new[] { sep }, StringSplitOptions.None);
        public static string jrep(string s, string a, string b) { int i = s.IndexOf(a, StringComparison.Ordinal); return i < 0 ? s : s.Substring(0, i) + b + s.Substring(i + a.Length); }
        public static T1 jpop<T1>(List<T1> l) { if (l.Count == 0) return default; var v = l[l.Count - 1]; l.RemoveAt(l.Count - 1); return v; }
        public static T1 jshift<T1>(List<T1> l) { if (l.Count == 0) return default; var v = l[0]; l.RemoveAt(0); return v; }
        public static List<T2> SelectL<T1, T2>(this IEnumerable<T1> a, Func<T1, T2> f) => a.Select(f).ToList();
        public static List<T2> SelectL<T1, T2>(this IEnumerable<T1> a, Func<T1, int, T2> f) => a.Select(f).ToList();
        public static List<T1> WhereL<T1>(this IEnumerable<T1> a, Func<T1, bool> f) => a.Where(f).ToList();
        public static T1 Find1<T1>(this IEnumerable<T1> a, Func<T1, bool> f) => a.FirstOrDefault(f);
        public static int IndexOf<T1>(this T1[] a, T1 v) => Array.IndexOf(a, v);
        public static bool Contains<T1>(this T1[] a, T1 v) => Array.IndexOf(a, v) >= 0;
        public static string Repeat(this string s, float n) => string.Concat(Enumerable.Repeat(s, Math.Max(0, (int)n)));
        public static string PadStart(this string s, float n, string p) { while (s.Length < n) s = p + s; return s.Substring(Math.Max(0, s.Length - (int)Math.Max(n, s.Length))); }
        public static IEnumerable<string> jkeys(IDictionary d) { foreach (var k in d.Keys) yield return k.ToString(); }
        public static string typeof_(object o) => o switch { null => "undefined", string _ => "string", float _ => "number", double _ => "number", int _ => "number", bool _ => "boolean", Delegate _ => "function", _ => "object" };
        public static float F(object o) => jnum(o);
        public static void rrect(Cv c, float x, float y, float w, float h, float r) { c.beginPath(); c.rrect(x, y, w, h, r); }
        public static float now() => Time.realtimeSinceStartup * 1000f;
        public static double dateNow() => (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
        // b_core.js mulberry32 — bit-exact
        public static Func<float> mulberry(float seed) { int a = (int)(long)seed; return () => { unchecked { a = a + 0x6D2B79F5; int t = (a ^ (int)((uint)a >> 15)) * (1 | a); t = (t + (t ^ (int)((uint)t >> 7)) * (61 | t)) ^ t; return (float)((double)((uint)(t ^ (int)((uint)t >> 14))) / 4294967296.0); } }; }
    }
}
namespace WW
{
    public static class TX2
    {
        public static void Deconstruct(this float[] a, out float x, out float y) { x = a[0]; y = a[1]; }
        public static void Deconstruct(this float[] a, out float x, out float y, out float z) { x = a[0]; y = a[1]; z = a[2]; }
        public static void Deconstruct(this float[] a, out float x, out float y, out float z, out float w) { x = a[0]; y = a[1]; z = a[2]; w = a[3]; }
        public static void Deconstruct(this float[] a, out float x, out float y, out float z, out float w, out float v) { x = a[0]; y = a[1]; z = a[2]; w = a[3]; v = a[4]; }
        public static void Deconstruct(this float[] a, out float x, out float y, out float z, out float w, out float v, out float u) { x = a[0]; y = a[1]; z = a[2]; w = a[3]; v = a[4]; u = a[5]; }
        public static void Deconstruct(this string[] a, out string x, out string y) { x = a[0]; y = a[1]; }
        public static void Deconstruct(this string[] a, out string x, out string y, out string z) { x = a[0]; y = a[1]; z = a[2]; }
    }
}
