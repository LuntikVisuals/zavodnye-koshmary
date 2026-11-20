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
        // [d3_v31art.js]
        public static void blob(Cv c, float x, float y, float r, string col, float seed)
        {
c.fillCol=col;
c.beginPath();
for(int i=0;i < 10;i++){var a=i / 10f * TAU;var rr=r * (0.72f + 0.28f * Mathf.Sin(i * 2.3f + (jor(seed,x))));c.lineTo(x + Mathf.Cos(a) * rr,y + Mathf.Sin(a) * rr);}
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
var jit=(jt(k.moving) ? Mathf.Sin(t * 20) * 0.04f : 0);
c.rotate(k.face + jit);
var step=(jt(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
if(id == "hippo86"){c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-12,7,5,0,0,TAU);c.ellipse(-step,12,7,5,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-4,0,15,17,0,0,TAU);c.fill();c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(-7,0,9,13,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(4,-5);c.lineTo(9,0);c.lineTo(4,5);c.closePath();c.fill();c.fillCol=shadeS(col,0.1f);c.beginPath();c.ellipse(10,0,10,11,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.25f);c.beginPath();c.ellipse(17,0,7,9,0,0,TAU);c.fill();c.fillCol="#2a2a34";c.beginPath();c.arc(21,-3,1.4f,0,TAU);c.arc(21,3,1.4f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.arc(5,-9,3,0,TAU);c.arc(5,9,3,0,TAU);c.fill();if((k.powCd <= 0 && !jt(k.carry))){c.strokeCol="#6a4a2a";c.lineWidth=2.5f;c.beginPath();c.moveTo(0,12);c.lineTo(12,20);c.stroke();c.fillCol="#bfc4cc";c.beginPath();c.moveTo(11,17);c.lineTo(17,16);c.lineTo(14,24);c.closePath();c.fill();}glowDot(c,10,-5,1.6f,ch.eye,eyeA);glowDot(c,10,5,1.6f,ch.eye,eyeA);return;}
if(id == "catdog"){var merged=k.mergeT > 0;var cat=(k.half == "cat" && !jt(merged));if(jt(cat)){c.strokeCol=shadeS(col2,-0.2f);c.lineWidth=3;c.lineCap="round";c.beginPath();c.moveTo(-10,0);c.quadraticCurveTo(-20,-8 + Mathf.Sin(t * 4) * 4,-24,4);c.stroke();c.lineCap="butt";c.fillCol=shadeS(col2,-0.4f);c.beginPath();c.ellipse(step * 0.7f,-7,4,3,0,0,TAU);c.ellipse(-step * 0.7f,7,4,3,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(-3,0,10,10,0,0,TAU);c.fill();c.fillCol=shadeS(col2,0.15f);c.beginPath();c.arc(8,0,7,0,TAU);c.fill();c.beginPath();c.moveTo(6,-5);c.lineTo(4,-12);c.lineTo(10,-6);c.closePath();c.moveTo(6,5);c.lineTo(4,12);c.lineTo(10,6);c.closePath();c.fill();c.fillCol="#050405";c.beginPath();c.ellipse(11,-2.6f,1.8f,1.4f,0,0,TAU);c.ellipse(11,2.6f,1.8f,1.4f,0,0,TAU);c.fill();c.strokeCol="rgba(230,220,230,.5)";c.lineWidth=0.7f;c.beginPath();c.moveTo(14,-1);c.lineTo(19,-4);c.moveTo(14,1);c.lineTo(19,4);c.stroke();return;}c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-9,6,4,0,0,TAU);c.ellipse(-step,9,6,4,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-3,0,13,13,0,0,TAU);c.fill();c.fillCol=shadeS(col,-0.2f);c.beginPath();c.ellipse(-6,0,7,9,0,0,TAU);c.fill();c.strokeCol=shadeS(col,-0.3f);c.lineWidth=3;c.beginPath();c.moveTo(-14,0);c.lineTo(-20,Mathf.Sin(t * 10) * 4);c.stroke();c.fillCol=shadeS(col,0.12f);c.beginPath();c.arc(9,(jt(merged) ? -5 : 0),8,0,TAU);c.fill();c.fillCol=shadeS(col,0.25f);c.beginPath();c.ellipse(16,(jt(merged) ? -5 : 0),5,5,0,0,TAU);c.fill();c.fillCol="#1a1010";c.beginPath();c.arc(20,(jt(merged) ? -5 : 0),1.8f,0,TAU);c.fill();c.fillCol="#3a3a40";c.fillRect(5,((jt(merged) ? -5 : 0)) - 9,3,3);c.fillRect(5,((jt(merged) ? -5 : 0)) + 6,3,3);c.strokeCol="#aa7a3a";c.lineWidth=0.8f;c.beginPath();c.moveTo(6,((jt(merged) ? -5 : 0)) - 9);c.lineTo(3,((jt(merged) ? -5 : 0)) - 12);c.stroke();glowDot(c,12,((jt(merged) ? -5 : 0)) - 3,1.5f,ch.eye,eyeA);glowDot(c,12,((jt(merged) ? -5 : 0)) + 3,1.5f,ch.eye,eyeA);if(jt(merged)){c.fillCol=col2;c.beginPath();c.arc(8,8,6.5f,0,TAU);c.fill();c.beginPath();c.moveTo(6,4);c.lineTo(4,-1);c.lineTo(10,3);c.closePath();c.moveTo(6,12);c.lineTo(4,17);c.lineTo(10,13);c.closePath();c.fill();c.fillCol="#050405";c.beginPath();c.arc(11,6.5f,1.4f,0,TAU);c.arc(11,10,1.4f,0,TAU);c.fill();c.strokeCol="rgba(255,207,74,.6)";c.setLineDash(new float[]{3,3});c.lineWidth=1.2f;c.beginPath();c.arc(0,0,22,0,TAU);c.stroke();c.setLineDash(new List<object>());}return;}
if(id == "spinner"){c.strokeCol=shadeS(col,-0.1f);c.lineWidth=2.4f;c.lineCap="round";for(int i=0;i < 8;i++){var side=(i < 4 ? -1 : 1);var j=i % 4;var @base=-0.9f + j * 0.6f;var sw=(jt(k.moving) ? Mathf.Sin(t * 12 + i * 1.7f) * 0.25f : 0);var a=side * (PI / 2f) + side * @base * 0.9f + sw;var kx=Mathf.Cos(a) * 14;var ky=Mathf.Sin(a) * 14;var a2=a + side * 0.5f;c.beginPath();c.moveTo(Mathf.Cos(a) * 6,Mathf.Sin(a) * 6);c.lineTo(kx,ky);c.lineTo(kx + Mathf.Cos(a2) * 10,ky + Mathf.Sin(a2) * 10);c.stroke();}c.lineCap="butt";c.fillCol=col;c.beginPath();c.ellipse(-6,0,11,9,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.2f);c.beginPath();c.ellipse(-8,0,5,4,0,0,TAU);c.fill();c.fillCol="#ff4ad0";c.globalAlpha=0.5f;c.fillRect(-10,-1,6,2);c.globalAlpha=1;c.fillCol=shadeS(col,0.15f);c.beginPath();c.arc(7,0,7,0,TAU);c.fill();c.strokeCol=col2;c.lineWidth=1.6f;c.beginPath();c.moveTo(13,-3);c.lineTo(17,-2);c.moveTo(13,3);c.lineTo(17,2);c.stroke();foreach(var (ex,ey,r) in new[]{new float[]{10,-2.5f,1.3f},new float[]{10,2.5f,1.3f},new float[]{8,-4.5f,0.9f},new float[]{8,4.5f,0.9f},new float[]{11.5f,-0.8f,0.8f},new float[]{11.5f,0.8f,0.8f},new float[]{6,-5.5f,0.7f},new float[]{6,5.5f,0.7f}}){glowDot(c,ex,ey,r,ch.eye,eyeA);}c.strokeCol="rgba(220,210,240,.35)";c.lineWidth=0.7f;c.beginPath();c.moveTo(-17,0);c.lineTo(-30,Mathf.Sin(t * 2) * 3);c.stroke();return;}
if(id == "grimy"){c.fillCol=shadeS(col,-0.4f);c.beginPath();c.ellipse(step,-8,5,3.5f,0,0,TAU);c.ellipse(-step,8,5,3.5f,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.moveTo(-10,0);c.quadraticCurveTo(-22,-10 + Mathf.Sin(t * 5) * 3,-28,-2 + Mathf.Sin(t * 5) * 4);c.quadraticCurveTo(-24,6,-10,4);c.closePath();c.fill();c.fillCol="#f3e0c0";c.beginPath();c.arc(-27,-2 + Mathf.Sin(t * 5) * 4,2.6f,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.ellipse(-2,0,12,10,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.1f);c.beginPath();c.moveTo(4,-7);c.quadraticCurveTo(14,-6,21,0);c.quadraticCurveTo(14,6,4,7);c.closePath();c.fill();c.fillCol="#1a0e08";c.beginPath();c.arc(21,0,1.7f,0,TAU);c.fill();c.fillCol=shadeS(col,-0.15f);c.beginPath();c.moveTo(4,-6);c.lineTo(1,-13);c.lineTo(8,-7);c.closePath();c.moveTo(4,6);c.lineTo(1,13);c.lineTo(8,7);c.closePath();c.fill();blob(c,-5,-5,5,col2,1);blob(c,-1,6,4,col2,2);blob(c,-14,-1,4,col2,3);blob(c,7,4,3,shadeS(col2,-0.1f),4);glowDot(c,10,-3,1.5f,ch.eye,eyeA);c.fillCol=col2;c.beginPath();c.arc(10,3,2.4f,0,TAU);c.fill();return;}
if(id == "dolly"){c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.ellipse(step * 0.6f,-6,4,3,0,0,TAU);c.ellipse(-step * 0.6f,6,4,3,0,0,TAU);c.fill();c.fillCol=col2;c.beginPath();for(int i=0;i < 12;i++){var a=i / 12f * TAU;var r=13 + ((jt(i % 2) ? 1.5f : -0.5f)) + Mathf.Sin(t * 3 + i) * 0.4f;c.lineTo(Mathf.Cos(a) * r - 2,Mathf.Sin(a) * r);}c.closePath();c.fill();c.fillCol="#f4ece4";c.beginPath();c.ellipse(-2,0,6,8,0,0,TAU);c.fill();c.fillCol=col;c.beginPath();c.arc(4,0,7,0,TAU);c.fill();c.fillCol="#3a2418";c.beginPath();c.arc(2,0,7.4f,PI * 0.5f,PI * 1.5f);c.fill();c.beginPath();c.ellipse(-4,-5,3,4,0.4f,0,TAU);c.ellipse(-4,5,3,4,-0.4f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(-1,0);c.lineTo(-6,-4);c.lineTo(-6,4);c.closePath();c.fill();c.strokeCol="rgba(90,70,70,.6)";c.lineWidth=0.6f;c.beginPath();c.moveTo(6,-5);c.lineTo(8,-1);c.lineTo(7,2);c.stroke();if(k.count > 0){c.strokeCol="#5a3a3a";c.lineWidth=1;c.beginPath();c.moveTo(8,-4);c.lineTo(10,-2);c.moveTo(8,4);c.lineTo(10,2);c.stroke();}else {glowDot(c,9,-2.5f,1.5f,ch.eye,eyeA);glowDot(c,9,2.5f,1.5f,ch.eye,eyeA);}return;}
        }
        // [d3_v31art.js]
        public static void drawNewAnimFace__0(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, O_KILLERS_e ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var col=ch.col;var col2=ch.col2;var dk=shadeS(col,-0.45f);var lt=shadeS(col,0.25f);
Grad grad(float x,float y,float r,float a,float b){var g=c.createRadialGradient(x - r * 0.3f,y - r * 0.4f,r * 0.1f,x,y,r * 1.1f);g.addColorStop(0,a);g.addColorStop(1,b);return g;}
void pin(float x,float y,float r,float a){var g=c.createRadialGradient(x,y,0,x,y,r * 3);g.addColorStop(0,ch.eye);g.addColorStop(0.3f,hexA(ch.eye,0.6f));g.addColorStop(1,"rgba(0,0,0,0)");c.globalAlpha=GA * ((float.IsNaN(a) ? 1 : a));c.fillCol=g;c.beginPath();c.arc(x,y,r * 3,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x,y,r * 0.45f,0,TAU);c.fill();c.globalAlpha=1;}
void crack(float pts,float w,float colC){c.strokeCol=jor(colC,"rgba(0,0,0,.55)");c.lineWidth=jor(w,2);c.beginPath();c.moveTo(pts[0],pts[1]);for(int i=2;i < jlen(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}c.stroke();}
if(id == "hippo86"){c.save();c.rotate(-0.5f);c.fillCol="#5a3a20";c.fillRect(64,-40,9,130);c.fillCol="#aeb4bc";c.beginPath();c.moveTo(60,-44);c.quadraticCurveTo(104,-62,108,-20);c.lineTo(73,-12);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.35)";c.fillRect(80,-44,20,3);c.restore();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-50,48);c.lineTo(50,48);c.quadraticCurveTo(90,56,96,112);c.closePath();c.fill();c.fillCol=col2;c.beginPath();c.moveTo(0,58);c.lineTo(-30,44);c.lineTo(-30,74);c.closePath();c.moveTo(0,58);c.lineTo(30,44);c.lineTo(30,74);c.closePath();c.fill();c.fillCol=shadeS(col2,-0.3f);c.beginPath();c.arc(0,58,7,0,TAU);c.fill();c.fillCol=dk;c.beginPath();c.ellipse(-50,-78,15,13,-0.4f,0,TAU);c.ellipse(50,-78,15,13,0.4f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.ellipse(-50,-78,7,6,-0.4f,0,TAU);c.ellipse(50,-78,7,6,0.4f,0,TAU);c.fill();c.fillCol=grad(0,-40,74,lt,dk);c.beginPath();c.ellipse(0,-40,66,52,0,0,TAU);c.fill();c.fillCol=grad(0,20,70,shadeS(col,0.35f),shadeS(col,-0.25f));c.beginPath();c.ellipse(0,18 + jaw * 4,76,44 + jaw * 6,0,0,TAU);c.fill();c.fillCol="#24202a";c.beginPath();c.ellipse(-22,-2,8,6,0.3f,0,TAU);c.ellipse(22,-2,8,6,-0.3f,0,TAU);c.fill();c.fillCol="#120a10";c.beginPath();c.ellipse(0,34 + jaw * 10,44,8 + jaw * 16,0,0,PI);c.fill();c.fillCol="#e8e0cc";c.fillRect(-30,34,10,8 + jaw * 4);c.fillRect(20,34,10,8 + jaw * 4);c.fillCol=col2;c.globalAlpha=0.5f;c.beginPath();c.ellipse(-52,10,12,8,0,0,TAU);c.ellipse(52,10,12,8,0,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#0b080c";c.beginPath();c.ellipse(-24,-50,13,11,0,0,TAU);c.ellipse(24,-50,13,11,0,0,TAU);c.fill();c.fillCol=dk;c.fillRect(-38,-64,28,8);c.fillRect(10,-64,28,8);pin(-24,-50,4.2f);pin(24,-50,4.2f);crack(new float[]{-10,-90,-4,-70,-14,-58});crack(new float[]{40,-30,52,-16,46,0},1.5f);crack(new float[]{-58,-30,-46,-20,-50,-6},1.5f);c.fillCol="rgba(255,255,255,.08)";c.beginPath();c.ellipse(-20,-70,24,10,-0.3f,0,TAU);c.fill();}else {if(id == "catdog"){c.save();c.beginPath();c.rect(-120,-130,120,260);c.clip();c.fillCol=shadeS(col,-0.3f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-40,48);c.lineTo(0,48);c.lineTo(0,112);c.closePath();c.fill();c.fillCol="#3a3a40";c.fillRect(-66,-86,16,14);c.fillRect(-44,-96,14,14);c.strokeCol="#aa7a3a";c.lineWidth=2;c.beginPath();c.moveTo(-60,-86);c.quadraticCurveTo(-70,-100,-64,-108);c.moveTo(-38,-96);c.lineTo(-34,-110);c.stroke();c.fillCol=grad(-20,-24,80,lt,dk);c.beginPath();c.ellipse(0,-24,66,70,0,0,TAU);c.fill();c.fillCol=shadeS(col,0.3f);c.beginPath();c.ellipse(-14,26,40,30,0,0,TAU);c.fill();c.fillCol="#1a1010";c.beginPath();c.ellipse(-6,8,14,10,0,0,TAU);c.fill();c.fillCol="#120a0a";c.beginPath();c.ellipse(-10,44 + jaw * 6,26,6 + jaw * 12,0,0,PI);c.fill();c.fillCol="#e8e0cc";for(int i=0;i < 4;i++){c.fillRect(-32 + i * 8,44,5,6 + jaw * 3);}c.fillCol="#0b080c";c.beginPath();c.ellipse(-28,-34,14,12,0,0,TAU);c.fill();pin(-28,-34,4.6f);crack(new float[]{-50,-60,-40,-48,-46,-34},1.5f);c.restore();c.save();c.beginPath();c.rect(0,-130,120,260);c.clip();var cc=col2;var cdk=shadeS(col2,-0.45f);var clt=shadeS(col2,0.3f);c.fillCol=shadeS(cc,-0.3f);c.beginPath();c.moveTo(96,112);c.quadraticCurveTo(90,56,40,48);c.lineTo(0,48);c.lineTo(0,112);c.closePath();c.fill();c.fillCol=cdk;c.beginPath();c.moveTo(18,-70);c.lineTo(58,-128);c.lineTo(66,-56);c.closePath();c.fill();c.fillCol="#d88a9a";c.beginPath();c.moveTo(30,-72);c.lineTo(55,-112);c.lineTo(58,-64);c.closePath();c.fill();c.fillCol=grad(20,-24,80,clt,cdk);c.beginPath();c.ellipse(0,-20,64,64,0,0,TAU);c.fill();c.strokeCol=shadeS(cc,-0.6f);c.lineWidth=4;for(int i=0;i < 3;i++){c.beginPath();c.moveTo(40 + i * 6,-70 + i * 10);c.lineTo(58 + i * 2,-60 + i * 12);c.stroke();}c.fillCol="#030203";c.beginPath();c.ellipse(28,-34,14,12,0,0,TAU);c.fill();c.strokeCol="#5a4a50";c.lineWidth=1.5f;c.beginPath();c.ellipse(28,-34,14,12,0,0,TAU);c.stroke();c.strokeCol="#8a7a80";c.lineWidth=1.2f;for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(18,-40 + i * 6);c.lineTo(38,-28 + i * 6);c.stroke();}c.fillCol="#d88a9a";c.beginPath();c.moveTo(4,4);c.lineTo(16,4);c.lineTo(10,12);c.closePath();c.fill();c.strokeCol="#120a0a";c.lineWidth=2.5f;c.beginPath();c.moveTo(10,12);c.lineTo(10,20);c.quadraticCurveTo(20,30 + jaw * 8,32,22);c.stroke();c.strokeCol="rgba(230,220,230,.7)";c.lineWidth=1.2f;for(int i=-1;i <= 1;i++){c.beginPath();c.moveTo(34,12 + i * 5);c.lineTo(80,4 + i * 10);c.stroke();}c.restore();c.strokeCol="#2a2028";c.lineWidth=3;c.setLineDash(new float[]{6,5});c.beginPath();c.moveTo(0,-100);c.lineTo(0,60);c.stroke();c.setLineDash(new List<object>());}else {if(id == "spinner"){c.strokeCol="rgba(220,210,240,.5)";c.lineWidth=1.2f;c.beginPath();c.moveTo(0,-130);c.lineTo(0,-70);c.stroke();c.lineCap="round";for(int i=0;i < 8;i++){var side=(i < 4 ? -1 : 1);var j=i % 4;var a=((side < 0 ? PI : 0)) + side * (-0.9f + j * 0.55f) + Mathf.Sin(t * 1.5f + i) * 0.05f;float r1=70;var kx=Mathf.Cos(a) * r1;var ky=Mathf.Sin(a) * r1 - 10;var a2=a + side * 0.9f;c.strokeCol=shadeS(col,-0.2f);c.lineWidth=11;c.beginPath();c.moveTo(Mathf.Cos(a) * 30,Mathf.Sin(a) * 30 - 10);c.lineTo(kx,ky);c.lineTo(kx + Mathf.Cos(a2) * 44,ky + Mathf.Sin(a2) * 44 + 30);c.stroke();c.strokeCol=shadeS(col,0.25f);c.lineWidth=3;c.beginPath();c.moveTo(Mathf.Cos(a) * 30,Mathf.Sin(a) * 30 - 12);c.lineTo(kx,ky - 2);c.stroke();c.fillCol="#777";c.beginPath();c.arc(kx,ky,4,0,TAU);c.fill();}c.lineCap="butt";c.fillCol=grad(0,40,60,shadeS(col,0.2f),dk);c.beginPath();c.ellipse(0,52,50,46,0,0,TAU);c.fill();c.fillCol="#ff4ad0";c.globalAlpha=0.35f * GA;c.beginPath();c.moveTo(0,30);c.lineTo(12,52);c.lineTo(0,76);c.lineTo(-12,52);c.closePath();c.fill();c.globalAlpha=1;c.fillCol=grad(0,-16,60,lt,dk);c.beginPath();c.ellipse(0,-14,50,44,0,0,TAU);c.fill();foreach(var (x,y,r) in new[]{new float[]{-16,-26,6},new float[]{16,-26,6},new float[]{-30,-14,4},new float[]{30,-14,4},new float[]{-6,-40,3.4f},new float[]{6,-40,3.4f},new float[]{-24,-36,2.6f},new float[]{24,-36,2.6f}}){c.fillCol="#070507";c.beginPath();c.arc(x,y,r * 1.5f,0,TAU);c.fill();pin(x,y,r * 0.7f);}c.fillCol=col2;c.beginPath();c.moveTo(-14,10);c.quadraticCurveTo(-22,30 + jaw * 10,-8,40 + jaw * 12);c.lineTo(-6,16);c.closePath();c.moveTo(14,10);c.quadraticCurveTo(22,30 + jaw * 10,8,40 + jaw * 12);c.lineTo(6,16);c.closePath();c.fill();crack(new float[]{-30,-44,-20,-30,-26,-20},1.4f);}else {if(id == "grimy"){c.fillCol=shadeS(col,-0.35f);c.beginPath();c.moveTo(-96,112);c.quadraticCurveTo(-90,56,-44,48);c.lineTo(44,48);c.quadraticCurveTo(90,56,96,112);c.closePath();c.fill();c.fillCol=dk;c.beginPath();c.moveTo(-60,-40);c.lineTo(-74,-120);c.lineTo(-24,-70);c.closePath();c.moveTo(60,-40);c.lineTo(74,-120);c.lineTo(24,-70);c.closePath();c.fill();c.fillCol="#2a1810";c.beginPath();c.moveTo(-56,-50);c.lineTo(-66,-104);c.lineTo(-34,-70);c.closePath();c.fill();c.fillCol=grad(0,-30,80,lt,dk);c.beginPath();c.moveTo(-66,-40);c.quadraticCurveTo(-60,-92,0,-90);c.quadraticCurveTo(60,-92,66,-40);c.quadraticCurveTo(70,10,40,30);c.lineTo(0,74);c.lineTo(-40,30);c.quadraticCurveTo(-70,10,-66,-40);c.fill();c.fillCol="#f3e0c0";c.beginPath();c.moveTo(-34,14);c.quadraticCurveTo(0,40,34,14);c.lineTo(0,74);c.closePath();c.fill();c.fillCol="#1a0e08";c.beginPath();c.ellipse(0,62,10,7,0,0,TAU);c.fill();c.fillCol="#120a08";c.beginPath();c.moveTo(-22,42);c.lineTo(22,42);c.lineTo(10,52 + jaw * 14);c.lineTo(-10,52 + jaw * 14);c.closePath();c.fill();c.fillCol="#e8e0cc";for(int i=0;i < 4;i++){c.beginPath();c.moveTo(-18 + i * 10,42);c.lineTo(-14 + i * 10,48 + jaw * 4);c.lineTo(-10 + i * 10,42);c.fill();}c.fillCol="#0b080c";c.beginPath();c.ellipse(-26,-28,14,11,0.2f,0,TAU);c.ellipse(26,-28,14,11,-0.2f,0,TAU);c.fill();pin(-26,-28,4.4f);var m=col2;blob(c,26,-30,22,m,5);blob(c,-50,-6,18,m,6);blob(c,44,16,16,m,7);blob(c,-10,-74,20,m,8);blob(c,-70,70,20,m,9);blob(c,60,80,24,m,10);c.fillCol=shadeS(m,0.15f);for(int i=0;i < 4;i++){var ph=(t * 0.6f + i * 0.27f) % 1;var x=(new float[]{-50,26,44,-10})[i];var y0=(new float[]{10,-12,30,-56})[i];c.globalAlpha=1 - ph;c.beginPath();c.ellipse(x,y0 + ph * 60,4,6,0,0,TAU);c.fill();}c.globalAlpha=1;pin(26,-28,2.2f,0.3f);}else {if(id == "dolly"){c.fillCol=col2;c.beginPath();c.moveTo(-100,112);c.quadraticCurveTo(-92,50,-46,44);c.lineTo(46,44);c.quadraticCurveTo(92,50,100,112);c.closePath();c.fill();c.fillCol="#f4ece4";c.beginPath();for(int i=0;i < 9;i++){var x=-44 + i * 11;c.arc(x,48,7,0,PI);}c.fill();c.fillCol="#3a2418";c.beginPath();c.ellipse(0,-30,74,82,0,0,TAU);c.fill();c.beginPath();c.ellipse(-64,30,20,50,0.1f,0,TAU);c.ellipse(64,30,20,50,-0.1f,0,TAU);c.fill();c.fillCol=col2;c.beginPath();c.moveTo(30,-96);c.lineTo(76,-118);c.lineTo(70,-80);c.closePath();c.moveTo(30,-96);c.lineTo(66,-70);c.lineTo(36,-76);c.closePath();c.fill();c.beginPath();c.arc(32,-90,9,0,TAU);c.fill();c.fillCol=grad(-10,-18,70,"#fffaf4",shadeS(col,-0.2f));c.beginPath();c.ellipse(0,-14,52,62,0,0,TAU);c.fill();c.fillCol="#3a2418";c.beginPath();c.moveTo(-54,-36);c.quadraticCurveTo(-30,-80,0,-70);c.quadraticCurveTo(30,-80,54,-36);c.quadraticCurveTo(30,-58,0,-54);c.quadraticCurveTo(-30,-58,-54,-36);c.fill();c.fillCol="rgba(220,110,130,.35)";c.beginPath();c.arc(-30,10,11,0,TAU);c.arc(30,10,11,0,TAU);c.fill();foreach(var x in new float[]{-21,21}){c.fillCol="#f8f8ff";c.beginPath();c.ellipse(x,-16,14,15,0,0,TAU);c.fill();var g=c.createRadialGradient(x,-15,1,x,-15,11);g.addColorStop(0,"#0a1018");g.addColorStop(0.35f,ch.eye);g.addColorStop(1,shadeS(ch.eye,-0.4f));c.fillCol=g;c.beginPath();c.arc(x,-15,10,0,TAU);c.fill();c.fillCol="#fff";c.beginPath();c.arc(x - 3,-19,2.6f,0,TAU);c.fill();c.strokeCol="#2a1810";c.lineWidth=2;for(int i=-2;i <= 2;i++){c.beginPath();c.moveTo(x + i * 5,-30);c.lineTo(x + i * 6.5f,-37);c.stroke();}}c.globalAlpha=0.25f * GA;c.fillCol=ch.eye;c.beginPath();c.arc(-21,-15,20,0,TAU);c.arc(21,-15,20,0,TAU);c.fill();c.globalAlpha=1;c.fillCol="#b0485a";c.beginPath();c.moveTo(-8,26);c.quadraticCurveTo(0,22,8,26);c.quadraticCurveTo(0,32 + jaw * 6,-8,26);c.fill();crack(new float[]{14,-70,20,-50,12,-40,18,-26},1.4f,"rgba(80,60,60,.6)");crack(new float[]{-40,20,-30,30,-34,44},1.2f,"rgba(80,60,60,.5)");crack(new float[]{20,-50,30,-46},1,"rgba(80,60,60,.5)");}}}}}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawTent(Cv c, O_alerts_e tn, float t, float a)
        {
c.save();
c.globalAlpha=a;
c.translate(tn.x,tn.y);
var life=1 - (float)tn.t / tn.life;
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(2,10,30,12,0,0,TAU);
c.fill();
for(int i=0;i < 8;i++){c.fillCol=(jt(i % 2) ? "#f4f0e8" : "#e0304a");c.beginPath();c.moveTo(0,-20);var a0=i / 8f * TAU;var a1=(i + 1) / 8f * TAU;c.lineTo(Mathf.Cos(a0) * 26,Mathf.Sin(a0) * 20 + 4);c.lineTo(Mathf.Cos(a1) * 26,Mathf.Sin(a1) * 20 + 4);c.closePath();c.fill();}
c.fillCol="#1a0a10";
c.beginPath();
c.moveTo(-7,22);
c.lineTo(0,6);
c.lineTo(7,22);
c.closePath();
c.fill();
c.fillCol="#ffd34a";
c.beginPath();
c.moveTo(0,-20);
c.lineTo(0,-34);
c.lineTo(10,-30);
c.lineTo(0,-26);
c.fill();
var cols=new string[]{"#ff4a6a","#ffd34a","#4ad8ff","#7fff6a"};
for(int i=0;i < 12;i++){var an=i / 12f * TAU;var on=(Mathf.Floor(t * 4) + i) % 3 != 0;c.fillCol=(jt(on) ? cols[(int)(i % 4)] : "#333");c.beginPath();c.arc(Mathf.Cos(an) * 27,Mathf.Sin(an) * 21 + 4,2,0,TAU);c.fill();}
c.strokeCol="rgba(255,138,208,.6)";
c.lineWidth=2;
c.beginPath();
c.arc(0,4,32,-PI / 2f,-PI / 2f + TAU * life);
c.stroke();
c.restore();
        }
        // [d3_v31art.js]
        public static void drawPortalEnd(Cv c, O_cam p, float t, O_rescPop P, float a)
        {
var life=1 - (float)P.t / P.life;
c.save();
c.translate(p.x,p.y);
c.globalAlpha=a;
for(int i=0;i < 3;i++){c.strokeCol=(new string[]{"#c89aff","#7a4aff","#ffd0ff"})[i];c.lineWidth=2.5f;c.beginPath();c.ellipse(0,0,15 - i * 4,19 - i * 5,t * (2 + i) * ((jt(i % 2) ? -1 : 1)),0,TAU * 0.8f);c.stroke();}
var g=c.createRadialGradient(0,0,1,0,0,20);
g.addColorStop(0,"rgba(220,180,255,.7)");
g.addColorStop(1,"rgba(100,40,200,0)");
c.fillCol=g;
c.beginPath();
c.arc(0,0,20,0,TAU);
c.fill();
c.strokeCol="rgba(255,255,255,.7)";
c.lineWidth=2;
c.beginPath();
c.arc(0,0,24,-PI / 2f,-PI / 2f + TAU * life);
c.stroke();
c.restore();
        }
        // [d3_v31art.js]
        public static void drawHouse(Cv c, O_houses_e h, float t)
        {
c.save();
c.translate(h.x,h.y);
c.fillCol="rgba(0,0,0,.35)";
c.fillRect(-10,6,22,5);
c.fillCol="#e8c8d0";
c.fillRect(-10,-6,20,14);
c.fillCol="#6c2638";
c.beginPath();
c.moveTo(-13,-6);
c.lineTo(0,-17);
c.lineTo(13,-6);
c.closePath();
c.fill();
c.fillCol=(h.cd > 0 ? "#ffe08a" : "#3a3040");
c.fillRect(-7,-3,5,5);
c.fillRect(2,-3,5,5);
c.fillCol="#5a3a2a";
c.fillRect(-2,2,4,6);
if(h.cd > 12){c.fillCol="#ffe08a";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText("♪",8 + Mathf.Sin(t * 6) * 3,-18 - t * 20 % 10);}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawWeb(Cv c, O_bench w, float a)
        {
c.save();
c.globalAlpha=a;
c.strokeCol="rgba(230,225,245,.85)";
c.lineWidth=1;
foreach(var p in w.pts){c.beginPath();for(int i=0;i < 8;i++){var an=i / 8f * TAU;c.moveTo(p.x,p.y);c.lineTo(p.x + Mathf.Cos(an) * 16,p.y + Mathf.Sin(an) * 16);}c.stroke();foreach(var r in new float[]{5,10,15}){c.beginPath();for(int i=0;i <= 8;i++){var an=i / 8f * TAU;c.lineTo(p.x + Mathf.Cos(an) * r,p.y + Mathf.Sin(an) * r);}c.stroke();}}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawPuddle(Cv c, O_cam p, float t)
        {
c.save();
c.translate(p.x,p.y);
c.fillCol="rgba(60,38,20,.85)";
c.beginPath();
for(int i=0;i < 14;i++){var an=i / 14f * TAU;var r=28 * (0.8f + 0.2f * Mathf.Sin(i * 2.1f + p.x));c.lineTo(Mathf.Cos(an) * r,Mathf.Sin(an) * r * 0.8f);}
c.closePath();
c.fill();
c.fillCol="rgba(110,78,44,.7)";
c.beginPath();
c.ellipse(-6,-4,10,5,0.3f,0,TAU);
c.fill();
for(int i=0;i < 3;i++){var ph=(t * 0.7f + i * 0.33f) % 1;c.strokeCol="rgba(140,100,60," + (1 - ph) * 0.8f + ")";c.lineWidth=1;c.beginPath();c.arc(Mathf.Sin(i * 2.4f) * 12,Mathf.Cos(i * 1.7f) * 8,2 + ph * 4,0,TAU);c.stroke();}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawV31World__0(Cv c, float t, float inView, float V)
        {
if(!jt(G)){return;}
foreach(var m in G.mud){if(!jt(inView(m.x,m.y,20))){continue;}c.fillCol="rgba(70,46,24," + jfixed(0.55f * (1 - m.t / 8f),3) + ")";c.beginPath();c.ellipse(m.x,m.y,7,5,m.x,0,TAU);c.fill();}
foreach(var p in G.puddles){if(jt(inView(p.x,p.y,40))){drawPuddle(c,p,t);}}
foreach(var w in G.webs){if(jt(inView(w.x,w.y,60))){drawWeb(c,w,Mathf.Min(1,w.t * 2));}}
foreach(var h in G.houses){if(jt(inView(h.x,h.y,30))){drawHouse(c,h,t);}}
        }
        // [d3_v31art.js]
        public static void drawV31Above(Cv c, float t, float V, float inView)
        {
if(!jt(G)){return;}
foreach(var tn in G.tents){if(!jt(inView(tn.x,tn.y,60))){continue;}var g=c.createRadialGradient(tn.x,tn.y,4,tn.x,tn.y,70);g.addColorStop(0,"rgba(255,120,190,.25)");g.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=g;c.beginPath();c.arc(tn.x,tn.y,70,0,TAU);c.fill();drawTent(c,tn,t,1);if(G.role == 's'){c.fillCol="#ff8ad0";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText("ШАТЁР HIPPO",tn.x,tn.y - 38);}}
foreach(var P in G.portals){foreach(var e in new[]{P.a,P.b}){if(jt(inView(e.x,e.y,40))){drawPortalEnd(c,e,t,P,Mathf.Min(1,P.t * 3));}}}
foreach(var p in G.proj){c.save();c.translate(p.x,p.y);if(p.kind == "axe"){c.rotate(p.rot);c.fillCol="#6a4a2a";c.fillRect(-9,-1.5f,18,3);c.fillCol="#d0d4dc";c.beginPath();c.moveTo(5,-2);c.quadraticCurveTo(12,-10,14,-2);c.lineTo(9,2);c.closePath();c.fill();}else {c.fillCol="rgba(235,230,250,.9)";c.beginPath();c.arc(0,0,6,0,TAU);c.fill();c.strokeCol="rgba(235,230,250,.5)";c.lineWidth=1;c.beginPath();c.moveTo(0,0);c.lineTo(-p.vx * 0.06f,-p.vy * 0.06f);c.stroke();}c.restore();}
if(G.role == 'k'){c.setLineDash(new float[]{4,4});c.lineWidth=1.5f;foreach(var w in G.webs){c.strokeCol="rgba(230,200,255,.6)";foreach(var p in w.pts){c.beginPath();c.arc(p.x,p.y,15,0,TAU);c.stroke();}}foreach(var p in G.puddles){c.strokeCol="rgba(200,140,80,.6)";c.beginPath();c.arc(p.x,p.y,30,0,TAU);c.stroke();}foreach(var h in G.houses){c.strokeCol=(h.cd > 0 ? "rgba(255,224,138,.9)" : "rgba(255,190,210,.6)");c.beginPath();c.arc(h.x,h.y,80,0,TAU);c.stroke();}c.setLineDash(new List<object>());foreach(var al in G.alerts){var f=al.t * 1.5f % 1;c.strokeCol="rgba(232,176,255," + (1 - f) + ")";c.lineWidth=3;c.beginPath();c.arc(al.x,al.y,10 + f * 50,0,TAU);c.stroke();c.fillCol="#e8b0ff";c.font="bold 16px sans-serif";c.textAlign="center";c.fillText("!",al.x,al.y + 6);}if((jt(G.houseAlert) && G.you.ch.id == "dolly")){var h=G.houseAlert.h;aura(c,h.x,h.y,20,"#ffe08a",t);}}
foreach(var k in G.killers){if(((k.count > 0 && jt(inView(k.x,k.y,60))) && (G.role == 'k' || dist(V,k) < 520))){c.fillCol="#bfe8ff";c.font="bold 18px sans-serif";c.textAlign="center";c.fillText(jstr(Mathf.Max(1,6 - Mathf.Ceil(k.count))),k.x,k.y - 26);}}
        }
        // [d3_v31art.js]
        public static void drawCocoon(Cv c, Surv e, float t)
        {
c.save();
c.translate(e.x,e.y);
var big=(jt(e.webbed) && e.state == "stage");
var r=(jt(big) ? 15 : 12);
c.fillCol="rgba(235,230,245," + ((jt(big) ? 0.82f : 0.7f)) + ")";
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
if((!jt(big) && e.cocoon > 0)){progRing(c,0,-r - 10,e.cocoon / 4f,"#e0d0ff");}
c.restore();
        }
        // [d3_v31art.js]
        public static void drawFootPings(Cv c, float V, float t)
        {
foreach(var s in G.surv){if((s.state != "normal" && s.state != "downed")){continue;}if((!jt(s.moving) || s.invis > 0)){continue;}var d=dist(V,s);if(d > 560){continue;}var f=(t * 2.2f + s.idx * 0.37f) % 1;c.strokeCol="rgba(255,190,90," + jfixed(0.75f * (1 - f),3) + ")";c.lineWidth=2;c.beginPath();c.arc(s.x,s.y,6 + f * ((jt(s.sprint) ? 34 : 20)),0,TAU);c.stroke();c.fillCol="rgba(255,190,90,.55)";c.beginPath();c.arc(s.x,s.y,2.5f,0,TAU);c.fill();}
        }
        // [d3_v31art.js]
        public static void drawV31HUD(Surv V)
        {
var c=ctx;
var Y=G.you;
if(((jt(G.whisper) && G.role == 's') && V == Y)){var w=G.whisper;var a=Mathf.Min(1,((float)(w.life - w.t)) / 0.6f,(float)w.t / 0.2f);var R=Mathf.Min(W,H) * 0.3f;var x=W / 2f + Mathf.Cos(w.a) * R;var y=H / 2f + Mathf.Sin(w.a) * R;c.save();c.globalAlpha=a * 0.9f;c.fillCol="rgba(10,20,30,.6)";c.beginPath();c.arc(x,y,20,0,TAU);c.fill();c.strokeCol="#bfe8ff";c.lineWidth=2;for(int i=0;i < 3;i++){c.beginPath();c.arc(x,y,8 + i * 5 + Mathf.Sin(G.t * 6) * 1.5f,w.a - 0.8f + PI,w.a + 0.8f + PI);c.stroke();}c.translate(x,y);c.rotate(w.a);c.fillCol="#bfe8ff";c.beginPath();c.moveTo(28,0);c.lineTo(20,-6);c.lineTo(20,6);c.closePath();c.fill();c.restore();c.globalAlpha=a;c.font="italic bold 13px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillCol="rgba(0,0,0,.55)";var tx="«" + w.name + "…» — детский голос оттуда";var tw=c.measureText(tx) + 16;var lx=Mathf.Max(tw / 2f + 6,Mathf.Min(W - tw / 2f - 6,x));var ly=Mathf.Max(14,Mathf.Min(H - 60,y + 34));c.fillRect(lx - tw / 2f,ly - 11,tw,22);c.fillCol="#d8f0ff";c.fillText(tx,lx,ly);c.globalAlpha=1;}
if(((((((jt(G.counting) && jt(G.counting.k)) && G.role == 's') && V.kind == 's') && V.state != "dead") && V.state != "escaped") && dist(V,G.counting.k) < 520)){var n=Mathf.Max(1,6 - Mathf.Ceil(G.counting.t));c.textAlign="center";c.textBaseline="middle";c.fillCol="rgba(0,0,0,.6)";c.fillRect(W / 2f - 150,H * 0.72f - 30,300,60);c.font="bold 28px sans-serif";c.fillCol="#bfe8ff";c.fillText("Dolly считает: " + n,W / 2f,H * 0.72f - 8);c.font="bold 13px sans-serif";c.fillCol="#ffd0a0";c.fillText((V.state == "hidden" ? "Ты спрятался — сиди тихо" : "ЗАМРИ или спрячься!"),W / 2f,H * 0.72f + 16);}
if(((V.kind == 's' && V.revealT > 0) && V.state == "normal")){c.font="bold 11px sans-serif";c.textAlign="center";c.fillCol="#ff9aa8";c.fillText("Тебя видно аниматронику: " + Mathf.Ceil(V.revealT) + " с",W / 2f,H - 44);}
if(((jt(G.elimScreen) && G.elimScreen.t < 3.4f) && Y.state == "dead")){var e=G.elimScreen;var a=Mathf.Min(1,e.t * 2,(3.4f - e.t) * 1.5f);c.globalAlpha=a;c.fillCol="rgba(20,0,10,.82)";c.fillRect(0,0,W,H);c.textAlign="center";c.textBaseline="middle";c.font="bold 44px sans-serif";c.fillCol="#ff5a8a";c.fillText("ВЫБЫЛ",W / 2f,H / 2f - 20);c.font="14px sans-serif";c.fillCol="#ffd0e0";c.fillText("Бегемотики поймали тебя в лабиринте шатра Hippo. Спасти нельзя.",W / 2f,H / 2f + 18);c.globalAlpha=1;}
c.textBaseline="alphabetic";
        }
        public static void __init_d3_v31art_js()
        {
            try{SVG.eye2="<svg viewBox=\"0 0 24 24\" fill=\"#ffcf6a\"><path d=\"M12 2l2.4 5.6L20 6l-1.6 5.6L23 15l-6 .8L15 22l-3-4.6L9 22l-2-6.2-6-.8 4.6-3.4L4 6l5.6 1.6z\" opacity=\".95\"/><circle cx=\"12\" cy=\"12\" r=\"3.2\" fill=\"#3a1020\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.order="<svg viewBox=\"0 0 24 24\" fill=\"#fff\"><path d=\"M5 2h2v20H5z\"/><path d=\"M7 3h12l-3 4 3 4H7z\" fill=\"#ffcf4a\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
