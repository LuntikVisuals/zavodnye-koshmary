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
        // [z6_v36ui.js]
        public static string WW_VERSION="3.7.3";
        // [z6_v36ui.js]
        public static string TELEGRAM_URL="";
        // [z6_v36ui.js]
        public static string REPO_URL="https://github.com/LuntikVisuals/zavodnye-koshmary";
        // [z6_v36ui.js]
        public static string WW_TKEY="zavodnye_koshmary_tmax";
        // [z6_v36ui.js]
        public static double wwNow()
        {
var n=JDate.now();
float m=0;
try{m=jor(jnum(localStorage.getItem(WW_TKEY)),0);}catch(System.Exception e){}
if(((jt(S) && jt(S.stats)) && S.stats.maxSeen > m)){m=S.stats.maxSeen;}
if(n > m){if(n - (jor(wwNow._w,0)) > 30000){wwNow._w=n;try{localStorage.setItem(WW_TKEY,jstr(n));}catch(System.Exception e){}if((jt(S) && jt(S.stats))){S.stats.maxSeen=n;}}return n;}
return m;
        }
        // [z6_v36ui.js] patch 1
        public static void seasonIdx__1(float now)
        {
{seasonIdx__0(jor(now,wwNow()));return;}
        }
        // [z6_v36ui.js] patch 1
        public static void eventActive__1(float d)
        {
{eventActive__0(jor(d,new JDate(wwNow())));return;}
        }
        // [z6_v36ui.js] patch 1
        public static void dayKey__1(float d)
        {
{dayKey__0(jor(d,new JDate(wwNow())));return;}
        }
        // [z6_v36ui.js] (redefined)
        public static bool animeOn()
        {
return jor(ANIME_DEBUG,wwNow() >= ANIME_DATE);
        }
        // [z6_v36ui.js]
        public static void wwSanitize()
        {
float num(float v,float lo,float hi,float def)=>((typeof_(v) == "number" && jt(isFinite(v))) ? Mathf.Min(hi,Mathf.Max(lo,v)) : def);
S.coins=Mathf.Floor(num(S.coins,0,1e7f,0));
S.pumpkins=Mathf.Floor(num(S.pumpkins,0,1e6f,0));
foreach(var k in keys(S.stats)){S.stats[k]=num(S.stats[k],0,(k == "maxSeen" ? 8.64e15f : 1e9f),0);}
S.prof.lvl=Mathf.Floor(num(S.prof.lvl,1,99,1));
S.prof.xp=Mathf.Floor(num(S.prof.xp,0,1e6f,0));
foreach(var id in keys(S.mast)){var m=S.mast[id];if((!jt(HMAP[id]) && !jt(KMAP[id]))){/*DELETE*/S.mast[id];continue;}m.xp=num(m.xp,0,1e5f,0);m.lvl=Mathf.Floor(num(m.lvl,0,60,0));}
S.pass.xp=num(S.pass.xp,0,PASS_TIERS * PASS_XP,0);
S.rank.rp=Mathf.Floor(num(S.rank.rp,0,1e5f,0));
S.rank.best=Mathf.Floor(num(S.rank.best,0,1e5f,0));
jeach(new string[]{"snd","mus","sens","bright"},(k)=>S.set[k]=num(S.set[k],0,2,DEF_SAVE.set[k]));
S.set.diff=Mathf.Floor(num(S.set.diff,0,3,1));
S.own.skins=S.own.skins.WhereL((id)=>SKINS[id]);
S.own.frames=S.own.frames.WhereL((id)=>FRMAP[id]);
S.own.badges=S.own.badges.WhereL((id)=>BADGES[id]);
S.own.banners=(jor(S.own.banners,new List<object>())).WhereL((x)=>jand(typeof_(x) == "string",(new JRegex(@"^bn_[a-z0-9_]+$","")).test(x)));
S.own.promo=(jor(S.own.promo,new List<object>())).WhereL((x)=>jand(typeof_(x) == "string",(new JRegex(@"^[0-9a-f]{16}$","")).test(x)));
if((typeof_(S.prof.avatar) != "string" || !jt((new JRegex(@"^(|[hk]:[a-z0-9]+)$","")).test(S.prof.avatar)))){S.prof.avatar="";}
if(!jt(S.own.banners.Contains(S.prof.banner))){S.prof.banner="";}
        }
        // [z6_v36ui.js]
        public static float _saveErrShown=0;
        // [z6_v36ui.js]
        public static Dictionary<string,string> M50_TITLES=new Dictionary<string,string>{{"marina","Душа смены"},{"artem","Неудержимый"},{"lida","Полевой медик"},{"gleb","Живая стена"},{"ksenia","Ослепительная"},{"pavel","Прожектор"},{"rosa","Генеральная уборка"},{"cassidy","Хозяйка порталов"},{"priest","Без меча"},{"musashi","Странствующий мечник"},{"jason","Хрустальное озеро"},{"chorist","Дирижёр тишины"},{"huntsman","Егерь"},{"announcer","Голос из динамиков"},{"midnight","Обесточенный"},{"moloch","Таран"},{"springtrap","Жилец вентиляции"},{"freddy","Шеф пиццерии"},{"hippo86","Хозяин шатра"},{"catdog","Две головы"},{"spinner","Паутинщик"},{"grimy","Грязная работа"},{"dolly","Кукловод"},{"ryuk","Любитель яблок"},{"michael","Сталкер"},{"ennard","Лишний сотрудник"},{"mikami","Исполнитель приговора"}};
        // [z6_v36ui.js]
        public static float wwMastUnlocks()
        {
var n=new List<object>();
foreach(var id in keys(S.mast)){var l=S.mast[id].lvl;if(((l >= 50 && jt(M50_TITLES[id])) && !jt(S.own.titles.Contains("m50_" + id)))){S.own.titles.Add("m50_" + id);n.Add(new JO{{"ti","m50_" + id}});}if((l >= 30 && !jt(S.own.banners.Contains("bn_" + id)))){S.own.banners.Add("bn_" + id);n.Add(new JO{{"bn","bn_" + id}});}}
return n;
        }
        // [z6_v36ui.js] patch 1
        public static string rewardLabel__1(O_PEARL_SHOP_e r)
        {
if(jt(r.bn)){var sb=SHOP_BANNERS.Find1((b)=>b.id == r.bn);var id=jrep(r.bn,new JRegex(@"^bn_",""),"");return "Баннер профиля «" + ((jt(sb) ? sb.name : jor(jor(jand(HMAP[id],FULLNAME(HMAP[id])),jand(KMAP[id],KMAP[id].name)),id))) + "»";}
return rewardLabel__0(r);
        }
        // [z6_v36ui.js] patch 1
        public static float hasReward__1(O_PEARL_SHOP_e r)
        {
if(jt(r.bn)){return S.own.banners.Contains(r.bn);}
return hasReward__0(r);
        }
        // [z6_v36ui.js] patch 1
        public static void grant__1(O_PEARL_SHOP_e r)
        {
if((jt(r.bn) && !jt(S.own.banners.Contains(r.bn)))){S.own.banners.Add(r.bn);}
{grant__0(r);return;}
        }
        // [z6_v36ui.js] patch 1
        public static void drawRewardIcon__1(El cv, O_PEARL_SHOP_e r, float t)
        {
if(jt(r.bn)){var c=cv.getContext("2d");c.clearRect(0,0,cv.width,cv.height);var b=document.createElement("canvas");b.width=cv.width;b.height=jround(cv.width * 0.45f);drawBanner(b,r.bn,jor(t,0));c.drawImage(b,0,(cv.height - b.height) / 2f);return;}
{drawRewardIcon__0(cv,r,t);return;}
        }
        // [z6_v36ui.js] patch 1
        public static float addMastXP__1(string id, float x)
        {
var @out=addMastXP__0(id,x);
var n=wwMastUnlocks();
if((jt(jlen(n)) && jt(jlen(@out)))){var last=(@out)[(int)(jlen(@out) - 1)];last.rw=last.rw.ConcatL(n.SelectL(rewardLabel));}
return @out;
        }
        // [z6_v36ui.js] patch 3
        public static void setupButtons__3(float role)
        {
var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);
var m=jand(jand(role == "k",ch),(ch.id == "ennard" ? BTN_ROLE.ke : (ch.id == "mikami" ? BTN_ROLE.kt : null)));
if(jt(m)){var keep=BTN_ROLE.k;BTN_ROLE.k=m;try{setupButtons__2(role);}finally{BTN_ROLE.k=keep;}return;}
setupButtons__2(role);
        }
        // [z6_v36ui.js] patch 3
        public static void updateButtons__3()
        {
updateButtons__2();
if((!jt(G) || G.role != 'k')){return;}
var Y=G.you;
if((!jt(isEnnard(Y)) && !jt(isMikami(Y)))){return;}
void set(string id,string label,float cd,float off,float hot){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
if(jt(isEnnard(Y))){set("b3",(Y.mimCast > 0 ? "Превращение…" : (Y.mimicT > 0 ? "Снять (" + Mathf.Ceil(Y.mimicT) + ")" : "Мимик")),(float)Y.powCd / Y.ch.pow.cd,(Y.mimicT > 0 ? false : (Y.powCd > 0 || !(!jt(Y.carry)))),(Y.powCd <= 0 && !jt(Y.mimicT)));set("b5","Черви",((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd,((jor(Y.powCd2,0)) > 0 || !(!jt(Y.carry))),(!(Y.powCd2 > 0) && !jt(Y.carry)));var nh=enNearHatch(Y);set("b6",(jt(nh) ? "Люки ✓" : "Люки"),((float)(jor(Y.powCd3,0))) / Y.ch.pow3.cd,((jor(Y.powCd3,0)) > 0 || !jt(nh)),(!(!jt(nh)) && !(Y.powCd3 > 0)));}else {set("b3","Приговор",(float)Y.powCd / Y.ch.pow.cd,Y.powCd > 0,Y.powCd <= 0);set("b5","Меч",((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd,((jor(Y.powCd2,0)) > 0 || !(!jt(Y.carry))),!(Y.powCd2 > 0));var dt=mkDelTarget(Y);set("b6",(jt(dt) ? "Удалить!" : "Удалить"),((float)(jor(Y.powCd3,0))) / Y.ch.pow3.cd,((jor(Y.powCd3,0)) > 0 || !jt(dt)),(!(!jt(dt)) && !(Y.powCd3 > 0)));}
        }
        // [z6_v36ui.js] patch 3
        public static string v31KillerStatus__3(Ent Y)
        {
if(jt(isEnnard(Y))){if(Y.mimCast > 0){return "Превращение… " + Mathf.Ceil(Y.mimCast) + " с";}if(Y.mimicT > 0){return "Ты выглядишь как " + HMAP[Y.mimicId].name + " · " + Mathf.Ceil(Y.mimicT) + " с";}return ((jt(enNearHatch(Y)) ? "Люк рядом — жми «Люки»" : "Ищи люки и решётки вентиляции")) + (((jt(G.e36) && jt(jlen(G.e36.worms))) ? " · червей: " + jlen(G.e36.worms) : ""));}
if(jt(isMikami(Y))){var m=G.surv.Find1((s)=>(s.e36vBy == Y && s.e36verd > 0));return (jt(m) ? "Приговор: " + m.ch.name + " · " + Mathf.Ceil(m.e36verd) + " с" + ((jt(mkDelTarget(Y)) ? " — жми «Удалить»!" : " · загони в тупик")) : "Вынеси приговор тому, кого видишь · следы выживших видны");}
return v31KillerStatus__2(Y);
        }
        // [z6_v36ui.js]
        public static void e36Menu(string type, O_cam k)
        {
var P=S_("e36pop");
if(!jt(P)){P=document.createElement("div");P.id="e36pop";document.body.appendChild(P);}
P.innerHTML="";
P.className="";
var box=document.createElement("div");
box.className="e36box";
P.appendChild(box);
void close(){P.className="hidden";clearTimeout(P._to);}
if(jt(P._to)){clearTimeout(P._to);}
P._to=setTimeout(close,9000);
var hd=document.createElement("div");
hd.className="e36hd";
box.appendChild(hd);
var x=document.createElement("button");
x.className="btn alt small";
x.textContent="✕";
x.onclick=close;
if(type == "mimic"){hd.textContent="Мимик: кем притвориться?";hd.appendChild(x);var row=document.createElement("div");row.className="e36row";box.appendChild(row);foreach(var s in enMimicTargets(k)){var b=document.createElement("button");b.className="e36ch";var cv=mkCv(64);portrait(cv,"s",s.ch.id,new JO{{"noTag",1}});b.appendChild(cv);var n=document.createElement("span");n.textContent=s.ch.name;b.appendChild(n);b.onclick=(_e)=>{close();if(((jt(G) && G.you == k) && jt(enStartMimic(k,s.ch.id)))){AU.click();}};row.appendChild(b);}}else {hd.textContent="Люки: выбери, откуда вылезти";hd.appendChild(x);var cv=document.createElement("canvas");var sc=Mathf.Max(3,Mathf.Min(7,Mathf.Floor(Mathf.Min((float)(innerWidth * 0.7f) / MW,(float)(innerHeight * 0.58f) / MH))));cv.width=MW * sc;cv.height=MH * sc;cv.className="e36map";box.appendChild(cv);var c=cv.getContext("2d");c.fillCol="#0a0709";c.fillRect(0,0,cv.width,cv.height);for(int y=0;y < MH;y++){for(int xx=0;xx < MW;xx++){var tt=tiles[(int)(I(xx,y))];if(tt == 1){continue;}c.fillCol=(tt == 2 ? "#5a4030" : "#2a2228");c.fillRect(xx * sc,y * sc,sc,sc);}}var near=enNearHatch(k);var V=ventGrates();foreach(var v in V){var me=(jt(near) && v == near);c.fillCol=(jt(me) ? "#ffcf4a" : "#8ad8ff");c.beginPath();c.arc((float)v.x / TS * sc,(float)v.y / TS * sc,sc * 1.1f,0,TAU);c.fill();}c.fillCol="#ff4050";c.beginPath();c.arc((float)k.x / TS * sc,(float)k.y / TS * sc,sc * 0.8f,0,TAU);c.fill();foreach(var s in G.surv){if((s.revealT > 0 && s.state != "dead")){c.fillCol="#ffd23a";c.fillRect((float)s.x / TS * sc - sc / 2f,(float)s.y / TS * sc - sc / 2f,sc,sc);}}cv.onclick=(e)=>{var r=cv.getBoundingClientRect();var px=(float)(((float)(e.clientX - r.left)) / r.width * cv.width) / sc * TS;var py=(float)(((float)(e.clientY - r.top)) / r.height * cv.height) / sc * TS;object b=null;float bd=1e9f;foreach(var v in V){var d=dxy(v.x,v.y,px,py);if(d < bd){bd=d;b=v;}}if((jt(b) && bd < TS * 3)){close();if((jt(G) && G.you == k)){enHatchGo(k,b);}}};}
        }
        // [z6_v36ui.js] patch 2
        public static void setMode__2(float m)
        {
var P=S_("e36pop");
if((jt(P) && m != "game")){P.className="hidden";}
{setMode__1(m);return;}
        }
        // [z6_v36ui.js]
        public static string starsHTML(string id)
        {
var n=jor(STARS[id],2);
return "<div class=\"stars\" title=\"Сложность\">Сложность: <b>" + ("★").Repeat(n) + "<span>" + ("★").Repeat(5 - n) + "</span></b></div>";
        }
        // [z6_v36ui.js] patch 1
        public static float descHTML__1(Ch ch)
        {
var h=descHTML__0(ch);
if(jt(ch.dream)){h+="<div style=\"margin-top:5px;font-style:italic;color:#ffe9b0;border-left:2px solid #c8a050;padding-left:6px\">«" + ch.dream + "»</div>";}
return starsHTML(ch.id) + h;
        }
        // [z6_v36ui.js] patch 3
        public static void renderColl__3()
        {
renderColl__2();
var det=S_("collDet");var grid=S_("collGrid");
foreach(var T in TEASERS){if(T.side != collSide){continue;}var d=document.createElement("div");d.className="card locked soon36";var cv=document.createElement("canvas");cv.width=150;cv.height=150;regAnim(cv,(t)=>drawSoon36(cv,T,t));d.appendChild(cv);var n=document.createElement("div");n.textContent="?";d.appendChild(n);var l=document.createElement("div");l.className="lock";l.textContent="Скоро";d.appendChild(l);d.onclick=(_e)=>{AU.click();toast(T.name + ": " + T.hint,3400);};grid.appendChild(d);}
var list=((collSide == "h" ? HUNTERS : KILLERS)).WhereL((c)=>chVisible(c.id));
var ch=jor(list.Find1((x)=>x.id == collSel),list[0]);
if((((jt(ch) && (ch.id == "ennard" || ch.id == "mikami")) && jt(det)) && !jt(det.querySelector(".e36cr")))){var d=document.createElement("div");d.className="abil e36cr";d.style.cssText="border-color:#8a6a2a;color:#e8d0a0;font-size:11px";d.textContent=(ch.id == "ennard" ? ENNARD_CREDIT : "Фан-трибьют. " + MIKAMI_CREDIT);det.appendChild(d);}
var bb=S_("detBuy");
if((jt(bb) && jt(ch))){var old=bb.onclick;bb.onclick=(_e)=>{if(S.coins < ch.price){toast("Не хватает монет");return;}confirmBox("Купить " + ((collSide == "h" ? FULLNAME(ch) : ch.name)) + " за " + ch.price + " монет?",()=>jand(old,old()));};}
        }
        // [z6_v36ui.js] (redefined)
        public static void drawAvatar(El cv, float t, float frame)
        {
var a=S.prof.avatar;
var m=(new JRegex(@"^([hk]):(.+)$","")).exec(jor(a,""));
if((jt(m) && ((m[1] == "h" && jt(HMAP[m[2]])) || (m[1] == "k" && jt(KMAP[m[2]]))))){portrait(cv,(m[1] == "h" ? "s" : "k"),m[2],new JO{{"noTag",1}});}else {portrait(cv,"s",S.sel.h,new JO{{"mine",1},{"noTag",1}});}
drawFrame(cv.getContext("2d"),jor(frame,S.prof.frame),cv.width,cv.height,t);
        }
        // [z6_v36ui.js] patch 1
        public static void renderProfile__1()
        {
renderProfile__0();
var P=S.prof;
((S_("ptAvatar")).classList).toggle("on",profTab == "avatar");
((S_("ptBanner")).classList).toggle("on",profTab == "banner");
var info=S_("profInfo");
if(jt(P.banner)){var bc=document.createElement("canvas");bc.id="profBanner";bc.width=520;bc.height=110;regAnim(bc,(t)=>drawBanner(bc,P.banner,t));info.classList.add("hasBnr");info.prepend(bc);}
if((profTab != "avatar" && profTab != "banner")){return;}
var g=S_("profGrid");
g.innerHTML="";
if(profTab == "avatar"){void add(string side,O_SHOP_BANNERS_e c){var key=((side == "s" ? "h" : "k")) + ":" + c.id;var d=el("div","it" + ((P.avatar == key ? " on" : "")));var cv=mkCv(96);portrait(cv,side,c.id,new JO{{"noTag",1}});d.appendChild(cv);d.appendChild(el("div","nm",esc(c.name)));d.onclick=(_e)=>{AU.click();P.avatar=key;save();renderProfile();};g.appendChild(d);}var d0=el("div","it" + ((jt(P.avatar) ? "" : " on")),"<div class=\"nm\">Мой выживший</div><div>как в лобби</div>");d0.onclick=(_e)=>{P.avatar="";save();renderProfile();};g.appendChild(d0);jeach(HUNTERS.WhereL((h)=>jand(S.unl.h.Contains(h.id),chVisible(h.id))),(h)=>add("s",h));jeach(KILLERS.WhereL((k)=>jand(S.unl.k.Contains(k.id),chVisible(k.id))),(k)=>add("k",k));}else {var own=S.own.banners;var all=(((ALLCH().SelectL((_p0)=>{var (s,c)=_p0;return "bn_" + c.id;})).WhereL((id)=>chVisible(jslice(id,3)))).ConcatL(SHOP_BANNERS.SelectL((b)=>b.id))).ConcatL(wwExtraBanners().SelectL((b)=>b.id));foreach(var x in own){if(((!jt(all.Contains(x)) && jt((new JRegex(@"^bn_","")).test(x))) && !jt((new JRegex(@"^bn_(kratos|arthas)$","")).test(x)))){all.Add(x);}}foreach(var id in all){var has=own.Contains(id);var d=el("div","it bnr" + ((jt(has) ? "" : " lk")) + ((P.banner == id ? " on" : "")));d.dataset.bn=id;var cv=document.createElement("canvas");cv.width=220;cv.height=72;drawBanner(cv,id,0);d.appendChild(cv);var sb=SHOP_BANNERS.Find1((b)=>b.id == id);d.appendChild(el("div","",(jt(has) ? (P.banner == id ? "<b style=\"color:#ffcf4a\">Выбран</b>" : "Выбрать") : (jt(sb) ? "Магазин · рамки · " + sb.price + " монет" : jor(wwBannerHow(id),"Мастерство 30 (3 Мейнстоуна)")))));d.onclick=(_e)=>{AU.click();if(!jt(has)){toast((jt(sb) ? "Купи этот баннер в магазине (вкладка «Рамки»)" : (jt(wwBannerHow(id)) ? wwBannerHow(id) : "Получи 3 Мейнстоуна (мастерство 30) за этого персонажа")),1800);return;}P.banner=(P.banner == id ? "" : id);save();renderProfile();};g.appendChild(d);}}
        }
        // [z6_v36ui.js] patch 3
        public static void renderShop__3()
        {
renderShop__2();
if(shopTab != "frames"){return;}
var g=S_("shopGrid");
foreach(var b in SHOP_BANNERS){var own=S.own.banners.Contains(b.id);var d=el("div","it bnr" + ((jt(own) ? " on" : "")));var cv=document.createElement("canvas");cv.width=220;cv.height=72;drawBanner(cv,b.id,0);d.appendChild(cv);d.appendChild(el("div","nm","Баннер «" + esc(b.name) + "»"));if(jt(own)){d.appendChild(el("div","","<b style=\"color:#7fff9a\">Уже есть</b>"));}else {d.appendChild(el("div","pr","<span class=\"coin-ico\"></span>" + b.price));var bt=el("button","btn gold" + ((S.coins < b.price ? " dis" : "")),"Купить");bt.onclick=(e)=>{e.stopPropagation();buyCoins(new JO{{"bn",b.id}},b.price);};d.appendChild(bt);}g.appendChild(d);}
        }
        // [z6_v36ui.js] patch 1
        public static float itemName__1(O_PEARL_SHOP_e r)
        {
if(jt(r.bn)){return rewardLabel(r);}
return itemName__0(r);
        }
        // [z6_v36ui.js]
        public static string promoHash(float code)
        {
var s=jrep(jstr(code).ToUpper(),new JRegex(@"[\s-]+","g"),"");
float h1=0x811c9dc5;float h2=0x9747b28c;
var salt="ww36·windup·";
foreach(var ch in salt + s){var c=ch.codePointAt(0);h1^=c;h1=Math.imul(h1,16777619) >>> 0;h2^=c + (h1 & 255);h2=Math.imul(h2,2246822519) >>> 0;h2=(h2 << 13 | h2 >>> 19) >>> 0;}
return (jstr(h1 >>> 0)).PadStart(8,"0") + (jstr(h2 >>> 0)).PadStart(8,"0");
        }
        // [z6_v36ui.js]
        public static List<object> PROMO_TABLE=new List<object>{};
        // [z6_v36ui.js]
        public static void promoRegister(float hash, float rw, string label)
        {
PROMO_TABLE.Add(new JO{{"h",hash},{"rw",rw},{"label",label}});
        }
        // [z6_v36ui.js]
        public static void promoRedeem(float code)
        {
var c=(jstr(jor(code,""))).Trim();
if(!jt(c)){toast("Введи код",1000);return;}
var h=promoHash(c);
var p=PROMO_TABLE.Find1((x)=>x.h == h);
if(!jt(p)){AU.tone(180,0.2f,"square",0.06f);toast("Такого кода нет",1400);return;}
if(jt(S.own.promo.Contains(h))){toast("Этот код уже активирован",1400);return;}
S.own.promo.Add(h);
S.stats.promoUsed++;
jeach(p.rw,grant);
save();
updCoins();
AU.chime();
rewardPopup("ПРОМОКОД","Код принят!",p.rw);
if(jt(refreshScreen)){refreshScreen();}
        }
        // [z6_v36ui.js]
        public static void recBuyPump(O_FRAMES_e r)
        {
if(S.pumpkins < r.pump){toast("Не хватает тыкв: нужно " + r.pump,1400);return;}
confirmBox("Купить пластинку «" + r.name + "» за " + r.pump + " тыкв?",()=>{S.pumpkins-=r.pump;if(!jt(S.own.records.Contains(r.id))){S.own.records.Add(r.id);}S.stats.recBought=(jor(S.stats.recBought,0)) + 1;if((jt(REC.preview) && REC.preview.id == r.id)){REC.preview=null;}save();AU.chime();toast("Пластинка «" + r.name + "» теперь в проигрывателе!",1800);updCoins();renderShop();});
        }
        // [z6_v36ui.js] patch 1
        public static void forceEnd__1()
        {
if((jt(G) && mode == "reveal")){G.timeScale=1;}
{forceEnd__0();return;}
        }
        // [z6_v36ui.js] patch 3
        public static float startNight__3(float role, float opt)
        {
var r=startNight__2(role,opt);
try{if(((jt(G) && jt(G.duo)) && jt(isWinslow()))){G.whDuo=true;G.gensNeed=Mathf.Max(3,Mathf.Min(G.gensNeed,4));}}catch(System.Exception e){}
return r;
        }
        // [z6_v36ui.js] patch 5
        public static float killerSpeed__5(Jump k)
        {
var v=killerSpeed__4(k);
return ((jt(G) && jt(G.whDuo)) ? v * 0.83f * ((((jt(k) && jt(k.ch)) && k.ch.id == "mikami") ? 0.94f : 1)) : v);
        }
        // [z6_v36ui.js]
        public static float MIKAMI_PASS_TIER=48;
        // [z6_v36ui.js] patch 2
        public static float hasReward__2(O_lanMyChoice_r r)
        {
if((jt(r) && jt(r.kc))){return S.unl.k.Contains(r.kc);}
return hasReward__1(r);
        }
        // [z6_v36ui.js] patch 2
        public static float grant__2(O_lanMyChoice_r r)
        {
if((jt(r) && jt(r.kc))){if(!jt(S.unl.k.Contains(r.kc))){S.unl.k.Add(r.kc);}return rewardLabel(r);}
return grant__1(r);
        }
        // [z6_v36ui.js] patch 2
        public static string rewardLabel__2(O_lanMyChoice_r r)
        {
if((jt(r) && jt(r.kc))){return "Персонаж " + KMAP[r.kc].name;}
return rewardLabel__1(r);
        }
        // [z6_v36ui.js] patch 1
        public static float rewardCanvas__1(O_lanMyChoice_r r, float size)
        {
if((jt(r) && jt(r.kc))){var c=mkCv(jor(size,96));portrait(c,"k",r.kc,new JO{{"noTag",1}});return c;}
return rewardCanvas__0(r,size);
        }
        // [z6_v36ui.js] patch 4
        public static void renderColl__4()
        {
renderColl__3();
if((collSide != "k" || jt(S.unl.k.Contains("mikami")))){return;}
foreach(var d in document.querySelectorAll("#collGrid .card")){if(jt((new JRegex(@"Mikami","")).test(d.textContent))){var l=d.querySelector(".lock");if(jt(l)){l.textContent="🎫 Пропуск 2 сезона";l.style.fontSize="8.5px";}}}
var p=S_("detPass");
if((jt(p) && collSel == "mikami")){p.textContent="Пропуск 2 сезона · ур. " + MIKAMI_PASS_TIER;}
        }
        public static void __init_z6_v36ui_js()
        {
            try{/*CALL*/()=>{try{var raw=rawSave();if((jt(raw) && jt((raw.notes is System.Collections.IList)))){var ch=false;foreach(var id in raw.notes){if((jt(NOTEMAP[id]) && !jt(S.notes.Contains(id)))){S.notes.Add(id);ch=true;}}if(jt(ch)){save();}}}catch(System.Exception e){}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var id in keys(M50_TITLES)){TITLES[(int)("m50_" + id)]=M50_TITLES[id];if(jt(ANIME_CHARS[id])){ANIME_TITLES.Add("m50_" + id);}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{wwSanitize();}catch(Exception _ex){Debug.LogException(_ex);}
            try{wwMastUnlocks();}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.ke=new O_ke{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","mimic","Мимик"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","worm","Черви"},b6=new List<string>{"pow3","hatch","Люки"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.kt=new O_kt{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","verdict","Приговор"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","psword","Меч"},b6=new List<string>{"pow3","del","Удалить"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{HMAP.musashi.dream="Разве можно смеяться над чьими-то мечтами, если для этого человека они — смысл жизни";}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var tabs=document.querySelector("#profile .tabs");if(!jt(tabs)){return;}foreach(var (id,lab) in new[]{new string[]{"ptAvatar","Аватар"},new string[]{"ptBanner","Баннер"}}){var d=document.createElement("div");d.className="tab";d.id=id;d.textContent=lab;tabs.appendChild(d);d.addEventListener("click",()=>{profTab=(id == "ptAvatar" ? "avatar" : "banner");AU.click();renderProfile();});}}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var tabs=document.querySelector("#shop .tabs");if(!jt(tabs)){return;}var row=document.createElement("div");row.className="promo";row.innerHTML="<span>Промокод:</span><input id=\"promoIn\" maxlength=\"24\" autocomplete=\"off\" autocapitalize=\"characters\" spellcheck=\"false\" placeholder=\"ВВЕДИ КОД\"><button class=\"btn small\" id=\"promoGo\">Активировать</button>";tabs.parentNode.insertBefore(row,tabs.nextSibling);(S_("promoGo")).addEventListener("click",()=>{var i=S_("promoIn");promoRedeem(i.value);i.value="";i.blur();});(S_("promoIn")).addEventListener("keydown",(e)=>{if(e.key == "Enter"){(S_("promoGo")).click();}});}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{RECS.Add(new JO{{"id","r_pumpkin"},{"file",1},{"name","Заведи меня перед закрытием"},{"sub","Плёночная песенка о парке, который закрывается"},{"by","Luntik_pvp · оригинальный трек, вдохновлено Jack Stauber"},{"lic","CC BY 4.0 · Windup Wonderland"},{"price",0},{"pump",150},{"col","#d8742a"},{"ic","🎃"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{RECMAP.r_pumpkin=RECS[(int)(jlen(RECS) - 1)];}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var p=S_("aboutMusic");if(!jt(p)){return;}var add=document.createElement("span");add.innerHTML=" «Заведи меня перед закрытием» — оригинальный трек Luntik_pvp, вдохновлено Jack Stauber (без семплов и чужих записей). <b>Оригинальная музыка Windup Wonderland — Luntik_pvp, CC BY 4.0</b> (указывать Luntik_pvp и Windup Wonderland со ссылкой на репозиторий: <a href=\"" + REPO_URL + "\" target=\"_blank\" rel=\"noopener\" style=\"color:#9fd8ff\">" + jrep(REPO_URL,"https://","") + "</a>)" + ((jt(TELEGRAM_URL) ? " · Telegram: <a href=\"" + TELEGRAM_URL + "\" target=\"_blank\" rel=\"noopener\" style=\"color:#9fd8ff\">" + esc(TELEGRAM_URL) + "</a>" : "")) + ".";p.appendChild(add);}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("dd6b328388b038f4",new[]{new JO{{"c",300}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("95aef344fc9196d3",new[]{new JO{{"c",100}},new JO{{"bn","bn_s_park"}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("8e148e908b533314",new[]{new JO{{"p",50}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("167aea1ddb10c77e",new[]{new JO{{"c",150}},new JO{{"p",25}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("523fa10c58063321",new[]{new JO{{"bn","bn_s_carousel"}},new JO{{"c",50}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{promoRegister("9409661516d75308",new[]{new JO{{"p",500}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{KMAP.mikami.price=0;}catch(Exception _ex){Debug.LogException(_ex);}
            try{KMAP.mikami.passTier=MIKAMI_PASS_TIER;}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(typeof_(PASS2_FREE) != "undefined"){PASS2_FREE[MIKAMI_PASS_TIER]=new JO{{"kc","mikami"}};}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
