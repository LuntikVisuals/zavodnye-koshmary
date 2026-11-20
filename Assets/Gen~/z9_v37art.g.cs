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
        // [z9_v37art.js]
        public static void drawKrikTop(Cv c, Ent k, float t)
        {
var ghost=k.krSt > 0;
if(jt(ghost)){c.globalAlpha=(k == G.you ? 0.55f : 0.92f);}
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,18,12,0,0,TAU);
c.fill();
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 14) * 0.03f : 0)));
var step=(jt(k.moving) ? Mathf.Sin(t * 8) * 4 : 0);
c.fillCol="#08080a";
c.beginPath();
c.ellipse(step,-7,6,4,0,0,TAU);
c.ellipse(-step,7,6,4,0,0,TAU);
c.fill();
c.fillCol="#121216";
c.beginPath();
c.moveTo(-14,-13);
for(int i=0;i <= 8;i++){var y=-13 + i * 26 / 8f;c.lineTo(-16 - i % 2 * 3,y);}
c.lineTo(6,13);
c.quadraticCurveTo(12,0,6,-13);
c.closePath();
c.fill();
c.strokeCol="#26262c";
c.lineWidth=1;
c.beginPath();
c.moveTo(-10,-8);
c.lineTo(2,-6);
c.moveTo(-10,8);
c.lineTo(2,6);
c.stroke();
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0);
c.save();
c.translate(5,12);
c.rotate(-0.3f + sw * 1.3f);
c.fillCol="#16161a";
c.beginPath();
c.arc(0,0,4,0,TAU);
c.fill();
c.fillCol="#0a0a0a";
c.beginPath();
c.arc(5,0,2.6f,0,TAU);
c.fill();
c.fillCol="#2a1a10";
c.fillRect(4,-1.4f,5,2.8f);
c.fillCol="#d8dce2";
c.beginPath();
c.moveTo(9,-1.8f);
c.lineTo(22,0);
c.lineTo(9,1.8f);
c.fill();
c.restore();
if(k.swing > 0){c.strokeCol="rgba(255,255,255,.6)";c.lineWidth=2.5f;c.beginPath();c.arc(6,0,26,-0.6f + sw * 1.2f,0.1f + sw * 1.2f);c.stroke();}
c.fillCol="#0c0c0f";
c.beginPath();
c.arc(1,0,10,0,TAU);
c.fill();
c.fillCol="#ecebe6";
c.beginPath();
c.ellipse(6,0,5.4f,7.2f,0,0,TAU);
c.fill();
c.fillCol="#0a0a0c";
c.beginPath();
c.arc(8.6f,-2.8f,1.4f,0,TAU);
c.arc(8.6f,2.8f,1.4f,0,TAU);
c.fill();
c.beginPath();
c.ellipse(10.5f,0,0.8f,2,0,0,TAU);
c.fill();
c.globalAlpha=1;
        }
        // [z9_v37art.js]
        public static void drawKrikFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_KILLERS_e ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var mask=jor(ch.col2,"#ecebe6");
c.fillCol="#0e0e12";
c.beginPath();
c.moveTo(-110,116);
c.quadraticCurveTo(-104,50,-56,36);
c.lineTo(56,36);
c.quadraticCurveTo(104,50,110,116);
c.closePath();
c.fill();
c.strokeCol="#202026";
c.lineWidth=3;
c.beginPath();
c.moveTo(-60,60);
c.quadraticCurveTo(-40,90,-48,116);
c.moveTo(60,60);
c.quadraticCurveTo(40,90,48,116);
c.stroke();
c.fillCol="#09090c";
c.beginPath();
c.moveTo(0,-112);
c.bezierCurveTo(64,-112,84,-50,74,10);
c.bezierCurveTo(70,44,40,62,0,66);
c.bezierCurveTo(-40,62,-70,44,-74,10);
c.bezierCurveTo(-84,-50,-64,-112,0,-112);
c.fill();
var mg=c.createRadialGradient(-14,-40,8,0,-10,84);
mg.addColorStop(0,"#ffffff");
mg.addColorStop(0.6f,mask);
mg.addColorStop(1,shadeS(mask,-0.32f));
c.fillCol=mg;
c.beginPath();
c.moveTo(0,-86);
c.bezierCurveTo(36,-86,48,-52,46,-20);
c.bezierCurveTo(44,14,30,52,0,58);
c.bezierCurveTo(-30,52,-44,14,-46,-20);
c.bezierCurveTo(-48,-52,-36,-86,0,-86);
c.fill();
c.strokeCol="rgba(80,76,70,.35)";
c.lineWidth=1.6f;
c.beginPath();
c.moveTo(0,-86);
c.lineTo(0,-50);
c.stroke();
c.strokeCol="rgba(40,36,34,.55)";
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(30,-70);
c.lineTo(20,-56);
c.lineTo(26,-46);
c.lineTo(16,-34);
c.stroke();
c.fillCol="#060608";
c.beginPath();
c.arc(-18,-28,10.5f,0,TAU);
c.arc(18,-28,10.5f,0,TAU);
c.fill();
c.strokeCol="rgba(10,10,12,.75)";
c.lineWidth=3;
c.beginPath();
c.moveTo(-19,-18);
c.quadraticCurveTo(-21,-2,-17,10);
c.moveTo(19,-18);
c.quadraticCurveTo(22,-4,18,6);
c.stroke();
var ga=(float.IsNaN(GA) ? 1 : GA);
c.globalAlpha=0.6f * ga;
glowDot(c,-18,-28,1.8f,jor(ch.eye,"#e8e8e8"),0.8f);
glowDot(c,18,-28,1.8f,jor(ch.eye,"#e8e8e8"),0.8f);
c.globalAlpha=1;
var mo=1 + jaw * 0.4f;
c.fillCol="#060608";
c.beginPath();
c.moveTo(-9,8);
c.lineTo(-5,4);
c.lineTo(-1,8);
c.lineTo(3,4);
c.lineTo(7,8);
c.lineTo(10,12);
c.quadraticCurveTo(12,30 * mo,4,44 * mo);
c.lineTo(-4,44 * mo);
c.quadraticCurveTo(-12,30 * mo,-10,12);
c.closePath();
c.fill();
c.strokeCol="rgba(70,64,58,.4)";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(-28,0);
c.quadraticCurveTo(-22,22,-14,34);
c.moveTo(28,0);
c.quadraticCurveTo(22,22,14,34);
c.stroke();
c.save();
c.translate(-80,78);
c.rotate(0.25f);
c.fillCol="#0a0a0c";
c.beginPath();
c.ellipse(0,0,16,20,0,0,TAU);
c.fill();
c.fillCol="#2a2a30";
rrect(c,-8,-38,16,32,3);
c.fill();
c.fillCol="#7ad0ff";
c.globalAlpha=0.35f + 0.3f * Mathf.Sin(t * 6);
c.fillRect(-6,-35,12,20);
c.globalAlpha=1;
c.restore();
c.restore();
        }
        // [z9_v37art.js]
        public static void drawSuzTop(Cv c, Ent k, float t)
        {
var hop=((jt(k.suzHop) && jt(k.moving)) ? Mathf.Abs(Mathf.Sin(t * 9)) : 0);
c.fillCol="rgba(0,0,0," + (0.45f - hop * 0.2f) + ")";
c.beginPath();
c.ellipse(2,6,15 - hop * 3,10 - hop * 2,0,0,TAU);
c.fill();
c.save();
c.scaleBy(1 + hop * 0.14f,1 + hop * 0.14f);
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 16) * 0.05f : 0)));
var step=((jt(k.moving) && !jt(hop)) ? Mathf.Sin(t * 12) * 4 : 0);
var col=k.ch.col;
c.fillCol="#141418";
c.beginPath();
c.ellipse(step,-5,4.5f,3,0,0,TAU);
c.ellipse(-step,5,4.5f,3,0,0,TAU);
c.fill();
c.fillCol=col;
c.beginPath();
c.ellipse(-1,0,8,11,0,0,TAU);
c.fill();
c.fillCol=shadeS(col,-0.3f);
c.beginPath();
c.ellipse(-3,0,5,9,0,0,TAU);
c.fill();
c.strokeCol="#d8d0d8";
c.lineWidth=0.8f;
for(int i=-6;i <= 6;i+=4){c.beginPath();c.moveTo(-6,i);c.lineTo(-2,i + 1);c.stroke();}
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.3f : 0);
c.save();
c.translate(6,9);
c.rotate(-0.2f + sw * 1.6f);
c.fillCol=k.ch.skin;
c.beginPath();
c.arc(0,0,2.6f,0,TAU);
c.fill();
if(szLeft(k) > 0){c.fillCol="#d8202a";c.beginPath();c.moveTo(2,-1.2f);c.lineTo(12,0);c.lineTo(2,1.2f);c.fill();}
c.restore();
c.fillCol=k.ch.skin;
c.beginPath();
c.arc(7,-7,2.6f,0,TAU);
c.fill();
c.fillCol=k.ch.skin;
c.beginPath();
c.arc(1,0,6.4f,0,TAU);
c.fill();
c.fillCol="#d8d4dc";
c.beginPath();
c.arc(-1,0,6.6f,PI * 0.42f,PI * 1.58f);
c.fill();
c.fillCol="#202024";
c.beginPath();
c.arc(-2,0,4,PI * 0.5f,PI * 1.5f);
c.fill();
c.fillCol="#e8202a";
c.fillRect(-1,-5.5f,3,1.4f);
c.fillRect(-1,-3.4f,3,1.4f);
c.restore();
if(((jt(k.suzHop) && jt(k.moving)) && random() < 0.2f)){G.fx.Add(new Fx{type="dust",x=k.x,y=k.y + 6,t=0.5f});}
        }
        // [z9_v37art.js]
        public static void drawSuzFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var sk=jor(ch.skin,"#efe2da");var col=jor(ch.col,"#2a2a30");
c.fillCol=col;
c.beginPath();
c.moveTo(-96,116);
c.quadraticCurveTo(-90,56,-38,44);
c.lineTo(38,44);
c.quadraticCurveTo(90,56,96,116);
c.closePath();
c.fill();
c.strokeCol="#e8e0e8";
c.lineWidth=2;
for(int i=0;i < 6;i++){var y=60 + i * 9;c.beginPath();c.moveTo(-70 + i * 3,y);c.lineTo(-56 + i * 3,y + 4);c.moveTo(70 - i * 3,y);c.lineTo(56 - i * 3,y + 4);c.stroke();}
c.fillCol="#8a1418";
c.fillRect(-34,46,9,70);
c.fillRect(25,46,9,70);
for(int i=0;i < 4;i++){c.save();c.translate(70,70);c.rotate(-0.9f + i * 0.22f);var g=c.createLinearGradient(0,0,0,-70);g.addColorStop(0,"#5a0a10");g.addColorStop(1,"#ff3a44");c.fillCol=g;c.beginPath();c.moveTo(-4,0);c.lineTo(0,-70);c.lineTo(4,0);c.fill();c.fillCol="#8a8a90";c.fillRect(-6,0,12,4);c.restore();}
c.fillCol=sk;
c.fillRect(-12,26,24,22);
var fg=c.createRadialGradient(-10,-20,6,0,-6,62);
fg.addColorStop(0,shadeS(sk,0.06f));
fg.addColorStop(1,shadeS(sk,-0.2f));
c.fillCol=fg;
c.beginPath();
c.ellipse(0,-8,40,52,0,0,TAU);
c.fill();
c.fillCol="#d8d4dc";
c.beginPath();
c.moveTo(-48,-6);
c.quadraticCurveTo(-56,-80,0,-80);
c.quadraticCurveTo(56,-80,48,-6);
c.lineTo(40,-30);
c.lineTo(30,-50);
c.lineTo(18,-36);
c.lineTo(8,-54);
c.lineTo(-6,-38);
c.lineTo(-18,-54);
c.lineTo(-30,-36);
c.lineTo(-40,-46);
c.closePath();
c.fill();
c.fillCol="#202024";
c.beginPath();
c.moveTo(-48,-6);
c.quadraticCurveTo(-52,20,-44,30);
c.lineTo(-40,-14);
c.closePath();
c.moveTo(48,-6);
c.quadraticCurveTo(52,20,44,30);
c.lineTo(40,-14);
c.closePath();
c.fill();
c.strokeCol="#e8202a";
c.lineWidth=4;
c.lineCap="round";
foreach(var (x,y) in new[]{new float[]{-30,-46},new float[]{-20,-50}}){c.beginPath();c.moveTo(x - 5,y - 5);c.lineTo(x + 5,y + 5);c.moveTo(x + 5,y - 5);c.lineTo(x - 5,y + 5);c.stroke();}
c.lineCap="butt";
float ey=-10;
c.fillCol="#f4f0f0";
c.beginPath();
c.ellipse(-16,ey,10,7,0,0,TAU);
c.ellipse(16,ey,10,7,0,0,TAU);
c.fill();
c.strokeCol="#a01820";
c.lineWidth=2;
c.beginPath();
c.ellipse(-16,ey,10,7,0,0,TAU);
c.ellipse(16,ey,10,7,0,0,TAU);
c.stroke();
c.fillCol="#8a1418";
c.beginPath();
c.arc(-15,ey,4.6f,0,TAU);
c.arc(17,ey,4.6f,0,TAU);
c.fill();
c.fillCol="#0a0a0a";
c.beginPath();
c.arc(-15,ey,2,0,TAU);
c.arc(17,ey,2,0,TAU);
c.fill();
var ga=(float.IsNaN(GA) ? 1 : GA);
c.globalAlpha=0.5f * ga;
glowDot(c,-15,ey,1.4f,jor(ch.eye,"#c8282a"),0.7f);
glowDot(c,17,ey,1.4f,jor(ch.eye,"#c8282a"),0.7f);
c.globalAlpha=1;
c.strokeCol="#5a3a40";
c.lineWidth=1.6f;
c.beginPath();
c.moveTo(-30,4);
c.lineTo(-10,12);
c.stroke();
for(int i=0;i < 5;i++){var x=-28 + i * 4.4f;var y=4.8f + i * 1.8f;c.beginPath();c.moveTo(x,y - 3);c.lineTo(x + 1,y + 3);c.stroke();}
c.beginPath();
c.moveTo(22,-26);
c.lineTo(28,-20);
c.moveTo(28,-26);
c.lineTo(22,-20);
c.stroke();
c.fillCol="#3a0a10";
c.beginPath();
c.moveTo(-18,20);
c.quadraticCurveTo(0,34 + jaw * 10,18,20);
c.quadraticCurveTo(0,26,-18,20);
c.fill();
c.fillCol="#fff";
for(int i=-12;i < 12;i+=5){c.fillRect(i,21.5f,3,2.4f);}
c.restore();
        }
        // [z9_v37art.js]
        public static void draw001Top__0(Cv c, Killer k, float t)
        {
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,15,10,0,0,TAU);
c.fill();
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 20) * 0.05f : 0)));
var step=(jt(k.moving) ? Mathf.Sin(t * 14) * 5 : 0);
c.strokeCol="#8a8e94";
c.lineCap="round";
c.lineWidth=2.4f;
c.beginPath();
c.moveTo(-2,-4);
c.lineTo(-2 + step,-9);
c.moveTo(-2,4);
c.lineTo(-2 - step,9);
c.stroke();
c.lineWidth=3;
c.beginPath();
c.moveTo(-8,0);
c.lineTo(4,0);
c.stroke();
c.lineWidth=1.4f;
for(int i=0;i < 4;i++){c.beginPath();c.ellipse(-6 + i * 3,0,1.4f,6 - i * 0.6f,0,0,TAU);c.stroke();}
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0);
c.lineWidth=2;
c.beginPath();
c.moveTo(2,-6);
c.lineTo(9,-11);
c.lineTo(14,-8);
c.moveTo(2,6);
c.lineTo(9 + sw * 6,10);
c.lineTo(15 + sw * 8,7);
c.stroke();
c.lineCap="butt";
c.fillCol="#9a9ea4";
c.beginPath();
c.ellipse(6,0,6,5.4f,0,0,TAU);
c.fill();
c.fillCol="#1a1a1c";
c.beginPath();
c.arc(8,-2.4f,1.6f,0,TAU);
c.arc(8,2.4f,1.6f,0,TAU);
c.fill();
glowDot(c,8.4f,-2.4f,0.7f,k.ch.eye,0.8f);
glowDot(c,8.4f,2.4f,0.7f,k.ch.eye,0.8f);
        }
        // [z9_v37art.js]
        public static void draw001Face(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_SVG ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
c.strokeCol="#5a5e64";
c.lineWidth=10;
c.lineCap="round";
c.beginPath();
c.moveTo(-90,110);
c.lineTo(-60,60);
c.lineTo(-20,48);
c.moveTo(90,110);
c.lineTo(60,60);
c.lineTo(20,48);
c.stroke();
c.lineWidth=6;
c.beginPath();
c.moveTo(0,40);
c.lineTo(0,116);
c.stroke();
c.lineWidth=3;
for(int i=0;i < 4;i++){c.beginPath();c.ellipse(0,64 + i * 14,36 - i * 4,6,0,0,TAU);c.stroke();}
c.strokeCol="#c83a2a";
c.lineWidth=2;
c.beginPath();
c.moveTo(-10,40);
c.bezierCurveTo(-40,60,-30,90,-56,110);
c.moveTo(12,40);
c.bezierCurveTo(40,70,30,90,60,112);
c.stroke();
c.lineCap="butt";
c.fillCol="#4a4e54";
c.fillRect(-10,22,20,22);
var mg=c.createRadialGradient(-14,-36,8,0,-14,80);
mg.addColorStop(0,"#c8ccd2");
mg.addColorStop(1,"#5a5e64");
c.fillCol=mg;
c.beginPath();
c.ellipse(0,-22,48,52,0,0,TAU);
c.fill();
c.strokeCol="rgba(30,30,34,.6)";
c.lineWidth=2;
c.beginPath();
c.moveTo(-48,-22);
c.lineTo(48,-22);
c.stroke();
foreach(var x in new float[]{-38,-20,20,38}){c.fillCol="#3a3e44";c.beginPath();c.arc(x,-58 + Mathf.Abs(x) * 0.4f,2.4f,0,TAU);c.fill();}
c.fillCol="#0c0c0e";
c.beginPath();
c.arc(-18,-24,13,0,TAU);
c.arc(18,-24,13,0,TAU);
c.fill();
var ga=(float.IsNaN(GA) ? 1 : GA);
c.globalAlpha=ga;
glowDot(c,-18,-24,3.2f,jor(ch.eye,"#ffd890"),0.9f);
glowDot(c,18,-24,3.2f,jor(ch.eye,"#ffd890"),0.9f);
c.globalAlpha=1;
c.fillCol="#6a6e74";
c.fillRect(-28,10 + jaw * 6,56,20);
c.fillCol="#141416";
c.fillRect(-24,4,48,10 + jaw * 8);
c.fillCol="#e0dcd0";
for(float i=-22;i < 22;i+=5.5f){c.fillRect(i,4,3.6f,5);c.fillRect(i,9 + jaw * 8,3.6f,5);}
c.restore();
        }
        // [z9_v37art.js] patch 4
        public static void drawNewKillTop__4(Cv c, Jump k, float t)
        {
var id=k.ch.id;
if(id == "krik"){drawKrikTop(c,k,t);return;}
if(id == "suzuya"){drawSuzTop(c,k,t);return;}
if(id == "e001"){draw001Top(c,k,t);return;}
drawNewKillTop__3(c,k,t);
        }
        // [z9_v37art.js] patch 4
        public static void drawNewAnimFace__4(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "krik"){drawKrikFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.krik));return;}
if(id == "suzuya"){drawSuzFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.suzuya));return;}
if(id == "e001"){draw001Face(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.e001));return;}
drawNewAnimFace__3(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z9_v37art.js] patch 3
        public static void portrait__3(El cv, string side, string id, Ch opt)
        {
portrait__2(cv,side,id,opt);
if((side != "k" || (jt(opt) && jt(opt.noTag)))){return;}
var tag=(id == "krik" ? "Подарок · вдохн. Scream" : (id == "suzuya" ? "вдохновлено Tokyo Ghoul" : (id == "e001" ? "" : ((id == "springtrap" && ((jt(opt) && opt.skin == "x_springtrap_arima") || ((jt(opt) && jt(opt.mine)) && curSkin("springtrap") == "x_springtrap_arima"))) ? "Арима · вдохн. Tokyo Ghoul" : ""))));
if(!jt(tag)){return;}
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.fillCol="rgba(0,0,0,.65)";
c.fillRect(0,h - h * 0.13f,w,h * 0.13f);
c.fillCol=(id == "e001" ? "#f0c870" : "#e8c070");
c.font="bold " + jround(h * 0.072f) + "px sans-serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText(tag,w / 2f,h - h * 0.065f);
c.textBaseline="alphabetic";
        }
        // [z9_v37art.js] patch 2
        public static void drawSurvTop__2(Cv c, Ent s, float t)
        {
drawSurvTop__1(c,s,t);
if((((((!jt(isPierre(s)) || s.state == "downed") || s.state == "carried") || s.state == "hidden") || s.state == "dead") || s.state == "escaped")){return;}
c.save();
c.translate(s.x,s.y);
c.rotate(s.face);
c.fillCol="rgba(236,235,228,.95)";
c.beginPath();
c.ellipse(-2,0,10,12.5f,0,PI * 0.6f,PI * 1.4f);
c.fill();
c.fillCol="#c8323a";
c.fillRect(4,-3,2.6f,6);
c.fillCol="#ffffff";
c.beginPath();
c.arc(-1,0,5.8f,0,TAU);
c.fill();
c.fillCol="#e8e6de";
for(int i=0;i < 5;i++){var a=i / 5f * TAU;c.beginPath();c.arc(-1 + Mathf.Cos(a) * 4,Mathf.Sin(a) * 4,2.6f,0,TAU);c.fill();}
c.fillCol="#fff";
c.beginPath();
c.arc(-1,0,3.4f,0,TAU);
c.fill();
c.restore();
if((jt(s.v37bag) && jt(jlen(s.v37bag)))){for(int i=0;i < jlen(s.v37bag);i++){c.fillCol=ING[s.v37bag[i]].col;c.beginPath();c.arc(s.x - 6 + i * 4,s.y + 16,1.8f,0,TAU);c.fill();}}
        }
        // [z9_v37art.js] patch 2
        public static void drawHunterFace__2(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
drawHunterFace__1(c,id,cx,cy,S,mood,chx);
if(id != "pierre"){return;}
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
c.fillCol="#c8323a";
c.beginPath();
c.moveTo(-22,40);
c.lineTo(0,58);
c.lineTo(22,40);
c.lineTo(10,36);
c.lineTo(0,44);
c.lineTo(-10,36);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(-6,52);
c.lineTo(-14,72);
c.lineTo(0,62);
c.lineTo(14,72);
c.lineTo(6,52);
c.fill();
c.fillCol="#b8b4a8";
foreach(var y in new float[]{74,90,106}){foreach(var x in new float[]{-26,26}){c.beginPath();c.arc(x,y,3.4f,0,TAU);c.fill();}}
c.fillCol="rgba(0,0,0,.08)";
c.beginPath();
c.ellipse(0,104,70,20,0,PI,TAU);
c.fill();
c.fillCol="rgba(220,110,100,.28)";
c.beginPath();
c.ellipse(-26,10,12,8,0,0,TAU);
c.ellipse(26,10,12,8,0,0,TAU);
c.fill();
c.fillCol="#3a2a20";
c.beginPath();
c.moveTo(0,16);
c.quadraticCurveTo(-16,10,-30,18);
c.quadraticCurveTo(-38,24,-42,16);
c.quadraticCurveTo(-36,28,-20,26);
c.quadraticCurveTo(-8,24,0,20);
c.quadraticCurveTo(8,24,20,26);
c.quadraticCurveTo(36,28,42,16);
c.quadraticCurveTo(38,24,30,18);
c.quadraticCurveTo(16,10,0,16);
c.fill();
var hg=c.createLinearGradient(0,-140,0,-40);
hg.addColorStop(0,"#ffffff");
hg.addColorStop(1,"#dcd8cc");
c.fillCol=hg;
c.fillRect(-40,-62,80,22);
c.beginPath();
foreach(var (x,y,r) in new[]{new float[]{-30,-82,24},new float[]{0,-96,30},new float[]{30,-82,24},new float[]{-14,-112,22},new float[]{16,-112,22}}){c.moveTo(x + r,y);c.arc(x,y,r,0,TAU);}
c.fill();
c.strokeCol="rgba(120,110,90,.35)";
c.lineWidth=2;
c.beginPath();
c.moveTo(-40,-62);
c.lineTo(40,-62);
for(int x=-28;x <= 28;x+=14){c.moveTo(x,-60);c.lineTo(x,-42);}
c.stroke();
c.restore();
        }
        // [z9_v37art.js]
        public static void drawIngIcon(Cv c, string type, float x, float y, float s, float t)
        {
c.save();
c.translate(x,y);
c.scaleBy(s / 10f,s / 10f);
var g=ING[type];
if(type == "mush"){c.fillCol="#e8dcc8";c.fillRect(-2,-1,4,6);c.fillCol="#b8783a";c.beginPath();c.ellipse(0,-1,7,4.4f,0,PI,TAU);c.fill();c.fillCol="#f0e0c0";c.beginPath();c.arc(-3,-3,1,0,TAU);c.arc(2,-4,0.8f,0,TAU);c.fill();}else {if(type == "pot"){c.fillCol="#c8a060";c.beginPath();c.ellipse(0,0,6,4.4f,0.3f,0,TAU);c.fill();c.fillCol="#8a6a30";c.beginPath();c.arc(-2,-1,0.8f,0,TAU);c.arc(2,1,0.8f,0,TAU);c.fill();}else {if(type == "meat"){c.fillCol="#c85050";c.beginPath();c.ellipse(-1,0,6,4.6f,0.4f,0,TAU);c.fill();c.fillCol="#f0e8e0";c.fillRect(3,-1,5,2);c.beginPath();c.arc(8,-1.4f,1.4f,0,TAU);c.arc(8,1.4f,1.4f,0,TAU);c.fill();}else {if(type == "cab"){c.fillCol="#8ac860";c.beginPath();c.arc(0,0,6,0,TAU);c.fill();c.strokeCol="#5a9a3a";c.lineWidth=1;c.beginPath();c.arc(0,0,3.6f,0,TAU);c.moveTo(0,-6);c.lineTo(0,6);c.stroke();}else {if(type == "gar"){c.fillCol="#f0ece0";c.beginPath();c.moveTo(0,-7);c.quadraticCurveTo(7,-2,5,4);c.quadraticCurveTo(0,7,-5,4);c.quadraticCurveTo(-7,-2,0,-7);c.fill();c.strokeCol="#c8c0b0";c.lineWidth=0.8f;c.beginPath();c.moveTo(0,-6);c.lineTo(0,5);c.stroke();}else {c.fillCol="#a01a4a";c.beginPath();c.arc(0,1,5.4f,0,TAU);c.fill();c.fillCol="#4a9a3a";c.beginPath();c.moveTo(0,-4);c.lineTo(-4,-10);c.lineTo(-1,-5);c.lineTo(2,-11);c.lineTo(1,-4);c.fill();c.fillCol="#d84a7a";c.beginPath();c.arc(-1.6f,-0.4f,1.2f,0,TAU);c.fill();}}}}}
c.restore();
        }
        // [z9_v37art.js] patch 1
        public static void drawItemIcon__1(Cv c, string type, float x, float y, float s)
        {
if(!jt(isSoup(type))){{drawItemIcon__0(c,type,x,y,s);return;}}
c.save();
c.translate(x,y);
c.scaleBy(s / 20f,s / 20f);
c.fillCol="#4a3424";
c.beginPath();
c.ellipse(0,2,12,7,0,0,PI);
c.lineTo(-12,2);
c.fill();
c.fillCol="#6a4a32";
c.beginPath();
c.ellipse(0,2,12,4,0,0,TAU);
c.fill();
c.fillCol=ITEMS[type].col;
c.beginPath();
c.ellipse(0,2,10,3,0,0,TAU);
c.fill();
c.strokeCol="rgba(240,240,240,.7)";
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(-4,-2);
c.quadraticCurveTo(-6,-7,-3,-11);
c.moveTo(3,-2);
c.quadraticCurveTo(1,-7,4,-11);
c.stroke();
if(type == "soup_b"){c.fillCol="#fff";c.beginPath();c.arc(3,1.5f,2,0,TAU);c.fill();}
c.restore();
        }
        // [z9_v37art.js]
        public static float v37Seen(float x, float y, O_cam V)
        {
return jor((G.role == 'k' || dxy(x,y,V.x,V.y) < 90),jand(G.vis,canView(G.vis,x,y)));
        }
        // [z9_v37art.js]
        public static void drawV37Ground(Cv c, float inView)
        {
var E=G.v37;
if(!jt(E)){return;}
var t=G.t;
var V=viewEnt();
foreach(var d in E.drops){if((jt(inView) && !jt(inView(d.x,d.y,10)))){continue;}if(!jt(v37Seen(d.x,d.y,V))){continue;}var a=Mathf.Max(0,1 - (float)d.t / d.life);c.fillCol=hexA(d.col,0.75f * a);c.beginPath();c.arc(d.x,d.y,(jt(d.dag) ? 3 : 1.8f),0,TAU);c.fill();}
foreach(var g in E.ings){if((jt(inView) && !jt(inView(g.x,g.y,20)))){continue;}if(((!((jt(isPierre(V)) && dxy(g.x,g.y,V.x,V.y) < 260)) && !(((G.role == 's' && jt(G.vis)) && jt(canView(G.vis,g.x,g.y))))) && dxy(g.x,g.y,V.x,V.y) > 90)){continue;}var b=Mathf.Sin(g.t * 3) * 1.5f;c.fillCol=(jt(g.beet) ? "rgba(200,40,110,.22)" : "rgba(255,230,180,.16)");c.beginPath();c.arc(g.x,g.y,(jt(g.beet) ? 14 : 11),0,TAU);c.fill();drawIngIcon(c,g.type,g.x,g.y + b,(jt(g.beet) ? 11 : 9),t);}
var C=E.caul;
if((jt(C) && (!jt(inView) || jt(inView(C.x,C.y,60))))){c.save();c.translate(C.x,C.y);var dead=C.hp <= 0;if(!jt(dead)){for(int i=0;i < 4;i++){var ph=(t * 2 + i / 4f) % 1;c.fillCol="rgba(255," + (140 + i * 20) + ",40," + 0.6f * (1 - ph) + ")";c.beginPath();c.arc(-8 + i * 5,10 - ph * 6,3 - ph * 2,0,TAU);c.fill();}}c.fillCol="rgba(0,0,0,.4)";c.beginPath();c.ellipse(2,10,24,9,0,0,TAU);c.fill();if(jt(dead)){c.rotate(1.3f);c.fillCol="#2a2420";c.beginPath();c.ellipse(0,0,20,14,0,0,TAU);c.fill();c.fillCol="#4a3a30";c.beginPath();c.ellipse(14,0,6,13,0,0,TAU);c.fill();c.restore();}else {var hit=(G.t - C.hitT < 0.25f ? rnd(-2,2) : 0);c.translate(hit,0);c.fillCol="#2a2420";c.beginPath();c.ellipse(0,0,21,16,0,0,TAU);c.fill();c.strokeCol="#8a7a68";c.lineWidth=2.4f;c.beginPath();c.ellipse(0,-4,21,8,0,0,TAU);c.stroke();c.fillCol=(jt(C.used) ? "#3a2a20" : (jt(jlen(C.@in)) ? (piRecipe(C.@in) == "soup_b" ? "#a01a3a" : (jlen(C.@in) >= 3 ? "#7a8a8a" : "#b8905a")) : "#1a1410"));c.beginPath();c.ellipse(0,-4,18,6,0,0,TAU);c.fill();if((jt(jlen(C.@in)) && !jt(C.used))){for(int i=0;i < 3;i++){var ph=(t * 0.7f + i / 3f) % 1;c.fillCol="rgba(240,240,240," + 0.45f * (1 - ph) + ")";c.beginPath();c.arc(-6 + i * 6,-8 - ph * 18,2.2f + ph * 2,0,TAU);c.fill();}}c.fillCol="#8a7a68";c.fillRect(-25,-6,5,3);c.fillRect(20,-6,5,3);var w=C.max * 7;for(int i=0;i < C.max;i++){c.fillCol=(i < C.hp ? "#ffcf8a" : "rgba(80,60,40,.8)");c.fillRect(-w / 2f + i * 7,-28,5,3);}c.font="bold 8px sans-serif";c.textAlign="center";c.fillCol="#ffd8a0";c.fillText((jt(C.used) ? "суп готов" : "котёл " + jlen(C.@in) + ((jt(jlen(C.@in)) ? " · " + ((jt(piRecipe(C.@in)) ? (ITEMS[(int)(piRecipe(C.@in))]).name : "мало")) : ""))),0,-32);c.restore();}}
        }
        // [z9_v37art.js] patch 1
        public static float crossTint__1(Cv c, float inView)
        {
var r=crossTint__0(c,inView);
try{if(jt(G)){c.save();c.globalCompositeOperation="source-over";drawV37Ground(c,inView);c.restore();}}catch(System.Exception e){console.error(e);}
return r;
        }
        // [z9_v37art.js]
        public static void drawV37Above(Cv c, float t, float V, float inView)
        {
var E=G.v37;
if(!jt(E)){return;}
foreach(var p in E.proj){if((jt(inView) && !jt(inView(p.x,p.y,40)))){continue;}c.save();c.translate(p.x,p.y);c.rotate(p.a);if(p.kind == "dagger"){c.shadowColor="#ff2a34";c.shadowBlur=8;c.fillCol="#e0202a";c.beginPath();c.moveTo(-6,-1.6f);c.lineTo(10,0);c.lineTo(-6,1.6f);c.fill();c.fillCol="#8a8a90";c.fillRect(-9,-2.4f,3,4.8f);}else {if(p.kind == "sword"){c.shadowColor="#ffffff";c.shadowBlur=12;c.fillCol="rgba(255,255,255,.25)";c.fillRect(-34,-3,30,6);c.fillCol="#f4f4f8";c.beginPath();c.moveTo(-14,-2);c.lineTo(20,0);c.lineTo(-14,2);c.fill();c.fillCol="#2a2a30";c.fillRect(-20,-3.5f,6,7);c.fillCol="#c8c8d0";c.fillRect(-15,-5,2,10);}else {c.rotate(p.rot);c.fillCol="#b8bcc2";c.beginPath();c.moveTo(-3,-1.6f);c.lineTo(10,0);c.lineTo(-3,1.6f);c.fill();c.fillCol="#4a2a18";c.fillRect(-9,-1.8f,6,3.6f);}}c.restore();}
foreach(var s in G.surv){if(((s.state != "normal" && s.state != "downed") && s.state != "hidden")){continue;}if((jt(inView) && !jt(inView(s.x,s.y,40)))){continue;}if(s.v37ring > 0){var b=Mathf.Sin(G.t * 30) * 1.5f;c.save();c.translate(s.x + b,s.y - 30);c.fillCol="#2a2a30";rrect(c,-4,-7,8,14,2);c.fill();c.fillCol="#7ad0ff";c.fillRect(-3,-5.5f,6,8);c.strokeCol="rgba(255,255,255,.7)";c.lineWidth=1.2f;for(int i=1;i < 3;i++){c.beginPath();c.arc(0,0,6 + i * 4,-0.7f,0.7f);c.stroke();c.beginPath();c.arc(0,0,6 + i * 4,PI - 0.7f,PI + 0.7f);c.stroke();}c.restore();}if((jt(s.v37dag) && jt(jlen(s.v37dag)))){for(int i=0;i < jlen(s.v37dag);i++){c.save();c.translate(s.x - 5 + i * 4,s.y - 8);c.rotate(-0.8f + i * 0.3f);c.fillCol="#e0202a";c.fillRect(-1,-8,2,8);c.fillCol="#8a8a90";c.fillRect(-2,0,4,1.6f);c.restore();}}if(jt(s.v37pois)){c.fillCol="rgba(120,170,40," + (0.4f + 0.2f * Mathf.Sin(G.t * 5)) + ")";c.beginPath();c.arc(s.x,s.y,15,0,TAU);c.fill();}}
foreach(var sc in E.scares){var a=Mathf.Max(0,1 - (float)sc.t / 1.6f);c.font="bold " + (12 + sc.t * 6) + "px sans-serif";c.textAlign="center";c.fillCol="rgba(240,240,240," + a + ")";c.fillText("?!",sc.x,sc.y - 24 - sc.t * 10);}
        }
        // [z9_v37art.js] patch 6
        public static void drawV32Above__6(Cv c, float t, float V, float inView)
        {
drawV32Above__5(c,t,V,inView);
try{if(jt(G)){drawV37Above(c,t,V,inView);}}catch(System.Exception e){console.error(e);}
        }
        // [z9_v37art.js]
        public static void edgeMark(float x, float y, string col, float draw)
        {
var c=ctx;
var sx=(x - G.cam.x) * VS + W / 2f;var sy=(y - G.cam.y) * VS + H / 2f;
float m=34;
if((((sx > m && sx < W - m) && sy > m + 20) && sy < H - m)){return;}
var ex=clamp(sx,m,W - m);var ey=clamp(sy,m + 24,H - m - 30);
c.save();
c.translate(ex,ey);
c.fillCol="rgba(0,0,0,.55)";
c.beginPath();
c.arc(0,0,13,0,TAU);
c.fill();
c.strokeCol=col;
c.lineWidth=2;
c.stroke();
var a=Mathf.Atan2(sy - ey,sx - ex);
c.fillCol=col;
c.beginPath();
c.moveTo(Mathf.Cos(a) * 19,Mathf.Sin(a) * 19);
c.lineTo(Mathf.Cos(a + 0.4f) * 13,Mathf.Sin(a + 0.4f) * 13);
c.lineTo(Mathf.Cos(a - 0.4f) * 13,Mathf.Sin(a - 0.4f) * 13);
c.fill();
draw(c);
c.restore();
        }
        // [z9_v37art.js]
        public static void drawV37HUD(float V)
        {
var Y=G.you;
var c=ctx;
var E=G.v37;
if(!jt(E)){return;}
c.textBaseline="middle";
if(((G.role == 's' && jt(isPierre(Y))) && Y.state == "normal")){if(((jt(E.caul) && E.caul.hp > 0) && !jt(E.caul.used))){edgeMark(E.caul.x,E.caul.y,"#ffcf8a",(c)=>{c.save();c.scaleBy(0.7f,0.7f);c.fillCol="#2a2420";c.beginPath();c.ellipse(0,2,10,7,0,0,TAU);c.fill();c.strokeCol="#c8b8a0";c.lineWidth=1.6f;c.beginPath();c.moveTo(-12,-2);c.lineTo(12,-2);c.stroke();c.restore();});}foreach(var g in E.ings){if((dxy(g.x,g.y,Y.x,Y.y) < 700 || jt(g.beet))){edgeMark(g.x,g.y,(jt(g.beet) ? "#ff5aa0" : "#d8c8a0"),(c)=>drawIngIcon(c,g.type,0,0,7,0));}}var bag=jor(Y.v37bag,new List<object>());var x0=W / 2f - 60;var y0=H - 46;c.fillCol="rgba(0,0,0,.55)";c.fillRect(x0 - 6,y0 - 12,132,24);c.font="bold 10px sans-serif";c.textAlign="left";c.fillCol="#ffd8a0";c.fillText("Сумка",x0,y0);for(int i=0;i < PI_.CAP;i++){c.strokeCol="rgba(255,220,160,.5)";c.strokeRect(x0 + 40 + i * 20,y0 - 8,16,16);if(jt(bag[i])){drawIngIcon(c,bag[i],x0 + 48 + i * 20,y0,6,0);}}}
if(((G.role == 's' && jt(Y.v37dag)) && jt(jlen(Y.v37dag)))){c.font="bold 11px sans-serif";c.textAlign="center";c.fillCol="#ff6a7a";c.fillText("Кинжалов в тебе: " + jlen(Y.v37dag) + " · выпадет через " + Mathf.Ceil(Mathf.Min(/*...*/Y.v37dag.SelectL((d)=>d.t))) + " с",W / 2f,H - 64);}
if((G.role == 's' && jt(Y.v37pois))){c.font="bold 11px sans-serif";c.textAlign="center";c.fillCol="#b8e060";c.fillText("Яд Железного супа: здоровье уйдёт до " + Y.v37pois.floor,W / 2f,H - 78);}
if((G.role == 'k' && Y.kind == 'k')){if(jt(isSuz(Y))){var n=szLeft(Y);var x0=W / 2f - 70;var y0=H - 50;c.fillCol="rgba(0,0,0,.6)";c.fillRect(x0 - 4,y0 - 14,148,30);for(int i=0;i < SZ.N;i++){c.fillCol=(i < n ? "#e0202a" : "rgba(120,40,40,.4)");c.save();c.translate(x0 + 8 + i * 12,y0 - 2);c.rotate(-0.5f);c.fillRect(-1.5f,-8,3,12);c.restore();}c.fillCol="rgba(255,255,255,.15)";c.fillRect(x0 + 60,y0 - 6,80,6);c.fillCol=(jt(Y.suzHop) ? "#ffb0c0" : "#e8e0e8");c.fillRect(x0 + 60,y0 - 6,80 * (jor(Y.suzSta,0)),6);c.font="bold 9px sans-serif";c.textAlign="left";c.fillCol="#ffd0d8";c.fillText("скорость +" + jround(szBonus(Y) * 100) + "%",x0 + 60,y0 + 8);}if(jt(isKrik(Y))){c.font="bold 10px sans-serif";c.textAlign="center";c.fillCol="#e8e8e8";var n=Mathf.Min(KR.POSE_MAX,jor(Y.krDowns,0));c.fillText(((Y.krSt > 0 ? "Из тени · " + Mathf.Ceil(Y.krSt) + " с · " : "")) + "Он позирует: +" + jround(n * KR.POSE * 100) + "% к перезарядке",W / 2f,H - 50);if(Y.krSt > 0){var vg=c.createRadialGradient(W / 2f,H / 2f,H * 0.4f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);vg.addColorStop(0,"rgba(0,0,0,0)");vg.addColorStop(1,"rgba(0,0,0,.45)");c.fillCol=vg;c.fillRect(0,0,W,H);}}if(jt(is001(Y))){c.font="bold 10px sans-serif";c.textAlign="center";c.fillCol="#f0c870";c.fillText("Разгон +" + jround((jor(Y.e1r,0)) * 100) + "%",W / 2f,H - 50);}}
c.textBaseline="alphabetic";
        }
        // [z9_v37art.js] patch 4
        public static void drawV32HUD__4(float V)
        {
drawV32HUD__3(V);
try{if(jt(G)){drawV37HUD(V);}}catch(System.Exception e){console.error(e);}
        }
        // [z9_v37art.js] patch 4
        public static void setupButtons__4(float role)
        {
var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);
var m=jand(jand(role == "k",ch),(ch.id == "krik" ? BTN_ROLE.kk : (ch.id == "suzuya" ? BTN_ROLE.kz : (ch.id == "e001" ? BTN_ROLE.k1 : (ch.id == "springtrap" ? BTN_ROLE.kst : null)))));
if(jt(m)){var keep=BTN_ROLE.k;BTN_ROLE.k=m;try{setupButtons__3(role);}finally{BTN_ROLE.k=keep;}if((ch.id == "springtrap" && ch.skinId == "x_springtrap_arima")){((S_("b5")).querySelector("svg")).outerHTML=SVG.sword2;((S_("b5")).querySelector("span")).textContent="Меч";}return;}
setupButtons__3(role);
        }
        // [z9_v37art.js] patch 4
        public static void updateButtons__4()
        {
updateButtons__3();
if(!jt(G)){return;}
var Y=G.you;
void set(string id,string label,float cd,float off,float hot){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
if((G.role == 's' && jt(isPierre(Y)))){var C=piNearCaul(Y);var bag=jlen(jor(Y.v37bag,new List<object>()));var ch=Y.chan;set("b3",((jt(ch) && ch.type == "cook") ? "Варю…" : ((jt(C) && !jt(C.used)) ? (jt(bag) ? "В котёл (" + bag + ")" : (jlen(C.@in) >= 2 ? "Варить!" : "Котёл")) : "Котёл" + ((jt(bag) ? " " + bag + "/4" : "")))),(float)Y.abCd / Y.ch.abil.cd,jor(((Y.abCd > 0 || !(!jt(ch))) || !jt(C)),C.used),(((!(!jt(C)) && !jt(C.used)) && (bag > 0 || jlen(C.@in) >= 2)) && !jt(ch)));return;}
if(G.role != 'k'){return;}
if(jt(isKrik(Y))){set("b3","Звонок",(float)Y.powCd / Y.ch.pow.cd,Y.powCd > 0,Y.powCd <= 0);set("b5",(Y.krSt > 0 ? "Тень " + Mathf.Ceil(Y.krSt) : "Из тени"),((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd,(jor(Y.powCd2,0)) > 0,!(Y.powCd2 > 0));var tg=krScareTarget(Y);set("b6",(jt(tg) ? "Фильм?!" : "Фильм?"),((float)(jor(Y.powCd3,0))) / Y.ch.pow3.cd,((jor(Y.powCd3,0)) > 0 || !jt(tg)),(!(!jt(tg)) && !(Y.powCd3 > 0)));}else {if(jt(isSuz(Y))){var n=szLeft(Y);set("b3","Кинжал (" + n + ")",(float)Y.powCd / Y.ch.pow.cd,((Y.powCd > 0 || n <= 0) || !(!jt(Y.carry))),(Y.powCd <= 0 && n > 0));set("b5",(jt(Y.suzHop) ? "Прыжки ✓" : "Прыжки"),1 - (jor(Y.suzSta,0)),((jor(Y.suzSta,0)) < 0.3f && !jt(Y.suzHop)),!(!jt(Y.suzHop)));if(Y.suzD2 > 0){set("b2","Рывок 2!",0,false,true);}}else {if(jt(is001(Y))){set("b3","БЕТА",1,true,false);}}}
        }
        // [z9_v37art.js] patch 4
        public static string v31KillerStatus__4(Ent Y)
        {
if(jt(isKrik(Y))){return (Y.krSt > 0 ? "Из тени: тебя не слышно · " + Mathf.Ceil(Y.krSt) + " с" : (jt(krScareTarget(Y)) ? "Выживший спиной к тебе — жми «Фильм?»" : "Позвони, подкрадись сзади, напугай"));}
if(jt(isSuz(Y))){return "Кинжалов: " + szLeft(Y) + "/4 · скорость +" + jround(szBonus(Y) * 100) + "%" + ((jt(Y.suzHop) ? " · прыжки" : ""));}
if(jt(is001(Y))){return "БЕТА: только пассивка · разгон +" + jround((jor(Y.e1r,0)) * 100) + "%";}
try{return v31KillerStatus__3(Y);}catch(System.Exception e){return "";}
        }
        // [z9_v37art.js]
        public static Dictionary<string,string> V37_CREDIT=new Dictionary<string,string>{{"krik",KRIK_CREDIT},{"suzuya",SUZUYA_CREDIT}};
        // [z9_v37art.js] patch 5
        public static void renderColl__5()
        {
renderColl__4();
var list=((collSide == "h" ? HUNTERS : KILLERS)).WhereL((c)=>chVisible(c.id));
var cards=(S_("collGrid")).querySelectorAll(".card");
jeach(list,(ch,i)=>{var d=cards[i];if(!jt(d)){return;}if((jt(ch.beta) && !jt(d.querySelector(".beta-tag")))){var n=d.children[1];var tg=document.createElement("span");tg.className="fnaf-tag beta-tag";tg.style.cssText="background:#4a1a0a;border-color:#f0a040;color:#ffd080";tg.textContent="БЕТА";if(jt(n)){n.appendChild(tg);}}if((jt(ch.gift) && !jt(d.querySelector(".gift-tag")))){var n=d.children[1];var tg=document.createElement("span");tg.className="fnaf-tag gift-tag";tg.textContent="🎁";if(jt(n)){n.appendChild(tg);}}});
var sel=jor(list.Find1((x)=>x.id == collSel),list[0]);
var det=S_("collDet");
if((!jt(sel) || !jt(det))){return;}
if(jt(sel.beta)){foreach(var a in det.querySelectorAll(".abil")){if(jt(a.innerHTML.Contains(" (перезарядка 0 с)"))){a.innerHTML=jrep(a.innerHTML," (перезарядка 0 с)","");}}var nm=det.querySelector(".nm");if((jt(nm) && !jt(nm.querySelector(".beta-tag")))){nm.insertAdjacentHTML("beforeend"," <span class=\"fnaf-tag beta-tag\" style=\"background:#4a1a0a;border-color:#f0a040;color:#ffd080\">БЕТА</span>");}if(!jt(det.querySelector(".v37beta"))){det.insertAdjacentHTML("beforeend","<div class=\"abil v37beta\" style=\"border-color:#a06a2a;color:#ffd890\">БЕТА: персонаж не доделан. Работает только пассивка, умения появятся в следующих обновлениях.</div>");}}
if((jt(V37_CREDIT[sel.id]) && !jt(det.querySelector(".v37cr")))){det.insertAdjacentHTML("beforeend","<div class=\"abil v37cr\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Фан-трибьют. " + esc(V37_CREDIT[sel.id]) + "</div>");}
if((sel.id == "springtrap" && !jt(det.querySelector(".v37cr")))){det.insertAdjacentHTML("beforeend","<div class=\"abil v37cr\" style=\"border-color:#8a6a2a;color:#e8d0a0;font-size:11px\">Скин «Арима Спрингтрап»: " + esc(ARIMA_CREDIT) + "</div>");}
if((jt(sel.gift) && !jt(S.unl.k.Contains(sel.id)))){var b=S_("detBuy");if(jt(b)){b.outerHTML="<button class=\"btn alt small dis\">Был подарком на Хэллоуин 2026</button>";}}
        }
        // [z9_v37art.js] patch 2
        public static void skinPortraitFX__2(Cv c, string fx, float w, float h, float t, Ch ch)
        {
if(fx != "arima"){{skinPortraitFX__1(c,fx,w,h,t,ch);return;}}
c.save();
var g=c.createRadialGradient(w / 2f,h * 0.4f,w * 0.1f,w / 2f,h / 2f,w * 0.7f);
g.addColorStop(0,"rgba(255,255,255,.10)");
g.addColorStop(1,"rgba(200,210,230,0)");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.fillCol="#f2f1ec";
c.beginPath();
c.moveTo(w * 0.06f,h);
c.lineTo(w * 0.2f,h * 0.74f);
c.lineTo(w * 0.42f,h * 0.8f);
c.lineTo(w * 0.36f,h);
c.closePath();
c.moveTo(w * 0.94f,h);
c.lineTo(w * 0.8f,h * 0.74f);
c.lineTo(w * 0.58f,h * 0.8f);
c.lineTo(w * 0.64f,h);
c.closePath();
c.fill();
c.fillCol="#1a1a20";
c.beginPath();
c.moveTo(w * 0.47f,h * 0.82f);
c.lineTo(w * 0.53f,h * 0.82f);
c.lineTo(w * 0.55f,h);
c.lineTo(w * 0.45f,h);
c.fill();
c.save();
c.translate(w * 0.84f,h * 0.92f);
c.rotate(-0.45f);
c.fillCol="#2a2a30";
c.fillRect(-w * 0.018f,0,w * 0.036f,h * 0.12f);
c.fillCol="#c8c8d0";
c.fillRect(-w * 0.05f,-h * 0.01f,w * 0.1f,h * 0.02f);
var bg=c.createLinearGradient(-w * 0.02f,0,w * 0.02f,0);
bg.addColorStop(0,"#9aa0aa");
bg.addColorStop(0.5f,"#ffffff");
bg.addColorStop(1,"#aab0ba");
c.fillCol=bg;
c.beginPath();
c.moveTo(-w * 0.016f,0);
c.lineTo(-w * 0.012f,-h * 0.62f);
c.lineTo(w * 0.004f,-h * 0.68f);
c.lineTo(w * 0.016f,0);
c.fill();
c.restore();
c.strokeCol="rgba(255,255,255," + (0.25f + 0.2f * Mathf.Sin(t * 2)) + ")";
c.lineWidth=w * 0.006f;
c.beginPath();
c.moveTo(w * 0.1f,h * 0.15f);
c.lineTo(w * 0.5f,h * 0.05f);
c.stroke();
c.restore();
        }
        // [z9_v37art.js] patch 2
        public static void skinTopFX__2(Cv c, Killer e, float t)
        {
if(e.ch.fx != "arima"){{skinTopFX__1(c,e,t);return;}}
c.save();
c.translate(e.x,e.y);
c.rotate(e.face);
c.fillCol="rgba(242,241,236,.95)";
c.beginPath();
c.moveTo(-6,-13);
c.quadraticCurveTo(-24,0,-6,13);
c.lineTo(-12,0);
c.closePath();
c.fill();
if(!(e.powCd2 > 0)){c.fillCol="#f4f4f8";c.beginPath();c.moveTo(8,10);c.lineTo(34,13);c.lineTo(8,12.5f);c.fill();c.fillCol="#2a2a30";c.fillRect(3,9.5f,6,3.6f);}
c.restore();
        }
        // [z9_v37art.js]
        public static O_INTRO INTRO=new O_INTRO{chorist=new List<string>{"stage","Главная сцена. Песня ещё не допета."},huntsman=new string[]{"forest","Лесное шоу начинается."},announcer=new List<string>{"speakers","«Внимание всем: нарушитель»."},midnight=new List<string>{"party","Таймер остановился в 00:00."},moloch=new List<string>{"arena","Мотор автодрома ревёт."},springtrap=new string[]{"vent","Скрежет в вентиляции…"},freddy=new List<string>{"stage","Шоу во тьме. Ты в первом ряду."},hippo86=new string[]{"tent","Шатёр открыт. Заходи."},catdog=new string[]{"party","Две головы, один голод."},spinner=new string[]{"web","Паутина уже натянута."},grimy=new string[]{"sewer","Из лужи что-то смотрит."},dolly=new string[]{"party","Раз, два, три, четыре, пять…"},ryuk=new string[]{"moon","Скучно. Давай поиграем."},michael=new string[]{"hall","Он просто стоит в конце коридора."},ennard=new List<string>{"vent","Провода шуршат совсем рядом."},mikami=new List<string>{"pages","«Удалить»."},krik=new List<string>{"phone","«Какой твой любимый фильм ужасов?»"},suzuya=new List<string>{"blood","«Давай поиграем!»"},e001=new List<string>{"workshop","Прототип 001. «Случай 34»."},jasonk=new List<string>{"fog","Туман над озером."}};
        // [z9_v37art.js]
        public static void introBG__0(Cv c, float w, float h, float th, float t, float turned)
        {
var R=mulberry(11);
c.fillCol="#050406";
c.fillRect(0,0,w,h);
if(th == "stage"){var g=c.createRadialGradient(w / 2f,h * 0.1f,10,w / 2f,h * 0.6f,h * 0.9f);g.addColorStop(0,(jt(turned) ? "rgba(255,230,170,.55)" : "rgba(255,230,170,.35)"));g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.beginPath();c.moveTo(w * 0.42f,0);c.lineTo(w * 0.58f,0);c.lineTo(w * 0.78f,h);c.lineTo(w * 0.22f,h);c.fill();foreach(var sd in new float[]{0,1}){c.fillCol="#4a0c14";c.beginPath();var x0=(jt(sd) ? w : 0);var dir=(jt(sd) ? -1 : 1);c.moveTo(x0,0);c.lineTo(x0 + dir * w * 0.2f,0);c.quadraticCurveTo(x0 + dir * w * 0.13f,h * 0.5f,x0 + dir * w * 0.17f,h);c.lineTo(x0,h);c.fill();c.strokeCol="rgba(0,0,0,.4)";c.lineWidth=4;for(int i=1;i < 5;i++){c.beginPath();c.moveTo(x0 + dir * w * 0.04f * i,0);c.quadraticCurveTo(x0 + dir * w * 0.035f * i,h * 0.5f,x0 + dir * w * 0.04f * i,h);c.stroke();}}c.fillCol="#1a1008";c.fillRect(0,h * 0.86f,w,h * 0.14f);c.fillCol="#3a2410";c.fillRect(0,h * 0.86f,w,4);}else {if(th == "forest"){for(int i=0;i < 14;i++){c.fillCol="rgba(20,30,18," + (0.5f + R() * 0.5f) + ")";var x=R() * w;c.fillRect(x,0,w * 0.03f + R() * w * 0.03f,h);}c.fillCol="rgba(180,220,160,.06)";c.fillRect(0,h * 0.5f,w,h * 0.5f);}else {if(th == "speakers"){for(int i=0;i < 6;i++){var x=w * (0.1f + i * 0.16f);var y=h * (0.15f + i % 2 * 0.1f);c.fillCol="#2a2e34";c.beginPath();c.moveTo(x - 20,y - 12);c.lineTo(x + 20,y - 24);c.lineTo(x + 20,y + 24);c.lineTo(x - 20,y + 12);c.fill();c.strokeCol="rgba(200,255,74," + (0.3f + 0.3f * Mathf.Sin(t * 12 + i)) + ")";c.lineWidth=2;for(int j=1;j < 3;j++){c.beginPath();c.arc(x + 20,y,10 * j + t * 40 % 10,-0.6f,0.6f);c.stroke();}}}else {if(th == "party"){for(int i=0;i < 30;i++){c.fillCol=(new string[]{"#ff4a8a","#ffe14a","#4affd8","#8a6aff"})[(int)(i % 4)];c.globalAlpha=0.25f;c.fillRect(R() * w,(R() * h + t * 40 * (0.5f + R())) % h,6,3);}c.globalAlpha=1;var g=c.createRadialGradient(w / 2f,h / 2f,10,w / 2f,h / 2f,h);g.addColorStop(0,"rgba(80,60,120,.25)");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.fillRect(0,0,w,h);}else {if(th == "arena"){for(int i=0;i < 8;i++){c.fillCol=(jt(i % 2) ? "#d4a52a" : "#1a1a1a");c.fillRect(i * w / 8f,h * 0.8f,w / 8f,h * 0.06f);}var g=c.createRadialGradient(w / 2f,h * 0.3f,10,w / 2f,h / 2f,h);g.addColorStop(0,"rgba(255,60,40," + (0.2f + 0.15f * Mathf.Sin(t * 10)) + ")");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.fillRect(0,0,w,h);}else {if(th == "vent"){c.fillCol="#16140e";c.fillRect(0,0,w,h);c.strokeCol="#3a3628";c.lineWidth=h * 0.05f;for(int i=0;i < 9;i++){c.beginPath();c.moveTo(0,h * (0.08f + i * 0.11f));c.lineTo(w,h * (0.08f + i * 0.11f));c.stroke();}c.fillCol="rgba(232,230,160,.05)";c.fillRect(0,0,w,h);}else {if(th == "tent"){for(int i=0;i < 10;i++){c.fillCol=(jt(i % 2) ? "#7a1a20" : "#e8d8c0");c.globalAlpha=0.35f;c.beginPath();c.moveTo(w / 2f,-h * 0.2f);c.lineTo(i * w / 10f,h);c.lineTo((i + 1) * w / 10f,h);c.fill();}c.globalAlpha=1;}else {if(th == "web"){c.strokeCol="rgba(220,220,230,.25)";c.lineWidth=1.2f;for(int i=0;i < 12;i++){c.beginPath();c.moveTo(w / 2f,h / 2f);c.lineTo(w / 2f + Mathf.Cos(i / 12f * TAU) * w,h / 2f + Mathf.Sin(i / 12f * TAU) * w);c.stroke();}for(int r=40;r < w;r+=50){c.beginPath();c.arc(w / 2f,h / 2f,r,0,TAU);c.stroke();}}else {if(th == "sewer"){c.fillCol="#10140c";c.fillRect(0,0,w,h);c.fillCol="rgba(90,110,40,.35)";c.beginPath();c.ellipse(w / 2f,h * 0.92f,w * 0.4f,h * 0.1f,0,0,TAU);c.fill();}else {if(th == "moon"){c.fillCol="#0a0a14";c.fillRect(0,0,w,h);c.fillCol="#e8e4d0";c.beginPath();c.arc(w * 0.78f,h * 0.22f,h * 0.14f,0,TAU);c.fill();c.fillCol="#e8343a";for(int i=0;i < 5;i++){c.beginPath();c.arc(w * (0.1f + i * 0.06f),h * 0.9f,8,0,TAU);c.fill();}}else {if(th == "hall"){c.fillCol="#0c0c10";c.fillRect(0,0,w,h);c.fillCol="#16161c";c.beginPath();c.moveTo(0,0);c.lineTo(w * 0.35f,h * 0.25f);c.lineTo(w * 0.35f,h * 0.75f);c.lineTo(0,h);c.fill();c.beginPath();c.moveTo(w,0);c.lineTo(w * 0.65f,h * 0.25f);c.lineTo(w * 0.65f,h * 0.75f);c.lineTo(w,h);c.fill();c.fillCol="rgba(255,240,200," + (0.08f + 0.08f * ((Mathf.Sin(t * 23) > 0.6f ? 1 : 0))) + ")";c.fillRect(w * 0.4f,0,w * 0.2f,h * 0.08f);}else {if(th == "pages"){c.fillCol="#0c0c10";c.fillRect(0,0,w,h);for(int i=0;i < 7;i++){c.save();c.translate(R() * w,(R() * h + t * 30) % h);c.rotate(R() * 2);c.fillCol="rgba(230,230,234,.18)";c.fillRect(-20,-26,40,52);c.fillCol="rgba(20,20,20,.5)";for(int j=0;j < 6;j++){c.fillRect(-14,-20 + j * 7,28 * R(),2);}c.restore();}}else {if(th == "phone"){c.fillCol="#08080c";c.fillRect(0,0,w,h);var on=Mathf.Sin(t * 14) > 0;c.fillCol=(jt(on) ? "rgba(122,208,255,.12)" : "rgba(0,0,0,0)");c.fillRect(0,0,w,h);c.save();c.translate(w * 0.16f,h * 0.3f);c.rotate(Mathf.Sin(t * 40) * 0.08f);c.fillCol="#2a2a30";rrect(c,-18,-32,36,64,6);c.fill();c.fillCol=(jt(on) ? "#7ad0ff" : "#28485a");c.fillRect(-14,-26,28,44);c.restore();c.fillCol="rgba(255,255,255,.04)";for(int i=0;i < 40;i++){c.fillRect(R() * w,R() * h,1,1);}}else {if(th == "blood"){c.fillCol="#0c0406";c.fillRect(0,0,w,h);for(int i=0;i < 24;i++){var x=R() * w;var sp=0.5f + R();var y=(t * 120 * sp + R() * h) % (h + 40) - 20;c.fillCol="rgba(200,20,30,.7)";c.beginPath();c.ellipse(x,y,2,6,0,0,TAU);c.fill();}for(int i=0;i < 4;i++){c.save();c.translate(w * (0.12f + i * 0.05f),h * 0.75f);c.rotate(-0.4f + i * 0.2f);c.fillCol="#e0202a";c.beginPath();c.moveTo(-3,0);c.lineTo(0,-50);c.lineTo(3,0);c.fill();c.restore();}}else {if(th == "workshop"){c.fillCol="#0e0c0a";c.fillRect(0,0,w,h);c.fillCol="#3a3a3a";c.fillRect(0,h * 0.84f,w,h * 0.16f);c.fillCol="rgba(255,200,120," + (0.15f + 0.15f * ((Mathf.Sin(t * 31) > 0.3f ? 1 : 0))) + ")";c.beginPath();c.moveTo(w * 0.45f,0);c.lineTo(w * 0.55f,0);c.lineTo(w * 0.7f,h);c.lineTo(w * 0.3f,h);c.fill();c.fillCol="#f0c870";c.font="bold " + jround(h * 0.05f) + "px monospace";c.textAlign="left";c.fillText("INV. 001 · 1985",w * 0.05f,h * 0.94f);}else {if(th == "fog"){for(int i=0;i < 8;i++){c.fillCol="rgba(200,210,220,.06)";c.beginPath();c.ellipse((R() * w + t * 30) % w,h * (0.4f + R() * 0.5f),w * 0.3f,h * 0.08f,0,0,TAU);c.fill();}}}}}}}}}}}}}}}}}
        }
        // [z9_v37art.js]
        public static void introFace(Cv c, string id, Ch ch, float w, float h, float t, float jaw, float glow)
        {
var tall=(jt(ANIM_TALL[id]) && !((jt(ch) && ch.fx == "pumpkin")));
drawAnimFace(c,id,w / 2f,h * ((jt(tall) ? 0.62f : 0.55f)),h * ((jt(tall) ? 0.34f : 0.42f)),t,jaw,glow,ch);
        }
        // [z9_v37art.js]
        public static O_introOn introOn=null;
        // [z9_v37art.js]
        public static void playIntro(Jump k, float done)
        {
var id=k.ch.id;
var arima=isArima(k);
var th=(jor(INTRO[id],new string[]{"stage",""}))[0];
var cap=(jt(arima) ? "«Конец.»" : (jor(INTRO[id],new string[]{"",""}))[1]);
var D=(jt(arima) ? 3.0f : 2.7f);
var ov=document.createElement("div");
ov.id="introOv";
ov.style.cssText="position:fixed;inset:0;z-index:60;background:#000;touch-action:none";
var cv=document.createElement("canvas");
var dpr=Mathf.Min(jor(devicePixelRatio,1),2);
cv.width=jround(innerWidth * dpr);
cv.height=jround(innerHeight * dpr);
cv.style.cssText="width:100%;height:100%;display:block";
ov.appendChild(cv);
var skip=document.createElement("div");
skip.textContent="нажми, чтобы пропустить";
skip.style.cssText="position:absolute;right:12px;bottom:8px;font:11px sans-serif;color:rgba(255,255,255,.45)";
ov.appendChild(skip);
document.body.appendChild(ov);
var c=cv.getContext("2d");
c.scaleBy(dpr,dpr);
var w=innerWidth;var h=innerHeight;
var face=document.createElement("canvas");
face.width=jround(w);
face.height=jround(h);
var fc=face.getContext("2d");
var t0=now();
var fin=false;var stung=false;var turnSnd=false;
void end(){if(jt(fin)){return;}fin=true;introOn=null;ov.remove();done();}
ov.addEventListener("pointerdown",(e)=>{e.preventDefault();end();});
introOn=new O_introOn{end=end,t0=t0,id=id,arima=arima};
if(jt(arima)){setTimeout(()=>arimaVoice(3),1100);}
void step(){if(jt(fin)){return;}var t=(now() - t0) / 1000f;if(t >= D){end();return;}introDraw(c,fc,face,w,h,t,D,k,th,cap,arima);if((!jt(turnSnd) && t > ((jt(arima) ? 0.15f : 1.0f)))){turnSnd=true;AU.noise(0.25f,0.12f,new JO{{"f",(jt(arima) ? 4000 : 700)},{"slide",(jt(arima) ? 900 : 200)},{"q",1}});}if((!jt(stung) && t > ((jt(arima) ? 0.9f : 1.3f)))){stung=true;try{if(jt(arima)){AU.tone(1760,0.6f,"triangle",0.08f,new JO{{"slide",880}});AU.tone(110,1.1f,"sawtooth",0.12f,new JO{{"slide",55},{"lp",600}});}else{AU.stinger();}}catch(System.Exception e){}}requestAnimationFrame(step);}
requestAnimationFrame(step);
        }
        // [z9_v37art.js]
        public static void introDraw(Cv c, Cv fc, float face, float w, float h, float t, float D, Jump k, float th, float cap, float arima)
        {
var id=k.ch.id;var ch=k.ch;
if(jt(arima)){c.fillCol="#000";c.fillRect(0,0,w,h);var cuts=new[]{new float[]{0.15f,-0.35f},new float[]{0.35f,0.3f},new float[]{0.55f,-0.1f}};if(t > 0.9f){var g=c.createLinearGradient(0,0,0,h);g.addColorStop(0,"#e8eaf0");g.addColorStop(1,"#8a8e98");c.fillCol=g;c.globalAlpha=Mathf.Min(1,(t - 0.9f) * 3);c.fillRect(0,0,w,h);c.globalAlpha=1;for(int i=0;i < 14;i++){var R=mulberry(i + 3);c.fillCol="rgba(20,20,26,.5)";c.save();c.translate(R() * w,((t - 0.9f) * 60 * (0.5f + R()) + R() * h) % h);c.rotate(R() * 3 + t);c.beginPath();c.ellipse(0,0,7,2.2f,0,0,TAU);c.fill();c.restore();}var z=1 + Mathf.Max(0,0.12f - (t - 0.9f) * 0.1f);fc.clearRect(0,0,face.width,face.height);introFace(fc,id,ch,w,h,t,0.15f,1);c.save();c.translate(w / 2f,h / 2f);c.scaleBy(z,z);c.translate(-w / 2f,-h / 2f);c.drawImage(face,0,0,w,h);c.restore();var gl=t * 0.8f % 1;c.fillCol="rgba(255,255,255," + 0.6f * Mathf.Max(0,1 - Mathf.Abs(gl - 0.5f) * 6) + ")";c.fillRect(w * 0.3f + gl * w * 0.4f,h * 0.3f,w * 0.04f,h * 0.02f);}for(int i=0;i < jlen(cuts);i++){var ct=t - 0.12f - i * 0.18f;if(ct < 0){continue;}var (y0,sl)=cuts[i];var a=Mathf.Max(0,1 - ct * 1.4f);var L=Mathf.Min(1,ct * 6);c.strokeCol="rgba(255,255,255," + a + ")";c.lineWidth=3 + a * 8;c.shadowColor="#fff";c.shadowBlur=20;c.beginPath();c.moveTo(-20,h * (y0 + 0.25f));c.lineTo(-20 + (w + 40) * L,h * (y0 + 0.25f + sl * 0.4f));c.stroke();c.shadowBlur=0;}if(t > 1.3f){c.globalAlpha=Mathf.Min(1,(t - 1.3f) * 3);c.fillCol="rgba(0,0,0,.55)";c.fillRect(0,h * 0.78f,w,h * 0.22f);c.fillCol="#ffffff";c.font="bold " + jround(h * 0.075f) + "px serif";c.textAlign="center";c.fillText("АРИМА СПРИНГТРАП",w / 2f,h * 0.87f);c.fillCol="#ff6a6a";c.font="italic " + jround(h * 0.045f) + "px serif";c.fillText(cap,w / 2f,h * 0.94f);c.globalAlpha=1;}if(t > D - 0.3f){c.fillCol="rgba(0,0,0," + ((float)(t - (D - 0.3f))) / 0.3f + ")";c.fillRect(0,0,w,h);}return;}
float TURN=1.05f;float TT=0.22f;
var turned=t > TURN + TT / 2f;
introBG(c,w,h,th,t,turned);
fc.clearRect(0,0,face.width,face.height);
introFace(fc,id,ch,w,h,t,(jt(turned) ? Mathf.Min(1,(t - TURN) * 2) : 0),(jt(turned) ? 1 : 0));
if(!jt(turned)){fc.save();fc.globalCompositeOperation="source-atop";fc.fillCol="#07060a";fc.fillRect(0,0,face.width,face.height);var rim=fc.createLinearGradient(0,0,w,0);rim.addColorStop(0,"rgba(255,230,180,.25)");rim.addColorStop(0.12f,"rgba(0,0,0,0)");rim.addColorStop(0.88f,"rgba(0,0,0,0)");rim.addColorStop(1,"rgba(255,230,180,.25)");fc.fillCol=rim;fc.fillRect(0,0,w,h);fc.restore();}
float sx=1;
if((t > TURN && t < TURN + TT)){var f=((float)(t - TURN)) / TT;sx=Mathf.Abs(Mathf.Cos(f * PI));}
var z=(jt(turned) ? 1 + Mathf.Min(0.18f,(t - TURN - TT / 2f) * 0.5f) : 1 + t * 0.02f);
var breathe=(jt(turned) ? 0 : Mathf.Sin(t * 3) * h * 0.005f);
var shake=((jt(turned) && t < TURN + 0.45f) ? (random() - 0.5f) * h * 0.02f : 0);
c.save();
c.translate(w / 2f + shake,h / 2f + breathe);
c.scaleBy(sx * z,z);
c.translate(-w / 2f,-h / 2f);
c.drawImage(face,0,0,w,h);
c.restore();
if((jt(turned) && t < TURN + 0.4f)){c.fillCol="rgba(255,255,255," + 0.7f * (1 - ((float)(t - TURN - TT / 2f)) / 0.3f) + ")";c.fillRect(0,0,w,h);}
var v=c.createRadialGradient(w / 2f,h / 2f,h * 0.3f,w / 2f,h / 2f,w * 0.7f);
v.addColorStop(0,"rgba(0,0,0,0)");
v.addColorStop(1,"rgba(0,0,0,.75)");
c.fillCol=v;
c.fillRect(0,0,w,h);
if(jt(turned)){c.globalAlpha=Mathf.Min(1,(t - TURN - 0.2f) * 3);c.fillCol="rgba(0,0,0,.55)";c.fillRect(0,h * 0.8f,w,h * 0.2f);c.fillCol="#ff5a6a";c.font="bold " + jround(h * 0.075f) + "px serif";c.textAlign="center";c.fillText(kName(k).ToUpper(),w / 2f,h * 0.88f);c.fillCol="#e8d8c8";c.font="italic " + jround(h * 0.042f) + "px serif";c.fillText(cap,w / 2f,h * 0.945f);c.globalAlpha=1;}
if(t < 0.25f){c.fillCol="rgba(0,0,0," + (1 - (float)t / 0.25f) + ")";c.fillRect(0,0,w,h);}
if(t > D - 0.3f){c.fillCol="rgba(0,0,0," + ((float)(t - (D - 0.3f))) / 0.3f + ")";c.fillRect(0,0,w,h);}
        }
        // [z9_v37art.js] patch 1
        public static void beginGame__1()
        {
if(((((mode != "reveal" || !jt(G)) || jt(window.__noIntro)) || jt(G.introDone)) || jt(introOn))){{beginGame__0();return;}}
G.introDone=true;
var g=G;
var k=G.killer;
playIntro(k,()=>{if((G == g && mode == "reveal")){beginGame__0();}});
        }
        // [z9_v37art.js]
        public static El s2LiveCard()
        {
var si=seasonInfo();
var d=el("div","teaser");
var cvT=document.createElement("canvas");
cvT.width=440;
cvT.height=330;
d.appendChild(cvT);
regAnim(cvT,(t)=>drawTeaser(cvT.getContext("2d"),cvT.width,cvT.height,t));
d.appendChild(el("div","ttl","Сезон 2: Путь меча"));
d.appendChild(el("div","tsub","Идёт сейчас · до конца <b class=\"cddays\" data-end=\"" + si.end + "\">" + ruDays(Mathf.Max(1,Mathf.Ceil((float)si.ms / DAYMS))) + "</b><br><span class=\"cdlive\" data-end=\"" + si.end + "\">" + fmtLeft(si.ms) + "</span>"));
d.onclick=(_e)=>{AU.click();toast("Сезон 2 «Путь меча» уже идёт! Mikami Teru — бесплатная линия, ур. 48. Потом — Сезон 3 «Остатки прошлого»",2600);};
return d;
        }
        // [z9_v37art.js] patch 1
        public static void renderPass__1(float scroll)
        {
renderPass__0(scroll);
try{var si=seasonInfo();if(si.i == 1){var tr=S_("passTrack");var sl=tr.scrollLeft;tr.appendChild(s2LiveCard());tr.scrollLeft=sl;}}catch(System.Exception e){console.error(e);}
        }
        // [z9_v37art.js] patch 2
        public static void drawRewardIcon__2(Cv cv, O_lanMyChoice_r r, float t)
        {
if((jt(r) && jt(r.kc))){portrait(cv,"k",r.kc,new JO{{"noTag",1}});return;}
{drawRewardIcon__1(cv,r,t);return;}
        }
        public static void __init_z9_v37art_js()
        {
            try{SVG.phone="<svg viewBox=\"0 0 24 24\"><path d=\"M6 2l3 0 2 5-2 2c1 2.5 3 4.5 5.5 5.5l2-2 5 2v3c0 1-1 2-2 2C10 19.5 4.5 14 4 4c0-1 1-2 2-2z\" fill=\"#e8e8e8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.shade="<svg viewBox=\"0 0 24 24\"><path d=\"M12 2c-5 0-8 4-8 9v11l3-2 2 2 3-2 3 2 2-2 3 2V11c0-5-3-9-8-9z\" fill=\"#1a1a1e\" stroke=\"#e8e8e8\" stroke-width=\"1.2\"/><ellipse cx=\"9\" cy=\"10\" rx=\"1.6\" ry=\"2.4\" fill=\"#e8e8e8\"/><ellipse cx=\"15\" cy=\"10\" rx=\"1.6\" ry=\"2.4\" fill=\"#e8e8e8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.scream="<svg viewBox=\"0 0 24 24\"><path d=\"M12 2c4.5 0 7 3.5 7 8.5S16 22 12 22 5 15.5 5 10.5 7.5 2 12 2z\" fill=\"#ecebe6\"/><path d=\"M8 9l3 1.5-3 1.2zM16 9l-3 1.5 3 1.2z\" fill=\"#111\"/><path d=\"M10 14l1 -1 1 1 1-1 1 1-1 5h-2z\" fill=\"#111\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.dagger="<svg viewBox=\"0 0 24 24\"><path d=\"M4 20l2.5-2.5 1.5 1.5L5.5 21.5z\" fill=\"#3a1418\"/><path d=\"M7 16.5L19.5 4l.8 3.6L9.5 18z\" fill=\"#d8202a\"/><path d=\"M8 17L19.6 5.2\" stroke=\"#ff9aa0\" stroke-width=\".7\"/><rect x=\"5.6\" y=\"14.6\" width=\"4.6\" height=\"1.6\" transform=\"rotate(45 7.9 15.4)\" fill=\"#8a8a90\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.hop="<svg viewBox=\"0 0 24 24\"><path d=\"M3 18c3-8 5-8 6 0M10 18c3-10 6-10 7 0M17 18c1.5-5 3-5 4 0\" fill=\"none\" stroke=\"#e8e0e8\" stroke-width=\"2\" stroke-linecap=\"round\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.pot="<svg viewBox=\"0 0 24 24\"><path d=\"M3 9h18v3c0 5-4 8-9 8s-9-3-9-8z\" fill=\"#2a2420\" stroke=\"#c8b8a0\"/><path d=\"M1 9h22\" stroke=\"#c8b8a0\" stroke-width=\"2\"/><path d=\"M8 6c0-2 2-2 2-4M13 6c0-2 2-2 2-4\" stroke=\"#e8e8e8\" fill=\"none\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.beta="<svg viewBox=\"0 0 24 24\"><rect x=\"2\" y=\"7\" width=\"20\" height=\"10\" rx=\"2\" fill=\"#3a2a0a\" stroke=\"#f0c870\"/><text x=\"12\" y=\"15\" font-size=\"7\" text-anchor=\"middle\" fill=\"#f0c870\" font-family=\"sans-serif\" font-weight=\"bold\">BETA</text></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.sword2="<svg viewBox=\"0 0 24 24\"><path d=\"M3 21l2-2M5.5 18.5l1.5 1.5M4.5 17l3 3\" stroke=\"#c8c8d0\" stroke-width=\"1.6\"/><path d=\"M6.5 17.5L21 3l-1 4L8 18.8z\" fill=\"#f2f2f6\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.kk=new O_kk{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","phone","Звонок"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","shade","Из тени"},b6=new List<string>{"pow3","scream","Фильм?"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.kz=new O_kz{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок ×2"},b3=new List<string>{"pow","dagger","Кинжал"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","hop","Прыжки"},b6=new List<string>{"none","star",""}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.k1=new O_k1{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","beta","БЕТА"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"none","star",""},b6=new List<string>{"none","star",""}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.kst=new O_kst{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","eye","Вентиляция"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","knife","Нож"},b6=new List<string>{"none","star",""}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(M50_TITLES,new JO{{"krik","Режиссёр кошмара"},{"suzuya","Кровавая заколка"},{"e001","Прототип"},{"pierre","Три звезды Michelin"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var id in new string[]{"krik","suzuya","e001","pierre"}){TITLES[(int)("m50_" + id)]=M50_TITLES[id];if(jt(ANIME_CHARS[id])){ANIME_TITLES.Add("m50_" + id);}}}catch(Exception _ex){Debug.LogException(_ex);}
            try{SKIN_FX.arima=new O_arima{name="Арима",pal=(b,i)=>new JO{{"col","#cfcdc6"},{"col2","#3a3a40"},{"eye","#ff3a3a"}}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{addSkin("x_springtrap_arima","k","springtrap","arima","shop",new JO{{"price",1200},{"name","Арима Спрингтрап"},{"desc",ARIMA_CREDIT},{"anime",true}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(typeof_(PASS2_GOLD) != "undefined"){PASS2_GOLD[45]=new JO{{"sk","x_springtrap_arima"}};}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
