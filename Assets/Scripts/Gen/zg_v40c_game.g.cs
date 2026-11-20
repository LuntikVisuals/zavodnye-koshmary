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
        // [zg_v40c_game.js]
        public static float g40()
        {
if(!jt(G.v40)){G.v40=new O_v40{lakes=new List<object>{},mach=new List<object>(),whirls=new List<O_whirls_e>{},prints=new List<O_prints_e>{},puddles=new List<O_puddles_e>{},grabs=new List<object>{},splash=new List<O_splash_e>{},st=new O_st{soul=0,scare=0,grab=0,grabWin=0,grabLose=0,lake=0,pull=0,mach=0,machHit=0,key=0,arm=0,dive=0,whirl=0,whirlT=0,wetPrints=0}};}
return G.v40;
        }
        // [zg_v40c_game.js]
        public static bool isArthur(Surv s)
        {
return !(!((((jt(s) && s.kind == 's') && jt(s.ch)) && s.ch.id == "arthur")));
        }
        // [zg_v40c_game.js]
        public static bool isJason(Surv s)
        {
return !(!((((jt(s) && s.kind == 's') && jt(s.ch)) && s.ch.id == "jason")));
        }
        // [zg_v40c_game.js]
        public static bool isDrowned(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "drowned")));
        }
        // [zg_v40c_game.js]
        public static bool v40Hum(Ent e)
        {
return (!(!jt(e)) && (e == G.you || !(!jt(e.netHuman))));
        }
        // [zg_v40c_game.js]
        public static void v40Toast(Ent e, float t, float ms)
        {
if((e == G.you || jt(e.netHuman))){if((((jt(e.netHuman) && typeof_(LAN) != "undefined") && LAN.role == "host") && e != G.you)){try{lanTo(e.netHuman,new JO{{"k","toast"},{"t",jstr(t)},{"ms",jor(ms,0)}});}catch(System.Exception x){}}else {toast(t,ms);}}
        }
        // [zg_v40c_game.js]
        public static JO v40Free(float x, float y)
        {
var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);
float ok(float a,float b)=>((jt(inB(a,b)) && tiles[(int)(I(a,b))] != 1) && !jt(solidT(a,b)));
if(jt(ok(tx,ty))){return new O_v40Free_r{x=x,y=y};}
for(int r=1;r <= 8;r++){object best=null;float bd=1e9f;for(var yy=ty - r;yy <= ty + r;yy++){for(var xx=tx - r;xx <= tx + r;xx++){if((Mathf.Max(Mathf.Abs(xx - tx),Mathf.Abs(yy - ty)) != r || !jt(ok(xx,yy)))){continue;}var d=dxy(x,y,xx * TS + 16,yy * TS + 16);if(d < bd){bd=d;best=new O_best{x=xx * TS + 16,y=yy * TS + 16};}}}if(jt(best)){return best;}}
return new O_v40Free_r{x=KILL_SPAWN[0] * TS + 16,y=KILL_SPAWN[1] * TS + 16};
        }
        // [zg_v40c_game.js]
        public static bool v40NearWall(Ent e)
        {
foreach(var (dx,dy) in new[]{new float[]{1,0},new float[]{-1,0},new float[]{0,1},new float[]{0,-1},new float[]{0.7f,0.7f},new float[]{-0.7f,0.7f},new float[]{0.7f,-0.7f},new float[]{-0.7f,-0.7f}}){var x=e.x + dx * (e.r + 14);var y=e.y + dy * (e.r + 14);var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);if((!jt(inB(tx,ty)) || tiles[(int)(I(tx,ty))] == 1)){return true;}}
return false;
        }
        // [zg_v40c_game.js]
        public static float v40WaterRects()
        {
return jor(jand(MAPDEF,MAPDEF.WATER),new List<object>());
        }
        // [zg_v40c_game.js]
        public static string v40InWater(float x, float y)
        {
var tx=(float)x / TS;var ty=(float)y / TS;
foreach(var r in v40WaterRects()){if((((tx >= r[0] && tx < r[0] + r[2]) && ty >= r[1]) && ty < r[1] + r[3])){return "pool";}}
if((jt(G) && jt(G.v40))){foreach(var l in G.v40.lakes){if((!jt(l.gone) && dxy(x,y,l.x,l.y) < l.r)){return "lake";}}foreach(var p in G.v40.puddles){if(dxy(x,y,p.x,p.y) < p.r){return "puddle";}}}
return "";
        }
        // [zg_v40c_game.js]
        public static float v40WaterSpots()
        {
var o=new List<object>();
foreach(var r in v40WaterRects()){for(var yy=r[1];yy < r[1] + r[3];yy+=2){for(var xx=r[0];xx < r[0] + r[2];xx+=2){var x=(xx + 0.5f) * TS;var y=(yy + 0.5f) * TS;if(((jt(inB(xx,yy)) && tiles[(int)(I(xx,yy))] != 1) && !jt(solidT(xx,yy)))){o.Add(new JO{{"x",x},{"y",y}});}}}}
if((jt(G) && jt(G.v40))){foreach(var p in G.v40.puddles){o.Add(new JO{{"x",p.x},{"y",p.y},{"pud",p}});}}
return o;
        }
        // [zg_v40c_game.js] patch 6
        public static float survSpeed__6(Surv s)
        {
var v=survSpeed__5(s);
if(v <= 0){return v;}
if(((jt(s.v40held) || jt(s.v40lake)) || jt(s.v40throw))){return 0;}
if((s.state == "normal" && v40InWater(s.x,s.y) == "pool")){v*=0.8f;}
return v;
        }
        // [zg_v40c_game.js] patch 9
        public static float killerSpeed__9(Killer k)
        {
if(jt(k.v40soul)){if(k.v40soul.exitT >= 0){return 0;}return KILL_SPD * 1.2f * ((k.v40soul.dash > 0 ? 2.6f : 1));}
if((jt(k.v40hold) || jt(k.v40dive))){return 0;}
var v=killerSpeed__8(k);
if(v <= 0){return v;}
if((jt(k.v40slow) && k.v40slow.t > 0)){v*=k.v40slow.f;}
var w=v40InWater(k.x,k.y);
if((w == "pool" || (w == "puddle" && jt(isDrowned(k))))){v*=(jt(isDrowned(k)) ? 1.1f : 0.85f);}
return v;
        }
        // [zg_v40c_game.js] patch 1
        public static bool moveEnt__1(Ent e, float dx, float dy)
        {
if(jt(e.v40soul)){e.x=clamp(e.x + dx,TS * 1.2f,MW * TS - TS * 1.2f);e.y=clamp(e.y + dy,TS * 1.2f,MH * TS - TS * 1.2f);return false;}
if((((e.kind == 'k' && jt(G)) && jt(G.v40)) && jt(jlen(G.v40.lakes)))){var ox=e.x;var oy=e.y;var r=moveEnt__0(e,dx,dy);foreach(var l in G.v40.lakes){if(jt(l.gone)){continue;}var R=l.r + e.r - 4;var d=dxy(e.x,e.y,l.x,l.y);if(d < R){var d0=dxy(ox,oy,l.x,l.y);if(d0 >= R - 0.5f){e.x=ox;e.y=oy;}else {var a=Mathf.Atan2(e.y - l.y,e.x - l.x);e.x=l.x + Mathf.Cos(a) * R;e.y=l.y + Mathf.Sin(a) * R;resolve(e);}return true;}}return r;}
return moveEnt__0(e,dx,dy);
        }
        // [zg_v40c_game.js] patch 1
        public static void findHitTarget__1(Killer k, float reach)
        {
if((jt(k.v40soul) || jt(k.v40hold))){return;}
var hid=new List<object>();
if(jt(G.v40)){foreach(var s in G.surv){if((jt(s.v40lake) || (jt(s.v40held) && s.v40held.k != k))){hid.Add(new[]{s,s.state});s.state="v40x";}}}
try{{findHitTarget__0(k,reach);return;}}finally{foreach(var (s,st) in hid){s.state=st;}}
        }
        // [zg_v40c_game.js] patch 3
        public static bool killerVisibleTo__3(float s, Killer k)
        {
k=jor(k,nearestKiller(s));
if((jt(k) && (jt(k.v40soul) || jt(k.v40dive)))){return false;}
return killerVisibleTo__2(s,k);
        }
        // [zg_v40c_game.js] patch 3
        public static float kTerrorMul__3(Killer k)
        {
if((jt(k) && (jt(k.v40soul) || jt(k.v40dive)))){return 0;}
return kTerrorMul__2(k);
        }
        // [zg_v40c_game.js] patch 2
        public static bool killerSees__2(Killer k, Surv s)
        {
if((jt(s) && jt(s.v40lake))){return false;}
if((((jt(k) && jt(k.v40soul)) && jt(s)) && dist(k,s) > 260)){return false;}
return killerSees__1(k,s);
        }
        // [zg_v40c_game.js] patch 5
        public static bool killerAttack__5(Killer k)
        {
if(jt(k.v40soul)){mmSoulDash(k);return false;}
if((jt(k.v40hold) || jt(k.v40dive))){return false;}
return killerAttack__4(k);
        }
        // [zg_v40c_game.js] patch 6
        public static bool killerLunge__6(Killer k)
        {
if(jt(isMike(k))){return false;}
if(((jt(k.v40soul) || jt(k.v40hold)) || jt(k.v40dive))){return false;}
return killerLunge__5(k);
        }
        // [zg_v40c_game.js] patch 2
        public static void pickUp__2(Killer k, Surv s)
        {
if((jt(s) && jt(s.v40noCarry))){v40Toast(k,"Этого выжившего не унести — его могут только поднять свои",1200);return;}
if((jt(k.v40soul) || jt(k.v40hold))){return;}
{pickUp__1(k,s);return;}
        }
        // [zg_v40c_game.js] patch 1
        public static JO findInteractK__1(Killer k)
        {
if(((jt(k.v40soul) || jt(k.v40hold)) || jt(k.v40dive))){return null;}
var r=findInteractK__0(k);
if((((jt(r) && r.type == "pick") && jt(r.o)) && jt(r.o.v40noCarry))){var o=nearestBy(G.surv,k,46,(x)=>(x.state == "downed" && !jt(x.v40noCarry)));return (jt(o) ? new JO{{"type","pick"},{"o",o},{"label","Схватить"}} : null);}
if((((jt(r) && r.type == "door") && jt(r.o)) && r.o.v40lock > 0)){return new O_findInteractK_r{type="none",label="Заперто ключом"};}
return r;
        }
        // [zg_v40c_game.js] patch 1
        public static void doInteractK__1(Killer k, Cv c)
        {
if((((jt(c) && c.type == "door") && jt(c.o)) && c.o.v40lock > 0)){v40Toast(k,"Дверь заперта ключом владельца",800);return;}
if((jt(k.v40soul) || jt(k.v40hold))){return;}
{doInteractK__0(k,c);return;}
        }
        // [zg_v40c_game.js] patch 2
        public static void breakDoor__2(float d, float k)
        {
if((jt(d) && d.v40lock > 0)){return;}
{breakDoor__1(d,k);return;}
        }
        // [zg_v40c_game.js] patch 1
        public static void toggleDoor__1(float d, Ent who)
        {
if((((jt(d) && d.v40lock > 0) && jt(who)) && who.kind == 'k')){return;}
{toggleDoor__0(d,who);return;}
        }
        // [zg_v40c_game.js] patch 1
        public static void startAct__1(Surv s, string type, float o)
        {
startAct__0(s,type,o);
if((((type == "revive" && jt(o)) && jt(o.v40choke)) && jt(s.act))){s.act.dur=Mathf.Min(s.act.dur,2);}
        }
        // [zg_v40c_game.js] patch 1
        public static void revive__1(Surv s, float by)
        {
s.v40noCarry=false;
s.v40choke=false;
{revive__0(s,by);return;}
        }
        // [zg_v40c_game.js] patch 5
        public static void elimSurv__5(Surv s, float why)
        {
if(jt(s)){s.v40held=null;s.v40lake=null;}
{elimSurv__4(s,why);return;}
        }
        // [zg_v40c_game.js]
        public static O_MM4 MM4=new O_MM4{SOUL_T=20,SOUL_CD=45,DASH_T=0.3f,DASH_CD=2.5f,EXIT_T=1.1f,BREATH_T=3,SCARE_R=125,SCARE_T=5,GRAB_CD=30,GRAB_T=6,GRAB_R=16,THROW=150,THROW_SLOW=30,CHOKE=10,BOT_K=3.7f,BOT_S=3.5f,STRIKE=0.2f};
        // [zg_v40c_game.js]
        public static bool mmSoul(Killer k)
        {
mmInit(k);
if(jt(k.v40soul)){if(k.v40soul.exitT < 0){k.v40soul.exitT=MM4.EXIT_T;mmBreath(k,true);}return true;}
if((jor(k.powCdS,0)) > 0){if(jt(v40Hum(k))){v40Toast(k,"«???» через " + Mathf.Ceil(k.powCdS) + " с",800);}return false;}
if(((((((jt(k.carry) || k.stun > 0) || k.channel > 0) || jt(k.v40hold)) || jt(k.search)) || k.count > 0) || jt(k.gone))){if((jt(k.carry) && jt(v40Hum(k)))){v40Toast(k,"Сначала отнеси пойманного",900);}return false;}
if(k.v40block > 0){if(jt(v40Hum(k))){v40Toast(k,"Умения заблокированы мачете",800);}return false;}
k.stalk=false;
k.v40soul=new O_v40soul{t=MM4.SOUL_T,dash=0,dashCd=0,exitT=-1,bx=k.x,by=k.y,br=0};
k.powCdS=MM4.SOUL_CD;
g40().st.soul++;
G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});
try{AU.noise(0.7f,0.12f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",260},{"q",0.7f},{"attack",0.15f}});}catch(System.Exception e){}
if(jt(v40Hum(k))){v40Toast(k,"Душа вышла из тела: 20 с. Сквозь стены, рывок — «Удар». Ещё раз «???» — вернуться",1800);}
return true;
        }
        // [zg_v40c_game.js]
        public static void mmSoulDash(Killer k)
        {
var S_=k.v40soul;
if(((!jt(S_) || S_.exitT >= 0) || S_.dashCd > 0)){return;}
S_.dash=MM4.DASH_T;
S_.dashCd=MM4.DASH_CD;
try{AU.whoosh();}catch(System.Exception e){}
        }
        // [zg_v40c_game.js]
        public static void mmBreath(Killer k, float force)
        {
var S_=k.v40soul;
if(!jt(S_)){return;}
S_.br-=0;
if((!jt(force) && S_.br > 0)){return;}
S_.br=0.85f;
var L=listener();
var v=(jt(L) ? vAt(k.x,k.y,520) : 0);
try{AU.noise(0.55f,0.16f * Mathf.Max(0.08f,v),new JO{{"f",420},{"q",0.6f},{"attack",0.22f}});AU.noise(0.4f,0.1f * Mathf.Max(0.05f,v),new JO{{"f",300},{"q",0.5f},{"attack",0.18f},{"delay",0.5f}});}catch(System.Exception e){}
if(((((G.role == 's' && jt(L)) && L != k) && dist(L,k) < 420) && G.t - (jor(G.v40.breathMsg,-9)) > 3)){G.v40.breathMsg=G.t;msg("Совсем рядом — тяжёлое дыхание…","#c8ccd8");}
foreach(var s in G.surv){if(((!jt(s.bot) || s.state != "normal") || !jt(s.ai))){continue;}var d=dist(s,k);if((d < 300 && !(s.ai.fakeT > G.t))){var a=Mathf.Atan2(s.y - k.y,s.x - k.x);s.ai.fakeT=G.t + rnd(1.5f,2.5f);s.ai.fx=k.x;s.ai.fy=k.y;s.ai.fakeFlee=null;s.ai.repairGen=null;}}
        }
        // [zg_v40c_game.js]
        public static void mmSoulEnd(Killer k)
        {
var S_=k.v40soul;
if(!jt(S_)){return;}
k.v40soul=null;
var p=v40Free(k.x,k.y);
k.x=p.x;
k.y=p.y;
resolve(k);
G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});
float n=0;
foreach(var s in G.surv){if((s.state != "normal" || jt(s.v40lake))){continue;}var d=dist(k,s);if(d > MM4.SCARE_R){continue;}var seen=((jt(los(s.x,s.y,k.x,k.y)) && Mathf.Abs(angDiff(s.face,Mathf.Atan2(k.y - s.y,k.x - s.x))) < 1.25f) && !jt(S_.near));if((!jt(seen) || !jt(los(jor(S_.px,k.x),jor(S_.py,k.y),s.x,s.y)))){v38StunSurv(s,MM4.SCARE_T,"scare");s.v40scare=MM4.SCARE_T;n++;g40().st.scare++;msg(s.ch.name + " " + gw(s,"оцепенел","оцепенела") + " от испуга!","#e8ecf4");if(s == G.you){G.redFlash=0.8f;G.shake=0.6f;vib(new float[]{80,40,160});try{if(jt(AU.scream)){AU.scream();}}catch(System.Exception e){}toast("«Испуг»! Ты не можешь двинуться 5 с",1600);}else {v40Toast(s,"«Испуг»! 5 с",1200);}}}
if(jt(k.bot)){k.ai.path=null;k.ai.repath=0;}
if(jt(v40Hum(k))){v40Toast(k,(jt(n) ? "Испуг! Оцепенели: " + n : "Майкл вернулся"),900);}
        }
        // [zg_v40c_game.js] patch 5
        public static void stunKiller__5(Killer k, float t, float by)
        {
if(((jt(isMike(k)) && ((jt(k.stalk) || jt(k.v40hold)) || jt(k.v40soul))) && !((jt(by) && jt(by.v40arm))))){if((k == G.you || jt(k.netHuman))){v40Toast(k,(jt(k.v40hold) ? "Держишь — не оглушить" : "Слежка: оглушение не действует"),700);}return;}
{stunKiller__4(k,t,by);return;}
        }
        // [zg_v40c_game.js] patch 6
        public static float killerAttack__6(Killer k)
        {
if(((((((jt(isMike(k)) && jt(k.stalk)) && !jt(k.v40soul)) && !jt(k.v40hold)) && k.atkCd <= 0) && k.stun <= 0) && !jt(k.carry))){var r=killerAttack__5(k);if(jt(r)){k.lunge=MM4.STRIKE;k.stalk=false;k.v40strike=k.atkCd;}return r;}
return killerAttack__5(k);
        }
        // [zg_v40c_game.js]
        public static bool mmGrab(Killer k)
        {
if(((jt(k.carry) || jt(k.v40soul)) || jt(k.v40hold))){return false;}
var t=findHitTarget(k,MM4.GRAB_R);
if((((!jt(t) || jt(t.v40held)) || t.state != "normal") || t.inv > 0)){if(jt(v40Hum(k))){v40Toast(k,"Подойди вплотную к выжившему",900);}return false;}
if(jt(t.chan)){chanStop(t,"hit");}
t.act=null;
t.repairing=null;
if((t == G.you && jt(MG))){closeMinigame("hit");}
var g=new O_g{k=k,s=t,t=MM4.GRAB_T,kt=0,st=0,kb=0,sb=0,id=jslice(jstr(random()),2,8)};
g40().grabs.Add(g);
k.v40hold=g;
t.v40held=g;
k.wantX=k.wantY=0;
g40().st.grab++;
k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);
var a=k.face;
t.x=k.x + Mathf.Cos(a) * (k.r + t.r + 2);
t.y=k.y + Mathf.Sin(a) * (k.r + t.r + 2);
resolve(t);
try{AU.tone(70,0.6f,"sawtooth",0.14f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",52},{"lp",420}});}catch(System.Exception e){}
msg(t.ch.name + " в руках Майкла!","#ff8a8a");
if(t == G.you){G.redFlash=0.5f;vib(120);}
return true;
        }
        // [zg_v40c_game.js] patch 6
        public static bool killerPower3__6(Killer k)
        {
if(jt(isMike(k))){if(((((jor(k.powCd3,0)) > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone))){return false;}var ok=mmGrab(k);if(jt(ok)){k.powCd3=MM4.GRAB_CD;}return ok;}
return killerPower3__5(k);
        }
        // [zg_v40c_game.js]
        public static void mmGrabEnd(Gen g, float why)
        {
var k=g.k;var s=g.s;
var L=g40().grabs;
var i=L.IndexOf(g);
if(i >= 0){L.Splice(i,1);}
if((jt(k) && k.v40hold == g)){k.v40hold=null;}
if((jt(s) && s.v40held == g)){s.v40held=null;}
if((!jt(k) || !jt(s))){return;}
if(why == "free"){s.inv=Mathf.Max(s.inv,1);return;}
if(s.state != "normal"){return;}
if(why == "surv"){g40().st.grabLose++;var a=k.face;s.v40throw=new O_v40throw{vx=Mathf.Cos(a) * MM4.THROW * 2.6f,vy=Mathf.Sin(a) * MM4.THROW * 2.6f,t=0.42f,hit=new List<string>{}};s.inv=Mathf.Max(s.inv,1.2f);k.atkCd=Mathf.Max(k.atkCd,1.6f);msg("Майкл отшвырнул " + s.ch.name + "!","#ffd27a");if(s == G.you){toast("Вырвался! Майкл отшвырнул тебя",1300);}else {v40Toast(s,"Вырвался!",900);}if(jt(v40Hum(k))){v40Toast(k,"Не удержал — отшвырнул",900);}return;}
g40().st.grabWin++;
var wall=v40NearWall(s);
downSurv(s,k);
s.v40noCarry=true;
if(jt(wall)){msg(s.ch.name + " " + gw(s,"прижат","прижата") + " к стене и " + gw(s,"упал","упала") + " — унести нельзя","#ff8a3a");if(jt(v40Hum(k))){v40Toast(k,"Уронил у стены: на сцену не унести",1200);}}else {s.v40choke=true;s.bleed=MM4.CHOKE;msg(s.ch.name + " задыхается! Помогите за 10 с","#ff6a6a");if(s == G.you){toast("Ты задыхаешься! Друзья могут помочь за 2 с",1800);}if(jt(v40Hum(k))){v40Toast(k,"Задыхается: 10 с",1000);}}
        }
        // [zg_v40c_game.js]
        public static void mmGrabUpdate(float dt)
        {
var L=g40().grabs;
foreach(var g in jslice(L)){var k=g.k;var s=g.s;if(((((!jt(k) || !jt(s)) || jt(k.gone)) || s.state != "normal") || k.v40hold != g)){mmGrabEnd(g,"free");continue;}g.t-=dt;k.wantX=k.wantY=0;s.wantX=s.wantY=0;var a=k.face;s.x=k.x + Mathf.Cos(a) * (k.r + s.r + 2);s.y=k.y + Mathf.Sin(a) * (k.r + s.r + 2);s.face=a + PI;var D=jor(G.diff,new JO{});if((jt(k.bot) && !jt(k.netHuman))){g.kb+=dt * MM4.BOT_K * (0.85f + 0.3f * (jor(D.kSpd,1)) - 0.15f) * (0.85f + random() * 0.3f);while(g.kb >= 1){g.kb--;g.kt++;}}if((jt(s.bot) && !jt(s.netHuman))){g.sb+=dt * MM4.BOT_S * (0.8f + 0.25f * (jor(D.sSmart,0.8f))) * (0.85f + random() * 0.3f);while(g.sb >= 1){g.sb--;g.st++;}}if(g.t <= 0){mmGrabEnd(g,(g.st >= g.kt ? "surv" : "mike"));}}
        }
        // [zg_v40c_game.js] patch 1
        public static void controlSurvPlayer__1(Surv s, float dt)
        {
if(jt(s.v40held)){s.wantX=s.wantY=0;if(jt(IN.pressed.qte)){s.v40held.st++;}return;}
if(jt(s.v40throw)){s.wantX=s.wantY=0;return;}
{controlSurvPlayer__0(s,dt);return;}
        }
        // [zg_v40c_game.js] patch 1
        public static void controlKillerPlayer__1(Killer k, float dt)
        {
if(jt(k.v40hold)){k.wantX=k.wantY=0;k.ctx=null;if(jt(IN.pressed.qte)){k.v40hold.kt++;}return;}
if(((jt(isMike(k)) && jt(IN.pressed.soul)) && !(((jt(k.search) || k.stun > 0) || k.channel > 0)))){mmSoul(k);}
{controlKillerPlayer__0(k,dt);return;}
        }
        // [zg_v40c_game.js]
        public static void mmUpdate(float dt)
        {
foreach(var k in G.killers){if((!jt(isMike(k)) || jt(k.gone))){continue;}if(k.powCdS > 0){k.powCdS=Mathf.Max(0,k.powCdS - dt);}if(k.v40strike > 0){k.v40strike=Mathf.Max(0,k.v40strike - dt);k.atkCd=Mathf.Max(k.atkCd,k.v40strike);}var S_=k.v40soul;if(!jt(S_)){continue;}S_.t-=dt;if(S_.dash > 0){S_.dash-=dt;}if(S_.dashCd > 0){S_.dashCd-=dt;}S_.br-=dt;k.stepT=1;k.servoT=1;k.stalk=false;S_.near=false;S_.px=(S_.px == null ? k.x : S_.px * 0.9f + k.x * 0.1f);S_.py=(S_.py == null ? k.y : S_.py * 0.9f + k.y * 0.1f);if(S_.exitT >= 0){S_.exitT-=dt;if(S_.br <= 0){mmBreath(k);}if(S_.exitT <= 0){mmSoulEnd(k);}continue;}if((S_.t <= MM4.BREATH_T && S_.br <= 0)){mmBreath(k);}if(S_.t <= 0){S_.exitT=0.01f;}}
mmGrabUpdate(dt);
        }
        // [zg_v40c_game.js]
        public static O_JZ JZ=new O_JZ{LAKE_T=10,LAKE_R=42,PULL_R=64,PULL_STUN=2,LAKE_CD=60,M_CD=40,M_SPD=560,M_RANGE=430,M_SLOW=3,M_F=0.6f,M_BLOCK=3,PICK_R=28};
        // [zg_v40c_game.js]
        public static bool jzLake(Surv s)
        {
var E=g40();
if(jt(s.v40lake)){return jzLakeUse(s);}
if(((((s.abCd > 0 || s.state != "normal") || jt(s.act)) || jt(s.chan)) || jt(s.v40held))){return false;}
var L=new O_L{x=s.x,y=s.y,r=JZ.LAKE_R,by=s,t=0,life=JZ.LAKE_T,gone=false};
E.lakes.Add(L);
s.v40lake=L;
s.invis=JZ.LAKE_T;
s.repairing=null;
if((s == G.you && jt(MG))){closeMinigame("cancel");}
s.abCd=JZ.LAKE_CD;
E.st.lake++;
for(int i=0;i < 8;i++){E.splash.Add(new O_splash_e{x=s.x + rnd(-20,20),y=s.y + rnd(-20,20),t=0,life=0.7f});}
try{AU.noise(0.5f,0.14f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"f",900},{"slide",300},{"q",0.6f}});}catch(System.Exception e){}
foreach(var k in G.killers){if(((jt(k.bot) && jt(k.ai)) && k.ai.tgt == s)){k.ai.state="hunt";k.ai.lastX=s.x + rnd(-90,90);k.ai.lastY=s.y + rnd(-90,90);k.ai.huntT=3;}}
v40Toast(s,"Ты в озере: тебя не видно (до 10 с). «Озеро» ещё раз — «Затянуть», «Действие» — вынырнуть",1800);
return true;
        }
        // [zg_v40c_game.js]
        public static bool jzLakeUse(Surv s)
        {
var L=s.v40lake;
if(!jt(L)){return false;}
var k=((((G.killers.WhereL((k)=>((!jt(k.gone) && !jt(k.v40soul)) && !jt(k.v40dive)))).SelectL((k)=>new[]{k,dxy(k.x,k.y,L.x,L.y)})).WhereL((_p0)=>{var (k,d)=_p0;return d < L.r + JZ.PULL_R;})).SortJ((a,b)=>a[1] - b[1]))[0];
if(!jt(k)){jzLakeExit(s);v40Toast(s,"Рядом никого — ты вынырнул",900);return true;}
var K=k[0];
g40().st.pull++;
for(int i=0;i < 10;i++){g40().splash.Add(new O_splash_e{x=K.x + rnd(-18,18),y=K.y + rnd(-18,18),t=0,life=0.9f});}
if(jt(K.carry)){dropCarried(K,false);}
if(jt(K.v40hold)){mmGrabEnd(K.v40hold,"free");}
var T=jor(STAGE_TGT,KILL_SPAWN);
var p=v40Free(T[0] * TS + 16,T[1] * TS + 16 + TS);
K.channel=0;
K.channelTo=null;
K.x=p.x;
K.y=p.y;
resolve(K);
K.stun=0;
stunKiller(K,JZ.PULL_STUN,s);
if(K.stun < JZ.PULL_STUN * 0.5f){K.stun=Mathf.Max(K.stun,JZ.PULL_STUN * 0.5f);}
if((jt(K.bot) && jt(K.ai))){K.ai.path=null;K.ai.state="patrol";}
msg(s.ch.name + " утянул " + kName(K) + " под воду!","#7fd8ff");
if(jt(v40Hum(K))){v40Toast(K,"Тебя утянули под воду — ты на сцене",1500);}
try{AU.noise(0.8f,0.2f * Mathf.Max(0.3f,vAt(L.x,L.y,600)),new JO{{"f",600},{"slide",120},{"q",0.8f}});}catch(System.Exception e){}
jzLakeExit(s);
return true;
        }
        // [zg_v40c_game.js]
        public static void jzLakeExit(Surv s)
        {
var L=s.v40lake;
s.v40lake=null;
s.invis=0;
if(jt(L)){L.gone=true;L.fade=0.8f;}
s.inv=Mathf.Max(jor(s.inv,0),0.5f);
s.v40wet=15;
        }
        // [zg_v40c_game.js]
        public static bool jzThrow(Surv s)
        {
var E=g40();
if(((((s.state != "normal" || jt(s.act)) || jt(s.chan)) || jt(s.v40held)) || jt(s.v40lake))){return false;}
if(s.v40mach == null){s.v40mach="hand";}
if(s.v40mach != "hand"){v40Toast(s,"Сначала подбери мачете",900);return false;}
if((jor(s.abCdB,0)) > 0){v40Toast(s,"Мачете через " + Mathf.Ceil(s.abCdB) + " с",700);return false;}
var a=s.face;
if(jt(s.bot)){var k=nearestKiller(s);if(jt(k)){a=Mathf.Atan2(k.y - s.y,k.x - s.x) + (random() * 2 - 1) * (jor(jand(G.diff,G.diff.aim),0.1f));}}
E.mach.Add(new O_mach_e{x=s.x + Mathf.Cos(a) * 12,y=s.y + Mathf.Sin(a) * 12,vx=Mathf.Cos(a) * JZ.M_SPD,vy=Mathf.Sin(a) * JZ.M_SPD,d=0,by=s,fly=true,rot=0,a=a});
s.v40mach=null;
s.abCdB=JZ.M_CD;
E.st.mach++;
try{AU.whoosh();}catch(System.Exception e){}
return true;
        }
        // [zg_v40c_game.js]
        public static void jzMachUpdate(float dt)
        {
var E=g40();
foreach(var m in E.mach){if(!jt(m.fly)){continue;}var st=JZ.M_SPD * dt;m.d+=st;m.rot+=dt * 16;var nx=m.x + m.vx * dt;var ny=m.y + m.vy * dt;var tx=Mathf.Floor((float)nx / TS);var ty=Mathf.Floor((float)ny / TS);if(((!jt(inB(tx,ty)) || jt(solidT(tx,ty))) || m.d > JZ.M_RANGE)){m.fly=false;G.fx.Add(new Fx{type="spark",x=m.x,y=m.y,t=0});try{AU.tone(1400,0.08f,"square",0.05f * vAt(m.x,m.y,500));}catch(System.Exception e){}continue;}m.x=nx;m.y=ny;foreach(var k in G.killers){if((((jt(k.gone) || jt(k.v40soul)) || jt(k.v40dive)) || k.channel > 0)){continue;}if(dxy(k.x,k.y,m.x,m.y) < k.r + 10){m.fly=false;k.v40slow=new O_v40slow{t=JZ.M_SLOW,f=JZ.M_F};k.v40block=JZ.M_BLOCK;E.st.machHit++;msg(kName(k) + ": мачете! Медленнее и без умений 3 с","#ffd27a");if(jt(v40Hum(k))){v40Toast(k,"Мачете! −40% скорости и без умений 3 с",1400);if(k == G.you){G.shake=0.4f;G.redFlash=0.3f;}}try{AU.bang(vAt(k.x,k.y,600) * 0.6f);}catch(System.Exception e){}break;}}}
for(var i=jlen(E.mach) - 1;i >= 0;i--){var m=E.mach[i];if(jt(m.fly)){continue;}var s=m.by;if(((!jt(s) || s.state == "dead") || s.state == "escaped")){continue;}if((s.state == "normal" && dxy(s.x,s.y,m.x,m.y) < JZ.PICK_R + s.r)){E.mach.Splice(i,1);s.v40mach="hand";v40Toast(s,"Мачете подобрано",700);try{AU.click();}catch(System.Exception e){}}}
        }
        // [zg_v40c_game.js] patch 2
        public static float useAbility__2(Surv s)
        {
if(jt(isJason(s))){if(jt(s.v40lake)){return jzLakeUse(s);}return jzLake(s);}
if(jt(isArthur(s))){return azKey(s);}
return useAbility__1(s);
        }
        // [zg_v40c_game.js]
        public static O_AZ AZ=new O_AZ{KEY_R=80,LOCK_T=8,PASS_T=6,ARM_R=66,ARM_STUN=2,ARM_CD=60,KEY_CD=45};
        // [zg_v40c_game.js]
        public static float azDoorNear(Surv s)
        {
object bd=null;var bdd=AZ.KEY_R;
foreach(var d in DOORLIST){if(jt(d.broken)){continue;}var dd=dxy(s.x,s.y,d.x * TS + 16,d.y * TS + 16);if(dd < bdd){bdd=dd;bd=d;}}
return bd;
        }
        // [zg_v40c_game.js]
        public static bool azKey(Surv s)
        {
if(((((s.abCd > 0 || s.state != "normal") || jt(s.act)) || jt(s.chan)) || jt(s.v40held))){return false;}
var d=azDoorNear(s);
if(!jt(d)){v40Toast(s,"Рядом нет двери",800);return false;}
d.open=true;
d.v40key=new O_v40key{by=s,t=AZ.PASS_T,side=jor(sign((s.x - (d.x * TS + 16)) * ((jt(d.vert) ? 1 : 0)) + (s.y - (d.y * TS + 16)) * ((jt(d.vert) ? 0 : 1))),1)};
d.v40lock=0;
s.abCd=AZ.KEY_CD;
g40().st.key++;
try{AU.door(vAt(s.x,s.y,500));AU.tone(1200,0.12f,"triangle",0.08f);}catch(System.Exception e){}
v40Toast(s,"Ключ владельца: пройди — дверь запрётся за тобой на 8 с",1500);
return true;
        }
        // [zg_v40c_game.js]
        public static void azKeyUpdate(float dt)
        {
foreach(var d in DOORLIST){if(d.v40lock > 0){d.v40lock-=dt;if(d.v40lock <= 0){d.v40lock=0;}}var K=d.v40key;if(!jt(K)){continue;}K.t-=dt;var s=K.by;var cx=d.x * TS + 16;var cy=d.y * TS + 16;var side=sign((s.x - cx) * ((jt(d.vert) ? 1 : 0)) + (s.y - cy) * ((jt(d.vert) ? 0 : 1)));var occupied=G.surv.ConcatL(G.killers).Any((e)=>(((((e.state == null || e.state == "normal") || e.kind == 'k') && !jt(e.gone)) && Mathf.Abs(e.x - cx) < 16 + e.r) && Mathf.Abs(e.y - cy) < 16 + e.r));if((((jt(side) && side != K.side) && dxy(s.x,s.y,cx,cy) > 40) && !jt(occupied))){d.v40key=null;d.open=false;d.v40lock=AZ.LOCK_T;try{AU.door(vAt(cx,cy,500));AU.tone(300,0.15f,"square",0.08f * vAt(cx,cy,500));}catch(System.Exception e){}v40Toast(s,"Заперто на 8 с",800);}else {if((K.t <= 0 || s.state != "normal")){d.v40key=null;}}}
        }
        // [zg_v40c_game.js]
        public static bool azArm(Surv s)
        {
if(((((s.state != "normal" || jt(s.act)) || jt(s.chan)) || jt(s.v40held)) || jt(s.v40lake))){return false;}
if((jor(s.abCdB,0)) > 0){v40Toast(s,"Железная рука через " + Mathf.Ceil(s.abCdB) + " с",700);return false;}
var k=((G.killers.WhereL((k)=>(((!jt(k.gone) && !jt(k.v40soul)) && ((jt(k.carry) || jt(k.v40hold)) || jt(G.surv.Any((o)=>(jt(o.v38pup) && o.v38pup.k == k))))) && dist(s,k) < AZ.ARM_R + k.r))).SortJ((a,b)=>dist(s,a) - dist(s,b)))[0];
if(!jt(k)){v40Toast(s,"Железная рука бьёт аниматроника, который держит выжившего — подойди ближе",1300);return false;}
if(jt(k.v40hold)){mmGrabEnd(k.v40hold,"free");}
foreach(var o in G.surv){if((jt(o.v38pup) && o.v38pup.k == k)){o.v38pup=null;}}
var had=k.carry;
if(jt(had)){dropCarried(k,true);}
s.v40arm=true;
try{k.stun=0;stunKiller(k,AZ.ARM_STUN,s);}finally{s.v40arm=false;}
if(k.stun < AZ.ARM_STUN * 0.5f){k.stun=AZ.ARM_STUN * 0.5f;}
s.abCdB=AZ.ARM_CD;
g40().st.arm++;
s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);
s.swing=0.3f;
G.fx.Add(new Fx{type="spark",x=k.x,y=k.y,t=0});
try{AU.bang(vAt(k.x,k.y,600));AU.tone(160,0.2f,"square",0.1f);}catch(System.Exception e){}
msg(s.ch.name + " бьёт железной рукой — " + kName(k) + " оглушён!","#ffd27a");
return true;
        }
        // [zg_v40c_game.js]
        public static bool abilBUse(float s)
        {
if(jt(isJason(s))){return jzThrow(s);}
if(jt(isArthur(s))){return azArm(s);}
return false;
        }
        // [zg_v40c_game.js] patch 2
        public static float controlSurvPlayer__2(Surv s, float dt)
        {
if(jt(s.v40lake)){s.wantX=s.wantY=0;s.ctx=null;if(jt(IN.pressed.abl)){jzLakeUse(s);}else {if(jt(IN.pressed.act)){jzLakeExit(s);v40Toast(s,"Вынырнул",600);}}return;}
var r=controlSurvPlayer__1(s,dt);
if(((jt(IN.pressed.ablB) && s.state == "normal") && !jt(MG))){abilBUse(s);}
return r;
        }
        // [zg_v40c_game.js]
        public static O_DZ DZ=new O_DZ{DIVE_T=1.5f,DIVE_R=720,PUD_R=30,PUD_MAX=3,PUD_CD=4,WH_T=4,WH_R=150,WH_PULL=78,WET_T=15,PRINT_T=15,PRINT_DT=0.32f};
        // [zg_v40c_game.js]
        public static float dzTargets(Killer k)
        {
var sp=v40WaterSpots();
var here=v40InWater(k.x,k.y);
var hum=v40Hum(k);
var alive=G.surv.WhereL((s)=>s.state == "normal");
object best=null;float bs=1e18f;
var cap=(jt(jlen(v40WaterRects())) ? DZ.DIVE_R : 1e9f);
foreach(var p in sp){var d=dxy(k.x,k.y,p.x,p.y);if((d < 170 || d > cap)){continue;}var sc=(jt(jlen(alive)) ? Mathf.Min(/*...*/alive.SelectL((s)=>dxy(s.x,s.y,p.x,p.y))) : d);if(jt(hum)){var ad=Mathf.Abs(angDiff(k.face,Mathf.Atan2(p.y - k.y,p.x - k.x)));sc=ad * 420 + Mathf.Abs(d - 480) * 0.4f;}if(sc < bs){bs=sc;best=p;}}
return (jt(here) ? best : null);
        }
        // [zg_v40c_game.js]
        public static bool dzDive(Killer k)
        {
var E=g40();
var w=v40InWater(k.x,k.y);
if(!jt(w)){if(jt(v40Hum(k))){v40Toast(k,"Встань в воду или лужу, чтобы нырнуть",900);}return false;}
var t=dzTargets(k);
if(!jt(t)){if(jt(v40Hum(k))){v40Toast(k,"Нет другой воды в пределах досягаемости",1000);}return false;}
k.v40dive=new O_v40dive{t=DZ.DIVE_T,to=new O_to{x=t.x,y=t.y}};
k.channel=k.channelMax=DZ.DIVE_T;
k.channelTo=new O_channelTo{x=t.x,y=t.y};
E.st.dive++;
if(jt(k.carry)){dropCarried(k,false);}
for(int i=0;i < 8;i++){E.splash.Add(new O_splash_e{x=k.x + rnd(-16,16),y=k.y + rnd(-16,16),t=0,life=0.7f});}
try{AU.noise(0.6f,0.16f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",500},{"slide",160},{"q",0.7f}});}catch(System.Exception e){}
return true;
        }
        // [zg_v40c_game.js]
        public static bool dzWhirl(Killer k)
        {
var E=g40();
E.whirls.Add(new O_whirls_e{x=k.x,y=k.y,r=DZ.WH_R,t=0,life=DZ.WH_T,by=k});
E.st.whirl++;
try{AU.noise(1.2f,0.14f * Mathf.Max(0.3f,vAt(k.x,k.y,600)),new JO{{"f",380},{"slide",900},{"q",1.2f}});}catch(System.Exception e){}
if(jt(v40Hum(k))){v40Toast(k,"Водоворот: 4 с",800);}
return true;
        }
        // [zg_v40c_game.js] patch 7
        public static string v31Power__7(float k)
        {
if(jt(isDrowned(k))){var r=dzDive(k);if(r == "pud"){return "pud";}return r;}
return v31Power__6(k);
        }
        // [zg_v40c_game.js] patch 2
        public static bool killerPower__2(Killer k)
        {
if(jt(isDrowned(k))){if((((((k.powCd > 0 || k.stun > 0) || k.channel > 0) || jt(k.search)) || k.count > 0) || jt(k.gone))){return false;}var r=dzDive(k);if(r == true){k.powCd=k.ch.pow.cd * ((jt(jlen(v40WaterRects())) ? 0.8f : 1));}return !(!jt(r));}
return killerPower__1(k);
        }
        // [zg_v40c_game.js] patch 7
        public static bool killerPower2__7(Killer k)
        {
if(jt(isDrowned(k))){if(((((jor(k.powCd2,0)) > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone))){return false;}var ok=dzWhirl(k);if(jt(ok)){k.powCd2=k.ch.pow2.cd;}return ok;}
return killerPower2__6(k);
        }
        // [zg_v40c_game.js]
        public static void dzUpdate(float dt)
        {
var E=g40();
if(!jt(E.pudInit)){E.pudInit=1;dzSpawnPuddles();}
foreach(var k in G.killers){if(jt(k.v40dive)){k.v40dive.t-=dt;if((k.v40dive.t <= 0 || k.channel <= 0)){k.v40dive=null;for(int i=0;i < 8;i++){E.splash.Add(new O_splash_e{x=k.x + rnd(-16,16),y=k.y + rnd(-16,16),t=0,life=0.8f});}if((jt(k.bot) && jt(k.ai))){k.ai.path=null;}}}}
for(var i=jlen(E.whirls) - 1;i >= 0;i--){var w=E.whirls[i];w.t+=dt;if(w.t >= w.life){E.whirls.Splice(i,1);continue;}foreach(var s in G.surv){if((s.state != "normal" || jt(s.v40lake))){continue;}var d=dxy(s.x,s.y,w.x,w.y);if((d > w.r || d < 14)){continue;}var st=Mathf.Min(d - 12,DZ.WH_PULL * dt);moveEnt(s,((float)(w.x - s.x)) / d * st,((float)(w.y - s.y)) / d * st);s.v40wet=DZ.WET_T;E.st.whirlT+=dt;}}
for(var i=jlen(E.puddles) - 1;i >= 0;i--){var p=E.puddles[i];p.t+=dt;if((jt(p.by) && jt(p.by.gone))){E.puddles.Splice(i,1);}}
var dr=G.killers.Any(isDrowned);
foreach(var s in G.surv){if((s.state != "normal" && s.state != "downed")){continue;}if(jt(v40InWater(s.x,s.y))){s.v40wet=DZ.WET_T;}if(s.v40wet > 0){s.v40wet-=dt;if(((jt(dr) && jt(s.moving)) && s.state == "normal")){s.v40pt=(jor(s.v40pt,0)) - dt;if(s.v40pt <= 0){s.v40pt=DZ.PRINT_DT;s.v40foot=!jt(s.v40foot);var a=s.face + PI / 2f * ((jt(s.v40foot) ? 1 : -1));E.prints.Add(new O_prints_e{x=s.x + Mathf.Cos(a) * 4,y=s.y + Mathf.Sin(a) * 4,a=s.face,t=0});E.st.wetPrints++;if(jlen(E.prints) > 70){jshift(E.prints);}}}}}
for(var i=jlen(E.prints) - 1;i >= 0;i--){E.prints[i].t+=dt;if(E.prints[i].t > DZ.PRINT_T){E.prints.Splice(i,1);}}
        }
        // [zg_v40c_game.js]
        public static void dzSpawnPuddles()
        {
var E=g40();
if(!jt(G.killers.Any(isDrowned))){return;}
if(jt(jlen(v40WaterRects()))){jlen(E.puddles)=0;return;}
var ks=KILL_SPAWN;var pts=new List<object>();
var sp=SURV_SPAWN.SelectL((_p0)=>{var (x,y)=_p0;return new JO{{"x",x * TS + 16},{"y",y * TS + 16}};});
for(int tries=0;(tries < 400 && jlen(pts) < 4);tries++){var f=randomFloor();if(!jt(f)){continue;}var (tx,ty)=f;if((((!jt(inB(tx,ty)) || tiles[(int)(I(tx,ty))] != 0) || jt(objAt[(int)(I(tx,ty))])) || jt(solidT(tx,ty)))){continue;}float open=0;foreach(var (dx,dy) in new[]{new float[]{1,0},new float[]{-1,0},new float[]{0,1},new float[]{0,-1}}){if(((jt(inB(tx + dx,ty + dy)) && tiles[(int)(I(tx + dx,ty + dy))] == 0) && !jt(solidT(tx + dx,ty + dy)))){open++;}}if(open < 3){continue;}var x=tx * TS + 16;var y=ty * TS + 16;if(jt(pts.Any((p)=>dxy(p.x,p.y,x,y) < TS * 9))){continue;}if(jt(sp.Any((p)=>dxy(p.x,p.y,x,y) < TS * 4))){continue;}if(jt(inStage(x,y))){continue;}var path=findPath(ks[0],ks[1],tx,ty,true);if((!jt(path) || !jt(jlen(path)))){continue;}pts.Add(new JO{{"x",x},{"y",y}});}
jlen(E.puddles)=0;
foreach(var p in pts){E.puddles.Add(new O_puddles_e{x=p.x,y=p.y,r=DZ.PUD_R + 6,t=0,by=null,map=1});}
        }
        // [zg_v40c_game.js]
        public static void v40GameUpdate(float dt)
        {
var E=g40();
foreach(var k in G.killers){if(jt(k.v40slow)){k.v40slow.t-=dt;if(k.v40slow.t <= 0){k.v40slow=null;}}if(k.v40block > 0){k.v40block=Mathf.Max(0,k.v40block - dt);}}
foreach(var s in G.surv){if(s.abCdB > 0){s.abCdB=Mathf.Max(0,s.abCdB - dt);}if(s.v40scare > 0){s.v40scare-=dt;}if(jt(s.v40throw)){var T=s.v40throw;T.t-=dt;moveEnt(s,T.vx * dt,T.vy * dt);T.vx*=0.9f;T.vy*=0.9f;foreach(var o in G.surv){if(((o == s || o.state != "normal") || jt(T.hit.Contains(o)))){continue;}if(dist(o,s) < o.r + s.r + 4){T.hit.Add(o);foreach(var z in new[]{o,s}){z.v38slow=new O_v38slow{t=MM4.THROW_SLOW,f=0.72f};}msg(s.ch.name + " врезался в " + o.ch.name + " — оба замедлены на 30 с","#ffb070");G.fx.Add(new Fx{type="dust",x=o.x,y=o.y,t=0});}}if((T.t <= 0 || s.state != "normal")){s.v40throw=null;}}if(jt(s.v40lake)){var L=s.v40lake;L.t+=dt;s.invis=Mathf.Max(0.05f,L.life - L.t);L.x=s.x;L.y=s.y;if((L.t >= L.life || s.state != "normal")){jzLakeExit(s);if(s.state == "normal"){v40Toast(s,"Пришлось вынырнуть",800);}}}}
for(var i=jlen(E.lakes) - 1;i >= 0;i--){var L=E.lakes[i];if(jt(L.gone)){L.fade-=dt;if(L.fade <= 0){E.lakes.Splice(i,1);}}}
for(var i=jlen(E.splash) - 1;i >= 0;i--){var p=E.splash[i];p.t+=dt;if(p.t > p.life){E.splash.Splice(i,1);}}
mmUpdate(dt);
jzMachUpdate(dt);
azKeyUpdate(dt);
dzUpdate(dt);
        }
        // [zg_v40c_game.js] patch 7
        public static void v33Update__7(float dt)
        {
v33Update__6(dt);
try{v40GameUpdate(dt);}catch(System.Exception e){console.error("v40 update",e);}
        }
        // [zg_v40c_game.js]
        public static bool v40BotMike(Killer k, float dt)
        {
var ai=k.ai;
if(jt(k.v40hold)){k.wantX=k.wantY=0;return true;}
var S_=k.v40soul;
var alive=G.surv.WhereL((s)=>(s.state == "normal" && !jt(s.v40lake)));
if(jt(S_)){if(S_.exitT >= 0){k.wantX=k.wantY=0;return true;}var t=(alive.SortJ((a,b)=>dist(k,a) - dist(k,b)))[0];if(!jt(t)){mmSoul(k);return true;}var d=dist(k,t);var a=Mathf.Atan2(t.y - k.y,t.x - k.x);k.wantX=Mathf.Cos(a);k.wantY=Mathf.Sin(a);k.face=a;if((d > 320 && S_.dashCd <= 0)){mmSoulDash(k);}var hidden=(!jt(los(t.x,t.y,k.x,k.y)) || Mathf.Abs(angDiff(t.face,a + PI)) > 1.3f);if((((d < 120 && jt(hidden)) || d < 55) || S_.t < 1.6f)){mmSoul(k);if((jt(ai) && d < 260)){ai.state="chase";ai.tgt=t;ai.path=null;}}return true;}
if(((k.stun > 0 || k.channel > 0) || jt(k.carry))){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
var d=(jt(t) ? dist(k,t) : 1e9f);
if(((((jt(t) && (jor(k.powCd3,0)) <= 0) && !jt(k.stalk)) && d < k.r + t.r + MM4.GRAB_R - 2) && (t.v40scare > 0 || random() < dt * 4))){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);if(jt(killerPower3(k))){return true;}}
if((((((!jt(t) && (jor(k.powCdS,0)) <= 0) && G.t > 12) && (jor(ai.noSeeT,0)) > 2.5f) && jt(jlen(alive))) && random() < dt * 0.6f)){if(jt(mmSoul(k))){return true;}}
return false;
        }
        // [zg_v40c_game.js]
        public static bool v40BotDrowned(Killer k, float dt)
        {
var ai=k.ai;
if((jt(k.v40dive) || k.channel > 0)){return true;}
if(k.stun > 0){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
var d=(jt(t) ? dist(k,t) : 1e9f);
if(((jor(k.powCd2,0)) <= 0 && !jt(k.carry))){var n=jlen(G.surv.WhereL((s)=>jand(((s.state == "normal" && !jt(s.v40lake)) && dist(k,s) < DZ.WH_R * 0.8f),los(k.x,k.y,s.x,s.y))));if(((n >= 1 && ((jt(t) && d < 120) || n >= 2)) && random() < dt * 1.6f)){killerPower2(k);return false;}}
if(((k.powCd <= 0 && !jt(k.carry)) && jt(v40InWater(k.x,k.y)))){if(((jt(t) && d > 260) || (!jt(t) && (jor(ai.noSeeT,0)) > 1.5f))){if((random() < dt * 2 && jt(killerPower(k)))){return true;}}}
if((((((!jt(t) && !jt(k.carry)) && k.powCd <= 0) && (jor(ai.noSeeT,0)) > 2.5f) && !jt(v40InWater(k.x,k.y))) && (jor(ai.v40wT,0)) < G.t)){ai.v40wT=G.t + 5;var sp=(v40WaterSpots().SortJ((a,b)=>dxy(a.x,a.y,k.x,k.y) - dxy(b.x,b.y,k.x,k.y)))[0];if((jt(sp) && dxy(sp.x,sp.y,k.x,k.y) < 1300)){ai.state="investigate";ai.invX=sp.x;ai.invY=sp.y;ai.invT=4;ai.path=null;}}
if(((((!jt(t) && !jt(k.carry)) && jt(G.v40)) && jt(jlen(G.v40.prints))) && (jor(ai.v40pT,0)) < G.t)){ai.v40pT=G.t + 2.5f;var p=((G.v40.prints.WhereL((p)=>(p.t < 8 && dxy(p.x,p.y,k.x,k.y) < 650))).SortJ((a,b)=>a.t - b.t))[0];if(jt(p)){ai.state="investigate";ai.invX=p.x + Mathf.Cos(p.a) * 60;ai.invY=p.y + Mathf.Sin(p.a) * 60;ai.invT=3;ai.path=null;}}
return false;
        }
        // [zg_v40c_game.js] patch 6
        public static bool botKillerV31__6(Killer k, float dt)
        {
if((jt(isMike(k)) && jt(v40BotMike(k,dt)))){return true;}
if((jt(isDrowned(k)) && jt(v40BotDrowned(k,dt)))){return true;}
if((jt(k.v40hold) || jt(k.v40soul))){return true;}
return botKillerV31__5(k,dt);
        }
        // [zg_v40c_game.js]
        public static bool v40BotSurv(Surv s, float dt)
        {
if((jt(s.v40held) || jt(s.v40throw))){s.wantX=s.wantY=0;return true;}
var ai=s.ai;
if((!jt(ai) || s.state != "normal")){return false;}
var k=nearestKiller(s);
var dk=(jt(k) ? dist(s,k) : 1e9f);
var seeK=(jt(k) ? killerVisibleTo(s,k) : false);
var D=jor(G.diff,new JO{});
if(jt(isJason(s))){if(s.v40mach == null){s.v40mach="hand";}if(jt(s.v40lake)){var L=s.v40lake;s.wantX=s.wantY=0;var near=G.killers.Any((q)=>((!jt(q.gone) && !jt(q.v40soul)) && dxy(q.x,q.y,L.x,L.y) < L.r + JZ.PULL_R - 6));if((jt(near) && random() < dt * 3 * (jor(D.sSmart,0.8f)))){jzLakeUse(s);return true;}if((L.t > 6 && (!jt(k) || dk > 340))){jzLakeExit(s);return true;}return true;}if(((((s.abCd <= 0 && jt(k)) && jt(seeK)) && dk < 130) && random() < dt * 2.5f * (jor(D.sSmart,0.8f)))){if(jt(jzLake(s))){return true;}}if(((((((((s.v40mach == "hand" && (jor(s.abCdB,0)) <= 0) && jt(k)) && jt(seeK)) && dk > 70) && dk < JZ.M_RANGE - 40) && !jt(k.v40soul)) && jt(clearPath(s.x,s.y,k.x,k.y,4))) && random() < dt * 1.8f * (jor(D.sSmart,0.8f)))){jzThrow(s);return false;}if((s.v40mach != "hand" && ((!jt(k) || dk > 280) || !jt(seeK)))){var m=jand(G.v40,G.v40.mach.Find1((m)=>(!jt(m.fly) && m.by == s)));if((jt(m) && dxy(s.x,s.y,m.x,m.y) < 700)){ai.repairGen=null;aiGo(s,m.x,m.y,dt);return true;}}}
if(jt(isArthur(s))){var ally=G.killers.Find1((q)=>((!jt(q.gone) && (jt(q.carry) || jt(q.v40hold))) && dist(s,q) < 260));if((jt(ally) && (jor(s.abCdB,0)) <= 0)){if(dist(s,ally) < AZ.ARM_R + ally.r - 6){azArm(s);return true;}ai.repairGen=null;s.sprint=true;aiGo(s,ally.x,ally.y,dt);return true;}if((((((s.abCd <= 0 && jt(k)) && jt(seeK)) && dk < 190) && jt(azDoorNear(s))) && random() < dt * 2 * (jor(D.sSmart,0.8f)))){azKey(s);}}
return false;
        }
        // [zg_v40c_game.js] patch 7
        public static void botSurv__7(float s, float dt)
        {
try{if((jt(s) && jt(v40BotSurv(s,dt)))){return;}}catch(System.Exception e){console.error("v40 bot",e);}
{botSurv__6(s,dt);return;}
        }
        // [zg_v40c_game.js] patch 6
        public static void setupButtons__6(float role)
        {
setupButtons__5(role);
try{var ch=((jt(G) && jt(G.you)) ? G.you.ch : null);if(!jt(ch)){return;}void setB(string id,string name,string ic,string label){var el=S_(id);BTN_NAME[id]=name;el.querySelector("svg").outerHTML=SVG[ic];el.querySelector("span").textContent=label;el.dataset.def=label;el.classList.remove("hidden");}if((role == "s" && jt(ch.abilB))){setB("b5","ablB",(ch.id == "jason" ? "machete" : "iarm"),ch.abilB.name);((S_("b6")).classList).add("hidden");if(ch.id == "jason"){setB("b3","abl","lake",ch.abil.name);}if(ch.id == "arthur"){setB("b3","abl","okey",ch.abil.name);}}if((role == "k" && ch.id == "drowned")){setB("b3","pow","dive",ch.pow.name);setB("b5","pow2","whirl",ch.pow2.name);}}catch(System.Exception e){console.error(e);}
        }
        // [zg_v40c_game.js] patch 7
        public static void updateButtons__7()
        {
updateButtons__6();
if((!jt(G) || !jt(G.you))){return;}
var Y=G.you;
void set(string id,string label,float cd,float off,float hot){var el=S_(id);var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
if((G.role == 's' && jt(Y.ch.abilB))){var cb=jor(Y.abCdB,0);var noM=((jt(isJason(Y)) && Y.v40mach != "hand") && Y.v40mach != null);set("b5",(jt(noM) ? "Подбери мачете" : Y.ch.abilB.name),(float)cb / Y.ch.abilB.cd,jor(jor(cb > 0,noM),Y.state != "normal"),((cb <= 0 && !jt(noM)) && Y.state == "normal"));if(jt(Y.v40lake)){set("b3","Затянуть",0,false,true);set("b1","Вынырнуть",0,false,true);}}
if((G.role == 'k' && jt(isMike(Y)))){var S_=Y.v40soul;if(jt(S_)){set("b2",(S_.exitT >= 0 ? "Возвращаюсь…" : "Вернуться " + Mathf.Ceil(S_.t)),0,S_.exitT >= 0,true);set("b1","Рывок",(float)S_.dashCd / MM4.DASH_CD,S_.dashCd > 0,S_.dashCd <= 0);}else {set("b2","???",((float)(jor(Y.powCdS,0))) / MM4.SOUL_CD,((jor(Y.powCdS,0)) > 0 || !(!jt(Y.carry))),(!((jor(Y.powCdS,0)) > 0) && !jt(Y.carry)));}set("b6",(jt(Y.v40hold) ? "Держу!" : "Схватить"),((float)(jor(Y.powCd3,0))) / MM4.GRAB_CD,(((jor(Y.powCd3,0)) > 0 || !(!jt(Y.carry))) || !(!jt(S_))),((!((jor(Y.powCd3,0)) > 0) && !jt(Y.carry)) && !jt(S_)));}
v40Qte();
        }
        // [zg_v40c_game.js] patch 7
        public static string v31KillerStatus__7(Ent Y)
        {
if(Y.v40block > 0){return "Мачете: умения заблокированы " + Mathf.Ceil(Y.v40block) + " с";}
if(jt(isMike(Y))){if(jt(Y.v40soul)){return "ДУША: " + Mathf.Ceil(Y.v40soul.t) + " с · сквозь стены · тебя никто не видит";}if(jt(Y.v40hold)){return "Держишь за горло! Жми кнопки на экране";}}
if(jt(isDrowned(Y))){var w=v40InWater(Y.x,Y.y);return ((jt(w) ? "В воде: +10% скорости · «Нырок» готов к прыжку" : "Нырок: встань в воду или лужу")) + " · мокрые следы видишь только ты";}
return v31KillerStatus__6(Y);
        }
        // [zg_v40c_game.js]
        public static void v40Qte()
        {
var ov=S_("qteOv");
var Y=jand(G,G.you);
var g=jand(Y,jor(Y.v40held,Y.v40hold));
if((!jt(g) || jt(G.over))){if((jt(ov) && !jt(ov.classList.contains("hidden")))){ov.classList.add("hidden");}return;}
if(!jt(ov)){ov=document.createElement("div");ov.id="qteOv";ov.className="hidden";ov.style.cssText="position:fixed;inset:0;z-index:40;pointer-events:none";ov.innerHTML="<div id=\"qteTx\" style=\"position:absolute;left:0;right:0;top:12%;text-align:center;font:bold 18px sans-serif;color:#fff;text-shadow:0 2px 6px #000\"></div><button id=\"qteBtn\" style=\"position:absolute;width:76px;height:76px;border-radius:50%;border:3px solid #fff;background:radial-gradient(#ff5a5a,#8a0a10);color:#fff;font:bold 15px sans-serif;pointer-events:auto;touch-action:none;box-shadow:0 0 18px #f44\">ЖМИ!</button>";document.body.appendChild(ov);var b=ov.querySelector("#qteBtn");b.addEventListener("pointerdown",(e)=>{e.preventDefault();e.stopPropagation();IN.pressed.qte=true;vib(20);try{AU.click();}catch(System.Exception x){}v40QteMove();});}
if(jt(ov.classList.contains("hidden"))){ov.classList.remove("hidden");v40QteMove();}
var mine=(jt(Y.v40held) ? g.st : g.kt);var his=(jt(Y.v40held) ? g.kt : g.st);
(S_("qteTx")).textContent=((jt(Y.v40held) ? "Майкл держит за горло! " : "Держи! ")) + "Ты " + mine + " : " + his + " · " + jfixed(Mathf.Max(0,g.t),1) + " с";
        }
        // [zg_v40c_game.js]
        public static void v40QteMove()
        {
var b=S_("qteBtn");
if(!jt(b)){return;}
var w=innerWidth;var h=innerHeight;
b.style.left=jround(rnd(w * 0.12f,w * 0.88f - 76)) + "px";
b.style.top=jround(rnd(h * 0.25f,h * 0.85f - 76)) + "px";
        }
        // [zg_v40c_game.js] patch 3
        public static void endRound__3()
        {
var ov=S_("qteOv");
if(jt(ov)){ov.classList.add("hidden");}
{endRound__2();return;}
        }
        // [zg_v40c_game.js]
        public static void v40Water(Cv c, float x, float y, float r, float t, float a)
        {
c.save();
c.globalAlpha=a;
var g=c.createRadialGradient(x,y,r * 0.1f,x,y,r);
g.addColorStop(0,"#1f6a8a");
g.addColorStop(0.75f,"#174a66");
g.addColorStop(1,"rgba(20,60,80,0)");
c.fillCol=g;
c.beginPath();
c.arc(x,y,r,0,TAU);
c.fill();
c.strokeCol="rgba(190,240,255,.35)";
c.lineWidth=1.2f;
for(int i=0;i < 3;i++){var rr=(t * 14 + i * r / 3f) % r;c.globalAlpha=a * (1 - (float)rr / r) * 0.8f;c.beginPath();c.ellipse(x,y,rr,rr * 0.8f,0,0,TAU);c.stroke();}
c.restore();
        }
        // [zg_v40c_game.js] patch 1
        public static void drawV31World__1(Cv c, float t, float inView, Ent V)
        {
drawV31World__0(c,t,inView,V);
var E=jand(G,G.v40);
if(!jt(E)){return;}
foreach(var p in E.puddles){if(!jt(inView(p.x,p.y,40))){continue;}v40Water(c,p.x,p.y,p.r,t,0.85f);c.fillCol="rgba(160,230,255,.25)";c.beginPath();c.ellipse(p.x - p.r * 0.3f,p.y - p.r * 0.3f,p.r * 0.25f,p.r * 0.12f,-0.5f,0,TAU);c.fill();}
foreach(var L in E.lakes){if(!jt(inView(L.x,L.y,60))){continue;}var a=(jt(L.gone) ? Mathf.Max(0,(float)L.fade / 0.8f) : Mathf.Min(1,(float)L.t / 0.3f));v40Water(c,L.x,L.y,L.r + 6,t,a);c.strokeCol="rgba(120,90,60," + 0.5f * a + ")";c.lineWidth=3;c.beginPath();c.arc(L.x,L.y,L.r + 4,0,TAU);c.stroke();if(!jt(L.gone)){for(int i=0;i < 3;i++){var ph=(t * 1.3f + i * 0.33f) % 1;c.fillCol="rgba(220,250,255," + 0.6f * (1 - ph) + ")";c.beginPath();c.arc(L.x + Mathf.Sin(i * 2.1f + t) * 8,L.y - ph * 10 + Mathf.Cos(i * 1.7f) * 6,1.5f + ph * 2,0,TAU);c.fill();}if((jt(V) && V.kind == 's')){c.fillCol="rgba(232,228,216,.35)";c.beginPath();c.ellipse(L.x,L.y,6,8,0,0,TAU);c.fill();}}}
foreach(var w in E.whirls){if(!jt(inView(w.x,w.y,w.r))){continue;}var a=Mathf.Min(1,(float)w.t / 0.3f,((float)(w.life - w.t)) / 0.4f);c.save();c.translate(w.x,w.y);c.globalAlpha=a * 0.85f;var g=c.createRadialGradient(0,0,4,0,0,w.r);g.addColorStop(0,"#05141c");g.addColorStop(0.5f,"rgba(20,80,110,.55)");g.addColorStop(1,"rgba(20,80,110,0)");c.fillCol=g;c.beginPath();c.arc(0,0,w.r,0,TAU);c.fill();c.strokeCol="rgba(170,235,255,.5)";c.lineWidth=2;for(int i=0;i < 5;i++){c.beginPath();for(int s=0;s < 30;s++){var f=s / 30f;var ang=t * -4 + i * TAU / 5f + f * 5;var rr=w.r * (1 - f) * 0.95f;var px=Mathf.Cos(ang) * rr;var py=Mathf.Sin(ang) * rr * 0.85f;if(jt(s)){c.lineTo(px,py);}else{c.moveTo(px,py);}}c.stroke();}c.restore();}
foreach(var m in E.mach){if(!jt(inView(m.x,m.y,30))){continue;}c.save();c.translate(m.x,m.y);c.rotate((jt(m.fly) ? m.rot : m.a + 0.6f));if(!jt(m.fly)){c.fillCol="rgba(255,230,150,.16)";c.beginPath();c.arc(0,0,14,0,TAU);c.fill();}c.fillCol="#3a2414";c.fillRect(-10,-2,7,4);c.fillCol="#c8ccd2";c.beginPath();c.moveTo(-3,-2.5f);c.lineTo(13,-1.5f);c.quadraticCurveTo(15,1,12,2.5f);c.lineTo(-3,2.5f);c.closePath();c.fill();c.fillCol="rgba(255,255,255,.6)";c.fillRect(-1,-1.6f,12,0.8f);c.restore();}
foreach(var p in E.splash){var f=(float)p.t / p.life;c.fillCol="rgba(200,240,255," + 0.7f * (1 - f) + ")";c.beginPath();c.arc(p.x,p.y - f * 10,1.5f + f * 2,0,TAU);c.fill();}
        }
        // [zg_v40c_game.js] patch 2
        public static void crossTint__2(Cv c, float inView)
        {
crossTint__1(c,inView);
if((!jt(G) || !jt(G.v40))){return;}
var V=G.you;
if(!jt(V)){return;}
var t=G.t;
if(jt(isDrowned(V))){foreach(var p in G.v40.prints){if(!jt(inView(p.x,p.y,10))){continue;}var a=0.65f * (1 - (float)p.t / DZ.PRINT_T);c.save();c.translate(p.x,p.y);c.rotate(p.a);c.fillCol="rgba(120,255,224," + jfixed(a,3) + ")";c.beginPath();c.ellipse(0,0,4.5f,2.6f,0,0,TAU);c.fill();c.beginPath();c.arc(4.2f,0,1.8f,0,TAU);c.fill();c.restore();}}
if(((jt(isArthur(V)) && V.state != "dead") && V.state != "escaped")){var g=nearestBy(G.gens,V,1e9f,(g)=>!jt(g.done));if(jt(g)){var a=0.45f + 0.3f * Mathf.Sin(t * 3);c.strokeCol="rgba(127,184,255," + a + ")";c.lineWidth=2.5f;c.setLineDash(new float[]{5,4});c.beginPath();c.arc(g.x,g.y,24,0,TAU);c.stroke();c.setLineDash(new List<object>());c.fillCol="rgba(127,184,255," + a + ")";c.font="bold 10px sans-serif";c.textAlign="center";c.fillText("Я строил его",g.x,g.y - 30);}}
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
if(jt(S_)){c.fillCol="rgba(232,236,244,.8)";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText((S_.exitT >= 0 ? "…" : Mathf.Ceil(S_.t) + " с"),x,y - 20);}
        }
        // [zg_v40c_game.js] patch 2
        public static void drawKillTop__2(Cv c, Killer k, float t)
        {
if(jt(k.v40soul)){var V=viewEnt();if(V == k){drawSoulTop(c,k,t);}return;}
drawKillTop__1(c,k,t);
if(jt(k.v40hold)){var s=k.v40hold.s;if(jt(s)){c.strokeCol="rgba(255,90,90,.7)";c.lineWidth=2;c.setLineDash(new float[]{3,3});c.beginPath();c.arc(s.x,s.y,s.r + 6,0,TAU);c.stroke();c.setLineDash(new List<object>());}}
if(k.v40block > 0){c.save();c.translate(k.x + 12,k.y - 16);c.rotate(0.7f);c.fillCol="#c8ccd2";c.fillRect(-1,-9,2.5f,12);c.fillCol="#3a2414";c.fillRect(-1.5f,3,3.5f,5);c.restore();}
        }
        // [zg_v40c_game.js] patch 3
        public static void drawSurvTop__3(Cv c, Surv s, float t)
        {
if(jt(s.v40lake)){var V=viewEnt();if(((jt(V) && V.kind == 'k') && V != s)){return;}c.save();c.globalAlpha=0.55f;c.fillCol="#e8e4d8";c.beginPath();c.ellipse(s.x,s.y,6.5f,8,0,0,TAU);c.fill();c.restore();return;}
drawSurvTop__2(c,s,t);
if(jt(s.v40held)){c.strokeCol="rgba(255,60,60,.8)";c.lineWidth=2;c.beginPath();c.arc(s.x,s.y,s.r + 3,0,TAU);c.stroke();}
if(s.v40scare > 0){c.fillCol="#e8ecf4";c.font="bold 12px sans-serif";c.textAlign="center";c.fillText("!!",s.x,s.y - 22);}
if((jt(s.v40choke) && s.state == "downed")){c.fillCol="#ff8a8a";c.font="bold 9px sans-serif";c.textAlign="center";c.fillText("задыхается " + Mathf.Ceil(s.bleed),s.x,s.y - 24);}
        }
        public static void __init_zg_v40c_game_js()
        {
            try{foreach(var fn in new string[]{"killerPower","killerPower2","killerPower3"}){var o=window[fn];window[fn]=(k)=>{if((jt(k) && k.kind == 'k')){if(k.v40block > 0){if(jt(v40Hum(k))){v40Toast(k,"Умения заблокированы мачете: " + Mathf.Ceil(k.v40block) + " с",800);}return;}if(((jt(k.v40soul) || jt(k.v40hold)) || jt(k.v40dive))){return;}}{o(k,s);return;}};}}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(KMAP.michael)){var M=KMAP.michael;M.pow=new O_pow{name="Слежка",cd=1.5f,desc="Включается и выключается кнопкой. Пока следишь, идёшь на 20% медленнее и шкала «Зла» наполняется, пока выжившие у тебя в конусе зрения. Во время слежки тебя нельзя оглушить, а удар превращается в короткий рывок с ударом — это единственный рывок Майкла, кроме рывка души."};M.pow2=new O_pow2{name="Зло во плоти",cd=1,desc="Доступно, когда шкала «Зла» полна. 15 секунд: +15% к скорости, удары перезаряжаются на 40% быстрее и сразу роняют выжившего."};M.pow3=new O_pow3{name="Схватить",cd=MM4.GRAB_CD,desc="Хватает выжившего перед собой за горло. 6 секунд оба жмут кнопки, которые появляются в случайных местах экрана. Пока держит, Майкла нельзя оглушить. Выживший победил — Майкл отшвыривает его (если тот врежется в другого выжившего, оба замедлены на 30 с). Победил Майкл: у стены — выживший падает, и его нельзя отнести на сцену (поднять могут свои); вдали от стены — падает и задыхается, через 10 с погибнет, если друг не поможет (2 с)."};M.powS=new O_powS{name="???",cd=MM4.SOUL_CD,desc="Чёрная душа выходит из тела, тело исчезает. До 20 секунд Майкла не видит никто, он проходит сквозь стены и может делать рывок. Нажми ещё раз — вернуться раньше. Перед возвращением слышно тяжёлое дыхание. Выход из-за угла или из-за стены рядом с выжившим — «Испуг»: выживший оцепенеет на 5 секунд."};M.pas="«Он всегда встаёт»: любые оглушения длятся вдвое короче. Обычного рывка у Майкла нет.";M.spd=0.95f;}}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.km=new O_km{b1=new List<string>{"atk","knife","Удар"},b2=new List<string>{"soul","soul","???"},b3=new List<string>{"pow","stalk","Слежка"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","eye2","Зло"},b6=new List<string>{"pow3","throat","Схватить"}};}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.soul="<svg viewBox=\"0 0 24 24\"><path d=\"M12 2c4 0 6 3.5 6 7.5 0 3-1.5 5-1 7.5.4 2 1.8 3 1.8 3s-2.2.6-3.6-.8c-.6 1.3-2 2-3.2 2s-2.6-.7-3.2-2C7.4 20.6 5.2 20 5.2 20s1.4-1 1.8-3c.5-2.5-1-4.5-1-7.5C6 5.5 8 2 12 2z\" fill=\"#111\" stroke=\"#cfd4e0\" stroke-width=\"1.2\"/><circle cx=\"9.6\" cy=\"9\" r=\"1.2\" fill=\"#e8ecf4\"/><circle cx=\"14.4\" cy=\"9\" r=\"1.2\" fill=\"#e8ecf4\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.throat="<svg viewBox=\"0 0 24 24\"><path d=\"M5 14c0-4 3-7 7-7s7 3 7 7\" fill=\"none\" stroke=\"#e8e4da\" stroke-width=\"2\"/><path d=\"M6 14c1.5 2 3.5 3 6 3s4.5-1 6-3\" fill=\"none\" stroke=\"#e8e4da\" stroke-width=\"1.5\"/><path d=\"M3 9l4 3M21 9l-4 3M8 4l2 4M16 4l-2 4\" stroke=\"#c8202a\" stroke-width=\"1.6\" stroke-linecap=\"round\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{if(jt(HMAP.jason)){var J=HMAP.jason;J.abil=new O_abil{name="Озеро",cd=JZ.LAKE_CD,desc="Под ногами разливается озеро, Джейсон уходит под воду до 10 секунд: его не видно, аниматроники не могут войти в воду. Нажми ещё раз — «Затянуть»: аниматроник ближе ~2 клеток утянут под воду, оглушён на 2 с и выброшен на сцену. «Действие» — вынырнуть."};J.abilB=new O_abilB{name="Мачете",cd=JZ.M_CD,desc="Бросает мачете прямо перед собой. Попадание: аниматроник замедлен на 3 с и не может пользоваться умениями. Мачете остаётся на полу — его надо подобрать, чтобы бросить снова."};J.pas="Боец: выдерживает 3 удара вместо 2 и дольше держит двери. Вода — его стихия.";J.desc="Гость из лагеря у озера. В этот раз он на стороне выживших: молчит, ходит медленно, прячется в воде, утягивает аниматроников на дно и метко бросает мачете. Без крови — только хоккейная маска и упрямство.";J.title="Боец · гость из лагеря у озера";}}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.lake="<svg viewBox=\"0 0 24 24\"><ellipse cx=\"12\" cy=\"15\" rx=\"10\" ry=\"5\" fill=\"#2a7aa8\"/><path d=\"M5 14c2-1 4 1 6 0s4-1 6 0\" stroke=\"#bfefff\" stroke-width=\"1.4\" fill=\"none\"/><path d=\"M12 3v8M9 8l3 3 3-3\" stroke=\"#e8e4d8\" stroke-width=\"1.8\" fill=\"none\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.machete="<svg viewBox=\"0 0 24 24\"><path d=\"M3 21l3-3 2 2-3 3z\" fill=\"#5a3a20\"/><path d=\"M7 17L20 3c1.5 3-.5 7-4 10l-7 6z\" fill=\"#c8ccd2\"/><path d=\"M9 17L19 6\" stroke=\"#fff\" stroke-width=\".8\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.okey="<svg viewBox=\"0 0 24 24\"><circle cx=\"7\" cy=\"12\" r=\"4\" fill=\"none\" stroke=\"#ffd27a\" stroke-width=\"2.2\"/><path d=\"M11 12h10M17 12v4M20 12v3\" stroke=\"#ffd27a\" stroke-width=\"2.2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.iarm="<svg viewBox=\"0 0 24 24\"><path d=\"M4 18l6-6 3 3-6 6z\" fill=\"#8a96a8\"/><rect x=\"11\" y=\"5\" width=\"8\" height=\"8\" rx=\"2\" fill=\"#b8c4d4\"/><path d=\"M12 7h6M12 9h6M12 11h6\" stroke=\"#5a6678\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.dive="<svg viewBox=\"0 0 24 24\"><circle cx=\"12\" cy=\"8\" r=\"5\" fill=\"#6a8a7a\" stroke=\"#b8743a\" stroke-width=\"1.5\"/><circle cx=\"12\" cy=\"8\" r=\"2.4\" fill=\"#7fffe0\"/><path d=\"M2 17c3-2 5 2 8 0s5-2 8 0 3 1 4 0\" stroke=\"#7fd8ff\" stroke-width=\"1.8\" fill=\"none\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.whirl="<svg viewBox=\"0 0 24 24\"><path d=\"M12 12m-1 0a1 1 0 1 1 2 0a3 3 0 1 1-5-2a5 5 0 1 1 8 5a7 7 0 1 1-11-7\" stroke=\"#7fd8ff\" stroke-width=\"1.8\" fill=\"none\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
