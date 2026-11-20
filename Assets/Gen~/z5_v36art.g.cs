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
        // [z5_v36art.js]
        public static float enFakeSurv(Ent k)
        {
var id=k.mimicId;
var src=jor(G.surv.Find1((s)=>s.ch.id == id),G.surv[0]);
var f=Obj_assign(new JO{},src);
f.x=0;
f.y=0;
f.face=k.face;
f.moving=k.moving;
f.state="normal";
f.hp=jor(src.maxHp,2);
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
        public static void drawWireTube(Cv c, float pts, float w, string col)
        {
c.lineCap="round";
c.lineJoin="round";
c.strokeCol=jor(col,"#3a3e48");
c.lineWidth=w;
c.beginPath();
c.moveTo(pts[0],pts[1]);
for(int i=2;i < jlen(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}
c.stroke();
c.strokeCol="rgba(150,158,170,.55)";
c.lineWidth=Mathf.Max(0.6f,w * 0.28f);
c.setLineDash(new float[]{w * 0.35f,w * 0.55f});
c.stroke();
c.setLineDash(new List<object>());
        }
        // [z5_v36art.js]
        public static void drawEnnardTop(Cv c, Ent k, float t)
        {
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,18,12,0,0,TAU);
c.fill();
var casting=k.mimCast > 0;
if((k.mimicT > 0 && !jt(casting))){var f=enFakeSurv(k);c.save();c.rotate(0);drawSurvTop(c,f,t);c.restore();var ph=(t * 0.7f + k.x * 0.003f) % 3;if(ph < 0.35f){c.save();c.rotate(k.face);drawWireTube(c,new float[]{-4,0,-10 - ph * 20,Mathf.Sin(t * 30) * 4},1.6f,"#4a4e58");c.restore();}return;}
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 16) * 0.04f : 0)));
if(jt(casting)){var p=1 - (float)k.mimCast / EN.CAST;for(int i=0;i < 12;i++){var a=i / 12f * TAU + t * 0.6f;var r=6 + p * 30 + Mathf.Sin(t * 5 + i) * 3;c.save();c.globalAlpha=Mathf.Max(0,1 - p * 0.9f);drawWireTube(c,new float[]{Mathf.Cos(a) * 6,Mathf.Sin(a) * 6,Mathf.Cos(a + 0.5f) * r * 0.6f,Mathf.Sin(a + 0.5f) * r * 0.6f,Mathf.Cos(a + 0.2f) * r,Mathf.Sin(a + 0.2f) * r},2.6f,"#3a3e48");c.restore();}drawEnnardBody(c,k,t,Mathf.Max(0,1 - p * 1.4f));if(p > 0.35f){c.save();c.rotate(-k.face);c.globalAlpha=Mathf.Min(1,(p - 0.35f) * 1.7f);var f=enFakeSurv(k);c.translate(Mathf.Cos(k.face) * (1 - p) * 10,Mathf.Sin(k.face) * (1 - p) * 10);drawSurvTop(c,f,t);c.restore();}return;}
drawEnnardBody(c,k,t,1);
        }
        // [z5_v36art.js]
        public static void drawPartyHatTop(Cv c, float x, float y, float a, float s)
        {
c.save();
c.translate(x,y);
c.rotate(a);
c.scaleBy(jor(s,1),jor(s,1));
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
        public static void drawWorm(Cv c, O_worms_e w, float t)
        {
var H=w.hist;
if(jlen(H) < 2){return;}
c.save();
c.lineCap="round";
for(var i=jlen(H) - 1;i > 0;i--){var p=H[i];var q=H[(int)(i - 1)];var ww=2 + 3.6f * (1 - (float)i / jlen(H));c.strokeCol=(jt(i % 2) ? "#454a54" : "#5c626e");c.lineWidth=ww;c.beginPath();c.moveTo(p.x,p.y);c.lineTo(q.x,q.y);c.stroke();}
c.fillCol="#2a2e36";
c.beginPath();
c.arc(w.x,w.y,3.4f,0,TAU);
c.fill();
if(w.burn > 0){c.fillCol="rgba(255,200,80," + Mathf.Min(1,w.burn) + ")";c.beginPath();c.arc(w.x,w.y,4.5f,0,TAU);c.fill();}
c.restore();
        }
        // [z5_v36art.js]
        public static List<string> PSWORD=new List<string>{"..........WW",".........WLW","........WLW.",".......WLW..","......WLW...",".....WLW....","..V.WLW.....","...VLW......","...BV.......","..B..V......",".B..........","B..........."};
        // [z5_v36art.js]
        public static void drawPixelSword(Cv c, float x, float y, float px, float rot)
        {
c.save();
c.translate(x,y);
c.rotate(jor(rot,0));
var C=new O_C{W="#cfd6e4",L="#f4f8ff",V="#7a3ac8",B="#5a3a20"};
for(int r=0;r < 12;r++){for(int q=0;q < 12;q++){var ch=PSWORD[r][q];if(ch == "."){continue;}c.fillCol=C[ch];c.fillRect((q - 1) * px,(r - 11) * px,px + 0.3f,px + 0.3f);}}
c.restore();
        }
        // [z5_v36art.js]
        public static void drawMikamiTop(Cv c, Ent k, float t)
        {
var col=k.ch.col;var skin=jor(k.ch.skin,"#d8b49a");
c.fillCol="rgba(0,0,0,.42)";
c.beginPath();
c.ellipse(2,6,17,12,0,0,TAU);
c.fill();
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 14) * 0.03f : 0)));
var step=(jt(k.moving) ? Mathf.Sin(t * 9) * 4 : 0);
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
c.rotate((jt(del) ? -1.2f + (1 - (float)del.t / MK.DEL_T) * 1.2f : -0.4f + sw * 1.6f));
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
        // [z5_v36art.js] patch 3
        public static void drawNewKillTop__3(Cv c, Jump k, float t)
        {
if(k.ch.id == "ennard"){drawEnnardTop(c,k,t);return;}
if(k.ch.id == "mikami"){drawMikamiTop(c,k,t);return;}
drawNewKillTop__2(c,k,t);
        }
        // [z5_v36art.js]
        public static void drawEnnardFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_SVG ch)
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
glowDot(c,-17,-14,3,jor(ch.eye,"#8ad8ff"),0.9f);
glowDot(c,17,-14,3,jor(ch.eye,"#8ad8ff"),0.9f);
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
        public static void drawMikamiFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_HUNTERS_e ch)
        {
c.save();
c.translate(cx,cy);
c.scaleBy(S / 100f,S / 100f);
var col=jor(ch.col,"#23262e");var skin=jor(ch.skin,"#d8b49a");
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
        // [z5_v36art.js] patch 3
        public static void drawNewAnimFace__3(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "ennard"){drawEnnardFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.ennard));return;}
if(id == "mikami"){drawMikamiFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.mikami));return;}
drawNewAnimFace__2(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [z5_v36art.js] patch 2
        public static void portrait__2(El cv, string side, string id, Ch opt)
        {
portrait__1(cv,side,id,opt);
if(((id != "mikami" || side != "k") || (jt(opt) && jt(opt.noTag)))){return;}
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.fillCol="rgba(0,0,0,.6)";
c.fillRect(0,h - h * 0.13f,w,h * 0.13f);
c.fillCol="#d8dce8";
c.font="bold " + jround(h * 0.07f) + "px sans-serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText("Человек · 1992",w / 2f,h - h * 0.065f);
c.textBaseline="alphabetic";
        }
        // [z5_v36art.js] patch 3
        public static void drawFx__3(Cv c, float t)
        {
drawFx__2(c,t);
if((!jt(G) || !jt(G.e36))){return;}
foreach(var h in G.e36.hats){drawPartyHatTop(c,h.x,h.y,h.a,1);}
foreach(var w in G.e36.worms){drawWorm(c,w,t);}
        }
        // [z5_v36art.js] patch 4
        public static void drawV32Above__4(Cv c, float t, O_AN_STRUCT_e V, float inView)
        {
drawV32Above__3(c,t,V,inView);
if((!jt(G) || !jt(G.e36))){return;}
var E=G.e36;
if(jt(isMikami(V))){foreach(var st in E.steps){if(!jt(inView(st.x,st.y,20))){continue;}var a=Mathf.Max(0,1 - (float)st.t / st.life) * 0.75f;c.save();c.translate(st.x,st.y);c.rotate(st.a);c.fillCol="rgba(235,235,245," + jfixed(a,3) + ")";c.beginPath();c.ellipse(1,0,3.4f,1.9f,0,0,TAU);c.fill();c.fillRect(-4,-1.3f,2.6f,2.6f);c.restore();}foreach(var s in G.surv){if((((s.e36vBy == V && s.e36verd > 0) && s.state != "dead") && jt(inView(s.x,s.y,40)))){c.save();c.strokeCol="rgba(240,240,250," + (0.55f + 0.3f * Mathf.Sin(t * 5)) + ")";c.lineWidth=1.6f;c.setLineDash(new float[]{3,3});c.beginPath();c.arc(s.x,s.y,17,0,TAU);c.stroke();c.setLineDash(new List<object>());c.fillCol="#f0f0f8";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText("ПРИГОВОР " + Mathf.Ceil(s.e36verd),s.x,s.y - 22);if((dist(V,s) < MK.DEL_R + s.r + 30 && jt(cornered(s)))){c.fillCol="#ff5060";c.fillText("УДАЛИТЬ!",s.x,s.y + 30);}c.restore();}}}
if(V.kind == 's'){foreach(var w in E.worms){if((!jt(inView(w.x,w.y,10)) || dist(V,w) > 320)){continue;}glowDot(c,w.x + Mathf.Cos(w.a) * 2,w.y + Mathf.Sin(w.a) * 2,1,"#8ad8ff",0.6f + 0.3f * Mathf.Sin(t * 7 + w.ph));}}
foreach(var s in G.surv){if((!jt(s.e36worm) || !jt(inView(s.x,s.y,30)))){continue;}if(((s != V && !((jt(G.vis) && jt(canView(G.vis,s.x,s.y))))) && G.role == 's')){continue;}c.save();c.strokeCol="#5c626e";c.lineWidth=2.4f;c.beginPath();for(int i=0;i < 10;i++){var a=i * 0.7f + t * 3;var r=9 + Mathf.Sin(i + t * 6) * 1.5f;c.lineTo(s.x + Mathf.Cos(a) * r,s.y + Mathf.Sin(a) * r);}c.stroke();if(s.e36spin > 0){c.strokeCol="#bfe8ff";c.lineWidth=2.5f;c.beginPath();c.arc(s.x,s.y,20,-PI / 2f,-PI / 2f + TAU * Mathf.Min(1,(float)s.e36spin / EN.SPIN_T));c.stroke();}c.restore();}
        }
        // [z5_v36art.js]
        public static void drawV36HUD(float V)
        {
var Y=G.you;
var c=ctx;
c.textBaseline="middle";
c.textAlign="center";
if((Y.kind == 's' && jt(Y.e36worm))){var f=Mathf.Min(1,((float)(jor(Y.e36spin,0))) / EN.SPIN_T);c.fillCol="rgba(0,0,0,.6)";c.fillRect(W / 2f - 110,H * 0.7f - 12,220,24);c.fillCol="#8ad8ff";c.fillRect(W / 2f - 108,H * 0.7f + 6,216 * f,4);c.font="bold 11px sans-serif";c.fillCol="#dff4ff";c.fillText("Червь! Зажми «Действие» и кружись: " + Mathf.Floor(f * 100) + "%",W / 2f,H * 0.7f - 2);}
if((Y.kind == 's' && Y.e36verd > 0)){c.font="bold 11px sans-serif";c.fillCol="#f0f0f8";c.fillText("Приговор: " + Mathf.Ceil(Y.e36verd) + " с — держись подальше от тупиков",W / 2f,H * 0.7f + ((jt(Y.e36worm) ? 26 : 0)));}
if(((Y.kind == 'k' && jt(isEnnard(Y))) && Y.mimCast > 0)){var p=1 - (float)Y.mimCast / EN.CAST;c.fillCol="rgba(0,0,0,.6)";c.fillRect(W / 2f - 90,H - 60,180,12);c.fillCol="#8ad8ff";c.fillRect(W / 2f - 88,H - 58,176 * p,8);}
c.textBaseline="alphabetic";
        }
        // [z5_v36art.js] patch 3
        public static void drawV32HUD__3(float V)
        {
drawV32HUD__2(V);
if((jt(G) && jt(G.e36))){drawV36HUD(V);}
        }
        // [z5_v36art.js]
        public static void drawSoon36(El cv, O_TEASERS_e T, float t)
        {
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
var g=c.createRadialGradient(w / 2f,h * 0.45f,4,w / 2f,h / 2f,w * 0.75f);
g.addColorStop(0,"#1c1a22");
g.addColorStop(1,"#040306");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.save();
c.translate(w / 2f,h * 0.58f);
var s=w / 150f;
c.scaleBy(s,s);
c.fillCol="#000";
c.strokeCol="rgba(140,150,170,.35)";
c.lineWidth=2;
var sil=T.sil;
c.beginPath();
if(sil == "endo"){c.ellipse(0,-30,22,26,0,0,TAU);c.moveTo(-40,60);c.lineTo(-30,10);c.lineTo(30,10);c.lineTo(40,60);c.closePath();}else {if(sil == "speaker"){c.moveTo(-30,-60);c.lineTo(30,-60);c.lineTo(20,-10);c.lineTo(-20,-10);c.closePath();c.rect(-34,0,68,60);}else {if(sil == "chef"){c.ellipse(0,-62,30,18,0,0,TAU);c.rect(-18,-56,36,22);c.ellipse(0,-14,22,24,0,0,TAU);c.moveTo(-50,60);c.quadraticCurveTo(-46,14,0,12);c.quadraticCurveTo(46,14,50,60);c.closePath();}else {if(sil == "noli"){c.ellipse(0,-20,26,40,0,0,TAU);c.moveTo(-44,60);c.lineTo(0,20);c.lineTo(44,60);c.closePath();}else {if(sil == "ghoul"){c.ellipse(0,-24,24,28,0,0,TAU);c.moveTo(-50,60);c.quadraticCurveTo(-44,8,0,6);c.quadraticCurveTo(44,8,50,60);c.closePath();for(int i=0;i < 4;i++){c.moveTo(20,10);c.quadraticCurveTo(60 + i * 8,-30 - i * 14,70 + i * 6,-60 + i * 8);}}else {c.moveTo(-36,-30);c.quadraticCurveTo(-60,-70,-30,-80);c.quadraticCurveTo(0,-50,0,-50);c.quadraticCurveTo(0,-50,30,-80);c.quadraticCurveTo(60,-70,36,-30);c.ellipse(0,-14,30,34,0,0,TAU);c.moveTo(-50,60);c.quadraticCurveTo(-44,16,0,14);c.quadraticCurveTo(44,16,50,60);c.closePath();}}}}}
c.fill();
c.stroke();
if(sil == "jester"){c.fillCol="#c8a050";c.beginPath();c.arc(-30,-80,5,0,TAU);c.arc(30,-80,5,0,TAU);c.fill();glowDot(c,-11,-18,1.6f,"#ffd890",0.5f + 0.3f * Mathf.Sin(t * 2));glowDot(c,11,-18,1.6f,"#ffd890",0.5f + 0.3f * Mathf.Sin(t * 2));}else {if(sil == "endo"){glowDot(c,-8,-32,1.5f,"#ff3030",0.6f);glowDot(c,8,-32,1.5f,"#ff3030",0.6f);}}
c.restore();
c.fillCol="rgba(255,255,255," + (0.75f + 0.2f * Mathf.Sin(t * 2)) + ")";
c.font="bold " + jround(h * 0.42f) + "px serif";
c.textAlign="center";
c.textBaseline="middle";
c.fillText("?",w / 2f,h * 0.42f);
c.textBaseline="alphabetic";
        }
        // [z5_v36art.js]
        public static List<O_SHOP_BANNERS_e> SHOP_BANNERS=new List<O_SHOP_BANNERS_e>{new O_SHOP_BANNERS_e{id="bn_s_park",name="Ночной парк",price=350,col="#1a2a4a"},new O_SHOP_BANNERS_e{id="bn_s_carousel",name="Карусель в тумане",price=450,col="#4a1a2a"},new O_SHOP_BANNERS_e{id="bn_s_key",name="Заводной ключ",price=600,col="#3a2a10"}};
        // [z5_v36art.js]
        public static Dictionary<string,object> _bnCache=new Dictionary<string,object>{};
        // [z5_v36art.js]
        public static void drawBanner__0(El cv, string id, float t)
        {
var c=cv.getContext("2d");var w=cv.width;var h=cv.height;
c.clearRect(0,0,w,h);
var sb=SHOP_BANNERS.Find1((b)=>b.id == id);
if(jt(sb)){var g=c.createLinearGradient(0,0,w,h);g.addColorStop(0,sb.col);g.addColorStop(1,"#050407");c.fillCol=g;c.fillRect(0,0,w,h);if(id == "bn_s_park"){for(int i=0;i < 40;i++){c.fillCol="rgba(255,255,230," + (0.3f + 0.5f * (i * 37 % 10) / 10f) + ")";c.fillRect(i * 97 % w,i * 53 % (h * 0.5f),1.5f,1.5f);}c.fillCol="#07060a";c.beginPath();c.moveTo(0,h);for(float x=0;x <= w;x+=w / 12f){c.lineTo(x,h * 0.62f + Mathf.Sin(x * 0.05f) * h * 0.06f);}c.lineTo(w,h);c.fill();c.strokeCol="#07060a";c.lineWidth=h * 0.03f;c.beginPath();c.arc(w * 0.72f,h * 0.62f,h * 0.3f,PI,TAU);c.stroke();for(int i=0;i < 8;i++){var a=PI + i / 7f * PI;c.beginPath();c.moveTo(w * 0.72f,h * 0.62f);c.lineTo(w * 0.72f + Mathf.Cos(a) * h * 0.3f,h * 0.62f + Mathf.Sin(a) * h * 0.3f);c.stroke();}}else {if(id == "bn_s_carousel"){c.fillCol="rgba(255,220,180,.08)";for(int i=0;i < 5;i++){c.beginPath();c.ellipse(w * 0.5f,h * (0.3f + i * 0.12f),w * (0.5f - i * 0.05f),h * 0.08f,0,0,TAU);c.fill();}c.fillCol="#120609";c.beginPath();c.moveTo(w * 0.3f,h * 0.45f);c.lineTo(w * 0.5f,h * 0.12f);c.lineTo(w * 0.7f,h * 0.45f);c.closePath();c.fill();c.fillRect(w * 0.3f,h * 0.45f,w * 0.4f,h * 0.06f);for(int i=0;i < 5;i++){c.fillRect(w * (0.33f + i * 0.085f),h * 0.51f,3,h * 0.35f);}c.fillRect(w * 0.28f,h * 0.86f,w * 0.44f,h * 0.06f);}else {c.save();c.translate(w * 0.5f,h * 0.5f);c.rotate(Mathf.Sin(jor(t,0)) * 0.2f);c.fillCol="#c8a050";c.fillRect(-w * 0.3f,-h * 0.05f,w * 0.42f,h * 0.1f);c.beginPath();c.arc(-w * 0.3f,0,h * 0.2f,0,TAU);c.arc(w * 0.15f,0,h * 0.08f,0,TAU);c.fill();c.fillCol="#3a2a10";c.beginPath();c.arc(-w * 0.3f,0,h * 0.09f,0,TAU);c.fill();c.restore();}}c.fillCol="rgba(255,240,215,.75)";c.font="bold " + jround(h * 0.12f) + "px serif";c.textAlign="left";c.fillText(sb.name,w * 0.04f,h * 0.9f);return;}
var cid=jrep(id,new JRegex(@"^bn_",""),"");
var side=((jt(KMAP[cid]) && !jt(HMAP[cid])) ? "k" : "s");
var ch=(side == "k" ? KMAP[cid] : HMAP[cid]);
if(!jt(ch)){c.fillCol="#120c10";c.fillRect(0,0,w,h);return;}
var g=c.createLinearGradient(0,0,w,0);
g.addColorStop(0,(side == "k" ? "#2a0810" : "#0a1a2a"));
g.addColorStop(0.6f,shadeS(jor(ch.col,"#333333"),-0.5f));
g.addColorStop(1,"#050407");
c.fillCol=g;
c.fillRect(0,0,w,h);
c.strokeCol="rgba(255,255,255,.05)";
c.lineWidth=h * 0.08f;
for(var x=-h;x < w;x+=h * 0.35f){c.beginPath();c.moveTo(x,h);c.lineTo(x + h,0);c.stroke();}
if(!jt(_bnCache[cid])){var p=document.createElement("canvas");p.width=p.height=220;portrait(p,side,cid,new JO{{"noTag",1}});_bnCache[cid]=p;}
c.drawImage(_bnCache[cid],w - h * 1.25f,-h * 0.1f,h * 1.25f,h * 1.25f);
var fd=c.createLinearGradient(w - h * 1.3f,0,w - h * 0.6f,0);
fd.addColorStop(0,"rgba(0,0,0,1)");
fd.addColorStop(1,"rgba(0,0,0,0)");
c.fillCol=fd;
c.fillRect(w - h * 1.3f,0,h * 0.7f,h);
c.fillCol="rgba(255,240,215,.85)";
c.font="bold " + jround(h * 0.16f) + "px serif";
c.textAlign="left";
c.fillText((side == "s" ? FULLNAME(ch) : ch.name),w * 0.04f,h * 0.88f);
        }
        public static void __init_z5_v36art_js()
        {
            try{SVG.mimic="<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"11\" rx=\"7\" ry=\"8\" fill=\"#e8e4e0\"/><path d=\"M8 9.5h2.4M13.6 9.5H16\" stroke=\"#123\" stroke-width=\"1.6\"/><path d=\"M9 15q3 2 6 0\" stroke=\"#c03040\" stroke-width=\"1.4\" fill=\"none\"/><path d=\"M12 1l3 5H9z\" fill=\"#4ab0e8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.worm="<svg viewBox=\"0 0 24 24\"><path d=\"M3 18c3-6 6 2 9-4s6 0 9-6\" stroke=\"#8a9098\" stroke-width=\"3.2\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M3 18c3-6 6 2 9-4s6 0 9-6\" stroke=\"#2a2e36\" stroke-width=\"1\" stroke-dasharray=\"1.2 1.6\" fill=\"none\"/><circle cx=\"21\" cy=\"8\" r=\"1.3\" fill=\"#8ad8ff\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.hatch="<svg viewBox=\"0 0 24 24\"><circle cx=\"12\" cy=\"12\" r=\"9\" fill=\"#3a3e46\" stroke=\"#9aa0a8\" stroke-width=\"1.6\"/><path d=\"M5 9h14M4 12h16M5 15h14\" stroke=\"#15171a\" stroke-width=\"1.6\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.verdict="<svg viewBox=\"0 0 24 24\"><rect x=\"5\" y=\"3\" width=\"13\" height=\"18\" rx=\"1.5\" fill=\"#e8e8ea\"/><path d=\"M8 8h7M8 11h7M8 14h4\" stroke=\"#333\" stroke-width=\"1.2\"/><path d=\"M13 13l6 6\" stroke=\"#c02030\" stroke-width=\"2.4\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.psword="<svg viewBox=\"0 0 24 24\" shape-rendering=\"crispEdges\"><path fill=\"#cfd6e4\" d=\"M16 2h4v2h-2v2h-2v2h-2v2h-2v2h-2V10h2V8h2V6h2V4h-2z\"/><path fill=\"#7a3ac8\" d=\"M6 12h2v2h2v2H8v2H6v-2H4v-2h2z\"/><path fill=\"#5a3a20\" d=\"M4 18h2v2H4z\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.del="<svg viewBox=\"0 0 24 24\"><path d=\"M4 12h16\" stroke=\"#e8e8ea\" stroke-width=\"2.4\"/><path d=\"M12 4v16\" stroke=\"#e8e8ea\" stroke-width=\"1\" opacity=\".4\"/><circle cx=\"12\" cy=\"12\" r=\"8\" fill=\"none\" stroke=\"#c02030\" stroke-width=\"1.8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
