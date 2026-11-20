// Port of the Web-Audio synth AU (b_core.js): every sound is synthesised exactly like the original
// (oscillator/noise voices, exponential envelopes and slides, biquad filters, compressor, drone + chase layers),
// rendered by a tiny real-time mixer in OnAudioFilterRead.
using System;
using System.Collections.Generic;
using UnityEngine;
using static WW.JS;

namespace WW
{
    public class AU : MonoBehaviour
    {
        public struct O { public float delay, slide, det, attack, lp, f, q; public string type; public int dest; }
        static AU inst; static int SR = 48000; static readonly object lk = new object();
        static readonly List<Voice> pending = new List<Voice>(); readonly List<Voice> voices = new List<Voice>();
        public static float sfxVol = 0.8f, ambVol = 0.7f; static double clk; public static bool ready;
        // drone / chase targets (setTargetAtTime)
        static float droneT, chaseT, recT; float droneG, chaseG, recG;
        class Bq
        {
            float b0, b1, b2, a1, a2, x1, x2, y1, y2; public int kind; public float q; // 0 lp 1 hp 2 bp
            public void Set(float f, float Q, int k)
            {
                kind = k; q = Q; f = Mathf.Clamp(f, 10, SR * 0.49f); float w0 = 2 * Mathf.PI * f / SR, cs = Mathf.Cos(w0), sn = Mathf.Sin(w0);
                float alpha = k == 2 ? sn / (2 * Mathf.Max(0.0001f, Q)) : sn / (2 * Mathf.Pow(10, Q / 20));
                float a0 = 1 + alpha;
                if (k == 0) { b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2; }
                else if (k == 1) { b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = (1 + cs) / 2; }
                else { b0 = alpha; b1 = 0; b2 = -alpha; }
                a1 = -2 * cs; a2 = 1 - alpha; b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
            }
            public float P(float x) { float y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        }
        class Voice
        {
            public bool noise; public int wave; // 0 sine 1 square 2 saw 3 tri
            public float f0, f1, d, v, a, det, delay; public double start; public bool started; public int dest; // 0 sfx 1 amb(rec)
            public Bq flt; public float fltF0, fltF1; public bool fltSlide; public float ph; public int n; public uint rng = 22222;
            public bool persistent; public float gainMul = 1; public int bus; // persistent: 1 drone 2 chase
        }
        static int Wave(string t) => t == "square" ? 1 : t == "sawtooth" ? 2 : t == "triangle" ? 3 : 0;
        static void Add(Voice v) { if (!ready) return; lock (lk) { pending.Add(v); } }
        public static void init() { }
        public static float now() => (float)clk;

        void Awake()
        {
            inst = this; SR = AudioSettings.outputSampleRate; if (SR <= 0) SR = 48000;
            var src = gameObject.AddComponent<AudioSource>(); src.playOnAwake = true; src.loop = true; src.spatialBlend = 0;
            // silent clip so OnAudioFilterRead is driven
            var clip = AudioClip.Create("synth", SR, 2, SR, false); src.clip = clip; src.Play();
            StartDrone(); ready = true;
        }
        void StartDrone()
        {
            // [55,55.6,82.4] saw → lowpass 170 → droneG ; hum 100 Hz sine 0.012 ; bandpass noise 320/0.6 0.035
            float[] fs = { 55, 55.6f, 82.4f };
            for (int i = 0; i < 3; i++) { var bq = new Bq(); bq.Set(170, 1, 0); voices.Add(new Voice { persistent = true, bus = 1, wave = 2, f0 = fs[i], f1 = fs[i], v = i == 2 ? 0.03f : 0.06f, flt = bq, started = true }); }
            // (the three saws share one lowpass in the original — separate identical filters are equivalent for a linear filter)
            voices.Add(new Voice { persistent = true, bus = 1, wave = 0, f0 = 100, f1 = 100, v = 0.012f, started = true });
            var nb = new Bq(); nb.Set(320, 0.6f, 2); voices.Add(new Voice { persistent = true, bus = 1, noise = true, v = 0.035f, flt = nb, started = true });
            // chase: saw 41.2 + square 61.7 → lowpass 320 → 0.12 ; LFO 4 Hz ±0.05 on chase gain
            var c1 = new Bq(); c1.Set(320, 1, 0); voices.Add(new Voice { persistent = true, bus = 2, wave = 2, f0 = 41.2f, f1 = 41.2f, v = 0.12f, flt = c1, started = true });
            var c2 = new Bq(); c2.Set(320, 1, 0); voices.Add(new Voice { persistent = true, bus = 2, wave = 1, f0 = 61.7f, f1 = 61.7f, v = 0.12f, flt = c2, started = true });
        }
        public static void setDrone(float v, float chase) { droneT = v; chaseT = chase; }
        public static void SetRecord(float v) { recT = v; }

        public static void tone(float f, float d, string type, float v, O o = default)
        {
            if (v <= 0.001f) return;
            var vc = new Voice { wave = Wave(type), f0 = f, f1 = o.slide > 0 ? Math.Max(20, o.slide) : f, d = d, v = v, a = o.attack > 0 ? o.attack : 0.005f, det = o.det, delay = o.delay, dest = o.dest };
            if (o.lp > 0) { vc.flt = new Bq(); vc.flt.Set(o.lp, 1, 0); }
            Add(vc);
        }
        public static void noise(float d, float v, O o = default)
        {
            if (v <= 0.001f) return;
            int k = o.type == "lowpass" ? 0 : o.type == "highpass" ? 1 : 2; float f = o.f > 0 ? o.f : 1000, q = o.q > 0 ? o.q : 1;
            var vc = new Voice { noise = true, d = d, v = v, a = o.attack > 0 ? o.attack : 0.004f, delay = o.delay, flt = new Bq(), fltF0 = f, fltF1 = o.slide > 0 ? o.slide : f, fltSlide = o.slide > 0, dest = o.dest, rng = (uint)UnityEngine.Random.Range(1, int.MaxValue) };
            vc.flt.Set(f, q, k); Add(vc);
        }
        // ---- named sounds (b_core.js AU) ----
        public static void step(float v, bool heavy) { if (heavy) { tone(70, 0.18f, "sine", v * 0.9f, new O { slide = 38 }); noise(0.12f, v * 0.5f, new O { f = 300, type = "lowpass" }); } else noise(0.07f, v * 0.35f, new O { f = rnd(500, 900), type = "lowpass", q = 0.7f }); }
        public static void servo(float v) { float f = rnd(160, 260); tone(f, 0.28f, "sawtooth", v * 0.22f, new O { slide = f * rnd(1.4f, 2.2f), lp = 1400 }); noise(0.25f, v * 0.12f, new O { f = 2400, q = 4 }); }
        public static void heart(float v) { tone(58, 0.16f, "sine", v, new O { slide = 40 }); tone(52, 0.18f, "sine", v * 0.8f, new O { slide = 36, delay = 0.2f }); }
        public static void stinger() { float[] fs = { 110, 116.5f, 155.6f, 233.1f, 311 }; foreach (var f in fs) tone(f, 2.2f, "sawtooth", 0.07f, new O { attack = 0.02f, det = rnd(-12, 12), lp = 2200 }); noise(1.6f, 0.22f, new O { f = 600, slide = 4000, q = 0.8f, attack = 0.05f }); tone(880, 0.6f, "square", 0.03f, new O { slide = 840, delay = 0.05f }); }
        public static void scream() { noise(1.1f, 0.9f, new O { f = 1400, slide = 500, q = 0.6f, attack = 0.01f }); foreach (var f in new float[] { 620, 655, 930 }) tone(f, 1.0f, "sawtooth", 0.32f, new O { slide = f * 0.35f, attack = 0.01f }); tone(90, 1.0f, "square", 0.25f, new O { slide = 40 }); }
        public static void spark() { for (int i = 0; i < 4; i++) noise(0.05f, 0.35f, new O { f = rnd(2500, 6000), q = 2, delay = i * rnd(0.03f, 0.07f), type = "highpass" }); }
        public static void zap() { tone(120, 0.35f, "sawtooth", 0.3f, new O { slide = 60 }); spark(); }
        public static void click() { tone(1400, 0.04f, "square", 0.12f); noise(0.03f, 0.2f, new O { f = 3000 }); }
        public static void chime() { float[] fs = { 523, 659, 784, 1046 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.5f, "triangle", 0.18f, new O { delay = i * 0.09f }); }
        public static void siren() { for (int i = 0; i < 6; i++) tone(i % 2 == 1 ? 440 : 330, 0.38f, "square", 0.08f, new O { delay = i * 0.4f, lp = 1600 }); }
        public static void hit() { tone(140, 0.3f, "sine", 0.7f, new O { slide = 40 }); noise(0.2f, 0.6f, new O { f = 400, type = "lowpass" }); tone(300, 0.12f, "square", 0.15f, new O { slide = 120 }); }
        public static void whoosh() { noise(0.35f, 0.4f, new O { f = 400, slide = 3000, q = 1.2f }); }
        public static void door(float v) { tone(rnd(80, 120), 0.5f, "sawtooth", 0.07f * v, new O { slide = rnd(140, 200), lp = 900 }); noise(0.12f, 0.2f * v, new O { f = 300, type = "lowpass", delay = 0.35f }); }
        public static void bang(float v) { noise(0.3f, 0.8f * v, new O { f = 250, type = "lowpass" }); tone(60, 0.35f, "square", 0.3f * v, new O { slide = 30 }); }
        public static void locker(float v) { noise(0.15f, 0.4f * v, new O { f = 1800, q = 3 }); tone(220, 0.12f, "square", 0.08f * v, new O { slide = 180 }); }
        public static void blip(float f, float d = 0.07f, float v = 0.1f) { tone(f, d, "square", v); }
        public static void pop() { noise(0.25f, 0.8f, new O { f = 2000, q = 0.5f }); float[] fs = { 784, 988, 1175, 1568 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.12f, "square", 0.08f, new O { delay = 0.05f + i * 0.05f }); }
        public static void lullaby() { float[] n = { 659, 622, 587, 554, 523, 494, 466 }; for (int i = 0; i < n.Length; i++) tone(n[i], 0.55f, "triangle", 0.13f, new O { delay = i * 0.32f, det = rnd(-20, 20) }); }
        public static void flash() { tone(2400, 0.2f, "sine", 0.2f, new O { slide = 900 }); noise(0.12f, 0.3f, new O { f = 5000, type = "highpass" }); }
        public static void heal() { float[] fs = { 440, 554, 659 }; for (int i = 0; i < 3; i++) tone(fs[i], 0.3f, "sine", 0.14f, new O { delay = i * 0.07f }); }
        public static void trap() { tone(900, 0.08f, "square", 0.3f); noise(0.2f, 0.7f, new O { f = 1500, q = 1 }); float[] fs = { 523, 523, 392, 523 }; for (int i = 0; i < 4; i++) tone(fs[i], 0.18f, "square", 0.1f, new O { delay = 0.1f + i * 0.15f }); }
        public static void powerOff() { tone(120, 1.2f, "sawtooth", 0.3f, new O { slide = 30, lp = 800 }); noise(0.4f, 0.4f, new O { f = 200, type = "lowpass" }); }
        public static void tick() { tone(2000, 0.02f, "square", 0.06f); }
        public static void musicBoxNote(float f, float v) { tone(f, 1.4f, "triangle", v, new O { attack = 0.003f, det = rnd(-8, 8) }); tone(f * 2, 0.6f, "sine", v * 0.25f, new O { attack = 0.003f }); }

        // ---- menu record «Заводная шкатулка» (procedural, z3_v35records PROC.mbox) ----
        static readonly float[] MB_SCALE = { 440, 494, 523, 587, 659, 698, 784, 880 };
        static readonly int[] MB_MEL = { 4, 2, 0, 2, 4, 4, 3, 1, 2, 1, 0, -1, 4, 5, 4, 2, 3, 2, 0, -1, 0, 2, 4, 7, 6, 4, 3, 2, 1, -1, -1, -1 };
        int mbStep, mbLoop; double mbNext = -1; public static bool recWant;
        void Update()
        {
            // record player scheduler (main thread, like the JS tick)
            if (recWant || recG > 0.002f)
            {
                double nowc = clk; if (mbNext < 0) mbNext = nowc + 0.15;
                while (mbNext < nowc + 0.3)
                {
                    int L = MB_MEL.Length, i = mbStep % L; int n = MB_MEL[i]; float slow = (mbLoop % 2 == 1 && i >= L - 10) ? 1 + (i - (L - 10)) * 0.07f : 1;
                    float d = (float)Math.Max(0, mbNext - nowc), det = slow > 1 ? -(slow - 1) * 90 : rnd(-8, 8);
                    if (n >= 0) { float f = MB_SCALE[n] / 2; tone(f, 1.4f, "triangle", 0.055f, new O { attack = 0.003f, det = det, delay = d, dest = 1 }); tone(f * 2, 0.6f, "sine", 0.014f, new O { attack = 0.003f, delay = d, det = det, dest = 1 }); }
                    if (i % 4 == 0) tone(110 * (i % 8 == 0 ? 1 : 0.75f), 1.8f, "sine", 0.03f, new O { attack = 0.01f, delay = d, dest = 1 });
                    mbNext += 0.42 * slow; mbStep++;
                    if (mbStep % L == 0) { if (mbLoop % 2 == 1) { for (int k = 0; k < 9; k++) noise(0.02f, 0.05f, new O { f = 3200, q = 3, delay = (float)(mbNext - nowc) + 0.25f + k * 0.11f, dest = 1 }); mbNext += 1.6; } mbLoop++; }
                }
            }
            else { mbNext = -1; }
            recT = recWant ? 1 : 0;
        }

        // compressor state
        float env = 0;
        void OnAudioFilterRead(float[] data, int ch)
        {
            lock (lk) { foreach (var v in pending) { v.start = clk + v.delay; voices.Add(v); } pending.Clear(); }
            if (voices.Count > 160) voices.RemoveRange(7, voices.Count - 160); // keep persistent drone voices (first 7)
            int frames = data.Length / ch; float dt = 1f / SR;
            float kD = 1 - Mathf.Exp(-dt / 0.4f), kC = 1 - Mathf.Exp(-dt / 0.3f), kR = 1 - Mathf.Exp(-dt / 0.5f);
            float thr = Mathf.Pow(10, -14 / 20f);
            for (int i = 0; i < frames; i++)
            {
                droneG += (droneT - droneG) * kD; chaseG += (chaseT - chaseG) * kC; recG += (recT - recG) * kR;
                float lfo = Mathf.Sin((float)(clk * 4 * 2 * Math.PI)) * 0.05f;
                float sfx = 0, amb = 0, rec = 0;
                for (int vi = 0; vi < voices.Count; vi++)
                {
                    var v = voices[vi];
                    if (!v.persistent) { if (clk < v.start) continue; }
                    float tl = v.persistent ? 0 : (float)(clk - v.start);
                    if (!v.persistent && tl > v.d + 0.05f) { voices.RemoveAt(vi); vi--; continue; }
                    float s;
                    if (v.noise) { v.rng ^= v.rng << 13; v.rng ^= v.rng >> 17; v.rng ^= v.rng << 5; s = (v.rng / 4294967295f) * 2 - 1; if (v.fltSlide && (v.n++ & 31) == 0) { float ff = v.fltF0 * Mathf.Pow(v.fltF1 / v.fltF0, Mathf.Min(1, tl / v.d)); v.flt.Set(ff, v.flt.q, v.flt.kind); } }
                    else
                    {
                        float f = v.f0 == v.f1 || v.persistent ? v.f0 : v.f0 * Mathf.Pow(v.f1 / v.f0, Mathf.Min(1, tl / v.d)); if (v.det != 0) f *= Mathf.Pow(2, v.det / 1200f);
                        float inc = f / SR; v.ph += inc; if (v.ph >= 1) v.ph -= 1; float p = v.ph;
                        switch (v.wave)
                        {
                            case 0: s = Mathf.Sin(p * 2 * Mathf.PI); break;
                            case 1: s = (p < 0.5f ? 1 : -1) + Blep(p, inc) - Blep((p + 0.5f) % 1, inc); break;
                            case 2: s = 2 * p - 1 - Blep(p, inc); break;
                            default: s = p < 0.5f ? 4 * p - 1 : 3 - 4 * p; break;
                        }
                    }
                    if (v.flt != null) s = v.flt.P(s);
                    float g;
                    if (v.persistent) g = v.v;
                    else
                    {
                        // exponential envelope 0.0001 → v over attack, then → 0.0001 at d
                        if (tl < v.a) g = 0.0001f * Mathf.Pow(v.v / 0.0001f, tl / v.a);
                        else if (tl < v.d) g = v.v * Mathf.Pow(0.0001f / v.v, (tl - v.a) / Mathf.Max(1e-4f, v.d - v.a));
                        else g = 0.0001f;
                    }
                    s *= g;
                    if (v.persistent) { if (v.bus == 1) amb += s * droneG; else amb += s * Mathf.Max(0, chaseG + lfo); }
                    else if (v.dest == 1) rec += s; else sfx += s;
                }
                float mix = sfx * sfxVol + (amb + rec * recG) * ambVol;
                // dynamics compressor (threshold −14 dB, ratio 6)
                float a = Mathf.Abs(mix); env += (a > env ? 0.02f : 0.0002f) * (a - env);
                float gain = env > thr ? Mathf.Pow(env / thr, 1f / 6 - 1) : 1;
                float o = mix * gain;
                for (int c = 0; c < ch; c++) data[i * ch + c] = o;
                clk += dt;
            }
        }
        static float Blep(float t, float dt)
        {
            if (t < dt) { t /= dt; return t + t - t * t - 1; }
            if (t > 1 - dt) { t = (t - 1) / dt; return t * t + t + t + 1; }
            return 0;
        }
    }
}
