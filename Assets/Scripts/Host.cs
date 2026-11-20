using SkiaSharp;
// Windup Wonderland (Unity): native services exposed to the JS platform layer (window.__WWHost).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace WW
{
    public static class Host
    {
        public static string Root;            // folder with index.html, fonts/, music/, voice/
        public static string StorePath;
        public static bool TestMode;
        public static double ClockOverrideMs = -1; // fixed-step clock for deterministic capture
        static readonly System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        public static int ErrorCount, WarnCount;
        public static readonly List<string> RecentErrors = new List<string>();

        // ---------- logging / time ----------
        public static void Log(int level, string msg)
        {
            if (level >= 2) { ErrorCount++; lock (RecentErrors) { RecentErrors.Add(msg); if (RecentErrors.Count > 50) RecentErrors.RemoveAt(0); } Debug.LogError("WW_JS_ERR " + msg); }
            else if (level == 1) { WarnCount++; Debug.LogWarning("WW_JS_WARN " + msg); }
            else Debug.Log("WW_JS " + msg);
        }
        public static double Now() => ClockOverrideMs >= 0 ? ClockOverrideMs : sw.Elapsed.TotalMilliseconds;

        // ---------- canvas ----------
        public static double ExecMs, MeasureMs; public static int MeasureN, ExecN;
        public static void Exec(byte[] buf, string strs) { if (buf == null) return; long t = sw.ElapsedTicks; SkiaExec.Exec(buf, buf.Length, strs); ExecMs += (sw.ElapsedTicks - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; ExecN++; }
        public static string CvDebug(int id) { var c = SkiaExec.Get(id); if (c == null) return "null"; var m = c.s.m; var t = c.c != null ? c.c.TotalMatrix : SKMatrix.Identity; return string.Join(",", new object[] { c.w, c.h, c.gpu, m.ScaleX, m.ScaleY, m.TransX, m.TransY, t.ScaleX, t.TransX, c.st.Count, c.saveDepth, c.c != null ? c.c.SaveCount : -1, SkiaExec.OpsTotal }); }
        public static string Measure(string font, string text)
        {
            long t0 = sw.ElapsedTicks; MeasureN++;
            var m = SkiaExec.Measure(font, text ?? "", 0);
            MeasureMs += (sw.ElapsedTicks - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            var sb = new StringBuilder();
            for (int i = 0; i < m.Length; i++) { if (i > 0) sb.Append(','); sb.Append(m[i].ToString("R", System.Globalization.CultureInfo.InvariantCulture)); }
            if (m.Length < 8) sb.Append(",0");
            return sb.ToString();
        }
        public static byte[] GetImageData(int cid, int x, int y, int w, int h) => SkiaExec.GetImageData(cid, x, y, w, h);
        public static void PutImageData(int cid, int x, int y, int w, int h, byte[] buf) { if (buf != null) SkiaExec.PutImageData(cid, x, y, w, h, buf); }
        public static string ToDataURL(int cid) => SkiaExec.ToDataURL(cid);

        // ---------- keyboard / device ----------
        public static bool KeyboardWanted; public static string KeyboardValue = ""; public static int KeyboardMax; public static string KeyboardPlaceholder = "";
        public static void ShowKeyboard(string value, int maxLength, string placeholder) { KeyboardWanted = true; KeyboardValue = value ?? ""; KeyboardMax = maxLength; KeyboardPlaceholder = placeholder ?? ""; Boot.I?.OpenKeyboard(); }
        public static void HideKeyboard() { KeyboardWanted = false; Boot.I?.CloseKeyboard(); }
        public static bool TouchSupported() => Application.isMobilePlatform || Input.touchSupported || Boot.ForceTouch;
        public static void Vibrate(int ms)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vib = act.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                    vib?.Call("vibrate", (long)Math.Max(1, ms));
            }
            catch (Exception) { }
#endif
        }
        static string clip = "";
        public static void ClipboardSet(string s) { clip = s ?? ""; GUIUtility.systemCopyBuffer = clip; }
        public static string ClipboardGet() { var s = GUIUtility.systemCopyBuffer; return string.IsNullOrEmpty(s) ? clip : s; }

        // ---------- storage (localStorage, persisted as JSON in persistentDataPath) ----------
        static Dictionary<string, string> store;
        static bool storeDirty; static double lastSave;
        static void EnsureStore()
        {
            if (store != null) return; store = new Dictionary<string, string>();
            try
            {
                if (File.Exists(StorePath))
                {
                    var o = MiniJson.Parse(File.ReadAllText(StorePath, Encoding.UTF8)) as Dictionary<string, object>;
                    if (o != null) foreach (var kv in o) store[kv.Key] = kv.Value as string ?? "";
                }
            }
            catch (Exception e)
            {
                Debug.LogError("WW_STORE load failed: " + e.Message);
                try { File.Copy(StorePath, StorePath + ".corrupt", true); } catch { }
            }
        }
        public static string StoreLoad() { EnsureStore(); return Json(store); }
        public static void StoreSet(string k, string v) { EnsureStore(); store[k] = v ?? ""; storeDirty = true; }
        public static void StoreRemove(string k) { EnsureStore(); if (store.Remove(k)) storeDirty = true; }
        public static void StoreImport(string json) // used for migration of the old WebView localStorage
        {
            EnsureStore(); var o = MiniJson.Parse(json) as Dictionary<string, object>; if (o == null) return;
            foreach (var kv in o) store[kv.Key] = kv.Value as string ?? ""; storeDirty = true; StoreFlush(true);
        }
        public static void StoreFlush(bool force)
        {
            if (!storeDirty || store == null) return;
            double t = sw.Elapsed.TotalSeconds; if (!force && t - lastSave < 1.0) return;
            lastSave = t; storeDirty = false;
            try
            {
                var tmp = StorePath + ".tmp"; File.WriteAllText(tmp, Json(store), new UTF8Encoding(false));
                if (File.Exists(StorePath)) { File.Copy(StorePath, StorePath + ".bak", true); File.Delete(StorePath); }
                File.Move(tmp, StorePath);
            }
            catch (Exception e) { Debug.LogError("WW_STORE save failed: " + e.Message); storeDirty = true; }
        }
        public static string Json(Dictionary<string, string> d)
        {
            var sb = new StringBuilder("{"); bool f = true;
            foreach (var kv in d) { if (!f) sb.Append(','); f = false; Q(sb, kv.Key); sb.Append(':'); Q(sb, kv.Value); }
            return sb.Append('}').ToString();
        }
        public static void Q(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break; case '\\': sb.Append("\\\\"); break; case '\n': sb.Append("\\n"); break; case '\r': sb.Append("\\r"); break; case '\t': sb.Append("\\t"); break;
                    default: if (c < 0x20 || c == 0x2028 || c == 0x2029) sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c); break;
                }
            }
            sb.Append('"');
        }

        // ---------- misc ----------
        static readonly System.Security.Cryptography.RandomNumberGenerator rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        public static string RandomBytes(int n) { var b = new byte[Math.Max(0, n)]; rng.GetBytes(b); var c = new char[b.Length]; for (int i = 0; i < b.Length; i++) c[i] = (char)b[i]; return new string(c); }
        public static string Norm(string path)
        {
            if (path == null) return null; path = path.Replace('\\', '/');
            foreach (var pre in new[] { "file:///android_asset/", "file://", "./" }) if (path.StartsWith(pre)) path = path.Substring(pre.Length);
            int q = path.IndexOfAny(new[] { '?', '#' }); if (q >= 0) path = path.Substring(0, q);
            path = Uri.UnescapeDataString(path).TrimStart('/');
            if (path.Contains("..")) return null;
            return path;
        }
        public static byte[] ReadBytes(string path)
        {
            path = Norm(path); if (string.IsNullOrEmpty(path)) return null;
            var full = Path.Combine(Root, path);
            try { return File.Exists(full) ? File.ReadAllBytes(full) : null; } catch (Exception) { return null; }
        }
        public static string ReadFile(string path) { var b = ReadBytes(path); return b == null ? null : Encoding.UTF8.GetString(b); }
        public static void Reload() { Boot.I?.RequestReload(); }

        // ---------- audio ----------
        public static void Audio(string json) { WWAudio.Commands(json); }
        public static int AudioRate() => WWAudio.Rate;
        public static double AudioTime() => WWAudio.Time;
        public static void AudioBuffer(int id, int ch, int len, double sr, byte[] buf) { if (buf != null) WWAudio.Buffer(id, ch, len, sr, buf); }
        public static string DecodeAudio(byte[] buf) => buf == null ? null : WWAudio.DecodeAudio(buf);
        public static void MediaBytes(int mid, byte[] buf, string mime) { if (buf != null) WWAudio.MediaBytes(mid, buf); }
        public static string AudioPoll() => WWAudio.Poll();
        

        // ---------- LAN (WWLan bridge, see Lan.cs) ----------
        public static string LanStartHost(string name, int max) => Lan.StartHostJson(name, max);
        public static void LanStopHost() => Lan.StopHost();
        public static void LanUpdateBeacon(string json) => Lan.UpdateBeacon(json);
        public static string LanLocalIp() => Lan.LocalIp();
        public static void LanStartDiscovery() => Lan.StartDiscovery();
        public static void LanStopDiscovery() => Lan.StopDiscovery();
        public static string LanDiscovered() => Lan.Discovered();
        public static void LanStartPresence(string json) => Lan.StartPresence(json);
        public static void LanStopPresence() => Lan.StopPresence();
        public static string LanPresence() => Lan.Presence();
        public static bool LanSendUdp(string ip, string json) => Lan.SendUdp(ip, json);
        public static string LanInbox() => Lan.Inbox();
        // WebSocket client used by the game to talk to the relay
        public static int WsOpen(string url) => Lan.WsOpen(url);
        public static void WsSend(int id, string text) => Lan.WsSend(id, text);
        public static void WsClose(int id) => Lan.WsClose(id);
        public static string WsPoll() => Lan.WsPoll();
    }
}
