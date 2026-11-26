#!/usr/bin/env node
/* Patch 5.1 — offline behaviour-cloning tuner for the bot numbers added by the patch (WW51.LOOP, WW51.AI).
   Reads recorded human matches (Settings → «Запись матчей» → «Экспорт», or a host's ww_localstorage.json),
   fits the bots' decision thresholds to what the players actually did, and writes a PROPOSAL.
   It never edits the game: every proposed value is a new number and needs Максим's OK (see TRAINING.md).
   usage: node tools/p51/train.js <rec.json|ww_localstorage.json>... [--check N] [--out DIR] [--min N] */
const fs=require('fs'),path=require('path'),cp=require('child_process');
const argv=process.argv.slice(2);const opt={check:0,out:path.join(__dirname,'train_out'),min:20};const files=[];
for(let i=0;i<argv.length;i++){const a=argv[i];if(a==='--check')opt.check=+argv[++i];else if(a==='--out')opt.out=argv[++i];else if(a==='--min')opt.min=+argv[++i];else files.push(a)}
if(!files.length){console.error('usage: node tools/p51/train.js <recordings.json>... [--check N]');process.exit(2)}
// ---------- load ----------
function loadFile(f){let j=JSON.parse(fs.readFileSync(f,'utf8'));
 if(j&&j.ww51rec&&Array.isArray(j.matches))return j.matches;          // export from the game
 if(Array.isArray(j))return j;                                       // raw ww51rec value
 if(j&&typeof j.ww51rec==='string')return JSON.parse(j.ww51rec);     // ww_localstorage.json (host storage file)
 throw new Error(f+': not a WW 5.1 recording')}
const matches=[];for(const f of files)for(const m of loadFile(f))if(m&&m.v===1&&Array.isArray(m.f))matches.push(m);
const cfgSrc=fs.readFileSync(path.join(__dirname,'..','web','zz_p51_cfg.js'),'utf8');
const WW51=new Function(cfgSrc+';return WW51')();
// ---------- helpers ----------
const C={t:0,x:1,y:2,mx:3,my:4,sprint:5,act:6,st:7,hp:8,kx:9,ky:10,kvis:11,kface:12,seen:25};
const d2=(ax,ay,bx,by)=>Math.hypot(ax-bx,ay-by);
const q=(a,p)=>{if(!a.length)return NaN;const s=[...a].sort((x,y)=>x-y);const i=(s.length-1)*p,l=Math.floor(i),h=Math.ceil(i);return s[l]+(s[h]-s[l])*(i-l)};
const angD=(a,b)=>{let d=b-a;while(d>Math.PI)d-=2*Math.PI;while(d<-Math.PI)d+=2*Math.PI;return d};
// weighted 1-feature logistic regression (class-balanced), returns {w,b,acc,n}
function logit(xs,ys){const n=xs.length;const pos=ys.filter(y=>y).length,neg=n-pos;if(pos<3||neg<3)return null;
 const mu=xs.reduce((a,b)=>a+b,0)/n,sd=Math.sqrt(xs.reduce((a,b)=>a+(b-mu)**2,0)/n)||1;const wp=n/(2*pos),wn=n/(2*neg);
 let w=0,b=0;for(let it=0;it<3000;it++){let gw=0,gb=0;for(let i=0;i<n;i++){const z=(xs[i]-mu)/sd;const p=1/(1+Math.exp(-(w*z+b)));const e=(p-ys[i])*(ys[i]?wp:wn);gw+=e*z;gb+=e}w-=0.5*gw/n;b-=0.5*gb/n}
 let ok=0;for(let i=0;i<n;i++){const p=1/(1+Math.exp(-(w*(xs[i]-mu)/sd+b)));if((p>0.5)===!!ys[i])ok++}
 return {w:w/sd,b:b-w*mu/sd,acc:ok/n,n,pos}}
const boundary=L=>L&&Math.abs(L.w)>1e-9?-L.b/L.w:NaN;
// ---------- survivor matches: loops ----------
const S={enter:[],exit:[],dur:[],chases:0,chasesLooped:0,bcEnter:{x:[],y:[]},bcExit:{x:[],y:[]},frames:0,matches:0};
for(const m of matches){if(m.role!=='s')continue;S.matches++;const F=m.f,LP=m.loops||[];if(!LP.length)continue;const step=m.dt||0.2;
 const near=(r)=>{let b=null,bd=1e9;for(const o of LP){const d=d2(r[C.x],r[C.y],o[0],o[1]);if(d<o[2]+48&&d<bd){bd=d;b=o}}return b};
 // 1) episodes: staying by one obstacle while the killer is close; a loop = at least half a circle around it
 const inLoop=new Uint8Array(F.length);const eps=[];
 let i=0;while(i<F.length){const r=F[i];const o=r[C.st]===0?near(r):null;const dk=d2(r[C.x],r[C.y],r[C.kx],r[C.ky]);
  if(!o||dk>420){i++;continue}
  let j=i,cum=0,pa=Math.atan2(r[C.y]-o[1],r[C.x]-o[0]);
  while(j+1<F.length){const s=F[j+1];if(s[C.st]!==0||near(s)!==o||d2(s[C.x],s[C.y],s[C.kx],s[C.ky])>420)break;const a=Math.atan2(s[C.y]-o[1],s[C.x]-o[0]);cum+=angD(pa,a);pa=a;j++}
  if(Math.abs(cum)>=Math.PI&&d2(r[C.kx],r[C.ky],o[0],o[1])<o[2]+260){eps.push({i,j,o});for(let k=i;k<=j;k++)inLoop[k]=1}
  i=j+1}
 m._in=inLoop;
 for(const e of eps){const a=F[e.i],b=F[e.j];S.enter.push(d2(a[C.x],a[C.y],a[C.kx],a[C.ky]));{const c=F[Math.min(F.length-1,e.j+Math.round(1/step))];const db=d2(b[C.x],b[C.y],b[C.kx],b[C.ky]),dc=d2(c[C.x],c[C.y],c[C.kx],c[C.ky]);if(c[C.st]===0&&c[C.hp]>=a[C.hp]&&dc>db)S.exit.push(dc)}S.dur.push(b[C.t]-a[C.t]+step)}
 // 2) behaviour cloning samples: P(start a loop in the next second | killer distance) and P(leave | killer distance)
 const H=Math.round(1/step);
 for(let k=0;k<F.length;k++){const r=F[k];if(r[C.st]!==0)continue;S.frames++;const dk=d2(r[C.x],r[C.y],r[C.kx],r[C.ky]);
  if(!inLoop[k]){if(!r[C.kvis]||dk>420)continue;let o=null,bd=WW51.LOOP.find;for(const p of LP){const d=d2(r[C.x],r[C.y],p[0],p[1]);if(d<bd&&d2(r[C.kx],r[C.ky],p[0],p[1])>d*0.8){bd=d;o=p}}if(!o)continue;
   let y=0;for(let h=1;h<=H&&k+h<F.length;h++)if(inLoop[k+h]&&!inLoop[k+h-1]){y=1;break}S.bcEnter.x.push(dk);S.bcEnter.y.push(y)}
  else{let y=0;for(let h=1;h<=H&&k+h<F.length;h++)if(!inLoop[k+h]){y=1;break}S.bcExit.x.push(dk);S.bcExit.y.push(y)}}
 // 3) how often a close chase near an obstacle turns into a loop
 let inCh=false,looped=false;for(let k=0;k<F.length;k++){const r=F[k];const dk=d2(r[C.x],r[C.y],r[C.kx],r[C.ky]);const ch=r[C.st]===0&&r[C.kvis]&&dk<WW51.LOOP.enter&&LP.some(p=>d2(r[C.x],r[C.y],p[0],p[1])<WW51.LOOP.find);
  if(ch&&!inCh){inCh=true;looped=false;S.chases++}if(inCh&&inLoop[k])looped=true;if(inCh&&(r[C.st]!==0||dk>WW51.LOOP.exit)){inCh=false;if(looped)S.chasesLooped++}}
 if(inCh&&looped)S.chasesLooped++}
// ---------- killer matches: target commitment ----------
const K={commit:[],margin:[],delay:[],switches:0,matches:0,targetFrames:0};
for(const m of matches){if(m.role!=='k')continue;K.matches++;const F=m.f;const sx=(r,i)=>r[13+i*3],sy=(r,i)=>r[14+i*3];
 const tgt=new Int8Array(F.length).fill(-1);
 for(let k=1;k<F.length;k++){const r=F[k],p=F[k-1];const vx=r[C.x]-p[C.x],vy=r[C.y]-p[C.y];const v=Math.hypot(vx,vy);if(v<3)continue;let best=-1,bc=0.8;
  for(let i=0;i<4;i++){if(!(r[C.seen]&1<<i))continue;const dx=sx(r,i)-r[C.x],dy=sy(r,i)-r[C.y],d=Math.hypot(dx,dy);if(d>500||d<1)continue;const c=(vx*dx+vy*dy)/(v*d);if(c>bc){bc=c;best=i}}tgt[k]=best}
 // smoothing: the target of a frame = the survivor the killer heads for in at least 3 of the 5 frames around it
 const raw=tgt.slice();for(let k=0;k<F.length;k++){const c=[0,0,0,0];for(let h=-2;h<=2;h++){const v=raw[k+h];if(v>=0)c[v]++}let b=-1,bn=2;for(let i=0;i<4;i++)if(c[i]>bn){bn=c[i];b=i}tgt[k]=b}
 m._tgt=tgt;
 // a target counts after 2 frames in a row; a switch = new target while the old one was seen within the last second
 let cur=-1,since=0,lastSeenCur=-1e9,betterT={};
 for(let k=2;k<F.length;k++){const r=F[k];const t=r[C.t];if(cur>=0&&(r[C.seen]&1<<cur))lastSeenCur=t;
  const dist=i=>d2(r[C.x],r[C.y],sx(r,i),sy(r,i));
  if(cur>=0)for(let i=0;i<4;i++){if(i===cur||!(r[C.seen]&1<<i))delete betterT[i];else if(dist(i)<dist(cur)-40){if(betterT[i]===undefined)betterT[i]=t}else delete betterT[i]}
  const c=tgt[k];if(c<0||c===cur)continue;K.targetFrames++;
  if(cur>=0&&t-lastSeenCur<=1.0){K.switches++;K.commit.push(t-since);const mg=dist(cur)-dist(c);if(mg>0)K.margin.push(mg);if(betterT[c]!==undefined)K.delay.push(t-betterT[c])}
  cur=c;since=t;betterT={}}}
// ---------- proposal ----------
const L0=WW51.LOOP,A0=WW51.AI;const P={LOOP:{},AI:{}},why=[];
const clamp=(v,c)=>Math.max(c*0.5,Math.min(c*2,v));
function put(sec,key,raw,n,how){const cur=WW51[sec][key];if(!(n>=opt.min)||!isFinite(raw)){why.push(`- ${sec}.${key}: keep ${cur} (only ${n||0} samples, need ${opt.min})`);return}
 const dec=(key==='maxTime'||key==='minCommit'||key==='switchDelay')?2:0;const v=+clamp(raw,cur).toFixed(dec);P[sec][key]=v;
 why.push(`- ${sec}.${key}: ${cur} → **${v}** (${how}; raw ${(+raw).toFixed(2)}, n=${n})${v!==+(+raw).toFixed(dec)?' — clamped to ½…2× current':''}`)}
const LE=logit(S.bcEnter.x,S.bcEnter.y),LX=logit(S.bcExit.x,S.bcExit.y);
let be=boundary(LE);const beBC=LE&&LE.w<0&&be>40&&be<420;if(!beBC)be=q(S.enter,0.75);
put('LOOP','enter',be,S.enter.length,beBC?'behaviour cloning: killer distance where starting a loop becomes likely (logistic, acc '+(LE.acc*100).toFixed(0)+'%)':'75th percentile of loop start distance');
let bx=boundary(LX);const bxBC=LX&&LX.w>0&&bx>60&&bx<900;if(!bxBC)bx=q(S.exit,0.5);
put('LOOP','exit',bx,S.exit.length,bxBC?'behaviour cloning: killer distance where leaving the loop becomes likely (logistic, acc '+(LX.acc*100).toFixed(0)+'%)':'median killer distance one second after a clean loop break');
put('LOOP','maxTime',q(S.dur,0.75),S.dur.length,'75th percentile of loop duration');
put('AI','minCommit',q(K.commit,0.25),K.commit.length,'25th percentile of time on a target before a player switches');
put('AI','margin',q(K.margin,0.5),K.margin.length,'median distance advantage of the new target at a switch');
put('AI','switchDelay',q(K.delay,0.5),K.delay.length,'median time the new target was clearly closer before the switch');
// self-test against bot ground truth (recordings made by tools/p51/rec_test.js carry m.gt = what the bot really did)
const GT={sTP:0,sFP:0,sFN:0,kAgree:0,kN:0};for(const m of matches){if(!m.gt)continue;
 if(m.role==='s'&&m._in)for(let i=0;i<m.gt.length;i++){const g=m.gt[i],p=m._in[i];if(g&&p)GT.sTP++;else if(p)GT.sFP++;else if(g)GT.sFN++}
 if(m.role==='k'&&m._tgt)for(let i=0;i<m.gt.length;i++){if(m._tgt[i]<0||m.gt[i]<0)continue;GT.kN++;if(m._tgt[i]===m.gt[i])GT.kAgree++}}
const use=S.chases?S.chasesLooped/S.chases:NaN;
// ---------- report ----------
fs.mkdirSync(opt.out,{recursive:true});
const pq=(a,f)=>[0.25,0.5,0.75].map(p=>a.length?q(a,p).toFixed(f):'–').join(' / ');
const rep=[`# WW 5.1 bot tuning proposal (${new Date().toISOString().slice(0,16).replace('T',' ')} UTC)`,'',
 `Input: ${files.map(f=>path.basename(f)).join(', ')} — ${matches.length} matches (${S.matches} as survivor, ${K.matches} as killer), ${S.frames} survivor frames.`,'',
 '**Nothing was changed in the game.** Every value below is a NEW number and needs Максим\'s OK before it goes into tools/web/zz_p51_cfg.js.','',
 '## Survivor loops (WW51.LOOP)',`Loops found: ${S.enter.length}; close chases next to an obstacle: ${S.chases}, of them looped: ${S.chasesLooped} (${isFinite(use)?(use*100).toFixed(0)+'%':'n/a'}; bots now: ${((L0.skill0+L0.skill1*0.5)*100).toFixed(0)}–${((L0.skill0+L0.skill1)*100).toFixed(0)}% by difficulty).`,
 `Loop start distance p25/p50/p75: ${pq(S.enter,0)} px; end: ${pq(S.exit,0)} px; duration: ${pq(S.dur,1)} s.`,'',
 '## Killer target choice (WW51.AI)',`Target switches seen: ${K.switches}; time on a target before a switch p25/p50/p75: ${pq(K.commit,1)} s.`,'','## Proposal',...why,'',
 ...(GT.kN||GT.sTP+GT.sFN?['## Self-test against bot ground truth',`Survivor loop frames: precision ${(GT.sTP/Math.max(1,GT.sTP+GT.sFP)*100).toFixed(0)}%, recall ${(GT.sTP/Math.max(1,GT.sTP+GT.sFN)*100).toFixed(0)}%. Killer target inference agrees with the bot's real target on ${(GT.kAgree/Math.max(1,GT.kN)*100).toFixed(0)}% of ${GT.kN} frames.`,'']:[]),
 '## Next steps','1. Show this file to Максим. 2. If he agrees, copy the approved values into WW51 in tools/web/zz_p51_cfg.js and add them to the new-numbers list in PATCH_NOTES.md. 3. tools/gen.sh, then the full test run (see TRAINING.md).'];
const fin={proposal:P,stats:{matches:matches.length,survMatches:S.matches,killMatches:K.matches,loops:S.enter.length,loopUse:use,switches:K.switches,bcEnter:LE,bcExit:LX},current:{LOOP:L0,AI:A0}};
if(opt.check){const sim=path.join(__dirname,'sim.js'),met=path.join(__dirname,'ai_metric.js');
 const runM=(cfg)=>{const r=cp.spawnSync('node',[sim,met,String(opt.check)],{encoding:'utf8',env:Object.assign({},process.env,{SEED:process.env.SEED||'23'},cfg?{CFG:JSON.stringify(cfg)}:{}),maxBuffer:1<<26});const l=(r.stdout||'').split('\n').find(x=>x.startsWith('chase-min'))||String(r.stderr).slice(0,300);return l.trim()};
 const base=runM(null),prop=runM(P);fin.check={rounds:opt.check,base,prop};
 rep.push('',`## Balance check (bots, ${opt.check} rounds, same seed)`,'- now: `'+base+'`','- proposal: `'+prop+'`','If escRate / killRate move by more than ~0.03 the proposal changes balance: say so to Максим.')}
fs.writeFileSync(path.join(opt.out,'train_report.md'),rep.join('\n')+'\n');fs.writeFileSync(path.join(opt.out,'train_proposal.json'),JSON.stringify(fin,null,1));
console.log(rep.join('\n'));console.log('\nwrote',path.join(opt.out,'train_report.md'),'and train_proposal.json');
