var out=[];function p(){out.push(Array.prototype.map.call(arguments,function(x){return typeof x==='string'?x:JSON.stringify(x)}).join(' '))}
// numbers & strings
p(0.1+0.2, 1/3, 1e21, 1e-7, -0, 5/0, -5/0, 0/0, 123456789012345680000, 2**53, (255).toString(16), (0.5).toString(2), (1.005).toFixed(2), (12.345).toFixed(1), (-1.5).toFixed(0), (0).toFixed(2));
p(String(1e21), String(-1e-7), String(1.5e300), (1234.5678).toFixed(2), (1e-10).toFixed(3), Number('  12  '), Number(''), Number('0x1f'), Number('1e3'), Number('abc'), parseInt('12px'), parseInt('0x10'), parseFloat('3.14abc'), parseFloat('.5'), parseInt('-7.9'));
p('a'+1+2, 1+2+'a', '5'*'2', '5'-2, true+1, null+1, undefined+1, [1,2]+'', {}+'', [] + [], '3'>'12', 3>'12', null==undefined, null===undefined, NaN==NaN, '1'==1, 0==false, ''==0, '0'==false);
p(7%3, -7%3, 7.5%2, 2**10, 1<<31, (1<<31)>>>0, -1>>>0, -1>>1, ~5, 5&3, 5|3, 5^3, 2**-1, Math.round(-0.5), Math.round(2.5), Math.round(-2.5), Math.max(), Math.min(1,'2',0.5), Math.max(1,NaN));
p(typeof null, typeof undefined, typeof 1, typeof 'a', typeof {}, typeof [], typeof p, typeof undeclaredThing, typeof Symbol());
// strings
var s='Привет, мир! hello';
p(s.length, s.toUpperCase(), s.slice(-5), s.substring(3,1), s.substr(-5,3), s.indexOf('мир'), s.split(' '), s.split(''), 'a,b,,c'.split(',',2), s.replace('l','L'), s.replaceAll('l','L'), s.charCodeAt(0), s.at(-1), '  x '.trim()+'|', 'ab'.padStart(5,'xy'), 'ab'.padEnd(5), 'ab'.repeat(3), 'abc'.includes('bc'), 'abc'.startsWith('b',1));
p('a-b_c d'.replace(/[-_ ]/g,'+'), 'x1y22z333'.match(/\d+/g), 'x1y22'.match(/(\w)(\d+)/), 'aaa'.replace(/a/g,function(m,i){return i}), 'John Smith'.replace(/(\w+)\s(\w+)/,'$2, $1'), 'a1b2'.split(/\d/), 'a1b2'.split(/(\d)/), /^\d+$/.test('123'), /^\d+$/.test('12a'), 'AbC'.toLowerCase(), 'x'.localeCompare('y'), [...'héllo😀'].length);
var re=/o/g; var m, idx=[]; while((m=re.exec('foo boo'))) idx.push(m.index); p(idx, re.lastIndex);
p('${x}'.length, `a${1+1}b${'c'}`, 'tab\there', JSON.stringify('q"\n\u0001'));
// arrays
var a=[3,1,10,2]; p(a.slice().sort(), a.slice().sort(function(x,y){return x-y}), a.map(function(x){return x*2}), a.filter(function(x){return x>2}), a.reduce(function(s,x){return s+x},0), a.indexOf(10), a.includes(2), a.join('-'), a.concat([5,[6]],7), a.reverse(), a);
var b=[1,2,3,4,5]; p(b.splice(1,2), b, b.splice(-1), b, b.splice(1,0,'x','y'), b, Array.from({length:3},function(_,i){return i*i}), Array(3).length, new Array(3).fill(0), [1,[2,[3,[4]]]].flat(2), Array.isArray([]), [..."abc"], [1,2,3].find(function(x){return x>1}), [1,2,3].findIndex(function(x){return x>5}));
var h=[1,,3]; p(h.length, h.map(function(x){return x*2}), Object.keys(h), h.join(), 1 in h);
var srt=[{n:'b',v:1},{n:'a',v:1},{n:'c',v:0}]; srt.sort(function(x,y){return x.v-y.v}); p(srt.map(function(o){return o.n}).join(''));
p([10,9,1,100].sort(), ['b',undefined,'a'].sort(), [1,2,3].some(function(x){return x>2}), [1,2,3].every(function(x){return x>0}), [3,4].entries().next(), Array.prototype.slice.call({0:'a',1:'b',length:2}));
// objects
var o={b:1,a:2,1:'x',0:'y'}; o.c=3; delete o.b; p(Object.keys(o), JSON.stringify(o), 'a' in o, o.hasOwnProperty('b'), Object.entries({x:1,y:[2]}), Object.assign({},{a:1},{b:2}), Object.values({q:1,w:2}));
var g={get x(){return this._x*2}, set x(v){this._x=v}, _x:1}; g.x=5; p(g.x, JSON.stringify(g));
var fr=Object.freeze({k:1}); fr.k=2; p(fr.k);
var dp={}; Object.defineProperty(dp,'z',{get:function(){return 42},enumerable:false}); p(dp.z, Object.keys(dp), JSON.stringify(dp));
p(JSON.stringify({a:[1,{b:undefined,c:null,d:function(){}}],e:NaN,f:new Date(0)}), JSON.stringify([undefined]), JSON.stringify({a:1,b:[1,2]},null,2), JSON.parse('{"x":[1,2,{"y":"z"}],"n":-1.5e3}').n, JSON.stringify(JSON.parse('{"__proto__":1,"b":true}')));
p(JSON.stringify({b:2,a:1},['a']), JSON.stringify({a:5},function(k,v){return typeof v==='number'?v*2:v}));
try{JSON.parse('{bad')}catch(e){p(e instanceof SyntaxError, e.name)}
// closures & scoping
var fns=[]; for(let i=0;i<3;i++){fns.push(function(){return i})} p(fns.map(function(f){return f()}));
var fns2=[]; for(var j=0;j<3;j++){fns2.push(function(){return j})} p(fns2.map(function(f){return f()}));
var fns3=[]; for(let i=0;i<4;i++){ if(i===1) continue; fns3.push(()=>i); } p(fns3.map(f=>f()));
var fns4=[]; for(const k of ['x','y']){fns4.push(()=>k)} p(fns4.map(f=>f()));
function counter(){var c=0;return {inc:function(){return ++c},get:()=>c}} var cc=counter(); cc.inc(); cc.inc(); p(cc.get());
function hoisted(){return inner(); function inner(){return 'hoisted-ok'}} p(hoisted());
var fact=function f(n){return n<=1?1:n*f(n-1)}; p(fact(10));
(function(){var x=1;{let x=2;p(x)}p(x)})();
function argsF(){return arguments.length+':'+Array.prototype.slice.call(arguments).join(',')} p(argsF(1,2,3), argsF());
function restF(a,...r){return a+'|'+r.join(',')} p(restF(1,2,3), restF());
function dflt(a,b){if(b===undefined)b=10;return a+b} p(dflt(1), dflt(1,2));
var [d1,,d3,...dr]=[1,2,3,4,5]; p(d1,d3,dr);
var {q1, q2:qq, ...qr}={q1:1,q2:2,q3:3,q4:4}; p(q1,qq,qr);
var sw=[];[1,2,3,4,'4'].forEach(function(v){switch(v){case 1:sw.push('one');case 2:sw.push('two');break;case 4:sw.push('four');break;default:sw.push('d')}}); p(sw);
// this & classes
var obj={n:'o',f:function(){return this.n},g:function(){return [1].map(()=>this.n)}}; p(obj.f(), obj.g(), obj.f.call({n:'z'}), obj.f.apply({n:'y'},[]), obj.f.bind({n:'b'})());
class A{constructor(x){this.x=x} get dbl(){return this.x*2} m(){return 'A'+this.x} static s(){return 'static'}}
class B extends A{constructor(x){super(x+1);this.y=1} m(){return 'B'+super.m()} toString(){return 'B!'}}
var bb=new B(1); p(bb.x, bb.dbl, bb.m(), B.s(), bb instanceof A, bb instanceof B, String(bb), ''+bb, Object.keys(bb), bb.constructor===B);
class E2 extends Error{constructor(m){super(m);this.name='E2'}} try{throw new E2('boom')}catch(e){p(e.message, e.name, e instanceof Error, e instanceof E2, String(e))}
function Old(v){this.v=v} Old.prototype.get=function(){return this.v}; p(new Old(7).get(), new Old(1) instanceof Old);
class TL extends Array{constructor(){super();this.extra=1}} var tl=new TL(); tl.push(5); p(tl.length, tl[0], Array.isArray(tl), tl instanceof TL);
// exceptions
function thrower(){null.x} try{thrower()}catch(e){p(e instanceof TypeError)}
try{undefinedFn()}catch(e){p(e instanceof ReferenceError, e.name)}
var fin=[];function tf(){try{return 'r'}finally{fin.push('f')}} p(tf(), fin);
try{throw {code:5}}catch({code}){p(code)}
// Map/Set
var mp=new Map([[1,'a'],['1','b']]); mp.set(NaN,'n'); p(mp.get(1), mp.get('1'), mp.get(NaN), mp.size, [...mp.keys()], Array.from(mp.values()));
var st=new Set([1,2,2,3]); st.delete(2); st.add(4); p([...st], st.has(3), st.size);
var it=new Set([1,2,3]); var seen=[]; for(const v of it){seen.push(v); if(v===1){it.delete(2);it.add(9)}} p(seen);
// misc
p(isNaN('x'), isFinite('5'), Number.isInteger(5.0), encodeURIComponent('a b&ü'), decodeURIComponent('%D0%BF'), escape ? 1 : 0);
var cnt=0; var z = (cnt++, cnt++, cnt); p(z, cnt);
var und; p(und ?? 'dflt', 0 ?? 1, und?.x, null || 'or', 0 && 'and');
var u8=new Uint8Array([1,2,300]); var f32=new Float32Array(2); f32[0]=1.1; p(u8[2], u8.length, f32[0], Array.from(u8), new Int16Array(new Uint8Array([1,255]).buffer)[0]);
var lbl=[]; for(var i1=0;i1<3;i1++){for(var j1=0;j1<3;j1++){if(j1===1)break;lbl.push(i1+''+j1)}} p(lbl);
p(String(Symbol('d')), [1,2,3].toString(), String(null), String([1,[2,3]]), String({}), (123.456).toPrecision(4), (0.000123).toPrecision(2), Number.MAX_SAFE_INTEGER);
var ws=new WeakMap(); var key={}; ws.set(key,1); p(ws.get(key), ws.has({}));
var dt=new Date(2026,0,15,10,30); p(dt.getFullYear(), dt.getMonth(), dt.getDate(), dt.getHours(), new Date(Date.UTC(2020,1,29)).toISOString());
var pr=[]; Promise.resolve(1).then(function(v){pr.push(v);return v+1}).then(function(v){pr.push(v)}); new Promise(function(res,rej){rej('x')}).catch(function(e){pr.push('c'+e)});
var objKeysOrder={}; objKeysOrder.b=1; objKeysOrder[2]=1; objKeysOrder.a=1; objKeysOrder[1]=1; p(Object.keys(objKeysOrder)); for(var kk in objKeysOrder) pr.push(kk);
p(Math.floor(-1.5), Math.ceil(-1.5), Math.trunc(-1.7), Math.sign(-3), Math.abs(-2), Math.hypot(3,4), Math.atan2(1,1).toFixed(4), Math.sqrt(2).toFixed(6), (0.1*3).toFixed(20).length);
p([0,-0,NaN].indexOf(NaN), [NaN].includes(NaN), Object.is(-0,0), 1/(-0), [5,1,4].sort().reverse(), [3,2,1].sort(undefined));
var getterCls=new (class{get v(){return 'gv'}})(); p(getterCls.v);
p('done');
setTimeout(function(){},0);
function finish(){ return out.concat(pr).join('\n'); }
p(new Date(2020,0,2)-new Date(2020,0,1), typeof (new Date()+1), +new Date(5));
p(/^[\p{L}\p{N} _\-.]+$/u.test("Вася_1 x.y"), /^[\p{L}\p{N} _\-.]+$/u.test("a★"), /^[\p{L}\p{N} _\-.]+$/u.test("日本ā٣"));
p("ab😀c".match(/./gu).length, "ab😀c".match(/./g).length);
