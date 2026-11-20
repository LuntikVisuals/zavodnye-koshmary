// AUTO-TRANSLATED from the v4.0.1 JS by tools/tx/tx.js (spec all.json). Do not hand-edit: fix via the spec "rep" list or the transpiler.
#pragma warning disable CS0162,CS0219,CS0168,CS0649,CS0414
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
using static WW.TX;
using static WW.DB;
using static WW.Dr;
namespace WW
{
    public static partial class W
    {
        // [b18_v35.js]
        public static string MICHAEL_DESC="Молчаливая фигура в тёмном рабочем комбинезоне и белой маске без всякого выражения. Он никогда не бежит и никогда не торопится — просто идёт следом, пока ты не останешься один. Как он оказался в Windup Wonderland, не знает никто.";
        // [b18_v35.js]
        public static string MICHAEL_CREDIT="Майкл Майерс — персонаж фильма «Хэллоуин» (Halloween, 1978) Джона Карпентера и Дебры Хилл; все права принадлежат их правообладателям. Рисунок оригинальный, фан-трибьют.";
        // [b18_v35.js]
        public static string MICHAEL_CREDIT_SHORT="Джейсон Вурхиз (Friday the 13th) и Майкл Майерс («Хэллоуин», 1978, Джон Карпентер и Дебра Хилл) — персонажи фильмов; все права принадлежат их правообладателям.";
        // [b18_v35.js] patch 2
        public static string creditText__2()
        {
return jrep(creditText__1(),"Джейсон Вурхиз — персонаж фильмов Friday the 13th; все права принадлежат их правообладателям.",MICHAEL_CREDIT_SHORT);
        }
        public static void __init_b18_v35_js()
        {
            try{NEWK.michael=1;}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
