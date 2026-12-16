// Arithmetic subset only. Do not evaluate source code from an avatar.
export function compile(source) {
  const tokens = source.match(/(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][+-]?\d+)?|[A-Za-z_]\w*|\S/g) || [];
  const keys = new Set();
  const ops = { min:[2,Math.min], max:[2,Math.max], abs:[1,Math.abs], clamp:[3,(x,a,b)=>Math.min(b,Math.max(a,x))] };
  let i=0;
  const fail = () => { throw new SyntaxError('Unsupported expression near token '+i+': '+source); };
  function take(t) { if (tokens[i]!==t) fail(); i++; }
  function term() {
    const t=tokens[i++];
    if (t==='-' || t==='+') { const x=term(); return t==='-' ? v=>-x(v) : x; }
    if (t==='(') { const x=expr(0); take(')'); return x; }
    if (Number.isFinite(Number(t))) return ()=>Number(t);
    if (!t || !/^[A-Za-z_]/.test(t)) fail();
    if (tokens[i]!=='(') {
      keys.add(t);
      return v=>{ if(!Object.hasOwn(v,t)||!Number.isFinite(v[t])) throw new Error('Missing/nonfinite key: '+t); return v[t]; };
    }
    if (!Object.hasOwn(ops,t)) fail();
    const [arity,fn]=ops[t];
    take('('); const args=[expr(0)];
    while(tokens[i]===','){i++; args.push(expr(0));}
    take(')'); if(args.length!==arity) fail();
    return v=>fn(...args.map(a=>a(v)));
  }
  function expr(level) {
    let node=term();
    for(;;){
      const t=tokens[i], p=t==='+'||t==='-'?1:t==='*'||t==='/'?2:0;
      if(p<=level) return node;
      i++; const left=node, right=expr(p);
      node=v=>{const a=left(v),b=right(v);if(t==='/'&&b===0)throw new RangeError('Zero denominator');
        return t==='+'?a+b:t==='-'?a-b:t==='*'?a*b:a/b;};
    }
  }
  const calc=expr(0); if(i!==tokens.length) fail();
  return {keys:[...keys],evaluate(raw){const x=calc(raw); if(!Number.isFinite(x))throw new RangeError(source);return x;}};
}

// Pairs with no unequal inputs cannot distinguish an average from a weighted sum.
export function coverage(keys, rows, neutral) {
  const pairs=[];
  for (const [i,a] of keys.entries()) for (const b of keys.slice(i+1)) {
    let apart=0, aOnly=0, bOnly=0;
    for(const row of rows){
      const x=row.raw[a]??neutral[a],y=row.raw[b]??neutral[b];
      if(!Number.isFinite(x)||!Number.isFinite(y))throw new Error('Missing neutral');
      if(x!==y)apart++;
      if(x!==neutral[a]&&y===neutral[b])aOnly++;
      if(y!==neutral[b]&&x===neutral[a])bOnly++;
    }
    pairs.push({a,b,apart,aOnly,bOnly});
  }
  return pairs;
}
