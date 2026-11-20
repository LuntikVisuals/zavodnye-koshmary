using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace WWJS
{
    public static partial class Realm
    {
        static void InitJSON()
        {
            var J = new JsObject(ObjectProto); G("JSON", J);
            Def2(J, "parse", (th, t, rev) => { var p = new JParser(R.ToStr(t)); var v = p.Parse(); if (rev.o is JsFunction rf) { var root = JsObject.New(); root.Set(PK.Of(""), v); return Revive(root, PK.Of(""), rf); } return v; });
            Def3(J, "stringify", (th, v, rep, sp) => Stringify(v, rep, sp));
        }
        static V Revive(JsObject holder, PK k, JsFunction rf)
        {
            var val = holder.Get(k);
            if (val.o is JsObject o) foreach (var ck in o.OwnKeys(false)) { var nv = Revive(o, ck, rf); if (nv.IsUndef) o.Delete(ck); else o.Set(ck, nv); }
            return rf.Call(holder, k.s, val);
        }
        public static V Stringify(V v, V rep, V sp)
        {
            var st = new JStr();
            if (rep.o is JsFunction rf) st.repFn = rf;
            else if (rep.o is JsArray ra) { st.allow = new List<PK>(); foreach (var x in ra.items) if (x.IsStr || x.IsNum) { var k = R.ToKey(x); if (!st.allow.Contains(k)) st.allow.Add(k); } }
            if (sp.o is JsPrimWrap w) sp = w.prim;
            if (sp.IsNum) st.gap = new string(' ', (int)Math.Max(0, Math.Min(10, R.ToInteger(sp)))); else if (sp.IsStr) st.gap = sp.S.Length > 10 ? sp.S.Substring(0, 10) : sp.S;
            var wrapper = JsObject.New(); wrapper.Set(PK.Of(""), v);
            var sb = new StringBuilder();
            bool ok = st.Ser(sb, wrapper, PK.Of(""), v, "");
            return ok ? (V)sb.ToString() : default;
        }
        public static string JsonQuote(string s) { var sb = new StringBuilder(s.Length + 2); JQuote(sb, s); return sb.ToString(); }
        public static void JQuote(StringBuilder sb, string s)
        {
            sb.Append('"');
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break; case '\\': sb.Append("\\\\"); break; case '\b': sb.Append("\\b"); break; case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break; case '\r': sb.Append("\\r"); break; case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else if (char.IsHighSurrogate(c)) { if (i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) { sb.Append(c).Append(s[i + 1]); i++; } else sb.Append("\\u").Append(((int)c).ToString("x4")); }
                        else if (char.IsLowSurrogate(c)) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }
        sealed class JStr
        {
            public JsFunction repFn; public List<PK> allow; public string gap = ""; readonly List<JsObject> stack = new List<JsObject>();
            public bool Ser(StringBuilder sb, JsObject holder, PK key, V v, string indent)
            {
                if (v.o is JsObject o0) { var tj = o0.Get(K.toJSON, v); if (tj.o is JsFunction tf) v = tf.Call(v, key.s); }
                if (repFn != null) v = repFn.Call(holder, key.s, v);
                if (v.o is JsPrimWrap w) v = w.prim;
                if (v.IsNull) { sb.Append("null"); return true; }
                if (v.o == V.TRUE) { sb.Append("true"); return true; }
                if (v.o == V.FALSE) { sb.Append("false"); return true; }
                if (v.o is string s) { JQuote(sb, s); return true; }
                if (v.IsNum) { sb.Append(double.IsNaN(v.n) || double.IsInfinity(v.n) ? "null" : R.NumToStr(v.n)); return true; }
                if (v.o is JsObject o && !(o is JsFunction))
                {
                    if (stack.Contains(o)) throw R.TypeErr("Converting circular structure to JSON");
                    stack.Add(o); string stepback = indent; string ind = indent + gap;
                    if (o is JsArray a)
                    {
                        int n = a.items.Count; if (n == 0) sb.Append("[]");
                        else
                        {
                            sb.Append('[');
                            for (int i = 0; i < n; i++)
                            {
                                if (i > 0) sb.Append(',');
                                if (gap.Length > 0) sb.Append('\n').Append(ind);
                                if (!Ser(sb, a, PK.OfIdx(i), a.At(i), ind)) sb.Append("null");
                            }
                            if (gap.Length > 0) sb.Append('\n').Append(stepback);
                            sb.Append(']');
                        }
                    }
                    else
                    {
                        var keys = allow ?? o.OwnKeys(false); bool any = false; sb.Append('{');
                        foreach (var k in keys)
                        {
                            int mark = sb.Length;
                            if (any) sb.Append(',');
                            if (gap.Length > 0) sb.Append('\n').Append(ind);
                            JQuote(sb, k.s); sb.Append(':'); if (gap.Length > 0) sb.Append(' ');
                            if (!Ser(sb, o, k, o.Get(k, v), ind)) { sb.Length = mark; continue; }
                            any = true;
                        }
                        if (any && gap.Length > 0) sb.Append('\n').Append(stepback);
                        sb.Append('}');
                    }
                    stack.RemoveAt(stack.Count - 1);
                    return true;
                }
                return false; // undefined, function, symbol
            }
        }
        sealed class JParser
        {
            readonly string s; int i;
            public JParser(string s) { this.s = s; }
            JsThrow Err() => i >= s.Length ? R.SyntaxErr("Unexpected end of JSON input") : R.SyntaxErr("Unexpected token " + s[i] + " in JSON at position " + i);
            void Ws() { while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\n' || s[i] == '\r')) i++; }
            public V Parse() { Ws(); var v = Val(); Ws(); if (i < s.Length) throw Err(); return v; }
            V Val()
            {
                if (i >= s.Length) throw Err();
                char c = s[i];
                if (c == '{')
                {
                    i++; var o = JsObject.New(); Ws();
                    if (i < s.Length && s[i] == '}') { i++; return o; }
                    while (true)
                    {
                        Ws(); if (i >= s.Length || s[i] != '"') throw Err();
                        var k = Str(); Ws(); if (i >= s.Length || s[i] != ':') throw Err(); i++; Ws();
                        var v = Val(); o.DefineOwn(PK.Of(k), v, 0); Ws();
                        if (i < s.Length && s[i] == ',') { i++; continue; }
                        if (i < s.Length && s[i] == '}') { i++; return o; }
                        throw Err();
                    }
                }
                if (c == '[')
                {
                    i++; var a = new JsArray(); Ws();
                    if (i < s.Length && s[i] == ']') { i++; return a; }
                    while (true)
                    {
                        Ws(); a.items.Add(Val()); Ws();
                        if (i < s.Length && s[i] == ',') { i++; continue; }
                        if (i < s.Length && s[i] == ']') { i++; return a; }
                        throw Err();
                    }
                }
                if (c == '"') return Str();
                if (c == 't' && string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
                if (c == 'f' && string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
                if (c == 'n' && string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return V.Null; }
                if (c == '-' || (c >= '0' && c <= '9'))
                {
                    int st = i; if (s[i] == '-') i++;
                    if (i >= s.Length) throw Err();
                    if (s[i] == '0') i++; else if (s[i] >= '1' && s[i] <= '9') { while (i < s.Length && char.IsDigit(s[i]) && s[i] < 128) i++; } else throw Err();
                    if (i < s.Length && s[i] == '.') { i++; int d0 = i; while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++; if (i == d0) throw Err(); }
                    if (i < s.Length && (s[i] == 'e' || s[i] == 'E')) { i++; if (i < s.Length && (s[i] == '+' || s[i] == '-')) i++; int d0 = i; while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++; if (i == d0) throw Err(); }
                    return double.Parse(s.Substring(st, i - st), NumberStyles.Float, CultureInfo.InvariantCulture);
                }
                throw Err();
            }
            string Str()
            {
                i++; var sb = new StringBuilder();
                while (true)
                {
                    if (i >= s.Length) throw R.SyntaxErr("Unterminated string in JSON at position " + i);
                    char c = s[i++];
                    if (c == '"') return sb.ToString();
                    if (c < 0x20) { i--; throw Err(); }
                    if (c != '\\') { sb.Append(c); continue; }
                    if (i >= s.Length) throw Err();
                    char e = s[i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break; case '\\': sb.Append('\\'); break; case '/': sb.Append('/'); break; case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break; case 'n': sb.Append('\n'); break; case 'r': sb.Append('\r'); break; case 't': sb.Append('\t'); break;
                        case 'u': if (i + 4 > s.Length) throw Err(); sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; break;
                        default: i--; throw Err();
                    }
                }
            }
        }
    }
}
