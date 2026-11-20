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
        // [q_v32art.js]
        public static Grad lightGrad(Cv c, float x, float y, float r, float a)
        {
var g=c.createRadialGradient(x,y,0,x,y,r);
g.addColorStop(0,"rgba(0,0,0," + a + ")");
g.addColorStop(0.7f,"rgba(0,0,0," + a * 0.9f + ")");
g.addColorStop(1,"rgba(0,0,0,0)");
return g;
        }
        // [q_v32art.js]
        public static void crossDarkLight(Cv c, float br)
        {
if(!jt(G)){return;}
foreach(var cr in crossList()){var hit=(G.t - cr.hitT < 0.2f ? 0.25f : 0);var a=Mathf.Min(1,(0.93f + 0.05f * Mathf.Sin(G.t * 5.3f + cr.x) - hit) * Mathf.Max(0.9f,br));c.fillCol=lightGrad(c,cr.x,cr.y,CROSS_R,a);c.beginPath();c.moveTo(cr.pts[0],cr.pts[1]);for(int i=2;i < jlen(cr.pts);i+=2){c.lineTo(cr.pts[i],cr.pts[(int)(i + 1)]);}c.closePath();c.fill();}
foreach(var s in G.surv){if((!jt(s.chan) || s.state != "normal")){continue;}var f=(float)s.chan.t / s.chan.dur;var x=(s.chan.type == "cross" ? s.chan.x : s.x);var y=(s.chan.type == "cross" ? s.chan.y : s.y);var r=26 + f * 46;c.fillCol=radial(c,x,y,r,0.3f + 0.45f * f);c.beginPath();c.arc(x,y,r,0,TAU);c.fill();}
        }
        // [q_v32art.js]
        public static void crossTint__0(Cv c, float inView)
        {
if(!jt(G)){return;}
foreach(var cr in crossList()){if(!jt(inView(cr.x,cr.y,CROSS_R))){continue;}var g=c.createRadialGradient(cr.x,cr.y,0,cr.x,cr.y,CROSS_R);g.addColorStop(0,"rgba(255,244,200,.22)");g.addColorStop(0.6f,"rgba(255,240,190,.10)");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.beginPath();c.moveTo(cr.pts[0],cr.pts[1]);for(int i=2;i < jlen(cr.pts);i+=2){c.lineTo(cr.pts[i],cr.pts[(int)(i + 1)]);}c.closePath();c.fill();}
        }
        // [q_v32art.js]
        public static void drawBigCross(Cv c, float x, float y, float t, float o)
        {
o=jor(o,new JO{});
var h=(o.h == null ? 1 : o.h);var a=(o.a == null ? 1 : o.a);var dmg=jor(o.dmg,0);var sh=jor(o.shake,0);
c.save();
c.translate(x + ((jt(sh) ? rnd(-1.5f,1.5f) : 0)),y);
c.globalAlpha=a;
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(2,4,17,7,0,0,TAU);
c.fill();
c.fillCol="#5a5048";
c.beginPath();
c.ellipse(0,1,14,6,0,0,TAU);
c.fill();
c.fillCol="#6e6458";
c.beginPath();
c.ellipse(-1,0,11,4.5f,0,0,TAU);
c.fill();
if(!jt(o.ghost)){foreach(var (cx,cy) in new[]{new float[]{-12,3},new float[]{12,4},new float[]{-6,7},new float[]{7,7}}){c.fillCol="#efe6d0";c.fillRect(cx - 1.5f,cy - 6,3,6);var fl=Mathf.Sin(t * 14 + cx) * 0.8f;c.fillCol="#ffd25a";c.beginPath();c.ellipse(cx + fl * 0.3f,cy - 8,1.3f,2.4f,0,0,TAU);c.fill();c.fillCol="#fff6d0";c.beginPath();c.arc(cx,cy - 7.5f,0.7f,0,TAU);c.fill();}}
if(!jt(o.ghost)){var gl=c.createRadialGradient(0,-22,2,0,-22,34);gl.addColorStop(0,"rgba(255,246,210,.55)");gl.addColorStop(1,"rgba(255,240,190,0)");c.fillCol=gl;c.beginPath();c.arc(0,-22,34,0,TAU);c.fill();}
var H=44 * h;
c.fillCol=(jt(o.ghost) ? "rgba(230,240,255,.8)" : "#7a5532");
c.fillRect(-3.5f,-H,7,H);
if(h > 0.55f){var by=-H + 12 * h;c.fillRect(-14,by - 3.5f,28,7);if(!jt(o.ghost)){c.fillCol="#93683e";c.fillRect(-14,by - 3.5f,28,2);c.fillCol="#e8d090";c.fillRect(-2,by - 2,4,4);}}
if(!jt(o.ghost)){c.fillCol="#93683e";c.fillRect(-3.5f,-H,2,H);}
if(dmg > 0){c.strokeCol="rgba(20,10,5,.9)";c.lineWidth=1.2f;c.beginPath();var R=mulberry(77);for(int i=0;i < dmg * 2;i++){var yy=-H + R() * H;var xx=-3 + R() * 6;c.moveTo(xx,yy);c.lineTo(xx + (R() - 0.5f) * 7,yy + R() * 7);}c.stroke();}
c.restore();
        }
        // [q_v32art.js]
        public static void drawHandShape(Cv c, float len)
        {
c.beginPath();
c.ellipse(0,0,len * 0.32f,len * 0.28f,0,0,TAU);
c.fill();
for(int i=0;i < 4;i++){var yy=(i - 1.5f) * len * 0.15f;var l=len * (0.42f + (((i == 1 || i == 2) ? 0.1f : 0)));c.beginPath();c.ellipse(len * 0.2f + l * 0.5f,yy,l * 0.5f,len * 0.065f,0,0,TAU);c.fill();}
c.beginPath();
c.ellipse(len * 0.08f,-len * 0.32f,len * 0.24f,len * 0.07f,-0.9f,0,TAU);
c.fill();
        }
        // [q_v32art.js]
        public static void drawHands(Cv c, Scratch f)
        {
var t=f.t;
if(t > 1.25f){return;}
var sc=(t < 0.16f ? (float)t / 0.16f : 1);
var al=(t < 0.85f ? 1 : Mathf.Max(0,((float)(1.25f - t)) / 0.4f));
c.save();
c.translate(f.x,f.y);
c.rotate(f.a);
c.globalAlpha=al;
var wg=c.createLinearGradient(-22,0,4,0);
wg.addColorStop(0,"rgba(255,250,230,0)");
wg.addColorStop(1,"rgba(255,250,230,.45)");
c.fillCol=wg;
foreach(var sd in new float[]{-1,1}){c.beginPath();c.moveTo(-22,sd * 4);c.quadraticCurveTo(-8,sd * (12 + Mathf.Sin(t * 12) * 2),2,sd * 9);c.lineTo(2,sd * 4);c.quadraticCurveTo(-8,sd * 4,-22,0);c.closePath();c.fill();}
var g=c.createRadialGradient(8,0,1,8,0,30 * sc);
g.addColorStop(0,"rgba(255,250,225,.75)");
g.addColorStop(1,"rgba(255,240,200,0)");
c.fillCol=g;
c.beginPath();
c.arc(8,0,30 * sc,0,TAU);
c.fill();
c.shadowColor="#fff3c0";
c.shadowBlur=14;
foreach(var sd in new float[]{-1,1}){c.save();c.translate(2,sd * 8 * sc);c.rotate(-sd * 0.35f);c.scaleBy(sc,sd * sc);c.fillCol="rgba(255,252,236,.88)";drawHandShape(c,24);c.restore();}
c.shadowBlur=0;
if(t < 0.35f){var k=1 - (float)t / 0.35f;c.strokeCol="rgba(255,255,255," + k + ")";c.lineWidth=2;for(int i=0;i < 7;i++){var an=(i / 7f - 0.5f) * 2.2f;c.beginPath();c.moveTo(22 + Mathf.Cos(an) * 4,Mathf.Sin(an) * 4);c.lineTo(22 + Mathf.Cos(an) * (10 + t * 40),Mathf.Sin(an) * (10 + t * 40));c.stroke();}}
c.restore();
c.globalAlpha=1;
        }
        // [q_v32art.js]
        public static void drawV32Above__0(Cv c, float t, float V, float inView)
        {
if(!jt(G)){return;}
foreach(var cr in crossList()){if(!jt(inView(cr.x,cr.y,80))){continue;}c.save();c.globalCompositeOperation="lighter";c.translate(cr.x,cr.y - 26);for(int i=0;i < 8;i++){var a=i / 8f * TAU + t * 0.25f;c.fillCol="rgba(255,240,190,.05)";c.beginPath();c.moveTo(0,0);c.arc(0,0,80,a,a + 0.12f);c.closePath();c.fill();}c.restore();drawBigCross(c,cr.x,cr.y,t,new JO{{"dmg",cr.max - cr.hp},{"shake",G.t - cr.hitT < 0.25f}});var w=cr.max * 7;for(int i=0;i < cr.max;i++){c.fillCol=(i < cr.hp ? "#fff3c0" : "rgba(80,60,40,.8)");c.fillRect(cr.x - w / 2f + i * 7,cr.y - 56,5,3);}}
foreach(var s in G.surv){if((!jt(s.chan) || s.state != "normal")){continue;}var vis=jor(jor(s == V,jand(G.vis,canView(G.vis,s.x,s.y))),G.role == 's');var f=(float)s.chan.t / s.chan.dur;if(s.chan.type == "cross"){if((!jt(inView(s.chan.x,s.chan.y,60)) || !((jt(vis) || jt(canView(G.vis,s.chan.x,s.chan.y)))))){continue;}drawBigCross(c,s.chan.x,s.chan.y,t,new JO{{"h",0.15f + 0.85f * f},{"a",0.35f + 0.5f * f},{"ghost",f < 1}});if(random() < 0.3f){G.fx.Add(new Fx{type="dust",x=s.chan.x + rnd(-6,6),y=s.chan.y,t=0.9f});}}else {if((jt(vis) && jt(inView(s.x,s.y,60)))){c.save();c.globalAlpha=0.55f + 0.3f * Mathf.Sin(t * 3);c.strokeCol="#fff3c0";c.lineWidth=2;c.shadowColor="#fff3c0";c.shadowBlur=10;c.beginPath();c.ellipse(s.x,s.y - 15,7,2.5f,0,0,TAU);c.stroke();c.restore();for(int i=0;i < 5;i++){var ph=(t * 0.6f + i / 5f) % 1;c.fillCol="rgba(255,240,190," + (1 - ph) * 0.8f + ")";c.beginPath();c.arc(s.x + Mathf.Sin(i * 2.1f + t) * 12,s.y - 4 - ph * 34,1.6f,0,TAU);c.fill();}if(f * s.chan.dur >= PRAY_A){c.save();c.globalCompositeOperation="lighter";var g=c.createRadialGradient(s.x,s.y,0,s.x,s.y,60);g.addColorStop(0,"rgba(255,240,190," + 0.25f * (f * 8 - 5) / 3f + ")");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.beginPath();c.arc(s.x,s.y,60,0,TAU);c.fill();c.restore();}if(s != G.you){c.font="italic bold 9px sans-serif";c.textAlign="center";c.fillCol="#ffe9a8";c.fillText("молится…",s.x,s.y - 24);}}}}
foreach(var s in G.surv){if(((!(s.holy > 0) || s.state != "normal") || !jt(inView(s.x,s.y,40)))){continue;}if((s != V && !((jt(G.vis) && jt(canView(G.vis,s.x,s.y)))))){continue;}for(int i=0;i < 4;i++){var ph=(t * 2 + i / 4f) % 1;c.fillCol="rgba(160,215,255," + (1 - ph) * 0.7f + ")";c.beginPath();c.arc(s.x - Mathf.Cos(s.face) * ph * 16 + Mathf.Sin(i * 3 + t * 5) * 4,s.y - Mathf.Sin(s.face) * ph * 16 + Mathf.Cos(i * 3 + t * 5) * 4,1.8f,0,TAU);c.fill();}}
foreach(var f in G.fx){if((f.type == "hands" && jt(inView(f.x,f.y,60)))){drawHands(c,f);}else {if((f.type == "halo" && jt(inView(f.x,f.y,40)))){var a=Mathf.Max(0,1 - (float)f.t / 1.4f);c.save();c.strokeCol="rgba(255,243,192," + a + ")";c.lineWidth=2;c.shadowColor="#fff3c0";c.shadowBlur=8;c.beginPath();c.ellipse(f.x,f.y - 14 - f.t * 16,8,3,0,0,TAU);c.stroke();c.restore();}}}
        }
        // [q_v32art.js]
        public static void drawV32HUD__0(float V)
        {
if(!jt(G)){return;}
var c=ctx;var Y=G.you;
if((G.prayGlow > 0 && G.role == 's')){var a=Mathf.Min(1,G.prayGlow) * 0.35f;var g=c.createRadialGradient(W / 2f,H / 2f,H * 0.1f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);g.addColorStop(0,"rgba(255,245,210," + a + ")");g.addColorStop(1,"rgba(255,230,160,0)");c.fillCol=g;c.fillRect(0,0,W,H);}
if(((G.role == 's' && V == Y) && jt(Y.chan))){var ch=Y.chan;var f=(float)ch.t / ch.dur;var bw=Mathf.Min(300,W * 0.4f);var bx=W / 2f - bw / 2f;var by=H * 0.66f;c.textAlign="center";c.textBaseline="middle";if(ch.type == "cross"){c.fillCol="rgba(0,0,0,.6)";c.fillRect(bx - 10,by - 26,bw + 20,44);c.font="bold 14px sans-serif";c.fillCol="#fff3c0";c.fillText("Ставишь крест… " + Mathf.Ceil(ch.dur - ch.t) + " с",W / 2f,by - 12);}else {var mp=ch.type == "mpray";var PL=(jt(mp) ? MUS_PRAY_LINES : PRAYER_LINES);var PE=(jt(mp) ? MUS_PRAY_END : PRAYER_END);var lines=(ch.t < PRAY_A ? jslice(PL,Mathf.Max(0,Mathf.Floor((float)ch.t / PRAY_A * jlen(PL)) - 1),Mathf.Floor((float)ch.t / PRAY_A * jlen(PL)) + 1) : jslice(PE,0,Mathf.Min(3,1 + Mathf.Floor((ch.t - PRAY_A) / 1f))));var top=by - 16 - jlen(lines) * 17;c.fillCol="rgba(10,8,4,.62)";c.fillRect(bx - 30,top - 6,bw + 60,by - top + 24);c.font="italic 14px Georgia, serif";jeach(lines,(l,i)=>{c.globalAlpha=(i == jlen(lines) - 1 ? Mathf.Min(1,ch.t * 1.4f % 1 + 0.45f) : 0.7f);c.fillCol="#ffe9b0";c.fillText(l,W / 2f,top + 8 + i * 17);});c.globalAlpha=1;c.font="bold 11px sans-serif";c.fillCol="#d8c890";c.fillText("Молитва · " + Mathf.Ceil(ch.dur - ch.t) + " с — " + ((jt(mp) ? "исцелит только тебя" : "все выжившие будут исцелены")),W / 2f,by - 4);}c.fillCol="rgba(255,255,255,.15)";c.fillRect(bx,by + 6,bw,6);c.fillCol=(ch.type != "cross" ? "#ffe9a8" : "#bfe8ff");c.fillRect(bx,by + 6,bw * f,6);if(ch.type != "cross"){c.fillCol="#000";c.fillRect(bx + (float)(bw * PRAY_A) / (PRAY_A + PRAY_B) - 1,by + 5,2,8);}c.font="10px sans-serif";c.fillCol="#aaa";c.fillText("сдвинь джойстик, чтобы прервать",W / 2f,by + 22);c.textBaseline="alphabetic";}
if((((G.role == 's' && V == Y) && Y.holy > 0) && Y.state == "normal")){c.font="bold 11px sans-serif";c.textAlign="center";c.fillCol="#9fd8ff";c.fillText("Святая вода: +35% скорости · " + Mathf.Ceil(Y.holy) + " с",W / 2f,H - 58);}
if(((G.role == 'k' && Y.kind == 'k') && jt(crossGuardOf(Y)))){c.font="bold 12px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.55)";c.fillRect(W / 2f - 170,40,340,20);c.fillCol="#fff3c0";c.fillText("Ты в свете креста: удар не пройдёт — сломай крест",W / 2f,54);}
        }
        // [q_v32art.js]
        public static void drawPriestTop(Cv c, Surv s, float t)
        {
var ch=s.ch;var x=s.x;var y=s.y;var kneel=(jt(s.chan) && s.chan.type == "pray");var work=(jt(s.chan) && s.chan.type == "cross");
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(1,4,(jt(kneel) ? 13 : 12),(jt(kneel) ? 10 : 8),0,0,TAU);
c.fill();
c.rotate(s.face);
if(jt(kneel)){c.fillCol=ch.col;c.beginPath();c.ellipse(-5,0,10,12,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.15f);c.beginPath();c.ellipse(-2,0,6,9,0,0,TAU);c.fill();c.fillCol=ch.skin;c.beginPath();c.arc(7,-1.5f,2.4f,0,TAU);c.arc(7,1.5f,2.4f,0,TAU);c.fill();c.fillCol=ch.col2;c.fillRect(1,-2,2,4);c.fillCol=ch.skin;c.beginPath();c.arc(2,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(1,0,6.4f,PI * 0.35f,PI * 1.65f);c.fill();c.beginPath();c.arc(4,0,4.6f,PI * 0.6f,PI * 1.4f);c.fill();}else {var step=(jt(s.moving) ? Mathf.Sin(t * ((jt(s.sprint) ? 18 : 12))) * 4 : 0);c.fillCol="#1d1d26";c.beginPath();c.ellipse(step,-5,4,3,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,5,4,3,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.08f);c.beginPath();c.moveTo(4,-9);c.quadraticCurveTo(-14 - ((jt(s.moving) ? Mathf.Sin(t * 10) * 1.5f : 0)),-15,-16,0);c.quadraticCurveTo(-14,15,4,9);c.closePath();c.fill();c.fillCol=ch.col;c.beginPath();c.ellipse(-1,0,8,11,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.18f);for(int i=-6;i <= 6;i+=4){c.fillRect(2.5f,i,1.2f,1.2f);}c.fillCol=ch.skin;if(jt(work)){c.beginPath();c.arc(10,-4,2.6f,0,TAU);c.arc(10,4,2.6f,0,TAU);c.fill();var sw=Mathf.Sin(t * 8.4f);c.fillCol="#5a3a22";c.fillRect(10,-1 + sw * 2,9,2);c.fillCol="#777";c.fillRect(17,-3 + sw * 2,3,6);}else {c.beginPath();c.arc(6,8,2.6f,0,TAU);c.fill();c.beginPath();c.arc(7,-6,2.6f,0,TAU);c.fill();c.fillCol="#333";c.fillRect(8,-8,8,4);c.fillCol="#ffe9a0";c.fillRect(15,-8,2,4);}c.fillCol=ch.col2;c.fillRect(4,-1.6f,2.2f,3.2f);c.fillCol=ch.skin;c.beginPath();c.arc(1,0,6.5f,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(-0.5f,0,6.9f,PI * 0.5f,PI * 1.5f);c.fill();c.beginPath();c.ellipse(1.5f,-2,4.5f,3.4f,-0.4f,0,TAU);c.fill();c.fillRect(-7.4f,-1,2,2.4f);c.fillCol="rgba(150,110,60,.45)";c.fillRect(5,-3,1.4f,1.4f);c.fillRect(5.4f,1,1.4f,1.4f);c.fillRect(6,-1,1.2f,1.2f);}
c.restore();
skinTopFX(c,s,t);
if((s.hp < (jor(s.maxHp,2)) && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y - 16);}
        }
        // [q_v32art.js]
        public static void priestClothes(Cv c, O_RANKS_e h)
        {
c.fillCol=shadeS(h.col,0.12f);
c.fillRect(-3,44,6,66);
c.fillCol=shadeS(h.col,0.3f);
for(int yy=52;yy < 110;yy+=10){c.beginPath();c.arc(0,yy,2,0,TAU);c.fill();}
c.strokeCol="#9a9a9a";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(-22,40);
c.quadraticCurveTo(-18,64,-6,74);
c.moveTo(22,40);
c.quadraticCurveTo(18,64,6,74);
c.stroke();
c.fillCol="#c8c8c8";
c.fillRect(-2.5f,72,5,22);
c.fillRect(-8,78,16,4.5f);
        }
        // [q_v32art.js]
        public static void priestNeck(Cv c, O_o h)
        {
c.fillCol="#0c0c10";
c.fillRect(-19,36,38,10);
c.fillCol=h.col2;
c.fillRect(-6,37,12,8);
        }
        // [q_v32art.js]
        public static void priestHair(Cv c, O_HUNTERS_e h, float RR)
        {
c.beginPath();
c.ellipse(0,-40,49,26,0,PI,TAU);
c.fill();
c.beginPath();
c.moveTo(-48,-40);
c.quadraticCurveTo(-56,-12,-46,4);
c.lineTo(-40,-28);
c.closePath();
c.moveTo(48,-40);
c.quadraticCurveTo(56,-12,46,4);
c.lineTo(40,-28);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(-40,-46);
c.quadraticCurveTo(-30,-22,-24,-30);
c.quadraticCurveTo(-14,-24,-8,-36);
c.quadraticCurveTo(2,-20,8,-34);
c.quadraticCurveTo(20,-26,26,-38);
c.quadraticCurveTo(36,-30,42,-44);
c.lineTo(40,-56);
c.lineTo(-40,-56);
c.closePath();
c.fill();
c.strokeCol=shadeS(h.hair,0.25f);
c.lineWidth=1.5f;
c.beginPath();
for(int i=0;i < 9;i++){var xx=-34 + i * 8.5f;c.moveTo(xx,-62);c.quadraticCurveTo(xx + 3,-48,xx - 1,-36 + i % 3 * 3);}
c.stroke();
        }
        // [q_v32art.js]
        public static void priestFace(Cv c, O_HUNTERS_e h, float ey, float RR)
        {
c.fillCol="rgba(70,40,60,.30)";
c.beginPath();
c.ellipse(-17,ey + 7,12,5.5f,0,0,TAU);
c.ellipse(17,ey + 7,12,5.5f,0,0,TAU);
c.fill();
c.fillCol=shadeS(h.skin,-0.1f);
c.beginPath();
c.ellipse(-17,ey - 3.2f,11,4.6f,0,0,TAU);
c.ellipse(17,ey - 3.2f,11,4.6f,0,0,TAU);
c.fill();
c.strokeCol=shadeS(h.skin,-0.45f);
c.lineWidth=1.6f;
c.beginPath();
c.moveTo(-27,ey - 0.5f);
c.quadraticCurveTo(-17,ey + 1.5f,-7,ey - 0.5f);
c.moveTo(27,ey - 0.5f);
c.quadraticCurveTo(17,ey + 1.5f,7,ey - 0.5f);
c.stroke();
c.strokeCol=shadeS(h.hair,-0.25f);
c.lineWidth=3.5f;
c.beginPath();
c.moveTo(-29,-19);
c.lineTo(-9,-25);
c.moveTo(29,-19);
c.lineTo(9,-25);
c.stroke();
c.fillCol="rgba(150,110,55,.5)";
for(int i=0;i < 150;i++){var a=PI * 0.08f + RR() * PI * 0.84f;var r=26 + RR() * 20;var xx=Mathf.Cos(a) * r * 0.95f;var yy=8 + Mathf.Sin(a) * r * 0.78f;if((Mathf.Abs(xx) < 8 && yy < 16)){continue;}c.fillRect(xx,yy,1.5f,1.5f);}
for(int i=0;i < 34;i++){c.fillRect(-14 + RR() * 28,17 + RR() * 4,1.4f,1.4f);}
        }
        // [q_v32art.js]
        public static void draw001(Cv c)
        {
var x=38 * TS + 16;var y=16 * TS + 22;
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(3,4,16,6,0,0,TAU);
c.fill();
c.fillCol="#4a4038";
c.fillRect(-14,-4,28,9);
c.fillCol="#5e544a";
c.fillRect(-14,-4,28,2);
c.fillCol="#b89a50";
c.fillRect(-7,-1,14,5);
c.fillCol="#2a2010";
c.font="bold 5px sans-serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText("001",0,1.6f);
c.strokeCol="#8a8e94";
c.lineCap="round";
c.lineWidth=2;
c.beginPath();
c.moveTo(-4,-4);
c.lineTo(-5,-14);
c.moveTo(4,-4);
c.lineTo(5,-14);
c.stroke();
c.lineWidth=2.4f;
c.beginPath();
c.moveTo(0,-16);
c.lineTo(0,-30);
c.stroke();
c.lineWidth=1.2f;
for(int i=0;i < 4;i++){c.beginPath();c.ellipse(0,-27 + i * 3,6 - i * 0.6f,1.4f,0,0,TAU);c.stroke();}
c.lineWidth=1.8f;
c.beginPath();
c.moveTo(-7,-28);
c.lineTo(-10,-19);
c.lineTo(-9,-11);
c.moveTo(7,-28);
c.lineTo(10,-19);
c.lineTo(9,-11);
c.stroke();
c.fillCol="#6a6e74";
c.fillRect(-6,-17,12,3);
c.fillCol="#9a9ea4";
c.beginPath();
c.ellipse(0,-36,6.5f,5.5f,0,0,TAU);
c.fill();
c.fillCol="#1a1a1c";
c.beginPath();
c.arc(-2.5f,-37,1.8f,0,TAU);
c.arc(2.5f,-37,1.8f,0,TAU);
c.fill();
c.fillCol="rgba(255,220,150,.6)";
c.fillRect(-2.9f,-37.4f,0.8f,0.8f);
c.fillRect(2.1f,-37.4f,0.8f,0.8f);
c.fillCol="#7a7e84";
c.fillRect(-5,-32.5f,10,4);
c.fillCol="#1a1a1c";
c.fillRect(-4,-32,8,2.6f);
c.fillCol="#c8c8c0";
for(float i=-4;i < 4;i+=1.6f){c.fillRect(i,-32,0.9f,1.1f);c.fillRect(i,-30.5f,0.9f,1.1f);}
c.restore();
        }
        public static void __init_q_v32art_js()
        {
            try{SVG.cross="<svg viewBox=\"0 0 24 24\" fill=\"#fff3c0\"><path d=\"M10 2h4v6h6v4h-6v10h-4V12H4V8h6z\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.pray="<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M12 2c1 0 1.6.8 1.6 1.8V11l2.6 4.2c.5.8.3 1.8-.4 2.3L12 21l-3.8-3.5c-.7-.5-.9-1.5-.4-2.3L10.4 11V3.8C10.4 2.8 11 2 12 2z\"/><path d=\"M5 22l3-4M19 22l-3-4\" stroke=\"#fff\" stroke-width=\"2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.water="<svg viewBox=\"0 0 24 24\" fill=\"#9fd8ff\"><path d=\"M9 2h6v3l-1 1v2c3 1 5 4 5 7.5C19 19.6 16 22 12 22s-7-2.4-7-6.5C5 12 7 9 10 8V6L9 5z\"/><path d=\"M11 11h2v2h2v2h-2v4h-2v-4H9v-2h2z\" fill=\"#fff\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
