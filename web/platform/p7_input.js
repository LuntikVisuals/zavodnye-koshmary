/* WW Unity platform: native input -> DOM events (Chrome-Android-like touch model + desktop mouse/keyboard). */
'use strict';
const __ptr=new Map();/* id -> state */
let __touchList=[];/* active touches in order */
let __scrollFling=null,__selPopup=null,__lastClickT=0;
const __SLOP=10;
function __mods(o){return{shiftKey:!!o.sh,ctrlKey:!!o.ct,altKey:!!o.al,metaKey:false}}
function __mkTouch(p){return new Touch({identifier:p.id,target:p.target,clientX:p.x,clientY:p.y,pageX:p.x,pageY:p.y,screenX:p.x,screenY:p.y,radiusX:10,radiusY:10,force:1})}
function __touchEv(type,p,changed){const all=__touchList.map(__mkTouch);const tgt=all.filter(t=>t.target===p.target);const ch=changed.map(__mkTouch);return new TouchEvent(type,{bubbles:true,cancelable:true,touches:new TouchList(all),targetTouches:new TouchList(tgt),changedTouches:new TouchList(ch)})}
function __ptrEv(type,p,extra){const o=Object.assign({bubbles:type!=='pointerenter'&&type!=='pointerleave',cancelable:type!=='pointercancel'&&type!=='pointerenter'&&type!=='pointerleave',clientX:p.x,clientY:p.y,screenX:p.x,screenY:p.y,pageX:p.x,pageY:p.y,pointerId:p.pid,pointerType:p.mouse?'mouse':'touch',isPrimary:p.primary,button:p.btn,buttons:p.buttons,width:p.mouse?1:20,height:p.mouse?1:20,pressure:p.buttons?0.5:0},extra||{});return new PointerEvent(type,o)}
function __mouseEv(type,p,detail){return new MouseEvent(type,{bubbles:true,cancelable:true,clientX:p.x,clientY:p.y,screenX:p.x,screenY:p.y,pageX:p.x,pageY:p.y,button:p.btn||0,buttons:p.buttons,detail:detail||1})}
function __ptrTarget(p){const cap=__pointerCapture.get(p.pid);if(cap&&cap.isConnected)return cap;return null}
function __setActive(el){const s=new Set();let n=el;while(n&&n.nodeType===1){s.add(n);n=n.parentNode}__activeSet.clear();for(const x of s)__activeSet.add(x);__restyleState()}
function __clearActive(){if(__activeSet.size){__activeSet.clear();__restyleState()}}
function __restyleState(){__touchDom()}
function __commonAncestor(a,b){const s=new Set();let n=a;while(n){s.add(n);n=n.parentNode}n=b;while(n&&!s.has(n))n=n.parentNode;return n}
function __focusable(el){let n=el;while(n&&n.nodeType===1){const t=n._tag;if((t==='input'||t==='select'||t==='textarea'||t==='button')&&!n.disabled)return n;if(n.hasAttribute&&n.hasAttribute('tabindex'))return n;n=n.parentNode}return null}
function __scrollableAt(el,dx,dy){let n=el;while(n&&n.nodeType===1){const cs=n._cs,b=n._box;if(cs&&b&&!b.inl){const oy=/(auto|scroll)/.test(cs.overflowY)&&b.ch>b.ph+1,ox=/(auto|scroll)/.test(cs.overflowX)&&b.cw>b.pw+1;if((oy&&Math.abs(dy)>=Math.abs(dx))||(ox&&Math.abs(dx)>Math.abs(dy)))return n;if(oy||ox){/* can scroll in the other axis; still prefer it if chain ends */}}n=n.parentNode}
  n=el;while(n&&n.nodeType===1){const cs=n._cs,b=n._box;if(cs&&b&&!b.inl&&((/(auto|scroll)/.test(cs.overflowY)&&b.ch>b.ph+1)||(/(auto|scroll)/.test(cs.overflowX)&&b.cw>b.pw+1)))return n;n=n.parentNode}return null}
function __scrollBy(el,dx,dy){const b=el._box;if(!b)return false;const ox=el.scrollLeft_||0,oy=el.scrollTop_||0;const nx=Math.max(0,Math.min(b.cw-b.pw,ox+dx)),ny=Math.max(0,Math.min(b.ch-b.ph,oy+dy));if(nx===ox&&ny===oy)return false;el.scrollLeft_=nx;el.scrollTop_=ny;__touchPaint();el.dispatchEvent(new Event('scroll'));return true}
function __rangeSet(el,x){const b=el._box;if(!b)return;const mn=el.min===''?0:+el.min,mx=el.max===''?100:+el.max;const st=el.step===''||el.step==='any'?1:+el.step||1;const r=8;const cx=b.bx+b.blw+b.pl+r,cw=Math.max(1,b.bw-b.blw-b.brw-b.pl-b.pr-r*2);let sx=0;let n=el.parentNode;while(n&&n.nodeType===1){sx+=n.scrollLeft_||0;n=n.parentNode}const f=Math.max(0,Math.min(1,(x+sx-cx)/cw));let v=mn+f*(mx-mn);v=Math.round((v-mn)/st)*st+mn;v=Math.max(mn,Math.min(mx,v));const s=String(+v.toFixed(6));if(el.value!==s){el.value=s;el.dispatchEvent(new Event('input',{bubbles:true}));__touchPaint()}}
function __pDown(id,x,y,mouse,btn){if(__selPopup){__selPopupTap(x,y);return}
  if(__scrollFling)__scrollFling=null;
  const target=__hitTest(x,y);const primary=mouse||__touchList.length===0;const p={id,pid:mouse?1:id+2,x,y,x0:x,y0:y,mouse,btn:btn||0,buttons:mouse?(btn===2?2:btn===1?4:1):1,primary,target,t0:performance.now(),moved:false,scrolling:null,cancelled:false,touchPrevented:false,range:null,lastX:x,lastY:y,vel:[0,0],lastT:performance.now()};__ptr.set(id,p);
  if(!mouse)__touchList.push(p);
  const pd=__ptrEv('pointerdown',p);target.dispatchEvent(pd);
  if(!mouse){/* implicit capture for touch */if(!__pointerCapture.has(p.pid)&&target.isConnected)__pointerCapture.set(p.pid,target);const te=__touchEv('touchstart',p,[p]);target.dispatchEvent(te);if(te.defaultPrevented)p.touchPrevented=true}
  else if(!pd.defaultPrevented){target.dispatchEvent(__mouseEv('mousedown',p))}
  __setActive(target);
  const f=__focusable(target);if(f!==document._focus){if(f)__setFocus(f);else if(document._focus)__setFocus(null)}
  if(target._tag==='input'&&target.type==='range'&&!target.disabled){p.range=target;if(mouse)__rangeSet(target,x)}}
function __pMove(id,x,y,mouse,buttons){let p=__ptr.get(id);if(!p){if(!mouse)return;/* hover move */const t=__hitTest(x,y);__hover(t);const hp={pid:1,x,y,mouse:true,btn:-1,buttons:0,primary:true};t.dispatchEvent(__ptrEv('pointermove',hp));t.dispatchEvent(__mouseEv('mousemove',hp));return}
  const now=performance.now();const dt=Math.max(1,now-p.lastT);p.vel=[(x-p.lastX)/dt*16.67*0.6+p.vel[0]*0.4,(y-p.lastY)/dt*16.67*0.6+p.vel[1]*0.4];
  const dxs=x-p.lastX,dys=y-p.lastY;p.lastX=x;p.lastY=y;p.lastT=now;p.x=x;p.y=y;
  if(!p.moved&&Math.hypot(x-p.x0,y-p.y0)>__SLOP)p.moved=true;
  if(p.scrolling){__scrollBy(p.scrolling,-dxs,-dys);return}
  if(p.cancelled)return;
  const tgt=__ptrTarget(p)||(mouse?__hitTest(x,y):p.target);
  tgt.dispatchEvent(__ptrEv('pointermove',p));
  if(!mouse){const te=__touchEv('touchmove',p,[p]);p.target.dispatchEvent(te);if(te.defaultPrevented)p.touchPrevented=true;
    if(p.range){__rangeSet(p.range,x);return}
    if(p.moved&&!p.touchPrevented){const sc=__scrollableAt(p.target,x-p.x0,y-p.y0);if(sc){p.scrolling=sc;p.cancelled=true;__clearActive();tgt.dispatchEvent(__ptrEv('pointercancel',p));__pointerCapture.delete(p.pid);__scrollBy(sc,-(x-p.x0),-(y-p.y0))}}}
  else{tgt.dispatchEvent(__mouseEv('mousemove',p));if(p.range)__rangeSet(p.range,x)}
  if(p.moved&&!mouse)__clearActive()}
function __pUp(id,x,y,mouse,btn){const p=__ptr.get(id);if(!p)return;__ptr.delete(id);if(!mouse)__touchList=__touchList.filter(q=>q!==p);p.x=x;p.y=y;p.buttons=0;
  if(p.scrolling){const v=p.vel;if(Math.hypot(v[0],v[1])>1)__scrollFling={el:p.scrolling,vx:-v[0],vy:-v[1]};return}
  __clearActive();
  if(p.cancelled)return;
  const cap=__ptrTarget(p);const tgt=cap||(mouse?__hitTest(x,y):p.target);
  tgt.dispatchEvent(__ptrEv('pointerup',p));__pointerCapture.delete(p.pid);
  if(!mouse){const te=__touchEv('touchend',p,[p]);p.target.dispatchEvent(te);if(te.defaultPrevented)p.touchPrevented=true}else tgt.dispatchEvent(__mouseEv('mouseup',p));
  if(p.range){if(!mouse)__rangeSet(p.range,x);p.range.dispatchEvent(new Event('change',{bubbles:true}));return}
  /* click synthesis */
  if(p.touchPrevented)return;if(!mouse&&p.moved)return;
  let ct;if(mouse){const up=__hitTest(x,y);ct=__commonAncestor(p.target,up)}else ct=__hitTest(x,y);
  if(!ct||!ct.isConnected)return;if(mouse&&p.btn!==0)return;
  const now=performance.now();const det=now-__lastClickT<300?2:1;__lastClickT=now;
  {let n=ct;while(n&&n.nodeType===1){if((n._tag==='button'||n._tag==='input'||n._tag==='select')&&n.disabled)return;n=n.parentNode}}
  ct.dispatchEvent(new MouseEvent('click',{bubbles:true,cancelable:true,clientX:x,clientY:y,pageX:x,pageY:y,screenX:x,screenY:y,detail:det,button:0,pointerType:mouse?'mouse':'touch'}));
  if(ct._tag==='select'||(ct.closest&&ct.closest('select'))){__openSelect(ct._tag==='select'?ct:ct.closest('select'))}
  else if(ct._activate){/* click() default action e.g. checkbox */ }}
function __pCancel(id){const p=__ptr.get(id);if(!p)return;__ptr.delete(id);__touchList=__touchList.filter(q=>q!==p);__clearActive();if(p.cancelled||p.scrolling)return;const t=__ptrTarget(p)||p.target;t.dispatchEvent(__ptrEv('pointercancel',p));__pointerCapture.delete(p.pid);if(!p.mouse)p.target.dispatchEvent(__touchEv('touchcancel',p,[p]))}
function __hover(t){const s=new Set();let n=t;while(n&&n.nodeType===1){s.add(n);n=n.parentNode}let ch=false;for(const x of __hoverSet)if(!s.has(x)){ch=true;break}if(!ch)for(const x of s)if(!__hoverSet.has(x)){ch=true;break}if(ch){__hoverSet.clear();for(const x of s)__hoverSet.add(x);__restyleState()}}
function __wheel(x,y,dx,dy){const t=__hitTest(x,y);const ev=new WheelEvent('wheel',{bubbles:true,cancelable:true,clientX:x,clientY:y,deltaX:dx,deltaY:dy,deltaMode:0});t.dispatchEvent(ev);if(ev.defaultPrevented)return;const sc=__scrollableAt(t,dx,dy);if(sc)__scrollBy(sc,dx,dy)}
function __stepFling(){const f=__scrollFling;if(!f)return;if(!__scrollBy(f.el,f.vx,f.vy)){__scrollFling=null;return}f.vx*=0.95;f.vy*=0.95;if(Math.hypot(f.vx,f.vy)<0.3)__scrollFling=null}
/* keyboard */
function __keyTarget(){return document._focus||document.body||document}
function __key(type,key,code,rep,mods){const t=__keyTarget();const ev=new KeyboardEvent(type,Object.assign({bubbles:true,cancelable:true,key,code,repeat:!!rep},__mods(mods)));t.dispatchEvent(ev);
  if(type==='keydown'&&!ev.defaultPrevented){const f=document._focus;if(f&&(f._tag==='input'||f._tag==='textarea')&&!/^(range|checkbox|radio|button)$/.test(f.type)){if(key==='Backspace'){__setText(f,f.value.slice(0,-1))}else if(key==='Enter'){f.dispatchEvent(new Event('change',{bubbles:true}));if(f._tag==='input')__setFocus(null)}else if(key.length===1||[...key].length===1){__setText(f,f.value+key)}}
    else if(key==='Enter'||key===' '){if(f&&(f._tag==='button'))f.click()}}}
function __setText(f,v){if(f.maxLength>0&&[...v].length>f.maxLength)v=[...v].slice(0,f.maxLength).join('');if(f.value===v)return;f.value=v;f.dispatchEvent(new InputEvent('input',{bubbles:true,inputType:'insertText'}));__touchPaint()}
/* select popup (Android-like dialog) */
function __openSelect(sel){if(sel.disabled)return;__selPopup={sel,scroll:0};__touchPaint()}
function __selPopupGeom(){const s=__selPopup.sel;const n=s.options.length;const rowH=44;const w=Math.min(innerWidth*0.8,420);const h=Math.min(innerHeight*0.8,n*rowH+16);return{x:(innerWidth-w)/2,y:(innerHeight-h)/2,w,h,rowH,n}}
function __selPopupTap(x,y){const g=__selPopupGeom();const s=__selPopup.sel;if(x>=g.x&&x<=g.x+g.w&&y>=g.y+8&&y<=g.y+g.h-8){const i=Math.floor((y-g.y-8+__selPopup.scroll)/g.rowH);if(i>=0&&i<g.n&&!s.options[i].disabled){if(s.selectedIndex!==i){s.selectedIndex=i;s.dispatchEvent(new Event('input',{bubbles:true}));s.dispatchEvent(new Event('change',{bubbles:true}))}}}__selPopup=null;__touchPaint()}
function __paintSelPopup(c){if(!__selPopup)return;const g=__selPopupGeom();const s=__selPopup.sel;c.save();c.fillStyle='rgba(0,0,0,0.6)';c.fillRect(0,0,innerWidth,innerHeight);c.fillStyle='#2b2b2b';c.shadowColor='rgba(0,0,0,0.6)';c.shadowBlur=24*__dprUI;c.beginPath();c.roundRect(g.x,g.y,g.w,g.h,8);c.fill();c.shadowColor='transparent';c.shadowBlur=0;c.beginPath();c.rect(g.x,g.y+8,g.w,g.h-16);c.clip();c.font='16px sans-serif';c.textBaseline='middle';
  for(let i=0;i<g.n;i++){const y=g.y+8+i*g.rowH-__selPopup.scroll;const o=s.options[i];if(i===s.selectedIndex){c.fillStyle='rgba(255,255,255,0.08)';c.fillRect(g.x,y,g.w,g.rowH)}c.fillStyle=o.disabled?'#777':'#eee';c.fillText(o.textContent,g.x+20,y+g.rowH/2);c.strokeStyle=i===s.selectedIndex?'#80cbc4':'#888';c.lineWidth=2;c.beginPath();c.arc(g.x+g.w-24,y+g.rowH/2,8,0,Math.PI*2);c.stroke();if(i===s.selectedIndex){c.fillStyle='#80cbc4';c.beginPath();c.arc(g.x+g.w-24,y+g.rowH/2,4,0,Math.PI*2);c.fill()}}c.restore()}
/* entry point from the host: JSON array of events */
function __input(json){let evs;try{evs=JSON.parse(json)}catch(e){return}for(const e of evs){try{switch(e[0]){
  case'pd':__pDown(e[1],e[2],e[3],!!e[4],e[5]);break;
  case'pm':__pMove(e[1],e[2],e[3],!!e[4],e[5]);break;
  case'pu':__pUp(e[1],e[2],e[3],!!e[4],e[5]);break;
  case'pc':__pCancel(e[1]);break;
  case'wh':__wheel(e[1],e[2],e[3],e[4]);break;
  case'kd':__key('keydown',e[1],e[2],e[3],e[4]||{});break;
  case'ku':__key('keyup',e[1],e[2],0,e[4]||{});break;
  case'tx':{const f=document._focus;if(f&&(f._tag==='input'||f._tag==='textarea'))__setText(f,String(e[1]));break}
  case'te':{const f=document._focus;if(f){f.dispatchEvent(new KeyboardEvent('keydown',{bubbles:true,cancelable:true,key:'Enter',code:'Enter'}));f.dispatchEvent(new Event('change',{bubbles:true}));__setFocus(null)}break}
  case'tc':{if(document._focus)__setFocus(null);break}
  case'rs':__resize(e[1],e[2],e[3],e[4]||0,e[5]||0,e[6]||0,e[7]||0);break;
  case'vis':__setVisible(!!e[1]);break;
  }}catch(err){__reportError(err)}}}
function __resize(w,h,dpr,st,sr,sb,sl){const ch=w!==__vw||h!==__vh||dpr!==__dpr;__vw=w;__vh=h;__dpr=dpr;__dprUI=Math.min(3,dpr);__safe={t:st,r:sr,b:sb,l:sl};if(typeof __safeArea!=='undefined'){__safeArea['safe-area-inset-top']=st;__safeArea['safe-area-inset-right']=sr;__safeArea['safe-area-inset-bottom']=sb;__safeArea['safe-area-inset-left']=sl}if(typeof __mediaCache!=='undefined'&&__mediaCache.clear)__mediaCache.clear();__cssDirty=true;__touchDom();if(ch){window._fire2(new Event('resize'));window._fire2(new Event('orientationchange'))}}
function __setVisible(v){const nv=v?'visible':'hidden';if(document.visibilityState===nv)return;document.visibilityState=nv;document.dispatchEvent(new Event('visibilitychange'));if(!v)window._fire2(new Event('pagehide'));else window._fire2(new Event('pageshow'))}
function __back(){try{return !!(window.__gameBack&&window.__gameBack())}catch(e){__reportError(e);return false}}
