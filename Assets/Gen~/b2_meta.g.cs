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
        // [b2_meta.js]
        public static O_JASON_K JASON_K=new O_JASON_K{id="jasonk",name="Jason Voorhees",title="Хэллоуин · охотник",price=0,col="#3d4230",col2="#e8e4d8",eye="#dfe8ff",spd=0.84f,vis=1.05f,fanJ=true,pow=new O_pow{name="Преследование",cd=9,desc="Когда его никто не видит, он исчезает в тумане и появляется у тебя за спиной."},desc="Медленный и неутомимый. Хоккейная маска, мачете и привычка оказываться ближе, чем ты думал.",st=new List<float>{2,4,5}};
        // [b2_meta.js]
        public static List<string> ROMAN=new List<string>{"","I","II","III","IV","V","VI"};
        // [b2_meta.js]
        public static float MAST_MAX=60;
        // [b2_meta.js]
        public static List<float> hx2(float h)
        {
var n=parseInt(jslice(h,1));
return new[]{n >> 16,n >> 8 & 255,n & 255};
        }
        // [b2_meta.js]
        public static string mixC(float a, float b, float t)
        {
var A=hx2(a);var B=hx2(b);
return "#" + string.Join("",A.SelectL((v,i)=>(jstr(jround(v + (B[i] - v) * t))).PadStart(2,"0")));
        }
        // [b2_meta.js]
        public static List<string> NEONS=new List<string>{"#ff2bd6","#2bf0ff","#9dff2b","#ffd22b","#ff6a2b","#b07bff","#2bff9a"};
        // [b2_meta.js]
        public static Dictionary<string,O_SKIN_FX_e> SKIN_FX=new Dictionary<string,O_SKIN_FX_e>{{"rust",new O_SKIN_FX_e{name="Ржавый",pal=(b,i)=>new JO{{"col",mixC(b.col,"#6a3a1e",0.55f)},{"col2",mixC(b.col2,"#a0521e",0.5f)},{"eye","#ff8a3a"}}}},{"neon",new O_SKIN_FX_e{name="Неоновый",pal=(b,i)=>new JO{{"col",mixC(b.col,"#0e0c18",0.65f)},{"col2",NEONS[(int)(i % jlen(NEONS))]},{"eye",NEONS[(int)(i % jlen(NEONS))]}}}},{"ghost",new O_SKIN_FX_e{name="Призрачный",pal=(b,i)=>new JO{{"col",mixC(b.col,"#c8d8e8",0.6f)},{"col2",mixC(b.col2,"#eef6ff",0.6f)},{"eye","#9fe8ff"},{"hair",(jt(b.hair) ? mixC(b.hair,"#dfe8f0",0.5f) : null)}}}},{"gold",new O_SKIN_FX_e{name="Золотой",pal=(b,i)=>new JO{{"col",mixC(b.col,"#a8801e",0.65f)},{"col2","#ffe08a"},{"eye","#fff6c0"}}}},{"night",new O_SKIN_FX_e{name="Кошмарный",pal=(b,i)=>new JO{{"col",mixC(b.col,"#0a080c",0.72f)},{"col2","#8a0a18"},{"eye","#ff1a2a"}}}},{"carn",new O_SKIN_FX_e{name="Карнавал",pal=(b,i)=>new JO{{"col",mixC(b.col,(jt(i % 2) ? "#c83a8a" : "#3a7ac8"),0.55f)},{"col2",(jt(i % 2) ? "#3ad8c8" : "#ffd84a")},{"eye","#ffe14a"}}}},{"shadow",new O_SKIN_FX_e{name="Тень",pal=(b,i)=>new JO{{"col",mixC(b.col,"#101014",0.6f)},{"col2",mixC(b.col2,"#303040",0.5f)},{"eye","#b0b0ff"}}}},{"gear",new O_SKIN_FX_e{name="Шестерёнка",pal=(b,i)=>new JO{{"col",mixC(b.col,"#7a5a2a",0.55f)},{"col2","#d8b060"},{"eye","#ffd27a"}}}},{"pumpkin",new O_SKIN_FX_e{name="Тыква",pal=(b,i)=>new JO{{"col","#c8641a"},{"col2","#3a2a10"},{"eye","#ffb020"}}}}};
        // [b2_meta.js]
        public static List<string> MAST_FX=new List<string>{"rust","neon","ghost","gold","night"};
        // [b2_meta.js]
        public static Dictionary<string,object> SKINS=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static void addSkin(string id, string side, Ch ch, string fx, float src, O_SKIN_FX_e o)
        {
SKINS[id]=Obj_assign(new JO{{"id",id},{"side",side},{"ch",ch},{"fx",fx},{"src",src},{"name",jor(jand(o,o.name),SKIN_FX[fx].name)}},jor(o,new JO{}));
        }
        // [b2_meta.js]
        public static float ALLCH()
        {
return (HUNTERS.SelectL((h)=>new[]{"h",h})).ConcatL(KILLERS.SelectL((k)=>new[]{"k",k}));
        }
        // [b2_meta.js]
        public static Dictionary<string,object> _skCache=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static float chIndex(string id)
        {
if(id == "priest"){return 3;}
if(id == "musashi"){return 5;}
var a=ALLCH().WhereL((x)=>(x[1].id != "priest" && x[1].id != "musashi"));
for(int i=0;i < jlen(a);i++){if(a[i][1].id == id){return i;}}
return 0;
        }
        // [b2_meta.js]
        public static float msStage(string id)
        {
try{var m=jand(S.mast,S.mast[id]);return clamp(Mathf.Floor((jor(jand(m,m.lvl),0)) / 10f),1,6);}catch(System.Exception e){return 1;}
        }
        // [b2_meta.js]
        public static float msParse(string id, float sk)
        {
var m=jand(typeof_(sk) == "string",sk.match(new JRegex(@"^ms_(.+?)(?:_s([1-6]))?$","")));
if(((!jt(m) || m[1] != id) || !jt(SKINS[(int)("ms_" + id)]))){return 0;}
return (jt(m[2]) ? jnum(m[2]) : msStage(id));
        }
        // [b2_meta.js]
        public static float skinnedCh(string id, float skinId)
        {
var @base=jor(HMAP[id],KMAP[id]);
if((jt(skinId) && jslice(skinId,0,3) == "ms_")){var st=msParse(id,skinId);if((!jt(st) || !jt(@base))){return @base;}var key=id + "|ms" + st;if(jt(_skCache[key])){return _skCache[key];}var o=Obj_assign(new JO{},@base);var pal=(typeof_(msPal) == "function" ? msPal(@base,id,st) : new JO{});jeach(Obj_keys(pal),(k)=>{if(pal[k] != null){o[k]=pal[k];}});o.fx="ms";o.msStage=st;o.skinId="ms_" + id + "_s" + st;o.@base=@base;return _skCache[key]=o;}
if(((!jt(skinId) || !jt(SKINS[skinId])) || SKINS[skinId].ch != id)){return @base;}
var key=id + "|" + skinId;
if(jt(_skCache[key])){return _skCache[key];}
var sk=SKINS[skinId];
var pal=SKIN_FX[sk.fx].pal(@base,chIndex(id));
var o=Obj_assign(new JO{},@base);
jeach(Obj_keys(pal),(k)=>{if(pal[k] != null){o[k]=pal[k];}});
o.fx=sk.fx;
o.skinId=skinId;
o.@base=@base;
return _skCache[key]=o;
        }
        // [b2_meta.js]
        public static string curSkin(string id)
        {
var sid=S.skin[id];
return ((((jt(sid) && jt(S.own.skins.Contains(sid))) && jt(SKINS[sid])) && SKINS[sid].ch == id) ? sid : "");
        }
        // [b2_meta.js]
        public static float myCh(string id)
        {
return skinnedCh(id,curSkin(id));
        }
        // [b2_meta.js]
        public static List<O_FRAMES_e> FRAMES=new List<O_FRAMES_e>{new O_FRAMES_e{id="none",name="Без рамки",src="free",desc="Простая тёмная кайма."},new O_FRAMES_e{id="chains",name="Ржавые цепи",src="shop",price=400,desc="Цепи с ржавым замком, которыми заперли ворота в 1993-м."},new O_FRAMES_e{id="glass",name="Треснувшее стекло",src="shop",price=350,desc="Разбитое стекло витрины призов."},new O_FRAMES_e{id="claws",name="Следы когтей",src="shop",price=450,desc="Глубокие царапины — кто-то пытался добраться до тебя."},new O_FRAMES_e{id="tape",name="Лента «Не входить»",src="shop",price=300,desc="Полицейская лента с места происшествия."},new O_FRAMES_e{id="neon",name="Неон «Windup Wonderland»",src="shop",price=600,desc="Мигающая неоновая вывеска парка (анимированная)."},new O_FRAMES_e{id="wires",name="Искрящие провода",src="pass",desc="Оголённые провода генератора с искрами (анимированная)."},new O_FRAMES_e{id="curtain",name="Занавес сцены",src="pass",desc="Бархатный занавес главной сцены."},new O_FRAMES_e{id="mask",name="Маска в темноте",src="pass",desc="Из угла выглядывает маска аниматроника. Иногда моргает."},new O_FRAMES_e{id="gears",name="Заводные шестерни",src="pass",desc="Вращающиеся шестерни заводного механизма (анимированная)."},new O_FRAMES_e{id="terminal",name="Глитч терминала",src="ach",desc="Экран сервера под сценой со сбоями (анимированная). Награда «Архивариус»."},new O_FRAMES_e{id="pumpkin",name="Тыквенная рамка",src="event",pump=60,desc="Мерцающие фонари-тыквы и паутина. Хэллоуин."},new O_FRAMES_e{id="legend",name="Легенда парка",src="rank",desc="Золото, глаза в темноте и колесо обозрения. Награда ранга «Легенда парка»."}};
        // [b2_meta.js]
        public static Dictionary<string,object> FRMAP=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static Dictionary<string,object> BADGES=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static void addBadge(string id, float o)
        {
BADGES[id]=Obj_assign(new JO{{"id",id}},o);
        }
        // [b2_meta.js]
        public static List<O_RANKS_e> RANKS=new List<O_RANKS_e>{new O_RANKS_e{name="Новичок",col="#9a9a9a"},new O_RANKS_e{name="Сторож",col="#5a8ad8"},new O_RANKS_e{name="Механик",col="#c8843a"},new O_RANKS_e{name="Охотник",col="#4ac86a"},new O_RANKS_e{name="Кошмар",col="#e0303a"},new O_RANKS_e{name="Легенда парка",col="#ffd24a"}};
        // [b2_meta.js]
        public static float RP_DIV=100;
        // [b2_meta.js]
        public static List<string> TIER_N=new List<string>{"III","II","I"};
        // [b2_meta.js]
        public static O_rankDiff_r rankDiff__0(float rp)
        {
var t=clamp(rp / 1500f,0,1.15f);
var a=DIFF[0];var b=DIFF[2];
float L(float k)=>(t <= 1 ? lerp(a[k],b[k],t) : b[k] * (1 + (t - 1) * 0.35f));
return new O_rankDiff_r{name="Рейтинг",kSpd=L("kSpd"),kVis=L("kVis"),kReact=(t <= 1 ? lerp(a.kReact,b.kReact,t) : 0.18f),kSearch=Mathf.Min(0.95f,L("kSearch")),sRep=L("sRep"),sSmart=Mathf.Min(1.1f,L("sSmart")),time=jround(lerp(330,270,Mathf.Min(1,t))),ghost=L("ghost"),coin=1.2f};
        }
        // [b2_meta.js]
        public static Dictionary<string,string> TITLES=new Dictionary<string,string>{{"novice","Новичок смены"},{"lvl5","Ночной сторож"},{"lvl10","Опытный механик"},{"lvl20","Ветеран Windup"},{"lvl30","Хранитель парка"},{"arch","Архивариус"},{"pump","Тыквенный король"},{"main","Мейнстоун"},{"hunter","Охотник за тенями"},{"legend","Легенда парка"},{"season","Заводной сезон"},{"door","Живой засов"},{"blitz","Молния ночи"},{"jason","Пятница 13-е"},{"esc","Неуловимый"},{"ronin","Ронин"},{"swordpath","Путь меча"},{"sumi","Мастер туши"}};
        // [b2_meta.js]
        public static bool hasReward__0(Ent r)
        {
if(jt(r.sk)){return S.own.skins.Contains(r.sk);}
if(jt(r.fr)){return S.own.frames.Contains(r.fr);}
if(jt(r.bd)){return S.own.badges.Contains(r.bd);}
if(jt(r.ti)){return S.own.titles.Contains(r.ti);}
if(jt(r.ch)){return S.unl.h.Contains(r.ch);}
return false;
        }
        // [b2_meta.js]
        public static float grant__0(Ent r)
        {
if(jt(r.c)){S.coins+=r.c;S.stats.coinsTotal+=r.c;}
if(jt(r.p)){S.pumpkins+=r.p;}
if((jt(r.sk) && !jt(S.own.skins.Contains(r.sk)))){S.own.skins.Add(r.sk);}
if((jt(r.fr) && !jt(S.own.frames.Contains(r.fr)))){S.own.frames.Add(r.fr);}
if((jt(r.bd) && !jt(S.own.badges.Contains(r.bd)))){S.own.badges.Add(r.bd);}
if((jt(r.ti) && !jt(S.own.titles.Contains(r.ti)))){S.own.titles.Add(r.ti);}
if((jt(r.ch) && !jt(S.unl.h.Contains(r.ch)))){S.unl.h.Add(r.ch);}
return rewardLabel(r);
        }
        // [b2_meta.js]
        public static string rewardLabel__0(Ent r)
        {
if(jt(r.c)){return r.c + " монет";}
if(jt(r.p)){return r.p + " тыкв";}
if(jt(r.sk)){var k=SKINS[r.sk];var c=jor(HMAP[k.ch],KMAP[k.ch]);return "Скин «" + k.name + "» (" + c.name + ")";}
if(jt(r.fr)){return "Рамка «" + FRMAP[r.fr].name + "»";}
if(jt(r.bd)){return "Значок «" + BADGES[r.bd].name + "»";}
if(jt(r.ti)){return "Титул «" + TITLES[r.ti] + "»";}
if(jt(r.ch)){return "Персонаж " + FULLNAME(HMAP[r.ch]);}
return "";
        }
        // [b2_meta.js]
        public static float lvlNeed(float l)
        {
return 100 + l * 40;
        }
        // [b2_meta.js]
        public static float addPlayerXP(float x)
        {
var P=S.prof;
var @out=new List<object>();
P.xp+=x;
while((P.xp >= lvlNeed(P.lvl) && P.lvl < 99)){P.xp-=lvlNeed(P.lvl);P.lvl++;var rw=new[]{new O_rw_e{c=50}};if(P.lvl == 5){rw.Add(new JO{{"ti","lvl5"}});}if(P.lvl == 10){rw.Add(new JO{{"ti","lvl10"}});rw.Add(new JO{{"bd","b_lvl10"}});}if(P.lvl == 20){rw.Add(new JO{{"ti","lvl20"}});}if(P.lvl == 30){rw.Add(new JO{{"ti","lvl30"}});}(@out).Add(new JO{{"lvl",P.lvl},{"rw",rw.SelectL(grant)}});}
return @out;
        }
        // [b2_meta.js]
        public static float mastNeed(float l)
        {
return 50 + l * 5;
        }
        // [b2_meta.js]
        public static float mastOf(string id)
        {
return jor(S.mast[id],S.mast[id]=new JO{{"xp",0},{"lvl",0}});
        }
        // [b2_meta.js]
        public static List<O__none_e> mastRewards(string id, float l)
        {
var rw=new[]{new O_rw_e{c=25}};
if(l % 10 == 5){rw.Add(new JO{{"c",150}});}
if(l % 10 == 0){var t=l / 10f;if(t == 1){rw.Add(new JO{{"sk","ms_" + id}});}rw.Add(new JO{{"bd","mb_" + id + "_" + t}},new JO{{"c",300}});}
return rw;
        }
        // [b2_meta.js]
        public static float addMastXP__0(string id, float x)
        {
var m=mastOf(id);
var @out=new List<object>();
if(m.lvl >= MAST_MAX){return @out;}
m.xp+=x;
while((m.lvl < MAST_MAX && m.xp >= mastNeed(m.lvl))){m.xp-=mastNeed(m.lvl);m.lvl++;var rw=mastRewards(id,m.lvl);var ms=m.lvl % 10 == 0;if(jt(ms)){S.stats.mainstones++;grant(new JO{{"ti","main"}});}(@out).Add(new JO{{"id",id},{"lvl",m.lvl},{"ms",ms},{"tier",m.lvl / 10f},{"rw",rw.SelectL(grant)}});}
if(m.lvl >= MAST_MAX){m.xp=0;}
return @out;
        }
        // [b2_meta.js]
        public static double PASS_EPOCH=(new JDate(2026,9,11)).getTime();
        // [b2_meta.js]
        public static float DAYMS=86400000;
        // [b2_meta.js]
        public static float PASS_DAYS=30;
        // [b2_meta.js]
        public static float PASS_TIERS=50;
        // [b2_meta.js]
        public static float PASS_XP=150;
        // [b2_meta.js]
        public static float GOLD_PRICE=1500;
        // [b2_meta.js]
        public static double S1_END=ANIME_DATE;
        // [b2_meta.js]
        public static List<string> SEASON_NAMES=new List<string>{"Заводной Хэллоуин","Путь меча","Ледяная смена","Весенний ремонт","Летний парк"};
        // [b2_meta.js]
        public static Dictionary<string,O_PASS_FREE_e> PASS_FREE=new Dictionary<string,O_PASS_FREE_e>{{"3",new O_PASS_FREE_e{fr="curtain"}},{"10",new O_PASS_FREE_e{sk="p_artem_gear"}},{"15",new O_PASS_FREE_e{bd="b_s1"}},{"20",new O_PASS_FREE_e{c=200}},{"25",new O_PASS_FREE_e{sk="p_chorist_gear"}},{"30",new O_PASS_FREE_e{ti="season"}},{"35",new O_PASS_FREE_e{c=250}},{"40",new O_PASS_FREE_e{sk="p_lida_gear"}},{"45",new O_PASS_FREE_e{c=250}},{"50",new O_PASS_FREE_e{sk="p_moloch_gear"}}};
        // [b2_meta.js]
        public static Dictionary<string,O_PASS_GOLD_e> PASS_GOLD=new Dictionary<string,O_PASS_GOLD_e>{{"1",new O_PASS_GOLD_e{sk="p_springtrap_gear"}},{"5",new O_PASS_GOLD_e{fr="wires"}},{"10",new O_PASS_GOLD_e{sk="p_freddy_gear"}},{"15",new O_PASS_GOLD_e{c=300}},{"20",new O_PASS_GOLD_e{fr="mask"}},{"25",new O_PASS_GOLD_e{sk="p_midnight_gear"}},{"30",new O_PASS_GOLD_e{bd="b_s1gold"}},{"35",new O_PASS_GOLD_e{sk="p_ksenia_gear"}},{"40",new O_PASS_GOLD_e{sk="p_huntsman_gear"}},{"45",new O_PASS_GOLD_e{c=500}},{"48",new O_PASS_GOLD_e{sk="p_marina_gear"}},{"50",new O_PASS_GOLD_e{fr="gears"}}};
        // [b2_meta.js]
        public static Dictionary<string,O_PASS_FREE_N_e> PASS_FREE_N=new Dictionary<string,O_PASS_FREE_N_e>{{"5",new O_PASS_FREE_N_e{p=15}},{"10",new O_PASS_FREE_N_e{c=150}},{"15",new O_PASS_FREE_N_e{p=20}},{"20",new O_PASS_FREE_N_e{c=200}},{"25",new O_PASS_FREE_N_e{p=30}},{"30",new O_PASS_FREE_N_e{c=250}},{"35",new O_PASS_FREE_N_e{p=30}},{"40",new O_PASS_FREE_N_e{c=300}},{"45",new O_PASS_FREE_N_e{p=40}},{"50",new O_PASS_FREE_N_e{c=400}}};
        // [b2_meta.js]
        public static Dictionary<string,O_PASS_GOLD_N_e> PASS_GOLD_N=new Dictionary<string,O_PASS_GOLD_N_e>{{"1",new O_PASS_GOLD_N_e{c=120}},{"5",new O_PASS_GOLD_N_e{p=25}},{"10",new O_PASS_GOLD_N_e{c=250}},{"15",new O_PASS_GOLD_N_e{p=30}},{"20",new O_PASS_GOLD_N_e{c=300}},{"25",new O_PASS_GOLD_N_e{p=40}},{"30",new O_PASS_GOLD_N_e{c=350}},{"35",new O_PASS_GOLD_N_e{p=45}},{"40",new O_PASS_GOLD_N_e{c=400}},{"45",new O_PASS_GOLD_N_e{p=50}},{"50",new O_PASS_GOLD_N_e{c=600}}};
        // [b2_meta.js]
        public static List<object> passTables()
        {
return (((jt(S) && jt(S.pass)) && S.pass.season >= 2) ? new float[]{PASS_FREE_N,PASS_GOLD_N} : ((((jt(S) && jt(S.pass)) && S.pass.season == 1) && typeof_(PASS2_FREE) != "undefined") ? new float[]{PASS2_FREE,PASS2_GOLD} : new float[]{PASS_FREE,PASS_GOLD}));
        }
        // [b2_meta.js]
        public static float passFree(float t)
        {
return jor(passTables()[0][t],new JO{{"c",(t % 5 == 0 ? 100 : 40)}});
        }
        // [b2_meta.js]
        public static float passGold(float t)
        {
return jor(passTables()[1][t],new JO{{"c",(t % 5 == 0 ? 160 : 80)}});
        }
        // [b2_meta.js]
        public static float seasonIdx__0(float now)
        {
now=jor(now,JDate.now());
if(now < S1_END){return (jt(ANIME_DEBUG) ? 1 : 0);}
return 1 + Mathf.Floor(((float)(now - S1_END)) / (PASS_DAYS * DAYMS));
        }
        // [b2_meta.js]
        public static double seasonEnd__0(float i)
        {
return (i <= 0 ? S1_END : S1_END + i * PASS_DAYS * DAYMS);
        }
        // [b2_meta.js]
        public static float seasonName(float i)
        {
return (i == 0 ? SEASON_NAMES[0] : (i == 1 ? SEASON_NAMES[1] : SEASON_NAMES[(int)(2 + (i - 2) % (jlen(SEASON_NAMES) - 2))]));
        }
        // [b2_meta.js]
        public static O_seasonInfo_r seasonInfo()
        {
var i=seasonIdx();
var end=seasonEnd(i);
var ms=Mathf.Max(0,end - JDate.now());
return new O_seasonInfo_r{i=i,end=end,ms=ms,name="Сезон " + (i + 1) + " · «" + seasonName(i) + "»",daysLeft=Mathf.Max(0,Mathf.Ceil((float)ms / DAYMS))};
        }
        // [b2_meta.js]
        public static string fmtLeft(float ms)
        {
ms=Mathf.Max(0,ms);
var s=Mathf.Floor(ms / 1000f);var d=Mathf.Floor(s / 86400f);var h=Mathf.Floor(s % 86400 / 3600f);var m=Mathf.Floor(s % 3600 / 60f);var sec=s % 60;
string p(float n)=>jstr(n).PadStart(2,"0");
return ((jt(d) ? d + " д " : "")) + p(h) + ":" + p(m) + ":" + p(sec);
        }
        // [b2_meta.js]
        public static void checkSeason__0()
        {
var i=seasonIdx();
if(S.pass.season != i){if(S.pass.season >= 0){S.passHist[S.pass.season]=S.pass;}var old=S.passHist[i];S.pass=((jt(isObj(old)) && old.season == i) ? old : new JO{{"season",i},{"xp",0},{"gold",false},{"cf",new List<object>()},{"cg",new List<object>()}});/*DELETE*/S.passHist[i];var ks=Obj_keys(S.passHist).SelectL(Number).SortJ((a,b)=>a - b);while(jlen(ks) > 4){/*DELETE*/S.passHist[(int)(jshift(ks))];}save();}
        }
        // [b2_meta.js]
        public static float passTier()
        {
return Mathf.Min(PASS_TIERS,Mathf.Floor((float)S.pass.xp / PASS_XP));
        }
        // [b2_meta.js]
        public static float addPassXP(float x)
        {
var before=passTier();
S.pass.xp=Mathf.Min(S.pass.xp + x,PASS_TIERS * PASS_XP);
return passTier() - before;
        }
        // [b2_meta.js]
        public static List<O_QUESTS_e> QUESTS=new List<O_QUESTS_e>{new O_QUESTS_e{id="q_rounds",t="Сыграй 3 ночи",n=3,k="rounds"},new O_QUESTS_e{id="q_gens",t="Почини 3 генератора",n=3,k="gens"},new O_QUESTS_e{id="q_esc",t="Сбеги из парка или пиццерии",n=1,k="esc"},new O_QUESTS_e{id="q_hits",t="Ударь выживших 6 раз (аниматроником)",n=6,k="hits"},new O_QUESTS_e{id="q_rescue",t="Подними или спаси 2 союзников",n=2,k="rescues"},new O_QUESTS_e{id="q_pump",t="Собери 15 тыкв",n=15,k="pump"},new O_QUESTS_e{id="q_park",t="Сыграй 2 ночи на карте «Парк»",n=2,k="park"},new O_QUESTS_e{id="q_brace",t="Держи дверь 6 секунд",n=6,k="brace"},new O_QUESTS_e{id="q_stun",t="Ослепи или оттолкни аниматроника 2 раза",n=2,k="stuns"},new O_QUESTS_e{id="q_duo",t="Сыграй ночь в режиме «2 на 6»",n=1,k="duo"},new O_QUESTS_e{id="q_trap",t="Убери 2 ловушки аниматроников",n=2,k="traps"},new O_QUESTS_e{id="q_elims",t="Поймай 3 выживших",n=3,k="elims"},new O_QUESTS_e{id="q_notes",t="Найди 1 записку",n=1,k="notes"},new O_QUESTS_e{id="q_ranked",t="Сыграй 1 ночь в «Рейтинге»",n=1,k="ranked"}};
        // [b2_meta.js]
        public static Dictionary<string,object> QMAP=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static O_QUEST_RW QUEST_RW=new O_QUEST_RW{px=150,c=40};
        // [b2_meta.js]
        public static string dayKey__0(JDate d)
        {
d=jor(d,new JDate());
return d.getFullYear() + "-" + (jstr(d.getMonth() + 1)).PadStart(2,"0") + "-" + jstr(d.getDate()).PadStart(2,"0");
        }
        // [b2_meta.js]
        public static float daySeed(float k)
        {
float h=2166136261;
foreach(var ch in k){h^=ch.charCodeAt(0);h=Math.imul(h,16777619);}
return h >>> 0;
        }
        // [b2_meta.js]
        public static void checkQuests()
        {
var k=dayKey();
if((S.quests.day == k && jt(jlen(S.quests.list)))){return;}
var R=mulberry(daySeed("q" + k));
var pool=QUESTS.WhereL((q)=>(q.id != "q_notes" || jlen(S.notes) < jlen(NOTES)));
if(!jt(eventActive())){pool=pool.WhereL((q)=>q.id != "q_pump");}
var L=new List<object>();
while((jlen(L) < 3 && jt(jlen(pool)))){var i=Mathf.Floor(R() * jlen(pool));L.Add(new JO{{"id",pool[i].id},{"prog",0},{"claimed",false}});pool.Splice(i,1);}
S.quests=new O_quests{day=k,list=L};
save();
        }
        // [b2_meta.js]
        public static float questProgress(float r)
        {
var @out=new List<object>();
foreach(var q in S.quests.list){var d=QMAP[q.id];if((!jt(d) || jt(q.claimed))){continue;}var before=q.prog;q.prog=Mathf.Min(d.n,q.prog + (jor(r[(int)d.k],0)));if((q.prog >= d.n && before < d.n)){(@out).Add(d.t);}}
return @out;
        }
        // [b2_meta.js]
        public static float shopPool__0()
        {
return ((Obj_values(SKINS).WhereL((s)=>jand(s.src == "shop",chVisible(s.ch)))).SelectL((s)=>new JO{{"sk",s.id},{"price",s.price}})).ConcatL((FRAMES.WhereL((f)=>f.src == "shop")).SelectL((f)=>new JO{{"fr",f.id},{"price",f.price}}));
        }
        // [b2_meta.js]
        public static float dailyOffers__0()
        {
var k=dayKey();
var R=mulberry(daySeed("shop" + k));
var pool=shopPool();
var @out=new List<object>();
while((jlen(@out) < 4 && jt(jlen(pool)))){var i=Mathf.Floor(R() * jlen(pool));var o=(pool.Splice(i,1))[0];(@out).Add(Obj_assign(new JO{},o,new JO{{"price",jround(o.price * 0.7f / 10f) * 10},{"old",o.price}}));}
return @out;
        }
        // [b2_meta.js]
        public static List<O_EV_SHOP_e> EV_SHOP=new List<O_EV_SHOP_e>{new O_EV_SHOP_e{ch="jason",pump=250,label="Jason Voorhees — выживший класса «Боец»"},new O_EV_SHOP_e{sk="e_freddy_pumpkin",pump=120},new O_EV_SHOP_e{sk="e_springtrap_pumpkin",pump=120},new O_EV_SHOP_e{fr="pumpkin",pump=60},new O_EV_SHOP_e{bd="b_hallo",pump=40},new O_EV_SHOP_e{c=100,pump=15,rep=true,label="100 монет"}};
        // [b2_meta.js]
        public static List<O_ACH_e> ACH=new List<O_ACH_e>{new O_ACH_e{id="first_esc",name="Первый побег",desc="Сбеги из здания или парка.",goal=1,v=()=>S.stats.esc,rw=new List<O_rw_e>{new O_rw_e{c=60}}},new O_ACH_e{id="nogen",name="Чистые руки",desc="Сбеги, не починив ни одного генератора.",goal=1,v=()=>S.stats.nogenEsc,rw=new List<O_rw_e>{new O_rw_e{c=150}}},new O_ACH_e{id="blitz",name="Блиц",desc="Аниматроником поймай всех 4 выживших за 2 минуты.",goal=1,v=()=>S.stats.blitz,rw=new List<O_rw_e>{new O_rw_e{c=250},new O_rw_e{bd="b_blitz"},new O_rw_e{ti="blitz"}}},new O_ACH_e{id="door10",name="Стальная хватка",desc="Удержи дверь в сумме 10 секунд за одну ночь.",goal=10,v=()=>Mathf.Floor(S.stats.braceBest),rw=new List<O_rw_e>{new O_rw_e{c=120},new O_rw_e{bd="b_door"},new O_rw_e{ti="door"}}},new O_ACH_e{id="allnotes",name="Архивариус",desc="Собери 10 записок.",goal=10,v=()=>jlen(S.notes),rw=new List<O_rw_e>{new O_rw_e{c=300},new O_rw_e{bd="b_arch"},new O_rw_e{fr="terminal"},new O_rw_e{ti="arch"}}},new O_ACH_e{id="esc10",name="Неуловимый",desc="Сбеги 10 раз.",goal=10,v=()=>S.stats.esc,rw=new List<O_rw_e>{new O_rw_e{c=200},new O_rw_e{bd="b_esc"},new O_rw_e{ti="esc"}}},new O_ACH_e{id="gens25",name="Электрик",desc="Почини 25 генераторов.",goal=25,v=()=>S.stats.gens,rw=new List<O_rw_e>{new O_rw_e{c=200}}},new O_ACH_e{id="rescue10",name="Герой смены",desc="Подними или спаси союзников 10 раз.",goal=10,v=()=>S.stats.rescues,rw=new List<O_rw_e>{new O_rw_e{c=200}}},new O_ACH_e{id="stun10",name="Ослепитель",desc="Ослепи или оттолкни аниматроника 10 раз.",goal=10,v=()=>S.stats.stuns,rw=new List<O_rw_e>{new O_rw_e{c=150}}},new O_ACH_e{id="kwins10",name="Хозяин ночи",desc="Победи аниматроником 10 раз.",goal=10,v=()=>S.stats.kwins,rw=new List<O_rw_e>{new O_rw_e{c=250},new O_rw_e{bd="b_host"}}},new O_ACH_e{id="park",name="Турист",desc="Сыграй ночь на карте «Парк».",goal=1,v=()=>S.stats.parkRounds,rw=new List<O_rw_e>{new O_rw_e{c=60}}},new O_ACH_e{id="pump100",name="Тыквенный король",desc="Собери 100 тыкв за всё время.",goal=100,v=()=>S.stats.pumpTotal,rw=new List<O_rw_e>{new O_rw_e{p=30},new O_rw_e{bd="b_pump"},new O_rw_e{ti="pump"}}},new O_ACH_e{id="jason",name="Пятница 13-е",desc="Переживи ночь Хэллоуина до рассвета.",goal=1,v=()=>S.stats.evSurv,rw=new List<O_rw_e>{new O_rw_e{p=20},new O_rw_e{bd="b_jason"},new O_rw_e{ti="jason"}}},new O_ACH_e{id="rank3",name="Охотник за тенями",desc="Достигни ранга «Охотник».",goal=900,v=()=>S.rank.best,rw=new List<O_rw_e>{new O_rw_e{c=300},new O_rw_e{ti="hunter"}}},new O_ACH_e{id="main1",name="Первый Мейнстоун",desc="Достигни 10 уровня мастерства любым персонажем.",goal=1,v=()=>S.stats.mainstones,rw=new List<O_rw_e>{new O_rw_e{c=200}}},new O_ACH_e{id="lvl10",name="Ветеран",desc="Достигни 10 уровня игрока.",goal=10,v=()=>S.prof.lvl,rw=new List<O_rw_e>{new O_rw_e{c=200}}},new O_ACH_e{id="collector",name="Коллекционер",desc="Собери 10 скинов.",goal=10,v=()=>jlen(S.own.skins),rw=new List<O_rw_e>{new O_rw_e{c=250}}},new O_ACH_e{id="pass50",name="Сезон пройден",desc="Дойди до 50 уровня пропуска.",goal=50,v=()=>passTier(),rw=new List<O_rw_e>{new O_rw_e{c=500}}},new O_ACH_e{id="archive15",name="Полный архив",desc="Собери все 15 записок, включая новые (Hippo, Котопес, Spinner, Grimy, Dolly).",goal=15,v=()=>jlen(S.notes),rw=new List<O_rw_e>{new O_rw_e{c=400}}},new O_ACH_e{id="duo",name="Двое на шестерых",desc="Сыграй ночь в режиме «2 на 6».",goal=1,v=()=>S.stats.duoRounds,rw=new List<O_rw_e>{new O_rw_e{c=80}}},new O_ACH_e{id="cleaner",name="Чистота — залог жизни",desc="Убери 10 ловушек аниматроников.",goal=10,v=()=>S.stats.trapsCleared,rw=new List<O_rw_e>{new O_rw_e{c=150}}},new O_ACH_e{id="tentesc",name="Несчастливый день",desc="Выберись из лабиринта в шатре Hippo.",goal=1,v=()=>S.stats.tentEsc,rw=new List<O_rw_e>{new O_rw_e{c=120}}},new O_ACH_e{id="quests10",name="Исполнительный",desc="Выполни 10 ежедневных заданий.",goal=10,v=()=>S.stats.questsDone,rw=new List<O_rw_e>{new O_rw_e{c=200}}}};
        // [b2_meta.js]
        public static Dictionary<string,object> ACHMAP=new Dictionary<string,object>{};
        // [b2_meta.js]
        public static float checkAch()
        {
var @out=new List<object>();
foreach(var a in ACH){if(jt(S.ach.done.Contains(a.id))){continue;}if(a.v() >= a.goal){S.ach.done.Add(a.id);(@out).Add(a);}}
return @out;
        }
        // [b2_meta.js]
        public static float claimAch(string id)
        {
var a=ACHMAP[id];
if(((!jt(a) || !jt(S.ach.done.Contains(id))) || jt(S.ach.claimed.Contains(id)))){return null;}
S.ach.claimed.Add(id);
var L=a.rw.SelectL(grant);
save();
return L;
        }
        // [b2_meta.js]
        public static List<O__none_e> rankRewards__0(float ri)
        {
var rw=new[]{new O_rw_e{c=150 * ri},new O_rw_e{bd="b_rank" + ri}};
if(ri == 3){rw.Add(new JO{{"ti","hunter"}});}
if(ri == 5){rw.Add(new JO{{"fr","legend"}},new JO{{"ti","legend"}});}
return rw;
        }
        public static void __init_b2_meta_js()
        {
            try{SKIN_FX.ms=new O_ms{name="Мейнстоун",pal=()=>new JO{}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(ALLCH(),(_p0,i)=>{var (side,c)=_p0;addSkin("ms_" + c.id,side,c.id,"ms","mast",new JO{{"tier",1},{"ms",true},{"name",msThemeName(c.id) + " · Мейнстоун"}});if(c.id != "jason"){addSkin("s_" + c.id + "_carn",side,c.id,"carn","shop",new JO{{"price",(side == "h" ? 320 : 380)}});addSkin("s_" + c.id + "_shadow",side,c.id,"shadow","shop",new JO{{"price",(side == "h" ? 280 : 340)}});}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new string[]{"artem","chorist","lida","moloch","springtrap","freddy","midnight","ksenia","huntsman","marina"},(id)=>addSkin("p_" + id + "_gear",(jt(HMAP[id]) ? "h" : "k"),id,"gear","pass"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("e_freddy_pumpkin","k","freddy","pumpkin","event",new JO{{"name","Тыква Фредди"},{"pump",120}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("e_springtrap_pumpkin","k","springtrap","pumpkin","event",new JO{{"name","Тыква Спрингтрап"},{"pump",120}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(FRAMES,(f)=>FRMAP[f.id]=f);}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(ALLCH(),(_p0)=>{var (side,c)=_p0;for(int t=1;t <= 6;t++){addBadge("mb_" + c.id + "_" + t,new JO{{"name","Мейнстоун " + ROMAN[t] + " · " + c.name},{"desc","Мастерство " + t * 10 + " за " + ((side == "h" ? FULLNAME(c) : c.name)) + "."},{"kind","mast"},{"ch",c.id},{"side",side},{"tier",t}});}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new string[]{"b_arch","Архивариус","Найдены все 10 записок.","note","#9fe8ff"},new string[]{"b_blitz","Блиц","Поймал всех за 2 минуты.","bolt","#ff4a5a"},new string[]{"b_door","Живой засов","Удержал дверь 10 секунд за ночь.","door","#c8843a"},new string[]{"b_pump","Тыквенный король","Собрал 100 тыкв.","pumpkin","#ff8a1a"},new string[]{"b_jason","Пятница 13-е","Пережил ночь Хэллоуина.","mask","#e8e4d8"},new string[]{"b_hallo","Хэллоуин 2026","Значок события «Хэллоуин».","pumpkin","#ffb020"},new string[]{"b_s1","Заводной сезон","Участник сезона пропуска.","gear","#d8b060"},new string[]{"b_s1gold","Золотой сезон","Золотая линия пропуска.","crown","#ffd24a"},new string[]{"b_lvl10","Ветеран","Уровень игрока 10.","star","#7fd0ff"},new string[]{"b_esc","Беглец","10 побегов.","exit","#7fff9a"},new string[]{"b_host","Хозяин ночи","10 побед аниматроником.","eye","#ff3a4a"}},(_p0)=>{var (id,n,d,ic,col)=_p0;addBadge(id,new JO{{"name",n},{"desc",d},{"icon",ic},{"col",col}});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(RANKS,(r,i)=>{if(i > 0){addBadge("b_rank" + i,new JO{{"name","Ранг: " + r.name},{"desc","Достигнут ранг «" + r.name + "»."},{"kind","rank"},{"ri",i},{"col",r.col}});}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(QUESTS,(q)=>QMAP[q.id]=q);}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(ACH,(a)=>ACHMAP[a.id]=a);}catch(Exception _ex){Debug.LogException(_ex);}
            try{loadSave();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
