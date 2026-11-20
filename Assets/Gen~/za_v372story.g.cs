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
        // [za_v372story.js]
        public static O_SG SG=new O_SG{on=false,ch=-1,beat=0,bt=0,st=0,scene="",type=0,last=0,cv=null,c=null,w=0,h=0,dpr=1,parts=new List<object>{},from="menu",aud=null,ev=new O_ev{}};
        // [za_v372story.js]
        public static List<O_SG_CH_e> SG_CH=new List<O_SG_CH_e>{new O_SG_CH_e{id="night",t="Ночь 13 ноября",sub="Brunville, Огайо · 1993",beats=new List<O_beats_e>{new O_beats_e{s="storm",cap="Brunville, Огайо. 13 ноября 1993 года, 23:38."},new O_beats_e{s="storm",ev="strike",cap="Буря обрывает линию электропередачи. Над «Windup Wonderland» гаснет вывеска."},new O_beats_e{s="glitch",ev="glitch",cap="Аварийные генераторы перезагружают роботов в «режиме охраны». Список персонала стёрт."},new O_beats_e{s="glitch",cap="Для них каждый человек в здании теперь — нарушитель."},new O_beats_e{s="fire",ev="ignite",cap="Искра в щитовой. Через минуту горит главная сцена."},new O_beats_e{s="fire",ev="siren",cap="Над городом воют сирены. В огне всё ещё двигаются силуэты."},new O_beats_e{s="fire",ev="runner",cap="Из ворот выбегает один человек — ночной охранник. Больше не выбрался никто."},new O_beats_e{s="dawn",cap="Утром центр закрыли. Ворота заперли на цепь, дело замяли."},new O_beats_e{s="dawn",cap="«Windup Wonderland» больше не открылся."}}},new O_SG_CH_e{id="grave",t="Могила",sub="Кладбище Brunville",beats=new List<O_beats_e>{new O_beats_e{s="grave",cap="Кладбище Brunville. Осенний вечер."},new O_beats_e{s="grave",who="Артур Винслоу",k="w",txt="Знаешь, кто похоронен в этой могиле?"},new O_beats_e{s="grave",who="Сын Винслоу",k="s",txt="Нет, пап, а кто? Он был тебе дорог?"},new O_beats_e{s="grave",who="Артур Винслоу",k="w",txt="Ха. С чего ты взял?"},new O_beats_e{s="grave",who="Сын Винслоу",k="s",txt="Не знаю, просто я впервые вижу, что ты навещаешь чью-то могилу."},new O_beats_e{s="grave",who="Артур Винслоу",k="w",txt="Тут лежит... Эх... Пойдём, сын."},new O_beats_e{s="graveEnd",ev="leave",cap=""}}},new O_SG_CH_e{id="remains",t="Остатки прошлого",sub="Тизер · Сезон 3",beats=new List<O_beats_e>{new O_beats_e{s="ruins",cap="Пепелище. Там, где раньше была главная сцена."},new O_beats_e{s="ruins",ev="dig",cap="Под слоем пепла что-то лежит."},new O_beats_e{s="mask",ev="mask",cap="Мешковина почти не обгорела. Прорези-полумесяцы. Рот зашит и заперт на замок."},new O_beats_e{s="mask",ev="giggle",cap="Где-то в темноте кто-то тихо хихикнул."},new O_beats_e{s="mask",ev="jingle",cap="Из-под обломков — обрывок мелодии. Шкатулка заедает и замолкает."},new O_beats_e{s="card",ev="card",cap=""}}}};
        // [za_v372story.js]
        public static List<string> SG_LORE_P=new List<string>{"Кладбище Brunville, осенний вечер. Винслоу впервые приводит сына к старой могиле. Имя на камне стёрто дождями — не прочесть.","Артур Винслоу: «Знаешь, кто похоронен в этой могиле?»","Сын Винслоу: «Нет, пап, а кто? Он был тебе дорог?»","Артур Винслоу: «Ха. С чего ты взял?»","Сын Винслоу: «Не знаю, просто я впервые вижу, что ты навещаешь чью-то могилу.»","Артур Винслоу: «Тут лежит... Эх... Пойдём, сын.»"};
        // [za_v372story.js]
        public static O_sg sgData()
        {
if((!jt(S.sg) || typeof_(S.sg) != "object")){S.sg=new O_sg{seen=new List<object>(),rw=0};}
if(!jt((S.sg.seen is System.Collections.IList))){S.sg.seen=new List<object>();}
return S.sg;
        }
        // [za_v372story.js]
        public static float sgOpenIdx__0()
        {
var d=sgData();
float n=1;
while((n < jlen(SG_CH) && jt(d.seen.Contains((SG_CH[(int)(n - 1)]).id)))){n++;}
return n;
        }
        // [za_v372story.js]
        public static bool sgNew()
        {
var d=sgData();var n=sgOpenIdx();
for(int i=0;i < n;i++){if(!jt(d.seen.Contains(SG_CH[i].id))){return true;}}
return false;
        }
        // [za_v372story.js]
        public static void sgDot()
        {
var e=S_("sgDot");
if(jt(e)){e.classList.toggle("hidden",!jt(sgNew()));}
        }
        // [za_v372story.js]
        public static void sgOpen(float from)
        {
AU.init();
SG.from=jor(jor(from,mode),"menu");
jeach(SCREENS,(s)=>((S_(s)).classList).add("hidden"));
mode="sg";
((S_("sgPop")).classList).remove("hidden");
((S_("sgSel")).classList).remove("hidden");
((S_("sgPlay")).classList).add("hidden");
sgRenderSel();
        }
        // [za_v372story.js]
        public static void sgRenderSel__0()
        {
var d=sgData();var n=sgOpenIdx();var L=S_("sgList");
L.innerHTML="";
jeach(SG_CH,(ch,i)=>{var open=i < n;var seen=d.seen.Contains(ch.id);var b=document.createElement("div");b.className="sgCard" + ((jt(open) ? "" : " lk")) + ((jt(seen) ? " seen" : ""));var cv=document.createElement("canvas");cv.width=232;cv.height=110;b.appendChild(cv);var tx=document.createElement("div");tx.className="sgTx";tx.innerHTML="<b>Глава " + (i + 1) + ". " + ((jt(open) ? ch.t : "???")) + "</b><span>" + ((jt(open) ? ch.sub : "Откроется после главы " + i)) + "</span><em>" + ((jt(seen) ? "✔ Просмотрено · тап — смотреть снова" : (jt(open) ? "▶ Смотреть" : "🔒 Закрыто"))) + "</em>";b.appendChild(tx);b.onclick=(_e)=>{if(!jt(open)){AU.click();toast("Сначала посмотри главу " + i);return;}AU.click();sgPlay(i);};L.appendChild(b);try{sgThumb(cv,i,open);}catch(System.Exception e){console.error(e);}});
(S_("sgRw")).textContent=(jt(d.rw) ? "Награда за первый просмотр всех глав получена." : "Посмотри все главы целиком, без пропуска, — получишь 50 монет.");
        }
        // [za_v372story.js]
        public static void sgThumb__0(El cv, float i, float open)
        {
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.fillCol="#050205";
c.fillRect(0,0,w,h);
if(!jt(open)){c.fillCol="#1a0e12";c.fillRect(0,0,w,h);c.fillCol="#5a3a40";c.font="bold 34px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("?",w / 2f,h / 2f);return;}
var sc=(new string[]{"fire","grave","ruins"})[i];
sgScene(c,w,h,sc,(i == 0 ? 6 : (i == 1 ? 2 : 3)),true);
        }
        // [za_v372story.js]
        public static void sgClose()
        {
sgStopAudio();
SG.on=false;
((S_("sgPop")).classList).add("hidden");
if(SG.from == "lobby"){openLobby();}else {goMenu();}
sgDot();
        }
        // [za_v372story.js]
        public static void sgPlay(float i)
        {
var ch=SG_CH[i];
SG.ch=i;
SG.beat=-1;
SG.st=0;
SG.on=true;
SG.parts=new List<object>{};
SG.ev=new O_ev{};
SG.scene="";
((S_("sgSel")).classList).add("hidden");
((S_("sgPlay")).classList).remove("hidden");
(S_("sgTitle")).textContent="Глава " + (i + 1) + " · " + ch.t;
sgResize();
sgStartAudio();
sgNext();
SG.last=now();
requestAnimationFrame(sgLoop);
        }
        // [za_v372story.js]
        public static void sgResize()
        {
var cv=S_("sgCv");
SG.dpr=Mathf.Min(jor(devicePixelRatio,1),2);
SG.w=innerWidth;
SG.h=innerHeight;
cv.width=jround(SG.w * SG.dpr);
cv.height=jround(SG.h * SG.dpr);
SG.c=cv.getContext("2d");
        }
        // [za_v372story.js]
        public static float sgBeat()
        {
var ch=SG_CH[SG.ch];
return (jt(ch) ? ch.beats[SG.beat] : null);
        }
        // [za_v372story.js]
        public static string sgText(O_beats_e b)
        {
return (jt(b) ? jor(jor(b.txt,b.cap),"") : "");
        }
        // [za_v372story.js]
        public static void sgNext()
        {
var ch=SG_CH[SG.ch];
if(!jt(ch)){return;}
SG.beat++;
if(SG.beat >= jlen(ch.beats)){sgFinish(false);return;}
var b=ch.beats[SG.beat];
if(b.s != SG.scene){SG.scene=b.s;SG.st=0;SG.parts=new List<object>{};}
SG.bt=0;
SG.type=0;
if(jt(b.ev)){SG.ev[b.ev]=SG.st;sgEvent(b.ev);}
        }
        // [za_v372story.js]
        public static void sgTap()
        {
if(!jt(SG.on)){return;}
AU.init();
var b=sgBeat();
var T=sgText(b);
if(SG.type < jlen(T)){SG.type=jlen(T);return;}
if(SG.bt < 0.35f){return;}
if(((jt(b) && b.ev == "card") && SG.bt < 2.6f)){return;}
AU.tone(520,0.05f,"triangle",0.05f,new JO{{"slide",430}});
sgNext();
        }
        // [za_v372story.js]
        public static void sgFinish__0(float skipped)
        {
var ch=SG_CH[SG.ch];
SG.on=false;
sgStopAudio();
if(jt(ch)){var d=sgData();if(!jt((d.full is System.Collections.IList))){d.full=new List<object>();}var first=!jt(d.seen.Contains(ch.id));if(jt(first)){d.seen.Add(ch.id);}if((!jt(skipped) && !jt(d.full.Contains(ch.id)))){d.full.Add(ch.id);}if((!jt(d.rw) && jt(SG_CH.All((x)=>d.full.Contains(x.id))))){d.rw=1;S.coins+=50;S.stats.coinsTotal=(jor(S.stats.coinsTotal,0)) + 50;save();updCoins();setTimeout(()=>toast("Все главы просмотрены! +50 монет",2600),250);}else {if((jt(first) && SG.ch + 1 < jlen(SG_CH))){setTimeout(()=>toast("Открыта глава " + (SG.ch + 2) + ": «" + (SG_CH[(int)(SG.ch + 1)]).t + "»",2200),250);}}save();}
((S_("sgPlay")).classList).add("hidden");
((S_("sgSel")).classList).remove("hidden");
sgRenderSel();
sgDot();
        }
        // [za_v372story.js]
        public static void sgLoop(float ts)
        {
if(!jt(SG.on)){return;}
requestAnimationFrame(sgLoop);
var dt=jor(Mathf.Min(0.1f,(ts - SG.last) / 1000f),0);
SG.last=ts;
try{SG.st+=dt;SG.bt+=dt;var b=sgBeat();var T=sgText(b);if((SG.type < jlen(T) && SG.bt > 0.25f)){SG.type=Mathf.Min(jlen(T),SG.type + dt * 38);}if((SG.w != innerWidth || SG.h != innerHeight)){sgResize();}var c=SG.c;c.setTransform(SG.dpr,0,0,SG.dpr,0,0);sgScene(c,SG.w,SG.h,SG.scene,SG.st,false,dt);sgAudioTick(dt);if(jt(b)){sgBox(c,SG.w,SG.h,b);}}catch(System.Exception e){console.error(e);}
        }
        // [za_v372story.js]
        public static float sgWrap(Cv c, float t, float mw)
        {
var @out=new List<object>();
var line="";
foreach(var w in jsplit(t," ")){var tt=(jt(line) ? line + " " + w : w);if((c.measureText(tt) > mw && jt(line))){(@out).Add(line);line=w;}else {line=tt;}}
if(jt(line)){(@out).Add(line);}
return @out;
        }
        // [za_v372story.js]
        public static void sgBox(Cv c, float w, float h, O_beats_e b)
        {
var T=sgText(b);
var shown=jslice(T,0,Mathf.Floor(SG.type));
if(!jt(T)){if((SG.bt > 1.6f && b.ev != "card")){c.font="12px sans-serif";c.textAlign="center";c.fillCol="rgba(220,200,180," + (0.35f + 0.25f * Mathf.Sin(SG.st * 3)) + ")";c.fillText("тап — дальше",w / 2f,h - 14);}if((b.ev == "card" && SG.bt > 2.6f)){c.font="12px sans-serif";c.textAlign="center";c.fillCol="rgba(220,200,180," + (0.35f + 0.25f * Mathf.Sin(SG.st * 3)) + ")";c.fillText("тап — к списку глав",w / 2f,h - 12);}return;}
var fs=jround(Mathf.Max(13,Mathf.Min(18,h * 0.036f)));
var bw=Mathf.Min(w - 40,760);var bx=(w - bw) / 2f;
c.font=fs + "px Georgia,serif";
var lines=sgWrap(c,T,bw - 36);
var bh=jround(jlen(lines) * fs * 1.35f + ((jt(b.who) ? fs * 1.9f : fs * 1.1f)) + 12);var by=h - bh - Mathf.Max(10,h * 0.03f);
c.save();
c.globalAlpha=Mathf.Min(1,SG.bt * 5);
c.fillCol="rgba(8,4,8,.84)";
c.strokeCol=(jt(b.who) ? (b.k == "w" ? "#a0703a" : "#4f7f9a") : "#6a2a36");
c.lineWidth=1.5f;
sgRR(c,bx,by,bw,bh,10);
c.fill();
c.stroke();
var ty=by + fs * 1.1f;
if(jt(b.who)){c.font="bold " + jround(fs * 0.85f) + "px sans-serif";c.textAlign="left";c.fillCol=(b.k == "w" ? "#f0c070" : "#9fd8ff");c.fillText(b.who,bx + 18,ty);ty+=fs * 1.25f;}else {ty+=2;}
c.font=((jt(b.who) ? "" : "italic ")) + fs + "px Georgia,serif";
c.fillCol=(jt(b.who) ? "#f4ead8" : "#d8c8b0");
c.textAlign="left";
var sl=sgWrap(c,shown,bw - 36);
var left=jlen(shown);
for(int i=0;(i < jlen(lines) && left > 0);i++){var L=lines[i];var part=jslice(L,0,left);c.fillText(part,bx + 18,ty + i * fs * 1.35f);left-=jlen(L) + 1;}
if(SG.type >= jlen(T)){c.fillCol="rgba(240,200,140," + (0.4f + 0.4f * Mathf.Sin(SG.st * 5)) + ")";c.beginPath();var ax=bx + bw - 20;var ay=by + bh - 12;c.moveTo(ax - 6,ay - 5);c.lineTo(ax + 6,ay - 5);c.lineTo(ax,ay + 2);c.fill();}
c.restore();
        }
        // [za_v372story.js]
        public static void sgRR(Cv c, float x, float y, float w, float h, float r)
        {
c.beginPath();
c.moveTo(x + r,y);
c.arcTo(x + w,y,x + w,y + h,r);
c.arcTo(x + w,y + h,x,y + h,r);
c.arcTo(x,y + h,x,y,r);
c.arcTo(x,y,x + w,y,r);
c.closePath();
        }
        // [za_v372story.js]
        public static float sgH(float n)
        {
var x=Mathf.Sin(n * 127.1f + 311.7f) * 43758.5453f;
return x - Mathf.Floor(x);
        }
        // [za_v372story.js]
        public static void sgSky(Cv c, float w, float h, float a, float b, float m)
        {
var g=c.createLinearGradient(0,0,0,h);
g.addColorStop(0,a);
if(jt(m)){g.addColorStop(0.6f,m);}
g.addColorStop(1,b);
c.fillCol=g;
c.fillRect(0,0,w,h);
        }
        // [za_v372story.js]
        public static void sgRain(Cv c, float w, float h, float t, float n, float a)
        {
c.strokeCol="rgba(170,190,220," + a + ")";
c.lineWidth=1;
c.beginPath();
for(int i=0;i < n;i++){var x=(sgH(i) * w * 1.3f + t * 120) % (w * 1.3f) - w * 0.15f;var y=(sgH(i + 99) * h + t * (520 + sgH(i + 7) * 200)) % (h + 40) - 20;c.moveTo(x,y);c.lineTo(x - 4,y + 14);}
c.stroke();
        }
        // [za_v372story.js]
        public static void sgFlame(Cv c, float x, float y, float fw, float fh, float t, float sd)
        {
for(int k=0;k < 3;k++){var ph=t * (6 + k * 2) + sd * 9;var hh=fh * (1 - k * 0.28f) * (0.85f + 0.15f * Mathf.Sin(ph) + 0.08f * Mathf.Sin(ph * 2.3f));var ww=fw * (1 - k * 0.3f);var g=c.createLinearGradient(0,y,0,y - hh);g.addColorStop(0,(k == 2 ? "rgba(255,250,200,.95)" : (k == 1 ? "rgba(255,190,60,.9)" : "rgba(230,70,20,.85)")));g.addColorStop(1,"rgba(255,120,20,0)");c.fillCol=g;var sw=Mathf.Sin(ph * 0.7f) * ww * 0.35f;c.beginPath();c.moveTo(x - ww / 2f,y);c.bezierCurveTo(x - ww / 2f,y - hh * 0.45f,x + sw - ww * 0.15f,y - hh * 0.7f,x + sw,y - hh);c.bezierCurveTo(x + sw + ww * 0.15f,y - hh * 0.7f,x + ww / 2f,y - hh * 0.45f,x + ww / 2f,y);c.closePath();c.fill();}
        }
        // [za_v372story.js]
        public static List<object> sgPart(float dt, float spawn, float max)
        {
var P=SG.parts;
if(dt > 0){foreach(var p in P){p.x+=p.vx * dt;p.y+=p.vy * dt;p.l-=dt;p.r+=(jor(p.gr,0)) * dt;}for(var i=jlen(P) - 1;i >= 0;i--){if(P[i].l <= 0){P.Splice(i,1);}}while(((jlen(P) < max && jt(spawn)) && random() < 0.9f)){P.Add(spawn());}}
return P;
        }
        // [za_v372story.js]
        public static void sgPark(Cv c, float w, float h, float gy, string col, float signOn, float t)
        {
c.fillCol=col;
c.strokeCol=col;
c.lineWidth=2;
c.beginPath();
for(int i=0;i <= 40;i++){var x=w * 0.02f + i * w * 0.008f;var y=gy - h * 0.12f - Mathf.Abs(Mathf.Sin(i * 0.22f)) * h * 0.18f;if(jt(i)){c.lineTo(x,y);}else{c.moveTo(x,y);}}
c.stroke();
for(int i=0;i <= 40;i+=4){var x=w * 0.02f + i * w * 0.008f;c.beginPath();c.moveTo(x,gy);c.lineTo(x,gy - h * 0.12f - Mathf.Abs(Mathf.Sin(i * 0.22f)) * h * 0.18f);c.stroke();}
var fx=w * 0.78f;var fy=gy - h * 0.3f;var fr=h * 0.22f;
c.lineWidth=2;
c.beginPath();
c.arc(fx,fy,fr,0,TAU);
c.stroke();
for(int i=0;i < 12;i++){var a=i / 12f * TAU + t * 0.02f;c.beginPath();c.moveTo(fx,fy);c.lineTo(fx + Mathf.Cos(a) * fr,fy + Mathf.Sin(a) * fr);c.stroke();c.fillRect(fx + Mathf.Cos(a) * fr - 4,fy + Mathf.Sin(a) * fr,8,7);}
c.beginPath();
c.moveTo(fx - fr * 0.5f,gy);
c.lineTo(fx,fy);
c.lineTo(fx + fr * 0.5f,gy);
c.stroke();
var tx=w * 0.48f;var tw=w * 0.26f;var th=h * 0.3f;
c.beginPath();
c.moveTo(tx - tw / 2f,gy);
c.lineTo(tx - tw / 2f,gy - th * 0.45f);
c.quadraticCurveTo(tx - tw * 0.2f,gy - th * 0.6f,tx,gy - th);
c.quadraticCurveTo(tx + tw * 0.2f,gy - th * 0.6f,tx + tw / 2f,gy - th * 0.45f);
c.lineTo(tx + tw / 2f,gy);
c.fill();
c.fillRect(tx - 1.5f,gy - th - h * 0.05f,3,h * 0.05f);
c.beginPath();
c.moveTo(tx,gy - th - h * 0.05f);
c.lineTo(tx + 12,gy - th - h * 0.04f);
c.lineTo(tx,gy - th - h * 0.03f);
c.fill();
c.fillRect(w * 0.2f,gy - h * 0.2f,w * 0.16f,h * 0.2f);
c.beginPath();
c.moveTo(w * 0.19f,gy - h * 0.2f);
c.lineTo(w * 0.28f,gy - h * 0.27f);
c.lineTo(w * 0.37f,gy - h * 0.2f);
c.fill();
c.fillRect(0,gy - h * 0.035f,w,3);
for(int x=0;x < w;x+=9){c.fillRect(x,gy - h * 0.05f,2,h * 0.05f);}
var ax=w * 0.62f;var aw=w * 0.14f;
c.fillRect(ax - aw / 2f,gy - h * 0.2f,7,h * 0.2f);
c.fillRect(ax + aw / 2f - 7,gy - h * 0.2f,7,h * 0.2f);
c.beginPath();
c.moveTo(ax - aw / 2f - 4,gy - h * 0.19f);
c.quadraticCurveTo(ax,gy - h * 0.3f,ax + aw / 2f + 4,gy - h * 0.19f);
c.lineTo(ax + aw / 2f + 4,gy - h * 0.16f);
c.quadraticCurveTo(ax,gy - h * 0.27f,ax - aw / 2f - 4,gy - h * 0.16f);
c.fill();
if(signOn > 0){c.save();c.globalAlpha=signOn;c.font="bold " + jround(h * 0.032f) + "px sans-serif";c.textAlign="center";c.shadowColor="#ff4a6a";c.shadowBlur=12;c.fillCol="#ffb0c0";c.fillText("WINDUP WONDERLAND",ax,gy - h * 0.215f);c.restore();}
        }
        // [za_v372story.js]
        public static Dictionary<string,object> SG_SIL=new Dictionary<string,object>{};
        // [za_v372story.js]
        public static El sgSil(string id, float hgt)
        {
var key=id + "|" + jround(hgt);
if(jt(SG_SIL[key])){return SG_SIL[key];}
var W2=jround(hgt * 0.7f);var H2=jround(hgt);
var cv=document.createElement("canvas");
cv.width=W2;
cv.height=H2;
var c=cv.getContext("2d");
var hs=hgt * 0.2f;
try{drawAnimFace(c,id,W2 / 2f,hgt * 0.2f,hs,0,0.2f);}catch(System.Exception e){c.beginPath();c.arc(W2 / 2f,hgt * 0.2f,hs,0,TAU);c.fill();}
c.fillCol="#000";
c.beginPath();
c.moveTo(W2 / 2f - hgt * 0.17f,hgt * 0.36f);
c.lineTo(W2 / 2f + hgt * 0.17f,hgt * 0.36f);
c.lineTo(W2 / 2f + hgt * 0.2f,hgt * 0.66f);
c.lineTo(W2 / 2f - hgt * 0.2f,hgt * 0.66f);
c.fill();
c.fillRect(W2 / 2f - hgt * 0.27f,hgt * 0.37f,hgt * 0.08f,hgt * 0.3f);
c.fillRect(W2 / 2f + hgt * 0.19f,hgt * 0.37f,hgt * 0.08f,hgt * 0.26f);
c.fillRect(W2 / 2f - hgt * 0.15f,hgt * 0.66f,hgt * 0.1f,hgt * 0.34f);
c.fillRect(W2 / 2f + hgt * 0.05f,hgt * 0.66f,hgt * 0.1f,hgt * 0.34f);
c.globalCompositeOperation="source-in";
c.fillCol="#0b0506";
c.fillRect(0,0,W2,H2);
SG_SIL[key]=cv;
return cv;
        }
        // [za_v372story.js]
        public static void sgVignette(Cv c, float w, float h, float a)
        {
var g=c.createRadialGradient(w / 2f,h / 2f,Mathf.Min(w,h) * 0.3f,w / 2f,h / 2f,Mathf.Max(w,h) * 0.7f);
g.addColorStop(0,"rgba(0,0,0,0)");
g.addColorStop(1,"rgba(0,0,0," + a + ")");
c.fillCol=g;
c.fillRect(0,0,w,h);
        }
        // [za_v372story.js]
        public static void sgGrain(Cv c, float w, float h, float t, float a)
        {
c.fillCol="rgba(255,255,255," + a + ")";
for(int i=0;i < 60;i++){var x=sgH(i + Mathf.Floor(t * 24) * 7) * w;var y=sgH(i * 3 + Mathf.Floor(t * 24)) * h;c.fillRect(x,y,1,1);}
        }
        // [za_v372story.js]
        public static void sgScene__0(Cv c, float w, float h, float sc, float t, float thumb, float dt)
        {
dt=jor(dt,0);
c.save();
if(sc == "storm"){sgStorm(c,w,h,t,dt);}else {if(sc == "glitch"){sgGlitch(c,w,h,t,dt);}else {if(sc == "fire"){sgFire(c,w,h,t,dt,thumb);}else {if(sc == "dawn"){sgDawn(c,w,h,t,dt);}else {if((sc == "grave" || sc == "graveEnd")){sgGrave(c,w,h,t,dt,sc == "graveEnd");}else {if(sc == "ruins"){sgRuins(c,w,h,t,dt,thumb);}else {if(sc == "mask"){sgMaskScene(c,w,h,t,dt);}else {if(sc == "card"){sgCard(c,w,h,t,dt);}else {c.fillCol="#000";c.fillRect(0,0,w,h);}}}}}}}}
c.restore();
if(!jt(thumb)){sgGrain(c,w,h,t,0.06f);}
        }
        // [za_v372story.js]
        public static void sgStorm(Cv c, float w, float h, float t, float dt)
        {
var gy=h * 0.8f;
var st=(SG.ev.strike != null ? t - SG.ev.strike : -1);
var fl=((Mathf.Sin(t * 1.3f) > 0.985f || (st >= 0 && st < 0.5f)) ? 1 : 0);
sgSky(c,w,h,(jt(fl) ? "#4a4a66" : "#0a0a18"),(jt(fl) ? "#20202e" : "#151018"),"#100c1a");
for(int i=0;i < 9;i++){var x=(sgH(i) * w * 1.4f + t * (8 + i * 2)) % (w * 1.4f) - w * 0.2f;var y=h * (0.08f + sgH(i + 3) * 0.25f);var r=h * (0.12f + sgH(i + 5) * 0.12f);var g=c.createRadialGradient(x,y,0,x,y,r * 1.6f);g.addColorStop(0,"rgba(40,36,56,.9)");g.addColorStop(1,"rgba(20,16,30,0)");c.fillCol=g;c.fillRect(x - r * 1.6f,y - r * 1.6f,r * 3.2f,r * 3.2f);}
c.strokeCol="#05030a";
c.lineWidth=3;
foreach(var px in new float[]{w * 0.06f,w * 0.33f,w * 0.92f}){c.fillCol="#05030a";c.fillRect(px - 3,gy - h * 0.42f,6,h * 0.42f);c.fillRect(px - 18,gy - h * 0.4f,36,4);}
var broke=st >= 0.15f;
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(w * 0.06f,gy - h * 0.39f);
c.quadraticCurveTo(w * 0.2f,gy - h * 0.33f,w * 0.33f,gy - h * 0.39f);
if(!jt(broke)){c.quadraticCurveTo(w * 0.62f,gy - h * 0.31f,w * 0.92f,gy - h * 0.39f);}else {c.moveTo(w * 0.33f,gy - h * 0.39f);c.quadraticCurveTo(w * 0.4f,gy - h * 0.3f,w * 0.42f + Mathf.Sin(t * 3) * 4,gy - h * 0.18f);c.moveTo(w * 0.92f,gy - h * 0.39f);c.quadraticCurveTo(w * 0.8f,gy - h * 0.3f,w * 0.76f + Mathf.Sin(t * 2.6f) * 4,gy - h * 0.2f);}
c.stroke();
sgPark(c,w,h,gy,"#06040a",(st < 0 ? 0.75f + 0.25f * Mathf.Sin(t * 9) * ((Mathf.Sin(t * 2) > 0.6f ? 1 : 0.2f)) : (st < 0.6f ? (Mathf.Sin(st * 60) > 0 ? 1 : 0) : 0)),t);
if(st < 0.3f){c.fillCol="rgba(255,200,120,.55)";for(int i=0;i < 4;i++){c.fillRect(w * 0.215f + i * w * 0.035f,gy - h * 0.12f,w * 0.018f,h * 0.04f);}}
c.fillCol="#030206";
c.fillRect(0,gy,w,h - gy);
if((st >= 0 && st < 0.35f)){c.strokeCol="rgba(235,240,255," + (1 - (float)st / 0.35f) + ")";c.lineWidth=3;c.shadowColor="#aac";c.shadowBlur=18;c.beginPath();var x=w * 0.36f;float y=0;c.moveTo(x,y);for(int i=0;i < 9;i++){x+=(sgH(i + 11) - 0.5f) * w * 0.06f;y+=(gy - h * 0.39f) / 9f;c.lineTo(x,y);}c.lineTo(w * 0.33f,gy - h * 0.39f);c.stroke();c.shadowBlur=0;}
if((jt(broke) && st < 6)){var P=sgPart(dt,()=>new JO{{"x",w * 0.42f},{"y",gy - h * 0.18f},{"vx",(random() - 0.5f) * 120},{"vy",-random() * 120},{"l",0.6f},{"r",1.5f},{"gr",0}},(Mathf.Sin(t * 7) > 0.2f ? 25 : 0));c.fillCol="#ffe28a";foreach(var p in P){p.vy+=dt * 300;c.fillRect(p.x,p.y,2,2);}}
sgRain(c,w,h,t,140,0.35f);
sgVignette(c,w,h,0.7f);
        }
        // [za_v372story.js]
        public static void sgGlitch(Cv c, float w, float h, float t, float dt)
        {
c.fillCol="#050306";
c.fillRect(0,0,w,h);
var gy=h * 0.86f;
c.fillCol="#120a0e";
c.fillRect(0,gy,w,h - gy);
c.fillCol="#1a0d12";
c.fillRect(w * 0.12f,gy - h * 0.06f,w * 0.76f,h * 0.06f);
var ids=new string[]{"huntsman","chorist","midnight"};
jeach(ids,(id,i)=>{var hh=h * ((i == 1 ? 0.62f : 0.55f));var sv=sgSil(id,hh);var x=w * (0.28f + i * 0.22f);var bl=c.createRadialGradient(x,gy - hh * 0.6f,0,x,gy - hh * 0.6f,hh * 0.75f);bl.addColorStop(0,"rgba(150,30,40," + (0.35f + 0.1f * Mathf.Sin(t * 3 + i)) + ")");bl.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=bl;c.fillRect(x - hh,gy - hh * 1.4f,hh * 2,hh * 1.4f);c.drawImage(sv,x - sv.width / 2f,gy - h * 0.06f - hh);var on=t > 0.6f + i * 0.25f;var ey=gy - h * 0.06f - hh * 0.8f;var ex=hh * 0.07f;c.fillCol=(jt(on) ? "#ff2030" : "rgba(255,240,200,.25)");c.shadowColor="#f00";c.shadowBlur=(jt(on) ? 12 : 0);c.beginPath();c.arc(x - ex,ey,(jt(on) ? 3.5f : 2),0,TAU);c.arc(x + ex,ey,(jt(on) ? 3.5f : 2),0,TAU);c.fill();c.shadowBlur=0;});
var eg=c.createRadialGradient(w * 0.5f,0,0,w * 0.5f,0,h * 0.8f);
eg.addColorStop(0,"rgba(255,40,40," + (0.18f + 0.12f * Mathf.Sin(t * 4)) + ")");
eg.addColorStop(1,"rgba(0,0,0,0)");
c.fillCol=eg;
c.fillRect(0,0,w,h);
var lines=new string[]{"ПИТАНИЕ: РЕЗЕРВ","ПЕРЕЗАГРУЗКА…","РЕЖИМ ОХРАНЫ: ВКЛ","СПИСОК ПЕРСОНАЛА: 0 ЗАПИСЕЙ","ВСЕ ЛЮДИ = НАРУШИТЕЛИ"};
c.font="bold " + jround(h * 0.032f) + "px monospace";
c.textAlign="left";
jeach(lines,(L,i)=>{if(t > i * 0.45f){c.fillCol=(i >= 2 ? "#ff4050" : "#7fe08a");c.fillText(jslice(L,0,Mathf.Floor((t - i * 0.45f) * 30)),w * 0.05f,h * 0.1f + i * h * 0.05f);}});
if((Mathf.Sin(t * 5.3f) > 0.6f || t < 0.4f)){for(int i=0;i < 6;i++){var y=sgH(i + Mathf.Floor(t * 12)) * h;var hh=4 + sgH(i * 2 + Mathf.Floor(t * 12)) * 18;try{c.drawImage(c.canvas,0,y * SG.dpr,c.canvas.width,hh * SG.dpr,(sgH(i * 5 + Mathf.Floor(t * 12)) - 0.5f) * 30,y,w,hh);}catch(System.Exception e){}}c.fillCol="rgba(255,0,40,.06)";c.fillRect(0,0,w,h);}
for(int y=0;y < h;y+=3){c.fillCol="rgba(0,0,0,.18)";c.fillRect(0,y,w,1);}
sgVignette(c,w,h,0.75f);
        }
        // [za_v372story.js]
        public static void sgFire(Cv c, float w, float h, float t, float dt, float thumb)
        {
var gy=h * 0.7f;
var ig=(SG.ev.ignite != null ? Mathf.Min(1,((float)(t - SG.ev.ignite)) / 1.5f + 0.3f) : 1);
sgSky(c,w,h,"#140608","#3a1208","#2a0c0a");
var glow=c.createRadialGradient(w * 0.45f,gy,0,w * 0.45f,gy,w * 0.6f);
glow.addColorStop(0,"rgba(255,110,30," + 0.45f * ig + ")");
glow.addColorStop(1,"rgba(80,10,0,0)");
c.fillCol=glow;
c.fillRect(0,0,w,h);
var P=(jt(thumb) ? new List<object>() : sgPart(dt,()=>new JO{{"x",w * (0.15f + random() * 0.7f)},{"y",gy - h * 0.15f},{"vx",8 + random() * 14},{"vy",-(18 + random() * 24)},{"l",6 + random() * 4},{"r",h * 0.04f},{"gr",h * 0.02f}},70));
foreach(var p in P){c.fillCol="rgba(30,22,24," + Mathf.Min(0.5f,p.l * 0.08f) + ")";c.beginPath();c.arc(p.x,p.y,p.r,0,TAU);c.fill();}
if(jt(thumb)){for(int i=0;i < 8;i++){c.fillCol="rgba(30,22,24,.45)";c.beginPath();c.arc(w * (0.2f + sgH(i) * 0.6f),h * (0.15f + sgH(i + 4) * 0.4f),h * 0.12f,0,TAU);c.fill();}}
sgPark(c,w,h,gy,"#0a0405",0,t);
c.save();
c.globalCompositeOperation="lighter";
for(int i=0;i < 14;i++){var x=w * (0.08f + i * 0.065f);sgFlame(c,x,gy,w * 0.07f,h * (0.18f + sgH(i) * 0.22f) * ig,t,i);}
c.restore();
jeach(new[]{("chorist",0.36f,0.34f),("midnight",0.52f,0.3f),("moloch",0.68f,0.33f)},(_p0,i)=>{var (id,fx,hf)=_p0;var hh=h * hf;var sv=sgSil(id,hh);var x=w * fx + Mathf.Sin(t * 0.8f + i) * 3;c.drawImage(sv,x - sv.width / 2f,gy - hh + 4);c.fillCol="rgba(255,40,30," + (0.5f + 0.5f * Mathf.Sin(t * 3 + i)) + ")";c.fillRect(x - hh * 0.08f,gy - hh * 0.82f,3,3);c.fillRect(x + hh * 0.06f,gy - hh * 0.82f,3,3);});
c.save();
c.globalCompositeOperation="lighter";
for(int i=0;i < 10;i++){sgFlame(c,w * (0.12f + i * 0.085f) + 20,gy + 6,w * 0.06f,h * (0.1f + sgH(i + 20) * 0.12f) * ig,t,i + 30);}
c.restore();
c.fillCol="#050203";
c.fillRect(0,gy,w,h - gy);
c.fillCol="#ffb050";
for(int i=0;i < 60;i++){var x=(sgH(i) * w + t * (20 + sgH(i + 1) * 40) + Mathf.Sin(t + i) * 10) % w;var y=gy - (t * (40 + sgH(i + 2) * 60) + sgH(i + 3) * h) % (h * 0.9f);c.globalAlpha=0.4f + 0.6f * sgH(i + 5);c.fillRect(x,y,2,2);}
c.globalAlpha=1;
var sr=(SG.ev.siren != null ? t - SG.ev.siren : -1);
if((sr >= 0 || jt(thumb))){var ph=Mathf.Sin(((jt(thumb) ? 1 : sr)) * 9) > 0;var g2=c.createRadialGradient((jt(ph) ? w * 0.05f : w * 0.95f),h * 0.9f,0,(jt(ph) ? w * 0.05f : w * 0.95f),h * 0.9f,w * 0.4f);g2.addColorStop(0,(jt(ph) ? "rgba(255,30,30,.35)" : "rgba(40,80,255,.35)"));g2.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g2;c.fillRect(0,0,w,h);var cy=gy + h * 0.035f;c.fillCol="#0c0608";c.fillRect(w * 0.03f,cy,w * 0.15f,h * 0.06f);c.fillRect(w * 0.13f,cy - h * 0.025f,w * 0.05f,h * 0.03f);c.beginPath();c.arc(w * 0.06f,cy + h * 0.06f,h * 0.015f,0,TAU);c.arc(w * 0.15f,cy + h * 0.06f,h * 0.015f,0,TAU);c.fill();c.fillCol=(jt(ph) ? "#ff3030" : "#3050ff");c.shadowColor=c.fillCol;c.shadowBlur=14;c.fillRect(w * 0.075f,cy - h * 0.018f,w * 0.04f,h * 0.018f);c.shadowBlur=0;}
var rn=(SG.ev.runner != null ? t - SG.ev.runner : -1);
if(rn >= 0){var x=w * 0.62f + rn * w * 0.06f;var y=gy + h * 0.085f;c.fillCol="#000";c.beginPath();c.arc(x,y - h * 0.075f,h * 0.014f,0,TAU);c.fill();c.fillRect(x - h * 0.01f,y - h * 0.06f,h * 0.02f,h * 0.04f);var s=Mathf.Sin(rn * 12) * h * 0.015f;c.lineWidth=3;c.strokeCol="#000";c.beginPath();c.moveTo(x,y - h * 0.02f);c.lineTo(x + s,y);c.moveTo(x,y - h * 0.02f);c.lineTo(x - s,y);c.stroke();c.fillCol="rgba(255,240,180,.8)";c.beginPath();c.moveTo(x + h * 0.01f,y - h * 0.045f);c.lineTo(x + h * 0.08f,y - h * 0.06f);c.lineTo(x + h * 0.08f,y - h * 0.02f);c.fill();}
sgVignette(c,w,h,0.65f);
        }
        // [za_v372story.js]
        public static void sgDawn(Cv c, float w, float h, float t, float dt)
        {
var gy=h * 0.8f;
sgSky(c,w,h,"#4a4c58","#8a7a72","#6a6670");
var P=sgPart(dt,()=>new JO{{"x",w * (0.3f + random() * 0.4f)},{"y",gy - h * 0.1f},{"vx",6 + random() * 6},{"vy",-(10 + random() * 10)},{"l",8},{"r",h * 0.03f},{"gr",h * 0.012f}},40);
foreach(var p in P){c.fillCol="rgba(70,66,70," + Mathf.Min(0.35f,p.l * 0.05f) + ")";c.beginPath();c.arc(p.x,p.y,p.r,0,TAU);c.fill();}
sgPark(c,w,h,gy,"#1c1a1e",0,0);
c.fillCol="#222024";
c.fillRect(0,gy,w,h - gy);
c.fillCol="#4a4c58";
c.beginPath();
c.moveTo(w * 0.44f,gy - h * 0.25f);
c.lineTo(w * 0.5f,gy - h * 0.14f);
c.lineTo(w * 0.53f,gy - h * 0.22f);
c.lineTo(w * 0.51f,gy - h * 0.3f);
c.fill();
var ax=w * 0.62f;var aw=w * 0.14f;
c.fillCol="#2a2628";
c.fillRect(ax - aw / 2f + 7,gy - h * 0.16f,aw - 14,h * 0.16f);
c.strokeCol="#121014";
c.lineWidth=2;
for(var x=ax - aw / 2f + 12;x < ax + aw / 2f - 8;x+=8){c.beginPath();c.moveTo(x,gy - h * 0.16f);c.lineTo(x,gy);c.stroke();}
c.strokeCol="#6a5a48";
c.lineWidth=3;
for(int i=0;i < 9;i++){var x=ax - aw * 0.3f + i * aw * 0.075f;var y=gy - h * 0.08f + Mathf.Sin(i * 0.7f) * 4;c.beginPath();c.ellipse(x,y,5,3,(jt(i % 2) ? 0 : 1.2f),0,TAU);c.stroke();}
c.fillCol="#7a6a50";
c.fillRect(ax - 7,gy - h * 0.08f,14,16);
c.strokeCol="#7a6a50";
c.beginPath();
c.arc(ax,gy - h * 0.08f,5,PI,0);
c.stroke();
c.fillCol="#d8d0c0";
c.fillRect(ax - aw * 0.34f,gy - h * 0.15f,aw * 0.68f,h * 0.045f);
c.fillCol="#a01818";
c.font="bold " + jround(h * 0.028f) + "px sans-serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText("ЗАКРЫТО",ax,gy - h * 0.127f);
c.textBaseline="alphabetic";
sgVignette(c,w,h,0.6f);
        }
        // [za_v372story.js]
        public static void sgGrave(Cv c, float w, float h, float t, float dt, float end)
        {
var gy=h * 0.64f;
sgSky(c,w,h,"#2a2238","#b0604a","#5a3a50");
var sun=c.createRadialGradient(w * 0.72f,gy,0,w * 0.72f,gy,h * 0.5f);
sun.addColorStop(0,"rgba(255,170,110,.55)");
sun.addColorStop(1,"rgba(255,120,80,0)");
c.fillCol=sun;
c.fillRect(0,0,w,h);
c.fillCol="#1a1220";
for(int i=0;i < 14;i++){var x=sgH(i) * w;var hh=h * (0.12f + sgH(i + 2) * 0.12f);c.beginPath();c.moveTo(x - hh * 0.3f,gy - h * 0.08f);c.lineTo(x,gy - h * 0.08f - hh);c.lineTo(x + hh * 0.3f,gy - h * 0.08f);c.fill();}
c.fillRect(w * 0.06f,gy - h * 0.3f,w * 0.06f,h * 0.22f);
c.beginPath();
c.moveTo(w * 0.055f,gy - h * 0.3f);
c.lineTo(w * 0.09f,gy - h * 0.42f);
c.lineTo(w * 0.125f,gy - h * 0.3f);
c.fill();
c.fillRect(w * 0.088f,gy - h * 0.47f,3,h * 0.05f);
c.fillRect(w * 0.08f,gy - h * 0.455f,h * 0.03f,2);
c.strokeCol="#0d080e";
c.lineCap="round";
void tr(float x,float y,float a,float l,float d){if((d > 6 || l < 3)){return;}var x2=x + Mathf.Cos(a) * l;var y2=y + Mathf.Sin(a) * l;c.lineWidth=Mathf.Max(1,7 - d);c.beginPath();c.moveTo(x,y);c.lineTo(x2,y2);c.stroke();tr(x2,y2,a - 0.42f + Mathf.Sin(d * 3 + t * 0.4f) * 0.02f,l * 0.74f,d + 1);tr(x2,y2,a + 0.36f,l * 0.7f,d + 1);}
tr(w * 0.88f,gy,-PI / 2f,h * 0.17f,0);
c.fillCol="#0a060c";
for(int i=0;i < 3;i++){var x=(w * 0.2f + i * w * 0.13f + t * (14 + i * 5)) % (w * 1.1f);var y=h * (0.15f + i * 0.05f) + Mathf.Sin(t * 2 + i) * 4;var f=Mathf.Sin(t * 8 + i * 2) * 5;c.beginPath();c.moveTo(x - 9,y - f);c.quadraticCurveTo(x - 3,y - 2,x,y);c.quadraticCurveTo(x + 3,y - 2,x + 9,y - f);c.lineTo(x,y + 2);c.fill();}
c.fillCol="#160f16";
c.fillRect(0,gy,w,h - gy);
c.fillCol="#1c141c";
for(int i=0;i < 7;i++){var x=w * (0.05f + i * 0.14f + sgH(i + 40) * 0.04f);var hh=h * 0.05f;c.beginPath();c.moveTo(x,gy + 4);c.lineTo(x,gy - hh * 0.6f);c.arc(x + hh * 0.3f,gy - hh * 0.6f,hh * 0.3f,PI,0);c.lineTo(x + hh * 0.6f,gy + 4);c.fill();}
var gx=w * 0.42f;var gw=h * 0.2f;var gh=h * 0.3f;var gt=gy + h * 0.06f - gh;
c.fillCol="#4a4650";
c.beginPath();
c.moveTo(gx - gw / 2f,gy + h * 0.06f);
c.lineTo(gx - gw / 2f,gt + gw / 2f);
c.arc(gx,gt + gw / 2f,gw / 2f,PI,0);
c.lineTo(gx + gw / 2f,gy + h * 0.06f);
c.fill();
var sh=c.createLinearGradient(gx - gw / 2f,0,gx + gw / 2f,0);
sh.addColorStop(0,"rgba(0,0,0,.45)");
sh.addColorStop(0.6f,"rgba(0,0,0,0)");
sh.addColorStop(1,"rgba(255,170,120,.18)");
c.fillCol=sh;
c.fill();
c.strokeCol="#2a2630";
c.lineWidth=1.2f;
c.beginPath();
c.moveTo(gx + gw * 0.1f,gt + 2);
c.lineTo(gx,gt + gh * 0.2f);
c.lineTo(gx + gw * 0.15f,gt + gh * 0.35f);
c.moveTo(gx - gw * 0.4f,gt + gh * 0.6f);
c.lineTo(gx - gw * 0.2f,gt + gh * 0.7f);
c.stroke();
c.strokeCol="#33303a";
c.lineWidth=2;
c.beginPath();
c.moveTo(gx,gt + gh * 0.1f);
c.lineTo(gx,gt + gh * 0.22f);
c.moveTo(gx - gw * 0.07f,gt + gh * 0.14f);
c.lineTo(gx + gw * 0.07f,gt + gh * 0.14f);
c.stroke();
c.strokeCol="rgba(30,28,36,.8)";
c.lineWidth=1.5f;
for(int r=0;r < 3;r++){var y=gt + gh * (0.36f + r * 0.12f);var ww=gw * ((r == 0 ? 0.62f : 0.44f));for(int k=0;k < 10;k++){var x=gx - ww / 2f + k * ww / 10f;if(sgH(r * 20 + k) < 0.3f){continue;}c.beginPath();c.moveTo(x,y + (sgH(k + r) - 0.5f) * 3);c.lineTo(x + ww / 14f,y + (sgH(k * 3 + r) - 0.5f) * 5);c.stroke();}}
for(int i=0;i < 26;i++){var x=gx + (sgH(i + 60) - 0.5f) * gw * 0.8f;var y=gt + gh * (0.3f + sgH(i + 70) * 0.35f);var r=gw * (0.03f + sgH(i + 80) * 0.06f);c.fillCol=(jt(i % 3) ? "rgba(60,80,40,.85)" : "rgba(90,100,60,.7)");c.beginPath();c.arc(x,y,r,0,TAU);c.fill();}
c.strokeCol="#2a2018";
c.lineWidth=1;
for(int i=0;i < 40;i++){var x=gx - gw * 0.7f + i * gw * 0.035f;var y=gy + h * 0.06f;c.beginPath();c.moveTo(x,y);c.lineTo(x + Mathf.Sin(t + i) * 2,y - 6 - sgH(i) * 8);c.stroke();}
var lv=(SG.ev.leave != null ? Mathf.Max(0,t - SG.ev.leave) : 0);var off=(jt(end) ? lv * w * 0.05f : 0);var al=(jt(end) ? Mathf.Max(0,1 - lv / 4f) : 1);
var sp=jand(sgBeat(),sgBeat().k);
c.save();
c.globalAlpha=al;
sgPerson(c,w * 0.6f + off,gy + h * 0.08f,h * 0.5f,"w",sp == "w",t);
sgPerson(c,w * 0.69f + off,gy + h * 0.09f,h * 0.3f,"s",sp == "s",t);
c.restore();
for(int i=0;i < 6;i++){var x=(sgH(i) * w * 1.5f + t * (6 + i * 2)) % (w * 1.5f) - w * 0.25f;var y=gy + h * (0.04f + sgH(i + 9) * 0.12f);var g=c.createRadialGradient(x,y,0,x,y,h * 0.25f);g.addColorStop(0,"rgba(180,160,170,.16)");g.addColorStop(1,"rgba(180,160,170,0)");c.fillCol=g;c.fillRect(x - h * 0.25f,y - h * 0.25f,h * 0.5f,h * 0.5f);}
sgVignette(c,w,h,0.7f);
        }
        // [za_v372story.js]
        public static void sgPerson(Cv c, float x, float y, float hh, float k, float talk, float t)
        {
c.fillCol="#0c080c";
var b=Mathf.Sin(t * 1.4f) * hh * 0.004f;
if(k == "w"){c.beginPath();c.moveTo(x - hh * 0.13f,y);c.lineTo(x - hh * 0.12f,y - hh * 0.55f);c.quadraticCurveTo(x - hh * 0.12f,y - hh * 0.72f,x,y - hh * 0.74f + b);c.quadraticCurveTo(x + hh * 0.12f,y - hh * 0.72f,x + hh * 0.12f,y - hh * 0.55f);c.lineTo(x + hh * 0.14f,y);c.fill();c.beginPath();c.arc(x - hh * 0.01f,y - hh * 0.81f + b,hh * 0.065f,0,TAU);c.fill();c.fillRect(x - hh * 0.1f,y - hh * 0.87f + b,hh * 0.18f,hh * 0.02f);c.fillRect(x - hh * 0.06f,y - hh * 0.94f + b,hh * 0.1f,hh * 0.07f);c.strokeCol="rgba(255,170,110,.45)";c.lineWidth=1.5f;c.beginPath();c.moveTo(x + hh * 0.12f,y - hh * 0.55f);c.quadraticCurveTo(x + hh * 0.12f,y - hh * 0.72f,x,y - hh * 0.74f + b);c.stroke();}else {c.beginPath();c.moveTo(x - hh * 0.14f,y);c.lineTo(x - hh * 0.15f,y - hh * 0.55f);c.quadraticCurveTo(x,y - hh * 0.66f + b,x + hh * 0.15f,y - hh * 0.55f);c.lineTo(x + hh * 0.14f,y);c.fill();c.beginPath();c.arc(x,y - hh * 0.72f + b,hh * 0.12f,0,TAU);c.fill();c.strokeCol="rgba(255,170,110,.45)";c.lineWidth=1.5f;c.beginPath();c.arc(x,y - hh * 0.72f + b,hh * 0.12f,-1.2f,0.6f);c.stroke();}
if(jt(talk)){c.fillCol="rgba(255,220,170," + (0.25f + 0.15f * Mathf.Sin(t * 6)) + ")";c.beginPath();c.moveTo(x - 4,y - hh * ((k == "w" ? 1.02f : 0.92f)));c.lineTo(x + 4,y - hh * ((k == "w" ? 1.02f : 0.92f)));c.lineTo(x,y - hh * ((k == "w" ? 0.98f : 0.88f)));c.fill();}
        }
        // [za_v372story.js]
        public static void sgRuins(Cv c, float w, float h, float t, float dt, float thumb)
        {
var gy=h * 0.72f;
sgSky(c,w,h,"#06070e","#1a1a22","#0e0e18");
c.fillCol="rgba(220,220,240,.85)";
c.beginPath();
c.arc(w * 0.82f,h * 0.16f,h * 0.06f,0,TAU);
c.fill();
c.fillCol="#06070e";
c.beginPath();
c.arc(w * 0.84f,h * 0.15f,h * 0.055f,0,TAU);
c.fill();
c.fillCol="#0a0808";
for(int i=0;i < 7;i++){var x=w * (0.08f + i * 0.13f);var hh=h * (0.12f + sgH(i + 3) * 0.25f);var a=(sgH(i + 8) - 0.5f) * 0.5f;c.save();c.translate(x,gy);c.rotate(a);c.fillRect(-4,-hh,8,hh);c.restore();}
c.strokeCol="#0a0808";
c.lineWidth=5;
c.beginPath();
c.arc(w * 0.5f,gy,h * 0.22f,PI,PI * 1.55f);
c.stroke();
c.beginPath();
c.arc(w * 0.5f,gy,h * 0.22f,PI * 1.7f,PI * 2);
c.stroke();
var sv=sgSil("chorist",h * 0.32f);
c.save();
c.translate(w * 0.2f,gy + 4);
c.rotate(-0.5f);
c.globalAlpha=0.85f;
c.drawImage(sv,-sv.width / 2f,-h * 0.32f);
c.restore();
var g=c.createLinearGradient(0,gy,0,h);
g.addColorStop(0,"#2a2626");
g.addColorStop(1,"#141212");
c.fillCol=g;
c.fillRect(0,gy,w,h - gy);
for(int i=0;i < 70;i++){c.fillCol="rgba(80,74,72," + (0.3f + sgH(i) * 0.4f) + ")";c.fillRect(sgH(i + 1) * w,gy + sgH(i + 2) * (h - gy),3 + sgH(i + 3) * 10,2);}
for(int i=0;i < 14;i++){var a=0.3f + 0.5f * Mathf.Sin(t * 2 + i);c.fillCol="rgba(255,90,30," + Mathf.Max(0,a) + ")";c.fillRect(sgH(i + 30) * w,gy + sgH(i + 31) * (h - gy) * 0.8f,2,2);}
if(!jt(thumb)){var P=sgPart(dt,()=>new JO{{"x",w * random()},{"y",gy + random() * h * 0.1f},{"vx",4},{"vy",-8 - random() * 8},{"l",7},{"r",h * 0.012f},{"gr",h * 0.004f}},14);foreach(var p in P){c.fillCol="rgba(120,110,110," + Mathf.Min(0.06f,p.l * 0.01f) + ")";c.beginPath();c.arc(p.x,p.y,p.r,0,TAU);c.fill();}}
var dg=(SG.ev.dig != null ? Mathf.Min(1,(t - SG.ev.dig) / 2f) : (jt(thumb) ? 1 : 0));
if(dg > 0){var mx=w * 0.58f;var my=gy + h * 0.035f;c.save();c.globalAlpha=dg;sgMaskDraw(c,mx,my,h * 0.07f,-0.9f,0.5f,t);c.restore();c.fillCol="rgba(42,38,38," + (1 - dg * 0.6f) + ")";c.beginPath();c.ellipse(mx,my + h * 0.04f,h * 0.11f,h * 0.035f,0,0,TAU);c.fill();}
sgVignette(c,w,h,0.75f);
        }
        // [za_v372story.js]
        public static object SG_MASK=null;
        // [za_v372story.js]
        public static void sgMaskDraw(Cv c, float x, float y, float R, float rot, float glow, float t)
        {
if((!jt(SG_MASK) || SG_MASK.R != jround(R))){try{SG_MASK=jmBuild(jround(R));SG_MASK.R=jround(R);}catch(System.Exception e){SG_MASK=null;}}
c.save();
c.translate(x,y);
c.rotate(jor(rot,0));
if(jt(SG_MASK)){var m=SG_MASK;c.drawImage(m.cv,(float)(-m.cw) / DPR / 2f,(float)(-m.ch) / DPR / 2f,(float)m.cw / DPR,(float)m.ch / DPR);c.fillCol="rgba(20,16,14,.35)";for(int i=0;i < 10;i++){c.beginPath();c.arc((sgH(i + 90) - 0.5f) * R * 1.2f,(sgH(i + 91) - 0.3f) * R * 1.6f,R * (0.08f + sgH(i + 92) * 0.15f),0,TAU);c.fill();}if(glow > 0){foreach(var e in m.eyes){c.fillCol="rgba(255,230,170," + glow * (0.5f + 0.5f * Mathf.Sin(t * 3)) + ")";c.beginPath();c.arc(e.cx,e.cy,Mathf.Max(1.2f,R * 0.035f),0,TAU);c.fill();}}var ly=m.my + R * 0.06f;c.strokeCol="#8a7a5a";c.lineWidth=Mathf.Max(1.5f,R * 0.04f);c.beginPath();c.arc(0,ly - R * 0.02f,R * 0.075f,PI,0);c.stroke();var lg=c.createLinearGradient(-R * 0.11f,0,R * 0.11f,0);lg.addColorStop(0,"#5a4a2a");lg.addColorStop(0.5f,"#c8a858");lg.addColorStop(1,"#6a5a32");c.fillCol=lg;c.fillRect(-R * 0.11f,ly - R * 0.02f,R * 0.22f,R * 0.17f);c.fillCol="#1a1208";c.beginPath();c.arc(0,ly + R * 0.05f,R * 0.025f,0,TAU);c.fill();c.fillRect(-R * 0.01f,ly + R * 0.05f,R * 0.02f,R * 0.05f);}
c.restore();
        }
        // [za_v372story.js]
        public static void sgMaskScene(Cv c, float w, float h, float t, float dt)
        {
c.fillCol="#070606";
c.fillRect(0,0,w,h);
var lt=c.createRadialGradient(w * 0.5f,h * 0.42f,0,w * 0.5f,h * 0.42f,h * 0.6f);
lt.addColorStop(0,"rgba(120,110,130,.35)");
lt.addColorStop(1,"rgba(0,0,0,0)");
c.fillCol=lt;
c.fillRect(0,0,w,h);
var g=c.createLinearGradient(0,h * 0.6f,0,h);
g.addColorStop(0,"#24201f");
g.addColorStop(1,"#0e0c0c");
c.fillCol=g;
c.fillRect(0,h * 0.6f,w,h * 0.4f);
for(int i=0;i < 90;i++){c.fillCol="rgba(90,84,80," + (0.25f + sgH(i) * 0.4f) + ")";c.fillRect(sgH(i + 1) * w,h * 0.6f + sgH(i + 2) * h * 0.4f,3 + sgH(i + 3) * 12,2);}
var zoom=Mathf.Min(1,(float)t / 2.5f);var R=h * (0.16f + 0.06f * zoom);
var gg=(SG.ev.giggle != null ? t - SG.ev.giggle : -1);
var sh=((gg >= 0 && gg < 0.8f) ? Mathf.Sin(gg * 60) * 2 : 0);
var jg=(SG.ev.jingle != null ? t - SG.ev.jingle : -1);
sgMaskDraw(c,w * 0.5f + sh,h * 0.42f,R,-0.12f + Mathf.Sin(t * 0.3f) * 0.02f,(gg >= 0 ? Mathf.Min(1,gg) : 0.15f),t);
c.fillCol="#24201f";
c.beginPath();
c.ellipse(w * 0.5f,h * 0.42f + R * 1.02f,R * 1.1f,R * 0.25f,0,0,TAU);
c.fill();
c.fillCol="rgba(220,210,200,.4)";
for(int i=0;i < 30;i++){c.fillRect((sgH(i) * w + t * 6 * (1 + sgH(i + 4))) % w,sgH(i + 5) * h * 0.6f + Mathf.Sin(t + i) * 8,1.5f,1.5f);}
if((jg >= 0 && jg < 4)){c.font="italic " + jround(h * 0.04f) + "px Georgia,serif";c.textAlign="center";c.fillCol="rgba(220,200,160," + Mathf.Max(0,0.6f - jg * 0.15f) + ")";var notes="♪ ♫ ♪";c.fillText(notes,w * 0.3f + Mathf.Sin(jg * 2) * 10,h * 0.3f - jg * 12);}
sgVignette(c,w,h,0.8f);
        }
        // [za_v372story.js]
        public static void sgCard(Cv c, float w, float h, float t, float dt)
        {
c.fillCol="#000";
c.fillRect(0,0,w,h);
var a1=Mathf.Min(1,(float)t / 1.2f);var fl=((Mathf.Sin(t * 17) > 0.93f && t < 3) ? 0.4f : 1);
sgMaskDraw(c,w * 0.5f,h * 0.3f,h * 0.12f,0,0.4f,t);
c.fillCol="rgba(0,0,0," + (1 - Mathf.Min(1,t / 2f) * 0.75f) + ")";
c.fillRect(0,0,w,h * 0.5f);
c.textAlign="center";
c.textBaseline="middle";
c.font="bold " + jround(h * 0.055f) + "px Georgia,serif";
c.fillCol="rgba(200,170,120," + a1 * fl + ")";
c.fillText("Сезон 3. Остатки прошлого.",w / 2f,h * 0.56f);
c.font="italic " + jround(h * 0.045f) + "px Georgia,serif";
c.fillCol="rgba(230,90,90," + Mathf.Max(0,Mathf.Min(1,(t - 0.9f) / 1f)) + ")";
c.fillText("Скоро…",w / 2f,h * 0.66f);
c.font=jround(h * 0.034f) + "px sans-serif";
c.fillCol="rgba(200,190,180," + Mathf.Max(0,Mathf.Min(1,(t - 1.8f) / 1f)) * 0.85f + ")";
c.fillText("Продолжение следует",w / 2f,h * 0.77f);
c.textBaseline="alphabetic";
sgVignette(c,w,h,0.6f);
        }
        // [za_v372story.js]
        public static float sgLoopNoise(float f, string type, float q, float v)
        {
var c=AU.ctx;
var s=c.createBufferSource();
s.buffer=AU.nb;
s.loop=true;
var fl=c.createBiquadFilter();
fl.type=type;
fl.frequency.value=f;
fl.Q.value=q;
var g=c.createGain();
g.gain.value=0.0001f;
s.connect(fl);
fl.connect(g);
g.connect(SG.aud.m);
s.start();
SG.aud.src.Add(s);
return g;
        }
        // [za_v372story.js]
        public static void sgStartAudio()
        {
sgStopAudio();
if(!jt(AU.ctx)){return;}
var c=AU.ctx;
var m=c.createGain();
m.gain.value=1;
m.connect(AU.sfx);
SG.aud=new O_aud{m=m,src=new List<object>(),rain=null,fire=null,wind=null,siren=null,crk=0};
SG.aud.rain=sgLoopNoise(2600,"bandpass",0.5f);
SG.aud.wind=sgLoopNoise(380,"lowpass",0.8f);
SG.aud.fire=sgLoopNoise(700,"lowpass",0.6f);
var o=c.createOscillator();
o.type="triangle";
o.frequency.value=700;
var lfo=c.createOscillator();
lfo.frequency.value=0.35f;
var lg=c.createGain();
lg.gain.value=260;
lfo.connect(lg);
lg.connect(o.frequency);
var sg=c.createGain();
sg.gain.value=0.0001f;
var lp=c.createBiquadFilter();
lp.type="lowpass";
lp.frequency.value=1500;
o.connect(lp);
lp.connect(sg);
sg.connect(m);
o.start();
lfo.start();
SG.aud.src.Add(o,lfo);
SG.aud.siren=sg;
        }
        // [za_v372story.js]
        public static void sgStopAudio()
        {
var A=SG.aud;
if(!jt(A)){return;}
SG.aud=null;
try{var t=AU.now();A.m.gain.setTargetAtTime(0.0001f,t,0.15f);setTimeout(()=>{jeach(A.src,(s)=>{try{s.stop();}catch(System.Exception e){}});try{A.m.disconnect();}catch(System.Exception e){}},600);}catch(System.Exception e){}
        }
        // [za_v372story.js]
        public static void sgSet(Gen g, float v)
        {
if(jt(g)){g.gain.setTargetAtTime(Mathf.Max(0.0001f,v),AU.now(),0.4f);}
        }
        // [za_v372story.js]
        public static void sgAudioTick(float dt)
        {
var A=SG.aud;
if(!jt(A)){return;}
var s=SG.scene;
sgSet(A.rain,(s == "storm" ? 0.16f : (s == "glitch" ? 0.05f : (s == "fire" ? 0.04f : 0))));
sgSet(A.wind,((s == "grave" || s == "graveEnd") ? 0.07f : ((s == "ruins" || s == "mask") ? 0.05f : (s == "dawn" ? 0.04f : (s == "storm" ? 0.05f : 0.0001f)))));
sgSet(A.fire,(s == "fire" ? 0.12f : (s == "ruins" ? 0.015f : 0)));
sgSet(A.siren,((s == "fire" && SG.ev.siren != null) ? 0.03f : 0));
if(s == "fire"){A.crk-=dt;if(A.crk <= 0){A.crk=0.04f + random() * 0.18f;AU.noise(0.03f,0.05f + random() * 0.08f,new JO{{"f",1800 + random() * 2500},{"q",3}});}}
if((s == "storm" && random() < dt * 0.12f)){sgThunder(0.25f);}
if((s == "grave" && random() < dt * 0.05f)){sgCaw();}
        }
        // [za_v372story.js]
        public static void sgThunder(float v)
        {
AU.noise(2.8f,v,new JO{{"f",240},{"slide",60},{"type","lowpass"},{"attack",0.05f}});
AU.tone(42,1.8f,"sine",v * 0.6f,new JO{{"slide",30},{"attack",0.05f}});
        }
        // [za_v372story.js]
        public static void sgCaw()
        {
for(int i=0;i < 2;i++){AU.noise(0.16f,0.03f,new JO{{"f",1300},{"q",4},{"delay",i * 0.25f},{"slide",900}});AU.tone(560,0.14f,"sawtooth",0.01f,new JO{{"delay",i * 0.25f},{"slide",420},{"lp",1600}});}
        }
        // [za_v372story.js]
        public static void sgJingle()
        {
var N=new float[]{784,659,698,587,659,523,0,494,466,440};
jeach(N,(f,i)=>{if(!jt(f)){return;}var d=i * 0.26f * (1 + i * 0.06f);AU.tone(f * (1 - i * 0.012f),0.5f,"triangle",0.05f,new JO{{"delay",d},{"attack",0.003f}});AU.tone(f * 2 * (1 - i * 0.012f),0.25f,"sine",0.012f,new JO{{"delay",d}});});
AU.noise(0.12f,0.04f,new JO{{"f",3000},{"q",6},{"delay",3.2f}});
        }
        // [za_v372story.js]
        public static void sgEvent(float e)
        {
if(!jt(AU.ctx)){return;}
if(e == "strike"){AU.noise(0.4f,0.35f,new JO{{"f",3500},{"q",0.6f}});sgThunder(0.45f);AU.noise(1.2f,0.08f,new JO{{"f",5000},{"q",2},{"delay",0.2f}});}else {if(e == "glitch"){AU.tone(60,1.2f,"square",0.05f,new JO{{"slide",120},{"lp",500}});AU.tone(880,0.12f,"square",0.03f,new JO{{"delay",0.6f}});AU.tone(880,0.12f,"square",0.03f,new JO{{"delay",1.0f}});}else {if(e == "ignite"){AU.noise(1.4f,0.25f,new JO{{"f",400},{"slide",2400},{"type","lowpass"},{"attack",0.2f}});}else {if(e == "dig"){AU.noise(0.6f,0.06f,new JO{{"f",900},{"q",1},{"attack",0.1f}});}else {if(e == "mask"){jmRattle(0.08f);}else {if(e == "giggle"){try{jmGiggle();}catch(System.Exception x){}}else {if(e == "jingle"){sgJingle();}else {if(e == "card"){AU.tone(55,3,"sawtooth",0.05f,new JO{{"lp",300},{"attack",0.4f}});setTimeout(()=>{if(jt(SG.on)){try{jmGiggle();}catch(System.Exception x){}}},1600);}}}}}}}}
        }
        // [za_v372story.js] patch 1
        public static void renderMenuV3__1()
        {
renderMenuV3__0();
sgDot();
        }
        public static void __init_za_v372story_js()
        {
            try{LORE.Add(new JO{{"t","У могилы"},{"p",SG_LORE_P.SelectL((x,i)=>(jt(i) ? "<span class=\"lq\">" + x + "</span>" : x))}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("mSg")).addEventListener("click",()=>{AU.init();sgOpen("menu");});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("lobSg")).addEventListener("click",()=>{AU.init();sgOpen("lobby");});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sgBack")).addEventListener("click",()=>{AU.click();sgClose();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sgSkip")).addEventListener("click",(e)=>{e.stopPropagation();AU.click();if(((jt(SG_CH[SG.ch]) && jt(SG_CH[SG.ch].beats.Any((b)=>b.ev == "card"))) && jt(SG.on))){var i=SG_CH[SG.ch].beats.findIndex((b)=>b.ev == "card");if(SG.beat < i){SG.beat=i - 1;sgNext();return;}}sgFinish(true);});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sgCv")).addEventListener("pointerdown",(e)=>{e.preventDefault();sgTap();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var _gb=window.__gameBack;window.__gameBack=()=>{if(mode == "sg"){if(jt(SG.on)){(S_("sgSkip")).click();}else {sgClose();}return;}{_gb();return;}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.ZK_SG=new O_ZK_SG{SG=SG,SG_CH=SG_CH,sgOpen=sgOpen,sgPlay=sgPlay,sgNext=sgNext,sgData=sgData,sgClose=sgClose,sgFinish=sgFinish};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
