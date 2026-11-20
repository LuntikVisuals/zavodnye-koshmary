// WW native runtime: JS value model (generated game code is C#, this gives it exact JS semantics).
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace WWJS
{
    public sealed class Tag { public readonly string name; public Tag(string n) { name = n; } public override string ToString() => name; }
    public readonly struct V : IEquatable<V>
    {
        public readonly object o; public readonly double n;
        public static readonly Tag NUM = new Tag("num"), NUL = new Tag("null"), TRUE = new Tag("true"), FALSE = new Tag("false"), HOLE = new Tag("hole");
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public V(object o, double n) { this.o = o; this.n = n; }
        public static readonly V Undef = default, Null = new V(NUL, 0), True = new V(TRUE, 1), False = new V(FALSE, 0), Hole = new V(HOLE, 0), NaN = new V(NUM, double.NaN), Zero = new V(NUM, 0);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static V Num(double d) => new V(NUM, d);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static V Bool(bool b) => b ? True : False;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(double d) => new V(NUM, d);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(int d) => new V(NUM, d);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(bool b) => b ? True : False;
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(string s) => s == null ? Null : new V(s, 0);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public static implicit operator V(JsObject j) => j == null ? Null : new V(j, 0);
        public bool IsNum { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => o == NUM; }
        public bool IsUndef { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => o == null; }
        public bool IsNull { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => o == NUL; }
        public bool IsNullish { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => o == null || o == NUL; }
        public bool IsBool => o == TRUE || o == FALSE;
        public bool IsStr => o is string;
        public bool IsObj => o is JsObject;
        public bool IsHole => o == HOLE;
        public string S => o as string;
        public JsObject Obj => o as JsObject;
        public JsFunction Fn => o as JsFunction;
        // SameValueZero (Map/Set keys)
        public bool Equals(V b)
        {
            if (o == NUM) return b.o == NUM && (n == b.n || (double.IsNaN(n) && double.IsNaN(b.n)));
            if (o is string s) return b.o is string t && s == t;
            return ReferenceEquals(o, b.o);
        }
        public override bool Equals(object x) => x is V v && Equals(v);
        public override int GetHashCode() { if (o == NUM) return n == 0 ? 0 : n.GetHashCode(); if (o == null) return 1; return o.GetHashCode(); }
        public override string ToString() => R.ToStr(this);
    }
    public sealed class Cell { public V v; public bool exists; public readonly string name; public Cell(string n) { name = n; } }
    public delegate V F0(V th);
    public delegate V F1(V th, V a);
    public delegate V F2(V th, V a, V b);
    public delegate V F3(V th, V a, V b, V c);
    public delegate V F4(V th, V a, V b, V c, V d);
    public delegate V F5(V th, V a, V b, V c, V d, V e);
    public delegate V F6(V th, V a, V b, V c, V d, V e, V f);
    public delegate V FA(V th, V[] args);
    public class JsThrow : Exception
    {
        public readonly V val;
        public JsThrow(V v) : base("JS exception") { val = v; }
        public override string Message { get { try { var o = val.Obj; if (o != null) { var st = o.Get(PK.Of("stack"), val); if (st.IsStr) return st.S; return R.ToStr(o.Get(PK.Of("name"), val)) + ": " + R.ToStr(o.Get(PK.Of("message"), val)); } return R.ToStr(val); } catch { return "JS exception"; } } }
    }
    // interned property key
    public sealed class PK
    {
        public readonly string s; public readonly int idx; // idx>=0 when canonical array index
        static readonly Dictionary<string, PK> tab = new Dictionary<string, PK>(4096);
        static readonly PK[] small = new PK[1024];
        PK(string s, int idx) { this.s = s; this.idx = idx; }
        public static PK Of(string s)
        {
            lock (tab)
            {
                if (tab.TryGetValue(s, out var k)) return k;
                k = new PK(s, IndexOf(s)); tab[s] = k; return k;
            }
        }
        public static PK OfIdx(int i) { if (i >= 0 && i < 1024) { var k = small[i]; if (k != null) return k; k = Of(i.ToString(System.Globalization.CultureInfo.InvariantCulture)); small[i] = k; return k; } return Of(i.ToString(System.Globalization.CultureInfo.InvariantCulture)); }
        static int IndexOf(string s)
        {
            if (s.Length == 0 || s.Length > 9) return -1;
            if (s[0] == '0') return s.Length == 1 ? 0 : -1;
            int v = 0; foreach (char c in s) { if (c < '0' || c > '9') return -1; v = v * 10 + (c - '0'); }
            return v;
        }
        public override string ToString() => s;
    }
    public sealed class JsSymbol { public readonly string desc; public readonly PK key; static int seq; public JsSymbol(string d) { desc = d; key = PK.Of("@@sym:" + d + ":" + (++seq)); }
        public JsSymbol(string d, PK k) { desc = d; key = k; } public override string ToString() => "Symbol(" + desc + ")"; }
    public sealed class Accessor { public JsFunction get, set; }
}
