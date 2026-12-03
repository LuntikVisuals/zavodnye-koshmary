// Bot rounds with the 5.2 killers: no JS errors, abilities used, round ends. node tools/p51/sim.js tools/p52/bots52.js [rounds]
module.exports=(env,args)=>{const ev=env.ev;const N=+(args[0]||2);let fail=0;const maps=['pizza','park','castle','aqua','winslow','anime'];
for(const kid of ['chica','bonnie','foxy'])for(let r=0;r<N;r++){const map=maps[(r+['chica','bonnie','foxy'].indexOf(kid))%maps.length];
 env.start({map,role:'s',killer:kid,diff:r%3});
 let res=null,errs=[];const t0=Date.now();
 for(let i=0;i<40;i++){res=env.step(300,0);if(res.errs&&res.errs.length){errs=res.errs;break}if(res.over)break}
 const st=ev(`(function(){const G=ZK.G;const k=G.killers.find(k=>k.ch.id==='${kid}');return {use:G.c52&&G.c52.use,hunger:k&&k.c52hunger,esc:G.surv.filter(s=>s.state==='escaped').length,dead:G.surv.filter(s=>s.state==='dead').length,over:G.over,t:Math.round(G.t)}})()`);
 const ok=!errs.length&&st.over;if(!ok)fail++;
 console.log((ok?'OK  ':'FAIL')+' '+kid+' '+map+' '+JSON.stringify(st)+' '+(errs.length?JSON.stringify(errs).slice(0,400):'')+' '+(Date.now()-t0)+'ms')}
if(fail)process.exitCode=1}
