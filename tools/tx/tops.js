const acorn=require('acorn'),fs=require('fs');const order=require('./order.json');
let n=0,kinds={};for(const f of order){const ast=acorn.parse(fs.readFileSync('/workspace/horror-src/'+f,'utf8'),{ecmaVersion:2022});
for(const st of ast.body){let k=st.type;if(k==='VariableDeclaration'){const i=st.declarations[0].init;k='const:'+(i?i.type:'none')}if(k==='ExpressionStatement')k='expr:'+st.expression.type+(st.expression.type==='CallExpression'?':'+(st.expression.callee.name||st.expression.callee.property?.name):'');
if(k==='BlockStatement'){const d=st.body[0];k='block:'+(d&&d.type==='VariableDeclaration'&&d.declarations[0].init&&d.declarations[0].init.type==='Identifier'?'patch':'other')}
kinds[k]=(kinds[k]||0)+1}}
console.log(Object.entries(kinds).sort((a,b)=>b[1]-a[1]).map(x=>x.join(':')).join('\n'))
