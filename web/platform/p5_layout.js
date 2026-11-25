/* WW Unity platform: CSS layout (block, inline, flex, grid, positioned, replaced). */
'use strict';
let __layoutVer=-1,__layoutCount=0,__absQ=null,__measuring=0,__icache=null;
function __layoutNow(){if(__layoutVer===__domVersion&&!__layoutForce)return;__layoutForce=false;__layoutVer=__domVersion;__layoutCount++;try{__computeAll();__layoutRoot()}catch(e){console.error('layout error '+(e&&e.stack||e))}__touchPaint()}
let __layoutForce=false;
const __px=(v,c)=>{const r=__lenEval(v,c);return r==null?0:r};
function __fontOf(cs){let w=cs['font-weight'];if(w==='bold'||w==='bolder')w='700';else if(w==='normal'||w==='lighter')w='400';const st=cs['font-style']==='italic'||cs['font-style']==='oblique'?'italic ':'';return st+w+' '+(+cs.__fs.toFixed(3))+'px '+cs['font-family']}
const __fmCache=new Map();
function __fontMetrics(font){let m=__fmCache.get(font);if(m)return m;const t=__H.measure(font,'').split(',').map(Number);m={asc:t[5],desc:t[6],gap:t[7]||0};__fmCache.set(font,m);return m}
function __lineHeight(cs,fm){const v=cs['line-height'];if(v==='normal'||!v)return fm.asc+fm.desc+fm.gap;if(/^[\d.]+$/.test(v))return parseFloat(v)*cs.__fs;return __px(v,{pct:cs.__fs,fs:cs.__fs})}
function __textW(font,s,ls){if(!s)return 0;let w=__measure(font,s).width;if(ls)w+=ls*[...s].length;return w}
function __ls(cs){const v=cs['letter-spacing'];if(!v||v==='normal')return 0;return __px(v,{pct:0,fs:cs.__fs})}
function __isBlockLevel(cs){const d=cs.display;return d==='block'||d==='flex'||d==='grid'||d==='list-item'||d==='table'||d==='flow-root'}
function __isAbs(cs){return cs.position==='absolute'||cs.position==='fixed'}
const __REPLACED=new Set(['canvas','svg','img','video','input','select','textarea','iframe']);
function __isReplaced(e){return __REPLACED.has(e._tag)}
function __inner(cs){const d=cs.display;if(d==='flex'||d==='inline-flex')return'flex';if(d==='grid'||d==='inline-grid')return'grid';return'flow'}
function __blockify(d){if(d==='inline'||d==='inline-block'||d==='contents'&&false)return'block';if(d==='inline-flex')return'flex';if(d==='inline-grid')return'grid';return d}
function __edges(e,cs,cbW){const c={pct:cbW,fs:cs.__fs};const bw=s=>{const st=cs['border-'+s+'-style'];if(st==='none'||st==='hidden')return 0;const w=cs['border-'+s+'-width'];if(w==='thin')return 1;if(w==='medium')return 3;if(w==='thick')return 5;return Math.max(0,__px(w,c))};
  const m=s=>{const v=cs['margin-'+s];return v==='auto'?'auto':__px(v,c)};
  return{mt:m('top'),mr:m('right'),mb:m('bottom'),ml:m('left'),pt:Math.max(0,__px(cs['padding-top'],c)),pr:Math.max(0,__px(cs['padding-right'],c)),pb:Math.max(0,__px(cs['padding-bottom'],c)),pl:Math.max(0,__px(cs['padding-left'],c)),bt:bw('top'),br:bw('right'),bb:bw('bottom'),bl:bw('left')}}
function __mnum(v){return v==='auto'?0:v}
function __specW(e,cs,cbW,E){/* specified border-box width or null */const v=cs.width;const r=__lenEval(v,{pct:cbW,fs:cs.__fs});if(r==null)return null;if(/%/.test(v)&&cbW==null)return null;return cs['box-sizing']==='border-box'?r:r+E.pl+E.pr+E.bl+E.br}
function __specH(e,cs,cbH,E){const v=cs.height;if(/%/.test(v)&&cbH==null)return null;const r=__lenEval(v,{pct:cbH,fs:cs.__fs});if(r==null)return null;return cs['box-sizing']==='border-box'?r:r+E.pt+E.pb+E.bt+E.bb}
function __clampW(w,cs,cbW,E){const c={pct:cbW,fs:cs.__fs};const bb=cs['box-sizing']==='border-box';const adj=bb?0:E.pl+E.pr+E.bl+E.br;const mx=__lenEval(cs['max-width'],c);if(mx!=null&&!(/%/.test(cs['max-width'])&&cbW==null))w=Math.min(w,mx+adj);const mn=__lenEval(cs['min-width'],c);if(mn!=null&&!(/%/.test(cs['min-width'])&&cbW==null))w=Math.max(w,mn+adj);return Math.max(w,E.pl+E.pr+E.bl+E.br)}
function __clampH(h,cs,cbH,E){const c={pct:cbH,fs:cs.__fs};const bb=cs['box-sizing']==='border-box';const adj=bb?0:E.pt+E.pb+E.bt+E.bb;const mxv=cs['max-height'];if(!(/%/.test(mxv)&&cbH==null)){const mx=__lenEval(mxv,c);if(mx!=null)h=Math.min(h,mx+adj)}const mnv=cs['min-height'];if(!(/%/.test(mnv)&&cbH==null)){const mn=__lenEval(mnv,c);if(mn!=null)h=Math.max(h,mn+adj)}return Math.max(h,E.pt+E.pb+E.bt+E.bb)}
function __aspect(cs){const v=cs['aspect-ratio'];if(!v||v==='auto')return null;const p=v.replace('auto','').trim().split('/').map(x=>parseFloat(x));if(!p[0])return null;return p.length>1&&p[1]?p[0]/p[1]:p[0]}
/* ---------- root ---------- */
function __layoutRoot(){const W=window.innerWidth,H=window.innerHeight;const root=document.documentElement;__icache=new Map();__absQ=[];
  const vp={el:null,abs:[]};__absQ.push(vp);
  if(root._cs.display==='none')return;
  __layoutBlockLevel(root,0,0,W,H,{vp});
  __flushAbs(vp,0,0,W,H);__absQ=null;
  const st=[root];while(st.length){const n=st.pop();const b=n._box;if(b&&(b._relDx||b._relDy)&&!b._relDone){__shiftBox(n,b._relDx||0,b._relDy||0)}for(const c of n.childNodes)if(c.nodeType===1&&c._box)st.push(c)}}
function __flushAbs(holder,x,y,w,h){/* lay out absolutely positioned boxes whose containing block is holder (padding box x,y,w,h) */
  const list=holder.abs;holder.abs=[];for(const it of list){const e=it.el;if(!e.isConnected||!e._cs||e._cs.display==='none')continue;const fixed=e._cs.position==='fixed';if(fixed){__layoutAbs(e,0,0,innerWidth,innerHeight,it)}else __layoutAbs(e,x,y,w,h,it)}}
function __layoutAbs(e,cx,cy,cw,ch,it){const cs=e._cs;const E=__edges(e,cs,cw);const c={pct:cw,fs:cs.__fs},cv={pct:ch,fs:cs.__fs};
  const L=__lenEval(cs.left,c),R=__lenEval(cs.right,c),T=__lenEval(cs.top,cv),B=__lenEval(cs.bottom,cv);
  let w=__specW(e,cs,cw,E),h=__specH(e,cs,ch,E);const mh=__mnum(E.ml)+__mnum(E.mr),mv=__mnum(E.mt)+__mnum(E.mb);
  const ar=__aspect(cs);
  if(w==null&&L!=null&&R!=null&&!__isReplaced(e))w=cw-L-R-mh;
  if(h==null&&T!=null&&B!=null&&!__isReplaced(e))h=ch-T-B-mv;
  if(w==null&&h!=null&&ar)w=h*ar;
  if(w==null){const ii=__intrinsic(e);const avail=cw-(L||0)-(R||0)-mh;w=__isReplaced(e)?__replacedSize(e,cs,E,cw,ch).w:Math.min(Math.max(ii.min,avail),ii.max)}
  w=__clampW(w,cs,cw,E);
  let x=L!=null?cx+L+__mnum(E.ml):R!=null?cx+cw-R-__mnum(E.mr)-w:(it.sx!=null?it.sx+__mnum(E.ml):cx+__mnum(E.ml));
  if(L!=null&&R!=null&&E.ml==='auto'&&E.mr==='auto'){x=cx+L+Math.max(0,(cw-L-R-w)/2)}
  const fh=h;const b=__layoutBlockLevel(e,x-__mnum(E.ml),0,w+mh,ch,{forceW:w,forceH:fh!=null?__clampH(fh,cs,ch,E):null,cbHdef:ch,abs:true,E});
  let hh=b.bh;let y=T!=null?cy+T+__mnum(E.mt):B!=null?cy+ch-B-__mnum(E.mb)-hh:(it.sy!=null?it.sy+__mnum(E.mt):cy+__mnum(E.mt));
  if(T!=null&&B!=null&&E.mt==='auto'&&E.mb==='auto'){y=cy+T+Math.max(0,(ch-T-B-hh)/2)}
  __shiftBox(e,x-b.bx,y-b.by)}
function __shiftBox(e,dx,dy){if(!dx&&!dy)return;const st=[e];while(st.length){const n=st.pop();const b=n._box;if(b){b.bx+=dx;b.by+=dy;if(b.lines)for(const ln of b.lines){ln.y+=dy;for(const f of ln.frags){if(f.x!==undefined){f.x+=dx;f.y+=dy}}}if(b.anonLines)for(const L of b.anonLines)if(L)for(const ln of L){ln.y+=dy;for(const f of ln.frags){if(f.x!==undefined){f.x+=dx;f.y+=dy}}}if(b.contentBottom!=null)b.contentBottom+=dy;if(b.contentRight!=null)b.contentRight+=dx}for(const c of n.childNodes)if(c.nodeType===1&&c._box&&!(c._cs&&c._cs.position==='fixed'))st.push(c)}}
/* ---------- generic block-level box ---------- */
/* x,y = margin-box top-left. cbW = containing block width (for %/auto). opts.forceW/forceH = border-box size. */
function __layoutBlockLevel(e,x,y,cbW,cbH,o){o=o||{};const cs=e._cs;const E=o.E||__edges(e,cs,cbW);
  let w=o.forceW!=null?o.forceW:null;
  if(w==null){w=__specW(e,cs,cbW,E);if(w==null&&__isReplaced(e))w=__replacedSize(e,cs,E,cbW,cbH).w;
    if(w==null&&o.shrink){const ii=__intrinsic(e);const avail=(o.availW!=null?o.availW:cbW)-__mnum(E.ml)-__mnum(E.mr);w=Math.min(Math.max(ii.min,avail),ii.max)}
    if(w==null){const ar=__aspect(cs);const sh=__specH(e,cs,cbH,E);if(ar&&sh!=null&&!o.stretchW)w=sh*ar;else w=cbW-__mnum(E.ml)-__mnum(E.mr)}
    w=__clampW(w,cs,cbW,E)}
  /* auto horizontal margins centering for block-level boxes in flow */
  let ml=E.ml,mr=E.mr;if(!o.noAutoMargin&&!o.abs){const free=cbW-w-__mnum(ml)-__mnum(mr);if(ml==='auto'&&mr==='auto'){ml=mr=Math.max(0,free/2)}else if(ml==='auto'){ml=Math.max(0,free)}else if(mr==='auto'){mr=Math.max(0,free)}}
  ml=__mnum(ml);mr=__mnum(mr);const mt=__mnum(E.mt),mb=__mnum(E.mb);
  const bx=x+ml,by=y+mt;const cx=bx+E.bl+E.pl,cy=by+E.bt+E.pt;const cw=Math.max(0,w-E.bl-E.br-E.pl-E.pr);
  let hSpec=o.forceH!=null?o.forceH:__specH(e,cs,cbH,E);
  if(hSpec==null){const ar=__aspect(cs);if(ar&&!o.forceHauto)hSpec=w/ar}
  if(hSpec==null&&__isReplaced(e))hSpec=__replacedSize(e,cs,E,cbW,cbH,w).h;
  if(hSpec!=null&&o.forceH==null)hSpec=__clampH(hSpec,cs,cbH,E);
  const chDef=hSpec!=null?Math.max(0,hSpec-E.bt-E.bb-E.pt-E.pb):null;
  const box={bx,by,bw:w,bh:0,ml,mr,mt,mb,blw:E.bl,brw:E.br,btw:E.bt,bbw:E.bb,pl:E.pl,pr:E.pr,pt:E.pt,pb:E.pb,cw:0,ch:0,pw:0,ph:0,lines:null,baseline:null};
  e._box=box;
  const positioned=cs.position!=='static';const holder=positioned?{el:e,abs:[]}:null;const vp=o.vp;
  if(holder)__absQ.push(holder);
  let contentH=0;const inner=__isReplaced(e)?'replaced':__inner(cs);
  if(inner==='flex')contentH=__layoutFlex(e,cs,cx,cy,cw,chDef,box);
  else if(inner==='grid')contentH=__layoutGrid(e,cs,cx,cy,cw,chDef,box);
  else if(inner==='flow')contentH=__layoutFlow(e,cs,cx,cy,cw,chDef,box);
  else contentH=0;
  let h=hSpec!=null?hSpec:__clampH(contentH+E.pt+E.pb+E.bt+E.bb,cs,cbH,E);
  box.bh=h;box.pw=w-E.bl-E.br;box.ph=h-E.bt-E.bb;box.cwid=cw;box.chei=h-E.bt-E.bb-E.pt-E.pb;
  /* <button> with a definite height: Chrome centres its in-flow content vertically (safe centre: only when it fits) */
  if(e._tag==='button'&&inner==='flow'&&hSpec!=null&&box.chei>contentH){const d=(box.chei-contentH)/2;
    if(box.lines)for(const ln of box.lines){ln.y+=d;for(const f of ln.frags){if(f.x!==undefined)f.y+=d}}
    if(box.contentBottom!=null)box.contentBottom+=d;
    for(const c of e.childNodes)if(c.nodeType===1&&c._box&&c._cs&&!__isAbs(c._cs))__shiftBox(c,0,d)}
  /* scrollable overflow extents (relative to padding box) */
  box.ch=Math.max(box.ph,(box.contentBottom!=null?box.contentBottom-(by+E.bt):contentH+E.pt+E.pb)+E.pb*0);box.cw=Math.max(box.pw,box.contentRight!=null?box.contentRight-(bx+E.bl):0);
  if(e._peAbs&&holder){for(const pe of e._peAbs)holder.abs.push({el:pe,sx:cx,sy:cy})}
  if(holder){__absQ.pop();__flushAbs(holder,bx+E.bl,by+E.bt,box.pw,box.ph);/* extend scroll extents with abs children */}
  if(vp)__flushAbs(vp,0,0,innerWidth,innerHeight);
  if(cs.position==='relative'){const c={pct:cbW,fs:cs.__fs};const L=__lenEval(cs.left,c),R=__lenEval(cs.right,c),T=__lenEval(cs.top,{pct:cbH,fs:cs.__fs}),B=__lenEval(cs.bottom,{pct:cbH,fs:cs.__fs});const dx=L!=null?L:R!=null?-R:0,dy=T!=null?T:B!=null?-B:0;if(dx||dy){box._relDx=dx;box._relDy=dy}}
  /* clamp existing scroll positions */
  if(e.scrollTop_>0){const mx=Math.max(0,box.ch-box.ph);if(e.scrollTop_>mx)e.scrollTop_=mx}
  if(e.scrollLeft_>0){const mx=Math.max(0,box.cw-box.pw);if(e.scrollLeft_>mx)e.scrollLeft_=mx}
  return box}
function __applyRel(){/* relative offsets applied after layout (affects element + descendants) */}
/* ---------- replaced elements ---------- */
function __replacedSize(e,cs,E,cbW,cbH,forcedW){const t=e._tag;let iw=300,ih=150;
  if(t==='canvas'){iw=e.width;ih=e.height}else if(t==='svg'){const vb=(e.getAttribute('viewbox')||'').split(/[\s,]+/).map(Number);const aw=e.getAttribute('width'),ah=e.getAttribute('height');if(aw&&ah){iw=parseFloat(aw);ih=parseFloat(ah)}else if(vb.length===4&&vb[2]){iw=300;ih=300*vb[3]/vb[2];}}
  else if(t==='input'){const ty=e.type;if(ty==='range'){iw=129;ih=16}else if(ty==='checkbox'||ty==='radio'){iw=13;ih=13}else{const fm=__fontMetrics(__fontOf(cs));iw=__textW(__fontOf(cs),'x',0)*20+E.pl+E.pr+E.bl+E.br;ih=Math.round(__lineHeight(Object.assign({},cs,{'line-height':'normal'}),fm))+E.pt+E.pb+E.bt+E.bb;return __sizeWithSpec(cs,E,cbW,cbH,iw,ih,forcedW,true)}}
  else if(t==='select'){const f=__fontOf(cs);let mw=0;for(const op of e.options)mw=Math.max(mw,__textW(f,op.textContent,0));const fm=__fontMetrics(f);iw=mw+24+E.pl+E.pr+E.bl+E.br;ih=Math.round(fm.asc+fm.desc)+4+E.pt+E.pb+E.bt+E.bb;return __sizeWithSpec(cs,E,cbW,cbH,iw,ih,forcedW,true)}
  else if(t==='textarea'){iw=180;ih=36}
  return __sizeWithSpec(cs,E,cbW,cbH,iw+E.pl+E.pr+E.bl+E.br,ih+E.pt+E.pb+E.bt+E.bb,forcedW,false,iw,ih)}
function __sizeWithSpec(cs,E,cbW,cbH,iwB,ihB,forcedW,isBorderBoxIntrinsic,iw,ih){const ex=E.pl+E.pr+E.bl+E.br,ey=E.pt+E.pb+E.bt+E.bb;let w=forcedW!=null?forcedW:__specW(null,cs,cbW,E),h=__specH(null,cs,cbH,E);
  const ar=__aspect(cs)||(iw&&ih?iw/ih:null);
  if(w==null&&h==null){w=iwB;h=ihB}else if(w==null){w=ar?(h-ey)*ar+ex:iwB}else if(h==null){h=ar&&!isBorderBoxIntrinsic?(w-ex)/ar+ey:ihB}
  return{w:__clampW(w,cs,cbW,E),h:__clampH(h,cs,cbH,E)}}
/* ---------- intrinsic sizes (border-box widths, without margins) ---------- */
function __intrinsic(e){let r=__icache.get(e);if(r)return r;r=__intrinsic0(e);__icache.set(e,r);return r}
function __intrinsic0(e){const cs=e._cs;const E=__edges(e,cs,0);const ex=E.pl+E.pr+E.bl+E.br;
  const sw=__specW(e,cs,null,E);if(sw!=null){const v=__clampW(sw,cs,null,E);return{min:v,max:v}}
  if(__isReplaced(e)){const s=__replacedSize(e,cs,E,null,null);const pct=/%/.test(cs.width||'')||/%/.test(cs['max-width']||'');return{min:pct?ex:s.w,max:s.w}}
  const inner=__inner(cs);let mn=0,mx=0;
  if(inner==='flex'){const col=/column/.test(cs['flex-direction']);const wrap=cs['flex-wrap']!=='nowrap';const gap=__px(cs['column-gap']==='normal'?'0':cs['column-gap'],{pct:0,fs:cs.__fs});const items=__flexItems(e);let n=0;
    for(const it of items){const ii=it.anon?__inlineIntrinsic(it.nodes,cs,e):__outerIntrinsic(it.el);if(col){mn=Math.max(mn,ii.min);mx=Math.max(mx,ii.max)}else{mx+=ii.max;if(wrap)mn=Math.max(mn,ii.min);else mn+=ii.min;n++}}
    if(!col&&n>1){mx+=gap*(n-1);if(!wrap)mn+=gap*(n-1)}}
  else if(inner==='grid'){const items=e.children.filter(c=>c._cs&&c._cs.display!=='none'&&!__isAbs(c._cs));const cols=__gridColCount(cs,null)||1;const gap=__px(cs['column-gap']==='normal'?'0':cs['column-gap'],{pct:0,fs:cs.__fs});let maxItem=0,minItem=0;for(const c of items){const ii=__outerIntrinsic(c);maxItem=Math.max(maxItem,ii.max);minItem=Math.max(minItem,ii.min)}
    const fixed=__gridFixedMin(cs);mx=Math.max(fixed.total,maxItem*cols+gap*(cols-1));mn=Math.max(fixed.total,minItem*(fixed.autoFill?1:cols)+(fixed.autoFill?0:gap*(cols-1)))}
  else{const ch=e.childNodes;let hasBlock=false;for(const c of ch)if(c.nodeType===1&&c._cs&&c._cs.display!=='none'&&!__isAbs(c._cs)&&__isBlockLevel(c._cs)){hasBlock=true;break}
    if(hasBlock){let run=[];const flush=()=>{if(run.length){const ii=__inlineIntrinsic(run,cs,e);mn=Math.max(mn,ii.min);mx=Math.max(mx,ii.max);run=[]}};
      for(const c of ch){if(c.nodeType===1&&c._cs&&c._cs.display!=='none'&&!__isAbs(c._cs)&&__isBlockLevel(c._cs)){flush();const ii=__outerIntrinsic(c);mn=Math.max(mn,ii.min);mx=Math.max(mx,ii.max)}else run.push(c)}flush()}
    else{const ii=__inlineIntrinsic(ch,cs,e,e._pe);mn=ii.min;mx=ii.max}}
  const r={min:__clampW(mn+ex,cs,null,E),max:__clampW(Math.max(mn,mx)+ex,cs,null,E)};return r}
function __outerIntrinsic(e){const ii=__intrinsic(e);const cs=e._cs;const E=__edges(e,cs,0);const m=__mnum(E.ml)+__mnum(E.mr);return{min:ii.min+m,max:ii.max+m}}
function __inlineIntrinsic(nodes,cs,owner,pe){/* min = longest unbreakable piece; max = longest line without wrapping */
  const pieces=__inlinePieces(nodes,cs,owner,pe,true);let mn=0,mx=0,cur=0,word=0;
  for(const p of pieces){if(p.t==='br'){mx=Math.max(mx,cur);cur=0;mn=Math.max(mn,word);word=0;continue}
    cur+=p.w;if(p.t==='sp'&&p.brk){mn=Math.max(mn,word);word=0}else word+=p.w}
  mx=Math.max(mx,cur);mn=Math.max(mn,word);return{min:mn,max:mx}}
/* ---------- flow layout (block formatting context with block and/or inline children) ---------- */
function __layoutFlow(e,cs,cx,cy,cw,chDef,box){const ch=e.childNodes;let hasBlock=false;
  for(const c of ch)if(c.nodeType===1&&c._cs&&c._cs.display!=='none'&&!__isAbs(c._cs)&&__isBlockLevel(c._cs)){hasBlock=true;break}
  if(!hasBlock){return __layoutInline(e,cs,ch,cx,cy,cw,box,e._pe)}
  let y=cy,prevMB=0,first=true;let run=[];let maxR=cx+cw;
  const flushRun=()=>{if(!run.length)return;if(run.every(n=>n.nodeType===3&&!/[^\s]/.test(n._d)||n.nodeType===1&&(n._cs.display==='none'||__isAbs(n._cs)))){for(const n of run)if(n.nodeType===1&&n._cs.display!=='none'&&__isAbs(n._cs))__queueAbs(n,cx,y);run=[];return}
    const anon={lines:null,baseline:null};const h=__layoutInline(e,cs,run,cx,y+prevMB*0,cw,anon,null);(box.anonLines||(box.anonLines=[])).push(anon.lines);y+=h;prevMB=0;first=false;run=[];if(anon.maxRight)maxR=Math.max(maxR,anon.maxRight)};
  if(e._pe&&e._pe.before)run.push({nodeType:99,pe:'before'});
  for(const c of ch){if(c.nodeType!==1){if(c.nodeType===3)run.push(c);continue}const ccs=c._cs;if(!ccs||ccs.display==='none'){c._box=null;continue}
    if(__isAbs(ccs)){if(run.length)run.push(c);else __queueAbs(c,cx,y+prevMB);continue}
    if(!__isBlockLevel(ccs)){run.push(c);continue}
    flushRun();
    const E=__edges(c,ccs,cw);const mt=__mnum(E.mt);const collapse=first?0:Math.min(prevMB,mt)+(Math.max(prevMB,mt)-prevMB)-mt;/* collapsed: max(prev,mt) */
    const yy=y-(first?0:Math.min(prevMB,mt));
    const b=__layoutBlockLevel(c,cx,yy,cw,chDef,{E});y=b.by+b.bh+b.mb;prevMB=b.mb;first=false;maxR=Math.max(maxR,b.bx+b.bw+b.mr)}
  if(e._pe&&e._pe.after)run.push({nodeType:99,pe:'after'});
  flushRun();
  box.contentBottom=y;box.contentRight=maxR;
  return y-cy}
function __queueAbs(c,sx,sy){const h=__absQ&&__findHolder(c);if(h)h.abs.push({el:c,sx,sy})}
function __findHolder(c){if(c._cs.position==='fixed')return __absQ[0];for(let i=__absQ.length-1;i>=0;i--){const h=__absQ[i];if(!h.el||h.el.contains(c))return h}return __absQ[0]}
/* ---------- inline formatting ---------- */
/* pieces: {t:'tx',text,w,cs,el,font} words; {t:'sp',w,brk} spaces; {t:'open'|'close',el,w}; {t:'atom',el}; {t:'br'} */
function __inlinePieces(nodes,cs,owner,pe,measureOnly){const out=[];let lastSpace=true;
  const ws=(c)=>c['white-space']||'normal';
  const pushText=(text,tcs,el)=>{const W=ws(tcs);const tt=tcs['text-transform'];if(tt==='uppercase')text=text.toUpperCase();else if(tt==='lowercase')text=text.toLowerCase();else if(tt==='capitalize')text=text.replace(/(^|\s)(\S)/g,(m,a,b)=>a+b.toUpperCase());
    const font=__fontOf(tcs);const ls=__ls(tcs);const pre=W==='pre'||W==='pre-wrap'||W==='break-spaces';const preLine=W==='pre-line';const nowrap=W==='nowrap'||W==='pre';
    if(!pre){text=text.replace(preLine?/[ \t]+/g:/[\s]+/g,' ');if(preLine)text=text.replace(/ ?\n ?/g,'\n')}
    const parts=text.split(/(\n| )/);for(const p of parts){if(p===''){continue}if(p==='\n'){if(pre||preLine){out.push({t:'br'});lastSpace=true}continue}
      if(p===' '){if(!pre&&lastSpace)continue;out.push({t:'sp',w:__textW(font,' ',ls),brk:!nowrap,cs:tcs,el,font,ls});lastSpace=true;continue}
      const wb=tcs['word-break']==='break-all'||tcs['overflow-wrap']==='anywhere';
      out.push({t:'tx',text:p,w:__textW(font,p,ls),cs:tcs,el,font,ls,wb});lastSpace=false}};
  const walk=(list,pcs,pel)=>{for(const n of list){
    if(n.nodeType===99){const ps=owner._pe[n.pe];const txt=__peContent(ps);if(ps.display==='inline-block'||ps.display==='block'||ps.position==='absolute'){out.push({t:'atom',pe:ps,owner,peName:n.pe,text:txt});lastSpace=false}else pushText(txt,ps,owner);continue}
    if(n.nodeType===3){pushText(n._d,pcs,pel);continue}
    if(n.nodeType!==1)continue;const c=n._cs;if(!c||c.display==='none')continue;if(__isAbs(c)){out.push({t:'abs',el:n});continue}
    if(n._tag==='br'){out.push({t:'br',el:n});lastSpace=true;continue}
    if(c.display==='inline'&&!__isReplaced(n)){const E=__edges(n,c,0);out.push({t:'open',el:n,w:__mnum(E.ml)+E.bl+E.pl,E});if(n._pe&&n._pe.before){const ps=n._pe.before;pushText(__peContent(ps),ps,n)}walk(n.childNodes,c,n);if(n._pe&&n._pe.after){const ps=n._pe.after;pushText(__peContent(ps),ps,n)}out.push({t:'close',el:n,w:__mnum(E.mr)+E.br+E.pr,E});continue}
    out.push({t:'atom',el:n});lastSpace=false}};
  const L=pe?[...(pe.before?[{nodeType:99,pe:'before'}]:[]),...nodes,...(pe.after?[{nodeType:99,pe:'after'}]:[])]:nodes;
  walk(L,cs,owner);
  if(measureOnly){for(const p of out){if(p.t==='atom'){if(p.el){const ii=__outerIntrinsic(p.el);p.w=ii.max;p.wmin=ii.min}else{const f=__fontOf(p.pe);p.w=__textW(f,p.text,__ls(p.pe));}}else if(p.t==='abs'){p.w=0}}}
  return out}
function __peContent(ps){let c=ps.content||'';c=c.trim();const m=/^(['"])(.*)\1$/.exec(c);return m?m[2].replace(/\\([0-9a-f]{1,6})\s?/gi,(x,h)=>String.fromCodePoint(parseInt(h,16))):''}
function __layoutInline(e,cs,nodes,cx,cy,cw,box,pe){
  const pieces=__inlinePieces(nodes,cs,e,pe,false);
  const fontB=__fontOf(cs);const fmB=__fontMetrics(fontB);const lhB=__lineHeight(cs,fmB);
  /* layout atomic inlines first to know their size */
  for(const p of pieces){if(p.t==='atom'){if(p.el){const b=__layoutBlockLevel(p.el,0,0,cw,null,{shrink:true,availW:cw,noAutoMargin:true});p.w=b.bw+b.ml+b.mr;p.h=b.bh+b.mt+b.mb;p.box=b;p.el._atomic=true}else{const f=__fontOf(p.pe);p.w=__textW(f,p.text,__ls(p.pe));p.h=__lineHeight(p.pe,__fontMetrics(f))}}else if(p.t==='abs'){p.w=0}}
  /* line breaking */
  const lines=[];let cur=[],curW=0;
  const nowrapAll=(cs['white-space']==='nowrap'||cs['white-space']==='pre');
  const pushLine=()=>{while(cur.length&&cur[cur.length-1].t==='sp'){curW-=cur[cur.length-1].w;cur.pop()}lines.push({items:cur,w:curW});cur=[];curW=0};
  for(let i=0;i<pieces.length;i++){const p=pieces[i];
    if(p.t==='br'){pushLine();lines[lines.length-1].br=true;continue}
    if(p.t==='sp'&&cur.length===0)continue;
    if(p.t==='open'||p.t==='close'||p.t==='abs'){cur.push(p);curW+=p.w;continue}
    /* width of this piece plus following non-breakable glue (close tags) */
    let w=p.w;
    const canBreakBefore=cur.length>0&&__canBreakBefore(cur,p);
    if(canBreakBefore&&curW+w>cw+0.01&&!nowrapAll){pushLine();if(p.t==='sp')continue}
    if(p.t==='tx'&&p.w>cw&&p.wb&&!nowrapAll){/* break long word */let s=p.text;while(s){let k=1;while(k<=s.length&&curW+__textW(p.font,s.slice(0,k),p.ls)<=cw)k++;k=Math.max(1,k-1);const part=s.slice(0,k);const q=Object.assign({},p,{text:part,w:__textW(p.font,part,p.ls)});cur.push(q);curW+=q.w;s=s.slice(k);if(s)pushLine()}continue}
    cur.push(p);curW+=w}
  if(cur.length||!lines.length)pushLine();
  /* vertical metrics & positioning */
  let y=cy;const outLines=[];const ta=cs['text-align'];let maxRight=cx;let carry=[];const passTag={};
  for(const ln of lines){if(!ln.items.length&&!ln.br&&lines.length>1){continue}
    let asc=fmB.asc+(lhB-(fmB.asc+fmB.desc))/2,desc=lhB-asc;/* strut */
    if(!ln.items.length&&!ln.br&&!pieces.some(p=>p.t!=='abs')){continue}
    const stack=[];
    for(const cc of carry){const c=cc.el._cs;const fm=__fontMetrics(__fontOf(c));const lh=__lineHeight(c,fm);const hl=(lh-(fm.asc+fm.desc))/2;const sh=__vshift(c,cc.el,fm);asc=Math.max(asc,fm.asc+hl+sh);desc=Math.max(desc,fm.desc+hl-sh)}
    for(const it of ln.items){if(it.t==='tx'||it.t==='sp'){const fm=__fontMetrics(it.font);const lh=__lineHeight(it.cs,fm);const hl=(lh-(fm.asc+fm.desc))/2;const sh=__vshift(it.cs,it.el,fm);asc=Math.max(asc,fm.asc+hl+sh);desc=Math.max(desc,fm.desc+hl-sh)}
      else if(it.t==='atom'){const ab=it.el?__atomBaseline(it):it.h*0.8;const va=(it.el?it.el._cs:it.pe)['vertical-align'];if(va==='middle'){const xh=fmB.asc*0.5;const half=it.h/2;asc=Math.max(asc,half+xh*0.5);desc=Math.max(desc,half-xh*0.5)}else if(va==='top'||va==='text-top'){desc=Math.max(desc,it.h-asc)}else if(va==='bottom'||va==='text-bottom'){asc=Math.max(asc,it.h-desc)}else{const sh=__vshiftLen(va,(it.el?it.el._cs:it.pe));asc=Math.max(asc,ab+sh);desc=Math.max(desc,it.h-ab-sh)}}
      else if(it.t==='open'){const c=it.el._cs;const fm=__fontMetrics(__fontOf(c));const lh=__lineHeight(c,fm);const hl=(lh-(fm.asc+fm.desc))/2;const sh=__vshift(c,it.el,fm);asc=Math.max(asc,fm.asc+hl+sh);desc=Math.max(desc,fm.desc+hl-sh)}}
    const lineH=asc+desc;const base=y+asc;
    let x=cx;const free=cw-ln.w;if(ta==='center')x+=free/2;else if(ta==='right'||ta==='end')x+=free;
    if(free<0&&ta==='center')x=cx+free/2;
    const frags=[];const open=[];
    for(const cc of carry){const fm=__fontMetrics(__fontOf(cc.el._cs));const sh=__vshift(cc.el._cs,cc.el,fm);const fr={t:'ib',el:cc.el,x,y:base-sh-fm.asc-cc.E.pt-cc.E.bt,h:fm.asc+fm.desc+cc.E.pt+cc.E.pb+cc.E.bt+cc.E.bb,w:0,first:false,last:false,E:cc.E};frags.push(fr);open.push(fr);const b=cc.el._box;if(b&&b.frs)b.frs.push(fr)}
    for(const it of ln.items){
      if(it.t==='open'){const fm=__fontMetrics(__fontOf(it.el._cs));const sh=__vshift(it.el._cs,it.el,fm);const fr={t:'ib',el:it.el,x:x+__mnum(it.E.ml),y:base-sh-fm.asc-it.E.pt-it.E.bt,h:fm.asc+fm.desc+it.E.pt+it.E.pb+it.E.bt+it.E.bb,w:0,first:true,last:false,E:it.E};frags.push(fr);open.push(fr);x+=it.w;it.el._box=it.el._box&&it.el._box.inl&&it.el._box.lineSet===passTag?it.el._box:{inl:true,bx:fr.x,by:fr.y,bw:0,bh:fr.h,lineSet:passTag,blw:it.E.bl,btw:it.E.bt,pw:0,ph:fr.h,cw:0,ch:0,frs:[]};it.el._box.frs.push(fr);continue}
      if(it.t==='close'){const fr=open.pop();if(fr){fr.w=x+it.w-__mnum(it.E.mr)-fr.x;fr.last=true;const b=it.el._box;if(b&&b.frs){__inlBoxUnion(b)}}x+=it.w;continue}
      if(it.t==='abs'){__queueAbs(it.el,x,y);continue}
      if(it.t==='tx'||it.t==='sp'){const fm=__fontMetrics(it.font);const sh=__vshift(it.cs,it.el,fm);if(it.t==='tx'||frags.length)frags.push({t:'tx',text:it.t==='sp'?' ':it.text,x,y:base-sh,w:it.w,cs:it.cs,font:it.font,ls:it.ls,el:it.el});x+=it.w;continue}
      if(it.t==='atom'){if(it.el){const b=it.box;const va=it.el._cs['vertical-align'];const ab=__atomBaseline(it);let ty;if(va==='middle')ty=base-fmB.asc*0.25-it.h/2;else if(va==='top'||va==='text-top')ty=y;else if(va==='bottom'||va==='text-bottom')ty=y+lineH-it.h;else ty=base-ab-__vshiftLen(va,it.el._cs);__shiftBox(it.el,x-(b.bx-b.ml),ty-(b.by-b.mt));frags.push({t:'atom',el:it.el})}else{frags.push({t:'tx',text:it.text,x,y:base,w:it.w,cs:it.pe,font:__fontOf(it.pe),ls:__ls(it.pe),el:it.owner})}x+=it.w;continue}}
    for(const fr of open){fr.w=x-fr.x;const b=fr.el._box;if(b&&b.frs)__inlBoxUnion(b)}
    carry=open.map(fr=>({el:fr.el,E:fr.E}));
    maxRight=Math.max(maxRight,x);
    outLines.push({frags,y,h:lineH,base,bo:base-y,w:ln.w,x0:cx});
    if(box.baseline==null)box.baseline=base;box.lastBaseline=base;
    y+=lineH}
  /* text-overflow: ellipsis */
  if(cs['text-overflow']==='ellipsis'&&(cs.overflowX!=='visible')&&outLines.length){for(const L of outLines){const right=cx+cw;const tf=L.frags.filter(f=>f.t==='tx');if(!tf.length)continue;const last=tf[tf.length-1];if(last.x+last.w<=right+0.5)continue;const ell='…';for(let k=tf.length-1;k>=0;k--){const f=tf[k];if(f.x>=right){f.text='';continue}let s=f.text;const ew=__textW(f.font,ell,f.ls);while(s.length&&f.x+__textW(f.font,s,f.ls)+ew>right)s=s.slice(0,-1);f.text=s.replace(/\s+$/,'')+ell;f.w=__textW(f.font,f.text,f.ls);break}}}
  box.lines=box.lines?box.lines.concat(outLines):outLines;box.maxRight=maxRight;
  box.contentRight=Math.max(box.contentRight||0,maxRight);
  return y-cy}
function __inlBoxUnion(b){let x0=Infinity,y0=Infinity,x1=-Infinity,y1=-Infinity;for(const f of b.frs){x0=Math.min(x0,f.x);y0=Math.min(y0,f.y);x1=Math.max(x1,f.x+f.w);y1=Math.max(y1,f.y+f.h)}b.bx=x0;b.by=y0;b.bw=x1-x0;b.bh=y1-y0;b.pw=b.bw;b.ph=b.bh}
function __canBreakBefore(cur,p){if(p.t==='sp')return false;const prev=cur[cur.length-1];/* find previous non-tag piece */let k=cur.length-1;while(k>=0&&(cur[k].t==='open'||cur[k].t==='close'||cur[k].t==='abs'))k--;if(k<0)return false;const q=cur[k];if(q.t==='sp')return q.brk;if(p.t==='atom'||q.t==='atom'){return !(p.t==='atom'&&p.el&&p.el._cs&&p.el._cs['white-space']==='nowrap')&&__wrapAllowed(q,p)}return false}
function __wrapAllowed(q,p){/* break opportunity between atomic inline and adjacent content (Chrome allows breaks around replaced/inline-block) */const c=(p.el&&p.el.parentNode&&p.el.parentNode._cs)||(q.el&&q.el._cs);if(c&&(c['white-space']==='nowrap'||c['white-space']==='pre'))return false;return true}
function __vshift(cs,el,fm){const va=cs['vertical-align'];if(!va||va==='baseline')return 0;if(va==='super')return fm.asc*0.33;if(va==='sub')return-fm.desc*0.8;if(va==='middle'||va==='top'||va==='bottom'||va==='text-top'||va==='text-bottom')return 0;return __vshiftLen(va,cs)}
function __vshiftLen(va,cs){if(!va||va==='baseline'||!/^-?[\d.]/.test(va))return 0;return __px(va,{pct:__lineHeight(cs,__fontMetrics(__fontOf(cs))),fs:cs.__fs})}
function __atomBaseline(it){const e=it.el,b=it.box;const cs=e._cs;/* inline-block: last line baseline unless overflow!=visible or no lines; replaced: bottom margin edge */
  if(__isReplaced(e)){if(e._tag==='input'||e._tag==='select'){const fm=__fontMetrics(__fontOf(cs));return b.mt+b.btw+b.pt+((b.bh-b.btw-b.bbw-b.pt-b.pb)-(fm.asc+fm.desc))/2+fm.asc}return it.h-b.mb*0}
  const lb=__lastBaseline(e);if(lb==null||cs.overflowY!=='visible'&&cs.overflowY!==undefined&&cs.display==='inline-block')return b.mt+b.bh;return lb-(b.by-b.mt)}
function __lastBaseline(e){const b=e._box;if(!b)return null;if(__inner(e._cs)==='flex'||__inner(e._cs)==='grid'){/* first item's baseline */for(const c of e.children){if(c._box&&c._cs&&!__isAbs(c._cs)){const v=__lastBaseline(c);if(v!=null)return v}}return null}
  if(b.lastBaseline!=null&&!(b.anonLines))return b.lastBaseline;let last=null;if(b.lastBaseline!=null)last=b.lastBaseline;for(const c of e.children){if(c._box&&!c._atomic&&c._cs&&!__isAbs(c._cs)&&__isBlockLevel(c._cs)){const v=__lastBaseline(c);if(v!=null)last=v}}return last}
/* ---------- flexbox ---------- */
function __flexItems(e){const out=[];let anon=null;const nodes=e.childNodes;
  const add=n=>{if(!anon){anon={anon:true,nodes:[]};out.push(anon)}anon.nodes.push(n)};
  if(e._pe&&e._pe.before&&e._pe.before.content)out.push({anon:true,nodes:[],pe:'before'});
  for(const n of nodes){if(n.nodeType===3){if(/[^\s]/.test(n._d))add(n);else if(anon)anon.nodes.push(n);continue}if(n.nodeType!==1)continue;const c=n._cs;if(!c||c.display==='none'){n._box=null;continue}if(__isAbs(c)){out.push({abs:true,el:n});continue}anon=null;out.push({el:n})}
  if(e._pe&&e._pe.after&&e._pe.after.content)out.push({anon:true,nodes:[],pe:'after'});
  return out}
function __layoutFlex(e,cs,cx,cy,cw,chDef,box){
  const dir=cs['flex-direction']||'row';const col=dir.startsWith('column');const rev=dir.endsWith('reverse');const wrap=cs['flex-wrap']!=='nowrap';
  const rg=__px(cs['row-gap']==='normal'?'0':cs['row-gap'],{pct:chDef,fs:cs.__fs}),cg=__px(cs['column-gap']==='normal'?'0':cs['column-gap'],{pct:cw,fs:cs.__fs});
  const mainGap=col?rg:cg,crossGap=col?cg:rg;
  const raw=__flexItems(e);const items=[];
  for(const it of raw){if(it.abs){__queueAbs(it.el,cx,cy);continue}if(it.anon){/* anonymous flex item: text run */const fake=__anonItem(e,cs,it);items.push(fake);continue}const c=it.el._cs;items.push({el:it.el,cs:c,order:+c.order||0})}
  items.forEach((it,i)=>it.idx=i);items.sort((a,b)=>a.order-b.order||a.idx-b.idx);
  const mainSize=col?chDef:cw;/* may be null for column */
  const crossSize=col?cw:chDef;
  for(const it of items){const c=it.cs;const E=it.anon?{ml:0,mr:0,mt:0,mb:0,pl:0,pr:0,pt:0,pb:0,bl:0,br:0,bt:0,bb:0}:__edges(it.el,c,cw);it.E=E;
    const mm=col?[E.mt,E.mb]:[E.ml,E.mr];it.mStart=mm[0];it.mEnd=mm[1];const cm=col?[E.ml,E.mr]:[E.mt,E.mb];it.cStart=cm[0];it.cEnd=cm[1];
    it.grow=parseFloat(c['flex-grow'])||0;it.shrink=c['flex-shrink']===undefined?1:parseFloat(c['flex-shrink']);if(isNaN(it.shrink))it.shrink=1;
    const fb=c['flex-basis'];let base=null;
    if(fb&&fb!=='auto'&&fb!=='content'){if(/%/.test(fb)){if(mainSize!=null)base=__px(fb,{pct:mainSize,fs:c.__fs})}else base=__lenEval(fb,{pct:mainSize,fs:c.__fs});if(base!=null&&c['box-sizing']!=='border-box')base+=col?E.pt+E.pb+E.bt+E.bb:E.pl+E.pr+E.bl+E.br}
    if(base==null&&!it.anon){base=col?__specH(it.el,c,chDef,E):__specW(it.el,c,cw,E);if(base==null&&!col&&__isReplaced(it.el)){base=__replacedSize(it.el,c,E,cw,chDef).w}}
    if(base==null){if(col){/* content height at the item's cross size */const w=__flexCrossSizeGuess(it,crossSize,cs);it.measW=w;base=__measureHeight(it,w,chDef)}else{const ii=it.anon?it.ii:__intrinsic(it.el);base=ii.max}}
    const pbm=it.anon?0:(col?E.pt+E.pb+E.bt+E.bb:E.pl+E.pr+E.bl+E.br);base=Math.max(base,pbm);
    it.base=base;
    /* min/max in main axis */
    const minProp=col?c['min-height']:c['min-width'];let mn;
    if(it.anon)mn=col?0:it.ii.min;
    else if(minProp==='auto'||minProp===undefined){if((col?c.overflowY:c.overflowX)!=='visible'&&(col?c.overflowY:c.overflowX)!==undefined)mn=0;else if(col){const sh=__specH(it.el,c,chDef,E);mn=sh!=null?Math.min(sh,base):Math.min(base,__measureHeight(it,__flexCrossSizeGuess(it,crossSize,cs),chDef))}else{const ii=__intrinsic(it.el);const sw=__specW(it.el,c,cw,E);mn=sw!=null?Math.min(sw,ii.min):ii.min;if(__isReplaced(it.el))mn=Math.min(mn,base)}}
    else{mn=__lenEval(minProp,{pct:col?chDef:cw,fs:c.__fs})||0;if(c['box-sizing']!=='border-box')mn+=col?E.pt+E.pb+E.bt+E.bb:E.pl+E.pr+E.bl+E.br}
    const maxProp=col?c['max-height']:c['max-width'];let mx=Infinity;if(!it.anon&&maxProp&&maxProp!=='none'&&!(/%/.test(maxProp)&&(col?chDef:cw)==null)){const v=__lenEval(maxProp,{pct:col?chDef:cw,fs:c.__fs});if(v!=null)mx=v+(c['box-sizing']!=='border-box'?(col?E.pt+E.pb+E.bt+E.bb:E.pl+E.pr+E.bl+E.br):0)}
    mn=Math.max(mn,pbm);it.min=mn;it.max=Math.max(mn,mx);it.hyp=Math.max(mn,Math.min(mx,base))}
  /* lines */
  const lines=[];const avail=mainSize!=null?mainSize:Infinity;
  if(!wrap||!isFinite(avail))lines.push(items.slice());else{let cur=[],used=0;for(const it of items){const ow=it.hyp+__mnum(it.mStart)+__mnum(it.mEnd);if(cur.length&&used+mainGap+ow>avail+0.01){lines.push(cur);cur=[];used=0}used+=(cur.length?mainGap:0)+ow;cur.push(it)}if(cur.length)lines.push(cur)}
  /* resolve flexible lengths per line */
  let containerMain=mainSize;
  if(containerMain==null){let mx=0;for(const L of lines){let s=0;L.forEach((it,i)=>{s+=it.hyp+__mnum(it.mStart)+__mnum(it.mEnd)+(i?mainGap:0)});mx=Math.max(mx,s)}containerMain=mx}
  for(const L of lines){__resolveFlex(L,containerMain,mainGap)}
  /* cross sizes */
  for(const L of lines){let lc=0;for(const it of L){const mainB=it.size;let cross;
      if(col){/* cross = width */const sw=it.anon?null:__specW(it.el,it.cs,cw,it.E);if(sw!=null)cross=sw;else if(__alignSelf(it,cs)==='stretch'&&it.cStart!=='auto'&&it.cEnd!=='auto'&&crossSize!=null)cross=crossSize-__mnum(it.cStart)-__mnum(it.cEnd);else{const ii=it.anon?it.ii:__intrinsic(it.el);const av=(crossSize!=null?crossSize:cw)-__mnum(it.cStart)-__mnum(it.cEnd);cross=Math.min(Math.max(ii.min,av),ii.max)}if(!it.anon)cross=__clampW(cross,it.cs,cw,it.E);it.cross=cross;it.lay=__layoutItem(it,cx,cy,cross,mainB,cw,chDef,true)}
      else{const sh=it.anon?null:__specH(it.el,it.cs,chDef,it.E);const lay=__layoutItem(it,cx,cy,mainB,sh,cw,chDef,false);it.lay=lay;it.cross=lay.bh}
      lc=Math.max(lc,it.cross+__mnum(it.cStart)+__mnum(it.cEnd))}
    L.cross=lc}
  let containerCross=crossSize;
  if(!wrap&&lines.length===1&&containerCross!=null)lines[0].cross=containerCross;
  let sumCross=0;lines.forEach((L,i)=>{sumCross+=L.cross+(i?crossGap:0)});
  if(containerCross==null)containerCross=sumCross;
  /* align-content */
  let cOff=0,cExtra=0;const ac=cs['align-content'];const freeC=containerCross-sumCross;
  if(wrap&&lines.length){if(ac==='center')cOff=freeC/2;else if(ac==='flex-end'||ac==='end')cOff=freeC;else if(ac==='space-between'&&lines.length>1)cExtra=freeC/(lines.length-1);else if(ac==='space-around'){cExtra=freeC/lines.length;cOff=cExtra/2}else if((ac==='normal'||ac==='stretch')&&freeC>0){const add=freeC/lines.length;for(const L of lines)L.cross+=add}}
  else if(!wrap&&lines.length===1){lines[0].cross=containerCross}
  /* stretch & position */
  let cpos=cOff;let maxMainEnd=0,maxCrossEnd=0;
  for(const L of lines){/* main axis positions */let used=0;L.forEach((it,i)=>{used+=it.size+__mnum(it.mStart)+__mnum(it.mEnd)+(i?mainGap:0)});let free=containerMain-used;
    let autoM=0;for(const it of L){if(it.mStart==='auto')autoM++;if(it.mEnd==='auto')autoM++}
    let pos=0,between=0;const jc=cs['justify-content'];
    if(autoM&&free>0){/* auto margins absorb */}else if(jc==='center')pos=free/2;else if(jc==='flex-end'||jc==='end'||(jc==='right'&&!col))pos=free;else if(jc==='space-between'&&L.length>1)between=Math.max(0,free)/(L.length-1);else if(jc==='space-between'&&free<0){}else if(jc==='space-around'){between=free/L.length;pos=between/2}else if(jc==='space-evenly'){between=free/(L.length+1);pos=between}
    if(free<0&&(jc==='space-between'||jc==='space-around'||jc==='space-evenly'))between=0,pos=jc==='space-between'?0:pos<0&&jc!=='center'?0:pos;
    const am=autoM&&free>0?free/autoM:0;
    const seq=rev?L.slice().reverse():L;
    for(const it of seq){const ms=it.mStart==='auto'?am:__mnum(it.mStart),me=it.mEnd==='auto'?am:__mnum(it.mEnd);
      const mainStart=pos+ms;pos+=ms+it.size+me+mainGap+between;
      /* cross */const as=__alignSelf(it,cs);const cs0=it.cStart==='auto'?0:__mnum(it.cStart),ce0=it.cEnd==='auto'?0:__mnum(it.cEnd);
      let cross=it.cross;const lineCross=L.cross;
      if(as==='stretch'&&it.cStart!=='auto'&&it.cEnd!=='auto'){const hasSpec=it.anon?false:(col?__specW(it.el,it.cs,cw,it.E):__specH(it.el,it.cs,chDef,it.E))!=null;if(!hasSpec){let nc=lineCross-cs0-ce0;if(!it.anon)nc=col?__clampW(nc,it.cs,cw,it.E):__clampH(nc,it.cs,chDef,it.E);if(Math.abs(nc-cross)>0.01||!col){cross=nc;it.lay=__layoutItem(it,cx,cy,col?cross:it.size,col?it.size:cross,cw,chDef,col,true)}}}
      let cpos2;const freeI=lineCross-cross-cs0-ce0;
      if(it.cStart==='auto'&&it.cEnd==='auto')cpos2=cs0+Math.max(0,freeI)/2;else if(it.cStart==='auto')cpos2=Math.max(0,freeI)+cs0;else if(it.cEnd==='auto')cpos2=cs0;
      else if(as==='center')cpos2=cs0+freeI/2;else if(as==='flex-end'||as==='end'||as==='self-end')cpos2=cs0+freeI;else cpos2=cs0;
      const ix=col?cx+cpos+cpos2:cx+mainStart,iy=col?cy+mainStart:cy+cpos+cpos2;
      __placeItem(it,ix,iy);
      maxMainEnd=Math.max(maxMainEnd,mainStart+it.size+me);maxCrossEnd=Math.max(maxCrossEnd,cpos+cpos2+cross+ce0)}
    if(rev){/* reverse: mirror positions within container */for(const it of L){const b=it.lay;if(!b)continue;if(col){const ny=cy+containerMain-(b.by-cy)-b.bh;__placeItemAbs(it,b.bx,ny)}else{const nx=cx+containerMain-(b.bx-cx)-b.bw;__placeItemAbs(it,nx,b.by)}}}
    cpos+=L.cross+crossGap+cExtra}
  box.contentRight=col?cx+Math.max(cw,maxCrossEnd):cx+Math.max(cw,maxMainEnd);box.contentBottom=col?cy+Math.max(maxMainEnd,0):cy+Math.max(maxCrossEnd,0);
  /* baseline for the flex container = first item's */
  return col?(mainSize!=null?mainSize:containerMain):containerCross}
function __alignSelf(it,cs){let a=it.anon?'auto':it.cs['align-self'];if(!a||a==='auto')a=cs['align-items'];if(!a||a==='normal')a='stretch';if(a==='baseline'||a==='first baseline'||a==='last baseline')a='flex-start';if(a==='start'||a==='self-start')a='flex-start';return a}
function __flexCrossSizeGuess(it,crossSize,cs){if(it.anon)return crossSize!=null?crossSize:Math.min(it.ii.max,innerWidth);const sw=__specW(it.el,it.cs,crossSize,it.E);if(sw!=null)return sw;const st=__alignSelf(it,cs)==='stretch';if(st&&crossSize!=null)return crossSize-__mnum(it.E.ml)-__mnum(it.E.mr);const ii=__intrinsic(it.el);const av=(crossSize!=null?crossSize:innerWidth)-__mnum(it.E.ml)-__mnum(it.E.mr);return Math.min(Math.max(ii.min,av),ii.max)}
function __measureHeight(it,w,chDef){__measuring++;try{if(it.anon){const tmp={lines:null};const h=__layoutInline(it.owner,it.owner._cs,it.nodes,0,0,w,tmp,it.pe);return h}const b=__layoutBlockLevel(it.el,0,0,w,null,{forceW:w,E:it.E,noAutoMargin:true});return b.bh}finally{__measuring--}}
function __resolveFlex(L,containerMain,gap){let used=0;L.forEach((it,i)=>{used+=it.hyp+__mnum(it.mStart)+__mnum(it.mEnd)+(i?gap:0)});const growing=used<containerMain;
  for(const it of L){it.size=it.hyp;it.frozen=growing?it.grow===0||it.base>it.hyp&&false:it.shrink===0;if(growing&&it.grow===0)it.frozen=true;if(!growing&&it.shrink===0)it.frozen=true;if(growing&&it.base>it.hyp)it.frozen=true;if(!growing&&it.base<it.hyp)it.frozen=true;if(it.frozen)it.size=it.hyp}
  for(let iter=0;iter<10;iter++){const unf=L.filter(it=>!it.frozen);if(!unf.length)break;let free=containerMain;L.forEach((it,i)=>{free-=(it.frozen?it.size:it.base)+__mnum(it.mStart)+__mnum(it.mEnd)+(i?gap:0)});
    let sumF=0;for(const it of unf)sumF+=growing?it.grow:it.shrink*it.base;if(growing){let sg=0;for(const it of unf)sg+=it.grow;if(sg<1)free=free*sg}
    let totalV=0;for(const it of unf){let t;if(growing)t=it.base+(sumF?free*it.grow/sumF:0);else t=it.base+(sumF?free*it.shrink*it.base/sumF:0);const c=Math.max(it.min,Math.min(it.max,t));it.tsize=c;totalV+=c-t}
    if(Math.abs(totalV)<0.01){for(const it of unf){it.size=it.tsize;it.frozen=true}break}
    for(const it of unf){if(totalV>0&&it.tsize>(growing?it.base+(sumF?free*it.grow/sumF:0):it.base+(sumF?free*it.shrink*it.base/sumF:0))-0.001&&it.tsize===it.min){it.size=it.tsize;it.frozen=true}else if(totalV<0&&it.tsize===it.max){it.size=it.tsize;it.frozen=true}}
    if(L.every(it=>it.frozen))break;
    if(iter===9)for(const it of unf){it.size=it.tsize;it.frozen=true}}
  for(const it of L)if(it.size==null||isNaN(it.size))it.size=it.hyp}
function __anonItem(e,cs,it){const nodes=it.pe?[]:it.nodes;const pe=it.pe?{[it.pe]:e._pe[it.pe]}:null;const ii=__inlineIntrinsic(nodes,cs,e,pe);return{anon:true,owner:e,nodes,pe,cs,ii,order:0}}
function __layoutItem(it,cx,cy,w,h,cbW,cbH,col,final){if(it.anon){const tmp={lines:null,baseline:null};const hh=__layoutInline(it.owner,it.owner._cs,it.nodes,0,0,w,tmp,it.pe);it.anonBox=tmp;return{bx:0,by:0,bw:w,bh:h!=null?h:hh,anon:tmp}}
  if(col){/* w = cross (width), h = main (height) */return __layoutBlockLevel(it.el,0,0,w+__mnum(it.E.ml)+__mnum(it.E.mr),cbH,{forceW:w,forceH:h,E:it.E,noAutoMargin:true,cbHdef:cbH})}
  return __layoutBlockLevel(it.el,0,0,w+__mnum(it.E.ml)+__mnum(it.E.mr),cbH,{forceW:w,forceH:h!=null?h:null,E:it.E,noAutoMargin:true})}
function __placeItem(it,x,y){const b=it.lay;if(it.anon){const tmp=it.anonBox;if(tmp&&tmp.lines){const dx=x,dy=y;for(const ln of tmp.lines){for(const f of ln.frags){if(f.t==='atom')__shiftBox(f.el,dx,dy);else{f.x+=dx;f.y+=dy}}ln.y+=dy;ln.base+=dy}const ob=it.owner._box;(ob.anonLines||(ob.anonLines=[])).push(tmp.lines);if(ob.baseline==null&&tmp.baseline!=null)ob.baseline=tmp.baseline+dy}return}
  __shiftBox(it.el,x-b.bx,y-b.by)}
function __placeItemAbs(it,x,y){if(it.anon)return;const b=it.lay;__shiftBox(it.el,x-b.bx,y-b.by)}
/* ---------- grid ---------- */
function __gridTracks(cs,cw){const v=cs['grid-template-columns'];if(!v||v==='none')return null;const gap=__px(cs['column-gap']==='normal'?'0':cs['column-gap'],{pct:cw,fs:cs.__fs});const out=[];
  for(const t of __splitTop(v,' ')){const m=/^repeat\(\s*([^,]+)\s*,(.*)\)$/.exec(t);if(m){const cnt=m[1].trim();const tr=__splitTop(m[2].trim(),' ');if(cnt==='auto-fill'||cnt==='auto-fit'){let minW=0;for(const x of tr){const mm=/^minmax\(([^,]+),(.+)\)$/.exec(x);minW+=__px(mm?mm[1]:x,{pct:cw,fs:cs.__fs})}const n=cw==null?1:Math.max(1,Math.floor((cw+gap)/(minW+gap*tr.length)));for(let i=0;i<n;i++)out.push(...tr)}else{for(let i=0;i<parseInt(cnt,10);i++)out.push(...tr)}}else out.push(t)}
  return{tracks:out,gap}}
function __gridColCount(cs,cw){const t=__gridTracks(cs,cw);return t?t.tracks.length:1}
function __gridFixedMin(cs){const v=cs['grid-template-columns']||'';const auto=/auto-fill|auto-fit/.test(v);let total=0;const m=/minmax\(([^,]+),/.exec(v);if(auto&&m)total=__px(m[1],{pct:0,fs:cs.__fs});return{total,autoFill:auto}}
function __layoutGrid(e,cs,cx,cy,cw,chDef,box){const T=__gridTracks(cs,cw)||{tracks:['1fr'],gap:0};const gap=T.gap;const rg=__px(cs['row-gap']==='normal'?'0':cs['row-gap'],{pct:chDef,fs:cs.__fs});
  const items=[];for(const c of e.childNodes){if(c.nodeType!==1)continue;const ccs=c._cs;if(!ccs||ccs.display==='none'){c._box=null;continue}if(__isAbs(ccs)){__queueAbs(c,cx,cy);continue}items.push(c)}
  const n=T.tracks.length;
  /* placement */let r=0,col=0;const place=[];
  for(const c of items){const gc=c._cs['grid-column']||'auto';let span=1,start=null;const m=/span\s+(\d+)/.exec(gc);if(m)span=Math.min(n,parseInt(m[1],10));else if(gc!=='auto'){const p=gc.split('/').map(s=>s.trim());let a=parseInt(p[0],10),b=p[1]!==undefined?parseInt(p[1],10):NaN;if(!isNaN(a)){if(a<0)a=n+2+a;if(!isNaN(b)){if(b<0)b=n+2+b;span=Math.max(1,b-a)}start=a-1;if(p[1]&&/span\s+(\d+)/.test(p[1]))span=parseInt(/span\s+(\d+)/.exec(p[1])[1],10)}}
    if(start!=null){if(start<col)r++;col=start}if(col+span>n){r++;col=start!=null?start:0}place.push({c,r,col,span});col+=span;if(col>=n){col=0;r++}}
  /* column sizes */const widths=new Array(n).fill(0);let fixed=0;const fr=new Array(n).fill(0);const autoIdx=[];
  T.tracks.forEach((t,i)=>{const mm=/^minmax\(([^,]+),(.+)\)$/.exec(t);const hi=mm?mm[2].trim():t;const lo=mm?mm[1].trim():null;
    if(/fr$/.test(hi)){fr[i]=parseFloat(hi);widths[i]=lo?__px(lo,{pct:cw,fs:cs.__fs}):0}else if(hi==='auto'||hi==='min-content'||hi==='max-content'){autoIdx.push(i)}else{widths[i]=__px(hi,{pct:cw,fs:cs.__fs})}});
  for(const i of autoIdx){let mx=0;for(const p of place)if(p.col===i&&p.span===1)mx=Math.max(mx,__outerIntrinsic(p.c).max);widths[i]=mx}
  /* fr min-content floor */for(let i=0;i<n;i++)if(fr[i]){let mn=0;for(const p of place)if(p.col===i&&p.span===1)mn=Math.max(mn,__outerIntrinsic(p.c).min);fr[i]={f:fr[i],min:Math.max(widths[i],T.tracks[i].startsWith('minmax')?widths[i]:mn)}}
  let used=gap*(n-1);for(let i=0;i<n;i++)if(!fr[i])used+=widths[i];
  const frs=[];for(let i=0;i<n;i++)if(fr[i])frs.push(i);
  if(frs.length){let left=Math.max(0,cw-used);let active=frs.slice();for(let it=0;it<5;it++){const sf=active.reduce((s,i)=>s+fr[i].f,0);const unit=sf?left/Math.max(1,sf):0;let viol=false;for(const i of active){if(unit*fr[i].f<fr[i].min){viol=true}}if(!viol||it===4){for(const i of active)widths[i]=Math.max(fr[i].min,unit*fr[i].f);break}const nact=[];for(const i of active){if(unit*fr[i].f<fr[i].min){widths[i]=fr[i].min;left-=fr[i].min}else nact.push(i)}active=nact;if(!active.length)break}}
  const colX=[];let xx=0;for(let i=0;i<n;i++){colX.push(xx);xx+=widths[i]+gap}
  /* rows */const rows=Math.max(0,...place.map(p=>p.r+1));const rowH=new Array(rows).fill(0);
  for(const p of place){let w=0;for(let k=0;k<p.span;k++)w+=widths[p.col+k]+(k?gap:0);p.w=w;const b=__layoutBlockLevel(p.c,0,0,w,null,{E:__edges(p.c,p.c._cs,w),noAutoMargin:false});p.h=b.bh+b.mt+b.mb;rowH[p.r]=Math.max(rowH[p.r],p.h)}
  /* min-height of explicit rows? (grid-auto-rows auto) */
  const rowY=[];let yy=0;for(let i=0;i<rows;i++){rowY.push(yy);yy+=rowH[i]+(i<rows-1?rg:0)}
  const ai=cs['align-items']||'normal';
  for(const p of place){const c=p.c;const ccs=c._cs;const E=__edges(c,ccs,p.w);let as=ccs['align-self'];if(!as||as==='auto')as=ai;if(as==='normal')as='stretch';
    const hasH=__specH(c,ccs,null,E)!=null||__aspect(ccs);let b=c._box;
    if(as==='stretch'&&!hasH&&Math.abs(b.bh+b.mt+b.mb-rowH[p.r])>0.01){b=__layoutBlockLevel(c,0,0,p.w,null,{forceH:rowH[p.r]-__mnum(E.mt)-__mnum(E.mb),E})}
    let oy=0;const fh=rowH[p.r]-(b.bh+b.mt+b.mb);if(as==='center')oy=fh/2;else if(as==='end'||as==='flex-end')oy=fh;
    let ox=0;const ji=ccs['justify-self']&&ccs['justify-self']!=='auto'?ccs['justify-self']:(cs['justify-items']||'normal');
    __shiftBox(c,cx+colX[p.col]+ox-(b.bx-b.ml),cy+rowY[p.r]+oy-(b.by-b.mt))}
  box.contentBottom=cy+yy;box.contentRight=cx+Math.max(cw,xx-gap);
  return yy}
