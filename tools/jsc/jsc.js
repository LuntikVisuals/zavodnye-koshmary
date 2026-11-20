// WW JS -> C# compiler. Usage: node jsc.js out_dir name1=file1.js name2=file2.js ...
// Emits C# (namespace WWGen) running on the WWJS runtime with exact JS semantics.
'use strict';
const acorn = require('acorn'); const fs = require('fs'); const path = require('path');
const OUT = process.argv[2]; const inputs = process.argv.slice(3).map(a => { const i = a.indexOf('='); return { name: a.slice(0, i), file: a.slice(i + 1) }; });
const PATCHES = fs.existsSync(path.join(__dirname, 'prepatch.js')) ? require('./prepatch.js') : (n, s) => s;

// ---------------- naming ----------------
const CS_KW = new Set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while'.split(' '));
function san(n) { let s = n.replace(/[^A-Za-z0-9_]/g, c => c === '$' ? '_S' : '_u' + c.charCodeAt(0).toString(16)); if (/^[0-9]/.test(s)) s = '_' + s; return s; }
let uid = 0;
const keys = new Map(); // js key -> C# field
function KEY(k) { k = String(k); let f = keys.get(k); if (!f) { f = /^[A-Za-z_$][A-Za-z0-9_$]*$/.test(k) && k.length < 40 ? 'k_' + san(k) : 'k' + keys.size + '_' + san(k.slice(0, 12)); if ([...keys.values()].includes(f)) f += '_' + keys.size; keys.set(k, f); } return 'KG.' + f; }
const cells = new Map(); // global name -> C# field
function CELL(n) { let f = cells.get(n); if (!f) { f = 'c_' + san(n); cells.set(n, f); } return 'GL.' + f; }
function strLit(s) {
  let r = '"';
  for (let i = 0; i < s.length; i++) {
    const c = s.charCodeAt(i), ch = s[i];
    if (ch === '"') r += '\\"'; else if (ch === '\\') r += '\\\\'; else if (ch === '\n') r += '\\n'; else if (ch === '\r') r += '\\r'; else if (ch === '\t') r += '\\t';
    else if (c < 0x20 || c === 0x7f || (c >= 0xd800 && c <= 0xdfff) || c === 0x2028 || c === 0x2029 || c === 0xfeff || (c >= 0x80 && c < 0xa0)) r += '\\u' + c.toString(16).padStart(4, '0');
    else r += ch;
  }
  return r + '"';
}
function numLit(v) {
  if (Number.isNaN(v)) return 'V.NaN';
  if (v === Infinity) return '((V)double.PositiveInfinity)';
  if (Object.is(v, -0)) return '((V)(-0.0))';
  if (Number.isInteger(v) && Math.abs(v) < 2147483647) return v < 0 ? '((V)(' + v + '))' : '((V)' + v + ')';
  let s = String(v); if (!/[.eE]/.test(s)) s += '.0'; else if (/^[0-9]+e/.test(s)) s = s.replace('e', '.0e');
  return '((V)(' + s.replace('e+', 'e') + 'D))';
}

// ---------------- scopes ----------------
class Scope {
  constructor(kind, parent, fn) { this.kind = kind; this.parent = parent; this.fn = fn || (parent && parent.fn); this.b = new Map(); }
  declare(name, kind) {
    let b = this.b.get(name);
    if (b) { if (kind === 'function') b.kind = 'function'; return b; }
    const glob = this.kind === 'program';
    b = { name, kind, scope: this, cname: glob ? CELL(name) + '.v' : san(name) + '_' + (++uid), glob, captured: false, fn: this.fn };
    this.b.set(name, b); return b;
  }
  lookup(name) { for (let s = this; s; s = s.parent) { const b = s.b.get(name); if (b) return b; } return null; }
  varScope() { let s = this; while (s.kind !== 'function' && s.kind !== 'program') s = s.parent; return s; }
}
function patNames(p, out) {
  if (!p) return out;
  switch (p.type) {
    case 'Identifier': out.push(p.name); break;
    case 'ArrayPattern': p.elements.forEach(e => patNames(e, out)); break;
    case 'ObjectPattern': p.properties.forEach(pr => patNames(pr.type === 'RestElement' ? pr.argument : pr.value, out)); break;
    case 'AssignmentPattern': patNames(p.left, out); break;
    case 'RestElement': patNames(p.argument, out); break;
  }
  return out;
}
const isFn = n => n && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression' || n.type === 'ArrowFunctionExpression');
// pass 1: scopes + declarations
function declareAll(prog) {
  const ps = new Scope('program', null, prog); prog._scope = ps;
  function hoistVars(node, fs) { // var + nested-block function decls -> function scope
    (function w(n) {
      if (!n || typeof n !== 'object') return;
      if (Array.isArray(n)) { n.forEach(w); return; }
      if (isFn(n) || n.type === 'ClassDeclaration' || n.type === 'ClassExpression') return;
      if (n.type === 'VariableDeclaration' && n.kind === 'var') n.declarations.forEach(d => patNames(d.id, []).forEach(x => fs.declare(x, 'var')));
      for (const k in n) if (k !== '_scope' && n[k] && typeof n[k] === 'object' && k !== 'loc') w(n[k]);
    })(node);
  }
  function blockDecls(stmts, sc, isFnBody) {
    for (const st of stmts) {
      if (st.type === 'VariableDeclaration' && st.kind !== 'var') st.declarations.forEach(d => patNames(d.id, []).forEach(x => sc.declare(x, st.kind)));
      else if (st.type === 'ClassDeclaration') sc.declare(st.id.name, 'class');
      else if (st.type === 'FunctionDeclaration') { (isFnBody || sc.kind === 'program' ? sc : sc.varScope()).declare(st.id.name, 'function'); }
    }
  }
  function visitFn(fn, outer) {
    const fs = new Scope('function', outer, fn); fn._scope = fs;
    if (fn.type === 'FunctionExpression' && fn.id) { fs.declare(fn.id.name, 'selfname'); }
    fn.params.forEach(p => patNames(p, []).forEach(x => fs.declare(x, 'param')));
    if (fn.body.type === 'BlockStatement') { hoistVars(fn.body.body, fs); blockDecls(fn.body.body, fs, true); fn.body._scope = fs; visitList(fn.body.body, fs); }
    else visit(fn.body, fs);
    fn.params.forEach(p => visit(p, fs));
  }
  function visitList(l, sc) { for (const n of l) visit(n, sc); }
  function visit(n, sc) {
    if (!n || typeof n !== 'object') return;
    if (Array.isArray(n)) { n.forEach(x => visit(x, sc)); return; }
    switch (n.type) {
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': visitFn(n, sc); return;
      case 'BlockStatement': { if (n._scope) { visitList(n.body, n._scope); return; } const bs = new Scope('block', sc); n._scope = bs; blockDecls(n.body, bs, false); visitList(n.body, bs); return; }
      case 'ForStatement': case 'ForInStatement': case 'ForOfStatement': {
        const fsx = new Scope('block', sc); n._scope = fsx;
        const init = n.type === 'ForStatement' ? n.init : n.left;
        if (init && init.type === 'VariableDeclaration' && init.kind !== 'var') init.declarations.forEach(d => patNames(d.id, []).forEach(x => fsx.declare(x, init.kind)));
        for (const k of ['init', 'test', 'update', 'left', 'right', 'body']) if (n[k]) visit(n[k], fsx);
        return;
      }
      case 'CatchClause': { const cs = new Scope('block', sc); n._scope = cs; if (n.param) patNames(n.param, []).forEach(x => cs.declare(x, 'let')); if (n.param) visit(n.param, cs); n.body._scope = cs; blockDecls(n.body.body, cs, false); visitList(n.body.body, cs); return; }
      case 'SwitchStatement': { visit(n.discriminant, sc); const ss = new Scope('block', sc); n._scope = ss; n.cases.forEach(c => blockDecls(c.consequent, ss, false)); n.cases.forEach(c => { visit(c.test, ss); visitList(c.consequent, ss); }); return; }
      case 'ClassDeclaration': case 'ClassExpression': {
        const cs = new Scope('block', sc); n._scope = cs; if (n.type === 'ClassExpression' && n.id) cs.declare(n.id.name, 'class');
        visit(n.superClass, sc); n.body.body.forEach(m => { if (m.computed) visit(m.key, cs); visit(m.value, cs); }); return;
      }
    }
    for (const k in n) if (k !== '_scope' && k !== 'loc' && n[k] && typeof n[k] === 'object') visit(n[k], sc);
  }
  hoistVars(prog.body, ps); blockDecls(prog.body, ps, true); visitList(prog.body, ps);
  return ps;
}
// pass 2: resolve identifier references
function resolveAll(prog) {
  function ref(id, sc) { const b = sc.lookup(id.name); id._b = b; if (b && !b.glob && b.fn !== sc.fn) b.captured = true; }
  function walkPat(p, sc) { // binding pattern: identifiers are bindings, defaults are expressions
    if (!p) return;
    switch (p.type) {
      case 'Identifier': ref(p, sc); break;
      case 'ArrayPattern': p.elements.forEach(e => walkPat(e, sc)); break;
      case 'ObjectPattern': p.properties.forEach(pr => { if (pr.type === 'RestElement') walkPat(pr.argument, sc); else { if (pr.computed) w(pr.key, sc); walkPat(pr.value, sc); } }); break;
      case 'AssignmentPattern': walkPat(p.left, sc); w(p.right, sc); break;
      case 'RestElement': walkPat(p.argument, sc); break;
      default: w(p, sc); // member expression targets
    }
  }
  function w(n, sc) {
    if (!n || typeof n !== 'object') return;
    if (Array.isArray(n)) { n.forEach(x => w(x, sc)); return; }
    if (n._scope && n.type !== 'Program') sc = n._scope;
    switch (n.type) {
      case 'Identifier': ref(n, sc); return;
      case 'MemberExpression': w(n.object, sc); if (n.computed) w(n.property, sc); return;
      case 'Property': if (n.computed) w(n.key, sc); w(n.value, sc); return;
      case 'MethodDefinition': case 'PropertyDefinition': if (n.computed) w(n.key, sc); w(n.value, sc); return;
      case 'LabeledStatement': w(n.body, sc); return;
      case 'BreakStatement': case 'ContinueStatement': return;
      case 'VariableDeclarator': walkPat(n.id, sc); w(n.init, sc); return;
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': {
        const fs = n._scope; if (n.type === 'FunctionDeclaration') ref(n.id, sc.parent ? sc : sc); // id resolves in outer
        n.params.forEach(p => walkPat(p, fs)); w(n.body.type === 'BlockStatement' ? n.body.body : n.body, fs); return;
      }
      case 'ClassDeclaration': if (n.id) ref(n.id, sc.parent || sc); w(n.superClass, sc.parent || sc); n.body.body.forEach(m => w(m, sc)); return;
      case 'ClassExpression': if (n.id) ref(n.id, sc); w(n.superClass, sc.parent || sc); n.body.body.forEach(m => w(m, sc)); return;
      case 'CatchClause': if (n.param) walkPat(n.param, sc); w(n.body.body, sc); return;
      case 'AssignmentExpression': if (n.left.type === 'ArrayPattern' || n.left.type === 'ObjectPattern') walkPat(n.left, sc); else w(n.left, sc); w(n.right, sc); return;
      case 'ForInStatement': case 'ForOfStatement': if (n.left.type === 'VariableDeclaration') n.left.declarations.forEach(d => walkPat(d.id, sc)); else walkPat(n.left, sc); w(n.right, sc); w(n.body, sc); return;
    }
    for (const k in n) if (k !== '_scope' && k !== 'loc' && k !== '_b' && n[k] && typeof n[k] === 'object') w(n[k], sc);
  }
  w(prog.body, prog._scope);
}
// function facts: uses arguments / this
function fnFacts(fn) {
  if (fn._facts) return fn._facts;
  const f = { args: false, this: false, superRef: false };
  (function w(n) {
    if (!n || typeof n !== 'object') return;
    if (Array.isArray(n)) { n.forEach(w); return; }
    if (n !== fn && (n.type === 'FunctionDeclaration' || n.type === 'FunctionExpression')) return;
    if (n !== fn && n.type === 'ArrowFunctionExpression') { const g = fnFacts(n); if (g.args) f.args = true; if (g.this) f.this = true; return; }
    if (n.type === 'ClassDeclaration' || n.type === 'ClassExpression') { if (n.superClass) w(n.superClass); n.body.body.forEach(m => { if (m.computed) w(m.key); }); return; }
    if (n.type === 'Identifier' && n.name === 'arguments' && !n._b) f.args = true;
    if (n.type === 'ThisExpression') f.this = true;
    for (const k in n) if (k !== '_scope' && k !== 'loc' && k !== '_b' && n[k] && typeof n[k] === 'object') w(n[k]);
  })(fn.type === 'ArrowFunctionExpression' ? fn.body : fn.body);
  fn.params.forEach(p => { if (JSON.stringify(p, (k, v) => k === '_scope' || k === '_b' ? undefined : v).includes('"arguments"')) f.args = true; });
  return fn._facts = f;
}

// ---------------- emitter ----------------
let CTX = null; // current C# function context
function newCtx(fnNode, isArrow, thName, argsName) { return { fn: fnNode, isArrow, th: thName, args: argsName, temps: [], parent: CTX, cls: null }; }
function tmp() { const t = '_t' + (++uid); CTX.temps.push(t); return t; }
let curFile = '';
function lineDir(n) { if (process.env.NOLINE) return null; return n && n.loc ? `#line ${n.loc.start.line} "${curFile}"` : null; }

function E(n) { // expression -> C# of type V
  switch (n.type) {
    case 'Literal':
      if (n.regex) return `((V)R.Re(${strLit(n.regex.pattern)}, ${strLit(n.regex.flags)}))`;
      if (n.value === null) return 'V.Null';
      if (typeof n.value === 'string') return `((V)${strLit(n.value)})`;
      if (typeof n.value === 'number') return numLit(n.value);
      if (typeof n.value === 'boolean') return n.value ? 'V.True' : 'V.False';
      throw new Error('literal ' + n.raw);
    case 'Identifier': return IdRead(n);
    case 'ThisExpression': return thisRef();
    case 'TemplateLiteral': {
      const parts = [];
      n.quasis.forEach((q, i) => { if (q.value.cooked) parts.push(strLit(q.value.cooked)); if (i < n.expressions.length) parts.push(`R.ToStr(${E(n.expressions[i])})`); });
      return parts.length ? `((V)string.Concat(${parts.length === 1 ? parts[0] + ', ""' : parts.join(', ')}))` : '((V)"")';
    }
    case 'ArrayExpression': {
      if (n.elements.some(e => e && e.type === 'SpreadElement')) return `((V)R.ArrSpread(${n.elements.map(e => !e ? 'R.Bx(V.Hole)' : e.type === 'SpreadElement' ? `R.Sp(${E(e.argument)})` : `R.Bx(${E(e)})`).join(', ')}))`;
      return n.elements.length ? `((V)R.Arr(${n.elements.map(e => e ? E(e) : 'V.Hole').join(', ')}))` : '((V)R.Arr())';
    }
    case 'ObjectExpression': {
      let s = 'JsObject.New()';
      for (const p of n.properties) {
        if (p.type === 'SpreadElement') { s += `.PSpread(${E(p.argument)})`; continue; }
        const kk = propKey(p);
        if (p.kind === 'get') { s += `.PG(${kk.pk || `R.ToKey(${kk.expr})`}, ${Fn(p.value, 'get')})`; continue; }
        if (p.kind === 'set') { s += `.PS(${kk.pk || `R.ToKey(${kk.expr})`}, ${Fn(p.value, 'set')})`; continue; }
        if (!p.computed && kk.name === '__proto__' && !p.shorthand && !p.method) { s += `.PProto(${E(p.value)})`; continue; }
        const v = p.method ? Fn(p.value, kk.name || '') : (isFn(p.value) && !p.value.id ? Fn(p.value, kk.name || '') : E(p.value));
        s += kk.pk ? `.P(${kk.pk}, ${v})` : `.PD(${kk.expr}, ${v})`;
      }
      return `((V)${s})`;
    }
    case 'FunctionExpression': case 'ArrowFunctionExpression': return `((V)${Fn(n, n.id ? n.id.name : '')})`;
    case 'ClassExpression': return ClassExpr(n);
    case 'UnaryExpression': {
      const a = n.argument;
      switch (n.operator) {
        case '-': if (a.type === 'Literal' && typeof a.value === 'number') return numLit(-a.value); return `R.Neg(${E(a)})`;
        case '+': return `R.Pos(${E(a)})`;
        case '!': return `V.Bool(${C(n)})`;
        case '~': return `R.BitNot(${E(a)})`;
        case 'typeof': if (a.type === 'Identifier' && !a._b && !['undefined', 'NaN', 'Infinity'].includes(a.name)) return `((V)R.TypeOf(${CELL(a.name)}.TypeofGet()))`; return `((V)R.TypeOf(${E(a)}))`;
        case 'void': return `R.Void(${E(a)})`;
        case 'delete':
          if (a.type === 'MemberExpression') return a.computed ? `V.Bool(R.DelI(${E(a.object)}, ${E(a.property)}))` : `V.Bool(R.Del(${E(a.object)}, ${KEY(a.property.name)}))`;
          return 'V.True';
      }
      throw new Error('unary ' + n.operator);
    }
    case 'BinaryExpression': {
      const op = n.operator;
      const ar = { '+': 'Add', '-': 'Sub', '*': 'Mul', '/': 'Div', '%': 'Mod', '**': 'Pow', '&': 'BitAnd', '|': 'BitOr', '^': 'BitXor', '<<': 'Shl', '>>': 'Shr', '>>>': 'UShr' }[op];
      if (ar) return `R.${ar}(${E(n.left)}, ${E(n.right)})`;
      return `V.Bool(${C(n)})`;
    }
    case 'LogicalExpression': {
      const t = tmp(); const l = E(n.left), r = E(n.right);
      if (n.operator === '&&') return `(R.T(${t} = ${l}) ? ${r} : ${t})`;
      if (n.operator === '||') return `(R.T(${t} = ${l}) ? ${t} : ${r})`;
      return `((${t} = ${l}).IsNullish ? ${r} : ${t})`;
    }
    case 'ConditionalExpression': return `(${C(n.test)} ? ${E(n.consequent)} : ${E(n.alternate)})`;
    case 'SequenceExpression': { let s = E(n.expressions[n.expressions.length - 1]); for (let i = n.expressions.length - 2; i >= 0; i--) s = `R.Seq(${E(n.expressions[i])}, ${s})`; return s; }
    case 'AssignmentExpression': return Assign(n);
    case 'UpdateExpression': return Update(n);
    case 'MemberExpression': {
      if (n.object.type === 'Super') return `R.SuperGet(${superBase()}, ${n.computed ? `R.ToKey(${E(n.property)})` : KEY(n.property.name)}, ${thisRef()})`;
      if (!n.computed) return `R.Get(${E(n.object)}, ${KEY(n.property.name)})`;
      const p = n.property;
      if (p.type === 'Literal' && typeof p.value === 'string') return `R.Get(${E(n.object)}, ${KEY(p.value)})`;
      return `R.GetI(${E(n.object)}, ${E(p)})`;
    }
    case 'CallExpression': return Call(n);
    case 'NewExpression': { const a = Args(n.arguments); return a.spread ? `R.New(${E(n.callee)}, ${a.arr})` : `R.New(${E(n.callee)}${a.list.length ? ', ' + a.list.join(', ') : ''})`; }
    case 'ChainExpression': return Chain(n.expression);
    case '__raw': return n.code;
  }
  throw new Error('expr ' + n.type + ' at ' + (n.loc && n.loc.start.line));
}
function C(n) { // expression -> C# bool
  switch (n.type) {
    case 'UnaryExpression': if (n.operator === '!') return `!${C(n.argument)}`; break;
    case 'BinaryExpression': {
      const f = { '<': 'Lt', '>': 'Gt', '<=': 'Le', '>=': 'Ge', '===': 'SEq', '!==': 'SNe', '==': 'LEq', '!=': 'LNe', 'in': 'In', 'instanceof': 'InstOf' }[n.operator];
      if (f) {
        const L = n.left, Rr = n.right;
        if ((n.operator === '===' || n.operator === '!==') && (Rr.type === 'Identifier' && Rr.name === 'undefined' && !Rr._b)) return `${n.operator === '!==' ? '!' : ''}(${E(L)}).IsUndef`;
        if ((n.operator === '===' || n.operator === '!==') && (Rr.type === 'Literal' && Rr.value === null && !Rr.regex)) return `${n.operator === '!==' ? '!' : ''}(${E(L)}).IsNull`;
        if ((n.operator === '==' || n.operator === '!=') && ((Rr.type === 'Literal' && Rr.value === null && !Rr.regex) || (Rr.type === 'Identifier' && Rr.name === 'undefined' && !Rr._b))) return `${n.operator === '!=' ? '!' : ''}(${E(L)}).IsNullish`;
        return `R.${f}(${E(L)}, ${E(Rr)})`;
      }
      break;
    }
    case 'LogicalExpression': if (n.operator === '&&') return `(${C(n.left)} && ${C(n.right)})`; if (n.operator === '||') return `(${C(n.left)} || ${C(n.right)})`; break;
    case 'Literal': if (typeof n.value === 'boolean') return n.value ? 'true' : 'false'; break;
  }
  return `R.T(${E(n)})`;
}
function propKey(p) {
  if (p.computed) { if (p.key.type === 'Literal' && (typeof p.key.value === 'string' || typeof p.key.value === 'number')) return { pk: KEY(String(p.key.value)), name: String(p.key.value) }; return { expr: E(p.key) }; }
  if (p.key.type === 'Identifier') return { pk: KEY(p.key.name), name: p.key.name };
  if (p.key.type === 'Literal') return { pk: KEY(String(p.key.value)), name: String(p.key.value) };
  throw new Error('key');
}
function thisRef() { let c = CTX; while (c && c.isArrow) c = c.parent; return c && c.th ? c.th : 'Realm.GlobalV'; }
function argsRef() { let c = CTX; while (c && c.isArrow) c = c.parent; if (!c || !c.argsV) throw new Error('arguments outside function'); return c.argsV; }
function superBase() { let c = CTX; while (c && (c.isArrow || !c.home)) c = c.parent; if (!c) throw new Error('super outside method'); return c.home; }
function superParent() { let c = CTX; while (c && (c.isArrow || !c.parentCls)) c = c.parent; if (!c) throw new Error('super() outside ctor'); return c.parentCls; }
function IdRead(n) {
  const b = n._b;
  if (!b) {
    if (n.name === 'undefined') return 'V.Undef'; if (n.name === 'NaN') return 'V.NaN'; if (n.name === 'Infinity') return '((V)double.PositiveInfinity)';
    if (n.name === 'arguments') return argsRef();
    return `${CELL(n.name)}.Get()`;
  }
  return b.cname;
}
function IdWrite(n, val) { const b = n._b; if (!b) return `${CELL(n.name)}.Put(${val})`; return `(${b.cname} = ${val})`; }
function IdRef(n) { const b = n._b; if (!b) return null; return b.cname; } // assignable C# lvalue (null for undeclared globals)
const AOP = { '+=': 'Add', '-=': 'Sub', '*=': 'Mul', '/=': 'Div', '%=': 'Mod', '**=': 'Pow', '&=': 'BitAnd', '|=': 'BitOr', '^=': 'BitXor', '<<=': 'Shl', '>>=': 'Shr', '>>>=': 'UShr' };
function Assign(n) {
  const L = n.left, op = n.operator;
  if (L.type === 'ArrayPattern' || L.type === 'ObjectPattern') {
    const t = tmp(); const lines = []; Destructure(L, t, lines, 'assign');
    return `R.Seq(${t} = ${E(n.right)}, ((Func<V>)(() => { ${lines.join(' ')} return ${t}; }))())`;
  }
  if (op === '=') {
    if (L.type === 'Identifier') { const v = isFn(n.right) && !n.right.id ? `((V)${Fn(n.right, L.name)})` : E(n.right); return IdWrite(L, v); }
    if (L.type === 'MemberExpression') {
      if (!L.computed) return `R.Set(${E(L.object)}, ${KEY(L.property.name)}, ${E(n.right)})`;
      if (L.property.type === 'Literal' && typeof L.property.value === 'string') return `R.Set(${E(L.object)}, ${KEY(L.property.value)}, ${E(n.right)})`;
      return `R.SetI(${E(L.object)}, ${E(L.property)}, ${E(n.right)})`;
    }
  }
  if (op === '&&=' || op === '||=' || op === '??=') {
    const t = tmp(); const cur = E(L);
    const cond = op === '&&=' ? `R.T(${t} = ${cur})` : op === '||=' ? `!R.T(${t} = ${cur})` : `(${t} = ${cur}).IsNullish`;
    return `(${cond} ? ${Assign({ type: 'AssignmentExpression', operator: '=', left: L, right: n.right })} : ${t})`;
  }
  const f = AOP[op]; if (!f) throw new Error('assign op ' + op);
  if (L.type === 'Identifier') { const r = IdRef(L); if (r) return `(${r} = R.${f}(${r}, ${E(n.right)}))`; return `${CELL(L.name)}.Put(R.${f}(${CELL(L.name)}.Get(), ${E(n.right)}))`; }
  if (L.type === 'MemberExpression') {
    const o = simpleObj(L.object);
    if (!L.computed || (L.property.type === 'Literal' && typeof L.property.value === 'string')) {
      const k = KEY(L.computed ? L.property.value : L.property.name);
      return `R.Set(${o.init}, ${k}, R.${f}(R.Get(${o.ref}, ${k}), ${E(n.right)}))`;
    }
    const kt = tmp();
    return `R.SetI(${o.init}, ${kt} = ${E(L.property)}, R.${f}(R.GetI(${o.ref}, ${kt}), ${E(n.right)}))`;
  }
  throw new Error('assign target ' + L.type);
}
function simpleObj(o) { if (o.type === 'ThisExpression' || (o.type === 'Identifier' && o._b)) { const e = E(o); return { init: e, ref: e }; } const t = tmp(); return { init: `${t} = ${E(o)}`, ref: t }; }
function Update(n) {
  const d = n.operator === '++' ? '1' : '-1'; const A = n.argument;
  if (A.type === 'Identifier') { const r = IdRef(A); if (r) return `R.${n.prefix ? 'PreInc' : 'PostInc'}(ref ${r}, ${d})`; return `R.${n.prefix ? 'PreInc' : 'PostInc'}Cell(${CELL(A.name)}, ${d})`; }
  if (A.type === 'MemberExpression') {
    if (!A.computed) return `R.${n.prefix ? 'PreIncM' : 'PostIncM'}(${E(A.object)}, ${KEY(A.property.name)}, ${d})`;
    return `R.${n.prefix ? 'PreIncI' : 'PostIncI'}(${E(A.object)}, ${E(A.property)}, ${d})`;
  }
  throw new Error('update target');
}
function Args(args) {
  if (args.some(a => a.type === 'SpreadElement')) return { spread: true, arr: `R.ArgsSpread(${args.map(a => a.type === 'SpreadElement' ? `R.Sp(${E(a.argument)})` : `R.Bx(${E(a)})`).join(', ')})` };
  return { spread: false, list: args.map(a => E(a)) };
}
function Call(n) {
  const c = n.callee; const a = Args(n.arguments);
  if (c.type === 'Super') return a.spread ? `R.SuperCall(${superParent()}, ${thisRef()}, ${a.arr})` : `R.SuperCall(${superParent()}, ${thisRef()}${a.list.map(x => ', ' + x).join('')})`;
  if (c.type === 'MemberExpression') {
    if (c.object.type === 'Super') { const k = c.computed ? `R.ToKey(${E(c.property)})` : KEY(c.property.name); return a.spread ? `R.SuperCallM(${superBase()}, ${k}, ${thisRef()}, ${a.arr})` : `R.SuperCallM(${superBase()}, ${k}, ${thisRef()}${a.list.map(x => ', ' + x).join('')})`; }
    const o = E(c.object);
    let k = null;
    if (!c.computed) k = KEY(c.property.name); else if (c.property.type === 'Literal' && typeof c.property.value === 'string') k = KEY(c.property.value);
    if (k) { if (a.spread) return `R.CallMA(${o}, ${k}, ${a.arr})`; if (a.list.length <= 5) return `R.CallM(${o}, ${k}${a.list.map(x => ', ' + x).join('')})`; return `R.CallMN(${o}, ${k}, ${a.list.join(', ')})`; }
    if (a.spread) return `R.CallMI(${o}, ${E(c.property)}, ${a.arr})`;
    return `R.CallMI(${o}, ${E(c.property)}${a.list.map(x => ', ' + x).join('')})`;
  }
  const f = E(c);
  if (a.spread) return `R.CallA(${f}, V.Undef, ${a.arr})`;
  if (a.list.length <= 5) return `R.Call(${f}, V.Undef${a.list.map(x => ', ' + x).join('')})`;
  return `R.CallN(${f}, V.Undef, ${a.list.join(', ')})`;
}
function Chain(n) {
  const links = []; let b = n;
  while (b.type === 'MemberExpression' || b.type === 'CallExpression') { links.unshift(b); b = b.type === 'MemberExpression' ? b.object : b.callee; }
  let cur = E(b), recv = null, close = '';
  links.forEach((l, i) => {
    const nextIsCall = i + 1 < links.length && links[i + 1].type === 'CallExpression';
    if (l.optional) { const t = tmp(); close += ')'; cur = `((${t} = ${cur}).IsNullish ? V.Undef : `.concat('') + '\u0000' + t; }
    const head = cur.includes('\u0000') ? cur.split('\u0000') : null; let val = head ? head[1] : cur; const pre = head ? head[0] : '';
    if (l.type === 'MemberExpression') {
      const k = !l.computed ? KEY(l.property.name) : null;
      if (nextIsCall) { const t = tmp(); recv = t; val = `${t} = ${val}`; cur = pre + (k ? `R.Get(${recv}, ${k})` : `R.GetI(${recv}, ${E(l.property)})`).replace(recv, `(${val})`); }
      else { recv = null; cur = pre + (k ? `R.Get(${val}, ${k})` : `R.GetI(${val}, ${E(l.property)})`); }
    } else {
      const a = Args(l.arguments); const al = a.spread ? a.arr : `new V[] { ${a.list.join(', ')} }`;
      cur = pre + `R.CallA(${val}, ${recv || 'V.Undef'}, ${al})`; recv = null;
    }
  });
  return cur + close;
}
// destructuring of value held in C# expr `src` (a temp or local) into pattern; mode: 'decl' (bindings) or 'assign'
function Destructure(p, src, lines, mode) {
  switch (p.type) {
    case 'Identifier': lines.push(IdWrite(p, src).replace(/^\((.*)\)$/s, '$1') + ';'); return;
    case 'MemberExpression': lines.push(Assign({ type: 'AssignmentExpression', operator: '=', left: p, right: { type: '__raw', code: src } }) + ';'); return;
    case 'AssignmentPattern': { const t = tmp(); lines.push(`${t} = ${src}; if (${t}.IsUndef) ${t} = ${isFn(p.right) ? `(V)${Fn(p.right, p.left.name || '')}` : E(p.right)};`); Destructure(p.left, t, lines, mode); return; }
    case 'ArrayPattern': {
      const a = '_a' + (++uid); lines.push(`var ${a} = R.ToArr(${src});`);
      p.elements.forEach((e, i) => { if (!e) return; if (e.type === 'RestElement') Destructure(e.argument, `R.RestArr(${a}, ${i})`, lines, mode); else { const t = tmp(); lines.push(`${t} = ${a}.At(${i});`); Destructure(e, t, lines, mode); } });
      return;
    }
    case 'ObjectPattern': {
      const used = [];
      for (const pr of p.properties) {
        if (pr.type === 'RestElement') { Destructure(pr.argument, `R.RestObj(${src}${used.map(k => ', ' + k).join('')})`, lines, mode); continue; }
        const kk = propKey(pr); const t = tmp(); if (kk.pk) used.push(kk.pk);
        lines.push(`${t} = ${kk.pk ? `R.Get(${src}, ${kk.pk})` : `R.GetI(${src}, ${kk.expr})`};`); Destructure(pr.value, t, lines, mode);
      }
      return;
    }
  }
  throw new Error('pattern ' + p.type);
}
// ---------------- functions ----------------
function Fn(fn, name) {
  const facts = fnFacts(fn); const isArrow = fn.type === 'ArrowFunctionExpression';
  const simple = fn.params.every(p => p.type === 'Identifier');
  const fixed = !facts.args && simple && fn.params.length <= 6 && !(fn._forceFA);
  const id = ++uid; const th = isArrow ? '_ath' + id : 'th' + id;
  let selfT = null;
  if (fn.type === 'FunctionExpression' && fn.id) { const sb = fn._scope.b.get(fn.id.name); if (sb && sb.kind === 'selfname') { selfT = CTX ? tmp() : null; if (selfT) sb.cname = selfT; } }
  const save = CTX; CTX = newCtx(fn, isArrow, th, null);
  if (fn._home) { CTX.home = fn._home; CTX.parentCls = fn._parentCls; }
  const body = [];
  let sig;
  if (fixed) { sig = `(V ${th}${fn.params.map(p => ', V ' + p._b.cname).join('')})`; }
  else {
    const av = 'args' + id; sig = `(V ${th}, V[] ${av})`;
    if (facts.args && !isArrow) { CTX.argsV = 'arguments' + id; body.push(`V ${CTX.argsV} = R.Arguments(${av});`); }
    fn.params.forEach((p, i) => {
      if (p.type === 'Identifier') body.push(`${p._b.cname} = R.Arg(${av}, ${i});`);
      else if (p.type === 'RestElement') Destructure(p.argument, `R.Rest(${av}, ${i})`, body, 'decl');
      else Destructure(p, `R.Arg(${av}, ${i})`, body, 'decl');
    });
  }
  const sc = fn._scope;
  const decl = [];
  // declare all function-scope bindings except fixed params
  for (const b of sc.b.values()) { if (b.kind === 'param' && fixed) continue; if (b.kind === 'selfname') continue; decl.push(`V ${b.cname} = default;`); }
  if (fn.body.type === 'BlockStatement') { body.push(...Prologue(fn.body.body, sc, true)); body.push(...Stmts(fn.body.body)); body.push('return V.Undef;'); }
  else body.push(`return ${E(fn.body)};`);
  const temps = CTX.temps.length ? [`V ${CTX.temps.join(' = default, ')} = default;`] : [];
  CTX = save;
  const lam = `${sig} => {\n${[...temps, ...decl, ...body].join('\n')}\n}`;
  let f = `R.Fn(${strLit(name || '')}, ${fn.params.filter(p => p.type !== 'RestElement' && p.type !== 'AssignmentPattern').length}, ${lam})`;
  if (!isArrow && !fn._method) f = `R.Ctor(${f})`;
  if (selfT) f = `R.AsFn(${selfT} = ${f})`;
  return f;
}
const pendingSelf = [];
// hoisted declarations of a block/function body: function declarations initialised first
function Prologue(stmts, sc, isFnBody) {
  const out = [];
  for (const st of stmts) if (st.type === 'FunctionDeclaration') {
    const b = st.id._b; const ld = lineDir(st); if (ld) out.push(ld);
    out.push(`${b.cname} = ${Fn(st, st.id.name)};`);
  }
  return out;
}
function BlockDecls(sc, skipNames) { const out = []; if (!sc) return out; for (const b of sc.b.values()) if (!b.glob && !(skipNames && skipNames.has(b.name))) out.push(`V ${b.cname} = default;`); return out; }
// ---------------- classes ----------------
function ClassBuild(n, target) { // returns lines; assigns class fn to target lvalue code
  const lines = []; const pv = '_par' + (++uid); const cv = '_cls' + uid;
  lines.push(`V ${pv} = ${n.superClass ? E(n.superClass) : 'V.Undef'};`);
  const ctor = n.body.body.find(m => m.kind === 'constructor');
  const cname = n.id ? n.id.name : '';
  let ctorFn;
  const homeProto = `R.Get(${cv}, KG.k_prototype)`; KEY('prototype');
  if (ctor) { ctor.value._method = true; ctor.value._forceFA = true; ctor.value._home = `R.ProtoOf(${homeProto})`; ctor.value._parentCls = pv; ctorFn = Fn(ctor.value, cname); }
  else ctorFn = n.superClass ? `R.Fn(${strLit(cname)}, 0, (V th${uid}, V[] a${uid}) => { R.SuperCall(${pv}, th${uid}, a${uid}); return V.Undef; })` : `R.Fn(${strLit(cname)}, 0, (V th${uid}, V[] a${uid}) => V.Undef)`;
  lines.push(`JsFunction ${cv} = R.Class(${ctorFn}, ${pv});`);
  if (n.type === 'ClassExpression' && n.id && n._scope.b.get(n.id.name)) lines.push(`${n._scope.b.get(n.id.name).cname} = ${cv};`);
  for (const m of n.body.body) {
    if (m.type === 'PropertyDefinition') throw new Error('class fields unsupported');
    if (m.kind === 'constructor') continue;
    const kk = propKey(m); const k = kk.pk || `R.ToKey(${kk.expr})`;
    m.value._method = true; m.value._home = m.static ? `R.ProtoOf(${cv})` : `R.ProtoOf(${homeProto})`; m.value._parentCls = pv;
    const f = Fn(m.value, (m.kind === 'get' ? 'get ' : m.kind === 'set' ? 'set ' : '') + (kk.name || ''));
    lines.push(`R.${m.kind === 'get' ? 'Getter' : m.kind === 'set' ? 'Setter' : 'Method'}(${cv}, ${m.static}, ${k}, ${f});`);
  }
  lines.push(`${target(cv)};`);
  return lines;
}
function ClassExpr(n) { if (n.id) { const b = n._scope.b.get(n.id.name); if (b) b.cname = tmp(); } const t = tmp(); const lines = ClassBuild(n, cv => `${t} = ${cv}`); return `((Func<V>)(() => { ${lines.join(' ')} return ${t}; }))()`; }
// ---------------- statements ----------------
let loopId = 0; const loopStack = [];
function Stmts(list) { const out = []; for (const s of list) out.push(...S(s)); return out; }
function Block(stmts, sc, extraPre) {
  const out = ['{']; if (extraPre) out.push(...extraPre); out.push(...BlockDecls(sc)); out.push(...Prologue(stmts, sc, false)); out.push(...Stmts(stmts)); out.push('}'); return out;
}
function bodyOf(s) { return s.type === 'BlockStatement' ? s : { type: 'BlockStatement', body: [s], _scope: null }; }
function ExprStmt(e) {
  switch (e.type) {
    case 'LogicalExpression':
      if (e.operator === '&&') return [`if (${C(e.left)}) {`, ...ExprStmt(e.right), '}'];
      if (e.operator === '||') return [`if (!${C(e.left)}) {`, ...ExprStmt(e.right), '}'];
      break;
    case 'ConditionalExpression': return [`if (${C(e.test)}) {`, ...ExprStmt(e.consequent), '} else {', ...ExprStmt(e.alternate), '}'];
    case 'SequenceExpression': return e.expressions.flatMap(x => ExprStmt(x));
    case 'AssignmentExpression': {
      if (e.left.type === 'ArrayPattern' || e.left.type === 'ObjectPattern') { const t = tmp(); const lines = [`${t} = ${E(e.right)};`]; Destructure(e.left, t, lines, 'assign'); return lines; }
      const s = E(e); if (/^[&|?]{2}=$/.test(e.operator)) return [`_ = ${s};`]; return [s.startsWith('(') && s.endsWith(')') && e.left.type === 'Identifier' && e.left._b ? s.slice(1, -1) + ';' : s + ';'];
    }
    case 'CallExpression': case 'NewExpression': case 'UpdateExpression': return [E(e) + ';'];
    case 'UnaryExpression': if (e.operator === 'delete' || e.operator === 'void') return [`_ = ${E(e)};`]; break;
    case 'Literal': return [];
  }
  return [`_ = ${E(e)};`];
}
function S(s) {
  const ld = lineDir(s); const pre = ld ? [ld] : [];
  return pre.concat(S0(s));
}
function S0(s) {
  switch (s.type) {
    case 'EmptyStatement': return [];
    case 'ExpressionStatement': if (s.directive) return []; return ExprStmt(s.expression);
    case 'BlockStatement': return Block(s.body, s._scope);
    case 'VariableDeclaration': {
      const out = [];
      for (const d of s.declarations) {
        if (d.id.type === 'Identifier') {
          if (d.init) { const v = isFn(d.init) && !d.init.id ? `((V)${Fn(d.init, d.id.name)})` : (d.init.type === 'ClassExpression' && !d.init.id ? (d.init._nm = d.id.name, E(d.init)) : E(d.init)); out.push(IdWrite(d.id, v).replace(/^\((.*)\)$/s, '$1') + ';'); }
          else if (s.kind !== 'var') out.push(IdWrite(d.id, 'V.Undef').replace(/^\((.*)\)$/s, '$1') + ';');
        } else { const t = tmp(); out.push(`${t} = ${E(d.init)};`); Destructure(d.id, t, out, 'decl'); }
      }
      return out;
    }
    case 'FunctionDeclaration': return []; // hoisted
    case 'ClassDeclaration': { const b = s.id._b; return ['{', ...ClassBuild(s, cv => b.glob ? `${b.cname} = ${cv}` : `${b.cname} = ${cv}`), '}']; }
    case 'ReturnStatement': return [`return ${s.argument ? E(s.argument) : 'V.Undef'};`];
    case 'IfStatement': { const out = [`if (${C(s.test)})`, ...Block(bodyOf(s.consequent).body, bodyOf(s.consequent)._scope)]; if (s.alternate) { out.push('else'); out.push(...Block(bodyOf(s.alternate).body, bodyOf(s.alternate)._scope)); } return out; }
    case 'ThrowStatement': return [`throw new JsThrow(${E(s.argument)});`];
    case 'TryStatement': {
      const out = ['try', ...Block(s.block.body, s.block._scope)];
      if (s.handler) {
        const h = s.handler; const ev = '_ex' + (++uid);
        const pre = [], post = [];
        if (h.param) { if (h.param.type === 'Identifier') pre.push(`V ${h.param._b.cname} = R.Caught(${ev});`); else { const t = tmp(); post.push(`${t} = R.Caught(${ev});`); const ls = []; Destructure(h.param, t, ls, 'decl'); post.push(...ls); } }
        const names = h.param && h.param.type === 'Identifier' ? new Set([h.param.name]) : null;
        out.push(`catch (Exception ${ev})`, '{', ...pre, ...BlockDecls(h._scope, names), ...post, ...Prologue(h.body.body, h._scope), ...Stmts(h.body.body), '}');
      }
      if (s.finalizer) out.push('finally', ...Block(s.finalizer.body, s.finalizer._scope));
      return out;
    }
    case 'WhileStatement': { loopStack.push({}); const r = [`while (${C(s.test)})`, ...Block(bodyOf(s.body).body, bodyOf(s.body)._scope)]; loopStack.pop(); return r; }
    case 'DoWhileStatement': { loopStack.push({}); const r = ['do', ...Block(bodyOf(s.body).body, bodyOf(s.body)._scope), `while (${C(s.test)});`]; loopStack.pop(); return r; }
    case 'ForStatement': return ForStmt(s);
    case 'ForOfStatement': case 'ForInStatement': return ForEach(s);
    case 'BreakStatement': if (s.label) throw new Error('labels'); return ['break;'];
    case 'ContinueStatement': { if (s.label) throw new Error('labels'); let L = null; for (let i = loopStack.length - 1; i >= 0; i--) if (!loopStack[i].isSwitch) { L = loopStack[i]; break; } if (L && L.contLabel) { L.used = true; return [`goto ${L.contLabel};`]; } return ['continue;']; }
    case 'SwitchStatement': return Switch(s);
    case 'LabeledStatement': throw new Error('labeled statements unsupported at ' + s.loc.start.line);
  }
  throw new Error('stmt ' + s.type + ' at ' + (s.loc && s.loc.start.line));
}
function ForStmt(s) {
  const sc = s._scope; const out = ['{'];
  const lets = [];
  if (s.init && s.init.type === 'VariableDeclaration' && s.init.kind !== 'var') for (const b of sc.b.values()) lets.push(b);
  out.push(...BlockDecls(sc));
  if (s.init) { if (s.init.type === 'VariableDeclaration') out.push(...S0(s.init)); else out.push(...ExprStmt(s.init)); }
  const captured = lets.filter(b => b.captured);
  const L = { contLabel: captured.length ? '_cont' + (++loopId) : null }; loopStack.push(L);
  // per-iteration copies for captured let bindings
  let bodyPre = [], bodyPost = [], saveNames = [];
  if (captured.length) for (const b of captured) { const outer = b.cname + '_o'; saveNames.push([b, outer]); }
  if (captured.length) {
    // rename: outer loop variable holds the value between iterations; inner fresh variable is captured
    for (const [b, outer] of saveNames) { out.push(`V ${outer} = ${b.cname};`); }
    const test = s.test ? withNames(saveNames, () => C(s.test)) : 'true';
    const upd = s.update ? withNames(saveNames, () => ExprStmt(s.update).join(' ')) : '';
    out.push(`for (; ${test};)`, '{');
    out.push(...saveNames.map(([b, o]) => `V ${b.cname}_i = ${o};`));
    const inner = withNames(saveNames.map(([b, o]) => [b, b.cname + '_i']), () => Block(bodyOf(s.body).body, bodyOf(s.body)._scope));
    out.push(...inner);
    out.push(`${L.contLabel}:`); out.push(...saveNames.map(([b, o]) => `${o} = ${b.cname}_i;`));
    out.push(upd, '}');
  } else {
    const test = s.test ? C(s.test) : 'true';
    const upd = s.update ? updateExpr(s.update) : '';
    out.push(`for (; ${test}; ${upd})`, ...Block(bodyOf(s.body).body, bodyOf(s.body)._scope));
  }
  loopStack.pop(); out.push('}'); return out;
}
function withNames(pairs, f) { const saved = pairs.map(([b]) => b.cname); pairs.forEach(([b, n]) => b.cname = n); try { return f(); } finally { pairs.forEach(([b], i) => b.cname = saved[i]); } }
function updateExpr(u) {
  // for-loop update must be a C# statement-expression list
  if (u.type === 'SequenceExpression') return u.expressions.map(updateExpr).join(', ');
  if (u.type === 'UpdateExpression' || u.type === 'CallExpression' || u.type === 'NewExpression') return E(u);
  if (u.type === 'AssignmentExpression' && u.left.type !== 'ArrayPattern') { const s = E(u); return s.startsWith('(') && s.endsWith(')') && u.left.type === 'Identifier' && u.left._b ? s.slice(1, -1) : s; }
  return `R.Void(${E(u)})`;
}
function ForEach(s) {
  const sc = s._scope; const iv = '_it' + (++uid); const out = ['{'];
  const isOf = s.type === 'ForOfStatement';
  const src = isOf ? `R.Iter(${E(s.right)})` : `R.ForIn(${E(s.right)})`;
  loopStack.push({});
  out.push(`foreach (V ${iv} in ${src})`, '{');
  out.push(...BlockDecls(sc));
  const lines = [];
  if (s.left.type === 'VariableDeclaration') Destructure(s.left.declarations[0].id, iv, lines, 'decl'); else Destructure(s.left, iv, lines, 'assign');
  out.push(...lines);
  out.push(...Block(bodyOf(s.body).body, bodyOf(s.body)._scope));
  out.push('}', '}'); loopStack.pop(); return out;
}
function Switch(s) {
  const sw = '_sw' + (++uid); const d = '_sd' + uid; const out = ['{', `V ${d} = ${E(s.discriminant)}; int ${sw} = -1;`];
  out.push(...BlockDecls(s._scope));
  let first = true; let dflt = -1;
  s.cases.forEach((c, i) => { if (!c.test) { dflt = i; return; } out.push(`${first ? '' : 'else '}if (R.SEq(${d}, ${E(c.test)})) ${sw} = ${i};`); first = false; });
  if (dflt >= 0) out.push(`if (${sw} < 0) ${sw} = ${dflt};`);
  out.push(...Prologue(s.cases.flatMap(c => c.consequent), s._scope));
  out.push(`switch (${sw})`, '{');
  loopStack.push({ isSwitch: true }); const saveTop = loopStack.length;
  s.cases.forEach((c, i) => {
    out.push(`case ${i}:`, '{', ...Stmts(c.consequent), '}');
    out.push(i < s.cases.length - 1 ? `goto case ${i + 1};` : 'break;');
  });
  loopStack.pop();
  out.push('}', '}'); return out;
}
// switch inside loop: `continue` targets the loop, handled by C# directly; but our loopStack top is the switch -> fix lookup
const _S0 = S0;
// ---------------- program ----------------
function compile() {
  const programs = [];
  for (const inp of inputs) {
    let src = fs.readFileSync(inp.file, 'utf8'); src = PATCHES(inp.name, src);
    const ast = acorn.parse(src, { ecmaVersion: 'latest', sourceType: 'script', locations: true, allowReturnOutsideFunction: false });
    programs.push({ name: inp.name, ast, src });
  }
  // all scripts share one global scope: declare per program but bindings are global cells anyway
  const files = []; const runs = [];
  for (const p of programs) {
    curFile = p.name; declareAll(p.ast); resolveAll(p.ast);
    const stmts = p.ast.body; const chunks = []; let cur = [];
    const ps = p.ast._scope;
    // prologue: global function declarations
    CTX = newCtx(null, false, 'Realm.GlobalV', null); CTX.top = true;
    const pro = [...[...ps.b.values()].map(b => `${b.cname.replace(/\.v$/, '')}.exists = true;`), ...Prologue(stmts, ps, true)];
    chunks.push({ lines: pro, temps: CTX.temps });
    let size = 0;
    CTX = newCtx(null, false, 'Realm.GlobalV', null);
    for (const st of stmts) {
      if (st.type === 'FunctionDeclaration') continue;
      let lines;
      try { lines = S(st); } catch (e) { e.message += ` [${p.name}:${st.loc.start.line}]`; throw e; }
      cur.push(...lines); size += lines.reduce((a, l) => a + l.length, 0);
      if (size > 60000) { chunks.push({ lines: cur, temps: CTX.temps }); cur = []; size = 0; CTX = newCtx(null, false, 'Realm.GlobalV', null); }
    }
    if (cur.length) chunks.push({ lines: cur, temps: CTX.temps });
    CTX = null;
    const cls = 'S_' + san(p.name);
    let body = `// generated from ${p.name} by tools/jsc/jsc.js — do not edit\nusing System;\nusing WWJS;\nnamespace WWGen {\npublic static partial class ${cls} {\n`;
    chunks.forEach((c, i) => { body += `public static void Run${i}() {\n${c.temps.length ? `V ${c.temps.join(' = default, ')} = default;\n` : ''}${c.lines.join('\n')}\n#line default\n}\n`; });
    body += `public static void Run() { ${chunks.map((c, i) => `Run${i}();`).join(' ')} }\n}\n}\n`;
    files.push({ name: cls + '.g.cs', body }); runs.push(cls);
  }
  let kg = 'using WWJS;\nnamespace WWGen {\npublic static class KG {\n'; for (const [k, f] of keys) kg += `public static readonly PK ${f} = PK.Of(${strLit(k)});\n`; kg += '}\n';
  kg += 'public static class GL {\nstatic GL() { Realm.Init(); }\n'; for (const [n, f] of cells) kg += `public static readonly Cell ${f} = Realm.Global.CellFor(PK.Of(${strLit(n)}));\n`; kg += `public static void Touch() {}\n}\n`;
  kg += `public static class Scripts {\n${runs.map(r => `public static void Run_${r}() { GL.Touch(); ${r}.Run(); }`).join('\n')}\n}\n}\n`;
  files.push({ name: 'KG.g.cs', body: kg });
  fs.mkdirSync(OUT, { recursive: true });
  for (const f of files) fs.writeFileSync(path.join(OUT, f.name), f.body);
  console.log('wrote', files.map(f => f.name + ' ' + f.body.length).join(', '), 'keys', keys.size, 'cells', cells.size);
}
compile();
