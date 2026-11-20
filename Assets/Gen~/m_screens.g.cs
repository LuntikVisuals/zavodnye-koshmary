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
        // [m_screens.js]
        public static El mkCv(float w, float h)
        {
var c=document.createElement("canvas");
c.width=w;
c.height=jor(h,w);
return c;
        }
        // [m_screens.js]
        public static El el(float tag, float cls, float html)
        {
var e=document.createElement(tag);
if(jt(cls)){e.className=cls;}
if(!float.IsNaN(html)){e.innerHTML=html;}
return e;
        }
        // [m_screens.js]
        public static string esc(float s)
        {
return jrep(jstr(s),new JRegex(@"[&<>""']","g"),(m)=>(new JO{{"&","&amp;"},{"<","&lt;"},{">","&gt;"},{"\"","&quot;"},{"'","&#39;"}})[m]);
        }
        // [m_screens.js]
        public static List<object> ANIMS=new List<object>{};
        // [m_screens.js]
        public static float animT=0;
        // [m_screens.js]
        public static void regAnim__0(Cv cv, float fn)
        {
ANIMS.Add(new JO{{"cv",cv},{"fn",fn}});
fn(now() / 1000f);
        }
        // [m_screens.js]
        public static float rewardCanvas__0(O_V40_PRE r, float size)
        {
var c=mkCv(jor(size,96));
var anim=jor(jor(r.fr,r.bd),((jt(r.sk) && jt(SKINS[r.sk])) && (SKINS[r.sk].fx == "neon" || SKINS[r.sk].fx == "ghost")));
if((jt(anim) && !jt(r.sk))){regAnim(c,(t)=>drawRewardIcon(c,r,t));}else {drawRewardIcon(c,r,0);}
return c;
        }
        // [m_screens.js]
        public static List<object> RWQ=new List<object>{};
        // [m_screens.js]
        public static bool rwOpen=false;
        // [m_screens.js]
        public static void rewardPopup(float title, float sub, float items)
        {
if((!jt(items) || !jt(jlen(items)))){return;}
RWQ.Add(new JO{{"title",title},{"sub",sub},{"items",items}});
if(!jt(rwOpen)){nextRw();}
        }
        // [m_screens.js]
        public static void nextRw()
        {
var q=jshift(RWQ);
if(!jt(q)){rwOpen=false;((S_("rwPop")).classList).add("hidden");return;}
rwOpen=true;
(S_("rwTitle")).textContent=q.title;
(S_("rwSub")).textContent=jor(q.sub,"");
var box=S_("rwItems");
box.innerHTML="";
foreach(var r in q.items){var d=el("div","rwi");d.appendChild(rewardCanvas(r,96));d.appendChild(el("div","",esc(rewardLabel(r))));box.appendChild(d);}
((S_("rwPop")).classList).remove("hidden");
AU.chime();
        }
        // [m_screens.js]
        public static void refreshScreen()
        {
updCoins();
if(mode == "profile"){renderProfile();}else {if(mode == "shop"){renderShop();}else {if(mode == "pass"){renderPass();}else {if(mode == "ach"){renderAch();}else {if(mode == "hallo"){renderHallo();}else {if(mode == "coll"){renderColl();}else {if(mode == "menu"){renderMenuV3();}}}}}}}
        }
        // [m_screens.js]
        public static List<O__none_e> lvlRewards(float l)
        {
var rw=new[]{new O_rw_e{c=50}};
if(l == 5){rw.Add(new JO{{"ti","lvl5"}});}
if(l == 10){rw.Add(new JO{{"ti","lvl10"}},new JO{{"bd","b_lvl10"}});}
if(l == 20){rw.Add(new JO{{"ti","lvl20"}});}
if(l == 30){rw.Add(new JO{{"ti","lvl30"}});}
return rw;
        }
        // [m_screens.js]
        public static void renderMenuV3__0()
        {
((S_("mHallo")).classList).toggle("hidden",!jt(eventActive()));
ensureAnimeLore();
(S_("menuCredit")).textContent=creditText();
var cv=S_("chipCv");
regAnim(cv,(t)=>drawAvatar(cv,t));
(S_("chipName")).textContent=S.prof.name;
var rk=rankOf(S.rank.rp);
(S_("chipLvl")).textContent="Ур. " + S.prof.lvl + " · " + rk.full;
var unclaimed=ACH.Any((a)=>(jt(S.ach.done.Contains(a.id)) && !jt(S.ach.claimed.Contains(a.id))));
checkQuests();
var qd=S.quests.list.Any((q)=>((!jt(q.claimed) && jt(QMAP[q.id])) && q.prog >= QMAP[q.id].n));
((S_("achDot")).classList).toggle("hidden",!jt(unclaimed));
updPumps();
(S_("mPass")).innerHTML="Пропуск" + (((jt(passClaimable()) || jt(qd)) ? "<i class=\"dot\"></i>" : ""));
        }
        // [m_screens.js]
        public static string profTab="frames";
        // [m_screens.js]
        public static void openProfile()
        {
setMode("profile");
renderProfile();
        }
        // [m_screens.js]
        public static string frameSrcLabel(O_FRAMES_e f)
        {
if(f.src == "shop"){return "<span class=\"pr\"><span class=\"coin-ico\"></span>" + f.price + "</span> · магазин";}
if(f.src == "pass"){return "Пропуск";}
if(f.src == "ach"){return "Достижение";}
if(f.src == "event"){return "<span class=\"pumps\"><span class=\"pump-ico\"></span>" + f.pump + "</span> · Хэллоуин";}
if(f.src == "rank"){return "Ранг «Легенда парка»";}
return "";
        }
        // [m_screens.js]
        public static void renderProfile__0()
        {
var P=S.prof;
jeach(new string[]{"frames","badges","titles","stats"},(k)=>((S_("pt" + k[0].ToUpper() + jslice(k,1))).classList).toggle("on",profTab == k));
var cv=S_("profCv");
regAnim(cv,(t)=>drawAvatar(cv,t));
var bs=S_("profBadgeSlots");
bs.innerHTML="";
for(int i=0;i < 2;i++){var c=mkCv(80);var id=P.badges[i];if((jt(id) && jt(BADGES[id]))){regAnim(c,(t)=>{var x=c.getContext("2d");x.clearRect(0,0,80,80);drawBadge(x,id,40,40,34,t);});}else {var x=c.getContext("2d");x.strokeCol="#4a3a44";x.setLineDash(new float[]{5,4});x.lineWidth=3;x.beginPath();x.arc(40,40,32,0,TAU);x.stroke();x.fillCol="#554";x.font="bold 30px sans-serif";x.textAlign="center";x.textBaseline="middle";x.fillText("+",40,42);}bs.appendChild(c);}
var rk=rankOf(S.rank.rp);
var need=lvlNeed(P.lvl);
var mt=((Obj_keys(S.mast).SelectL((id)=>new[]{id,S.mast[id].lvl})).SortJ((a,b)=>b[1] - a[1]))[0];
(S_("profInfo")).innerHTML="<div class=\"row\"><input id=\"profName\" maxlength=\"16\" value=\"" + esc(P.name) + "\"><span style=\"color:#e89;text-transform:uppercase;font-size:11px;letter-spacing:1px\">" + esc(jor(TITLES[P.title],"")) + "</span></div>" + "<div><b style=\"color:#9fe8ff;font-size:16px\">Уровень " + P.lvl + "</b> · опыт " + P.xp + "/" + need + "</div><div class=\"xpbar\"><i style=\"width:" + jround((float)P.xp / need * 100) + "%\"></i></div>" + "<div class=\"row\" style=\"gap:6px\"><canvas id=\"profRk\" width=\"64\" height=\"64\" style=\"width:34px;height:34px\"></canvas><div><b style=\"color:" + RANKS[(int)rk.ri].col + "\">" + rk.full + "</b> · " + S.rank.rp + " RP<br><span style=\"color:#998;font-size:11px\">Рейтинговых ночей: " + S.rank.games + ", побед: " + S.rank.wins + "</span></div></div>" + "<div style=\"color:#aa9;font-size:11px\">Ночей: " + S.stats.rounds + " · побегов: " + S.stats.esc + " · побед аниматроником: " + S.stats.kwins + " · Мейнстоунов: " + S.stats.mainstones + ((jt(mt) ? " · лучшее мастерство: " + esc((jor(jor(HMAP[mt[0]],KMAP[mt[0]]),new JO{{"name",mt[0]}})).name) + " " + mt[1] : "")) + "</div>";
var rc=(S_("profRk")).getContext("2d");
drawRankIcon(rc,rk.ri,rk.tier,32,32,28);
var ni=S_("profName");
ni.addEventListener("change",()=>{var v=jslice((jrep(ni.value,new JRegex(@"[<>]","g"),"")).Trim(),0,16);P.name=jor(v,"Игрок");save();});
ni.addEventListener("keydown",(e)=>{if(e.key == "Enter"){ni.blur();}});
var g=S_("profGrid");
g.innerHTML="";
if(profTab == "frames"){foreach(var f in FRAMES){if(((jt(f.anime) && !jt(animeOn())) && !jt(S.own.frames.Contains(f.id)))){continue;}var own=S.own.frames.Contains(f.id);var d=el("div","it" + ((jt(own) ? "" : " lk")) + ((P.frame == f.id ? " on" : "")));var c=mkCv(96);regAnim(c,(t)=>drawRewardIcon(c,new JO{{"fr",f.id}},t));d.appendChild(c);d.appendChild(el("div","nm",esc(f.name)));d.appendChild(el("div","",(jt(own) ? (P.frame == f.id ? "<b style=\"color:#ffcf4a\">Надета</b>" : "Нажми, чтобы надеть") : frameSrcLabel(f))));d.onclick=(_e)=>{AU.click();if(jt(own)){P.frame=f.id;save();renderProfile();}else {toast(f.desc + " Где взять: " + jrep(frameSrcLabel(f),new JRegex(@"<[^>]+>","g"),""),2200);}};g.appendChild(d);}}else {if(profTab == "badges"){var own=S.own.badges.WhereL((b)=>BADGES[b]);if(!jt(jlen(own))){g.appendChild(el("div","","<p style=\"color:#998;font-size:12px;grid-column:1/-1\">Значков пока нет. Их дают за достижения, Мейнстоуны мастерства (каждые 10 уровней персонажа), ранги, пропуск и Хэллоуин. Надеть можно до двух.</p>"));}foreach(var id in own){var b=BADGES[id];var on=P.badges.Contains(id);var d=el("div","it" + ((jt(on) ? " on" : "")));var c=mkCv(96);regAnim(c,(t)=>{var x=c.getContext("2d");x.clearRect(0,0,96,96);drawBadge(x,id,48,48,40,t);});d.appendChild(c);d.appendChild(el("div","nm",esc(b.name)));d.appendChild(el("div","",esc(b.desc)));d.onclick=(_e)=>{AU.click();if(jt(on)){P.badges=P.badges.WhereL((x)=>x != id);}else {P.badges.Add(id);if(jlen(P.badges) > 2){jshift(P.badges);}}save();renderProfile();};g.appendChild(d);}}else {if(profTab == "titles"){foreach(var id in S.own.titles){if(!jt(TITLES[id])){continue;}var d=el("div","it" + ((P.title == id ? " on" : "")));d.appendChild(el("div","nm","«" + esc(TITLES[id]) + "»"));d.appendChild(el("div","",(P.title == id ? "<b style=\"color:#ffcf4a\">Выбран</b>" : "Выбрать")));d.onclick=(_e)=>{AU.click();P.title=id;save();renderProfile();};g.appendChild(d);}var lk=jlen(Obj_keys(TITLES).WhereL((k)=>jand(!jt(S.own.titles.Contains(k)),jor(animeOn(),!jt(ANIME_TITLES.Contains(k))))));g.appendChild(el("div","it lk","<div class=\"nm\">Ещё " + lk + "</div><div>за уровни, ранги и достижения</div>"));}else {jeach(RANKS,(r,i)=>{var d=el("div","it" + ((rk.ri == i ? " on" : "")));var c=mkCv(96);var x=c.getContext("2d");drawRankIcon(x,i,(i == 5 ? -1 : 0),48,48,40);d.appendChild(c);d.appendChild(el("div","nm",esc(r.name) + ((i < 5 ? " III–I" : ""))));d.appendChild(el("div","",(i < 5 ? i * 300 + "–" + (i * 300 + 299) + " RP" : "1500+ RP")));g.appendChild(d);});var s=S.stats;jeach(new[]{new[]{jfixed(s.braceBest,1) + " с","лучшее удержание двери"},new[]{s.pumpTotal,"тыкв собрано"},new[]{s.parkRounds,"ночей в «Парке»"},new[]{s.rkRounds,"рейтинговых ночей"},new[]{S.rank.best,"рекорд RP"},new[]{s.questsDone,"заданий выполнено"}},(_p0)=>{var (v,l)=_p0;g.appendChild(el("div","it","<div class=\"nm\" style=\"font-size:18px;color:#ffd9a0\">" + v + "</div><div>" + l + "</div>"));});}}}
        }
        // [m_screens.js]
        public static string shopTab="daily";
        // [m_screens.js]
        public static void checkShopDay()
        {
var k=dayKey();
if(S.shop.day != k){S.shop=new O_shop{day=k,bought=new List<object>{}};save();}
        }
        // [m_screens.js]
        public static string rKey(Ent r)
        {
return (jt(r.sk) ? "sk:" + r.sk : (jt(r.fr) ? "fr:" + r.fr : (jt(r.ch) ? "ch:" + r.ch : (jt(r.kch) ? "kc:" + r.kch : ""))));
        }
        // [m_screens.js]
        public static string itemName__0(Ent r)
        {
if(jt(r.sk)){var k=SKINS[r.sk];var c=jor(HMAP[k.ch],KMAP[k.ch]);return k.name + " · " + c.name;}
if(jt(r.fr)){return FRMAP[r.fr].name;}
if(jt(r.ch)){return FULLNAME(HMAP[r.ch]);}
if(jt(r.kch)){return KMAP[r.kch].name;}
return rewardLabel(r);
        }
        // [m_screens.js]
        public static El shopItem(O_items_e r, float price, float old, float onBuy)
        {
var owned=(jt(r.kch) ? S.unl.k.Contains(r.kch) : hasReward(r));
var d=el("div","it" + ((jt(owned) ? " on" : "")));
if(jt(r.kch)){var c=mkCv(96);portrait(c,"k",r.kch,new JO{{"noTag",1}});d.appendChild(c);}else {d.appendChild(rewardCanvas(r,96));}
if(jt(old)){d.appendChild(el("div","tag","−30%"));}
d.appendChild(el("div","nm",esc(itemName(r))));
if(jt(owned)){d.appendChild(el("div","","<b style=\"color:#7fff9a\">Уже есть</b>"));}else {d.appendChild(el("div","pr",((jt(old) ? "<s>" + old + "</s>" : "")) + "<span class=\"coin-ico\"></span>" + price));var b=el("button","btn gold" + ((S.coins < price ? " dis" : "")),"Купить");b.onclick=(e)=>{e.stopPropagation();buyCoins(r,price,onBuy);};d.appendChild(b);}
return d;
        }
        // [m_screens.js]
        public static void buyCoins__0(O_items_e r, float price, float onBuy)
        {
if(S.coins < price){toast("Не хватает монет");return;}
confirmBox("Купить «" + itemName(r) + "» за " + price + " монет?",()=>{S.coins-=price;if(jt(r.kch)){if(!jt(S.unl.k.Contains(r.kch))){S.unl.k.Add(r.kch);}}else {grant(r);}if(jt(onBuy)){onBuy();}save();AU.chime();if(jt(r.kch)){toast(KMAP[r.kch].name + " теперь твой!");}else {rewardPopup("ПОКУПКА","Теперь это твоё!",new float[]{r});}updCoins();refreshScreen();});
        }
        // [m_screens.js]
        public static void openShop()
        {
checkShopDay();
setMode("shop");
renderShop();
        }
        // [m_screens.js]
        public static void renderShop__0()
        {
jeach(new string[]{"Daily","Skins","Frames","Chars"},(k)=>((S_("st" + k)).classList).toggle("on",shopTab == k.ToLower()));
var g=S_("shopGrid");
g.innerHTML="";
if(shopTab == "daily"){var offs=dailyOffers();var now=new JDate();var nx=new JDate(now.getFullYear(),now.getMonth(),now.getDate() + 1);var ms=nx - now;((g.appendChild(el("div","","<div style=\"grid-column:1/-1;font-size:12px;color:#cba\">Скидка −30% на 4 товара. Обновится через " + Mathf.Floor(ms / 3600000f) + " ч " + Mathf.Floor(ms % 3600000 / 60000f) + " мин. Всё покупается только за монеты из игры.</div>"))).style).gridColumn="1/-1";foreach(var o in offs){var r=(jt(o.sk) ? new JO{{"sk",o.sk}} : new JO{{"fr",o.fr}});g.appendChild(shopItem(r,o.price,o.old,()=>S.shop.bought.Add(rKey(r))));}}else {if(shopTab == "skins"){foreach(var sk in Obj_values(SKINS).WhereL((s)=>jand(s.src == "shop",chVisible(s.ch)))){g.appendChild(shopItem(new JO{{"sk",sk.id}},sk.price));}}else {if(shopTab == "frames"){foreach(var f in FRAMES.WhereL((f)=>f.src == "shop")){g.appendChild(shopItem(new JO{{"fr",f.id}},f.price));}}else {foreach(var h in HUNTERS){if(((jt(h.@event) || h.price <= 0) || !jt(chVisible(h.id)))){continue;}g.appendChild(shopItem(new JO{{"ch",h.id}},h.price));}foreach(var k in KILLERS){if((k.price <= 0 || !jt(chVisible(k.id)))){continue;}g.appendChild(shopItem(new JO{{"kch",k.id}},k.price));}var j=el("div","it","<div class=\"nm\">Jason Voorhees</div><div>Выживший «Боец» — только в Тыквенной лавке за 250 тыкв (Хэллоуин).</div>");var c=mkCv(96);portrait(c,"s","jason",new JO{{"noTag",1}});j.prepend(c);g.appendChild(j);}}}
        }
        // [m_screens.js]
        public static bool passClaimable()
        {
checkSeason();
var t=passTier();
for(int i=1;i <= t;i++){if(!jt(S.pass.cf.Contains(i))){return true;}if((jt(S.pass.gold) && !jt(S.pass.cg.Contains(i)))){return true;}}
return false;
        }
        // [m_screens.js]
        public static float claimPass(float t, float gold)
        {
var L=(jt(gold) ? S.pass.cg : S.pass.cf);
if(((jt(L.Contains(t)) || t > passTier()) || (jt(gold) && !jt(S.pass.gold)))){return null;}
L.Add(t);
var r=(jt(gold) ? passGold(t) : passFree(t));
grant(r);
save();
return r;
        }
        // [m_screens.js]
        public static void openPass()
        {
checkSeason();
checkQuests();
setMode("pass");
renderPass(true);
        }
        // [m_screens.js]
        public static void renderPass__0(float scroll)
        {
var si=seasonInfo();var tier=passTier();
(S_("passSeason")).innerHTML=esc(si.name) + " · до конца <span class=\"cdlive\" data-end=\"" + si.end + "\">" + fmtLeft(si.ms) + "</span>";
var into=(tier >= PASS_TIERS ? PASS_XP : S.pass.xp - tier * PASS_XP);
var h=S_("passHead");
h.innerHTML="<b style=\"font-size:15px;color:#ffcf4a\">Уровень " + tier + "/" + PASS_TIERS + "</b><div class=\"xpbar\"><i style=\"width:" + jround((float)into / PASS_XP * 100) + "%\"></i></div><span>" + into + "/" + PASS_XP + " XP</span><div class=\"sp\"></div>";
{var lv=el("button","btn alt small" + (((tier >= PASS_TIERS || S.coins < V39_LEVEL_PRICE) ? " dis" : "")),"Купить уровень · <span class=\"coin-ico\"></span>" + V39_LEVEL_PRICE);lv.id="passBuyLvl";lv.disabled=(tier >= PASS_TIERS || S.coins < V39_LEVEL_PRICE);lv.title=(tier >= PASS_TIERS ? "Максимальный уровень" : (S.coins < V39_LEVEL_PRICE ? "Не хватает монет" : "+1 уровень пропуска"));lv.onclick=(_e)=>{if(jt(lv.disabled)){return;}confirmBox("Купить +1 уровень пропуска за " + V39_LEVEL_PRICE + " монет?",()=>{if(jt(wwBuyLevel())){renderPass();}});};h.appendChild(lv);}
if(!jt(S.pass.gold)){var GP=wwGoldPrice();var b=el("button","btn gold small" + ((S.coins < GP ? " dis" : "")),"«Золотая» линия · <span class=\"coin-ico\"></span>" + GP);b.onclick=(_e)=>confirmBox("Открыть «Золотую» линию пропуска за " + GP + " монет? (только игровые монеты)",()=>{if(S.coins < GP){return;}S.coins-=GP;S.pass.gold=true;save();AU.chime();toast("«Золотая» линия открыта!");updCoins();renderPass();});h.appendChild(b);}else {h.appendChild(el("span","","<b style=\"color:#ffd24a\">★ «Золотая» линия открыта</b>"));}
if(jt(passClaimable())){var b=el("button","btn small","Забрать всё");b.onclick=(_e)=>{var got=new List<object>();for(int t=1;t <= passTier();t++){var r=claimPass(t,false);if(jt(r)){got.Add(r);}r=claimPass(t,true);if(jt(r)){got.Add(r);}}AU.chime();rewardPopup("ПРОПУСК","Награды за уровни",mergeRw(got));renderPass();};h.appendChild(b);}
var tr=S_("passTrack");
var sl=tr.scrollLeft;
tr.innerHTML="";
for(int t=1;t <= PASS_TIERS;t++){var col=el("div","ptier" + (((t == tier + 1 || (t == tier && tier == PASS_TIERS)) ? " cur" : "")));col.appendChild(el("div","tn",t));foreach(var gold in new[]{false,true}){var r=(jt(gold) ? passGold(t) : passFree(t));var got=((jt(gold) ? S.pass.cg : S.pass.cf)).Contains(t);var ok=jand((!jt(got) && t <= tier),jor(!jt(gold),S.pass.gold));var c=el("div","pcell" + ((jt(gold) ? " gold" : "")) + ((jt(got) ? " got" : "")) + ((jt(ok) ? " ok" : "")) + (((jt(gold) && !jt(S.pass.gold)) ? " lk" : "")));var cv=mkCv(64);if(jt(r.fr)){regAnim(cv,(tt)=>drawRewardIcon(cv,r,tt));}else {drawRewardIcon(cv,r,0);}c.appendChild(cv);c.appendChild(el("span","",esc((jt(r.c) ? r.c + " монет" : jrep(rewardLabel(r),new JRegex(@"^Скин ",""),"")))));c.onclick=(_e)=>{if(jt(ok)){var rr=claimPass(t,gold);if(jt(rr)){rewardPopup("ПРОПУСК · УРОВЕНЬ " + t,(jt(gold) ? "«Золотая» линия" : "Бесплатная линия"),new float[]{rr});renderPass();}}else {if(!jt(got)){toast(((jt(gold) && !jt(S.pass.gold)) ? "Нужна «Золотая» линия" : "Нужен " + t + " уровень пропуска"),1300);}}};col.appendChild(c);}tr.appendChild(col);}
if((si.i == 0 && !jt(animeOn()))){tr.appendChild(teaserCard());}
tr.scrollLeft=(jt(scroll) ? Mathf.Max(0,(tier - 2) * 84) : sl);
var q=S_("passQuests");
q.innerHTML="";
foreach(var qq in S.quests.list){var d=QMAP[qq.id];if(!jt(d)){continue;}var done=qq.prog >= d.n;var e=el("div","quest","<b>" + esc(d.t) + "</b><div class=\"bar\"><i style=\"width:" + jround((float)qq.prog / d.n * 100) + "%\"></i></div>" + qq.prog + "/" + d.n + " · +" + QUEST_RW.px + " XP пропуска, +" + QUEST_RW.c + " монет ");if(jt(qq.claimed)){e.appendChild(el("span","","<b style=\"color:#7fff9a\">✓ получено</b>"));}else {if(jt(done)){var b=el("button","btn small","Забрать");b.onclick=(_e)=>{qq.claimed=true;S.stats.questsDone++;grant(new JO{{"c",QUEST_RW.c}});addPassXP(QUEST_RW.px);save();AU.chime();rewardPopup("ЗАДАНИЕ ВЫПОЛНЕНО",d.t,new[]{new JO{{"c",QUEST_RW.c}}});toast("+" + QUEST_RW.px + " XP пропуска");var na=checkAch();if(jt(jlen(na))){save();toast("Достижение: " + string.Join(", ",na.SelectL((a)=>a.name)),2200);}renderPass();};e.appendChild(b);}}q.appendChild(e);}
q.appendChild(el("div","quest","<b>Новые задания</b><br>каждый день в 00:00. " + ((si.i == 0 ? "Первый сезон идёт до 17 октября, 16:00 МСК, следующие — по 30 дней" : "Сезон длится 30 дней")) + "; награды прошлых сезонов остаются у тебя; «Золотая» линия — только за монеты из игры, никаких покупок за деньги."));
        }
        // [m_screens.js]
        public static Ent mergeRw__0(float list)
        {
float c=0;float p=0;
var o=new List<object>();
foreach(var r in list){if((jt(r.c) && jlen(Obj_keys(r)) == 1)){c+=r.c;}else {if((jt(r.p) && jlen(Obj_keys(r)) == 1)){p+=r.p;}else {o.Add(r);}}}
if(jt(c)){o.Unshift(new JO{{"c",c}});}
if(jt(p)){o.Unshift(new JO{{"p",p}});}
return o;
        }
        // [m_screens.js]
        public static void openAch()
        {
checkAch();
save();
setMode("ach");
renderAch();
        }
        // [m_screens.js]
        public static void renderAch()
        {
var L=S_("achList");
L.innerHTML="";
(S_("achCount")).textContent="Выполнено " + jlen(S.ach.done) + " из " + jlen(ACH);
foreach(var a in ACH){var done=S.ach.done.Contains(a.id);var cl=S.ach.claimed.Contains(a.id);var v=Mathf.Min(a.goal,a.v());var d=el("div","ach" + ((jt(done) ? " done" : "")) + ((jt(cl) ? " claimed" : "")));var r0=jor(jor(a.rw.Find1((r)=>r.bd),a.rw.Find1((r)=>r.fr)),a.rw[0]);var c=mkCv(64);if((jt(r0.bd) || jt(r0.fr))){regAnim(c,(t)=>drawRewardIcon(c,r0,t));}else {drawRewardIcon(c,r0,0);}d.appendChild(c);var tx=el("div","","<b>" + esc(a.name) + "</b><br>" + esc(a.desc) + "<div class=\"bar\"><i style=\"width:" + jround((float)v / a.goal * 100) + "%\"></i></div>" + ((a.goal > 1 ? v + "/" + a.goal + " · " : "")) + "<span style=\"color:#ffcf8a\">" + string.Join(", ",a.rw.SelectL((r)=>esc(rewardLabel(r)))) + "</span>");tx.style.flex="1";d.appendChild(tx);if((jt(done) && !jt(cl))){var b=el("button","btn gold","Забрать");b.onclick=(_e)=>{var got=claimAch(a.id);if(jt(got)){AU.chime();rewardPopup("ДОСТИЖЕНИЕ","«" + a.name + "»",a.rw);renderAch();}};d.appendChild(b);}else {if(jt(cl)){d.appendChild(el("span","","<b style=\"color:#7fff9a\">✓</b>"));}}L.appendChild(d);}
        }
        // [m_screens.js]
        public static void openHallo()
        {
setMode("hallo");
renderHallo();
        }
        // [m_screens.js]
        public static void renderHallo()
        {
var cv=S_("halCv");
regAnim(cv,(t)=>{portrait(cv,"k","jasonk",new JO{{"jaw",0}});var c=cv.getContext("2d");jackO(c,cv.width * 0.16f,cv.height * 0.84f,cv.width * 0.1f,true);jackO(c,cv.width * 0.84f,cv.height * 0.86f,cv.width * 0.08f,true);});
var on=eventActive();
(S_("halText")).innerHTML=((jt(on) ? "<b style=\"color:#ffb050\">Событие идёт до 17 октября, 16:00 МСК.</b> Тыквы и купленное остаются навсегда. " : "<b style=\"color:#998\">Событие сейчас не проходит.</b> ")) + "Тёмный парк, рассвет через 2,5 минуты. Собирай светящиеся тыквы и не попадись <b>Джейсону</b>: он ходит медленно, но не устаёт и умеет появляться за спиной, когда на него не смотрят. Большие тыквы = 3.<div style=\"font-size:9.5px;color:#a08868;margin-top:3px\">Джейсон Вурхиз — персонаж фильмов Friday the 13th; все права принадлежат их правообладателям. Неофициальная бесплатная фан-игра.</div>";
((S_("halPlay")).classList).toggle("dis",!jt(on));
var g=S_("halGrid");
g.innerHTML="";
foreach(var o in EV_SHOP){var r=(jt(o.ch) ? new JO{{"ch",o.ch}} : (jt(o.sk) ? new JO{{"sk",o.sk}} : (jt(o.fr) ? new JO{{"fr",o.fr}} : (jt(o.bd) ? new JO{{"bd",o.bd}} : new JO{{"c",o.c}}))));var owned=jand(!jt(o.rep),hasReward(r));var d=el("div","it" + ((jt(owned) ? " on" : "")));d.appendChild(rewardCanvas(r,96));d.appendChild(el("div","nm",esc(jor(o.label,itemName(r)))));if(jt(owned)){d.appendChild(el("div","","<b style=\"color:#7fff9a\">Уже есть</b>"));}else {d.appendChild(el("div","pumps","<span class=\"pump-ico\"></span>" + o.pump));var b=el("button","btn hallo" + ((S.pumpkins < o.pump ? " dis" : "")),"Обменять");b.onclick=(_e)=>{if(S.pumpkins < o.pump){toast("Не хватает тыкв");return;}confirmBox("Обменять " + o.pump + " тыкв на «" + (jor(o.label,itemName(r))) + "»?",()=>{S.pumpkins-=o.pump;grant(r);if(jt(o.ch)){toast("Jason теперь в «Персонажах» — выбери его!",2400);}save();AU.chime();rewardPopup("ТЫКВЕННАЯ ЛАВКА","Обмен состоялся",new float[]{r});updPumps();renderHallo();});};d.appendChild(b);}g.appendChild(d);}
updPumps();
        }
        // [m_screens.js]
        public static string mastHTML__0(string id)
        {
var m=mastOf(id);
var need=mastNeed(m.lvl);
var nx=Mathf.Min(MAST_MAX,(Mathf.Floor(m.lvl / 10f) + 1) * 10);
return "<div class=\"mast\"><b style=\"color:#ffd24a\">Мастерство " + m.lvl + "/" + MAST_MAX + "</b>" + ((m.lvl < MAST_MAX ? " · " + m.xp + "/" + need + " XP" : " · МАКС")) + "<div class=\"xpbar\"><i style=\"width:" + ((m.lvl >= MAST_MAX ? 100 : jround((float)m.xp / need * 100))) + "%\"></i></div>" + "<span style=\"font-size:10.5px;color:#cba\">Награды: 25 монет за уровень, +150 на 5/15/25/35/45. Каждые 10 уровней — <b style=\"color:#ffd24a\">Мейнстоун</b> (всего 6): значок + 300 монет. Мейнстоун I дарит тематический скин персонажа, а каждый следующий улучшает его." + ((m.lvl < MAST_MAX ? " Следующий Мейнстоун " + ROMAN[(int)(nx / 10f)] + " на " + nx + " ур." : "")) + "</span><div class=\"skrow\" id=\"skRow\"></div></div>";
        }
        // [m_screens.js]
        public static void fillSkinRow__0(string id, string side)
        {
var row=S_("skRow");
if(!jt(row)){return;}
row.innerHTML="";
var list=(new string[]{""}).ConcatL((Obj_values(SKINS).WhereL((s)=>jand(s.ch == id,jor(jor(!jt(s.anime),animeOn()),S.own.skins.Contains(s.id))))).SelectL((s)=>s.id));
var cur=curSkin(id);
foreach(var sid in list){var own=jor(!jt(sid),S.own.skins.Contains(sid));var d=el("div","sk" + ((cur == sid ? " on" : "")) + ((jt(own) ? "" : " lk")));var c=mkCv(72);portrait(c,side,id,new JO{{"skin",jor(sid,null)},{"noTag",1}});d.appendChild(c);var sk=SKINS[sid];d.appendChild(el("div","",(jt(sid) ? esc(jrep(sk.name," · "," ")) : "Обычный")));d.onclick=(_e)=>{AU.click();if(!jt(own)){var how=(sk.src == "mast" ? "Мастерство " + sk.tier * 10 : (sk.src == "oldms" ? "Магазин → «Мейнстоуны», " + sk.price + " монет" + ((jt(v401OldMsUnlocked(sk.id)) ? "" : " (нужен мейнстоун " + sk.tier + ")")) : (sk.src == "shop" ? "Магазин, " + sk.price + " монет" : (sk.src == "pass" ? "Пропуск" : (sk.src == "event" ? "Тыквенная лавка, " + sk.pump + " тыкв" : "")))));toast("«" + sk.name + "» — " + how,1800);return;}S.skin[id]=sid;save();renderColl();};row.appendChild(d);}
        }
        // [m_screens.js]
        public static O_progressRound_r progressRound(float o)
        {
var st=G.stats;var role=G.role;var you=G.you;var ch=you.ch;var cid=(jor(ch.@base,ch)).id;
var L=new List<object>();var pops=new List<object>();
var xp=50 + ((jt(o.win) ? 50 : 0));
if(role == "s"){xp+=st.gens * 12 + st.rescues * 30 + st.revives * 20 + st.stuns * 8 + (G.mgCount.wires + G.mgCount.arcade + (jor(G.mgCount.mbox,0))) * 4 + G.notesFound * 10 + G.pk * 2 + ((you.state == "escaped" ? 20 : 0));}else {xp+=st.hits * 4 + st.downs * 8 + st.elims * 12;}
xp=Mathf.Min(300 + ((role == "s" ? st.rescues * 30 + st.revives * 20 : 0)),xp);
if(jt(G.ranked)){xp=jround(xp * 1.2f);}
if(jt(G.surrender)){xp=jround(xp * 0.2f);}
var lv=addPlayerXP(xp);
L.Add("Опыт: <b style=\"color:#9fe8ff\">+" + xp + "</b> (уровень " + S.prof.lvl + ")");
if(jt(jlen(lv))){pops.Add(new JO{{"title","НОВЫЙ УРОВЕНЬ " + (lv[(int)(jlen(lv) - 1)]).lvl},{"sub","Уровень игрока"},{"items",mergeRw((new List<object>()).ConcatL(/*...*/lv.SelectL((u)=>lvlRewards(u.lvl))))}});}
var mx=jround(xp * 0.8f);
var ml=addMastXP(cid,mx);
var m=mastOf(cid);
L.Add("Мастерство " + esc((jor(HMAP[cid],KMAP[cid])).name) + ": +" + mx + " → " + m.lvl + "/" + MAST_MAX);
var cn=(jor(HMAP[cid],KMAP[cid])).name;
var plain=ml.WhereL((u)=>!jt(u.ms));
if(jt(jlen(plain))){pops.Add(new JO{{"title","МАСТЕРСТВО " + (plain[(int)(jlen(plain) - 1)]).lvl},{"sub",cn},{"items",mergeRw((new List<object>()).ConcatL(/*...*/plain.SelectL((u)=>mastRewards(cid,u.lvl))))}});}
foreach(var u in ml.WhereL((u)=>u.ms)){pops.Add(new JO{{"title","МЕЙНСТОУН " + ROMAN[(int)u.tier] + "!"},{"sub",cn + " · эксклюзивный скин и значок"},{"items",(mastRewards(cid,u.lvl)).ConcatL(new[]{new JO{{"ti","main"}}})}});}
checkSeason();
var pt=addPassXP(xp);
L.Add("Пропуск: +" + xp + " XP" + ((jt(pt) ? " · <b style=\"color:#ffcf4a\">новых уровней: " + pt + "</b>" : "")) + " (" + passTier() + "/50)");
checkQuests();
var qd=questProgress(new JO{{"rounds",1},{"gens",st.gens},{"esc",((you.state == "escaped" && role == "s") ? 1 : 0)},{"hits",st.hits},{"rescues",st.rescues + st.revives},{"pump",G.pk},{"park",(G.map == "park" ? 1 : 0)},{"brace",Mathf.Floor(st.braceT)},{"stuns",st.stuns},{"elims",st.elims},{"notes",G.notesFound},{"ranked",(jt(G.ranked) ? 1 : 0)},{"duo",(jt(G.duo) ? 1 : 0)},{"traps",jor(st.traps,0)}});
if(jt(jlen(qd))){L.Add("Задания выполнены: " + string.Join(", ",qd.SelectL(esc)) + " — забери награду в «Пропуске»");}
if(jt(G.ranked)){var before=rankOf(S.rank.rp);var bestBefore=rankOf(S.rank.best).ri;var ri=before.ri;float d=0;if(role == "s"){d=(you.state == "escaped" ? 18 : (o.esc >= (jor(o.TE,2)) ? 6 : -12 - ri * 2));d+=Mathf.Min(12,st.gens * 2 + (st.rescues + st.revives) * 3 + st.stuns * 2);}else {d=(o.dead >= (jor(o.WD,3)) ? 20 : (o.dead == (jor(o.DD,2)) ? 4 : -12 - ri * 2));d+=Mathf.Min(12,st.downs * 2 + st.elims * 2);}if(jt(G.surrender)){d=-20;}if((jt(G.lanHostForfeit) && !jt(G.surrender))){d=18;}S.rank.rp=Mathf.Max(0,S.rank.rp + d);S.rank.games++;if(jt(o.win)){S.rank.wins++;}S.rank.best=Mathf.Max(S.rank.best,S.rank.rp);S.stats.rkRounds++;if(jt(o.win)){S.stats.rkWins++;}var after=rankOf(S.rank.rp);G.rpDelta=d;G.rankBefore=before;G.rankAfter=after;L.Add("Рейтинг: <b style=\"color:" + ((d >= 0 ? "#7fff9a" : "#ff6a7a")) + "\">" + ((d >= 0 ? "+" : "")) + d + " RP</b> → <b style=\"color:" + RANKS[(int)after.ri].col + "\">" + after.full + "</b> (" + S.rank.rp + " RP)" + (((after.ri > before.ri || (after.ri == before.ri && after.tier > before.tier)) ? " · ПОВЫШЕНИЕ!" : ((after.ri < before.ri || (after.ri == before.ri && after.tier < before.tier)) ? " · понижение" : ""))));for(var r=bestBefore + 1;r <= after.ri;r++){var rw=rankRewards(r);jeach(rw,grant);pops.Add(new JO{{"title","НОВЫЙ РАНГ: " + RANKS[r].name.ToUpper()},{"sub","Награда за ранг (один раз)"},{"items",rw}});}}
var na=checkAch();
if(jt(jlen(na))){L.Add("<b style=\"color:#ffcf4a\">Достижения: " + string.Join(", ",na.SelectL((a)=>esc(a.name))) + "</b> — забери в «Достижениях»");}
save();
return new O_progressRound_r{lines=L,pops=pops};
        }
        public static void __init_m_screens_js()
        {
            try{(S_("rwOk")).addEventListener("click",()=>{AU.click();nextRw();refreshScreen();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("menuChip")).addEventListener("click",()=>{AU.init();AU.click();openProfile();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new string[]{"ptFrames","frames"},new string[]{"ptBadges","badges"},new string[]{"ptTitles","titles"},new string[]{"ptStats","stats"}},(_p0)=>{var (id,k)=_p0;(S_(id)).addEventListener("click",()=>{profTab=k;AU.click();renderProfile();});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("profBack")).addEventListener("click",()=>{if(jt(S_("profName"))){(S_("profName")).blur();}setMode("menu");});}catch(Exception _ex){Debug.LogException(_ex);}
            try{jeach(new[]{new string[]{"stDaily","daily"},new string[]{"stSkins","skins"},new string[]{"stFrames","frames"},new string[]{"stChars","chars"}},(_p0)=>{var (id,k)=_p0;(S_(id)).addEventListener("click",()=>{shopTab=k;AU.click();renderShop();});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("shopBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("passBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("achBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("halPlay")).addEventListener("click",()=>{if(!jt(eventActive())){return;}AU.init();startNight("s",new JO{{"ev",true}});});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("halBack")).addEventListener("click",()=>setMode("menu"));}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
