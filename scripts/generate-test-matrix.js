// Semantic raw-key samples. Zero for omitted keys only if the sender confirms that neutral.
export function independent(keys) {
  const list=[...new Set(keys)], rows=[];
  for (const [i,a] of list.entries()) {
    for(const x of [.25,.5,1])rows.push({id:'single/'+a+'/'+x,raw:{[a]:x}});
    for (const b of list.slice(i+1)) {
      for(const [x,y] of [[1,.25],[.25,1],[.5,.5],[1,1]])
        rows.push({id:'pair/'+a+'/'+b+'/'+x+'/'+y,raw:{[a]:x,[b]:y}});
    }
  }
  return rows;
}

export function matrix(){
  const rows=[];
  function add(group,label,raw){rows.push({id:group+'/'+rows.length,group,label,raw});}
  const axis=[0,-.25,-.5,-.75,-1,.25,.5,.75,1];
  const looks=axis.flatMap(x=>axis.map(y=>[x,x,y])).concat([[-1,1,0],[1,-1,0],[-1,0,0],[1,0,0],[0,-1,0],[0,1,0]]);
  for(const [l,r] of [[.75,.75],[1,1],[.4,.4],[0,0],[0,.75],[.75,0]])for(const [x,z,y] of looks){
    const raw={};
    for(const [s,h,lid] of [['Left',x,l],['Right',-z,r]]){
      raw['EyeLook'+(h>0?'In':'Out')+s]=Math.abs(h);
      raw['EyeLook'+(y>=0?'Up':'Down')+s]=Math.abs(y);
      if(lid<.75)raw['EyeClosed'+s]=1-lid/.75;else raw['EyeWide'+s]=(lid-.75)*4;
    }
    add('eye',[x,z,y,l,r].join(':'),raw);
  }
  const sides=['Left','Right'];
  const sym=(key,v,s)=>s?{[key+s]:v}:{[key+'Left']:v,[key+'Right']:v};
  const smile=(v,s)=>({...sym('MouthCornerPull',v,s),...sym('MouthCornerSlant',v,s)});
  const four=(key,v)=>({...sym(key+'Upper',v),...sym(key+'Lower',v)});
  const dir=(key,v)=>({[key+(v<0?'Left':'Right')]:Math.abs(v)});
  const mouth=v=>({...dir('MouthUpper',v),...dir('MouthLower',v)});
  add('face','neutral',{});
  for(const v of [.25,.5,.75,1]){
    for(const side of [...sides,'']){
      const put=(n,r)=>add('face',n+(side||'both')+v,r);
      put('smile',smile(v,side));put('sad',sym('MouthFrown',v,side));
      put('browUp',{...sym('BrowInnerUp',v,side),...sym('BrowOuterUp',v,side)});
      put('browDown',{...sym('BrowLowerer',v,side),...sym('BrowPinch',v,side)});
      put('puff',sym('CheekPuff',v,side));put('suck',sym('CheekSuck',v,side));
      for(const k of ['MouthUpperUp','MouthStretch','EyeSquint'])put(k,sym(k,v,side));
    }
    for(const k of ['JawOpen','MouthClosed','MouthRaiserLower','MouthRaiserUpper','TongueOut'])add('face',k+v,{[k]:v});
    for(const k of ['MouthLowerDown','NoseSneer'])add('face',k+v,sym(k,v));
    for(const k of ['LipFunnel','LipPucker'])add('face',k+v,four(k,v));
    for(const x of [v,-v]){
      add('face','JawX'+x,dir('Jaw',x));add('face','MouthX'+x,mouth(x));
      add('face','TongueX'+x,dir('Tongue',x));add('face','TongueY'+x,{[x>0?'TongueUp':'TongueDown']:v});
    }
  }
  for(const j of [.2,.5,.8,1])for(const v of [.4,.8,1]){
    const put=(key,raw)=>add('face',key+j+'_'+v,{JawOpen:j,...raw});
    put('laugh',smile(v));put('sealed',{MouthClosed:v});put('tongue',{TongueOut:v});
    put('mouthR',mouth(v));put('mouthL',mouth(-v));
    put('lower',sym('MouthLowerDown',v));put('upper',sym('MouthUpperUp',v));
    put('wide',{...sym('MouthUpperUp',v),...sym('MouthLowerDown',v)});
    put('kiss',{MouthClosed:v,...four('LipFunnel',.8),...four('LipPucker',.4)});
    put('tongueOutSide',{TongueOut:1,TongueRight:v,TongueUp:v});
  }
  add('face','grin',{...smile(.9),...sym('EyeSquint',.8),...sym('BrowInnerUp',.7),...sym('BrowOuterUp',.7),JawOpen:.45});
  add('face','grimace',{...sym('MouthFrown',.8),...sym('MouthStretch',.9),...sym('MouthLowerDown',.6)});
  add('face','raspberry',{JawOpen:.35,TongueOut:1,...four('LipFunnel',.5)});
  add('face','reset',{});add('asymmetric','quiet',{});
  for(const s of sides)for(const v of [.2,.6,1]){
    const other=s==='Left'?'Right':'Left', sign=s==='Left'?-1:1;
    const put=(n,r)=>add('asymmetric',n+s+v,r);
    put('crookedSmile',{...smile(v,s),...sym('MouthFrown',.4,other),JawOpen:.45});
    put('upperWithLower',{...sym('MouthUpperUp',v,s),...sym('MouthLowerDown',.8),JawOpen:.35});
    put('sneer',sym('NoseSneer',v,s));
    put('frowning',{...sym('MouthFrown',.75,s),...mouth(sign*v),...sym('MouthLowerDown',.2)});
    put('cheek',{...sym('CheekPuff',v,s),...sym('CheekSuck',v,other)});
    put('tongue',{TongueOut:.7,...dir('Tongue',sign*v),TongueDown:.6,JawOpen:.65});
    put('smileUpper',{...smile(.7,s),...sym('MouthUpperUp',v,s),JawOpen:.6});
    put('curl',{...sym('MouthFrown',v,s),...sym('MouthStretch',.75,s),...sym('MouthLowerDown',.3)});
    put('cheekHalf',{...sym('CheekPuff',v,s),...mouth(-sign*.4),...dir('Jaw',sign*.6),JawOpen:.3});
  }
  add('asymmetric','back',{});
  return rows;
}
if(import.meta.main)console.log(JSON.stringify(matrix()));
