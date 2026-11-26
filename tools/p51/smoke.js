module.exports=(env)=>{const t0=Date.now();console.log(JSON.stringify(env.start({map:'pizza',role:'s',killer:'chorist'})).slice(0,200));
for(let i=0;i<10;i++){const r=env.step(300,0);console.log(JSON.stringify(r));if(r.over||r.errs.length)break}console.log('ms',Date.now()-t0)}
