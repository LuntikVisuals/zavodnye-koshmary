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
        // [f_update.js]
        public static O_inputVec_r inputVec()
        {
var x=IN.mx;var y=IN.my;
if((jt(IN.keys.KeyA) || jt(IN.keys.ArrowLeft))){x-=1;}
if((jt(IN.keys.KeyD) || jt(IN.keys.ArrowRight))){x+=1;}
if((jt(IN.keys.KeyW) || jt(IN.keys.ArrowUp))){y-=1;}
if((jt(IN.keys.KeyS) || jt(IN.keys.ArrowDown))){y+=1;}
var m=hypot(x,y);
if(m > 1){x/=m;y/=m;}
return new O_inputVec_r{x=x,y=y,m=Mathf.Min(1,m)};
        }
        // [f_update.js]
        public static void controlSurvPlayer__0(Surv s, float dt)
        {
s.wantX=s.wantY=0;
s.ctx=null;
if(((s.state == "dead" || s.state == "escaped") || s.state == "vent")){return;}
var v=inputVec();
if(s.state == "carried"){if((((jt(IN.pressed.act) || jt(IN.pressed.run)) || jt(IN.pressed.abl)) || jt(IN.pressed.item))){s.wiggle+=0.05f;}return;}
if((s.state == "stage" || s.state == "tent")){return;}
if(s.cocoon > 0){if((((jt(IN.pressed.act) || jt(IN.pressed.run)) || jt(IN.pressed.abl)) || jt(IN.pressed.item))){s.cocoon=Mathf.Max(0,s.cocoon - 0.12f);}return;}
if(s.state == "hidden"){if((v.m > 0.6f || jt(IN.pressed.act))){exitHide(s);}return;}
if(s.state == "downed"){s.wantX=v.x;s.wantY=v.y;return;}
if(jt(MG)){return;}
if(jt(s.chan)){if(v.m > 0.5f){chanStop(s,"move");}return;}
if(jt(s.act)){if((v.m > 0.35f || !jt(IN.btn.act))){if((s.act.type == "doorpress" && v.m <= 0.35f)){openDoorBy(s,s.act.o);}s.act=null;}return;}
s.wantX=v.x;
s.wantY=v.y;
s.sprint=(!(!jt(IN.btn.run)) && v.m > 0.2f);
s.ctx=findInteractS(s);
if((jt(IN.pressed.act) && jt(s.ctx))){doInteractS(s,s.ctx);}
if(jt(IN.pressed.abl)){useAbility(s);}
if(jt(IN.pressed.abl2)){useAbility2(s);}
if(jt(IN.pressed.abl3)){useAbility3(s);}
if(jt(IN.pressed.item)){useItem(s);}
        }
        // [f_update.js]
        public static void controlKillerPlayer__0(Killer k, float dt)
        {
k.wantX=k.wantY=0;
var v=inputVec();
k.ctx=findInteractK(k);
if(((jt(k.search) || k.stun > 0) || k.channel > 0)){return;}
if(jt(IN.pressed.pow2)){killerPower2(k);}
if(jt(IN.pressed.pow3)){killerPower3(k);}
if(G.you != k){return;}
if(k.count > 0){return;}
k.wantX=v.x;
k.wantY=v.y;
if(jt(IN.pressed.atk)){killerAttack(k);}
if(jt(IN.pressed.lunge)){killerLunge(k);}
if(jt(IN.pressed.pow)){killerPower(k);}
if((jt(IN.pressed.act) && jt(k.ctx))){doInteractK(k,k.ctx);}
        }
        // [f_update.js]
        public static void updateSurv(Surv s, float dt)
        {
if((s.state == "dead" || s.state == "escaped")){return;}
s.inv=Mathf.Max(0,s.inv - dt);
s.burst=Mathf.Max(0,s.burst - dt);
s.boost=Mathf.Max(0,s.boost - dt);
s.invis=Mathf.Max(0,s.invis - dt);
s.abCd=Mathf.Max(0,s.abCd - dt);
s.trapped=Mathf.Max(0,s.trapped - dt);
s.revealT=Mathf.Max(0,s.revealT - dt);
s.cocoon=Mathf.Max(0,s.cocoon - dt);
s.movedT+=dt;
v32SurvT(s,dt);
v33SurvT(s,dt);
if(s.state == "vent"){s.ventT-=dt;if(s.ventT <= 0){s.x=s.vent.to.x;s.y=s.vent.to.y;s.state="normal";s.vent=null;AU.locker(vAt(s.x,s.y,400));}return;}
if(s.state == "tent"){updateTentSurv(s,dt);return;}
if(s.state == "carried"){var k=jor(G.killers.Find1((kk)=>kk.carry == s),G.killer);s.x=k.x;s.y=k.y;s.face=k.face;s.wiggle+=dt / 20f;if(s.wiggle >= 1){dropCarried(k,true);}return;}
if(s.state == "stage"){s.stageT-=dt;if(s.stageT <= 0){elimSurv(s,"stage");}return;}
if(s.state == "hidden"){return;}
if(s.state == "downed"){var beingRevived=G.surv.Any((o)=>(jt(o.act) && o.act.o == s));if(!jt(beingRevived)){s.bleed-=dt;}if(s.bleed <= 0){elimSurv(s,"bleed");return;}}
if(jt(s.act)){updateAct(s,dt);}
var sprinting=((((jt(s.sprint) && jt(s.moving)) && s.state == "normal") && s.boost <= 0) && !jt(s.exhausted));
if(jt(sprinting)){s.stamina-=(float)dt / (4 * s.ch.sta);if(s.stamina <= 0){s.stamina=0;s.exhausted=true;}}else {if(!((jt(s.act) && s.act.type == "brace"))){s.stamina=Mathf.Min(1,s.stamina + dt * 0.16f);if((jt(s.exhausted) && s.stamina > 0.4f)){s.exhausted=false;}}}
var r=integrate(s,dt);
if(jt(s.moving)){s.movedT=0;}
v31Surv(s,dt);
if((s.state != "normal" && s.state != "downed")){return;}
if(s.state == "normal"){for(var i=jlen(G.traps) - 1;i >= 0;i--){var tp=G.traps[i];if((tp.t > 0.6f && dxy(s.x,s.y,tp.x,tp.y) < 16)){G.traps.Splice(i,1);s.trapped=3;s.revealT=5;AU.trap();makeNoise(s.x,s.y,900,"trap",null);msg(s.ch.name + " в капкане!","#ffb020");G.fx.Add(new Fx{type="ring",x=s.x,y=s.y,t=0,col="#ffb020"});if(s == G.you){G.shake=0.4f;vib(150);}}}}
if((jt(G.ev) && s.state == "normal")){for(var i=jlen(G.pumpkins) - 1;i >= 0;i--){var pk=G.pumpkins[i];if(dxy(s.x,s.y,pk.x,pk.y) < 24){G.pumpkins.Splice(i,1);var n=(jt(pk.big) ? 3 : 1);if(s == G.you){G.pk+=n;AU.tone(660,0.12f,"triangle",0.16f);AU.tone(990,0.18f,"triangle",0.12f,new JO{{"delay",0.08f}});if(jt(pk.big)){toast("Большая тыква! +3",1000);}}else {G.pkBots+=n;}G.fx.Add(new Fx{type="ring",x=pk.x,y=pk.y,t=0,col="#ffa030",r=40});}}}
if((s.state == "normal" && (s.x < TS * 0.75f || s.x > MW * TS - TS * 0.75f))){escapeSurv(s);}
if(jt(s.moving)){s.stepT-=dt;var fast=jor(s.sprint,s.boost > 0);if(s.stepT <= 0){s.stepT=(jt(fast) ? 0.27f : 0.42f);if(s.state == "downed"){s.stepT=0.8f;}var v=vAt(s.x,s.y,(s == listener() ? 100 : (jt(fast) ? 420 : 260))) * ((s == listener() ? 0.5f : 1)) * s.ch.stealth;AU.step(v);if((jt(fast) && s.invis <= 0)){makeNoise(s.x,s.y,260 * s.ch.stealth,"run",s);}}if(((jt(fast) && s.invis <= 0) && s.state == "normal")){s.scratchT-=dt;if(s.scratchT <= 0){s.scratchT=0.16f;G.scratches.Add(new Scratch{x=s.x + rnd(-8,8),y=s.y + rnd(-8,8),a=rnd(0,TAU),t=0});if(jlen(G.scratches) > 140){jshift(G.scratches);}}}}
if(jt(s.repairing)){s.noiseT-=dt;if(s.noiseT <= 0){s.noiseT=2.4f;makeNoise(s.repairing.x,s.repairing.y,170 * s.ch.stealth,"repair",s);}}
        }
        // [f_update.js]
        public static void updateKiller(Ent k, float dt)
        {
k.atkCd=Mathf.Max(0,k.atkCd - dt);
k.bashCd=Mathf.Max(0,(jor(k.bashCd,0)) - dt);
k.lungeCd=Mathf.Max(0,k.lungeCd - dt);
k.powCd=Mathf.Max(0,k.powCd - dt);
k.unseen=Mathf.Max(0,k.unseen - dt);
if(k.unseen > 0){fbT-=dt;if(fbT <= 0){var f=FB_MEL[(int)(fbIdx % jlen(FB_MEL))];fbIdx++;fbT=0.34f;if((jt(f) && jt(AU.ctx))){AU.musicBoxNote(f,((k == listener() ? 0.035f : 0.02f + 0.11f * vAt(k.x,k.y,700))) * Mathf.Max(0.3f,S.set.mus));}}}
k.wipe=Mathf.Max(0,k.wipe - dt);
k.swing=Mathf.Max(0,k.swing - dt);
if(jt(k.gone)){k.moving=false;return;}
v31KillerPre(k,dt);
if(k.stun > 0){k.stun-=dt;k.lunge=0;k.charge=0;k.moving=false;return;}
if(k.count > 0){k.moving=false;return;}
if(jt(k.search)){k.search.t-=dt;if(k.search.t <= 0){finishSearch(k);}k.moving=false;return;}
if(k.channel > 0){k.channel-=dt;k.moving=false;if(((k.ch.id == "springtrap" && jt(k.channelTo)) && random() < dt * 2.5f)){AU.ventScrape(vAt(k.channelTo.x,k.channelTo.y,480) * 0.45f);}if((k.channel <= 0 && jt(k.channelTo))){G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});k.x=k.channelTo.x;k.y=k.channelTo.y;k.channelTo=null;G.fx.Add(new Fx{type="puff",x=k.x,y=k.y,t=0});AU.servo(vAt(k.x,k.y,600));if((jt(k.bot) && !jt(k.noInvest))){k.ai.path=null;k.ai.state="investigate";var p=powerTarget(k);k.ai.invX=p.x;k.ai.invY=p.y;k.ai.invT=3;}}return;}
var r=integrate(k,dt);
if(k.lunge > 0){k.lunge-=dt;var t=findHitTarget(k,14);if(jt(t)){hurtSurv(t,k);k.lunge=0;k.atkCd=1.6f;k.wipe=1.1f;}else {if(k.lunge <= 0){k.atkCd=0.7f;k.wipe=0.5f;}}}
if(k.charge > 0){k.charge-=dt;var t=findHitTarget(k,12);if(jt(t)){hurtSurv(t,k);k.charge=0;k.atkCd=1.4f;k.wipe=1.2f;}else {if((jt(r.blocked) && r.moved < 300 * dt * 0.5f)){k.charge=0;stunKiller(k,1.3f,null);AU.bang(vAt(k.x,k.y,700));G.shake=Mathf.Max(G.shake,vAt(k.x,k.y,500) * 0.6f);}else {if(k.charge <= 0){k.wipe=0.6f;}}}}
if(jt(k.carry)){k.carry.x=k.x;k.carry.y=k.y;}
v31Killer(k,dt);
if(jt(k.moving)){k.stepT-=dt;if(k.stepT <= 0){k.stepT=(k.charge > 0 ? 0.2f : 0.45f);AU.step(vAt(k.x,k.y,520) * ((k == listener() ? 0.35f : 1)),true);}k.servoT-=dt;if(k.servoT <= 0){k.servoT=rnd(0.5f,1.3f);AU.servo(vAt(k.x,k.y,480) * ((k == listener() ? 0.3f : 0.9f)));}}
        }
        // [f_update.js]
        public static void updateLamps(float dt)
        {
var KS=(jt(G) ? G.killers.WhereL((kk)=>!jt(kk.gone)) : new List<object>());
foreach(var l in LAMPS){var v=l.i;var t=((jt(G) ? G.t : now() / 1000f)) + l.ph;if(l.type == 1){if((Mathf.Sin(t * 1.7f) > 0.93f || random() < 0.004f)){v*=(random() < 0.5f ? 0.15f : 0.6f);}}else {if(l.type == 2){var n=Mathf.Sin(t * 7) + Mathf.Sin(t * 13.3f) + Mathf.Sin(t * 2.1f);v*=(n > 1.2f ? 0.05f : (n > 0.4f ? 0.5f + random() * 0.3f : 1));if(random() < 0.03f){v*=0.1f;}}else {v*=0.95f + Mathf.Sin(t * 3) * 0.03f;}}foreach(var k in KS){if(dxy(k.x,k.y,l.x,l.y) < 170){if(random() < 0.25f){v*=random() * 0.5f;}break;}}if((jt(G) && G.outage > 0)){v=((G.outage < 0.6f && random() < 0.5f) ? v * 0.4f : 0);}l.cur=v;}
        }
        // [f_update.js]
        public static void updateGame__0(float dt)
        {
if((!jt(G) || jt(G.over))){return;}
G.t+=dt;
if(G.endT < 0){G.timer-=dt;if((G.timer <= 0 && jt(G.ev))){G.timer=0;foreach(var k in G.killers){if(jt(k.carry)){dropCarried(k,false);}}foreach(var s in G.surv){if((s.state == "dead" || s.state == "escaped")){continue;}if(jt(s.hide)){s.hide.occ=null;s.hide=null;}s.state="escaped";s.fate="dawn";s.act=null;}msg("Рассвет! Джейсон уходит в туман…","#ffd08a");AU.chime();G.endT=G.t + 2.2f;}else {if(G.timer <= 0){G.timer=0;foreach(var s in G.surv){if((s.state != "dead" && s.state != "escaped")){if(jt(s.hide)){s.hide.occ=null;s.hide=null;}elimSurv(s,"time");}}msg("Время вышло!","#ff5060");}}}
if(jt(G.ev)){G.pkSpawnT-=dt;if(G.pkSpawnT <= 0){G.pkSpawnT=3;if(jlen(G.pumpkins) < 22){spawnPumpkin(false);}}foreach(var p in G.pumpkins){p.ph+=dt;}}
G.outage=Mathf.Max(0,G.outage - dt);
G.revealSurv=Mathf.Max(0,G.revealSurv - dt);
G.revealKiller=Mathf.Max(0,G.revealKiller - dt);
G.shake=Mathf.Max(0,G.shake - dt * 2);
G.flash=Mathf.Max(0,G.flash - dt * 2.5f);
G.redFlash=Mathf.Max(0,G.redFlash - dt * 1.8f);
if(jt(G.jump)){G.jump.t+=dt;if(G.jump.t > G.jump.dur){G.jump=null;}}
updateLamps(dt);
foreach(var g in G.gens){g.rep=0;}
foreach(var s in G.surv){if(jt(s.bot)){botSurv(s,dt);}else {controlSurvPlayer(s,dt);}}
foreach(var k in jslice(G.killers)){if(jt(k.gone)){continue;}if(jt(k.bot)){botKiller(k,dt);}else {controlKillerPlayer(k,dt);}}
foreach(var s in G.surv){updateSurv(s,dt);}
foreach(var k in G.killers){updateKiller(k,dt);}
v31Update(dt);
v32Update(dt);
v33Update(dt);
if((G.you.kind == 's' && jt(G.you.repairing))){G.you.repairing.rep++;}
foreach(var d in DOORLIST){if(G.t - d.last > 0.25f){d.push=(jt(doorBraced(d)) ? Mathf.Max(0,d.push - dt * 0.5f) : 0);}d.anim+=(((jt(d.open) ? 1 : 0)) - d.anim) * Mathf.Min(1,dt * 10);if((jt(d.brace) && !jt(doorBraced(d)))){d.brace=null;}}
foreach(var g in G.gates){g.anim+=(((jt(g.open) ? 1 : 0)) - g.anim) * Mathf.Min(1,dt * 2);}
foreach(var h in G.hides){h.shake=Mathf.Max(0,h.shake - dt);}
for(var i=jlen(G.decoys) - 1;i >= 0;i--){var d=G.decoys[i];d.t+=dt;if((d.t >= 0.6f && !jt(d.popped))){d.popped=true;makeNoise(d.x,d.y,750,"decoy",null);jpop(AU);G.fx.Add(new Fx{type="confetti",x=d.x,y=d.y,t=0});G.fx.Add(new Fx{type="flash",x=d.x,y=d.y,t=0,r=120});}if(d.t > 1.2f){G.decoys.Splice(i,1);}}
foreach(var tp in G.traps){tp.t+=dt;}
for(var i=jlen(G.noises) - 1;i >= 0;i--){G.noises[i].t+=dt;if(G.noises[i].t > 30){G.noises.Splice(i,1);}}
for(var i=jlen(G.scratches) - 1;i >= 0;i--){G.scratches[i].t+=dt;if(G.scratches[i].t > 7){G.scratches.Splice(i,1);}}
for(var i=jlen(G.fx) - 1;i >= 0;i--){G.fx[i].t+=dt;if(G.fx[i].t > 1.5f){G.fx.Splice(i,1);}}
for(var i=jlen(G.msgs) - 1;i >= 0;i--){G.msgs[i].t+=dt;if(G.msgs[i].t > 4.5f){G.msgs.Splice(i,1);}}
foreach(var g in G.gens){if((g.rep > 0 && !jt(g.done))){g.noiseT-=dt;if(g.noiseT <= 0){g.noiseT=rnd(0.8f,1.6f);AU.tone(rnd(140,260),0.08f,"square",0.06f * vAt(g.x,g.y,380));}}}
if(jt(MG)){updateMinigame(dt);}
updateAudioState(dt);
if(G.role == 's'){var y=G.you;if((y.state == "dead" || y.state == "escaped")){if(((!jt(G.spect) || G.spect.state == "dead") || G.spect.state == "escaped")){G.spect=jor(aliveSurv()[0],null);}}}
if((G.endT < 0 && jt(G.surv.All((s)=>(s.state == "dead" || s.state == "escaped"))))){G.endT=G.t + 2.2f;}
if((G.endT > 0 && G.t >= G.endT)){G.over=true;endRound();}
        }
        // [f_update.js]
        public static void updateAudioState(float dt)
        {
if(!jt(AU.ctx)){return;}
var L=listener();
var k=(jt(L) ? nearestKiller(L) : G.killer);
float chase=0;
if(((((G.role == 's' && jt(L)) && L.kind == 's') && L.state != "dead") && L.state != "escaped")){var d=dist(L,k);var TR=430 * kTerrorMul(k);if(d < TR){G.heartT-=dt;var f=1 - (float)d / TR;if(G.heartT <= 0){G.heartT=lerp(1.05f,0.36f,f);AU.heart(0.25f + f * 0.6f);G.beat=1;}}var seen=((d < 330 && jt(los(L.x,L.y,k.x,k.y))) && L.state == "normal");if(jt(seen)){chase=0.5f + 0.4f * (1 - d / 330f);if(G.t - G.lastSting > 14){G.lastSting=G.t;AU.stinger();G.flash=Mathf.Max(G.flash,0.15f);}}if(jt(G.killers.Any((kk)=>(((jt(kk.bot) && !jt(kk.gone)) && kk.ai.tgt == L) && kk.ai.state == "chase")))){chase=Mathf.Max(chase,0.7f);}}else {if(G.role == 'k'){if(((jt(k.ai) && !jt(k.bot)) && !jt(kBlind(k)))){var tg=G.surv.Find1((s)=>(((s.state == "normal" && dist(s,k) < 300) && jt(los(k.x,k.y,s.x,s.y))) && s.invis <= 0));if(jt(tg)){chase=0.45f;}}}}
G.beat=Mathf.Max(0,G.beat - dt * 3);
AU.setDrone(0.9f,chase);
        }
    }
}
