# 从响应反推映射

先查当前 SDK 和发送端支持的键、区间、默认值及计算顺序。旧参数的观测点应在解码之后、倍率和树之前。以下是两个已观察到的配置候选，**不代表厂商标准**。S 为角色侧别，P 为 MouthCornerPullS，T 为 MouthCornerSlantS，F 为 MouthFrownS，I/O 为 BrowInnerUpS/BrowOuterUpS，L/B 为 BrowLowererS/BrowPinchS。写入时展开完整名称。

| 行为 | 静态混合驱动示例 | 动态缩放驱动示例 |
| --- | --- | --- |
| 微笑/嘴角下压 | 0.8P + 0.2T − F | (P + T)/2 − F |
| 眉毛 | (I + O)/2 − 0.75L − 0.25B | (I + O)/2 − max(L,B) |
| 瞳孔（D、C 是两侧 EyeDilation、EyeConstrict） | 0.733 + 0.267max(D) − 0.733max(C) | 0.6 + 0.2sum(D) − 0.3sum(C) |
| 眼睑 | 0.75(1 − EyeClosedS) + 0.25EyeWideS | 同一候选，中立开度从原树确认 |
| 视线 | 左 X = InLeft−OutLeft，右 X = OutRight−InRight；两眼 Up−Down 取均值驱动共用 Y | 同一 X 候选，逐眼 Up−Down 分别驱动 Y |
| 脸颊 | 若只有整体吸腮，查原侧别、抑制和缩放，不能默认为双侧独立 | CheekPuffS − CheekSuckS 进入有符号树 |
| 口舌 | 下巴/舌横向 Right−Left，舌纵向 Up−Down；上、下唇偏移可能共享轴 | 确认 MouthX 是否取上下左右差的均值，LipPucker/LipFunnel 是否四象限均值，LipSuck 是否逐唇平均 |

**求值步骤。** 先测零输入和中立，逐个激活原始键，比较输出增量。相加与取最大值要用不等幅同向、强弱反向、过零、等强、边界附近和多输入叠加区分。对称输入 1/1 不能区分 0.8/0.2 和 0.5/0.5，单独激活 P 时才会得到 0.8 与 0.5。用未参与拟合的输入复验。分清负轴与只支持正权重的形态键、归一化与实际帧权重。检查是否二次取反、重复乘增益、过早截负、默认值漂移、遗漏 Set 权重或闭嘴/眨眼门控。优先使用已校准的斜率；找不到原始解码定义时报告映射假设。

**测试入口。** scripts/evaluate-expressions.js 的 compile 返回 keys 和 evaluate(raw)，只支持本工程实用子集；仅算术，不执行任意脚本，不自动饱和。传入实测中立字典，缺键默认报错；仅已确认零中立时显式补零。scripts/generate-test-matrix.js 的 independent(keys) 产生按键及不等幅样本。用旧版独立观测/曲线算预期，不允许拿目标公式本身造两端输入。模拟未覆盖 SDK 的实际顺序、设备、送入时序和网络，单列这些限制。
