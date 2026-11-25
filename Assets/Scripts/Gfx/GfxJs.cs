// WW engine graphics: read-only access to the game state published by zz_gfx.js (window.__gfx).
using System;
using System.Collections.Generic;
using WWJS;
namespace WW.Gfx
{
    public static class GfxJs
    {
        static readonly Dictionary<string, PK> keys = new Dictionary<string, PK>();
        static PK K(string k) { if (!keys.TryGetValue(k, out var p)) keys[k] = p = PK.Of(k); return p; }
        public static V Global(string n) => Realm.Global.Get(K(n));
        public static V Get(V o, string k) => o.IsObj ? R.Get(o, K(k)) : default;
        public static double Num(V o, string k) { var v = Get(o, k); return v.IsUndef ? 0 : R.ToNum(v); }
        public static bool Bool(V o, string k) => R.T(Get(o, k));
        public static string Str(V o, string k) { var v = Get(o, k); return v.IsUndef ? "" : R.ToStr(v); }
        public static int[] Ints(V arr)
        {
            if (arr.o is JsTypedArray ta) { var r = new int[ta.len]; for (int i = 0; i < ta.len; i++) r[i] = (int)R.ToNum(ta.GetIndex(i)); return r; }
            if (arr.o is JsArray a) { var r = new int[a.Length]; for (int i = 0; i < a.Length; i++) r[i] = (int)R.ToNum(a.At(i)); return r; }
            return new int[0];
        }
        public static double[] Nums(V arr)
        {
            if (arr.o is JsArray a) { var r = new double[a.Length]; for (int i = 0; i < a.Length; i++) r[i] = R.ToNum(a.At(i)); return r; }
            return new double[0];
        }
        public static string[] Strs(V arr)
        {
            if (arr.o is JsArray a) { var r = new string[a.Length]; for (int i = 0; i < a.Length; i++) r[i] = R.ToStr(a.At(i)); return r; }
            return new string[0];
        }
        // copies the Float64Array packet (first n values) into dst
        public static int Packet(V arr, int n, ref double[] dst)
        {
            if (!(arr.o is JsTypedArray ta)) return 0;
            n = Math.Min(n, ta.len); if (dst == null || dst.Length < n) dst = new double[Math.Max(n, 4096) * 2];
            Buffer.BlockCopy(ta.buf.data, ta.off, dst, 0, n * 8); return n;
        }
        public static byte[] Bytes(V arr, ref byte[] dst)
        {
            if (!(arr.o is JsTypedArray ta) || ta.bpe != 1) return null;
            if (dst == null || dst.Length != ta.len) dst = new byte[ta.len];
            Buffer.BlockCopy(ta.buf.data, ta.off, dst, 0, ta.len); return dst;
        }
        public static V Call(string fn, params V[] a) { try { return R.CallA(Global(fn), V.Undef, a); } finally { Realm.RunMicrotasks(); } }
    }
}
