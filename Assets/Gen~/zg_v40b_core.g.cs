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
        // [zg_v40b_core.js]
        public static O_V40_PRE V40_PRE=new O_V40_PRE{sk=new HashSet<object>(Obj_keys(SKINS)),fr=new HashSet<object>(FRAMES.SelectL((f)=>f.id)),bd=new HashSet<object>(Obj_keys(BADGES))};
        // [zg_v40b_core.js]
        public static O_v40 V40()
        {
if((!jt(S.v40) || !jt(isObj(S.v40)))){S.v40=new O_v40{};}
var V=S.v40;
if(!jt(isObj(V.mig))){V.mig=new O_mig{};}
float n(float v,float hi)=>(((typeof_(v) == "number" && jt(isFinite(v))) && v > 0) ? Mathf.Floor(Mathf.Min(v,hi)) : 0);
V.pearls=n(V.pearls,1e6f);
if(!jt((V.promo is System.Collections.IList))){V.promo=new List<object>{};}
if(!jt(isObj(V.terr))){V.terr=new O_terr{};}
return V;
        }
        // [zg_v40b_core.js]
        public static O_terr v40T()
        {
var T=V40().terr;
float n(float v,float hi)=>(((typeof_(v) == "number" && jt(isFinite(v))) && v > 0) ? Mathf.Floor(Mathf.Min(v,hi)) : 0);
T.seeds=n(T.seeds,1e6f);
if(!jt((T.items is System.Collections.IList))){T.items=new List<O_items_e>{};}
if(!jt((T.beds is System.Collections.IList))){T.beds=new List<O_beds_e>{};}
if(!jt(isObj(T.inv))){T.inv=new O_inv{};}
if(!jt(isObj(T.crops))){T.crops=new O_crops{};}
if(!jt(isObj(T.tut))){T.tut=new O_tut{};}
if(!jt((T.likes is System.Collections.IList))){T.likes=new List<object>{};}
return T;
        }
        // [zg_v40b_core.js]
        public static float pearls()
        {
return V40().pearls;
        }
        // [zg_v40b_core.js]
        public static float addPearls(float n, float why)
        {
var V=V40();
n=jor(Mathf.Floor(n),0);
V.pearls=Mathf.Max(0,Mathf.Min(1e6f,V.pearls + n));
if(n > 0){V.pearlsTotal=(((int)(V.pearlsTotal))) + n;}
try{updPearls();}catch(System.Exception e){}
return V.pearls;
        }
        // [zg_v40b_core.js]
        public static float addSeeds(float n)
        {
var T=v40T();
T.seeds=Mathf.Max(0,Mathf.Min(1e6f,T.seeds + (jor(Mathf.Floor(n),0))));
return T.seeds;
        }
        // [zg_v40b_core.js]
        public static void updPearls()
        {
jeach(document.querySelectorAll(".prlval"),(e)=>e.textContent=pearls());
        }
        // [zg_v40b_core.js] patch 4
        public static string grant__4(Ent r)
        {
if(!jt(r)){return "";}
var x=r;
if(((jt(r.pr) || jt(r.sd)) || jt(r.p))){x=Obj_assign(new JO{},r);if(jt(r.pr)){addPearls(r.pr);/*DELETE*/x.pr;}if((jt(r.sd) || jt(r.p))){addSeeds((((int)(r.sd))) + (((int)(r.p))));/*DELETE*/x.sd;/*DELETE*/x.p;}}
if(jt(jlen(Obj_keys(x)))){grant__3(x);}
return rewardLabel(r);
        }
        // [zg_v40b_core.js] patch 5
        public static string rewardLabel__5(Ent r)
        {
if((jt(r) && ((jt(r.pr) || jt(r.sd)) || jt(r.p)))){var P=new List<object>();if(jt(r.c)){P.Add(r.c + " монет");}if(jt(r.pr)){P.Add(r.pr + " жемчуга");}if((jt(r.sd) || jt(r.p))){P.Add((((int)(r.sd))) + (((int)(r.p))) + " звёздных семян");}var x=Obj_assign(new JO{},r);/*DELETE*/x.pr;/*DELETE*/x.sd;/*DELETE*/x.p;/*DELETE*/x.c;if(jt(jlen(Obj_keys(x)))){P.Add(rewardLabel__4(x));}return string.Join(" + ",P);}
return rewardLabel__4(r);
        }
        // [zg_v40b_core.js]
        public static void drawPearl(Cv c, float x, float y, float r, float t)
        {
t=jor(t,0);
var g=c.createRadialGradient(x - r * 0.35f,y - r * 0.35f,r * 0.1f,x,y,r);
g.addColorStop(0,"#ffffff");
g.addColorStop(0.35f,"#e8f4ff");
g.addColorStop(0.75f,"#a8c8e0");
g.addColorStop(1,"#5a7a9a");
c.fillCol=g;
c.beginPath();
c.arc(x,y,r,0,TAU);
c.fill();
c.fillCol="rgba(255,220,250," + (0.25f + 0.15f * Mathf.Sin(t * 2)) + ")";
c.beginPath();
c.ellipse(x + r * 0.2f,y + r * 0.25f,r * 0.5f,r * 0.25f,-0.5f,0,TAU);
c.fill();
c.fillCol="rgba(255,255,255,.9)";
c.beginPath();
c.arc(x - r * 0.38f,y - r * 0.38f,r * 0.16f,0,TAU);
c.fill();
        }
        // [zg_v40b_core.js]
        public static void drawSeed(Cv c, float x, float y, float r, float t)
        {
t=jor(t,0);
c.save();
c.translate(x,y);
c.rotate(-0.4f);
var g=c.createRadialGradient(-r * 0.2f,-r * 0.3f,r * 0.1f,0,0,r);
g.addColorStop(0,"#fff6c0");
g.addColorStop(0.5f,"#e8b84a");
g.addColorStop(1,"#7a4a12");
c.fillCol=g;
c.beginPath();
c.ellipse(0,0,r * 0.62f,r,0,0,TAU);
c.fill();
c.restore();
c.fillCol="#fffbe0";
star(c,x + r * 0.55f,y - r * 0.7f,r * (0.32f + 0.08f * Mathf.Sin(t * 3)));
c.fillCol="rgba(255,255,255,.7)";
c.beginPath();
c.arc(x - r * 0.2f,y - r * 0.35f,r * 0.12f,0,TAU);
c.fill();
        }
        // [zg_v40b_core.js] patch 5
        public static void drawRewardIcon__5(El cv, Ent r, float t)
        {
if((((((((jt(r) && ((jt(r.pr) || jt(r.sd)) || jt(r.p))) && !jt(r.sk)) && !jt(r.fr)) && !jt(r.bd)) && !jt(r.bn)) && !jt(r.kc)) && !jt(r.ch))){var c=cv.getContext("2d");var w=cv.width;var h=cv.height;c.clearRect(0,0,w,h);if(jt(r.pr)){drawPearl(c,w / 2f,h * 0.42f,w * 0.24f,t);}else {drawSeed(c,w / 2f,h * 0.42f,w * 0.26f,t);}var n=jor(r.pr,(((int)(r.sd))) + (((int)(r.p))));c.fillCol=(jt(r.pr) ? "#d8f0ff" : "#ffe08a");c.font="bold " + jround(w * 0.2f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText(n,w / 2f,h * 0.86f);if(jt(r.c)){c.fillCol="rgba(0,0,0,.65)";c.fillRect(0,0,w * 0.5f,w * 0.2f);c.fillCol="#ffd24a";c.font="bold " + jround(w * 0.16f) + "px sans-serif";c.textAlign="left";c.fillText("$" + r.c,w * 0.03f,w * 0.1f);}return;}
{drawRewardIcon__4(cv,r,t);return;}
        }
        // [zg_v40b_core.js] patch 1
        public static Ent mergeRw__1(float list)
        {
float pr=0;float sd=0;
var rest=new List<object>();
foreach(var r in list){if(((jt(r) && jt(r.pr)) && jlen(Obj_keys(r)) == 1)){pr+=r.pr;}else {if(((jt(r) && (jt(r.sd) || jt(r.p))) && jt(Obj_keys(r).All((k)=>(k == "sd" || k == "p"))))){sd+=(((int)(r.sd))) + (((int)(r.p)));}else {rest.Add(r);}}}
var o=mergeRw__0(rest);
if(jt(sd)){o.Unshift(new JO{{"sd",sd}});}
if(jt(pr)){o.Unshift(new JO{{"pr",pr}});}
return o;
        }
        // [zg_v40b_core.js] patch 4
        public static bool hasReward__4(O_STREAK_RW_e r)
        {
if(((jt(r) && (jt(r.pr) || jt(r.sd))) && jt(Obj_keys(r).All((k)=>((k == "pr" || k == "sd") || k == "c"))))){return false;}
return hasReward__3(r);
        }
        // [zg_v40b_core.js]
        public static O_V40_CREDIT V40_CREDIT=new O_V40_CREDIT{puppet="Вдохновлено FNAF (Марионетка) · фан-трибьют, рисунок оригинальный",illidan="Вдохновлено Warcraft · фан-трибьют, рисунок оригинальный, без логотипов",ultron="Вдохновлено Marvel · фан-трибьют, рисунок оригинальный, без логотипов",garden="Коллаборация «Звёздная грядка» — уютная ферма в духе игр про огород · оригинальный рисунок"};
        // [zg_v40b_core.js]
        public static List<O_V40_FRAMES_e> V40_FRAMES=new List<O_V40_FRAMES_e>{new O_V40_FRAMES_e{id="f4_wave",name="Волна",src="pass",desc="Бегущая волна и пена (анимированная). Сезон 4 «Глубина»."},new O_V40_FRAMES_e{id="f4_bubbles",name="Пузыри",src="pass",desc="Пузыри поднимаются со дна (анимированная). Сезон 4."},new O_V40_FRAMES_e{id="f4_tiles",name="Кафель бассейна",src="pass",desc="Голубой кафель и дорожка. Сезон 4."},new O_V40_FRAMES_e{id="f4_abyss",name="Глубина",src="pass",desc="Свет сверху гаснет в темноте (анимированная). Финал сезона 4."},new O_V40_FRAMES_e{id="f4_pearl",name="Жемчужная",src="pearl",price=60,desc="Нить жемчуга. Лавка жемчуга."},new O_V40_FRAMES_e{id="f4_kelp",name="Водоросли",src="pearl",price=45,desc="Водоросли колышутся по краям (анимированная). Лавка жемчуга."},new O_V40_FRAMES_e{id="f_winslow",name="Винслоу",src="promo",desc="Чертёж парка и подпись «А. Винслоу». Промокод."},new O_V40_FRAMES_e{id="f_bestpark",name="Лучший парк",src="terr",desc="Рейтинг парка 10 на «Территории» (анимированная)."},new O_V40_FRAMES_e{id="f_garden",name="Звёздная грядка",src="terr",desc="Коллаборация «Звёздная грядка»: первая собранная звёздная тыква."},new O_V40_FRAMES_e{id="f_owner",name="Владелец парка",src="rank",desc="Ранг «Владелец парка» (анимированная)."},new O_V40_FRAMES_e{id="f_rk_season",name="Сезонный ранг",src="rank",desc="Лучший ранг сезона: цвет рамки — цвет ранга."}};
        // [zg_v40b_core.js]
        public static Dictionary<string,O_BN40_e> BN40=new Dictionary<string,O_BN40_e>{{"bn4_pool",new O_BN40_e{name="Ночной бассейн",col="#0a2a3a",how="Пропуск «Глубина» · ур. 5"}},{"bn4_slides",new O_BN40_e{name="Горки",col="#102a40",how="Пропуск «Глубина» · «Золотая» линия"}},{"bn4_drowned",new O_BN40_e{name="Утопленник",col="#06141c",how="Пропуск «Глубина» · «Золотая» линия, ур. 50"}},{"bn4_coral",new O_BN40_e{name="Коралловый риф",col="#2a1020",how="Лавка жемчуга",pearl=40}},{"bn4_lantern",new O_BN40_e{name="Фонарь на воде",col="#1a1a0a",how="Лавка жемчуга",pearl=35}},{"bn4_garden",new O_BN40_e{name="Звёздная грядка",col="#14220e",how="«Территория»: продай 20 урожаев"}}};
        // [zg_v40b_core.js] patch 1
        public static Ent wwExtraBanners__1()
        {
var o=wwExtraBanners__0();
foreach(var id in keys(BN40)){if(!jt(o.Any((x)=>x.id == id))){o.Add(new JO{{"id",id},{"how",BN40[id].how}});}}
return o;
        }
        // [zg_v40b_core.js] patch 6
        public static string rewardLabel__6(O_PEARL_SHOP_e r)
        {
if((((jt(r) && jt(r.bn)) && jt(BN40[r.bn])) && jlen(Obj_keys(r)) == 1)){return "Баннер профиля «" + BN40[r.bn].name + "»";}
return rewardLabel__5(r);
        }
        // [zg_v40b_core.js] patch 6
        public static void drawRewardIcon__6(El cv, O_PEARL_SHOP_e r, float t)
        {
if((((jt(r) && jt(r.bn)) && jt(BN40[r.bn])) && jlen(Obj_keys(r)) == 1)){var c=cv.getContext("2d");var w=cv.width;var h=cv.height;c.clearRect(0,0,w,h);var b=document.createElement("canvas");b.width=w;b.height=jround(w * 0.45f);drawBanner(b,r.bn,t);c.drawImage(b,0,(h - b.height) / 2f);return;}
{drawRewardIcon__5(cv,r,t);return;}
        }
        // [zg_v40b_core.js]
        public static bool V40_STORY_OFF=true;
        // [zg_v40b_core.js] (redefined)
        public static void updPumps()
        {

        }
        // [zg_v40b_core.js] (redefined)
        public static void jmLayout()
        {
JM.ok=false;
        }
        // [zg_v40b_core.js] (redefined)
        public static bool jesterGift()
        {
return false;
        }
        // [zg_v40b_core.js] patch 1
        public static float sgFinish__1()
        {
var r=sgFinish__0();
try{if((((jt(S.sg) && S.sg.rw == 1) && jt(SKINS.x_echo_puppet)) && !jt(S.own.skins.Contains("x_echo_puppet")))){S.own.skins.Add("x_echo_puppet");save();setTimeout(()=>rewardPopup("ПОДАРОК: «МАРИОНЕТКА»","Ты прошёл «Сюжет» до конца — Эхо дарит скин «Марионетка» (вдохновлено FNAF).",new[]{new JO{{"sk","x_echo_puppet"}}}),2900);}}catch(System.Exception e){}
return r;
        }
        // [zg_v40b_core.js]
        public static bool v40StoryDone(float raw)
        {
try{var d=((jt(raw) && jt(isObj(raw.sg))) ? raw.sg : S.sg);if(!jt(isObj(d))){return false;}if(d.rw == 1){return true;}var seen=(jt((d.seen is System.Collections.IList)) ? d.seen : new List<object>());return jand(jlen(SG_CH) > 0,SG_CH.All((c)=>seen.Contains(c.id)));}catch(System.Exception e){return false;}
        }
        // [zg_v40b_core.js]
        public static float v40Dpr()
        {
var d=Mathf.Min(jor(devicePixelRatio,1),2);
var px=Mathf.Max(1,innerWidth * innerHeight);
return (px * d * d > 2.6e6f ? Mathf.Max(1,Mathf.Sqrt((float)2.6e6f / px)) : d);
        }
        // [zg_v40b_core.js]
        public static float v40MapCap()
        {
return (W * H * DPR * DPR > 1.9e6f ? 1.25f : 1.6f);
        }
        // [zg_v40b_core.js] (redefined)
        public static void resize__0()
        {
W=Mathf.Max(1,innerWidth);
H=Mathf.Max(1,innerHeight);
DPR=v40Dpr();
cv.width=jround(W * DPR);
cv.height=jround(H * DPR);
VS=clamp(H / 380f,0.72f,2.2f);
if((float)W / VS < 520){VS=W / 520f;}
dk.width=Mathf.Max(2,Mathf.Ceil(W * DKS));
dk.height=Mathf.Max(2,Mathf.Ceil(H * DKS));
var want=clamp(VS * DPR,1,v40MapCap());
if((!jt(mapCv) || (Mathf.Abs(want - mapScale) > 0.2f && !jt(G)))){mapScale=want;mapCv=buildMapCanvas(mapScale);}
checkRotate();
        }
        // [zg_v40b_core.js] (redefined)
        public static void invalidateMapCanvas()
        {
mapCv=null;
if(W > 0){mapScale=clamp(VS * DPR,1,v40MapCap());mapCv=buildMapCanvas(mapScale);}
        }
        // [zg_v40b_core.js]
        public static List<object> V40_POPS=new List<object>{};
        // [zg_v40b_core.js]
        public static void v40Migrate()
        {
var V=V40();var M=V.mig;
object raw=null;
try{raw=rawSave();}catch(System.Exception e){}
var fresh=!jt(raw);
if(!jt(M.puppet)){var ok=jand(!jt(fresh),v40StoryDone(raw));M.puppet=new O_puppet{g=(jt(ok) ? 1 : 0),at=JDate.now()};if(jt(ok)){if(!jt(S.own.skins.Contains("x_echo_puppet"))){S.own.skins.Add("x_echo_puppet");}V40_POPS.Add(new[]{"ПОДАРОК: «МАРИОНЕТКА»","Ты прошёл «Сюжет» до конца — Эхо дарит скин «Марионетка» (вдохновлено FNAF).",new[]{new JO{{"sk","x_echo_puppet"}}}});}}
if(!jt(M.seeds)){var p=Mathf.Max(0,Mathf.Floor(jor(S.pumpkins,0)));M.seeds=new O_seeds{n=p,at=JDate.now()};if(p > 0){addSeeds(p);S.pumpkins=0;V40_POPS.Add(new[]{"ТЫКВЫ → ЗВЁЗДНЫЕ СЕМЕНА","Хэллоуин закончился: " + p + " тыкв обменяны 1:1 на звёздные семена для грядки на «Территории».",new[]{new JO{{"sd",p}}}});}}
if(!jt(M.ms)){var ro=(((jt(raw) && jt(raw.own)) && jt((raw.own.skins is System.Collections.IList))) ? raw.own.skins : new List<object>());var rsk=((jt(raw) && jt(isObj(raw.skin))) ? raw.skin : new JO{});float n=0;foreach(var (side,c) in ALLCH()){var m=S.mast[c.id];var had=ro.Any((x)=>(typeof_(x) == "string" && x.IndexOf("m_" + c.id + "_") == 0));if(((jt(m) && m.lvl >= 10) || jt(had))){if(!jt(S.own.skins.Contains("ms_" + c.id))){S.own.skins.Add("ms_" + c.id);n++;}var eq=rsk[c.id];if((typeof_(eq) == "string" && eq.IndexOf("m_" + c.id + "_") == 0)){S.skin[c.id]="ms_" + c.id;}}}M.ms=new O_ms{n=n,at=JDate.now()};if((n > 0 && !jt(fresh))){V40_POPS.Add(new[]{"МЕЙНСТОУНЫ ОБНОВЛЕНЫ","Теперь у каждого персонажа один тематический скин, который улучшается на каждом Мейнстоуне (их стало 6). Твои скины мастерства заменены: " + n + ".",new List<object>()});}}
if(!jt(M.rank)){float conv(float v){v=Mathf.Max(0,Mathf.Floor(jor(v,0)));return (v >= 1500 ? Mathf.Min(1590,1000 + (v - 1500)) : Mathf.Min(999,jround(v * 1000 / 1500f)));}var before=S.rank.rp;var b2=S.rank.best;S.rank.rp=conv(S.rank.rp);S.rank.best=Mathf.Max(conv(S.rank.best),S.rank.rp);M.rank=new O_rank{from=before,to=S.rank.rp,best=new[]{b2,S.rank.best},at=JDate.now(),season=seasonIdx()};}
V.ver=40;
save();
        }
        public static void __init_zg_v40b_core_js()
        {
            try{/*CALL*/()=>{object raw=null;try{raw=rawSave();}catch(System.Exception e){}S.v40=((jt(raw) && jt(isObj(raw.v40))) ? raw.v40 : new JO{});if(!jt(isObj(S.v40))){S.v40=new O_v40{};}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.puppet=new O_puppet{name="Марионетка",pal=()=>new JO{{"col","#f0ece4"},{"col2","#141218"},{"eye","#ffffff"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.wjason=new O_wjason{name="Водный Джейсон",pal=()=>new JO{{"col","#2a4a44"},{"col2","#3a6a5a"},{"eye","#7fffe0"},{"skin","#8aa898"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.illidan=new O_illidan{name="Иллидан",pal=()=>new JO{{"col","#1a1428"},{"col2","#4aff6a"},{"eye","#7aff5a"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.ultron=new O_ultron{name="Ультрон",pal=()=>new JO{{"col","#9aa4b4"},{"col2","#ff2a2a"},{"eye","#ff3030"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("x_echo_puppet","k","echo","puppet","gift",new JO{{"name","Марионетка"},{"desc",V40_CREDIT.puppet},{"gift","Подарок за прохождение «Сюжета»"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("x_jason_water","h","jason","wjason","shop40",new JO{{"price",10000},{"name","Водный Джейсон"},{"desc","Лучший скин игры: водоросли, рыбы, маска из ила, капающая вода, мокрые следы, брызги и бульканье, своя анимация ожидания. Только в магазине."},{"nobundle",true},{"best",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("x_ryuk_illidan","k","ryuk","illidan","pass",new JO{{"name","Иллидан Рюк"},{"desc",V40_CREDIT.illidan},{"s4",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("x_e001_ultron","k","e001","ultron","pass",new JO{{"name","Ультрон"},{"desc",V40_CREDIT.ultron},{"s4",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(V40_FRAMES,(f)=>{FRAMES.Add(f);FRMAP[f.id]=f;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_echoflash",new JO{{"name","Флешка Эхо"},{"desc","Промокод: флешка с записью, которую Эхо оставил в парке."},{"icon","flash"},{"col","#9fe8ff"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s4",new JO{{"name","Ныряльщик"},{"desc","Сезон «Глубина», уровень 10."},{"icon","wave"},{"col","#3affd8"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s4gold",new JO{{"name","Золотая глубина"},{"desc","«Золотая» линия сезона «Глубина»."},{"icon","crown"},{"col","#ffd24a"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_s4fin",new JO{{"name","Со дна"},{"desc","Сезон «Глубина» пройден до 50 уровня."},{"icon","pearl"},{"col","#e8f4ff"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_pearl",new JO{{"name","Ловец жемчуга"},{"desc","Лавка жемчуга."},{"icon","pearl"},{"col","#b8e0ff"},{"pearl",30}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_shell",new JO{{"name","Ракушка"},{"desc","Лавка жемчуга."},{"icon","shell"},{"col","#ffc8b0"},{"pearl",20}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_bestpark",new JO{{"name","Лучший парк"},{"desc","Рейтинг парка 10 на «Территории»."},{"icon","park"},{"col","#ffd24a"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addBadge("b_rank6",new JO{{"name","Ранг: Владелец парка"},{"desc","Достигнут ранг «Владелец парка»."},{"kind","rank"},{"ri",6},{"col","#d8b0ff"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{for(int i=1;i <= 6;i++){addBadge("b_rks_" + i,new JO{{"name","Лучший ранг сезона"},{"desc","Лучший ранг за сезон."},{"kind","rank"},{"ri",i},{"col","#ffffff"},{"season",true}});}}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.diver="Ныряльщик";}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.deep="Со дна";}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.owner="Владелец парка";}catch(Exception _ex){Debug.LogException(_ex);}
            try{TITLES.builder="Строитель парка";}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent=".pumps,#mHallo{display:none!important}" + ((jt(V40_STORY_OFF) ? "#mSg,#lobSg,#sgDot{display:none!important}" : ""));document.head.appendChild(st);}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{if((typeof_(RECMAP) != "undefined" && jt(RECMAP.r_pumpkin))){RECMAP.r_pumpkin.price=300;/*DELETE*/RECMAP.r_pumpkin.pump;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(HMAP.jason)){/*DELETE*/HMAP.jason.@event;HMAP.jason.price=800;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(KMAP.michael)){KMAP.michael.gift=false;KMAP.michael.price=600;KMAP.michael.spd=0.95f;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(V40_STORY_OFF)){sgOpen=()=>{toast("Режим «Сюжет» завершён — спасибо всем, кто дошёл до конца!",1800);};}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
