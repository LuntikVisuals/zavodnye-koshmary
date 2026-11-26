/* ===== Patch 5.1: realistic survivor footsteps.
   Sound: pre-synthesised step samples per floor surface (heel strike + roll + toe/scuff, surface resonance, gravel crunch),
   several variants each, random pick + pitch/volume jitter, stereo position. Same moments and loudness rules as before
   (f_update decides when and how loud a step is; only the timbre changes).
   Visual: the killer's run marks are drawn as fading left/right shoe prints instead of cartoon claw lines. ===== */
const WW_SURF={tile:'hard',checker:'hard',marble:'hard',bathtile:'hard',kitchen:'hard',rink:'hard',hall:'hard',concrete:'hard',street:'hard',alley:'hard',stone:'hard',cobble:'hard',
 wood:'wood',parquet:'wood',planks:'wood',longwood:'wood',stairs:'wood',attic:'wood',workshop:'wood',
 party:'soft',runner:'soft',oldrug:'soft',kidrug:'soft',office:'soft',
 path:'loose',gravel:'loose',dirt:'loose',field:'grass',mud:'mud'};
function wwSurfAt(x,y){try{const r=ROOMS[roomOf[I(Math.floor(x/TS),Math.floor(y/TS))]];return (r&&WW_SURF[r.floor])||'hard'}catch(e){return 'hard'}}
const WWStep={bufs:{},sr:0};
function wwBiq(d,type,f,q,sr){ // RBJ biquad, in place
 const w=2*Math.PI*f/sr,cs=Math.cos(w),al=Math.sin(w)/(2*q);let b0,b1,b2,a0,a1,a2;
 if(type==='lp'){b0=(1-cs)/2;b1=1-cs;b2=(1-cs)/2}else if(type==='hp'){b0=(1+cs)/2;b1=-(1+cs);b2=(1+cs)/2}else{b0=al;b1=0;b2=-al}
 a0=1+al;a1=-2*cs;a2=1-al;let x1=0,x2=0,y1=0,y2=0;
 for(let i=0;i<d.length;i++){const x=d[i];const y=(b0*x+b1*x1+b2*x2-a1*y1-a2*y2)/a0;x2=x1;x1=x;y2=y1;y1=y;d[i]=y}
}
function wwStepSynth(surf,run,sr){
 const n=Math.floor(sr*0.26),d=new Float32Array(n);const R=Math.random;
 const P={hard:{hf:2600,hq:0.9,thump:0.35,tf:95,tdec:0.018,ndec:0.010,toe:0.45,tf2:3800,crunch:0,lp:9000},
  wood:{hf:900,hq:1.6,thump:0.7,tf:140,tdec:0.035,ndec:0.016,toe:0.35,tf2:2200,crunch:0,lp:6000},
  soft:{hf:420,hq:0.7,thump:0.55,tf:75,tdec:0.03,ndec:0.02,toe:0.25,tf2:700,crunch:0,lp:1100},
  loose:{hf:2400,hq:0.6,thump:0.3,tf:80,tdec:0.02,ndec:0.03,toe:0.5,tf2:3200,crunch:1,lp:8000},
  grass:{hf:1800,hq:0.5,thump:0.35,tf:70,tdec:0.025,ndec:0.04,toe:0.45,tf2:2600,crunch:0.45,lp:5000},
  mud:{hf:500,hq:1.2,thump:0.6,tf:60,tdec:0.05,ndec:0.05,toe:0.35,tf2:900,crunch:0.15,lp:1800}}[surf]||null;
 const p=P||{hf:2600,hq:0.9,thump:0.35,tf:95,tdec:0.018,ndec:0.010,toe:0.45,tf2:3800,crunch:0,lp:9000};
 const heelAt=Math.floor(sr*0.004),toeAt=heelAt+Math.floor(sr*(run?0.028+R()*0.012:0.055+R()*0.02));
 const heelA=run?1:0.75,j=0.85+R()*0.3;
 // broadband heel transient
 const nz=new Float32Array(n);for(let i=heelAt;i<n;i++){const t=(i-heelAt)/sr;nz[i]=(R()*2-1)*Math.exp(-t/(p.ndec*j))*heelA}
 // toe / scuff
 const tz=new Float32Array(n);for(let i=toeAt;i<n;i++){const t=(i-toeAt)/sr;tz[i]=(R()*2-1)*Math.exp(-t/(p.ndec*0.8))*p.toe*heelA*(run?1.15:1)}
 wwBiq(nz,'bp',p.hf*j,p.hq,sr);wwBiq(tz,'bp',p.tf2*(0.9+R()*0.2),1.1,sr);
 for(let i=0;i<n;i++)d[i]=nz[i]*2.2+tz[i]*2.0;
 // body thump (low, short) — heavier when running
 const tf=p.tf*(0.9+R()*0.2);for(let i=heelAt;i<n;i++){const t=(i-heelAt)/sr;d[i]+=Math.sin(2*Math.PI*tf*t*(1-t*2))*Math.exp(-t/p.tdec)*p.thump*heelA*(run?1.25:1)}
 // gravel / grass crunch: many tiny grains through the step
 if(p.crunch>0){const g=Math.floor((run?70:45)*p.crunch);for(let k=0;k<g;k++){const at=heelAt+Math.floor(R()*sr*(run?0.07:0.11));const a=(0.15+R()*0.5)*p.crunch;const L=Math.floor(sr*(0.0015+R()*0.003));for(let i=0;i<L&&at+i<n;i++)d[at+i]+=(R()*2-1)*a*Math.exp(-i/(L*0.3))}}
 wwBiq(d,'lp',p.lp,0.7,sr);wwBiq(d,'hp',45,0.7,sr);
 let mx=1e-6;for(let i=0;i<n;i++)mx=Math.max(mx,Math.abs(d[i]));const sc=0.9/mx;
 // fade tail
 for(let i=0;i<n;i++){const t=i/n;d[i]*=sc*(t>0.8?(1-t)/0.2:1)}
 return d;
}
function wwStepBuf(surf,run){
 const c=AU.ctx;if(!c)return null;const key=surf+(run?'R':'W');let L=WWStep.bufs[key];
 if(!L){L=WWStep.bufs[key]=[];for(let v=0;v<WW51.STEPS.variants;v++){const d=wwStepSynth(surf,run,c.sampleRate);const b=c.createBuffer(1,d.length,c.sampleRate);b.getChannelData(0).set(d);L.push(b)}}
 return L[Math.floor(Math.random()*L.length)];
}
function wwStepPlay(v,e){
 const c=AU.ctx;if(!c||v<=0.002||!AU.sfx)return;
 const run=!!(e.sprint||e.boost>0),surf=wwSurfAt(e.x,e.y);const b=wwStepBuf(surf,run);if(!b)return;
 const s=c.createBufferSource();s.buffer=b;s.playbackRate.value=0.92+Math.random()*0.16;
 const g=c.createGain();g.gain.value=v*WW51.STEPS.gain*(run?1:0.8)*(0.85+Math.random()*0.3);
 const l=listener();let node=g;
 if(c.createStereoPanner&&l&&l!==e){const p=c.createStereoPanner();p.pan.value=clamp((e.x-l.x)/420,-0.75,0.75);g.connect(p);node=p}
 s.connect(g);node.connect(AU.sfx);s.start();
}
{const _st=AU.step;AU.step=function(v,heavy,e){if(e&&!heavy&&!window.__ww51StepsOff){try{return wwStepPlay(v,e)}catch(er){}}return _st.apply(AU,arguments)}}
/* ---- run marks as shoe prints (killer view) ---- */
function wwDrawPrint(c,sc2,a){
 const d=sc2.d===undefined?sc2.a:sc2.d;const side=sc2.side||1;
 c.save();c.translate(sc2.x,sc2.y);c.rotate(d+Math.PI/2);c.translate(side*3.2,0);
 c.fillStyle='rgba(190,24,40,'+(a*0.55).toFixed(3)+')';
 c.beginPath();c.ellipse(0,-2.6,2.5,3.6,side*0.08,0,TAU);c.fill(); // sole (toe end towards the run direction)
 c.beginPath();c.ellipse(side*0.2,3.6,2.0,2.0,0,0,TAU);c.fill(); // heel
 c.fillStyle='rgba(255,60,70,'+(a*0.25).toFixed(3)+')';c.beginPath();c.ellipse(0,-4.2,1.4,1.3,0,0,TAU);c.fill();
 c.restore();
}
