/* WW Unity platform: paints the laid-out DOM into the UI layer canvas; records hit regions; CSS animations/transitions. */
'use strict';
let __paintDirty=true,__uiCanvas=null,__uiCtx=null,__hitList=[],__gameCanvasEl=null,__anyAnim=false,__nowMs=0,__dprUI=1;
function __touchPaint(){__paintDirty=true}
const __animState=new WeakMap();
function __animTime(){return __nowMs}
/* ---- CSS animation evaluation (paint-time properties: opacity, transform, filter) ---- */
function __parseTime(s){if(!s)return 0;s=s.trim();if(s.endsWith('ms'))return parseFloat(s);if(s.endsWith('s'))return parseFloat(s)*1000;return parseFloat(s)||0}
function __parseAnim(v){const out=[];for(const part of __splitTop(v,',')){const t=__splitTop(part,' ');const a={name:null,dur:0,delay:0,iter:1,ease:'ease',fill:'none',dir:'normal'};let times=0;for(const x of t){if(/^-?[\d.]+m?s$/.test(x)){if(times===0)a.dur=__parseTime(x);else a.delay=__parseTime(x);times++}else if(x==='infinite')a.iter=Infinity;else if(/^[\d.]+$/.test(x))a.iter=parseFloat(x);else if(/^(ease|linear|ease-in|ease-out|ease-in-out|step-start|step-end)$/.test(x)||/^(cubic-bezier|steps)\(/.test(x))a.ease=x;else if(/^(forwards|backwards|both|none)$/.test(x))a.fill=x;else if(/^(normal|reverse|alternate|alternate-reverse)$/.test(x))a.dir=x;else if(x!=='running'&&x!=='paused')a.name=x}if(a.name)out.push(a)}return out}
function __bez(x1,y1,x2,y2){return t=>{if(t<=0)return 0;if(t>=1)return 1;let lo=0,hi=1,u=t;for(let i=0;i<30;i++){u=(lo+hi)/2;const x=3*(1-u)*(1-u)*u*x1+3*(1-u)*u*u*x2+u*u*u;if(x<t)lo=u;else hi=u}return 3*(1-u)*(1-u)*u*y1+3*(1-u)*u*u*y2+u*u*u}}
const __EASE={ease:__bez(.25,.1,.25,1),linear:t=>t,'ease-in':__bez(.42,0,1,1),'ease-out':__bez(0,0,.58,1),'ease-in-out':__bez(.42,0,.58,1)};
function __easeFn(e){if(__EASE[e])return __EASE[e];const m=/^cubic-bezier\(([^)]+)\)$/.exec(e);if(m){const p=m[1].split(',').map(Number);return __EASE[e]=__bez(p[0],p[1],p[2],p[3])}const s=/^steps\((\d+)/.exec(e);if(s){const n=+s[1];return t=>Math.floor(t*n)/n}if(e==='step-start')return t=>t>0?1:0;if(e==='step-end')return t=>t>=1?1:0;return __EASE.ease}
function __animValues(e,cs){/* returns {opacity, transform, filter} overrides or null */const av=cs.animation;if(!av||av==='none'){if(__animState.has(e))__animState.delete(e);return null}
  let st=__animState.get(e);const now=__animTime();if(!st||st.key!==av){st={key:av,start:now,list:__parseAnim(av)};__animState.set(e,st)}
  const out={};let active=false;
  for(const a of st.list){const kf=__keyframes[a.name];if(!kf||!(a.dur>0))continue;let t=(now-st.start-a.delay)/a.dur;if(t<0){if(a.fill!=='backwards'&&a.fill!=='both')continue;t=0}
    let it=Math.floor(t);if(t>=a.iter){if(a.fill!=='forwards'&&a.fill!=='both')continue;t=a.iter;it=Math.ceil(a.iter)-1;}else active=true;
    let p=t-it;if(t>=a.iter)p=a.iter-it||1;if(a.dir==='reverse'||(a.dir==='alternate'&&it%2)||(a.dir==='alternate-reverse'&&!(it%2)))p=1-p;
    /* gather frames per property */const props={};for(const f of kf)for(const off of f.offs)for(const[k,v] of f.ds){(props[k]||(props[k]=[])).push({off,v})}
    for(const k in props){const fr=props[k].sort((x,y)=>x.off-y.off);const base=k==='opacity'?cs.opacity:k==='transform'?cs.transform:k==='filter'?cs.filter:cs[k];if(fr[0].off>0)fr.unshift({off:0,v:base});if(fr[fr.length-1].off<1)fr.push({off:1,v:base});
      let i=0;while(i<fr.length-2&&p>fr[i+1].off)i++;const A=fr[i],B=fr[i+1];const loc=B.off>A.off?(p-A.off)/(B.off-A.off):0;const ep=__easeFn(a.ease)(Math.max(0,Math.min(1,loc)));out[k]=__interp(k,A.v,B.v,ep)}}
  if(active)__anyAnim=true;return out}
function __interp(k,a,b,t){if(k==='opacity')return String(parseFloat(a)+(parseFloat(b)-parseFloat(a))*t);
  if(k==='transform'||k==='filter'){const fa=__parseFns(a),fb=__parseFns(b);if(fa.length===fb.length&&fa.every((f,i)=>f.n===fb[i].n)){return fa.map((f,i)=>f.n+'('+f.a.map((x,j)=>{const y=fb[i].a[j];const nx=parseFloat(x),ny=parseFloat(y);const u=(/[a-z%]+$/.exec(x)||/[a-z%]+$/.exec(y||'')||[''])[0];return(nx+(ny-nx)*t)+u}).join(',')+')').join(' ')}
    if(fa.length===0||fb.length===0){const src=fa.length?fa:fb;const id={translate:'0',translatex:'0',translatey:'0',scale:'1',scalex:'1',scaley:'1',rotate:'0deg',blur:'0px',brightness:'1',grayscale:'0',opacity:'1',saturate:'1',contrast:'1'};const z=src.map(f=>({n:f.n,a:f.a.map(()=>id[f.n.toLowerCase()]||'0')}));const A=fa.length?fa:z,B=fb.length?fb:z;return __interp(k,A.map(f=>f.n+'('+f.a.join(',')+')').join(' '),B.map(f=>f.n+'('+f.a.join(',')+')').join(' '),t)}
    return t<0.5?a:b}
  const na=parseFloat(a),nb=parseFloat(b);if(!isNaN(na)&&!isNaN(nb)){const u=(/[a-z%]+$/.exec(b)||[''])[0];return(na+(nb-na)*t)+u}return t<0.5?a:b}
function __parseFns(s){const out=[];if(!s||s==='none')return out;const re=/([a-zA-Z-]+)\(([^)]*)\)/g;let m;while((m=re.exec(s)))out.push({n:m[1],a:m[2].split(/\s*,\s*|\s+/).filter(Boolean)});return out}
/* ---- transitions (opacity/transform: paint-time; others ignored) ---- */
const __trState=new WeakMap();
function __transitionVal(e,cs,prop,cur){const tv=cs.transition;if(!tv||tv==='none'||tv==='all 0s ease 0s')return cur;let dur=0,delay=0,ease='ease';let match=false;for(const part of __splitTop(tv,',')){const t=__splitTop(part,' ');const p=t.find(x=>/^[a-z-]+$/.test(x)&&!/^(ease|linear|ease-in|ease-out|ease-in-out)$/.test(x))||'all';if(p===prop||p==='all'){match=true;const ts=t.filter(x=>/^-?[\d.]+m?s$/.test(x));dur=__parseTime(ts[0]);delay=__parseTime(ts[1]);ease=t.find(x=>/^(ease|linear|ease-in|ease-out|ease-in-out)$|^cubic-bezier/.test(x))||'ease'}}
  if(!match||!(dur>0))return cur;let m=__trState.get(e);if(!m){m={};__trState.set(e,m)}const s=m[prop];const now=__animTime();
  if(!s){m[prop]={from:cur,to:cur,start:now-1e6,dur,delay,ease,last:cur};return cur}
  if(s.to!==cur){const shown=s.last;m[prop]={from:shown,to:cur,start:now,dur,delay,ease,last:shown}}
  const S=m[prop];const t=(now-S.start-S.delay)/S.dur;if(t>=1){S.last=S.to;return S.to}if(t<0){__anyAnim=true;S.last=S.from;return S.from}__anyAnim=true;const v=__interp(prop,S.from,S.to,__easeFn(S.ease)(t));S.last=v;return v}
/* ---- helpers ---- */
function __rr(b){/* border-box radii [tlx,tly,trx,try,brx,bry,blx,bly] from computed style */const cs=b.cs;const w=b.bw,h=b.bh;const r=[];for(const c of['top-left','top-right','bottom-right','bottom-left']){const v=cs['border-'+c+'-radius']||'0';const p=__splitTop(v,' ');const rx=__px(p[0],{pct:w,fs:cs.__fs}),ry=__px(p[1]||p[0],{pct:h,fs:cs.__fs});r.push(Math.max(0,rx),Math.max(0,ry))}
  /* scale down overlapping radii */let f=1;const chk=(a,bb,len)=>{if(a+bb>len&&a+bb>0)f=Math.min(f,len/(a+bb))};chk(r[0],r[2],w);chk(r[4],r[6],w);chk(r[1],r[7],h);chk(r[3],r[5],h);if(f<1)for(let i=0;i<8;i++)r[i]*=f;return r}
function __rrPath(c,x,y,w,h,r){c.beginPath();if(!r||r.every(v=>v<=0)){c.rect(x,y,w,h);return}w=Math.max(0,w);h=Math.max(0,h);
  const k=0.5522847498;const[tlx,tly,trx,tryy,brx,bry,blx,bly]=r.map(v=>Math.max(0,v));
  c.moveTo(x+tlx,y);c.lineTo(x+w-trx,y);if(trx>0||tryy>0)c.bezierCurveTo(x+w-trx+trx*k,y,x+w,y+tryy-tryy*k,x+w,y+tryy);c.lineTo(x+w,y+h-bry);if(brx>0||bry>0)c.bezierCurveTo(x+w,y+h-bry+bry*k,x+w-brx+brx*k,y+h,x+w-brx,y+h);c.lineTo(x+blx,y+h);if(blx>0||bly>0)c.bezierCurveTo(x+blx-blx*k,y+h,x,y+h-bly+bly*k,x,y+h-bly);c.lineTo(x,y+tly);if(tlx>0||tly>0)c.bezierCurveTo(x,y+tly-tly*k,x+tlx-tlx*k,y,x+tlx,y);c.closePath()}
function __rrAppend(c,x,y,w,h,r){/* append without beginPath */const k=0.5522847498;const[tlx,tly,trx,tryy,brx,bry,blx,bly]=r.map(v=>Math.max(0,v));c.moveTo(x+tlx,y);c.lineTo(x+w-trx,y);c.bezierCurveTo(x+w-trx+trx*k,y,x+w,y+tryy-tryy*k,x+w,y+tryy);c.lineTo(x+w,y+h-bry);c.bezierCurveTo(x+w,y+h-bry+bry*k,x+w-brx+brx*k,y+h,x+w-brx,y+h);c.lineTo(x+blx,y+h);c.bezierCurveTo(x+blx-blx*k,y+h,x,y+h-bly+bly*k,x,y+h-bly);c.lineTo(x,y+tly);c.bezierCurveTo(x,y+tly-tly*k,x+tlx-tlx*k,y,x+tlx,y);c.closePath()}
function __shrinkR(r,t,ri,b,l){return[Math.max(0,r[0]-l),Math.max(0,r[1]-t),Math.max(0,r[2]-ri),Math.max(0,r[3]-t),Math.max(0,r[4]-ri),Math.max(0,r[5]-b),Math.max(0,r[6]-l),Math.max(0,r[7]-b)]}
function __expandR(r,s){return r.map(v=>v>0?Math.max(0,v+s):0)}
function __shadows(v){if(!v||v==='none')return[];return __splitTop(v,',').map(s=>{const t=__splitTop(s,' ');let inset=false,col=null;const nums=[];for(const x of t){if(x==='inset')inset=true;else if(/^-?[\d.]+(px|em)?$/.test(x)||x==='0')nums.push(x);else col=x}return{inset,ox:parseFloat(nums[0])||0,oy:parseFloat(nums[1])||0,blur:parseFloat(nums[2])||0,spread:parseFloat(nums[3])||0,col:col||'rgba(0,0,0,1)'}})}
function __gradStops(c,g,parts,len){/* parts: color stops text; len: gradient length in px */const stops=[];for(const p of parts){const t=__splitTop(p,' ');if(!t.length)continue;const col=t[0];const pos=t.slice(1).map(x=>/%$/.test(x)?parseFloat(x)/100:__px(x,{pct:len,fs:16})/len);if(!__parseColor(col)){/* color hint */continue}if(pos.length===0)stops.push({col,pos:null});else for(const q of pos)stops.push({col,pos:q})}
  if(!stops.length)return;if(stops[0].pos==null)stops[0].pos=0;if(stops[stops.length-1].pos==null)stops[stops.length-1].pos=1;let last=0;for(let i=0;i<stops.length;i++){if(stops[i].pos!=null){stops[i].pos=Math.max(last,stops[i].pos);last=stops[i].pos}else{let j=i;while(stops[j].pos==null)j++;const a=stops[i-1].pos,b=stops[j].pos;for(let k=i;k<j;k++)stops[k].pos=a+(b-a)*(k-i+1)/(j-i+1);i=j-1}}
  for(const s of stops)g.addColorStop(Math.max(0,Math.min(1,s.pos)),s.col)}
function __paintGradient(c,img,x,y,w,h){const m=/^(repeating-)?(linear|radial|conic)-gradient\((.*)\)$/s.exec(img.trim());if(!m)return;const kind=m[2];const parts=__splitTop(m[3],',');let g;
  if(kind==='linear'){let ang=Math.PI;/* to bottom */const f=parts[0].trim();if(/^-?[\d.]+(deg|rad|turn|grad)$/.test(f)){const n=parseFloat(f);ang=f.endsWith('rad')?n:f.endsWith('turn')?n*2*Math.PI:f.endsWith('grad')?n*Math.PI/200:n*Math.PI/180;parts.shift()}else if(f.startsWith('to ')){const d=f.slice(3).trim().split(/\s+/);const has=s=>d.indexOf(s)>=0;if(d.length===1){ang={top:0,right:Math.PI/2,bottom:Math.PI,left:Math.PI*1.5}[d[0]]}else{/* corner */const ax=has('right')?1:-1,ay=has('bottom')?1:-1;ang=Math.atan2(ax*h,-ay*w);/* perpendicular to the diagonal */ang=Math.atan2(ax*h,-ay*w);ang=Math.atan2(ax/w,-ay/h);}parts.shift()}
    const sx=Math.sin(ang),sy=-Math.cos(ang);const L=Math.abs(w*Math.sin(ang))+Math.abs(h*Math.cos(ang));const cx=x+w/2,cy=y+h/2;g=c.createLinearGradient(cx-sx*L/2,cy-sy*L/2,cx+sx*L/2,cy+sy*L/2);__gradStops(c,g,parts,L);c.fillStyle=g;c.fillRect(x,y,w,h);return}
  if(kind==='radial'){let shape='ellipse',size='farthest-corner',px=0.5,py=0.5;let rx0=null,ry0=null;const f=parts[0].trim();if(!__parseColor(__splitTop(f,' ')[0])){parts.shift();const at=f.split(/\bat\b/);const pre=at[0].trim();if(pre){for(const t of pre.split(/\s+/)){if(t==='circle'||t==='ellipse')shape=t;else if(/^(closest|farthest)-(side|corner)$/.test(t))size=t;else if(/^[\d.]/.test(t)){if(rx0==null)rx0=t;else ry0=t}}}
      if(at[1]){const p=at[1].trim().split(/\s+/);const kw={left:0,center:0.5,right:1,top:0,bottom:1};const v0=p[0],v1=p[1]||'center';const pv=(v,dim)=>kw[v]!==undefined?kw[v]:/%$/.test(v)?parseFloat(v)/100:__px(v,{pct:dim,fs:16})/dim;if(v0==='top'||v0==='bottom'){py=pv(v0,h);px=pv(v1,w)}else{px=pv(v0,w);py=pv(v1,h)}}}
    const cx=x+px*w,cy=y+py*h;const dl=cx-x,dr=x+w-cx,dt=cy-y,db=y+h-cy;let rx,ry;
    if(rx0!=null){rx=/%$/.test(rx0)?parseFloat(rx0)/100*w:parseFloat(rx0);ry=ry0!=null?(/%$/.test(ry0)?parseFloat(ry0)/100*h:parseFloat(ry0)):rx}
    else if(shape==='circle'){const cs=[Math.hypot(dl,dt),Math.hypot(dr,dt),Math.hypot(dl,db),Math.hypot(dr,db)];const ss=[dl,dr,dt,db];rx=ry=size==='closest-side'?Math.min(...ss):size==='farthest-side'?Math.max(...ss):size==='closest-corner'?Math.min(...cs):Math.max(...cs)}
    else{const sx=size.indexOf('closest')===0?Math.min(dl,dr):Math.max(dl,dr),sy=size.indexOf('closest')===0?Math.min(dt,db):Math.max(dt,db);if(size.endsWith('side')){rx=sx;ry=sy}else{rx=sx*Math.SQRT2;ry=sy*Math.SQRT2}}
    rx=Math.max(rx,0.01);ry=Math.max(ry,0.01);c.save();c.translate(cx,cy);c.scale(1,ry/rx);g=c.createRadialGradient(0,0,0,0,0,rx);__gradStops(c,g,parts,rx);c.fillStyle=g;c.fillRect(-dl-1,(-dt-1)*rx/ry,w+2,(h+2)*rx/ry);c.restore();return}
  if(kind==='conic'){let from=0,px=0.5,py=0.5;const f=parts[0].trim();if(/^(from|at)\b/.test(f)){parts.shift();const fm=/from\s+(-?[\d.]+)(deg|turn|rad)?/.exec(f);if(fm){const n=parseFloat(fm[1]);from=fm[2]==='turn'?n*2*Math.PI:fm[2]==='rad'?n:n*Math.PI/180}const am=/at\s+([\d.]+)%\s+([\d.]+)%/.exec(f);if(am){px=+am[1]/100;py=+am[2]/100}}
    const pp=parts.map(p=>p.replace(/(-?[\d.]+)turn/g,(m,n)=>(n*100)+'%').replace(/(-?[\d.]+)deg/g,(m,n)=>(n/3.6)+'%'));g=c.createConicGradient(from-Math.PI/2,x+px*w,y+py*h);__gradStops(c,g,pp,1);c.fillStyle=g;c.fillRect(x,y,w,h)}}
/* ---- main paint ---- */
function __renderUI(force){__layoutNow();if(!__paintDirty&&!__anyAnim&&!force)return false;__paintDirty=false;__anyAnim=false;
  const W=window.innerWidth,H=window.innerHeight,dpr=__dprUI;if(!__uiCanvas){__uiCanvas=document.createElement('canvas');__uiCtx=__uiCanvas.getContext('2d')}
  const pw=Math.round(W*dpr),ph=Math.round(H*dpr);if(__uiCanvas.width!==pw||__uiCanvas.height!==ph){__uiCanvas.width=pw;__uiCanvas.height=ph}
  const c=__uiCtx;c.setTransform(1,0,0,1,0,0);c.globalCompositeOperation='copy';c.fillStyle='rgba(0,0,0,0)';c.fillRect(0,0,pw,ph);c.globalCompositeOperation='source-over';c.setTransform(dpr,0,0,dpr,0,0);
  __hitList=[];__gameRect=null;const root=document.documentElement;if(root&&root._box)__paintContext(c,root,[]);
  return true}
let __gameRect=null;
function __isStacking(e,cs){if(e===document.documentElement)return true;const pos=cs.position!=='static';const z=cs['z-index'];if(pos&&z!=='auto')return true;if(parseFloat(cs.opacity)<1)return true;if(cs.transform!=='none'||cs.filter!=='none')return true;if(cs.animation&&cs.animation!=='none')return true;if(cs.transition&&cs.transition!=='none'&&/opacity|transform|all/.test(cs.transition))return true;if(pos&&cs.position==='fixed')return true;return false}
function __zOf(cs){const z=cs['z-index'];return z==='auto'?0:parseInt(z,10)||0}
function __hidden(cs){return cs.visibility==='hidden'||cs.visibility==='collapse'}
/* chain: list of {clip:[x,y,w,h,r], sx, sy} applied from stacking root down to the element's parent */
function __paintContext(c,e,chain){const cs=e._cs,b=e._box;if(!b||cs.display==='none')return;
  c.save();
  /* ancestor clips/scroll offsets (relative to the parent stacking context) */
  if(cs.position!=='fixed')__applyChain(c,chain);
  let opacity=parseFloat(cs.opacity),tf=cs.transform,flt=cs.filter;const av=__animValues(e,cs);if(av){if(av.opacity!=null)opacity=parseFloat(av.opacity);if(av.transform!=null)tf=av.transform;if(av.filter!=null)flt=av.filter}
  opacity=parseFloat(__transitionVal(e,cs,'opacity',String(opacity)));tf=__transitionVal(e,cs,'transform',tf);
  if(!(opacity>0.001)){c.restore();return}
  const rdx=b._relDx||0,rdy=b._relDy||0;
  if(tf&&tf!=='none'){const o=__splitTop(cs['transform-origin']||'50% 50%',' ');const ox=b.bx+__px(o[0]||'50%',{pct:b.bw,fs:cs.__fs}),oy=b.by+__px(o[1]||'50%',{pct:b.bh,fs:cs.__fs});c.translate(ox,oy);__applyTransform(c,tf,b);c.translate(-ox,-oy)}
  const layer=opacity<1||(flt&&flt!=='none');if(layer)c._layer(opacity,flt&&flt!=='none'?flt:'none');
  /* collect descendants into this context */
  const neg=[],zero=[],pos=[];__gather(e,neg,zero,pos,[],e);
  __paintBox(c,e);
  const own=__ownClip(c,e);/* clip/scroll for content */
  const innerChain=own?[own]:[];
  neg.sort((a,b2)=>a.z-b2.z);for(const it of neg)__paintContext(c,it.el,innerChain.concat(it.chain));
  __paintFlow(c,e,innerChain);
  for(const it of zero)__paintContext(c,it.el,innerChain.concat(it.chain));
  pos.sort((a,b2)=>a.z-b2.z);for(const it of pos)__paintContext(c,it.el,innerChain.concat(it.chain));
  if(layer)c.restore();
  c.restore()}
function __applyChain(c,chain){for(const k of chain){if(k.clip){const r=k.clip;c.beginPath();if(r[4])__rrAppend(c,r[0],r[1],r[2],r[3],r[4]);else c.rect(r[0],r[1],r[2],r[3]);c.clip();const m=c._s.m,d=__dprUI;c._s.clips.push({x:r[0],y:r[1],w:r[2],h:r[3],m:[m[0]/d,m[1]/d,m[2]/d,m[3]/d,m[4]/d,m[5]/d]})}if(k.sx||k.sy)c.translate(-k.sx,-k.sy)}}
function __ownClip(c,e){const cs=e._cs,b=e._box;if(cs.overflowX==='visible'&&cs.overflowY==='visible')return null;if(e===document.documentElement||e===document.body){/* viewport clip only */return{clip:[0,0,innerWidth,innerHeight,null],sx:e.scrollLeft_,sy:e.scrollTop_}}
  const r=__rr({cs,bw:b.bw,bh:b.bh});const ir=__shrinkR(r,b.btw,b.brw,b.bbw,b.blw);const has=ir.some(v=>v>0);return{clip:[b.bx+b.blw,b.by+b.btw,b.pw,b.ph,has?ir:null],sx:e.scrollLeft_||0,sy:e.scrollTop_||0}}
function __gather(e,neg,zero,pos,chain,root){if(e._peAbs)for(const pe of e._peAbs)if(pe._box)zero.push({el:pe,z:__zOf(pe._cs),chain:chain.slice()});for(const ch of e.childNodes){if(ch.nodeType!==1)continue;const cs=ch._cs;if(!cs||cs.display==='none'||!ch._box)continue;
    if(ch!==root&&__isStacking(ch,cs)){const z=__zOf(cs);const it={el:ch,z,chain:chain.slice()};if(z<0)neg.push(it);else if(z>0)pos.push(it);else zero.push(it);continue}
    if(cs.position!=='static'){zero.push({el:ch,z:0,chain:chain.slice(),pseudo:true});continue}
    const own=__ownClipFor(ch);__gather(ch,neg,zero,pos,own?chain.concat([own]):chain,root)}}
function __ownClipFor(e){const cs=e._cs;if(cs.overflowX==='visible'&&cs.overflowY==='visible')return null;const b=e._box;const r=__rr({cs,bw:b.bw,bh:b.bh});const ir=__shrinkR(r,b.btw,b.brw,b.bbw,b.blw);return{clip:[b.bx+b.blw,b.by+b.btw,b.pw,b.ph,ir.some(v=>v>0)?ir:null],sx:e.scrollLeft_||0,sy:e.scrollTop_||0}}
function __paintFlow(c,e,chain){/* paint in-flow content of e (inline lines + non-positioned children) */const b=e._box;
  __paintLines(c,e,b);
  for(const ch of e.childNodes){if(ch.nodeType!==1)continue;const cs=ch._cs;if(!cs||cs.display==='none'||!ch._box)continue;if(__isStacking(ch,cs)||cs.position!=='static')continue;if(ch._atomic)continue;
    __paintBox(c,ch);const own=__ownClipFor(ch);if(own){c.save();__applyChain(c,[own]);__paintFlow(c,ch,[]);c.restore()}else __paintFlow(c,ch,chain)}}
function __paintLines(c,e,b){const all=[];if(b.lines)all.push(b.lines);if(b.anonLines)all.push(...b.anonLines);if(!all.length)return;
  for(const lines of all){for(const ln of lines){for(const f of ln.frags){if(f.t==='ib')__paintInlineBox(c,f)}
    for(const f of ln.frags){if(f.t==='tx'){if(f.text&&f.text!==' ')__paintText(c,f);__hitPush(c,f.el,f.x,ln.y,f.w,ln.h)}else if(f.t==='atom'){const a=f.el;const cs=a._cs;if(__isStacking(a,cs)||cs.position!=='static')continue;__paintBox(c,a);const own=__ownClipFor(a);if(own){c.save();__applyChain(c,[own]);__paintFlow(c,a,[]);c.restore()}else __paintFlow(c,a,[])}}}}}
function __paintInlineBox(c,f){const cs=f.el._cs;if(__hidden(cs))return;const E=f.E;const x=f.x,y=f.y,w=f.w,h=f.h;const r=__rr({cs,bw:w,bh:h});
  const bg=__parseColor(cs['background-color']);if(bg&&bg[3]>0){c.fillStyle=cs['background-color'];__rrPath(c,x,y,w,h,r);c.fill()}
  if(cs['background-image']&&cs['background-image']!=='none'){c.save();__rrPath(c,x,y,w,h,r);c.clip();for(const img of __splitTop(cs['background-image'],',').reverse())if(img!=='none')__paintGradient(c,img,x,y,w,h);c.restore()}
  if(E.bt||E.bb||E.bl||E.br)__paintBorders(c,cs,x,y,w,h,r,f.first?E.bl:0,E.bt,f.last?E.br:0,E.bb);
  __hitPush(c,f.el,x,y,w,h)}
function __paintText(c,f){const cs=f.cs;if(__hidden(cs))return;c.font=f.font;c.textBaseline='alphabetic';c.textAlign='left';c._letterSpacing(f.ls||0);
  const sh=__shadows(cs['text-shadow']);const dpr=__dprUI;
  if(sh.length){for(let i=sh.length-1;i>=0;i--){const s=sh[i];c.save();c.shadowColor=s.col;c.shadowBlur=s.blur*dpr;c.shadowOffsetX=(s.ox+10000)*dpr;c.shadowOffsetY=s.oy*dpr;c.fillStyle='#000';c.fillText(f.text,f.x-10000,f.y);c.restore()}}
  c.fillStyle=cs.color;c.fillText(f.text,f.x,f.y);const td=cs['text-decoration'];if(td&&td.indexOf('underline')>=0){c.fillRect(f.x,f.y+1.5,f.w,1)}if(td&&td.indexOf('line-through')>=0){c.fillRect(f.x,f.y-cs.__fs*0.3,f.w,1)}c._letterSpacing(0)}
function __paintBorders(c,cs,x,y,w,h,r,bl,bt,br,bb){const cols={t:cs['border-top-color'],r:cs['border-right-color'],b:cs['border-bottom-color'],l:cs['border-left-color']};for(const k in cols){if(/currentcolor/i.test(cols[k]))cols[k]=cs.color}
  const sty={t:cs['border-top-style'],r:cs['border-right-style'],b:cs['border-bottom-style'],l:cs['border-left-style']};
  const ir=__shrinkR(r,bt,br,bb,bl);const same=cols.t===cols.r&&cols.r===cols.b&&cols.b===cols.l&&(bt>0)+(br>0)+(bb>0)+(bl>0)===4;
  const dashed=sty.t==='dashed'||sty.t==='dotted';
  if(dashed&&same&&bt===br&&bt===bb&&bt===bl){c.save();c.strokeStyle=cols.t;c.lineWidth=bt;c.setLineDash(sty.t==='dotted'?[bt,bt]:[bt*3,bt*3]);__rrPath(c,x+bt/2,y+bt/2,w-bt,h-bt,__shrinkR(r,bt/2,bt/2,bt/2,bt/2));c.stroke();c.restore();return}
  const ring=()=>{c.beginPath();if(r.some(v=>v>0)){__rrAppend(c,x,y,w,h,r);__rrAppend(c,x+bl,y+bt,Math.max(0,w-bl-br),Math.max(0,h-bt-bb),ir)}else{c.rect(x,y,w,h);c.rect(x+bl,y+bt,Math.max(0,w-bl-br),Math.max(0,h-bt-bb))}};
  const inset3d=s=>s==='inset'||s==='outset'||s==='groove'||s==='ridge';
  if(same&&!inset3d(sty.t)){c.fillStyle=cols.t;ring();c.fill('evenodd');return}
  /* per side: clip ring to trapezoid */const cx=x+w/2,cy=y+h/2;
  const side=(k,wd,poly,col,st)=>{if(wd<=0||st==='none'||st==='hidden')return;let cc=col;if(inset3d(st)){const p=__parseColor(col)||[0,0,0,1];const dark=(k==='t'||k==='l')===(st==='inset'||st==='groove');const f=dark?0.6:1;cc='rgba('+Math.round(p[0]*f)+','+Math.round(p[1]*f)+','+Math.round(p[2]*f)+','+p[3]+')'}c.save();ring();c.clip('evenodd');c.beginPath();c.moveTo(poly[0],poly[1]);for(let i=2;i<poly.length;i+=2)c.lineTo(poly[i],poly[i+1]);c.closePath();c.clip();c.fillStyle=cc;c.fillRect(x,y,w,h);c.restore()};
  side('t',bt,[x,y,x+w,y,x+w-br,y+bt,x+bl,y+bt],cols.t,sty.t);
  side('r',br,[x+w,y,x+w,y+h,x+w-br,y+h-bb,x+w-br,y+bt],cols.r,sty.r);
  side('b',bb,[x,y+h,x+w,y+h,x+w-br,y+h-bb,x+bl,y+h-bb],cols.b,sty.b);
  side('l',bl,[x,y,x,y+h,x+bl,y+h-bb,x+bl,y+bt],cols.l,sty.l)}
function __paintBox(c,e){const cs=e._cs,b=e._box;if(!b||b.inl)return;const x=b.bx,y=b.by,w=b.bw,h=b.bh;if(e===__gameCanvasEl){__gameRect=[x,y,w,h];c.clearRect(x,y,w,h);__hitPush(c,e,x,y,w,h);return}
  if(__hidden(cs)){if(e._tag!=='svg')__paintReplaced(c,e,true);return}
  const r=__rr({cs,bw:w,bh:h});const dpr=__dprUI;
  /* outer shadows */
  const shs=__shadows(cs['box-shadow']);
  for(let i=shs.length-1;i>=0;i--){const s=shs[i];if(s.inset)continue;c.save();c.beginPath();c.rect(-1e5,-1e5,2e5+innerWidth,2e5+innerHeight);if(r.some(v=>v>0))__rrAppend(c,x,y,w,h,r);else c.rect(x,y,w,h);c.clip('evenodd');
    c.shadowColor=s.col;c.shadowBlur=s.blur*dpr;c.shadowOffsetX=(s.ox+20000)*dpr;c.shadowOffsetY=s.oy*dpr;c.fillStyle='#000';const sp=s.spread;__rrPath(c,x-sp-20000,y-sp,w+sp*2,h+sp*2,__expandR(r,sp));c.fill();c.restore()}
  /* background */
  const bgc=cs['background-color'];const pc=__parseColor(bgc);
  const bimg=cs['background-image'];
  if((pc&&pc[3]>0)||(bimg&&bimg!=='none')){c.save();__rrPath(c,x,y,w,h,r);c.clip();if(pc&&pc[3]>0){c.fillStyle=bgc;c.fillRect(x,y,w,h)}if(bimg&&bimg!=='none'){for(const img of __splitTop(bimg,',').reverse())if(img!=='none'&&img.indexOf('gradient')>=0)__paintGradient(c,img,x,y,w,h)}c.restore()}
  /* inset shadows */
  for(let i=shs.length-1;i>=0;i--){const s=shs[i];if(!s.inset)continue;const px=x+b.blw,py=y+b.btw,pw=b.pw,ph=b.ph;const ir=__shrinkR(r,b.btw,b.brw,b.bbw,b.blw);c.save();__rrPath(c,px,py,pw,ph,ir);c.clip();c.shadowColor=s.col;c.shadowBlur=s.blur*dpr;c.shadowOffsetX=(s.ox+20000)*dpr;c.shadowOffsetY=s.oy*dpr;c.fillStyle='#000';c.beginPath();c.rect(px-1000-20000,py-1000,pw+2000,ph+2000);__rrAppend(c,px+s.spread-20000,py+s.spread,Math.max(0,pw-s.spread*2),Math.max(0,ph-s.spread*2),__shrinkR(ir,s.spread,s.spread,s.spread,s.spread));c.fill('evenodd');c.restore()}
  if(b.btw||b.brw||b.bbw||b.blw)__paintBorders(c,cs,x,y,w,h,r,b.blw,b.btw,b.brw,b.bbw);
  if(cs.outline&&cs.outline!=='none'&&!/^0/.test(cs.outline)){const p=__parseBorder(cs.outline);const ow=__px(p[0],{pct:0,fs:cs.__fs});if(ow>0&&p[1]!=='none'){c.save();c.strokeStyle=p[2]==='currentcolor'?cs.color:p[2];c.lineWidth=ow;__rrPath(c,x-ow/2,y-ow/2,w+ow,h+ow,__expandR(r,ow/2));c.stroke();c.restore()}}
  __paintReplaced(c,e,false);
  if(cs.display==='list-item')__paintMarker(c,e,cs,b);
  __hitPush(c,e,x,y,w,h)}
function __firstLine(b){if(b.lines&&b.lines.length)return b.lines[0];if(b.anonLines)for(const L of b.anonLines)if(L&&L.length)return L[0];return null}
function __paintMarker(c,e,cs,b){const t=cs['list-style-type']||'disc';if(t==='none'||cs['list-style-position']==='inside')return;let m;
  if(t==='disc')m='\u2022 ';else if(t==='circle')m='\u25e6 ';else if(t==='square')m='\u25aa ';else if(t==='decimal'){let n=1;let p=e.previousElementSibling;while(p){if(p._tag==='li')n++;p=p.previousElementSibling}m=n+'. '}else m='\u2022 ';
  const f=__fontOf(cs);const fm=__fontMetrics(f);const ln=__firstLine(b);let base=ln&&ln.bo!==undefined?ln.y+ln.bo:null;
  if(base==null){/* first child block's first line */let k=e.firstElementChild;while(k&&k._box&&base==null){const l2=__firstLine(k._box);if(l2&&l2.bo!==undefined)base=l2.y+l2.bo;k=k.firstElementChild}}
  if(base==null)base=b.by+b.btw+b.pt+fm.asc;
  const cx=b.bx+b.blw+b.pl;c.save();c.font=f;c.fillStyle=cs.color;c.textAlign='right';c.textBaseline='alphabetic';c.fillText(m,cx,base);c.restore()}
function __paintReplaced(c,e,hidden){if(hidden)return;const b=e._box,cs=e._cs;const t=e._tag;const cx=b.bx+b.blw+b.pl,cy=b.by+b.btw+b.pt,cw=b.bw-b.blw-b.brw-b.pl-b.pr,ch=b.bh-b.btw-b.bbw-b.pt-b.pb;
  if(t==='canvas'){if(!e.width||!e.height||cw<=0||ch<=0)return;let dx=cx,dy=cy,dw=cw,dh=ch,sx=0,sy=0,sw=e.width,sh=e.height;const of=cs['object-fit'];if(of==='cover'||of==='contain'){const ar=sw/sh,br=cw/ch;if((of==='cover')===(ar>br)){/* crop width */if(of==='cover'){const nw=sh*br;sx=(sw-nw)/2;sw=nw}else{const nh=cw/ar;dy=cy+(ch-nh)/2;dh=nh}}else{if(of==='cover'){const nh=sw/br;sy=(sh-nh)/2;sh=nh}else{const nw=ch*ar;dx=cx+(cw-nw)/2;dw=nw}}}
    const r=__rr({cs,bw:b.bw,bh:b.bh});const ir=__shrinkR(r,b.btw+b.pt,b.brw+b.pr,b.bbw+b.pb,b.blw+b.pl);const rounded=ir.some(v=>v>0);if(rounded){c.save();__rrPath(c,cx,cy,cw,ch,ir);c.clip()}const pix=cs['image-rendering']==='pixelated'||cs['image-rendering']==='crisp-edges';if(pix)c.imageSmoothingEnabled=false;c.drawImage(e,sx,sy,sw,sh,dx,dy,dw,dh);if(pix)c.imageSmoothingEnabled=true;if(rounded)c.restore();return}
  if(t==='svg'){__paintSvg(c,e,cx,cy,cw,ch);return}
  if(t==='input'){__paintInput(c,e,cx,cy,cw,ch);return}
  if(t==='select'){__paintSelect(c,e,cx,cy,cw,ch);return}
  if(t==='textarea'){c.save();c.beginPath();c.rect(cx,cy,cw,ch);c.clip();c.font=__fontOf(cs);c.fillStyle=cs.color;c.textBaseline='top';c.fillText(e.value,cx,cy);c.restore()}}
function __applyTransform(c,tf,b){for(const f of __parseFns(tf)){const n=f.n.toLowerCase(),a=f.a;const L=(v,d)=>/%$/.test(v)?parseFloat(v)/100*d:parseFloat(v)||0;const ang=v=>{const x=parseFloat(v);return/rad$/.test(v)?x:/turn$/.test(v)?x*2*Math.PI:/grad$/.test(v)?x*Math.PI/200:x*Math.PI/180};
  if(n==='translate')c.translate(L(a[0],b.bw),L(a[1]||'0',b.bh));else if(n==='translatex')c.translate(L(a[0],b.bw),0);else if(n==='translatey')c.translate(0,L(a[0],b.bh));else if(n==='scale'){const sx=parseFloat(a[0]);c.scale(sx,a[1]!==undefined?parseFloat(a[1]):sx)}else if(n==='scalex')c.scale(parseFloat(a[0]),1);else if(n==='scaley')c.scale(1,parseFloat(a[0]));else if(n==='rotate'||n==='rotatez')c.rotate(ang(a[0]));else if(n==='skewx')c.transform(1,0,Math.tan(ang(a[0])),1,0,0);else if(n==='skewy')c.transform(1,Math.tan(ang(a[0])),0,1,0,0);else if(n==='matrix'){const m=a.map(Number);c.transform(m[0],m[1],m[2],m[3],m[4],m[5])}}}
/* ---- SVG ---- */
function __paintSvg(c,e,x,y,w,h){if(w<=0||h<=0)return;const vb=(e.getAttribute('viewbox')||'').split(/[\s,]+/).map(Number);c.save();c.beginPath();c.rect(x,y,w,h);c.clip();c.translate(x,y);if(vb.length===4&&vb[2]>0&&vb[3]>0){const s=Math.min(w/vb[2],h/vb[3]);c.translate((w-vb[2]*s)/2,(h-vb[3]*s)/2);c.scale(s,s);c.translate(-vb[0],-vb[1])}
  const st={fill:e.getAttribute('fill')||(e._cs&&e._cs.fill&&e._cs.fill!=='black'?e._cs.fill:'black'),stroke:e.getAttribute('stroke')||'none',sw:parseFloat(e.getAttribute('stroke-width')||'1'),cap:e.getAttribute('stroke-linecap')||'butt',join:e.getAttribute('stroke-linejoin')||'miter',op:1,fop:1,sop:1,dash:null,color:e._cs?e._cs.color:'#000'};
  __svgChildren(c,e,st);c.restore()}
function __svgChildren(c,e,pst){for(const n of e.childNodes){if(n.nodeType!==1)continue;const g=k=>n.getAttribute(k);const st=Object.assign({},pst);if(g('fill')!==null)st.fill=g('fill');if(g('stroke')!==null)st.stroke=g('stroke');if(g('stroke-width')!==null)st.sw=parseFloat(g('stroke-width'));if(g('stroke-linecap')!==null)st.cap=g('stroke-linecap');if(g('stroke-linejoin')!==null)st.join=g('stroke-linejoin');if(g('opacity')!==null)st.op=pst.op*parseFloat(g('opacity'));if(g('fill-opacity')!==null)st.fop=parseFloat(g('fill-opacity'));if(g('stroke-opacity')!==null)st.sop=parseFloat(g('stroke-opacity'));if(g('stroke-dasharray')!==null)st.dash=g('stroke-dasharray').split(/[\s,]+/).map(Number);
    if(g('style')){for(const d of __parseDecls(g('style'))){if(d[0]==='fill')st.fill=d[1];else if(d[0]==='stroke')st.stroke=d[1];else if(d[0]==='opacity')st.op*=parseFloat(d[1])}}
    const tag=n._tag.toLowerCase();c.save();const tr=g('transform');if(tr)__svgTransform(c,tr);
    let p=null;const N=k=>parseFloat(g(k)||'0');
    if(tag==='g'){__svgChildren(c,n,st);c.restore();continue}
    if(tag==='path'){p=new Path2D(g('d')||'')}else if(tag==='circle'){p=new Path2D();p.arc(N('cx'),N('cy'),Math.max(0,N('r')),0,Math.PI*2)}else if(tag==='ellipse'){p=new Path2D();p.ellipse(N('cx'),N('cy'),Math.max(0,N('rx')),Math.max(0,N('ry')),0,0,Math.PI*2)}else if(tag==='rect'){p=new Path2D();const rx=N('rx')||N('ry');if(rx>0)p.roundRect(N('x'),N('y'),N('width'),N('height'),rx);else p.rect(N('x'),N('y'),N('width'),N('height'))}else if(tag==='line'){p=new Path2D();p.moveTo(N('x1'),N('y1'));p.lineTo(N('x2'),N('y2'));st.fill='none'}else if(tag==='polyline'||tag==='polygon'){p=new Path2D();const pts=(g('points')||'').trim().split(/[\s,]+/).map(Number);for(let i=0;i+1<pts.length;i+=2){if(i)p.lineTo(pts[i],pts[i+1]);else p.moveTo(pts[i],pts[i+1])}if(tag==='polygon')p.closePath()}
    if(p){const col=v=>v==='currentColor'||v==='currentcolor'?st.color:v;if(st.fill&&st.fill!=='none'){c.globalAlpha=st.op*st.fop;c.fillStyle=col(st.fill);c.fill(p,g('fill-rule')==='evenodd'?'evenodd':'nonzero')}if(st.stroke&&st.stroke!=='none'){c.globalAlpha=st.op*st.sop;c.strokeStyle=col(st.stroke);c.lineWidth=st.sw;c.lineCap=st.cap;c.lineJoin=st.join;if(st.dash)c.setLineDash(st.dash);c.stroke(p)}}
    c.restore()}}
function __svgTransform(c,tr){const re=/(\w+)\(([^)]*)\)/g;let m;while((m=re.exec(tr))){const a=m[2].split(/[\s,]+/).filter(Boolean).map(Number);const n=m[1];if(n==='translate')c.translate(a[0],a[1]||0);else if(n==='scale')c.scale(a[0],a[1]!==undefined?a[1]:a[0]);else if(n==='rotate'){if(a.length>=3){c.translate(a[1],a[2]);c.rotate(a[0]*Math.PI/180);c.translate(-a[1],-a[2])}else c.rotate(a[0]*Math.PI/180)}else if(n==='matrix')c.transform(a[0],a[1],a[2],a[3],a[4],a[5])}}
/* ---- form controls ---- */
function __accent(cs){const a=cs['accent-color'];return a&&a!=='auto'?a:'#1a73e8'}
function __paintInput(c,e,x,y,w,h){const cs=e._cs;const t=e.type;
  if(t==='range'){const mn=e.min===''?0:+e.min,mx=e.max===''?100:+e.max;const v=+e.value;const f=mx>mn?(v-mn)/(mx-mn):0;const ty=y+h/2;const tr=8;const ac=__accent(cs);
    c.fillStyle='#d7d7d7';c.beginPath();c.roundRect(x,ty-2,w,4,2);c.fill();c.fillStyle=ac;c.beginPath();c.roundRect(x,ty-2,Math.max(0,f*w),4,2);c.fill();const tx=x+tr+f*(w-tr*2);c.beginPath();c.arc(tx,ty,tr,0,Math.PI*2);c.fill();return}
  if(t==='checkbox'||t==='radio'){const ac=__accent(cs);c.save();if(e.checked){c.fillStyle=ac;c.beginPath();if(t==='radio')c.arc(x+w/2,y+h/2,w/2,0,Math.PI*2);else c.roundRect(x,y,w,h,2);c.fill();c.strokeStyle='#fff';c.lineWidth=Math.max(1.5,w*0.14);c.beginPath();if(t==='radio'){c.fillStyle='#fff';c.arc(x+w/2,y+h/2,w*0.2,0,Math.PI*2);c.fill()}else{c.moveTo(x+w*0.22,y+h*0.52);c.lineTo(x+w*0.42,y+h*0.72);c.lineTo(x+w*0.78,y+h*0.3);c.stroke()}}else{c.strokeStyle='#767676';c.lineWidth=1;c.beginPath();if(t==='radio')c.arc(x+w/2,y+h/2,w/2-0.5,0,Math.PI*2);else c.roundRect(x+0.5,y+0.5,w-1,h-1,2);c.stroke()}c.restore();return}
  /* text-like */const font=__fontOf(cs);const fm=__fontMetrics(font);c.save();c.beginPath();c.rect(x,y,w,h);c.clip();c.font=font;c.textBaseline='alphabetic';const base=y+(h-(fm.asc+fm.desc))/2+fm.asc;let txt=e.value;let col=cs.color;if(!txt){txt=e.placeholder;col='#757575'}
  const ta=cs['text-align'];let tx=x;const tw=__textW(font,txt,__ls(cs));if(ta==='center')tx=x+(w-tw)/2;else if(ta==='right'||ta==='end')tx=x+w-tw;
  const focused=document.activeElement===e;if(focused&&e.value){const vw=__textW(font,e.value,__ls(cs));if(vw>w-2)tx=x+w-2-vw}
  c.fillStyle=col;c._letterSpacing(__ls(cs));c.fillText(txt,tx,base);c._letterSpacing(0);
  if(focused&&(Math.floor(__nowMs/530)%2===0)){const cx2=e.value?tx+__textW(font,e.value,__ls(cs))+1:tx+(ta==='center'?tw/2-__textW(font,txt,0)/2+(e.value?0:0):0);c.fillStyle=cs['caret-color']&&cs['caret-color']!=='auto'?cs['caret-color']:cs.color;c.fillRect(e.value?cx2:(ta==='center'?x+w/2:x),base-fm.asc,1.2,fm.asc+fm.desc)}if(focused)__anyAnim=true;c.restore()}
function __paintSelect(c,e,x,y,w,h){const cs=e._cs;const font=__fontOf(cs);const fm=__fontMetrics(font);const o=e.options[e.selectedIndex];const txt=o?o.textContent:'';c.save();c.beginPath();c.rect(x,y,w,h);c.clip();c.font=font;c.fillStyle=cs.color;c.textBaseline='alphabetic';c.fillText(txt,x,y+(h-(fm.asc+fm.desc))/2+fm.asc);c.restore();
  c.save();c.fillStyle=cs.color;const ax=x+w-10,ay=y+h/2;c.beginPath();c.moveTo(ax-4,ay-2);c.lineTo(ax+4,ay-2);c.lineTo(ax,ay+3);c.closePath();c.fill();c.restore()}
/* ---- hit regions ---- */
function __hitPush(c,el,x,y,w,h){if(el&&el._pseudo)el=el.parentNode;if(!el||w<=0||h<=0)return;const m=c._s.m.slice();const dpr=__dprUI;/* convert to CSS px matrix */const mm=[m[0]/dpr,m[1]/dpr,m[2]/dpr,m[3]/dpr,m[4]/dpr,m[5]/dpr];__hitList.push({el,x,y,w,h,m:mm,clips:c._s.clips})}
function __hitTest(px,py){if(__paintDirty||__layoutVer!==__domVersion)__renderUI(true);for(let i=__hitList.length-1;i>=0;i--){const r=__hitList[i];const el=r.el;if(!el.isConnected)continue;const cs=el._cs;if(!cs||cs['pointer-events']==='none'||cs.visibility==='hidden')continue;
    const inv=__invM(r.m);if(!inv)continue;const lx=inv[0]*px+inv[2]*py+inv[4],ly=inv[1]*px+inv[3]*py+inv[5];if(lx<r.x||ly<r.y||lx>r.x+r.w||ly>r.y+r.h)continue;
    let ok=true;for(const cl of r.clips){const ci=__invM(cl.m);const qx=ci[0]*px+ci[2]*py+ci[4],qy=ci[1]*px+ci[3]*py+ci[5];if(qx<cl.x||qy<cl.y||qx>cl.x+cl.w||qy>cl.y+cl.h){ok=false;break}}if(!ok)continue;
    /* pointer-events:none on an ancestor does not block children with auto; but element itself must allow */
    return el}
  return document.body}
function __invM(m){const det=m[0]*m[3]-m[1]*m[2];if(!det)return null;return[m[3]/det,-m[1]/det,-m[2]/det,m[0]/det,(m[2]*m[5]-m[3]*m[4])/det,(m[1]*m[4]-m[0]*m[5])/det]}
/* ---- geometry for getBoundingClientRect (transforms + scroll) ---- */
function __mMul(A,B){return[A[0]*B[0]+A[2]*B[1],A[1]*B[0]+A[3]*B[1],A[0]*B[2]+A[2]*B[3],A[1]*B[2]+A[3]*B[3],A[0]*B[4]+A[2]*B[5]+A[4],A[1]*B[4]+A[3]*B[5]+A[5]]}
function __tfMatrix(e){const cs=e._cs,b=e._box;let tf=cs.transform;const av=__animState.has(e)?__animValues(e,cs):null;if(av&&av.transform!=null)tf=av.transform;if(!tf||tf==='none')return null;
  const rec={m:[1,0,0,1,0,0],translate(x,y){this.m=__mMul(this.m,[1,0,0,1,x,y])},scale(x,y){this.m=__mMul(this.m,[x,0,0,y,0,0])},rotate(a){const c=Math.cos(a),s=Math.sin(a);this.m=__mMul(this.m,[c,s,-s,c,0,0])},transform(a,b2,c,d,e2,f){this.m=__mMul(this.m,[a,b2,c,d,e2,f])}};
  const o=__splitTop(cs['transform-origin']||'50% 50%',' ');const ox=b.bx+__px(o[0]||'50%',{pct:b.bw,fs:cs.__fs}),oy=b.by+__px(o[1]||'50%',{pct:b.bh,fs:cs.__fs});rec.translate(ox,oy);__applyTransform(rec,tf,b);rec.translate(-ox,-oy);return rec.m}
function __visualRect(el){const b=el._box;let pts=[[b.bx,b.by],[b.bx+b.bw,b.by],[b.bx,b.by+b.bh],[b.bx+b.bw,b.by+b.bh]];
  const ap=m=>{pts=pts.map(p=>[m[0]*p[0]+m[2]*p[1]+m[4],m[1]*p[0]+m[3]*p[1]+m[5]])};
  let n=el,fixed=false;while(n&&n.nodeType===1&&n._box){if(n!==el&&!fixed&&(n.scrollLeft_||n.scrollTop_))ap([1,0,0,1,-(n.scrollLeft_||0),-(n.scrollTop_||0)]);const m=__tfMatrix(n);if(m)ap(m);if(n._cs.position==='fixed')fixed=true;n=n.parentNode}
  const xs=pts.map(p=>p[0]),ys=pts.map(p=>p[1]);const x=Math.min(...xs),y=Math.min(...ys);return[x,y,Math.max(...xs)-x,Math.max(...ys)-y]}
