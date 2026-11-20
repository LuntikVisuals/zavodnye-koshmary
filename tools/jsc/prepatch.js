// compile-time source patches (things the original does with runtime code generation)
const acorn = require('acorn');
module.exports = function (name, src) {
  if (name !== 'game') return src;
  // jm38: the game rewrites jmDraw's source with new Function(); do the same rewrite at compile time
  const marker = "(function(){try{const src=jmDraw.toString();";
  const i0 = src.indexOf(marker);
  if (i0 >= 0) {
    const ast = acorn.parse(src, { ecmaVersion: 'latest' });
    const fnNode = ast.body.find(n => n.type === 'FunctionDeclaration' && n.id.name === 'jmDraw');
    const fsrc = src.slice(fnNode.start, fnNode.end);
    const stmt = ast.body.find(n => n.start === i0);
    const a = fsrc.indexOf('// padlock through the stitched mouth'), b = fsrc.indexOf('// small plaque');
    let repl = '';
    if (a >= 0 && b >= 0) {
      const seg = fsrc.slice(a, b); const cut = seg.lastIndexOf('c.restore();'); const inner = seg.slice(0, cut);
      const ns = fsrc.slice(0, a) + 'jm38Mouth(c,C,t,()=>{' + inner + '});\n ' + seg.slice(cut) + fsrc.slice(b);
      repl = 'jmDraw=(' + ns + ');';
    } else throw new Error('jm38 markers not found');
    src = src.slice(0, stmt.start) + repl + src.slice(stmt.end);
  } else throw new Error('jm38 patch site not found');
  return src;
};
