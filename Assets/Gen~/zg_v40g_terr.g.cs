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
        // [zg_v40g_terr.js]
        public static O_TR TR=new O_TR{W=10,H=7,BED_MAX=6,BED_PRICE=new List<float>{0,0,120,200,300,450},SELL=new O_SELL{pump=12,berry=5,sun=20}};
        // [zg_v40g_terr.js]
        public static Dictionary<string,O_CROPS_e> CROPS=new Dictionary<string,O_CROPS_e>{{"berry",new O_CROPS_e{name="Светоягода",grow=10 * 60,col="#ff6aa0",seeds=1}},{"pump",new O_CROPS_e{name="Звёздная тыква",grow=30 * 60,col="#ffb040",seeds=2}},{"sun",new O_CROPS_e{name="Лунный подсолнух",grow=60 * 60,col="#ffe060",seeds=3}}};
        // [zg_v40g_terr.js]
        public static Dictionary<string,O_DECOR_e> DECOR=new Dictionary<string,O_DECOR_e>{{"bench",new O_DECOR_e{name="Скамейка",pts=1,c=60}},{"lamp",new O_DECOR_e{name="Фонарь",pts=1,c=60}},{"flowers",new O_DECOR_e{name="Клумба",pts=2,sd=6}},{"kiosk",new O_DECOR_e{name="Киоск с мороженым",pts=3,c=250}},{"statue",new O_DECOR_e{name="Статуя кролика",pts=3,c=300}},{"fountain",new O_DECOR_e{name="Фонтан",pts=4,c=350}},{"carousel",new O_DECOR_e{name="Карусель",pts=6,c=600}},{"wheel",new O_DECOR_e{name="Колесо обозрения",pts=8,c=900}}};
        // [zg_v40g_terr.js]
        public static float nowS()
        {
return Mathf.Floor(((typeof_(wwNow) == "function" ? wwNow() : JDate.now())) / 1000f);
        }
        // [zg_v40g_terr.js]
        public static List<O_beds_e> terrBeds()
        {
var T=v40T();
if(jlen(T.beds) < 2){while(jlen(T.beds) < 2){T.beds.Add(new O_beds_e{x=1 + jlen(T.beds) * 2,y=5,crop=null,at=0});}}
T.beds=jslice(T.beds.WhereL((b)=>((((jt(isObj(b)) && b.x >= 0) && b.x < TR.W) && b.y >= 0) && b.y < TR.H)),0,TR.BED_MAX);
return T.beds;
        }
        // [zg_v40g_terr.js]
        public static List<O_items_e> terrItems()
        {
var T=v40T();
T.items=T.items.WhereL((o)=>(((((jt(isObj(o)) && jt(DECOR[o.id])) && o.x >= 0) && o.x < TR.W) && o.y >= 0) && o.y < TR.H));
return T.items;
        }
        // [zg_v40g_terr.js]
        public static float terrScore()
        {
var T=v40T();
float s=0;
foreach(var o in terrItems()){s+=DECOR[o.id].pts;}
s+=jlen(terrBeds());
s+=Mathf.Min(10,Mathf.Floor((((int)(T.harv))) / 5f));
return s;
        }
        // [zg_v40g_terr.js]
        public static float parkRating()
        {
return Mathf.Min(10,Mathf.Floor(terrScore() / 6f));
        }
        // [zg_v40g_terr.js]
        public static void terrCheck()
        {
var T=v40T();
var r=parkRating();
T.bestR=Mathf.Max(((int)(T.bestR)),r);
var got=new List<object>();
if((r >= 10 && !jt(T.r10))){T.r10=JDate.now();if(!jt(S.unl.h.Contains("arthur"))){S.unl.h.Add("arthur");}got.Add(new JO{{"ch","arthur"}});foreach(var x in new[]{new JO{{"fr","f_bestpark"}},new JO{{"bd","b_bestpark"}},new JO{{"ti","builder"}}}){if(!jt(hasReward(x))){grant(x);got.Add(x);}}rewardPopup("ЛУЧШИЙ ПАРК!","Рейтинг парка 10. Артур Винслоу возвращается в свой парк.",got);}
if(((((int)(T.sold))) >= 20 && !jt(S.own.banners.Contains("bn4_garden")))){S.own.banners.Add("bn4_garden");toast("Баннер «Звёздная грядка» — за 20 проданных урожаев",2000);}
if((jt(T.starPump) && !jt(S.own.frames.Contains("f_garden")))){S.own.frames.Add("f_garden");toast("Рамка «Звёздная грядка» — первая звёздная тыква!",2000);}
save();
        }
        // [zg_v40g_terr.js]
        public static float terrAt(float x, float y)
        {
return jor(jor(terrItems().Find1((o)=>(o.x == x && o.y == y)),terrBeds().Find1((b)=>(b.x == x && b.y == y))),null);
        }
        // [zg_v40g_terr.js]
        public static string TSEL="";
        // [zg_v40g_terr.js]
        public static object TCV=null;
        // [zg_v40g_terr.js]
        public static void openTerr()
        {
if(!jt(S_("terr"))){var d=document.createElement("div");d.id="terr";d.className="screen hidden";d.innerHTML="<div class=\"panel\" style=\"max-width:980px\"><div class=\"row\"><h2>ТЕРРИТОРИЯ</h2><div class=\"sp\"></div><div class=\"coins\"><span class=\"coin-ico\"></span><span class=\"cval\">0</span></div><button class=\"btn alt small\" id=\"terrBack\">Назад</button></div>" + "<div id=\"terrInfo\" style=\"font-size:12px;color:#cfe8d0;margin:2px 0 6px\"></div><div style=\"display:flex;gap:10px;flex-wrap:wrap\"><canvas id=\"terrCv\" width=\"600\" height=\"420\" style=\"max-width:100%;border-radius:10px;touch-action:manipulation;flex:1 1 380px;min-width:0\"></canvas><div id=\"terrSide\" style=\"flex:1 1 220px;font-size:12px;display:flex;flex-direction:column;gap:5px;max-height:420px;overflow:auto\"></div></div></div>";document.body.appendChild(d);SCREENS.Add("terr");(S_("terrBack")).addEventListener("click",()=>{AU.click();setMode("menu");});var s=document.createElement("span");s.className="prl";s.innerHTML="<span class=\"prl-ico\"></span><span class=\"prlval\">0</span>";d.querySelector(".coins").appendChild(s);(S_("terrCv")).addEventListener("pointerdown",(e)=>{var r=e.target.getBoundingClientRect();var x=Mathf.Floor(((float)(e.clientX - r.left)) / r.width * TR.W);var y=Mathf.Floor(((float)(e.clientY - r.top)) / r.height * TR.H);terrTap(x,y);});regAnim(S_("terrCv"),(t)=>drawTerr(S_("terrCv"),t));}
setMode("terr");
terrBeds();
terrCheck();
renderTerr();
var T=v40T();
if(!jt(T.tut.hi)){T.tut.hi=1;save();toast("Это твоя территория: сажай звёздные семена на грядках, ставь украшения и подними рейтинг парка до 10",4200);}
        }
        // [zg_v40g_terr.js]
        public static void renderTerr()
        {
var T=v40T();
updCoins();
var r=parkRating();
var sc=terrScore();
(S_("terrInfo")).innerHTML="Рейтинг парка: <b style=\"color:#ffd24a\">" + r + "/10</b> (" + sc + " очков, ещё " + Mathf.Max(0,(r + 1) * 6 - sc) + " до следующего) · звёздные семена: <b>" + T.seeds + "</b> · урожай собран: " + (((int)(T.harv))) + ((r < 10 ? " · <span style=\"color:#9fe8ff\">на 10 откроется Артур Винслоу</span>" : " · <span style=\"color:#7fff9a\">Лучший парк!</span>"));
var side=S_("terrSide");
side.innerHTML="";
void H(float t){var h=document.createElement("div");h.style.cssText="color:#9fe8ff;font-weight:bold;margin-top:4px";h.textContent=t;side.appendChild(h);}
El btn(string label,float on,float fn,float dis){var b=document.createElement("button");b.className="btn small" + ((jt(on) ? " gold" : " alt")) + ((jt(dis) ? " dis" : ""));b.style.textAlign="left";b.innerHTML=label;b.onclick=(_e)=>{AU.click();fn();};side.appendChild(b);return b;}
H("Посадить (тап по пустой грядке)");
foreach(var (id,C) in Obj_entries(CROPS)){btn(C.name + " · " + C.seeds + " сем. · " + jround(C.grow / 60f) + " мин",TSEL == "crop:" + id,()=>{TSEL=(TSEL == "crop:" + id ? "" : "crop:" + id);renderTerr();},T.seeds < C.seeds);}
H("Украшения (тап по клетке; тап по украшению — убрать в запас)");
foreach(var (id,D) in Obj_entries(DECOR)){var have=((int)(T.inv[id]));btn(D.name + " · +" + D.pts + ((jt(have) ? " · в запасе " + have : " · " + ((jt(D.c) ? "<span class=\"coin-ico\"></span>" + D.c : D.sd + " сем.")))),TSEL == "dec:" + id,()=>{TSEL=(TSEL == "dec:" + id ? "" : "dec:" + id);renderTerr();});}
var nb=jlen(terrBeds());
if(nb < TR.BED_MAX){btn("Новая грядка · <span class=\"coin-ico\"></span>" + TR.BED_PRICE[nb],TSEL == "bed",()=>{TSEL=(TSEL == "bed" ? "" : "bed");renderTerr();},S.coins < TR.BED_PRICE[nb]);}
var crops=Obj_entries(T.crops).WhereL((_p0)=>{var (k,v)=_p0;return v > 0;});
H("Амбар");
if(!jt(jlen(crops))){var d=document.createElement("div");d.style.color="#9ab";d.textContent="Пусто — собери урожай с грядок.";side.appendChild(d);}
foreach(var (k,v) in crops){if(jt(CROPS[k])){btn(CROPS[k].name + " ×" + v + " · продать по " + TR.SELL[k],false,()=>{T.crops[k]--;S.coins+=TR.SELL[k];T.sold=(((int)(T.sold))) + 1;save();terrCheck();renderTerr();});}}
        }
        // [zg_v40g_terr.js]
        public static void terrTap(float x, float y)
        {
if((((x < 0 || y < 0) || x >= TR.W) || y >= TR.H)){return;}
var T=v40T();
var o=terrAt(x,y);
if((jt(o) && o.crop != null)){var b=o;if(jt(b.crop)){var C=CROPS[b.crop];var left=b.at + C.grow - nowS();if(left > 0){toast(C.name + ": ещё " + Mathf.Ceil(left / 60f) + " мин",1000);return;}T.crops[b.crop]=(((int)(T.crops[b.crop]))) + 1;T.harv=(((int)(T.harv))) + 1;if(b.crop == "pump"){T.starPump=1;}toast("Собрано: " + C.name,900);AU.chime();b.crop=null;b.at=0;save();terrCheck();renderTerr();return;}if(jt(TSEL.StartsWith("crop:"))){var id=jslice(TSEL,5);var C=CROPS[id];if(T.seeds < C.seeds){toast("Не хватает звёздных семян",1100);return;}T.seeds-=C.seeds;b.crop=id;b.at=nowS();save();AU.click();renderTerr();return;}toast("Выбери, что посадить",900);return;}
if(jt(o)){T.items=T.items.WhereL((q)=>q != o);T.inv[o.id]=(((int)(T.inv[o.id]))) + 1;save();renderTerr();return;}
if(TSEL == "bed"){var nb=jlen(terrBeds());var p=TR.BED_PRICE[nb];if(nb >= TR.BED_MAX){return;}if(S.coins < p){toast("Не хватает монет");return;}S.coins-=p;T.beds.Add(new O_beds_e{x=x,y=y,crop=null,at=0});save();TSEL="";terrCheck();renderTerr();return;}
if(jt(TSEL.StartsWith("dec:"))){var id=jslice(TSEL,4);var D=DECOR[id];if((((int)(T.inv[id]))) > 0){T.inv[id]--;}else {if(jt(D.c)){if(S.coins < D.c){toast("Не хватает монет");return;}S.coins-=D.c;}else {if(T.seeds < D.sd){toast("Не хватает звёздных семян");return;}T.seeds-=D.sd;}}T.items.Add(new Item{id=id,x=x,y=y});save();AU.chime();terrCheck();renderTerr();return;}
        }
        // [zg_v40g_terr.js]
        public static void drawTerr(El cv, float t)
        {
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;var cw=(float)w / TR.W;var ch=(float)h / TR.H;
var T=v40T();
var g=c.createLinearGradient(0,0,0,h);
g.addColorStop(0,"#1c3a24");
g.addColorStop(1,"#0e2214");
c.fillCol=g;
c.fillRect(0,0,w,h);
for(int y=0;y < TR.H;y++){for(int x=0;x < TR.W;x++){c.fillCol=(jt((x + y) % 2) ? "rgba(255,255,255,.025)" : "rgba(0,0,0,.05)");c.fillRect(x * cw,y * ch,cw,ch);}}
c.fillCol="#4a3a2a";
c.fillRect(0,h * 0.42f,w,ch * 0.35f);
c.fillCol="rgba(255,230,180,.08)";
for(int i=0;i < 20;i++){c.fillRect(i * 37 % w,h * 0.44f + i % 3 * 6,6,2);}
var fl=0.85f + 0.15f * Mathf.Sin(t * 2);
c.fillCol="rgba(255,220,140," + 0.05f * fl + ")";
c.beginPath();
c.arc(w * 0.5f,h * 0.2f,w * 0.4f,0,TAU);
c.fill();
foreach(var b in terrBeds()){var X=b.x * cw;var Y=b.y * ch;c.fillCol="#3a2414";c.fillRect(X + 3,Y + 5,cw - 6,ch - 10);c.fillCol="#5a3a20";for(int i=0;i < 3;i++){c.fillRect(X + 6,Y + 10 + i * (ch - 20) / 3f,cw - 12,3);}if(jt(b.crop)){var C=CROPS[b.crop];var p=clamp(((float)(nowS() - b.at)) / C.grow,0,1);var cx=X + cw / 2f;var cy=Y + ch * 0.62f;c.strokeCol="#4ac86a";c.lineWidth=2;c.beginPath();c.moveTo(cx,cy);c.lineTo(cx,cy - ch * 0.15f - p * ch * 0.25f);c.stroke();c.fillCol="#4ac86a";c.beginPath();c.ellipse(cx - 6,cy - ch * 0.15f,6,3,-0.5f,0,TAU);c.ellipse(cx + 6,cy - ch * 0.2f,6,3,0.5f,0,TAU);c.fill();if(p >= 1){c.fillCol=C.col;c.beginPath();c.arc(cx,cy - ch * 0.42f + Mathf.Sin(t * 3) * 1.5f,ch * 0.13f,0,TAU);c.fill();c.fillCol="#fff6c0";star(c,cx + ch * 0.12f,cy - ch * 0.55f,4 + Mathf.Sin(t * 5) * 1.5f);}else {c.fillCol="rgba(0,0,0,.5)";c.fillRect(X + 6,Y + ch - 12,cw - 12,5);c.fillCol=C.col;c.fillRect(X + 6,Y + ch - 12,(cw - 12) * p,5);}}else {c.fillCol="rgba(255,240,200,.3)";c.font="bold 11px sans-serif";c.textAlign="center";c.fillText("грядка",X + cw / 2f,Y + ch / 2f + 4);}}
foreach(var o in terrItems()){drawDecor(c,o.id,o.x * cw + cw / 2f,o.y * ch + ch / 2f,Mathf.Min(cw,ch),t);}
var n=1 + parkRating();
for(int i=0;i < n;i++){var p=(t * 0.03f * (1 + i % 3 * 0.3f) + i * 0.137f) % 1;var x=((jt(i % 2) ? p : 1 - p)) * w;var y=h * 0.5f + i * 13 % 3 * 7;c.fillCol=(new string[]{"#e8c8a0","#c8a080","#a07850"})[(int)(i % 3)];c.beginPath();c.arc(x,y - 8,3.5f,0,TAU);c.fill();c.fillCol=(new string[]{"#3a6ad8","#d84a6a","#4ac86a","#e8b84a"})[(int)(i % 4)];c.fillRect(x - 3.5f,y - 4,7,9);}
if(jt(TSEL)){c.fillCol="rgba(127,232,255,.9)";c.font="bold 12px sans-serif";c.textAlign="left";c.fillText("Выбрано: " + ((TSEL == "bed" ? "новая грядка" : (jt(TSEL.StartsWith("crop:")) ? (CROPS[(int)(jslice(TSEL,5))]).name : (DECOR[(int)(jslice(TSEL,4))]).name))) + " — тапни клетку",8,h - 8);}
        }
        // [zg_v40g_terr.js]
        public static void drawDecor(Cv c, string id, float x, float y, float s, float t)
        {
c.save();
c.translate(x,y);
var k=s / 60f;
c.scaleBy(k,k);
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(0,18,20,6,0,0,TAU);
c.fill();
if(id == "bench"){c.fillCol="#7a4a24";c.fillRect(-20,-2,40,7);c.fillRect(-20,-12,40,5);c.fillCol="#2a2a2a";c.fillRect(-18,5,4,12);c.fillRect(14,5,4,12);}else {if(id == "lamp"){c.fillCol="#2a2e36";c.fillRect(-2,-24,4,42);c.fillCol="rgba(255,220,140," + (0.75f + 0.25f * Mathf.Sin(t * 3)) + ")";c.beginPath();c.arc(0,-26,6,0,TAU);c.fill();c.fillCol="rgba(255,220,140,.12)";c.beginPath();c.arc(0,-20,22,0,TAU);c.fill();}else {if(id == "flowers"){c.fillCol="#3a2414";c.beginPath();c.ellipse(0,10,20,8,0,0,TAU);c.fill();for(int i=0;i < 7;i++){var a=i * 0.9f;c.fillCol=(new string[]{"#ff6aa0","#ffe060","#a080ff","#ff9040"})[(int)(i % 4)];c.beginPath();c.arc(Mathf.Cos(a) * 12,6 + Mathf.Sin(a) * 4 - Mathf.Abs(Mathf.Sin(t * 2 + i)) * 2,4,0,TAU);c.fill();}}else {if(id == "kiosk"){c.fillCol="#e8e0d0";c.fillRect(-16,-10,32,26);c.fillCol="#ff6aa0";for(int i=0;i < 4;i++){c.fillRect(-18 + i * 9,-20,9,10);}c.fillCol="#3a2a2a";c.fillRect(-10,-4,20,10);c.fillCol="#ffe0a0";c.beginPath();c.arc(0,-26,5,0,TAU);c.fill();}else {if(id == "statue"){c.fillCol="#8a8a90";c.fillRect(-12,4,24,14);c.fillCol="#b0b0b8";c.beginPath();c.ellipse(0,-6,9,11,0,0,TAU);c.fill();c.beginPath();c.ellipse(-5,-24,3,9,-0.2f,0,TAU);c.ellipse(5,-24,3,9,0.2f,0,TAU);c.fill();}else {if(id == "fountain"){c.fillCol="#7a8a96";c.beginPath();c.ellipse(0,10,22,9,0,0,TAU);c.fill();c.fillCol="#3ab0e8";c.beginPath();c.ellipse(0,9,18,6,0,0,TAU);c.fill();c.fillCol="#9aa4b0";c.fillRect(-3,-14,6,22);for(int i=0;i < 6;i++){var p=(t * 1.5f + i / 6f) % 1;c.fillCol="rgba(180,240,255," + (1 - p) + ")";c.beginPath();c.arc(Mathf.Cos(i) * p * 16,-14 + p * p * 24 - p * 10,2,0,TAU);c.fill();}}else {if(id == "carousel"){c.fillCol="#d84a6a";c.beginPath();c.moveTo(-24,-10);c.lineTo(0,-28);c.lineTo(24,-10);c.closePath();c.fill();c.fillCol="#e8e0d0";c.fillRect(-22,-10,44,4);c.fillCol="#ffd24a";c.fillRect(-2,-6,4,22);for(int i=0;i < 4;i++){var a=t * 1.2f + i * TAU / 4f;c.fillCol=(new string[]{"#fff","#ffe0a0","#a0e0ff","#ffc0d0"})[i];c.beginPath();c.ellipse(Mathf.Cos(a) * 16,6 + Mathf.Sin(a) * 4,5,4,0,0,TAU);c.fill();}}else {if(id == "wheel"){c.strokeCol="#c8ccd4";c.lineWidth=2;c.beginPath();c.arc(0,-8,22,0,TAU);c.stroke();for(int i=0;i < 8;i++){var a=t * 0.5f + i * TAU / 8f;c.beginPath();c.moveTo(0,-8);c.lineTo(Mathf.Cos(a) * 22,-8 + Mathf.Sin(a) * 22);c.stroke();c.fillCol=(new string[]{"#ff6aa0","#ffe060","#7fd8ff","#7fff9a"})[(int)(i % 4)];c.fillRect(Mathf.Cos(a) * 22 - 3,-8 + Mathf.Sin(a) * 22,6,6);}c.strokeCol="#8a8e96";c.lineWidth=3;c.beginPath();c.moveTo(-12,18);c.lineTo(0,-8);c.lineTo(12,18);c.stroke();}}}}}}}}
c.restore();
        }
        public static void __init_zg_v40g_terr_js()
        {
            try{/*CALL*/()=>{var mb=document.querySelector("#menu .mbtns");if((!jt(mb) || jt(S_("mTerr")))){return;}var b=document.createElement("button");b.className="btn alt";b.id="mTerr";b.textContent="Территория";var @ref=S_("mColl");if((jt(@ref) && jt((@ref).nextSibling))){mb.insertBefore(b,(@ref).nextSibling);}else {mb.appendChild(b);}b.addEventListener("click",()=>{AU.init();AU.click();openTerr();});}();}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
