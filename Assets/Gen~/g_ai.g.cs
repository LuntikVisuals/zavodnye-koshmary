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
        // [g_ai.js]
        public static bool aiGo(Killer e, float tx, float ty, float dt, float avoid, float speedHint)
        {
var ai=e.ai;
ai.repath-=dt;
var dTo=dxy(e.x,e.y,tx,ty);
if(dTo < 5){e.wantX=e.wantY=0;return true;}
ai.stuckT+=dt;
if(ai.stuckT > 0.7f){var mv=dxy(e.x,e.y,ai.lx,ai.ly);if((mv < 6 && ((e.kind == 'k' ? killerSpeed(e) : survSpeed(e))) > 0)){ai.repath=0;ai.jit=0.35f;ai.jitA=rnd(0,TAU);}ai.stuckT=0;ai.lx=e.x;ai.ly=e.y;}
if(ai.jit > 0){ai.jit-=dt;e.wantX=Mathf.Cos(ai.jitA);e.wantY=Mathf.Sin(ai.jitA);return false;}
if(((((dTo < 260 && !jt(avoid)) && !(((e.kind == 'k' && jt(ai.blockDoor)) && ai.blockDoor.until > G.t))) && !((e.kind == 's' && jt(hazLine(e.x,e.y,tx,ty))))) && jt(clearPath(e.x,e.y,tx,ty,e.r - 1)))){e.wantX=((float)(tx - e.x)) / dTo;e.wantY=((float)(ty - e.y)) / dTo;ai.path=null;return false;}
if(((!jt(ai.path) || ai.repath <= 0) || dxy(jor(ai.gx,0),jor(ai.gy,0),tx,ty) > 48)){var bdk=(((((e.kind == 'k' && jt(ai.blockDoor)) && ai.blockDoor.until > G.t) && jt(DOORLIST[(int)ai.blockDoor.i])) && !jt(DOORLIST[(int)ai.blockDoor.i].open)) ? DOORLIST[(int)ai.blockDoor.i] : null);if(jt(bdk)){PF_BLOCK=I(bdk.x,bdk.y);}ai.path=findPath(Mathf.Floor((float)e.x / TS),Mathf.Floor((float)e.y / TS),Mathf.Floor((float)tx / TS),Mathf.Floor((float)ty / TS),e.kind == 'k',avoid);PF_BLOCK=-1;if((jt(bdk) && !jt(ai.path))){ai.blockDoor=null;ai.path=findPath(Mathf.Floor((float)e.x / TS),Mathf.Floor((float)e.y / TS),Mathf.Floor((float)tx / TS),Mathf.Floor((float)ty / TS),true,avoid);}ai.pi=0;ai.repath=0.9f + random() * 0.5f;ai.gx=tx;ai.gy=ty;}
var p=ai.path;
if((!jt(p) || !jt(jlen(p)))){e.wantX=((float)(tx - e.x)) / dTo;e.wantY=((float)(ty - e.y)) / dTo;return false;}
while(ai.pi < jlen(p)){var wx=p[ai.pi][0] * TS + 16;var wy=p[ai.pi][1] * TS + 16;if(dxy(e.x,e.y,wx,wy) < 12){ai.pi++;}else {break;}}
if(ai.pi + 1 < jlen(p)){var nx=(p[(int)(ai.pi + 1)])[0] * TS + 16;var ny=(p[(int)(ai.pi + 1)])[1] * TS + 16;if((tiles[(int)(I(p[ai.pi][0],p[ai.pi][1]))] != 2 && jt(clearPath(e.x,e.y,nx,ny,e.r - 1)))){ai.pi++;}}
float wx=0;float wy=0;
if(ai.pi >= jlen(p)){wx=tx;wy=ty;}else {wx=p[ai.pi][0] * TS + 16;wy=p[ai.pi][1] * TS + 16;}
var d=jor(dxy(e.x,e.y,wx,wy),1);
e.wantX=((float)(wx - e.x)) / d;
e.wantY=((float)(wy - e.y)) / d;
return false;
        }
        // [g_ai.js]
        public static float repairSpot(Hide g, O_cam e)
        {
object best=null;float bd=1e9f;
foreach(var (dx,dy) in new[]{new float[]{0,1},new float[]{0,-1},new float[]{1,0},new float[]{-1,0}}){var tx=g.tx + dx;var ty=g.ty + dy;if((jt(solidT(tx,ty)) && tiles[(int)(I(tx,ty))] != 2)){continue;}var x=tx * TS + 16;var y=ty * TS + 16;var d=dxy(e.x,e.y,x,y) + jlen(G.surv.WhereL((o)=>(o != e && dxy(o.x,o.y,x,y) < 14))) * 200;if(d < bd){bd=d;best=new O_best{x=x,y=y};}}
return jor(best,new JO{{"x",g.x},{"y",g.y + TS}});
        }
        // [g_ai.js]
        public static Dictionary<string,object> _deCache=null;
        // [g_ai.js]
        public static object _deKey=null;
        // [g_ai.js]
        public static float deadEndPen(float tx, float ty)
        {
if(_deKey != G){_deKey=G;_deCache=new Dictionary<object,object>();}
var key=tx * 1000 + ty;
if(jt(_deCache.has(key))){return _deCache.get(key);}
float open=0;
foreach(var (dx,dy) in new[]{new float[]{3,0},new float[]{-3,0},new float[]{0,3},new float[]{0,-3},new float[]{2,2},new float[]{-2,2},new float[]{2,-2},new float[]{-2,-2}}){if((jt(walkT(tx + dx,ty + dy)) && jt(clearPath(tx * TS + 16,ty * TS + 16,(tx + dx) * TS + 16,(ty + dy) * TS + 16,6)))){open++;}}
var pen=(open <= 1 ? 260 : (open == 2 ? 90 : 0));
_deCache.set(key,pen);
return pen;
        }
        // [g_ai.js]
        public static Ent chooseFlee(O_cam s, O_cam k)
        {
object best=null;float bs=-1e9f;
var dirK=Mathf.Atan2(k.y - s.y,k.x - s.x);
for(int i=0;i < 16;i++){var a=rnd(0,TAU);var r=rnd(170,430);var x=s.x + Mathf.Cos(a) * r;var y=s.y + Mathf.Sin(a) * r;var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);if((!jt(walkT(tx,ty)) || tiles[(int)(I(tx,ty))] != 0)){continue;}var sc=dxy(x,y,k.x,k.y) + Mathf.Abs(angDiff(a,dirK)) * 110 + ((jt(G.hides.Any((h)=>(!jt(h.occ) && dxy(h.x,h.y,x,y) < 70))) ? 60 : 0)) - deadEndPen(tx,ty) - jlen(G.surv.WhereL((o)=>((o != s && o.state == "normal") && dxy(o.x,o.y,x,y) < 90))) * 70;if(sc > bs){bs=sc;best=new O_best{x=tx * TS + 16,y=ty * TS + 16};}}
return best;
        }
        // [g_ai.js]
        public static bool litBySurv(Surv s, O_cam k)
        {
if(s.state != "normal"){return false;}
var d=dist(s,k);
var len=255 * s.ch.light * ((G.outage > 0 ? 0.55f : 1));
if(d > len){return false;}
var half=(s.ch.id == "pavel" ? 0.62f : 0.5f);
if((d > 40 && Mathf.Abs(angDiff(s.face,Mathf.Atan2(k.y - s.y,k.x - s.x))) > half)){return false;}
return los(s.x,s.y,k.x,k.y);
        }
        // [g_ai.js]
        public static bool botSeesUnseen(O_lanNewEnt_r s, float k)
        {
var ai=jor(s.ai,new JO{});
if(jt(litBySurv(s,k))){ai.litSeen=G.t;return true;}
if(jt(litByFlashlight(k))){if(!(ai.litOther > G.t - 1.5f)){ai.litOther=G.t + 0.5f + random() * 0.5f;}return (G.t >= ai.litOther && dist(s,k) < 330);}
ai.litOther=0;
return ai.litSeen > G.t - 0.4f;
        }
        // [g_ai.js]
        public static bool killerVisibleTo__0(O_cam s, Killer k)
        {
k=jor(k,nearestKiller(s));
if((k.channel > 0 || jt(k.gone))){return false;}
var d=dist(s,k);
if(((k.unseen > 0 && d > 100) && !jt(botSeesUnseen(s,k)))){return false;}
return jand(d < 330,los(s.x,s.y,k.x,k.y));
        }
        // [g_ai.js]
        public static void botSurv__0(Surv s, float dt)
        {
var k=nearestKiller(s);var ai=s.ai;var D=G.diff;
s.wantX=s.wantY=0;
s.sprint=false;
if((s.cocoon > 0 && s.state == "normal")){s.act=null;return;}
if((((((s.state == "dead" || s.state == "escaped") || s.state == "stage") || s.state == "vent") || s.state == "carried") || s.state == "tent")){if(s.state == "carried"){s.wiggle+=dt / 22f * (0.6f + D.sSmart * 0.5f);}return;}
ai.think-=dt;
var dk=dist(s,k);
var seeK=killerVisibleTo(s,k);
var sense=(k.unseen > 0 ? 55 : 120 * kTerrorMul(k));
var threat=jand((k.stun <= 0 && k.channel <= 0),jor(jor(dk < sense,(jt(seeK) && dk < 280)),(G.revealKiller > 0 && dk < 220)));
if(jt(threat)){ai.fear=Mathf.Max(ai.fear,3 + D.sSmart);ai.lkx=k.x;ai.lky=k.y;ai.lastKt=G.t;}
var kSeen=((ai.lastKt > G.t - 8 && ai.lkx != null) ? new JO{{"x",ai.lkx},{"y",ai.lky},{"stun",k.stun},{"ch",k.ch}} : k);
ai.fear-=dt;
if(s.state == "downed"){var ally=nearestBy(G.surv,s,1200,(o)=>(o != s && o.state == "normal"));var tgt=((jt(ally) && dk > 140) ? ally : ((jt(ai.flee) && dxy(s.x,s.y,ai.flee.x,ai.flee.y) > 20) ? ai.flee : ai.flee=chooseFlee(s,kSeen)));if(jt(tgt)){aiGo(s,tgt.x,tgt.y,dt);}return;}
if(s.state == "hidden"){ai.hideT-=dt;if(((ai.hideT <= 0 && dk > 300) || ai.hideT < -14)){exitHide(s);}return;}
if((jt(s.act) && s.act.type == "brace")){var d=s.act.o;if(((((s.stamina < 0.18f || G.t > (jor(ai.braceUntil,0))) || dk > 460) || k.stun > 0) || jt(d.open))){s.act=null;ai.fear=Mathf.Max(ai.fear,2.5f);ai.flee=null;}else {s.face=Mathf.Atan2(d.y * TS + 16 - s.y,d.x * TS + 16 - s.x);return;}}
if(jt(s.act)){if((jt(threat) && dk < ((s.act.type == "gate" ? 90 : 170)))){s.act=null;}else {return;}}
if(jt(botSurvV31(s,k,dk,threat,seeK,dt))){return;}
if(jt(ai.repairGen)){var g=ai.repairGen;if(((jt(threat) || jt(g.done)) || jt(G.power))){ai.repairGen=null;}else {s.face=Mathf.Atan2(g.y - s.y,g.x - s.x);g.rep++;if(((s.abCd <= 0 && s.ch.id == "marina") && g.prog < 0.95f)){useAbility(s);return;}if(((jt(s.item) && s.item.type == "tool") && random() < dt * 0.2f)){useItem(s);return;}genAddProgress(g,dt / 70f * s.ch.rep * D.sRep,s);s.noiseT-=dt;if(s.noiseT <= 0){s.noiseT=3;makeNoise(g.x,g.y,190 * s.ch.stealth,"repair",s);}if(random() < dt * 0.022f * (2 - D.sSmart)){makeNoise(g.x,g.y,560,"fail",s);g.prog=Mathf.Max(Mathf.Floor((float)g.prog / 0.5f) * 0.5f,g.prog - 0.04f);AU.spark();G.fx.Add(new Fx{type="spark",x=g.x,y=g.y,t=0});}if(((s.hp == 1 && jt(s.item)) && s.item.type == "med")){useItem(s);}return;}}
if(((ai.fear > 0 && dk < 380) && k.stun <= 0)){if(dk < 240){if((s.ch.id == "artem" && s.abCd <= 0)){useAbility(s);}if(((s.ch.id == "gleb" && s.abCd <= 0) && dk < 200)){useAbility(s);}if((s.ch.id == "pavel" && s.abCd <= 0)){useAbility(s);}if((((s.ch.id == "cassidy" && s.abCd <= 0) && dk < 170) && random() < dt * 2 * D.sSmart)){useAbility(s);ai.flee=null;}if(((jt(ai.portalGo) && jt(jlen(G.portals))) && G.t < ai.portalGo.t)){aiGo(s,ai.portalGo.x,ai.portalGo.y,dt);s.sprint=true;return;}if(((s.ch.id == "lida" && s.abCd <= 0) && s.hp == 1)){useAbility(s);}if(((s.ch.id == "priest" && s.abCd3 <= 0) && (dk < 200 || s.hp == 1))){useAbility3(s);}if((((((s.ch.id == "ksenia" && s.abCd <= 0) || (jt(s.item) && s.item.type == "torch")) && dk < 170) && jt(seeK)) && random() < dt * 1.2f * D.sSmart)){var old=s.face;s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);if((s.ch.id == "ksenia" && s.abCd <= 0)){useAbility(s);}else {useItem(s);}s.face=old;}if(((jt(s.item) && s.item.type == "decoy") && random() < dt * 0.5f)){var old=s.face;s.face=Mathf.Atan2(s.y - k.y,s.x - k.x) + rnd(-1.2f,1.2f);useItem(s);s.face=old;}}if(((!jt(seeK) && dk > 110) && ai.think <= 0)){ai.think=1.2f;var h=nearestBy(G.hides,s,110,(h)=>!jt(h.occ));if((jt(h) && random() < 0.45f * D.sSmart)){ai.hideTgt=h;}}if(jt(ai.hideTgt)){var h=ai.hideTgt;if(jt(h.occ)){ai.hideTgt=null;}else {if(dist(s,h) < 44){enterHide(s,h);ai.hideTgt=null;ai.hideT=rnd(4,10);return;}s.sprint=true;aiGo(s,h.x,h.y,dt);return;}}if(((!jt(ai.flee) || dxy(s.x,s.y,ai.flee.x,ai.flee.y) < 30) || ai.fleeT < G.t)){ai.flee=jor(chooseFlee(s,kSeen),new JO{{"x",s.x},{"y",s.y}});ai.fleeT=G.t + 1.6f;}s.sprint=dk < 300;var prevT=I(Mathf.Floor((float)s.x / TS),Mathf.Floor((float)s.y / TS));aiGo(s,ai.flee.x,ai.flee.y,dt,new JO{{"x",kSeen.x},{"y",kSeen.y},{"r",170}});if(((ai.lastTile != null && ai.lastTile != prevT) && tiles[ai.lastTile] == 2)){var d=DOORS[ai.lastTile];if(((((jt(d) && jt(d.open)) && !jt(d.broken)) && dk < 260) && random() < 0.5f * D.sSmart)){var g0=G;setTimeout(()=>{if(((G != g0 || !jt(d.open)) || s.state != "normal")){return;}toggleDoor(d,s);if((((((!jt(d.open) && !jt(s.act)) && s.stamina > 0.45f) && dxy(s.x,s.y,d.x * TS + 16,d.y * TS + 16) < 60) && dist(s,G.killer) < 300) && random() < 0.4f + 0.3f * D.sSmart)){s.act=new Act{type="brace",o=d,t=0,dur=1e9f};d.brace=s;ai.braceUntil=G.t + rnd(3,7);}},150);}}ai.lastTile=prevT;return;}
ai.hideTgt=null;
if(jt(G.power)){var open=G.gates.WhereL((g)=>g.open);if(jt(jlen(open))){var g=nearestBy(open,s,1e9f);aiGo(s,g.x + ((g.side < 0 ? -6 : 6)),g.y,dt);s.sprint=true;return;}var g=((jt(ai.gate) && !jt(ai.gate.open)) ? ai.gate : ai.gate=nearestBy(G.gates,s,1e9f));if(dxy(s.x,s.y,g.lx,g.ly) < 36){startAct(s,"gate",g);return;}aiGo(s,g.lx,g.ly,dt);return;}
var dn=nearestBy(G.surv,s,1100,(o)=>((o != s && o.state == "downed") && dist(o,nearestKiller(o)) > 200));
if((jt(dn) && ((!jt(dn.helper) || dn.helper == s) || dn.helper.state != "normal"))){dn.helper=s;if(dist(s,dn) < 36){startAct(s,"revive",dn);return;}aiGo(s,dn.x,dn.y,dt);return;}
var cp=G.surv.Find1((o)=>(o.state == "stage" && ((!jt(o.helper) || o.helper == s) || o.helper.state != "normal")));
if((jt(cp) && dk > 240)){cp.helper=s;if(dist(s,cp) < 48){startAct(s,(jt(cp.webbed) ? "unweb" : "rescue"),cp);return;}s.sprint=cp.stageT < 15;aiGo(s,cp.x,cp.y + 20,dt);return;}
if(((s.hp == 1 && jt(s.item)) && s.item.type == "med")){useItem(s);}
if(((s.ch.id == "lida" && s.abCd <= 0) && jt(G.surv.Any((o)=>((o.state == "normal" && o.hp == 1) && dist(o,s) < 140))))){useAbility(s);}
if((!jt(s.item) && !jt(s.ch.noItems))){var it=nearestBy(G.items,s,300);if(jt(it)){if(dist(s,it) < 30){doInteractS(s,new JO{{"type","item"},{"o",it}});return;}aiGo(s,it.x,it.y,dt);return;}}
if(jt(G.ev)){if(((!jt(ai.pk) || G.pumpkins.IndexOf(ai.pk) < 0) || ai.pkT < G.t)){ai.pkT=G.t + 6;object best=null;float bs=1e9f;foreach(var pk in G.pumpkins){var sc=dist(s,pk) + ((jt(pk.big) ? -120 : 0)) + jlen(G.surv.WhereL((o)=>((o != s && jt(o.ai)) && o.ai.pk == pk))) * 300 + ((dxy(pk.x,pk.y,k.x,k.y) < 250 ? 400 : 0));if(sc < bs){bs=sc;best=pk;}}ai.pk=best;}if(jt(ai.pk)){aiGo(s,ai.pk.x,ai.pk.y,dt);return;}if((!jt(ai.wand) || dxy(s.x,s.y,ai.wand.x,ai.wand.y) < 30)){var (tx,ty)=randomFloor();ai.wand=new O_wand{x=tx * TS + 16,y=ty * TS + 16};}aiGo(s,ai.wand.x,ai.wand.y,dt);return;}
if(jt(s.ch.noRepair)){botGuard(s,dt);return;}
if(((!jt(ai.gen) || jt(ai.gen.done)) || ai.think2 < G.t)){ai.think2=G.t + rnd(8,14);object best=null;float bs=1e9f;foreach(var g in G.gens){if(jt(g.done)){continue;}var others=jlen(G.surv.WhereL((o)=>((o != s && o.ai.gen == g) && o.state == "normal")));var sc=dist(s,g) + others * 260 - g.prog * 260 + ((jt(G.tents.Any((tn)=>dxy(tn.x,tn.y,g.x,g.y) < 110)) ? 900 : 0));if((ai.lastKt > G.t - 20 && dxy(g.x,g.y,ai.lkx,ai.lky) < 300)){sc+=500;}if(sc < bs){bs=sc;best=g;}}ai.gen=best;ai.spot=(jt(best) ? repairSpot(best,s) : null);}
if(jt(ai.gen)){if(!jt(ai.spot)){ai.spot=repairSpot(ai.gen,s);}if((dxy(s.x,s.y,ai.spot.x,ai.spot.y) < 10 || dist(s,ai.gen) < 40)){ai.repairGen=ai.gen;s.noiseT=rnd(0,3);return;}aiGo(s,ai.spot.x,ai.spot.y,dt);return;}
        }
        // [g_ai.js]
        public static bool killerSees__0(Killer k, Surv s)
        {
if((s.state != "normal" || s.invis > 0)){return false;}
var d=dist(k,s);
var D=G.diff;
if(jt(kBlind(k))){return jand(d < 72,los(k.x,k.y,s.x,s.y));}
var R=290 * D.kVis * k.ch.vis * (jor(s.ch.detect,1));
if((litAt(s.x,s.y,G) > 0.3f || jt(crossLit(s.x,s.y)))){R*=1.25f;}
if((jt(s.sprint) && jt(s.moving))){R*=1.1f;}
if(d < 60){return los(k.x,k.y,s.x,s.y);}
if(d > R){return false;}
var a=Mathf.Atan2(s.y - k.y,s.x - k.x);
if((Mathf.Abs(angDiff(k.face,a)) > 1.4f && d > 140)){return false;}
return los(k.x,k.y,s.x,s.y);
        }
        // [g_ai.js]
        public static void killerHear(Killer k, float x, float y, float r, string kind, float src)
        {
var ai=k.ai;
if(jt(kDeaf(k))){return;}
if(jt(kBlind(k))){r*=1.5f;}
if(dxy(k.x,k.y,x,y) > r){return;}
if((ai.state == "chase" || jt(k.carry))){return;}
if(kind == "walk"){return;}
ai.state="investigate";
ai.invX=x;
ai.invY=y;
ai.invT=(kind == "repair" ? 1.5f : 2.5f);
ai.path=null;
        }
        // [g_ai.js]
        public static void botKiller__0(Ent k, float dt)
        {
var ai=k.ai;var D=G.diff;
k.wantX=k.wantY=0;
if(((((k.stun > 0 || k.channel > 0) || jt(k.search)) || k.count > 0) || jt(k.gone))){return;}
if((k.lunge > 0 || k.charge > 0)){if(jt(ai.tgt)){k.wantX=ai.tgt.x - k.x;k.wantY=ai.tgt.y - k.y;}return;}
if(jt(k.carry)){if((jt(k.ai.toTent) && jt(jlen(G.tents)))){var tn=G.tents[0];if(dist(k,tn) < 56){putInTent(k,tn);ai.state="patrol";ai.patrol=null;return;}aiGo(k,tn.x,tn.y + 28,dt);return;}if((jt(inStage(k.x,k.y)) && k.y < (STAGE_Z.y1 + 1) * TS + 10)){placeOnStage(k);ai.state="patrol";ai.patrol=null;ai.lingerT=G.t + 2;return;}aiGo(k,STAGE_TGT[0] * TS + 16,STAGE_TGT[1] * TS + 16,dt);return;}
if(jt(botKillerV31(k,dt))){return;}
Ent vis=null;float vd=1e9f;
foreach(var s in G.surv){if(!jt(killerSees(k,s))){continue;}var sc=dist(k,s) - ((s == ai.tgt ? 80 : 0));if(sc < vd){vd=sc;vis=s;}}
if(((!jt(vis) && G.revealSurv > 0) && ai.state != "chase")){var s=nearestBy(G.surv,k,1e9f,(s)=>(s.state == "normal" && s.invis <= 0));if(jt(s)){ai.state="hunt";ai.lastX=s.x;ai.lastY=s.y;ai.huntT=4;}}
var rv=G.surv.Find1((s)=>(s.revealT > 0 && s.state == "normal"));
if(((!jt(vis) && jt(rv)) && ai.state != "chase")){ai.state="hunt";ai.lastX=rv.x;ai.lastY=rv.y;ai.huntT=4;}
var dn=nearestBy(G.surv,k,500,(s)=>(((s.state == "downed" && (!jt(kBlind(k)) || dist(k,s) < 140)) && jt(los(k.x,k.y,s.x,s.y))) && !jt(G.killers.Any((o)=>((((o != k && !jt(o.gone)) && jt(o.ai)) && o.ai.dnT == s) && dist(o,s) < dist(k,s))))));
if((jt(dn) && ((!jt(vis) || dist(k,vis) > 150) || vis.hp == 0))){ai.tgt=null;ai.dnT=dn;if(dist(k,dn) < 34){pickUp(k,dn);ai.dnT=null;return;}aiGo(k,dn.x,dn.y,dt);return;}
if(jt(vis)){if(ai.state != "chase"){ai.state="chase";ai.seenT=G.t;ai.tgt=vis;}if((ai.tgt != vis && (!jt(ai.tgt) || !jt(killerSees(k,ai.tgt))))){ai.tgt=vis;}var t=ai.tgt;ai.lastX=t.x;ai.lastY=t.y;ai.lastVX=t.x - (jor(ai.pX,t.x));ai.lastVY=t.y - (jor(ai.pY,t.y));ai.pX=t.x;ai.pY=t.y;ai.noSeeT=0;var react=G.t - ai.seenT < D.kReact;var d=dist(k,t);if(!jt(react)){if((d < k.r + t.r + 22 && k.atkCd <= 0)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerAttack(k);return;}if((((((d > 55 && d < 135) && k.lungeCd <= 0) && k.atkCd <= 0) && jt(clearPath(k.x,k.y,t.x,t.y,8))) && random() < dt * 4)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerLunge(k);return;}if(k.powCd <= 0){var id=k.ch.id;if((((id == "moloch" && d > 120) && d < 330) && jt(clearPath(k.x,k.y,t.x,t.y,10)))){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerPower(k);return;}if((id == "midnight" && d < 320)){killerPower(k);}if((((id == "freddy" && d > 150) && d < 300) && random() < dt * 0.5f)){killerPower(k);}if(((id == "huntsman" && d < 200) && random() < dt * 0.6f)){killerPower(k);}if(((id == "jasonk" && d > 230) && random() < dt * 0.5f)){killerPower(k);}if((jt(NEWK[id]) && jt(botChaseV31(k,t,d,dt)))){return;}}}var lead=Mathf.Min(1,d / 200f) * 8;aiGo(k,t.x + (jor(ai.lastVX,0)) * lead,t.y + (jor(ai.lastVY,0)) * lead,dt);if(jt(react)){k.wantX*=0.4f;k.wantY*=0.4f;}return;}
if(ai.state == "chase"){if((((jt(ai.tgt) && jt(ai.tgt.portalFrom)) && G.t - ai.tgt.portalFrom.t < 2) && jt(jlen(G.portals)))){ai.portalChase=new O_portalChase{x=ai.tgt.portalFrom.x,y=ai.tgt.portalFrom.y,until=G.t + 6};}ai.state="hunt";ai.huntT=5;ai.lastX+=(jor(ai.lastVX,0)) * 10;ai.lastY+=(jor(ai.lastVY,0)) * 10;ai.searchedHere=false;}
if((jt(ai.sawHide) && jt(ai.sawHide.occ))){var h=ai.sawHide;if(dist(k,h) < 46){k.face=Mathf.Atan2(h.y - k.y,h.x - k.x);if(random() < D.kSearch + 0.3f){doInteractK(k,new JO{{"type","search"},{"o",h}});}ai.sawHide=null;return;}var sp=repairSpot(new JO{{"tx",h.tx},{"ty",h.ty},{"x",h.x},{"y",h.y}},k);aiGo(k,sp.x,sp.y,dt);return;}
ai.sawHide=null;
if(ai.state == "hunt"){ai.huntT-=dt;if(((jt(ai.portalChase) && ai.portalChase.until > G.t) && jt(jlen(G.portals)))){aiGo(k,ai.portalChase.x,ai.portalChase.y,dt);return;}if((dxy(k.x,k.y,ai.lastX,ai.lastY) < 40 || ai.huntT < 2)){if(!jt(ai.searchedHere)){ai.searchedHere=true;var h=nearestBy(G.hides,new JO{{"x",ai.lastX},{"y",ai.lastY}},150,(h)=>(jt(h.occ) && h.occ.kind == 's'));if((jt(h) && random() < D.kSearch)){ai.state="searchSpot";ai.spotH=h;return;}var h2=nearestBy(G.hides,new JO{{"x",ai.lastX},{"y",ai.lastY}},120,(h)=>(!jt(h.occ) && !(ai.searched[(int)(h.tx + "," + h.ty)] > G.t - 30)));if((jt(h2) && random() < 0.25f)){ai.state="searchSpot";ai.spotH=h2;return;}}if((!jt(ai.wander) || dxy(k.x,k.y,ai.wander.x,ai.wander.y) < 30)){var a=rnd(0,TAU);var r=rnd(60,200);var tx=Mathf.Floor(((float)(ai.lastX + Mathf.Cos(a) * r)) / TS);var ty=Mathf.Floor(((float)(ai.lastY + Mathf.Sin(a) * r)) / TS);ai.wander=(jt(walkT(tx,ty)) ? new JO{{"x",tx * TS + 16},{"y",ty * TS + 16}} : null);}if(jt(ai.wander)){aiGo(k,ai.wander.x,ai.wander.y,dt);}}else {aiGo(k,ai.lastX,ai.lastY,dt);}if(ai.huntT <= 0){ai.state="patrol";ai.patrol=null;}return;}
if(ai.state == "searchSpot"){var h=ai.spotH;if(!jt(h)){ai.state="patrol";return;}if(dist(k,h) < 48){k.face=Mathf.Atan2(h.y - k.y,h.x - k.x);doInteractK(k,new JO{{"type","search"},{"o",h}});ai.state="patrol";ai.patrol=null;ai.spotH=null;return;}var sp=repairSpot(new JO{{"tx",h.tx},{"ty",h.ty},{"x",h.x},{"y",h.y}},k);aiGo(k,sp.x,sp.y,dt);return;}
if(ai.state == "investigate"){if(dxy(k.x,k.y,ai.invX,ai.invY) < 46){ai.invT-=dt;k.face+=dt * 2.5f;if(ai.invT <= 0){ai.state="hunt";ai.lastX=ai.invX;ai.lastY=ai.invY;ai.huntT=3;ai.searchedHere=false;}}else {aiGo(k,ai.invX,ai.invY,dt);}return;}
ai.noSeeT+=dt;
if(k.powCd <= 0){var id=k.ch.id;if((id == "chorist" && ai.noSeeT > 6)){killerPower(k);}else {if((id == "announcer" && ai.noSeeT > 5)){var p=powerTarget();if(dxy(k.x,k.y,p.x,p.y) > 500){killerPower(k);}}else {if((((id == "huntsman" && jlen(G.traps) < 3) && jt(ai.patrol)) && dxy(k.x,k.y,ai.patrol.x,ai.patrol.y) < 90)){killerPower(k);}else {if(((id == "midnight" && ai.noSeeT > 14) && random() < dt * 0.2f)){killerPower(k);}else {if((id == "springtrap" && ai.noSeeT > 5)){var p=powerTarget();if((dxy(k.x,k.y,p.x,p.y) > 520 && jt(nearestBy(ventGrates(),k,170,(v)=>los(k.x,k.y,v.x,v.y))))){killerPower(k);}}else {if((id == "freddy" && ai.noSeeT > 4)){killerPower(k);}else {if((id == "jasonk" && ai.noSeeT > 3)){killerPower(k);}else {if(jt(NEWK[id])){botPatrolV31(k,dt);}}}}}}}}}
if((k.ch.id == "jasonk" && (jor(ai.relT,0)) < G.t)){ai.relT=G.t + rnd(5,7);var s=nearestBy(G.surv,k,1e9f,(s)=>((s.state == "normal" && s.invis <= 0) && !jt(s.hide)));if(jt(s)){ai.state="hunt";ai.lastX=s.x + rnd(-60,60);ai.lastY=s.y + rnd(-60,60);ai.huntT=6;ai.searchedHere=false;ai.tgt=s;return;}}
if(((!jt(ai.patrol) || dxy(k.x,k.y,ai.patrol.x,ai.patrol.y) < 40) || ai.patrolT < G.t)){ai.patrolT=G.t + rnd(12,20);float p=0;if(jt(k.patrolPt)){var a=rnd(0,TAU);var r=rnd(40,200);var tx=Mathf.Floor(((float)(k.patrolPt.x + Mathf.Cos(a) * r)) / TS);var ty=Mathf.Floor(((float)(k.patrolPt.y + Mathf.Sin(a) * r)) / TS);p=(jt(walkT(tx,ty)) ? new JO{{"x",tx * TS + 16},{"y",ty * TS + 16}} : new JO{{"x",k.patrolPt.x},{"y",k.patrolPt.y}});}else {if(jt(G.power)){var g=pick(G.gates);p=new O_p{x=g.lx,y=g.ly};}else {var gs=G.gens.WhereL((g)=>!jt(g.done));var w=gs.SelectL((g)=>0.4f + g.prog * 2 + ((jt(g.rep) ? 1.5f : 0)));var tot=w.Reduce((a,b)=>a + b,0);var r=random() * tot;var ch=gs[0];for(int i=0;i < jlen(gs);i++){r-=w[i];if(r <= 0){ch=gs[i];break;}}if((jt(ch) && random() < 0.8f)){var sp=repairSpot(ch,k);p=sp;}else {var (tx,ty)=randomFloor();p=new O_p{x=tx * TS + 16,y=ty * TS + 16};}}}ai.patrol=p;}
aiGo(k,ai.patrol.x,ai.patrol.y,dt);
if(random() < dt * 0.04f * D.kSearch){var h=nearestBy(G.hides,k,60);if((jt(h) && !(ai.searched[(int)(h.tx + "," + h.ty)] > G.t - 40))){k.face=Mathf.Atan2(h.y - k.y,h.x - k.x);doInteractK(k,new JO{{"type","search"},{"o",h}});}}
        }
    }
}
