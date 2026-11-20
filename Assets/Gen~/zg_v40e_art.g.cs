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
        // [zg_v40e_art.js] (redefined)
        public static void drawEnnardBody(Cv c, Ent k, float t, float alpha)
        {
c.save();
c.globalAlpha*=alpha;
var mv=(jt(k.moving) ? 1 : 0);
var step=Mathf.Sin(t * 8) * 3 * mv;
var sh=(k.e36shake > 0 ? Mathf.Sin(t * 60) * 1.5f : 0);
c.translate(sh,0);
c.fillCol="#16181d";
c.beginPath();
c.ellipse(step - 2,-6.5f,5,3.2f,0,0,TAU);
c.ellipse(-step - 2,6.5f,5,3.2f,0,0,TAU);
c.fill();
c.fillCol="#22252c";
c.beginPath();
c.ellipse(-3,0,8.5f,13.5f,0,0,TAU);
c.fill();
for(int i=0;i < 5;i++){var y=-11 + i * 5.5f;drawWireTube(c,new float[]{-9,y,-3,y + Mathf.Sin(t * 2 + i) * 1.2f,3,y},2.4f,(jt(i % 2) ? "#3a3e48" : "#4a4e58"));}
c.fillCol="#585e6a";
c.beginPath();
c.arc(-3,-12,3,0,TAU);
c.arc(-3,12,3,0,TAU);
c.fill();
var sw=Mathf.Sin(t * 8) * 0.25f * mv;
var atk=(k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0);
foreach(var s in new float[]{-1,1}){float ax=-3;var ay=s * 12;var hx=6 + atk * 7 + ((s < 0 ? sw : -sw)) * 5;var hy=s * 12.5f - atk * s * 5;drawWireTube(c,new float[]{ax,ay,ax + 5,ay + s * 3,hx,hy},3.4f,"#3a3e48");drawWireTube(c,new float[]{ax,ay,ax + 4,ay + s * 1,hx,hy},1.4f,"#6a707c");c.strokeCol="#8a909c";c.lineWidth=1.2f;c.fillCol="#6a707c";c.beginPath();c.arc(hx,hy,2.4f,0,TAU);c.fill();foreach(var f in new float[]{-1,1}){c.beginPath();c.moveTo(hx,hy);c.lineTo(hx + 3,hy + f * 1.6f);c.stroke();}}
for(int i=0;i < 2;i++){var a=PI + (i - 0.5f) * 0.5f;var r=10 + Mathf.Sin(t * 3 + i) * 1.5f;drawWireTube(c,new float[]{-6,0,-6 + Mathf.Cos(a) * r,Mathf.Sin(a) * r * 0.9f},1.6f,"#2e3038");}
c.fillCol="#2a2d34";
c.fillRect(1,-2.5f,4,5);
c.fillCol="#e8e4e0";
c.beginPath();
c.ellipse(7,0,7,8,0,0,TAU);
c.fill();
c.fillCol="rgba(0,0,0,.18)";
c.beginPath();
c.ellipse(5,0,4,7,0,PI * 0.5f,PI * 1.5f);
c.fill();
c.fillCol="#c03040";
c.beginPath();
c.arc(10,-5,1.5f,0,TAU);
c.arc(10,5,1.5f,0,TAU);
c.fill();
c.fillCol="#0a0c10";
c.beginPath();
c.ellipse(11,-3,1.6f,2,0,0,TAU);
c.ellipse(11,3,1.6f,2,0,0,TAU);
c.fill();
var eA=(k.stun > 0 ? 0.3f : 1);
glowDot(c,11.2f,-3,0.9f,k.ch.eye,eA);
glowDot(c,11.2f,3,0.9f,k.ch.eye,eA);
c.globalAlpha=alpha;
c.restore();
        }
        // [zg_v40e_art.js]
        public static void drawEnnardBust(Cv c, float t)
        {
c.fillCol="#1c1e24";
c.beginPath();
c.moveTo(-104,124);
c.quadraticCurveTo(-98,62,-40,54);
c.lineTo(40,54);
c.quadraticCurveTo(98,62,104,124);
c.closePath();
c.fill();
for(int i=0;i < 9;i++){var y=60 + i * 7;drawWireTube(c,new float[]{-96 + i * 2,y + Mathf.Sin(t + i) * 2,-30,y - 4,30,y + 3,96 - i * 2,y + Mathf.Cos(t * 0.9f + i) * 2},6,(jt(i % 2) ? "#3a3e48" : "#4c515c"));}
for(int i=0;i < 5;i++){drawWireTube(c,new float[]{-14 + i * 7,54,-12 + i * 6 + Mathf.Sin(t * 1.4f + i) * 2,30},6,(jt(i % 2) ? "#2c2f37" : "#3e434d"));}
c.fillCol="#626874";
foreach(var x in new float[]{-70,70}){c.beginPath();c.arc(x,66,9,0,TAU);c.fill();c.fillCol="#2a2d34";c.beginPath();c.arc(x,66,4,0,TAU);c.fill();c.fillCol="#626874";}
var r=Mathf.Sin(t * 1.1f) * 4;
drawWireTube(c,new float[]{78,70,104,30 + r,96,-6 + r},12,"#353942");
drawWireTube(c,new float[]{78,70,104,30 + r,96,-6 + r},4,"#5c626e");
c.strokeCol="#9aa0ac";
c.lineWidth=4;
c.lineCap="round";
for(int f=-1;f <= 1;f++){c.beginPath();c.moveTo(96,-6 + r);c.quadraticCurveTo(96 + f * 10,-22 + r,92 + f * 14,-30 + r);c.stroke();}
for(int i=0;i < 4;i++){var a=-2.2f + i * 0.35f;drawWireTube(c,new float[]{-60,54,-60 + Mathf.Cos(a) * 40 + Mathf.Sin(t + i) * 4,54 + Mathf.Sin(a) * 40},3.5f,"#2e3038");}
        }
        // [zg_v40e_art.js]
        public static void drawDrownedTop(Cv c, Ent k, float t)
        {
var ch=k.ch;
var mv=(jt(k.moving) ? 1 : 0);
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,17,12,0,0,TAU);
c.fill();
if(jt(k.v40dive)){var p=1 - (float)k.v40dive.t / DZ.DIVE_T;c.save();c.globalAlpha=Mathf.Max(0,1 - p * 1.6f);}
c.rotate(k.face + ((jt(mv) ? Mathf.Sin(t * 7) * 0.05f : 0)));
var step=(jt(mv) ? Mathf.Sin(t * 7) * 3.5f : 0);
c.fillCol="#1a2a28";
c.beginPath();
c.ellipse(step - 1,-7,5.5f,3.6f,0,0,TAU);
c.ellipse(-step - 1,7,5.5f,3.6f,0,0,TAU);
c.fill();
c.strokeCol="#2a3a36";
c.lineWidth=3;
c.beginPath();
c.moveTo(-6,0);
c.quadraticCurveTo(-16,Mathf.Sin(t * 2) * 6,-24,Mathf.Sin(t * 2 + 1) * 3);
c.stroke();
c.fillCol=ch.col;
c.beginPath();
c.ellipse(-2,0,9.5f,14.5f,0,0,TAU);
c.fill();
c.fillCol=shadeS(ch.col,-0.25f);
c.fillRect(-7,-6,4,4);
c.fillRect(-4,5,3,3);
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0);
c.fillCol=shadeS(ch.col,-0.35f);
c.beginPath();
c.arc(5 + sw * 6,-12,3.6f,0,TAU);
c.arc(5,12,3.6f,0,TAU);
c.fill();
c.strokeCol="#2f6a3a";
c.lineWidth=1.4f;
foreach(var s in new float[]{-1,1}){c.beginPath();c.moveTo(-3,s * 10);c.quadraticCurveTo(-9,s * (13 + Mathf.Sin(t * 3) * 2),-13,s * 11);c.stroke();}
var hg=c.createRadialGradient(2,-2,1,4,0,10);
hg.addColorStop(0,shadeS(ch.col2,0.35f));
hg.addColorStop(1,shadeS(ch.col2,-0.25f));
c.fillCol=hg;
c.beginPath();
c.arc(4,0,9,0,TAU);
c.fill();
c.strokeCol=shadeS(ch.col2,-0.4f);
c.lineWidth=1.2f;
c.beginPath();
c.arc(4,0,9,0,TAU);
c.stroke();
c.fillCol="#0a1a1c";
c.beginPath();
c.arc(9,0,4.4f,0,TAU);
c.fill();
c.strokeCol=shadeS(ch.col2,0.2f);
c.lineWidth=1.5f;
c.beginPath();
c.arc(9,0,4.4f,0,TAU);
c.stroke();
var eA=(k.stun > 0 ? 0.3f : 1);
glowDot(c,9.6f,-1.4f,0.9f,ch.eye,eA);
glowDot(c,9.6f,1.4f,0.9f,ch.eye,eA);
c.globalAlpha=1;
if(jt(k.v40dive)){c.restore();}
if((jt(mv) || jt(k.v40dive))){var ph=t * 2 % 1;c.fillCol="rgba(160,230,255," + 0.6f * (1 - ph) + ")";c.beginPath();c.arc(-10 - ph * 6,Mathf.Sin(t * 5) * 6,1.3f,0,TAU);c.fill();}
        }
        // [zg_v40e_art.js]
        public static void drawDrownedFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var ga=(float.IsNaN(GA) ? 1 : GA);
ch=jor(ch,KMAP.drowned);
c.fillCol=ch.col;
c.beginPath();
c.moveTo(-108,124);
c.quadraticCurveTo(-100,58,-46,52);
c.lineTo(46,52);
c.quadraticCurveTo(100,58,108,124);
c.closePath();
c.fill();
c.fillCol=shadeS(ch.col2,-0.15f);
c.beginPath();
c.moveTo(-60,56);
c.lineTo(60,56);
c.lineTo(52,96);
c.lineTo(-52,96);
c.closePath();
c.fill();
c.fillCol=shadeS(ch.col2,0.3f);
for(int i=-2;i <= 2;i++){c.beginPath();c.arc(i * 24,62,3.4f,0,TAU);c.arc(i * 22,90,3,0,TAU);c.fill();}
c.fillCol=shadeS(ch.col,-0.3f);
c.fillRect(-92,92,22,18);
c.fillRect(70,84,18,16);
c.strokeCol="#2f6a3a";
c.lineWidth=5;
c.lineCap="round";
for(int i=0;i < 5;i++){var x=-80 + i * 40;c.beginPath();c.moveTo(x,56);c.bezierCurveTo(x + Mathf.Sin(t * 1.6f + i) * 10,78,x - 8,94,x + Mathf.Sin(t * 1.3f + i * 2) * 6,118);c.stroke();}
var hg=c.createRadialGradient(-22,-34,8,0,-6,74);
hg.addColorStop(0,shadeS(ch.col2,0.45f));
hg.addColorStop(0.6f,ch.col2);
hg.addColorStop(1,shadeS(ch.col2,-0.45f));
c.fillCol=hg;
c.beginPath();
c.arc(0,-6,64,0,TAU);
c.fill();
c.strokeCol=shadeS(ch.col2,-0.5f);
c.lineWidth=3;
c.stroke();
c.fillCol=shadeS(ch.col2,-0.2f);
c.fillRect(-46,46,92,12);
for(int i=-3;i <= 3;i++){c.fillCol=shadeS(ch.col2,0.35f);c.beginPath();c.arc(i * 13,52,2.6f,0,TAU);c.fill();}
c.fillCol="rgba(80,170,140,.35)";
foreach(var (x,y,r) in new[]{new float[]{-40,-30,10},new float[]{34,20,8},new float[]{-30,30,7},new float[]{44,-24,6}}){c.beginPath();c.arc(x,y,r,0,TAU);c.fill();}
c.fillCol="#061416";
c.beginPath();
c.arc(0,-4,36,0,TAU);
c.fill();
c.save();
c.beginPath();
c.arc(0,-4,34,0,TAU);
c.clip();
var fg=c.createRadialGradient(0,-8,4,0,-4,40);
fg.addColorStop(0,shadeS(jor(ch.skin,"#6a8a7a"),0.1f));
fg.addColorStop(1,"#0a1c1c");
c.fillCol=fg;
c.beginPath();
c.ellipse(0,0,26,32,0,0,TAU);
c.fill();
c.fillCol="#071010";
c.beginPath();
c.ellipse(-11,-6,8,7,0,0,TAU);
c.ellipse(11,-6,8,7,0,0,TAU);
c.fill();
c.globalAlpha=ga;
glowDot(c,-11,-6,3,ch.eye,0.95f);
glowDot(c,11,-6,3,ch.eye,0.95f);
c.globalAlpha=1;
c.strokeCol="#061010";
c.lineWidth=2.5f;
c.beginPath();
c.moveTo(-12,14 + jaw * 4);
c.quadraticCurveTo(0,20 + jaw * 10,12,14 + jaw * 4);
c.stroke();
c.fillCol="rgba(60,160,190,.28)";
c.beginPath();
c.moveTo(-40,8 + Mathf.Sin(t * 2) * 3);
for(int x=-40;x <= 40;x+=8){c.lineTo(x,8 + Mathf.Sin(t * 2 + x * 0.08f) * 3);}
c.lineTo(40,40);
c.lineTo(-40,40);
c.closePath();
c.fill();
for(int i=0;i < 4;i++){var ph=(t * 0.6f + i * 0.25f) % 1;c.strokeCol="rgba(200,250,255," + 0.6f * (1 - ph) + ")";c.lineWidth=1.2f;c.beginPath();c.arc(-14 + i * 9,24 - ph * 50,2 + i % 2,0,TAU);c.stroke();}
c.restore();
c.strokeCol=shadeS(ch.col2,0.25f);
c.lineWidth=7;
c.beginPath();
c.arc(0,-4,37,0,TAU);
c.stroke();
c.fillCol=shadeS(ch.col2,-0.35f);
for(int i=0;i < 8;i++){var a=i / 8f * TAU;c.beginPath();c.arc(Mathf.Cos(a) * 37,-4 + Mathf.Sin(a) * 37,2.6f,0,TAU);c.fill();}
c.fillCol="rgba(255,255,255,.22)";
c.beginPath();
c.ellipse(-14,-24,9,5,-0.6f,0,TAU);
c.fill();
c.fillCol="#0a1a1c";
foreach(var s in new float[]{-1,1}){c.beginPath();c.arc(s * 52,-6,10,0,TAU);c.fill();c.strokeCol=shadeS(ch.col2,0.2f);c.lineWidth=3;c.stroke();}
var dp=t * 0.8f % 1;
c.fillCol="rgba(150,220,255," + 0.8f * (1 - dp) + ")";
c.beginPath();
c.ellipse(-4,60 + dp * 50,3,4.5f,0,0,TAU);
c.fill();
c.restore();
        }
        // [zg_v40e_art.js] patch 6
        public static void drawNewKillTop__6(Cv c, Jump k, float t)
        {
if(k.ch.id == "drowned"){drawDrownedTop(c,k,t);return;}
drawNewKillTop__5(c,k,t);
        }
        // [zg_v40e_art.js] patch 6
        public static void drawNewAnimFace__6(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "drowned"){drawDrownedFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.drowned));return;}
{drawNewAnimFace__5(c,id,cx,cy,S,t,jaw,GA,ch);return;}
        }
        // [zg_v40e_art.js]
        public static void drawArthurFace(Cv c, float cx, float cy, float S, string mood, O_HUNTERS_e h)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var t=now() / 1000f;
var sc=mood == "scared";
c.fillCol=h.col;
c.beginPath();
c.moveTo(-92,110);
c.quadraticCurveTo(-86,50,-40,40);
c.lineTo(40,40);
c.quadraticCurveTo(86,50,92,110);
c.closePath();
c.fill();
c.fillCol=h.col2;
c.beginPath();
c.moveTo(-26,42);
c.lineTo(0,96);
c.lineTo(26,42);
c.closePath();
c.fill();
c.fillCol="#e8e4dc";
c.beginPath();
c.moveTo(-14,42);
c.lineTo(0,66);
c.lineTo(14,42);
c.closePath();
c.fill();
c.fillCol="#5a2a24";
c.beginPath();
c.moveTo(-4,48);
c.lineTo(4,48);
c.lineTo(6,84);
c.lineTo(0,90);
c.lineTo(-6,84);
c.closePath();
c.fill();
var r=Mathf.Sin(t * 1.2f) * 3;
c.save();
c.translate(86,112);
c.rotate(-0.12f + r * 0.01f);
c.scaleBy(0.85f,0.85f);
var mg=c.createLinearGradient(-14,0,14,0);
mg.addColorStop(0,"#5a6474");
mg.addColorStop(0.5f,"#c8d2de");
mg.addColorStop(1,"#4a5464");
c.fillCol=mg;
c.beginPath();
if(jt(c.roundRect)){c.roundRect(-14,-70,28,74,8);}else{c.rect(-14,-70,28,74);}
c.fill();
c.strokeCol="#2a3240";
c.lineWidth=2;
c.beginPath();
c.moveTo(-14,-36);
c.lineTo(14,-36);
c.stroke();
c.fillCol="#2a3240";
foreach(var y in new float[]{-62,-44,-28,-6}){foreach(var x in new float[]{-8,8}){c.beginPath();c.arc(x,y,2,0,TAU);c.fill();}}
c.fillCol="#8a96a8";
c.fillRect(-4,-36,8,30);
c.fillCol=mg;
for(int i=0;i < 4;i++){c.beginPath();if(jt(c.roundRect)){c.roundRect(-14 + i * 7.5f,-92,6,24,3);}else{c.rect(-14 + i * 7.5f,-92,6,24);}c.fill();}
c.fillCol="rgba(255,255,255,.35)";
c.fillRect(-6,-66,3,56);
c.restore();
c.fillCol=h.skin;
c.fillRect(-15,22,30,22);
c.beginPath();
c.ellipse(0,-6,44,52,0,0,TAU);
c.fill();
c.fillCol=shadeS(h.skin,-0.12f);
c.beginPath();
c.ellipse(-44,-2,7,12,0,0,TAU);
c.ellipse(44,-2,7,12,0,0,TAU);
c.fill();
c.fillCol=h.hair;
c.beginPath();
c.moveTo(-46,-12);
c.quadraticCurveTo(-52,-62,-6,-64);
c.quadraticCurveTo(44,-66,48,-16);
c.quadraticCurveTo(36,-44,6,-44);
c.quadraticCurveTo(-28,-46,-46,-12);
c.fill();
c.fillCol=shadeS(h.hair,0.25f);
c.beginPath();
c.moveTo(-30,-50);
c.quadraticCurveTo(0,-62,30,-48);
c.quadraticCurveTo(0,-54,-30,-50);
c.fill();
var bl=t % 4.3f < 0.12f;
float ey=-8;
if(!jt(bl)){c.fillCol="#ece8e0";c.beginPath();c.ellipse(-17,ey,9,(jt(sc) ? 7 : 5),0,0,TAU);c.ellipse(17,ey,9,(jt(sc) ? 7 : 5),0,0,TAU);c.fill();c.fillCol="#3a5a7a";c.beginPath();c.arc(-16,ey + 0.5f,3.8f,0,TAU);c.arc(18,ey + 0.5f,3.8f,0,TAU);c.fill();c.fillCol="#0a0a0a";c.beginPath();c.arc(-16,ey + 0.5f,1.8f,0,TAU);c.arc(18,ey + 0.5f,1.8f,0,TAU);c.fill();}else {c.strokeCol=shadeS(h.skin,-0.45f);c.lineWidth=2;c.beginPath();c.moveTo(-26,ey);c.lineTo(-8,ey);c.moveTo(8,ey);c.lineTo(26,ey);c.stroke();}
c.strokeCol="#2a2a2e";
c.lineWidth=3;
c.strokeRect(-31,ey - 10,27,19);
c.strokeRect(4,ey - 10,27,19);
c.beginPath();
c.moveTo(-4,ey - 3);
c.lineTo(4,ey - 3);
c.moveTo(-31,ey - 4);
c.lineTo(-42,ey - 6);
c.moveTo(31,ey - 4);
c.lineTo(42,ey - 6);
c.stroke();
c.fillCol="rgba(220,235,255,.18)";
c.fillRect(-29,ey - 8,23,15);
c.fillRect(6,ey - 8,23,15);
c.fillCol="rgba(255,255,255,.45)";
c.beginPath();
c.moveTo(-27,ey - 8);
c.lineTo(-20,ey - 8);
c.lineTo(-27,ey + 2);
c.closePath();
c.fill();
c.strokeCol=shadeS(h.hair,-0.2f);
c.lineWidth=4;
c.beginPath();
c.moveTo(-28,-24);
c.lineTo(-8,-23);
c.moveTo(28,-24);
c.lineTo(8,-23);
c.stroke();
c.strokeCol=shadeS(h.skin,-0.35f);
c.lineWidth=2;
c.beginPath();
c.moveTo(-2,-2);
c.lineTo(-5,12);
c.lineTo(2,13);
c.stroke();
c.strokeCol="#5a2a24";
c.lineWidth=2.5f;
c.beginPath();
if(jt(sc)){c.ellipse(0,27,7,5,0,0,TAU);}else {c.moveTo(-12,26);c.quadraticCurveTo(0,30,12,26);}
c.stroke();
c.strokeCol=shadeS(h.skin,-0.2f);
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(-30,14);
c.quadraticCurveTo(-26,24,-20,28);
c.moveTo(30,14);
c.quadraticCurveTo(26,24,20,28);
c.stroke();
c.restore();
        }
        // [zg_v40e_art.js] patch 3
        public static void drawHunterFace__3(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
if(id == "arthur"){drawArthurFace(c,cx,cy,S,mood,jor(chx,HMAP.arthur));return;}
{drawHunterFace__2(c,id,cx,cy,S,mood,chx);return;}
        }
        // [zg_v40e_art.js] patch 4
        public static void drawSurvTop__4(Cv c, Ent s, float t)
        {
drawSurvTop__3(c,s,t);
if((((((!jt(s.ch) || s.ch.id != "arthur") || s.state == "dead") || s.state == "escaped") || jt(s.hidden)) || jt(s.v40lake))){return;}
c.save();
c.translate(s.x,s.y);
c.rotate(s.face);
c.fillCol="#a8b4c4";
c.beginPath();
c.arc(3,9.5f,3.2f,0,TAU);
c.fill();
c.strokeCol="#5a6474";
c.lineWidth=1;
c.stroke();
c.fillCol=jor(s.ch.hair,"#e8d088");
c.beginPath();
c.arc(-1,0,5.2f,PI * 0.55f,PI * 1.45f);
c.fill();
c.strokeCol="#1a1a1e";
c.lineWidth=1;
c.strokeRect(5.2f,-3.6f,2.4f,2.6f);
c.strokeRect(5.2f,1,2.4f,2.6f);
c.restore();
        }
        // [zg_v40e_art.js]
        public static float msTheme(string id)
        {
var m=MS_THEME[id];
return (jt(m) ? new JO{{"name",m[0]},{"motif",m[1]},{"a",m[2]},{"b",m[3]},{"c",m[4]}} : new JO{{"name","Мейнстоун"},{"motif","star"},{"a","#20242c"},{"b","#ffd24a"},{"c","#fff6c0"}});
        }
        // [zg_v40e_art.js]
        public static string mixHex(float a, float b, float f)
        {
float p(float x)=>parseInt(jslice(x,1));
var A=p(a);var B=p(b);
float ch(float s)=>jround((A >> s & 255) * (1 - f) + (B >> s & 255) * f);
return "#" + jslice(jstr(1 << 24 | ch(16) << 16 | ch(8) << 8 | ch(0)),1);
        }
        // [zg_v40e_art.js]
        public static Ent msPal(O_HUNTERS_e @base, string id, float st)
        {
var T=msTheme(id);
var f=0.25f + st * 0.1f;
var o=new O_o{col=mixHex(jor((@base).col,"#444444"),T.a,f),col2=mixHex(jor(jor((@base).col2,(@base).col),"#888888"),T.b,Mathf.Min(0.9f,f + 0.1f))};
if(st >= 3){o.eye=T.c;}
if((jt((@base).hair) && st >= 4)){o.hair=mixHex((@base).hair,T.b,0.35f);}
return o;
        }
        // [zg_v40e_art.js]
        public static void msMotif(Cv c, float motif, float x, float y, float s, float t, string col, float i)
        {
c.save();
c.translate(x,y);
if(motif == "shadow"){c.fillCol=hexA("#000000",0.35f);c.beginPath();c.ellipse(0,0,s * 1.4f,s * 0.8f,Mathf.Sin(t + i),0,TAU);c.fill();c.fillCol=hexA(col,0.25f);c.beginPath();c.arc(0,0,s * 0.4f,0,TAU);c.fill();}else {if(motif == "circuit"){c.strokeCol=hexA(col,0.7f);c.lineWidth=Mathf.Max(1,s * 0.18f);c.beginPath();c.moveTo(-s,0);c.lineTo(0,0);c.lineTo(0,-s);c.lineTo(s * 0.8f,-s);c.stroke();c.fillCol=col;c.beginPath();c.arc(s * 0.8f,-s,s * 0.25f,0,TAU);c.arc(-s,0,s * 0.25f,0,TAU);c.fill();}else {if(motif == "flame"){var g=c.createRadialGradient(0,0,0,0,0,s * 1.3f);g.addColorStop(0,hexA(col,0.9f));g.addColorStop(1,hexA(col,0));c.fillCol=g;c.beginPath();c.moveTo(-s * 0.6f,s * 0.5f);c.quadraticCurveTo(-s * 0.5f,-s * 0.6f,0,-s * 1.5f - Mathf.Sin(t * 8 + i) * s * 0.3f);c.quadraticCurveTo(s * 0.5f,-s * 0.6f,s * 0.6f,s * 0.5f);c.closePath();c.fill();}else {if(motif == "frost"){c.strokeCol=hexA(col,0.85f);c.lineWidth=Mathf.Max(1,s * 0.14f);c.rotate(t * 0.5f + i);for(int k=0;k < 3;k++){c.beginPath();c.moveTo(-s,0);c.lineTo(s,0);c.stroke();c.rotate(PI / 3f);}}else {if(motif == "bloom"){c.rotate(t * 0.4f + i);c.fillCol=hexA(col,0.75f);for(int k=0;k < 5;k++){c.beginPath();c.ellipse(0,-s * 0.55f,s * 0.32f,s * 0.6f,0,0,TAU);c.fill();c.rotate(TAU / 5f);}c.fillCol="#fff6c0";c.beginPath();c.arc(0,0,s * 0.25f,0,TAU);c.fill();}else {if(motif == "storm"){c.strokeCol=hexA(col,0.5f + 0.5f * Mathf.Abs(Mathf.Sin(t * 9 + i)));c.lineWidth=Mathf.Max(1,s * 0.2f);c.beginPath();c.moveTo(-s * 0.3f,-s);c.lineTo(s * 0.2f,-s * 0.1f);c.lineTo(-s * 0.2f,s * 0.1f);c.lineTo(s * 0.3f,s);c.stroke();}else {if(motif == "abyss"){c.strokeCol=hexA(col,0.7f);c.lineWidth=Mathf.Max(1,s * 0.14f);c.beginPath();c.arc(0,0,s * 0.6f,0,TAU);c.stroke();c.fillCol=hexA("#ffffff",0.4f);c.beginPath();c.arc(-s * 0.2f,-s * 0.2f,s * 0.15f,0,TAU);c.fill();}else {if(motif == "light"){c.strokeCol=hexA(col,0.6f);c.lineWidth=Mathf.Max(1,s * 0.16f);c.rotate(t * 0.6f + i);for(int k=0;k < 4;k++){c.beginPath();c.moveTo(0,s * 0.3f);c.lineTo(0,s * 1.2f);c.stroke();c.rotate(TAU / 4f);}}else {c.fillCol=hexA(col,0.6f + 0.4f * Mathf.Sin(t * 4 + i));star(c,0,0,s);}}}}}}}}
c.restore();
        }
        // [zg_v40e_art.js]
        public static void msPortraitFX(Cv c, float w, float h, float t, Ch ch)
        {
var id=(jt(ch.@base) ? (ch.@base).id : ch.id);
var T=msTheme(id);
var st=jor(ch.msStage,1);
var R=mulberry(91 + st);
c.save();
if(st >= 3){c.globalCompositeOperation="lighter";var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.28f,w / 2f,h / 2f,w * 0.66f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,hexA(T.b,0.12f + 0.05f * st + 0.05f * Mathf.Sin(t * 2)));c.fillCol=g;c.fillRect(0,0,w,h);c.globalCompositeOperation="source-over";}
c.strokeCol=hexA(T.b,0.55f + 0.1f * Mathf.Min(st,4));
c.lineWidth=w * (0.008f + 0.003f * st);
c.beginPath();
c.arc(w / 2f,h / 2f,w * 0.46f,0,TAU);
c.stroke();
if(st >= 2){var n=3 * st;for(int i=0;i < n;i++){var x=w * (0.08f + R() * 0.84f);var y0=h * (0.1f + R() * 0.85f);var y=((y0 - t * h * 0.04f * (0.5f + R())) % h + h) % h;msMotif(c,T.motif,x,y,w * (0.018f + R() * 0.016f),t,(jt(i % 3) ? T.b : T.c),i);}}
if(st >= 4){var n=(st - 3) * 2;for(int i=0;i < n;i++){var a=t * 0.7f + (float)(i * TAU) / n;msMotif(c,T.motif,w / 2f + Mathf.Cos(a) * w * 0.42f,h / 2f + Mathf.Sin(a) * h * 0.42f,w * 0.035f,t,T.c,i);}}
if(st >= 5){c.strokeCol=hexA(T.c,0.7f);c.lineWidth=w * 0.012f;c.beginPath();c.arc(w / 2f,h * 0.2f,w * 0.18f,PI * 1.1f,PI * 1.9f);c.stroke();c.fillCol=T.c;for(int i=0;i < 5;i++){var a=PI * (1.15f + i * 0.175f);star(c,w / 2f + Mathf.Cos(a) * w * 0.18f,h * 0.2f + Mathf.Sin(a) * w * 0.18f,w * 0.016f * (1 + 0.3f * Mathf.Sin(t * 4 + i)));}}
if(st >= 6){c.globalCompositeOperation="lighter";var p=t * 0.25f % 1;var g=c.createLinearGradient(0,0,w,h);g.addColorStop(Mathf.Max(0,p - 0.08f),"rgba(0,0,0,0)");g.addColorStop(p,hexA(T.c,0.28f));g.addColorStop(Mathf.Min(1,p + 0.08f),"rgba(0,0,0,0)");c.fillCol=g;c.fillRect(0,0,w,h);c.globalCompositeOperation="source-over";}
for(int i=0;i < 6;i++){c.fillCol=(i < st ? T.c : "rgba(255,255,255,.18)");c.beginPath();var x=w / 2f + (i - 2.5f) * w * 0.05f;var y=h * 0.93f;c.moveTo(x,y - w * 0.016f);c.lineTo(x + w * 0.012f,y);c.lineTo(x,y + w * 0.016f);c.lineTo(x - w * 0.012f,y);c.closePath();c.fill();}
c.restore();
        }
        // [zg_v40e_art.js]
        public static void msTopFX(Cv c, Killer e, float t)
        {
var ch=e.ch;
var id=(jt(ch.@base) ? (ch.@base).id : ch.id);
var T=msTheme(id);
var st=jor(ch.msStage,1);
var x=e.x;var y=e.y;var r=(jor(e.r,14)) + 5;
c.strokeCol=hexA(T.b,0.3f + 0.06f * st + 0.15f * Mathf.Sin(t * 3));
c.lineWidth=1.5f + st * 0.3f;
c.beginPath();
c.arc(x,y,r,0,TAU);
c.stroke();
var n=Mathf.Min(st,5);
for(int i=0;i < n;i++){var a=t * (1 + st * 0.15f) + (float)(i * TAU) / n;msMotif(c,T.motif,x + Mathf.Cos(a) * (r + 3),y + Mathf.Sin(a) * (r + 3),2 + st * 0.35f,t,(jt(i % 2) ? T.b : T.c),i);}
if(st >= 6){c.fillCol=hexA(T.c,0.25f + 0.2f * Mathf.Sin(t * 5));c.beginPath();c.arc(x,y,r + 8,0,TAU);c.arc(x,y,r + 5,0,TAU,true);c.fill();}
        }
        // [zg_v40e_art.js]
        public static void puppetMarks(Cv c, float t)
        {
c.fillCol="rgba(230,60,90,.85)";
c.beginPath();
c.arc(-24,-4,7,0,TAU);
c.arc(24,-4,7,0,TAU);
c.fill();
c.strokeCol="#7a2a9a";
c.lineWidth=3.2f;
foreach(var s in new float[]{-1,1}){c.beginPath();c.moveTo(s * 14,-14);c.quadraticCurveTo(s * 16,-2,s * 14,8);c.stroke();}
c.strokeCol="#c02040";
c.lineWidth=3;
c.beginPath();
c.moveTo(-16,14);
c.quadraticCurveTo(0,24,16,14);
c.stroke();
c.fillCol="#ffffff";
c.beginPath();
c.arc(-14,-25,1.6f + 0.6f * Mathf.Sin(t * 3),0,TAU);
c.arc(14,-25,1.6f + 0.6f * Mathf.Sin(t * 3),0,TAU);
c.fill();
        }
        // [zg_v40e_art.js] patch 7
        public static float drawNewAnimFace__7(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
var r=drawNewAnimFace__6(c,id,cx,cy,S,t,jaw,GA,ch);
if(((id == "echo" && jt(ch)) && ch.fx == "puppet")){c.save();c.translate(cx,cy);c.scaleBy(S / 100f,S / 100f);puppetMarks(c,t);c.restore();}
return r;
        }
        // [zg_v40e_art.js]
        public static void wjasonPortrait(Cv c, float w, float h, float t)
        {
c.save();
var g=c.createLinearGradient(0,h * 0.55f,0,h);
g.addColorStop(0,"rgba(20,90,110,0)");
g.addColorStop(1,"rgba(20,90,110,.45)");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.lineCap="round";
for(int i=0;i < 6;i++){var x0=(i < 3 ? w * (0.04f + i * 0.06f) : w * (0.96f - (i - 3) * 0.06f));c.strokeCol=(jt(i % 2) ? "#2f7a3a" : "#3a9a4a");c.lineWidth=w * 0.018f;c.beginPath();c.moveTo(x0,h);for(int k=1;k <= 5;k++){c.lineTo(x0 + Mathf.Sin(t * 1.5f + k * 0.9f + i) * w * 0.03f,h - k * h * 0.09f);}c.stroke();}
for(int i=0;i < 3;i++){var p=(t * 0.08f + i * 0.37f) % 1;var x=(jt(i % 2) ? w * (1.1f - p * 1.2f) : w * (-0.1f + p * 1.2f));var y=h * (0.25f + i * 0.22f) + Mathf.Sin(t * 2 + i) * h * 0.02f;var d=(jt(i % 2) ? -1 : 1);c.save();c.translate(x,y);c.scaleBy(d,1);c.fillCol=(new string[]{"#e8a040","#7fd8ff","#c8e0e8"})[i];c.beginPath();c.ellipse(0,0,w * 0.035f,h * 0.016f,0,0,TAU);c.fill();c.beginPath();c.moveTo(-w * 0.03f,0);c.lineTo(-w * 0.055f,-h * 0.014f);c.lineTo(-w * 0.055f,h * 0.014f);c.closePath();c.fill();c.fillCol="#000";c.beginPath();c.arc(w * 0.02f,-h * 0.004f,w * 0.004f,0,TAU);c.fill();c.restore();}
for(int i=0;i < 5;i++){var p=(t * 0.7f + i * 0.2f) % 1;c.fillCol="rgba(160,230,255," + 0.8f * (1 - p) + ")";c.beginPath();c.ellipse(w * (0.3f + i * 0.1f),h * (0.45f + p * 0.5f),w * 0.007f,h * 0.012f,0,0,TAU);c.fill();}
for(int i=0;i < 6;i++){var p=(t * 0.35f + i * 0.17f) % 1;c.strokeCol="rgba(220,250,255," + 0.7f * (1 - p) + ")";c.lineWidth=w * 0.005f;c.beginPath();c.arc(w * (0.15f + i * 0.14f) + Mathf.Sin(t * 3 + i) * w * 0.01f,h * (1 - p),w * (0.008f + i % 3 * 0.004f),0,TAU);c.stroke();}
c.restore();
        }
        // [zg_v40e_art.js]
        public static void felPortrait(Cv c, float w, float h, float t)
        {
c.save();
c.globalCompositeOperation="lighter";
for(int i=0;i < 10;i++){var p=(t * 0.5f + i * 0.1f) % 1;c.fillCol="rgba(90,255,100," + 0.5f * (1 - p) + ")";c.beginPath();c.arc(w * (0.1f + i * 0.09f) + Mathf.Sin(t * 2 + i) * w * 0.02f,h * (1 - p * 0.8f),w * (0.01f + (1 - p) * 0.012f),0,TAU);c.fill();}
var g=c.createLinearGradient(0,h,0,h * 0.6f);
g.addColorStop(0,"rgba(60,255,90,.35)");
g.addColorStop(1,"rgba(60,255,90,0)");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.strokeCol="rgba(120,255,120,.55)";
c.lineWidth=w * 0.012f;
c.beginPath();
c.moveTo(w * 0.3f,h * 0.28f);
c.lineTo(w * 0.7f,h * 0.28f);
c.stroke();
c.restore();
        }
        // [zg_v40e_art.js]
        public static void ultronPortrait(Cv c, float w, float h, float t)
        {
c.save();
c.globalCompositeOperation="lighter";
var g=c.createRadialGradient(w / 2f,h * 0.42f,w * 0.05f,w / 2f,h * 0.42f,w * 0.5f);
g.addColorStop(0,"rgba(255,40,40," + (0.18f + 0.08f * Mathf.Sin(t * 3)) + ")");
g.addColorStop(1,"rgba(255,40,40,0)");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.strokeCol="rgba(255,80,80,.45)";
c.lineWidth=w * 0.006f;
for(int i=0;i < 4;i++){var y=(t * 0.2f + i * 0.25f) % 1 * h;c.beginPath();c.moveTo(0,y);c.lineTo(w,y);c.stroke();}
c.restore();
        }
        // [zg_v40e_art.js] patch 3
        public static float skinPortraitFX__3(Cv c, string fx, float w, float h, float t, Ch ch)
        {
if(fx == "ms"){return msPortraitFX(c,w,h,t,ch);}
if(fx == "wjason"){return wjasonPortrait(c,w,h,t);}
if(fx == "illidan"){return felPortrait(c,w,h,t);}
if(fx == "ultron"){return ultronPortrait(c,w,h,t);}
if(fx == "puppet"){return;}
return skinPortraitFX__2(c,fx,w,h,t,ch);
        }
        // [zg_v40e_art.js] patch 3
        public static void skinTopFX__3(Cv c, Killer e, float t)
        {
var fx=jand(e.ch,e.ch.fx);
if(fx == "ms"){msTopFX(c,e,t);return;}
var x=e.x;var y=e.y;
if(fx == "wjason"){var p=t * 1.5f % 1;c.fillCol="rgba(160,230,255," + 0.7f * (1 - p) + ")";c.beginPath();c.arc(x - 4 + Mathf.Sin(t * 3) * 3,y + 6 + p * 6,1.5f,0,TAU);c.fill();for(int i=0;i < 2;i++){var q=(t * 0.8f + i * 0.5f) % 1;c.strokeCol="rgba(220,250,255," + 0.7f * (1 - q) + ")";c.lineWidth=1;c.beginPath();c.arc(x + 6 - i * 10,y - 8 - q * 14,1.6f + i,0,TAU);c.stroke();}c.strokeCol="#3a9a4a";c.lineWidth=1.4f;c.beginPath();c.moveTo(x - 8,y - 2);c.quadraticCurveTo(x - 13,y + 2 + Mathf.Sin(t * 3) * 2,x - 11,y + 8);c.stroke();return;}
if(fx == "puppet"){c.strokeCol="rgba(230,230,240,.25)";c.lineWidth=0.8f;foreach(var s in new float[]{-1,1}){c.beginPath();c.moveTo(x + s * 6,y);c.lineTo(x + s * 10,y - 40);c.stroke();}return;}
if(fx == "illidan"){c.fillCol="rgba(90,255,100," + (0.35f + 0.2f * Mathf.Sin(t * 6)) + ")";for(int i=0;i < 3;i++){var a=t * 3 + i * 2.1f;c.beginPath();c.arc(x + Mathf.Cos(a) * (e.r + 5),y + Mathf.Sin(a) * (e.r + 5),2.4f,0,TAU);c.fill();}return;}
if(fx == "ultron"){c.strokeCol="rgba(255,50,50," + (0.3f + 0.2f * Mathf.Sin(t * 5)) + ")";c.lineWidth=2;c.beginPath();c.arc(x,y,e.r + 5,0,TAU);c.stroke();return;}
{skinTopFX__2(c,e,t);return;}
        }
        // [zg_v40e_art.js] patch 8
        public static void v33Update__8(float dt)
        {
v33Update__7(dt);
try{foreach(var s in G.surv){if(((s.ch.fx != "wjason" || s.state != "normal") || !jt(s.moving))){continue;}s.v40wjT=(jor(s.v40wjT,0)) - dt;if(s.v40wjT <= 0){s.v40wjT=2.5f + random() * 2;if((s == G.you || dist(s,jor(viewEnt(),s)) < 260)){try{AU.noise(0.25f,0.05f,new JO{{"f",700},{"slide",1400},{"q",2}});}catch(System.Exception e){}}}}}catch(System.Exception e){}
        }
        // [zg_v40e_art.js]
        public static Dictionary<string,float> BLINK_IDS=new Dictionary<string,float>{{"marina",1},{"artem",1},{"rosa",1},{"cassidy",1},{"priest",1},{"lida",1},{"ksenia",1},{"pavel",1}};
        // [zg_v40e_art.js] patch 4
        public static float drawHunterFace__4(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
var t=now() / 1000f;
var ph=jlen(id) * 0.37f % 1;
var by=Mathf.Sin(t * 1.6f + ph * 6) * S * 0.012f;var sc=1 + Mathf.Sin(t * 1.6f + ph * 6) * 0.008f;
c.save();
c.translate(cx,cy + by);
c.scaleBy(1,sc);
c.translate(-cx,-cy);
var r=/*call*/drawHunterFace__3(c,id,cx,cy,S,mood,chx);
c.restore();
if((jt(BLINK_IDS[id]) && mood != "scared")){var bt=(t + ph * 3.1f) % 3.7f;if(bt < 0.13f){var h=jor(chx,HMAP[id]);c.save();c.translate(cx,cy + by);c.scaleBy(S / 100f,S / 100f);c.fillCol=jor(h.skin,"#e0b89a");c.beginPath();c.ellipse(-17,-8,11.5f,7.5f,0,0,TAU);c.ellipse(17,-8,11.5f,7.5f,0,0,TAU);c.fill();c.strokeCol=shadeS(jor(h.skin,"#e0b89a"),-0.45f);c.lineWidth=1.8f;c.beginPath();c.moveTo(-27,-8);c.quadraticCurveTo(-17,-4,-7,-8);c.moveTo(7,-8);c.quadraticCurveTo(17,-4,27,-8);c.stroke();c.restore();}}
return r;
        }
        // [zg_v40e_art.js]
        public static void v40AnimPortrait(Cv cv, string side, string id, float opt)
        {
if(!jt(cv)){return;}
ANIMS=ANIMS.WhereL((a)=>a.cv != cv);
ANIMS.Add(new JO{{"cv",cv},{"lazy",1},{"fn",()=>{try{portrait(cv,side,id,opt);}catch(System.Exception e){}}}});
        }
        // [zg_v40e_art.js] patch 9
        public static void renderColl__9()
        {
renderColl__8();
try{var side=(collSide == "h" ? "s" : "k");var list=((collSide == "h" ? HUNTERS : KILLERS)).WhereL((c)=>chVisible(c.id));var cards=(S_("collGrid")).querySelectorAll(".card");jeach(list,(ch,i)=>{var d=cards[i];if(!jt(d)){return;}var cv=d.querySelector("canvas");if(jt(cv)){v40AnimPortrait(cv,side,ch.id,new JO{{"mine",1}});}if((jt(ch.terrUnlock) && !jt(S.unl.h.Contains(ch.id)))){var l=d.querySelector(".lock");if(jt(l)){l.textContent="🏞 Рейтинг парка 10";}}});var ch=list.Find1((x)=>x.id == collSel);var det=S_("collDet");if(((((jt(ch) && collSide == "h") && jt(ch.abilB)) && jt(det)) && !jt(det.querySelector(".v40ab")))){var ab=det.querySelectorAll(".abil")[0];var d=document.createElement("div");d.className="abil v40ab";d.innerHTML="<b>" + ch.abilB.name + "</b> (перезарядка " + ch.abilB.cd + " с): " + ch.abilB.desc;if(jt(ab)){ab.after(d);}else {det.appendChild(d);}}if((((jt(ch) && ch.id == "arthur") && jt(det)) && !jt(S.unl.h.Contains("arthur")))){var b=det.querySelector(".btn.gold,.btn.dis");if(jt(b)){b.className="btn small dis";b.textContent="Открывается на «Территории»: рейтинг парка 10";b.onclick=null;}}}catch(System.Exception e){console.error(e);}
        }
        // [zg_v40e_art.js] patch 4
        public static void openLobby__4()
        {
openLobby__3();
try{v40AnimPortrait(S_("lobH"),"s",S.sel.h,new JO{{"mine",1}});v40AnimPortrait(S_("lobK"),"k",S.sel.k,new JO{{"jaw",0.15f},{"mine",1}});}catch(System.Exception e){}
        }
        public static void __init_zg_v40e_art_js()
        {
            try{NEWK.drowned=1;}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
