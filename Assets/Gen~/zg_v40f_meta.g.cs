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
        // [zg_v40f_meta.js] (redefined)
        public static bool eventActive__0()
        {
return false;
        }
        // [zg_v40f_meta.js]
        public static double S4_START=JDate.UTC(2026,9,19,6,0,0,0);
        // [zg_v40f_meta.js] patch 3
        public static float seasonIdx__3(float now)
        {
var n=jor(now,(typeof_(wwNow) == "function" ? wwNow() : JDate.now()));
var i=seasonIdx__2(n);
if(i < 2){return i;}
if(n < S4_START){return 2;}
return 3 + Mathf.Floor(((float)(n - S4_START)) / (PASS_DAYS * DAYMS));
        }
        // [zg_v40f_meta.js] patch 2
        public static double seasonEnd__2(float i)
        {
if(i < 2){return seasonEnd__1(i);}
if(i == 2){return S4_START;}
return S4_START + (i - 2) * PASS_DAYS * DAYMS;
        }
        // [zg_v40f_meta.js]
        public static bool isS4()
        {
return !(!((jt(S.pass) && S.pass.season >= 3)));
        }
        // [zg_v40f_meta.js]
        public static Dictionary<string,object> S4_FREE=new Dictionary<string,object>{};
        // [zg_v40f_meta.js]
        public static Dictionary<string,object> S4_GOLD=new Dictionary<string,object>{};
        // [zg_v40f_meta.js] patch 1
        public static Ent rwParts__1(O_STREAK_RW_e r)
        {
var o=rwParts__0(r);
if(jt(r.pr)){o.Add(new JO{{"pr",r.pr}});}
if(jt(r.sd)){o.Add(new JO{{"sd",r.sd}});}
return o;
        }
        // [zg_v40f_meta.js] (redefined)
        public static O_rankOf_r rankOf(float rp)
        {
rp=Mathf.Max(0,((int)(rp)));
if(rp >= 1600){return new O_rankOf_r{ri=6,tier=-1,name=RANKS[6].name,full=RANKS[6].name,prog=1,rp=rp,into=rp - 1600};}
if(rp >= 1000){var t=Mathf.Min(2,Mathf.Floor((rp - 1000) / 200f));return new O_rankOf_r{ri=5,tier=t,name=RANKS[5].name,full=RANKS[5].name + " " + (new string[]{"III","II","I"})[t],prog=(rp - 1000) % 200 / 200f,rp=rp};}
var d=Mathf.Floor(rp / 100f);var ri=Mathf.Floor(d / 2f);var t=d % 2;
return new O_rankOf_r{ri=ri,tier=t,name=RANKS[ri].name,full=RANKS[ri].name + " " + (new string[]{"II","I"})[t],prog=rp % 100 / 100f,rp=rp};
        }
        // [zg_v40f_meta.js]
        public static List<float> rankRange(float ri)
        {
return (ri < 5 ? new float[]{ri * 200,ri * 200 + 199} : (ri == 5 ? new float[]{1000,1599} : new[]{1600,null}));
        }
        // [zg_v40f_meta.js] patch 1
        public static void rankDiff__1(float rp)
        {
{rankDiff__0(jround((((int)(rp))) * 1.5f));return;}
        }
        // [zg_v40f_meta.js] patch 1
        public static List<O__none_e> rankRewards__1(float ri)
        {
if(ri == 6){return new[]{new JO{{"c",300}},new JO{{"bd","b_rank6"}},new JO{{"fr","f_owner"}},new JO{{"ti","owner"}}};}
return rankRewards__0(ri);
        }
        // [zg_v40f_meta.js] patch 1
        public static void drawRankIcon__1(Cv c, float ri, float tier, float x, float y, float r)
        {
if(ri != 6){{drawRankIcon__0(c,ri,tier,x,y,r);return;}}
var R0=RANKS[6];
c.save();
c.translate(x,y);
var t=now() / 1000f;
void sh(){c.beginPath();c.moveTo(0,-r);c.lineTo(r * 0.85f,-r * 0.6f);c.lineTo(r * 0.75f,r * 0.3f);c.lineTo(0,r);c.lineTo(-r * 0.75f,r * 0.3f);c.lineTo(-r * 0.85f,-r * 0.6f);c.closePath();}
c.fillCol="rgba(0,0,0,.5)";
c.save();
c.translate(2,3);
sh();
c.fill();
c.restore();
var g=c.createLinearGradient(0,-r,0,r);
g.addColorStop(0,"#f0d0ff");
g.addColorStop(0.5f,R0.col);
g.addColorStop(1,"#2a0a3a");
c.fillCol=g;
sh();
c.fill();
c.strokeCol="#ffd24a";
c.lineWidth=r * 0.09f;
c.stroke();
c.fillCol="#120c10";
c.beginPath();
c.arc(0,-r * 0.1f,r * 0.52f,0,TAU);
c.fill();
c.strokeCol="#ffd24a";
c.lineWidth=r * 0.09f;
c.beginPath();
c.arc(-r * 0.18f,-r * 0.02f,r * 0.16f,0,TAU);
c.moveTo(-r * 0.02f,-r * 0.02f);
c.lineTo(r * 0.34f,-r * 0.02f);
c.moveTo(r * 0.24f,-r * 0.02f);
c.lineTo(r * 0.24f,r * 0.12f);
c.stroke();
c.fillCol="#ffd24a";
c.beginPath();
c.moveTo(-r * 0.3f,-r * 0.3f);
c.lineTo(-r * 0.3f,-r * 0.5f);
c.lineTo(-r * 0.15f,-r * 0.38f);
c.lineTo(0,-r * 0.56f);
c.lineTo(r * 0.15f,-r * 0.38f);
c.lineTo(r * 0.3f,-r * 0.5f);
c.lineTo(r * 0.3f,-r * 0.3f);
c.closePath();
c.fill();
c.globalAlpha=0.5f + 0.5f * Mathf.Sin(t * 3);
c.fillCol="#fff";
star(c,r * 0.62f,-r * 0.72f,r * 0.13f);
c.globalAlpha=1;
c.restore();
        }
        // [zg_v40f_meta.js]
        public static void v40TrackBest()
        {
var V=V40();
var i=seasonIdx();
if(!jt(isObj(V.sbest))){V.sbest=new O_sbest{};}
var ri=rankOf(S.rank.rp).ri;
V.sbest[i]=Mathf.Max(((int)(V.sbest[i])),ri);
        }
        // [zg_v40f_meta.js] patch 2
        public static void checkSeason__2()
        {
var prev=(jt(S.pass) ? S.pass.season : -1);
var i=seasonIdx();
var V=V40();
if((((jt(S.pass) && S.pass.season == 2) && i >= 3) && !jt(V.mig.s3end))){var got=new List<object>();var tier=passTier();for(int t=1;t <= tier;t++){if(!jt(S.pass.cf.Contains(t))){S.pass.cf.Add(t);var r=passFree(t);grant(r);got.Add(r);}if((jt(S.pass.gold) && !jt(S.pass.cg.Contains(t)))){S.pass.cg.Add(t);var r=passGold(t);grant(r);got.Add(r);}}V.mig.s3end=new O_s3end{n=jlen(got),at=JDate.now()};var rw=jslice(mergeRw((got.SelectL((r)=>{var x=Obj_assign(new JO{},r);/*DELETE*/x.sg;/*DELETE*/x.jl;return;})).WhereL((r)=>jlen(Obj_keys(r)))),0,14);if(jt(jlen(rw))){V40_POPS.Add(new[]{"СЕЗОН 3 ЗАВЕРШЁН","Награды достигнутых, но не забранных уровней выданы автоматически.",rw});}}
checkSeason__1();
if(((((jt(S.pass) && S.pass.season != prev) && prev >= 0) && S.pass.season >= 3) && !((jt(V.rreset) && jt(V.rreset[S.pass.season]))))){if(!jt(isObj(V.rreset))){V.rreset=new O_rreset{};}var best=(jt(isObj(V.sbest)) ? ((int)(V.sbest[prev])) : rankOf(S.rank.rp).ri);if(best >= 1){var id="b_rks_" + Mathf.Min(6,best);if((jt(BADGES[id]) && !jt(S.own.badges.Contains(id)))){S.own.badges.Add(id);}}var before=S.rank.rp;S.rank.rp=Mathf.Max(0,Mathf.Floor(S.rank.rp / 100f) * 100 - 100);V.rreset[S.pass.season]=new JO{{"from",before},{"to",S.rank.rp},{"at",JDate.now()}};if(before > 0){V40_POPS.Add(new[]{"НОВЫЙ СЕЗОН: «" + seasonName(S.pass.season).ToUpper() + "»","Мягкий сброс рейтинга: " + before + " → " + S.rank.rp + " RP (" + rankOf(S.rank.rp).full + ").",new List<object>()});}save();}
try{v40TrackBest();}catch(System.Exception e){}
        }
        // [zg_v40f_meta.js] patch 1
        public static float updCoins__1()
        {
var r=updCoins__0();
try{updPearls();}catch(System.Exception e){}
return r;
        }
        // [zg_v40f_meta.js]
        public static List<O_STREAK_RW_e> STREAK_RW=new List<O_STREAK_RW_e>{new O_STREAK_RW_e{c=10},new O_STREAK_RW_e{pr=2},new O_STREAK_RW_e{c=15},new O_STREAK_RW_e{sd=3},new O_STREAK_RW_e{pr=3},new O_STREAK_RW_e{c=20},new O_STREAK_RW_e{pr=5,sd=5}};
        // [zg_v40f_meta.js]
        public static O_v40Streak_r v40Streak()
        {
if(jt(window.__noStreak)){return null;}
var V=V40();
if(!jt(isObj(V.streak))){V.streak=new O_streak{day="",n=0,best=0};}
var st=V.streak;
var today=dayKey();
if(st.day == today){return null;}
var y=new JDate((jt(wwNow) ? wwNow() : JDate.now()));
y.setDate(y.getDate() - 1);
var yk=dayKey(y);
st.n=(st.day == yk ? st.n + 1 : 1);
st.day=today;
st.best=Mathf.Max(((int)(st.best)),st.n);
var rw=STREAK_RW[(int)((st.n - 1) % 7)];
grant(rw);
save();
return new O_v40Streak_r{n=st.n,rw=rw};
        }
        // [zg_v40f_meta.js]
        public static List<O_BUNDLES_e> BUNDLES=new List<O_BUNDLES_e>{new O_BUNDLES_e{id="bu_deep",name="Набор «Глубина»",items=new List<O_items_e>{new Item{kch="drowned"},new Item{fr="f4_pearl"},new Item{pr=20}},price=900,desc="Утопленник + рамка «Жемчужная» + 20 жемчуга"},new O_BUNDLES_e{id="bu_park",name="Набор «Хозяин парка»",items=new List<O_items_e>{new Item{sd=30},new Item{bn="bn4_lantern"},new Item{pr=10}},price=400,desc="30 звёздных семян + баннер «Фонарь на воде» + 10 жемчуга"},new O_BUNDLES_e{id="bu_jm",name="Набор «Ночь в лагере»",items=new List<O_items_e>{new Item{ch="jason"},new Item{kch="michael"}},price=1150,desc="Jason Voorhees + Michael Myers (вместе дешевле)"}};
        // [zg_v40f_meta.js]
        public static List<O_PEARL_SHOP_e> PEARL_SHOP=new List<O_PEARL_SHOP_e>{new O_PEARL_SHOP_e{fr="f4_pearl",pr=60},new O_PEARL_SHOP_e{fr="f4_kelp",pr=45},new O_PEARL_SHOP_e{bd="b_pearl",pr=30},new O_PEARL_SHOP_e{bd="b_shell",pr=20},new O_PEARL_SHOP_e{bn="bn4_coral",pr=40},new O_PEARL_SHOP_e{bn="bn4_lantern",pr=35},new O_PEARL_SHOP_e{c=100,pr=12,rep=true}};
        // [zg_v40f_meta.js]
        public static bool v40Own(Ent r)
        {
if(jt(r.kch)){return S.unl.k.Contains(r.kch);}
if(jt(r.ch)){return S.unl.h.Contains(r.ch);}
if(((jt(r.pr) || jt(r.sd)) || jt(r.c))){return false;}
return hasReward(r);
        }
        // [zg_v40f_meta.js]
        public static void v40Grant(O_items_e r)
        {
if(jt(r.kch)){if(!jt(S.unl.k.Contains(r.kch))){S.unl.k.Add(r.kch);}return;}
grant(r);
        }
        // [zg_v40f_meta.js]
        public static void v40BuyBundle(O_BUNDLES_e B)
        {
var left=B.items.WhereL((r)=>!jt(v40Own(r)));
if(!jt(jlen(left))){toast("Всё из набора уже есть",1200);return;}
if(S.coins < B.price){toast("Не хватает монет");return;}
confirmBox("Купить «" + B.name + "» за " + B.price + " монет?",()=>{if(S.coins < B.price){return;}S.coins-=B.price;jeach(B.items,v40Grant);V40().bundles=(jor(V40().bundles,new List<object>())).ConcatL(new[]{B.id});save();updCoins();AU.chime();rewardPopup("НАБОР","«" + B.name + "»",B.items.SelectL((r)=>(jt(r.kch) ? new JO{{"kc",r.kch}} : r)));renderShop();});
        }
        // [zg_v40f_meta.js]
        public static void v40BuyPearl(O_PEARL_SHOP_e o)
        {
var r=Obj_assign(new JO{},o);
/*DELETE*/r.pr;
/*DELETE*/r.rep;
if((!jt(o.rep) && jt(v40Own(r)))){toast("Уже есть",900);return;}
if(pearls() < o.pr){toast("Не хватает жемчуга",1200);return;}
confirmBox("Купить «" + rewardLabel(r) + "» за " + o.pr + " жемчуга?",()=>{if(pearls() < o.pr){return;}addPearls(-o.pr);grant(r);save();updCoins();AU.chime();toast("Куплено: " + rewardLabel(r),1400);renderShop();});
        }
        // [zg_v40f_meta.js] patch 6
        public static void renderShop__6()
        {
if(shopTab != "deep"){var d=S_("stDeep");if(jt(d)){d.classList.remove("on");}{renderShop__5();return;}}
jeach(new string[]{"Daily","Skins","Frames","Chars"},(k)=>{var e=S_("st" + k);if(jt(e)){e.classList.remove("on");}});
((S_("stDeep")).classList).add("on");
var g=S_("shopGrid");
g.innerHTML="";
void head(float t){var h=el("div","","<div style=\"font-size:13px;color:#9fe8ff;font-weight:bold;margin-top:4px\">" + t + "</div>");h.style.gridColumn="1/-1";g.appendChild(h);}
head("Лучший скин игры");
var wj=SKINS.x_jason_water;
if(jt(wj)){var it=shopItem(new JO{{"sk",wj.id}},wj.price);var d=el("div","","<div style=\"font-size:10px;color:#9fc8d8;margin-top:2px\">" + esc(wj.desc) + "</div>");it.appendChild(d);g.appendChild(it);var cv=it.querySelector("canvas");if(jt(cv)){v40AnimPortrait(cv,"s","jason",new JO{{"skin",wj.id},{"noTag",1}});}}
head("Наборы");
foreach(var B in BUNDLES){var own=B.items.All(v40Own);var d=el("div","it" + ((jt(own) ? " on" : "")));var cv=mkCv(96);var main=B.items[0];if(jt(main.kch)){portrait(cv,"k",main.kch,new JO{{"noTag",1}});}else {if(jt(main.ch)){portrait(cv,"s",main.ch,new JO{{"noTag",1}});}else {drawRewardIcon(cv,main,0);}}d.appendChild(cv);d.appendChild(el("div","nm",esc(B.name)));d.appendChild(el("div",""," <span style=\"font-size:10px;color:#cba\">" + esc(B.desc) + "</span>"));if(jt(own)){d.appendChild(el("div","","<b style=\"color:#7fff9a\">Уже есть</b>"));}else {d.appendChild(el("div","pr","<span class=\"coin-ico\"></span>" + B.price));var b=el("button","btn gold" + ((S.coins < B.price ? " dis" : "")),"Купить");b.onclick=(e)=>{e.stopPropagation();v40BuyBundle(B);};d.appendChild(b);}g.appendChild(d);}
head("Лавка жемчуга · у тебя " + pearls() + " жемчуга");
foreach(var o in PEARL_SHOP){var r=Obj_assign(new JO{},o);/*DELETE*/r.pr;/*DELETE*/r.rep;var own=jand(!jt(o.rep),v40Own(r));var d=el("div","it" + ((jt(own) ? " on" : "")));d.appendChild(rewardCanvas(r,96));d.appendChild(el("div","nm",esc(rewardLabel(r))));if(jt(own)){d.appendChild(el("div","","<b style=\"color:#7fff9a\">Уже есть</b>"));}else {d.appendChild(el("div","pr","<span class=\"prl-ico\"></span> " + o.pr));var b=el("button","btn" + ((pearls() < o.pr ? " dis" : "")),"Купить");b.onclick=(e)=>{e.stopPropagation();v40BuyPearl(o);};d.appendChild(b);}g.appendChild(d);}
var f=el("div","","<div style=\"font-size:11px;color:#9ab\">Жемчуг: пропуск «Глубина», серия входов, промокоды, победы в рейтинге (+1). Всё — только внутри игры, без реальных денег.</div>");
f.style.gridColumn="1/-1";
g.appendChild(f);
        }
        // [zg_v40f_meta.js] patch 1
        public static float dailyOffers__1()
        {
return dailyOffers__0().WhereL((o)=>!(((jt(o.sk) && jt(SKINS[o.sk])) && jt(SKINS[o.sk].nobundle))));
        }
        // [zg_v40f_meta.js]
        public static List<string> V40_TIPS=new List<string>{"Утопленник ныряет только из воды: в Аквапарке это бассейны, на других картах — лужи.","Побывал в воде? 15 секунд Утопленник видит твои мокрые следы.","Джейсон в «Озере» невидим, а аниматроник рядом с водой рискует отправиться на сцену.","Мачете Джейсона надо подобрать после броска.","Майкл в облике «???» проходит сквозь стены — прислушайся к дыханию.","Схватил Майкл? Жми кнопку как можно быстрее — и вырвись!","Артур Винслоу видит ближайший незаконченный генератор сквозь стены.","«Ключ владельца» запирает дверь от аниматроников на 8 секунд.","«Железная рука» Артура освобождает пойманного выжившего.","Трубы в Аквапарке — короткие пути и для выживших, и для аниматроников.","Звёздные семена сажай на грядках «Территории».","Рейтинг парка 10 на «Территории» откроет Артура Винслоу.","Заходи каждый день: серия входов дарит жемчуг.","Каждые 10 уровней мастерства Мейнстоун-скин персонажа становится эффектнее.","В новом сезоне рейтинг мягко опускается на одну ступень.","В воде выжившие медленнее, а Утопленник — быстрее."};
        // [zg_v40f_meta.js]
        public static float v40Tip()
        {
return V40_TIPS[(int)(Mathf.Floor(random() * jlen(V40_TIPS)))];
        }
        // [zg_v40f_meta.js] patch 5
        public static float setMode__5(float m)
        {
var r=setMode__4(m);
try{if((m == "reveal" || m == "game")){var rv=S_("reveal");if((jt(rv) && m == "reveal")){var t=rv.querySelector(".v40tip");if(!jt(t)){t=document.createElement("div");t.className="v40tip";rv.appendChild(t);}t.textContent="Совет: " + v40Tip();}}}catch(System.Exception e){}
return r;
        }
        // [zg_v40f_meta.js]
        public static List<string> LB_A=new List<string>{"Ночной","Тихий","Ржавый","Стальной","Ловкий","Сонный","Мокрый","Хитрый","Звёздный","Тёмный","Быстрый","Заводной"};
        // [zg_v40f_meta.js]
        public static List<string> LB_B=new List<string>{"Сторож","Механик","Лис","Кот","Ныряльщик","Монтёр","Охотник","Призрак","Винтик","Фонарь","Ключ","Ворон"};
        // [zg_v40f_meta.js]
        public static float lbTable()
        {
var si=seasonIdx();
var R=mulberry(4040 + si * 97);
var L=new List<object>();
for(int i=0;i < 120;i++){var rp=jround(2100 * Mathf.Pow(R(),1.8f) + 250);var nm=LB_A[(int)(Mathf.Floor(R() * jlen(LB_A)))] + " " + LB_B[(int)(Mathf.Floor(R() * jlen(LB_B)))] + " " + (10 + Mathf.Floor(R() * 89));L.Add(new JO{{"nm",nm},{"rp",rp},{"bot",true}});}
L.SortJ((a,b)=>b.rp - a.rp);
var me=new O_me{nm=jor(jand(S.prof,S.prof.name),"Ты"),rp=S.rank.rp,me=true};
var pos=L.findIndex((x)=>x.rp < me.rp);
L.Splice((pos < 0 ? jlen(L) : pos),0,me);
return L;
        }
        // [zg_v40f_meta.js]
        public static string lbHTML()
        {
var L=lbTable();
var i=L.findIndex((x)=>x.me);
var h="<div style=\"font-size:12px;color:#9fc8d8;margin-bottom:6px\">Сезон «" + esc(seasonName(seasonIdx())) + "» · " + ((i < 100 ? "ты на <b style=\"color:#7fffe0\">" + (i + 1) + "</b> месте" : "до Топ-100 не хватает <b>" + (L[99].rp - S.rank.rp + 1) + " RP</b>")) + "</div><div class=\"lb\">";
jeach(jslice(L,0,100),(x,k)=>{var r=rankOf(x.rp);h+="<div class=\"" + ((jt(x.me) ? "me" : "")) + "\">" + (k + 1) + "</div><div class=\"" + ((jt(x.me) ? "me" : "")) + "\">" + esc(x.nm) + "</div><div style=\"color:" + RANKS[(int)r.ri].col + "\">" + esc(r.name) + "</div><div>" + x.rp + "</div>";});
return h + "</div>";
        }
        // [zg_v40f_meta.js] patch 2
        public static void renderProfile__2()
        {
var top=profTab == "top";
if(jt(top)){profTab="stats";}
renderProfile__1();
if(jt(top)){profTab="top";}
var t=S_("ptTop");
if(jt(t)){t.classList.toggle("on",top);}
try{if(jt(top)){jeach(document.querySelectorAll("#profile .tabs .tab"),(e)=>{if(e.id != "ptTop"){e.classList.remove("on");}});var g=S_("profGrid");g.innerHTML="";var d=el("div","",lbHTML());d.style.gridColumn="1/-1";g.appendChild(d);}var inf=S_("profInfo");if((jt(inf) && !jt(inf.querySelector(".v40pi")))){var r=rankOf(S.rank.rp);var b=rankOf(S.rank.best);var V=V40();var d=el("div","v40pi","<div style=\"font-size:12px;margin-top:4px;color:#cfe8f0\">Ранг: <b style=\"color:" + RANKS[(int)r.ri].col + "\">" + esc(r.full) + "</b> · " + S.rank.rp + " RP · лучший: " + esc(b.full) + "<br>Жемчуг: <b>" + pearls() + "</b> · звёздные семена: <b>" + v40T().seeds + "</b> · серия входов: <b>" + (((int)(jand(V.streak,V.streak.n)))) + "</b> дн.</div>");inf.appendChild(d);}}catch(System.Exception e){console.error(e);}
        }
        // [zg_v40f_meta.js] patch 3
        public static void crossTint__3(Cv c, float inView)
        {
crossTint__2(c,inView);
try{var V=jand(G,G.you);if(((((((!jt(V) || !jt(V.ch)) || V.ch.fx != "ms") || (((int)(V.ch.msStage))) < 3) || V.state == "dead") || V.state == "escaped") || jt(V.v40soul))){return;}var T=msTheme((jt(V.ch.@base) ? (V.ch.@base).id : V.ch.id));var g=c.createRadialGradient(V.x,V.y,4,V.x,V.y,60 + V.ch.msStage * 6);g.addColorStop(0,hexA(T.b,0.10f + 0.02f * V.ch.msStage));g.addColorStop(1,hexA(T.b,0));c.fillCol=g;c.beginPath();c.arc(V.x,V.y,60 + V.ch.msStage * 6,0,TAU);c.fill();}catch(System.Exception e){}
        }
        // [zg_v40f_meta.js]
        public static void v40KillBurst(Jump k, O_cam s)
        {
if(((!jt(k) || !jt(k.ch)) || k.ch.fx != "ms")){return;}
var E=g40();
if(!jt(E.burst)){E.burst=new List<object>();}
E.burst.Add(new O_burst_e{x=s.x,y=s.y,t=0,life=1.4f,st=((int)(k.ch.msStage)),T=msTheme((jt(k.ch.@base) ? (k.ch.@base).id : k.ch.id))});
        }
        // [zg_v40f_meta.js] patch 3
        public static void drawV31World__3(Cv c, float t, float inView, float V)
        {
drawV31World__2(c,t,inView,V);
var E=jand(G,G.v40);
if((!jt(E) || !jt(E.burst))){return;}
for(var i=jlen(E.burst) - 1;i >= 0;i--){var b=E.burst[i];b.t+=1 / 60f;if(b.t > b.life){E.burst.Splice(i,1);continue;}var f=(float)b.t / b.life;c.save();c.globalAlpha=1 - f;c.strokeCol=b.T.b;c.lineWidth=3;c.beginPath();c.arc(b.x,b.y,10 + f * 60,0,TAU);c.stroke();var n=4 + b.st * 2;for(int j=0;j < n;j++){var a=(float)j / n * TAU + f;msMotif(c,b.T.motif,b.x + Mathf.Cos(a) * (14 + f * 50),b.y + Mathf.Sin(a) * (14 + f * 50),3 + b.st * 0.6f,t,(jt(j % 2) ? b.T.b : b.T.c),j);}c.restore();}
        }
        // [zg_v40f_meta.js] patch 6
        public static float elimSurv__6(O_lob s, float why)
        {
var k=jand(G,jor(G.killers.Find1((q)=>q.carry == s),(jslice(G.killers).SortJ((a,b)=>dist(a,s) - dist(b,s)))[0]));
var r=elimSurv__5(s,why);
try{if((jt(k) && s.state == "dead")){v40KillBurst(k,s);}}catch(System.Exception e){}
return r;
        }
        // [zg_v40f_meta.js] patch 4
        public static float endRound__4()
        {
var was=((jt(G) && jt(G.ranked)) && !jt(G.v40pr));
var r=endRound__3();
try{if(((jt(was) && jt(G)) && G.rpDelta > 0)){G.v40pr=1;addPearls(1);save();}v40TrackBest();}catch(System.Exception e){}
return r;
        }
        // [zg_v40f_meta.js]
        public static void v40ShowPops()
        {
try{var st=v40Streak();if(jt(st)){V40_POPS.Add(new[]{"СЕРИЯ ВХОДОВ: ДЕНЬ " + st.n,"Заходи каждый день — на 7-й день жемчуг и семена. Пропуск дня начинает серию заново.",new[]{st.rw}});}while(jt(jlen(V40_POPS))){var (t,s,items)=jshift(V40_POPS);if((jt(items) && jt(jlen(items)))){rewardPopup(t,s,items);}else {toast(t + ": " + s,4200);}}}catch(System.Exception e){console.error(e);}
        }
        public static void __init_zg_v40f_meta_js()
        {
            try{SEASON_NAMES[3]="Глубина";}catch(Exception _ex){Debug.LogException(_ex);}
            try{for(int t=1;t <= 50;t++){S4_FREE[t]=new JO{{"c",(t % 10 == 0 ? 30 : (t % 5 == 0 ? 20 : 10))}};S4_GOLD[t]=new JO{{"c",(t % 10 == 0 ? 30 : 15)}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[3],new JO{{"sd",5}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[5],new JO{{"bn","bn4_pool"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[8],new JO{{"pr",5}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[10],new JO{{"bd","b_s4"},{"ti","diver"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[12],new JO{{"sd",8}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[15],new JO{{"fr","f4_tiles"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[18],new JO{{"pr",5}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[20],new JO{{"kc","drowned"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[25],new JO{{"sk","x_e001_ultron"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[28],new JO{{"sd",10}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[30],new JO{{"fr","f4_bubbles"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[35],new JO{{"pr",10}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[40],new JO{{"fr","f4_wave"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[45],new JO{{"sd",15}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_FREE[50],new JO{{"bd","b_s4fin"},{"ti","deep"},{"fr","f4_abyss"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[1],new JO{{"bn","bn4_slides"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[5],new JO{{"pr",10}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[10],new JO{{"sk","x_ryuk_illidan"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[15],new JO{{"sd",15}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[20],new JO{{"pr",15}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[25],new JO{{"bd","b_s4gold"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[30],new JO{{"pr",20}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[35],new JO{{"sd",20}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[40],new JO{{"pr",25}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[45],new JO{{"pr",15}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(S4_GOLD[50],new JO{{"bn","bn4_drowned"},{"pr",30}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{foreach(var (T,S4T) in new[]{new float[]{PASS_FREE_N,S4_FREE},new float[]{PASS_GOLD_N,S4_GOLD}}){for(int t=1;t <= 50;t++){var d=Obj_getOwnPropertyDescriptor(T,t);var prev=((jt(d) && jt(d.get)) ? d.get : ()=>(jt(d) ? d.value : null));Obj_defineProperty(T,t,new JO{{"configurable",true},{"enumerable",true},{"get",()=>{return;}}});}}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{RANKS[0].name="Посетитель";}catch(Exception _ex){Debug.LogException(_ex);}
            try{RANKS.Add(new JO{{"name","Владелец парка"},{"col","#c060ff"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(BADGES.b_rank1)){for(int i=1;i <= 5;i++){if(jt(BADGES[(int)("b_rank" + i)])){(BADGES[(int)("b_rank" + i)]).name="Ранг: " + RANKS[i].name;}}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var st=document.createElement("style");st.textContent=".prl{display:inline-flex;align-items:center;gap:3px;margin-left:8px;color:#d8f0ff;font-weight:bold}.prl-ico{display:inline-block;width:14px;height:14px;border-radius:50%;background:radial-gradient(circle at 35% 35%,#fff 0 18%,#e8f4ff 30%,#a8c8e0 70%,#5a7a9a)}" + "#v40load{position:fixed;inset:0;z-index:200;background:radial-gradient(#0c1e2a,#020608);display:flex;flex-direction:column;align-items:center;justify-content:center;color:#cfe8f0;font:14px sans-serif;transition:opacity .4s}#v40load .ttl{font:bold 26px serif;letter-spacing:3px;color:#e8f4ff;text-shadow:0 0 18px #3ab0e8}#v40load .bar{width:220px;height:6px;border-radius:3px;background:#0a2a3a;margin:16px 0 12px;overflow:hidden}#v40load .bar i{display:block;height:100%;width:0;background:linear-gradient(90deg,#3ab0e8,#7fffe0);transition:width .25s}#v40load .tip{max-width:80%;text-align:center;color:#9fc8d8;font-size:13px;min-height:34px}" + ".v40tip{position:absolute;left:0;right:0;bottom:8%;text-align:center;color:#c8d8e0;font:13px sans-serif;text-shadow:0 1px 4px #000;padding:0 10%}" + ".lb{display:grid;grid-template-columns:34px minmax(0,1fr) auto 52px;gap:2px 6px;font-size:12px;align-items:center}.lb .me{color:#7fffe0;font-weight:bold}.lb div{padding:2px 0;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;border-bottom:1px solid rgba(255,255,255,.05)}";document.head.appendChild(st);jeach(document.querySelectorAll(".coins"),(c)=>{if(jt(c.querySelector(".prl"))){return;}var s=document.createElement("span");s.className="prl";s.innerHTML="<span class=\"prl-ico\"></span><span class=\"prlval\">0</span>";c.appendChild(s);});}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var tabs=document.querySelector("#shop .tabs");if((!jt(tabs) || jt(S_("stDeep")))){return;}var t=document.createElement("div");t.className="tab";t.id="stDeep";t.textContent="Глубина";tabs.appendChild(t);t.addEventListener("click",()=>{shopTab="deep";AU.click();renderShop();});}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister(promoHash("GLUBINA"),new[]{new JO{{"pr",15}},new JO{{"c",30}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister(promoHash("WINSLOW"),new[]{new JO{{"fr","f_winslow"}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister(promoHash("ECHOFLASH"),new[]{new JO{{"bd","b_echoflash"}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister(promoHash("AQUAPARK"),new[]{new JO{{"sd",10}},new JO{{"pr",5}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister(promoHash("ZHEMCHUG"),new[]{new JO{{"pr",25}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var tabs=jand(S_("ptFrames"),(S_("ptFrames")).parentNode);if((!jt(tabs) || jt(S_("ptTop")))){return;}var t=document.createElement("div");t.className="tab";t.id="ptTop";t.textContent="Топ-100";tabs.appendChild(t);t.addEventListener("click",()=>{profTab="top";AU.click();renderProfile();});}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
