// Modify only clone-local serialized settings before each NDMF build.
var namesByActor=new List<string[]>();
foreach(var actor in actors){
    var scaleGroupNames=new List<string>();int changed=0;
    foreach(var comp in actor.GetComponentsInChildren<MonoBehaviour>(true).Where(c=>c&&c.GetType().Name=="QuantizationParametersCreator")){
        if(EditorUtility.IsPersistent(comp))throw new InvalidOperationException("Refusing persistent asset");
        var so=new SerializedObject(comp);var list=so.FindProperty("m_OverrideSettings");
        if(list==null||!list.isArray)throw new InvalidOperationException("Unknown override schema");
        for(int i=0;i<list.arraySize;i++){
            var element=list.GetArrayElementAtIndex(i);
            var k=element.FindPropertyRelative("m_ParameterName").stringValue;
            var value=element.FindPropertyRelative("m_ScaleFactor");scaleGroupNames.Add(k);
            log.AppendLine("scaleSource="+actor.name+"/"+comp.name+"/"+k+"="+value.floatValue);
            if(groups.Length==0||groups.Contains(k)){value.floatValue=gain;changed++;}
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }
    if(changed==0||groups.Except(scaleGroupNames).Any())throw new InvalidOperationException("Requested scale group missing on "+actor.name);
    namesByActor.Add(scaleGroupNames.OrderBy(n=>n).ToArray());
}
log.AppendLine("gain="+gain+" sameGroups="+namesByActor[0].SequenceEqual(namesByActor[1]));
