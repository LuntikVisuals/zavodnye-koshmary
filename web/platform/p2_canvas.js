/* WW Unity platform: HTML canvas 2D API implemented as a command stream executed natively (Skia in Unity). */
'use strict';
const __CMD={SEL:1,RESIZE:2,FREE:3,SAVE:10,RESTORE:11,MATRIX:12,FILLC:13,FILLG:14,FILLP:15,STROKEC:16,STROKEG:17,STROKEP:18,LW:19,CAP:20,JOIN:21,MITER:22,ALPHA:23,COMP:24,SHADOW:25,FONT:26,ALIGN:27,BASE:28,DASH:29,FILTER:30,SMOOTH:31,
 BEGIN:40,MOVE:41,LINE:42,QUAD:43,BEZ:44,ARC:45,ARCTO:46,ELL:47,RECT:48,CLOSE:49,RRECT:50,FILL:51,STROKE:52,CLIP:53,FILLRECT:54,STROKERECT:55,CLEARRECT:56,FILLTEXT:57,STROKETEXT:58,DRAWIMG:59,GRAD:60,PAT:61,PSAVE:62,PRESTORE:63,SVGPATH:64,DIRECT:65,LAYER:66,LSPACE:67};
let __cb=new Float64Array(1<<16),__cn=0,__cs=[],__csMap=new Map(),__curSel=-1;
function __grow(n){if(__cn+n>__cb.length){const nb=new Float64Array(Math.max(__cb.length*2,__cn+n+1024));nb.set(__cb.subarray(0,__cn));__cb=nb}}
function __str(s){s=String(s);let i=__csMap.get(s);if(i===undefined){i=__cs.length;__cs.push(s);__csMap.set(s,i)}return i}
function __op1(o){__grow(1);__cb[__cn++]=o}
function __flushCanvas(){
  if(__cn===0)return;
  const buf=__cb.buffer.slice(0,__cn*8);const strs=__cs.join('\u0000');
  __cn=0;__cs=[];__csMap=new Map();__curSel=-1;
  __H.exec(buf,strs);
}
let __canvasIdSeq=1;
const __canvasFree=(typeof FinalizationRegistry!=='undefined')?new FinalizationRegistry(id=>{__grow(2);__cb[__cn++]=__CMD.FREE;__cb[__cn++]=id;if(__curSel===id)__curSel=-1}):null;
const __CAPS={butt:0,round:1,square:2},__JOINS={miter:0,round:1,bevel:2};
const __COMPS=['source-over','source-in','source-out','source-atop','destination-over','destination-in','destination-out','destination-atop','lighter','copy','xor','multiply','screen','overlay','darken','lighten','color-dodge','color-burn','hard-light','soft-light','difference','exclusion','hue','saturation','color','luminosity'];
const __ALIGNS={start:0,end:1,left:2,right:3,center:4},__BASES={alphabetic:0,top:1,hanging:2,middle:3,ideographic:4,bottom:5};
let __gradSeq=1;
class CanvasGradient{
  constructor(type,args){this._id=__gradSeq++;this._type=type;this._args=args;this._stops=[];this._dirty=true}
  addColorStop(off,col){off=+off;if(!(off>=0&&off<=1)){throw new DOMException('offset out of range','IndexSizeError')}const c=__parseColor(col);if(!c)throw new DOMException('bad color','SyntaxError');this._stops.push([off,c]);this._dirty=true}
  _emit(){if(!this._dirty)return;this._dirty=false;const st=this._stops.slice().sort((a,b)=>a[0]-b[0]);/* stable sort keeps insertion order for equal offsets */
    const a=this._args;__grow(10+st.length*5);__cb[__cn++]=__CMD.GRAD;__cb[__cn++]=this._id;__cb[__cn++]=this._type;for(let i=0;i<6;i++)__cb[__cn++]=a[i]||0;__cb[__cn++]=st.length;for(const s of st){__cb[__cn++]=s[0];__cb[__cn++]=s[1][0];__cb[__cn++]=s[1][1];__cb[__cn++]=s[1][2];__cb[__cn++]=s[1][3]}}
}
let __patSeq=1;
class CanvasPattern{constructor(src,rep){this._id=__patSeq++;this._src=src;this._rep={'repeat':0,'repeat-x':1,'repeat-y':2,'no-repeat':3}[rep||'repeat']||0;this._sent=false}
  _emit(){if(this._sent)return;this._sent=true;__grow(4);__cb[__cn++]=__CMD.PAT;__cb[__cn++]=this._id;__cb[__cn++]=this._src._cid;__cb[__cn++]=this._rep}
  setTransform(){}}
class TextMetrics{constructor(w,a,d,l,r,fa,fd){this.width=w;this.actualBoundingBoxAscent=a;this.actualBoundingBoxDescent=d;this.actualBoundingBoxLeft=l;this.actualBoundingBoxRight=r;this.fontBoundingBoxAscent=fa;this.fontBoundingBoxDescent=fd}}
const __measureCache=new Map();
function __measure(font,text){const k=font+'\u0001'+text;let m=__measureCache.get(k);if(m)return m;
  const r=__H.measure(font,text).split(',').map(Number);m=new TextMetrics(r[0],r[1],r[2],r[3],r[4],r[5],r[6]);if(__measureCache.size>20000)__measureCache.clear();__measureCache.set(k,m);return m}
class ImageData{constructor(a,b,c){if(a instanceof Uint8ClampedArray){this.data=a;this.width=b;this.height=c!==undefined?c:a.length/4/b}else{this.width=a|0;this.height=b|0;this.data=new Uint8ClampedArray(this.width*this.height*4)}this.colorSpace='srgb'}}
/* ---- Path2D: recorded ops replayed into the native current path ---- */
class Path2D{
  constructor(p){this._ops=[];if(p instanceof Path2D)this._ops=p._ops.slice();else if(typeof p==='string')this._ops.push([__CMD.SVGPATH,p])}
  addPath(p,m){if(p&&p._ops){if(m)this._ops.push(['M',m]);this._ops.push(...p._ops);if(m)this._ops.push(['M',null])}}
  moveTo(x,y){this._ops.push([__CMD.MOVE,+x,+y])}lineTo(x,y){this._ops.push([__CMD.LINE,+x,+y])}
  quadraticCurveTo(a,b,c,d){this._ops.push([__CMD.QUAD,+a,+b,+c,+d])}bezierCurveTo(a,b,c,d,e,f){this._ops.push([__CMD.BEZ,+a,+b,+c,+d,+e,+f])}
  arc(x,y,r,s,e,ccw){if(r<0)throw new DOMException('negative radius','IndexSizeError');this._ops.push([__CMD.ARC,+x,+y,+r,+s,+e,ccw?1:0])}
  arcTo(a,b,c,d,r){if(r<0)throw new DOMException('negative radius','IndexSizeError');this._ops.push([__CMD.ARCTO,+a,+b,+c,+d,+r])}
  ellipse(x,y,rx,ry,rot,s,e,ccw){if(rx<0||ry<0)throw new DOMException('negative radius','IndexSizeError');this._ops.push([__CMD.ELL,+x,+y,+rx,+ry,+rot,+s,+e,ccw?1:0])}
  rect(x,y,w,h){this._ops.push([__CMD.RECT,+x,+y,+w,+h])}
  roundRect(x,y,w,h,r){this._ops.push(['RR',x,y,w,h,r])}
  closePath(){this._ops.push([__CMD.CLOSE])}
}
function __finite(){for(let i=0;i<arguments.length;i++){const v=arguments[i];if(!(v===v)||v===Infinity||v===-Infinity)return false}return true}
function __rrRadii(r){if(r===undefined)r=0;const arr=Array.isArray(r)?r:[r];const v=arr.map(x=>typeof x==='object'&&x?[+x.x||0,+x.y||0]:[+x,+x]);
  if(v.length<1||v.length>4)throw new RangeError('roundRect radii');for(const q of v){if(q[0]<0||q[1]<0)throw new RangeError('negative radius')}
  let tl,tr,br,bl;if(v.length===1){tl=tr=br=bl=v[0]}else if(v.length===2){tl=br=v[0];tr=bl=v[1]}else if(v.length===3){tl=v[0];tr=bl=v[1];br=v[2]}else{[tl,tr,br,bl]=v}
  return[tl,tr,br,bl]}
class CanvasRenderingContext2D{
  constructor(canvas){this.canvas=canvas;this._reset()}
  _reset(){this._s={m:[1,0,0,1,0,0],fs:'#000000',ss:'#000000',lw:1,cap:'butt',join:'miter',ml:10,ga:1,gco:'source-over',sb:0,sc:'rgba(0, 0, 0, 0)',sox:0,soy:0,font:'10px sans-serif',ta:'start',tb:'alphabetic',dash:[],ldo:0,filter:'none',ise:true,isq:'low',dir:'ltr',clips:[],ls:0};this._stack=[];this._sentM=null}
  _sel(){const id=this.canvas._cid;if(__curSel!==id){__grow(2);__cb[__cn++]=__CMD.SEL;__cb[__cn++]=id;__curSel=id;this._sentM=null}this.canvas._touched=true;if(this.canvas._onDraw)this.canvas._onDraw()}
  _mat(){const m=this._s.m,sm=this._sentM;if(sm&&sm[0]===m[0]&&sm[1]===m[1]&&sm[2]===m[2]&&sm[3]===m[3]&&sm[4]===m[4]&&sm[5]===m[5])return;__grow(7);__cb[__cn++]=__CMD.MATRIX;for(let i=0;i<6;i++)__cb[__cn++]=m[i];this._sentM=m.slice();/* other contexts may select later; sentM invalidated on reselect */}
  _o(op,n){this._sel();__grow(n+1);__cb[__cn++]=op}
  /* --- state --- */
  save(){this._stack.push(Object.assign({},this._s,{m:this._s.m.slice(),dash:this._s.dash.slice(),clips:this._s.clips.slice()}));this._o(__CMD.SAVE,0)}
  restore(){if(!this._stack.length)return;this._s=this._stack.pop();this._o(__CMD.RESTORE,0);/* C# restores the matrix it had at save time, which may differ from the JS one if it was never sent */this._sentM=null}
  _layer(alpha,filter){/* saveLayer used by the DOM painter (opacity/filter groups) */this._stack.push(Object.assign({},this._s,{m:this._s.m.slice(),dash:this._s.dash.slice(),clips:this._s.clips.slice()}));this._o(__CMD.LAYER,2);__cb[__cn++]=alpha;__cb[__cn++]=__str(filter||'none')}
  _letterSpacing(px){if(this._s.ls===px)return;this._s.ls=px;this._o(__CMD.LSPACE,1);__cb[__cn++]=px}
  get letterSpacing(){return this._s.ls+'px'}set letterSpacing(v){const n=parseFloat(v);if(isFinite(n))this._letterSpacing(n)}
  reset(){this._reset();this.canvas._resize()}
  /* --- transforms --- */
  _setM(a,b,c,d,e,f){if(!__finite(a,b,c,d,e,f))return;this._s.m=[a,b,c,d,e,f]}
  transform(a,b,c,d,e,f){if(!__finite(a,b,c,d,e,f))return;const m=this._s.m;this._s.m=[m[0]*a+m[2]*b,m[1]*a+m[3]*b,m[0]*c+m[2]*d,m[1]*c+m[3]*d,m[0]*e+m[2]*f+m[4],m[1]*e+m[3]*f+m[5]]}
  translate(x,y){if(!__finite(x,y))return;const m=this._s.m;this._s.m=[m[0],m[1],m[2],m[3],m[0]*x+m[2]*y+m[4],m[1]*x+m[3]*y+m[5]]}
  scale(x,y){if(!__finite(x,y))return;const m=this._s.m;this._s.m=[m[0]*x,m[1]*x,m[2]*y,m[3]*y,m[4],m[5]]}
  rotate(a){if(!__finite(a))return;const c=Math.cos(a),s=Math.sin(a);this.transform(c,s,-s,c,0,0)}
  setTransform(a,b,c,d,e,f){if(typeof a==='object'&&a){const m=a;this._setM(m.a!==undefined?m.a:m.m11!==undefined?m.m11:1,m.b||m.m12||0,m.c||m.m21||0,m.d!==undefined?m.d:m.m22!==undefined?m.m22:1,m.e||m.m41||0,m.f||m.m42||0)}else if(a===undefined){this._s.m=[1,0,0,1,0,0]}else this._setM(+a,+b,+c,+d,+e,+f)}
  resetTransform(){this._s.m=[1,0,0,1,0,0]}
  getTransform(){const m=this._s.m;return new DOMMatrix([m[0],m[1],m[2],m[3],m[4],m[5]])}
  /* --- styles --- */
  get fillStyle(){return this._s.fs}
  set fillStyle(v){this._style(v,true)}
  get strokeStyle(){return this._s.ss}
  set strokeStyle(v){this._style(v,false)}
  _style(v,fill){
    if(v instanceof CanvasGradient){this._sel();v._emit();__grow(2);__cb[__cn++]=fill?__CMD.FILLG:__CMD.STROKEG;__cb[__cn++]=v._id}
    else if(v instanceof CanvasPattern){this._sel();v._emit();__grow(2);__cb[__cn++]=fill?__CMD.FILLP:__CMD.STROKEP;__cb[__cn++]=v._id}
    else{const c=__parseColor(v);if(!c)return;this._o(fill?__CMD.FILLC:__CMD.STROKEC,4);__cb[__cn++]=c[0];__cb[__cn++]=c[1];__cb[__cn++]=c[2];__cb[__cn++]=c[3];v=__colorToString(c)}
    if(fill)this._s.fs=v;else this._s.ss=v}
  get lineWidth(){return this._s.lw}set lineWidth(v){v=+v;if(!(v>0)||v===Infinity)return;this._s.lw=v;this._o(__CMD.LW,1);__cb[__cn++]=v}
  get lineCap(){return this._s.cap}set lineCap(v){if(!(v in __CAPS))return;this._s.cap=v;this._o(__CMD.CAP,1);__cb[__cn++]=__CAPS[v]}
  get lineJoin(){return this._s.join}set lineJoin(v){if(!(v in __JOINS))return;this._s.join=v;this._o(__CMD.JOIN,1);__cb[__cn++]=__JOINS[v]}
  get miterLimit(){return this._s.ml}set miterLimit(v){v=+v;if(!(v>0)||v===Infinity)return;this._s.ml=v;this._o(__CMD.MITER,1);__cb[__cn++]=v}
  get globalAlpha(){return this._s.ga}set globalAlpha(v){v=+v;if(!(v>=0&&v<=1))return;this._s.ga=v;this._o(__CMD.ALPHA,1);__cb[__cn++]=v}
  get globalCompositeOperation(){return this._s.gco}set globalCompositeOperation(v){const i=__COMPS.indexOf(v);if(i<0)return;this._s.gco=v;this._o(__CMD.COMP,1);__cb[__cn++]=i}
  _shadow(){const s=this._s;const c=__parseColor(s.sc)||[0,0,0,0];this._o(__CMD.SHADOW,7);__cb[__cn++]=s.sb;__cb[__cn++]=c[0];__cb[__cn++]=c[1];__cb[__cn++]=c[2];__cb[__cn++]=c[3];__cb[__cn++]=s.sox;__cb[__cn++]=s.soy}
  get shadowBlur(){return this._s.sb}set shadowBlur(v){v=+v;if(!(v>=0)||v===Infinity)return;this._s.sb=v;this._shadow()}
  get shadowColor(){return this._s.sc}set shadowColor(v){const c=__parseColor(v);if(!c)return;this._s.sc=__colorToString(c);this._shadow()}
  get shadowOffsetX(){return this._s.sox}set shadowOffsetX(v){v=+v;if(!__finite(v))return;this._s.sox=v;this._shadow()}
  get shadowOffsetY(){return this._s.soy}set shadowOffsetY(v){v=+v;if(!__finite(v))return;this._s.soy=v;this._shadow()}
  get font(){return this._s.font}set font(v){v=String(v);if(!__fontValid(v))return;this._s.font=__fontNorm(v);this._o(__CMD.FONT,1);__cb[__cn++]=__str(this._s.font)}
  get textAlign(){return this._s.ta}set textAlign(v){if(!(v in __ALIGNS))return;this._s.ta=v;this._o(__CMD.ALIGN,1);__cb[__cn++]=__ALIGNS[v]}
  get textBaseline(){return this._s.tb}set textBaseline(v){if(!(v in __BASES))return;this._s.tb=v;this._o(__CMD.BASE,1);__cb[__cn++]=__BASES[v]}
  get direction(){return this._s.dir}set direction(v){this._s.dir=v}
  get filter(){return this._s.filter}set filter(v){v=String(v);this._s.filter=v;this._o(__CMD.FILTER,1);__cb[__cn++]=__str(v)}
  get imageSmoothingEnabled(){return this._s.ise}set imageSmoothingEnabled(v){this._s.ise=!!v;this._o(__CMD.SMOOTH,1);__cb[__cn++]=v?1:0}
  get imageSmoothingQuality(){return this._s.isq}set imageSmoothingQuality(v){this._s.isq=v}
  get lineDashOffset(){return this._s.ldo}set lineDashOffset(v){v=+v;if(!__finite(v))return;this._s.ldo=v;this._dash()}
  setLineDash(a){if(!Array.isArray(a))return;for(const x of a){if(!(x>=0)||x===Infinity)return}let d=a.map(Number);if(d.length%2)d=d.concat(d);this._s.dash=d;this._dash()}
  getLineDash(){return this._s.dash.slice()}
  _dash(){const d=this._s.dash;this._o(__CMD.DASH,d.length+2);__cb[__cn++]=d.length;for(const x of d)__cb[__cn++]=x;__cb[__cn++]=this._s.ldo}
  createLinearGradient(x0,y0,x1,y1){if(!__finite(x0,y0,x1,y1))throw new TypeError('non-finite');return new CanvasGradient(0,[x0,y0,0,x1,y1,0])}
  createRadialGradient(x0,y0,r0,x1,y1,r1){if(!__finite(x0,y0,r0,x1,y1,r1))throw new TypeError('non-finite');if(r0<0||r1<0)throw new DOMException('negative radius','IndexSizeError');return new CanvasGradient(1,[x0,y0,r0,x1,y1,r1])}
  createConicGradient(a,x,y){return new CanvasGradient(2,[x,y,a,0,0,0])}
  createPattern(src,rep){if(!src||!src._cid)return null;return new CanvasPattern(src,rep)}
  /* --- paths --- */
  beginPath(){this._o(__CMD.BEGIN,0)}
  closePath(){this._o(__CMD.CLOSE,0)}
  moveTo(x,y){if(!__finite(x,y))return;this._p2(__CMD.MOVE,x,y)}
  lineTo(x,y){if(!__finite(x,y))return;this._p2(__CMD.LINE,x,y)}
  _p2(op,x,y){this._sel();this._mat();__grow(3);__cb[__cn++]=op;__cb[__cn++]=x;__cb[__cn++]=y}
  quadraticCurveTo(a,b,c,d){if(!__finite(a,b,c,d))return;this._sel();this._mat();__grow(5);__cb[__cn++]=__CMD.QUAD;__cb[__cn++]=a;__cb[__cn++]=b;__cb[__cn++]=c;__cb[__cn++]=d}
  bezierCurveTo(a,b,c,d,e,f){if(!__finite(a,b,c,d,e,f))return;this._sel();this._mat();__grow(7);__cb[__cn++]=__CMD.BEZ;__cb[__cn++]=a;__cb[__cn++]=b;__cb[__cn++]=c;__cb[__cn++]=d;__cb[__cn++]=e;__cb[__cn++]=f}
  arc(x,y,r,s,e,ccw){if(!__finite(x,y,r,s,e))return;if(r<0)throw new DOMException("The radius provided ("+r+") is negative.",'IndexSizeError');this._sel();this._mat();__grow(7);__cb[__cn++]=__CMD.ARC;__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=r;__cb[__cn++]=s;__cb[__cn++]=e;__cb[__cn++]=ccw?1:0}
  arcTo(a,b,c,d,r){if(!__finite(a,b,c,d,r))return;if(r<0)throw new DOMException("The radius provided ("+r+") is negative.",'IndexSizeError');this._sel();this._mat();__grow(6);__cb[__cn++]=__CMD.ARCTO;__cb[__cn++]=a;__cb[__cn++]=b;__cb[__cn++]=c;__cb[__cn++]=d;__cb[__cn++]=r}
  ellipse(x,y,rx,ry,rot,s,e,ccw){if(!__finite(x,y,rx,ry,rot,s,e))return;if(rx<0||ry<0)throw new DOMException("The radius provided is negative.",'IndexSizeError');this._sel();this._mat();__grow(9);__cb[__cn++]=__CMD.ELL;__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=rx;__cb[__cn++]=ry;__cb[__cn++]=rot;__cb[__cn++]=s;__cb[__cn++]=e;__cb[__cn++]=ccw?1:0}
  rect(x,y,w,h){if(!__finite(x,y,w,h))return;this._sel();this._mat();__grow(5);__cb[__cn++]=__CMD.RECT;__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=w;__cb[__cn++]=h}
  roundRect(x,y,w,h,r){if(!__finite(x,y,w,h))return;const R=__rrRadii(r);this._sel();this._mat();__grow(14);__cb[__cn++]=__CMD.RRECT;__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=w;__cb[__cn++]=h;for(const q of R){__cb[__cn++]=q[0];__cb[__cn++]=q[1]}}
  _replay(p){this._mat();const saveM=this._s.m.slice();for(const o of p._ops){const op=o[0];
      if(op==='M'){if(o[1]){const m=o[1];this.transform(m.a,m.b,m.c,m.d,m.e,m.f)}else this._s.m=saveM.slice();this._mat();continue}
      if(op==='RR'){this.roundRect(o[1],o[2],o[3],o[4],o[5]);continue}
      if(op===__CMD.SVGPATH){__grow(2);__cb[__cn++]=op;__cb[__cn++]=__str(o[1]);continue}
      if(op===__CMD.ARC||op===__CMD.ELL||op===__CMD.ARCTO||op===__CMD.QUAD||op===__CMD.BEZ||op===__CMD.MOVE||op===__CMD.LINE||op===__CMD.RECT){let ok=true;for(let i=1;i<o.length;i++){const v=o[i];if(!(v===v)||v===Infinity||v===-Infinity){ok=false;break}}if(!ok)continue}
      __grow(o.length);for(let i=0;i<o.length;i++)__cb[__cn++]=o[i]}
    this._s.m=saveM}
  _withPath(p,fn){this._o(__CMD.PSAVE,0);this._o(__CMD.BEGIN,0);this._replay(p);fn();this._o(__CMD.PRESTORE,0)}
  _rule(r){return r==='evenodd'?1:0}
  fill(a,b){if(a instanceof Path2D){this._withPath(a,()=>this._fill(this._rule(b)))}else this._fill(this._rule(a))}
  _fill(rule){this._sel();this._mat();__grow(2);__cb[__cn++]=__CMD.FILL;__cb[__cn++]=rule}
  stroke(p){if(p instanceof Path2D){this._withPath(p,()=>this._stroke())}else this._stroke()}
  _stroke(){this._sel();this._mat();__grow(1);__cb[__cn++]=__CMD.STROKE}
  clip(a,b){if(a instanceof Path2D){this._o(__CMD.PSAVE,0);this._o(__CMD.BEGIN,0);this._replay(a);this._clip(this._rule(b));this._o(__CMD.PRESTORE,0)}else this._clip(this._rule(a))}
  _clip(rule){this._sel();this._mat();__grow(2);__cb[__cn++]=__CMD.CLIP;__cb[__cn++]=rule}
  isPointInPath(){return false}isPointInStroke(){return false}
  fillRect(x,y,w,h){if(!__finite(x,y,w,h))return;this._r(__CMD.FILLRECT,x,y,w,h)}
  strokeRect(x,y,w,h){if(!__finite(x,y,w,h))return;this._r(__CMD.STROKERECT,x,y,w,h)}
  clearRect(x,y,w,h){if(!__finite(x,y,w,h))return;this._r(__CMD.CLEARRECT,x,y,w,h)}
  _r(op,x,y,w,h){this._sel();this._mat();__grow(5);__cb[__cn++]=op;__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=w;__cb[__cn++]=h}
  /* --- text --- */
  fillText(t,x,y,mw){this._text(__CMD.FILLTEXT,t,x,y,mw)}
  strokeText(t,x,y,mw){this._text(__CMD.STROKETEXT,t,x,y,mw)}
  _text(op,t,x,y,mw){if(!__finite(x,y))return;if(mw!==undefined&&(!__finite(mw)||mw<=0))return;t=String(t).replace(/[\t\n\f\r]/g,' ');this._sel();this._mat();__grow(5);__cb[__cn++]=op;__cb[__cn++]=__str(t);__cb[__cn++]=x;__cb[__cn++]=y;__cb[__cn++]=mw===undefined?-1:mw}
  measureText(t){return __measure(this._s.font,String(t).replace(/[\t\n\f\r]/g,' '))}
  /* --- images --- */
  drawImage(img,a,b,c,d,e,f,g,h){
    if(!img)throw new TypeError("Failed to execute 'drawImage': parameter 1 is not of type 'CanvasImageSource'.");
    const src=img._cid?img:(img._canvas||null);if(!src)return;
    const iw=src.width,ih=src.height;if(!iw||!ih)return;
    let sx=0,sy=0,sw=iw,sh=ih,dx,dy,dw,dh;
    if(c===undefined){dx=a;dy=b;dw=iw;dh=ih}else if(e===undefined){dx=a;dy=b;dw=c;dh=d}else{sx=a;sy=b;sw=c;sh=d;dx=e;dy=f;dw=g;dh=h}
    if(!__finite(sx,sy,sw,sh,dx,dy,dw,dh))return;if(sw===0||sh===0||dw===0||dh===0)return;
    if(src===this.canvas){/* drawing a canvas onto itself: native handles via snapshot */}
    src._flushPending&&src._flushPending();
    this._sel();this._mat();__grow(10);__cb[__cn++]=__CMD.DRAWIMG;__cb[__cn++]=src._cid;__cb[__cn++]=sx;__cb[__cn++]=sy;__cb[__cn++]=sw;__cb[__cn++]=sh;__cb[__cn++]=dx;__cb[__cn++]=dy;__cb[__cn++]=dw;__cb[__cn++]=dh}
  createImageData(w,h){if(w instanceof ImageData)return new ImageData(w.width,w.height);return new ImageData(Math.abs(w|0),Math.abs(h|0))}
  getImageData(x,y,w,h){this._sel();__flushCanvas();const ab=__H.getImageData(this.canvas._cid,x|0,y|0,w|0,h|0);return new ImageData(new Uint8ClampedArray(ab),w|0,h|0)}
  putImageData(id,x,y){this._sel();__flushCanvas();__H.putImageData(this.canvas._cid,x|0,y|0,id.width,id.height,id.data.buffer.byteLength===id.data.length?id.data.buffer:id.data.slice().buffer)}
  getContextAttributes(){return{alpha:this.canvas._alpha!==false,desynchronized:false,colorSpace:'srgb',willReadFrequently:false}}
}
class DOMMatrix{constructor(a){a=a||[1,0,0,1,0,0];this.a=a[0];this.b=a[1];this.c=a[2];this.d=a[3];this.e=a[4];this.f=a[5];this.m11=this.a;this.m12=this.b;this.m21=this.c;this.m22=this.d;this.m41=this.e;this.m42=this.f;this.is2D=true}
  get isIdentity(){return this.a===1&&this.b===0&&this.c===0&&this.d===1&&this.e===0&&this.f===0}
  inverse(){const{a,b,c,d,e,f}=this;const det=a*d-b*c;if(!det)return new DOMMatrix([NaN,NaN,NaN,NaN,NaN,NaN]);return new DOMMatrix([d/det,-b/det,-c/det,a/det,(c*f-d*e)/det,(b*e-a*f)/det])}
  transformPoint(p){return{x:this.a*p.x+this.c*p.y+this.e,y:this.b*p.x+this.d*p.y+this.f,z:0,w:1}}}
/* font shorthand validation/normalization (subset of CSS font grammar used by canvas) */
function __fontValid(v){return /(\d*\.?\d+)(px|pt|em|rem|%)/.test(v)}
function __fontNorm(v){return v.trim().replace(/\s+/g,' ')}
/* backing store for HTMLCanvasElement */
function __canvasInit(el){el._cid=__canvasIdSeq++;el._w=300;el._h=150;el._ctx=null;el._touched=false;el._alpha=true;if(__canvasFree)__canvasFree.register(el,el._cid);el._resize()}
