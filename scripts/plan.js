import {compile} from './evaluate-expressions.js';
import {matrix,independent} from './generate-test-matrix.js';

// Each side has its own calibration. Never derive a reference from the candidate.
export function plan({source,target,neutral,group='matrix',start=0,count=16,extra=[]}) {
  if(!Number.isInteger(start)||start<0||!Number.isInteger(count)||count<1)throw Error('Invalid sample interval');
  const sides=[source,target].map(side=>{
    if(!side||!Object.keys(side).length)throw Error('Both mappings required');
    return Object.entries(side).map(([name,v])=>[name,compile(typeof v==='number'?String(v):v)]);
  });
  const compute=raw=>sides.map(side=>Object.fromEntries(side.map(([name,f])=>[name,f.evaluate({...neutral,...raw})])));
  const sources=matrix();
  if(group==='independent'){
    const cases=new Map();
    for(const [,fn] of sides.flat())for(const row of independent(fn.keys))cases.set(row.id,row);
    sources.splice(0,sources.length,...cases.values());
  }else if(group==='extra')sources.splice(0,sources.length,...extra);
  else if(group!=='matrix')throw Error('Expected matrix, independent or extra');
  if(!sources.length||start>=sources.length)throw Error('Empty sample interval');
  const keys=[...new Set(sides.flat().flatMap(([,f])=>f.keys))];
  const unmapped=new Set();
  const rows=sources.slice(start,start+count).map(r=>{
    for(const [k,value] of Object.entries(r.raw))if(value!==0&&!keys.includes(k))unmapped.add(k);
    return {id:r.id,label:r.label,input:compute(r.raw)};
  });
  return {neutral:compute({}),rows,total:sources.length,unmapped:[...unmapped]};
}
if(import.meta.main)console.log(JSON.stringify(plan(await Bun.file(Bun.argv[2]).json())));
