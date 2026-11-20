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
        // [d_draw.js]
        public static void glowDot(Cv c, float x, float y, float r, string col, float a)
        {
var g=c.createRadialGradient(x,y,0,x,y,r * 3);
g.addColorStop(0,col);
g.addColorStop(0.3f,col);
g.addColorStop(1,"rgba(0,0,0,0)");
c.globalAlpha=(float.IsNaN(a) ? 1 : a);
c.fillCol=g;
c.beginPath();
c.arc(x,y,r * 3,0,TAU);
c.fill();
c.globalAlpha=1;
c.fillCol="#fff";
c.beginPath();
c.arc(x,y,r * 0.5f,0,TAU);
c.fill();
        }
        // [d_draw.js]
        public static Dictionary<string,float> ANIM_TALL=new Dictionary<string,float>{{"huntsman",1},{"springtrap",1}};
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
var step=(jt(s.moving) ? Mathf.Sin(t * ((jt(s.sprint) ? 18 : 12))) * 4 : 0);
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
if(id == "cassidy"){c.fillCol="#2a1238";c.beginPath();c.moveTo(-2,-11);c.quadraticCurveTo(-16 - ((jt(s.moving) ? Mathf.Sin(t * 10) * 2 : 0)),0,-2,11);c.closePath();c.fill();c.fillCol=ch.col2;c.beginPath();c.arc(-9,-3,0.9f,0,TAU);c.arc(-11,4,0.9f,0,TAU);c.fill();}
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
if((s.hp < (jor(s.maxHp,2)) && s.state == "normal")){c.fillCol="#ffd23a";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("!",x,y - 16);}
        }
        // [d_draw.js]
        public static void drawKillTop__0(Cv c, Killer k, float t)
        {
var ch=k.ch;var x=k.x;var y=k.y;
if(ch.id == "jasonk"){drawJasonTop(c,k,t,false);return;}
if(jt(NEWK[ch.id])){c.save();c.translate(x,y);drawNewKillTop(c,k,t);c.restore();skinTopFX(c,k,t);if(jt(k.carry)){drawCarried(c,k,t);}if(k.stun > 0){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}return;}
c.save();
c.translate(x,y);
c.fillCol="rgba(0,0,0,.45)";
c.beginPath();
c.ellipse(2,6,19,13,0,0,TAU);
c.fill();
var jit=(jt(k.moving) ? Mathf.Sin(t * 20) * 0.04f : 0);
c.rotate(k.face + jit);
var id=ch.id;var col=ch.col;var col2=ch.col2;
var step=(jt(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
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
if(jt(k.carry)){drawCarried(c,k,t);}
if(k.stun > 0){c.fillCol="#fff";for(int i=0;i < 3;i++){var a=t * 5 + i * TAU / 3f;star(c,x + Mathf.Cos(a) * 14,y - 20 + Mathf.Sin(a) * 4,3.5f);}}
        }
        // [d_draw.js]
        public static void drawCarried(Cv c, Killer k, float t)
        {
var s=k.carry;
c.save();
c.translate(k.x,k.y);
c.rotate(k.face);
c.fillCol=s.ch.col;
c.beginPath();
c.ellipse(-2,0,6,14,0,0,TAU);
c.fill();
c.fillCol=s.ch.skin;
c.beginPath();
c.arc(-2,-13,5,0,TAU);
c.fill();
c.restore();
        }
        // [d_draw.js]
        public static void drawAnimFace(Cv c, string id, float cx, float cy, float S, float t, float jaw, float glow, Ch chx)
        {
var ch=jor(chx,KMAP[id]);
if(id == "jasonk"){drawJasonFace(c,cx,cy,S,t,ch,glow,false);return;}
if(ch.fx == "pumpkin"){drawPumpkinAnim(c,id,cx,cy,S,t,jor(jaw,0),ch,glow);return;}
if(jt(NEWK[id])){drawNewAnimFace(c,id,cx,cy,S,t,jor(jaw,0),(float.IsNaN(glow) ? 1 : glow),ch);return;}
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
jaw=jor(jaw,0);
var col=ch.col;var col2=ch.col2;var dk=shadeS(col,-0.45f);var lt=shadeS(col,0.25f);
var GA=(float.IsNaN(glow) ? 1 : glow);
void eye(float x,float y,float r,float slit,float a){c.fillCol="#050305";c.beginPath();c.ellipse(x,y,r * 1.25f,r,0,0,TAU);c.fill();var g=c.createRadialGradient(x,y,0,x,y,r * 2.4f);g.addColorStop(0,ch.eye);g.addColorStop(0.25f,ch.eye);g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 2.4f,0,TAU);c.fill();c.fillCol="#fff";if(jt(slit)){c.fillRect(x - r * 0.7f,y - r * 0.15f,r * 1.4f,r * 0.3f);}else {c.beginPath();c.arc(x,y,r * 0.32f,0,TAU);c.fill();}c.globalAlpha=1;}
void pin(float x,float y,float r,float a){var g=c.createRadialGradient(x,y,0,x,y,r * 3);g.addColorStop(0,ch.eye);g.addColorStop(0.3f,hexA(ch.eye,0.6f));g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 3,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x,y,r * 0.45f,0,TAU);c.fill();c.globalAlpha=1;}
void teeth(float x0,float x1,float y,float h,float n,float dir,float colT){c.fillCol=jor(colT,"#ddd6c0");var w=((float)(x1 - x0)) / n;for(int i=0;i < n;i++){c.fillRect(x0 + i * w + 1,y,w - 2,h * dir);}c.fillCol="rgba(0,0,0,.3)";for(int i=0;i < n;i++){c.fillRect(x0 + i * w + 1,y + h * dir * 0.7f,w - 2,h * dir * 0.3f);}}
Grad grad(float x,float y,float r,float a,float b){var g=c.createRadialGradient(x - r * 0.3f,y - r * 0.4f,r * 0.1f,x,y,r * 1.1f);g.addColorStop(0,a);g.addColorStop(1,b);return g;}
void crack(float pts,float w){c.strokeCol="rgba(0,0,0,.55)";c.lineWidth=jor(w,2);c.beginPath();c.moveTo(pts[0],pts[1]);for(int i=2;i < jlen(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}c.stroke();}
void wire(float x,float y,float dx,float dy,float colW,float sw){c.strokeCol=colW;c.lineWidth=3;c.beginPath();c.moveTo(x,y);c.bezierCurveTo(x + dx * 0.3f,y + dy * 0.6f,x + dx * 0.8f + (jor(sw,0)) * Mathf.Sin(t * 2),y + dy * 0.5f,x + dx + (jor(sw,0)) * Mathf.Sin(t * 2 + 1),y + dy);c.stroke();c.fillCol="#d8c070";c.fillRect(x + dx + (jor(sw,0)) * Mathf.Sin(t * 2 + 1) - 1.5f,y + dy - 1,3,4);}
void blot(float x,float y,float r,float colB){c.fillCol=colB;c.beginPath();for(int i=0;i < 9;i++){var a=i / 9f * TAU;var rr=r * (0.7f + 0.3f * Mathf.Sin(i * 2.7f + x));c.lineTo(x + Mathf.Cos(a) * rr,y + Mathf.Sin(a) * rr);}c.closePath();c.fill();}
if(id == "chorist"){c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(0,-6,100,112,0,0,TAU);c.fill();c.fillCol="#120c16";c.beginPath();c.ellipse(0,-2,80,96,0,0,TAU);c.fill();for(int i=-6;i <= 6;i++){c.fillCol=(jt(i % 2) ? "#e2dacb" : "#bdb4a4");c.beginPath();c.ellipse(i * 15,100,12,17,0,0,TAU);c.fill();}c.fillCol=grad(0,-16,80,"#f4eee0",shadeS(col2,-0.4f));c.beginPath();c.ellipse(0,-14,58,78,0,0,TAU);c.fill();c.strokeCol="rgba(40,30,40,.6)";c.lineWidth=2;c.beginPath();c.arc(-22,-46,14,PI * 1.15f,PI * 1.85f);c.moveTo(8,-60);c.arc(22,-46,14,PI * 1.15f,PI * 1.85f);c.stroke();c.fillCol="#0d090e";c.beginPath();c.ellipse(-22,-28,13,10,0,0,TAU);c.ellipse(22,-28,13,10,0,0,TAU);c.fill();c.strokeCol="rgba(30,22,30,.55)";c.lineWidth=3;c.beginPath();c.moveTo(-24,-18);c.quadraticCurveTo(-27,0,-22,14);c.moveTo(-18,-18);c.lineTo(-17,-4);c.moveTo(20,-18);c.quadraticCurveTo(22,-4,19,6);c.stroke();pin(-22,-28,4.5f);pin(22,-28,4.5f);float my=26;c.fillCol="#0b080c";c.beginPath();c.ellipse(0,my + jaw * 6,11 + jaw * 5,13 + jaw * 14,0,0,TAU);c.fill();c.strokeCol="#4a4650";c.lineWidth=2;for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(-8 - jaw * 3,my + jaw * 6 + i * 5);c.lineTo(8 + jaw * 3,my + jaw * 6 + i * 5);c.stroke();}c.beginPath();c.moveTo(18,8);c.lineTo(40,-8);c.lineTo(54,4);c.lineTo(52,36);c.lineTo(32,58);c.lineTo(14,44);c.lineTo(24,26);c.closePath();c.fillCol="#141016";c.fill();c.fillCol="#5a5a62";c.fillRect(24,30,24,7);teeth(25,47,37,6,4,1,"#9a9aa2");c.fillCol="#3a3a40";c.beginPath();c.arc(40,8,6,0,TAU);c.fill();c.fillCol="#777";c.beginPath();c.arc(40,8,2,0,TAU);c.fill();wire(46,40,8,34,"#7a2a2a",3);wire(36,46,-4,30,"#2a4a7a",2);crack(new float[]{-6,-92,-2,-70,-10,-56,-4,-40});crack(new float[]{30,-70,38,-52,34,-40});crack(new float[]{-44,10,-30,22,-36,40},1.5f);}else {if(id == "huntsman"){void ant(float s){c.save();c.scaleBy(s,1);c.lineCap="round";void P(){c.beginPath();c.moveTo(-28,-64);c.quadraticCurveTo(-62,-92,-72,-150);c.moveTo(-52,-98);c.lineTo(-100,-118);c.moveTo(-66,-126);c.lineTo(-42,-156);c.moveTo(-70,-142);c.lineTo(-100,-166);}c.strokeCol="#4a2e1a";c.lineWidth=11;P();c.stroke();c.strokeCol="#7a4a28";c.lineWidth=5;P();c.stroke();c.strokeCol="rgba(30,16,8,.8)";c.lineWidth=2;for(int i=0;i < 9;i++){var yy=-74 - i * 9;var xx=-34 - i * 4.4f;c.beginPath();c.moveTo(xx - 5,yy + 2);c.lineTo(xx + 5,yy - 2);c.stroke();}c.restore();}ant(1);ant(-1);c.fillCol=dk;c.beginPath();c.ellipse(-58,-50,24,11,-0.5f,0,TAU);c.ellipse(58,-50,24,11,0.5f,0,TAU);c.fill();c.fillCol="#2f3a28";c.beginPath();c.moveTo(-90,110);c.lineTo(-60,60);c.lineTo(-20,72);c.lineTo(0,96);c.lineTo(20,72);c.lineTo(60,60);c.lineTo(90,110);c.closePath();c.fill();c.fillCol=grad(0,-10,90,lt,dk);c.beginPath();c.moveTo(-50,-70);c.quadraticCurveTo(0,-104,50,-70);c.quadraticCurveTo(64,-10,34,50);c.quadraticCurveTo(0,84,-34,50);c.quadraticCurveTo(-64,-10,-50,-70);c.fill();c.fillCol="#38383c";c.beginPath();c.moveTo(-42,-70);c.lineTo(-12,-82);c.lineTo(-4,-60);c.lineTo(-20,-50);c.lineTo(-40,-54);c.closePath();c.fill();c.fillCol="#777";jeach(new[]{new float[]{-34,-66},new float[]{-14,-72},new float[]{-18,-56}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,2,0,TAU);c.fill();});c.fillCol="#0c0806";c.beginPath();c.ellipse(-26,-28,14,11,0.2f,0,TAU);c.ellipse(26,-28,14,11,-0.2f,0,TAU);c.fill();eye(-26,-28,9);pin(26,-28,2.5f,0.4f);c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(0,34,32,30,0,0,TAU);c.fill();c.fillCol="#120a06";c.beginPath();c.ellipse(0,14,12,8,0,0,TAU);c.fill();c.strokeCol="rgba(20,10,4,.8)";c.lineWidth=2;for(int i=0;i < 5;i++){var yy=-4 + i * 12;c.beginPath();c.moveTo(-36,yy);c.lineTo(-28,yy + 4);c.moveTo(-36,yy + 4);c.lineTo(-28,yy);c.stroke();}c.fillCol="#0a0606";c.beginPath();c.ellipse(0,52 + jaw * 14,26,3 + jaw * 20,0,0,TAU);c.fill();teeth(-22,22,49 - jaw * 2,7,6,1,"#a8a8a0");teeth(-20,20,55 + jaw * 30,7,5,-1,"#a8a8a0");c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(0,64 + jaw * 32,24,10,0,0,TAU);c.fill();wire(-40,-58,-14,40,"#6a2a20",2);crack(new float[]{30,-70,40,-52,34,-40});}else {if(id == "announcer"){c.fillCol=col;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-92,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(92,70,100,112);c.closePath();c.fill();c.fillCol="#d8d4c8";c.beginPath();c.moveTo(-26,62);c.lineTo(0,112);c.lineTo(26,62);c.closePath();c.fill();c.fillCol="#5a1218";c.beginPath();c.moveTo(0,76);c.lineTo(-20,66);c.lineTo(-20,88);c.closePath();c.moveTo(0,76);c.lineTo(20,66);c.lineTo(20,88);c.closePath();c.fill();c.beginPath();c.arc(0,76,5,0,TAU);c.fill();c.fillCol="#1c1c1c";c.fillRect(-12,40,24,26);wire(-10,46,-40,40,"#2a2a2a",2);wire(10,46,46,36,"#2a2a2a",3);float hy=-12;c.fillCol=grad(0,hy,96,shadeS(col2,0.3f),shadeS(col2,-0.5f));c.beginPath();c.arc(0,hy,92,0,TAU);c.fill();jeach(new[]{(78,shadeS(col2,-0.25f)),(64,shadeS(col2,-0.45f)),(50,shadeS(col2,-0.65f)),(36,"#0e0c08")},(_p0)=>{var (r,cc)=_p0;c.fillCol=cc;c.beginPath();c.arc(0,hy,r,0,TAU);c.fill();});var g2=c.createRadialGradient(0,hy,0,0,hy,36);g2.addColorStop(0,"#000");g2.addColorStop(1,"#14100a");c.fillCol=g2;c.beginPath();c.arc(0,hy,34,0,TAU);c.fill();eye(-13,hy - 8,5.5f);eye(13,hy - 8,5.5f);var dr=10 + jaw * 8;c.strokeCol="#4a4436";c.lineWidth=2;c.beginPath();c.arc(0,hy + 16,dr,0,TAU);c.stroke();for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(-dr * 0.7f,hy + 16 + i * 4);c.lineTo(dr * 0.7f,hy + 16 + i * 4);c.stroke();}blot(-60,-60,10,"rgba(90,50,20,.6)");blot(52,30,8,"rgba(90,50,20,.6)");blot(70,-40,6,"rgba(60,40,20,.6)");c.strokeCol="rgba(0,0,0,.6)";c.lineWidth=3;c.beginPath();c.arc(0,hy,92,-0.5f,-0.2f);c.stroke();crack(new float[]{66,-70,54,-56,58,-44});if(jaw > 0.25f){c.strokeCol="rgba(200,255,120," + jaw * 0.5f + ")";c.lineWidth=3;for(int i=0;i < 3;i++){c.beginPath();c.arc(0,hy,100 + i * 12,-0.5f,0.5f);c.stroke();c.beginPath();c.arc(0,hy,100 + i * 12,PI - 0.5f,PI + 0.5f);c.stroke();}}}else {if(id == "midnight"){c.save();c.translate(0,-112);c.rotate(t * 2);c.fillCol="#a8842a";c.fillRect(-4,-4,8,26);c.beginPath();c.ellipse(-14,-6,14,9,0,0,TAU);c.ellipse(14,-6,14,9,0,0,TAU);c.fill();c.fillCol="#000";c.beginPath();c.ellipse(-14,-6,6,4,0,0,TAU);c.ellipse(14,-6,6,4,0,0,TAU);c.fill();c.restore();c.fillCol=col2;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-80,70,-30,64);c.lineTo(30,64);c.quadraticCurveTo(80,70,100,112);c.closePath();c.fill();c.strokeCol="#4a4058";c.lineWidth=2;for(int i=-5;i <= 5;i++){c.beginPath();c.arc(i * 16,66,8,0,PI);c.stroke();}c.fillCol="#14101a";c.beginPath();c.ellipse(0,-16,90,94,0,0,TAU);c.fill();c.fillRect(-90,-16,34,96);c.fillRect(56,-16,34,96);c.fillCol=grad(0,-4,72,"#f8f2e2",shadeS(col,-0.35f));c.beginPath();c.ellipse(0,-2,62,74,0,0,TAU);c.fill();c.fillCol="#14101a";c.beginPath();c.moveTo(-66,-46);c.quadraticCurveTo(0,-110,66,-46);c.lineTo(66,-40);c.lineTo(-66,-40);c.closePath();c.fill();c.fillCol="#1a1418";c.beginPath();c.moveTo(-50,-38);c.lineTo(-30,-40);c.lineTo(-38,-22);c.lineTo(-52,-24);c.closePath();c.fill();c.fillCol="#e8e4dc";c.beginPath();c.ellipse(-22,-16,13,10,0,0,TAU);c.fill();eye(-22,-16,7);c.fillCol="#070507";c.beginPath();c.ellipse(22,-16,13,10,0,0,TAU);c.fill();pin(22,-16,2.4f,0.5f);c.strokeCol="#14101a";c.lineWidth=2;for(int i=0;i < 5;i++){c.beginPath();c.moveTo(-32 + i * 5,-26);c.lineTo(-34 + i * 5.5f,-33);c.stroke();}c.fillCol="rgba(200,120,130,.15)";c.beginPath();c.arc(-34,10,10,0,TAU);c.arc(34,10,10,0,TAU);c.fill();c.strokeCol="rgba(30,20,30,.55)";c.lineWidth=2.5f;c.beginPath();c.moveTo(-16,30);c.lineTo(-16,62 + jaw * 18);c.moveTo(16,30);c.lineTo(16,62 + jaw * 18);c.stroke();c.fillCol="#120810";c.fillRect(-16,26,32,6 + jaw * 20);teeth(-14,14,26,5,5,1);c.fillCol=shadeS(col,-0.1f);c.fillRect(-16,32 + jaw * 20,32,24);c.strokeCol="rgba(0,0,0,.35)";c.strokeRect(-16,32 + jaw * 20,32,24);crack(new float[]{-40,-40,-24,-30,-10,-36,4,-24,20,-28},2.5f);crack(new float[]{28,-2,40,14,34,30});c.fillCol="#e8e2d0";c.beginPath();c.arc(0,98,16,0,TAU);c.fill();c.strokeCol="#a8842a";c.lineWidth=3;c.stroke();c.strokeCol="#222";c.lineWidth=2;c.beginPath();c.moveTo(0,98);c.lineTo(0,86);c.moveTo(0,98);c.lineTo(1,90);c.stroke();crack(new float[]{-8,90,2,100,10,104},1);}else {if(id == "moloch"){c.fillCol="#2a2c28";c.beginPath();c.moveTo(-110,112);c.lineTo(-96,64);c.lineTo(96,64);c.lineTo(110,112);c.closePath();c.fill();c.save();c.beginPath();c.rect(-96,74,192,14);c.clip();for(int x=-110;x < 110;x+=20){c.fillCol=col2;c.beginPath();c.moveTo(x,88);c.lineTo(x + 10,88);c.lineTo(x + 24,74);c.lineTo(x + 14,74);c.fill();}c.restore();foreach(var sx in new float[]{-1,1}){c.fillCol="#3a3a36";c.fillRect(sx * 86 - 9,-70,18,92);c.fillCol="#1a1a18";c.beginPath();c.ellipse(sx * 86,-70,9,4,0,0,TAU);c.fill();c.fillCol="rgba(60,60,60,.35)";c.beginPath();c.arc(sx * 86 + Mathf.Sin(t * 2) * 4,-88 - t * 20 % 20,8,0,TAU);c.fill();}c.fillCol=grad(0,-10,90,shadeS(col,0.25f),shadeS(col,-0.5f));rrect(c,-70,-86,140,150,18);c.fill();c.fillCol="#0c0c0c";rrect(c,-58,-74,116,112,12);c.fill();c.fillCol=grad(0,-20,60,"#f2ece0","#9a948a");c.beginPath();c.ellipse(0,-18,48,54,0,0,TAU);c.fill();c.fillCol="#0c0c0c";c.beginPath();c.moveTo(20,-72);c.lineTo(46,-50);c.lineTo(30,-44);c.lineTo(22,-56);c.closePath();c.fill();c.fillCol="#050505";c.beginPath();c.ellipse(-18,-30,9,7,0,0,TAU);c.ellipse(18,-30,9,7,0,0,TAU);c.fill();pin(-18,-30,3.5f);pin(18,-30,3.5f);c.strokeCol="#1a1414";c.lineWidth=4;c.beginPath();c.moveTo(-38,0);c.quadraticCurveTo(0,30,38,0);c.stroke();c.lineWidth=2;for(int i=-3;i <= 3;i++){var xx=i * 10;var yy=12 - Mathf.Abs(i) * 1.6f + ((i == 0 ? 3 : 0));c.beginPath();c.moveTo(xx,yy - 6);c.lineTo(xx,yy + 6);c.stroke();}crack(new float[]{-6,-72,-2,-40,6,-26,0,0,8,20},2.5f);c.strokeCol="#5a5c56";c.lineWidth=5;for(int x=-48;x <= 48;x+=24){c.beginPath();c.moveTo(x,-74);c.lineTo(x,38);c.stroke();}c.beginPath();c.moveTo(-58,-50);c.lineTo(58,-50);c.stroke();c.fillCol="#8a8a84";jeach(new[]{new float[]{-62,-78},new float[]{62,-78},new float[]{-62,56},new float[]{62,56}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,4,0,TAU);c.fill();});var jy=44 + jaw * 30;c.fillCol="#0a0606";c.fillRect(-50,40,100,jy - 36);teeth(-46,46,40,8,7,1,"#9a9a92");teeth(-46,46,jy + 4,8,7,-1,"#9a9a92");c.fillCol="#3a3c38";c.fillRect(-58,jy + 4,116,26);c.save();c.beginPath();c.rect(-58,jy + 10,116,14);c.clip();for(int x=-70;x < 70;x+=16){c.fillCol=col2;c.beginPath();c.moveTo(x,jy + 24);c.lineTo(x + 8,jy + 24);c.lineTo(x + 20,jy + 10);c.lineTo(x + 12,jy + 10);c.fill();}c.restore();}else {if(id == "springtrap"){c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-90,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(90,70,100,112);c.closePath();c.fill();blot(-56,90,12,"#1a1608");blot(48,84,9,"#1a1608");wire(-56,88,-6,20,"#8a2a20",2);wire(48,82,4,22,"#c8a830",2);c.fillCol="#2a2a26";c.fillRect(-14,40,28,26);c.strokeCol="#555";c.lineWidth=3;c.beginPath();c.moveTo(-8,40);c.lineTo(-8,66);c.moveTo(8,40);c.lineTo(8,66);c.stroke();c.save();c.translate(-36,-62);c.rotate(-0.22f + Mathf.Sin(t * 0.8f) * 0.03f);c.fillCol=grad(0,-70,60,shadeS(col,0.1f),shadeS(col,-0.45f));c.beginPath();c.moveTo(-18,0);c.quadraticCurveTo(-30,-80,-10,-150);c.quadraticCurveTo(4,-160,14,-146);c.quadraticCurveTo(22,-70,16,0);c.closePath();c.fill();c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.moveTo(-8,-6);c.quadraticCurveTo(-16,-80,-4,-136);c.quadraticCurveTo(6,-80,6,-6);c.closePath();c.fill();blot(2,-60,7,"#0e0c04");blot(-10,-104,5,"#0e0c04");c.restore();c.save();c.translate(34,-62);c.rotate(0.3f);c.fillCol=shadeS(col,-0.2f);c.beginPath();c.moveTo(-16,0);c.lineTo(-18,-34);c.lineTo(-10,-28);c.lineTo(-6,-46);c.lineTo(2,-34);c.lineTo(8,-44);c.lineTo(16,-30);c.lineTo(16,0);c.closePath();c.fill();wire(-6,-40,-10,-26,"#8a2a20",4);wire(2,-36,12,-30,"#2a4a8a",3);wire(8,-40,22,-14,"#c8a830",3);c.fillCol="#555";c.fillRect(-4,-44,6,10);c.restore();c.fillCol=grad(0,-12,80,shadeS(col,0.2f),shadeS(col,-0.5f));c.beginPath();c.ellipse(0,-10,74,70,0,0,TAU);c.fill();blot(-44,-40,11,"#1a1608");blot(46,8,9,"#1a1608");blot(24,-58,6,"#1a1608");wire(46,8,6,28,"#8a2a20",2);wire(-44,-38,-8,24,"#c8a830",2);c.fillCol="#0a0904";c.beginPath();c.ellipse(-26,-26,17,14,0.1f,0,TAU);c.ellipse(26,-26,17,14,-0.1f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.35f);c.beginPath();c.moveTo(-44,-38);c.quadraticCurveTo(-26,-46,-8,-34);c.lineTo(-10,-30);c.quadraticCurveTo(-26,-38,-44,-32);c.closePath();c.moveTo(44,-38);c.quadraticCurveTo(26,-46,8,-34);c.lineTo(10,-30);c.quadraticCurveTo(26,-38,44,-32);c.closePath();c.fill();pin(-26,-23,3.6f);pin(26,-23,3.6f);c.fillCol=grad(0,24,40,"#b8b070","#6a6430");c.beginPath();c.ellipse(0,20,40,24,0,0,TAU);c.fill();c.fillCol="#2a2410";c.beginPath();c.ellipse(0,6,8,5,0,0,TAU);c.fill();var jy=36 + jaw * 28;c.fillCol="#0a0804";c.beginPath();c.moveTo(-34,30);c.quadraticCurveTo(0,40,34,30);c.lineTo(30,jy + 6);c.quadraticCurveTo(0,jy + 14,-30,jy + 6);c.closePath();c.fill();teeth(-30,30,30,9,9,1,"#c8c4b0");teeth(-26,26,jy + 8,8,8,-1,"#c8c4b0");if(jaw > 0.2f){teeth(-20,20,36,6,6,1,"#8a8a80");}c.fillCol=shadeS(col,-0.25f);c.beginPath();c.ellipse(0,jy + 16,30,11,0,0,TAU);c.fill();crack(new float[]{-60,-4,-48,10,-54,24});crack(new float[]{10,-70,18,-56,12,-46});}else {if(id == "freddy"){c.fillCol=shadeS(col,-0.15f);c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-90,70,-40,62);c.lineTo(40,62);c.quadraticCurveTo(90,70,100,112);c.closePath();c.fill();c.fillCol="#0c0c0c";c.beginPath();c.moveTo(0,84);c.lineTo(-30,70);c.lineTo(-30,98);c.closePath();c.moveTo(0,84);c.lineTo(30,70);c.lineTo(30,98);c.closePath();c.fill();c.beginPath();c.arc(0,84,7,0,TAU);c.fill();c.save();c.translate(72,82);c.rotate(-0.5f);c.fillCol="#141414";c.fillRect(-6,-6,12,40);c.fillCol="#8a8a8a";c.beginPath();c.arc(0,-12,11,0,TAU);c.fill();c.strokeCol="#5a5a5a";c.lineWidth=1.5f;for(int i=-8;i <= 8;i+=4){c.beginPath();c.moveTo(-9,-12 + i);c.lineTo(9,-12 + i);c.stroke();}c.restore();c.fillCol=col;c.beginPath();c.arc(-60,-62,22,0,TAU);c.arc(60,-62,22,0,TAU);c.fill();c.fillCol=shadeS(col,-0.4f);c.beginPath();c.arc(-60,-62,11,0,TAU);c.arc(60,-62,11,0,TAU);c.fill();c.fillCol=grad(0,-8,80,lt,dk);c.beginPath();c.ellipse(0,-8,76,70,0,0,TAU);c.fill();c.fillCol="#0c0c0c";c.beginPath();c.ellipse(0,-70,40,8,0,0,TAU);c.fill();c.fillRect(-25,-118,50,48);c.beginPath();c.ellipse(0,-118,25,5,0,0,TAU);c.fill();c.fillCol="#2a2a2a";c.fillRect(-25,-82,50,7);c.fillCol="#0a0606";c.beginPath();c.ellipse(-25,-26,17,15,0,0,TAU);c.ellipse(25,-26,17,15,0,0,TAU);c.fill();c.fillCol="#d8d4c8";c.beginPath();c.ellipse(-25,-24,12,10,0,0,TAU);c.ellipse(25,-24,12,10,0,0,TAU);c.fill();eye(-25,-23,6);eye(25,-23,6);c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(-25,-38,14,7,0,PI,TAU);c.ellipse(25,-38,14,7,0,PI,TAU);c.fill();c.fillCol="#120a06";c.save();c.translate(-25,-46);c.rotate(0.18f);c.fillRect(-14,-3,28,6);c.restore();c.save();c.translate(25,-46);c.rotate(-0.18f);c.fillRect(-14,-3,28,6);c.restore();c.fillCol=grad(0,22,46,shadeS(col2,0.15f),shadeS(col2,-0.35f));c.beginPath();c.ellipse(0,20,46,28,0,0,TAU);c.fill();c.fillCol="#0c0806";c.beginPath();c.ellipse(0,4,13,8,0,0,TAU);c.fill();c.fillCol="rgba(255,255,255,.2)";c.beginPath();c.ellipse(-3,2,4,2,0,0,TAU);c.fill();c.fillCol="#3a2414";jeach(new[]{new float[]{-30,16},new float[]{-22,22},new float[]{-34,24},new float[]{30,16},new float[]{22,22},new float[]{34,24}},(_p0)=>{var (a,b)=_p0;c.beginPath();c.arc(a,b,2,0,TAU);c.fill();});var jy=34 + jaw * 28;c.fillCol="#0a0604";c.beginPath();c.moveTo(-34,30);c.quadraticCurveTo(0,40,34,30);c.lineTo(30,jy + 6);c.quadraticCurveTo(0,jy + 12,-30,jy + 6);c.closePath();c.fill();teeth(-30,30,30,8,7,1,"#e6e0c8");teeth(-26,26,jy + 8,7,6,-1,"#e6e0c8");c.fillCol=shadeS(col2,-0.1f);c.beginPath();c.ellipse(0,jy + 16,32,12,0,0,TAU);c.fill();blot(48,-30,6,"rgba(40,20,10,.5)");blot(-40,10,5,"rgba(40,20,10,.5)");crack(new float[]{40,-60,48,-46,42,-36});}}}}}}}
c.restore();
        }
        // [d_draw.js]
        public static void drawHunterFace__0(Cv c, string id, float cx, float cy, float S, string mood, Ch chx)
        {
var h=jor(chx,HMAP[id]);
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
float ey=-8;var eh=(jt(scared) ? 8 : 5.5f);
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
c.fillCol=(id == "priest" ? jor(h.eye,"#6f93b8") : ((id == "lida" || id == "marina") ? "#3a5a4a" : "#3a2a1a"));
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
if(id == "priest"){priestFace(c,h,ey,RR);}else {c.strokeCol=(id == "pavel" ? "#8a8a8a" : shadeS(h.hair,-0.1f));c.lineWidth=(id == "pavel" ? 5 : 4);c.beginPath();if(jt(scared)){c.moveTo(-28,-22);c.lineTo(-8,-26);c.moveTo(28,-22);c.lineTo(8,-26);}else {c.moveTo(-28,-22);c.lineTo(-8,-21);c.moveTo(28,-22);c.lineTo(8,-21);}c.stroke();}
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
if(jt(scared)){c.ellipse(0,27,7,5,0,0,TAU);}else {if(id == "priest"){c.moveTo(-11,28);c.quadraticCurveTo(0,25,11,28);}else {c.moveTo(-11,26);c.lineTo(11,26);}}
c.stroke();
c.restore();
        }
        // [d_draw.js]
        public static void portrait__0(Cv cv, string side, string id, Ch opt)
        {
var c=cv.getContext("2d");
var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
var g=c.createRadialGradient(w / 2f,h * 0.45f,5,w / 2f,h / 2f,w * 0.7f);
if(side == "k"){g.addColorStop(0,((jt(KMAP[id]) && jt(KMAP[id].fnaf)) ? "#2a1a0a" : "#3a0a14"));g.addColorStop(1,"#050205");}else {g.addColorStop(0,"#10283a");g.addColorStop(1,"#030508");}
c.fillCol=g;
c.fillRect(0,0,w,h);
var chx=((jt(opt) && jt(opt.skin)) ? skinnedCh(id,opt.skin) : ((jt(opt) && jt(opt.mine)) ? myCh(id) : null));
var tt=now() / 1000f;
if((jt(chx) && chx.fx == "ghost")){c.globalAlpha=0.78f;}
if(side == "k"){drawAnimFace(c,id,w / 2f,h * (((jt(ANIM_TALL[id]) && !((jt(chx) && chx.fx == "pumpkin"))) ? 0.6f : 0.5f)),w * (((jt(ANIM_TALL[id]) && !((jt(chx) && chx.fx == "pumpkin"))) ? 0.28f : 0.36f)),tt,jor(jand(opt,opt.jaw),0),null,chx);}else {drawHunterFace(c,id,w / 2f,h * 0.5f,w * 0.38f,jand(opt,opt.mood),chx);}
c.globalAlpha=1;
if((jt(chx) && jt(chx.fx))){skinPortraitFX(c,chx.fx,w,h,tt,chx);}
var v=c.createRadialGradient(w / 2f,h / 2f,w * 0.3f,w / 2f,h / 2f,w * 0.75f);
v.addColorStop(0,"rgba(0,0,0,0)");
v.addColorStop(1,"rgba(0,0,0,.6)");
c.fillCol=v;
c.fillRect(0,0,w,h);
if(((((side == "k" && jt(KMAP[id])) && jt(KMAP[id].fnaf)) || jt((jor(HMAP[id],KMAP[id])).fanJ)) && !((jt(opt) && jt(opt.noTag))))){c.fillCol="rgba(0,0,0,.6)";c.fillRect(0,h - h * 0.13f,w,h * 0.13f);c.fillCol="#e8c070";c.font="bold " + jround(h * 0.075f) + "px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText((jt((jor(HMAP[id],KMAP[id])).fanJ) ? "Friday the 13th" : "FNAF · фан-трибьют"),w / 2f,h - h * 0.065f);c.textBaseline="alphabetic";}
        }
        // [d_draw.js]
        public static void drawItemIcon__0(Cv c, string type, float x, float y, float s)
        {
c.save();
c.translate(x,y);
c.scaleBy(s / 20f,s / 20f);
if(type == "torch"){c.fillCol="#333";c.fillRect(-10,-4,14,8);c.fillCol="#777";c.fillRect(2,-6,8,12);c.fillCol="#ffe27a";c.fillRect(9,-5,3,10);c.fillCol="rgba(255,230,120,.4)";c.beginPath();c.moveTo(12,-5);c.lineTo(20,-10);c.lineTo(20,10);c.lineTo(12,5);c.fill();}else {if(type == "tool"){c.fillCol="#c0392b";c.fillRect(-12,-4,24,14);c.fillCol="#e74c3c";c.fillRect(-12,-4,24,4);c.strokeCol="#888";c.lineWidth=3;c.beginPath();c.moveTo(-6,-4);c.lineTo(-6,-10);c.lineTo(6,-10);c.lineTo(6,-4);c.stroke();}else {if(type == "med"){c.fillCol="#eee";c.fillRect(-11,-9,22,18);c.fillCol="#e33";c.fillRect(-3,-7,6,14);c.fillRect(-7,-3,14,6);}else {if(type == "decoy"){c.fillCol="#4af";c.beginPath();c.moveTo(-8,10);c.lineTo(8,10);c.lineTo(3,-8);c.lineTo(-3,-8);c.fill();c.fillCol="#fd3";c.fillRect(-7,2,14,3);jeach(new string[]{"#f4a","#ff4","#4f8"},(cl,i)=>{c.fillCol=cl;c.fillRect(-6 + i * 5,-14 - i * 2,3,3);});}}}}
c.restore();
        }
        // [d_draw.js]
        public static Dictionary<string,string> SVG=new Dictionary<string,string>{{"hand","<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M8 11V5a1.5 1.5 0 013 0v5h1V3.5a1.5 1.5 0 013 0V10h1V5a1.5 1.5 0 013 0v9c0 4-3 7-7 7s-6-2-8-5l-2-3a1.5 1.5 0 012.5-1.6L8 13z\"/></svg>"},{"run","<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><circle cx=\"15\" cy=\"4\" r=\"2.5\"/><path d=\"M10 8l5-1 3 4 3 1-1 2-4-1-2-2-1 4 3 3v6h-2v-5l-3-2-2 4-5-1 .5-2 3.5.5 3-7-2 .5-1 3H6l1.5-4z\"/></svg>"},{"star","<svg viewBox=\"0 0 24 24\" fill=\"#ffd45a\"><path d=\"M12 2l3 7 7 .6-5.3 4.7 1.6 7.2L12 17.8 5.7 21.5l1.6-7.2L2 9.6 9 9z\"/></svg>"},{"box","<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M3 7l9-4 9 4v10l-9 4-9-4z\" opacity=\".9\"/><path d=\"M12 11v10M3 7l9 4 9-4\" stroke=\"#333\" stroke-width=\"1.5\" fill=\"none\"/></svg>"},{"claw","<svg viewBox=\"0 0 24 24\" stroke=\"#fff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"><path d=\"M5 3c4 5 5 11 3 18M11 2c3 6 4 12 2 20M17 3c3 5 3 11 1 17\"/></svg>"},{"dash","<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M3 5l8 7-8 7zM12 5l8 7-8 7z\"/></svg>"},{"eye","<svg viewBox=\"0 0 24 24\" fill=\"#ff5a6a\"><path d=\"M1 12s4-7 11-7 11 7 11 7-4 7-11 7S1 12 1 12z\"/><circle cx=\"12\" cy=\"12\" r=\"4\" fill=\"#fff\"/><circle cx=\"12\" cy=\"12\" r=\"2\" fill=\"#000\"/></svg>"},{"grab","<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M4 14c0-4 3-8 8-8s8 4 8 8v2H4z\"/><path d=\"M6 18h12v3H6z\"/></svg>"}};
    }
}
