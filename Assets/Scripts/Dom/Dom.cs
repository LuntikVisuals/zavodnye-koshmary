// Minimal DOM model so the original screen code (m_screens.js, j_ui.js, …) runs unchanged in C#.
// The tree is rendered by DomView (UI Toolkit) with the original CSS from a.html converted by tools/css2uss.py.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
namespace WW
{
    public struct SV
    {
        public string s;
        public static implicit operator SV(string v) => new SV { s = v };
        public static implicit operator SV(float v) => new SV { s = TX.fstr(v) };
        public static implicit operator SV(int v) => new SV { s = v.ToString(CultureInfo.InvariantCulture) };
        public static implicit operator string(SV v) => v.s ?? "";
        public override string ToString() => s ?? "";
    }
    public class Style
    {
        public readonly Dictionary<string, string> p = new Dictionary<string, string>();
        public El owner;
        SV G(string k) => p.TryGetValue(k, out var v) ? v : "";
        void Set(string k, SV v) { if (string.IsNullOrEmpty(v.s)) p.Remove(k); else p[k] = v.s; owner?.Dirty(); }
        public SV color { get => G("color"); set => Set("color", value); }
        public SV filter { get => G("filter"); set => Set("filter", value); }
        public SV flex { get => G("flex"); set => Set("flex", value); }
        public SV fontSize { get => G("font-size"); set => Set("font-size", value); }
        public SV gridColumn { get => G("grid-column"); set => Set("grid-column", value); }
        public SV height { get => G("height"); set => Set("height", value); }
        public SV width { get => G("width"); set => Set("width", value); }
        public SV justifyContent { get => G("justify-content"); set => Set("justify-content", value); }
        public SV left { get => G("left"); set => Set("left", value); }
        public SV top { get => G("top"); set => Set("top", value); }
        public SV marginTop { get => G("margin-top"); set => Set("margin-top", value); }
        public SV minWidth { get => G("min-width"); set => Set("min-width", value); }
        public SV opacity { get => G("opacity"); set => Set("opacity", value); }
        public SV pointerEvents { get => G("pointer-events"); set => Set("pointer-events", value); }
        public SV textAlign { get => G("text-align"); set => Set("text-align", value); }
        public SV textShadow { get => G("text-shadow"); set => Set("text-shadow", value); }
        public SV transform { get => G("transform"); set => Set("transform", value); }
        public SV transition { get => G("transition"); set => Set("transition", value); }
        public SV zIndex { get => G("z-index"); set => Set("z-index", value); }
        public SV display { get => G("display"); set => Set("display", value); }
        public SV background { get => G("background"); set => Set("background", value); }
        public SV cssText { get => string.Join(";", p.Select(kv => kv.Key + ":" + kv.Value)); set { p.Clear(); foreach (var d in ((string)value).Split(';')) { int i = d.IndexOf(':'); if (i > 0) p[d.Substring(0, i).Trim()] = d.Substring(i + 1).Trim(); } owner?.Dirty(); } }
        public void setProperty(string k, SV v) => Set(k, v);
    }
    public class ClassList
    {
        public El e; public ClassList(El e) { this.e = e; }
        List<string> L => e.cls;
        public void add(params string[] c) { foreach (var x in c) if (!L.Contains(x)) L.Add(x); e.Dirty(); }
        public void remove(params string[] c) { foreach (var x in c) L.Remove(x); e.Dirty(); }
        public bool contains(string c) => L.Contains(c);
        public bool toggle(string c) { if (L.Contains(c)) { L.Remove(c); e.Dirty(); return false; } L.Add(c); e.Dirty(); return true; }
        public bool toggle(string c, bool on) { if (on) add(c); else remove(c); return on; }
        public bool toggle(string c, object on) => toggle(c, TX.jt(on));
    }
    public class Rect2 { public float left, top, width, height, right, bottom, x, y; }
    public class Touch { public float clientX, clientY, pageX, pageY; public int identifier; }
    public class Ev
    {
        public string type, key, code; public El target, currentTarget; public float clientX, clientY, pageX, pageY, deltaY; public int pointerId, button;
        public List<Touch> touches = new List<Touch>(), changedTouches = new List<Touch>(); public bool defaultPrevented, stopped, repeat;
        public void preventDefault() => defaultPrevented = true; public void stopPropagation() => stopped = true;
    }
    public class El
    {
        public string tagName, id = ""; public List<string> cls = new List<string>(); public Style style; public ClassList classList;
        public List<El> children = new List<El>(); public El parentNode; string _text; public Dictionary<string, string> attrs = new Dictionary<string, string>();
        public Dictionary<string, string> dataset = new Dictionary<string, string>();
        public Action<Ev> onclick, onpointerdown, onpointerup, onpointermove, oninput, onchange, onkeydown;
        public readonly List<(string type, Action<Ev> fn)> listeners = new List<(string, Action<Ev>)>();
        public string value = ""; public bool disabled, @checked, hidden; public float scrollTop, scrollLeft;
        public float width = 300, height = 150; public Cv ctx2d; public int version; public object view;
        public El(string tag) { tagName = tag.ToUpperInvariant(); style = new Style { owner = this }; classList = new ClassList(this); }
        public void Dirty() { version++; Dom.dirty = true; }
        public string className { get => string.Join(" ", cls); set { cls = (value ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList(); Dirty(); } }
        public El parentElement => parentNode;
        public El firstChild => children.Count > 0 ? children[0] : null; public El lastChild => children.Count > 0 ? children[children.Count - 1] : null;
        public El firstElementChild => firstChild;
        public string textContent { get => tagName == "#TEXT" ? _text : string.Concat(children.Select(c => c.textContent)) ; set { children.Clear(); if (!string.IsNullOrEmpty(value)) Add(new El("#text") { _text = value }); Dirty(); } }
        public string innerText { get => textContent; set => textContent = value; }
        public string nodeText => _text;
        public string innerHTML { get => string.Concat(children.Select(c => c.outerHTML)); set { children.Clear(); foreach (var c in Html.Parse(value ?? "")) Add(c); Dirty(); } }
        public string outerHTML => tagName == "#TEXT" ? Html.Esc(_text) : "<" + tagName.ToLowerInvariant() + (cls.Count > 0 ? " class=\"" + className + "\"" : "") + ">" + innerHTML + "</" + tagName.ToLowerInvariant() + ">";
        void Add(El c) { c.parentNode?.children.Remove(c); c.parentNode = this; children.Add(c); }
        public El appendChild(El c) { Add(c); Dirty(); return c; }
        public void append(params object[] xs) { foreach (var x in xs) { if (x is El e) Add(e); else Add(new El("#text") { _text = TX.jstr(x) }); } Dirty(); }
        public void prepend(El c) { c.parentNode?.children.Remove(c); c.parentNode = this; children.Insert(0, c); Dirty(); }
        public El insertBefore(El c, El before) { c.parentNode?.children.Remove(c); c.parentNode = this; int i = before == null ? -1 : children.IndexOf(before); if (i < 0) children.Add(c); else children.Insert(i, c); Dirty(); return c; }
        public El removeChild(El c) { children.Remove(c); c.parentNode = null; Dirty(); return c; }
        public void remove() { parentNode?.removeChild(this); }
        public bool contains(El e) { for (var x = e; x != null; x = x.parentNode) if (x == this) return true; return false; }
        public void setAttribute(string k, object v) { var s = TX.jstr(v); if (k == "class") className = s; else if (k == "id") id = s; else if (k == "style") style.cssText = s; else attrs[k] = s; Dirty(); }
        public string getAttribute(string k) => attrs.TryGetValue(k, out var v) ? v : null;
        public void removeAttribute(string k) { attrs.Remove(k); Dirty(); }
        public void addEventListener(string t, Action<Ev> f, object opt = null) => listeners.Add((t, f));
        public void addEventListener(string t, Action f, object opt = null) => listeners.Add((t, _ => f()));
        public void removeEventListener(string t, Action<Ev> f, object opt = null) => listeners.RemoveAll(l => l.type == t && l.fn == f);
        public void Fire(string type, Ev e) { e.type = type; if (e.target == null) e.target = this; for (var x = this; x != null && !e.stopped; x = x.parentNode) { e.currentTarget = x; x.FireOwn(type, e); } }
        void FireOwn(string type, Ev e) { if (disabled && (type == "click" || type.StartsWith("pointer"))) return; Action<Ev> h = type == "click" ? onclick : type == "pointerdown" ? onpointerdown : type == "pointerup" ? onpointerup : type == "pointermove" ? onpointermove : type == "input" ? oninput : type == "change" ? onchange : type == "keydown" ? onkeydown : null; try { h?.Invoke(e); foreach (var l in listeners.ToArray()) if (l.type == type) l.fn(e); } catch (Exception ex) { Debug.LogException(ex); } }
        public void click() => Fire("click", new Ev());
        public void focus() { } public void blur() { } public void scrollIntoView(object o = null) { } public void scrollTo(object a, object b = null) { }
        public void setPointerCapture(int id) { } public void releasePointerCapture(int id) { }
        public Rect2 rect = new Rect2(); public Rect2 getBoundingClientRect() => rect;
        public float offsetWidth => rect.width; public float offsetHeight => rect.height; public float clientWidth => rect.width; public float clientHeight => rect.height; public float scrollHeight => rect.height;
        public Cv getContext(string kind) { if (ctx2d == null) ctx2d = new Cv { canvasEl = this }; return ctx2d; }
        public El querySelector(string sel) => Dom.Query(this, sel).FirstOrDefault();
        public List<El> querySelectorAll(string sel) => Dom.Query(this, sel).ToList();
        public El closest(string sel) { for (var x = this; x != null; x = x.parentNode) if (Dom.Match(x, sel)) return x; return null; }
        public bool matches(string sel) => Dom.Match(this, sel);
        public IEnumerable<El> Desc() { foreach (var c in children) { yield return c; foreach (var d in c.Desc()) yield return d; } }
    }
    public static class Dom
    {
        public static bool dirty = true;
        public static El body = new El("body"), documentElement = new El("html");
        public static readonly Dictionary<string, El> byId = new Dictionary<string, El>();
        public static El ById(string id) { if (byId.TryGetValue(id, out var e) && e.id == id) return e; e = body.Desc().FirstOrDefault(x => x.id == id); if (e != null) byId[id] = e; return e; }
        // simple selectors: "#id", ".a.b", "tag", "tag.cls", descendant "a b", ",", "[data-x]" (enough for the original code)
        public static IEnumerable<El> Query(El root, string sel)
        {
            foreach (var alt in sel.Split(','))
            {
                var parts = alt.Trim().Split(new[] { ' ', '>' }, StringSplitOptions.RemoveEmptyEntries);
                IEnumerable<El> cur = new[] { root };
                foreach (var p in parts) cur = cur.SelectMany(c => c.Desc().Where(d => Match(d, p))).Distinct().ToList();
                foreach (var e in cur) yield return e;
            }
        }
        public static bool Match(El e, string s)
        {
            if (e.tagName == "#TEXT") return false; s = s.Trim(); if (s.Contains(' ')) return Query(Dom.body, s).Contains(e);
            int i = 0; string tag = ""; while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '-' || s[i] == '*')) tag += s[i++];
            if (tag != "" && tag != "*" && !e.tagName.Equals(tag, StringComparison.OrdinalIgnoreCase)) return false;
            while (i < s.Length)
            {
                char k = s[i++]; string n = ""; if (k == '[') { int j = s.IndexOf(']', i); n = s.Substring(i, j - i); i = j + 1; var kv = n.Split('='); var an = kv[0]; if (an.StartsWith("data-")) { if (!e.dataset.ContainsKey(an.Substring(5))) return false; } else if (!e.attrs.ContainsKey(an)) return false; continue; }
                while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '-' || s[i] == '_')) n += s[i++];
                if (k == '#' && e.id != n) return false; if (k == '.' && !e.cls.Contains(n)) return false;
            }
            return true;
        }
    }
    public static class Html
    {
        public static string Esc(string s) => (s ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        static string Unesc(string s) => s.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&#39;", "'").Replace("&nbsp;", "\u00a0").Replace("&amp;", "&");
        static readonly HashSet<string> VOID = new HashSet<string> { "br", "img", "input", "hr", "meta", "link" };
        public static List<El> Parse(string h)
        {
            var root = new El("root"); var cur = root; int i = 0;
            while (i < h.Length)
            {
                if (h[i] == '<')
                {
                    if (i + 1 < h.Length && h[i + 1] == '/') { int j = h.IndexOf('>', i); if (j < 0) break; if (cur.parentNode != null) cur = cur.parentNode; i = j + 1; continue; }
                    if (h.Substring(i).StartsWith("<!--")) { int j = h.IndexOf("-->", i); i = j < 0 ? h.Length : j + 3; continue; }
                    int e = i + 1; bool q = false; char qc = '"'; while (e < h.Length && (q || h[e] != '>')) { if (h[e] == '"' || h[e] == '\'') { if (!q) { q = true; qc = h[e]; } else if (h[e] == qc) q = false; } e++; }
                    string inner = h.Substring(i + 1, e - i - 1); bool selfClose = inner.EndsWith("/"); if (selfClose) inner = inner.Substring(0, inner.Length - 1);
                    int sp = 0; while (sp < inner.Length && !char.IsWhiteSpace(inner[sp])) sp++;
                    var tag = inner.Substring(0, sp).ToLowerInvariant(); var el = new El(tag);
                    int a = sp; while (a < inner.Length)
                    {
                        while (a < inner.Length && char.IsWhiteSpace(inner[a])) a++; int ns = a; while (a < inner.Length && inner[a] != '=' && !char.IsWhiteSpace(inner[a])) a++; var an = inner.Substring(ns, a - ns); if (an == "") break;
                        string av = ""; if (a < inner.Length && inner[a] == '=') { a++; if (a < inner.Length && (inner[a] == '"' || inner[a] == '\'')) { char c = inner[a++]; int vs = a; while (a < inner.Length && inner[a] != c) a++; av = inner.Substring(vs, a - vs); a++; } else { int vs = a; while (a < inner.Length && !char.IsWhiteSpace(inner[a])) a++; av = inner.Substring(vs, a - vs); } }
                        av = Unesc(av); if (an.StartsWith("data-")) el.dataset[an.Substring(5)] = av; else el.setAttribute(an, av);
                    }
                    cur.appendChild(el); if (!selfClose && !VOID.Contains(tag)) cur = el; i = e + 1; continue;
                }
                int t = h.IndexOf('<', i); if (t < 0) t = h.Length; var txt = Unesc(h.Substring(i, t - i)); if (txt.Length > 0) cur.append(txt); i = t;
            }
            var l = root.children.ToList(); foreach (var c in l) c.parentNode = null; return l;
        }
    }
    public static class document
    {
        public static El body => Dom.body; public static El documentElement => Dom.documentElement;
        public static bool hidden; public static string visibilityState = "visible"; public static El fullscreenElement; public static El activeElement;
        public static El getElementById(string id) => Dom.ById(id);
        public static El createElement(string tag) => new El(tag);
        public static El querySelector(string s) => Dom.body.querySelector(s);
        public static List<El> querySelectorAll(string s) => Dom.body.querySelectorAll(s);
        public static void addEventListener(string t, Action<Ev> f, object o = null) => Dom.body.addEventListener(t, f, o);
        public static void addEventListener(string t, Action f, object o = null) => Dom.body.addEventListener(t, f, o);
    }
    public static class localStorage
    {
        public static string getItem(string k) => PlayerPrefs.HasKey(k) ? PlayerPrefs.GetString(k) : null;
        public static void setItem(string k, object v) { PlayerPrefs.SetString(k, TX.jstr(v)); PlayerPrefs.Save(); }
        public static void removeItem(string k) { PlayerPrefs.DeleteKey(k); PlayerPrefs.Save(); }
    }
    public class JDate
    {
        public DateTime d; // local time like the JS Date
        public JDate() { d = DateTime.Now; }
        public JDate(double ms) { d = DateTimeOffset.FromUnixTimeMilliseconds((long)ms).LocalDateTime; }
        public JDate(float y, float mo, float day = 1, float h = 0, float mi = 0, float s = 0, float ms = 0) { d = new DateTime((int)y, 1, 1).AddMonths((int)mo).AddDays(day - 1).AddHours(h).AddMinutes(mi).AddSeconds(s).AddMilliseconds(ms); }
        public float getFullYear() => d.Year; public float getMonth() => d.Month - 1; public float getDate() => d.Day; public float getDay() => (int)d.DayOfWeek;
        public float getHours() => d.Hour; public float getMinutes() => d.Minute; public float getSeconds() => d.Second;
        public double getTime() => new DateTimeOffset(d).ToUnixTimeMilliseconds();
        public void setHours(float h, float m = 0, float s = 0, float ms = 0) { d = d.Date.AddHours(h).AddMinutes(m).AddSeconds(s).AddMilliseconds(ms); }
        public void setDate(float day) { d = new DateTime(d.Year, d.Month, 1, d.Hour, d.Minute, d.Second).AddDays(day - 1); }
        public static double now() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        public static double UTC(float y, float mo, float day = 1, float h = 0, float mi = 0, float s = 0, float ms = 0) => new DateTimeOffset(new DateTime((int)y, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths((int)mo).AddDays(day - 1).AddHours(h).AddMinutes(mi).AddSeconds(s).AddMilliseconds(ms)).ToUnixTimeMilliseconds();
    }
}
