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
        // [r_v33.js]
        public static float MUS_DASH_R=165;
        // [r_v33.js]
        public static float MUS_DASH_SPD=560;
        // [r_v33.js]
        public static float MUS_STUN=4;
        // [r_v33.js]
        public static float MUS_CUT_R=88;
        // [r_v33.js]
        public static float MUS_CUT_HALF=1.2f;
        // [r_v33.js]
        public static float MUS_CUT_STUN=1.0f;
        // [r_v33.js]
        public static float MUS_SLOW_T=3;
        // [r_v33.js]
        public static float MUS_SLOW=0.6f;
        // [r_v33.js]
        public static List<string> MUS_PRAY_LINES=new List<string>{"Вдох… выдох…","Сердце спокойно, как вода в пруду.","Меч — продолжение руки.","Страх — тоже противник.","Ещё шаг. Ещё вдох."};
        // [r_v33.js]
        public static List<string> MUS_PRAY_END=new List<string>{"Дыхание выровнялось.","Раны больше не держат.","Встать."};
        // [r_v33.js]
        public static Ent musTarget(Decoy s, float range, float half)
        {
Ent best=null;float bd=1e9f;
foreach(var k in G.killers){if(((jt(k.gone) || k.channel > 0) || false)){continue;}var d=dist(s,k);if(d > range){continue;}var a=Mathf.Atan2(k.y - s.y,k.x - s.x);if((Mathf.Abs(angDiff(s.face,a)) > half && d > s.r + k.r + 6)){continue;}if(!jt(los(s.x,s.y,k.x,k.y))){continue;}if((d > s.r + k.r + 10 && !jt(clearPath(s.x,s.y,k.x,k.y,5)))){continue;}if(d < bd){bd=d;best=k;}}
return best;
        }
        // [r_v33.js]
        public static bool musDash(Ent s)
        {
if((jt(s.dash) || jt(s.chan))){return false;}
var k=musTarget(s,MUS_DASH_R,(jt(s.bot) ? PI : 1.05f));
if(!jt(k)){if(s == G.you){toast("Рывок: повернись к аниматронику (до ~5 м, без стен между вами)",1600);}return false;}
s.dash=new O_dash{k=k,t=0,max=0.55f,x0=s.x,y0=s.y};
s.act=null;
s.sprint=false;
s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);
var v=Mathf.Max(0.3f,vAt(s.x,s.y,520));
AU.whoosh();
AU.noise(0.25f,0.35f * v,new JO{{"f",1800},{"slide",500},{"q",1}});
makeNoise(s.x,s.y,260,"run",s);
onoPop(s.x,s.y - 18,"ВЖУХ!");
if(s == G.you){G.stats.dashes=(jor(G.stats.dashes,0)) + 1;G.shake=Mathf.Max(G.shake,0.15f);}
return true;
        }
        // [r_v33.js]
        public static void musStrike(O_kSeen s, O_kSeen k)
        {
var a=Mathf.Atan2(k.y - s.y,k.x - s.x);
var was=k.stun > 0;
stunKiller(k,MUS_STUN,s);
if(jt(was)){k.stun=Mathf.Max(k.stun,MUS_STUN * 0.5f);}
moveEnt(k,Mathf.Cos(a) * 14,Mathf.Sin(a) * 14);
var v=Mathf.Max(0.35f,vAt(s.x,s.y,650));
AU.tone(180,0.12f,"square",0.3f * v,new JO{{"slide",90}});
AU.noise(0.12f,0.7f * v,new JO{{"f",900},{"q",2}});
AU.bang(0.4f * v);
G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#f4ead8",r=46});
G.fx.Add(new Fx{type="mstrike",x=k.x,y=k.y,a=a,t=0});
onoPop(k.x,k.y - 22,"БАМ!");
if((jt(listener()) && dxy(listener().x,listener().y,k.x,k.y) < 300)){G.shake=Mathf.Max(G.shake,0.35f);}
msg(s.ch.name + ": удар боккэном — " + kName(k) + " оглушён на " + MUS_STUN + " с","#f4ead8");
if(s == G.you){G.stats.dashHits=(jor(G.stats.dashHits,0)) + 1;}
        }
        // [r_v33.js]
        public static bool musCut(Ent s)
        {
if((((((jor(s.abCd2,0)) > 0 || s.state != "normal") || s.cocoon > 0) || jt(s.chan)) || jt(s.dash))){return false;}
s.abCd2=s.ch.abil2.cd;
s.cutT=0.3f;
G.fx.Add(new Fx{type="yoko",x=s.x,y=s.y,a=s.face,t=0});
var v=Mathf.Max(0.3f,vAt(s.x,s.y,520));
AU.noise(0.22f,0.5f * v,new JO{{"f",3200},{"slide",900},{"q",1.5f}});
AU.tone(1400,0.12f,"triangle",0.08f * v,new JO{{"slide",600}});
makeNoise(s.x,s.y,200,"run",s);
onoPop(s.x + Mathf.Cos(s.face) * 30,s.y + Mathf.Sin(s.face) * 30 - 12,"ВЖИК!");
float n=0;
foreach(var k in G.killers){if((jt(k.gone) || k.channel > 0)){continue;}var d=dist(s,k);if(d > MUS_CUT_R + k.r){continue;}var a=Mathf.Atan2(k.y - s.y,k.x - s.x);if((Mathf.Abs(angDiff(s.face,a)) > MUS_CUT_HALF && d > s.r + k.r + 4)){continue;}if(!jt(los(s.x,s.y,k.x,k.y))){continue;}k.slowT=MUS_SLOW_T;if(k.stun <= 0){stunKiller(k,MUS_CUT_STUN,s);}n++;G.fx.Add(new Fx{type="ring",x=k.x,y=k.y,t=0,col="#cfe0ff",r=30});}
if(jt(n)){AU.tone(220,0.1f,"square",0.25f * v,new JO{{"slide",110}});onoPop(s.x + Mathf.Cos(s.face) * 44,s.y + Mathf.Sin(s.face) * 44 + 10,"ХРЯСЬ!");}
if(s == G.you){G.stats.cuts=(jor(G.stats.cuts,0)) + 1;G.stats.cutHits=(jor(G.stats.cutHits,0)) + n;if(!jt(n)){toast("Ёкогири: мимо",900);}}
return true;
        }
        // [r_v33.js]
        public static bool musPray(Ent s)
        {
if((((((jor(s.abCd3,0)) > 0 || s.state != "normal") || s.cocoon > 0) || jt(s.chan)) || jt(s.dash))){return false;}
if(s.hp >= s.maxHp){if(s == G.you){toast("Ты цел — молитва сейчас не нужна",1300);}return false;}
s.chan=new Chan{type="mpray",t=0,dur=PRAY_A + PRAY_B,beat=0};
s.act=null;
s.sprint=false;
AU.tone(330,0.9f,"sine",0.07f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"attack",0.15f}});
msg(s.ch.name + " сел и выравнивает дыхание…","#e8e0d0");
if(s == G.you){toast("Молитва 8 с: лечит только тебя. Движение или удар прервут",1700);}
return true;
        }
        // [r_v33.js]
        public static void musPrayDone(Surv s)
        {
s.hp=s.maxHp;
s.abCd3=s.ch.abil3.cd;
G.fx.Add(new Fx{type="halo",x=s.x,y=s.y,t=0});
G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#f4ead8",r=50});
AU.heal();
msg(s.ch.name + " поднялся — раны больше не держат","#f4ead8");
if(s == G.you){G.stats.mprayers=(jor(G.stats.mprayers,0)) + 1;}
        }
        // [r_v33.js]
        public static void v33SurvT(Ent s, float dt)
        {
if(s.cutT > 0){s.cutT-=dt;}
var c=s.chan;
if(((jt(c) && c.type == "mpray") && jt(s.chan))){if(c.beat <= 0){c.beat=1.1f;AU.tone(rnd(262,330),0.9f,"sine",0.045f * vAt(s.x,s.y,420),new JO{{"attack",0.25f}});}if(c.t >= c.dur){s.chan=null;musPrayDone(s);}}
if(jt(s.dash)){var D=s.dash;var k=D.k;D.t+=dt;if(((s.state != "normal" || jt(k.gone)) || jt(G.over))){s.dash=null;return;}var a=Mathf.Atan2(k.y - s.y,k.x - s.x);s.face=a;var d=dist(s,k);if(d <= s.r + k.r + 8){s.dash=null;musStrike(s,k);}else {if(D.t >= D.max){s.dash=null;s.abCd=Mathf.Min(s.abCd,s.ch.abil.cd * 0.5f);if(s == G.you){toast("Рывок не достал — перезарядка вдвое короче",1300);}}else {var st=Mathf.Min(d - (s.r + k.r + 6),MUS_DASH_SPD * dt);var ox=s.x;var oy=s.y;moveEnt(s,Mathf.Cos(a) * st,Mathf.Sin(a) * st);if((dxy(ox,oy,s.x,s.y) < st * 0.3f && D.t > 0.12f)){s.dash=null;s.abCd=Mathf.Min(s.abCd,s.ch.abil.cd * 0.5f);}if(random() < 0.8f){G.fx.Add(new Fx{type="dtrail",x=s.x,y=s.y,a=a,t=0});}}}}
        }
        // [r_v33.js]
        public static void v33Update__0(float dt)
        {
foreach(var k in G.killers){if(k.slowT > 0){k.slowT=Mathf.Max(0,k.slowT - dt);}}
if(jt(G.ono)){for(var i=jlen(G.ono) - 1;i >= 0;i--){G.ono[i].t+=dt;if(G.ono[i].t > 1.1f){G.ono.Splice(i,1);}}}
if(jt(G.panel)){G.panel.t+=dt;if(G.panel.t > 1.25f){G.panel=null;}}
        }
        // [r_v33.js] patch 1
        public static float survSpeed__1(O_v40soul s)
        {
if(jt(s.dash)){return 0;}
return survSpeed__0(s);
        }
        // [r_v33.js] patch 1
        public static float killerSpeed__1(Ent k)
        {
var v=killerSpeed__0(k);
return (k.slowT > 0 ? v * MUS_SLOW : v);
        }
        // [r_v33.js] patch 1
        public static O_viewParams_r viewParams__1(Killer e)
        {
var p=viewParams__0(e);
if((e.kind == 's' && jt(e.ch.noLight))){var n=Mathf.Max(p.near,88);return new O_viewParams_r{near=n,len=jround(n * 1.4f),half=0.6f};}
return p;
        }
        // [r_v33.js]
        public static bool botMusashi(Ent s, Killer k, float dk, float threat, float seeK, float dt)
        {
var ai=s.ai;var D=G.diff;
if(s.state != "normal"){return false;}
if(jt(s.dash)){s.wantX=s.wantY=0;return true;}
if(jt(s.chan)){if((((k.stun <= 0 && !jt(k.gone)) && k.channel <= 0) && (dk < 150 || (jt(seeK) && dk < 260)))){chanStop(s,"flee");ai.fear=Mathf.Max(ai.fear,3);ai.flee=null;return false;}s.wantX=s.wantY=0;return true;}
var act=(((k.stun <= 0 && k.channel <= 0) && !jt(k.gone)) && k.count <= 0);
var sees=jand(act,los(s.x,s.y,k.x,k.y));
if(((((jt(act) && jt(sees)) && s.abCd2 <= 0) && dk < MUS_CUT_R + k.r - 6) && random() < dt * 3 * D.sSmart)){s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);if(jt(useAbility2(s))){return true;}}
if((((jt(act) && jt(sees)) && s.abCd <= 0) && dk < MUS_DASH_R - 12)){var ally=G.surv.Any((o)=>((o != s && (o.state == "normal" || o.state == "downed")) && dist(o,k) < 150));if((((jt(ally) || jt(k.carry)) || dk < 100) && random() < dt * 2.2f * D.sSmart)){s.face=Mathf.Atan2(k.y - s.y,k.x - s.x);if(jt(useAbility(s))){return true;}}}
if((((jt(k.carry) && jt(act)) && s.abCd <= 0) && dk < 520)){aiGo(s,k.x,k.y,dt);s.sprint=true;return true;}
if(((((s.hp < s.maxHp && s.abCd3 <= 0) && !jt(threat)) && dk > 320) && random() < dt * 1.5f)){if(jt(useAbility3(s))){return true;}}
return false;
        }
        // [r_v33.js]
        public static void botGuard(Surv s, float dt)
        {
var ai=s.ai;var k=nearestKiller(s);
if(((!jt(ai.ward) || ai.ward.state != "normal") || (jor(ai.wardT,0)) < G.t)){ai.wardT=G.t + rnd(5,9);Ent best=null;float bs=1e9f;foreach(var o in G.surv){if((o == s || o.state != "normal")){continue;}var rep=jor(jor(jand(o.ai,o.ai.repairGen),o.repairing),jand(o.ai,o.ai.gen));var sc=dist(s,o) - ((jt(rep) ? 500 : 0)) - ((o == G.you ? 120 : 0));if(sc < bs){bs=sc;best=o;}}ai.ward=best;}
var w=ai.ward;
if(!jt(w)){if((!jt(ai.wand) || dxy(s.x,s.y,ai.wand.x,ai.wand.y) < 30)){var (tx,ty)=randomFloor();ai.wand=new O_wand{x=tx * TS + 16,y=ty * TS + 16};}aiGo(s,ai.wand.x,ai.wand.y,dt);return;}
var a=(ai.guardA == null ? rnd(0,TAU) : ai.guardA);
if(((jt(k) && !jt(k.gone)) && dist(w,k) < 700)){a=Mathf.Atan2(k.y - w.y,k.x - w.x);}else {if((jor(ai.gaT,0)) < G.t){ai.gaT=G.t + 4;a=rnd(0,TAU);}}
ai.guardA=a;
var tx=w.x + Mathf.Cos(a) * 62;var ty=w.y + Mathf.Sin(a) * 62;
var nw=nearestWalk(Mathf.Floor((float)tx / TS),Mathf.Floor((float)ty / TS));
if(jt(nw)){tx=nw[0] * TS + 16;ty=nw[1] * TS + 16;}else {tx=w.x;ty=w.y;}
if(dxy(s.x,s.y,tx,ty) < 22){s.wantX=s.wantY=0;s.face=a;return;}
s.sprint=dxy(s.x,s.y,tx,ty) > 260;
aiGo(s,tx,ty,dt);
        }
        // [r_v33.js]
        public static bool mangaOn()
        {
return !(!((((jt(S) && jt(S.set)) && jt(S.set.manga)) && jt(animeOn()))));
        }
        // [r_v33.js]
        public static void onoPop(float x, float y, string text, float big)
        {
if((!jt(G) || !jt(mangaOn()))){return;}
G.ono=jor(G.ono,new List<object>());
if(jlen(G.ono) > 10){jshift(G.ono);}
G.ono.Add(new O_ono_e{x=x,y=y,text=text,t=0,a=rnd(-0.25f,0.25f),big=!(!jt(big))});
        }
        // [r_v33.js] patch 1
        public static float hurtSurv__1(O_cam s, float k, string kind)
        {
var r=hurtSurv__0(s,k,kind);
if((jt(r) && jt(mangaOn()))){onoPop(s.x,s.y - 16,pick(new string[]{"ХРУСТ!","БАЦ!","ХРЯСЬ!"}));}
return r;
        }
        // [r_v33.js] patch 1
        public static void downSurv__1(float s, float k)
        {
downSurv__0(s,k);
if(jt(mangaOn())){var L=listener();if((((s == G.you || !jt(L)) || dist(L,s) < 560) || (jt(k) && k == G.you))){mangaPanel(s,k);}}
        }
        // [r_v33.js] patch 1
        public static float killerLunge__1(O_cam k)
        {
var r=killerLunge__0(k);
if((((jt(r) && jt(mangaOn())) && jt(listener())) && dist(listener(),k) < 520)){onoPop(k.x,k.y - 20,"ВЖУХ!");}
return r;
        }
        // [r_v33.js] patch 1
        public static void breakDoor__1(O_cam d, float k)
        {
breakDoor__0(d,k);
onoPop(d.x * TS + 16,d.y * TS,"БАХ!",true);
        }
        // [r_v33.js] patch 1
        public static void genComplete__1(Gen g, float who)
        {
var was=g.done;
genComplete__0(g,who);
if(!jt(was)){onoPop(g.x,g.y - 20,"ВРРРМ!");}
        }
        // [r_v33.js]
        public static void mangaPanel(O_kSeen s, float k)
        {
if((!jt(G) || jt(G.panel))){return;}
El snap=null;
try{snap=document.createElement("canvas");snap.width=Mathf.Max(2,jround(cv.width / 2f));snap.height=Mathf.Max(2,jround(cv.height / 2f));snap.getContext("2d").drawImage(cv,cv.width * 0.22f,cv.height * 0.18f,cv.width * 0.56f,cv.height * 0.64f,0,0,snap.width,snap.height);}catch(System.Exception e){snap=null;}
G.panel=new O_panel{t=0,snap=snap,text=(s == G.you ? "ПОЙМАН" + ((jt(FEM[s.ch.id]) ? "А" : "")) + "!" : s.ch.name.ToUpper() + " " + ((jt(FEM[s.ch.id]) ? "ПОЙМАНА" : "ПОЙМАН")) + "!"),sx=s.x,sy=s.y};
AU.tone(90,0.4f,"square",0.12f,new JO{{"slide",50}});
        }
        public static void __init_r_v33_js()
        {
            try{{var _ht=AU.heart.bind(AU);AU.heart=(v)=>{var L=jand(G,listener());if(((jt(L) && jt(L.ch)) && L.ch.id == "musashi")){v*=0.45f;}_ht(v);if((((jt(G) && jt(mangaOn())) && jt(L)) && G.t - (jor(G.tukT,-9)) > 1.1f)){G.tukT=G.t;onoPop(L.x + rnd(-26,26),L.y - 30,"ТУК-ТУК");}};}}catch(Exception _ex){Debug.LogException(_ex);}
        }
    }
}
