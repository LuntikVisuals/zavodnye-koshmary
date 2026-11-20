// Windup Wonderland (native): the program has no JS engine, so `eval` only covers what the game itself and the test tools need:
//  - record scripts music/r_*.js  ((window.WWREC=window.WWREC||{})['id']='<base64>')  -> stored natively, same effect;
//  - test automation (-test, -evalport): screen setups precompiled in the testkit, plus a small expression evaluator
//    (identifiers, member access, calls, literals, object/array literals, typeof/!/-, comparisons, &&, ||, +-*/, assignment).
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using WWJS;

namespace WW
{
    public static class NativeEval
    {
        static readonly Regex Rec = new Regex(@"^\s*(?:/\*[\s\S]*?\*/\s*)?\(window\.WWREC=window\.WWREC\|\|\{\}\)\['([^']+)'\]='([^']*)'", RegexOptions.Compiled);
        static readonly Regex Iife = new Regex(@"^\s*\(\(\)=>\{([\s\S]*)\}\)\(\)\s*;?\s*$");

        public static V Eval(string src)
        {
            var m = Rec.Match(src);
            if (m.Success)
            {
                var o = Realm.Global.Get(PK.Of("WWREC"));
                if (!(o.o is JsObject)) { o = JsObject.New(); Realm.Global.Set(PK.Of("WWREC"), o); }
                R.Set(o, PK.Of(m.Groups[1].Value), m.Groups[2].Value);
                // the rest of the record script: ";window.wwRecLoaded&&window.wwRecLoaded('id');" (+ the loader's //# sourceURL comment)
                var rest = Regex.Replace(src.Substring(m.Index + m.Length), @"//[^\n]*", "");
                return rest.Trim().Trim(';').Length == 0 ? default : new P(rest).Program();
            }
            if (src.Contains("window.__T={")) return default;          // the autoplay harness is precompiled (testkit)
            m = Iife.Match(src);
            if (m.Success)
            {
                var scr = Realm.Global.Get(PK.Of("__SCR"));
                if (scr.o is JsObject)
                {
                    var f = R.CallM(scr, PK.Of("get"), m.Groups[1].Value);
                    if (f.o is JsFunction) return R.Call(f, V.Undef);
                }
            }
            return new P(src).Program();
        }

        public static string Describe(Exception e) => e is JsThrow ? e.Message : e.ToString();

        // ---- tiny expression evaluator (test tooling only)
        sealed class P
        {
            readonly string s; int i; int dead; // dead>0: parsing a branch that is not taken (&&, ||, ??, ?:) -> no lookups, calls or writes
            public P(string s) { this.s = s; }
            JsThrow Err(string m) => R.SyntaxErr("native eval: " + m + " at " + i + " in: " + (s.Length > 120 ? s.Substring(0, 120) : s));
            void Ws() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
            bool Eat(string t) { Ws(); if (string.CompareOrdinal(s, i, t, 0, t.Length) == 0) { if (char.IsLetter(t[0]) && i + t.Length < s.Length && IsId(s[i + t.Length])) return false; i += t.Length; return true; } return false; }
            void Need(string t) { if (!Eat(t)) throw Err("expected " + t); }
            static bool IsId(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '$';
            public V Program()
            {
                V last = default;
                while (true) { Ws(); if (i >= s.Length) break; if (Eat(";")) continue; last = Assign(); }
                return last;
            }
            // lvalue support: evaluate the base and remember the key
            V Assign()
            {
                int save = i;
                var (baseV, key, isRef) = Ref();
                if (isRef && Peek("=") && !Peek("==") && !Peek("=>")) { Need("="); var v = Assign(); if (dead > 0) return v; if (baseV.IsUndef && key is PK g) Realm.Global.Set(g, v); else R.SetI(baseV, key is PK pk ? (V)pk.s : (V)key, v); return v; }
                i = save; return Cond();
            }
            bool Peek(string t) { Ws(); return string.CompareOrdinal(s, i, t, 0, t.Length) == 0; }
            (V, object, bool) Ref()
            {
                Ws(); int save = i;
                if (i < s.Length && (char.IsLetter(s[i]) || s[i] == '_' || s[i] == '$'))
                {
                    var id = Ident(); if (id == "typeof" || id == "true" || id == "false" || id == "null" || id == "undefined" || id == "new") { i = save; return (default, null, false); }
                    V cur = default; object key = PK.Of(id); V curBase = default;
                    while (true)
                    {
                        if (Peek(".") ) { Need("."); var nm = Ident(); cur = Resolve(curBase, key); curBase = cur; key = PK.Of(nm); }
                        else if (Peek("[")) { Need("["); var k = Assign(); Need("]"); cur = Resolve(curBase, key); curBase = cur; key = R.ToKey(k); }
                        else if (Peek("(")) { i = save; return (default, null, false); }
                        else break;
                    }
                    return (curBase, key, true);
                }
                return (default, null, false);
            }
            V Resolve(V b, object key) { if (dead > 0) return default; var k = (PK)key; if (b.IsUndef) return GlobalGet(k); return R.Get(b, k); }
            V GlobalGet(PK k) { if (dead > 0) return default; if (!Realm.Global.HasOwn(k) && !Realm.ObjectProto.HasProperty(k)) throw R.RefErr(k.s + " is not defined"); return Realm.Global.Get(k); }
            V Cond() { var a = Or(); if (Eat("?")) { bool t = R.T(a); var b = Br(!t, Assign); Need(":"); var c = Br(t, Assign); return t ? b : c; } return a; }
            V Br(bool skip, Func<V> f) { if (skip) dead++; try { return f(); } finally { if (skip) dead--; } }
            V Or() { var a = And(); while (true) { if (Eat("||")) { bool t = R.T(a); var b = Br(t, And); a = t ? a : b; } else if (Eat("??")) { bool n = a.IsNullish; var b = Br(!n, And); a = n ? b : a; } else return a; } }
            V And() { var a = Eq(); while (Eat("&&")) { bool t = R.T(a); var b = Br(!t, Eq); a = t ? b : a; } return a; }
            V Eq()
            {
                var a = Rel();
                while (true)
                {
                    if (Eat("===")) a = R.SEq(a, Rel()); else if (Eat("!==")) a = !R.SEq(a, Rel());
                    else if (Eat("==")) a = R.LEq(a, Rel()); else if (Eat("!=")) a = !R.LEq(a, Rel()); else return a;
                }
            }
            V Rel()
            {
                var a = AddE();
                while (true)
                {
                    if (Eat("<=")) a = R.Le(a, AddE()); else if (Eat(">=")) a = R.Ge(a, AddE());
                    else if (Eat("<")) a = R.Lt(a, AddE()); else if (Eat(">")) a = R.Gt(a, AddE()); else return a;
                }
            }
            V AddE() { var a = MulE(); while (true) { if (Eat("+")) a = R.Add(a, MulE()); else if (Eat("-")) a = R.Sub(a, MulE()); else return a; } }
            V MulE() { var a = Unary(); while (true) { if (Eat("*")) a = R.Mul(a, Unary()); else if (Eat("/")) a = R.Div(a, Unary()); else if (Eat("%")) a = R.Mod(a, Unary()); else return a; } }
            V Unary()
            {
                if (Eat("typeof")) { Ws(); int save = i; if (i < s.Length && IsId(s[i])) { var id = Ident(); if (!Peek(".") && !Peek("[") && !Peek("(")) { var k = PK.Of(id); return Realm.Global.HasOwn(k) || Realm.ObjectProto.HasProperty(k) ? (V)R.TypeOf(Realm.Global.Get(k)) : "undefined"; } i = save; } return R.TypeOf(Unary()); }
                if (Eat("!")) return !R.T(Unary());
                if (Eat("-")) return R.Neg(Unary());
                if (Eat("+")) return R.ToNum(Unary());
                if (Eat("void")) { Unary(); return default; }
                return Postfix();
            }
            V Postfix()
            {
                V th = default; V v = Primary(out bool isNew);
                while (true)
                {
                    if (Peek("?.")) { Need("?."); if (v.IsNullish) { SkipChain(); return default; } if (Peek("(")) { v = CallArgs(th, v); continue; } th = v; v = dead > 0 ? default : R.Get(v, PK.Of(Ident())); }
                    else if (Peek(".")) { Need("."); th = v; var nm = Ident(); v = dead > 0 ? default : R.Get(v, PK.Of(nm)); }
                    else if (Peek("[")) { Need("["); var k = Assign(); Need("]"); th = v; v = dead > 0 ? default : R.GetI(v, k); }
                    else if (Peek("(")) { v = CallArgs(th, v); th = default; }
                    else return v;
                }
            }
            void SkipChain() { while (i < s.Length && (IsId(s[i]) || s[i] == '.' || s[i] == '?')) i++; if (Peek("(")) { int d = 0; do { if (s[i] == '(') d++; else if (s[i] == ')') d--; i++; } while (d > 0 && i < s.Length); } }
            V CallArgs(V th, V f)
            {
                Need("("); var a = new List<V>();
                if (!Eat(")")) { do a.Add(Assign()); while (Eat(",")); Need(")"); }
                if (dead > 0) return default;
                return R.CallA(f, th, a.ToArray());
            }
            V Primary(out bool isNew)
            {
                isNew = false; Ws(); if (i >= s.Length) throw Err("unexpected end");
                char c = s[i];
                if (c == '(') { i++; var v = Assign(); while (Eat(",")) v = Assign(); Need(")"); return v; }
                if (c == '"' || c == '\'') return Str(c);
                if (char.IsDigit(c) || (c == '.' && i + 1 < s.Length && char.IsDigit(s[i + 1]))) { int st = i; while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '.' || ((s[i] == '+' || s[i] == '-') && (s[i - 1] == 'e' || s[i - 1] == 'E')))) i++; return R.ToNum(s.Substring(st, i - st)); }
                if (c == '[') { i++; var arr = new JsArray(); if (!Eat("]")) { do { if (Peek("]")) break; { var el = Assign(); if (dead == 0) R.CallM(arr, PK.Of("push"), el); } } while (Eat(",")); Need("]"); } return arr; }
                if (c == '{')
                {
                    i++; var o = JsObject.New();
                    if (!Eat("}"))
                    {
                        do
                        {
                            Ws(); if (Peek("}")) break;
                            string k = s[i] == '"' || s[i] == '\'' ? R.ToStr(Str(s[i])) : char.IsDigit(s[i]) ? R.ToStr(Primary(out _)) : Ident();
                            if (Eat(":")) R.Set(o, PK.Of(k), Assign()); else R.Set(o, PK.Of(k), GlobalGet(PK.Of(k)));
                        } while (Eat(","));
                        Need("}");
                    }
                    return o;
                }
                if (IsId(c))
                {
                    var id = Ident();
                    switch (id)
                    {
                        case "true": return true; case "false": return false; case "null": return V.Null; case "undefined": return default;
                        case "new": { var ctor = Primary(out _); while (Peek(".")) { Need("."); var nm = Ident(); ctor = dead > 0 ? default : R.Get(ctor, PK.Of(nm)); } var a = new List<V>(); if (Eat("(")) { if (!Eat(")")) { do a.Add(Assign()); while (Eat(",")); Need(")"); } } return dead > 0 ? default : R.New(ctor, a.ToArray()); }
                    }
                    return GlobalGet(PK.Of(id));
                }
                throw Err("unexpected '" + c + "'");
            }
            string Ident() { Ws(); int st = i; while (i < s.Length && IsId(s[i])) i++; if (st == i) throw Err("identifier expected"); return s.Substring(st, i - st); }
            V Str(char q)
            {
                i++; var sb = new StringBuilder();
                while (i < s.Length && s[i] != q)
                {
                    char c = s[i++];
                    if (c != '\\') { sb.Append(c); continue; }
                    char e = s[i++];
                    switch (e)
                    {
                        case 'n': sb.Append('\n'); break; case 't': sb.Append('\t'); break; case 'r': sb.Append('\r'); break; case 'b': sb.Append('\b'); break; case 'f': sb.Append('\f'); break; case '0': sb.Append('\0'); break;
                        case 'u': sb.Append((char)Convert.ToInt32(s.Substring(i, 4), 16)); i += 4; break;
                        case 'x': sb.Append((char)Convert.ToInt32(s.Substring(i, 2), 16)); i += 2; break;
                        default: sb.Append(e); break;
                    }
                }
                i++; return sb.ToString();
            }
        }
    }
}
