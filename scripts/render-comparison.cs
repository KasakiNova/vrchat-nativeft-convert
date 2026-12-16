var pr=new PreviewRenderUtility();var sheet=new Texture2D(tiles*size,2*size,TextureFormat.RGB24,false);
try{
    var sample=new GameObject("Face preview");pr.AddSingleGO(sample);
    var filter=sample.AddComponent<MeshFilter>();var renderer=sample.AddComponent<MeshRenderer>();
    var cam=pr.camera;cam.orthographic=true;cam.orthographicSize=halfHeight;cam.nearClipPlane=.001f;cam.farClipPlane=100;
    cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.gray;pr.ambientColor=Color.gray;
    pr.lights[0].intensity=1.05f;pr.lights[0].transform.rotation=Quaternion.Euler(25,155,0);pr.lights[1].intensity=.3f;
    for(int row=0;row<ids.Length;row++){
        if(row>0)play(row,checkpoints.Last());
        for(int j=0;j<2;j++){
            skins[j].BakeMesh(baked[j]);baked[j].RecalculateBounds();
            filter.sharedMesh=baked[j];renderer.sharedMaterials=skins[j].sharedMaterials;
            sample.transform.position=skins[j].transform.position;sample.transform.rotation=skins[j].transform.rotation;
            sample.transform.localScale=skins[j].transform.lossyScale;
            var a=animators[j];var l=a.GetBoneTransform(HumanBodyBones.LeftEye);var r=a.GetBoneTransform(HumanBodyBones.RightEye);
            var center=(l&&r?(l.position+r.position)/2:heads[j].position)+heads[j].rotation*offset;
            var dir=heads[j].rotation*Quaternion.Euler(0,yaw,0)*Vector3.forward;
            cam.transform.position=center+dir*halfHeight*6;cam.transform.rotation=Quaternion.LookRotation(-dir,heads[j].up);
            pr.BeginStaticPreview(new Rect(0,0,size,size));pr.Render(false,false);
            var tile=pr.EndStaticPreview();try{sheet.SetPixels(row*size,(1-j)*size,size,size,tile.GetPixels());}finally{UnityEngine.Object.DestroyImmediate(tile);}
        }
        if(release>0)play(0,release);
    }
    sheet.Apply();log.AppendLine("image="+System.Convert.ToBase64String(sheet.EncodeToPNG()));
}finally{pr.Cleanup();UnityEngine.Object.DestroyImmediate(sheet);}
