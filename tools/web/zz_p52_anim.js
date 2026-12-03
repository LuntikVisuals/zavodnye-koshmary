/* ===== Patch 5.2: Чика, Бонни, Фокси — abilities, bots, buttons. Numbers: WW52 (zz_p52_cfg.js). Art: zz_p52_art.js.
   State lives on the entities (k.c52*, s.c52*) and in G.c52, so the generic LAN snapshot carries it to clients. ===== */
const isChica=k=>!!(k&&k.kind==='k'&&k.ch&&k.ch.id==='chica');
const isBonnie=k=>!!(k&&k.kind==='k'&&k.ch&&k.ch.id==='bonnie');
const isFoxy=k=>!!(k&&k.kind==='k'&&k.ch&&k.ch.id==='foxy');
const isC52=k=>isChica(k)||isBonnie(k)||isFoxy(k);
function c52(){if(!G.c52)G.c52={cups:[],arms:[],hooks:[],dark:0,darkBy:null,exitBlock:0,n:0};return G.c52}
function c52U(n){const E=c52();if(!E.use)E.use={};E.use[n]=(E.use[n]||0)+1}
function c52Busy(k){return k.gone||k.stun>0||k.channel>0||k.count>0||!!k.search}
function c52Free(s){return !!s&&s.state==='normal'}
/* ---------- shared: a thrown object flies straight until it hits a survivor, a wall or its range ---------- */
function c52Fly(o,dt,spd,range,hitR,filter){const st=Math.max(1,Math.ceil(spd*dt/8));const sx=o.vx*dt/st,sy=o.vy*dt/st;
 for(let i=0;i<st;i++){o.x+=sx;o.y+=sy;o.d+=Math.hypot(sx,sy);
  for(const s of G.surv){if(!c52Free(s)||s.invis>0)continue;if(filter&&!filter(s))continue;if(dxy(s.x,s.y,o.x,o.y)<hitR)return s}
  if(solidT(Math.floor(o.x/TS),Math.floor(o.y/TS))){o.x-=sx;o.y-=sy;return 'wall'}
  if(o.d>=range)return 'end'}return null}
function c52Throw(k,spd){const a=k.face;return {x:k.x+Math.cos(a)*16,y:k.y+Math.sin(a)*16,vx:Math.cos(a)*spd,vy:Math.sin(a)*spd,d:0,a}}
/* ================= ЧИКА ================= */
function c52CupsOf(k){return c52().cups.filter(c=>c.by===k)}
function c52CupOn(s){return G.c52?G.c52.cups.find(c=>c.st==='cling'&&c.on===s):null}
function c52ChicaInit(k){if(k.c52init)return;k.c52init=1;k.c52main=1;k.c52extra=WW52.CHICA.playCups;k.c52hunger=0;k.c52play=0;k.c52pizza=0;k.c52eat=0;k.c52gap=0;k.c52xok=0}
function c52ThrowCup(k){const C=WW52.CHICA;c52ChicaInit(k);if(k.carry||c52Busy(k))return false;const E=c52();
 let extra=false;
 if(k.c52play>0&&k.c52xok>0&&k.c52extra>0){if(k.c52gap>0)return false;extra=true}
 else{if(!k.c52main){if(k===G.you||LAN.ctlPeer)toast('Сначала подбери Кекса',900);return false}if(k.powCd>0)return false}
 if(E.cups.filter(c=>c.by===k).length>=C.maxCups)return false;
 const o=c52Throw(k,C.cupSpd);Object.assign(o,{st:'fly',on:null,by:k,t:0,extra,id:++E.n,jumpT:0,wa:Math.random()*TAU});E.cups.push(o);
 if(extra){k.c52extra--;k.c52xok--;k.c52gap=C.playGap}else{k.c52main=0;k.powCd=C.cupCd}
 k.swing=0.25;try{AU.whoosh();AU.tone(520,0.12,'triangle',0.08*Math.max(0.3,vAt(k.x,k.y,600)),{slide:-180})}catch(e){}
 c52U(extra?'cupx':'cup');if(k===G.you)toast(extra?'Кекс! (осталось '+k.c52extra+')':'Кекс брошен',700);return true}
function c52CupLand(c,s){if(s&&s!=='wall'&&s!=='end'){c52Cling(c,s);return}c.st='wander';c.t=0}
function c52Cling(c,s){c52U('cling');c.st='cling';c.on=s;c.t=WW52.CHICA.clingT;c.jumpT=WW52.CHICA.jumpGap;c.x=s.x;c.y=s.y;
 try{AU.tone(880,0.08,'square',0.06*Math.max(0.3,vAt(s.x,s.y,500)));AU.tone(660,0.1,'square',0.05*Math.max(0.3,vAt(s.x,s.y,500)),{delay:0.08})}catch(e){}
 G.fx.push({type:'ring',x:s.x,y:s.y,t:0,col:'#ffd84a',r:26});if(s===G.you)toast('На тебе Кекс! Ты медленнее',1300)}
function c52UpdateCups(dt){const C=WW52.CHICA,E=c52();
 for(const c of E.cups){c.t=Math.max(0,c.t-(c.st==='cling'?dt:0));c.jumpT=Math.max(0,c.jumpT-dt);
  if(c.st==='fly'){const r=c52Fly(c,dt,C.cupSpd,C.cupRange,C.cupHitR,s=>!c52CupOn(s));if(r)c52CupLand(c,r);continue}
  if(c.st==='cling'){const s=c.on;if(!c52Free(s)){c.st='wander';c.on=null;c.t=0;continue}c.x=s.x;c.y=s.y;s.revealT=Math.max(s.revealT,0.25);
   if(c.jumpT<=0){const o=nearestBy(G.surv,s,C.jumpR,x=>x!==s&&c52Free(x)&&!c52CupOn(x));if(o){const rem=c.t;c52Cling(c,o);c.t=Math.max(rem,0.01);continue}}
   if(c.t<=0){c.st='wander';c.on=null;c.jumpT=C.jumpGap;c.x=s.x+Math.cos(c.wa)*20;c.y=s.y+Math.sin(c.wa)*20;if(solidT(Math.floor(c.x/TS),Math.floor(c.y/TS))){c.x=s.x;c.y=s.y}}continue}
  if(c.st==='wander'){c.wt=(c.wt||0)-dt;if(c.wt<=0){c.wt=1+Math.random()*2;c.wa=Math.random()*TAU}
   const nx=c.x+Math.cos(c.wa)*C.wanderSpd*dt,ny=c.y+Math.sin(c.wa)*C.wanderSpd*dt;
   if(!solidT(Math.floor(nx/TS),Math.floor(ny/TS))&&!solidT(Math.floor((nx+Math.cos(c.wa)*6)/TS),Math.floor((ny+Math.sin(c.wa)*6)/TS))){c.x=nx;c.y=ny}else{c.wa+=Math.PI*(0.5+Math.random());c.wt=0.6}
   if(c.jumpT<=0){const o=nearestBy(G.surv,c,C.wanderJumpR,x=>c52Free(x)&&x.invis<=0&&!c52CupOn(x));if(o){c52Cling(c,o);continue}}
   for(const s of G.surv)if(c52Free(s)&&dxy(s.x,s.y,c.x,c.y)<C.revealR){if(!(s.revealT>0)&&c.by&&!c.by.bot&&c.by===G.you)msg('Кекс видит: '+s.ch.name,'#ffd84a');s.revealT=Math.max(s.revealT,C.revealT)}}}
 E.cups=E.cups.filter(c=>c.by&&!c.by.gone&&G.killers.includes(c.by))}
function c52NearCup(k){const C=WW52.CHICA;return nearestBy(c52().cups,k,C.pickR,c=>c.by===k&&c.st!=='fly'&&c.st!=='cling')}
function c52CanEat(k){return k.c52play>0&&k.c52hunger>=WW52.CHICA.hungerNeed&&k.c52eat>0}
function c52PickCup(k,c,eat){const C=WW52.CHICA,E=c52();const i=E.cups.indexOf(c);if(i<0)return false;E.cups.splice(i,1);
 if(c.extra)k.c52extra=Math.min(C.playCups,k.c52extra+1);else k.c52main=1;
 if(eat&&c52CanEat(k)){c52U('eat');k.c52eat--;k.c52play+=C.eatExtend;c52EatBlock(k);try{AU.tone(300,0.15,'sawtooth',0.12);AU.tone(200,0.2,'sawtooth',0.1,{delay:0.12})}catch(e){}G.fx.push({type:'ring',x:k.x,y:k.y,t:0,col:'#ff9a2a',r:40});
  if(k===G.you)toast('Ням! «Время играть!» +'+C.eatExtend+' с · съесть ещё: '+k.c52eat,1100);return true}
 c52U('pick');try{AU.click()}catch(e){}if(k===G.you)toast('Кекс подобран',600);return true}
function c52EatBlock(k){const C=WW52.CHICA,E=c52();const open=G.power||G.gensDone>=G.gensNeed;
 if(!open){const g=nearestBy(G.gens,k,1e9,g=>!g.done);if(g){g.c52block=C.eatBlock;g.repairing=null;for(const s of G.surv)if(s.repairing===g)s.repairing=null;G.fx.push({type:'ring',x:g.x,y:g.y,t:0,col:'#ff9a2a',r:50});msg('Чика заблокировала генератор на '+C.eatBlock+' с!','#ffb04a');return}}
 E.exitBlock=C.eatBlock;msg('Чика заблокировала выход на '+C.eatBlock+' с!','#ffb04a');for(const s of G.surv)if(s.act&&s.act.type==='gate')s.act=null}
function c52Pizza(k){const C=WW52.CHICA;c52ChicaInit(k);if((k.powCd2||0)>0||c52Busy(k))return false;k.c52pizza=C.pizzaT;k.powCd2=C.pizzaCd;
 try{AU.tone(340,0.1,'triangle',0.1);AU.tone(420,0.12,'triangle',0.1,{delay:0.1})}catch(e){}c52U('pizza');msg(kName(k)+': «Пицца!»','#ffb04a');if(k===G.you)toast('+10% к скорости на 5 с',900);return true}
function c52Play(k){const C=WW52.CHICA;c52ChicaInit(k);if((k.powCd3||0)>0||c52Busy(k)||k.c52play>0)return false;
 k.c52play=C.playT;k.powCd3=C.playCd;k.c52xok=k.c52extra>=C.playCups?C.playCups:0;k.c52eat=k.c52hunger>=C.hungerNeed?C.eatMax:0;
 try{AU.tone(90,0.9,'sawtooth',0.14,{slide:-40});AU.musicBoxNote&&AU.musicBoxNote(523,0.08)}catch(e){}G.fx.push({type:'ring',x:k.x,y:k.y,t:0,col:'#ffffff',r:70});
 c52U('play');msg(kName(k)+': «Время играть!»','#ffe27a');if(k===G.you)toast(k.c52xok?'Время играть! Можно бросить 3 кекса':'Время играть! (подбери все 3 кекса, чтобы снова бросать три)',1400);return true}
/* ================= БОННИ ================= */
function c52BonnieInit(k){if(k.c52init)return;k.c52init=1;k.c52arm=1;k.c52armless=0;k.c52grab=0;k.c52dark=0}
function c52Roar(k){const B=WW52.BONNIE;c52BonnieInit(k);if(k.powCd>0||c52Busy(k))return false;k.powCd=B.roarCd;
 for(const s of G.surv){if(s.state==='dead'||s.state==='escaped')continue;s.c52roar=B.roarT}
 try{AU.tone(60,1.1,'sawtooth',0.2,{slide:30});AU.noise(0.9,0.14,{f:300,q:0.6})}catch(e){}G.shake=Math.max(G.shake||0,0.4);G.fx.push({type:'ring',x:k.x,y:k.y,t:0,col:'#9a7aff',r:120});
 c52U('roar');msg(kName(k)+': «Рев»! Все замедлены и не могут лечиться 10 с','#b8a0ff');return true}
function c52Dark(k){const B=WW52.BONNIE;c52BonnieInit(k);if((k.powCd2||0)>0||c52Busy(k))return false;k.powCd2=B.darkCd;k.c52dark=B.darkT;const E=c52();E.dark=B.darkT;E.darkBy=k;
 try{AU.tone(45,1.4,'sine',0.2,{slide:-10})}catch(e){}c52U('dark');msg(kName(k)+': «Я покажу вам как я вижу этот мир!»','#ff5a5a');return true}
function c52Grab(k){const B=WW52.BONNIE;c52BonnieInit(k);if(k.c52grab){k.c52grab=0;if(k===G.you)toast('Отменено',600);return true}
 if(c52Busy(k)||k.carry)return false;if(!k.c52arm){if(k===G.you||LAN.ctlPeer)toast('Нет руки: она вернётся через '+Math.ceil(k.c52armless)+' с',1000);return false}
 k.c52grab=0.001;c52U('grab');try{AU.tone(140,0.5,'sawtooth',0.1,{slide:80})}catch(e){}if(k===G.you)toast('Рука вперёд! Нажми ещё раз, чтобы отменить',1100);return true}
function c52ArmThrow(k){const B=WW52.BONNIE;c52BonnieInit(k);if((k.powCd4||0)>0||c52Busy(k)||k.carry||k.c52grab)return false;if(!k.c52arm)return false;
 const o=c52Throw(k,B.armSpd);Object.assign(o,{st:'fly',on:null,by:k,t:0,hit:false});c52().arms.push(o);c52U('arm');k.c52arm=0;k.c52armless=B.armless;k.powCd4=B.armCd;k.swing=0.3;
 try{AU.whoosh();AU.tone(180,0.2,'square',0.08,{slide:-60})}catch(e){}if(k===G.you)toast('Запчасть брошена',700);return true}
function c52ArmOn(s){return G.c52?G.c52.arms.find(a=>a.st==='cling'&&a.on===s):null}
function c52UpdateArms(dt){const B=WW52.BONNIE,E=c52();
 for(const a of E.arms){
  if(a.st==='fly'){const r=c52Fly(a,dt,B.armSpd,B.armRange,B.armHitR);if(!r)continue;
   if(r!=='wall'&&r!=='end'){const s=r;a.hit=true;c52U('armhit');hurtSurv(s,a.by);if(c52Free(s)){a.st='cling';a.on=s;a.t=B.armT;if(s===G.you)toast('На тебе рука Бонни! Попроси союзника снять (4 с)',1600)}else{a.st='ground';a.x=s.x;a.y=s.y}}
   else a.st='ground';continue}
  if(a.st==='cling'){const s=a.on;a.t-=dt;if(!c52Free(s)||a.t<=0){a.st='ground';a.on=null;if(s){a.x=s.x+8;a.y=s.y+8}continue}a.x=s.x;a.y=s.y;s.revealT=Math.max(s.revealT,0.25)}}
 E.arms=E.arms.filter(a=>a.by&&!a.by.gone&&!a.by.c52arm&&G.killers.includes(a.by))}
/* ================= ФОКСИ ================= */
function c52FoxyInit(k){if(k.c52init)return;k.c52init=1;k.c52aim=0;k.c52leap=0;k.c52rec=0;k.c52run=0}
function c52Leap(k){const F=WW52.FOXY;c52FoxyInit(k);if(k.powCd>0||c52Busy(k)||k.carry||k.lunge>0||k.c52aim>0||k.c52rec>0||k.atkCd>0)return false;
 k.powCd=F.leapCd;if(k.c52run>0){c52LeapGo(k)}else{k.c52aim=F.aimT;try{AU.tone(220,0.3,'sawtooth',0.07,{slide:-60})}catch(e){}}return true}
function c52LeapGo(k){const F=WW52.FOXY;c52U('leap');k.c52aim=0;k.c52leap=F.leapT;k.c52hit=false;k.lunge=F.leapT;try{AU.whoosh();AU.tone(300,0.2,'sawtooth',0.1,{slide:200})}catch(e){}if(k===G.you)toast('Прыжок!',500)}
function c52Run(k){const F=WW52.FOXY;c52FoxyInit(k);if((k.powCd2||0)>0||c52Busy(k))return false;k.c52run=F.runT;k.powCd2=F.runCd;try{AU.tone(150,0.3,'square',0.08,{slide:120})}catch(e){}
 c52U('run');msg(kName(k)+': «Бег»!','#ff8a5a');if(k===G.you)toast('+50% к скорости на 6 с',800);return true}
function c52Hook(k){const F=WW52.FOXY;c52FoxyInit(k);if((k.powCd3||0)>0||c52Busy(k)||k.carry||k.c52aim>0||k.c52leap>0)return false;
 const o=c52Throw(k,F.hookSpd);Object.assign(o,{st:'fly',by:k,t:0});c52U('hook');c52().hooks.push(o);k.powCd3=F.hookCd;k.swing=0.25;
 try{AU.whoosh();AU.tone(900,0.1,'square',0.05)}catch(e){}return true}
function c52UpdateHooks(dt){const F=WW52.FOXY,E=c52();
 for(const h of E.hooks){if(h.st==='fly'){const r=c52Fly(h,dt,F.hookSpd,F.hookRange,F.hookHitR);if(!r)continue;
   if(r!=='wall'&&r!=='end'){const s=r,k=h.by;const d=dist(s,k);const pull=Math.max(0,Math.min(F.hookPull,d-28));const a=Math.atan2(k.y-s.y,k.x-s.x);
    s.c52pull={vx:Math.cos(a)*pull/F.hookPullT,vy:Math.sin(a)*pull/F.hookPullT,t:F.hookPullT};s.c52hook=F.hookSlowT;if(s.act)s.act=null;if(s.repairing)s.repairing=null;
    c52U('hookhit');h.st='pull';h.on=s;h.t=F.hookPullT;try{AU.tone(700,0.15,'square',0.08,{slide:-300})}catch(e){}msg(kName(k)+' зацепил крюком: '+s.ch.name,'#ff8a5a');if(s===G.you){toast('Крюк! Тебя тянет к Фокси',1200);G.shake=0.3}}
   else{h.st='back';h.t=0.3}continue}
  if(h.st==='pull'){h.t-=dt;if(h.on){h.x=h.on.x;h.y=h.on.y}if(h.t<=0)h.st='done';continue}
  if(h.st==='back'){h.t-=dt;if(h.t<=0)h.st='done'}}
 E.hooks=E.hooks.filter(h=>h.st!=='done'&&h.by&&!h.by.gone)}
/* ================= hooks into the game ================= */
{const _vp=v31Power;v31Power=function(k){if(isChica(k))return c52ThrowCup(k);if(isBonnie(k))return c52Roar(k);if(isFoxy(k))return c52Leap(k);return _vp.apply(this,arguments)}}
{const _p2=killerPower2;killerPower2=function(k){if(isChica(k))return c52Pizza(k);if(isBonnie(k))return c52Dark(k);if(isFoxy(k))return c52Run(k);return _p2.apply(this,arguments)}}
{const _p3=killerPower3;killerPower3=function(k){if(isChica(k))return c52Play(k);if(isBonnie(k))return c52Grab(k);if(isFoxy(k))return c52Hook(k);return _p3.apply(this,arguments)}}
function killerPower4(k){if(isBonnie(k))return c52ArmThrow(k);return false}
// v31Power is only reached through killerPower; make sure the cooldown there does not block Chica's 3 extra throws
{const _kp=killerPower;killerPower=function(k){if(isC52(k)){if(k.count>0||k.gone)return false;return v31Power(k)}return _kp.apply(this,arguments)}}
{const _ck=controlKillerPlayer;controlKillerPlayer=function(k,dt){_ck.apply(this,arguments);if(isBonnie(k)&&IN.pressed.pow4&&!c52Busy(k))killerPower4(k);
 if(isFoxy(k)&&k.c52aim>0){const v=inputVec();if(v.m>0.2)k.face=Math.atan2(v.y,v.x);k.wantX=k.wantY=0}}}
{const _ks=killerSpeed;killerSpeed=function(k){const v=_ks(k);if(!isC52(k)||v<=0)return v;
 if(isFoxy(k)){if(k.c52aim>0||k.c52rec>0)return 0;if(k.c52leap>0&&k.lunge>0)return WW52.FOXY.leapSpd;if(k.lunge>0||k.charge>0)return v;return k.c52run>0?v*(1+WW52.FOXY.runSpd):v}
 if(k.lunge>0||k.charge>0)return v;let m=1;
 if(isChica(k)){if(k.c52pizza>0)m*=1+WW52.CHICA.pizzaSpd;if(k.c52play>0)m*=1+(k.c52hunger>=WW52.CHICA.hungerNeed?WW52.CHICA.playSpdHungry:WW52.CHICA.playSpd)}
 if(isBonnie(k)){if(k.c52dark>0)m*=1+WW52.BONNIE.darkSpd;if(k.c52grab>0)m*=1+Math.min(WW52.BONNIE.grabMax,Math.floor(k.c52grab)*WW52.BONNIE.grabRamp)}
 return v*m}}
{const _ka=killerAttack;killerAttack=function(k){if(isFoxy(k)&&(k.c52aim>0||k.c52rec>0||k.c52leap>0))return false;return _ka.apply(this,arguments)}}
{const _kl=killerLunge;killerLunge=function(k){if(isFoxy(k)&&(k.c52aim>0||k.c52rec>0||k.c52leap>0))return false;return _kl.apply(this,arguments)}}
{const _sk=stunKiller;stunKiller=function(k,t,by){if(isBonnie(k)&&k.c52grab>0)return;if(isFoxy(k)){k.c52aim=0;k.c52leap=0}return _sk.apply(this,arguments)}}
{const _uk=updateKiller;updateKiller=function(k,dt){if(!isC52(k))return _uk.apply(this,arguments);
 if(isChica(k)){c52ChicaInit(k);k.c52pizza=Math.max(0,k.c52pizza-dt);k.c52gap=Math.max(0,k.c52gap-dt);if(k.c52play>0){k.c52play=Math.max(0,k.c52play-dt);if(k.c52play<=0){k.c52xok=0;k.c52eat=0}}}
 if(isBonnie(k)){c52BonnieInit(k);k.powCd4=Math.max(0,(k.powCd4||0)-dt);k.c52dark=Math.max(0,k.c52dark-dt);
  if(!k.c52arm){k.c52armless=Math.max(0,k.c52armless-dt);if(k.c52armless<=0){k.c52arm=1;const E=c52();E.arms=E.arms.filter(a=>a.by!==k);if(k===G.you)toast('Рука вернулась',800)}}
  if(k.c52grab>0){if(k.carry||k.gone)k.c52grab=0;else k.c52grab+=dt}}
 if(isFoxy(k)){c52FoxyInit(k);k.c52run=Math.max(0,k.c52run-dt);k.c52rec=Math.max(0,k.c52rec-dt);
  if(k.c52aim>0){k.wantX=k.wantY=0;if(k.stun>0||k.gone){k.c52aim=0}else{k.c52aim-=dt;if(k.c52aim<=0)c52LeapGo(k)}}}
 const lunge0=k.lunge;_uk.apply(this,arguments);
 if(isFoxy(k)&&k.c52leap>0){k.c52leap=Math.max(0,k.c52leap-dt);if(k.lunge<=0||k.c52leap<=0){const hit=!!k.c52hit;k.c52leap=0;k.lunge=0;
   if(hit){c52U('leaphit');k.powCd2=Math.max(0,(k.powCd2||0)-WW52.FOXY.pirateCut);if(k===G.you)toast('«Пират»: «Бег» быстрее на '+WW52.FOXY.pirateCut+' с',900)}else{k.c52rec=WW52.FOXY.missT;if(k===G.you)toast('Промах! 2 с прихожу в себя',900)}}}}}
{const _hs=hurtSurv;hurtSurv=function(s,k,kind){const hp0=s.hp,st0=s.state,inj=s.hp<s.maxHp;const r=_hs.apply(this,arguments);const hit=s.hp<hp0||s.state!==st0;
 if(hit&&isFoxy(k)&&k.c52leap>0)k.c52hit=true;
 if(hit&&isBonnie(k)&&k.c52grab>0){k.c52grab=0;const B=WW52.BONNIE;
  if(s.state==='normal'&&inj){downSurv(s,k)}
  c52U('grabhit');if(s.state==='downed'){s.c52nr=1;msg(s.ch.name+': Бонни забрал зрение — союзники не смогут поднять','#ff5a5a')}else if(s.state==='normal'){s.c52blind=B.blindT;if(s===G.you)toast('Ты ослеп!',1200)}}
 return r}}
{const _po=placeOnStage;placeOnStage=function(k){const had=!!k.carry;_po.apply(this,arguments);if(had&&isChica(k)){c52ChicaInit(k);k.c52hunger++;
 if(k===G.you)toast('Голод: '+Math.min(k.c52hunger,WW52.CHICA.hungerNeed)+'/'+WW52.CHICA.hungerNeed+(k.c52hunger===WW52.CHICA.hungerNeed?' — можно есть кексы во «Время играть!»':''),1500)}}}
// survivors: slows
{const _ss=survSpeed;survSpeed=function(s){const v=_ss(s);if(v<=0||s.state!=='normal'||!G)return v;let m=1;
 if(s.c52roar>0)m*=1-WW52.BONNIE.roarSlow;if(c52CupOn(s))m*=1-WW52.CHICA.slow;if(c52ArmOn(s))m*=1-WW52.BONNIE.armSlow;if(s.c52hook>0)m*=1-WW52.FOXY.hookSlow;return v*m}}
// anti-heal (Рев) and «can't be raised by teammates» (Бонни's 3rd)
function c52NoHeal(s){return !!s&&(s.c52roar>0||!!s.c52nr)}
{const _rv=revive;revive=function(s,by){if(c52NoHeal(s)){if(by===G.you)toast(s.c52nr?'Его не поднять: Бонни забрал зрение':'Сейчас нельзя лечить («Рев»)',1200);return}return _rv.apply(this,arguments)}}
{const _sa=startAct;startAct=function(s,type,o){if(type==='revive'&&c52NoHeal(o)){if(s===G.you)toast(o.c52nr?'Его не поднять: Бонни забрал зрение':'Сейчас нельзя лечить («Рев»)',1200);return}
 if(type==='gate'&&G.c52&&G.c52.exitBlock>0){if(s===G.you)toast('Выход заблокирован ещё '+Math.ceil(G.c52.exitBlock)+' с',1000);return}return _sa.apply(this,arguments)}}
{const _ui=useItem;useItem=function(s){if(s&&s.c52roar>0&&s.item&&s.item.type==='med'&&s.hp<s.maxHp){if(s===G.you)toast('Сейчас нельзя лечиться («Рев»)',1200);return false}return _ui.apply(this,arguments)}}
// generators / exit blocked by Chica's eaten cupcake
{const _ga=genAddProgress;genAddProgress=function(g,v,who){if(g&&g.c52block>0&&v>0)return;return _ga.apply(this,arguments)}}
{const _gs=genStepComplete;genStepComplete=function(g,who){if(g&&g.c52block>0)return;return _gs.apply(this,arguments)}}
{const _es=escapeSurv;escapeSurv=function(s){if(G.c52&&G.c52.exitBlock>0)return;return _es.apply(this,arguments)}}
{const _ua=updateAct;updateAct=function(s,dt){const a=s.act;
 if(a&&a.type==='gate'&&G.c52&&G.c52.exitBlock>0){s.act=null;return}
 if(a&&a.type==='c52arm'){const arm=a.o;if(!arm||arm.st!=='cling'||s.state!=='normal'||!arm.on||dist(s,arm.on)>60){s.act=null;return}a.t+=dt;
  if(a.t>=a.dur){s.act=null;const o=arm.on;arm.st='ground';arm.on=null;arm.x=o.x+10;arm.y=o.y+6;const T=WW52.BONNIE.armRevealT;o.revealT=Math.max(o.revealT,T);s.revealT=Math.max(s.revealT,T);
   msg(s.ch.name+' '+gw(s,'снял','сняла')+' руку Бонни с '+o.ch.name+' — Бонни видит обоих','#b8a0ff');try{AU.click()}catch(e){}}return}
 return _ua.apply(this,arguments)}}
{const _fi=findInteractS;findInteractS=function(s){const r=_fi(s);if(r&&(r.type==='revive'||r.type==='rescue'||r.type==='unweb'||r.type==='gate'))return r;
 if(s.state==='normal'&&G.c52&&G.c52.arms.length){const o=nearestBy(G.surv,s,46,x=>x!==s&&!!c52ArmOn(x));if(o)return {type:'c52arm',o:c52ArmOn(o),label:'Снять руку',hold:true}}return r}}
{const _di=doInteractS;doInteractS=function(s,c){if(c&&c.type==='c52arm'){s.act={type:'c52arm',o:c.o,t:0,dur:WW52.BONNIE.armRemove};return}return _di.apply(this,arguments)}}
// Chica: pick up / eat her cupcakes (button «Действие»)
{const _fk=findInteractK;findInteractK=function(k){const r=_fk(k);if(!isChica(k)||k.carry||(r&&(r.type==='pick'||r.type==='place')))return r;
 const c=G.c52?c52NearCup(k):null;if(c)return {type:'c52cup',o:c,label:c52CanEat(k)?'Съесть кекс ('+k.c52eat+')':'Подобрать кекс'};return r}}
{const _dk=doInteractK;doInteractK=function(k,c){if(c&&c.type==='c52cup'){if(k.stun>0||k.channel>0)return;c52PickCup(k,c.o,true);return}return _dk.apply(this,arguments)}}
// survivor blindness (Бонни's 3rd): a blind survivor does not see the killer beyond arm's reach (bots too)
{const _kv=killerVisibleTo;killerVisibleTo=function(s,k){if(s&&s.c52blind>0){k=k||nearestKiller(s);if(!k||dist(s,k)>60)return false}return _kv.apply(this,arguments)}}
/* ---------- per frame ---------- */
{const _ug=updateGame;updateGame=function(dt){
 if(!G||G.over||(G.lan&&LAN.role==='client'))return _ug.apply(this,arguments);
 for(const s of G.surv){s.c52hp0=s.hp;s.c52st0=s.state}
 _ug.apply(this,arguments);if(!G||G.over)return;
 try{const E=c52();
  for(const s of G.surv){
   if(s.c52roar>0&&s.state==='normal'&&s.c52st0==='normal'&&s.hp>s.c52hp0)s.hp=s.c52hp0; // anti-heal
   s.c52roar=Math.max(0,(s.c52roar||0)-dt);s.c52blind=Math.max(0,(s.c52blind||0)-dt);s.c52hook=Math.max(0,(s.c52hook||0)-dt);if(s.state!=='downed')s.c52nr=0;
   if(s.c52pull){const p=s.c52pull;if(s.state==='normal'){const st=Math.min(dt,p.t);moveEnt(s,p.vx*st,p.vy*st)}p.t-=dt;if(p.t<=0||s.state!=='normal')s.c52pull=null}}
  for(const g of G.gens)if(g.c52block>0)g.c52block=Math.max(0,g.c52block-dt);
  E.exitBlock=Math.max(0,E.exitBlock-dt);E.dark=Math.max(0,E.dark-dt);if(E.dark<=0)E.darkBy=null;
  for(const k of G.killers)if(isChica(k)&&k.c52play>0)for(const s of G.surv)if(s.state==='normal')s.revealT=Math.max(s.revealT,0.25);
  if(E.cups.length)c52UpdateCups(dt);if(E.arms.length)c52UpdateArms(dt);if(E.hooks.length)c52UpdateHooks(dt);
 }catch(e){console.error('c52',e)}}}
/* ---------- bots ---------- */
function c52Aim(k,t){k.face=Math.atan2(t.y-k.y,t.x-k.x)}
function c52BotChica(k,dt){const C=WW52.CHICA,ai=k.ai;c52ChicaInit(k);const t=ai.state==='chase'&&ai.tgt&&ai.tgt.state==='normal'?ai.tgt:null;const d=t?dist(k,t):1e9;const sm=(G.diff&&G.diff.kReact)||0.8;
 // pick up / eat own cupcakes that are right here
 const near=c52NearCup(k);if(near&&!k.carry){c52PickCup(k,near,true);return false}
 if(t&&!k.carry){
  if((k.powCd3||0)<=0&&!(k.c52play>0)&&Math.random()<dt*0.5*sm)c52Play(k);
  if((k.powCd2||0)<=0&&d>140&&Math.random()<dt*0.8*sm)c52Pizza(k);
  const canThrow=(k.c52play>0&&k.c52xok>0&&k.c52extra>0&&k.c52gap<=0)||(k.c52main&&k.powCd<=0);
  if(canThrow&&d>60&&d<C.cupRange*0.9&&!c52CupOn(t)&&los(k.x,k.y,t.x,t.y)&&clearPath(k.x,k.y,t.x,t.y,8)&&Math.random()<dt*2.5*sm){c52Aim(k,t);c52ThrowCup(k)}
  return false}
 if(k.carry)return false;
 // go get a cupcake back when not chasing (eat it if hungry in «Время играть!»)
 const want=!k.c52main||(k.c52play>0&&c52CanEat(k))||(k.c52extra<C.playCups&&(k.powCd3||0)<8);
 if(want&&(ai.noSeeT||0)>1){const c=nearestBy(c52().cups,k,700,c=>c.by===k&&c.st==='wander');if(c){aiGo(k,c.x,c.y,dt);return true}}
 return false}
function c52BotBonnie(k,dt){const B=WW52.BONNIE,ai=k.ai;c52BonnieInit(k);const t=ai.state==='chase'&&ai.tgt&&ai.tgt.state==='normal'?ai.tgt:null;const d=t?dist(k,t):1e9;const sm=(G.diff&&G.diff.kReact)||0.8;
 if(k.c52grab>0&&!t&&(ai.noSeeT||0)>4)k.c52grab=0;
 if(!t||k.carry)return false;
 if(k.powCd<=0&&d<300&&Math.random()<dt*0.7*sm)c52Roar(k);
 if((k.powCd2||0)<=0&&d>150&&Math.random()<dt*0.5*sm)c52Dark(k);
 if((k.powCd4||0)<=0&&k.c52arm&&!k.c52grab&&d>100&&d<B.armRange*0.85&&!c52ArmOn(t)&&los(k.x,k.y,t.x,t.y)&&clearPath(k.x,k.y,t.x,t.y,8)&&Math.random()<dt*2*sm){c52Aim(k,t);c52ArmThrow(k);return false}
 if(!k.c52grab&&k.c52arm&&d>90&&d<420&&Math.random()<dt*0.6*sm)c52Grab(k);
 return false}
function c52BotFoxy(k,dt){const F=WW52.FOXY,ai=k.ai;c52FoxyInit(k);if(k.c52aim>0||k.c52rec>0){k.wantX=k.wantY=0;const t=ai.tgt;if(k.c52aim>0&&t&&t.state==='normal')c52Aim(k,t);return true}
 const t=ai.state==='chase'&&ai.tgt&&ai.tgt.state==='normal'?ai.tgt:null;const d=t?dist(k,t):1e9;const sm=(G.diff&&G.diff.kReact)||0.8;
 if(!t||k.carry)return false;
 if((k.powCd2||0)<=0&&d>180&&Math.random()<dt*0.8*sm)c52Run(k);
 if((k.powCd3||0)<=0&&d>120&&d<F.hookRange*0.85&&los(k.x,k.y,t.x,t.y)&&clearPath(k.x,k.y,t.x,t.y,8)&&Math.random()<dt*1.5*sm){c52Aim(k,t);c52Hook(k);return false}
 if(k.powCd<=0&&k.atkCd<=0&&d>80&&d<200&&los(k.x,k.y,t.x,t.y)&&clearPath(k.x,k.y,t.x,t.y,12)&&Math.random()<dt*2.5*sm){c52Aim(k,t);if(c52Leap(k))return k.c52aim>0}
 return false}
{const _bk=botKillerV31;botKillerV31=function(k,dt){try{if(isChica(k)&&c52BotChica(k,dt))return true;if(isBonnie(k)&&c52BotBonnie(k,dt))return true;if(isFoxy(k)&&c52BotFoxy(k,dt))return true}catch(e){console.error('c52 bot',e)}return _bk.apply(this,arguments)}}
// survivor bots: take Bonnie's arm off a teammate; never try to raise someone who can't be raised right now
function c52BotSurv(s,dt){if(!G.c52||!G.c52.arms.length||s.state!=='normal')return false;const ai=s.ai;if(!ai)return false;const k=nearestKiller(s);const dk=k?dist(s,k):1e9;
 if(s.act&&s.act.type==='c52arm'){if(dk<200){s.act=null;return false}s.wantX=s.wantY=0;return true}
 if(dk<300||c52ArmOn(s))return false;const o=nearestBy(G.surv,s,300,x=>x!==s&&!!c52ArmOn(x));if(!o)return false;
 if(dist(s,o)<40){doInteractS(s,{type:'c52arm',o:c52ArmOn(o)});s.wantX=s.wantY=0;return true}ai.repairGen=null;aiGo(s,o.x,o.y,dt);return true}
{const _bs=botSurv;botSurv=function(s,dt){try{if(s&&c52BotSurv(s,dt))return}catch(e){console.error('c52 bot',e)}
 const hid=[];if(G.surv.some(o=>o.state==='downed'&&c52NoHeal(o)))for(const o of G.surv)if(o!==s&&o.state==='downed'&&c52NoHeal(o)){o.state='c52down';hid.push(o)}
 try{return _bs.apply(this,arguments)}finally{for(const o of hid)o.state='downed'}}}
/* ---------- buttons / status ---------- */
SVG.c52cup='<svg viewBox="0 0 24 24"><path d="M5 13h14l-2 8H7z" fill="#e8a0c0" stroke="#7a3a5a" stroke-width="1"/><path d="M5 13c0-5 4-8 7-8s7 3 7 8z" fill="#f4e6f0"/><circle cx="12" cy="4" r="2" fill="#e8304a"/><circle cx="9.5" cy="10" r="1" fill="#222"/><circle cx="14.5" cy="10" r="1" fill="#222"/></svg>';
SVG.c52pizza='<svg viewBox="0 0 24 24"><path d="M3 5c6-3 12-3 18 0L12 22z" fill="#f2c24a" stroke="#a8641a" stroke-width="1.4"/><circle cx="9" cy="8" r="1.6" fill="#c83a2a"/><circle cx="14.5" cy="9" r="1.6" fill="#c83a2a"/><circle cx="12" cy="14" r="1.4" fill="#c83a2a"/></svg>';
SVG.c52play='<svg viewBox="0 0 24 24"><circle cx="8" cy="12" r="5" fill="#0a0a0a" stroke="#ffd84a" stroke-width="1.4"/><circle cx="16" cy="12" r="5" fill="#0a0a0a" stroke="#ffd84a" stroke-width="1.4"/><circle cx="8" cy="12" r="1.1" fill="#fff"/><circle cx="16" cy="12" r="1.1" fill="#fff"/></svg>';
SVG.c52roar='<svg viewBox="0 0 24 24"><path d="M4 9l5-1 3-5 3 5 5 1-3 4 1 6-6-3-6 3 1-6z" fill="none" stroke="#b8a0ff" stroke-width="1.6"/><path d="M9 12h6" stroke="#ff4a4a" stroke-width="2"/></svg>';
SVG.c52dark='<svg viewBox="0 0 24 24"><rect x="2" y="4" width="20" height="16" rx="3" fill="#050508" stroke="#ddd" stroke-width="1.2"/><circle cx="9" cy="12" r="1.6" fill="#ff2a2a"/><circle cx="15" cy="12" r="1.6" fill="#ff2a2a"/></svg>';
SVG.c52grab='<svg viewBox="0 0 24 24"><path d="M2 13h11" stroke="#7a7ab8" stroke-width="4" stroke-linecap="round"/><path d="M13 9l5 1 3 3-3 3-5 1z" fill="#8a8ac8"/><path d="M3 8h6M3 18h6" stroke="#ff5a5a" stroke-width="1.5"/></svg>';
SVG.c52arm='<svg viewBox="0 0 24 24"><path d="M4 18L15 7" stroke="#7a7ab8" stroke-width="4" stroke-linecap="round"/><path d="M15 7l3-4 3 3-4 3z" fill="#8a8ac8"/><path d="M4 18l-1 3M4 18l-3 1M4 18l2 3" stroke="#e8c050" stroke-width="1.2"/></svg>';
SVG.c52leap='<svg viewBox="0 0 24 24"><path d="M3 20c4-10 10-14 18-15" stroke="#ff8a5a" stroke-width="2.2" fill="none" stroke-dasharray="3 2"/><path d="M17 2l5 3-4 4z" fill="#ffd040"/></svg>';
SVG.c52run='<svg viewBox="0 0 24 24"><path d="M14 3a2 2 0 1 1 0 4 2 2 0 0 1 0-4zM9 21l3-7-3-3 4-4 3 4h4M12 14l4 3v4" stroke="#ff8a5a" stroke-width="2" fill="none"/><path d="M1 10h5M2 14h4" stroke="#ffd040" stroke-width="1.5"/></svg>';
SVG.c52hook='<svg viewBox="0 0 24 24"><path d="M12 2v10a5 5 0 1 1-6-5" stroke="#d8dce4" stroke-width="2.4" fill="none" stroke-linecap="round"/><path d="M6 7l-3 0 2-3z" fill="#d8dce4"/></svg>';
function c52Btn(){let el=$('b7');if(el)return el;const h=$('b6');if(!h||!h.parentNode)return null;el=document.createElement('div');el.id='b7';el.className='abtn hidden';el.innerHTML='<div class="cd"></div><svg></svg><span></span><div class="cn hidden"></div>';h.parentNode.insertBefore(el,h.nextSibling);
 const ptrs=new Set();const down=e=>{e.preventDefault();AU.init();ptrs.add(e.pointerId);try{el.setPointerCapture(e.pointerId)}catch(x){}const n=BTN_NAME.b7;if(!n)return;IN.btn[n]=true;IN.pressed[n]=true;el.classList.add('down')};
 const up=e=>{ptrs.delete(e.pointerId);if(ptrs.size)return;const n=BTN_NAME.b7;if(n)IN.btn[n]=false;el.classList.remove('down')};
 el.addEventListener('pointerdown',down);el.addEventListener('pointerup',up);el.addEventListener('pointercancel',up);el.addEventListener('lostpointercapture',up);return el}
try{c52Btn();KEYMAP.k.KeyG='pow4'}catch(e){}
{const _sb=setupButtons;setupButtons=function(role){_sb(role);try{const b7=c52Btn();if(b7){b7.classList.add('hidden');delete BTN_NAME.b7}const ch=G&&G.you?G.you.ch:null;if(!ch||role!=='k'||!isC52(G.you))return;
 const setB=(id,name,ic,label)=>{const el=$(id);if(!el)return;BTN_NAME[id]=name;el.querySelector('svg').outerHTML=SVG[ic];el.querySelector('span').textContent=label;el.dataset.def=label;el.classList.remove('hidden')};
 if(ch.id==='chica'){setB('b3','pow','c52cup',ch.pow.name);setB('b5','pow2','c52pizza',ch.pow2.name);setB('b6','pow3','c52play',ch.pow3.name)}
 if(ch.id==='bonnie'){setB('b3','pow','c52roar',ch.pow.name);setB('b5','pow2','c52dark','Мой мир');setB('b6','pow3','c52grab','Забрать зрение');setB('b7','pow4','c52arm',ch.pow4.name)}
 if(ch.id==='foxy'){setB('b3','pow','c52leap',ch.pow.name);setB('b5','pow2','c52run',ch.pow2.name);setB('b6','pow3','c52hook',ch.pow3.name)}}catch(e){console.error(e)}}}
{const _ub=updateButtons;updateButtons=function(){_ub();if(!G||!G.you||G.role!=='k'||!isC52(G.you))return;const Y=G.you;
 const set=(id,label,cd,off,hot,count)=>{const el=$(id);if(!el)return;const sp=el.querySelector('span');if(sp.textContent!==label)sp.textContent=label;el.querySelector('.cd').style.setProperty('--cd',clamp(cd,0,1).toFixed(3));el.classList.toggle('off',!!off);el.classList.toggle('hot',!!hot);const cn=el.querySelector('.cn');if(cn){if(count){cn.classList.remove('hidden');cn.textContent=count}else cn.classList.add('hidden')}};
 if(isChica(Y)){const C=WW52.CHICA;const x=Y.c52play>0&&Y.c52xok>0&&Y.c52extra>0;const can=x?Y.c52gap<=0:(Y.c52main&&Y.powCd<=0);
  set('b3',x?'Кекс ×'+Y.c52extra:Y.c52main?'Кекс':'Подбери кекса',x?0:Y.powCd/C.cupCd,!can||!!Y.carry,can&&!Y.carry,x?String(Y.c52extra):'');
  set('b5',Y.c52pizza>0?'Пицца '+Math.ceil(Y.c52pizza):'Пицца!',(Y.powCd2||0)/C.pizzaCd,(Y.powCd2||0)>0,!((Y.powCd2||0)>0));
  set('b6',Y.c52play>0?'Играть '+Math.ceil(Y.c52play):'Время играть!',(Y.powCd3||0)/C.playCd,(Y.powCd3||0)>0||Y.c52play>0,!((Y.powCd3||0)>0)&&!(Y.c52play>0),Math.min(Y.c52hunger||0,C.hungerNeed)?'🍰'+Math.min(Y.c52hunger||0,C.hungerNeed):'')}
 if(isBonnie(Y)){const B=WW52.BONNIE;set('b3','Рев',Y.powCd/B.roarCd,Y.powCd>0,Y.powCd<=0);
  set('b5',Y.c52dark>0?'Мой мир '+Math.ceil(Y.c52dark):'Мой мир',(Y.powCd2||0)/B.darkCd,(Y.powCd2||0)>0,!((Y.powCd2||0)>0));
  set('b6',Y.c52grab>0?'Отменить +'+Math.round(Math.min(B.grabMax,Math.floor(Y.c52grab)*B.grabRamp)*100)+'%':Y.c52arm?'Забрать зрение':'Нет руки '+Math.ceil(Y.c52armless),0,!Y.c52arm&&!(Y.c52grab>0)||!!Y.carry,Y.c52grab>0);
  set('b7',Y.c52arm?'Запчасть':'Рука '+Math.ceil(Y.c52armless),(Y.powCd4||0)/B.armCd,(Y.powCd4||0)>0||!Y.c52arm||Y.c52grab>0||!!Y.carry,!((Y.powCd4||0)>0)&&!!Y.c52arm&&!(Y.c52grab>0)&&!Y.carry)}
 if(isFoxy(Y)){const F=WW52.FOXY;set('b3',Y.c52aim>0?'Целюсь…':Y.c52rec>0?'Прихожу в себя':'Прыжок',Y.powCd/F.leapCd,Y.powCd>0||Y.c52rec>0||!!Y.carry,Y.powCd<=0&&!Y.carry&&!(Y.c52rec>0));
  set('b5',Y.c52run>0?'Бег '+Math.ceil(Y.c52run):'Бег',(Y.powCd2||0)/F.runCd,(Y.powCd2||0)>0,!((Y.powCd2||0)>0));
  set('b6','Крюк',(Y.powCd3||0)/F.hookCd,(Y.powCd3||0)>0||!!Y.carry,!((Y.powCd3||0)>0)&&!Y.carry)}}}
{const _ks=v31KillerStatus;v31KillerStatus=function(Y){const cd=v=>v>0?Math.ceil(v)+' с':'готов';
 if(isChica(Y)){const C=WW52.CHICA;const E=G.c52||{cups:[]};const on=E.cups.filter(c=>c.by===Y).length;const p=['Кексы на карте: '+on+'/'+C.maxCups,'Голод '+Math.min(Y.c52hunger||0,C.hungerNeed)+'/'+C.hungerNeed];
  if(Y.c52play>0)p.push('Время играть! '+Math.ceil(Y.c52play)+' с'+(c52CanEat(Y)?' · можно съесть '+Y.c52eat:''));if(E.exitBlock>0)p.push('выход заблокирован '+Math.ceil(E.exitBlock)+' с');return p.join(' · ')}
 if(isBonnie(Y)){const p=['Рев: '+cd(Y.powCd),'Мой мир: '+cd(Y.powCd2||0),'Запчасть: '+(Y.c52arm?cd(Y.powCd4||0):'рука вернётся через '+Math.ceil(Y.c52armless)+' с')];if(Y.c52grab>0)p.unshift('Рука вперёд +'+Math.round(Math.min(WW52.BONNIE.grabMax,Math.floor(Y.c52grab)*WW52.BONNIE.grabRamp)*100)+'%');return p.join(' · ')}
 if(isFoxy(Y))return 'BETA · Прыжок: '+cd(Y.powCd)+' · Бег: '+(Y.c52run>0?Math.ceil(Y.c52run)+' с':cd(Y.powCd2||0))+' · Крюк: '+cd(Y.powCd3||0);
 return _ks(Y)}}
