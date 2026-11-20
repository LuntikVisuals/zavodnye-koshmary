// whole-program structural type inference for object literals / properties (property-name keyed, like the JS code base uses names consistently)
const acorn=require('acorn'),fs=require('fs');
const VOTE={},KEYS={},PUSH={};const MAPS=new Set(),COMPUTED=new Set();
const CLASSMAP={G:'Game',fx_e:'Fx',msgs_e:'Msg',noises_e:'Noise',scratches_e:'Scratch',traps_e:'Trap',decoys_e:'Decoy',items_e:'Item',gens_e:'Gen',gates_e:'Gate',hides_e:'Hide',vents_e:'Vent',notes_e:'Note',jump:'Jump',stats:'Stats',act:'Act',chan:'Chan',ai:'AI',item:'ItemSlot',search:'Search',surv_e:'Surv',killers_e:'Killer',mkSurv_r:'Surv',mkKiller_r:'Killer'};
const ENTN=/^(s|k|kk|you|V|Y|tgt|best|target|killer|surv|sv|by|src|o|e|helper|partner|carry|victim|hunter|owner)$/;
const FORCE={x:'float',y:'float',t:'float',r:'float',a:'float',id:'string',type:'string',col:'string',name:'string',state:'string',text:'string',kind:'string',ch:'Ch'};
function cls(p){return CLASSMAP[p]||('O_'+p)}
function vote(p,t){if(!t)return;(VOTE[p]=VOTE[p]||{});VOTE[p][t]=(VOTE[p][t]||0)+1}
function typeOf(v,clsName){if(!v)return null;switch(v.type){
 case 'Literal':return typeof v.value==='number'?'float':typeof v.value==='string'?'string':typeof v.value==='boolean'?'bool':null;
 case 'TemplateLiteral':return 'string';
 case 'BinaryExpression':if(['==','!=','===','!==','<','>','<=','>=','in','instanceof'].includes(v.operator))return 'bool';if(v.operator==='+'){const a=typeOf(v.left),b=typeOf(v.right);if(a==='string'||b==='string')return 'string';return a==='float'||b==='float'?'float':null}return 'float';
 case 'UnaryExpression':return v.operator==='!'?'bool':v.operator==='typeof'?'string':'float';
 case 'UpdateExpression':return 'float';
 case 'LogicalExpression':return typeOf(v.right,clsName)||typeOf(v.left,clsName);
 case 'ConditionalExpression':return typeOf(v.consequent,clsName)||typeOf(v.alternate,clsName);
 case 'ObjectExpression':regObj(clsName,v);return clsName;
 case 'ArrayExpression':{if(!v.elements.length)return 'List<?>';const t=typeOf(v.elements[0],clsName+'_e');for(const e of v.elements.slice(1))typeOf(e,clsName+'_e');return t?'List<'+t+'>':'List<object>'}
 case 'CallExpression':{const c=v.callee;if(c.type==='MemberExpression'&&!c.computed){const pn=c.property.name;if(/^(getElementById|createElement|querySelector|closest)$/.test(pn))return 'El';if(pn==='querySelectorAll')return 'List<El>';if(pn==='getContext')return 'Cv';if(pn==='getTime'||(c.object.name==='Date'&&/^(now|UTC)$/.test(pn)))return 'double'}if(c.type==='Identifier'&&(c.name==='$'||c.name==='el'))return 'El';if(c.type==='MemberExpression'&&c.object.name==='Math')return 'float';if(c.type==='MemberExpression'&&/^(toFixed|join|toUpperCase|slice|padStart|repeat|replace|trim)$/.test(c.property.name||''))return c.property.name==='slice'?null:'string';if(c.type==='Identifier'&&/^(rnd|clamp|lerp|dist|dxy|hypot|random|rint)$/.test(c.name))return 'float';if(c.type==='MemberExpression'&&c.property.name==='filter')return null;return null}
 case 'MemberExpression':if(!v.computed&&v.property.name!=='length')return '@'+v.property.name;if(!v.computed)return 'float';return null;
 case 'Identifier':if(ENTN.test(v.name))return 'Ent';if(/^(id|sid|kid|hid|col|name|txt|label|msg|title|tp|key)$|(Id|Col|Name)$/.test(v.name))return 'string';if(/^[A-Z][A-Z0-9_]+$/.test(v.name))return '@$'+v.name;if(v.name==='undefined')return null;return null;
 case 'NewExpression':if(v.callee.name==='Date')return 'JDate';return v.callee.name==='Set'?'HashSet<string>':v.callee.name==='Map'?'Dictionary<string,object>':null;
 case 'ArrowFunctionExpression':case 'FunctionExpression':return 'Delegate';
 default:return null}}
function regObj(c,o){const K=KEYS[c]=KEYS[c]||new Set();for(const p of o.properties){if(p.type!=='Property'||p.computed)continue;const k=p.key.name||p.key.value;K.add(k);const t=typeOf(p.value,cls(k));if(t)vote(k,t)}}
function scan(ast,fname){(function w(n,fn){if(!n||typeof n!=='object')return;if(Array.isArray(n)){n.forEach(x=>w(x,fn));return}
 if(n.type==='FunctionDeclaration')fn=n.id.name;
 if(n.type==='AssignmentExpression'&&n.left.type==='MemberExpression'&&!n.left.computed){const p=n.left.property.name;const t=n.operator==='='?typeOf(n.right,cls(p)):'float';if(n.operator==='+='&&typeOf(n.right)==='string')vote(p,'string');else vote(p,t)}
 if(n.type==='AssignmentExpression'&&n.left.type==='Identifier'&&n.left.name==='G'&&n.right.type==='ObjectExpression')regObj('Game',n.right);
 if(n.type==='ObjectExpression'&&!n.__seen){n.__seen=1}
 if(n.type==='ReturnStatement'&&n.argument&&n.argument.type==='ObjectExpression'&&fn)regObj(cls(fn+'_r'),n.argument);
 if(n.type==='VariableDeclarator'&&n.id.type==='Identifier'&&n.init&&n.init.type==='ObjectExpression'){const ps=n.init.properties;if(ps.length>=2&&ps.every(q=>q.type==='Property'&&q.value.type==='ObjectExpression')){MAPS.add(n.id.name);ps.forEach(q=>regObj(cls(n.id.name+'_e'),q.value))}else regObj(cls(n.id.name),n.init)}
 if(n.type==='VariableDeclarator'&&n.id.type==='Identifier'&&n.init)vote('$'+n.id.name,typeOf(n.init,cls(n.id.name)));
 if(n.type==='AssignmentExpression'&&n.left.type==='Identifier')vote('$'+n.left.name,typeOf(n.right,cls(n.left.name)));
 if(n.type==='MemberExpression'&&n.computed&&n.object.type==='Identifier')COMPUTED.add(n.object.name);
 if(n.type==='CallExpression'&&n.callee.type==='MemberExpression'&&n.callee.property.name==='push'&&n.callee.object.type==='MemberExpression'&&!n.callee.object.computed){const p=n.callee.object.property.name;const t=typeOf(n.arguments[0],cls(p+'_e'));if(t)(PUSH[p]=PUSH[p]||{})[t]=((PUSH[p]||{})[t]||0)+1}
 for(const k in n)if(k!=='type'&&k!=='__seen'&&n[k]&&typeof n[k]==='object')w(n[k],fn)})(ast,null)}
function best(o){let b=null,bv=-1;for(const k in o)if(o[k]>bv){b=k;bv=o[k]}return b}
const RS=new Set();function resolve(p){if(FORCE[p])return FORCE[p];if(RS.has(p))return null;RS.add(p);try{return resolve0(p)}finally{RS.delete(p)}}
function resolve0(p){const v0=VOTE[p];let v=null;if(v0){v={};for(const k in v0){let t=k;if(k[0]==='@'){t=resolve(k.slice(1));if(!t||t==='object')continue}v[t]=(v[t]||0)+v0[k]}}let t=v?best(Object.fromEntries(Object.entries(v).filter(([k])=>k!=='List<?>'))):null;
 if(!t&&v&&v['List<?>'])t='List<?>';
 if(t==='List<?>'||(!t&&PUSH[p])){const e=PUSH[p]?best(PUSH[p]):null;t='List<'+(e||'object')+'>'}
 if(t&&t.startsWith('List<O_')&&CLASSMAP[t.slice(7,-1).slice(2)])t='List<'+CLASSMAP[t.slice(7,-1).slice(2)]+'>';
 if(t==='Delegate')t='Delegate';if(t==='Delegate')return 'Delegate';return t||'object'}
module.exports={MAPS,COMPUTED,scan,resolve,KEYS,VOTE,PUSH,cls,CLASSMAP,typeOf};
if(require.main===module){const order=require('./order.json');for(const f of order)scan(acorn.parse(fs.readFileSync('/workspace/horror-src/'+f,'utf8'),{ecmaVersion:2022}),f);
 for(const p of process.argv.slice(2))console.log(p,resolve(p),JSON.stringify(VOTE[p]),KEYS['O_'+p]?[...KEYS['O_'+p]].join(','):'');console.log('classes',Object.keys(KEYS).length)}
