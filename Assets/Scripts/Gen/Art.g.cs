// AUTO-TRANSLATED from v4.0.1 JS (c_map.js, d_draw.js, d2_art.js, d3_v31art.js, q_v32art.js, s_v33art.js, x_v34art.js, z5_v36art.js, z9_v37art.js, zc_v38c_art.js, zg_v40c_game.js, zg_v40e_art.js) by tools/tx/tx.js, then hand-fixed. Numbers are the original ones.
#pragma warning disable CS0162,CS0219,CS0168
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WW.JS;
using static WW.M;
using static WW.TX;
using static WW.DB;
namespace WW
{
    public static partial class Dr
    {
        // [c_map.js]
        public static void jackO(Cv c, float x, float y, float r, bool lit)
        {
c.fillCol="#d8701a";
c.beginPath();
c.ellipse(x - r * 0.45f,y,r * 0.6f,r * 0.85f,0,0,TAU);
c.ellipse(x + r * 0.45f,y,r * 0.6f,r * 0.85f,0,0,TAU);
c.fill();
c.fillCol="#e8842a";
c.beginPath();
c.ellipse(x,y,r * 0.6f,r * 0.9f,0,0,TAU);
c.fill();
c.fillCol="#3a6a1a";
c.fillRect(x - 1,y - r - 2,2.5f,3.5f);
c.fillCol=(T(lit) ? "#ffe066" : "#3a1a06");
c.beginPath();
c.moveTo(x - r * 0.55f,y - r * 0.15f);
c.lineTo(x - r * 0.2f,y - r * 0.15f);
c.lineTo(x - r * 0.38f,y - r * 0.45f);
c.closePath();
c.moveTo(x + r * 0.55f,y - r * 0.15f);
c.lineTo(x + r * 0.2f,y - r * 0.15f);
c.lineTo(x + r * 0.38f,y - r * 0.45f);
c.closePath();
c.fill();
c.beginPath();
c.moveTo(x - r * 0.5f,y + r * 0.25f);
c.lineTo(x + r * 0.5f,y + r * 0.25f);
c.lineTo(x + r * 0.3f,y + r * 0.5f);
c.lineTo(x,y + r * 0.35f);
c.lineTo(x - r * 0.3f,y + r * 0.5f);
c.closePath();
c.fill();
        }
        // [d_draw.js]
        public static void drawSurvTop__0(Cv c, Surv s, float t)
        {
var ch=s.ch;
var x=s.x;var y=s.y;
if(((ch.id == "priest" && s.state != "downed") && s.state != "carried")){drawPriestTop(c,s,t);return;}
if(((ch.id == "jason" && s.state != "downed") && s.state != "carried")){drawJasonTop(c,s,t,true);if((s.hp < s.maxHp && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y - 16);}return;}
c.save();
c.translate(x,y);
if((s.state == "downed" || s.state == "carried")){c.rotate(s.face);c.fillCol="rgba(0,0,0,.35)";c.beginPath();c.ellipse(0,3,16,9,0,0,TAU);c.fill();c.fillCol=ch.col;c.beginPath();c.ellipse(-3,0,12,8,0,0,TAU);c.fill();c.fillCol="#222";c.fillRect(-16,-6,6,4);c.fillRect(-16,2,6,4);c.fillCol=ch.skin;c.beginPath();c.arc(10,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(8,0,6,PI / 2f,PI * 1.5f);c.fill();c.rotate(-s.face);if(s.state == "downed"){c.fillCol="#ffe066";for(int i=0;i < 3;i++){var a=t * 3 + i * TAU / 3f;star(c,Mathf.Cos(a) * 12,-14 + Mathf.Sin(a) * 4,3);}}c.restore();return;}
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(1,4,12,8,0,0,TAU);
c.fill();
c.rotate(s.face);
var step=(T(s.moving) ? Mathf.Sin(t * ((T(s.sprint) ? 18 : 12))) * 4 : 0);
var id=ch.id;
c.fillCol="#1d1d26";
c.beginPath();
c.ellipse(step,-5,4,3,0,0,TAU);
c.fill();
c.beginPath();
c.ellipse(-step,5,4,3,0,0,TAU);
c.fill();
if(id == "artem"){c.fillCol="#b8b8b0";c.fillRect(-15,-7,8,14);c.fillCol="#8a8a84";c.fillRect(-15,-7,8,3);}
if(id == "rosa"){c.strokeCol="#8a6a40";c.lineWidth=2;c.beginPath();c.moveTo(-14,10);c.lineTo(6,-12);c.stroke();c.fillCol="#d8d4c0";for(int i=0;i < 5;i++){c.beginPath();c.ellipse(-15 + Mathf.Sin(t * 6 + i) * 0.6f,10 + i * 1.2f - 2,3.5f,1.4f,0.7f,0,TAU);c.fill();}}
if(id == "cassidy"){c.fillCol="#2a1238";c.beginPath();c.moveTo(-2,-11);c.quadraticCurveTo(-16 - ((T(s.moving) ? Mathf.Sin(t * 10) * 2 : 0)),0,-2,11);c.closePath();c.fill();c.fillCol=ch.col2;c.beginPath();c.arc(-9,-3,0.9f,0,TAU);c.arc(-11,4,0.9f,0,TAU);c.fill();}
c.fillCol=ch.col;
c.beginPath();
c.ellipse(-1,0,8,11,0,0,TAU);
c.fill();
c.fillCol=shadeS(ch.col,-0.25f);
c.beginPath();
c.ellipse(-3,0,5,9,0,0,TAU);
c.fill();
if((id == "lida" || id == "marina")){c.fillCol=(id == "lida" ? "#d8d8c0" : ch.col2);c.fillRect(-4,-10,2,20);}
if(id == "pavel"){c.fillCol=ch.col2;c.fillRect(2,4,3,3);}
c.fillCol=ch.skin;
c.beginPath();
c.arc(6,8,2.6f,0,TAU);
c.fill();
c.beginPath();
c.arc(7,-6,2.6f,0,TAU);
c.fill();
c.fillCol="#333";
c.fillRect(8,-8,8,4);
c.fillCol="#ffe9a0";
c.fillRect(15,-8,2,4);
if(id == "ksenia"){c.fillCol="#151515";c.fillRect(2,7,6,5);c.fillCol="#7aa";c.fillRect(6,8.5f,2,2);}
c.fillCol=ch.skin;
c.beginPath();
c.arc(1,0,6.5f,0,TAU);
c.fill();
c.fillCol=ch.hair;
if(id == "marina"){c.beginPath();c.arc(-1,0,6.6f,PI * 0.55f,PI * 1.45f);c.fill();c.beginPath();c.ellipse(-9,0,4,2.4f,0,0,TAU);c.fill();c.fillCol="#222";c.fillRect(-1,-6.5f,2,13);c.fillCol="#ffe9a0";c.fillRect(6,-1.5f,2,3);}else {if(id == "artem"){c.fillCol="#2a2a2e";c.beginPath();c.arc(0,0,6.9f,0,TAU);c.fill();c.fillRect(3,-4.5f,7,9);c.fillCol="#7a2620";c.fillRect(-3,-1,3,2);}else {if(id == "lida"){c.beginPath();c.arc(-1,0,6.6f,PI * 0.5f,PI * 1.5f);c.fill();c.beginPath();c.arc(-7,0,3.4f,0,TAU);c.fill();}else {if(id == "gleb"){c.fillCol=ch.col2;c.beginPath();c.arc(-1,0,8,PI * 0.3f,PI * 1.7f);c.fill();c.fillCol=shadeS(ch.col2,-0.4f);c.beginPath();c.arc(-2,0,5,0,TAU);c.fill();}else {if(id == "ksenia"){c.beginPath();c.arc(0,0,7.4f,PI * 0.42f,PI * 1.58f);c.fill();c.beginPath();c.ellipse(-8,0,5,6,0,0,TAU);c.fill();}else {if(id == "pavel"){c.fillCol="#1a2236";c.beginPath();c.arc(0,0,7,0,TAU);c.fill();c.fillRect(3,-5,6,10);c.fillCol=ch.col2;c.fillRect(1,-1.5f,3,3);}else {if(id == "rosa"){c.beginPath();c.arc(-1,0,6.8f,PI * 0.45f,PI * 1.55f);c.fill();c.fillCol="#c8323a";c.beginPath();c.arc(-1,0,6.6f,PI * 0.6f,PI * 1.4f);c.fill();c.fillRect(-9,-1.5f,3,3);c.fillCol="#fff";c.fillRect(-4,-3,1.4f,1.4f);c.fillRect(-3,2,1.4f,1.4f);}else {if(id == "cassidy"){c.beginPath();c.ellipse(-4,0,6,7.4f,0,0,TAU);c.fill();c.fillCol="#111";c.beginPath();c.arc(0,0,7.2f,0,TAU);c.fill();c.fillCol="#222";c.beginPath();c.arc(0,0,4.4f,0,TAU);c.fill();c.strokeCol=ch.col2;c.lineWidth=1.2f;c.beginPath();c.arc(0,0,4.6f,0,TAU);c.stroke();}}}}}}}}
c.restore();
skinTopFX(c,s,t);
if((s.hp < (or(s.maxHp,2)) && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y - 16);}
        }
        // [d_draw.js]
        public static void drawKillTop__0(Cv c, Killer k, float t)
        {
var ch=k.ch;var x=k.x;var y=k.y;
if(ch.id == "jasonk"){drawJasonTop(c,k,t,false);return;}
if(T(NEWK[ch.id])){c.save();c.translate(x,y);drawNewKillTop(c,k,t);c.restore();skinTopFX(c,k,t);if(T(k.carry)){drawCarried(c,k,t);}if(k.stun > 0){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}return;}
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,19,13,0,0,TAU);
c.fill();
var jit=(T(k.moving) ? Mathf.Sin(t * 20) * 0.04f : 0);
c.rotate(k.face + jit);
var id=ch.id;var col=ch.col;var col2=ch.col2;
var step=(T(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
c.fillCol=shadeS(col,-0.4f);
c.beginPath();
c.ellipse(step,-9,6,4,0,0,TAU);
c.fill();
c.beginPath();
c.ellipse(-step,9,6,4,0,0,TAU);
c.fill();
if(id == "midnight"){c.fillCol=col2;c.beginPath();c.arc(-2,0,17,0,TAU);c.fill();c.strokeCol="#3a3046";c.lineWidth=1;for(int i=0;i < 10;i++){var a=i / 10f * TAU;c.beginPath();c.moveTo(Mathf.Cos(a) * 10,Mathf.Sin(a) * 10);c.lineTo(Mathf.Cos(a) * 17,Mathf.Sin(a) * 17);c.stroke();}}
if(id == "moloch"){c.fillCol="#2e302c";c.fillRect(-16,-17,8,8);c.fillRect(-16,9,8,8);c.fillCol="rgba(40,40,40,.6)";c.beginPath();c.arc(-18,-13,4 + Mathf.Sin(t * 6),0,TAU);c.arc(-18,13,4 + Mathf.Cos(t * 6),0,TAU);c.fill();}
if(id == "announcer"){c.strokeCol="#222";c.lineWidth=2;c.beginPath();c.moveTo(-8,4);c.quadraticCurveTo(-24,10 + Mathf.Sin(t * 3) * 3,-30,4);c.moveTo(-8,-4);c.quadraticCurveTo(-22,-12,-28,-8 + Mathf.Cos(t * 3) * 3);c.stroke();}
c.fillCol=col;
c.beginPath();
if(id == "moloch"){rrect(c,-15,-15,26,30,6);}else {c.ellipse(-2,0,13,15,0,0,TAU);}
c.fill();
c.fillCol=shadeS(col,-0.2f);
c.beginPath();
c.ellipse(-5,0,8,12,0,0,TAU);
c.fill();
if(id == "moloch"){c.save();c.beginPath();c.rect(4,-15,6,30);c.clip();for(int i=-18;i < 18;i+=6){c.fillCol=col2;c.beginPath();c.moveTo(4,i);c.lineTo(10,i + 3);c.lineTo(10,i + 6);c.lineTo(4,i + 3);c.fill();}c.restore();}
if(id == "chorist"){c.fillCol=col2;for(int i=0;i < 9;i++){var a=-1.3f + i * 0.33f;c.beginPath();c.arc(4 + Mathf.Cos(a) * 9,Mathf.Sin(a) * 12,3.2f,0,TAU);c.fill();}}
if(id == "springtrap"){c.fillCol="#1c1808";c.beginPath();c.arc(-6,6,3,0,TAU);c.arc(-2,-8,2.4f,0,TAU);c.fill();c.strokeCol="#b03a2a";c.lineWidth=1;c.beginPath();c.moveTo(-6,6);c.lineTo(-11,10);c.stroke();}
if(id == "freddy"){c.fillCol="#111";c.beginPath();c.moveTo(6,-4);c.lineTo(10,0);c.lineTo(6,4);c.closePath();c.fill();}
if(id == "huntsman"){c.fillCol="#2f3a28";c.beginPath();c.ellipse(-4,0,10,14,0,0,TAU);c.fill();}
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.arc(7,13,4.5f,0,TAU);
c.fill();
c.beginPath();
c.arc(7,-13,4.5f,0,TAU);
c.fill();
if(id == "freddy"){c.fillCol="#151515";c.fillRect(9,11,9,3);c.fillCol="#999";c.beginPath();c.arc(19,12.5f,2.6f,0,TAU);c.fill();}
if(id == "huntsman"){c.strokeCol="#777";c.lineWidth=1.5f;c.beginPath();c.arc(9,-15,4,0,TAU);c.stroke();}
if(k.swing > 0){c.strokeCol="rgba(255,255,255,.7)";c.lineWidth=3;c.beginPath();c.arc(8,0,26,-0.9f + (1 - (float)k.swing / 0.25f) * 1.2f,-0.2f + (1 - (float)k.swing / 0.25f) * 1.2f);c.stroke();}
float ex=9;float ey=4;
if(id == "chorist"){c.fillCol=shadeS(col,-0.35f);c.beginPath();c.ellipse(4,0,11,11,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(7,0,7,8,0,0,TAU);c.fill();c.fillCol="#141016";c.beginPath();c.moveTo(9,2);c.lineTo(13,4);c.lineTo(11,8);c.lineTo(7,6);c.fill();ex=10;ey=3.5f;}else {if(id == "huntsman"){c.strokeCol="#5a3a22";c.lineWidth=3;c.lineCap="round";c.beginPath();foreach(var sg in new float[]{-1,1}){c.moveTo(2,sg * 5);c.lineTo(-6,sg * 22);c.moveTo(-2,sg * 12);c.lineTo(6,sg * 20);c.moveTo(-4,sg * 17);c.lineTo(-12,sg * 24);}c.stroke();c.lineCap="butt";c.fillCol=col;c.beginPath();c.ellipse(8,0,11,7,0,0,TAU);c.fill();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(16,0,5,5,0,0,TAU);c.fill();c.fillCol="#3a3a3e";c.fillRect(2,-6,5,4);ex=9;}else {if(id == "announcer"){c.fillCol="#1a1a1a";c.fillRect(0,-3,6,6);c.fillCol=col2;c.beginPath();c.moveTo(4,-5);c.lineTo(18,-12);c.lineTo(18,12);c.lineTo(4,5);c.closePath();c.fill();c.fillCol="#0c0c0c";c.beginPath();c.ellipse(17,0,3,10,0,0,TAU);c.fill();c.strokeCol=shadeS(col2,-0.4f);c.lineWidth=1;c.beginPath();c.moveTo(10,-8);c.lineTo(10,8);c.stroke();ex=15;ey=4;}else {if(id == "midnight"){c.fillCol=col;c.beginPath();c.arc(6,0,9,0,TAU);c.fill();c.fillCol="#14101a";c.beginPath();c.arc(4,0,9.4f,PI * 0.55f,PI * 1.45f);c.fill();c.strokeCol="rgba(0,0,0,.5)";c.lineWidth=1;c.beginPath();c.moveTo(8,-7);c.lineTo(11,-1);c.lineTo(9,3);c.stroke();c.save();c.translate(-6,0);c.rotate(t * 3);c.fillCol="#b8902a";c.fillRect(-1.5f,-7,3,14);c.fillRect(-5,-7,10,3);c.fillRect(-5,4,10,3);c.restore();}else {if(id == "moloch"){c.fillCol=shadeS(col,0.1f);rrect(c,0,-10,18,20,4);c.fill();c.fillCol="#e8e2d4";c.beginPath();c.ellipse(11,0,6,8,0,0,TAU);c.fill();c.strokeCol="#222";c.lineWidth=1.4f;for(int i=-8;i <= 8;i+=4){c.beginPath();c.moveTo(3,i);c.lineTo(18,i);c.stroke();}ex=12;}else {if(id == "springtrap"){c.fillCol=shadeS(col,-0.15f);c.beginPath();c.ellipse(-8,-5,14,4,-0.25f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(-1,5,5,3.4f,0.3f,0,TAU);c.fill();c.strokeCol="#c8b040";c.lineWidth=1;c.beginPath();c.moveTo(-3,7);c.quadraticCurveTo(-7,12,-4,15);c.moveTo(-2,6);c.quadraticCurveTo(-1,12,-6,14);c.stroke();c.fillCol=col;c.beginPath();c.arc(6,0,10,0,TAU);c.fill();c.fillCol="#a8a060";c.beginPath();c.ellipse(13,0,5,6,0,0,TAU);c.fill();c.fillCol="#1c1808";c.beginPath();c.arc(3,6,2.2f,0,TAU);c.fill();}else {if(id == "freddy"){c.fillCol=col;c.beginPath();c.arc(-1,-9,4,0,TAU);c.arc(-1,9,4,0,TAU);c.fill();c.beginPath();c.arc(5,0,10,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(13,0,5,6.5f,0,0,TAU);c.fill();c.fillCol="#111";c.beginPath();c.arc(2,0,5.6f,0,TAU);c.fill();c.fillCol="#2a2a2a";c.beginPath();c.arc(2,0,3.8f,0,TAU);c.fill();ex=10;ey=4;}}}}}}}
if(ch.fx == "pumpkin"){drawPumpkinHeadTop(c,6,0,11,t,ch.eye);ex=11;ey=4;}
var eyeA=(k.stun > 0 ? 0.3f : 1);
if(id == "huntsman"){glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1.2f,ch.eye,eyeA * 0.35f);}else {if(id == "announcer"){glowDot(c,ex,-2.5f,1.6f,ch.eye,eyeA);glowDot(c,ex,2.5f,1.6f,ch.eye,eyeA);}else {if(id == "midnight"){glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1,ch.eye,eyeA * 0.4f);}else {glowDot(c,ex,-ey,1.8f,ch.eye,eyeA);glowDot(c,ex,ey,1.8f,ch.eye,eyeA);}}}
c.restore();
skinTopFX(c,k,t);
if(T(k.carry)){drawCarried(c,k,t);}
if(k.stun > 0){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}
        }
        // [d_draw.js]
        public static void drawAnimFace(Cv c, string id, float cx, float cy, float S, float t, float jaw, float glow, Ch chx)
        {
var ch=or(chx,KMAP[id]);
if(id == "jasonk"){drawJasonFace(c,cx,cy,S,t,ch,glow,false);return;}
if(ch.fx == "pumpkin"){drawPumpkinAnim(c,id,cx,cy,S,t,or(jaw,0),ch,glow);return;}
if(NEWK.Contains(id)){drawNewAnimFace(c,id,cx,cy,S,t,or(jaw,0),(float.IsNaN(glow) ? 1 : glow),ch);return;}
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
jaw=or(jaw,0);
var col=ch.col;var col2=ch.col2;var dk=shadeS(col,-0.45f);var lt=shadeS(col,0.25f);
var GA=(float.IsNaN(glow) ? 1 : glow);
void eye(float x,float y,float r,float slit=float.NaN,float a=float.NaN){c.fillCol="#050305";c.beginPath();c.ellipse(x,y,r * 1.25f,r,0,0,TAU);c.fill();var g=c.createRadialGradient(x,y,0,x,y,r * 2.4f);g.addColorStop(0,ch.eye);g.addColorStop(0.25f,ch.eye);g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 2.4f,0,TAU);c.fill();c.fillCol="#fff";if(T(slit)){c.fillRect(x - r * 0.7f,y - r * 0.15f,r * 1.4f,r * 0.3f);}else {c.beginPath();c.arc(x,y,r * 0.32f,0,TAU);c.fill();}c.globalAlpha=1;}
void pin(float x,float y,float r,float a=float.NaN){var g=c.createRadialGradient(x,y,0,x,y,r * 3);g.addColorStop(0,ch.eye);g.addColorStop(0.3f,hexA(ch.eye,0.6f));g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 3,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x,y,r * 0.45f,0,TAU);c.fill();c.globalAlpha=1;}
void teeth(float x0,float x1,float y,float h,float n,float dir,string colT=null){c.fillCol=or(colT,"#ddd6c0");var w=((float)(x1 - x0)) / n;for(int i=0;i < n;i++){c.fillRect(x0 + i * w + 1,y,w - 2,h * dir);}c.fillCol="rgba(0,0,0,.3)";for(int i=0;i < n;i++){c.fillRect(x0 + i * w + 1,y + h * dir * 0.7f,w - 2,h * dir * 0.3f);}}
Grad grad(float x,float y,float r,string a,string b){var g=c.createRadialGradient(x - r * 0.3f,y - r * 0.4f,r * 0.1f,x,y,r * 1.1f);g.addColorStop(0,a);g.addColorStop(1,b);return g;}
void crack(float[] pts,float w=float.NaN){c.strokeCol="rgba(0,0,0,.55)";c.lineWidth=or(w,2);c.beginPath();c.moveTo(pts[0],pts[1]);for(int i=2;i < len(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}c.stroke();}
void wire(float x,float y,float dx,float dy,string colW,float sw){c.strokeCol=colW;c.lineWidth=3;c.beginPath();c.moveTo(x,y);c.bezierCurveTo(x + dx * 0.3f,y + dy * 0.6f,x + dx * 0.8f + (or(sw,0)) * Mathf.Sin(t * 2),y + dy * 0.5f,x + dx + (or(sw,0)) * Mathf.Sin(t * 2 + 1),y + dy);c.stroke();c.fillCol="#d8c070";c.fillRect(x + dx + (or(sw,0)) * Mathf.Sin(t * 2 + 1) - 1.5f,y + dy - 1,3,4);}
void blot(float x,float y,float r,string colB){c.fillCol=colB;c.beginPath();for(int i=0;i < 9;i++){var a=i / 9f * TAU;var rr=r * (0.7f + 0.3f * Mathf.Sin(i * 2.7f + x));c.lineTo(x + Mathf.Cos(a) * rr,y + Mathf.Sin(a) * rr);}c.closePath();c.fill();}
if(id == "chorist"){c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(0,-6,100,112,0,0,TAU);c.fill();c.fillCol="#120c16";c.beginPath();c.ellipse(0,-2,80,96,0,0,TAU);c.fill();for(int i=-6;i <= 6;i++){c.fillCol=(T(i % 2) ? "#e2dacb" : "#bdb4a4");c.beginPath();c.ellipse(i * 15,100,12,17,0,0,TAU);c.fill();}c.fillCol=grad(0,-16,80,"#f4eee0",shadeS(col2,-0.4f));c.beginPath();c.ellipse(0,-14,58,78,0,0,TAU);c.fill();c.strokeCol="rgba(40,30,40,.6)";c.lineWidth=2;c.beginPath();c.arc(-22,-46,14,PI * 1.15f,PI * 1.85f);c.moveTo(8,-60);c.arc(22,-46,14,PI * 1.15f,PI * 1.85f);c.stroke();c.fillCol="#0d090e";c.beginPath();c.ellipse(-22,-28,13,10,0,0,TAU);c.ellipse(22,-28,13,10,0,0,TAU);c.fill();c.strokeCol="rgba(30,22,30,.55)";c.lineWidth=3;c.beginPath();c.moveTo(-24,-18);c.quadraticCurveTo(-27,0,-22,14);c.moveTo(-18,-18);c.lineTo(-17,-4);c.moveTo(20,-18);c.quadraticCurveTo(22,-4,19,6);c.stroke();pin(-22,-28,4.5f);pin(22,-28,4.5f);float my=26;c.fillCol="#0b080c";c.beginPath();c.ellipse(0,my + jaw * 6,11 + jaw * 5,13 + jaw * 14,0,0,TAU);c.fill();c.strokeCol="#4a4650";c.lineWidth=2;for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(-8 - jaw * 3,my + jaw * 6 + i * 5);c.lineTo(8 + jaw * 3,my + jaw * 6 + i * 5);c.stroke();}c.beginPath();c.moveTo(18,8);c.lineTo(40,-8);c.lineTo(54,4);c.lineTo(52,36);c.lineTo(32,58);c.lineTo(14,44);c.lineTo(24,26);c.closePath();c.fillCol="#141016";c.fill();c.fillCol="#5a5a62";c.fillRect(24,30,24,7);teeth(25,47,37,6,4,1,"#9a9aa2");c.fillCol="#3a3a40";c.beginPath();c.arc(40,8,6,0,TAU);c.fill();c.fillCol="#777";c.beginPath();c.arc(40,8,2,0,TAU);c.fill();wire(46,40,8,34,"#7a2a2a",3);wire(36,46,-4,30,"#2a4a7a",2);crack(new float[]{-6,-92,-2,-70,-10,-56,-4,-40});crack(new float[]{30,-70,38,-52,34,-40});crack(new float[]{-44,10,-30,22,-36,40},1.5f);}else {if(id == "huntsman"){void ant(float s){c.save();c.scaleBy(s,1);c.lineCap="round";void P(){c.beginPath();c.moveTo(-28,-64);c.quadraticCurveTo(-62,-92,-72,-150);c.moveTo(-52,-98);c.lineTo(-100,-118);c.moveTo(-66,-126);c.lineTo(-42,-156);c.moveTo(-70,-142);c.lineTo(-100,-166);}c.strokeCol="#4a2e1a";c.lineWidth=11;P();c.stroke();c.strokeCol="#7a4a28";c.lineWidth=5;P();c.stroke();c.strokeCol="rgba(30,16,8,.8)";c.lineWidth=2;for(int i=0;i < 9;i++){var yy=-74 - i * 9;var xx=-34 - i * 4.4f;c.beginPath();c.moveTo(xx - 5,yy + 2);c.lineTo(xx + 5,yy - 2);c.stroke();}c.restore();}ant(1);ant(-1);c.fillCol=dk;c.beginPath();c.ellipse(-58,-50,24,11,-0.5f,0,TAU);c.ellipse(58,-50,24,11,0.5f,0,TAU);c.fill();c.fillCol="#2f3a28";c.beginPath();c.moveTo(-90,110);c.lineTo(-60,60);c.lineTo(-20,72);c.lineTo(0,96);c.lineTo(20,72);c.lineTo(60,60);c.lineTo(90,110);c.closePath();c.fill();c.fillCol=grad(0,-10,90,lt,dk);c.beginPath();c.moveTo(-50,-70);c.quadraticCurveTo(0,-104,50,-70);c.quadraticCurveTo(64,-10,34,50);c.quadraticCurveTo(0,84,-34,50);c.quadraticCurveTo(-64,-10,-50,-70);c.fill();c.fillCol="#38383c";c.beginPath();c.moveTo(-42,-70);c.lineTo(-12,-82);c.lineTo(-4,-60);c.lineTo(-20,-50);c.lineTo(-40,-54);c.closePath();c.fill();c.fillCol="#777";each(new[]{new float[]{-34,-66},new float[]{-14,-72},new float[]{-18,-56}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,2,0,TAU);c.fill();});c.fillCol="#0c0806";c.beginPath();c.ellipse(-26,-28,14,11,0.2f,0,TAU);c.ellipse(26,-28,14,11,-0.2f,0,TAU);c.fill();eye(-26,-28,9);pin(26,-28,2.5f,0.4f);c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(0,34,32,30,0,0,TAU);c.fill();c.fillCol="#120a06";c.beginPath();c.ellipse(0,14,12,8,0,0,TAU);c.fill();c.strokeCol="rgba(20,10,4,.8)";c.lineWidth=2;for(int i=0;i < 5;i++){var yy=-4 + i * 12;c.beginPath();c.moveTo(-36,yy);c.lineTo(-28,yy + 4);c.moveTo(-36,yy + 4);c.lineTo(-28,yy);c.stroke();}c.fillCol="#0a0606";c.beginPath();c.ellipse(0,52 + jaw * 14,26,3 + jaw * 20,0,0,TAU);c.fill();teeth(-22,22,49 - jaw * 2,7,6,1,"#a8a8a0");teeth(-20,20,55 + jaw * 30,7,5,-1,"#a8a8a0");c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(0,64 + jaw * 32,24,10,0,0,TAU);c.fill();wire(-40,-58,-14,40,"#6a2a20",2);crack(new float[]{30,-70,40,-52,34,-40});}else {if(id == "announcer"){c.fillCol=col;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-92,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(92,70,100,112);c.closePath();c.fill();c.fillCol="#d8d4c8";c.beginPath();c.moveTo(-26,62);c.lineTo(0,112);c.lineTo(26,62);c.closePath();c.fill();c.fillCol="#5a1218";c.beginPath();c.moveTo(0,76);c.lineTo(-20,66);c.lineTo(-20,88);c.closePath();c.moveTo(0,76);c.lineTo(20,66);c.lineTo(20,88);c.closePath();c.fill();c.beginPath();c.arc(0,76,5,0,TAU);c.fill();c.fillCol="#1c1c1c";c.fillRect(-12,40,24,26);wire(-10,46,-40,40,"#2a2a2a",2);wire(10,46,46,36,"#2a2a2a",3);float hy=-12;c.fillCol=grad(0,hy,96,shadeS(col2,0.3f),shadeS(col2,-0.5f));c.beginPath();c.arc(0,hy,92,0,TAU);c.fill();each(new[]{(78,shadeS(col2,-0.25f)),(64,shadeS(col2,-0.45f)),(50,shadeS(col2,-0.65f)),(36,"#0e0c08")},(_p0)=>{var (r,cc)=_p0;c.fillCol=cc;c.beginPath();c.arc(0,hy,r,0,TAU);c.fill();});var g2=c.createRadialGradient(0,hy,0,0,hy,36);g2.addColorStop(0,"#000");g2.addColorStop(1,"#14100a");c.fillCol=g2;c.beginPath();c.arc(0,hy,34,0,TAU);c.fill();eye(-13,hy - 8,5.5f);eye(13,hy - 8,5.5f);var dr=10 + jaw * 8;c.strokeCol="#4a4436";c.lineWidth=2;c.beginPath();c.arc(0,hy + 16,dr,0,TAU);c.stroke();for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(-dr * 0.7f,hy + 16 + i * 4);c.lineTo(dr * 0.7f,hy + 16 + i * 4);c.stroke();}blot(-60,-60,10,"rgba(90,50,20,.6)");blot(52,30,8,"rgba(90,50,20,.6)");blot(70,-40,6,"rgba(60,40,20,.6)");c.strokeCol="rgba(0,0,0,.6)";c.lineWidth=3;c.beginPath();c.arc(0,hy,92,-0.5f,-0.2f);c.stroke();crack(new float[]{66,-70,54,-56,58,-44});if(jaw > 0.25f){c.strokeCol="rgba(200,255,120," + jaw * 0.5f + ")";c.lineWidth=3;for(int i=0;i < 3;i++){c.beginPath();c.arc(0,hy,100 + i * 12,-0.5f,0.5f);c.stroke();c.beginPath();c.arc(0,hy,100 + i * 12,PI - 0.5f,PI + 0.5f);c.stroke();}}}else {if(id == "midnight"){c.save();c.translate(0,-112);c.rotate(t * 2);c.fillCol="#a8842a";c.fillRect(-4,-4,8,26);c.beginPath();c.ellipse(-14,-6,14,9,0,0,TAU);c.ellipse(14,-6,14,9,0,0,TAU);c.fill();c.fillCol="#000";c.beginPath();c.ellipse(-14,-6,6,4,0,0,TAU);c.ellipse(14,-6,6,4,0,0,TAU);c.fill();c.restore();c.fillCol=col2;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-80,70,-30,64);c.lineTo(30,64);c.quadraticCurveTo(80,70,100,112);c.closePath();c.fill();c.strokeCol="#4a4058";c.lineWidth=2;for(int i=-5;i <= 5;i++){c.beginPath();c.arc(i * 16,66,8,0,PI);c.stroke();}c.fillCol="#14101a";c.beginPath();c.ellipse(0,-16,90,94,0,0,TAU);c.fill();c.fillRect(-90,-16,34,96);c.fillRect(56,-16,34,96);c.fillCol=grad(0,-4,72,"#f8f2e2",shadeS(col,-0.35f));c.beginPath();c.ellipse(0,-2,62,74,0,0,TAU);c.fill();c.fillCol="#14101a";c.beginPath();c.moveTo(-66,-46);c.quadraticCurveTo(0,-110,66,-46);c.lineTo(66,-40);c.lineTo(-66,-40);c.closePath();c.fill();c.fillCol="#1a1418";c.beginPath();c.moveTo(-50,-38);c.lineTo(-30,-40);c.lineTo(-38,-22);c.lineTo(-52,-24);c.closePath();c.fill();c.fillCol="#e8e4dc";c.beginPath();c.ellipse(-22,-16,13,10,0,0,TAU);c.fill();eye(-22,-16,7);c.fillCol="#070507";c.beginPath();c.ellipse(22,-16,13,10,0,0,TAU);c.fill();pin(22,-16,2.4f,0.5f);c.strokeCol="#14101a";c.lineWidth=2;for(int i=0;i < 5;i++){c.beginPath();c.moveTo(-32 + i * 5,-26);c.lineTo(-34 + i * 5.5f,-33);c.stroke();}c.fillCol="rgba(200,120,130,.15)";c.beginPath();c.arc(-34,10,10,0,TAU);c.arc(34,10,10,0,TAU);c.fill();c.strokeCol="rgba(30,20,30,.55)";c.lineWidth=2.5f;c.beginPath();c.moveTo(-16,30);c.lineTo(-16,62 + jaw * 18);c.moveTo(16,30);c.lineTo(16,62 + jaw * 18);c.stroke();c.fillCol="#120810";c.fillRect(-16,26,32,6 + jaw * 20);teeth(-14,14,26,5,5,1);c.fillCol=shadeS(col,-0.1f);c.fillRect(-16,32 + jaw * 20,32,24);c.strokeCol="rgba(0,0,0,.35)";c.strokeRect(-16,32 + jaw * 20,32,24);crack(new float[]{-40,-40,-24,-30,-10,-36,4,-24,20,-28},2.5f);crack(new float[]{28,-2,40,14,34,30});c.fillCol="#e8e2d0";c.beginPath();c.arc(0,98,16,0,TAU);c.fill();c.strokeCol="#a8842a";c.lineWidth=3;c.stroke();c.strokeCol="#222";c.lineWidth=2;c.beginPath();c.moveTo(0,98);c.lineTo(0,86);c.moveTo(0,98);c.lineTo(1,90);c.stroke();crack(new float[]{-8,90,2,100,10,104},1);}else {if(id == "moloch"){c.fillCol="#2a2c28";c.beginPath();c.moveTo(-110,112);c.lineTo(-96,64);c.lineTo(96,64);c.lineTo(110,112);c.closePath();c.fill();c.save();c.beginPath();c.rect(-96,74,192,14);c.clip();for(int x=-110;x < 110;x+=20){c.fillCol=col2;c.beginPath();c.moveTo(x,88);c.lineTo(x + 10,88);c.lineTo(x + 24,74);c.lineTo(x + 14,74);c.fill();}c.restore();foreach(var sx in new float[]{-1,1}){c.fillCol="#3a3a36";c.fillRect(sx * 86 - 9,-70,18,92);c.fillCol="#1a1a18";c.beginPath();c.ellipse(sx * 86,-70,9,4,0,0,TAU);c.fill();c.fillCol="rgba(60,60,60,.35)";c.beginPath();c.arc(sx * 86 + Mathf.Sin(t * 2) * 4,-88 - t * 20 % 20,8,0,TAU);c.fill();}c.fillCol=grad(0,-10,90,shadeS(col,0.25f),shadeS(col,-0.5f));rrect(c,-70,-86,140,150,18);c.fill();c.fillCol="#0c0c0c";rrect(c,-58,-74,116,112,12);c.fill();c.fillCol=grad(0,-20,60,"#f2ece0","#9a948a");c.beginPath();c.ellipse(0,-18,48,54,0,0,TAU);c.fill();c.fillCol="#0c0c0c";c.beginPath();c.moveTo(20,-72);c.lineTo(46,-50);c.lineTo(30,-44);c.lineTo(22,-56);c.closePath();c.fill();c.fillCol="#050505";c.beginPath();c.ellipse(-18,-30,9,7,0,0,TAU);c.ellipse(18,-30,9,7,0,0,TAU);c.fill();pin(-18,-30,3.5f);pin(18,-30,3.5f);c.strokeCol="#1a1414";c.lineWidth=4;c.beginPath();c.moveTo(-38,0);c.quadraticCurveTo(0,30,38,0);c.stroke();c.lineWidth=2;for(int i=-3;i <= 3;i++){var xx=i * 10;var yy=12 - Mathf.Abs(i) * 1.6f + ((i == 0 ? 3 : 0));c.beginPath();c.moveTo(xx,yy - 6);c.lineTo(xx,yy + 6);c.stroke();}crack(new float[]{-6,-72,-2,-40,6,-26,0,0,8,20},2.5f);c.strokeCol="#5a5c56";c.lineWidth=5;for(int x=-48;x <= 48;x+=24){c.beginPath();c.moveTo(x,-74);c.lineTo(x,38);c.stroke();}c.beginPath();c.moveTo(-58,-50);c.lineTo(58,-50);c.stroke();c.fillCol="#8a8a84";each(new[]{new float[]{-62,-78},new float[]{62,-78},new float[]{-62,56},new float[]{62,56}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,4,0,TAU);c.fill();});var jy=44 + jaw * 30;c.fillCol="#0a0606";c.fillRect(-50,40,100,jy - 36);teeth(-46,46,40,8,7,1,"#9a9a92");teeth(-46,46,jy + 4,8,7,-1,"#9a9a92");c.fillCol="#3a3c38";c.fillRect(-58,jy + 4,116,26);c.save();c.beginPath();c.rect(-58,jy + 10,116,14);c.clip();for(int x=-70;x < 70;x+=16){c.fillCol=col2;c.beginPath();c.moveTo(x,jy + 24);c.lineTo(x + 8,jy + 24);c.lineTo(x + 20,jy + 10);c.lineTo(x + 12,jy + 10);c.fill();}c.restore();}else {if(id == "springtrap"){c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-90,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(90,70,100,112);c.closePath();c.fill();blot(-56,90,12,"#1a1608");blot(48,84,9,"#1a1608");wire(-56,88,-6,20,"#8a2a20",2);wire(48,82,4,22,"#c8a830",2);c.fillCol="#2a2a26";c.fillRect(-14,40,28,26);c.strokeCol="#555";c.lineWidth=3;c.beginPath();c.moveTo(-8,40);c.lineTo(-8,66);c.moveTo(8,40);c.lineTo(8,66);c.stroke();c.save();c.translate(-36,-62);c.rotate(-0.22f + Mathf.Sin(t * 0.8f) * 0.03f);c.fillCol=grad(0,-70,60,shadeS(col,0.1f),shadeS(col,-0.45f));c.beginPath();c.moveTo(-18,0);c.quadraticCurveTo(-30,-80,-10,-150);c.quadraticCurveTo(4,-160,14,-146);c.quadraticCurveTo(22,-70,16,0);c.closePath();c.fill();c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.moveTo(-8,-6);c.quadraticCurveTo(-16,-80,-4,-136);c.quadraticCurveTo(6,-80,6,-6);c.closePath();c.fill();blot(2,-60,7,"#0e0c04");blot(-10,-104,5,"#0e0c04");c.restore();c.save();c.translate(34,-62);c.rotate(0.3f);c.fillCol=shadeS(col,-0.2f);c.beginPath();c.moveTo(-16,0);c.lineTo(-18,-34);c.lineTo(-10,-28);c.lineTo(-6,-46);c.lineTo(2,-34);c.lineTo(8,-44);c.lineTo(16,-30);c.lineTo(16,0);c.closePath();c.fill();wire(-6,-40,-10,-26,"#8a2a20",4);wire(2,-36,12,-30,"#2a4a8a",3);wire(8,-40,22,-14,"#c8a830",3);c.fillCol="#555";c.fillRect(-4,-44,6,10);c.restore();c.fillCol=grad(0,-12,80,shadeS(col,0.2f),shadeS(col,-0.5f));c.beginPath();c.ellipse(0,-10,74,70,0,0,TAU);c.fill();blot(-44,-40,11,"#1a1608");blot(46,8,9,"#1a1608");blot(24,-58,6,"#1a1608");wire(46,8,6,28,"#8a2a20",2);wire(-44,-38,-8,24,"#c8a830",2);c.fillCol="#0a0904";c.beginPath();c.ellipse(-26,-26,17,14,0.1f,0,TAU);c.ellipse(26,-26,17,14,-0.1f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.35f);c.beginPath();c.moveTo(-44,-38);c.quadraticCurveTo(-26,-46,-8,-34);c.lineTo(-10,-30);c.quadraticCurveTo(-26,-38,-44,-32);c.closePath();c.moveTo(44,-38);c.quadraticCurveTo(26,-46,8,-34);c.lineTo(10,-30);c.quadraticCurveTo(26,-38,44,-32);c.closePath();c.fill();pin(-26,-23,3.6f);pin(26,-23,3.6f);c.fillCol=grad(0,24,40,"#b8b070","#6a6430");c.beginPath();c.ellipse(0,20,40,24,0,0,TAU);c.fill();c.fillCol="#2a2410";c.beginPath();c.ellipse(0,6,8,5,0,0,TAU);c.fill();var jy=36 + jaw * 28;c.fillCol="#0a0804";c.beginPath();c.moveTo(-34,30);c.quadraticCurveTo(0,40,34,30);c.lineTo(30,jy + 6);c.quadraticCurveTo(0,jy + 14,-30,jy + 6);c.closePath();c.fill();teeth(-30,30,30,9,9,1,"#c8c4b0");teeth(-26,26,jy + 8,8,8,-1,"#c8c4b0");if(jaw > 0.2f){teeth(-20,20,36,6,6,1,"#8a8a80");}c.fillCol=shadeS(col,-0.25f);c.beginPath();c.ellipse(0,jy + 16,30,11,0,0,TAU);c.fill();crack(new float[]{-60,-4,-48,10,-54,24});crack(new float[]{10,-70,18,-56,12,-46});}else {if(id == "freddy"){c.fillCol=shadeS(col,-0.15f);c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-90,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(90,70,100,112);c.closePath();c.fill();c.fillCol="#0c0c0c";c.beginPath();c.moveTo(0,84);c.lineTo(-30,70);c.lineTo(-30,98);c.closePath();c.moveTo(0,84);c.lineTo(30,70);c.lineTo(30,98);c.closePath();c.fill();c.beginPath();c.arc(0,84,7,0,TAU);c.fill();c.save();c.translate(72,82);c.rotate(-0.5f);c.fillCol="#141414";c.fillRect(-6,-6,12,40);c.fillCol="#8a8a8a";c.beginPath();c.arc(0,-12,11,0,TAU);c.fill();c.strokeCol="#5a5a5a";c.lineWidth=1.5f;for(int i=-8;i <= 8;i+=4){c.beginPath();c.moveTo(-9,-12 + i);c.lineTo(9,-12 + i);c.stroke();}c.restore();c.fillCol=col;c.beginPath();c.arc(-60,-62,22,0,TAU);c.arc(60,-62,22,0,TAU);c.fill();c.fillCol=shadeS(col,-0.4f);c.beginPath();c.arc(-60,-62,11,0,TAU);c.arc(60,-62,11,0,TAU);c.fill();c.fillCol=grad(0,-8,80,lt,dk);c.beginPath();c.ellipse(0,-8,76,70,0,0,TAU);c.fill();c.fillCol="#0c0c0c";c.beginPath();c.ellipse(0,-70,40,8,0,0,TAU);c.fill();c.fillRect(-25,-118,50,48);c.beginPath();c.ellipse(0,-118,25,5,0,0,TAU);c.fill();c.fillCol="#2a2a2a";c.fillRect(-25,-82,50,7);c.fillCol="#0a0606";c.beginPath();c.ellipse(-25,-26,17,15,0,0,TAU);c.ellipse(25,-26,17,15,0,0,TAU);c.fill();c.fillCol="#d8d4c8";c.beginPath();c.ellipse(-25,-24,12,10,0,0,TAU);c.ellipse(25,-24,12,10,0,0,TAU);c.fill();eye(-25,-23,6);eye(25,-23,6);c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(-25,-38,14,7,0,PI,TAU);c.ellipse(25,-38,14,7,0,PI,TAU);c.fill();c.fillCol="#120a06";c.save();c.translate(-25,-46);c.rotate(0.18f);c.fillRect(-14,-3,28,6);c.restore();c.save();c.translate(25,-46);c.rotate(-0.18f);c.fillRect(-14,-3,28,6);c.restore();c.fillCol=grad(0,22,46,shadeS(col2,0.15f),shadeS(col2,-0.35f));c.beginPath();c.ellipse(0,20,46,28,0,0,TAU);c.fill();c.fillCol="#0c0806";c.beginPath();c.ellipse(0,4,13,8,0,0,TAU);c.fill();c.fillCol="rgba(255,255,255,.2)";c.beginPath();c.ellipse(-3,2,4,2,0,0,TAU);c.fill();c.fillCol="#3a2414";each(new[]{new float[]{-30,16},new float[]{-22,22},new float[]{-34,24},new float[]{30,16},new float[]{22,22},new float[]{34,24}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,2,0,TAU);c.fill();});var jy=34 + jaw * 28;c.fillCol="#0a0604";c.beginPath();c.moveTo(-34,30);c.quadraticCurveTo(0,40,34,30);c.lineTo(30,jy + 6);c.quadraticCurveTo(0,jy + 12,-30,jy + 6);c.closePath();c.fill();teeth(-30,30,30,8,7,1,"#e6e0c8");teeth(-26,26,jy + 8,7,6,-1,"#e6e0c8");c.fillCol=shadeS(col2,-0.1f);c.beginPath();c.ellipse(0,jy + 16,32,12,0,0,TAU);c.fill();blot(48,-30,6,"rgba(40,20,10,.5)");blot(-40,10,5,"rgba(40,20,10,.5)");crack(new float[]{40,-60,48,-46,42,-36});}}}}}}}
c.restore();
        }
        // [d_draw.js]
        public static void drawHunterFace__0(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
var h=or(chx,HMAP[id]);
if(id == "jason"){drawJasonFace(c,cx,cy,S * 0.95f,now() / 1000f,h,1,true);return;}
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var scared=mood == "scared";
var RR=mulberry(1234);
c.fillCol=h.col;
c.beginPath();
c.moveTo(-92,110);
c.quadraticCurveTo(-86,50,-40,40);
c.lineTo(40,40);
c.quadraticCurveTo(86,50,92,110);
c.closePath();
c.fill();
c.fillCol=shadeS(h.col,-0.3f);
c.beginPath();
c.moveTo(-26,40);
c.lineTo(0,74);
c.lineTo(26,40);
c.closePath();
c.fill();
if(id == "marina"){c.fillCol=h.col2;c.fillRect(-92,84,184,8);c.fillCol="#d8d8c8";c.fillRect(-92,92,184,3);c.fillCol=shadeS(h.col,-0.2f);c.fillRect(-46,40,12,70);c.fillRect(34,40,12,70);}
if(id == "artem"){c.fillCol="#d8d8d0";c.fillRect(-92,70,184,5);c.strokeCol="#1a1a1a";c.lineWidth=8;c.beginPath();c.moveTo(-60,44);c.lineTo(50,110);c.stroke();}
if(id == "rosa"){c.fillCol=h.col2;c.fillRect(-40,52,80,58);c.fillCol=shadeS(h.col2,-0.25f);c.fillRect(-40,52,80,6);c.fillRect(-30,40,8,16);c.fillRect(22,40,8,16);c.fillCol="#fff";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("ROSA",0,80);c.strokeCol="#8a6a40";c.lineWidth=7;c.beginPath();c.moveTo(70,110);c.lineTo(88,-40);c.stroke();c.fillCol="#d8d4c0";for(int i=0;i < 6;i++){c.beginPath();c.ellipse(80 + i * 2,-48 + i * 3,12,4,1.2f,0,TAU);c.fill();}}
if(id == "cassidy"){c.fillCol="#1a0c24";c.beginPath();c.moveTo(-92,110);c.quadraticCurveTo(-96,40,-48,36);c.lineTo(-30,110);c.closePath();c.moveTo(92,110);c.quadraticCurveTo(96,40,48,36);c.lineTo(30,110);c.closePath();c.fill();c.fillCol=h.col2;for(int i=0;i < 12;i++){var a=i * 2.3f;c.beginPath();c.arc(Mathf.Cos(a) * 60,80 + Mathf.Sin(a * 1.7f) * 20,1.8f,0,TAU);c.fill();}c.fillCol="#c8202a";c.beginPath();c.moveTo(0,46);c.lineTo(-16,38);c.lineTo(-16,54);c.closePath();c.moveTo(0,46);c.lineTo(16,38);c.lineTo(16,54);c.closePath();c.fill();}
if(id == "priest"){priestClothes(c,h);}
if(id == "lida"){c.fillCol="#d8d8c0";c.fillRect(-92,80,184,6);c.fillCol=h.col2;c.fillRect(-92,86,184,4);c.fillCol="#eee";c.fillRect(44,56,22,22);c.fillCol=h.col2;c.fillRect(52,59,6,16);c.fillRect(47,64,16,6);}
if(id == "gleb"){c.fillCol=h.col2;c.beginPath();c.ellipse(0,-8,70,80,0,0,TAU);c.fill();c.fillCol="#0c0e0c";c.beginPath();c.ellipse(0,-4,54,66,0,0,TAU);c.fill();c.strokeCol="#888";c.lineWidth=2;c.beginPath();c.moveTo(-16,44);c.lineTo(-18,80);c.moveTo(16,44);c.lineTo(18,80);c.stroke();}
if(id == "ksenia"){c.fillCol=h.hair;c.beginPath();c.ellipse(0,0,62,74,0,0,TAU);c.fill();c.fillRect(-62,0,26,70);c.fillRect(36,0,26,70);c.strokeCol="#2a2a2a";c.lineWidth=4;c.beginPath();c.moveTo(-40,42);c.lineTo(40,96);c.stroke();c.fillCol="#151515";c.fillRect(26,76,50,32);c.fillCol="#3a3a3a";c.beginPath();c.arc(51,92,12,0,TAU);c.fill();c.fillCol="#7aa";c.beginPath();c.arc(51,92,6,0,TAU);c.fill();}
if(id == "pavel"){c.fillCol="#b8b4a8";c.beginPath();c.moveTo(-20,40);c.lineTo(0,66);c.lineTo(20,40);c.closePath();c.fill();c.fillCol=h.col2;c.beginPath();c.moveTo(-60,64);c.lineTo(-44,60);c.lineTo(-40,76);c.lineTo(-52,84);c.lineTo(-62,76);c.closePath();c.fill();c.fillCol="#111";c.fillRect(48,70,14,34);c.fillCol="#e33";c.fillRect(52,66,3,6);}
c.fillCol=h.skin;
c.fillRect(-13,24,26,22);
c.fillCol="rgba(0,0,0,.18)";
c.fillRect(-13,24,26,8);
if(id == "priest"){priestNeck(c,h);}
var fg=c.createRadialGradient(-12,-20,6,0,-6,64);
fg.addColorStop(0,shadeS(h.skin,0.08f));
fg.addColorStop(1,shadeS(h.skin,-0.22f));
c.fillCol=fg;
c.beginPath();
c.ellipse(0,-6,44,54,0,0,TAU);
c.fill();
c.fillCol=shadeS(h.skin,-0.15f);
c.beginPath();
c.ellipse(-44,-4,7,11,0,0,TAU);
c.ellipse(44,-4,7,11,0,0,TAU);
c.fill();
c.fillCol=h.hair;
if(id == "marina"){c.beginPath();c.ellipse(0,-40,47,24,0,PI,TAU);c.fill();c.beginPath();c.moveTo(-46,-40);c.quadraticCurveTo(-52,-10,-44,10);c.lineTo(-40,-30);c.closePath();c.fill();c.beginPath();c.moveTo(-30,-58);c.quadraticCurveTo(-4,-46,24,-60);c.lineTo(30,-46);c.quadraticCurveTo(0,-36,-36,-44);c.closePath();c.fill();c.fillCol="#1a1a1a";c.fillRect(-46,-50,92,7);c.fillCol="#333";rrect(c,-12,-60,24,16,4);c.fill();c.fillCol="#fff3c0";c.beginPath();c.arc(0,-52,5,0,TAU);c.fill();}else {if(id == "artem"){c.beginPath();c.ellipse(0,-42,46,20,0,PI,TAU);c.fill();c.fillCol="#232326";c.beginPath();c.ellipse(0,-48,48,24,0,PI,TAU);c.fill();c.fillRect(-48,-50,96,8);c.fillCol="#18181a";c.beginPath();c.ellipse(26,-44,34,8,0.12f,0,TAU);c.fill();c.fillCol="rgba(30,20,15,.35)";for(int i=0;i < 40;i++){var a=PI * 0.15f + RR() * PI * 0.7f;var r=34 + RR() * 12;c.fillRect(Mathf.Cos(a) * r * 0.95f,6 + Mathf.Sin(a) * r * 0.7f,1.6f,1.6f);}}else {if(id == "lida"){c.beginPath();c.ellipse(0,-40,48,26,0,PI,TAU);c.fill();c.beginPath();c.arc(0,-70,18,0,TAU);c.fill();c.beginPath();c.moveTo(-46,-40);c.quadraticCurveTo(-48,-20,-42,-8);c.lineTo(-38,-36);c.closePath();c.moveTo(46,-40);c.quadraticCurveTo(48,-20,42,-8);c.lineTo(38,-36);c.closePath();c.fill();}else {if(id == "gleb"){c.beginPath();c.ellipse(0,-42,40,14,0,PI,TAU);c.fill();var sh=c.createLinearGradient(0,-60,0,0);sh.addColorStop(0,"rgba(0,0,0,.6)");sh.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=sh;c.beginPath();c.ellipse(0,-6,44,54,0,0,TAU);c.fill();c.fillCol="rgba(20,15,10,.35)";for(int i=0;i < 50;i++){var a=PI * 0.12f + RR() * PI * 0.76f;var r=30 + RR() * 16;c.fillRect(Mathf.Cos(a) * r,4 + Mathf.Sin(a) * r * 0.75f,1.6f,1.6f);}c.strokeCol="rgba(120,60,50,.7)";c.lineWidth=2;c.beginPath();c.moveTo(24,-2);c.lineTo(34,16);c.stroke();}else {if(id == "ksenia"){c.beginPath();c.ellipse(0,-34,50,32,0,PI,TAU);c.fill();c.beginPath();c.moveTo(-50,-34);c.quadraticCurveTo(-10,-50,20,-62);c.quadraticCurveTo(-6,-36,-44,-20);c.closePath();c.fill();c.fillCol="#c9a227";c.beginPath();c.arc(-46,10,3,0,TAU);c.arc(46,10,3,0,TAU);c.fill();}else {if(id == "priest"){priestHair(c,h,RR);}else {if(id == "rosa"){c.beginPath();c.ellipse(0,-38,50,28,0,PI,TAU);c.fill();c.beginPath();c.ellipse(-42,-6,12,30,0,0,TAU);c.ellipse(42,-6,12,30,0,0,TAU);c.fill();c.fillCol="#c8323a";c.beginPath();c.ellipse(0,-46,50,20,0,PI,TAU);c.fill();c.fillRect(-50,-48,100,8);c.beginPath();c.moveTo(40,-46);c.lineTo(62,-62);c.lineTo(58,-40);c.closePath();c.fill();c.fillCol="#fff";for(int i=0;i < 7;i++){c.beginPath();c.arc(-40 + i * 13,-52 + i % 2 * 6,2.2f,0,TAU);c.fill();}}else {if(id == "cassidy"){c.beginPath();c.ellipse(0,-36,50,28,0,PI,TAU);c.fill();c.beginPath();c.moveTo(-48,-36);c.quadraticCurveTo(-64,20,-46,60);c.lineTo(-34,-10);c.closePath();c.moveTo(48,-36);c.quadraticCurveTo(64,20,46,60);c.lineTo(34,-10);c.closePath();c.fill();c.save();c.translate(14,-58);c.rotate(0.18f);c.fillCol="#111";c.fillRect(-34,-4,68,8);c.fillRect(-22,-44,44,42);c.fillCol=h.col2;c.fillRect(-22,-12,44,7);c.restore();}else {if(id == "pavel"){c.beginPath();c.fillRect(-46,-30,8,26);c.fillRect(38,-30,8,26);c.fillCol="#1a2236";c.beginPath();c.ellipse(0,-50,54,24,0,PI,TAU);c.fill();c.fillRect(-54,-52,108,10);c.fillCol="#0c0c10";c.beginPath();c.ellipse(0,-40,58,10,0,0,PI);c.fill();c.fillCol=h.col2;c.beginPath();c.moveTo(0,-74);c.lineTo(10,-66);c.lineTo(6,-56);c.lineTo(-6,-56);c.lineTo(-10,-66);c.closePath();c.fill();c.strokeCol="rgba(90,50,30,.35)";c.lineWidth=1.5f;c.beginPath();c.moveTo(-30,-22);c.lineTo(-14,-24);c.moveTo(14,-24);c.lineTo(30,-22);c.moveTo(-36,4);c.quadraticCurveTo(-30,8,-28,2);c.moveTo(36,4);c.quadraticCurveTo(30,8,28,2);c.stroke();}}}}}}}}}
float ey=-8;var eh=(T(scared) ? 8 : 5.5f);
c.fillCol="rgba(60,30,40,.18)";
c.beginPath();
c.ellipse(-17,ey + 6,11,5,0,0,TAU);
c.ellipse(17,ey + 6,11,5,0,0,TAU);
c.fill();
c.fillCol="#ece8e0";
c.beginPath();
c.ellipse(-17,ey,10,eh,0,0,TAU);
c.ellipse(17,ey,10,eh,0,0,TAU);
c.fill();
c.fillCol=(id == "priest" ? or(h.eye,"#6f93b8") : ((id == "lida" || id == "marina") ? "#3a5a4a" : "#3a2a1a"));
c.beginPath();
c.arc(-16,ey + 0.5f,4.2f,0,TAU);
c.arc(18,ey + 0.5f,4.2f,0,TAU);
c.fill();
c.fillCol="#0a0a0a";
c.beginPath();
c.arc(-16,ey + 0.5f,2,0,TAU);
c.arc(18,ey + 0.5f,2,0,TAU);
c.fill();
c.strokeCol=shadeS(h.skin,-0.45f);
c.lineWidth=1.6f;
c.beginPath();
c.ellipse(-17,ey,10,eh,0,PI * 1.05f,PI * 1.95f);
c.stroke();
c.beginPath();
c.ellipse(17,ey,10,eh,0,PI * 1.05f,PI * 1.95f);
c.stroke();
if(id == "priest"){priestFace(c,h,ey,RR);}else {c.strokeCol=(id == "pavel" ? "#8a8a8a" : shadeS(h.hair,-0.1f));c.lineWidth=(id == "pavel" ? 5 : 4);c.beginPath();if(T(scared)){c.moveTo(-28,-22);c.lineTo(-8,-26);c.moveTo(28,-22);c.lineTo(8,-26);}else {c.moveTo(-28,-22);c.lineTo(-8,-21);c.moveTo(28,-22);c.lineTo(8,-21);}c.stroke();}
c.strokeCol=shadeS(h.skin,-0.35f);
c.lineWidth=2;
c.beginPath();
c.moveTo(-2,-4);
c.lineTo(-5,12);
c.lineTo(2,13);
c.stroke();
if(id == "pavel"){c.fillCol="#9a9a9a";c.beginPath();c.moveTo(-20,22);c.quadraticCurveTo(0,12,20,22);c.quadraticCurveTo(0,20,-20,22);c.fill();c.fillRect(-18,18,36,5);}
c.strokeCol="#5a2a24";
c.lineWidth=2.5f;
c.beginPath();
if(T(scared)){c.ellipse(0,27,7,5,0,0,TAU);}else {if(id == "priest"){c.moveTo(-11,28);c.quadraticCurveTo(0,25,11,28);}else {c.moveTo(-11,26);c.lineTo(11,26);}}
c.stroke();
c.restore();
        }
        // [d2_art.js]
        public static void chevron(Cv c, float x, float y, float s, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(or(rot,0));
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
        public static void drawJasonFace(Cv c, float cx, float cy, float S, float t, Ch ch, float glow, bool surv)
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
if(!T(surv)){c.save();c.translate(82,58);c.rotate(-0.32f);c.fillCol="#2a1a10";c.fillRect(-6,0,12,40);c.fillCol="#4a3020";c.fillRect(-7,-4,14,6);var bg=c.createLinearGradient(-8,0,10,0);bg.addColorStop(0,"#7a8088");bg.addColorStop(0.5f,"#c8ccd2");bg.addColorStop(1,"#8a9098");c.fillCol=bg;c.beginPath();c.moveTo(-7,-4);c.lineTo(-10,-128);c.quadraticCurveTo(4,-140,12,-120);c.lineTo(7,-4);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.45)";c.fillRect(-6,-118,2.5f,108);c.restore();}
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
var @base=or(ch.@base,KMAP[id]);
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
each(pr,(x,i)=>{var g=c.createRadialGradient(x - 6,-24,4,x,-8,52);g.addColorStop(0,"#ffa040");g.addColorStop(1,(T(i % 2) ? "#a8460c" : "#b8520e"));c.fillCol=g;c.beginPath();c.ellipse(x,-8,(i == 2 ? 40 : 30),64,0,0,TAU);c.fill();});
c.strokeCol="rgba(90,30,0,.5)";
c.lineWidth=2;
each(pr,(x)=>{c.beginPath();c.ellipse(x,-8,8,62,0,0,TAU);c.stroke();});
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
void carve(Action draw){c.fillCol="#1a0800";draw();c.fill();c.save();c.globalAlpha=GA * fl;c.fillCol=glowc;c.shadowColor=glowc;c.shadowBlur=14;draw();c.fill();c.restore();}
carve(()=>{c.beginPath();c.moveTo(-38,-16);c.lineTo(-10,-16);c.lineTo(-24,-42);c.closePath();c.moveTo(38,-16);c.lineTo(10,-16);c.lineTo(24,-42);c.closePath();});
carve(()=>{c.beginPath();c.moveTo(-6,-2);c.lineTo(6,-2);c.lineTo(0,-12);c.closePath();});
float my=14;var mh=12 + jaw * 16;
carve(()=>{c.beginPath();c.moveTo(-40,my);c.lineTo(-28,my + 6);c.lineTo(-20,my);c.lineTo(-10,my + 8);c.lineTo(0,my);c.lineTo(10,my + 8);c.lineTo(20,my);c.lineTo(28,my + 6);c.lineTo(40,my);c.lineTo(30,my + mh);c.lineTo(18,my + mh - 6);c.lineTo(6,my + mh + 2);c.lineTo(-6,my + mh - 6);c.lineTo(-18,my + mh + 2);c.lineTo(-30,my + mh);c.closePath();});
c.restore();
        }
        // [d2_art.js]
        public static void skinPortraitFX__0(Cv c, string fx, float w, float h, float t, Ch ch)
        {
if(!T(fx)){return;}
var R=mulberry(77);
c.save();
if(fx == "rust"){for(int i=0;i < 14;i++){c.fillCol="rgba(" + (((int)(120 + R() * 40))) + "," + (((int)(50 + R() * 30))) + ",20," + (0.18f + R() * 0.2f) + ")";c.beginPath();c.arc(w * (0.25f + R() * 0.5f),h * (0.2f + R() * 0.6f),w * (0.015f + R() * 0.04f),0,TAU);c.fill();}}else {if(fx == "neon"){c.globalCompositeOperation="lighter";var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.3f,w / 2f,h / 2f,w * 0.62f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,hexA(ch.col2,0.35f + 0.15f * Mathf.Sin(t * 4)));c.fillCol=g;c.fillRect(0,0,w,h);c.strokeCol=hexA(ch.col2,0.7f);c.lineWidth=w * 0.012f;c.beginPath();c.arc(w / 2f,h / 2f,w * 0.44f,-2.6f,-0.6f);c.stroke();}else {if(fx == "ghost"){var g=c.createLinearGradient(0,h,0,h * 0.4f);g.addColorStop(0,"rgba(200,230,255,.35)");g.addColorStop(1,"rgba(200,230,255,0)");c.fillCol=g;c.fillRect(0,0,w,h);for(int i=0;i < 5;i++){c.fillCol="rgba(220,240,255,.12)";c.beginPath();c.ellipse(w * R(),h * (0.6f + R() * 0.4f) + Mathf.Sin(t + i) * 3,w * 0.12f,h * 0.04f,0,0,TAU);c.fill();}}else {if(fx == "gold"){c.globalCompositeOperation="lighter";var g=c.createLinearGradient(0,0,w,h);var p=t * 0.3f % 1;g.addColorStop(Mathf.Max(0,p - 0.1f),"rgba(255,220,120,0)");g.addColorStop(p,"rgba(255,230,150,.25)");g.addColorStop(Mathf.Min(1,p + 0.1f),"rgba(255,220,120,0)");c.fillCol=g;c.fillRect(0,0,w,h);c.fillCol="#fff6c0";for(int i=0;i < 5;i++){var s=w * 0.02f * (0.6f + 0.4f * Mathf.Sin(t * 3 + i));var x=w * (0.15f + R() * 0.7f);var y=h * (0.1f + R() * 0.7f);c.beginPath();c.moveTo(x,y - s * 2);c.lineTo(x + s * 0.4f,y);c.lineTo(x,y + s * 2);c.lineTo(x - s * 0.4f,y);c.closePath();c.moveTo(x - s * 2,y);c.lineTo(x,y + s * 0.4f);c.lineTo(x + s * 2,y);c.lineTo(x,y - s * 0.4f);c.fill();}}else {if(fx == "night"){var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.25f,w / 2f,h / 2f,w * 0.7f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(120,0,10,.5)");c.fillCol=g;c.fillRect(0,0,w,h);c.strokeCol="rgba(255,40,50,.5)";c.lineWidth=w * 0.008f;for(int i=0;i < 3;i++){c.beginPath();var x=w * (0.2f + R() * 0.6f);var y=h * 0.05f;c.moveTo(x,y);for(int k=0;k < 4;k++){x+=(R() - 0.5f) * w * 0.12f;y+=h * 0.06f;c.lineTo(x,y);}c.stroke();}}else {if(fx == "carn"){var cols=new string[]{"#ff4a8a","#ffe14a","#4affd8","#8a6aff","#ff8a2a"};for(int i=0;i < 26;i++){c.fillCol=cols[(int)(i % 5)];c.save();c.translate(w * R(),(h * R() + t * 12 * (0.5f + R())) % h);c.rotate(R() * 3 + t);c.fillRect(-w * 0.012f,-w * 0.006f,w * 0.024f,w * 0.012f);c.restore();}}else {if(fx == "shadow"){var g=c.createRadialGradient(w / 2f,h * 0.45f,w * 0.2f,w / 2f,h / 2f,w * 0.6f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(10,8,30,.7)");c.fillCol=g;c.fillRect(0,0,w,h);}else {if(fx == "gear"){c.fillCol="rgba(216,176,96,.55)";each(new[]{new float[]{0.12f,0.14f,0.08f,1},new float[]{0.88f,0.16f,0.06f,-1},new float[]{0.1f,0.86f,0.06f,-1}},(_p0)=>{var (x,y,r,d)=_p0;gearShape(c,w * x,h * y,w * r,10,t * d);});}}}}}}}}
c.restore();
        }
        // [d2_art.js]
        public static void gearShape(Cv c, float x, float y, float r, float n, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(or(rot,0));
c.beginPath();
for(int i=0;i < n * 2;i++){var a=(float)i / (n * 2) * TAU;var rr=(T(i % 2) ? r : r * 0.78f);c.lineTo(Mathf.Cos(a) * rr,Mathf.Sin(a) * rr);c.lineTo(Mathf.Cos(a + (float)TAU / (n * 2)) * rr,Mathf.Sin(a + (float)TAU / (n * 2)) * rr);}
c.closePath();
c.fill();
c.globalCompositeOperation="destination-out";
c.beginPath();
c.arc(0,0,r * 0.3f,0,TAU);
c.fill();
c.restore();
        }
        // [d2_art.js]
        public static void skinTopFX__0(Cv c, Ent e, float t)
        {
var fx=e.ch.fx;
if(((!T(fx) || fx == "shadow") || fx == "pumpkin")){return;}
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
        public static void drawJasonTop(Cv c, Ent e, float t, bool surv)
        {
var ch=e.ch;var x=e.x;var y=e.y;
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,5,(T(surv) ? 14 : 18),(T(surv) ? 10 : 12),0,0,TAU);
c.fill();
c.rotate(e.face);
var k=(T(surv) ? 0.78f : 1);
c.scaleBy(k,k);
var step=(T(e.moving) ? Mathf.Sin(t * ((T(surv) ? 12 : 7))) * 4 : 0);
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
if(!T(surv)){c.fillCol="#2a1a10";c.fillRect(8,10,6,4);c.fillCol="#b8bcc2";c.beginPath();c.moveTo(13,10);c.lineTo(34,9);c.quadraticCurveTo(37,12,33,15);c.lineTo(13,14);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.5)";c.fillRect(15,10.5f,16,1);}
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
if(!T(surv)){glowDot(c,10,-3.2f,1.1f,ch.eye,(e.stun > 0 ? 0.3f : 0.6f));glowDot(c,10,3.2f,1.1f,ch.eye,(e.stun > 0 ? 0.3f : 0.6f));}
c.restore();
if((!T(surv) && e.stun > 0)){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}
if((!T(surv) && T(e.carry))){drawCarried(c,e,t);}
        }
        // [d3_v31art.js]
        public static void blob(Cv c, float x, float y, float r, string col, float seed)
        {
c.fillCol=col;
c.beginPath();
for(int i=0;i < 10;i++){var a=i / 10f * TAU;var rr=r * (0.72f + 0.28f * Mathf.Sin(i * 2.3f + (or(seed,x))));c.lineTo(x + Mathf.Cos(a) * rr,y + Mathf.Sin(a) * rr);}
c.closePath();
c.fill();
        }
        // [d3_v31art.js]
        public static void drawNewKillTop__0(Cv c, Killer k, float t)
        {
var ch=k.ch;var id=ch.id;var col=ch.col;var col2=ch.col2;
var eyeA=(k.stun > 0 ? 0.3f : 1);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,(id == "spinner" ? 24 : 19),(id == "spinner" ? 20 : 13),0,0,TAU);
c.fill();
var jit=(T(k.moving) ? Mathf.Sin(t * 20) * 0.04f : 0);
c.rotate(k.face + jit);
var step=(T(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
if(id == "hippo86"){c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-12,7,5,0,0,TAU);c.ellipse(-step,12,7,5,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-4,0,15,17,0,0,TAU);c.fill();c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(-7,0,9,13,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(4,-5);c.lineTo(9,0);c.lineTo(4,5);c.closePath();c.fill();c.fillCol=shadeS(col,0.1f);c.beginPath();c.ellipse(10,0,10,11,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.25f);c.beginPath();c.ellipse(17,0,7,9,0,0,TAU);c.fill();c.fillCol="#2a2a34";c.beginPath();c.arc(21,-3,1.4f,0,TAU);c.arc(21,3,1.4f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.arc(5,-9,3,0,TAU);c.arc(5,9,3,0,TAU);c.fill();if((k.powCd <= 0 && !T(k.carry))){c.strokeCol="#6a4a2a";c.lineWidth=2.5f;c.beginPath();c.moveTo(0,12);c.lineTo(12,20);c.stroke();c.fillCol="#bfc4cc";c.beginPath();c.moveTo(11,17);c.lineTo(17,16);c.lineTo(14,24);c.closePath();c.fill();}glowDot(c,10,-5,1.6f,ch.eye,eyeA);glowDot(c,10,5,1.6f,ch.eye,eyeA);return;}
if(id == "catdog"){var merged=k.mergeT > 0;var cat=(k.half == "cat" && !T(merged));if(T(cat)){c.strokeCol=shadeS(col2,-0.2f);c.lineWidth=3;c.lineCap="round";c.beginPath();c.moveTo(-10,0);c.quadraticCurveTo(-20,-8 + Mathf.Sin(t * 4) * 4,-24,4);c.stroke();c.lineCap="butt";c.fillCol=shadeS(col2,-0.4f);c.beginPath();c.ellipse(step * 0.7f,-7,4,3,0,0,TAU);c.ellipse(-step * 0.7f,7,4,3,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(-3,0,10,10,0,0,TAU);c.fill();c.fillCol=shadeS(col2,0.15f);c.beginPath();c.arc(8,0,7,0,TAU);c.fill();c.beginPath();c.moveTo(6,-5);c.lineTo(4,-12);c.lineTo(10,-6);c.closePath();c.moveTo(6,5);c.lineTo(4,12);c.lineTo(10,6);c.closePath();c.fill();c.fillCol="#050405";c.beginPath();c.ellipse(11,-2.6f,1.8f,1.4f,0,0,TAU);c.ellipse(11,2.6f,1.8f,1.4f,0,0,TAU);c.fill();c.strokeCol="rgba(230,220,230,.5)";c.lineWidth=0.7f;c.beginPath();c.moveTo(14,-1);c.lineTo(19,-4);c.moveTo(14,1);c.lineTo(19,4);c.stroke();return;}c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-9,6,4,0,0,TAU);c.ellipse(-step,9,6,4,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-3,0,13,13,0,0,TAU);c.fill();c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(-6,0,7,9,0,0,TAU);c.fill();c.strokeCol=shadeS(col,-0.3f);c.lineWidth=3;c.beginPath();c.moveTo(-14,0);c.lineTo(-20,Mathf.Sin(t * 10) * 4);c.stroke();c.fillCol=shadeS(col,0.12f);c.beginPath();c.arc(9,(T(merged) ? -5 : 0),8,0,TAU);c.fill();c.fillCol=shadeS(col,0.25f);c.beginPath();c.ellipse(16,(T(merged) ? -5 : 0),5,5,0,0,TAU);c.fill();c.fillCol="#1a1010";c.beginPath();c.arc(20,(T(merged) ? -5 : 0),1.8f,0,TAU);c.fill();c.fillCol="#3a3a40";c.fillRect(5,((T(merged) ? -5 : 0)) - 9,3,3);c.fillRect(5,((T(merged) ? -5 : 0)) + 6,3,3);c.strokeCol="#aa7a3a";c.lineWidth=0.8f;c.beginPath();c.moveTo(6,((T(merged) ? -5 : 0)) - 9);c.lineTo(3,((T(merged) ? -5 : 0)) - 12);c.stroke();glowDot(c,12,((T(merged) ? -5 : 0)) - 3,1.5f,ch.eye,eyeA);glowDot(c,12,((T(merged) ? -5 : 0)) + 3,1.5f,ch.eye,eyeA);if(T(merged)){c.fillCol=col2;c.beginPath();c.arc(8,8,6.5f,0,TAU);c.fill();c.beginPath();c.moveTo(6,4);c.lineTo(4,-1);c.lineTo(10,3);c.closePath();c.moveTo(6,12);c.lineTo(4,17);c.lineTo(10,13);c.closePath();c.fill();c.fillCol="#050405";c.beginPath();c.arc(11,6.5f,1.4f,0,TAU);c.arc(11,10,1.4f,0,TAU);c.fill();c.strokeCol="rgba(255,207,74,.6)";c.setLineDash(new float[]{3,3});c.lineWidth=1.2f;c.beginPath();c.arc(0,0,22,0,TAU);c.stroke();c.setLineDash(new List<object>());}return;}
if(id == "spinner"){c.strokeCol=shadeS(col,-0.1f);c.lineWidth=2.4f;c.lineCap="round";for(int i=0;i < 8;i++){var side=(i < 4 ? -1 : 1);var j=i % 4;var @base=-0.9f + j * 0.6f;var sw=(T(k.moving) ? Mathf.Sin(t * 12 + i * 1.7f) * 0.25f : 0);var a=side * (PI / 2f) + side * @base * 0.9f + sw;var kx=Mathf.Cos(a) * 14;var ky=Mathf.Sin(a) * 14;var a2=a + side * 0.5f;c.beginPath();c.moveTo(Mathf.Cos(a) * 6,Mathf.Sin(a) * 6);c.lineTo(kx,ky);c.lineTo(kx + Mathf.Cos(a2) * 10,ky + Mathf.Sin(a2) * 10);c.stroke();}c.lineCap="butt";c.fillCol=col;c.beginPath();c.ellipse(-6,0,11,9,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.2f);c.beginPath();c.ellipse(-8,0,5,4,0,0,TAU);c.fill();c.fillCol="#ff4ad0";c.globalAlpha=0.5f;c.fillRect(-10,-1,6,2);c.globalAlpha=1;c.fillCol=shadeS(col,0.15f);c.beginPath();c.arc(7,0,7,0,TAU);c.fill();c.strokeCol=col2;c.lineWidth=1.6f;c.beginPath();c.moveTo(13,-3);c.lineTo(17,-2);c.moveTo(13,3);c.lineTo(17,2);c.stroke();foreach(var (ex,ey,r) in new[]{new float[]{10,-2.5f,1.3f},new float[]{10,2.5f,1.3f},new float[]{8,-4.5f,0.9f},new float[]{8,4.5f,0.9f},new float[]{11.5f,-0.8f,0.8f},new float[]{11.5f,0.8f,0.8f},new float[]{6,-5.5f,0.7f},new float[]{6,5.5f,0.7f}}){glowDot(c,ex,ey,r,ch.eye,eyeA);}c.strokeCol="rgba(220,210,240,.35)";c.lineWidth=0.7f;c.beginPath();c.moveTo(-17,0);c.lineTo(-30,Mathf.Sin(t * 2) * 3);c.stroke();return;}
if(id == "grimy"){c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-8,5,3.5f,0,0,TAU);c.ellipse(-step,8,5,3.5f,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.moveTo(-10,0);c.quadraticCurveTo(-22,-10 + Mathf.Sin(t * 5) * 3,-28,-2 + Mathf.Sin(t * 5) * 4);c.quadraticCurveTo(-24,6,-10,4);c.closePath();c.fill();c.fillCol="#f3e0c0";c.beginPath();c.arc(-27,-2 + Mathf.Sin(t * 5) * 4,2.6f,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-2,0,12,10,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.1f);c.beginPath();c.moveTo(4,-7);c.quadraticCurveTo(14,-6,21,0);c.quadraticCurveTo(14,6,4,7);c.closePath();c.fill();c.fillCol="#1a0e08";c.beginPath();c.arc(21,0,1.7f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.15f);c.beginPath();c.moveTo(4,-6);c.lineTo(1,-13);c.lineTo(8,-7);c.closePath();c.moveTo(4,6);c.lineTo(1,13);c.lineTo(8,7);c.closePath();c.fill();blob(c,-5,-5,5,col2,1);blob(c,-1,6,4,col2,2);blob(c,-14,-1,4,col2,3);blob(c,7,4,3,shadeS(col2,-0.1f),4);glowDot(c,10,-3,1.5f,ch.eye,eyeA);c.fillCol=col2;c.beginPath();c.arc(10,3,2.4f,0,TAU);c.fill();return;}
if(id == "dolly"){c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.ellipse(step * 0.6f,-6,4,3,0,0,TAU);c.ellipse(-step * 0.6f,6,4,3,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();for(int i=0;i < 12;i++){var a=i / 12f * TAU;var r=13 + ((T(i % 2) ? 1.5f : -0.5f)) + Mathf.Sin(t * 3 + i) * 0.4f;c.lineTo(Mathf.Cos(a) * r - 2,Mathf.Sin(a) * r);}c.closePath();c.fill();c.fillCol="#f4ece4";c.beginPath();c.ellipse(-2,0,6,8,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.arc(4,0,7,0,TAU);c.fill();c.fillCol="#3a2418";c.beginPath();c.arc(2,0,7.4f,PI * 0.5f,PI * 1.5f);c.fill();c.beginPath();c.ellipse(-4,-5,3,4,0.4f,0,TAU);c.ellipse(-4,5,3,4,-0.4f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(-1,0);c.lineTo(-6,-4);c.lineTo(-6,4);c.closePath();c.fill();c.strokeCol="rgba(90,70,70,.6)";c.lineWidth=0.6f;c.beginPath();c.moveTo(6,-5);c.lineTo(8,-1);c.lineTo(7,2);c.stroke();if(k.count > 0){c.strokeCol="#5a3a3a";c.lineWidth=1;c.beginPath();c.moveTo(8,-4);c.lineTo(10,-2);c.moveTo(8,4);c.lineTo(10,2);c.stroke();}else {glowDot(c,9,-2.5f,1.5f,ch.eye,eyeA);glowDot(c,9,2.5f,1.5f,ch.eye,eyeA);}return;}
        }
        // [d3_v31art.js]
        public static void drawNewAnimFace__0(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var col=ch.col;var col2=ch.col2;var dk=shadeS(col,-0.45f);var lt=shadeS(col,0.25f);
Grad grad(float x,float y,float r,string a,string b){var g=c.createRadialGradient(x - r * 0.3f,y - r * 0.4f,r * 0.1f,x,y,r * 1.1f);g.addColorStop(0,a);g.addColorStop(1,b);return g;}
void pin(float x,float y,float r,float a=float.NaN){var g=c.createRadialGradient(x,y,0,x,y,r * 3);g.addColorStop(0,ch.eye);g.addColorStop(0.3f,hexA(ch.eye,0.6f));g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 3,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x,y,r * 0.45f,0,TAU);c.fill();c.globalAlpha=1;}
void crack(float[] pts,float w=float.NaN,string colC=null){c.strokeCol=or(colC,"rgba(0,0,0,.55)");c.lineWidth=or(w,2);c.beginPath();c.moveTo(pts[0],pts[1]);for(int i=2;i < len(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}c.stroke();}
if(id == "hippo86"){c.save();c.rotate(-0.5f);c.fillCol="#5a3a20";c.fillRect(64,-40,9,130);c.fillCol="#aeb4bc";c.beginPath();c.moveTo(60,-44);c.quadraticCurveTo(104,-62,108,-20);c.lineTo(73,-12);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.35)";c.fillRect(80,-44,20,3);c.restore();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-50,48);c.lineTo(50,48);c.quadraticCurveTo(90,56,96,112);c.closePath();c.fill();c.fillCol=col2;c.beginPath();c.moveTo(0,58);c.lineTo(-30,44);c.lineTo(-30,74);c.closePath();c.moveTo(0,58);c.lineTo(30,44);c.lineTo(30,74);c.closePath();c.fill();c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.arc(0,58,7,0,TAU);c.fill();c.fillCol=dk;c.beginPath();c.ellipse(-50,-78,15,13,-0.4f,0,TAU);c.ellipse(50,-78,15,13,0.4f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(-50,-78,7,6,-0.4f,0,TAU);c.ellipse(50,-78,7,6,0.4f,0,TAU);c.fill();c.fillCol=grad(0,-40,74,lt,dk);c.beginPath();c.ellipse(0,-40,66,52,0,0,TAU);c.fill();c.fillCol=grad(0,20,70,shadeS(col,0.35f),shadeS(col,-0.25f));c.beginPath();c.ellipse(0,18 + jaw * 4,76,44 + jaw * 6,0,0,TAU);c.fill();c.fillCol="#24202a";c.beginPath();c.ellipse(-22,-2,8,6,0.3f,0,TAU);c.ellipse(22,-2,8,6,-0.3f,0,TAU);c.fill();c.fillCol="#120a10";c.beginPath();c.ellipse(0,34 + jaw * 10,44,8 + jaw * 16,0,0,PI);c.fill();c.fillCol="#e8e0cc";c.fillRect(-30,34,10,8 + jaw * 4);c.fillRect(20,34,10,8 + jaw * 4);c.fillCol=col2;c.globalAlpha=0.5f;c.beginPath();c.ellipse(-52,10,12,8,0,0,TAU);c.ellipse(52,10,12,8,0,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#0b080c";c.beginPath();c.ellipse(-24,-50,13,11,0,0,TAU);c.ellipse(24,-50,13,11,0,0,TAU);c.fill();c.fillCol=dk;c.fillRect(-38,-64,28,8);c.fillRect(10,-64,28,8);pin(-24,-50,4.2f);pin(24,-50,4.2f);crack(new float[]{-10,-90,-4,-70,-14,-58});crack(new float[]{40,-30,52,-16,46,0},1.5f);crack(new float[]{-58,-30,-46,-20,-50,-6},1.5f);c.fillCol="rgba(255,255,255,.08)";c.beginPath();c.ellipse(-20,-70,24,10,-0.3f,0,TAU);c.fill();}else {if(id == "catdog"){c.save();c.beginPath();c.rect(-120,-130,120,260);c.clip();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-40,48);c.lineTo(0,48);c.lineTo(0,112);c.closePath();c.fill();c.fillCol="#3a3a40";c.fillRect(-66,-86,16,14);c.fillRect(-44,-96,14,14);c.strokeCol="#aa7a3a";c.lineWidth=2;c.beginPath();c.moveTo(-60,-86);c.quadraticCurveTo(-70,-100,-64,-108);c.moveTo(-38,-96);c.lineTo(-34,-110);c.stroke();c.fillCol=grad(-20,-24,80,lt,dk);c.beginPath();c.ellipse(0,-24,66,70,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.3f);c.beginPath();c.ellipse(-14,26,40,30,0,0,TAU);c.fill();c.fillCol="#1a1010";c.beginPath();c.ellipse(-6,8,14,10,0,0,TAU);c.fill();c.fillCol="#120a0a";c.beginPath();c.ellipse(-10,44 + jaw * 6,26,6 + jaw * 12,0,0,PI);c.fill();c.fillCol="#e8e0cc";for(int i=0;i < 4;i++){c.fillRect(-32 + i * 8,44,5,6 + jaw * 3);}c.fillCol="#0b080c";c.beginPath();c.ellipse(-28,-34,14,12,0,0,TAU);c.fill();pin(-28,-34,4.6f);crack(new float[]{-50,-60,-40,-48,-46,-34},1.5f);c.restore();c.save();c.beginPath();c.rect(0,-130,120,260);c.clip();var cc=col2;var cdk=shadeS(col2,-0.45f);var clt=shadeS(col2,0.3f);c.fillCol=shadeS(cc,-0.3f);c.beginPath();c.moveTo(96,112);c.quadraticCurveTo(90,56,40,48);c.lineTo(0,48);c.lineTo(0,112);c.closePath();c.fill();c.fillCol=cdk;c.beginPath();c.moveTo(18,-70);c.lineTo(58,-128);c.lineTo(66,-56);c.closePath();c.fill();c.fillCol="#d88a9a";c.beginPath();c.moveTo(30,-72);c.lineTo(55,-112);c.lineTo(58,-64);c.closePath();c.fill();c.fillCol=grad(20,-24,80,clt,cdk);c.beginPath();c.ellipse(0,-20,64,64,0,0,TAU);c.fill();c.strokeCol=shadeS(cc,-0.6f);c.lineWidth=4;for(int i=0;i < 3;i++){c.beginPath();c.moveTo(40 + i * 6,-70 + i * 10);c.lineTo(58 + i * 2,-60 + i * 12);c.stroke();}c.fillCol="#030203";c.beginPath();c.ellipse(28,-34,14,12,0,0,TAU);c.fill();c.strokeCol="#5a4a50";c.lineWidth=1.5f;c.beginPath();c.ellipse(28,-34,14,12,0,0,TAU);c.stroke();c.strokeCol="#8a7a80";c.lineWidth=1.2f;for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(18,-40 + i * 6);c.lineTo(38,-28 + i * 6);c.stroke();}c.fillCol="#d88a9a";c.beginPath();c.moveTo(4,4);c.lineTo(16,4);c.lineTo(10,12);c.closePath();c.fill();c.strokeCol="#120a0a";c.lineWidth=2.5f;c.beginPath();c.moveTo(10,12);c.lineTo(10,20);c.quadraticCurveTo(20,30 + jaw * 8,32,22);c.stroke();c.strokeCol="rgba(230,220,230,.7)";c.lineWidth=1.2f;for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(34,12 + i * 5);c.lineTo(80,4 + i * 10);c.stroke();}c.restore();c.strokeCol="#2a2028";c.lineWidth=3;c.setLineDash(new float[]{6,5});c.beginPath();c.moveTo(0,-100);c.lineTo(0,60);c.stroke();c.setLineDash(new List<object>());}else {if(id == "spinner"){c.strokeCol="rgba(220,210,240,.5)";c.lineWidth=1.2f;c.beginPath();c.moveTo(0,-130);c.lineTo(0,-70);c.stroke();c.lineCap="round";for(int i=0;i < 8;i++){var side=(i < 4 ? -1 : 1);var j=i % 4;var a=((side < 0 ? PI : 0)) + side * (-0.9f + j * 0.55f) + Mathf.Sin(t * 1.5f + i) * 0.05f;float r1=70;var kx=Mathf.Cos(a) * r1;var ky=Mathf.Sin(a) * r1 - 10;var a2=a + side * 0.9f;c.strokeCol=shadeS(col,-0.2f);c.lineWidth=11;c.beginPath();c.moveTo(Mathf.Cos(a) * 30,Mathf.Sin(a) * 30 - 10);c.lineTo(kx,ky);c.lineTo(kx + Mathf.Cos(a2) * 44,ky + Mathf.Sin(a2) * 44 + 30);c.stroke();c.strokeCol=shadeS(col,0.25f);c.lineWidth=3;c.beginPath();c.moveTo(Mathf.Cos(a) * 30,Mathf.Sin(a) * 30 - 12);c.lineTo(kx,ky - 2);c.stroke();c.fillCol="#777";c.beginPath();c.arc(kx,ky,4,0,TAU);c.fill();}c.lineCap="butt";c.fillCol=grad(0,40,60,shadeS(col,0.2f),dk);c.beginPath();c.ellipse(0,52,50,46,0,0,TAU);c.fill();c.fillCol="#ff4ad0";c.globalAlpha=0.35f * GA;c.beginPath();c.moveTo(0,30);c.lineTo(12,52);c.lineTo(0,76);c.lineTo(-12,52);c.closePath();c.fill();c.globalAlpha=1;c.fillCol=grad(0,-16,60,lt,dk);c.beginPath();c.ellipse(0,-14,50,44,0,0,TAU);c.fill();foreach(var (x,y,r) in new[]{new float[]{-16,-26,6},new float[]{16,-26,6},new float[]{-30,-14,4},new float[]{30,-14,4},new float[]{-6,-40,3.4f},new float[]{6,-40,3.4f},new float[]{-24,-36,2.6f},new float[]{24,-36,2.6f}}){c.fillCol="#070507";c.beginPath();c.arc(x,y,r * 1.5f,0,TAU);c.fill();pin(x,y,r * 0.7f);}c.fillCol=col2;c.beginPath();c.moveTo(-14,10);c.quadraticCurveTo(-22,30 + jaw * 10,-8,40 + jaw * 12);c.lineTo(-6,16);c.closePath();c.moveTo(14,10);c.quadraticCurveTo(22,30 + jaw * 10,8,40 + jaw * 12);c.lineTo(6,16);c.closePath();c.fill();crack(new float[]{-30,-44,-20,-30,-26,-20},1.4f);}else {if(id == "grimy"){c.fillCol=shadeS(col,-0.35f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-44,48);c.lineTo(44,48);c.quadraticCurveTo(90,56,96,112);c.closePath();c.fill();c.fillCol=dk;c.beginPath();c.moveTo(-60,-40);c.lineTo(-74,-120);c.lineTo(-24,-70);c.closePath();c.moveTo(60,-40);c.lineTo(74,-120);c.lineTo(24,-70);c.closePath();c.fill();c.fillCol="#2a1810";c.beginPath();c.moveTo(-56,-50);c.lineTo(-66,-104);c.lineTo(-34,-70);c.closePath();c.fill();c.fillCol=grad(0,-30,80,lt,dk);c.beginPath();c.moveTo(-66,-40);c.quadraticCurveTo(-60,-92,0,-90);c.quadraticCurveTo(60,-92,66,-40);c.quadraticCurveTo(70,10,40,30);c.lineTo(0,74);c.lineTo(-40,30);c.quadraticCurveTo(-70,10,-66,-40);c.fill();c.fillCol="#f3e0c0";c.beginPath();c.moveTo(-34,14);c.quadraticCurveTo(0,40,34,14);c.lineTo(0,74);c.closePath();c.fill();c.fillCol="#1a0e08";c.beginPath();c.ellipse(0,62,10,7,0,0,TAU);c.fill();c.fillCol="#120a08";c.beginPath();c.moveTo(-22,42);c.lineTo(22,42);c.lineTo(10,52 + jaw * 14);c.lineTo(-10,52 + jaw * 14);c.closePath();c.fill();c.fillCol="#e8e0cc";for(int i=0;i < 4;i++){c.beginPath();c.moveTo(-18 + i * 10,42);c.lineTo(-14 + i * 10,48 + jaw * 4);c.lineTo(-10 + i * 10,42);c.fill();}c.fillCol="#0b080c";c.beginPath();c.ellipse(-26,-28,14,11,0.2f,0,TAU);c.ellipse(26,-28,14,11,-0.2f,0,TAU);c.fill();pin(-26,-28,4.4f);var m=col2;blob(c,26,-30,22,m,5);blob(c,-50,-6,18,m,6);blob(c,44,16,16,m,7);blob(c,-10,-74,20,m,8);blob(c,-70,70,20,m,9);blob(c,60,80,24,m,10);c.fillCol=shadeS(m,0.15f);for(int i=0;i < 4;i++){var ph=(t * 0.6f + i * 0.27f) % 1;var x=(new float[]{-50,26,44,-10})[i];var y0=(new float[]{10,-12,30,-56})[i];c.globalAlpha=1 - ph;c.beginPath();c.ellipse(x,y0 + ph * 60,4,6,0,0,TAU);c.fill();}c.globalAlpha=1;pin(26,-28,2.2f,0.3f);}else {if(id == "dolly"){c.fillCol=col2;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-92,50,-46,44);c.lineTo(46,44);c.quadraticCurveTo(92,50,100,112);c.closePath();c.fill();c.fillCol="#f4ece4";c.beginPath();for(int i=0;i < 9;i++){var x=-44 + i * 11;c.arc(x,48,7,0,PI);}c.fill();c.fillCol="#3a2418";c.beginPath();c.ellipse(0,-30,74,82,0,0,TAU);c.fill();c.beginPath();c.ellipse(-64,30,20,50,0.1f,0,TAU);c.ellipse(64,30,20,50,-0.1f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(30,-96);c.lineTo(76,-118);c.lineTo(70,-80);c.closePath();c.moveTo(30,-96);c.lineTo(66,-70);c.lineTo(36,-76);c.closePath();c.fill();c.beginPath();c.arc(32,-90,9,0,TAU);c.fill();c.fillCol=grad(-10,-18,70,"#fffaf4",shadeS(col,-0.2f));c.beginPath();c.ellipse(0,-14,52,62,0,0,TAU);c.fill();c.fillCol="#3a2418";c.beginPath();c.moveTo(-54,-36);c.quadraticCurveTo(-30,-80,0,-70);c.quadraticCurveTo(30,-80,54,-36);c.quadraticCurveTo(30,-58,0,-54);c.quadraticCurveTo(-30,-58,-54,-36);c.fill();c.fillCol="rgba(220,110,130,.35)";c.beginPath();c.arc(-30,10,11,0,TAU);c.arc(30,10,11,0,TAU);c.fill();foreach(var x in new float[]{-21,21}){c.fillCol="#f8f8ff";c.beginPath();c.ellipse(x,-16,14,15,0,0,TAU);c.fill();var g=c.createRadialGradient(x,-15,1,x,-15,11);g.addColorStop(0,"#0a1018");g.addColorStop(0.35f,ch.eye);g.addColorStop(1,shadeS(ch.eye,-0.4f));c.fillCol=g;c.beginPath();c.arc(x,-15,10,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x - 3,-19,2.6f,0,TAU);c.fill();c.strokeCol="#2a1810";c.lineWidth=2;for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(x + i * 5,-30);c.lineTo(x + i * 6.5f,-37);c.stroke();}}c.globalAlpha=0.25f * GA;c.fillCol=ch.eye;c.beginPath();c.arc(-21,-15,20,0,TAU);c.arc(21,-15,20,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#b0485a";c.beginPath();c.moveTo(-8,26);c.quadraticCurveTo(0,22,8,26);c.quadraticCurveTo(0,32 + jaw * 6,-8,26);c.fill();crack(new float[]{14,-70,20,-50,12,-40,18,-26},1.4f,"rgba(80,60,60,.6)");crack(new float[]{-40,20,-30,30,-34,44},1.2f,"rgba(80,60,60,.5)");crack(new float[]{20,-50,30,-46},1,"rgba(80,60,60,.5)");}}}}}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawCocoon(Cv c, Ent e, float t)
        {
c.save();
c.translate(e.x,e.y);
var big=(T(e.webbed) && e.state == "stage");
var r=(T(big) ? 15 : 12);
c.fillCol="rgba(235,230,245," + ((T(big) ? 0.82f : 0.7f)) + ")";
c.beginPath();
c.ellipse(0,0,r * 0.8f,r * 1.15f,0.2f,0,TAU);
c.fill();
c.strokeCol="rgba(150,140,170,.8)";
c.lineWidth=1;
for(int i=-3;i <= 3;i++){c.beginPath();c.moveTo(-r * 0.8f,i * 3.5f);c.quadraticCurveTo(0,i * 3.5f + 3 * Mathf.Sin(i + t),r * 0.8f,i * 3.5f + 2);c.stroke();}
c.strokeCol="rgba(235,230,245,.5)";
c.beginPath();
c.moveTo(0,-r * 1.15f);
c.lineTo(0,-r * 2.4f);
c.stroke();
if((!T(big) && e.cocoon > 0)){progRing(c,0,-r - 10,e.cocoon / 4f,"#e0d0ff");}
c.restore();
        }
        // [q_v32art.js]
        public static void drawPriestTop(Cv c, Surv s, float t)
        {
var ch=s.ch;var x=s.x;var y=s.y;var kneel=(T(s.chan) && s.chan.type == "pray");var work=(T(s.chan) && s.chan.type == "cross");
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(1,4,(T(kneel) ? 13 : 12),(T(kneel) ? 10 : 8),0,0,TAU);
c.fill();
c.rotate(s.face);
if(T(kneel)){c.fillCol=ch.col;c.beginPath();c.ellipse(-5,0,10,12,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.15f);c.beginPath();c.ellipse(-2,0,6,9,0,0,TAU);c.fill();c.fillCol=ch.skin;c.beginPath();c.arc(7,-1.5f,2.4f,0,TAU);c.arc(7,1.5f,2.4f,0,TAU);c.fill();c.fillCol=ch.col2;c.fillRect(1,-2,2,4);c.fillCol=ch.skin;c.beginPath();c.arc(2,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(1,0,6.4f,PI * 0.35f,PI * 1.65f);c.fill();c.beginPath();c.arc(4,0,4.6f,PI * 0.6f,PI * 1.4f);c.fill();}else {var step=(T(s.moving) ? Mathf.Sin(t * ((T(s.sprint) ? 18 : 12))) * 4 : 0);c.fillCol="#1d1d26";c.beginPath();c.ellipse(step,-5,4,3,0,0,TAU);c.fill();c.beginPath();c.ellipse(-step,5,4,3,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.08f);c.beginPath();c.moveTo(4,-9);c.quadraticCurveTo(-14 - ((T(s.moving) ? Mathf.Sin(t * 10) * 1.5f : 0)),-15,-16,0);c.quadraticCurveTo(-14,15,4,9);c.closePath();c.fill();c.fillCol=ch.col;c.beginPath();c.ellipse(-1,0,8,11,0,0,TAU);c.fill();c.fillCol=shadeS(ch.col,0.18f);for(int i=-6;i <= 6;i+=4){c.fillRect(2.5f,i,1.2f,1.2f);}c.fillCol=ch.skin;if(T(work)){c.beginPath();c.arc(10,-4,2.6f,0,TAU);c.arc(10,4,2.6f,0,TAU);c.fill();var sw=Mathf.Sin(t * 8.4f);c.fillCol="#5a3a22";c.fillRect(10,-1 + sw * 2,9,2);c.fillCol="#777";c.fillRect(17,-3 + sw * 2,3,6);}else {c.beginPath();c.arc(6,8,2.6f,0,TAU);c.fill();c.beginPath();c.arc(7,-6,2.6f,0,TAU);c.fill();c.fillCol="#333";c.fillRect(8,-8,8,4);c.fillCol="#ffe9a0";c.fillRect(15,-8,2,4);}c.fillCol=ch.col2;c.fillRect(4,-1.6f,2.2f,3.2f);c.fillCol=ch.skin;c.beginPath();c.arc(1,0,6.5f,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(-0.5f,0,6.9f,PI * 0.5f,PI * 1.5f);c.fill();c.beginPath();c.ellipse(1.5f,-2,4.5f,3.4f,-0.4f,0,TAU);c.fill();c.fillRect(-7.4f,-1,2,2.4f);c.fillCol="rgba(150,110,60,.45)";c.fillRect(5,-3,1.4f,1.4f);c.fillRect(5.4f,1,1.4f,1.4f);c.fillRect(6,-1,1.2f,1.2f);}
c.restore();
skinTopFX(c,s,t);
if((s.hp < (or(s.maxHp,2)) && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y - 16);}
        }
        // [q_v32art.js]
        public static void priestClothes(Cv c, float h)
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
        public static void priestNeck(Cv c, Ch h)
        {
c.fillCol="#0c0c10";
c.fillRect(-19,36,38,10);
c.fillCol=h.col2;
c.fillRect(-6,37,12,8);
        }
        // [q_v32art.js]
        public static void priestHair(Cv c, Ch h, float RR)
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
        public static void priestFace(Cv c, Ch h, float ey, float RR)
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
        // [s_v33art.js]
        public static void drawMusashiFace(Cv c, Ch h, float cx, float cy, float S, string mood)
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
c.quadraticCurveTo(-17,ey - ((T(scared) ? 8 : 5)),-6,ey);
c.quadraticCurveTo(-17,ey + 4,-28,ey);
c.moveTo(28,ey);
c.quadraticCurveTo(17,ey - ((T(scared) ? 8 : 5)),6,ey);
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
if(T(scared)){c.moveTo(-30,-24);c.lineTo(-8,-28);c.moveTo(30,-24);c.lineTo(8,-28);}else {c.moveTo(-31,-21);c.lineTo(-7,-17);c.moveTo(31,-21);c.lineTo(7,-17);}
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
if(T(scared)){c.ellipse(0,28,7,4,0,0,TAU);}else {c.moveTo(-12,28);c.lineTo(12,27);}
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
        public static void drawMusashiTop(Cv c, Surv s, float t)
        {
var ch=s.ch;
c.save();
c.translate(s.x,s.y);
c.fillCol="rgba(0,0,0,.35)";
c.beginPath();
c.ellipse(1,4,13,8,0,0,TAU);
c.fill();
c.rotate(s.face);
if((T(s.chan) && s.chan.type == "mpray")){c.fillCol=shadeS(ch.col,-0.2f);c.beginPath();c.ellipse(2,0,9,11,0,0,TAU);c.fill();c.fillCol=ch.col;c.beginPath();c.ellipse(-2,0,7,9,0,0,TAU);c.fill();c.strokeCol=ch.col2;c.lineWidth=3;c.beginPath();c.moveTo(7,-12);c.lineTo(7,12);c.stroke();c.fillCol=ch.skin;c.beginPath();c.arc(-1,0,6,0,TAU);c.fill();c.fillCol=ch.hair;c.beginPath();c.arc(-2,0,6.2f,PI * 0.4f,PI * 1.6f);c.fill();c.beginPath();c.arc(-8,0,3,0,TAU);c.fill();c.restore();return;}
var step=(T(s.moving) ? Mathf.Sin(t * ((T(s.sprint) ? 18 : 12))) * 4 : 0);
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
if(s.cutT > 0){ba=-1.4f + (1 - (float)s.cutT / 0.3f) * 2.8f;}else {if(T(s.dash)){ba=0;}}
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
if(((T(mangaOn()) && s.state != "downed") && s.state != "carried")){c.fillCol="#000";c.beginPath();c.arc(s.x,s.y,13.5f,0,TAU);c.fill();}
if(((s.ch.id == "musashi" && s.state != "downed") && s.state != "carried")){drawMusashiTop(c,s,t);skinTopFX(c,s,t);return;}
drawSurvTopBase(c,s,t);
        }
        // [s_v33art.js] patch 1
        public static void drawKillTop__1(Cv c, Killer k, float t)
        {
if(T(mangaOn())){c.fillCol="#000";c.beginPath();c.arc(k.x,k.y,(or(k.r,14)) + 3.5f,0,TAU);c.fill();}
drawKillTopBase(c,k,t);
        }
        // [s_v33art.js] patch 1
        public static void drawHunterFace__1(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
if(id == "musashi"){drawMusashiFace(c,or(chx,HMAP.musashi),cx,cy,S,mood);return;}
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
        public static void skinTopFX__1(Cv c, Ent e, float t)
        {
var fx=e.ch.fx;
if(fx == "sakura"){for(int i=0;i < 2;i++){var a=t * 1.5f + i * 3.1f;c.fillCol="rgba(255,190,210,.8)";c.beginPath();c.ellipse(e.x + Mathf.Cos(a) * (e.r + 6),e.y + Mathf.Sin(a) * (e.r + 6),2.2f,1.3f,a,0,TAU);c.fill();}return;}
if(fx == "ronin"){c.strokeCol="rgba(200,30,30,.5)";c.lineWidth=1.5f;c.beginPath();c.arc(e.x,e.y,e.r + 5,t * 2,t * 2 + 2);c.stroke();return;}
if(fx == "sumi"){c.strokeCol="rgba(0,0,0,.8)";c.lineWidth=2.5f;c.beginPath();c.arc(e.x,e.y,e.r + 3,0,TAU);c.stroke();return;}
if(fx == "oni"){c.strokeCol="rgba(255,60,30," + (0.25f + 0.2f * Mathf.Sin(t * 4)) + ")";c.lineWidth=2;c.beginPath();c.arc(e.x,e.y,e.r + 6,0,TAU);c.stroke();return;}
{skinTopFX__0(c,e,t);return;}
        }
        // [s_v33art.js]
        public static void sakuraBranch(Cv c, float x, float y, float len, float a, float t, float R=float.NaN)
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
for(int i=0;i < 7;i++){var px=len * (0.2f + i * 0.12f);var py=Mathf.Sin(i * 1.7f) * len * 0.08f;c.fillCol=(T(i % 2) ? "#ffc8d8" : "#f49ab8");c.beginPath();c.arc(px,py,len * 0.07f,0,TAU);c.fill();c.fillCol="#fff0f4";c.beginPath();c.arc(px,py,len * 0.025f,0,TAU);c.fill();}
c.restore();
        }
        // [x_v34art.js]
        public static void drawRyukTop(Cv c, Killer k, float t)
        {
var ch=k.ch;var fly=k.flyT > 0;var col=ch.col;var skin=or(ch.skin,"#5a6478");
var lift=(T(fly) ? 7 + Mathf.Sin(t * 7) * 1.5f : 0);
c.fillCol="rgba(0,0,0," + ((T(fly) ? 0.3f : 0.45f)) + ")";
c.beginPath();
c.ellipse(2 + lift * 0.6f,6 + lift,(T(fly) ? 16 : 18),(T(fly) ? 11 : 13),0,0,TAU);
c.fill();
c.translate(0,-lift);
c.rotate(k.face + (((T(k.moving) && !T(fly)) ? Mathf.Sin(t * 20) * 0.04f : 0)));
var step=((T(k.moving) && !T(fly)) ? Mathf.Sin(t * 9) * 4 : 0);
var span=(T(fly) ? 1 : 0.35f);var flap=(T(fly) ? Mathf.Sin(t * 14) * 0.55f : Mathf.Sin(t * 1.5f) * 0.06f);
foreach(var sd in new float[]{-1,1}){c.save();c.translate(-4,sd * 7);c.rotate(sd * (0.25f + flap * span));c.fillCol="#14121a";c.beginPath();c.moveTo(0,0);var L=(T(fly) ? 36 : 20);for(int i=0;i <= 5;i++){var a=-0.9f + i * 0.32f;c.lineTo(-Mathf.Cos(a) * L * 0.5f - L * 0.35f - i * 1.5f,sd * (4 + i * L * 0.11f));}c.lineTo(-6,sd * 3);c.closePath();c.fill();c.strokeCol="#2c2838";c.lineWidth=1.2f;c.beginPath();for(int i=0;i < 4;i++){c.moveTo(-3,sd * 2);c.lineTo(-L * 0.55f - i * 2,sd * (5 + i * L * 0.12f));}c.stroke();c.restore();}
if(!T(fly)){c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(step - 2,-6,6,3.5f,0,0,TAU);c.ellipse(-step - 2,6,6,3.5f,0,0,TAU);c.fill();}
c.fillCol=col;
c.beginPath();
c.ellipse(-3,0,10,12,0,0,TAU);
c.fill();
c.fillCol="#0c0a10";
for(int i=0;i < 9;i++){var a=PI * 0.5f + i / 8f * PI;c.beginPath();c.moveTo(-1 + Mathf.Cos(a) * 7,Mathf.Sin(a) * 9);c.lineTo(-1 + Mathf.Cos(a) * 14,Mathf.Sin(a) * 15);c.lineTo(-1 + Mathf.Cos(a + 0.2f) * 8,Mathf.Sin(a + 0.2f) * 10);c.fill();}
c.strokeCol=skin;
c.lineWidth=3;
c.beginPath();
c.moveTo(0,-9);
c.lineTo(10,-13);
c.lineTo(16,-10);
c.moveTo(0,9);
c.lineTo(10,13);
c.lineTo(16,10);
c.stroke();
var eat=k.ryAct == "apple";var write=k.ryAct == "book";
if((!T(k.str1) || T(eat))){c.fillCol="#d8242a";c.beginPath();c.arc((T(eat) ? 13 : 18),(T(eat) ? 4 : 11),3.6f,0,TAU);c.fill();c.fillCol="#4aa83a";c.fillRect((T(eat) ? 13 : 18),(T(eat) ? -1 : 6),1.5f,2.5f);}
c.fillCol="#0a0a0a";
c.save();
c.translate((T(write) ? 14 : 17),(T(write) ? -3 : -12));
c.rotate((T(write) ? 0 : 0.3f));
c.fillRect(-4,-5.5f,(T(write) ? 12 : 8),11);
c.strokeCol="#888";
c.lineWidth=0.8f;
c.strokeRect(-4,-5.5f,(T(write) ? 12 : 8),11);
if(T(write)){c.strokeCol="#ddd";c.beginPath();c.moveTo(0,-3);c.lineTo(6,-3);c.moveTo(0,0);c.lineTo(5,0);c.stroke();}
c.restore();
c.fillCol="#08070b";
for(int i=0;i < 11;i++){var a=PI * 0.62f + i / 10f * PI * 0.76f;c.beginPath();c.moveTo(6 + Mathf.Cos(a) * 5,Mathf.Sin(a) * 6);c.lineTo(6 + Mathf.Cos(a) * 15,Mathf.Sin(a) * 14);c.lineTo(6 + Mathf.Cos(a + 0.18f) * 6,Mathf.Sin(a + 0.18f) * 7);c.fill();}
c.fillCol=skin;
c.beginPath();
c.ellipse(8,0,8,8.5f,0,0,TAU);
c.fill();
c.fillCol="#08070b";
c.beginPath();
c.ellipse(5,0,6,8.6f,0,PI * 0.5f,PI * 1.5f);
c.fill();
c.strokeCol="#1a0a14";
c.lineWidth=2.5f;
c.beginPath();
c.arc(10,0,5.5f,-1.1f,1.1f);
c.stroke();
c.strokeCol="#f4f0e8";
c.lineWidth=1.3f;
c.beginPath();
c.arc(10,0,5.5f,-0.9f,0.9f);
c.stroke();
var eA=(k.stun > 0 ? 0.3f : 1);var ec=ryEyeCol(k);
glowDot(c,11,-3.2f,1.9f,ec,eA);
glowDot(c,11,3.2f,1.9f,ec,eA);
if((T(k.str1) && !T(eat))){c.strokeCol="rgba(255,60,60," + toFixed(0.4f + 0.3f * Mathf.Sin(t * 8),2) + ")";c.lineWidth=1.5f;c.beginPath();c.arc(0,0,22,0,TAU);c.stroke();}
        }
        // [x_v34art.js] patch 1
        public static void drawNewKillTop__1(Cv c, Killer k, float t)
        {
if(k.ch.id == "ryuk"){drawRyukTop(c,k,t);return;}
drawNewKillTop__0(c,k,t);
        }
        // [x_v34art.js]
        public static void drawRyukFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var skin=or(ch.skin,"#5a6478");var col=or(ch.col,"#1c1c26");
var red=!(!(((T(G) && T(G.killers)) && T(G.killers.Any((k)=>(T(isRyuk(k)) && ryRageOf(k) >= RY.RAGE_X))))));
foreach(var sd in new float[]{-1,1}){c.fillCol="#0e0c14";c.beginPath();c.moveTo(sd * 30,40);c.quadraticCurveTo(sd * 70,-40,sd * 112,-70);for(int i=0;i < 7;i++){var y=-70 + i * 24;c.lineTo(sd * (112 - i * 6),y);c.lineTo(sd * (98 - i * 7),y + 10);}c.lineTo(sd * 44,96);c.closePath();c.fill();c.strokeCol="#26222e";c.lineWidth=2;for(int i=0;i < 6;i++){c.beginPath();c.moveTo(sd * 40,30);c.quadraticCurveTo(sd * (70 + i * 4),-10 + i * 12,sd * (100 - i * 6),-60 + i * 25);c.stroke();}}
c.fillCol=col;
c.beginPath();
c.moveTo(-70,112);
c.quadraticCurveTo(-66,52,-24,40);
c.lineTo(24,40);
c.quadraticCurveTo(66,52,70,112);
c.closePath();
c.fill();
c.fillCol="#08070c";
for(int i=0;i < 14;i++){var x=-58 + i * 9;c.beginPath();c.moveTo(x,44 + Mathf.Abs(i - 6.5f) * 2);c.lineTo(x + 5,26 + Mathf.Abs(i - 6.5f) * 3 + i % 2 * 6);c.lineTo(x + 10,46 + Mathf.Abs(i - 6.5f) * 2);c.fill();}
c.strokeCol="#6a6a78";
c.lineWidth=2;
c.beginPath();
c.moveTo(-30,70);
c.quadraticCurveTo(0,86,30,70);
c.stroke();
c.fillCol=shadeS(skin,-0.25f);
c.fillRect(-9,22,18,22);
c.fillCol="#07060a";
for(int i=0;i < 15;i++){var a=PI * 1.02f + i / 14f * PI * 0.96f;float r1=34;var r2=62 + i * 37 % 17;c.beginPath();c.moveTo(Mathf.Cos(a - 0.12f) * r1,-12 + Mathf.Sin(a - 0.12f) * r1 * 1.1f);c.lineTo(Mathf.Cos(a) * r2,-12 + Mathf.Sin(a) * r2 * 1.05f);c.lineTo(Mathf.Cos(a + 0.12f) * r1,-12 + Mathf.Sin(a + 0.12f) * r1 * 1.1f);c.fill();}
foreach(var sd in new float[]{-1,1}){c.beginPath();c.moveTo(sd * 30,-26);c.lineTo(sd * 52,6);c.lineTo(sd * 34,-4);c.lineTo(sd * 44,22);c.lineTo(sd * 28,8);c.fill();}
var g=c.createRadialGradient(-8,-22,4,0,-6,44);
g.addColorStop(0,shadeS(skin,0.25f));
g.addColorStop(1,shadeS(skin,-0.35f));
c.fillCol=g;
c.beginPath();
c.ellipse(0,-6,29,38,0,0,TAU);
c.fill();
c.fillCol=shadeS(skin,-0.15f);
foreach(var sd in new float[]{-1,1}){c.beginPath();c.moveTo(sd * 26,-14);c.lineTo(sd * 44,-30);c.lineTo(sd * 29,2);c.fill();}
c.fillCol="#07060a";
c.beginPath();
c.moveTo(-30,-22);
for(int i=0;i <= 8;i++){c.lineTo(-30 + i * 7.5f,-34 + ((T(i % 2) ? 14 : 0)));}
c.lineTo(30,-44);
c.lineTo(-30,-44);
c.closePath();
c.fill();
foreach(var sd in new float[]{-1,1}){c.fillCol="#0b0a10";c.beginPath();c.ellipse(sd * 13,-12,13,12,0,0,TAU);c.fill();var ec=(T(red) ? "#ff2a2a" : "#ffd23a");var eg=c.createRadialGradient(sd * 13,-12,0,sd * 13,-12,22);eg.addColorStop(0,hexA(ec,0.55f * GA));eg.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=eg;c.beginPath();c.arc(sd * 13,-12,22,0,TAU);c.fill();c.fillCol=ec;c.globalAlpha=GA;c.beginPath();c.arc(sd * 13,-12,9.5f,0,TAU);c.fill();c.fillCol=(T(red) ? "#5a0000" : "#c81818");c.beginPath();c.arc(sd * 13 + sd * 1.5f,-11,3.6f,0,TAU);c.fill();c.globalAlpha=1;}
var j=(or(jaw,0)) * 14;
c.fillCol="#1a0610";
c.beginPath();
c.moveTo(-27,10);
c.quadraticCurveTo(0,26 + j,27,10);
c.quadraticCurveTo(30,4,33,0);
c.quadraticCurveTo(0,40 + j * 1.4f,-33,0);
c.quadraticCurveTo(-30,4,-27,10);
c.fill();
c.fillCol="#f2eee4";
c.beginPath();
c.moveTo(-26,10);
c.quadraticCurveTo(0,24,26,10);
c.lineTo(25,15);
c.quadraticCurveTo(0,30,-25,15);
c.closePath();
c.fill();
if(j > 2){c.beginPath();c.moveTo(-24,16 + j * 0.6f);c.quadraticCurveTo(0,33 + j * 1.2f,24,16 + j * 0.6f);c.lineTo(23,21 + j * 0.6f);c.quadraticCurveTo(0,37 + j * 1.3f,-23,21 + j * 0.6f);c.closePath();c.fill();}
c.strokeCol="#2a1a1a";
c.lineWidth=1.2f;
for(int i=-5;i <= 5;i++){c.beginPath();c.moveTo(i * 4.6f,12 + Mathf.Abs(i) * -0.3f + (5 - Mathf.Abs(i)) * 1.6f);c.lineTo(i * 4.6f,17 + (5 - Mathf.Abs(i)) * 1.9f);c.stroke();}
c.strokeCol="#3a2a4a";
c.lineWidth=3;
c.beginPath();
c.moveTo(-34,0);
c.quadraticCurveTo(0,40 + j * 1.4f,34,0);
c.stroke();
c.strokeCol=shadeS(skin,-0.1f);
c.lineWidth=5;
c.lineCap="round";
for(int i=0;i < 4;i++){c.beginPath();c.moveTo(62,104);c.quadraticCurveTo(58 + i * 7,82,48 + i * 8,74);c.stroke();}
c.lineCap="butt";
c.fillCol="#c8202a";
c.beginPath();
c.arc(62,76,14,0,TAU);
c.fill();
c.fillCol="rgba(255,170,170,.6)";
c.beginPath();
c.ellipse(56,70,3.5f,6,0.4f,0,TAU);
c.fill();
c.strokeCol="#4a2a10";
c.lineWidth=2.5f;
c.beginPath();
c.moveTo(62,63);
c.lineTo(64,55);
c.stroke();
c.fillCol="#3a9a2a";
c.beginPath();
c.ellipse(70,57,7,3,-0.4f,0,TAU);
c.fill();
c.save();
c.translate(-64,80);
c.rotate(-0.25f);
c.fillCol="#050505";
c.fillRect(-18,-24,36,48);
c.strokeCol="#777";
c.lineWidth=1.5f;
c.strokeRect(-18,-24,36,48);
c.fillCol="#1c1c1c";
c.fillRect(-18,-24,5,48);
c.restore();
c.restore();
        }
        // [x_v34art.js] patch 1
        public static void drawNewAnimFace__1(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "ryuk"){drawRyukFace(c,cx,cy,S,t,jaw,GA,or(ch,KMAP.ryuk));return;}
drawNewAnimFace__0(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z5_v36art.js]
        public static float enFakeSurv(Killer k)
        {
var id=k.mimicId;
var src=or(G.surv.Find1((s)=>s.ch.id == id),G.surv[0]);
var f=Obj_assign(new JO{},src);
f.x=0;
f.y=0;
f.face=k.face;
f.moving=k.moving;
f.state="normal";
f.hp=or(src.maxHp,2);
f.invis=0;
f.e36worm=false;
f.sprint=false;
f.act=null;
f.chan=null;
f.holy=0;
f.burst=0;
return f;
        }
        // [z5_v36art.js]
        public static void drawWireTube(Cv c, float[] pts, float w, string col)
        {
c.lineCap="round";
c.lineJoin="round";
c.strokeCol=or(col,"#3a3e48");
c.lineWidth=w;
c.beginPath();
c.moveTo(pts[0],pts[1]);
for(int i=2;i < len(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}
c.stroke();
c.strokeCol="rgba(150,158,170,.55)";
c.lineWidth=Mathf.Max(0.6f,w * 0.28f);
c.setLineDash(new float[]{w * 0.35f,w * 0.55f});
c.stroke();
c.setLineDash(new List<object>());
        }
        // [z5_v36art.js]
        public static void drawEnnardTop(Cv c, Killer k, float t)
        {
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,18,12,0,0,TAU);
c.fill();
var casting=k.mimCast > 0;
if((k.mimicT > 0 && !T(casting))){var f=enFakeSurv(k);c.save();c.rotate(0);drawSurvTop(c,f,t);c.restore();var ph=(t * 0.7f + k.x * 0.003f) % 3;if(ph < 0.35f){c.save();c.rotate(k.face);drawWireTube(c,new float[]{-4,0,-10 - ph * 20,Mathf.Sin(t * 30) * 4},1.6f,"#4a4e58");c.restore();}return;}
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 16) * 0.04f : 0)));
if(T(casting)){var p=1 - (float)k.mimCast / EN.CAST;for(int i=0;i < 12;i++){var a=i / 12f * TAU + t * 0.6f;var r=6 + p * 30 + Mathf.Sin(t * 5 + i) * 3;c.save();c.globalAlpha=Mathf.Max(0,1 - p * 0.9f);drawWireTube(c,new float[]{Mathf.Cos(a) * 6,Mathf.Sin(a) * 6,Mathf.Cos(a + 0.5f) * r * 0.6f,Mathf.Sin(a + 0.5f) * r * 0.6f,Mathf.Cos(a + 0.2f) * r,Mathf.Sin(a + 0.2f) * r},2.6f,"#3a3e48");c.restore();}drawEnnardBody(c,k,t,Mathf.Max(0,1 - p * 1.4f));if(p > 0.35f){c.save();c.rotate(-k.face);c.globalAlpha=Mathf.Min(1,(p - 0.35f) * 1.7f);var f=enFakeSurv(k);c.translate(Mathf.Cos(k.face) * (1 - p) * 10,Mathf.Sin(k.face) * (1 - p) * 10);drawSurvTop(c,f,t);c.restore();}return;}
drawEnnardBody(c,k,t,1);
        }
        // [z5_v36art.js]
        public static void drawPartyHatTop(Cv c, float x, float y, float a, float s)
        {
c.save();
c.translate(x,y);
c.rotate(a);
c.scaleBy(or(s,1),or(s,1));
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(2,3,8,5,0,0,TAU);
c.fill();
c.fillCol="#3a8ad0";
c.beginPath();
c.moveTo(-7,4);
c.lineTo(0,-10);
c.lineTo(7,4);
c.closePath();
c.fill();
c.strokeCol="#e8c040";
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(-4.5f,-1);
c.lineTo(4.5f,-1);
c.moveTo(-6,2.5f);
c.lineTo(6,2.5f);
c.stroke();
c.fillCol="#e8c040";
c.beginPath();
c.arc(0,-10,2,0,TAU);
c.fill();
c.restore();
        }
        // [z5_v36art.js]
        public static void drawPixelSword(Cv c, float x, float y, float px, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(or(rot,0));
var C=new JO{{"W","#cfd6e4"},{"L","#f4f8ff"},{"V","#7a3ac8"},{"B","#5a3a20"}};
for(int r=0;r < 12;r++){for(int q=0;q < 12;q++){var ch=PSWORD[r][q];if(ch == "."){continue;}c.fillCol=C[ch];c.fillRect((q - 1) * px,(r - 11) * px,px + 0.3f,px + 0.3f);}}
c.restore();
        }
        // [z5_v36art.js]
        public static void drawMikamiTop(Cv c, Killer k, float t)
        {
var col=k.ch.col;var skin=or(k.ch.skin,"#d8b49a");
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,17,12,0,0,TAU);
c.fill();
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 14) * 0.03f : 0)));
var step=(T(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
c.fillCol="#111";
c.beginPath();
c.ellipse(step,-6,5.5f,3.6f,0,0,TAU);
c.ellipse(-step,6,5.5f,3.6f,0,0,TAU);
c.fill();
c.fillCol=col;
c.beginPath();
c.ellipse(-2,0,10,15.5f,0,0,TAU);
c.fill();
c.fillCol=shadeS(col,0.15f);
c.fillRect(-3,-3,3,6);
c.fillCol="#e8e8ea";
c.beginPath();
c.moveTo(2,-3);
c.lineTo(5,0);
c.lineTo(2,3);
c.closePath();
c.fill();
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.arc(4,-12,4.4f,0,TAU);
c.fill();
var sw=(k.e36slash > 0 ? 1 - (float)k.e36slash / 0.35f : (k.swing > 0 ? 1 - (float)k.swing / 0.25f : 0));
var del=k.e36del;
c.save();
c.translate(4,12);
c.rotate((T(del) ? -1.2f + (1 - (float)del.t / MK.DEL_T) * 1.2f : -0.4f + sw * 1.6f));
c.fillCol=shadeS(col,-0.1f);
c.beginPath();
c.arc(0,0,4.4f,0,TAU);
c.fill();
c.fillCol=skin;
c.beginPath();
c.arc(5,0,2.5f,0,TAU);
c.fill();
drawPixelSword(c,5,0,1.9f,0.79f);
c.restore();
if(k.e36slash > 0){c.strokeCol="rgba(200,220,255,.7)";c.lineWidth=3;c.beginPath();c.arc(6,0,MK.SWORD_R - 6,-MK.SWORD_ARC + sw * 0.4f,MK.SWORD_ARC * sw);c.stroke();}
c.fillCol=skin;
c.beginPath();
c.arc(3,0,7.6f,0,TAU);
c.fill();
c.fillCol="#121216";
c.beginPath();
c.arc(1,0,7.8f,PI * 0.42f,PI * 1.58f);
c.fill();
c.beginPath();
c.ellipse(2,0,5,7,0,PI * 0.6f,PI * 1.4f);
c.fill();
c.strokeCol="#c8ccd4";
c.lineWidth=1;
c.strokeRect(7.2f,-4.6f,3,3.2f);
c.strokeRect(7.2f,1.4f,3,3.2f);
c.beginPath();
c.moveTo(8.7f,-1.4f);
c.lineTo(8.7f,1.4f);
c.stroke();
c.fillCol="rgba(220,235,255,.5)";
c.fillRect(7.6f,-4.2f,2.2f,2.4f);
c.fillRect(7.6f,1.8f,2.2f,2.4f);
        }
        // [z5_v36art.js] patch 2
        public static void drawNewKillTop__2(Cv c, Killer k, float t)
        {
if(k.ch.id == "ennard"){drawEnnardTop(c,k,t);return;}
if(k.ch.id == "mikami"){drawMikamiTop(c,k,t);return;}
drawNewKillTop__1(c,k,t);
        }
        // [z5_v36art.js]
        public static void drawEnnardFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var ga=(float.IsNaN(GA) ? 1 : GA);
drawEnnardBust(c,t);
var mg=c.createRadialGradient(-14,-30,6,0,-10,80);
mg.addColorStop(0,"#fbf8f4");
mg.addColorStop(0.7f,"#e8e4e0");
mg.addColorStop(1,"#a8a4a0");
c.fillCol=mg;
c.beginPath();
c.moveTo(0,-70);
c.bezierCurveTo(44,-70,54,-34,50,-4);
c.bezierCurveTo(46,30,26,50,0,52);
c.bezierCurveTo(-26,50,-46,30,-50,-4);
c.bezierCurveTo(-54,-34,-44,-70,0,-70);
c.fill();
c.fillCol="rgba(200,40,60,.85)";
c.beginPath();
c.ellipse(-30,10,9,7,0,0,TAU);
c.ellipse(30,10,9,7,0,0,TAU);
c.fill();
c.fillCol="#070809";
c.beginPath();
c.ellipse(-18,-14,10,8,0.1f,0,TAU);
c.ellipse(18,-14,10,8,-0.1f,0,TAU);
c.fill();
c.globalAlpha=ga;
glowDot(c,-17,-14,3,or(ch.eye,"#8ad8ff"),0.9f);
glowDot(c,17,-14,3,or(ch.eye,"#8ad8ff"),0.9f);
c.globalAlpha=1;
c.strokeCol="#5a1a24";
c.lineWidth=3;
c.beginPath();
c.moveTo(-22,26 + jaw * 4);
c.quadraticCurveTo(0,40 + jaw * 8,22,26 + jaw * 4);
c.stroke();
c.fillCol="#1a1418";
for(int i=-3;i <= 3;i++){c.fillRect(i * 6 - 1.5f,28 + jaw * 4 + Mathf.Abs(i) * -1,3,6 + jaw * 6);}
c.strokeCol="rgba(60,50,46,.25)";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(0,-60);
c.lineTo(0,-30);
c.stroke();
c.save();
c.translate(10,-64);
c.rotate(0.18f);
c.fillCol="#3a8ad0";
c.beginPath();
c.moveTo(-26,6);
c.lineTo(0,-62);
c.lineTo(26,6);
c.closePath();
c.fill();
c.strokeCol="#e8c040";
c.lineWidth=4;
c.beginPath();
c.moveTo(-18,-12);
c.lineTo(18,-12);
c.moveTo(-10,-34);
c.lineTo(10,-34);
c.stroke();
c.fillCol="#e8c040";
c.beginPath();
c.arc(0,-64,7,0,TAU);
c.fill();
c.restore();
c.restore();
        }
        // [z5_v36art.js]
        public static void drawMikamiFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var col=or(ch.col,"#23262e");var skin=or(ch.skin,"#d8b49a");
c.fillCol=col;
c.beginPath();
c.moveTo(-112,118);
c.quadraticCurveTo(-108,58,-44,50);
c.lineTo(44,50);
c.quadraticCurveTo(108,58,112,118);
c.closePath();
c.fill();
c.fillCol="#e8e8ea";
c.beginPath();
c.moveTo(-22,50);
c.lineTo(0,84);
c.lineTo(22,50);
c.closePath();
c.fill();
c.fillCol="#1a1a20";
c.beginPath();
c.moveTo(-5,58);
c.lineTo(5,58);
c.lineTo(8,98);
c.lineTo(0,108);
c.lineTo(-8,98);
c.closePath();
c.fill();
c.fillCol="#8a8e9a";
c.fillRect(-70,70,22,8);
c.fillCol="#c8a040";
c.fillRect(-68,72,6,4);
drawPixelSword(c,84,96,7.2f,-0.15f);
c.fillCol=shadeS(skin,-0.1f);
c.fillRect(-15,26,30,28);
var fg=c.createRadialGradient(-10,-24,6,0,-8,70);
fg.addColorStop(0,shadeS(skin,0.12f));
fg.addColorStop(1,shadeS(skin,-0.18f));
c.fillCol=fg;
c.beginPath();
c.moveTo(0,-72);
c.bezierCurveTo(40,-72,48,-36,46,-6);
c.bezierCurveTo(44,26,24,46,0,48);
c.bezierCurveTo(-24,46,-44,26,-46,-6);
c.bezierCurveTo(-48,-36,-40,-72,0,-72);
c.fill();
c.fillCol="#0f0f13";
c.beginPath();
c.moveTo(-50,-12);
c.quadraticCurveTo(-54,-82,2,-86);
c.quadraticCurveTo(54,-82,50,-12);
c.quadraticCurveTo(44,-50,20,-56);
c.lineTo(-12,-50);
c.quadraticCurveTo(-40,-44,-50,-12);
c.fill();
c.strokeCol="#b8bcc6";
c.lineWidth=3.2f;
c.strokeRect(-36,-24,28,18);
c.strokeRect(8,-24,28,18);
c.beginPath();
c.moveTo(-8,-16);
c.lineTo(8,-16);
c.stroke();
c.fillCol="rgba(210,230,255,.25)";
c.fillRect(-35,-23,26,16);
c.fillRect(9,-23,26,16);
c.fillCol="rgba(255,255,255,.55)";
c.fillRect(-32,-22,6,3);
c.fillRect(12,-22,6,3);
c.fillCol="#16161a";
c.beginPath();
c.arc(-22,-15,3,0,TAU);
c.arc(22,-15,3,0,TAU);
c.fill();
c.strokeCol="#16161a";
c.lineWidth=3;
c.beginPath();
c.moveTo(-36,-32);
c.lineTo(-10,-30);
c.moveTo(36,-32);
c.lineTo(10,-30);
c.stroke();
c.strokeCol="rgba(90,60,50,.6)";
c.lineWidth=2;
c.beginPath();
c.moveTo(-2,-6);
c.lineTo(-4,10);
c.lineTo(3,12);
c.stroke();
c.strokeCol="#6a3a34";
c.lineWidth=2.6f;
c.beginPath();
c.moveTo(-14,26);
c.quadraticCurveTo(2,26 + jaw * 6,16,23);
c.stroke();
c.restore();
        }
        // [z5_v36art.js] patch 2
        public static void drawNewAnimFace__2(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "ennard"){drawEnnardFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.ennard));return;}
if(id == "mikami"){drawMikamiFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.mikami));return;}
drawNewAnimFace__1(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z9_v37art.js]
        public static void drawKrikTop(Cv c, Killer k, float t)
        {
var ghost=k.krSt > 0;
if(T(ghost)){c.globalAlpha=(k == G.you ? 0.55f : 0.92f);}
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,18,12,0,0,TAU);
c.fill();
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 14) * 0.03f : 0)));
var step=(T(k.moving) ? Mathf.Sin(t * 8) * 4 : 0);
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
        public static void drawKrikFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var mask=or(ch.col2,"#ecebe6");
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
glowDot(c,-18,-28,1.8f,or(ch.eye,"#e8e8e8"),0.8f);
glowDot(c,18,-28,1.8f,or(ch.eye,"#e8e8e8"),0.8f);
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
        public static void drawSuzTop(Cv c, Killer k, float t)
        {
var hop=((T(k.suzHop) && T(k.moving)) ? Mathf.Abs(Mathf.Sin(t * 9)) : 0);
c.fillCol="rgba(0,0,0," + (0.45f - hop * 0.2f) + ")";
c.beginPath();
c.ellipse(2,6,15 - hop * 3,10 - hop * 2,0,0,TAU);
c.fill();
c.save();
c.scaleBy(1 + hop * 0.14f,1 + hop * 0.14f);
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 16) * 0.05f : 0)));
var step=((T(k.moving) && !T(hop)) ? Mathf.Sin(t * 12) * 4 : 0);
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
if(((T(k.suzHop) && T(k.moving)) && random() < 0.2f)){G.fx.Add(new JO{{"type","dust"},{"x",k.x},{"y",k.y + 6},{"t",0.5f}});}
        }
        // [z9_v37art.js]
        public static void drawSuzFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var sk=or(ch.skin,"#efe2da");var col=or(ch.col,"#2a2a30");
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
glowDot(c,-15,ey,1.4f,or(ch.eye,"#c8282a"),0.7f);
glowDot(c,17,ey,1.4f,or(ch.eye,"#c8282a"),0.7f);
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
        public static void draw001Top(Cv c, Killer k, float t)
        {
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,15,10,0,0,TAU);
c.fill();
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 20) * 0.05f : 0)));
var step=(T(k.moving) ? Mathf.Sin(t * 14) * 5 : 0);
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
        public static void draw001Face(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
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
glowDot(c,-18,-24,3.2f,or(ch.eye,"#ffd890"),0.9f);
glowDot(c,18,-24,3.2f,or(ch.eye,"#ffd890"),0.9f);
c.globalAlpha=1;
c.fillCol="#6a6e74";
c.fillRect(-28,10 + jaw * 6,56,20);
c.fillCol="#141416";
c.fillRect(-24,4,48,10 + jaw * 8);
c.fillCol="#e0dcd0";
for(float i=-22;i < 22;i+=5.5f){c.fillRect(i,4,3.6f,5);c.fillRect(i,9 + jaw * 8,3.6f,5);}
c.restore();
        }
        // [z9_v37art.js] patch 3
        public static void drawNewKillTop__3(Cv c, Killer k, float t)
        {
var id=k.ch.id;
if(id == "krik"){drawKrikTop(c,k,t);return;}
if(id == "suzuya"){drawSuzTop(c,k,t);return;}
if(id == "e001"){draw001Top(c,k,t);return;}
drawNewKillTop__2(c,k,t);
        }
        // [z9_v37art.js] patch 3
        public static void drawNewAnimFace__3(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "krik"){drawKrikFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.krik));return;}
if(id == "suzuya"){drawSuzFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.suzuya));return;}
if(id == "e001"){draw001Face(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.e001));return;}
drawNewAnimFace__2(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z9_v37art.js] patch 2
        public static void drawSurvTop__2(Cv c, Surv s, float t)
        {
drawSurvTop__1(c,s,t);
if((((((!T(isPierre(s)) || s.state == "downed") || s.state == "carried") || s.state == "hidden") || s.state == "dead") || s.state == "escaped")){return;}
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
if((T(s.v37bag) && T(len(s.v37bag)))){for(int i=0;i < len(s.v37bag);i++){c.fillCol=ING[s.v37bag[i]].col;c.beginPath();c.arc(s.x - 6 + i * 4,s.y + 16,1.8f,0,TAU);c.fill();}}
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
        public static void skinTopFX__2(Cv c, Ent e, float t)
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
        // [zc_v38c_art.js]
        public static void v38Shadow(Cv c, float rx, float ry)
        {
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,rx,ry,0,0,TAU);
c.fill();
        }
        // [zc_v38c_art.js]
        public static void drawJesterTop(Cv c, Killer k, float t, float ghostA=float.NaN)
        {
var ch=k.ch;
if(!float.IsNaN(ghostA)){c.globalAlpha=ghostA;}
v38Shadow(c,18,12);
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 16) * 0.06f : 0)));
var st=(T(k.moving) ? Mathf.Sin(t * 12) * 4 : 0);
c.fillCol="#1a1020";
c.beginPath();
c.ellipse(st,-7,6,4,0,0,TAU);
c.ellipse(-st,7,6,4,0,0,TAU);
c.fill();
c.fillCol=ch.col;
c.beginPath();
c.ellipse(-2,0,12,14,0,0,TAU);
c.fill();
c.fillCol=ch.col2;
c.save();
c.beginPath();
c.ellipse(-2,0,12,14,0,0,TAU);
c.clip();
for(int i=-2;i < 3;i++){for(int j=-2;j < 3;j++){if(T(i + j & 1)){c.beginPath();c.moveTo(i * 8 - 2,j * 8 - 4);c.lineTo(i * 8 + 2,j * 8);c.lineTo(i * 8 - 2,j * 8 + 4);c.lineTo(i * 8 - 6,j * 8);c.fill();}}}
c.restore();
c.fillCol="#ece4d0";
for(int i=0;i < 10;i++){var a=i / 10f * TAU;c.beginPath();c.arc(3 + Mathf.Cos(a) * 7,Mathf.Sin(a) * 7,3,0,TAU);c.fill();}
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.3f : 0);
c.fillCol=ch.col;
c.beginPath();
c.arc(4,-13 + sw * -3,3.5f,0,TAU);
c.arc(4,13 - sw * 3,3.5f,0,TAU);
c.fill();
c.fillCol="#8a6a40";
c.beginPath();
c.ellipse(5,0,7,6.5f,0,0,TAU);
c.fill();
c.strokeCol="rgba(50,30,10,.5)";
c.lineWidth=0.6f;
for(int i=-5;i < 6;i+=2){c.beginPath();c.moveTo(i + 5,-6);c.lineTo(i + 5,6);c.stroke();}
c.fillCol=ch.col;
c.beginPath();
c.moveTo(1,-4);
c.quadraticCurveTo(-6,-16,-2,-19);
c.lineTo(3,-3);
c.fill();
c.beginPath();
c.moveTo(1,4);
c.quadraticCurveTo(-6,16,-2,19);
c.lineTo(3,3);
c.fill();
c.fillCol=ch.col2;
c.beginPath();
c.arc(-2,-19,2.4f,0,TAU);
c.arc(-2,19,2.4f,0,TAU);
c.fill();
c.strokeCol=ch.eye;
c.lineWidth=1.4f;
c.beginPath();
c.arc(9,-2.6f,2,-0.3f + PI / 2f,PI * 1.5f - 0.3f);
c.stroke();
c.beginPath();
c.arc(9,2.6f,2,-0.3f + PI / 2f,PI * 1.5f - 0.3f);
c.stroke();
c.globalAlpha=1;
        }
        // [zc_v38c_art.js]
        public static void drawEchoTop(Cv c, Killer k, float t, float ghostA=float.NaN)
        {
var ch=k.ch;
if(!float.IsNaN(ghostA)){c.globalAlpha=ghostA;}
v38Shadow(c,14,10);
c.rotate(k.face + ((T(k.moving) ? Mathf.Sin(t * 10) * 0.04f : 0)));
var st=(T(k.moving) ? Mathf.Sin(t * 9) * 5 : 0);
c.strokeCol="#5a5e6a";
c.lineWidth=2.4f;
c.beginPath();
c.moveTo(-2,-4);
c.lineTo(-2 + st,-9);
c.moveTo(-2,4);
c.lineTo(-2 - st,9);
c.stroke();
c.fillCol=ch.col2;
c.beginPath();
c.ellipse(-2,0,6,9,0,0,TAU);
c.fill();
c.strokeCol=ch.col;
c.lineWidth=1;
for(int i=-6;i <= 6;i+=3){c.beginPath();c.moveTo(-6,i);c.lineTo(2,i);c.stroke();}
var sw=(k.swing > 0 ? 1 - (float)k.swing / 0.3f : 0);
c.strokeCol=ch.col;
c.lineWidth=2;
foreach(var sd in new float[]{-1,1}){c.beginPath();c.moveTo(0,sd * 7);c.lineTo(10 + sw * 6,sd * (12 - sw * 4));c.stroke();c.lineWidth=0.8f;for(int f=-1;f <= 1;f++){c.beginPath();c.moveTo(10 + sw * 6,sd * (12 - sw * 4));c.lineTo(17 + sw * 6,sd * (12 - sw * 4) + f * 2.5f);c.stroke();}c.lineWidth=2;}
c.fillCol=ch.col;
c.beginPath();
c.ellipse(4,0,6,5.2f,0,0,TAU);
c.fill();
c.fillCol="#14141c";
c.beginPath();
c.arc(7,-2,1.3f,0,TAU);
c.arc(7,2,1.3f,0,TAU);
c.fill();
glowDot(c,7,-2,0.8f,ch.eye,0.9f);
glowDot(c,7,2,0.8f,ch.eye,0.9f);
c.strokeCol="rgba(159,232,255," + (0.18f + 0.1f * Mathf.Sin(t * 3)) + ")";
c.lineWidth=0.6f;
c.beginPath();
c.moveTo(16,-12);
c.lineTo(24,-18);
c.moveTo(16,12);
c.lineTo(24,18);
c.stroke();
c.globalAlpha=1;
        }
        // [zc_v38c_art.js] patch 4
        public static void drawNewKillTop__4(Cv c, Killer k, float t)
        {
var id=k.ch.id;
if(id == "jester"){drawJesterTop(c,k,t);return;}
if(id == "echo"){drawEchoTop(c,k,t);return;}
drawNewKillTop__3(c,k,t);
        }
        // [zc_v38c_art.js]
        public static void drawJesterFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
c.fillCol=ch.col;
c.beginPath();
c.moveTo(-112,118);
c.quadraticCurveTo(-100,52,-50,40);
c.lineTo(50,40);
c.quadraticCurveTo(100,52,112,118);
c.closePath();
c.fill();
c.save();
c.clip();
c.fillCol=ch.col2;
for(int i=-6;i < 7;i++){c.beginPath();c.moveTo(i * 28,60);c.lineTo(i * 28 + 14,82);c.lineTo(i * 28,104);c.lineTo(i * 28 - 14,82);c.fill();}
c.restore();
c.fillCol="#ece4d0";
for(int i=0;i < 9;i++){c.beginPath();c.ellipse(-64 + i * 16,42,11,8,0,0,TAU);c.fill();}
c.strokeCol="rgba(120,100,80,.5)";
c.lineWidth=1.2f;
for(int i=0;i < 9;i++){c.beginPath();c.ellipse(-64 + i * 16,42,11,8,0,0,TAU);c.stroke();}
var hatC=new[]{ch.col,ch.col2,ch.col};
each(new[]{new float[]{-1,-1},new float[]{0,0},new float[]{1,1}},(_p0,i)=>{var sd=_p0[0];c.fillCol=hatC[i];c.beginPath();c.moveTo(-36 + i * 24,-60);c.quadraticCurveTo(sd * 60,-120 + Mathf.Abs(sd) * 10,sd * 86,-96 + Mathf.Abs(sd) * -6 + ((T(sd) ? 0 : -30)));c.quadraticCurveTo(sd * 20,-80,-12 + i * 24,-60);c.fill();});
c.fillCol="#e0b040";
each(new[]{new float[]{-86,-96},new float[]{0,-126},new float[]{86,-96}},(_p0,i)=>{var (x,y)=_p0;c.beginPath();c.arc(x,y + Mathf.Sin(t * 3 + i) * 2,8,0,TAU);c.fill();});
float R=62;
if((!T(_jFaceMask) || _jFaceMask.R != R)){try{_jFaceMask=jmBuild(R);_jFaceMask.R=R;}catch(System.Exception e){_jFaceMask=null;}}
if(T(_jFaceMask)){var m=_jFaceMask;c.drawImage(m.cv,(float)(-m.cw) / DPR / 2f,(float)(-m.ch) / DPR / 2f - 8,(float)m.cw / DPR,(float)m.ch / DPR);var ga=(float.IsNaN(GA) ? 1 : GA);foreach(var e in m.eyes){glowDot(c,e.cx,e.cy - 8,3,ch.eye,0.7f * ga);}c.strokeCol="#2a1a0a";c.lineWidth=2;var my=(or(m.my,R * 0.45f)) - 8;c.beginPath();c.moveTo(-22,my);c.quadraticCurveTo(0,my + 8 + jaw * 10,22,my);c.stroke();for(int i=-3;i <= 3;i++){if(i == 0){continue;}c.beginPath();c.moveTo(i * 6,my - 4);c.lineTo(i * 6 + ((i > 0 ? 2 : -2)),my + 6 + jaw * 6);c.stroke();}}
c.restore();
        }
        // [zc_v38c_art.js]
        public static void drawEchoFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var ga=(float.IsNaN(GA) ? 1 : GA);
c.strokeCol="rgba(159,232,255,.25)";
c.lineWidth=1;
for(int i=0;i < 6;i++){c.beginPath();c.moveTo(-90 + i * 36,-140);c.quadraticCurveTo(-60 + i * 24,-40,-80 + i * 32,60 + Mathf.Sin(t + i) * 6);c.stroke();}
c.fillCol=ch.col2;
c.beginPath();
c.moveTo(-80,118);
c.quadraticCurveTo(-76,60,-34,46);
c.lineTo(34,46);
c.quadraticCurveTo(76,60,80,118);
c.closePath();
c.fill();
c.strokeCol=ch.col;
c.lineWidth=2;
for(int y=60;y < 118;y+=12){c.beginPath();c.moveTo(-50,y);c.lineTo(50,y);c.stroke();}
c.fillCol="#4a4e5a";
c.fillRect(-6,26,12,26);
foreach(var sd in new float[]{-1,1}){c.save();c.translate(sd * 72,90);c.rotate(sd * -0.25f);c.fillCol=ch.col;c.fillRect(-7,-30,14,30);for(int f=0;f < 4;f++){c.beginPath();c.moveTo(-7 + f * 4.6f,-30);c.lineTo(-5 + f * 4.6f,-70 - f % 2 * 8);c.lineTo(-3 + f * 4.6f,-30);c.fill();}c.restore();}
var g=c.createRadialGradient(-12,-40,6,0,-20,80);
g.addColorStop(0,"#f4f6fa");
g.addColorStop(0.7f,ch.col);
g.addColorStop(1,shadeS(ch.col,-0.4f));
c.fillCol=g;
c.beginPath();
c.moveTo(0,-92);
c.bezierCurveTo(34,-92,40,-50,36,-10);
c.bezierCurveTo(32,20,18,34,0,36);
c.bezierCurveTo(-18,34,-32,20,-36,-10);
c.bezierCurveTo(-40,-50,-34,-92,0,-92);
c.fill();
c.strokeCol="rgba(60,64,80,.4)";
c.lineWidth=1.4f;
c.beginPath();
c.moveTo(-36,-30);
c.lineTo(36,-30);
c.moveTo(0,-92);
c.lineTo(0,-60);
c.stroke();
c.fillCol="#0a0a12";
c.beginPath();
c.ellipse(-14,-26,8,11,0,0,TAU);
c.ellipse(14,-26,8,11,0,0,TAU);
c.fill();
glowDot(c,-14,-24,2.6f,ch.eye,0.9f * ga);
glowDot(c,14,-24,2.6f,ch.eye,0.9f * ga);
c.strokeCol="#1a1a24";
c.lineWidth=2;
c.beginPath();
c.moveTo(-14,12);
c.lineTo(14,12 + jaw * 4);
c.stroke();
for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(i * 6,8);c.lineTo(i * 6,16 + jaw * 4);c.stroke();}
c.restore();
        }
        // [zc_v38c_art.js] patch 4
        public static void drawNewAnimFace__4(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "jester"){drawJesterFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.jester));return;}
if(id == "echo"){drawEchoFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.echo));return;}
drawNewAnimFace__3(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [zg_v40c_game.js]
        public static void drawSoulTop(Cv c, Killer k, float t)
        {
var x=k.x;var y=k.y;
c.save();
c.translate(x,y);
for(int i=0;i < 6;i++){var a=t * 2 + i;c.fillCol="rgba(10,10,14," + (0.35f - i * 0.04f) + ")";c.beginPath();c.arc(Mathf.Cos(a) * 3 - Mathf.Cos(k.face) * i * 4,Mathf.Sin(a) * 3 - Mathf.Sin(k.face) * i * 4,14 - i * 1.5f,0,TAU);c.fill();}
c.fillCol="#050507";
c.beginPath();
c.arc(0,0,11,0,TAU);
c.fill();
c.strokeCol="rgba(200,206,220,.45)";
c.lineWidth=1.5f;
c.beginPath();
c.arc(0,0,13 + Mathf.Sin(t * 5) * 1.5f,0,TAU);
c.stroke();
c.rotate(k.face);
glowDot(c,6,-3,1.2f,"#e8ecf4",0.9f);
glowDot(c,6,3,1.2f,"#e8ecf4",0.9f);
c.restore();
var S_=k.v40soul;
if(T(S_)){c.fillCol="rgba(232,236,244,.8)";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText((S_.exitT >= 0 ? "…" : Mathf.Ceil(S_.t) + " с"),x,y - 20);}
        }
        // [zg_v40c_game.js] patch 2
        public static void drawKillTop__2(Cv c, Killer k, float t)
        {
if(T(k.v40soul)){var V=viewEnt();if(V == k){drawSoulTop(c,k,t);}return;}
drawKillTop__1(c,k,t);
if(T(k.v40hold)){var s=k.v40hold.s;if(T(s)){c.strokeCol="rgba(255,90,90,.7)";c.lineWidth=2;c.setLineDash(new float[]{3,3});c.beginPath();c.arc(s.x,s.y,s.r + 6,0,TAU);c.stroke();c.setLineDash(new List<object>());}}
if(k.v40block > 0){c.save();c.translate(k.x + 12,k.y - 16);c.rotate(0.7f);c.fillCol="#c8ccd2";c.fillRect(-1,-9,2.5f,12);c.fillCol="#3a2414";c.fillRect(-1.5f,3,3.5f,5);c.restore();}
        }
        // [zg_v40c_game.js] patch 3
        public static void drawSurvTop__3(Cv c, Surv s, float t)
        {
if(T(s.v40lake)){var V=viewEnt();if(((T(V) && V.kind == 'k') && V != s)){return;}c.save();c.globalAlpha=0.55f;c.fillCol="#e8e4d8";c.beginPath();c.ellipse(s.x,s.y,6.5f,8,0,0,TAU);c.fill();c.restore();return;}
drawSurvTop__2(c,s,t);
if(T(s.v40held)){c.strokeCol="rgba(255,60,60,.8)";c.lineWidth=2;c.beginPath();c.arc(s.x,s.y,s.r + 3,0,TAU);c.stroke();}
if(s.v40scare > 0){c.fillCol="#e8ecf4";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("!!",s.x,s.y - 22);}
if((T(s.v40choke) && s.state == "downed")){c.fillCol="#ff8a8a";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText("задыхается " + Mathf.Ceil(s.bleed),s.x,s.y - 24);}
        }
        // [zg_v40e_art.js] (redefined)
        public static void drawEnnardBody(Cv c, Killer k, float t, float alpha)
        {
c.save();
c.globalAlpha*=alpha;
var mv=(T(k.moving) ? 1 : 0);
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
for(int i=0;i < 5;i++){var y=-11 + i * 5.5f;drawWireTube(c,new float[]{-9,y,-3,y + Mathf.Sin(t * 2 + i) * 1.2f,3,y},2.4f,(T(i % 2) ? "#3a3e48" : "#4a4e58"));}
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
for(int i=0;i < 9;i++){var y=60 + i * 7;drawWireTube(c,new float[]{-96 + i * 2,y + Mathf.Sin(t + i) * 2,-30,y - 4,30,y + 3,96 - i * 2,y + Mathf.Cos(t * 0.9f + i) * 2},6,(T(i % 2) ? "#3a3e48" : "#4c515c"));}
for(int i=0;i < 5;i++){drawWireTube(c,new float[]{-14 + i * 7,54,-12 + i * 6 + Mathf.Sin(t * 1.4f + i) * 2,30},6,(T(i % 2) ? "#2c2f37" : "#3e434d"));}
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
        public static void drawDrownedTop(Cv c, Killer k, float t)
        {
var ch=k.ch;
var mv=(T(k.moving) ? 1 : 0);
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,17,12,0,0,TAU);
c.fill();
if(T(k.v40dive)){var p=1 - (float)k.v40dive.t / DZ.DIVE_T;c.save();c.globalAlpha=Mathf.Max(0,1 - p * 1.6f);}
c.rotate(k.face + ((T(mv) ? Mathf.Sin(t * 7) * 0.05f : 0)));
var step=(T(mv) ? Mathf.Sin(t * 7) * 3.5f : 0);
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
if(T(k.v40dive)){c.restore();}
if((T(mv) || T(k.v40dive))){var ph=t * 2 % 1;c.fillCol="rgba(160,230,255," + 0.6f * (1 - ph) + ")";c.beginPath();c.arc(-10 - ph * 6,Mathf.Sin(t * 5) * 6,1.3f,0,TAU);c.fill();}
        }
        // [zg_v40e_art.js]
        public static void drawDrownedFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var ga=(float.IsNaN(GA) ? 1 : GA);
ch=or(ch,KMAP.drowned);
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
fg.addColorStop(0,shadeS(or(ch.skin,"#6a8a7a"),0.1f));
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
        // [zg_v40e_art.js] patch 5
        public static void drawNewKillTop__5(Cv c, Killer k, float t)
        {
if(k.ch.id == "drowned"){drawDrownedTop(c,k,t);return;}
drawNewKillTop__4(c,k,t);
        }
        // [zg_v40e_art.js] patch 5
        public static void drawNewAnimFace__5(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "drowned"){drawDrownedFace(c,cx,cy,S,t,or(jaw,0),GA,or(ch,KMAP.drowned));return;}
{drawNewAnimFace__4(c,id,cx,cy,S,t,jaw,GA,ch);return;}
        }
        // [zg_v40e_art.js]
        public static void drawArthurFace(Cv c, float cx, float cy, float S, string mood, Ch h)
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
(T(c.roundRect) ? c.roundRect(-14,-70,28,74,8) : c.rect(-14,-70,28,74));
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
for(int i=0;i < 4;i++){c.beginPath();(T(c.roundRect) ? c.roundRect(-14 + i * 7.5f,-92,6,24,3) : c.rect(-14 + i * 7.5f,-92,6,24));c.fill();}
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
if(!T(bl)){c.fillCol="#ece8e0";c.beginPath();c.ellipse(-17,ey,9,(T(sc) ? 7 : 5),0,0,TAU);c.ellipse(17,ey,9,(T(sc) ? 7 : 5),0,0,TAU);c.fill();c.fillCol="#3a5a7a";c.beginPath();c.arc(-16,ey + 0.5f,3.8f,0,TAU);c.arc(18,ey + 0.5f,3.8f,0,TAU);c.fill();c.fillCol="#0a0a0a";c.beginPath();c.arc(-16,ey + 0.5f,1.8f,0,TAU);c.arc(18,ey + 0.5f,1.8f,0,TAU);c.fill();}else {c.strokeCol=shadeS(h.skin,-0.45f);c.lineWidth=2;c.beginPath();c.moveTo(-26,ey);c.lineTo(-8,ey);c.moveTo(8,ey);c.lineTo(26,ey);c.stroke();}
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
if(T(sc)){c.ellipse(0,27,7,5,0,0,TAU);}else {c.moveTo(-12,26);c.quadraticCurveTo(0,30,12,26);}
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
if(id == "arthur"){drawArthurFace(c,cx,cy,S,mood,or(chx,HMAP.arthur));return;}
{drawHunterFace__2(c,id,cx,cy,S,mood,chx);return;}
        }
        // [zg_v40e_art.js] patch 4
        public static void drawSurvTop__4(Cv c, Surv s, float t)
        {
drawSurvTop__3(c,s,t);
if((((((!T(s.ch) || s.ch.id != "arthur") || s.state == "dead") || s.state == "escaped") || T(s.hidden)) || T(s.v40lake))){return;}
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
c.fillCol=or(s.ch.hair,"#e8d088");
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
return (T(m) ? new JO{{"name",m[0]},{"motif",m[1]},{"a",m[2]},{"b",m[3]},{"c",m[4]}} : new JO{{"name","Мейнстоун"},{"motif","star"},{"a","#20242c"},{"b","#ffd24a"},{"c","#fff6c0"}});
        }
        // [zg_v40e_art.js]
        public static float mixHex(float a, float b, float f)
        {
float p(float x)=>parseInt(slice(x,1));
var A=p(a);var B=p(b);
float ch(float s)=>jround((A >> s & 255) * (1 - f) + (B >> s & 255) * f);
return "#" + slice(str(1 << 24 | ch(16) << 16 | ch(8) << 8 | ch(0)),1);
        }
        // [zg_v40e_art.js]
        public static float msPal(Ch @base, string id, float st)
        {
var T=msTheme(id);
var f=0.25f + st * 0.1f;
var o=new JO{{"col",mixHex(or((@base).col,"#444444"),T.a,f)},{"col2",mixHex(or(or((@base).col2,(@base).col),"#888888"),T.b,Mathf.Min(0.9f,f + 0.1f))}};
if(st >= 3){o.eye=T.c;}
if((T((@base).hair) && st >= 4)){o.hair=mixHex((@base).hair,T.b,0.35f);}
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
var id=(T(ch.@base) ? (ch.@base).id : ch.id);
var T=msTheme(id);
var st=or(ch.msStage,1);
var R=mulberry(91 + st);
c.save();
if(st >= 3){c.globalCompositeOperation="lighter";var g=c.createRadialGradient(w / 2f,h / 2f,w * 0.28f,w / 2f,h / 2f,w * 0.66f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,hexA(T.b,0.12f + 0.05f * st + 0.05f * Mathf.Sin(t * 2)));c.fillCol=g;c.fillRect(0,0,w,h);c.globalCompositeOperation="source-over";}
c.strokeCol=hexA(T.b,0.55f + 0.1f * Mathf.Min(st,4));
c.lineWidth=w * (0.008f + 0.003f * st);
c.beginPath();
c.arc(w / 2f,h / 2f,w * 0.46f,0,TAU);
c.stroke();
if(st >= 2){var n=3 * st;for(int i=0;i < n;i++){var x=w * (0.08f + R() * 0.84f);var y0=h * (0.1f + R() * 0.85f);var y=((y0 - t * h * 0.04f * (0.5f + R())) % h + h) % h;msMotif(c,T.motif,x,y,w * (0.018f + R() * 0.016f),t,(T(i % 3) ? T.b : T.c),i);}}
if(st >= 4){var n=(st - 3) * 2;for(int i=0;i < n;i++){var a=t * 0.7f + (float)(i * TAU) / n;msMotif(c,T.motif,w / 2f + Mathf.Cos(a) * w * 0.42f,h / 2f + Mathf.Sin(a) * h * 0.42f,w * 0.035f,t,T.c,i);}}
if(st >= 5){c.strokeCol=hexA(T.c,0.7f);c.lineWidth=w * 0.012f;c.beginPath();c.arc(w / 2f,h * 0.2f,w * 0.18f,PI * 1.1f,PI * 1.9f);c.stroke();c.fillCol=T.c;for(int i=0;i < 5;i++){var a=PI * (1.15f + i * 0.175f);star(c,w / 2f + Mathf.Cos(a) * w * 0.18f,h * 0.2f + Mathf.Sin(a) * w * 0.18f,w * 0.016f * (1 + 0.3f * Mathf.Sin(t * 4 + i)));}}
if(st >= 6){c.globalCompositeOperation="lighter";var p=t * 0.25f % 1;var g=c.createLinearGradient(0,0,w,h);g.addColorStop(Mathf.Max(0,p - 0.08f),"rgba(0,0,0,0)");g.addColorStop(p,hexA(T.c,0.28f));g.addColorStop(Mathf.Min(1,p + 0.08f),"rgba(0,0,0,0)");c.fillCol=g;c.fillRect(0,0,w,h);c.globalCompositeOperation="source-over";}
for(int i=0;i < 6;i++){c.fillCol=(i < st ? T.c : "rgba(255,255,255,.18)");c.beginPath();var x=w / 2f + (i - 2.5f) * w * 0.05f;var y=h * 0.93f;c.moveTo(x,y - w * 0.016f);c.lineTo(x + w * 0.012f,y);c.lineTo(x,y + w * 0.016f);c.lineTo(x - w * 0.012f,y);c.closePath();c.fill();}
c.restore();
        }
        // [zg_v40e_art.js]
        public static void msTopFX(Cv c, Ent e, float t)
        {
var ch=e.ch;
var id=(T(ch.@base) ? (ch.@base).id : ch.id);
var T=msTheme(id);
var st=or(ch.msStage,1);
var x=e.x;var y=e.y;var r=(or(e.r,14)) + 5;
c.strokeCol=hexA(T.b,0.3f + 0.06f * st + 0.15f * Mathf.Sin(t * 3));
c.lineWidth=1.5f + st * 0.3f;
c.beginPath();
c.arc(x,y,r,0,TAU);
c.stroke();
var n=Mathf.Min(st,5);
for(int i=0;i < n;i++){var a=t * (1 + st * 0.15f) + (float)(i * TAU) / n;msMotif(c,T.motif,x + Mathf.Cos(a) * (r + 3),y + Mathf.Sin(a) * (r + 3),2 + st * 0.35f,t,(T(i % 2) ? T.b : T.c),i);}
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
        // [zg_v40e_art.js] patch 6
        public static float drawNewAnimFace__6(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
var r=drawNewAnimFace__5(c,id,cx,cy,S,t,jaw,GA,ch);
if(((id == "echo" && T(ch)) && ch.fx == "puppet")){c.save();c.translate(cx,cy);c.scaleBy(S / 100f,S / 100f);puppetMarks(c,t);c.restore();}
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
for(int i=0;i < 6;i++){var x0=(i < 3 ? w * (0.04f + i * 0.06f) : w * (0.96f - (i - 3) * 0.06f));c.strokeCol=(T(i % 2) ? "#2f7a3a" : "#3a9a4a");c.lineWidth=w * 0.018f;c.beginPath();c.moveTo(x0,h);for(int k=1;k <= 5;k++){c.lineTo(x0 + Mathf.Sin(t * 1.5f + k * 0.9f + i) * w * 0.03f,h - k * h * 0.09f);}c.stroke();}
for(int i=0;i < 3;i++){var p=(t * 0.08f + i * 0.37f) % 1;var x=(T(i % 2) ? w * (1.1f - p * 1.2f) : w * (-0.1f + p * 1.2f));var y=h * (0.25f + i * 0.22f) + Mathf.Sin(t * 2 + i) * h * 0.02f;var d=(T(i % 2) ? -1 : 1);c.save();c.translate(x,y);c.scaleBy(d,1);c.fillCol=(new string[]{"#e8a040","#7fd8ff","#c8e0e8"})[i];c.beginPath();c.ellipse(0,0,w * 0.035f,h * 0.016f,0,0,TAU);c.fill();c.beginPath();c.moveTo(-w * 0.03f,0);c.lineTo(-w * 0.055f,-h * 0.014f);c.lineTo(-w * 0.055f,h * 0.014f);c.closePath();c.fill();c.fillCol="#000";c.beginPath();c.arc(w * 0.02f,-h * 0.004f,w * 0.004f,0,TAU);c.fill();c.restore();}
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
        public static void skinTopFX__3(Cv c, Ent e, float t)
        {
var fx=and(e.ch,e.ch.fx);
if(fx == "ms"){msTopFX(c,e,t);return;}
var x=e.x;var y=e.y;
if(fx == "wjason"){var p=t * 1.5f % 1;c.fillCol="rgba(160,230,255," + 0.7f * (1 - p) + ")";c.beginPath();c.arc(x - 4 + Mathf.Sin(t * 3) * 3,y + 6 + p * 6,1.5f,0,TAU);c.fill();for(int i=0;i < 2;i++){var q=(t * 0.8f + i * 0.5f) % 1;c.strokeCol="rgba(220,250,255," + 0.7f * (1 - q) + ")";c.lineWidth=1;c.beginPath();c.arc(x + 6 - i * 10,y - 8 - q * 14,1.6f + i,0,TAU);c.stroke();}c.strokeCol="#3a9a4a";c.lineWidth=1.4f;c.beginPath();c.moveTo(x - 8,y - 2);c.quadraticCurveTo(x - 13,y + 2 + Mathf.Sin(t * 3) * 2,x - 11,y + 8);c.stroke();return;}
if(fx == "puppet"){c.strokeCol="rgba(230,230,240,.25)";c.lineWidth=0.8f;foreach(var s in new float[]{-1,1}){c.beginPath();c.moveTo(x + s * 6,y);c.lineTo(x + s * 10,y - 40);c.stroke();}return;}
if(fx == "illidan"){c.fillCol="rgba(90,255,100," + (0.35f + 0.2f * Mathf.Sin(t * 6)) + ")";for(int i=0;i < 3;i++){var a=t * 3 + i * 2.1f;c.beginPath();c.arc(x + Mathf.Cos(a) * (e.r + 5),y + Mathf.Sin(a) * (e.r + 5),2.4f,0,TAU);c.fill();}return;}
if(fx == "ultron"){c.strokeCol="rgba(255,50,50," + (0.3f + 0.2f * Mathf.Sin(t * 5)) + ")";c.lineWidth=2;c.beginPath();c.arc(x,y,e.r + 5,0,TAU);c.stroke();return;}
{skinTopFX__2(c,e,t);return;}
        }
        // [zg_v40e_art.js] patch 4
        public static float drawHunterFace__4(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
var t=now() / 1000f;
var ph=len(id) * 0.37f % 1;
var by=Mathf.Sin(t * 1.6f + ph * 6) * S * 0.012f;var sc=1 + Mathf.Sin(t * 1.6f + ph * 6) * 0.008f;
c.save();
c.translate(cx,cy + by);
c.scaleBy(1,sc);
c.translate(-cx,-cy);
var r=/*call*/drawHunterFace__3(c,id,cx,cy,S,mood,chx);
c.restore();
if((T(BLINK_IDS[id]) && mood != "scared")){var bt=(t + ph * 3.1f) % 3.7f;if(bt < 0.13f){var h=or(chx,HMAP[id]);c.save();c.translate(cx,cy + by);c.scaleBy(S / 100f,S / 100f);c.fillCol=or(h.skin,"#e0b89a");c.beginPath();c.ellipse(-17,-8,11.5f,7.5f,0,0,TAU);c.ellipse(17,-8,11.5f,7.5f,0,0,TAU);c.fill();c.strokeCol=shadeS(or(h.skin,"#e0b89a"),-0.45f);c.lineWidth=1.8f;c.beginPath();c.moveTo(-27,-8);c.quadraticCurveTo(-17,-4,-7,-8);c.moveTo(7,-8);c.quadraticCurveTo(17,-4,27,-8);c.stroke();c.restore();}}
return r;
        }
        // [zg_v40e_art.js]
        public static void v40AnimPortrait(Cv cv, string side, string id, float opt)
        {
if(!T(cv)){return;}
ANIMS=ANIMS.WhereL((a)=>a.cv != cv);
ANIMS.Add(new JO{{"cv",cv},{"lazy",1},{"fn",()=>{try{portrait(cv,side,id,opt);}catch(System.Exception e){}}}});
        }
        // final layer: drawSurvTop -> drawSurvTop__4
        public static void drawSurvTop(Cv c, Surv s, float t) { drawSurvTop__4(c,s,t); }
        // final layer: drawKillTop -> drawKillTop__2
        public static void drawKillTop(Cv c, Killer k, float t) { drawKillTop__2(c,k,t); }
        // final layer: drawHunterFace -> drawHunterFace__4
        public static float drawHunterFace(Cv c, string id, float cx, float cy, float S, string mood, Ch chx) => drawHunterFace__4(c,id,cx,cy,S,mood,chx);
        // final layer: skinPortraitFX -> skinPortraitFX__3
        public static float skinPortraitFX(Cv c, string fx, float w, float h, float t, Ch ch) => skinPortraitFX__3(c,fx,w,h,t,ch);
        // final layer: skinTopFX -> skinTopFX__3
        public static void skinTopFX(Cv c, Ent e, float t) { skinTopFX__3(c,e,t); }
        // final layer: drawNewKillTop -> drawNewKillTop__5
        public static void drawNewKillTop(Cv c, Killer k, float t) { drawNewKillTop__5(c,k,t); }
        // final layer: drawNewAnimFace -> drawNewAnimFace__6
        public static float drawNewAnimFace(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch) => drawNewAnimFace__6(c,id,cx,cy,S,t,jaw,GA,ch);
    }
}
