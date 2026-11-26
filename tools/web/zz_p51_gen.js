/* ===== Patch 5.1: generator rework (Максим, 18.11): any killer can break a generator; repairing fills the bar (hold «Чинить»),
   and at a random moment a mini-game pops up: success = +5 % repair, fail = the generator blows (the old fail: loud bang,
   sparks, shake, −3 %, never below a finished half). Bots get the same rule with a skill roll. New detailed generator art. ===== */
function wwGenStepStart(g){return Math.floor(g.prog/0.5+1e-6)*0.5}
function wwGenNextMg(g){const C=WW51.GEN;g.wwNextMg=Math.min(0.995,g.prog+C.mgMin+Math.random()*(C.mgMax-C.mgMin))}
function wwRepRate(s){return 1/70*s.ch.rep*G.diff.sRep} // the bots' existing repair speed (g_ai.js), now for players too
function wwGenBlow(g,who,loud){ // the existing fail result + a bigger visual
 makeNoise(g.x,g.y,loud||620,'fail',who);AU.zap&&AU.zap();AU.spark&&AU.spark();
 G.fx.push({type:'spark',x:g.x,y:g.y,t:0});G.fx.push({type:'spark',x:g.x+6,y:g.y-4,t:0.15});G.fx.push({type:'puff',x:g.x,y:g.y-6,t:0});G.fx.push({type:'ring',x:g.x,y:g.y,t:0,col:'#ff7a2a',r:60});
 g.prog=Math.max(wwGenStepStart(g),g.prog-0.03);g.wwSmokeT=G.t+WW51.GEN.smoke;
 if(who===G.you){G.shake=Math.max(G.shake||0,0.45);vib(140)}else if(dist(G.you,g)<260)G.shake=Math.max(G.shake||0,0.2);
}
function wwGenWin(g,who){genAddProgress(g,WW51.GEN.mgBonus,who);AU.chime&&who===G.you&&AU.click();G.fx.push({type:'ring',x:g.x,y:g.y,t:0,col:'#9fffa0',r:40})}
/* ---- players: hold to repair ---- */
{const _di=doInteractS;doInteractS=function(s,c){
 if(c&&c.type==='gen'&&!s.ch.noRepair&&!s.bot){if(c.o.done||G.power)return;s.act={type:'wwrep',o:c.o,t:0,dur:1e9};s.repairing=c.o;if(s.noiseT>1)s.noiseT=1;if(c.o.wwNextMg===undefined)wwGenNextMg(c.o);return}
 return _di.apply(this,arguments)}}
{const _ua=updateAct;updateAct=function(s,dt){const a=s.act;
 if(a&&a.type==='wwrep'){const g=a.o;
  if(g.done||G.power||s.state!=='normal'||dist(s,g)>64){s.act=null;s.repairing=null;return}
  a.t+=dt;g.rep++;s.face=Math.atan2(g.y-s.y,g.x-s.x);s.repairing=g;
  genAddProgress(g,dt*wwRepRate(s),s);
  if(!g.done&&g.wwNextMg!==undefined&&g.prog>=g.wwNextMg){wwGenNextMg(g);s.act=null;s.repairing=null;
   if(s===G.you&&!(G.lan&&LAN.role==='client'))openMinigame(g.mgNext,g),MG&&(MG.ww51=true);
   else if(s.netHuman){s.wwMgReq={gi:G.gens.indexOf(g),type:g.mgNext,id:(s.wwMgReq?s.wwMgReq.id:0)+1}}
   else wwBotMgRoll(s,g)}
  return}
 return _ua.apply(this,arguments)}}
{const _cm=closeMinigame;closeMinigame=function(reason){
 if(MG&&MG.ww51&&!(G&&G.lan&&LAN.role==='client')){const g=MG.gen,type=MG.type;MG=null;mgEl.classList.add('hidden');mgEl.classList.remove('warn');if(G&&G.you)G.you.repairing=null;
  if(!G||!g||g.done)return;
  g.mgNext=pick(['wires','arcade','mbox'].filter(x=>x!==type));
  if(reason==='success'){G.mgCount[type]=(G.mgCount[type]||0)+1;wwGenWin(g,G.you);toast('Получилось! +5 % к ремонту. Держи «Чинить», чтобы продолжить',1800)}
  else if(reason==='fail'){wwGenBlow(g,G.you,620);toast('Сбой! Генератор рванул — громкий шум мог привлечь аниматроника…',2200)}
  else toast('Мини-игра пропущена. Держи «Чинить», чтобы продолжить',1500);
  return}
 if(MG&&MG.ww51&&G&&G.lan&&LAN.role==='client'){const g=MG.gen,type=MG.type;MG=null;mgEl.classList.add('hidden');mgEl.classList.remove('warn');if(G.you)G.you.repairing=null;
  lanSend({k:'mg',type,gi:g?G.gens.indexOf(g):-1,res:reason==='success'?'success':reason==='fail'?'fail':'cancel',p:0,ww51:1});
  if(reason==='success')toast('Получилось! +5 % к ремонту',1500);else if(reason==='fail'){toast('Сбой! Генератор рванул…',2000);G.shake=0.45;vib(140)}
  return}
 return _cm.apply(this,arguments)}}
/* LAN: the host asks the client to play the mini-game (via the synced survivor field wwMgReq); the client never edits gens */
{const _hm=lanHostMg;lanHostMg=function(P,m){if(m&&m.ww51){if(!LAN.inMatch||!G||G.over)return;const e=G.surv.find(s=>s.netHuman===P.id);if(!e)return;const g=G.gens[m.gi|0];
  if(!g||g.done||G.power||e.state!=='normal'||dist(e,g)>90)return;const now=Date.now();if(now-(P.mgT||0)<1200)return;P.mgT=now;
  g.mgNext=pick(['wires','arcade','mbox'].filter(x=>x!==m.type));if(m.res==='success')wwGenWin(g,e);else if(m.res==='fail')wwGenBlow(g,e,620);return}
 return _hm.apply(this,arguments)}}
function wwClientMgCheck(){try{if(!(G&&G.lan&&LAN.role==='client'))return;const y=G.you;if(!y||!y.wwMgReq||MG)return;const r=y.wwMgReq;if(r.id===G.wwMgSeen)return;G.wwMgSeen=r.id;const g=G.gens[r.gi];if(g&&!g.done){openMinigame(r.type,g);if(MG)MG.ww51=true}}catch(e){}}
/* ---- bots: the mini-game moment is a skill roll; replaces the old random repair fail ---- */
function wwBotGenTick(s,g){if(g.wwNextMg===undefined)wwGenNextMg(g);if(!g.done&&g.prog>=g.wwNextMg){wwGenNextMg(g);wwBotMgRoll(s,g)}}
function wwBotMgRoll(s,g){const C=WW51.GEN;g.mgNext=pick(['wires','arcade','mbox'].filter(x=>x!==g.mgNext));
 if(Math.random()<C.botWin0+C.botWin1*G.diff.sSmart)wwGenWin(g,s);else wwGenBlow(g,s,560)}
/* ---- killers break generators ---- */
function wwCanBreak(g){return !g.done&&!G.power&&g.prog>=WW51.GEN.breakMin&&G.t>=(g.wwBrokeT||-99)+WW51.GEN.breakCd}
function wwBreakGen(k,g){if(!wwCanBreak(g)||k.atkCd>0)return false;const C=WW51.GEN;
 g.prog=Math.max(wwGenStepStart(g),g.prog-C.breakLoss);g.wwBrokeT=G.t;g.wwSmokeT=G.t+C.smoke;k.atkCd=C.breakLock;k.swing=0.3;k.face=Math.atan2(g.y-k.y,g.x-k.x);
 AU.bang&&AU.bang(vAt(g.x,g.y,600));AU.spark&&AU.spark();G.fx.push({type:'spark',x:g.x,y:g.y,t:0});G.fx.push({type:'dust',x:g.x,y:g.y,t:0});
 for(const s of G.surv){if(s.act&&s.act.type==='wwrep'&&s.act.o===g){s.act=null;s.repairing=null}}
 if(MG&&MG.gen===g)closeMinigame('cancel');
 if(G.you&&G.you.kind==='s'&&dist(G.you,g)<300)msg(kName(k)+' ломает генератор!','#ff9a6a');
 if(k===G.you)toast('Генератор сломан: −'+Math.round(C.breakLoss*100)+' %',1300);
 return true}
{const _fk=findInteractK;findInteractK=function(k){const r=_fk(k);if(r&&r.type!=='door')return r;if(k.carry)return r;
 const g=nearestBy(G.gens,k,50,wwCanBreak);if(g)return {type:'genbreak',o:g,label:'Сломать'};return r}}
{const _dk=doInteractK;doInteractK=function(k,c){if(c&&c.type==='genbreak'){if(k.stun>0||k.channel>0)return;wwBreakGen(k,c.o);return}return _dk.apply(this,arguments)}}
{const _bk=botKiller;botKiller=function(k,dt){
 if(k&&k.bot&&G&&!k.carry&&k.stun<=0&&!(k.channel>0)&&k.ai&&k.ai.state!=='chase'&&k.atkCd<=0){const g=nearestBy(G.gens,k,52,wwCanBreak);
  if(g&&g.prog>=WW51.GEN.botBreakMin&&!G.surv.some(s=>s.state==='normal'&&killerSees(k,s))&&Math.random()<dt*WW51.GEN.botBreakRate){if(wwBreakGen(k,g)){k.wantX=k.wantY=0;return}}}
 return _bk.apply(this,arguments)}}
