// node side of the difftest: same script order as the native host
const vm=require('vm'),fs=require('fs'),path=require('path');
const W='/workspace/ww-native/Assets/StreamingAssets/ww',J='/workspace/ww-native/build/web';const T=__dirname;
const logs=[];
const ctx=vm.createContext({__dt_log:s=>logs.push(s),__dt_read:p=>{p=p.replace(/^file:\/\/\/android_asset\//,'').replace(/^\.?\//,'');try{return fs.readFileSync(path.join(W,p),'utf8')}catch(e){return null}}});
const run=(f)=>vm.runInContext(fs.readFileSync(f,'utf8'),ctx,{filename:f});
run(T+'/dt_host.js');run(J+'/platform.js');
vm.runInContext("__input(JSON.stringify([['rs',1280,720,2,0,0,0,0]]))",ctx);
ctx.__html=fs.readFileSync(W+'/index.html','utf8');
vm.runInContext("__boot(__html,'file:///android_asset/index.html',false)",ctx);
run(J+'/game.js');run(T+'/dt_harness.js');run(T+'/dt_screens.js');run(T+'/dt_driver.js');
const r=vm.runInContext('__dt_main('+JSON.stringify(process.argv[2]?process.argv[2].split(','):null)+')',ctx);
console.log(r);console.log('--- host log');console.log(logs.join('\n'));
