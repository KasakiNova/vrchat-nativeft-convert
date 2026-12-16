# VRChat NativeFT Convert

[English](README.md) · 简体中文

将 VRChat Avatar 从传统 OSC 或 VRCFaceTracking 输入迁移到 **VRChat 原生面部捕捉（NativeFT）**。这个 Skill 通过 Unity MCP 追踪模型的实际驱动，保留已有控件，并将导出的可复用 Prefab 与原版对照。

## 快速开始

1. 将仓库安装到代理会扫描的技能目录，文件夹命名为 `vrchat-nativeft-convert`。保留 [英文主入口](SKILL.md)、[中文技能说明](SKILL.zh-CN.md)、`references/`、`scripts/` 和 `templates/`。使用 `~/.agents/skills` 的代理可以运行：

   ```sh
   git clone https://github.com/KasakiNova/vrchat-nativeft-convert.git ~/.agents/skills/vrchat-nativeft-convert
   ```

2. 在 Unity 中打开 Avatar 工程。使用支持 NativeFT 的 Avatars SDK，保留原面捕插件以便对照。通过 **Unity MCP** 将代理连接到正确的 Unity 编辑器实例。安装 [Bun](https://bun.sh/) 以运行配套脚本。必要时重新加载技能列表。
3. 先进行只读检查。把 `MyAvatar` 替换成准确的层级路径或工程内的 Prefab 路径。

   > 使用 vrchat-nativeft-convert 检查 MyAvatar。识别眼部和嘴部的驱动来源，记录现有控件与同步成本，说明迁移风险。不要保存修改。

4. 确认原版和目标后，再执行转换。

   > 使用 vrchat-nativeft-convert 将 MyAvatar 转换为 NativeFT。保留原版、灵敏度滑块和开关，导出 Prefab 后与原版对照并报告差异。不要上传。

## 交付内容

默认输出到 `Assets/NativeFT_Convert/<Avatar Name>/`，也可以指定 `Assets/` 下的其他文件夹。完成转换后会交付可复用 Prefab、配套资源和[转换前后对比报告](templates/conversion-report.zh-CN.md)，列出动画层、参数、动画片段和同步成本。请同时保留必需的 Editor 适配器和包依赖。

Skill 包含 [Hash 类静态控制器](references/hash-conversion.zh-CN.md) 和 [TriturboFT 构建期方案](references/triturboft-conversion.zh-CN.md) 的迁移方法。对于其他插件或混合配置，会先按子系统确认实际驱动。[NDMF 适配器模板](templates/ndmf-nativeft-adapter.cs) 依赖特定控制器结构，请按工程实际配置适配后再安装。

## 验证

在仓库根目录运行独立自检：

```sh
bun scripts/self-check.js
```

自检覆盖样本生成、表达式计算和输入校验。Avatar 实播需要 Unity MCP。[验收手册](references/acceptance-criteria.zh-CN.md) 包含 522 组眼部姿势、357 组面部样本、独立输入键、倍率、平滑及本地与远端行为。`scripts/` 内的 C# 文件是由 [unity.js](scripts/unity.js) 拼装的方法片段，请放在 Unity 工程的 Assets 目录之外。

Unity 预览一致不能证明真实硬件输入和远端同步正常。可用 [OSCQuery 只读诊断](references/runtime-oscquery.zh-CN.md) 检查客户端输入，并在 VRChat 内核对实际画面。上传需要用户单独明确授权。

## 许可

[MIT](LICENSE) · 版权所有 © 2026 KasakiNova。第三方 Avatar、插件及 SDK 遵循各自的许可。
