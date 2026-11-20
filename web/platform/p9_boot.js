/* WW Unity platform: document creation, page boot, per-frame driver. */
'use strict';
const document=new Document();
/* window as an EventTarget (bare calls like addEventListener('resize',...) must work) */
for(const k of['addEventListener','removeEventListener','dispatchEvent','_fire','_fire2'])globalThis[k]=EventTarget.prototype[k].bind(globalThis);
globalThis.Window=function Window(){};
/* script elements: <script src> loads a bundled file and evaluates it */
HTMLScriptElement.prototype._inserted=function(){if(this._ran||!this.isConnected)return;const src=this.getAttribute('src');if(!src){return}this._ran=true;
  setTimeout(()=>{let code=null;try{code=__H.readFile(src)}catch(e){code=null}if(code==null){this.dispatchEvent(new Event('error'));return}try{(0,eval)(code+'\n//# sourceURL='+src)}catch(e){__reportError(e);this.dispatchEvent(new Event('error'));return}this.dispatchEvent(new Event('load'))},0)};
Object.defineProperty(HTMLScriptElement.prototype,'src',{get(){return this.getAttribute('src')||''},set(v){this.setAttribute('src',v);this._inserted()},configurable:true});
let __booted=false,__frameNo=0;
function __boot(html,href,isTest){if(href)__locHref=href;__isTest=!!isTest;
  const t0=performance.now();
  const frag=__parseHTML(String(html));
  for(const n of frag)document.appendChild(n);
  let htmlEl=document.documentElement;if(!htmlEl){htmlEl=document.createElement('html');document.appendChild(htmlEl)}
  let head=htmlEl.childNodes.find(n=>n._tag==='head'),body=htmlEl.childNodes.find(n=>n._tag==='body');
  if(!head){head=document.createElement('head');htmlEl.insertBefore(head,htmlEl.firstChild)}if(!body){body=document.createElement('body');htmlEl.appendChild(body)}
  document._head=head;document._body=body;
  /* inline scripts in the markup are not executed (game code is loaded separately) */
  __walk(document,e=>{if(e._tag==='script')e._ran=true});
  __gameCanvasEl=document.getElementById('cv');
  document.readyState='interactive';
  __H.log(0,'WW_BOOT dom parsed in '+(performance.now()-t0).toFixed(1)+'ms');
}
/* the host evaluates game.js as a classic script between __boot and __bootDone */
function __bootDone(){
  document.dispatchEvent(new Event('DOMContentLoaded',{bubbles:true}));
  document.readyState='complete';
  setTimeout(()=>{window._fire2(new Event('load'));window._fire2(new Event('pageshow'))},0);
  __booted=true}
/* one host frame: timers, rAF, audio poll, UI render, flush. Returns compositor info string. */
let __frameInfo='';
const __prof={timers:0,raf:0,ui:0,flush:0,n:0};
function __frame(){__frameNo++;__nowMs=performance.now();const P=__prof;let t=performance.now(),t2;
  try{__runTimers()}catch(e){__reportError(e)}
  __stepFling();
  t2=performance.now();P.timers=t2-t;t=t2;
  try{__runRaf(performance.now())}catch(e){__reportError(e)}
  t2=performance.now();P.raf=t2-t;t=t2;
  try{__audioPoll()}catch(e){__reportError(e)}
  try{__wsPoll()}catch(e){__reportError(e)}
  let uiChanged=false;
  try{uiChanged=__renderUI(false);if(__selPopup){__paintSelPopup(__uiCtx);uiChanged=true}}catch(e){__reportError(e)}
  t2=performance.now();P.ui=t2-t;t=t2;
  __flushCanvas();__aflush();
  P.flush=performance.now()-t;P.n++;
  const g=__gameRect,gc=__gameCanvasEl;
  /* game canvas id, rect (css px), ui canvas id, ui changed flag, cursor/keyboard state */
  return(gc?gc._cid:0)+','+(g?g[0]:0)+','+(g?g[1]:0)+','+(g?g[2]:0)+','+(g?g[3]:0)+','+(__uiCanvas?__uiCanvas._cid:0)+','+(uiChanged?1:0)+','+(gc&&gc._cs&&gc._cs.display!=='none'&&g?1:0)}
/* automation: evaluate an expression and return JSON (used by the test runner) */
function __evalJSON(src){try{let r=(0,eval)(src);if(r&&typeof r.then==='function'){return JSON.stringify({pending:true})}return JSON.stringify({ok:true,v:r===undefined?null:r},(k,v)=>typeof v==='function'?undefined:(v instanceof Element?('<'+v._tag+(v.id?'#'+v.id:'')+'>'):v))}catch(e){return JSON.stringify({ok:false,err:String(e&&e.stack||e)})}}
/* exports: web API names become global properties (like in a browser, so game top-level declarations may shadow them) */
(function(){const ex={AnalyserNode,AudioBuffer,AudioBufferSourceNode,AudioContext,AudioNode,AudioParam,BaseAudioContext,BiquadFilterNode,Blob,CSSStyleDeclaration,CanvasGradient,CanvasPattern,CanvasRenderingContext2D,CharacterData,CloseEvent,Comment,ConvolverNode,CustomEvent,DOMException,DOMMatrix,DOMRect,DOMTokenList,DelayNode,Document,DocumentFragment,DynamicsCompressorNode,Element,ErrorEvent,Event,EventTarget,FocusEvent,GainNode,HTMLAudioElement,HTMLButtonElement,HTMLCanvasElement,HTMLElement,HTMLImageElement,HTMLInputElement,HTMLMediaElement,HTMLOptionElement,HTMLScriptElement,HTMLSelectElement,HTMLStyleElement,HTMLTextAreaElement,ImageData,InputEvent,KeyboardEvent,MediaElementAudioSourceNode,MessageEvent,MouseEvent,Node,OscillatorNode,Path2D,PointerEvent,SVGElement,StereoPannerNode,Storage,Text,TextDecoder,TextEncoder,TextMetrics,Touch,TouchEvent,TouchList,UIEvent,URLSearchParams,WaveShaperNode,WebSocket,WheelEvent,getComputedStyle,document,
  Image:HTMLImageElement,HTMLDivElement:HTMLElement,HTMLSpanElement:HTMLElement,HTMLDocument:Document,SVGSVGElement:SVGElement,
  __wwi:function(n){return eval(n)},__prof,__boot,__bootDone,__frame,__input,__back,__evalJSON,__resize,__setVisible};
  for(const k in ex)Object.defineProperty(globalThis,k,{value:ex[k],writable:true,configurable:true,enumerable:false})})();
