# Standalone Delivery and Prefab Safety

1. Record the scene’s dirty state, the target instance’s source path, the Prefab type, whether an upload blueprint is linked (do not output the ID), the active state, and user overrides. Distinguish between “modifying the current upload instance” and “delivering a standalone source.” For an existing upload instance, fix only items inherited from the Prefab. If a property has an Override, verify its origin and intent. Do not blindly use Apply All/Revert All. Ensure that a standalone copy does not inherit someone else’s upload identity. Leave the original and its linked upload blueprint unchanged. Do not save other uncommitted scene edits just to clean up after testing.
2. Resolve assets referenced by scene overrides and their recursive dependencies. Use AssetDatabase.CopyAsset to copy writable source assets. Preserve relative directory paths to prevent name collisions. Match sub-assets by source path, type, and local file ID. Verify their names and uniqueness. If IDs no longer match after reimport, check the actual sub-assets again to confirm the matches. Do not edit serialized IDs manually. Traverse only SerializedObject references on writable objects within OUT and components of the copy. Redirect references according to the mapping table, including Overrides, animation object reference curves, nested menus, meshes, and materials. Record which objects use shared assets. Do not save the entire scene or use SaveAssets in place of targeted saves.
3. **External FBX materials.** If the Renderer already points to the new material but a dependency still lies outside the directory, check each file’s non-recursive dependencies to find the first dependency edge that crosses the directory boundary. Proceed only after confirming that the FBX belongs to the copy and that you have permission to modify it:

```csharp
// copiedFbx is the FBX copy in OUT; localMaterials maps original materials to verified independent copies.
var importer = AssetImporter.GetAtPath(copiedFbx);
var remaps = importer.GetExternalObjectMap();
bool changed = false;
foreach (var pair in remaps) {
    var source = pair.Value as Material;
    Material local;
    if (!source || !localMaterials.TryGetValue(source, out local) || !local || local == source) continue;
    importer.AddRemap(pair.Key, local);
    changed = true;
}
if (changed) importer.SaveAndReimport();
```

Reload references after reimport. Verify the bones, submesh order, materials, and textures. If you have permission to inspect only, do not perform the writes above. Check the template scripts for compilation errors. After a domain reload, reconfirm the project, target, and protection baseline.
4. **Three inventories.** ① The Prefab’s serialized dependencies; ② NDMF registrations, build callbacks, asmdef files, configuration, dynamically located assets, and their dependencies under the Editor directory; ③ required external packages, their versions, and installation sources. Use validate-prefab to list candidates and explicitly pass the adapter’s relative path. Global plugins may be entirely absent from GetDependencies(prefab). A count of zero does not prove that the Prefab is self-contained. Distributing only the Prefab or relying solely on automatic dependency inclusion may omit the adapter. Deliver the entire OUT directory and the list of required packages. Do not copy SDK or third-party scripts subject to redistribution restrictions.
5. Reload from disk. Check the Prefab type (Regular or an intentionally retained Variant), blueprint, overrides, missing components or assets, and conflicts. Use distinct instance names for different copies in isolated previews. If paths depend on names, build the copies separately and preserve the original names. If a clean test project is available, install the specified versions, then import only the items on the actual delivery manifest. Recompile, instantiate, and build. Check the results against Section 7 and verify the actions. If no second project is available, report “Rebuild passed in the original project; cross-project compatibility not verified.”
