/* perf scenario (not a difftest): real-time cost of menu frames and of a rendered game round */
function __pf_main(){
  const out=[];__bootDone();globalThis.__dt_nohash=true;
  const run=(n,tag,fn)=>{fn=fn||(()=>{__dt_adv(1000/60);__frame()});for(let i=0;i<20;i++)fn();const t=__pf_now();for(let i=0;i<n;i++)fn();out.push(tag+' '+((__pf_now()-t)/n).toFixed(3)+' ms/frame')};
  run(300,'menu');
  openShop();run(100,'shop');show('menu');
  __T.start({map:'pizza',role:'s',killer:'chorist'});
  run(300,'game-update',()=>{ZK.updateGame(1/30)});
  run(100,'game-render',()=>{ZK.renderGame(1/30)});
  run(100,'game-frame',()=>{__dt_adv(1000/60);__frame()});
  return out.join('\n');
}
