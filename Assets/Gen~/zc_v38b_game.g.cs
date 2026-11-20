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
        // [zc_v38b_game.js]
        public static O_JS_ JS_=new O_JS_{BOX_MAX=3,BOX_R=26,BOX_STUN=1.0f,BOX_REARM=15,BOX_GAP=140,TP_CD=30,BALL_SPD=430,BALL_RANGE=360,BALL_FAN=0.2f,SLOW=0.7f,SLOW_T=2.5f,STREAK_T=14,DECOY_T=10,GRUDGE=0.05f,GRUDGE_MAX=0.1f,HALL_MIN=20,HALL_MAX=32,FAKE_AT=0.5f,FAKE_N=2,NEED_CUT=2};
        // [zc_v38b_game.js]
        public static O_EC EC=new O_EC{TH_SPD=520,TH_RANGE=340,PUP_T=3,PULL=150,GH_T=10,GH_SPD=105,GH_SCARE=58,ZONE_R=110,ZONE_T=12,SLEEP_AT=5,SLEEP_T=2,START_REV=5};
        // [zc_v38b_game.js]
        public static O_V38BOT V38BOT=new O_V38BOT{box=0.6f,tp=0.8f,ball=0.6f,joke=0.05f,th=1.1f,dbl=0.35f,swap=0.8f,zone=0.6f};
        // [zc_v38b_game.js]
        public static bool isJester(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "jester")));
        }
        // [zc_v38b_game.js]
        public static bool isEcho(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "echo")));
        }
        // [zc_v38b_game.js]
        public static float isV38K(float k)
        {
return jor(isJester(k),isEcho(k));
        }
        // [zc_v38b_game.js]
        public static O_v38 k38(Game k)
        {
if(!jt(k.v38)){k.v38=new O_v38{grudge=0,tpCd=0,joke=false,caught=0,cs=null,cT=0,lost=0,lastBox=null,chaseSaid=0};}
return k.v38;
        }
        // [zc_v38b_game.js]
        public static O_v38 v38G()
        {
if(!jt(G.v38)){G.v38=new O_v38{boxes=new List<object>(),balls=new List<object>(),decoys=new List<Decoy>{},sils=new List<O_sils_e>{},fdrops=new List<O_fdrops_e>{},threads=new List<string>{},ghosts=new List<@ghost>{},zones=new List<object>(),t=0,stats=new Stats{boxes=0,boxHits=0,tps=0,balls=0,ballHits=0,streakDowns=0,jokes=0,fakeResets=0,halls=0,grudge=0,threads=0,thHits=0,dbl=0,swaps=0,zones=0,sleeps=0}};}
return G.v38;
        }
        // [zc_v38b_game.js]
        public static void v38Say(float k, float ev)
        {
try{if(typeof_(v38Voice) == "function"){v38Voice(k,ev);}}catch(System.Exception e){}
        }
        // [zc_v38b_game.js]
        public static bool v38Vis(float x, float y)
        {
return jor(jor(G.role == 'k',jand(G.vis,canView(G.vis,x,y))),dxy(listener().x,listener().y,x,y) < 120);
        }
        // [zc_v38b_game.js]
        public static bool sFree(O_lob s)
        {
return (jt(s) && s.state == "normal");
        }
        // [zc_v38b_game.js] patch 6
        public static float startNight__6()
        {
var r=startNight__5();
try{if(jt(G)){G.v38=null;var E=v38G();foreach(var k in G.killers){if(jt(isV38K(k))){k38(k);}}if(((jt(G.killers.Any(isJester)) && jlen(G.gens) >= 6) && !jt(G.ev))){var idx=jslice((G.gens.SelectL((g,i)=>i)).SortJ(()=>random() - 0.5f),0,JS_.FAKE_N);foreach(var i in idx){G.gens[i].fake=true;}G.gensNeed=Mathf.Max(3,Mathf.Min(G.gensNeed,jlen(G.gens) - JS_.FAKE_N) - JS_.NEED_CUT);}}}catch(System.Exception e){console.error(e);}
return r;
        }
        // [zc_v38b_game.js]
        public static void v38Start()
        {
G.v38start=true;
foreach(var k in G.killers){if(!jt(isV38K(k))){continue;}if(jt(isEcho(k))){foreach(var s in G.surv){if(s.state == "normal"){s.revealT=Mathf.Max(s.revealT,EC.START_REV);}}if(jt(k.bot)){echoHuntNearest(k);}}v38Say(k,"start");}
        }
        // [zc_v38b_game.js]
        public static void fakeReset(Gen g, Surv who)
        {
var E=v38G();
g.prog=0;
g.fakeKnown=true;
g.fakeT=G.t;
E.stats.fakeResets++;
AU.tone(180,0.5f,"sawtooth",0.12f * Mathf.Max(0.3f,vAt(g.x,g.y,600)),new JO{{"slide",60}});
AU.spark();
G.fx.Add(new Fx{type="spark",x=g.x,y=g.y,t=0});
G.fx.Add(new Fx{type="ring",x=g.x,y=g.y,t=0,col="#c080ff",r=40});
msg("Генератор заглох и сбросился в ноль… это была подделка!","#d8a0ff");
if(jt(who)){who.revealT=Mathf.Max(jor(who.revealT,0),4);if((jt(who.bot) && jt(who.ai))){who.ai.repairGen=null;}if(who == G.you){toast("Почти получилось… почти! Это фальшивый генератор Шута",2200);G.shake=0.3f;if((jt(MG) && MG.gen == g)){closeMinigame("cancel");}}}
if((!jt(G.you) || G.you != who)){S.stats.v38fake=(jor(S.stats.v38fake,0)) + ((G.role == 'k' ? 1 : 0));}
foreach(var k in G.killers){if((!jt(isJester(k)) || jt(k.gone))){continue;}if(((jt(k.bot) && !jt(k.carry)) && k.ai.state != "chase")){k.ai.state="hunt";k.ai.lastX=g.x;k.ai.lastY=g.y;k.ai.huntT=5;k.ai.searchedHere=false;k.ai.path=null;}if(k == G.you){toast("Фальшивый генератор сработал! Кто-то чинил его — смотри метку",2000);}v38Say(k,"fake");}
        }
        // [zc_v38b_game.js] patch 1
        public static void genAddProgress__1(Gen g, float v, float who)
        {
if(jt(g.fake)){if((jt(g.done) || jt(G.power))){return;}var p=g.prog + v;if(p >= JS_.FAKE_AT){fakeReset(g,who);}else {g.prog=p;}return;}
{/*call*/genAddProgress__0(g,v,who);return;}
        }
        // [zc_v38b_game.js] patch 1
        public static void genStepComplete__1(Gen g, float who)
        {
if(jt(g.fake)){if(jt(g.done)){return;}var step=Mathf.Floor((float)g.prog / 0.5f + 1e-6f);var np=Mathf.Min(1,(step + 1) * 0.5f);g.mgNext=pick((new string[]{"wires","arcade","mbox"}).WhereL((x)=>x != g.mgNext));if(np >= JS_.FAKE_AT){fakeReset(g,who);}else {g.prog=np;AU.click();}return;}
genStepComplete__0(g,who);
        }
        // [zc_v38b_game.js] patch 5
        public static void botSurv__5(float s, float dt)
        {
var hid=new List<object>();
if(jt(G.v38)){foreach(var g in G.gens){if(((jt(g.fake) && jt(g.fakeKnown)) && !jt(g.done))){g.done=true;hid.Add(g);}}}
try{if(jt(v38BotSurv(s,dt))){return;}{botSurv__4(s,dt);return;}}finally{foreach(var g in hid){g.done=false;}}
        }
        // [zc_v38b_game.js] patch 5
        public static float survSpeed__5(Ent s)
        {
if((s.state == "normal" && ((s.v38stun > 0 || s.v38sleep > 0) || jt(s.v38pup)))){return 0;}
var v=survSpeed__4(s);
if(v <= 0){return v;}
if((jt(s.v38slow) && s.v38slow.t > 0)){v*=s.v38slow.f;}
return v;
        }
        // [zc_v38b_game.js]
        public static void v38StunSurv(Ent s, float t, float why)
        {
if(s.state != "normal"){return;}
s.v38stun=Mathf.Max(jor(s.v38stun,0),t);
s.v38stunWhy=why;
s.act=null;
s.sprint=false;
if(jt(s.chan)){chanStop(s,"hit");}
if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}
if((jt(s.bot) && jt(s.ai))){s.ai.repairGen=null;}
        }
        // [zc_v38b_game.js] patch 5
        public static float hurtSurv__5(Ent s, float k, string kind)
        {
var r=hurtSurv__4(s,k,kind);
if(jt(r)){try{s.v38pup=null;if((jt(k) && jt(isV38K(k)))){var K=k38(k);if(K.cs == s){K.cs=null;K.cT=0;}if((kind != "chain" && kind != "ball")){v38Say(k,(s.state == "downed" ? "catch" : "hit"));}}}catch(System.Exception e){console.error(e);}}
return r;
        }
        // [zc_v38b_game.js] patch 4
        public static float downSurv__4(Ent s, Killer k)
        {
var r=downSurv__3(s,k);
try{s.v38pup=null;if((jt(k) && jt(isEcho(k)))){var K=k38(k);K.caught++;foreach(var o in G.surv){if((o.state == "normal" || o.state == "hidden")){o.revealT=Mathf.Max(jor(o.revealT,0),K.caught);}}if(k == G.you){toast("Он помнит: все видны " + K.caught + " с",1200);}else {if(jt(k.bot)){echoHuntNearest(k);}}}}catch(System.Exception e){console.error(e);}
return r;
        }
        // [zc_v38b_game.js] patch 4
        public static void elimSurv__4(Ent s, float why)
        {
try{s.v38pup=null;}catch(System.Exception e){}
{elimSurv__3(s,why);return;}
        }
        // [zc_v38b_game.js] patch 1
        public static float escapeSurv__1(float s)
        {
try{v38SurvDrop(s);}catch(System.Exception e){}
var r=escapeSurv__0(s);
try{foreach(var k in G.killers){if(((jt(isV38K(k)) && !jt(k.gone)) && random() < 0.6f)){v38Say(k,"escape");break;}}}catch(System.Exception e){}
return r;
        }
        // [zc_v38b_game.js] patch 8
        public static float killerSpeed__8(Killer k)
        {
if(jt(isV38K(k))){var K=k38(k);var v=killerSpeed__7(k);if(v <= 0){return v;}if((k.lunge > 0 || k.charge > 0)){return v;}if(jt(isJester(k))){v*=1 + K.grudge;}return v;}
return killerSpeed__7(k);
        }
        // [zc_v38b_game.js]
        public static float jsBoxes(float k)
        {
return v38G().boxes.WhereL((b)=>b.by == k);
        }
        // [zc_v38b_game.js]
        public static bool jsCanTp(float k)
        {
var K=k38(k);
return (K.tpCd <= 0 && jlen(jsBoxes(k)) > 0);
        }
        // [zc_v38b_game.js]
        public static string jsTpTarget(Killer k)
        {
var L=jsBoxes(k);
if(!jt(jlen(L))){return null;}
var K=k38(k);
if(((jt(K.lastBox) && G.t - K.lastBox.t < 5) && jt(L.Contains(K.lastBox.b)))){return K.lastBox.b;}
if(jt(k.bot)){var ai=k.ai;var tx=jor(ai.lastX,k.x);var ty=jor(ai.lastY,k.y);object b=null;float bd=1e9f;foreach(var x in L){var d=dxy(x.x,x.y,tx,ty);if(d < bd){bd=d;b=x;}}return b;}
object b=null;float bs=1e9f;
foreach(var x in L){if(dxy(x.x,x.y,k.x,k.y) < 120){continue;}var s=Mathf.Abs(angDiff(k.face,Mathf.Atan2(x.y - k.y,x.x - k.x))) * 300 + dxy(x.x,x.y,k.x,k.y) * 0.2f;if(s < bs){bs=s;b=x;}}
return b;
        }
        // [zc_v38b_game.js]
        public static bool jsPower(Killer k)
        {
if(jt(k.carry)){if(k == G.you){toast("С пойманным не выйдет",800);}return false;}
var K=k38(k);var L=jsBoxes(k);
var E=v38G();
var recent=(jt(K.lastBox) && G.t - K.lastBox.t < 5);
if(((jlen(L) >= JS_.BOX_MAX || jt(recent)) && jt(jlen(L)))){if(K.tpCd > 0){if(k == G.you){toast("Телепорт перезаряжается: " + Mathf.Ceil(K.tpCd) + " с",900);}return false;}var b=jsTpTarget(k);if(!jt(b)){if(k == G.you){toast("Все коробки рядом — отойди подальше",900);}return false;}G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});k.x=b.x;k.y=b.y;if(jt(k.ai)){k.ai.path=null;}G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#e0b040",r=36});AU.whoosh();AU.tone(660,0.15f,"square",0.08f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",990}});K.tpCd=JS_.TP_CD;K.lastBox=null;E.stats.tps++;v38Say(k,"tp");if((G.role == 's' && dist(listener(),k) < 300)){msg("Шут появился из коробки!","#e0b040");}return true;}
if(jt(L.Any((b)=>dxy(b.x,b.y,k.x,k.y) < JS_.BOX_GAP))){if(k == G.you){toast("Здесь уже стоит коробка — поставь подальше",900);}return false;}
E.boxes.Add(new O_boxes_e{x=k.x,y=k.y,by=k,arm=1.2f,t=0,pop=0,hits=0});
E.stats.boxes++;
if(!jt(k.bot)){S.stats.v38boxes=(jor(S.stats.v38boxes,0)) + 1;}
AU.tone(330,0.12f,"square",0.08f * Mathf.Max(0.3f,vAt(k.x,k.y,400)));
if(k == G.you){toast("Коробка-сюрприз " + (jlen(L) + 1) + "/" + JS_.BOX_MAX + ((jlen(L) + 1 >= JS_.BOX_MAX ? " · теперь кнопка — телепорт" : "")),1300);}
return true;
        }
        // [zc_v38b_game.js]
        public static void jsBoxTrigger(O_boxes_e b, Surv s)
        {
var k=b.by;
var E=v38G();
b.arm=JS_.BOX_REARM;
b.pop=1;
b.hits++;
E.stats.boxHits++;
v38StunSurv(s,JS_.BOX_STUN,"box");
s.revealT=Mathf.Max(jor(s.revealT,0),3);
AU.bang(0.5f * Mathf.Max(0.3f,vAt(b.x,b.y,600)));
try{AU.laugh(Mathf.Max(0.25f,vAt(b.x,b.y,700)));}catch(System.Exception e){}
G.fx.Add(new Fx{type="ring",x=b.x,y=b.y,t=0,col="#e0b040",r=30});
msg("Сюрприз! " + s.ch.name + " " + gw(s,"оглушён","оглушена") + " коробкой Шута","#e0b040");
if(s == G.you){G.redFlash=0.5f;G.shake=0.4f;vib(new float[]{40,40,120});}
if((jt(k) && !jt(k.gone))){var K=k38(k);K.lastBox=new O_lastBox{b=b,t=G.t};v38Say(k,"box");if(k == G.you){toast("Смех в коробке! Нажми «Фокус», чтобы телепортироваться",1600);}if((jt(k.bot) && !jt(k.carry))){if(((K.tpCd <= 0 && dist(k,b) > 260) && random() < V38BOT.tp)){K.tpWait=0.35f;}else {if(k.ai.state != "chase"){k.ai.state="hunt";k.ai.lastX=b.x;k.ai.lastY=b.y;k.ai.huntT=4;k.ai.searchedHere=false;k.ai.path=null;}}}}
        }
        // [zc_v38b_game.js]
        public static bool jsJuggle(Killer k)
        {
if(jt(k.carry)){return false;}
var E=v38G();
var id=random();
foreach(var da in new[]{-JS_.BALL_FAN,0,JS_.BALL_FAN}){var a=k.face + da;E.balls.Add(new O_balls_e{x=k.x + Mathf.Cos(a) * 14,y=k.y + Mathf.Sin(a) * 14,vx=Mathf.Cos(a) * JS_.BALL_SPD,vy=Mathf.Sin(a) * JS_.BALL_SPD,d=0,by=k,id=id,col=(new string[]{"#e04040","#40a0e0","#e0c040"})[(int)(jlen(E.balls) % 3)],rot=0});}
k.swing=0.3f;
AU.whoosh();
E.stats.balls++;
if(!jt(k.bot)){S.stats.v38balls=(jor(S.stats.v38balls,0)) + 1;}
return true;
        }
        // [zc_v38b_game.js]
        public static void jsBallHit(O_balls_e p, Ent s)
        {
var k=p.by;
var E=v38G();
if(s.v38lastBall == p.id){return;}
s.v38lastBall=p.id;
E.stats.ballHits++;
s.v38slow=new O_v38slow{t=JS_.SLOW_T,f=JS_.SLOW};
var J=(((jt(s.v38jg) && s.v38jg.by == k) && G.t - s.v38jg.t < JS_.STREAK_T) ? s.v38jg : new JO{{"by",k},{"n",0},{"t",G.t}});
J.n++;
J.t=G.t;
s.v38jg=J;
G.fx.Add(new Fx{type="hit",x=s.x,y=s.y,t=0});
AU.tone(520,0.12f,"triangle",0.1f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"slide",260}});
if(J.n >= 3){s.v38jg=null;E.stats.streakDowns++;s.inv=0;s.hp=1;hurtSurv(s,k,"ball");msg("Три мяча подряд — " + s.ch.name + " " + gw(s,"упал","упала") + "!","#ff8a3a");v38Say(k,"catch");}else {msg("Мяч Шута попал в " + s.ch.name + " (" + J.n + "/3)","#e0b040");if(s == G.you){toast("Мяч! −40% скорости на 3 с. Ещё " + (3 - J.n) + " — и упадёшь",1500);G.redFlash=0.3f;}if(J.n == 1){v38Say(k,"hit");}}
        }
        // [zc_v38b_game.js]
        public static bool jsJoke(float k)
        {
var K=k38(k);
if(jt(K.joke)){if(k == G.you){toast("«Последняя шутка» уже была",900);}return false;}
K.joke=true;
var E=v38G();
E.stats.jokes++;
foreach(var s in G.surv){if((s.state != "normal" && s.state != "hidden")){continue;}var n=(jt(s.bot) ? 1 : 2);for(int i=0;i < n;i++){object best=null;for(int j=0;j < 20;j++){var a=rnd(0,TAU);var r=rnd(150,240);var x=s.x + Mathf.Cos(a) * r;var y=s.y + Mathf.Sin(a) * r;var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);if((jt(walkT(tx,ty)) && tiles[(int)(I(tx,ty))] == 0)){best=new O_best{x=tx * TS + 16,y=ty * TS + 16};break;}}if(jt(best)){E.decoys.Add(new Decoy{x=best.x,y=best.y,tgt=s,t=0,life=JS_.DECOY_T,face=0,by=k,path=null,pi=0,rp=0,r=12});}}if((((jt(s.bot) && jt(s.ai)) && s.state == "normal") && random() < 0.85f)){var d=(E.decoys.WhereL((x)=>x.tgt == s))[0];if(jt(d)){s.ai.fakeT=G.t + rnd(4,6);s.ai.fx=d.x;s.ai.fy=d.y;s.ai.fakeFlee=null;s.ai.repairGen=null;}}}
AU.laugh(0.7f);
msg("Последняя шутка: Шутов стало слишком много!","#e0b040");
if(G.role == 's'){G.shake=0.3f;toast("Шуты повсюду! Какой из них настоящий?",2000);}
v38Say(k,"start");
return true;
        }
        // [zc_v38b_game.js]
        public static void jsHallucinate(Surv s)
        {
var E=v38G();
E.stats.halls++;
var type=pick(new string[]{"blood","steps","laugh","sil","sil"});
var a=rnd(0,TAU);var r=rnd(110,220);
var x=s.x + Mathf.Cos(a) * r;var y=s.y + Mathf.Sin(a) * r;
if(s == G.you){if(type == "blood"){for(int i=0;i < 10;i++){E.fdrops.Add(new O_fdrops_e{x=s.x + rnd(-70,70),y=s.y + rnd(-70,70),t=0,life=7});}}else {if(type == "steps"){for(int i=0;i < 5;i++){setTimeout(()=>{try{AU.step(0.35f);}catch(System.Exception e){}},i * 380);}}else {if(type == "laugh"){try{AU.laugh(0.35f);}catch(System.Exception e){}}else {E.sils.Add(new O_sils_e{x=x,y=y,t=0,life=1.6f,@for=s,face=Mathf.Atan2(s.y - y,s.x - x)});}}}}else {if(((((jt(s.bot) && jt(s.ai)) && s.state == "normal") && (type == "sil" || type == "laugh")) && random() < 0.4f - 0.15f * (jor(G.diff.sSmart,1)) + 0.1f)){s.ai.fakeT=G.t + rnd(2,3.5f);s.ai.fx=x;s.ai.fy=y;s.ai.fakeFlee=null;if(random() < 0.5f){s.ai.repairGen=null;}}}
        }
        // [zc_v38b_game.js]
        public static void echoHuntNearest(Killer k)
        {
var s=nearestBy(G.surv,k,1e9f,(s)=>(s.state == "normal" && s.invis <= 0));
if(((jt(s) && jt(k.ai)) && !jt(k.carry))){k.ai.state="hunt";k.ai.lastX=s.x;k.ai.lastY=s.y;k.ai.huntT=5;k.ai.searchedHere=false;k.ai.path=null;}
        }
        // [zc_v38b_game.js]
        public static bool ecThreads(Killer k)
        {
if(jt(k.carry)){return false;}
var E=v38G();
var a=k.face;
E.threads.Add(new O_threads_e{x=k.x + Mathf.Cos(a) * 14,y=k.y + Mathf.Sin(a) * 14,vx=Mathf.Cos(a) * EC.TH_SPD,vy=Mathf.Sin(a) * EC.TH_SPD,d=0,by=k,a=a,x0=k.x,y0=k.y});
E.stats.threads++;
if(!jt(k.bot)){S.stats.v38threads=(jor(S.stats.v38threads,0)) + 1;}
AU.tone(1200,0.3f,"sine",0.04f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",1800}});
v38Say(k,"threads");
return true;
        }
        // [zc_v38b_game.js]
        public static void ecThreadHit(O_v37dag_e p, Ent s)
        {
var k=p.by;
var E=v38G();
E.stats.thHits++;
s.v38pup=new O_v38pup{t=EC.PUP_T,k=k};
s.act=null;
s.sprint=false;
if(jt(s.chan)){chanStop(s,"hit");}
if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}
if((jt(s.bot) && jt(s.ai))){s.ai.repairGen=null;}
AU.tone(300,0.6f,"sine",0.08f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"slide",600}});
msg(s.ch.name + " " + gw(s,"стал","стала") + " куклой Эхо!","#9fe8ff");
if(s == G.you){toast("Нити! Ты кукла 3 с — тебя тянет к Эхо",1800);G.shake=0.25f;}
        }
        // [zc_v38b_game.js]
        public static string ecDouble(Killer k)
        {
var E=v38G();
var gh=E.ghosts.Find1((g)=>g.by == k);
if(jt(gh)){var x=k.x;var y=k.y;G.fx.Add(new Fx{type="puff",x=x,y=y,t=0});k.x=gh.x;k.y=gh.y;gh.x=x;gh.y=y;gh.path=null;if(jt(k.ai)){k.ai.path=null;}G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});AU.tone(880,0.2f,"sine",0.06f,new JO{{"slide",440}});E.stats.swaps++;if(!jt(k.bot)){S.stats.v38swaps=(jor(S.stats.v38swaps,0)) + 1;}if(k == G.you){toast("Поменялся местами с отголоском",900);}return "swap";}
if((jor(k.powCd2,0)) > 0){return false;}
if(jt(k.carry)){return false;}
E.ghosts.Add(new O_ghosts_e{x=k.x + Mathf.Cos(k.face) * 20,y=k.y + Mathf.Sin(k.face) * 20,by=k,t=0,life=EC.GH_T,face=k.face,path=null,pi=0,rp=0,r=12,scared=new Dictionary<object,object>()});
E.stats.dbl++;
AU.tone(220,0.8f,"sine",0.06f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",110}});
if(k == G.you){toast("Отголосок вышел на охоту. Нажми ещё раз — поменяетесь местами",1600);}
return true;
        }
        // [zc_v38b_game.js]
        public static bool ecZone(O_cam k)
        {
var E=v38G();
E.zones.Add(new O_zones_e{x=k.x,y=k.y,r=EC.ZONE_R,t=0,life=EC.ZONE_T,by=k});
E.stats.zones++;
v38Say(k,"box");
if((G.role == 's' && dist(listener(),k) < 500)){msg("Где-то заиграла колыбельная…","#9fe8ff");}
try{jeach(new float[]{523,659,587,494},(f,i)=>jand(AU.musicBoxNote,setTimeout(()=>{if(jt(AU.ctx)){AU.musicBoxNote(f,0.06f * Mathf.Max(0.2f,vAt(k.x,k.y,600)));}},i * 360)));}catch(System.Exception e){}
return true;
        }
        // [zc_v38b_game.js]
        public static void v38Follow(Decoy e, float tx, float ty, float spd, float dt)
        {
e.rp-=dt;
if((!jt(e.path) || e.rp <= 0)){e.path=findPath(Mathf.Floor((float)e.x / TS),Mathf.Floor((float)e.y / TS),Mathf.Floor((float)tx / TS),Mathf.Floor((float)ty / TS),true);e.pi=0;e.rp=1;}
var wx=tx;var wy=ty;
var p=e.path;
if((jt(p) && jt(jlen(p)))){while((e.pi < jlen(p) && dxy(e.x,e.y,p[e.pi][0] * TS + 16,p[e.pi][1] * TS + 16) < 12)){e.pi++;}if(e.pi < jlen(p)){wx=p[e.pi][0] * TS + 16;wy=p[e.pi][1] * TS + 16;}}
var d=dxy(e.x,e.y,wx,wy);
if(d < 2){return;}
var st=Mathf.Min(d,spd * dt);
e.face=Mathf.Atan2(wy - e.y,wx - e.x);
moveEnt(e,((float)(wx - e.x)) / d * st,((float)(wy - e.y)) / d * st);
        }
        // [zc_v38b_game.js] patch 1
        public static bool killerPower__1(Killer k)
        {
if(jt(isV38K(k))){if((((((((k.powCd > 0 || k.stun > 0) || k.channel > 0) || k.lunge > 0) || k.charge > 0) || jt(k.search)) || k.count > 0) || jt(k.gone))){return false;}var K=k38(k);var ok=false;if(jt(isJester(k))){var wasTp=jand(jor(jlen(jsBoxes(k)) >= JS_.BOX_MAX,(jt(K.lastBox) && G.t - K.lastBox.t < 5)),jlen(jsBoxes(k)));ok=jsPower(k);if(jt(ok)){k.powCd=(jt(wasTp) ? 1 : k.ch.pow.cd);}return ok;}if(jt(isEcho(k))){ok=ecThreads(k);}if(jt(ok)){k.powCd=k.ch.pow.cd;}return ok;}
return killerPower__0(k);
        }
        // [zc_v38b_game.js] patch 6
        public static bool killerPower2__6(Killer k)
        {
if(jt(isV38K(k))){if(((((k.stun > 0 || k.channel > 0) || k.count > 0) || jt(k.search)) || jt(k.gone))){return false;}var K=k38(k);if(jt(isEcho(k))){var r=ecDouble(k);if(r == true){k.powCd2=k.ch.pow2.cd;}return !(!jt(r));}if((jor(k.powCd2,0)) > 0){return false;}var ok=false;if(jt(isJester(k))){ok=jsJuggle(k);}if(jt(ok)){k.powCd2=k.ch.pow2.cd;}return ok;}
return killerPower2__5(k);
        }
        // [zc_v38b_game.js] patch 5
        public static bool killerPower3__5(Killer k)
        {
if(jt(isV38K(k))){if(((((jor(k.powCd3,0)) > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone))){return false;}var K=k38(k);var ok=false;if(jt(isJester(k))){ok=jsJoke(k);}else {if(jt(isEcho(k))){if(jt(k.carry)){return false;}ok=ecZone(k);}}if((jt(ok) && !jt(isJester(k)))){k.powCd3=k.ch.pow3.cd;}return ok;}
return killerPower3__4(k);
        }
        // [zc_v38b_game.js] patch 6
        public static bool v31Power__6(float k)
        {
if(jt(isV38K(k))){return false;}
return v31Power__5(k);
        }
        // [zc_v38b_game.js]
        public static void v38Update__0(float dt)
        {
if((!jt(G) || !jt(G.v38))){return;}
var E=G.v38;
E.t+=dt;
if(!jt(G.v38start)){v38Start();}
var jesters=G.killers.WhereL((k)=>(jt(isJester(k)) && !jt(k.gone)));
foreach(var s in G.surv){if(s.v38stun > 0){s.v38stun=Mathf.Max(0,s.v38stun - dt);}if(s.v38sleep > 0){s.v38sleep=Mathf.Max(0,s.v38sleep - dt);}if(s.v38zImm > 0){s.v38zImm-=dt;}if(jt(s.v38slow)){s.v38slow.t-=dt;if(s.v38slow.t <= 0){s.v38slow=null;}}if(s.state != "normal"){s.v38pup=null;if((s.state == "dead" || s.state == "escaped")){continue;}}if(jt(s.v38pup)){var P=s.v38pup;P.t-=dt;var k=P.k;if(((P.t <= 0 || !jt(k)) || jt(k.gone))){s.v38pup=null;}else {var d=dist(s,k);if(d > k.r + s.r + 16){var st=Mathf.Min(d - k.r - s.r - 14,EC.PULL * dt);moveEnt(s,((float)(k.x - s.x)) / d * st,((float)(k.y - s.y)) / d * st);s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);}}}if((s.state == "normal" && s.invis <= 0)){foreach(var b in E.boxes){if(b.arm > 0){continue;}if(dxy(s.x,s.y,b.x,b.y) < JS_.BOX_R + s.r){jsBoxTrigger(b,s);break;}}}if((jt(jlen(jesters)) && (s.state == "normal" || s.state == "hidden"))){if(s.v38hT == null){s.v38hT=rnd(JS_.HALL_MIN,JS_.HALL_MAX);}s.v38hT-=dt;if(s.v38hT <= 0){s.v38hT=rnd(JS_.HALL_MIN,JS_.HALL_MAX);if(s.state == "normal"){jsHallucinate(s);}}}var inZ=false;if(s.state == "normal"){foreach(var z in E.zones){if(dxy(s.x,s.y,z.x,z.y) < z.r){inZ=true;break;}}}if((jt(inZ) && !(s.v38zImm > 0))){s.v38zT=(jor(s.v38zT,0)) + dt;if(s.v38zT >= EC.SLEEP_AT){s.v38zT=0;s.v38zImm=5;s.v38sleep=EC.SLEEP_T;s.act=null;if(jt(s.chan)){chanStop(s,"hit");}if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}if((jt(s.bot) && jt(s.ai))){s.ai.repairGen=null;}E.stats.sleeps++;msg(s.ch.name + " " + gw(s,"уснул","уснула") + " под колыбельную…","#9fe8ff");if(s == G.you){toast("Ты уснул под колыбельную… 2 с",1500);G.redFlash=0.3f;}}}else {s.v38zT=0;}}
foreach(var b in E.boxes){b.t+=dt;if(b.arm > 0){b.arm-=dt;}if(b.pop > 0){b.pop=Mathf.Max(0,b.pop - dt * 0.7f);}}
void proj(float L,float R,float hit,float stopAt){for(var i=jlen(L) - 1;i >= 0;i--){var p=L[i];var st=dt * hypot(p.vx,p.vy);p.d+=st;p.rot=(jor(p.rot,0)) + dt * 14;var nx=p.x + p.vx * dt;var ny=p.y + p.vy * dt;var tx=Mathf.Floor((float)nx / TS);var ty=Mathf.Floor((float)ny / TS);if(((!jt(inB(tx,ty)) || tiles[(int)(I(tx,ty))] == 1) || p.d > R)){if(jt(stopAt)){stopAt(p);}L.Splice(i,1);continue;}p.x=nx;p.y=ny;Ent h=null;foreach(var s in G.surv){if(((s.state != "normal" || s.inv > 0) || s.invis > 0)){continue;}if(dxy(s.x,s.y,p.x,p.y) < s.r + 8){h=s;break;}}if(jt(h)){L.Splice(i,1);hit(p,h);}}}
proj(E.balls,JS_.BALL_RANGE,jsBallHit,(p)=>G.fx.Add(new Fx{type="spark",x=p.x,y=p.y,t=0}));
proj(E.threads,EC.TH_RANGE,ecThreadHit);
for(var i=jlen(E.decoys) - 1;i >= 0;i--){var d=E.decoys[i];d.t+=dt;var s=d.tgt;if(((d.t >= d.life || !jt(s)) || (s.state != "normal" && s.state != "hidden"))){G.fx.Add(new Fx{type="puff",x=d.x,y=d.y,t=0});E.decoys.Splice(i,1);continue;}d.moving=true;if(dxy(d.x,d.y,s.x,s.y) > 34){v38Follow(d,s.x,s.y,95,dt);}else {G.fx.Add(new Fx{type="puff",x=d.x,y=d.y,t=0});if(s == G.you){G.redFlash=0.35f;toast("Пусто… это был не он",900);try{AU.laugh(0.3f);}catch(System.Exception e){}}E.decoys.Splice(i,1);continue;}if((((((jt(s.bot) && jt(s.ai)) && s.state == "normal") && dxy(d.x,d.y,s.x,s.y) < 220) && !(s.ai.fakeT > G.t)) && random() < dt * 2)){s.ai.fakeT=G.t + rnd(2,3);s.ai.fx=d.x;s.ai.fy=d.y;s.ai.fakeFlee=null;s.ai.repairGen=null;}}
for(var i=jlen(E.sils) - 1;i >= 0;i--){E.sils[i].t+=dt;if(E.sils[i].t > E.sils[i].life){E.sils.Splice(i,1);}}
for(var i=jlen(E.fdrops) - 1;i >= 0;i--){E.fdrops[i].t+=dt;if(E.fdrops[i].t > E.fdrops[i].life){E.fdrops.Splice(i,1);}}
for(var i=jlen(E.ghosts) - 1;i >= 0;i--){var g=E.ghosts[i];g.t+=dt;if((g.t >= g.life || jt(g.by.gone))){G.fx.Add(new Fx{type="puff",x=g.x,y=g.y,t=0});E.ghosts.Splice(i,1);continue;}var s=nearestBy(G.surv,g,900,(o)=>o.state == "normal");if(jt(s)){v38Follow(g,s.x,s.y,EC.GH_SPD,dt);}else {if((!jt(g.wand) || dxy(g.x,g.y,g.wand.x,g.wand.y) < 30)){var (tx,ty)=randomFloor();g.wand=new O_wand{x=tx * TS + 16,y=ty * TS + 16};}else {v38Follow(g,g.wand.x,g.wand.y,EC.GH_SPD * 0.7f,dt);}}foreach(var o in G.surv){if(o.state != "normal"){continue;}var d=dxy(o.x,o.y,g.x,g.y);if(((((jt(o.bot) && jt(o.ai)) && d < 200) && !(o.ai.fakeT > G.t)) && random() < dt * 3)){o.ai.fakeT=G.t + rnd(2,3);o.ai.fx=g.x;o.ai.fy=g.y;o.ai.fakeFlee=null;o.ai.repairGen=null;}if((d < EC.GH_SCARE && !(g.scared.get(o) > G.t))){g.scared.set(o,G.t + 4);v38StunSurv(o,0.6f,"scare");o.revealT=Mathf.Max(jor(o.revealT,0),2);if(o == G.you){G.redFlash=0.6f;G.shake=0.5f;vib(new float[]{60,40,120});if(jt(AU.scream)){AU.scream();}}msg(o.ch.name + " " + gw(o,"испугался","испугалась") + " отголоска!","#9fe8ff");}}}
for(var i=jlen(E.zones) - 1;i >= 0;i--){E.zones[i].t+=dt;if(E.zones[i].t >= E.zones[i].life){E.zones.Splice(i,1);}}
foreach(var k in G.killers){if((!jt(isV38K(k)) || jt(k.gone))){continue;}var K=k38(k);if(K.tpCd > 0){K.tpCd-=dt;}if(K.tpWait > 0){K.tpWait-=dt;if(K.tpWait <= 0){K.tpWait=0;if((!jt(k.carry) && k.stun <= 0)){jsPower(k);}}}Ent best=null;float bd=300;foreach(var s in G.surv){if((s.state != "normal" || s.invis > 0)){continue;}var d=dist(k,s);if((d < bd && jt(los(k.x,k.y,s.x,s.y)))){bd=d;best=s;}}if((jt(best) && (!jt(K.cs) || K.cs == best))){if(K.cs != best){K.cs=best;K.cT=0;}K.cT+=dt;K.lost=0;if((K.cT > 2.5f && G.t - K.chaseSaid > 14)){K.chaseSaid=G.t;v38Say(k,"chase");}}else {if(jt(K.cs)){K.lost+=dt;var s=K.cs;if(s.state != "normal"){K.cs=null;}else {if((K.lost > 5 || dist(k,s) > 520)){if(K.cT >= 3){if((jt(isJester(k)) && K.grudge < JS_.GRUDGE_MAX)){K.grudge=Mathf.Min(JS_.GRUDGE_MAX,K.grudge + JS_.GRUDGE);E.stats.grudge++;if(k == G.you){toast("Обида: +" + jround(K.grudge * 100) + "% скорости",1200);}}v38Say(k,"escape");}K.cs=null;K.cT=0;}}}}}
        }
        // [zc_v38b_game.js] patch 6
        public static void v33Update__6(float dt)
        {
v33Update__5(dt);
try{v38Update(dt);}catch(System.Exception e){console.error(e);}
        }
        // [zc_v38b_game.js]
        public static bool v38BotSurv(Ent s, float dt)
        {
if((!jt(G.v38) || s.state != "normal")){return false;}
var E=G.v38;var ai=s.ai;
if(!jt(ai)){return false;}
if(((s.v38stun > 0 || s.v38sleep > 0) || jt(s.v38pup))){s.wantX=s.wantY=0;return true;}
foreach(var z in E.zones){var d=dxy(s.x,s.y,z.x,z.y);if((d < z.r && (jor(s.v38zT,0)) > 0.8f + 1.5f * (1.2f - (jor(G.diff.sSmart,1))))){var a=Mathf.Atan2(s.y - z.y,s.x - z.x);aiGo(s,z.x + Mathf.Cos(a) * (z.r + 40),z.y + Mathf.Sin(a) * (z.r + 40),dt);s.sprint=true;ai.repairGen=null;return true;}}
return false;
        }
        // [zc_v38b_game.js]
        public static bool v38BotKiller(Killer k, float dt)
        {
var ai=k.ai;var K=k38(k);
if((((k.stun > 0 || k.channel > 0) || jt(k.search)) || k.count > 0)){return false;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
var d=(jt(t) ? dist(k,t) : 1e9f);
void aim(float spd){var tt=(float)d / spd;k.face=Mathf.Atan2(t.y + (jor(ai.lastVY,0)) * tt * 30 - k.y,t.x + (jor(ai.lastVX,0)) * tt * 30 - k.x);}
if(jt(isJester(k))){if((((!jt(k.carry) && k.powCd <= 0) && jlen(jsBoxes(k)) < JS_.BOX_MAX) && !jt(t))){var g=nearestBy(G.gens,k,150,(g)=>!jt(g.done));if(((jt(g) && !jt(jsBoxes(k).Any((b)=>dxy(b.x,b.y,k.x,k.y) < JS_.BOX_GAP + 40))) && random() < dt * V38BOT.box)){killerPower(k);}}if(((((((jt(t) && !jt(k.carry)) && (jor(k.powCd2,0)) <= 0) && d > 70) && d < JS_.BALL_RANGE - 60) && jt(clearPath(k.x,k.y,t.x,t.y,5))) && random() < dt * V38BOT.ball)){aim(JS_.BALL_SPD);killerPower2(k);return true;}if(((((!jt(K.joke) && !jt(k.carry)) && G.t > 50) && jlen(G.surv.WhereL((s)=>s.state == "normal")) >= 2) && random() < dt * V38BOT.joke * ((jt(t) ? 3 : 1)))){killerPower3(k);}if(((((!jt(k.carry) && jlen(jsBoxes(k)) >= JS_.BOX_MAX) && K.tpCd <= 0) && ai.state == "hunt") && dxy(k.x,k.y,ai.lastX,ai.lastY) > 500)){var b=jsTpTarget(k);if(((jt(b) && dxy(b.x,b.y,ai.lastX,ai.lastY) < dxy(k.x,k.y,ai.lastX,ai.lastY) * 0.5f) && random() < dt * V38BOT.tp)){killerPower(k);}}return false;}
if(jt(isEcho(k))){var gh=v38G().ghosts.Find1((g)=>g.by == k);if(((((((jt(t) && !jt(k.carry)) && k.powCd <= 0) && d > 90) && d < EC.TH_RANGE - 30) && jt(clearPath(k.x,k.y,t.x,t.y,5))) && random() < dt * V38BOT.th)){aim(EC.TH_SPD);killerPower(k);return true;}if(((((!jt(gh) && !jt(k.carry)) && (jor(k.powCd2,0)) <= 0) && ((ai.state == "hunt" || (ai.state == "patrol" && (jor(ai.noSeeT,0)) > 6)) || (jt(t) && d > 260))) && random() < dt * V38BOT.dbl)){killerPower2(k);}if((jt(gh) && !jt(k.carry))){var s=nearestBy(G.surv,gh,140,(o)=>o.state == "normal");if(((jt(s) && dist(k,s) > dxy(gh.x,gh.y,s.x,s.y) + 180) && random() < dt * V38BOT.swap)){killerPower2(k);return true;}}if((!jt(k.carry) && (jor(k.powCd3,0)) <= 0)){var g=nearestBy(G.gens,k,140,(g)=>jand((!jt(g.done) && g.rep > 0),G.surv.Any((s)=>(s.state == "normal" && dxy(s.x,s.y,g.x,g.y) < 60))));if(((jt(g) || (jt(t) && d < 70)) && random() < dt * V38BOT.zone)){killerPower3(k);}}return false;}
return false;
        }
        // [zc_v38b_game.js] patch 5
        public static bool botKillerV31__5(float k, float dt)
        {
if((jt(isV38K(k)) && jt(v38BotKiller(k,dt)))){return true;}
return botKillerV31__4(k,dt);
        }
        // [zc_v38b_game.js] patch 2
        public static void endRound__2()
        {
try{if((jt(G) && !jt(G.v38end))){G.v38end=true;var dead=jlen(G.surv.WhereL((s)=>s.state == "dead"));if(dead >= Mathf.Ceil(jlen(G.surv) / 2f)){var k=G.killers.Find1(isV38K);if(jt(k)){v38Say(k,"win");}}}}catch(System.Exception e){}
{endRound__1();return;}
        }
        // [zc_v38b_game.js]
        public static O_V38_DUO V38_DUO=new O_V38_DUO{CD_TAX=0.5f};
        // [zc_v38b_game.js] patch 1
        public static void v38Update__1(float dt)
        {
v38Update__0(dt);
if(((!jt(G) || !jt(G.killers)) || jlen(G.killers) < 2)){return;}
foreach(var k in G.killers){if(!jt(isV38K(k))){continue;}foreach(var f in new string[]{"powCd","powCd2","powCd3"}){if((jor(k[f],0)) > 0){k[f]+=dt * V38_DUO.CD_TAX;}}}
        }
        public static void __init_zc_v38b_game_js()
        {
            try{window.JS_=JS_;}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.EC=EC;}catch(Exception _ex){Debug.LogException(_ex);}
            try{window.V38BOT=V38BOT;}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
