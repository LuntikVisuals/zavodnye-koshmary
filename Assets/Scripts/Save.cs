// The save object S — kept as the very same JSON document the JS game stores under localStorage key
// «zavodnye_koshmary_v1», so old saves load 1:1 (unknown fields are preserved untouched).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WW
{
    public class NoteDef { public string id, t, b; public bool house, aqua; }
    public static class Save
    {
        public const string KEY = "zavodnye_koshmary_v1";
        public static Dictionary<string, object> S;
        public static List<NoteDef> NOTES = new List<NoteDef>(); public static Dictionary<string, NoteDef> NOTEMAP = new Dictionary<string, NoteDef>();
        public static int SetDiff = 1;
        static Dictionary<string, object> Def;
        public static void Load()
        {
            if (S != null) return;
            var d = (Dictionary<string, object>)Json.Parse(Resources.Load<TextAsset>("Data/chars").text);
            Def = Json.O(d, "SAVE_DEFAULT");
            NOTES.Clear(); foreach (var n in Json.L(d, "NOTES")) { var nd = new NoteDef { id = Json.S(n, "id"), t = Json.S(n, "t"), b = Json.S(n, "b"), house = Json.Has(n, "house") && Truthy(((Dictionary<string, object>)n)["house"]), aqua = Json.Has(n, "aqua") && Truthy(((Dictionary<string, object>)n)["aqua"]) }; NOTES.Add(nd); NOTEMAP[nd.id] = nd; }
            string raw = PlayerPrefs.GetString(KEY, null);
            S = (Dictionary<string, object>)Json.Parse(Json.Write(Def));
            if (!string.IsNullOrEmpty(raw)) { try { if (Json.Parse(raw) is Dictionary<string, object> old) Merge(S, old); } catch { } }
        }
        static bool Truthy(object o) => o is bool b ? b : o is double v ? v != 0 : o != null;
        static void Merge(Dictionary<string, object> dst, Dictionary<string, object> src)
        {
            foreach (var kv in src)
            {
                if (kv.Value is Dictionary<string, object> sv && dst.TryGetValue(kv.Key, out var dv) && dv is Dictionary<string, object> dd) Merge(dd, sv);
                else dst[kv.Key] = kv.Value;
            }
        }
        public static void Write() { if (S != null) { PlayerPrefs.SetString(KEY, Json.Write(S)); PlayerPrefs.Save(); } }
        public static void ImportRaw(string json) { S = null; PlayerPrefs.SetString(KEY, json); Load(); }
        static Dictionary<string, object> Sub(string k) { Load(); if (!(S.TryGetValue(k, out var v) is true && v is Dictionary<string, object>)) S[k] = new Dictionary<string, object>(); return (Dictionary<string, object>)S[k]; }
        static List<object> NotesL() { Load(); if (!(S.TryGetValue("notes", out var v) && v is List<object>)) S["notes"] = new List<object>(); return (List<object>)S["notes"]; }
        public static bool HasNote(string id) => NotesL().Any(o => o as string == id);
        public static void AddNote(string id) { NotesL().Add(id); Write(); }
        public static int NotesCount => NotesL().Count;
        public static float Set(string k, float def) { var s = Sub("set"); return s.TryGetValue(k, out var v) && v is double d ? (float)d : v is bool b ? (b ? 1 : 0) : def; }
        public static bool Vib => Set("vib", 1) != 0;
        public static int RankRp() { var r = Sub("rank"); return r.TryGetValue("rp", out var v) && v is double d ? (int)d : 0; }
        public static bool GetFlag(string k) { var s = Sub("stats"); return s.TryGetValue(k, out var v) && Truthy(v); }
        public static void SetFlag(string k) { Sub("stats")[k] = 1.0; Write(); }
        public static void IncStat(string k) { var s = Sub("stats"); s[k] = (s.TryGetValue(k, out var v) && v is double d ? d : 0) + 1; Write(); }
        public static string SelH { get { var s = Sub("sel"); return s.TryGetValue("h", out var v) && v is string x ? x : "marina"; } }
        public static string SelK { get { var s = Sub("sel"); return s.TryGetValue("k", out var v) && v is string x ? x : "chorist"; } }
    }
}
