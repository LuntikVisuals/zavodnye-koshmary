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
        // [zc_v38c_art.js] patch 5
        public static void setupButtons__5(float role)
        {
var k=jand(G,G.you);
var ch=(jt(k) ? k.ch : null);
var m=jand(jand(role == "k",ch),(ch.id == "jester" ? BTN_ROLE.kj : (ch.id == "echo" ? BTN_ROLE.ke8 : null)));
if(jt(m)){var keep=BTN_ROLE.k;BTN_ROLE.k=m;try{setupButtons__4(role);}finally{BTN_ROLE.k=keep;}return;}
setupButtons__4(role);
        }
        // [zc_v38c_art.js] patch 6
        public static void updateButtons__6()
        {
updateButtons__5();
if((!jt(G) || G.role != 'k')){return;}
var Y=G.you;
if(!jt(isV38K(Y))){return;}
var K=k38(Y);
void set(string id,string label,float cd,float off,float hot,string ic){var el=S_(id);if(!jt(el)){return;}var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));if((jt(ic) && el.dataset.ic != ic)){el.dataset.ic=ic;var sv=el.querySelector("svg");if(jt(sv)){sv.outerHTML=SVG[ic];}}}
if(jt(isJester(Y))){var n=jlen(jsBoxes(Y));var recent=(jt(K.lastBox) && G.t - K.lastBox.t < 5);var tp=((n >= JS_.BOX_MAX || jt(recent)) && n > 0);if(jt(tp)){set("b3",(jt(recent) ? "К коробке!" : "Телепорт"),(float)K.tpCd / JS_.TP_CD,(K.tpCd > 0 || !(!jt(Y.carry))),(K.tpCd <= 0 && !jt(Y.carry)),"jtp");}else {set("b3","Коробка " + n + "/" + JS_.BOX_MAX,(float)Y.powCd / Y.ch.pow.cd,(Y.powCd > 0 || !(!jt(Y.carry))),(Y.powCd <= 0 && !jt(Y.carry)),"jbox");}set("b5","Мячи",((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd,((jor(Y.powCd2,0)) > 0 || !(!jt(Y.carry))),(!(Y.powCd2 > 0) && !jt(Y.carry)));set("b6",(jt(K.joke) ? "Шутка ✓" : "Шутка"),(jt(K.joke) ? 1 : 0),K.joke,!jt(K.joke));}else {if(jt(isEcho(Y))){var gh=v38G().ghosts.Find1((g)=>g.by == Y);set("b3","Нити",(float)Y.powCd / Y.ch.pow.cd,(Y.powCd > 0 || !(!jt(Y.carry))),(Y.powCd <= 0 && !jt(Y.carry)));set("b5",(jt(gh) ? "Поменяться" : "Отголосок"),(jt(gh) ? 0 : ((float)(jor(Y.powCd2,0))) / Y.ch.pow2.cd),(!jt(gh) && ((jor(Y.powCd2,0)) > 0 || !(!jt(Y.carry)))),(!(!jt(gh)) || !(Y.powCd2 > 0)));set("b6","Шкатулка",((float)(jor(Y.powCd3,0))) / Y.ch.pow3.cd,((jor(Y.powCd3,0)) > 0 || !(!jt(Y.carry))),(!(Y.powCd3 > 0) && !jt(Y.carry)));}}
        }
        // [zc_v38c_art.js] patch 6
        public static string v31KillerStatus__6(float Y)
        {
if(!jt(isV38K(Y))){return v31KillerStatus__5(Y);}
var K=k38(Y);
if(jt(isJester(Y))){return "Коробок " + jlen(jsBoxes(Y)) + "/3 · телепорт " + ((K.tpCd > 0 ? Mathf.Ceil(K.tpCd) + " с" : "готов")) + " · обида +" + jround(K.grudge * 100) + "%";}
if(jt(isEcho(Y))){return "Он помнит: поймано " + K.caught + " · нити, отголосок, колыбельная";}
return "";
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
        public static void drawJesterTop(Cv c, Killer k, float t, float ghostA)
        {
var ch=k.ch;
if(!float.IsNaN(ghostA)){c.globalAlpha=ghostA;}
v38Shadow(c,18,12);
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 16) * 0.06f : 0)));
var st=(jt(k.moving) ? Mathf.Sin(t * 12) * 4 : 0);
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
for(int i=-2;i < 3;i++){for(int j=-2;j < 3;j++){if(jt(i + j & 1)){c.beginPath();c.moveTo(i * 8 - 2,j * 8 - 4);c.lineTo(i * 8 + 2,j * 8);c.lineTo(i * 8 - 2,j * 8 + 4);c.lineTo(i * 8 - 6,j * 8);c.fill();}}}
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
        public static void drawEchoTop(Cv c, Killer k, float t, float ghostA)
        {
var ch=k.ch;
if(!float.IsNaN(ghostA)){c.globalAlpha=ghostA;}
v38Shadow(c,14,10);
c.rotate(k.face + ((jt(k.moving) ? Mathf.Sin(t * 10) * 0.04f : 0)));
var st=(jt(k.moving) ? Mathf.Sin(t * 9) * 5 : 0);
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
        // [zc_v38c_art.js] patch 5
        public static void drawNewKillTop__5(Cv c, Jump k, float t)
        {
var id=k.ch.id;
if(id == "jester"){drawJesterTop(c,k,t);return;}
if(id == "echo"){drawEchoTop(c,k,t);return;}
drawNewKillTop__4(c,k,t);
        }
        // [zc_v38c_art.js]
        public static object _jFaceMask=null;
        // [zc_v38c_art.js]
        public static void drawJesterFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_KILLERS_e ch)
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
jeach(new[]{new float[]{-1,-1},new float[]{0,0},new float[]{1,1}},(_p0,i)=>{var sd=_p0[0];c.fillCol=hatC[i];c.beginPath();c.moveTo(-36 + i * 24,-60);c.quadraticCurveTo(sd * 60,-120 + Mathf.Abs(sd) * 10,sd * 86,-96 + Mathf.Abs(sd) * -6 + ((jt(sd) ? 0 : -30)));c.quadraticCurveTo(sd * 20,-80,-12 + i * 24,-60);c.fill();});
c.fillCol="#e0b040";
jeach(new[]{new float[]{-86,-96},new float[]{0,-126},new float[]{86,-96}},(_p0,i)=>{var (x,y)=_p0;c.beginPath();c.arc(x,y + Mathf.Sin(t * 3 + i) * 2,8,0,TAU);c.fill();});
float R=62;
if((!jt(_jFaceMask) || _jFaceMask.R != R)){try{_jFaceMask=jmBuild(R);_jFaceMask.R=R;}catch(System.Exception e){_jFaceMask=null;}}
if(jt(_jFaceMask)){var m=_jFaceMask;c.drawImage(m.cv,(float)(-m.cw) / DPR / 2f,(float)(-m.ch) / DPR / 2f - 8,(float)m.cw / DPR,(float)m.ch / DPR);var ga=(float.IsNaN(GA) ? 1 : GA);foreach(var e in m.eyes){glowDot(c,e.cx,e.cy - 8,3,ch.eye,0.7f * ga);}c.strokeCol="#2a1a0a";c.lineWidth=2;var my=(jor(m.my,R * 0.45f)) - 8;c.beginPath();c.moveTo(-22,my);c.quadraticCurveTo(0,my + 8 + jaw * 10,22,my);c.stroke();for(int i=-3;i <= 3;i++){if(i == 0){continue;}c.beginPath();c.moveTo(i * 6,my - 4);c.lineTo(i * 6 + ((i > 0 ? 2 : -2)),my + 6 + jaw * 6);c.stroke();}}
c.restore();
        }
        // [zc_v38c_art.js]
        public static void drawEchoFace(Cv c, float cx, float cy, float S, float t, float jaw, float GA, O_KILLERS_e ch)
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
        // [zc_v38c_art.js] patch 5
        public static void drawNewAnimFace__5(Cv c, string id, float cx, float cy, float S, float t, float jaw, float GA, Ch ch)
        {
if(id == "jester"){drawJesterFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.jester));return;}
if(id == "echo"){drawEchoFace(c,cx,cy,S,t,jor(jaw,0),GA,jor(ch,KMAP.echo));return;}
drawNewAnimFace__4(c,id,cx,cy,S,t,jaw,GA,ch);
        }
        // [zc_v38c_art.js]
        public static void drawBox38(Cv c, O_boxes_e b, float t)
        {
var open=b.pop > 0;
c.save();
c.translate(b.x,b.y);
var sh=(b.arm <= 0 ? Mathf.Sin(t * 6 + b.x) * 0.04f : 0);
c.rotate(sh);
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(2,8,12,5,0,0,TAU);
c.fill();
c.fillCol="#5a2a7a";
c.fillRect(-10,-8,20,16);
c.fillCol="#e0b040";
c.fillRect(-10,-8,20,2.5f);
c.fillRect(-10,5.5f,20,2.5f);
c.fillCol="#e0b040";
c.font="bold 9px sans-serif";
c.textAlign="center";
c.fillText("?",0,4);
c.strokeCol="#888";
c.lineWidth=1.5f;
c.beginPath();
c.moveTo(10,0);
c.lineTo(14,0);
c.lineTo(14,-4);
c.stroke();
if(jt(open)){var h=26 * Mathf.Min(1,b.pop * 3);c.strokeCol="#bbb";c.lineWidth=1.2f;c.beginPath();for(int i=0;i < 8;i++){c.lineTo(Mathf.Sin(i * 2) * 4,-8 - i * h / 8f);}c.stroke();c.fillCol="#8a6a40";c.beginPath();c.arc(0,-8 - h,6,0,TAU);c.fill();c.strokeCol="#ffd890";c.lineWidth=1;c.beginPath();c.arc(-2,-9 - h,1.5f,0.5f,2.6f);c.stroke();c.beginPath();c.arc(2,-9 - h,1.5f,0.5f,2.6f);c.stroke();}
if((b.arm > 0 && !jt(open))){c.fillCol="rgba(255,255,255,.5)";c.font="8px sans-serif";c.fillText(Mathf.Ceil(b.arm),0,-12);}
c.restore();
        }
        // [zc_v38c_art.js]
        public static void drawV38Above(Cv c, float t, float V, float inView)
        {
var E=G.v38;
if(!jt(E)){return;}
var you=G.you;
foreach(var z in E.zones){if(!jt(inView(z.x,z.y,z.r + 10))){continue;}var a=Mathf.Min(1,((float)(z.life - z.t)) / 1.5f);c.strokeCol="rgba(159,232,255," + 0.5f * a + ")";c.lineWidth=2;c.setLineDash(new float[]{6,5});c.beginPath();c.arc(z.x,z.y,z.r,t * 0.4f,t * 0.4f + TAU);c.stroke();c.setLineDash(new List<object>());c.fillCol="rgba(120,180,255," + 0.08f * a + ")";c.beginPath();c.arc(z.x,z.y,z.r,0,TAU);c.fill();c.fillCol="#3a2a3a";c.fillRect(z.x - 8,z.y - 5,16,10);c.fillCol="#c8ccd8";c.fillRect(z.x - 8,z.y - 7,16,2);c.font="12px serif";c.textAlign="center";for(int i=0;i < 3;i++){var ph=(t * 0.6f + i / 3f) % 1;c.fillCol="rgba(159,232,255," + a * (1 - ph) + ")";c.fillText("♪",z.x + Mathf.Sin(ph * 6 + i) * 14,z.y - 10 - ph * 40);}if(((((G.role == 's' && jt(you)) && you.state == "normal") && dxy(you.x,you.y,z.x,z.y) < z.r) && you.v38zT > 0)){c.fillCol="#9fe8ff";c.font="bold 10px sans-serif";c.fillText("Сон через " + jfixed(Mathf.Max(0,EC.SLEEP_AT - you.v38zT),1),you.x,you.y - 34);}}
foreach(var b in E.boxes){if(!jt(inView(b.x,b.y,30))){continue;}if(((G.role == 's' && !((jt(G.vis) && jt(canView(G.vis,b.x,b.y))))) && b.pop <= 0)){continue;}drawBox38(c,b,t);}
foreach(var s in G.surv){if((((s.state == "dead" || s.state == "escaped") || s.state == "hidden") || s.state == "vent")){continue;}if(!jt(inView(s.x,s.y,40))){continue;}var vis=jor((s == V || G.role == 's'),jand(G.vis,canView(G.vis,s.x,s.y)));if(!jt(vis)){continue;}if(s.v38stun > 0){c.fillCol="#ffe27a";for(int i=0;i < 3;i++){var a=t * 6 + i * TAU / 3f;star(c,s.x + Mathf.Cos(a) * 11,s.y - 20 + Mathf.Sin(a) * 4,2.5f);}}if(s.v38sleep > 0){c.fillCol="#9fe8ff";c.font="bold 11px sans-serif";c.textAlign="center";c.fillText("Z z",s.x + 8,s.y - 20 - t * 10 % 8);}if(jt(s.v38pup)){var k=s.v38pup.k;c.strokeCol="rgba(159,232,255,.75)";c.lineWidth=1;c.beginPath();foreach(var o in new float[]{-6,0,6}){c.moveTo(s.x + o,s.y - 10);c.quadraticCurveTo((s.x + k.x) / 2f + o,Mathf.Min(s.y,k.y) - 40,k.x + o * 0.5f,k.y - 6);}c.stroke();}if(((jt(s.v38slow) && s.v38slow.t > 0) && jt(s.v38jg))){c.fillCol="#e0b040";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText(("●").Repeat(s.v38jg.n),s.x,s.y - 30);}}
foreach(var p in E.balls){if(!jt(inView(p.x,p.y,10))){continue;}c.fillCol=p.col;c.beginPath();c.arc(p.x,p.y,5,0,TAU);c.fill();c.fillCol="rgba(255,255,255,.6)";c.beginPath();c.arc(p.x - 1.5f,p.y - 1.5f,1.6f,0,TAU);c.fill();}
foreach(var p in E.threads){if(!jt(inView(p.x,p.y,10))){continue;}var mine=G.role == 'k';c.strokeCol="rgba(159,232,255," + ((jt(mine) ? 0.55f : 0.07f)) + ")";c.lineWidth=(jt(mine) ? 1.2f : 0.8f);c.beginPath();c.moveTo(p.x0,p.y0);c.lineTo(p.x,p.y);c.stroke();if((!jt(mine) && random() < 0.3f)){c.fillCol="rgba(220,240,255,.35)";c.fillRect(p.x,p.y,1.5f,1.5f);}}
float fakeK(Ent d)=>new JO{{"ch",d.by.ch},{"face",d.face},{"moving",d.moving != false},{"swing",0},{"v38",new JO{}}};
foreach(var d in E.decoys){if(!jt(inView(d.x,d.y,30))){continue;}var vis=jor(G.role == 'k',jand(G.vis,canView(G.vis,d.x,d.y)));if(!jt(vis)){continue;}c.save();c.translate(d.x,d.y);drawJesterTop(c,fakeK(d),t,(G.role == 'k' ? 0.45f : 1));c.restore();}
foreach(var g in E.ghosts){if(!jt(inView(g.x,g.y,30))){continue;}var vis=jor(G.role == 'k',jand(G.vis,canView(G.vis,g.x,g.y)));if(!jt(vis)){continue;}c.save();c.translate(g.x,g.y);drawEchoTop(c,fakeK(g),t,0.45f + 0.15f * Mathf.Sin(t * 5));c.restore();}
if((G.role == 's' && jt(you))){foreach(var sl in E.sils){if(sl.@for != you){continue;}var a=Mathf.Sin((float)(PI * sl.t) / sl.life);c.save();c.translate(sl.x,sl.y);c.globalAlpha=0.75f * a;c.rotate(sl.face);c.fillCol="#08060a";c.beginPath();c.ellipse(-2,0,12,14,0,0,TAU);c.fill();c.beginPath();c.arc(5,0,7,0,TAU);c.fill();c.beginPath();c.moveTo(1,-4);c.quadraticCurveTo(-6,-16,-2,-19);c.lineTo(3,-3);c.fill();c.beginPath();c.moveTo(1,4);c.quadraticCurveTo(-6,16,-2,19);c.lineTo(3,3);c.fill();glowDot(c,9,-2.5f,1,"#ffd890",a);glowDot(c,9,2.5f,1,"#ffd890",a);c.restore();}foreach(var d in E.fdrops){if(!jt(inView(d.x,d.y,10))){continue;}var a=Mathf.Max(0,1 - (float)d.t / d.life);c.fillCol="rgba(150,10,20," + 0.85f * a + ")";c.beginPath();c.ellipse(d.x,d.y,3.5f,2.4f,d.x,0,TAU);c.fill();}}
foreach(var g in G.gens){if(((!jt(g.fake) || !jt(g.fakeKnown)) || !jt(inView(g.x,g.y,30)))){continue;}c.fillCol="#e0b040";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("☺",g.x + 12,g.y - 14);}
if(G.role == 'k'){foreach(var g in G.gens){if((((!jt(g.fake) || jt(g.fakeKnown)) || !jt(inView(g.x,g.y,30))) || !jt(isJester(G.you)))){continue;}c.fillCol="rgba(224,176,64,.7)";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("подделка",g.x,g.y - 18);}}
        }
        // [zc_v38c_art.js] patch 8
        public static void drawV32Above__8(Cv c, float t, float V, float inView)
        {
drawV32Above__7(c,t,V,inView);
try{if(jt(G)){drawV38Above(c,t,V,inView);}}catch(System.Exception e){console.error(e);}
        }
        // [zc_v38c_art.js]
        public static void drawV38HUD__0(float V)
        {
if(!jt(G.v38)){return;}
var c=ctx;var Y=G.you;
c.textAlign="center";
if(((G.role == 's' && jt(Y)) && Y.state == "normal")){var st="";if(jt(Y.v38pup)){st="Ты кукла Эхо… нити тянут тебя (" + jfixed(Y.v38pup.t,1) + " с)";}else {if(Y.v38sleep > 0){st="Ты спишь… " + jfixed(Y.v38sleep,1) + " с";}else {if(Y.v38stun > 0){st=((Y.v38stunWhy == "box" ? "Сюрприз! Оглушён " : (Y.v38stunWhy == "bash" ? "Сбит щитом " : "Испуг "))) + jfixed(Y.v38stun,1) + " с";}else {if(jt(Y.v38onIce)){st="Лёд! Резко не повернуть";}}}}if(jt(st)){c.font="bold 12px sans-serif";c.fillCol="rgba(0,0,0,.55)";var w=c.measureText(st) + 16;c.fillRect(W / 2f - w / 2f,H - 96,w,20);c.fillCol="#bfe8ff";c.fillText(st,W / 2f,H - 82);}}
if(((G.role == 'k' && jt(Y)) && jt(isJester(Y)))){foreach(var b in jsBoxes(Y)){edgeMark(b.x,b.y,(b.pop > 0 ? "#ffd040" : "#8a5aaa"),(c)=>{c.fillCol="#5a2a7a";c.fillRect(-5,-4,10,8);});}}
        }
        // [zc_v38c_art.js] patch 5
        public static void drawV32HUD__5(float V)
        {
drawV32HUD__4(V);
try{if(jt(G)){drawV38HUD(V);}}catch(System.Exception e){console.error(e);}
        }
        // [zc_v38c_art.js] patch 1
        public static void introBG__1(Cv c, float w, float h, float th, float t, float turned)
        {
if(th == "circus"){c.fillCol="#120814";c.fillRect(0,0,w,h);for(int i=0;i < 12;i++){c.fillCol=(jt(i % 2) ? "#3a1040" : "#140a18");c.beginPath();c.moveTo(w / 2f,-h * 0.2f);c.lineTo(w * (i / 12f),h);c.lineTo(w * ((i + 1) / 12f),h);c.fill();}var sp=c.createRadialGradient(w / 2f,h * 0.55f,10,w / 2f,h * 0.55f,h * 0.6f);sp.addColorStop(0,"rgba(255,220,140," + ((jt(turned) ? 0.35f : 0.12f)) + ")");sp.addColorStop(1,"rgba(0,0,0,0)");c.fillCol=sp;c.fillRect(0,0,w,h);for(int i=0;i < 3;i++){var a=t * 3 + i * 2.1f;c.fillCol=(new string[]{"#e04040","#40a0e0","#e0c040"})[i];c.beginPath();c.arc(w / 2f + Mathf.Cos(a) * w * 0.25f,h * 0.3f + Mathf.Sin(a) * h * 0.12f,h * 0.025f,0,TAU);c.fill();}return;}
if(th == "strings"){c.fillCol="#06070c";c.fillRect(0,0,w,h);c.strokeCol="rgba(159,232,255,.18)";c.lineWidth=1;for(int i=0;i < 24;i++){var x=i / 24f * w;c.beginPath();c.moveTo(x,0);c.quadraticCurveTo(x + Mathf.Sin(t + i) * 30,h * 0.5f,x + Mathf.Sin(t * 0.7f + i) * 20,h);c.stroke();}if(jt(turned)){c.fillCol="rgba(159,232,255,.06)";c.fillRect(0,0,w,h);}return;}
{introBG__0(c,w,h,th,t,turned);return;}
        }
        // [zc_v38c_art.js] patch 8
        public static void renderColl__8()
        {
renderColl__7();
if(collSide != "k"){return;}
var list=KILLERS.WhereL((c)=>chVisible(c.id));
var cards=(S_("collGrid")).querySelectorAll(".card");
jeach(list,(ch,i)=>{var d=cards[i];if(!jt(d)){return;}var l=d.querySelector(".lock");if((!jt(l) || jt(S.unl.k.Contains(ch.id)))){return;}if(ch.id == "echo"){l.textContent="🎫 С3 · ур. 25";}});
var sel=list.Find1((x)=>x.id == collSel);
var det=S_("collDet");
if((!jt(sel) || !jt(det))){return;}
var dp=S_("detPass");
if((jt(dp) && sel.id == "echo")){dp.textContent="Бесплатная награда пропуска Сезон 3, ур. 25";}
        }
        public static void __init_zc_v38c_art_js()
        {
            try{SVG.jbox="<svg viewBox=\"0 0 24 24\"><rect x=\"4\" y=\"11\" width=\"16\" height=\"10\" fill=\"#6a3a8a\" stroke=\"#e0b040\"/><path d=\"M4 11l8-3 8 3\" fill=\"#8a4aaa\" stroke=\"#e0b040\"/><path d=\"M12 8c0-3 2-5 2-5\" stroke=\"#ccc\" fill=\"none\" stroke-width=\"1.5\" stroke-dasharray=\"1.5 1\"/><circle cx=\"14\" cy=\"3\" r=\"2\" fill=\"#ffd890\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.jtp="<svg viewBox=\"0 0 24 24\"><rect x=\"3\" y=\"12\" width=\"9\" height=\"8\" fill=\"#6a3a8a\" stroke=\"#e0b040\"/><path d=\"M14 8a5 5 0 1 1 0 8\" fill=\"none\" stroke=\"#e0b040\" stroke-width=\"2\"/><path d=\"M13 5l2 3-3 1\" fill=\"none\" stroke=\"#e0b040\" stroke-width=\"2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.juggle="<svg viewBox=\"0 0 24 24\"><circle cx=\"5\" cy=\"9\" r=\"3\" fill=\"#e04040\"/><circle cx=\"12\" cy=\"5\" r=\"3\" fill=\"#40a0e0\"/><circle cx=\"19\" cy=\"9\" r=\"3\" fill=\"#e0c040\"/><path d=\"M5 20q7-8 14 0\" stroke=\"#ccc\" fill=\"none\" stroke-dasharray=\"2 2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.joke="<svg viewBox=\"0 0 24 24\"><path d=\"M4 6q4-4 8 0q4-4 8 0l-2 6h-12z\" fill=\"#6a3a8a\" stroke=\"#e0b040\"/><circle cx=\"4\" cy=\"6\" r=\"1.6\" fill=\"#e0b040\"/><circle cx=\"20\" cy=\"6\" r=\"1.6\" fill=\"#e0b040\"/><ellipse cx=\"12\" cy=\"16\" rx=\"6\" ry=\"6\" fill=\"#a08050\"/><path d=\"M8 15q2-2 3 0M13 15q2-2 3 0\" stroke=\"#111\" fill=\"none\"/><path d=\"M9 19q3 2 6 0\" stroke=\"#111\" fill=\"none\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.threads="<svg viewBox=\"0 0 24 24\"><path d=\"M3 4q8 6 9 18M8 3q4 8 4 19M14 3q-2 9 -2 19M20 4q-8 6 -8 18\" stroke=\"#9fe8ff\" fill=\"none\" stroke-width=\"1.2\"/><circle cx=\"12\" cy=\"21\" r=\"2\" fill=\"#c8ccd8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.ghost="<svg viewBox=\"0 0 24 24\"><path d=\"M6 21V10a6 6 0 0 1 12 0v11l-2-2-2 2-2-2-2 2-2-2z\" fill=\"rgba(200,220,255,.5)\" stroke=\"#9fe8ff\"/><circle cx=\"10\" cy=\"10\" r=\"1.3\" fill=\"#9fe8ff\"/><circle cx=\"14\" cy=\"10\" r=\"1.3\" fill=\"#9fe8ff\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.mbox2="<svg viewBox=\"0 0 24 24\"><rect x=\"4\" y=\"11\" width=\"16\" height=\"9\" fill=\"#3a2a3a\" stroke=\"#c8ccd8\"/><path d=\"M4 11l3-4h10l3 4\" fill=\"#5a4a5a\" stroke=\"#c8ccd8\"/><path d=\"M20 14h3M22 12v4\" stroke=\"#c8ccd8\"/><text x=\"9\" y=\"7\" font-size=\"7\" fill=\"#9fe8ff\">♪</text></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.lock38="<svg viewBox=\"0 0 24 24\"><rect x=\"5\" y=\"11\" width=\"14\" height=\"10\" rx=\"2\" fill=\"#555\"/><path d=\"M8 11V8a4 4 0 0 1 8 0v3\" stroke=\"#888\" fill=\"none\" stroke-width=\"2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.kj=new O_kj{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","jbox","Фокус"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","juggle","Мячи"},b6=new List<string>{"pow3","joke","Шутка"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.ke8=new O_ke8{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","threads","Нити"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","ghost","Отголосок"},b6=new List<string>{"pow3","mbox2","Шкатулка"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(INTRO,new JO{{"jester",new string[]{"circus","«Представление начинается!»"}},{"echo",new string[]{"strings","«Я всё ещё здесь…»"}}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(M50_TITLES,new JO{{"jester","Последний номер"},{"echo","Тот, кто помнит"}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{foreach(var id in new string[]{"jester","echo"}){TITLES[(int)("m50_" + id)]=M50_TITLES[id];}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
