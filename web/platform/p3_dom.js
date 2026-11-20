/* WW Unity platform: a compact DOM (nodes, HTML parser/serializer, selectors, events, form controls). */
'use strict';
let __domDirty=true,__domVersion=0;function __touchDom(){__domDirty=true;__domVersion++}
class DOMException extends Error{constructor(m,n){super(m);this.name=n||'Error'}}
/* ---------- events ---------- */
class Event{constructor(type,o){o=o||{};this.type=type;this.bubbles=!!o.bubbles;this.cancelable=!!o.cancelable;this.composed=!!o.composed;this.defaultPrevented=false;this.target=null;this.currentTarget=null;this.eventPhase=0;this.timeStamp=performance.now();this.isTrusted=false;this._stop=false;this._stopImm=false}
  preventDefault(){if(this.cancelable&&!this._passive)this.defaultPrevented=true}stopPropagation(){this._stop=true}stopImmediatePropagation(){this._stop=true;this._stopImm=true}
  composedPath(){const p=[];let n=this.target;while(n){p.push(n);n=n.parentNode||(n===document?window:null)}return p}
  get returnValue(){return!this.defaultPrevented}get cancelBubble(){return this._stop}set cancelBubble(v){if(v)this._stop=true}}
class UIEvent extends Event{constructor(t,o){super(t,o);o=o||{};this.detail=o.detail||0;this.view=window}}
class MouseEvent extends UIEvent{constructor(t,o){super(t,o);o=o||{};this.clientX=o.clientX||0;this.clientY=o.clientY||0;this.pageX=this.clientX;this.pageY=this.clientY;this.screenX=this.clientX;this.screenY=this.clientY;this.offsetX=o.offsetX||0;this.offsetY=o.offsetY||0;this.button=o.button||0;this.buttons=o.buttons||0;this.ctrlKey=!!o.ctrlKey;this.shiftKey=!!o.shiftKey;this.altKey=!!o.altKey;this.metaKey=!!o.metaKey;this.relatedTarget=o.relatedTarget||null;this.movementX=o.movementX||0;this.movementY=o.movementY||0}
  get x(){return this.clientX}get y(){return this.clientY}}
class PointerEvent extends MouseEvent{constructor(t,o){super(t,o);o=o||{};this.pointerId=o.pointerId||0;this.pointerType=o.pointerType||'mouse';this.isPrimary=o.isPrimary!==undefined?o.isPrimary:true;this.width=o.width||1;this.height=o.height||1;this.pressure=o.pressure||0}}
class WheelEvent extends MouseEvent{constructor(t,o){super(t,o);o=o||{};this.deltaX=o.deltaX||0;this.deltaY=o.deltaY||0;this.deltaMode=0}}
class KeyboardEvent extends UIEvent{constructor(t,o){super(t,o);o=o||{};this.key=o.key||'';this.code=o.code||'';this.repeat=!!o.repeat;this.ctrlKey=!!o.ctrlKey;this.shiftKey=!!o.shiftKey;this.altKey=!!o.altKey;this.metaKey=!!o.metaKey;this.keyCode=o.keyCode||0;this.which=this.keyCode;this.location=0;this.isComposing=false}}
class Touch{constructor(o){this.identifier=o.identifier;this.target=o.target;this.clientX=o.clientX;this.clientY=o.clientY;this.pageX=o.clientX;this.pageY=o.clientY;this.screenX=o.clientX;this.screenY=o.clientY;this.radiusX=1;this.radiusY=1;this.force=1}}
class TouchList extends Array{item(i){return this[i]||null}}
class TouchEvent extends UIEvent{constructor(t,o){super(t,o);o=o||{};this.touches=o.touches||new TouchList();this.targetTouches=o.targetTouches||new TouchList();this.changedTouches=o.changedTouches||new TouchList();this.ctrlKey=this.shiftKey=this.altKey=this.metaKey=false}}
class FocusEvent extends UIEvent{constructor(t,o){super(t,o);this.relatedTarget=(o&&o.relatedTarget)||null}}
class InputEvent extends UIEvent{constructor(t,o){super(t,o);o=o||{};this.data=o.data||null;this.inputType=o.inputType||''}}
class CustomEvent extends Event{constructor(t,o){super(t,o);this.detail=o&&o.detail!==undefined?o.detail:null}}
class ErrorEvent extends Event{constructor(t,o){super(t,o);o=o||{};this.message=o.message||'';this.error=o.error||null}}
class MessageEvent extends Event{constructor(t,o){super(t,o);o=o||{};this.data=o.data}}
class CloseEvent extends Event{constructor(t,o){super(t,o);o=o||{};this.code=o.code||1000;this.reason=o.reason||'';this.wasClean=!!o.wasClean}}
class EventTarget{
  addEventListener(t,fn,o){if(!fn)return;const cap=typeof o==='boolean'?o:!!(o&&o.capture);const L=this._ls||(this._ls={});const a=L[t]||(L[t]=[]);for(const e of a)if(e.fn===fn&&e.cap===cap)return;a.push({fn,cap,once:!!(o&&o.once),passive:!!(o&&o.passive)})}
  removeEventListener(t,fn,o){const cap=typeof o==='boolean'?o:!!(o&&o.capture);const a=this._ls&&this._ls[t];if(!a)return;const i=a.findIndex(e=>e.fn===fn&&e.cap===cap);if(i>=0)a.splice(i,1)}
  _fire(ev,phaseCap){const a=this._ls&&this._ls[ev.type];ev.currentTarget=this;
    if(a&&a.length){for(const e of a.slice()){if(ev._stopImm)break;if(ev.eventPhase===1&&!e.cap)continue;if(ev.eventPhase===3&&e.cap)continue;if(e.once)this.removeEventListener(ev.type,e.fn,e.cap);ev._passive=e.passive;__call(e.fn,this,ev);ev._passive=false}}
    if(ev.eventPhase!==1&&!ev._stopImm){const h=this['on'+ev.type];if(typeof h==='function'&&!(this._onSkip)){const r=__call(h,this,ev);if(r===false)ev.preventDefault()}}}
  dispatchEvent(ev){ev.target=this;const path=[];let n=this.parentNode||(this===document?window:null);while(n){path.push(n);n=n.parentNode||(n===document?window:null)}
    ev.eventPhase=1;for(let i=path.length-1;i>=0&&!ev._stop;i--)path[i]._fire(ev);
    if(!ev._stop){ev.eventPhase=2;this._fire2(ev)}
    if(ev.bubbles){ev.eventPhase=3;for(let i=0;i<path.length&&!ev._stop;i++)path[i]._fire(ev)}
    ev.eventPhase=0;ev.currentTarget=null;return!ev.defaultPrevented}
  _fire2(ev){const a=this._ls&&this._ls[ev.type];ev.currentTarget=this;if(a){for(const e of a.slice()){if(ev._stopImm)break;if(e.once)this.removeEventListener(ev.type,e.fn,e.cap);ev._passive=e.passive;__call(e.fn,this,ev);ev._passive=false}}
    if(!ev._stopImm){const h=this['on'+ev.type];if(typeof h==='function'){const r=__call(h,this,ev);if(r===false)ev.preventDefault()}}}
}
function __call(fn,self,ev){try{if(typeof fn==='function')return fn.call(self,ev);if(fn&&typeof fn.handleEvent==='function')return fn.handleEvent(ev)}catch(e){__reportError(e)}}
function __reportError(e){try{const ev=new ErrorEvent('error',{message:String(e&&e.message||e),error:e});ev.filename='game';window._fire2&&window._fire2(ev)}catch(_){ }console.error('Uncaught '+(e&&e.stack||e))}
/* ---------- nodes ---------- */
const __VOID=new Set(['area','base','br','col','embed','hr','img','input','link','meta','param','source','track','wbr']);
class Node extends EventTarget{
  constructor(){super();this.parentNode=null;this.childNodes=[];this.ownerDocument=globalThis.document||null}
  get parentElement(){const p=this.parentNode;return p&&p.nodeType===1?p:null}
  get firstChild(){return this.childNodes[0]||null}get lastChild(){return this.childNodes[this.childNodes.length-1]||null}
  get nextSibling(){const p=this.parentNode;if(!p)return null;const i=p.childNodes.indexOf(this);return p.childNodes[i+1]||null}
  get previousSibling(){const p=this.parentNode;if(!p)return null;const i=p.childNodes.indexOf(this);return i>0?p.childNodes[i-1]:null}
  get isConnected(){let n=this;while(n){if(n===document)return true;n=n.parentNode}return false}
  hasChildNodes(){return this.childNodes.length>0}
  contains(o){while(o){if(o===this)return true;o=o.parentNode}return false}
  getRootNode(){let n=this;while(n.parentNode)n=n.parentNode;return n}
  _adopt(n){if(n.nodeType===11){const k=n.childNodes.slice();for(const c of k)c.parentNode=null;n.childNodes.length=0;return k}if(n.contains(this))throw new DOMException('HierarchyRequestError','HierarchyRequestError');if(n.parentNode)n.parentNode.removeChild(n);return[n]}
  appendChild(n){const ks=this._adopt(n);for(const k of ks){k.parentNode=this;this.childNodes.push(k);k._inserted&&k._inserted()}__touchDom();return n}
  insertBefore(n,ref){if(!ref)return this.appendChild(n);if(ref.parentNode!==this)throw new DOMException('NotFoundError','NotFoundError');const ks=this._adopt(n);let i=this.childNodes.indexOf(ref);for(const k of ks){k.parentNode=this;this.childNodes.splice(i++,0,k);k._inserted&&k._inserted()}__touchDom();return n}
  removeChild(n){const i=this.childNodes.indexOf(n);if(i<0)throw new DOMException("Failed to execute 'removeChild' on 'Node': The node to be removed is not a child of this node.",'NotFoundError');this.childNodes.splice(i,1);n.parentNode=null;n._removed&&n._removed();__touchDom();return n}
  replaceChild(n,old){this.insertBefore(n,old);this.removeChild(old);return old}
  cloneNode(deep){const c=this._clone();if(deep)for(const k of this.childNodes)c.appendChild(k.cloneNode(true));return c}
  get textContent(){let s='';for(const c of this.childNodes){if(c.nodeType===3)s+=c.data;else if(c.nodeType===1||c.nodeType===11)s+=c.textContent}return s}
  set textContent(v){for(const c of this.childNodes){c.parentNode=null;c._removed&&c._removed()}this.childNodes=[];v=v==null?'':String(v);if(v!==''){const t=new Text(v);t.parentNode=this;this.childNodes.push(t)}__touchDom()}
  get nodeValue(){return null}
  remove(){if(this.parentNode)this.parentNode.removeChild(this)}
  _nodes(args){return args.map(a=>typeof a==='string'?new Text(a):a)}
  before(...a){const p=this.parentNode;if(!p)return;for(const n of this._nodes(a))p.insertBefore(n,this)}
  after(...a){const p=this.parentNode;if(!p)return;let ref=this.nextSibling;for(const n of this._nodes(a))p.insertBefore(n,ref)}
  replaceWith(...a){const p=this.parentNode;if(!p)return;const ref=this.nextSibling;p.removeChild(this);for(const n of this._nodes(a))p.insertBefore(n,ref)}
  append(...a){for(const n of this._nodes(a))this.appendChild(n)}
  prepend(...a){const f=this.firstChild;for(const n of this._nodes(a))this.insertBefore(n,f)}
  replaceChildren(...a){for(const c of this.childNodes.slice())this.removeChild(c);this.append(...a)}
  get children(){return this.childNodes.filter(c=>c.nodeType===1)}
  get childElementCount(){return this.children.length}
  get firstElementChild(){return this.childNodes.find(c=>c.nodeType===1)||null}
  get lastElementChild(){for(let i=this.childNodes.length-1;i>=0;i--)if(this.childNodes[i].nodeType===1)return this.childNodes[i];return null}
  get nextElementSibling(){let n=this.nextSibling;while(n&&n.nodeType!==1)n=n.nextSibling;return n}
  get previousElementSibling(){let n=this.previousSibling;while(n&&n.nodeType!==1)n=n.previousSibling;return n}
  querySelector(s){const sel=__selCompile(s);let r=null;__walk(this,e=>{if(__selMatch(sel,e,this)){r=e;return true}});return r}
  querySelectorAll(s){const sel=__selCompile(s);const r=[];__walk(this,e=>{if(__selMatch(sel,e,this))r.push(e)});r.item=i=>r[i]||null;return r}
  getElementsByClassName(c){const cs=c.trim().split(/\s+/);const r=[];__walk(this,e=>{if(cs.every(x=>e.classList.contains(x)))r.push(e)});return r}
  getElementsByTagName(t){t=t.toLowerCase();const r=[];__walk(this,e=>{if(t==='*'||e.localName===t)r.push(e)});return r}
}
function __walk(root,fn){const st=[];for(let i=root.childNodes.length-1;i>=0;i--)st.push(root.childNodes[i]);while(st.length){const n=st.pop();if(n.nodeType!==1)continue;if(fn(n))return true;const c=n.childNodes;for(let i=c.length-1;i>=0;i--)st.push(c[i])}return false}
class CharacterData extends Node{constructor(d){super();this._d=String(d)}get data(){return this._d}set data(v){this._d=String(v);__touchDom()}get nodeValue(){return this._d}set nodeValue(v){this.data=v}get textContent(){return this._d}set textContent(v){this.data=v==null?'':v}get length(){return this._d.length}}
class Text extends CharacterData{get nodeType(){return 3}get nodeName(){return'#text'}_clone(){return new Text(this._d)}get wholeText(){return this._d}}
class Comment extends CharacterData{get nodeType(){return 8}get nodeName(){return'#comment'}_clone(){return new Comment(this._d)}}
class DocumentFragment extends Node{get nodeType(){return 11}get nodeName(){return'#document-fragment'}_clone(){return new DocumentFragment()}
  get innerHTML(){return this.childNodes.map(__serialize).join('')}}
/* ---------- classList / dataset / style ---------- */
class DOMTokenList{constructor(el){this._el=el}
  _get(){const c=this._el.getAttribute('class');return c?c.trim().split(/\s+/).filter(Boolean):[]}
  _set(a){this._el.setAttribute('class',a.join(' '))}
  get length(){return this._get().length}item(i){return this._get()[i]||null}get value(){return this._el.getAttribute('class')||''}
  contains(c){return this._get().indexOf(c)>=0}
  add(...cs){const a=this._get();let ch=false;for(const c of cs){if(a.indexOf(c)<0){a.push(c);ch=true}}if(ch||!this._el.hasAttribute('class'))this._set(a)}
  remove(...cs){const a=this._get();const b=a.filter(x=>cs.indexOf(x)<0);if(b.length!==a.length)this._set(b)}
  toggle(c,force){const has=this.contains(c);const want=force===undefined?!has:!!force;if(want&&!has)this.add(c);else if(!want&&has)this.remove(c);return want}
  replace(a,b){const l=this._get();const i=l.indexOf(a);if(i<0)return false;l[i]=b;this._set(l);return true}
  forEach(f){this._get().forEach(f)}[Symbol.iterator](){return this._get()[Symbol.iterator]()}toString(){return this.value}}
function __camelToKebab(p){return p.replace(/[A-Z]/g,m=>'-'+m.toLowerCase())}
function __kebabToCamel(p){return p.replace(/-([a-z])/g,(_,c)=>c.toUpperCase())}
class CSSStyleDeclaration{
  constructor(el){Object.defineProperty(this,'_el',{value:el});Object.defineProperty(this,'_p',{value:new Map(),writable:true})}
  setProperty(n,v,pr){n=String(n).trim();if(!n.startsWith('--'))n=n.toLowerCase();if(v===null||v===undefined||v===''){this.removeProperty(n);return}v=String(v).trim();const imp=pr==='important'||/!\s*important$/.test(v);v=v.replace(/!\s*important$/,'').trim();
    const ex=__expandShorthand(n,v);for(const [k,vv] of ex){const o=this._p.get(k);if(!o||o.v!==vv||o.i!==imp){this._p.set(k,{v:vv,i:imp});this._ch()}}}
  getPropertyValue(n){n=String(n).trim();if(!n.startsWith('--'))n=n.toLowerCase();const o=this._p.get(n);if(o)return o.v;const sh=__shorthandGet(this._p,n);return sh||''}
  getPropertyPriority(n){const o=this._p.get(n);return o&&o.i?'important':''}
  removeProperty(n){n=String(n).trim();const old=this.getPropertyValue(n);const ks=__expandShorthand(n,'initial').map(x=>x[0]);let ch=false;for(const k of ks){if(this._p.delete(k))ch=true}if(this._p.delete(n))ch=true;if(ch)this._ch();return old}
  get cssText(){const a=[];for(const [k,o] of this._p)a.push(k+': '+o.v+(o.i?' !important':'')+';');return a.join(' ')}
  set cssText(t){this._p=new Map();for(const d of __parseDecls(String(t)))this.setProperty(d[0],d[1],d[2]?'important':'');this._ch()}
  get length(){return this._p.size}item(i){return[...this._p.keys()][i]||''}
  _ch(){if(this._el){this._el._styleAttrSync=true;this._el._attrs.set('style',this.cssText);this._el._styleAttrSync=false}__touchDom()}
}
const __styleProxyHandler={get(t,p){if(typeof p!=='string'||p in t)return Reflect.get(t,p);if(p==='cssFloat')p='float';return t.getPropertyValue(p.startsWith('--')?p:__camelToKebab(p))},
  set(t,p,v){if(typeof p!=='string'||p in t||p==='_p'){if(p==='cssText'){t.cssText=v;return true}return Reflect.set(t,p,v)}t.setProperty(p.startsWith('--')?p:__camelToKebab(p),v);return true}};
/* ---------- elements ---------- */
let __elSeq=0;
class Element extends Node{
  constructor(tag,ns){super();this._tag=tag;this._ns=ns||'html';this._attrs=new Map();this._uid=++__elSeq;this._cl=null;this._st=null;this._ds=null;this.scrollTop_=0;this.scrollLeft_=0}
  get nodeType(){return 1}
  get localName(){return this._tag}
  get tagName(){return this._ns==='html'?this._tag.toUpperCase():this._tag}get nodeName(){return this.tagName}
  get namespaceURI(){return this._ns==='svg'?'http://www.w3.org/2000/svg':'http://www.w3.org/1999/xhtml'}
  getAttribute(n){n=String(n).toLowerCase();const v=this._attrs.get(n);return v===undefined?null:v}
  setAttribute(n,v){n=String(n).toLowerCase();v=String(v);if(this._attrs.get(n)===v&&n!=='style')return;this._attrs.set(n,v);if(n==='style'&&!this._styleAttrSync){if(this._st){this._st._p=new Map();for(const d of __parseDecls(v))this._st.setProperty(d[0],d[1],d[2]?'important':'')}}this._attrChanged&&this._attrChanged(n);__touchDom()}
  removeAttribute(n){n=String(n).toLowerCase();if(!this._attrs.has(n))return;this._attrs.delete(n);if(n==='style'&&this._st)this._st._p=new Map();this._attrChanged&&this._attrChanged(n);__touchDom()}
  hasAttribute(n){return this._attrs.has(String(n).toLowerCase())}
  toggleAttribute(n,f){const h=this.hasAttribute(n);const w=f===undefined?!h:!!f;if(w&&!h)this.setAttribute(n,'');else if(!w&&h)this.removeAttribute(n);return w}
  getAttributeNames(){return[...this._attrs.keys()]}
  get attributes(){const a=[...this._attrs].map(([name,value])=>({name,value}));return a}
  get id(){return this.getAttribute('id')||''}set id(v){this.setAttribute('id',v)}
  get className(){return this.getAttribute('class')||''}set className(v){this.setAttribute('class',v)}
  get classList(){return this._cl||(this._cl=new DOMTokenList(this))}
  get style(){if(!this._st){const s=new CSSStyleDeclaration(this);const a=this.getAttribute('style');if(a)for(const d of __parseDecls(a))s._p.set(d[0],{v:d[1],i:d[2]});this._st=new Proxy(s,__styleProxyHandler)}return this._st}
  set style(v){this.style.cssText=v}
  get dataset(){if(!this._ds){const el=this;this._ds=new Proxy({},{get(t,p){if(typeof p!=='string')return undefined;const v=el.getAttribute('data-'+__camelToKebab(p));return v===null?undefined:v},set(t,p,v){el.setAttribute('data-'+__camelToKebab(p),v);return true},deleteProperty(t,p){el.removeAttribute('data-'+__camelToKebab(p));return true},has(t,p){return el.hasAttribute('data-'+__camelToKebab(p))},ownKeys(){return el.getAttributeNames().filter(n=>n.startsWith('data-')).map(n=>__kebabToCamel(n.slice(5)))},getOwnPropertyDescriptor(t,p){const v=el.getAttribute('data-'+__camelToKebab(p));return v===null?undefined:{value:v,enumerable:true,configurable:true,writable:true}}})}return this._ds}
  get hidden(){return this.hasAttribute('hidden')}set hidden(v){this.toggleAttribute('hidden',!!v)}
  get title(){return this.getAttribute('title')||''}set title(v){this.setAttribute('title',v)}
  get tabIndex(){const v=this.getAttribute('tabindex');return v===null?(/^(button|input|select|textarea|a)$/.test(this._tag)?0:-1):+v}set tabIndex(v){this.setAttribute('tabindex',v)}
  get innerHTML(){return this.childNodes.map(__serialize).join('')}
  set innerHTML(h){for(const c of this.childNodes){c.parentNode=null;c._removed&&c._removed()}this.childNodes=[];const frag=__parseHTML(String(h==null?'':h),this._ns==='svg'||this._tag==='svg');for(const k of frag){k.parentNode=this;this.childNodes.push(k);k._inserted&&k._inserted()}__touchDom()}
  get outerHTML(){return __serialize(this)}
  set outerHTML(h){const p=this.parentNode;if(!p)return;const frag=__parseHTML(String(h),this._ns==='svg');const ref=this.nextSibling;p.removeChild(this);for(const k of frag)p.insertBefore(k,ref)}
  insertAdjacentHTML(pos,h){const nodes=__parseHTML(String(h),this._ns==='svg');this._insAdj(pos,nodes)}
  insertAdjacentElement(pos,el){this._insAdj(pos,[el]);return el}
  insertAdjacentText(pos,t){this._insAdj(pos,[new Text(t)])}
  _insAdj(pos,nodes){pos=String(pos).toLowerCase();if(pos==='beforebegin'){for(const n of nodes)this.parentNode&&this.parentNode.insertBefore(n,this)}else if(pos==='afterend'){let ref=this.nextSibling;for(const n of nodes)this.parentNode&&this.parentNode.insertBefore(n,ref)}else if(pos==='afterbegin'){const f=this.firstChild;for(const n of nodes)this.insertBefore(n,f)}else{for(const n of nodes)this.appendChild(n)}}
  get innerText(){return this.textContent}set innerText(v){v=v==null?'':String(v);this.textContent='';const parts=v.split('\n');parts.forEach((p,i)=>{if(i)this.appendChild(document.createElement('br'));if(p)this.appendChild(new Text(p))})}
  get outerText(){return this.innerText}
  matches(s){return __selMatch(__selCompile(s),this,null)}
  closest(s){const sel=__selCompile(s);let n=this;while(n&&n.nodeType===1){if(__selMatch(sel,n,null))return n;n=n.parentNode}return null}
  _clone(){const c=document.createElementNS(this._ns==='svg'?'http://www.w3.org/2000/svg':null,this._tag);for(const [k,v] of this._attrs)c._attrs.set(k,v);if(this._st)c.setAttribute('style',this._st.cssText);if('_value' in this)c._value=this._value;if(this._tag==='canvas'){c.width=this.width;c.height=this.height}return c}
  getBoundingClientRect(){__layoutNow();const b=this._box;if(!b||!this.isConnected)return new DOMRect(0,0,0,0);const r=__visualRect(this);return new DOMRect(r[0],r[1],r[2],r[3])}
  getClientRects(){const r=this.getBoundingClientRect();return r.width||r.height?[r]:[]}
  get offsetWidth(){__layoutNow();return this._box?Math.round(this._box.bw):0}get offsetHeight(){__layoutNow();return this._box?Math.round(this._box.bh):0}
  get offsetLeft(){__layoutNow();const b=this._box;if(!b)return 0;const p=this.offsetParent;return Math.round(b.bx-(p&&p._box?p._box.bx+p._box.blw:0))}
  get offsetTop(){__layoutNow();const b=this._box;if(!b)return 0;const p=this.offsetParent;return Math.round(b.by-(p&&p._box?p._box.by+p._box.btw:0))}
  get offsetParent(){let n=this.parentNode;while(n&&n.nodeType===1){const cs=n._cs;if(n===document.body||(cs&&cs.position!=='static'))return n;n=n.parentNode}return document.body}
  get clientWidth(){if(this===document.documentElement)return window.innerWidth;__layoutNow();const b=this._box;return b?Math.round(b.pw):0}
  get clientHeight(){if(this===document.documentElement)return window.innerHeight;__layoutNow();const b=this._box;return b?Math.round(b.ph):0}
  get clientLeft(){__layoutNow();return this._box?this._box.blw:0}get clientTop(){__layoutNow();return this._box?this._box.btw:0}
  get scrollWidth(){__layoutNow();const b=this._box;return b?Math.round(Math.max(b.pw,b.cw||0)):0}
  get scrollHeight(){__layoutNow();const b=this._box;return b?Math.round(Math.max(b.ph,b.ch||0)):0}
  get scrollTop(){return this.scrollTop_}set scrollTop(v){__layoutNow();const b=this._box;const max=b?Math.max(0,(b.ch||0)-b.ph):0;v=Math.max(0,Math.min(max,+v||0));if(v!==this.scrollTop_){this.scrollTop_=v;__touchPaint();this._fire2(new Event('scroll'))}}
  get scrollLeft(){return this.scrollLeft_}set scrollLeft(v){__layoutNow();const b=this._box;const max=b?Math.max(0,(b.cw||0)-b.pw):0;v=Math.max(0,Math.min(max,+v||0));if(v!==this.scrollLeft_){this.scrollLeft_=v;__touchPaint();this._fire2(new Event('scroll'))}}
  scrollTo(x,y){if(typeof x==='object'&&x){if(x.left!==undefined)this.scrollLeft=x.left;if(x.top!==undefined)this.scrollTop=x.top}else{this.scrollLeft=x;this.scrollTop=y}}
  scrollBy(x,y){if(typeof x==='object'&&x){this.scrollTo({left:this.scrollLeft+(x.left||0),top:this.scrollTop+(x.top||0)})}else this.scrollTo(this.scrollLeft+(x||0),this.scrollTop+(y||0))}
  scrollIntoView(){__layoutNow();let p=this.parentNode;const b=this._box;if(!b)return;while(p&&p.nodeType===1){const pb=p._box,cs=p._cs;if(pb&&cs&&(cs.overflowY==='auto'||cs.overflowY==='scroll')){const top=b.by-pb.by-pb.btw+p.scrollTop_;if(top<p.scrollTop_)p.scrollTop=top;else if(top+b.bh>p.scrollTop_+pb.ph)p.scrollTop=top+b.bh-pb.ph}p=p.parentNode}}
  focus(){__setFocus(this)}blur(){if(document.activeElement===this)__setFocus(null)}
  click(){if(this.disabled)return;const ev=new MouseEvent('click',{bubbles:true,cancelable:true});ev.pointerType='';this.dispatchEvent(ev);if(!ev.defaultPrevented)this._activate&&this._activate()}
  setPointerCapture(id){__pointerCapture.set(id,this)}releasePointerCapture(id){if(__pointerCapture.get(id)===this){__pointerCapture.delete(id);this._fire2(new PointerEvent('lostpointercapture',{pointerId:id}))}}hasPointerCapture(id){return __pointerCapture.get(id)===this}
  animate(){return{finished:Promise.resolve(),cancel(){},play(){},pause(){},onfinish:null}}
  getAnimations(){return[]}
  requestFullscreen(){return Promise.resolve()}webkitRequestFullscreen(){return Promise.resolve()}
  get isContentEditable(){return false}
  attachShadow(){throw new DOMException('NotSupportedError','NotSupportedError')}
}
class DOMRect{constructor(x,y,w,h){this.x=x;this.y=y;this.width=w;this.height=h;this.left=w<0?x+w:x;this.top=h<0?y+h:y;this.right=w<0?x:x+w;this.bottom=h<0?y:y+h}toJSON(){return{x:this.x,y:this.y,width:this.width,height:this.height,top:this.top,left:this.left,right:this.right,bottom:this.bottom}}}
class HTMLElement extends Element{}
class HTMLCanvasElement extends HTMLElement{
  constructor(){super('canvas');__canvasInit(this)}
  get width(){return this._w}set width(v){v=Math.max(0,+v|0);this._w=v;this._attrs.set('width',String(v));this._resize();__touchDom()}
  get height(){return this._h}set height(v){v=Math.max(0,+v|0);this._h=v;this._attrs.set('height',String(v));this._resize();__touchDom()}
  _attrChanged(n){if(n==='width'||n==='height'){const v=this.getAttribute(n);const d=n==='width'?300:150;const x=v===null?d:(/^\d+$/.test(v.trim())?+v.trim():d);if(n==='width')this._w=x;else this._h=x;this._resize()}}
  _resize(){__grow(4);__cb[__cn++]=__CMD.RESIZE;__cb[__cn++]=this._cid;__cb[__cn++]=this._w;__cb[__cn++]=this._h;/* C# RESIZE also selects this canvas */__curSel=this._cid;if(this._ctx){this._ctx._reset()}this._touched=true}
  getContext(t,o){if(t!=='2d')return null;if(!this._ctx){this._ctx=new CanvasRenderingContext2D(this);if(o&&o.alpha===false){this._alpha=false;__grow(2);__cb[__cn++]=__CMD.DIRECT;__cb[__cn++]=this._cid}}return this._ctx}
  toDataURL(){__flushCanvas();return __H.toDataURL(this._cid)}
  toBlob(cb){const u=this.toDataURL();setTimeout(()=>cb(new Blob([u],{type:'image/png'})),0)}
  transferControlToOffscreen(){throw new DOMException('NotSupportedError','NotSupportedError')}
}
class HTMLInputElement extends HTMLElement{
  constructor(){super('input');this._value=null;this._checked=null}
  get type(){return(this.getAttribute('type')||'text').toLowerCase()}set type(v){this.setAttribute('type',v)}
  get value(){if(this._value!==null)return this._value;const a=this.getAttribute('value');if(this.type==='range'){return String(this._clampRange(a===null?NaN:+a))}if(this.type==='checkbox'||this.type==='radio')return a===null?'on':a;return a===null?'':a}
  set value(v){v=v==null?'':String(v);if(this.type==='range')v=String(this._clampRange(+v));if(this.type==='text'||!this.hasAttribute('type'))v=v.replace(/[\r\n]/g,'');this._value=v;__touchDom()}
  _clampRange(n){const mn=this.min===''?0:+this.min,mx=this.max===''?100:+this.max,stp=this.step===''||this.step==='any'?1:+this.step||1;if(isNaN(n))n=mx<mn?mn:mn+(mx-mn)/2;n=Math.round((n-mn)/stp)*stp+mn;if(n>mx)n=mx;if(n<mn)n=mn;return+n.toFixed(10)}
  get valueAsNumber(){return+this.value}set valueAsNumber(v){this.value=String(v)}
  get defaultValue(){return this.getAttribute('value')||''}set defaultValue(v){this.setAttribute('value',v)}
  get checked(){return this._checked!==null?this._checked:this.hasAttribute('checked')}set checked(v){this._checked=!!v;__touchDom()}
  get disabled(){return this.hasAttribute('disabled')}set disabled(v){this.toggleAttribute('disabled',!!v)}
  get min(){return this.getAttribute('min')||''}set min(v){this.setAttribute('min',v)}get max(){return this.getAttribute('max')||''}set max(v){this.setAttribute('max',v)}get step(){return this.getAttribute('step')||''}set step(v){this.setAttribute('step',v)}
  get placeholder(){return this.getAttribute('placeholder')||''}set placeholder(v){this.setAttribute('placeholder',v)}
  get maxLength(){const v=this.getAttribute('maxlength');return v===null?-1:+v}set maxLength(v){this.setAttribute('maxlength',v)}
  get name(){return this.getAttribute('name')||''}
  select(){this.focus()}setSelectionRange(){}
  _activate(){if(this.type==='checkbox'){this.checked=!this.checked;this.dispatchEvent(new Event('input',{bubbles:true}));this.dispatchEvent(new Event('change',{bubbles:true}))}}
}
class HTMLButtonElement extends HTMLElement{constructor(){super('button')}get disabled(){return this.hasAttribute('disabled')}set disabled(v){this.toggleAttribute('disabled',!!v)}get type(){return this.getAttribute('type')||'submit'}set type(v){this.setAttribute('type',v)}get value(){return this.getAttribute('value')||''}set value(v){this.setAttribute('value',v)}}
class HTMLOptionElement extends HTMLElement{constructor(){super('option');this._selected=null}
  get value(){const v=this.getAttribute('value');return v===null?this.textContent.trim():v}set value(v){this.setAttribute('value',v)}
  get text(){return this.textContent}set text(v){this.textContent=v}
  get selected(){if(this._selected!==null)return this._selected;return this.hasAttribute('selected')}set selected(v){const s=this.closest('select');if(s&&v)for(const o of s.options)o._selected=false;this._selected=!!v;__touchDom()}
  get disabled(){return this.hasAttribute('disabled')}get index(){const s=this.closest('select');return s?s.options.indexOf(this):0}}
class HTMLSelectElement extends HTMLElement{constructor(){super('select')}
  get options(){const r=this.querySelectorAll('option');r.add=(o)=>this.appendChild(o);return r}
  get selectedIndex(){const o=this.options;let idx=-1;for(let i=0;i<o.length;i++){if(o[i]._selected===true){return i}}for(let i=0;i<o.length;i++){if(o[i]._selected===null&&o[i].hasAttribute('selected'))idx=i}return idx>=0?idx:(o.length?0:-1)}
  set selectedIndex(i){const o=this.options;for(let k=0;k<o.length;k++)o[k]._selected=k===i;__touchDom()}
  get value(){const i=this.selectedIndex;return i>=0?this.options[i].value:''}set value(v){const o=this.options;let f=-1;for(let k=0;k<o.length;k++)if(o[k].value===String(v)){f=k;break}this.selectedIndex=f}
  get selectedOptions(){const i=this.selectedIndex;return i>=0?[this.options[i]]:[]}
  get disabled(){return this.hasAttribute('disabled')}set disabled(v){this.toggleAttribute('disabled',!!v)}
  get length(){return this.options.length}add(o){this.appendChild(o)}}
class HTMLTextAreaElement extends HTMLElement{constructor(){super('textarea');this._value=null}get value(){return this._value!==null?this._value:this.textContent}set value(v){this._value=String(v);__touchDom()}}
class HTMLStyleElement extends HTMLElement{constructor(){super('style')}_inserted(){__cssDirty=true}_removed(){__cssDirty=true}get sheet(){return{cssRules:[],insertRule(){}}}}
class HTMLScriptElement extends HTMLElement{constructor(){super('script')}}
class HTMLImageElement extends HTMLElement{constructor(){super('img');this.complete=true;this.naturalWidth=0;this.naturalHeight=0}get src(){return this.getAttribute('src')||''}set src(v){this.setAttribute('src',v);setTimeout(()=>{this.onerror&&this.onerror(new Event('error'))},0)}get width(){return 0}get height(){return 0}}
class SVGElement extends Element{constructor(t){super(t,'svg')}}
const __TAGCLS={canvas:HTMLCanvasElement,input:HTMLInputElement,button:HTMLButtonElement,option:HTMLOptionElement,select:HTMLSelectElement,textarea:HTMLTextAreaElement,style:HTMLStyleElement,script:HTMLScriptElement,img:HTMLImageElement};
function __mkEl(tag,svg){tag=svg?tag:tag.toLowerCase();if(svg||tag==='svg')return new SVGElement(svg?tag:'svg');const C=__TAGCLS[tag];if(C){const e=new C();return e}if(tag==='audio'||tag==='video')return new HTMLAudioElement();return new HTMLElement(tag)}
/* ---------- HTML parsing / serialization ---------- */
const __ENT={amp:'&',lt:'<',gt:'>',quot:'"',apos:"'",nbsp:'\u00a0',times:'×',middot:'·',hellip:'…',mdash:'—',ndash:'–',laquo:'«',raquo:'»',copy:'©',reg:'®',deg:'°',bull:'•',larr:'←',rarr:'→',uarr:'↑',darr:'↓',hearts:'♥',star:'☆',check:'✓',divide:'÷',plusmn:'±',frac12:'½',euro:'€',trade:'™',lsquo:'‘',rsquo:'’',ldquo:'“',rdquo:'”',sect:'§',para:'¶',infin:'∞',minus:'−',le:'≤',ge:'≥',ne:'≠'};
function __decodeEnt(s){if(s.indexOf('&')<0)return s;return s.replace(/&(#x[0-9a-f]+|#\d+|[a-z][a-z0-9]*);?/gi,(m,e)=>{if(e[0]==='#'){const c=e[1]==='x'||e[1]==='X'?parseInt(e.slice(2),16):parseInt(e.slice(1),10);return isNaN(c)?m:String.fromCodePoint(c)}const v=__ENT[e]!==undefined?__ENT[e]:__ENT[e.toLowerCase()];return v!==undefined?v:m})}
function __parseHTML(h,inSvg){
  const root=new DocumentFragment();const stack=[root];let i=0;const n=h.length;const svgStack=[!!inSvg];
  const cur=()=>stack[stack.length-1];
  while(i<n){
    const lt=h.indexOf('<',i);
    if(lt<0){__addText(cur(),h.slice(i));break}
    if(lt>i)__addText(cur(),h.slice(i,lt));
    if(h.startsWith('<!--',lt)){const e=h.indexOf('-->',lt+4);const c=new Comment(h.slice(lt+4,e<0?n:e));cur().appendChild(c);i=e<0?n:e+3;continue}
    if(h[lt+1]==='!'||h[lt+1]==='?'){const e=h.indexOf('>',lt);i=e<0?n:e+1;continue}
    if(h[lt+1]==='/'){const e=h.indexOf('>',lt);const name=h.slice(lt+2,e<0?n:e).trim().toLowerCase();i=e<0?n:e+1;
      for(let k=stack.length-1;k>0;k--){if(stack[k]._tag.toLowerCase()===name){stack.length=k;svgStack.length=k;break}}continue}
    const m=/^<([a-zA-Z][a-zA-Z0-9:-]*)/.exec(h.slice(lt,lt+64));if(!m){__addText(cur(),'<');i=lt+1;continue}
    let j=lt+m[0].length;const tagRaw=m[1];const svg=svgStack[svgStack.length-1]||tagRaw.toLowerCase()==='svg';
    const el=__mkEl(svg?(tagRaw.toLowerCase()==='svg'?'svg':tagRaw):tagRaw,svg&&tagRaw.toLowerCase()!=='svg');
    let selfClose=false;
    while(j<n){while(j<n&&/\s/.test(h[j]))j++;if(h[j]==='>'){j++;break}if(h[j]==='/'&&h[j+1]==='>'){selfClose=true;j+=2;break}if(h[j]==='/'){j++;continue}
      const am=/^[^\s=>\/]+/.exec(h.slice(j,j+200));if(!am){j++;continue}const an=am[0];j+=an.length;while(j<n&&/\s/.test(h[j]))j++;let av='';
      if(h[j]==='='){j++;while(j<n&&/\s/.test(h[j]))j++;const q=h[j];if(q==='"'||q==="'"){const e=h.indexOf(q,j+1);av=h.slice(j+1,e<0?n:e);j=e<0?n:e+1}else{const um=/^[^\s>]*/.exec(h.slice(j));av=um[0];j+=av.length}}
      el._attrs.set(an.toLowerCase(),__decodeEnt(av))}
    if(el._tag==='canvas'){if(el._attrs.has('width'))el._attrChanged('width');if(el._attrs.has('height'))el._attrChanged('height')}
    cur().appendChild(el);i=j;
    const tl=el._tag.toLowerCase();
    if(tl==='style'||tl==='script'||tl==='textarea'){const e=h.toLowerCase().indexOf('</'+tl,j);const txt=h.slice(j,e<0?n:e);if(txt)el.appendChild(new Text(tl==='textarea'?__decodeEnt(txt):txt));const e2=e<0?n:h.indexOf('>',e);i=e2<0?n:e2+1;continue}
    if(!selfClose&&!(el._ns==='html'&&__VOID.has(tl))){stack.push(el);svgStack.push(svg)}
  }
  return root.childNodes.slice().map(c=>{c.parentNode=null;return c});
}
function __addText(p,s){if(!s)return;const t=new Text(__decodeEnt(s));const l=p.childNodes[p.childNodes.length-1];if(l&&l.nodeType===3){l._d+=t._d;return}p.appendChild(t)}
function __escText(s){return s.replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/\u00a0/g,'&nbsp;')}
function __escAttr(s){return s.replace(/&/g,'&amp;').replace(/"/g,'&quot;').replace(/\u00a0/g,'&nbsp;')}
function __serialize(n){if(n.nodeType===3){const p=n.parentNode;if(p&&(p._tag==='style'||p._tag==='script'))return n._d;return __escText(n._d)}if(n.nodeType===8)return'<!--'+n._d+'-->';if(n.nodeType===11)return n.childNodes.map(__serialize).join('');
  const t=n._tag;let s='<'+t;for(const [k,v] of n._attrs){s+=' '+(k==='viewbox'?'viewBox':k)+'="'+__escAttr(v)+'"'}s+='>';if(n._ns==='html'&&__VOID.has(t))return s;return s+n.childNodes.map(__serialize).join('')+'</'+t+'>'}
/* ---------- selectors ---------- */
const __selCache=new Map();
function __selCompile(s){s=String(s);let c=__selCache.get(s);if(c)return c;c=__selParse(s);__selCache.set(s,c);return c}
function __selParse(s){
  const groups=[];let i=0;const n=s.length;
  function ws(){while(i<n&&/\s/.test(s[i]))i++}
  function ident(){const m=/^-?[_a-zA-Z\u00a0-\uffff][_a-zA-Z0-9\u00a0-\uffff-]*/.exec(s.slice(i));if(!m)throw new DOMException("Failed to execute 'querySelector': '"+s+"' is not a valid selector.",'SyntaxError');i+=m[0].length;return m[0]}
  function compound(){const c={tag:null,id:null,cls:[],attrs:[],pseudo:[]};let any=false;
    while(i<n){const ch=s[i];
      if(ch==='*'){i++;any=true;continue}
      if(ch==='#'){i++;c.id=ident();any=true;continue}
      if(ch==='.'){i++;c.cls.push(ident());any=true;continue}
      if(ch==='['){i++;ws();const name=ident().toLowerCase();ws();let op=null,val=null;if(s[i]!==']'){const om=/^([~|^$*]?=)/.exec(s.slice(i));op=om[1];i+=op.length;ws();const q=s[i];if(q==='"'||q==="'"){const e=s.indexOf(q,i+1);val=s.slice(i+1,e);i=e+1}else{const vm=/^[^\]\s]+/.exec(s.slice(i));val=vm[0];i+=val.length}ws();if(s[i]==='i'||s[i]==='s'){i++;ws()}}i++;c.attrs.push([name,op,val]);any=true;continue}
      if(ch===':'){i++;let el=false;if(s[i]===':'){i++;el=true}const name=ident().toLowerCase();let arg=null;if(s[i]==='('){let d=1,j=i+1;while(j<n&&d){if(s[j]==='(')d++;else if(s[j]===')')d--;j++}arg=s.slice(i+1,j-1);i=j}
        if(el||name==='before'||name==='after'){c.pe=name}else c.pseudo.push([name,arg&&(name==='not'||name==='is'||name==='where'||name==='has')?__selParse(arg):arg]);any=true;continue}
      if(/[a-zA-Z_\-\\]/.test(ch)&&!any){c.tag=ident().toLowerCase();any=true;continue}
      break}
    if(!any)throw new DOMException("'"+s+"' is not a valid selector.",'SyntaxError');return c}
  while(i<n){ws();const seq=[];let comb=null;
    while(i<n){ws();if(s[i]===','){i++;break}
      if(s[i]==='>'||s[i]==='+'||s[i]==='~'){comb=s[i];i++;ws();continue}
      const c=compound();seq.push({c,comb:seq.length?(comb||' '):null});comb=null;
      const save=i;ws();if(i<n&&s[i]!==','&&s[i]!=='>'&&s[i]!=='+'&&s[i]!=='~'&&i>save){comb=' '}else if(i===save&&i<n&&s[i]!==','){}
    }
    if(seq.length)groups.push(seq)}
  return groups}
function __matchCompound(c,e,scope){
  if(c.tag&&e._tag.toLowerCase()!==c.tag)return false;
  if(c.id&&e.getAttribute('id')!==c.id)return false;
  if(c.cls.length){const cl=' '+(e.getAttribute('class')||'').replace(/\s+/g,' ')+' ';for(const k of c.cls)if(cl.indexOf(' '+k+' ')<0)return false}
  for(const [nm,op,v] of c.attrs){const a=e.getAttribute(nm);if(a===null)return false;if(!op)continue;
    if(op==='='&&a!==v)return false;if(op==='~='&&a.split(/\s+/).indexOf(v)<0)return false;if(op==='^='&&!(v&&a.startsWith(v)))return false;if(op==='$='&&!(v&&a.endsWith(v)))return false;if(op==='*='&&!(v&&a.indexOf(v)>=0))return false;if(op==='|='&&!(a===v||a.startsWith(v+'-')))return false}
  for(const [p,arg] of c.pseudo){
    switch(p){
      case'not':if(__selMatchGroups(arg,e,scope))return false;break;
      case'is':case'where':if(!__selMatchGroups(arg,e,scope))return false;break;
      case'has':{let f=false;__walk(e,x=>{if(__selMatchGroups(arg,x,e)){f=true;return true}});if(!f)return false;break}
      case'first-child':if(e.previousElementSibling)return false;break;
      case'last-child':if(e.nextElementSibling)return false;break;
      case'only-child':if(e.previousElementSibling||e.nextElementSibling)return false;break;
      case'first-of-type':{let s=e.previousElementSibling;while(s){if(s._tag===e._tag)return false;s=s.previousElementSibling}break}
      case'last-of-type':{let s=e.nextElementSibling;while(s){if(s._tag===e._tag)return false;s=s.nextElementSibling}break}
      case'nth-child':case'nth-of-type':case'nth-last-child':{const p0=e.parentNode;if(!p0)return false;let sibs=p0.children;if(p==='nth-of-type')sibs=sibs.filter(x=>x._tag===e._tag);let idx=sibs.indexOf(e)+1;if(p==='nth-last-child')idx=sibs.length-idx+1;if(!__nth(arg,idx))return false;break}
      case'empty':if(e.childNodes.some(x=>x.nodeType===1||(x.nodeType===3&&x._d)))return false;break;
      case'root':if(e!==document.documentElement)return false;break;
      case'scope':if(scope?e!==scope:e!==document.documentElement)return false;break;
      case'checked':if(!(e.checked||e.selected))return false;break;
      case'disabled':if(!e.disabled)return false;break;
      case'enabled':if(e.disabled)return false;break;
      case'active':if(!__activeSet.has(e))return false;break;
      case'hover':if(!__hoverSet.has(e))return false;break;
      case'focus':case'focus-visible':if(document.activeElement!==e)return false;break;
      case'focus-within':if(!(document.activeElement&&e.contains(document.activeElement)))return false;break;
      case'placeholder-shown':if(!(e.placeholder&&!e.value))return false;break;
      default:return false;
    }}
  return true}
function __nth(arg,idx){arg=(arg||'').trim().toLowerCase();if(arg==='odd')return idx%2===1;if(arg==='even')return idx%2===0;const m=/^([+-]?\d*)n\s*([+-]\s*\d+)?$/.exec(arg);if(!m)return idx===parseInt(arg,10);const a=m[1]===''||m[1]==='+'?1:m[1]==='-'?-1:parseInt(m[1],10);const b=m[2]?parseInt(m[2].replace(/\s/g,''),10):0;if(a===0)return idx===b;return(idx-b)/a>=0&&(idx-b)%a===0}
function __selMatchSeq(seq,k,e,scope){if(!__matchCompound(seq[k].c,e,scope))return false;if(k===0)return true;const comb=seq[k].comb;
  if(comb===' '){let p=e.parentNode;while(p&&p.nodeType===1){if(__selMatchSeq(seq,k-1,p,scope))return true;p=p.parentNode}return false}
  if(comb==='>'){const p=e.parentNode;return!!(p&&p.nodeType===1&&__selMatchSeq(seq,k-1,p,scope))}
  if(comb==='+'){const p=e.previousElementSibling;return!!(p&&__selMatchSeq(seq,k-1,p,scope))}
  if(comb==='~'){let p=e.previousElementSibling;while(p){if(__selMatchSeq(seq,k-1,p,scope))return true;p=p.previousElementSibling}return false}
  return false}
function __selMatchGroups(groups,e,scope){for(const seq of groups){if(seq[seq.length-1].c.pe)continue;if(__selMatchSeq(seq,seq.length-1,e,scope))return true}return false}
function __selMatch(groups,e,scope){return __selMatchGroups(groups,e,scope)}
/* ---------- document ---------- */
class Document extends Node{
  constructor(){super();this.ownerDocument=null;this._focus=null;this.readyState='loading';this.visibilityState='visible';this.cookie='';this.title='Windup Wonderland';this.fonts={ready:Promise.resolve(),load:()=>Promise.resolve([]),check:()=>true,add(){},addEventListener(){}}}
  get nodeType(){return 9}get nodeName(){return'#document'}
  get documentElement(){return this.childNodes.find(c=>c.nodeType===1)||null}
  get head(){return this._head}get body(){return this._body}
  get hidden(){return this.visibilityState==='hidden'}
  get activeElement(){return this._focus||this._body}
  createElement(t){const e=__mkEl(String(t),false);e.ownerDocument=this;return e}
  createElementNS(ns,t){const e=ns&&ns.indexOf('svg')>=0?new SVGElement(t):__mkEl(t,false);e.ownerDocument=this;return e}
  createTextNode(t){return new Text(t)}createComment(t){return new Comment(t)}createDocumentFragment(){return new DocumentFragment()}
  createEvent(){return new Event('')}
  getElementById(id){id=String(id);const m=this._idc||(this._idc=new Map());const c=m.get(id);if(c!==undefined){if(c===null){if(this._idv===__domVersion)return null}else if(c.isConnected&&c._attrs.get('id')===id){/* first match in tree order may differ if duplicates exist; acceptable */return c}}if(this._idv!==__domVersion){for(const[k,v] of m)if(v===null)m.delete(k);this._idv=__domVersion}let r=null;__walk(this,e=>{if(e._attrs.get('id')===id){r=e;return true}});m.set(id,r);return r}
  elementFromPoint(x,y){return __hitTest(x,y)}
  elementsFromPoint(x,y){const e=__hitTest(x,y);const r=[];let n=e;while(n&&n.nodeType===1){r.push(n);n=n.parentNode}return r}
  hasFocus(){return true}
  exitFullscreen(){return Promise.resolve()}webkitExitFullscreen(){return Promise.resolve()}
  get fullscreenElement(){return null}
  execCommand(){return false}
  getSelection(){return{removeAllRanges(){},addRange(){},toString(){return''}}}
}
function __setFocus(el){const old=document._focus;if(old===el)return;document._focus=el;if(old){old._fire2(new FocusEvent('blur'));old.dispatchEvent(new FocusEvent('focusout',{bubbles:true}))}if(el){el._fire2(new FocusEvent('focus'));el.dispatchEvent(new FocusEvent('focusin',{bubbles:true}));if(el._tag==='input'&&!/^(range|checkbox|radio|button)$/.test(el.type)||el._tag==='textarea')__H.showKeyboard(el.value,el.maxLength,el.placeholder||'');}else{__H.hideKeyboard()}__touchPaint()}
const __pointerCapture=new Map(),__activeSet=new Set(),__hoverSet=new Set();
