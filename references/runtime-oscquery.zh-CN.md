# 客户端只读验收

1. 核实当前账号加载的确是目标。仅使用已授权本机 VRChat 的 OSCQuery HTTP 端口。从当前客户端的 VRChat-Client 服务公告或客户端启动日志确认端口；每次启动都可能变化。不猜固定地址、扫描端口或把 OSC UDP 端口当 HTTP。只查询当前目标的必要键，不枚举账户、不写 OSC。未提供服务时报告不可用。
2. 用 Unity MCP 在本地比对当前目标的 PipelineManager.blueprintId 与 /avatar/change，输出布尔值。相同只能证明蓝图匹配，不能确定服务器修订；不同则停止归因。不要把标识写入 Skill、报告或命令行。先复核默认值、已保存值和眼、口开关，再安排正视、四向、眨眼、张嘴和回中。
3. 由实际构建的 Forwarded Parameters（包括大小写和斜线）组成清单，另加 UserEyeTracking、UserFaceTracking、实际菜单开关、平滑和可用内部值。使用 [oscquery-check.js](../scripts/oscquery-check.js) 只读采样。独立 CLI：`bun scripts/oscquery-check.js <已确认HTTP端口> UserEyeTracking UserFaceTracking <实际眼口参数…>`。CLI 不知 Unity 目标，confirmed=null 必须另行比对；也可以从同一 Bun 环境调用 `await sample({port,keys,count:20,interval:250,matches:async id=>…})`，回调在本地核验，仅返回一致与否。脚本不返回蓝图 ID，若采集中切换 Avatar 则丢弃该批数据。
4. 比较每项有效样本数、变化次数的线索（unique 是不同值数量）、最小最大值和丢失。未公开、404、写入专用、无权限或超时不是零。原始输入流若只写，不用 OSCQuery 声称看到硬件原始值。20 次变化证明转发有活动，不证明轴向或画面正确；按动作时段分段采样并与观看者观察比对。

| 现象 | 下一项可证伪检查 |
| --- | --- |
| 眼口都没数据 | 核对蓝图和修订、追踪源是否支持原生协议、授权与启用状态、发送端和实际模式。 |
| 嘴在变、视线和眼睑停在中立 | 查真实原始眼部来源、启用态 Tracking Control、Eye Gaze Mode、Eyelids Type、转发参数；别因手工写 Animator 成功就排除上游。 |
| 转发值在变而中间轴不变 | 检查平滑极值、缩放 0、门控、写回层及构建后二次重命名。 |
| 轴在变而眼球不动或外凸 | 检查 FX/骨骼分工、眼睑修正和着色器，转到眼眶分离测试。 |
| 仅远端异常 | 区分本地和远端平滑，复查原编码替代、手动摇杆同步和观察者实测。 |

修复后由用户确认上传版本和切换完成，再以同一动作序列复测。
