/* ===== Patch 5.1: Season 4 «Глубина» hold (Максим t754–t755)
   S4 was 30 days from 19 Oct 2026 and auto-rolled on 18 Nov into a fake
   «Сезон 5 · Летний парк» (SEASON_NAMES fallback, no real pass).
   Fix: S4 stays the current season for 7 more days from the first launch
   of this version (S.storeStart / S.festShopStart in the save). After that
   S4 ends and we show «новый сезон скоро» — no auto-rollover, no invented
   S5 rewards. Hook: set WW51.S5 = {start,name,days,free,gold} when the
   next pass is actually designed. Fake-S5 pass progress is merged into S4
   without dropping XP/gold/claims or granting coins twice. */
(function(){
const S4_IDX=3, S4_HOLD_MS=7*86400000;

function sNow(){return (typeof wwNow==='function')?wwNow():Date.now()}
function storeEnsure(){
 if(typeof S==='undefined'||!S)return 0;
 let v=+S.storeStart||+S.festShopStart||0;
 if(!(v>0)){
  try{const raw=window.__ZK_RAW;if(raw)v=+raw.storeStart||+raw.festShopStart||0}catch(e){}
 }
 if(!(v>0))v=sNow();
 let ch=false;
 if(S.storeStart!==v){S.storeStart=v;ch=true}
 if(!(+S.festShopStart>0)){S.festShopStart=v;ch=true}
 if(ch)try{save()}catch(e){}
 return v;
}
function s4HoldEnd(){return storeEnsure()+S4_HOLD_MS}
function s4HoldOpen(){return sNow()<s4HoldEnd()}
function s5Ready(n){return !!(typeof WW51!=='undefined'&&WW51.S5&&WW51.S5.start&&(n||sNow())>=WW51.S5.start)}

{const _si=seasonIdx;seasonIdx=function(now){
 const n=now||sNow();
 if(n<S4_START)return _si(n);
 if(s5Ready(n)){
  const st=WW51.S5.start,days=(WW51.S5.days||PASS_DAYS)*86400000;
  return 4+Math.floor((n-st)/days);
 }
 return S4_IDX;
}}
{const _se=seasonEnd;seasonEnd=function(i){
 if(i===S4_IDX)return s4HoldEnd();
 if(i>S4_IDX&&typeof WW51!=='undefined'&&WW51.S5&&WW51.S5.start){
  const days=(WW51.S5.days||PASS_DAYS)*86400000;
  return WW51.S5.start+(i-3)*days;
 }
 return _se(i);
}}
{const _sn=seasonName;seasonName=function(i){
 if(i===S4_IDX)return 'Глубина';
 if(i>S4_IDX&&typeof WW51!=='undefined'&&WW51.S5&&WW51.S5.name&&i===4)return WW51.S5.name;
 return _sn(i);
}}
{const _so=seasonInfo;seasonInfo=function(){
 const i=seasonIdx();
 if(i===S4_IDX&&!s5Ready()){
  const end=s4HoldEnd(),ms=Math.max(0,end-sNow());
  if(ms>0)return {i,end,ms,name:'Сезон 4 · «Глубина»',daysLeft:Math.ceil(ms/86400000),active:true};
  return {i,end,ms:0,name:'Сезон 4 · «Глубина»',daysLeft:0,active:false,soon:'новый сезон скоро'};
 }
 return _so();
}}

function s4Union(a,b){return Array.from(new Set([].concat(a||[],b||[])))}
function s4GrantUnique(r){
 if(!r||typeof grant!=='function')return;
 const g={};
 for(const k of Object.keys(r)){
  if(k==='c')continue;
  const one={};one[k]=r[k];
  try{if(typeof hasReward==='function'&&hasReward(one))continue}catch(e){}
  g[k]=r[k];
 }
 if(Object.keys(g).length)try{grant(g)}catch(e){}
}
function s4Migrate(){
 if(typeof S==='undefined'||!S||!S.pass)return;
 storeEnsure();
 const cur=S.pass,hist=S.passHist||{};
 const fake=(cur.season>=4)?cur:(isObj(hist[4])?hist[4]:null);
 const oldS4=(cur.season===3)?cur:(isObj(hist[3])?hist[3]:null);
 if(cur.season===3&&!fake){
  if(!S.s4HoldMig){S.s4HoldMig=1;try{save()}catch(e){}}
  return;
 }
 if(!fake&&cur.season<3)return;
 if(!fake)return;
 const a=oldS4||{season:3,xp:0,gold:false,cf:[],cg:[]};
 const b=fake;
 const merged={season:3,xp:Math.max(a.xp|0,b.xp|0),gold:!!(a.gold||b.gold),cf:s4Union(a.cf,b.cf),cg:s4Union(a.cg,b.cg)};
 if(cur.season>=4){if(!S.passHist)S.passHist={};S.passHist[cur.season]=cur}
 S.pass=merged;
 const tier=Math.min(PASS_TIERS,Math.floor(merged.xp/PASS_XP));
 for(let t=1;t<=tier;t++){
  if(merged.cf.includes(t)&&typeof S4_FREE!=='undefined')s4GrantUnique(S4_FREE[t]);
  if(merged.gold&&merged.cg.includes(t)&&typeof S4_GOLD!=='undefined')s4GrantUnique(S4_GOLD[t]);
 }
 S.s4HoldMig=1;
 try{save()}catch(e){}
}

{const _cs=checkSeason;checkSeason=function(){
 try{s4Migrate()}catch(e){}
 const r=_cs.apply(this,arguments);
 try{
  if(seasonIdx()===S4_IDX&&S.pass&&S.pass.season!==S4_IDX)s4Migrate();
 }catch(e){}
 return r;
}}

{const _xp=addPassXP;addPassXP=function(x){
 if(!s4HoldOpen()&&!s5Ready())return 0;
 return _xp.apply(this,arguments);
}}
{const _bl=wwBuyLevel;wwBuyLevel=function(){
 if(!s4HoldOpen()&&!s5Ready()){try{toast('Сезон 4 завершён · новый сезон скоро')}catch(e){}return false}
 return _bl.apply(this,arguments);
}}

{const _rp=renderPass;renderPass=function(scroll){
 const r=_rp.apply(this,arguments);
 try{
  const si=seasonInfo();const ps=$('passSeason');
  if(ps&&si&&si.i===S4_IDX){
   document.querySelectorAll('#pass .quest').forEach(q=>{
    q.innerHTML=q.innerHTML.replace('Сезон длится 30 дней', si.active?('Сезон 4 длится '+si.daysLeft+' дн. с первого запуска этой версии'):'Сезон 4 завершён, новый сезон скоро');
   });
  }
  if(ps&&si&&si.soon){
   ps.innerHTML=esc(si.name)+' завершён · <span style="color:#9fc8d8">'+esc(si.soon)+'</span>';
   const lv=$('passBuyLvl');if(lv){lv.disabled=true;lv.classList.add('dis')}
   document.querySelectorAll('#pass .btn.gold').forEach(b=>{b.disabled=true;b.classList.add('dis')});
  }
 }catch(e){}
 return r;
}}

{const _ls=loadSave;loadSave=function(){const r=_ls.apply(this,arguments);try{storeEnsure();s4Migrate();checkSeason()}catch(e){}return r}}
if(typeof S!=='undefined'&&S)try{storeEnsure();s4Migrate()}catch(e){}

window.WWSeason={idx:S4_IDX,holdMs:S4_HOLD_MS,ensure:storeEnsure,holdEnd:s4HoldEnd,holdOpen:s4HoldOpen,migrate:s4Migrate,s5Ready:s5Ready};
})();
