using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace WWJS
{
    public static partial class Realm
    {
        static string TS(V th) { if (th.o is string s) return s; if (th.o is JsPrimWrap w && w.prim.o is string ws) return ws; if (th.IsNullish) throw R.TypeErr("String.prototype method called on null or undefined"); return R.ToStr(th); }
        public static JsFunction StringCtor;
        static void InitString()
        {
            var S = StringCtor = Ctor("String", 1, StringProto, (th, a) => a.Length == 0 ? "" : a[0].o is JsSymbol sy ? (V)sy.ToString() : R.ToStr(a[0]), (f, a, nt) => new JsPrimWrap(a.Length == 0 ? "" : R.ToStr(a[0])));
            DefN(S, "fromCharCode", 1, (th, a) => { var sb = new StringBuilder(a.Length); foreach (var x in a) sb.Append((char)(ushort)R.ToInt32(x)); return sb.ToString(); });
            Def1(S, "fromCharCode", (th, x) => R.CharStr((char)(ushort)R.ToInt32(x))).fa = (th, a) => { var sb = new StringBuilder(a.Length); foreach (var x in a) sb.Append((char)(ushort)R.ToInt32(x)); return sb.ToString(); };
            DefN(S, "fromCodePoint", 1, (th, a) => { var sb = new StringBuilder(); foreach (var x in a) { double d = R.ToNum(x); if (d < 0 || d > 0x10FFFF || d != Math.Floor(d)) throw R.RangeErr("Invalid code point " + R.ToStr(x)); sb.Append(char.ConvertFromUtf32((int)d)); } return sb.ToString(); });
            var P = StringProto;
            Def0(P, "toString", th => TS(th)); Def0(P, "valueOf", th => TS(th));
            Def1(P, "charAt", (th, i) => { var s = TS(th); double d = R.ToInteger(i); return d >= 0 && d < s.Length ? R.CharStr(s[(int)d]) : ""; });
            Def1(P, "charCodeAt", (th, i) => { var s = TS(th); double d = R.ToInteger(i); return d >= 0 && d < s.Length ? (V)(int)s[(int)d] : double.NaN; });
            Def1(P, "codePointAt", (th, i) => { var s = TS(th); double d = R.ToInteger(i); if (d < 0 || d >= s.Length) return default; int k = (int)d; if (char.IsHighSurrogate(s[k]) && k + 1 < s.Length && char.IsLowSurrogate(s[k + 1])) return char.ConvertToUtf32(s[k], s[k + 1]); return (int)s[k]; });
            Def1(P, "at", (th, i) => { var s = TS(th); int n = (int)R.ToInteger(i); if (n < 0) n += s.Length; return n >= 0 && n < s.Length ? R.CharStr(s[n]) : default(V); });
            Def2(P, "indexOf", (th, x, p) => { var s = TS(th); int st = (int)Math.Min(Math.Max(R.ToInteger(p), 0), s.Length); return s.IndexOf(R.ToStr(x), st, StringComparison.Ordinal); });
            Def2(P, "lastIndexOf", (th, x, p) => { var s = TS(th); var t = R.ToStr(x); double pn = R.ToNum(p); int st = double.IsNaN(pn) ? s.Length : (int)Math.Min(Math.Max(Math.Truncate(pn), 0), s.Length); for (int i = Math.Min(st, s.Length - t.Length); i >= 0; i--) if (string.CompareOrdinal(s, i, t, 0, t.Length) == 0) return i; return -1; });
            Def2(P, "includes", (th, x, p) => { var s = TS(th); if (x.o is JsRegExp) throw R.TypeErr("First argument to String.prototype.includes must not be a regular expression"); int st = (int)Math.Min(Math.Max(R.ToInteger(p), 0), s.Length); return s.IndexOf(R.ToStr(x), st, StringComparison.Ordinal) >= 0; });
            Def2(P, "startsWith", (th, x, p) => { var s = TS(th); var t = R.ToStr(x); int st = (int)Math.Min(Math.Max(R.ToInteger(p), 0), s.Length); return st + t.Length <= s.Length && string.CompareOrdinal(s, st, t, 0, t.Length) == 0; });
            Def2(P, "endsWith", (th, x, p) => { var s = TS(th); var t = R.ToStr(x); int end = p.IsUndef ? s.Length : (int)Math.Min(Math.Max(R.ToInteger(p), 0), s.Length); int st = end - t.Length; return st >= 0 && string.CompareOrdinal(s, st, t, 0, t.Length) == 0; });
            Def2(P, "slice", (th, a, b) => { var s = TS(th); int len = s.Length; int x = RelIdx(a, len, 0), y = RelIdx(b, len, len); return y > x ? s.Substring(x, y - x) : ""; });
            Def2(P, "substring", (th, a, b) => { var s = TS(th); int len = s.Length; int x = (int)Math.Min(Math.Max(R.ToInteger(a), 0), len); int y = b.IsUndef ? len : (int)Math.Min(Math.Max(R.ToInteger(b), 0), len); if (x > y) { var t = x; x = y; y = t; } return s.Substring(x, y - x); });
            Def2(P, "substr", (th, a, b) => { var s = TS(th); int len = s.Length; int x = RelIdx(a, len, 0); int n = b.IsUndef ? len - x : (int)Math.Min(Math.Max(R.ToInteger(b), 0), len - x); return n > 0 ? s.Substring(x, n) : ""; });
            Def0(P, "toUpperCase", th => TS(th).ToUpperInvariant()); Def0(P, "toLowerCase", th => TS(th).ToLowerInvariant());
            Def0(P, "toLocaleUpperCase", th => TS(th).ToUpperInvariant()); Def0(P, "toLocaleLowerCase", th => TS(th).ToLowerInvariant());
            Def0(P, "trim", th => R.JsTrim(TS(th)));
            Def0(P, "trimStart", th => { var s = TS(th); int i = 0; while (i < s.Length && R.IsWs(s[i])) i++; return s.Substring(i); });
            Def0(P, "trimEnd", th => { var s = TS(th); int i = s.Length; while (i > 0 && R.IsWs(s[i - 1])) i--; return s.Substring(0, i); });
            P.DefineOwn(PK.Of("trimLeft"), P.Get(PK.Of("trimStart")), JsObject.NONENUM); P.DefineOwn(PK.Of("trimRight"), P.Get(PK.Of("trimEnd")), JsObject.NONENUM);
            Def2(P, "padStart", (th, n, f) => Pad(TS(th), n, f, true)); Def2(P, "padEnd", (th, n, f) => Pad(TS(th), n, f, false));
            Def1(P, "repeat", (th, n) => { var s = TS(th); double c = R.ToInteger(n); if (c < 0 || double.IsInfinity(c)) throw R.RangeErr("Invalid count value: " + R.ToStr(n)); var sb = new StringBuilder(s.Length * (int)c); for (int i = 0; i < c; i++) sb.Append(s); return sb.ToString(); });
            DefN(P, "concat", 1, (th, a) => { var sb = new StringBuilder(TS(th)); foreach (var x in a) sb.Append(R.ToStr(x)); return sb.ToString(); });
            Def2(P, "split", (th, sep, lim) => Split(TS(th), sep, lim));
            Def2(P, "replace", (th, pat, rep) => Replace(TS(th), pat, rep, false));
            Def2(P, "replaceAll", (th, pat, rep) => Replace(TS(th), pat, rep, true));
            Def1(P, "match", (th, re) => { var s = TS(th); var rx = re.o as JsRegExp ?? JsRegExp.Make(re.IsUndef ? "(?:)" : R.ToStr(re), ""); return rx.Match(s); });
            Def1(P, "matchAll", (th, re) => { var s = TS(th); var rx = re.o as JsRegExp ?? JsRegExp.Make(R.ToStr(re), "g"); return new JsIter(rx.MatchAll(s)); });
            Def1(P, "search", (th, re) => { var s = TS(th); var rx = re.o as JsRegExp ?? JsRegExp.Make(R.ToStr(re), ""); var m = rx.rx.Match(s); return m.Success ? m.Index : -1; });
            Def1(P, "localeCompare", (th, o) => Math.Sign(string.Compare(TS(th), R.ToStr(o), CultureInfo.InvariantCulture, CompareOptions.None)));
            Def1(P, "normalize", (th, f) => { var s = TS(th); var form = f.IsUndef ? "NFC" : R.ToStr(f); return s.Normalize(form == "NFD" ? NormalizationForm.FormD : form == "NFKC" ? NormalizationForm.FormKC : form == "NFKD" ? NormalizationForm.FormKD : NormalizationForm.FormC); });
            P.DefineOwn(K.iterator, R.Fn("[Symbol.iterator]", 0, (F0)(th => new JsIter(R.IterStr(TS(th))))), JsObject.NONENUM);
            // Boolean
            Ctor("Boolean", 1, BooleanProto, (th, a) => R.T(A(a, 0)), (f, a, nt) => new JsPrimWrap(R.T(A(a, 0))));
            Def0(BooleanProto, "toString", th => R.ToStr(th.o is JsPrimWrap w ? w.prim : th)); Def0(BooleanProto, "valueOf", th => th.o is JsPrimWrap w ? w.prim : th);
            // Symbol
            var Sy = Ctor("Symbol", 0, SymbolProto, (th, a) => new V(new JsSymbol(a.Length > 0 && !a[0].IsUndef ? R.ToStr(a[0]) : ""), 0), (f, a, nt) => throw R.TypeErr("Symbol is not a constructor"));
            Sy.ctor = false; Sy.DefineOwn(PK.Of("iterator"), new V(new JsSymbol("Symbol.iterator", K.iterator), 0), JsObject.NONENUM);
            Sy.DefineOwn(PK.Of("toPrimitive"), new V(new JsSymbol("Symbol.toPrimitive", K.toPrimitive), 0), JsObject.NONENUM);
            Sy.DefineOwn(PK.Of("toStringTag"), new V(new JsSymbol("Symbol.toStringTag", K.toStringTag), 0), JsObject.NONENUM);
            Sy.DefineOwn(PK.Of("hasInstance"), new V(new JsSymbol("Symbol.hasInstance", K.hasInstance), 0), JsObject.NONENUM);
            var symReg = new Dictionary<string, JsSymbol>();
            Def1(Sy, "for", (th, k) => { var s = R.ToStr(k); if (!symReg.TryGetValue(s, out var sy)) symReg[s] = sy = new JsSymbol(s); return new V(sy, 0); });
            Def0(SymbolProto, "toString", th => th.o is JsSymbol sy ? sy.ToString() : "Symbol()");
        }
        static V Pad(string s, V n, V f, bool start)
        {
            int len = (int)R.ToInteger(n); string fill = f.IsUndef ? " " : R.ToStr(f);
            if (len <= s.Length || fill.Length == 0) return s;
            var sb = new StringBuilder(); int need = len - s.Length; while (sb.Length < need) sb.Append(fill); sb.Length = need;
            return start ? sb + s : s + sb;
        }
        static V Split(string s, V sep, V lim)
        {
            uint limit = lim.IsUndef ? uint.MaxValue : R.ToUint32(lim);
            var r = new JsArray(); if (limit == 0) return r;
            if (sep.o is JsRegExp rx) return rx.Split(s, limit);
            if (sep.IsUndef) { r.items.Add(s); return r; }
            var t = R.ToStr(sep);
            if (t.Length == 0) { for (int i = 0; i < s.Length && r.items.Count < limit; i++) r.items.Add(R.CharStr(s[i])); return r; }
            int p = 0;
            while (true) { int q = s.IndexOf(t, p, StringComparison.Ordinal); if (q < 0) break; r.items.Add(s.Substring(p, q - p)); if (r.items.Count >= limit) return r; p = q + t.Length; }
            r.items.Add(s.Substring(p));
            return r;
        }
        static V Replace(string s, V pat, V rep, bool all)
        {
            if (pat.o is JsRegExp rx) { if (all && !rx.global) throw R.TypeErr("replaceAll must be called with a global RegExp"); return rx.Replace(s, rep); }
            var t = R.ToStr(pat); var fn = rep.o as JsFunction; string rs = fn == null ? R.ToStr(rep) : null;
            var sb = new StringBuilder(); int p = 0;
            while (true)
            {
                int q = t.Length == 0 && p > s.Length ? -1 : s.IndexOf(t, Math.Min(p, s.Length), StringComparison.Ordinal);
                if (q < 0) break;
                sb.Append(s, p, q - p);
                if (fn != null) sb.Append(R.ToStr(fn.Call(default, t, q, s))); else JsRegExp.Expand(sb, rs, s, q, t, null, null);
                p = q + t.Length;
                if (!all) break;
                if (t.Length == 0) { if (q < s.Length) sb.Append(s[q]); p = q + 1; if (p > s.Length) break; }
            }
            if (p <= s.Length) sb.Append(s, p, s.Length - p);
            return sb.ToString();
        }
        // ---------------- Number ----------------
        static double TN(V th) { if (th.IsNum) return th.n; if (th.o is JsPrimWrap w && w.prim.IsNum) return w.prim.n; throw R.TypeErr("Number.prototype method called on incompatible receiver"); }
        static void InitNumber()
        {
            var N = Ctor("Number", 1, NumberProto, (th, a) => a.Length == 0 ? 0 : R.ToNum(a[0]), (f, a, nt) => new JsPrimWrap(a.Length == 0 ? 0 : R.ToNum(a[0])));
            Def1(N, "isInteger", (th, v) => v.IsNum && !double.IsInfinity(v.n) && Math.Floor(v.n) == v.n);
            Def1(N, "isSafeInteger", (th, v) => v.IsNum && Math.Floor(v.n) == v.n && Math.Abs(v.n) <= 9007199254740991);
            Def1(N, "isFinite", (th, v) => v.IsNum && !double.IsNaN(v.n) && !double.IsInfinity(v.n));
            Def1(N, "isNaN", (th, v) => v.IsNum && double.IsNaN(v.n));
            var pf = Def1(N, "parseFloat", (th, v) => R.ParseFloat(R.ToStr(v))); G("parseFloat", pf);
            var pi = Def2(N, "parseInt", (th, v, r) => R.ParseInt(R.ToStr(v), r)); G("parseInt", pi);
            N.DefineOwn(PK.Of("MAX_SAFE_INTEGER"), 9007199254740991.0, 7); N.DefineOwn(PK.Of("MIN_SAFE_INTEGER"), -9007199254740991.0, 7);
            N.DefineOwn(PK.Of("EPSILON"), Math.Pow(2, -52), 7); N.DefineOwn(PK.Of("MAX_VALUE"), double.MaxValue, 7); N.DefineOwn(PK.Of("MIN_VALUE"), double.Epsilon, 7);
            N.DefineOwn(PK.Of("POSITIVE_INFINITY"), double.PositiveInfinity, 7); N.DefineOwn(PK.Of("NEGATIVE_INFINITY"), double.NegativeInfinity, 7); N.DefineOwn(PK.Of("NaN"), double.NaN, 7);
            G("isNaN", R.Fn("isNaN", 1, (F1)((th, v) => double.IsNaN(R.ToNum(v)))));
            G("isFinite", R.Fn("isFinite", 1, (F1)((th, v) => { var d = R.ToNum(v); return !double.IsNaN(d) && !double.IsInfinity(d); })));
            var P = NumberProto;
            Def1(P, "toFixed", (th, f) => { double d = R.ToInteger(f); if (d < 0 || d > 100) throw R.RangeErr("toFixed() digits argument must be between 0 and 100"); return R.ToFixed(TN(th), (int)d); });
            Def1(P, "toString", (th, r) => { int rad = r.IsUndef ? 10 : (int)R.ToInteger(r); if (rad < 2 || rad > 36) throw R.RangeErr("toString() radix must be between 2 and 36"); return R.ToRadix(TN(th), rad); });
            Def0(P, "toLocaleString", th => R.NumToStr(TN(th)));
            Def0(P, "valueOf", th => TN(th));
            Def1(P, "toPrecision", (th, p) => { double x = TN(th); if (p.IsUndef) return R.NumToStr(x); int pr = (int)R.ToInteger(p); if (double.IsNaN(x) || double.IsInfinity(x)) return R.NumToStr(x); if (x == 0) return pr > 1 ? "0." + new string('0', pr - 1) : "0"; int e = (int)Math.Floor(Math.Log10(Math.Abs(x))); if (e < -6 || e >= pr) { var s = Math.Abs(x).ToString("E" + (pr - 1), CultureInfo.InvariantCulture); var parts = s.Split('E'); int ex = int.Parse(parts[1], CultureInfo.InvariantCulture); return (x < 0 ? "-" : "") + parts[0] + "e" + (ex >= 0 ? "+" : "-") + Math.Abs(ex); } return R.ToFixed(x, Math.Max(0, pr - 1 - e)); });
            Def1(P, "toExponential", (th, p) => { double x = TN(th); int pr = p.IsUndef ? 6 : (int)R.ToInteger(p); var s = Math.Abs(x).ToString("E" + pr, CultureInfo.InvariantCulture); var parts = s.Split('E'); int ex = int.Parse(parts[1], CultureInfo.InvariantCulture); return (x < 0 ? "-" : "") + parts[0] + "e" + (ex >= 0 ? "+" : "-") + Math.Abs(ex); });
        }
        // ---------------- Math ----------------
        static ulong rs0 = 0x9E3779B97F4A7C15UL, rs1 = 0xBF58476D1CE4E5B9UL;
        public static void SeedRandom(ulong seed) { rs0 = seed * 0x9E3779B97F4A7C15UL + 1; rs1 = (seed ^ 0xD1B54A32D192ED03UL) * 0xBF58476D1CE4E5B9UL + 3; for (int i = 0; i < 20; i++) NextRandom(); }
        public static double NextRandom()
        {
            ulong s1 = rs0, s0 = rs1; rs0 = s0; s1 ^= s1 << 23; s1 ^= s1 >> 17; s1 ^= s0; s1 ^= s0 >> 26; rs1 = s1;
            return ((rs0 + rs1) >> 11) * (1.0 / 9007199254740992.0);
        }
        public static double JsRound(double x) { if (double.IsNaN(x) || double.IsInfinity(x)) return x; double r = Math.Floor(x); if (x - r >= 0.5) r += 1; if (r == 0 && (x < 0 || (x == 0 && double.IsNegative(x)))) return -0.0; return r; }
        static void InitMath()
        {
            SeedRandom((ulong)DateTime.UtcNow.Ticks);
            var M = new JsObject(ObjectProto); G("Math", M);
            M.DefineOwn(PK.Of("PI"), Math.PI, 7); M.DefineOwn(PK.Of("E"), Math.E, 7); M.DefineOwn(PK.Of("LN2"), Math.Log(2), 7); M.DefineOwn(PK.Of("LN10"), Math.Log(10), 7);
            M.DefineOwn(PK.Of("LOG2E"), 1 / Math.Log(2), 7); M.DefineOwn(PK.Of("LOG10E"), 1 / Math.Log(10), 7); M.DefineOwn(PK.Of("SQRT2"), Math.Sqrt(2), 7); M.DefineOwn(PK.Of("SQRT1_2"), Math.Sqrt(0.5), 7);
            Def1(M, "abs", (th, x) => Math.Abs(R.ToNum(x))); Def1(M, "floor", (th, x) => Math.Floor(R.ToNum(x))); Def1(M, "ceil", (th, x) => Math.Ceiling(R.ToNum(x)));
            Def1(M, "round", (th, x) => JsRound(R.ToNum(x))); Def1(M, "trunc", (th, x) => Math.Truncate(R.ToNum(x)));
            Def1(M, "sign", (th, x) => { double d = R.ToNum(x); return double.IsNaN(d) ? d : d > 0 ? 1 : d < 0 ? -1 : d; });
            Def1(M, "sqrt", (th, x) => Math.Sqrt(R.ToNum(x))); Def1(M, "cbrt", (th, x) => { double d = R.ToNum(x); return d < 0 ? -Math.Pow(-d, 1.0 / 3) : Math.Pow(d, 1.0 / 3); });
            Def2(M, "pow", (th, a, b) => R.Pow(a, b));
            Def1(M, "exp", (th, x) => Math.Exp(R.ToNum(x))); Def1(M, "expm1", (th, x) => { double d = R.ToNum(x); return Math.Abs(d) < 1e-5 ? d + d * d / 2 + d * d * d / 6 : Math.Exp(d) - 1; });
            Def1(M, "log", (th, x) => Math.Log(R.ToNum(x))); Def1(M, "log2", (th, x) => Math.Log(R.ToNum(x), 2)); Def1(M, "log10", (th, x) => Math.Log10(R.ToNum(x)));
            Def1(M, "log1p", (th, x) => { double d = R.ToNum(x); return Math.Abs(d) < 1e-5 ? d - d * d / 2 + d * d * d / 3 : Math.Log(1 + d); });
            Def1(M, "sin", (th, x) => Math.Sin(R.ToNum(x))); Def1(M, "cos", (th, x) => Math.Cos(R.ToNum(x))); Def1(M, "tan", (th, x) => Math.Tan(R.ToNum(x)));
            Def1(M, "asin", (th, x) => Math.Asin(R.ToNum(x))); Def1(M, "acos", (th, x) => Math.Acos(R.ToNum(x))); Def1(M, "atan", (th, x) => Math.Atan(R.ToNum(x)));
            Def2(M, "atan2", (th, y, x) => Math.Atan2(R.ToNum(y), R.ToNum(x)));
            Def1(M, "sinh", (th, x) => Math.Sinh(R.ToNum(x))); Def1(M, "cosh", (th, x) => Math.Cosh(R.ToNum(x))); Def1(M, "tanh", (th, x) => Math.Tanh(R.ToNum(x)));
            Def1(M, "asinh", (th, x) => { double d = R.ToNum(x); return Math.Log(d + Math.Sqrt(d * d + 1)); }); Def1(M, "acosh", (th, x) => { double d = R.ToNum(x); return Math.Log(d + Math.Sqrt(d * d - 1)); }); Def1(M, "atanh", (th, x) => { double d = R.ToNum(x); return 0.5 * Math.Log((1 + d) / (1 - d)); });
            Def1(M, "fround", (th, x) => (double)(float)R.ToNum(x));
            Def2(M, "imul", (th, a, b) => R.ToInt32(a) * R.ToInt32(b));
            Def1(M, "clz32", (th, x) => { uint u = R.ToUint32(x); if (u == 0) return 32; int n = 0; while ((u & 0x80000000u) == 0) { u <<= 1; n++; } return n; });
            Def0(M, "random", th => NextRandom());
            DefN(M, "hypot", 2, (th, a) => { double s = 0; foreach (var x in a) { double d = R.ToNum(x); if (double.IsInfinity(d)) return double.PositiveInfinity; s += d * d; } return Math.Sqrt(s); });
            Def2(M, "max", (th, a, b) => MaxD(R.ToNum(a), R.ToNum(b))).fa = (th, a) => { double m = double.NegativeInfinity; foreach (var x in a) m = MaxD(m, R.ToNum(x)); return m; };
            Def2(M, "min", (th, a, b) => MinD(R.ToNum(a), R.ToNum(b))).fa = (th, a) => { double m = double.PositiveInfinity; foreach (var x in a) m = MinD(m, R.ToNum(x)); return m; };
        }
        static double MaxD(double a, double b) { if (double.IsNaN(a) || double.IsNaN(b)) return double.NaN; if (a == b && a == 0) return double.IsNegative(a) ? b : a; return a > b ? a : b; }
        static double MinD(double a, double b) { if (double.IsNaN(a) || double.IsNaN(b)) return double.NaN; if (a == b && a == 0) return double.IsNegative(a) ? a : b; return a < b ? a : b; }
    }
}
