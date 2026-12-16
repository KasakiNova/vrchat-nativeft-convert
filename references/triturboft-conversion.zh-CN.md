# 3.1 TriturboFT：保留调节能力，替换输入

**识别。** 已见 1.0.19 的包 ID 为 `com.triturbo.facetrackingframework`，组件类型为 `Triturbo.FaceTrackingFramework.QuantizationParameters.Runtime.QuantizationParametersCreator`。需同时确认目标引用的配置和预览中生成的量化、平滑或驱动树。核对眼、口各自的预设和实际 Override 动画；不同版本、HD/其他组合按本地结构重新识别。以下名称为定位示例，不是匹配契约。

1. **先画输入路径。** 分别记录 Local 和 Remote：旧原始轴（如 `FT/v2/`）或同步位解码 → 缩放及联动曲线 → 平滑 → 中间值（如 `Drive/FT/v2/`）→ 视线、表情修正、眼耳尾、语音补偿。查状态行为、用户开关及手动舌控的旁路。中间参数即使带有旧前缀也可能仍被使用。
2. **保留生成源。** 保存 Inspector 的缩放配置、菜单、用户默认值和开关，按真实键、轴符号、中立值及关联组接入 NativeFT。原版分眼 X/Y 时保留独立四轴。将 Forward to Animator 的 Float 接到现有缩放与平滑之前，避免直写最终权重绕开滑块。分别保留本地、远端的平滑来源，不把远端树整个替换成本地配置。
3. **选对构建阶段。** 若每次构建会重生控制器，在生成与 MA 合并完成后、最终裁剪前适配。按本机插件顺序选择执行点。适配器随 OUT 交付，仅匹配目标的显式标记和已确认的输入签名；检查 FX、参数、树和行为属于构建临时资产，遇到共享资产先隔离。缺层、重复匹配、类型错误或通道漏接时中止并列出差异。检查最终控制器而非只查源 FX，重建确认无重复层。
4. **处理旧同步依赖。** 只移除已替代的编码、解码、发送位和无消费者的代理。手动摇杆若借用了旧同步位，另行保留启用状态及方向值的同步，核对菜单参数、切换优先级、释放复位与预算。检查强制吐舌、双眼睑同步、瞳孔、手势禁用、语音补偿和耳尾；耳朵可能同时靠独立网格形态键和骨骼。
5. **防止眼追被接管。** 检查最终 FX 启用、禁用、重新启用以及手势、Action 状态里的 Tracking Control。使用 NativeFT 视线和眼睑的形态键方案，核对 Eye Gaze Mode 与 Eyelids Type 均为 FaceTracking；若旧 OSC 启用状态仍把 Eyes & Eyelids 设为 Animation，隔离验证后只把冲突状态改为 Tracking，保留用户权重开关。其他驱动按第 4 步定标。不能凭强制开关或向 Animator 写入数值断言客户端接收正常。

**完成条件：** 可从原始键追到最终驱动；重新构建会读取新的调节值；每个旧同步消费者有去向。若仍依赖 TriturboFT、构建插件及 Editor 适配器，明确要求保留整个 OUT 和所需包。

## 落地模板

[ndmf-nativeft-adapter.cs](../templates/ndmf-nativeft-adapter.cs) 适用已确认的双量化层、眼口 HD、同构 Local/Remote 和手动舌控布局。先对照预览产物逐项核实；不匹配时保留原件，修订模板后再部署。不得仅凭包版本启用。

1. 将模板复制到 OUT/Editor。给每个目标分配项目内唯一的类名、QualifiedName 和输入前缀，并让 Descriptor 转发到同一前缀；检查无其他 Avatar 匹配。模板的前缀只是域标识，先校验每个转发轴在真实驱动树中的消费者、生成层数量、开关状态名、控制器及临时资产来源。重复或缺失必须停止。测试无关 Avatar 构建不变。
2. 模板在 BuildPhase.Optimizing、AfterPlugin("nadena.dev.modular-avatar") 后运行。确认本版本的合并与裁剪顺序。按 FX 类型而非下标定位。对控制器、参数、树和追踪行为用 ctx.IsTemporaryAsset 验证。只修改该次构建临时对象，生成的新树用 ctx.AssetSaver.SaveAsset 持久到构建上下文，不能把临时树写回源。保留状态、遮罩、过渡和 Direct 并行权重。
3. 递归改 blendParameter、blendParameterY、每个子项的 directBlendParameter，children 数组修改后写回，已访问集合保护共享和递归。模板将 Local 的生成曲线接到 Remote 输入，另复制平滑节点并改用 FT/Remote/；先比对 Remote 是否有独立增益、额外子树或门控。有差异则保留远端专用逻辑并逐节点改线，不能覆盖。检查每条轴本地和远端真实可达，不能只看参数表。
4. 模板假定 FT/v2/ 属于已替代输入，Generated/FT/v2/ 是其内部产物。若其他功能共享前缀，先按消费者生成精确允许清单，不能套用清理条件。手动舌控示例 TongueControlActive、TongueXControl、TongueYControl 直接同步，验证接管、松开、恢复真实舌位、远端同步及预算。保持非手动正常口型。分别核对眼部状态行为、默认表情和从旧 Avatar 沿用的已保存菜单值。
5. 读取生成器 override 的参数名、组和实际输出。对照 `MouthRaiser` 和 `MouthRaiserLower` 这类不同配置时，分别向上下唇送相同的 0.36，单改组倍率再重建；旧值若恒定而新值随倍率变化，记录为偏差并追踪眉毛等关联修正。不能把“新倍率有效”误报为“原版等效”。同样核对每一组、每个被关联的轴。
