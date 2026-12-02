// Season 4 «Глубина»: 7-day hold from first launch, no fake S5, migrate old saves, hook for a future pass.
module.exports=(env)=>{
 const ev=env.ev;
 const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c)process.exitCode=1};

 // The sim clock starts on 2026-01-01. Jump to 2026-12-02 (after the original 30-day S4 window).
 ev(`(function(){
  const today=S4_START+44*86400000;
  if(typeof __dt_adv==='function')__dt_adv(today-Date.now());
  S.storeStart=0;S.festShopStart=0;S.s4HoldMig=0;
  if(S.stats)S.stats.maxSeen=0;
  try{localStorage.setItem('zavodnye_koshmary_tmax','0')}catch(e){}
  WWSeason.ensure();checkSeason();
  return {now:Date.now(),start:S.storeStart,idx:seasonIdx()};
 })()`);

 const n0=ev(`(function(){
  WWSeason.ensure();checkSeason();
  const si=seasonInfo();
  const free20=passFree(20);
  return {
   idx:seasonIdx(), name:seasonName(3), info:si.name, days:si.daysLeft, active:si.active,
   isS4:isS4(), drowned:free20&&free20.kc, start:S.storeStart, open:WWSeason.holdOpen(),
   passSeason:S.pass&&S.pass.season, fake:si.name.indexOf('Летний парк')>=0
  };
 })()`);
 ok(n0.idx===3&&n0.name==='Глубина'&&n0.info.indexOf('Глубина')>=0&&!n0.fake,
    'current season is 4 «Глубина» (idx='+n0.idx+' name='+n0.info+')');
 ok(n0.days>=1&&n0.days<=7&&n0.active&&n0.open,
    '7-day hold from first launch (daysLeft='+n0.days+')');
 ok(n0.drowned==='drowned'&&n0.isS4,'S4 rewards still apply (lvl 20 = Утопленник)');
 ok(n0.passSeason===3&&n0.start>0,'pass.season is 3, storeStart is set');

 // clock-forward 8 days: S4 ended, no fake season 5
 const end=ev(`(function(){
  const now=(typeof wwNow==='function'?wwNow():Date.now());
  S.storeStart=now-8*86400000;S.festShopStart=S.storeStart;
  checkSeason();
  const si=seasonInfo();
  const xp0=S.pass.xp;addPassXP(150);const xp1=S.pass.xp;
  const buy=wwBuyLevel();
  return {
   idx:seasonIdx(), name:si.name, days:si.daysLeft, active:si.active, soon:si.soon||'',
   fake:si.name.indexOf('Летний парк')>=0||seasonName(seasonIdx()).indexOf('Летний парк')>=0,
   xp0,xp1,buy,passSeason:S.pass.season
  };
 })()`);
 ok(end.idx===3&&end.passSeason===3&&!end.fake,
    'after 8 days still no fake «Летний парк» (idx='+end.idx+')');
 ok(end.days===0&&end.active===false&&/новый сезон скоро/.test(end.soon||end.name),
    'ended S4 shows «новый сезон скоро» (soon='+end.soon+')');
 ok(end.xp1===end.xp0&&end.buy===false,'no new pass XP or level buys after S4 ends');

 // old save: fake season 5 (idx 4) at level 10, some claims, leftover S4 hist
 const mig=ev(`(function(){
  const coins0=S.coins;
  S.s4HoldMig=0;
  S.passHist=S.passHist||{};
  S.passHist[3]={season:3,xp:300,gold:false,cf:[1,2],cg:[]};
  S.pass={season:4,xp:1500,gold:true,cf:[1,2,3,4,5,6,7,8,9,10],cg:[1,2,3]};
  S.storeStart=(typeof wwNow==='function'?wwNow():Date.now());
  WWSeason.migrate();checkSeason();
  const si=seasonInfo();
  return {
   season:S.pass.season, xp:S.pass.xp, gold:S.pass.gold,
   cf:S.pass.cf.slice().sort((a,b)=>a-b).join(','),
   cg:S.pass.cg.slice().sort((a,b)=>a-b).join(','),
   name:si.name, coins:S.coins, coins0, idx:seasonIdx(), mig:S.s4HoldMig
  };
 })()`);
 ok(mig.season===3&&mig.idx===3&&mig.name.indexOf('Глубина')>=0,
    'fake S5 save migrates to S4 «Глубина»');
 ok(mig.xp===1500&&mig.gold===true,'keeps re-farmed XP 1500 (lvl 10) and gold line');
 ok(mig.cf==='1,2,3,4,5,6,7,8,9,10'&&mig.cg==='1,2,3','keeps claimed tiers (union, no drop)');
 ok(mig.coins===mig.coins0,'does not grant coins twice (coins '+mig.coins0+' → '+mig.coins+')');

 // hook exists and does not invent a season until WW51.S5 is set
 const hook=ev(`(function(){
  const has=typeof WW51!=='undefined';
  const s5=has&&WW51.S5;
  return {has,s5:!!s5,idx:seasonIdx()};
 })()`);
 ok(hook.has&&!hook.s5&&hook.idx===3,'S5 hook is empty; no invented season (idx='+hook.idx+')');

 // pass screen renders (active and ended)
 const ui=ev(`(function(){
  try{
   S.storeStart=(typeof wwNow==='function'?wwNow():Date.now());
   checkSeason();openPass();
   const a=$('passSeason')&&$('passSeason').textContent||'';
   S.storeStart=S.storeStart-8*86400000;S.festShopStart=S.storeStart;
   checkSeason();renderPass();
   const b=$('passSeason')&&$('passSeason').textContent||'';
   return {a,b};
  }catch(e){return {err:String(e.stack||e)}}
 })()`);
 ok(!ui.err&&/Глубина/.test(ui.a)&&!/Летний парк/.test(ui.a),'pass screen (active): '+ui.a);
 ok(/Глубина/.test(ui.b)&&/новый сезон скоро/.test(ui.b)&&!/Летний парк/.test(ui.b),'pass screen (ended): '+ui.b);

 console.log('season_test done');
};
