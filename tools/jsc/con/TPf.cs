using WWJS; using WWGen; using System; using System.IO;
public static class Prog {
  const string W = "/workspace/ww-native/Assets/StreamingAssets/ww";
  static V CallG(string name, params V[] a) => R.CallA(Realm.Global.Get(PK.Of(name)), V.Undef, a);
  public static int Main(string[] argv) {
    Realm.Init();
    var logs = new System.Text.StringBuilder();
    var psw = System.Diagnostics.Stopwatch.StartNew(); Realm.G("__pf_now", R.Fn("__pf_now", 0, (F0)(th => psw.Elapsed.TotalMilliseconds)));
    Realm.G("__dt_log", R.Fn("__dt_log", 1, (F1)((th, s) => { logs.Append(R.ToStr(s)).Append('\n'); return default; })));
    Realm.G("__dt_read", R.Fn("__dt_read", 1, (F1)((th, p) => { var s = R.ToStr(p).Replace("file:///android_asset/", ""); if (s.StartsWith("./")) s = s.Substring(2); if (s.StartsWith("/")) s = s.Substring(1); var f = Path.Combine(W, s); return File.Exists(f) ? (V)File.ReadAllText(f) : V.Null; })));
    Realm.EvalHook = src => { var m = System.Text.RegularExpressions.Regex.Match(src, @"^\s*(?:/\*[\s\S]*?\*/\s*)?\(window\.WWREC=window\.WWREC\|\|\{\}\)\['([^']+)'\]='([^']*)'"); if (m.Success) { var o = Realm.Global.Get(PK.Of("WWREC")); if (!(o.o is JsObject)) { o = JsObject.New(); Realm.Global.Set(PK.Of("WWREC"), o); } R.Set(o, PK.Of(m.Groups[1].Value), m.Groups[2].Value); return default; } throw R.SyntaxErr("eval unsupported: " + src.Substring(0, Math.Min(80, src.Length))); };
    var sw = System.Diagnostics.Stopwatch.StartNew();
    try {
      Scripts.Run_S_dt_host(); Scripts.Run_S_platform();
      CallG("__input", "[[\"rs\",1280,720,2,0,0,0,0]]");
      CallG("__boot", File.ReadAllText(W + "/index.html"), "file:///android_asset/index.html", false);
      Scripts.Run_S_game(); Scripts.Run_S_dt_harness(); Scripts.Run_S_dt_screens(); Scripts.Run_S_pf_driver();
      Realm.RunMicrotasks();
      V which = argv.Length > 0 ? (V)R.CallM(argv[0], PK.Of("split"), ",") : V.Null;
      var r = CallG("__pf_main");
      Console.WriteLine(R.ToStr(r)); Console.WriteLine("--- host log"); Console.Write(logs.ToString());
    } catch (Exception e) { Console.WriteLine("EXC " + e); Console.Write(logs.ToString()); }
    Console.Error.WriteLine("ms " + sw.ElapsedMilliseconds);
    return 0;
  }
}
