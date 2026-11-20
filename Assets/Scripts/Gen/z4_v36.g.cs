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
        // [z4_v36.js]
        public static O_EN EN=new O_EN{CAST=5,MIMIC_T=60,WORM_SPD=100,WORM_LIFE=60,WORM_N=2,SPIN_T=5,WORM_SLOW=0.85f,WORM_BURN=0.6f,HATCH_R=64,SAW_R=380};
        // [z4_v36.js]
        public static Dictionary<string,float> MK=new Dictionary<string,float>{{"VERD_T",25},{"VERD_R",330},{"SWORD_R",60},{"SWORD_ARC",0.95f},{"DEL_R",48},{"DEL_T",1.1f},{"STUN_MUL",1.3f},{"STEP_WALK",4},{"STEP_RUN",9}};
        // [z4_v36.js]
        public static bool isEnnard(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "ennard")));
        }
        // [z4_v36.js]
        public static bool isMikami(Killer k)
        {
return !(!((((jt(k) && k.kind == 'k') && jt(k.ch)) && k.ch.id == "mikami")));
        }
        // [z4_v36.js]
        public static float e36G()
        {
if(!jt(G.e36)){G.e36=new O_e36{hats=new List<O_hats_e>{},worms=new List<object>(),steps=new List<object>(),stepT=new O_stepT{}};G.e36stats=new O_e36stats{mimic=0,worms=0,wormHits=0,verd=0,del=0,sword=0,hatch=0};}
return G.e36;
        }
        // [z4_v36.js]
        public static float enMimicTargets(float k)
        {
return G.surv.WhereL((s)=>(s.state != "dead" && s.state != "escaped"));
        }
        // [z4_v36.js]
        public static bool enStartMimic(Killer k, float sid)
        {
var s=G.surv.Find1((o)=>o.ch.id == sid);
if(((((!jt(s) || jt(k.carry)) || k.stun > 0) || k.channel > 0) || k.mimCast > 0)){return false;}
e36G();
k.mimCast=EN.CAST;
k.mimicId=sid;
k.mimicT=0;
k.powCd=k.ch.pow.cd;
G.e36stats.mimic++;
G.e36.hats.Add(new O_hats_e{x=k.x + rnd(-6,6),y=k.y + rnd(-6,6),a=rnd(-0.6f,0.6f),t=0});
if(jlen(G.e36.hats) > 6){jshift(G.e36.hats);}
AU.noise(1.4f,0.16f * Mathf.Max(0.3f,vAt(k.x,k.y,600)),new JO{{"f",900},{"q",3},{"attack",0.1f}});
if(jt(AU.servo)){AU.servo(0.6f);}
if(k == G.you){toast("Превращение… 5 с: провода сползают",1500);}
return true;
        }
        // [z4_v36.js]
        public static void enEndMimic(Killer k, float why)
        {
if((!(k.mimicT > 0) && !(k.mimCast > 0))){return;}
var was=k.mimicT > 0;
k.mimicT=0;
k.mimCast=0;
G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});
if(((((jt(was) && why != "time") && G.role == 's') && jt(listener())) && dist(listener(),k) < 500)){msg("Это был не человек! Ennard сбросил маскировку","#8ad8ff");}
if(k == G.you){toast((why == "time" ? "Маскировка закончилась" : "Маскировка спала"),1000);}
        }
        // [z4_v36.js]
        public static bool enMimicPower(Killer k)
        {
if(k.mimicT > 0){enEndMimic(k,"self");return true;}
if(jt(k.carry)){if(k == G.you){toast("Сначала отнеси пойманного",900);}return false;}
if(jt(k.bot)){var L=enMimicTargets(k).WhereL((s)=>dist(s,k) > 300);var s=pick((jt(jlen(L)) ? L : enMimicTargets(k)));if(!jt(s)){return false;}return enStartMimic(k,s.ch.id);}
e36Menu("mimic",k);
return false;
        }
        // [z4_v36.js]
        public static bool enWorms(Killer k)
        {
if(jt(k.carry)){if(k == G.you){toast("С пойманным не получится",900);}return false;}
e36G();
for(int i=0;i < EN.WORM_N;i++){var a=k.face + PI + (i - 1) * 0.7f;G.e36.worms.Add(new O_worms_e{x=k.x + Mathf.Cos(a) * 16,y=k.y + Mathf.Sin(a) * 16,a=a,t=0,life=EN.WORM_LIFE,by=k,tgt=null,path=null,pi=0,rp=0,burn=0,r=6,ph=random() * 6,hist=new List<object>{}});}
k.e36shake=0.6f;
G.e36stats.worms++;
AU.noise(0.6f,0.14f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"f",2400},{"q",2}});
AU.tone(180,0.4f,"sawtooth",0.06f * Mathf.Max(0.3f,vAt(k.x,k.y,500)),new JO{{"slide",90}});
if(k == G.you){toast("Черви ищут выживших (1 мин)",1300);}else {if((G.role == 's' && dist(listener(),k) < 600)){msg("Что-то зашуршало проводами…","#8ad8ff");}}
return true;
        }
        // [z4_v36.js]
        public static void wormStep(Ent w, float dt)
        {
w.t+=dt;
w.ph+=dt * 9;
w.rp-=dt;
if(((((!jt(w.tgt) || w.rp <= 0) || w.tgt.state == "dead") || w.tgt.state == "escaped") || jt(w.tgt.e36worm))){w.rp=1.5f;object b=null;float bd=900;foreach(var s in G.surv){if((((s.state != "normal" && s.state != "hidden") || jt(s.e36worm)) || s.invis > 0)){continue;}var d=dist(w,s);if(d < bd){bd=d;b=s;}}w.tgt=b;w.path=null;}
var s=w.tgt;
if(!jt(s)){return;}
if((!jt(w.path) || w.pt <= 0)){w.pt=0.8f;w.path=findPath(Mathf.Floor((float)w.x / TS),Mathf.Floor((float)w.y / TS),Mathf.Floor((float)s.x / TS),Mathf.Floor((float)s.y / TS),true);w.pi=0;}
w.pt-=dt;
var tx=s.x;var ty=s.y;
var d0=dist(w,s);
if(((jt(w.path) && jt(jlen(w.path))) && d0 > 48)){while((w.pi < jlen(w.path) - 1 && dxy(w.x,w.y,w.path[w.pi][0] * TS + 16,w.path[w.pi][1] * TS + 16) < 10)){w.pi++;}tx=w.path[w.pi][0] * TS + 16;ty=w.path[w.pi][1] * TS + 16;}
var d=jor(dxy(w.x,w.y,tx,ty),1);
var sp=EN.WORM_SPD * ((G.outage > 0 ? 1.1f : 1)) * dt;
var nx=w.x + ((float)(tx - w.x)) / d * Mathf.Min(sp,d);var ny=w.y + ((float)(ty - w.y)) / d * Mathf.Min(sp,d);
var it=I(Mathf.Floor((float)nx / TS),Mathf.Floor((float)ny / TS));
if((jt(inB(Mathf.Floor((float)nx / TS),Mathf.Floor((float)ny / TS))) && tiles[it] != 1)){w.x=nx;w.y=ny;}else {w.x+=rnd(-2,2);w.y+=rnd(-2,2);w.path=null;}
w.a=Mathf.Atan2(ty - w.y,tx - w.x);
w.hist.Unshift(new JO{{"x",w.x},{"y",w.y}});
if(jlen(w.hist) > 12){jlen(w.hist)=12;}
if(dist(w,s) < s.r + 8){if(s.state == "hidden"){exitHide(s);}if((s.state == "normal" && s.inv <= 0)){var ok=hurtSurv(s,w.by,"worm");w.life=0;if(!jt(ok)){return;}s.e36worm=true;s.e36spin=0;s.revealT=Mathf.Max(s.revealT,8);G.e36stats.wormHits++;G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#8ad8ff",r=30});AU.tone(320,0.25f,"sawtooth",0.1f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"slide",160}});msg("Проволочный червь вцепился в " + s.ch.name + "!","#8ad8ff");if(s == G.you){toast("Червь на тебе! Зажми «Действие» и кружись 5 с, чтобы стряхнуть",2400);G.shake=0.3f;vib(90);}}}
var lit=false;
foreach(var o in G.surv){if(((o.state == "normal" && jt(litBySurv(o,w))) && dist(o,w) < 200)){lit=true;break;}}
if(jt(lit)){w.burn+=dt;if(w.burn >= EN.WORM_BURN){w.life=0;G.fx.Add(new Fx{type="spark",x=w.x,y=w.y,t=0});if(jt(AU.spark)){AU.spark();}}}else {w.burn=Mathf.Max(0,w.burn - dt * 0.5f);}
        }
        // [z4_v36.js]
        public static float enNearHatch(Killer k)
        {
return nearestBy(ventGrates(),k,EN.HATCH_R,(v)=>los(k.x,k.y,v.x,v.y));
        }
        // [z4_v36.js]
        public static bool enHatchGo(Killer k, Ent dest)
        {
var near=enNearHatch(k);
if(((!jt(near) || !jt(dest)) || jt(k.carry))){return false;}
if(dxy(dest.x,dest.y,near.x,near.y) < 40){return false;}
if(k.mimicT > 0){enEndMimic(k,"self");}
k.x=near.x;
k.y=near.y;
k.channel=k.channelMax=1.5f;
k.channelTo=new O_channelTo{x=dest.x,y=dest.y};
k.powCd3=k.ch.pow3.cd;
e36G();
G.e36stats.hatch++;
AU.locker(vAt(k.x,k.y,500));
AU.ventScrape(Mathf.Max(vAt(dest.x,dest.y,560),vAt(k.x,k.y,300) * 0.5f));
G.fx.Add(new Fx{type="grate",x=dest.x,y=dest.y,t=0});
G.fx.Add(new Fx{type="grate",x=near.x,y=near.y,t=0});
if(G.role == 's'){msg("По вентиляции поползли провода…","#8ad8ff");}else {if(k == G.you){toast("Провода в вентиляции…",1000);}}
return true;
        }
        // [z4_v36.js]
        public static bool enHatchPower(Killer k)
        {
if(((((k.powCd3 > 0 || k.stun > 0) || k.channel > 0) || k.mimCast > 0) || jt(k.gone))){return false;}
if(jt(k.carry)){if(k == G.you){toast("С пойманным в люк не пролезть",900);}return false;}
if(!jt(enNearHatch(k))){if(k == G.you){toast("Подойди к люку или решётке вентиляции",1200);}return false;}
if(jt(k.bot)){var p=powerTarget(k);object b=null;float bd=1e9f;foreach(var v in ventGrates()){if(dxy(v.x,v.y,k.x,k.y) < 300){continue;}var d=dxy(v.x,v.y,p.x,p.y);if(d < bd){bd=d;b=v;}}return enHatchGo(k,b);}
e36Menu("hatch",k);
return false;
        }
        // [z4_v36.js]
        public static float mkVerdTarget(Killer k)
        {
object b=null;float bs=1e9f;
foreach(var s in G.surv){if((s.state != "normal" || s.invis > 0)){continue;}var d=dist(k,s);if(d > MK.VERD_R){continue;}var a=Mathf.Abs(angDiff(k.face,Mathf.Atan2(s.y - k.y,s.x - k.x)));if((a > 1.25f && d > 60)){continue;}if(!jt(los(k.x,k.y,s.x,s.y))){continue;}var sc=d + a * 120;if(sc < bs){bs=sc;b=s;}}
return b;
        }
        // [z4_v36.js]
        public static bool mkVerdict(Killer k)
        {
var s=(((((jt(k.bot) && jt(k.ai.tgt)) && k.ai.tgt.state == "normal") && dist(k,k.ai.tgt) < MK.VERD_R) && jt(los(k.x,k.y,k.ai.tgt.x,k.ai.tgt.y))) ? k.ai.tgt : mkVerdTarget(k));
if(!jt(s)){if(k == G.you){toast("Никого не видно — приговор некому",1000);}return false;}
foreach(var o in G.surv){if(o.e36vBy == k){o.e36verd=0;o.e36vBy=null;}}
s.e36verd=MK.VERD_T;
s.e36vBy=k;
e36G();
G.e36stats.verd++;
AU.tone(98,0.7f,"square",0.08f * Mathf.Max(0.35f,vAt(s.x,s.y,700)),new JO{{"slide",73},{"lp",900}});
G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#e8e8ea",r=36});
if(s == G.you){toast("Тебе вынесен приговор. Mikami видит тебя 25 с. Не заходи в тупики!",2400);G.redFlash=0.4f;}else {if(k == G.you){toast("Приговор: " + s.ch.name + " (25 с)",1200);}}
msg("«Удалить…» — " + s.ch.name + " " + gw(s,"приговорён","приговорена"),"#d8d8e8");
return true;
        }
        // [z4_v36.js]
        public static bool mkSword(Killer k)
        {
if((jt(k.carry) || k.atkCd > 0)){return false;}
k.swing=0.35f;
k.e36slash=0.35f;
AU.whoosh();
e36G();
G.e36stats.sword++;
float n=0;
foreach(var s in G.surv){if((s.state != "normal" || s.inv > 0)){continue;}var d=dist(k,s);if(d > MK.SWORD_R + s.r){continue;}if((d > 20 && Mathf.Abs(angDiff(k.face,Mathf.Atan2(s.y - k.y,s.x - k.x))) > MK.SWORD_ARC)){continue;}if(!jt(los(k.x,k.y,s.x,s.y))){continue;}if(jt(hurtSurv(s,k,"sword"))){n++;}}
k.atkCd=(jt(n) ? 1.5f : 0.8f);
k.wipe=(jt(n) ? 0.9f : 0.3f);
if((k == G.you && !jt(n))){toast("Мимо",500);}
return true;
        }
        // [z4_v36.js]
        public static bool cornered(Surv s)
        {
var tx=Mathf.Floor((float)s.x / TS);var ty=Mathf.Floor((float)s.y / TS);
var open=new List<object>();
for(int i=0;i < 8;i++){var a=i * PI / 4f;open.Add((jt(clearPath(s.x,s.y,s.x + Mathf.Cos(a) * 84,s.y + Mathf.Sin(a) * 84,7)) ? 1 : 0));}
var n=open.Reduce((a,b)=>a + b,0);
if(n == 0){return true;}
if(n > 3){return false;}
for(int st=0;st < 8;st++){var ok=true;for(int i=0;i < 8;i++){if(!jt(open[i])){continue;}var off=(i - st + 8) % 8;if(off > 2){ok=false;break;}}if(jt(ok)){return true;}}
return false;
        }
        // [z4_v36.js]
        public static float mkDelTarget(Killer k)
        {
return jor(G.surv.Find1((s)=>jand(jand((((s.e36vBy == k && s.e36verd > 0) && (s.state == "normal" || s.state == "downed")) && dist(k,s) < MK.DEL_R + s.r),los(k.x,k.y,s.x,s.y)),cornered(s))),null);
        }
        // [z4_v36.js]
        public static bool mkDelete(Killer k)
        {
if(jt(k.carry)){return false;}
var s=mkDelTarget(k);
if(!jt(s)){if(k == G.you){var m=G.surv.Find1((o)=>(o.e36vBy == k && o.e36verd > 0));toast((jt(m) ? (dist(k,m) > MK.DEL_R + m.r ? "Подойди к " + m.ch.name + " вплотную" : "Цель не в тупике — загони её в угол") : "Сначала вынеси приговор"),1300);}return false;}
k.e36del=new O_e36del{s=s,t=MK.DEL_T};
s.trapped=Mathf.Max(s.trapped,MK.DEL_T + 0.2f);
s.act=null;
if(((jt(s.repairing) && s == G.you) && jt(MG))){closeMinigame("hit");}
k.face=Mathf.Atan2(s.y - k.y,s.x - k.x);
AU.tone(1568,0.08f,"square",0.06f);
AU.tone(784,0.5f,"square",0.05f,new JO{{"delay",0.08f},{"slide",196}});
if(s == G.you){G.shake=0.4f;vib(new float[]{60,30,200});}
return true;
        }
        // [z4_v36.js]
        public static void mkDelFinish(Killer k)
        {
var d=k.e36del;
k.e36del=null;
var s=d.s;
if((!jt(s) || (s.state != "normal" && s.state != "downed"))){return;}
if(jt(s.chan)){chanStop(s,"hit");}
elimSurv(s,"deleted");
s.e36verd=0;
s.e36vBy=null;
e36G();
G.e36stats.del++;
if(!jt(k.bot)){G.stats.deletes=(jor(G.stats.deletes,0)) + 1;}
var m=G.msgs[(int)(jlen(G.msgs) - 1)];
if(jt(m)){m.text=s.ch.name + " " + gw(s,"удалён","удалена") + ". Без следа.";}
for(int i=0;i < 14;i++){G.fx.Add(new Fx{type="spark",x=s.x + rnd(-10,10),y=s.y + rnd(-14,10),t=0});}
AU.tone(110,0.9f,"square",0.12f * Mathf.Max(0.35f,vAt(s.x,s.y,700)),new JO{{"slide",55},{"lp",700}});
        }
        // [z4_v36.js] patch 3
        public static float v31Power__3(float k)
        {
if(jt(isEnnard(k))){return enMimicPower(k);}
if(jt(isMikami(k))){return mkVerdict(k);}
return v31Power__2(k);
        }
        // [z4_v36.js] patch 3
        public static bool killerPower2__3(Killer k)
        {
if((!jt(isEnnard(k)) && !jt(isMikami(k)))){return killerPower2__2(k);}
if(((((((k.powCd2 > 0 || k.stun > 0) || k.channel > 0) || jt(k.search)) || jt(k.gone)) || k.mimCast > 0) || jt(k.e36del))){return false;}
var ok=(jt(isEnnard(k)) ? enWorms(k) : mkSword(k));
if(jt(ok)){k.powCd2=k.ch.pow2.cd;}
return ok;
        }
        // [z4_v36.js] patch 2
        public static bool killerPower3__2(Killer k)
        {
if(jt(isEnnard(k))){return enHatchPower(k);}
if(jt(isMikami(k))){if(((((k.powCd3 > 0 || k.stun > 0) || k.channel > 0) || jt(k.gone)) || jt(k.e36del))){return false;}var ok=mkDelete(k);if(jt(ok)){k.powCd3=k.ch.pow3.cd;}return ok;}
return killerPower3__1(k);
        }
        // [z4_v36.js] patch 4
        public static float killerSpeed__4(Killer k)
        {
var v=killerSpeed__3(k);
if(v <= 0){return v;}
if((k.mimCast > 0 || jt(k.e36del))){return 0;}
return v;
        }
        // [z4_v36.js] patch 2
        public static bool killerAttack__2(Killer k)
        {
if((k.mimCast > 0 || jt(k.e36del))){return false;}
var r=killerAttack__1(k);
if(((jt(r) && jt(isEnnard(k))) && k.mimicT > 0)){enEndMimic(k,"attack");}
return r;
        }
        // [z4_v36.js] patch 3
        public static bool killerLunge__3(Killer k)
        {
if((k.mimCast > 0 || jt(k.e36del))){return false;}
var r=killerLunge__2(k);
if(((jt(r) && jt(isEnnard(k))) && k.mimicT > 0)){enEndMimic(k,"attack");}
return r;
        }
        // [z4_v36.js] patch 3
        public static void stunKiller__3(Killer k, float t, float by)
        {
if(((jt(isMikami(k)) && k.stun <= 0) && !jt(k.gone))){t*=MK.STUN_MUL;}
if((k.stun <= 0 && !jt(k.gone))){if((k.mimCast > 0 || k.mimicT > 0)){enEndMimic(k,"stun");}if(jt(k.e36del)){k.e36del=null;}}
{stunKiller__2(k,t,by);return;}
        }
        // [z4_v36.js] patch 1
        public static float kTerrorMul__1(Killer k)
        {
if((jt(isEnnard(k)) && (k.mimicT > 0 || k.mimCast > 0))){return 0.25f;}
return kTerrorMul__0(k);
        }
        // [z4_v36.js] patch 2
        public static bool killerVisibleTo__2(Surv s, Killer k)
        {
k=jor(k,nearestKiller(s));
if((((jt(isEnnard(k)) && k.mimicT > 0) && !((jt(s.ai) && jt(s.ai.knowM)))) && dist(s,k) > 45)){return false;}
return killerVisibleTo__1(s,k);
        }
        // [z4_v36.js] patch 3
        public static float survSpeed__3(Surv s)
        {
var v=survSpeed__2(s);
if(((v > 0 && jt(s.e36worm)) && s.state == "normal")){if(jt(s.e36spinning)){return 0;}v*=EN.WORM_SLOW;}
return v;
        }
        // [z4_v36.js] patch 2
        public static void elimSurv__2(Surv s, float why)
        {
s.e36worm=false;
{elimSurv__1(s,why);return;}
        }
        // [z4_v36.js]
        public static void v36Update(float dt)
        {
var E=e36G();
foreach(var h in E.hats){h.t+=dt;}
for(var i=jlen(E.worms) - 1;i >= 0;i--){var w=E.worms[i];w.life-=dt;if(w.life <= 0){if(w.t < EN.WORM_LIFE - 0.1f){G.fx.Add(new Fx{type="puff",x=w.x,y=w.y,t=0});}E.worms.Splice(i,1);continue;}wormStep(w,dt);if(w.life <= 0){E.worms.Splice(i,1);}}
foreach(var k in G.killers){if(jt(k.gone)){continue;}k.e36shake=Mathf.Max(0,(jor(k.e36shake,0)) - dt);k.e36slash=Mathf.Max(0,(jor(k.e36slash,0)) - dt);if(jt(isEnnard(k))){if(k.mimCast > 0){k.mimCast-=dt;foreach(var s in G.surv){if((s.state != "normal" && s.state != "hidden")){continue;}if(((dist(s,k) < EN.SAW_R && jt(los(s.x,s.y,k.x,k.y))) && !jt(s.e36saw))){s.e36saw=true;if(jt(s.ai)){s.ai.knowM=true;}if(s == G.you){toast("Ты видишь, как из проводов выходит человек… Запомни: это Ennard!",2600);}}}if(k.mimCast <= 0){k.mimCast=0;k.mimicT=EN.MIMIC_T;G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});if(k == G.you){toast("Ты выглядишь как " + HMAP[k.mimicId].name + " (1 мин). Удар снимет маскировку",1800);}}}else {if(k.mimicT > 0){k.mimicT-=dt;if(k.mimicT <= 0){enEndMimic(k,"time");}}}}if((jt(isMikami(k)) && jt(k.e36del))){var d=k.e36del;d.t-=dt;if((!jt(d.s) || (d.s.state != "normal" && d.s.state != "downed"))){k.e36del=null;}else {if(d.t <= 0){mkDelFinish(k);}}}}
foreach(var s in G.surv){if(s.e36verd > 0){s.e36verd-=dt;if((s.state == "normal" || s.state == "downed")){s.revealT=Mathf.Max(s.revealT,0.15f);}if(((s.e36verd <= 0 || s.state == "dead") || s.state == "escaped")){s.e36verd=0;s.e36vBy=null;}}if(jt(s.e36worm)){if(((((s.state != "normal" && s.state != "downed") && s.state != "carried") && s.state != "stage") && s.state != "hidden")){s.e36worm=false;continue;}var want=((s == G.you && !jt(s.bot)) ? (((jt(IN.btn.act) && !jt(s.ctx)) && !jt(s.act)) && s.state == "normal") : (jt(s.e36spinning) && s.state == "normal"));s.e36spinning=(!(!jt(want)) && s.state == "normal");if(jt(s.e36spinning)){s.face+=dt * 9;s.e36spin=(jor(s.e36spin,0)) + dt;if(s.e36spin >= EN.SPIN_T){s.e36worm=false;s.e36spinning=false;s.e36spin=0;G.fx.Add(new Fx{type="spark",x=s.x,y=s.y,t=0});msg(s.ch.name + " " + gw(s,"стряхнул","стряхнула") + " червя","#bfe8ff");if(s == G.you){toast("Червь стряхнут!",1000);}}}}if((((s.state == "normal" && jt(s.moving)) && s.invis <= 0) && jt(G.killers.Any(isMikami)))){var run=(jt(s.sprint) && !jt(s.exhausted));E.stepT[(int)s.idx]=(jor(E.stepT[(int)s.idx],0)) - dt;if(E.stepT[(int)s.idx] <= 0){E.stepT[(int)s.idx]=(jt(run) ? 0.22f : 0.36f);var side=(jt(jlen(E.steps) % 2) ? 1 : -1);var a=s.face;E.steps.Add(new O_steps_e{x=s.x - Mathf.Sin(a) * 3 * side,y=s.y + Mathf.Cos(a) * 3 * side,a=a,t=0,life=(jt(run) ? MK.STEP_RUN : MK.STEP_WALK),s=s});if(jlen(E.steps) > 160){jshift(E.steps);}}}}
for(var i=jlen(E.steps) - 1;i >= 0;i--){E.steps[i].t+=dt;if(E.steps[i].t > E.steps[i].life){E.steps.Splice(i,1);}}
        }
        // [z4_v36.js] patch 3
        public static void v33Update__3(float dt)
        {
v33Update__2(dt);
v36Update(dt);
        }
        // [z4_v36.js] patch 3
        public static float addKillerEnt__3(string id, float bot, float sk, float sp)
        {
var k=addKillerEnt__2(id,bot,sk,sp);
if(jt(G)){e36G();}
return k;
        }
        // [z4_v36.js]
        public static bool botEnnard(Killer k, float dt)
        {
var ai=k.ai;
if(((k.stun > 0 || k.channel > 0) || k.mimCast > 0)){return k.mimCast > 0;}
var sees=G.surv.WhereL((s)=>killerSees(k,s));
if(k.mimicT > 0){var t=(sees.SortJ((a,b)=>dist(a,k) - dist(b,k)))[0];if(((jt(t) && dist(k,t) < k.r + t.r + 22) && k.atkCd <= 0)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerAttack(k);return true;}if(jt(t)){ai.state="chase";ai.tgt=t;aiGo(k,t.x,t.y,dt);k.wantX*=0.8f;k.wantY*=0.8f;return true;}return false;}
if((((((((!jt(k.carry) && k.powCd2 <= 0) && ai.state == "chase") && jt(ai.tgt)) && ai.tgt.state == "normal") && dist(k,ai.tgt) < 380) && dist(k,ai.tgt) > 90) && random() < dt * 1.2f)){killerPower2(k);return false;}
if((((((!jt(k.carry) && k.powCd <= 0) && !jt(jlen(sees))) && ai.state == "patrol") && ai.noSeeT > 6) && random() < dt * 0.35f)){killerPower(k);return true;}
if((((!jt(k.carry) && k.powCd3 <= 0) && ai.state != "chase") && jt(enNearHatch(k)))){var p=powerTarget(k);if((dxy(k.x,k.y,p.x,p.y) > 620 && random() < dt * 2)){if(jt(enHatchPower(k))){return true;}}}
return false;
        }
        // [z4_v36.js]
        public static bool botMikami(Killer k, float dt)
        {
var ai=k.ai;
if((k.stun > 0 || k.channel > 0)){return false;}
if(jt(k.e36del)){return true;}
if(((!jt(k.carry) && k.powCd3 <= 0) && jt(mkDelTarget(k)))){killerPower3(k);return true;}
var t=(((ai.state == "chase" && jt(ai.tgt)) && ai.tgt.state == "normal") ? ai.tgt : null);
if((((((jt(t) && k.powCd <= 0) && !((t.e36vBy == k && t.e36verd > 0))) && jt(killerSees(k,t))) && dist(k,t) < MK.VERD_R) && random() < dt * 2.5f)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerPower(k);return false;}
if((((((jt(t) && k.powCd2 <= 0) && k.atkCd <= 0) && dist(k,t) < MK.SWORD_R + t.r - 4) && dist(k,t) > k.r + t.r + 14) && random() < dt * 5)){k.face=Mathf.Atan2(t.y - k.y,t.x - k.x);killerPower2(k);return true;}
if((!jt(k.carry) && ai.state != "chase")){var m=G.surv.Find1((s)=>((s.e36vBy == k && s.e36verd > 0) && s.state == "normal"));if((jt(m) && dist(k,m) < 700)){ai.state="hunt";ai.lastX=m.x;ai.lastY=m.y;ai.huntT=3;ai.searchedHere=false;}else {if((ai.state == "patrol" && (jor(ai.stepT,0)) < G.t)){ai.stepT=G.t + 1.2f;var E=e36G();object b=null;float bt=1e9f;foreach(var st in E.steps){if(st.t > 4){continue;}var d=dxy(st.x,st.y,k.x,k.y);if((d < 420 && st.t < bt)){bt=st.t;b=st;}}if(jt(b)){ai.state="hunt";ai.lastX=b.x + Mathf.Cos(b.a) * 40;ai.lastY=b.y + Mathf.Sin(b.a) * 40;ai.huntT=3;ai.searchedHere=false;}}}}
return false;
        }
        // [z4_v36.js] patch 3
        public static bool botKillerV31__3(float k, float dt)
        {
if((jt(isEnnard(k)) && jt(botEnnard(k,dt)))){return true;}
if((jt(isMikami(k)) && jt(botMikami(k,dt)))){return true;}
return botKillerV31__2(k,dt);
        }
        // [z4_v36.js] patch 1
        public static bool botSurvV31__1(Surv s, float k, float dk, float threat, float seeK, float dt)
        {
var ai=s.ai;
if((jt(s.e36worm) && s.state == "normal")){if((!jt(threat) || dk > 320)){s.e36spinning=true;s.wantX=s.wantY=0;return true;}s.e36spinning=false;}
if(((jt(G.e36) && jt(jlen(G.e36.worms))) && s.state == "normal")){var w=nearestBy(G.e36.worms,s,150,(w)=>w.tgt == s);if((jt(w) && !jt(ai.repairGen))){if((!jt(ai.wflee) || ai.wfleeT < G.t)){ai.wflee=jor(chooseFlee(s,w),new JO{{"x",s.x},{"y",s.y}});ai.wfleeT=G.t + 1.2f;}s.sprint=true;aiGo(s,ai.wflee.x,ai.wflee.y,dt);return true;}}
return botSurvV31__0(s,k,dk,threat,seeK,dt);
        }
    }
}
