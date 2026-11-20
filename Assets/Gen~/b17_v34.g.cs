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
        // [b17_v34.js]
        public static float MUS_PASS_TIER=25;
        // [b17_v34.js]
        public static string RYUK_DESC="Бог смерти из мира шинигами. Ему стало скучно — и он явился в мир людей, чтобы забрать тех, кому суждено умереть. Говорят, в Windup Wonderland его привёл запах яблок из старой закусочной у главной сцены.";
        // [b17_v34.js]
        public static string RYUK_CREDIT="Рюк — персонаж Death Note; права принадлежат Цугуми Оба и Такэси Обата.";
        // [b17_v34.js] patch 1
        public static string creditText__1()
        {
return creditText__0() + ((jt(animeOn()) ? " " + RYUK_CREDIT : ""));
        }
        public static void __init_b17_v34_js()
        {
            try{ANIME_CHARS.ryuk=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{HMAP.musashi.price=0;}catch(Exception _ex){Debug.LogException(_ex);}
            try{HMAP.musashi.passTier=MUS_PASS_TIER;}catch(Exception _ex){Debug.LogException(_ex);}
            try{NEWK.ryuk=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{HMAP.priest.quote="Истинному воину меч не нужен.";}catch(Exception _ex){Debug.LogException(_ex);}
            try{HMAP.priest.desc=jrep(HMAP.priest.desc,new JRegex(@"\s*$",""),"") + " Его девиз: «Истинному воину меч не нужен.»";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
