// Windup Wonderland (native): window.__WWHost — the native services object the platform layer calls (same surface as the
// browser-port host shim; argument coercions identical: l|0, String(x), +r).
using System;
using WWJS;

namespace WW
{
    public static class HostJs
    {
        static string S(V v) => v.IsNullish ? null : R.ToStr(v);
        static string Str(V v) => R.ToStr(v);
        static int I(V v) => R.ToInt32(v);
        static byte[] B(V v) { if (v.o is JsArrayBuffer ab) return ab.data; if (v.o is JsTypedArray ta) { var c = new byte[ta.len * ta.bpe]; Buffer.BlockCopy(ta.buf.data, ta.off, c, 0, c.Length); return c; } return null; }
        static V Ab(byte[] b) => b == null ? V.Null : (V)new JsArrayBuffer(b);
        static void F(JsObject o, JsFunction f) => o.Set(PK.Of(f.name), f);

        public static JsObject Create()
        {
            var h = JsObject.New();
            F(h, R.Fn("log", 2, (F2)((t, l, m) => { Host.Log(I(l), Str(m)); return default; })));
            F(h, R.Fn("now", 0, (F0)(t => Host.Now())));
            F(h, R.Fn("exec", 2, (F2)((t, b, s) => { Host.Exec(B(b), S(s)); return default; })));
            F(h, R.Fn("measure", 2, (F2)((t, f, s) => Host.Measure(Str(f), Str(s)))));
            F(h, R.Fn("getImageData", 5, (F5)((t, c, x, y, w, hh) => Ab(Host.GetImageData(I(c), I(x), I(y), I(w), I(hh))))));
            F(h, R.Fn("putImageData", 6, (F6)((t, c, x, y, w, hh, b) => { Host.PutImageData(I(c), I(x), I(y), I(w), I(hh), B(b)); return default; })));
            F(h, R.Fn("toDataURL", 1, (F1)((t, c) => Host.ToDataURL(I(c)))));
            F(h, R.Fn("showKeyboard", 3, (F3)((t, v, m, p) => { Host.ShowKeyboard(v.IsNullish ? "" : Str(v), I(m), R.T(p) ? Str(p) : ""); return default; })));
            F(h, R.Fn("hideKeyboard", 0, (F0)(t => { Host.HideKeyboard(); return default; })));
            F(h, R.Fn("touchSupported", 0, (F0)(t => Host.TouchSupported())));
            F(h, R.Fn("vibrate", 1, (F1)((t, ms) => { Host.Vibrate(I(ms)); return default; })));
            F(h, R.Fn("clipboardSet", 1, (F1)((t, s) => { Host.ClipboardSet(Str(s)); return default; })));
            F(h, R.Fn("clipboardGet", 0, (F0)(t => Host.ClipboardGet())));
            F(h, R.Fn("storeLoad", 0, (F0)(t => Host.StoreLoad())));
            F(h, R.Fn("storeSet", 2, (F2)((t, k, v) => { Host.StoreSet(Str(k), Str(v)); return default; })));
            F(h, R.Fn("storeRemove", 1, (F1)((t, k) => { Host.StoreRemove(Str(k)); return default; })));
            F(h, R.Fn("randomBytes", 1, (F1)((t, n) => Host.RandomBytes(I(n)))));
            F(h, R.Fn("readFile", 1, (F1)((t, p) => Host.ReadFile(Str(p)))));
            F(h, R.Fn("reload", 0, (F0)(t => { Host.Reload(); return default; })));
            F(h, R.Fn("audio", 1, (F1)((t, j) => { Host.Audio(S(j)); return default; })));
            F(h, R.Fn("audioRate", 0, (F0)(t => Host.AudioRate())));
            F(h, R.Fn("audioTime", 0, (F0)(t => Host.AudioTime())));
            F(h, R.Fn("audioBuffer", 5, (F5)((t, i, c, l, r, b) => { Host.AudioBuffer(I(i), I(c), I(l), R.ToNum(r), B(b)); return default; })));
            F(h, R.Fn("decodeAudio", 1, (F1)((t, b) => Host.DecodeAudio(B(b)))));
            F(h, R.Fn("mediaBytes", 3, (F3)((t, m, b, ty) => { Host.MediaBytes(I(m), B(b), R.T(ty) ? Str(ty) : ""); return default; })));
            F(h, R.Fn("audioPoll", 0, (F0)(t => Host.AudioPoll())));
            F(h, R.Fn("lanStartHost", 2, (F2)((t, n, m) => Host.LanStartHost(S(n), I(m)))));
            F(h, R.Fn("lanStopHost", 0, (F0)(t => { Host.LanStopHost(); return default; })));
            F(h, R.Fn("lanUpdateBeacon", 1, (F1)((t, j) => { Host.LanUpdateBeacon(S(j)); return default; })));
            F(h, R.Fn("lanLocalIp", 0, (F0)(t => Host.LanLocalIp())));
            F(h, R.Fn("lanStartDiscovery", 0, (F0)(t => { Host.LanStartDiscovery(); return default; })));
            F(h, R.Fn("lanStopDiscovery", 0, (F0)(t => { Host.LanStopDiscovery(); return default; })));
            F(h, R.Fn("lanDiscovered", 0, (F0)(t => Host.LanDiscovered())));
            F(h, R.Fn("lanStartPresence", 1, (F1)((t, j) => { Host.LanStartPresence(S(j)); return default; })));
            F(h, R.Fn("lanStopPresence", 0, (F0)(t => { Host.LanStopPresence(); return default; })));
            F(h, R.Fn("lanPresence", 0, (F0)(t => Host.LanPresence())));
            F(h, R.Fn("lanSendUdp", 2, (F2)((t, i, j) => Host.LanSendUdp(S(i), S(j)))));
            F(h, R.Fn("lanInbox", 0, (F0)(t => Host.LanInbox())));
            F(h, R.Fn("wsOpen", 1, (F1)((t, u) => Host.WsOpen(S(u)))));
            F(h, R.Fn("wsSend", 2, (F2)((t, i, s) => { Host.WsSend(I(i), S(s)); return default; })));
            F(h, R.Fn("wsClose", 1, (F1)((t, i) => { Host.WsClose(I(i)); return default; })));
            F(h, R.Fn("wsPoll", 0, (F0)(t => Host.WsPoll())));
            return h;
        }
    }
}
