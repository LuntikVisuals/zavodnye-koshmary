// generator rework checks: human hold-repair + minigame result paths, killer break, bot rolls
module.exports=(env)=>{const ev=env.ev;const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c)process.exitCode=1};
env.start({map:'pizza',role:'s',killer:'chorist',diff:1});
ev(`(function(){const G=ZK.G;G.you.bot=false;for(const k of G.killers){k.x=60;k.y=60;k.gone=true}})()`);
// put the player next to gen 0 and start repairing
const r1=ev(`(function(){const G=ZK.G,y=G.you,g=G.gens[0];const sp=repairSpot(g,y);y.x=sp.x;y.y=sp.y;g.prog=0;delete g.wwNextMg;const c=findInteractS(y);doInteractS(y,c);return {ctx:c&&c.type,act:y.act&&y.act.type,next:g.wwNextMg}})()`);
ok(r1.ctx==='gen'&&r1.act==='wwrep'&&r1.next>0.17&&r1.next<0.39,'hold repair starts, next mini-game at '+(r1.next||0).toFixed(3));
// hold the button for a while (simulate IN.btn.act)
const r2=ev(`(function(){const G=ZK.G,y=G.you,g=G.gens[0];IN.btn.act=true;let t=0,mg=null;for(let i=0;i<2000&&!MG;i++){ZK.updateGame(1/30);t+=1/30}IN.btn.act=false;return {t:+t.toFixed(1),mg:!!MG,ww:MG&&MG.ww51,prog:+g.prog.toFixed(3),act:!!y.act,type:MG&&MG.type}})()`);
ok(r2.mg&&r2.ww&&!r2.act,'mini-game popped after '+r2.t+' s of holding at prog '+r2.prog+' ('+r2.type+')');
const r3=ev(`(function(){const g=ZK.G.gens[0];const p0=g.prog;closeMinigame('success');return {d:+(g.prog-p0).toFixed(3),mg:!!MG}})()`);
ok(Math.abs(r3.d-0.05)<1e-6&&!r3.mg,'success = +5% (got '+r3.d+')');
const r4=ev(`(function(){const G=ZK.G,y=G.you,g=G.gens[0];g.prog=0.62;openMinigame(g.mgNext,g);MG.ww51=true;const n0=G.noises?G.noises.length:0;closeMinigame('fail');return {p:+g.prog.toFixed(3)}})()`);
ok(Math.abs(r4.p-0.59)<1e-6,'fail = -3% (0.62 -> '+r4.p+')');
const r5=ev(`(function(){const G=ZK.G,g=G.gens[0];g.prog=0.51;openMinigame(g.mgNext,g);MG.ww51=true;closeMinigame('fail');return +g.prog.toFixed(3)})()`);
ok(r5===0.5,'fail never below a finished half (0.51 -> '+r5+')');
const r6=ev(`(function(){const G=ZK.G,g=G.gens[0];g.prog=0.3;openMinigame(g.mgNext,g);MG.ww51=true;closeMinigame('cancel');return +g.prog.toFixed(3)})()`);
ok(r6===0.3,'cancel = no change');
// releasing the button stops the repair
const r7=ev(`(function(){const G=ZK.G,y=G.you,g=G.gens[0];g.prog=0.3;g.wwNextMg=0.9;doInteractS(y,findInteractS(y));IN.btn.act=true;ZK.updateGame(1/30);const a=!!y.act;IN.btn.act=false;ZK.updateGame(1/30);return {a,b:!!y.act,p:+g.prog.toFixed(4)}})()`);
ok(r7.a&&!r7.b,'release stops repairing');
// killer breaks the generator
const r8=ev(`(function(){const G=ZK.G,k=G.killers[0],g=G.gens[1];k.gone=false;g.prog=0.4;g.wwBrokeT=undefined;k.x=g.x;k.y=g.y+34;k.atkCd=0;const c=findInteractK(k);doInteractK(k,c);const p1=+g.prog.toFixed(3);k.atkCd=0;doInteractK(k,findInteractK(k)||{type:'genbreak',o:g});return {c:c&&c.type,p1,p2:+g.prog.toFixed(3)}})()`);
ok(r8.c==='genbreak'&&r8.p1===0.3&&r8.p2===0.3,'killer break -10%, then cooldown (0.4 -> '+r8.p1+' -> '+r8.p2+')');
const r9=ev(`(function(){const G=ZK.G,k=G.killers[0],g=G.gens[2];g.prog=0.55;g.wwBrokeT=undefined;k.atkCd=0;wwBreakGen(k,g);return +g.prog.toFixed(3)})()`);
ok(r9===0.5,'break never below a finished half (0.55 -> '+r9+')');
const r10=ev(`(function(){const G=ZK.G,k=G.killers[0],g=G.gens[3];g.prog=0.02;g.wwBrokeT=undefined;k.atkCd=0;return wwBreakGen(k,g)})()`);
ok(r10===false,'nothing to break below 5%');
// render a frame with a broken/smoking generator, no errors
const r11=ev(`(function(){try{ZK.renderGame(1/30);return 'ok'}catch(e){return String(e.stack||e)}})()`);ok(r11==='ok','render ok '+(r11==='ok'?'':r11));
env.ev('__T.finish()');
// bots: full rounds, count killer breaks and bot mini-game rolls
env.ev(`__gs={br:0,win:0,blow:0};{const a=wwBreakGen;wwBreakGen=function(){const r=a.apply(this,arguments);if(r)__gs.br++;return r}}{const b=wwGenWin;wwGenWin=function(){__gs.win++;return b.apply(this,arguments)}}{const c=wwGenBlow;wwGenBlow=function(){__gs.blow++;return c.apply(this,arguments)}}`);
for(const map of ['pizza','park','anime','winslow','aqua']){env.start({map,role:'s',killer:'chorist',diff:1});let st;for(let i=0;i<14000;i+=2000){st=env.step(2000,0);if(st.over||st.errs.length)break}ok(!st.errs.length,map+' bot round ok t='+st.t+' gens '+st.gd+'/'+st.gn+' '+JSON.stringify(env.ev('__gs')));env.ev('__T.finish()')}
};
