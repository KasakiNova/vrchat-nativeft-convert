# 独立交付与 Prefab 安全

1. 记录场景脏状态、目标实例源路径、Prefab 类型、上传蓝图是否已绑定（不输出 ID）、激活状态与用户覆盖。区分“修改当前上传实例”和“交付独立源”。已有上传实例仅修 Prefab 继承的项；若属性有 Override，核对来源和意图，不能盲目 Apply All/Revert All。独立副本避免继承他人的上传身份，不改原件和已关联的上传蓝图。不得为清理测试痕迹保存其他未提交场景编辑。
2. 解析场景覆写资源及递归依赖，用 AssetDatabase.CopyAsset 复制可写源，保留相对目录防止同名冲突。以源路径、类型和 local file ID 配对子资产，核实名称与唯一性；重导入导致 ID 不一致时按实际子资产重新确认，别手改序列化 ID。只遍历 OUT 内可写对象的 SerializedObject 引用和副本组件，按表重定向，含 Override、动画对象引用曲线、菜单递归、网格及材质。记录共享资源使用者。不得用保存整个场景或 SaveAssets 代替定向保存。
3. **FBX 外部材质。** Renderer 已指向新材质但依赖仍在外部时，对目录内文件逐个查非递归依赖找第一条跨界边。仅在确认属于副本且允许修改时操作：

```csharp
// copiedFbx 为 OUT 内复制的 FBX；localMaterials 是原材质到已核实独立材质的映射。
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

重导入后重新加载引用，验证骨骼、子网格顺序、材质和纹理。若只允许检查，不执行上述写入。检查模板脚本编译错误，域重载后重新确认项目、目标和保护基线。
4. **三份清单。** ① Prefab 的序列化依赖；② Editor 目录下的 NDMF 注册、构建回调、asmdef、配置、动态查找资源及其依赖；③ 外部必需包、版本与安装来源。用 validate-prefab 列候选，并显式传入适配器相对路径。全局插件可完全不出现在 GetDependencies(prefab) 中；数量为零不能证明独立。只分发 Prefab 或仅勾选自动依赖可能漏掉适配器。交付整个 OUT 和必需包清单，别复制受限的 SDK/第三方脚本。
5. 从磁盘重新加载，确认 Regular/有意保留的 Variant、蓝图、覆盖、缺件和冲突。不同副本在独立预览中使用不同实例名；路径依赖名称时分开构建并保留原名。若有干净测试工程，安装规定版本后只导入实际交付清单，重新编译、实例化、构建并对照第 7 节及动作。无第二个工程则报告“原工程复建通过，跨工程未验证”。
