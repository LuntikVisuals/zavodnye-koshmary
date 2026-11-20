using System;
using System.Collections.Generic;
namespace WWJS
{
    public static class K
    {
        public static readonly PK length = PK.Of("length"), prototype = PK.Of("prototype"), constructor = PK.Of("constructor"), name = PK.Of("name"),
            message = PK.Of("message"), stack = PK.Of("stack"), toString = PK.Of("toString"), valueOf = PK.Of("valueOf"), next = PK.Of("next"), done = PK.Of("done"),
            value = PK.Of("value"), get = PK.Of("get"), set = PK.Of("set"), enumerable = PK.Of("enumerable"), configurable = PK.Of("configurable"), writable = PK.Of("writable"),
            then = PK.Of("then"), lastIndex = PK.Of("lastIndex"), index = PK.Of("index"), input = PK.Of("input"), groups = PK.Of("groups"), cause = PK.Of("cause"),
            iterator = PK.Of("@@sym:Symbol.iterator"), toJSON = PK.Of("toJSON"), source = PK.Of("source"), flags = PK.Of("flags"), global = PK.Of("global"),
            byteLength = PK.Of("byteLength"), buffer = PK.Of("buffer"), byteOffset = PK.Of("byteOffset"), size = PK.Of("size"), description = PK.Of("description"),
            toPrimitive = PK.Of("@@sym:Symbol.toPrimitive"), toStringTag = PK.Of("@@sym:Symbol.toStringTag"), hasInstance = PK.Of("@@sym:Symbol.hasInstance");
    }
    // global object: every property lives in a Cell so compiled code can bind identifiers directly
    public sealed class JsGlobal : JsObject
    {
        readonly Dictionary<PK, Cell> cells = new Dictionary<PK, Cell>(2048);
        readonly List<PK> order = new List<PK>(2048);
        public JsGlobal() : base(Realm.ObjectProto) { }
        public Cell CellFor(PK k) { if (!cells.TryGetValue(k, out var c)) { c = new Cell(k.s); cells[k] = c; order.Add(k); } return c; }
        public override bool GetOwnSlot(PK k, out V v) { if (cells.TryGetValue(k, out var c) && c.exists) { v = c.v; return true; } v = default; return false; }
        public override V Get(PK k, V receiver) { if (cells.TryGetValue(k, out var c) && c.exists) { var v = c.v; if (v.o is Accessor a) return a.get == null ? default : a.get.Call(receiver); return v; } return proto.Get(k, receiver); }
        public override void Set(PK k, V v, V receiver) { var c = CellFor(k); if (c.exists && c.v.o is Accessor a) { if (a.set != null) a.set.Call(receiver, v); return; } c.v = v; c.exists = true; }
        public override void DefineOwn(PK k, V v, byte fl) { var c = CellFor(k); c.v = v; c.exists = true; }
        public override bool HasOwn(PK k) => cells.TryGetValue(k, out var c) && c.exists;
        public override bool Delete(PK k) { if (cells.TryGetValue(k, out var c)) { c.exists = false; c.v = default; } return true; }
        public override List<PK> OwnKeys(bool all) { var r = new List<PK>(); foreach (var k in order) if (cells[k].exists) r.Add(k); return r; }
        public new void DefineAccessorG(PK k, JsFunction g, JsFunction s) { var c = CellFor(k); var a = c.v.o as Accessor; if (a == null) { a = new Accessor(); c.v = new V(a, 0); } if (g != null) a.get = g; if (s != null) a.set = s; c.exists = true; }
    }
    public static class CellX
    {
        // read of an undeclared global identifier (may be an accessor installed by the platform layer)
        public static V Get(this Cell c)
        {
            var v = c.v;
            if (v.o is Accessor a) return a.get == null ? default : a.get.Call(Realm.GlobalV);
            if (!c.exists) throw R.RefErr(c.name + " is not defined");
            return v;
        }
        public static V TypeofGet(this Cell c) { if (!c.exists) return default; return c.Get(); }
        public static V Put(this Cell c, V v) { if (c.v.o is Accessor a) { if (a.set != null) a.set.Call(Realm.GlobalV, v); return v; } c.v = v; c.exists = true; return v; }
        public static V Init(this Cell c, V v) { c.v = v; c.exists = true; return v; }
    }
    public class JsPrimWrap : JsObject
    {
        public readonly V prim;
        public JsPrimWrap(V p) : base(p.IsStr ? Realm.StringProto : p.IsNum ? Realm.NumberProto : p.IsBool ? Realm.BooleanProto : Realm.ObjectProto) { prim = p; }
        public override string ClassName => prim.IsStr ? "String" : prim.IsNum ? "Number" : "Boolean";
        public override bool GetOwnSlot(PK k, out V v)
        {
            if (prim.o is string s) { if (ReferenceEquals(k, K.length)) { v = s.Length; return true; } if (k.idx >= 0 && k.idx < s.Length) { v = R.CharStr(s[k.idx]); return true; } }
            return base.GetOwnSlot(k, out v);
        }
        public override List<PK> OwnKeys(bool all) { var r = new List<PK>(); if (prim.o is string s) for (int i = 0; i < s.Length; i++) r.Add(PK.OfIdx(i)); r.AddRange(base.OwnKeys(all)); return r; }
    }
    public interface JsIterable { IEnumerable<V> Enumerate(); }
    // iterator object over a C# sequence (array/map/set iterators)
    public sealed class JsIter : JsObject, JsIterable
    {
        readonly IEnumerator<V> e; bool fin;
        public JsIter(IEnumerable<V> src) : base(Realm.IteratorProto) { e = src.GetEnumerator(); }
        public V NextResult() { var r = JsObject.New(); if (!fin && e.MoveNext()) { r.DefineOwn(K.value, e.Current, 0); r.DefineOwn(K.done, false, 0); } else { fin = true; r.DefineOwn(K.value, default, 0); r.DefineOwn(K.done, true, 0); } return r; }
        public IEnumerable<V> Enumerate() { while (!fin && e.MoveNext()) yield return e.Current; fin = true; }
    }

    public static partial class Realm
    {
        public static JsObject ObjectProto, FunctionProto, ArrayProto, StringProto, NumberProto, BooleanProto, SymbolProto, ErrorProto, TypeErrorProto, RangeErrorProto,
            ReferenceErrorProto, SyntaxErrorProto, RegExpProto, DateProto, MapProto, SetProto, WeakMapProto, WeakSetProto, PromiseProto, ArrayBufferProto, IteratorProto, TypedArrayProto;
        public static JsGlobal Global; public static V GlobalV;
        public static Dictionary<string, JsObject> TypedProtos = new Dictionary<string, JsObject>();
        static bool inited;
        public static void Init()
        {
            if (inited) return; inited = true;
            ObjectProto = new JsObject(null);
            FunctionProto = new JsObject(ObjectProto);
            Global = new JsGlobal(); GlobalV = Global;
            ArrayProto = new JsArray(); ArrayProto.proto = ObjectProto;
            StringProto = new JsObject(ObjectProto); NumberProto = new JsObject(ObjectProto); BooleanProto = new JsObject(ObjectProto); SymbolProto = new JsObject(ObjectProto);
            IteratorProto = new JsObject(ObjectProto);
            DefN(IteratorProto, "next", 0, (th, a) => th.o is JsIter it ? it.NextResult() : throw R.TypeErr("not an iterator"));
            IteratorProto.DefineOwn(K.iterator, R.Fn("[Symbol.iterator]", 0, (F0)(th => th)), JsObject.NONENUM);
            InitObject(); InitFunction(); InitArray(); InitError(); InitString(); InitNumber(); InitMath(); InitJSON(); InitRegExp(); InitCollections(); InitPromise(); InitDate(); InitTyped(); InitMisc();
            G("globalThis", GlobalV); G("NaN", double.NaN); G("Infinity", double.PositiveInfinity); G("undefined", default);
        }
        public static void G(string name, V v) => Global.CellFor(PK.Of(name)).Init(v);
        public static JsFunction DefN(JsObject o, string name, int len, FA f) { var fn = R.Fn(name, len, f); o.DefineOwn(PK.Of(name), fn, JsObject.NONENUM); return fn; }
        public static JsFunction Def0(JsObject o, string name, F0 f) { var fn = R.Fn(name, 0, f); o.DefineOwn(PK.Of(name), fn, JsObject.NONENUM); return fn; }
        public static JsFunction Def1(JsObject o, string name, F1 f) { var fn = R.Fn(name, 1, f); o.DefineOwn(PK.Of(name), fn, JsObject.NONENUM); return fn; }
        public static JsFunction Def2(JsObject o, string name, F2 f) { var fn = R.Fn(name, 2, f); o.DefineOwn(PK.Of(name), fn, JsObject.NONENUM); return fn; }
        public static JsFunction Def3(JsObject o, string name, F3 f) { var fn = R.Fn(name, 3, f); o.DefineOwn(PK.Of(name), fn, JsObject.NONENUM); return fn; }
        public static void DefGet(JsObject o, string name, F0 f) => o.DefineAccessor(PK.Of(name), R.Fn("get " + name, 0, f), null, JsObject.NONENUM);
        public static V A(V[] a, int i) => i < a.Length ? a[i] : default;
        // native constructor function
        public static JsFunction Ctor(string name, int len, JsObject proto, FA call, Func<JsFunction, V[], JsObject, V> construct)
        {
            var f = R.Fn(name, len, call ?? ((th, a) => throw R.TypeErr("Class constructor " + name + " cannot be invoked without 'new'")));
            f.ctor = true; f.nativeCtor = construct;
            if (proto != null) { f.DefineOwn(K.prototype, proto, JsObject.NONENUM); proto.DefineOwn(K.constructor, f, JsObject.NONENUM); }
            G(name, f); return f;
        }
        public static double Num(V[] a, int i) => R.ToNum(A(a, i));
        public static JsObject ThisObj(V th) => R.ToObject(th);

        // ---------------- Object ----------------
        static void InitObject()
        {
            var O = Ctor("Object", 1, ObjectProto, (th, a) => a.Length == 0 || A(a, 0).IsNullish ? JsObject.New() : (V)R.ToObject(a[0]), (f, a, nt) => a.Length == 0 || A(a, 0).IsNullish ? JsObject.New() : (V)R.ToObject(a[0]));
            Def1(O, "keys", (th, o) => { var ob = R.ToObject(o); var r = new JsArray(); foreach (var k in ob.OwnKeys(false)) r.items.Add(k.s); return r; });
            Def1(O, "values", (th, o) => { var ob = R.ToObject(o); var r = new JsArray(); foreach (var k in ob.OwnKeys(false)) r.items.Add(ob.Get(k, o)); return r; });
            Def1(O, "entries", (th, o) => { var ob = R.ToObject(o); var r = new JsArray(); foreach (var k in ob.OwnKeys(false)) r.items.Add(R.Arr(k.s, ob.Get(k, o))); return r; });
            DefN(O, "assign", 2, (th, a) => { var t = R.ToObject(A(a, 0)); for (int i = 1; i < a.Length; i++) { if (a[i].o is JsObject s) foreach (var k in s.OwnKeys(false)) t.Set(k, s.Get(k, a[i])); else if (a[i].o is string str) R.PSpread(t, str); } return t; });
            Def1(O, "freeze", (th, o) => { if (o.o is JsObject ob) { ob.extensible = false; foreach (var k in ob.OwnKeys(true)) if (!(ob is JsArray)) ob.DefineOwn(k, ob.Get(k), (byte)(ob.OwnFlags(k) | JsObject.READONLY | JsObject.NONCONFIG)); } return o; });
            Def1(O, "isFrozen", (th, o) => o.o is JsObject ob ? !ob.extensible : true);
            Def1(O, "seal", (th, o) => { if (o.o is JsObject ob) ob.extensible = false; return o; });
            Def1(O, "preventExtensions", (th, o) => { if (o.o is JsObject ob) ob.extensible = false; return o; });
            Def1(O, "isExtensible", (th, o) => o.o is JsObject ob && ob.extensible);
            Def2(O, "create", (th, p, props) => { var o = new JsObject(p.o as JsObject); if (props.o is JsObject pr) DefProps(o, pr); return o; });
            Def3(O, "defineProperty", (th, o, k, d) => { var ob = o.o as JsObject; if (ob == null) throw R.TypeErr("Object.defineProperty called on non-object"); DefProp(ob, R.ToKey(k), d); return o; });
            Def2(O, "defineProperties", (th, o, ps) => { DefProps(o.o as JsObject, ps.o as JsObject); return o; });
            Def2(O, "getOwnPropertyDescriptor", (th, o, k) => GetDesc(R.ToObject(o), R.ToKey(k)));
            Def1(O, "getOwnPropertyDescriptors", (th, o) => { var ob = R.ToObject(o); var r = JsObject.New(); foreach (var k in ob.OwnKeys(true)) r.Set(k, GetDesc(ob, k)); return r; });
            Def1(O, "getOwnPropertyNames", (th, o) => { var ob = R.ToObject(o); var r = new JsArray(); foreach (var k in ob.OwnKeys(true)) r.items.Add(k.s); return r; });
            Def1(O, "getOwnPropertySymbols", (th, o) => new JsArray());
            Def1(O, "getPrototypeOf", (th, o) => { var ob = R.ToObject(o); return ob.proto == null ? V.Null : (V)ob.proto; });
            Def2(O, "setPrototypeOf", (th, o, p) => { if (o.o is JsObject ob) ob.proto = p.o as JsObject; return o; });
            Def1(O, "fromEntries", (th, it) => { var r = JsObject.New(); foreach (var e in R.Iter(it)) r.Set(R.ToKey(R.GetI(e, 0)), R.GetI(e, 1)); return r; });
            Def2(O, "is", (th, a, b) => a.IsNum && b.IsNum ? (a.n.Equals(b.n) && (a.n != 0 || (1 / a.n) == (1 / b.n))) : R.SEq(a, b));
            Def1(ObjectProto, "hasOwnProperty", (th, k) => R.ToObject(th).HasOwn(R.ToKey(k)));
            Def1(ObjectProto, "isPrototypeOf", (th, o) => { var p = th.o as JsObject; if (!(o.o is JsObject ob) || p == null) return false; for (var q = ob.proto; q != null; q = q.proto) if (q == p) return true; return false; });
            Def1(ObjectProto, "propertyIsEnumerable", (th, k) => { var ob = R.ToObject(th); var pk = R.ToKey(k); return ob.HasOwn(pk) && (ob.OwnFlags(pk) & JsObject.NONENUM) == 0; });
            Def0(ObjectProto, "toString", th => th.IsUndef ? "[object Undefined]" : th.IsNull ? "[object Null]" : "[object " + R.ToObject(th).ClassName + "]");
            Def0(ObjectProto, "toLocaleString", th => R.CallM(th, K.toString));
            Def0(ObjectProto, "valueOf", th => th.o is JsPrimWrap w ? w.prim : (V)R.ToObject(th));
            Def2(O, "hasOwn", (th, o, k) => R.ToObject(o).HasOwn(R.ToKey(k)));
        }
        static void DefProps(JsObject o, JsObject ps) { foreach (var k in ps.OwnKeys(false)) DefProp(o, k, ps.Get(k)); }
        public static void DefProp(JsObject ob, PK k, V d)
        {
            var g = R.Get(d, K.get); var s = R.Get(d, K.set);
            byte fl = 0; bool exists = ob.HasOwn(k); byte old = exists ? ob.OwnFlags(k) : (byte)(JsObject.NONENUM | JsObject.READONLY | JsObject.NONCONFIG);
            var dob = d.o as JsObject;
            bool en = dob != null && dob.HasProperty(K.enumerable) ? R.T(R.Get(d, K.enumerable)) : (old & JsObject.NONENUM) == 0;
            bool cf = dob != null && dob.HasProperty(K.configurable) ? R.T(R.Get(d, K.configurable)) : (old & JsObject.NONCONFIG) == 0;
            if (!en) fl |= JsObject.NONENUM; if (!cf) fl |= JsObject.NONCONFIG;
            if (g.o is JsFunction || s.o is JsFunction)
            {
                if (ob is JsGlobal gl) { gl.DefineAccessorG(k, g.o as JsFunction, s.o as JsFunction); return; }
                if (exists) { ob.GetOwnSlot(k, out var cur); if (!(cur.o is Accessor)) ob.Delete(k); }
                ob.DefineAccessor(k, g.o as JsFunction, s.o as JsFunction, fl); return;
            }
            bool wr = dob != null && dob.HasProperty(K.writable) ? R.T(R.Get(d, K.writable)) : (old & JsObject.READONLY) == 0;
            if (!wr) fl |= JsObject.READONLY;
            V val = dob != null && dob.HasProperty(K.value) ? R.Get(d, K.value) : (exists ? ob.Get(k) : default);
            if (exists) { ob.GetOwnSlot(k, out var cur); if (cur.o is Accessor) ob.Delete(k); }
            ob.DefineOwn(k, val, fl);
        }
        static V GetDesc(JsObject ob, PK k)
        {
            if (!ob.GetOwnSlot(k, out var v)) return default;
            var fl = ob.OwnFlags(k); var r = JsObject.New();
            if (v.o is Accessor a) { r.Set(K.get, a.get == null ? default(V) : a.get); r.Set(K.set, a.set == null ? default(V) : a.set); }
            else { r.Set(K.value, v); r.Set(K.writable, (fl & JsObject.READONLY) == 0); }
            r.Set(K.enumerable, (fl & JsObject.NONENUM) == 0); r.Set(K.configurable, (fl & JsObject.NONCONFIG) == 0);
            return r;
        }
        // ---------------- Function ----------------
        static void InitFunction()
        {
            var F = Ctor("Function", 1, FunctionProto, (th, a) => throw R.TypeErr("Function constructor is not supported"), (f, a, nt) => throw R.TypeErr("Function constructor is not supported"));
            DefN(FunctionProto, "call", 1, (th, a) => { var f = th.o as JsFunction ?? throw R.TypeErr("call on non-function"); var rest = new V[Math.Max(0, a.Length - 1)]; if (rest.Length > 0) Array.Copy(a, 1, rest, 0, rest.Length); return f.CallA(A(a, 0), rest); });
            Def2(FunctionProto, "apply", (th, t, args) => { var f = th.o as JsFunction ?? throw R.TypeErr("apply on non-function"); return f.CallA(t, ArgList(args)); });
            DefN(FunctionProto, "bind", 1, (th, a) =>
            {
                var f = th.o as JsFunction ?? throw R.TypeErr("bind on non-function"); var bt = A(a, 0); var pre = new V[Math.Max(0, a.Length - 1)]; if (pre.Length > 0) Array.Copy(a, 1, pre, 0, pre.Length);
                JsFunction b;
                if (pre.Length == 0) b = R.Fn("bound " + f.name, f.length, (FA)((t2, a2) => f.CallA(bt, a2)));
                else b = R.Fn("bound " + f.name, Math.Max(0, f.length - pre.Length), (FA)((t2, a2) => { var all = new V[pre.Length + a2.Length]; pre.CopyTo(all, 0); a2.CopyTo(all, pre.Length); return f.CallA(bt, all); }));
                b.ctor = f.ctor; return b;
            });
            Def0(FunctionProto, "toString", th => "function " + ((th.o as JsFunction)?.name ?? "") + "() { [native code] }");
            FunctionProto.DefineOwn(K.hasInstance, R.Fn("[Symbol.hasInstance]", 1, (F1)((th, v) => R.InstOf(v, th))), JsObject.NONENUM);
        }
        public static V[] ArgList(V args)
        {
            if (args.IsNullish) return R.NoArgs;
            if (args.o is JsArray arr) { var r = new V[arr.items.Count]; for (int i = 0; i < r.Length; i++) r[i] = arr.At(i); return r; }
            var o = args.o as JsObject ?? throw R.TypeErr("CreateListFromArrayLike called on non-object");
            int n = (int)R.ToNum(o.Get(K.length)); var res = new V[Math.Max(0, n)]; for (int i = 0; i < n; i++) res[i] = o.Get(PK.OfIdx(i)); return res;
        }
        // ---------------- Error ----------------
        static void InitError()
        {
            ErrorProto = MkErr("Error", ObjectProto, null); TypeErrorProto = MkErr("TypeError", ErrorProto, ErrCtorFn); RangeErrorProto = MkErr("RangeError", ErrorProto, ErrCtorFn);
            ReferenceErrorProto = MkErr("ReferenceError", ErrorProto, ErrCtorFn); SyntaxErrorProto = MkErr("SyntaxError", ErrorProto, ErrCtorFn); MkErr("EvalError", ErrorProto, ErrCtorFn); MkErr("URIError", ErrorProto, ErrCtorFn);
            Def0(ErrorProto, "toString", th => { var n = R.Get(th, K.name); var m = R.Get(th, K.message); string ns = n.IsUndef ? "Error" : R.ToStr(n), ms = m.IsUndef ? "" : R.ToStr(m); return ns.Length == 0 ? ms : ms.Length == 0 ? ns : ns + ": " + ms; });
        }
        static JsFunction ErrCtorFn;
        static JsObject MkErr(string name, JsObject parentProto, JsFunction parentCtor)
        {
            var p = new JsObject(parentProto); p.DefineOwn(K.name, name, JsObject.NONENUM); p.DefineOwn(K.message, "", JsObject.NONENUM);
            Action<JsObject, V[]> init = (o, a) => { if (a.Length > 0 && !a[0].IsUndef) o.DefineOwn(K.message, R.ToStr(a[0]), JsObject.NONENUM); if (a.Length > 1 && a[1].o is JsObject opt && opt.HasProperty(K.cause)) o.DefineOwn(K.cause, opt.Get(K.cause), JsObject.NONENUM); o.DefineOwn(K.stack, name + (a.Length > 0 && !a[0].IsUndef ? ": " + R.ToStr(a[0]) : "") + "\n    at (native)", JsObject.NONENUM); };
            JsFunction f = null;
            f = Ctor(name, 1, p, (th, a) => { var o = new JsObject(p); init(o, a); return o; }, (fn, a, nt) => { var o = new JsObject(p); init(o, a); return o; });
            f.superInit = init; f.alloc = pr => new JsObject(pr);
            if (parentCtor != null) f.proto = parentCtor; else ErrCtorFn = f;
            Def1(f, "captureStackTrace", (th, o) => default);
            return p;
        }
    }
}
