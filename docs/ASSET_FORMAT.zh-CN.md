# 模型资产

[English](ASSET_FORMAT.md) · **简体中文** · [Français](ASSET_FORMAT.fr.md) · [Русский](ASSET_FORMAT.ru.md) · [日本語](ASSET_FORMAT.ja.md) · [한국어](ASSET_FORMAT.ko.md) · [Deutsch](ASSET_FORMAT.de.md) · [Español](ASSET_FORMAT.es.md) · [Italiano](ASSET_FORMAT.it.md) · [Português](ASSET_FORMAT.pt-BR.md)

`power.model.v1` JSON 是编写输入。`.powerasset` 文件为其他运行时携带模型与实验数据。`Power.Assets` 不依赖 JSON 库、Unity 或第三方包,并与核心一起为 .NET 10 和 .NET Standard 2.1 编译。

CLI 的 `export` 命令与 MCP 的 `export_model_asset` 工具使用同一个编码器。Unity 的 `ScriptedImporter` 把文件导入为 `PowerModelAsset`,并且只序列化数据字节。运行时解码这些字节,再次编译模型,不加载任意代码或已存储的 LU 分解。默认资产由 `tools/Build.cs` 生成,并可以从 JSON 重建。

```mermaid
flowchart LR
    JSON[power.model.v1 JSON] --> ENC[CLI export 或 export_model_asset]
    ENC --> FILE[.powerasset]
    FILE --> UNI[Unity ScriptedImporter]
    UNI --> RE[解码、重新编译、校验指纹]
```

## 当前版本 42

喷嘴记录依次保存元件索引、单元数、各截面面积、两项阻力、流体吸热比例和单元 ID。每个面积值均带单位。

| `power.asset.v42` | `relaxing_fuel_nozzle` |
|---|---|
| component_kind | 53 |
| fingerprint_tag | 47 |
| cells | N = 1..24 |
| face_areas | N + 1 |
| record_bytes | 56 + 16 × N |
| reported_states | 13 + N (+ 8 × N `relaxing_fuel`) |
| output_field | 123 mean_residence_time |
| unit | 55 Second |
| retained_asset_readers | power.asset.v1..v41 |

[变截面喷嘴内的燃料停留时间](RELAXING_FUEL_NOZZLE.zh-CN.md)

## 保留版本 41

`compressible_fuel_chamber` 可以控制 `relaxing_fuel` 储腔的体积。可逆轴功保持蒸气质量分数不变，化学弛豫作为独立的能量守恒源项处理。`compressible_fuel_nozzle` 在 `phase_mode` 为 `frozen` 时连接两个弛豫储腔，同时输运总质量、蒸气质量与滞止焓；实际电磁线圈、弹簧和行程限位可通过物理针阀计量开度。

| Identifier | Value |
|---|---|
| fingerprint_tag_relaxing_boundaries | 46 |
| relaxing_fuel_domain | 9 |
| compressible_fuel_chamber_kind | 50 |
| compressible_fuel_nozzle_kind | 51 |
| relaxing_fuel_duct_kind | 52 |
| relaxing_nozzle_phase_mode | 1 frozen |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| relaxing_fuel_material_record_bytes | 180 |
| fuel_chamber_record_bytes | 40 |
| compressible_nozzle_record_bytes | 68 |
| additional_binary_records | 0 |
| reported_states_per_relaxing_node | 8 |
| reported_states_per_relaxing_chamber | 4 |
| reported_states_per_relaxing_nozzle | 14 |
| reported_states_per_relaxing_duct | 13 |
| additional_output_field | 122 total_vapor_delivered |
| retained_asset_readers | power.asset.v1..v40 |

[相变弛豫燃料泵与冻结相态计量](RELAXING_FUEL_BOUNDARIES.zh-CN.md)

## 保留版本 40

`relaxing_fuel` 节点具有独立的蒸气质量分数。液体与蒸气共享压力、温度和速度，化学平衡则需要显式声明的有限时间。`relaxing_fuel_duct` 通过显式网格输运质量、动量、总能量和蒸气质量；停留时间由网格几何与实际流速决定。

| Identifier | Value |
|---|---|
| fingerprint_tag_relaxing_fuel | 45 |
| relaxing_fuel_domain | 9 |
| relaxing_fuel_duct_kind | 52 |
| phase_relaxation_time_ns | 1..3600000000000 |
| initial_vapor_mass_fraction | fraction, [0,1] |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| equilibrium_fuel_material_record_bytes | 148 |
| compressible_fuel_material_record_bytes | 160 |
| relaxing_fuel_material_record_bytes | 180 |
| relaxing_material_extension | uint64 phase_relaxation_time_ns, quantity initial_vapor_mass_fraction |
| fuel_duct_record_bytes | 56 + 4 * cell_count |
| reported_states_per_relaxing_node | 8 |
| reported_states_per_relaxing_duct | 13 |
| additional_output_fields | 117 equilibrium_vapor_mass_fraction, 118 chemical_affinity, 119 vapor_mass_residual, 120 vapor_mass_at_a, 121 vapor_mass_at_b |
| retained_asset_readers | power.asset.v1..v39 |

[有限速率燃料相变弛豫](RELAXING_FUEL.zh-CN.md)

## 保留版本 39

将 `compressible_fuel_nozzle` 的 `phase_mode` 设为 `equilibrium`，即可在穿越过程中采用瞬时均相相平衡。液体与蒸气共享压力、温度和速度，蒸气质量分数沿等熵线变化。喷嘴与有限储腔使用相同的可压缩液体冷势能和理想蒸气参考。`frozen` 模式作为另一种明确假设继续支持。

| Identifier | Value |
|---|---|
| fingerprint_tag_equilibrium_nozzle | 44 |
| compressible_fuel_nozzle_kind | 51 |
| phase_mode_frozen | 1 |
| phase_mode_equilibrium | 2 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| compressible_nozzle_record_bytes | 68 |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> fuel_pipe -> fuel_duct -> compressible_nozzle -> inputs |
| reported_states_per_frozen_nozzle | 13 |
| reported_states_per_equilibrium_nozzle | 14 |
| additional_output_field | 116 flux_relative_uncertainty |
| retained_asset_readers | power.asset.v1..v38 |

[平衡燃料喷嘴输运](EQUILIBRIUM_FUEL_NOZZLE.zh-CN.md)


## 保留版本 38

`compressible_fuel_nozzle` 在有限 `compressible_fuel` 储腔之间提供单向流动，可连接轴驱动腔室。液体压缩能与理想蒸气使用同一储腔材料。显式声明 `phase_mode` 为 `frozen`：通过喷嘴时蒸气质量分数不变，主体储腔则重新达到相平衡。

| Identifier | Value |
|---|---|
| fingerprint_tag | 43 |
| compressible_fuel_nozzle_kind | 51 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| compressible_nozzle_record_bytes | 68 |
| compressible_nozzle_record_count | count(kind == compressible_fuel_nozzle) |
| compressible_nozzle_record_order | component_index, area, discharge_coefficient, phase_mode, wall_kinetic_fraction, needle_node, closed_position, full_open_position |
| compressible_nozzle_quantity_fields | 4 |
| compressible_nozzle_phase_mode_frozen | 1 |
| absent_needle | needle_node=0; positions=default quantities |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> fuel_pipe -> fuel_duct -> compressible_nozzle -> inputs |
| additional_reported_states_per_nozzle | 13 |
| retained_asset_readers | power.asset.v1..v37 |

[冻结相态可压缩燃料喷嘴](COMPRESSIBLE_FUEL_NOZZLE.zh-CN.md)


## 保留版本 37

`compressible_fuel_chamber` 将转轴连接到有限的 `compressible_fuel` 储腔。轴运动改变容积，同一压力功同时改变流体能量和轴转矩。储腔可通过 `equilibrium_fuel_duct` 供给或接收燃料，并发生平衡闪蒸与凝结。

| Identifier | Value |
|---|---|
| fingerprint_tag | 42 |
| compressible_fuel_chamber_kind | 50 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_chamber_record_bytes | 40 |
| fuel_chamber_record_count | count(kind in [fuel_chamber, compressible_fuel_chamber]) |
| fuel_chamber_record_order | component_index, minimum_reference_volume, swept_volume, phase |
| fuel_chamber_quantity_fields | 3 |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> fuel_pipe -> fuel_duct -> inputs |
| additional_reported_states_per_compressible_chamber | 4 |
| retained_asset_readers | power.asset.v1..v36 |

[轴驱动可压缩燃料腔室](COMPRESSIBLE_FUEL_CHAMBER.zh-CN.md)


## 保留版本 36

`equilibrium_fuel_duct` 通过显式的 `compressible_fuel` 单元输运质量、动量和总能量。液体可压缩，蒸气为理想气体；两相共享压力、温度和速度。局部平衡允许凝结与闪蒸。两个有限静止储罐和一个有限热壁面闭合各项收支。

| Identifier | Value |
|---|---|
| fingerprint_tag | 41 |
| compressible_fuel_domain | 8 |
| equilibrium_fuel_duct_kind | 49 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_material_record_bytes | 148 |
| compressible_fuel_material_record_bytes | 160 |
| compressible_fuel_material_first_quantity | liquid_bulk_modulus replaces compliance |
| compressible_fuel_material_appended_quantity | initial_velocity |
| fuel_duct_record_bytes | 56 + 4 * cell_count |
| fuel_duct_cell_count | 1..24 |
| fuel_duct_record_order | component_index, cell_count, area, linear_resistance, quadratic_resistance, fluid_heat_fraction, cells |
| fuel_duct_record_count | count(component.kind == equilibrium_fuel_duct) |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> fuel_pipe -> fuel_duct -> inputs |
| additional_reported_states_per_node | 3 |
| additional_reported_states_per_duct | 11 |
| additional_output_fields | 112 density; 113 sound_speed; 114 mass_at_a; 115 mass_at_b |
| retained_asset_readers | power.asset.v1..v35 |

[可压缩平衡燃料管路](EQUILIBRIUM_FUEL_DUCT.zh-CN.md)


## 保留版本 35

`fuel_inertial_pipe` 连接两个有限燃油节点和有限热壁面。水平刚性管路拥有独立的液体质量、热内能与动能，不替代两端容器库存。管内密度恒定，温度随完全混合库存变化。端口及整条管路必须保持液态；现有准静态连接保留各自的两相行为。

| Identifier | Value |
|---|---|
| fingerprint_tag | 40 |
| component_kind | 48 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_pipe_record_bytes | 88 |
| fuel_pipe_record_count | count(component.kind == fuel_inertial_pipe) |
| fuel_pipe_quantity_fields | 7 |
| fuel_pipe_quantity_order | length, area, linear_resistance, quadratic_resistance, initial_flow, initial_temperature, fluid_heat_fraction |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> fuel_pipe -> inputs |
| additional_reported_states_per_pipe | 13 |
| resistance_units | pa_s_m3 / 53; pa_s2_m6 / 54 |
| additional_output_fields | 107-111 |
| retained_asset_readers | power.asset.v1..v34 |

[有限液体燃油管路动量](FUEL_INERTIAL_PIPE.zh-CN.md)


## 保留版本 34

`fuel_discharge` 将有限燃油域源连接到 `finite_fuel_film` 的气体节点。将 `phase_mode` 声明为 `frozen`：喷嘴输运过程中汽相质量分数保持不变，两端主体重新达到平衡。均相两相具有共同温度和速度；液体不可压缩，蒸汽是理想伪组分。源与接收腔的材料属性和液体密度必须一致。

| Identifier | Value |
|---|---|
| fingerprint_tags | 38, 39 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_discharge_kind | 46 |
| finite_fuel_film_kind | 47 |
| finite_fuel_film_record_bytes | 112 |
| regular_fuel_film_record_bytes | 100 |
| finite_fuel_film_added_quantity | finite_volume_density |
| fuel_discharge_record_bytes | 52 |
| fuel_discharge_record_order | component_index, film_component, phase_mode, wall_kinetic_fraction, needle_node, closed_position, full_open_position |
| phase_mode_frozen | 1 |
| fuel_discharge_orifice_extension_bytes | 36 |
| extension_table_order | fuel_material -> fuel_chamber -> fuel_discharge -> inputs |
| additional_reported_states_per_discharge | 11 |
| jet_impulse_unit | n_s / NewtonSecond / 52 |
| additional_output_fields | 101-106 |
| retained_asset_readers | power.asset.v1..v33 |

[冻结汽相质量分数的燃油喷流与有限体积接收腔](FUEL_DISCHARGE.zh-CN.md)


## 保留版本 33

`fuel_chamber` 将实际转轴与有限燃料域腔体耦合。进出口 `fuel_check_valve` 通过压差完成充填与排出。液体、蒸气和弹性壁储能使用同一物性闭合关系。入口供给不足时，腔体可在吸入期间闪蒸；交付燃料由实际库存和压力决定。

| Identifier | Value |
|---|---|
| fingerprint_tag | 37 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_chamber_kind | 44 |
| fuel_check_valve_kind | 45 |
| fuel_chamber_geometry_bytes | 40 |
| fuel_chamber_quantity_fields | 3 |
| fuel_chamber_record_count | count(component.kind == fuel_chamber) |
| fuel_geometry_quantity_order | minimum_reference_volume, swept_volume, phase |
| extension_table_order | fuel_material -> fuel_chamber -> inputs |
| additional_reported_states_per_chamber | 3 |

[轴驱动相变燃料泵](FUEL_CHAMBER_PUMP.zh-CN.md)


## 保留版本 32

`fuel` 域在有限弹性容器中共同输送纯燃料液体与蒸气。每个容器独立保存总质量及热量加弹性储能，相平衡闪蒸据此确定温度、压力和蒸气比例。`fuel_restriction` 交换均匀混合的供体流体，`fuel_heat_link` 与有限热节点换热。燃料热值对应的化学能使用独立账本。

| Identifier | Value |
|---|---|
| fingerprint_tag | 36 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_domain | 7 |
| fuel_restriction_kind | 42 |
| fuel_heat_link_kind | 43 |
| fuel_material_record_bytes | 148 |
| fuel_material_quantity_fields | 12 |
| fuel_material_count | count(node.domain == fuel) |
| fuel_table_order | liquid_returns -> fuel_material -> inputs |
| fuel_quantity_order | compliance, liquid_density, maximum_pressure, gas_constant, vapor_specific_heat, liquid_specific_heat, reference_temperature, latent_internal_energy, reference_pressure, minimum_temperature, maximum_temperature, lower_heating_value |
| additional_states_per_fuel_node | 2 |
| additional_states_per_fuel_link | 5 |

[相平衡燃料输运网络](EQUILIBRIUM_FUEL_NETWORK.zh-CN.md)


## 保留版本 31

将 `liquid_fuel_tank.parameters.headspace.phase_equilibrium` 设为 `true`，以求解油箱蒸发与冷凝。配对油膜提供显式 `phase_equilibrium` 物性，受追踪的气相空间使用相同的 R、cv、热值和化学计量比。湿油箱声明共同气液初温和饱和燃料分压；干油箱初始分压不高于饱和。总库存平均密度须低于液体密度。

| Identifier | Value |
|---|---|
| fingerprint_tag | 35 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| liquid_tank_record_bytes | 52 |
| tank_phase_flag_offset | 48 |
| tank_phase_flag_int32 | 0, 1 |
| additional_states_per_equilibrium_tank | 3 |

[有限体积油箱相平衡](TANK_PHASE_EQUILIBRIUM.zh-CN.md)

## 保留版本 30

可选的 `fuel_film.parameters.phase_equilibrium` 声明单位为 `pa` 或 `bar` 的 `reference_pressure`，以及单位为 `k` 的 `minimum_temperature` / `maximum_temperature`。已有 `saturation_temperature` 指参考温度，`latent_internal_energy` 指该温度下蒸气与液体的比内能差。每个平衡接收端由一个油膜拥有。初始快照保留输入状态；接受的推进区间使气液达到平衡，并与有限热容量壁面交换热量。

| Identifier | Value |
|---|---|
| fingerprint_tag | 34 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_film_record_bytes | 100 |
| phase_equilibrium_extension_bytes | 36 |
| condensed_fuel_mass_field | 89 |
| vapor_partial_pressure_field | 90 |
| saturation_pressure_field | 91 |
| cavitation_margin_field | 92 |
| additional_states_per_equilibrium_film | 1 |

[燃油相平衡与液体供给边界](FUEL_PHASE_EQUILIBRIUM.zh-CN.md)

## 保留版本 29

`liquid_fuel_tank.parameters.headspace` 声明单位为 `m3` 或 `l` 的 `capacity` 和 `gas_node`。气体节点省略 `storage`，其体积为 `capacity - liquid_mass / density`，必须有唯一所有者且保持为正。配对泵及泄压回流的设定储液器压力为零，由有限气体决定入口压力。

示例 `vented-tank-liquid-cylinder` 和 `vented-tank-needle-cylinder` 使用油箱 1513、气相 1520、通气输入 960。资产 v29 保留几何并读取 v1-v28。解析功及导数、独立联立 ODE 细化、完整账本、资产/MCP 回放、回滚和零分配推进检查通过。

| Identifier | Value |
|---|---|
| fingerprint_tag | 33 (headspace geometry) |
| fill_fraction_field | 88 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| liquid_tank_record_bytes | 48 |
| headspace_extension_bytes | 16 (capacity quantity + gas_node) |

[油箱几何与有限气相空间](TANK_HEADSPACE.zh-CN.md)

## 保留版本 28

`recirculating-liquid-cylinder` 与 `recirculating-needle-cylinder` 保留有限燃料、真实喷射、蒸发和可选针阀动力学。资产 v28 保留回流连接与热比例，并读取 v1-v27。每条回流在原有模型边界内增加 8 个状态。

| Identifier | Value |
|---|---|
| kind | 41 (`liquid_rail_return`) |
| fingerprint_tag | 32 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| liquid_return_record_bytes | 24 |

[LIQUID_FUEL_RETURN.zh-CN.md](LIQUID_FUEL_RETURN.zh-CN.md)

## 保留的版本 27

资产 v27 保留油箱数据和补给选择，并读取 v1-v26。每个油箱在原有边界内增加 4 个报告状态。独立湿态交换、耗尽压力/轴能解析解、回流混合、完整账本、回滚、独立分支与无分配步进均有检查。

| Identifier | Value |
|---|---|
| kind | 40 (`liquid_fuel_tank`) |
| fingerprint_tag | 31 |
| tank_state_field | 87 |
| count_table_int32 | 39 |
| count_table_bytes | 156 |
| header_bytes | 234 + UTF-8 name length |
| liquid_feed_record_bytes | 28 |
| liquid_tank_record_bytes | 32 |

[LIQUID_FUEL_TANK.zh-CN.md](LIQUID_FUEL_TANK.zh-CN.md)

## 保留的版本 26

编码器写入 `power.asset.v26`，读取 v1-v26。计数为 38 个 int32（152 bytes）；头部为 230 + UTF-8 名称长度 bytes。种类 39 是 `liquid_rail_feed`，指纹标签为 30。24 bytes 记录保存组件索引、喷射器/泵 ID 和源温度量。检查类型覆盖与燃轨/泵的独占归属；重签名的 v25 降级拒绝新种类。

## 保留的版本 25

编码器写入 `power.asset.v25`，可读取 v1-v25。计数表包含 37 个 int32（148 bytes）；头部为 226 + UTF-8 名称长度 bytes。种类 38 为 `at_controller`，指纹标签为 29。每条记录包含 208 固定 bytes，加上每支路 12 bytes。支路数量为 5 或 6，另行声明有界总数。类型覆盖、时钟、单位、归属和拓扑均需检查。重新签署摘要的 v24 降级会拒绝新种类。

## 保留的版本 24

编码器写出 `power.asset.v24`;版本 1 到 24 仍可读取。计数表与记录大小仍是 v23 的那些。种类 37 是 `carrier_gear`:其基线速比有限、有符号且非零;其 8 字节齿轮扩展保留元件索引与彼此不同的运动行星架。带类型的计数覆盖每一个行星架啮合。重新封装摘要的 v23 降级会拒绝这个新种类。

行星架啮合增加指纹标签 28、补偿坐标、端点约束一致性,以及带累积反作用的有界相对投影细化。普通转子记录保留绝对行星自转与行星架轨道惯量总量。一份真实的 v23 简化 Ravigneaux 夹具保留其摘要/指纹与精确的升级后回放。参见 [分解行星](RESOLVED_PLANETS.zh-CN.md)。

## 保留的版本 23

版本 23 保留 v22 的计数表与记录大小。种类 36 是 `double_pinion_planetary_gear`:基线有符号速比与现有的 8 字节齿轮扩展保留彼此不同的行星架。计数与带类型的覆盖包含这个新种类。更早的版本拒绝它,包括重新封装摘要的 v22 降级。

复合模型增加指纹标签 27,包括补偿坐标累积。它们的完整行进入普通的反作用/相位/回放契约;现有模型保持此前的指纹。一份真实的受控 DCT v22 夹具保留其摘要与精确的升级后回放。参见 [Ravigneaux 变速器](RAVIGNEAUX_TRANSMISSION.zh-CN.md)。

## 保留的版本 22

版本 22 的计数表有 35 个 int32 值(140 字节);头大小是 `218 + UTF-8 name length`。DCT 控制器计数跟在 v21 驱动计数之后。驱动器记录之后,每条 DCT 记录为 104 字节:元件索引 int32;车辆节点、奇/偶离合器 ID 为 uint32;八个选挡器 ID 为 uint32;采样/释放/接合/超时值为 uint64;以及同步容差与方向转速限制这两个量值。

种类 35 是 `dct_controller`。字段 73-79 是请求/实际挡位、奇/偶选择、换挡相位、同步误差与控制故障。现有 ID 不变。控制器模型增加指纹标签 26,带有稳定路线、定时与容差。编译时检查初始释放指令、唯一所有权、完整拓扑、整数请求、有界状态计数与定时对齐。伪造的 v21 降级会拒绝控制器记录/种类。一份真实的 v21 DCT 图保留其摘要/指纹与同一运行时的升级后回放。参见 [DCT 控制](DCT_CONTROL.zh-CN.md)。

## 保留的版本 21

版本 21 的 v20 计数表与 `214 + UTF-8 name length` 文件头保持不变。每条针阀驱动器记录为 40 字节:v20 字段加上可选的闭合时程 uint64。更早的驱动器记录为 32 字节,解码时预测禁用。

预测模型增加指纹标签 25 与时程纳秒数;禁用的模型保留先前指纹与状态哈希。字段 69-72 是预测燃油质量、预测节拍、驱动器断电状态与待关闭节拍。现有 ID 保持固定。时程/对齐/预算与时钟规则属于物理/控制编译。剥掉已启用预测的伪造降级会使指纹校验失败。真实的 v20 资产保留其摘要与同一运行时的升级后回放。参见 [闭合预测](CLOSURE_PREDICTION.zh-CN.md)。

## 保留的版本 20

版本 20 的 34 个 int32 计数占 136 字节;文件头是 `214 + UTF-8 name length` 字节。液体喷油器计数之后的四个计数描述电磁铁、行程止挡、可选的喷油器针阀与采样针阀驱动器。液体表之后:

| 表 | 字节 | 数据 |
|---|---:|---|
| 电磁铁 | 28 | 元件索引 int32;参考位置与电感梯度量值 |
| 行程止挡 | 40 | 元件索引 int32;最小/最大位置与刚度量值 |
| 针阀 | 32 | 喷油器元件索引 int32;针阀节点 ID uint32;关闭/全开量值 |
| 驱动器 | 32 | 元件索引 int32;喷油器/电磁铁 ID uint32;周期 uint64;驱动电压量值 |

电磁铁的 R/L/初始电流、电压输入与热沉使用基本记录。种类 32-34 是 `solenoid`、`travel_stop` 与 `needle_driver`;`HenryPerMeter` 追加到单位枚举(`h_m`),字段 68 是 `copper_heat`。现有 ID 保留其值。磁/止挡模型增加指纹标签 22,物理针阀开度增加标签 23,驱动器定义增加标签 24。参数、稳定引用与采样周期进入指纹。

带类型的有界记录、单位、彼此不同的所有者、完整覆盖与物理编译仍然必需。伪造的 v19 降级会拒绝驱动种类;去掉针阀扩展会改变编译指纹。一份真实的 v19 液体夹具保留其摘要/指纹与同一运行时的升级后回放。参见 [针阀驱动](NEEDLE_ACTUATION.zh-CN.md)。

## 保留的版本 19

版本 19 的 30 个 int32 计数占 120 字节;文件头是 `198 + UTF-8 name length` 字节。液体喷油器计数跟在 v18 油膜计数之后。油膜相表之后,每条液体记录占 120 字节:元件表索引 int32、目标油膜 ID uint32、曲轴 ID uint32,然后是循环/开始/持续角度、最大剂量、初始源质量、供给温度、密度、初始绝对压力与压力柔度这九个量值。每个量值是 double 加 int32 单位。喷嘴面积/系数使用现有的 36 字节孔口扩展。

种类 31 是 `liquid_fuel_injector`;`KilogramPerCubicMeter` 追加到单位枚举,JSON 名为 `kg_m3`。现有域/单位/输出 ID 保持固定。液体模型增加指纹标签 21,包括稳定的油膜/曲轴 ID、定时与源属性。有界的、带类型的完整覆盖、摘要、单位与物理所有权是必需的;伪造的 v18 降级会拒绝液体喷油器。一份真实的 v18 油膜夹具保留摘要/指纹与同一运行时的升级后回放。参见 [低压喷射](LIQUID_FUEL_INJECTION.zh-CN.md)。

## 保留的版本 18

版本 18 的 29 个 int32 计数占 116 字节;文件头是 `194 + UTF-8 name length` 字节。油膜计数跟在 v17 燃油喷油器计数之后。喷油器记录之后,每条油膜记录占 64 字节:元件表索引 int32,然后是初始质量、初始温度、液体比热、饱和温度与潜热内能这五个量值(double 加 int32 单位)。热导以及接收端/壁面 ID 仍在基本元件记录中。

种类 30 是 `fuel_film`;字段 66-67 是以 kg 计的累积已蒸发燃油质量,以及以 J 计的油膜壁面热。现有 ID 保持固定。油膜模型增加指纹标签 20,包括初始相能、液体质量与相常数。带类型的完整覆盖、有界计数/长度、摘要、单位与物理编译是必需的。伪造的 v17 降级会拒绝油膜。真实的 v17 计量气缸夹具保留其摘要/指纹与同一运行时的升级后回放。参见 [油膜](FUEL_FILM.zh-CN.md)。

## 保留的版本 17

版本 17 的 28 个 int32 计数占 112 字节;文件头是 `190 + UTF-8 name length` 字节。喷油器计数跟在 v16 气体活塞计数之后。气体活塞几何之后,每条喷油器记录占 56 字节:元件表索引 int32、定时曲轴 ID uint32,然后是循环/开始/持续角度与最大剂量这四个量值。其喷嘴面积/系数也使用现有的 36 字节气体孔口记录。基本输入量携带每循环的 kg,而不是开度分数。

种类 29 是 `gas_fuel_injector`。字段 63-65 是请求的循环剂量、已供给的循环剂量,以及以 kg 计的累积已供给燃油。现有 ID 保持固定。这些模型增加指纹标签 19,保留曲轴 ID、窗口与剂量限制。带类型的完整覆盖、有界计数/长度、摘要、单位与相容的有限端口是必需的。伪造的 v16 降级会拒绝喷油器。真实的 v16 气体蓄能器资产保留摘要/指纹与同一运行时的升级后回放。参见 [燃油计量](FUEL_METERING.zh-CN.md)。

## 保留的版本 16

版本 16 的 27 个 int32 计数占 108 字节;文件头是 `186 + UTF-8 name length` 字节。线性气体活塞计数跟在 v15 滑阀计数之后。滑阀几何之后,每条气体活塞记录占 56 字节:元件表索引 int32、压缩方向 int32(+1 或 -1),以及面积、参考容积、参考位置与绝对参考压力这四个量值。每个量值是 double 加 int32 单位。气体节点使用现有组分记录,并省略固定储能。

种类 28 是 `gas_piston`。现有域/单位/输出 ID 都不改变。这些模型增加指纹标签 18,包括几何/参考值与朝向。带类型的完整覆盖、有界计数/长度、摘要与物理编译仍然必需;伪造的 v15 降级会拒绝气体活塞。真实的 v15 滑阀夹具保留其摘要、指纹、物理引用与同一运行时的升级后回放。参见 [气体蓄能器](GAS_PISTON.zh-CN.md)。

## 保留的版本 15

版本 15 的 26 个 int32 计数占 104 字节;文件头是 `182 + UTF-8 name length` 字节。一个滑阀计数跟在 v14 活塞/接触计数之后。那些扩展表之后,每条滑阀记录占 32 字节:元件表索引 int32、所引用的活塞元件 ID uint32、关闭位置量值与全开位置量值。每个量值是 double 值加 int32 单位。流量参数与储液器压力仍在现有的 40 字节液压节流记录中。

种类 27 是 `hydraulic_spool_valve`;现有 ID、单位与输出字段保留其值。滑阀模型增加指纹标签 17,以及两个台肩位置/活塞 ID。检查带类型的完整覆盖、有界计数、长度、摘要、单位与行程所有权。伪造的降级到 v14 会拒绝滑阀种类。真实的 v14 活塞资产保留其摘要、指纹与同一运行时的升级后回放。参见 [滑阀](HYDRAULIC_SPOOL.zh-CN.md)。

## 保留的版本 14

版本 14 的计数表包含 25 个 int32 值(100 字节)。v13 电池与占空比控制计数之后的两个计数描述液压活塞与接触驱动离合器。文件头是 `178 + UTF-8 name length` 字节。占空比控制器表之后:

| 扩展 | 字节 | 字段 |
|---|---:|---|
| 液压活塞 | 104 | 元件表索引 int32、后节点 ID uint32;前/后面积、后压力、最小/最大位置、止挡刚度、接触位置/刚度这八个量值 |
| 活塞离合器 | 40 | 元件表索引 int32、活塞元件 ID uint32、有效半径量值、静摩擦/滑摩系数这两个 double、摩擦面数 uint32 |

平动质量/速度/位置以及线性弹簧/力参数使用现有基本记录。域 6 是平动。种类 23-26 是线性弹簧、液压活塞、活塞离合器与力源。单位 47-49 是 m/s、N/m 与 N*s/m;字段 60-62 是位移、线速度与力。累积弹簧阻尼热使用现有字段 34。活塞/接触模型增加指纹标签 16,其中包括行程、衬片、后边界、所引用的活塞与摩擦几何。

使用模型之前检查有界计数、带类型的索引、彼此不同的完整扩展、精确长度、摘要与 1 MiB 限制。更早的版本即使去掉扩展记录并重新计算摘要,也会拒绝新的域/种类。编译器检查 SI 单位、带类型的端口、递增行程、衬片间隙与摩擦排序。真实的 v13 夹具保留其原始摘要与同一运行时的升级后回放。参见 [活塞契约](HYDRAULIC_PISTON.zh-CN.md)。

## 保留的版本 13

版本 13 在 v12 表上追加两个 int32 计数:电池与占空比控制器。其文件头是 `170 + UTF-8 name length` 字节。现有电压控制器记录之后:

| 扩展 | 字节 | 字段 |
|---|---:|---|
| 电池 | 68 | 节点表索引 int32、热节点 ID uint32;空/满开路电压、串联电阻、极化电阻与电容这五个量值 |
| 占空比控制器 | 80 | 元件表索引 int32、目标通道 uint64、采样周期 uint64;比例/积分增益、占空比界限与初始积分这五个量值 |

电池容量、荷电状态与极化初始电压使用现有节点字段。电池电机与电阻负载在基本元件记录中保留其端口、RL 参数、电阻以及开度/占空比。域 5 是电池;种类 20–22 是电池电机、电阻负载与压力占空比控制器。单位 42–46 是 C、F、Ah、fraction/Pa 与 fraction/(Pa·s);字段 53–59 是荷电状态、电荷、端电压/极化电压、电池电流、积分占空比与指令占空比。先前的标识符保持固定。

有界的带类型表、精确覆盖/长度、摘要与 1 MiB 限制仍然保留。旧版本即使在其扩展表被移除之后,也会拒绝电池域与新种类。编译检查电荷界限、量纲、带类型的源、开路电压排序与控制所有权。电池模型增加指纹标签 14;占空比控制增加标签 15。先前模型保留其指纹。真实的 v12 与更早夹具验证原始摘要与同一运行时回放。参见 [电池契约](HYDRAULIC_PUMP.zh-CN.md#finite-battery-supply-and-duty-regulation)。

## 保留的版本 12

版本 12 追加第二十一个 int32 计数,用于压力控制器记录。其文件头是 `162 + UTF-8 name length` 字节。泵与泄压表之后,每个控制器扩展占 80 字节:

| 数据 | 编码 |
|---|---|
| 元件表索引 | int32,彼此不同,并引用种类 19(`pressure_controller`) |
| 所拥有的目标电压通道 | uint64 |
| 以纳秒计的采样周期 | uint64 |
| 比例增益、积分增益、最小/最大电压、初始积分 | 五个量值,每个是 double 值加 int32 单位 |

传感器节点、设定值通道与初始压力目标仍在基本元件记录中。输入与 KPI 检查跟在控制器表之后。检查精确长度、有界计数、带类型的索引、完整扩展覆盖、摘要与 1 MiB 限制。伪造的降级到 v11 即使在其记录被移除之后也会拒绝控制器种类。编译检查单位、传感器域、目标所有权、界限与节拍对齐的周期。单位 40/41 是 V/Pa 与 V/(Pa·s);字段 49–52 是采样压力、压力误差、积分电压与保持指令。现有标识符保留其值。

受控模型增加指纹标签 13,包括采样周期、目标通道与初始积分。控制器历史通过回放重建,而不是被序列化。无控制模型保留其指纹与轨迹。真实的 v11 夹具与全部先前夹具保持不变。参见 [压力调节契约](HYDRAULIC_PUMP.zh-CN.md#sampled-pressure-regulation)。

## 保留的版本 11

版本 11 在十八个 v10 计数上追加泵与泄压的 int32 计数。现有液压节流与执行器表之后是 32 字节泵记录(元件索引、入口节点 ID、排量量值、储液器压力量值),然后是 16 字节泄压记录(元件索引与开启压力量值)。泄压还有现有的 40 字节节流记录,用于流导与边界压力。输入与检查跟在这些新表之后。文件头是 `158 + UTF-8 name length` 字节。

检查带类型的、彼此不同的索引、按种类完整的记录、精确长度、SHA-256 与有界计数。更早的格式拒绝种类 17/18(泵/泄压)。单位 39 是 m³/rad;字段 48 是有符号液压功率。泵功在元件上复用字段 44,而对象零保留外部液压功。泵/泄压模型增加指纹标签 12;二者都没有的模型保留其指纹。一份真实的 v10 液压夹具检查其原始摘要与回放。参见 [泵契约](HYDRAULIC_PUMP.zh-CN.md)。

## 保留的版本 10

版本 10 在十六个 v9 计数之后追加两个 int32 计数:液压节流与液压离合器。液压节点域 4 使用现有的 44 字节节点记录:储能是柔度,初始值是表压,位置是零/None。更早的格式即使没有元件扩展也会拒绝液压节点。

完整的变长变矩器表之后是这些固定大小的记录:

| 扩展 | 字节 | 字段 |
|---|---:|---|
| 液压节流 | 40 | 元件索引 int32;系数、过渡压力与储液器压力这三个量值 |
| 液压离合器 | 64 | 元件索引 int32、压力节点 ID uint32;活塞面积、预紧力与半径这些量值;静摩擦/滑摩系数这些 double;摩擦面数 uint32 |

每种都恰好需要一个彼此不同、在范围内的扩展。共同的转动/液压端口、速比、阀门输入与热沉仍在基本元件记录中。储液器压力显式放在节流扩展中,包括内部边的零/None。排程输入与检查跟在两张液压表之后。编译验证量纲、拓扑与物理范围之前,先检查计数、精确长度、SHA-256 与 1 MiB 限制。

种类 14–16 标识线性节流、湍流节流与压力离合器。单位 34–38 增加柔度、线性/湍流系数、体积流量与力。字段 41–47 增加体积流量、储液器存量、存量残差、液压功、压紧力以及静摩擦/滑摩容量。现有的热/压力字段被复用。带液压节点的模型增加指纹标签 11;无液压模型保留先前指纹。求解器历史通过回放重建。一份真正的 v9 变矩器夹具检查其原始摘要、指纹与升级后的轨迹。参见 [液压契约](HYDRAULIC_NETWORK.zh-CN.md)。

## 保留的版本 9

版本 9 在十四个 v8 计数之后追加两个 int32 计数:变矩器元件与图谱点总数。最多支持八个变矩器,以及四张图谱中每张 32 个点。齿轮表之后,每条变矩器记录有 20 字节头:元件表索引与四个 int32 点数。其点紧随其后,顺序为泵轮正、泵轮负、涡轮正、涡轮负。每个点占 28 字节:转速比(double)、扭矩比(double)、容量系数(double + int32 单位)。下一个变矩器头跟在这些点之后。排程输入与检查跟在全部变矩器记录之后。节点、基本元件与先前扩展保留其大小。

检查精确大小、SHA-256、1 MiB 界限、全部合计/每张图谱的计数、彼此不同的带类型索引,以及实际消耗的点总数。编译随后验证拓扑、单位、连续的参考构件边界,以及结点之间的无源性。缺失、重复、畸形、种类错误与降级的变矩器记录会被拒绝。

种类 13 标识变矩器,单位 33 是其容量系数,字段 38–40 增加流体热、转速比与参考构件代码。B/C 处扭矩与热流字段被复用;C 扭矩是静止导轮反作用,没有第三个转子端口。变矩器模型增加指纹标签 10 与全部归一化图谱值。求解器因子以及平均/累积历史由回放重建。真实的 v1–v8 夹具验证所保留的指纹与回放。参见 [变矩器契约](CONVERTER_NETWORK.zh-CN.md)。

## 保留的版本 8

版本 8 追加第十四个 int32 计数,用于理想齿轮拓扑。离合器扩展表之后,每条 8 字节记录包含元件表索引(int32)与行星架节点 ID(uint32)。恰好一条彼此不同的记录必须指向每个 `IdealGear` 或 `PlanetaryGear` 元件。理想副的行星架 ID 为零,行星排则为一个彼此不同的转动节点。A/B 节点 ID 与速比仍在不变的 156 字节基本记录中。节点仍为 44 字节,先前扩展大小不变。

计数按顺序是:节点、元件、排程输入、检查、封闭气缸、气体节点、孔口、运动气缸、气门、混合物、储气库分数、燃烧器、离合器与齿轮。编译之前检查精确载荷长度、SHA-256 与 1 MiB 界限。输入与 KPI 检查跟在全部扩展表之后。

种类 ID 11/12 标识理想/行星齿轮。字段 35/36/37 增加 B 处扭矩、C 处扭矩与相位误差;齿轮转速残差复用字段 32。更早的标识符保留其值。带齿轮的模型增加指纹标签 9,包括行星架端点;无齿轮指纹不变。初始相对相位由转子角度导出。平均反作用历史与约束因子由回放重建,不作为求解器状态序列化。

无效端口/速比、相关约束、不相容的初始转速、无关的物理参数、缺失/重复/种类错误的扩展以及伪造降级都会被拒绝。一份真正的 v7 点火离合器夹具保留其摘要、模型指纹与升级后回放;v1–v6 夹具仍然保留。参见 [耦合齿轮](GEAR_NETWORK.zh-CN.md) 与 [夹具溯源](../tests/Power.Tests/Fixtures/README.md)。

## 保留的版本 7

版本 7 追加第十三个 int32 计数,用于离合器扩展。燃烧表之后,每条 28 字节记录包含元件表索引与两个量值:以 Nm 计的静摩擦与滑摩扭矩容量。恰好一条记录必须指向每个 `Clutch` 元件,索引彼此不同且在范围内。对地/转子端点、速比、接合输入与热量去向仍在不变的 156 字节基本元件记录中。

编译验证单位、`static >= sliding >= 0`、速比、拓扑与接合。缺失/重复/种类错误的扩展、无效容量、伪造降级尝试与指纹变化会被拒绝。节点记录仍为 44 字节,全部旧扩展记录保留其大小。编译之前检查计数、精确大小、摘要与 1 MiB 界限。排程输入与检查跟在全部扩展表之后。

离合器种类 10、字段 32–34(滑差转速、模式、摩擦热)与单位 32(`StateCode`)被追加,而不重新编号更早的标识符。只有存在离合器时,模型才包含指纹标签 8。求解器因子、相位历史、平均输出与热账本由回放重建;它们不被序列化。一份真实的 v6 点火夹具验证未改变的更早指纹与升级后回放。参见 [耦合离合器](CLUTCH_NETWORK.zh-CN.md) 与 [夹具溯源](../tests/Power.Tests/Fixtures/README.md)。

## 保留的版本 6

版本 6 在九个 v5 计数之后增加三个 int32 计数,用于预混气体组分、储气库分数与燃烧参数。因此文件头有十二个计数。定时表之后,这些扩展表按该顺序跟随:

| 扩展 | 大小 | 编码 |
|---|---|---|
| 预混气体 | 40 字节 | 气体节点表索引(int32)、LHV(量值)、化学计量空燃比(double)、初始燃油与新鲜空气分数(两个 double) |
| 储气库分数 | 20 字节 | 元件表索引(int32)、燃油与新鲜空气分数(两个 double) |
| 燃烧 | 56 字节 | 元件表索引(int32)、循环/开始/持续角度(三个量值)、形状指数与燃烧系数(两个 double) |

每张表都需要适当种类的、彼此不同且在范围内的索引。每个 `PremixedCombustion` 元件恰好需要一条燃烧记录。可选的混合物记录对照相连气体节点校验;预混储气库边界需要显式分数记录。在分配描述符数组之前检查计数与精确长度,随后是拓扑、单位、分数之和与曲线约束。去掉可选组分会改变语义,并使编译或模型指纹失败。

基本元件记录不变:曲轴/气体 ID 与燃烧乘子输入仍在那里。新的种类、字段与单位标识符被追加;旧标识符保持其值。求解器状态、组分历史、不可逆前沿与累积账本不被序列化;回放从模型与排程输入重建它们。真实的 v5 夹具保留更早的定时模型指纹与升级后回放。参见 [预混燃烧](PREMIXED_COMBUSTION.zh-CN.md)。

## 保留的版本 5

版本 5 在 v4 计数之后增加第九个 int32 计数:可选的曲轴气门定时扩展。运动气缸记录之后,每条 44 字节定时记录包含:

| 数据 | 编码 |
|---|---|
| 元件表索引 | int32,唯一,并指向一个气体孔口 |
| 曲轴节点 ID | uint32 稳定 ID,指向一个转动节点 |
| 循环角度、开启角度、持续角度 | 三个量值(每个为 double + int32 单位) |

定时对每个孔口都是可选的。编译验证单位、循环、相位与持续时间之前,先检查计数、精确长度、记录类型与唯一性。去掉定时记录会改变模型语义,并使所存储的指纹检查失败。定时模型增加指纹标签 6;无定时模型保持其先前指纹。一份真实的 v4 夹具在重新编码后验证未改变的运动气缸回放。输入、检查与 SHA-256 尾部跟在全部扩展表之后。参见 [定时](VALVE_TIMING.zh-CN.md)。

## 保留的版本 4

版本 4 在七个 v3 计数之后增加第八个 int32 计数:运动气缸扩展。v3 气体节点与孔口扩展之后,每条运动气缸记录包含:

| 数据 | 编码 |
|---|---|
| 元件表索引 | int32;唯一、在界限内,并指向一个气体气缸 |
| 缸径、行程、连杆长度与相位 | 四个量值(每个为 double + int32 单位) |
| 压缩比 | double |
| 背压 | 一个量值 |

每条记录为 72 字节。每个气体气缸恰好需要一条记录。其气体节点在现有字段中储存初始温度、压力与组分;其储能量为零/None,因为几何提供容积。读取器不会静默提供初始容积或气体状态。旧版本拒绝这个新元件。在接受指纹之前,由编译检查气缸所有权、拓扑与量纲。源/摘要/大小/排程界限不变。

## 保留的版本 3 与更早的读取器

版本 3 引入定容气体支持。它保留基本节点/元件表与 v2 气缸扩展。计数头包含七个 int32 值,顺序为:节点、元件、排程输入、检查、气缸、气体节点与气体孔口。基本表与气缸扩展之后是这些记录:

| 扩展 | 大小 | 编码 |
|---|---|---|
| 气体组分 | 24 字节 | 节点表索引(int32)、比气体常数(量值)、gamma(double) |
| 气体孔口 | 36 字节 | 元件表索引(int32)、面积(量值)、流量系数(double)、储气库压力(量值) |

一个量值是一个 double,后跟一个 int32 单位标识符。基本节点表保留容积、初始温度与初始压力。基本元件表保留开度、通道、端点、壁面热导与储气库温度(现有的 `AmbientTemperature` 字段)。气体壁面连接不需要扩展。记录指向排序后的表索引,而不是对象 ID。

每个气体节点、孔口与气缸恰好需要一条其自身类型的扩展。未知版本、无效计数、错误长度、重复/缺失/类型不匹配的扩展、错误的校验和以及模型指纹不匹配都会被拒绝。在分配描述符数组之前检查计数与精确长度。1 MiB 限制适用于整个文件,包括其末尾的 SHA-256 摘要。排程开度在资产创建/导出之前于 [0, 1] 内校验。

旧的 v1/v2 读取器为其原始模型集保留;气体域/元件需要 v3。[夹具](../tests/Power.Tests/Fixtures/README.md) 中真实的 v1 与气缸 v2 夹具演练解码与升级后回放。这次格式修订不改变求解器语义与模型指纹。

## 保留的版本 2 与版本 1 兼容性

版本 2 保留基本节点/元件表,并在原来的四个计数之后增加第五个 int32 计数:气缸扩展的数量。基本元件表之后,每个扩展占 116 字节:

| 数据 | 编码 |
|---|---|
| 元件表索引 | int32,唯一、在界限内,并指向一个封闭气缸 |
| 缸径、行程、连杆长度、相位 | 四个量值,每个是 double 值 + int32 单位 |
| 压缩比 | double |
| 初始压力、初始温度、比气体常数 | 三个量值 |
| Gamma | double |
| 背压 | 一个量值 |

输入、检查与 SHA-256 尾部跟在扩展之后。解码器在分配描述符数组之前验证有界计数与精确长度;它拒绝重复或不匹配的扩展。编译要求每个封闭气缸恰好有一条参数记录。扩展的单位与字段枚举追加值,而不改变现有标识符。

版本 1 没有扩展计数或扩展记录。只使用现有线性元件的模型保留求解器版本 2 及其指纹,因此现有 v1 资产可以解码并回放。带封闭气缸的模型使用求解器版本 3。不可变的 [v1 夹具](../tests/Power.Tests/Fixtures/README.md) 对照一次真实的变更前导出检查兼容性。

## 保留的版本 1 布局

每个整数与每个 IEEE 754 binary64 值都是小端。文件最多 1 MiB。字符串是严格的 UTF-8。

| 顺序 | 数据 |
|---|---|
| 标识 | 8 个 ASCII 字节 `POWERAST`,然后是 int32 格式版本 `1` |
| 模型与时间 | uint64 模型指纹、节拍纳秒数、实验时长、采样间隔 |
| 溯源 | uint16 名称字节数、名称、源 JSON 的 32 字节 SHA-256 |
| 计数 | 四个 int32 值:节点、元件、输入更改、KPI |
| 描述符 | 每个节点 44 字节,每个元件 156 字节,按对象 ID 排序 |
| 输入 | 每次更改 24 字节:uint64 时间、uint64 通道、double 值 |
| KPI | 每条 33 字节:uint32 对象、int32 字段、一个边界标志字节、三个 double 界限 |
| 完整性 | 此前每一个字节的 SHA-256,32 字节 |

节点与元件字段顺序遵循 `src/Power.Assets/AssetCodec.cs` 中的版本 1 编解码器。在分配描述符数组之前检查计数、精确文件长度与摘要。接下来验证单位、拓扑、时间、事件与 KPI,并把指纹与当前求解器所编译的模型比较。不匹配就需要重新导出。

名称最多 128 个 UTF-16 码元,并且不含控制字符。模型限制为 32 个节点、64 个元件与 128 个状态。实验最多一小时、一千万个节拍、10,000 个输入时刻、65,536 次输入更改与 256 个 KPI。整数商 `duration / sample_every` 不得超过 10,000,并且 1 MiB 文件限制仍然适用。事件位于 `[0, duration)` 内,按绝对时间排序,对齐到节拍,并且不在同一时刻重复一个通道。

尾部摘要检测损坏。它不是溯源认证。导出结果中的 `asset_sha256` 是整个文件的摘要,包括该尾部字段。`source_sha256` 标识编写文档。模型指纹标识编译语义。步长改变之后再次导出可以保持原始源摘要,同时仍然改变模型指纹。合成参数保持 `unverified`。

`AssetPlayback` 在时刻零应用初始事件,并在每次 `Advance` 内使用核心的原子事件批量。失败与取消保持时间、状态与事件游标。一次调用最多推进一百万个节拍。调用方拆分更长的运行。CLI 报告边界、资产回放与一次实时 MCP 导出已经相互核对。Unity 编辑器、Mono 与 IL2CPP 执行证据仍然欠缺。
