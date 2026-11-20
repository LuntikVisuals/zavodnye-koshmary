using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
namespace WWJS
{
    public static partial class R
    {
        public static readonly V[] NoArgs = new V[0];
        static readonly CultureInfo IC = CultureInfo.InvariantCulture;
        // ---------------- conversions ----------------
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool T(V v)
        {
            var o = v.o;
            if (o == V.NUM) return v.n != 0 && !double.IsNaN(v.n);
            if (o == V.TRUE) return true;
            if (o == null || o == V.FALSE || o == V.NUL) return false;
            if (o is string s) return s.Length != 0;
            return true;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static double ToNum(V v) => v.o == V.NUM ? v.n : ToNumSlow(v);
        static double ToNumSlow(V v)
        {
            var o = v.o;
            if (o == null) return double.NaN;
            if (o == V.NUL || o == V.FALSE) return 0;
            if (o == V.TRUE) return 1;
            if (o is string s) return StrToNum(s);
            if (o is JsObject) return ToNum(ToPrimitive(v, false));
            if (o is JsSymbol) throw TypeErr("Cannot convert a Symbol value to a number");
            return double.NaN;
        }
        public static bool IsWs(char c) => c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\v' || c == '\f' || c == '\u00a0' || c == '\ufeff' || c == '\u2028' || c == '\u2029' || (c >= '\u2000' && c <= '\u200a') || c == '\u1680' || c == '\u202f' || c == '\u205f' || c == '\u3000';
        public static string JsTrim(string s) { int a = 0, b = s.Length; while (a < b && IsWs(s[a])) a++; while (b > a && IsWs(s[b - 1])) b--; return s.Substring(a, b - a); }
        public static double StrToNum(string s)
        {
            s = JsTrim(s);
            if (s.Length == 0) return 0;
            if (s.Length > 2 && s[0] == '0' && (s[1] | 32) == 'x') return ParseRadixInt(s.Substring(2), 16, true);
            if (s.Length > 2 && s[0] == '0' && (s[1] | 32) == 'o') return ParseRadixInt(s.Substring(2), 8, true);
            if (s.Length > 2 && s[0] == '0' && (s[1] | 32) == 'b') return ParseRadixInt(s.Substring(2), 2, true);
            string t = s; int sign = 1;
            if (t[0] == '+' || t[0] == '-') { if (t[0] == '-') sign = -1; t = t.Substring(1); }
            if (t == "Infinity") return sign * double.PositiveInfinity;
            int len = DecPrefix(t, 0);
            if (len != t.Length || len == 0) return double.NaN;
            return sign * ParseDec(t);
        }
        static double ParseDec(string t) { return double.Parse(t, NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, IC); }
        static double ParseRadixInt(string s, int radix, bool strict)
        {
            if (s.Length == 0) return double.NaN; double r = 0; int n = 0;
            foreach (char ch in s) { int d = DigitVal(ch); if (d < 0 || d >= radix) { if (strict) return double.NaN; break; } r = r * radix + d; n++; }
            return n == 0 ? double.NaN : r;
        }
        static int DigitVal(char c) { if (c >= '0' && c <= '9') return c - '0'; c = (char)(c | 32); if (c >= 'a' && c <= 'z') return c - 'a' + 10; return -1; }
        // length of a StrDecimalLiteral prefix (no sign)
        static int DecPrefix(string t, int i0)
        {
            int i = i0, n = t.Length, digits = 0;
            while (i < n && t[i] >= '0' && t[i] <= '9') { i++; digits++; }
            if (i < n && t[i] == '.') { int j = i + 1; int fd = 0; while (j < n && t[j] >= '0' && t[j] <= '9') { j++; fd++; } if (digits + fd > 0) { i = j; digits += fd; } }
            if (digits == 0) return 0;
            if (i < n && (t[i] | 32) == 'e') { int j = i + 1; if (j < n && (t[j] == '+' || t[j] == '-')) j++; int ed = 0; while (j < n && t[j] >= '0' && t[j] <= '9') { j++; ed++; } if (ed > 0) i = j; }
            return i - i0;
        }
        public static double ParseFloat(string s)
        {
            s = JsTrim(s); if (s.Length == 0) return double.NaN;
            int sign = 1, i = 0; if (s[0] == '+' || s[0] == '-') { if (s[0] == '-') sign = -1; i = 1; }
            if (string.CompareOrdinal(s, i, "Infinity", 0, 8) == 0) return sign * double.PositiveInfinity;
            int len = DecPrefix(s, i); if (len == 0) return double.NaN;
            var t = s.Substring(i, len); if (t.StartsWith(".")) t = "0" + t; if (t.EndsWith(".")) t = t.Substring(0, t.Length - 1);
            int e = t.IndexOfAny(new[] { 'e', 'E' }); if (e > 0 && t[e - 1] == '.') t = t.Remove(e - 1, 1);
            return sign * ParseDec(t);
        }
        public static double ParseInt(string s, V radixV)
        {
            s = JsTrim(s); int sign = 1, i = 0;
            if (s.Length > 0 && (s[0] == '+' || s[0] == '-')) { if (s[0] == '-') sign = -1; i = 1; }
            int radix = radixV.IsUndef ? 0 : ToInt32(radixV); bool strip = true;
            if (radix != 0) { if (radix < 2 || radix > 36) return double.NaN; if (radix != 16) strip = false; } else radix = 10;
            if (strip && s.Length >= i + 2 && s[i] == '0' && (s[i + 1] | 32) == 'x') { i += 2; radix = 16; }
            double r = 0; int n = 0;
            for (; i < s.Length; i++) { int d = DigitVal(s[i]); if (d < 0 || d >= radix) break; r = r * radix + d; n++; }
            if (n == 0) return double.NaN;
            return sign * r;
        }
        public static string ToStr(V v)
        {
            var o = v.o;
            if (o is string s) return s;
            if (o == V.NUM) return NumToStr(v.n);
            if (o == null) return "undefined";
            if (o == V.NUL) return "null";
            if (o == V.TRUE) return "true";
            if (o == V.FALSE) return "false";
            if (o is JsObject) return ToStr(ToPrimitive(v, true));
            if (o is JsSymbol) throw TypeErr("Cannot convert a Symbol value to a string");
            return o.ToString();
        }
        public static V ToPrimitive(V v, bool hintString)
        {
            var obj = v.o as JsObject; if (obj == null) return v;
            if (obj is JsDate && !hintString) hintString = true;
            PK a = hintString ? K.toString : K.valueOf, b = hintString ? K.valueOf : K.toString;
            var f = obj.Get(a, v); if (f.o is JsFunction fa) { var r = fa.Call(v); if (!(r.o is JsObject)) return r; }
            f = obj.Get(b, v); if (f.o is JsFunction fb) { var r = fb.Call(v); if (!(r.o is JsObject)) return r; }
            throw TypeErr("Cannot convert object to primitive value");
        }
        public static V ToPrimDefault(V v) { var obj = v.o as JsObject; if (obj == null) return v; return ToPrimitive(v, obj is JsDate); }
        public static int ToInt32(V v) { if (v.o == V.NUM) return D2I(v.n); return D2I(ToNum(v)); }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int D2I(double d)
        {
            if (d >= -2147483648.0 && d <= 2147483647.0) return (int)d; // truncation, NaN fails both comparisons
            if (double.IsNaN(d) || double.IsInfinity(d)) return 0;
            d = Math.Truncate(d); d = d % 4294967296.0; if (d < 0) d += 4294967296.0;
            return (int)(uint)d;
        }
        public static uint ToUint32(V v) => (uint)ToInt32(v);
        public static double ToInteger(V v) { double d = ToNum(v); if (double.IsNaN(d)) return 0; if (double.IsInfinity(d)) return d; return Math.Truncate(d); }
        public static PK ToKey(V v)
        {
            if (v.o == V.NUM) { double d = v.n; int i = (int)d; if (i == d && i >= 0 && !(d == 0 && double.IsNegative(d))) return PK.OfIdx(i); return PK.Of(NumToStr(d)); }
            if (v.o is string s) return PK.Of(s);
            if (v.o is JsSymbol sy) return sy.key;
            return PK.Of(ToStr(ToPrimitive(v, true)));
        }
        public static JsObject ToObject(V v)
        {
            if (v.o is JsObject o) return o;
            if (v.IsNullish) throw TypeErr("Cannot convert undefined or null to object");
            return new JsPrimWrap(v);
        }
        // ---------------- number formatting ----------------
        public static string NumToStr(double d)
        {
            if (d == 0) return "0";
            if (double.IsNaN(d)) return "NaN";
            if (double.IsInfinity(d)) return d > 0 ? "Infinity" : "-Infinity";
            if (d == Math.Floor(d) && Math.Abs(d) < 1e15) return ((long)d).ToString(IC);
            bool neg = d < 0; if (neg) d = -d;
            ShortestDigits(d, out string digits, out int n);
            int k = digits.Length; var sb = new StringBuilder(24); if (neg) sb.Append('-');
            if (k <= n && n <= 21) { sb.Append(digits); sb.Append('0', n - k); }
            else if (0 < n && n <= 21) { sb.Append(digits, 0, n); sb.Append('.'); sb.Append(digits, n, k - n); }
            else if (-6 < n && n <= 0) { sb.Append("0."); sb.Append('0', -n); sb.Append(digits); }
            else { sb.Append(digits[0]); if (k > 1) { sb.Append('.'); sb.Append(digits, 1, k - 1); } int e = n - 1; sb.Append('e'); sb.Append(e >= 0 ? '+' : '-'); sb.Append(Math.Abs(e).ToString(IC)); }
            return sb.ToString();
        }
        // value = 0.digits * 10^n
        public static void ShortestDigits(double d, out string digits, out int n)
        {
            string s = null;
            for (int p = 15; p <= 17; p++) { s = d.ToString("E" + (p - 1), IC); if (p == 17 || double.Parse(s, IC) == d) break; }
            int ei = s.IndexOf('E'); string mant = s.Substring(0, ei); int exp = int.Parse(s.Substring(ei + 1), IC);
            mant = mant.Replace(".", ""); mant = mant.TrimEnd('0'); if (mant.Length == 0) mant = "0";
            digits = mant; n = exp + 1;
        }
        public static string ToFixed(double x, int f)
        {
            if (double.IsNaN(x)) return "NaN";
            if (Math.Abs(x) >= 1e21 || double.IsInfinity(x)) return NumToStr(x);
            bool neg = x < 0; if (neg) x = -x;
            long bits = BitConverter.DoubleToInt64Bits(x); int bexp = (int)((bits >> 52) & 0x7FF); long mant = bits & 0xFFFFFFFFFFFFFL;
            if (bexp == 0) bexp++; else mant |= 1L << 52; bexp -= 1075;
            System.Numerics.BigInteger q;
            var p10 = System.Numerics.BigInteger.Pow(10, f);
            if (bexp >= 0) q = new System.Numerics.BigInteger(mant) * System.Numerics.BigInteger.Pow(2, bexp) * p10;
            else
            {
                var num = new System.Numerics.BigInteger(mant) * p10; var den = System.Numerics.BigInteger.Pow(2, -bexp);
                q = System.Numerics.BigInteger.DivRem(num, den, out var rem);
                if (rem * 2 >= den) q += 1;
            }
            string ds = q.ToString(IC);
            if (f > 0) { if (ds.Length <= f) ds = new string('0', f - ds.Length + 1) + ds; ds = ds.Substring(0, ds.Length - f) + "." + ds.Substring(ds.Length - f); }
            if (neg && (q != 0)) ds = "-" + ds; else if (neg) ds = "-" + ds;
            return ds;
        }
        public static string ToRadix(double d, int radix)
        {
            if (radix == 10) return NumToStr(d);
            if (double.IsNaN(d)) return "NaN"; if (double.IsInfinity(d)) return d > 0 ? "Infinity" : "-Infinity";
            const string dig = "0123456789abcdefghijklmnopqrstuvwxyz";
            bool neg = d < 0; if (neg) d = -d;
            double ip = Math.Floor(d), fp = d - ip;
            var sb = new StringBuilder();
            if (ip == 0) sb.Append('0'); else { var t = new StringBuilder(); while (ip >= 1) { double r = ip % radix; t.Insert(0, dig[(int)r]); ip = Math.Floor(ip / radix); } sb.Append(t); }
            if (fp > 0)
            {
                sb.Append('.'); // approximate V8: emit digits until the value is represented (max 52 bits worth)
                double delta = 0.5 * (BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(d) + 1) - d); delta = Math.Max(BitConverter.Int64BitsToDouble(1), delta);
                if (fp >= delta)
                {
                    do { fp *= radix; delta *= radix; int digit = (int)fp; sb.Append(dig[digit]); fp -= digit; if (fp > 0.5 || (fp == 0.5 && (digit & 1) != 0)) { if (fp + delta > 1) { // round up
                                    int i = sb.Length - 1; while (true) { if (sb[i] == '.') break; int dv = dig.IndexOf(sb[i]) + 1; if (dv < radix) { sb[i] = dig[dv]; break; } sb.Length = i; i--; }
                                    break; } } } while (fp >= delta);
                }
            }
            return (neg ? "-" : "") + sb.ToString();
        }
        // ---------------- errors ----------------
        public static JsThrow TypeErr(string m) => new JsThrow(MakeError(Realm.TypeErrorProto, "TypeError", m));
        public static JsThrow RangeErr(string m) => new JsThrow(MakeError(Realm.RangeErrorProto, "RangeError", m));
        public static JsThrow RefErr(string m) => new JsThrow(MakeError(Realm.ReferenceErrorProto, "ReferenceError", m));
        public static JsThrow SyntaxErr(string m) => new JsThrow(MakeError(Realm.SyntaxErrorProto, "SyntaxError", m));
        public static JsObject MakeError(JsObject proto, string name, string msg)
        {
            var e = new JsObject(proto); e.DefineOwn(K.message, msg, JsObject.NONENUM);
            e.DefineOwn(K.stack, name + ": " + msg + "\n    at (native)", JsObject.NONENUM);
            return e;
        }
        // value of a caught exception in a JS catch clause
        public static V Caught(Exception ex)
        {
            if (ex is JsThrow jt) return jt.val;
            if (ex is NullReferenceException) return MakeError(Realm.TypeErrorProto, "TypeError", "internal null: " + ex.StackTrace);
            if (ex is InvalidCastException) return MakeError(Realm.TypeErrorProto, "TypeError", "internal cast: " + ex.Message + " " + ex.StackTrace);
            if (ex is StackOverflowException || ex is InsufficientExecutionStackException) return MakeError(Realm.RangeErrorProto, "RangeError", "Maximum call stack size exceeded");
            return MakeError(Realm.ErrorProto, "Error", ex.GetType().Name + ": " + ex.Message + " " + ex.StackTrace);
        }
        static string Desc(V v) { if (v.o is string s) return "\"" + (s.Length > 30 ? s.Substring(0, 30) : s) + "\""; if (v.o is JsFunction) return "function"; if (v.o is JsObject) return "object"; return ToStr(v); }
    }
}
