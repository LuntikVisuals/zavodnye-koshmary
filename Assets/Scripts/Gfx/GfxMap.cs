// WW engine graphics: builds the static scene of a map (floors, walls, stage, shadow casters) from the game's own map data.
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using WWJS;
namespace WW.Gfx
{
    public class Room { public string id, floor, wall, wk; public int x, y, w, h; public bool outdoor, hedge; }
    public class GfxMap
    {
        public string id; public bool full; public int MW, MH, TS; public byte[] tiles, objAt; public int[] roomOf; public Room[] rooms;
        public int[] stage, slots, curtain, grates, speakers, gates, vents;
        public Transform root;
        public const int O_LOCKER = 1, O_GEN = 2, O_TABLE = 3, O_ARCADE = 4, O_COUNTER = 5, O_CRATE = 6, O_VENT = 7, O_DESK = 8, O_BOILER = 9, O_RACK = 10, O_PRIZE = 11;
        public const int O_CAR = 13, O_BOOTH = 14, O_STAND = 15, O_TREE = 16;
        public const int O_WATER = 17, O_RAMEN = 18, O_POST = 19, O_SAKURA = 20, O_LANTERN = 21, O_SHIP = 22, O_HAY = 23, O_FENCE = 24, O_FIRE = 25, O_RUBBLE = 26, O_BANNER = 27, O_SWORDS = 28, O_BARREL = 29, O_STOOL = 30;
        public const int O_BED = 31, O_SHELF = 32, O_FIREPL = 33, O_SOFA = 34, O_PIANO = 35, O_BATH = 36, O_DOLLS = 37, O_COVER = 38, O_BENCH = 39, O_LOCKD = 40, O_STOVE = 41, O_CLOCK = 42;
        public int T(int x, int y) => x < 0 || y < 0 || x >= MW || y >= MH ? 1 : tiles[y * MW + x];
        public Room RoomAt(int x, int y) { if (x < 0 || y < 0 || x >= MW || y >= MH) return null; int r = roomOf[y * MW + x]; return r >= 0 && r < rooms.Length ? rooms[r] : null; }

        public static GfxMap Load(V m)
        {
            var g = new GfxMap();
            g.id = GfxJs.Str(m, "id"); g.full = GfxJs.Num(m, "full") > 0; g.MW = (int)GfxJs.Num(m, "MW"); g.MH = (int)GfxJs.Num(m, "MH"); g.TS = (int)GfxJs.Num(m, "TS");
            byte[] b = null; g.tiles = (byte[])GfxJs.Bytes(GfxJs.Get(m, "tiles"), ref b).Clone(); b = null; g.objAt = (byte[])GfxJs.Bytes(GfxJs.Get(m, "objAt"), ref b).Clone();
            g.roomOf = GfxJs.Ints(GfxJs.Get(m, "roomOf"));
            var rs = GfxJs.Str(m, "rooms").Split(';'); g.rooms = new Room[rs.Length];
            for (int i = 0; i < rs.Length; i++) { var p = rs[i].Split('|'); g.rooms[i] = new Room { id = p[0], x = int.Parse(p[1]), y = int.Parse(p[2]), w = int.Parse(p[3]), h = int.Parse(p[4]), floor = p[5], wall = p[6], outdoor = p.Length > 7 && p[7] == "1", hedge = p.Length > 8 && p[8] == "1", wk = p.Length > 9 ? p[9] : "" }; }
            g.stage = GfxJs.Ints(GfxJs.Get(m, "stage")); g.slots = GfxJs.Ints(GfxJs.Get(m, "slots")); g.curtain = GfxJs.Ints(GfxJs.Get(m, "curtain"));
            g.grates = GfxJs.Ints(GfxJs.Get(m, "grates")); g.speakers = GfxJs.Ints(GfxJs.Get(m, "speakers")); g.gates = GfxJs.Ints(GfxJs.Get(m, "gatesDef")); g.vents = GfxJs.Ints(GfxJs.Get(m, "vents"));
            return g;
        }

        // floor look per floor kind: surface set, texture repeat (world px), tint (albedo of the original palette)
        static (string set, float rep, Color tint) FloorLook(string f)
        {
            switch (f)
            {
                case "checker": return ("checker", 64, new Color(1.08f, 1.16f, 1.26f));
                case "wood": return ("woodstage", 160, new Color(0.89f, 0.77f, 0.82f));
                case "concrete": return ("concrete", 160, new Color(0.32f, 0.31f, 0.30f));
                case "carpet": return ("carpet", 96, new Color(0.24f, 0.13f, 0.41f));
                case "carpet2": return ("carpet2", 96, new Color(0.63f, 0.19f, 0.18f));
                case "tile": return ("tile", 40, new Color(0.93f, 1.01f, 1.03f));
                case "office": return ("office", 96, new Color(0.27f, 0.31f, 0.38f));
                case "party": return ("party", 128, new Color(0.15f, 0.42f, 0.42f));
                case "cflag": return ("flagstone", 128, new Color(0.58f, 0.52f, 0.48f));
                case "ccell": return ("dungeon", 40, new Color(0.90f, 0.86f, 0.82f));
                case "cthrone": return ("flagstone", 96, new Color(0.62f, 0.30f, 0.34f));
                case "ccellar": return ("flagstone", 140, new Color(0.38f, 0.30f, 0.26f));
                case "ccobble":
                case "cobble": return ("cobble", 128, new Color(0.72f, 0.68f, 0.62f));
                case "cwood": return ("deck", 160, new Color(0.88f, 0.64f, 0.48f));
                case "cgrass":
                case "grass": return ("grass", 96, new Color(1.05f, 1.08f, 1.00f));
                case "cmud": return ("mud", 96, Color.white);
                case "cstraw": return ("straw", 96, Color.white);
                case "path": return ("path", 96, new Color(0.95f, 0.88f, 0.75f));
                case "haunt": return ("hall", 140, new Color(0.48f, 0.24f, 0.44f));
                case "rink": return ("tile", 48, new Color(0.48f, 0.58f, 0.68f));
                case "deck": return ("deck", 160, new Color(0.82f, 0.56f, 0.42f));
                case "aquatile": return ("aquatile", 48, new Color(1.05f, 1.08f, 1.12f));
                case "pooldeck": return ("pooldeck", 128, Color.white);
                case "attic": return ("hall", 140, new Color(0.55f, 0.42f, 0.32f));
                case "workshop": return ("concrete", 160, new Color(0.42f, 0.38f, 0.32f));
                case "oldrug": return ("carpet", 96, new Color(0.42f, 0.18f, 0.14f));
                case "stairs": return ("wood", 96, new Color(0.70f, 0.52f, 0.36f));
                case "parquet": return ("parquet", 160, new Color(1.02f, 0.95f, 0.85f));
                case "parquet2": return ("parquet", 160, new Color(0.88f, 0.78f, 0.62f));
                case "runner": return ("carpet", 96, new Color(0.48f, 0.16f, 0.14f));
                case "kidrug": return ("carpet", 96, new Color(0.70f, 0.32f, 0.40f));
                case "bathtile": return ("tile", 40, new Color(0.75f, 0.90f, 0.92f));
                case "planks2": return ("deck", 160, new Color(0.62f, 0.46f, 0.32f));
                case "kitchen": return ("tile", 48, new Color(0.85f, 0.78f, 0.62f));
                case "marble": return ("marble", 96, Color.white);
                case "dirt": return ("dirt", 96, Color.white);
                case "stone": return ("flagstone", 128, new Color(0.72f, 0.68f, 0.62f));
                case "planks": return ("deck", 160, new Color(0.70f, 0.52f, 0.38f));
                case "alley": return ("path", 96, new Color(0.55f, 0.58f, 0.42f));
                case "street": return ("cobble", 128, new Color(0.62f, 0.52f, 0.40f));
                case "gravel": return ("path", 96, new Color(0.80f, 0.82f, 0.70f));
                case "field": return ("field", 96, Color.white);
                case "grass2": return ("grass", 96, new Color(1.10f, 1.15f, 0.90f));
                case "mud": return ("mud", 96, Color.white);
                case "longwood": return ("parquet", 180, new Color(0.72f, 0.52f, 0.32f));
                default: return ("hall", 128, new Color(0.58f, 0.46f, 0.51f));
            }
        }
        static bool Papered(string mapId, Room r)
        {
            if (r == null) return false;
            if (mapId == "castle" || mapId == "anime") return false;
            if (mapId == "park") return r.id == "pizza" || r.id == "haunt" || r.id == "gallery";
            if (mapId == "aqua") return r.id == "party";
            if (mapId == "winslow") return r.id == "wbed" || r.id == "child" || r.id == "guest" || r.id == "living" || r.id == "dining" || r.id == "gallery" || r.id == "library" || r.id == "study" || r.id == "locked";
            return r.id == "dine" || r.id == "party" || r.id == "arc" || r.id == "prize" || r.id == "stage" || r.id == "off";
        }
        static bool HedgeRoom(Room r) => r != null && (r.hedge || r.id == "yard" || (r.floor == "cgrass") || (r.floor == "grass" && r.outdoor));
        bool HedgeTile(int x, int y)
        {
            if (T(x, y) != 1) return false;
            return HedgeRoom(RoomAt(x - 1, y)) || HedgeRoom(RoomAt(x + 1, y)) || HedgeRoom(RoomAt(x, y - 1)) || HedgeRoom(RoomAt(x, y + 1));
        }

        // 5.1 castle walls that the original draws as overlay props (floor shows through; no stone cap).
        public bool CastlePropWall(int x, int y)
        {
            if (id != "castle" || T(x, y) != 1) return false;
            if (y == 24 && (x == 31 || x == 32)) return true;                           // throne
            if ((x >= 23 && x <= 24 || x >= 39 && x <= 40) && (y >= 16 && y <= 17 || y >= 21 && y <= 22)) return true; // pillars
            if (x >= 59 && x <= 60 && y >= 17 && y <= 18) return true;                  // well
            if (x >= 51 && x <= 52 && y >= 5 && y <= 6) return true;                    // armor stand
            return false;
        }
        public bool StallTile(int x, int y)
        {
            if (id != "castle" || T(x, y) != 1) return false;
            if (x == 50 && y >= 30 && y <= 32) return true;
            if (x == 53 && y >= 30 && y <= 32) return true;
            if (x == 59 && y >= 30 && y <= 32) return true;
            if (y == 35 && x >= 51 && x <= 54) return true;
            if (x == 51 && (y == 36 || y == 37)) return true;
            if (y == 37 && x >= 57 && x <= 60) return true;
            if (x == 60 && (y == 35 || y == 36)) return true;
            return false;
        }
        public bool CastleMoat(int x, int y) => id == "castle" && y >= 33 && y <= 34 && x >= 32 && x <= 45 && x != 38 && x != 39;
        public bool CastlePrincessBed(int x, int y) => id == "castle" && x >= 2 && x <= 3 && y >= 2 && y <= 3;

        public void Build(Transform parent)
        {
            var go = new GameObject("map_" + id); go.transform.SetParent(parent, false); root = go.transform;
            // ---- floors: one mesh per surface set
            var fl = new Dictionary<string, MB>();
            for (int y = 0; y < MH; y++) for (int x = 0; x < MW; x++)
                {
                    if (T(x, y) == 1 && !CastlePropWall(x, y)) continue; var r = RoomAt(x, y); var lk = FloorLook(r != null ? r.floor : "hall");
                    if (!fl.TryGetValue(lk.set, out var mb)) fl[lk.set] = mb = new MB();
                    // per-tile brightness variation (old, uneven floors)
                    float k = 0.95f + 0.1f * Hash(x, y); mb.QuadW(x * TS, y * TS, (x + 1) * TS, (y + 1) * TS, lk.rep, lk.tint * k);
                }
            foreach (var kv in fl) GfxRes.MeshObj("floor_" + kv.Key, root, kv.Value.Build("floor_" + kv.Key), GfxRes.Surface(kv.Key), 0);
            // ---- stage platform (wood) with a dark front edge
            if (stage.Length == 4 && (id == "pizza" || id == "castle" || id == "park"))
            {
                var mb = new MB(); float x0 = stage[0] * TS, y0 = stage[1] * TS, x1 = (stage[2] + 1) * TS, y1 = (stage[3] + 1) * TS;
                mb.QuadW(x0, y0, x1, y1 - 6, 96, new Color(0.95f, 0.72f, 0.55f));
                GfxRes.MeshObj("stage", root, mb.Build("stage"), GfxRes.Surface("woodstage"), 1);
                var e = new MB(); e.QuadGrad(x0, y1 - 6, x1, y1, new Color(0.10f, 0.05f, 0.03f, 1), new Color(0.03f, 0.015f, 0.01f, 1));
                e.QuadGrad(x0, y1, x1, y1 + 14, new Color(0, 0, 0, 0.55f), new Color(0, 0, 0, 0));
                GfxRes.MeshObj("stage_edge", root, e.Build("stage_edge"), GfxRes.Plain("white", GfxRes.White, false), 2);
                // stage slots: brass rings set into the boards
                var s = new MB(); for (int i = 0; i + 1 < slots.Length; i += 2) Ring(s, slots[i] * TS + 16, slots[i + 1] * TS + 16, 14, 2, new Color(1f, 0.85f, 0.45f, 0.35f));
                GfxRes.MeshObj("stage_slots", root, s.Build("slots"), GfxRes.Plain("white", GfxRes.White, false), 3);
            }
            // ---- soft contact shadow on the floor below every wall face
            var sh = new MB();
            for (int y = 1; y < MH; y++) for (int x = 0; x < MW; x++) if (T(x, y) != 1 && T(x, y - 1) == 1) sh.QuadGrad(x * TS, y * TS, (x + 1) * TS, y * TS + 14, new Color(0, 0, 0, 0.6f), new Color(0, 0, 0, 0));
            for (int y = 0; y < MH; y++) for (int x = 1; x < MW; x++)
                {
                    if (T(x, y) != 1 && T(x - 1, y) == 1) { var b = sh.Count; sh.QuadGrad(x * TS, y * TS, x * TS + 8, (y + 1) * TS, new Color(0, 0, 0, 0.45f), new Color(0, 0, 0, 0.45f)); sh.c[b + 1] = sh.c[b + 2] = new Color(0, 0, 0, 0); }
                    if (T(x - 1, y) != 1 && T(x, y) == 1) { var b = sh.Count; sh.QuadGrad(x * TS - 8, y * TS, x * TS, (y + 1) * TS, new Color(0, 0, 0, 0.45f), new Color(0, 0, 0, 0.45f)); sh.c[b] = sh.c[b + 3] = new Color(0, 0, 0, 0); }
                }
            GfxRes.MeshObj("wall_ao", root, sh.Build("wall_ao"), GfxRes.Plain("white", GfxRes.White, false), 4);
            // ---- walls: dark masonry caps + room-coloured faces (wallpaper, brick, or castle stone). Hedge tiles are a full bush.
            var cap = new MB(); var faceP = new MB(); var faceB = new MB(); var faceS = new MB(); var faceW = new MB(); var faceBam = new MB(); var faceSho = new MB(); var facePl = new MB(); var hedge = new MB(); var trim = new MB();
            for (int y = 0; y < MH; y++) for (int x = 0; x < MW; x++)
                {
                    if (T(x, y) != 1) continue;
                    if (CastlePropWall(x, y) || StallTile(x, y)) continue;
                    float px = x * TS, py = y * TS;
                    if (HedgeTile(x, y))
                    {
                        var tint = new Color(0.95f, 1.05f, 0.90f) * (0.85f + 0.3f * Hash(x * 3, y)); tint.a = 1;
                        hedge.QuadW(px, py, px + TS, py + TS, 48, tint);
                        continue;
                    }
                    bool below = y + 1 < MH && T(x, y + 1) != 1;
                    cap.QuadW(px, py, px + TS, below ? py + TS - 15 : py + TS, 96, new Color(0.17f, 0.15f, 0.18f) * (0.85f + 0.3f * Hash(x * 3, y)));
                    if (below)
                    {
                        var r = RoomAt(x, y + 1); var col = r != null ? GfxRes.Hex(r.wall) : new Color(0.27f, 0.27f, 0.27f);
                        var lift = Color.Lerp(col, Color.white, 0.18f) * 1.25f; lift.a = 1;
                        string wk = r != null ? r.wk : null;
                        if (wk == "bamboo") faceBam.Quad(px, py + TS - 15, px + TS, py + TS, px / 48f, 15 / 96f, (px + TS) / 48f, 0, lift);
                        else if (wk == "shoji") faceSho.Quad(px, py + TS - 15, px + TS, py + TS, px / 64f, 0.30f, (px + TS) / 64f, 0.0f, lift);
                        else if (wk == "palisade") faceW.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        else if (wk == "stone") faceS.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        else if (wk == "ruinw") faceB.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, Color.Lerp(lift, new Color(0.25f, 0.22f, 0.18f), 0.35f));
                        else if (Papered(id, r)) faceP.Quad(px, py + TS - 15, px + TS, py + TS, px / 64f, 0.30f, (px + TS) / 64f, 0.0f, lift);
                        else if (id == "castle") faceS.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        else if (id == "winslow") faceW.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        else if (id == "aqua") facePl.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        else faceB.Quad(px, py + TS - 15, px + TS, py + TS, px / 96f, 15 / 96f, (px + TS) / 96f, 0, lift);
                        trim.Quad(px, py + TS - 16, px + TS, py + TS - 15, 0, 0, 1, 1, new Color(1, 1, 1, 0.10f));          // top edge highlight
                        trim.QuadGrad(px, py + TS - 4, px + TS, py + TS, new Color(0, 0, 0, 0.35f), new Color(0, 0, 0, 0.7f)); // skirting
                    }
                }
            GfxRes.MeshObj("wall_caps", root, cap.Build("wall_caps"), GfxRes.Surface("capstone"), 6);
            GfxRes.MeshObj("wall_paper", root, faceP.Build("wall_paper"), GfxRes.Surface("wallpaper"), 6);
            GfxRes.MeshObj("wall_brick", root, faceB.Build("wall_brick"), GfxRes.Surface("brick"), 6);
            GfxRes.MeshObj("wall_stone", root, faceS.Build("wall_stone"), GfxRes.Surface("stonebrick"), 6);
            GfxRes.MeshObj("wall_wood", root, faceW.Build("wall_wood"), GfxRes.Surface("wood"), 6);
            GfxRes.MeshObj("wall_bamboo", root, faceBam.Build("wall_bamboo"), GfxRes.Surface("bamboo"), 6);
            GfxRes.MeshObj("wall_shoji", root, faceSho.Build("wall_shoji"), GfxRes.Surface("shoji"), 6);
            GfxRes.MeshObj("wall_plaster", root, facePl.Build("wall_plaster"), GfxRes.Surface("plaster"), 6);
            GfxRes.MeshObj("wall_hedge", root, hedge.Build("wall_hedge"), GfxRes.Surface("hedge"), 6);
            GfxRes.MeshObj("wall_trim", root, trim.Build("wall_trim"), GfxRes.Plain("white", GfxRes.White, false), 7);
            // ---- stage curtain (pizza only — castle/park reuse the cage stage floor but not the drape)
            if (curtain.Length == 3 && id == "pizza")
            {
                var cu = new MB(); float y = curtain[2] * TS;
                for (int x = curtain[0] * TS; x < curtain[1] * TS; x += 12) { float h = 14 + Mathf.Sin(x * 0.3f) * 3; cu.Quad(x, y - 4, x + 12, y + 10 + h * 0.0f + (h - 14), x / 48f, 1, (x + 12) / 48f, 0, new Color(0.75f, 0.12f, 0.18f)); }
                GfxRes.MeshObj("curtain", root, cu.Build("curtain"), GfxRes.Surface("fabric"), 8);
                var gold = new MB(); gold.Quad(curtain[0] * TS, y - 6, curtain[1] * TS, y - 3, 0, 0, 1, 1, new Color(0.85f, 0.65f, 0.19f));
                GfxRes.MeshObj("curtain_rail", root, gold.Build("rail"), GfxRes.Surface("metal"), 9);
            }
        }
        static void Ring(MB m, float cx, float cy, float r, float w, Color c)
        {
            int n = 32; for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2 / n, a1 = (i + 1) * Mathf.PI * 2 / n; int b = m.Count;
                m.v.Add(new Vector3(cx + Mathf.Cos(a0) * r, -(cy + Mathf.Sin(a0) * r))); m.v.Add(new Vector3(cx + Mathf.Cos(a1) * r, -(cy + Mathf.Sin(a1) * r)));
                m.v.Add(new Vector3(cx + Mathf.Cos(a1) * (r - w), -(cy + Mathf.Sin(a1) * (r - w)))); m.v.Add(new Vector3(cx + Mathf.Cos(a0) * (r - w), -(cy + Mathf.Sin(a0) * (r - w))));
                for (int k = 0; k < 4; k++) { m.uv.Add(new Vector2(0.5f, 0.5f)); m.c.Add(c); }
                m.t.Add(b); m.t.Add(b + 1); m.t.Add(b + 2); m.t.Add(b); m.t.Add(b + 2); m.t.Add(b + 3);
            }
        }
        public static float Hash(int x, int y) { uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xffff) / 65535f; }

        // ---- shadow casters: wall tiles merged into rectangles
        void BuildCasters()
        {
            var used = new bool[MW * MH]; var go = new GameObject("casters"); go.transform.SetParent(root, false);
            for (int y = 0; y < MH; y++) for (int x = 0; x < MW; x++)
                {
                    if (T(x, y) != 1 || used[y * MW + x]) continue;
                    int w = 1; while (x + w < MW && T(x + w, y) == 1 && !used[y * MW + x + w]) w++;
                    int h = 1; while (y + h < MH) { bool ok = true; for (int k = 0; k < w; k++) if (T(x + k, y + h) != 1 || used[(y + h) * MW + x + k]) { ok = false; break; } if (!ok) break; h++; }
                    for (int j = 0; j < h; j++) for (int k = 0; k < w; k++) used[(y + j) * MW + x + k] = true;
                    Caster(go.transform, x * TS, y * TS, (x + w) * TS, (y + h) * TS);
                }
        }
        static FieldInfo fPath, fSrc, fHash, fLayers;
        public static ShadowCaster2D Caster(Transform parent, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject("c"); go.SetActive(false); go.transform.SetParent(parent, false);
            go.transform.localPosition = GfxRes.P((x0 + x1) / 2, (y0 + y1) / 2);
            var sc = go.AddComponent<ShadowCaster2D>();
            var t = typeof(ShadowCaster2D); const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;
            fPath = fPath ?? t.GetField("m_ShapePath", F); fSrc = fSrc ?? t.GetField("m_ShadowCastingSource", F); fHash = fHash ?? t.GetField("m_ShapePathHash", F); fLayers = fLayers ?? t.GetField("m_ApplyToSortingLayers", F);
            float hw = (x1 - x0) / 2, hh = (y1 - y0) / 2;
            fPath.SetValue(sc, new[] { new Vector3(-hw, -hh), new Vector3(-hw, hh), new Vector3(hw, hh), new Vector3(hw, -hh) });
            fSrc.SetValue(sc, System.Enum.ToObject(fSrc.FieldType, 1)); // ShapeEditor
            fHash.SetValue(sc, (int)(x0 * 7919 + y0 * 104729 + x1 * 31 + y1));
            var ls = SortingLayer.layers; var ids = new int[ls.Length]; for (int i = 0; i < ls.Length; i++) ids[i] = ls[i].id; fLayers.SetValue(sc, ids);
            sc.castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
            go.SetActive(true); return sc;
        }
    }
}
