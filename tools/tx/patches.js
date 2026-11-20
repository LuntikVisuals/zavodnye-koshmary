const acorn=require('acorn'),fs=require('fs');const order=require('./order.json');
const cs=new Set(fs.readFileSync('/tmp/cs_fns.txt','utf8').split('\n'));const defs={};const out={};
for(const f of order){const ast=acorn.parse(fs.readFileSync('/workspace/horror-src/'+f,'utf8'),{ecmaVersion:2022,locations:true});
for(const st of ast.body){if(st.type==='FunctionDeclaration')defs[st.id.name]=f;
 if(st.type==='BlockStatement'){const d=st.body[0];if(d&&d.type==='VariableDeclaration'&&d.declarations[0].init&&d.declarations[0].init.type==='Identifier'){const t=d.declarations[0].init.name;(out[t]=out[t]||[]).push(f+':'+st.loc?.start?.line)}}}}
const ported=Object.keys(out).filter(t=>cs.has(t));
console.log('patched targets that are hand-ported:',ported.length);for(const t of ported)console.log(t,'(def '+defs[t]+')',out[t].join(' '))
