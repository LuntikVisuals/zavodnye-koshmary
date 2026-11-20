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
        // [x_v34art.js]
        public static string ryEyeCol(float k)
        {
return (ryRageOf(k) >= RY.RAGE_X ? "#ff2a2a" : "#ffd23a");
        }
        // [x_v34art.js]
        public static void drawRyukTop(Cv c, Ent k, float t)
        {
var ch=k.ch;var fly=k.flyT > 0;var col=ch.col;var skin=jor(ch.skin,"#5a6478");
var lift=(jt(fly) ? 7 + Mathf.Sin(t * 7) * 1.5f : 0);
c.fillCol="rgba(0,0,0," + ((jt(fly) ? 0.3f : 0.45f)) + ")";
c.beginPath();
c.ellipse(2 + lift * 0.6f,6 + lift,(jt(fly) ? 16 : 18),(jt(fly) ? 11 : 13),0,0,TAU);
c.fill();
c.translate(0,-lift);
c.rotate(k.face + (((jt(k.moving) && !jt(fly)) ? Mathf.Sin(t * 20) * 0.04f : 0)));
var step=((jt(k.moving) && !jt(fly)) ? Mathf.Sin(t * 9) * 4 : 0);
var span=(jt(fly) ? 1 : 0.35f);var flap=(jt(fly) ? Mathf.Sin(t * 14) * 0.55f : Mathf.Sin(t * 1.5f) * 0.06f);
foreach(var sd in new float[]{-1,1}){c.save();c.translate(-4,sd * 7);c.rotate(sd * (0.25f + flap * span));c.fillCol="#14121a";c.beginPath();c.moveTo(0,0);var L=(jt(fly) ? 36 : 20);for(int i=0;i <= 5;i++){var a=-0.9f + i * 0.32f;c.lineTo(-Mathf.Cos(a) * L * 0.5f - L * 0.35f - i * 1.5f,sd * (4 + i * L * 0.11f));}c.lineTo(-6,sd * 3);c.closePath();c.fill();c.strokeCol="#2c2838";c.lineWidth=1.2f;c.beginPath();for(int i=0;i < 4;i++){c.moveTo(-3,sd * 2);c.lineTo(-L * 0.55f - i * 2,sd * (5 + i * L * 0.12f));}c.stroke();c.restore();}
if(!jt(fly)){c.fillCol=shadeS(col,-0.3f);c.beginPath();c.ellipse(step - 2,-6,6,3.5f,0,0,TAU);c.ellipse(-step - 2,6,6,3.5f,0,0,TAU);c.fill();}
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
if((!jt(k.str1) || jt(eat))){c.fillCol="#d8242a";c.beginPath();c.arc((jt(eat) ? 13 : 18),(jt(eat) ? 4 : 11),3.6f,0,TAU);c.fill();c.fillCol="#4aa83a";c.fillRect((jt(eat) ? 13 : 18),(jt(eat) ? -1 : 6),1.5f,2.5f);}
c.fillCol="#0a0a0a";
c.save();
c.translate((jt(write) ? 14 : 17),(jt(write) ? -3 : -12));
c.rotate((jt(write) ? 0 : 0.3f));
c.fillRect(-4,-5.5f,(jt(write) ? 12 : 8),11);
c.strokeCol="#888";
c.lineWidth=0.8f;
c.strokeRect(-4,-5.5f,(jt(write) ? 12 : 8),11);
if(jt(write)){c.strokeCol="#ddd";c.beginPath();c.moveTo(0,-3);c.lineTo(6,-3);c.moveTo(0,0);c.lineTo(5,0);c.stroke();}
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
if((jt(k.str1) && !jt(eat))){c.strokeCol="rgba(255,60,60," + jfixed(0.4f + 0.3f * Mathf.Sin(t * 8),2) + ")";c.lineWidth=1.5f;c.beginPath();c.arc(0,0,22,0,TAU);c.stroke();}
        }
        // [x_v34art.js] patch 1
        public static void drawNewKillTop__1(Cv c, Jump k, float t)
        {
if(k.ch.id == "ryuk"){drawRyukTop(c,k,t);return;}
drawNewKillTop__0(c,k,t);
        }
        // [x_v34art.js]
        public static void drawRyukFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_HUNTERS_e ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var skin=jor(ch.skin,"#5a6478");var col=jor(ch.col,"#1c1c26");
var red=!(!(((jt(G) && jt(G.killers)) && jt(G.killers.Any((k)=>(jt(isRyuk(k)) && ryRageOf(k) >= RY.RAGE_X))))));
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
for(int i=0;i <= 8;i++){c.lineTo(-30 + i * 7.5f,-34 + ((jt(i % 2) ? 14 : 0)));}
c.lineTo(30,-44);
c.lineTo(-30,-44);
c.closePath();
c.fill();
foreach(var sd in new float[]{-1,1}){c.fillCol="#0b0a10";c.beginPath();c.ellipse(sd * 13,-12,13,12,0,0,TAU);c.fill();var ec=(jt(red) ? "#ff2a2a" : "#ffd23a");var eg=c.createRadialGradient(sd * 13,-12,0,sd * 13,-12,22);eg.addColorStop(0,hexA(ec,0.55f * GA));eg.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=eg;c.beginPath();c.arc(sd * 13,-12,22,0,TAU);c.fill();c.fillCol=ec;c.globalAlpha=GA;c.beginPath();c.arc(sd * 13,-12,9.5f,0,TAU);c.fill();c.fillCol=(jt(red) ? "#5a0000" : "#c81818");c.beginPath();c.arc(sd * 13 + sd * 1.5f,-11,3.6f,0,TAU);c.fill();c.globalAlpha=1;}
var j=(jor(jaw,0)) * 14;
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
if(id == "ryuk"){drawRyukFace(c,cx,cy,S,t,jaw,GA,jor(ch,KMAP.ryuk));return;}
drawNewAnimFace__0(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [x_v34art.js] patch 2
        public static void drawFx__2(Cv c, float t)
        {
drawFx__1(c,t);
foreach(var f in G.fx){if(f.type != "ryname"){continue;}var a=Mathf.Max(0,1 - (float)f.t / 1.5f);c.globalAlpha=a;c.fillCol="rgba(0,0,0,.75)";c.font="bold 12px serif";c.textAlign="center";var w=c.measureText(f.text) + 14;c.fillRect(f.x - w / 2f,f.y - 10,w,18);c.fillCol="#f0f0f0";c.fillText(f.text,f.x,f.y + 3);c.globalAlpha=1;}
        }
        // [x_v34art.js] patch 2
        public static void drawV32Above__2(Cv c, float t, Ent V, float inView)
        {
drawV32Above__1(c,t,V,inView);
if((V.kind == 'k' && jt(isRyuk(V)))){foreach(var s in G.surv){if(((((s.state == "dead" || s.state == "escaped") || s.state == "hidden") || s.state == "vent") || s.state == "tent")){continue;}if(s.dnT > 0){aura(c,s.x,s.y,15,"#b080ff",t);c.fillCol="#e8d8ff";c.font="bold 9px serif";c.textAlign="center";c.fillText("✎ " + s.ch.name + " " + Mathf.Ceil(s.dnT),s.x,s.y - 22);}else {if((ryRageOf(V) >= RY.RAGE_X && s.invis <= 0)){aura(c,s.x,s.y,12,"#ff2a2a",t);}}}}
if((V.kind == 's' && V.eyesT > 0)){foreach(var k in G.killers){if((!jt(isRyuk(k)) || jt(k.gone))){continue;}aura(c,k.x,k.y,20,"#ffe08a",t);glowDot(c,k.x + Mathf.Cos(k.face) * 9,k.y + Mathf.Sin(k.face) * 9,2.5f,ryEyeCol(k),1);}}
        }
        // [x_v34art.js] patch 3
        public static void drawV32Above__3(Cv c, float t, O_cam V, float inView)
        {
drawV32Above__2(c,t,V,inView);
if(!jt(isWinslow())){return;}
var f=floorOf(V);
foreach(var (y,up,dn) in new[]{new[]{WH_FLOOR_Y[0],3,2},new[]{WH_FLOOR_Y[1],2,1}}){if(Mathf.Abs(y - V.y) > 420){continue;}var other=(f >= up ? dn : up);if((other == f || (f != up && f != dn))){continue;}var above=other > f;c.save();c.globalAlpha=0.75f;c.strokeCol="#8a7a6a";c.setLineDash(new float[]{10,8});c.lineWidth=1.5f;c.beginPath();c.moveTo(V.x - 700,y);c.lineTo(V.x + 700,y);c.stroke();c.setLineDash(new List<object>());c.font="bold 12px sans-serif";c.textAlign="center";c.fillCol="#d8c8a8";for(var x=Mathf.Floor((V.x - 600) / 320f) * 320;x < V.x + 600;x+=320){c.fillText(((jt(above) ? "▲ " : "▼ ")) + "Этаж " + other + ((other == 3 ? " · чердак" : "")),x + 160,y + ((jt(above) ? -10 : 18)));}c.restore();}
        }
        // [x_v34art.js]
        public static void drawV34HUD(O_AN_STRUCT_e V)
        {
var c=ctx;var Y=G.you;
c.textBaseline="middle";
if(jt(isWinslow())){var f=floorOf(V);float top=8;var yy=top + (((G.role == 's' && !jt(G.ev)) ? 94 : 72));c.fillCol="rgba(0,0,0,.6)";rrect(c,8,yy - 9,74,18,6);c.fill();c.font="bold 11px sans-serif";c.textAlign="left";c.fillCol=(f == 3 ? "#d8c8ff" : (f == 2 ? "#ffd8a0" : "#a8e8ff"));c.fillText("Этаж " + f + ((f == 3 ? " · чердак" : "")),14,yy);var marks=new List<object>();if(V.kind == 's'){foreach(var k in G.killers){if((((!jt(k.gone) && jt(k.moving)) && floorOf(k) != f) && Mathf.Abs(k.x - V.x) < 560)){marks.Add(k);}}}else {foreach(var s in G.surv){if(((((s.state == "normal" && jt(s.moving)) && (jt(s.sprint) || s.boost > 0)) && floorOf(s) != f) && Mathf.Abs(s.x - V.x) < 560)){marks.Add(s);}}}foreach(var e in marks){var up=floorOf(e) > f;var sx=clamp(W / 2f + (e.x - G.cam.x) * VS,40,W - 40);var sy=(jt(up) ? 62 : H - 56);var a=0.55f + 0.35f * Mathf.Sin(G.t * 9 + e.x);c.globalAlpha=a;c.fillCol="rgba(0,0,0,.55)";rrect(c,sx - 40,sy - 10,80,20,8);c.fill();c.fillCol=(e.kind == 'k' ? "#ff8a8a" : "#9fdcff");c.font="bold 10px sans-serif";c.textAlign="center";c.fillText((jt(up) ? "▲ шаги сверху" : "▼ шаги снизу"),sx,sy);c.globalAlpha=1;}}
if((Y.kind == 'k' && jt(isRyuk(Y)))){var r=ryRageOf(Y);float w=150;var x0=W / 2f - w / 2f;var y0=H - 50;c.fillCol="rgba(0,0,0,.6)";c.fillRect(x0 - 2,y0 - 2,w + 4,10);var gr=c.createLinearGradient(x0,0,x0 + w,0);gr.addColorStop(0,"#7a1a2a");gr.addColorStop(1,"#ff2a2a");c.fillCol=gr;c.fillRect(x0,y0,(float)(w * r) / RY.RAGE_MAX,6);c.fillCol="rgba(255,255,255,.5)";c.fillRect(x0 + (float)(w * RY.RAGE_X) / RY.RAGE_MAX,y0 - 2,1.5f,10);c.font="bold 10px sans-serif";c.textAlign="center";c.fillCol=(r >= RY.RAGE_X ? "#ff6a6a" : "#e8c8c8");c.fillText("Ярость " + r + "/" + RY.RAGE_MAX + ((jt(Y.str1) ? " · «Сила 1»" : "")) + ((Y.flyT > 0 ? " · полёт " + Mathf.Ceil(Y.flyT) + " с" : "")),W / 2f,y0 - 9);if(r >= RY.RAGE_X){var vg=c.createRadialGradient(W / 2f,H / 2f,H * 0.4f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);vg.addColorStop(0,"rgba(0,0,0,0)");vg.addColorStop(1,"rgba(140,0,0,.25)");c.fillCol=vg;c.fillRect(0,0,W,H);}}
if(((Y.kind == 's' && Y.state != "dead") && Y.state != "escaped")){var s="";if(Y.dnT > 0){s="✎ Твоё имя в Тетради смерти: " + Mathf.Ceil(Y.dnT) + " с";}if(Y.eyesT > 0){s=((jt(s) ? s + " · " : "")) + "Глаза бога смерти: " + Mathf.Ceil(Y.eyesT) + " с";}if(jt(s)){c.font="bold 11px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.55)";var w=c.measureText(s) + 16;c.fillRect(W / 2f - w / 2f,H - 64,w,18);c.fillCol=(Y.dnT > 0 ? "#d8c0ff" : "#ffe08a");c.fillText(s,W / 2f,H - 55);}}
c.textBaseline="alphabetic";
        }
        // [x_v34art.js] patch 1
        public static void drawV32HUD__1(float V)
        {
drawV32HUD__0(V);
drawV34HUD(V);
        }
        public static void __init_x_v34art_js()
        {
            try{SVG.wing="<svg viewBox=\"0 0 24 24\" fill=\"#d8d0ff\"><path d=\"M12 13C9 8 5 5 1 4c2 3 2 5 1 7 2 0 3 1 3 2-1 1-2 2-2 4 2-1 4-1 5 0 0-2 2-3 4-4zM12 13c3-5 7-8 11-9-2 3-2 5-1 7-2 0-3 1-3 2 1 1 2 2 2 4-2-1-4-1-5 0 0-2-2-3-4-4z\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.apple="<svg viewBox=\"0 0 24 24\"><path d=\"M12 7c-3-2-8-1-8 5 0 5 4 10 6 10 1 0 1-1 2-1s1 1 2 1c2 0 6-5 6-10 0-6-5-7-8-5z\" fill=\"#e8343a\"/><path d=\"M12 7c0-2 1-4 3-5\" stroke=\"#5a3a1a\" stroke-width=\"1.6\" fill=\"none\"/><path d=\"M13 5c2-2 4-2 5-1-1 2-3 2-5 1z\" fill=\"#4aa83a\"/><ellipse cx=\"8.5\" cy=\"11\" rx=\"1.5\" ry=\"2.4\" fill=\"#ff9a9a\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.book="<svg viewBox=\"0 0 24 24\"><rect x=\"4\" y=\"2\" width=\"16\" height=\"20\" rx=\"1.5\" fill=\"#111\" stroke=\"#bbb\" stroke-width=\"1\"/><rect x=\"5.5\" y=\"3\" width=\"2\" height=\"18\" fill=\"#2a2a2a\"/><path d=\"M10 9h7M10 12h7M10 15h5\" stroke=\"#777\" stroke-width=\"1\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
