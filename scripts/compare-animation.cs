var animators = actors.Select(a=>a.GetComponent<Animator>()).ToArray();
var graphs = new UnityEngine.Playables.PlayableGraph[2];
var masks = new AvatarMask();
var baked = new[]{ new Mesh(),new Mesh() };
var controls = new[]{new List<UnityEngine.Animations.AnimatorControllerPlayable>(),new List<UnityEngine.Animations.AnimatorControllerPlayable>()};
var skins = new SkinnedMeshRenderer[2];
var heads = new Transform[2];
var weights = new[]{new Dictionary<string,float>(),new Dictionary<string,float>()};
var slots = new[]{new Dictionary<string,List<int>>(),new Dictionary<string,List<int>>()};
var kinds = new[]{new Dictionary<string,AnimatorControllerParameterType>(),new Dictionary<string,AnimatorControllerParameterType>()};
try {
    for(int b=0;b<(int)AvatarMaskBodyPart.LastBodyPart;b++)masks.SetHumanoidBodyPartActive((AvatarMaskBodyPart)b,false);
    for(int j=0;j<2;j++){
        var avatar=actors[j]; var an=animators[j];
        if(!an||!an.isHuman)throw new InvalidOperationException("Humanoid Animator required for head-local results");
        heads[j]=an.GetBoneTransform(HumanBodyBones.Head);
        var path=meshPaths[j];
        skins[j]=string.IsNullOrEmpty(path)?avatar.GetComponentInChildren<SkinnedMeshRenderer>(true):avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(x=>AnimationUtility.CalculateTransformPath(x.transform,avatar.transform)==path);
        if(string.IsNullOrEmpty(path))skins[j]=avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(x=>desc(avatar).faceTrackingMeshes!=null && desc(avatar).faceTrackingMeshes.Contains(x));
        if(!skins[j]||!skins[j].sharedMesh||!heads[j])throw new InvalidOperationException("Specify the live face mesh and check the rig");
        if(j==0)foreach(var r in muted){var fx=desc(avatar).baseAnimationLayers.Single(l=>l.type.ToString()=="FX").animatorController as UnityEditor.Animations.AnimatorController;if(!fx||!fx.layers.Any(l=>l.name==r))throw new InvalidOperationException("Unknown muted FX layer "+r);}
        an.enabled=true;an.cullingMode=AnimatorCullingMode.AlwaysAnimate;an.runtimeAnimatorController=null;
        var layers=desc(avatar).baseAnimationLayers;
        var graph=UnityEngine.Playables.PlayableGraph.Create("NativeFT comparison");graphs[j]=graph;
        var mixer=UnityEngine.Animations.AnimationLayerMixerPlayable.Create(graph,layers.Length);
        var output=UnityEngine.Animations.AnimationPlayableOutput.Create(graph,"Face",an);
        UnityEngine.Playables.PlayableOutputExtensions.SetSourcePlayable(output,mixer);
        for(int i=0;i<layers.Length;i++){
            var layer=layers[i];var role=layer.type.ToString();var rc=layer.animatorController;
            if(!rc){log.AppendLine("noController="+j+":"+role);continue;}
            var ctrl=UnityEngine.Animations.AnimatorControllerPlayable.Create(graph,rc);
            graph.Connect(ctrl,0,mixer,i);
            UnityEngine.Playables.PlayableExtensions.SetInputWeight(mixer,i,role=="Action"?actionWeight:1f);
            if(role=="Additive")mixer.SetLayerAdditive((uint)i,true);
            if(layer.mask)mixer.SetLayerMaskFromAvatarMask((uint)i,layer.mask);
            else if(role=="FX")mixer.SetLayerMaskFromAvatarMask((uint)i,masks);
            if(j==0&&role=="FX")foreach(var n in muted){var idx=ctrl.GetLayerIndex(n);if(idx<=0)throw new InvalidOperationException("Cannot mute base layer");ctrl.SetLayerWeight(idx,0);}
            for(int k=0;k<ctrl.GetParameterCount();k++){
                var p=ctrl.GetParameter(k);
                if(kinds[j].ContainsKey(p.name)&&kinds[j][p.name]!=p.type)throw new InvalidOperationException("Parameter type conflict: "+p.name);
                kinds[j][p.name]=p.type;
                if(!slots[j].ContainsKey(p.name))slots[j][p.name]=new List<int>();
                slots[j][p.name].Add(controls[j].Count);
            }
            controls[j].Add(ctrl);
        }
        graph.Play();graph.Evaluate(0);
        var ep=desc(avatar).expressionParameters;
        if(ep)foreach(var p in ep.parameters)if(kinds[j].ContainsKey(p.name))weights[j][p.name]=p.defaultValue;
    }
    Action<int,string,float> send=(j,k,v)=>{
        if(!slots[j].ContainsKey(k))throw new InvalidOperationException("Missing input "+j+":"+k);
        foreach(var i in slots[j][k]){
            var c=controls[j][i];var type=kinds[j][k];
            if(type==AnimatorControllerParameterType.Float)c.SetFloat(k,v);
            else if(type==AnimatorControllerParameterType.Bool)c.SetBool(k,v>.5f);
            else if(type==AnimatorControllerParameterType.Int)c.SetInteger(k,Mathf.RoundToInt(v));
            else throw new InvalidOperationException("Trigger not a continuous input: "+k);
        }
    };
    var blendIndices=new[]{new Dictionary<string,int>(),new Dictionary<string,int>()};
    for(int j=0;j<2;j++){
        foreach(var p in weights[j])send(j,p.Key,p.Value);
        foreach(var k in names[j]){
            if(k.StartsWith("shape:")){
                int id=skins[j].sharedMesh.GetBlendShapeIndex(k.Substring(6));
                if(id<0)throw new InvalidOperationException("Missing shape "+j+":"+k);
                blendIndices[j][k]=id;
            }else if(!slots[j].ContainsKey(k))throw new InvalidOperationException("Missing input "+j+":"+k);
        }
        foreach(var k in reads[j])if(!slots[j].ContainsKey(k)||kinds[j][k]!=AnimatorControllerParameterType.Float)throw new InvalidOperationException("Missing output Float "+j+":"+k);
    }
    Action<int,int> play=(row,steps)=>{
        for(int j=0;j<2;j++){
            var values=frames[row*2+j];
            for(int k=0;k<names[j].Length;k++)if(!blendIndices[j].ContainsKey(names[j][k]))send(j,names[j][k],values[k]);
            for(int step=0;step<steps;step++)graphs[j].Evaluate(dt);
            for(int k=0;k<names[j].Length;k++)if(blendIndices[j].ContainsKey(names[j][k]))skins[j].SetBlendShapeWeight(blendIndices[j][names[j][k]],values[k]);
        }
    };
    play(0,warmup);
