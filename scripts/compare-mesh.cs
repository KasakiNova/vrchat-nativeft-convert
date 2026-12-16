var leftMesh=skins[0].sharedMesh;var rightMesh=skins[1].sharedMesh;
var same=leftMesh==rightMesh||(leftMesh.vertexCount==rightMesh.vertexCount&&leftMesh.vertices.SequenceEqual(rightMesh.vertices)&&leftMesh.triangles.SequenceEqual(rightMesh.triangles));
var points=new[]{new List<Vector3>(),new List<Vector3>()};
var neutral=new Vector3[2][];
var common=new Dictionary<int,int>();
for(int k=0;k<leftMesh.blendShapeCount;k++){
    int id=rightMesh.GetBlendShapeIndex(leftMesh.GetBlendShapeName(k));if(id>=0)common[k]=id;
}
log.AppendLine("topology="+same+" commonShapes="+common.Count+" source="+leftMesh.blendShapeCount+" target="+rightMesh.blendShapeCount);
Action capture=()=>{
    for(int j=0;j<2;j++){
        skins[j].BakeMesh(baked[j]);baked[j].GetVertices(points[j]);
        // Rotation-only head frame retains world scale in metres.
        var inv=Matrix4x4.TRS(heads[j].position,heads[j].rotation,Vector3.one).inverse;
        var tr=inv*skins[j].transform.localToWorldMatrix;
        for(int k=0;k<points[j].Count;k++)points[j][k]=tr.MultiplyPoint3x4(points[j][k])*1000f;
    }
};
capture();for(int j=0;j<2;j++)neutral[j]=points[j].ToArray();
Func<int,string> probes=j=>string.Join(",",reads[j].Select(k=>controls[j][slots[j][k][0]].GetFloat(k).ToString("G7",System.Globalization.CultureInfo.InvariantCulture)));
var eyes=new[]{HumanBodyBones.LeftEye,HumanBodyBones.RightEye};
var q0=animators.Select(a=>eyes.Select(b=>a.GetBoneTransform(b)).Select(t=>t?t.localRotation:Quaternion.identity).ToArray()).ToArray();
Action<int,string> record=(row,label)=>{
    capture();var mag=new float[2];float worst=0,delta=0;int vertex=-1;
    for(int j=0;j<2;j++)for(int k=0;k<points[j].Count;k++)mag[j]=Mathf.Max(mag[j],(points[j][k]-neutral[j][k]).sqrMagnitude);
    if(same)for(int k=0;k<points[0].Count;k++){var dd=(points[0][k]-points[1][k]).sqrMagnitude;if(dd>worst){worst=dd;vertex=k;}}
    string shape="-";
    foreach(var p in common){var diff=Mathf.Abs(skins[0].GetBlendShapeWeight(p.Key)-skins[1].GetBlendShapeWeight(p.Value));if(diff>delta){delta=diff;shape=leftMesh.GetBlendShapeName(p.Key);}}
    log.AppendLine("sample="+ids[row]+"|"+label+"|mm="+(same?Mathf.Sqrt(worst).ToString("G6"):"unmatched")+"|vertex="+vertex+"|response="+Mathf.Sqrt(mag[0])+","+Mathf.Sqrt(mag[1])+"|weight="+(common.Count>0?delta.ToString("G6"):"unmatched")+"|shape="+shape+"|drive="+probes(0)+"/"+probes(1));
    for(int j=0;j<2;j++){
        var angles=eyes.Select((b,i)=>{var t=animators[j].GetBoneTransform(b);return t?Quaternion.Angle(q0[j][i],t.localRotation).ToString("F3"):"n/a";});
        log.AppendLine("eyes="+j+":"+string.Join(",",angles));
        foreach(var region in regions[j]){
            var center=Vector3.zero;float front=float.NegativeInfinity;int n=0;
            foreach(var k in region.Value.Skip(1)){center+=points[j][k]-neutral[j][k];front=Mathf.Max(front,points[j][k].z-points[j][region.Value[0]].z);n++;}
            log.AppendLine("region="+j+":"+region.Key+" shift="+(center/n).ToString("F4")+" front="+front);
        }
    }
};
record(0,"neutral");
for(int row=1;row<ids.Length;row++){
    int last=0;
    foreach(int step in checkpoints){play(row,step-last);last=step;record(row,"t"+step);}
    if(release>0){play(0,release);record(row,"reset");}
}
