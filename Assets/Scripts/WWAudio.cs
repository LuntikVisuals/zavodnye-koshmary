// Windup Wonderland (Unity): native implementation of the WebAudio subset + media elements the game uses.
// Main thread enqueues commands; the audio thread (OnAudioFilterRead) renders the node graph in 128-frame blocks.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace WW
{
    public static class WWAudio
    {
        public static int Rate = 48000;
        const int B = 128;
        static long blocks;           // rendered blocks
        public static volatile bool Running = true;
        static volatile bool ctxRunning = true;
        public static double Time => blocksPub * (double)B / Rate;
        static long blocksPub;
        static readonly ConcurrentQueue<Action> q = new ConcurrentQueue<Action>();
        static readonly Dictionary<int, Node> nodes = new Dictionary<int, Node>();
        static readonly Dictionary<int, float[][]> buffers = new Dictionary<int, float[][]>();
        static readonly ConcurrentDictionary<int, Media> media = new ConcurrentDictionary<int, Media>();
        static readonly ConcurrentQueue<int> ended = new ConcurrentQueue<int>();
        static readonly ConcurrentQueue<string> mediaEvents = new ConcurrentQueue<string>();
        public static Func<string, byte[]> Loader;
        public static float Master = 1f;

        // ------------ params ------------
        sealed class Ev { public int k; public double v, t, tc; }
        sealed class Param
        {
            public double value; public List<Ev> ev = new List<Ev>(); public List<Node> inputs = new List<Node>();
            public double At(double t)
            {
                if (ev.Count == 0) return value;
                double pv = value, pt = 0;
                for (int i = 0; i < ev.Count; i++)
                {
                    var e = ev[i];
                    if (e.k == 1 || e.k == 2)
                    {
                        if (t < e.t) { if (t < pt) return pv; double f = (t - pt) / Math.Max(1e-9, e.t - pt); if (e.k == 1) return pv + (e.v - pv) * f; if (pv <= 0 || e.v <= 0) return pv; return pv * Math.Pow(e.v / pv, f); }
                        pv = e.v; pt = e.t; continue;
                    }
                    if (e.t > t) return pv;
                    if (e.k == 0) { pv = e.v; pt = e.t; }
                    else if (e.k == 3)
                    {
                        Ev nx = i + 1 < ev.Count ? ev[i + 1] : null; double end = nx != null && nx.t <= t ? nx.t : t;
                        double vv = e.v + (pv - e.v) * Math.Exp(-(end - e.t) / Math.Max(1e-6, e.tc));
                        if (nx != null && nx.t <= t) { pv = vv; pt = nx.t; continue; }
                        return vv;
                    }
                }
                return pv;
            }
            public void Ins(Ev e)
            {
                int i = ev.Count; while (i > 0 && ev[i - 1].t > e.t) i--; ev.Insert(i, e);
                if (ev.Count > 48)
                { // collapse elapsed history
                    double now = blocks * (double)B / Rate; int k = 0; while (k < ev.Count - 2 && ev[k + 1].t <= now) k++;
                    if (k > 0) { double b = At(ev[k].t); double t0 = ev[k].t; ev.RemoveRange(0, k); ev[0] = new Ev { k = 0, v = b, t = t0 }; }
                }
            }
            public void Fill(double t0, float[] o)
            {
                double a = At(t0), b = At(t0 + (double)B / Rate);
                if (a == b) { for (int i = 0; i < B; i++) o[i] = (float)a; }
                else for (int i = 0; i < B; i++) o[i] = (float)(a + (b - a) * i / B);
                foreach (var n in inputs) { var s = n.Pull(); for (int i = 0; i < B; i++) o[i] += s[0][i]; }
            }
        }

        // ------------ nodes ------------
        abstract class Node
        {
            public int id; public List<Node> inputs = new List<Node>(); public long stamp = -1;
            public bool jsDead; public long idleSince = -1; // jsDead: the JS AudioNode object was garbage-collected (FinalizationRegistry)
            public float[][] outb = { new float[B], new float[B] };
            public Dictionary<string, Param> prms = new Dictionary<string, Param>();
            public Param P(string n, double d) { if (!prms.TryGetValue(n, out var p)) { p = new Param { value = d }; prms[n] = p; } return p; }
            public float[][] Pull() { if (stamp == blocks) return outb; stamp = blocks; Process(); return outb; }
            protected void Mix(float[][] dst)
            {
                Array.Clear(dst[0], 0, B); Array.Clear(dst[1], 0, B);
                for (int k = 0; k < inputs.Count; k++) { var s = inputs[k].Pull(); for (int i = 0; i < B; i++) { dst[0][i] += s[0][i]; dst[1][i] += s[1][i]; } }
            }
            public abstract void Process();
            public virtual void Prop(string k, object v) { }
            public virtual bool Done => false;
        }
        static readonly float[] tmp = new float[B], tmp2 = new float[B];
        static double T0 => blocks * (double)B / Rate;

        sealed class Dest : Node { public override void Process() { Mix(outb); } }
        sealed class Gain : Node
        {
            public Gain() { P("gain", 1); }
            float[] g = new float[B];
            public override void Process() { Mix(outb); prms["gain"].Fill(T0, g); for (int i = 0; i < B; i++) { outb[0][i] *= g[i]; outb[1][i] *= g[i]; } }
        }
        abstract class Source : Node
        {
            public long startS = long.MaxValue, stopS = long.MaxValue; public bool started, finished;
            public override bool Done => finished;
            public void Finish() { if (!finished) { finished = true; ended.Enqueue(id); } }
        }
        sealed class Osc : Source
        {
            public string type = "sine"; double ph; float[] f = new float[B], d = new float[B];
            public Osc() { P("frequency", 440); P("detune", 0); }
            public override void Prop(string k, object v) { if (k == "type") type = (string)v; }
            public override void Process()
            {
                Array.Clear(outb[0], 0, B); Array.Clear(outb[1], 0, B);
                if (!started || finished) return;
                long bs = blocks * B; if (bs + B <= startS) return;
                prms["frequency"].Fill(T0, f); prms["detune"].Fill(T0, d);
                for (int i = 0; i < B; i++)
                {
                    long sIdx = bs + i; if (sIdx < startS) continue; if (sIdx >= stopS) { Finish(); break; }
                    double fr = f[i] * Math.Pow(2, d[i] / 1200.0); double inc = fr / Rate; double p = ph; float v;
                    switch (type)
                    {
                        case "square": v = p < 0.5 ? 1f : -1f; v += (float)(Blep(p, inc) - Blep((p + 0.5) % 1.0, inc)); break;
                        case "sawtooth": v = (float)(2 * p - 1); v -= (float)Blep(p, inc); break;
                        case "triangle": v = (float)(p < 0.5 ? 4 * p - 1 : 3 - 4 * p); break;
                        default: v = (float)Math.Sin(2 * Math.PI * p); break;
                    }
                    outb[0][i] = v; outb[1][i] = v; ph = p + inc; ph -= Math.Floor(ph);
                }
            }
            static double Blep(double t, double dt) { dt = Math.Abs(dt); if (dt <= 0) return 0; if (t < dt) { t /= dt; return t + t - t * t - 1; } if (t > 1 - dt) { t = (t - 1) / dt; return t * t + t + t + 1; } return 0; }
        }
        sealed class BufSrc : Source
        {
            public int buf; public bool loop; public double loopStart, loopEnd, offset, dur = -1; double pos = -1; float[] rate = new float[B];
            public BufSrc() { P("playbackRate", 1); P("detune", 0); }
            public override void Prop(string k, object v) { if (k == "loop") loop = (bool)v; else if (k == "buffer") buf = Convert.ToInt32(v); else if (k == "loopRange") { var a = (List<object>)v; loopStart = Convert.ToDouble(a[0]); loopEnd = Convert.ToDouble(a[1]); } }
            public override void Process()
            {
                Array.Clear(outb[0], 0, B); Array.Clear(outb[1], 0, B);
                if (!started || finished) return;
                if (!buffers.TryGetValue(buf, out var data) || data.Length == 0) { if (blocks * B >= startS) Finish(); return; }
                long bs = blocks * B; if (bs + B <= startS) return;
                prms["playbackRate"].Fill(T0, rate);
                int len = data[0].Length; var L = data[0]; var R = data.Length > 1 ? data[1] : data[0];
                double ratio = bufRate.TryGetValue(buf, out var br) ? br / Rate : 1;
                if (pos < 0) pos = offset * (bufRate.TryGetValue(buf, out var br2) ? br2 : Rate);
                double le = loopEnd > 0 && loopEnd > loopStart ? loopEnd * Rate * ratio : len, lsS = loopStart * Rate * ratio;
                for (int i = 0; i < B; i++)
                {
                    long sIdx = bs + i; if (sIdx < startS) continue; if (sIdx >= stopS) { Finish(); break; }
                    if (dur >= 0 && (sIdx - startS) >= dur * Rate) { Finish(); break; }
                    if (loop) { if (pos >= le) pos = lsS + (pos - le) % Math.Max(1, le - lsS); }
                    else if (pos >= len) { Finish(); break; }
                    int ip = (int)pos; double fr = pos - ip; int ip2 = ip + 1 < len ? ip + 1 : (loop ? 0 : ip);
                    outb[0][i] = (float)(L[ip] + (L[ip2] - L[ip]) * fr); outb[1][i] = (float)(R[ip] + (R[ip2] - R[ip]) * fr);
                    pos += rate[i] * ratio;
                }
            }
        }
        static readonly Dictionary<int, double> bufRate = new Dictionary<int, double>();
        sealed class Biquad : Node
        {
            public string type = "lowpass"; double x1L, x2L, y1L, y2L, x1R, x2R, y1R, y2R;
            public Biquad() { P("frequency", 350); P("Q", 1); P("gain", 0); P("detune", 0); }
            public override void Prop(string k, object v) { if (k == "type") type = (string)v; }
            public override void Process()
            {
                Mix(outb);
                double f = prms["frequency"].At(T0) * Math.Pow(2, prms["detune"].At(T0) / 1200), Q = prms["Q"].At(T0), G = prms["gain"].At(T0);
                f = Math.Max(1, Math.Min(Rate / 2.0 - 1, f));
                double w0 = 2 * Math.PI * f / Rate, cw = Math.Cos(w0), sw = Math.Sin(w0), A = Math.Pow(10, G / 40);
                double b0, b1, b2, a0, a1, a2;
                switch (type)
                {
                    case "highpass": { double qd = Math.Pow(10, Q / 20); double al = sw / (2 * qd); b0 = (1 + cw) / 2; b1 = -(1 + cw); b2 = (1 + cw) / 2; a0 = 1 + al; a1 = -2 * cw; a2 = 1 - al; break; }
                    case "bandpass": { double al = sw / (2 * Math.Max(1e-4, Q)); b0 = al; b1 = 0; b2 = -al; a0 = 1 + al; a1 = -2 * cw; a2 = 1 - al; break; }
                    case "notch": { double al = sw / (2 * Math.Max(1e-4, Q)); b0 = 1; b1 = -2 * cw; b2 = 1; a0 = 1 + al; a1 = -2 * cw; a2 = 1 - al; break; }
                    case "allpass": { double al = sw / (2 * Math.Max(1e-4, Q)); b0 = 1 - al; b1 = -2 * cw; b2 = 1 + al; a0 = 1 + al; a1 = -2 * cw; a2 = 1 - al; break; }
                    case "peaking": { double al = sw / (2 * Math.Max(1e-4, Q)); b0 = 1 + al * A; b1 = -2 * cw; b2 = 1 - al * A; a0 = 1 + al / A; a1 = -2 * cw; a2 = 1 - al / A; break; }
                    case "lowshelf": { double al = sw / 2 * Math.Sqrt(2); double sa = 2 * Math.Sqrt(A) * al; b0 = A * ((A + 1) - (A - 1) * cw + sa); b1 = 2 * A * ((A - 1) - (A + 1) * cw); b2 = A * ((A + 1) - (A - 1) * cw - sa); a0 = (A + 1) + (A - 1) * cw + sa; a1 = -2 * ((A - 1) + (A + 1) * cw); a2 = (A + 1) + (A - 1) * cw - sa; break; }
                    case "highshelf": { double al = sw / 2 * Math.Sqrt(2); double sa = 2 * Math.Sqrt(A) * al; b0 = A * ((A + 1) + (A - 1) * cw + sa); b1 = -2 * A * ((A - 1) + (A + 1) * cw); b2 = A * ((A + 1) + (A - 1) * cw - sa); a0 = (A + 1) - (A - 1) * cw + sa; a1 = 2 * ((A - 1) - (A + 1) * cw); a2 = (A + 1) - (A - 1) * cw - sa; break; }
                    default: { double qd = Math.Pow(10, Q / 20); double al = sw / (2 * qd); b0 = (1 - cw) / 2; b1 = 1 - cw; b2 = (1 - cw) / 2; a0 = 1 + al; a1 = -2 * cw; a2 = 1 - al; break; }
                }
                b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
                var L = outb[0]; var R = outb[1];
                for (int i = 0; i < B; i++)
                {
                    double x = L[i]; double y = b0 * x + b1 * x1L + b2 * x2L - a1 * y1L - a2 * y2L; x2L = x1L; x1L = x; y2L = y1L; y1L = y; L[i] = (float)y;
                    x = R[i]; y = b0 * x + b1 * x1R + b2 * x2R - a1 * y1R - a2 * y2R; x2R = x1R; x1R = x; y2R = y1R; y1R = y; R[i] = (float)y;
                }
                if (double.IsNaN(y1L) || double.IsInfinity(y1L)) { x1L = x2L = y1L = y2L = x1R = x2R = y1R = y2R = 0; }
            }
        }
        sealed class Comp : Node
        {
            double env = 0;
            public Comp() { P("threshold", -24); P("knee", 30); P("ratio", 12); P("attack", 0.003); P("release", 0.25); }
            public override void Process()
            {
                Mix(outb);
                double th = prms["threshold"].At(T0), kn = prms["knee"].At(T0), ra = Math.Max(1, prms["ratio"].At(T0)), at = Math.Max(1e-4, prms["attack"].At(T0)), rl = Math.Max(1e-3, prms["release"].At(T0));
                double ca = Math.Exp(-1.0 / (at * Rate)), cr = Math.Exp(-1.0 / (rl * Rate));
                // makeup gain as in Chrome: (1/gain at 0 dBFS)^0.6
                double full = Curve(0, th, kn, ra); double makeup = Math.Pow(Math.Pow(10, -full / 20), 0.6);
                for (int i = 0; i < B; i++)
                {
                    double x = Math.Max(Math.Abs(outb[0][i]), Math.Abs(outb[1][i]));
                    double db = x > 1e-6 ? 20 * Math.Log10(x) : -120; double red = Curve(db, th, kn, ra);
                    env = red > env ? ca * env + (1 - ca) * red : cr * env + (1 - cr) * red;
                    double g = Math.Pow(10, -env / 20) * makeup; outb[0][i] *= (float)g; outb[1][i] *= (float)g;
                }
            }
            static double Curve(double db, double th, double kn, double ra)
            { // returns gain reduction in dB (>=0)
                double over = db - th;
                if (kn > 0 && over > -kn / 2 && over < kn / 2) { double k = over + kn / 2; return (1 - 1 / ra) * k * k / (2 * kn); }
                return over <= 0 ? 0 : over * (1 - 1 / ra);
            }
        }
        sealed class Pan : Node { public Pan() { P("pan", 0); } public override void Process() { Mix(outb); double p = Math.Max(-1, Math.Min(1, prms["pan"].At(T0))); double a = (p + 1) * Math.PI / 4; float gl = (float)Math.Cos(a), gr = (float)Math.Sin(a); for (int i = 0; i < B; i++) { float m = (outb[0][i] + outb[1][i]) * 0.5f; outb[0][i] = m * gl * 1.414f; outb[1][i] = m * gr * 1.414f; } } }
        sealed class Delay : Node
        {
            float[] lb, rb; int w;
            public Delay(double max) { P("delayTime", 0); int n = (int)(Math.Max(0.01, max) * 48000) + B * 2; lb = new float[n]; rb = new float[n]; }
            public override void Process()
            {
                Mix(outb); int d = (int)(prms["delayTime"].At(T0) * Rate); int n = lb.Length; d = Math.Max(0, Math.Min(n - 1, d));
                for (int i = 0; i < B; i++) { lb[w] = outb[0][i]; rb[w] = outb[1][i]; int r = (w - d + n) % n; outb[0][i] = lb[r]; outb[1][i] = rb[r]; w = (w + 1) % n; }
            }
        }
        sealed class Shaper : Node
        {
            public float[] curve;
            public override void Prop(string k, object v) { if (k == "curve") { if (v is List<object> l) { curve = new float[l.Count]; for (int i = 0; i < l.Count; i++) curve[i] = Convert.ToSingle(l[i]); } else curve = null; } }
            public override void Process() { Mix(outb); var c = curve; if (c == null || c.Length < 2) return; for (int ch = 0; ch < 2; ch++) for (int i = 0; i < B; i++) { double x = (Math.Max(-1, Math.Min(1, outb[ch][i])) + 1) / 2 * (c.Length - 1); int k = (int)x; if (k >= c.Length - 1) { outb[ch][i] = c[c.Length - 1]; continue; } outb[ch][i] = (float)(c[k] + (c[k + 1] - c[k]) * (x - k)); } }
        }
        sealed class MediaNode : Node { public int mid; public override void Process() { Array.Clear(outb[0], 0, B); Array.Clear(outb[1], 0, B); if (media.TryGetValue(mid, out var m)) m.Render(outb); } }

        // ------------ media elements ------------
        public sealed class Media
        {
            public int id; public float[][] pcm; public double srate = 48000; public double pos; public volatile bool playing, loop, routed, loading, error, metaSent;
            public float vol = 1; public double duration;
            public int gen;
            public void Render(float[][] o)
            {
                var p = pcm; if (!playing || p == null || p[0].Length == 0) return;
                double step = srate / Rate; int len = p[0].Length; var L = p[0]; var R = p.Length > 1 ? p[1] : p[0];
                for (int i = 0; i < B; i++)
                {
                    if (pos >= len) { if (loop) pos = 0; else { playing = false; mediaEvents.Enqueue(id + ":e"); break; } }
                    int ip = (int)pos; o[0][i] += L[ip] * vol; o[1][i] += R[ip] * vol; pos += step;
                }
            }
        }
        static void Decode(Media m, byte[] data, string hint)
        {
            int gen = m.gen; m.loading = true; m.error = false;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    var res = DecodeBytes(data, hint, out double sr);
                    if (gen != m.gen) return;
                    if (res == null) { m.error = true; mediaEvents.Enqueue(m.id + ":x"); return; }
                    m.pcm = res; m.srate = sr; m.duration = res[0].Length / sr; m.loading = false;
                    mediaEvents.Enqueue(m.id + ":m"); if (m.playing) mediaEvents.Enqueue(m.id + ":p");
                }
                catch (Exception e) { UnityEngine.Debug.LogWarning("WW_AUDIO decode failed: " + e.Message); m.error = true; mediaEvents.Enqueue(m.id + ":x"); }
            });
        }
        public static float[][] DecodeBytes(byte[] data, string hint, out double sr)
        {
            sr = 48000; if (data == null || data.Length < 4) return null;
            bool ogg = data[0] == 'O' && data[1] == 'g' && data[2] == 'g'; bool wav = data[0] == 'R' && data[1] == 'I' && data[2] == 'F';
            if (ogg && WW.OpusOgg.IsOpus(data)) { sr = 48000; var o = WW.OpusOgg.Decode(data); return o == null || o[0].Length == 0 ? null : o; }
            if (ogg)
            {
                using (var r = new NVorbis.VorbisReader(new MemoryStream(data), true))
                {
                    sr = r.SampleRate; int ch = r.Channels; var all = new List<float>(); var b = new float[4096 * ch]; int n;
                    while ((n = r.ReadSamples(b, 0, b.Length)) > 0) for (int i = 0; i < n; i++) all.Add(b[i]);
                    return Split(all, ch);
                }
            }
            if (wav) return null;
            using (var mp = new NLayer.MpegFile(new MemoryStream(data)))
            {
                sr = mp.SampleRate; int ch = mp.Channels; var all = new List<float>(); var b = new float[4608 * ch]; int n;
                while ((n = mp.ReadSamples(b, 0, b.Length)) > 0) for (int i = 0; i < n; i++) all.Add(b[i]);
                if (all.Count == 0) return null;
                return Split(all, ch);
            }
        }
        static float[][] Split(List<float> all, int ch)
        {
            int n = all.Count / Math.Max(1, ch); var o = new float[Math.Max(1, ch)][]; for (int c = 0; c < o.Length; c++) o[c] = new float[n];
            for (int i = 0; i < n; i++) for (int c = 0; c < o.Length; c++) o[c][i] = all[i * ch + c];
            return o;
        }

        // ------------ main-thread API (called from Host) ------------
        static readonly Dest dest = new Dest { id = 0 };
        static WWAudio() { nodes[0] = dest; }
        public static void Commands(string json)
        {
            var arr = MiniJson.Parse(json) as List<object>; if (arr == null) return;
            foreach (var o in arr) { var c = o as List<object>; if (c == null || c.Count == 0) continue; var cmd = c; var op = cmd[0] as string; if (op != null && op.Length > 1 && op[0] == 'm' && op != "media") { try { MediaCmd(cmd); } catch (Exception e) { UnityEngine.Debug.LogWarning("WW_AUDIO media: " + e.Message); } } else q.Enqueue(() => Apply(cmd)); }
        }
        static int I(object o) => Convert.ToInt32(o); static double D(object o) => Convert.ToDouble(o);
        static void Apply(List<object> c)
        {
            string op = (string)c[0];
            switch (op)
            {
                case "new":
                    {
                        int id = I(c[1]); string kind = (string)c[2]; Node n;
                        switch (kind)
                        {
                            case "gain": n = new Gain(); break; case "osc": n = new Osc(); break; case "biquad": n = new Biquad(); break; case "src": n = new BufSrc(); break;
                            case "comp": n = new Comp(); break; case "pan": n = new Pan(); break; case "shaper": n = new Shaper(); break;
                            case "delay": n = new Delay(c[3] is List<object> a && a.Count > 0 ? D(a[0]) : 1); break;
                            case "media": { var m = new MediaNode { mid = c[3] is List<object> a2 ? I(a2[0]) : 0 }; if (media.TryGetValue(m.mid, out var me)) me.routed = true; n = m; break; }
                            default: n = new Gain(); break;
                        }
                        n.id = id; nodes[id] = n; break;
                    }
                case "con":
                    {
                        if (!nodes.TryGetValue(I(c[1]), out var s) || !nodes.TryGetValue(I(c[2]), out var d)) break;
                        if (c[3] is string pn) { var p = d.P(pn, 0); if (!p.inputs.Contains(s)) p.inputs.Add(s); }
                        else if (!d.inputs.Contains(s)) d.inputs.Add(s);
                        break;
                    }
                case "dis":
                    {
                        if (!nodes.TryGetValue(I(c[1]), out var s)) break;
                        if (c[2] == null) { foreach (var n in nodes.Values) { n.inputs.Remove(s); foreach (var p in n.prms.Values) p.inputs.Remove(s); } }
                        else if (nodes.TryGetValue(I(c[2]), out var d)) { if (c[3] is string pn) d.P(pn, 0).inputs.Remove(s); else d.inputs.Remove(s); }
                        break;
                    }
                case "pv": if (nodes.TryGetValue(I(c[1]), out var n1)) { var p = n1.P((string)c[2], 0); double v = D(c[3]); p.value = v; p.Ins(new Ev { k = 0, v = v, t = T0 }); } break;
                case "pa":
                    if (nodes.TryGetValue(I(c[1]), out var n2))
                    {
                        var p = n2.P((string)c[2], 0); int k = I(c[3]); double v = D(c[4]), t = D(c[5]), tc = D(c[6]);
                        if (k == 4) { double b = p.At(t); p.ev.RemoveAll(e => e.t >= t); if (p.ev.Count == 0) p.value = b; }
                        else p.Ins(new Ev { k = k, v = v, t = t, tc = tc });
                    }
                    break;
                case "prop": if (nodes.TryGetValue(I(c[1]), out var n3)) n3.Prop((string)c[2], c[3]); break;
                case "start":
                    if (nodes.TryGetValue(I(c[1]), out var n4) && n4 is Source so)
                    {
                        so.started = true; so.startS = (long)(Math.Max(D(c[2]), T0) * Rate);
                        if (so is BufSrc bs) { bs.offset = D(c[3]); bs.dur = D(c[4]); }
                    }
                    break;
                case "stop": if (nodes.TryGetValue(I(c[1]), out var n5) && n5 is Source s5) { s5.stopS = (long)(Math.Max(D(c[2]), T0) * Rate); if (!s5.started) s5.Finish(); } break;
                case "gc": if (nodes.TryGetValue(I(c[1]), out var ng) && ng != dest) ng.jsDead = true; break;
                case "state": ctxRunning = (string)c[1] == "running"; break;
            }
        }
        public static void Buffer(int id, int ch, int len, double sr, byte[] data)
        {
            var o = new float[ch][]; for (int c = 0; c < ch; c++) { o[c] = new float[len]; System.Buffer.BlockCopy(data, c * len * 4, o[c], 0, Math.Min(len * 4, data.Length - c * len * 4)); }
            q.Enqueue(() => { buffers[id] = o; bufRate[id] = sr; });
        }
        static int decSeq = 1 << 28;
        public static string DecodeAudio(byte[] data)
        {
            try
            {
                var pcm = DecodeBytes(data, "", out double sr); if (pcm == null) return null;
                int id = Interlocked.Increment(ref decSeq); q.Enqueue(() => { buffers[id] = pcm; bufRate[id] = sr; });
                return id + "," + pcm.Length + "," + pcm[0].Length + "," + sr.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("WW_AUDIO decodeAudioData: " + e.Message); return null; }
        }
        // media element commands are handled immediately (not via graph queue) since they touch Media objects
        public static void MediaCmd(List<object> c)
        {
            string op = (string)c[0]; int id = I(c[1]);
            var m = media.GetOrAdd(id, k => new Media { id = k });
            switch (op)
            {
                case "mnew": break;
                case "mload":
                    {
                        m.gen++; m.playing = false; m.pcm = null; m.pos = 0; string url = (string)c[2]; if (string.IsNullOrEmpty(url)) break;
                        var bytes = Loader(url.Replace("file:///android_asset/", "")); if (bytes == null) { mediaEvents.Enqueue(id + ":x"); break; }
                        Decode(m, bytes, url); break;
                    }
                case "mplay": m.playing = true; if (m.pcm != null) mediaEvents.Enqueue(id + ":p"); else if (m.error) mediaEvents.Enqueue(id + ":x"); break;
                case "mpause": m.playing = false; break;
                case "mseek": m.pos = D(c[2]) * m.srate; break;
                case "mvol": m.vol = (float)D(c[2]); break;
                case "mloop": m.loop = (bool)c[2]; break;
            }
        }
        public static void MediaBytes(int id, byte[] data)
        {
            var m = media.GetOrAdd(id, k => new Media { id = k }); m.gen++; m.playing = false; m.pcm = null; m.pos = 0; Decode(m, data, "");
        }
        public static string Poll()
        {
            var sb = new StringBuilder("{"); bool first = true;
            var ev = new Dictionary<int, string>();
            while (mediaEvents.TryDequeue(out var s)) { int k = s.IndexOf(':'); int id = int.Parse(s.Substring(0, k)); ev.TryGetValue(id, out var e); ev[id] = (e ?? "") + s.Substring(k + 1); }
            foreach (var m in media.Values)
            {
                if (!m.playing && !ev.ContainsKey(m.id)) continue;
                ev.TryGetValue(m.id, out var e);
                if (!first) sb.Append(','); first = false;
                sb.Append('"').Append(m.id).Append("\":[").Append((m.pos / m.srate).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(m.duration.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)).Append(",0,\"").Append(e ?? "").Append("\"]");
            }
            var en = new List<int>(); while (ended.TryDequeue(out var id)) en.Add(id);
            if (en.Count > 0) { if (!first) sb.Append(','); sb.Append("\"ended\":[").Append(string.Join(",", en)).Append(']'); }
            sb.Append('}'); return sb.ToString();
        }

        // ------------ audio thread ------------
        static float[] mixL = new float[B], mixR = new float[B]; static int mixPos = B;
        static readonly object renderLock = new object();
        // called by the audio device thread (OnAudioFilterRead) and, while no device callbacks arrive yet, by the main thread (PumpSilent):
        // the graph is not thread-safe, so only one renderer at a time (a concurrent Block() corrupted the node dictionary -> endless loop, hang on quit)
        public static void Render(float[] data, int channels) { lock (renderLock) RenderLocked(data, channels); }
        static void RenderLocked(float[] data, int channels)
        {
            int frames = data.Length / channels; int o = 0;
            for (int f = 0; f < frames; f++)
            {
                if (mixPos >= B) { Block(); mixPos = 0; }
                float l = mixL[mixPos], r = mixR[mixPos]; mixPos++;
                if (channels == 1) data[o++] = (l + r) * 0.5f;
                else { data[o] = l; data[o + 1] = r; for (int c = 2; c < channels; c++) data[o + c] = 0; o += channels; }
            }
        }
        static void Block()
        {
            while (q.TryDequeue(out var a)) { try { a(); } catch (Exception e) { UnityEngine.Debug.LogWarning("WW_AUDIO cmd: " + e.Message); } }
            if (!ctxRunning || !Running) { Array.Clear(mixL, 0, B); Array.Clear(mixR, 0, B); return; }
            try
            {
                var o = dest.Pull();
                for (int i = 0; i < B; i++) { mixL[i] = Clip(o[0][i] * Master); mixR[i] = Clip(o[1][i] * Master); }
                // unrouted media elements play straight to the output
                foreach (var m in media.Values) if (!m.routed && m.playing) { var t = new[] { new float[B], new float[B] }; m.Render(t); for (int i = 0; i < B; i++) { mixL[i] = Clip(mixL[i] + t[0][i] * Master); mixR[i] = Clip(mixR[i] + t[1][i] * Master); } }
                // drop finished sources from the graph (like WebAudio GC)
                // and, like WebAudio, collect nodes the JS side no longer references once nothing feeds them any more
                // (without this every per-sound gain/filter stayed in the graph forever: ~55k nodes after 16 rounds,
                // and the O(dead*nodes) sweep below then stalled the audio thread -> slow/hung quit)
                if ((blocks & 63) == 0) Sweep();
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("WW_AUDIO render: " + e.Message); Array.Clear(mixL, 0, B); Array.Clear(mixR, 0, B); }
            blocks++; Interlocked.Exchange(ref blocksPub, blocks);
        }
        static readonly HashSet<Node> deadSet = new HashSet<Node>(); static readonly List<int> deadIds = new List<int>();
        static bool Collectable(Node n)
        {
            if (n == dest) return false;
            if (n.Done) return true;
            if (!n.jsDead) return false;
            if (n is Source so) return !so.started;
            if (n is MediaNode) return false; // produces sound without inputs (media element)
            bool fed = n.inputs.Count > 0; if (!fed) foreach (var p in n.prms.Values) if (p.inputs.Count > 0) { fed = true; break; }
            if (fed) { n.idleSince = -1; return false; }
            if (n is Delay) { if (n.idleSince < 0) n.idleSince = blocks; return blocks - n.idleSince > Rate * 3 / B; } // let an echo tail ring out
            return true;
        }
        static void Sweep()
        {
            for (int pass = 0; pass < 4; pass++)
            {
                deadSet.Clear(); deadIds.Clear();
                foreach (var kv in nodes) if (Collectable(kv.Value)) { deadSet.Add(kv.Value); deadIds.Add(kv.Key); }
                if (deadIds.Count == 0) return;
                foreach (var id in deadIds) nodes.Remove(id);
                foreach (var x in nodes.Values) { if (x.inputs.Count > 0) x.inputs.RemoveAll(deadSet.Contains); foreach (var p in x.prms.Values) if (p.inputs.Count > 0) p.inputs.RemoveAll(deadSet.Contains); }
            }
        }
        static float Clip(float x) => x > 1 ? 1 : x < -1 ? -1 : (float.IsNaN(x) ? 0 : x);
        public static int NodeCount => nodes.Count;
        public static void Reset()
        {
            q.Enqueue(() => { nodes.Clear(); dest.inputs.Clear(); nodes[0] = dest; buffers.Clear(); bufRate.Clear(); });
            foreach (var m in media.Values) { m.playing = false; m.gen++; }
            media.Clear(); while (ended.TryDequeue(out _)) { } while (mediaEvents.TryDequeue(out _)) { }
        }
        // fallback clock when no audio device delivers callbacks (headless test runs)
        static float[] dummy = new float[2048];
        public static void PumpSilent(double seconds)
        {
            int frames = (int)(seconds * Rate); while (frames > 0) { int n = Math.Min(1024, frames); if (dummy.Length < n * 2) dummy = new float[n * 2]; Render(new ArraySegmentFloat(dummy, n * 2)); frames -= n; }
        }
        struct ArraySegmentFloat { public float[] a; public int n; public ArraySegmentFloat(float[] a, int n) { this.a = a; this.n = n; } }
        static void Render(ArraySegmentFloat seg) { var t = seg.n == seg.a.Length ? seg.a : new float[seg.n]; Render(t, 2); }
    }

    // minimal JSON parser (arrays, objects, strings, numbers, bool, null)
    public static class MiniJson
    {
        public static object Parse(string s) { int i = 0; return V(s, ref i); }
        static void W(string s, ref int i) { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
        static object V(string s, ref int i)
        {
            W(s, ref i); if (i >= s.Length) return null; char c = s[i];
            if (c == '[') { i++; var l = new List<object>(); W(s, ref i); if (s[i] == ']') { i++; return l; } while (true) { l.Add(V(s, ref i)); W(s, ref i); if (s[i] == ',') { i++; continue; } i++; return l; } }
            if (c == '{') { i++; var d = new Dictionary<string, object>(); W(s, ref i); if (s[i] == '}') { i++; return d; } while (true) { W(s, ref i); var k = (string)V(s, ref i); W(s, ref i); i++; d[k] = V(s, ref i); W(s, ref i); if (s[i] == ',') { i++; continue; } i++; return d; } }
            if (c == '"') { i++; var sb = new StringBuilder(); while (s[i] != '"') { if (s[i] == '\\') { i++; char e = s[i]; if (e == 'n') sb.Append('\n'); else if (e == 't') sb.Append('\t'); else if (e == 'r') sb.Append('\r'); else if (e == 'b') sb.Append('\b'); else if (e == 'f') sb.Append('\f'); else if (e == 'u') { sb.Append((char)Convert.ToInt32(s.Substring(i + 1, 4), 16)); i += 4; } else sb.Append(e); i++; } else sb.Append(s[i++]); } i++; return sb.ToString(); }
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
            if (s.Length - i >= 5 && string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
            int st = i; while (i < s.Length && "+-0123456789.eE".IndexOf(s[i]) >= 0) i++;
            double.TryParse(s.Substring(st, i - st), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v); return v;
        }
    }
}
