// A target is an exact scene hierarchy path, or a project-relative Prefab asset path.
var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || !sc.IsValid())
    throw new InvalidOperationException("Require a ready editor in edit mode");
var log = new System.Text.StringBuilder();
Func<GameObject, VRC.SDK3.Avatars.Components.VRCAvatarDescriptor> desc = g => g.GetComponent<VRC.SDK3.Avatars.Components.VRCAvatarDescriptor>();
Func<string,GameObject> resolve = id => {
    if (id.StartsWith("Assets/", StringComparison.Ordinal) && id.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(id);
        if (!asset || !desc(asset)) throw new InvalidOperationException("Missing Avatar Prefab: " + id);
        return asset;
    }
    return sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<VRC.SDK3.Avatars.Components.VRCAvatarDescriptor>(true))
        .Single(x => AnimationUtility.CalculateTransformPath(x.transform, null) == id).gameObject;
};
var roots = targets.Select(resolve).ToArray();
Func<string> fingerprint = () => {
    var hash = new Hash128();
    hash.Append(sc.path); hash.Append(sc.isDirty.ToString());
    foreach (var r in sc.GetRootGameObjects()) foreach (var t in r.GetComponentsInChildren<Transform>(true)) {
        hash.Append(EditorJsonUtility.ToJson(t.gameObject));
        foreach (var c in t.GetComponents<Component>()) if (c) hash.Append(EditorJsonUtility.ToJson(c));
    }
    foreach (var path in EditorUtility.CollectDependencies(roots.Cast<UnityEngine.Object>().ToArray()).Select(x=>AssetDatabase.GetAssetPath(x))
        .Concat(roots.Select(x=>AssetDatabase.GetAssetPath(x))).Where(p=>p.StartsWith("Assets/")).Distinct().OrderBy(p=>p)) {
        hash.Append(path); hash.Append(AssetDatabase.GetAssetDependencyHash(path).ToString());
    }
    return hash.ToString();
};
var before = fingerprint();
var preview = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
try {
    var actors = roots.Select(g=>(GameObject)UnityEngine.Object.Instantiate(g, preview)).ToArray();
    for (int j=0;j<actors.Length;j++) {
        var a = actors[j]; a.name=roots[j].name; a.SetActive(true);
        a.transform.position=Vector3.zero; a.transform.rotation=Quaternion.identity;
        if (inspect) {
            log.AppendLine("source="+targets[j]+" active="+roots[j].activeSelf+" kind="+PrefabUtility.GetPrefabAssetType(roots[j])+" blueprintBound="+roots[j].GetComponents<VRC.Core.PipelineManager>().Any(p=>!string.IsNullOrEmpty(p.blueprintId)));
            foreach(var c in a.GetComponentsInChildren<MonoBehaviour>(true).Where(b=>b)) {
                var type=c.GetType(); var pkg=UnityEditor.PackageManager.PackageInfo.FindForAssembly(type.Assembly);
                log.AppendLine("component="+type.FullName+" package="+(pkg==null?type.Assembly.GetName().Name:pkg.name+"@"+pkg.version)+" path="+AnimationUtility.CalculateTransformPath(c.transform,a.transform)+" enabled="+c.isActiveAndEnabled);
            }
            foreach(var r in a.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r=>r.sharedMesh && r.sharedMesh.blendShapeCount>0))
                log.AppendLine("mesh="+AnimationUtility.CalculateTransformPath(r.transform,a.transform)+" vertices="+r.sharedMesh.vertexCount+" shapes="+r.sharedMesh.blendShapeCount+" source="+AssetDatabase.GetAssetPath(r.sharedMesh));
        }
    }
    // The caller injects the selected build step here, on the copies only.
