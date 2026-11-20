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
        // [z3_v35records.js]
        public static string REC_CC="Kevin MacLeod (incompetech.com) · CC BY 4.0";
        // [z3_v35records.js]
        public static List<O_RECS_e> RECS=new List<O_RECS_e>{new O_RECS_e{id="m_mbox",proc="mbox",name="Заводная шкатулка",sub="Оригинальная мелодия главного меню",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",price=0,col="#c8a060",ic="♪"},new O_RECS_e{id="m_carousel",proc="carousel",name="Карусель в тумане",sub="Расстроенный вальс старой карусели",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",price=120,col="#c0504a",ic="♞"},new O_RECS_e{id="m_hum",proc="hum",name="Пустая пиццерия",sub="Гул ламп, капли и что-то в темноте",by="Windup Wonderland · процедурная (Web Audio)",lic="оригинал игры",price=100,col="#4a7a8a",ic="⚡"},new O_RECS_e{id="r_imbox",file=1,name="Industrial Music Box",sub="Шкатулка с двумя рядами зубцов",by="Kevin MacLeod",lic="CC BY 4.0",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100812",price=180,col="#8a8a9a",ic="⚙"},new O_RECS_e{id="r_weasel",file=1,name="Pop Goes the Weasel",sub="Тёмная версия детской песенки",by="Kevin MacLeod",lic="CC BY 4.0",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100724",price=200,col="#7a3a8a",ic="🎁"},new O_RECS_e{id="r_fairy",file=1,name="Fairytale Waltz",sub="Сказочный вальс, который не кончается",by="Kevin MacLeod",lic="CC BY 4.0",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100232",price=180,col="#5a8a5a",ic="✦"},new O_RECS_e{id="r_gone",file=1,name="Gone Beyond",sub="Шкатулка, которая перестала быть детской",by="Kevin MacLeod",lic="CC BY 4.0 · сокращено",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100752",price=220,col="#3a4a7a",ic="☾"},new O_RECS_e{id="r_rag",file=1,name="Fig Leaf Rag (distressed)",sub="Регтайм С. Джоплина на старой пластинке",by="Kevin MacLeod (муз. Scott Joplin, общ. достояние)",lic="CC BY 4.0 · сокращено",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1100702",price=250,col="#b08a3a",ic="♫"},new O_RECS_e{id="r_carnies",file=1,name="Waltz of the Carnies",sub="Жуткий цирковой вальс",by="Kevin MacLeod",lic="CC BY 4.0 · сокращено",src="https://incompetech.com/music/royalty-free/index.html?isrc=USUAN1400040",price=300,col="#a03040",ic="🎪"}};
        // [z3_v35records.js]
        public static Dictionary<string,object> RECMAP=new Dictionary<string,object>{};
        // [z3_v35records.js]
        public static HashSet<string> REC_MODES=new HashSet<object>(new string[]{"menu","lobby","coll","profile","shop","pass","ach","settings","stats","about","story","hallo"});
        // [z3_v35records.js]
        public static float REC_FILE_V=0.27f;
        // [z3_v35records.js]
        public static O_REC REC=new O_REC{g=null,el=null,es=null,cur=null,on=false,p=null,urls=new O_urls{},loading=new O_loading{},preview=null,blocked=false,err=new O_err{},stopTO=0,spin=0};
        // [z3_v35records.js]
        public static bool recOwned(string id)
        {
return jor(id == "m_mbox",S.own.records.Contains(id));
        }
        // [z3_v35records.js]
        public static float recList()
        {
return RECS.WhereL((r)=>recOwned(r.id));
        }
        // [z3_v35records.js]
        public static void recFix()
        {
if(!jt((S.own.records is System.Collections.IList))){S.own.records=new List<string>{"m_mbox"};}
if(!jt(S.own.records.Contains("m_mbox"))){S.own.records.Unshift("m_mbox");}
if((!jt(RECMAP[S.set.rec]) || !jt(recOwned(S.set.rec)))){S.set.rec="m_mbox";}
        }
        // [z3_v35records.js]
        public static string recNode()
        {
if(!jt(AU.ctx)){return null;}
if(!jt(REC.g)){REC.g=AU.ctx.createGain();REC.g.gain.value=0.0001f;REC.g.connect(AU.amb);}
return REC.g;
        }
        // [z3_v35records.js]
        public static string recTarget()
        {
return (jt(REC.preview) ? REC.preview.id : S.set.rec);
        }
        // [z3_v35records.js]
        public static bool recWant()
        {
return ((((!(!jt(AU.ctx)) && AU.ctx.state != "closed") && (jt(S.set.recOn) || !(!jt(REC.preview)))) && jt(REC_MODES.has(mode))) && !jt(document.hidden));
        }
        // [z3_v35records.js]
        public static float recT(float f, float d, string type, float v, float o)
        {
return AU.tone(f,d,type,v,Obj_assign(new JO{{"dest",jand(REC.p,REC.p.g)}},jor(o,new JO{})));
        }
        // [z3_v35records.js]
        public static float recN(float d, float v, float o)
        {
return AU.noise(d,v,Obj_assign(new JO{{"dest",jand(REC.p,REC.p.g)}},jor(o,new JO{})));
        }
        // [z3_v35records.js]
        public static O_PROC PROC=new O_PROC{mbox=()=>{var s=new O_s{step=0,next=AU.now() + 0.15f,loop=0};s.tick=()=>{var now=AU.now();while(s.next < now + 0.3f){var L=jlen(MB_MEL);var i=s.step % L;var n=MB_MEL[i];var slow=((s.loop % 2 == 1 && i >= L - 10) ? 1 + (i - (L - 10)) * 0.07f : 1);var d=Mathf.Max(0,s.next - now);var det=(slow > 1 ? -(slow - 1) * 90 : rnd(-8,8));if(n >= 0){var f=MB_SCALE[n] / 2f;recT(f,1.4f,"triangle",0.055f,new JO{{"attack",0.003f},{"det",det},{"delay",d}});recT(f * 2,0.6f,"sine",0.014f,new JO{{"attack",0.003f},{"delay",d},{"det",det}});}if(i % 4 == 0){recT(110 * ((i % 8 == 0 ? 1 : 0.75f)),1.8f,"sine",0.03f,new JO{{"attack",0.01f},{"delay",d}});}s.next+=0.42f * slow;s.step++;if(s.step % L == 0){if(s.loop % 2 == 1){for(int k=0;k < 9;k++){recN(0.02f,0.05f,new JO{{"f",3200},{"q",3},{"delay",s.next - now + 0.25f + k * 0.11f}});}s.next+=1.6f;}s.loop++;}}};return s;},carousel=()=>{var s=new O_s{beat=0,next=AU.now() + 0.15f,t0=AU.now()};float B=0.36f;var CH=new[]{new float[]{0,3,7},new float[]{-4,0,3},new float[]{-7,-4,0},new float[]{-5,-1,2},new float[]{0,3,7},new float[]{-4,0,3},new float[]{-5,-1,2},new float[]{0,3,7}};var MEL=new[]{new[]{new float[]{7,2},new float[]{3,1}},new[]{new float[]{8,2},new float[]{3,1}},new[]{new float[]{5,1},new float[]{8,1},new float[]{12,1}},new[]{new float[]{11,2},new float[]{7,1}},new[]{new float[]{12,2},new float[]{7,1}},new[]{new float[]{8,1},new float[]{7,1},new float[]{5,1}},new[]{new float[]{2,1},new float[]{-1,1},new float[]{2,1}},new[]{new float[]{0,3}}};float F(float n)=>440 * Mathf.Pow(2,n / 12f);s.tick=()=>{var now=AU.now();while(s.next < now + 0.3f){var bar=Mathf.Floor(s.beat / 3f) % 8;var b=s.beat % 3;var pass=Mathf.Floor(s.beat / 24f);var d=Mathf.Max(0,s.next - now);var wob=Mathf.Sin((s.next - s.t0) * 0.55f) * 22 + Mathf.Sin((s.next - s.t0) * 2.1f) * 6;var ch=CH[bar];if(b == 0){recT(F(ch[0] - 24),0.5f,"sawtooth",0.05f,new JO{{"lp",420},{"delay",d},{"det",wob}});recT(F(ch[0] - 24),0.6f,"sine",0.06f,new JO{{"delay",d},{"det",wob}});}else {recT(F(ch[1] - 12),0.2f,"square",0.018f,new JO{{"lp",1300},{"delay",d},{"det",wob}});recT(F(ch[2] - 12),0.2f,"square",0.016f,new JO{{"lp",1300},{"delay",d},{"det",wob}});}float acc=0;foreach(var (n,len) in MEL[bar]){if(acc == b){var nn=n - ((jt(pass % 2) ? 12 : 0));if((jt(pass % 2) && (s.beat * 7 + bar) % 11 == 3)){nn+=1;}recT(F(nn),len * B * 0.95f,"triangle",0.05f,new JO{{"attack",0.01f},{"delay",d},{"det",wob + rnd(-6,6)}});recT(F(nn),len * B * 0.8f,"square",0.012f,new JO{{"lp",2400},{"delay",d},{"det",wob + 9}});}acc+=len;}if((b == 0 && bar % 2 == 0)){recN(0.05f,0.012f,new JO{{"f",5000},{"q",2},{"delay",d}});}s.next+=B * (1 + 0.03f * Mathf.Sin((s.next - s.t0) * 0.4f));s.beat++;if(s.beat % 48 == 0){s.next+=B * 2;}}};return s;},hum=()=>{var c=AU.ctx;var s=new O_s{nodes=new List<Ent>{},ev=new O_ev{drip=2,servo=9,clang=20,box=28,steps=45},t=0};var g=REC.p.g;float add(float o,float v,float lp){var gg=c.createGain();gg.gain.value=v;var n=o;if(jt(lp)){var f=c.createBiquadFilter();f.type="lowpass";f.frequency.value=lp;o.connect(f);n=f;}n.connect(gg);gg.connect(g);o.start();s.nodes.Add(o);return gg;}Ent osc(string type,float f){var o=c.createOscillator();o.type=type;o.frequency.value=f;return o;}add(osc("sine",60),0.024f);add(osc("sine",120),0.013f);add(osc("square",180),0.006f,500);add(osc("sawtooth",55),0.03f,170);add(osc("sawtooth",55.35f),0.03f,170);add(osc("sawtooth",82.4f),0.012f,200);var ns=c.createBufferSource();ns.buffer=AU.nb;ns.loop=true;var bp=c.createBiquadFilter();bp.type="bandpass";bp.frequency.value=2600;bp.Q.value=9;ns.connect(bp);var bz=c.createGain();bz.gain.value=0.012f;bp.connect(bz);bz.connect(g);ns.start();s.nodes.Add(ns);s.bz=bz;s.tick=(dt)=>{s.t+=dt;var t=AU.now();if(random() < dt * 0.25f){bz.gain.setValueAtTime(0.002f,t);bz.gain.setValueAtTime(0.03f,t + 0.05f);bz.gain.setValueAtTime(0.004f,t + 0.09f);bz.gain.setTargetAtTime(0.012f,t + 0.12f,0.1f);}var E=s.ev;foreach(var k in keys(E)){E[k]-=dt;}if(E.drip <= 0){E.drip=rnd(1.8f,5.5f);var f=rnd(1100,1700);recT(f,0.09f,"sine",0.03f,new JO{{"slide",f * 0.55f}});if(random() < 0.4f){recT(f * 0.9f,0.08f,"sine",0.015f,new JO{{"slide",f * 0.5f},{"delay",0.22f}});}}if(E.servo <= 0){E.servo=rnd(11,24);var f=rnd(150,230);recT(f,0.5f,"sawtooth",0.016f,new JO{{"slide",f * rnd(1.3f,1.9f)},{"lp",700}});recN(0.4f,0.01f,new JO{{"f",1800},{"q",4}});}if(E.clang <= 0){E.clang=rnd(24,45);for(int i=0;i < 4;i++){recT(rnd(85,100),0.6f,"square",(float)0.03f / (i + 1),new JO{{"lp",320},{"delay",i * 0.17f}});recN(0.3f,(float)0.04f / (i + 1),new JO{{"f",500},{"type","lowpass"},{"delay",i * 0.17f}});}}if(E.box <= 0){E.box=rnd(30,55);jeach(new float[]{659,622,523,494},(f,i)=>recT(f / 2f,1.2f,"triangle",0.012f,new JO{{"lp",1100},{"det",-35},{"delay",i * 0.55f}}));}if(E.steps <= 0){E.steps=rnd(50,80);for(int i=0;i < 4;i++){recT(62,0.22f,"sine",0.035f,new JO{{"slide",36},{"delay",i * 0.75f}});recN(0.12f,0.015f,new JO{{"f",260},{"type","lowpass"},{"delay",i * 0.75f}});}}};s.stop=()=>{jeach(s.nodes,(n)=>{try{n.stop(AU.now() + 0.6f);}catch(System.Exception e){}});};return s;}};
        // [z3_v35records.js]
        public static float recB64ToUrl(string id)
        {
var b=jand(window.WWREC,window.WWREC[id]);
if(!jt(b)){return null;}
var bin=atob(b);
var u=new Uint8Array(jlen(bin));
for(int i=0;i < jlen(bin);i++){u[i]=bin.charCodeAt(i);}
REC.urls[id]=URL.createObjectURL(new Blob(new float[]{u},new JO{{"type","audio/mpeg"}}));
/*DELETE*/window.WWREC[id];
return REC.urls[id];
        }
        // [z3_v35records.js]
        public static void recLoad(string id)
        {
if((jt(REC.urls[id]) || jt(REC.loading[id]))){return;}
REC.loading[id]=true;
REC.err[id]=false;
var s=document.createElement("script");
s.src="music/" + id + ".js";
s.async=true;
s.onerror=(_e)=>{REC.loading[id]=false;REC.err[id]=true;s.remove();if(REC.cur == id){toast("Пластинка не загрузилась",1600);}recUI();};
s.onload=(_e)=>s.remove();
document.head.appendChild(s);
recUI();
        }
        // [z3_v35records.js]
        public static float recEl()
        {
if(jt(REC.el)){return REC.el;}
var a=new Audio();
a.preload="auto";
a.loop=false;
REC.el=a;
try{REC.es=AU.ctx.createMediaElementSource(a);REC.fg=AU.ctx.createGain();REC.fg.gain.value=REC_FILE_V;REC.es.connect(REC.fg);REC.fg.connect(recNode());}catch(System.Exception e){REC.es=null;}
a.addEventListener("ended",()=>{if(jt(REC.preview)){REC.preview=null;REC.cur=null;REC.on=false;recUI();return;}recNext(1,true);});
return a;
        }
        // [z3_v35records.js]
        public static void recSetElVol()
        {
if((jt(REC.el) && !jt(REC.es))){REC.el.volume=clamp(S.set.mus * REC_FILE_V,0,1);}
        }
        // [z3_v35records.js]
        public static void recStopSrc()
        {
if(jt(REC.p)){var p=REC.p;REC.p=null;try{p.g.gain.setTargetAtTime(0.0001f,AU.now(),0.12f);}catch(System.Exception e){}if((jt(p.s) && jt(p.s.stop))){p.s.stop();}setTimeout(()=>{try{p.g.disconnect();}catch(System.Exception e){}},900);}
if((jt(REC.el) && !jt(REC.el.paused))){REC.el.pause();}
        }
        // [z3_v35records.js]
        public static void recStart(string id, float keepPos)
        {
var r=RECMAP[id];
if((!jt(r) || !jt(recNode()))){return;}
var g=REC.g;var t=AU.now();
clearTimeout(REC.stopTO);
if((REC.cur != id || !jt(keepPos))){recStopSrc();}
REC.cur=id;
REC.on=true;
g.gain.cancelScheduledValues(t);
g.gain.setValueAtTime(Mathf.Max(0.0001f,g.gain.value),t);
g.gain.linearRampToValueAtTime(1,t + 0.8f);
if(jt(r.proc)){if(jt(REC.p)){return;}var pg=AU.ctx.createGain();pg.gain.value=1;pg.connect(g);REC.p=new O_p{g=pg,s=null};REC.p.s=/*CALL*/PROC[r.proc]();return;}
var url=REC.urls[id];
if(!jt(url)){recLoad(id);return;}
var a=recEl();
recSetElVol();
if(a.dataset.id != id){a.src=url;a.dataset.id=id;if(jt(REC.preview)){a.addEventListener("loadedmetadata",()=>{if((jt(REC.preview) && jt(a.duration))){a.currentTime=a.duration * 0.3f;}},new JO{{"once",true}});}}
var pr=a.play();
REC.blocked=false;
if((jt(pr) && jt(pr.@catch))){pr.@catch(()=>{REC.blocked=true;REC.on=false;recUI();});}
        }
        // [z3_v35records.js]
        public static void recPause()
        {
REC.on=false;
if(!jt(REC.g)){return;}
var t=AU.now();
REC.g.gain.cancelScheduledValues(t);
REC.g.gain.setValueAtTime(Mathf.Max(0.0001f,REC.g.gain.value),t);
REC.g.gain.linearRampToValueAtTime(0.0001f,t + 0.35f);
clearTimeout(REC.stopTO);
REC.stopTO=setTimeout(()=>{if(!jt(REC.on)){if(jt(REC.p)){recStopSrc();}else {if((jt(REC.el) && !jt(REC.el.paused))){REC.el.pause();}}}},420);
        }
        // [z3_v35records.js]
        public static void recSelect(string id, float play)
        {
if(!jt(recOwned(id))){return;}
REC.preview=null;
S.set.rec=id;
if(play != false){S.set.recOn=true;}
save();
if((jt(REC.on) || jt(S.set.recOn))){REC.on=false;if(REC.cur != id){recStopSrc();REC.cur=null;}}
recUI();
        }
        // [z3_v35records.js]
        public static void recNext(float dir, float auto)
        {
var L=recList();
if(!jt(jlen(L))){return;}
var i=L.findIndex((r)=>r.id == S.set.rec);
i=(i + (jor(dir,1)) + jlen(L)) % jlen(L);
if((jt(auto) && jlen(L) == 1)){if(jt(REC.el)){REC.el.currentTime=0;REC.el.play().@catch(()=>{});}return;}
recSelect(L[i].id,true);
        }
        // [z3_v35records.js]
        public static void recToggle()
        {
AU.init();
if(jt(REC.preview)){REC.preview=null;S.set.recOn=true;}else {S.set.recOn=!jt(S.set.recOn);}
save();
if(!jt(S.set.recOn)){recPause();}
recUI();
        }
        // [z3_v35records.js]
        public static void recPreview(string id)
        {
AU.init();
if((jt(REC.preview) && REC.preview.id == id)){REC.preview=null;recPause();REC.cur=null;recUI();return;}
recStopSrc();
REC.on=false;
REC.cur=null;
if(jt(REC.el)){REC.el.dataset.id="";}
REC.preview=new O_preview{id=id,t=16};
recUI();
        }
        // [z3_v35records.js]
        public static void recTick(float dt)
        {
if((!jt(S) || !jt(S.own))){return;}
if(!jt(REC.@fixed)){REC.@fixed=1;recFix();}
if(jt(REC.preview)){REC.preview.t-=dt;if((REC.preview.t <= 0 || !jt(REC_MODES.has(mode)))){REC.preview=null;recPause();REC.cur=null;recUI();}}
var want=recWant();var tg=recTarget();
if((jt(want) && AU.ctx.state == "running")){if((!jt(REC.on) || REC.cur != tg)){if(!jt(REC.blocked)){recStart(tg,REC.cur == tg);}}}else {if((!jt(want) && jt(REC.on))){recPause();}}
if(((jt(REC.on) && jt(REC.p)) && jt(REC.p.s))){REC.p.s.tick(dt);}
if(jt(REC.on)){REC.spin+=dt;}
        }
        // [z3_v35records.js]
        public static void drawVinyl(El cv, O_REC3_e r, float ang, float o)
        {
o=jor(o,new JO{});
var c=cv.getContext("2d");var W=cv.width;var H=cv.height;var s=Mathf.Min(W,H);
c.clearRect(0,0,W,H);
var R=s * 0.46f;var cx=W / 2f - ((jt(o.arm) ? s * 0.05f : 0));var cy=H / 2f;
if(jt(o.bg)){c.fillCol="#0a0709";c.fillRect(0,0,W,H);}
c.save();
c.translate(cx,cy);
c.fillCol="rgba(0,0,0,.55)";
c.beginPath();
c.arc(s * 0.012f,s * 0.02f,R,0,7);
c.fill();
var g=c.createRadialGradient(0,0,R * 0.2f,0,0,R);
g.addColorStop(0,"#1a1618");
g.addColorStop(1,"#060506");
c.fillCol=g;
c.beginPath();
c.arc(0,0,R,0,7);
c.fill();
c.lineWidth=Mathf.Max(0.5f,s * 0.004f);
for(float k=0.42f;k < 0.98f;k+=0.045f){c.strokeCol="rgba(255,255,255," + (0.035f + 0.03f * ((((int)(k * 100))) % 2)) + ")";c.beginPath();c.arc(0,0,R * k,0,7);c.stroke();}
c.rotate(jor(ang,0));
g=(jt(c.createConicGradient) ? c.createConicGradient(0,0,0) : null);
if(jt(g)){g.addColorStop(0,"rgba(255,255,255,0)");g.addColorStop(0.08f,"rgba(255,255,255,.13)");g.addColorStop(0.16f,"rgba(255,255,255,0)");g.addColorStop(0.5f,"rgba(255,255,255,0)");g.addColorStop(0.58f,"rgba(255,255,255,.1)");g.addColorStop(0.66f,"rgba(255,255,255,0)");g.addColorStop(1,"rgba(255,255,255,0)");c.fillCol=g;c.beginPath();c.arc(0,0,R * 0.98f,0,7);c.arc(0,0,R * 0.4f,0,7,true);c.fill();}
var lr=R * 0.38f;
c.fillCol=r.col;
c.beginPath();
c.arc(0,0,lr,0,7);
c.fill();
g=c.createRadialGradient(-lr * 0.3f,-lr * 0.3f,lr * 0.1f,0,0,lr);
g.addColorStop(0,"rgba(255,240,210,.18)");
g.addColorStop(1,"rgba(0,0,0,.35)");
c.fillCol=g;
c.beginPath();
c.arc(0,0,lr,0,7);
c.fill();
c.strokeCol="rgba(0,0,0,.4)";
c.lineWidth=Mathf.Max(0.6f,s * 0.006f);
c.beginPath();
c.arc(0,0,lr * 0.8f,0,7);
c.stroke();
c.fillCol="rgba(255,240,215,.85)";
c.textAlign="center";
c.textBaseline="middle";
c.font="bold " + jround(lr * 0.62f) + "px serif";
c.fillText(r.ic,0,-lr * 0.12f);
c.font=Mathf.Max(5,jround(lr * 0.2f)) + "px sans-serif";
c.fillCol="rgba(255,240,215,.6)";
c.fillText((jt(r.proc) ? "WW·REC" : "CC BY"),0,lr * 0.5f);
c.fillCol="#d8d0c0";
c.beginPath();
c.arc(0,0,Mathf.Max(1.2f,s * 0.014f),0,7);
c.fill();
c.restore();
if(jt(o.arm)){var px=W - s * 0.1f;var py=s * 0.12f;var on=o.armOn;var ex=(jt(on) ? cx + R * 0.62f : cx + R * 0.98f);var ey=(jt(on) ? cy + R * 0.08f : cy - R * 0.72f);c.lineCap="round";c.strokeCol="#8a8478";c.lineWidth=Mathf.Max(2,s * 0.03f);c.beginPath();c.moveTo(px,py);c.quadraticCurveTo(px + s * 0.02f,(py + ey) / 2f,ex,ey);c.stroke();c.fillCol="#b8b0a0";c.beginPath();c.arc(px,py,s * 0.05f,0,7);c.fill();c.fillCol="#2a2622";c.beginPath();c.arc(px,py,s * 0.022f,0,7);c.fill();c.save();c.translate(ex,ey);c.rotate((jt(on) ? 2.4f : 2.0f));c.fillCol="#5a5448";c.fillRect(-s * 0.025f,-s * 0.04f,s * 0.05f,s * 0.08f);c.restore();}
if(jt(o.@lock)){c.fillCol="rgba(0,0,0,.45)";c.fillRect(0,0,W,H);}
        }
        // [z3_v35records.js]
        public static void recUI__0()
        {
var b=S_("recBtn");
if(jt(b)){b.classList.toggle("on",!(!((jt(REC.on) || jt(REC.preview)))));}
var P=S_("recPanel");
if((jt(P) && !jt(P.classList.contains("hidden")))){recRender();}
if(((mode == "shop" && shopTab == "records") && jt(S_("shopGrid")))){recShopState();}
        }
        // [z3_v35records.js]
        public static void recOpen()
        {
AU.init();
AU.click();
recFix();
((S_("recPanel")).classList).remove("hidden");
recRender();
        }
        // [z3_v35records.js]
        public static void recClose()
        {
((S_("recPanel")).classList).add("hidden");
        }
        // [z3_v35records.js]
        public static void recRender__0()
        {
var r=jor(RECMAP[S.set.rec],RECS[0]);
var playing=(jt(S.set.recOn) && !jt(REC.preview));
(S_("recTitle")).textContent=r.name;
(S_("recSub")).textContent=r.sub;
(S_("recBy")).textContent=r.by + " · " + r.lic;
(S_("recPlay")).textContent=(jt(playing) ? "❚❚" : "▶");
(S_("recPlay")).title=(jt(playing) ? "Пауза" : "Играть");
var st=(jt(REC.loading[r.id]) ? "Пластинка загружается…" : (jt(REC.err[r.id]) ? "Не удалось загрузить пластинку" : (((jt(playing) && jt(AU.ctx)) && AU.ctx.state != "running") ? "Нажми куда-нибудь, чтобы зазвучало" : ((jt(playing) && jt(REC.blocked)) ? "Нажми ▶ ещё раз" : ""))));
(S_("recState")).textContent=st;
(S_("recVol")).value=jround(S.set.mus * 100);
var L=S_("recList");
L.innerHTML="";
foreach(var x in RECS){var own=recOwned(x.id);var d=el("div","recRow" + ((x.id == S.set.rec ? " cur" : "")) + ((jt(own) ? "" : " lk")));var cv=mkCv(44);drawVinyl(cv,x,0.6f,new JO{{"lock",!jt(own)}});d.appendChild(cv);d.appendChild(el("div","rt","<b>" + esc(x.name) + "</b><span>" + esc((jt(own) ? x.by : "В магазине · " + ((jt(x.pump) ? x.pump + " тыкв" : x.price + " монет")))) + "</span>"));d.appendChild(el("div","rs",(jt(own) ? (x.id == S.set.rec ? (jt(playing) ? "♪" : "▶") : "") : "🔒")));d.onclick=(_e)=>{AU.init();if(jt(own)){AU.click();recSelect(x.id,true);}else {toast("Эту пластинку можно купить в магазине",1400);}};L.appendChild(d);}
var cv=S_("recCv");
if(!jt(cv._reg)){cv._reg=1;regAnim(cv,(t)=>{var rr=jor(RECMAP[S.set.rec],RECS[0]);drawVinyl(cv,rr,REC.spin * 3.5f,new JO{{"arm",1},{"armOn",!(!((jt(REC.on) && !jt(REC.preview))))}});});}
        }
        // [z3_v35records.js]
        public static void recShopState()
        {
jeach(document.querySelectorAll("#shopGrid [data-rec]"),(b)=>{var on=(jt(REC.preview) && REC.preview.id == b.dataset.rec);b.textContent=(jt(on) ? "■ Стоп" : "▶ Послушать");b.classList.toggle("on",!(!jt(on)));});
        }
        // [z3_v35records.js]
        public static void recBuy(O_SHOP_BANNERS_e r)
        {
if(S.coins < r.price){toast("Не хватает монет");return;}
confirmBox("Купить пластинку «" + r.name + "» за " + r.price + " монет?",()=>{S.coins-=r.price;if(!jt(S.own.records.Contains(r.id))){S.own.records.Add(r.id);}S.stats.recBought=(jor(S.stats.recBought,0)) + 1;if((jt(REC.preview) && REC.preview.id == r.id)){REC.preview=null;}save();AU.chime();toast("Пластинка «" + r.name + "» теперь в проигрывателе!",1800);updCoins();renderShop();});
        }
        // [z3_v35records.js] patch 2
        public static void renderShop__2()
        {
if(shopTab != "records"){if(jt(S_("stRecords"))){((S_("stRecords")).classList).remove("on");}{renderShop__1();return;}}
jeach(new string[]{"Daily","Skins","Frames","Chars"},(k)=>((S_("st" + k)).classList).remove("on"));
((S_("stRecords")).classList).add("on");
recFix();
var g=S_("shopGrid");
g.innerHTML="";
var hd=el("div","recHd","Пластинки для проигрывателя в главном меню. Музыка звучит только в меню и лобби — в матче её нет. Купленное остаётся навсегда.");
g.appendChild(hd);
foreach(var r in RECS){var own=recOwned(r.id);var d=el("div","it rec" + ((jt(own) ? " on" : "")));var cv=mkCv(96);drawVinyl(cv,r,0.6f,new JO{{"bg",1}});d.appendChild(cv);d.appendChild(el("div","nm",esc(r.name)));d.appendChild(el("div","rby",esc(r.by)));d.appendChild(el("div","rlic",esc(r.lic)));var pv=el("button","btn alt small rpv","▶ Послушать");pv.dataset.rec=r.id;pv.onclick=(e)=>{e.stopPropagation();recPreview(r.id);recShopState();};d.appendChild(pv);if(jt(own)){d.appendChild(el("div","",((jt(r.price) || jt(r.pump)) ? "<b style=\"color:#7fff9a\">Уже есть</b>" : "<b style=\"color:#7fff9a\">Бесплатно</b>")));var p=el("button","btn small" + ((r.id == S.set.rec ? " dis" : "")),(r.id == S.set.rec ? "Стоит" : "Поставить"));p.onclick=(e)=>{e.stopPropagation();if(r.id != S.set.rec){AU.init();recSelect(r.id,true);renderShop();}};d.appendChild(p);}else {if(jt(r.pump)){d.appendChild(el("div","pr","<span class=\"pump-ico\"></span>" + r.pump + " тыкв"));var b=el("button","btn hallo small" + ((S.pumpkins < r.pump ? " dis" : "")),"Купить за тыквы");b.onclick=(e)=>{e.stopPropagation();recBuyPump(r);};d.appendChild(b);}else {d.appendChild(el("div","pr","<span class=\"coin-ico\"></span>" + r.price));var b=el("button","btn gold small" + ((S.coins < r.price ? " dis" : "")),"Купить");b.onclick=(e)=>{e.stopPropagation();recBuy(r);};d.appendChild(b);}}g.appendChild(d);}
recShopState();
        }
        // [z3_v35records.js] patch 1
        public static float setMode__1(float m)
        {
var r=setMode__0(m);
if((m != "menu" && jt(S_("recPanel")))){recClose();}
return r;
        }
        public static void __init_z3_v35records_js()
        {
            try{jeach(RECS,(r)=>RECMAP[r.id]=r);}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.wwRecLoaded=(id)=>{REC.loading[id]=false;recB64ToUrl(id);if((REC.cur == id && jt(REC.on))){recStart(id,true);}recUI();};}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("pointerdown",()=>{if(jt(REC.blocked)){REC.blocked=false;}},new JO{{"passive",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("stRecords")).addEventListener("click",()=>{shopTab="records";AU.click();renderShop();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recBtn")).addEventListener("click",(e)=>{e.stopPropagation();recOpen();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recPanel")).addEventListener("pointerdown",(e)=>{if(e.target.id == "recPanel"){recClose();}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recX")).addEventListener("click",recClose);}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recPlay")).addEventListener("click",()=>{AU.click();recToggle();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recNext")).addEventListener("click",()=>{AU.init();AU.click();recNext(1);});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recPrev")).addEventListener("click",()=>{AU.init();AU.click();recNext(-1);});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recShop")).addEventListener("click",()=>{recClose();shopTab="records";openShop();});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("recVol")).addEventListener("input",(e)=>{S.set.mus=e.target.value / 100f;AU.applyVol();recSetElVol();var m=S_("sMus");if(jt(m)){m.value=e.target.value;}clearTimeout(REC.vt);REC.vt=setTimeout(save,300);});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("sMus")).addEventListener("input",recSetElVol);}catch(Exception _ex){Debug.LogException(_ex);}
            try{/*CALL*/()=>{var p=S_("aboutMusic");if(!jt(p)){return;}var h="<b>Музыка (проигрыватель в меню):</b> «Заводная шкатулка», «Карусель в тумане» и «Пустая пиццерия» — оригинальные процедурные мелодии игры (Web Audio). ";h+=string.Join(". ",(RECS.WhereL((r)=>r.file)).SelectL((r)=>"«" + esc(r.name) + "» — Kevin MacLeod (incompetech.com), Licensed under Creative Commons: By Attribution 4.0 License (creativecommons.org/licenses/by/4.0/)" + ((jt(r.lic.Contains("сокращено")) ? "; для игры сокращено, сведено в моно" : "; сведено в моно")))) + ". «Fig Leaf Rag» — композиция Скотта Джоплина (общественное достояние), запись Kevin MacLeod.";p.innerHTML=h;}();}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var bc=S_("recBtnCv");regAnim(bc,()=>{var r=jor(jand(jand(S,S.set),RECMAP[S.set.rec]),RECS[0]);drawVinyl(bc,r,REC.spin * 3.5f,new JO{});});}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
