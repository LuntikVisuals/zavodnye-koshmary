// JS (v4.0.1 sources) -> C# transpiler for the native port. Output is reviewed + compile-fixed by hand.
// usage: node tx.js <spec.json>   spec: {files:[...], fns:[names]|"all", cls:"Dr", out:"X.g.cs", sigs:{fn:{p:[types],r:type}}, skip:[names]}
const acorn=require('acorn'),fs=require('fs');
const SRC='/workspace/horror-src/';
const spec=JSON.parse(fs.readFileSync(process.argv[2]));
const SIGS=Object.assign({},JSON.parse(fs.readFileSync(__dirname+'/sigs.json')),spec.sigs||{});
const PT={c:'Cv',ctx:'Cv',cv:'Cv',x2:'Cv',s:'Surv',sv:'Surv',k:'Killer',kk:'Killer',e:'Ent',ent:'Ent',id:'string',type:'string',col:'string',fx:'string',eye:'string',txt:'string',text:'string',label:'string',name:'string',ch:'Ch',chx:'Ch',surv:'bool',mood:'string',side:'string',tp:'string',kind:'string',g:'Gen',gen:'Gen',str:'string',key:'string',ic:'string',hex:'string',col2:'string',msg:'string'};
const MATH={sin:'Mathf.Sin',cos:'Mathf.Cos',abs:'Mathf.Abs',min:'Mathf.Min',max:'Mathf.Max',floor:'Mathf.Floor',ceil:'Mathf.Ceil',sqrt:'Mathf.Sqrt',atan2:'Mathf.Atan2',round:'jround',pow:'Mathf.Pow',hypot:'hypot',sign:'sign',exp:'Mathf.Exp',log:'Mathf.Log',tan:'Mathf.Tan',random:'random',asin:'Mathf.Asin',acos:'Mathf.Acos',atan:'Mathf.Atan',trunc:'trunc'};
const PROPMAP={fillStyle:'fillCol',strokeStyle:'strokeCol'};
const METH={push:'Add',includes:'Contains',toUpperCase:'ToUpper',toLowerCase:'ToLower',startsWith:'StartsWith',endsWith:'EndsWith',trim:'Trim',scale:'scaleBy',some:'Any',every:'All',filter:'WhereL',map:'SelectL',find:'Find1',indexOf:'IndexOf',unshift:'Unshift',splice:'Splice',sort:'SortJ',reduce:'Reduce',repeat:'Repeat',padStart:'PadStart',concat:'ConcatL'};
const KW=new Set(['base','params','object','string','out','ref','is','lock','event','operator','checked','fixed','internal','namespace','decimal','double','int','float','long','short','byte','char','bool','uint','sbyte','ulong','ushort','implicit','explicit','override','virtual','abstract','sealed','readonly','unsafe','volatile','extern','sizeof','stackalloc','unchecked','using','struct','foreach','goto','as','delegate']);const GS=JSON.parse(fs.readFileSync(__dirname+'/gamesyms.json'));const GI=new Set(GS.inst),GST=new Set(GS.stat);let LOCALS=new Set(),GENF=new Set(),CURP=[];
function collectLocals(f){const L=new Set();(function w(n){if(!n||typeof n!=='object')return;if(Array.isArray(n)){n.forEach(w);return}if(n.type==='VariableDeclarator'&&n.id.type==='Identifier')L.add(n.id.name);if(n.type==='FunctionDeclaration')L.add(n.id.name);if(/Function/.test(n.type))n.params.forEach(p=>{if(p.type==='Identifier')L.add(p.name);if(p.type==='AssignmentPattern')L.add(p.left.name)});for(const k in n)if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])})(f);return L}
const RENAME={shade:'shadeS'};let out=[];let GRADV=new Set();const decls=new Set();
function lit(n){if(typeof n.value==='string')return JSON.stringify(n.value).replace(/\\u2028/g,'');if(typeof n.value==='number'){const r=n.raw;if(Number.isInteger(n.value)&&!/[.eE]/.test(r))return r.startsWith('0x')?r:String(n.value);let v=r;if(v.startsWith('.'))v='0'+v;if(v.endsWith('.'))v=v.slice(0,-1);return v+'f'}if(typeof n.value==='boolean')return String(n.value);if(n.value===null)return 'null';if(n.regex)return '/*REGEX*/@"'+n.regex.pattern+'"';return n.raw}
const BOOLOPS=new Set(['==','!=','===','!==','<','>','<=','>=','instanceof','in']);
function NUMISH(e){if(e.type==='Literal')return typeof e.value==='number';if(e.type==='UnaryExpression')return e.operator==='-'&&NUMISH(e.argument)||e.operator==='+';if(e.type==='BinaryExpression')return /^[-*/%]$/.test(e.operator)||e.operator==='+'&&NUMISH(e.left)&&NUMISH(e.right);if(e.type==='Identifier')return !/^(col|c|ch|id|name|s|k|e|txt|label|str)$/.test(e.name)&&!/[Cc]ol$/.test(e.name);if(e.type==='CallExpression')return e.callee.type==='MemberExpression'&&e.callee.object.name==='Math';if(e.type==='MemberExpression')return !e.computed&&/^(x|y|r|t|w|h|face|a|dx|dy|vx|vy|lx|ly|sx|sy|ex|ey|px|py)$/.test(e.property.name);if(e.type==='ConditionalExpression')return NUMISH(e.consequent)&&NUMISH(e.alternate);return false}
function isBoolish(n){if(!n)return false;if(n.type==='BinaryExpression'&&BOOLOPS.has(n.operator))return true;if(n.type==='UnaryExpression'&&n.operator==='!')return true;if(n.type==='LogicalExpression'&&n.operator!=='??')return isBoolish(n.left)&&isBoolish(n.right);if(n.type==='Literal'&&typeof n.value==='boolean')return true;return false}
function B(n){ // boolean context
 if(n.type==='LogicalExpression'&&n.operator!=='??')return '('+B(n.left)+' '+n.operator+' '+B(n.right)+')';
 if(n.type==='UnaryExpression'&&n.operator==='!')return E(n);
 if(isBoolish(n))return E(n);
 return 'T('+E(n)+')';
}
function paren(n,s){return /^[\w.\[\]()"]+$/.test(s)?s:'('+s+')'}
let SCOPE=[{}];function vt(nm){for(let i=SCOPE.length-1;i>=0;i--)if(SCOPE[i][nm])return SCOPE[i][nm];return null}
function E(n,ctx){
 switch(n.type){
 case 'Literal':return lit(n);
 case 'Identifier':if(KW.has(n.name))return '@'+n.name;if(n.name==='undefined')return 'null';if(n.name==='NaN')return 'float.NaN';if(n.name==='Infinity')return 'float.PositiveInfinity';return n.name;
 case 'ThisExpression':return 'this';
 case 'TemplateLiteral':{let s='$"';n.quasis.forEach((q,i)=>{s+=q.value.cooked.replace(/\\/g,'\\\\').replace(/"/g,'\\"').replace(/\n/g,'\\n').replace(/{/g,'{{').replace(/}/g,'}}');if(i<n.expressions.length)s+='{('+E(n.expressions[i])+')}'});return s+'"'}
 case 'ArrayExpression':{const el=n.elements.map(e=>e?E(e):'null');if(!el.length)return 'new List<object>()';if(n.elements.every(e=>e&&(e.type==='Literal'&&typeof e.value==='number'||e.type==='UnaryExpression'&&e.argument.type==='Literal')))return 'new float[]{'+el.join(',')+'}';if(n.elements.every(e=>e&&e.type==='Literal'&&typeof e.value==='string'))return 'new string[]{'+el.join(',')+'}';if(n.elements.every(e=>e&&NUMISH(e)))return 'new float[]{'+el.join(',')+'}';if(n.elements.length<=7&&n.elements.some(e=>e&&e.type==='Literal'&&typeof e.value==='number')&&n.elements.some(e=>e&&(e.type==='Literal'&&typeof e.value==='string'||e.type==='CallExpression'||e.type==='TemplateLiteral')))return '('+el.join(',')+')';return 'new[]{'+el.join(',')+'}'}
 case 'ObjectExpression':{return 'new JO{'+n.properties.map(p=>p.type==='SpreadElement'?'/*SPREAD*/':'{"'+(p.key.name||p.key.value)+'",'+(p.value.type==='FunctionExpression'||p.value.type==='ArrowFunctionExpression'?fnExpr(p.value):E(p.value))+'}').join(',')+'}'}
 case 'UnaryExpression':{if(n.operator==='!'){const b=B(n.argument);return '!'+(/^[\w.]+(\(.*\))?$/.test(b)&&n.argument.type!=='BinaryExpression'?b:'('+b+')')}if(n.operator==='typeof')return 'typeof_('+E(n.argument)+')';if(n.operator==='void')return 'null';if(n.operator==='delete')return '/*DELETE*/'+E(n.argument);if(n.operator==='~'&&n.argument.type==='UnaryExpression'&&n.argument.operator==='~')return '(int)('+E(n.argument.argument)+')';if(n.operator==='-'&&n.argument.type==='Literal')return '-'+E(n.argument);if(n.operator==='+')return 'num('+E(n.argument)+')';return n.operator+paren(n.argument,E(n.argument))}
 case 'UpdateExpression':return n.prefix?n.operator+E(n.argument):E(n.argument)+n.operator;
 case 'BinaryExpression':{let op=n.operator;if(op==='===')op='==';if(op==='!==')op='!=';
  if(op==='|'&&n.right.type==='Literal'&&n.right.value===0)return '((int)('+E(n.left)+'))';
  if((op==='=='||op==='!=')&&(n.right.type==='Identifier'&&n.right.name==='undefined'||n.right.type==='Literal'&&n.right.value===null)&&n.left.type==='Identifier'&&vt(n.left.name)==='float')return (op==='=='?'':'!')+'float.IsNaN('+n.left.name+')';
  if(op==='in')return 'In('+E(n.left)+','+E(n.right)+')';
  if(op==='instanceof')return '('+E(n.left)+' is '+E(n.right)+')';
  let L=E(n.left),R=E(n.right);if((op==='=='||op==='!=')){const ck=(a,b)=>a.type==='MemberExpression'&&!a.computed&&/^(kind|role)$/.test(a.property.name)&&b.type==='Literal'&&typeof b.value==='string'&&b.value.length===1;if(ck(n.left,n.right))R="'"+n.right.value+"'";if(ck(n.right,n.left))L="'"+n.left.value+"'";}
  if(op==='/'){if(n.right.type==='Literal'&&typeof n.right.value==='number'&&!/f$/.test(R))R=R+'f';else if(n.left.type==='Literal'&&typeof n.left.value==='number'&&!/f$/.test(L))L=L+'f';else L='(float)'+paren(n.left,L)}
  if(op==='**')return 'Mathf.Pow('+L+','+R+')';
  return wrapB(n.left,L,n)+' '+op+' '+wrapB(n.right,R,n,true)}
 case 'LogicalExpression':{if(ctx==='bool')return B(n);if(n.operator==='??')return '('+E(n.left)+' ?? '+E(n.right)+')';
  if(n.operator==='||'){if(isBoolish(n.left)&&isBoolish(n.right))return '('+E(n.left)+' || '+E(n.right)+')';return 'or('+E(n.left)+','+E(n.right)+')'}
  if(isBoolish(n.right)||n.right.type==='Literal'&&typeof n.right.value==='boolean')return '('+B(n.left)+' && '+B(n.right)+')';return 'and('+E(n.left)+','+E(n.right)+')'}
 case 'ConditionalExpression':return '('+B(n.test)+' ? '+E(n.consequent)+' : '+E(n.alternate)+')';
 case 'AssignmentExpression':{let op=n.operator;if(op==='||='||op==='&&='||op==='??=')return '/*'+op+'*/'+E(n.left)+'='+E(n.right);if(op==='/='&&n.right.type==='Literal'&&Number.isInteger(n.right.value))return E(n.left)+'/='+E(n.right)+'f';return E(n.left)+op+E(n.right)}
 case 'SequenceExpression':return n.expressions.map(e=>E(e)).join(', ');
 case 'MemberExpression':{
  if(n.object.type==='Identifier'&&n.object.name==='Math'&&!n.computed){if(n.property.name==='PI')return 'PI';return 'Math.'+n.property.name}
  const o=E(n.object);if(n.computed){const pr=n.property;let ps=E(pr);if(pr.type==='BinaryExpression'||pr.type==='CallExpression'&&!/^(String|str)$/.test(pr.callee.name||'')||pr.type==='ConditionalExpression'&&pr.consequent.type!=='Literal')ps='(int)('+ps+')';else if(pr.type==='MemberExpression'&&!pr.computed&&/^(tier|i|idx|n|ri|lvl|level|k|j)$/.test(pr.property.name))ps='(int)'+ps;return paren(n.object,o)+'['+ps+']'}
  const p=n.property.name;if(p==='length')return 'len('+o+')';if(p==='width'&&n.object.type==='CallExpression'&&n.object.callee.property&&n.object.callee.property.name==='measureText')return o;
  return paren(n.object,o)+'.'+(PROPMAP[p]||(KW.has(p)?'@'+p:p))}
 case 'ChainExpression':return E(n.expression).replace(/\./,'?.');
 case 'CallExpression':{const cal=n.callee;const args=n.arguments.map(a=>a.type==='SpreadElement'?'/*...*/'+E(a.argument):(a.type==='FunctionExpression'||a.type==='ArrowFunctionExpression')?fnExpr(a):E(a));
  if(cal.type==='MemberExpression'&&!cal.computed){const on=cal.object,m=cal.property.name;
   if(on.type==='Identifier'&&on.name==='Math'){if(m==='random')return 'random()';return (MATH[m]||'Math.'+m)+'('+args.join(',')+')'}
   if(on.type==='Identifier'&&on.name==='performance'&&m==='now')return 'now()';if(on.type==='Identifier'&&on.name==='Date'&&m==='now')return 'dateNow()';if(on.type==='Identifier'&&on.name==='Object'){return 'Obj_'+m+'('+args.join(',')+')'}
   if(on.type==='Identifier'&&on.name==='JSON'){return 'Json.'+(m==='stringify'?'Write':'Parse')+'('+args.join(',')+')'}
   if(on.type==='Identifier'&&on.name==='Array'&&m==='isArray')return '('+args[0]+' is System.Collections.IList)';
   const o=E(on);
   if(m==='forEach')return 'each('+o+','+args.join(',')+')';
   if(m==='toFixed')return 'toFixed('+o+','+(args[0]||'0')+')';
   if(m==='join')return 'string.Join('+(args[0]||'","')+','+o+')';
   if(m==='slice')return 'slice('+o+(args.length?','+args.join(','):'')+')';
   if(m==='split')return 'split('+o+','+args.join(',')+')';
   if(m==='apply'&&n.arguments[1]&&n.arguments[1].name==='arguments')return o+'('+CURP.join(',')+')';if(m==='call'||m==='apply')return '/*'+m+'*/'+o+'('+args.slice(1).join(',')+')';
   if(m==='charAt')return o+'[(int)('+args[0]+')].ToString()';
   if(m==='toString')return 'str('+o+')';
   if(m==='pop')return 'pop('+o+')';
   if(m==='shift')return 'shift('+o+')';
   if(m==='replace')return 'replace('+o+','+args.join(',')+')';
   if(m==='keys'&&on.type==='Identifier'&&on.name==='Object')return 'keys('+args[0]+')';
   return paren(on,o)+'.'+(METH[m]||m)+'('+args.join(',')+')'}
  if(cal.type==='Identifier'){const f=cal.name;if(f==='parseInt')return 'parseInt('+args[0]+')';if(f==='parseFloat'||f==='Number')return 'num('+args[0]+')';if(f==='String')return 'str('+args[0]+')';if(f==='isNaN')return 'float.IsNaN('+args[0]+')';if(f==='Boolean')return 'T('+args[0]+')';
   const f2=RENAME[f];const sg=SIGS[f];if(f2)return f2+'('+args.join(',')+')';if(sg&&sg.p)sg.p.forEach((t,i)=>{if(args[i]===undefined)return;if(t==='bool'&&!isBoolish(n.arguments[i]))args[i]='T('+args[i]+')'});
   if(sg&&sg.p&&sg.p.length<args.length&&!sg.va)args.length=sg.p.length;
   let fq=f;if(!LOCALS.has(f)&&!GENF.has(f)){if(GI.has(f))fq='G.'+f;else if(GST.has(f))fq='Game.'+f}
   return fq+'('+args.join(',')+')'}
  return '/*CALL*/'+E(cal)+'('+args.join(',')+')'}
 case 'NewExpression':{const f=E(n.callee);const args=n.arguments.map(a=>E(a));if(f==='Array')return 'new float['+args[0]+']';if(f==='Set')return 'new HashSet<object>('+args.join(',')+')';if(f==='Map')return 'new Dictionary<object,object>()';return 'new '+f+'('+args.join(',')+')'}
 case 'ArrowFunctionExpression':case 'FunctionExpression':return fnExpr(n);
 case 'SpreadElement':return '/*SPREAD*/'+E(n.argument);
 default:return '/*?'+n.type+'*/';
 }
}
function wrapB(sub,s,parent,right){ // parenthesize by precedence
 const P={'||':1,'&&':2,'|':3,'^':4,'&':5,'==':6,'!=':6,'===':6,'!==':6,'<':7,'>':7,'<=':7,'>=':7,'instanceof':7,'in':7,'<<':8,'>>':8,'>>>':8,'+':9,'-':9,'*':10,'/':10,'%':10,'**':11};
 if(sub.type==='BinaryExpression'||sub.type==='LogicalExpression'){const a=P[sub.operator]||0,b=P[parent.operator]||0;if(a<b||(right&&a===b))return '('+s+')'}
 if(sub.type==='ConditionalExpression'||sub.type==='AssignmentExpression'||sub.type==='SequenceExpression')return '('+s+')';
 return s}
function fnExpr(n){let pre='';const ps=n.params.map((p,i)=>{if(p.type==='Identifier')return p.name;if(p.type==='AssignmentPattern')return p.left.name;if(p.type==='ArrayPattern'&&p.elements.length===1){pre+='var '+p.elements[0].name+'=_p'+i+'[0];';return '_p'+i}if(p.type==='ArrayPattern'){pre+='var ('+p.elements.map(e=>e?e.name:'_').join(',')+')=_p'+i+';';return '_p'+i}if(p.type==='ObjectPattern'){p.properties.forEach(q=>pre+='var '+q.value.name+'=_p'+i+'.'+q.key.name+';');return '_p'+i}return '_'});
 if(pre&&n.body.type!=='BlockStatement')return '('+ps.join(',')+')=>{'+pre+(/Call|Assign|Update/.test(n.body.type)?'':'return ')+E(n.body)+';}';
 if(n.body.type!=='BlockStatement')return '('+ps.join(',')+')=>'+E(n.body);
 return '('+ps.join(',')+')=>{'+pre+n.body.body.map(S).join('')+'}'}
function declType(d,isFor){const i=d.init;if(!i)return (SIGS.__var&&SIGS.__var[d.id.name])||'float';
 if(i.type==='Literal'&&typeof i.value==='number')return isFor&&Number.isInteger(i.value)?'int':'float';
 if(i.type==='UnaryExpression'&&i.operator==='-'&&i.argument.type==='Literal')return isFor?'int':'float';
 if(i.type==='Literal'&&i.value===null)return 'object';
 if(i.type==='ArrowFunctionExpression'||i.type==='FunctionExpression')return 'FN';
 return 'var'}
let DN=0;function V(d,isFor){if(d.id.type==='ArrayPattern')return 'var ('+d.id.elements.map(e=>e?e.name:'_').join(',')+')='+E(d.init);if(d.id.type==='ObjectPattern'){const tn='_d'+(DN++);return 'var '+tn+'='+E(d.init)+';'+d.id.properties.map(p=>'var '+p.value.name+'='+tn+'.'+p.key.name).join(';')}
 let t=declType(d,isFor);const nm=d.id.name;
 if(t==='FN'){return localFn(nm,d.init)}
 if(SIGS.__var&&SIGS.__var[nm])t=SIGS.__var[nm];
 return t+' '+(KW.has(nm)?'@'+nm:nm)+(d.init?'='+E(d.init):(t==='float'?'=0':t==='string'?'=null':t==='bool'?'=false':'=default'))}
function localFn(nm,f){const sg=SIGS[nm]||{};const inf=paramTypes(nm,f);SCOPE.push({});const ps=f.params.map((p,i)=>{let pn=p.type==='AssignmentPattern'?p.left.name:p.name;if(KW.has(pn))pn='@'+pn;const t=(sg.p&&sg.p[i])||inf[i];SCOPE[SCOPE.length-1][pn]=t;let def='';if(p.type==='AssignmentPattern')def='='+E(p.right);else if(CALLS[nm]&&CALLS[nm].minArgs<=i)def=t==='float'?'=float.NaN':t==='bool'?'=false':'=null';return t+' '+pn+def});
 const r=sg.r||retType(f);const _cr=CURRET;CURRET=r;const body=f.body.type==='BlockStatement'?'{'+f.body.body.map(S).join('')+'}':(r==='void'?'{'+E(f.body)+';}':'=>'+E(f.body)+';');SCOPE.pop();CURRET=_cr;
 return r+' '+nm+'('+ps.join(',')+')'+body}
let ALIAS=null,CURRET='void';function retType(f){GRADV=new Set();(function w(n){if(!n||typeof n!=='object')return;if(n.type==='VariableDeclarator'&&n.init&&n.init.type==='CallExpression'&&n.init.callee.property&&/create\w*Gradient/.test(n.init.callee.property.name))GRADV.add(n.id.name);for(const k in n)if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])})(f.body);if(f.body.type!=='BlockStatement'){const b=f.body;return isBoolish(b)?'bool':(b.type==='Literal'&&typeof b.value==='string'||b.type==='TemplateLiteral')?'string':'float'}
 let r='void';(function w(n){if(!n||typeof n!=='object')return;if(n.type==='FunctionExpression'||n.type==='ArrowFunctionExpression'||n.type==='FunctionDeclaration')return;if(n.type==='ReturnStatement'&&n.argument&&!(n.argument.type==='CallExpression'&&(n.argument.callee.type==='Identifier'&&ALIAS&&n.argument.callee.name===ALIAS||n.argument.callee.type==='MemberExpression'&&n.argument.callee.object.name===ALIAS))){const a=n.argument;let t=isBoolish(a)?'bool':(a.type==='Literal'&&typeof a.value==='string'||a.type==='TemplateLiteral')?'string':(a.type==='ObjectExpression')?'JO':(a.type==='Identifier'&&GRADV.has(a.name))?'Grad':(a.type==='Literal'&&a.value===null)?null:'float';if(t&&(r==='void'||r==='float'))r=t}for(const k in n){if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])}})(f.body);return r}
function S(n){
 switch(n.type){
 case 'ExpressionStatement':return E(n.expression)+';';
 case 'VariableDeclaration':return n.declarations.map(d=>{const v=V(d);return d.init&&/Function/.test(d.init.type)?v:v+';'}).join('');
 case 'BlockStatement':return '{'+n.body.map(S).join('')+'}';
 case 'IfStatement':return 'if('+B(n.test)+')'+Sb(n.consequent)+(n.alternate?'else '+Sb(n.alternate):'');
 case 'ForStatement':{let init='';if(n.init){if(n.init.type==='VariableDeclaration'){const ds=n.init.declarations;let t=declType(ds[0],true);if(t==='int'&&n.update&&!(n.update.type==='UpdateExpression'||(n.update.type==='AssignmentExpression'&&n.update.right.type==='Literal'&&Number.isInteger(n.update.right.value))))t='float';init=(t==='var'?'var':t)+' '+ds.map(d=>d.id.name+'='+E(d.init)).join(',')}else init=E(n.init)}return 'for('+init+';'+(n.test?B(n.test):'')+';'+(n.update?E(n.update):'')+')'+Sb(n.body)}
 case 'ForOfStatement':{const l=n.left.type==='VariableDeclaration'?n.left.declarations[0].id:n.left;if(l.type==='ArrayPattern')return 'foreach(var ('+l.elements.map(e=>e?e.name:'_').join(',')+') in '+E(n.right)+')'+Sb(n.body);if(l.type!=='Identifier')return 'foreach(var _it in '+E(n.right)+'){/*DESTRUCT*/'+Sb(n.body)+'}';return 'foreach(var '+l.name+' in '+E(n.right)+')'+Sb(n.body)}
 case 'ForInStatement':{const l=n.left.type==='VariableDeclaration'?n.left.declarations[0].id.name:n.left.name;return 'foreach(var '+l+' in keys('+E(n.right)+'))'+Sb(n.body)}
 case 'WhileStatement':return 'while('+B(n.test)+')'+Sb(n.body);
 case 'DoWhileStatement':return 'do'+Sb(n.body)+'while('+B(n.test)+');';
 case 'ReturnStatement':if(n.argument&&CURRET==='void')return /Call|Assign|Update/.test(n.argument.type)?'{'+E(n.argument)+';return;}':'return;';return 'return'+(n.argument?' '+E(n.argument):'')+';';
 case 'BreakStatement':return 'break;';case 'ContinueStatement':return 'continue;';
 case 'EmptyStatement':return ';';
 case 'FunctionDeclaration':return localFn(n.id.name,n);
 case 'SwitchStatement':return 'switch('+E(n.discriminant)+'){'+n.cases.map(c=>(c.test?'case '+E(c.test)+':':'default:')+'{'+c.consequent.map(S).join('')+'}').join('')+'}';
 case 'TryStatement':return 'try'+S(n.block)+(n.handler?'catch(System.Exception '+(n.handler.param?n.handler.param.name:'_e')+')'+S(n.handler.body):'')+(n.finalizer?'finally'+S(n.finalizer):'');
 case 'ThrowStatement':return 'throw new System.Exception(str('+E(n.argument)+'));';
 case 'LabeledStatement':return n.label.name+':'+S(n.body);
 default:return '/*?'+n.type+'*/';
 }
}
function Sb(n){return n.type==='BlockStatement'?S(n):'{'+S(n)+'}'}
function method(name,f,cname){const sg=SIGS[name]||{};LOCALS=collectLocals(f);CURP=f.params.map(p=>p.type==='AssignmentPattern'?p.left.name:p.name);const inf=paramTypes(name,f);SCOPE.push({});
 const ps=f.params.map((p,i)=>{let pn=p.type==='AssignmentPattern'?p.left.name:p.name;if(KW.has(pn))pn='@'+pn;const t=(sg.p&&sg.p[i])||inf[i];SCOPE[SCOPE.length-1][pn]=t;let def='';
  if(p.type==='AssignmentPattern')def='='+E(p.right);else if((sg.opt!==undefined&&i>=sg.opt)||(sg.opt===undefined&&CALLS[name]&&CALLS[name].minArgs<=i))def=t==='float'?'=float.NaN':t==='bool'?'=false':t==='int'?'=0':'=null';return t+' '+pn+def});
 const r=sg.r||retType(f);CURRET=r;const st=spec.instance?'public ':'public static ';
 const res='        '+st+r+' '+cname+'('+ps.join(', ')+')\n        {\n'+(f.body.type==='BlockStatement'?f.body.body.map(S).join('\n'):'return '+E(f.body)+';')+'\n        }\n';SCOPE.pop();return res}
const CALLS={};
function collectCalls(root){(function w(n){if(!n||typeof n!=='object')return;if(Array.isArray(n)){n.forEach(w);return}
 if(n.type==='CallExpression'&&n.callee.type==='Identifier'){const c=CALLS[n.callee.name]||(CALLS[n.callee.name]={minArgs:99,types:[]});c.minArgs=Math.min(c.minArgs,n.arguments.length);n.arguments.forEach((a,i)=>{const t=litType(a);if(t)(c.types[i]=c.types[i]||new Set()).add(t)})}
 for(const k in n)if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])})(root)}
function litType(a){if(a.type==='Literal'&&typeof a.value==='string'||a.type==='TemplateLiteral')return 'string';if(a.type==='Literal'&&typeof a.value==='number')return 'float';if(a.type==='UnaryExpression'&&a.operator==='-')return 'float';if(a.type==='ArrayExpression')return a.elements.length&&a.elements.every(e=>e&&NUMISH(e))?'float[]':'arr';if(a.type==='ArrowFunctionExpression'||a.type==='FunctionExpression')return a.params.length?'Action<float>':'Action';if(a.type==='Literal'&&typeof a.value==='boolean')return 'bool';if(a.type==='BinaryExpression'&&BOOLOPS.has(a.operator))return 'bool';return null}
function membersOf(f,pn){const S=new Set();(function w(n){if(!n||typeof n!=='object')return;if(Array.isArray(n)){n.forEach(w);return}if(n.type==='MemberExpression'&&!n.computed&&n.object.type==='Identifier'&&n.object.name===pn)S.add(n.property.name);for(const k in n)if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])})(f.body);return S}
const CHP=new Set(['skin','hair','col2','eye','fx','msStage','skinId','nick','sur','title','pas','abil','pow','base','noItems']),ENTP=new Set(['x','y','face','state','ch','moving','hp','stun','carry','bot','ai','kind','r','invis','cocoon']);
function usesMember(f,pn){let u=false;(function w(n){if(u||!n||typeof n!=='object')return;if(Array.isArray(n)){n.forEach(w);return}if(n.type==='MemberExpression'&&!n.computed&&n.object.type==='Identifier'&&n.object.name===pn&&n.property.name!=='length')u=true;for(const k in n)if(k!=='type'&&n[k]&&typeof n[k]==='object')w(n[k])})(f.body);return u}
function paramTypes(name,f){const c=CALLS[name];return f.params.map((p,i)=>{const pn=p.type==='AssignmentPattern'?p.left.name:p.name;let t=PT[pn];
  if(t&&/^(Surv|Killer|Ent|Ch|Gen)$/.test(t)&&/^(s|k|e|g|kk|sv)$/.test(pn)&&!usesMember(f,pn))t=null;
  if(c&&c.types[i]&&c.types[i].size===1){const ct=[...c.types[i]][0];if(ct!=='arr'&&!(t&&ct==='float'&&t!=='string'))t=t&&ct==='float'&&/^(string)$/.test(t)?t:(t&&!/^(float|string|bool)$/.test(t)?t:ct)}
  if(!t||t==='float'){const ms=membersOf(f,pn);if([...ms].some(m=>CHP.has(m))&&!ms.has('x'))t='Ch';else if([...ms].some(m=>ENTP.has(m)))t='Ent';}
  if(p.type==='AssignmentPattern')t=t||litType(p.right);return t||'float'})}
// collect
const fns=[];const layers={};
for(const fn of spec.files){const src=fs.readFileSync(SRC+fn,'utf8');const ast=acorn.parse(src,{ecmaVersion:2022,sourceType:'script'});
 for(const st of ast.body){
  if(st.type==='FunctionDeclaration')fns.push({name:st.id.name,f:st,file:fn});
  else if(st.type==='ExpressionStatement'&&st.expression.type==='AssignmentExpression'&&st.expression.left.type==='Identifier'&&/Function/.test(st.expression.right.type)){const nm=st.expression.left.name;for(let q=fns.length-1;q>=0;q--)if(fns[q].name===nm&&!fns[q].patch&&!fns[q].raw)fns.splice(q,1);fns.push({name:nm,f:st.expression.right,file:fn,redef:true});}
  else if(st.type==='BlockStatement'){ // patch block {const _x=fn; fn=function(){..._x(..)..}}
   const d=st.body[0];if(d&&d.type==='VariableDeclaration'&&d.declarations[0].init&&d.declarations[0].init.type==='Identifier'){const alias=d.declarations[0].id.name,target=d.declarations[0].init.name;
    for(const s2 of st.body.slice(1)){if(s2.type==='ExpressionStatement'&&s2.expression.type==='AssignmentExpression'&&s2.expression.left.name===target){fns.push({name:target,f:s2.expression.right,file:fn,patch:alias})}else fns.push({name:'__extra_'+target,raw:s2,file:fn})}}
   else fns.push({name:'__block',raw:st,file:fn})}
  else fns.push({name:'__top',raw:st,file:fn});
 }}
for(const x of fns)collectCalls(x.f||x.raw);
const want=spec.fns==='all'?null:new Set(spec.fns);const skip=new Set(spec.skip||[]);
const cnt={};let body='';const FINALSIG={};const PATCHED=new Set(fns.filter(x=>x.patch&&(!want||want.has(x.name))).map(x=>x.name));for(const x of fns)if(!x.raw)GENF.add(x.name);const tops=[];
for(const x of fns){if(skip.has(x.name))continue;
 if(x.raw){if(want&&!want.has(x.name)&&!(spec.tops&&x.name.startsWith('__')))continue;tops.push('// ['+x.file+'] '+S(x.raw).slice(0,4000));continue}
 if(want&&!want.has(x.name))continue;
 let cname=x.name;
 if(x.patch){const n=(cnt[x.name]||0)+1;cnt[x.name]=n;const prev=n===1?(spec.base&&spec.base[x.name]||x.name+'__0'):x.name+'__'+(n-1);
  ALIAS=x.patch;let m=method(x.name,x.f,x.name+'__'+n);ALIAS=null;{const mm=m.match(/public static (\S+) \w+\((.*)\)\n/);if(mm)FINALSIG[x.name]={r:mm[1],ps:mm[2].replace(/=[^,]*(,|$)/g,'$1'),as:mm[2].split(',').filter(Boolean).map(q=>q.trim().split(/\s+/)[1].split('=')[0]).join(',')}}m=m.replace(new RegExp('\\b'+x.patch+'\\b','g'),prev);body+='        // ['+x.file+'] patch '+n+'\n'+m;}
 else{if(PATCHED.has(x.name))cname=x.name+'__0';body+='        // ['+x.file+']'+(x.redef?' (redefined)':'')+'\n'+method(x.name,x.f,cname);}
}
let tail='';for(const k in cnt){tail+='        // final layer: '+k+' -> '+k+'__'+cnt[k]+'\n';if(FINALSIG[k])tail+='        public static '+FINALSIG[k].r+' '+k+'('+FINALSIG[k].ps+') '+(FINALSIG[k].r==='void'?'':'=> ')+(FINALSIG[k].r==='void'?'{ '+k+'__'+cnt[k]+'('+FINALSIG[k].as+'); }':k+'__'+cnt[k]+'('+FINALSIG[k].as+');')+'\n'}
const res='// AUTO-TRANSLATED from v4.0.1 JS ('+spec.files.join(', ')+') by tools/tx/tx.js, then hand-fixed. Numbers are the original ones.\n#pragma warning disable CS0162,CS0219,CS0168\nusing System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing UnityEngine;\nusing static WW.JS;\nusing static WW.M;\nusing static WW.TX;\nusing static WW.DB;\nnamespace WW\n{\n    public '+(spec.instance?'':'static ')+'partial class '+(spec.cls||'Dr')+'\n    {\n'+body+tail+(tops.length?'/* TOP-LEVEL (manual):\n'+tops.join('\n').replace(/\*\//g,'* /')+'\n*/\n':'')+'    }\n}\n';
let res2=res;for(const [a,b] of (spec.rep||[])){if(!res2.includes(a))console.log('REPLACE MISS:',a.slice(0,80));res2=res2.split(a).join(b)}fs.writeFileSync(spec.out,res2);console.log('wrote',spec.out,res.length,'fns',fns.filter(x=>!x.raw&&(!want||want.has(x.name))).length);
