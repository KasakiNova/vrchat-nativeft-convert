var controllers = d.baseAnimationLayers.Concat(d.specialAnimationLayers).Where(l=>l.animatorController).Select(l=>l.animatorController).Distinct().ToArray();
var fx = d.baseAnimationLayers.Single(l=>l.type.ToString()=="FX").animatorController;
Func<RuntimeAnimatorController,UnityEditor.Animations.AnimatorController> unwrap = rc => {
    while(rc is AnimatorOverrideController) rc=((AnimatorOverrideController)rc).runtimeAnimatorController;
    return rc as UnityEditor.Animations.AnimatorController;
};
var ep=d.expressionParameters;
var paramsList=ep ? ep.parameters : null;
var fxBase=unwrap(fx);
var all=controllers.Select(unwrap).Where(c=>c).ToArray();
var gaze=d.customEyeLookSettings;
log.AppendLine("actual="+targets[index]+" native="+d.enableFaceTracking+" gaze="+gaze.eyeGazeMode+" eyelids="+gaze.eyelidType);
log.AppendLine("metrics="+string.Join("|",new[]{fxBase?fxBase.layers.Length:-1,fxBase?fxBase.parameters.Length:-1,fx?fx.animationClips.Distinct().Count():-1,
    all.Sum(c=>c.layers.Length),all.Sum(c=>c.parameters.Length),ep?paramsList.Length:-1,ep?paramsList.Count(p=>p.networkSynced):-1,ep?ep.CalcTotalCost():-1}));
log.AppendLine("unreadable/default="+string.Join(",",d.baseAnimationLayers.Concat(d.specialAnimationLayers).Where(l=>!l.animatorController||!unwrap(l.animatorController)).Select(l=>l.type.ToString())));
var menus=new HashSet<VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionsMenu>();
Action<VRC.SDK3.Avatars.ScriptableObjects.VRCExpressionsMenu> walk=null;
walk=m=>{if(!m||!menus.Add(m))return;foreach(var control in m.controls){
    log.AppendLine("menu="+m.name+"/"+control.name+" type="+control.type+" key="+(control.parameter==null?"":control.parameter.name)+" value="+control.value+" axes="+string.Join(",",control.subParameters.Select(p=>p.name)));
    walk(control.subMenu);
}};walk(d.expressionsMenu);
if(ep)foreach(var p in paramsList)log.AppendLine("expression="+p.name+"/"+p.valueType+"/"+p.defaultValue+" saved="+p.saved+" synced="+p.networkSynced);
var declared=new HashSet<string>(all.SelectMany(c=>c.parameters).Where(p=>p.type==AnimatorControllerParameterType.Float).Select(p=>p.name));
if(d.faceTrackingParameterBehaviors!=null)foreach(var b in d.faceTrackingParameterBehaviors){
    log.AppendLine("behavior="+JsonUtility.ToJson(b));
    if(b.targetMode.ToString()=="ForwardToAnimator"&&!declared.Contains(b.outputParameterName))log.AppendLine("missingFloat="+b.outputParameterName);
}
var missing=new HashSet<string>();
foreach(var rc in controllers){
    var c=unwrap(rc); if(!c)continue;
    var seen=new HashSet<Motion>();
    Action<Motion,string> tree=null;
    tree=(m,where)=>{
        var t=m as UnityEditor.Animations.BlendTree;
        if(!t||!seen.Add(m))return;
        var next=where+"/"+t.name;
        log.AppendLine("tree="+next+" type="+t.blendType+" axes="+t.blendParameter+","+t.blendParameterY+" children="+string.Join(";",t.children.Select(ch=>(ch.motion?ch.motion.name:"missing")+"@"+ch.directBlendParameter+":"+ch.threshold+":"+ch.position)));
        foreach(var ch in t.children)tree(ch.motion,next);
    };
    Action<UnityEditor.Animations.AnimatorStateMachine,string> walkMachine=null;
    walkMachine=(sm,at)=>{
        foreach(var child in sm.states){
            var state=child.state;var where=at+"/"+state.name;
            foreach(var b in state.behaviours.Where(x=>x)) log.AppendLine("stateBehaviour="+where+"/"+b.GetType().Name+" "+JsonUtility.ToJson(b));
            if(detail) {
                log.AppendLine("state="+where+" WD="+state.writeDefaultValues+" motion="+(state.motion?state.motion.name:"-")+" inputs="+string.Join(",",new[]{state.speedParameter,state.timeParameter,state.mirrorParameter,state.cycleOffsetParameter}));
                tree(state.motion,where);
            }
        }
        if(detail)foreach(var t in sm.states.SelectMany(ch=>ch.state.transitions).Cast<UnityEditor.Animations.AnimatorTransitionBase>().Concat(sm.anyStateTransitions).Concat(sm.entryTransitions))
            foreach(var cond in t.conditions)log.AppendLine("condition="+at+"/"+cond.parameter+" "+cond.mode+" "+cond.threshold);
        foreach(var sub in sm.stateMachines)walkMachine(sub.stateMachine,at+"/"+sub.stateMachine.name);
    };
    foreach(var layer in c.layers){var at=c.name+"/"+layer.name;log.AppendLine("layer="+at+" weight="+layer.defaultWeight+" mask="+(layer.avatarMask?layer.avatarMask.name:"-"));walkMachine(layer.stateMachine,at);}
    if(detail)foreach(var p in c.parameters)log.AppendLine("parameter="+c.name+"/"+p.name+":"+p.type+" "+p.defaultFloat+"/"+p.defaultInt+"/"+p.defaultBool);
    foreach(var clip in rc.animationClips.Distinct())foreach(var b in AnimationUtility.GetCurveBindings(clip).Concat(AnimationUtility.GetObjectReferenceCurveBindings(clip))){
        var t=b.path.Length==0?avatar.transform:avatar.transform.Find(b.path);
        if(!t||(b.propertyName.StartsWith("blendShape.")&&(!t.GetComponent<SkinnedMeshRenderer>()||!t.GetComponent<SkinnedMeshRenderer>().sharedMesh||t.GetComponent<SkinnedMeshRenderer>().sharedMesh.GetBlendShapeIndex(b.propertyName.Substring(11))<0)))missing.Add(b.path+":"+b.propertyName);
        if(detail)log.AppendLine("curve="+clip.name+"|"+b.path+"|"+b.type.Name+"|"+b.propertyName);
    }
}
foreach(var n in missing.OrderBy(z=>z))log.AppendLine("missingBinding="+n);
