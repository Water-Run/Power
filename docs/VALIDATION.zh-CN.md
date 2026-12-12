# 验证记录

[English](VALIDATION.md) · **简体中文** · [Français](VALIDATION.fr.md) · [Русский](VALIDATION.ru.md) · [日本語](VALIDATION.ja.md) · [한국어](VALIDATION.ko.md) · [Deutsch](VALIDATION.de.md) · [Español](VALIDATION.es.md) · [Italiano](VALIDATION.it.md) · [Português](VALIDATION.pt-BR.md)

## 2026-12-12 · 变截面喷嘴内的燃料停留时间

固定喷嘴允许燃料双向流动。每个单元记录蒸汽质量，以及燃料从任一端进入后的平均停留时间。 [几何与停留时间](RELAXING_FUEL_NOZZLE.zh-CN.md)

| `dotnet run --file tools/Build.cs -- verify` | win-x64 · .NET 10.0.12 |
|---|---|
| managed_checks | 613/613 |
| standard_assembly_checks_on_dotnet | 487/487 |
| actual_mcp_groups | 73/73 |
| laboratories | 69/69 |
| all_sample_boundaries | 7674 |
| [`bfb2ff0`](https://github.com/Water-Run/Power/commit/bfb2ff00258dd7fb687590df9d3b5dd7a0733e98) · unchanged_laboratories | 68/68 |
| identical_complete_sample_boundaries | 7663/7663 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6/6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0.0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| verification_log_sha256 | d34a3d46523dbc3eab9cf8adacb8de49cf237dddd12221c2b31d1841118e7121 |
| C# 9 · syntax_only | 8/8 |
| Studio · .NET · snapshot_history | 69/69 |
| Studio · .NET · short_playback | 14/14 |
| Unity Editor/Play/Player/IL2CPP | unverified |

`artifacts/reports/resolved-nozzle-evidence.json` · `artifacts/reports/resolved-nozzle-baseline.json` · `artifacts/reports/resolved-nozzle-studio-checks.log` · `artifacts/reports/native-verification.json`

| ID | win-x64 · .NET 10.0.12 |
|---|---|
| scope | `resolved nozzle` |
| resolved_nozzle_managed_checks | 12/12 |
| schema_laboratories | 69/69 |
| schema_negative_cases | 15/15 |
| agent_examples | 68 |
| api | 0.47.0 |
| asset | power.asset.v42 |
| v41_fixture_sha256 | 88c2957e6b3492c34afc7fc9b933ccc9ee708471064785a5c0b70ae44814ab52 |
| calibration | unverified |
| Unity Editor/Play/Player/IL2CPP | unverified |
| model_fingerprint | f562a77cee288dbe |
| source_sha256 | ba2077e10592d7ac75213936ab87cb9c1be8d2c5f4a5b005dd8fc6c5f8ce6172 |
| replay_boundaries | 11/11 |
| final_state_hash | 980c3e6cc900a0be |
| KPIs | 9/9 |
| energy_residual | 0 J |
| mass_residual | 6.452008777913616e-23 kg |
| vapor_mass_residual | 4.4435108530582955e-23 kg |
| mean_residence_time (100, 105) | 3.339800169865504e-05, 3.999999999999806e-05 s |
| A(z) = A0 exp(k z) | k = −12 m⁻¹, u = 50 m/s, γ = 1.4, Δp / p0 = exp(−γ k u t) − 1 |
| N, step_ns | (4, 200), (6, 100), (10, 50) |
| abs(Δp / Δp_exact − 1), t = 200 ns | 0.00751648, 0.00336205, 0.00121933 |
| step_ns | 2000, 1000, 500, 250 |
| abs(Δmean_residence_time), step_ref = 25 ns | 6.51807e-10, 3.08213e-10, 1.41695e-10, 6.46355e-11 s |
| abs(Δvapor_mass_fraction), step_ref = 25 ns | 2.00504e-5, 1.07245e-5, 5.24880e-6, 2.47597e-6 |
| T0 | 313 K |
| T | 333 K, 353 K |
| p_sat / p_Antoine − 1 | −0.01285007, −0.03005452 |
| Δh / Δh_Majer − 1 | 0.00021273, 0.00340787 |

`artifacts/reports/relaxing-fuel-nozzle.json` · `artifacts/reports/resolved-nozzle-verification.log`

## 2026-11-17: 相变弛豫燃料泵与冻结相态计量

`compressible_fuel_chamber` 可以控制 `relaxing_fuel` 储腔的体积。可逆轴功保持蒸气质量分数不变，化学弛豫作为独立的能量守恒源项处理。`compressible_fuel_nozzle` 在 `phase_mode` 为 `frozen` 时连接两个弛豫储腔，同时输运总质量、蒸气质量与滞止焓；实际电磁线圈、弹簧和行程限位可通过物理针阀计量开度。

运行 `relaxing-fuel-chamber` 或 `relaxing-pump-needle`。可观察腔体体积与功、实际及平衡质量分数、相变熵、`total_vapor_delivered`、端口库存和全局蒸气残差。检查对照纯相绝热线、独立固定质量分数压力积分、微小位移功、可逆循环及独立理想蒸气轴动力学 ODE；有限速率耦合细化、共享储腔源项时间、完整账本、取消、回滚、分支、分配、资产重放和真实 MCP 分别验证。数值记录在验证证据中。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 601/601 |
| standard_checks_on_dotnet | 477/477 |
| actual_mcp_groups | 72/72 |
| laboratories | 68 |
| agent_examples | 67 |
| unchanged_laboratories | 66 |
| identical_complete_sample_boundaries | 7641 |
| all_sample_boundaries | 7663 |
| new_core_groups | 14 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| coupled_transport_order | 1 |
| ideal_vapor_mechanical_observed_order | 2 |
| global_cfl | 0.2 |
| nozzle_inventory_fraction | 0.02 |
| maximum_global_substeps | 4096 |
| frozen_work_inverse_iterations | 96 |
| small_increment_expm1_terms | 20 |
| asset_version | power.asset.v41 |
| agent_api_version | 0.46.0 |
| fingerprint_tag | 46 |
| relaxing_fuel_domain | 9 |
| compressible_fuel_chamber_kind | 50 |
| compressible_fuel_nozzle_kind | 51 |
| relaxing_fuel_duct_kind | 52 |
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
| v40_fixture_sha256 | 17d1ac4e78cb9835faa8f50b0bae30c4c6d84ecc86e7936ad03ab416e3978d39 |
| verification_log_sha256 | 7a62b3ee6738412dd8a996cc76ee864e338f1c3ccb0661f477826464d379cd04 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 68 |
| schema_negative_cases | 15 |
| documentation_locales | 10 |
| documentation_files | 260 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| independent_ideal_vapor_shaft_step_ns | absolute_speed_error_rad_s |
|---|---|
| 100000 | 2.867884063562087e-07 |
| 50000 | 7.169742843871063e-08 |
| 25000 | 1.7924008943737135e-08 |
| 12500 | 4.4805972265749006e-09 |

| coupled_temporal_self_refinement_step_ns | reference_step_ns | quality_absolute_error |
|---|---|---|
| 4000 | 50 | 3.3151840717060566e-09 |
| 2000 | 50 | 1.5796856045469099e-09 |
| 1000 | 50 | 7.557253156598165e-10 |
| 500 | 50 | 3.546929971953716e-10 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | maximum_sampled_vapor_mass_residual_kg | final_work_on_fluid_j | final_chamber_quality |
|---|---|---|---|---|---|---|---|
| relaxing-fuel-chamber | e42f317dc73ba1bb | ef3d05f53148387c | 11 | 1.7763568394002505e-15 | 1.3234889800848443e-23 | -0.013348770030170752 | 0.5814118030618711 |
| relaxing-pump-needle | c55dcb4161f444ee | b7e1f60030e41448 | 11 | 1.1004572683659397e-08 | 3.1707487240382657e-20 | 0.0043416095880151285 | 0.0005220656468952762 |

| laboratory | final_outlet_mass_kg | final_outlet_vapor_mass_kg | final_nozzle_pair_entropy_j_k |
|---|---|---|---|
| relaxing-pump-needle | 5.92118672365094e-05 | 1.5650074303960157e-08 | 2.3206811723437562e-05 |

- `artifacts/reports/relaxing-boundary-final-2026-11-17.log`
- `artifacts/reports/relaxing-boundary-verify-exit-2026-11-17.json`
- `artifacts/reports/relaxing-boundary-evidence-2026-11-17.json`
- `artifacts/reports/relaxing-boundary-baseline-2026-11-17.json`
- `artifacts/reports/relaxing-boundary-schema-audit-2026-11-17.json`
- `artifacts/reports/relaxing-boundary-provenance-audit-2026-11-17.json`
- `artifacts/reports/relaxing-boundary-doc-audit-2026-11-17.json`

固定质量分数的熵关系确定体积变化后的压力与温度。做功包括液体冷压缩能，小位移采用稳定的增量函数计算，同一离散功用于轴转矩。每个全局区间在守恒管道及冻结喷嘴输运前后，对各节点仅施加一次相变源项。区间受管道 CFL 和喷嘴两端较小库存的 0.02 比例限制，最多允许 4096 个区间。机械做功与源项演化分开；耦合输运仍为一阶，需要时间细化检查。

参数仍为 `unverified`。喷嘴两端必须具有相同域和材料，弛豫端口拒绝平衡输运模式。有限速率体相弛豫不表示已解析零容积喷嘴内部的化学转化或停留时间。模型不含相间滑移、液体负压张力、成核势垒定律、喷雾、载气或燃烧接收腔。运动储腔保持均匀混合且整体流速为零；管道内部单元仍为刚性且各有一个所有者。仅适用远离临界行为的稀薄理想蒸气，并须满足材料声明的正压、温度边界、正潜焓与分离的共存比容。初始蒸气质量分数是显式研究输入。数值吻合不证明实测标定或实际 Unity 验收。

## 2026-11-17: 有限速率燃料相变弛豫

`relaxing_fuel` 节点具有独立的蒸气质量分数。液体与蒸气共享压力、温度和速度，化学平衡则需要显式声明的有限时间。`relaxing_fuel_duct` 通过显式网格输运质量、动量、总能量和蒸气质量；停留时间由网格几何与实际流速决定。

运行 `relaxing-fuel-evaporation` 或 `relaxing-fuel-duct`。可观察实际与平衡质量分数、化学亲和势、相变熵、端口蒸气库存和全局蒸气残差。蒸发、凝结历史按每个已接受时间步的净源项转移量正负累计，不表示微观正反向总通量。检查覆盖独立指数解析解、熵导数、冻结声学、刚性平衡极限、时间自细化和独立线性声学网格细化。事务、可移植重放与真实 MCP 分别验证；数值记录在验证证据中。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 583/583 |
| standard_checks_on_dotnet | 461/461 |
| actual_mcp_groups | 70/70 |
| laboratories | 66 |
| agent_examples | 65 |
| unchanged_laboratories | 64 |
| identical_complete_sample_boundaries | 7619 |
| all_sample_boundaries | 7641 |
| new_core_groups | 13 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| transport_order | 1 |
| global_cfl | 0.2 |
| maximum_global_substeps | 4096 |
| fixed_quality_flash_iterations | 80 |
| asset_version | power.asset.v40 |
| agent_api_version | 0.45.0 |
| fingerprint_tag | 45 |
| relaxing_fuel_domain | 9 |
| relaxing_fuel_duct_kind | 52 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| relaxing_fuel_material_record_bytes | 180 |
| fuel_duct_record_bytes | 56 + 4 * cell_count |
| reported_states_per_relaxing_node | 8 |
| reported_states_per_relaxing_duct | 13 |
| additional_output_fields | 117..121 |
| phase_relaxation_time_ns | 1..3600000000000 |
| v39_fixture_sha256 | 95b49037e29e2f6be15291cbb45ea8c053e976aa9e3a0df9a9806a00725bcfac |
| verification_log_sha256 | 11cf926daee32bb5f87e835d649a370fcd984390df9ad0664f4a2984b631a9b0 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 66 |
| schema_negative_cases | 15 |
| documentation_locales | 10 |
| documentation_files | 250 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| initial_quality | equilibrium_quality | quality_after_two_tau | specific_entropy_change_j_kg_k |
|---|---|---|---|
| 0.3 | 0.40689075997022106 | 0.3924246686942744 | 5.54875710970839 |
| 0.1 | 0.022095016639203525 | 0.0326383096278805 | 21.749238363251123 |

| temporal_self_refinement_step_ns | reference_step_ns | quality_absolute_error |
|---|---|---|
| 4000 | 50 | 4.841542071720717e-05 |
| 2000 | 50 | 3.054656079609641e-05 |
| 1000 | 50 | 1.4934826843782112e-05 |
| 500 | 50 | 7.0868146199720705e-06 |

| independent_linear_frozen_acoustic_cells | normalized_cell_average_error |
|---|---|
| 4 | 0.11807384309213376 |
| 8 | 0.08979190596364788 |
| 12 | 0.07380850723566255 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | maximum_sampled_vapor_mass_residual_kg | final_source_quality | final_source_phase_entropy_j_k |
|---|---|---|---|---|---|---|---|
| relaxing-fuel-evaporation | 91025ced0013231b | bea1aa00312ec239 | 11 | 0 | 3.3881317890172014e-21 | 0.39242466869427434 | 0.0014286807703571605 |
| relaxing-fuel-duct | 18dcdf1a72d04529 | fc90c667851d977b | 11 | 1.4551915228366852e-11 | 1.1142290872151208e-20 | 0.2931345788652313 | 0.0003028266650770687 |

- `artifacts/reports/relaxing-fuel-final-2026-11-17.log`
- `artifacts/reports/relaxing-fuel-verify-exit-2026-11-17.json`
- `artifacts/reports/relaxing-fuel-evidence-2026-11-17.json`
- `artifacts/reports/relaxing-fuel-baseline-2026-11-17.json`
- `artifacts/reports/relaxing-fuel-schema-audit-2026-11-17.json`
- `artifacts/reports/relaxing-fuel-provenance-audit-2026-11-17.json`
- `artifacts/reports/relaxing-fuel-doc-audit-2026-11-17.json`

守恒 Rusanov 通量输运四个场。每个全局 CFL 区间依次执行半步局部相变、输运和半步相变；共享储腔每次只接受一次源项，与连接管道数无关。孤立定容状态的源项轨迹为精确解，耦合方法仍具有一阶输运误差。CFL 使用冻结质量分数声速上界，局部相变与管道熵变分别检查；越界状态会回滚整个批次。

参数仍为 `unverified`。`initial_vapor_mass_fraction` 必须在 [0,1] 内，弛豫时间必须为 1 ns 至一小时的整数。状态须处于材料温度范围和正压力边界内。模型假设刚性水平等截面管道、单一纯伪流体、液体零热膨胀与理想蒸气，未包含相间滑移、界面传热延迟、表面张力、喷雾或载气。弛豫域与泵、喷嘴、运动腔和燃烧接收腔的直接耦合仍待实现。守恒、重放和细化不证明实测硬件有效性或实际 Unity 验收。 仅适用于远离真实流体临界区的稀薄蒸气；材料需保持正潜焓及分离的两相共存比容。

## 2026-11-17: 平衡燃料喷嘴输运

将 `compressible_fuel_nozzle` 的 `phase_mode` 设为 `equilibrium`，即可在穿越过程中采用瞬时均相相平衡。液体与蒸气共享压力、温度和速度，蒸气质量分数沿等熵线变化。喷嘴与有限储腔使用相同的可压缩液体冷势能和理想蒸气参考。`frozen` 模式作为另一种明确假设继续支持。

运行 `equilibrium-flashing-nozzle` 或 `equilibrium-pump-needle`。新增 `flux_relative_uncertainty` 通道描述最近接受的局部本构通量包络，不约束平均流量、累计输送量、一阶时间积分或标定误差。检查采用独立饱和／熵反演、气体和液体解析阻塞、另行实现的稠密全局压力搜索、能量与熵恒等式，以及解析蒸气排空细化。完整库存、轴／管路／针阀组合、回滚、取消、独立分支、内存分配、可移植资产和实际 MCP 分别验证。数值结果及保留的旧边界见验证证据。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 566/566 |
| standard_checks_on_dotnet | 446/446 |
| actual_mcp_groups | 68/68 |
| laboratories | 64 |
| agent_examples | 63 |
| unchanged_laboratories | 62 |
| identical_complete_sample_boundaries | 7597 |
| all_sample_boundaries | 7619 |
| new_core_groups | 10 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| transport_order | 1 |
| independent_global_pressure_scan_intervals | 4000 |
| maximum_local_flux_relative_uncertainty | 0.0001 |
| stack_intervals | 512 |
| global_splits | 8192 |
| pressure_integral_panels | 256 |
| closure_iterations | 80 |
| asset_version | power.asset.v39 |
| agent_api_version | 0.44.0 |
| fingerprint_tag | 44 |
| compressible_fuel_nozzle_kind | 51 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| compressible_nozzle_record_bytes | 68 |
| compressible_nozzle_quantity_fields | 4 |
| reported_states_per_frozen_nozzle | 13 |
| reported_states_per_equilibrium_nozzle | 14 |
| additional_output_field | 116 |
| v38_fixture_sha256 | b8469401c7a4469a603aa81ef34ca70d9fc98bbc7e56aa7877a4fa65a153e195 |
| verification_log_sha256 | 2be9921f4634380f8b9ce177c8da5c922413f4eb0422b761561ac6ab8d92ba65 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 64 |
| schema_negative_cases | 14 |
| documentation_locales | 10 |
| documentation_files | 240 |
| build_runner_native_aot_publish | false |
| nuget_vulnerability_audit_disabled | false |
| host_runtime_patched_by_task | false |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | step_ns | normalized_mass_errors |
|---|---|---|
| analytic_choked_vapor_blowdown | 1000000, 500000, 250000, 125000 | 4.9392239954291264e-08, 2.4695055752880482e-08, 1.2347261926729528e-08, 6.1735645367117e-09 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | final_delivered_mass_kg | final_pair_entropy_change_j_k | last_flux_relative_uncertainty | last_equilibrium_exit_vapor_fraction |
|---|---|---|---|---|---|---|---|---|
| equilibrium-flashing-nozzle | 8099b7425ea5b4d9 | 557164f82f2dd0e3 | 11 | 1.1641532182693481e-10 | 1.7661137765032928e-07 | 6.957073803745578e-06 | 1.1571916635366719e-05 | 0.21267793887461828 |
| equilibrium-pump-needle | a20286a9c7bbf3c1 | 30337e4b5d9e0b28 | 11 | 2.218044357904514e-08 | 1.6315747705993148e-05 | 8.685222016514312e-05 | 2.7755575615628914e-13 | 0 |

- `artifacts/reports/equilibrium-nozzle-final-2026-11-17.log`
- `artifacts/reports/equilibrium-nozzle-verify-exit-2026-11-17.json`
- `artifacts/reports/equilibrium-nozzle-evidence-2026-11-17.json`
- `artifacts/reports/equilibrium-nozzle-baseline-2026-11-17.json`
- `artifacts/reports/equilibrium-nozzle-schema-audit-2026-11-17.json`
- `artifacts/reports/equilibrium-nozzle-provenance-audit-2026-11-17.json`
- `artifacts/reports/equilibrium-nozzle-doc-audit-2026-11-17.json`

平衡声速平方为正，使密度沿等熵线随压力增加；焓降则随压力增加而减小。利用这两个单调因子，可对各压力区间的通量给出上界，覆盖相边界和多个极值。分支定界返回采样流量下界及剩余上界，相对宽度不超过 1e-4。最多使用 512 个栈上区间和 8192 次分裂。热力学端点差使用舍入裕量和单调压力积分界，最多细化 256 个 Riemann 区间及 80 次闭合迭代。无法满足包络时拒绝整个批次。光滑内部极值满足声速条件，相边界极值则可能不光滑。

参数仍为 `unverified`。这一平衡极限采用单一纯伪流体、理想蒸气、零液体热膨胀和共同相速度，未包含有限成核与弛豫时间、相间滑移、喷雾、载气及燃烧接收腔耦合。数值包络使用声明的 binary64 裕量，不是形式化的定向舍入区间证明。临界过渡附近的喉部分类须结合通量包络解释。实测硬件有效性和实际 Unity 验收仍待完成。

## 2026-11-17: 冻结相态可压缩燃料喷嘴

`compressible_fuel_nozzle` 在有限 `compressible_fuel` 储腔之间提供单向流动，可连接轴驱动腔室。液体压缩能与理想蒸气使用同一储腔材料。显式声明 `phase_mode` 为 `frozen`：通过喷嘴时蒸气质量分数不变，主体储腔则重新达到相平衡。

运行 `compressible-fuel-nozzle` 检查有限蒸气排放，或运行 `compressible-pump-needle` 检查管路供给、轴驱动泵、单向入口和电磁针阀输送。可读取累计质量、焓、喷流动能、壁面热、冲量和成对熵变。平均流量与力覆盖完整时间步，喉部、出口和相分数通道保留最近接受的穿越状态。检查对比精确液体功、气体／液体解析阻塞、独立压力积分、冻结熵和声速导数、稠密通量扫描及解析阻塞排空细化。守恒、实际针阀运动、回放、分支、回滚、取消、内存分配和资产／MCP 操作分别验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 552/552 |
| standard_checks_on_dotnet | 434/434 |
| actual_mcp_groups | 66/66 |
| laboratories | 62 |
| agent_examples | 61 |
| unchanged_laboratories | 60 |
| identical_complete_sample_boundaries | 7575 |
| all_sample_boundaries | 7597 |
| new_core_groups | 10 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| transport_order | 1 |
| independent_pressure_quadrature_panels | 4096 |
| independent_flux_scan_intervals | 2000 |
| asset_version | power.asset.v38 |
| agent_api_version | 0.43.0 |
| fingerprint_tag | 43 |
| compressible_fuel_nozzle_kind | 51 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| compressible_nozzle_record_bytes | 68 |
| compressible_nozzle_quantity_fields | 4 |
| additional_reported_states_per_nozzle | 13 |
| v37_fixture_sha256 | 60dd76119b8079bf5c9ac731026cd4ced1893b36470816955008847e8bbb3db7 |
| verification_log_sha256 | 9599880293002adba43920747a1ef01b3de06594de3a943ae9ae51f7859f0528 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 62 |
| schema_negative_cases | 14 |
| documentation_locales | 10 |
| documentation_files | 230 |
| build_runner_native_aot_publish | false |
| nuget_vulnerability_audit_disabled | false |
| host_runtime_patched_by_task | false |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | step_ns | normalized_mass_errors |
|---|---|---|
| analytic_choked_vapor_blowdown | 1000000, 500000, 250000, 125000 | 4.939224007584049e-08, 2.469505587442971e-08, 1.2347262048278756e-08, 6.173564658260928e-09 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | final_delivered_mass_kg | final_pair_entropy_change_j_k |
|---|---|---|---|---|---|---|
| compressible-fuel-nozzle | 65c49a0b6da4c438 | 9ae549d2dcea957d | 11 | 3.725290298461914e-09 | 2.5303190773661796e-09 | 5.815403443478657e-07 |
| compressible-pump-needle | a238a7853adba1e9 | 996acf904f8b56de | 11 | 2.223414456367645e-08 | 2.0271463574203465e-05 | 0.00011595302227825816 |

- `artifacts/reports/compressible-nozzle-final-2026-11-17.log`
- `artifacts/reports/compressible-nozzle-verify-exit-2026-11-17.json`
- `artifacts/reports/compressible-nozzle-evidence-2026-11-17.json`
- `artifacts/reports/compressible-nozzle-baseline-2026-11-17.json`
- `artifacts/reports/compressible-nozzle-schema-audit-2026-11-17.json`
- `artifacts/reports/compressible-nozzle-provenance-audit-2026-11-17.json`
- `artifacts/reports/compressible-nozzle-doc-audit-2026-11-17.json`

守恒的一阶子步在储腔之间转移相同的质量和焓，并在接收流体与壁面之间分配喷流动能。接受子步前检查两端材料状态与总熵变。每个区间最多 4096 个子步，每个候选最多减半 64 次；初始转移量上限是较小储腔质量的 0.1 倍。闭阀压差允许 128 倍 binary64 epsilon 乘以最大体积模量或端口压力的舍入量，报告压力不作钳制。失败区间会回滚整个批次。应减小时间步并检查库存、材料边界、针阀行程及阀口面积。

参数仍为 `unverified`。模型采用理想蒸气及可压缩、零热膨胀液体组成的纯伪流体。须遵守声明的温压范围，包括理想喷流温度。冻结穿越可保留过热液体，但不预测实测成核或亚稳态极限。有限速率弛豫、相间滑移、解析喷雾、不凝载气、燃烧接收腔耦合、实测特性图及实际 Unity 验收仍待完成。守恒与回放不能证明硬件有效性。

## 2026-10-26: 轴驱动可压缩燃料腔室

`compressible_fuel_chamber` 将转轴连接到有限的 `compressible_fuel` 储腔。轴运动改变容积，同一压力功同时改变流体能量和轴转矩。储腔可通过 `equilibrium_fuel_duct` 供给或接收燃料，并发生平衡闪蒸与凝结。

运行 `compressible-fuel-chamber-duct` 或 `electric-compressible-fuel-duct`。结合各单元状态读取储腔质量、容积、压力、温度、熵、蒸气分数，以及腔室转矩、功率和功。检查采用独立液体功与理想蒸气极限、另行反演的平衡等熵线及压力积分、液体轴运动 ODE 和理想蒸气半离散方程 RK4 细化。守恒、电气／齿轮／液压／离合器组合、精确资产回放、实际 MCP 和无分配事务分别验证。详细数值结果见验证证据。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 538/538 |
| standard_checks_on_dotnet | 422/422 |
| actual_mcp_groups | 64/64 |
| laboratories | 60 |
| agent_examples | 59 |
| unchanged_laboratories | 58 |
| identical_complete_sample_boundaries | 7553 |
| all_sample_boundaries | 7575 |
| new_core_groups | 8 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| closed_liquid_mechanical_order | 2 |
| complete_duct_transport_order | 1 |
| independent_rk4_steps | 4000, 8000 |
| independent_isentrope_quadrature_panels | 256 |
| asset_version | power.asset.v37 |
| agent_api_version | 0.42.0 |
| fingerprint_tag | 42 |
| compressible_fuel_chamber_kind | 50 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_chamber_record_bytes | 40 |
| fuel_chamber_quantity_fields | 3 |
| additional_reported_states_per_compressible_chamber | 4 |
| v36_fixture_sha256 | 093420e1031206913600e1581ed717012194d303f60f8afec7595a324f789cc5 |
| verification_log_sha256 | 6d522006d80050beed5cf1e194370a837ea564c8f097cf40113541712edb9dad |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 60 |
| schema_negative_cases | 13 |
| documentation_locales | 10 |
| documentation_files | 220 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | step_ns | normalized_errors |
|---|---|---|
| closed_liquid_shaft | 100000, 50000, 25000, 12500 | 3.029892336670059e-06, 7.57468126977301e-07, 1.8936980765715817e-07, 4.734514256199418e-08 |
| moving_vapor_duct | 1000, 500, 250, 125 | 0.0003081770469322745, 0.0001529805876784644, 7.621636547253657e-05, 3.804007645861641e-05 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | final_chamber_vapor_fraction | final_shaft_work_to_fluid_j |
|---|---|---|---|---|---|---|
| compressible-fuel-chamber-duct | 4dc90226555e261a | 58ca174554cb97a2 | 11 | 7.450580596923828e-09 | 0.00019321851778233967 | -0.0019504693745775968 |
| electric-compressible-fuel-duct | e7bfdc1dbb2a257f | 88bfb8a3f73fe406 | 11 | 8.523488772421706e-12 | 1 | -0.002862662570127313 |

- `artifacts/reports/compressible-chamber-final-2026-10-26.log`
- `artifacts/reports/compressible-chamber-verify-exit-2026-10-26.json`
- `artifacts/reports/compressible-chamber-evidence-2026-10-26.json`
- `artifacts/reports/compressible-chamber-baseline-2026-10-26.json`
- `artifacts/reports/compressible-chamber-schema-audit-2026-10-26.json`
- `artifacts/reports/compressible-chamber-provenance-audit-2026-10-26.json`
- `artifacts/reports/compressible-chamber-doc-audit-2026-10-26.json`

可变容积储腔依次使用半步管路输运、整步轴功、半步输运。输运仍具有一阶数值扩散，对称分裂不会提高其阶数。光滑的纯液体闭腔轴运动呈二阶收敛。每个机械区间的角增量限制为 0.25 rad。管路 CFL、材料边界、完整回滚、取消与独立分支仍适用。静止端口／壳体冲量与活塞压力功分别核算。

参数仍为 `unverified`。模型采用平衡纯伪流体：可压缩且零热膨胀的液体、理想蒸气、混合储腔和刚性管路单元。须遵守声明的温压边界。腔室不解析主体动能，也不自动附带止回阀。有限速率成核、相间滑移、真实流体临界行为、实测标定与实际 Unity 验收仍待完成。

## 2026-10-23: 可压缩平衡燃料管路

`equilibrium_fuel_duct` 通过显式的 `compressible_fuel` 单元输运质量、动量和总能量。液体可压缩，蒸气为理想气体；两相共享压力、温度和速度。局部平衡允许凝结与闪蒸。两个有限静止储罐和一个有限热壁面闭合各项收支。

运行 `equilibrium-fuel-condensing-duct` 或 `equilibrium-fuel-flashing-duct`。每个单元提供密度、速度、相分数、声速、温度和能量通道，可观测端口质量与能量、壁面冲量及完整库存。独立检查覆盖液体压缩功、理想蒸气极限、化学势相等、Clapeyron 与 Gibbs 关系、通过熵反演得到的声速、质量能量反演、守恒与有限壁面摩擦。声波单元平均误差在 8、16、24 个单元上依次减小。精确回放、回滚、取消、分支、无分配步进、可移植资产与实际 MCP 分别验证；详细结果保存在验证证据中。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 526/526 |
| standard_checks_on_dotnet | 412/412 |
| actual_mcp_groups | 62/62 |
| laboratories | 58 |
| agent_examples | 57 |
| unchanged_laboratories | 56 |
| identical_complete_sample_boundaries | 7531 |
| all_sample_boundaries | 7553 |
| new_core_groups | 9 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| transport_method_order | 1 |
| empirical_convergence_order_claimed | false |
| asset_version | power.asset.v36 |
| agent_api_version | 0.41.0 |
| fingerprint_tag | 41 |
| compressible_fuel_domain | 8 |
| equilibrium_fuel_duct_kind | 49 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| compressible_fuel_material_record_bytes | 160 |
| fuel_duct_record_bytes | 56 + 4 * cell_count |
| cell_count_bounds | 1..24 |
| additional_reported_states_per_node | 3 |
| additional_reported_states_per_duct | 11 |
| additional_output_fields | 112-115 |
| v35_fixture_sha256 | a5f8117c0240e888ee9cd9556f13cf668aff5d50ca8e9afad1c6d053310a4ac4 |
| verification_log_sha256 | f5620c5c36fb62b0f527ee4c6fd0d46608d7e6dfa1037c115d3b763133a8c0c0 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 58 |
| schema_negative_cases | 16 |
| documentation_locales | 10 |
| documentation_files | 210 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | cell_counts | normalized_cell_average_errors |
|---|---|---|
| linear_vapor_acoustics | 8, 16, 24 | 0.09390287687165255, 0.0630137934898812, 0.04692764998969021 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j | initial_first_cell_vapor_fraction | final_first_cell_vapor_fraction |
|---|---|---|---|---|---|---|
| equilibrium-fuel-condensing-duct | 2552e69b3a50eb9f | a74c5bd9f4c25940 | 11 | 1.1175870895385742e-08 | 0.1 | 0.00036893825719500376 |
| equilibrium-fuel-flashing-duct | 040a92e35b2df96c | 45e5ec071dd06e39 | 11 | 1.1641532182693481e-10 | 0 | 0.0023026749474771954 |

- `artifacts/reports/equilibrium-duct-final-2026-10-23.log`
- `artifacts/reports/equilibrium-duct-verify-exit-2026-10-23.json`
- `artifacts/reports/equilibrium-duct-evidence-2026-10-23.json`
- `artifacts/reports/equilibrium-duct-baseline-2026-10-23.json`
- `artifacts/reports/equilibrium-duct-schema-audit-2026-10-23.json`
- `artifacts/reports/equilibrium-duct-provenance-audit-2026-10-23.json`
- `artifacts/reports/equilibrium-duct-doc-audit-2026-10-23.json`

守恒 Rusanov 通量使用同一子步状态推进所有界面。速度上界取最大速度绝对值加材料声速上界。CFL 限制为 0.2 乘最小端口体积再除以截面积和速度，每个积分区间最多 4096 个子步。输运与局部精确阻力衰减采用一阶分裂。数值扩散计入总熵变，与单独报告的摩擦热区分。静止边界吸收储罐动量，机械功为零；流入动能在有限储罐内转化为内能。无效状态或超过舍入误差的熵减会拒绝整个批次。拒绝后应减小时间步，并检查材料边界与单元分辨率。

参数仍为 `unverified`。须处于声明的温压范围内，并满足潜焓为正、两相共存比容分离及稀薄蒸气条件。这是采用瞬时均相平衡的刚性等截面水平管路，未包含有限速率成核、相间滑移、表面张力、重力、管壁弹性或真实流体临界行为。一阶数值扩散会抹平相变及声波前沿；守恒与回放不能证明空间精度或实测硬件有效性。实际 Unity 验收仍待完成。

## 2026-10-23: 有限液体燃油管路动量

`fuel_inertial_pipe` 连接两个有限燃油节点和有限热壁面。水平刚性管路拥有独立的液体质量、热内能与动能，不替代两端容器库存。管内密度恒定，温度随完全混合库存变化。端口及整条管路必须保持液态；现有准静态连接保留各自的两相行为。

独立有限柔性谐振解及单独的非线性动量/温度 RK4 积分验证精度与一阶细化。检查覆盖摩擦热分配、成对熵、物理反转、完整能量/质量/燃油账本、离合器试探区间、无分配步进、回滚、取消及独立分支。便携资产和实际 MCP 检查每个采样边界。这不证明硬件标定或实际 Unity 验收。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 513/513 |
| standard_checks_on_dotnet | 401/401 |
| actual_mcp_groups | 60/60 |
| laboratories | 56 |
| agent_examples | 55 |
| unchanged_laboratories | 54 |
| identical_complete_sample_boundaries | 7379 |
| all_sample_boundaries | 7531 |
| new_core_groups | 7 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| convergence_order | 1 |
| independent_rk4_steps | 10000, 20000 |
| asset_version | power.asset.v35 |
| agent_api_version | 0.40.0 |
| fingerprint_tag | 40 |
| fuel_pipe_kind | 48 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_pipe_record_bytes | 88 |
| fuel_pipe_quantity_fields | 7 |
| additional_reported_states_per_pipe | 13 |
| resistance_units | pa_s_m3 / 53; pa_s2_m6 / 54 |
| additional_output_fields | 107-111 |
| v34_fixture_sha256 | 51c0f51ef6ff0db9d84d952793da0fe2592f855f12302a96774294193d02b587 |
| verification_log_sha256 | b766d0d57f17dbc37d5565d0b33d528e075c2b4f0aa4a3452b6ac9047a613e07 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 56 |
| schema_negative_cases | 12 |
| documentation_locales | 10 |
| documentation_files | 210 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | step_ns | normalized_errors |
|---|---|---|
| finite_compliance_harmonic | 2000000, 1000000, 500000, 250000 | 0.0013357399212237996, 0.0006672710470717257, 0.0003334847696376677, 0.0001667045683679429 |
| nonlinear_thermal | 200000, 100000, 50000, 25000 | 1.5209877863320287e-05, 7.53194873812646e-06, 3.7476001908842706e-06, 1.8691907269996478e-06 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j |
|---|---|---|---|---|
| inertial-fuel-line | 9b7f2a6b6b3cb7b7 | 549f8d1c054b2b3f | 71 | 1.1641532182693481e-10 |
| inertial-pump-fed-cylinder | 3ff9ef7bd3e02dfb | 3e16e08ae5051507 | 81 | 1.2129731885579531e-08 |

- `artifacts/reports/fuel-pipe-final-2026-10-23.log`
- `artifacts/reports/fuel-pipe-evidence-2026-10-23.json`
- `artifacts/reports/fuel-pipe-baseline-2026-10-23.json`
- `artifacts/reports/fuel-pipe-schema-audit-2026-10-23.json`
- `artifacts/reports/fuel-pipe-provenance-audit-2026-10-23.json`
- `artifacts/reports/fuel-pipe-doc-audit-2026-10-23.json`

动量方程采用中点流量及接受的末态压力；端口能量与管内混合采用后向欧拉，因此完整耦合为一阶收敛。即使没有摩擦，末态压力离散也会将部分压力/动能振荡转为数值显热；该部分不记作物理摩擦。成对熵变化包含混合与时间离散。零流量事件分别保留正反向输运历史。

参数保持 `unverified`。遵守材料温压区间与压力修正的液态稳定条件。失败区间完整回滚；减小节拍并检查源耗尽、压力及相态边界。模型不包含变密度两相动量、空化、声波、重力、运动管形及解析热前沿。规定燃烧不证明详细化学平衡或反应熵准确性。

## 2026-10-20: 液体入口动量参考

`LiquidColumn` 是独立 C# 参考模型，描述水平刚性管中的恒定截面、均匀流速、恒定液体密度与恒定温度。每个局部区间内给定绝对端口压力。线性和二次阻力系数是显式研究输入。它不是图元件，不改变现有燃油网络或喷嘴方程。

独立的无损加速、线性阻力指数解与二次阻力双曲正切解检查极限。独立积分的变压 RK4 参考验证包含反转的平滑二阶细化。测试还覆盖被动衰减、稳态流动、完整能量平衡、非负熵产、压力及粗步长拒绝、不可变共享使用，以及两个程序集目标上的分配。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 502/502 |
| standard_checks_on_dotnet | 392/392 |
| actual_mcp_groups | 58/58 |
| laboratories | 54 |
| agent_examples | 53 |
| unchanged_laboratories | 54 |
| identical_complete_sample_boundaries | 7379 |
| new_core_groups | 6 |
| convergence_order | 2 |
| independent_rk4_steps | 20000, 40000 |
| maximum_internal_intervals | 2 |
| graph_component | false |
| asset_format | power.asset.v34 |
| agent_api_version | 0.39.0 |
| verification_log_sha256 | ca5b2d46919c411d5b781b315b152bd906f6d0839e894e7257bbd53a943bd3b8 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| documentation_locales | 10 |
| documentation_files | 60 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| reference | interval_counts | normalized_errors |
|---|---|---|
| linear | 10, 20, 40, 80 | 5.1713882833185263e-05, 1.2927512993845731e-05, 3.231818398890559e-06, 8.079508596700909e-07 |
| quadratic | 10, 20, 40, 80 | 0.0005959789277412566, 0.00014891933866423854, 3.722512036997342e-05, 9.305985415002721e-06 |
| changing-pressure | 100, 200, 400, 800 | 7.556351839870537e-06, 1.8960140672276058e-06, 4.757354594406252e-07, 1.1881904671850701e-07 |

- `artifacts/reports/liquid-column-final-2026-10-20.log`
- `artifacts/reports/liquid-column-evidence-2026-10-20.json`
- `artifacts/reports/liquid-column-baseline-2026-10-20.json`
- `artifacts/reports/liquid-column-doc-audit-2026-10-20.json`

参数保持 `unverified`。压力下限是调用方声明的液态有效边界，不是预测的蒸汽压或 NPSH 裕量。可压缩性、声波、重力、运动几何、热储存、空化、相间滑移和相变弛豫动力学不在本参考范围。现有两相燃油连接仍为准静态。实际 Unity 验收与实测硬件标定分别进行。

## 2026-10-20: 冻结汽相质量分数的燃油喷流与有限体积接收腔

燃油域泵现在可向物理针阀和冻结汽相质量分数喷嘴供油，并进入有限液体体积的燃烧接收腔。完整库存包括相变、排量功、射流动能和静止壁面冲量。

独立伯努利和理想气体极限、单独的混合物通量极值求解、能量/熵检查及独立积分的液体喷嘴/接收腔 ODE 验证方程。时间细化为一阶。便携资产重放、实际 MCP、回滚、取消、独立分支和分配检查覆盖集成。实际 Unity Editor/Play/Player/IL2CPP 尚未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 496/496 |
| standard_checks_on_dotnet | 386/386 |
| actual_mcp_groups | 58/58 |
| laboratories | 54 |
| agent_examples | 53 |
| unchanged_laboratories | 52 |
| identical_complete_sample_boundaries | 7287 |
| all_sample_boundaries | 7379 |
| new_core_groups | 7 |
| new_constitutive_groups | 7 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| convergence_order | 1 |
| independent_rk4_reference_steps | 1000, 2000 |
| asset_version | power.asset.v34 |
| agent_api_version | 0.39.0 |
| fingerprint_tags | 38, 39 |
| fuel_discharge_kind | 46 |
| finite_fuel_film_kind | 47 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| finite_fuel_film_record_bytes | 112 |
| regular_fuel_film_record_bytes | 100 |
| fuel_discharge_record_bytes | 52 |
| fuel_discharge_orifice_extension_bytes | 36 |
| additional_reported_states_per_discharge | 11 |
| v33_fixture_sha256 | 3e3804c7277baea26c330c47a319669c5f61142486fb73f127679e56192fe9ba |
| verification_log_sha256 | b39f7313ca8f90d028a0b76ade58d950dfddcaf73750de7891c62d0026042b2d |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 54 |
| schema_negative_cases | 11 |
| documentation_locales | 10 |
| documentation_files | 200 |
| calibration | unverified |
| actual_unity_editor_play_player_il2cpp | unverified |

| step_ns | normalized_error |
|---|---|
| 200000 | 9.43999202748097e-05 |
| 100000 | 4.716734258499583e-05 |
| 50000 | 2.356437988192822e-05 |
| 25000 | 1.1782714233986302e-05 |

| laboratory | fingerprint | final_state_hash | sample_boundaries | maximum_sampled_energy_residual_j |
|---|---|---|---|---|
| finite-volume-fuel-discharge | 53190b5628ca0ab4 | 82f9e4a926d43249 | 11 | 2.2737367544323206e-13 |
| pump-fed-finite-volume-cylinder | e4225e412bfa9802 | a4d2b9f5703c79d8 | 81 | 1.6226408661168534e-08 |

- `artifacts/reports/fuel-discharge-evidence-2026-10-20.json`
- `artifacts/reports/fuel-discharge-final-2026-10-20.log`
- `artifacts/reports/fuel-discharge-baseline-2026-10-20.json`
- `artifacts/reports/fuel-discharge-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-discharge-provenance-audit-2026-10-20.json`
- `artifacts/reports/fuel-discharge-doc-audit-2026-10-20.json`

参数保持 `unverified`。执行声明的温度边界、正气体体积和稀薄蒸汽材料域。模型省略局部入口惯性、有限速率成核、相间滑移、解析喷雾、真实流体临界行为和实测硬件标定。规定燃烧不能证明化学平衡或反应熵准确性。继续入口动力学、点火、进排气、机械损失及 ECU/TCU 协调控制。

## 2026-10-20: 轴驱动相变燃料泵

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。新增燃料泵检查覆盖两个程序集目标。Standard 程序集检查由 .NET 10 托管，实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 478/478 |
| standard_checks_on_dotnet | 370/370 |
| actual_mcp_groups | 56/56 |
| laboratories | 52 |
| agent_examples | 51 |
| unchanged_laboratories | 50 |
| identical_complete_sample_boundaries | 7085 |
| all_sample_boundaries | 7287 |
| new_core_groups | 8 |
| new_constitutive_groups | 4 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| closed_liquid_convergence_order | 2 |
| phase_changing_pump_convergence_order | 1 |
| independent_rk4_reference_step_counts | 16000, 32000 |
| independent_rk4_refinement_difference | 7.3033901113193e-09 |
| asset_version | power.asset.v33 |
| agent_api_version | 0.38.0 |
| fingerprint_tag | 37 |
| fuel_chamber_kind | 44 |
| fuel_check_valve_kind | 45 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_chamber_geometry_bytes | 40 |
| fuel_chamber_quantity_fields | 3 |
| additional_reported_states_per_chamber | 3 |
| v32_fixture_sha256 | dc53c55f9ed58503a4e37d3b9a57ace52e5aac8196fdb5707bb555c47f3a593e |
| verification_log_sha256 | 81b64552d28447704043ee7b253aad25486200a94f06e1a3a601ea09fc602b8e |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 52 |
| audited_documents | 200 |
| documentation_locales | 10 |
| source_state | working_tree |
| baseline_revision | 904b97a95df5e08dbbc838a648d363a16ac07d56 |
| acceptance_scope | local_windows_only |

| Identifier | equilibrium-fuel-pump | electric-equilibrium-fuel-pump |
|---|---|---|
| boundaries | 101 | 101 |
| state_count | 21 | 28 |
| fingerprint | 30f8057b21ff5860 | faa54f82c2b83d52 |
| source_sha256 | f07afca1eeb49e9a462366a6458985b3396c8bd319c67799c6b44c78c64265fa | 4cdd4d0eab90afb2e7d0092316a4a1cedd86ec1a91f1943a8d0ae8a390dc6878 |
| report_sha256 | 8cf56eb4a84b5ff27db280470a03ee5264e47679ec9603394e7f4402c9738eff | f4589b23ef386cf53ff9b0f5d0760c7d342660bf066255cf6fc8e5f0b7d73873 |
| final_state_hash | 99856e5951328734 | 63199f094da67091 |
| max_sampled_energy_residual_j | 1.862645149230957e-09 | 1.8570620735625099e-09 |
| max_sampled_mass_residual_kg | 6.911788849595091e-18 | 6.667843360785852e-18 |
| max_sampled_fuel_residual_kg | 6.911788849595091e-18 | 6.667843360785852e-18 |
| maximum_sampled_vapor_kg | 5.177782452991471e-08 | 0 |
| final_delivered_kg | 7.361187328902878e-05 | 0.0004189649656093893 |
| final_chamber_work_j | 0.026875072320387147 | 0.16071542089376198 |
| final_shaft_speed_rad_s | 99.73088716821476 | 100.37362340296784 |

| Identifier | Normalized errors | Error ratios |
|---|---|---|
| closed_liquid | 7.017638564699169e-07, 1.7544040498140845e-07, 4.386006580148205e-08, 1.0965013230723741e-08 | 4.000012748171001, 4.000003232450241, 4.000001174516329 |
| phase_changing_pump | 2.488428192603582e-05, 1.2876657736742689e-05, 6.204988735247702e-06, 3.007042341865784e-06 | 1.9325109383803978, 2.0752104937106957, 2.0634856546109304 |

| inlet_conductance_m3_s_pa | delivered_kg | maximum_vapor_kg |
|---|---|---|
| 1e-11 | 7.361187328902878e-05 | 5.177782452991471e-08 |
| 3e-10 | 0.00041896562499261326 | 0.0 |

独立液体压力/功、理想蒸气绝热关系和两相熵反演检查本构关系。封闭液体轴运动验证二阶细化；完整相变充填/排出实验相对独立反演的 RK4 参考验证一阶细化。入口不足、充分液体供给、电驱动、齿轮/液压/离合器组合、精确回放、回滚和分配检查覆盖集成。资产 v33 保存几何并读取 v1-v32。实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

参数保持 `unverified`。整个循环均遵守物性温度、压力及可分辨体积边界。模型假设不可压缩液体、理想伪组分蒸气、瞬时共同温度平衡及零外部壳体压力。局部入口惯性/NPSH、临界流、成核延迟、阀惯性/滞回、真实燃料混合物及实测标定仍待实现。物理喷油器交接与接收端排量/动能功耦合仍是独立要求。

- `artifacts/reports/fuel-pump-final-2026-10-20.log`
- `artifacts/reports/fuel-pump-evidence-2026-10-20.json`
- `artifacts/reports/fuel-pump-baseline-2026-10-20.json`
- `artifacts/reports/fuel-pump-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-doc-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-provenance-audit-2026-10-20.json`
- `tests/Power.Tests/Fixtures/equilibrium-fuel-network-v32.powerasset`
- `artifacts/reports/equilibrium-fuel-pump.json`
- `artifacts/reports/electric-equilibrium-fuel-pump.json`

[轴驱动相变燃料泵](FUEL_CHAMBER_PUMP.zh-CN.md)


## 2026-10-20: 相平衡燃料输运网络

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。新增燃料网络检查覆盖两个程序集目标。Standard 程序集检查由 .NET 10 托管，实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 462/462 |
| standard_checks_on_dotnet | 356/356 |
| actual_mcp_groups | 54/54 |
| laboratories | 50 |
| agent_examples | 49 |
| unchanged_laboratories | 48 |
| identical_complete_sample_boundaries | 7042 |
| all_sample_boundaries | 7085 |
| new_core_groups | 9 |
| new_asset_groups | 2 |
| new_integrated_groups | 2 |
| new_actual_mcp_groups | 2 |
| transport_convergence_order | 1 |
| asset_version | power.asset.v32 |
| agent_api_version | 0.37.0 |
| mcp_suite_timeout_seconds | 1800 |
| mcp_operation_timeout_seconds | 600 |
| fuel_domain | 7 |
| fuel_restriction_kind | 42 |
| fuel_heat_link_kind | 43 |
| fingerprint_tag | 36 |
| count_table_int32 | 40 |
| count_table_bytes | 160 |
| header_bytes | 238 + UTF-8 name length |
| fuel_material_record_bytes | 148 |
| fuel_material_quantity_fields | 12 |
| additional_states_per_fuel_node | 2 |
| additional_states_per_fuel_link | 5 |
| accepted_near_capacity_states | 124 |
| rejected_capacity_states | 129 |
| nonfinite_normalized_flow | NumericalFailure / complete rollback |
| v31_fixture_sha256 | 8042d65c3171a71cd79eaa0b49ba733a232a805bd4ed429d23a93e5821016349 |
| verification_log_sha256 | f1ad1804f19f54932590bced69e4c7d319ae3bc045b4acece7a718e9aa3ffd89 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| schema_laboratories | 50 |
| audited_documents | 190 |
| documentation_locales | 10 |
| source_state | working_tree |
| baseline_revision | d36f416c882925474dbfb2d25f81e39bd70e0211 |
| acceptance_scope | local_windows_only |

| Identifier | equilibrium-fuel-network | electrothermal-fuel-network |
|---|---|---|
| boundaries | 22 | 21 |
| state_count | 15 | 21 |
| fingerprint | e27805e1a2c808d1 | e07bad65ca9c3215 |
| source_sha256 | d9c4b378d6a5080fb456bac71569cd2c0e564ddcf8fd03bcd15bfd594e857ef7 | 9af1e5d35e821ba314c512eab452b325d4f3652787dab8f23365f5f3b2ec1090 |
| report_sha256 | 34c3bde1599613b896ccc4e054d19b854369b791a72137b524a329dd98bef44f | 0558728552240dc70a69a3a4c46417012df1cfdc2e662341c09ddc403ba872ca |
| final_state_hash | 61b040af166ad9c7 | 675bb21a911fc936 |
| max_sampled_energy_residual_j | 1.0913936421275139e-10 | 6.9003007752144185e-09 |
| max_sampled_mass_residual_kg | 5.421010862427522e-20 | 5.421010862427522e-20 |
| max_sampled_fuel_residual_kg | 5.421010862427522e-20 | 5.421010862427522e-20 |
| final_donor_vapor_kg | 6.354078034825645e-08 | 6.85091337500224e-08 |
| final_link_entropy_j_k | 0.004268953263094927 | 0.005100906194149379 |
| final_heat_entropy_j_k | 0.008489760659647926 | 5.323274810960101e-05 |

| Identifier | Normalized errors | Error ratios |
|---|---|---|
| liquid | 0.00035614510680141416, 0.00017889748238547338, 8.965668828815983e-05, 4.488054760116941e-05 | 1.9907776345003132, 1.9953612586100706, 1.9976736711167877 |
| two_phase_wall | 0.00016997336466461097, 8.49514500003881e-05, 4.263682568381033e-05, 2.134770042729958e-05 | 2.0008294698187545, 1.9924431201885908, 1.9972561367446433 |

实验覆盖液体排出并进入共存区、反向流、开度变化及有限壁/机电热耦合。独立液体压力指数解、同时求解两相质量/焓/传热的 ODE、热驱动反流及离合器试探捕获检查精度与组合。资产和实际 MCP 保持每个采样值及哈希一致。资产 v32 保存新物性记录并读取 v1-v31。实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

本构闭合关系的物性及可分辨壁变形边界仍适用。参数保持 `unverified`。泵充填与轴功、喷油器交接、局部流体惯性、临界流、成核延迟、相间滑移及真实混合物测量仍需单独推进。现有泵供油喷油器燃轨在完成这些耦合前仍沿用分离液体路径。

- `artifacts/reports/fuel-network-final-2026-10-20.log`
- `artifacts/reports/fuel-network-evidence-2026-10-20.json`
- `artifacts/reports/fuel-network-baseline-2026-10-20.json`
- `artifacts/reports/fuel-network-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-network-doc-audit-2026-10-20.json`
- `artifacts/reports/fuel-network-overflow-before-2026-10-20.log`
- `artifacts/reports/fuel-network-provenance-audit-2026-10-20.json`
- `artifacts/reports/fuel-network-overflow-after-2026-10-20.log`
- `tests/Power.Tests/Fixtures/equilibrium-tank-supply-v31.powerasset`
- `artifacts/reports/equilibrium-fuel-network.json`
- `artifacts/reports/electrothermal-fuel-network.json`

[相平衡燃料输运网络](EQUILIBRIUM_FUEL_NETWORK.zh-CN.md)


## 2026-10-20: 柔性燃料容积参考模型

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。新增本构检查覆盖两个程序集目标。Standard 程序集检查由 .NET 10 托管，实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 449/449 |
| standard_checks_on_dotnet | 345/345 |
| actual_mcp_groups | 52/52 |
| laboratories | 48 |
| agent_examples | 47 |
| unchanged_laboratories | 48 |
| identical_complete_sample_boundaries | 7042 |
| new_constitutive_groups_per_assembly | 9 |
| roundtrip_states_per_assembly | 80 |
| independent_entropy_maximum_states_per_assembly | 4 |
| finite_bath_convergence_order | 1 |
| finite_bath_reference_tolerance_j | 2e-6 |
| heat_interval_energy_residual_tolerance_j | 5e-13 |
| entropy_decrease_roundoff_j_k | 1e-13 |
| entropy_maximum_tolerance_j_k | 1e-10 |
| wall_expansion_roundoff_relative | 2.8421709430404007e-14 |
| asset_version | power.asset.v31 |
| agent_api_version | 0.36.0 |
| graph_transport | separated_liquid_only |
| verification_log_sha256 | f663d7d383b7961572c48cd6dd05e7e26c68313a44b6af02f196cf1d7caefcf7 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| audited_documents | 70 |
| documentation_locales | 10 |
| source_state | working_tree |
| baseline_revision | 50597595f1085bbe35b948d3826ded2832ad8a85 |
| acceptance_scope | local_windows_only |

| Identifier | Value |
|---|---|
| duration_s | 6 |
| step_counts | 32, 64, 128, 256 |
| energy_errors_j | 1.313327615023411, 0.6450572281738829, 0.31948411040258407, 0.1589624951980113 |
| error_ratios | 2.035986200389321, 2.019058873885909, 2.009808099732074 |

检查比较化学势、Clapeyron 斜率、热量与熵导数，以及包含弹性储能的 Gibbs 关系。独立约束熵最大化不使用饱和求解器。刚性容器、理想气体与广延缩放极限及有限热浴 RK4 细化提供独立参考。热交换保持总能量守恒，并在总熵不减条件下呈现一阶收敛。这些证据不等于实测燃料有效性或 Unity 验收。

纯燃料柔性容器闭合关系已求解液态、蒸气及带弹性储能的两相共存。它是局部本构参考，图级泵与喷嘴输运仍需接入。

- `artifacts/reports/compliant-volume-verify-2026-10-20.log`
- `artifacts/reports/compliant-volume-evidence-2026-10-20.json`
- `artifacts/reports/compliant-volume-baseline-replays-2026-10-20.json`
- `artifacts/reports/compliant-volume-doc-audit-2026-10-20.json`
- `src/Power.Core/CompliantFuelVolume.cs`
- `tests/Power.Tests/CompliantFuelVolumeChecks.cs`

[柔性燃料容积参考模型](COMPLIANT_FUEL_VOLUME.zh-CN.md)


## 2026-10-20: 有限体积油箱相平衡

规定的串行验证在本地 Windows x64/.NET 10.0.12 上通过。Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 440/440 |
| standard_checks_on_dotnet | 336/336 |
| actual_mcp_groups | 52/52 |
| laboratories | 48 |
| agent_examples | 47 |
| unchanged_laboratories | 46 |
| matching_sample_boundaries | 6936 |
| physical_transaction_groups | 9 |
| portable_groups | 2 |
| integrated_groups | 3 |
| new_mcp_scenarios | 2 |
| coupled_convergence_order | 1 |
| entropy_tolerance_j_k | 1e-10 |
| density_roundoff_relative | 1.4210854715202004e-14 |
| asset_version | power.asset.v31 |
| agent_api_version | 0.36.0 |
| liquid_tank_record_bytes | 52 |
| tank_phase_flag_offset | 48 |
| tank_phase_flag_int32 | 0, 1 |
| additional_states_per_equilibrium_tank | 3 |
| v30_fixture_sha256 | c246723026ac3cbdd69b3e0015b29a161d15c85865e94f3054507cd9c7bc2335 |
| verification_log_sha256 | 6196f11e31d3c548f283d29d418511d894c33f8d87acaa006eb3e43f3b497526 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| json_schema_laboratories | 48 |
| audited_documents | 170 |
| documentation_locales | 10 |
| source_state | working_tree |
| baseline_revision | b91662388d1f09d72455531097bd88844c89f138 |
| acceptance_scope | local_windows_only |

| Identifier | equilibrium-tank-supply | equilibrium-tank-fired-cylinder |
|---|---|---|
| duration_s | 0.2 | 0.6 |
| boundaries | 41 | 65 |
| states | 53 | 66 |
| step_ns | 50000 | 50000 |
| fingerprint | 6b0e2b783c7a15f0 | 728ba5f64eee747d |
| final_state_hash | ac64c4b2775b90be | 5091b6a989d113d0 |
| source_sha256 | 2af17736879d3aa414fb9c8b315395ecbc10705ca7824d00757f1bd1f1e53a0c | a326896a2961c136cd8a768761654eae929798f02bbbd65792d3853fe097be5d |
| report_sha256 | a77fea120565de9e1c3cd91201197722bd5fd31c8635b6042abb0faafd2931b3 | bb1e7fa5174d155e910b93098036e1f789f6278efbd1f6076dba3286bb6962d2 |
| max_sampled_energy_j | 6.318146006378811e-11 | 1.5166961020440795e-09 |
| max_sampled_mass_kg | 1.5459798853462949e-18 | 1.6805133673525319e-18 |
| max_sampled_fuel_kg | 1.5458351287390981e-18 | 1.7957098481791167e-18 |
| max_sampled_hydraulic_volume_m3 | 2.2515856273693413e-21 | 1.885971796620903e-21 |
| final_evaporated_mass_kg | 4.117877458589608e-09 | 1.1639868253621372e-08 |
| final_condensed_mass_kg | 3.838295431368862e-09 | 9.507104670266502e-09 |

| Identifier | Normalized errors | Error ratios |
|---|---|---|
| pump | 1.184041877877462e-08, 5.923758976678073e-09, 2.9627648245877937e-09, 1.4816043858445482e-09 | 1.9988015760584663, 1.9994023580667557, 1.9997003605648416 |
| vent_wall | 9.169745130691354e-05, 5.2209148699944306e-05, 2.6098838144434922e-05, 1.304798024250431e-05 | 1.7563483333910663, 2.000439575547807, 2.00022054443468 |

`equilibrium-tank-supply` 演练泵反转、含燃料通气和有限热壁。`equilibrium-tank-fired-cylinder` 将同类供给接入点火发动机。验证涵盖独立熵最大化、化学势及热容导数、联立 ODE 细化、完整账本、回放、回滚与分配检查。资产 v31 保留该标志，并读取 v1-v30。

- `artifacts/reports/tank-phase-verified-2026-10-20.log`
- `artifacts/reports/tank-phase-evidence-2026-10-20.json`
- `artifacts/reports/tank-phase-baseline-replays-2026-10-20.json`
- `artifacts/reports/tank-phase-schema-audit-2026-10-20.json`
- `artifacts/reports/tank-phase-doc-audit-2026-10-20.json`
- `artifacts/reports/equilibrium-tank-supply.json`
- `artifacts/reports/equilibrium-tank-fired-cylinder.json`
- `tests/Power.Tests/Fixtures/equilibrium-injected-cylinder-v30.powerasset`

泵、传热及通气耦合算例验证了一阶收敛。供给端两相均保持在声明温度区间内，总密度与液体密度之间保留 binary64 舍入裕量。常密度/共用气体属性、瞬时平衡和平面界面是研究近似。真实混合物、表面张力、晃动、有限速率动力学、实测标定与实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

[TANK_PHASE_EQUILIBRIUM.zh-CN.md](TANK_PHASE_EQUILIBRIUM.zh-CN.md)

## 2026-10-13: 燃油相平衡与液体供给边界

规定的串行验证在本地 Windows x64/.NET 10.0.12 上通过。Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 426/426 |
| standard_checks_on_dotnet | 325/325 |
| actual_mcp_groups | 50/50 |
| laboratories | 46 |
| agent_examples | 45 |
| json_schema_laboratories | 46 |
| unchanged_laboratories | 44 |
| matching_sample_boundaries | 6810 |
| physical_transaction_groups | 10 |
| portable_groups | 2 |
| integrated_groups | 3 |
| new_mcp_scenarios | 2 |
| coupled_convergence_order | 1 |
| entropy_tolerance_j_k | 1e-10 |
| pressure_roundoff_relative | 1.4210854715202004e-14 |
| reported_margin_clamp | false |
| asset_version | power.asset.v30 |
| agent_api_version | 0.35.0 |
| fuel_film_record_bytes | 100 |
| v29_fixture_sha256 | e7f48291b8c9817af7d2eec61b989854d5200130cd4a0987f42e49c21d36d16d |
| verification_log_sha256 | 211a53a32d601f06d4d406b08661c86ac3e28d94256d42ebbc9041a285eabdec |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| audited_documents | 160 |
| documentation_locales | 10 |
| source_state | working_tree |
| baseline_revision | ca443cbd218bd678a1de6e579ddfe99826659555 |
| acceptance_scope | local_windows_only |

| Identifier | equilibrium-fuel-cell | equilibrium-injected-cylinder |
|---|---|---|
| duration_s | 0.6 | 0.6 |
| boundaries | 61 | 65 |
| states | 12 | 59 |
| step_ns | 1000000 | 50000 |
| fingerprint | f72fab4a491d9c86 | 74c05089a700aca4 |
| final_state_hash | 4bace9fd4482fca9 | 94a0b3f991564b01 |
| source_sha256 | 5c4a0742ea5c315c2b626e27f8d7ebc3f841d668b4ba4bae5da8daee628d5e98 | c32bc066cecd3783464c2c24d8182ee9897fb20d86325623e3faf8e547d58949 |
| report_sha256 | 8dbb4841d14e147fea6f7a36a00c5d80e5fcd168a6a20463b53d136add38f1d1 | 6a6c3f8bf270a096bdc698e05b4d3835102e78c4fe60bde61607ada5188238c3 |
| max_sampled_energy_j | 4.5656634029001e-10 | 1.7261072571272962e-09 |
| max_sampled_mass_kg | 1.2414114874959026e-17 | 2.5478751053409354e-18 |
| max_sampled_fuel_kg | 1.021860547567588e-17 | 2.4445370857759108e-18 |
| final_evaporated_mass_kg | 7.740915788733479e-06 | 2.7999999999999996e-05 |
| final_condensed_mass_kg | 2.322468550648195e-05 | 0 |

| Identifier | Normalized errors | Error ratios |
|---|---|---|
| vent_hot | 3.0010550752308518e-05, 1.4974238709442034e-05, 7.4793589965338466e-06, 3.7377392527560005e-06 | 2.004145341518117, 2.002075139912596, 2.0010381920084406 |
| vent_cold | 4.5548939344257636e-05, 2.2750721204261026e-05, 1.136942354094117e-05, 5.68322752030781e-06 | 2.00208771121184, 2.0010443908907014, 2.0005223264975656 |
| moving_cylinder | 0.00013129782098744158, 6.581502863305389e-05, 3.2949002559945487e-05, 1.6484868202937264e-05 | 1.9949519693971638, 1.9974816692345656, 1.9987422498212424 |

`equilibrium-fuel-cell` 展示冷凝、通气引起的蒸发及再次冷凝。`equilibrium-injected-cylinder` 在通气油箱发动机中加入接收端可逆相变与供给裕量。验证涵盖独立熵最大化、解析饱和及传热极限、联立 ODE 细化、完整回放、回滚和分配检查。资产 v30 保留这些属性，并读取 v1-v29。

压力比较仅允许 binary64 舍入量：`64 * epsilon * max(p, p_sat)`，其中 `epsilon = 2^-52`；报告的裕量不作钳制。这是主体液体的饱和检查，局部压降与泵 NPSH 仍需分解流动模型。独立检查还要求绝热闪蒸和有限壁面换热的总熵不减少。

- `artifacts/reports/phase-equilibrium-verified-2026-10-13.log`
- `artifacts/reports/phase-equilibrium-evidence-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-baseline-replays-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-doc-audit-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-schema-audit-2026-10-13.json`
- `artifacts/reports/equilibrium-fuel-cell.json`
- `artifacts/reports/equilibrium-injected-cylinder.json`
- `tests/Power.Tests/Fixtures/vented-tank-liquid-cylinder-v29.powerasset`

参数仍为 `unverified`。模型未提供实测汽油属性、多组分或有限速率相变动力学、分解液体位移/喷雾及 OEM 标定。实际 Unity Editor/Play/Player/IL2CPP 验收仍待完成。

[FUEL_PHASE_EQUILIBRIUM.zh-CN.md](FUEL_PHASE_EQUILIBRIUM.zh-CN.md)

## 2026-10-08: 油箱几何与有限气相空间

规定的串行验证在本地 Windows x64/.NET 10.0.12 上通过。Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 411/411 |
| standard_checks_on_dotnet | 313/313 |
| actual_mcp_groups | 48/48 |
| laboratories | 44 |
| agent_examples | 43 |
| unchanged_laboratories | 42 |
| matching_sample_boundaries | 6680 |
| physical_transaction_groups | 6 |
| portable_groups | 2 |
| integrated_groups | 3 |
| new_mcp_scenarios | 2 |
| fluid_heat_fractions | 0, 0.5, 1 |
| initial_headspace_pressure_pa | 100000 |
| tank_capacity_m3 | 2e-7 |
| vent_input | 960 |
| vent_close_ns | 200000000 |
| vent_reopen_ns | 400000000 |
| headspace_interval_volume_fraction | 0.25 |
| asset_version | power.asset.v29 |
| agent_api_version | 0.34.0 |
| audited_documents | 140 |
| documentation_locales | 10 |
| v28_fixture_sha256 | 3c871df37c63e671efdbaf34730a70fced19840f0fb9f1b1e5655b31d6cd2a57 |
| verification_log_sha256 | 5e043f1b2638849a1a0ec7d29e59ee98408cf507e92b0fdeba048be5d2980f27 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| native_library_sha256 | ad166e83ed17c6c5a397a6b904dc6e7d1ccf474c8f5a1d4a6a1fd003aee2e944 |
| source_state | working_tree |
| baseline_revision | 90e70cdc6421c3bd60a85839670587c8b237523e |
| acceptance_scope | local_windows_only |

| Identifier | vented-tank-liquid-cylinder | vented-tank-needle-cylinder |
|---|---|---|
| duration_s | 0.6 | 0.6 |
| boundaries | 65 | 65 |
| states | 58 | 67 |
| step_ns | 50000 | 10000 |
| fingerprint | 3e1af7af1d0de7c7 | eed5469fc995ca45 |
| final_state_hash | f34b39e6adfe540d | 189ed72df2d82b75 |
| source_sha256 | 033c2ea4594cec4a3e173e16e9ba806f74ae1ff211e524b520b62c212afaa573 | bb25d8f37bbde15acd2f5788b7d877abf37e1200dfbf25e72a77b1ed27442b57 |
| report_sha256 | 1ededb11489f67f12dbde919c67b61d8fd6b481261c6369026c1e80bc5b3deab | 6e0b0dd64663278e2eb022409706d29e2b621c8bbcb48c6e5948b17eaa5d3904 |
| max_sampled_energy_j | 9.768825748324161e-10 | 1.2995997167308815e-08 |
| max_sampled_mass_kg | 1.951563910473908e-18 | 8.944667923005412e-18 |
| max_sampled_fuel_kg | 1.5754812818929986e-18 | 6.274820073259857e-18 |
| max_sampled_hydraulic_volume_m3 | 1.5617169965001163e-21 | 9.171778631987971e-21 |

示例 `vented-tank-liquid-cylinder` 和 `vented-tank-needle-cylinder` 使用油箱 1513、气相 1520、通气输入 960。资产 v29 保留几何并读取 v1-v28。解析功及导数、独立联立 ODE 细化、完整账本、资产/MCP 回放、回滚和零分配推进检查通过。

- `artifacts/reports/tank-headspace-closure-2026-10-08.log`
- `artifacts/reports/tank-headspace-evidence-2026-10-08.json`
- `artifacts/reports/tank-headspace-doc-audit-2026-10-08.json`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/vented-tank-liquid-cylinder.json`
- `artifacts/reports/vented-tank-needle-cylinder.json`
- `tests/Power.Tests/Fixtures/recirculating-liquid-cylinder-v28.powerasset`

该模型采用刚性混合油箱、不可压缩液体和理想气体。晃动/静液压形状、气液相平衡、空化、实测泵阀图谱、OEM 标定及实际 Unity Editor/Play/Player/IL2CPP 仍待完成。参数仍为 `unverified`。

[TANK_HEADSPACE.zh-CN.md](TANK_HEADSPACE.zh-CN.md)

## 2026-10-08: 完整的实验室与元件发现

规定的串行验证在本地 Windows x64/.NET 10.0.12 上通过。Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 400/400 |
| standard_checks_on_dotnet | 305/305 |
| actual_mcp_groups | 46/46 |
| laboratories | 42 |
| agent_examples | 41 |
| supported_components | 41 |
| unchanged_laboratories | 42 |
| matching_sample_boundaries | 6680 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| audited_documents | 50 |
| documentation_locales | 10 |
| catalog_schema_matches_cli | true |
| asset_version | power.asset.v28 |
| source_state | working_tree |
| baseline_revision | 90e70cdc6421c3bd60a85839670587c8b237523e |
| verification_log_sha256 | 5dbc2ef47f7ba1621f5e3ce09a2290acb770eeab97b090466c3d1c0d7bf20196 |
| catalog_sha256 | a84748a97884ad9bdfea9f6e74ecd7bcc100d26fd4afb284c67aca2264675db4 |
| catalog_schema_sha256 | d38c90471e424519c092e35f372834a32e26bccc6fac51ab56468ec8866be69a |
| acceptance_scope | local_windows_only |

CLI `list-labs`、MCP 示例、Unity 导出和串行验证共用实验室目录。所有源文件均被覆盖，每个声明的示例都通过实际 stdio 验证，声明的元件与完整模型 schema 一致。所有实验室指纹、源哈希和每个采样状态哈希均与基线一致。资产 v28 和先前读取器保持不变。

文档审计覆盖全部十种语言的章节对应、单行语言切换和完整实验室表。目录文件与 CLI 响应符合 `power.laboratory_catalog.v1.schema.json`。

- `artifacts/reports/development-review-baseline-2026-10-08.log`
- `artifacts/reports/development-review-final-2026-10-08.log`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/development-review-evidence-2026-10-08.json`
- `artifacts/reports/development-review-catalog-2026-10-08.json`

油箱几何/顶部气体、更完整的发动机行为、ECU/TCU 协调、实测标定和实际 Unity 验收仍待完成。研究参数仍为 `unverified`。

## 2026-10-05: 可追踪的燃油泄压回流

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。.NET Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 398/398 |
| standard_checks_on_dotnet | 305/305 |
| actual_mcp_groups | 45/45 |
| laboratories | 42 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| physical_transaction_groups | 5 |
| portable_groups | 2 |
| integrated_groups | 3 |
| new_mcp_scenarios | 2 |
| fluid_heat_fractions | 0, 0.5, 1 |
| asset_version | power.asset.v28 |
| v27_fixture_sha256 | ee344fad148d226c223145d610b18f84912060bc722fee980cae6515ceea3d62 |
| verification_log_sha256 | ee5eb035556dd2ba0cd17baa274672ee3663a8572982b72bd23da881ab877e41 |
| prior_ci_scope | preceding_revision_only |
| prior_ci_revision | 85eebeb442b455304c5e88aebd86279c8347aad2 |

| Identifier | recirculating-liquid-cylinder | recirculating-needle-cylinder |
|---|---|---|
| duration_s | 0.6 | 0.6 |
| boundaries | 65 | 65 |
| states | 54 | 63 |
| step_ns | 50000 | 10000 |
| fingerprint | 8c295e86019b787b | 354faf7fae4a338e |
| final_state_hash | d4a612015c1623dc | 8554f5721f716a34 |
| source_sha256 | f7e499c1b155869fad912df7a10ba443f62aa22af585147523d4527f9f8937a4 | 8de240be98f08a3ceb110337228a09a68c25f5f54fbefac159daf517cca0f827 |
| report_sha256 | 4a5e68862dc626a09471d5964f0623652efcf3056f6b2417545713ed00c421aa | d2efe3cb35bfc6bda3e61c2ef668f276784ed0f450909976d1b8dffaee4b5612 |
| max_sampled_energy_j | 1.412331585015636e-09 | 1.4023612493474502e-08 |
| max_sampled_mass_kg | 1.951563910473908e-18 | 5.3600244902252125e-18 |
| max_sampled_fuel_kg | 3.1238575094738597e-18 | 5.834362940687621e-18 |
| max_sampled_hydraulic_volume_m3 | 4.1689902872672595e-21 | 7.239484721064098e-21 |

- `artifacts/reports/liquid-return-final-2026-10-05.log`
- `artifacts/reports/liquid-return-evidence-2026-10-05.json`
- `artifacts/reports/liquid-return-schema-audit-2026-10-05.json`

独立泄压衰减/压力功、机械/压力/热联立细化、热比例、多条路径、外部边界、每边界重放、回滚与分配检查均通过。液体沸腾和未充分解析的输运区间会使整批失败。油箱几何/通气动力学、实测阀/泵、气蚀、喷雾、OEM 标定和实际 Unity Editor/Play/Player/IL2CPP 仍待完成。

[CI 37273231730](https://github.com/Water-Run/Power/actions/runs/37273231730)

[LIQUID_FUEL_RETURN.zh-CN.md](LIQUID_FUEL_RETURN.zh-CN.md)

## 2026-10-05: 有限液体燃油箱

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。.NET Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 388/388 |
| standard_checks_on_dotnet | 298/298 |
| actual_mcp_groups | 43/43 |
| laboratories | 40 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| physical_transaction_groups | 5 |
| portable_groups | 2 |
| integrated_groups | 3 |
| new_mcp_scenarios | 2 |
| asset_version | power.asset.v27 |
| v26_fixture_sha256 | b57fa9c5ff4814e9fe898882fe7146465b68878f61423805f23e5f717bfb995d |
| verification_log_sha256 | 6c7b9ad52c6e4977b2817c6f6bdd9de4eaf6aeeb943efba255a2ad4956a27d70 |

| Identifier | finite-tank-liquid-cylinder | finite-tank-needle-cylinder |
|---|---|---|
| duration_s | 0.6 | 0.6 |
| boundaries | 65 | 65 |
| states | 43 | 52 |
| step_ns | 50000 | 10000 |
| fingerprint | f7ee4872a034c885 | 8be53a56f175aeeb |
| final_state_hash | 9fbab09b0d8fea77 | e77e6d4adaf785eb |
| source_sha256 | 0a67c3eaaac79992b21b647efd6535d0c5c81159808006e5dde40552c3fd5934 | 508a8d163f965b2fc62c965d1984d9abd0e88011685a4099be110470c92baac6 |
| report_sha256 | 038cbafab19f3e587b7e4a156c017e06531fd04cbaca8619240b81b8e14d6936 | ab18f538eae81bcead2a1a929ab97a0b6ef856a9b6058f1a375e2195d0747edc |
| max_sampled_energy_j | 5.5981672630878165e-09 | 1.93150526683894e-08 |
| max_sampled_mass_kg | 1.1926223897340549e-18 | 3.63207727782644e-18 |
| max_sampled_fuel_kg | 1.0486267887008238e-18 | 1.3137481011914198e-18 |
| max_sampled_hydraulic_volume_m3 | 1.2977429835191313e-21 | 1.826414792517085e-21 |

- `artifacts/reports/finite-tank-integrated-2026-10-05.log`
- `artifacts/reports/finite-tank-evidence-2026-10-05.json`
- `artifacts/reports/finite-tank-schema-audit-2026-10-05.json`

油箱质量和热能精确降至零；此后正向泵流量/反力为零，轴仍按真实动力学运行。反向回流按燃轨混合温度恢复液体库存。独立湿态解析交换、耗尽轴/压力能、完整回滚与分配检查均通过。

化学边界能量包含排气带走的未燃燃料。油箱在模型内部传递燃料；集成检查比较化学库存总变化加已释放热量与净化学边界能量。

几何容量、通气/顶部气体/晃动、气蚀、实测泵充液/效率/调压和分解喷雾仍待完成。参数为 `unverified`；实际 Unity Editor/Play/Player/IL2CPP 与 OEM 标定仍未验证。

前一泵供给修订通过了 Windows、Linux 和 macOS CI。该运行不验证本次有限油箱变更。

`144ac3d5d0f15d0eafefe713996f2b08d8ae3ea4` · [CI 37269218379](https://github.com/Water-Run/Power/actions/runs/37269218379)

[LIQUID_FUEL_TANK.zh-CN.md](LIQUID_FUEL_TANK.zh-CN.md)

## 2026-10-05: 泵送液体燃油轨

必需的串行验证已在本地 Windows x64/.NET 10.0.12 通过。.NET Standard 程序集检查运行于 .NET 10；实际 Unity Editor/Play/Player/IL2CPP 仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 378/378 |
| standard_checks_on_dotnet | 291/291 |
| actual_mcp_groups | 41/41 |
| laboratories | 38 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| asset_version | power.asset.v26 |
| v25_fixture_sha256 | df400d7e72a2375c6b6185e7206162f2dd8f74ecd52c1862b0bedca6c03ba6dc |
| verification_log_sha256 | 2a2c3aa19317c8251c970a4b98a169b402d1855838e7fb79831d273593bfdf29 |

| Identifier | pump-fed-liquid-cylinder | pump-fed-needle-cylinder |
|---|---|---|
| duration_s | 0.6 | 0.6 |
| boundaries | 65 | 65 |
| states | 39 | 48 |
| step_ns | 50000 | 10000 |
| fingerprint | 22cbbe4a983098f4 | 782b15c21ad211c2 |
| final_state_hash | 4004b74f7f1d8c22 | e322d7a4bd72088c |
| source_sha256 | 1bc97e3f985567f93fd4ace4006307ab571d2e10850e1bd75a1537ed6f0954bb | 3a801026e05e9e6cb67d298145ac20aea9948ab28e2c4552f8dee0d4f1eb4cce |
| report_sha256 | 9869c20db74d4bb1dd22f5b3a924402001ca29451acee7fcc72b9188f25bf437 | 16ac066d9f9e268b98d874aba37f75efeb6b1fa1034b6b06562899f20f67fbbb |
| max_sampled_energy_j | 4.160256139584817e-09 | 2.0303104975027964e-08 |
| max_sampled_mass_kg | 9.215718466126788e-19 | 2.439454888092385e-18 |
| max_sampled_fuel_kg | 1.0486267887008238e-18 | 2.825701912040346e-18 |
| max_sampled_hydraulic_volume_m3 | 1.523666688322677e-21 | 3.763671787116276e-21 |

- `artifacts/reports/rail-feed-integrated-2026-10-05.log`
- `artifacts/reports/rail-feed-evidence-2026-10-05.json`
- `artifacts/reports/rail-feed-schema-audit-2026-10-05.json`

六组物理/事务检查、两组资产检查、三组集成检查和两组真实 MCP 场景覆盖补给路径。流入燃料的热能/化学能与气体边界能量共同累加；压力储能仅计算一次。压力 KPI 使用纯泵解析上界 920541.8 Pa，而非初始压力。

源是显式外部边界，不是已建模的有限燃料箱。油箱耗尽、泵效率/调压、管路损失、气蚀、压力相关物性和有限体积喷雾仍待完成。参数为 `unverified`；这不构成 OEM 标定或实际 Unity Editor/Play/Player/IL2CPP 验收。

较早的 AT 检查点也在记录的修订上通过 Windows、Linux 和 macOS CI。该运行不验证本次燃料补给变更。

`0d5a98583723b39e5a0b7723d06e988ebea1a425` · [CI 37259428892](https://github.com/Water-Run/Power/actions/runs/37259428892)

[PUMP_FED_FUEL.zh-CN.md](PUMP_FED_FUEL.zh-CN.md)

## 2026-10-05: 液压 AT 反馈与压力控制

所要求的串行验证已在 Windows x64/.NET 10.0.12 上通过。Release 构建没有警告或错误。实际 Unity 与新的 Linux/macOS 验收仍未验证。

`dotnet run --file tools/Build.cs -- verify`

| Identifier | Value |
|---|---|
| managed_checks | 367/367 |
| standard_checks_on_dotnet | 283/283 |
| actual_mcp_groups | 39/39 |
| laboratories | 36 |
| zig_tests | 16/16 |
| native_model_cs_groups | 6 |
| original_baseline_values | 176 |
| original_baseline_maximum_error | 0 |
| asset_version | power.asset.v25 |
| v24_fixture_sha256 | 6d6dc0f3b17ae1dfdcda59fc45ca7db63d260fb954c8c51567f9b00bab783ecc |

| Identifier | controlled-hydraulic-ravigneaux | controlled-fired-hydraulic-ravigneaux |
|---|---|---|
| duration_s | 4.5 | 2.2 |
| boundaries | 451 | 221 |
| states | 99 | 122 |
| confirmed_range | 1 | 4 |
| fault | 0 | 0 |
| lockup_state | 0 | 2 |
| max_sampled_energy_j | 7.059115887386724e-7 | 2.7647047318168916e-7 |
| max_sampled_hydraulic_volume_m3 | 1.7499700690273845e-18 | 2.7681036716270535e-18 |
| fingerprint | ceb522c56530be00 | 9fa63e406ccae528 |
| final_state_hash | 7ff1919e1f504740 | 958185fe86764b63 |
| source_sha256 | 9cac20ed7a79a2b9dd30f630adf5c6b3ce1f5dbbe4fa837eba3f0465cf67855b | cd4bd02357168532793462903670f9ec59e0c47edcd24986adc71c27bb4e88af |

- `artifacts/reports/at-control-final-2026-10-05.log`
- `artifacts/reports/at-control-evidence-2026-10-05.json`
- `artifacts/reports/at-control-schema-audit-2026-10-05.json`
- `artifacts/reports/at-controller-probe-2026-10-05.log`

8 组物理/事务检查覆盖所有前进挡与倒挡、真实压力/接触/锁定反馈、阀通道归属、采样时钟及 PI 边界。故障检查包括供压丢失、排油堵塞、接合/释放超时、移动方向互锁和已确认锁定丢失。2 组资产检查保留类型化支路并拒绝重签名降级。3 组组合检查与 2 个实际 MCP 场景逐项匹配所有标量和状态哈希。

倒挡启动与故障恢复在 500 ms 时仍为 Applying，并在 800 ms 前于既定超时内完成确认。测试依据实际锁定而非固定延时。安全泄压命令不能消除物理堵塞。燃烧机/行星轮/执行器/控制组合保留 122 个状态，未改变 128 状态上限。

参数仍为 `unverified`。协调 ECU 扭矩融合、详细传感器/阀行为、完整车辆故障、OEM 标定和实际 Editor/Play/Player/IL2CPP 验收仍待完成。

[AT_CONTROL.zh-CN.md](AT_CONTROL.zh-CN.md)


## 2026-10-02:共享 AT 液压供油与动态活塞驱动

要求的串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64/.NET 10.0.12 上本地通过:**354/354** 项托管检查,**273/273** 项在 .NET 10 上托管运行的 Standard 程序集检查,**37/37** 组真实 MCP,**16/16** 项 Zig 测试以及六项原生模型 C# 检查。Release 构建报告零警告/错误。全部 **34** 个实验室通过,全部 **176** 个原始基线值精确匹配。C/C++/Lua 审计仍为空。实际 Unity 与新的 Linux/macOS 验收仍未验证。

证据文件:

- `artifacts/reports/at-actuation-closed-2026-10-02.log`:完整串行运行。
- `artifacts/reports/at-actuation-evidence-2026-10-02.json`:日志/报告/源摘要,压力/行程/接触状态,泵功以及完整存量/能量界限。
- `artifacts/reports/at-actuation-schema-audit-2026-10-02.json`:全部 34 份文档通过 jsonschema 4.25.1 校验。
- `artifacts/reports/at-finer-10000.json` 与 `at-finer-5000.json`:更细的耦合点火参考,并明确保留编写文档。

六个物理/事务组检查不可变普通图降级、真实压力/行程/接触容量、泵—压力—运动的独立联立 RK4 细化、完整扫掠存量、泵功与导向热、六条共供油支路、显式的单位/行程/参考/通道错误、取消、迟到回滚、独立分支以及无分配步进。单执行器热检查从源功、轴动能变化与泵功独立导出轴阻力热。前/后面积保持显式;示例使用 0.001/0 m2,因此存量中保留前侧扫掠体积。

三个集成组与两个新的真实 MCP 场景,在 **201** 个五支路扭矩列车边界与 **87** 个六支路点火边界上保留每一个标量与状态哈希。辅助程序与 JSON 指纹一致。先前的接合通道不存在;只有真实的充油/排油输入驱动压力与运动。尽管有施加指令,初始为零的衬片容量仍保持为零。四条前进升/降挡路径均确认物理锁止。点火锁止同样使用真实活塞运动。压力能量与活塞/回位/衬片/止挡能量都留在完整事务与全局能量账本中。

较粗的 40/20/10-us 终态比较是非单调的:相对 10 us 的归一化误差在 40 us 为 `1.74505e-5`,在 20 us 为 `2.19913e-5`。该未通过的判据不视为收敛通过结果。更细的 **20/10/5-us** 比较进入误差下降区间:相对 5 us,八个发动机/车辆/压力/行程/功/热输出上的归一化最大值从 20 us 的 **2.01463e-5** 降到 10 us 的 **6.51409e-6**。所有参考运行满足物理 KPI,并在自身运行时上精确回放。不从预设的混合交接推断全局收敛阶或 OEM 精度。

| 最终量 | 五支路列车(2 s) | 点火六支路列车(0.8 s) |
|---|---:|---:|
| 发动机/源转速 | 102.2242615437 rad/s | 36.2608726849 rad/s |
| 车辆转速 | 8.5186884620 rad/s | 13.5978272568 rad/s |
| 管路压力 | 1.1963842937 MPa | 1.0666023745 MPa |
| 泵功 | 117.4226709117 J | 37.6491650676 J |
| 报告状态数 | 83 | 106 |
| 最大采样能量残差 | `1.64680e-7 J` | `1.29307e-8 J` |
| 最大扫掠存量残差 | `1.18076e-18 m3` | `2.94767e-19 m3` |
| 最大齿轮相位残差 | `5.68434e-14 rad` | `1.42109e-14 rad` |
| 指纹 | `f61d582874bd086b` | `4e83efb34de63922` |
| 最终哈希 | `9307fb49117dad0a` | `70e00a107ef1ca6d` |

源 SHA-256 为
`119008206e0d1a5372ec399665d30669ac41bbf2f0fbc0c27c56bf3bc90c8f02`
(扭矩列车)与
`9659b282454202857b16ee2dbc0226f30b79549fedab88b4c79f92c6c6e66801`
(点火)。稠密点火装置在 106 个状态下放入现有 128 状态上限,无需移除发动机、变矩器、压力或执行器状态。现有 v24 记录足够;不引入新资产格式。真实的 37 场景 MCP 套件仍以 300 s 为界,包括这些更大的耦合装置。

参数与图谱仍为 `unverified`。阀门时序是预设的;完整 AT 反馈、ECU 扭矩协调、实测阀体行为、密封/气蚀/掺气/温度模型以及 OEM 标定仍未完成。已准备的 Studio 导入/回放不能确立真实的 Editor/Play/Player/IL2CPP 验收。完整目标仍未完成。参见
[AT_HYDRAULIC_ACTUATION.zh-CN.md](AT_HYDRAULIC_ACTUATION.zh-CN.md)。

## 2026-10-02:行星绝对自转、轨道惯量与四条物理啮合

要求的串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64/.NET 10.0.12 上本地通过:**345/345** 项托管检查,**267/267** 项在 .NET 10 上托管运行的 Standard 程序集检查,**35/35** 组真实 MCP,**16/16** 项 Zig 测试以及六项原生模型 C# 检查。Release 构建报告零警告/错误。全部 **32** 个实验室通过,全部 **176** 个历史基线值精确匹配。C/C++ 与 Lua 审计仍为空。实际 Unity 与新的 Linux/macOS 验收仍未验证。

证据文件:

- `artifacts/reports/resolved-planets-endpoint-2026-10-02.log`:完整串行运行。
- `artifacts/reports/resolved-planets-evidence-2026-10-02.json`:日志/报告/源摘要,几何,自转/轨道能量,残差与数值诊断。
- `artifacts/reports/resolved-planets-schema-audit-2026-10-02.json`:32 份有效文档,以及八个畸形行星架啮合案例被 jsonschema 4.25.1 拒绝。
- `artifacts/reports/resolved-planet-failure-2026-10-02.json` 与
  `resolved-planet-refinement-failure-2026-10-02.json`:保留的修复前轨迹。

八个物理/事务组检查带符号的行星架相对速比、独立加速度空间质量矩阵、刚性分度几何、逐行星质量/自转聚合与轨道惯量、全部四条前进/倒挡反映惯量、角动量、啮合反作用功率之和为零、行星架捕获冲量/热、20-second 带载超速、单位/打包/参考错误、取消、迟到回滚、分支以及无分配步进/回读。两个可移植组保留完整的带符号速比、行星架与自转存储,拒绝畸形记录和重新签封摘要的 v23 降级,并回放真实的 v23 约化图。其 SHA-256 为
`f2bd390e8ecf013e5843ed3352ccf2a2828133b541fc61d7927995f8ac1dc2e2`;
指纹 `63d28eb32bc4cfb2`,逐边界升级回放保持完好。

最初的扭矩列车运行在 **1.4033 s** 后停止。大太阳轮/外行星转速残差为 `1.2406076e-11 rad/s`,接近未改动的界限 `1.2406654e-11 rad/s`;相位误差为零,能量残差为 `5.26143e-10 J`。仅做相对 Schur 细化把停止推迟到 **1.4494 s**。自由中点求解现在用 `v_next=2 v_mid-v_old` 强制 `G v_next=0`,而不是反复反映先前的舍入。在精确相容的旧状态上,这就是普通的零中点约束。所有更改都使用真实的力响应乘子,并累积进平均反作用。三次有界相对细化改善小的力响应;暂存为仿真所有或构造函数局部,已编译因子保持不可变。既有图保留其先前的投影/回放行为。没有为了通过该案例而减小或增大惯量或速度/相位容差。

三个集成组与两个新的真实 MCP 场景,在 **201** 个扭矩列车边界与 **87** 个点火/变矩器边界上匹配每一个标量与状态哈希。辅助程序与扁平 JSON 指纹一致。内/外行星绝对自转、轨道行星架存储、全部啮合反作用以及完整摩擦/变矩器热账本保持可观测。智能体修订、取消、无效速比修复与独立空挡分支仍被覆盖。

| 最终量 | 扭矩列车(2 s) | 点火列车(0.8 s) |
|---|---:|---:|
| 发动机/源转速 | 117.3118882900 rad/s | 40.9899766814 rad/s |
| 车辆转速 | 9.7759906908 rad/s | 15.3712412555 rad/s |
| 内行星绝对转速 | -469.2475531599 rad/s | -204.9498834069 rad/s |
| 外行星绝对转速 | 156.4158510533 rad/s | 122.9699300441 rad/s |
| 行星自转能量 | 23.3037873338 J | 12.2863030022 J |
| 行星轨道能量 | 行星架固定时接近零 | 15.4891426738 J |
| 报告状态数 | 27 | 41 |
| 最大采样能量残差 | `4.01224e-9 J` | `3.00179e-9 J` |
| 最大齿轮相位残差 | `1.13687e-13 rad` | `2.84217e-14 rad` |
| 最大齿轮转速残差 | `3.97904e-13 rad/s` | `2.27374e-13 rad/s` |
| 指纹 | `d3010be4b33fdbaf` | `faf9384667ece88d` |
| 最终哈希 | `8e1da00bda34941b` | `e606196f7b345c99` |

点火列车燃烧 **38.0629762199 mg**,释放 **1674.7709536768 J**。相对 12.5-us 终态参考,发动机/车辆/行星转速以及功/热输出上的归一化最大误差从 50 us 的 `1.13450e-6` 降到 25 us 的 `1.04173e-6`。这是通过预设混合交接的有界细化;不声称全局收敛阶。

所声明的三对同步啮合使用齿圈半径 **0.1 m**、每个内/外行星质量 **0.3/1 kg**、自转惯量 **0.000015/0.0005 kg m2**。行星架结构 **0.03 kg m2** 接受显式轨道惯量 **0.0184375 kg m2**。源 SHA-256 为
`c45d90282097303da44c9405eb6945637b578db84617f0b749efc58ed879f0a5`
(扭矩)与
`e71d9ea4755826b1dcd916fd0157827b2e845dd48506e32f6291674d56f315f3`
(点火)。几何、质量与图谱仍为 `unverified`。刚性同步啮合不能确立制造载荷分配、轮齿柔度、润滑/损耗、完整 AT 液压/控制、OEM 身份或标定车辆行为。已准备的 Studio 案例包含全部三个行星架啮合端口;它们不能确立真实的 Editor/Play/Player/IL2CPP 结果。参见 [RESOLVED_PLANETS.zh-CN.md](RESOLVED_PLANETS.zh-CN.md)。

## 2026-10-02:Ravigneaux 复合路径与点火变矩器组合

要求的串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 .NET 10.0.12 本地通过:**332/332** 项托管检查,**257/257** 项在 .NET 10 上托管运行的 Standard 程序集检查,**33/33** 组真实 MCP,**16/16** 项 Zig 测试以及六项原生模型 C# 检查。Release 构建报告零警告/错误。全部 **176** 个原始基线值精确匹配;C/C++ 与 Lua 源清单仍为空。全部 **30** 个实验室通过。实际 Unity 与新的 Linux/macOS 验收仍未验证。

证据文件:

- `artifacts/reports/ravigneaux-confirmed-2026-10-02.log`:完整串行运行。
- `artifacts/reports/ravigneaux-evidence-2026-10-02.json`:日志/源/报告摘要,状态界限,数值账本与已声明的局限。
- `artifacts/reports/ravigneaux-schema-audit-2026-10-02.json`:全部 30 份文档通过 jsonschema 4.25.1;八个畸形拓扑案例被拒绝。
- `artifacts/reports/ravigneaux-phase-failure-2026-10-02.json`:坐标补偿之前的隔离诊断。

六个物理/事务组检查独立约化的 2x2 自由质量矩阵、全部四条前进与倒挡反映惯量、构件反作用与齿轮反作用功率之和为零、行星架制动捕获冲量/热、长时带载超速、畸形单位/几何/端口、取消、迟到回滚、独立分支以及无分配步进/回读。两个可移植组检查完整行星架记录、带类型计数、重复引用以及伪造 v22 降级拒绝。真实 v22 受控 DCT 夹具的 SHA-256 为
`db90df5fa9ca90067341abdcaf8c3a4a38316794a4b3c8ecc7c89a852375c24e`;
指纹 `72122eae163df98e`,精确的升级回放保持完好。

长时带载超速最初在最后提交的 **2.9668 s** 边界之后停止。双行星轮相位残差为 `-8.27754e-10 rad`,接近界限 `8.27906e-10 rad`,而转速残差为 `-1.77991e-12 rad/s`,对照界限 `5.21235e-11 rad/s`。复合模型现在使用事务性补偿坐标累积。同一 **20-second** 解析载荷检查得以通过,且没有提高相位/转速容差,也没有投影位置。修正状态随每个区间复制、哈希并回滚;先前不含复合机构的模型保留其既有积分/哈希行为。

三个集成组与两个真实 MCP 场景,在 **201** 个扭矩列车边界与 **87** 个点火/变矩器边界上保留每一个输出与状态哈希。五个摩擦元件以物理方式执行预设的前进升/降挡交接;接受指令并不视为已完成锁止。热存储与全部导向的离合器/变矩器热之和匹配。修订检查、取消、有界输入拒绝与独立空挡分支仍被覆盖。

| 最终量 | 扭矩列车(2 s) | 点火变矩器列车(0.8 s) |
|---|---:|---:|
| 输入/发动机转速 | 119.6764605858 rad/s | 42.4589002302 rad/s |
| 车辆转速 | 9.9730383821 rad/s | 15.9220875863 rad/s |
| 报告状态数 | 21 | 35 |
| 五个挡域元件中的摩擦热 | 546.0473656082 J | 117.6775595348 J |
| 最大采样能量残差 | `1.87947e-9 J` | `1.96445e-9 J` |
| 最大齿轮相位残差 | `3.19744e-14 rad` | `1.06581e-14 rad` |
| 最大热账本差值 | `1.52568e-10 J` | `2.41471e-9 J` |
| 指纹 | `63d28eb32bc4cfb2` | `7c207499d9050fc6` |
| 最终哈希 | `4eb3c05eeef034c6` | `0cbed5442969c06f` |

点火列车燃烧 **37.7116554560 mg**,释放 **1659.3128400630 J**,在变矩器中耗散 **66.4214778376 J**,在锁止中耗散 **125.9622150447 J**。相对 12.5-us 终态参考,发动机/车辆转速与三项功/热输出上的归一化最大误差从 50 us 的 `9.92882e-7` 降到 25 us 的 `7.19762e-7`。这是通过预设混合事件的有界细化,不是所声称的全局收敛阶。

源 SHA-256 为
`8063388dbd341fd16b05ab971f6c2cc23d87ebfee3681da9d1ffcf95fffa52a0`
(扭矩列车)与
`55587bff2a2e5f33c6e876ed0d539615cfee1daf938d72dc4946c39a36a74d44`
(点火列车)。研究参数/图谱仍为 `unverified`。行星内部自转、详细齿轮损耗、AT 液压/控制、ECU 协调、精确 OEM 拓扑以及实测样本仍未完成。Unity 导入/回放测试已按单独资源案例准备,包括已修复的更早参数计数错误;不从托管运行推断 Editor/Play 或 IL2CPP 结果。参见 [RAVIGNEAUX_TRANSMISSION.zh-CN.md](RAVIGNEAUX_TRANSMISSION.zh-CN.md)。

## 2026-10-01:采样 DCT 同步、分阶段交接与组合点火控制

要求的串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**321/321** 项托管检查,**249/249** 项在 .NET 10 上托管运行的 Standard 程序集检查,**31/31** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。Release 构建报告零警告/错误。全部 **176** 个历史基线值精确匹配,C/C++/Lua 审计为空。实际 Unity 与新的 Linux/macOS 验收未验证。

证据文件:

- `artifacts/reports/tcu-final-2026-10-01.log` — 完整串行运行。
- `artifacts/reports/tcu-evidence-2026-10-01.json` — 范围,日志/源摘要,实际挡位/故障/阶段,状态界限,相位与能量残差。
- `artifacts/reports/tcu-schema-audit-2026-10-01.json` — 全部 **28** 个实验室通过 jsonschema 4.25.1;**10** 个畸形控制器案例被拒绝。
- `artifacts/reports/controlled-dual-clutch.json` 与
  `artifacts/reports/controlled-fired-dual-clutch.json` — 完整报告。

八个物理/控制组验证全部七条已确认路径、空载预选挡、分阶段互斥驱动交接、带符号倒挡、运动方向阻挡、同步超时、持续的已确认锁止丢失、空挡/新目标恢复、对静态/立即/定时输入的完整检查、十条通道的所有权、整数采样、不可变路线、取消/迟到回滚、分支与零分配。一次 20-second 受控运行验证严格的齿轮相位保持与能量。控制器结果保持为可观测故障;它们不会被静默当成成功换挡或数值失败。

长时带载同步首先在 3.7688 s 暴露累积的坐标舍入。齿轮转速残差在其界限内,而归一化相位误差 `-3.2883917811e-10` 略微超过既有界限 `3.2882809435e-10`。新的受控模型现在用事务性补偿修正累积中点速度坐标。严格容差没有提高,也没有把状态位置投影到选定速比上。先前模型保留其既有积分/哈希行为;新补偿随每个真实区间与推测区间复制/哈希/回滚。

显式报告状态上限为 **128**。节点/组件上限仍为 **32/64**;串行构建/测试行为不变。一个 32 转子/64 RL 状态模型以恰好 128 个报告状态编译并步进。更高的跟踪气体、油膜、喷射与控制器模型会拒绝容量。完整的点火/DCT/控制器组合现在以 70 个状态放入,而不是为了适应先前上限而省略发动机/控制状态。这不能确立稀疏/Burst 或 Unity 性能。

两个可移植组验证 v22 路线、周期、斜坡、容差、所有权与故障/回放历史、有界带类型计数、错误引用/单位、缺失记录以及伪造 v21 降级。真实 v21 图夹具的 SHA-256 为
`706618f7d32a5ef4b8a18ca801d2c3ba0b293eac03b584d88d584e9290a38437`;
指纹 `7466a75b99fbfd78`,同一运行时的升级回放保持完好。更早的夹具与物理指纹仍作为回归证据保留。

三个集成组与两个真实 MCP 场景检查采样状态、整数请求、可操作的自有通道指导、修订、已取消/失败批量以及独立挡位指令分支。全部 **421** 个受控列车边界与 **83** 个受控点火报告/可移植/MCP 边界精确匹配。

| 最终量 | 受控列车(4.2 s) | 受控点火列车(0.8 s) |
|---|---:|---:|
| 请求挡 / 已确认挡 | 1 / 1 | 3 / 3 |
| 换挡阶段 / 故障 | Driving / None | Driving / None |
| 发动机转速 | 197.0169047878 rad/s | 51.7225290420 rad/s |
| 车辆转子转速 | 12.6455009492 rad/s | 7.6456066581 rad/s |
| 报告状态数 | 64 | 70 |
| 最大采样能量残差 | `1.18562e-8 J` | `1.19940e-9 J` |
| 最大报告齿轮相位误差 | `7.16227e-14 rad` | `7.10543e-15 rad` |
| 指纹 | `72122eae163df98e` | `1d2b1a0c1eabf259` |
| 最终哈希 | `ef2843acbb273e6d` | `b50dea693d6af82a` |

最终的带载降挡以及随后的空载预选挡,在 4.2 s 通过物理确认被观测到。在 4.0 s,先前确认被真实的选挡/驱动滑差暂时扰乱,因此实际挡位正确报告为零,而不是假定已经完成。点火组合燃烧 **37.2949777641 mg**,释放 **1640.9790216183 J**。

源 SHA-256 为
`f15629d3fc8d8915f5884f77603458053c83e7835cf34d434fa607d85442bc87`
(受控)与
`c3a6d491fd614d526a99831d7dfdc4285bca3c10a57ac811959023cfb9e40d5b`
(受控点火)。全部参数仍为 `unverified`。该控制器有意使用扭矩中断式交接;完整 ECU 扭矩混合、传感器/执行器、接合套/锁环机构、全面故障、AT、实测目标动力总成以及实际 Unity 仍未完成。参见 [DCT_CONTROL.zh-CN.md](DCT_CONTROL.zh-CN.md)。

## 2026-10-01:七前进挡/倒挡双离合动力路径

要求的串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**308/308** 项托管检查,**239/239** 项在 .NET 10 上托管运行的 Standard 程序集检查,**29/29** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。Release 构建零警告/错误。全部 **176** 个历史基线值精确匹配;C/C++/Lua 审计为空。实际 Unity 与新的 Linux/macOS 验收仍未验证。

证据文件:

- `artifacts/reports/dct-final-2026-10-01.log` — 完整串行验证。
- `artifacts/reports/dct-evidence-2026-10-01.json` — 范围,摘要,图/回放,最终量与测得的细化。
- `artifacts/reports/dct-schema-audit-2026-10-01.json` — 全部 **26** 个实验室通过既有 jsonschema 4.25.1 结构契约。
- `artifacts/reports/dual-clutch-transmission.json` 与
  `artifacts/reports/fired-dual-clutch.json` — 完整实验报告。

六个物理组验证一张含十四个内部转子、十二个永久齿轮与十个摩擦离合器的普通图、调用方所有的稳定绑定、七条前进路径与带符号倒挡路径、三个最终传动分支以及不可变参数。独立的反映惯量/恒定扭矩参考覆盖每条选定路径,包括有无非作用路径预选挡。独立的两坐标捕获投影检查同步冲量、最终转速与热。完整分支、取消、迟到回滚、容量/单位/ID/选择契约以及成功步进/回读的零托管分配均通过。

完整扭矩场景在旧离合器释放后立即暴露六挡到七挡交接失败。相关的齿轮反映锁止耗尽了标量投影预算。归一化的、预分配的线性 Schur 回退现在在该预算耗尽后求解独立锁止,使用相同的静态上限、有界作用集释放、残差与无源热检查。奇异/非线性案例保留其既有上限。直接的六/七挡独立加速度以及原先失败的交接作为回归证据;更早的物理与真实资产轨迹仍得到验证。没有提高迭代上限,也没有接受失败残差。

三个集成组验证程序集/JSON 指纹同一性、起步、预选挡、全部前进升/降挡交接、热导向、结构化诊断、修订/取消以及独立选挡分支。两个实验室都通过可移植资产与真实 MCP 子服务器回放。全部 **281** 个扭矩实验室边界与 **83** 个点火实验室报告/可移植/MCP 边界精确一致。

扭矩场景在交接后到达每个所声明的有效速比:

| 前进挡 | 已验证的发动机/车辆转速比 |
|---|---:|
| 1 | 15.58 |
| 2 | 9.43 |
| 3 | 6.765 |
| 4 | 5.166 |
| 5 | 3.774 |
| 6 | 3.182 |
| 7 | 2.664 |

这些是所声明的研究减速比,不是 OEM 测量值。倒挡符号与预选的反映惯量有独立的恒定载荷证据;道路场景并不声称行驶中的车辆倒挡接合。

| 最终量 | 扭矩 DCT(2.8 s) | 点火 DCT(0.8 s) |
|---|---:|---:|
| 发动机转速 | 161.3549080416 rad/s | 53.8218438613 rad/s |
| 车辆转子转速 | 10.3565409526 rad/s | 7.9559266609 rad/s |
| 离合器/同步热总量 | 870.3601867183 J | 224.4917038405 J |
| 热节点 | 300.8703601867 K | 351.7212768995 K |
| 最大采样能量残差 | `5.22732e-9 J` | `1.23919e-9 J` |
| 报告状态数 | 55 | 61 |
| 模型指纹 | `7466a75b99fbfd78` | `b7216a2ed8c88dc3` |
| 最终哈希 | `c8932376afe516c6` | `35b434aca827c3a6` |

点火示例燃烧 **39.1255750233 mg**,释放 **1721.5253010267 J**。其完整的七前进挡/倒挡图在当前有界状态预算内驱动 1 到 2 到 3 的定时交接。相对 12.5-microsecond 参考,发动机/车辆转速、源功与所选离合器热的最大缩放终态差在 50 microseconds 为 **4.9008455434e-6**,在 25 microseconds 为 **4.3731765238e-6**。误差略有下降;仅此不能确立均匀的混合事件阶或完整的渐近收敛。独立的齿轮/离合器参考与守恒仍是分开的证据。

源 SHA-256 为
`f5db9f0a9f3a0585eff261d71285e4a390c099ec1a3bec27d1b9194beb311294`
(扭矩)与
`0dfc3ed92930b649c8312043625789a4a4394811fed9e0c88a615a18a6b07473`
(点火)。既有组件种类、单位、资产格式与先前读取器予以保留。全部参数仍为 `unverified`;这一研究列车布置不是标定的 DQ200。摩擦选挡器不能完成接合套/锁环驱动,预设时序也不实现完整 TCU/ECU 扭矩协调。完整 AT、实测损耗/驱动、完整目标动力总成以及实际 Unity 仍未完成。参见 [DUAL_CLUTCH_TRANSMISSION.zh-CN.md](DUAL_CLUTCH_TRANSMISSION.zh-CN.md)。

## 2026-10-01:有界闭合回放与物理节拍截止补偿

串行 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**299/299** 项托管检查,**233/233** 项在 .NET 10 上托管运行的 Standard 程序集检查,**27/27** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。Release 构建零警告/错误。全部 **176** 个历史数值精确匹配;C/C++/Lua 源码审计仍为空。实际 Unity 与新的 Linux/macOS CI 未验证。

证据文件:

- `artifacts/reports/closure-final-2026-10-01.log` — 完整串行验证。
- `artifacts/reports/closure-evidence-2026-10-01.json` — 机器可读范围,源/日志摘要,回放指纹,跟踪与时域证据。
- `artifacts/reports/closure-schema-audit-2026-10-01.json` — 全部 **24** 份实验室文档通过 jsonschema 4.25.1;**6** 个畸形时域案例被拒绝。
- `artifacts/reports/closure-compensated-cylinder.json` — 点火实验。

五个 Core 组验证精确的独立手动零电压回放、未改动的已提交值/哈希/时间、改善后的实际供给、截止记忆、时域细化、对齐/预算/不可变性、读取与批量取消、迟到失败、独立分支、预测与主动预测步进的零托管分配,以及完整的推测离合器历史。每个候选都使用分开的预分配状态与正常装置方程;预测燃油不会加入真实账本。禁用的预测保留先前指纹与哈希。取消或无效预测会拒绝完整的真实批量。

在 1 ms,隔离基准在立即撤去电压时预测大约 **2.9894117019 mg** 的额外燃油,其分开的手动闭合回放在所声明的比较容差 `1e-15 kg` 内一致。保持输入的预测不同于实际的未来事件或实测装置行为。

有限时域跟踪保留迟到的阀座回弹:

| 预测时域 | 8-mg 请求的实际供给燃油 |
|---|---:|
| 8 ms | 8.2537740284 mg |
| 12 ms | 8.0606880453 mg |
| 20 ms | 8.0101785078 mg |
| 30 ms | 8.0101785078 mg |

先前的通/断反馈供给 **9.8939438959 mg**。以 20-ms 预测和物理节拍截止,相对误差从 **23.6743%** 降到 **0.12723%**,在这一合成基准中大约小 **186** 倍。20/30-ms 决策一致,而 8 ms 截断了一段有实质影响的尾部。这是有界的基于模型的跟踪证据,不是标定的喷油器精度。电气/接触时间步长与控制器/时域细化仍是分开的验收控制。

两个可移植组验证 v21 时域/截止回放、精确重新编码、畸形驱动器时域以及伪造 v20 降级拒绝。真实 v20 夹具 SHA-256
`4d87e996d92a50508cfcffac610551b84220f2b3055f5b104c8ec7ec64ca9a2e`
保留指纹 `3fa813ff44b95a79` 与同一运行时的升级回放。更早的夹具以及理想/通断模型轨迹仍作为回归证据。

三个集成组加上一个真实 MCP 子服务器,验证模型时域、预测可观测量、自有电压、可操作错误、修订、取消、独立分支以及完整的源/相位/能量账本。全部 **65** 个点火报告/可移植/MCP 边界匹配。在 0.6-s 边界:

| 量 | 值 |
|---|---:|
| 已供给并蒸发的液体 | 28.0021908833 mg |
| 油轨压力 | 725.327490978 kPa |
| 剩余液体油膜 | 0 mg |
| 已燃蒸气 | 27.9775490263 mg |
| 反应热 | 1231.0121571575 J |
| 最近请求 / 已供给循环剂量 | 12 mg / 12.0346025230 mg |
| 上次选定的闭合预测 | 2.7431038678 mg |
| 预测长度 | 2000 physical ticks |
| 截止锁存 / 待处理截止节拍 | 1 / 0 |
| 最大采样绝对能量残差 | `1.51078e-8 J` |
| 最大采样绝对质量残差 | `4.06576e-18 kg` |
| 最大采样绝对燃油残差 | `8.97855e-20 kg` |

指纹为 `ddefea6d870e7e75`;最终哈希为 `b8edcd36b58805b6`;模型源 SHA-256 为 `106bde4e86ccb10cd214d1372cff300c09f277c88ee8811d2d9a144d72ca8326`。实时的下一循环指令仍为 4 mg;预测与测得供给与该指令分开报告。

预测保持其他执行器指令,忽略未来的外部输入事件,遵守有限整数时域,并要求单调的局部截止括号。这些假设以及未核实的物理参数限制了这份证据。完整 ECU/TCU、油轨再充、磁/电子/流体细化、实际 Unity 以及标定动力总成验收仍未完成。参见
[CLOSURE_PREDICTION.zh-CN.md](CLOSURE_PREDICTION.zh-CN.md)。

## 2026-10-01:电磁针阀与采样供给反馈

要求的串行命令 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**289/289** 项托管检查,**226/226** 项 .NET 10 上的 Standard 程序集检查,**26/26** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。Release 编译零警告/错误。全部 **176** 个历史数值精确匹配;源码审计发现零个 C/C++/Lua 文件。不声称有新的 Linux/macOS CI 或实际 Unity Editor/Play/Player/IL2CPP 验收。

证据文件:

- `artifacts/reports/needle-final-2026-10-01.log` — 完整串行运行。
- `artifacts/reports/needle-evidence-2026-10-01.json` — 机器可读范围,源/日志摘要,实验室指纹,最终量与细化。
- `artifacts/reports/needle-schema-audit-2026-10-01.json` — 全部 **23** 个实验室通过 jsonschema 4.25.1;**16** 个畸形磁/止挡/针阀/驱动器案例被拒绝。
- `artifacts/reports/needle-actuated-cylinder.json` — 完整实验/回放。

九个物理组验证磁离散能量恒等式、带符号的供电功与非负铜热、解析力雅可比、静止解析 RL 电流、联立的磁/弹簧动力学、守恒的行程止挡铰、配额/窗口之外的实际针阀供给、自有电压、延迟离座与闭合、剂量超调、完整事务以及不可变/量纲契约。主动步进与快照分配 **零托管字节**。推测离合器捕获测试通过精确批量和随后一次失败批量,保留磁通、源/相位、平均力、补偿热/功以及采样/保持的控制历史。

一个独立的五状态 ODE 积分针阀位置/速度、磁通、铜热与电功。**20,000/40,000** 步的 RK4 参考在 `1e-10` 缩放容差内一致。在 5 ms 上,平滑物理细化为:

| 节拍 | 最大缩放误差 | 前一误差 / 当前误差 |
|---|---:|---:|
| 25 microseconds | `8.4976116406e-4` | — |
| 12.5 microseconds | `2.1110507406e-4` | 4.02530 |
| 6.25 microseconds | `5.2689855150e-5` | 4.00656 |
| 3.125 microseconds | `1.3167017353e-5` | 4.00165 |

这是二阶平滑电磁/机械细化。接触、窗口/驱动器切换以及既有显式壁面耦合保持分开的精度界限;精确回放并不证明均匀的阶或标定控制。

隔离的 8-mg 请求在被动电气/机械闭合与阀座回弹之后供给 **9.8939438959 mg**,超出 **1.8939438959 mg**。20 ms 时的零开度之后,在安定前还有大约 **0.0001200614 mg** 的额外回弹供给。模型保留该流动,而不是在目标处裁剪质量,或把零电压指令等同于阀门关闭。这些是研究动力学,不是被接受的剂量跟踪或实测喷油器行为。

两个可移植组检查完整的 v20 磁、止挡、针阀与驱动器记录、同一运行时的逐边界回放、精确重新编码、有界带类型计数、错误单位/引用、缺失/重复表以及伪造 v19 降级拒绝。真实 v19 夹具 SHA-256 为
`4ff5f6180006d53be5ffb6ef0663cc6de4af45f35f39dc4d52fd7e00e8cdd8c5`;
指纹 `4f74c6da6d89ab08`,同一运行时的升级回放保持完好。遗留的理想配额路径、更早夹具以及既有物理指纹仍作为回归证据。

三个集成组加上一个真实 MCP 子服务器,验证严格量纲/引用、自有电压指令指导、修订、取消、独立分支以及磁/源/相位/热账本。全部 **65** 个报告/可移植/MCP 边界一致。0.6-s 点火实验室结束时为:

| 量 | 值 |
|---|---:|
| 已供给液体 | 40.3903592511 mg |
| 油轨压力 | 692.292375330 kPa |
| 已蒸发燃油 | 34.5106221450 mg |
| 剩余液体油膜 | 5.8797371061 mg |
| 已燃蒸气 | 31.2333851260 mg |
| 反应热 | 1374.2689455424 J |
| 电气供电功 | 0.168028754073 J |
| 铜热 | 0.167510468341 J |
| 磁能 | `6.30199e-16 J` |
| 保持的线圈指令 | 0 V |
| 实际针阀升程 | 0.4842244877 micrometers |
| 实际针阀速度 | -0.1290065607 m/s |
| 最近锁存请求 / 实际供给剂量 | 4 mg / 5.8930695115 mg |
| 最大采样绝对能量残差 | `1.57642e-8 J` |
| 最大采样绝对质量残差 | `3.30682e-18 kg` |
| 最大采样绝对燃油残差 | `9.48677e-20 kg` |

最终边界上仍有一根运动中、几乎落座的针阀,以及尚未完全蒸发的油膜。因此新实验检查有限剩余存量与完整燃油账本,而不是继承理想喷油器实验室的干膜条件。通过数值 KPI 并不能确立精确的指令剂量。模型指纹为 `3fa813ff44b95a79`;最终哈希为 `de68045d420b9ffa`;源 SHA-256 为 `d8c7472a3335a523821209cb183cf34687e454f326d9ac1946c618b7ca73050c`。

全部参数仍为 `unverified`。线性不饱和电感、恒定 R、压力平衡针阀、弹性止挡与理想电压驱动是所声明的简化。非线性磁/热图谱、开关/续流/电池驱动、轴向流体力、喷雾/排量、油轨泵/再充、完整 ECU/TCU 以及实测动力总成仍未完成。已准备的 Unity 线圈/止挡/控制器视图与针阀行程缩放需要实际的 Editor/Play 验证。参见
[NEEDLE_ACTUATION.zh-CN.md](NEEDLE_ACTUATION.zh-CN.md)。

## 2026-10-01:柔性液轨与循环喷射

要求的串行命令 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**275/275** 项托管检查,**215/215** 项在 .NET 10 上托管运行的 Standard 程序集检查,**25/25** 组真实 MCP,**16/16** 项 Zig 测试与 **6/6** 项 C# ABI 检查。Release 构建报告零警告/错误。全部 **176** 个历史基线值精确匹配;源码审计发现零个 C/C++/Lua 文件。这不能确立新的 Linux/macOS CI 或实际 Unity Editor/Play/Player/IL2CPP 验收。

证据文件:

- `artifacts/reports/liquid-injector-final-2026-10-01.log` — 完整串行运行。
- `artifacts/reports/liquid-injector-evidence-2026-10-01.json` — 机器可读范围,日志摘要,当前实验室/源指纹,最终量与独立细化。
- `artifacts/reports/liquid-injector-schema-audit-2026-10-01.json` — 全部 **22** 个实验室通过 jsonschema 4.25.1;**16** 个畸形液体喷射器案例被拒绝。
- `artifacts/reports/liquid-injected-cylinder.json` — 实验与完整回放。

八个物理组检查解析压力头衰减、有限柔性源存量、精确油轨功、被动喷嘴热、热/化学/压力账本、配额锁存、反向压力闭合以及不重新签发配额的反向流动。断油到达所规定的接收器压力,而不凭空制造燃油。独立分支、被拒绝/取消的输入、已接受喷射之后的迟到失败,以及推测离合器捕获,保留每一份源/油膜/配额/热历史。预热后的主动喷射与快照分配 **零托管字节**。显式属性、源体积可行性、单位、油膜/曲轴所有权、有界状态容量与不可变编译均被执行。

一个独立的联立八状态 ODE 积分已供给液体、油膜质量、壁面温度、接收器气体质量/内能以及三段压力/热历史。**20,000/40,000** 步的独立 RK4 运行在所声明的 `1e-10` 缩放容差内一致。在 0.2 s 的平滑正向窗口内,物理 20/10/5/2.5-ms 节拍给出最大缩放误差:

| 节拍 | 最大缩放误差 | 前一误差 / 当前误差 |
|---|---:|---:|
| 20 ms | `2.9306688569e-7` | — |
| 10 ms | `7.3266958993e-8` | 3.999987 |
| 5 ms | `1.8316757833e-8` | 3.999996 |
| 2.5 ms | `4.5791930144e-9` | 3.999997 |

这在所声明的简化下确立二阶平滑喷射/蒸发耦合。固定节拍窗口事件、断油以及其他显式壁面源保留其分开的精度界限;不声称均匀的点火动力总成阶。

两个可移植组验证 v19 源/喷嘴/定时记录、精确重新编码、逐边界回放、有界带类型计数、错误单位/所有权、重复/缺失记录以及伪造 v18 降级。真实 v18 油膜夹具保留 SHA-256 `c0e59c6f6527b2b59ee1094cd6627c0829ecbd4ab0eb2e6ec06394ccfe15da97`、指纹 `cb103bce098f4e82` 与同一运行时的升级回放。更早夹具与无油膜物理仍作为回归证据。审查还更新了畸形记录测试中的当前头偏移,同时保留旧版本表大小。

三个集成组加上一个真实 MCP 子服务器,检查共享有限源、液体沉积、仅蒸气反应、源/油膜/壁面平衡、严格文档以及会话修订/取消/分支。全部 **65** 个报告/可移植/MCP 边界一致。0.6-s 实验室从干膜和 **800 kPa** 下的 **500 mg** 液体开始,结束时为:

| 量 | 值 |
|---|---:|
| 已供给并蒸发的液体 | 28 mg |
| 剩余源液体 | 472 mg |
| 油轨压力 | 725.333333333 kPa |
| 剩余油膜液体 | 0 mg |
| 释放的油轨压力功 | 0.028472888889 J |
| 导出的接收器压力功 | 0.003236038241 J |
| 喷嘴热 | 0.025236850648 J |
| 从壁面吸取的油膜热 | 14 J |
| 油膜壁面温度 | 498.602523685 K |
| 已燃蒸气 | 27.9759472237 mg |
| 反应热 | 1230.9416778442 J |
| 最大采样绝对能量残差 | `5.52370e-9 J` |
| 最大采样绝对质量残差 | `1.08420e-18 kg` |
| 最大采样绝对燃油残差 | `7.45389e-20 kg` |

最后观测到的循环仍保持 **12-mg** 请求/供给,而实时指令是面向未来窗口的 **4 mg**。剂量接受、供给与反应保持区分。模型指纹为 `4f74c6da6d89ab08`;最终哈希为 `ddf5b1c4b0678451`;源 SHA-256 为 `85b9cba983e31258d9341943dab3c844a18c05c5320dda3d9d610a3935a14d09`。

油轨压力能是内部储存能量;喷嘴热进入有限壁面。可忽略液体体积的接收器显式导出排量压力功,而不是把隐藏的气体体积或曲轴功记入贷方。其零压力柔度参考与恒定属性是所声明的研究简化。全部参数仍为 `unverified`。泵/再充、背压/属性图谱、针阀/电气/喷雾动力学、有限液体体积耦合、点火/ECU、完整变速器/控制以及标定车辆动力总成仍未完成。Unity 油轨/喷嘴视图与生命周期测试已准备,但需要锁定的编辑器。参见 [LIQUID_FUEL_INJECTION.zh-CN.md](LIQUID_FUEL_INJECTION.zh-CN.md)。

## 2026-10-01:有限液体燃油油膜与对称输运

要求的串行命令 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 通过:**262/262** 项托管检查,**205/205** 项在 .NET 10 上托管运行的 Standard 程序集检查,**24/24** 组真实 MCP,**16/16** 项 Zig 测试与 **6/6** 项 C# ABI 检查。全部 **176** 个保留的历史基线值精确匹配。源码审计发现零个 C/C++/Lua 文件。Release 构建报告零警告/错误。这是本地工作树证据,没有新的 Linux/macOS CI 或实际 Unity Editor/Play/Player/IL2CPP 验收。

证据文件:

- `artifacts/reports/fuel-film-final-2026-10-01.log` — 完整串行运行。
- `artifacts/reports/fuel-film-evidence-2026-10-01.json` — 机器可读范围,日志摘要,实验室指纹,相量与细化误差。
- `artifacts/reports/fuel-film-schema-audit-2026-10-01.json` — 全部 **21** 份实验室文档通过 jsonschema 4.25.1;**12** 个畸形油膜案例被拒绝。
- `artifacts/reports/film-fired-cylinder.json` — 实验与完整回放。

十个物理组验证解析有限浴加热、带符号的相参考、饱和/干涸、有限可用热量、冷却、零传导、实际仅蒸气反应以及独立的组分/化学/热账本。完整分支、取消与迟到拒绝的批量保留全部历史;预热步进与快照读取分配 **零托管字节**。错误端口/单位、无效相属性、状态容量溢出与不可变编译均被执行。

审查把后半步从油膜/气体改为气体/油膜,并反转共享壁面的油膜扫描。这使油膜/气体/机械/气体/油膜对称,同时为无油膜模型保留既有求解器路径。20,000 与 40,000 步的独立联立 RK4 参考在所声明的 `1e-10` 缩放容差内一致。一项 two-second 平滑饱和油膜研究使用 40/20/10/5 ms 物理节拍,以及液体/气体质量、壁面温度、气体内能与被输运组分上的最大缩放误差:

| 耦合 | 40 ms 处误差 | 5 ms 处误差 | 逐次减半比值 |
|---|---:|---:|---|
| 共享有限壁面的两层油膜 | `3.43324e-8` | `5.36263e-10` | 4.0000, 4.0002, 4.0012 |
| 经临界气体端口离开的油膜蒸气 | `3.17195e-5` | `4.89033e-7` | 4.0495, 4.0029, 4.0014 |
| 油膜加上气体—壁面换热 | `5.30200e-4` | `6.61364e-5` | 2.0024, 2.0012, 2.0006 |

共享油膜与蒸气输运案例显示二阶平滑细化。其他壁面热源保留显式外区间温度与一阶耦合界限。这些检查不能确立干涸、气门/反应事件或完整点火动力总成上的均匀二阶。

两个资产组验证 v18 相量、确定性编码、逐边界回放、带类型的有界记录、畸形单位/计数、重复/缺失记录以及伪造 v17 降级拒绝。真实 v17 计量夹具 SHA-256
`d51dc0968bc3d154b2c3b227f74b7210215d4ee00c5a47e8dd16dc1d71cd5da1`
保留指纹 `099db1021c8df1fe` 与同一运行时的升级回放。更早夹具与无油膜模型指纹仍作为回归证据。

三个集成组与真实 MCP 子服务器验证同一有限存量、相能量、仅蒸气反应、严格文档以及修订/分支/取消行为。全部 **63** 个 JSON/报告/可移植/MCP 边界一致。0.6-second 实验室以 **40 mg** 显式湿润开始,结束时为:

| 量 | 值 |
|---|---:|
| 剩余液体 | 0 mg |
| 已蒸发燃油 | 40 mg |
| 从有限壁面吸取的热 | 20 J |
| 油膜壁面温度 | 498 K |
| 已燃蒸气 | 31.1117599551 mg |
| 反应热 | 1368.9174380261 J |
| 最终能量残差 | `-1.58434e-9 J` |
| 最大采样绝对能量残差 | `2.15960e-9 J` |
| 最大采样绝对质量残差 | `1.49078e-18 kg` |
| 最大采样绝对燃油残差 | `2.09641e-19 kg` |

模型指纹为 `cb103bce098f4e82`;最终哈希为 `495582b10f40832c`。源 SHA-256 为 `8c933a5889d3b8f22f37738e307989d2c0fa5c7dfe9018ffe50a21f19e2aa416`。全部参数仍为 `unverified`。初始湿润不是液体喷射;压力相关相属性、补充、点火/ECU、完整变速器/控制以及实测动力总成仍未完成。已准备的 Unity 油膜标记与生命周期测试需要锁定的编辑器。参见 [FUEL_FILM.zh-CN.md](FUEL_FILM.zh-CN.md)。

## 2026-09-30:有限燃油轨与循环剂量计量

已发布的 `dc7ec2d` 气体蓄能器检查点通过
[Windows/Linux/macOS CI](https://github.com/Water-Run/Power/actions/runs/36710249585)。该证据覆盖先前源码,不是新的喷射器或实际 Unity。

要求的串行命令 `dotnet run --file tools/Build.cs -- verify` 在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 本地通过:**247/247** 项托管检查,**193/193** 项在 .NET 10 上托管运行的 Standard 程序集检查,**23/23** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。全部 **176** 个历史数值精确匹配;源码审计发现零个 C/C++/Lua 文件。Release 构建零警告/错误。日志:`artifacts/reports/fuel-injector-final-2026-09-30.log`。

八个物理组验证正向/回绕定时、有限油轨与精确配额、锁存请求、反向压力闭合与断油、不重新签发配额的反向流动、带平滑细化的独立双容器质量/焓 ODE、解析计量预混燃烧、完整事务、量纲/兼容性/容量以及不可变几何。预热步进与快照分配 **零托管字节**。迟到扭矩/体积失败、取消、输入拒绝、精确批量与分支保留全部供给/序号历史。定时不连续保留固定节拍细化要求;不声称连续切换时刻。

两个可移植组验证 v17 喷嘴/定时、有界带类型记录、错误单位、缺失/重复记录以及伪造降级拒绝。真实 v16 气体蓄能器夹具保留 SHA-256
`72f0ee5b3180b763de091674565b2b8f2cbd61f80a3e4ab46e9694ad153a79c7`,指纹
`739f2baba8c669a0` 以及逐边界的同一运行时升级回放。先前夹具与物理指纹保持不变。三个集成组验证实际油轨消耗、已供给/已反应/边界燃油、严格契约与会话。

全部 **20** 份实验室文档通过结构 schema 校验;**12** 个畸形喷射器案例被 jsonschema 4.25.1 拒绝。循环值、有限相容端口、剂量最大值与曲轴所有权仍是额外的编译器检查。报告:`artifacts/reports/fuel-injector-schema-audit.json`。既有 schema 审计也全部通过这 20 份文档。无效的储源接收器现在在储源分数校验之前返回连接诊断。不同的 R/gamma/LHV/化学计量被拒绝,使内部转移不能凭空制造化学存量。

`metered-fired-cylinder` 用纯空气加上有限气态油轨取代预混燃油进气。请求剂量为 8/12/4 mg;它们在下一个正向窗口锁存。在 0.6 s,最近观测到的循环仍保持 12 mg,而实时指令是面向未来窗口的 4 mg。执行与剂量接受仍区别于实际供给。全部 **65** 个报告/可移植/MCP 边界精确一致。

| 最终量 | 值 |
|---|---:|
| 已供给燃油 | 28 mg |
| 已燃燃油 | 27.9299615615 mg |
| 释放的反应热 | 1228.918308706072 J |
| 剩余腔室燃油 | 0.0055539661 mg |
| 净边界燃油 | -0.0644844724 mg |

已燃、剩余与边界损失的燃油合计为已供给燃油。内部油轨转移不增加外部燃油能量输入,也不是无限源。油轨热焓与化学能使用同一有限组分通量。

| 实验上的最大绝对误差 | 值 | 断言界限 |
|---|---:|---:|
| 油轨消耗相对供给 | 3.67e-18 kg | 1e-16 kg |
| 已供给相对已反应/剩余/边界燃油 | 6.78e-21 kg | 1e-14 kg |
| 全模型能量 | 1.52e-9 J | 1e-6 J |
| 总质量 | 4.07e-18 kg | 1e-14 kg |
| 燃油组分 | 3.67e-18 kg | 1e-14 kg |
| 新鲜空气组分 | 1.20e-18 kg | 1e-14 kg |

指纹 `099db1021c8df1fe`;最终 Windows/运行时哈希 `329e1109392b37f3`。报告:`artifacts/reports/metered-fired-cylinder.json` 与 `fuel-injector-evidence-summary.json`。

三次串行 CLI 运行,每次含两条 0.6-s 轨迹(24,000 个已接受节拍)、完整回放与 65 个边界,耗时 **0.502 / 0.364 / 0.370 s**,中位数 **0.370 s**,处于普通桌面负载。轨迹精确一致;零分配预热步进对照两个程序集分开检查。这是观测到的本地成本,不是加速或可移植吞吐量保证。

Agent 0.20.0 与真实 MCP 验证 kg 剂量发现、完整导出/回放、无效配额拒绝以及独立控制器/燃油分支。Unity 喷射器/油轨/定时视图与 Edit/Play 测试以 C# 9 源码准备。这一增量的实际 Unity Editor/Play/Mono/IL2CPP/Player 以及新的三平台证据仍分开。这是具有共同恒定气体属性的理想气体计量;液体喷雾/蒸发、针阀/油轨/油箱硬件、标定汽油喷射、点火/ECU 以及完整动力总成仍未完成。参数未经核实。

## 2026-09-30:气体活塞与有限能量蓄能器

应所有者请求恢复开发。先前的 `cebc978` 滑阀检查点通过 [Windows、Linux 与 macOS CI](https://github.com/Water-Run/Power/actions/runs/36695753045);每个矩阵作业都完成了所要求的串行验证。下载的日志:`artifacts/reports/spool-three-platform-2026-09-30.log`。该证据覆盖已发布的滑阀源码,不是新的气体活塞增量或实际 Unity。

新的要求串行命令在本地 Windows x64 上通过:`dotnet run --file tools/Build.cs -- verify`。结果:**234/234** 项托管检查,**183/183** 项在 .NET 10 上托管运行的 Standard 程序集检查,**22/22** 组真实 MCP,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。全部 **176** 个历史值精确匹配;源码审计发现零个 C/C++/Lua 文件。Release 构建零警告/错误。日志:`artifacts/reports/gas-accumulator-final-2026-09-30.log`。

八个物理组覆盖解析绝热功及其雅可比、小行程、带符号/对置腔室、独立质量/能量 RK4 与平滑二阶细化、共同的气体/流体运动、带一阶壁面耦合细化的分开有限壁面 RK4 参考、运动体积气体流入与储源焓、完整事务、几何/单位以及无分配步进。流入账本在反复质量更新之后测得大约 `1.14e-17 kg` 的累积浮点残差;其 `1e-16 kg` 界限反映该累积。关闭端口精确保留已接受的质量。没有质量或能量修正来强行通过。

两个可移植组保留完整的 v16 几何、带符号方向、有界带类型计数、畸形单位、缺失/重复记录以及降级拒绝。真实 v15 滑阀夹具与已发布检查点包逐字节匹配:SHA-256 `67b976a27ca0bd7343ca6b024c5bc736e14f48326945da841785ade43b61f14b`,指纹 `28aa0965d248e280`。全部原始/升级事件边界在执行运行时内匹配。更早夹具与物理指纹保持完好。

全部 **19** 份实验室文档通过 schema 校验。**12** 份畸形气体活塞文档被 jsonschema 4.25.1 分开拒绝。正的名义体积与唯一几何所有权仍是额外的编译器检查。报告位于 `artifacts/reports`,包括 `gas-piston-schema-audit.json`;既有活塞、滑阀、电池/占空比与压力控制器审计也全部通过这 19 份文档。

six-second 的 `gas-accumulator-pump` 模型在电动泵、机械滑阀旁通与压力离合器上增加一个 50-ml 气室和一个 50-g 隔膜。气体从绝对 200 kPa/300 K 开始,带有所声明的 100-kPa 参考和 0.1-mm 柔性落座穿透。在 3-4-s 脉冲期间,电机电压为 6 V,充油与排油路径都显式打开。气体内能下降 **0.6196209894 J**;参考压力功为 **-0.2094578629 J**。在隔膜动能/止挡能量与阻尼之后,向液体的净交付为 **0.4092090634 J**,返回的扫掠体积为 **2.094578629 ml**。充油恢复,离合器在最终边界以零滑差锁止。这些是合成结果,不是 OEM 标定。

| 全部 306 个边界上的最大绝对误差 | 值 | 断言界限 |
|---|---:|---:|
| 分开的泵/流体/运动/气体/参考/热账目 | 6.09e-13 J | 1e-8 J |
| 全模型能量 | 1.83e-8 J | 1e-6 J |
| 液体参考体积账目 | 5.19e-19 m3 | 1e-16 m3 |
| 归一化封闭气体绝热不变量 | 6.83e-13 J | 1e-8 J |

每一个 **306** JSON/可移植/MCP 边界都有相同的哈希与值。指纹 `739f2baba8c669a0`;最终 Windows/运行时哈希 `074917dc8e343131`。报告:`artifacts/reports/gas-accumulator-pump.json` 与 `gas-accumulator-evidence-summary.json`。气体/流体账目显式减去参考功与初始止挡势能;单独的绝对气体内能不被标为已交付的流体能量。

### 测得的封闭腔室优化

没有气体输运或热链的封闭、未混合新气体活塞模型保留状态校验,并跳过零速率积分。每个阶段三次串行完整 CLI 运行包含两条 six-second 轨迹(600,000 个已接受节拍)以及全部 306 个边界。基线时间为 **2.727 / 2.603 / 2.496 s**;优化后时间为 **2.382 / 2.362 / 2.357 s**。在这台桌面上中位成本大约下降 **9.3%**。三次前后轨迹的每一个可观测量与状态哈希都精确匹配。稳态 Step/ReadSnapshot 分配仍为 **零托管字节**。这是本地测量,不是可移植吞吐量保证。端口、壁面链与组分输运保留其普通积分路径与独立测试。

Agent 0.19.0/MCP 验证热力学发现、完整导出/回放、修订以及独立气体/流体分支。Studio 视图与 Edit/Play 测试以 C# 9 源码准备。这一新增量的实际 Unity Editor/Play/Mono/IL2CPP/Player 以及新的三平台验证仍分开。完整发动机、变速器、ECU/TCU、标定车辆样本以及被接受的桌面应用仍未完成。全部样本边界、许可与溯源予以保留。

## 2026-09-30:机械滑阀调节器检查点

要求的串行命令在 Windows x64、SDK 10.0.401/运行时 10.0.12 上通过:`dotnet run --file tools/Build.cs -- verify`。结果为 **221/221** 项托管检查,**173/173** 项在 .NET 10 上托管运行的 Standard 程序集检查,**21/21** 组真实 MCP 子服务器,**16/16** 项 Zig 与 **6/6** 项 C# ABI 检查。全部 **176** 个历史数值精确匹配。Release 编译零警告/错误;源码审计发现零个 C/C++/Lua 文件。日志:`artifacts/reports/spool-final-2026-09-30.log`。

[滑阀契约](HYDRAULIC_SPOOL.zh-CN.md) 增加一个压力平衡的计量凸肩,显式忽略轴向射流力。实际活塞位置与两个流体端口压力以解析导数参与共享牛顿求解。七个物理组验证带符号行程、被动双向流动与导数、独立稳态压力、带平滑二阶细化的分开三状态 RK4 瞬态、通过开启的误差下降、有限端口均衡、事务以及不可变几何。对照两个 Core 目标,预热 Step/ReadSnapshot 分配仍为零。迟到失败、取消与独立分支保留全部压力/运动/热状态。不声称均匀的非光滑阶。

两个可移植组覆盖完整 v15 几何以及伪造的畸形计数/类型/单位、缺失/重复记录与降级拒绝。真实 v14 活塞夹具 SHA-256 为 `72e0605d00972a58e2f5358aa8cbd44417e81cf1c452a20ab9661eac0919bae0`;其指纹、物理引用以及精确的同一运行时升级回放保留每一个事件边界。先前夹具完好。三个集成组验证严格文档、会话修订/取消/分支以及分开的流体/运动账本。错误的计量位置单位保留单位诊断,而不是被当成构造函数范围错误捕获。

全部 **18** 份实验室文档通过结构 schema 校验。**12** 个畸形滑阀案例被 jsonschema 4.25.1 独立拒绝。报告:`artifacts/reports/spool-schema-audit.json`。非零带符号行程、活塞行程内的凸肩位置以及带类型所有权仍是额外的编译器检查。

`spool-regulated-pump` 实验以 **20,000 ns** 节拍运行 **3 s**,有 **156** 个匹配的 JSON/可移植/MCP 边界。其运动压力执行器、回位弹簧/阻尼与旁通调节管路,而没有采样阀门控制器。2 N*m 驱动/制动是显式研究载荷。继承的 two-second 高压捕获判据在较低的调节压力下失败;实验现在运行得足够长,以观测实际捕获,同时保留零滑差与锁止模式断言。没有为了通过而修正压力、能量或滑差状态。

| 最终量 | 值 |
|---|---:|
| 管路压力 | 233956.17402528782 Pa |
| 滑阀位移 | 0.00016975695474013045 m |
| 计量开度 | 0.08487847737006522 |
| 滑阀节流热 | 2.917614235503143 J |
| 回位阻尼热 | 0.0006249365922203377 J |
| 泵液压功 | 3.3299555096992406 J |
| 离合器热 | 260.2402810714738 J |
| 最终离合器模式/滑差 | Locked / 0 rad/s |

在全部边界上,分开的液压/运动/弹簧/衬片/热平衡最大误差为 **9.77e-15 J**(断言界限 1e-8 J),全局能量 **1.99e-8 J**(界限 1e-6 J),参考体积存量 **1.35e-20 m3**(界限 1e-16 m3)。指纹 `28aa0965d248e280`,最终 Windows/运行时哈希 `180744d025212ef7`。报告:`artifacts/reports/spool-regulated-pump.json` 与 `artifacts/reports/spool-evidence-summary.json`。

三次串行 CLI 运行,每次包含两条完整轨迹(300,000 个已接受节拍)、全部回放检查与 156 个输出边界,耗时 **1.183 / 1.230 / 1.153 s**;中位数 **1.183 s**,处于普通桌面负载。这是观测到的检查点成本,不是跨平台吞吐量保证,也不是加速的证据。矩阵、凸肩斜率与回滚缓冲有界且为仿真所有;稳态步进/回读保持无分配。

Agent 0.18.0 通告机械调节液压、几何单位及其射流力省略。真实 MCP 检查覆盖完整导出/回放,以及拒绝一次试图写入开度输出的操作。Unity 阀门/执行器视图与 Edit/Play 测试以 C# 9 源码准备。`POWER_UNITY_EDITOR` 未设置;实际 Editor/Play/Mono/IL2CPP/Player 以及新的 Linux/macOS 验证仍待完成。所有者在这一数值检查点结束当天的开发;不声称完整的 Power! 与标定。源码/包交付保留许可与样本边界。

## 2026-09-30:动态活塞与接触驱动离合器

要求的串行命令在 Windows x64、SDK 10.0.401/运行时 10.0.12 上通过:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **209/209** 项托管检查,**164/164** 项在 .NET 10 上托管运行的 Standard 程序集检查,以及 **20/20** 组真实子服务器 MCP。
- **16/16** 项 Zig 与 **6/6** 项 C# ABI 检查;全部 **176** 个历史值精确匹配。源码审计发现零个 C/C++/Lua 文件。Release 构建:零警告/错误。
- 日志:`artifacts/reports/piston-final-2026-09-30.log`。
- 全部 **17** 个实验室通过 JSON Schema 校验。分开的审计各自以 jsonschema 4.25.1 拒绝 **12** 个畸形活塞、电池/占空比与电压控制案例。报告为 `artifacts/reports` 下的 `piston-schema-audit.json`、`battery-schema-audit.json` 与 `pressure-controller-schema-audit.json`。

[液压活塞](HYDRAULIC_PISTON.zh-CN.md) 增加显式质量、位移、腔室扫掠体积、弹簧/阻尼、衬片间隙以及柔性行程端部。接触离合器由衬片力导出容量。八个物理检查组覆盖铰功与解析导数、分开的紧凑阻尼历史/解析衰减、带平滑二阶细化的耦合弹簧/流体振荡、有限/背面储源功与体积、分段 RK4 接触细化、自由充油/捕获/释放、带类型契约以及完整事务。不声称跨接触事件的均匀阶。迟到数值失败、取消、分支与精确批量保留整个状态。预热核心步进与快照读取分配 **零托管字节**。

合成的 `piston-actuated-clutch` 实验室以 **20,000 ns** 节拍和 **5 ms** 采样占空比控制推进 **15 s**。全部 **761** 个报告/可移植/MCP 边界在这一运行时中具有相同哈希与可观测值。自由充油期间的压力不产生衬片力。定时排油释放离合器;随后的充油捕获它。在最终边界:

| 量 | 值 |
|---|---:|
| 活塞位移 | 0.0021772797986273195 m |
| 衬片力 | 177.27979862731945 N |
| 静态/滑摩容量 | 22.69181422429689 / 11.345907112148446 N*m |
| 前腔压力 | 199053.02928772685 Pa |
| 衬片/止挡储存能量 | 0.01571406350067147 J |
| 累积回位阻尼热 | 0.0025718766359138913 J |

指纹 `46f746398142c258`;最终 Windows/运行时哈希 `3a7b8eee248785d3`。报告:`artifacts/reports/piston-actuated-clutch.json`。源码显式使用 300 N*s/m 合成阻尼,以便在接触瞬态期间保持供油充足;求解器保留负压拒绝,而不是钳制该状态。

### 独立能量账目与容差证据

每个边界独立比较:泵功与柔性流体、滑块动能、回位弹簧和衬片能量加上节流/阻尼热;电池化学/RC 损失与电机动能/电感能量、泵功和电热;以及外部转动功与转子能量和离合器热。

| 账目 | 实验上的最大绝对误差 | 断言界限 |
|---|---:|---:|
| 液压、运动与接触 | 1.56e-13 J | 1e-9 J |
| 电气供电与电机 | 2.48e-8 J | 1e-7 J |
| 共享热节点相对直接热历史 | 2.87e-7 J | 5e-7 J |
| 被驱动转子与离合器 | 1.16e-6 J | 2e-6 J |
| 全模型 | 1.42e-6 J | 5e-6 J |

最初的 1e-7-J 液压断言通过从舍入后的共享节点温度中减去较大的离合器热来推算微小弹簧热。它失败了,而且该推算热甚至在接近稳态运动时下降。现在有一条直接的补偿阻尼通道独立保留物理耗散;上面更紧的液压平衡得以通过。热与转动累积解释了剩余的全局残差。继承的 1e-6-J 全局阈值对这次 750,000 节拍运行不够;5e-6 J 是显式的长程数值界限,并由更紧的解析、流体体积与分项能量检查补充。没有任何能量状态被修正来强行通过。补充审计:`artifacts/reports/piston-evidence-summary.json`。

### 性能范围

三次处于普通桌面负载的串行 CLI 运行,每次包含 **两** 条完整轨迹(1.5 million 个已接受节拍)、回放检查与 761 个输出边界。解析导数/阻尼历史之前的耗时中位数为 **4.007 s**,带解析导数和完整组件索引历史时为 **4.100 s**,紧凑历史时为 **4.234 s**。最后三次运行为 4.234、4.088 与 4.928 s。这些测量不能确立加速或可移植吞吐量保证。解析雅可比去掉了物理长度扰动和重复的接触求值;紧凑历史只分配并复制实际弹簧槽。稠密工作区与 LU 因子保持有界、缓存且为仿真所有。成功的稳态步进与快照读取保留零分配断言。

资产 v14 存储活塞/背面边界、行程/衬片参数以及被引用的摩擦几何。计数、覆盖、畸形单位/类型、重复/缺失记录以及伪造降级被拒绝。真实 v13 电池夹具保留 SHA-256 `67e7bde4dfcc2b8b41f49cadae8f89ff5fc5a1668059e084b7b5d9da02c7c44a`、物理引用以及精确的同一运行时升级回放。更早夹具保持完好。Agent 0.17.0/MCP 执行发现、校验、每一个导出边界、接触力、修订冲突与独立分支。

Unity 滑块/接触视图与 Edit/Play 测试以 C# 9 源码准备。Standard 检查宿主是 .NET 10;它不运行 Unity Editor。`POWER_UNITY_EDITOR` 未设置。Editor/Play/Mono/IL2CPP/Player 以及新的 Linux/macOS 证据仍待完成。参数是未核实的研究输入;完整发动机、变速器、ECU/TCU 以及标定车辆样本仍未完成。

## 2026-09-30:有限电池供电与占空比调节

要求的串行命令在 Windows x64、SDK 10.0.401/运行时 10.0.12 上通过:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **196/196** 项托管检查,**154/154** 项在 .NET 10 上托管运行的 Standard 程序集检查,以及 **19/19** 组真实子服务器 MCP。
- **16/16** 项 Zig 与 **6/6** 项 C# ABI 检查;全部 **176** 个历史值精确匹配。源码审计发现零个 C/C++/Lua 文件。Release 构建:零警告/错误。
- 日志:`artifacts/reports/battery-final-2026-09-30.log`。
- 全部 **16** 个实验室通过 JSON Schema;**12** 个畸形电池/占空比案例被 jsonschema 4.25.1 在隔离的被忽略缓存中拒绝。补充报告:`artifacts/reports/battery-schema-audit.json`。

有限容量电池节点增加仿射 OCV/SOC 与一条极化 RC 支路。电池电机使用双向平均占空比变压器;开关电阻附件负载共享母线电阻。化学/RC 与电机电感能量、电池/铜/负载热以及机械/液压转移共享守恒账本。电池电机功是内部的,不重复为外部源功。最初的数值检查暴露缺失的电池电机电感能量;账本现在包含它。

证据覆盖解析空载极化衰减与电阻负载 RC 响应、电荷存量、独立四状态 RK4 电机/电池积分以及平滑二阶细化。带符号占空比、再生充电、并联绕组等效、与占空比相关的齿轮响应、联合离合器/泵耦合、完整迟到耗尽回滚、取消、输入拒绝、独立分支、批量回放以及零分配,对照两个程序集通过。运行时因子与机械响应保持仿真所有,并随改变的占空比/负载开度更新。

电池调节泵使用 100 µs 物理节拍和 5 ms 占空比调节器。附件脉冲造成仿真内测得的母线跌落。全部 **761** 个报告/可移植/MCP 边界一致。在 15 s,SOC 为 **0.6269678451**,剩余电荷 **31.3483922575 C**,端电压 **12.6056975839 V**,极化 **0.0207555849 V**,放电电流 **0.2052072574 A**。压力结束于 **200828.2935823 Pa**,目标为 200000 Pa。最近采样误差为 **-825.4441034 Pa**;积分/保持占空比为 **0.0642978516 / 0.0629221114**。最终能量残差大约为 `2.13e-7 J`。指纹 `40d4fcbab9cad8f8`,最终 Windows/运行时哈希 `803d9adef384cd35`。报告:`artifacts/reports/battery-regulated-pump.json`。50 C 电荷容量显式是一份较小的合成验证存量,不是 OEM 电池测量。每个边界检查隔离的电能以及不存在重复的源功。

资产 v13 保留电池 OCV/电阻/电容/热参数以及占空比控制周期/增益/界限/初始积分。重新签封的畸形类型、计数、单位、缺失/重复扩展以及伪造降级被拒绝。真实 v12 调节泵夹具保留其摘要、指纹、物理引用以及同一运行时升级回放。先前夹具与无控制模型指纹保持不变。Agent 0.16.0/MCP 验证电池发现、完整实验/导出回放、占空比所有权、无效附件写入、修订以及独立电池/控制分支。

Unity 电池/电气/占空比视图与导入/Play 生命周期测试已准备。实际 Editor/Play/Mono/IL2CPP/Player 证据以及新的 Linux/macOS 检查仍待完成。恒定仿射电池参数、理想变换器以及预设附件/阀门时序不能确立 BMS/化学/老化、PWM/电流控制、接触器/故障、执行器机械、完整 ECU/TCU、完整 DCT/AT、剩余发动机行为或车辆标定。全部参数仍为 `unverified`;完整 Power! 目标仍开放。

## 2026-09-30:采样压力控制检查点

要求的串行命令在 Windows x64 上以 SDK 10.0.401/运行时 10.0.12 通过:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **185/185** 项托管检查,**146/146** 项在 .NET 10 上托管运行的 Standard 程序集检查,以及 **18/18** 组真实子服务器 MCP 集成。
- **16/16** 项 Zig 与 **6/6** 项 C# ABI 检查;全部 **176** 个历史值精确匹配。源码审计发现零个 C/C++/Lua 文件。Release 构建:零警告/错误。
- 日志:`artifacts/reports/pressure-control-final-2026-09-30.log`。
- 全部 **15** 个实验室通过模型 JSON Schema;**12** 个畸形控制器案例在结构上被拒绝。补充审计在隔离的被忽略缓存中使用 jsonschema 4.25.1。报告:`artifacts/reports/pressure-controller-schema-audit.json`。

`pressure_controller` 读取一个液压节点,并拥有一个直流电机电压输入。采样发生在时刻零以及与节拍对齐的周期的整数倍;电压在采样之间保持。第一次采样保留所提供的初始积分。条件积分防止增量进一步进入电压饱和。四个控制器状态与保持输入参与完整回滚、取消、分支、哈希以及零分配步进。外部电压覆盖以可操作的 `controlled_input` 错误被拒绝。参见[契约](HYDRAULIC_PUMP.zh-CN.md#sampled-pressure-regulation)。

独立数值证据包括一个分开编程的采样 PI/RK4 电机/轴/压力装置。在固定 10 ms 控制周期下把物理节拍减半,显示向该采样参考的平滑二阶收敛;这不是声称向连续时间控制器的二阶收敛。精确恒定压力测试验证采样/保持、事件端点排序与分支时钟相位。饱和与退绕、畸形单位/周期/所有权、状态容量、迟到算术失败回滚、取消、独立记忆与分配检查对照两个 Core 目标程序集运行。一个不可达目标能够执行并成功回放,但跟踪 KPI 失败,同时指令保持饱和且积分被保持。

资产 v12 携带完整的 80-byte 控制记录,含目标、整数周期、增益、电压限制与初始积分。带类型覆盖、有界计数、畸形单位/记录、重复/缺失扩展以及伪造降级被拒绝。真实 v11 点火泵夹具在写入器改变之前捕获;其原始 SHA-256 与指纹保持固定。同一运行时升级回放与物理引用通过,全部先前夹具与未改动的无控制模型亦然。

`pressure-regulated-pump` 实验使用 100 µs 物理节拍、5 ms 控制采样,以及带定时离合器充油/排油扰动的 300/350/200 kPa 设定值。全部 **757** 个报告、可移植与 MCP 边界一致。在 15 s,管路压力为 **200550.7972096 Pa**,目标为 200000 Pa。最近采样压力为 **200544.9882311 Pa**,误差 **-544.9882311 Pa**,积分 **0.8124749429 V**,保持电压 **0.8015751783 V**。电机电流为 **0.5964870315 A**,泵轴转速 **2.0526093297 rad/s**。模型指纹 `67e8edb13dc42f42`;最终 Windows/运行时状态哈希 `44342c02cd41f3c6`。报告:`artifacts/reports/pressure-regulated-pump.json`。测试还在每个报告采样处把电功与被驱动/负载机械边界隔离开,并检查体积/能量残差。

Agent 0.15.0 暴露控制契约、量纲增益、自有输入错误与示例。真实 MCP 测试执行完整实验/导出回放、被阻止的电压写入、设定值更新、修订、控制器分支与父级独立性。Unity 现在准备调节器/传感器/指令视图以及导入/Play 重置/回放测试。没有取得实际的 Editor/Play/Mono/IL2CPP 或 Player 证据;新的 Linux/macOS 验证也仍待完成。预设阀门时序以及理想传感器/电压源并不实现完整 ECU/TCU、电池/PWM、传感器动力学、执行器机械、完整 DCT/AT、剩余发动机行为或实测标定。全部研究与样本参数仍为 `unverified`。完整 Power! 目标仍开放。

## 2026-09-30:恢复的泵损耗与电气供能检查点

所有者恢复开发。源码变更在 Windows x64 上以 .NET SDK 10.0.401 与运行时 10.0.12(所配置的 `latestPatch` 前滚)本地验证。基线提交为 `d266095`;这些变更在验证时尚未提交。

```sh
dotnet run --file tools/Build.cs -- verify
```

- **174/174** 项托管检查,**138/138** 项在 .NET 10 上托管运行的 Standard 程序集检查,以及对照真实子服务器的 **17/17** 组 MCP。
- **16/16** 项 Zig 检查与 **6/6** 项 C# ABI 检查;全部 **176** 个历史值精确匹配。源码审计仍为零个 C/C++/Lua 文件。Release 构建:零警告/错误。
- 日志:`artifacts/reports/pump-assembly-final-2026-09-30.log`。仅更早的基线修复在 `resume-baseline-2026-09-30.log` 中通过 165/165、132/132 与 15/15。

先前的 [CI 运行 35809732259](https://github.com/Water-Run/Power/actions/runs/35809732259) 在 Linux 上通过,并在 Windows/macOS 上有四项资产检查失败。每一项都只失败在来自原始 Linux 夹具运行的硬编码最终状态哈希上,而原始回放与升级回放已经一致。夹具文件摘要与模型指纹保持精确。测试现在保留同一运行时哈希相等,并使用来自已记录检查点的物理引用,容差显式反映其已公布精度。历史哈希仍记录在夹具溯源中。这次 Windows 运行在本地修复所观测到的失败;它不能确立新的 Linux/macOS CI 结果。

`HydraulicPumpAssembly` 组合理想泵、出口到入口的压力泄漏以及接地黏性轴摩擦。独立证据覆盖全部带符号工况与无源功率恒等式、解析阻尼轴/压力运动、平滑二阶细化、有限入口存量、储源功、RL 电机/轴/压力 ODE 的独立 RK4 积分、解析电平衡、完整迟到失败回滚、取消、分支、不可变性以及零分配步进。两个目标程序集运行相同检查。零损耗点火实验在所声明容差内复现原始实验室的共享物理可观测量。

`fired-pump-losses` 实验室有 **89** 个匹配的报告/可移植/MCP 边界。其模型有 60 个计数状态。在 0.8 s,泵功为 **52.6573534421 J**,泄漏热 **8.6081420133 J**,合计泵损耗热 **41.0517855370 J**,泵热节点达到 **300.4105178554 K**。最终曲轴转速为 **68.6812975063 rad/s**,管路压力 **1.0581382360 MPa**。能量残差大约为 `-6.13e-10 J`。指纹 `524661ea3d721bbc`。报告:`artifacts/reports/fired-pump-losses.json`。

`electric-pump` 实验室在 2 s 上有 **106** 个匹配边界。其 RL 电机、分开的泵轴、泄漏、阻力、泄压与柔性管路驱动定时的压力离合器充油/排油/再捕获。外部液压功为 **零**。最终泵轴转速为 **67.0570291504 rad/s**,电流 **5.3148298325 A**,管路压力 **0.5606191525 MPa**,离合器滑差低于 `1e-8 rad/s`。泵功为 **3.6117807126 J**;泄漏热为 **0.3597803209 J**。能量残差大约为 `5.85e-10 J`。指纹 `d8f8fedfdce59003`。报告:`artifacts/reports/electric-pump.json`。检查把电功与分开的被驱动/负载轴边界隔离开,并验证密封阀门即使在电动泵运转时也阻止压力驱动。

Agent 0.14.0 通告该组合、单位、功率语义以及两个示例。未改动的 JSON schema 与资产 v11 携带普通组件;没有引入新格式或组件种类。十四个实验室在串行构建工具中导出并执行,包括先前仅导出的点火泵 CLI 报告。

两个新资产的 Unity 导入/Play 回放、重置与清理测试已准备。`POWER_UNITY_EDITOR` 未设置,在标准安装目录中也没有找到锁定的编辑器。没有取得实际的 Editor/Play/Mono/IL2CPP 或桌面 Player 证据。新的 Linux/macOS 验证也仍待完成。恒定损耗值、预设指令以及全部样本参数仍为 `unverified`;实测图谱、电池/控制/调节器/活塞动力学、完整 DCT/AT 与 ECU/TCU、剩余发动机行为、标定车辆样本以及发布验收仍未完成。

## 2026-09-22 收尾检查点:轴驱动泵与泄压

增加理想可逆排量泵、显式有限/储源入口以及有限流导的单向泄压。泵转速与液压压力加入气缸/变矩器牛顿求解;压力离合器容量在约束迭代内部刷新。已接受的轴/流体转移、储源功、参考体积与热损失共享完整事务状态。JSON/schema、资产 v11、智能体 0.13.0、MCP 发现与点火泵实验室使用相同定义。

要求的串行验证成功完成:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **165/165** 项托管检查,**132/132** 项在 .NET 10 上托管运行的 Standard 程序集检查,以及对照真实子服务器进程的 **15/15** 组 MCP。
- **16/16** 项 Zig 测试与 **6/6** 项 Python ABI 测试;全部 **176** 个保留的历史数值精确匹配。源码审计仍为零个 C/C++/Lua 文件。
- Release 编译:零警告与错误。日志:`artifacts/reports/pump-integration-verify.log`。

独立证据包括两个方向的理想功率恒等式、解析轴/柔度振荡、封闭入口存量、反向电动运行、齿轮泵反作用、精确中点泄压衰减、受调节的恒定载荷平衡,以及解析打滑离合器压力反馈解。平滑振荡器与离合器反馈细化趋近二阶。捕获、分支独立性、取消、迟到数值失败、重试、负压拒绝以及零分配步进也通过。最初的分配测试暴露其自身状态格式化中的分配;格式化现在仅限于失败,测得的热循环分配零字节。

资产测试保留入口压力/拓扑与泄压设定,拒绝畸形与重复扩展、无效量纲/计数以及伪造降级。真实 v10 点火液压夹具在升级后保留指纹 `01b69cb3abe52211` 与最终哈希 `46a01d103e6159d3`。先前夹具摘要与轨迹也通过。

点火泵实验室在 50,000-ns 节拍下、0.8 s 上有 **89** 个匹配的报告、可移植与 MCP 边界。其 56 个计数状态包括一条 4e-12 m³/Pa 供油管路、一个理想 1e-6 m³/rad 曲轴驱动泵,以及流导为 1e-9 m³/(s·Pa) 的 1e6-Pa 泄压设定。初始液压能量显式为 3 J。泵功为 **53.9425016232 J**,外部液压功 **0 J**,泄压热 **45.0264051429 J**。最终管路压力为 **1.0697262404 MPa**,曲轴/涡轮转速 **69.7555356890 rad/s**,负载转速 **6.6433843513 rad/s**,变速器热节点温度 **301.5306383749 K**。总能量残差为 `1.0671e-9 J`;参考体积残差为 `3.0493e-20 m³`。指纹 `d0bd8f29a706fd89`,最终哈希 `572150ab5d66a2f6`。报告:`artifacts/reports/fired-pump.json`。

全部十二份实验室文档通过 JSON Schema;十个畸形泵/泄压案例被拒绝。审计:`artifacts/reports/pump-schema-audit.json`。Studio 泵端口视图与导入/Play 生命周期测试已准备。`POWER_UNITY_EDITOR` 未设置;Editor、Play Mode 与 IL2CPP 仍未验证。这些托管检查不是 Unity 证据。

应所有者请求,开发在此暂停。泵损耗/控制、调节器滑阀与执行器活塞动力学、完整 DCT/AT、ECU/TCU、更丰富的发动机行为、标定车辆样本以及桌面验收仍未完成。参见[泵契约](HYDRAULIC_PUMP.zh-CN.md)与[开发状态](DEVELOPMENT_STATUS.zh-CN.md)。

## 2026-09-22:液压网络与压力操纵变速器

增加柔性液压节点、线性与正则化湍流节流、显式储源压力,以及压力操纵离合器。液压压力与体积/功/热历史参与内部捕获试验和整批事务。JSON/schema、资产 v10、智能体能力 0.12.0 与点火液压实验室共享这些定义。参见[方程与界限](HYDRAULIC_NETWORK.zh-CN.md)。

在 Linux 上本地验证,使用:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **154/154** 项托管检查,以及 .NET 10 上的 **123/123** 项 Core/Assets Standard 程序集检查。
- 对照真实子服务器进程的 **14/14** 组 MCP。
- **16/16** 项 Zig 与 **6/6** 项 Python ABI 检查;全部 **176** 个历史值精确匹配。
- Release 构建零警告/错误;源码审计通过。
- 日志:`artifacts/reports/hydraulic-integration-verify.log`。

新的物理证据包括带符号流动/无源性/范围检查、解析 RC 充压、封闭均衡、精确储源功与热恒等式、非线性流动的独立 RK4 积分、二阶压力与压力驱动离合器冲量细化、预载以及捕获/释放。在已接受的液压/离合器历史之后失败、取消、无效输入、分支与批量处理都保留完整事务。预热之后,捕获与快照读取分配零字节。过大的排油步拒绝负表压,且不改变状态。

可移植回放在实现期间暴露一个被省略的储源压力字段。v10 节流记录现在显式携带它,往返测试比较完整物理描述符与每一个回放边界。重新签封的畸形记录、重复/缺失扩展、错误量纲、无效执行器端口以及仅液压节点降级被拒绝。真实 v9 夹具 SHA-256 `96a78326ae2f2e8dd4a434fb81fbe88f4a19156cbf13cf069a7bd4e798e93c9f` 在升级时保留指纹 `839d03901973668d` 与最终状态 `834a679376b7a6fd`。更早夹具保留。

点火液压实验室在 50,000-ns 节拍下、0.8 s 上有 **89** 个匹配的报告/可移植/MCP 边界。指纹 `01b69cb3abe52211`,最终哈希 `46a01d103e6159d3`。最终曲轴/涡轮转速为 70.94321138 rad/s;负载转速为 6.75649632 rad/s。储源供给 8 J,节流耗散 7 J,液压储存能量增加 1 J。变矩器热为 48.80297187 J;锁止热 32.89304173 J;换挡离合器/制动器热 119.31915873 J 与 60.16098886 J。共享热节点达到 301.34088081 K。总能量残差为 `1.0896e-9 J`;参考体积残差为 `-1.0804e-18 m³`。净外部源功为 -65.07102675 J,包括液压供给、负载与气缸背压功。它不是仅负载功的直接测量。

全部十一份实验室文档对照 schema 校验通过;十个畸形液压契约在结构上被拒绝。编译器增加量纲/拓扑/范围检查。审计:`artifacts/reports/hydraulic-schema-audit.json`。Studio 液压视图与导入/Play 测试已准备,但 `POWER_UNITY_EDITOR` 未设置;实际 Editor、渲染、Play Mode 与 Player/IL2CPP 未验证。泵/调节器、活塞与蓄能器动力学、完整 DCT/AT、发动机/控制以及标定样本仍未完成。

下面更早的源功描述现在明确标识净外部功:该账本包含气缸背压,因此其大小不得标为仅负载输出功。这是证据描述更正,不是物理变更。

## 2026-09-22:耦合液力变矩器与点火锁止/换挡实验室

增加四张显式带符号变矩器图谱、无源插值校验、静止导轮反作用、流体热,以及与齿轮约束和离合器事件集成的联合变矩器/气缸求解。JSON/schema、可移植 v9、智能体能力 0.11.0 与 `fired-converter` 示例共享这一契约。Studio 视图与 Editor/Play 测试已准备。参见 [CONVERTER_NETWORK.zh-CN.md](CONVERTER_NETWORK.zh-CN.md)。

完整串行命令:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

本地 Linux 证据:

- **143/143** 项托管检查;.NET 10 上的 **114/114** 项 Core/Assets Standard 程序集检查。
- 对照真实子服务器的 **13/13** 组 MCP。
- **16/16** 项 Zig 与 **6/6** 项 Python ABI 测试;全部 **176** 个历史数字精确匹配。
- Release 构建:零警告/错误;源码审计通过。
- 日志:`artifacts/reports/converter-integration-verify.log`。

新检查覆盖带符号图谱与参考构件连续性、导轮/能量平衡、内部无源性违反、严格单位、不可变点所有权、溢出失败、解析流体耦合与失速、二阶细化、倒拖/滑行/反向旋转、共享端口、热/外部损失导向、齿轮反映与并联锁止。失败、取消与分支检查保留完整状态;预热之后内部捕获分配零字节。可移植检查拒绝重新签封的错误计数、错误索引/单位、重复图谱与降级。真实 v8 夹具保留 SHA-256 `6872f857bc521ed114d6eea5837cbb380a01f374ddfe7e829b30afa2c44fe0aa`、指纹 `6703f00c995e6b62`,并在读取或升级时保留最终状态 `b328de221532fbae`。更早夹具保持不变。

0.8-s 点火变矩器实验使用 50,000-ns 节拍,并通过报告、可移植资产与 MCP 精确回放全部 **87** 个边界。指纹 `839d03901973668d`,最终哈希 `834a679376b7a6fd`;泵轮/涡轮转速 73.37747546 rad/s,负载转速 6.98833100 rad/s。流体热为 24.27663069 J,锁止热 22.84709072 J,换挡离合器热 157.18199410 J,制动器热 83.42288714 J。热节点 5 结束于 301.43864301 K,总能量残差 `3.2969e-11 J`。净外部源功为 -63.19344680 J,包括负载与气缸背压功,同时被跟踪燃油释放 2049.02269691 J。这些是合成数值输出。

在 50,000/25,000/12,500/6,250/3,125 ns 的五步研究验证,相对最细运行,最终曲轴转速、流体热与锁止热的组合归一化距离缩小,并且绝对差分别低于 0.0002 rad/s 或 J。个别热差在离合器事件附近非单调;不声称均匀的耦合收敛阶。最细运行给出 73.37753852 rad/s、24.27656820 J 与 22.84711838 J。分开的平滑解析测试保留大于 3.9 的细化因子。

实际 Unity Editor、Play Mode、渲染与 IL2CPP 仍未验证:`POWER_UNITY_EDITOR` 未设置。完整发动机行为、DCT/AT 拓扑、液压、控制以及标定车辆样本仍未完成。准稳态图谱不能确立流体动力学或实测变矩器性能。

## 2026-09-22:耦合理想齿轮与点火行星变速器

理想齿轮与三端口行星约束现在共享机电、气缸与离合器求解。直接约束投影保留相容运动与初始相对相位;逐端口平均反作用可观测且具事务性。JSON/schema、资产 v8、CLI/MCP 与 Studio 使用相同拓扑。参见[齿轮契约与数值界限](GEAR_NETWORK.zh-CN.md)。

完整串行命令在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **131/131** 项托管 Core/应用检查。
- **105/105** 项在 .NET 10 上托管运行的 Core/Assets Standard 程序集检查。
- **12/12** 组真实子服务器 MCP。
- **16/16** 组 Zig,**6/6** 项 Python ABI 测试,以及 **176** 个精确匹配的历史基线值。源码审计未发现 C/C++ 或 Lua 实现文件。
- Release 构建报告零警告/错误。日志:`artifacts/reports/gear-integration-verify.log`。

九个图组用独立精确参考比较正/负速比与自由行星运动/反作用、多级反映惯量与稳定 ID 排序、RL 电机/热以及反应气缸等效,还有解析约化/直接换挡捕获与热。一个约束振荡器展示二阶收敛与能量守恒。在已接受的换挡前缀之后的完整回滚、取消、分支独立性、精确批量回放与零分配均被检查;分配覆盖包括带可变因子的内部捕获。秩、初始转速、端口、速比与不支持参数的诊断是显式的。

两个资产组覆盖三端口拓扑、每一个回放边界、畸形计数、缺失/重复/错误种类记录、无效行星架以及降级的齿轮尝试。一份真实的 v7 点火离合器夹具在升级后保持指纹 `197be44884deee90` 与最终哈希 `28bf5335d8e35cde`。更早夹具与无齿轮模型保持不变。两个托管集成组增加严格 JSON/智能体契约、修订/取消/分支行为,以及成功执行与通过 KPI 之间的区分。

新的点火行星实验室在交替批量、可移植回放与 MCP 上有 **84 个匹配边界**。其 0.8-second 升挡/降挡实验记录净外部源功 **-56.83157714 J**,在太阳轮/齿圈离合器中产生 **254.52399968 J**,在齿圈制动器中产生 **156.31560557 J**。热节点结束于 **302.05419803 K**;曲轴/负载转速为 **76.81548837 / 7.31576080 rad/s**,齿圈被保持。最终能量残差为 **2.51020538e-10 J**。指纹为 `6703f00c995e6b62`;最终哈希为 `b328de221532fbae`。源/报告为 `assets/labs/fired-planetary.power.json` 与 `artifacts/reports/fired-planetary.json`。参数仍为合成且 `unverified`。禁用换挡时序会去掉太阳轮/齿圈离合器热,并改变负载运动。

Studio 有示意的三端口行星与最终传动视图,以及已准备的导入、换挡回放、重置与清理测试。`POWER_UNITY_EDITOR` 未设置:不声称 Editor/Play/IL2CPP 证据。完整 DCT/AT 拓扑、变矩器、液压、ECU/TCU、剩余发动机行为、实测车辆标定与发布验收仍未完成。

## 2026-09-22:独立理想齿轮与行星参考

为恒定外部扭矩增加不可变的 `IdealGearPair` 与 `SimplePlanetaryGear` 原语。结果暴露构件转速、位移、反作用扭矩、功、动能变化与残差。初始转速必须满足约束;不推断有限滑差同步。参见[方程、符号与界限](IDEAL_GEARS.zh-CN.md)。

完整串行命令在 Linux x64 上以缓存的 SDK 10.0.400/运行时 10.0.11 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **118/118** 项托管 Core/应用检查,以及 **94/94** 项在 .NET 10 上托管运行的 Core/Assets Standard 程序集检查;八个新组对照每个 Core 目标运行。
- **11/11** 组真实子服务器 MCP,**16/16** 组 Zig 与 **6/6** 项 Python ABI 测试。全部 **176** 个历史基线值精确匹配;源码审计未发现 C/C++ 或 Lua 实现文件。
- Release 构建零警告/错误。日志:`artifacts/reports/ideal-gear-reference-verify.log`。

新检查覆盖正/负齿速比、反映惯量、逐构件冲量平衡、零反作用功率、独立行星约束力动力学、三种保持构件条件以及太阳轮/齿圈直接驱动。保持与锁止载荷是显式的。恒定载荷结果与分段区间匹配,包括转速反向。正弦载荷的中点采样对照独立积分收敛,两个原语在每次区间减半时误差大约按四倍下降。

确定性扫描包括 **每个参考 2,500 个案例**。**每个原语 10,000 次求值**不分配托管内存;独立的并发调用方只共享不可变参数。无效值、不相容的初始转速、构造函数条件数、算术溢出以及有限力抵消误差都会拒绝,且不产生部分结果。一个高速比回归保留物理上所需的小反作用,而不是因几乎相等的扭矩相减而丢失它。

图求解器与资产 v7 语义未改动;既有实验室、可移植与 MCP 回放检查仍然通过。这些原语还不是耦合的变速器组件、智能体工具、换挡仿真或标定模型。实际 Unity Editor/Play/IL2CPP 验证仍待完成,发动机其余部分、DCT/AT、液压、控制以及完整标定车辆目标亦然。

## 2026-09-22:耦合离合器与点火发动机负载积分

离合器静态/动摩擦反作用现在共享机电/气缸求解,带有界的内部捕获/反向事件与摩擦热导向。相位、平均输出与补偿热具事务性并被哈希。JSON/schema、CLI/MCP、资产 v7 与 Studio 消费同一组件;v1–v6 读取器仍受支持。参见[方程与显式数值界限](CLUTCH_NETWORK.zh-CN.md)。

完整串行命令在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **110/110** 项托管 Core/应用检查。
- **86/86** 项在 .NET 10 上托管运行的 Core/Assets Standard 程序集检查。
- **11/11** 组真实子进程 MCP 集成。
- **16/16** 组 Zig 与 **6/6** 项 Python ABI 测试;全部 **176** 个历史值精确匹配。源码审计未发现 C/C++ 或 Lua 实现文件。
- Release 构建报告零警告与错误。本地日志为 `artifacts/reports/clutch-integration-verify.log`。

新的物理证据把图与精确恒定载荷 `ClutchPair` 作比较,覆盖内部接合与反向、正/负速比以及两个热去向。锁止的电机/电流以及反应气缸压力/燃油轨迹与惯量解析合并的分开模型匹配。一个弹簧/制动振荡器通过三次反向与第四个转折点的最终捕获,匹配分段正弦运动;把节拍减半使误差下降超过 3.7x。三离合器回路执行冗余约束与同时接合,运动与能量守恒。静态释放要求饱和;根求解残量不能制造虚假的第二次反向。

在已接受的加热/捕获前缀和稍后的数值过载之后,检查完整的多节拍回滚。定时回放、取消、分支独立性、不可变所有权与零分配予以保留。分配检查包括重复的内部反向事件,执行候选副本与可变因子。这些测试支持所记录的求解器范围,不是任意大节拍的混合精度。

新的 `fired-clutch` 实验室在交替批量、可移植回放与 MCP 上有 67 个精确匹配的报告边界。其 0.6-second 报告记录净导出外部功 96.74607609 J,包括负载与气缸背压,离合器热 191.55570747 J,最终发动机/负载转速 68.58488546 rad/s,以及最终能量残差 1.79e-10 J。其指纹为 `197be44884deee90`,最终状态哈希 `28bf5335d8e35cde`。离合器热节点达到 300.95777854 K。源与结果为 `assets/labs/fired-clutch.power.json` 与 `artifacts/reports/fired-clutch.json`;参数仍为合成且 `unverified`。

资产 v7 往返容量与通道,拒绝畸形/缺失/重复扩展与无效降级,并保留一份真实 v6 点火气缸夹具的摘要、指纹与升级回放。更早模型哈希保持不变。严格 JSON/智能体检查保留可操作错误、输入/修订原子性,以及成功执行、通过 KPI 与实测标定之间的区分。

Studio 的离合器片、命名相位输出与导入/生命周期测试已准备。`POWER_UNITY_EDITOR` 仍未设置:Editor、渲染、Play Mode 与 IL2CPP 仍未验证。DCT/AT 拓扑、行星组、液力变矩器、液压、控制、完整发动机行为以及标定车辆样本仍未完成。

## 2026-09-22:托管干式离合器定律与恒定载荷参考

增加 `DryClutch`,一条不可变的静态/动摩擦扭矩容量定律,以及 `ClutchPair`,一个精确恒定载荷的双惯量或接地制动参考。滑差为零的事件在区间内部求解,随后是约束运动或反向。结果暴露运动、角前进量、反作用模式、冲量、热、外部功与能量变化。参见[方程、API 与实现边界](CLUTCH_PHYSICS.zh-CN.md)。

串行命令在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **99/99** 项托管 Core/应用检查,以及 **77/77** 项在 .NET 10 上托管运行的 Standard 程序集检查,包括两个目标中相同的十个新离合器组。
- **10/10** 组真实子进程 MCP 集成。
- **16/16** 组 Zig 与 **6/6** 项 Python ABI 测试。全部 **176** 个历史数值精确匹配。源码审计发现零个 C/C++ 或 Lua 实现文件。
- Release 构建报告零警告与错误。完整输出本地保留于 `artifacts/reports/clutch-kernel-verify.log`。

物理证据覆盖解析接合、精确静态载荷分配、脱离、反向、端点事件、部分接合、接地制动以及带符号齿速比。测试独立检查动量、积分外部功与绝对动能,而不是只比较实现自身的能量计数器。一对惯量为 0.2 与 0.8 kg m2、初始转速 100 与 0 rad/s、滑摩容量 10 Nm 的离合器,在 1.6 s 后于 20 rad/s 同步,产生 800 J 热。

恒定载荷解在切过混合事件的区间划分之间一致。中点冻结的正弦载荷对照独立速度、角度与热积分,每次减半收敛超过 3.8x,所测 SI 输出中最细的最大误差低于 2e-5。一次确定性的 2,000 案例范围扫描检查守恒与重复求值。它发现并修复了反向期间滑摩持续时间多计一个 ulp 的问题。无效数据以及算术/事件求解失败不发布部分结果。预热后的隔离测量路径对 10,000 个区间记录零分配。

这是一个独立的 Core 物理原语,**还不是已编译的图组件**。轴/电机/气缸耦合、多离合器约束、热导向、事务性混合状态、JSON/资产/MCP 表示以及 Studio 集成仍待完成。既有图指纹、七个实验室实验与资产 v6 语义保持不变。它们先前的燃烧证据保留在下面。

`POWER_UNITY_EDITOR` 仍未设置。这些 Standard 程序集测试不能确立实际的 Unity 导入、Play Mode 或 IL2CPP 行为。全部车辆参数仍为 `unverified`;这一新原语并不完成变速器、控制或标定动力总成。

## 2026-09-22:预混燃烧、输运反应物与点火负载功

为气体节点与显式储源分数增加可选的燃油/新鲜空气/产物跟踪,以及一个以曲轴为参考的 `premixed_combustion` 组件。预设 Wiebe 危险率消耗限制反应物,存储不可逆曲轴历史,并把化学能转换为热能。热预览参与守恒曲轴功。参见[模型、方程与局限](PREMIXED_COMBUSTION.zh-CN.md)。

完整串行验证在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **89/89** 项托管 Core/应用检查。
- **67/67** 项在 .NET 10 上托管运行的 Core/Assets Standard 程序集检查。
- **10/10** 组真实子进程 MCP 集成。
- **16/16** 组 Zig 与 **6/6** 项 Python ABI 测试,包括两个原生宿主。
- 全部 **176** 个历史原生值精确匹配;发现零个 C/C++ 或 Lua 源文件。Release 构建报告零警告与错误。

新的物理证据包括:

- 通过显式循环、负相位与循环回绕的解析 Wiebe 暴露。封闭容器的燃油、新鲜空气消耗、热与温度,对稀、浓、无燃油与无空气充量匹配限制反应物的封闭形式解。质量以及热加化学的总能量独立于热计数器接受检查。
- 封闭网络组分守恒以及储源充入/排出在任一流动方向携带上游组成与化学焓。一个质量恒定、温度恒定、临界流入/流出平衡的容器,即使每个外层节拍有超过一次容器周转,混合替换仍在质量分数的 2e-5 以内匹配指数规律。当净质量与热能速率本身不能提供有用的示踪时间步时,这执行流出界限。
- 一个独立编写的反应气缸 RK4 参考积分曲轴运动、质量、热能、燃油与新鲜空气,并带临界排出。其 1 与 0.5 microsecond 解的归一化差异小于 1e-9。100、50 与 12.5 microseconds 的 Core 节拍使最大归一化误差下降超过 2.8x,然后是 8x,最细者低于 1e-4。这是无壁面的二阶证据;壁面耦合仍为一阶。
- 共享或轴耦合曲轴上的多个反应气缸守恒总能量与组分,包括加热值与化学计量比不同的隔离混合物。停止、反向与折返不能重复放热;禁用一次燃烧会跳过向前暴露,而不会在以后补上。到访过的最大曲轴转角可作为 `burn_frontier_angle` 观测。
- 部分反应之后失败的定时扭矩变更会回滚组分状态、角度历史与补偿账本。取消、调用方批量独立性、分支隔离、欠分辨燃烧拒绝/恢复以及零步进/快照分配对照两个程序集通过。严格组成、所有权、单位以及扩展的 64 状态预算接受检查。

[点火气缸实验室](../assets/labs/fired-cylinder.power.json) 以指纹 `a10f880d74494677` 与 **63** 个匹配报告边界通过其 KPI。JSON/CLI、MCP 与解码后的资产 v6 在每个边界的每个通道上一致,包括报告时刻之间的两个负载事件。0.6-second 运行记录净外部源功 **-369.98 J**,反应消耗 **3.265e-5 kg** 燃油并释放 **1436.67 J**。最终净边界燃油能量为 **1785.07 J**,腔室内也仍有燃油;这些瞬态数字不是稳态效率或燃油经济性声称。禁用燃烧会去掉放热,并在相同负载下产生明显更低的曲轴转速。

最终能量残差大约为 **-2.11e-9 J**,总质量残差 **-1.25e-18 kg**,燃油残差 **2.03e-20 kg**,新鲜空气残差 **1.41e-18 kg**。采样压力峰值大约为 **2.08 MPa**,温度 **1761 K**。这些是合成模型输出;10 ms 报告采样不能确立连续的压力/温度峰值。

资产 v6 保留 v1–v5 读取器。新测试保留模型/混合物/燃烧定义与回放,拒绝错误/缺失/重复扩展语义与畸形计数,并检查一份真实的变更前 v5 夹具的摘要、指纹与升级回放。[夹具溯源](../tests/Power.Tests/Fixtures/README.md) 记录其未提交的源检查点,而不声称已发布的提交。既有非反应指纹保持不变。智能体测试覆盖结构化校验、无效输入与不改变修订的取消、过期写入、分支独立性、过滤后的燃油/热输出、更小节拍恢复,以及成功执行与失败 KPI 之间的区分。

Draft 2020-12 schema 与全部 **七** 个实验室通过 Python `jsonschema`。八个畸形组成/燃烧形状被拒绝,包括缺失分数、未知组分、错误单位、无效分数、缺失燃烧参数以及错放/空的储源分数。编译器检查分开强制分数之和与连通混合物兼容性。本地证据在 `artifacts/reports/combustion-verify.log` 与 `artifacts/reports/fired-cylinder.json`。

Unity 导入与 Play Mode 测试现在包括放热标记、重置与完整点火示例回放。**它们尚未在编辑器中运行**:`POWER_UNITY_EDITOR` 未设置。不从 Standard 程序集测试推断渲染、Mono/IL2CPP 或 Player 声称。恒定 R/gamma、预设燃烧与向前前沿策略是显式界限;燃油计量、点火控制、预测化学、详细进/排气、机械损耗、变速器、控制以及标定车辆样本仍未完成。

## 2026-09-22:曲轴转角气门定时与变速拖动

在气体节流上增加可选的 `valve_timing`,带显式 360/720 度循环、开启/持续角度、峰值输入与有效开度输出。型线跟随实际曲轴转角,穿过加速、停止、反向与相位回绕。欠分辨的凸角拒绝完整批量。参见[方程、界限与范围](VALVE_TIMING.zh-CN.md)。

完整串行命令在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **76/76** 项托管 Core/应用检查。
- 对照在 .NET 10 上托管的 Core/Assets .NET Standard 2.1 程序集的 **57/57** 项检查。
- **9/9** 组真实子进程 MCP 集成。
- **16/16** 组 Zig 与 **6/6** 项 Python ABI 测试,两个原生宿主均已执行。
- 全部 **176** 个历史原生值精确匹配;源码审计发现零个 C/C++ 或 Lua 文件。Release 构建报告零警告与错误。

额外物理证据:

- 带独立积分的正弦平方气门暴露的封闭形式绝热临界放气,在 +40 与 -40 rad/s,测试跨循环回绕的定时到流动耦合。把节拍从 1 ms 细化到 0.5 ms,相对质量误差下降超过 2.8x;0.125 ms 再下降超过 8x,到低于 1e-7。能量/质量账本分开检查。
- 一个独立的运动气缸 RK4 参考包括曲轴压力功、临界流动与一个窄定时凸角。轨迹穿过两个凸角边界。把参考步长从 1 减半到 0.5 microseconds,归一化结果变化小于 1e-10。200、100 与 25 microseconds 的 Core 节拍使误差下降超过 2.8x,然后是 8x,最细误差低于 1e-6。无壁面二阶证据不改变所记录的一阶壁面耦合。
- 精确恒定扭矩运动学检查减速/反向期间的开启;静止与禁用的气门保留其已记录行为。一个端点关闭、跨过整段窄凸角的节拍必须失败并回滚。减小节拍才能分辨其流动。
- 取消、失败的时序、调用方批量独立性、分支隔离、畸形定时参数以及零分配步进/快照对照两个程序集通过。

[曲轴定时实验室](../assets/labs/crank-timed-cylinder.power.json) 以指纹 `38f0437eac4def69` 与 **63** 个匹配报告边界通过全部 KPI。JSON/CLI、MCP 与解码后的资产 v5 在每个边界一致,包括报告时刻之间的两个扭矩事件。最终能量残差大约为 **8.53e-10 J**,质量残差为 **-2.87e-18 kg**。采样曲轴转速范围为 **53.25 到 63.34 rad/s**,同时开度对照曲轴转角独立检查。这些是合成参数的数值检查,不是标定。

资产 v5 保留 v1–v4 读取器。测试拒绝畸形计数、重复/错误定时记录与被移除的定时语义,并验证一份真实的变更前 v4 夹具及其原始摘要、指纹与升级回放。夹具溯源记录[在夹具说明中](../tests/Power.Tests/Fixtures/README.md)。先前模型指纹保持不变。MCP 测试还在无效峰值输入时保留状态/修订,应用检查区分成功执行与失败 KPI,并通过以更小节拍重建来演示从窄凸角运行时失败中恢复。

Draft 2020-12 schema 与全部 **六** 份实验室文档通过 Python `jsonschema`。六个畸形定时形状被拒绝,包括缺字段、多余型线字段、错误单位、无效组件放置以及空定时。编译器测试分开覆盖循环/范围与拓扑限制。

证据是本地 Linux 执行,记录在 `artifacts/reports/valve-timing-verify.log` 与 `artifacts/reports/crank-timed-cylinder.json`。新的 Unity 导入/Play 测试检查定时标记、重置与回放,但 **尚未在编辑器中运行**:`POWER_UNITY_EDITOR` 未设置。不从托管检查推断 Editor、渲染、Mono/IL2CPP 或桌面 Player 结果。燃烧、完整发动机行为、变速器、控制以及标定车辆样本仍未完成;全部研究参数仍为 `unverified`。

## 2026-09-22:运动气缸换气与守恒曲轴功

增加 `gas_cylinder`,一个连接旋转曲轴与具有独立质量/内能的气室的几何组件。初始体积由曲轴位置与几何导出;含糊的体积/所有权被拒绝。换气、曲轴功与壁面转移贯穿整批回滚、分支与取消。相同定义被 JSON/CLI/MCP 与可移植资产 v4 接受,并保留 v1/v2/v3 读取器。参见[方程与契约](MOVING_CYLINDER.zh-CN.md)。

完整串行验证在 Linux x64 上以缓存的 .NET SDK 10.0.400/运行时 10.0.11 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **68/68** 项托管 Core/应用检查。
- 对照在 .NET 10 上托管的 Core/Assets .NET Standard 2.1 程序集的 **51/51** 项检查。
- **8/8** 组真实子进程 MCP 集成。
- **16/16** 组 Zig 与 **6/6** 项 Python ABI 测试,两个原生宿主均已执行。
- 全部 **176** 个原始原生基线值精确匹配;源清单包含零个 C/C++ 与 Lua 文件。Release 构建报告零警告与错误。

新的物理检查覆盖:

- 正向/反向旋转、死点与极小节拍期间,关闭气门与封闭气缸基准一致;质量恒定且能量守恒。
- 打开的临界流动运动与一份独立编写的质量、能量与曲轴 ODE 的 RK4 积分比较。其几何与流动方程不调用受测的 Core 辅助函数。把参考时间步从 1 减半到 0.5 microseconds,归一化结果变化小于 1e-10。把 Core 节拍从 200 减到 100 microseconds,平滑流动误差下降超过 3x;25 microseconds 再下降超过 10x,并保持低于 1e-6 相对值。
- 壁面耦合细化分开评估为一阶:同样的细化分别使误差下降超过 1.7x 与 3x,最细误差低于 1e-5 相对值。
- 共享/耦合曲轴、混合的封闭与打开气缸、气体链、壁面热以及完整能量/质量账本。失败的定时扭矩变更恢复全部更早节拍与输入;取消、分支隔离以及零步进/快照分配通过。

新的拖动实验室指纹为 `dd62971021fa06e6`,有 **28** 个回放边界,JSON 实验报告、解码资产与实际 MCP 导出之间全部相同。它明确地在腔室运动时吸入并排出气体。最终能量残差为 `2.9882230023758893e-10 J`;质量残差为 `1.463672932855431e-18 kg`。这些是合成参数的数值守恒观测,不是标定。先前四份实验室报告保留其指纹并通过回放/KPI。

可移植覆盖包括混合的旧/新气缸记录、精确几何往返、错误类型/重复/缺失扩展、无效计数,以及拒绝旧版本下的运动气缸记录。保存的 v3 固定体积夹具在 v4 重新编码后保留指纹 `eeb18a7f1dc76175` 与回放。夹具源/摘要溯源记录在[夹具](../tests/Power.Tests/Fixtures/README.md)。

Draft 2020-12 schema 与全部五个实验室通过 Python `jsonschema`;六份畸形运动气缸文档被拒绝。智能体测试覆盖几何错误、腔室所有权、不改变修订/状态的有界非线性失败以及恢复。日志为 `artifacts/reports/moving-cylinder-verify.log` 与 `artifacts/reports/moving-cylinder-schema.log`;实验为 `artifacts/reports/moving-cylinder.json`。

Unity 运动活塞/导入/Play 测试已准备但未执行:`POWER_UNITY_EDITOR` 未设置。Unity Editor/Play/渲染、Mono/IL2CPP、Player 打包以及这一增量的 Windows/macOS 执行仍未验证。按时间定时的节流开启并不实现曲轴转角气门定时。燃烧、完整发动机循环行为、变速器、控制以及标定车辆样本仍未完成;完整 Power! 目标尚未完成。


## 2026-09-22:有限气体网络的 JSON、资产与智能体集成

变更前的 Core 检查点 `69bc1c4` 已验证:**53/53 项托管、41/41 项 Standard 程序集与 6/6 组 MCP**。这一增量不改变既有求解器方程、指纹构造与物理界限。

随后完整串行验证在 Linux x64 上使用缓存的锁定 .NET SDK 10.0.400 与 Zig 0.15.2 通过:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **60/60** 项 .NET 10 Core/应用检查。
- 对照 .NET Standard 2.1 Core/Assets 程序集、在 .NET 10 上托管的 **45/45** 项检查。
- 对照真实子服务器的 **7/7** 组 MCP 集成。
- **16/16** 组原生 Zig 与 **6/6** 项 Python ABI 测试;两个原生宿主均已执行。
- 全部 **176** 个原始原生基线值精确匹配;零个 C/C++ 与 Lua 文件。
- Release 编译:**零警告与零错误**。

四份实验室报告通过 KPI 与回放:电—热(11 个边界)、热网络(11)、封闭气缸(21)与气体网络(14)。气体文档编译到与独立组装的 Core 定义相同的指纹:`eeb18a7f1dc76175`。JSON 报告、解码后的 v3 回放与实际 MCP 导出在每个气体报告边界一致,包括采样边界之间的阀门事件。质量与能量残差检查分别使用 1e-14 kg 与 1e-6 J 的绝对界限;测试还从腔室与壁面状态重建储源能量交换。

可移植检查包括混合气体/气缸/热拓扑、非默认气体组成、非 SI 单位、所有权、时序界限、取消以及带事件游标回滚的批中失败。正确重新哈希但无效的文件覆盖计数、缺失/重复/错误类型扩展记录、旧版本气体拒绝以及过期指纹。真实 v1 与气缸 v2 夹具在 v3 重新编码后保留其原始指纹与回放行为;v2 夹具的源提交与哈希记录在[夹具](../tests/Power.Tests/Fixtures/README.md)。

智能体检查覆盖可发现性、初始/定时开度界限、无效输入原子性、修订冲突、取消、分支独立性,以及成功调用与失败 KPI 之间的区分。另外,Python `jsonschema` 校验了已发布的 Draft 2020-12 schema、全部四份实验室文档与一个固定开度变体,并拒绝了十二个畸形气体文档案例。

日志:`artifacts/reports/gas-integration-baseline.log`、`artifacts/reports/gas-integration-verify.log` 与 `artifacts/reports/gas-integration-schema.log`。报告与生成的 Unity 资产仍是可复现的构建产物,而不是源夹具。

`POWER_UNITY_EDITOR` 未设置。气体示意视图、导入测试与 Play Mode 生命周期/回放测试已准备,但 **未在 Unity 中执行**。Editor/Play/渲染、Mono/IL2CPP、Player 打包以及这一增量的 Windows/macOS 执行仍未验证。完整发动机循环物理、变速器、控制与车辆标定仍未完成;样本参数保持 `unverified`。

## 2026-09-19:Python 工具链退役,原生验证迁入 C#

仓库不再包含 Python。`tools/Install Zig.py`、`tools/VerifyNative.py`、`legacy/native/tools/model_lab.py` 及其测试被移植到 C#,并并入单文件 `tools/Build.cs` 构建工具(.NET 10 基于文件的应用允许一个源文件)。ctypes 宿主变为 P/Invoke。外部 ABI 消费者属性未改动。Zig 安装器在 Windows 上使用内置 ZIP 提取器,并把 `tar.xz` 平台委托给系统 `tar`。CI 与文档在同一次变更中更新。

Windows x64 上的本地串行验证(`install-zig` + `native-verify`):

- 源码审计:0 个 C/C++ 文件,0 个 Lua 文件,35 个 Zig 源文件,38 条迁移清单记录。
- 完整 `verify`(Windows x64,本地,串行):53/53 项托管检查,41/41 项 .NET Standard 程序集检查,6/6 组 MCP 集成,16/16 项原生 Zig 测试。`power_host` 与 `power_model_host` 运行。
- 6/6 项移植后的 C# ABI 测试通过,包括清理 70 个失败的编译槽、拒绝 15 处文档变更,以及失败 KPI 退出码 2。
- 基线比较:**176/176** 个原始 C 基线值精确匹配(最大绝对误差 0.0)。

## 2026-09-14:已编译气体网络核心检查点

通过 `4a81716` 及其未完成的 Core 集成收回 WSL 工作。检查点现在编译纯气体与混合气体/热网络,校验组成与开度范围,并把质量/内能状态与储源账本纳入快照、哈希、分支与整批回滚。一个守恒阶段限制器防止孤立的均衡对穿过平衡振荡。未改动的封闭气缸与线性模型保留其先前指纹与回放行为。

在 Linux x64 上使用锁定的缓存 .NET SDK 10.0.400 进行串行验证:

- **53/53** 项 .NET 10 Core/应用检查。
- 在 .NET 10 上对照 .NET Standard 2.1 Core/Assets 程序集的 **41/41** 项检查。
- 对照真实子服务器的 **6/6** 组 MCP 集成。
- 既有电—热、热与气缸实验回放报告通过。
- 原生 Zig 组与六项 Python ABI 测试通过;全部 **176** 个原始基线值精确匹配。源码审计:零个 C/C++ 文件与零个 Lua 文件。

气体专门证据包括临界/亚临界喷嘴物理、解析容器放气与细化、储源充入焓、反向流动、封闭网络质量与能量守恒、有限时间解析壁面交换、关闭气门隔离、输入/时序范围拒绝、可观测溢出、批中失败/恢复、分支与批量等效、不可变编译以及零步进/快照分配。测试资产 v1/v2 拒绝,以防止丢弃不受支持的气体字段。

数值方法与剩余范围见 [GAS_NETWORK.zh-CN.md](GAS_NETWORK.zh-CN.md)。这一检查点有本地 Linux 证据;当前 Windows/macOS CI 状态必须从其提交的工作流读取。Unity Editor/Play/IL2CPP 与标定车辆行为仍未验证。下面更早的独立记录描述先前的提交。

## 2026-09-14:换气物理(独立)

把换气增量的第一片作为 **仅物理** 加入:`IdealGas`、`GasVolumeState` 与 `Orifice`,位于 `src/Power.Core/GasExchange.cs`。有限体积现在把质量与内能作为独立状态携带,孔口在两个方向实现标准等熵喷嘴关系,带流量系数与无量纲开度分数。`Numeric.Expm1` 与 `Numeric.Log1p` 移出 `CylinderPhysics` 并共享;实现未改动,每一个既有气缸状态哈希、模型指纹与回放边界仍然匹配。

**没有节点种类、组件种类、通道、schema 字段或资产版本改变。** 模型文档仍然不能包含有限气体体积,CLI、MCP 与 Unity 表面未被触及。所提议的、带后向欧拉流动的分裂方法仍未验证且未被采用。方程、数值界限以及未落地的完整契约清单见[换气](GAS_EXCHANGE.zh-CN.md)。

`tests/Power.Tests/GasChecks.cs` 中的六项新解析检查,每一项都对照独立封闭形式编写,而不是对照已记录输出:gamma 属于 {1.1, 1.3, 1.4, 5/3} 时的临界连续性与流函数单调性;对照 NASA 可压缩质量流量关系的 54 个喷嘴案例;孔口契约,包括精确反向流动反对称、关闭气门隔离与被拒绝状态;绝热容器放气对照解析等熵解到 1e-9 相对值;储源充入恒等式 dU = cp*T_supply*dm,以及抽空容器极限 T -> gamma*T_supply;封闭双体积守恒到质量 1e-14 相对值与能量 1e-12,并伴随压力均衡。

完整串行 `dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify` 在 Linux x64 上以缓存的锁定 .NET SDK 10.0.400 与 Zig 0.15.2 通过:**44/44 项托管检查**(本次变更前为 38),**26/26 项对照面向 Unity 的 .NET Standard 2.1 程序集的检查**,**6/6 组 MCP 进程**,三份实验报告分别有 11、11 与 21 个回放边界,**16/16 组原生 Zig** 以及 Python 外部 ABI 测试。两个 Zig 宿主都对照实际共享库运行,源码审计报告 `c_source_files: 0` 与 `lua_files: 0`,全部 **176 个基线值与原始 C 二进制精确匹配**(最大绝对误差 0.0)。日志为 `artifacts/reports/gas-exchange-verify.log`。

这次变更没有在 Windows 与 macOS 上执行,Unity Editor、Play Mode、渲染与 IL2CPP 验证仍如先前一样待完成。样本参数仍为 `unverified`。

## 2026-09-11:Lua 打包清理

移除剩余的 LuaInstaller 启动器及其过时的打包 README。该启动器依赖从未实现的 `power_native` 桥,并且没有活动的构建或运行时调用方。原始路径与 SHA-256 哈希保存在[迁移清单](../legacy/native/migration-manifest.json)中,并与其所记录源修订处的文件匹配。历史设计文档保留其溯源;其中的 Lua 提议已退役。

源码审计现在在 C/C++ 源码与头文件之外,还拒绝 Lua 源码、字节码和包,并报告 `lua_files: 0`。临时未跟踪的 `.lua`、`.luau`、`.luac`、`.rockspec`、`.rock` 以及大写 `.LUA` 探针各自产生失败退出状态和标识该文件的结构化错误;干净树随后通过。

完整串行 `dotnet run --file tools/Build.cs -- verify` 在 Linux x64 上通过:**38/38 项托管、26/26 项 .NET Standard 程序集、6/6 组 MCP、16/16 项 Zig 与 6/6 项 Python ABI 检查**。两个原生宿主都运行,全部 176 个基线值精确匹配。日志为 `artifacts/reports/lua-removal-verify.log`。Core 行为、样本证据与许可文件未改动。没有运行 Unity Editor。

## 2026-09-11:原生 Zig 迁移

所有者于 2026-09-10 恢复原生语言迁移。全部 **26 个 C 实现/测试/宿主文件与 12 个头文件** 被 Zig 替换。[迁移清单](../legacy/native/migration-manifest.json) 记录原始 Git 修订、文件路径与 SHA-256 哈希。仓库源清单中不再有 C/C++ 源码或头文件;根验证命令强制该约束。许可/例外文件与样本证据予以保留。

完整串行 `dotnet run --file tools/Build.cs -- verify` 在 Linux x64 上使用缓存的锁定 .NET SDK 10.0.400 与 Zig 0.15.2 通过:**38/38 项托管检查,26/26 项对照面向 Unity 的 .NET Standard 2.1 程序集的检查,6/6 组 MCP 进程,16/16 组原生 Zig 与 6/6 项 Python 外部 ABI 测试**。原生套件还在启用安全检查的 Debug 中通过全部 16 组。两个 Zig 宿主都对照实际共享库运行。该库只导出 `pwr_get_api`,并且没有未解析的 ELF 符号。在此宿主上,全部 **11 个电—热采样时刻的 176 个值与原始 C 二进制精确匹配**,模型指纹与通道契约相同。跨工具链夹具比较仍使用显式容差,同一二进制回放必须精确匹配。报告在 `artifacts/reports/zig-migration-verify.log`、`native-verification.json` 与 `native-electrothermal.json`。

ReleaseSafe 库/宿主交叉编译也对 **x86_64 Windows** 与 **aarch64 macOS** 通过。交叉编译不是这些系统上的执行证据。本地日志为 `artifacts/reports/zig-cross-windows.log` 与 `zig-cross-macos.log`。

GitHub Actions 随后在 **Linux x64、Windows x64 与 macOS arm64** 上成功完成实际验证,每一平台都通过全部 **38/38 项托管、26/26 项 .NET Standard 程序集、6/6 组 MCP、16/16 项 Zig 与 6/6 项 Python ABI 检查**。两个共享库宿主在每个平台上运行。全部 176 个原生基线值在三个运行器上精确匹配,其源清单包含零个 C/C++ 源码或头文件。证据:[运行 34549950147](https://github.com/Water-Run/Power/actions/runs/34549950147),代码提交 [`dd3de10`](https://github.com/Water-Run/Power/commit/dd3de10294949c8b2ffb49afc02a9c70b5808c00)。Windows 检出把 Zig 文件固定为 LF;macOS 验证使用 Zig 自带的 Darwin 桩,以避免[原生构建说明](NATIVE_ZIG.zh-CN.md#build-and-maintenance)中所述的较新 Apple SDK 不兼容。完整作业日志本地保留在 `artifacts/reports/zig-ci-34549950147-{linux,windows,macos}.log`,运行元数据在 `zig-ci-34549950147.json`。随后的文档与注释更正不改变可执行代码。

原生套件额外覆盖先前未构建的自动动力总成模块,包括回放、能量记账、欠压与事务回滚,以及并发 SDK 生命周期处理。三个历史测试入口在检查失败时静默返回成功;移植修复了传播,并把发动机的稳态燃烧、限制器与背压场景分开。保留的方程与更正后的实验设置见[迁移说明](NATIVE_ZIG.zh-CN.md)。仅凭原始 CTest 结果是不够的,因为存在那些隐藏失败。

这次迁移并不完成托管发动机/变速器目标,也不确立车辆标定。没有运行 Unity Editor、Play Mode、渲染、Mono 与 IL2CPP。全部样本标定仍为 `unverified`。


## 2026-09-08:封闭气缸增量

串行 `tools/Build.cs verify` 在 Linux x64 上以 SDK 10.0.400 与运行时 10.0.11 通过:**38/38 项托管检查,26/26 项对照实际 .NET Standard 2.1 程序集的检查,以及 6/6 组 MCP 进程集成**。Release 编译报告零警告与错误。日志为 `artifacts/reports/cylinder-verify.log`;全部三份实验室 JSON 文档也使用本地 `jsonschema` 校验器通过已发布的 JSON Schema。

新检查覆盖解析滑块—曲柄几何与导数、理想气体状态恒等式、有与没有背压的 two-second 守恒运行、步长细化下的二阶收敛、反向旋转、极小步与死点、带电气和热组件的共享/耦合曲轴、非线性失败回滚、取消、分支、单位、畸形气缸扩展,以及稳态步进/快照中的零托管分配。一份保留的 v1 夹具能够解码,保留其原始线性指纹,并在 v2 导出后同样回放。

GitHub Actions 在 **Windows、macOS 与 Linux** 上成功重复同一验证,每个平台都是 38/38、26/26 与 6/6 检查,零警告/错误。证据:[运行 34176008291](https://github.com/Water-Run/Power/actions/runs/34176008291),代码提交 [`6209df2`](https://github.com/Water-Run/Power/commit/6209df22876f9928ddc04a1a32845cd7efe087da)。完整作业日志与状态元数据本地保留为 `artifacts/reports/github-actions-34176008291.log` 与 `.json`。随后的文档更新不改变可执行代码。

合成气缸实验通过其最终 KPI,并在 21 个边界上通过 JSON、资产回放与真实 MCP 子服务器精确回放。Linux 结果:指纹 `c64b61efdb827680`,最终转速 `153.00340249454544 rad/s`,压力 `118835.36885412445 Pa`,温度 `315.16234058802814 K`,最终能量残差 `8.7464e-10 J`,最大采样绝对残差 `8.9570e-10 J`。完整报告:`artifacts/reports/sealed-cylinder.json`。这些值确立这一封闭理想气体基准的数值证据,不是发动机标定。

Unity 导入器与 Play 测试现在包括气缸资产与示意活塞运动,但 **未执行**。Unity Editor、Mono、渲染与 IL2CPP 证据仍待完成。活动栈仍为 C#/Unity;未来的 Zig 重写方向在这一增量中不引入原生运行时。

## 暂停检查点:2026-09-08

所有者在气缸增量之后请求收尾并暂停开发。可执行源码仍在已验证的代码提交 `6209df2`;更晚的提交只更新文档。预期的换气扩展未被应用、构建或发布。其[恢复笔记](NEXT_ENGINE_STEP.zh-CN.md)把提议的工作与已实现的能力区分开。这一仅文档检查点不需要进一步构建。只有在明确的所有者指示之后才恢复开发。

## 历史基线:2026-09-07

环境:2026-09-07,Linux x64,.NET SDK 10.0.400,运行时 .NET 10.0.11。所执行的结果是 `tools/Build.cs verify` 输出与生成的报告。

该日期的托管基线:30/30 项核心、资产与智能体检查,19/19 项 Standard 程序集检查,以及 5/5 组 MCP 进程集成通过。Release 构建报告 0 个警告与 0 个错误。活动 MCP 进程发现 12 个工具,并检查输入与输出 schema。成功与错误响应检查了必需的输出字段以及一个兼容的文本结果。原始日志为 `artifacts/reports/managed-verification.log`。

## 当时记录的证据

- Core 与 Assets 都为 `net10.0` 与 `netstandard2.1` 编译。
- 解析检查覆盖恒定扭矩、RL 响应与热平衡。把步长减半检查了二阶机械收敛与一阶热收敛。
- 正负速比检查了广义动量、阻尼热与守恒。再生制动检查了负电流以及源功下降。
- 输入拒绝、稍后节拍溢出、取消前与缓冲容量检查都确认状态与调用方数据没有被部分修改。
- 检查了模型描述所有权、并行独立实例、全状态分支,以及逐节拍相对批量步进的一致性。
- 一个 .NET 线程分配计数器测得,输入、步进与快照组合的核心热路径有 0 次托管分配。该计数不包括编译、报告与 Unity UI。
- 资产编码与解码保留源、模型与事件。损坏的摘要、伪造的计数、错误的格式版本、错误的模型指纹以及额外字节都被拒绝。
- 定时输入覆盖时刻零、批量结束以及展示批量内部的事件。稍后的数值失败回滚整批。当每个节拍都携带输入变更时,资产回放测得 0 次托管分配。取消保留事件游标。
- JSON 报告与导入资产在每个报告边界比较状态哈希与输出值,包括没有落在 20 ms 展示边界上的事件。
- 相同的物理检查加载为 Unity 复制的实际 .NET Standard 2.1 DLL,并检查其目标框架。宿主仍是 .NET 10,因此这并不表明 Mono 或 IL2CPP 通过。
- 智能体检查覆盖结构化字段诊断、过滤快照、会话上限、并发修订冲突、取消、父与子分支隔离、生命周期与紧凑报告。
- 官方 MCP 客户端启动真实服务器子进程,并完成 12 工具发现、输入与输出 schema、错误恢复、会话操作、一次完整实验与资产导出。文件摘要在 Base64 解码后接受检查,导入回放与 MCP 实验的最终状态比较。

默认电—热实验运行 10 seconds,在 5 seconds 降到 4 V,并在 6 seconds 回到 24 V。两种批量大小在 11 个边界上按位一致。典型最终值大约为电机 `29.74182442 rad/s`、负载 `9.91394147 rad/s` 与电机温度 `302.4760663 K`。能量残差阈值为 `1e-5 J`。回放哈希只对同一二进制、运行时与架构比较。跨运行时数字使用容差。

热交换实验使用节点 42/77,没有外部输入,步长 7 ms,并运行 7 seconds。两种批量大小在 11 个边界上一致。最终温度与后向欧拉离散解相差小于 `1e-9 K`,与连续解析解相差小于 `0.004 K`,总能量误差小于 `1e-7 J`。两份报告为 `artifacts/reports/electrothermal.json` 与 `thermal-network.json`。

## 复现

```sh
dotnet run --file tools/Build.cs -- verify
```

这些检查是在 Release 中执行断言的控制台验收程序。它们不依赖空的 `Debug.Assert` 测试。它们不需要 Unity、Python 或原始 C 库。原生验证宿主与 Zig 安装器已于 2026-09-19 移入同一个 .NET 构建工具(C# P/Invoke)。MCP 项目使用官方 NuGet 包,`packages.lock.json` 固定解析。

GitHub Actions 在 Windows、macOS 与 Linux 上完成相同的托管验收:每个平台 30/30、19/19 与 5/5。证据是代码提交 [`aea6136`](https://github.com/Water-Run/Power/commit/aea6136bbdcbeaea91d63836d947637e7eac730e) 与[运行 34087686661](https://github.com/Water-Run/Power/actions/runs/34087686661)。`artifacts/reports/github-actions-34087686661.log` 与 `.json` 本地存储,包含作业输出与最终状态。另有一次本地验收从没有缓存、没有生成程序集的干净源副本运行。其日志为 `github-clean-checkout.log`。

仓库与 CI 证据链接是公开的。开发于 2026-09-08 恢复;下面更早的记录标识它们自己的已验证基线。

GPL 发布更新添加了许可声明,而没有改变可执行源码内容;对照先前提交的比较确认全部 90 处源码/构建编辑只是声明。一次新的串行验证通过 30/30 项托管检查、19/19 项面向 Unity 的程序集检查以及 5/5 组 MCP 集成,构建零警告或错误。其日志为 `artifacts/reports/license-verification.log`。这不增加 Unity Editor 或 Player 验证证据。

## 尚未取得的证据

这一环境没有安装 Unity Editor。没有运行编辑器导入、Edit Mode 与 Play Mode 测试、场景渲染检查以及 IL2CPP 构建。项目、场景、测试与自动化入口已经就位:

```sh
dotnet run --file tools/Build.cs -- unity-test
```

先设置 `POWER_UNITY_EDITOR`。Unity 日志与 XML 结果进入 `artifacts/unity`。Play 测试需要一台能运行图形编辑器并持有有效 Unity 许可的机器。已编写但尚未运行的测试覆盖两个模型资产的 URP 与程序集导入、回放一致、反复启动和停止且不留残余、10-second 参考实验、运行中切换到仅热拓扑、动态节点与输入列表,以及 7 ms 节拍调度。控件、主题、窗口大小与桌面呈现仍需要人去看,三个桌面平台的 Player 构建仍未完成。

发布入口是 `Power.Studio.Editor.ProjectSetup.BuildPlayer`,使用所选桌面目标与 IL2CPP。它需要匹配的 Unity 平台构建模块。还没有已构建或已测试的 Player 包。

当前每一个参数都是合成实验参数。完整的发动机与变速器、车辆标定、排放、声学、实时预算与长时间运行仍需要各自的实现与证据。这些检查不能确立那项工作。
