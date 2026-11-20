using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace WWJS
{
    public class JsObject
    {
        public JsObject proto;
        internal PK[] keys; internal V[] vals; internal byte[] flags; internal int count; Dictionary<PK, int> index;
        internal bool hasIdxKeys;
        public bool extensible = true;
        public const byte NONENUM = 1, READONLY = 2, NONCONFIG = 4;
        public JsObject() { proto = Realm.ObjectProto; }
        public JsObject(JsObject proto) { this.proto = proto; }
        public static JsObject New() => new JsObject(Realm.ObjectProto);
        public virtual string ClassName => "Object";
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected int Find(PK k)
        {
            if (index != null) return index.TryGetValue(k, out int i) ? i : -1;
            var ks = keys; for (int i = 0; i < count; i++) if (ReferenceEquals(ks[i], k)) return i;
            return -1;
        }
        protected int AddSlot(PK k, V v, byte fl)
        {
            if (keys == null) { keys = new PK[4]; vals = new V[4]; flags = new byte[4]; }
            else if (count == keys.Length) { int n = count * 2; Array.Resize(ref keys, n); Array.Resize(ref vals, n); Array.Resize(ref flags, n); }
            keys[count] = k; vals[count] = v; flags[count] = fl;
            if (k.idx >= 0) hasIdxKeys = true;
            if (index != null) index[k] = count; else if (count >= 12) { index = new Dictionary<PK, int>(32); for (int i = 0; i <= count; i++) index[keys[i]] = i; }
            return count++;
        }
        // raw own slot (accessors are returned as Accessor objects)
        public virtual bool GetOwnSlot(PK k, out V v)
        {
            int i = Find(k); if (i < 0) { v = default; return false; }
            v = vals[i]; return true;
        }
        public virtual V Get(PK k, V receiver)
        {
            for (JsObject o = this; o != null; o = o.proto)
            {
                if (o.GetOwnSlot(k, out V v)) { if (v.o is Accessor a) return a.get == null ? default : a.get.Call(receiver); return v; }
            }
            return default;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public V Get(PK k) => Get(k, new V(this, 0));
        public virtual void Set(PK k, V v, V receiver)
        {
            int i = Find(k);
            if (i >= 0)
            {
                var cur = vals[i];
                if (cur.o is Accessor a) { if (a.set != null) a.set.Call(receiver, v); return; }
                if ((flags[i] & READONLY) != 0) return;
                vals[i] = v; return;
            }
            for (JsObject o = proto; o != null; o = o.proto)
            {
                if (o.GetOwnSlot(k, out V pv))
                {
                    if (pv.o is Accessor a) { if (a.set != null) a.set.Call(receiver, v); return; }
                    if (o is JsProxy) { o.Set(k, v, receiver); return; }
                    break;
                }
                if (o is JsProxy px) { px.Set(k, v, receiver); return; }
            }
            if (!extensible) return;
            if (receiver.o is JsObject ro && !ReferenceEquals(ro, this)) { ro.DefineOwn(k, v, 0); return; }
            SetNew(k, v);
        }
        protected virtual void SetNew(PK k, V v) { AddSlot(k, v, 0); }
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public void Set(PK k, V v) => Set(k, v, new V(this, 0));
        public virtual void DefineOwn(PK k, V v, byte fl)
        {
            int i = Find(k);
            if (i >= 0) { vals[i] = v; flags[i] = fl; return; }
            AddSlot(k, v, fl);
        }
        public void DefineAccessor(PK k, JsFunction get, JsFunction set, byte fl)
        {
            int i = Find(k);
            if (i >= 0 && vals[i].o is Accessor a0) { if (get != null) a0.get = get; if (set != null) a0.set = set; flags[i] = fl; return; }
            var a = new Accessor { get = get, set = set };
            if (i >= 0) { vals[i] = new V(a, 0); flags[i] = fl; } else AddSlot(k, new V(a, 0), fl);
        }
        public virtual bool HasOwn(PK k) => GetOwnSlot(k, out _);
        public virtual bool HasProperty(PK k) { for (JsObject o = this; o != null; o = o.proto) { if (o is JsProxy px) return px.HasProperty(k); if (o.HasOwn(k)) return true; } return false; }
        public virtual byte OwnFlags(PK k) { int i = Find(k); return i < 0 ? (byte)0 : flags[i]; }
        public virtual bool Delete(PK k)
        {
            int i = Find(k); if (i < 0) return true;
            if ((flags[i] & NONCONFIG) != 0) return false;
            count--;
            for (int j = i; j < count; j++) { keys[j] = keys[j + 1]; vals[j] = vals[j + 1]; flags[j] = flags[j + 1]; }
            keys[count] = null; vals[count] = default;
            if (index != null) { index.Remove(k); for (int j = i; j < count; j++) index[keys[j]] = j; }
            return true;
        }
        // own string keys in JS order (integer keys ascending first, then insertion order)
        public virtual List<PK> OwnKeys(bool all)
        {
            var r = new List<PK>(count);
            for (int i = 0; i < count; i++) if ((all || (flags[i] & NONENUM) == 0) && !keys[i].s.StartsWith("@@sym:", StringComparison.Ordinal)) r.Add(keys[i]);
            if (hasIdxKeys) SortIdx(r);
            return r;
        }
        public static void SortIdx(List<PK> r)
        {
            var ints = new List<PK>(); var rest = new List<PK>();
            foreach (var k in r) (k.idx >= 0 ? ints : rest).Add(k);
            if (ints.Count == 0) return;
            ints.Sort((a, b) => a.idx.CompareTo(b.idx)); r.Clear(); r.AddRange(ints); r.AddRange(rest);
        }
        public int Count => count;
        public override string ToString() => "[object " + ClassName + "]";
    }

    public class JsArray : JsObject
    {
        public List<V> items;
        public JsArray() : base(Realm.ArrayProto) { items = new List<V>(); }
        public JsArray(int cap) : base(Realm.ArrayProto) { items = new List<V>(cap); }
        public JsArray(List<V> l) : base(Realm.ArrayProto) { items = l; }
        public JsArray(V[] a) : base(Realm.ArrayProto) { items = new List<V>(a); }
        public override string ClassName => "Array";
        public int Length => items.Count;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public V At(int i) { if ((uint)i < (uint)items.Count) { var v = items[i]; return v.o == V.HOLE ? default : v; } return default; }
        public void SetAt(int i, V v)
        {
            if (i < items.Count) { items[i] = v; return; }
            while (items.Count < i) items.Add(V.Hole);
            items.Add(v);
        }
        public void SetLength(int n) { if (n < items.Count) items.RemoveRange(n, items.Count - n); else while (items.Count < n) items.Add(V.Hole); }
        public JsArray Push(V v) { items.Add(v); return this; }
        public override bool GetOwnSlot(PK k, out V v)
        {
            if (k.idx >= 0) { if (k.idx < items.Count && items[k.idx].o != V.HOLE) { v = items[k.idx]; return true; } v = default; return false; }
            if (ReferenceEquals(k, K.length)) { v = items.Count; return true; }
            return base.GetOwnSlot(k, out v);
        }
        public override V Get(PK k, V receiver)
        {
            if (k.idx >= 0) return At(k.idx);
            if (ReferenceEquals(k, K.length)) return items.Count;
            return base.Get(k, receiver);
        }
        public override void Set(PK k, V v, V receiver)
        {
            if (k.idx >= 0) { SetAt(k.idx, v); return; }
            if (ReferenceEquals(k, K.length)) { SetLength((int)R.ToNum(v)); return; }
            base.Set(k, v, receiver);
        }
        public override void DefineOwn(PK k, V v, byte fl) { if (k.idx >= 0) { SetAt(k.idx, v); return; } if (ReferenceEquals(k, K.length)) { SetLength((int)R.ToNum(v)); return; } base.DefineOwn(k, v, fl); }
        public override bool Delete(PK k) { if (k.idx >= 0) { if (k.idx < items.Count) items[k.idx] = V.Hole; return true; } return base.Delete(k); }
        public override byte OwnFlags(PK k) => ReferenceEquals(k, K.length) ? NONENUM : base.OwnFlags(k);
        public override List<PK> OwnKeys(bool all)
        {
            var r = new List<PK>(items.Count + count);
            for (int i = 0; i < items.Count; i++) if (items[i].o != V.HOLE) r.Add(PK.OfIdx(i));
            if (all) r.Add(K.length);
            r.AddRange(base.OwnKeys(all));
            return r;
        }
    }

    public class JsFunction : JsObject
    {
        public F0 f0; public F1 f1; public F2 f2; public F3 f3; public F4 f4; public F5 f5; public F6 f6; public FA fa;
        public int kind; // 0..6 fixed arity, -1 general
        public string name; public int length;
        public bool ctor;            // can be used with new
        public bool isClass;         // class constructor
        public JsFunction parentClass; // for derived classes
        public JsObject homeProto;
        public Func<JsFunction, V[], JsObject, V> nativeCtor; // native construct behaviour (Array, Map, ...)
        public Func<JsObject, JsObject> alloc;      // instance allocator for classes deriving from this native
        public Action<JsObject, V[]> superInit;     // super(...) behaviour when this native is a base class
        bool protoMade;
        public JsFunction(string name, int len) : base(Realm.FunctionProto) { this.name = name ?? ""; length = len; }
        public override string ClassName => "Function";
        public JsObject PrototypeObj { get { var v = Get(K.prototype); return v.o as JsObject; } }
        void EnsureProto()
        {
            if (protoMade || !ctor) return; protoMade = true;
            if (Find(K.prototype) >= 0) return;
            var p = new JsObject(Realm.ObjectProto); p.DefineOwn(K.constructor, this, NONENUM);
            AddSlot(K.prototype, p, NONENUM);
        }
        public override bool GetOwnSlot(PK k, out V v)
        {
            if (ReferenceEquals(k, K.prototype)) EnsureProto();
            else if (ReferenceEquals(k, K.name) && Find(k) < 0) { v = name; return true; }
            else if (ReferenceEquals(k, K.length) && Find(k) < 0) { v = length; return true; }
            return base.GetOwnSlot(k, out v);
        }
        public override void Set(PK k, V v, V receiver) { if (ReferenceEquals(k, K.prototype)) { protoMade = true; } base.Set(k, v, receiver); }
        public override void DefineOwn(PK k, V v, byte fl) { if (ReferenceEquals(k, K.prototype)) protoMade = true; base.DefineOwn(k, v, fl); }
        public override List<PK> OwnKeys(bool all) { if (all) EnsureProto(); return base.OwnKeys(all); }

        public V Call(V th)
        {
            if (kind != 0 && fa != null) return fa(th, R.NoArgs);
            switch (kind)
            {
                case 0: return f0(th); case 1: return f1(th, default); case 2: return f2(th, default, default); case 3: return f3(th, default, default, default);
                case 4: return f4(th, default, default, default, default); case 5: return f5(th, default, default, default, default, default); case 6: return f6(th, default, default, default, default, default, default);
                default: return fa(th, R.NoArgs);
            }
        }
        public V Call(V th, V a)
        {
            if (kind != 1 && fa != null) return fa(th, new[] { a });
            switch (kind)
            {
                case 1: return f1(th, a); case 0: return f0(th); case 2: return f2(th, a, default); case 3: return f3(th, a, default, default);
                case 4: return f4(th, a, default, default, default); case 5: return f5(th, a, default, default, default, default); case 6: return f6(th, a, default, default, default, default, default);
                default: return fa(th, new[] { a });
            }
        }
        public V Call(V th, V a, V b)
        {
            if (kind != 2 && fa != null) return fa(th, new[] { a, b });
            switch (kind)
            {
                case 2: return f2(th, a, b); case 0: return f0(th); case 1: return f1(th, a); case 3: return f3(th, a, b, default);
                case 4: return f4(th, a, b, default, default); case 5: return f5(th, a, b, default, default, default); case 6: return f6(th, a, b, default, default, default, default);
                default: return fa(th, new[] { a, b });
            }
        }
        public V Call(V th, V a, V b, V c)
        {
            if (kind != 3 && fa != null) return fa(th, new[] { a, b, c });
            switch (kind)
            {
                case 3: return f3(th, a, b, c); case 0: return f0(th); case 1: return f1(th, a); case 2: return f2(th, a, b);
                case 4: return f4(th, a, b, c, default); case 5: return f5(th, a, b, c, default, default); case 6: return f6(th, a, b, c, default, default, default);
                default: return fa(th, new[] { a, b, c });
            }
        }
        public V Call(V th, V a, V b, V c, V d)
        {
            if (kind != 4 && fa != null) return fa(th, new[] { a, b, c, d });
            switch (kind)
            {
                case 4: return f4(th, a, b, c, d); case 0: return f0(th); case 1: return f1(th, a); case 2: return f2(th, a, b); case 3: return f3(th, a, b, c);
                case 5: return f5(th, a, b, c, d, default); case 6: return f6(th, a, b, c, d, default, default);
                default: return fa(th, new[] { a, b, c, d });
            }
        }
        public V Call(V th, V a, V b, V c, V d, V e)
        {
            if (kind != 5 && fa != null) return fa(th, new[] { a, b, c, d, e });
            switch (kind)
            {
                case 5: return f5(th, a, b, c, d, e); case 0: return f0(th); case 1: return f1(th, a); case 2: return f2(th, a, b); case 3: return f3(th, a, b, c);
                case 4: return f4(th, a, b, c, d); case 6: return f6(th, a, b, c, d, e, default);
                default: return fa(th, new[] { a, b, c, d, e });
            }
        }
        public V CallA(V th, V[] a)
        {
            V g(int i) => i < a.Length ? a[i] : default;
            if (fa != null && a.Length != kind) return fa(th, a);
            switch (kind)
            {
                case 0: return f0(th); case 1: return f1(th, g(0)); case 2: return f2(th, g(0), g(1)); case 3: return f3(th, g(0), g(1), g(2));
                case 4: return f4(th, g(0), g(1), g(2), g(3)); case 5: return f5(th, g(0), g(1), g(2), g(3), g(4)); case 6: return f6(th, g(0), g(1), g(2), g(3), g(4), g(5));
                default: return fa(th, a);
            }
        }
    }
}
