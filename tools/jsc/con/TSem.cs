using WWJS; using WWGen; using System;
public static class Prog { public static void Main() {
  Realm.Init();
  var timers = new System.Collections.Generic.List<V>();
  Realm.G("setTimeout", R.Fn("setTimeout", 2, (FA)((th, a) => { timers.Add(a.Length > 0 ? a[0] : default); return 1; })));
  var con = JsObject.New(); con.Set(PK.Of("log"), R.Fn("log", 1, (FA)((th, a) => { Console.WriteLine(string.Join(" ", Array.ConvertAll(a, x => R.ToStr(x)))); return default; }))); Realm.G("console", con);
  try { Scripts.Run_S_sem(); Realm.RunMicrotasks(); Console.WriteLine(R.ToStr(R.Call(GL.c_finish.Get(), V.Undef))); }
  catch (Exception e) { Console.WriteLine("EXC " + e); }
} }
