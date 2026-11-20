/* WW Unity platform: browser-like global environment on top of the host (__H). Loaded first (after __H is defined). */
'use strict';
const __H=globalThis.__WWHost; /* native host bridge */
const window=globalThis;globalThis.window=globalThis;globalThis.self=globalThis;globalThis.top=globalThis;globalThis.parent=globalThis;globalThis.globalThis=globalThis;
let __vw=1280,__vh=720,__dpr=1,__safe={t:0,r:0,b:0,l:0};
Object.defineProperty(globalThis,'innerWidth',{get(){return __vw},configurable:true});
Object.defineProperty(globalThis,'innerHeight',{get(){return __vh},configurable:true});
Object.defineProperty(globalThis,'outerWidth',{get(){return __vw},configurable:true});
Object.defineProperty(globalThis,'outerHeight',{get(){return __vh},configurable:true});
Object.defineProperty(globalThis,'devicePixelRatio',{get(){return __dpr},configurable:true});
globalThis.scrollX=0;globalThis.scrollY=0;globalThis.pageXOffset=0;globalThis.pageYOffset=0;globalThis.scrollTo=function(){};globalThis.scrollBy=function(){};
/* ---- console ---- */
(function(){const fmt=a=>a.map(x=>{if(typeof x==='string')return x;if(x instanceof Error)return(x.stack||String(x));try{return JSON.stringify(x)}catch(e){return String(x)}}).join(' ');
  globalThis.console={log:(...a)=>__H.log(0,fmt(a)),info:(...a)=>__H.log(0,fmt(a)),debug:()=>{},warn:(...a)=>__H.log(1,fmt(a)),error:(...a)=>__H.log(2,fmt(a)),trace:()=>{},assert:(c,...a)=>{if(!c)__H.log(2,'Assertion failed '+fmt(a))},time:()=>{},timeEnd:()=>{},group:()=>{},groupEnd:()=>{},table:(...a)=>__H.log(0,fmt(a))}})();
/* ---- time ---- */
const __t0=__H.now();
globalThis.performance={now:()=>__H.now()-__t0,timeOrigin:Date.now(),mark(){},measure(){},getEntriesByName(){return[]},memory:{usedJSHeapSize:0}};
/* ---- timers (min-heap) ---- */
let __timerSeq=1;const __timers=new Map();let __theap=[];
function __hpush(t){__theap.push(t);let i=__theap.length-1;while(i>0){const p=(i-1)>>1;if(__tless(__theap[i],__theap[p])){[__theap[i],__theap[p]]=[__theap[p],__theap[i]];i=p}else break}}
function __tless(a,b){return a.due<b.due||(a.due===b.due&&a.seq<b.seq)}
function __hpop(){const h=__theap;const top=h[0];const last=h.pop();if(h.length){h[0]=last;let i=0;for(;;){const l=i*2+1,r=l+1;let m=i;if(l<h.length&&__tless(h[l],h[m]))m=l;if(r<h.length&&__tless(h[r],h[m]))m=r;if(m===i)break;[h[i],h[m]]=[h[m],h[i]];i=m}}return top}
function __addTimer(fn,ms,args,rep){if(typeof fn!=='function'){const src=String(fn);fn=()=>(0,eval)(src)}ms=Math.max(0,+ms||0);const id=__timerSeq++;const t={id,fn,args,rep:rep?Math.max(ms,1):0,due:performance.now()+ms,seq:id};__timers.set(id,t);__hpush(t);return id}
globalThis.setTimeout=(fn,ms,...a)=>__addTimer(fn,ms,a,false);
globalThis.setInterval=(fn,ms,...a)=>__addTimer(fn,ms,a,true);
globalThis.clearTimeout=globalThis.clearInterval=id=>{const t=__timers.get(id);if(t){t.dead=true;__timers.delete(id)}};
globalThis.queueMicrotask=fn=>Promise.resolve().then(fn);
globalThis.requestIdleCallback=fn=>setTimeout(()=>fn({didTimeout:false,timeRemaining:()=>10}),1);globalThis.cancelIdleCallback=clearTimeout;
function __runTimers(){const now=performance.now();let n=0;while(__theap.length&&__theap[0].due<=now&&n<5000){const t=__hpop();if(t.dead)continue;n++;if(t.rep){t.due=Math.max(t.due+t.rep,now);t.seq=__timerSeq++;__hpush(t)}else __timers.delete(t.id);try{t.fn.apply(globalThis,t.args)}catch(e){__reportError(e)}}}
let __rafSeq=1;let __rafs=new Map();
globalThis.requestAnimationFrame=fn=>{const id=__rafSeq++;__rafs.set(id,fn);return id};
globalThis.cancelAnimationFrame=id=>{__rafs.delete(id)};
function __runRaf(ts){if(!__rafs.size)return;const list=__rafs;__rafs=new Map();for(const fn of list.values()){try{fn(ts)}catch(e){__reportError(e)}}}
/* ---- base64 / text ---- */
const __B64='ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/';const __B64R=new Int16Array(256).fill(-1);for(let i=0;i<64;i++)__B64R[__B64.charCodeAt(i)]=i;__B64R[45]=62;__B64R[95]=63;
globalThis.atob=function(s){s=String(s).replace(/[\t\n\f\r ]+/g,'');if(s.length%4===0)s=s.replace(/==?$/,'');if(s.length%4===1||/[^A-Za-z0-9+/]/.test(s))throw new DOMException('Invalid character','InvalidCharacterError');const bytes=__b64bytes(s);let out='';const CH=8192;for(let i=0;i<bytes.length;i+=CH)out+=String.fromCharCode.apply(null,bytes.subarray(i,i+CH));return out};
function __b64bytes(s){s=s.replace(/[^A-Za-z0-9+/\-_]/g,'');const n=s.length;const out=new Uint8Array((n*3)>>2);let o=0,buf=0,bits=0;for(let i=0;i<n;i++){buf=(buf<<6)|__B64R[s.charCodeAt(i)];bits+=6;if(bits>=8){bits-=8;out[o++]=(buf>>bits)&255}}return o===out.length?out:out.subarray(0,o)}
globalThis.btoa=function(s){s=String(s);let out='';let i=0;for(;i+2<s.length;i+=3){const n=(s.charCodeAt(i)<<16)|(s.charCodeAt(i+1)<<8)|s.charCodeAt(i+2);if((n>>>24))throw new DOMException('Invalid character','InvalidCharacterError');out+=__B64[(n>>18)&63]+__B64[(n>>12)&63]+__B64[(n>>6)&63]+__B64[n&63]}const r=s.length-i;if(r===1){const n=s.charCodeAt(i)<<16;out+=__B64[(n>>18)&63]+__B64[(n>>12)&63]+'=='}else if(r===2){const n=(s.charCodeAt(i)<<16)|(s.charCodeAt(i+1)<<8);out+=__B64[(n>>18)&63]+__B64[(n>>12)&63]+__B64[(n>>6)&63]+'='}return out};
class TextEncoder{encode(s){s=String(s);const out=[];for(const ch of s){let c=ch.codePointAt(0);if(c<0x80)out.push(c);else if(c<0x800)out.push(0xc0|c>>6,0x80|c&63);else if(c<0x10000)out.push(0xe0|c>>12,0x80|(c>>6)&63,0x80|c&63);else out.push(0xf0|c>>18,0x80|(c>>12)&63,0x80|(c>>6)&63,0x80|c&63)}return new Uint8Array(out)}}
class TextDecoder{decode(b){if(!b)return'';const u=b instanceof Uint8Array?b:new Uint8Array(b.buffer||b);let s='',i=0;while(i<u.length){let c=u[i++];if(c>=0xf0){c=((c&7)<<18)|((u[i++]&63)<<12)|((u[i++]&63)<<6)|(u[i++]&63)}else if(c>=0xe0){c=((c&15)<<12)|((u[i++]&63)<<6)|(u[i++]&63)}else if(c>=0xc0){c=((c&31)<<6)|(u[i++]&63)}s+=String.fromCodePoint(c)}return s}}
globalThis.TextEncoder=TextEncoder;globalThis.TextDecoder=TextDecoder;
if(typeof structuredClone!=='function')globalThis.structuredClone=v=>v===undefined?undefined:JSON.parse(JSON.stringify(v));
/* ---- Blob / URL ---- */
class Blob{constructor(parts,opt){this.type=(opt&&opt.type)||'';const bufs=[];let n=0;for(const p of parts||[]){let u;if(typeof p==='string')u=new TextEncoder().encode(p);else if(p instanceof Blob)u=p._u;else if(p instanceof ArrayBuffer)u=new Uint8Array(p);else if(ArrayBuffer.isView(p))u=new Uint8Array(p.buffer,p.byteOffset,p.byteLength);else u=new TextEncoder().encode(String(p));bufs.push(u);n+=u.length}const all=new Uint8Array(n);let o=0;for(const u of bufs){all.set(u,o);o+=u.length}this._u=all;this.size=n}
  arrayBuffer(){return Promise.resolve(this._u.slice().buffer)}text(){return Promise.resolve(new TextDecoder().decode(this._u))}slice(a,b,t){const x=new Blob([],{type:t||this.type});x._u=this._u.slice(a,b);x.size=x._u.length;return x}}
globalThis.Blob=Blob;globalThis.File=class File extends Blob{constructor(p,name,o){super(p,o);this.name=name}};
const __blobUrls=new Map();let __blobSeq=1;
class URLImpl{constructor(u,base){u=String(u);if(base&&!/^[a-z]+:/i.test(u)){const b=String(base);u=b.replace(/[^/]*$/,'')+u}this.href=u;const m=/^([a-z][a-z0-9+.-]*:)(\/\/([^/?#]*))?([^?#]*)(\?[^#]*)?(#.*)?$/i.exec(u);if(!m)throw new TypeError('Invalid URL');this.protocol=m[1];this.host=m[3]||'';this.hostname=this.host.replace(/:\d+$/,'');this.port=(/:(\d+)$/.exec(this.host)||[])[1]||'';this.pathname=m[4]||'/';this.search=m[5]||'';this.hash=m[6]||'';this.origin=this.protocol==='file:'?'null':this.protocol+'//'+this.host;this.searchParams=new URLSearchParams(this.search)}toString(){return this.href}
  static createObjectURL(b){const id='blob:ww/'+(__blobSeq++);__blobUrls.set(id,b);return id}static revokeObjectURL(id){__blobUrls.delete(id)}}
globalThis.URL=URLImpl;globalThis.webkitURL=URLImpl;
class URLSearchParams{constructor(s){this._p=[];s=String(s||'').replace(/^\?/,'');if(s)for(const kv of s.split('&')){const i=kv.indexOf('=');const k=i<0?kv:kv.slice(0,i),v=i<0?'':kv.slice(i+1);this._p.push([decodeURIComponent(k.replace(/\+/g,' ')),decodeURIComponent(v.replace(/\+/g,' '))])}}get(k){const e=this._p.find(x=>x[0]===k);return e?e[1]:null}has(k){return this._p.some(x=>x[0]===k)}set(k,v){this.delete(k);this._p.push([k,String(v)])}append(k,v){this._p.push([k,String(v)])}delete(k){this._p=this._p.filter(x=>x[0]!==k)}toString(){return this._p.map(([k,v])=>encodeURIComponent(k)+'='+encodeURIComponent(v)).join('&')}forEach(f){for(const[k,v] of this._p)f(v,k,this)}}
globalThis.URLSearchParams=URLSearchParams;
/* ---- storage (persisted by the host) ---- */
class Storage{constructor(persist){this._m=new Map();this._persist=persist;if(persist){try{const all=JSON.parse(__H.storeLoad()||'{}');for(const k in all)this._m.set(k,String(all[k]))}catch(e){__H.log(2,'storage load failed '+e)}}}
  get length(){return this._m.size}key(i){return[...this._m.keys()][i]??null}getItem(k){k=String(k);return this._m.has(k)?this._m.get(k):null}
  setItem(k,v){k=String(k);v=String(v);this._m.set(k,v);if(this._persist)__H.storeSet(k,v)}removeItem(k){k=String(k);this._m.delete(k);if(this._persist)__H.storeRemove(k)}clear(){for(const k of[...this._m.keys()])this.removeItem(k)}}
const __storageProxy=s=>new Proxy(s,{get(t,k){if(k in t)return typeof t[k]==='function'?t[k].bind(t):t[k];if(typeof k==='string')return t.getItem(k)??undefined;return undefined},set(t,k,v){if(k in t||k.startsWith('_')){t[k]=v}else t.setItem(k,v);return true},deleteProperty(t,k){t.removeItem(k);return true}});
globalThis.localStorage=__storageProxy(new Storage(true));globalThis.sessionStorage=__storageProxy(new Storage(false));
/* ---- navigator / location / screen ---- */
let __isTest=false;
globalThis.navigator={userAgent:'Mozilla/5.0 (Linux; Android 13; WindupWonderland) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Mobile Safari/537.36 WWUnity',platform:'Linux armv8l',language:'ru-RU',languages:['ru-RU','ru'],onLine:true,cookieEnabled:false,hardwareConcurrency:4,deviceMemory:4,
  get webdriver(){return __isTest},get maxTouchPoints(){return __H.touchSupported()?5:0},vibrate(p){try{__H.vibrate(Array.isArray(p)?p.reduce((a,b,i)=>i%2?a:a+b,0):(+p||0))}catch(e){}return true},
  clipboard:{writeText:t=>{__H.clipboardSet(String(t));return Promise.resolve()},readText:()=>Promise.resolve(__H.clipboardGet())},
  getGamepads:()=>[],sendBeacon:()=>false,wakeLock:{request:()=>Promise.resolve({release:()=>Promise.resolve()})}};
let __locHref='file:///android_asset/index.html';
globalThis.location={get href(){return __locHref},set href(v){__H.log(1,'navigation ignored: '+v)},protocol:'file:',host:'',hostname:'',port:'',pathname:'/android_asset/index.html',get search(){const i=__locHref.indexOf('?');return i<0?'':__locHref.slice(i).replace(/#.*/,'')},hash:'',origin:'null',reload(){__H.reload()},assign(){},replace(){},toString(){return __locHref}};
globalThis.history={length:1,state:null,pushState(){},replaceState(){},back(){},forward(){},go(){}};
const __orient={type:'landscape-primary',angle:90,lock:()=>Promise.resolve(),unlock(){},addEventListener(){},removeEventListener(){}};
globalThis.screen={get width(){return __vw},get height(){return __vh},get availWidth(){return __vw},get availHeight(){return __vh},colorDepth:24,pixelDepth:24,orientation:__orient};
/* ---- crypto ---- */
globalThis.crypto={getRandomValues(a){const b=new Uint8Array(a.buffer,a.byteOffset,a.byteLength);const s=__H.randomBytes(b.length);for(let i=0;i<b.length;i++)b[i]=s.charCodeAt(i)&255;return a},randomUUID(){const a=crypto.getRandomValues(new Uint8Array(16));a[6]=(a[6]&15)|64;a[8]=(a[8]&63)|128;const h=[...a].map(x=>x.toString(16).padStart(2,'0')).join('');return h.slice(0,8)+'-'+h.slice(8,12)+'-'+h.slice(12,16)+'-'+h.slice(16,20)+'-'+h.slice(20)}};
/* ---- matchMedia ---- */
globalThis.matchMedia=q=>{const mq={media:q,get matches(){return __evalMedia?__evalMedia(q):false},onchange:null,addListener(){},removeListener(){},addEventListener(){},removeEventListener(){}};return mq};
/* ---- misc stubs ---- */
globalThis.alert=m=>__H.log(1,'alert: '+m);globalThis.confirm=m=>{__H.log(1,'confirm: '+m);return true};globalThis.prompt=()=>null;globalThis.open=()=>null;globalThis.close=()=>{};globalThis.focus=()=>{};globalThis.blur=()=>{};globalThis.print=()=>{};globalThis.stop=()=>{};
globalThis.getSelection=()=>({removeAllRanges(){},addRange(){},toString:()=>'',rangeCount:0});
globalThis.ResizeObserver=class{constructor(cb){this.cb=cb}observe(){}unobserve(){}disconnect(){}};
globalThis.MutationObserver=class{constructor(cb){this.cb=cb}observe(){}disconnect(){}takeRecords(){return[]}};
globalThis.IntersectionObserver=class{constructor(cb){this.cb=cb}observe(){}unobserve(){}disconnect(){}};
globalThis.fetch=(u)=>{try{const s=__H.readFile(String(u));if(s==null)return Promise.reject(new TypeError('Failed to fetch'));return Promise.resolve({ok:true,status:200,text:()=>Promise.resolve(s),json:()=>Promise.resolve(JSON.parse(s))})}catch(e){return Promise.reject(e)}};
