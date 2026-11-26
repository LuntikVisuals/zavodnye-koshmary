/* ===== Patch 5.1: optional match recording for OFFLINE bot tuning (Settings → «Запись матчей»; off by default).
   Records only the local player's own match (positions, stick, sprint, action, what is in sight) into local storage.
   Nothing is sent anywhere. The recording never changes the game: no random numbers, no game state touched.
   Export: Settings → «Экспорт» (clipboard + file download in a browser). Offline tool: tools/p51/train.js, see TRAINING.md. ===== */
const REC51={g:null,buf:null,acc:0,saved:null};
const REC51_ACT={gen:1,heal:2,gate:3,hide:4,unhook:5,k51flag:6,k51hold:7};
const REC51_ST={normal:0,downed:1,hooked:2,carried:3,stage:4,dead:5,escaped:6};
function rec51On(){return !!((S.set&&S.set.rec51)||window.__rec51)}
function rec51Los(a,b,r){return dxy(a.x,a.y,b.x,b.y)<r&&los(a.x,a.y,b.x,b.y)}
function rec51Begin(){const y=G.you;const C=WW51.REC;REC51.g=G;REC51.acc=C.dt;REC51.saved=null;
 let loops=[];try{loops=wwLoops().map(o=>[Math.round(o.cx),Math.round(o.cy),Math.round(o.r),o.n])}catch(e){}
 REC51.buf={v:1,game:'5.1.0',date:Date.now(),map:G.map,role:G.role,ch:y.ch.id,killer:G.killer&&G.killer.ch.id,diff:S.set.diff,dt:C.dt,
  loopCfg:Object.assign({},WW51.LOOP),aiCfg:Object.assign({},WW51.AI),loops,gens:G.gens.map(g=>[Math.round(g.x),Math.round(g.y)]),
  cols:'t,x,y,mx,my,sprint,act,state,hp,kx,ky,kvis,kface,(sx,sy,sst)x4,seen',f:[],res:null}}
function rec51Frame(){const y=G.you,k=G.killer,b=REC51.buf;if(!y||!k)return;const r=Math.round;
 const mx=y.kind==='s'?(y.wantX||0):(IN.mx||0),my=y.kind==='s'?(y.wantY||0):(IN.my||0);
 const row=[+G.t.toFixed(2),r(y.x),r(y.y),r(mx*100),r(my*100),y.sprint&&y.moving?1:0,y.act?(REC51_ACT[y.act.type]||9):0,REC51_ST[y.state]??9,y.hp|0,
  r(k.x),r(k.y),y.kind==='s'?(!k.gone&&!(k.channel>0)&&!(k.unseen>0)&&rec51Los(y,k,330)?1:0):1,+(k.face||0).toFixed(2)];
 let seen=0;for(let i=0;i<4;i++){const s=G.surv[i];if(!s){row.push(0,0,9);continue}row.push(r(s.x),r(s.y),REC51_ST[s.state]??9);if(s.state==='normal'&&!(s.invis>0)&&rec51Los(k,s,400))seen|=1<<i}
 row.push(seen);b.f.push(row)}
function rec51Save(){if(!REC51.buf||REC51.saved===G)return;REC51.saved=G;const y=G.you,b=REC51.buf;
 b.res={you:y.state,esc:G.surv.filter(s=>s.state==='escaped').length,dead:G.surv.filter(s=>s.state==='dead').length,t:+G.t.toFixed(1),gens:G.gensDone||0};
 if(b.f.length<10){REC51.buf=null;return}
 const L=rec51List();L.push(b);const C=WW51.REC;while(L.length>C.maxMatches)L.shift();
 let s=JSON.stringify(L);while(s.length>C.maxChars&&L.length>1){L.shift();s=JSON.stringify(L)}
 try{localStorage.setItem('ww51rec',s)}catch(e){console.error('rec51 save',e)}REC51.buf=null}
function rec51List(){try{const L=JSON.parse(localStorage.getItem('ww51rec')||'[]');return Array.isArray(L)?L:[]}catch(e){return[]}}
{const _ug=updateGame;updateGame=function(dt){_ug.apply(this,arguments);try{if(!G||G.over||!rec51On()||(G.lan&&LAN.role==='client'))return;
 if(REC51.g!==G)rec51Begin();REC51.acc+=dt;if(REC51.acc>=WW51.REC.dt-1e-6){REC51.acc=Math.min(REC51.acc-WW51.REC.dt,WW51.REC.dt);rec51Frame()}}catch(e){console.error('rec51',e)}}}
{const _er=endRound;endRound=function(){try{if(G&&REC51.g===G&&REC51.buf)rec51Save()}catch(e){console.error('rec51 end',e)}return _er.apply(this,arguments)}}
/* settings UI */
function rec51Ui(){const a=$('sRec51'),n=$('sRec51N');if(!a)return;a.classList.toggle('on',!!S.set.rec51);if(n){const L=rec51List();n.textContent=L.length?('записано матчей: '+L.length):'записей нет'}}
function rec51Export(){const L=rec51List();if(!L.length){toast('Записей пока нет');return}
 const s=JSON.stringify({ww51rec:1,matches:L});try{navigator.clipboard&&navigator.clipboard.writeText(s)}catch(e){}
 try{if(!/WWUnity/.test(navigator.userAgent)){const u=URL.createObjectURL(new Blob([s],{type:'application/json'}));const el=document.createElement('a');el.href=u;el.download='ww51_matches.json';document.body.appendChild(el);el.click();el.remove()}}catch(e){}
 toast('Матчей: '+L.length+' — скопировано (JSON). Инструмент: tools/p51/train.js',2600)}
try{if($('sRec51')){$('sRec51').addEventListener('click',()=>{S.set.rec51=!S.set.rec51;save();rec51Ui()});$('sRec51Exp').addEventListener('click',rec51Export);
 $('sRec51Clr').addEventListener('click',()=>confirmBox('Удалить записанные матчи?',()=>{localStorage.removeItem('ww51rec');rec51Ui();toast('Записи удалены')}));
 const _os=openSettings;openSettings=function(){_os.apply(this,arguments);rec51Ui()}}}catch(e){console.error('rec51 ui',e)}
