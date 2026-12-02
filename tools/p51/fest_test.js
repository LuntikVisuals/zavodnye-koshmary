// Carnival shop skins: 30-day timer, «скоро уберут» badge, leave the shop after 30 days, owners keep them.
module.exports=(env)=>{
 const ev=env.ev;
 const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c)process.exitCode=1};

 const n0=ev(`(function(){
  WWFest.ensure();
  const all=Object.values(SKINS).filter(WWFest.skin);
  const vis=all.filter(s=>chVisible(s.ch));
  const sh=Object.values(SKINS).filter(s=>s.src==='shop'&&s.fx==='shadow'&&chVisible(s.ch));
  return {n:all.length,vis:vis.length,src:all.every(s=>s.src==='shop'),start:S.festShopStart,open:WWFest.open(),left:WWFest.left(),shadow:sh.length};
 })()`);
 ok(n0.n>=10&&n0.src,'carnival shop skins exist: '+n0.n+' (visible '+n0.vis+')');
 ok(n0.shadow>0,'shadow shop skins exist (not festive): '+n0.shadow);
 ok(n0.start>0&&n0.open&&n0.left>29*86400000&&n0.left<=30*86400000,
    'first-launch timer ~30d (left='+Math.round(n0.left/86400000)+'d start='+n0.start+')');

 const pool=ev(`(function(){
  const p=shopPool();
  return {carn:p.filter(o=>o.sk&&WWFest.skin(SKINS[o.sk])).length,sh:p.filter(o=>o.sk&&SKINS[o.sk]&&SKINS[o.sk].fx==='shadow').length};
 })()`);
 ok(pool.carn>=10,'shop pool lists carnival skins while open: '+pool.carn+' (tab vis '+n0.vis+')');
 ok(pool.sh>=10,'shadow skins stay in the pool: '+pool.sh);

 const ui=ev(`(function(){
  try{
   shopTab='skins';setMode('shop');renderShop();
   const g=$('shopGrid');
   const fest=[...g.querySelectorAll('.it[data-fest]')];
   const badge=fest.filter(d=>/скоро уберут/.test(d.textContent||'')).length;
   const banner=[...g.querySelectorAll('.festBanner')].length;
   return {n:fest.length,badge,banner,tab:shopTab};
  }catch(e){return {err:String(e.stack||e)}}
 })()`);
 ok(!ui.err,'skins tab renders: '+(ui.err||'ok'));
 ok(ui.n===n0.vis&&ui.badge===n0.vis&&ui.banner===1,'badge + countdown on every visible carnival card ('+ui.n+' cards, banner='+ui.banner+')');

 // clock-forward: 31 days after store start
 const gone=ev(`(function(){
  const now=(typeof wwNow==='function'?wwNow():Date.now());
  S.festShopStart=now-31*86400000;
  const p=shopPool();
  shopTab='skins';renderShop();
  const g=$('shopGrid');
  const fest=g?g.querySelectorAll('.it[data-fest]').length:-1;
  const carnNames=[...(g?g.querySelectorAll('.it'):[])].filter(d=>/Карнавал/.test(d.textContent||'')).length;
  const sh=p.filter(o=>o.sk&&SKINS[o.sk]&&SKINS[o.sk].fx==='shadow').length;
  return {open:WWFest.open(),left:WWFest.left(),pool:p.filter(o=>o.sk&&WWFest.skin(SKINS[o.sk])).length,fest,carnNames,sh,start:S.festShopStart};
 })()`);
 ok(!gone.open&&gone.left===0&&gone.pool===0,'clock-forward 31d: carnival skins leave the shop pool');
 ok(gone.fest===0&&gone.carnNames===0,'clock-forward 31d: no carnival cards in the skins tab');
 ok(gone.sh===pool.sh,'clock-forward 31d: shadow skins still for sale ('+gone.sh+', was '+pool.sh+')');

 // owners keep the skin and can still equip it
 const keep=ev(`(function(){
  const s=Object.values(SKINS).find(x=>WWFest.skin(x)&&chVisible(x.ch));
  if(!S.own.skins.includes(s.id))S.own.skins.push(s.id);
  S.festShopStart=(typeof wwNow==='function'?wwNow():Date.now())-31*86400000;
  if(!$('skRow')){const d=document.createElement('div');d.id='skRow';document.body.appendChild(d)}
  fillSkinRow(s.ch,s.side==='h'?'s':s.side);
  const row=$('skRow');
  const labs=row?[...row.querySelectorAll('.sk')].map(d=>(d.textContent||'').trim()):[];
  const shown=labs.filter(t=>t.indexOf('Карнавал')>=0).length;
  return {id:s.id,ch:s.ch,own:S.own.skins.includes(s.id),open:WWFest.open(),shown,n:labs.length};
 })()`);
 ok(keep.own&&!keep.open,'owner keeps '+keep.id+' after expiry');
 ok(keep.shown===1,'skin row still shows the owned carnival skin (shown='+keep.shown+', cells='+keep.n+')');

 // buy is blocked after expiry (bypass confirmBox; the wrap should reject first)
 const buy=ev(`(function(){
  const s=Object.values(SKINS).find(x=>WWFest.skin(x)&&chVisible(x.ch)&&!S.own.skins.includes(x.id));
  S.festShopStart=(typeof wwNow==='function'?wwNow():Date.now())-31*86400000;
  S.coins=99999;
  const _cb=confirmBox;let asked=0;confirmBox=function(t,yes){asked++;if(yes)yes()};
  try{buyCoins({sk:s.id},s.price)}finally{confirmBox=_cb}
  return {id:s.id,bought:S.own.skins.includes(s.id),asked,coins:S.coins};
 })()`);
 ok(!buy.bought&&buy.asked===0&&buy.coins===99999,'cannot buy a carnival skin after it left the shop');

 // while the timer is running, a purchase still works
 const buyOk=ev(`(function(){
  const now=(typeof wwNow==='function'?wwNow():Date.now());
  S.festShopStart=now;
  const s=Object.values(SKINS).find(x=>WWFest.skin(x)&&chVisible(x.ch)&&!S.own.skins.includes(x.id));
  S.coins=99999;
  const _cb=confirmBox;confirmBox=function(t,yes){if(yes)yes()};
  try{buyCoins({sk:s.id},s.price)}finally{confirmBox=_cb}
  return {id:s.id,bought:S.own.skins.includes(s.id),coins:S.coins,price:s.price,open:WWFest.open()};
 })()`);
 ok(buyOk.open&&buyOk.bought&&buyOk.coins===99999-buyOk.price,'purchase works while the timer is running ('+buyOk.id+')');

 // start date is written into the save
 const persist=ev(`(function(){
  S.festShopStart=1234567890000;save();
  const raw=JSON.parse(localStorage.getItem(SKEY));
  return {v:raw&&raw.festShopStart};
 })()`);
 ok(persist.v===1234567890000,'store start date is stored in the save');

 console.log('fest_test done');
};
