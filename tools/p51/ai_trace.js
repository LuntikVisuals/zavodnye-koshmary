module.exports=(env,args)=>{const maps=['pizza','park','anime','winslow','aqua'];const ks=env.ev('__T.lists().K');
env.ev(`(function(){const _b=botKiller;botKiller=function(k,dt){const G=ZK.G,a=k.ai;const pre=a&&a.tgt;const pst=a&&a.state;_b.apply(this,arguments);if(!a||!k.bot)return;
 const nm=s=>s?s.ch.id:'-';const seen=G.surv.filter(s=>s.state==='normal'&&killerSees(k,s)).map(nm).join('/');
 if(a.tgt!==pre||a.state!==pst)__tr.push(G.t.toFixed(2)+' '+pst+'>'+a.state+' '+nm(pre)+'>'+nm(a.tgt)+' seen['+seen+'] d='+(a.tgt?dist(k,a.tgt).toFixed(0):''));
}})()`);
for(let r=0;r<+(args[0]||3);r++){const map=maps[r%5],killer=ks[(r*7)%ks.length];env.start({map,role:'s',killer,diff:r%3});env.ev('__tr=[]');
 for(let i=0;i<6000;i+=1000){const st=env.step(1000,0);if(st.over)break}
 console.log('=== ',map,killer);console.log(env.ev('__tr.slice(0,120).join("\\n")'));env.ev('__T.finish()')}
};
