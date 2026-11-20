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
        // [zb_v373.js]
        public static O_E1L E1L=new O_E1L{CD=40,CROUCH=0.5f,SPD=640,RANGE=jround(MW * TS / 2f),FREE=560,REC=0.7f};
        // [zb_v373.js]
        public static O_E1S E1S=new O_E1S{DUR=5,CD=24,STEP=0.24f,LIFE=14,FEAR_R=430};
        // [zb_v373.js]
        public static O_E1B E1B=new O_E1B{R=22};
        // [zb_v373.js]
        public static O_E1BOT E1BOT=new O_E1BOT{bite=0.35f,biteD=0.15f,biteC=0.05f,leap=0.3f,spr=0.7f};
        // [zb_v373.js]
        public static float e1G()
        {
if(!jt(G.e1)){G.e1=new O_e1{prints=new List<O_prints_e>{}};}
return G.e1;
        }
        // [zb_v373.js]
        public static bool e1Prot(Surv s)
        {
if((jt(s.chan) && (s.chan.type == "imed" || s.chan.type == "isoup"))){return true;}
foreach(var o in G.surv){if(o == s){continue;}if(((jt(o.act) && o.act.o == s) && jt((new string[]{"revive","rescue","unweb"}).Contains(o.act.type)))){return true;}if((jt(o.chan) && o.chan.tgt == s)){return true;}}
return s.state == "stage";
        }
        // [zb_v373.js]
        public static float e1BiteTarget(Killer k)
        {
if((jt(k.e1bit) || jt(k.e1lp))){return null;}
if(jt(k.carry)){return (jt(e1Prot(k.carry)) ? null : k.carry);}
object best=null;float bd=1e9f;
foreach(var s in G.surv){if((s.state != "normal" && s.state != "downed")){continue;}var d=dist(k,s);if(d > k.r + s.r + E1B.R){continue;}if((!jt(los(k.x,k.y,s.x,s.y)) || jt(e1Prot(s)))){continue;}if(d < bd){bd=d;best=s;}}
return best;
        }
        // [zb_v373.js]
        public static bool e1Bite(Killer k)
        {
var s=e1BiteTarget(k);
if(!jt(s)){if(k == G.you){toast((jt(k.e1bit) ? "«Укус 34» уже использован в этом матче" : "Подойди вплотную. Того, кого лечат или спасают, укусить нельзя"),1300);}return false;}
k.e1bit=true;
k.face=Mathf.Atan2(s.y - k.y,s.x - k.x);
k.swing=0.3f;
AU.tone(70,0.5f,"sawtooth",0.2f * Mathf.Max(0.3f,vAt(k.x,k.y,600)),new JO{{"slide",40}});
AU.hit();
G.shake=Mathf.Max(G.shake,(dist(listener(),s) < 300 ? 0.6f : 0));
e1Blood(s,4);
msg("001: «Укус 34». " + s.ch.name + " " + gw(s,"выбыл","выбыла"),"#ff5060");
if(s == G.you){jumpscare("e001",k);}
var _m=msg;
msg=()=>{};
try{elimSurv(s,"bite");}finally{msg=_m;}
if(!jt(k.bot)){G.stats.e1bites=(jor(G.stats.e1bites,0)) + 1;}
return true;
        }
        // [zb_v373.js]
        public static void e1Blood(Surv s, float n)
        {
s.e1blood=Mathf.Min(5,(jor(s.e1blood,0)) + n);
s.e1seed=jor(s.e1seed,random() * 100);
var E=v37G();
for(int i=0;i < 4 + n;i++){E.drops.Add(new O_drops_e{x=s.x + rnd(-10,10),y=s.y + rnd(-10,10),t=0,life=10,col="#8a0a10"});}
        }
        // [zb_v373.js]
        public static bool e1LeapStart(Killer k)
        {
if((jt(k.carry) || jt(k.e1lp))){if((k == G.you && jt(k.carry))){toast("С пойманным не прыгнуть",800);}return false;}
var a=k.face;var len=E1L.FREE;object tg=null;float bd=1e9f;
foreach(var s in G.surv){if((s.state != "normal" || s.invis > 0)){continue;}var d=dist(k,s);if((d > E1L.RANGE || d < 20)){continue;}var aa=Mathf.Atan2(s.y - k.y,s.x - k.x);if(Mathf.Abs(angDiff(k.face,aa)) > ((jt(k.bot) ? 0.35f : 0.5f))){continue;}if(!jt(clearPath(k.x,k.y,s.x,s.y,6))){continue;}if(d < bd){bd=d;tg=s;}}
k.e1lp=new O_e1lp{ph="c",t=0,a=a,len=len,tg=tg};
AU.tone(55,0.55f,"sawtooth",0.22f * Mathf.Max(0.25f,vAt(k.x,k.y,650)),new JO{{"slide",90}});
AU.noise(0.5f,0.08f * Mathf.Max(0.2f,vAt(k.x,k.y,500)),new JO{{"f",180},{"q",1.2f}});
if((G.role == 's' && dist(listener(),k) < 500)){msg("Рычание 001…","#ffb070");}
return true;
        }
        // [zb_v373.js]
        public static void e1LeapUpdate(Killer k, float dt)
        {
var L=k.e1lp;
L.t+=dt;
if(L.ph == "c"){if((jt(L.tg) && L.tg.state == "normal")){k.face=Mathf.Atan2(L.tg.y - k.y,L.tg.x - k.x);}if(L.t < E1L.CROUCH){return;}if((jt(L.tg) && L.tg.state == "normal")){var d=dist(k,L.tg);L.a=Mathf.Atan2(L.tg.y - k.y,L.tg.x - k.x);L.len=Mathf.Min(E1L.RANGE,d + 20);}else {L.a=k.face;}L.ph="f";L.t=0;L.d=0;AU.whoosh();return;}
if(L.ph == "f"){var st=E1L.SPD * dt;var ox=k.x;var oy=k.y;moveEnt(k,Mathf.Cos(L.a) * st,Mathf.Sin(L.a) * st);k.face=L.a;var mv=dxy(ox,oy,k.x,k.y);L.d+=mv;if(random() < dt * 20){G.fx.Add(new Fx{type="dust",x=ox,y=oy,t=0.9f});}object hit=null;foreach(var s in G.surv){if((s.state != "normal" || s.invis > 0)){continue;}if(dist(k,s) < k.r + s.r + 8){hit=s;break;}}if(((jt(hit) || mv < st * 0.3f) || L.d >= L.len)){if(!jt(hit)){foreach(var s in G.surv){if(((s.state == "normal" && s.invis <= 0) && dist(k,s) < k.r + s.r + 16)){hit=s;break;}}}e1Land(k,hit);}}else {if(L.ph == "r"){if(L.t >= E1L.REC){k.e1lp=null;}}}
        }
        // [zb_v373.js]
        public static void e1Land(Killer k, Surv s)
        {
k.e1lp=new O_e1lp{ph="r",t=0};
AU.bang(Mathf.Max(0.2f,vAt(k.x,k.y,600) * 0.7f));
G.fx.Add(new Fx{type="dust",x=k.x,y=k.y,t=0});
if(dist(listener(),k) < 260){G.shake=Mathf.Max(G.shake,0.35f);}
if(jt(s)){var ok=hurtSurv(s,k,"leap");if(jt(ok)){e1Blood(s,2);msg("001 " + "растерзал " + s.ch.name + "!","#ff6a5a");if(!jt(k.bot)){G.stats.e1leaps=(jor(G.stats.e1leaps,0)) + 1;}G.e1hits=(jor(G.e1hits,0)) + 1;}}
        }
        // [zb_v373.js]
        public static bool e1SprintStart(Killer k)
        {
if((k.e1spr > 0 || jt(k.e1lp))){return false;}
k.e1spr=E1S.DUR;
k.e1stepT=0;
AU.tone(90,0.2f,"square",0.08f * Mathf.Max(0.3f,vAt(k.x,k.y,500)));
if(k == G.you){toast("Бег! Ты быстрый, но очень громкий и оставляешь следы",1200);}
return true;
        }
        // [zb_v373.js] patch 5
        public static void v33Update__5(float dt)
        {
v33Update__4(dt);
var E=e1G();
foreach(var k in G.killers){if((!jt(is001(k)) || jt(k.gone))){continue;}if(jt(k.e1lp)){if((k.stun > 0 && k.e1lp.ph != "r")){k.e1lp=null;}else {e1LeapUpdate(k,dt);}}if(k.e1spr > 0){k.e1spr=Mathf.Max(0,k.e1spr - dt);if(jt(k.carry)){k.e1spr=0;}if(jt(k.moving)){k.e1stepT-=dt;if(k.e1stepT <= 0){k.e1stepT=E1S.STEP;var side=(jt(jlen(E.prints) % 2) ? 1 : -1);var a=k.face;E.prints.Add(new O_prints_e{x=k.x - Mathf.Sin(a) * 4 * side,y=k.y + Mathf.Cos(a) * 4 * side,a=a,t=0});if(jlen(E.prints) > 200){jshift(E.prints);}AU.bang(0.25f * vAt(k.x,k.y,700));if((dist(listener(),k) < 200 && G.role == 's')){G.shake=Mathf.Max(G.shake,0.12f);}foreach(var s in G.surv){if((((jt(s.bot) && s.state == "normal") && jt(s.ai)) && dist(s,k) < E1S.FEAR_R)){s.ai.fear=Mathf.Max(jor(s.ai.fear,0),2.5f);}}}}}}
for(var i=jlen(E.prints) - 1;i >= 0;i--){E.prints[i].t+=dt;if(E.prints[i].t > E1S.LIFE){E.prints.Splice(i,1);}}
foreach(var s in G.surv){if(jt(s.e1blood)){if(((s.state == "dead" || s.state == "escaped") || (s.state == "normal" && s.hp >= s.maxHp))){s.e1blood=0;}else {if(((s.state == "normal" && jt(s.moving)) && random() < dt * 0.8f)){v37G().drops.Add(new O_drops_e{x=s.x + rnd(-4,4),y=s.y + rnd(-4,4),t=0,life=8,col="#8a0a10"});}}}}
        }
        // [zb_v373.js] patch 7
        public static float killerSpeed__7(Killer k)
        {
if(jt(is001(k))){if(jt(k.e1lp)){return 0;}var v=killerSpeed__6(k);if((((v > 0 && k.e1spr > 0) && !(k.lunge > 0)) && !(k.wipe > 0))){return (float)((float)v / (1 + (jor(k.e1r,0))) * BASE_SPRINT) / (KILL_SPD * k.ch.spd);}return v;}
return killerSpeed__6(k);
        }
        // [zb_v373.js] patch 4
        public static bool killerAttack__4(Killer k)
        {
if((jt(is001(k)) && jt(k.e1lp))){return false;}
return killerAttack__3(k);
        }
        // [zb_v373.js] patch 5
        public static bool killerLunge__5(Killer k)
        {
if((jt(is001(k)) && jt(k.e1lp))){return false;}
return killerLunge__4(k);
        }
        // [zb_v373.js] patch 5
        public static float v31Power__5(float k)
        {
if(jt(is001(k))){return e1LeapStart(k);}
return v31Power__4(k);
        }
        // [zb_v373.js] patch 5
        public static bool killerPower2__5(Killer k)
        {
if(jt(is001(k))){if(((((k.stun > 0 || k.channel > 0) || jt(k.search)) || jt(k.gone)) || k.count > 0)){return false;}return e1Bite(k);}
return killerPower2__4(k);
        }
        // [zb_v373.js] patch 4
        public static bool killerPower3__4(Killer k)
        {
if(jt(is001(k))){if((((((jor(k.powCd3,0)) > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone)) || jt(k.carry))){return false;}var ok=e1SprintStart(k);if(jt(ok)){k.powCd3=E1S.CD;}return ok;}
return killerPower3__3(k);
        }
        // [zb_v373.js] patch 2
        public static JO pow2Label__2(float Y)
        {
if(jt(is001(Y))){return new O_pow2Label_r{label=(jt(Y.e1bit) ? "Укус ✓" : "Укус 34"),off=(!(!jt(Y.e1bit)) || !jt(e1BiteTarget(Y))),hot=(!jt(Y.e1bit) && !(!jt(e1BiteTarget(Y))))};}
return pow2Label__1(Y);
        }
        // [zb_v373.js] patch 5
        public static void updateButtons__5()
        {
updateButtons__4();
if((!jt(G) || G.role != 'k')){return;}
var Y=G.you;
if(!jt(is001(Y))){return;}
void set(string id,string label,float cd,float off,float hot){var el=S_(id);if(!jt(el)){return;}var sp=el.querySelector("span");if(sp.textContent != label){sp.textContent=label;}el.querySelector(".cd").style.setProperty("--cd",jfixed(clamp(cd,0,1),3));el.classList.toggle("off",!(!jt(off)));el.classList.toggle("hot",!(!jt(hot)));}
set("b3",((jt(Y.e1lp) && Y.e1lp.ph == "c") ? "Рычит…" : "Прыжок"),(float)Y.powCd / E1L.CD,((Y.powCd > 0 || !(!jt(Y.carry))) || !(!jt(Y.e1lp))),((Y.powCd <= 0 && !jt(Y.carry)) && !jt(Y.e1lp)));
var bt=e1BiteTarget(Y);
set("b5",(jt(Y.e1bit) ? "Укус ✓" : "Укус 34"),(jt(Y.e1bit) ? 1 : 0),(!(!jt(Y.e1bit)) || !jt(bt)),(!jt(Y.e1bit) && !(!jt(bt))));
set("b6",(Y.e1spr > 0 ? "Бег " + Mathf.Ceil(Y.e1spr) : "Бег"),((float)(jor(Y.powCd3,0))) / E1S.CD,(((jor(Y.powCd3,0)) > 0 && !(Y.e1spr > 0)) || !(!jt(Y.carry))),!(!(Y.e1spr > 0)));
        }
        // [zb_v373.js] patch 5
        public static float v31KillerStatus__5(float Y)
        {
if(jt(is001(Y))){return ((Y.e1spr > 0 ? "Бег: тебя слышно и видно по следам · " : "")) + "разгон +" + jround((jor(Y.e1r,0)) * 100) + "%" + ((jt(Y.e1bit) ? " · укус использован" : " · «Укус 34» готов"));}
return v31KillerStatus__4(Y);
        }
        // [zb_v373.js]
        public static bool botE001(Killer k, float dt)
        {
var ai=k.ai;
if(jt(k.e1lp)){k.wantX=k.wantY=0;return true;}
if((((k.stun > 0 || k.channel > 0) || jt(k.search)) || k.count > 0)){return false;}
if(!jt(k.e1bit)){var bt=e1BiteTarget(k);if((jt(bt) && jt((bt == k.carry ? random() < dt * E1BOT.biteC : (bt.state == "downed" ? random() < dt * E1BOT.biteD : random() < dt * E1BOT.bite))))){killerPower2(k);return true;}}
if(jt(k.carry)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
if(!jt(t)){return false;}
var d=dist(k,t);
if(((((k.powCd <= 0 && d > 170) && d < E1L.RANGE * 0.7f) && jt(clearPath(k.x,k.y,t.x,t.y,8))) && random() < dt * E1BOT.leap)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);if(jt(killerPower(k))){k.wantX=k.wantY=0;return true;}}
if((((((jor(k.powCd3,0)) <= 0 && !(k.e1spr > 0)) && d > 120) && d < 500) && random() < dt * E1BOT.spr)){killerPower3(k);}
return false;
        }
        // [zb_v373.js] patch 1
        public static void botKiller__1(Killer k, float dt)
        {
if((jt(is001(k)) && jt(k.bot))){k.wantX=k.wantY=0;if(jt(botE001(k,dt))){return;}}
{botKiller__0(k,dt);return;}
        }
        // [zb_v373.js] patch 1
        public static void draw001Top__1(Cv c, Killer k, float t)
        {
var L=k.e1lp;
if((jt(L) && L.ph == "c")){c.scaleBy(0.86f,1.12f);}else {if((jt(L) && L.ph == "f")){c.rotate(L.a);c.scaleBy(1.25f,0.85f);c.rotate(-L.a);}}
draw001Top__0(c,k,t);
        }
        // [zb_v373.js]
        public static void drawE1Above(Cv c, float t, float V, float inView)
        {
var E=G.e1;
if(jt(E)){foreach(var p in E.prints){if(!jt(inView(p.x,p.y,20))){continue;}var a=Mathf.Min(1,(1 - (float)p.t / E1S.LIFE) * 1.4f);c.save();c.translate(p.x,p.y);c.rotate(p.a);c.fillCol="rgba(215,215,225," + jfixed(a * 0.8f,3) + ")";c.strokeCol="rgba(20,20,24," + jfixed(a * 0.6f,3) + ")";c.lineWidth=0.8f;c.beginPath();c.ellipse(-1,0,4.5f,2.2f,0,0,TAU);c.fill();c.stroke();for(int i=-1;i <= 1;i++){c.beginPath();c.arc(5,i * 2.6f,1.4f,0,TAU);c.fill();c.stroke();}c.restore();}}
foreach(var s in G.surv){if(((((!jt(s.e1blood) || s.state == "hidden") || s.state == "vent") || s.state == "dead") || s.state == "escaped")){continue;}if(!jt(inView(s.x,s.y,40))){continue;}var vis=jor((s == V || G.role == 's'),jand(G.vis,canView(G.vis,s.x,s.y)));if(!jt(vis)){continue;}for(int i=0;i < s.e1blood + 2;i++){var r=s.e1seed * (i + 1) * 7.31f % TAU;var dd=2 + s.e1seed * (i + 3) % 6;c.fillCol=(jt(i % 2) ? "rgba(185,12,22,.95)" : "rgba(130,0,12,.92)");c.beginPath();c.ellipse(s.x + Mathf.Cos(r) * dd,s.y + Mathf.Sin(r) * dd - 2,4,2.6f,r,0,TAU);c.fill();}c.strokeCol="rgba(170,10,20,.95)";c.lineWidth=2;c.beginPath();c.moveTo(s.x - 6,s.y - 8);c.lineTo(s.x + 4,s.y + 2);c.moveTo(s.x - 2,s.y - 9);c.lineTo(s.x + 7,s.y);c.moveTo(s.x + 2,s.y - 9);c.lineTo(s.x + 9,s.y - 3);c.stroke();}
foreach(var k in G.killers){if(((!jt(is001(k)) || !jt(k.e1lp)) || k.e1lp.ph != "c")){continue;}var vis=jor(jor((k == V || G.role == 'k'),jand(G.vis,canView(G.vis,k.x,k.y))),dist(V,k) < 260);if(!jt(vis)){continue;}var f=(float)k.e1lp.t / E1L.CROUCH;c.strokeCol="rgba(255,170,80," + jfixed(0.8f - f * 0.5f,3) + ")";c.lineWidth=2;c.beginPath();c.arc(k.x,k.y,18 + f * 14,0,TAU);c.stroke();c.font="bold 14px sans-serif";c.textAlign="center";c.fillCol="#ffb050";c.fillText("!",k.x,k.y - 24);}
        }
        // [zb_v373.js] patch 7
        public static void drawV32Above__7(Cv c, float t, float V, float inView)
        {
drawV32Above__6(c,t,V,inView);
try{if(jt(G)){drawE1Above(c,t,V,inView);}}catch(System.Exception e){console.error(e);}
        }
        // [zb_v373.js] patch 7
        public static void renderColl__7()
        {
renderColl__6();
var det=S_("collDet");
if((!jt(det) || collSide != "k")){return;}
var nm=det.querySelector(".nm");
if((!jt(nm) || !jt((new JRegex(@"001","")).test(nm.textContent)))){return;}
var ic=new JO{{"Прыжок",SVG.leap},{"Укус 34",SVG.bite34},{"Бег",SVG.e1run}};
foreach(var a in det.querySelectorAll(".abil")){var b=a.querySelector("b");if(((jt(b) && jt(ic[b.textContent])) && !jt(a.querySelector(".e1ic")))){a.insertAdjacentHTML("afterbegin","<span class=\"e1ic\" style=\"display:inline-block;width:16px;height:16px;vertical-align:-3px;margin-right:4px;color:#ffd890\">" + jrep(ic[b.textContent],"<svg","<svg width=\"16\" height=\"16\"") + "</span>");}}
        }
        // [zb_v373.js]
        public static List<string> FREE_ST=new List<string>{"normal","hidden","vent","running"};
        // [zb_v373.js] patch 1
        public static void updateGame__1(float dt)
        {
updateGame__0(dt);
if((!jt(G) || jt(G.over))){return;}
if(((G.endT < 0 && jt(G.surv.Any((s)=>(s.state != "dead" && s.state != "escaped")))) && !jt(G.surv.Any((s)=>FREE_ST.Contains(s.state))))){foreach(var k in G.killers){if(jt(k.carry)){k.carry=null;}}foreach(var s in G.surv){if((s.state != "dead" && s.state != "escaped")){elimSurv(s,"stage");}}msg("Спасать некому — ночь окончена","#ff5060");G.endT=G.t + 1.2f;}
e1FinBtn();
        }
        // [zb_v373.js]
        public static void e1FinBtn()
        {
var b=S_("finishBtn");
if(!jt(b)){var sb=S_("speedBtn");if(!jt(sb)){return;}b=document.createElement("button");b.id="finishBtn";b.className="btn small";b.textContent="Закончить сейчас";b.style.cssText="position:absolute;pointer-events:auto;top:calc(54px + env(safe-area-inset-top));right:calc(58px + env(safe-area-inset-right));height:36px";sb.parentNode.insertBefore(b,sb.nextSibling);b.addEventListener("click",e1FinishNow);}
var y=jand(G,G.you);
b.classList.toggle("hidden",!((((((jt(G) && !jt(G.over)) && G.role == 's') && jt(y)) && y.state == "escaped") && mode == "game")));
        }
        // [zb_v373.js]
        public static void e1FinishNow()
        {
if((!jt(G) || jt(G.over))){return;}
var open=jor(!(!jt(G.power)),G.gates.Any((g)=>g.open));
var gd=jlen(G.gens.WhereL((g)=>g.done));var gn=jor(jlen(G.gens),1);
foreach(var k in G.killers){if(jt(k.carry)){var s=k.carry;k.carry=null;s.state="downed";}}
foreach(var s in G.surv){if((s.state == "dead" || s.state == "escaped")){continue;}if(jt(s.hide)){s.hide.occ=null;s.hide=null;}var free=(jt(FREE_ST.Contains(s.state)) && s.hp > 0);var pEsc=(jt(free) ? ((jt(open) ? 0.9f : 0.25f + (float)(0.55f * gd) / gn)) * ((s.hp >= s.maxHp ? 1 : 0.8f)) : 0);if(random() < pEsc){s.state="escaped";s.fate="esc";}else {s.state="dead";s.fate=(jt(free) ? "time" : "stage");}}
G.timeScale=1;
((S_("finishBtn")).classList).add("hidden");
G.over=true;
endRound();
        }
        // [zb_v373.js] patch 1
        public static void endRound__1()
        {
var b=S_("finishBtn");
if(jt(b)){b.classList.add("hidden");}
{endRound__0();return;}
        }
        public static void __init_zb_v373_js()
        {
            try{window.E1BOT=E1BOT;}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.E1L=E1L;}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.E1S=E1S;}catch(Exception _ex){Debug.LogException(_ex);}
            try{E1.MAX=0.10f;}catch(Exception _ex){Debug.LogException(_ex);}
            try{KMAP.e001.spd=0.87f;}catch(Exception _ex){Debug.LogException(_ex);}
            try{Obj_assign(KMAP.e001,new JO{{"title","Первый эндоскелет"},{"beta",false},{"pow",new JO{{"name","Прыжок"},{"cd",E1L.CD},{"desc","Пригибается и рычит (0,5 с), затем прыгает вперёд — до половины карты к выжившему перед собой. На кого приземлится — того рвёт когтями (как удар). На растерзанном остаются следы крови, пока его не вылечат."}}},{"pow2",new JO{{"name","Укус 34"},{"cd",0},{"desc","Один раз за матч: укус вплотную сразу выводит выжившего из игры. Нельзя укусить того, кого сейчас лечат, поднимают или спасают."}}},{"pow3",new JO{{"name","Бег"},{"cd",E1S.CD},{"desc","5 с бежит со скоростью бегущего выжившего (разгон не действует), но громко топает и оставляет следы — выжившие слышат и видят, куда он побежал."}}},{"pas","«Не устаёт»: чем дольше гонится, тем быстрее (до +10%); после удара замедляется. Раненые им выжившие истекают кровью."},{"desc","Самый первый эндоскелет Артур Винслоу, прототип 1985 года с инвентарным номером «001». Лёгкий, без костюма, бегает как человек. Тот самый, о котором говорит Father Maxim. Молодой ночной техник знал, что челюсти 001 иногда смыкаются сами, и всё равно поспорил с сыном Максима на 200 долларов, что тот не продержит голову в пасти минуту. Мальчика не стало. В документах парка это записано как «случай 34», вину свалили на машину, и 001 убрали в подсобку, но доделать не успели."},{"stars",4}});}catch(Exception _ex){Debug.LogException(_ex);}
            try{STARS.e001=4;}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.leap="<svg viewBox=\"0 0 24 24\"><path d=\"M3 19c3-9 8-13 15-13\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-dasharray=\"2 2\"/><path d=\"M15 3l5 3-4 4\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\"/><path d=\"M3 21h6\" stroke=\"currentColor\" stroke-width=\"2\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.bite34="<svg viewBox=\"0 0 24 24\"><path d=\"M3 8q9-6 18 0l-2 3-2-2-2 3-2-3-2 3-2-3-2 2z\" fill=\"currentColor\"/><path d=\"M3 16q9 6 18 0l-2-3-2 2-2-3-2 3-2-3-2 3-2-2z\" fill=\"currentColor\"/><text x=\"12\" y=\"14.5\" font-size=\"5\" text-anchor=\"middle\" fill=\"#ffd890\" font-family=\"sans-serif\" font-weight=\"bold\">34</text></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{SVG.e1run="<svg viewBox=\"0 0 24 24\"><ellipse cx=\"7\" cy=\"16\" rx=\"2.4\" ry=\"3.6\" fill=\"currentColor\"/><ellipse cx=\"15\" cy=\"8\" rx=\"2.4\" ry=\"3.6\" fill=\"currentColor\"/><path d=\"M18 18h4M17 21h5M19 15h3\" stroke=\"currentColor\" stroke-width=\"1.6\"/></svg>";}catch(Exception _ex){Debug.LogException(_ex);}
            try{BTN_ROLE.k1=new O_k1{b1=new List<string>{"atk","claw","Удар"},b2=new List<string>{"lunge","dash","Рывок"},b3=new List<string>{"pow","leap","Прыжок"},b4=new List<string>{"act","grab","Действие"},b5=new List<string>{"pow2","bite34","Укус 34"},b6=new List<string>{"pow3","e1run","Бег"}};}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
