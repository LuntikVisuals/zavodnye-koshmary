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
        // [d2_art.js]
        public static void chevron(Cv c, float x, float y, float s, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(jor(rot,0));
c.beginPath();
c.moveTo(-s,-s * 0.55f);
c.lineTo(0,s * 0.35f);
c.lineTo(s,-s * 0.55f);
c.lineTo(s,-s * 0.05f);
c.lineTo(0,s * 0.85f);
c.lineTo(-s,-s * 0.05f);
c.closePath();
c.fill();
c.restore();
        }
        // [d2_art.js]
        public static void drawJasonFace(Cv c, float cx, float cy, float S, float t, O_KILLERS_e ch, float glow, bool surv)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var GA=(float.IsNaN(glow) ? 1 : glow);
c.fillCol=shadeS(ch.col,-0.15f);
c.beginPath();
c.moveTo(-104,112);
c.quadraticCurveTo(-96,66,-42,56);
c.lineTo(42,56);
c.quadraticCurveTo(96,66,104,112);
c.closePath();
c.fill();
c.fillCol=shadeS(ch.col,-0.35f);
for(int i=0;i < 5;i++){c.fillRect(-88 + i * 40,80 + i * 7 % 9,18,3);}
c.fillCol=ch.col2;
c.beginPath();
c.moveTo(-30,56);
c.lineTo(0,96);
c.lineTo(30,56);
c.closePath();
c.fill();
c.strokeCol=shadeS(ch.col,-0.45f);
c.lineWidth=3;
c.beginPath();
c.moveTo(-30,56);
c.lineTo(-12,100);
c.moveTo(30,56);
c.lineTo(12,100);
c.stroke();
if(!jt(surv)){c.save();c.translate(82,58);c.rotate(-0.32f);c.fillCol="#2a1a10";c.fillRect(-6,0,12,40);c.fillCol="#4a3020";c.fillRect(-7,-4,14,6);var bg=c.createLinearGradient(-8,0,10,0);bg.addColorStop(0,"#7a8088");bg.addColorStop(0.5f,"#c8ccd2");bg.addColorStop(1,"#8a9098");c.fillCol=bg;c.beginPath();c.moveTo(-7,-4);c.lineTo(-10,-128);c.quadraticCurveTo(4,-140,12,-120);c.lineTo(7,-4);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.45)";c.fillRect(-6,-118,2.5f,108);c.restore();}
c.fillCol="#1e1812";
c.beginPath();
c.ellipse(0,-12,72,86,0,0,TAU);
c.fill();
c.strokeCol="#120e0a";
c.lineWidth=3;
for(int i=-3;i <= 3;i++){c.beginPath();c.moveTo(i * 20,-96);c.quadraticCurveTo(i * 26 + Mathf.Sin(t + i) * 2,-40,i * 24,8);c.stroke();}
var mg=c.createRadialGradient(-14,-34,8,0,-10,84);
mg.addColorStop(0,"#fbf8ee");
mg.addColorStop(0.7f,"#d8d2bc");
mg.addColorStop(1,"#a8a088");
c.fillCol=mg;
c.beginPath();
c.moveTo(0,-90);
c.bezierCurveTo(46,-90,60,-50,56,-10);
c.bezierCurveTo(52,34,30,66,0,70);
c.bezierCurveTo(-30,66,-52,34,-56,-10);
c.bezierCurveTo(-60,-50,-46,-90,0,-90);
c.fill();
c.strokeCol="rgba(60,50,30,.5)";
c.lineWidth=2;
c.stroke();
c.fillCol="#4a3a28";
c.fillRect(-64,-30,10,8);
c.fillRect(54,-30,10,8);
c.fillRect(-58,10,8,7);
c.fillRect(50,10,8,7);
c.fillCol="#c8202a";
chevron(c,0,-70,12,0);
chevron(c,-30,-52,9,0.5f);
chevron(c,30,-52,9,-0.5f);
chevron(c,-36,14,7,0.2f);
chevron(c,36,14,7,-0.2f);
c.fillCol="#0b0806";
c.beginPath();
c.ellipse(-21,-24,13,10,0.1f,0,TAU);
c.ellipse(21,-24,13,10,-0.1f,0,TAU);
c.fill();
void eg(float x,float y){var g=c.createRadialGradient(x,y,0,x,y,8);g.addColorStop(0,hexA(ch.eye,0.9f));g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * 0.8f;c.fillCol=g;c.beginPath();c.arc(x,y,8,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#fff";c.beginPath();c.arc(x,y,1.6f,0,TAU);c.fill();}
eg(-20,-23);
eg(20,-23);
c.fillCol="#2a2218";
for(int r=0;r < 4;r++){for(int i=-3;i <= 3;i++){if(Mathf.Abs(i) + r > 5){continue;}c.beginPath();c.arc(i * 8 + r % 2 * 4 - 2,16 + r * 9,2.2f,0,TAU);c.fill();}}
c.fillCol="#2a2218";
c.beginPath();
c.ellipse(0,-2,4,7,0,0,TAU);
c.fill();
c.strokeCol="rgba(80,70,50,.45)";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(34,-64);
c.lineTo(42,-50);
c.moveTo(-40,30);
c.lineTo(-30,40);
c.stroke();
c.restore();
        }
        // [d2_art.js]
        public static void drawPumpkinAnim(Cv c, string id, float cx, float cy, float S, float t, float jaw, Ch ch, float glow)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var @base=jor(ch.@base,KMAP[id]);
var GA=(float.IsNaN(glow) ? 1 : glow);
c.fillCol=shadeS((@base).col,-0.25f);
c.beginPath();
c.moveTo(-100,112);
c.quadraticCurveTo(-90,70,-40,60);
c.lineTo(40,60);
c.quadraticCurveTo(90,70,100,112);
c.closePath();
c.fill();
if(id == "freddy"){c.fillCol="#0c0c0c";c.beginPath();c.moveTo(0,84);c.lineTo(-30,70);c.lineTo(-30,98);c.closePath();c.moveTo(0,84);c.lineTo(30,70);c.lineTo(30,98);c.closePath();c.fill();c.fillCol="#e87a1a";c.beginPath();c.arc(0,84,6,0,TAU);c.fill();}else {c.save();c.translate(-34,-56);c.rotate(-0.25f);c.fillCol=shadeS((@base).col,-0.1f);c.beginPath();c.moveTo(-16,0);c.quadraticCurveTo(-28,-80,-8,-140);c.quadraticCurveTo(6,-150,14,-136);c.quadraticCurveTo(20,-70,14,0);c.closePath();c.fill();c.restore();c.save();c.translate(34,-56);c.rotate(0.35f);c.fillCol=shadeS((@base).col,-0.3f);c.beginPath();c.moveTo(-14,0);c.lineTo(-16,-34);c.lineTo(-6,-46);c.lineTo(6,-32);c.lineTo(14,0);c.closePath();c.fill();c.restore();c.strokeCol="#8a2a20";c.lineWidth=3;c.beginPath();c.moveTo(-40,64);c.quadraticCurveTo(-50,80,-44,96);c.stroke();}
var pr=new float[]{-50,-26,0,26,50};
jeach(pr,(x,i)=>{var g=c.createRadialGradient(x - 6,-24,4,x,-8,52);g.addColorStop(0,"#ffa040");g.addColorStop(1,(jt(i % 2) ? "#a8460c" : "#b8520e"));c.fillCol=g;c.beginPath();c.ellipse(x,-8,(i == 2 ? 40 : 30),64,0,0,TAU);c.fill();});
c.strokeCol="rgba(90,30,0,.5)";
c.lineWidth=2;
jeach(pr,(x)=>{c.beginPath();c.ellipse(x,-8,8,62,0,0,TAU);c.stroke();});
c.fillCol="#3a5a1a";
c.beginPath();
c.moveTo(-6,-70);
c.quadraticCurveTo(-10,-92,4,-100);
c.lineTo(8,-94);
c.quadraticCurveTo(2,-86,6,-70);
c.closePath();
c.fill();
if(id == "freddy"){c.fillCol="#0c0c0c";c.beginPath();c.ellipse(0,-66,34,7,0,0,TAU);c.fill();c.fillRect(-20,-108,40,42);c.beginPath();c.ellipse(0,-108,20,4,0,0,TAU);c.fill();c.fillCol="#e87a1a";c.fillRect(-20,-76,40,6);}
var fl=0.75f + 0.25f * Mathf.Sin(t * 9) * Mathf.Sin(t * 3.3f);
var glowc=ch.eye;
void carve(float draw){c.fillCol="#1a0800";draw();c.fill();c.save();c.globalAlpha=GA * fl;c.fillCol=glowc;c.shadowColor=glowc;c.shadowBlur=14;draw();c.fill();c.restore();}
carve(()=>{c.beginPath();c.moveTo(-38,-16);c.lineTo(-10,-16);c.lineTo(-24,-42);c.closePath();c.moveTo(38,-16);c.lineTo(10,-16);c.lineTo(24,-42);c.closePath();});
carve(()=>{c.beginPath();c.moveTo(-6,-2);c.lineTo(6,-2);c.lineTo(0,-12);c.closePath();});
float my=14;var mh=12 + jaw * 16;
carve(()=>{c.beginPath();c.moveTo(-40,my);c.lineTo(-28,my + 6);c.lineTo(-20,my);c.lineTo(-10,my + 8);c.lineTo(0,my);c.lineTo(10,my + 8);c.lineTo(20,my);c.lineTo(28,my + 6);c.lineTo(40,my);c.lineTo(30,my + mh);c.lineTo(18,my + mh - 6);c.lineTo(6,my + mh + 2);c.lineTo(-6,my + mh - 6);c.lineTo(-18,my + mh + 2);c.lineTo(-30,my + mh);c.closePath();});
c.restore();
        }
        // [d2_art.js]
        public static void skinPortraitFX__0(Cv c, string fx, float w, float h, float t, O_o ch)
        {
if(!jt(fx)){return;}
var R=mulberry(77);
c.save();
if(fx == "rust"){for(int i=0;i < 14;i++){c.fillCol="rgba(" + (((int)(120 + R() * 40))) + "," + (((int)(50 + R() * 30))) + ",20," + (0.18f + R() * 0.2f) + ")";c.beginPath();c.arc(w * (0.25f + R() * 0.5f),h * (0.2f + R() * 0.6f),w * (0.015f + R() * 0.04f),0,TAU);c.fill();}}else {if(fx == "neon"){c.globalCompositeOperation="lighter";var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.3f,w / 2f,h / 2f,w * 0.62f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,hexA(ch.col2,0.35f + 0.15f * Mathf.Sin(t * 4)));c.fillCol=g;c.fillRect(0,0,w,h);c.strokeCol=hexA(ch.col2,0.7f);c.lineWidth=w * 0.012f;c.beginPath();c.arc(w / 2f,h / 2f,w * 0.44f,-2.6f,-0.6f);c.stroke();}else {if(fx == "ghost"){var g=c.createLinearGradient(0,h,0,h * 0.4f);g.addColorStop(0,"rgba(200,230,255,.35)");g.addColorStop(1,"rgba(200,230,255,0)");c.fillCol=g;c.fillRect(0,0,w,h);for(int i=0;i < 5;i++){c.fillCol="rgba(220,240,255,.12)";c.beginPath();c.ellipse(w * R(),h * (0.6f + R() * 0.4f) + Mathf.Sin(t + i) * 3,w * 0.12f,h * 0.04f,0,0,TAU);c.fill();}}else {if(fx == "gold"){c.globalCompositeOperation="lighter";var g=c.createLinearGradient(0,0,w,h);var p=t * 0.3f % 1;g.addColorStop(Mathf.Max(0,p - 0.1f),"rgba(255,220,120,0)");g.addColorStop(p,"rgba(255,230,150,.25)");g.addColorStop(Mathf.Min(1,p + 0.1f),"rgba(255,220,120,0)");c.fillCol=g;c.fillRect(0,0,w,h);c.fillCol="#fff6c0";for(int i=0;i < 5;i++){var s=w * 0.02f * (0.6f + 0.4f * Mathf.Sin(t * 3 + i));var x=w * (0.15f + R() * 0.7f);var y=h * (0.1f + R() * 0.7f);c.beginPath();c.moveTo(x,y - s * 2);c.lineTo(x + s * 0.4f,y);c.lineTo(x,y + s * 2);c.lineTo(x - s * 0.4f,y);c.closePath();c.moveTo(x - s * 2,y);c.lineTo(x,y + s * 0.4f);c.lineTo(x + s * 2,y);c.lineTo(x,y - s * 0.4f);c.fill();}}else {if(fx == "night"){var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.25f,w / 2f,h / 2f,w * 0.7f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(120,0,10,.5)");c.fillCol=g;c.fillRect(0,0,w,h);c.strokeCol="rgba(255,40,50,.5)";c.lineWidth=w * 0.008f;for(int i=0;i < 3;i++){c.beginPath();var x=w * (0.2f + R() * 0.6f);var y=h * 0.05f;c.moveTo(x,y);for(int k=0;k < 4;k++){x+=(R() - 0.5f) * w * 0.12f;y+=h * 0.06f;c.lineTo(x,y);}c.stroke();}}else {if(fx == "carn"){var cols=new string[]{"#ff4a8a","#ffe14a","#4affd8","#8a6aff","#ff8a2a"};for(int i=0;i < 26;i++){c.fillCol=cols[(int)(i % 5)];c.save();c.translate(w * R(),(h * R() + t * 12 * (0.5f + R())) % h);c.rotate(R() * 3 + t);c.fillRect(-w * 0.012f,-w * 0.006f,w * 0.024f,w * 0.012f);c.restore();}}else {if(fx == "shadow"){var g=c.createRadialGradient(w / 2f,h * 0.45f,w * 0.2f,w / 2f,h / 2f,w * 0.6f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(10,8,30,.7)");c.fillCol=g;c.fillRect(0,0,w,h);}else {if(fx == "gear"){c.fillCol="rgba(216,176,96,.55)";jeach(new[]{new float[]{0.12f,0.14f,0.08f,1},new float[]{0.88f,0.16f,0.06f,-1},new float[]{0.1f,0.86f,0.06f,-1}},(_p0)=>{var (x,y,r,d)=_p0;gearShape(c,w * x,h * y,w * r,10,t * d);});}}}}}}}}
c.restore();
        }
        // [d2_art.js]
        public static void gearShape(Cv c, float x, float y, float r, float n, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(jor(rot,0));
c.beginPath();
for(int i=0;i < n * 2;i++){var a=(float)i / (n * 2) * TAU;var rr=(jt(i % 2) ? r : r * 0.78f);c.lineTo(Mathf.Cos(a) * rr,Mathf.Sin(a) * rr);c.lineTo(Mathf.Cos(a + (float)TAU / (n * 2)) * rr,Mathf.Sin(a + (float)TAU / (n * 2)) * rr);}
c.closePath();
c.fill();
c.globalCompositeOperation="destination-out";
c.beginPath();
c.arc(0,0,r * 0.3f,0,TAU);
c.fill();
c.restore();
        }
        // [d2_art.js]
        public static void skinTopFX__0(Cv c, Killer e, float t)
        {
var fx=e.ch.fx;
if(((!jt(fx) || fx == "shadow") || fx == "pumpkin")){return;}
var x=e.x;var y=e.y;
if(fx == "neon"){c.strokeCol=hexA(e.ch.col2,0.45f + 0.25f * Mathf.Sin(t * 6));c.lineWidth=2;c.beginPath();c.arc(x,y,e.r + 5,0,TAU);c.stroke();}else {if(fx == "gold"){c.fillCol="#fff3b0";for(int i=0;i < 3;i++){var a=t * 2 + i * 2.1f;star(c,x + Mathf.Cos(a) * (e.r + 6),y + Mathf.Sin(a) * (e.r + 6),2 + Mathf.Sin(t * 5 + i));}}else {if(fx == "night"){c.strokeCol="rgba(255,30,40," + (0.25f + 0.2f * Mathf.Sin(t * 3)) + ")";c.lineWidth=3;c.beginPath();c.arc(x,y,e.r + 6,0,TAU);c.stroke();}else {if(fx == "rust"){c.fillCol="rgba(150,70,20,.6)";c.beginPath();c.arc(x - 4,y + 3,2,0,TAU);c.arc(x + 3,y - 5,1.5f,0,TAU);c.fill();}else {if(fx == "carn"){var cols=new string[]{"#ff4a8a","#ffe14a","#4affd8"};for(int i=0;i < 3;i++){var a=t * 3 + i * 2.1f;c.fillCol=cols[i];c.fillRect(x + Mathf.Cos(a) * (e.r + 5) - 1.5f,y + Mathf.Sin(a) * (e.r + 5) - 1.5f,3,3);}}else {if(fx == "ghost"){c.fillCol="rgba(200,230,255,.15)";c.beginPath();c.arc(x,y + 4,e.r + 4,0,TAU);c.fill();}else {if(fx == "gear"){c.fillCol="rgba(216,176,96,.8)";gearShape(c,x - Mathf.Cos(e.face) * (e.r + 3),y - Mathf.Sin(e.face) * (e.r + 3),5,6,t * 3);}}}}}}}
        }
        // [d2_art.js]
        public static void drawPumpkinHeadTop(Cv c, float x, float y, float r, float t, string eye)
        {
c.fillCol="#c8641a";
c.beginPath();
c.ellipse(x,y,r,r * 0.9f,0,0,TAU);
c.fill();
c.strokeCol="rgba(90,30,0,.6)";
c.lineWidth=1;
c.beginPath();
c.ellipse(x,y,r * 0.4f,r * 0.9f,0,0,TAU);
c.stroke();
c.fillCol="#3a5a1a";
c.fillRect(x - r - 2,y - 1.5f,4,3);
c.fillCol=eye;
c.globalAlpha=0.7f + 0.3f * Mathf.Sin(t * 9);
c.beginPath();
c.moveTo(x + r * 0.5f,y - r * 0.55f);
c.lineTo(x + r * 0.9f,y - r * 0.2f);
c.lineTo(x + r * 0.4f,y - r * 0.15f);
c.closePath();
c.moveTo(x + r * 0.5f,y + r * 0.55f);
c.lineTo(x + r * 0.9f,y + r * 0.2f);
c.lineTo(x + r * 0.4f,y + r * 0.15f);
c.closePath();
c.fill();
c.globalAlpha=1;
        }
        // [d2_art.js]
        public static void drawJasonTop(Cv c, Killer e, float t, bool surv)
        {
var ch=e.ch;var x=e.x;var y=e.y;
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,5,(jt(surv) ? 14 : 18),(jt(surv) ? 10 : 12),0,0,TAU);
c.fill();
c.rotate(e.face);
var k=(jt(surv) ? 0.78f : 1);
c.scaleBy(k,k);
var step=(jt(e.moving) ? Mathf.Sin(t * ((jt(surv) ? 12 : 7))) * 4 : 0);
c.fillCol="#1a1610";
c.beginPath();
c.ellipse(step,-8,6,4,0,0,TAU);
c.fill();
c.beginPath();
c.ellipse(-step,8,6,4,0,0,TAU);
c.fill();
c.fillCol=ch.col;
c.beginPath();
c.ellipse(-2,0,12,16,0,0,TAU);
c.fill();
c.fillCol=shadeS(ch.col,-0.25f);
c.beginPath();
c.ellipse(-5,0,7,12,0,0,TAU);
c.fill();
c.fillCol=shadeS(ch.col,-0.1f);
c.beginPath();
c.arc(6,13,4.5f,0,TAU);
c.arc(6,-13,4.5f,0,TAU);
c.fill();
if(!jt(surv)){c.fillCol="#2a1a10";c.fillRect(8,10,6,4);c.fillCol="#b8bcc2";c.beginPath();c.moveTo(13,10);c.lineTo(34,9);c.quadraticCurveTo(37,12,33,15);c.lineTo(13,14);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.5)";c.fillRect(15,10.5f,16,1);}
if(e.swing > 0){c.strokeCol="rgba(255,255,255,.7)";c.lineWidth=3;c.beginPath();c.arc(8,0,30,-0.9f + (1 - (float)e.swing / 0.25f) * 1.2f,-0.2f + (1 - (float)e.swing / 0.25f) * 1.2f);c.stroke();}
c.fillCol="#1e1812";
c.beginPath();
c.arc(3,0,9.5f,0,TAU);
c.fill();
c.fillCol="#ece6d4";
c.beginPath();
c.ellipse(7,0,6.5f,8,0,0,TAU);
c.fill();
c.fillCol="#c8202a";
c.beginPath();
c.moveTo(11,-1.5f);
c.lineTo(13,0);
c.lineTo(11,1.5f);
c.closePath();
c.fill();
c.fillCol="#2a2218";
c.fillRect(8,-4,1.5f,1.5f);
c.fillRect(8,2.5f,1.5f,1.5f);
if(!jt(surv)){glowDot(c,10,-3.2f,1.1f,ch.eye,(e.stun > 0 ? 0.3f : 0.6f));glowDot(c,10,3.2f,1.1f,ch.eye,(e.stun > 0 ? 0.3f : 0.6f));}
c.restore();
if((!jt(surv) && e.stun > 0)){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}
if((!jt(surv) && jt(e.carry))){drawCarried(c,e,t);}
        }
        // [d2_art.js]
        public static void drawFrame__0(Cv c, string id, float w, float h, float t)
        {
var b=jround(w * 0.12f);
var R=mulberry(91);
c.save();
void band(string col){c.fillCol=col;c.fillRect(0,0,w,b);c.fillRect(0,h - b,w,b);c.fillRect(0,0,b,h);c.fillRect(w - b,0,b,h);}
if((id == "none" || !jt(id))){c.strokeCol="#3a2a30";c.lineWidth=b * 0.35f;c.strokeRect(b * 0.6f,b * 0.6f,w - b * 1.2f,h - b * 1.2f);}else {if(id == "chains"){band("rgba(10,6,4,.85)");void link(float x,float y,float hor){var g=c.createLinearGradient(x - 8,y - 8,x + 8,y + 8);g.addColorStop(0,"#b0602a");g.addColorStop(0.5f,"#6a3410");g.addColorStop(1,"#3a1a08");c.strokeCol=g;c.lineWidth=b * 0.2f;c.beginPath();c.ellipse(x,y,(jt(hor) ? b * 0.42f : b * 0.24f),(jt(hor) ? b * 0.24f : b * 0.42f),0,0,TAU);c.stroke();}float i=0;for(var x=b * 0.5f;x < w - b * 0.3f;x+=b * 0.62f){link(x,b * 0.5f,i % 2 == 0);link(x,h - b * 0.5f,i % 2 == 0);i++;}i=0;for(var y=b * 0.5f;y < h - b * 0.3f;y+=b * 0.62f){link(b * 0.5f,y,i % 2 == 1);link(w - b * 0.5f,y,i % 2 == 1);i++;}c.fillCol="rgba(200,110,40,.5)";for(int k=0;k < 30;k++){c.fillRect(R() * w,(R() < 0.5f ? R() * b : h - R() * b),2,2);}var lx=w / 2f;var ly=h - b * 0.7f;c.strokeCol="#8a8a90";c.lineWidth=b * 0.18f;c.beginPath();c.arc(lx,ly - b * 0.4f,b * 0.42f,PI,TAU);c.stroke();var lg=c.createLinearGradient(lx - b,ly,lx + b,ly);lg.addColorStop(0,"#5a3418");lg.addColorStop(0.5f,"#a0602a");lg.addColorStop(1,"#4a2810");c.fillCol=lg;rrect(c,lx - b * 0.7f,ly - b * 0.4f,b * 1.4f,b * 1.1f,b * 0.15f);c.fill();c.fillCol="#120804";c.beginPath();c.arc(lx,ly + b * 0.05f,b * 0.14f,0,TAU);c.fill();c.fillRect(lx - b * 0.05f,ly + b * 0.05f,b * 0.1f,b * 0.35f);}else {if(id == "glass"){band("rgba(150,180,200,.18)");c.strokeCol="rgba(230,245,255,.75)";c.lineWidth=1.4f;var ix=w - b * 1.2f;var iy=b * 1.2f;for(int k=0;k < 14;k++){var a=R() * TAU;var x=ix;var y=iy;c.beginPath();c.moveTo(x,y);var L=w * (0.2f + R() * 0.8f);for(int s=0;s < 5;s++){x+=Mathf.Cos(a + (R() - 0.5f) * 0.6f) * L / 5f;y+=Mathf.Sin(a + (R() - 0.5f) * 0.6f) * L / 5f;c.lineTo(x,y);}c.stroke();}for(int r=1;r < 4;r++){c.beginPath();c.arc(ix,iy,b * r * 0.9f,0,TAU);c.strokeCol="rgba(230,245,255," + (0.5f - r * 0.1f) + ")";c.stroke();}c.fillCol="rgba(255,255,255,.25)";for(int k=0;k < 8;k++){c.save();c.translate(R() * w,(R() < 0.5f ? R() * b : h - R() * b));c.rotate(R() * 3);c.beginPath();c.moveTo(0,0);c.lineTo(8,3);c.lineTo(2,9);c.closePath();c.fill();c.restore();}c.strokeCol="#c8d8e8";c.lineWidth=2;c.strokeRect(b - 1,b - 1,w - 2 * b + 2,h - 2 * b + 2);}else {if(id == "claws"){band("rgba(30,6,8,.9)");void scr(float x,float y,float a,float L){for(int k=0;k < 4;k++){var ox=Mathf.Cos(a + PI / 2f) * k * b * 0.22f;var oy=Mathf.Sin(a + PI / 2f) * k * b * 0.22f;c.strokeCol="rgba(0,0,0,.8)";c.lineWidth=b * 0.16f;c.beginPath();c.moveTo(x + ox,y + oy);c.quadraticCurveTo(x + ox + Mathf.Cos(a) * L * 0.5f + 3,y + oy + Mathf.Sin(a) * L * 0.5f,x + ox + Mathf.Cos(a) * L,y + oy + Mathf.Sin(a) * L);c.stroke();c.strokeCol="rgba(235,215,200,.75)";c.lineWidth=b * 0.06f;c.stroke();}}scr(-b * 0.2f,b * 1.6f,-0.6f,w * 0.5f);scr(w * 0.6f,h + b * 0.2f,-1.9f,w * 0.45f);scr(w + b * 0.1f,h * 0.35f,2.4f,w * 0.35f);scr(b * 0.2f,h * 0.75f,0.35f,w * 0.3f);}else {if(id == "tape"){band("rgba(8,8,8,.85)");void strip(float x,float y,float a,float L){c.save();c.translate(x,y);c.rotate(a);c.fillCol="#f2d21a";c.fillRect(-L / 2f,-b * 0.38f,L,b * 0.76f);c.fillCol="#111";c.font="bold " + jround(b * 0.42f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";for(var s=-L / 2f + b * 1.6f;s < L / 2f;s+=b * 3.4f){c.fillText("НЕ ВХОДИТЬ",s,1);}c.restore();}strip(w * 0.25f,b * 0.9f,-0.5f,w * 0.8f);strip(w * 0.78f,h - b * 0.9f,-0.45f,w * 0.8f);strip(w * 0.5f,h * 0.5f + 0.0001f,0,0);}else {if(id == "neon"){band("rgba(6,4,12,.92)");bool on(float k){var f=(Mathf.Sin(t * 13 + k * 7) > -0.85f && !(Mathf.Sin(t * 2.3f + k) > 0.97f));return f;}c.save();c.shadowColor="#ff3ad0";c.shadowBlur=b * 0.6f;c.strokeCol=(jt(on(1)) ? "#ff6ae0" : "rgba(120,40,100,.6)");c.lineWidth=b * 0.18f;rrect(c,b * 0.45f,b * 0.45f,w - b * 0.9f,h - b * 0.9f,b * 0.6f);c.stroke();c.restore();var txt="WINDUP WONDERLAND";c.font="bold " + jround(b * 0.62f) + "px Impact,sans-serif";c.textAlign="center";c.textBaseline="middle";var cw=c.measureText(txt);var x=w / 2f - cw / 2f;for(int i=0;i < jlen(txt);i++){var ch=txt[i];var ww=c.measureText(ch);var lit=on(i + 3);c.save();if(jt(lit)){c.shadowColor="#3affea";c.shadowBlur=b * 0.5f;c.fillCol="#b8fff6";}else {c.fillCol="rgba(40,90,90,.7)";}c.fillText(ch,x + ww / 2f,b * 0.5f);c.restore();x+=ww;}}else {if(id == "wires"){band("rgba(12,10,8,.9)");var cols=new string[]{"#d83a2a","#3a7ad8","#e8c020"};jeach(cols,(col,k)=>{c.strokeCol=col;c.lineWidth=b * 0.16f;c.beginPath();var o=b * (0.3f + k * 0.22f);c.moveTo(o,o);for(var x=o;x <= w - o;x+=8){c.lineTo(x,o + Mathf.Sin(x * 0.05f + k * 2) * b * 0.08f);}for(var y=o;y <= h - o;y+=8){c.lineTo(w - o + Mathf.Sin(y * 0.05f + k) * b * 0.08f,y);}for(var x=w - o;x >= o;x-=8){c.lineTo(x,h - o + Mathf.Sin(x * 0.05f + k) * b * 0.08f);}for(var y=h - o;y >= o;y-=8){c.lineTo(o + Mathf.Sin(y * 0.05f + k * 3) * b * 0.08f,y);}c.stroke();});var S2=mulberry(Mathf.Floor(t * 12));for(int k=0;k < 3;k++){var side=Mathf.Floor(S2() * 4);var p=S2();float x=0;float y=0;if(side == 0){x=p * w;y=b * 0.5f;}else {if(side == 1){x=w - b * 0.5f;y=p * h;}else {if(side == 2){x=p * w;y=h - b * 0.5f;}else {x=b * 0.5f;y=p * h;}}}c.save();c.shadowColor="#fff3a0";c.shadowBlur=10;c.strokeCol="#fffbe0";c.lineWidth=1.5f;for(int s=0;s < 6;s++){var a=S2() * TAU;var L=b * (0.3f + S2() * 0.6f);c.beginPath();c.moveTo(x,y);c.lineTo(x + Mathf.Cos(a) * L,y + Mathf.Sin(a) * L);c.stroke();}c.restore();}}else {if(id == "curtain"){band("#1a0408");jeach(new float[]{0,1},(sd)=>{for(int k=0;k < 5;k++){var x=(jt(sd) ? w - b + k * b / 5f : k * b / 5f);var g=c.createLinearGradient(x,0,x + b / 5f,0);g.addColorStop(0,"#4a0610");g.addColorStop(0.5f,"#b01a2c");g.addColorStop(1,"#4a0610");c.fillCol=g;c.fillRect(x,0,b / 5f + 1,h);}});c.fillCol="#7a0a18";c.fillRect(0,0,w,b);for(float x=0;x < w;x+=b * 0.5f){c.fillCol="#a0142a";c.beginPath();c.arc(x + b * 0.25f,b,b * 0.25f,0,PI);c.fill();}c.fillCol="#d8a730";c.fillRect(0,b * 0.15f,w,b * 0.12f);for(var x=b * 0.2f;x < w;x+=b * 0.3f){c.fillRect(x,b * 1.1f,2,b * 0.3f);}c.fillCol="#7a0a18";c.fillRect(0,h - b,w,b);}else {if(id == "mask"){band("rgba(8,6,10,.92)");c.strokeCol="#3a2a40";c.lineWidth=2;c.strokeRect(b - 1,b - 1,w - 2 * b + 2,h - 2 * b + 2);c.save();c.beginPath();c.rect(0,0,w,h);c.clip();var mx=b * 0.9f;var my=h - b * 0.6f;var mr=b * 1.5f;var g=c.createRadialGradient(mx - mr * 0.2f,my - mr * 0.3f,2,mx,my,mr);g.addColorStop(0,"#f4eee0");g.addColorStop(1,"#8a8070");c.fillCol=g;c.beginPath();c.ellipse(mx,my,mr * 0.85f,mr,0.3f,0,TAU);c.fill();c.strokeCol="rgba(0,0,0,.6)";c.lineWidth=1.5f;c.beginPath();c.moveTo(mx + mr * 0.2f,my - mr);c.lineTo(mx + mr * 0.05f,my - mr * 0.5f);c.lineTo(mx + mr * 0.25f,my - mr * 0.2f);c.stroke();var blink=t % 4.5f < 0.15f;c.fillCol="#050305";c.beginPath();c.ellipse(mx - mr * 0.32f,my - mr * 0.25f,mr * 0.2f,(jt(blink) ? 1 : mr * 0.15f),0.3f,0,TAU);c.ellipse(mx + mr * 0.32f,my - mr * 0.05f,mr * 0.2f,(jt(blink) ? 1 : mr * 0.15f),0.3f,0,TAU);c.fill();if(!jt(blink)){glowDot(c,mx - mr * 0.32f,my - mr * 0.25f,b * 0.08f,"#fff2a0",0.9f);glowDot(c,mx + mr * 0.32f,my - mr * 0.05f,b * 0.08f,"#fff2a0",0.9f);}var ex=w - b * 0.5f;var ey=b * 0.5f;glowDot(c,ex - 6,ey,b * 0.06f,"#ff3a3a",0.5f + 0.5f * Mathf.Sin(t * 2));glowDot(c,ex + 6,ey,b * 0.06f,"#ff3a3a",0.5f + 0.5f * Mathf.Sin(t * 2));c.restore();}else {if(id == "gears"){var g=c.createLinearGradient(0,0,w,h);g.addColorStop(0,"#5a3a14");g.addColorStop(0.5f,"#a8783a");g.addColorStop(1,"#4a2e10");band(g);c.fillCol="rgba(0,0,0,.35)";for(var x=b * 0.5f;x < w;x+=b * 0.9f){c.beginPath();c.arc(x,b * 0.5f,b * 0.08f,0,TAU);c.arc(x,h - b * 0.5f,b * 0.08f,0,TAU);c.fill();}c.fillCol="#d8b060";gearShape(c,b * 0.9f,b * 0.9f,b * 1.1f,10,t * 0.8f);gearShape(c,w - b * 0.9f,h - b * 0.9f,b * 1.1f,10,-t * 0.8f);c.fillCol="#b8903a";gearShape(c,w - b * 0.8f,b * 0.8f,b * 0.8f,8,-t * 1.1f);gearShape(c,b * 0.8f,h - b * 0.8f,b * 0.8f,8,t * 1.1f);}else {if(id == "terminal"){band("rgba(0,14,4,.95)");c.strokeCol="#2aff6a";c.lineWidth=2;c.strokeRect(b * 0.3f,b * 0.3f,w - b * 0.6f,h - b * 0.6f);c.font=jround(b * 0.36f) + "px monospace";c.fillCol="#4aff7a";c.textBaseline="middle";var L=new string[]{"> РЕЖИМ ОХРАНЫ: АКТИВЕН","> ПЕРСОНАЛ: 0","> ВХОД: A.WINSLOW"};c.textAlign="left";c.fillText(L[(int)(Mathf.Floor(t / 2f) % 3)] + ((jt((((int)(t * 2))) % 2) ? "_" : "")),b * 0.5f,b * 0.62f);c.textAlign="right";c.fillText("ERR 0x13",w - b * 0.5f,h - b * 0.55f);for(int y=0;y < h;y+=3){c.fillCol="rgba(0,0,0,.25)";c.fillRect(0,y,w,1);}var S2=mulberry(Mathf.Floor(t * 8));if(S2() < 0.5f){var gy=S2() * h;var gh=4 + S2() * 10;c.drawImage(c.canvas,0,gy * ((float)c.canvas.height / h),c.canvas.width,gh * ((float)c.canvas.height / h),(S2() - 0.5f) * 12,gy,w,gh);c.fillCol="rgba(60,255,120,.15)";c.fillRect(0,gy,w,gh);}}else {if(id == "pumpkin"){band("rgba(20,6,26,.92)");void jl(float x,float y,float r,float k){var f=0.6f + 0.4f * Mathf.Sin(t * 8 + k * 2) * Mathf.Sin(t * 3.1f + k);var g=c.createRadialGradient(x,y,0,x,y,r * 2.4f);g.addColorStop(0,"rgba(255,160,40," + 0.4f * f + ")");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.beginPath();c.arc(x,y,r * 2.4f,0,TAU);c.fill();jackO(c,x,y,r,true);}jl(b * 0.75f,b * 0.75f,b * 0.6f,0);jl(w - b * 0.75f,b * 0.75f,b * 0.6f,1);jl(b * 0.75f,h - b * 0.75f,b * 0.6f,2);jl(w - b * 0.75f,h - b * 0.75f,b * 0.6f,3);c.strokeCol="rgba(230,230,240,.5)";c.lineWidth=1;var wx=w / 2f;float wy=0;c.beginPath();for(int a=0;a < 7;a++){var an=a / 6f * PI;c.moveTo(wx,wy);c.lineTo(wx + Mathf.Cos(an) * b * 1.4f,wy + Mathf.Sin(an) * b * 1.4f);}for(var r=b * 0.4f;r < b * 1.4f;r+=b * 0.35f){c.moveTo(wx + r,wy);for(int a=1;a < 7;a++){var an=a / 6f * PI;c.lineTo(wx + Mathf.Cos(an) * r,wy + Mathf.Sin(an) * r);}}c.stroke();c.fillCol="#0a0408";for(int k=0;k < 3;k++){var bx=b * 2 + (t * 30 + k * 70) % (w - b * 4);var by=h - b * 0.5f + Mathf.Sin(t * 6 + k) * b * 0.2f;c.beginPath();c.moveTo(bx,by);c.quadraticCurveTo(bx - 6,by - 6,bx - 12,by - 1);c.quadraticCurveTo(bx - 6,by - 2,bx,by + 2);c.quadraticCurveTo(bx + 6,by - 2,bx + 12,by - 1);c.quadraticCurveTo(bx + 6,by - 6,bx,by);c.fill();}}else {if(id == "legend"){var g=c.createLinearGradient(0,0,w,h);g.addColorStop(0,"#5a3a08");g.addColorStop(0.3f,"#ffd86a");g.addColorStop(0.6f,"#a8781a");g.addColorStop(1,"#fff0b0");band(g);c.strokeCol="#3a2404";c.lineWidth=2;c.strokeRect(b - 1,b - 1,w - 2 * b + 2,h - 2 * b + 2);c.strokeRect(1,1,w - 2,h - 2);var wx=w / 2f;var wy=b * 0.55f;var wr=b * 0.42f;c.strokeCol="#3a2404";c.lineWidth=1.5f;c.beginPath();c.arc(wx,wy,wr,0,TAU);c.stroke();for(int i=0;i < 8;i++){var a=i / 8f * TAU + t * 0.5f;c.beginPath();c.moveTo(wx,wy);c.lineTo(wx + Mathf.Cos(a) * wr,wy + Mathf.Sin(a) * wr);c.stroke();}for(int k=0;k < 4;k++){var y=h * (0.3f + k * 0.15f);var on=Mathf.Sin(t * 1.5f + k * 1.7f) > 0;if(jt(on)){glowDot(c,b * 0.35f,y,b * 0.06f,"#ff3a3a",0.9f);glowDot(c,b * 0.65f,y,b * 0.06f,"#ff3a3a",0.9f);glowDot(c,w - b * 0.65f,y + 12,b * 0.06f,"#a8d8ff",0.9f);glowDot(c,w - b * 0.35f,y + 12,b * 0.06f,"#a8d8ff",0.9f);}}c.fillCol="#ffe88a";c.beginPath();var cx2=w / 2f;var cy2=h - b * 0.5f;c.moveTo(cx2 - b * 0.6f,cy2 + b * 0.25f);c.lineTo(cx2 - b * 0.6f,cy2 - b * 0.2f);c.lineTo(cx2 - b * 0.3f,cy2);c.lineTo(cx2,cy2 - b * 0.35f);c.lineTo(cx2 + b * 0.3f,cy2);c.lineTo(cx2 + b * 0.6f,cy2 - b * 0.2f);c.lineTo(cx2 + b * 0.6f,cy2 + b * 0.25f);c.closePath();c.fill();}}}}}}}}}}}}}
c.restore();
        }
        // [d2_art.js]
        public static List<string> TIER_COL=new List<string>{"#888","#b8783a","#c8c8d8","#ffd24a","#ff6a3a","#ff1a2a","#c060ff"};
        // [d2_art.js]
        public static void badgeIcon__0(Cv c, string ic, float r, string col, float t)
        {
c.fillCol=col;
c.strokeCol=col;
c.lineWidth=r * 0.12f;
if(ic == "note"){c.fillCol="#e8e0c8";c.fillRect(-r * 0.35f,-r * 0.45f,r * 0.7f,r * 0.9f);c.fillCol="#6a604c";for(int k=-2;k <= 2;k++){c.fillRect(-r * 0.25f,k * r * 0.15f,r * 0.5f,r * 0.05f);}}else {if(ic == "bolt"){c.beginPath();c.moveTo(r * 0.1f,-r * 0.6f);c.lineTo(-r * 0.3f,r * 0.05f);c.lineTo(0,r * 0.05f);c.lineTo(-r * 0.1f,r * 0.6f);c.lineTo(r * 0.3f,-r * 0.1f);c.lineTo(0,-r * 0.1f);c.closePath();c.fill();}else {if(ic == "door"){c.fillRect(-r * 0.32f,-r * 0.5f,r * 0.64f,r);c.fillCol="#000";c.fillRect(r * 0.12f,0,r * 0.1f,r * 0.1f);c.strokeCol="#fff";c.lineWidth=r * 0.08f;c.beginPath();c.moveTo(-r * 0.55f,-r * 0.2f);c.lineTo(-r * 0.38f,-r * 0.2f);c.moveTo(-r * 0.55f,r * 0.15f);c.lineTo(-r * 0.38f,r * 0.15f);c.stroke();}else {if(ic == "pumpkin"){jackO(c,0,0,r * 0.55f,true);}else {if(ic == "mask"){c.fillCol="#ece6d4";c.beginPath();c.ellipse(0,0,r * 0.42f,r * 0.55f,0,0,TAU);c.fill();c.fillCol="#c8202a";chevron(c,0,-r * 0.32f,r * 0.1f,0);c.fillCol="#111";c.beginPath();c.ellipse(-r * 0.16f,-r * 0.08f,r * 0.1f,r * 0.07f,0,0,TAU);c.ellipse(r * 0.16f,-r * 0.08f,r * 0.1f,r * 0.07f,0,0,TAU);c.fill();for(int k=-1;k <= 1;k++){c.beginPath();c.arc(k * r * 0.12f,r * 0.22f,r * 0.03f,0,TAU);c.fill();}}else {if(ic == "gear"){gearShape(c,0,0,r * 0.55f,8,t * 0.5f);}else {if(ic == "crown"){c.beginPath();c.moveTo(-r * 0.5f,r * 0.3f);c.lineTo(-r * 0.5f,-r * 0.2f);c.lineTo(-r * 0.25f,r * 0.05f);c.lineTo(0,-r * 0.4f);c.lineTo(r * 0.25f,r * 0.05f);c.lineTo(r * 0.5f,-r * 0.2f);c.lineTo(r * 0.5f,r * 0.3f);c.closePath();c.fill();}else {if(ic == "star"){star(c,0,0,r * 0.55f);}else {if(ic == "exit"){c.fillCol="#062";c.fillRect(-r * 0.5f,-r * 0.3f,r,r * 0.6f);c.fillCol=col;c.font="bold " + jround(r * 0.32f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("EXIT",0,1);}else {if(ic == "eye"){c.beginPath();c.ellipse(0,0,r * 0.5f,r * 0.28f,0,0,TAU);c.fill();c.fillCol="#000";c.beginPath();c.arc(0,0,r * 0.16f,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(-r * 0.05f,-r * 0.05f,r * 0.05f,0,TAU);c.fill();}}}}}}}}}}
        }
        // [d2_art.js]
        public static void drawBadge(Cv c, string id, float x, float y, float r, float t)
        {
var B=BADGES[id];
if(!jt(B)){return;}
t=jor(t,0);
c.save();
c.translate(x,y);
if(B.kind == "rank"){c.restore();drawRankIcon(c,B.ri,-1,x,y,r);return;}
if(B.kind == "mast"){var col=TIER_COL[(int)B.tier];var ch=jor(HMAP[B.ch],KMAP[B.ch]);c.fillCol="rgba(0,0,0,.5)";hexPath(c,2,3,r);c.fill();var g=c.createLinearGradient(-r,-r,r,r);g.addColorStop(0,shadeS(col,0.3f));g.addColorStop(1,shadeS(col,-0.45f));c.fillCol=g;hexPath(c,0,0,r);c.fill();c.strokeCol=shadeS(col,-0.6f);c.lineWidth=r * 0.08f;c.stroke();c.fillCol=ch.col;c.beginPath();c.arc(0,-r * 0.08f,r * 0.55f,0,TAU);c.fill();c.strokeCol=ch.col2;c.lineWidth=r * 0.1f;c.stroke();if(B.side == "k"){glowDot(c,-r * 0.18f,-r * 0.15f,r * 0.06f,ch.eye,1);glowDot(c,r * 0.18f,-r * 0.15f,r * 0.06f,ch.eye,1);}else {c.fillCol="#fff";c.font="bold " + jround(r * 0.55f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText(ch.name[0],0,-r * 0.05f);}c.fillCol=shadeS(col,-0.35f);c.fillRect(-r * 0.62f,r * 0.42f,r * 1.24f,r * 0.36f);c.fillCol="#fff";c.font="bold " + jround(r * 0.32f) + "px serif";c.textAlign="center";c.textBaseline="middle";c.fillText(ROMAN[(int)B.tier],0,r * 0.61f);if(B.tier >= 4){c.globalAlpha=0.5f + 0.5f * Mathf.Sin(t * 3);c.fillCol="#fff";star(c,r * 0.7f,-r * 0.7f,r * 0.15f);c.globalAlpha=1;}c.restore();return;}
c.fillCol="rgba(0,0,0,.5)";
c.beginPath();
c.arc(2,3,r,0,TAU);
c.fill();
var g=c.createRadialGradient(-r * 0.3f,-r * 0.3f,r * 0.1f,0,0,r);
g.addColorStop(0,"#3a2a34");
g.addColorStop(1,"#120a10");
c.fillCol=g;
c.beginPath();
c.arc(0,0,r,0,TAU);
c.fill();
c.strokeCol=B.col;
c.lineWidth=r * 0.12f;
c.stroke();
c.strokeCol=hexA(B.col,0.4f);
c.lineWidth=r * 0.05f;
c.beginPath();
c.arc(0,0,r * 0.8f,0,TAU);
c.stroke();
badgeIcon(c,B.icon,r,B.col,t);
c.restore();
        }
        // [d2_art.js]
        public static void hexPath(Cv c, float x, float y, float r)
        {
c.beginPath();
for(int i=0;i < 6;i++){var a=i / 6f * TAU - PI / 2f;c.lineTo(x + Mathf.Cos(a) * r,y + Mathf.Sin(a) * r);}
c.closePath();
        }
        // [d2_art.js]
        public static void drawRankIcon__0(Cv c, float ri, float tier, float x, float y, float r)
        {
var R0=RANKS[ri];
c.save();
c.translate(x,y);
void sh(){c.beginPath();c.moveTo(0,-r);c.lineTo(r * 0.85f,-r * 0.6f);c.lineTo(r * 0.75f,r * 0.3f);c.lineTo(0,r);c.lineTo(-r * 0.75f,r * 0.3f);c.lineTo(-r * 0.85f,-r * 0.6f);c.closePath();}
c.fillCol="rgba(0,0,0,.5)";
c.save();
c.translate(2,3);
sh();
c.fill();
c.restore();
var g=c.createLinearGradient(0,-r,0,r);
g.addColorStop(0,shadeS(R0.col,0.35f));
g.addColorStop(1,shadeS(R0.col,-0.5f));
c.fillCol=g;
sh();
c.fill();
c.strokeCol=shadeS(R0.col,-0.7f);
c.lineWidth=r * 0.09f;
c.stroke();
c.fillCol="#120c10";
c.beginPath();
c.arc(0,-r * 0.1f,r * 0.52f,0,TAU);
c.fill();
var ic=r * 0.5f;
if(ri == 0){c.fillCol="#ccc";star(c,0,-r * 0.1f,ic * 0.6f);}else {if(ri == 1){c.fillCol="rgba(255,240,160,.8)";c.beginPath();c.moveTo(-ic * 0.2f,-r * 0.1f);c.lineTo(ic * 0.8f,-r * 0.1f - ic * 0.5f);c.lineTo(ic * 0.8f,-r * 0.1f + ic * 0.5f);c.closePath();c.fill();c.fillCol="#8aa8d8";c.fillRect(-ic * 0.8f,-r * 0.1f - ic * 0.15f,ic * 0.65f,ic * 0.3f);}else {if(ri == 2){c.fillCol="#e8a050";gearShape(c,0,-r * 0.1f,ic * 0.75f,8,0);}else {if(ri == 3){c.strokeCol="#8affa0";c.lineWidth=r * 0.08f;c.lineCap="round";for(int k=-1;k <= 1;k++){c.beginPath();c.moveTo(k * ic * 0.35f - ic * 0.15f,-r * 0.1f - ic * 0.6f);c.quadraticCurveTo(k * ic * 0.35f + ic * 0.2f,-r * 0.1f,k * ic * 0.35f - ic * 0.05f,-r * 0.1f + ic * 0.6f);c.stroke();}c.lineCap="butt";}else {if(ri == 4){glowDot(c,-ic * 0.35f,-r * 0.1f,r * 0.08f,"#ff2a3a",1);glowDot(c,ic * 0.35f,-r * 0.1f,r * 0.08f,"#ff2a3a",1);}else {c.strokeCol="#ffe88a";c.lineWidth=r * 0.05f;c.beginPath();c.arc(0,-r * 0.1f,ic * 0.6f,0,TAU);c.stroke();for(int i=0;i < 8;i++){var a=i / 8f * TAU;c.beginPath();c.moveTo(0,-r * 0.1f);c.lineTo(Mathf.Cos(a) * ic * 0.6f,-r * 0.1f + Mathf.Sin(a) * ic * 0.6f);c.stroke();}c.fillCol="#ffd24a";c.beginPath();c.moveTo(-r * 0.45f,-r * 0.62f);c.lineTo(-r * 0.45f,-r * 0.85f);c.lineTo(-r * 0.22f,-r * 0.72f);c.lineTo(0,-r * 0.98f);c.lineTo(r * 0.22f,-r * 0.72f);c.lineTo(r * 0.45f,-r * 0.85f);c.lineTo(r * 0.45f,-r * 0.62f);c.closePath();c.fill();}}}}}
if(tier >= 0){var n=tier + 1;for(int i=0;i < n;i++){var px=(i - (n - 1) / 2f) * r * 0.32f;c.fillCol="#fff";c.beginPath();c.moveTo(px - r * 0.12f,r * 0.48f);c.lineTo(px,r * 0.62f);c.lineTo(px + r * 0.12f,r * 0.48f);c.lineTo(px + r * 0.12f,r * 0.58f);c.lineTo(px,r * 0.72f);c.lineTo(px - r * 0.12f,r * 0.58f);c.closePath();c.fill();}}
c.restore();
        }
        // [d2_art.js]
        public static void drawRewardIcon__0(El cv, Ent r, float t)
        {
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
t=jor(t,0);
if(jt(r.c)){var g=c.createRadialGradient(w * 0.4f,h * 0.35f,2,w / 2f,h / 2f,w * 0.35f);g.addColorStop(0,"#fff6b0");g.addColorStop(0.6f,"#e6a81c");g.addColorStop(1,"#8a5a06");c.fillCol=g;c.beginPath();c.arc(w / 2f,h * 0.42f,w * 0.28f,0,TAU);c.fill();c.fillCol="#8a5a06";c.font="bold " + jround(w * 0.26f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("$",w / 2f,h * 0.43f);c.fillCol="#ffe58a";c.font="bold " + jround(w * 0.2f) + "px sans-serif";c.fillText(r.c,w / 2f,h * 0.86f);}else {if(jt(r.p)){jackO(c,w / 2f,h * 0.42f,w * 0.26f,true);c.fillCol="#ffb050";c.font="bold " + jround(w * 0.2f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText(r.p,w / 2f,h * 0.86f);}else {if((jt(r.sk) || jt(r.ch))){var id=(jt(r.sk) ? SKINS[r.sk].ch : r.ch);var side=(jt(HMAP[id]) ? "s" : "k");portrait(cv,side,id,new JO{{"skin",r.sk},{"noTag",1}});}else {if(jt(r.fr)){c.fillCol="#0a0608";c.fillRect(0,0,w,h);c.fillCol="#2a2028";c.beginPath();c.arc(w / 2f,h * 0.42f,w * 0.18f,0,TAU);c.fill();c.fillRect(w * 0.28f,h * 0.6f,w * 0.44f,h * 0.3f);drawFrame(c,r.fr,w,h,t);}else {if(jt(r.bd)){drawBadge(c,r.bd,w / 2f,h / 2f,w * 0.38f,t);}else {if(jt(r.ti)){c.fillCol="#e8d8b0";rrect(c,w * 0.15f,h * 0.25f,w * 0.7f,h * 0.5f,4);c.fill();c.fillCol="#5a3a1a";c.font="bold " + jround(w * 0.16f) + "px serif";c.textAlign="center";c.textBaseline="middle";c.fillText("ТИТУЛ",w / 2f,h / 2f);}}}}}}
        }
    }
}
