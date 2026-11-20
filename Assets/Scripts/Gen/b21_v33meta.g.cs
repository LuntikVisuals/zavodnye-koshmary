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
        // [b21_v33meta.js]
        public static List<string> ANIME_TITLES=new List<string>{"ronin","swordpath","sumi"};
        // [b21_v33meta.js]
        public static List<List<string>> PASS2_SKINS=new List<List<string>>{new string[]{"musashi","ronin"},new string[]{"musashi","sumi"},new string[]{"marina","sakura"},new string[]{"artem","ronin"},new string[]{"lida","sakura"},new string[]{"ksenia","sumi"},new string[]{"springtrap","oni"},new string[]{"freddy","oni"},new string[]{"huntsman","ronin"}};
        // [b21_v33meta.js]
        public static Dictionary<string,O_PASS2_FREE_e> PASS2_FREE=new Dictionary<string,O_PASS2_FREE_e>{{"3",new O_PASS2_FREE_e{fr="sakura"}},{"8",new O_PASS2_FREE_e{c=150}},{"10",new O_PASS2_FREE_e{sk="p2_marina_sakura"}},{"15",new O_PASS2_FREE_e{bd="b_s2"}},{"20",new O_PASS2_FREE_e{c=200}},{"25",new O_PASS2_FREE_e{sk="p2_artem_ronin"}},{"30",new O_PASS2_FREE_e{ti="ronin"}},{"33",new O_PASS2_FREE_e{bd="b_ronin"}},{"35",new O_PASS2_FREE_e{c=250}},{"40",new O_PASS2_FREE_e{sk="p2_springtrap_oni"}},{"45",new O_PASS2_FREE_e{c=250}},{"50",new O_PASS2_FREE_e{sk="p2_musashi_sumi"}}};
        // [b21_v33meta.js]
        public static Dictionary<string,O_PASS2_GOLD_e> PASS2_GOLD=new Dictionary<string,O_PASS2_GOLD_e>{{"1",new O_PASS2_GOLD_e{sk="p2_musashi_ronin"}},{"5",new O_PASS2_GOLD_e{fr="katana"}},{"10",new O_PASS2_GOLD_e{sk="p2_freddy_oni"}},{"15",new O_PASS2_GOLD_e{c=300}},{"20",new O_PASS2_GOLD_e{fr="manga"}},{"25",new O_PASS2_GOLD_e{sk="p2_lida_sakura"}},{"30",new O_PASS2_GOLD_e{bd="b_s2gold"}},{"35",new O_PASS2_GOLD_e{sk="p2_huntsman_ronin"}},{"40",new O_PASS2_GOLD_e{ti="swordpath"}},{"42",new O_PASS2_GOLD_e{ti="sumi"}},{"45",new O_PASS2_GOLD_e{c=500}},{"48",new O_PASS2_GOLD_e{sk="p2_ksenia_sumi"}},{"50",new O_PASS2_GOLD_e{fr="torii"}}};
        public static void __init_b21_v33meta_js()
        {
            try{SKIN_FX.ronin=new O_ronin{name="Ронин",pal=(b,i)=>new JO{{"col",mixC(b.col,"#1c2238",0.7f)},{"col2","#b8242a"},{"eye","#ff5a4a"},{"hair",(jt(b.hair) ? mixC(b.hair,"#0a0a10",0.6f) : null)}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.sakura=new O_sakura{name="Сакура",pal=(b,i)=>new JO{{"col",mixC(b.col,"#f2b8c8",0.55f)},{"col2","#fff0f4"},{"eye","#ff7aa8"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.sumi=new O_sumi{name="Тушь",pal=(b,i)=>new JO{{"col",mixC(b.col,"#1a1a1a",0.75f)},{"col2","#f0ece0"},{"eye","#f0ece0"},{"hair",(jt(b.hair) ? "#0c0c0c" : null)},{"skin",(jt(b.skin) ? mixC(b.skin,"#e8e4dc",0.6f) : null)}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.oni=new O_oni{name="Они",pal=(b,i)=>new JO{{"col",mixC(b.col,"#8a1418",0.65f)},{"col2","#1a0a0a"},{"eye","#ffd23a"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(PASS2_SKINS,(_p0)=>{var (id,fx)=_p0;addSkin("p2_" + id + "_" + fx,(jt(HMAP[id]) ? "h" : "k"),id,fx,"pass",new JO{{"anime",true}});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new JO{{"id","sakura"},{"name","Ветви сакуры"},{"src","pass"},{"anime",true},{"desc","Ветви цветущей сакуры, лепестки падают (анимированная). Сезон 2."}},new JO{{"id","katana"},{"name","Скрещённые мечи"},{"src","pass"},{"anime",true},{"desc","Два меча в ножнах и красная нить. Сезон 2."}},new JO{{"id","manga"},{"name","Панель манги"},{"src","pass"},{"anime",true},{"desc","Чёрно-белая рамка с растром и линиями скорости (анимированная). Сезон 2."}},new JO{{"id","torii"},{"name","Красные ворота"},{"src","pass"},{"anime",true},{"desc","Красные ворота храма и закатное солнце (анимированная). Сезон 2."}}},(f)=>{FRAMES.Add(f);FRMAP[f.id]=f;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new string[]{"b_s2","Путь меча","Участник сезона «Путь меча».","sword","#d8d8e8"},new string[]{"b_s2gold","Золотой клинок","Золотая линия сезона «Путь меча».","sun","#ffd24a"},new string[]{"b_ronin","Странник","Награда пропуска сезона «Путь меча».","sakura","#ff9ab8"}},(_p0)=>{var (id,n,d,ic,col)=_p0;addBadge(id,new JO{{"name",n},{"desc",d},{"icon",ic},{"col",col},{"anime",true}});});}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
