// «Рыцарь» + King tasks + roses checks (node tools/p51/sim.js tools/p51/knight_test.js)
module.exports=(env)=>{const ev=env.ev;const ok=(c,m)=>{console.log((c?'OK  ':'FAIL')+' '+m);if(!c)process.exitCode=1};
const U=(n)=>`for(let i=0;i<${n};i++)ZK.updateGame(1/30);`;
ev(`if(!S.unl.k.includes('knight'))S.unl.k.push('knight');S.sel.k='knight'`);env.start({map:'castle',role:'k',killer:'knight',diff:1});
ok(ev('ZK.G.you.ch.id')==='knight','playing the Knight');
ev(`(function(){const G=ZK.G;const k=G.you;k.bot=false;for(const s of G.surv){s.bot=false;s.x=60*32;s.y=37*32;s.wantX=s.wantY=0}k.x=20*32+16;k.y=30.5*32;k.face=0;k.powCd=0;k.powCd2=0;k.powCd3=0;k.atkCd=0})()`);
// 1 dash
const d1=ev(`(function(){const G=ZK.G,k=G.you,s=G.surv[0];s.x=k.x+110;s.y=k.y;s.hp=2;s.inv=0;s.state='normal';const r=killerPower(k);const l=k.lunge;IN.mx=1;IN.my=0;${U(30)}IN.mx=0;return {r,l,hp:s.hp,cd:k.powCd,sl:k.k51slash>0||k.k51dash<=0}})()`);
ok(d1.r&&Math.abs(d1.l-0.45)<1e-9&&d1.hp===1&&d1.cd>18,'«Голову с плеч!» dash reaches and hits a survivor 110 px ahead (hp 2→'+d1.hp+'), cd '+d1.cd.toFixed(1));
// 2 rage speed
const d2=ev(`(function(){const G=ZK.G,k=G.you;k.atkCd=0;k.wipe=0;k.lunge=0;k.k51rage=0;const v0=killerSpeed(k);const r=killerPower2(k);const v1=killerSpeed(k);return {r,ratio:v1/v0,cd:k.powCd2,t:k.k51rage}})()`);
ok(d2.r&&Math.abs(d2.ratio-1.15)<1e-9&&d2.cd===30&&d2.t===20,'«Взгляд силы»: speed ×'+d2.ratio.toFixed(3)+', 20 s, cd 30');
// 3 rage: recovery after a hit 6 % shorter
const d3=ev(`(function(){const G=ZK.G,k=G.you,s=G.surv[1];k.atkCd=0;k.wipe=0;k.lunge=0;k.k51pa=0;k.k51pw=0;s.state='normal';s.hp=2;s.inv=0;s.x=k.x+30;s.y=k.y;k.face=0;const r=killerAttack(k);${U(1)}return {r,hp:s.hp,cd:k.atkCd,w:k.wipe}})()`);
ok(d3.r&&d3.hp===1&&Math.abs(d3.cd-(1.5-1/30)*0.94)<0.04,'rage hit recovery atkCd '+d3.cd.toFixed(3)+' (normal ≈1.47, ×0.94)');
// 4 flags (all 3 types, Максим 18.11)
const d4=ev(`(function(){const G=ZK.G,k=G.you;k.carry=null;k.k51rage=0;k.stun=0;G.k51.flags.length=0;G.k51.lock={};k.powCd3=0;for(const s of G.surv){s.x=60*32;s.y=37*32}
 const r=killerPower3(k);${U(60)}const n1=G.k51.flags.length,t1=G.k51.flags[0]&&G.k51.flags[0].type;${U(40)}
 const v=killerSpeed(k);k.x+=2000;const v0=killerSpeed(k);k.x-=2000;
 const f=G.k51.flags[0],s0=G.surv[0],s1=G.surv[1];s0.state=s1.state='normal';s0.x=f.x+20;s0.y=f.y;const v1=killerSpeed(k);s1.x=f.x-20;s1.y=f.y;const v2=killerSpeed(k);
 s0.x=s1.x=60*32;s0.y=s1.y=37*32;
 k.powCd3=0;killerPower3(k);${U(95)};k.powCd3=0;killerPower3(k);${U(95)};const n3=G.k51.flags.length;k.powCd3=0;const r4=killerPower3(k);
 return {r,n1,t1,ratio:v/v0,r1:v1/v0,r2:v2/v0,n3,r4,types:G.k51.flags.map(f=>f.type).join()}})()`);
ok(d4.r&&d4.n1===0&&d4.t1===undefined,'flag not planted before 3 s');
ok(d4.n3===3&&d4.types==='speed,hit,cd','all 3 flags planted: '+d4.types);
ok(Math.abs(d4.ratio-1.05)<1e-9&&Math.abs(d4.r1-1.08)<1e-9&&Math.abs(d4.r2-1.11)<1e-9,'first flag: Knight ×'+d4.ratio.toFixed(3)+' empty, ×'+d4.r1.toFixed(3)+' with 1 survivor, ×'+d4.r2.toFixed(3)+' with 2');
ok(d4.r4===false,'no fourth flag: each type once');
// 5 stamina transfers to the Knight (first flag)
const d5=ev(`(function(){const G=ZK.G,s=G.surv[2],f=G.k51.flags.find(f=>f.type==='speed');s.state='normal';s.stamina=1;s.exhausted=false;s.sprint=false;s.moving=false;s.wantX=s.wantY=0;s.x=f.x+8;s.y=f.y;s.act=null;
 ${U(30)}const inF=s.stamina,ex=1-1/(WW51.KNIGHT.flagSteal*Math.max(0.2,s.ch.sta));s.x=55*32;s.y=17*32;s.stamina=1;s.exhausted=false;${U(30)}return {inF,out:s.stamina,ex,sta:s.ch.sta}})()`);
ok(Math.abs(d5.inF-d5.ex)<0.03&&Math.abs(d5.out-1)<0.03,'first flag steals stamina in 12 s (1 s in-flag → '+d5.inF.toFixed(3)+', expect '+d5.ex.toFixed(3)+'; outside stays '+d5.out.toFixed(3)+')');
// 5b hit flag: recovery 2 %, then 7 % when the generators are done
const d5b=ev(`(function(){const G=ZK.G,k=G.you,s=G.surv[1],f=G.k51.flags.find(f=>f.type==='hit');
 const hit=(open)=>{k.k51rage=0;k.atkCd=0;k.wipe=0;k.k51pa=0;k.k51pw=0;k.lunge=0;k.stun=0;G.power=open;G.gensDone=open?G.gensNeed:0;s.state='normal';s.hp=2;s.inv=0;s.x=k.x+28;s.y=k.y;k.face=0;const r=killerAttack(k);${U(1)}return {r,hp:s.hp,cd:k.atkCd}};
 k.x=f.x;k.y=f.y;const a=hit(false);const b=hit(true);k.x=55*32;k.y=17*32;const c=hit(false);return {a,b,c}})()`);
ok(d5b.a.hp===1&&Math.abs(d5b.a.cd/d5b.c.cd-0.98)<0.03&&Math.abs(d5b.b.cd/d5b.c.cd-0.93)<0.03,'second flag: hits ×'+(d5b.a.cd/d5b.c.cd).toFixed(3)+' (2 %), ×'+(d5b.b.cd/d5b.c.cd).toFixed(3)+' after the generators (7 %)');
// 5c recharge flag
const d5c=ev(`(function(){const G=ZK.G,k=G.you,f=G.k51.flags.find(f=>f.type==='cd');k.powCd=10;k.powCd2=10;k.powCd3=10;k.x=f.x;k.y=f.y;${U(30)}const a={a:k.powCd,b:k.powCd2,c:k.powCd3};k.powCd=10;k.powCd2=10;k.powCd3=10;k.x=55*32;k.y=17*32;${U(30)}return {a,b:{a:k.powCd,b:k.powCd2,c:k.powCd3}}})()`);
ok(Math.abs((10-d5c.a.a)/(10-d5c.b.a)-1.05)<0.04,'third flag: abilities recharge ×'+((10-d5c.a.a)/(10-d5c.b.a)).toFixed(3)+' (5 % faster)');
// 6 break
const d6=ev(`(function(){const G=ZK.G,s=G.surv[3],f=G.k51.flags.find(f=>f.type==='speed');s.state='normal';s.x=f.x+20;s.y=f.y;const c=findInteractS(s);doInteractS(s,c);let t=0;while(s.act&&t<10){updateAct(s,1/30);t+=1/30}
 const k=G.you;k.powCd3=0;const nf=k51NextFlag();return {c:c&&c.type,t:+t.toFixed(2),n:G.k51.flags.length,lock:G.k51.lock.speed,nf:nf&&nf.id}})()`);
ok(d6.c==='k51flag'&&Math.abs(d6.t-6)<0.05&&d6.n===2&&d6.lock===30&&!d6.nf,'survivor breaks a flag in '+d6.t+' s; speed type locked 30 s');
const d6b=ev(`(function(){${U(905)}const nf=k51NextFlag();return nf&&nf.id})()`);
ok(d6b==='speed','after 30 s the speed flag can be planted again');
// 6c nyan tribute trail during rage (visual only)
const d6c=ev(`(function(){const G=ZK.G,k=G.you;k.x=20*32+16;k.y=30.5*32;k.k51rage=5;k.k51trail=[];IN.mx=1;IN.my=0;${U(30)}IN.mx=0;const n=k.k51trail.length;k.k51rage=0;${U(30)}return {n,m:k.k51trail.length,f:typeof k51RageJingle}})()`);
ok(d6c.n>=8&&d6c.m===0&&d6c.f==='function','rage rainbow trail '+d6c.n+' segments, fades after rage; jingle present');
// 7 kill with blood
const d7=ev(`(function(){const G=ZK.G,s=G.surv[0];s.state='stage';const b0=G.k51.blood.length;elimSurv(s,'stage');return {b:G.k51.blood.length-b0,fx:G.fx.some(f=>f.type==='k51kill')}})()`);
ok(d7.b===1&&d7.fx,'kill on the cage stage leaves blood + kill animation');
ev('__T.finish()');
// ---- King tasks (survivor)
env.start({map:'castle',role:'s',killer:'knight',diff:1});
ev(`(function(){const G=ZK.G;G.you.bot=false;for(const k of G.killers){k.x=60*32;k.y=2*32;k.gone=true}for(const s of G.surv)if(s!==G.you){s.bot=false;s.x=60*32;s.y=37*32}V51().roses=0})()`);
const t0=ev(`(function(){${U(2)}const T=ZK.G.k51.tasks;return T.map(t=>t.s===ZK.G.you?t.id+':'+t.t.toFixed(0):'bot:'+t.s.ch.id).join()})()`);
ok(/^(goblet|torches|bow|winch|escort):90$/.test(t0),'one random King task for the player, 90 s ('+t0+')');
const run=(id,body)=>ev(`(function(){const G=ZK.G,y=G.you,K=MAPDEF.KING,T=G.k51.tasks.find(t=>t.s===y);T.id='${id}';T.done=false;T.fail=false;T.t=90;T.lit=[];T.goblet=false;y.state='normal';y.act=null;
 const go=(p)=>{y.x=p[0]*32+16;y.y=p[1]*32+16};const hold=()=>{const c=findInteractS(y);if(!c)return 'none';doInteractS(y,c);let t=0;while(y.act&&t<20){updateAct(y,1/30);t+=1/30}return c.type+'@'+t.toFixed(1)};
 const P=G.k51.princess;${body};return {done:T.done,r:V51().roses,log}})()`);
let r=run('bow',`go([K.throne[0]-0.5,K.throne[1]-0.5]);const log=hold()`);ok(r.done&&r.r===25,'bow at the throne: '+r.log+' → done, roses '+r.r);
r=run('winch',`go(K.winch);const log=hold()`);ok(r.done&&r.r===50,'drawbridge winch: '+r.log+' → done');
r=run('goblet',`go(K.goblet);const a=hold();go([K.throne[0]-0.5,K.throne[1]-0.5]);const b=hold();const log=a+' / '+b`);ok(r.done&&r.r===75,'goblet cellar → throne: '+r.log);
r=run('torches',`const L=[];for(let i=0;i<3;i++){go(K.torches[i]);L.push(hold())}const log=L.join(' ')`);ok(r.done&&r.r===100,'3 torches: '+r.log);
r=run('escort',`if(!G.k51.princess)G.k51.princess={x:K.princess[0]*32+16,y:K.princess[1]*32+16,follow:null,face:0};const P2=G.k51.princess;go(K.princess);y.x=P2.x+20;y.y=P2.y;const a=hold();
 const path=[[8,4],[8,9],[8,10.5],[18,10.5],[18,19],[24,19],[28,19]];let steps=0;for(const p of path){const tx=p[0]*32+16,ty=p[1]*32+16;while(dxy(y.x,y.y,tx,ty)>4&&steps<4000){const a2=Math.atan2(ty-y.y,tx-y.x);y.x+=Math.cos(a2)*3;y.y+=Math.sin(a2)*3;y.moving=true;k51UpdateTasks(1/60);steps++}}
 for(let i=0;i<200&&!T.done;i++)k51UpdateTasks(1/30);const log=a+' princess at '+roomNameAt(P2.x,P2.y)`);ok(r.done&&r.r===125,'escort the Princess: '+r.log);
const t9=ev(`(function(){const G=ZK.G,T=G.k51.tasks.find(t=>t.s===G.you);T.done=false;T.fail=false;T.t=0.05;${U(3)}return T.fail})()`);ok(t9,'task fails when 90 s run out');
const e1=ev(`(function(){const G=ZK.G;const r0=V51().roses;G.you.state='escaped';G.you.fate='esc';for(const s of G.surv)if(s!==G.you){s.state='dead'}endRound();return V51().roses-r0})()`);ok(e1===50,'escape from the castle: +'+e1+' roses');
ev('__T.finish()');
};
