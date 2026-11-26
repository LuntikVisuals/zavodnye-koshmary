// Match recording checks + produce bot recordings for the train.js self-test.
// node tools/p51/sim.js tools/p51/rec_test.js [rounds] [out.json]   (SEED env recommended)
const fs=require('fs');
module.exports=(env,args)=>{const N=+(args[0]||4),out=args[1];const ev=env.ev;const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c)process.exitCode=1};
const play=(o,rec)=>{ev(`window.__rec51=${rec?1:0}`);env.start(o);ev('ZK.G.you.bot=true');let st;for(let i=0;i<14000;i+=1000){st=env.step(1000,0);if(st.over)break;if(st.errs.length){console.log('ERR',st.errs);process.exitCode=1;break}}
 const r=ev(`(function(){const G=ZK.G;return G.surv.map(s=>s.state+':'+Math.round(s.x)+','+Math.round(s.y)).join('|')+'|t'+G.t.toFixed(2)})()`);ev('__T.finish()');return r};
if(args[2]==='det'){console.log('STATE',play({map:'castle',role:'s',killer:'chorist',diff:1},process.env.REC==='1'));return}
ev(`localStorage.removeItem('ww51rec')`);
// ground truth for the train.js self-test (bot decisions), kept beside the recording, never in the game
ev(`(function(){const _f=rec51Frame;rec51Frame=function(){_f.apply(this,arguments);const G=ZK.G,y=G.you,b=REC51.buf;if(!b)return;b.gt=b.gt||[];
 if(y.kind==='s'){const L=y.ai&&y.ai.wwLoop;b.gt.push(L?1:0)}else{const t=y.ai&&y.ai.state==='chase'?G.surv.indexOf(y.ai.tgt):-1;b.gt.push(t)}}})()`);
const maps=['castle','pizza','park'];const SONLY=process.env.ROLE;
for(let r=0;r<N;r++){const role=SONLY||(r%2?'k':'s');play({map:maps[r%3],role,killer:role==='k'?'chorist':'chorist',diff:1},true)}
const L=JSON.parse(ev(`localStorage.getItem('ww51rec')||'[]'`));
ok(L.length===Math.min(N,10),'recorded matches: '+L.length);
const m=L[0];ok(m&&m.map==='castle'&&m.role==='s'&&m.f.length>50&&m.f[0].length===26&&m.loops.length>5&&m.res,'castle survivor match: '+(m&&m.f.length)+' frames, '+(m&&m.loops.length)+' loops, result '+JSON.stringify(m&&m.res));
const dts=m.f.slice(1).map((f,i)=>f[0]-m.f[i][0]);ok(dts.every(d=>Math.abs(d-0.2)<0.04||d>5),'frame step 0.2 s');
const k=L.find(x=>x.role==='k')||L[1];ok(SONLY||k&&k.role==='k'&&k.f.some(f=>f[25]>0),'killer match records survivors in sight');
// recording must not change the game (same seed, recording on vs off)
ev(`localStorage.removeItem('ww51rec')`);ev('window.__rec51=0');
if(out){fs.writeFileSync(out,JSON.stringify({ww51rec:1,matches:L}));console.log('wrote',out)}
};
