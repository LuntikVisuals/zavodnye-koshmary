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
        // [zd_v39.js]
        public static float V39_REFUND_ARIMA=1200;
        // [zd_v39.js]
        public static float V39_COIN_RESET=2000;
        // [zd_v39.js]
        public static float V39_GIFT=100;
        // [zd_v39.js]
        public static float V39_LEVEL_PRICE=1000;
        // [zd_v39.js]
        public static float V39_GOLD_PRICE=5000;
        // [zd_v39.js]
        public static float V39_MIN_CHAR=500;
        // [zd_v39.js]
        public static O_BN39 BN39=new O_BN39{bn_olymp=new O_bn_olymp{name="Олимп",col="#2a2a48",how="Подарок обновления 3.9 «Революция»"}};
        // [zd_v39.js] patch 2
        public static void drawBanner__2(El cv, string id, float t)
        {
var B=BN39[id];
if(!jt(B)){{drawBanner__1(cv,id,t);return;}}
t=jor(t,0);
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
var g=c.createLinearGradient(0,0,0,h);
g.addColorStop(0,"#1c1838");
g.addColorStop(0.6f,"#3a2a50");
g.addColorStop(1,"#120c18");
c.fillCol=g;
c.fillRect(0,0,w,h);
for(int i=0;i < 24;i++){var x=i * 71.3f % w;var y=i * 29.7f % (h * 0.45f);c.fillCol="rgba(255,245,210," + (0.25f + 0.35f * Mathf.Abs(Mathf.Sin(t * 1.5f + i))) + ")";c.fillRect(x,y,1.4f,1.4f);}
c.fillCol="#4a4060";
c.beginPath();
c.moveTo(0,h);
c.lineTo(w * 0.18f,h * 0.62f);
c.lineTo(w * 0.34f,h * 0.7f);
c.lineTo(w * 0.5f,h * 0.38f);
c.lineTo(w * 0.66f,h * 0.66f);
c.lineTo(w * 0.82f,h * 0.56f);
c.lineTo(w,h * 0.78f);
c.lineTo(w,h);
c.fill();
c.fillCol="rgba(230,230,255,.55)";
c.beginPath();
c.moveTo(w * 0.45f,h * 0.46f);
c.lineTo(w * 0.5f,h * 0.38f);
c.lineTo(w * 0.55f,h * 0.46f);
c.lineTo(w * 0.52f,h * 0.44f);
c.lineTo(w * 0.5f,h * 0.47f);
c.lineTo(w * 0.48f,h * 0.44f);
c.fill();
var tx=w * 0.5f;var ty=h * 0.36f;var tw=w * 0.16f;var th=h * 0.16f;
c.fillCol="#e8e2d0";
c.beginPath();
c.moveTo(tx - tw * 0.6f,ty - th * 0.55f);
c.lineTo(tx,ty - th * 1.05f);
c.lineTo(tx + tw * 0.6f,ty - th * 0.55f);
c.fill();
c.fillRect(tx - tw * 0.6f,ty - th * 0.55f,tw * 1.2f,th * 0.12f);
for(int i=0;i < 5;i++){c.fillRect(tx - tw * 0.52f + i * tw * 0.25f,ty - th * 0.43f,tw * 0.08f,th * 0.38f);}
c.fillRect(tx - tw * 0.62f,ty - th * 0.06f,tw * 1.24f,th * 0.1f);
var fl=Mathf.Sin(t * 0.8f) > 0.93f;
if(jt(fl)){c.fillCol="rgba(255,236,160,.18)";c.fillRect(0,0,w,h);}
c.strokeCol=(jt(fl) ? "#fff6c0" : "rgba(255,214,90,.8)");
c.lineWidth=Mathf.Max(1.5f,h * 0.02f);
c.beginPath();
c.moveTo(w * 0.8f,0);
c.lineTo(w * 0.74f,h * 0.18f);
c.lineTo(w * 0.79f,h * 0.18f);
c.lineTo(w * 0.7f,h * 0.38f);
c.stroke();
c.fillCol="rgba(255,236,200,.85)";
c.font="bold " + jround(h * 0.12f) + "px serif";
c.textAlign="left";
c.fillText(B.name,w * 0.04f,h * 0.9f);
        }
        // [zd_v39.js]
        public static Ent wwExtraBanners__0()
        {
var o=new List<object>();
if(typeof_(BN3) == "object"){foreach(var id in keys(BN3)){var t=(id == "bn_s3_park" ? 1 : (id == "bn_s3_fire" ? 20 : 50));o.Add(new JO{{"id",id},{"how","Пропуск «Остатки прошлого» · «Золотая» линия, ур. " + t}});}}
foreach(var id in keys(BN39)){o.Add(new JO{{"id",id},{"how",BN39[id].how}});}
return o;
        }
        // [zd_v39.js]
        public static string wwBannerHow(string id)
        {
var b=wwExtraBanners().Find1((x)=>x.id == id);
return (jt(b) ? b.how : "");
        }
        // [zd_v39.js] patch 4
        public static string rewardLabel__4(O_PEARL_SHOP_e r)
        {
if((((jt(r) && jt(r.bn)) && jt(BN39[r.bn])) && jlen(Obj_keys(r)) == 1)){return "Баннер профиля «" + BN39[r.bn].name + "»";}
return rewardLabel__3(r);
        }
        // [zd_v39.js] patch 4
        public static void drawRewardIcon__4(El cv, O_PEARL_SHOP_e r, float t)
        {
if((((jt(r) && jt(r.bn)) && jt(BN39[r.bn])) && jlen(Obj_keys(r)) == 1)){var c=cv.getContext("2d");var w=cv.width;var h=cv.height;c.clearRect(0,0,w,h);var b=document.createElement("canvas");b.width=w;b.height=jround(w * 0.45f);drawBanner(b,r.bn,t);c.drawImage(b,0,(h - b.height) / 2f);return;}
{drawRewardIcon__3(cv,r,t);return;}
        }
        // [zd_v39.js]
        public static List<string> V39_GONE=new List<string>{"kratos","arthas"};
        // [zd_v39.js]
        public static bool wwPurgeGone()
        {
var ch=false;
float gone(string id)=>V39_GONE.Contains(id);
foreach(var sd in new string[]{"h","k"}){if(jt((S.unl[sd] is System.Collections.IList))){var n=S.unl[sd].WhereL((id)=>!jt(gone(id)));if(jlen(n) != jlen(S.unl[sd])){S.unl[sd]=n;ch=true;}}}
if(jt(gone(S.sel.k))){S.sel.k="chorist";ch=true;}
foreach(var id in V39_GONE){if((jt(S.mast) && jt(S.mast[id]))){/*DELETE*/S.mast[id];ch=true;}if((jt(S.skin) && jt(S.skin[id]))){/*DELETE*/S.skin[id];ch=true;}}
bool bad(float x)=>jand(typeof_(x) == "string",jor(jor(jor(jor(jor((new JRegex(@"^c_(kratos|arthas)_","")).test(x),(new JRegex(@"_(kratos|arthas)(_|S_)","")).test(x)),x == "bn_kratos"),x == "bn_arthas"),x == "m50_kratos"),x == "m50_arthas"));
foreach(var key in Obj_keys(S.own)){if(jt((S.own[key] is System.Collections.IList))){var n=S.own[key].WhereL((x)=>!jt(bad(x)));if(jlen(n) != jlen(S.own[key])){S.own[key]=n;ch=true;}}}
if(jt(bad(S.prof.banner))){S.prof.banner="";ch=true;}
if(jt(bad(S.prof.title))){S.prof.title="novice";ch=true;}
if((jt((S.prof.badges is System.Collections.IList)) && jt(S.prof.badges.Any(bad)))){S.prof.badges=S.prof.badges.WhereL((b)=>!jt(bad(b)));ch=true;}
if((typeof_(S.prof.avatar) == "string" && jt((new JRegex(@"^k:(kratos|arthas)$","")).test(S.prof.avatar)))){S.prof.avatar="";ch=true;}
if((jt(S.v38) && jt(S.v38.camp))){/*DELETE*/S.v38.camp;ch=true;}
if(jt((S.shop.bought is System.Collections.IList))){var n=S.shop.bought.WhereL((x)=>!jt(bad(jrep(jstr(x),new JRegex(@"^[a-z]+:",""),""))));if(jlen(n) != jlen(S.shop.bought)){S.shop.bought=n;ch=true;}}
return ch;
        }
        // [zd_v39.js]
        public static Dictionary<string,object> V39_PASS_CH=new Dictionary<string,object>{};
        // [zd_v39.js]
        public static float wwPassRec(float season)
        {
float c(O_pass p)=>(((jt(isObj(p)) && p.season == season) && jt((p.cf is System.Collections.IList))) ? p : null);
return jor(c(S.pass),c(jand(S.passHist,S.passHist[season])));
        }
        // [zd_v39.js]
        public static float wwClaimedFromPass(string id)
        {
return (jor(V39_PASS_CH[id],new List<object>())).Any((r)=>{var p=wwPassRec(r.season);return jand(!(!jt(p)),((jt(r.gold) ? p.cg : p.cf)).Contains(r.t));});
        }
        // [zd_v39.js]
        public static object V39_TRIBUTE=new JRegex(@"Фан-трибьют|вдохновлено|гость|Хэллоуин|Подарок","i");
        // [zd_v39.js]
        public static bool wwIsRegularShopChar(Cv c)
        {
return ((((((((!(!jt(c)) && typeof_(c.price) == "number") && c.price > 0) && !jt(c.@event)) && !jt(c.gift)) && !jt(c.passTier)) && !jt(c.camp)) && !jt(c.limited)) && !jt(V39_TRIBUTE.test(jor(c.title,""))));
        }
        // [zd_v39.js]
        public static bool wwTakeBack(float sd, string id)
        {
var M=(sd == "h" ? HMAP : KMAP);
var c=M[id];
if(!jt(wwIsRegularShopChar(c))){return false;}
if(jt(wwClaimedFromPass(id))){return false;}
return true;
        }
        // [zd_v39.js]
        public static bool wwRevDone()
        {
var V=jor(S.v39,new JO{});
if(((jt(V.rev) || jt(V.revAt)) || jt(V.revRep))){return true;}
try{if(((jt(S.own) && jt((S.own.banners is System.Collections.IList))) && jt(S.own.banners.Contains("bn_olymp")))){return true;}}catch(System.Exception e){}
try{var raw=rawSave();if(((jt(raw) && jt(isObj(raw.v39))) && (jt(raw.v39.rev) || jt(raw.v39.revAt)))){return true;}if((((jt(raw) && jt(raw.own)) && jt((raw.own.banners is System.Collections.IList))) && jt(raw.own.banners.Contains("bn_olymp")))){return true;}}catch(System.Exception e){}
return false;
        }
        // [zd_v39.js]
        public static float wwRevolution()
        {
var V=S.v39;
if(jt(wwRevDone())){if(!jt(V.rev)){V.rev=1;}return null;}
var rep=new O_rep{before=S.coins,refund=0,taken=new List<@name>{},capped=0};
foreach(var sd in new string[]{"h","k"}){var keep=new List<object>();foreach(var id in S.unl[sd]){if(jt(wwTakeBack(sd,id))){rep.taken.Add((((sd == "h" ? HMAP : KMAP))[id]).name);}else {keep.Add(id);}}S.unl[sd]=keep;}
if(!jt(S.unl.h.Contains(S.sel.h))){S.sel.h=(jt(S.unl.h.Contains("marina")) ? "marina" : S.unl.h[0]);}
if(!jt(S.unl.k.Contains(S.sel.k))){S.sel.k=(jt(S.unl.k.Contains("chorist")) ? "chorist" : S.unl.k[0]);}
var fresh=!jt(rawSave());
if(!jt(fresh)){S.coins=V39_COIN_RESET;}
S.coins+=V39_GIFT;
if(!jt(S.own.banners.Contains("bn_olymp"))){S.own.banners.Add("bn_olymp");}
V.rev=1;
V.r391=1;
V.fix392=1;
V.revAt=JDate.now();
V.revRep=new O_revRep{taken=rep.taken,before=rep.before,after=S.coins,shown=fresh};
return rep;
        }
        // [zd_v39.js]
        public static float V392_REL391=1792248603000;
        // [zd_v39.js]
        public static float wwFix392()
        {
var V=S.v39;
if(((!jt(V) || jt(V.fix392)) || !jt(V.rev))){return null;}
V.fix392=1;
var R=V.revRep;
if(!((((((((((jt(V.rev) && jt(V.r391)) && jt(isObj(R))) && typeof_(R.before) == "number") && R.after == V39_COIN_RESET + V39_GIFT) && jt((R.taken is System.Collections.IList))) && !jt(jlen(R.taken))) && !(In("refund",R))) && typeof_(V.revAt) == "number") && V.revAt < V392_REL391))){return null;}
var add=Mathf.Max(0,Mathf.Floor(R.before) - (V39_COIN_RESET + V39_GIFT));
V.fix392Rep=new O_fix392Rep{before=R.before,add=add,coins=S.coins,at=JDate.now()};
if(add > 0){S.coins+=add;}
R.shown=true;
return add;
        }
        // [zd_v39.js]
        public static object V392_RESTORED=null;
        // [zd_v39.js] patch 4
        public static void setMode__4(float m)
        {
setMode__3(m);
if(m != "menu"){return;}
if(V392_RESTORED > 0){var n=V392_RESTORED;V392_RESTORED=null;setTimeout(()=>{try{rewardPopup("ИСПРАВЛЕНИЕ 3.9.2","Обновление 3.9.1 по ошибке повторно сбросило монеты. Возвращаем потерянное: +" + n + " монет.",new[]{new JO{{"c",n}}});updCoins();}catch(System.Exception e){}},700);return;}
var R=jand(S.v39,S.v39.revRep);
if((!jt(R) || jt(R.shown))){return;}
R.shown=true;
save();
setTimeout(()=>{try{var t="Экономика игры обновлена: монеты у всех игроков сброшены до " + V39_COIN_RESET + ", и ещё +" + V39_GIFT + " в подарок. Дальше можно копить сколько угодно.";if((jt(R.taken) && jt(jlen(R.taken)))){t+=" Купленные персонажи вернулись в магазин (опыт, мастерство и скины сохранены): " + string.Join(", ",R.taken) + ".";}rewardPopup("«РЕВОЛЮЦИЯ»",t,new[]{new JO{{"c",V39_GIFT}},new JO{{"bn","bn_olymp"}}});updCoins();}catch(System.Exception e){console.error(e);}},700);
        }
        // [zd_v39.js]
        public static float wwPassCoinOld(Cv c)
        {
return (c >= 300 ? 30 : (c >= 100 ? 20 : 10));
        }
        // [zd_v39.js]
        public static float wwPassCoinLv(float t)
        {
return ((t % 5 == 0 || t == 50) ? 30 : (new float[]{30,10,15,20,25})[(int)(t % 5)]);
        }
        // [zd_v39.js]
        public static object wwPassCoin=wwPassCoinLv;
        // [zd_v39.js]
        public static bool wwBuyLevel()
        {
if(passTier() >= PASS_TIERS){toast("Максимальный уровень пропуска");return false;}
if(S.coins < V39_LEVEL_PRICE){toast("Нужно " + V39_LEVEL_PRICE + " монет");return false;}
S.coins-=V39_LEVEL_PRICE;
addPassXP(PASS_XP);
try{s3Tier();}catch(System.Exception e){}
save();
AU.chime();
updCoins();
toast("Пропуск: уровень " + passTier() + "!");
return true;
        }
        // [zd_v39.js]
        public static List<O_BOT_TIERS_e> BOT_TIERS=new List<O_BOT_TIERS_e>{new O_BOT_TIERS_e{name="Нуб",kSpd=0.84f,kVis=0.72f,kReact=0.95f,kSearch=0.22f,sRep=0.85f,sSmart=0.5f,time=360,ghost=2.4f,coin=0.8f,aim=0.5f,mist=0.3f,legacy=0},new O_BOT_TIERS_e{name="Нормальный",kSpd=1,kVis=1,kReact=0.45f,kSearch=0.55f,sRep=1,sSmart=0.8f,time=300,ghost=3.2f,coin=1,aim=0.22f,mist=0.12f,legacy=1},new O_BOT_TIERS_e{name="Профи",kSpd=1.06f,kVis=1.12f,kReact=0.3f,kSearch=0.72f,sRep=1.08f,sSmart=0.93f,time=285,ghost=3.6f,coin=1.2f,aim=0.1f,mist=0.05f,legacy=2},new O_BOT_TIERS_e{name="Бог",kSpd=1.12f,kVis=1.25f,kReact=0.16f,kSearch=0.92f,sRep=1.18f,sSmart=1.08f,time=270,ghost=4.1f,coin=1.5f,aim=0.02f,mist=0,legacy=2}};
        // [zd_v39.js]
        public static float wwBotTierIdx(float rp)
        {
var ri=(rankOf((float.IsNaN(rp) ? S.rank.rp : rp))).ri;
return (ri <= 0 ? 0 : (ri <= 2 ? 1 : (ri <= 4 ? 2 : 3)));
        }
        // [zd_v39.js]
        public static float wwBotDiff(float ranked)
        {
var T=BOT_TIERS[(int)(wwBotTierIdx())];
var d=Obj_assign(new JO{},T,new JO{{"tier",T.name}});
if(jt(ranked)){d.name="Рейтинг · " + T.name;d.coin=Mathf.Max(1.2f,T.coin);}
S.set.diff=T.legacy;
return d;
        }
        // [zd_v39.js]
        public static bool wwHesitate(Surv e, float dt)
        {
var D=jor(G.diff,new JO{});
if((!(D.mist > 0) || !jt(e.ai))){return false;}
var A=e.ai;
if(A.wwHes > 0){A.wwHes-=dt;e.wantX=e.wantY=0;e.sprint=false;return true;}
if(random() < D.mist * dt * 0.25f){A.wwHes=0.35f + random() * 0.8f;return true;}
return false;
        }
        // [zd_v39.js]
        public static float wwHideUnseen(Killer s)
        {
var @out=new List<object>();
if((!jt(G) || !jt(G.killers))){return @out;}
foreach(var k in G.killers){if((jt(k.gone) || !(k.unseen > 0))){continue;}var d=dist(s,k);if(d <= 55){continue;}var sees=false;try{sees=jand((jt(botSeesUnseen(s,k)) && d < 330),los(s.x,s.y,k.x,k.y));}catch(System.Exception e){}if(jt(sees)){continue;}var ai=jor(s.ai,new JO{});float px=0;float py=0;if((ai.lastKt > G.t - 8 && ai.lkx != null)){px=ai.lkx;py=ai.lky;}else {var a=Mathf.Atan2(k.y - s.y,k.x - s.x) + PI;px=clamp(s.x + Mathf.Cos(a) * 900,TS * 1.5f,MW * TS - TS * 1.5f);py=clamp(s.y + Mathf.Sin(a) * 900,TS * 1.5f,MH * TS - TS * 1.5f);}(@out).Add(new[]{k,k.x,k.y});k.x=px;k.y=py;}
return @out;
        }
        // [zd_v39.js] patch 6
        public static void botSurv__6(Surv s, float dt)
        {
if(((((jt(s) && jt(s.bot)) && jt(G)) && s.state == "normal") && jt(wwHesitate(s,dt)))){return;}
var hid=(((jt(s) && jt(s.bot)) && jt(G)) ? wwHideUnseen(s) : new List<object>());
try{{botSurv__5(s,dt);return;}}finally{foreach(var (k,x,y) in hid){k.x=x;k.y=y;}}
        }
        // [zd_v39.js] patch 2
        public static void botKiller__2(Killer k, float dt)
        {
if((((((jt(k) && jt(k.bot)) && jt(G)) && !jt(k.carry)) && k.stun <= 0) && jt(wwHesitate(k,dt)))){return;}
{botKiller__1(k,dt);return;}
        }
        public static void __init_zd_v39_js()
        {
            try{/*CALL*/()=>{object raw=null;try{raw=rawSave();}catch(System.Exception e){}S.v39=((jt(raw) && jt(isObj(raw.v39))) ? raw.v39 : new JO{});if(!jt(isObj(S.v39))){S.v39=new O_v39{};}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var c in HUNTERS.ConcatL(KILLERS)){if(((typeof_(c.price) == "number" && c.price > 0) && c.price < V39_MIN_CHAR)){c.price=V39_MIN_CHAR;}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{void add(float T,float season,float gold){if(!jt(T)){return;}for(int t=1;t <= 50;t++){var r=T[t];if(!jt(r)){continue;}foreach(var k in new string[]{"ch","kc"}){if(jt(r[k])){(V39_PASS_CH[r[k]]=jor(V39_PASS_CH[r[k]],new List<object>())).Add(new JO{{"season",season},{"gold",gold},{"t",t}});}}}}add(PASS_FREE,0,false);add(PASS_GOLD,0,true);if(typeof_(PASS2_FREE) != "undefined"){add(PASS2_FREE,1,false);add(PASS2_GOLD,1,true);}if(typeof_(S3_FREE) != "undefined"){add(S3_FREE,2,false);add(S3_GOLD,2,true);}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{try{wwPurgeGone();V392_RESTORED=wwFix392();wwRevolution();if((jt(S.v39.rev) && !jt(S.v39.fix392))){S.v39.fix392=1;}}catch(System.Exception e){console.error("v39 migration",e);}}catch(Exception _ex){Debug.LogException(_ex);}
            try{save();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var T=new[]{new float[]{PASS_FREE,0},new float[]{PASS_GOLD,1}};if(typeof_(PASS2_FREE) != "undefined"){T.Add(new float[]{PASS2_FREE,0},new float[]{PASS2_GOLD,1});}T.Add(new float[]{PASS_FREE_N,0},new float[]{PASS_GOLD_N,1});if(typeof_(S3_FREE) != "undefined"){T.Add(new float[]{S3_FREE,0},new float[]{S3_GOLD,1});}foreach(var (tab,gold) in T){for(int t=1;t <= 50;t++){var d=Obj_getOwnPropertyDescriptor(tab,t);var get=(jt(d) ? (jt(d.get) ? d.get : ()=>d.value) : ()=>null);float fb()=>new JO{{"c",(jt(gold) ? (t % 5 == 0 ? 160 : 80) : (t % 5 == 0 ? 100 : 40))}};Obj_defineProperty(tab,t,new JO{{"configurable",true},{"enumerable",true},{"get",()=>{var r=jor(/*call*/get(),fb());return;}}});}}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var fn in new string[]{"killerPower","killerPower2","killerPower3","killerLunge"}){var o=window[fn];if(typeof_(o) != "function"){continue;}window[fn]=(k)=>{if((((((jt(k) && jt(k.bot)) && jt(G)) && jt(G.diff)) && G.diff.aim > 0) && typeof_(k.face) == "number")){var a=G.diff.aim;k.face+=(random() * 2 - 1) * a;}{o(ranked);return;}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.WW39=new O_WW39{BOT_TIERS=BOT_TIERS,wwBotTierIdx=wwBotTierIdx,wwBotDiff=wwBotDiff,wwRevolution=wwRevolution,wwPurgeGone=wwPurgeGone,wwIsRegularShopChar=wwIsRegularShopChar,wwClaimedFromPass=wwClaimedFromPass,wwBuyLevel=wwBuyLevel,wwGoldPrice=wwGoldPrice,wwPassCoin=wwPassCoin,wwExtraBanners=wwExtraBanners,BN39=BN39,V39_PASS_CH=V39_PASS_CH};}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{try{var st=document.createElement("style");st.textContent="#toast{z-index:60}@media (max-height:340px){#toast{top:auto;bottom:16%;font-size:12px;padding:5px 11px}}";document.head.appendChild(st);}catch(System.Exception e){}}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
