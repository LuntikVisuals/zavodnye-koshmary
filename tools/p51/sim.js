// Fast headless sim of the real game (node, same game.js the C# is compiled from). Usage: node sim.js <script.js> [args]
// script gets: env {ctx, ev(code), start(o), step(n)}
const vm=require('vm'),fs=require('fs'),path=require('path');
const R=path.resolve(__dirname,'../..');const W=R+'/Assets/StreamingAssets/ww',J=R+'/build/web',T=R+'/tools/jsc/tests';
const logs=[];
const ctx=vm.createContext({__dt_log:s=>logs.push(s),__dt_read:p=>{p=p.replace(/^file:\/\/\/android_asset\//,'').replace(/^\.?\//,'');try{return fs.readFileSync(path.join(W,p),'utf8')}catch(e){return null}},console});
const run=(f)=>vm.runInContext(fs.readFileSync(f,'utf8'),ctx,{filename:f});
run(T+'/dt_host.js');
if(process.env.SEED)vm.runInContext('(function(){let seed='+(+process.env.SEED)+';Math.random=function(){seed|=0;seed=seed+0x6D2B79F5|0;let t=Math.imul(seed^seed>>>15,1|seed);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}})()',ctx);
run(J+'/platform.js');
vm.runInContext("__input(JSON.stringify([['rs',1280,720,2,0,0,0,0]]))",ctx);
ctx.__html=fs.readFileSync(W+'/index.html','utf8');
vm.runInContext("__boot(__html,'file:///android_asset/index.html',false)",ctx);
run(J+'/game.js');run(T+'/dt_harness.js');
vm.runInContext('__bootDone()',ctx);
const ev=c=>vm.runInContext(c,ctx);
const env={ctx,ev,logs,start:o=>ev('__T.start('+JSON.stringify(o)+')'),step:(n,r)=>ev('__T.step('+n+','+(r||0)+')')};
require(path.resolve(process.argv[2]))(env,process.argv.slice(3));
