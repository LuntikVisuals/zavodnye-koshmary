// WW engine graphics: props and interactive map objects (doors, generators, lockers, gates, furniture).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace WW.Gfx
{
    public class GfxProps
    {
        readonly Transform parent; Transform root; GfxMap map;
        class DoorO { public Transform pivot; public ShadowCaster2D caster; public int x, y; public bool vert; public GameObject brokenGo, leaf; }
        class GenO { public Transform t; public MeshRenderer body; public Material[] lamps; public int tx, ty; public bool done; }
        readonly List<DoorO> doors = new List<DoorO>(); readonly List<GenO> gens = new List<GenO>();
        readonly Dictionary<int, Transform> lockers = new Dictionary<int, Transform>();
        readonly List<Transform> gates = new List<Transform>();
        readonly Dictionary<long, Color> glowCol = new Dictionary<long, Color>();
        public GfxProps(Transform p) { parent = p; }

        public void Build(GfxMap m)
        {
            if (root != null) Object.Destroy(root.gameObject);
            map = m; root = new GameObject("props").transform; root.SetParent(parent, false);
            doors.Clear(); gens.Clear(); lockers.Clear(); gates.Clear(); glowCol.Clear();
            int TS = m.TS;
            for (int y = 0; y < m.MH; y++) for (int x = 0; x < m.MW; x++)
                {
                    int o = m.objAt[y * m.MW + x]; if (o == 0 || o == GfxMap.O_GEN) continue;
                    if (o == GfxMap.O_LOCKER) { lockers[y * 1000 + x] = Sprite("locker", x * TS + 16, y * TS + 16, 48, 48, 20 + y, 0).transform; continue; }
                    if (o == GfxMap.O_SHIP || o == GfxMap.O_BED) continue; // drawn as map overlays (longship / winslow beds)
                    if (o == GfxMap.O_COUNTER && (m.CastleMoat(x, y) || m.CastlePrincessBed(x, y))) continue;
                    string s = PropSprite(o, x, y); if (s == null) continue;
                    float sz = PropSize(o);
                    Sprite(s, x * TS + 16, y * TS + 16, sz, sz, 12 + (o == GfxMap.O_TABLE ? 1 : 0), 0);
                    if (o == GfxMap.O_ARCADE) glowCol[(long)(y * TS + 14) * 100000 + x * TS + 16] = ArcadeCol(x, y);
                }
            for (int i = 0; i + 1 < m.grates.Length; i += 2) Sprite("grate", m.grates[i] * TS + 16, m.grates[i + 1] * TS + 16, 32, 32, 9, 0);
            for (int i = 0; i + 1 < m.speakers.Length; i += 2) Sprite("speaker", m.speakers[i] * TS + 16, m.speakers[i + 1] * TS + 16, 32, 32, 11, 0);
            PlaceOverlays(m);
        }
        static float PropSize(int o)
        {
            // 64px windows (16px pad) for props that overflow a tile; others use the 48px window around the tile centre
            if (o == GfxMap.O_TREE || o == GfxMap.O_SAKURA || o == GfxMap.O_LANTERN || o == GfxMap.O_BANNER) return 64;
            return 48;
        }
        string PropSprite(int o, int x, int y)
        {
            switch (o)
            {
                case GfxMap.O_TABLE: return "table"; case GfxMap.O_ARCADE: return "arcade" + (int)(GfxMap.Hash(x, y) * 3.99f); case GfxMap.O_COUNTER: return "counter"; case GfxMap.O_CRATE: return "crate";
                case GfxMap.O_VENT: return "vent"; case GfxMap.O_DESK: return "desk"; case GfxMap.O_BOILER: return "boiler"; case GfxMap.O_RACK: return "rack"; case GfxMap.O_PRIZE: return "prize";
                case GfxMap.O_CAR: return "car"; case GfxMap.O_BOOTH: return "booth"; case GfxMap.O_STAND: return "stand"; case GfxMap.O_TREE: return "tree";
                case GfxMap.O_WATER: return "water"; case GfxMap.O_RAMEN: return "ramen"; case GfxMap.O_POST: return "post"; case GfxMap.O_SAKURA: return "sakura";
                case GfxMap.O_LANTERN: return "lantern"; case GfxMap.O_HAY: return "hay"; case GfxMap.O_FENCE: return "fence"; case GfxMap.O_FIRE: return "fire";
                case GfxMap.O_RUBBLE: return "rubble"; case GfxMap.O_BANNER: return "banner"; case GfxMap.O_SWORDS: return "swords"; case GfxMap.O_BARREL: return "barrel"; case GfxMap.O_STOOL: return "stool";
                case GfxMap.O_SHELF: return "shelf"; case GfxMap.O_FIREPL: return "firepl"; case GfxMap.O_SOFA: return "sofa"; case GfxMap.O_PIANO: return "piano";
                case GfxMap.O_BATH: return "bath"; case GfxMap.O_DOLLS: return "dolls"; case GfxMap.O_COVER: return "cover"; case GfxMap.O_BENCH: return "bench";
                case GfxMap.O_LOCKD: return "lockd"; case GfxMap.O_STOVE: return "stove"; case GfxMap.O_CLOCK: return "clock";
            }
            return null;
        }
        [System.Serializable] class OverlayPlace { public string name, map; public float x, y, w, h; }
        [System.Serializable] class OverlayFile { public OverlayPlace[] places; }
        void PlaceOverlays(GfxMap m)
        {
            var ta = Resources.Load<TextAsset>("gfx/props/overlays");
            if (ta != null)
            {
                var file = JsonUtility.FromJson<OverlayFile>(ta.text);
                if (file != null && file.places != null)
                    foreach (var p in file.places)
                    {
                        if (p.map != m.id || string.IsNullOrEmpty(p.name)) continue;
                        int order = (p.name == "moat" || p.name == "rink_rail" || p.name == "park_pipes" || p.name == "water") ? 8 : 13;
                        Sprite(p.name, p.x + p.w / 2f, p.y + p.h / 2f, p.w, p.h, order, 0);
                    }
            }
            // stable stalls: the original paints every stall tile with the same vertical-plank wall (drawWallTile)
            if (m.id == "castle")
            {
                int TS = m.TS;
                for (int y = 0; y < m.MH; y++) for (int x = 0; x < m.MW; x++)
                    if (m.StallTile(x, y)) Sprite("stall_v", x * TS + 16, y * TS + 16, 32, 32, 11, 0);
            }
        }
        static Color ArcadeCol(int x, int y) { var c = new[] { new Color(0.25f, 1f, 0.55f), new Color(1f, 0.3f, 0.65f), new Color(0.3f, 0.8f, 1f), new Color(1f, 0.8f, 0.3f) }; return c[(int)(GfxMap.Hash(x, y) * 3.99f)]; }
        public Color GlowColor(float x, float y) => glowCol.TryGetValue((long)y * 100000 + (long)x, out var c) ? c : new Color(1f, 0.85f, 0.6f);

        // a prop sprite (gfx/props/<name>_c/_n) centred at game position, rotated by deg (canvas sense)
        public GameObject Sprite(string name, float x, float y, float w, float h, int order, float deg, Transform par = null)
        {
            var go = GfxRes.MeshObj(name, par ?? root, GfxRes.Quad, GfxRes.Mat("props/" + name), order);
            go.transform.localPosition = GfxRes.P(x, y); go.transform.localScale = new Vector3(w, h, 1); go.transform.localRotation = Quaternion.Euler(0, 0, -deg);
            return go;
        }

        public void Door(int i, int x, int y, bool vert, float anim, bool broken, float sinceHit, bool open, float t)
        {
            while (doors.Count <= i) doors.Add(null);
            var d = doors[i];
            if (d == null || d.x != x || d.y != y)
            {
                int TS = map.TS; d = new DoorO { x = x, y = y, vert = vert };
                var pv = new GameObject("door").transform; pv.SetParent(root, false);
                pv.localPosition = vert ? GfxRes.P(x * TS + 16, y * TS) : GfxRes.P(x * TS, y * TS + 16); d.pivot = pv;
                d.leaf = Sprite("door", vert ? 0 : 16, vert ? 16 : 0, vert ? 8 : 32, vert ? 32 : 8, 30, 0, pv);
                if (vert) { d.leaf.transform.localScale = new Vector3(32, 8, 1); d.leaf.transform.localRotation = Quaternion.Euler(0, 0, 90); }
                d.brokenGo = Sprite("door_broken", x * TS + 16, y * TS + 16, 32, 32, 29, 0);
                doors[i] = d;
            }
            d.brokenGo.SetActive(broken); d.leaf.SetActive(!broken);
            float a = anim * 90f * 0.92f; float jx = 0, jy = 0; if (sinceHit < 0.18f) { jx = Random.Range(-2f, 2f); jy = Random.Range(-2f, 2f); }
            d.pivot.localRotation = Quaternion.Euler(0, 0, vert ? a : -a);
            int TS2 = map.TS; d.pivot.localPosition = (vert ? GfxRes.P(x * TS2 + 16, y * TS2) : GfxRes.P(x * TS2, y * TS2 + 16)) + new Vector3(jx, -jy, 0);
        }
        public void DoorsUsed(int n) { for (int i = n; i < doors.Count; i++) if (doors[i] != null) { Object.Destroy(doors[i].pivot.gameObject); Object.Destroy(doors[i].brokenGo); doors[i] = null; } }

        public void Gen(int i, int tx, int ty, float prog, bool done, bool rep, float t)
        {
            while (gens.Count <= i) gens.Add(null);
            var g = gens[i]; int TS = map.TS;
            if (g == null || g.tx != tx || g.ty != ty)
            {
                if (g != null) Object.Destroy(g.t.gameObject);
                g = new GenO { tx = tx, ty = ty }; var go = Sprite("gen", tx * TS + 16, ty * TS + 16, 48, 48, 14, 0); g.t = go.transform; g.body = go.GetComponent<MeshRenderer>();
                g.lamps = new Material[2];
                for (int k = 0; k < 2; k++) { var l = Sprite("genlamp", -0.16f + k * 0.32f, -0.30f, 0.16f, 0.16f, 15, 0, g.t); l.transform.localPosition = new Vector3((-2f + k * 4.4f) / 48f, 2f / 48f, -0.01f); l.transform.localScale = new Vector3(4.2f / 48f, 4.2f / 48f, 1); /* 5.1 generator panel lamps */ var m = new Material(GfxRes.Mat("props/genlamp")); l.GetComponent<MeshRenderer>().sharedMaterial = m; g.lamps[k] = m; }
                gens[i] = g;
            }
            for (int k = 0; k < 2; k++) { bool lit = prog >= (k + 1) * 0.5f - 1e-6f; g.lamps[k].SetColor("_EmisColor", lit ? new Color(0.3f, 1f, 0.35f, 1.6f) : new Color(0.5f, 0.05f, 0f, rep ? 0.6f + 0.4f * Mathf.Sin(t * 10) : 0.25f)); }
            float vib = rep && !done ? Mathf.Sin(t * 60) * 0.4f : 0; g.t.localPosition = GfxRes.P(tx * TS + 16 + vib, ty * TS + 16);
            if (g.done != done) { g.done = done; g.body.sharedMaterial = GfxRes.Mat(done ? "props/gen_done" : "props/gen"); }
        }
        public void GensUsed(int n) { for (int i = n; i < gens.Count; i++) if (gens[i] != null) { Object.Destroy(gens[i].t.gameObject); gens[i] = null; } }

        public void Locker(int tx, int ty, bool shake, float t)
        {
            if (!lockers.TryGetValue(ty * 1000 + tx, out var l)) return; int TS = map.TS;
            l.localPosition = GfxRes.P(tx * TS + 16 + (shake ? Mathf.Sin(t * 33) * 1.5f : 0), ty * TS + 16);
        }
        public void Gate(int i, int tx, int ty, float side, float anim, bool open, float lx, float ly, float prog, bool power, float t)
        {
            while (gates.Count <= i) gates.Add(null); int TS = map.TS;
            if (gates[i] == null) { var go = Sprite("gate", tx * TS + 16, ty * TS + 32, 32, 64, 28, 0); gates[i] = go.transform; }
            var g = gates[i]; float h = 64 * (1 - anim); g.localScale = new Vector3(32, Mathf.Max(0.01f, h), 1); g.localPosition = GfxRes.P(tx * TS + 16, ty * TS + h / 2);
        }
    }
}
