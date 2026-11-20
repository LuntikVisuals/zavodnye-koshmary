using System;
using System.Collections.Generic;
using System.Text;
namespace WWJS
{
    public static partial class Realm
    {
        static JsArray TA(V th) => th.o as JsArray ?? throw R.TypeErr("Array method called on non-array");
        static JsFunction CB(V f) => f.o as JsFunction ?? throw R.TypeErr(R.ToStr(f) + " is not a function");
        static int RelIdx(V v, int len, int dflt) { if (v.IsUndef) return dflt; double d = R.ToInteger(v); if (d < 0) return (int)Math.Max(0, len + d); return (int)Math.Min(d, len); }
        public static JsFunction ArrayCtor;
        static void InitArray()
        {
            Func<V[], JsObject, JsArray> mk = (a, proto) =>
            {
                var r = new JsArray(); if (proto != null) r.proto = proto;
                if (a.Length == 1 && a[0].IsNum) { double n = a[0].n; if (n < 0 || n != Math.Floor(n) || n > 4294967295) throw R.RangeErr("Invalid array length"); r.SetLength((int)n); }
                else r.items.AddRange(a);
                return r;
            };
            var Ar = ArrayCtor = Ctor("Array", 1, ArrayProto, (th, a) => mk(a, null), (f, a, nt) => mk(a, null));
            Ar.alloc = p => { var r = new JsArray(); r.proto = p; return r; };
            Ar.superInit = (o, a) => { if (o is JsArray r) { if (a.Length == 1 && a[0].IsNum) r.SetLength((int)a[0].n); else r.items.AddRange(a); } };
            Def1(Ar, "isArray", (th, v) => v.o is JsArray);
            DefN(Ar, "of", 0, (th, a) => new JsArray(a));
            Def3(Ar, "from", (th, src, fn, tArg) =>
            {
                var r = new JsArray(); var f = fn.o as JsFunction;
                IEnumerable<V> seq;
                if (src.o is JsObject so && !(so is JsArray) && !(so is JsIterable) && !(so.Get(K.iterator).o is JsFunction)) { int n = (int)R.ToInteger(so.Get(K.length)); var l = new List<V>(n); for (int i = 0; i < n; i++) l.Add(so.Get(PK.OfIdx(i))); seq = l; }
                else if (src.IsNullish) throw R.TypeErr("Array.from requires an array-like object");
                else seq = R.Iter(src);
                int k = 0; foreach (var x in seq) { r.items.Add(f != null ? f.Call(tArg, x, k) : x); k++; }
                return r;
            });
            var P = ArrayProto;
            Def1(P, "push", (th, v) => { var r = TA(th); r.items.Add(v); return r.items.Count; }).fa = (th, a) => { var r = TA(th); r.items.AddRange(a); return r.items.Count; };
            Def0(P, "pop", th => { var r = TA(th); int n = r.items.Count; if (n == 0) return default; var v = r.At(n - 1); r.items.RemoveAt(n - 1); return v; });
            Def0(P, "shift", th => { var r = TA(th); if (r.items.Count == 0) return default; var v = r.At(0); r.items.RemoveAt(0); return v; });
            DefN(P, "unshift", 1, (th, a) => { var r = TA(th); r.items.InsertRange(0, a); return r.items.Count; });
            DefN(P, "splice", 2, (th, a) =>
            {
                var r = TA(th); int len = r.items.Count; int start = RelIdx(A(a, 0), len, 0);
                int del = a.Length == 0 ? 0 : a.Length == 1 ? len - start : (int)Math.Min(Math.Max(R.ToInteger(a[1]), 0), len - start);
                var removed = new JsArray(r.items.GetRange(start, del)); r.items.RemoveRange(start, del);
                if (a.Length > 2) { var ins = new V[a.Length - 2]; Array.Copy(a, 2, ins, 0, ins.Length); r.items.InsertRange(start, ins); }
                return removed;
            });
            Def2(P, "slice", (th, s, e) => { if (th.o is JsArray r) { int len = r.items.Count; int a0 = RelIdx(s, len, 0), b0 = RelIdx(e, len, len); return b0 > a0 ? new JsArray(r.items.GetRange(a0, b0 - a0)) : new JsArray(); } return GenericSlice(th, s, e); });
            DefN(P, "concat", 1, (th, a) => { var r = new JsArray(new List<V>(TA(th).items)); foreach (var x in a) { if (x.o is JsArray xa) r.items.AddRange(xa.items); else r.items.Add(x); } return r; });
            Def1(P, "join", (th, sep) => { var r = TA(th); string s = sep.IsUndef ? "," : R.ToStr(sep); var sb = new StringBuilder(); for (int i = 0; i < r.items.Count; i++) { if (i > 0) sb.Append(s); var v = r.At(i); if (!v.IsNullish) sb.Append(R.ToStr(v)); } return sb.ToString(); });
            Def0(P, "toString", th => th.o is JsArray ? R.CallM(th, PK.Of("join")) : (V)"[object Object]");
            Def2(P, "indexOf", (th, v, from) => { var r = TA(th); int len = r.items.Count; int i0 = RelIdx(from, len, 0); for (int i = i0; i < len; i++) { var x = r.items[i]; if (!x.IsHole && R.SEq(x, v)) return i; } return -1; });
            Def2(P, "lastIndexOf", (th, v, from) => { var r = TA(th); int len = r.items.Count; int i0 = from.IsUndef ? len - 1 : (int)Math.Min(R.ToInteger(from) < 0 ? len + R.ToInteger(from) : R.ToInteger(from), len - 1); for (int i = i0; i >= 0; i--) { var x = r.items[i]; if (!x.IsHole && R.SEq(x, v)) return i; } return -1; });
            Def2(P, "includes", (th, v, from) => { var r = TA(th); int len = r.items.Count; int i0 = RelIdx(from, len, 0); for (int i = i0; i < len; i++) { var x = r.At(i); if (v.IsNum && x.IsNum ? (x.n == v.n || (double.IsNaN(x.n) && double.IsNaN(v.n))) : R.SEq(x, v)) return true; } return false; });
            Def2(P, "find", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { var x = r.At(i); if (R.T(fn.Call(t, x, i, th))) return x; } return default; });
            Def2(P, "findIndex", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { if (R.T(fn.Call(t, r.At(i), i, th))) return i; } return -1; });
            Def2(P, "findLast", (th, f, t) => { var r = TA(th); var fn = CB(f); for (int i = r.items.Count - 1; i >= 0; i--) { var x = r.At(i); if (R.T(fn.Call(t, x, i, th))) return x; } return default; });
            Def2(P, "findLastIndex", (th, f, t) => { var r = TA(th); var fn = CB(f); for (int i = r.items.Count - 1; i >= 0; i--) { if (R.T(fn.Call(t, r.At(i), i, th))) return i; } return -1; });
            Def2(P, "filter", (th, f, t) => { var r = TA(th); var fn = CB(f); var o = new JsArray(); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; if (R.T(fn.Call(t, x, i, th))) o.items.Add(x); } return o; });
            Def2(P, "map", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; var o = new JsArray(len); for (int i = 0; i < len; i++) { if (i >= r.items.Count) { o.items.Add(V.Hole); continue; } var x = r.items[i]; if (x.IsHole) { o.items.Add(V.Hole); continue; } o.items.Add(fn.Call(t, x, i, th)); } return o; });
            Def2(P, "forEach", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; fn.Call(t, x, i, th); } return default; });
            Def2(P, "some", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; if (R.T(fn.Call(t, x, i, th))) return true; } return false; });
            Def2(P, "every", (th, f, t) => { var r = TA(th); var fn = CB(f); int len = r.items.Count; for (int i = 0; i < len && i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; if (!R.T(fn.Call(t, x, i, th))) return false; } return true; });
            DefN(P, "reduce", 1, (th, a) =>
            {
                var r = TA(th); var fn = CB(A(a, 0)); int len = r.items.Count, i = 0; V acc;
                if (a.Length > 1) acc = a[1]; else { while (i < len && r.items[i].IsHole) i++; if (i >= len) throw R.TypeErr("Reduce of empty array with no initial value"); acc = r.items[i++]; }
                for (; i < len && i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; acc = fn.Call(default, acc, x, i, th); }
                return acc;
            });
            DefN(P, "reduceRight", 1, (th, a) =>
            {
                var r = TA(th); var fn = CB(A(a, 0)); int i = r.items.Count - 1; V acc;
                if (a.Length > 1) acc = a[1]; else { while (i >= 0 && r.items[i].IsHole) i--; if (i < 0) throw R.TypeErr("Reduce of empty array with no initial value"); acc = r.items[i--]; }
                for (; i >= 0; i--) { if (i >= r.items.Count) continue; var x = r.items[i]; if (x.IsHole) continue; acc = fn.Call(default, acc, x, i, th); }
                return acc;
            });
            Def1(P, "sort", (th, f) => { var r = TA(th); SortList(r.items, f.o as JsFunction); return th; });
            Def0(P, "reverse", th => { TA(th).items.Reverse(); return th; });
            Def3(P, "fill", (th, v, s, e) => { var r = TA(th); int len = r.items.Count; int a0 = RelIdx(s, len, 0), b0 = RelIdx(e, len, len); for (int i = a0; i < b0; i++) r.items[i] = v; return th; });
            Def1(P, "flat", (th, d) => { var o = new JsArray(); Flat(TA(th), o, d.IsUndef ? 1 : (int)R.ToInteger(d)); return o; });
            Def2(P, "flatMap", (th, f, t) => { var r = TA(th); var fn = CB(f); var o = new JsArray(); for (int i = 0; i < r.items.Count; i++) { var x = r.items[i]; if (x.IsHole) continue; var y = fn.Call(t, x, i, th); if (y.o is JsArray ya) o.items.AddRange(ya.items); else o.items.Add(y); } return o; });
            Def1(P, "at", (th, i) => { var r = TA(th); int n = (int)R.ToInteger(i); if (n < 0) n += r.items.Count; return r.At(n); });
            Def0(P, "keys", th => new JsIter(KeysOf(TA(th))));
            Def0(P, "values", th => new JsIter(R.Iter(th)));
            Def0(P, "entries", th => new JsIter(EntriesOf(TA(th))));
            P.DefineOwn(K.iterator, P.Get(PK.Of("values")), JsObject.NONENUM);
        }
        static V GenericSlice(V th, V s, V e) { var o = R.ToObject(th); int len = (int)R.ToInteger(o.Get(K.length)); int a0 = RelIdx(s, len, 0), b0 = RelIdx(e, len, len); var r = new JsArray(); for (int i = a0; i < b0; i++) r.items.Add(o.Get(PK.OfIdx(i))); return r; }
        static IEnumerable<V> KeysOf(JsArray a) { for (int i = 0; i < a.items.Count; i++) yield return i; }
        static IEnumerable<V> EntriesOf(JsArray a) { for (int i = 0; i < a.items.Count; i++) yield return R.Arr(i, a.At(i)); }
        static void Flat(JsArray src, JsArray dst, int depth) { foreach (var x in src.items) { if (x.IsHole) continue; if (depth > 0 && x.o is JsArray xa) Flat(xa, dst, depth - 1); else dst.items.Add(x); } }
        // stable merge sort with JS semantics (undefined last, holes removed to the end)
        public static void SortList(List<V> items, JsFunction cmp)
        {
            var vals = new List<V>(items.Count); int undef = 0, holes = 0;
            foreach (var x in items) { if (x.IsHole) holes++; else if (x.IsUndef) undef++; else vals.Add(x); }
            var arr = vals.ToArray(); var tmp = new V[arr.Length];
            Comparison<V> c;
            if (cmp != null) c = (a, b) => { double d = R.ToNum(cmp.Call(default, a, b)); return d < 0 ? -1 : d > 0 ? 1 : 0; };
            else
            {
                var strs = new Dictionary<int, string>();
                c = (a, b) => string.CompareOrdinal(a.o is string sa ? sa : R.ToStr(a), b.o is string sb ? sb : R.ToStr(b));
            }
            if (arr.Length < 64) V8SmallSort(arr, c); else MergeSort(arr, tmp, 0, arr.Length, c);
            items.Clear(); items.AddRange(arr); for (int i = 0; i < undef; i++) items.Add(default); for (int i = 0; i < holes; i++) items.Add(V.Hole);
        }
        // V8 TimSort behaviour for short arrays (single run + binary insertion sort): identical results even for
        // inconsistent comparators such as random shuffles
        static void V8SmallSort(V[] a, Comparison<V> c)
        {
            int n = a.Length; if (n < 2) return;
            int run = 2; var prev = a[1]; bool desc = c(a[1], a[0]) < 0;
            for (int i = 2; i < n; i++) { var cur = a[i]; int o = c(cur, prev); if (desc ? o >= 0 : o < 0) break; prev = cur; run++; }
            if (desc) Array.Reverse(a, 0, run);
            for (int start = run; start < n; start++)
            {
                var pivot = a[start]; int left = 0, right = start;
                while (left < right) { int mid = left + ((right - left) >> 1); if (c(pivot, a[mid]) < 0) right = mid; else left = mid + 1; }
                for (int p = start; p > left; p--) a[p] = a[p - 1];
                a[left] = pivot;
            }
        }
        static void MergeSort(V[] a, V[] t, int lo, int hi, Comparison<V> c)
        {
            int n = hi - lo; if (n < 2) return;
            if (n <= 10) { for (int i = lo + 1; i < hi; i++) { var x = a[i]; int j = i - 1; while (j >= lo && c(a[j], x) > 0) { a[j + 1] = a[j]; j--; } a[j + 1] = x; } return; }
            int mid = lo + n / 2; MergeSort(a, t, lo, mid, c); MergeSort(a, t, mid, hi, c);
            if (c(a[mid - 1], a[mid]) <= 0) return;
            int p = lo, q = mid, k = lo;
            while (p < mid && q < hi) t[k++] = c(a[q], a[p]) < 0 ? a[q++] : a[p++];
            while (p < mid) t[k++] = a[p++]; while (q < hi) t[k++] = a[q++];
            Array.Copy(t, lo, a, lo, n);
        }
    }
}
