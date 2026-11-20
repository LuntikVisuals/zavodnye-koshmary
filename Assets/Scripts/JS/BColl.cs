using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
namespace WWJS
{
    public sealed class MapEntry { public V key, val; public MapEntry next, prev; public bool deleted; }
    public sealed class JsMap : JsObject, JsIterable
    {
        public readonly bool isSet; readonly Dictionary<V, MapEntry> d = new Dictionary<V, MapEntry>(); MapEntry head, tail;
        public JsMap(bool set, JsObject proto) : base(proto) { isSet = set; }
        public override string ClassName => isSet ? "Set" : "Map";
        static V Norm(V k) => k.IsNum && k.n == 0 ? V.Zero : k;
        public int Size => d.Count;
        public V GetV(V k) => d.TryGetValue(Norm(k), out var e) ? e.val : default;
        public bool Has(V k) => d.ContainsKey(Norm(k));
        public void Put(V k, V v)
        {
            k = Norm(k);
            if (d.TryGetValue(k, out var e)) { e.val = v; return; }
            e = new MapEntry { key = k, val = v, prev = tail }; if (tail != null) tail.next = e; else head = e; tail = e; d[k] = e;
        }
        public bool Remove(V k)
        {
            k = Norm(k); if (!d.TryGetValue(k, out var e)) return false; d.Remove(k); e.deleted = true;
            if (e.prev != null) e.prev.next = e.next; else head = e.next;
            if (e.next != null) e.next.prev = e.prev; else tail = e.prev;
            return true;
        }
        public void Clear() { for (var e = head; e != null; e = e.next) e.deleted = true; d.Clear(); head = tail = null; }
        public IEnumerable<MapEntry> Entries()
        {
            var e = head; while (e != null && e.deleted) e = e.next;
            while (e != null) { yield return e; var n = e.next; while (n != null && n.deleted) n = n.next; e = n; }
        }
        public IEnumerable<V> Enumerate() { foreach (var e in Entries()) yield return isSet ? e.key : (V)R.Arr(e.key, e.val); }
        public IEnumerable<V> Keys() { foreach (var e in Entries()) yield return e.key; }
        public IEnumerable<V> Vals() { foreach (var e in Entries()) yield return e.val; }
        public IEnumerable<V> Pairs() { foreach (var e in Entries()) yield return R.Arr(e.key, isSet ? e.key : e.val); }
    }
    public sealed class JsWeakRef : JsObject
    {
        public readonly WeakReference<JsObject> r;
        public JsWeakRef(JsObject target, JsObject proto) : base(proto) { r = new WeakReference<JsObject>(target); }
        public override string ClassName => "WeakRef";
    }
    /// FinalizationRegistry: a holder object per registered target lives in a ConditionalWeakTable keyed by the target;
    /// when the target is collected the holder's finalizer queues the cleanup, which the host runs on the main thread (Realm.RunFinalizers).
    public sealed class JsFinReg : JsObject
    {
        public readonly V cb; public readonly ConditionalWeakTable<JsObject, FinHolder> t = new ConditionalWeakTable<JsObject, FinHolder>();
        public readonly List<(WeakReference<JsObject> target, V token)> tokens = new List<(WeakReference<JsObject>, V)>();
        public JsFinReg(V cb, JsObject proto) : base(proto) { this.cb = cb; }
        public override string ClassName => "FinalizationRegistry";
    }
    public sealed class FinHolder
    {
        public readonly JsFinReg reg; public readonly V held; public bool cancelled;
        public FinHolder(JsFinReg reg, V held) { this.reg = reg; this.held = held; }
        ~FinHolder() { if (!cancelled) Realm.PendingFin.Enqueue(this); }
    }
    public sealed class JsWeak : JsObject
    {
        public readonly ConditionalWeakTable<object, StrongBox<V>> t = new ConditionalWeakTable<object, StrongBox<V>>(); public readonly bool isSet;
        public JsWeak(bool set, JsObject proto) : base(proto) { isSet = set; }
    }
    public sealed class JsDate : JsObject
    {
        public double t;
        public JsDate(double t) : base(Realm.DateProto) { this.t = t; }
        public override string ClassName => "Date";
    }
    public sealed class JsArrayBuffer : JsObject
    {
        public byte[] data;
        public JsArrayBuffer(int n) : base(Realm.ArrayBufferProto) { data = new byte[n]; }
        public JsArrayBuffer(byte[] b) : base(Realm.ArrayBufferProto) { data = b; }
        public override string ClassName => "ArrayBuffer";
        public override bool GetOwnSlot(PK k, out V v) { if (ReferenceEquals(k, K.byteLength)) { v = data.Length; return true; } return base.GetOwnSlot(k, out v); }
    }
    public enum TK { I8, U8, U8C, I16, U16, I32, U32, F32, F64 }
    public sealed class JsTypedArray : JsObject, JsIterable
    {
        public JsArrayBuffer buf; public int off, len; public TK kind; public int bpe;
        public static int Size(TK k) => k == TK.I8 || k == TK.U8 || k == TK.U8C ? 1 : k == TK.I16 || k == TK.U16 ? 2 : k == TK.F64 ? 8 : 4;
        public JsTypedArray(TK k, JsArrayBuffer b, int off, int len, JsObject proto) : base(proto) { kind = k; buf = b; this.off = off; this.len = len; bpe = Size(k); }
        public override string ClassName => kind.ToString();
        public V GetIndex(int i)
        {
            if ((uint)i >= (uint)len) return default; var d = buf.data; int p = off + i * bpe;
            switch (kind)
            {
                case TK.I8: return (sbyte)d[p]; case TK.U8: case TK.U8C: return d[p];
                case TK.I16: return BitConverter.ToInt16(d, p); case TK.U16: return BitConverter.ToUInt16(d, p);
                case TK.I32: return BitConverter.ToInt32(d, p); case TK.U32: return (double)BitConverter.ToUInt32(d, p);
                case TK.F32: return (double)BitConverter.ToSingle(d, p); default: return BitConverter.ToDouble(d, p);
            }
        }
        public void SetIndex(int i, V v)
        {
            if ((uint)i >= (uint)len) return; var d = buf.data; int p = off + i * bpe;
            switch (kind)
            {
                case TK.I8: case TK.U8: d[p] = (byte)R.ToInt32(v); break;
                case TK.U8C: { double x = R.ToNum(v); d[p] = double.IsNaN(x) ? (byte)0 : x <= 0 ? (byte)0 : x >= 255 ? (byte)255 : (byte)Math.Round(x, MidpointRounding.ToEven); break; }
                case TK.I16: case TK.U16: { int x = R.ToInt32(v); d[p] = (byte)x; d[p + 1] = (byte)(x >> 8); break; }
                case TK.I32: case TK.U32: { int x = R.ToInt32(v); d[p] = (byte)x; d[p + 1] = (byte)(x >> 8); d[p + 2] = (byte)(x >> 16); d[p + 3] = (byte)(x >> 24); break; }
                case TK.F32: { var b = BitConverter.GetBytes((float)R.ToNum(v)); Buffer.BlockCopy(b, 0, d, p, 4); break; }
                default: { var b = BitConverter.GetBytes(R.ToNum(v)); Buffer.BlockCopy(b, 0, d, p, 8); break; }
            }
        }
        public override bool GetOwnSlot(PK k, out V v)
        {
            if (k.idx >= 0) { if (k.idx < len) { v = GetIndex(k.idx); return true; } v = default; return false; }
            if (ReferenceEquals(k, K.length)) { v = len; return true; }
            return base.GetOwnSlot(k, out v);
        }
        public override V Get(PK k, V receiver) { if (k.idx >= 0) return GetIndex(k.idx); if (ReferenceEquals(k, K.length)) return len; return base.Get(k, receiver); }
        public override void Set(PK k, V v, V receiver) { if (k.idx >= 0) { SetIndex(k.idx, v); return; } base.Set(k, v, receiver); }
        public override List<PK> OwnKeys(bool all) { var r = new List<PK>(); for (int i = 0; i < len; i++) r.Add(PK.OfIdx(i)); r.AddRange(base.OwnKeys(all)); return r; }
        public IEnumerable<V> Enumerate() { for (int i = 0; i < len; i++) yield return GetIndex(i); }
        public byte[] Bytes() { if (off == 0 && len * bpe == buf.data.Length) return buf.data; var r = new byte[len * bpe]; Buffer.BlockCopy(buf.data, off, r, 0, r.Length); return r; }
    }
    public sealed class JsProxy : JsObject
    {
        public readonly JsObject target, handler;
        public JsProxy(JsObject t, JsObject h) : base(t.proto) { target = t; handler = h; }
        JsFunction Trap(string n) => handler.Get(PK.Of(n)).o as JsFunction;
        public override V Get(PK k, V receiver) { var f = Trap("get"); return f != null ? f.Call(handler, target, KeyV(k), receiver) : target.Get(k, receiver); }
        public override void Set(PK k, V v, V receiver) { var f = Trap("set"); if (f != null) f.Call(handler, target, KeyV(k), v, receiver); else target.Set(k, v, target); }
        public override bool HasProperty(PK k) { var f = Trap("has"); return f != null ? R.T(f.Call(handler, target, KeyV(k))) : target.HasProperty(k); }
        public override bool HasOwn(PK k) { var f = Trap("getOwnPropertyDescriptor"); if (f != null) return !f.Call(handler, target, KeyV(k)).IsUndef; return target.HasOwn(k); }
        public override bool GetOwnSlot(PK k, out V v)
        {
            var f = Trap("getOwnPropertyDescriptor");
            if (f != null) { var d = f.Call(handler, target, KeyV(k)); if (d.IsUndef) { v = default; return false; } v = R.Get(d, K.value); return true; }
            return target.GetOwnSlot(k, out v);
        }
        public override bool Delete(PK k) { var f = Trap("deleteProperty"); return f != null ? R.T(f.Call(handler, target, KeyV(k))) : target.Delete(k); }
        public override List<PK> OwnKeys(bool all)
        {
            var f = Trap("ownKeys"); if (f == null) return target.OwnKeys(all);
            var r = new List<PK>(); foreach (var x in R.Iter(f.Call(handler, target))) r.Add(R.ToKey(x)); return r;
        }
        public override byte OwnFlags(PK k) => 0;
        public override void DefineOwn(PK k, V v, byte fl) { var f = Trap("defineProperty"); if (f != null) { var d = JsObject.New(); d.Set(K.value, v); f.Call(handler, target, KeyV(k), d); } else target.DefineOwn(k, v, fl); }
        static V KeyV(PK k) => k.s.StartsWith("@@sym:") ? default : (V)k.s;
    }
    public sealed class JsPromise : JsObject
    {
        public int state; public V value; // 0 pending 1 fulfilled 2 rejected
        public List<Action> reactions = new List<Action>(); public bool handled;
        public JsPromise() : base(Realm.PromiseProto) { }
    }
    public static partial class Realm
    {
        // ---------------- microtasks ----------------
        public static readonly Queue<Action> Microtasks = new Queue<Action>();
        public static Action<string> UnhandledRejection;
        public static readonly System.Collections.Concurrent.ConcurrentQueue<FinHolder> PendingFin = new System.Collections.Concurrent.ConcurrentQueue<FinHolder>();
        /// run queued FinalizationRegistry cleanup callbacks (host frame loop only, never inside a script turn)
        public static int RunFinalizers(int max = 4096)
        {
            int n = 0;
            while (n < max && PendingFin.TryDequeue(out var h))
            {
                n++;
                try { R.Call(h.reg.cb, V.Undef, h.held); } catch (Exception e) { UnhandledRejection?.Invoke("FinalizationRegistry cleanup: " + e.Message); }
            }
            if (n > 0) RunMicrotasks();
            return n;
        }
        public static void RunMicrotasks() { int n = 0; while (Microtasks.Count > 0 && n++ < 1000000) Microtasks.Dequeue()(); }
        static JsMap TM(V th, bool set) { if (th.o is JsMap m && m.isSet == set) return m; throw R.TypeErr("Method called on incompatible receiver"); }
        static void InitCollections()
        {
            MapProto = new JsObject(ObjectProto); SetProto = new JsObject(ObjectProto); WeakMapProto = new JsObject(ObjectProto); WeakSetProto = new JsObject(ObjectProto);
            Func<V[], bool, JsObject, V> mk = (a, set, proto) =>
            {
                var m = new JsMap(set, proto); var src = A(a, 0);
                if (!src.IsNullish) foreach (var x in R.Iter(src)) { if (set) m.Put(x, x); else m.Put(R.GetI(x, 0), R.GetI(x, 1)); }
                return m;
            };
            var Mc = Ctor("Map", 0, MapProto, null, (f, a, nt) => mk(a, false, MapProto)); Mc.alloc = p => new JsMap(false, p);
            var Sc = Ctor("Set", 0, SetProto, null, (f, a, nt) => mk(a, true, SetProto)); Sc.alloc = p => new JsMap(true, p);
            Def1(MapProto, "get", (th, k) => TM(th, false).GetV(k)); Def2(MapProto, "set", (th, k, v) => { TM(th, false).Put(k, v); return th; });
            Def1(MapProto, "has", (th, k) => TM(th, false).Has(k)); Def1(MapProto, "delete", (th, k) => TM(th, false).Remove(k)); Def0(MapProto, "clear", th => { TM(th, false).Clear(); return default; });
            DefGet(MapProto, "size", th => TM(th, false).Size);
            Def2(MapProto, "forEach", (th, f, t) => { var m = TM(th, false); var fn = CB(f); foreach (var e in m.Entries()) fn.Call(t, e.val, e.key, th); return default; });
            Def0(MapProto, "keys", th => new JsIter(TM(th, false).Keys())); Def0(MapProto, "values", th => new JsIter(TM(th, false).Vals())); Def0(MapProto, "entries", th => new JsIter(TM(th, false).Pairs()));
            MapProto.DefineOwn(K.iterator, MapProto.Get(PK.Of("entries")), JsObject.NONENUM);
            Def1(SetProto, "add", (th, k) => { TM(th, true).Put(k, k); return th; });
            Def1(SetProto, "has", (th, k) => TM(th, true).Has(k)); Def1(SetProto, "delete", (th, k) => TM(th, true).Remove(k)); Def0(SetProto, "clear", th => { TM(th, true).Clear(); return default; });
            DefGet(SetProto, "size", th => TM(th, true).Size);
            Def2(SetProto, "forEach", (th, f, t) => { var m = TM(th, true); var fn = CB(f); foreach (var e in m.Entries()) fn.Call(t, e.key, e.key, th); return default; });
            Def0(SetProto, "values", th => new JsIter(TM(th, true).Keys())); Def0(SetProto, "keys", th => new JsIter(TM(th, true).Keys())); Def0(SetProto, "entries", th => new JsIter(TM(th, true).Pairs()));
            SetProto.DefineOwn(K.iterator, SetProto.Get(PK.Of("values")), JsObject.NONENUM);
            Func<V[], bool, JsObject, V> mkw = (a, set, proto) => { var w = new JsWeak(set, proto); var src = A(a, 0); if (!src.IsNullish) foreach (var x in R.Iter(src)) { if (set) w.t.AddOrUpdate(x.o, new StrongBox<V>(true)); else w.t.AddOrUpdate(R.GetI(x, 0).o, new StrongBox<V>(R.GetI(x, 1))); } return w; };
            Ctor("WeakMap", 0, WeakMapProto, null, (f, a, nt) => mkw(a, false, WeakMapProto)); Ctor("WeakSet", 0, WeakSetProto, null, (f, a, nt) => mkw(a, true, WeakSetProto));
            Func<V, JsWeak> TW = th => th.o as JsWeak ?? throw R.TypeErr("incompatible receiver");
            Func<V, object> WK = k => k.o is JsObject ? k.o : throw R.TypeErr("Invalid value used as weak map key");
            Def1(WeakMapProto, "get", (th, k) => k.o is JsObject && TW(th).t.TryGetValue(k.o, out var b) ? b.Value : default);
            Def2(WeakMapProto, "set", (th, k, v) => { TW(th).t.AddOrUpdate(WK(k), new StrongBox<V>(v)); return th; });
            Def1(WeakMapProto, "has", (th, k) => k.o is JsObject && TW(th).t.TryGetValue(k.o, out _));
            Def1(WeakMapProto, "delete", (th, k) => k.o is JsObject && TW(th).t.Remove(k.o));
            Def1(WeakSetProto, "add", (th, k) => { TW(th).t.AddOrUpdate(WK(k), new StrongBox<V>(true)); return th; });
            Def1(WeakSetProto, "has", (th, k) => k.o is JsObject && TW(th).t.TryGetValue(k.o, out _));
            Def1(WeakSetProto, "delete", (th, k) => k.o is JsObject && TW(th).t.Remove(k.o));
            // FinalizationRegistry (used by the platform layer to free native canvases)
            var FinRegProto = new JsObject(ObjectProto);
            Ctor("FinalizationRegistry", 1, FinRegProto, null, (f, a, nt) => { var cb = A(a, 0); if (!(cb.o is JsFunction)) throw R.TypeErr("FinalizationRegistry: cleanup must be callable"); return new JsFinReg(cb, FinRegProto); });
            Func<V, JsFinReg> TF = th => th.o as JsFinReg ?? throw R.TypeErr("incompatible receiver");
            Def3(FinRegProto, "register", (th, tg, held, tok) =>
            {
                var r = TF(th); if (!(tg.o is JsObject to)) throw R.TypeErr("FinalizationRegistry.register: invalid target");
                if (tg.o == held.o && held.o != null) throw R.TypeErr("target and holdings must not be same");
                if (r.t.TryGetValue(to, out var old)) { old.cancelled = true; GC.SuppressFinalize(old); r.t.Remove(to); }
                r.t.Add(to, new FinHolder(r, held));
                if (tok.o is JsObject) r.tokens.Add((new WeakReference<JsObject>(to), tok));
                return default;
            });
            Def1(FinRegProto, "unregister", (th, tok) =>
            {
                var r = TF(th); if (!(tok.o is JsObject)) throw R.TypeErr("FinalizationRegistry.unregister: invalid token"); bool any = false;
                for (int i = r.tokens.Count - 1; i >= 0; i--)
                {
                    var (wr, tk) = r.tokens[i]; bool alive = wr.TryGetTarget(out var to);
                    if (tk.o == tok.o) { if (alive && r.t.TryGetValue(to, out var h)) { h.cancelled = true; GC.SuppressFinalize(h); r.t.Remove(to); any = true; } r.tokens.RemoveAt(i); }
                    else if (!alive) r.tokens.RemoveAt(i);
                }
                return any;
            });
            // WeakRef (used by the platform layer's media elements)
            var WeakRefProto = new JsObject(ObjectProto);
            Ctor("WeakRef", 1, WeakRefProto, null, (f, a, nt) => { var t = A(a, 0); if (!(t.o is JsObject to)) throw R.TypeErr("WeakRef: target must be an object"); return new JsWeakRef(to, WeakRefProto); });
            Def0(WeakRefProto, "deref", th => { if (!(th.o is JsWeakRef w)) throw R.TypeErr("incompatible receiver"); return w.r.TryGetTarget(out var o) ? (V)o : default; });
        }
        // ---------------- Promise ----------------
        public static void Resolve(JsPromise p, V v)
        {
            if (p.state != 0) return;
            if (v.o == p) { Reject(p, R.TypeErr("Chaining cycle detected for promise").val); return; }
            if (v.o is JsObject o)
            {
                V then; try { then = o.Get(K.then, v); } catch (Exception e) { Reject(p, R.Caught(e)); return; }
                if (then.o is JsFunction tf)
                {
                    bool called = false;
                    Microtasks.Enqueue(() =>
                    {
                        try { tf.Call(v, R.Fn("", 1, (F1)((t, x) => { if (!called) { called = true; p.state = 0; Resolve(p, x); } return default; })), R.Fn("", 1, (F1)((t, x) => { if (!called) { called = true; Reject(p, x); } return default; }))); }
                        catch (Exception e) { if (!called) { called = true; Reject(p, R.Caught(e)); } }
                    });
                    return;
                }
            }
            Settle(p, 1, v);
        }
        public static void Reject(JsPromise p, V v) { if (p.state != 0) return; Settle(p, 2, v); if (!p.handled) Microtasks.Enqueue(() => { if (!p.handled) UnhandledRejection?.Invoke(R.ToStr(R.Get(v.IsNullish ? (V)"undefined" : v, K.stack).IsUndef ? v : R.Get(v, K.stack))); }); }
        static void Settle(JsPromise p, int st, V v) { p.state = st; p.value = v; var rs = p.reactions; p.reactions = null; foreach (var r in rs) Microtasks.Enqueue(r); }
        public static JsPromise Then(JsPromise p, V onF, V onR)
        {
            var np = new JsPromise(); p.handled = true;
            Action react = () =>
            {
                var h = p.state == 1 ? onF.o as JsFunction : onR.o as JsFunction;
                if (h == null) { if (p.state == 1) Resolve(np, p.value); else Reject(np, p.value); return; }
                try { Resolve(np, h.Call(default, p.value)); } catch (Exception e) { Reject(np, R.Caught(e)); }
            };
            if (p.state == 0) p.reactions.Add(react); else Microtasks.Enqueue(react);
            return np;
        }
        public static JsPromise PromiseResolve(V v) { if (v.o is JsPromise pp) return pp; var p = new JsPromise(); Resolve(p, v); return p; }
        static void InitPromise()
        {
            PromiseProto = new JsObject(ObjectProto);
            var Pc = Ctor("Promise", 1, PromiseProto, null, (f, a, nt) =>
            {
                var exec = A(a, 0).o as JsFunction ?? throw R.TypeErr("Promise resolver is not a function");
                var p = new JsPromise();
                try { exec.Call(default, R.Fn("resolve", 1, (F1)((t, x) => { Resolve(p, x); return default; })), R.Fn("reject", 1, (F1)((t, x) => { Reject(p, x); return default; }))); }
                catch (Exception e) { Reject(p, R.Caught(e)); }
                return p;
            });
            Def2(PromiseProto, "then", (th, f, r) => Then(th.o as JsPromise ?? throw R.TypeErr("not a promise"), f, r));
            Def1(PromiseProto, "catch", (th, r) => Then(th.o as JsPromise ?? throw R.TypeErr("not a promise"), default, r));
            Def1(PromiseProto, "finally", (th, f) =>
            {
                var fn = f.o as JsFunction;
                return Then(th.o as JsPromise, fn == null ? default(V) : R.Fn("", 1, (F1)((t, x) => { fn.Call(default); return x; })), fn == null ? default(V) : R.Fn("", 1, (F1)((t, x) => { fn.Call(default); throw new JsThrow(x); })));
            });
            Def1(Pc, "resolve", (th, v) => PromiseResolve(v));
            Def1(Pc, "reject", (th, v) => { var p = new JsPromise(); Reject(p, v); return p; });
            Def1(Pc, "all", (th, it) => All(it, 0)); Def1(Pc, "allSettled", (th, it) => All(it, 1));
            Def1(Pc, "race", (th, it) => { var p = new JsPromise(); foreach (var x in R.Iter(it)) Then(PromiseResolve(x), R.Fn("", 1, (F1)((t, v) => { Resolve(p, v); return default; })), R.Fn("", 1, (F1)((t, v) => { Reject(p, v); return default; }))); return p; });
            Def1(Pc, "any", (th, it) => { var p = new JsPromise(); var l = new List<V>(R.Iter(it)); int left = l.Count; if (left == 0) Reject(p, R.MakeError(ErrorProto, "AggregateError", "All promises were rejected")); foreach (var x in l) Then(PromiseResolve(x), R.Fn("", 1, (F1)((t, v) => { Resolve(p, v); return default; })), R.Fn("", 1, (F1)((t, v) => { if (--left == 0) Reject(p, R.MakeError(ErrorProto, "AggregateError", "All promises were rejected")); return default; }))); return p; });
        }
        static JsPromise All(V it, int mode)
        {
            var p = new JsPromise(); var l = new List<V>(R.Iter(it)); var res = new JsArray(); int left = l.Count;
            for (int i = 0; i < l.Count; i++) res.items.Add(default);
            if (left == 0) { Resolve(p, res); return p; }
            for (int i = 0; i < l.Count; i++)
            {
                int idx = i;
                Then(PromiseResolve(l[i]),
                    R.Fn("", 1, (F1)((t, v) => { if (mode == 1) { var o = JsObject.New(); o.Set(PK.Of("status"), "fulfilled"); o.Set(K.value, v); v = o; } res.items[idx] = v; if (--left == 0) Resolve(p, res); return default; })),
                    R.Fn("", 1, (F1)((t, v) => { if (mode == 1) { var o = JsObject.New(); o.Set(PK.Of("status"), "rejected"); o.Set(PK.Of("reason"), v); res.items[idx] = o; if (--left == 0) Resolve(p, res); } else Reject(p, v); return default; })));
            }
            return p;
        }
        // ---------------- Date ----------------
        public static Func<double> NowMs = () => (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
        static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        static DateTime ToLocal(double t) => TimeZoneInfo.ConvertTimeFromUtc(Epoch.AddMilliseconds(t), TimeZoneInfo.Local);
        static double FromLocal(double y, double mo, double d, double h, double mi, double s, double ms)
        {
            if (double.IsNaN(y + mo + d + h + mi + s + ms)) return double.NaN;
            y += Math.Floor(mo / 12); mo = ((mo % 12) + 12) % 12;
            var dt = new DateTime((int)y, (int)mo + 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddDays(d - 1).AddHours(h).AddMinutes(mi).AddSeconds(s).AddMilliseconds(ms);
            var off = TimeZoneInfo.Local.GetUtcOffset(dt);
            return Math.Floor((dt - off - new DateTime(1970, 1, 1)).TotalMilliseconds);
        }
        static double UTCms(double y, double mo, double d, double h, double mi, double s, double ms)
        {
            if (double.IsNaN(y + mo + d + h + mi + s + ms)) return double.NaN;
            y += Math.Floor(mo / 12); mo = ((mo % 12) + 12) % 12;
            var dt = new DateTime((int)y, (int)mo + 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(d - 1).AddHours(h).AddMinutes(mi).AddSeconds(s).AddMilliseconds(ms);
            return Math.Floor((dt - Epoch).TotalMilliseconds);
        }
        static JsDate TD(V th) => th.o as JsDate ?? throw R.TypeErr("this is not a Date object.");
        static void InitDate()
        {
            DateProto = new JsObject(ObjectProto);
            JsFunction Dc = null; Dc = Ctor("Date", 7, DateProto, (th, a) => DateStr(NowMs()), (f, a, nt) =>
            {
                if (a.Length == 0) return new JsDate(Math.Floor(NowMs()));
                if (a.Length == 1) { var v = a[0]; if (v.o is JsDate dd) return new JsDate(dd.t); var pv = R.ToPrimDefault(v); if (pv.IsStr) return new JsDate(ParseDate(pv.S)); return new JsDate(TimeClip(R.ToNum(pv))); }
                double[] c = { 0, 0, 1, 0, 0, 0, 0 }; for (int i = 0; i < 7 && i < a.Length; i++) c[i] = R.ToNum(a[i]);
                if (c[0] >= 0 && c[0] <= 99 && c[0] == Math.Floor(c[0])) c[0] += 1900;
                return new JsDate(FromLocal(c[0], c[1], c[2], c[3], c[4], c[5], c[6]));
            });
            Dc.alloc = p => new JsDate(double.NaN) { proto = p };
            Dc.superInit = (o, a) => { if (o is JsDate jd) { var r = Dc.nativeCtor(Dc, a, null).o as JsDate; jd.t = r.t; } };
            Def0(Dc, "now", th => Math.Floor(NowMs()));
            DefN(Dc, "UTC", 7, (th, a) => { double[] c = { 0, 0, 1, 0, 0, 0, 0 }; for (int i = 0; i < 7 && i < a.Length; i++) c[i] = R.ToNum(a[i]); if (c[0] >= 0 && c[0] <= 99) c[0] += 1900; return UTCms(c[0], c[1], c[2], c[3], c[4], c[5], c[6]); });
            Def1(Dc, "parse", (th, s) => ParseDate(R.ToStr(s)));
            var P = DateProto;
            Def0(P, "getTime", th => TD(th).t); Def0(P, "valueOf", th => TD(th).t);
            Def1(P, "setTime", (th, v) => TD(th).t = TimeClip(R.ToNum(v)));
            Func<V, Func<DateTime, double>, V> L = (th, f) => { var t = TD(th).t; return double.IsNaN(t) ? double.NaN : f(ToLocal(t)); };
            Func<V, Func<DateTime, double>, V> U = (th, f) => { var t = TD(th).t; return double.IsNaN(t) ? double.NaN : f(Epoch.AddMilliseconds(t)); };
            Def0(P, "getFullYear", th => L(th, d => d.Year)); Def0(P, "getMonth", th => L(th, d => d.Month - 1)); Def0(P, "getDate", th => L(th, d => d.Day)); Def0(P, "getDay", th => L(th, d => (int)d.DayOfWeek));
            Def0(P, "getHours", th => L(th, d => d.Hour)); Def0(P, "getMinutes", th => L(th, d => d.Minute)); Def0(P, "getSeconds", th => L(th, d => d.Second)); Def0(P, "getMilliseconds", th => L(th, d => d.Millisecond));
            Def0(P, "getUTCFullYear", th => U(th, d => d.Year)); Def0(P, "getUTCMonth", th => U(th, d => d.Month - 1)); Def0(P, "getUTCDate", th => U(th, d => d.Day)); Def0(P, "getUTCDay", th => U(th, d => (int)d.DayOfWeek));
            Def0(P, "getUTCHours", th => U(th, d => d.Hour)); Def0(P, "getUTCMinutes", th => U(th, d => d.Minute)); Def0(P, "getUTCSeconds", th => U(th, d => d.Second)); Def0(P, "getUTCMilliseconds", th => U(th, d => d.Millisecond));
            Def0(P, "getTimezoneOffset", th => { var t = TD(th).t; return -TimeZoneInfo.Local.GetUtcOffset(Epoch.AddMilliseconds(t)).TotalMinutes; });
            Func<V, V[], int, bool, V> setp = (th, a, field, utc) =>
            {
                var dt = TD(th); if (double.IsNaN(dt.t) && field != 0) return double.NaN;
                var d = double.IsNaN(dt.t) ? Epoch : (utc ? Epoch.AddMilliseconds(dt.t) : ToLocal(dt.t));
                double[] c = { d.Year, d.Month - 1, d.Day, d.Hour, d.Minute, d.Second, d.Millisecond };
                for (int i = 0; i < a.Length && field + i < 7; i++) c[field + i] = R.ToNum(a[i]);
                if (field == 0 && double.IsNaN(dt.t)) { c[3] = c[4] = c[5] = c[6] = 0; }
                dt.t = utc ? UTCms(c[0], c[1], c[2], c[3], c[4], c[5], c[6]) : FromLocal(c[0], c[1], c[2], c[3], c[4], c[5], c[6]);
                return dt.t;
            };
            string[] names = { "FullYear", "Month", "Date", "Hours", "Minutes", "Seconds", "Milliseconds" };
            for (int i = 0; i < 7; i++) { int f = i; DefN(P, "set" + names[i], 1, (th, a) => setp(th, a, f, false)); DefN(P, "setUTC" + names[i], 1, (th, a) => setp(th, a, f, true)); }
            Def0(P, "toISOString", th => { var t = TD(th).t; if (double.IsNaN(t)) throw R.RangeErr("Invalid time value"); return Epoch.AddMilliseconds(t).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture); });
            Def1(P, "toJSON", (th, k) => double.IsNaN(TD(th).t) ? V.Null : R.CallM(th, PK.Of("toISOString")));
            Def0(P, "toString", th => DateStr(TD(th).t));
            Def0(P, "toDateString", th => { var t = TD(th).t; return double.IsNaN(t) ? "Invalid Date" : ToLocal(t).ToString("ddd MMM dd yyyy", System.Globalization.CultureInfo.InvariantCulture); });
            Def0(P, "toTimeString", th => { var t = TD(th).t; return double.IsNaN(t) ? "Invalid Date" : ToLocal(t).ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture); });
            DefN(P, "toLocaleDateString", 0, (th, a) => { var t = TD(th).t; return double.IsNaN(t) ? "Invalid Date" : ToLocal(t).ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture); });
            DefN(P, "toLocaleTimeString", 0, (th, a) => { var t = TD(th).t; return double.IsNaN(t) ? "Invalid Date" : ToLocal(t).ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture); });
            DefN(P, "toLocaleString", 0, (th, a) => { var t = TD(th).t; return double.IsNaN(t) ? "Invalid Date" : ToLocal(t).ToString("dd.MM.yyyy, HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture); });
        }
        static double TimeClip(double t) => double.IsNaN(t) || Math.Abs(t) > 8.64e15 ? double.NaN : Math.Truncate(t);
        static string DateStr(double t)
        {
            if (double.IsNaN(t)) return "Invalid Date";
            var d = ToLocal(t); var off = TimeZoneInfo.Local.GetUtcOffset(Epoch.AddMilliseconds(t));
            return d.ToString("ddd MMM dd yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) + " GMT" + (off < TimeSpan.Zero ? "-" : "+") + Math.Abs(off.Hours).ToString("00") + Math.Abs(off.Minutes).ToString("00");
        }
        static double ParseDate(string s)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            if (System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d{4}-\d{2}-\d{2}$")) return DateTime.TryParseExact(s, "yyyy-MM-dd", ci, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out var d0) ? (d0 - Epoch).TotalMilliseconds : double.NaN;
            if (DateTimeOffset.TryParse(s, ci, System.Globalization.DateTimeStyles.AssumeLocal, out var d)) return Math.Floor((d.UtcDateTime - Epoch).TotalMilliseconds);
            return double.NaN;
        }
        // ---------------- typed arrays ----------------
        static void InitTyped()
        {
            ArrayBufferProto = new JsObject(ObjectProto);
            var AB = Ctor("ArrayBuffer", 1, ArrayBufferProto, null, (f, a, nt) => new JsArrayBuffer((int)R.ToInteger(A(a, 0))));
            Def1(AB, "isView", (th, v) => v.o is JsTypedArray);
            Def2(ArrayBufferProto, "slice", (th, s, e) => { var b = th.o as JsArrayBuffer; int len = b.data.Length; int x = RelIdx(s, len, 0), y = RelIdx(e, len, len); var r = new JsArrayBuffer(Math.Max(0, y - x)); if (y > x) Buffer.BlockCopy(b.data, x, r.data, 0, y - x); return r; });
            TypedArrayProto = new JsObject(ObjectProto);
            var P = TypedArrayProto;
            Func<V, JsTypedArray> T = th => th.o as JsTypedArray ?? throw R.TypeErr("not a typed array");
            DefGet(P, "buffer", th => T(th).buf); DefGet(P, "byteOffset", th => T(th).off); DefGet(P, "byteLength", th => T(th).len * T(th).bpe);
            Def2(P, "set", (th, src, off) =>
            {
                var t = T(th); int o = (int)R.ToInteger(off);
                if (src.o is JsTypedArray st && st.kind == t.kind) { Buffer.BlockCopy(st.buf.data, st.off, t.buf.data, t.off + o * t.bpe, st.len * st.bpe); return default; }
                if (src.o is JsTypedArray st2) { var tmp = new V[st2.len]; for (int i = 0; i < st2.len; i++) tmp[i] = st2.GetIndex(i); for (int i = 0; i < tmp.Length; i++) t.SetIndex(o + i, tmp[i]); return default; }
                if (src.o is JsArray sa) { if (o + sa.items.Count > t.len) throw R.RangeErr("offset is out of bounds"); for (int i = 0; i < sa.items.Count; i++) t.SetIndex(o + i, sa.At(i)); return default; }
                var so = R.ToObject(src); int n = (int)R.ToInteger(so.Get(K.length)); for (int i = 0; i < n; i++) t.SetIndex(o + i, so.Get(PK.OfIdx(i))); return default;
            });
            Def2(P, "subarray", (th, s, e) => { var t = T(th); int x = RelIdx(s, t.len, 0), y = RelIdx(e, t.len, t.len); return new JsTypedArray(t.kind, t.buf, t.off + x * t.bpe, Math.Max(0, y - x), t.proto); });
            Def2(P, "slice", (th, s, e) => { var t = T(th); int x = RelIdx(s, t.len, 0), y = RelIdx(e, t.len, t.len); int n = Math.Max(0, y - x); var b = new JsArrayBuffer(n * t.bpe); Buffer.BlockCopy(t.buf.data, t.off + x * t.bpe, b.data, 0, n * t.bpe); return new JsTypedArray(t.kind, b, 0, n, t.proto); });
            Def3(P, "fill", (th, v, s, e) => { var t = T(th); int x = RelIdx(s, t.len, 0), y = RelIdx(e, t.len, t.len); for (int i = x; i < y; i++) t.SetIndex(i, v); return th; });
            Def2(P, "forEach", (th, f, tt) => { var t = T(th); var fn = CB(f); for (int i = 0; i < t.len; i++) fn.Call(tt, t.GetIndex(i), i, th); return default; });
            Def2(P, "map", (th, f, tt) => { var t = T(th); var fn = CB(f); var b = new JsArrayBuffer(t.len * t.bpe); var r = new JsTypedArray(t.kind, b, 0, t.len, t.proto); for (int i = 0; i < t.len; i++) r.SetIndex(i, fn.Call(tt, t.GetIndex(i), i, th)); return r; });
            Def2(P, "indexOf", (th, v, f) => { var t = T(th); for (int i = RelIdx(f, t.len, 0); i < t.len; i++) if (R.SEq(t.GetIndex(i), v)) return i; return -1; });
            Def2(P, "includes", (th, v, f) => { var t = T(th); for (int i = RelIdx(f, t.len, 0); i < t.len; i++) if (R.SEq(t.GetIndex(i), v)) return true; return false; });
            Def1(P, "join", (th, sep) => { var t = T(th); var sb = new StringBuilder(); string s = sep.IsUndef ? "," : R.ToStr(sep); for (int i = 0; i < t.len; i++) { if (i > 0) sb.Append(s); sb.Append(R.ToStr(t.GetIndex(i))); } return sb.ToString(); });
            Def2(P, "reduce", (th, f, init) => { var t = T(th); var fn = CB(f); V acc = init; int i = 0; if (acc.IsUndef) { acc = t.GetIndex(0); i = 1; } for (; i < t.len; i++) acc = fn.Call(default, acc, t.GetIndex(i), i, th); return acc; });
            Def1(P, "sort", (th, f) => { var t = T(th); var l = new List<V>(t.Enumerate()); if (f.o is JsFunction) SortList(l, f.o as JsFunction); else l.Sort((a, b) => a.n.CompareTo(b.n)); for (int i = 0; i < l.Count; i++) t.SetIndex(i, l[i]); return th; });
            Def0(P, "values", th => new JsIter(T(th).Enumerate()));
            P.DefineOwn(K.iterator, P.Get(PK.Of("values")), JsObject.NONENUM);
            foreach (TK k in Enum.GetValues(typeof(TK)))
            {
                var kind = k; string nm = k == TK.I8 ? "Int8Array" : k == TK.U8 ? "Uint8Array" : k == TK.U8C ? "Uint8ClampedArray" : k == TK.I16 ? "Int16Array" : k == TK.U16 ? "Uint16Array" : k == TK.I32 ? "Int32Array" : k == TK.U32 ? "Uint32Array" : k == TK.F32 ? "Float32Array" : "Float64Array";
                var proto = new JsObject(TypedArrayProto); TypedProtos[nm] = proto; int bpe = JsTypedArray.Size(k);
                var C = Ctor(nm, 3, proto, null, (f, a, nt) =>
                {
                    var a0 = A(a, 0);
                    if (a0.o is JsArrayBuffer b) { int off = (int)R.ToInteger(A(a, 1)); int len = A(a, 2).IsUndef ? (b.data.Length - off) / bpe : (int)R.ToInteger(a[2]); return new JsTypedArray(kind, b, off, len, proto); }
                    if (a0.o is JsObject src) { var l = src is JsArray sa ? sa.items : new List<V>(src is JsTypedArray || src is JsIterable || src.Get(K.iterator).o is JsFunction ? R.Iter(a0) : ArgList(a0)); var t = new JsTypedArray(kind, new JsArrayBuffer(l.Count * bpe), 0, l.Count, proto); for (int i = 0; i < l.Count; i++) t.SetIndex(i, l[i].IsHole ? default : l[i]); return t; }
                    int n = a0.IsUndef ? 0 : (int)R.ToInteger(a0); return new JsTypedArray(kind, new JsArrayBuffer(n * bpe), 0, n, proto);
                });
                C.DefineOwn(PK.Of("BYTES_PER_ELEMENT"), bpe, 7); proto.DefineOwn(PK.Of("BYTES_PER_ELEMENT"), bpe, 7);
                var Cc = C; Def2(C, "from", (th, src, fn) => { var t = R.New(Cc, R.Arr()); var l = new List<V>(R.Iter(src)); var r = new JsTypedArray(kind, new JsArrayBuffer(l.Count * bpe), 0, l.Count, proto); var f = fn.o as JsFunction; for (int i = 0; i < l.Count; i++) r.SetIndex(i, f != null ? f.Call(default, l[i], i) : l[i]); return r; });
            }
        }
        // ---------------- misc ----------------
        static void InitMisc()
        {
            var PX = Ctor("Proxy", 2, null, null, (f, a, nt) => new JsProxy(A(a, 0).o as JsObject ?? throw R.TypeErr("Cannot create proxy with a non-object as target"), A(a, 1).o as JsObject ?? throw R.TypeErr("Cannot create proxy with a non-object as handler")));
            var Rf = new JsObject(ObjectProto); G("Reflect", Rf);
            Def3(Rf, "get", (th, t, k, r) => (t.o as JsObject ?? throw R.TypeErr("Reflect.get called on non-object")).Get(R.ToKey(k), r.IsUndef ? t : r));
            DefN(Rf, "set", 3, (th, a) => { var t = A(a, 0).o as JsObject ?? throw R.TypeErr("Reflect.set called on non-object"); t.Set(R.ToKey(A(a, 1)), A(a, 2), a.Length > 3 ? a[3] : A(a, 0)); return true; });
            Def2(Rf, "has", (th, t, k) => (t.o as JsObject).HasProperty(R.ToKey(k)));
            Def1(Rf, "ownKeys", (th, t) => { var r = new JsArray(); foreach (var k in (t.o as JsObject).OwnKeys(true)) r.items.Add(k.s); return r; });
            Def2(Rf, "deleteProperty", (th, t, k) => (t.o as JsObject).Delete(R.ToKey(k)));
            Def2(Rf, "getOwnPropertyDescriptor", (th, t, k) => GetDesc(t.o as JsObject, R.ToKey(k)));
            Def3(Rf, "defineProperty", (th, t, k, d) => { DefProp(t.o as JsObject, R.ToKey(k), d); return true; });
            Def1(Rf, "getPrototypeOf", (th, t) => (t.o as JsObject).proto == null ? V.Null : (V)(t.o as JsObject).proto);
            Def3(Rf, "apply", (th, f, t, args) => R.CallA(f, t, ArgList(args)));
            Def2(Rf, "construct", (th, f, args) => R.New(f, ArgList(args)));
            G("encodeURIComponent", R.Fn("encodeURIComponent", 1, (F1)((th, s) => Uri.EscapeDataString(R.ToStr(s)).Replace("%21", "!").Replace("%27", "'").Replace("%28", "(").Replace("%29", ")").Replace("%2A", "*"))));
            G("encodeURI", R.Fn("encodeURI", 1, (F1)((th, s) => Uri.EscapeUriString(R.ToStr(s)))));
            G("decodeURIComponent", R.Fn("decodeURIComponent", 1, (F1)((th, s) => { try { return Uri.UnescapeDataString(R.ToStr(s)); } catch (Exception) { throw new JsThrow(R.MakeError(ErrorProto, "URIError", "URI malformed")); } })));
            G("decodeURI", R.Fn("decodeURI", 1, (F1)((th, s) => Uri.UnescapeDataString(R.ToStr(s)))));
            G("escape", R.Fn("escape", 1, (F1)((th, s) => Uri.EscapeDataString(R.ToStr(s)))));
            G("unescape", R.Fn("unescape", 1, (F1)((th, s) => Uri.UnescapeDataString(R.ToStr(s)))));
            G("eval", R.Fn("eval", 1, (F1)((th, s) => { if (!s.IsStr) return s; if (EvalHook != null) return EvalHook(s.S); throw R.SyntaxErr("eval is not supported in the native build"); })));
        }
        public static Func<string, V> EvalHook;
    }
}
