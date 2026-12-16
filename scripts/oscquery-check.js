// Local VRChat OSCQuery, read-only. The caller supplies the verified HTTP port, not an OSC UDP port.
export function summarize(values) {
  const valid=values.filter(v=>typeof v==='boolean'||Number.isFinite(v));
  const errors=[...new Set(values.filter(v=>typeof v==='string'))];
  if(!valid.length)return {samples:0,errors};
  const nums=valid.map(Number);
  return {samples:valid.length,unique:new Set(valid).size,min:Math.min(...nums),max:Math.max(...nums),errors};
}
export async function sample({port,keys,count=20,interval=250,matches}) {
  if(!Number.isInteger(port)||port<1||port>65535||!Number.isInteger(count)||count<2||count>100||!Number.isInteger(interval)||interval<50||interval>2000)throw Error('Invalid local sampling options');
  if(!keys.length||keys.length>64||keys.some(k=>typeof k!=='string'||k.split('/').some(s=>!s||s==='.'||s==='..')))throw Error('Invalid parameter list');
  const url='http://127.0.0.1:'+port;
  async function get(path){
    try{
      const r=await fetch(url+path,{redirect:'error',signal:AbortSignal.timeout(1800)});
      if(!r.ok)return 'HTTP '+r.status;
      const node=await r.json();
      return node.ACCESS!=null&&!(node.ACCESS&1)?'write-only':node.VALUE?.[0]??'unreadable';
    }catch{return 'unavailable';}
  }
  const id=await get('/avatar/change');
  if(typeof id!=='string'||!/^avtr_[a-f0-9-]+$/i.test(id))throw Error('Cannot verify active avatar at this port');
  const confirmed=matches?await matches(id):null;
  if(matches&&confirmed!==true)throw Error('Active avatar mismatch or unverified');
  const rows=keys.map(()=>[]);
  for(let i=0;i<count;i++){
    if(i)await Bun.sleep(interval);
    const result=await Promise.allSettled(keys.map(k=>get('/avatar/parameters/'+k.split('/').map(encodeURIComponent).join('/'))));
    if(await get('/avatar/change')!==id)throw Error('Active avatar changed; discard samples');
    result.forEach((r,n)=>rows[n].push(r.status==='fulfilled'&&(typeof r.value==='boolean'||Number.isFinite(r.value)||/^(HTTP \d+|write-only|unavailable|unreadable)$/.test(r.value))?r.value:'unreadable'));
  }
  return {confirmed,parameters:Object.fromEntries(keys.map((k,i)=>[k,summarize(rows[i])]))};
}
if(import.meta.main){const [port,...keys]=Bun.argv.slice(2);console.log(JSON.stringify(await sample({port:Number(port),keys})));}
