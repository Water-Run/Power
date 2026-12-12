# 开发状态

[English](DEVELOPMENT_STATUS.md) · **简体中文** · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · [한국어](DEVELOPMENT_STATUS.ko.md) · [Deutsch](DEVELOPMENT_STATUS.de.md) · [Español](DEVELOPMENT_STATUS.es.md) · [Italiano](DEVELOPMENT_STATUS.it.md) · [Português](DEVELOPMENT_STATUS.pt-BR.md)

Power! 已有托管仿真核心、共享模型文档与可移植资产、无头 CLI、MCP 智能体服务,以及准备好的 Unity 工作室。合成实验室演练发动机、变速器、液压与电气行为。完整动力总成、协调的 ECU/TCU 控制、实测标定,以及已验收的 Unity 桌面应用仍未完成。

## 当前实现

| 领域 | 已实现 | 剩余验收 |
|---|---|---|
| 核心 | 显式单位与稳定 ID;不可变编译;有界整数时间;可观察账本;回放、取消、独立分支与整批回滚 | 长期运行与完整动力总成证据 |
| 发动机 | 封闭/开放气缸、滑块—曲柄压力功、双向气体流动、曲轴定时气门、壁面传热与预设预混燃烧 | 详细进/排气、点火、机械损失、更丰富的热化学与实测发动机行为 |
| 燃油 | 循环计量、泵供柔性油轨、有限油箱、守恒泄压回流、油膜蒸发、物理针阀与有界闭合预测; [油箱几何与有限气相空间](TANK_HEADSPACE.zh-CN.md); [燃油相平衡与液体供给边界](FUEL_PHASE_EQUILIBRIUM.zh-CN.md); [有限体积油箱相平衡](TANK_PHASE_EQUILIBRIUM.zh-CN.md); [轴驱动相变燃料泵](FUEL_CHAMBER_PUMP.zh-CN.md); [冻结汽相质量分数的燃油喷流与有限体积接收腔](FUEL_DISCHARGE.zh-CN.md); [可压缩平衡燃料管路](EQUILIBRIUM_FUEL_DUCT.zh-CN.md); [轴驱动可压缩燃料腔室](COMPRESSIBLE_FUEL_CHAMBER.zh-CN.md); [冻结相态可压缩燃料喷嘴](COMPRESSIBLE_FUEL_NOZZLE.zh-CN.md); [平衡燃料喷嘴输运](EQUILIBRIUM_FUEL_NOZZLE.zh-CN.md); [有限速率燃料相变弛豫](RELAXING_FUEL.zh-CN.md); [相变弛豫燃料泵与冻结相态计量](RELAXING_FUEL_BOUNDARIES.zh-CN.md) · [变截面喷嘴内的燃料停留时间](RELAXING_FUEL_NOZZLE.zh-CN.md) | 用喷嘴实测数据检验流量与相变时间。解析喷雾输运并接入相容的燃烧接收腔。 |
| 变速器 | 静摩擦/滑摩离合器、接触驱动、有符号齿轮/行星排、映射式变矩器/锁止,以及带已分解行星自转/轨道惯量的七前进/倒挡 DCT 与四前进/倒挡 Ravigneaux 路径 | 啮合柔性/损失与载荷分配、DCT 执行、完整 AT 压力/换挡控制与实测油路、协调换挡、实测损失与更丰富的变矩器行为 |
| 液压 | 柔性容积、节流、带显式泄漏/黏性阻力的泵、泄压、动态活塞、计量滑阀与有限能量气体蓄能器 | 实测阀门/蓄能器/泵图谱、密封摩擦、空化与完整变速器液压 |
| 电气 | RL 电机、互易变电感电磁铁、有限电量电池、电阻/RC 极化、平均占空比变换与附件 | 实测化学/热行为、BMS、电流控制与完整供电集成 |
| 控制 | 采样压力 PI、针阀剂量/闭合控制、分阶段 DCT 交接与通过实际锁止确认的压力反馈 AT 换挡 | ECU/TCU 扭矩协调、传感器、执行器与故障处理 |
| 文档与资产 | 69 个 JSON/CLI 实验、68 个 MCP 示例，资产 v42 及 v1-v41 读取支持 | 工作台编辑/保存与标定模型集合 |
| 智能体 | 十二个由 schema 定义的 MCP 工具;紧凑证据、修订检查与可操作诊断 | 面向剩余物理/控制范围的完整工作流 |
| Unity | 模型导入、精确节拍回放、示意 3D 元件、控件、重置与已准备的生命周期测试 · 可选择通道的曲线图 | Editor / Play / Player / IL2CPP · 模型图编辑与保存 |
| 原生存档 | Zig 0.15.2 研究原型、保留的 ABI 与原始源码溯源 | 历史参考;托管迁移与完整功能保持分离 |

核心与 Assets 同时面向 `net10.0` 与 `netstandard2.1`;核心没有 Unity、传输、模型提供商或第三方依赖。Unity Assets 脚本使用 C# 9。Unity 加载由外部 SDK 构建的 Standard 程序集;它不编译 .NET 10/C# 14 源码。

固定喷嘴允许燃料双向流动。每个单元记录蒸汽质量，以及燃料从任一端进入后的平均停留时间。 [变截面喷嘴内的燃料停留时间](RELAXING_FUEL_NOZZLE.zh-CN.md)

运行 `relaxing-fuel-nozzle`，读取内部单元的 `mean_residence_time`，单位为秒。初始燃料从零开始计时。新流入的燃料从子步中点开始计时。均值按质量加权，采用净质量通量，不跟踪单个液滴。

[液体入口动量参考](LIQUID_COLUMN.zh-CN.md) · [有限液体燃油管路动量](FUEL_INERTIAL_PIPE.zh-CN.md)

## 证据与限制

规定的串行 `dotnet run --file tools/Build.cs -- verify` 覆盖两个程序集目标、实际 MCP 进程、全部实验室、Zig 存档和 C# ABI。计数、结果和日志路径见 [VALIDATION.md](VALIDATION.md)。在 .NET 10 上运行的 Standard 程序集检查不代表 Unity 运行时验收。

燃油供给包含[有限油箱](LIQUID_FUEL_TANK.zh-CN.md)和[可追踪的泄压回流](LIQUID_FUEL_RETURN.zh-CN.md)，保留质量、热能、化学能和压力功账本。[液压 AT 控制器](AT_CONTROL.zh-CN.md)调节执行器压力并确认实际挡域/锁止。独立参考与完整事务为这些研究模型提供证据；完整 ECU/TCU 协调和实测硬件行为仍待完成。

当前环境未设置 `POWER_UNITY_EDITOR`。工作室导入、回放和已准备的测试仍需实际 Editor/Play、渲染及 Player/IL2CPP 证据。

全部参数仍为 `unverified`。EA211 DJS + DQ200 和 PSA EC5 + AT8 在 [assets/samples](../assets/samples) 中保留完整边界和证据清单。缺失的 OEM 测量仍保持缺失。许可证和历史源码出处保持完整。

CLI `list-labs`、MCP 示例发现和串行验证共用[一份实验室目录](../assets/labs/catalog.json)。验证会检查目录是否覆盖每个实验室源文件。

## 整车样本依据

两套候选配置均为暂定。下表统计两份来源清单中的条目数。已确认的参数各有适用范围，标定还需核实供体车辆、发动机图谱和变速器数据。

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

先核实供体车辆身份和发动机图谱。DQ200 还需确认主减速比与离合器数据，四挡 AT8 还需确认变矩器、锁止与液压数据。

## 下一步开发顺序

1. 用喷嘴实测数据检验流量与相变时间。解析喷雾输运并接入相容的燃烧接收腔。
2. 用点火控制、进/排气动力学、机械损失与更丰富的热化学扩展发动机。保留完整的发动机目标。
3. 扩展 DCT 驱动及实测行星排/AT 液压，再基于现有采样 DCT 和 AT 控制器协调 ECU/TCU 扭矩请求与换挡。加入实测传感器、执行器和可恢复故障。
4. 用 `unity-test` 在编辑器中检查通道选择与回放，再验证 Player/IL2CPP。模型图编辑与保存仍待实现。
5. 在声明标定样本或发布就绪之前,为两套目标动力总成取得实测图谱、OEM 数据与不确定度预算。
