// Data tables loaded from Resources/Data/*.json — exported 1:1 from the runtime of v4.0.1 (tools/dumpdata.py, tools/bake.py).
// Nothing here is hand-typed: all numbers come from the original game.
using System.Collections.Generic;
using UnityEngine;

namespace WW
{
    public partial class Abil { public string name, desc; public float cd; }
    public partial class Ch
    {
        public string id, name, nick, sur, title, col, col2, hair, skin, eye, item, pas, desc, fx;
        public float price, spd = 1, sta = 1, rep = 1, stealth = 1, light = 1, vis = 1, detect = 1, hp;
        public bool noItems, noRepair;
        public Abil abil, pow;
        public bool isKiller;
        public Dictionary<string, object> raw;
        public Ch @base; public string skinId; public float msStage;
        public Ch Clone() => (Ch)MemberwiseClone();
    }
    public partial class ItemDef { public string id, name, desc, col; public int uses; }
    public partial class Tier { public string name; public float kSpd, kVis, kReact, kSearch, sRep, sSmart, time, ghost, coin, aim, mist; public int legacy; }

    public static class DB
    {
        public static List<Ch> HUNTERS = new List<Ch>(), KILLERS = new List<Ch>();
        public static Dictionary<string, Ch> HMAP = new Dictionary<string, Ch>(), KMAP = new Dictionary<string, Ch>();
        public static Dictionary<string, ItemDef> ITEMS = new Dictionary<string, ItemDef>();
        public static List<Tier> BOT_TIERS = new List<Tier>();
        public static float IT_MED_T, IT_TOOL_T; public static int IT_N, IT_N_DUO; public static List<KeyValuePair<string, float>> IT_W = new List<KeyValuePair<string, float>>();
        public static List<object> RANKS;
        // Phase 1: characters whose full kit is ported natively (the rest follow in the next phases, see PORT_PLAN.md)
        public static readonly HashSet<string> PORTED_S = new HashSet<string> { "marina", "artem", "lida", "gleb", "ksenia", "pavel" };
        public static readonly HashSet<string> PORTED_K = new HashSet<string> { "chorist", "huntsman", "announcer", "midnight" };
        static bool loaded;

        static Abil A(object o) => o == null ? null : new Abil { name = Json.S(o, "name"), desc = Json.S(o, "desc"), cd = Json.F(o, "cd") };
        static Ch C(object o, bool k)
        {
            var c = new Ch
            {
                raw = (Dictionary<string, object>)o, isKiller = k,
                id = Json.S(o, "id"), name = Json.S(o, "name"), nick = Json.S(o, "nick"), sur = Json.S(o, "sur"), title = Json.S(o, "title"),
                col = Json.S(o, "col"), col2 = Json.S(o, "col2"), hair = Json.S(o, "hair"), skin = Json.S(o, "skin"), eye = Json.S(o, "eye"), item = Json.S(o, "item"),
                pas = Json.S(o, "pas"), desc = Json.S(o, "desc"), fx = Json.S(o, "fx"),
                price = Json.F(o, "price"), spd = Json.F(o, "spd", 1), sta = Json.F(o, "sta", 1), rep = Json.F(o, "rep", 1), stealth = Json.F(o, "stealth", 1), light = Json.F(o, "light", 1),
                vis = Json.F(o, "vis", 1), detect = Json.F(o, "detect", 1), hp = Json.F(o, "hp", 0),
                noItems = Json.S(o, "noItems") == "True", noRepair = Json.S(o, "noRepair") == "True",
                abil = A(Json.O(o, "abil")), pow = A(Json.O(o, "pow")),
            };
            return c;
        }
        public static void Load()
        {
            if (loaded) return; loaded = true;
            { var root0 = Json.Parse(Resources.Load<TextAsset>("Data/chars").text); var so = Json.L(root0, "SOLIDO"); M.SOLIDO = new int[256]; for (int i = 0; i < so.Count; i++) M.SOLIDO[i] = (int)(double)so[i]; }
            var d = Json.Parse(Resources.Load<TextAsset>("Data/chars").text);
            foreach (var o in Json.L(d, "HUNTERS")) { var c = C(o, false); HUNTERS.Add(c); HMAP[c.id] = c; }
            foreach (var o in Json.L(d, "KILLERS")) { var c = C(o, true); KILLERS.Add(c); KMAP[c.id] = c; }
            foreach (var kv in Json.O(d, "ITEMS")) ITEMS[kv.Key] = new ItemDef { id = kv.Key, name = Json.S(kv.Value, "name"), desc = Json.S(kv.Value, "desc"), col = Json.S(kv.Value, "col"), uses = (int)Json.F(kv.Value, "uses") };
            foreach (var o in Json.L(d, "BOT_TIERS")) BOT_TIERS.Add(new Tier
            {
                name = Json.S(o, "name"), kSpd = Json.F(o, "kSpd"), kVis = Json.F(o, "kVis"), kReact = Json.F(o, "kReact"), kSearch = Json.F(o, "kSearch"), sRep = Json.F(o, "sRep"),
                sSmart = Json.F(o, "sSmart"), time = Json.F(o, "time"), ghost = Json.F(o, "ghost"), coin = Json.F(o, "coin"), aim = Json.F(o, "aim"), mist = Json.F(o, "mist"), legacy = (int)Json.F(o, "legacy")
            });
            var it = Json.O(d, "IT362"); IT_MED_T = Json.F(it, "MED_T"); IT_TOOL_T = Json.F(it, "TOOL_T"); IT_N = (int)Json.F(it, "N"); IT_N_DUO = (int)Json.F(it, "N_DUO");
            foreach (var kv in Json.O(it, "W")) IT_W.Add(new KeyValuePair<string, float>(kv.Key, (float)(double)kv.Value));
            RANKS = Json.L(d, "RANKS");
        }
        public static Tier Copy(Tier t) => new Tier { name = t.name, kSpd = t.kSpd, kVis = t.kVis, kReact = t.kReact, kSearch = t.kSearch, sRep = t.sRep, sSmart = t.sSmart, time = t.time, ghost = t.ghost, coin = t.coin, aim = t.aim, mist = t.mist, legacy = t.legacy };
    }
}
