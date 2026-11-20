// Port of h_mini.js — generator repair minigames «Провода», «Автомат» (Пицца-экспресс) and «Шкатулка».
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;

namespace WW
{
    public class Minigame
    {
        public static Minigame MG;
        public string type; public Gen gen; public float t, endT, flashErr, w, h; public string res; public int err;
        // wires
        public int[] wl, wr; public bool[] conn; public Drag drag; public class Drag { public int li, id; public float x, y; }
        // mbox
        public MB mb; public class MB { public float wind, spd, hot, note, acc; public float? ang; public int id = -999, ni; }
        public bool egg; public float eggT;
        // arcade
        public AR ar;
        public class Ent2 { public float x, y; public int[] dir = { 0, 0 }; public float think; }
        public class AR { public char[][] grid; public Ent2 hero, ghost; public List<Ent2> ghosts; public List<Vector2Int> pizzas; public int need, got; public Vector2Int exit; public float time, time0, pt, dmT; public string phase = "intro", why; public int[] want = { 0, 0 }, swipeWant, forceWant; public int dpadId = -999, swipeId = -999; public float swX, swY; public int[] dmap; public bool tent; }

        static readonly (string c, string d)[] WIRE_COLS = { ("#ff3b3b", "#7a0d0d"), ("#ffd23a", "#7a5a00"), ("#3b8bff", "#0a2f7a"), ("#3bff6a", "#0a6a24") };
        static readonly string[][] MAZES = {
            new[]{"################","#H....#....#..P#","#.##.##.##.#.#.#","#.#P...........#","#.#.##.##.####.#","#.....#G.#.....#","#.###.#..#.##P.#","#P..#........#.#","#.#.#.####.#.#.#","#.....E......P.#","################"},
            new[]{"################","#P.....##.....P#","#.###.#..#.###.#","#.#.........#..#","#...##.##.#...##","##.#.G......#..#","#..#.##.###.#.##","#.P#.........P.#","#.##.###.#.###.#","#H.....E.......#","################"},
            new[]{"################","#..P...#...P...#","#.##.#.#.#.##.##","#.#..#...#..#..#","#.#.###.###.#.##","#H....#G#......#","#.#.#.#.#.#.#..#","#.#.#.....#.#P.#","#...#.###.#.#.##","#P.....E.......#","################"},
        };
        static readonly Dictionary<string, string[]> SPR = new Dictionary<string, string[]> {
            {"hero", new[]{"..rrrr..",".rrrrrrr","..ffff..","..fkfk..","..ffff..",".bbbbbb.","f.bbbb.f","..k..k.."}},
            {"hip", new[]{".hh..hh.","hhhhhhhh","hwkhhwkh","hhhhhhhh","hffffffh","hfkffkfh",".hhhhhh.",".h.hh.h."}},
            {"ghost", new[]{".p....p.",".pppppp.","pppppppp","pwwppwwp","pwkppwkp","pppppppp","pmmmmmmp","p.p.pp.p"}},
            {"pizza", new[]{"oooooooo",".yyryyy.",".yyyyry.","..ryyy..","..yyyy..","...yr...","...yy...","....y..."}},
            {"door", new[]{"gggggggg","g......g","g.gggg.g","g.g..g.g","g.g..g.g","g.g.yg.g","g.g..g.g","gggggggg"}},
        };
        static readonly Dictionary<char, string> PAL = new Dictionary<char, string> { { 'r', "#e83a3a" }, { 'f', "#f2c09a" }, { 'k', "#111" }, { 'b', "#3a6aff" }, { 'p', "#9a5ae0" }, { 'w', "#fff" }, { 'm', "#eee" }, { 'o', "#c8782a" }, { 'y', "#ffd34a" }, { 'g', "#3aff7a" }, { 'h', "#9a8ac8" } };
        public static readonly float[] FB_MEL = { 523, 587, 523, 440, 440, 440, 392, 440, 466, 440, 0, 466, 392, 523, 440, 0, 349, 294, 392, 262, 0, 0 };
        public const float MB_JAM = 13;

        public static void Open(string type, Gen gen)
        {
            var G = Game.G; if (MG != null || G == null || G.you.kind != 's') return;
            var you = (Surv)G.you; you.repairing = gen; you.noiseT = 1; you.act = null;
            var m = new Minigame { type = type, gen = gen }; MG = m;
            float wpx = UI.W, hpx = UI.H, w, h;
            if (type == "wires") { h = Math.Min(hpx * 0.84f, 330); w = Math.Min(wpx * 0.6f, h * 1.45f); }
            else if (type == "mbox") { h = Math.Min(hpx * 0.86f, 340); w = Math.Min(wpx * 0.6f, h * 1.25f); }
            else { h = Math.Min(hpx * 0.93f, 380); w = Math.Min(wpx * 0.62f, h * 0.98f); }
            m.w = w; m.h = h;
            if (type == "wires") { m.wl = shuffle(new List<int> { 0, 1, 2, 3 }).ToArray(); m.wr = shuffle(new List<int> { 0, 1, 2, 3 }).ToArray(); m.conn = new bool[4]; }
            else if (type == "mbox") m.mb = new MB();
            else
            {
                var mz = pick(MAZES.ToList()); var grid = mz.Select(r => r.ToCharArray()).ToArray(); var ps = new List<Vector2Int>(); Vector2Int hero = default, ghost = default, exit = default;
                for (int y = 0; y < grid.Length; y++) for (int x = 0; x < grid[y].Length; x++) { char ch = grid[y][x]; if (ch == 'P') ps.Add(new Vector2Int(x, y)); if (ch == 'H') hero = new Vector2Int(x, y); if (ch == 'G') ghost = new Vector2Int(x, y); if (ch == 'E') exit = new Vector2Int(x, y); if (ch != '#') grid[y][x] = '.'; }
                shuffle(ps);
                var a = new AR { grid = grid, hero = new Ent2 { x = hero.x, y = hero.y }, ghost = new Ent2 { x = ghost.x, y = ghost.y }, pizzas = ps.Take(4).ToList(), need = 4, exit = exit, time = 26, time0 = 26 };
                a.ghosts = new List<Ent2> { a.ghost }; m.ar = a;
            }
            AU.click();
        }
        public float Partial() { if (type == "wires") return conn.Count(b => b) / 4f; if (type == "mbox") return mb.wind; return ar.got / (float)(ar.need + 1); }
        public static void Close(string reason)
        {
            if (MG == null) return; var G = Game.G; var g = MG.gen; float p = MG.Partial(); string type = MG.type;
            MG = null; if (G != null && G.you is Surv ys) ys.repairing = null;
            if (G == null || g.done) return;
            float stepStart = Mathf.Floor(g.prog / 0.5f + 1e-6f) * 0.5f;
            if (reason == "success") { G.mgCount[type] = G.mgCount[type] + 1; G.genStepComplete(g, G.you); if (!g.done) G.toast("Этап ремонта готов! Ещё " + (g.mgNext == "wires" ? "«Провода»" : g.mgNext == "mbox" ? "«Шкатулка»" : "«Автомат»")); }
            else if (reason == "fail") { G.makeNoise(g.x, g.y, 620, "fail", G.you); AU.zap(); G.fx.Add(new Fx { type = "spark", x = g.x, y = g.y }); g.prog = Math.Max(stepStart, g.prog - 0.03f); G.toast("Сбой! Громкий шум мог привлечь аниматроника…", 2200); G.shake = 0.3f; Game.Vib(100); }
            else { g.prog = Math.Min(stepStart + 0.45f, g.prog + 0.5f * p * 0.5f); if (reason == "cancel" && p > 0) G.toast("Ремонт прерван: сохранилась часть прогресса"); }
        }
        public static void ForceWin() { if (MG == null) return; MG.res = "success"; Close("success"); }
        // ---- wires ----
        (float lx, float rx, float[] rows) wGeom() { float top = 46, bot = 16; var rows = new float[4]; for (int i = 0; i < 4; i++) rows[i] = top + (i + 0.5f) * (h - top - bot) / 4; return (56, w - 56, rows); }
        public void Down(float px, float py, int id)
        {
            AU.init();
            if (type == "wires") { if (res != null) return; var gm = wGeom(); for (int i = 0; i < 4; i++) { if (conn[i]) continue; if (dxy(px, py, gm.lx, gm.rows[i]) < 34 && px < gm.lx + 30) { drag = new Drag { li = i, x = px, y = py, id = id }; AU.click(); return; } } }
            else if (type == "mbox") { if (res != null) return; mb.id = id; mb.ang = atan2(py - h * 0.55f, px - w * 0.5f); }
            else { var a = ar; var dp = arDpad(); if (dxy(px, py, dp.x, dp.y) < dp.r * 1.6f) { a.dpadId = id; arDpadSet(px, py); return; } a.swipeId = id; a.swX = px; a.swY = py; }
        }
        public void Move(float px, float py, int id)
        {
            if (type == "wires") { if (drag != null && drag.id == id) { drag.x = px; drag.y = py; } }
            else if (type == "mbox")
            {
                var b = mb; if (b.id != id || res != null) return; float a = atan2(py - h * 0.55f, px - w * 0.5f);
                if (hypot(px - w * 0.5f, py - h * 0.55f) < 14) { b.ang = a; return; }
                float d = angDiff(b.ang ?? a, a); b.ang = a; if (d > 0) { b.wind = Math.Min(1, b.wind + d / (TAU * 4)); b.acc += d; } else b.acc += d * 0.3f;
            }
            else { var a = ar; if (a.dpadId == id) arDpadSet(px, py); else if (a.swipeId == id) { float dx = px - a.swX, dy = py - a.swY; if (hypot(dx, dy) > 14) { a.want = a.swipeWant = Math.Abs(dx) > Math.Abs(dy) ? new[] { Math.Sign(dx), 0 } : new[] { 0, Math.Sign(dy) }; a.swX = px; a.swY = py; } } }
        }
        public void Up(float px, float py, int id)
        {
            var G = Game.G;
            if (type == "wires")
            {
                var d = drag; if (d == null || d.id != id) return; drag = null; var gm = wGeom();
                for (int j = 0; j < 4; j++)
                {
                    if (dxy(px, py, gm.rx, gm.rows[j]) < 38)
                    {
                        int lcol = wl[d.li], rcol = wr[j];
                        if (lcol == rcol) { conn[d.li] = true; AU.click(); AU.tone(880, 0.1f, "square", 0.08f); if (conn.All(b => b)) { res = "success"; endT = 0.55f; AU.chime(); } }
                        else { err++; flashErr = 0.4f; AU.zap(); G.makeNoise(gen.x, gen.y, 300, "mgerr", G.you); Game.Vib(60); if (err >= 3) { res = "fail"; endT = 0.5f; } }
                        return;
                    }
                }
            }
            else if (type == "mbox") { if (mb.id == id) mb.id = -999; }
            else { var a = ar; if (a.dpadId == id) { a.dpadId = -999; a.want = new[] { 0, 0 }; } if (a.swipeId == id) a.swipeId = -999; }
        }
        // ---- arcade ----
        (float mq, float deck, float sx, float sy, float sw, float sh) arLayout() { float mq = Mathf.Round(h * 0.12f), deck = Mathf.Round(h * 0.2f); float sh = h - mq - deck - 26, sw = sh * 4 / 3; if (sw > w - 40) { sw = w - 40; sh = sw * 0.75f; } return (mq, deck, (w - sw) / 2, mq + 12, sw, sh); }
        (float x, float y, float r) arDpad() { var L = arLayout(); return (w * 0.27f, h - L.deck / 2 - 4, Math.Min(L.deck * 0.42f, 30)); }
        void arDpadSet(float px, float py) { var d = arDpad(); float dx = px - d.x, dy = py - d.y; if (hypot(dx, dy) < 6) return; ar.want = Math.Abs(dx) > Math.Abs(dy) ? new[] { Math.Sign(dx), 0 } : new[] { 0, Math.Sign(dy) }; }
        static bool arOpen(AR a, int x, int y) => y >= 0 && y < a.grid.Length && x >= 0 && x < 16 && a.grid[y][x] != '#';
        static int R(float v) => (int)Math.Floor(v + 0.5f);
        static void arStep(AR a, Ent2 e, int[] want, float speed, float dt)
        {
            float rem = speed * dt; int guard = 0;
            while (rem > 1e-6f && guard++ < 6)
            {
                bool atC = Math.Abs(e.x - R(e.x)) < 1e-4f && Math.Abs(e.y - R(e.y)) < 1e-4f;
                if (atC)
                {
                    e.x = R(e.x); e.y = R(e.y);
                    if (want != null && (want[0] != 0 || want[1] != 0) && arOpen(a, (int)e.x + want[0], (int)e.y + want[1])) e.dir = new[] { want[0], want[1] };
                    else if (!arOpen(a, (int)e.x + e.dir[0], (int)e.y + e.dir[1])) { e.dir = new[] { 0, 0 }; return; }
                    if (e.dir[0] == 0 && e.dir[1] == 0) return;
                }
                else if (want != null && (want[0] != 0 || want[1] != 0) && want[0] == -e.dir[0] && want[1] == -e.dir[1]) e.dir = new[] { want[0], want[1] };
                float nx = e.dir[0] > 0 ? Mathf.Floor(e.x + 1e-6f) + 1 : e.dir[0] < 0 ? Mathf.Ceil(e.x - 1e-6f) - 1 : e.x;
                float ny = e.dir[1] > 0 ? Mathf.Floor(e.y + 1e-6f) + 1 : e.dir[1] < 0 ? Mathf.Ceil(e.y - 1e-6f) - 1 : e.y;
                float d = Math.Abs(nx - e.x) + Math.Abs(ny - e.y); float st = Math.Min(rem, d);
                e.x += e.dir[0] * st; e.y += e.dir[1] * st; rem -= st;
            }
        }
        static int[] arDistMap(AR a, int tx, int ty)
        {
            int H = a.grid.Length; var m = Enumerable.Repeat(999, 16 * H).ToArray(); var q = new Queue<Vector2Int>(); q.Enqueue(new Vector2Int(tx, ty)); m[ty * 16 + tx] = 0;
            while (q.Count > 0) { var c = q.Dequeue(); foreach (var d in M.N4o) { int nx = c.x + d[0], ny = c.y + d[1]; if (!arOpen(a, nx, ny)) continue; if (m[ny * 16 + nx] > m[c.y * 16 + c.x] + 1) { m[ny * 16 + nx] = m[c.y * 16 + c.x] + 1; q.Enqueue(new Vector2Int(nx, ny)); } } }
            return m;
        }
        void updateArcade(float dt)
        {
            var a = ar; a.pt += dt; var G = Game.G;
            if (a.phase == "intro") { if (a.pt > 1.4f) { a.phase = "play"; a.pt = 0; AU.blip(660, 0.1f); AU.blip(990, 0.12f); } return; }
            if (a.phase != "play") { if (a.pt > 1.0f) Close(a.phase == "win" ? "success" : "fail"); return; }
            int[] want = { 0, 0 }; int kx = Math.Sign(IN.kx), ky = Math.Sign(IN.ky);
            if (a.dpadId != -999) want = a.want;
            else if (kx != 0 || ky != 0) { want = kx != 0 ? new[] { kx, 0 } : new[] { 0, ky }; a.want = want; }
            else if (hypot(IN.mx, IN.my) > 0.4f) { want = Math.Abs(IN.mx) > Math.Abs(IN.my) ? new[] { Math.Sign(IN.mx), 0 } : new[] { 0, Math.Sign(IN.my) }; a.want = want; }
            else if (a.swipeWant != null) want = a.swipeWant;
            if (a.forceWant != null) want = a.forceWant;
            arStep(a, a.hero, want, 5.6f, dt);
            int hx = R(a.hero.x), hy = R(a.hero.y);
            for (int i = a.pizzas.Count - 1; i >= 0; i--) { var p = a.pizzas[i]; if (Math.Abs(a.hero.x - p.x) < 0.5f && Math.Abs(a.hero.y - p.y) < 0.5f) { a.pizzas.RemoveAt(i); a.got++; AU.blip(880 + a.got * 110, 0.08f, 0.12f); AU.blip(1320 + a.got * 110, 0.08f, 0.1f); if (a.got >= a.need) AU.blip(1760, 0.15f, 0.1f); } }
            if (a.got >= a.need && Math.Abs(a.hero.x - a.exit.x) < 0.5f && Math.Abs(a.hero.y - a.exit.y) < 0.5f) { a.phase = "win"; a.pt = 0; float[] fs = { 523, 659, 784, 1046, 1318 }; for (int i = 0; i < fs.Length; i++) AU.tone(fs[i], 0.12f, "square", 0.1f, new AU.O { delay = i * 0.08f }); return; }
            a.dmT -= dt; if (a.dmT <= 0 || a.dmap == null) { a.dmT = 0.25f; a.dmap = arDistMap(a, hx, hy); }
            bool caught = false;
            foreach (var g in a.ghosts)
            {
                int[] gw = null;
                if (a.pt > 0.8f)
                {
                    int gx = R(g.x), gy = R(g.y); float best = 1e9f;
                    foreach (var d in M.N4o)
                    {
                        if (!arOpen(a, gx + d[0], gy + d[1])) continue; float v = a.dmap[(gy + d[1]) * 16 + gx + d[0]]; if (d[0] == -g.dir[0] && d[1] == -g.dir[1]) v += 1.5f;
                        int sd = Save.SetDiff; v += random() * (a.tent ? 2.6f : sd == 0 ? 3 : sd == 1 ? 1.6f : 0.6f); if (v < best) { best = v; gw = new[] { d[0], d[1] }; }
                    }
                    arStep(a, g, gw, G.diff.ghost * (a.tent ? 0.72f : 1), dt);
                }
                if (Math.Abs(g.x - a.hero.x) + Math.Abs(g.y - a.hero.y) < 0.7f) caught = true;
            }
            float[] lose = { 400, 300, 200, 120 };
            if (caught) { a.phase = "lose"; a.pt = 0; a.why = "caught"; for (int i = 0; i < 4; i++) AU.tone(lose[i], 0.16f, "square", 0.12f, new AU.O { delay = i * 0.12f }); return; }
            a.time -= dt; if (a.time <= 0) { a.phase = "lose"; a.pt = 0; a.why = "time"; for (int i = 0; i < 4; i++) AU.tone(lose[i], 0.16f, "square", 0.12f, new AU.O { delay = i * 0.12f }); }
            if (Mathf.Floor(a.time) != Mathf.Floor(a.time + dt) && a.time < 6) AU.blip(440, 0.05f, 0.06f);
        }
        void updateMbox(float dt)
        {
            var b = mb; var G = Game.G;
            if (res != null) { endT -= dt; if (endT <= 0) Close(res); return; }
            float inst = b.acc / Math.Max(dt, 1e-3f); b.acc = 0; b.spd += (inst - b.spd) * Math.Min(1, dt * 6);
            if (b.spd > MB_JAM) { b.hot += dt; if (b.hot > 0.55f) { b.hot = 0; b.spd = 0; err++; flashErr = 0.45f; b.wind = Math.Max(0, b.wind - 0.18f); AU.zap(); G.makeNoise(gen.x, gen.y, 300, "mgerr", G.you); Game.Vib(60); if (err >= 3) { res = "fail"; endT = 0.5f; } } }
            else b.hot = Math.Max(0, b.hot - dt * 1.5f);
            b.note += b.spd > 1 ? dt * b.spd / 5 : 0; if (b.note > 1) { b.note = 0; float f = FB_MEL[b.ni++ % FB_MEL.Length]; if (f > 0) AU.musicBoxNote(f, 0.05f); }
            if (b.wind >= 1 && res == null) { res = "success"; endT = 0.6f; AU.chime(); if (err == 0) { egg = true; endT = 1.6f; Save.IncStat("mboxPerfect"); G.toast("Пам-пам… крышка распахнулась. Кто-то улыбнулся тебе из шкатулки", 2200); } }
        }
        public bool warn;
        public static void Update(float dt)
        {
            var m = MG; if (m == null) return; var G = Game.G; m.t += dt; m.flashErr = Math.Max(0, m.flashErr - dt);
            var you = (Surv)G.you;
            if (m.gen.done || you.state != "normal") { Close("cancel"); return; }
            var k = G.nearestKiller(you); float d = Game.dist(you, k); m.warn = d < 300 && G.beat > 0.3f;
            if (m.type == "wires") { if (m.res != null) { m.endT -= dt; if (m.endT <= 0) Close(m.res); } }
            else if (m.type == "mbox") m.updateMbox(dt);
            else m.updateArcade(dt);
        }

        // ================= render =================
        static void symbol(Cv c, int i, float x, float y, float s)
        {
            c.beginPath();
            if (i == 0) c.arc(x, y, s, 0, TAU);
            else if (i == 1) { c.moveTo(x, y - s); c.lineTo(x + s, y + s * .8f); c.lineTo(x - s, y + s * .8f); c.closePath(); }
            else if (i == 2) c.rect(x - s * .85f, y - s * .85f, s * 1.7f, s * 1.7f);
            else { for (int k = 0; k < 10; k++) { float a = k / 10f * TAU - Mathf.PI / 2, r = k % 2 == 1 ? s * .45f : s * 1.1f; c.lineTo(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r); } c.closePath(); }
            c.fill();
        }
        static void wirePath(Cv c, float x1, float y1, float x2, float y2) { float mx = (x1 + x2) / 2; c.beginPath(); c.moveTo(x1, y1); c.bezierCurveTo(mx, y1 + 30, mx, y2 + 30, x2, y2); }
        static void wireStroke(Cv c, string d, string col) { c.strokeCol = d; c.lineWidth = 11; c.stroke(); c.strokeCol = col; c.lineWidth = 7; c.stroke(); }
        public void Render(Cv c, float t)
        {
            // frame (#mg box-shadow)
            c.fillStyle = new Color(0, 0, 0, 0.9f); for (int i = 0; i < 3; i++) { c.globalAlpha = 0.25f; c.beginPath(); c.rrect(-6 - i * 6, -6 - i * 6, w + 12 + i * 12, h + 12 + i * 12, 18 + i * 6); c.fill(); }
            c.globalAlpha = 1; c.fillCol = warn ? "#a00" : "#000"; c.beginPath(); c.rrect(-3, -3, w + 6, h + 6, 16); c.fill();
            if (warn) { c.fillRadial(w / 2, h / 2, Math.Max(w, h) * 0.45f, Math.Max(w, h) * 0.75f, Math.Max(w, h) * 0.75f, new Cv.Stop(0, new Color(1, 0, 0, 0)), new Cv.Stop(0.3f, new Color(1, 0, 0, 0.35f)), new Cv.Stop(1, new Color(1, 0, 0, 0))); c.fillCol = "#a00"; c.beginPath(); c.rrect(-3, -3, w + 6, h + 6, 16); c.fill(); }
            if (type == "mbox") { RenderMbox(c, t); return; }
            if (type == "wires") RenderWires(c, t); else RenderArcade(c, t);
        }
        void RenderWires(Cv c, float t)
        {
            c.save(); c.clipRect(0, 0, w, h);
            c.beginPath(); c.rrect(0, 0, w, h, 14); c.fillCol = "#40464c"; c.fill();
            c.fillLinear(0, 14, w, h - 28, true, 0, h, new Cv.Stop(0, "#40464c"), new Cv.Stop(1, "#1b1e21"));
            c.fillCol = "#1b1e21"; c.beginPath(); c.rrect(0, h - 28, w, 28, 14); c.fill();
            c.save(); c.clipRect(0, 0, w, 28);
            for (float x = -20; x < w; x += 22) { c.fillCol = "#e8b400"; c.beginPath(); c.moveTo(x, 0); c.lineTo(x + 11, 0); c.lineTo(x + 11 - 12, 28); c.lineTo(x - 12, 28); c.fill(); }
            c.restore(); c.save(); c.clipRect(0, 0, w, h);
            c.fillCol = "#111"; c.globalAlpha = .75f; c.fillRect(0, 0, w, 28); c.globalAlpha = 1;
            c.fillCol = "#ffe9b0"; c.font = "bold 14px sans-serif"; c.textAlign = "left"; c.textBaseline = "middle"; c.fillText("⚡ ЩИТОК ПИТАНИЯ — «ПРОВОДА»", 14, 15);
            c.textAlign = "right"; c.fillCol = err > 0 ? "#ff6a6a" : "#9f9"; c.fillText("ошибки: " + err + "/3", w - 70, 15);
            c.fillCol = "#14171a"; c.beginPath(); c.rrect(10, 34, w - 20, h - 44, 10); c.fill();
            c.fillCol = "#777"; foreach (var pt in new[] { (18f, 40f), (w - 18, 40f), (18f, h - 16), (w - 18, h - 16) }) { c.beginPath(); c.arc(pt.Item1, pt.Item2, 3, 0, TAU); c.fill(); }
            c.fillStyle = new Color(1, 1, 1, .05f); c.font = "bold 26px sans-serif"; c.textAlign = "center"; c.fillText("ВЫСОКОЕ НАПРЯЖЕНИЕ", w / 2, h / 2 + 4);
            var gm = wGeom();
            for (int i = 0; i < 4; i++)
            {
                var col = WIRE_COLS[wl[i]]; float y = gm.rows[i];
                c.lineCap = "round"; c.beginPath(); c.moveTo(0, y); c.lineTo(gm.lx, y); c.strokeCol = col.d; c.lineWidth = 13; c.stroke(); c.strokeCol = col.c; c.lineWidth = 9; c.stroke();
                c.strokeStyle = new Color(1, 1, 1, .35f); c.lineWidth = 2; c.beginPath(); c.moveTo(0, y - 2); c.lineTo(gm.lx, y - 2); c.stroke();
                c.fillCol = "#8a8f94"; c.fillRect(gm.lx - 4, y - 11, 18, 22); c.fillCol = "#c8a050"; c.fillRect(gm.lx + 12, y - 4, 8, 8);
                c.fillCol = "#fff"; symbol(c, wl[i], gm.lx + 4, y, 5);
            }
            for (int j = 0; j < 4; j++)
            {
                int ci = wr[j]; var col = WIRE_COLS[ci]; float y = gm.rows[j]; bool lit = conn[Array.IndexOf(wl, ci)];
                c.fillCol = "#2a2e33"; c.fillRect(gm.rx - 14, y - 14, 44, 28); c.strokeCol = "#555"; c.lineWidth = 1; c.lineCap = "butt"; c.strokeRect(gm.rx - 14, y - 14, 44, 28);
                c.fillCol = "#000"; c.beginPath(); c.arc(gm.rx, y, 7, 0, TAU); c.fill();
                c.fillCol = lit ? col.c : col.d; c.beginPath(); c.arc(gm.rx + 18, y, 7, 0, TAU); c.fill();
                if (lit) { var cc = JS.col(col.c); c.fillRadial(gm.rx + 18, y, 1, 22, 22, new Cv.Stop(0, cc), new Cv.Stop(1, new Color(0, 0, 0, 0))); }
                c.fillCol = col.c; symbol(c, ci, w - 12, y, 5);
            }
            for (int i = 0; i < 4; i++) { if (!conn[i]) continue; int ci = wl[i]; int j = Array.IndexOf(wr, ci); var col = WIRE_COLS[ci]; c.lineCap = "round"; wirePath(c, gm.lx + 18, gm.rows[i], gm.rx, gm.rows[j]); wireStroke(c, col.d, col.c); }
            if (drag != null)
            {
                int i = drag.li; var col = WIRE_COLS[wl[i]]; c.lineCap = "round"; wirePath(c, gm.lx + 18, gm.rows[i], drag.x, drag.y); wireStroke(c, col.d, col.c); c.fillCol = "#c8a050"; c.beginPath(); c.arc(drag.x, drag.y, 7, 0, TAU); c.fill();
                if (random() < 0.3f) { c.fillCol = "#fff"; c.fillRect(drag.x + rnd(-8, 8), drag.y + rnd(-8, 8), 2, 2); }
            }
            if (!conn.Any(b => b) && drag == null && this.t < 4) { c.fillStyle = new Color(1, 1, 1, 0.5f + 0.4f * Mathf.Sin(t * 5)); c.font = "bold 13px sans-serif"; c.textAlign = "center"; c.fillText("Тяни провод слева к гнезду того же цвета →", w / 2, gm.rows[0] - 22); }
            if (res == "success") { c.fillStyle = new Color(60 / 255f, 1, 120 / 255f, .18f); c.fillRect(0, 0, w, h); c.fillCol = "#9fffb0"; c.font = "bold 26px sans-serif"; c.textAlign = "center"; c.fillText("ГОТОВО!", w / 2, h / 2); }
            if (res == "fail") { c.fillStyle = new Color(1, 40 / 255f, 40 / 255f, .3f); c.fillRect(0, 0, w, h); c.fillCol = "#fff"; c.font = "bold 26px sans-serif"; c.textAlign = "center"; c.fillText("КОРОТКОЕ ЗАМЫКАНИЕ!", w / 2, h / 2); }
            if (flashErr > 0) { c.fillStyle = new Color(1, 50 / 255f, 50 / 255f, flashErr); c.fillRect(0, 0, w, h); }
            if (random() < 0.02f) { c.fillStyle = new Color(0, 0, 0, .35f); c.fillRect(0, 0, w, h); }
            c.restore(); c.restore();
        }
        // the 128×96 low-res arcade screen is drawn as crisp pixels scaled into the screen rect
        float lsx, lsy, lk; Cv lcv;
        void LR(float x, float y, float ww, float hh, string col) { lcv.fillCol = col; lcv.fillRect(lsx + x * lk, lsy + y * lk, ww * lk, hh * lk); }
        void Spr(string name, float x, float y, string alt)
        {
            var s = SPR[name];
            for (int j = 0; j < 8; j++) for (int i = 0; i < 8; i++) { char ch = s[j][i]; if (ch == '.') continue; string col = PAL[ch]; if (alt != null && ch == 'g') col = "#555"; if (alt == "blink" && ch == 'k') col = "#f00"; LR(x + i, y + j, 1, 1, col); }
        }
        void LText(string txt, float x, float y, string col, string align)
        {
            lcv.fillCol = col; lcv.font = (7 * lk).ToString(System.Globalization.CultureInfo.InvariantCulture) + "px monospace"; lcv.textBaseline = "top"; lcv.textAlign = align; lcv.fillText(txt, lsx + x * lk, lsy + y * lk);
        }
        void RenderArcadeLow(Cv c, float t, float sx, float sy, float sw, float sh)
        {
            var a = ar; lcv = c; lsx = sx; lsy = sy; lk = sw / 128f;
            LR(0, 0, 128, 96, "#000");
            LText(a.tent ? "ШАТЁР HIPPO" : "ПИЦЦА " + a.got + "/" + a.need, 1, 0, "#ffd34a", "left");
            float tf = Math.Max(0, a.time / (a.time0 > 0 ? a.time0 : 26)); LR(70, 2, 56, 4, "#333"); LR(70, 2, 56 * tf, 4, tf < 0.25f ? "#f33" : "#3f8");
            for (int y = 0; y < a.grid.Length; y++) for (int x = 0; x < 16; x++)
                {
                    if (a.grid[y][x] != '#') continue; float px = x * 8, py = 8 + y * 8; LR(px, py, 8, 8, "#14148a");
                    if (!arOpen(a, x, y - 1) || y == 0) { } else LR(px, py, 8, 1, "#3a3aff");
                    if (arOpen(a, x, y + 1)) LR(px, py + 7, 8, 1, "#3a3aff"); if (arOpen(a, x - 1, y)) LR(px, py, 1, 8, "#3a3aff"); if (arOpen(a, x + 1, y)) LR(px + 7, py, 1, 8, "#3a3aff");
                }
            bool on = a.got >= a.need; Spr("door", a.exit.x * 8, 8 + a.exit.y * 8, on ? (Mathf.FloorToInt(t * 6) % 2 == 1 ? null : "x") : "x");
            foreach (var p in a.pizzas) Spr("pizza", p.x * 8, 8 + p.y * 8 + (Mathf.FloorToInt(t * 4 + p.x) % 2), null);
            Spr("hero", Mathf.Round(a.hero.x * 8), 8 + Mathf.Round(a.hero.y * 8), null);
            foreach (var g in a.ghosts) Spr(a.tent ? "hip" : "ghost", Mathf.Round(g.x * 8), 8 + Mathf.Round(g.y * 8), Mathf.FloorToInt(t * 3) % 2 == 1 ? "blink" : null);
            if (a.phase == "intro") { c.fillStyle = new Color(0, 0, 0, .7f); c.fillRect(sx + 10 * lk, sy + 34 * lk, 108 * lk, 28 * lk); LText(a.tent ? "НАЙДИ ВЫХОД!" : "СОБЕРИ 4 ПИЦЦЫ", 64, 38, "#fff", "center"); LText(a.tent ? "НЕ ПОПАДИСЬ БЕГЕМОТИКАМ" : "И ДОСТАВЬ К ДВЕРИ!", 64, 50, "#3f8", "center"); }
            else if (a.phase == "win") { c.fillStyle = new Color(0, 0, 0, .7f); c.fillRect(sx + 10 * lk, sy + 38 * lk, 108 * lk, 18 * lk); LText("ДОСТАВЛЕНО!", 64, 43, "#3f8", "center"); }
            else if (a.phase == "lose") { c.fillStyle = new Color(0, 0, 0, .75f); c.fillRect(sx + 10 * lk, sy + 34 * lk, 108 * lk, 28 * lk); LText("ИГРА ОКОНЧЕНА", 64, 38, "#f33", "center"); LText(a.why == "time" ? "ВРЕМЯ ВЫШЛО" : a.tent ? "БЕГЕМОТИКИ ПОЙМАЛИ" : "ТЕНЬ ПОЙМАЛА", 64, 50, "#fff", "center"); }
            else if (on && !a.tent) LText("К ДВЕРИ!", 64, 0, Mathf.FloorToInt(t * 4) % 2 == 1 ? "#3f8" : "#fff", "center");
        }
        void RenderArcade(Cv c, float t)
        {
            var a = ar; var L = arLayout();
            c.beginPath(); c.rrect(0, 0, w, h, 14); c.fillCol = "#16031f"; c.fill();
            c.save(); c.clipRect(4, 0, w - 8, h); c.fillLinear(0, 4, w / 2, h - 8, false, 0, w, new Cv.Stop(0, "#16031f"), new Cv.Stop(.5f, "#2c0a3c"), new Cv.Stop(1, "#16031f")); c.fillLinear(w / 2, 4, w / 2, h - 8, false, 0, w, new Cv.Stop(0, "#16031f"), new Cv.Stop(.5f, "#2c0a3c"), new Cv.Stop(1, "#16031f")); c.restore();
            c.strokeCol = "#ff3ad0"; c.lineWidth = 3; c.beginPath(); c.rrect(3, 3, w - 6, h - 6, 12); c.stroke(); c.strokeCol = "#3ae0ff"; c.lineWidth = 1.5f; c.beginPath(); c.rrect(8, 8, w - 16, h - 16, 9); c.stroke();
            c.fillLinear(14, 10, w - 28, L.mq - 4, true, 10, L.mq, new Cv.Stop(0, "#8a0a1a"), new Cv.Stop(1, "#3a0008"));
            float fl = 0.85f + 0.15f * Mathf.Sin(t * 9) + (random() < 0.03f ? -0.5f : 0);
            c.font = "bold " + Mathf.Round(L.mq * 0.48f) + "px Impact"; c.textAlign = "center"; c.textBaseline = "middle";
            string title = a.tent ? "СЧАСТЛИВЫЙ ДЕНЬ" : "ПИЦЦА-ЭКСПРЕСС"; float ty = 10 + (L.mq - 4) / 2 + 1;
            c.fillStyle = new Color(1, 176 / 255f, 0, 0.18f * Mathf.Clamp01(fl)); foreach (var o in new[] { (-2f, 0f), (2f, 0f), (0f, -2f), (0f, 2f), (-1.5f, -1.5f), (1.5f, 1.5f) }) c.fillText(title, w / 2 + o.Item1, ty + o.Item2);
            c.fillStyle = new Color(1, 210 / 255f, 60 / 255f, Mathf.Clamp01(fl)); c.fillText(title, w / 2, ty);
            c.fillCol = "#000"; c.beginPath(); c.rrect(L.sx - 8, L.sy - 8, L.sw + 16, L.sh + 16, 14); c.fill();
            c.save(); c.clipRect(L.sx, L.sy, L.sw, L.sh);
            RenderArcadeLow(c, t, L.sx, L.sy, L.sw, L.sh);
            c.fillStyle = new Color(0, 0, 0, .28f); for (float y = L.sy; y < L.sy + L.sh; y += 3) c.fillRect(L.sx, y, L.sw, 1.2f);
            c.fillRadial(L.sx + L.sw / 2, L.sy + L.sh / 2, L.sh * 0.3f, L.sw * 0.7f, L.sw * 0.75f, new Cv.Stop(0, new Color(0, 0, 0, 0)), new Cv.Stop(1, new Color(0, 0, 0, .65f)));
            c.fillStyle = new Color(1, 1, 1, .05f); c.beginPath(); c.ellipse(L.sx + L.sw * 0.3f, L.sy + L.sh * 0.2f, L.sw * 0.35f, L.sh * 0.12f, -0.3f, 0, TAU); c.fill();
            if (random() < 0.04f) { c.fillStyle = new Color(1, 1, 1, .06f); c.fillRect(L.sx, L.sy + random() * L.sh, L.sw, 6); }
            c.restore();
            float dy = h - L.deck - 6; c.fillCol = "#1a0622"; c.fillRect(14, dy, w - 28, L.deck); c.fillCol = "#3a1050"; c.fillRect(14, dy, w - 28, 4);
            var dp = arDpad(); c.fillCol = "#111"; float r = dp.r; c.fillRect(dp.x - r * 0.35f, dp.y - r, r * 0.7f, r * 2); c.fillRect(dp.x - r, dp.y - r * 0.35f, r * 2, r * 0.7f);
            var wd = a.want ?? new[] { 0, 0 }; c.fillCol = "#ff3ad0"; if (wd[0] != 0 || wd[1] != 0) { c.globalAlpha = .7f; c.fillRect(dp.x + wd[0] * r * 0.65f - r * 0.3f, dp.y + wd[1] * r * 0.65f - r * 0.3f, r * 0.6f, r * 0.6f); c.globalAlpha = 1; }
            c.fillCol = "#555"; foreach (var d in new[] { new[] { 0, -1 }, new[] { 0, 1 }, new[] { -1, 0 }, new[] { 1, 0 } }) { float x = d[0], y = d[1]; c.beginPath(); c.moveTo(dp.x + x * r * 0.9f, dp.y + y * r * 0.9f); c.lineTo(dp.x + x * r * 0.55f + y * r * 0.2f, dp.y + y * r * 0.55f + x * r * 0.2f); c.lineTo(dp.x + x * r * 0.55f - y * r * 0.2f, dp.y + y * r * 0.55f - x * r * 0.2f); c.fill(); }
            c.fillCol = "#e33"; c.beginPath(); c.arc(w * 0.66f, dp.y, r * 0.38f, 0, TAU); c.fill(); c.fillCol = "#ec3"; c.beginPath(); c.arc(w * 0.78f, dp.y - r * 0.2f, r * 0.38f, 0, TAU); c.fill();
            c.fillCol = "#b9a"; c.font = "bold 10px sans-serif"; c.textAlign = "center"; c.textBaseline = "middle"; c.fillText("ДЖОЙСТИК / СВАЙП", dp.x, h - 10); c.fillText("ВСТАВЬ ЖЕТОН", w * 0.72f, h - 10);
        }
        void RenderMbox(Cv c, float t)
        {
            var b = mb;
            c.beginPath(); c.rrect(0, 0, w, h, 14); c.fillCol = "#3a2418"; c.fill();
            c.fillLinear(0, 14, w, h - 28, true, 0, h, new Cv.Stop(0, "#3a2418"), new Cv.Stop(1, "#140a06")); c.fillCol = "#140a06"; c.beginPath(); c.rrect(0, h - 28, w, 28, 14); c.fill();
            c.fillCol = "#ffe0a8"; c.font = "bold 15px sans-serif"; c.textAlign = "center"; c.textBaseline = "middle"; c.fillText("ШКАТУЛКА: крути ручку по часовой", w / 2, 20);
            c.font = "11px sans-serif"; c.fillCol = "#c8a878"; c.fillText(res == "success" ? "Заведена! Пусть играет…" : "Не слишком быстро — пружина заклинит (" + err + "/3)", w / 2, 38);
            float cx = w / 2, cy = h * 0.55f, R = Math.Min(w, h) * 0.3f;
            c.fillCol = "#6a3a1e"; c.beginPath(); c.rrect(cx - R * 1.15f, cy - R * 0.95f, R * 2.3f, R * 1.9f, 10); c.fill(); c.strokeCol = "#c8a050"; c.lineWidth = 3; c.stroke();
            c.fillCol = "#e8e4e0"; c.beginPath(); c.arc(cx, cy, R * 0.42f, 0, TAU); c.fill(); c.fillCol = "#111"; c.beginPath(); c.arc(cx - R * 0.14f, cy - R * 0.06f, R * 0.06f, 0, TAU); c.fill(); c.beginPath(); c.arc(cx + R * 0.14f, cy - R * 0.06f, R * 0.06f, 0, TAU); c.fill();
            c.strokeCol = "#a02030"; c.lineWidth = 2; c.beginPath(); c.arc(cx, cy + R * 0.08f, R * 0.16f, 0.2f, Mathf.PI - 0.2f); c.stroke();
            c.strokeStyle = new Color(0, 0, 0, .5f); c.lineWidth = 10; c.lineCap = "butt"; c.beginPath(); c.arc(cx, cy, R * 0.75f, 0, TAU); c.stroke();
            c.strokeCol = b.hot > 0.15f || flashErr > 0 ? "#ff5040" : "#ffd24a"; c.beginPath(); c.arc(cx, cy, R * 0.75f, -Mathf.PI / 2, -Mathf.PI / 2 + TAU * b.wind); if (b.wind > 0.001f) c.stroke();
            float a = b.ang ?? -Mathf.PI / 2; float hx = cx + Mathf.Cos(a) * R, hy = cy + Mathf.Sin(a) * R; c.strokeCol = "#d8d0c0"; c.lineWidth = 6; c.lineCap = "round"; c.beginPath(); c.moveTo(cx, cy); c.lineTo(hx, hy); c.stroke();
            c.fillCol = "#c8a050"; c.beginPath(); c.arc(hx, hy, 13, 0, TAU); c.fill(); c.fillCol = "#3a2418"; c.beginPath(); c.arc(hx, hy, 5, 0, TAU); c.fill();
            float gw = w * 0.6f, gx = w / 2 - gw / 2, gy = h - 24; c.fillCol = "#000"; c.fillRect(gx, gy, gw, 8); c.fillCol = "#3a8a3a"; c.fillRect(gx, gy, gw * 0.7f, 8); c.fillCol = "#8a2a2a"; c.fillRect(gx + gw * 0.7f, gy, gw * 0.3f, 8);
            float f = Math.Min(1, Math.Max(0, b.spd) / (MB_JAM / 0.7f)); c.fillCol = "#fff"; c.fillRect(gx + gw * f - 2, gy - 4, 4, 16);
            if (egg)
            {
                eggT += 1 / 60f; float k = Math.Min(1, eggT * 3), top = cy - R * 0.95f - R * 1.1f * k;
                c.strokeCol = "#c8c0b0"; c.lineWidth = 3; c.beginPath(); for (int i = 0; i <= 24; i++) { float y = cy - R * 0.95f - (R * 1.1f * k) * i / 24; float x = cx + Mathf.Sin(i * 1.6f) * R * 0.18f; if (i > 0) c.lineTo(x, y); else c.moveTo(x, y); } c.stroke();
                c.fillCol = "#f4f0ea"; c.beginPath(); c.arc(cx, top, R * 0.38f, 0, TAU); c.fill(); c.fillCol = "#111"; c.beginPath(); c.arc(cx - R * 0.13f, top - R * 0.05f, R * 0.07f, 0, TAU); c.fill(); c.beginPath(); c.arc(cx + R * 0.13f, top - R * 0.05f, R * 0.07f, 0, TAU); c.fill();
                c.fillCol = "#c02040"; c.beginPath(); c.arc(cx - R * 0.24f, top + R * 0.12f, R * 0.07f, 0, TAU); c.fill(); c.beginPath(); c.arc(cx + R * 0.24f, top + R * 0.12f, R * 0.07f, 0, TAU); c.fill(); c.strokeCol = "#a02030"; c.lineWidth = 3; c.beginPath(); c.arc(cx, top + R * 0.06f, R * 0.18f, 0.2f, Mathf.PI - 0.2f); c.stroke();
                c.fillCol = "#ffe0a8"; c.font = "bold 13px sans-serif"; c.textAlign = "center"; c.textBaseline = "alphabetic"; c.fillText("Идеально! Пам-пам-пам…", cx, h - 14);
            }
        }
    }
}
