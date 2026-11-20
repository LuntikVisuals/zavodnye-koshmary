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
        // [zc_v38a_chars.js]
        public static string JESTER_DESC="Шут выступал в шатре ещё до пожара: жонглировал, прятал в коробках «сюрпризы» и громче всех смеялся над собственными шутками. Мешковина вместо лица, прорези-полумесяцы, рот зашит. После бури 1993 года его маску нашли в пепле — с замком на губах. Замок больше не держит.";
        // [zc_v38a_chars.js]
        public static string ECHO_DESC="Эхо построил Tyler Albright ещё до того, как появился парк: худой аниматроник с острыми пальцами-иглами и пустым лицом. Он умеет то, чего не умеет ни одна машина, — двигать вещи нитями, которых не видно. В ночь бури 1993 года Эхо исчез, а через неделю в системе парка появилась «раздача приказов». Его единственный друг — Марионетка. Он помнит всех, кто его забыл.";
        public static void __init_zc_v38a_chars_js()
        {
            try{jeach(new string[]{"jester","echo"},(id)=>{KMAP[id]=KILLERS.Find1((k)=>k.id == id);NEWK[id]=1;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(STARS,new JO{{"jester",4},{"echo",5}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{for(var i=jlen(TEASERS) - 1;i >= 0;i--){if(TEASERS[i].id == "tjester"){TEASERS.Splice(i,1);}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(DEF_SAVE.stats,new JO{{"v38boxes",0},{"v38balls",0},{"v38fake",0},{"v38threads",0},{"v38swaps",0},{"v38s2end",0},{"v38s3intro",0}});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
