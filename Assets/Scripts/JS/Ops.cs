using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace WWJS
{
    public static partial class R
    {
        const MethodImplOptions AI = MethodImplOptions.AggressiveInlining;
        // ---------------- arithmetic ----------------
        [MethodImpl(AI)] public static V Add(V a, V b) { if (a.o == V.NUM && b.o == V.NUM) return new V(V.NUM, a.n + b.n); return AddSlow(a, b); }
        static V AddSlow(V a, V b)
        {
            if (a.o is string sa && b.o is string sb) return string.Concat(sa, sb);
            var pa = ToPrimDefault(a); var pb = ToPrimDefault(b);
            if (pa.o is string || pb.o is string) return string.Concat(ToStr(pa), ToStr(pb));
            return new V(V.NUM, ToNum(pa) + ToNum(pb));
        }
        [MethodImpl(AI)] public static V Sub(V a, V b) => new V(V.NUM, ToNum(a) - ToNum(b));
        [MethodImpl(AI)] public static V Mul(V a, V b) => new V(V.NUM, ToNum(a) * ToNum(b));
        [MethodImpl(AI)] public static V Div(V a, V b) => new V(V.NUM, ToNum(a) / ToNum(b));
        [MethodImpl(AI)] public static V Mod(V a, V b) => new V(V.NUM, ModD(ToNum(a), ToNum(b)));
        public static double ModD(double x, double y) { if (double.IsInfinity(y) && !double.IsInfinity(x)) return x; return x % y; }
        public static V Pow(V a, V b) { double x = ToNum(a), y = ToNum(b); if (double.IsNaN(y)) return double.NaN; if ((x == 1 || x == -1) && double.IsInfinity(y)) return double.NaN; return Math.Pow(x, y); }
        [MethodImpl(AI)] public static V Neg(V a) => new V(V.NUM, -ToNum(a));
        [MethodImpl(AI)] public static V Pos(V a) => a.o == V.NUM ? a : new V(V.NUM, ToNum(a));
        [MethodImpl(AI)] public static V BitAnd(V a, V b) => new V(V.NUM, ToInt32(a) & ToInt32(b));
        [MethodImpl(AI)] public static V BitOr(V a, V b) => new V(V.NUM, ToInt32(a) | ToInt32(b));
        [MethodImpl(AI)] public static V BitXor(V a, V b) => new V(V.NUM, ToInt32(a) ^ ToInt32(b));
        [MethodImpl(AI)] public static V BitNot(V a) => new V(V.NUM, ~ToInt32(a));
        [MethodImpl(AI)] public static V Shl(V a, V b) => new V(V.NUM, ToInt32(a) << (ToInt32(b) & 31));
        [MethodImpl(AI)] public static V Shr(V a, V b) => new V(V.NUM, ToInt32(a) >> (ToInt32(b) & 31));
        [MethodImpl(AI)] public static V UShr(V a, V b) => new V(V.NUM, (double)((uint)ToInt32(a) >> (ToInt32(b) & 31)));
        [MethodImpl(AI)] public static V Inc(V a) => new V(V.NUM, ToNum(a) + 1);
        [MethodImpl(AI)] public static V Dec(V a) => new V(V.NUM, ToNum(a) - 1);
        // ---------------- comparison ----------------
        [MethodImpl(AI)] public static bool Lt(V a, V b) { if (a.o == V.NUM && b.o == V.NUM) return a.n < b.n; return Cmp(a, b, false) == 1; }
        [MethodImpl(AI)] public static bool Gt(V a, V b) { if (a.o == V.NUM && b.o == V.NUM) return a.n > b.n; return Cmp(b, a, true) == 1; }
        [MethodImpl(AI)] public static bool Le(V a, V b) { if (a.o == V.NUM && b.o == V.NUM) return a.n <= b.n; return Cmp(b, a, true) == 0; }
        [MethodImpl(AI)] public static bool Ge(V a, V b) { if (a.o == V.NUM && b.o == V.NUM) return a.n >= b.n; return Cmp(a, b, false) == 0; }
        // abstract relational comparison x<y: 1 true, 0 false, -1 undefined(NaN)
        static int Cmp(V x, V y, bool leftFirst)
        {
            V px, py;
            if (leftFirst) { py = ToPrimitive(y, false); px = ToPrimitive(x, false); } else { px = ToPrimitive(x, false); py = ToPrimitive(y, false); }
            if (px.o is string sx && py.o is string sy) return string.CompareOrdinal(sx, sy) < 0 ? 1 : 0;
            double a = ToNum(px), b = ToNum(py);
            if (double.IsNaN(a) || double.IsNaN(b)) return -1;
            return a < b ? 1 : 0;
        }
        [MethodImpl(AI)]
        public static bool SEq(V a, V b)
        {
            if (a.o == V.NUM) return b.o == V.NUM && a.n == b.n;
            if (ReferenceEquals(a.o, b.o)) return true;
            if (a.o is string sa) return b.o is string sb && sa.Length == sb.Length && string.Equals(sa, sb);
            return false;
        }
        [MethodImpl(AI)] public static bool SNe(V a, V b) => !SEq(a, b);
        public static bool LEq(V a, V b)
        {
            if (a.o == V.NUM && b.o == V.NUM) return a.n == b.n;
            if (a.IsNullish) return b.IsNullish;
            if (b.IsNullish) return false;
            if (a.o is string && b.o is string) return SEq(a, b);
            if (a.o is JsObject && b.o is JsObject) return ReferenceEquals(a.o, b.o);
            if (a.IsBool) return LEq(ToNum(a), b);
            if (b.IsBool) return LEq(a, ToNum(b));
            if (a.o is JsObject) return LEq(ToPrimDefault(a), b);
            if (b.o is JsObject) return LEq(a, ToPrimDefault(b));
            if (a.o is JsSymbol || b.o is JsSymbol) return ReferenceEquals(a.o, b.o);
            return ToNum(a) == ToNum(b);
        }
        public static bool LNe(V a, V b) => !LEq(a, b);
        public static string TypeOf(V v)
        {
            var o = v.o;
            if (o == V.NUM) return "number";
            if (o is string) return "string";
            if (o == null) return "undefined";
            if (o == V.TRUE || o == V.FALSE) return "boolean";
            if (o == V.NUL) return "object";
            if (o is JsFunction) return "function";
            if (o is JsProxy px && px.target is JsFunction) return "function";
            if (o is JsSymbol) return "symbol";
            return "object";
        }
        public static bool InstOf(V a, V c)
        {
            var f = c.o as JsFunction; if (f == null) throw TypeErr("Right-hand side of 'instanceof' is not callable");
            var o = a.o as JsObject; if (o == null) return false;
            var p = f.Get(K.prototype).o as JsObject; if (p == null) return false;
            for (var q = o.proto; q != null; q = q.proto) if (ReferenceEquals(q, p)) return true;
            return false;
        }
        public static bool In(V key, V obj)
        {
            var o = obj.o as JsObject; if (o == null) throw TypeErr("Cannot use 'in' operator to search for '" + ToStr(key) + "' in " + ToStr(obj));
            return o.HasProperty(ToKey(key));
        }
        // ---------------- property access ----------------
        [MethodImpl(AI)]
        public static V Get(V o, PK k) { if (o.o is JsObject obj) return obj.Get(k, o); return GetPrim(o, k); }
        static V GetPrim(V o, PK k)
        {
            if (o.o is string s)
            {
                if (ReferenceEquals(k, K.length)) return s.Length;
                if (k.idx >= 0) return k.idx < s.Length ? new V(CharStr(s[k.idx]), 0) : default;
                return Realm.StringProto.Get(k, o);
            }
            if (o.o == V.NUM) return Realm.NumberProto.Get(k, o);
            if (o.o == V.TRUE || o.o == V.FALSE) return Realm.BooleanProto.Get(k, o);
            if (o.o is JsSymbol sy) { if (k.s == "description") return sy.desc; return Realm.SymbolProto.Get(k, o); }
            throw TypeErr("Cannot read properties of " + ToStr(o) + " (reading '" + k.s + "')");
        }
        static readonly string[] charStr = new string[256];
        public static string CharStr(char c) { if (c < 256) { var s = charStr[c]; if (s == null) charStr[c] = s = c.ToString(); return s; } return c.ToString(); }
        [MethodImpl(AI)]
        public static V GetI(V o, V key)
        {
            if (key.o == V.NUM)
            {
                if (o.o is JsArray a) { int i = (int)key.n; if (i == key.n && i >= 0) return a.At(i); }
                else if (o.o is JsTypedArray ta) { int i = (int)key.n; if (i == key.n) return ta.GetIndex(i); }
            }
            return Get(o, ToKey(key));
        }
        [MethodImpl(AI)]
        public static V Set(V o, PK k, V v) { if (o.o is JsObject obj) obj.Set(k, v, o); else SetPrim(o, k); return v; }
        static void SetPrim(V o, PK k) { if (o.IsNullish) throw TypeErr("Cannot set properties of " + ToStr(o) + " (setting '" + k.s + "')"); }
        [MethodImpl(AI)]
        public static V SetI(V o, V key, V v)
        {
            if (key.o == V.NUM)
            {
                if (o.o is JsArray a && a.GetType() == typeof(JsArray)) { int i = (int)key.n; if (i == key.n && i >= 0) { if (i < a.items.Count) a.items[i] = v; else a.SetAt(i, v); return v; } }
                else if (o.o is JsTypedArray ta) { int i = (int)key.n; if (i == key.n) { ta.SetIndex(i, v); return v; } }
            }
            return Set(o, ToKey(key), v);
        }
        public static bool Del(V o, PK k) { if (o.o is JsObject obj) return obj.Delete(k); if (o.IsNullish) throw TypeErr("Cannot convert undefined or null to object"); return true; }
        public static bool DelI(V o, V key) => Del(o, ToKey(key));
        // compound member updates
        public static V PostIncM(V o, PK k, double d) { var old = ToNum(Get(o, k)); Set(o, k, old + d); return old; }
        public static V PreIncM(V o, PK k, double d) { var nv = ToNum(Get(o, k)) + d; Set(o, k, nv); return nv; }
        public static V PostIncI(V o, V key, double d) { var k = ToKey(key); var old = ToNum(Get(o, k)); Set(o, k, old + d); return old; }
        public static V PreIncI(V o, V key, double d) { var k = ToKey(key); var nv = ToNum(Get(o, k)) + d; Set(o, k, nv); return nv; }
        [MethodImpl(AI)] public static V PostInc(ref V x, double d) { var old = ToNum(x); x = new V(V.NUM, old + d); return old; }
        [MethodImpl(AI)] public static V PreInc(ref V x, double d) { x = new V(V.NUM, ToNum(x) + d); return x; }
        // ---------------- calls ----------------
        static JsThrow NotFn(V f, string what) => TypeErr((what ?? Desc(f)) + " is not a function");
        [MethodImpl(AI)] static JsFunction Fn(V f, string what) { if (f.o is JsFunction fn) return fn; throw NotFn(f, what); }
        public static V Call(V f, V th) => Fn(f, null).Call(th);
        public static V Call(V f, V th, V a) => Fn(f, null).Call(th, a);
        public static V Call(V f, V th, V a, V b) => Fn(f, null).Call(th, a, b);
        public static V Call(V f, V th, V a, V b, V c) => Fn(f, null).Call(th, a, b, c);
        public static V Call(V f, V th, V a, V b, V c, V d) => Fn(f, null).Call(th, a, b, c, d);
        public static V Call(V f, V th, V a, V b, V c, V d, V e) => Fn(f, null).Call(th, a, b, c, d, e);
        public static V CallA(V f, V th, V[] args) => Fn(f, null).CallA(th, args);
        public static V CallN(V f, V th, params V[] args) => Fn(f, null).CallA(th, args);
        public static V CallM(V o, PK k) => Fn(Get(o, k), k.s).Call(o);
        public static V CallM(V o, PK k, V a) => Fn(Get(o, k), k.s).Call(o, a);
        public static V CallM(V o, PK k, V a, V b) => Fn(Get(o, k), k.s).Call(o, a, b);
        public static V CallM(V o, PK k, V a, V b, V c) => Fn(Get(o, k), k.s).Call(o, a, b, c);
        public static V CallM(V o, PK k, V a, V b, V c, V d) => Fn(Get(o, k), k.s).Call(o, a, b, c, d);
        public static V CallM(V o, PK k, V a, V b, V c, V d, V e) => Fn(Get(o, k), k.s).Call(o, a, b, c, d, e);
        public static V CallMA(V o, PK k, V[] args) => Fn(Get(o, k), k.s).CallA(o, args);
        public static V CallMN(V o, PK k, params V[] args) => Fn(Get(o, k), k.s).CallA(o, args);
        public static V CallMI(V o, V key, params V[] args) { var k = ToKey(key); return Fn(Get(o, k), k.s).CallA(o, args); }
        // ---------------- construction ----------------
        public static V New(V f, params V[] args)
        {
            var fn = f.o as JsFunction; if (fn == null || !fn.ctor) throw TypeErr(Desc(f) + " is not a constructor");
            if (fn.nativeCtor != null) return fn.nativeCtor(fn, args, null);
            var proto = fn.Get(K.prototype).o as JsObject ?? Realm.ObjectProto;
            JsFunction root = fn; while (root.parentClass != null) root = root.parentClass;
            JsObject obj = root.alloc != null ? root.alloc(proto) : new JsObject(proto);
            var r = fn.CallA(obj, args);
            return r.o is JsObject ? r : obj;
        }
        public static V SuperCall(V parent, V th, params V[] args)
        {
            var p = parent.o as JsFunction; if (p == null) throw TypeErr("Super constructor is not a constructor");
            if (p.superInit != null) { p.superInit(th.o as JsObject, args); return th; }
            p.CallA(th, args); return th;
        }
        public static V SuperGet(V homeProtoParent, PK k, V th) { var p = homeProtoParent.o as JsObject; return p == null ? default : p.Get(k, th); }
        public static V SuperCallM(V homeProtoParent, PK k, V th, params V[] args) => Fn(SuperGet(homeProtoParent, k, th), k.s).CallA(th, args);
        // ---------------- function / class creation ----------------
        public static JsFunction Fn(string name, int len, F0 f) => new JsFunction(name, len) { f0 = f, kind = 0 };
        public static JsFunction Fn(string name, int len, F1 f) => new JsFunction(name, len) { f1 = f, kind = 1 };
        public static JsFunction Fn(string name, int len, F2 f) => new JsFunction(name, len) { f2 = f, kind = 2 };
        public static JsFunction Fn(string name, int len, F3 f) => new JsFunction(name, len) { f3 = f, kind = 3 };
        public static JsFunction Fn(string name, int len, F4 f) => new JsFunction(name, len) { f4 = f, kind = 4 };
        public static JsFunction Fn(string name, int len, F5 f) => new JsFunction(name, len) { f5 = f, kind = 5 };
        public static JsFunction Fn(string name, int len, F6 f) => new JsFunction(name, len) { f6 = f, kind = 6 };
        public static JsFunction Fn(string name, int len, FA f) => new JsFunction(name, len) { fa = f, kind = -1 };
        public static JsFunction Ctor(JsFunction f) { f.ctor = true; return f; }
        public static JsFunction Class(JsFunction ctor, V parent)
        {
            ctor.ctor = true; ctor.isClass = true;
            JsObject protoParent = Realm.ObjectProto;
            if (!parent.IsUndef)
            {
                if (parent.IsNull) protoParent = null;
                else { var pf = parent.o as JsFunction; if (pf == null) throw TypeErr("Class extends value is not a constructor"); ctor.parentClass = pf; ctor.proto = pf; protoParent = pf.Get(K.prototype).o as JsObject; }
            }
            var p = new JsObject(protoParent); p.DefineOwn(K.constructor, ctor, JsObject.NONENUM);
            ctor.DefineOwn(K.prototype, p, JsObject.NONENUM);
            return ctor;
        }
        public static void Method(JsFunction cls, bool isStatic, PK k, JsFunction m) { var t = isStatic ? cls : cls.Get(K.prototype).o as JsObject; m.homeProto = t; t.DefineOwn(k, m, JsObject.NONENUM); }
        public static void Getter(JsFunction cls, bool isStatic, PK k, JsFunction m) { var t = isStatic ? cls : cls.Get(K.prototype).o as JsObject; t.DefineAccessor(k, m, null, JsObject.NONENUM); }
        public static void Setter(JsFunction cls, bool isStatic, PK k, JsFunction m) { var t = isStatic ? cls : cls.Get(K.prototype).o as JsObject; t.DefineAccessor(k, null, m, JsObject.NONENUM); }
        // ---------------- literals ----------------
        public static JsArray Arr() => new JsArray();
        public static JsArray Arr(params V[] items) => new JsArray(items);
        public static JsArray ArrSpread(params object[] parts)
        {
            var a = new JsArray();
            foreach (var p in parts) { if (p is Spread sp) { foreach (var x in Iter(sp.v)) a.items.Add(x); } else a.items.Add((V)p); }
            return a;
        }
        public static V[] ArgsSpread(params object[] parts) => ArrSpread(parts).items.ToArray();
        public sealed class Spread { public readonly V v; public Spread(V v) { this.v = v; } }
        public static Spread Sp(V v) => new Spread(v);
        public static object Bx(V v) => v;
        // object literal builder helpers (extension-style)
        public static JsObject P(this JsObject o, PK k, V v) { o.DefineOwn(k, v, 0); return o; }
        public static JsObject PD(this JsObject o, V key, V v) { o.DefineOwn(ToKey(key), v, 0); return o; }
        public static JsObject PG(this JsObject o, PK k, JsFunction g) { o.DefineAccessor(k, g, null, 0); return o; }
        public static JsObject PS(this JsObject o, PK k, JsFunction s) { o.DefineAccessor(k, null, s, 0); return o; }
        public static JsObject PSpread(this JsObject o, V src)
        {
            if (src.o is JsObject so) { foreach (var k in so.OwnKeys(false)) o.DefineOwn(k, so.Get(k, src), 0); }
            else if (src.o is string s) { for (int i = 0; i < s.Length; i++) o.DefineOwn(PK.OfIdx(i), CharStr(s[i]), 0); }
            return o;
        }
        public static JsObject PM(this JsObject o, PK k, JsFunction m) { m.homeProto = o; o.DefineOwn(k, m, 0); return o; }
        public static JsObject PProto(this JsObject o, V p) { if (p.o is JsObject po) o.proto = po; else if (p.IsNull) o.proto = null; return o; }
        // sequence / misc
        [MethodImpl(AI)] public static V Seq(V a, V b) => b;
        [MethodImpl(AI)] public static V Seq(V a, V b, V c) => c;
        public static V Void(V a) => default;
        public static V Throw(V v) => throw new JsThrow(v);
        public static V Arguments(V[] args) => new JsArray(args);
        public static V Rest(V[] args, int from) { var a = new JsArray(); for (int i = from; i < args.Length; i++) a.items.Add(args[i]); return a; }
        [MethodImpl(AI)] public static V Arg(V[] args, int i) => i < args.Length ? args[i] : default;
        // destructuring helpers
        public static JsArray ToArr(V v) { if (v.o is JsArray a && a.GetType() == typeof(JsArray)) return a; var r = new JsArray(); foreach (var x in Iter(v)) r.items.Add(x); return r; }
        public static V Idx(JsArray a, int i) => a.At(i);
        public static V RestArr(JsArray a, int from) { var r = new JsArray(); for (int i = from; i < a.items.Count; i++) r.items.Add(a.At(i)); return r; }
        public static V RestObj(V src, params PK[] exclude)
        {
            var o = JsObject.New(); var so = src.o as JsObject; if (so == null) return o;
            foreach (var k in so.OwnKeys(false)) if (Array.IndexOf(exclude, k) < 0) o.DefineOwn(k, so.Get(k, src), 0);
            return o;
        }
        public static V Dflt(V v, Func<V> d) => v.IsUndef ? d() : v;
        // ---------------- iteration ----------------
        public static IEnumerable<V> Iter(V v)
        {
            if (v.o is JsArray a && a.GetType() == typeof(JsArray)) return IterArr(a);
            if (v.o is string s) return IterStr(s);
            if (v.o is JsObject o)
            {
                if (o is JsIterable it) return it.Enumerate();
                var f = o.Get(K.iterator, v);
                if (f.o is JsFunction fn) return IterProto(fn.Call(v));
                if (o is JsArray) return IterArr((JsArray)o);
            }
            throw TypeErr(Desc(v) + " is not iterable");
        }
        static IEnumerable<V> IterArr(JsArray a) { for (int i = 0; i < a.items.Count; i++) yield return a.At(i); }
        public static IEnumerable<V> IterStr(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) { yield return s.Substring(i, 2); i++; }
                else yield return CharStr(s[i]);
            }
        }
        static IEnumerable<V> IterProto(V it)
        {
            while (true)
            {
                var r = CallM(it, K.next);
                if (T(Get(r, K.done))) yield break;
                yield return Get(r, K.value);
            }
        }
        public static List<V> ForIn(V v)
        {
            var r = new List<V>();
            if (v.IsNullish) return r;
            if (v.o is string s) { for (int i = 0; i < s.Length; i++) r.Add(NumToStr(i)); return r; }
            var o = v.o as JsObject; if (o == null) return r;
            var seen = new HashSet<PK>();
            for (var q = o; q != null; q = q.proto)
            {
                foreach (var k in q.OwnKeys(true)) { if (!seen.Add(k)) continue; if ((q.OwnFlags(k) & JsObject.NONENUM) != 0) continue; if (q is JsArray && ReferenceEquals(k, K.length)) continue; r.Add(k.s); }
            }
            return r;
        }
    }
}
namespace WWJS
{
    public static partial class R
    {
        public static JsRegExp Re(string src, string flags) => new JsRegExp(src, flags);
        public static V ProtoOf(V o) { var ob = o.o as JsObject; return ob == null || ob.proto == null ? V.Null : (V)ob.proto; }
        public static V PostIncCell(Cell c, double d) { var old = ToNum(c.Get()); c.Put(old + d); return old; }
        public static V PreIncCell(Cell c, double d) { var nv = ToNum(c.Get()) + d; c.Put(nv); return nv; }
        public static JsFunction AsFn(V v) => (JsFunction)v.o;
    }
}
