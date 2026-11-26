// Killer target dithering metric (per-frame hook on botKiller). args: rounds [verbose]
module.exports=(env,args)=>{const N=+(args[0]||20);const maps=(process.env.MAPS||'pizza,park,anime,winslow,aqua').split(',');
const ks=env.ev('__T.lists().K');if(process.env.OFF)env.ev('window.__ww51AIoff=1');if(process.env.CFG)env.ev('(function(c){for(const k in c)Object.assign(WW51[k],c[k])})('+process.env.CFG+')');const tot={loopF:0,flick:0,sw:0,ab:0,chaseF:0,dnflip:0,t:0,gens:0,esc:0,kills:0,vis2:0,vis2sw:0};
env.ev(`(function(){const _b=botKiller;botKiller=function(k,dt){_b.apply(this,arguments);const G=ZK.G,a=k.ai;if(!a||!k.bot)return;const m=__m;
  const cur=a.state==='chase'?a.tgt:null;if(cur)m.chaseF++;const ps=m.ps.get(k);if(ps==='chase'&&a.state==='hunt')m.lostT.set(k,G.t);if(ps&&ps!=='chase'&&a.state==='chase'&&G.t-(m.lostT.get(k)||-9)<1)m.flick++;m.ps.set(k,a.state);
  let nv=0;for(const s of G.surv)if(s.state==='normal'&&killerSees(k,s))nv++;if(cur&&nv>=2)m.vis2++;
  const L=m.last.get(k);if(cur&&L&&L!==cur){m.sw++;if(nv>=2)m.vis2sw++;const H=m.hist.get(k)||[];H.push([G.t,L,cur]);m.hist.set(k,H);if(H.length>=2){const p=H[H.length-2];if(G.t-p[0]<4&&p[1]===cur)m.ab++}}
  if(cur)m.last.set(k,cur);
  for(const s of G.surv)if(s.ai&&s.ai.wwLoop)m.loopF++;const dn=!!a.dnT;const pd=m.dnl.get(k);if(pd!==undefined&&pd!==dn&&G.surv.some(s=>s.state==='downed'))m.dnflip++;m.dnl.set(k,dn);
 }})()`);
for(let r=0;r<N;r++){const map=maps[r%maps.length],killer=process.env.KILLER||ks[(r*7)%ks.length],diff=r%3;
 env.start({map,role:'s',killer,diff});
 env.ev(`__m={loopF:0,flick:0,ps:new Map(),lostT:new Map(),sw:0,ab:0,chaseF:0,dnflip:0,vis2:0,vis2sw:0,hist:new Map(),last:new Map(),dnl:new Map()}`);
 let st;for(let i=0;i<14000;i+=1000){st=env.step(1000,0);if(st.over)break;if(st.errs.length){console.log('ERR',st.errs);tot.err=(tot.err||0)+1;break}}
 const m=env.ev(`(function(){const G=ZK.G;return {loopF:__m.loopF,flick:__m.flick,sw:__m.sw,ab:__m.ab,chaseF:__m.chaseF,vis2:__m.vis2,vis2sw:__m.vis2sw,dnflip:__m.dnflip,t:+G.t.toFixed(0),gd:G.gensDone,st:G.surv.map(s=>s.state).join(',')}})()`);
 env.ev('__T.finish()');
 for(const k of ['loopF','flick','sw','ab','chaseF','dnflip','t','vis2','vis2sw'])tot[k]+=m[k];tot.gens+=m.gd;tot.esc+=(m.st.match(/escaped/g)||[]).length;tot.kills+=(m.st.match(/dead/g)||[]).length;
 if(args[1])console.log(map,killer,diff,JSON.stringify(m));
}
const cm=tot.chaseF/30/60;
console.log('TOTAL',JSON.stringify(tot));
console.log('chase-min',cm.toFixed(1),'ABA/chase-min',(tot.ab/cm).toFixed(2),'switch/chase-min',(tot.sw/cm).toFixed(2),'switch while 2+ visible per min of that',(tot.vis2sw/(tot.vis2/1800||1)).toFixed(2),'dnflip',tot.dnflip,'flicker/chase-min',(tot.flick/cm).toFixed(2),'escRate',(tot.esc/(N*4)).toFixed(2),'killRate',(tot.kills/(N*4)).toFixed(2));
};
