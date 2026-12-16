// Generate one finite Unity MCP execute_code method body. Nothing is imported into Assets.
const source = name => Bun.file(import.meta.dir + '/' + name + '.cs').text();
const str = value => {
  if(typeof value!=='string'||/[\x00-\x1f]/.test(value))throw Error('Expected a single-line string');
  return JSON.stringify(value);
};
const number = x => {if(!Number.isFinite(x))throw Error('Expected a finite number');return x+'f'};
const strings = xs => 'new string[]{'+xs.map(str).join(',')+'}';
const floats = xs => 'new float[]{'+xs.map(number).join(',')+'}';
function int(x,lo,hi){if(!Number.isInteger(x)||x<lo||x>hi)throw Error('Invalid integer: '+x);return x;}
const bool=x=>{if(typeof x!=='boolean')throw Error('Expected boolean');return String(x)};
const relative=p=>typeof p==='string'&&p.split('/').every(s=>s&&s!=='.'&&s!=='..'&&!/[\\:]/.test(s));
function inputs(opts){
  const {neutral,rows=[],mesh=['',''],reads=[[],[]],regions=[{},{}],muted=[],checkpoints=[12],dt=.02,actionWeight=0,offset=[0,-.02,.04],halfHeight=.095}=opts;
  if(!Array.isArray(neutral)||neutral.length!==2||mesh.length!==2||reads.length!==2||regions.length!==2)throw Error('Expected two input sides');
  if(!checkpoints.length||checkpoints.some((s,i)=>int(s,1,240)<=(checkpoints[i-1]||0))||!(dt>0&&dt<=1)||!(halfHeight>0)||offset.length!==3||!(actionWeight>=0&&actionWeight<=1))throw Error('Invalid timing or camera');
  const names=neutral.map(o=>Object.keys(o));
  const ids=['neutral',...rows.map(r=>r.id)];
  if(ids.some(id=>!id||/[|]/.test(id))||new Set(ids).size!==ids.length)throw Error('Distinct sample IDs required');
  const frames=[neutral,...rows.map(r=>r.input)].flatMap(pair=>{
    if(!Array.isArray(pair)||pair.length!==2)throw Error('Two input dictionaries required');
    return pair.map((values,j)=>{
      for(const k of Object.keys(values))if(!Object.hasOwn(neutral[j],k))throw Error('Undeclared key: '+k);
      return floats(names[j].map(k=>Object.hasOwn(values,k)?values[k]:neutral[j][k]));
    });
  });
  const roi=regions.map(groups=>'new Dictionary<string,int[]>{'+Object.entries(groups).map(([id,indices])=>{
    if(indices.length<2)throw Error('Region needs reference and sample');
    return '{'+str(id)+',new int[]{'+indices.map(n=>int(n,0,2147483647)).join(',')+'}}';
  }).join(',')+'}');
  if(opts.mode==='render'&&ids.length>12)throw Error('Limit render batches to 12 poses including neutral');
  return ['var ids='+strings(ids)+';','var names=new string[][]{'+names.map(strings)+'};',
    'var frames=new float[][]{'+frames.join(',')+'};','var meshPaths='+strings(mesh)+';',
    'var reads=new string[][]{'+reads.map(strings)+'};','var muted='+strings(muted)+';',
    'float dt='+number(dt)+',actionWeight='+number(actionWeight)+';',
    'int warmup='+int(opts.warmup??35,1,500)+',release='+int(opts.release??12,0,500)+';',
    'var checkpoints=new int[]{'+checkpoints.join(',')+'};',
    opts.mode==='render'?'int tiles=ids.Length,size='+int(opts.size??176,64,512)+'; float halfHeight='+number(halfHeight)+',yaw='+number(opts.yaw??0)+';var offset=new Vector3('+offset.map(number)+');':
    'var regions=new Dictionary<string,int[]>[]{'+roi.join(',')+'};'].join('\n');
}
export async function build(opts){
  const {mode,targets,ndmf=false,detail=false,required=[],gain,groups=[]}=opts;
  if(!['inspect','validate','compare','render'].includes(mode))throw Error('Unknown mode');
  const inspect=mode==='inspect'||mode==='validate';
  if(!Array.isArray(targets)||targets.length!==(inspect?1:2)||!targets.every(relative))throw Error('One exact avatar path for inspection; two for comparison');
  const parts=['var targets='+strings(targets)+';bool inspect='+bool(inspect)+';',await source('inspect-avatar')];
  if(gain!==undefined){
    if(inspect||ndmf!==true||gain<0||gain>2)throw Error('Gain is for TriturboFT comparison builds in [0,2]');
    parts.push('float gain='+number(gain)+';var groups='+strings(groups)+';',await source('sensitivity-test'));
  }
  if(ndmf!==false&&ndmf!==true)throw Error('ndmf requires boolean');
  if(ndmf)parts.push('foreach(var instance in actors)nadena.dev.ndmf.AvatarProcessor.ProcessAvatar(instance);');
  if(inspect){
    parts.push('bool detail='+bool(detail)+';int index=0;var avatar=actors[index];var d=desc(avatar);',await source('inspect-controllers'));
    if(mode==='validate'){
      const outDir=opts.outDir??targets[0].split('/').slice(0,-1).join('/');
      if(!relative(outDir)||!outDir.startsWith('Assets/')||!required.every(relative))throw Error('Invalid OUT or required paths');
      parts.push('var outDir='+str(outDir)+';var required='+strings(required)+';',await source('validate-prefab'));
    }
  }else{
    parts.push(inputs(opts),await source('compare-animation'),await source(mode==='render'?'render-comparison':'compare-mesh'),
      '}finally{foreach(var g in graphs)if(g.IsValid())g.Destroy();foreach(var mesh in baked)UnityEngine.Object.DestroyImmediate(mesh);UnityEngine.Object.DestroyImmediate(masks);}');
  }
  parts.push('}finally{UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);if(fingerprint()!=before)throw new InvalidOperationException("Protected scene or asset changed");}return log.ToString();');
  return parts.join('\n');
}
if(import.meta.main) console.log(await build(await Bun.file(Bun.argv[2]).json()));
