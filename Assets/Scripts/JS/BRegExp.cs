using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
namespace WWJS
{
    public sealed class JsRegExp : JsObject
    {
        public readonly string source, flagStr; public readonly bool global, ignoreCase, multiline, sticky, dotAll, unicode;
        public Regex rx, rxAt; // rxAt: anchored at start position (\G)
        static readonly Dictionary<string, Regex[]> cache = new Dictionary<string, Regex[]>();
        public override string ClassName => "RegExp";
        public JsRegExp(string src, string flags) : base(Realm.RegExpProto)
        {
            source = src; flagStr = flags;
            global = flags.Contains("g"); ignoreCase = flags.Contains("i"); multiline = flags.Contains("m"); sticky = flags.Contains("y"); dotAll = flags.Contains("s"); unicode = flags.Contains("u");
            var key = flags + "/" + src;
            Regex[] pair;
            lock (cache)
            {
                if (!cache.TryGetValue(key, out pair))
                {
                    var opt = RegexOptions.CultureInvariant; if (ignoreCase) opt |= RegexOptions.IgnoreCase; if (multiline) opt |= RegexOptions.Multiline;
                    string net;
                    try { net = Translate(src, dotAll, multiline, flags.IndexOf('u') >= 0); } catch (Exception e) { throw R.SyntaxErr("Invalid regular expression: /" + src + "/: " + e.Message); }
                    try { pair = new[] { new Regex(net, opt), new Regex("\\G(?:" + net + ")", opt) }; }
                    catch (ArgumentException e) { throw R.SyntaxErr("Invalid regular expression: /" + src + "/: " + e.Message); }
                    cache[key] = pair;
                }
            }
            rx = pair[0]; rxAt = pair[1];
            DefineOwn(K.lastIndex, 0, NONENUM);
        }
        public static JsRegExp Make(string src, string flags) => new JsRegExp(src, flags);
        public int LastIndex { get => (int)R.ToInteger(Get(K.lastIndex)); set => Set(K.lastIndex, value); }
        static string Translate(string s, bool dotAll, bool multiline, bool uni = false)
        {
            var sb = new StringBuilder(); bool inCls = false; int n = s.Length;
            for (int i = 0; i < n; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < n)
                {
                    char d = s[i + 1]; i++;
                    switch (d)
                    {
                        case 'd': sb.Append(inCls ? "0-9" : "[0-9]"); break;
                        case 'D': sb.Append(inCls ? "\\D" : "[^0-9]"); break;
                        case 'w': sb.Append(inCls ? "a-zA-Z0-9_" : "[a-zA-Z0-9_]"); break;
                        case 'W': sb.Append(inCls ? "\\W" : "[^a-zA-Z0-9_]"); break;
                        case 'u':
                            if (i + 1 < n && s[i + 1] == '{') { int e = s.IndexOf('}', i); int cp = Convert.ToInt32(s.Substring(i + 2, e - i - 2), 16); var str = char.ConvertFromUtf32(cp); foreach (var ch in str) sb.Append("\\u").Append(((int)ch).ToString("X4")); i = e; }
                            else sb.Append("\\u");
                            break;
                        case '/': sb.Append('/'); break;
                        case '-': sb.Append("\\-"); break;
                        default: sb.Append('\\').Append(d); break;
                    }
                    continue;
                }
                if (inCls) { if (c == ']') inCls = false; if (c == '[') { sb.Append("\\["); continue; } sb.Append(c); continue; }
                if (c == '[')
                {
                    if (i + 2 < n + 1 && i + 1 < n && s[i + 1] == ']') { sb.Append("(?!)"); i++; continue; }
                    if (i + 2 < n && s[i + 1] == '^' && s[i + 2] == ']') { sb.Append("[\\s\\S]"); i += 2; continue; }
                    inCls = true; sb.Append('[');
                    if (i + 1 < n && s[i + 1] == '^') { sb.Append('^'); i++; }
                    if (i + 1 < n && s[i + 1] == ']') { sb.Append("\\]"); i++; }
                    continue;
                }
                if (c == '.' && uni) { sb.Append(dotAll ? "(?:[\\uD800-\\uDBFF][\\uDC00-\\uDFFF]|[\\s\\S])" : "(?:[\\uD800-\\uDBFF][\\uDC00-\\uDFFF]|[^\\n\\r\\u2028\\u2029])"); continue; }
                if (c == '.' && !dotAll) { sb.Append("[^\\n\\r\\u2028\\u2029]"); continue; }
                if (c == '$' && !multiline) { sb.Append("(?!\\n)$"); continue; }
                if (c == '(' && i + 2 < n && s[i + 1] == '?' && s[i + 2] == '<' && i + 3 < n && s[i + 3] != '=' && s[i + 3] != '!') { sb.Append("(?<"); i += 2; continue; }
                sb.Append(c);
            }
            return sb.ToString();
        }
        // RegExpBuiltinExec
        public Match ExecRaw(string s)
        {
            int li = (global || sticky) ? LastIndex : 0;
            if (li > s.Length) { if (global || sticky) LastIndex = 0; return null; }
            Match m = sticky ? rxAt.Match(s, li) : rx.Match(s, li);
            if (!m.Success) { if (global || sticky) LastIndex = 0; return null; }
            if (global || sticky) LastIndex = m.Index + m.Length;
            return m;
        }
        public JsArray MatchToArr(Match m, string s)
        {
            var a = new JsArray(); int gc = m.Groups.Count;
            var names = rx.GetGroupNames(); var nums = rx.GetGroupNumbers();
            // JS group order = .NET numbered order for unnamed; named groups get numbers after unnamed in .NET, so map by position in pattern
            foreach (var g in OrderedGroups(m)) a.items.Add(g.Success ? (V)g.Value : default);
            a.DefineOwn(K.index, m.Index, 0); a.DefineOwn(K.input, s, 0);
            bool hasNamed = false; foreach (var nm in names) if (!int.TryParse(nm, out _)) hasNamed = true;
            if (hasNamed) { var go = JsObject.New(); foreach (var nm in names) if (!int.TryParse(nm, out _)) { var g = m.Groups[nm]; go.Set(PK.Of(nm), g.Success ? (V)g.Value : default); } a.DefineOwn(K.groups, go, 0); }
            else a.DefineOwn(K.groups, default, 0);
            return a;
        }
        List<Group> OrderedGroups(Match m)
        {
            var l = new List<Group>(); foreach (Group g in m.Groups) l.Add(g);
            if (l.Count > 1) { var first = l[0]; l.RemoveAt(0); l.Sort((x, y) => GroupPos(x).CompareTo(GroupPos(y))); l.Insert(0, first); }
            return l;
        }
        Dictionary<string, int> gpos;
        int GroupPos(Group g)
        {
            if (gpos == null)
            {
                gpos = new Dictionary<string, int>(); int idx = 0; bool cls = false; var src = source;
                var nameAt = new List<string>();
                for (int i = 0; i < src.Length; i++)
                {
                    char c = src[i]; if (c == '\\') { i++; continue; }
                    if (cls) { if (c == ']') cls = false; continue; }
                    if (c == '[') { cls = true; continue; }
                    if (c == '(') { if (i + 1 < src.Length && src[i + 1] == '?') { if (i + 2 < src.Length && src[i + 2] == '<' && i + 3 < src.Length && src[i + 3] != '=' && src[i + 3] != '!') { int e = src.IndexOf('>', i); nameAt.Add(src.Substring(i + 3, e - i - 3)); } } else nameAt.Add(null); }
                }
                int un = 0; for (int i = 0; i < nameAt.Count; i++) { var key = nameAt[i] ?? (++un).ToString(); gpos[key] = i; }
            }
            return gpos.TryGetValue(g.Name, out int p) ? p : 999;
        }
        public V Exec(string s) { var m = ExecRaw(s); return m == null ? V.Null : (V)MatchToArr(m, s); }
        public V Match(string s)
        {
            if (!global) return Exec(s);
            LastIndex = 0; var a = new JsArray();
            foreach (System.Text.RegularExpressions.Match m in rx.Matches(s)) a.items.Add(m.Value);
            LastIndex = 0;
            return a.items.Count == 0 ? V.Null : (V)a;
        }
        public IEnumerable<V> MatchAll(string s) { foreach (System.Text.RegularExpressions.Match m in rx.Matches(s, Math.Min(LastIndex, s.Length))) yield return MatchToArr(m, s); }
        public V Replace(string s, V rep)
        {
            var fn = rep.o as JsFunction; string rs = fn == null ? R.ToStr(rep) : null;
            var sb = new StringBuilder(); int p = 0;
            int start = global ? 0 : (sticky ? LastIndex : 0);
            if (global) LastIndex = 0;
            var ms = new List<Match>();
            if (global) { foreach (System.Text.RegularExpressions.Match m in rx.Matches(s)) ms.Add(m); }
            else { var m = ExecRaw(s); if (m != null) ms.Add(m); }
            foreach (var m in ms)
            {
                sb.Append(s, p, m.Index - p);
                var groups = OrderedGroups(m);
                if (fn != null)
                {
                    var args = new List<V> { m.Value };
                    for (int i = 1; i < groups.Count; i++) args.Add(groups[i].Success ? (V)groups[i].Value : default);
                    args.Add(m.Index); args.Add(s);
                    sb.Append(R.ToStr(fn.CallA(default, args.ToArray())));
                }
                else Expand(sb, rs, s, m.Index, m.Value, groups, m);
                p = m.Index + m.Length;
            }
            sb.Append(s, p, s.Length - p);
            return sb.ToString();
        }
        public static void Expand(StringBuilder sb, string rs, string s, int pos, string matched, List<Group> groups, Match m)
        {
            if (rs.IndexOf('$') < 0) { sb.Append(rs); return; }
            for (int i = 0; i < rs.Length; i++)
            {
                char c = rs[i];
                if (c != '$' || i + 1 >= rs.Length) { sb.Append(c); continue; }
                char d = rs[i + 1];
                if (d == '$') { sb.Append('$'); i++; }
                else if (d == '&') { sb.Append(matched); i++; }
                else if (d == '`') { sb.Append(s, 0, pos); i++; }
                else if (d == '\'') { int e = pos + matched.Length; if (e < s.Length) sb.Append(s, e, s.Length - e); i++; }
                else if (d >= '0' && d <= '9' && groups != null)
                {
                    int gcount = groups.Count - 1; int num = d - '0'; int used = 1;
                    if (i + 2 < rs.Length && rs[i + 2] >= '0' && rs[i + 2] <= '9') { int two = num * 10 + (rs[i + 2] - '0'); if (two >= 1 && two <= gcount) { num = two; used = 2; } }
                    if (num >= 1 && num <= gcount) { var g = groups[num]; if (g.Success) sb.Append(g.Value); i += used; }
                    else sb.Append('$');
                }
                else if (d == '<' && m != null) { int e = rs.IndexOf('>', i); if (e < 0) { sb.Append('$'); continue; } var nm = rs.Substring(i + 2, e - i - 2); var g = m.Groups[nm]; if (g.Success) sb.Append(g.Value); i = e; }
                else sb.Append('$');
            }
        }
        public V Split(string s, uint limit)
        {
            var a = new JsArray();
            if (s.Length == 0) { var m0 = rxAt.Match(s, 0); if (!m0.Success) a.items.Add(s); return a; }
            int p = 0, q = 0;
            while (q < s.Length)
            {
                var m = rxAt.Match(s, q);
                if (!m.Success) { q++; continue; }
                int e = m.Index + m.Length;
                if (e == p || m.Length == 0 && e >= s.Length) { q++; continue; }
                if (m.Length == 0 && q == p) { q++; continue; }
                a.items.Add(s.Substring(p, q - p)); if (a.items.Count >= limit) return a;
                var gs = OrderedGroups(m); for (int i = 1; i < gs.Count; i++) { a.items.Add(gs[i].Success ? (V)gs[i].Value : default); if (a.items.Count >= limit) return a; }
                p = e; q = p;
            }
            a.items.Add(s.Substring(p));
            return a;
        }
        public override bool GetOwnSlot(PK k, out V v)
        {
            switch (k.s)
            {
                case "source": v = source; return true; case "flags": v = flagStr; return true; case "global": v = global; return true;
                case "ignoreCase": v = ignoreCase; return true; case "multiline": v = multiline; return true; case "sticky": v = sticky; return true;
            }
            return base.GetOwnSlot(k, out v);
        }
    }
    public static partial class Realm
    {
        static void InitRegExp()
        {
            RegExpProto = new JsObject(ObjectProto);
            Func<V[], V> mk = a => { if (A(a, 0).o is JsRegExp r0) return new JsRegExp(r0.source, a.Length > 1 && !a[1].IsUndef ? R.ToStr(a[1]) : r0.flagStr); return new JsRegExp(A(a, 0).IsUndef ? "(?:)" : R.ToStr(A(a, 0)), a.Length > 1 && !a[1].IsUndef ? R.ToStr(a[1]) : ""); };
            Ctor("RegExp", 2, RegExpProto, (th, a) => mk(a), (f, a, nt) => mk(a));
            Def1(RegExpProto, "test", (th, s) => { var r = th.o as JsRegExp ?? throw R.TypeErr("not a RegExp"); return r.ExecRaw(R.ToStr(s)) != null; });
            Def1(RegExpProto, "exec", (th, s) => { var r = th.o as JsRegExp ?? throw R.TypeErr("not a RegExp"); return r.Exec(R.ToStr(s)); });
            Def0(RegExpProto, "toString", th => { var r = th.o as JsRegExp; return r == null ? "/(?:)/" : "/" + r.source + "/" + r.flagStr; });
        }
    }
}
