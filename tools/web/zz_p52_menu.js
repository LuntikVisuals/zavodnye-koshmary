/* ===== Patch 5.2: main menu — hanging chains you can grab, swing and spin; the camera slides down to the Храм тайн.
   All art is drawn here (own canvas art). Modest by design: two chains + one camera move. ===== */
const M52={yo:0,p:0,cam:0,tgt:0,ch:null,key:'',grab:null,acc:0,clinkT:0,tCache:null,tKey:'',giftPend:-1,giftT:-1,tin:0,crust:null};
// the menu background is drawn shifted up while the camera slides: every setTransform made during it is offset by M52.yo
{const _st=ctx.setTransform;ctx.setTransform=function(a,b,c,d,e,f){if(M52.yo&&typeof a==='number')return _st.call(ctx,a,b,c,d,e,f-M52.yo);return _st.apply(ctx,arguments)}}
function c52Ease(p){return p<0.5?4*p*p*p:1-Math.pow(-2*p+2,3)/2}
function c52ChainInit(){const fr=W*0.72+H*0.34;let xa,xb;if(W-fr>=60){xa=fr+(W-fr)*0.34;xb=fr+(W-fr)*0.78}else{xa=W-58;xb=W-22}
 const mk=(x,len,end,seed)=>{const L=12.5,n=Math.max(8,Math.round(len/L));const pts=[];for(let i=0;i<=n;i++)pts.push({x:x,y:-8+i*L,ox:x,oy:-8+i*L});return {ax:x,L,n,pts,tw:0,tv:0,end,seed}};
 M52.ch=[mk(xa,H*0.6,'lock',3),mk(xb,H*0.38,'hook',7)];M52.key=W+'x'+H}
function c52ChainStep(h,t){for(const C of M52.ch){const P=C.pts;
  for(let i=1;i<P.length;i++){const p=P[i];const vx=(p.x-p.ox)*0.993,vy=(p.y-p.oy)*0.993;p.ox=p.x;p.oy=p.y;
   p.x+=vx+Math.sin(t*0.6+C.seed+i*0.21)*0.0025*i/P.length;p.y+=vy+900*h*h}
  for(let it=0;it<10;it++){P[0].x=C.ax;P[0].y=-8;
   if(M52.grab&&M52.grab.C===C){const g=P[M52.grab.i];g.x=M52.grab.x;g.y=M52.grab.y}
   for(let i=0;i<P.length-1;i++){const a=P[i],b=P[i+1];const dx=b.x-a.x,dy=b.y-a.y,d=Math.hypot(dx,dy)||1e-4;const df=(d-C.L)/d;
    const wa=i===0||(M52.grab&&M52.grab.C===C&&M52.grab.i===i)?0:0.5,wb=(M52.grab&&M52.grab.C===C&&M52.grab.i===i+1)?0:(wa===0?1:0.5);const wa2=wb===0&&wa!==0?1:wa;
    a.x+=dx*df*wa2;a.y+=dy*df*wa2;b.x-=dx*df*wb;b.y-=dy*df*wb}
   for(const p of P){if(p.x<4)p.x=4;if(p.x>W-4)p.x=W-4;if(p.y>H-6)p.y=H-6}}
  C.tv-=C.tw*1.6*h;C.tv*=Math.exp(-0.9*h);C.tw+=C.tv*h}}
function c52Clink(v){try{if(M52.clinkT>0)return;M52.clinkT=0.09;const f=1500+Math.random()*900;AU.tone(f,0.07,'triangle',0.035*(v||1));AU.tone(f*1.52,0.05,'sine',0.02*(v||1),{delay:0.012})}catch(e){}}
// one chain link, centred at (x,y), along angle a; ph = its twist (0 = face-on)
function c52Link(c,x,y,a,L,ph,shadow){const wf=Math.abs(Math.cos(ph));const len=L*0.78,wid=L*0.42*wf+1.2;c.save();c.translate(x,y);c.rotate(a);
 if(shadow){c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=3.4;c.beginPath();c.ellipse(0,0,len,Math.max(wid,1),0,0,TAU);c.stroke();c.restore();return}
 const br=0.45+0.55*Math.abs(Math.sin(ph+0.7));const r=Math.round(70+70*br),g=Math.round(62+60*br),b=Math.round(54+46*br);
 if(wf<0.22){c.fillStyle='#0a0806';c.fillRect(-len-1.6,-2.4,2*len+3.2,4.8);c.fillStyle='rgb('+r+','+g+','+b+')';c.fillRect(-len-0.8,-1.5,2*len+1.6,3);c.fillStyle='rgba(255,232,190,'+(0.35*br).toFixed(3)+')';c.fillRect(-len,-1.4,2*len,0.9)}
 else{c.strokeStyle='#0a0806';c.lineWidth=4.6;c.beginPath();c.ellipse(0,0,len,wid,0,0,TAU);c.stroke();
  c.strokeStyle='rgb('+r+','+g+','+b+')';c.lineWidth=2.8;c.beginPath();c.ellipse(0,0,len,wid,0,0,TAU);c.stroke();
  c.strokeStyle='rgba(255,232,190,'+(0.45*br).toFixed(3)+')';c.lineWidth=0.9;c.beginPath();c.ellipse(0,-0.5,len-0.6,Math.max(0.5,wid-0.6),0,Math.PI*1.08,Math.PI*1.92);c.stroke()}
 c.restore()}
function c52Rust(i,seed){const v=Math.sin(i*12.9898+seed*78.233)*43758.5453;return v-Math.floor(v)}
function c52DrawChainPts(c,P,L,tw,end,seed){const n=P.length-1;
 for(let pass=0;pass<2;pass++){for(let i=0;i<n;i++){const a=P[i],b=P[i+1];const ph=tw*(i/n)+(i%2)*Math.PI/2;const mx=(a.x+b.x)/2,my=(a.y+b.y)/2,an=Math.atan2(b.y-a.y,b.x-a.x);
   if(pass===0)c52Link(c,mx+5,my+7,an,L,ph,true);else{c52Link(c,mx,my,an,L,ph,false);const rr=c52Rust(i,seed);if(rr>0.6){c.fillStyle='rgba(120,58,22,'+(0.35+0.3*rr).toFixed(3)+')';c.beginPath();c.arc(mx+Math.cos(an)*(rr-0.8)*L*0.6,my+Math.sin(an)*(rr-0.8)*L*0.6,1.3,0,TAU);c.fill()}}}}
 if(end==='none')return; const e=P[n],q=P[n-1];const an=Math.atan2(e.y-q.y,e.x-q.x)-Math.PI/2;const sp=Math.cos(tw);c.save();c.translate(e.x,e.y);c.rotate(an);
 if(end==='lock'){const sx=0.55+0.45*Math.abs(sp);c.scale(sx,1);
  c.strokeStyle='#0a0806';c.lineWidth=5;c.beginPath();c.arc(0,6,6.5,Math.PI,0);c.stroke();c.strokeStyle='#8a8478';c.lineWidth=3;c.beginPath();c.arc(0,6,6.5,Math.PI,0);c.stroke();
  const g=c.createLinearGradient(-11,0,11,0);g.addColorStop(0,'#5a4010');g.addColorStop(0.45,'#c8962e');g.addColorStop(0.6,'#e8c060');g.addColorStop(1,'#4a3008');
  c.fillStyle='#0a0806';c.beginPath();c.roundRect(-12,5,24,21,4);c.fill();c.fillStyle=g;c.beginPath();c.roundRect(-11,6,22,19,3.5);c.fill();
  c.fillStyle='rgba(255,240,200,.25)';c.fillRect(-9,7.5,18,2);c.fillStyle='#1a1006';c.beginPath();c.arc(0,13.5,2.6,0,TAU);c.fill();c.fillRect(-1.1,14,2.2,6);
  c.fillStyle='rgba(90,50,10,.6)';for(let k=0;k<3;k++){c.beginPath();c.arc(-6+k*6,22,0.9,0,TAU);c.fill()}}
 else{c.strokeStyle='#0a0806';c.lineWidth=6;c.lineCap='round';c.beginPath();c.moveTo(0,2);c.lineTo(0,14);c.arc(-7*sp,14,7*Math.max(0.35,Math.abs(sp)),0,Math.PI*0.95);c.stroke();
  c.strokeStyle='#9a9286';c.lineWidth=3.6;c.beginPath();c.moveTo(0,2);c.lineTo(0,14);c.arc(-7*sp,14,7*Math.max(0.35,Math.abs(sp)),0,Math.PI*0.95);c.stroke();
  c.strokeStyle='rgba(255,236,200,.45)';c.lineWidth=1;c.beginPath();c.moveTo(-0.8,3);c.lineTo(-0.8,13);c.stroke();c.fillStyle='#d8d0c0';c.beginPath();c.arc(-14*sp,14,1.4,0,TAU);c.fill()}
 c.restore()}
/* pointer: grab a link and drag it; a quick tap spins (twists) the chain and gives it a push */
function c52Interactive(t){let n=t;while(n&&n!==document.body){const tg=(n.tagName||'').toUpperCase();if(tg==='BUTTON'||tg==='INPUT'||tg==='A'||tg==='CANVAS')return true;
  const cl=n.className;if(typeof cl==='string'&&/\b(btn|tab|card|chip|topbar|coins|title|credit|ver|it)\b/.test(cl))return true;if(n.id==='menuChip')return true;n=n.parentNode}return false}
addEventListener('pointerdown',e=>{if(mode!=='menu'||M52.cam>0.01||!M52.ch||rwOpen)return;if(e.target&&c52Interactive(e.target))return;
 let best=null,bd=28*28;for(const C of M52.ch)for(let i=1;i<C.pts.length;i++){const p=C.pts[i];const d=(p.x-e.clientX)**2+(p.y-e.clientY)**2;if(d<bd){bd=d;best={C,i}}}
 if(!best)return;M52.grab={C:best.C,i:best.i,x:e.clientX,y:e.clientY,id:e.pointerId,sx:e.clientX,sy:e.clientY,t0:performance.now(),lx:e.clientX,ly:e.clientY};c52Clink(0.8)},{passive:true});
addEventListener('pointermove',e=>{const g=M52.grab;if(!g||g.id!==e.pointerId)return;const v=Math.hypot(e.clientX-g.lx,e.clientY-g.ly);g.lx=g.x;g.ly=g.y;g.x=e.clientX;g.y=Math.min(H-6,Math.max(0,e.clientY));if(v>9)c52Clink(Math.min(1.2,v/20))},{passive:true});
function c52Release(e){const g=M52.grab;if(!g||g.id!==e.pointerId)return;M52.grab=null;const mv=Math.hypot(e.clientX-g.sx,e.clientY-g.sy),dt=performance.now()-g.t0;
 if(mv<10&&dt<350){const C=g.C;const dir=e.clientX<C.pts[g.i].x?1:-1;C.tv+=dir*16;for(let i=1;i<C.pts.length;i++){C.pts[i].ox-=dir*2.2*(i/C.pts.length)}c52Clink(1.1);setTimeout(()=>c52Clink(0.7),110)}
 else{const p=g.C.pts[g.i];p.ox=p.x-(g.x-g.lx)*0.6;p.oy=p.y-(g.y-g.ly)*0.6}}
addEventListener('pointerup',c52Release,{passive:true});addEventListener('pointercancel',c52Release,{passive:true});
/* ---------- the temple scene (local coords: 0..H below the menu) ---------- */
function c52Rgb(r,g,b){return 'rgb('+Math.round(r)+','+Math.round(g)+','+Math.round(b)+')'}
function c52TBuild(){const cv=document.createElement('canvas');cv.width=Math.ceil(W*DPR);cv.height=Math.ceil(H*DPR);const c=cv.getContext('2d');c.setTransform(DPR,0,0,DPR,0,0);const R=mulberry(5252);
 const fl=H*0.6,cx=W/2;
 c.fillStyle='#0d0b09';c.fillRect(0,0,W,fl);
 // back wall: hewn blocks, lit from the centre
 const bh=Math.max(15,H*0.052);let row=0;for(let y=fl-bh;y>-bh;y-=bh,row++){const bw=bh*2.2;let x=-(row%2)*bw*0.5-R()*bw*0.3;while(x<W){const w=bw*(0.75+R()*0.5);const v=R();
   const lit=Math.max(0,1-Math.abs((x+w/2)-cx)/(W*0.7))*(0.55+0.45*y/fl);const k=0.35+0.65*lit;
   c.fillStyle=c52Rgb((38+v*16)*k+8,(32+v*13)*k+7,(26+v*10)*k+6);c.fillRect(x+1,y+1,w-2,bh-2);
   c.fillStyle='rgba(255,226,180,'+(0.05+0.06*lit).toFixed(3)+')';c.fillRect(x+1,y+1,w-2,1.2);c.fillStyle='rgba(0,0,0,.35)';c.fillRect(x+1,y+bh-2.2,w-2,1.2);
   if(R()<0.16){c.strokeStyle='rgba(0,0,0,.5)';c.lineWidth=0.9;c.beginPath();let px=x+w*R(),py=y+2;c.moveTo(px,py);for(let s=0;s<3;s++){px+=(R()-0.5)*w*0.3;py+=bh*0.3;c.lineTo(px,py)}c.stroke()}
   if(y>fl*0.7&&R()<0.25){c.fillStyle='rgba(60,80,40,'+(0.12+R()*0.12).toFixed(3)+')';c.beginPath();c.ellipse(x+w*R(),y+bh-3,w*0.25,3,0,0,TAU);c.fill()}
   x+=w}}
 // floor: flagstones in perspective
 let g=c.createLinearGradient(0,fl,0,H);g.addColorStop(0,'#1c1813');g.addColorStop(1,'#0a0806');c.fillStyle=g;c.fillRect(0,fl,W,H-fl);
 c.strokeStyle='rgba(0,0,0,.55)';c.lineWidth=1.2;for(let i=1;i<9;i++){const y=fl+(H-fl)*Math.pow(i/9,1.5);c.beginPath();c.moveTo(0,y);c.lineTo(W,y);c.stroke()}
 for(let j=-12;j<=12;j++){const xb=cx+j*W*0.11;c.beginPath();c.moveTo(cx+(xb-cx)*0.38,fl);c.lineTo(xb,H);c.stroke()}
 const fg=c.createRadialGradient(cx,fl+H*0.12,4,cx,fl+H*0.12,W*0.45);fg.addColorStop(0,'rgba(255,214,150,.13)');fg.addColorStop(1,'rgba(0,0,0,0)');c.fillStyle=fg;c.fillRect(0,fl,W,H-fl);
 c.fillStyle='rgba(0,0,0,.6)';c.fillRect(0,fl-1,W,2);
 // sealed door in a stone arch
 const dw=Math.min(W*0.2,H*0.44),dx0=cx-dw/2,dTop=fl-H*0.5,spring=dTop+dw/2;
 c.fillStyle='#050403';c.beginPath();c.moveTo(dx0-dw*0.16,fl);c.lineTo(dx0-dw*0.16,spring);c.arc(cx,spring,dw/2+dw*0.16,Math.PI,0);c.lineTo(dx0+dw+dw*0.16,fl);c.closePath();c.fill();
 for(let k=0;k<11;k++){const a0=Math.PI+k*Math.PI/11,a1=a0+Math.PI/11-0.025;const r0=dw/2+1,r1=dw/2+dw*0.15;const v=R();c.fillStyle=c52Rgb(70+v*20,60+v*16,48+v*12);
  c.beginPath();c.arc(cx,spring,r1,a0,a1);c.arc(cx,spring,r0,a1,a0,true);c.closePath();c.fill();c.fillStyle='rgba(255,230,180,.08)';c.beginPath();c.arc(cx,spring,r1,a0,a1);c.arc(cx,spring,r1-2,a1,a0,true);c.closePath();c.fill()}
 for(const sx of [dx0-dw*0.15,dx0+dw+1]){for(let y=spring;y<fl;y+=bh*0.9){const v=R();c.fillStyle=c52Rgb(64+v*18,55+v*14,44+v*10);c.fillRect(sx,y+1,dw*0.14,bh*0.9-2)}}
 const dg=c.createLinearGradient(dx0,0,dx0+dw,0);dg.addColorStop(0,'#1a1511');dg.addColorStop(0.48,'#3a3128');dg.addColorStop(0.5,'#120e0b');dg.addColorStop(0.52,'#3a3128');dg.addColorStop(1,'#1a1511');
 c.fillStyle=dg;c.beginPath();c.moveTo(dx0,fl);c.lineTo(dx0,spring);c.arc(cx,spring,dw/2,Math.PI,0);c.lineTo(dx0+dw,fl);c.closePath();c.fill();
 const rc=fl-H*0.3,rr=dw*0.3;c.strokeStyle='rgba(0,0,0,.6)';c.lineWidth=2.4;for(const q of [1,0.78,0.42]){c.beginPath();c.arc(cx,rc,rr*q,0,TAU);c.stroke()}
 c.strokeStyle='rgba(255,220,170,.10)';c.lineWidth=1;for(const q of [1,0.78,0.42]){c.beginPath();c.arc(cx,rc+1,rr*q,0,TAU);c.stroke()}
 // steps and altar
 for(let s=0;s<3;s++){const y=fl+s*H*0.022,w=dw*(1.9+s*0.35);const v=0.8+s*0.1;c.fillStyle=c52Rgb(52*v,45*v,37*v);c.fillRect(cx-w/2,y,w,H*0.022);c.fillStyle='rgba(255,228,180,.09)';c.fillRect(cx-w/2,y,w,1.3)}
 const aw=dw*0.62,aTop=fl-H*0.035,aBot=fl+H*0.085;const ag=c.createLinearGradient(cx-aw/2,0,cx+aw/2,0);ag.addColorStop(0,'#2a231c');ag.addColorStop(0.5,'#5a4c3c');ag.addColorStop(1,'#241e18');
 c.fillStyle=ag;c.fillRect(cx-aw*0.4,aTop+6,aw*0.8,aBot-aTop-6);c.fillStyle='#6a5a46';c.fillRect(cx-aw/2,aTop,aw,7);c.fillStyle='#3a3026';c.fillRect(cx-aw/2,aTop+6,aw,2);c.fillStyle='#4a3e32';c.fillRect(cx-aw*0.5,aBot-6,aw,6);
 c.strokeStyle='rgba(0,0,0,.4)';c.lineWidth=1;c.strokeRect(cx-aw*0.3,aTop+14,aw*0.6,aBot-aTop-26);
 // pillars
 const pw=Math.max(24,W*0.05);const pil=(px,s,dark)=>{const w=pw*s,top=H*0.05,bot=fl+H*0.05*s;const pg=c.createLinearGradient(px-w/2,0,px+w/2,0);
   pg.addColorStop(0,c52Rgb(24*dark,20*dark,17*dark));pg.addColorStop(0.35,c52Rgb(86*dark,74*dark,60*dark));pg.addColorStop(0.55,c52Rgb(70*dark,60*dark,49*dark));pg.addColorStop(1,c52Rgb(18*dark,15*dark,12*dark));
   c.fillStyle=pg;c.fillRect(px-w/2,top,w,bot-top);c.strokeStyle='rgba(0,0,0,.35)';c.lineWidth=1;for(let f=1;f<6;f++){const fx=px-w/2+w*f/6;c.beginPath();c.moveTo(fx,top+w*0.5);c.lineTo(fx,bot-w*0.4);c.stroke()}
   c.fillStyle=c52Rgb(62*dark,53*dark,43*dark);c.fillRect(px-w*0.68,top,w*1.36,w*0.32);c.fillRect(px-w*0.6,top+w*0.32,w*1.2,w*0.16);c.fillRect(px-w*0.68,bot-w*0.3,w*1.36,w*0.3);c.fillRect(px-w*0.6,bot-w*0.42,w*1.2,w*0.12);
   c.fillStyle='rgba(255,226,180,.08)';c.fillRect(px-w*0.68,top,w*1.36,1.5);c.fillRect(px-w*0.68,bot-w*0.3,w*1.36,1.5)};
 pil(W*0.21,1,0.9);pil(W*0.79,1,0.9);pil(W*0.035,1.5,0.55);pil(W*0.965,1.5,0.55);
 for(const bx of [W*0.21,W*0.79]){const y=fl-H*0.3;c.fillStyle='#16110c';c.fillRect(bx-3,y,6,14);c.beginPath();c.moveTo(bx-7,y);c.lineTo(bx+7,y);c.lineTo(bx+4,y-7);c.lineTo(bx-4,y-7);c.closePath();c.fill()}
 return cv}
function c52Flame(c,x,y,s,t,seed){const f=1+0.12*Math.sin(t*17+seed)+0.08*Math.sin(t*29+seed*2);const gl=c.createRadialGradient(x,y,0,x,y,s*9);gl.addColorStop(0,'rgba(255,190,90,'+(0.28*f).toFixed(3)+')');gl.addColorStop(1,'rgba(255,120,30,0)');c.fillStyle=gl;c.fillRect(x-s*9,y-s*9,s*18,s*18);
 const sw=Math.sin(t*6+seed)*s*0.25;c.fillStyle='rgba(255,120,30,.85)';c.beginPath();c.moveTo(x-s*0.9,y);c.quadraticCurveTo(x-s,y-s*1.4*f,x+sw,y-s*2.6*f);c.quadraticCurveTo(x+s,y-s*1.4*f,x+s*0.9,y);c.quadraticCurveTo(x,y+s*0.7,x-s*0.9,y);c.fill();
 c.fillStyle='rgba(255,236,160,.95)';c.beginPath();c.moveTo(x-s*0.45,y);c.quadraticCurveTo(x-s*0.5,y-s*0.8,x+sw*0.6,y-s*1.6*f);c.quadraticCurveTo(x+s*0.5,y-s*0.8,x+s*0.45,y);c.quadraticCurveTo(x,y+s*0.4,x-s*0.45,y);c.fill()}
function c52Chest(c,x,y,s,open,t,gt){c.save();c.translate(x,y);
 if(!open){const p=0.5+0.5*Math.sin(t*2.4);const gl=c.createRadialGradient(0,-s*0.4,0,0,-s*0.4,s*2.2);gl.addColorStop(0,'rgba(255,210,110,'+(0.25+0.2*p).toFixed(3)+')');gl.addColorStop(1,'rgba(255,180,60,0)');c.fillStyle=gl;c.fillRect(-s*2.2,-s*2.6,s*4.4,s*4.4)}
 else{const k=gt>=0?Math.min(1,gt/0.6):1;const gl=c.createLinearGradient(0,-s*3.2,0,0);gl.addColorStop(0,'rgba(255,220,140,0)');gl.addColorStop(1,'rgba(255,220,140,'+(0.35*k).toFixed(3)+')');c.fillStyle=gl;c.beginPath();c.moveTo(-s*0.7,-s*0.5);c.lineTo(s*0.7,-s*0.5);c.lineTo(s*1.3,-s*3.4);c.lineTo(-s*1.3,-s*3.4);c.closePath();c.fill()}
 const wg=c.createLinearGradient(0,-s*0.5,0,s*0.5);wg.addColorStop(0,'#7a4a22');wg.addColorStop(1,'#3a200c');c.fillStyle='#0a0604';c.fillRect(-s*0.82,-s*0.52,s*1.64,s*1.04);c.fillStyle=wg;c.fillRect(-s*0.78,-s*0.48,s*1.56,s*0.96);
 c.fillStyle='rgba(0,0,0,.25)';for(let i=1;i<4;i++)c.fillRect(-s*0.78,-s*0.48+i*s*0.24,s*1.56,0.8);
 c.fillStyle='#d8a838';c.fillRect(-s*0.82,-s*0.52,s*0.14,s*1.04);c.fillRect(s*0.68,-s*0.52,s*0.14,s*1.04);c.fillRect(-s*0.12,-s*0.3,s*0.24,s*0.3);
 if(!open){c.fillStyle='#0a0604';c.beginPath();c.moveTo(-s*0.84,-s*0.5);c.quadraticCurveTo(0,-s*1.15,s*0.84,-s*0.5);c.closePath();c.fill();const lg=c.createLinearGradient(0,-s*1.05,0,-s*0.5);lg.addColorStop(0,'#8a5a2a');lg.addColorStop(1,'#4a2a10');c.fillStyle=lg;
  c.beginPath();c.moveTo(-s*0.78,-s*0.52);c.quadraticCurveTo(0,-s*1.08,s*0.78,-s*0.52);c.closePath();c.fill();c.fillStyle='#d8a838';c.fillRect(-s*0.12,-s*0.88,s*0.24,s*0.36)}
 else{c.fillStyle='#2a1406';c.fillRect(-s*0.78,-s*0.62,s*1.56,s*0.14);c.fillStyle='#4a2a10';c.beginPath();c.moveTo(-s*0.8,-s*0.62);c.lineTo(s*0.8,-s*0.62);c.lineTo(s*0.7,-s*1.3);c.lineTo(-s*0.7,-s*1.3);c.closePath();c.fill();c.fillStyle='#d8a838';c.fillRect(-s*0.1,-s*1.28,s*0.2,s*0.66);
  for(let i=0;i<6;i++){const a=t*1.6+i*1.05;const tw=0.5+0.5*Math.sin(t*5+i*2);c.fillStyle='rgba(255,236,150,'+(0.6*tw).toFixed(3)+')';c.beginPath();c.arc(Math.cos(a)*s*0.55,-s*0.55-Math.abs(Math.sin(a*0.7))*s*0.35,1.4+tw,0,TAU);c.fill()}
  const cg=c.createLinearGradient(0,-s*0.6,0,-s*0.4);cg.addColorStop(0,'#fff0a0');cg.addColorStop(1,'#c88a18');c.fillStyle=cg;c.beginPath();c.ellipse(0,-s*0.5,s*0.62,s*0.12,0,0,TAU);c.fill()}
 c.restore()}
function c52DrawTemple(c,t,dt,oy){const fl=H*0.6,cx=W/2;const key=W+'x'+H+'@'+DPR;if(M52.tKey!==key){M52.tCache=c52TBuild();M52.tKey=key;M52.crust=null}
 c.setTransform(1,0,0,1,0,oy*DPR);c.drawImage(M52.tCache,0,0);c.setTransform(DPR,0,0,DPR,0,oy*DPR);
 // light shaft from a crack above the altar
 const pr=0.10+0.03*Math.sin(t*0.9);let g=c.createLinearGradient(0,0,0,fl+H*0.1);g.addColorStop(0,'rgba(255,228,170,'+(pr*1.4).toFixed(3)+')');g.addColorStop(1,'rgba(255,228,170,0)');c.fillStyle=g;
 c.beginPath();c.moveTo(cx-W*0.03,H*0.04);c.lineTo(cx+W*0.035,H*0.04);c.lineTo(cx+W*0.12,fl+H*0.08);c.lineTo(cx-W*0.12,fl+H*0.08);c.closePath();c.fill();
 for(let i=0;i<26;i++){const u=(i*0.6180339)%1;const y=((u*fl+t*(6+i%4*3))%(fl+H*0.06))+H*0.04;const sp=0.03+0.09*(y/fl);const x=cx+(((i*0.37)%1)-0.5)*2*W*sp+Math.sin(t*0.7+i)*4;
  c.fillStyle='rgba(255,240,200,'+(0.15+0.15*Math.sin(t*2+i)).toFixed(3)+')';c.fillRect(x,y,1.6,1.6)}
 // door runes: a slow ring of golden marks + pulse
 const dw=Math.min(W*0.2,H*0.44),rc=fl-H*0.3,rr=dw*0.3;const pu=0.5+0.5*Math.sin(t*1.4);
 c.save();c.translate(cx,rc);c.strokeStyle='rgba(255,196,90,'+(0.35+0.35*pu).toFixed(3)+')';c.lineWidth=1.6;c.shadowColor='rgba(255,180,60,.8)';c.shadowBlur=8;
 for(let k=0;k<12;k++){const a=t*0.15+k*TAU/12;c.beginPath();c.arc(0,0,rr*0.89,a,a+0.26);c.stroke();const mx=Math.cos(a+0.13)*rr*0.89,my=Math.sin(a+0.13)*rr*0.89;c.beginPath();c.moveTo(mx*0.93,my*0.93);c.lineTo(mx*1.06,my*1.06);c.stroke()}
 for(let k=0;k<6;k++){const a=-t*0.22+k*TAU/6;c.beginPath();c.moveTo(Math.cos(a)*rr*0.42,Math.sin(a)*rr*0.42);c.lineTo(Math.cos(a+0.5)*rr*0.6,Math.sin(a+0.5)*rr*0.6);c.lineTo(Math.cos(a+1.05)*rr*0.42,Math.sin(a+1.05)*rr*0.42);c.stroke()}
 c.shadowBlur=0;const eg=c.createRadialGradient(0,0,0,0,0,rr*0.4);eg.addColorStop(0,'rgba(255,210,120,'+(0.35*pu+0.1).toFixed(3)+')');eg.addColorStop(1,'rgba(255,170,60,0)');c.fillStyle=eg;c.beginPath();c.arc(0,0,rr*0.4,0,TAU);c.fill();c.restore();
 // the door is sealed: two chains across it and a padlock
 const dx0=cx-dw/2,y0=fl-H*0.42,y1=fl-H*0.06;const chainLine=(ax,ay,bx,by,sd)=>{const n=Math.max(6,Math.round(Math.hypot(bx-ax,by-ay)/11));const P=[];for(let i=0;i<=n;i++){const u=i/n;P.push({x:ax+(bx-ax)*u,y:ay+(by-ay)*u+Math.sin(u*Math.PI)*6})}c52DrawChainPts(c,P,11,0.3,'none',sd)};
 chainLine(dx0-dw*0.08,y0,dx0+dw*1.08,y1,11);chainLine(dx0+dw*1.08,y0,dx0-dw*0.08,y1,13);
 c.save();c.translate(cx,(y0+y1)/2+4);const lg=c.createLinearGradient(-12,0,12,0);lg.addColorStop(0,'#4a3008');lg.addColorStop(0.5,'#d8a840');lg.addColorStop(1,'#4a3008');
 c.strokeStyle='#8a8478';c.lineWidth=3.2;c.beginPath();c.arc(0,-2,7.5,Math.PI,0);c.stroke();c.fillStyle='#0a0806';c.beginPath();c.roundRect(-13,-3,26,22,4);c.fill();c.fillStyle=lg;c.beginPath();c.roundRect(-12,-2,24,20,3.5);c.fill();
 c.fillStyle='#1a1006';c.beginPath();c.arc(0,6,2.6,0,TAU);c.fill();c.fillRect(-1.1,6,2.2,6);c.restore();
 // altar: chest + candles
 const aTop=fl-H*0.035,aw=dw*0.62;const V=V52();const s=Math.max(12,Math.min(22,H*0.045));
 c52Chest(c,cx,aTop-s*0.52,s,!!V.temple,t,M52.giftT>=0?t-M52.giftT:-1);
 const cand=[[-0.42,0.9],[-0.3,1.3],[0.3,1.15],[0.42,0.8]];for(let i=0;i<cand.length;i++){const x=cx+cand[i][0]*aw,h=s*0.55*cand[i][1];c.fillStyle='#e8dcc0';c.fillRect(x-2.2,aTop-h,4.4,h);c.fillStyle='rgba(0,0,0,.25)';c.fillRect(x+0.8,aTop-h,1.4,h);c52Flame(c,x,aTop-h-1,2.6,t,i*1.7)}
 for(let i=0;i<4;i++){const x=cx+(i<2?-1:1)*dw*(0.95+(i%2)*0.28),y=fl+H*(0.012+(i%2)*0.022),h=s*0.42;c.fillStyle='#d8ccb0';c.fillRect(x-2,y-h,4,h);c52Flame(c,x,y-h-1,2.3,t,i*2.9+1)}
 for(const bx of [W*0.21,W*0.79])c52Flame(c,bx,fl-H*0.3-7,6,t,bx);
 // chains hanging from the vault, swaying slowly
 for(const [hx,hl,sd] of [[W*0.12,H*0.34,1],[W*0.88,H*0.26,2]]){const P=[];const n=Math.round(hl/11);const sw=Math.sin(t*0.7+sd)*0.06;for(let i=0;i<=n;i++){const u=i/n;P.push({x:hx+Math.sin(sw*u*1.2)*hl*u,y:H*0.03+Math.cos(sw*u)*hl*u})}c52DrawChainPts(c,P,11,Math.sin(t*0.5+sd)*1.2,sd===1?'hook':'lock',sd+20)}
 // low fog over the floor
 for(let i=0;i<5;i++){const x=((i*0.29+t*0.012*(1+i%2))%1.4-0.2)*W,y=fl+H*(0.06+i*0.05);const fg=c.createRadialGradient(x,y,0,x,y,W*0.25);fg.addColorStop(0,'rgba(170,160,150,.06)');fg.addColorStop(1,'rgba(170,160,150,0)');c.fillStyle=fg;c.fillRect(x-W*0.25,y-W*0.25,W*0.5,W*0.5)}
 // vault crust between the park floor and the temple
 if(!M52.crust){const R=mulberry(99);const P=[];for(let x=0;x<=W+20;x+=14+R()*16)P.push([x,H*0.035+R()*H*0.035+(R()<0.18?H*0.04*R():0)]);M52.crust=P}
 c.fillStyle='#070605';c.beginPath();c.moveTo(0,-H*0.06);for(const [x,y] of M52.crust)c.lineTo(x,y);c.lineTo(W,-H*0.06);c.closePath();c.fill();
 c.strokeStyle='rgba(255,214,160,.08)';c.lineWidth=1.2;c.beginPath();M52.crust.forEach(([x,y],i)=>i?c.lineTo(x,y):c.moveTo(x,y));c.stroke();
 const vg=c.createRadialGradient(cx,H*0.5,H*0.25,cx,H*0.5,W*0.75);vg.addColorStop(0,'rgba(0,0,0,0)');vg.addColorStop(1,'rgba(0,0,0,.75)');c.fillStyle=vg;c.fillRect(0,0,W,H)}
/* ---------- camera + screen flow ---------- */
function c52TempleEnter(){if(mode!=='menu'||M52.tgt===1)return;M52.tgt=1;M52.grab=null;const m=$('menu');m.style.pointerEvents='none';
 try{AU.tone(70,1.3,'sine',0.16,{slide:45});AU.noise(0.9,0.05,{f:500})}catch(e){}}
function c52TempleLeave(){if(mode!=='temple52')return;M52.tgt=0;setMode('menu');const m=$('menu');m.style.opacity='0';m.style.pointerEvents='none';try{AU.tone(50,1.1,'sine',0.12,{slide:75})}catch(e){}}
function c52Arrive(){const m=$('menu');m.style.opacity='';m.style.pointerEvents='';setMode('temple52');const tp=$('temple52');tp.style.opacity='0';M52.tin=0;c52TempleText();c52UpdCells();if(!V52().temple)M52.giftPend=0.7}
{const _rm=renderMenuBG;renderMenuBG=function(t,dt){
 if(mode!=='menu'&&mode!=='temple52'){if(M52.p||M52.tgt){M52.p=0;M52.tgt=0;M52.cam=0;const m=$('menu');m.style.opacity='';m.style.pointerEvents=''}M52.grab=null}
 const sp=dt/1.3;if(M52.tgt>M52.p)M52.p=Math.min(M52.tgt,M52.p+sp);else if(M52.tgt<M52.p)M52.p=Math.max(M52.tgt,M52.p-sp);M52.cam=c52Ease(M52.p);
 if(mode==='menu'){const m=$('menu');if(M52.tgt===1){m.style.opacity=String(Math.max(0,1-M52.cam*2.2));if(M52.p>=1)c52Arrive()}
  else if(M52.p>0||m.style.opacity==='0'||(m.style.opacity&&m.style.opacity!=='1')){m.style.opacity=String(Math.max(0,Math.min(1,1-M52.cam*2.2)));if(M52.p<=0){m.style.opacity='';m.style.pointerEvents=''}}}
 if(mode==='temple52'){M52.tin=Math.min(1,M52.tin+dt*3);$('temple52').style.opacity=String(M52.tin);if(M52.giftPend>0){M52.giftPend-=dt;if(M52.giftPend<=0){M52.giftPend=-1;M52.giftT=t;c52TempleGift();c52TempleText()}}}
 const off=M52.cam*H;
 if(off<H-0.5){if(off>0.01){M52.yo=off*DPR;try{_rm(t,dt)}finally{M52.yo=0}}else _rm(t,dt);
  if(mode==='menu'||mode==='temple52'){if(!M52.ch||M52.key!==W+'x'+H)c52ChainInit();M52.clinkT-=dt;M52.acc+=Math.min(dt,0.1);let k=0;while(M52.acc>=1/120&&k<12){c52ChainStep(1/120,t);M52.acc-=1/120;k++}if(k>=12)M52.acc=0;
   ctx.setTransform(DPR,0,0,DPR,0,-off*DPR);for(const C of M52.ch)c52DrawChainPts(ctx,C.pts,C.L,C.tw,C.end,C.seed)}}
 if(off>0.01){ctx.setTransform(DPR,0,0,DPR,0,0);c52DrawTemple(ctx,t,dt,H-off)}
 ctx.setTransform(DPR,0,0,DPR,0,0)}}
{const _gb=window.__gameBack;window.__gameBack=function(){if(mode==='temple52'){c52TempleLeave();return true}if(mode==='menu'&&M52.tgt===1)return true;return _gb()}}
