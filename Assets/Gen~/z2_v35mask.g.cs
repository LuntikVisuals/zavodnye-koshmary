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
        // [z2_v35mask.js]
        public static O_JM JM=new O_JM{x=0,y=0,R=0,ok=false,lay=0,cache=null,cKey="",slits=null,mouthY=0,px=-1,py=-1,pT=-99,eyes=new List<O_eyes_e>{new O_eyes_e{x=0,y=0},new O_eyes_e{x=0,y=0}},glow=0.6f,blinkT=0,nextBlink=9,lockA=0,lockV=0,shake=0,nextTwitch=0,lastGiggle=-999,menuT=0,cap="",capT=0,capN=0,flare=0,tapCd=0,giftAt=0};
        // [z2_v35mask.js]
        public static void jmPath(Cv c, float a, float b)
        {
c.beginPath();
c.moveTo(0,-b);
c.bezierCurveTo(a * 1.02f,-b,a * 1.06f,-b * 0.12f,a * 0.93f,b * 0.28f);
c.bezierCurveTo(a * 0.8f,b * 0.76f,a * 0.42f,b,0,b);
c.bezierCurveTo(-a * 0.42f,b,-a * 0.8f,b * 0.76f,-a * 0.93f,b * 0.28f);
c.bezierCurveTo(-a * 1.06f,-b * 0.12f,-a * 1.02f,-b,0,-b);
c.closePath();
        }
        // [z2_v35mask.js]
        public static O_jmSlit_r jmSlit(Cv p, float a, float b, float sd)
        {
var cx=sd * a * 0.44f;var cy=-b * 0.2f;var w=a * 0.27f;var rot=sd * 0.26f;
List<float> P(float x,float y)=>new float[]{cx + x * Mathf.Cos(rot) - y * Mathf.Sin(rot),cy + x * Mathf.Sin(rot) + y * Mathf.Cos(rot)};
var L=P(-w,0);var Rr=P(w,0);var T=P(0,-b * 0.2f);var T2=P(0,-b * 0.02f);
p.moveTo(L[0],L[1]);
p.quadraticCurveTo(T[0],T[1],Rr[0],Rr[1]);
p.quadraticCurveTo(T2[0],T2[1],L[0],L[1]);
p.closePath();
return new O_jmSlit_r{cx=(P(0,-b * 0.07f))[0],cy=(P(0,-b * 0.07f))[1],w=w,rot=rot};
        }
        // [z2_v35mask.js]
        public static O_jmBuild_r jmBuild(float R)
        {
var a=R * 0.7f;var b=R;var sc=DPR;var pad=R * 0.25f;
var cw=Mathf.Ceil((a * 2 + pad * 2) * sc);var ch=Mathf.Ceil((b * 2 + pad * 2) * sc);
var cv=document.createElement("canvas");
cv.width=cw;
cv.height=ch;
var c=cv.getContext("2d");
c.setTransform(sc,0,0,sc,cw / 2f,ch / 2f);
var Rn=mulberry(1335);
c.save();
c.translate(R * 0.06f,R * 0.09f);
c.filter="blur(" + Mathf.Max(2,R * 0.06f) + "px)";
c.fillCol="rgba(0,0,0,.75)";
jmPath(c,a * 1.02f,b * 1.02f);
c.fill();
c.restore();
c.filter="none";
c.save();
jmPath(c,a,b);
c.clip();
var g=c.createLinearGradient(-a,0,0,0);
g.addColorStop(0,"#5e4528");
g.addColorStop(0.6f,"#8a6a40");
g.addColorStop(1,"#7a5c36");
c.fillCol=g;
c.fillRect(-a - 2,-b - 2,a + 2,b * 2 + 4);
var st=Mathf.Max(1.6f,R * 0.035f);
for(var y=-b;y < b;y+=st){for(var x=-a;x < 0;x+=st){var o=jround((float)x / st) + jround((float)y / st) & 1;c.fillCol=(jt(o) ? "rgba(190,150,95," + (0.22f + Rn() * 0.18f) + ")" : "rgba(40,26,12," + (0.22f + Rn() * 0.2f) + ")");c.fillRect(x,y,(jt(o) ? st * 0.95f : st * 0.5f),(jt(o) ? st * 0.5f : st * 0.95f));}}
for(int i=0;i < R * 0.9f;i++){c.fillCol="rgba(" + ((Rn() < 0.5f ? "30,20,8" : "200,170,120")) + "," + (0.08f + Rn() * 0.14f) + ")";c.fillRect(-a + Rn() * a,-b + Rn() * b * 2,st * (0.5f + Rn() * 2),st * 0.4f);}
for(int i=0;i < 7;i++){var x=-a * 0.9f + Rn() * a * 0.85f;var y=-b * 0.8f + Rn() * b * 1.6f;var r=R * (0.06f + Rn() * 0.12f);var gg=c.createRadialGradient(x,y,0,x,y,r);gg.addColorStop(0,"rgba(30,18,8,.35)");gg.addColorStop(1,"rgba(30,18,8,0)");c.fillCol=gg;c.fillRect(x - r,y - r,r * 2,r * 2);}
g=c.createLinearGradient(0,0,a,0);
g.addColorStop(0,"#bda986");
g.addColorStop(1,"#9c8762");
c.fillCol=g;
c.fillRect(0,-b - 2,a + 2,b * 2 + 4);
c.strokeCol="rgba(90,70,45,.18)";
c.lineWidth=Mathf.Max(0.5f,R * 0.008f);
for(var d=-b * 2;d < b * 2;d+=st * 0.9f){c.beginPath();c.moveTo(0,d);c.lineTo(a,d + a * 0.6f);c.stroke();}
var pc=R * 0.15f;
float row=0;
for(var y=-b + pc * 0.3f;y < b;y+=pc * 0.62f, row++){for(var x=((jt(row % 2) ? pc * 0.5f : 0)) + pc * 0.2f;x < a + pc;x+=pc){c.save();c.translate(x,y);if(jt((row + jround((float)x / pc)) % 2)){c.rotate(0.5f);c.fillCol="rgba(98,62,36,.7)";c.beginPath();c.arc(0,0,pc * 0.15f,0.6f,TAU - 0.6f);c.arc(pc * 0.07f,0,pc * 0.11f,TAU - 0.9f,0.9f,true);c.closePath();c.fill();}else {c.fillCol="rgba(98,62,36,.55)";c.beginPath();c.arc(0,0,pc * 0.045f,0,TAU);c.fill();c.fillRect(-pc * 0.13f,-pc * 0.012f,pc * 0.06f,pc * 0.024f);c.fillRect(pc * 0.07f,-pc * 0.012f,pc * 0.06f,pc * 0.024f);}c.restore();}}
for(int i=0;i < 5;i++){var x=Rn() * a;var y=-b * 0.8f + Rn() * b * 1.6f;var r=R * (0.05f + Rn() * 0.1f);var gg=c.createRadialGradient(x,y,0,x,y,r);gg.addColorStop(0,"rgba(50,34,18,.28)");gg.addColorStop(1,"rgba(50,34,18,0)");c.fillCol=gg;c.fillRect(x - r,y - r,r * 2,r * 2);}
var sw=a * 0.3f;var pts=new List<object>();
for(int i=0;i <= 30;i++){var yy=-b * 0.3f + i / 30f * b * 1.12f;var v=(float)yy / b;var e=a * 1.0f * Mathf.Sqrt(Mathf.Max(0,1 - v * v)) * ((v > 0 ? 1 - 0.22f * v : 1));pts.Add(new float[]{Mathf.Max(a * 0.1f,e - sw * 0.72f),yy});}
void band(float o0,float o1,string col){c.fillCol=col;c.beginPath();jeach(pts,(_p0,i)=>{var (x,y)=_p0;return (jt(i) ? c.lineTo(x - sw * 0.5f + sw * o0,y) : c.moveTo(x - sw * 0.5f + sw * o0,y));});for(var i=jlen(pts) - 1;i >= 0;i--){c.lineTo(pts[i][0] - sw * 0.5f + sw * o1,pts[i][1]);}c.closePath();c.fill();}
band(0,0.34f,"#2c6e38");
band(0.34f,0.66f,"#9a1c24");
band(0.66f,1,"#2c6e38");
c.strokeCol="rgba(0,0,0,.13)";
c.lineWidth=Mathf.Max(0.4f,R * 0.006f);
for(int i=0;i < jlen(pts);i+=2){var (x,y)=pts[i];c.beginPath();c.moveTo(x - sw * 0.5f,y);c.lineTo(x + sw * 0.5f,y);c.stroke();}
c.strokeCol="rgba(0,0,0,.35)";
c.lineWidth=Mathf.Max(0.6f,R * 0.012f);
foreach(var o in new float[]{0,0.34f,0.66f,1}){c.beginPath();jeach(pts,(_p0,i)=>{var (x,y)=_p0;return (jt(i) ? c.lineTo(x - sw * 0.5f + sw * o,y) : c.moveTo(x - sw * 0.5f + sw * o,y));});c.stroke();}
for(int i=3;i < jlen(pts) - 2;i+=5){var (x,y)=pts[i];var r=sw * 0.2f;c.fillCol="rgba(0,0,0,.45)";c.beginPath();c.ellipse(x + r * 0.3f,y + r * 0.4f,r,r * 0.7f,0,0,TAU);c.fill();var sg=c.createRadialGradient(x - r * 0.35f,y - r * 0.35f,r * 0.1f,x,y,r);sg.addColorStop(0,"#6a5a50");sg.addColorStop(0.5f,"#241c18");sg.addColorStop(1,"#0c0806");c.fillCol=sg;c.beginPath();c.moveTo(x,y - r * 1.25f);c.lineTo(x + r,y + r * 0.6f);c.lineTo(x - r,y + r * 0.6f);c.closePath();c.fill();}
g=c.createRadialGradient(-a * 0.25f,-b * 0.35f,R * 0.1f,0,0,R * 1.15f);
g.addColorStop(0,"rgba(255,230,190,.10)");
g.addColorStop(0.55f,"rgba(0,0,0,0)");
g.addColorStop(1,"rgba(0,0,0,.62)");
c.fillCol=g;
c.fillRect(-a,-b,a * 2,b * 2);
var slits=new Path2D();
var e1=jmSlit(slits,a,b,-1);var e2=jmSlit(slits,a,b,1);
c.fillCol="#030202";
c.fill(slits);
c.strokeCol="rgba(20,10,4,.9)";
c.lineWidth=Mathf.Max(1,R * 0.035f);
c.stroke(slits);
c.strokeCol="rgba(230,200,150,.14)";
c.lineWidth=Mathf.Max(0.5f,R * 0.012f);
c.save();
c.translate(0,R * 0.022f);
c.stroke(slits);
c.restore();
var my=b * 0.42f;var mw=a * 0.42f;
c.strokeCol="rgba(25,14,6,.85)";
c.lineWidth=Mathf.Max(1,R * 0.03f);
c.beginPath();
c.moveTo(-mw,my);
c.quadraticCurveTo(-mw * 0.3f,my + R * 0.03f,0,my + R * 0.01f);
c.quadraticCurveTo(mw * 0.4f,my - R * 0.01f,mw,my + R * 0.015f);
c.stroke();
c.strokeCol="#2a1a10";
c.lineWidth=Mathf.Max(0.9f,R * 0.022f);
c.lineCap="round";
foreach(var x in new float[]{-0.8f,-0.5f,0.5f,0.8f}){var xx=x * mw;var j=(Rn() - 0.5f) * R * 0.02f;c.beginPath();c.moveTo(xx - R * 0.035f,my - R * 0.05f + j);c.lineTo(xx + R * 0.035f,my + R * 0.055f);c.moveTo(xx + R * 0.035f,my - R * 0.05f);c.lineTo(xx - R * 0.03f,my + R * 0.05f + j);c.stroke();}
c.lineCap="butt";
c.fillCol="#050302";
c.beginPath();
c.arc(-R * 0.07f,my,R * 0.022f,0,TAU);
c.arc(R * 0.07f,my,R * 0.022f,0,TAU);
c.fill();
c.restore();
c.strokeCol="rgba(30,18,8,.8)";
c.lineWidth=Mathf.Max(1,R * 0.022f);
c.beginPath();
for(int i=0;i <= 20;i++){var y=-b + i / 20f * b * 2;var x=Mathf.Sin(i * 1.7f) * R * 0.012f;if(jt(i)){c.lineTo(x,y);}else{c.moveTo(x,y);}}
c.stroke();
c.strokeCol="rgba(60,40,20,.9)";
c.lineWidth=Mathf.Max(0.7f,R * 0.014f);
for(var y=-b * 0.9f;y < b * 0.9f;y+=R * 0.11f){if(Mathf.Abs(y - b * 0.42f) < R * 0.08f){continue;}c.beginPath();c.moveTo(-R * 0.035f,y - R * 0.025f);c.lineTo(R * 0.035f,y + R * 0.025f);c.stroke();}
jmPath(c,a,b);
c.strokeCol="rgba(18,10,4,.9)";
c.lineWidth=Mathf.Max(1,R * 0.025f);
c.stroke();
c.strokeCol="rgba(120,92,56,.75)";
c.lineWidth=Mathf.Max(0.6f,R * 0.01f);
for(int i=0;i < 46;i++){var t0=0.5f + i / 46f;var an=PI * t0;var ex=Mathf.Cos(an) * a * 0.98f;var ey=Mathf.Sin(an) * b * 0.98f;if(ex > 0){continue;}var L=R * (0.02f + Rn() * 0.05f);c.beginPath();c.moveTo(ex,ey);c.lineTo(ex + Mathf.Cos(an + (Rn() - 0.5f)) * L,ey + Mathf.Sin(an + (Rn() - 0.5f)) * L);c.stroke();}
return new O_jmBuild_r{cv=cv,cw=cw,ch=ch,a=a,b=b,slits=slits,eyes=new List<O_eyes_e>{e1,e2},my=my};
        }
        // [z2_v35mask.js]
        public static void jmRattle(float v)
        {
if(!jt(AU.ctx)){return;}
for(int i=0;i < 4;i++){AU.noise(0.035f,v * (1 - i * 0.18f),new JO{{"f",rnd(2600,4200)},{"q",5},{"type","bandpass"},{"delay",i * rnd(0.05f,0.09f)}});AU.tone(rnd(1900,2500),0.03f,"square",v * 0.12f,new JO{{"delay",i * 0.07f},{"lp",3000}});}
AU.tone(160,0.12f,"sine",v * 0.5f,new JO{{"slide",110}});
        }
        // [z2_v35mask.js]
        public static void jmGiggle()
        {
if((!jt(AU.ctx) || S.set.snd <= 0.01f)){return;}
var n=4 + Mathf.Floor(random() * 3);var f0=rnd(205,240);
for(int i=0;i < n;i++){var d=i * rnd(0.105f,0.13f);var f=f0 * (1 - i * 0.035f);AU.tone(f,0.09f,"sawtooth",0.03f,new JO{{"delay",d},{"lp",520},{"attack",0.012f},{"slide",f * 0.86f},{"det",rnd(-15,15)}});AU.tone(f * 1.5f,0.07f,"triangle",0.008f,new JO{{"delay",d + 0.01f},{"lp",700},{"attack",0.01f}});AU.noise(0.08f,0.012f,new JO{{"f",1100},{"q",2.5f},{"delay",d},{"attack",0.01f}});}
AU.noise(0.5f,0.01f,new JO{{"f",600},{"q",0.8f},{"delay",n * 0.12f},{"attack",0.1f},{"type","lowpass"}});
JM.lastGiggle=JM.menuT;
JM.flare=Mathf.Max(JM.flare,0.6f);
        }
        // [z2_v35mask.js]
        public static void jmTwitch(float amp, float snd)
        {
JM.lockV+=amp * ((random() < 0.5f ? -1 : 1));
JM.shake=Mathf.Max(JM.shake,Mathf.Min(1,amp / 6f));
jmRattle(snd);
        }
        // [z2_v35mask.js]
        public static List<string> JM_LINES=new List<string>{"...","Замок держится. Пока."};
        // [z2_v35mask.js]
        public static void jmTap__0()
        {
if(JM.tapCd > 0){return;}
JM.tapCd=0.6f;
AU.init();
jmTwitch(5.5f,0.07f);
JM.flare=1;
S.stats.maskTaps=(jor(S.stats.maskTaps,0)) + 1;
JM.cap=(JM.capN == 0 ? "..." : JM_LINES[(random() < 0.55f ? 1 : 0)]);
JM.capN++;
JM.capT=2.8f;
if((!jt(S.stats.jesterGift) && !jt(JM.giftAt))){JM.giftAt=JM.menuT + 1.1f;}else {save();}
        }
        // [z2_v35mask.js]
        public static void jmUpdate__0(float dt, float t)
        {
JM.menuT+=dt;
JM.tapCd=Mathf.Max(0,JM.tapCd - dt);
JM.capT=Mathf.Max(0,JM.capT - dt);
JM.flare=Mathf.Max(0,JM.flare - dt * 0.8f);
JM.shake=Mathf.Max(0,JM.shake - dt * 3);
if(!jt(JM.nextTwitch)){JM.nextTwitch=JM.menuT + rnd(20,40);}
if(JM.menuT >= JM.nextTwitch){JM.nextTwitch=JM.menuT + rnd(20,40);jmTwitch(rnd(1.6f,2.6f),0.025f);if(((JM.menuT - JM.lastGiggle > 80 && JM.menuT > 25) && random() < 0.3f)){setTimeout(()=>{if(mode == "menu"){jmGiggle();}},450);}}
if((jt(JM.giftAt) && JM.menuT >= JM.giftAt)){JM.giftAt=0;jesterGift();}
var acc=-70 * JM.lockA - 3.2f * JM.lockV;
JM.lockV+=acc * dt;
JM.lockA+=JM.lockV * dt;
if((Mathf.Abs(JM.lockA) < 1e-4f && Mathf.Abs(JM.lockV) < 1e-3f)){JM.lockA=0;JM.lockV=0;}
JM.nextBlink-=dt;
if(JM.nextBlink <= 0){JM.nextBlink=rnd(7,16);JM.blinkT=0.18f;}
JM.blinkT=Mathf.Max(0,JM.blinkT - dt);
var C=JM.cache;
if(!jt(C)){return;}
var s=(float)JM.R / C.b;
var recent=(t - JM.pT < 4 && JM.px >= 0);
for(int i=0;i < 2;i++){var E=C.eyes[i];var ex=JM.x + E.cx * s;var ey=JM.y + E.cy * s;float dx=0;float dy=0;if(jt(recent)){dx=JM.px - ex;dy=JM.py - ey;var m=jor(hypot(dx,dy),1);var k=Mathf.Min(1,(float)m / (JM.R * 2.2f));dx=(float)dx / m * k;dy=(float)dy / m * k;}else {dx=Mathf.Sin(t * 0.23f) * 0.75f + Mathf.Sin(t * 0.61f + 1) * 0.25f;dy=Mathf.Sin(t * 0.37f) * 0.6f;}var tx=dx * E.w * 0.62f;var ty=dy * C.b * 0.03f;var f=1 - Mathf.Exp(-dt * ((jt(recent) ? 6 : 1.5f)));JM.eyes[i].x+=(tx - JM.eyes[i].x) * f;JM.eyes[i].y+=(ty - JM.eyes[i].y) * f;}
        }
        // [z2_v35mask.js]
        public static void jmDraw(float t, float dt)
        {
if((!jt(JM.ok) || !jt(JM.cache))){return;}
var C=JM.cache;var R=JM.R;var s=(float)R / C.b;var c=ctx;
c.save();
c.setTransform(DPR,0,0,DPR,0,0);
var fl=0.85f + 0.08f * Mathf.Sin(t * 1.1f) + ((random() < 0.015f ? -0.25f : 0));
var g=c.createRadialGradient(JM.x,JM.y - R * 0.3f,R * 0.2f,JM.x,JM.y,R * 1.9f);
g.addColorStop(0,"rgba(120,90,60," + jfixed(0.16f * fl,3) + ")");
g.addColorStop(1,"rgba(0,0,0,0)");
c.fillCol=g;
c.fillRect(JM.x - R * 2,JM.y - R * 2.2f,R * 4,R * 4.4f);
var nx=JM.x;var ny=JM.y - R * 1.3f;
var sway=Mathf.Sin(t * 0.5f) * 0.012f + JM.lockA * 0.04f;
var sh=JM.shake * Mathf.Sin(t * 60) * R * 0.012f;
c.strokeCol="rgba(60,46,30,.9)";
c.lineWidth=Mathf.Max(1,R * 0.018f);
c.beginPath();
c.moveTo(nx - C.a * s * 0.78f,JM.y - R * 0.55f);
c.lineTo(nx,ny);
c.lineTo(nx + C.a * s * 0.78f,JM.y - R * 0.55f);
c.stroke();
c.fillCol="#4a4038";
c.beginPath();
c.arc(nx,ny,Mathf.Max(1.5f,R * 0.035f),0,TAU);
c.fill();
c.fillCol="rgba(255,230,200,.25)";
c.fillRect(nx - R * 0.02f,ny - R * 0.02f,R * 0.02f,R * 0.015f);
c.save();
c.translate(JM.x + sh,JM.y);
c.rotate(sway);
c.drawImage(C.cv,(float)(-C.cw) / DPR / 2f * s,(float)(-C.ch) / DPR / 2f * s,(float)C.cw / DPR * s,(float)C.ch / DPR * s);
c.scaleBy(s,s);
var dim=0.4f - (float)(0.1f * (fl - 0.85f)) / 0.08f;
{var vg=c.createLinearGradient(0,-C.b,0,C.b);vg.addColorStop(0,"rgba(0,0,0,0)");vg.addColorStop(1,"rgba(0,0,0,.35)");c.fillCol=vg;jmPath(c,C.a,C.b);c.fill();}
if(dim > 0.01f){c.fillCol="rgba(0,0,0," + jfixed(Mathf.Max(0,Mathf.Min(0.62f,dim)),3) + ")";jmPath(c,C.a,C.b);c.fill();}
var ga=(0.5f + 0.12f * Mathf.Sin(t * 0.8f) + JM.flare * 0.4f) * ((JM.blinkT > 0 ? 0.15f : 1));
c.save();
c.clip(C.slits);
for(int i=0;i < 2;i++){var E=C.eyes[i];var P=JM.eyes[i];var x=E.cx + P.x;var y=E.cy + P.y;var r=C.b * 0.075f;var eg=c.createRadialGradient(x,y,0,x,y,r);eg.addColorStop(0,"rgba(255,226,170," + jfixed(0.95f * ga,3) + ")");eg.addColorStop(0.2f,"rgba(255,150,70," + jfixed(0.5f * ga,3) + ")");eg.addColorStop(0.55f,"rgba(150,40,20," + jfixed(0.12f * ga,3) + ")");eg.addColorStop(1,"rgba(120,20,10,0)");c.fillCol=eg;c.fillRect(x - r,y - r,r * 2,r * 2);}
c.restore();
var L=C.b * 0.11f;var my=C.my;
c.save();
c.translate(0,my - L * 0.15f);
c.rotate(JM.lockA);
c.strokeCol="#7c8086";
c.lineWidth=L * 0.32f;
c.beginPath();
c.arc(0,L * 0.55f,L * 0.62f,PI * 1.02f,TAU - 0.02f);
c.stroke();
c.strokeCol="rgba(255,255,255,.25)";
c.lineWidth=L * 0.1f;
c.beginPath();
c.arc(0,L * 0.55f,L * 0.62f,PI * 1.15f,PI * 1.45f);
c.stroke();
var lg=c.createLinearGradient(-L,0,L,0);
lg.addColorStop(0,"#5a3e12");
lg.addColorStop(0.45f,"#a8802e");
lg.addColorStop(1,"#4a3008");
c.fillCol=lg;
rrect(c,-L * 0.95f,L * 0.5f,L * 1.9f,L * 1.55f,L * 0.22f);
c.fill();
c.strokeCol="rgba(20,12,2,.8)";
c.lineWidth=L * 0.08f;
c.stroke();
c.fillCol="rgba(255,230,160,.18)";
c.fillRect(-L * 0.8f,L * 0.6f,L * 1.6f,L * 0.18f);
c.fillCol="#160c02";
c.beginPath();
c.arc(0,L * 1.08f,L * 0.2f,0,TAU);
c.fill();
c.fillRect(-L * 0.07f,L * 1.1f,L * 0.14f,L * 0.48f);
c.fillCol="rgba(120,60,20,.35)";
c.beginPath();
c.arc(L * 0.5f,L * 1.7f,L * 0.18f,0,TAU);
c.fill();
c.restore();
c.restore();
var py=JM.y + R * 1.12f;
var ph=Mathf.Max(11,R * 0.17f);var fs=Mathf.Max(8,jround(ph * 0.66f));
c.font="italic " + fs + "px Georgia,serif";
var tw=c.measureText("Остатки прошлого");
if(tw + 14 > JM.gw){fs=Mathf.Max(7,Mathf.Floor((float)(fs * (JM.gw - 14)) / tw));c.font="italic " + fs + "px Georgia,serif";tw=c.measureText("Остатки прошлого");ph=Mathf.Max(ph,fs + 4);}
var pw=Mathf.Max(R * 1.1f,tw + 14);
c.fillCol="rgba(28,20,14,.85)";
rrect(c,JM.x - pw / 2f,py,pw,ph,2);
c.fill();
c.strokeCol="rgba(120,96,60,.35)";
c.lineWidth=1;
c.stroke();
c.fillCol="rgba(90,80,70,.8)";
c.beginPath();
c.arc(JM.x - pw / 2f + 3,py + ph / 2f,1,0,TAU);
c.arc(JM.x + pw / 2f - 3,py + ph / 2f,1,0,TAU);
c.fill();
c.textAlign="center";
c.textBaseline="middle";
c.fillCol="rgba(200,180,140," + jfixed(0.32f + 0.05f * Mathf.Sin(t * 0.7f),3) + ")";
c.fillText("Остатки прошлого",JM.x,py + ph / 2f + 0.5f);
if((JM.capT > 0 && jt(JM.cap))){var a=Mathf.Min(1,JM.capT * 1.5f,(2.8f - JM.capT) * 4);c.globalAlpha=a;c.font="italic " + jround(Mathf.Max(11,R * 0.14f)) + "px Georgia,serif";var tw=c.measureText(JM.cap) + 14;var cy=py + ph + R * 0.14f;var cx=clamp(JM.x,tw / 2f + 4,W - tw / 2f - 4);if(cy + 10 > JM.bot){cy=JM.y + R * 0.3f;}c.fillCol="rgba(0,0,0,.6)";rrect(c,cx - tw / 2f,cy - 9,tw,18,6);c.fill();c.fillCol="#e8dcc4";c.fillText(JM.cap,cx,cy + 0.5f);c.globalAlpha=1;}
c.textBaseline="alphabetic";
c.restore();
        }
        // [z2_v35mask.js]
        public static float jmLayT=0;
        // [z2_v35mask.js] patch 1
        public static void renderMenuBG__1(float t, float dt)
        {
renderMenuBG__0(t,dt);
if(mode != "menu"){return;}
jmLayT-=dt;
if((jmLayT <= 0 || !jt(JM.ok))){jmLayT=1;jmLayout();}
if(!jt(JM.ok)){return;}
jmUpdate(dt,t);
jmDraw(t,dt);
        }
        // [z2_v35mask.js]
        public static void jmClose(float goColl)
        {
((S_("jmPop")).classList).add("hidden");
AU.click();
if(jt(goColl)){collSel="michael";openColl("k","menu");collSel="michael";renderColl();}else {renderMenuV3();}
        }
        public static void __init_z2_v35mask_js()
        {
            try{addEventListener("pointermove",(e)=>{JM.px=e.clientX;JM.py=e.clientY;JM.pT=now() / 1000f;},new JO{{"passive",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("pointerdown",(e)=>{JM.px=e.clientX;JM.py=e.clientY;JM.pT=now() / 1000f;if((((mode != "menu" || !jt(JM.ok)) || jt(rwOpen)) || !jt(((S_("jmPop")).classList).contains("hidden")))){return;}if(((jt(e.target) && jt(e.target.closest)) && jt(e.target.closest("button,.pchip,.topbar,.credit,input,#recPanel")))){return;}var C=JM.cache;if(!jt(C)){return;}var dx=((float)(e.clientX - JM.x)) / (C.a * 1.12f);var dy=((float)(e.clientY - JM.y)) / (C.b * 1.08f);if((dx * dx + dy * dy > 1 && !(((Mathf.Abs(e.clientX - JM.x) < C.a * 0.4f && e.clientY > JM.y) && e.clientY < JM.y + C.b * 1.35f)))){return;}jmTap();},new JO{{"passive",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{addEventListener("resize",()=>{jmLayT=0;});}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("jmOk")).addEventListener("click",()=>jmClose(false));}catch(Exception _ex){Debug.LogException(_ex);}
            try{(S_("jmColl")).addEventListener("click",()=>jmClose(true));}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var _gb=window.__gameBack;window.__gameBack=()=>{if(!jt(((S_("jmPop")).classList).contains("hidden"))){jmClose(false);return;}{_gb();return;}};}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
