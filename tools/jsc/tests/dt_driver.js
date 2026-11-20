/* difftest scenario: menus, every screen, game rounds; logs per-frame render hashes and game state */
function __dt_frames(n,tag){const out=[];for(let i=0;i<n;i++){__dt_adv(1000/30);let info='';try{info=__frame()}catch(e){out.push('FRAMEERR '+e)}if(i%5===4||i===n-1)out.push(tag+'#'+i+' '+info+' '+__dt_hash())}return out}
function __dt_main(which){
  const L=[];const log=s=>{L.push(s)};
  __bootDone();
  log(...__dt_frames(90,'boot'));
  const scr=__DT_SCREENS;
  for(const name of Object.keys(scr)){
    if(which&&which.indexOf(name)<0)continue;
    try{if(ZK.mode!=='menu')ZK.setMode('menu')}catch(e){log('modeerr '+e)}
    try{show('menu')}catch(e){}
    globalThis.__dt_verbose=(name==='shop');
    try{scr[name]()}catch(e){log('setuperr '+name+' '+(e&&e.message))}
    __dt_frames(20,name).forEach(log);globalThis.__dt_verbose=false;
  }
  try{if(ZK.mode!=='menu')ZK.setMode('menu');show('menu')}catch(e){}
  const games=[{map:'pizza',role:'s',killer:'chorist'},{map:'park',role:'k',pk:'freddy'},{map:'anime',role:'s',killer:'ryuk'},{map:'winslow',role:'s',killer:'michael'},{map:'aqua',role:'k',pk:'drowned'}];
  for(const g of games){
    if(which&&which.indexOf('game_'+g.map)<0)continue;
    let st;try{st=__T.start(g)}catch(e){log('starterr '+g.map+' '+(e&&e.stack||e));continue}
    log('start '+JSON.stringify(st));
    for(let k=0;k<10;k++){let r;try{r=__T.step(60,0)}catch(e){r='steperr '+e}log('step '+JSON.stringify(r));__dt_frames(3,'g'+g.map+k).forEach(log);if(r&&r.over)break}
    try{log('fin '+JSON.stringify(__T.finish()))}catch(e){log('finerr '+e)}
    __dt_frames(10,'post'+g.map).forEach(log);
  }
  return L.join('\n');
}
