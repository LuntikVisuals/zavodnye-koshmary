// One-time import of the 4.x Android WebView save (localStorage) into the Unity storage file. See SAVE_MIGRATION.md.
using System.Collections;
using System.IO;
using UnityEngine;

namespace WW
{
    public static class Migration
    {
        public static IEnumerator Run()
        {
            string flag = Path.Combine(Application.persistentDataPath, ".ww_migrated");
            if (File.Exists(flag)) yield break;
#if UNITY_ANDROID && !UNITY_EDITOR
            string json = null;
            using (var cls = new AndroidJavaClass("com.luntikvisuals.ww.WWMigrate"))
            using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                cls.CallStatic("start", act);
                float t0 = Time.realtimeSinceStartup;
                while (!cls.CallStatic<bool>("isDone") && Time.realtimeSinceStartup - t0 < 6f) yield return null;
                json = cls.CallStatic<bool>("isDone") ? cls.CallStatic<string>("result") : null;
            }
            if (json != null && json.Length > 2)
            {
                // the new storage only gets keys it does not already have (never overwrite newer Unity progress)
                var cur = MiniJson.Parse(Host.StoreLoad()) as System.Collections.Generic.Dictionary<string, object>;
                var old = MiniJson.Parse(json) as System.Collections.Generic.Dictionary<string, object>;
                int n = 0;
                if (old != null) foreach (var kv in old) if (cur == null || !cur.ContainsKey(kv.Key)) { Host.StoreSet(kv.Key, kv.Value as string ?? ""); n++; }
                Host.StoreFlush(true);
                Debug.Log("WW_MIGRATE imported " + n + " keys from the 4.x WebView save");
            }
            else Debug.Log("WW_MIGRATE nothing to import");
            if (json != null) File.WriteAllText(flag, "1");
#endif
            yield break;
        }
    }
}
