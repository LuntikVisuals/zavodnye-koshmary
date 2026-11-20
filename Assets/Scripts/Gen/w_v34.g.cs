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
        // [w_v34.js]
        public static float RY_WH_TIME=0;
        // [w_v34.js] patch 1
        public static float newRound__1(float role, float opt)
        {
whResetLock();
var g=newRound__0(role,opt);
if((jt(G.notes) && jt(jlen(G.notes)))){var used=new HashSet<object>(G.notes.SelectL((n)=>n.id));if(jt(isWinslow())){var hl=shuffle(HOUSE_NOTES.WhereL((id)=>!jt(S.notes.Contains(id))));foreach(var n in G.notes){if(jt(NOTEMAP[n.id].house)){continue;}var id=hl.Find1((x)=>!jt(used.has(x)));if(jt(id)){used.delete(n.id);used.add(id);n.id=id;}}}else {var pool=shuffle((NOTES.WhereL((n)=>((!jt(n.house) && !jt(S.notes.Contains(n.id))) && !jt(used.has(n.id))))).SelectL((n)=>n.id));G.notes=G.notes.WhereL((n)=>{if(!jt(NOTEMAP[n.id].house)){return true;}var id=jshift(pool);if(jt(id)){n.id=id;return true;}return false;});}}
if(jt(isWinslow())){G.whCode=0;G.whLockOpen=false;if(!jt(G.ev)){G.timer+=RY_WH_TIME;}foreach(var (tx,ty) in MAPDEF.BED_HIDE){G.hides.Add(new Hide{type="table",bed=true,tx=tx,ty=ty,x=tx * TS + 16,y=ty * TS + 16,occ=null,shake=0});}}
return g;
        }
        // [w_v34.js] patch 1
        public static float findInteractS__1(float s)
        {
var c=findInteractS__0(s);
if(((jt(c) && c.type == "hide") && jt(isWinslow()))){c.label=(jt(c.o.bed) ? "Под кровать" : (c.o.type == "locker" ? "В шкаф" : "Под стол"));}
return c;
        }
        // [w_v34.js] patch 1
        public static void doInteractS__1(float s, Cv c)
        {
var isHouseNote=jand((jt(c) && c.type == "note"),isWinslow());
doInteractS__0(s,c);
if((jt(isHouseNote) && jt(G))){G.whCode=(jor(G.whCode,0)) + 1;if(jt(whLockClosed())){if(G.whCode >= 2){whOpenLock("code");}else {setTimeout(()=>{if((jt(G) && !jt(G.over))){toast("В записке — половина кода от запертой комнаты на чердаке (1/2)",2200);}},2700);}}}
        }
        // [w_v34.js]
        public static void whUpdate(float dt)
        {
if(!jt(isWinslow())){return;}
if((jt(whLockClosed()) && (jt(G.power) || (jor(G.whCode,0)) >= 2))){whOpenLock((jt(G.power) ? "power" : "code"));}
        }
        // [w_v34.js]
        public static float lampHidden(Ent l)
        {
return ((jt(isWinslow()) && jt(G)) && whFloorOfY(l.y) != floorOf(viewEnt()));
        }
        // [w_v34.js] patch 1
        public static void renderDark__1(float V, float vis, float cx, float cy, float x0, float y0, float vw, float vh)
        {
renderDark__0(V,vis,cx,cy,x0,y0,vw,vh);
if(!jt(isWinslow())){return;}
var c=dctx;var s=VS * DKS;var f=floorOf(V);
c.setTransform(s,0,0,s,dk.width / 2f - cx * s,dk.height / 2f - cy * s);
c.globalCompositeOperation="source-over";
var B=new[]{new[]{3,-400,WH_FLOOR_Y[0]},new[]{2,WH_FLOOR_Y[0],WH_FLOOR_Y[1]},new[]{1,WH_FLOOR_Y[1],MH * TS + 400}};
foreach(var (fl,a,b) in B){if(fl == f){continue;}c.fillCol="rgba(2,3,10,.94)";c.fillRect(-400,a,MW * TS + 800,b - a);}
c.globalCompositeOperation="source-over";
        }
        // [w_v34.js]
        public static O_RY RY=new O_RY{FLY_T=10,FLY_SPD=1.4f,APPLE_T=1.0f,BOOK_T=1.2f,BOOK_DUR=40,BOOK_SLOW=0.9f,BOOK_SEEN=30,EYES_T=60,STAGE_T=10,RAGE_MAX=20,RAGE_X=10,STUN_RED=0.9f,SPD_PER=0.005f,DMG2_PER=0.02f,XRAY_BOT=350,WIGGLE=1.5f,BOOK_XRAY_BOT=350,DECAY=false,DECAY_AFTER=30,DECAY_EVERY=5};
        // [w_v34.js]
        public static bool isRyuk(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "ryuk")));
        }
        // [w_v34.js]
        public static float ryRageOf(Killer k)
        {
return (jt(isRyuk(k)) ? jor(k.rage,0) : 0);
        }
        // [w_v34.js]
        public static void ryInit(Killer k)
        {
if(jt(k.ryInit)){return;}
k.ryInit=true;
k.rage=0;
k.flyT=0;
k.str1=false;
k.ryAct=null;
k.seen=new O_seen{};
k.lastGain=(jt(G) ? G.t : 0);
k.decayT=0;
        }
        // [w_v34.js]
        public static void ryRage(Killer k, float n, float why)
        {
ryInit(k);
var was=k.rage;
k.rage=clamp(k.rage + n,0,RY.RAGE_MAX);
k.lastGain=G.t;
k.decayT=0;
if(jt(G.ryStats)){G.ryStats.rage=Mathf.Max(G.ryStats.rage,k.rage);}
if((was < RY.RAGE_X && k.rage >= RY.RAGE_X)){msg("Глаза Ryuk налились красным — он видит всех!","#ff4a4a");AU.tone(70,0.8f,"sawtooth",0.18f * Mathf.Max(0.35f,vAt(k.x,k.y,800)),new JO{{"slide",40}});if(k == G.you){toast("Ярость " + k.rage + "/20: красные глаза — видишь всех выживших сквозь стены",2000);}}else {if((k == G.you && n > 0)){toast("Ярость +" + n + ((jt(why) ? " · " + why : "")) + " (" + k.rage + "/20)",1300);}}
        }
        // [w_v34.js]
        public static bool ryVisible(Killer k, Surv s)
        {
if(((((s.state == "dead" || s.state == "escaped") || s.state == "hidden") || s.state == "vent") || s.state == "tent")){return false;}
if(s.invis > 0){return false;}
var d=dist(k,s);
return jor(jor(jand(d < 430,los(k.x,k.y,s.x,s.y)),s.dnT > 0),k.rage >= RY.RAGE_X);
        }
        // [w_v34.js]
        public static float ryBookTarget(Killer k)
        {
ryInit(k);
object best=null;float bs=-1e9f;
foreach(var s in G.surv){if((s.state == "dead" || s.state == "escaped")){continue;}var seenAgo=G.t - ((k.seen[(int)s.idx] == null ? -999 : k.seen[(int)s.idx]));var vis=(jt(ryVisible(k,s)) && !((s.dnT > 0 && k.rage < RY.RAGE_X)));if((!jt(vis) && seenAgo > RY.BOOK_SEEN)){continue;}var sc=((jt(vis) ? 400 : 200 - seenAgo * 4)) - dist(k,s) * 0.2f - ((s.dnT > 0 ? 600 : 0)) + ((s.state == "normal" ? 50 : 0)) + (((s.state == "stage" || s.state == "carried") ? -500 : 0));if(sc > bs){bs=sc;best=s;}}
return best;
        }
        // [w_v34.js]
        public static bool ryFly(Killer k)
        {
ryInit(k);
if(k.flyT > 0){return false;}
k.flyT=RY.FLY_T;
AU.whoosh();
AU.noise(0.6f,0.35f * Mathf.Max(0.35f,vAt(k.x,k.y,700)),new JO{{"f",500},{"slide",200},{"q",0.6f}});
makeNoise(k.x,k.y,280,"run",k);
G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#3a3448",r=56});
if(jt(G.ryStats)){G.ryStats.fly++;}
if(k == G.you){toast("Полёт 10 с: быстрее и над мебелью",1300);}else {if(((G.role == 's' && jt(listener())) && dist(listener(),k) < 600)){msg("Хлопанье чёрных крыльев…","#c8c0e0");}}
return true;
        }
        // [w_v34.js]
        public static bool ryApple(Killer k)
        {
ryInit(k);
if(jt(k.str1)){if(k == G.you){toast("«Сила 1» уже готова — бей!",1100);}return false;}
k.channel=k.channelMax=RY.APPLE_T;
k.channelTo=null;
k.ryAct="apple";
AU.tone(300,0.12f,"square",0.08f * Mathf.Max(0.3f,vAt(k.x,k.y,500)));
return true;
        }
        // [w_v34.js]
        public static bool ryBook(Killer k)
        {
ryInit(k);
var s=ryBookTarget(k);
if(!jt(s)){if(k == G.you){toast("Тетрадь: нужен выживший, которого ты видишь или видел недавно",1600);}return false;}
k.channel=k.channelMax=RY.BOOK_T;
k.channelTo=null;
k.ryAct="book";
k.ryBookT=s;
AU.noise(1.1f,0.12f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",3200},{"q",2}});
if(k == G.you){toast("Вписываешь имя: " + s.ch.name + "…",1200);}
return true;
        }
        // [w_v34.js]
        public static void ryActDone(Killer k)
        {
var a=k.ryAct;
k.ryAct=null;
if(a == "apple"){k.str1=true;AU.noise(0.15f,0.4f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",1400},{"q",1}});G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#ff3a3a",r=30});if(jt(G.ryStats)){G.ryStats.apple++;}if(k == G.you){toast("Хрусть! «Сила 1»: следующий удар сразу сбивает с ног",1600);}else {if(((G.role == 's' && jt(listener())) && dist(listener(),k) < 420)){msg("Где-то рядом хрустнуло яблоко…","#ff9a9a");}}return;}
if(a == "book"){var s=k.ryBookT;k.ryBookT=null;if(((!jt(s) || s.state == "dead") || s.state == "escaped")){k.powCd3=Mathf.Min(k.powCd3,8);return;}s.dnT=RY.BOOK_DUR;ryRage(k,1,"Тетрадь");if(jt(G.ryStats)){G.ryStats.book++;}G.fx.Add(new Fx{type="ryname",x=k.x,y=k.y - 30,t=0,text=s.ch.name});msg("Ryuk вписал имя «" + s.ch.name + "» в Тетрадь смерти","#d8d0ff");AU.tone(110,0.6f,"sine",0.12f,new JO{{"slide",70}});if(s == G.you){G.redFlash=0.6f;toast("Твоё имя в Тетради смерти! 40 с ты медленнее, и Ryuk видит тебя сквозь стены",2400);}}
        }
        // [w_v34.js] patch 1
        public static float v31Power__1(float k)
        {
if(jt(isRyuk(k))){return ryFly(k);}
return v31Power__0(k);
        }
        // [w_v34.js] patch 1
        public static bool killerPower2__1(Killer k)
        {
if(!jt(isRyuk(k))){return killerPower2__0(k);}
if((((((k.powCd2 > 0 || k.stun > 0) || k.channel > 0) || k.count > 0) || jt(k.search)) || jt(k.gone))){return false;}
var ok=ryApple(k);
if(jt(ok)){k.powCd2=k.ch.pow2.cd;}
return ok;
        }
        // [w_v34.js] patch 1
        public static bool killerPower3__1(Killer k)
        {
if(!jt(isRyuk(k))){return killerPower3__0(k);}
if(((((((jor(k.powCd3,0)) > 0 || k.stun > 0) || k.channel > 0) || k.count > 0) || jt(k.search)) || jt(k.gone))){return false;}
var ok=ryBook(k);
if(jt(ok)){k.powCd3=k.ch.pow3.cd;}
return ok;
        }
        // [w_v34.js] patch 2
        public static float killerSpeed__2(Killer k)
        {
var v=killerSpeed__1(k);
if(((!jt(isRyuk(k)) || v <= 0) || k.lunge > 0)){return v;}
return v * (1 + ryRageOf(k) * RY.SPD_PER) * ((k.flyT > 0 ? RY.FLY_SPD : 1));
        }
        // [w_v34.js] patch 2
        public static float survSpeed__2(Surv s)
        {
var v=survSpeed__1(s);
return (s.dnT > 0 ? v * RY.BOOK_SLOW : v);
        }
        // [w_v34.js]
        public static bool RY_FLYING=false;
        // [w_v34.js] patch 1
        public static void resolve__1(Ent e)
        {
if((e.kind == 'k' && e.flyT > 0)){RY_FLYING=true;try{{resolve__0(e);return;}}finally{RY_FLYING=false;}}
{resolve__0(e);return;}
        }
        // [w_v34.js] patch 2
        public static float hurtSurv__2(Surv s, Killer k, string kind)
        {
if(((!jt(isRyuk(k)) || s.state != "normal") || s.inv > 0)){return hurtSurv__1(s,k,kind);}
var hp0=s.hp;
float mode=0;
if((jt(k.str1) && s.hp > 1)){s.hp=1;mode=1;}else {if((s.hp > 1 && random() < ryRageOf(k) * RY.DMG2_PER)){s.hp=1;mode=2;}}
var r=hurtSurv__1(s,k,kind);
if(!jt(r)){s.hp=hp0;return r;}
if(jt(k.str1)){k.str1=false;if(mode == 1){msg("«Сила 1»: Ryuk сбил " + s.ch.name + " с ног одним ударом!","#ff6a6a");if(jt(G.ryStats)){G.ryStats.str1Downs++;}}}else {if(mode == 2){msg("Ярость Ryuk: удар снял сразу два здоровья!","#ff6a6a");if(jt(G.ryStats)){G.ryStats.dbl++;}}}
return r;
        }
        // [w_v34.js] patch 2
        public static void downSurv__2(float s, Killer k)
        {
downSurv__1(s,k);
if(jt(isRyuk(k))){k.lastGain=G.t;k.decayT=0;}
        }
        // [w_v34.js] patch 1
        public static void stunKiller__1(Killer k, float t, float by)
        {
if(((jt(isRyuk(k)) && k.stun <= 0) && !jt(k.gone))){if(jt(k.ryAct)){k.ryAct=null;k.ryBookT=null;}if(ryRageOf(k) >= RY.RAGE_X){t*=RY.STUN_RED;}}
{stunKiller__0(k,t,by);return;}
        }
        // [w_v34.js] patch 1
        public static void dropCarried__1(Killer k, float stunned)
        {
var s=k.carry;
dropCarried__0(k,stunned);
if(((jt(isRyuk(k)) && jt(s)) && s.state == "normal")){s.eyesT=RY.EYES_T;if(jt(G.ryStats)){G.ryStats.eyes++;}msg(s.ch.name + " " + gw(s,"вырвался","вырвалась") + " у Ryuk и теперь видит бога смерти сквозь стены (60 с)","#ffe08a");if(s == G.you){toast("Глаза бога смерти: 60 с ты видишь Ryuk сквозь стены",2000);}}
        }
        // [w_v34.js] patch 1
        public static bool killerVisibleTo__1(Surv s, Killer k)
        {
k=jor(k,nearestKiller(s));
if((((s.eyesT > 0 && jt(isRyuk(k))) && !jt(k.gone)) && dist(s,k) < 330)){return true;}
return killerVisibleTo__0(s,k);
        }
        // [w_v34.js] patch 1
        public static void placeOnStage__1(Killer k)
        {
var s=k.carry;
placeOnStage__0(k);
if(((jt(isRyuk(k)) && jt(s)) && s.state == "stage")){s.stageT=RY.STAGE_T;s.stageMax=RY.STAGE_T;s.ryDoom=k;msg("У " + s.ch.name + " 10 секунд. Спасите!","#ff5060");if(s == G.you){toast("Ryuk положил тебя на сцену: 10 секунд до конца, если не спасут",2200);}}
        }
        // [w_v34.js] patch 1
        public static void rescue__1(Surv s, float by)
        {
s.ryDoom=null;
s.stageMax=null;
rescue__0(s,by);
        }
        // [w_v34.js]
        public static List<List<string>> RY_CAUSES=new List<List<string>>{("Сердечный приступ",5),("Самоубийство",10)};
        // [w_v34.js] patch 1
        public static void elimSurv__1(Surv s, float why)
        {
var k=s.ryDoom;
var doom=((why == "stage" && jt(k)) && s.state == "stage");
s.ryDoom=null;
var n0=jlen(G.msgs);
elimSurv__0(s,why);
if((jt(doom) && s.state == "dead")){if((jlen(G.msgs) >= n0 && jt(jlen(G.msgs)))){jpop(G.msgs);}var c=pick(RY_CAUSES);s.fate="ryuk";msg(s.ch.name + " — " + c[0],"#ff4a5a");if(jt(G.ryStats)){G.ryStats.causes.Add(c[0]);}ryRage(k,c[1],c[0]);}
        }
        // [w_v34.js] patch 1
        public static bool killerSees__1(float k, Surv s)
        {
if(jt(killerSees__0(k,s))){return true;}
if(((!jt(isRyuk(k)) || s.state != "normal") || s.invis > 0)){return false;}
var d=dist(k,s);
if((s.dnT > 0 && d < RY.BOOK_XRAY_BOT)){return true;}
return (ryRageOf(k) >= RY.RAGE_X && d < RY.XRAY_BOT);
        }
        // [w_v34.js]
        public static bool botRyuk(Killer k, float dt)
        {
ryInit(k);
var ai=k.ai;
if(jt(k.carry)){return false;}
var D=G.diff;
var chasing=jand(ai.state == "chase",ai.tgt);
var dT=(jt(chasing) ? dist(k,ai.tgt) : 1e9f);
if((((!jt(k.str1) && k.powCd2 <= 0) && dT > 200) && random() < dt * 0.9f * D.kSpd)){if(jt(killerPower2(k))){return true;}}
if((((jor(k.powCd3,0)) <= 0 && dT > 90) && random() < dt * 0.8f)){var t=ryBookTarget(k);if((jt(t) && jt(killerPower3(k)))){return true;}}
if((k.powCd <= 0 && k.flyT <= 0)){if((((jt(chasing) && dT > 100) && dT < 500) && random() < dt * 2)){killerPower(k);}else {if(((ai.state == "hunt" && dxy(k.x,k.y,ai.lastX,ai.lastY) > 420) && random() < dt * 0.7f)){killerPower(k);}else {if((jt(G.power) && random() < dt * 0.05f)){killerPower(k);}}}}
return false;
        }
        // [w_v34.js] patch 1
        public static bool botKillerV31__1(float k, float dt)
        {
if((jt(isRyuk(k)) && jt(botRyuk(k,dt)))){return true;}
return botKillerV31__0(k,dt);
        }
        // [w_v34.js]
        public static void v34Update(float dt)
        {
whUpdate(dt);
foreach(var s in G.surv){if(s.dnT > 0){s.dnT=Mathf.Max(0,s.dnT - dt);}if(s.eyesT > 0){s.eyesT=Mathf.Max(0,s.eyesT - dt);}}
if(RY.WIGGLE > 1){foreach(var k in G.killers){var s=k.carry;if(((jt(isRyuk(k)) && jt(s)) && s.state == "carried")){s.wiggle+=dt / 20f * (RY.WIGGLE - 1);if((s.wiggle >= 1 && s != G.you)){dropCarried(k,true);}}}}
foreach(var k in G.killers){if((!jt(isRyuk(k)) || jt(k.gone))){continue;}ryInit(k);if(k.flyT > 0){k.flyT=Mathf.Max(0,k.flyT - dt);if(random() < dt * 3){AU.noise(0.25f,0.08f * vAt(k.x,k.y,520),new JO{{"f",420},{"q",0.7f}});}if(k.flyT <= 0){G.fx.Add(new Fx{type="dust",x=k.x,y=k.y,t=0});if(k == G.you){toast("Ryuk приземлился",800);}}}if(((jt(k.ryAct) && k.channel <= 0) && k.stun <= 0)){ryActDone(k);}foreach(var s in G.surv){if((s.state == "dead" || s.state == "escaped")){continue;}if(jt(ryVisible(k,s))){k.seen[(int)s.idx]=G.t;}}if(((jt(RY.DECAY) && k.rage > 0) && G.t - k.lastGain > RY.DECAY_AFTER)){k.decayT+=dt;if(k.decayT >= RY.DECAY_EVERY){k.decayT=0;k.rage=Mathf.Max(0,k.rage - 1);}}}
if(jt(G.fx)){foreach(var f in G.fx){if(f.type == "ryname"){f.y-=dt * 8;}}}
        }
        // [w_v34.js] patch 1
        public static void v33Update__1(float dt)
        {
v33Update__0(dt);
v34Update(dt);
        }
        // [w_v34.js] patch 1
        public static float addKillerEnt__1(string id, float bot, float sk, float sp)
        {
var k=addKillerEnt__0(id,bot,sk,sp);
if(jt(isRyuk(k))){ryInit(k);G.ryStats=new O_ryStats{fly=0,apple=0,book=0,str1Downs=0,dbl=0,eyes=0,rage=0,causes=new List<object>{}};}
return k;
        }
    }
}
