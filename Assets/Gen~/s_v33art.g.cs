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
        // [s_v33art.js]
        public static void drawMusashiFace(Cv c, O_HUNTERS_e h, float cx, float cy, float S, string mood)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var RR=mulberry(4242);
var scared=mood == "scared";
c.fillCol=shadeS(h.hair,-0.2f);
c.beginPath();
c.moveTo(-56,-30);
c.quadraticCurveTo(-78,30,-60,92);
c.lineTo(-30,60);
c.lineTo(30,60);
c.lineTo(60,92);
c.quadraticCurveTo(78,30,56,-30);
c.closePath();
c.fill();
c.fillCol=h.col;
c.beginPath();
c.moveTo(-96,112);
c.quadraticCurveTo(-90,48,-42,38);
c.lineTo(42,38);
c.quadraticCurveTo(90,48,96,112);
c.closePath();
c.fill();
c.fillCol=shadeS(h.col,-0.35f);
c.beginPath();
c.moveTo(-34,40);
c.lineTo(8,112);
c.lineTo(-6,112);
c.lineTo(-42,44);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(34,40);
c.lineTo(-4,96);
c.lineTo(8,98);
c.lineTo(42,44);
c.closePath();
c.fill();
c.fillCol=shadeS(h.col,0.12f);
c.fillRect(-96,100,192,12);
c.save();
c.rotate(-0.62f);
c.fillCol="#8a6a44";
rrect(c,-12,-120,13,210,5);
c.fill();
c.fillCol="#6a4e30";
c.fillRect(-12,-120,4,210);
c.fillCol="#3a2a1a";
c.fillRect(-15,50,19,6);
c.restore();
c.fillCol=h.skin;
c.fillRect(-14,22,28,22);
c.fillCol="rgba(0,0,0,.2)";
c.fillRect(-14,22,28,8);
var fg=c.createRadialGradient(-12,-22,6,0,-6,64);
fg.addColorStop(0,shadeS(h.skin,0.06f));
fg.addColorStop(1,shadeS(h.skin,-0.26f));
c.fillCol=fg;
c.beginPath();
c.moveTo(-42,-30);
c.quadraticCurveTo(-46,10,-30,30);
c.lineTo(-10,44);
c.lineTo(10,44);
c.lineTo(30,30);
c.quadraticCurveTo(46,10,42,-30);
c.quadraticCurveTo(0,-74,-42,-30);
c.closePath();
c.fill();
c.fillCol=shadeS(h.skin,-0.18f);
c.beginPath();
c.ellipse(-44,-2,7,11,0,0,TAU);
c.ellipse(44,-2,7,11,0,0,TAU);
c.fill();
c.fillCol="rgba(30,20,16,.28)";
for(int i=0;i < 160;i++){var a=RR() * PI;var r=RR();var x=Mathf.Cos(a) * 32 * r;var y=14 + Mathf.Sin(a) * 26 * r;if(y > 8){c.fillRect(x,y,1.4f,1.4f);}}
c.strokeCol=shadeS(h.skin,-0.42f);
c.lineWidth=1.8f;
c.beginPath();
c.moveTo(22,0);
c.lineTo(32,16);
c.stroke();
float ey=-10;
c.fillCol="#efe8dc";
c.beginPath();
c.moveTo(-28,ey);
c.quadraticCurveTo(-17,ey - ((jt(scared) ? 8 : 5)),-6,ey);
c.quadraticCurveTo(-17,ey + 4,-28,ey);
c.moveTo(28,ey);
c.quadraticCurveTo(17,ey - ((jt(scared) ? 8 : 5)),6,ey);
c.quadraticCurveTo(17,ey + 4,28,ey);
c.fill();
c.fillCol="#1a120c";
c.beginPath();
c.arc(-16,ey - 0.5f,3.4f,0,TAU);
c.arc(16,ey - 0.5f,3.4f,0,TAU);
c.fill();
c.fillCol="#fff";
c.fillRect(-15,ey - 3,1.4f,1.4f);
c.fillRect(17,ey - 3,1.4f,1.4f);
c.strokeCol="#120c0a";
c.lineWidth=2;
c.beginPath();
c.moveTo(-28,ey);
c.quadraticCurveTo(-17,ey - 6,-6,ey);
c.moveTo(28,ey);
c.quadraticCurveTo(17,ey - 6,6,ey);
c.stroke();
c.strokeCol=h.hair;
c.lineWidth=6;
c.lineCap="round";
c.beginPath();
if(jt(scared)){c.moveTo(-30,-24);c.lineTo(-8,-28);c.moveTo(30,-24);c.lineTo(8,-28);}else {c.moveTo(-31,-21);c.lineTo(-7,-17);c.moveTo(31,-21);c.lineTo(7,-17);}
c.stroke();
c.lineCap="butt";
c.strokeCol=shadeS(h.skin,-0.4f);
c.lineWidth=2.2f;
c.beginPath();
c.moveTo(-1,-8);
c.lineTo(-6,12);
c.lineTo(3,14);
c.stroke();
c.strokeCol="#4a2420";
c.lineWidth=2.6f;
c.beginPath();
if(jt(scared)){c.ellipse(0,28,7,4,0,0,TAU);}else {c.moveTo(-12,28);c.lineTo(12,27);}
c.stroke();
c.fillCol=h.hair;
c.beginPath();
c.moveTo(-50,-18);
c.quadraticCurveTo(-56,-62,-10,-70);
c.quadraticCurveTo(40,-76,52,-20);
c.lineTo(42,-34);
c.lineTo(36,-14);
c.lineTo(26,-40);
c.lineTo(16,-26);
c.lineTo(4,-46);
c.lineTo(-6,-24);
c.lineTo(-18,-44);
c.lineTo(-30,-22);
c.lineTo(-38,-38);
c.closePath();
c.fill();
c.beginPath();
c.ellipse(4,-78,16,11,0.3f,0,TAU);
c.fill();
c.strokeCol="#d8d0c0";
c.lineWidth=3;
c.beginPath();
c.moveTo(-6,-74);
c.lineTo(12,-70);
c.stroke();
c.strokeCol=h.hair;
c.lineWidth=3;
for(int i=0;i < 9;i++){var x=-46 + RR() * 92;c.beginPath();c.moveTo(x,-50);c.quadraticCurveTo(x + RR() * 16 - 8,-30,x + RR() * 10 - 5,-6 - RR() * 24);c.stroke();}
c.restore();
        }
        // [s_v33art.js]
        public static void drawMusashiTop(Cv c, Ent s, float t)
        {
var ch=s.ch;
c.save();
c.translate(s.x,s.y);
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(1,4,13,8,0,0,TAU);
c.fill();
c.rotate(s.face);
if((jt(s.chan) && s.chan.type == "mpray")){c.fillCol=shadeS(ch.col,-0.2f);c.beginPath();c.ellipse(2,0,9,11,0,0,TAU);c.fill();c.fillCol=ch.col;c.beginPath();c.ellipse(-2,0,7,9,0,0,TAU);c.fill();c.strokeCol=ch.col2;c.lineWidth=3;c.beginPath();c.moveTo(7,-12);c.lineTo(7,12);c.stroke();c.fillCol=ch.skin;c.beginPath();c.arc(-1,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(-2,0,6.2f,PI * 0.4f,PI * 1.6f);c.fill();c.beginPath();c.arc(-8,0,3,0,TAU);c.fill();c.restore();return;}
var step=(jt(s.moving) ? Mathf.Sin(t * ((jt(s.sprint) ? 18 : 12))) * 4 : 0);
c.fillCol="#1a1410";
c.beginPath();
c.ellipse(step,-5,4,3,0,0,TAU);
c.fill();
c.beginPath();
c.ellipse(-step,5,4,3,0,0,TAU);
c.fill();
c.fillCol=shadeS(ch.col,-0.3f);
c.beginPath();
c.ellipse(-2,0,9,12,0,0,TAU);
c.fill();
c.fillCol=ch.col;
c.beginPath();
c.ellipse(-1,0,8,11,0,0,TAU);
c.fill();
c.strokeCol=shadeS(ch.col,0.25f);
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(4,-6);
c.lineTo(-2,2);
c.moveTo(4,6);
c.lineTo(-2,-2);
c.stroke();
c.save();
float ba=0.55f;
if(s.cutT > 0){ba=-1.4f + (1 - (float)s.cutT / 0.3f) * 2.8f;}else {if(jt(s.dash)){ba=0;}}
c.translate(5,7);
c.rotate(ba);
c.fillCol=ch.col2;
rrect(c,0,-1.6f,24,3.4f,1.5f);
c.fill();
c.fillCol="#3a2a1a";
c.fillRect(0,-2.4f,3,4.8f);
c.restore();
c.fillCol=ch.skin;
c.beginPath();
c.arc(6,7,2.6f,0,TAU);
c.fill();
c.beginPath();
c.arc(5,-7,2.4f,0,TAU);
c.fill();
c.fillCol=ch.skin;
c.beginPath();
c.arc(1,0,6.4f,0,TAU);
c.fill();
c.fillCol=ch.hair;
c.beginPath();
c.arc(-1,0,6.8f,PI * 0.45f,PI * 1.55f);
c.fill();
for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(-1,i * 2.6f);c.lineTo(-11 - Mathf.Abs(i),i * 3.6f);c.lineTo(-3,i * 2.6f + 1.4f);c.fill();}
c.beginPath();
c.arc(-6,0,3,0,TAU);
c.fill();
c.restore();
if((s.hp < s.maxHp && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",s.x,s.y - 16);}
        }
        // [s_v33art.js] patch 1
        public static void drawSurvTop__1(Cv c, Surv s, float t)
        {
if(((jt(mangaOn()) && s.state != "downed") && s.state != "carried")){c.fillCol="#000";c.beginPath();c.arc(s.x,s.y,13.5f,0,TAU);c.fill();}
if(((s.ch.id == "musashi" && s.state != "downed") && s.state != "carried")){drawMusashiTop(c,s,t);skinTopFX(c,s,t);return;}
drawSurvTop__0(c,s,t);
        }
        // [s_v33art.js] patch 1
        public static void drawKillTop__1(Cv c, O_arDpad_r k, float t)
        {
if(jt(mangaOn())){c.fillCol="#000";c.beginPath();c.arc(k.x,k.y,(jor(k.r,14)) + 3.5f,0,TAU);c.fill();}
drawKillTop__0(c,k,t);
        }
        // [s_v33art.js] patch 1
        public static void drawHunterFace__1(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
if(id == "musashi"){drawMusashiFace(c,jor(chx,HMAP.musashi),cx,cy,S,mood);return;}
drawHunterFace__0(c,id,cx,cy,S,mood,chx);
        }
        // [s_v33art.js] patch 1
        public static void skinPortraitFX__1(Cv c, string fx, float w, float h, float t, Ch ch)
        {
if(fx == "ronin"){c.save();c.fillCol="rgba(180,30,30,.35)";c.beginPath();c.arc(w * 0.8f,h * 0.2f,w * 0.16f,0,TAU);c.fill();c.strokeCol="rgba(0,0,0,.35)";c.lineWidth=1;for(int i=0;i < 14;i++){var a=i / 14f * TAU;c.beginPath();c.moveTo(w / 2f + Mathf.Cos(a) * w * 0.42f,h / 2f + Mathf.Sin(a) * h * 0.42f);c.lineTo(w / 2f + Mathf.Cos(a) * w * 0.7f,h / 2f + Mathf.Sin(a) * h * 0.7f);c.stroke();}c.restore();return;}
if(fx == "sakura"){c.save();var R=mulberry(9);for(int i=0;i < 14;i++){var x=(R() * w + t * 8 * (0.5f + R())) % w;var y=(R() * h + t * 16 * (0.5f + R())) % h;c.fillCol=(R() < 0.5f ? "rgba(255,190,210,.85)" : "rgba(240,150,180,.8)");c.beginPath();c.ellipse(x,y,w * 0.025f,w * 0.014f,R() * 3 + t,0,TAU);c.fill();}c.restore();return;}
if(fx == "sumi"){c.save();c.globalCompositeOperation="saturation";c.fillCol="#000";c.fillRect(0,0,w,h);c.globalCompositeOperation="source-over";c.strokeCol="rgba(0,0,0,.5)";c.lineWidth=w * 0.012f;for(int i=0;i < 10;i++){c.beginPath();c.moveTo(0,h * 0.7f + i * w * 0.03f);c.lineTo(w * 0.3f - i * w * 0.02f,h);c.stroke();}c.restore();return;}
if(fx == "oni"){c.save();var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.25f,w / 2f,h / 2f,w * 0.7f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(160,20,10," + (0.4f + 0.12f * Mathf.Sin(t * 3)) + ")");c.fillCol=g;c.fillRect(0,0,w,h);c.restore();return;}
{skinPortraitFX__0(c,fx,w,h,t,ch);return;}
        }
        // [s_v33art.js] patch 1
        public static void skinTopFX__1(Cv c, Killer e, float t)
        {
var fx=e.ch.fx;
if(fx == "sakura"){for(int i=0;i < 2;i++){var a=t * 1.5f + i * 3.1f;c.fillCol="rgba(255,190,210,.8)";c.beginPath();c.ellipse(e.x + Mathf.Cos(a) * (e.r + 6),e.y + Mathf.Sin(a) * (e.r + 6),2.2f,1.3f,a,0,TAU);c.fill();}return;}
if(fx == "ronin"){c.strokeCol="rgba(200,30,30,.5)";c.lineWidth=1.5f;c.beginPath();c.arc(e.x,e.y,e.r + 5,t * 2,t * 2 + 2);c.stroke();return;}
if(fx == "sumi"){c.strokeCol="rgba(0,0,0,.8)";c.lineWidth=2.5f;c.beginPath();c.arc(e.x,e.y,e.r + 3,0,TAU);c.stroke();return;}
if(fx == "oni"){c.strokeCol="rgba(255,60,30," + (0.25f + 0.2f * Mathf.Sin(t * 4)) + ")";c.lineWidth=2;c.beginPath();c.arc(e.x,e.y,e.r + 6,0,TAU);c.stroke();return;}
{skinTopFX__0(c,e,t);return;}
        }
        // [s_v33art.js]
        public static void sakuraBranch(Cv c, float x, float y, float len, float a, float t, float R)
        {
c.save();
c.translate(x,y);
c.rotate(a);
c.strokeCol="#3a2018";
c.lineWidth=Mathf.Max(1.5f,len * 0.05f);
c.lineCap="round";
c.beginPath();
c.moveTo(0,0);
c.quadraticCurveTo(len * 0.4f,-len * 0.12f,len,0);
c.stroke();
for(int i=0;i < 7;i++){var px=len * (0.2f + i * 0.12f);var py=Mathf.Sin(i * 1.7f) * len * 0.08f;c.fillCol=(jt(i % 2) ? "#ffc8d8" : "#f49ab8");c.beginPath();c.arc(px,py,len * 0.07f,0,TAU);c.fill();c.fillCol="#fff0f4";c.beginPath();c.arc(px,py,len * 0.025f,0,TAU);c.fill();}
c.restore();
        }
        // [s_v33art.js] patch 1
        public static void drawFrame__1(Cv c, string id, float w, float h, float t)
        {
if((((id != "sakura" && id != "katana") && id != "manga") && id != "torii")){{drawFrame__0(c,id,w,h,t);return;}}
var b=jround(w * 0.12f);
c.save();
void band(string col){c.fillCol=col;c.fillRect(0,0,w,b);c.fillRect(0,h - b,w,b);c.fillRect(0,0,b,h);c.fillRect(w - b,0,b,h);}
if(id == "sakura"){band("rgba(30,14,22,.9)");c.strokeCol="#e89ab4";c.lineWidth=2;c.strokeRect(b - 1,b - 1,w - 2 * b + 2,h - 2 * b + 2);sakuraBranch(c,0,b * 0.5f,w * 0.55f,0.12f,t);sakuraBranch(c,w,h - b * 0.5f,w * 0.55f,PI + 0.12f,t);var R=mulberry(5);for(int i=0;i < 8;i++){var x=(R() * w + t * 10) % w;var y=(R() * h + t * 22 * (0.6f + R() * 0.6f)) % h;if((((x > b && x < w - b) && y > b) && y < h - b)){continue;}c.fillCol="rgba(255,200,220,.9)";c.beginPath();c.ellipse(x,y,b * 0.16f,b * 0.09f,t + i,0,TAU);c.fill();}}else {if(id == "katana"){band("rgba(12,10,14,.92)");c.strokeCol="#8a1a1a";c.lineWidth=b * 0.12f;c.strokeRect(b * 0.5f,b * 0.5f,w - b,h - b);void sword(float x0,float y0,float x1,float y1){c.strokeCol="#1a1a1a";c.lineWidth=b * 0.32f;c.lineCap="round";c.beginPath();c.moveTo(x0,y0);c.lineTo(x1,y1);c.stroke();c.strokeCol="#5a1a1a";c.lineWidth=b * 0.12f;c.beginPath();c.moveTo(x0,y0);c.lineTo(x0 + (x1 - x0) * 0.25f,y0 + (y1 - y0) * 0.25f);c.stroke();c.fillCol="#c8a040";c.beginPath();c.arc(x0 + (x1 - x0) * 0.27f,y0 + (y1 - y0) * 0.27f,b * 0.22f,0,TAU);c.fill();}sword(b * 0.3f,h - b * 0.3f,w - b * 0.3f,b * 0.3f);sword(w - b * 0.3f,h - b * 0.3f,b * 0.3f,b * 0.3f);c.strokeCol="#d82a22";c.lineWidth=1.5f;c.beginPath();c.moveTo(w / 2f,b * 0.2f);c.quadraticCurveTo(w / 2f + b * 0.4f * Mathf.Sin(t * 2),b * 0.7f,w / 2f,b);c.stroke();}else {if(id == "manga"){band("#f2efe6");c.strokeCol="#000";c.lineWidth=b * 0.16f;c.strokeRect(b * 0.92f,b * 0.92f,w - b * 1.84f,h - b * 1.84f);c.lineWidth=b * 0.08f;c.strokeRect(b * 0.15f,b * 0.15f,w - b * 0.3f,h - b * 0.3f);c.fillCol="#000";for(var y=b * 0.35f;y < h;y+=b * 0.3f){for(var x=b * 0.35f;x < w;x+=b * 0.3f){if((((x > b * 0.8f && x < w - b * 0.8f) && y > b * 0.8f) && y < h - b * 0.8f)){continue;}var r=b * 0.06f * (0.5f + 0.5f * Mathf.Sin(x * 0.08f + y * 0.08f + t * 2));c.beginPath();c.arc(x,y,Mathf.Max(0.3f,r),0,TAU);c.fill();}}c.font="bold " + jround(b * 0.55f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillCol="#000";c.fillText("ДОН!",w - b * 1.6f,b * 0.5f);}else {if(id == "torii"){var g=c.createLinearGradient(0,0,0,h);g.addColorStop(0,"#3a0c10");g.addColorStop(1,"#120408");band(g);c.fillCol="#d8341e";c.beginPath();c.arc(w / 2f,h - b * 0.2f,b * 0.9f + Mathf.Sin(t) * b * 0.05f,PI,TAU);c.fill();c.fillCol="#c8241c";c.fillRect(b * 0.2f,b * 0.25f,w - b * 0.4f,b * 0.3f);c.fillCol="#120408";c.fillRect(b * 0.05f,b * 0.05f,w - b * 0.1f,b * 0.22f);c.fillCol="#c8241c";c.fillRect(b * 0.3f,b * 0.4f,b * 0.45f,h - b * 0.4f);c.fillRect(w - b * 0.75f,b * 0.4f,b * 0.45f,h - b * 0.4f);}}}}
c.restore();
        }
        // [s_v33art.js] patch 1
        public static void badgeIcon__1(Cv c, string ic, float r, string col, float t)
        {
if(ic == "sword"){c.save();c.rotate(-0.7f);c.fillCol="#d8d8e8";c.fillRect(-r * 0.06f,-r * 0.62f,r * 0.12f,r * 0.8f);c.fillCol="#c8a040";c.fillRect(-r * 0.2f,r * 0.18f,r * 0.4f,r * 0.08f);c.fillCol="#3a2a2a";c.fillRect(-r * 0.06f,r * 0.26f,r * 0.12f,r * 0.3f);c.restore();return;}
if(ic == "sun"){c.fillCol="#d8341e";c.beginPath();c.arc(0,0,r * 0.36f,0,TAU);c.fill();c.strokeCol=col;c.lineWidth=r * 0.06f;for(int i=0;i < 12;i++){var a=i / 12f * TAU + t * 0.3f;c.beginPath();c.moveTo(Mathf.Cos(a) * r * 0.45f,Mathf.Sin(a) * r * 0.45f);c.lineTo(Mathf.Cos(a) * r * 0.62f,Mathf.Sin(a) * r * 0.62f);c.stroke();}return;}
if(ic == "sakura"){for(int i=0;i < 5;i++){var a=i / 5f * TAU - PI / 2f + t * 0.2f;c.fillCol=col;c.beginPath();c.ellipse(Mathf.Cos(a) * r * 0.26f,Mathf.Sin(a) * r * 0.26f,r * 0.24f,r * 0.16f,a,0,TAU);c.fill();}c.fillCol="#fff3a8";c.beginPath();c.arc(0,0,r * 0.1f,0,TAU);c.fill();return;}
{badgeIcon__0(c,ic,r,col,t);return;}
        }
        // [s_v33art.js]
        public static string ruDays(float n)
        {
var a=n % 10;var b=n % 100;
return n + " " + (((a == 1 && b != 11) ? "день" : (((a >= 2 && a <= 4) && (b < 12 || b > 14)) ? "дня" : "дней")));
        }
        // [s_v33art.js]
        public static void drawTeaser(Cv c, float w, float h, float t)
        {
var g=c.createLinearGradient(0,0,0,h);
g.addColorStop(0,"#1a0610");
g.addColorStop(0.45f,"#7a1a1a");
g.addColorStop(0.75f,"#e8763a");
g.addColorStop(1,"#f4d8a0");
c.fillCol=g;
c.fillRect(0,0,w,h);
var sx=w * 0.62f;var sy=h * 0.5f;var sr=h * 0.26f;
c.fillCol="#e8241a";
c.beginPath();
c.arc(sx,sy,sr,0,TAU);
c.fill();
c.fillCol="rgba(255,120,80,.35)";
c.beginPath();
c.arc(sx,sy,sr * 1.18f,0,TAU);
c.fill();
c.save();
c.strokeCol="rgba(20,0,0,.35)";
for(int i=0;i < 48;i++){var a=i / 48f * TAU + i % 3 * 0.03f;var r0=sr * (1.25f + i * 7 % 5 * 0.08f) + (t * 90 + i * 13) % 30;var r1=Mathf.Max(w,h);c.lineWidth=(jt(i % 4) ? 0.8f : 1.8f);c.beginPath();c.moveTo(sx + Mathf.Cos(a) * r0,sy + Mathf.Sin(a) * r0);c.lineTo(sx + Mathf.Cos(a) * r1,sy + Mathf.Sin(a) * r1);c.stroke();}
c.restore();
c.fillCol="rgba(30,0,0,.35)";
var st=h * 0.035f;
for(var y=h * 0.55f;y < h;y+=st){for(var x=(float)y / st % 2 * st / 2f;x < w;x+=st){var r=st * 0.42f * (((float)(y - h * 0.55f)) / (h * 0.45f));c.beginPath();c.arc(x,y,r,0,TAU);c.fill();}}
c.fillCol="#0a0406";
c.beginPath();
c.moveTo(0,h * 0.86f);
c.quadraticCurveTo(w * 0.5f,h * 0.8f,w,h * 0.88f);
c.lineTo(w,h);
c.lineTo(0,h);
c.closePath();
c.fill();
for(int i=0;i < 40;i++){var x=i / 40f * w;c.strokeCol="#0a0406";c.lineWidth=1.5f;c.beginPath();c.moveTo(x,h * 0.86f);c.lineTo(x + Mathf.Sin(t * 2 + i) * 3 + 4,h * 0.8f - i * 37 % 10);c.stroke();}
var bx=w * 0.34f;var by=h * 0.86f;var H=h * 0.62f;
c.save();
c.translate(bx,by);
c.fillCol="#050203";
var wind=Mathf.Sin(t * 1.6f) * H * 0.02f;
c.beginPath();
c.moveTo(-H * 0.2f,0);
c.lineTo(-H * 0.12f,-H * 0.42f);
c.lineTo(H * 0.12f,-H * 0.42f);
c.lineTo(H * 0.22f,0);
c.lineTo(H * 0.05f,0);
c.lineTo(0,-H * 0.2f);
c.lineTo(-H * 0.05f,0);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(-H * 0.13f,-H * 0.42f);
c.lineTo(-H * 0.16f,-H * 0.68f);
c.quadraticCurveTo(0,-H * 0.76f,H * 0.15f,-H * 0.68f);
c.lineTo(H * 0.12f,-H * 0.42f);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(-H * 0.15f,-H * 0.66f);
c.quadraticCurveTo(-H * 0.3f,-H * 0.55f,-H * 0.34f + wind,-H * 0.4f);
c.lineTo(-H * 0.3f + wind,-H * 0.38f);
c.quadraticCurveTo(-H * 0.24f,-H * 0.52f,-H * 0.12f,-H * 0.6f);
c.fill();
c.beginPath();
c.moveTo(H * 0.13f,-H * 0.66f);
c.lineTo(H * 0.26f,-H * 0.5f);
c.lineTo(H * 0.22f,-H * 0.46f);
c.lineTo(H * 0.1f,-H * 0.58f);
c.fill();
c.beginPath();
c.arc(0,-H * 0.8f,H * 0.075f,0,TAU);
c.fill();
c.beginPath();
c.moveTo(-H * 0.05f,-H * 0.86f);
c.quadraticCurveTo(-H * 0.2f + wind * 2,-H * 0.9f,-H * 0.26f + wind * 3,-H * 0.8f);
c.quadraticCurveTo(-H * 0.16f,-H * 0.84f,-H * 0.06f,-H * 0.8f);
c.fill();
for(int i=0;i < 6;i++){c.beginPath();c.moveTo(-H * 0.07f + i * H * 0.025f,-H * 0.86f);c.lineTo(-H * 0.09f + i * H * 0.03f + wind,-H * 0.72f);c.lineTo(-H * 0.05f + i * H * 0.025f,-H * 0.84f);c.fill();}
c.save();
c.translate(H * 0.24f,-H * 0.48f);
c.rotate(0.95f);
c.fillRect(-H * 0.015f,0,H * 0.03f,H * 0.12f);
c.fillCol="#fff6e8";
c.fillRect(-H * 0.009f,H * 0.12f,H * 0.018f,H * 0.42f);
c.restore();
c.fillCol="#050203";
c.save();
c.translate(-H * 0.08f,-H * 0.4f);
c.rotate(-1.2f);
c.fillRect(0,-H * 0.012f,H * 0.34f,H * 0.024f);
c.restore();
c.strokeCol="rgba(255,230,200,.6)";
c.lineWidth=1;
c.beginPath();
c.moveTo(H * 0.12f,-H * 0.68f);
c.quadraticCurveTo(H * 0.16f,-H * 0.56f,H * 0.12f,-H * 0.42f);
c.stroke();
c.restore();
var R=mulberry(31);
for(int i=0;i < 34;i++){var sp=0.5f + R();var x=(R() * w * 1.2f - w * 0.1f + t * 18 * sp + Mathf.Sin(t * 2 + i) * 8) % (w * 1.1f);var y=(R() * h + t * 30 * sp) % h;c.fillCol=(R() < 0.5f ? "rgba(255,190,210,.95)" : "rgba(255,150,185,.9)");c.beginPath();c.ellipse(x,y,w * 0.012f,w * 0.007f,t * 2 + i,0,TAU);c.fill();}
c.strokeCol="#000";
c.lineWidth=4;
c.strokeRect(2,2,w - 4,h - 4);
        }
        // [s_v33art.js]
        public static El teaserCard()
        {
var d=el("div","teaser");
var cvT=document.createElement("canvas");
cvT.width=440;
cvT.height=330;
d.appendChild(cvT);
regAnim(cvT,(t)=>drawTeaser(cvT.getContext("2d"),cvT.width,cvT.height,t));
var ms=Mathf.Max(0,ANIME_DATE - JDate.now());
d.appendChild(el("div","ttl","Сезон 2: Путь меча"));
d.appendChild(el("div","tsub","Новое обновление через <b class=\"cddays\" data-end=\"" + ANIME_DATE + "\">" + ruDays(Mathf.Max(1,Mathf.Ceil((float)ms / DAYMS))) + "</b><br><span class=\"cdlive\" data-end=\"" + ANIME_DATE + "\">" + fmtLeft(ms) + "</span> · 16 окт., 23:00 МСК"));
d.onclick=(_e)=>{AU.click();toast("Сезон 2 откроется 17 октября в 16:00 МСК",2000);};
return d;
        }
        // [s_v33art.js] patch 1
        public static void drawFx__1(Cv c, float t)
        {
drawFx__0(c,t);
foreach(var f in G.fx){if(f.type == "yoko"){var a=Mathf.Max(0,1 - (float)f.t / 0.45f);if(a <= 0){continue;}c.save();c.translate(f.x,f.y);c.rotate(f.a);c.strokeCol="rgba(240,236,224," + a + ")";c.lineWidth=5 * a + 1;c.beginPath();c.arc(0,0,MUS_CUT_R * 0.85f,-MUS_CUT_HALF * Mathf.Min(1,(float)f.t / 0.12f),MUS_CUT_HALF * Mathf.Min(1,(float)f.t / 0.12f));c.stroke();c.strokeCol="rgba(160,200,255," + a * 0.5f + ")";c.lineWidth=2;c.beginPath();c.arc(0,0,MUS_CUT_R * 0.65f,-MUS_CUT_HALF,MUS_CUT_HALF);c.stroke();c.restore();}else {if(f.type == "dtrail"){var a=Mathf.Max(0,1 - (float)f.t / 0.35f);if(a <= 0){continue;}c.strokeCol="rgba(240,236,224," + a * 0.7f + ")";c.lineWidth=2;for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(f.x - Mathf.Cos(f.a) * 6 + Mathf.Sin(f.a) * i * 7,f.y - Mathf.Sin(f.a) * 6 - Mathf.Cos(f.a) * i * 7);c.lineTo(f.x - Mathf.Cos(f.a) * 30 + Mathf.Sin(f.a) * i * 7,f.y - Mathf.Sin(f.a) * 30 - Mathf.Cos(f.a) * i * 7);c.stroke();}}else {if(f.type == "mstrike"){var a=Mathf.Max(0,1 - (float)f.t / 0.6f);if(a <= 0){continue;}c.save();c.translate(f.x,f.y);c.rotate(f.a);c.strokeCol="rgba(255,250,235," + a + ")";c.lineWidth=4;c.beginPath();c.moveTo(-26,-18);c.lineTo(26,18);c.stroke();c.fillCol="rgba(255,240,200," + a * 0.8f + ")";for(int i=0;i < 8;i++){var an=i / 8f * TAU;c.fillRect(Mathf.Cos(an) * (10 + f.t * 60),Mathf.Sin(an) * (10 + f.t * 60),3,3);}c.restore();}}}}
        }
        // [s_v33art.js]
        public static void drawV33Above(Cv c, float t, O_cam V, float inView)
        {
if(G.map == "anime"){var R=mulberry(77);for(int i=0;i < 26;i++){var sp=0.5f + R();var ox=R() * 900;var oy=R() * 700;var x=V.x - 450 + (ox + t * 22 * sp) % 900;var y=V.y - 350 + (oy + t * 34 * sp) % 700;var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);if(!jt(inB(tx,ty))){continue;}var r=ROOMS[roomOf[(int)(I(tx,ty))]];if((!jt(r) || ((r.id != "temple" && r.id != "garden") && r.id.IndexOf("cor") < 0))){continue;}c.fillCol="rgba(255,190,210,.55)";c.beginPath();c.ellipse(x,y,2.4f,1.4f,t * 2 + i,0,TAU);c.fill();}}
if((jt(G.ono) && jt(jlen(G.ono)))){c.save();c.textAlign="center";c.textBaseline="middle";foreach(var o in G.ono){if(!jt(inView(o.x,o.y,60))){continue;}var k=(o.t < 0.12f ? (float)o.t / 0.12f : 1);var a=(o.t > 0.8f ? Mathf.Max(0,1 - ((float)(o.t - 0.8f)) / 0.3f) : 1);var sz=((jt(o.big) ? 22 : 16)) * (0.6f + 0.5f * k);c.save();c.translate(o.x,o.y - o.t * 10);c.rotate(o.a);c.globalAlpha=a;c.font="900 " + sz + "px Impact, \"Arial Black\", sans-serif";c.lineJoin="round";c.strokeCol="#000";c.lineWidth=5;c.strokeText(o.text,0,0);c.fillCol="#fff";c.fillText(o.text,0,0);c.restore();}c.restore();}
        }
        // [s_v33art.js] patch 1
        public static void drawV32Above__1(Cv c, float t, float V, float inView)
        {
drawV32Above__0(c,t,V,inView);
drawV33Above(c,t,V,inView);
        }
        // [s_v33art.js]
        public static object _hatchPat=null;
        // [s_v33art.js]
        public static object _tonePat=null;
        // [s_v33art.js]
        public static void mangaPatterns()
        {
if(jt(_hatchPat)){return;}
var a=document.createElement("canvas");
a.width=a.height=16;
var x=a.getContext("2d");
x.strokeCol="rgba(255,255,255,.16)";
x.lineWidth=1;
x.beginPath();
x.moveTo(0,16);
x.lineTo(16,0);
x.moveTo(-4,4);
x.lineTo(4,-4);
x.moveTo(12,20);
x.lineTo(20,12);
x.stroke();
_hatchPat=dctx.createPattern(a,"repeat");
var b=document.createElement("canvas");
b.width=b.height=8;
var y=b.getContext("2d");
y.fillCol="rgba(0,0,0,.22)";
y.beginPath();
y.arc(2,2,1.3f,0,TAU);
y.arc(6,6,1.3f,0,TAU);
y.fill();
_tonePat=ctx.createPattern(b,"repeat");
        }
        // [s_v33art.js] patch 2
        public static void renderDark__2(float V, float vis, float cx, float cy, float x0, float y0, float vw, float vh)
        {
renderDark__1(V,vis,cx,cy,x0,y0,vw,vh);
if(!jt(mangaOn())){return;}
mangaPatterns();
var c=dctx;
c.save();
c.setTransform(1,0,0,1,0,0);
c.globalCompositeOperation="source-atop";
c.fillCol=_hatchPat;
c.fillRect(0,0,dk.width,dk.height);
c.restore();
        }
        // [s_v33art.js]
        public static void mangaScreen()
        {
var c=ctx;
c.save();
c.setTransform(1,0,0,1,0,0);
var w=cv.width;var h=cv.height;
mangaPatterns();
c.fillCol=_tonePat;
c.globalAlpha=0.55f;
c.fillRect(0,0,w,h);
c.globalAlpha=1;
var Y=G.you;
if((jt(Y) && (((jt(Y.sprint) && jt(Y.moving)) || jt(Y.dash)) || (Y.kind == 'k' && Y.lunge > 0)))){c.strokeCol="rgba(0,0,0,.45)";var R=mulberry(Mathf.Floor(G.t * 12));for(int i=0;i < 34;i++){var a=R() * TAU;var r0=Mathf.Min(w,h) * (0.36f + R() * 0.1f);c.lineWidth=1 + R() * 2;c.beginPath();c.moveTo(w / 2f + Mathf.Cos(a) * r0,h / 2f + Mathf.Sin(a) * r0);c.lineTo(w / 2f + Mathf.Cos(a) * w,h / 2f + Mathf.Sin(a) * w);c.stroke();}}
c.strokeCol="#000";
c.lineWidth=Mathf.Max(4,w * 0.006f);
c.strokeRect(c.lineWidth / 2f,c.lineWidth / 2f,w - c.lineWidth,h - c.lineWidth);
var P=G.panel;
if((jt(P) && jt(P.snap))){var k=Mathf.Min(1,(float)P.t / 0.12f);var a=(P.t > 1.0f ? Mathf.Max(0,1 - ((float)(P.t - 1.0f)) / 0.25f) : 1);var pw=w * 0.5f;var ph=h * 0.5f;c.globalAlpha=a;c.save();c.translate(w / 2f,h * 0.46f);c.rotate(-0.04f);c.scaleBy(0.7f + 0.3f * k,0.7f + 0.3f * k);c.fillCol="#fff";c.fillRect(-pw / 2f - 10,-ph / 2f - 10,pw + 20,ph + 20);c.drawImage(P.snap,-pw / 2f,-ph / 2f,pw,ph);c.fillCol=_tonePat;c.fillRect(-pw / 2f,-ph / 2f,pw,ph);c.strokeCol="#000";c.lineWidth=6;c.strokeRect(-pw / 2f,-ph / 2f,pw,ph);c.strokeCol="rgba(0,0,0,.7)";c.lineWidth=2;for(int i=0;i < 26;i++){var an=i / 26f * TAU;c.beginPath();c.moveTo(Mathf.Cos(an) * pw * 0.28f,Mathf.Sin(an) * ph * 0.28f);c.lineTo(Mathf.Cos(an) * pw * 0.6f,Mathf.Sin(an) * ph * 0.6f);c.stroke();}c.font="900 " + jround(h * 0.08f) + "px Impact, \"Arial Black\", sans-serif";c.textAlign="center";c.textBaseline="middle";c.lineJoin="round";c.strokeCol="#000";c.lineWidth=h * 0.016f;c.strokeText(P.text,0,ph / 2f - h * 0.02f);c.fillCol="#fff";c.fillText(P.text,0,ph / 2f - h * 0.02f);c.restore();c.globalAlpha=1;}
c.restore();
        }
        // [s_v33art.js] patch 1
        public static void renderGame__1(float dt)
        {
var m=mangaOn();
if((jt(mapCv) && !(!jt(mapCv._ink)) != m)){invalidateMapCanvas();}
var want=(jt(m) ? "grayscale(1) contrast(1.3)" : "");
if(cv.style.filter != want){cv.style.filter=want;}
renderGame__0(dt);
if(jt(m)){mangaScreen();}
        }
        // [s_v33art.js] patch 2
        public static void drawLocker__2(Cv c, float px, float py, float shake)
        {
if((!jt(MAPDEF) || !jt(MAPDEF.anime))){{drawLocker__1(c,px,py,shake);return;}}
var x=px + ((jt(shake) ? Mathf.Sin(now() / 30f) * 1.5f : 0));
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(x + 4,py + 5,26,28);
c.fillCol="#5a3a20";
c.fillRect(x + 3,py + 1,26,29);
c.fillCol="#6e4a2a";
c.fillRect(x + 3,py + 1,26,4);
c.strokeCol="#2a1a0c";
c.lineWidth=1;
c.strokeRect(x + 3.5f,py + 1.5f,25,28);
for(int k=0;k < 3;k++){c.strokeRect(x + 5.5f,py + 6.5f + k * 8,21,7);c.fillCol="#1a1a1a";c.fillRect(x + 14,py + 9 + k * 8,4,2);}
        }
        public static void __init_s_v33art_js()
        {
            try{SVG.bokken="<svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#f4e2c0\" stroke-linecap=\"round\"><path d=\"M4 20L19 5\" stroke-width=\"3.2\"/><path d=\"M6.5 15.5l2 2\" stroke-width=\"2.4\" stroke=\"#8a6a44\"/><path d=\"M14 3l1 3M21 10l-3-1M17 2l-.2 2.6\" stroke-width=\"1.4\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.slash="<svg viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"#e8f0ff\" stroke-linecap=\"round\"><path d=\"M3 15C7 7 17 7 21 15\" stroke-width=\"2.6\"/><path d=\"M5 18C9 12 15 12 19 18\" stroke-width=\"1.4\" opacity=\".6\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
