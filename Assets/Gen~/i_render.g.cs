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
        // [i_render.js]
        public static El cv=S_("cv");
        // [i_render.js]
        public static Cv ctx=cv.getContext("2d");
        // [i_render.js]
        public static float H=0;
        // [i_render.js]
        public static float DPR=1;
        // [i_render.js]
        public static float VS=1;
        // [i_render.js]
        public static object mapCv=null;
        // [i_render.js]
        public static float mapScale=1;
        // [i_render.js]
        public static float dk=document.createElement("canvas");
        // [i_render.js]
        public static Cv dctx=dk.getContext("2d");
        // [i_render.js]
        public static float DKS=0.5f;
        // [i_render.js]
        public static El grainCv=document.createElement("canvas");
        // [i_render.js]
        public static Ent viewEnt()
        {
if(G.role == 'k'){return G.you;}
var y=G.you;
if((y.state == "dead" || y.state == "escaped")){return jor(G.spect,y);}
return y;
        }
        // [i_render.js]
        public static O_viewParams_r viewParams__0(Ent e)
        {
if(e.kind == 'k'){if(jt(kBlind(e))){return new O_viewParams_r{near=58,len=92,half=0.55f};}if(e.count > 0){return new O_viewParams_r{near=30,len=40,half=0.3f};}return new O_viewParams_r{near=200,len=370,half=0.62f};}
var ch=e.ch;
var len=255 * ch.light;var half=(ch.id == "pavel" ? 0.62f : 0.5f);float near=74;
if(G.outage > 0){len*=0.55f;near*=0.75f;}
if(e.state == "hidden"){len=120;half=0.4f;near=46;}
if((e.state == "downed" || e.state == "carried")){len=110;near=60;}
if(e.state == "stage"){len=150;near=90;}
return new O_viewParams_r{near=near,len=len,half=half};
        }
        // [i_render.js]
        public static float computeVision(O_sils_e e, float mark, float nCone, float nCirc)
        {
var p=viewParams(e);
var v=new O_v{x=e.x,y=e.y,face=e.face,near=p.near,len=p.len,half=p.half,cone=new List<float>{},circ=new List<float>{}};
for(int i=0;i <= nCone;i++){var a=e.face - p.half + (float)(2 * p.half * i) / nCone;var d=castRay(e.x,e.y,a,p.len,mark);v.cone.Add(e.x + Mathf.Cos(a) * d,e.y + Mathf.Sin(a) * d);}
for(int i=0;i < nCirc;i++){var a=(float)i / nCirc * TAU;var d=castRay(e.x,e.y,a,p.near,mark);v.circ.Add(e.x + Mathf.Cos(a) * d,e.y + Mathf.Sin(a) * d);}
return v;
        }
        // [i_render.js]
        public static bool canView(O_v v, float x, float y)
        {
var d=dxy(v.x,v.y,x,y);
if(d > 520){return false;}
if(d < v.near){return los(v.x,v.y,x,y);}
var inCone=(d < v.len && Mathf.Abs(angDiff(v.face,Mathf.Atan2(y - v.y,x - v.x))) < v.half + 0.06f);
if(((!jt(inCone) && !(litAt(x,y,G) > 0.22f)) && !jt(crossLit(x,y)))){return false;}
return los(v.x,v.y,x,y);
        }
        // [i_render.js]
        public static void polyPath(Cv c, float pts, float ox, float oy)
        {
c.beginPath();
c.moveTo(ox,oy);
for(int i=0;i < jlen(pts);i+=2){c.lineTo(pts[i],pts[(int)(i + 1)]);}
c.closePath();
        }
        // [i_render.js]
        public static Grad radial(Cv c, float x, float y, float r, float a)
        {
var g=c.createRadialGradient(x,y,0,x,y,r);
g.addColorStop(0,"rgba(0,0,0," + a + ")");
g.addColorStop(0.55f,"rgba(0,0,0," + a * 0.75f + ")");
g.addColorStop(1,"rgba(0,0,0,0)");
return g;
        }
        // [i_render.js]
        public static void renderGame__0(float dt)
        {
var V=viewEnt();
G.cam.x+=(V.x - G.cam.x) * Mathf.Min(1,dt * 8);
G.cam.y+=(V.y - G.cam.y) * Mathf.Min(1,dt * 8);
if((Mathf.Abs(V.x - G.cam.x) > 400 || Mathf.Abs(V.y - G.cam.y) > 400)){G.cam.x=V.x;G.cam.y=V.y;}
float shx=0;float shy=0;
if((G.shake > 0 && jt(S.set.shake))){shx=rnd(-1,1) * G.shake * 9;shy=rnd(-1,1) * G.shake * 9;}
var cx=G.cam.x + (float)shx / VS;var cy=G.cam.y + (float)shy / VS;
var vw=(float)W / VS;var vh=(float)H / VS;var x0=cx - vw / 2f;var y0=cy - vh / 2f;
var markOK=(G.role == 'k' || V == G.you);
var vis=computeVision(V,(jt(markOK) ? G.explored : null),48,40);
G.vis=vis;
var t=G.t;
ctx.setTransform(1,0,0,1,0,0);
ctx.fillCol="#000";
ctx.fillRect(0,0,cv.width,cv.height);
var sc=VS * DPR;
ctx.setTransform(sc,0,0,sc,cv.width / 2f - cx * sc,cv.height / 2f - cy * sc);
var sx0=clamp(x0,0,MW * TS);var sy0=clamp(y0,0,MH * TS);var sx1=clamp(x0 + vw,0,MW * TS);var sy1=clamp(y0 + vh,0,MH * TS);
if((sx1 > sx0 && sy1 > sy0)){ctx.drawImage(mapCv,sx0 * mapScale,sy0 * mapScale,(sx1 - sx0) * mapScale,(sy1 - sy0) * mapScale,sx0,sy0,sx1 - sx0,sy1 - sy0);}
bool inView(float x,float y,float m)=>(((x > x0 - m && x < x0 + vw + m) && y > y0 - m) && y < y0 + vh + m);
foreach(var d in DOORLIST){var px=d.x * TS;var py=d.y * TS;if(!jt(inView(px,py,40))){continue;}drawDoor(ctx,d,px,py);}
foreach(var g in G.gates){if(!jt(inView(g.x,g.y,80))){continue;}drawGate(ctx,g,t);}
foreach(var (x,y) in STAGE_SLOTS){}
foreach(var g in G.gens){if(!jt(inView(g.x,g.y,40))){continue;}drawGen(ctx,g,t,dist(V,g) < 140);}
foreach(var h in G.hides){if((h.shake > 0 && jt(inView(h.x,h.y,30)))){if(h.type == "locker"){ctx.fillCol="#050405";ctx.fillRect(h.tx * TS,h.ty * TS,TS,TS);drawLocker(ctx,h.tx * TS,h.ty * TS,1);}else {ctx.fillCol="rgba(200,200,200,.5)";for(int i=0;i < 3;i++){ctx.fillRect(h.x + rnd(-16,16),h.y + rnd(-16,16),2,2);}}}}
foreach(var it in G.items){if(!jt(inView(it.x,it.y,30))){continue;}var b=Mathf.Sin(t * 3 + it.x) * 2;ctx.fillCol="rgba(255,230,150,.18)";ctx.beginPath();ctx.arc(it.x,it.y,13,0,TAU);ctx.fill();drawItemIcon(ctx,it.type,it.x,it.y + b,15);}
if(jt(G.notes)){foreach(var n in G.notes){if(!jt(inView(n.x,n.y,30))){continue;}var b=Mathf.Sin(t * 2.4f + n.x) * 1.5f;var gl=0.22f + Mathf.Sin(t * 4 + n.y) * 0.08f;ctx.fillCol="rgba(180,230,255," + jfixed(gl,3) + ")";ctx.beginPath();ctx.arc(n.x,n.y,14,0,TAU);ctx.fill();ctx.save();ctx.translate(n.x,n.y + b);ctx.rotate(-0.18f);ctx.fillCol="#e8e0c8";ctx.fillRect(-7,-9,14,18);ctx.fillCol="#d0c6a8";ctx.fillRect(3,-9,4,4);ctx.fillCol="#6a604c";for(int k=-5;k <= 5;k+=3){ctx.fillRect(-5,k,9,1);}ctx.restore();}}
if(jt(G.ev)){foreach(var pk in G.pumpkins){if(!jt(inView(pk.x,pk.y,30))){continue;}drawPumpkinPickup(ctx,pk,t);}}
foreach(var tp in G.traps){if(!jt(inView(tp.x,tp.y,30))){continue;}ctx.strokeCol="#888";ctx.lineWidth=2;ctx.beginPath();ctx.arc(tp.x,tp.y,9,0,TAU);ctx.stroke();ctx.fillCol="#bbb";for(int i=0;i < 8;i++){var a=i / 8f * TAU;ctx.fillRect(tp.x + Mathf.Cos(a) * 9 - 1,tp.y + Mathf.Sin(a) * 9 - 1,2,2);}ctx.fillCol="#e33";ctx.beginPath();ctx.arc(tp.x,tp.y,3,0,TAU);ctx.fill();}
drawV31World(ctx,t,inView,V);
foreach(var d in G.decoys){var f=Mathf.Min(1,(float)d.t / 0.6f);var x=lerp(d.x0,d.x,f);var y=lerp(d.y0,d.y,f) - Mathf.Sin(f * PI) * 24;drawItemIcon(ctx,"decoy",x,y,12);}
var ents=new List<object>();
foreach(var s in G.surv){if((((((s.state == "dead" || s.state == "escaped") || s.state == "hidden") || s.state == "vent") || s.state == "carried") || s.state == "tent")){continue;}if(!jt(inView(s.x,s.y,40))){continue;}var show=jor(s == V,canView(vis,s.x,s.y));if((G.role == 'k' && s.invis > 0)){show=false;}if(jt(show)){ents.Add(s);}}
var kA=new O_kA{};
var kShown=new List<object>();
foreach(var k in G.killers){if((jt(k.gone) || (jt(k.v40soul) && k != V))){continue;}var kShow=false;float kAlpha=1;if((jt(inView(k.x,k.y,60)) && k.channel <= 0.05f)){kShow=jor(jor(V == k,canView(vis,k.x,k.y)),((G.role == 'k' && jt(k.half)) && k.partner == V));if(((jt(kShow) && V != k) && k.unseen > 0)){var dd=dist(V,k);if(dd > 95){if(jt(litByFlashlight(k))){kAlpha=0.4f;}else {kShow=false;}}}}if(k == G.killer){G.kShowDbg=kShow;G.kAlphaDbg=kAlpha;}if(jt(kShow)){ents.Add(k);kShown.Add(k);kA[(int)(G.killers.IndexOf(k))]=kAlpha;}}
var k=G.killer;
ents.SortJ((a,b)=>a.y - b.y);
foreach(var e in ents){if(e.kind == 's'){if(e.state == "stage"){ctx.strokeCol="#d4a52a";ctx.lineWidth=2;ctx.strokeRect(e.x - 16,e.y - 16,32,32);}if(e.invis > 0){ctx.globalAlpha=0.4f;}drawSurvTop(ctx,e,t);ctx.globalAlpha=1;if(e.state == "stage"){ctx.strokeCol="#d4a52a";ctx.lineWidth=2;for(int i=-12;i <= 12;i+=6){ctx.beginPath();ctx.moveTo(e.x + i,e.y - 16);ctx.lineTo(e.x + i,e.y + 16);ctx.stroke();}}if((e.cocoon > 0 || jt(e.webbed))){drawCocoon(ctx,e,t);}if(e.trapped > 0){ctx.strokeCol="#bbb";ctx.lineWidth=2;ctx.beginPath();ctx.arc(e.x,e.y + 4,10,0,TAU);ctx.stroke();}}else {var ka=kA[(int)(G.killers.IndexOf(e))];if(ka < 1){ctx.globalAlpha=ka;}drawKillTop(ctx,e,t);ctx.globalAlpha=1;if((e == V && e.unseen > 0)){ctx.strokeCol="rgba(168,216,255,.5)";ctx.setLineDash(new float[]{4,4});ctx.lineWidth=1.5f;ctx.beginPath();ctx.arc(e.x,e.y,24,0,TAU);ctx.stroke();ctx.setLineDash(new List<object>());}if((((G.role == 'k' && e != V) && jt(e.half)) && e.partner == V)){ctx.fillCol="#ffcf4a";ctx.font="bold 9px sans-serif";ctx.textAlign="center";ctx.fillText((e.half == "cat" ? "КОШКА" : "ПЁС"),e.x,e.y - 24);}}}
drawFx(ctx,t);
G.notesNear=0;
renderDark(V,vis,cx,cy,x0,y0,vw,vh);
ctx.setTransform(1,0,0,1,0,0);
ctx.globalAlpha=1;
ctx.drawImage(dk,0,0,cv.width,cv.height);
ctx.setTransform(sc,0,0,sc,cv.width / 2f - cx * sc,cv.height / 2f - cy * sc);
ctx.globalCompositeOperation="lighter";
foreach(var l in LAMPS){if(((l.cur < 0.05f || !jt(inView(l.x,l.y,l.r))) || jt(lampHidden(l,V)))){continue;}var g=ctx.createRadialGradient(l.x,l.y,0,l.x,l.y,l.r * 0.8f);g.addColorStop(0,hexA(l.col,0.10f * l.cur));g.addColorStop(1,"rgba(0,0,0,0)");ctx.fillCol=g;ctx.beginPath();ctx.arc(l.x,l.y,l.r * 0.8f,0,TAU);ctx.fill();}
crossTint(ctx,inView);
if(V.kind == 's'){var g=ctx.createRadialGradient(V.x,V.y,10,V.x,V.y,vis.len);g.addColorStop(0,"rgba(255,230,170,.10)");g.addColorStop(1,"rgba(0,0,0,0)");ctx.fillCol=g;polyPath(ctx,vis.cone,V.x,V.y);ctx.fill();}
ctx.globalCompositeOperation="source-over";
if(V.kind == 's'){foreach(var k in G.killers){if(((jt(k.gone) || jt(k.v40soul)) || jt(k.v40dive))){continue;}if(((((((((!jt(kShown.Contains(k)) && k.channel <= 0) && dist(V,k) < 560) && jt(los(V.x,V.y,k.x,k.y))) && (k.unseen <= 0 || Mathf.Sin(t * 1.7f + k.x * 0.01f) > 0.82f)) && !((k.half == "cat" && !(k.mergeT > 0)))) && !(k.count > 0)) && !(k.mimicT > 0)) && !(k.mimCast > 0))){var px=-Mathf.Sin(k.face) * 4.5f;var py=Mathf.Cos(k.face) * 4.5f;var ex=k.x + Mathf.Cos(k.face) * 9;var ey=k.y + Mathf.Sin(k.face) * 9;var a=0.55f + 0.45f * Mathf.Sin(t * 2.3f);glowDot(ctx,ex + px,ey + py,2.2f,k.ch.eye,a);glowDot(ctx,ex - px,ey - py,2.2f,k.ch.eye,a);}if(G.revealKiller > 0){aura(ctx,k.x,k.y,18,"#ff3040",t);}}foreach(var s in G.surv){if(((s == V || s.state == "dead") || s.state == "escaped")){continue;}if(((s.state == "downed" || s.state == "stage") || s.state == "carried")){aura(ctx,s.x,s.y,12,"#ffd23a",t);}else {if(((!jt(ents.Contains(s)) && s.state != "hidden") && s.state != "vent")){ctx.fillCol="rgba(120,220,255,.35)";ctx.beginPath();ctx.arc(s.x,s.y,4,0,TAU);ctx.fill();}}}if(jt(G.notes)){foreach(var n in G.notes){var dd=dxy(V.x,V.y,n.x,n.y);if((dd > 620 || !jt(inView(n.x,n.y,30)))){continue;}var a=(0.35f + 0.25f * Mathf.Sin(t * 3 + n.x)) * clamp(1.25f - dd / 620f,0.25f,1);var g=ctx.createRadialGradient(n.x,n.y,0,n.x,n.y,26);g.addColorStop(0,"rgba(170,225,255," + jfixed(a * 0.55f,3) + ")");g.addColorStop(1,"rgba(0,0,0,0)");ctx.fillCol=g;ctx.beginPath();ctx.arc(n.x,n.y,26,0,TAU);ctx.fill();ctx.globalAlpha=a * 0.8f;ctx.save();ctx.translate(n.x,n.y + Mathf.Sin(t * 2.4f + n.x) * 1.5f);ctx.rotate(-0.18f);ctx.fillCol="#e8e0c8";ctx.fillRect(-6,-8,12,16);ctx.restore();ctx.globalAlpha=1;}}if(jt(G.ev)){foreach(var pk in G.pumpkins){var dd=dxy(V.x,V.y,pk.x,pk.y);if((dd > 560 || !jt(inView(pk.x,pk.y,30)))){continue;}var a=(0.45f + 0.2f * Mathf.Sin(t * 5 + pk.ph * 3)) * clamp(1.2f - dd / 560f,0.2f,1);var g=ctx.createRadialGradient(pk.x,pk.y,0,pk.x,pk.y,(jt(pk.big) ? 30 : 22));g.addColorStop(0,"rgba(255,160,40," + jfixed(a * 0.6f,3) + ")");g.addColorStop(1,"rgba(0,0,0,0)");ctx.fillCol=g;ctx.beginPath();ctx.arc(pk.x,pk.y,(jt(pk.big) ? 30 : 22),0,TAU);ctx.fill();ctx.fillCol="rgba(255,200,80," + jfixed(a * 1.2f,3) + ")";ctx.fillRect(pk.x - 4,pk.y - 2,2,2);ctx.fillRect(pk.x + 2,pk.y - 2,2,2);ctx.fillRect(pk.x - 3,pk.y + 3,6,1.5f);}}}else {foreach(var sc2 in G.scratches){if(!jt(inView(sc2.x,sc2.y,20))){continue;}var a=1 - sc2.t / 7f;ctx.strokeCol="rgba(255,40,60," + a * 0.75f + ")";ctx.lineWidth=1.6f;ctx.save();ctx.translate(sc2.x,sc2.y);ctx.rotate(sc2.a);ctx.beginPath();for(int i=-1;i <= 1;i++){ctx.moveTo(-5,i * 3);ctx.lineTo(5,i * 3 + 1.5f);}ctx.stroke();ctx.restore();}foreach(var s in G.surv){if((((s.state == "dead" || s.state == "escaped") || s.state == "hidden") || s.state == "vent")){continue;}if(((((G.revealSurv > 0 && s.invis <= 0) || s.revealT > 0) || s.state == "stage") || s.state == "downed")){aura(ctx,s.x,s.y,12,(s.state == "stage" ? "#ffd23a" : "#ff3a5a"),t);}}var deaf=kDeaf(V);var blind=kBlind(V);if(jt(blind)){drawFootPings(ctx,V,t);}if(!jt(deaf)){foreach(var n in G.noises){if((n.t > 1.6f || n.kind == "walk")){continue;}if(dxy(V.x,V.y,n.x,n.y) > ((jt(blind) ? n.r * 1.6f + 300 : n.r + 120))){continue;}var f=(float)n.t / 1.6f;ctx.strokeCol="rgba(255,60,60," + (1 - f) + ")";ctx.lineWidth=3;ctx.beginPath();ctx.arc(n.x,n.y,10 + f * 40,0,TAU);ctx.stroke();ctx.fillCol="rgba(255,80,80," + (1 - f) + ")";ctx.font="bold 16px sans-serif";ctx.textAlign="center";ctx.fillText("!",n.x,n.y + 6);}}}
drawV31Above(ctx,t,V,inView);
drawV32Above(ctx,t,V,inView);
var Y=G.you;
if((Y.kind == 's' && jt(Y.chan))){progRing(ctx,Y.x,Y.y - 26,(float)Y.chan.t / Y.chan.dur,(Y.chan.type == "pray" ? "#ffe9a8" : "#bfe8ff"));}
if((Y.kind == 's' && jt(Y.act))){var a=Y.act;var f=(a.type == "gate" ? a.o.prog : (float)a.t / a.dur);progRing(ctx,Y.x,Y.y - 26,f,"#7fe0ff");}
if((Y.kind == 'k' && jt(Y.search))){progRing(ctx,Y.x,Y.y - 30,1 - (float)Y.search.t / 0.9f,"#ff5a6a");}
if((Y.kind == 'k' && Y.channel > 0)){progRing(ctx,Y.x,Y.y - 30,1 - (float)Y.channel / (jor(Y.channelMax,1.1f)),(Y.ch.id == "springtrap" ? "#d8d27a" : "#c8ff4a"));}
if((Y.kind == 'k' && Y.count > 0)){progRing(ctx,Y.x,Y.y - 30,1 - Y.count / 5f,"#bfe8ff");}
foreach(var s in G.surv){if((s.state == "downed" && jt(inView(s.x,s.y,20)))){progRing(ctx,s.x,s.y - 22,s.bleed / 45f,"#ff8a3a");}if((s.state == "stage" && jt(inView(s.x,s.y,20)))){progRing(ctx,s.x,s.y - 24,(float)s.stageT / (jor(s.stageMax,(jt(G.duo) ? 50 : 40))),"#ff3a4a");}if((s.state == "carried" && s == G.you)){progRing(ctx,s.x,s.y - 34,s.wiggle,"#7fe0ff");}}
ctx.setTransform(DPR,0,0,DPR,0,0);
edgeMarkers(V,cx,cy,vw,vh);
if(G.role == 'k'){ctx.fillCol="rgba(120,0,20,.13)";ctx.fillRect(0,0,W,H);}
var inj=(V.kind == 's' && V.hp == 1);
var vg=ctx.createRadialGradient(W / 2f,H / 2f,H * 0.35f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.72f);
vg.addColorStop(0,"rgba(0,0,0,0)");
vg.addColorStop(1,(jt(inj) ? "rgba(70,0,0,.75)" : "rgba(0,0,0,.7)"));
ctx.fillCol=vg;
ctx.fillRect(0,0,W,H);
if((G.beat > 0 && V.kind == 's')){var f=G.beat * 0.35f;var g=ctx.createRadialGradient(W / 2f,H / 2f,H * 0.3f,W / 2f,H / 2f,Mathf.Max(W,H) * 0.7f);g.addColorStop(0,"rgba(0,0,0,0)");g.addColorStop(1,"rgba(200,0,20," + f + ")");ctx.fillCol=g;ctx.fillRect(0,0,W,H);}
if((V.kind == 's' && V.state == "hidden")){drawHideOverlay(V);}
if((V.kind == 's' && ((V.state == "downed" || V.state == "stage") || V.state == "carried"))){ctx.fillCol="rgba(90,0,0,.25)";ctx.fillRect(0,0,W,H);}
if(G.redFlash > 0){ctx.fillCol="rgba(255,0,0," + G.redFlash * 0.4f + ")";ctx.fillRect(0,0,W,H);}
if(G.flash > 0){ctx.fillCol="rgba(255,255,255," + G.flash * 0.7f + ")";ctx.fillRect(0,0,W,H);}
if((G.outage > 0 && random() < 0.06f)){ctx.fillCol="rgba(0,0,0,.5)";ctx.fillRect(0,0,W,H);}
ctx.globalAlpha=0.06f;
var gx=-(rnd(0,160));var gy=-(rnd(0,160));
for(var y=gy;y < H;y+=160){for(var x=gx;x < W;x+=160){ctx.drawImage(grainCv,x,y);}}
ctx.globalAlpha=1;
drawHUD(V);
drawV31HUD(V);
drawV32HUD(V);
if(jt(G.jump)){drawJump(G.jump);}
        }
        // [i_render.js]
        public static void aura(Cv c, float x, float y, float r, string col, float t)
        {
c.save();
c.globalAlpha=0.6f + 0.3f * Mathf.Sin(t * 6);
c.strokeCol=col;
c.lineWidth=2.5f;
c.shadowColor=col;
c.shadowBlur=10;
c.beginPath();
c.arc(x,y,r,0,TAU);
c.stroke();
c.fillCol=hexA(col,0.25f);
c.fill();
c.restore();
        }
        // [i_render.js]
        public static void progRing(Cv c, float x, float y, float f, string col)
        {
c.fillCol="rgba(0,0,0,.6)";
c.beginPath();
c.arc(x,y,9,0,TAU);
c.fill();
c.strokeCol=col;
c.lineWidth=3;
c.beginPath();
c.arc(x,y,7,-PI / 2f,-PI / 2f + TAU * clamp(f,0,1));
c.stroke();
        }
        // [i_render.js]
        public static void renderDark__0(O_cam V, O_v vis, float cx, float cy, float x0, float y0, float vw, float vh)
        {
var c=dctx;var s=VS * DKS;
c.setTransform(1,0,0,1,0,0);
c.globalCompositeOperation="source-over";
var br=S.set.bright;
var @base=clamp(0.975f - (br - 1) * 0.16f,0.82f,0.995f);
c.fillCol=(G.role == 'k' ? "rgba(8,0,3," + @base + ")" : "rgba(0,0,0," + @base + ")");
c.fillRect(0,0,dk.width,dk.height);
c.globalCompositeOperation="destination-out";
c.setTransform(s,0,0,s,dk.width / 2f - cx * s,dk.height / 2f - cy * s);
c.fillCol="rgba(0,0,0," + (0.10f + 0.06f * br) + ")";
var tx0=Mathf.Max(0,Mathf.Floor((float)x0 / TS));var ty0=Mathf.Max(0,Mathf.Floor((float)y0 / TS));var tx1=Mathf.Min(MW - 1,Mathf.Floor(((float)(x0 + vw)) / TS));var ty1=Mathf.Min(MH - 1,Mathf.Floor(((float)(y0 + vh)) / TS));
for(var y=ty0;y <= ty1;y++){for(var x=tx0;x <= tx1;x++){if(jt(G.explored[(int)(I(x,y))])){c.fillRect(x * TS,y * TS,TS,TS);}}}
foreach(var l in LAMPS){if(l.cur < 0.03f){continue;}if((((l.x + l.r < x0 || l.x - l.r > x0 + vw) || l.y + l.r < y0) || l.y - l.r > y0 + vh)){continue;}c.fillCol=radial(c,l.x,l.y,l.r,Mathf.Min(1,l.cur * br * 0.78f));c.beginPath();c.moveTo(l.pts[0],l.pts[1]);for(int i=2;i < jlen(l.pts);i+=2){c.lineTo(l.pts[i],l.pts[(int)(i + 1)]);}c.closePath();c.fill();}
crossDarkLight(c,br);
if(G.outage <= 0){foreach(var g in STATIC_GLOW){c.fillCol=radial(c,g.x,g.y,g.r,g.i * (0.8f + 0.2f * Mathf.Sin(G.t * 7 + g.x)));c.beginPath();c.arc(g.x,g.y,g.r,0,TAU);c.fill();}}
foreach(var g in G.gens){if(jt(g.done)){c.fillCol=radial(c,g.x,g.y,95,0.6f);c.beginPath();c.arc(g.x,g.y,95,0,TAU);c.fill();}else {if((g.rep > 0 || g.prog > 0)){c.fillCol=radial(c,g.x,g.y,40,0.3f);c.beginPath();c.arc(g.x,g.y,40,0,TAU);c.fill();}}}
if(jt(G.power)){foreach(var g in G.gates){var a=(jt(g.open) ? 0.8f : 0.45f * (0.6f + 0.4f * Mathf.Sin(G.t * 6)));c.fillCol=radial(c,g.lx,g.ly,130,a);c.beginPath();c.arc(g.lx,g.ly,130,0,TAU);c.fill();}}
foreach(var f in G.fx){if(f.type == "flash"){var a=Mathf.Max(0,1 - (float)f.t / 0.5f);if(a > 0){c.fillCol=radial(c,f.x,f.y,jor(f.r,150),a);c.beginPath();c.arc(f.x,f.y,jor(f.r,150),0,TAU);c.fill();}}if(f.type == "cone"){var a=Mathf.Max(0,1 - (float)f.t / 0.4f);if(a > 0){c.fillCol=radial(c,f.x,f.y,260,a);c.beginPath();c.moveTo(f.x,f.y);c.arc(f.x,f.y,260,f.a - 0.5f,f.a + 0.5f);c.closePath();c.fill();}}}
foreach(var o in G.surv){if(((o == V || o.state != "normal") || (o.invis > 0 && G.role == 'k'))){continue;}if(dxy(o.x,o.y,cx,cy) > vw){continue;}var ov=computeVision(o,null,20,0);c.fillCol=radial(c,o.x,o.y,ov.len,0.7f);polyPath(c,ov.cone,o.x,o.y);c.fill();c.fillCol=radial(c,o.x,o.y,40,0.5f);c.beginPath();c.arc(o.x,o.y,40,0,TAU);c.fill();}
c.fillCol=radial(c,V.x,V.y,vis.len,1);
polyPath(c,vis.cone,V.x,V.y);
c.fill();
c.fillCol=radial(c,V.x,V.y,vis.near * 1.25f,1);
c.beginPath();
c.moveTo(vis.circ[0],vis.circ[1]);
for(int i=2;i < jlen(vis.circ);i+=2){c.lineTo(vis.circ[i],vis.circ[(int)(i + 1)]);}
c.closePath();
c.fill();
c.globalCompositeOperation="source-over";
        }
        // [i_render.js]
        public static void drawDoor(Cv c, Door d, float px, float py)
        {
var col="#6a4026";var dkc="#3a2214";
if(jt(d.broken)){c.fillCol=dkc;c.save();c.translate(px + 16,py + 16);c.rotate(0.6f);c.fillRect(-14,-3,20,6);c.rotate(1.2f);c.fillRect(-4,-3,14,5);c.restore();return;}
var f=d.anim;
c.save();
if((jt(G) && G.t - (jor(d.hitT,-9)) < 0.18f)){c.translate(rnd(-2,2),rnd(-2,2));}
if(jt(d.vert)){c.translate(px + 16,py);c.rotate(-f * PI / 2f * 0.92f);c.fillCol=dkc;c.fillRect(-4,0,8,32);c.fillCol=col;c.fillRect(-3,1,6,30);c.fillCol="#c9a227";c.fillRect(-2,20,4,3);}else {c.translate(px,py + 16);c.rotate(f * PI / 2f * 0.92f);c.fillCol=dkc;c.fillRect(0,-4,32,8);c.fillCol=col;c.fillRect(1,-3,30,6);c.fillCol="#9cf";c.globalAlpha=0.4f;c.fillRect(10,-2,10,4);c.globalAlpha=1;c.fillCol="#c9a227";c.fillRect(24,-2,3,4);}
c.restore();
if(jt(doorBraced(d))){var sh=G.t - (jor(d.hitT,-9)) < 0.4f;c.strokeCol=(jt(sh) ? "rgba(255,120,60,.85)" : "rgba(140,220,255,.6)");c.lineWidth=2;c.strokeRect(px + 3,py + 3,26,26);var th=breakThreshold(d,nearestKiller(new JO{{"x",px},{"y",py}}));if(d.push > 0.05f){c.fillCol="rgba(0,0,0,.7)";c.fillRect(px,py - 8,32,5);c.fillCol="#ff6a3a";c.fillRect(px + 1,py - 7,30 * clamp((float)d.push / th,0,1),3);}}
        }
        // [i_render.js]
        public static void drawPumpkinPickup(Cv c, O_pumpkins_e pk, float t)
        {
var s=(jt(pk.big) ? 1.45f : 1);var b=Mathf.Sin(t * 2 + pk.ph) * 1.2f;
c.save();
c.translate(pk.x,pk.y + b);
c.scaleBy(s,s);
c.fillCol="rgba(0,0,0,.4)";
c.beginPath();
c.ellipse(1,7,9,3.5f,0,0,TAU);
c.fill();
c.fillCol="#c85a10";
c.beginPath();
c.ellipse(-4,1,5,6.5f,0,0,TAU);
c.ellipse(4,1,5,6.5f,0,0,TAU);
c.fill();
c.fillCol="#e8781a";
c.beginPath();
c.ellipse(0,1,5,7,0,0,TAU);
c.fill();
c.fillCol="#3e6a22";
c.fillRect(-1,-8,2.5f,4);
c.fillCol="#ffd040";
c.globalAlpha=0.6f + 0.4f * Mathf.Sin(t * 6 + pk.ph);
c.beginPath();
c.moveTo(-5,-1);
c.lineTo(-2,-1);
c.lineTo(-3.5f,-3.5f);
c.fill();
c.beginPath();
c.moveTo(5,-1);
c.lineTo(2,-1);
c.lineTo(3.5f,-3.5f);
c.fill();
c.fillRect(-4,2.5f,8,1.6f);
c.globalAlpha=1;
c.restore();
        }
        // [i_render.js]
        public static void drawGate(Cv c, Gate g, float t)
        {
var (tx,ty)=g.def.tiles[0];
var px=tx * TS;var py=ty * TS;
if(g.anim > 0.02f){var og=c.createLinearGradient(px,0,px + TS,0);og.addColorStop((g.side < 0 ? 0 : 1),"#0a1a3a");og.addColorStop((g.side < 0 ? 1 : 0),"#1a2a4a");c.fillCol=og;c.fillRect(px,py,TS,TS * 2);c.fillCol="rgba(180,220,255,.5)";for(int i=0;i < 4;i++){c.fillRect(px + rnd(0,TS),py + rnd(0,64),1,1);}}
var h=TS * 2 * (1 - g.anim);
if(h > 1){c.fillCol="#3a3a3a";c.fillRect(px,py,TS,h);for(var y=py;y < py + h;y+=8){c.fillCol=(jt((y - py) / 8f % 2) ? "#d4a52a" : "#1a1a1a");c.fillRect(px + 2,y,TS - 4,4);}}
c.fillCol=(jt(g.open) ? "#3f8" : (jt(G.power) ? (Mathf.Sin(t * 8) > 0 ? "#f33" : "#600") : "#300"));
c.beginPath();
c.arc(g.lx,g.ly - 20,5,0,TAU);
c.fill();
c.fillCol="#222";
c.fillRect(g.lx - 6,g.ly - 12,12,16);
c.fillCol=(jt(G.power) ? "#ddd" : "#666");
c.save();
c.translate(g.lx,g.ly - 4);
c.rotate((jt(g.open) ? 0.8f : -0.8f + g.prog * 1.6f));
c.fillRect(-1.5f,-12,3,12);
c.fillCol="#e33";
c.beginPath();
c.arc(0,-12,3,0,TAU);
c.fill();
c.restore();
if(((jt(G.power) && !jt(g.open)) && g.prog > 0)){progRing(c,g.lx,g.ly - 36,g.prog,"#7fff9a");}
        }
        // [i_render.js]
        public static void drawGen(Cv c, Gen g, float t, float near)
        {
var px=g.tx * TS;var py=g.ty * TS;
c.fillCol="rgba(0,0,0,.45)";
c.fillRect(px + 3,py + 5,28,28);
c.fillCol=(jt(g.done) ? "#2e4a32" : "#4a4436");
c.fillRect(px + 2,py + 2,28,27);
c.save();
c.beginPath();
c.rect(px + 2,py + 22,28,7);
c.clip();
for(var x=px - 6;x < px + 32;x+=8){c.fillCol="#d4a52a";c.beginPath();c.moveTo(x,py + 29);c.lineTo(x + 4,py + 29);c.lineTo(x + 11,py + 22);c.lineTo(x + 7,py + 22);c.fill();}
c.restore();
c.fillCol="#222";
c.fillRect(px + 6,py + 6,20,12);
for(int i=0;i < 2;i++){var lit=g.prog >= (i + 1) * 0.5f - 1e-6f;c.fillCol=(jt(lit) ? "#5f5" : "#410");c.beginPath();c.arc(px + 11 + i * 10,py + 12,3.5f,0,TAU);c.fill();}
if(jt(g.done)){c.fillCol="rgba(120,255,140," + (0.5f + 0.3f * Mathf.Sin(t * 4)) + ")";c.beginPath();c.arc(px + 16,py + 16,20,0,TAU);c.fill();}else {if((g.rep > 0 && random() < 0.3f)){c.fillCol="#ffe066";for(int i=0;i < 3;i++){c.fillRect(px + 16 + rnd(-14,14),py + rnd(0,10),2,2);}}}
if((jt(near) && !jt(g.done))){c.fillCol="rgba(0,0,0,.7)";c.fillRect(px - 2,py - 10,36,6);c.fillCol="#ffd23a";c.fillRect(px - 1,py - 9,34 * g.prog,4);}
        }
        // [i_render.js]
        public static void drawFx__0(Cv c, float t)
        {
foreach(var f in G.fx){var a=Mathf.Max(0,1 - (float)f.t / 1.2f);if(f.type == "hit"){c.strokeCol="rgba(255,255,255," + Mathf.Max(0,1 - f.t * 2) + ")";c.lineWidth=3;c.beginPath();c.arc(f.x,f.y,10 + f.t * 60,0,TAU);c.stroke();}else {if(f.type == "puff"){for(int i=0;i < 7;i++){var an=i / 7f * TAU;c.fillCol="rgba(120,110,130," + a * 0.6f + ")";c.beginPath();c.arc(f.x + Mathf.Cos(an) * f.t * 30,f.y + Mathf.Sin(an) * f.t * 30 - f.t * 10,6 + f.t * 10,0,TAU);c.fill();}}else {if(f.type == "ring"){c.strokeCol=hexA(jor(f.col,"#ffffff"),a);c.lineWidth=3;c.beginPath();c.arc(f.x,f.y,10 + f.t * (jor(f.r,90)),0,TAU);c.stroke();}else {if((f.type == "spark" || f.type == "dust")){for(int i=0;i < 8;i++){var an=i * 0.8f + f.x;c.fillCol=(f.type == "spark" ? "rgba(255,230,100," + a + ")" : "rgba(160,150,140," + a + ")");c.fillRect(f.x + Mathf.Cos(an) * f.t * 50,f.y + Mathf.Sin(an) * f.t * 50,2.5f,2.5f);}}else {if(f.type == "confetti"){var cols=new string[]{"#f4a","#ff4","#4f8","#4cf","#f84"};for(int i=0;i < 18;i++){var an=i * 0.35f;c.fillCol=cols[(int)(i % 5)];c.globalAlpha=a;c.fillRect(f.x + Mathf.Cos(an) * f.t * 70,f.y + Mathf.Sin(an) * f.t * 50 + f.t * f.t * 40,3,3);}c.globalAlpha=1;}else {if(f.type == "grate"){var a2=Mathf.Max(0,1 - (float)f.t / 1.5f);c.strokeCol="rgba(216,210,122," + a2 + ")";c.lineWidth=2;var j=Mathf.Sin(f.t * 60) * 2;c.strokeRect(f.x - 12 + j,f.y - 9,24,18);for(int i=0;i < 4;i++){c.fillCol="rgba(150,150,140," + a2 * 0.7f + ")";c.fillRect(f.x + rnd(-14,14),f.y + rnd(-12,12),2,2);}}else {if(f.type == "splinter"){var a2=Mathf.Max(0,1 - (float)f.t / 0.9f);for(int i=0;i < 10;i++){var an=i * 0.63f + f.x * 0.1f;var r=f.t * 70 * (0.6f + i % 3 * 0.25f);c.save();c.translate(f.x + Mathf.Cos(an) * r,f.y + Mathf.Sin(an) * r);c.rotate(an + f.t * 8);c.fillCol="rgba(120,74,40," + a2 + ")";c.fillRect(-4,-1,8,2.5f);c.restore();}}else {if(f.type == "mud"){var a2=Mathf.Max(0,1 - (float)f.t / 1.2f);var n=(jt(f.small) ? 2 : 7);for(int i=0;i < n;i++){var an=i * 1.3f + f.x * 0.07f;var r=(jt(f.small) ? 2 + f.t * 4 : 6 + f.t * 24);c.fillCol="rgba(75,53,32," + a2 + ")";c.beginPath();c.arc(f.x + Mathf.Cos(an) * r,f.y + Mathf.Sin(an) * r + f.t * f.t * 6,(jt(f.small) ? 2.2f : 3.5f),0,TAU);c.fill();}}else {if(f.type == "coin"){var a2=Mathf.Max(0,1 - (float)f.t / 1.2f);c.fillCol="rgba(255,210,74," + a2 + ")";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("+5",f.x,f.y - f.t * 24);}else {if(f.type == "speaker"){c.strokeCol="rgba(255,140,200," + a + ")";c.lineWidth=2;for(int i=0;i < 3;i++){c.beginPath();c.arc(f.x,f.y,8 + (f.t * 40 + i * 12) % 36,0,TAU);c.stroke();}}}}}}}}}}}}
        }
        // [i_render.js]
        public static void drawHideOverlay(Surv V)
        {
var c=ctx;
if((jt(V.hide) && V.hide.type == "locker")){c.fillCol="rgba(0,0,0,.92)";var sh=H * 0.11f;for(int i=0;i < 9;i++){var y=i * H / 9f;c.fillRect(0,y,W,H / 9f - sh * 0.35f);}c.fillRect(0,0,W * 0.18f,H);c.fillRect(W * 0.82f,0,W * 0.18f,H);}else {c.fillCol="rgba(0,0,0,.85)";c.fillRect(0,0,W,H * 0.28f);c.fillCol="#8a1a1a";for(int x=0;x < W;x+=24){c.fillCol=(jt(x / 24f % 2) ? "#c22" : "#ddd");c.fillRect(x,H * 0.24f,24,H * 0.05f);}}
c.fillCol="#ccd";
c.font="bold 13px sans-serif";
c.textAlign="center";
c.fillText("Ты прячешься. Двинь джойстик, чтобы выйти.",W / 2f,H * 0.88f);
        }
        // [i_render.js]
        public static void edgeMarkers(O_AN_STRUCT_e V, float cx, float cy, float vw, float vh)
        {
var c=ctx;
var marks=new List<object>();
if(G.role == 's'){if(!jt(G.power)){jeach(G.gens,(g)=>{if(!jt(g.done)){marks.Add(new JO{{"x",g.x},{"y",g.y},{"col","#ffd23a"},{"ic","gen"},{"p",g.prog}});}});}else {jeach(G.gates,(g)=>marks.Add(new JO{{"x",g.lx},{"y",g.ly},{"col","#7fff9a"},{"ic","exit"}}));}}else {jeach(G.gens,(g)=>{if((!jt(g.done) && g.prog > 0)){marks.Add(new JO{{"x",g.x},{"y",g.y},{"col","#ff9a3a"},{"ic","gen"},{"p",g.prog}});}});if(jt(G.power)){jeach(G.gates,(g)=>marks.Add(new JO{{"x",g.lx},{"y",g.ly},{"col","#ff5a6a"},{"ic","exit"}}));}if(jt(G.you.carry)){marks.Add(new JO{{"x",STAGE_TGT[0] * TS},{"y",STAGE_TGT[1] * TS},{"col","#ffd23a"},{"ic","stage"}});}foreach(var al in G.alerts){marks.Add(new JO{{"x",al.x},{"y",al.y},{"col","#e8b0ff"},{"ic","alert"}});}if((G.you.ch.id == "hippo86" && jt(G.you.carry))){foreach(var tn in G.tents){marks.Add(new JO{{"x",tn.x},{"y",tn.y},{"col","#ff8ad0"},{"ic","tent"}});}}}
if((G.role == 's' && V.kind == 's')){foreach(var n in jor(G.notes,new List<object>())){if(dxy(V.x,V.y,n.x,n.y) < 900){marks.Add(new JO{{"x",n.x},{"y",n.y},{"col","#9fdcff"},{"ic","note"}});}}if(jt(G.ev)){var ps=jslice(((G.pumpkins.SelectL((p)=>new JO{{"p",p},{"d",dxy(V.x,V.y,p.x,p.y)}})).WhereL((o)=>o.d < 760)).SortJ((a,b)=>a.d - b.d),0,3);foreach(var o in ps){marks.Add(new JO{{"x",o.p.x},{"y",o.p.y},{"col","#ffa030"},{"ic","pump"}});}}}
foreach(var m in marks){var sx=(m.x - cx) * VS + W / 2f;var sy=(m.y - cy) * VS + H / 2f;if((((sx > 20 && sx < W - 20) && sy > 20) && sy < H - 20)){if((((m.ic == "note" || m.ic == "pump") || m.ic == "alert") || m.ic == "tent")){continue;}if(m.ic == "stage"){c.fillCol="#ffd23a";c.font="bold 11px sans-serif";c.textAlign="center";c.fillText("СЦЕНА",sx,sy);}continue;}var a=Mathf.Atan2(sy - H / 2f,sx - W / 2f);var mx=W / 2f - 34;var my=H / 2f - 30;var ex=Mathf.Cos(a);var ey=Mathf.Sin(a);var k=Mathf.Min((float)mx / Mathf.Abs(jor(ex,1e-6f)),(float)my / Mathf.Abs(jor(ey,1e-6f)));var px=W / 2f + ex * k;var py=H / 2f + ey * k;c.save();c.translate(px,py);c.globalAlpha=0.85f;c.fillCol="rgba(0,0,0,.6)";c.beginPath();c.arc(0,0,11,0,TAU);c.fill();c.strokeCol=m.col;c.lineWidth=2;c.stroke();c.fillCol=m.col;if(m.ic == "gen"){c.font="bold 12px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("⚙",0,1);if(jt(m.p)){c.beginPath();c.arc(0,0,11,-PI / 2f,-PI / 2f + TAU * m.p);c.lineWidth=3;c.stroke();}}else {if(m.ic == "exit"){c.fillRect(-4,-6,8,12);}else {if(m.ic == "note"){c.save();c.rotate(-0.15f);c.fillCol="#e8e0c8";c.fillRect(-4,-6,8,11);c.fillCol="#6a604c";c.fillRect(-2.5f,-3,5,1);c.fillRect(-2.5f,0,5,1);c.restore();c.fillCol=m.col;}else {if(m.ic == "alert"){c.font="bold 13px sans-serif";c.textAlign="center";c.textBaseline="middle";c.fillText("!",0,1);}else {if(m.ic == "tent"){c.beginPath();c.moveTo(-6,5);c.lineTo(0,-6);c.lineTo(6,5);c.closePath();c.fill();}else {if(m.ic == "pump"){c.fillCol="#e87a1a";c.beginPath();c.ellipse(0,1,6,5,0,0,TAU);c.fill();c.fillCol="#4a8a2a";c.fillRect(-1,-6,2,3);c.fillCol=m.col;}else {star(c,0,0,6);}}}}}}c.rotate(a);c.beginPath();c.moveTo(15,0);c.lineTo(10,-4);c.lineTo(10,4);c.fill();c.restore();}
c.globalAlpha=1;
c.textBaseline="alphabetic";
        }
        // [i_render.js]
        public static void drawHUD(O_cam V)
        {
var c=ctx;
float top=8;
c.textBaseline="middle";
c.fillCol="rgba(0,0,0,.55)";
rrect(c,8,top,178,46,8);
c.fill();
c.font="bold 18px sans-serif";
c.textAlign="left";
c.fillCol=(G.timer < 30 ? "#ff5a5a" : "#f2e6d0");
c.fillText(fmtT(G.timer),16,top + 14);
c.font="11px sans-serif";
c.fillCol="#aa9";
c.fillText((jt(G.power) ? "выход открыт" : "до рассвета"),74,top + 14);
c.font="bold 14px sans-serif";
if(jt(G.ev)){c.fillCol="#ffa030";c.fillText("🎃 " + G.pk + ((jt(G.pkBots) ? "  (боты: " + G.pkBots + ")" : "")),16,top + 34);}else {c.fillCol=(jt(G.power) ? "#7fff9a" : "#ffd23a");c.fillText("⚙ " + Mathf.Min(G.gensDone,G.gensNeed) + "/" + G.gensNeed + ((jt(G.power) ? "  ПИТАНИЕ ЕСТЬ" : " генераторов")),16,top + 34);}
if((G.role == 's' && !jt(G.ev))){c.fillCol="rgba(0,0,0,.55)";rrect(c,8,top + 50,112,18,6);c.fill();c.font="bold 11px sans-serif";c.fillCol=(jt(jlen(G.notes)) ? "#9fdcff" : "#7a8a94");c.fillText("📜 Записки " + jlen(S.notes) + "/" + jlen(NOTES),14,top + 59);}
float x=196;
foreach(var s in G.surv){c.fillCol="rgba(0,0,0,.55)";c.beginPath();c.arc(x + 15,top + 17,16,0,TAU);c.fill();var st=s.state;var col="#5f5";if(s.hp == 1){col="#fd3";}if((st == "downed" || st == "carried")){col="#f83";}if(st == "stage"){col="#f33";}if(st == "dead"){col="#555";}if(st == "escaped"){col="#3cf";}c.fillCol=s.ch.col;c.beginPath();c.arc(x + 15,top + 17,12,0,TAU);c.fill();c.fillCol="#fff";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText((st == "dead" ? "✕" : (st == "escaped" ? "✓" : s.ch.name[0])),x + 15,top + 18);c.strokeCol=col;c.lineWidth=3;c.beginPath();float f=1;if(st == "downed"){f=s.bleed / 45f;}if(st == "stage"){f=(float)s.stageT / (jor(s.stageMax,(jt(G.duo) ? 50 : 40)));}if(st == "carried"){f=1 - s.wiggle;}c.arc(x + 15,top + 17,14.5f,-PI / 2f,-PI / 2f + TAU * clamp(f,0,1));c.stroke();if(s == G.you){c.fillCol="#fff";c.font="8px sans-serif";c.fillText("ТЫ",x + 15,top + 38);}x+=36;}
c.textAlign="center";
c.font="bold 14px sans-serif";
jeach(G.msgs,(m,i)=>{var a=Mathf.Min(1,((float)(4.5f - m.t)) / 0.6f);c.globalAlpha=a;c.fillCol="rgba(0,0,0,.55)";var w=c.measureText(m.text) + 20;c.fillRect(W / 2f - w / 2f,top + 56 + i * 22,w,20);c.fillCol=m.col;c.fillText(m.text,W / 2f,top + 66 + i * 22);});
c.globalAlpha=1;
c.textAlign="left";
c.font="11px sans-serif";
c.fillCol="rgba(220,210,190,.6)";
c.fillText(roomNameAt(V.x,V.y),16,top + (((G.role == 's' && !jt(G.ev)) ? 80 : 58)));
var Y=G.you;
if(((Y.kind == 's' && jt(Y.act)) && Y.act.type == "brace")){c.font="bold 13px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.6)";var tx2="Держишь дверь! " + ((G.t - (jor(Y.act.o.hitT,-9)) < 0.4f ? "Аниматроник ломится!" : "Отпусти кнопку — откроешь"));var w2=c.measureText(tx2) + 20;c.fillRect(W / 2f - w2 / 2f,H * 0.66f - 12,w2,24);c.fillCol="#ffd0a0";c.fillText(tx2,W / 2f,H * 0.66f);}
if(((Y.kind == 's' && Y.state == "normal") && (Y.stamina < 1 || Y.boost > 0))){float w=130;c.fillCol="rgba(0,0,0,.6)";c.fillRect(W / 2f - w / 2f,H - 22,w,8);c.fillCol=(jt(Y.exhausted) ? "#a33" : (Y.boost > 0 ? "#7fe0ff" : "#e8e8e8"));c.fillRect(W / 2f - w / 2f + 1,H - 21,(w - 2) * ((Y.boost > 0 ? 1 : Y.stamina)),6);c.fillCol="#bbb";c.font="9px sans-serif";c.textAlign="center";c.fillText((jt(Y.exhausted) ? "одышка…" : "выносливость"),W / 2f,H - 30);}
if(Y.kind == 's'){var st="";if(Y.state == "downed"){st="Ты упал" + ((jt(FEM[Y.ch.id]) ? "а" : "")) + "! Ползи к друзьям — они могут поднять. " + Mathf.Ceil(Y.bleed) + " с";}else {if(Y.state == "carried"){st="Тебя несут! Жми любую кнопку, чтобы вырваться";}else {if(Y.state == "stage"){st="Ты на сцене! Ждём спасения… " + Mathf.Ceil(Y.stageT) + " с";}else {if(Y.state == "tent"){st="Ты в шатре Hippo! Найди выход из лабиринта";}else {if(Y.cocoon > 0){st="Кокон паутины! Жми кнопки, чтобы вырваться… " + jfixed(Y.cocoon,1) + " с";}else {if(Y.trapped > 0){st="Капкан! Не двинуться…";}else {if(Y.invis > 0){st="Не дышать: тебя не видно " + Mathf.Ceil(Y.invis) + " с";}}}}}}}if(jt(st)){c.font="bold 14px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.6)";var w=c.measureText(st) + 20;c.fillRect(W / 2f - w / 2f,H * 0.74f - 12,w,24);c.fillCol="#ffd0a0";c.fillText(st,W / 2f,H * 0.74f);}if((Y.state == "dead" || Y.state == "escaped")){c.font="bold 15px sans-serif";c.textAlign="center";c.fillCol="#fff";c.fillText(((Y.state == "escaped" ? "Ты спасся! " : (Y.fate == "tent" ? "ВЫБЫЛ: пойман в шатре. " : "Ты выбыл. "))) + ((jt(G.spect) ? "Наблюдение: " + G.spect.ch.name : "")),W / 2f,H - 24);}}else {var st="";if(jt(Y.carry)){st=(jt(inStage(Y.x,Y.y)) ? "Нажми «На сцену»!" : "Неси " + Y.carry.ch.name + " на сцену (" + jround((1 - Y.carry.wiggle) * 100) + "%)");}else {if(Y.stun > 0){st="Ослеплён!";}else {if(Y.count > 0){st="Глаза закрыты… считаешь: " + Mathf.Max(1,6 - Mathf.Ceil(Y.count));}else {if(Y.mergeT > 0){st="Соединение: одно тело ещё " + Mathf.Ceil(Y.mergeT) + " с";}else {if(jt(NEWK[Y.ch.id])){st=v31KillerStatus(Y);}else {if((Y.channel > 0 && Y.ch.id == "springtrap")){st="Ползёшь по вентиляции…";}else {if(Y.unseen > 0){st="Шоу во тьме: тебя не видно " + Mathf.Ceil(Y.unseen) + " с";}else {if(Y.ch.id == "huntsman"){st="Капканы: " + jlen(G.traps) + "/3";}else {if((Y.ch.id == "springtrap" && Y.powCd <= 0)){st=(jt(nearestBy(ventGrates(),Y,170,(v)=>los(Y.x,Y.y,v.x,v.y))) ? "Решётка рядом — жми «Вентиляция»" : "Найди решётку вентиляции в полу");}}}}}}}}}if(G.revealSurv > 0){st="Реквием: выжившие видны " + Mathf.Ceil(G.revealSurv) + " с";}if(jt(st)){c.font="bold 13px sans-serif";c.textAlign="center";c.fillCol="rgba(0,0,0,.55)";var w=c.measureText(st) + 20;c.fillRect(W / 2f - w / 2f,H - 34,w,22);c.fillCol="#ffb0b0";c.fillText(st,W / 2f,H - 23);}}
c.textBaseline="alphabetic";
        }
        // [i_render.js]
        public static void drawJump(Jump j)
        {
var c=ctx;
var f=(float)j.t / j.dur;
c.fillCol="#000";
c.fillRect(0,0,W,H);
if(random() < 0.4f){c.fillCol="rgba(160,0,0,.5)";c.fillRect(0,0,W,H);}
var s=H * (0.42f + f * 0.55f);
var jx=rnd(-1,1) * 18;var jy=rnd(-1,1) * 18;
drawAnimFace(c,j.id,W / 2f + jx,H * 0.52f + jy + ((jt(ANIM_TALL[j.id]) ? s * 0.2f : 0)),s,now() / 1000f,0.5f + 0.5f * Mathf.Abs(Mathf.Sin(j.t * 22)),1,j.ch);
if(f > 0.8f){c.fillCol="rgba(0,0,0," + ((float)(f - 0.8f)) / 0.2f + ")";c.fillRect(0,0,W,H);}
c.globalAlpha=0.15f;
for(int y=0;y < H;y+=4){c.fillCol="#000";c.fillRect(0,y,W,2);}
c.globalAlpha=1;
        }
        // [i_render.js]
        public static float menuK=0;
        // [i_render.js]
        public static float menuKT=0;
        // [i_render.js]
        public static void renderMenuBG__0(float t, float dt)
        {
ctx.setTransform(DPR,0,0,DPR,0,0);
ctx.fillCol="#030203";
ctx.fillRect(0,0,W,H);
var hz=H * 0.62f;
for(int i=0;i < 14;i++){var y0=hz + Mathf.Pow(i / 14f,1.8f) * (H - hz);var y1=hz + Mathf.Pow((i + 1) / 14f,1.8f) * (H - hz);for(int j=-12;j < 12;j++){var xa=W * 0.62f + j * (20 + i * 12);var xb=W * 0.62f + (j + 1) * (20 + i * 12);ctx.fillCol=(jt(i + j & 1) ? "#121014" : "#2a2622");ctx.fillRect(xa,y0,xb - xa + 1,y1 - y0 + 1);}}
var MK=((typeof_(eventActive) == "function" && jt(eventActive())) ? (KILLERS.WhereL((k)=>chVisible(k.id))).ConcatL(new float[]{JASON_K}) : KILLERS.WhereL((k)=>chVisible(k.id)));
menuKT+=dt;
if(menuKT > 9){menuKT=0;menuK=(menuK + 1) % jlen(MK);}
var id=(MK[(int)(menuK % jlen(MK))]).id;
var S2=H * 0.3f;
var fl=0.25f + 0.12f * Mathf.Sin(t * 1.3f) + ((random() < 0.04f ? 0.3f : 0));
ctx.save();
ctx.globalAlpha=Mathf.Min(1,menuKT * 0.8f) * ((menuKT > 8.3f ? Mathf.Max(0,((float)(9 - menuKT)) / 0.7f) : 1));
drawAnimFace(ctx,id,W * 0.72f + Mathf.Sin(t * 0.4f) * 6,H * ((jt(ANIM_TALL[id]) ? 0.57f : 0.48f)),S2 * ((jt(ANIM_TALL[id]) ? 0.88f : 1)),t,0.08f + 0.06f * Mathf.Sin(t * 0.7f),(Mathf.Sin(t * 0.9f) > 0.97f ? 0.1f : 1));
ctx.restore();
ctx.fillCol="rgba(0,0,0," + (0.78f - fl) + ")";
ctx.fillRect(0,0,W,H);
if((typeof_(eventActive) == "function" && jt(eventActive()))){for(int i=0;i < 5;i++){var px=W * (0.5f + i * 0.11f);var py=H * 0.86f + i % 2 * 14;var a=0.55f + 0.25f * Mathf.Sin(t * 3 + i * 1.7f);ctx.save();ctx.translate(px,py);ctx.scaleBy(2,2);ctx.fillCol="#8a3a08";ctx.beginPath();ctx.ellipse(0,0,8,6.5f,0,0,TAU);ctx.fill();ctx.fillCol="rgba(255,190,60," + a + ")";ctx.beginPath();ctx.moveTo(-5,-1);ctx.lineTo(-2,-1);ctx.lineTo(-3.5f,-3.5f);ctx.fill();ctx.beginPath();ctx.moveTo(5,-1);ctx.lineTo(2,-1);ctx.lineTo(3.5f,-3.5f);ctx.fill();ctx.fillRect(-4,2,8,1.5f);ctx.restore();var g=ctx.createRadialGradient(px,py,0,px,py,40);g.addColorStop(0,"rgba(255,140,30," + a * 0.25f + ")");g.addColorStop(1,"rgba(0,0,0,0)");ctx.fillCol=g;ctx.fillRect(px - 40,py - 40,80,80);}}
var lg=ctx.createRadialGradient(W * 0.7f,-40,10,W * 0.7f,H * 0.5f,H * 0.9f);
lg.addColorStop(0,"rgba(255,220,160," + fl * 0.5f + ")");
lg.addColorStop(1,"rgba(0,0,0,0)");
ctx.fillCol=lg;
ctx.fillRect(0,0,W,H);
var lgL=ctx.createLinearGradient(0,0,W * 0.6f,0);
lgL.addColorStop(0,"rgba(0,0,0,.9)");
lgL.addColorStop(1,"rgba(0,0,0,0)");
ctx.fillCol=lgL;
ctx.fillRect(0,0,W * 0.6f,H);
for(int i=0;i < 30;i++){var x=(i * 97 + t * 8 * (1 + i % 3)) % W;var y=(i * 53 + Mathf.Sin(t + i) * 20 + t * 4) % H;ctx.fillCol="rgba(255,240,200," + (0.05f + 0.05f * Mathf.Sin(t * 2 + i)) + ")";ctx.fillRect(x,y,2,2);}
ctx.globalAlpha=0.07f;
var gx=-(rnd(0,160));var gy=-(rnd(0,160));
for(var y=gy;y < H;y+=160){for(var x=gx;x < W;x+=160){ctx.drawImage(grainCv,x,y);}}
ctx.globalAlpha=1;
var vg=ctx.createRadialGradient(W / 2f,H / 2f,H * 0.3f,W / 2f,H / 2f,W * 0.7f);
vg.addColorStop(0,"rgba(0,0,0,0)");
vg.addColorStop(1,"rgba(0,0,0,.8)");
ctx.fillCol=vg;
ctx.fillRect(0,0,W,H);
        }
        public static void __init_i_render_js()
        {
            try{grainCv.width=grainCv.height=160;}catch(Exception _ex){Debug.LogException(_ex);}
            try{{var g=grainCv.getContext("2d");var id=g.createImageData(160,160);for(int i=0;i < jlen(id.data);i+=4){var v=random() * 255;id.data[i]=id.data[(int)(i + 1)]=id.data[(int)(i + 2)]=v;id.data[(int)(i + 3)]=255;}g.putImageData(id,0,0);}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
