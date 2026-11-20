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
        // [z7_v362.js]
        public static O_IT362 IT362=new O_IT362{MED_T=4.5f,TOOL_T=2.5f,N=4,N_DUO=5,W=new O_W{decoy=0.40f,med=0.28f,tool=0.22f,torch=0.10f}};
        // [z7_v362.js]
        public static float itemSpawnCount(float duo)
        {
return (jt(duo) ? IT362.N_DUO : IT362.N);
        }
        // [z7_v362.js]
        public static string pickItemType()
        {
var r=random();float a=0;
foreach(var (k,w) in Obj_entries(IT362.W)){a+=w;if(r < a){return k;}}
return "decoy";
        }
        // [z7_v362.js]
        public static float isItemChan(Cv c)
        {
return (jt(c) && (c.type == "imed" || c.type == "itool"));
        }
        // [z7_v362.js] patch 1
        public static bool useItem__1(Surv s)
        {
if((((((!jt(s) || !jt(s.item)) || jt(s.ch.noItems)) || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return useItem__0(s);}
var t=s.item.type;
if(t == "med"){object tgt=null;if(s.hp >= s.maxHp){tgt=nearestBy(G.surv,s,56,(x)=>(x != s && x.state == "downed"));if(!jt(tgt)){if(s == G.you){toast("Ты цел — аптечка пока не нужна");}return false;}}if(jt(s.bot)){var k=nearestKiller(s);if((((jt(k) && !jt(k.gone)) && k.stun <= 0) && dist(s,k) < 260)){return false;}}s.chan=new Chan{type="imed",t=0,dur=IT362.MED_T,beat=0,tgt=tgt};s.act=null;s.sprint=false;if((jt(s.bot) && jt(s.ai))){s.ai.repairGen=null;}AU.click();if(s == G.you){toast("Аптечка: вскрываешь и перевязываешь… 4,5 с. Не двигайся!",1600);}return true;}
if(t == "tool"){var g=nearestBy(G.gens,s,64,(g)=>!jt(g.done));if((!jt(g) || jt(G.power))){if(s == G.you){toast("Подойди к генератору");}return false;}s.chan=new Chan{type="itool",t=0,dur=IT362.TOOL_T,beat=0,gen=g};s.act=null;s.sprint=false;AU.click();if(s == G.you){toast("Открываешь ящик с инструментами… 2,5 с",1400);}return true;}
return useItem__0(s);
        }
        // [z7_v362.js] patch 1
        public static void chanStop__1(Surv s, float why)
        {
var c=jand(s,s.chan);
if(!jt(isItemChan(c))){{chanStop__0(s,why);return;}}
s.chan=null;
if(s == G.you){toast(((why == "hit" ? "Удар! " : "")) + ((c.type == "imed" ? "Перевязка прервана" : "Ящик не открыт")),1300);}
        }
        // [z7_v362.js] patch 1
        public static void v32SurvT__1(Surv s, float dt)
        {
v32SurvT__0(s,dt);
var c=s.chan;
if(!jt(isItemChan(c))){return;}
c.beat-=0;
if((c.type == "imed" && random() < dt * 2)){AU.noise(0.05f,0.05f * Mathf.Max(0.2f,vAt(s.x,s.y,300)),new JO{{"f",3000},{"q",0.6f}});}
if(c.t < c.dur){return;}
s.chan=null;
if(!jt(s.item)){return;}
if(c.type == "imed"){var o=c.tgt;if(jt(o)){if((o.state == "downed" && dist(o,s) < 80)){revive(o,s);}else {if(s == G.you){toast("Союзник уже не здесь");}return;}}else {if(s.hp < s.maxHp){s.hp++;AU.heal();}else {return;}}if(s == G.you){toast((jt(o) ? "Союзник поднят!" : "Перевязано: +1 здоровье"),1200);}}else {var g=c.gen;if((((!jt(g) || jt(g.done)) || jt(G.power)) || dist(g,s) > 90)){if(s == G.you){toast("Генератор далеко");}return;}if(((s == G.you && jt(MG)) && MG.gen == g)){mgForceWin();}else {genAddProgress(g,0.25f,s);}AU.spark();}
s.item.uses--;
if(s.item.uses <= 0){s.item=null;}
        }
        // [z7_v362.js] patch 1
        public static void botSurv__1(Surv s, float dt)
        {
if(((jt(s) && jt(isItemChan(s.chan))) && s.state == "normal")){var k=nearestKiller(s);var dk=(jt(k) ? dist(s,k) : 1e9f);var seeK=(jt(k) ? killerVisibleTo(s,k) : false);if(((((jt(k) && !jt(k.gone)) && k.stun <= 0) && k.channel <= 0) && (dk < 150 || (jt(seeK) && dk < 240)))){chanStop(s,"flee");s.ai.fear=Mathf.Max(jor(s.ai.fear,0),3);s.ai.flee=null;}else {s.wantX=s.wantY=0;s.act=null;return;}}
{botSurv__0(s,dt);return;}
        }
        // [z7_v362.js] patch 5
        public static float drawV32Above__5(Cv c, float t)
        {
var r=drawV32Above__4(c,t);
if(jt(G)){foreach(var s in G.surv){if((!jt(isItemChan(s.chan)) || s.state != "normal")){continue;}c.font="bold 9px sans-serif";c.textAlign="center";c.fillCol=(s.chan.type == "imed" ? "#ff9aa8" : "#ffd08a");c.fillText((s.chan.type == "imed" ? "перевязка…" : "ящик…"),s.x,s.y - 36);}}
return r;
        }
        // [z7_v362.js] patch 4
        public static void stunKiller__4(float k, float d, float by)
        {
if(((((jt(by) && jt(by.item)) && by.item.type == "torch") && d == 2.5f) && jt(by.__strobe))){d=3.5f;}
{stunKiller__3(k,d,by);return;}
        }
        // [z7_v362.js] patch 2
        public static void useItem__2(Surv s)
        {
if(((jt(s) && jt(s.item)) && s.item.type == "torch")){s.__strobe=1;try{{useItem__1(s);return;}}finally{s.__strobe=0;}}
{useItem__1(s);return;}
        }
        // [z7_v362.js] patch 2
        public static void botSurv__2(Surv s, float dt)
        {
if((((((((jt(s) && s.state == "normal") && !jt(s.chan)) && jt(s.item)) && s.item.type == "med") && s.hp < s.maxHp) && !jt(s.act)) && !jt(s.hide))){var k=nearestKiller(s);if(((!jt(k) || jt(k.gone)) || (dist(s,k) > 340 && !jt(killerVisibleTo(s,k))))){if(jt(useItem(s))){return;}}}
{botSurv__1(s,dt);return;}
        }
        // [z7_v362.js] patch 4
        public static float startNight__4()
        {
var r=startNight__3();
try{if(((jt(G) && jt(G.diff)) && !jt(G.diff.__it362))){G.diff=Obj_assign(new JO{},G.diff,new JO{{"sRep",G.diff.sRep * 1.22f},{"__it362",1}});}}catch(System.Exception e){}
return r;
        }
        // [z7_v362.js] patch 5
        public static float startNight__5()
        {
try{foreach(var (tx,ty) in GEN_T){var i=I(tx,ty);if(!jt(objAt[i])){objAt[i]=O.GEN;}}}catch(System.Exception e){}
var r=startNight__4();
try{if(((jt(G) && jt(G.ev)) && !jt(jlen(G.gens)))){foreach(var (tx,ty) in GEN_T){objAt[(int)(I(tx,ty))]=O.NONE;}}}catch(System.Exception e){}
return r;
        }
        public static void __init_z7_v362_js()
        {
            try{ITEMS.torch.uses=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.tool.uses=1;}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.decoy.uses=2;}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.torch.desc="Редкий. Один ослепляющий разряд в луче фонаря";}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.tool.desc="Открыть ящик (2,5 с, не двигаясь) и сразу +25% к ремонту генератора рядом. Один раз";}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.med.desc="Вскрыть и перевязать (4,5 с, не двигаясь, удар прерывает): лечит одно ранение или поднимает союзника";}catch(Exception _ex){Debug.LogException(_ex);}
            try{ITEMS.decoy.desc="Шумная хлопушка отвлекает аниматроника";}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var nm in new string[]{"crossTint","crossDarkLight"}){if(typeof_(window[nm]) != "function"){continue;}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{{float wrap(float f)=>()=>{var hid=new List<object>();if(jt(G)){foreach(var s in G.surv){if(jt(isItemChan(s.chan))){hid.Add(new[]{s,s.chan});s.chan=null;}}}try{return f(s,dt);}finally{foreach(var (s,c) in hid){s.chan=c;}}};crossTint=wrap(crossTint);crossDarkLight=wrap(crossDarkLight);}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
