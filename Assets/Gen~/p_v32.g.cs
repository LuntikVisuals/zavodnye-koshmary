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
        // [p_v32.js]
        public static float CROSS_R=190;
        // [p_v32.js]
        public static float CROSS_HP=5;
        // [p_v32.js]
        public static float CROSS_SETUP=10;
        // [p_v32.js]
        public static float PRAY_A=5;
        // [p_v32.js]
        public static float PRAY_B=3;
        // [p_v32.js]
        public static float HOLY_T=6;
        // [p_v32.js]
        public static float HOLY_MUL=1.35f;
        // [p_v32.js]
        public static List<string> PRAYER_LINES=new List<string>{"Отче наш, Иже еси на небесех!","Да святится имя Твое, да приидет Царствие Твое,","да будет воля Твоя, яко на небеси и на земли.","Хлеб наш насущный даждь нам днесь;","и остави нам долги наша…"};
        // [p_v32.js]
        public static List<string> PRAYER_END=new List<string>{"Господи, исцели их.","Сохрани всех, кто вошёл сюда.","Аминь."};
        // [p_v32.js]
        public static float crossList()
        {
return jor(jand(G,G.crosses),new List<object>());
        }
        // [p_v32.js]
        public static float crossPoly(float x, float y)
        {
var p=new List<object>();
for(int i=0;i < 64;i++){var a=i / 64f * TAU;var d=castRay(x,y,a,CROSS_R,null);p.Add(x + Mathf.Cos(a) * d,y + Mathf.Sin(a) * d);}
return p;
        }
        // [p_v32.js]
        public static bool crossLit(float x, float y)
        {
if(((!jt(G) || !jt(G.crosses)) || !jt(jlen(G.crosses)))){return false;}
foreach(var cr in G.crosses){if((dxy(cr.x,cr.y,x,y) < CROSS_R && jt(los(cr.x,cr.y,x,y)))){return true;}}
return false;
        }
        // [p_v32.js]
        public static float crossGuardOf(O_cam k)
        {
if((((!jt(G) || !jt(G.crosses)) || !jt(jlen(G.crosses))) || !jt(k))){return null;}
foreach(var cr in G.crosses){if((dxy(cr.x,cr.y,k.x,k.y) < CROSS_R && jt(los(cr.x,cr.y,k.x,k.y)))){return cr;}}
return null;
        }
        // [p_v32.js]
        public static float crossInReach(Killer k)
        {
if((!jt(G) || !jt(G.crosses))){return null;}
foreach(var cr in G.crosses){var d=dxy(k.x,k.y,cr.x,cr.y);if(d > k.r + 30){continue;}if(((!jt(k.bot) && d > k.r + 8) && Mathf.Abs(angDiff(k.face,Mathf.Atan2(cr.y - k.y,cr.x - k.x))) > 1.6f)){continue;}return cr;}
return null;
        }
        // [p_v32.js]
        public static bool crossBlock(O_cam s, Ent k, float mode)
        {
if((((((!jt(G) || !jt(G.crosses)) || !jt(jlen(G.crosses))) || !jt(k)) || k.kind != 'k') || !jt(s))){return false;}
var cr=crossGuardOf(k);
if(!jt(cr)){return false;}
mode=jor(mode,"hit");
if(mode == "pick"){if(k.atkCd > 0){return true;}k.atkCd=1.2f;}
var a=Mathf.Atan2(k.y - s.y,k.x - s.x);
G.fx.Add(new Fx{type="hands",x=s.x + Mathf.Cos(a) * 13,y=s.y + Mathf.Sin(a) * 13,a=a,t=0});
G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#fff3c0",r=40});
var v=Mathf.Max(vAt(s.x,s.y,650),((G.role == 'k' && !jt(k.bot)) ? 0.8f : 0));
AU.tone(880,0.5f,"sine",0.13f * Mathf.Max(0.25f,v),new JO{{"slide",1320}});
AU.tone(1320,0.8f,"triangle",0.07f * Mathf.Max(0.25f,v),new JO{{"delay",0.06f}});
AU.noise(0.3f,0.12f * Mathf.Max(0.2f,v),new JO{{"f",3000},{"q",0.6f}});
k.wipe=Mathf.Max(k.wipe,0.7f);
cr.blockT=G.t;
if(G.t - (jor(cr.msgT,-9)) > 2.2f){cr.msgT=G.t;msg("Светлые руки поймали удар " + kName(k) + "!","#fff3c0");}
if(s == G.you){G.flash=Mathf.Max(G.flash,0.22f);}
if((!jt(k.bot) && G.t - (jor(k.crossTip,-9)) > 4)){k.crossTip=G.t;toast("Крест защищает их! Бей по кресту, чтобы сломать",1500);}
if((cr.by == G.you && G.role == 's')){G.stats.crossBlocks=(jor(G.stats.crossBlocks,0)) + 1;}
hitCross(cr,k,true);
return true;
        }
        // [p_v32.js]
        public static void hitCross(Ent cr, Killer k, float viaHands)
        {
if(G.crosses.IndexOf(cr) < 0){return;}
cr.hp--;
cr.hitT=G.t;
AU.bang(Mathf.Max(vAt(cr.x,cr.y,650) * 0.6f,(!jt(k.bot) ? 0.4f : 0)));
G.fx.Add(new Fx{type="dust",x=cr.x,y=cr.y - 10,t=0});
if((jt(listener()) && dxy(listener().x,listener().y,cr.x,cr.y) < 260)){G.shake=Mathf.Max(G.shake,0.18f);}
if(cr.hp <= 0){G.crosses.Splice(G.crosses.IndexOf(cr),1);G.fx.Add(new Fx{type="puff",x=cr.x,y=cr.y,t=0});G.fx.Add(new Fx{type="splinter",x=cr.x,y=cr.y,t=0});G.fx.Add(new Fx{type="ring",x=cr.x,y=cr.y,t=0,col="#fff3c0",r=CROSS_R * 0.6f});AU.tone(220,0.9f,"sawtooth",0.12f * Mathf.Max(0.3f,vAt(cr.x,cr.y,700)),new JO{{"slide",70},{"lp",900}});msg(kName(k) + " " + (((k.ch.id == "dolly" || k.ch.id == "grimy") ? "сломала" : "сломал")) + " крест!","#ff8a5a");if(cr.by == G.you){toast("Крест сломан!",1400);}}else {if((!jt(viaHands) && G.t - (jor(cr.msgT,-9)) > 2)){cr.msgT=G.t;msg("Крест трещит (" + cr.hp + "/" + cr.max + ")","#ffd0a0");if(cr.by == G.you){toast("Аниматроник ломает твой крест!",1300);}}}
        }
        // [p_v32.js]
        public static void chanStop__0(Surv s, float why)
        {
var c=s.chan;
if(!jt(c)){return;}
s.chan=null;
if(c.type == "cross"){s.abCd=Mathf.Max(s.abCd,(why == "hit" ? 8 : 3));}else {if(c.type == "mpray"){s.abCd3=Mathf.Max(jor(s.abCd3,0),(why == "hit" ? 8 : 3));}else {s.abCd2=Mathf.Max(jor(s.abCd2,0),(why == "hit" ? 8 : 3));}}
if(s == G.you){var n=(c.type == "cross" ? "Крест не поставлен" : "Молитва прервана");toast((why == "hit" ? "Удар! " + n : n),1400);}
        }
        // [p_v32.js]
        public static bool crossStart(Surv s)
        {
if(((jt(s.chan) || s.state != "normal") || s.abCd > 0)){return false;}
var x=s.x + Mathf.Cos(s.face) * 24;var y=s.y + Mathf.Sin(s.face) * 24;
bool ok(float x,float y){var tx=Mathf.Floor((float)x / TS);var ty=Mathf.Floor((float)y / TS);return ((jt(inB(tx,ty)) && tiles[(int)(I(tx,ty))] == 0) && !jt(objAt[(int)(I(tx,ty))]));}
if((!jt(ok(x,y)) || !jt(clearPath(s.x,s.y,x,y,4)))){x=s.x;y=s.y;}
s.chan=new Chan{type="cross",t=0,dur=CROSS_SETUP,x=x,y=y,beat=0};
s.act=null;
s.sprint=false;
if(jt(s.bot)){s.ai.repairGen=null;}
AU.tone(330,0.4f,"triangle",0.1f * Mathf.Max(0.3f,vAt(s.x,s.y,500)));
if(s == G.you){toast("Ставишь крест: 10 с. Не двигайся — удар прервёт",1800);}
return true;
        }
        // [p_v32.js]
        public static void crossPlace(Surv s, O_cam c)
        {
G.crosses=jor(G.crosses,new List<object>());
jlen(G.crosses)=0;
var cr=new O_cr{x=c.x,y=c.y,hp=CROSS_HP,max=CROSS_HP,t=0,by=s,pts=crossPoly(c.x,c.y),polyT=0,hitT=-9,blockT=-9};
G.crosses.Add(cr);
s.abCd=s.ch.abil.cd;
G.fx.Add(new Fx{type="ring",x=c.x,y=c.y,t=0,col="#fff3c0",r=CROSS_R});
G.fx.Add(new Fx{type="flash",x=c.x,y=c.y,t=0,r=CROSS_R});
var v=Mathf.Max(0.3f,vAt(c.x,c.y,800));
jeach(new float[]{523,659,784,1046},(f,i)=>AU.tone(f,1.2f,"sine",0.09f * v,new JO{{"delay",i * 0.12f},{"attack",0.05f}}));
msg(s.ch.name + " поставил крест — свет заполнил комнату","#fff3c0");
if(s == G.you){G.stats.crosses=(jor(G.stats.crosses,0)) + 1;toast("Крест стоит! Пока аниматроник в его свете, он никого не ранит",2200);}
foreach(var k in G.killers){if((((((jt(k.bot) && !jt(k.gone)) && !jt(kDeaf(k))) && k.ai.state != "chase") && !jt(k.carry)) && dist(k,cr) < 700)){k.ai.state="investigate";k.ai.invX=cr.x;k.ai.invY=cr.y;k.ai.invT=1.5f;}}
        }
        // [p_v32.js]
        public static bool useAbility2(Surv s)
        {
if(s.ch.id == "musashi"){return musCut(s);}
if(((((!jt(s.ch.abil2) || (jor(s.abCd2,0)) > 0) || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return false;}
s.chan=new Chan{type="pray",t=0,dur=PRAY_A + PRAY_B,beat=0};
s.act=null;
s.sprint=false;
if(jt(s.bot)){s.ai.repairGen=null;}
AU.tone(392,0.9f,"sine",0.08f * Mathf.Max(0.3f,vAt(s.x,s.y,500)),new JO{{"attack",0.1f}});
msg(s.ch.name + " встал на колени и молится…","#ffe9a8");
if(s == G.you){toast("Молитва 8 с: не двигайся — удар прервёт",1600);}
return true;
        }
        // [p_v32.js]
        public static float prayerHeal(Surv s)
        {
float n=0;
foreach(var o in G.surv){if(((o.state == "normal" || o.state == "hidden") || o.state == "vent")){if(o.hp < o.maxHp){n+=o.maxHp - o.hp;o.hp=o.maxHp;G.fx.Add(new Fx{type="ring",x=o.x,y=o.y,t=0,col="#fff3c0",r=50});G.fx.Add(new Fx{type="halo",x=o.x,y=o.y,t=0});}}else {if(o.state == "downed"){revive(o,s);o.hp=o.maxHp;n+=o.maxHp;G.fx.Add(new Fx{type="halo",x=o.x,y=o.y,t=0});}}}
s.abCd2=s.ch.abil2.cd;
G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#fff3c0",r=260});
G.fx.Add(new Fx{type="flash",x=s.x,y=s.y,t=0,r=160});
G.prayGlow=1.2f;
AU.chime();
AU.heal();
msg(s.ch.name + ": «Аминь». Все выжившие исцелены" + ((jt(n) ? " (+" + n + ")" : "")),"#fff3c0");
if(s == G.you){G.stats.prayers=(jor(G.stats.prayers,0)) + 1;G.stats.prayerHeals=(jor(G.stats.prayerHeals,0)) + n;if(!jt(n)){toast("Все целы — но молитва засчитана",1400);}}else {if(((G.role == 's' && G.you.state != "dead") && G.you.state != "escaped")){toast("Молитва Maxim исцелила всех",1500);}}
return n;
        }
        // [p_v32.js]
        public static bool useAbility3(Surv s)
        {
if(s.ch.id == "musashi"){return musPray(s);}
if(((((!jt(s.ch.abil3) || (jor(s.abCd3,0)) > 0) || s.state != "normal") || s.cocoon > 0) || jt(s.chan))){return false;}
s.holy=HOLY_T;
s.abCd3=s.ch.abil3.cd;
var v=Mathf.Max(0.3f,vAt(s.x,s.y,500));
AU.tone(620,0.15f,"sine",0.1f * v,new JO{{"slide",420}});
AU.tone(520,0.15f,"sine",0.08f * v,new JO{{"delay",0.14f},{"slide",380}});
AU.tone(1046,0.6f,"triangle",0.06f * v,new JO{{"delay",0.3f}});
G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#9fd8ff",r=45});
if(s == G.you){toast("Святая вода: +35% к скорости на 6 с",1300);}
return true;
        }
        // [p_v32.js]
        public static void v32SurvT__0(Surv s, float dt)
        {
s.abCd2=Mathf.Max(0,s.abCd2 - dt);
s.abCd3=Mathf.Max(0,s.abCd3 - dt);
s.holy=Mathf.Max(0,s.holy - dt);
var c=s.chan;
if(!jt(c)){return;}
if((((s.state != "normal" || s.cocoon > 0) || s.trapped > 0) || jt(G.over))){chanStop(s,"state");return;}
c.t+=dt;
c.beat-=dt;
if(c.type == "cross"){if(c.beat <= 0){c.beat=0.75f;var v=vAt(c.x,c.y,520);AU.tone(150,0.12f,"square",0.12f * v,new JO{{"slide",90}});AU.noise(0.08f,0.25f * v,new JO{{"f",900},{"q",1.2f}});makeNoise(c.x,c.y,120 * s.ch.stealth,"walk",s);}if((c.t >= 2.5f && !jt(c.loud))){c.loud=true;makeNoise(c.x,c.y,160 * s.ch.stealth,"repair",s);}if(c.t >= c.dur){s.chan=null;crossPlace(s,c);}}else {if(c.type == "pray"){if(c.beat <= 0){c.beat=1.1f;var v=vAt(s.x,s.y,420);AU.tone(rnd(330,392),0.9f,"sine",0.05f * v,new JO{{"attack",0.2f}});}if((c.t >= PRAY_A && !jt(c.b))){c.b=true;AU.tone(523,1.4f,"sine",0.08f * Mathf.Max(0.3f,vAt(s.x,s.y,600)),new JO{{"attack",0.2f}});AU.tone(659,1.4f,"sine",0.06f * Mathf.Max(0.3f,vAt(s.x,s.y,600)),new JO{{"attack",0.3f},{"delay",0.2f}});}if(c.t >= c.dur){s.chan=null;prayerHeal(s);}}}
        }
        // [p_v32.js]
        public static void v32Update(float dt)
        {
if(jt(G.prayGlow)){G.prayGlow=Mathf.Max(0,G.prayGlow - dt);}
if((!jt(G.crosses) || !jt(jlen(G.crosses)))){return;}
foreach(var cr in G.crosses){cr.t+=dt;cr.polyT-=dt;if(cr.polyT <= 0){cr.polyT=0.5f;cr.pts=crossPoly(cr.x,cr.y);}}
        }
        // [p_v32.js]
        public static float crossShields(O_cam cr)
        {
return G.surv.Any((s)=>jand(((s.state == "normal" || s.state == "downed") && dxy(s.x,s.y,cr.x,cr.y) < CROSS_R),los(cr.x,cr.y,s.x,s.y)));
        }
        // [p_v32.js]
        public static bool botPriest(Surv s, Killer k, float dk, float threat, float seeK, float dt)
        {
var ai=s.ai;var D=G.diff;
if(s.state != "normal"){return false;}
if(jt(s.chan)){var safe=crossList().Any((cr)=>jand(dxy(s.x,s.y,cr.x,cr.y) < CROSS_R - 40,los(cr.x,cr.y,s.x,s.y)));var close=jand(((k.stun <= 0 && k.channel <= 0) && !jt(k.gone)),jor(dk < 130,(jt(seeK) && dk < 230)));if((jt(close) && !jt(safe))){chanStop(s,"flee");ai.fear=Mathf.Max(ai.fear,3);ai.flee=null;return false;}s.wantX=s.wantY=0;return true;}
if(jt(threat)){return false;}
if((s.abCd2 <= 0 && dk > 260)){float need=0;foreach(var o in G.surv){if((((o.state == "normal" || o.state == "hidden") || o.state == "vent") && o.hp < o.maxHp)){need+=o.maxHp - o.hp;}else {if((o.state == "downed" && dist(o,nearestKiller(o)) > 180)){need+=2;}}}if(((need >= 2 || (need >= 1 && s.hp < s.maxHp)) && random() < dt * 1.5f * D.sSmart)){useAbility2(s);return true;}}
if(((s.abCd <= 0 && dk > 240) && !jt(G.power))){var g=jor(ai.repairGen,((jt(ai.gen) && dist(s,ai.gen) < 70) ? ai.gen : null));if(((jt(g) && !jt(crossList().Any((cr)=>dxy(cr.x,cr.y,g.x,g.y) < CROSS_R * 0.8f))) && random() < dt * 0.7f * D.sSmart)){s.face=Mathf.Atan2(s.y - g.y,s.x - g.x);if(jt(crossStart(s))){return true;}}}
if(((s.abCd <= 0 && jt(G.power)) && dk > 260)){var gt=G.gates.Find1((g)=>(!jt(g.open) && dxy(s.x,s.y,g.lx,g.ly) < 70));if(((jt(gt) && !jt(crossList().Any((cr)=>dxy(cr.x,cr.y,gt.lx,gt.ly) < CROSS_R * 0.8f))) && random() < dt * 0.5f * D.sSmart)){if(jt(crossStart(s))){return true;}}}
return false;
        }
        // [p_v32.js]
        public static bool botKillerCross(Killer k, float dt)
        {
if((((!jt(G.crosses) || !jt(jlen(G.crosses))) || jt(k.carry)) || jt(k.gone))){return false;}
var ai=k.ai;
foreach(var cr in G.crosses){var d=dist(k,cr);if(d > CROSS_R + 70){continue;}if(!jt(crossShields(cr))){continue;}if((!jt(los(k.x,k.y,cr.x,cr.y)) && d > CROSS_R)){continue;}if(ai.crossSeen != cr){ai.crossSeen=cr;ai.crossT=G.t + G.diff.kReact + rnd(0.4f,1.0f);}if(G.t < ai.crossT){return false;}if(d < k.r + 24){k.face=Mathf.Atan2(cr.y - k.y,cr.x - k.x);k.wantX=k.wantY=0;if(k.atkCd <= 0){killerAttack(k);}return true;}aiGo(k,cr.x,cr.y,dt);return true;}
return false;
        }
    }
}
