// Core match logic — line-by-line port of e_game.js + f_update.js (v4.0.1) including the later generic patches
// (v3.6.2 items rework, v3.7.3 «nobody left to save» rule, v3.9 bot tiers / aim spread / hesitation).
// Every number is the original one.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;

namespace WW
{
    public partial class Game
    {
        public static Game G;
        public const float SURV_R = 11, KILL_R = 15, BASE_WALK = 92, BASE_SPRINT = 152, KILL_SPD = 122;
        public static readonly HashSet<string> FEM = new HashSet<string> { "marina", "lida", "ksenia", "rosa", "cassidy", "dolly", "grimy" };
        public static string gw(Ent s, string m, string f) => FEM.Contains(s.ch.id) ? f : m;
        static readonly string[] FREE_ST = { "normal", "hidden", "vent", "running" };

        public char role; public float t; public Tier diff; public bool ranked, duo, ev; public int nS;
        public List<Killer> killers = new List<Killer>(); public Killer killer; public Ent you; public List<Surv> surv = new List<Surv>();
        public float timer; public bool power; public int gensDone, gensNeed = 5;
        public List<Gen> gens = new List<Gen>(); public List<Gate> gates = new List<Gate>(); public List<Hide> hides = new List<Hide>(); public List<Vent> vents = new List<Vent>();
        public List<Item> items = new List<Item>(); public List<Noise> noises = new List<Noise>(); public List<Scratch> scratches = new List<Scratch>(); public List<Trap> traps = new List<Trap>();
        public List<Fx> fx = new List<Fx>(); public List<Decoy> decoys = new List<Decoy>(); public List<Msg> msgs = new List<Msg>(); public List<Note> notes = new List<Note>(); public int notesFound;
        public float outage, revealSurv, revealKiller, endT = -1, shake, flash, redFlash, timeScale = 1, lastSting = -99, heartT, beat; public bool over, surrender;
        public byte[] explored = new byte[NT]; public Jump jump; public Stats stats = new Stats(); public P cam = new P(); public Surv spect;
        public Dictionary<string, int> mgCount = new Dictionary<string, int> { { "wires", 0 }, { "arcade", 0 }, { "mbox", 0 } };
        public string map; public float kShowDbg; public string resultTitle; public int resultCoins; public bool resultWin; public string resultSub, resultCol;
        readonly List<(float at, Action a)> timers = new List<(float, Action)>();
        public void After(float sec, Action a) => timers.Add((t + sec, a));

        // ---------------- newRound ----------------
        public static Game NewRound(char role, bool ranked, bool duoOpt, string sel_h, string sel_k, string forceKiller = null)
        {
            DB.Load(); ResetDoors();
            var g = new Game(); G = g; g.role = role; g.map = CUR_MAP;
            bool duo = duoOpt; int NS = duo ? 6 : 4;
            g.diff = WWBotDiff(ranked); g.ranked = ranked; g.duo = duo; g.nS = NS; g.timer = g.diff.time;
            // v3.6.2: «fewer/slower items → survivor bots repair 22% faster»
            g.diff.sRep *= 1.22f;
            for (int i = 0; i < GEN_T.Count; i++) { var p = GEN_T[i]; g.gens.Add(new Gen { id = i, tx = p[0], ty = p[1], x = p[0] * TS + 16, y = p[1] * TS + 16, mgNext = pick(new[] { "wires", "arcade", "mbox" }), noiseT = rnd(0, 3) }); }
            foreach (var gd in GATE_DEF)
            {
                int gx = gd.tiles[0][0]; float lx = gd.side < 0 ? (gx + 1) * TS + 16 : (gx - 1) * TS + 16; float ly = gd.tiles[1][1] * TS;
                var o = new Gate { def = gd, side = gd.side, x = gx * TS + 16, y = ly, lx = lx, ly = ly };
                foreach (var tt in gd.tiles) GATEMAP[I(tt[0], tt[1])] = o; g.gates.Add(o);
            }
            foreach (var p in LOCKER_T) g.hides.Add(new Hide { type = "locker", tx = p[0], ty = p[1], x = p[0] * TS + 16, y = p[1] * TS + 16 });
            foreach (var p in TABLE_T) g.hides.Add(new Hide { type = "table", tx = p[0], ty = p[1], x = p[0] * TS + 16, y = p[1] * TS + 16 });
            foreach (var vp in VENT_PAIRS) { var a = vp[0]; var b = vp[1]; g.vents.Add(new Vent { x = a[0] * TS + 16, y = a[1] * TS + 16, to = new P(b[0] * TS + 16, b[1] * TS + 16) }); g.vents.Add(new Vent { x = b[0] * TS + 16, y = b[1] * TS + 16, to = new P(a[0] * TS + 16, a[1] * TS + 16) }); }
            if (duo) { g.gensNeed = Math.Min(5, g.gens.Count); g.timer = g.diff.time + 60; }
            // v3: 2-3 unfound notes per survivor round on map-specific spots
            if (role == 's')
            {
                var left = shuffle(Save.NOTES.Where(n => !n.house && !n.aqua && !Save.HasNote(n.id)).ToList()); int want = Math.Min(left.Count, random() < 0.5f ? 3 : 2); var sp = SURV_SPAWN[0];
                var spots = shuffle(NOTE_SPOTS.Where(p => tiles[I(p[0], p[1])] == 0 && objAt[I(p[0], p[1])] == 0 && hypot(p[0] - sp[0], p[1] - sp[1]) > 7).ToList());
                for (int i = 0; i < want && i < spots.Count; i++) { var p = spots[i]; g.notes.Add(new Note { id = left[i].id, x = p[0] * TS + 16, y = p[1] * TS + 16 }); }
            }
            int nIt = duo ? DB.IT_N_DUO : DB.IT_N;
            for (int i = 0; i < nIt; i++) { var p = randomFloor(); g.items.Add(new Item { type = PickItemType(), x = p[0] * TS + 16, y = p[1] * TS + 16 }); }
            // Phase 1: only natively ported characters are in the pool (same rules otherwise)
            var ids = shuffle(DB.HUNTERS.Where(h => h.id != "jason" && DB.PORTED_S.Contains(h.id)).Select(h => h.id).ToList());
            if (role == 's') { ids.Remove(sel_h); ids.Insert(0, sel_h); }
            while (ids.Count < NS) ids.Add(ids[ids.Count % Math.Max(1, ids.Count)]);
            for (int i = 0; i < NS; i++) g.surv.Add(g.MkSurv(ids[i], !(role == 's' && i == 0), i));
            string kid = role == 'k' ? sel_k : (forceKiller ?? pick(DB.KILLERS.Where(x => DB.PORTED_K.Contains(x.id)).ToList()).id);
            g.killer = g.MkKiller(kid, role != 'k', KILL_SPAWN); g.killers.Add(g.killer);
            g.you = role == 's' ? (Ent)g.surv[0] : g.killer;
            g.cam.x = g.you.x; g.cam.y = g.you.y;
            foreach (var l in LAMPS) { l.cur = l.i; l.on = 1; }
            return g;
        }
        static Tier WWBotDiff(bool ranked)
        {
            var T = DB.Copy(DB.BOT_TIERS[WWBotTierIdx(Save.RankRp())]);
            if (ranked) { T.name = "Рейтинг · " + T.name; T.coin = Math.Max(1.2f, T.coin); }
            return T;
        }
        public static int RankRi(int rp) { rp = Math.Max(0, rp); if (rp >= 1600) return 6; if (rp >= 1000) return 5; int d = rp / 100; return d / 2; }
        public static int WWBotTierIdx(int rp) { int ri = RankRi(rp); return ri <= 0 ? 0 : ri <= 2 ? 1 : ri <= 4 ? 2 : 3; }
        static string PickItemType() { float r = random(), a = 0; foreach (var kv in DB.IT_W) { a += kv.Value; if (r < a) return kv.Key; } return "decoy"; }
        int[] SurvSpawn(int i)
        {
            int L = SURV_SPAWN.Count; if (i < L) return SURV_SPAWN[i];
            var b = SURV_SPAWN[i % L]; var used = surv.Select(s => new[] { FT(s.x), FT(s.y) }).ToList();
            foreach (var d in new[] { new[] { 1, 1 }, new[] { -1, 1 }, new[] { 1, -1 }, new[] { -1, -1 }, new[] { 2, 0 }, new[] { -2, 0 }, new[] { 0, 2 }, new[] { 0, -2 }, new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } })
            { int x = b[0] + d[0], y = b[1] + d[1]; if (inB(x, y) && tiles[I(x, y)] == 0 && objAt[I(x, y)] == 0 && !used.Any(u => u[0] == x && u[1] == y)) return new[] { x, y }; }
            return b;
        }
        Surv MkSurv(string id, bool bot, int i)
        {
            var ch = DB.HMAP[id]; var p = SurvSpawn(i); float mh = ch.hp > 0 ? ch.hp : 2;
            return new Surv { kind = 's', idx = i, ch = ch, bot = bot, x = p[0] * TS + 16, y = p[1] * TS + 16, r = SURV_R, face = -Mathf.PI / 2, hp = mh, maxHp = mh, item = ch.item != null ? new ItemSlot { type = ch.item, uses = DB.ITEMS[ch.item].uses } : null, movedT = 9 };
        }
        Killer MkKiller(string id, bool bot, int[] sp)
        {
            var ch = DB.KMAP[id];
            return new Killer { kind = 'k', ch = ch, bot = bot, x = sp[0] * TS + 16, y = sp[1] * TS + 16, r = KILL_R, face = Mathf.PI / 2, powCd = 12, lungeCd = 2, channelMax = 1 };
        }

        public void msg(string text, string col = "#ffe") { msgs.Add(new Msg { text = text, col = col ?? "#ffe" }); if (msgs.Count > 4) msgs.RemoveAt(0); }
        public void toast(string t, float ms = 1600) { if (Minigame.MG != null && Minigame.MG.type == "tent") return; UI.Toast(t, ms); }
        public Ent listener() { if (role == 'k') return killer; var y = (Surv)you; if (y.state == "dead" || y.state == "escaped") return (Ent)spect ?? y; return y; }
        public float vAt(float x, float y, float maxD) { var l = listener(); if (l == null) return 0; float d = dxy(l.x, l.y, x, y); return d > maxD ? 0 : Mathf.Pow(1 - d / maxD, 1.5f); }
        public void makeNoise(float x, float y, float r, string kind, Ent src)
        {
            if (src is Surv ss && ss.invis > 0) return;
            noises.Add(new Noise { x = x, y = y, r = r, kind = kind, t0 = t, src = src }); if (noises.Count > 40) noises.RemoveAt(0);
            foreach (var k in killers) if (k.bot && !k.gone) killerHear(k, x, y, r, kind, src);
        }
        public List<Surv> aliveSurv() => surv.Where(s => s.state != "dead" && s.state != "escaped").ToList();
        public static float dist(Ent a, Ent b) => dxy(a.x, a.y, b.x, b.y);
        public static float distP(Ent a, float x, float y) => dxy(a.x, a.y, x, y);
        public Killer nearestKillerP(float x, float y) { Killer b = null; float bd = 1e9f; foreach (var k in killers) { if (k.gone) continue; float d = dxy(x, y, k.x, k.y); if (d < bd) { bd = d; b = k; } } return b ?? killer; }
        public Killer nearestKiller(Ent e) { Killer b = null; float bd = 1e9f; foreach (var k in killers) { if (k.gone) continue; float d = dxy(e.x, e.y, k.x, k.y); if (d < bd) { bd = d; b = k; } } return b ?? killer; }
        public static T nearestBy<T>(IEnumerable<T> list, float ex, float ey, float maxD, Func<T, bool> filter, Func<T, Vector2> pos)
        {
            T b = default; float bd = maxD; foreach (var o in list) { if (filter != null && !filter(o)) continue; var p = pos(o); float d = dxy(ex, ey, p.x, p.y); if (d < bd) { bd = d; b = o; } }
            return b;
        }
        public static Surv nearS(IEnumerable<Surv> l, Ent e, float m, Func<Surv, bool> f = null) => nearestBy(l, e.x, e.y, m, f, o => new Vector2(o.x, o.y));
        public static Gen nearG(IEnumerable<Gen> l, Ent e, float m, Func<Gen, bool> f = null) => nearestBy(l, e.x, e.y, m, f, o => new Vector2(o.x, o.y));
        public static Hide nearH(IEnumerable<Hide> l, float x, float y, float m, Func<Hide, bool> f = null) => nearestBy(l, x, y, m, f, o => new Vector2(o.x, o.y));
        public static bool kBlindP(Killer k) => kBlind(k); public static bool kDeafP(Killer k) => kDeaf(k);
        static bool kBlind(Killer k) => k != null && k.half == "cat" && !(k.mergeT > 0);
        static bool kDeaf(Killer k) => k != null && k.half == "dog" && !(k.mergeT > 0);
        public static float kTerrorMul(Killer k) => 1;
        public static string kName(Killer k) => k == null ? "" : k.ch.name;

        // ---------------- movement ----------------
        public bool resolve(Ent e)
        {
            float r = e.r; bool hit = false;
            int x0 = FT(e.x - r), x1 = FT(e.x + r), y0 = FT(e.y - r), y1 = FT(e.y + r);
            for (int ty = y0; ty <= y1; ty++) for (int tx = x0; tx <= x1; tx++)
                {
                    if (!solidT(tx, ty)) continue;
                    float rx = tx * TS, ry = ty * TS; float cx = clamp(e.x, rx, rx + TS), cy = clamp(e.y, ry, ry + TS);
                    float dx = e.x - cx, dy = e.y - cy; float d2 = dx * dx + dy * dy;
                    if (d2 < r * r)
                    {
                        float d = Mathf.Sqrt(d2);
                        if (d < 0.001f) { dx = e.x - (rx + 16); dy = e.y - (ry + 16); d = hypot(dx, dy); if (d == 0) d = 1; e.x = rx + 16 + dx / d * (16 + r); e.y = ry + 16 + dy / d * (16 + r); }
                        else { e.x += dx / d * (r - d); e.y += dy / d * (r - d); }
                        hit = true; if (inB(tx, ty) && tiles[I(tx, ty)] == 2) e.doorHit = DOORS[I(tx, ty)];
                    }
                }
            return hit;
        }
        public bool moveEnt(Ent e, float dx, float dy)
        {
            int steps = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(dx), Math.Abs(dy)) / 6)); bool hit = false;
            for (int i = 0; i < steps; i++) { e.x += dx / steps; if (resolve(e)) hit = true; e.y += dy / steps; if (resolve(e)) hit = true; }
            return hit;
        }
        public float survSpeed(Surv s)
        {
            if (s.state == "downed") return 26;
            if (s.state != "normal" || s.trapped > 0 || s.cocoon > 0 || s.act != null || s.repairing != null || s.chan != null) return 0;
            float v = BASE_WALK * s.ch.spd;
            if (s.boost > 0) v = BASE_SPRINT * 1.18f * s.ch.spd;
            else if (s.sprint && !s.exhausted && s.stamina > 0) v = BASE_SPRINT * s.ch.spd;
            if (s.burst > 0) v *= 1.3f;
            if (s.holy > 0) v *= 1.35f;
            return v;
        }
        public float killerSpeed(Killer k)
        {
            if (k.stun > 0 || k.channel > 0 || k.search != null || k.count > 0 || k.gone) return 0;
            if (k.charge > 0) return 300;
            if (k.lunge > 0) return 330;
            float v = KILL_SPD * k.ch.spd * (k.bot ? diff.kSpd * (duo ? 0.94f : 1) : 1);
            if (k.carry != null) v *= 0.86f;
            if (k.wipe > 0) v *= 0.3f;
            if (outage > 0 && k.ch.id == "midnight") v *= 1.15f;
            if (k.unseen > 0 && !litByFlashlight(k)) v *= 1.12f;
            if (k.swing > 0) v *= 0.6f;
            if (k.mergeT > 0) v *= 1.05f;
            return v;
        }
        static void turnTo(Ent e, float a, float rate, float dt) { float d = angDiff(e.face, a); float m = rate * dt; e.face += Mathf.Abs(d) < m ? d : Mathf.Sign(d) * m; }
        (bool blocked, float moved) integrate(Ent e, float dt)
        {
            float sp = e is Surv s ? survSpeed(s) : killerSpeed((Killer)e);
            float wx = e.wantX, wy = e.wantY; float m = hypot(wx, wy);
            if (m > 1) { wx /= m; wy /= m; }
            var kk = e as Killer;
            if (kk != null && (kk.lunge > 0 || kk.charge > 0)) { if (m > 0.2f) turnTo(e, atan2(wy, wx), kk.charge > 0 ? 1.8f : 2.5f, dt); wx = Mathf.Cos(e.face); wy = Mathf.Sin(e.face); }
            else if (m > 0.12f) turnTo(e, atan2(wy, wx), e.kind == 's' ? 14 : 9, dt);
            if (sp <= 0) { e.moving = false; return (false, 0); }
            float ox = e.x, oy = e.y; e.doorHit = null;
            bool blocked = moveEnt(e, wx * sp * dt, wy * sp * dt);
            float moved = dxy(ox, oy, e.x, e.y);
            e.moving = moved > sp * dt * 0.25f && m > 0.1f;
            if (e.doorHit != null && m > 0.1f) pushDoor(e, e.doorHit, dt);
            return (blocked, moved);
        }
        // ---------------- doors ----------------
        public static bool doorBraced(Door d) => d.brace != null && d.brace.act != null && d.brace.act.type == "brace" && d.brace.act.o == d && !d.open && !d.broken;
        public float breakThreshold(Door d, Killer k)
        {
            if (!doorBraced(d)) return 0.85f; float th = 3.6f * (d.brace.ch.id == "jason" ? 1.3f : 1);
            if (k.ch.id == "moloch" || k.ch.id == "jasonk") th *= 0.65f; if (k.bot) th /= Math.Max(0.7f, diff.kSpd); return th;
        }
        void breakDoor(Door d, Killer k)
        {
            var br = doorBraced(d) ? d.brace : null;
            d.open = true; d.broken = true; d.push = 0; AU.bang(vAt(d.x * TS, d.y * TS, 700)); AU.bang(vAt(d.x * TS, d.y * TS, 700) * 0.6f);
            fx.Add(new Fx { type = "dust", x = d.x * TS + 16, y = d.y * TS + 16 }); fx.Add(new Fx { type = "splinter", x = d.x * TS + 16, y = d.y * TS + 16 });
            makeNoise(d.x * TS + 16, d.y * TS + 16, 320, "door", k);
            var L = listener(); if (dxy(L.x, L.y, d.x * TS, d.y * TS) < 300) shake = Math.Max(shake, br != null ? 0.6f : 0.3f);
            if (br != null) { br.act = null; br.burst = 1.2f; float a = atan2(br.y - k.y, br.x - k.x); moveEnt(br, Mathf.Cos(a) * 18, Mathf.Sin(a) * 18); msg(k.ch.name + " " + (k.ch.id == "jasonk" ? "проломил" : "выломал") + " дверь!", "#ff8a5a"); if (!k.bot) stats.breaks++; }
        }
        void pushDoor(Ent e, Door d, float dt)
        {
            if (d.open) return; d.push += dt; d.last = t;
            if (e.kind == 's' && !doorBraced(d) && d.push > 0.18f) { d.open = true; d.push = 0; AU.door(vAt(d.x * TS, d.y * TS, 500)); makeNoise(d.x * TS + 16, d.y * TS + 16, 180, "door", e); }
            else if (e is Killer k)
            {
                bool br = doorBraced(d);
                if (br)
                {
                    d.hitT = t; d.bangT -= dt; if (d.bangT <= 0) { d.bangT = rnd(0.4f, 0.6f); AU.bang(vAt(d.x * TS, d.y * TS, 600) * 0.7f); if (d.brace == you) { shake = Math.Max(shake, 0.25f); Vib(40); } }
                    if (k.bot && d.push > 1.6f && !(k.ai.tried.TryGetValue(d.i, out var tt) && tt > t - 15)) { k.ai.tried[d.i] = t; if (random() < 0.5f) { k.ai.blockDoorI = d.i; k.ai.blockDoorUntil = t + 7; k.ai.path = null; k.ai.repath = 0; d.push *= 0.5f; } }
                }
                if (d.push > breakThreshold(d, k)) breakDoor(d, k);
            }
        }
        public void toggleDoor(Door d, Ent who)
        {
            if (d.broken || doorBraced(d)) return;
            if (d.open)
            {
                float cx = d.x * TS + 16, cy = d.y * TS + 16;
                foreach (var s in surv) if (s.state == "normal" && Math.Abs(s.x - cx) < 16 + s.r && Math.Abs(s.y - cy) < 16 + s.r && s != who) return;
                foreach (var kk in killers) if (!kk.gone && Math.Abs(kk.x - cx) < 16 + KILL_R && Math.Abs(kk.y - cy) < 16 + KILL_R) return;
                if (Math.Abs(who.x - cx) < 16 + who.r - 2 && Math.Abs(who.y - cy) < 16 + who.r - 2) return;
                d.open = false;
            }
            else d.open = true;
            AU.door(vAt(d.x * TS, d.y * TS, 500)); makeNoise(d.x * TS + 16, d.y * TS + 16, 200, "door", who);
        }
        // ---------------- survivors ----------------
        public bool hurtSurv(Surv s, Killer k, string kind = null)
        {
            if (s.inv > 0 || s.state != "normal") return false;
            if (s.chan != null) chanStop(s, "hit");
            if (s.act != null) s.act = null;
            if (s.repairing != null && s == you && Minigame.MG != null) Minigame.Close("hit");
            if (s.bot && s.ai.repairGen != null) s.ai.repairGen = null;
            s.hp--; s.inv = 0.7f; s.trapped = 0; s.cocoon = 0;
            if (k != null && k.unseen > 0) { k.unseen = 0; msg(k.ch.name + " вышел из тьмы!", "#a8d8ff"); }
            AU.hit();
            if (k != null && !k.bot) { stats.hits++; shake = Math.Max(shake, 0.25f); }
            if (s.hp >= 1) { s.burst = 1.8f; msg(s.ch.name + " " + gw(s, "ранен", "ранена") + "!", "#ffcf5a"); if (s == you) { redFlash = 1; shake = 0.5f; Vib(120); stats.gotHit++; } }
            else downSurv(s, k);
            fx.Add(new Fx { type = "hit", x = s.x, y = s.y });
            return true;
        }
        void downSurv(Surv s, Killer k)
        {
            if (s.chan != null) chanStop(s, "hit");
            s.state = "downed"; s.hp = 0; s.bleed = 45; s.act = null; s.sprint = false; s.repairing = null;
            if (s.bot) s.ai.repairGen = null;
            msg(s.ch.name + " " + gw(s, "упал", "упала") + "!", "#ff8a3a");
            if (k != null ? !k.bot : role == 'k') stats.downs++;
            if (s == you) { if (Minigame.MG != null) Minigame.Close("hit"); jumpscare((k ?? killer).ch.id, k ?? killer); }
        }
        void jumpscare(string id, Killer k) { jump = new Jump { id = id, ch = (k ?? killer).ch, dur = 1.05f }; AU.scream(); Vib(380); shake = 1; }
        public void elimSurv(Surv s, string why)
        {
            if (s.state == "dead" || s.state == "escaped") return;
            foreach (var kk in killers) if (kk.carry == s) kk.carry = null;
            if (s.hide != null) { s.hide.occ = null; s.hide = null; }
            s.webbed = false; s.cocoon = 0;
            s.state = "dead"; s.fate = why; s.act = null; s.repairing = null;
            fx.Add(new Fx { type = "puff", x = s.x, y = s.y });
            msg(s.ch.name + " " + (why == "stage" ? gw(s, "исчез", "исчезла") + " за занавесом сцены" : why == "time" ? gw(s, "не успел", "не успела") + " до рассвета" : why == "tent" ? gw(s, "не выбрался", "не выбралась") + " из шатра Hippo" : gw(s, "пропал", "пропала") + " в темноте"), "#ff5060");
            if (role == 'k') stats.elims++;
            if (s == you) { if (Minigame.MG != null) Minigame.Close("hit"); AU.stinger(); }
        }
        void escapeSurv(Surv s)
        {
            s.state = "escaped"; s.fate = "esc"; s.act = null; msg(s.ch.name + " " + gw(s, "сбежал", "сбежала") + "!", "#7fff9a");
            if (s == you) { AU.chime(); toast("Ты выбрался наружу!", 2200); }
        }
        public bool enterHide(Surv s, Hide h)
        {
            if (h.occ != null) return false;
            s.state = "hidden"; s.hide = h; h.occ = s; s.hidePrev = new P(s.x, s.y); s.x = h.x; s.y = h.y; s.act = null; s.sprint = false;
            AU.locker(vAt(h.x, h.y, 500));
            foreach (var k in killers) if (k.bot && !k.gone && !kBlind(k) && dist(k, s) < 330 && los(k.x, k.y, h.x, h.y) && s.invis <= 0) k.ai.sawHide = h;
            if (s == you) stats.hides++;
            return true;
        }
        public void exitHide(Surv s)
        {
            var h = s.hide; if (h == null) return; h.occ = null; s.hide = null; s.state = "normal";
            float[] best = null; float bd = 1e9f;
            foreach (var d in new[] { new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 0 }, new[] { -1, 0 }, new[] { 1, 1 }, new[] { -1, 1 }, new[] { 1, -1 }, new[] { -1, -1 } })
            {
                int tx = h.tx + d[0], ty = h.ty + d[1]; if (solidT(tx, ty)) continue; float px = tx * TS + 16, py = ty * TS + 16;
                float dd = dxy(px, py, s.hidePrev != null ? s.hidePrev.x : px, s.hidePrev != null ? s.hidePrev.y : py) + (Math.Abs(d[0]) + Math.Abs(d[1]) == 2 ? 20 : 0);
                if (dd < bd) { bd = dd; best = new[] { px, py }; }
            }
            if (best != null) { s.x = best[0]; s.y = best[1]; }
            AU.locker(vAt(h.x, h.y, 500));
        }
        public void pickUp(Killer k, Surv s) { if (s.state != "downed") return; k.carry = s; s.state = "carried"; s.wiggle = 0; s.act = null; AU.servo(1); msg(kName(k) + " уносит " + s.ch.name + "!", "#ff6070"); }
        void dropCarried(Killer k, bool stunned)
        {
            var s = k.carry; if (s == null) return; k.carry = null; s.state = "normal"; s.hp = 1; s.inv = 2; s.burst = 1.5f;
            s.x = k.x + Mathf.Cos(k.face + Mathf.PI) * 4; s.y = k.y + Mathf.Sin(k.face + Mathf.PI) * 4; resolve(s);
            if (stunned) { k.stun = Math.Max(k.stun, 2); msg(s.ch.name + " " + gw(s, "вырвался", "вырвалась") + "!", "#7fe0ff"); }
        }
        public static bool inStage(float x, float y) { int tx = FT(x), ty = FT(y); return tx >= SZ_x0 - 1 && tx <= SZ_x1 + 1 && ty >= SZ_y0 && ty <= SZ_y1 + 2; }
        void placeOnStage(Killer k)
        {
            var s = k.carry; if (s == null) return; k.carry = null; s.stageCount++;
            if (s.stageCount >= 2) { s.x = k.x; s.y = k.y; elimSurv(s, "stage"); return; }
            var used = surv.Where(o => o.state == "stage").Select(o => o.slot).ToList(); int slot = 0; while (used.Contains(slot)) slot++; slot = Math.Min(slot, 5);
            var SL = STAGE_SLOTS[slot % STAGE_SLOTS.Count];
            s.slot = slot; s.state = "stage"; s.stageT = duo ? 50 : 40; s.stageMax = 0; s.x = SL[0] * TS + 16 + (slot >= STAGE_SLOTS.Count ? 16 : 0); s.y = SL[1] * TS + 16 + (slot >= STAGE_SLOTS.Count ? 14 : 0);
            AU.stinger(); msg(s.ch.name + " на сцене! Спасите за " + Mathf.RoundToInt(s.stageT) + " секунд!", "#ff5060");
        }
        void rescuePop(string tt, int xp, int c) { AU.chime(); toast("Ты " + tt + "! +" + xp + " опыта · +" + c + " монет", 2000); }
        void rescue(Surv s, Surv by) { s.state = "normal"; s.hp = 1; s.inv = 3; s.burst = 1.5f; s.slot = -1; s.y = (SZ_y1 + 1) * TS + 20; resolve(s); msg(by.ch.name + " " + gw(by, "спас", "спасла") + " " + s.ch.name + "!", "#7fe0ff"); if (by == you) { stats.rescues++; rescuePop("спас" + (FEM.Contains(by.ch.id) ? "ла" : "") + " " + s.ch.name, 30, 25); } AU.heal(); }
        void revive(Surv s, Surv by) { s.state = "normal"; s.hp = s.maxHp > 2 ? 2 : 1; s.inv = 1; s.bleed = 0; msg(by.ch.name + " " + gw(by, "поднял", "подняла") + " " + s.ch.name, "#7fe0ff"); if (by == you) { stats.revives++; rescuePop("поднял" + (FEM.Contains(by.ch.id) ? "а" : "") + " " + s.ch.name, 20, 15); } AU.heal(); }

        // ---------------- generators / gates ----------------
        public void genAddProgress(Gen g, float v, Ent who) { if (g.done || power) return; g.prog = Math.Min(1, g.prog + v); if (g.prog >= 1) genComplete(g, who); }
        public void genStepComplete(Gen g, Ent who)
        {
            if (g.done) return; int step = (int)Math.Floor(g.prog / 0.5f + 1e-6f); g.prog = Math.Min(1, (step + 1) * 0.5f);
            g.mgNext = pick(new[] { "wires", "arcade", "mbox" }.Where(x => x != g.mgNext).ToList());
            if (g.prog >= 1) genComplete(g, who); else AU.click();
        }
        void genComplete(Gen g, Ent who)
        {
            if (g.done) return; g.done = true; g.prog = 1; gensDone++;
            if (who == you) stats.gens++;
            AU.chime(); fx.Add(new Fx { type = "ring", x = g.x, y = g.y, col = "#9fffa0" });
            msg("Генератор запущен (" + gensDone + "/" + gensNeed + ")", "#9fffa0");
            foreach (var k in killers) if (k.bot && !k.gone && !kDeaf(k) && k.ai.state != "chase" && k.carry == null) { k.ai.state = "investigate"; k.ai.invX = g.x; k.ai.invY = g.y; k.ai.invT = 2; }
            if (gensDone >= gensNeed && !power)
            {
                power = true; timer = Math.Max(110, Math.Min(timer + 40, 150)); AU.siren();
                msg("ПИТАНИЕ ВОССТАНОВЛЕНО! Открывайте выходы!", "#7fff9a"); toast(role == 's' ? "Питание есть! Беги к выходу и открой ворота" : "Питание восстановлено! Охраняй выходы!", 2600);
                if (Minigame.MG != null && Minigame.MG.type != "tent") Minigame.Close("cancel");
            }
        }
        void openGate(Gate g) { if (g.open) return; g.open = true; g.prog = 1; AU.siren(); msg(g.def.name + " открыт!", "#7fff9a"); makeNoise(g.x, g.y, 2000, "gate", null); }

        // ---------------- interactions ----------------
        Trap nearestTrap(Ent e, float r) { Trap b = null; float bd = r; foreach (var o in traps) { float d = dxy(e.x, e.y, o.x, o.y); if (d < bd) { bd = d; b = o; } } return b; }
        public Interact findInteractS(Surv s)
        {
            if (s.state != "normal") return null;
            var o = nearS(surv, s, 42, x => x != s && x.state == "downed"); if (o != null) return new Interact { type = "revive", o = o, label = "Поднять", hold = true };
            o = nearS(surv, s, 56, x => x != s && x.state == "stage"); if (o != null) return o.webbed ? new Interact { type = "unweb", o = o, label = "Снять паутину", hold = true } : new Interact { type = "rescue", o = o, label = "Спасти", hold = true };
            if (power) foreach (var g in gates) if (!g.open && dxy(s.x, s.y, g.lx, g.ly) < 58) return new Interact { type = "gate", o = g, label = "Открыть", hold = true };
            if (!power && !s.ch.noRepair) { var gg = nearG(gens, s, 52, g => !g.done); if (gg != null) return new Interact { type = "gen", o = gg, label = "Чинить" }; }
            if (s == you && notes.Count > 0) { var n = nearestBy(notes, s.x, s.y, 40, null, q => new Vector2(q.x, q.y)); if (n != null) return new Interact { type = "note", o = n, label = "Записка" }; }
            { var tr = nearestTrap(s, 44); if (tr != null) return new Interact { type = "disarm", o = tr, label = "Убрать капкан", hold = true }; }
            var h = nearH(hides, s.x, s.y, 46, q => q.occ == null); if (h != null) return new Interact { type = "hide", o = h, label = h.type == "locker" ? "Спрятаться" : "Под стол" };
            var v = nearestBy(vents, s.x, s.y, 30, null, q => new Vector2(q.x, q.y)); if (v != null) return new Interact { type = "vent", o = v, label = "В лаз" };
            if (!s.ch.noItems) { var it = nearestBy(items, s.x, s.y, 38, null, q => new Vector2(q.x, q.y)); if (it != null) return new Interact { type = "item", o = it, label = "Взять" }; }
            Door bd = null; float bdd = 50; foreach (var d in DOORLIST) { if (d.broken) continue; float dd = dxy(s.x, s.y, d.x * TS + 16, d.y * TS + 16); if (dd < bdd) { bdd = dd; bd = d; } }
            if (bd != null) return new Interact { type = "door", o = bd, label = bd.open ? "Закрыть" : "Открыть / держать" };
            return null;
        }
        public Interact findInteractK(Killer k)
        {
            if (k.carry != null) { if (inStage(k.x, k.y)) return new Interact { type = "place", label = "На сцену" }; return new Interact { type = "none", label = "Неси на сцену" }; }
            var o = nearS(surv, k, 46, x => x.state == "downed"); if (o != null) return new Interact { type = "pick", o = o, label = "Схватить" };
            var h = nearH(hides, k.x, k.y, 50); if (h != null) return new Interact { type = "search", o = h, label = "Обыскать" };
            Door bd = null; float bdd = 52; foreach (var d in DOORLIST) { if (d.broken) continue; float dd = dxy(k.x, k.y, d.x * TS + 16, d.y * TS + 16); if (dd < bdd) { bdd = dd; bd = d; } }
            if (bd != null) return new Interact { type = "door", o = bd, label = bd.open ? "Закрыть" : doorBraced(bd) ? "Ломать!" : "Выбить" };
            return null;
        }
        public void doInteractS(Surv s, Interact c)
        {
            if (c == null) return;
            if (c.type == "revive" || c.type == "rescue" || c.type == "gate" || c.type == "unweb" || c.type == "disarm") { startAct(s, c.type, c.o); return; }
            if (c.type == "gen") { if (s.ch.noRepair) return; if (s == you) Minigame.Open(((Gen)c.o).mgNext, (Gen)c.o); return; }
            if (c.type == "hide") { enterHide(s, (Hide)c.o); return; }
            if (c.type == "note")
            {
                if (s != you) return; var n0 = (Note)c.o; notes.Remove(n0); var n = Save.NOTEMAP.TryGetValue(n0.id, out var nn) ? nn : null;
                if (n != null && !Save.HasNote(n.id)) { Save.AddNote(n.id); }
                notesFound++; AU.click(); AU.tone(880, 0.25f, "triangle", 0.12f, new AU.O { delay = 0.05f }); toast("Записка: «" + (n != null ? n.t : "") + "» — читай в «Истории»", 2600); return;
            }
            if (c.type == "vent") { var v = (Vent)c.o; s.state = "vent"; s.ventT = 1.1f; s.vent = v; AU.locker(vAt(s.x, s.y, 400)); makeNoise(s.x, s.y, 140 * s.ch.stealth, "vent", s); return; }
            if (c.type == "item")
            {
                if (s.ch.noItems) return; var it = (Item)c.o; items.Remove(it); if (s.item != null) items.Add(new Item { type = s.item.type, uses = s.item.uses, x = s.x, y = s.y });
                s.item = new ItemSlot { type = it.type, uses = it.uses > 0 ? it.uses : DB.ITEMS[it.type].uses }; AU.click(); if (s == you) toast("Предмет: " + DB.ITEMS[it.type].name); return;
            }
            if (c.type == "door") { var d = (Door)c.o; if (d.open) toggleDoor(d, s); else if (!doorBraced(d)) { if (s.bot) openDoorBy(s, d); else s.act = new Act { type = "doorpress", o = d, dur = 1e9f }; } }
        }
        public void openDoorBy(Surv s, Door d) { if (d.open || d.broken || doorBraced(d)) return; d.open = true; AU.door(vAt(s.x, s.y, 500)); makeNoise(d.x * TS + 16, d.y * TS + 16, 160, "door", s); }
        public void startAct(Surv s, string type, object o)
        {
            bool vera = s.ch.id == "lida", rosa = s.ch.id == "rosa";
            s.act = new Act { type = type, o = o, dur = type == "revive" ? (vera ? 2 : 4) : type == "rescue" ? (vera ? 1 : 2) : type == "gate" ? 7 : type == "brace" ? 1e9f : type == "unweb" ? (rosa ? 3 : 6) : type == "disarm" ? (rosa ? 0.8f : 3.2f) : 1 };
            if (type == "brace") ((Door)o).brace = s;
        }
        void updateAct(Surv s, float dt)
        {
            var a = s.act; if (a == null) return; var o = a.o; bool ok = true;
            if (a.type == "revive") { var q = (Surv)o; ok = q.state == "downed" && dist(s, q) < 52; }
            else if (a.type == "rescue") { var q = (Surv)o; ok = q.state == "stage" && dist(s, q) < 64; }
            else if (a.type == "gate") { var g = (Gate)o; ok = !g.open && dxy(s.x, s.y, g.lx, g.ly) < 64; }
            else if (a.type == "unweb") { var q = (Surv)o; ok = q.state == "stage" && q.webbed && dist(s, q) < 64; }
            else if (a.type == "disarm") { var tr = (Trap)o; ok = traps.Contains(tr) && dxy(s.x, s.y, tr.x, tr.y) < 56; }
            else if (a.type == "doorpress" || a.type == "brace") { var d = (Door)o; ok = !d.open && !d.broken && dxy(s.x, s.y, d.x * TS + 16, d.y * TS + 16) < 62; }
            if (!ok) { s.act = null; return; }
            a.t += dt;
            if (a.type == "doorpress")
            {
                if (a.t > 0.24f)
                {
                    if (s.exhausted || s.stamina < 0.05f) { if (s == you) toast("Нет сил держать дверь — отдышись!", 1400); s.act = null; return; }
                    a.type = "brace"; ((Door)o).brace = s; AU.locker(vAt(s.x, s.y, 400) * 0.6f);
                    if (s == you && !Save.GetFlag("braceHint")) { Save.SetFlag("braceHint"); toast("Держишь дверь! Аниматронику придётся её ломать. Отпусти, чтобы бежать.", 2600); }
                }
                return;
            }
            if (a.type == "brace")
            {
                var d = (Door)o; d.brace = s; bool pushed = t - d.hitT < 0.3f; s.stamina -= dt / ((pushed ? 4.2f : 8) * s.ch.sta * (s.ch.id == "jason" ? 1.3f : 1)); if (s == you) stats.braceT += dt;
                if (s.stamina <= 0) { s.stamina = 0; s.exhausted = true; s.act = null; if (s == you) toast("Силы кончились — дверь больше не держится!", 1600); }
                return;
            }
            if (a.type == "gate") { var g = (Gate)o; g.prog += dt / 7; if (random() < dt * 2) AU.tone(rnd(90, 140), 0.2f, "square", 0.05f * vAt(g.lx, g.ly, 500)); if (g.prog >= 1) { openGate(g); s.act = null; } return; }
            if (a.type == "revive") { var q = (Surv)o; if (q.bleed > 0) q.bleed += dt; }
            if (a.type == "rescue" || a.type == "unweb") ((Surv)o).stageT += dt;
            if (a.t >= a.dur)
            {
                s.act = null;
                if (a.type == "revive") revive((Surv)o, s);
                else if (a.type == "rescue") rescue((Surv)o, s);
                else if (a.type == "unweb") { var q = (Surv)o; q.webbed = false; AU.click(); msg(s.ch.name + " " + gw(s, "снял", "сняла") + " паутину с " + q.ch.name, "#e0d0ff"); }
                else if (a.type == "disarm") removeTrap((Trap)o, s);
            }
        }
        void removeTrap(Trap o, Surv s)
        {
            if (!traps.Remove(o)) return;
            fx.Add(new Fx { type = "ring", x = o.x, y = o.y, col = "#9fe8ff", r = 40 }); AU.click();
            if (s == you) { stats.traps++; toast("Капкан обезврежен", 1200); }
        }
        public void doInteractK(Killer k, Interact c)
        {
            if (c == null || k.stun > 0 || k.channel > 0) return;
            if (c.type == "place") { placeOnStage(k); return; }
            if (c.type == "pick") { pickUp(k, (Surv)c.o); return; }
            if (c.type == "search") { var h = (Hide)c.o; k.search = new Search { h = h, t = 0.9f }; h.shake = 0.9f; AU.locker(vAt(h.x, h.y, 500)); return; }
            if (c.type == "door")
            {
                var d = (Door)c.o;
                if (d.open) toggleDoor(d, k);
                else if (doorBraced(d)) { if (k.bashCd > 0) return; k.bashCd = 0.45f; d.push += 0.9f; d.last = t; d.hitT = t; k.swing = 0.25f; AU.bang(vAt(d.x * TS, d.y * TS, 600)); fx.Add(new Fx { type = "dust", x = d.x * TS + 16, y = d.y * TS + 16 }); if (d.brace == you) { shake = Math.Max(shake, 0.35f); Vib(60); } if (d.push > breakThreshold(d, k)) breakDoor(d, k); }
                else breakDoor(d, k);
            }
        }
        void finishSearch(Killer k)
        {
            var h = k.search.h; k.search = null;
            if (h.occ != null)
            {
                var s = h.occ; exitHide(s); s.x = k.x + Mathf.Cos(k.face) * 20; s.y = k.y + Mathf.Sin(k.face) * 20; resolve(s);
                msg(kName(k) + " " + (h.type == "locker" ? "вытащил из шкафчика " : "нашёл под столом ") + s.ch.name + "!", "#ff6070");
                s.hp = 1; s.inv = 0; hurtSurv(s, k); if (s.state == "downed" && s != you && !k.bot) shake = 0.4f;
                if (k.bot) k.ai.sawHide = null;
            }
            else if (k.bot) k.ai.searched[h.tx + "," + h.ty] = t;
        }
        // ---------------- killer actions ----------------
        Surv findHitTarget(Killer k, float reach)
        {
            Surv best = null; float bd = 1e9f;
            foreach (var s in surv)
            {
                if (s.state != "normal") continue; float d = dist(k, s); if (d > k.r + s.r + reach) continue; float a = atan2(s.y - k.y, s.x - k.x);
                if (Mathf.Abs(angDiff(k.face, a)) > (k.bot ? 1.05f : 1.6f) && d > k.r + s.r + 2) continue; if (!los(k.x, k.y, s.x, s.y)) continue; if (d < bd) { bd = d; best = s; }
            }
            return best;
        }
        public bool killerAttack(Killer k)
        {
            if (k.count > 0 || k.gone) return false;
            if (k.atkCd > 0 || k.stun > 0 || k.carry != null || k.lunge > 0 || k.charge > 0 || k.channel > 0 || k.search != null) return false;
            k.swing = 0.25f; AU.whoosh();
            var tg = findHitTarget(k, 24);
            if (tg != null) { if (!k.bot) k.face = atan2(tg.y - k.y, tg.x - k.x); hurtSurv(tg, k); k.atkCd = 1.5f; k.wipe = 1.0f; } else k.atkCd = 0.65f;
            return true;
        }
        public bool killerLunge(Killer k)
        {
            if (k.bot && diff.aim > 0) k.face += (random() * 2 - 1) * diff.aim; // v3.9 aim spread
            if (k.count > 0 || k.gone) return false;
            if (k.lungeCd > 0 || k.atkCd > 0 || k.stun > 0 || k.carry != null || k.charge > 0 || k.channel > 0 || k.search != null) return false;
            k.lunge = 0.36f; k.lungeCd = 3.5f; AU.whoosh(); return true;
        }
        P powerTarget(Killer k)
        {
            var rec = noises.Where(n => t - n.t0 < 25 && n.kind != "walk" && n.kind != "gate").ToList();
            if (rec.Count > 0) { var n = rec[rec.Count - 1]; return new P(n.x, n.y); }
            var gs = gens.Where(g => !g.done).OrderByDescending(g => g.prog).ToList(); if (gs.Count > 0) return new P(gs[0].x, gs[0].y);
            var al = aliveSurv(); if (al.Count > 0) { var s = pick(al); return new P(s.x, s.y); }
            var kk = k ?? killer; return new P(kk.x, kk.y);
        }
        public bool killerPower(Killer k)
        {
            if (k.bot && diff.aim > 0) k.face += (random() * 2 - 1) * diff.aim; // v3.9 aim spread
            if (k.powCd > 0 || k.stun > 0 || k.channel > 0 || k.lunge > 0 || k.charge > 0 || k.search != null || k.count > 0 || k.gone) return false;
            string id = k.ch.id;
            if (id == "chorist") { revealSurv = 6; AU.lullaby(); msg("Реквием Chorister… отзвук выдаёт всех выживших", "#c9a0ff"); }
            else if (id == "huntsman") { if (k.carry != null) return false; traps.Add(new Trap { x = k.x, y = k.y }); if (traps.Count > 3) traps.RemoveAt(0); AU.tone(300, 0.15f, "square", 0.15f); if (!k.bot) toast("Капкан установлен (" + traps.Count + "/3)"); }
            else if (id == "announcer")
            {
                var p = powerTarget(null); P best = null; float bd = 1e9f;
                foreach (var st in SPEAKER_T) { float x = st[0] * TS + 16, y = st[1] * TS + 16; float d = dxy(x, y, p.x, p.y); if (dxy(x, y, k.x, k.y) < 200) continue; if (d < bd) { bd = d; best = new P(x, y); } }
                if (best == null) return false; k.channel = k.channelMax = 1.1f; k.channelTo = best;
                AU.tone(523, 0.8f, "triangle", 0.15f * Math.Max(vAt(best.x, best.y, 600), vAt(k.x, k.y, 600))); AU.tone(659, 0.8f, "triangle", 0.1f * vAt(best.x, best.y, 600), new AU.O { delay = 0.2f }); fx.Add(new Fx { type = "speaker", x = best.x, y = best.y });
            }
            else if (id == "midnight") { outage = 8; AU.powerOff(); msg("Свет погас!", "#7fd8ff"); if (role == 's') shake = 0.3f; }
            else return false;
            k.powCd = k.ch.pow.cd; return true;
        }
        public void stunKiller(Killer k, float tt, Surv by)
        {
            if (by != null && by.item != null && by.item.type == "torch" && tt == 2.5f && by.__strobe) tt = 3.5f; // v3.6.2 strobe
            if (k.stun > 0 || k.gone) return; k.stun = tt; k.lunge = 0; k.charge = 0; k.search = null; k.unseen = 0; if (k.channel > 0 && k.channelTo != null) { k.x = k.channelTo.x; k.y = k.channelTo.y; k.channelTo = null; }
            k.channel = 0;
            if (k.carry != null) dropCarried(k, false);
            if (k.bot) { k.ai.state = "hunt"; k.ai.huntT = 3; }
            if (by == you) stats.stuns++;
            if (k.count > 0) k.count = 0;
            msg(kName(k) + " " + (by != null ? "ослеплён!" : "оглушён!"), "#ffe27a");
            if (!k.bot) { flash = 1; shake = 0.3f; }
        }
        Killer flashHits(Surv s, float range, float half)
        {
            foreach (var k in killers) { if (k.gone) continue; float d = dist(s, k); if (d > range) continue; float a = atan2(k.y - s.y, k.x - s.x); if (Mathf.Abs(angDiff(s.face, a)) > half) continue; if (los(s.x, s.y, k.x, k.y)) return k; }
            return null;
        }
        // ---------------- abilities & items ----------------
        public bool useAbility(Surv s)
        {
            if (s.abCd > 0 || s.state != "normal" || s.cocoon > 0 || s.chan != null) return false;
            string id = s.ch.id; bool ok = true;
            if (id == "marina")
            {
                var g = nearG(gens, s, 64, q => !q.done); if (g == null || power) { if (s == you) toast("Нужно стоять у генератора"); return false; }
                if (s == you && Minigame.MG != null && Minigame.MG.gen == g) Minigame.ForceWin(); else genStepComplete(g, s); AU.spark(); fx.Add(new Fx { type = "ring", x = g.x, y = g.y, col = "#ffd45a" });
            }
            else if (id == "artem") { s.boost = 4; s.stamina = 1; s.exhausted = false; AU.whoosh(); }
            else if (id == "lida")
            {
                int n = 0; foreach (var o in surv) { if (dist(o, s) > 150) continue; if (o.state == "normal" && o.hp < o.maxHp) { o.hp = Math.Min(o.maxHp, o.hp + 1); n++; } else if (o.state == "downed") { revive(o, s); n++; } }
                AU.heal(); fx.Add(new Fx { type = "ring", x = s.x, y = s.y, col = "#7fffd0", r = 150 }); if (s == you && n == 0) toast("Никого не нужно лечить, но забота засчитана");
            }
            else if (id == "gleb") { s.invis = 6; AU.tone(200, 0.6f, "sine", 0.1f, new AU.O { slide = 80 }); foreach (var kk in killers) if (kk.bot && kk.ai.tgt == s) { kk.ai.tgt = null; kk.ai.state = "hunt"; kk.ai.huntT = 2; } }
            else if (id == "ksenia") { AU.flash(); fx.Add(new Fx { type = "flash", x = s.x + Mathf.Cos(s.face) * 30, y = s.y + Mathf.Sin(s.face) * 30, r = 220 }); var hk = flashHits(s, 210, 0.7f); if (hk != null) stunKiller(hk, 3, s); if (s == you) flash = Math.Max(flash, 0.35f); }
            else if (id == "pavel") { revealKiller = 8; AU.tone(800, 0.1f, "square", 0.1f); AU.noise(0.5f, 0.15f, new AU.O { f = 2000, q = 0.5f, delay = 0.1f }); msg(s.ch.name + ": «Вижу его!»", "#9fd0ff"); }
            if (ok) s.abCd = s.ch.abil.cd; return ok;
        }
        public bool useItem(Surv s)
        {
            if (s.item == null || s.ch.noItems || s.state != "normal" || s.cocoon > 0 || s.chan != null) return false;
            string tp = s.item.type;
            // v3.6.2: med and tool are channelled
            if (tp == "med")
            {
                Surv tgt = null; if (s.hp >= s.maxHp) { tgt = nearS(surv, s, 56, x => x != s && x.state == "downed"); if (tgt == null) { if (s == you) toast("Ты цел — аптечка пока не нужна"); return false; } }
                if (s.bot) { var k = nearestKiller(s); if (k != null && !k.gone && k.stun <= 0 && dist(s, k) < 260) return false; }
                s.chan = new Chan { type = "imed", dur = DB.IT_MED_T, tgt = tgt }; s.act = null; s.sprint = false; if (s.bot) s.ai.repairGen = null;
                AU.click(); if (s == you) toast("Аптечка: вскрываешь и перевязываешь… 4,5 с. Не двигайся!", 1600); return true;
            }
            if (tp == "tool")
            {
                var g = nearG(gens, s, 64, q => !q.done); if (g == null || power) { if (s == you) toast("Подойди к генератору"); return false; }
                s.chan = new Chan { type = "itool", dur = DB.IT_TOOL_T, gen = g }; s.act = null; s.sprint = false; AU.click(); if (s == you) toast("Открываешь ящик с инструментами… 2,5 с", 1400); return true;
            }
            bool used = true;
            if (tp == "torch") { s.__strobe = true; AU.flash(); fx.Add(new Fx { type = "cone", x = s.x, y = s.y, a = s.face }); var hk = flashHits(s, 230, 0.5f); if (hk != null) stunKiller(hk, 2.5f, s); s.__strobe = false; }
            else if (tp == "decoy") { float d = castRay(s.x, s.y, s.face, 180, null) - 14; decoys.Add(new Decoy { x0 = s.x, y0 = s.y, x = s.x + Mathf.Cos(s.face) * d, y = s.y + Mathf.Sin(s.face) * d, by = s }); AU.whoosh(); }
            if (used) { s.item.uses--; if (s.item.uses <= 0) s.item = null; }
            return used;
        }
        public static bool isItemChan(Chan c) => c != null && (c.type == "imed" || c.type == "itool");
        public void chanStop(Surv s, string why)
        {
            var c = s.chan; if (c == null) return; s.chan = null;
            if (isItemChan(c) && s == you) toast((why == "hit" ? "Удар! " : "") + (c.type == "imed" ? "Перевязка прервана" : "Ящик не открыт"), 1300);
        }
        void chanUpdate(Surv s, float dt) // v32SurvT + v3.6.2 item channel completion
        {
            var c = s.chan; if (!isItemChan(c)) return;
            if (s.state != "normal" || s.cocoon > 0 || s.trapped > 0 || over) { chanStop(s, "state"); return; }
            c.t += dt; c.beat -= dt;
            if (c.type == "imed" && random() < dt * 2) AU.noise(0.05f, 0.05f * Math.Max(0.2f, vAt(s.x, s.y, 300)), new AU.O { f = 3000, q = 0.6f });
            if (c.t < c.dur) return; s.chan = null; if (s.item == null) return;
            if (c.type == "imed")
            {
                var o = c.tgt;
                if (o != null) { if (o.state == "downed" && dist(o, s) < 80) revive(o, s); else { if (s == you) toast("Союзник уже не здесь"); return; } }
                else if (s.hp < s.maxHp) { s.hp++; AU.heal(); } else return;
                if (s == you) toast(o != null ? "Союзник поднят!" : "Перевязано: +1 здоровье", 1200);
            }
            else
            {
                var g = c.gen; if (g == null || g.done || power || distP(s, g.x, g.y) > 90) { if (s == you) toast("Генератор далеко"); return; }
                if (s == you && Minigame.MG != null && Minigame.MG.gen == g) Minigame.ForceWin(); else genAddProgress(g, 0.25f, s); AU.spark();
            }
            s.item.uses--; if (s.item.uses <= 0) s.item = null;
        }
        public bool litByFlashlight(Killer k)
        {
            foreach (var s in surv)
            {
                if (s.state != "normal") continue; float d = dist(s, k); float len = 255 * s.ch.light * (outage > 0 ? 0.55f : 1); if (d > len) continue;
                float half = s.ch.id == "pavel" ? 0.62f : 0.5f; if (d > 40 && Mathf.Abs(angDiff(s.face, atan2(k.y - s.y, k.x - s.x))) > half) continue; if (los(s.x, s.y, k.x, k.y)) return true;
            }
            return false;
        }
        public static void Vib(int ms) { if (!Save.Vib) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }
    }
}
