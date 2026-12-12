# 发动机开发恢复笔记

[English](NEXT_ENGINE_STEP.md) · **简体中文** · [Français](NEXT_ENGINE_STEP.fr.md) · [Русский](NEXT_ENGINE_STEP.ru.md) · [日本語](NEXT_ENGINE_STEP.ja.md) · [한국어](NEXT_ENGINE_STEP.ko.md) · [Deutsch](NEXT_ENGINE_STEP.de.md) · [Español](NEXT_ENGINE_STEP.es.md) · [Italiano](NEXT_ENGINE_STEP.it.md) · [Português](NEXT_ENGINE_STEP.pt-BR.md)

## 接续位置

固定喷嘴允许燃料双向流动。每个单元记录蒸汽质量，以及燃料从任一端进入后的平均停留时间。 [变截面喷嘴内的燃料停留时间](RELAXING_FUEL_NOZZLE.zh-CN.md)

运行 `relaxing-fuel-nozzle`，读取内部单元的 `mean_residence_time`，单位为秒。初始燃料从零开始计时。新流入的燃料从子步中点开始计时。均值按质量加权，采用净质量通量，不跟踪单个液滴。

## 下一步开发

用喷嘴实测数据检验流量与相变时间。解析喷雾输运并接入相容的燃烧接收腔。

## 验收

为新方程提供独立解析或极限参考、完整质量/能量账本及适当的步长细化。保持整批回滚、取消、分支、稳定通道、资产回放和旧资产读取。之后继续点火、进/排气、机械损失、变速器驱动与 ECU/TCU 协同控制。

相间滑移、喷雾、移动喉口和临界流量预测均未经验证。参数仍为 `unverified`。

[DEVELOPMENT_STATUS.zh-CN.md](DEVELOPMENT_STATUS.zh-CN.md) · [ROADMAP.zh-CN.md](ROADMAP.zh-CN.md) · [VALIDATION.zh-CN.md](VALIDATION.zh-CN.md)

[冻结汽相质量分数的燃油喷流与有限体积接收腔](FUEL_DISCHARGE.zh-CN.md)
