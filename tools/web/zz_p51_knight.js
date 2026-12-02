/* ===== Patch 5.1 «Рыцарь» (item 4): abilities, flags, bot play, King tasks on «Замок», roses (a new limited currency: the game had none;
   it is stored like Жемчуг in its own save field S.v51), shop for roses in the Knight's card. Every number is in WW51.KNIGHT. ===== */
const isKnight=k=>!!(k&&k.kind==='k'&&k.ch&&k.ch.id==='knight');
const K51_FLAGS=[{id:'speed',name:'Флаг скорости',col:'#ffd24a',cloth:'#c8142a'},{id:'hit',name:'Флаг ударов',col:'#ff9a3a',cloth:'#c86814'},{id:'cd',name:'Флаг перезарядки',col:'#b89aff',cloth:'#5a2aa0'}];
const K51_FLAG_SHORT={speed:'скорость',hit:'удары',cd:'перезарядка'};
function k51SurvsIn(f){let n=0;if(!G)return 0;for(const s of G.surv)if(s.state==='normal'&&dxy(s.x,s.y,f.x,f.y)<k51FlagR())n++;return n}
function k51(){if(!G.k51)G.k51={flags:[],lock:{},blood:[],tasks:[],init:false,lit:[],princess:null};return G.k51}
function k51FlagR(){return WW51.KNIGHT.flagR*32}
function k51InFlag(x,y,type){if(!G||!G.k51)return null;for(const f of G.k51.flags)if(f.type===type&&dxy(x,y,f.x,f.y)<k51FlagR())return f;return null}
/* ---------- save: roses ---------- */
(function(){let raw=null;try{raw=rawSave()}catch(e){}S.v51=raw&&isObj(raw.v51)?raw.v51:{}})();
function V51(){if(!S.v51||!isObj(S.v51))S.v51={};const V=S.v51;V.roses=typeof V.roses==='number'&&isFinite(V.roses)&&V.roses>0?Math.floor(Math.min(V.roses,1e6)):0;
 if(!Array.isArray(V.acc))V.acc=[];if(!Array.isArray(V.wear))V.wear=[];V.acc=V.acc.filter(a=>typeof a==='string');V.wear=V.wear.filter(a=>V.acc.includes(a));return V}
function k51AddRoses(n,why){if(!(n>0))return;const V=V51();V.roses=Math.min(1e6,V.roses+Math.floor(n));save();try{toast('🌹 +'+n+' роз'+(why?' · '+why:''),1600)}catch(e){}}
/* ---------- «Голову с плеч!»: dash (the existing lunge movement) + a vertical slash ---------- */
function k51Dash(k){if(k.carry||k.lunge>0||k.k51plant||k.atkCd>0)return false;k.lunge=WW51.KNIGHT.dashT;k.k51dash=WW51.KNIGHT.dashT;k.k51slash=0;k.k51dashHit=false;
 try{AU.whoosh();AU.tone(110,0.25,'sawtooth',0.12*Math.max(0.3,vAt(k.x,k.y,600)),{slide:60})}catch(e){}if(k===G.you)toast('Голову с плеч!',700);return true}
{const _vp=v31Power;v31Power=function(k){if(isKnight(k))return k51Dash(k);return _vp.apply(this,arguments)}}
/* ---------- «Взгляд силы»: rage ---------- */
{const _p2=killerPower2;killerPower2=function(k){if(isKnight(k)){if((k.powCd2||0)>0||k.stun>0||k.gone||k.k51plant)return false;k.k51rage=WW51.KNIGHT.rageT;k.powCd2=WW51.KNIGHT.rageCd;
  try{AU.tone(70,0.7,'sawtooth',0.16*Math.max(0.3,vAt(k.x,k.y,700)),{slide:140});k51RageJingle(Math.max(0.3,vAt(k.x,k.y,700)))}catch(e){}G.fx.push({type:'ring',x:k.x,y:k.y,t:0,col:'#ff3a2a',r:60});
  msg(kName(k)+': «Взгляд силы»!','#ff6a5a');if(k===G.you)toast('Ярость: 20 с',900);return true}return _p2.apply(this,arguments)}}
/* ---------- «Моё!»: flags ---------- */
function k51NextFlag(){const E=k51();for(const f of K51_FLAGS){if(E.flags.some(x=>x.type===f.id))continue;if((E.lock[f.id]||0)>0)continue;return f}return null}
{const _p3=killerPower3;killerPower3=function(k){if(isKnight(k)){if((k.powCd3||0)>0||k.stun>0||k.gone||k.carry||k.k51plant||k.lunge>0)return false;const E=k51();
  if(E.flags.length>=WW51.KNIGHT.flagMax){if(k===G.you)toast('Флагов уже '+E.flags.length,900);return false}
  const f=k51NextFlag();if(!f){if(k===G.you)toast(E.flags.length?'Все типы флагов уже стоят или сломаны недавно':'Флаги недоступны',1100);return false}
  k.k51plant={t:0,type:f.id};k.wantX=k.wantY=0;if(k===G.you)toast('Втыкаю: '+f.name,900);return true}return _p3.apply(this,arguments)}}
function k51PlantDone(k){const p=k.k51plant;k.k51plant=null;const E=k51();if(E.flags.some(x=>x.type===p.type)||E.flags.length>=WW51.KNIGHT.flagMax)return;
 const fl={x:k.x+Math.cos(k.face)*16,y:k.y+Math.sin(k.face)*16,type:p.type,by:k,t:0,brk:0};E.flags.push(fl);k.powCd3=WW51.KNIGHT.flagCd;
 try{AU.tone(200,0.18,'square',0.12*Math.max(0.3,vAt(k.x,k.y,600)))}catch(e){}G.fx.push({type:'ring',x:fl.x,y:fl.y,t:0,col:K51_FLAGS.find(f=>f.id===p.type).col,r:k51FlagR()});
 msg(kName(k)+': «Моё!» — '+K51_FLAGS.find(f=>f.id===p.type).name,'#ffd27a')}
function k51BreakFlag(fl,s){const E=k51();const i=E.flags.indexOf(fl);if(i<0)return;E.flags.splice(i,1);E.lock[fl.type]=WW51.KNIGHT.flagLock;
 G.fx.push({type:'puff',x:fl.x,y:fl.y,t:0});try{AU.click()}catch(e){}msg(s.ch.name+' '+gw(s,'сломал','сломала')+' '+K51_FLAGS.find(f=>f.id===fl.type).name.toLowerCase()+'!','#7fe0ff')}
// knight movement / attacks while planting, in rage, in his speed flag
{const _ks=killerSpeed;killerSpeed=function(k){const v=_ks(k);if(!isKnight(k)||v<=0)return v;if(k.k51plant)return 0;if(k.lunge>0||k.charge>0)return v;
 let m=1;if(k.k51rage>0)m*=1+WW51.KNIGHT.rageSpd;const f=k51InFlag(k.x,k.y,'speed');if(f)m*=1+WW51.KNIGHT.flagSpd+WW51.KNIGHT.flagSpdEach*k51SurvsIn(f);return v*m}}
{const _ka=killerAttack;killerAttack=function(k){if(isKnight(k)&&k.k51plant)return false;return _ka.apply(this,arguments)}}
{const _kl=killerLunge;killerLunge=function(k){if(isKnight(k)&&k.k51plant)return false;return _kl.apply(this,arguments)}}
{const _uk=updateKiller;updateKiller=function(k,dt){if(!isKnight(k))return _uk.apply(this,arguments);
 const a0=k.atkCd,w0=k.wipe;const pa=k.k51pa,pw=k.k51pw;
 if(k.k51plant){if(k.stun>0||k.gone||k.carry){k.k51plant=null}else{k.k51plant.t+=dt;k.wantX=k.wantY=0;if(k.k51plant.t>=WW51.KNIGHT.flagPlant)k51PlantDone(k)}}
 if(k.k51rage>0)k.k51rage=Math.max(0,k.k51rage-dt);if(k.k51slash>0)k.k51slash=Math.max(0,k.k51slash-dt);
 _uk.apply(this,arguments);
 if(k.k51dash>0){k.k51dash-=dt;if(k.lunge<=0){k.k51dash=0;k.k51slash=0.35;try{AU.tone(160,0.12,'square',0.1*Math.max(0.3,vAt(k.x,k.y,600)),{slide:40})}catch(e){}}}
 // a fresh attack recovery this frame is shortened by rage and/or the hit flag
 let cut=1;if(k.k51rage>0)cut*=1-WW51.KNIGHT.rageAtk;if(k51InFlag(k.x,k.y,'hit'))cut*=1-(G.power||G.gensDone>=G.gensNeed?WW51.KNIGHT.flagHitOpen:WW51.KNIGHT.flagHit);
 if(cut<1){if(pa!==undefined&&k.atkCd>pa-dt+0.02)k.atkCd*=cut;if(pw!==undefined&&k.wipe>pw-dt+0.02)k.wipe*=cut}
 if(k51InFlag(k.x,k.y,'cd')){const b=WW51.KNIGHT.flagCdBoost;if(k.powCd>0)k.powCd=Math.max(0,k.powCd-dt*b);if((k.powCd2||0)>0)k.powCd2=Math.max(0,k.powCd2-dt*b);if((k.powCd3||0)>0)k.powCd3=Math.max(0,k.powCd3-dt*b)}
 k.k51pa=k.atkCd;k.k51pw=k.wipe}}
// first flag: stamina is taken, so it does not regenerate inside the radius
{const _us=updateSurv;updateSurv=function(s,dt){const st0=s.stamina;_us.apply(this,arguments);
 if(G&&G.k51&&s.state==='normal'&&k51InFlag(s.x,s.y,'speed')&&s.stamina>st0)s.stamina=st0}}
// survivors break a flag (hold 6 s)
{const _fi=findInteractS;findInteractS=function(s){const r=_fi(s);if(r&&(r.type==='revive'||r.type==='rescue'||r.type==='unweb'||r.type==='gate'))return r;
 if(s.state==='normal'&&G.k51&&G.k51.flags.length){const f=nearestBy(G.k51.flags,s,46);if(f)return {type:'k51flag',o:f,label:'Сломать флаг',hold:true}}
 const t=k51TaskInteract(s);if(t)return t;return r}}
{const _di=doInteractS;doInteractS=function(s,c){if(c&&c.type==='k51flag'){s.act={type:'k51flag',o:c.o,t:0,dur:WW51.KNIGHT.flagBreak};return}
 if(c&&c.type&&c.type.indexOf('k51t')===0){k51TaskDo(s,c);return}return _di.apply(this,arguments)}}
{const _ua=updateAct;updateAct=function(s,dt){const a=s.act;
 if(a&&a.type==='k51flag'){const f=a.o;if(!G.k51||G.k51.flags.indexOf(f)<0||s.state!=='normal'||dist(s,f)>64){s.act=null;if(f)f.brk=0;return}a.t+=dt;f.brk=a.t/a.dur;if(a.t>=a.dur){s.act=null;k51BreakFlag(f,s)}return}
 if(a&&a.type==='k51hold'){if(s.state!=='normal'||dist(s,a.at)>60){s.act=null;return}a.t+=dt;if(a.t>=a.dur){s.act=null;k51TaskHoldDone(s,a)}return}
 return _ua.apply(this,arguments)}}
/* ---------- bots ---------- */
function k51BotKnight(k,dt){const ai=k.ai;if(k.k51plant){k.wantX=k.wantY=0;return true}if(k.stun>0||k.gone)return false;const KN=WW51.KNIGHT,D=G.diff||{};
 const t=ai.state==='chase'&&ai.tgt&&ai.tgt.state==='normal'?ai.tgt:null;const d=t?dist(k,t):1e9;const sm=D.kReact||0.8;
 if(t&&!k.carry&&(k.powCd2||0)<=0&&(d>170||G.surv.filter(s=>s.state==='normal'&&killerSees(k,s)).length>=2)&&Math.random()<dt*1.2*sm){killerPower2(k)}
 if(t&&!k.carry&&k.powCd<=0&&k.atkCd<=0&&d>KN.botDashMin&&d<KN.botDashMax&&los(k.x,k.y,t.x,t.y)&&clearPath(k.x,k.y,t.x,t.y,10)){const a=Math.atan2(t.y-k.y,t.x-k.x);
  if(Math.abs(angDiff(k.face,a))<0.35&&Math.random()<dt*3*sm){if(killerPower(k))return false}}
 if(!t&&!k.carry&&(k.powCd3||0)<=0&&(ai.noSeeT||0)>1.5&&Math.random()<dt*0.8){const E=k51();const g=G.gens.find(g=>!g.done&&g.prog>0.2&&dist(k,g)<170&&!E.flags.some(f=>dxy(f.x,f.y,g.x,g.y)<k51FlagR()*0.7));
  if(g&&killerPower3(k))return true}
 return false}
{const _bk=botKillerV31;botKillerV31=function(k,dt){if(isKnight(k)&&k51BotKnight(k,dt))return true;return _bk.apply(this,arguments)}}
function k51BotSurv(s,dt){if(!G.k51||!G.k51.flags.length||s.state!=='normal')return false;const ai=s.ai;if(!ai)return false;
 const k=nearestKiller(s);const dk=k?dist(s,k):1e9;const seeK=k?killerVisibleTo(s,k):false;
 if(s.act&&s.act.type==='k51flag'){if(seeK&&dk<320){s.act=null;return false}s.wantX=s.wantY=0;return true}
 if((seeK&&dk<450)||dk<260)return false;const f=nearestBy(G.k51.flags,s,320);if(!f)return false;if(s.k51skip===f)return false;
 if(ai.k51fT===undefined)ai.k51fT=G.t+Math.random()*2;if(G.t<ai.k51fT)return false;
 if(dist(s,f)<40){doInteractS(s,{type:'k51flag',o:f});s.wantX=s.wantY=0;return true}ai.repairGen=null;aiGo(s,f.x,f.y,dt);return true}
{const _bs=botSurv;botSurv=function(s,dt){try{if(s&&k51BotSurv(s,dt))return}catch(e){console.error('k51 bot',e)}return _bs.apply(this,arguments)}}
/* ---------- King tasks («Замок»): one random task per human survivor, 90 s; +25 roses ---------- */
const K51_TASKS=[{id:'goblet',name:'Принеси кубок из Погреба в Тронный зал'},{id:'torches',name:'Зажги 3 факела на стенах'},{id:'bow',name:'Поклонись у трона (3 с)'},
 {id:'winch',name:'Почини подъёмный мост'},{id:'escort',name:'Проводи Принцессу из башни в Тронный зал'}];
function k51TaskOf(s){return G.k51?G.k51.tasks.find(t=>t.s===s&&!t.done&&!t.fail):null}
function k51InitTasks(){const E=k51();E.init=true;if(!isCastle()||G.ev)return;const K=MAPDEF.KING;
 for(const s of G.surv){if(!((G.role==='s'&&s===G.you)||s.netHuman))continue;const def=K51_TASKS[Math.floor(Math.random()*K51_TASKS.length)];
  E.tasks.push({s,id:def.id,name:def.name,t:WW51.KNIGHT.kingT,done:false,fail:false,lit:[],goblet:false})}
 if(E.tasks.some(t=>t.id==='escort'))E.princess={x:K.princess[0]*TS+16,y:K.princess[1]*TS+16,follow:null,face:0,moving:false,home:true}}
function k51ThroneRoom(x,y){return roomNameAt(x,y)==='Тронный зал'}
function k51TaskInteract(s){const T=k51TaskOf(s);if(!T)return null;const K=MAPDEF.KING;const at=(p)=>({x:p[0]*TS+16,y:p[1]*TS+16});const near=(p,r)=>{const q=at(p);return dxy(s.x,s.y,q.x,q.y)<(r||48)};
 if(T.id==='goblet'){if(!T.goblet&&near(K.goblet))return {type:'k51t_goblet',o:T,label:'Взять кубок',hold:true};if(T.goblet&&near([K.throne[0]-0.5,K.throne[1]-0.5],70))return {type:'k51t_put',o:T,label:'Поставить кубок'}}
 if(T.id==='torches'){for(const p of K.torches)if(!T.lit.some(q=>q[0]===p[0]&&q[1]===p[1])&&near(p,46))return {type:'k51t_torch',o:T,p,label:'Зажечь факел',hold:true}}
 if(T.id==='bow'&&near([K.throne[0]-0.5,K.throne[1]-0.5],56))return {type:'k51t_bow',o:T,label:'Поклониться',hold:true};
 if(T.id==='winch'&&near(K.winch,52))return {type:'k51t_winch',o:T,label:'Чинить мост',hold:true};
 if(T.id==='escort'){const P=G.k51.princess;if(P&&P.follow!==s&&dxy(s.x,s.y,P.x,P.y)<50)return {type:'k51t_call',o:T,label:'Позвать Принцессу'}}
 return null}
function k51TaskDo(s,c){const T=c.o,K=MAPDEF.KING,KN=WW51.KNIGHT;const at=(p)=>({x:p[0]*TS+16,y:p[1]*TS+16});
 if(c.type==='k51t_goblet')s.act={type:'k51hold',what:'goblet',T,at:at(K.goblet),t:0,dur:KN.gobletPick};
 else if(c.type==='k51t_torch')s.act={type:'k51hold',what:'torch',T,p:c.p,at:at(c.p),t:0,dur:KN.torchHold};
 else if(c.type==='k51t_bow')s.act={type:'k51hold',what:'bow',T,at:at([K.throne[0]-0.5,K.throne[1]-0.5]),t:0,dur:KN.bowHold};
 else if(c.type==='k51t_winch')s.act={type:'k51hold',what:'winch',T,at:at(K.winch),t:0,dur:KN.winchHold};
 else if(c.type==='k51t_put'){k51TaskDone(T)}
 else if(c.type==='k51t_call'){G.k51.princess.follow=s;G.k51.princess.home=false;toast('Принцесса идёт за тобой',1000)}}
function k51TaskHoldDone(s,a){const T=a.T;if(T.done||T.fail)return;
 if(a.what==='goblet'){T.goblet=true;toast('Кубок у тебя — неси в Тронный зал',1300)}
 else if(a.what==='torch'){T.lit.push(a.p);G.k51.lit.push(a.p);if(T.lit.length>=3)k51TaskDone(T);else toast('Факел горит ('+T.lit.length+'/3)',900)}
 else k51TaskDone(T)}
function k51TaskDone(T){T.done=true;try{AU.chime()}catch(e){}if(T.s===G.you)k51AddRoses(WW51.KNIGHT.roses.task,'задание Короля');msg('Задание Короля выполнено: '+T.s.ch.name,'#ffd27a')}
function k51UpdateTasks(dt){const E=G.k51;if(!E)return;
 for(const T of E.tasks){if(T.done||T.fail)continue;T.t-=dt;if(T.t<=0||T.s.state==='dead'||T.s.state==='escaped'){T.fail=true;if(T.s===G.you&&T.s.state!=='escaped')toast('Задание Короля не выполнено',1300)}}
 const P=E.princess;if(P){const f=P.follow;P.moving=false;if(f&&(f.state!=='normal')){P.follow=null}
  else if(f){const d=dxy(P.x,P.y,f.x,f.y);if(d>WW51.KNIGHT.escortR*0.55){const sp=Math.min(d-WW51.KNIGHT.escortR*0.45,survSpeed(f)*dt*1.05);const a=Math.atan2(f.y-P.y,f.x-P.x);const nx=P.x+Math.cos(a)*sp,ny=P.y+Math.sin(a)*sp;
    if(!solidT(Math.floor(nx/TS),Math.floor(ny/TS))){P.x=nx;P.y=ny}else if(d>WW51.KNIGHT.escortR*2.5){P.x=f.x-Math.cos(a)*20;P.y=f.y-Math.sin(a)*20}P.face=a;P.moving=true}
   if(d>WW51.KNIGHT.escortR*4)P.follow=null;
   const T=E.tasks.find(t=>t.id==='escort'&&t.s===f&&!t.done&&!t.fail);if(T&&k51ThroneRoom(P.x,P.y)){k51TaskDone(T);P.follow=null}}}}
/* ---------- per-frame + round hooks ---------- */
{const _ug=updateGame;updateGame=function(dt){_ug.apply(this,arguments);if(!G||G.over)return;try{const E=k51();
 if(G.lan&&LAN.role==='client')return; // host is the authority; flags/tasks arrive in the snapshot
 if(!E.init)k51InitTasks();
 for(const id in E.lock)if(E.lock[id]>0)E.lock[id]=Math.max(0,E.lock[id]-dt);for(const f of E.flags){f.t+=dt;if(!G.surv.some(s=>s.act&&s.act.o===f))f.brk=0}
 E.flags=E.flags.filter(f=>f.by&&!f.by.gone);
 const steal=WW51.KNIGHT.flagSteal;
 for(const s of G.surv){if(s.state!=='normal')continue;const f=k51InFlag(s.x,s.y,'speed');if(!f)continue;s.stamina=Math.max(0,s.stamina-dt/(steal*Math.max(0.2,s.ch.sta)));if(s.stamina<=0)s.exhausted=true}
 k51UpdateTasks(dt);for(const b of E.blood)b.t+=dt}catch(e){console.error('k51',e)}}}
{const _el=elimSurv;elimSurv=function(s,why){const was=s.state;const kn=G&&G.killers.find(isKnight);_el.apply(this,arguments);
 if(kn&&s.state==='dead'&&was!=='dead'&&(why==='stage'||why==='bleed')){const E=k51();E.blood.push({x:s.x,y:s.y,t:0,big:true,a:Math.random()*TAU});G.fx.push({type:'k51kill',x:s.x,y:s.y,t:0,kx:kn.x,ky:kn.y})}}}
{const _ds=downSurv;downSurv=function(s,k){_ds.apply(this,arguments);if(isKnight(k)&&s.state==='downed'){const E=k51();E.blood.push({x:s.x,y:s.y,t:0,big:false,a:Math.random()*TAU})}}}
{const _er=endRound;endRound=function(){try{if(G&&!G.over&&isCastle()&&G.role==='s'&&G.you&&G.you.state==='escaped'&&!G.surrender&&!(G.lan&&LAN.role==='client'))k51AddRoses(WW51.KNIGHT.roses.escape,'побег из Замка')}catch(e){}return _er.apply(this,arguments)}}
/* ---------- buttons / status for a human Knight ---------- */
SVG.k51dash='<svg viewBox="0 0 24 24"><path d="M4 20L18 6" stroke="#d8dce4" stroke-width="3"/><path d="M15 3l6 6-3 1-4-4z" fill="#c8a040"/><path d="M2 14h5M3 10h4" stroke="#ff8a6a" stroke-width="1.6"/></svg>';
SVG.k51rage='<svg viewBox="0 0 24 24"><path d="M3 12c4-6 14-6 18 0-4 6-14 6-18 0z" fill="#2a0a0a" stroke="#ff4a3a" stroke-width="1.6"/><circle cx="12" cy="12" r="3.4" fill="#ff4a3a"/></svg>';
SVG.k51flag='<svg viewBox="0 0 24 24"><path d="M6 22V3" stroke="#c8ccd2" stroke-width="2.2"/><path d="M7 4h12l-3 4 3 4H7z" fill="#c8142a"/></svg>';
{const _sb=setupButtons;setupButtons=function(role){_sb(role);try{const ch=G&&G.you?G.you.ch:null;if(!ch||role!=='k'||ch.id!=='knight')return;
 const setB=(id,name,ic,label)=>{const el=$(id);BTN_NAME[id]=name;el.querySelector('svg').outerHTML=SVG[ic];el.querySelector('span').textContent=label;el.dataset.def=label;el.classList.remove('hidden')};
 setB('b3','pow','k51dash',ch.pow.name);setB('b5','pow2','k51rage',ch.pow2.name);setB('b6','pow3','k51flag',ch.pow3.name)}catch(e){console.error(e)}}}
{const _ub=updateButtons;updateButtons=function(){_ub();if(!G||!G.you||G.role!=='k'||!isKnight(G.you))return;const Y=G.you,KN=WW51.KNIGHT;
 const set=(id,label,cd,off,hot)=>{const el=$(id);const sp=el.querySelector('span');if(sp.textContent!==label)sp.textContent=label;el.querySelector('.cd').style.setProperty('--cd',clamp(cd,0,1).toFixed(3));el.classList.toggle('off',!!off);el.classList.toggle('hot',!!hot)};
 set('b3',Y.ch.pow.name,Y.powCd/KN.dashCd,Y.powCd>0||!!Y.carry,Y.powCd<=0&&!Y.carry);
 set('b5',Y.k51rage>0?'Ярость '+Math.ceil(Y.k51rage):Y.ch.pow2.name,(Y.powCd2||0)/KN.rageCd,(Y.powCd2||0)>0,!((Y.powCd2||0)>0));
 const nf=G.k51?k51NextFlag():K51_FLAGS[0];set('b6',Y.k51plant?'Втыкаю…':nf?'Моё! · '+(K51_FLAG_SHORT[nf.id]||nf.name):'Моё! · нет',(Y.powCd3||0)/KN.flagCd,(Y.powCd3||0)>0||!nf||!!Y.carry,!((Y.powCd3||0)>0)&&!!nf&&!Y.carry)}}
{const _ks=v31KillerStatus;v31KillerStatus=function(Y){if(isKnight(Y)){const E=G.k51||{flags:[],lock:{}};const p=[];if(Y.k51plant)p.push('Втыкаю флаг '+Math.ceil(WW51.KNIGHT.flagPlant-Y.k51plant.t)+' с');if(Y.k51rage>0)p.push('Ярость '+Math.ceil(Y.k51rage)+' с');
  p.push('Флаги '+E.flags.length+'/'+Math.min(WW51.KNIGHT.flagMax,K51_FLAGS.length));for(const id in E.lock)if(E.lock[id]>0)p.push((K51_FLAG_SHORT[id]||id)+' сломан: '+Math.ceil(E.lock[id])+' с');return p.join(' · ')}return _ks(Y)}}
/* ---------- HUD: the King task line ---------- */
{const _dh=drawHUD;drawHUD=function(V){_dh.apply(this,arguments);try{if(!G||!G.k51||G.role!=='s')return;const T=G.k51.tasks.find(t=>t.s===G.you);if(!T)return;const c=ctx;
 const txt=(T.done?'✓ ':T.fail?'✗ ':'')+'Задание Короля: '+T.name+(T.id==='torches'&&!T.done?' ('+T.lit.length+'/3)':'')+(T.id==='goblet'&&T.goblet&&!T.done?' · кубок у тебя':'');
 const tm=T.done?'+'+WW51.KNIGHT.roses.task+' 🌹':T.fail?'':fmtT(Math.max(0,T.t));c.font='bold 11px sans-serif';const w=Math.min(W-16,c.measureText(txt).width+64);
 c.fillStyle='rgba(20,12,4,.62)';rrect(c,8,96,w,20,7);c.fill();c.strokeStyle=T.done?'rgba(127,255,154,.5)':T.fail?'rgba(255,90,90,.4)':'rgba(255,210,122,.5)';c.lineWidth=1;rrect(c,8.5,96.5,w-1,19,7);c.stroke();
 c.textAlign='left';c.textBaseline='middle';c.fillStyle=T.done?'#9fffb0':T.fail?'#ff9a9a':'#ffd27a';c.fillText(txt,16,106);c.textAlign='right';c.fillStyle='#fff';c.fillText(tm,8+w-8,106);c.textAlign='left'}catch(e){}}}
/* ---------- roses shop in the Knight's card (Knight 1500, badge «Рыцарь сердца» 300, accessories) ---------- */
addBadge('b_k51heart',{name:'Рыцарь сердца',desc:'Куплен за розы в лавке Рыцаря.',icon:'crown',col:'#ff5a7a'});
const K51_ACC=[{id:'plume',name:'Алый плюмаж'},{id:'cape',name:'Королевский плащ'},{id:'gold',name:'Золочёные доспехи'}];
K51_ACC.forEach((a,i)=>a.price=WW51.KNIGHT.roses.acc[i]);
function k51Buy(what,price,fn){const V=V51();if(V.roses<price){toast('Не хватает роз: нужно '+price+' 🌹 (есть '+V.roses+')',1500);return}
 confirmBox('Купить '+what+' за '+price+' роз?',()=>{const V=V51();if(V.roses<price)return;V.roses-=price;fn();save();try{AU.chime()}catch(e){}toast(what+' — теперь твоё!',1400);renderColl()})}
{const _rc=renderColl;renderColl=function(){_rc.apply(this,arguments);try{if(collSide!=='k')return;const V=V51();const own=S.unl.k.includes('knight');
 const list=KILLERS.filter(c=>chVisible(c.id));const i=list.findIndex(x=>x.id==='knight');const card=$('collGrid').children[i];if(card&&!own){const l=card.querySelector('.lock');if(l)l.textContent='🌹 '+WW51.KNIGHT.roses.knight}
 if(collSel!=='knight')return;const det=$('collDet');if(!det||det.querySelector('.k51shop'))return;
 const b=$('detBuy');if(b){b.outerHTML='<button class="btn gold small'+(V.roses<WW51.KNIGHT.roses.knight?' dis':'')+'" id="k51buy">Купить за 🌹 '+WW51.KNIGHT.roses.knight+'</button>';$('k51buy').onclick=()=>k51Buy('Рыцаря',WW51.KNIGHT.roses.knight,()=>{S.unl.k.push('knight');S.sel.k='knight'})}
 const d=document.createElement('div');d.className='abil k51shop';d.style.cssText='border-color:#8a2a3a;color:#f0d0d8;font-size:12px';
 let h='<b>Лавка роз</b> · у тебя 🌹 '+V.roses+'<br><span style="font-size:11px;color:#c8a0a8">Розы: задание Короля +'+WW51.KNIGHT.roses.task+', побег из Замка +'+WW51.KNIGHT.roses.escape+'</span><div style="display:flex;flex-wrap:wrap;gap:5px;margin-top:5px">';
 const hasB=S.own.badges.includes('b_k51heart');h+='<button class="btn small'+(hasB?' dis':'')+'" data-k51="badge">'+(hasB?'✓ ':'')+'Значок «Рыцарь сердца»'+(hasB?'':' · 🌹 '+WW51.KNIGHT.roses.badge)+'</button>';
 for(const a of K51_ACC){const has=V.acc.includes(a.id),on=V.wear.includes(a.id);h+='<button class="btn small" data-k51="'+a.id+'">'+(has?(on?'✓ надето: ':'надеть: ')+a.name:a.name+' · 🌹 '+a.price)+'</button>'}
 d.innerHTML=h+'</div>';det.appendChild(d);
 d.querySelectorAll('[data-k51]').forEach(el=>el.onclick=()=>{const id=el.dataset.k51;AU.click();if(id==='badge'){if(!S.own.badges.includes('b_k51heart'))k51Buy('значок «Рыцарь сердца»',WW51.KNIGHT.roses.badge,()=>S.own.badges.push('b_k51heart'));return}
  const a=K51_ACC.find(x=>x.id===id);const V=V51();if(V.acc.includes(id)){const i=V.wear.indexOf(id);if(i>=0)V.wear.splice(i,1);else V.wear.push(id);save();renderColl();return}k51Buy(a.name,a.price,()=>{V51().acc.push(id);V51().wear.push(id)})})}catch(e){console.error(e)}}}
