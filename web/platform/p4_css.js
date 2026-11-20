/* WW Unity platform: CSS parsing, cascade, inheritance and computed values. */
'use strict';
let __cssDirty=true;
const __UA_CSS=`html,body,div,p,h1,h2,h3,h4,h5,h6,section,header,footer,nav,article,aside,main,ul,ol,form,fieldset,details,summary,figure,blockquote,pre,hr,table,dl,dt,dd,address,center,legend,menu,dialog{display:block}
li{display:list-item}head,style,script,title,meta,link,template,noscript,base{display:none}
[hidden]{display:none}
b,strong{font-weight:bold}i,em,cite,var,dfn{font-style:italic}
small{font-size:smaller}big{font-size:larger}
h1{font-size:2em;font-weight:bold;margin:.67em 0}h2{font-size:1.5em;font-weight:bold;margin:.83em 0}h3{font-size:1.17em;font-weight:bold;margin:1em 0}h4{font-size:1em;font-weight:bold;margin:1.33em 0}h5{font-size:.83em;font-weight:bold}h6{font-size:.67em;font-weight:bold}
p{margin:1em 0}ul,ol{padding-left:40px;margin:1em 0}ol{list-style-type:decimal}ul ul,ol ul{list-style-type:circle}ul ul ul,ul ol ul,ol ul ul{list-style-type:square}ul ul,ul ol,ol ul,ol ol{margin-top:0;margin-bottom:0}
pre,code,kbd,samp,tt{font-family:monospace}pre{white-space:pre}
button{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#efefef;border:2px outset #767676;padding:1px 6px;text-align:center;align-items:flex-start;cursor:default;line-height:normal;font-weight:normal;letter-spacing:normal;text-transform:none;text-indent:0;text-shadow:none}
input{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#fff;border:2px inset #767676;padding:1px 2px;line-height:normal;letter-spacing:normal;text-transform:none;text-shadow:none;text-align:start}
input[type=range]{background-color:transparent;border:0;padding:0;margin:2px;width:129px;height:16px;accent-color:auto}
input[type=checkbox],input[type=radio]{background-color:transparent;border:0;padding:0;margin:3px 3px 3px 4px;width:13px;height:13px}
select{display:inline-block;font-size:13.333px;font-family:system-ui,sans-serif;color:#000;background-color:#fff;border:1px solid #767676;border-radius:3px;padding:0 0 0 4px;line-height:normal;letter-spacing:normal;text-transform:none;text-shadow:none}
textarea{display:inline-block;font-size:13.333px;font-family:monospace;color:#000;background-color:#fff;border:1px solid #767676;padding:2px;white-space:pre-wrap}
option{display:block}
canvas,svg,img,video{display:inline}
svg{overflow:hidden}
hr{border:1px inset #888;margin:.5em auto}
a{color:#0000ee;text-decoration:underline}
sup{vertical-align:super;font-size:smaller}sub{vertical-align:sub;font-size:smaller}
`;
const __INHERITED=new Set(['color','font-family','font-size','font-style','font-weight','font-variant','line-height','letter-spacing','word-spacing','text-align','text-transform','text-indent','white-space','visibility','cursor','text-shadow','pointer-events','word-break','overflow-wrap','word-wrap','direction','list-style-type','list-style','accent-color','user-select','-webkit-user-select','touch-action-inh','text-decoration-color','caret-color','image-rendering','font-feature-settings','tab-size','quotes','hyphens','text-rendering','-webkit-text-fill-color','-webkit-font-smoothing','font-kerning','font-stretch','empty-cells','border-collapse','border-spacing','caption-side','orphans','widows','paint-order','fill','stroke','stroke-width','stroke-linecap','stroke-linejoin','fill-opacity','stroke-opacity','fill-rule']);
const __INITIAL={'display':'inline','position':'static','color':'#000','font-size':'16px','font-family':'sans-serif','font-weight':'normal','font-style':'normal','line-height':'normal','letter-spacing':'normal','text-align':'start','text-transform':'none','white-space':'normal','visibility':'visible','opacity':'1','z-index':'auto','overflow-x':'visible','overflow-y':'visible','flex-direction':'row','flex-wrap':'nowrap','flex-grow':'0','flex-shrink':'1','flex-basis':'auto','align-items':'normal','align-self':'auto','align-content':'normal','justify-content':'normal','justify-items':'normal','row-gap':'normal','column-gap':'normal','width':'auto','height':'auto','min-width':'auto','min-height':'auto','max-width':'none','max-height':'none','top':'auto','left':'auto','right':'auto','bottom':'auto','box-sizing':'content-box','background-color':'transparent','background-image':'none','pointer-events':'auto','transform':'none','filter':'none','text-shadow':'none','box-shadow':'none','vertical-align':'baseline','order':'0','text-overflow':'clip','cursor':'auto','animation':'none','transition':'none','grid-template-columns':'none','grid-template-rows':'none','grid-column':'auto','grid-row':'auto','grid-auto-flow':'row','aspect-ratio':'auto','object-fit':'fill','word-break':'normal','overflow-wrap':'normal','text-decoration':'none','outline':'none','touch-action':'auto','user-select':'auto','direction':'ltr','font-variant':'normal','text-indent':'0','background-size':'auto','background-position':'0% 0%','background-repeat':'repeat','background-clip':'border-box','transform-origin':'50% 50%','mix-blend-mode':'normal','image-rendering':'auto','list-style-type':'disc','accent-color':'auto','content':'normal','float':'none','clear':'none','fill':'black','stroke':'none','stroke-width':'1','stroke-linecap':'butt','stroke-linejoin':'miter','fill-opacity':'1','stroke-opacity':'1','fill-rule':'nonzero','backdrop-filter':'none','clip-path':'none','text-decoration-color':'currentcolor','grid-auto-rows':'auto','grid-auto-columns':'auto','justify-self':'auto'};
for(const s of['top','right','bottom','left']){__INITIAL['margin-'+s]='0';__INITIAL['padding-'+s]='0';__INITIAL['border-'+s+'-width']='medium';__INITIAL['border-'+s+'-style']='none';__INITIAL['border-'+s+'-color']='currentcolor'}
for(const c of['top-left','top-right','bottom-right','bottom-left'])__INITIAL['border-'+c+'-radius']='0';
/* ---- tokenizing helpers ---- */
function __splitTop(s,sep){/* split at top-level separator (not inside parens/quotes) */const out=[];let d=0,q=null,st=0;for(let i=0;i<s.length;i++){const c=s[i];if(q){if(c===q)q=null;continue}if(c==='"'||c==="'"){q=c;continue}if(c==='(')d++;else if(c===')')d--;else if(d===0&&(sep===' '?/\s/.test(c):c===sep)){out.push(s.slice(st,i));st=i+1}}out.push(s.slice(st));return sep===' '?out.filter(x=>x.length):out.map(x=>x.trim())}
function __stripComments(t){return t.replace(/\/\*[\s\S]*?\*\//g,'')}
function __parseDecls(t){const out=[];for(const part of __splitTop(__stripComments(t),';')){const i=part.indexOf(':');if(i<0)continue;let p=part.slice(0,i).trim();let v=part.slice(i+1).trim();if(!p||!v)continue;if(!p.startsWith('--'))p=p.toLowerCase();let imp=false;const m=/!\s*important\s*$/i.exec(v);if(m){imp=true;v=v.slice(0,m.index).trim()}out.push([p,v,imp])}return out}
const __BOX4=(v)=>{const p=__splitTop(v,' ');if(p.length===1)return[p[0],p[0],p[0],p[0]];if(p.length===2)return[p[0],p[1],p[0],p[1]];if(p.length===3)return[p[0],p[1],p[2],p[1]];return[p[0],p[1],p[2],p[3]]};
const __SIDES=['top','right','bottom','left'];
const __BSTYLES=new Set(['none','hidden','dotted','dashed','solid','double','groove','ridge','inset','outset']);
function __parseBorder(v){let w='medium',s='none',c='currentcolor';if(v==='none'||v==='0'){return['0','none','currentcolor']}for(const t of __splitTop(v,' ')){const tl=t.toLowerCase();if(__BSTYLES.has(tl))s=tl;else if(/^[\d.]/.test(t)||/^(thin|medium|thick)$/.test(tl)||/^calc\(/.test(tl))w=t;else c=t}return[w,s,c]}
function __expandShorthand(n,v){
  if(v.indexOf('var(')>=0&&__SHORTHANDS.has(n))return[[n,v]];
  switch(n){
    case'margin':case'padding':{const b=__BOX4(v);return __SIDES.map((s,i)=>[n+'-'+s,b[i]])}
    case'inset':{const b=__BOX4(v);return __SIDES.map((s,i)=>[s,b[i]])}
    case'border':{const[w,s,c]=__parseBorder(v);const o=[];for(const sd of __SIDES){o.push(['border-'+sd+'-width',w],['border-'+sd+'-style',s],['border-'+sd+'-color',c])}return o}
    case'border-top':case'border-right':case'border-bottom':case'border-left':{const[w,s,c]=__parseBorder(v);return[[n+'-width',w],[n+'-style',s],[n+'-color',c]]}
    case'border-width':case'border-style':case'border-color':{const b=__BOX4(v);const k=n.split('-')[1];return __SIDES.map((s,i)=>['border-'+s+'-'+k,b[i]])}
    case'border-radius':{const sl=v.split('/');const h=__BOX4(sl[0].trim());const vv=sl[1]?__BOX4(sl[1].trim()):h;return['top-left','top-right','bottom-right','bottom-left'].map((c,i)=>['border-'+c+'-radius',h[i]===vv[i]?h[i]:h[i]+' '+vv[i]])}
    case'background':{if(v==='none')return[['background-color','transparent'],['background-image','none']];const layers=__splitTop(v,',');let color='transparent';const imgs=[];let size='auto',pos='0% 0%',rep='repeat';
      layers.forEach((L,li)=>{let img=null;for(const t of __splitTop(L,' ')){if(/^(linear|radial|conic|repeating-linear|repeating-radial)-gradient\(/i.test(t)||/^url\(/i.test(t))img=t;else if(t==='none'){}else if(/^(no-repeat|repeat|repeat-x|repeat-y)$/.test(t))rep=t;else if(li===layers.length-1&&__parseColor(t))color=t}imgs.push(img||'none')});
      return[['background-color',color],['background-image',imgs.every(x=>x==='none')?'none':imgs.join(', ')],['background-repeat',rep],['background-size',size],['background-position',pos]]}
    case'font':{return __expandFont(v)}
    case'flex':{if(v==='none')return[['flex-grow','0'],['flex-shrink','0'],['flex-basis','auto']];if(v==='auto')return[['flex-grow','1'],['flex-shrink','1'],['flex-basis','auto']];if(v==='initial')return[['flex-grow','0'],['flex-shrink','1'],['flex-basis','auto']];
      const p=__splitTop(v,' ');let g='0',s='1',b='0%';const nums=[];for(const t of p){if(/^[\d.]+$/.test(t))nums.push(t);else b=t}if(nums[0]!==undefined){g=nums[0]}if(nums[1]!==undefined)s=nums[1];if(p.length===1&&nums.length===0){g='1';s='1';b=p[0]}return[['flex-grow',g],['flex-shrink',s],['flex-basis',b]]}
    case'gap':case'grid-gap':{const p=__splitTop(v,' ');return[['row-gap',p[0]],['column-gap',p[1]||p[0]]]}
    case'overflow':{const p=__splitTop(v,' ');return[['overflow-x',p[0]],['overflow-y',p[1]||p[0]]]}
    case'place-items':{const p=__splitTop(v,' ');return[['align-items',p[0]],['justify-items',p[1]||p[0]]]}
    case'place-content':{const p=__splitTop(v,' ');return[['align-content',p[0]],['justify-content',p[1]||p[0]]]}
    case'word-wrap':return[['overflow-wrap',v]];
    case'list-style':return[['list-style-type',v]];
    case'outline':return[['outline',v]];
    case'text-decoration':return[['text-decoration',v]];
    case'flex-flow':{const p=__splitTop(v,' ');const o=[];for(const t of p){if(/wrap/.test(t))o.push(['flex-wrap',t]);else o.push(['flex-direction',t])}return o}
    case'-webkit-user-select':return[['user-select',v]];
  }
  return[[n,v]]}
const __SHORTHANDS=new Set(['margin','padding','inset','border','border-top','border-right','border-bottom','border-left','border-width','border-style','border-color','border-radius','background','font','flex','gap','grid-gap','overflow','place-items','place-content','flex-flow']);
function __expandFont(v){const o={'font-style':'normal','font-weight':'normal','font-variant':'normal','line-height':'normal'};const parts=__splitTop(v,' ');let i=0;
  for(;i<parts.length;i++){const t=parts[i].toLowerCase();if(t==='italic'||t==='oblique')o['font-style']=t;else if(t==='bold'||t==='bolder'||t==='lighter'||/^[1-9]00$/.test(t))o['font-weight']=t;else if(t==='normal'){}else if(t==='small-caps')o['font-variant']=t;else break}
  if(i<parts.length){let sz=parts[i];const sl=sz.indexOf('/');if(sl>=0){o['line-height']=sz.slice(sl+1);sz=sz.slice(0,sl)}else if(parts[i+1]==='/'){o['line-height']=parts[i+2];i+=2}else if(parts[i+1]&&parts[i+1][0]==='/'){o['line-height']=parts[i+1].slice(1);i++}o['font-size']=sz;o['font-family']=parts.slice(i+1).join(' ')||'sans-serif'}
  return Object.entries(o)}
function __shorthandGet(map,n){/* reconstruct a few shorthands for style.getPropertyValue */
  const g=k=>{const o=map.get(k);return o?o.v:null};
  if(n==='margin'||n==='padding'){const a=__SIDES.map(s=>g(n+'-'+s));if(a.some(x=>x===null))return'';return a[0]===a[1]&&a[1]===a[2]&&a[2]===a[3]?a[0]:a.join(' ')}
  if(n==='inset'){const a=__SIDES.map(s=>g(s));if(a.some(x=>x===null))return'';return a[0]===a[1]&&a[1]===a[2]&&a[2]===a[3]?a[0]:a.join(' ')}
  if(n==='background'){const c=g('background-color'),i=g('background-image');if(c===null&&i===null)return'';return(i&&i!=='none'?i+' ':'')+(c||'')}
  if(n==='flex'){const a=g('flex-grow'),b=g('flex-shrink'),c=g('flex-basis');if(a===null)return'';return a+' '+b+' '+c}
  if(n==='gap'){const a=g('row-gap'),b=g('column-gap');if(a===null)return'';return a===b?a:a+' '+b}
  if(n==='overflow'){const a=g('overflow-x'),b=g('overflow-y');if(a===null)return'';return a===b?a:a+' '+b}
  if(n==='border-radius'){const a=g('border-top-left-radius');return a||''}
  if(n==='border'){const w=g('border-top-width'),s=g('border-top-style'),c=g('border-top-color');if(w===null)return'';return w+' '+s+' '+c}
  return''}
/* ---- stylesheet parsing ---- */
function __parseSheet(text,origin){const out={rules:[],kf:{}};text=__stripComments(text);let i=0;const n=text.length;
  function block(start){let d=0,q=null;for(let j=start;j<n;j++){const c=text[j];if(q){if(c===q&&text[j-1]!=='\\')q=null;continue}if(c==='"'||c==="'"){q=c;continue}if(c==='{')d++;else if(c==='}'){d--;if(d===0)return j}}return n}
  function parseRules(t,media,arr){let k=0;const L=t.length;while(k<L){const ob=t.indexOf('{',k);if(ob<0)break;const pre=t.slice(k,ob).trim();let d=0,j=ob,q=null;for(;j<L;j++){const c=t[j];if(q){if(c===q)q=null;continue}if(c==='"'||c==="'"){q=c;continue}if(c==='{')d++;else if(c==='}'){d--;if(d===0)break}}
      const body=t.slice(ob+1,j);k=j+1;
      if(pre.startsWith('@media')){parseRules(body,(media?media+' and ':'')+pre.slice(6).trim(),arr);continue}
      if(pre.startsWith('@supports')){parseRules(body,media,arr);continue}
      if(/^@(-webkit-)?keyframes/.test(pre)){const name=pre.replace(/^@(-webkit-)?keyframes/,'').trim();const frames=[];let kk=0;while(kk<body.length){const o2=body.indexOf('{',kk);if(o2<0)break;const c2=body.indexOf('}',o2);const sel=body.slice(kk,o2).trim();const decl=body.slice(o2+1,c2);kk=c2+1;const offs=sel.split(',').map(s=>{s=s.trim();return s==='from'?0:s==='to'?1:parseFloat(s)/100});const ds=[];for(const[p,v] of __parseDecls(decl))for(const e of __expandShorthand(p,v))ds.push(e);frames.push({offs,ds})}out.kf[name]=frames;continue}
      if(pre.startsWith('@')){continue}
      let sel;try{sel=__selCompile(pre)}catch(e){continue}
      const decls=[];for(const[p,v,imp] of __parseDecls(body))for(const e of __expandShorthand(p,v))decls.push([e[0],e[1],imp]);
      for(const seq of sel){arr.push({seq,spec:__specificity(seq),decls,media,origin,order:0,pe:seq[seq.length-1].c.pe||null})}}}
  parseRules(text,null,out.rules);return out}
function __specificity(seq){let a=0,b=0,c=0;for(const{c:cc} of seq){if(cc.id)a++;b+=cc.cls.length+cc.attrs.length;for(const[p,arg] of cc.pseudo){if(p==='not'||p==='is'||p==='has'){let mx=0;for(const s2 of arg)mx=Math.max(mx,__specificity(s2));a+=Math.floor(mx/10000);b+=Math.floor(mx/100)%100;c+=mx%100}else if(p!=='where')b++}if(cc.tag)c++;if(cc.pe)c++}return a*10000+b*100+c}
let __sheets=null,__uaSheet=null,__ruleIdx=null,__ruleOrder=0,__keyframes={};
function __collectSheets(){if(!__uaSheet)__uaSheet=__parseSheet(__UA_CSS,0);const all=[...__uaSheet.rules.map(r=>r)];__keyframes=Object.assign({},__uaSheet.kf);let ord=0;for(const r of all)r.order=ord++;
  __walk(document,e=>{if(e._tag==='style'){if(!e._parsed||e._parsedText!==e.textContent){e._parsedText=e.textContent;e._parsed=__parseSheet(e._parsedText,1)}for(const r of e._parsed.rules){r.order=ord++;all.push(r)}Object.assign(__keyframes,e._parsed.kf)}});
  /* index rules by key of rightmost compound */
  const idx={id:new Map(),cls:new Map(),tag:new Map(),any:[]};
  for(const r of all){const c=r.seq[r.seq.length-1].c;if(c.id){const a=idx.id.get(c.id)||[];a.push(r);idx.id.set(c.id,a)}else if(c.cls.length){const a=idx.cls.get(c.cls[0])||[];a.push(r);idx.cls.set(c.cls[0],a)}else if(c.tag){const a=idx.tag.get(c.tag)||[];a.push(r);idx.tag.set(c.tag,a)}else idx.any.push(r)}
  __ruleIdx=idx;__cssDirty=false;__mediaCache=new Map()}
let __mediaCache=new Map();
function __mediaOk(m){if(!m)return true;let r=__mediaCache.get(m);if(r!==undefined)return r;r=__evalMedia(m);__mediaCache.set(m,r);return r}
function __evalMedia(m){return m.split(',').some(q=>{q=q.trim().replace(/^only\s+/,'');let ok=true;for(const part of q.split(/\s+and\s+/)){const p=part.trim();if(p==='screen'||p==='all'||p==='')continue;if(p==='print'){ok=false;continue}const mm=/^\(\s*([a-z-]+)\s*(?::\s*([^)]+))?\)$/.exec(p);if(!mm){continue}const f=mm[1],v=mm[2]?mm[2].trim():null;const W=window.innerWidth,H=window.innerHeight;const px=x=>__lenSimple(x);
    if(f==='max-width')ok=ok&&W<=px(v);else if(f==='min-width')ok=ok&&W>=px(v);else if(f==='max-height')ok=ok&&H<=px(v);else if(f==='min-height')ok=ok&&H>=px(v);else if(f==='orientation')ok=ok&&(v==='landscape'?W>=H:H>W);else if(f==='hover')ok=ok&&v==='none';else if(f==='pointer')ok=ok&&v==='coarse';else if(f==='prefers-reduced-motion')ok=ok&&v==='no-preference';else if(f==='min-aspect-ratio'){const[a,b]=v.split('/').map(Number);ok=ok&&W/H>=a/b}else if(f==='max-aspect-ratio'){const[a,b]=v.split('/').map(Number);ok=ok&&W/H<=a/b}}return ok})}
function __lenSimple(v){const m=/^(-?[\d.]+)(px|em|rem)?$/.exec(v.trim());if(!m)return 0;return parseFloat(m[1])*(m[2]==='em'||m[2]==='rem'?16:1)}
/* ---- cascade ---- */
function __matchRules(e,out,outPE){const I=__ruleIdx;const cand=[];const id=e._attrs.get('id');if(id){const a=I.id.get(id);if(a)cand.push(...a)}const cls=e._attrs.get('class');if(cls){const seen=new Set();for(const c of cls.trim().split(/\s+/)){if(seen.has(c))continue;seen.add(c);const a=I.cls.get(c);if(a)cand.push(...a)}}const ta=I.tag.get(e._tag.toLowerCase());if(ta)cand.push(...ta);cand.push(...I.any);
  for(const r of cand){if(!__mediaOk(r.media))continue;if(r.pe){if(__selMatchSeqPE(r.seq,e)){(outPE[r.pe]||(outPE[r.pe]=[])).push(r)}continue}if(__selMatchSeq(r.seq,r.seq.length-1,e,null))out.push(r)}}
function __selMatchSeqPE(seq,e){/* match ignoring the pseudo-element on the last compound */const last=seq[seq.length-1];const c=Object.assign({},last.c,{pe:null});const s2=seq.slice(0,-1).concat([{c,comb:last.comb}]);return __selMatchSeq(s2,s2.length-1,e,null)}
function __cascade(rules,inline){rules.sort((a,b)=>(a.origin-b.origin)||(a.spec-b.spec)||(a.order-b.order));const spec=new Map();const imp=new Map();
  for(const r of rules)for(const[p,v,i] of r.decls){if(i){if(r.origin===0)continue;imp.set(p,v)}else spec.set(p,v)}
  if(inline)for(const[p,o] of inline){if(o.i)imp.set(p,o.v);else if(!imp.has(p))spec.set(p,o.v)}
  for(const[p,v] of imp)spec.set(p,v);return spec}
/* computed style objects (kebab-case keys, string values; numeric helpers computed in layout) */
function __computeAll(){if(__cssDirty||!__ruleIdx)__collectSheets();const root=document.documentElement;if(!root)return;__computeEl(root,null,false)}
function __computeEl(e,pcs,parentNone){const rules=[];const pe={};__matchRules(e,rules,pe);const inl=e._st?e._st._p:(e._attrs.has('style')?__inlineMap(e):null);
  const spec=__cascade(rules,inl);const cs=__resolve(spec,pcs,e);
  e._cs=cs;e._pe=null;e._peAbs=null;
  if(cs.display!=='none'&&!parentNone){for(const k of['before','after']){if(pe[k]){const ps=__resolve(__cascade(pe[k],null),cs,e);if(ps.content&&ps.content!=='none'&&ps.content!=='normal'&&ps.display!=='none'){if(ps.position==='absolute'||ps.position==='fixed'){const old=e['_pp'+k];const t=__peContent(ps);let pe=old;if(!pe){pe={nodeType:1,_tag:'span',_pseudo:true,_attrs:new Map(),children:[],parentNode:e,isConnected:true,hasAttribute:()=>false,getAttribute:()=>null,childNodes:[{nodeType:3,_d:t,parentNode:null}]};pe.childNodes[0].parentNode=pe;e['_pp'+k]=pe}pe.childNodes[0]._d=t;pe._cs=ps;pe._pe=null;(e._peAbs||(e._peAbs=[])).push(pe)}else (e._pe||(e._pe={}))[k]=ps}}}}
  const none=parentNone||cs.display==='none';
  for(const c of e.childNodes)if(c.nodeType===1){if(none){c._cs=c._cs&&c._cs.__none?c._cs:{display:'none',__none:true};c._box=null;__clearBoxes(c);continue}__computeEl(c,cs,none)}}
function __clearBoxes(e){for(const c of e.childNodes)if(c.nodeType===1){c._box=null;if(c.childNodes.length)__clearBoxes(c)}}
function __inlineMap(e){const m=new Map();for(const d of __parseDecls(e._attrs.get('style')))for(const x of __expandShorthand(d[0],d[1]))m.set(x[0],{v:x[1],i:d[2]});return m}
function __resolve(spec,pcs,e){const cs=Object.create(null);
  /* custom properties first (inherited) */
  if(pcs)for(const k in pcs)if(k.startsWith('--'))cs[k]=pcs[k];
  for(const[p,v] of spec)if(p.startsWith('--'))cs[p]=v;
  const sub=v=>v.indexOf('var(')>=0?__subVar(v,cs):v;
  /* expand shorthands that contained var() */
  const longs=new Map();for(const[p,v] of spec){if(p.startsWith('--'))continue;if(__SHORTHANDS.has(p)&&v.indexOf('var(')>=0){for(const x of __expandShorthand(p,sub(v)))longs.set(x[0],x[1])}else longs.set(p,v)}
  for(const[p,v0] of longs){let v=sub(v0);if(v==='inherit'){cs[p]=pcs?(pcs[p]!==undefined?pcs[p]:__INITIAL[p]):__INITIAL[p];continue}if(v==='initial'){cs[p]=__INITIAL[p];continue}if(v==='unset'||v==='revert'){if(__INHERITED.has(p)&&pcs){cs[p]=pcs[p]}else cs[p]=__INITIAL[p];continue}cs[p]=v}
  for(const p of __INHERITED){if(cs[p]===undefined&&pcs&&pcs[p]!==undefined)cs[p]=pcs[p]}
  for(const p in __INITIAL){if(cs[p]===undefined)cs[p]=__INITIAL[p]}
  /* font-size resolved to px now (needed for em in children) */
  const pfs=pcs?pcs.__fs:16;cs.__fs=__fontSizePx(cs['font-size'],pfs);
  /* currentcolor */
  if(/currentcolor/i.test(cs.color))cs.color=pcs?pcs.color:'#000';
  cs.display=cs.display.trim();cs.position=cs.position.trim();
  /* blockification for absolutely positioned / flex items handled in layout */
  cs.overflowX=cs['overflow-x'];cs.overflowY=cs['overflow-y'];
  return cs}
function __subVar(v,cs,depth){depth=depth||0;if(depth>8)return v;return v.replace(/var\(\s*(--[A-Za-z0-9_-]+)\s*(?:,\s*((?:[^()]|\([^()]*\))*))?\)/g,(m,n,fb)=>{const x=cs[n];if(x!==undefined)return __subVar(x,cs,depth+1);return fb!==undefined?__subVar(fb.trim(),cs,depth+1):''})}
function __fontSizePx(v,pfs){v=String(v).trim();const K={'xx-small':9,'x-small':10,'small':13,'medium':16,'large':18,'x-large':24,'xx-large':32,'xxx-large':48};if(K[v])return K[v];if(v==='smaller')return pfs/1.2;if(v==='larger')return pfs*1.2;const r=__lenEval(v,{pct:pfs,fs:pfs,em:pfs});return r==null?pfs:r}
/* ---- length/calc evaluation ---- */
const __exprCache=new Map();
function __lenEval(v,ctx){/* returns px number or null (auto/none/unknown) ; ctx:{pct,fs} */
  if(v==null)return null;if(typeof v==='number')return v;v=v.trim();if(v==='auto'||v==='none'||v==='normal'||v==='')return null;
  let ex=__exprCache.get(v);if(ex===undefined){try{ex=__parseExpr(v)}catch(e){ex=null}__exprCache.set(v,ex)}if(!ex)return null;return __evalExpr(ex,ctx)}
function __parseExpr(s){let i=0;const n=s.length;
  function ws(){while(i<n&&/\s/.test(s[i]))i++}
  function prim(){ws();if(s[i]==='('){i++;const e=sum();ws();i++;return e}
    const fm=/^(calc|min|max|clamp|env|-webkit-calc)\(/i.exec(s.slice(i));if(fm){i+=fm[0].length;const f=fm[1].toLowerCase().replace('-webkit-','');if(f==='env'){let d=1,j=i;while(j<n&&d){if(s[j]==='(')d++;else if(s[j]===')')d--;j++}const inner=s.slice(i,j-1);i=j;const parts=__splitTop(inner,',');const nm=parts[0].trim();return{t:'env',n:nm,fb:parts[1]?__parseExpr(parts[1]):null}}
      const args=[];for(;;){args.push(sum());ws();if(s[i]===','){i++;continue}if(s[i]===')'){i++;break}throw new Error('bad')}return f==='calc'?args[0]:{t:f,a:args}}
    const m=/^([+-]?(?:\d+\.?\d*|\.\d+)(?:e[+-]?\d+)?)(px|%|em|rem|vh|vw|vmin|vmax|pt|cm|mm|in|ch|ex|dvh|svh|lvh|dvw|deg|s|ms|fr)?/i.exec(s.slice(i));if(!m)throw new Error('bad len '+s);i+=m[0].length;return{t:'n',v:parseFloat(m[1]),u:(m[2]||'').toLowerCase()}}
  function prod(){let a=prim();for(;;){ws();const c=s[i];if(c==='*'||c==='/'){i++;const b=prim();a={t:c,a,b}}else return a}}
  function sum(){let a=prod();for(;;){ws();const c=s[i];if((c==='+'||c==='-')&&/\s/.test(s[i+1]||' ')){i++;const b=prod();a={t:c,a,b}}else return a}}
  const e=sum();ws();if(i<n)throw new Error('trailing');return e}
function __evalExpr(e,c){switch(e.t){
  case'n':{const v=e.v;switch(e.u){case'':case'px':return v;case'%':return c.pct==null?null:v*c.pct/100;case'em':return v*(c.em!=null?c.em:c.fs);case'rem':return v*__rootFs();case'vh':case'dvh':case'svh':case'lvh':return v*window.innerHeight/100;case'vw':case'dvw':return v*window.innerWidth/100;case'vmin':return v*Math.min(innerWidth,innerHeight)/100;case'vmax':return v*Math.max(innerWidth,innerHeight)/100;case'pt':return v*4/3;case'cm':return v*96/2.54;case'mm':return v*96/25.4;case'in':return v*96;case'ch':return v*c.fs*0.5;case'ex':return v*c.fs*0.5;default:return v}}
  case'+':{const a=__evalExpr(e.a,c),b=__evalExpr(e.b,c);return a==null||b==null?null:a+b}
  case'-':{const a=__evalExpr(e.a,c),b=__evalExpr(e.b,c);return a==null||b==null?null:a-b}
  case'*':{const a=__evalExpr(e.a,c),b=__evalExpr(e.b,c);return a==null||b==null?null:a*b}
  case'/':{const a=__evalExpr(e.a,c),b=__evalExpr(e.b,c);return a==null||b==null||b===0?null:a/b}
  case'min':{let r=Infinity;for(const x of e.a){const v=__evalExpr(x,c);if(v==null)return null;r=Math.min(r,v)}return r}
  case'max':{let r=-Infinity;for(const x of e.a){const v=__evalExpr(x,c);if(v==null)return null;r=Math.max(r,v)}return r}
  case'clamp':{const a=__evalExpr(e.a[0],c),b=__evalExpr(e.a[1],c),d=__evalExpr(e.a[2],c);if(a==null||b==null||d==null)return null;return Math.max(a,Math.min(b,d))}
  case'env':{const sa=__safeArea[e.n];if(sa!==undefined)return sa;return e.fb?__evalExpr(e.fb,c):0}}
  return null}
let __safeArea={'safe-area-inset-top':0,'safe-area-inset-right':0,'safe-area-inset-bottom':0,'safe-area-inset-left':0};
function __rootFs(){const r=document.documentElement;return r&&r._cs?r._cs.__fs:16}
/* getComputedStyle */
function getComputedStyle(el,pe){__layoutNow();const cs=(pe&&el._pe&&el._pe[pe.replace(/:/g,'')])||el._cs||{};const b=el._box;
  const o={getPropertyValue(p){if(p.startsWith('--'))return cs[p]||'';if(p==='width'&&b)return b.cwid+'px';if(p==='height'&&b)return b.chei+'px';if(p==='font-size')return(cs.__fs||16)+'px';const v=cs[p];if(v===undefined)return'';if(/color$/.test(p)){const c=__parseColor(v);if(c)return c[3]>=1?'rgb('+c[0]+', '+c[1]+', '+c[2]+')':'rgba('+c[0]+', '+c[1]+', '+c[2]+', '+c[3]+')'}return v}};
  return new Proxy(o,{get(t,p){if(p in t)return t[p];if(typeof p!=='string')return undefined;return t.getPropertyValue(p.startsWith('--')?p:__camelToKebab(p))}})}
