// Map grid, line of sight, ray casting and A* — port of c_map.js (v4.0.1). Map content comes from the exported JSON (exact layouts).
using System;
using System.Collections.Generic;
using UnityEngine;
using static WW.JS;

namespace WW
{
    public partial class Room { public string id, name, floor, wall; public int x, y, w, h; }
    public partial class Door { public int x, y, i; public bool open, broken, vert; public float push, last, anim, hitT = -9, bangT; public Surv brace; }
    public partial class Lamp { public float x, y, r, i, ph, cur, on; public int type; public string col; public float[] pts; }
    public partial class GateDef { public List<int[]> tiles; public int side; public string name; }

    public static class M
    {
        public const int TS = 32, MW = 64, MH = 40, NT = MW * MH;
        public const int ONONE = 0, OLOCKER = 1, OGEN = 2, OTABLE = 3, OVENT = 7;
        public static int[] SOLIDO;
        public static byte[] tiles = new byte[NT];
        public static int[] roomOf = new int[NT];
        public static byte[] objAt = new byte[NT];
        public static float[] litGrid = new float[NT];
        public static float[] HAZ = new float[NT];
        public static List<Room> ROOMS = new List<Room>();
        public static List<Lamp> LAMPS = new List<Lamp>();
        public static Dictionary<int, Door> DOORS = new Dictionary<int, Door>();
        public static List<Door> DOORLIST = new List<Door>();
        public static Dictionary<int, Gate> GATEMAP = new Dictionary<int, Gate>();
        public static List<int[]> DOOR_T, OPEN_T, GEN_T, LOCKER_T, TABLE_T, GRATE_T, SPEAKER_T, STAGE_SLOTS, SURV_SPAWN, NOTE_SPOTS, GLOW_T;
        public static List<int[][]> VENT_PAIRS = new List<int[][]>();
        public static List<GateDef> GATE_DEF = new List<GateDef>();
        public static int[] KILL_SPAWN, STAGE_TGT;
        public static int SZ_x0, SZ_y0, SZ_x1, SZ_y1; // STAGE_Z
        public static List<Vector2> GRATES = new List<Vector2>();
        public static List<Vector4> STATIC_GLOW = new List<Vector4>();
        public static string CUR_MAP = "", NAME = "";
        public static bool lampCalc;
        public static int PF_BLOCK = -1;

        public static int I(int x, int y) => y * MW + x;
        public static bool inB(int x, int y) => x >= 0 && y >= 0 && x < MW && y < MH;
        public static int FT(float v) => (int)Math.Floor(v / TS);

        public static void Load(string id)
        {
            if (CUR_MAP == id) return;
            var o = Json.Parse(Resources.Load<TextAsset>("Data/map_" + id).text);
            var def = Json.O(o, "def");
            CUR_MAP = id; NAME = Json.S(def, "name");
            var t = Json.L(o, "tiles"); var r = Json.L(o, "roomOf"); var ob = Json.L(o, "objAt"); var lg = Json.L(o, "litGrid");
            for (int i = 0; i < NT; i++) { tiles[i] = (byte)(double)t[i]; roomOf[i] = (int)(double)r[i]; objAt[i] = (byte)(double)ob[i]; litGrid[i] = (float)(double)lg[i]; }
            ROOMS.Clear(); foreach (var rr in Json.L(def, "ROOMS")) ROOMS.Add(new Room { id = Json.S(rr, "id"), name = Json.S(rr, "name"), floor = Json.S(rr, "floor"), wall = Json.S(rr, "wall"), x = (int)Json.F(rr, "x"), y = (int)Json.F(rr, "y"), w = (int)Json.F(rr, "w"), h = (int)Json.F(rr, "h") });
            DOOR_T = Json.Pts(def, "DOOR_T"); OPEN_T = Json.Pts(def, "OPEN_T"); GEN_T = Json.Pts(def, "GEN_T"); LOCKER_T = Json.Pts(def, "LOCKER_T"); TABLE_T = Json.Pts(def, "TABLE_T");
            GRATE_T = Json.Pts(def, "GRATE_T"); SPEAKER_T = Json.Pts(def, "SPEAKER_T"); STAGE_SLOTS = Json.Pts(def, "STAGE_SLOTS"); SURV_SPAWN = Json.Pts(def, "SURV_SPAWN"); NOTE_SPOTS = Json.Pts(def, "NOTE_SPOTS"); GLOW_T = Json.Pts(def, "GLOW_T");
            KILL_SPAWN = Json.Pt(Json.L(def, "KILL_SPAWN")); STAGE_TGT = Json.Pt(Json.L(def, "STAGE_TGT"));
            var sz = Json.O(def, "STAGE_Z"); SZ_x0 = (int)Json.F(sz, "x0"); SZ_y0 = (int)Json.F(sz, "y0"); SZ_x1 = (int)Json.F(sz, "x1"); SZ_y1 = (int)Json.F(sz, "y1");
            VENT_PAIRS.Clear(); foreach (var p in Json.L(def, "VENT_PAIRS")) { var l = (List<object>)p; VENT_PAIRS.Add(new[] { Json.Pt(l[0]), Json.Pt(l[1]) }); }
            GATE_DEF.Clear(); foreach (var g in Json.L(def, "GATE_DEF")) GATE_DEF.Add(new GateDef { tiles = Json.Pts(g, "tiles"), side = (int)Json.F(g, "side"), name = Json.S(g, "name") });
            LAMPS.Clear();
            foreach (var l in Json.L(o, "lamps"))
            {
                var pl = Json.L(l, "pts"); var pts = new float[pl.Count]; for (int i = 0; i < pts.Length; i++) pts[i] = (float)(double)pl[i];
                var L = new Lamp { x = Json.F(l, "x"), y = Json.F(l, "y"), r = Json.F(l, "r"), i = Json.F(l, "i"), type = (int)Json.F(l, "type"), col = Json.S(l, "col"), pts = pts, ph = random() * 100 };
                L.cur = L.i; L.on = 1; LAMPS.Add(L);
            }
            GRATES.Clear(); foreach (var g in Json.L(o, "grates")) GRATES.Add(new Vector2(Json.F(g, "x"), Json.F(g, "y")));
            STATIC_GLOW.Clear(); foreach (var g in Json.L(o, "staticGlow")) STATIC_GLOW.Add(new Vector4(Json.F(g, "x"), Json.F(g, "y"), Json.F(g, "r"), Json.F(g, "i")));
        }

        public static void ResetDoors()
        {
            DOORS.Clear(); DOORLIST.Clear();
            foreach (var p in DOOR_T)
            {
                int x = p[0], y = p[1];
                var d = new Door { x = x, y = y, i = I(x, y), open = random() < 0.55f, vert = tiles[I(x, y - 1)] == 1 && tiles[I(x, y + 1)] == 1 };
                d.anim = d.open ? 1 : 0; DOORS[d.i] = d; DOORLIST.Add(d);
            }
            GATEMAP.Clear();
        }
        public static bool opaque(int x, int y)
        {
            if (x < 0 || y < 0 || x >= MW || y >= MH) return true; int i = y * MW + x, t = tiles[i];
            if (t == 1) return true; if (t == 2) return lampCalc ? true : !DOORS[i].open; if (t == 3) return lampCalc ? true : !(GATEMAP.TryGetValue(i, out var g) && g.open); return false;
        }
        public static bool solidT(int x, int y)
        {
            if (x < 0 || y < 0 || x >= MW || y >= MH) return true; int i = y * MW + x, t = tiles[i];
            if (t == 1) return true; if (t == 2) return !DOORS[i].open; if (t == 3) return !(GATEMAP.TryGetValue(i, out var g) && g.open); return SOLIDO[objAt[i]] == 1;
        }
        public static bool walkT(int x, int y)
        {
            if (x < 0 || y < 0 || x >= MW || y >= MH) return false; int i = y * MW + x, t = tiles[i];
            if (t == 1) return false; if (t == 3) return GATEMAP.TryGetValue(i, out var g) && g.open; return SOLIDO[objAt[i]] != 1;
        }
        public static float castRay(float x, float y, float a, float maxD, byte[] mark)
        {
            float dx = Mathf.Cos(a), dy = Mathf.Sin(a);
            int mx = FT(x), my = FT(y);
            int sx = dx > 0 ? 1 : -1, sy = dy > 0 ? 1 : -1;
            float tdx = dx != 0 ? Mathf.Abs(TS / dx) : 1e9f, tdy = dy != 0 ? Mathf.Abs(TS / dy) : 1e9f;
            float tx = dx > 0 ? ((mx + 1) * TS - x) / dx : dx < 0 ? (x - mx * TS) / -dx : 1e9f;
            float ty = dy > 0 ? ((my + 1) * TS - y) / dy : dy < 0 ? (y - my * TS) / -dy : 1e9f;
            if (mark != null && inB(mx, my)) mark[my * MW + mx] = 1;
            float d = 0;
            for (int k = 0; k < 60; k++)
            {
                if (tx < ty) { d = tx; tx += tdx; mx += sx; } else { d = ty; ty += tdy; my += sy; }
                if (d >= maxD) return maxD;
                if (opaque(mx, my)) { if (mark != null && inB(mx, my)) mark[my * MW + mx] = 1; return Mathf.Min(maxD, d + 7); }
                if (mark != null && inB(mx, my)) mark[my * MW + mx] = 1;
            }
            return maxD;
        }
        public static bool los(float x1, float y1, float x2, float y2)
        {
            float d = dxy(x1, y1, x2, y2); int n = (int)Math.Ceiling(d / 9);
            for (int i = 1; i < n; i++) { float x = x1 + (x2 - x1) * i / n, y = y1 + (y2 - y1) * i / n; if (opaque(FT(x), FT(y))) return false; }
            return true;
        }
        public static bool clearPath(float x1, float y1, float x2, float y2, float r)
        {
            float d = dxy(x1, y1, x2, y2); int n = (int)Math.Ceiling(d / 8); float dd = d == 0 ? 1 : d; float nx = -(y2 - y1) / dd * r, ny = (x2 - x1) / dd * r;
            for (int i = 1; i <= n; i++)
            {
                float x = x1 + (x2 - x1) * i / n, y = y1 + (y2 - y1) * i / n;
                if (solidT(FT(x), FT(y)) || solidT(FT(x + nx), FT(y + ny)) || solidT(FT(x - nx), FT(y - ny))) return false;
            }
            return true;
        }
        public static float litAt(float x, float y, Game G) { int tx = FT(x), ty = FT(y); if (!inB(tx, ty)) return 0; return (G != null && G.outage > 0) ? 0 : litGrid[I(tx, ty)]; }

        // ---- A* ----
        static readonly float[] PFg = new float[NT]; static readonly int[] PFfrom = new int[NT], PFstamp = new int[NT], PFclosed = new int[NT]; static int PFcur = 1;
        struct HN { public float f; public int n; }
        static readonly List<HN> heap = new List<HN>();
        static void hpush(float f, int n) { heap.Add(new HN { f = f, n = n }); int i = heap.Count - 1; while (i > 0) { int p = (i - 1) >> 1; if (heap[p].f <= heap[i].f) break; var t = heap[p]; heap[p] = heap[i]; heap[i] = t; i = p; } }
        static HN hpop() { var top = heap[0]; var last = heap[heap.Count - 1]; heap.RemoveAt(heap.Count - 1); if (heap.Count > 0) { heap[0] = last; int i = 0; for (; ; ) { int l = 2 * i + 1, r = l + 1, m = i; if (l < heap.Count && heap[l].f < heap[m].f) m = l; if (r < heap.Count && heap[r].f < heap[m].f) m = r; if (m == i) break; var t = heap[m]; heap[m] = heap[i]; heap[i] = t; i = m; } } return top; }
        public static int[] nearestWalk(int tx, int ty)
        {
            if (walkT(tx, ty)) return new[] { tx, ty };
            for (int r = 1; r < 5; r++) for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++) { if (Math.Abs(dx) != r && Math.Abs(dy) != r) continue; if (walkT(tx + dx, ty + dy)) return new[] { tx + dx, ty + dy }; }
            return null;
        }
        public class Avoid { public float x, y, r; }
        public static List<int[]> findPath(int sx, int sy, int tx, int ty, bool killer, Avoid avoid)
        {
            sx = Mathf.Clamp(sx, 0, MW - 1); sy = Mathf.Clamp(sy, 0, MH - 1);
            var s = nearestWalk(sx, sy); var t = nearestWalk(tx, ty); if (s == null || t == null) return null;
            int st = PFcur++; heap.Clear(); int si = I(s[0], s[1]), ti = I(t[0], t[1]);
            PFg[si] = 0; PFstamp[si] = st; PFfrom[si] = -1; hpush(0, si); bool found = false; int iter = 0;
            while (heap.Count > 0 && iter++ < 4000)
            {
                int c = hpop().n; if (c == ti) { found = true; break; }
                if (PFclosed[c] == st) continue; PFclosed[c] = st;
                int cx = c % MW, cy = c / MW;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue; int nx = cx + dx, ny = cy + dy; if (!walkT(nx, ny)) continue;
                        if (dx != 0 && dy != 0 && (!walkT(cx + dx, cy) || !walkT(cx, cy + dy) || tiles[I(cx + dx, cy)] == 2 || tiles[I(cx, cy + dy)] == 2)) continue;
                        int ni = I(nx, ny); if (PFclosed[ni] == st || ni == PF_BLOCK) continue;
                        float cost = dx != 0 && dy != 0 ? 1.414f : 1;
                        if (tiles[ni] == 2 && !DOORS[ni].open) cost += killer ? 3 : 0.6f;
                        if (avoid != null) { float ax = nx * TS + 16 - avoid.x, ay = ny * TS + 16 - avoid.y; float ad = hypot(ax, ay); if (ad < avoid.r) cost += (avoid.r - ad) / avoid.r * 14; }
                        if (!killer && HAZ[ni] != 0) cost += HAZ[ni];
                        float ng = PFg[c] + cost;
                        if (PFstamp[ni] != st || ng < PFg[ni]) { PFstamp[ni] = st; PFg[ni] = ng; PFfrom[ni] = c; float hh = Math.Max(Math.Abs(nx - t[0]), Math.Abs(ny - t[1])) + 0.414f * Math.Min(Math.Abs(nx - t[0]), Math.Abs(ny - t[1])); hpush(ng + hh, ni); }
                    }
            }
            if (!found) return null;
            var path = new List<int[]>(); int cc = ti; while (cc != si && cc >= 0) { path.Add(new[] { cc % MW, cc / MW }); cc = PFfrom[cc]; }
            path.Reverse(); return path;
        }
        public static int[] randomFloor()
        {
            for (int k = 0; k < 400; k++)
            {
                int x = rint(1, MW - 2), y = rint(1, MH - 2); int i = I(x, y); if (tiles[i] != 0 || objAt[i] != 0) continue; int ri = roomOf[i]; if (ri < 0 || ri >= ROOMS.Count) continue;
                bool ok = true; foreach (var d in N4) { int j = I(x + d[0], y + d[1]); if (tiles[j] == 2 || tiles[j] == 3) ok = false; }
                if (ok) return new[] { x, y };
            }
            return new[] { SURV_SPAWN[0][0], SURV_SPAWN[0][1] };
        }
        public static readonly int[][] N4o = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public static readonly int[][] N4 = { new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 0 }, new[] { -1, 0 } };
        public static string roomNameAt(float x, float y) { int tx = FT(x), ty = FT(y); if (!inB(tx, ty)) return ""; int ri = roomOf[I(tx, ty)]; return ri >= 0 && ri < ROOMS.Count ? ROOMS[ri].name : ""; }
    }
}
