// Windup Wonderland (Unity): C# port of the Android LanBridge.java + LanRelay.java (window.WWLan) and a WebSocket client.
// Same ports, same beacon/presence JSON, same relay protocol as the Android 4.x app, so Unity and old app builds can see each other.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace WW
{
    public static class Lan
    {
        public const int BEACON_PORT = 47392, RELAY_PORT = 47391;
        static Relay relay;
        static volatile bool beaconOn, discOn, presOn;
        static volatile string bName = "Хост", bState = "lobby", presJson = "{}";
        static volatile int bN = 1, bMax = 5;
        static UdpClient discSock;
        static readonly ConcurrentDictionary<string, string> found = new ConcurrentDictionary<string, string>();
        static readonly ConcurrentDictionary<string, long> seen = new ConcurrentDictionary<string, long>();
        static readonly ConcurrentDictionary<string, string> pres = new ConcurrentDictionary<string, string>();
        static readonly ConcurrentDictionary<string, long> presSeen = new ConcurrentDictionary<string, long>();
        static readonly ConcurrentQueue<string> box = new ConcurrentQueue<string>();
        static long Ms => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        static object S(Dictionary<string, object> o, string k) => o != null && o.TryGetValue(k, out var v) ? v : null;
        static string Str(Dictionary<string, object> o, string k, string d = "") => S(o, k) as string ?? d;
        static int Int(Dictionary<string, object> o, string k, int d) => S(o, k) is double x ? (int)x : d;

        public static string StartHostJson(string name, int max)
        {
            lock (typeof(Lan))
            {
                try
                {
                    StopHostInt();
                    var k = new byte[16]; RandomNumberGenerator.Create().GetBytes(k);
                    var key = BitConverter.ToString(k).Replace("-", "").ToLowerInvariant();
                    var r = new Relay(RELAY_PORT, key); r.Start(); relay = r;
                    bName = Clip(name); bMax = Math.Max(2, Math.Min(12, max)); bN = 1; bState = "lobby";
                    StartBeacon();
                    var sb = new StringBuilder("{\"ok\":true,\"port\":").Append(r.Port).Append(",\"key\":"); Host.Q(sb, key); sb.Append(",\"ip\":"); Host.Q(sb, LocalIp()); sb.Append('}');
                    return sb.ToString();
                }
                catch (Exception) { return "{\"ok\":false,\"err\":\"Порт занят или Wi-Fi недоступен\"}"; }
            }
        }
        public static void StopHost() { lock (typeof(Lan)) StopHostInt(); }
        static void StopHostInt() { beaconOn = false; relay?.Stop(); relay = null; }
        public static void UpdateBeacon(string json)
        {
            try
            {
                var o = MiniJson.Parse(json) as Dictionary<string, object>; if (o == null) return;
                if (o.ContainsKey("name")) bName = Clip(Str(o, "name"));
                bN = Int(o, "n", bN); bMax = Int(o, "max", bMax);
                var st = Str(o, "state", bState); bState = st.Length > 12 ? st.Substring(0, 12) : st;
            }
            catch (Exception) { }
        }
        public static string LocalIp()
        {
            string best = "";
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        var a = ua.Address; if (a.AddressFamily != AddressFamily.InterNetwork || !SiteLocal(a)) continue;
                        var n = ni.Name; if (n.StartsWith("wlan") || n.StartsWith("ap") || n.StartsWith("swlan")) return a.ToString();
                        if (best == "") best = a.ToString();
                    }
                }
            }
            catch (Exception) { }
            return best;
        }
        static bool SiteLocal(IPAddress a) { var b = a.GetAddressBytes(); return b[0] == 10 || (b[0] == 172 && (b[1] & 0xF0) == 16) || (b[0] == 192 && b[1] == 168); }
        static List<IPEndPoint> BroadcastTargets()
        {
            var l = new List<IPEndPoint>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily != AddressFamily.InterNetwork || ua.IPv4Mask == null) continue;
                        var ip = ua.Address.GetAddressBytes(); var m = ua.IPv4Mask.GetAddressBytes(); var bc = new byte[4];
                        for (int i = 0; i < 4; i++) bc[i] = (byte)(ip[i] | ~m[i]);
                        l.Add(new IPEndPoint(new IPAddress(bc), BEACON_PORT));
                    }
                }
            }
            catch (Exception) { }
            l.Add(new IPEndPoint(IPAddress.Broadcast, BEACON_PORT));
            return l;
        }
        static void Bg(string name, Action a) { var t = new Thread(() => { try { a(); } catch (Exception) { } }) { IsBackground = true, Name = name }; t.Start(); }
        static void StartBeacon()
        {
            beaconOn = true;
            Bg("lan-beacon", () =>
            {
                using (var s = new UdpClient())
                {
                    s.EnableBroadcast = true;
                    while (beaconOn)
                    {
                        var sb = new StringBuilder("{\"g\":\"WWLAN\",\"v\":1,\"name\":"); Host.Q(sb, bName);
                        sb.Append(",\"n\":").Append(bN).Append(",\"max\":").Append(bMax).Append(",\"state\":"); Host.Q(sb, bState);
                        sb.Append(",\"port\":").Append(relay != null ? relay.Port : RELAY_PORT).Append('}');
                        var b = Encoding.UTF8.GetBytes(sb.ToString());
                        foreach (var d in BroadcastTargets()) { try { s.Send(b, b.Length, d); } catch (Exception) { } }
                        Thread.Sleep(1000);
                    }
                }
            });
        }
        static readonly Regex fidRe = new Regex("^[0-9a-f]{12}$"), ipRe = new Regex(@"^\d{1,3}(\.\d{1,3}){3}$");
        public static void StartDiscovery()
        {
            lock (typeof(Lan))
            {
                if (discOn) return; discOn = true; found.Clear(); seen.Clear();
                AndroidMulticast(true);
                Bg("lan-discovery", () =>
                {
                    var s = new UdpClient(); s.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); s.EnableBroadcast = true;
                    s.Client.Bind(new IPEndPoint(IPAddress.Any, BEACON_PORT)); s.Client.ReceiveTimeout = 1000;
                    lock (typeof(Lan)) discSock = s;
                    string own = LocalIp();
                    while (discOn)
                    {
                        try
                        {
                            var ep = new IPEndPoint(IPAddress.Any, 0); var data = s.Receive(ref ep);
                            var o = MiniJson.Parse(Encoding.UTF8.GetString(data)) as Dictionary<string, object>;
                            if (o == null || Str(o, "g") != "WWLAN") continue;
                            string ip = ep.Address.ToString(); string kind = Str(o, "t");
                            if (kind == "p")
                            {
                                if (ip == own) continue; var fid = Str(o, "fid"); if (!fidRe.IsMatch(fid)) continue;
                                var sb = new StringBuilder("{\"fid\":"); Host.Q(sb, fid); sb.Append(",\"nick\":"); Host.Q(sb, Clip(Str(o, "nick"))); sb.Append(",\"ip\":"); Host.Q(sb, ip);
                                sb.Append(",\"hosting\":").Append(S(o, "hosting") is bool hb && hb ? "true" : "false").Append('}');
                                pres[fid] = sb.ToString(); presSeen[fid] = Ms; continue;
                            }
                            if (kind == "inv" || kind == "invr" || kind == "frq") { if (box.Count < 20) { o["ip"] = ip; box.Enqueue(ToJson(o)); } continue; }
                            if (relay != null && ip == own) continue;
                            var e = new StringBuilder("{\"name\":"); Host.Q(e, Clip(Str(o, "name", "Хост"))); e.Append(",\"ip\":"); Host.Q(e, ip);
                            e.Append(",\"port\":").Append(Int(o, "port", RELAY_PORT)).Append(",\"n\":").Append(Int(o, "n", 1)).Append(",\"max\":").Append(Int(o, "max", 5)).Append(",\"state\":"); Host.Q(e, Str(o, "state", "lobby")); e.Append('}');
                            found[ip] = e.ToString(); seen[ip] = Ms;
                        }
                        catch (SocketException) { }
                        catch (ObjectDisposedException) { break; }
                        catch (Exception) { }
                    }
                    try { s.Close(); } catch (Exception) { }
                });
            }
        }
        public static void StopDiscovery() { lock (typeof(Lan)) { discOn = false; try { discSock?.Close(); } catch (Exception) { } discSock = null; AndroidMulticast(false); } }
        public static string Discovered() { long now = Ms; var l = new List<string>(); foreach (var kv in found) if (seen.TryGetValue(kv.Key, out var t) && now - t < 4000) l.Add(kv.Value); return "[" + string.Join(",", l) + "]"; }
        public static void StartPresence(string json)
        {
            presJson = json ?? "{}"; if (presOn) return; presOn = true;
            Bg("lan-presence", () =>
            {
                using (var s = new UdpClient())
                {
                    s.EnableBroadcast = true;
                    while (presOn)
                    {
                        try
                        {
                            var i = MiniJson.Parse(presJson) as Dictionary<string, object>;
                            var sb = new StringBuilder("{\"g\":\"WWLAN\",\"t\":\"p\",\"fid\":"); Host.Q(sb, Str(i, "fid")); sb.Append(",\"nick\":"); Host.Q(sb, Clip(Str(i, "nick"))); sb.Append(",\"hosting\":").Append(relay != null ? "true" : "false").Append('}');
                            var b = Encoding.UTF8.GetBytes(sb.ToString()); foreach (var d in BroadcastTargets()) { try { s.Send(b, b.Length, d); } catch (Exception) { } }
                        }
                        catch (Exception) { }
                        Thread.Sleep(1500);
                    }
                }
            });
        }
        public static void StopPresence() { presOn = false; }
        public static string Presence() { long now = Ms; var l = new List<string>(); foreach (var kv in pres) if (presSeen.TryGetValue(kv.Key, out var t) && now - t < 5000) l.Add(kv.Value); return "[" + string.Join(",", l) + "]"; }
        public static bool SendUdp(string ip, string json)
        {
            try
            {
                if (ip == null || !ipRe.IsMatch(ip) || json == null || json.Length > 1024) return false;
                var o = MiniJson.Parse(json) as Dictionary<string, object>; if (o == null) return false; o["g"] = "WWLAN";
                var t = Str(o, "t"); if (!(t == "inv" || t == "invr" || t == "frq")) return false;
                var b = Encoding.UTF8.GetBytes(ToJson(o)); var dst = new IPEndPoint(IPAddress.Parse(ip), BEACON_PORT);
                Bg("lan-udp", () => { using (var s = new UdpClient()) s.Send(b, b.Length, dst); });
                return true;
            }
            catch (Exception) { return false; }
        }
        public static string Inbox() { var l = new List<string>(); while (box.TryDequeue(out var s)) l.Add(s); return "[" + string.Join(",", l) + "]"; }
        public static void Shutdown() { presOn = false; StopDiscovery(); StopHost(); foreach (var w in ws.Values) try { w.sock.Abort(); } catch (Exception) { } ws.Clear(); }
        static string Clip(string s)
        {
            if (s == null) return "Хост"; var sb = new StringBuilder(); foreach (var c in s) if (!char.IsControl(c)) sb.Append(c);
            s = sb.ToString().Trim(); return s.Length == 0 ? "Хост" : (s.Length > 20 ? s.Substring(0, 20) : s);
        }
        public static string ToJson(object v)
        {
            var sb = new StringBuilder(); W(sb, v); return sb.ToString();
        }
        static void W(StringBuilder sb, object v)
        {
            switch (v)
            {
                case null: sb.Append("null"); break;
                case string s: Host.Q(sb, s); break;
                case bool b: sb.Append(b ? "true" : "false"); break;
                case double d: sb.Append(d == Math.Floor(d) && Math.Abs(d) < 1e15 ? ((long)d).ToString() : d.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); break;
                case Dictionary<string, object> o: { sb.Append('{'); bool f = true; foreach (var kv in o) { if (!f) sb.Append(','); f = false; Host.Q(sb, kv.Key); sb.Append(':'); W(sb, kv.Value); } sb.Append('}'); break; }
                case List<object> l: { sb.Append('['); for (int i = 0; i < l.Count; i++) { if (i > 0) sb.Append(','); W(sb, l[i]); } sb.Append(']'); break; }
                default: Host.Q(sb, v.ToString()); break;
            }
        }
        static void AndroidMulticast(bool on)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                if (on)
                {
                    if (mlock != null) return;
                    using (var up = new UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var act = up.GetStatic<UnityEngine.AndroidJavaObject>("currentActivity"))
                    using (var app = act.Call<UnityEngine.AndroidJavaObject>("getApplicationContext"))
                    using (var wm = app.Call<UnityEngine.AndroidJavaObject>("getSystemService", "wifi"))
                    { mlock = wm.Call<UnityEngine.AndroidJavaObject>("createMulticastLock", "ww-lan"); mlock.Call("setReferenceCounted", false); mlock.Call("acquire"); }
                }
                else if (mlock != null) { try { if (mlock.Call<bool>("isHeld")) mlock.Call("release"); } catch (Exception) { } mlock.Dispose(); mlock = null; }
            }
            catch (Exception) { }
#endif
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        static UnityEngine.AndroidJavaObject mlock;
#endif

        // ---------------- WebSocket client (for the JS WebSocket class) ----------------
        sealed class Ws { public ClientWebSocket sock; public ConcurrentQueue<string> ev = new ConcurrentQueue<string>(); public SemaphoreSlim sendLock = new SemaphoreSlim(1, 1); public volatile bool closedSent; }
        static readonly ConcurrentDictionary<int, Ws> ws = new ConcurrentDictionary<int, Ws>();
        static int wsSeq;
        static string Ev(char k, string payload) => k + payload;
        public static int WsOpen(string url)
        {
            int id = Interlocked.Increment(ref wsSeq); var w = new Ws { sock = new ClientWebSocket() }; ws[id] = w;
            Task.Run(async () =>
            {
                try
                {
                    using (var cts = new CancellationTokenSource(8000)) await w.sock.ConnectAsync(new Uri(url), cts.Token);
                    w.ev.Enqueue("o");
                    var buf = new byte[64 * 1024]; var ms = new MemoryStream();
                    while (w.sock.State == WebSocketState.Open)
                    {
                        var r = await w.sock.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                        if (r.MessageType == WebSocketMessageType.Close)
                        {
                            int code = (int)(r.CloseStatus ?? WebSocketCloseStatus.NormalClosure);
                            try { await w.sock.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None); } catch (Exception) { }
                            w.ev.Enqueue("c" + code + "|" + (r.CloseStatusDescription ?? "")); w.closedSent = true; return;
                        }
                        ms.Write(buf, 0, r.Count);
                        if (r.EndOfMessage) { if (r.MessageType == WebSocketMessageType.Text) w.ev.Enqueue("m" + Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length)); ms.SetLength(0); }
                    }
                }
                catch (Exception) { }
                if (!w.closedSent) { w.closedSent = true; w.ev.Enqueue("e"); w.ev.Enqueue("c1006|"); }
            });
            return id;
        }
        public static void WsSend(int id, string text)
        {
            if (!ws.TryGetValue(id, out var w)) return; var b = Encoding.UTF8.GetBytes(text ?? "");
            Task.Run(async () => { await w.sendLock.WaitAsync(); try { if (w.sock.State == WebSocketState.Open) await w.sock.SendAsync(new ArraySegment<byte>(b), WebSocketMessageType.Text, true, CancellationToken.None); } catch (Exception) { } finally { w.sendLock.Release(); } });
        }
        public static void WsClose(int id)
        {
            if (!ws.TryGetValue(id, out var w)) return;
            Task.Run(async () =>
            {
                try { if (w.sock.State == WebSocketState.Open) { using (var cts = new CancellationTokenSource(2000)) await w.sock.CloseAsync(WebSocketCloseStatus.NormalClosure, "", cts.Token); } else w.sock.Abort(); } catch (Exception) { try { w.sock.Abort(); } catch (Exception) { } }
                if (!w.closedSent) { w.closedSent = true; w.ev.Enqueue("c1000|"); }
            });
        }
        // returns JSON array of [id, event] pairs; events: "o" open, "m<text>" message, "e" error, "c<code>|<reason>" close
        public static string WsPoll()
        {
            if (ws.IsEmpty) return "[]";
            var sb = new StringBuilder("["); bool f = true; var dead = new List<int>();
            foreach (var kv in ws)
            {
                while (kv.Value.ev.TryDequeue(out var e)) { if (!f) sb.Append(','); f = false; sb.Append('[').Append(kv.Key).Append(','); Host.Q(sb, e); sb.Append(']'); if (e[0] == 'c') dead.Add(kv.Key); }
            }
            foreach (var d in dead) if (ws.TryRemove(d, out var w)) try { w.sock.Dispose(); } catch (Exception) { }
            return sb.Append(']').ToString();
        }

        // ---------------- relay (WebSocket server), port of LanRelay.java ----------------
        sealed class Relay
        {
            const int MAX_PEERS = 12, MAX_PEER_MSG = 64 * 1024, MAX_HOST_MSG = 2 * 1024 * 1024; const double PEER_RATE = 60, PEER_BURST = 120;
            readonly string key; readonly int port; TcpListener server; volatile bool running; volatile Conn host;
            readonly ConcurrentDictionary<int, Conn> peers = new ConcurrentDictionary<int, Conn>(); int nextId = 0;
            public Relay(int port, string key) { this.port = port; this.key = key; }
            public int Port => server != null ? ((IPEndPoint)server.LocalEndpoint).Port : port;
            public void Start()
            {
                var s = new TcpListener(IPAddress.Any, port); s.Server.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); s.Start(16);
                server = s; running = true; Bg("lan-relay-accept", AcceptLoop);
            }
            public void Stop()
            {
                running = false; try { server?.Stop(); } catch (Exception) { }
                var h = host; host = null; h?.Close(1001, "stop");
                foreach (var c in peers.Values) c.Close(4001, "host_left"); peers.Clear();
            }
            void AcceptLoop()
            {
                while (running)
                {
                    try { var sock = server.AcceptTcpClient(); sock.NoDelay = true; Bg("lan-relay-conn", () => Handle(sock)); }
                    catch (Exception) { if (!running) return; }
                }
            }
            void Handle(TcpClient sock)
            {
                Conn c = null;
                try
                {
                    sock.ReceiveTimeout = 8000; var st = sock.GetStream();
                    var req = ReadHeaders(st); if (req == null) { sock.Close(); return; }
                    var lines = req.Split(new[] { "\r\n" }, StringSplitOptions.None); var first = lines[0].Split(' ');
                    if (first.Length < 2 || first[0] != "GET") { HttpError(sock, 400); return; }
                    string path = first[1], wsKey = null, upgrade = null;
                    for (int i = 1; i < lines.Length; i++) { int p = lines[i].IndexOf(':'); if (p <= 0) continue; var n = lines[i].Substring(0, p).Trim().ToLowerInvariant(); var v = lines[i].Substring(p + 1).Trim(); if (n == "sec-websocket-key") wsKey = v; else if (n == "upgrade") upgrade = v.ToLowerInvariant(); }
                    if (path == "/health") { HttpText(sock, "ok"); return; }
                    if (wsKey == null || upgrade == null || !upgrade.Contains("websocket")) { HttpError(sock, 400); return; }
                    bool wantHost = path.StartsWith("/host");
                    if (wantHost)
                    {
                        var k = Query(path, "key"); var a = ((IPEndPoint)sock.Client.RemoteEndPoint).Address;
                        if (k == null || !ConstEq(k, key) || !IPAddress.IsLoopback(a) && !a.Equals(IPAddress.Parse("::ffff:127.0.0.1")) || host != null) { HttpError(sock, 403); return; }
                    }
                    else if (!path.StartsWith("/peer")) { HttpError(sock, 404); return; }
                    else if (host == null || peers.Count >= MAX_PEERS) { HttpError(sock, 503); return; }
                    string accept; using (var sha = SHA1.Create()) accept = Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(wsKey + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
                    var hb = Encoding.ASCII.GetBytes("HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: " + accept + "\r\n\r\n");
                    st.Write(hb, 0, hb.Length); st.Flush(); sock.ReceiveTimeout = 0;
                    c = new Conn(sock, st, wantHost ? 0 : Interlocked.Increment(ref nextId), wantHost);
                    if (wantHost) host = c; else { peers[c.id] = c; host?.SendText("{\"k\":\"pj\",\"id\":" + c.id + "}"); }
                    ReadLoop(c);
                }
                catch (Exception) { }
                finally { if (c != null) OnClosed(c); try { sock.Close(); } catch (Exception) { } }
            }
            void OnClosed(Conn c)
            {
                if (c.isHost) { if (host == c) host = null; foreach (var p in peers.Values) p.Close(4001, "host_left"); peers.Clear(); }
                else if (peers.TryRemove(c.id, out _)) host?.SendText("{\"k\":\"pl\",\"id\":" + c.id + "}");
            }
            void ReadLoop(Conn c)
            {
                MemoryStream frag = null; int fragOp = 0; int limit = c.isHost ? MAX_HOST_MSG : MAX_PEER_MSG; var s = c.st;
                while (running && !c.closed)
                {
                    int b0 = s.ReadByte(), b1 = s.ReadByte(); if (b0 < 0 || b1 < 0) return;
                    bool fin = (b0 & 0x80) != 0; int op = b0 & 0x0f; bool masked = (b1 & 0x80) != 0; long len = b1 & 0x7f;
                    if (len == 126) len = (RB(s) << 8) | RB(s); else if (len == 127) { len = 0; for (int i = 0; i < 8; i++) len = (len << 8) | RB(s); }
                    if (!masked) { c.Close(1002, "mask"); return; }
                    if (len < 0 || len > limit) { c.Close(1009, "too big"); return; }
                    var mask = ReadN(s, 4); var data = ReadN(s, (int)len); for (int i = 0; i < data.Length; i++) data[i] ^= mask[i & 3];
                    if (op == 8) { c.Close(1000, ""); return; }
                    if (op == 9) { c.SendFrame(10, data); continue; }
                    if (op == 10) continue;
                    if (op == 0)
                    {
                        if (frag == null) { c.Close(1002, "cont"); return; }
                        frag.Write(data, 0, data.Length); if (frag.Length > limit) { c.Close(1009, "too big"); return; }
                        if (!fin) continue; data = frag.ToArray(); op = fragOp; frag = null;
                    }
                    else if (!fin) { frag = new MemoryStream(); frag.Write(data, 0, data.Length); fragOp = op; continue; }
                    if (op != 1) continue;
                    OnText(c, Encoding.UTF8.GetString(data));
                }
            }
            void OnText(Conn c, string s)
            {
                if (c.isHost)
                {
                    if (s.Length < 3 || s[0] != '@') return; int bar = s.IndexOf('|'); if (bar < 2) return;
                    string to = s.Substring(1, bar - 1), msg = s.Substring(bar + 1);
                    if (to == "*") { foreach (var p in peers.Values) p.SendText(msg); return; }
                    if (to.StartsWith("x")) { if (int.TryParse(to.Substring(1), out var kid) && peers.TryGetValue(kid, out var kp)) kp.Close(4002, "kick"); return; }
                    if (int.TryParse(to, out var pid) && peers.TryGetValue(pid, out var pp)) pp.SendText(msg);
                    return;
                }
                if (!c.Allow()) return; if (!IsJsonObject(s)) return;
                host?.SendText("{\"k\":\"pm\",\"d\":" + s + ",\"id\":" + c.id + "}");
            }
            public static bool IsJsonObject(string s)
            {
                int n = s.Length; if (n < 2 || s[0] != '{' || s[n - 1] != '}') return false; int depth = 0; bool str = false, esc = false;
                for (int i = 0; i < n; i++)
                {
                    char ch = s[i];
                    if (str) { if (esc) esc = false; else if (ch == '\\') esc = true; else if (ch == '"') str = false; else if (ch < 0x20) return false; continue; }
                    if (ch == '"') str = true; else if (ch == '{' || ch == '[') depth++;
                    else if (ch == '}' || ch == ']') { depth--; if (depth < 0) return false; if (depth == 0 && i != n - 1) return false; }
                }
                return depth == 0 && !str;
            }
            static long RB(Stream s) { int x = s.ReadByte(); if (x < 0) throw new IOException("eof"); return x; }
            static byte[] ReadN(Stream s, int n) { var b = new byte[n]; int o = 0; while (o < n) { int r = s.Read(b, o, n - o); if (r <= 0) throw new IOException("eof"); o += r; } return b; }
            static string ReadHeaders(Stream s)
            {
                var b = new MemoryStream(); int state = 0;
                while (b.Length < 8192)
                {
                    int x = s.ReadByte(); if (x < 0) return null; b.WriteByte((byte)x);
                    if ((state == 0 || state == 2) && x == '\r') state++;
                    else if ((state == 1 || state == 3) && x == '\n') { state++; if (state == 4) { var a = b.ToArray(); var ch = new char[a.Length]; for (int i = 0; i < a.Length; i++) ch[i] = (char)a[i]; return new string(ch); } }
                    else state = 0;
                }
                return null;
            }
            static string Query(string path, string name)
            {
                int q = path.IndexOf('?'); if (q < 0) return null;
                foreach (var kv in path.Substring(q + 1).Split('&')) { int e = kv.IndexOf('='); if (e > 0 && kv.Substring(0, e) == name) { try { return Uri.UnescapeDataString(kv.Substring(e + 1).Replace('+', ' ')); } catch (Exception) { return null; } } }
                return null;
            }
            static bool ConstEq(string a, string b) { var x = Encoding.UTF8.GetBytes(a); var y = Encoding.UTF8.GetBytes(b); if (x.Length != y.Length) return false; int d = 0; for (int i = 0; i < x.Length; i++) d |= x[i] ^ y[i]; return d == 0; }
            static void HttpError(TcpClient s, int code) { try { var b = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + " Error\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"); s.GetStream().Write(b, 0, b.Length); s.Close(); } catch (Exception) { } }
            static void HttpText(TcpClient s, string t) { try { var b = Encoding.UTF8.GetBytes(t); var h = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: " + b.Length + "\r\nConnection: close\r\n\r\n"); var st = s.GetStream(); st.Write(h, 0, h.Length); st.Write(b, 0, b.Length); s.Close(); } catch (Exception) { } }
            sealed class Conn
            {
                public readonly TcpClient sock; public readonly NetworkStream st; public readonly int id; public readonly bool isHost; public volatile bool closed;
                double tokens = PEER_BURST; long last = DateTime.UtcNow.Ticks;
                public Conn(TcpClient s, NetworkStream st, int id, bool host) { sock = s; this.st = st; this.id = id; isHost = host; }
                public bool Allow() { long now = DateTime.UtcNow.Ticks; tokens = Math.Min(PEER_BURST, tokens + (now - last) / 1e7 * PEER_RATE); last = now; if (tokens < 1) return false; tokens -= 1; return true; }
                public void SendText(string s) => SendFrame(1, Encoding.UTF8.GetBytes(s));
                public void SendFrame(int op, byte[] data)
                {
                    lock (this)
                    {
                        if (closed) return;
                        try
                        {
                            int n = data.Length; byte[] h;
                            if (n < 126) h = new byte[] { (byte)(0x80 | op), (byte)n };
                            else if (n < 65536) h = new byte[] { (byte)(0x80 | op), 126, (byte)(n >> 8), (byte)n };
                            else { h = new byte[10]; h[0] = (byte)(0x80 | op); h[1] = 127; for (int i = 0; i < 8; i++) h[9 - i] = (byte)((long)n >> (8 * i)); }
                            st.Write(h, 0, h.Length); st.Write(data, 0, data.Length); st.Flush();
                        }
                        catch (Exception) { closed = true; try { sock.Close(); } catch (Exception) { } }
                    }
                }
                public void Close(int code, string reason)
                {
                    if (closed) return; var r = Encoding.UTF8.GetBytes(reason); var p = new byte[2 + r.Length]; p[0] = (byte)(code >> 8); p[1] = (byte)code; Buffer.BlockCopy(r, 0, p, 2, r.Length);
                    SendFrame(8, p); closed = true; try { sock.Close(); } catch (Exception) { }
                }
            }
        }
    }
}
