// 5.2 checks: abilities of Чика/Бонни/Фокси, chapters, Храм gift, cells, persistence (node tools/p51/sim.js tools/p52/test52.js)
module.exports=(env)=>{const ev=env.ev;let F=0;const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c){F++;process.exitCode=1;console.log('     r=',JSON.stringify(r))}};
let r;const U=(n)=>`for(let i=0;i<${n};i++)ZK.updateGame(1/30);`;
const prep=`const G=ZK.G,k=G.you;if(globalThis.__c0){k.x=__c0[0];k.y=__c0[1]}k.c52aim=0;k.c52leap=0;k.c52rec=0;k.bot=false;for(const s of G.surv){s.bot=false;s.wantX=s.wantY=0;s.state='normal';s.hp=2;s.inv=0;s.act=null;s.x=k.x+900;s.y=k.y+900}k.powCd=k.powCd2=k.powCd3=k.powCd4=0;k.atkCd=0;k.stun=0;k.count=0;k.channel=0;k.carry=null;k.lunge=0;k.face=0;k.wantX=k.wantY=0;`;
const place=(i,dx)=>`(function(){const s=ZK.G.surv[${i}],k=ZK.G.you;s.x=k.x+${dx};s.y=k.y})()`;
function open(id){ev(`if(!S.unl.k.includes('${id}'))S.unl.k.push('${id}');S.sel.k='${id}'`);env.start({map:'pizza',role:'k',killer:id,diff:1});
 // a straight free corridor east of the killer
 ev(`(function(){const G=ZK.G,k=G.you;let best=null;for(let ty=2;ty<MH-2;ty++)for(let tx=2;tx<MW-14;tx++){let f=true;for(let d=-1;d<13&&f;d++)for(let e=-1;e<=1;e++)if(solidT(tx+d,ty+e)){f=false;break}if(f){best=[tx,ty];break}if(best)break}
  if(best){k.x=best[0]*32+16;k.y=best[1]*32+16}globalThis.__c0=[k.x,k.y]})()`);}
// ===== Чика =====
open('chica');ok(ev('ZK.G.you.ch.id')==='chica','playing Чика');
r=ev(`(function(){${prep}const s=G.surv[0];s.x=k.x+150;s.y=k.y;const v0=survSpeed(s);const t=killerPower(k);${U(20)}const on=!!c52CupOn(s);const v1=survSpeed(s);
 const again=killerPower(k);return {t,on,ratio:v1/v0,cd:k.powCd,again,main:k.c52main}})()`);
ok(r.t&&r.on&&Math.abs(r.ratio-0.9)<1e-9&&r.cd>10&&!r.again&&r.main===0,'«Кекс»: hits at 150 px, survivor ×'+r.ratio.toFixed(3)+', cd '+r.cd.toFixed(1)+', no 2nd throw before pickup');
r=ev(`(function(){const G=ZK.G,s=G.surv[0],o=G.surv[1];o.x=s.x+30;o.y=s.y;${U(36)}return {moved:!!c52CupOn(o),left:!c52CupOn(s)}})()`);
ok(r.moved&&r.left,'Кекс jumps to a nearby survivor without one');
r=ev(`(function(){const G=ZK.G,k=G.you;G.surv.forEach((s,i)=>{s.x=k.x+(i%2?-1:1)*(700+i*150);s.y=k.y+(i<2?600:-600)});${U(30*9)}const c=G.c52.cups[0];return {st:c&&c.st}})()`);
ok(r.st==='wander','after 8 s Кекс climbs off and wanders ('+r.st+')');
r=ev(`(function(){const G=ZK.G,k=G.you,c=G.c52.cups[0];c.x=k.x+10;c.y=k.y;const ctx=findInteractK(k);const p=c52PickCup(k,c,false);k.powCd=0;return {lab:ctx&&ctx.label,p,main:k.c52main,n:G.c52.cups.length,again:killerPower(k)}})()`);
ok(r.p&&r.main===1&&r.again,'pick up Кекс ('+r.lab+') → can throw again');
r=ev(`(function(){${prep}G.c52.cups.length=0;k.c52main=1;const v0=killerSpeed(k);const a=killerPower2(k);const v1=killerSpeed(k);const cd=k.powCd2;${U(30*5+3)}const v2=killerSpeed(k);k.c52pizza=0;const v3=killerSpeed(k);return {a,r:v1/v0,cd,back:v2/v3}})()`);
ok(r.a&&Math.abs(r.r-1.1)<1e-9&&r.cd===30&&Math.abs(r.back-1)<1e-9,'«Пицца!»: ×'+r.r.toFixed(3)+' for 5 s, cd 30');
r=ev(`(function(){${prep}G.c52.cups.length=0;k.c52main=1;k.c52extra=3;k.c52hunger=0;const v0=killerSpeed(k);const a=killerPower3(k);const v1=killerSpeed(k);const cd=k.powCd3;
 let n=0;for(let i=0;i<4;i++){k.powCd=0;if(killerPower(k))n++;${U(30)}}const aura=G.surv.every(s=>s.revealT>0||s.state!=='normal');return {a,r:v1/v0,cd,n,cups:G.c52.cups.length,extra:k.c52extra,aura}})()`);
ok(r.a&&Math.abs(r.r-1.2)<1e-9&&r.cd===60&&r.n===4&&r.cups===4&&r.extra===0&&r.aura,'«Время играть!»: ×'+r.r.toFixed(3)+', cd 60, main + 3 extra cupcakes = '+r.cups+' on map (max 4), auras on');
r=ev(`(function(){const G=ZK.G,k=G.you;k.powCd=0;k.c52main=1;const t=killerPower(k);return {t,cups:G.c52.cups.length}})()`);
ok(!r.t&&r.cups===4,'no 5th cupcake (map limit 4)');
r=ev(`(function(){const G=ZK.G,k=G.you;${U(30*16)}k.powCd3=0;for(const c of G.c52.cups.filter(c=>c.extra).slice(0,2))c52PickCup(k,c,false);const a=killerPower3(k);const ok3=k.c52xok;k.c52play=0;
 for(const c of G.c52.cups.slice())c52PickCup(k,c,false);k.powCd3=0;k.c52hunger=3;const v0=(k.c52play=0,killerSpeed(k));const b=killerPower3(k);const v1=killerSpeed(k);
 const g=G.gens.filter(g=>!g.done).sort((a,b)=>dist(a,k)-dist(b,k))[0];const t0=k.c52play;k.powCd=0;killerPower(k);const c=G.c52.cups[G.c52.cups.length-1];c.st='ground';c.x=k.x;c.y=k.y;const e=c52PickCup(k,c,true);
 return {ok3,xok:k.c52xok,r:v1/v0,ext:k.c52play-t0,blk:g&&g.c52block,eatLeft:k.c52eat}})()`);
ok(r.ok3===0,'«Время играть!» again without all 3 picked up: extras locked');
ok(Math.abs(r.r-1.25)<1e-9&&r.ext>9.9&&r.blk===10&&r.eatLeft===2,'«Голод» (3 очка): ×'+r.r.toFixed(3)+', eaten cupcake +'+r.ext.toFixed(1)+' s, nearest generator blocked '+r.blk+' s, eats left '+r.eatLeft);
r=ev(`(function(){const G=ZK.G,g=G.gens.find(g=>g.c52block>0);const p0=g.prog;genAddProgress(g,0.2,G.surv[0]);return {same:g.prog===p0}})()`);
ok(r.same,'blocked generator takes no progress');
r=ev(`(function(){const G=ZK.G,k=G.you;G.power=true;G.gensDone=G.gensNeed;k.c52eat=1;k.c52play=5;k.c52main=0;const c={st:'ground',x:k.x,y:k.y,by:k,extra:false,id:99,t:0,jumpT:9};G.c52.cups.push(c);c.x=k.x;c.y=k.y;c52PickCup(k,c,true);return {eb:G.c52.exitBlock}})()`);
ok(r.eb===10,'all generators done: eaten cupcake blocks the exit 10 s');
// ===== Бонни =====
open('bonnie');ok(ev('ZK.G.you.ch.id')==='bonnie','playing Бонни');
r=ev(`(function(){${prep}const s=G.surv[0];const v0=survSpeed(s);const a=killerPower(k);const v1=survSpeed(s);s.hp=1;s.c52hp0=1;s.c52st0='normal';const it=revive.length;s.hp=2;${U(1)}return {a,r:v1/v0,cd:k.powCd,hp:s.hp,nh:c52NoHeal(s)}})()`);
ok(r.a&&Math.abs(r.r-0.82)<1e-9&&r.cd>39.9&&r.nh,'«Рев»: survivors ×'+r.r.toFixed(3)+' and anti-heal 10 s, cd 40 (chosen)');
r=ev(`(function(){const G=ZK.G,s=G.surv[0];s.hp=1;s.item={type:'med'};const u=useItem(s);const blocked=u===false&&s.hp===1;${U(30*10)}const u2=useItem(s);return {blocked,u2,after:s.hp,item:s.item&&s.item.type}})()`);
ok(r.blocked&&r.u2!==false,'anti-heal holds during «Рев», healing works after');
r=ev(`(function(){${prep}const v0=killerSpeed(k);const a=killerPower2(k);const v1=killerSpeed(k);return {a,r:v1/v0,cd:k.powCd2,d:G.c52.dark}})()`);
ok(r.a&&Math.abs(r.r-1.1)<1e-9&&r.cd===45&&r.d===10,'«Я покажу вам…»: Бонни ×'+r.r.toFixed(3)+', survivors\' dark world 10 s, cd 45 (chosen)');
r=ev(`(function(){const G=ZK.G,k=G.you;${U(30*11)}k.c52dark=0;const v0=killerSpeed(k);const a=killerPower3(k);${U(30*5)}const v5=killerSpeed(k);${U(30*20)}const v25=killerSpeed(k);stunKiller(k,2);const st=k.stun;return {a,r5:v5/v0,r25:v25/v0,st}})()`);
ok(r.a&&Math.abs(r.r5-1.05)<0.006&&Math.abs(r.r25-1.2)<1e-9&&!(r.st>0),'«Я заберу…»: ramps ×'+r.r5.toFixed(3)+' at 5 s, max ×'+r.r25.toFixed(3)+', cannot be stunned');
r=ev(`(function(){const G=ZK.G,k=G.you,s=G.surv[0];s.state='normal';s.hp=2;s.inv=0;s.x=k.x+26;s.y=k.y;k.face=0;k.atkCd=0;const a=killerAttack(k);${U(2)}return {a,hp:s.hp,bl:s.c52blind,g:k.c52grab}})()`);
ok(r.a&&r.hp===1&&r.bl>5&&r.g===0,'grab hit on a healthy survivor: hit + blind '+(r.bl||0).toFixed(1)+' s, ability ends');
r=ev(`(function(){const G=ZK.G,k=G.you,s=G.surv[0];${U(30*7)}s.inv=0;s.state='normal';s.hp=1;k.c52grab=0;k.atkCd=0;k.wipe=0;k.lunge=0;k.x=s.x-200;killerPower3(k);k.x=s.x-26;k.y=s.y;k.face=0;killerAttack(k);${U(2)}
 const st=s.state,nr=s.c52nr;const o=G.surv[1];o.state='normal';o.x=s.x+10;o.y=s.y;startAct(o,'revive',s);const act=o.act&&o.act.type;return {st,nr,act}})()`);
ok(r.st==='downed'&&r.nr===1&&r.act!=='revive','grab hit on an injured survivor: downed and teammates cannot revive');
r=ev(`(function(){${prep}G.c52.arms.length=0;const s=G.surv[0];s.x=k.x+150;s.y=k.y;s.hp=2;const v0=survSpeed(s);const a=killerPower4(k);${U(15)}const on=!!c52ArmOn(s);const A=c52ArmOn(s);const v1=survSpeed(s);A.st='x';const v0b=survSpeed(s);A.st='cling';const hp=s.hp;
 const g=killerPower3(k);k.x=s.x+700;const o=G.surv[1];o.bot=true;s.bot=false;o.x=s.x+20;o.y=s.y;const ctx=findInteractS(o);doInteractS(o,ctx);${U(30*4+6)}return {a,on,hp,r:v1/v0b,g,lab:ctx&&ctx.label,off:!c52ArmOn(s),cd:k.powCd4,arm:k.c52arm}})()`);
ok(r.a&&r.on&&r.hp===1&&Math.abs(r.r-0.85)<1e-9,'«Запчасть»: hit, arm clings, survivor ×'+r.r.toFixed(3));
ok(!r.g&&r.arm===0,'without the arm «Я заберу…» is unavailable');
ok(r.off&&r.lab,'teammate removes the arm in 4 s ('+r.lab+')');
r=ev(`(function(){const G=ZK.G,k=G.you;${U(30*17)}return {arm:k.c52arm}})()`);
ok(r.arm===1,'arm returns after 20 s; cd 30 (chosen)');
// ===== Фокси =====
open('foxy');ok(ev('ZK.G.you.ch.id')==='foxy'&&ev('!!KMAP.foxy.beta'),'playing Фокси (BETA)');
r=ev(`(function(){${prep}const s=G.surv[0];s.x=k.x+170;s.y=k.y;const a=killerPower(k);${U(30)}return {a,hp:s.hp,cd:k.powCd}})()`);
ok(r.a&&r.hp===1&&r.cd>13,'«Прыжок»: aim 0.5 s then leap hits at 170 px, cd 15');
r=ev(`(function(){${prep}const a=killerPower(k);${U(30)}return {a,rec:k.c52rec}})()`);
ok(r.a&&r.rec>1,'missed leap: 2 s recovery');
r=ev(`(function(){${prep}k.c52rec=0;const v0=killerSpeed(k);const a=killerPower2(k);const v1=killerSpeed(k);const cd=k.powCd2;const s=G.surv[0];s.x=k.x+170;s.y=k.y;killerPower(k);const aim=k.c52aim;${U(30)}return {a,r:v1/v0,cd,aim,cd2:k.powCd2,hp:s.hp}})()`);
ok(r.a&&Math.abs(r.r-1.5)<1e-9&&r.cd===30&&r.aim===0&&r.hp===1,'«Бег»: ×'+r.r.toFixed(3)+', cd 30, leap straight from the run');
ok(Math.abs(r.cd2-(30-1-5))<0.1,'«Пират»: hit leap cuts «Бег» cd by 5 s ('+r.cd2.toFixed(1)+')');
r=ev(`(function(){${prep}const s=G.surv[0];s.x=k.x+280;s.y=k.y;const a=killerPower3(k);${U(30)}const d=dist(s,k);const v1=survSpeed(s);const h=s.c52hook;s.c52hook=0;const v0=survSpeed(s);s.c52hook=h;return {a,d,r:v1/v0,cd:k.powCd3}})()`);
ok(r.a&&r.d<200&&Math.abs(r.r-0.85)<1e-9&&r.cd>23,'«Крюк»: hooked at 280 px, pulled to '+r.d.toFixed(0)+' px (−3 m), ×'+r.r.toFixed(3)+', cd 25');
// ===== chapters / temple / cells / persistence =====
ev(`(function(){const V=V52();V.cells=0;V.chap=[];V.temple=0;S.unl.k=S.unl.k.filter(x=>!['chica','bonnie','foxy','freddy','echo','jester','michael','krik'].includes(x));S.unl.h=S.unl.h.filter(x=>!['arthur','jason'].includes(x));S.own.skins=S.own.skins.filter(x=>x!=='x_jason_water');save()})()`);
r=ev(`JSON.stringify(c52BuyChapter('fnaf'))`);ok(JSON.parse(r).why==='cells','chapter with 0 клеток refused: '+r);
r=ev(`(function(){const V=V52();V.cells=125;S.unl.k.push('freddy');const c0=S.coins;const r=c52BuyChapter('fnaf');return {ok:r.ok,got:r.got.map(x=>x.kch||('c'+x.c)).join(),cells:V.cells,dc:S.coins-c0,has:['chica','bonnie','foxy','freddy'].every(x=>S.unl.k.includes(x))}})()`);
ok(r.ok&&r.got==='chica,bonnie,foxy,c500'&&r.cells===5&&r.dc===500&&r.has,'«Freddy Fazber Pizza 🍕!» 120: got '+r.got+' (Freddy already owned → nothing extra), клетки left '+r.cells);
r=ev(`(function(){V52().cells=500;return c52BuyChapter('fnaf').why})()`);ok(r==='owned','same chapter cannot be bought twice');
r=ev(`(function(){const V=V52();V.cells=60;const c0=S.coins;const r=c52BuyChapter(WW52.CHAPTERS[3].id);return {ok:r.ok,dc:S.coins-c0,j:S.unl.h.includes('jason'),sk:S.own.skins.includes('x_jason_water'),cells:V.cells}})()`);
ok(r.ok&&r.dc===1000&&r.j&&r.sk&&r.cells===0,'«Кристалл Лейк» 60: Джейсон + «Водный Джейсон» + 1000 монет');
r=ev(`(function(){const V=V52();V.cells=90;const r=c52BuyChapter(WW52.CHAPTERS[2].id);return {ok:r.ok,got:r.got.map(x=>x.ch||x.kch).join()}})()`);
ok(r.ok&&r.got==='michael,krik','«Halloween» 90 with Джейсон owned: got '+r.got);
r=ev(`(function(){const c0=S.coins;const a=c52TempleGift();const b=c52TempleGift();return {a,b,dc:S.coins-c0,bd:S.own.badges.includes('b_c52keeper')}})()`);
ok(r.a&&!r.b&&r.dc===100&&r.bd,'Храм тайн gift once: +100 монет and badge «Хранитель тайн»');
r=ev(`(function(){const V=V52();V.cells=0;const q=S.stats.questsDone||0;S.stats.questsDone=q+2;save();const a=V.cells;
 const se=String(S.pass.season);V.passAw[se]=Math.floor(passTier()/10)-1;save();const b=V.cells-a;c52EventQuest();const c=V.cells-a-b;
 return {a,b,c}})()`);
ok(r.a===6&&r.b===5&&r.c===10,'клетки: 2 daily quests +'+r.a+', 10 pass levels +'+r.b+', event quest +'+r.c);
r=ev(`(function(){const V=V52();const c0=V.cells;ZK.G&&(ZK.G.over=false);const G=ZK.G;G.role='k';G.surrender=false;for(const s of G.surv)s.state='dead';const w=c52RoundWon();endRound();return {w,d:V52().cells-c0}})()`);
ok(r.w&&r.d===1,'match win +1 клетка');
r=ev(`(function(){const V=V52();const snap=JSON.stringify({c:V.cells,ch:V.chap,t:V.temple});save();loadSave();S.v52=(rawSave()||{}).v52;const W=V52();return {a:snap,b:JSON.stringify({c:W.cells,ch:W.chap,t:W.temple}),cd:S.unl.k.includes('chica')}})()`);
ok(r.a===r.b&&r.cd,'save → load keeps клетки, chapters, temple flag, unlocked killers: '+r.b);
console.log(F?('FAILED '+F):'ALL OK');}
