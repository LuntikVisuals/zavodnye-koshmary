using WWJS;
public static class Prog { public static void Main() { Realm.Init(); System.Console.WriteLine(R.NumToStr(0.1+0.2)+" "+R.ToFixed(1.005,2)+" "+R.NumToStr(1e21)+" "+R.NumToStr(123.456)+" "+R.NumToStr(1e-7)+" "+R.ToRadix(255,16)); } }
