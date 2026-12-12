# 検証記録

[English](VALIDATION.md) · [简体中文](VALIDATION.zh-CN.md) · [Français](VALIDATION.fr.md) · [Русский](VALIDATION.ru.md) · **日本語** · [한국어](VALIDATION.ko.md) · [Deutsch](VALIDATION.de.md) · [Español](VALIDATION.es.md) · [Italiano](VALIDATION.it.md) · [Português](VALIDATION.pt-BR.md)

## 2026-12-12 · 可変断面ノズル内の燃料滞留時間

固定ノズルには両方向に燃料が流れます。各セルは蒸気質量と、どちらかの端から流入してからの平均滞留時間を記録します。 [形状と滞留時間](RELAXING_FUEL_NOZZLE.ja.md)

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

## 2026-11-17: 相変化緩和燃料ポンプと凍結相計量

`compressible_fuel_chamber` は `relaxing_fuel` 貯槽の体積を制御できます。可逆な軸仕事では蒸気質量分率を固定し、化学緩和はエネルギー保存の独立源項として扱います。`compressible_fuel_nozzle` は `phase_mode` が `frozen` のとき二つの緩和貯槽を結び、全質量、蒸気質量、よどみエンタルピーを輸送します。実際のソレノイド、ばね、ストッパーを備えた物理針弁で開度を計量できます。

`relaxing-fuel-chamber` または `relaxing-pump-needle` を実行します。体積と仕事、実際と平衡の分率、相変化エントロピー、`total_vapor_delivered`、ポート在庫、全体蒸気残差を観測します。純相断熱線、独立した分率固定の圧力積分、微小仕事、可逆サイクル、独立理想蒸気軸 ODE と比較します。有限速度結合の細分化、共有貯槽の源項時間、全収支、取消、ロールバック、分岐、割当、可搬再生、実 MCP は個別に検証し、数値は検証証拠に記録します。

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

質量分率固定のエントロピー関係から体積変化後の圧力と温度を求めます。仕事は液体の冷圧縮エネルギーを含み、小変位では安定した増分関数を使います。同じ離散仕事が軸トルクを与えます。各全体区間で保存型管路・凍結ノズル輸送の前後に各ノードの相変化源項を一度ずつ適用します。区間は管路 CFL と小さいポート在庫の 0.02 比率で制限し、最大 4096 区間です。機械仕事と源項は分離し、結合輸送は一次精度で時間細分化を要します。

パラメータは `unverified` です。両ポートの領域と材料は同一とし、緩和ポートでは平衡通過を拒否します。貯槽の有限緩和は、ゼロ容積ノズル内部の化学変化や滞留時間を解像しません。相間滑り、液体負圧張力、核生成障壁則、噴霧、搬送ガス、燃焼受入室は含みません。移動貯槽は一様混合で平均速度ゼロ、管路内セルは剛体で所有者は一つです。臨界挙動から離れた希薄理想蒸気、宣言された正圧・温度範囲、正の潜熱エンタルピー、分離した共存比体積が必要です。初期蒸気分率は明示的な研究入力です。数値の一致は実測校正や実 Unity 検収を証明しません。

## 2026-11-17: 有限速度の燃料相変化緩和

`relaxing_fuel` ノードは独立した蒸気質量分率を持ちます。液体と蒸気は圧力、温度、速度を共有しますが、化学平衡には明示した有限時間を要します。`relaxing_fuel_duct` は明示セルで質量、運動量、全エネルギー、蒸気質量を輸送します。滞留時間はセル形状と実際の流速から決まります。

`relaxing-fuel-evaporation` または `relaxing-fuel-duct` を実行します。実際と平衡の分率、化学親和力、相変化エントロピー、ポートの蒸気収支、全体の蒸気残差を観測できます。蒸発・凝縮履歴は受理した各刻みの正味源項を符号で分けた値で、微視的な順逆の総流量ではありません。独立指数解、エントロピー微分、凍結音響、剛な平衡極限、時間自己細分化、独立線形音響による格子細分化を確認します。トランザクション、可搬再生、実 MCP は別々に検証し、数値は検証証拠に記録します。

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

保存型 Rusanov 流束で四つの場を輸送します。各グローバル CFL 区間で局所相変化の半ステップ、輸送、半ステップを実行します。共有貯槽の源項は管路数にかかわらず一度だけ適用します。孤立定容状態の源項軌跡は厳密ですが、結合輸送は一次誤差を持ちます。CFL は質量分率凍結時の音速上限を使用し、相変化と管路のエントロピーを個別に検査します。範囲外の状態はバッチ全体をロールバックします。

パラメータは `unverified` です。`initial_vapor_mass_fraction` は [0,1]、緩和時間は 1 ns から一時間までの整数で指定します。材料の温度範囲と正圧範囲を守ります。剛体水平等断面管、単一純擬似流体、液体の熱膨張ゼロ、理想蒸気を仮定します。相間滑り、界面伝熱遅れ、表面張力、噴霧、搬送ガスは含みません。緩和領域とポンプ、ノズル、移動室、燃焼受入室の直接結合は未実装です。保存、再生、細分化は実機妥当性や実 Unity 検収を証明しません。 実流体の臨界領域から離れた希薄蒸気に限り、材料は正の潜熱エンタルピーと分離した共存比体積を維持する必要があります。

## 2026-11-17: 燃料ノズルの平衡相変化輸送

`compressible_fuel_nozzle` の `phase_mode` を `equilibrium` にすると、通過中に瞬時の均質相平衡を仮定します。液体と蒸気は圧力、温度、速度を共有し、等エントロピー線に沿って蒸気分率が変化します。有限貯槽とノズルは同じ圧縮性液体ポテンシャルと理想蒸気基準を使います。`frozen` も独立した仮定として引き続き使えます。

`equilibrium-flashing-nozzle` または `equilibrium-pump-needle` を実行します。`flux_relative_uncertainty` は最後に採用した局所構成則の流束包絡で、平均流量、送出質量、一次時間積分、校正誤差の界ではありません。独立した飽和／エントロピー反転、気体・液体の解析的チョーク、別実装の密な大域探索、エネルギー／エントロピー恒等式、解析蒸気排出の細分化を比較します。在庫、軸／管／ニードル、ロールバック、取消、分岐、割り当て、可搬 asset、実 MCP は別々に検証します。数値と旧境界は検証証拠に残します。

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

平衡音速の二乗が正なので、等エントロピー密度は圧力とともに増え、エンタルピー降下は減ります。この単調性から相境界や複数極値を含む各区間の流束上限を求めます。分枝限定法は標本下限と残存上限の相対幅を 1e-4 以下にします。最大 512 個のスタック区間と 8192 分割です。熱量差の丸め余裕と単調圧力積分の界を用い、最大 256 Riemann 区間、80 回の閉合反復を行います。解決できなければバッチを拒否します。滑らかな内部最大値は音速条件を満たし、相境界最大値は非平滑になり得ます。

パラメータは `unverified` です。純疑似流体、理想蒸気、液体熱膨張ゼロ、共通速度を仮定します。有限の核生成・緩和時間、相間滑り、噴霧、キャリアガス、燃焼受入室は含みません。包絡は宣言した binary64 余裕を用い、方向付き丸めによる形式的区間証明ではありません。臨界遷移付近の喉部分類は流束包絡と併せて読みます。実測妥当性と実 Unity 受入検証は未完了です。

## 2026-11-17: 相分率を凍結した圧縮性燃料ノズル

`compressible_fuel_nozzle` は軸駆動室を含む有限の `compressible_fuel` 貯槽間に一方向の流れを与えます。液体圧縮エネルギーと理想蒸気は貯槽と同じ物性を使います。`phase_mode` を `frozen` と明示し、通過中の蒸気質量分率を一定に保ち、貯槽は再平衡させます。

`compressible-fuel-nozzle` は有限蒸気排出、`compressible-pump-needle` は管供給、軸、一方向入口、電磁ニードルを確認します。累積質量、エンタルピー、噴流運動エネルギー、壁熱、力積、エントロピーを読みます。平均流量と力は完全な刻みを覆い、喉部・出口・分率は最後に採用した通過状態です。厳密液体仕事、気体／液体の解析的チョーク、独立圧力求積、凍結エントロピーと音速微分、密な流束走査、解析的チョーク排出の細分化を比較します。保存、実運動、再生、分岐、取消、ロールバック、割り当て、asset と MCP は別々に検証します。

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

保存的な一次サブステップが同じ質量とエンタルピーを移し、噴流運動エネルギーを流体と壁に配分します。物性状態と対全体のエントロピーを確認します。区間当たり最大 4096 ステップ、候補当たり 64 回の半減、初期移動量は小さい貯槽質量の 0.1 倍以下です。閉鎖判定には最大体積弾性率またはポート圧力の 128 binary64 epsilon 倍の丸め幅を許容し、出力圧力は切り詰めません。失敗はバッチ全体をロールバックします。刻み、在庫、物性範囲、行程、面積を確認してください。

パラメータは `unverified` です。理想蒸気と熱膨張ゼロの圧縮性液体からなる純疑似流体です。理想噴流温度を含む指定温圧範囲を守ってください。凍結通過は過熱液体を保持できますが、実測の核生成や準安定限界は予測しません。有限速度緩和、相間滑り、解像した噴霧、不凝縮キャリアガス、燃焼受入室、実測マップ、実 Unity 受入検証は残っています。保存と再生は機器の妥当性を証明しません。

## 2026-10-26: 軸駆動の圧縮性燃料室

`compressible_fuel_chamber` は回転軸と有限の `compressible_fuel` 貯槽を結びます。軸の運動で容積が変わり、同じ圧力仕事が流体エネルギーと軸トルクを変えます。貯槽は `equilibrium_fuel_duct` と燃料を交換し、平衡フラッシュ蒸発や凝縮を扱えます。

`compressible-fuel-chamber-duct` または `electric-compressible-fuel-duct` を実行します。セル状態に加え、貯槽の質量、容積、圧力、温度、エントロピー、蒸気分率、室のトルク、動力、仕事を読みます。独立した液体仕事と理想蒸気極限、別途反転した平衡等エントロピー線と圧力求積、液体軸 ODE、理想蒸気半離散方程式の RK4 細分化を検証します。保存、電気／歯車／油圧／クラッチ合成、可搬再生、実 MCP、割り当てのない取引は別々に確認します。数値結果は検証証拠に記録します。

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

可動貯槽は半輸送、軸仕事全体、半輸送の順に更新します。輸送は数値拡散を伴う一次精度のままで、対称分割でも次数は上がりません。滑らかな閉液体の軸運動は二次収束します。機械区間の角度増分は 0.25 rad 以下です。CFL、物性境界、完全ロールバック、取消、独立分岐が適用されます。静止ポート／筐体への力積とピストン圧力仕事を分けて扱います。

パラメータは `unverified` です。圧縮性で熱膨張ゼロの液体と理想蒸気からなる平衡純疑似流体、混合室、剛体セルを仮定します。温度・圧力範囲を守ってください。室のバルク運動エネルギーは解かず、逆止弁も自動では付きません。有限速度の核生成、相間滑り、実流体臨界挙動、実測校正、実 Unity 受入検証は残っています。

## 2026-10-23: 圧縮性平衡燃料ダクト

`equilibrium_fuel_duct` は明示的な `compressible_fuel` セル間で質量、運動量、全エネルギーを輸送します。液体は圧縮性、蒸気は理想気体で、両相の圧力、温度、速度は共通です。局所平衡により凝縮とフラッシュ蒸発が生じます。有限の静止貯槽 2 個と有限熱壁が収支を閉じます。

`equilibrium-fuel-condensing-duct` または `equilibrium-fuel-flashing-duct` を実行します。各セルの密度、速度、相分率、音速、温度、エネルギーを取得できます。ポートの質量・エネルギー、壁への力積、全在庫も観測可能です。独立検証は液体圧縮仕事、理想蒸気極限、化学ポテンシャル一致、Clapeyron と Gibbs の関係、エントロピー反転による音速、質量エネルギー反転、保存、有限壁の摩擦を扱います。セル平均の音響誤差は 8、16、24 セルで減少します。完全再生、ロールバック、取消、分岐、割り当てなしのステップ、可搬 asset、実 MCP は別々に検証し、詳細は検証証拠に記録します。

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

保存形 Rusanov フラックスは同じサブステップ状態から全界面を更新します。速度上限は最大絶対速度と物性の音速上限の和です。CFL 制限は最小ポート体積の 0.2 倍を断面積と速度で割った値で、区間当たり最大 4096 サブステップです。輸送と局所的な厳密抵抗減衰は一次分割です。数値拡散は全エントロピー変化に含まれ、報告する摩擦熱とは区別します。静止境界が機械仕事ゼロで貯槽の運動量を受け、流入運動エネルギーは有限貯槽内で内部エネルギーになります。不正状態または丸め誤差を超えるエントロピー減少はバッチ全体を拒否します。刻みを小さくし、物性範囲とセル解像度を確認してください。

パラメータは `unverified` のままです。指定温度・圧力範囲、正の潜エンタルピー、分離した共存比体積、希薄蒸気の条件を守ってください。剛体・等断面・水平管で瞬時均質平衡を仮定します。有限速度の核生成、相間滑り、表面張力、重力、管弾性、実流体の臨界挙動は含みません。一次数値拡散は相変化と音響の前線をぼかします。保存と再生だけでは空間精度や実測機器への妥当性を証明できません。実 Unity の受入検証は未完了です。

## 2026-10-23: 有限液体燃料管路の運動量

`fuel_inertial_pipe` は二つの有限燃料ノードと有限熱壁を接続します。水平剛体管は両容器に加えて独自の液体質量、熱内部エネルギー、運動エネルギーを持ちます。密度一定で温度は完全混合により変化します。ポートと管路全体が液相である必要があり、既存の準静的リンクは別の二相挙動を保ちます。

独立した有限コンプライアンス調和解と非線形運動量・温度 RK4 で精度と一次収束を検査します。熱配分、対エントロピー、逆流、全収支、クラッチ試行区間、無割り当て、巻戻し、取消、独立分岐を確認します。可搬資産と実 MCP が全標本境界を確認します。実測校正や実 Unity 合格ではありません。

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

運動量は中点流量と採用終端圧力を使います。ポートエネルギーと混合は後退オイラーなので連成全体は一次収束です。無摩擦でも終端圧力離散化が振動の一部を数値熱に変えますが、物理摩擦には計上しません。対エントロピーは混合と時間離散化を含みます。ゼロ流量イベントで正逆輸送履歴を分離します。

パラメーターは `unverified` です。材料の温度・圧力範囲と圧力補正した液相安定性を守ります。失敗区間は全て戻り、刻みを減らして供給枯渇・圧力・相を確認します。変密度二相運動量、キャビテーション、音波、重力、移動管形、解像熱前線は含みません。規定燃焼は詳細な化学平衡や反応エントロピー精度を示しません。

## 2026-10-20: 液体入口の運動量参照

`LiquidColumn` は水平剛体管の独立 C# 参照です。断面積、均一速度、液体密度、温度を一定とし、各局所区間の絶対ポート圧力を指定します。線形・二次抵抗は明示した研究入力です。グラフコンポーネントではなく、燃料ネットワークやノズル方程式を変更しません。

独立した無損失加速、線形抵抗の指数解、二次抵抗の双曲正接解で極限を確認します。変動圧力の独立 RK4 は逆流を含む滑らかな二次収束を検証します。受動減衰、定常流、完全エネルギー収支、非負エントロピー、拒否、不変共有、割り当てを両アセンブリで検査します。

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

パラメーターは `unverified` です。最低圧力は呼出側が宣言する液相有効境界で、蒸気圧や NPSH を予測しません。圧縮性、音波、重力、移動形状、熱蓄積、キャビテーション、相間滑り、相緩和は対象外です。二相燃料リンクは準静的のままです。実 Unity 受け入れと実測校正は別です。

## 2026-10-20: 蒸気質量分率を凍結した燃料流出と有限受容室

燃料域ポンプは物理ニードルと凍結蒸気質量分率の流出を介して、有限液体体積の燃焼受容室へ供給します。全在庫に相変化、排除仕事、噴流運動エネルギー、静止壁力積を含みます。

独立したベルヌーイ・理想気体極限、別の混相流束最大化、エネルギー/エントロピー、独立積分したノズル/受容室 ODE で検証します。時間収束は一次です。可搬再生、実 MCP、ロールバック、キャンセル、独立分岐、割り当て検査が統合を確認します。実 Unity Editor/Play/Player/IL2CPP は未検証です。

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

パラメーターは `unverified` です。宣言温度、正の気体体積、希薄蒸気領域を守ります。入口局所慣性、有限速度核生成、相間滑り、解像噴霧、実流体臨界挙動、実測校正を含みません。規定燃焼は化学平衡や反応エントロピーの精度を示しません。入口動特性、点火、吸排気、損失、ECU/TCU 協調へ進みます。

## 2026-10-20: 軸駆動の相変化燃料ポンプ

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しました。新しい燃料ポンプ検証は両アセンブリ対象で実行します。Standard 検証は .NET 10 上でホストされ、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

独立した液体圧力・仕事、理想蒸気断熱線、二相エントロピー反転で閉包を検証します。閉液体の軸運動は二次、相変化を伴う充填・排出は独立反転 RK4 参照に対して一次収束します。入口不足、十分な液体、電動、歯車・油圧・クラッチ組合せ、厳密再生、ロールバック、割当検証で統合を確認します。資産 v33 は幾何を保存し v1-v32 を読みます。実 Unity Editor/Play/Player/IL2CPP は未検証です。

パラメーターは `unverified` です。温度、圧力、分解可能な体積限界は全サイクルで適用します。非圧縮液体、理想擬似成分蒸気、瞬時共通温度平衡、外部ケース圧力ゼロを仮定します。局所入口慣性/NPSH、チョーク流、核生成遅延、弁慣性・ヒステリシス、実混合燃料、実測校正は残ります。物理噴射器接続と受容側の排除体積・運動仕事も別要件です。

- `artifacts/reports/fuel-pump-final-2026-10-20.log`
- `artifacts/reports/fuel-pump-evidence-2026-10-20.json`
- `artifacts/reports/fuel-pump-baseline-2026-10-20.json`
- `artifacts/reports/fuel-pump-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-doc-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-provenance-audit-2026-10-20.json`
- `tests/Power.Tests/Fixtures/equilibrium-fuel-network-v32.powerasset`
- `artifacts/reports/equilibrium-fuel-pump.json`
- `artifacts/reports/electric-equilibrium-fuel-pump.json`

[軸駆動の相変化燃料ポンプ](FUEL_CHAMBER_PUMP.ja.md)


## 2026-10-20: 相平衡燃料輸送ネットワーク

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しました。新しい燃料ネットワーク検証は両アセンブリ対象で実行します。Standard 検証は .NET 10 上でホストされ、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

実験は共存への液体排出、逆流、開度変更、有限壁と機電系の熱結合を扱います。独立した液体圧力指数解、同時二相質量・エンタルピー・熱 ODE、熱駆動逆流、クラッチ試行捕捉で精度と組合せを検証します。資産と実 MCP は全サンプル値とハッシュを保持します。資産 v32 は物性を保持し v1-v31 を読みます。実 Unity Editor/Play/Player/IL2CPP は未検証です。

構成則の物性・分解可能な壁変形限界が引き続き適用されます。パラメーターは `unverified` です。ポンプ充填と軸仕事、噴射器接続、局所慣性、チョーク流、核生成遅延、相間滑り、実混合物測定は別途必要です。既存のポンプ供給噴射レールは接続実装まで分離液体経路を使います。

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

[相平衡燃料輸送ネットワーク](EQUILIBRIUM_FUEL_NETWORK.ja.md)


## 2026-10-20: 弾性燃料容積の参照モデル

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しました。新しい構成則検証は両アセンブリ対象で実行します。Standard 検証は .NET 10 上でホストされ、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

化学ポテンシャル、Clapeyron 勾配、熱量・エントロピー導関数、弾性蓄積を含む Gibbs 関係を比較します。独立した拘束付きエントロピー最大化は飽和ソルバーを使いません。剛体容器、理想気体、示量性スケーリングの極限と有限熱浴 RK4 細分化が独立参照です。熱交換は総エネルギーを保存し、総エントロピー非減少で一次収束します。実測燃料妥当性や Unity 検証を意味しません。

純燃料の弾性容器閉包は液体、蒸気、弾性蓄積を伴う共存を解決します。局所構成則参照であり、グラフのポンプとノズル輸送には接続が必要です。

- `artifacts/reports/compliant-volume-verify-2026-10-20.log`
- `artifacts/reports/compliant-volume-evidence-2026-10-20.json`
- `artifacts/reports/compliant-volume-baseline-replays-2026-10-20.json`
- `artifacts/reports/compliant-volume-doc-audit-2026-10-20.json`
- `src/Power.Core/CompliantFuelVolume.cs`
- `tests/Power.Tests/CompliantFuelVolumeChecks.cs`

[弾性燃料容積の参照モデル](COMPLIANT_FUEL_VOLUME.ja.md)


## 2026-10-20: 有限体積燃料タンクの相平衡

必須の直列検証はローカルの Windows x64/.NET 10.0.12 で合格しました。Standard アセンブリ検証は .NET 10 上で実行しており、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

`equilibrium-tank-supply` は逆転、燃料を含む通気と有限加熱壁を検査します。`equilibrium-tank-fired-cylinder` は同じ供給を燃焼エンジンに接続します。独立エントロピー最大化、化学ポテンシャルと熱容量微分、連立 ODE 収束、全収支、再生、ロールバックと割当を検証します。アセット v31 はフラグを保存し v1-v30 を読みます。

- `artifacts/reports/tank-phase-verified-2026-10-20.log`
- `artifacts/reports/tank-phase-evidence-2026-10-20.json`
- `artifacts/reports/tank-phase-baseline-replays-2026-10-20.json`
- `artifacts/reports/tank-phase-schema-audit-2026-10-20.json`
- `artifacts/reports/tank-phase-doc-audit-2026-10-20.json`
- `artifacts/reports/equilibrium-tank-supply.json`
- `artifacts/reports/equilibrium-tank-fired-cylinder.json`
- `tests/Power.Tests/Fixtures/equilibrium-injected-cylinder-v30.powerasset`

ポンプ・伝熱・通気連成例は一次収束を示します。供給の両相は物性温度区間内、総密度は binary64 丸め余裕を含め液体未満に保ちます。一定密度/共通気体物性、瞬時平衡、平面界面は研究近似です。実混合物、表面張力、スロッシング、有限速度、実測較正と実際の Unity Editor/Play/Player/IL2CPP は未検証です。

[TANK_PHASE_EQUILIBRIUM.ja.md](TANK_PHASE_EQUILIBRIUM.ja.md)

## 2026-10-13: 燃料の相平衡と液体供給の境界

必須の直列検証はローカルの Windows x64/.NET 10.0.12 で合格しました。Standard アセンブリ検証は .NET 10 上で実行しており、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

`equilibrium-fuel-cell` は凝縮、通気による蒸発、再凝縮を示します。`equilibrium-injected-cylinder` は通気タンクエンジンに可逆相平衡と供給余裕を加えます。独立したエントロピー最大化、解析的極限、連立 ODE 収束、完全再生、ロールバックと割当を検証します。アセット v30 は物性を保持し v1-v29 を読みます。

圧力比較は binary64 の丸め幅 `64 * epsilon * max(p, p_sat)` のみを許容し、`epsilon = 2^-52` です。表示余裕はクランプしません。これはバルクの飽和検査で、局所圧力損失とポンプ NPSH には流れを解くモデルが必要です。独立検査では断熱フラッシュと有限壁熱交換の総エントロピーが減少しないことも求めます。

- `artifacts/reports/phase-equilibrium-verified-2026-10-13.log`
- `artifacts/reports/phase-equilibrium-evidence-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-baseline-replays-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-doc-audit-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-schema-audit-2026-10-13.json`
- `artifacts/reports/equilibrium-fuel-cell.json`
- `artifacts/reports/equilibrium-injected-cylinder.json`
- `tests/Power.Tests/Fixtures/vented-tank-liquid-cylinder-v29.powerasset`

パラメーターは `unverified` です。実測ガソリン物性、多成分または有限速度の相変化、分解液体押しのけ/噴霧、OEM 較正は提供しません。実際の Unity Editor/Play/Player/IL2CPP 受け入れは未完了です。

[FUEL_PHASE_EQUILIBRIUM.ja.md](FUEL_PHASE_EQUILIBRIUM.ja.md)

## 2026-10-08: タンク形状と有限ヘッドスペース

必須の直列検証はローカルの Windows x64/.NET 10.0.12 で合格しました。Standard アセンブリ検証は .NET 10 上で実行しており、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

`vented-tank-liquid-cylinder` と `vented-tank-needle-cylinder` はタンク 1513、気体 1520、通気入力 960 を使います。アセット v29 は形状を保存し v1-v28 を読みます。解析仕事/導関数、独立 ODE 収束、収支、portable/MCP 再生、ロールバックとゼロ割当ステップに合格しました。

- `artifacts/reports/tank-headspace-closure-2026-10-08.log`
- `artifacts/reports/tank-headspace-evidence-2026-10-08.json`
- `artifacts/reports/tank-headspace-doc-audit-2026-10-08.json`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/vented-tank-liquid-cylinder.json`
- `artifacts/reports/vented-tank-needle-cylinder.json`
- `tests/Power.Tests/Fixtures/recirculating-liquid-cylinder-v28.powerasset`

剛体混合タンク、非圧縮液体と理想気体です。スロッシング/静水圧形状、相平衡、キャビテーション、実測ポンプ/弁マップ、OEM 較正と実際の Unity Editor/Play/Player/IL2CPP は未完成です。パラメーターは `unverified` です。

[TANK_HEADSPACE.ja.md](TANK_HEADSPACE.ja.md)

## 2026-10-08: 完全なラボとコンポーネント検出

必須の直列検証はローカルの Windows x64/.NET 10.0.12 で合格しました。Standard アセンブリ検証は .NET 10 上で実行しており、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

CLI `list-labs`、MCP サンプル、Unity 出力と直列検証は共通カタログを使用します。全ソースを網羅し、公開サンプルは実際の stdio で検証され、公開コンポーネントは完全なモデルスキーマと一致します。全ラボの指紋、ソースハッシュと各サンプル状態ハッシュは基準と一致します。アセット v28 と以前のリーダーは変更していません。

文書監査は全十言語の対応する節、単一の言語切替行と完全なラボ表を確認します。カタログと CLI 応答は `power.laboratory_catalog.v1.schema.json` に準拠します。

- `artifacts/reports/development-review-baseline-2026-10-08.log`
- `artifacts/reports/development-review-final-2026-10-08.log`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/development-review-evidence-2026-10-08.json`
- `artifacts/reports/development-review-catalog-2026-10-08.json`

タンク形状/ヘッドスペース、より完全なエンジン挙動、ECU/TCU 協調、実測較正と実際の Unity 受け入れは未完了です。研究パラメーターは引き続き `unverified` です。

## 2026-10-05: 追跡可能な燃料リリーフ戻り流れ

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しています。Standard アセンブリ検査は .NET 10 で実行し、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

独立リリーフ減衰/仕事、機械/圧力/熱同時細化、熱割合、複数経路、外部境界、replay、rollback、割り当て検査は合格します。沸騰や未解像移送区間は全バッチを失敗させます。タンク形状/通気、実測弁/ポンプ、キャビテーション、噴霧、OEM 校正、実 Unity Editor/Play/Player/IL2CPP は未完了です。

[CI 37273231730](https://github.com/Water-Run/Power/actions/runs/37273231730)

[LIQUID_FUEL_RETURN.ja.md](LIQUID_FUEL_RETURN.ja.md)

## 2026-10-05: 有限液体燃料タンク

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しています。Standard アセンブリ検査は .NET 10 で実行し、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

タンク質量と熱エネルギーは正確にゼロになり、前進ポンプ流量/反力が消えても軸は実際の動特性を保持します。逆流はレール混合温度で湿潤在庫を回復します。独立湿潤解析交換、枯渇軸/圧力エネルギー、完全 rollback と割り当て検査は合格です。

化学境界エネルギーには排気に出る未燃燃料が含まれます。タンク移送は内部であり、統合検査は化学全在庫変化と放出熱の和を正味化学境界エネルギーと比較します。

形状容量、通気/気相空間/揺動、キャビテーション、実測充液/効率/調圧、解像噴霧は未完了です。パラメーターは `unverified` で、実際の Unity Editor/Play/Player/IL2CPP と OEM 校正は未検証です。

前のポンプ供給リビジョンは Windows、Linux、macOS CI に合格しています。その実行は今回の有限タンク変更を検証しません。

`144ac3d5d0f15d0eafefe713996f2b08d8ae3ea4` · [CI 37269218379](https://github.com/Water-Run/Power/actions/runs/37269218379)

[LIQUID_FUEL_TANK.ja.md](LIQUID_FUEL_TANK.ja.md)

## 2026-10-05: ポンプ供給の液体燃料レール

必須の直列検証はローカル Windows x64/.NET 10.0.12 で合格しています。Standard アセンブリ検査は .NET 10 で実行し、実際の Unity Editor/Play/Player/IL2CPP は未検証です。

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

物理/トランザクション六組、アセット二組、統合三組、実際の MCP シナリオ二組で補給経路を検査します。流入燃料の熱/化学エネルギーはガス境界エネルギーと累積し、圧力貯蔵は一度だけ計上します。圧力 KPI は初期圧力の代わりにポンプのみの解析上限 920541.8 Pa を使います。

源は明示的な外部境界であり、有限燃料タンクのモデルではありません。タンク枯渇、ポンプ効率/調圧、配管損失、キャビテーション、圧力依存物性、有限体積噴霧は未完成です。パラメーターは `unverified` であり、OEM 校正や実際の Unity Editor/Play/Player/IL2CPP 受入を証明しません。

先の AT チェックポイントも記録したリビジョンで Windows、Linux、macOS CI に合格しています。この実行は今回の燃料補給変更を検証しません。

`0d5a98583723b39e5a0b7723d06e988ebea1a425` · [CI 37259428892](https://github.com/Water-Run/Power/actions/runs/37259428892)

[PUMP_FED_FUEL.ja.md](PUMP_FED_FUEL.ja.md)

## 2026-10-05: 油圧 AT フィードバックと圧力制御

必須の直列検証は Windows x64/.NET 10.0.12 で通過しました。Release ビルドに警告やエラーはありません。実際の Unity と新しい Linux/macOS の受入は未検証です。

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

8 組の物理/トランザクション検査は全前進段と後退、実際の圧力/接触/ロック、弁所有権、時計、PI 境界を確認します。故障検査は供給喪失、排油詰まり、係合/解放タイムアウト、移動方向インターロック、確認済みロック喪失を含みます。2 組のアセット検査は型付き経路を保持し再署名した降格を拒否します。3 組の統合検査と 2 つの実 MCP シナリオは全スカラーと状態ハッシュで一致します。

後退起動と故障復旧は 500 ms で Applying のままで、設定タイムアウト内の 800 ms 前に確認されます。検査は固定遅延ではなく実際のロックに従います。安全排油は物理的詰まりを除去できません。エンジン/惑星歯車/アクチュエーター/制御グラフは、変更していない 128 上限内で 122 状態を保持します。

パラメーターは `unverified` のままです。ECU トルク協調、詳細なセンサー/弁、包括的な車両故障、OEM 校正、実際の Editor/Play/Player/IL2CPP 受入は未完成です。

[AT_CONTROL.ja.md](AT_CONTROL.ja.md)


## 2026-10-02: 共有 AT 油圧供給と動的ピストン駆動

必須の逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64/.NET 10.0.12 上でローカルに合格します。マネージド検査 **354/354**、.NET 10 上でホストされた Standard アセンブリ検査 **273/273**、実際の MCP 群 **37/37**、Zig テスト **16/16**、ネイティブモデルの C# 検査 6 件です。Release ビルドは警告/エラー 0 を報告します。**34** のラボラトリーすべてが合格し、元のベースライン値 **176** 件すべてが正確に一致します。C/C++/Lua 監査は空のままです。実際の Unity と、新しい Linux/macOS の受け入れは未検証のままです。

エビデンスファイル:

- `artifacts/reports/at-actuation-closed-2026-10-02.log`: 完全な逐次実行。
- `artifacts/reports/at-actuation-evidence-2026-10-02.json`: ログ/レポート/ソースのダイジェスト、圧力/行程/接触状態、ポンプ仕事、完全な在庫/エネルギー境界。
- `artifacts/reports/at-actuation-schema-audit-2026-10-02.json`: 34 件のドキュメントすべてが jsonschema 4.25.1 で検証されます。
- `artifacts/reports/at-finer-10000.json` と `at-finer-5000.json`: より細かい連成の燃焼参照。作成ドキュメントは明示的に保持されます。

6 つの物理/トランザクション群は、不変な通常グラフへのローワリング、実際の圧力/行程/接触容量、独立した同時 RK4 によるポンプ・圧力・運動の細分化、完全な掃引在庫、ポンプ仕事と経路付けされた熱、共通供給の 6 分岐、明示的な単位/ストローク/参照/チャンネルのエラー、キャンセル、遅延ロールバック、独立した分岐、割り当てなしのステッピングを検査します。単一アクチュエーターの熱検査は、軸の抵抗熱を、ソース仕事、軸の運動エネルギー変化、ポンプ仕事から独立に導出します。前面/背面の面積は明示のままです。例は 0.001/0 m2 を使うため、前面の掃引体積を在庫に残します。

3 つの統合群と 2 つの新しい実際の MCP シナリオは、5 分岐トルクトレインの **201** 境界と 6 分岐燃焼の **87** 境界で、すべてのスカラーと状態ハッシュを保持します。ヘルパーと JSON のフィンガープリントは一致します。以前の係合チャンネルはありません。圧力と運動を駆動するのは、実際の充填/排出入力だけです。初期パッド容量が 0 なら、適用指令があっても 0 のままです。物理ロックは、4 つの前進の昇段/降段経路すべてで確認されます。燃焼ロックアップも実際のピストン運動を使います。圧力エネルギーと、ピストン/リターン/パッド/ストップのエネルギーは、完全なトランザクションと大域エネルギー台帳の両方に残ります。

より粗い 40/20/10-us の最終状態比較は非単調でした。10 us に対する正規化誤差は、40 us で `1.74505e-5`、20 us で `2.19913e-5` です。この不合格になった基準は、合格した収束結果としては扱いません。より細かい **20/10/5-us** の比較は、誤差が減少する範囲に入ります。5 us に対し、エンジン/車両/圧力/行程/仕事/熱の 8 出力にわたる正規化最大値は、20 us の **2.01463e-5** から 10 us の **6.51409e-6** へ減少します。参照実行はすべて、物理 KPI と自身のランタイムでの正確なリプレイを満たします。規定されたハイブリッド引き継ぎから、大域的な収束次数や OEM 精度は推論しません。

| 最終量 | 5 分岐トレイン (2 s) | 燃焼 6 分岐トレイン (0.8 s) |
|---|---:|---:|
| エンジン/ソース速度 | 102.2242615437 rad/s | 36.2608726849 rad/s |
| 車両速度 | 8.5186884620 rad/s | 13.5978272568 rad/s |
| ライン圧力 | 1.1963842937 MPa | 1.0666023745 MPa |
| ポンプ仕事 | 117.4226709117 J | 37.6491650676 J |
| 報告状態 | 83 | 106 |
| サンプリングしたエネルギー残差の最大 | `1.64680e-7 J` | `1.29307e-8 J` |
| 掃引在庫残差の最大 | `1.18076e-18 m3` | `2.94767e-19 m3` |
| 歯車位相残差の最大 | `5.68434e-14 rad` | `1.42109e-14 rad` |
| フィンガープリント | `f61d582874bd086b` | `4e83efb34de63922` |
| 最終ハッシュ | `9307fb49117dad0a` | `70e00a107ef1ca6d` |

ソース SHA-256 は
`119008206e0d1a5372ec399665d30669ac41bbf2f0fbc0c27c56bf3bc90c8f02`
（トルクトレイン）と
`9659b282454202857b16ee2dbc0226f30b79549fedab88b4c79f92c6c6e66801`
（燃焼）です。密な燃焼プラントは、エンジン、コンバーター、圧力、アクチュエーターの状態を除かずに、106 状態で既存の 128 状態上限に収まります。既存の v24 レコードで足ります。新しいアセット形式は導入しません。実際の 37 シナリオ MCP スイートは、これらのより大きな連成プラントを含めて 300 s の上限のままです。

パラメーターとマップは `unverified` のままです。バルブスケジュールは規定されています。完全な AT フィードバック、ECU のトルク協調、測定されたバルブボディ挙動、シール/キャビテーション/エアレーション/温度のモデル、OEM キャリブレーションは未解決のままです。準備された Studio のインポート/再生は、実際のエディター/Play/Player/IL2CPP の受け入れを確立しません。完全な目標は未完了のままです。[AT_HYDRAULIC_ACTUATION.ja.md](AT_HYDRAULIC_ACTUATION.ja.md)を参照してください。

## 2026-10-02: 絶対遊星自転、軌道慣性と 4 つの物理噛み合い

必須の逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64/.NET 10.0.12 上でローカルに合格します。マネージド検査 **345/345**、.NET 10 上でホストされた Standard アセンブリ検査 **267/267**、実際の MCP 群 **35/35**、Zig テスト **16/16**、ネイティブモデルの C# 検査 6 件です。Release ビルドは警告/エラー 0 を報告します。**32** のラボラトリーすべてが合格し、歴史的ベースライン値 **176** 件すべてが正確に一致します。C/C++ と Lua の監査は空のままです。実際の Unity と、新しい Linux/macOS の受け入れは未検証のままです。

エビデンスファイル:

- `artifacts/reports/resolved-planets-endpoint-2026-10-02.log`: 完全な逐次実行。
- `artifacts/reports/resolved-planets-evidence-2026-10-02.json`: ログ/レポート/ソースのダイジェスト、幾何、自転/軌道エネルギー、残差、数値診断。
- `artifacts/reports/resolved-planets-schema-audit-2026-10-02.json`: 妥当なドキュメント 32 件と、jsonschema 4.25.1 が拒否した不正なキャリア噛み合い 8 件。
- `artifacts/reports/resolved-planet-failure-2026-10-02.json` と `resolved-planet-refinement-failure-2026-10-02.json`: 保持された修正前トレース。

8 つの物理/トランザクション群は、符号付きのキャリア相対比、独立した加速度空間の質量行列、剛体ピッチ幾何、遊星ごとの質量/自転の集約と軌道慣性、前進/後進 4 つすべての換算慣性、角運動量、合計 0 の噛み合い反力パワー、キャリア捕捉のインパルス/熱、20 秒の負荷付きオーバードライブ、単位/パッキング/参照のエラー、キャンセル、遅延ロールバック、分岐、割り当てなしのステッピング/読み戻しを検査します。2 つの移植可能群は、完全な符号付き比、キャリア、自転ストレージを保持し、不正なレコードとダイジェストを再封した v23 ダウングレードを拒否し、本物の v23 縮小グラフをリプレイします。その SHA-256 は
`f2bd390e8ecf013e5843ed3352ccf2a2828133b541fc61d7927995f8ac1dc2e2`
です。フィンガープリント `63d28eb32bc4cfb2` と、全境界のアップグレード後リプレイは損なわれていません。

最初のトルクトレイン実行は **1.4033 s** の後に停止しました。大サン/外遊星の速度残差は `1.2406076e-11 rad/s` で、変更されていない境界 `1.2406654e-11 rad/s` の近くでした。位相誤差は 0、エネルギー残差は `5.26143e-10 J` です。相対 Schur 細分化だけでは、停止は **1.4494 s** まで遅れました。自由中点求解は、直前の丸め誤差を繰り返し反映するのではなく、`v_next=2 v_mid-v_old` を使って `G v_next=0` を課します。正確に両立する古い状態では、これは通常の 0 中点拘束です。変更はすべて実際の力応答乗数を使い、それらは平均反力へ累積します。3 回の有界な相対細分化が、小さな力応答を改善します。スクラッチはシミュレーション所有かコンストラクタ局所であり、コンパイル済み因子は不変のままです。既存グラフは、以前の射影/リプレイ挙動を保ちます。このケースを通すために、慣性や速度/位相の許容を狭めたり広げたりはしていません。

3 つの統合群と 2 つの新しい実際の MCP シナリオは、トルクトレインの **201** 境界と燃焼/コンバーターの **87** 境界で、すべてのスカラーと状態ハッシュが一致します。ヘルパーとフラット JSON のフィンガープリントは一致します。内/外の絶対自転、軌道キャリアのストレージ、すべての噛み合い反力、完全な摩擦/コンバーター熱台帳は、観測可能なままです。エージェントのリビジョン、キャンセル、無効な比の修復、独立したニュートラル分岐は、対象のままです。

| 最終量 | トルクトレイン (2 s) | 燃焼トレイン (0.8 s) |
|---|---:|---:|
| エンジン/ソース速度 | 117.3118882900 rad/s | 40.9899766814 rad/s |
| 車両速度 | 9.7759906908 rad/s | 15.3712412555 rad/s |
| 内遊星の絶対速度 | -469.2475531599 rad/s | -204.9498834069 rad/s |
| 外遊星の絶対速度 | 156.4158510533 rad/s | 122.9699300441 rad/s |
| 遊星自転エネルギー | 23.3037873338 J | 12.2863030022 J |
| 遊星軌道エネルギー | キャリア固定でほぼ 0 | 15.4891426738 J |
| 報告状態 | 27 | 41 |
| サンプリングしたエネルギー残差の最大 | `4.01224e-9 J` | `3.00179e-9 J` |
| 歯車位相残差の最大 | `1.13687e-13 rad` | `2.84217e-14 rad` |
| 歯車速度残差の最大 | `3.97904e-13 rad/s` | `2.27374e-13 rad/s` |
| フィンガープリント | `d3010be4b33fdbaf` | `faf9384667ece88d` |
| 最終ハッシュ | `8e1da00bda34941b` | `e606196f7b345c99` |

燃焼トレインは **38.0629762199 mg** を燃焼し、**1674.7709536768 J** を放出します。12.5-us の最終状態参照に対し、エンジン/車両/遊星の速度と仕事/熱の出力にわたる正規化最大誤差は、50 us の `1.13450e-6` から 25 us の `1.04173e-6` へ減少します。これは規定されたハイブリッド引き継ぎを通じた有界な細分化であり、大域的な収束次数は主張しません。

宣言された 3 つの同期対は、リング半径 **0.1 m**、内/外遊星あたりの質量 **0.3/1 kg**、自転慣性 **0.000015/0.0005 kg m2** を使います。キャリア構造 **0.03 kg m2** は、明示的な軌道慣性 **0.0184375 kg m2** を受け取ります。ソース SHA-256 は
`c45d90282097303da44c9405eb6945637b578db84617f0b749efc58ed879f0a5`
（トルク）と
`e71d9ea4755826b1dcd916fd0157827b2e845dd48506e32f6291674d56f315f3`
（燃焼）です。幾何、質量、マップは `unverified` のままです。剛体の同期噛み合いは、製造上の負荷分担、歯のコンプライアンス、潤滑/損失、完全な AT 油圧/制御、OEM の同一性、キャリブレーション済みの車両挙動を確立しません。準備された Studio ケースは、3 つのキャリア噛み合いポートをすべて含みます。それらは実際のエディター/Play/Player/IL2CPP の結果を確立しません。[RESOLVED_PLANETS.ja.md](RESOLVED_PLANETS.ja.md)を参照してください。

## 2026-10-02: Ravigneaux 複合経路と燃焼コンバーター構成

必須の逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と .NET 10.0.12 上でローカルに合格します。マネージド検査 **332/332**、.NET 10 上でホストされた Standard アセンブリ検査 **257/257**、実際の MCP 群 **33/33**、Zig テスト **16/16**、ネイティブモデルの C# 検査 6 件です。Release ビルドは警告/エラー 0 を報告します。元のベースライン値 **176** 件すべてが正確に一致します。C/C++ と Lua のソース一覧は空のままです。**30** のラボラトリーすべてが合格します。実際の Unity と、新しい Linux/macOS の受け入れは未検証のままです。

エビデンスファイル:

- `artifacts/reports/ravigneaux-confirmed-2026-10-02.log`: 完全な逐次実行。
- `artifacts/reports/ravigneaux-evidence-2026-10-02.json`: ログ/ソース/レポートのダイジェスト、状態境界、数値台帳、宣言された限界。
- `artifacts/reports/ravigneaux-schema-audit-2026-10-02.json`: 30 件のドキュメントすべてが jsonschema 4.25.1 に合格します。不正なトポロジー 8 件は拒否されます。
- `artifacts/reports/ravigneaux-phase-failure-2026-10-02.json`: 座標補償の前の、切り分けた診断。

6 つの物理/トランザクション群は、独立に縮小した 2x2 の自由質量行列、前進と後進 4 つすべての換算慣性、部材反力、合計 0 の歯車反力パワー、キャリアブレーキ捕捉のインパルス/熱、長い負荷付きオーバードライブ、不正な単位/幾何/ポート、キャンセル、遅延ロールバック、独立した分岐、割り当てなしのステッピング/読み戻しを検査します。2 つの移植可能群は、完全なキャリアレコード、型付き個数、重複参照、偽造された v22 ダウングレードの拒否を検査します。本物の v22 制御 DCT フィクスチャの SHA-256 は
`db90df5fa9ca90067341abdcaf8c3a4a38316794a4b3c8ecc7c89a852375c24e`
です。フィンガープリント `72122eae163df98e` と、正確なアップグレード後リプレイは損なわれていません。

長い負荷付きオーバードライブは、最初、最後にコミットされた **2.9668 s** 境界の後に停止しました。ダブルピニオンの位相残差は `-8.27754e-10 rad` で、境界 `8.27906e-10 rad` の近くでした。速度残差は `-1.77991e-12 rad/s` で、境界は `5.21235e-11 rad/s` です。複合モデルは、いまではトランザクション付きの補償座標累積を使います。同じ **20 秒** の解析負荷検査は、位相/速度の許容を広げず、位置を射影せずに合格します。補正状態は、すべての区間とともにコピー、ハッシュ、ロールバックされます。以前の、複合を含まないモデルは、既存の積分/ハッシュ挙動を保ちます。

3 つの統合群と 2 つの実際の MCP シナリオは、トルクトレインの **201** 境界と燃焼/コンバーターの **87** 境界で、すべての出力と状態ハッシュを保持します。5 つの摩擦要素は、規定された前進の昇段/降段引き継ぎを物理的に実行します。指令の受理は、完了したロックとしては扱いません。熱貯蔵は、経路付けされたクラッチ/コンバーター熱すべての合計と一致します。リビジョン検査、キャンセル、有界な入力拒否、独立したニュートラル分岐は、対象のままです。

| 最終量 | トルクトレイン (2 s) | 燃焼コンバータートレイン (0.8 s) |
|---|---:|---:|
| 入力/エンジン速度 | 119.6764605858 rad/s | 42.4589002302 rad/s |
| 車両速度 | 9.9730383821 rad/s | 15.9220875863 rad/s |
| 報告状態 | 21 | 35 |
| 5 つのレンジ要素の摩擦熱 | 546.0473656082 J | 117.6775595348 J |
| サンプリングしたエネルギー残差の最大 | `1.87947e-9 J` | `1.96445e-9 J` |
| 歯車位相残差の最大 | `3.19744e-14 rad` | `1.06581e-14 rad` |
| 熱台帳差の最大 | `1.52568e-10 J` | `2.41471e-9 J` |
| フィンガープリント | `63d28eb32bc4cfb2` | `7c207499d9050fc6` |
| 最終ハッシュ | `4eb3c05eeef034c6` | `0cbed5442969c06f` |

燃焼トレインは **37.7116554560 mg** を燃焼し、**1659.3128400630 J** を放出し、コンバーターで **66.4214778376 J**、ロックアップで **125.9622150447 J** を散逸します。12.5-us の最終状態参照に対し、エンジン/車両速度と 3 つの仕事/熱出力にわたる正規化最大誤差は、50 us の `9.92882e-7` から 25 us の `7.19762e-7` へ減少します。これは規定されたハイブリッド事象を通じた有界な細分化であり、主張された大域的な収束次数ではありません。

ソース SHA-256 は
`8063388dbd341fd16b05ab971f6c2cc23d87ebfee3681da9d1ffcf95fffa52a0`
（トルクトレイン）と
`55587bff2a2e5f33c6e876ed0d539615cfee1daf938d72dc4946c39a36a74d44`
（燃焼トレイン）です。研究パラメーター/マップは `unverified` のままです。内部の遊星自転、詳細な歯車損失、AT 油圧/制御、ECU 協調、正確な OEM トポロジー、測定サンプルは未解決のままです。Unity のインポート/再生テストは、修復された以前の引数個数エラーを含め、個別のリソースケースとして準備されています。マネージド実行から、エディター/Play または IL2CPP の結果は推論しません。[RAVIGNEAUX_TRANSMISSION.ja.md](RAVIGNEAUX_TRANSMISSION.ja.md)を参照してください。

## 2026-10-01: サンプリング DCT 同期、段階的引き継ぎと結合した燃焼制御

必須の逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **321/321**、.NET 10 上でホストされた Standard アセンブリ検査 **249/249**、実際の MCP 群 **31/31**、Zig **16/16**、C# ABI 検査 **6/6** です。Release ビルドは警告/エラー 0 を報告します。歴史的ベースライン値 **176** 件すべてが正確に一致し、C/C++/Lua 監査は空です。実際の Unity と、新しい Linux/macOS の受け入れは未検証です。

エビデンスファイル:

- `artifacts/reports/tcu-final-2026-10-01.log` — 完全な逐次実行。
- `artifacts/reports/tcu-evidence-2026-10-01.json` — 範囲、ログ/ソースのダイジェスト、実際の段/故障/フェーズ、状態境界、位相とエネルギー残差。
- `artifacts/reports/tcu-schema-audit-2026-10-01.json` — **28** のラボラトリーすべてが jsonschema 4.25.1 に合格します。不正なコントローラー **10** 件は拒否されます。
- `artifacts/reports/controlled-dual-clutch.json` と `artifacts/reports/controlled-fired-dual-clutch.json` — 完全なレポート。

8 つの物理/制御群は、確認された 7 経路すべて、無負荷のプリセレクト、段階的で排他的な駆動引き継ぎ、符号付きリバース、移動方向の阻止、同期タイムアウト、持続する確認ロックの喪失、ニュートラル/新目標の回復、積分の静的/即時/スケジュール入力検査、10 チャンネルの所有、整数サンプリング、不変な経路、キャンセル/遅延ロールバック、分岐、割り当て 0 を検証します。20 秒の制御実行は、厳密な歯車位相の保存とエネルギーを検証します。コントローラーの結果は観測可能な故障のままです。成功した変速や数値失敗として、黙って扱われません。

長い負荷付き同期は、最初に 3.7688 s で蓄積した座標の丸め誤差を露出させました。歯車速度残差は境界内でしたが、正規化位相誤差 `-3.2883917811e-10` は、既存の境界 `3.2882809435e-10` をわずかに超えました。新しい制御モデルは、いまでは中点速度の座標を、トランザクション付きの補償補正とともに累積します。厳密な許容は広げておらず、状態位置を選んだ比へ射影してもいません。以前のモデルは、先行する積分/ハッシュ挙動を保ちます。新しい補償は、実際の区間と投機的な区間のすべてとともにコピー/ハッシュ/ロールバックされます。

明示的な報告状態の上限は **128** です。ノード/コンポーネントの上限は **32/64** のままです。逐次ビルド/テストの挙動は変わっていません。32 ローター/64 RL 状態のモデルは、報告状態ちょうど 128 でコンパイルとステップができます。より高い追跡ガス、フィルム、噴射、コントローラーのモデルは容量を拒否します。完全な燃焼/DCT/コントローラー構成は、先行する上限に合わせるためにエンジン/制御状態を省くのではなく、いまでは 70 状態で収まります。これはスパース/Burst や Unity の性能を確立しません。

2 つの移植可能群は、v22 の経路、周期、ランプ、許容、所有、故障/リプレイ履歴、有界な型付き個数、誤った参照/単位、欠落レコード、偽造された v21 ダウングレードを検証します。本物の v21 グラフフィクスチャの SHA-256 は
`706618f7d32a5ef4b8a18ca801d2c3ba0b293eac03b584d88d584e9290a38437`
です。フィンガープリント `7466a75b99fbfd78` と、同一ランタイムのアップグレード後リプレイは損なわれていません。より以前のフィクスチャと物理フィンガープリントは、回帰エビデンスとして保持されます。

3 つの統合群と 2 つの実際の MCP シナリオは、サンプリング状態、整数要求、対処可能な所有チャンネルの案内、リビジョン、キャンセル/失敗したバッチ、独立した段指令の分岐を検査します。制御トレインの **421** 境界と制御燃焼の **83** 境界の、レポート/移植可能/MCP はすべて正確に一致します。

| 最終量 | 制御トレイン (4.2 s) | 制御燃焼トレイン (0.8 s) |
|---|---:|---:|
| 要求段 / 確認段 | 1 / 1 | 3 / 3 |
| 変速フェーズ / 故障 | Driving / None | Driving / None |
| エンジン速度 | 197.0169047878 rad/s | 51.7225290420 rad/s |
| 車両ローター速度 | 12.6455009492 rad/s | 7.6456066581 rad/s |
| 報告状態 | 64 | 70 |
| サンプリングしたエネルギー残差の最大 | `1.18562e-8 J` | `1.19940e-9 J` |
| 報告された歯車位相誤差の最大 | `7.16227e-14 rad` | `7.10543e-15 rad` |
| フィンガープリント | `72122eae163df98e` | `1d2b1a0c1eabf259` |
| 最終ハッシュ | `ef2843acbb273e6d` | `b50dea693d6af82a` |

最後の負荷付き降段と、それに続く無負荷のプリセレクトは、4.2 s の物理的確認を通して観測されます。4.0 s では、先行する確認が実際のセレクター/駆動スリップで一時的に乱されたため、実際の段は完了を仮定せず、正しく 0 を報告しました。燃焼の組み合わせは **37.2949777641 mg** を燃焼し、**1640.9790216183 J** を放出します。

ソース SHA-256 は
`f15629d3fc8d8915f5884f77603458053c83e7835cf34d434fa607d85442bc87`
（制御）と
`c3a6d491fd614d526a99831d7dfdc4285bca3c10a57ac811959023cfb9e40d5b`
（制御燃焼）です。パラメーターはすべて `unverified` のままです。このコントローラーは、意図してトルク遮断の引き継ぎを使います。完全な ECU のトルクブレンディング、センサー/アクチュエーター、ドッグ/ボークリング機構、包括的な故障、AT、測定された目標パワートレイン、実際の Unity は未解決のままです。[DCT_CONTROL.ja.md](DCT_CONTROL.ja.md)を参照してください。

## 2026-10-01: 7 前進/リバースのデュアルクラッチ動力経路

必須の逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **308/308**、.NET 10 上でホストされた Standard アセンブリ検査 **239/239**、実際の MCP 群 **29/29**、Zig **16/16**、C# ABI 検査 **6/6** です。Release ビルドの警告/エラーは 0 です。歴史的ベースライン値 **176** 件すべてが正確に一致します。C/C++/Lua 監査は空です。実際の Unity と、新しい Linux/macOS の受け入れは未検証のままです。

エビデンスファイル:

- `artifacts/reports/dct-final-2026-10-01.log` — 完全な逐次検証。
- `artifacts/reports/dct-evidence-2026-10-01.json` — 範囲、ダイジェスト、グラフ/リプレイ、最終量、測定された細分化。
- `artifacts/reports/dct-schema-audit-2026-10-01.json` — **26** のラボラトリーすべてが、既存の jsonschema 4.25.1 構造契約に合格します。
- `artifacts/reports/dual-clutch-transmission.json` と `artifacts/reports/fired-dual-clutch.json` — 完全な実験レポート。

6 つの物理群は、内部ローター 14、永久歯車 12、摩擦クラッチ 10 の通常グラフ、呼び出し側が所有する安定なバインディング、前進 7 と符号付きリバースの経路、終減速の 3 分岐、不変パラメーターを検証します。独立した換算慣性/定トルクの参照は、非アクティブ経路のプリセレクトありとなしの両方で、選択された経路すべてを覆います。独立した 2 座標の捕捉射影は、同期インパルス、最終速度、熱を検査します。完全な分岐、キャンセル、遅延ロールバック、容量/単位/ID/選択の契約、成功したステッピング/読み戻しでのマネージド割り当て 0 が合格します。

完全なトルクシナリオは、旧クラッチ解放の直後に 6 速から 7 速への引き継ぎ失敗を露出させました。相関した歯車換算ロックが、スカラー射影の予算を使い切りました。正規化され事前割り当てされた線形 Schur フォールバックが、その予算を使い切った後の独立ロックを、同じ静的限界、有界なアクティブ集合の解放、残差と受動熱の検査とともに解きます。特異/非線形のケースは既存の限界を保ちます。直接の 6/7 独立加速度と、以前失敗していた引き継ぎは回帰エビデンスです。より古い物理と本物のアセット軌跡は、検証されたままです。反復上限の引き上げや、失敗残差の受理は使っていません。

3 つの統合群は、アセンブリ/JSON のフィンガープリント同一性、発進、プリセレクト、前進の昇段/降段引き継ぎすべて、熱の経路付け、構造化された診断、リビジョン/キャンセル、独立したセレクター分岐を検証します。両方のラボラトリーは、移植可能アセットと実際の MCP 子サーバーを通してリプレイします。トルクラボの **281** 境界と燃焼ラボの **83** 境界の、レポート/移植可能/MCP はすべて正確に一致します。

トルクシナリオは、引き継ぎの後、宣言された有効比のそれぞれに到達します。

| 前進段 | 検証されたエンジン/車両速度比 |
|---|---:|
| 1 | 15.58 |
| 2 | 9.43 |
| 3 | 6.765 |
| 4 | 5.166 |
| 5 | 3.774 |
| 6 | 3.182 |
| 7 | 2.664 |

これらは宣言された研究用減速比であり、OEM 測定ではありません。リバースの符号と、プリセレクトされた換算慣性には、独立した定負荷エビデンスがあります。路上シナリオは、走行中車両のリバース係合を主張しません。

| 最終量 | トルク DCT (2.8 s) | 燃焼 DCT (0.8 s) |
|---|---:|---:|
| エンジン速度 | 161.3549080416 rad/s | 53.8218438613 rad/s |
| 車両ローター速度 | 10.3565409526 rad/s | 7.9559266609 rad/s |
| クラッチ/同期の熱の合計 | 870.3601867183 J | 224.4917038405 J |
| 熱ノード | 300.8703601867 K | 351.7212768995 K |
| サンプリングしたエネルギー残差の最大 | `5.22732e-9 J` | `1.23919e-9 J` |
| 報告状態数 | 55 | 61 |
| モデルフィンガープリント | `7466a75b99fbfd78` | `b7216a2ed8c88dc3` |
| 最終ハッシュ | `c8932376afe516c6` | `35b434aca827c3a6` |

燃焼の例は **39.1255750233 mg** を燃焼し、**1721.5253010267 J** を放出します。その完全な 7 前進/リバースグラフは、現在の有界な状態予算の中で、1 から 2、そして 3 へのスケジュールされた引き継ぎを駆動します。12.5 マイクロ秒の参照に対し、エンジン/車両速度、ソース仕事、選択されたクラッチ熱の、スケール済み最終差の最大は、50 マイクロ秒で **4.9008455434e-6**、25 マイクロ秒で **4.3731765238e-6** です。誤差は控えめに減少します。これだけでは、一様なハイブリッド事象の次数や、完全な漸近収束を確立しません。独立した歯車/クラッチ参照と保存は、別のエビデンスのままです。

ソース SHA-256 は
`f5db9f0a9f3a0585eff261d71285e4a390c099ec1a3bec27d1b9194beb311294`
（トルク）と
`0dfc3ed92930b649c8312043625789a4a4394811fed9e0c88a615a18a6b07473`
（燃焼）です。既存のコンポーネント種別、単位、アセット形式、以前のリーダーは保持されます。パラメーターはすべて `unverified` のままです。この研究用トレイン配置は、キャリブレーションされた DQ200 ではありません。摩擦セレクターはドッグ/ボークリングの駆動を完了せず、規定スケジュールは完全な TCU/ECU のトルク協調を実装しません。完全な AT、測定された損失/駆動、完全な目標パワートレイン、実際の Unity は未解決のままです。[DUAL_CLUTCH_TRANSMISSION.ja.md](DUAL_CLUTCH_TRANSMISSION.ja.md)を参照してください。

## 2026-10-01: 有界クロージャリプレイと物理ティックの切断補償

逐次 `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **299/299**、.NET 10 上でホストされた Standard アセンブリ検査 **233/233**、実際の MCP 群 **27/27**、Zig **16/16**、C# ABI 検査 **6/6** です。Release ビルドの警告/エラーは 0 です。歴史的数値 **176** 件すべてが正確に一致します。C/C++/Lua のソース監査は空のままです。実際の Unity と、新しい Linux/macOS CI は未検証です。

エビデンスファイル:

- `artifacts/reports/closure-final-2026-10-01.log` — 完全な逐次検証。
- `artifacts/reports/closure-evidence-2026-10-01.json` — 機械可読な範囲、ソース/ログのダイジェスト、リプレイフィンガープリント、追跡とホライズンのエビデンス。
- `artifacts/reports/closure-schema-audit-2026-10-01.json` — **24** のラボラトリードキュメントすべてが jsonschema 4.25.1 に合格します。不正なホライズン **6** 件は拒否されます。
- `artifacts/reports/closure-compensated-cylinder.json` — 燃焼実験。

5 つの Core 群は、正確で独立した手動のゼロ電圧リプレイ、変更されないコミット値/ハッシュ/時刻、改善された実際の供給、切断メモリ、ホライズン細分化、整列/予算/不変性、読み取りとバッチのキャンセル、遅延失敗、独立した分岐、予測と能動的な予測ステッピングでのマネージド割り当て 0、完全な投機的クラッチ履歴を検証します。候補はすべて、別々に事前割り当てされた状態と通常のプラント方程式を使います。予測された燃料は、実台帳へ加えられません。無効化された予測は、以前のフィンガープリントとハッシュを保ちます。キャンセル、または無効な予測は、完全な実バッチを拒否します。

1 ms では、切り分けたベンチマークは、即時の電圧除去の下で追加燃料約 **2.9894117019 mg** を予測し、その別の手動クロージャリプレイは、宣言された比較許容 `1e-15 kg` まで一致します。入力を保持した予測は、実際の将来事象や測定された装置挙動とは別です。

有限ホライズン追跡は、遅いシート反発を残します。

| 予測ホライズン | 8 mg 要求に対する実際の供給燃料 |
|---|---:|
| 8 ms | 8.2537740284 mg |
| 12 ms | 8.0606880453 mg |
| 20 ms | 8.0101785078 mg |
| 30 ms | 8.0101785078 mg |

先行するオン/オフフィードバックは **9.8939438959 mg** を供給します。20 ms の予測と物理ティック切断では、相対誤差が **23.6743%** から **0.12723%** へ下がり、この合成ベンチマークでは約 **186** 倍小さくなります。20/30 ms の決定は一致しますが、8 ms は実質的な尾を切り捨てます。これは有界なモデルベース追跡のエビデンスであり、キャリブレーションされたインジェクター精度ではありません。電気/接触のタイムステップと、コントローラー/ホライズンの細分化は、別の受け入れ制御のままです。

2 つの移植可能群は、v21 のホライズン/切断リプレイ、正確な再符号化、不正なドライバーホライズン、偽造された v20 ダウングレードの拒否を検証します。本物の v20 フィクスチャ SHA-256
`4d87e996d92a50508cfcffac610551b84220f2b3055f5b104c8ec7ec64ca9a2e`
は、フィンガープリント `3fa813ff44b95a79` と同一ランタイムのアップグレード後リプレイを保ちます。より古いフィクスチャと、理想/オンオフのモデル軌跡は回帰エビデンスのままです。

3 つの統合群と実際の MCP 子サーバーは、モデルホライズン、予測の観測量、所有電圧、対処可能なエラー、リビジョン、キャンセル、独立した分岐、完全なソース/位相/エネルギー台帳を検証します。燃焼のレポート/移植可能/MCP 境界 **65** 件すべてが一致します。0.6 s 境界では:

| 量 | 値 |
|---|---:|
| 供給され蒸発した液体 | 28.0021908833 mg |
| レール圧力 | 725.327490978 kPa |
| 残る液体フィルム | 0 mg |
| 燃焼した蒸気 | 27.9775490263 mg |
| 反応熱 | 1231.0121571575 J |
| 直近の要求 / 供給サイクルドーズ | 12 mg / 12.0346025230 mg |
| 最後に選ばれた閉じ予測 | 2.7431038678 mg |
| 予測長 | 2000 物理ティック |
| 切断ラッチ / 保留中の切断ティック | 1 / 0 |
| サンプリングした絶対エネルギー残差の最大 | `1.51078e-8 J` |
| サンプリングした絶対質量残差の最大 | `4.06576e-18 kg` |
| サンプリングした絶対燃料残差の最大 | `8.97855e-20 kg` |

フィンガープリントは `ddefea6d870e7e75`、最終ハッシュは `b8edcd36b58805b6`、モデルソース SHA-256 は `106bde4e86ccb10cd214d1372cff300c09f277c88ee8811d2d9a144d72ca8326` です。ライブの次サイクル指令は 4 mg のままです。予測と測定された供給は、その指令とは別に報告されます。

予測は他のアクチュエーター指令を保持し、将来の外部入力事象を無視し、有限の整数ホライズンを尊重し、単調な局所切断ブラケットを必要とします。これらの仮定と、未検証の物理パラメーターが、このエビデンスを限っています。完全な ECU/TCU、レール補給、磁気/電子/流体の細分化、実際の Unity、キャリブレーション済みパワートレインの受け入れは未解決のままです。[CLOSURE_PREDICTION.ja.md](CLOSURE_PREDICTION.ja.md)を参照してください。

## 2026-10-01: 電磁ニードルとサンプリング供給フィードバック

必須の逐次コマンド `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **289/289**、.NET 10 上の Standard アセンブリ検査 **226/226**、実際の MCP 群 **26/26**、Zig **16/16**、C# ABI 検査 **6/6** です。Release コンパイルの警告/エラーは 0 です。歴史的数値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。新しい Linux/macOS CI や、実際の Unity エディター/Play/Player/IL2CPP の受け入れは主張しません。

エビデンスファイル:

- `artifacts/reports/needle-final-2026-10-01.log` — 完全な逐次実行。
- `artifacts/reports/needle-evidence-2026-10-01.json` — 機械可読な範囲、ソース/ログのダイジェスト、ラボラトリーフィンガープリント、最終量、細分化。
- `artifacts/reports/needle-schema-audit-2026-10-01.json` — **23** のラボラトリーすべてが jsonschema 4.25.1 に合格します。不正な磁気/ストップ/ニードル/ドライバー **16** 件は拒否されます。
- `artifacts/reports/needle-actuated-cylinder.json` — 完全な実験/リプレイ。

9 つの物理群は、磁気の離散エネルギー恒等式、符号付き供給仕事と非負の銅熱、解析的な力ヤコビアン、静止した解析 RL 電流、同時の磁気/ばね動力学、保存的な行程ストップのヒンジ、割当/窓の外にある実際のニードル供給、所有電圧、遅れた離座と閉じ、ドーズの行き過ぎ、完全なトランザクション、不変/次元の契約を検証します。能動的なステッピングとスナップショットは、**ゼロのマネージドバイト**を割り当てます。投機的なクラッチ捕捉テストは、磁束、ソース/位相、平均力、補償された熱/仕事、サンプリング/保持された制御履歴を、正確なバッチ処理と後の失敗バッチを通して保ちます。

独立した 5 状態 ODE は、ニードル位置/速度、磁束、銅熱、電気仕事を積分します。**20,000/40,000** ステップの RK4 参照は、スケール済み許容 `1e-10` 以内で一致します。5 ms にわたる滑らかな物理細分化は次のとおりです。

| ティック | スケール済み誤差の最大 | 直前の誤差 / 現在の誤差 |
|---|---:|---:|
| 25 マイクロ秒 | `8.4976116406e-4` | — |
| 12.5 マイクロ秒 | `2.1110507406e-4` | 4.02530 |
| 6.25 マイクロ秒 | `5.2689855150e-5` | 4.00656 |
| 3.125 マイクロ秒 | `1.3167017353e-5` | 4.00165 |

これは 2 次の、滑らかな電磁/機械細分化です。接触、窓/ドライバーの切り替え、既存の明示的な壁結合は、別の精度限界を保ちます。正確なリプレイは、一様な次数やキャリブレーションされた制御を証明しません。

切り分けた 8 mg 要求は、受動的な電気/機械の閉じとシート反発の後、**9.8939438959 mg** を供給し、超過は **1.8939438959 mg** です。20 ms での開口 0 の後、落ち着く前に追加の反発供給が約 **0.0001200614 mg** あります。モデルはその流れを残し、目標で質量を切り取ったり、ゼロ電圧指令を閉じたバルブと同一視したりしません。これらは研究用の動力学であり、受理されたドーズ追跡や測定されたインジェクター挙動ではありません。

2 つの移植可能群は、完全な v20 の磁気、ストップ、ニードル、ドライバーレコード、同一ランタイムの全境界リプレイ、正確な再符号化、有界な型付き個数、誤った単位/参照、欠落/重複テーブル、偽造された v19 ダウングレードの拒否を検査します。本物の v19 フィクスチャ SHA-256 は
`4ff5f6180006d53be5ffb6ef0663cc6de4af45f35f39dc4d52fd7e00e8cdd8c5`
です。フィンガープリント `4f74c6da6d89ab08` と同一ランタイムのアップグレード後リプレイは損なわれていません。従来の理想割当経路、より古いフィクスチャ、既存の物理フィンガープリントは回帰エビデンスのままです。

3 つの統合群と実際の MCP 子サーバーは、厳密な次元/参照、所有電圧の指令案内、リビジョン、キャンセル、独立した分岐、磁気/ソース/位相/熱の台帳を検証します。レポート/移植可能/MCP 境界 **65** 件すべてが一致します。0.6 s の燃焼ラボラトリーは、次で終わります。

| 量 | 値 |
|---|---:|
| 供給された液体 | 40.3903592511 mg |
| レール圧力 | 692.292375330 kPa |
| 蒸発した燃料 | 34.5106221450 mg |
| 残る液体フィルム | 5.8797371061 mg |
| 燃焼した蒸気 | 31.2333851260 mg |
| 反応熱 | 1374.2689455424 J |
| 電気供給仕事 | 0.168028754073 J |
| 銅熱 | 0.167510468341 J |
| 磁気エネルギー | `6.30199e-16 J` |
| 保持されたコイル指令 | 0 V |
| 実際のニードルリフト | 0.4842244877 マイクロメートル |
| 実際のニードル速度 | -0.1290065607 m/s |
| 直近のラッチされた要求 / 実際の供給ドーズ | 4 mg / 5.8930695115 mg |
| サンプリングした絶対エネルギー残差の最大 | `1.57642e-8 J` |
| サンプリングした絶対質量残差の最大 | `3.30682e-18 kg` |
| サンプリングした絶対燃料残差の最大 | `9.48677e-20 kg` |

最終境界には、まだ動いていてほぼ着座したニードルと、蒸発しきっていないフィルムがあります。そのため新しい実験は、理想インジェクターラボラトリーの乾燥フィルム条件を引き継ぐのではなく、有限の残存在庫と完全な燃料台帳を検査します。数値 KPI の合格は、指令どおりの正確なドーズを確立しません。モデルフィンガープリントは `3fa813ff44b95a79`、最終ハッシュは `de68045d420b9ffa`、ソース SHA-256 は `d8c7472a3335a523821209cb183cf34687e454f326d9ac1946c618b7ca73050c` です。

パラメーターはすべて `unverified` のままです。線形で非飽和のインダクタンス、一定の R、圧力平衡ニードル、弾性ストップ、理想電圧駆動は、宣言された縮小です。非線形の磁気/熱マップ、スイッチング/フライバック/電池駆動、軸方向流体力、噴霧/排除、レールポンプ/補給、完全な ECU/TCU、測定されたパワートレインは未解決のままです。準備された Unity のコイル/ストップ/コントローラー表示とニードルストロークのスケーリングは、実際のエディター/Play 検証を必要とします。[NEEDLE_ACTUATION.ja.md](NEEDLE_ACTUATION.ja.md)を参照してください。

## 2026-10-01: 柔軟な液体レールとサイクル噴射

必須の逐次コマンド `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **275/275**、.NET 10 上でホストされた Standard アセンブリ検査 **215/215**、実際の MCP 群 **25/25**、Zig テスト **16/16**、C# ABI 検査 **6/6** です。Release ビルドは警告/エラー 0 を報告します。歴史的ベースライン値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。これは、新しい Linux/macOS CI や、実際の Unity エディター/Play/Player/IL2CPP の受け入れを確立しません。

エビデンスファイル:

- `artifacts/reports/liquid-injector-final-2026-10-01.log` — 完全な逐次実行。
- `artifacts/reports/liquid-injector-evidence-2026-10-01.json` — 機械可読な範囲、ログダイジェスト、現在のラボラトリー/ソースフィンガープリント、最終量、独立した細分化。
- `artifacts/reports/liquid-injector-schema-audit-2026-10-01.json` — **22** のラボラトリーすべてが jsonschema 4.25.1 に合格します。不正な液体インジェクター **16** 件は拒否されます。
- `artifacts/reports/liquid-injected-cylinder.json` — 実験と完全なリプレイ。

8 つの物理群は、解析的な圧力ヘッド減衰、有限で柔軟なソース在庫、正確なレール仕事、受動ノズル熱、熱量/化学/圧力の台帳、割当のラッチ、逆圧による閉じ、割当を再発行しない逆転を検査します。枯渇は、燃料を作り出すことなく、規定された受け側圧力へ到達します。独立した分岐、拒否/キャンセルされた入力、受理された噴射の後の遅延失敗、投機的なクラッチ捕捉は、ソース/フィルム/割当/熱の履歴すべてを保ちます。ウォームな能動噴射とスナップショットは、**ゼロのマネージドバイト**を割り当てます。明示的な物性、ソース体積の実行可能性、単位、フィルム/クランクの所有、有界な状態容量、不変なコンパイルが行使されます。

独立した同時 8 状態 ODE は、供給液体、フィルム質量、壁温度、受け側ガス質量/内部エネルギー、3 つの圧力/熱履歴を積分します。**20,000/40,000** ステップの独立 RK4 実行は、宣言されたスケール済み許容 `1e-10` 以内で一致します。滑らかな前進窓の 0.2 s にわたって、物理ティック 20/10/5/2.5-ms が与えるスケール済み誤差の最大は次のとおりです。

| ティック | スケール済み誤差の最大 | 直前の誤差 / 現在の誤差 |
|---|---:|---:|
| 20 ms | `2.9306688569e-7` | — |
| 10 ms | `7.3266958993e-8` | 3.999987 |
| 5 ms | `1.8316757833e-8` | 3.999996 |
| 2.5 ms | `4.5791930144e-9` | 3.999997 |

これは、宣言された縮小の下で、噴射/蒸発結合の滑らかな 2 次を確立します。固定ティックの窓事象、枯渇、その他の明示的な壁源は、別の精度限界を保ちます。一様な燃焼パワートレイン次数は主張しません。

2 つの移植可能群は、v19 のソース/ノズル/タイミングレコード、正確な再符号化、全境界リプレイ、有界な型付き個数、誤った単位/所有、重複/欠落レコード、偽造された v18 ダウングレードを検証します。本物の v18 フィルムフィクスチャは、SHA-256 `c0e59c6f6527b2b59ee1094cd6627c0829ecbd4ab0eb2e6ec06394ccfe15da97`、フィンガープリント `cb103bce098f4e82`、同一ランタイムのアップグレード後リプレイを保ちます。より以前のフィクスチャと、フィルムのない物理は回帰エビデンスのままです。レビューは、古いバージョンのテーブルサイズを保ちながら、不正レコードテストの現在のヘッダーオフセットも更新します。

3 つの統合群と実際の MCP 子サーバーは、共有された有限ソース、液体の付着、蒸気のみの反応、ソース/フィルム/壁の収支、厳密なドキュメント、セッションのリビジョン/キャンセル/分岐を検査します。レポート/移植可能/MCP 境界 **65** 件すべてが一致します。0.6 s のラボラトリーは乾燥フィルムと **800 kPa** の液体 **500 mg** から始まり、次で終わります。

| 量 | 値 |
|---|---:|
| 供給され蒸発した液体 | 28 mg |
| 残るソース液体 | 472 mg |
| レール圧力 | 725.333333333 kPa |
| 残るフィルム液体 | 0 mg |
| 放出されたレール圧力仕事 | 0.028472888889 J |
| 送り出された受け側圧力仕事 | 0.003236038241 J |
| ノズル熱 | 0.025236850648 J |
| 壁から引いたフィルム熱 | 14 J |
| フィルム壁温度 | 498.602523685 K |
| 燃焼した蒸気 | 27.9759472237 mg |
| 反応熱 | 1230.9416778442 J |
| サンプリングした絶対エネルギー残差の最大 | `5.52370e-9 J` |
| サンプリングした絶対質量残差の最大 | `1.08420e-18 kg` |
| サンプリングした絶対燃料残差の最大 | `7.45389e-20 kg` |

最後に観測されたサイクルは、**12 mg** の要求/供給を保ち、ライブ指令は将来の窓に対する **4 mg** です。ドーズの受理、供給、反応は別のままです。モデルフィンガープリントは `4f74c6da6d89ab08`、最終ハッシュは `ddf5b1c4b0678451`、ソース SHA-256 は `85b9cba983e31258d9341943dab3c844a18c05c5320dda3d9d610a3935a14d09` です。

レール圧力エネルギーは内部の貯蔵エネルギーです。ノズル熱は有限壁へ入ります。液体体積が無視できる受け側は、隠れたガス体積やクランク仕事を計上するのではなく、排除の圧力仕事を明示的に送り出します。そのゼロ圧力のコンプライアンス参照と一定物性は、宣言された研究用縮小です。パラメーターはすべて `unverified` のままです。ポンプ/補給、背圧/物性マップ、ニードル/電気/噴霧の動力学、有限液体体積の結合、点火/ECU、完全なトランスミッション/制御、キャリブレーション済みの車両パワートレインは未解決のままです。Unity のレール/ノズル表示とライフサイクルテストは準備されていますが、ピン留めされたエディターを必要とします。[LIQUID_FUEL_INJECTION.ja.md](LIQUID_FUEL_INJECTION.ja.md)を参照してください。

## 2026-10-01: 有限な液体燃料フィルムと対称輸送

必須の逐次コマンド `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上で合格します。マネージド検査 **262/262**、.NET 10 上でホストされた Standard アセンブリ検査 **205/205**、実際の MCP 群 **24/24**、Zig テスト **16/16**、C# ABI 検査 **6/6** です。保持された歴史的ベースライン値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルドは警告/エラー 0 を報告します。これはローカルな作業ツリーのエビデンスであり、新しい Linux/macOS CI や、実際の Unity エディター/Play/Player/IL2CPP の受け入れはありません。

エビデンスファイル:

- `artifacts/reports/fuel-film-final-2026-10-01.log` — 完全な逐次実行。
- `artifacts/reports/fuel-film-evidence-2026-10-01.json` — 機械可読な範囲、ログダイジェスト、ラボラトリーフィンガープリント、相の量、細分化誤差。
- `artifacts/reports/fuel-film-schema-audit-2026-10-01.json` — **21** のラボラトリードキュメントすべてが jsonschema 4.25.1 に合格します。不正なフィルム **12** 件は拒否されます。
- `artifacts/reports/film-fired-cylinder.json` — 実験と完全なリプレイ。

10 の物理群は、解析的な有限浴加熱、符号付き相参照、飽和/ドライアウト、限られた熱の利用可能性、冷却、コンダクタンス 0、実際の蒸気のみの反応、独立した成分/化学/熱の台帳を検証します。完全な分岐、キャンセルされたバッチ、遅れて拒否されたバッチは、履歴すべてを保ちます。ウォームなステッピングとスナップショット読み取りは、**ゼロのマネージドバイト**を割り当てます。誤ったポート/単位、無効な相物性、状態容量のオーバーフロー、不変なコンパイルが行使されます。

レビューは、後半ステップをフィルム/ガスからガス/フィルムへ正し、共有壁のフィルム掃引を反転しました。これにより、フィルムのないモデルの既存ソルバー経路を保ちながら、フィルム/ガス/機構/ガス/フィルムが対称になります。20,000 ステップと 40,000 ステップの独立した同時 RK4 参照は、宣言されたスケール済み許容 `1e-10` 以内で一致します。2 秒の滑らかな飽和フィルム検討は、物理ティック 40/20/10/5 ms と、液体/ガス質量、壁温度、ガス内部エネルギー、輸送される成分にわたるスケール済み誤差の最大を使います。

| 結合 | 40 ms の誤差 | 5 ms の誤差 | 連続半減の比 |
|---|---:|---:|---|
| 有限壁を共有する 2 つのフィルム | `3.43324e-8` | `5.36263e-10` | 4.0000, 4.0002, 4.0012 |
| チョークしたガスポートから出るフィルム蒸気 | `3.17195e-5` | `4.89033e-7` | 4.0495, 4.0029, 4.0014 |
| フィルムにガス壁熱交換を加えたもの | `5.30200e-4` | `6.61364e-5` | 2.0024, 2.0012, 2.0006 |

共有フィルムと蒸気輸送のケースは、滑らかな 2 次細分化を示します。他の壁熱源は、明示的な外側区間温度と 1 次の結合限界を保ちます。これらの検査は、ドライアウト、バルブ/反応事象、完全な燃焼パワートレインにわたる一様な 2 次を確立しません。

2 つのアセット群は、v18 の相の量、決定的な符号化、全境界リプレイ、型付きの有界レコード、不正な単位/個数、重複/欠落レコード、偽造された v17 ダウングレードの拒否を検証します。本物の v17 計量フィクスチャ SHA-256
`d51dc0968bc3d154b2c3b227f74b7210215d4ee00c5a47e8dd16dc1d71cd5da1`
は、フィンガープリント `099db1021c8df1fe` と同一ランタイムのアップグレード後リプレイを保ちます。より以前のフィクスチャと、フィルムのないモデルフィンガープリントは回帰エビデンスのままです。

3 つの統合群と実際の MCP 子サーバーは、同じ有限在庫、相エネルギー、蒸気のみの反応、厳密なドキュメント、リビジョン/分岐/キャンセルの挙動を検証します。JSON/レポート/移植可能/MCP 境界 **63** 件すべてが一致します。0.6 秒のラボラトリーは、明示的な濡れ **40 mg** から始まり、次で終わります。

| 量 | 値 |
|---|---:|
| 残る液体 | 0 mg |
| 蒸発した燃料 | 40 mg |
| 有限壁から引いた熱 | 20 J |
| フィルム壁温度 | 498 K |
| 燃焼した蒸気 | 31.1117599551 mg |
| 反応熱 | 1368.9174380261 J |
| 最終エネルギー残差 | `-1.58434e-9 J` |
| サンプリングした絶対エネルギー残差の最大 | `2.15960e-9 J` |
| サンプリングした絶対質量残差の最大 | `1.49078e-18 kg` |
| サンプリングした絶対燃料残差の最大 | `2.09641e-19 kg` |

モデルフィンガープリントは `cb103bce098f4e82`、最終ハッシュは `495582b10f40832c` です。ソース SHA-256 は `8c933a5889d3b8f22f37738e307989d2c0fa5c7dfe9018ffe50a21f19e2aa416` です。パラメーターはすべて `unverified` のままです。初期の濡れは液体噴射ではありません。圧力依存の相物性、補給、点火/ECU、完全なトランスミッション/制御、測定されたパワートレインは未解決のままです。準備された Unity のフィルムマーカーとライフサイクルテストは、ピン留めされたエディターを必要とします。[FUEL_FILM.ja.md](FUEL_FILM.ja.md)を参照してください。

## 2026-09-30: 有限燃料レールとサイクルドーズ計量

公開された `dc7ec2d` のガスアキュムレーターチェックポイントは、[Windows/Linux/macOS CI](https://github.com/Water-Run/Power/actions/runs/36710249585)に合格しています。そのエビデンスが覆うのは先行ソースであり、新しいインジェクターや実際の Unity ではありません。

必須の逐次コマンド `dotnet run --file tools/Build.cs -- verify` は、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 上でローカルに合格します。マネージド検査 **247/247**、.NET 10 上でホストされた Standard アセンブリ検査 **193/193**、実際の MCP 群 **23/23**、Zig **16/16**、C# ABI 検査 **6/6** です。歴史的数値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルドの警告/エラーは 0 です。ログ: `artifacts/reports/fuel-injector-final-2026-09-30.log`。

8 つの物理群は、前進/周回のタイミング、有限レールと正確な割当、ラッチされた要求、逆圧による閉じと枯渇、割当を再発行しない逆転、滑らかな細分化を持つ独立した 2 容器の質量/エンタルピー ODE、解析的な計量済み予混合燃焼、完全なトランザクション、次元/互換性/容量、不変な幾何を検証します。ウォームなステッピングとスナップショットは、**ゼロのマネージドバイト**を割り当てます。遅れたトルク/体積の失敗、キャンセル、入力拒否、正確なバッチ処理、分岐は、供給/順序の履歴すべてを保ちます。タイミングの不連続は、固定ティックの細分化要件を保ちます。連続な切り替え時刻の主張はしません。

2 つの移植可能群は、v17 のノズル/タイミング、有界な型付きレコード、誤った単位、欠落/重複レコード、偽造されたダウングレードの拒否を検証します。本物の v16 ガスアキュムレーターフィクスチャは、SHA-256 `72f0ee5b3180b763de091674565b2b8f2cbd61f80a3e4ab46e9694ad153a79c7`、フィンガープリント `739f2baba8c669a0`、全境界の同一ランタイムアップグレード後リプレイを保ちます。以前のフィクスチャと物理フィンガープリントは変わっていません。3 つの統合群は、実際のレール枯渇、供給/反応/境界の燃料、厳密な契約、セッションを検証します。

**20** のラボラトリードキュメントすべてが構造スキーマ検証に合格します。不正なインジェクター **12** 件は jsonschema 4.25.1 によって拒否されます。サイクル値、有限で両立するポート、ドーズ最大、クランク所有は、追加のコンパイラ検査のままです。レポート: `artifacts/reports/fuel-injector-schema-audit.json`。既存のスキーマ監査も、20 件のドキュメントすべてに合格します。無効なリザーバー受け側は、いまではリザーバー分率の検証より前に接続診断を返します。異なる R/ガンマ/LHV/量論は拒否されるため、内部輸送が化学在庫を作り出すことはできません。

`metered-fired-cylinder` は、予混合燃料の吸気を、純粋な空気と有限の気体レールに置き換えます。要求ドーズは 8/12/4 mg です。それらは次の前進窓でラッチします。0.6 s では、直近に観測されたサイクルがまだ 12 mg を保持し、ライブ指令は将来の窓に対する 4 mg です。実行とドーズ受理は、実際の供給とは別のままです。レポート/移植可能/MCP 境界 **65** 件すべてが正確に一致します。

| 最終量 | 値 |
|---|---:|
| 供給された燃料 | 28 mg |
| 燃焼した燃料 | 27.9299615615 mg |
| 放出された反応熱 | 1228.918308706072 J |
| 残るチャンバー燃料 | 0.0055539661 mg |
| 正味の境界燃料 | -0.0644844724 mg |

燃焼した燃料、残る燃料、境界で失われた燃料は、供給された燃料を説明します。内部レール輸送は、外部の燃料エネルギー入力や無制限のソースを加えません。レールの熱エンタルピーと化学エネルギーは、同じ限られた成分流束を使います。

| 実験全体の絶対誤差の最大 | 値 | 表明された境界 |
|---|---:|---:|
| 供給に対するレール枯渇 | 3.67e-18 kg | 1e-16 kg |
| 反応/残り/境界燃料に対する供給 | 6.78e-21 kg | 1e-14 kg |
| モデル全体のエネルギー | 1.52e-9 J | 1e-6 J |
| 全質量 | 4.07e-18 kg | 1e-14 kg |
| 燃料成分 | 3.67e-18 kg | 1e-14 kg |
| 新鮮空気成分 | 1.20e-18 kg | 1e-14 kg |

フィンガープリント `099db1021c8df1fe`、最終の Windows/ランタイムハッシュ `329e1109392b37f3`。レポート: `artifacts/reports/metered-fired-cylinder.json` と `fuel-injector-evidence-summary.json`。

3 回の逐次 CLI 実行は、それぞれ 0.6 s 軌跡を 2 本（受理ティック 24,000）、完全なリプレイと境界 65 を含み、**0.502 / 0.364 / 0.370 s**、中央値 **0.370 s** を、通常のデスクトップ負荷で要します。トレースは正確に一致します。ウォームステッピングの割り当て 0 は、両方のアセンブリに対して別に検査されます。これは観測されたローカルコストであり、高速化や移植可能なスループットの保証ではありません。

エージェント 0.20.0 と実際の MCP は、kg ドーズの発見、完全なエクスポート/リプレイ、無効な割当の拒否、独立したコントローラー/燃料の分岐を検証します。Unity のインジェクター/レール/タイミング表示と Edit/Play テストは、C# 9 ソースで準備されています。実際の Unity エディター/Play/Mono/IL2CPP/Player と、この増分に対する新たな 3 プラットフォームのエビデンスは別です。これは、共通の一定ガス物性を持つ理想気体の計量です。液体噴霧/蒸発、ニードル/レール/タンクのハードウェア、キャリブレーションされたガソリン噴射、点火/ECU、完全なパワートレインは未完了のままです。パラメーターは未検証です。

## 2026-09-30: ガスピストンと有限エネルギーアキュムレーター

開発は、所有者の依頼で再開しました。先行する `cebc978` のスプールチェックポイントは、[Windows、Linux、macOS の CI](https://github.com/Water-Run/Power/actions/runs/36695753045)に合格しています。各マトリクスジョブは、必須の逐次検証を完了しました。ダウンロードしたログ: `artifacts/reports/spool-three-platform-2026-09-30.log`。そのエビデンスが覆うのは公開されたスプールソースであり、新しいガスピストン増分や実際の Unity ではありません。

新しい必須の逐次コマンドは、ローカルの Windows x64 で合格します。`dotnet run --file tools/Build.cs -- verify`。結果: マネージド検査 **234/234**、.NET 10 上でホストされた Standard アセンブリ検査 **183/183**、実際の MCP 群 **22/22**、Zig **16/16**、C# ABI 検査 **6/6** です。歴史的値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルドの警告/エラーは 0 です。ログ: `artifacts/reports/gas-accumulator-final-2026-09-30.log`。

8 つの物理群は、解析的な断熱仕事とそのヤコビアン、小さな行程、符号付き/対向するチャンバー、独立した質量/エネルギー RK4 と滑らかな 2 次細分化、共通のガス/流体運動、1 次の壁結合細分化を持つ別の有限壁 RK4 参照、移動体積のガス流入とリザーバーエンタルピー、完全なトランザクション、幾何/単位、割り当てなしのステッピングを覆います。流入台帳は、繰り返された質量更新の後、累積浮動小数点残差約 `1.14e-17 kg` を測定しました。その境界 `1e-16 kg` は、その蓄積を反映します。ポートを閉じると、受理された質量が正確に保たれます。合格を強制する質量やエネルギーの補正はありません。

2 つの移植可能群は、完全な v16 幾何、符号付き方向、有界な型付き個数、不正な単位、欠落/重複レコード、ダウングレード拒否を保持します。本物の v15 スプールフィクスチャは、公開されたチェックポイントパッケージとバイト単位で一致します。SHA-256 `67b976a27ca0bd7343ca6b024c5bc736e14f48326945da841785ade43b61f14b`、フィンガープリント `28aa0965d248e280`。元の境界とアップグレード後の事象境界はすべて、実行中のランタイム内で一致します。より以前のフィクスチャと物理フィンガープリントは損なわれていません。

**19** のラボラトリードキュメントすべてがスキーマ検証に合格します。不正なガスピストン文書 **12** 件は、jsonschema 4.25.1 によって別に拒否されます。正の公称体積と一意な幾何所有は、追加のコンパイラ検査のままです。レポートは `artifacts/reports` の下にあり、`gas-piston-schema-audit.json` を含みます。既存のピストン、スプール、電池/デューティー、圧力コントローラーの監査も、19 件のドキュメントすべてに合格します。

6 秒の `gas-accumulator-pump` モデルは、電動ポンプ、機械式スプールバイパス、圧力クラッチに、50-ml のガスチャンバーと 50-g の分離器を加えます。ガスは絶対圧 200 kPa / 300 K から始まり、宣言された参照は 100-kPa、適合着座の侵入は 0.1-mm です。3-4-s のパルスの間、モーター電圧は 6 V で、充填/排出の両経路が明示的に開いています。ガス内部エネルギーは **0.6196209894 J** 下がり、参照圧力仕事は **-0.2094578629 J** です。分離器の運動/ストップエネルギーと減衰の後、液体への正味供給は **0.4092090634 J** で、戻された掃引体積は **2.094578629 ml** です。充填が再開し、クラッチは最終境界でスリップ 0 のロックです。これらは合成結果であり、OEM キャリブレーションではありません。

| 306 境界すべての絶対誤差の最大 | 値 | 表明された境界 |
|---|---:|---:|
| 別々のポンプ/流体/運動/ガス/参照/熱の勘定 | 6.09e-13 J | 1e-8 J |
| モデル全体のエネルギー | 1.83e-8 J | 1e-6 J |
| 液体の参照体積勘定 | 5.19e-19 m3 | 1e-16 m3 |
| 正規化された閉ガス断熱不変量 | 6.83e-13 J | 1e-8 J |

JSON/移植可能/MCP 境界 **306** 件すべてが、同一のハッシュと値を持ちます。フィンガープリント `739f2baba8c669a0`、最終の Windows/ランタイムハッシュ `074917dc8e343131`。レポート: `artifacts/reports/gas-accumulator-pump.json` と `gas-accumulator-evidence-summary.json`。ガス/流体の勘定は、参照仕事と初期ストップポテンシャルを明示的に引きます。絶対ガス内部エネルギーだけでは、供給された流体エネルギーとは表記しません。

### 測定した閉室の最適化

閉じた、混合のない、ガス輸送も熱リンクもない新しいガスピストンモデルは、状態検証を保ち、ゼロレート積分を省きます。段階ごとの 3 回の逐次フル CLI 実行は、6 秒軌跡を 2 本（受理ティック 600,000）と境界 306 件すべてを含みます。ベースライン時間は **2.727 / 2.603 / 2.496 s**、最適化後の時間は **2.382 / 2.362 / 2.357 s** でした。中央値コストは、このデスクトップで約 **9.3%** 下がります。前後 3 本のトレースはすべて、すべての観測量と状態ハッシュが正確に一致します。定常の Step/ReadSnapshot 割り当ては、**ゼロのマネージドバイト**のままです。これはローカルな測定であり、移植可能なスループットの保証ではありません。ポート、壁リンク、成分輸送は、通常の積分経路と独立したテストを保ちます。

エージェント 0.19.0/MCP は、熱力学の発見、完全なエクスポート/リプレイ、リビジョン、独立したガス/流体の分岐を検証します。Studio 表示と Edit/Play テストは、C# 9 ソースで準備されています。実際の Unity エディター/Play/Mono/IL2CPP/Player と、この新しい増分の新たな 3 プラットフォーム検証は別です。完全なエンジン、トランスミッション、ECU/TCU、キャリブレーション済みの車両サンプル、受理されたデスクトップアプリケーションは未完了のままです。サンプル境界、ライセンス、来歴はすべて保持されます。

## 2026-09-30: 機械式スプールレギュレーターのチェックポイント

必須の逐次コマンドは、Windows x64、SDK 10.0.401/ランタイム 10.0.12 で合格します。`dotnet run --file tools/Build.cs -- verify`。結果は、マネージド検査 **221/221**、.NET 10 上でホストされた Standard アセンブリ検査 **173/173**、実際の MCP 子サーバー群 **21/21**、Zig **16/16**、C# ABI 検査 **6/6** です。歴史的数値 **176** 件すべてが正確に一致します。Release コンパイルの警告/エラーは 0 です。ソース監査が見つける C/C++/Lua ファイルは 0 です。ログ: `artifacts/reports/spool-final-2026-09-30.log`。

[スプール契約](HYDRAULIC_SPOOL.ja.md)は、軸方向噴流力を明示的に無視した、圧力平衡の計量ランドを加えます。実際のピストン位置と両方の流体ポート圧力が、解析微分とともに共有ニュートン求解へ参加します。7 つの物理群は、符号付き行程、受動的な双方向流れと微分、独立した定常圧力、滑らかな 2 次細分化を持つ別の 3 状態 RK4 過渡、開口を通じた誤差の減少、有限ポートの均等化、トランザクション、不変な幾何を検証します。ウォームな Step/ReadSnapshot 割り当ては、両方の Core 対象に対して 0 のままです。遅延失敗、キャンセル、独立した分岐は、圧力/運動/熱の状態すべてを保持します。一様な非滑らか次数は主張しません。

2 つの移植可能群は、完全な v15 幾何と、偽造された不正な個数/型/単位、欠落/重複レコード、ダウングレード拒否を覆います。本物の v14 ピストンフィクスチャ SHA-256 は `72e0605d00972a58e2f5358aa8cbd44417e81cf1c452a20ab9661eac0919bae0` です。そのフィンガープリント、物理参照、正確な同一ランタイムのアップグレード後リプレイは、すべての事象境界を保持します。以前のフィクスチャは損なわれていません。3 つの統合群は、厳密なドキュメント、セッションのリビジョン/キャンセル/分岐、別の流体/運動台帳を検証します。誤った計量位置の単位は、コンストラクタ範囲エラーとして捉えられるのではなく、単位診断を保ちます。

**18** のラボラトリードキュメントすべてが構造スキーマ検証に合格します。不正なスプール **12** 件は、jsonschema 4.25.1 によって独立に拒否されます。レポート: `artifacts/reports/spool-schema-audit.json`。非ゼロの符号付き行程、ピストンストローク内のランド位置、型付き所有は、追加のコンパイラ検査のままです。

`spool-regulated-pump` 実験は、ティック **20,000 ns** で **3 s** 走り、一致する JSON/移植可能/MCP 境界は **156** です。その動く圧力アクチュエーター、戻しばね/減衰、バイパスは、サンプリングされたバルブコントローラーなしでラインを調圧します。2 N*m の駆動/ブレーキは、明示的な研究負荷です。継承された 2 秒の高圧捕捉基準は、より低い調圧圧力で失敗しました。実験はいま、ゼロスリップとロックモードの表明を保ったまま、実際の捕捉を観測できる長さで走ります。合格させるために、圧力、エネルギー、スリップ状態は補正していません。

| 最終量 | 値 |
|---|---:|
| ライン圧力 | 233956.17402528782 Pa |
| スプール変位 | 0.00016975695474013045 m |
| 計量開口 | 0.08487847737006522 |
| スプール絞り熱 | 2.917614235503143 J |
| 戻り減衰熱 | 0.0006249365922203377 J |
| ポンプ油圧仕事 | 3.3299555096992406 J |
| クラッチ熱 | 260.2402810714738 J |
| 最終クラッチモード/スリップ | Locked / 0 rad/s |

境界すべてにわたって、別の油圧/運動/ばね/パッド/熱の収支の最大誤差は **9.77e-15 J**（表明された境界 1e-8 J）、大域エネルギーは **1.99e-8 J**（境界 1e-6 J）、参照体積在庫は **1.35e-20 m3**（境界 1e-16 m3）です。フィンガープリント `28aa0965d248e280`、最終の Windows/ランタイムハッシュ `180744d025212ef7`。レポート: `artifacts/reports/spool-regulated-pump.json` と `artifacts/reports/spool-evidence-summary.json`。

3 回の逐次 CLI 実行は、それぞれ完全な軌跡を 2 本（受理ティック 300,000）、リプレイ検査すべて、出力境界 156 を含み、**1.183 / 1.230 / 1.153 s**、中央値 **1.183 s** を、通常のデスクトップ負荷で要しました。これは観測されたチェックポイントコストであり、クロスプラットフォームのスループット保証や高速化のエビデンスではありません。行列、ランド勾配、ロールバックバッファは有界でシミュレーション所有です。定常のステッピング/読み戻しは、割り当てなしのままです。

エージェント 0.18.0 は、機械的に調圧された油圧、幾何の単位、噴流力の省略を告知します。実際の MCP 検査は、完全なエクスポート/リプレイと、試みられた開口出力の書き込みの拒否を覆います。Unity のバルブ/アクチュエーター表示と Edit/Play テストは、C# 9 ソースで準備されています。`POWER_UNITY_EDITOR` は未設定です。実際のエディター/Play/Mono/IL2CPP/Player と、新たな Linux/macOS 検証は保留のままです。所有者は、今日の開発をこの数値チェックポイントで終えます。完全な Power! とキャリブレーションは主張しません。ソース/パッケージの配布は、ライセンスとサンプル境界を保持します。

## 2026-09-30: 動的ピストンと接触駆動クラッチ

必須の逐次コマンドは、Windows x64、SDK 10.0.401/ランタイム 10.0.12 で合格しました。

```sh
dotnet run --file tools/Build.cs -- verify
```

- マネージド検査 **209/209**、.NET 10 上でホストされた Standard アセンブリ検査 **164/164**、実際の子サーバー MCP 群 **20/20**。
- Zig **16/16** と C# ABI 検査 **6/6**。歴史的値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルド: 警告/エラー 0。
- ログ: `artifacts/reports/piston-final-2026-09-30.log`。
- **17** のラボラトリーすべてが JSON Schema 検証に合格します。別々の監査はそれぞれ、不正なピストン、電池/デューティー、電圧制御のケース **12** 件を jsonschema 4.25.1 で拒否します。レポートは `artifacts/reports` 下の `piston-schema-audit.json`、`battery-schema-audit.json`、`pressure-controller-schema-audit.json` です。

[油圧ピストン](HYDRAULIC_PISTON.ja.md)は、明示的な質量、変位、チャンバー掃引体積、ばね/減衰、パッド隙間、適合ストローク端を加えます。接触クラッチは、容量をパッド力から導きます。8 つの物理検査群は、ヒンジ仕事と解析微分、別のコンパクトな減衰履歴/解析減衰、滑らかな 2 次細分化を持つ連成ばね/流体振動、有限/背面リザーバーの仕事と体積、区分 RK4 の接触細分化、自由な充填/捕捉/解放、型付き契約、完全なトランザクションを覆います。接触事象をまたぐ一様な次数は主張しません。遅れた数値失敗、キャンセル、分岐、正確なバッチ処理は、状態全体を保ちます。ウォームなコアのステッピングとスナップショット読み取りは、**ゼロのマネージドバイト**を割り当てます。

合成の `piston-actuated-clutch` ラボラトリーは、**5 ms** のサンプリングデューティー制御で、ティック **20,000 ns** の **15 s** を進めます。レポート/移植可能/MCP 境界 **761** 件すべてが、このランタイムで同一のハッシュと観測値を持ちます。自由充填中の圧力はパッド力を生みません。スケジュールされた排出がクラッチを解放し、後の充填がそれを捕捉します。最終境界では:

| 量 | 値 |
|---|---:|
| ピストン変位 | 0.0021772797986273195 m |
| パッド力 | 177.27979862731945 N |
| 静止/滑り容量 | 22.69181422429689 / 11.345907112148446 N*m |
| 前室圧力 | 199053.02928772685 Pa |
| パッド/ストップの貯蔵エネルギー | 0.01571406350067147 J |
| 累積戻り減衰熱 | 0.0025718766359138913 J |

フィンガープリント `46f746398142c258`、最終の Windows/ランタイムハッシュ `3a7b8eee248785d3`。レポート: `artifacts/reports/piston-actuated-clutch.json`。ソースは、接触過渡の間に供給を十分保つため、合成減衰 300 N*s/m を明示的に使います。ソルバーは、その状態をクランプするのではなく、負圧の拒否を保ちます。

### 独立したエネルギー勘定と許容のエビデンス

すべての境界が独立に、ポンプ仕事を適合流体、スライダー運動、戻しばね、パッドエネルギー、絞り/減衰熱と比較し、電池の化学/RC 損失をモーター運動/誘導エネルギー、ポンプ仕事、電気熱と比較し、外部回転仕事をローターエネルギーとクラッチ熱と比較します。

| 勘定 | 実験全体の絶対誤差の最大 | 表明された境界 |
|---|---:|---:|
| 油圧、運動、接触 | 1.56e-13 J | 1e-9 J |
| 電気供給とモーター | 2.48e-8 J | 1e-7 J |
| 共有熱ノード対直接熱履歴 | 2.87e-7 J | 5e-7 J |
| 駆動ローターとクラッチ | 1.16e-6 J | 2e-6 J |
| モデル全体 | 1.42e-6 J | 5e-6 J |

最初の 1e-7 J の油圧表明は、丸められた共有ノード温度から大きなクラッチ熱を引いて、わずかなばね熱を推論していました。それは失敗し、その推論熱は定常運動の近くでさえ減少しました。直接の補償減衰チャンネルが、いまでは物理的な散逸を独立に保持します。上の、より厳しい油圧収支は合格します。熱と回転の蓄積が、残る大域残差を説明します。継承された 1e-6 J の大域しきい値は、この 750,000 ティックの実行には不十分でした。5e-6 J は明示的な長時間実行の数値境界であり、より厳しい解析、流体体積、別々のエネルギー検査が補います。合格を強制するためにエネルギー状態は補正していません。補足監査: `artifacts/reports/piston-evidence-summary.json`。

### 性能の範囲

通常のデスクトップ負荷での 3 回の逐次 CLI 実行は、それぞれ完全な軌跡を **2** 本（受理ティック 1.5 million）、リプレイ検査、出力境界 761 を含みます。経過時間の中央値は、解析微分/減衰履歴の前が **4.007 s**、解析微分と完全なコンポーネント索引履歴では **4.100 s**、コンパクト履歴では **4.234 s** でした。最後の 3 回は 4.234、4.088、4.928 s でした。これらの測定は、高速化や移植可能なスループット保証を確立しません。解析ヤコビアンは、物理長さの摂動と繰り返される接触評価を除きます。コンパクト履歴は、実際のばねスロットだけを割り当ててコピーします。密な作業領域と LU 因子は、有界でキャッシュされ、シミュレーション所有のままです。成功した定常ステッピングとスナップショット読み取りは、割り当て 0 の表明を保ちます。

アセット v14 は、ピストン/背面境界、ストローク/パッドパラメーター、参照される摩擦幾何を格納します。個数、被覆、不正な単位/型、重複/欠落レコード、偽造されたダウングレードは拒否されます。本物の v13 電池フィクスチャは、SHA-256 `67e7bde4dfcc2b8b41f49cadae8f89ff5fc5a1668059e084b7b5d9da02c7c44a`、物理参照、正確な同一ランタイムのアップグレード後リプレイを保ちます。より古いフィクスチャは損なわれていません。エージェント 0.17.0/MCP は、発見、検証、エクスポートされたすべての境界、接触力、リビジョン競合、独立した分岐を行使します。

Unity のスライダー/接触表示と Edit/Play テストは、C# 9 ソースで準備されています。Standard 検査ホストは .NET 10 です。それは Unity エディターを行使しません。`POWER_UNITY_EDITOR` は未設定です。エディター/Play/Mono/IL2CPP/Player と、新たな Linux/macOS のエビデンスは保留のままです。パラメーターは未検証の研究入力です。完全なエンジン、トランスミッション、ECU/TCU、キャリブレーション済みの車両サンプルは未完了のままです。

## 2026-09-30: 有限電池供給とデューティー調圧

必須の逐次コマンドは、Windows x64、SDK 10.0.401/ランタイム 10.0.12 で合格しました。

```sh
dotnet run --file tools/Build.cs -- verify
```

- マネージド検査 **196/196**、.NET 10 上でホストされた Standard アセンブリ検査 **154/154**、実際の子サーバー MCP 群 **19/19**。
- Zig **16/16** と C# ABI 検査 **6/6**。歴史的値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルド: 警告/エラー 0。
- ログ: `artifacts/reports/battery-final-2026-09-30.log`。
- **16** のラボラトリーすべてが JSON Schema に合格します。不正な電池/デューティー **12** 件は、隔離された無視キャッシュ内の jsonschema 4.25.1 によって拒否されます。補足レポート: `artifacts/reports/battery-schema-audit.json`。

有限容量の電池ノードは、アフィン OCV/SOC と分極 RC 分岐を 1 つ加えます。電池モーターは、双方向の平均化デューティー変成器を使います。スイッチされた抵抗アクセサリー負荷は、バス抵抗を共有します。化学/RC とモーター誘導エネルギー、電池/銅/負荷の熱、機械/油圧の輸送は、保存台帳を共有します。電池モーター仕事は内部であり、外部ソース仕事として重複しません。最初の数値検査は、欠落していた電池モーター誘導エネルギーを露出させました。台帳はいまそれを含みます。

エビデンスは、解析的な無負荷分極減衰と抵抗負荷 RC 応答、電荷在庫、独立した 4 状態 RK4 のモーター/電池積分、滑らかな 2 次細分化を覆います。符号付きデューティー、回生充電、並列巻線の等価、デューティー依存の歯車応答、クラッチ/ポンプの結合、完全な遅延枯渇ロールバック、キャンセル、入力拒否、独立した分岐、バッチリプレイ、割り当て 0 が、両方のアセンブリに対して合格します。ランタイム因子と機械応答はシミュレーション所有のままで、変わったデューティー/負荷開口に対して更新されます。

電池調圧ポンプは、物理ティック 100 µs と 5 ms のデューティーレギュレーターを使います。アクセサリーパルスは、シミュレーション内で測定されたバス電圧低下を引き起こします。レポート/移植可能/MCP 境界 **761** 件すべてが一致します。15 s で SOC は **0.6269678451**、残電荷は **31.3483922575 C**、端子電圧は **12.6056975839 V**、分極は **0.0207555849 V**、放電電流は **0.2052072574 A** です。圧力は、目標 200000 Pa に対して **200828.2935823 Pa** で終わります。最後にサンプリングした誤差は **-825.4441034 Pa**、積分/保持デューティーは **0.0642978516 / 0.0629221114** です。最終エネルギー残差は約 `2.13e-7 J` です。フィンガープリント `40d4fcbab9cad8f8`、最終の Windows/ランタイムハッシュ `803d9adef384cd35`。レポート: `artifacts/reports/battery-regulated-pump.json`。電荷容量 50 C は、明示的に小さな合成検証在庫であり、OEM 電池測定ではありません。すべての境界が、切り分けた電気エネルギーと、重複したソース仕事がないことを検査します。

アセット v13 は、電池の OCV/抵抗/キャパシタンス/熱パラメーターと、デューティー制御の周期/ゲイン/境界/初期積分を保持します。再署名された不正な型、個数、単位、欠落/重複拡張、偽造されたダウングレードは拒否されます。本物の v12 調圧ポンプフィクスチャは、そのダイジェスト、フィンガープリント、物理参照、同一ランタイムのアップグレード後リプレイを保ちます。以前のフィクスチャと、制御されないモデルフィンガープリントは変わっていません。エージェント 0.16.0/MCP は、電池の発見、完全な実験/エクスポートリプレイ、デューティー所有、無効なアクセサリー書き込み、リビジョン、独立した電池/制御の分岐を検証します。

Unity の電池/電気/デューティー表示と、インポート/Play のライフサイクルテストは準備されています。実際のエディター/Play/Mono/IL2CPP/Player のエビデンスと、新しい Linux/macOS 検査は保留のままです。一定のアフィン電池パラメーター、理想コンバーター、規定されたアクセサリー/バルブスケジュールは、BMS/化学/経年、PWM/電流制御、コンタクター/故障、アクチュエーター機構、完全な ECU/TCU、完全な DCT/AT、残るエンジン挙動、車両キャリブレーションを確立しません。パラメーターはすべて `unverified` のままです。完全な Power! の目標は未解決のままです。

## 2026-09-30: サンプリング圧力制御のチェックポイント

必須の逐次コマンドは、Windows x64 と SDK 10.0.401/ランタイム 10.0.12 で合格しました。

```sh
dotnet run --file tools/Build.cs -- verify
```

- マネージド検査 **185/185**、.NET 10 上でホストされた Standard アセンブリ検査 **146/146**、実際の子サーバー MCP 統合群 **18/18**。
- Zig **16/16** と C# ABI 検査 **6/6**。歴史的値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++/Lua ファイルは 0 です。Release ビルド: 警告/エラー 0。
- ログ: `artifacts/reports/pressure-control-final-2026-09-30.log`。
- **15** のラボラトリーすべてがモデル JSON Schema に合格します。不正なコントローラー **12** 件は構造的に拒否されます。補足監査は、隔離された無視キャッシュ内の jsonschema 4.25.1 を使います。レポート: `artifacts/reports/pressure-controller-schema-audit.json`。

`pressure_controller` は油圧ノードを読み、直流モーター電圧入力を所有します。サンプルは時刻 0 と、ティックに整列した周期の整数倍で起き、電圧はサンプルの間保持されます。最初のサンプルは、供給された初期積分を保ちます。条件付き積分は、電圧飽和のさらに奥への増分を防ぎます。コントローラー状態 4 つと保持入力は、完全なロールバック、キャンセル、分岐、ハッシュ、割り当て 0 のステッピングに参加します。外部電圧の上書きは、対処可能な `controlled_input` エラーで拒否されます。[契約](HYDRAULIC_PUMP.ja.md#sampled-pressure-regulation)を参照してください。

独立した数値エビデンスには、別にプログラムされたサンプリング PI/RK4 のモーター/軸/圧力プラントが含まれます。制御周期を 10 ms に固定して物理ティックを半減すると、そのサンプリング参照への滑らかな 2 次収束を示します。これは、連続時間コントローラーへの 2 次収束の主張ではありません。正確な定圧テストは、サンプル/ホールド、事象端点の順序、分岐のクロック位相を検証します。飽和とアンワインド、不正な単位/周期/所有、状態容量、遅れた算術失敗のロールバック、キャンセル、独立したメモリ、割り当て検査は、両方の Core 対象アセンブリに対して走ります。到達できない目標は実行とリプレイに成功しますが、指令が飽和したまま積分が保持される間、追跡 KPI は失敗します。

アセット v12 は、目標、整数周期、ゲイン、電圧限界、初期積分を持つ完全な 80 バイト制御レコードを運びます。型付き被覆、有界な個数、不正な単位/レコード、重複/欠落拡張、偽造されたダウングレードは拒否されます。本物の v11 燃焼ポンプフィクスチャは、ライターが変わる前に取得されました。その元の SHA-256 とフィンガープリントは固定のままです。同一ランタイムのアップグレード後リプレイと物理参照は、以前のフィクスチャすべてと、変わらない非制御モデルとともに合格します。

`pressure-regulated-pump` 実験は、物理ティック 100 µs、制御サンプル 5 ms、設定点 300/350/200 kPa と、スケジュールされたクラッチ充填/排出の外乱を使います。レポート、移植可能、MCP の境界 **757** 件すべてが一致します。15 s で、ライン圧力は目標 200000 Pa に対して **200550.7972096 Pa** です。最後にサンプリングした圧力は **200544.9882311 Pa**、誤差 **-544.9882311 Pa**、積分 **0.8124749429 V**、保持電圧 **0.8015751783 V** です。モーター電流は **0.5964870315 A**、ポンプ軸速度は **2.0526093297 rad/s** です。モデルフィンガープリント `67e8edb13dc42f42`、最終の Windows/ランタイム状態ハッシュ `44342c02cd41f3c6`。レポート: `artifacts/reports/pressure-regulated-pump.json`。テストはまた、すべてのレポートサンプルで電気仕事を駆動/負荷の機械境界から切り分け、体積/エネルギー残差を検査します。

エージェント 0.15.0 は、制御契約、次元付きゲイン、所有入力エラー、例を公開します。実際の MCP テストは、完全な実験/エクスポートリプレイ、遮断された電圧書き込み、設定点更新、リビジョン、コントローラー分岐、親の独立性を行使します。Unity はいま、レギュレーター/センサー/指令の表示と、インポート/Play のリセット/リプレイテストを準備します。実際のエディター/Play/Mono/IL2CPP または Player のエビデンスは得られていません。新しい Linux/macOS 検証も保留のままです。規定されたバルブスケジュールと理想センサー/電圧源は、完全な ECU/TCU、電池/PWM、センサー動特性、アクチュエーター機構、完全な DCT/AT、残るエンジン挙動、測定されたキャリブレーションを実装しません。研究パラメーターとサンプルパラメーターはすべて `unverified` のままです。完全な Power! の目標は未解決のままです。

## 2026-09-30: 再開したポンプ損失と電気供給のチェックポイント

所有者が開発を再開しました。ソース変更は、.NET SDK 10.0.401 とランタイム 10.0.12（設定された `latestPatch` ロールフォワード）の Windows x64 上でローカルに検証されました。ベースコミットは `d266095` です。これらの変更は、検証時点では未コミットでした。

```sh
dotnet run --file tools/Build.cs -- verify
```

- マネージド検査 **174/174**、.NET 10 上でホストされた Standard アセンブリ検査 **138/138**、実際の子サーバーに対する MCP 群 **17/17**。
- Zig 検査 **16/16** と C# ABI 検査 **6/6**。歴史的値 **176** 件すべてが正確に一致します。ソース監査は C/C++/Lua ファイル 0 を保ちます。Release ビルド: 警告/エラー 0。
- ログ: `artifacts/reports/pump-assembly-final-2026-09-30.log`。より以前のベースライン修復だけでは、`resume-baseline-2026-09-30.log` で 165/165、132/132、15/15 が合格しました。

先行する [CI 実行 35809732259](https://github.com/Water-Run/Power/actions/runs/35809732259) は Linux で合格し、Windows/macOS ではアセット検査 4 件が失敗しました。失敗はいずれも、元のリプレイとアップグレード後の再生が一致した後、元の Linux フィクスチャ実行からハードコードされた最終状態ハッシュのところでだけ起きました。フィクスチャファイルのダイジェストとモデルフィンガープリントは正確なままです。テストはいま、同一ランタイムのハッシュ一致を保ち、文書化されたチェックポイントの物理参照を、公開された精度を反映する明示的な許容とともに使います。歴史的ハッシュはフィクスチャの来歴に記録されたままです。この Windows 実行は、観測された失敗をローカルに修復します。新しい Linux/macOS CI 結果は確立しません。

`HydraulicPumpAssembly` は、理想ポンプ、出口から入口への圧力漏れ、接地された粘性軸摩擦を構成します。独立したエビデンスは、符号付き領域すべてと受動パワー恒等式、解析的な減衰軸/圧力運動、滑らかな 2 次細分化、有限入口在庫、リザーバー仕事、RL モーター/軸/圧力 ODE の独立 RK4 積分、解析的な電気平衡、完全な遅延失敗ロールバック、キャンセル、分岐、不変性、割り当て 0 のステッピングを覆います。両方の対象アセンブリが同じ検査を走ります。損失 0 の燃焼実験は、元のラボラトリーの共有物理観測量を、宣言された許容内で再現します。

`fired-pump-losses` ラボラトリーは、一致するレポート/移植可能/MCP 境界 **89** を持ちます。そのモデルの計数状態は 60 です。0.8 s で、ポンプ仕事は **52.6573534421 J**、漏れ熱は **8.6081420133 J**、合算ポンプ損失熱は **41.0517855370 J**、ポンプ熱ノードは **300.4105178554 K** に達します。最終クランク速度は **68.6812975063 rad/s**、ライン圧力は **1.0581382360 MPa** です。エネルギー残差は約 `-6.13e-10 J` です。フィンガープリント `524661ea3d721bbc`。レポート: `artifacts/reports/fired-pump-losses.json`。

`electric-pump` ラボラトリーは、2 s にわたる一致境界 **106** を持ちます。その RL モーター、別のポンプ軸、漏れ、抵抗、リリーフ、適合ラインが、スケジュールされた圧力クラッチの充填/排出/再捕捉を駆動します。外部油圧仕事は **0** です。最終ポンプ軸速度は **67.0570291504 rad/s**、電流は **5.3148298325 A**、ライン圧力は **0.5606191525 MPa**、クラッチスリップは `1e-8 rad/s` 未満です。ポンプ仕事は **3.6117807126 J**、漏れ熱は **0.3597803209 J** です。エネルギー残差は約 `5.85e-10 J` です。フィンガープリント `d8f8fedfdce59003`。レポート: `artifacts/reports/electric-pump.json`。検査は、電気仕事を別の駆動/負荷軸境界から切り分け、電動ポンプが動いていても密封バルブが圧力駆動を防ぐことを検証します。

エージェント 0.14.0 は、構成、単位、パワーの意味、両方の例を告知します。変わらない JSON スキーマとアセット v11 は通常のコンポーネントを運びます。新しい形式やコンポーネント種別は導入されていません。14 のラボラトリーが逐次ビルドツールでエクスポートと実行を行い、以前はエクスポート専用だった燃焼ポンプ CLI レポートを含みます。

Unity のインポート/Play リプレイ、リセット、クリーンアップのテストは、両方の新しいアセットに対して準備されています。`POWER_UNITY_EDITOR` は未設定で、ピン留めされたエディターは標準のインストールディレクトリに見つかりませんでした。実際のエディター/Play/Mono/IL2CPP またはデスクトップ Player のエビデンスは得られていません。新しい Linux/macOS 検証も保留のままです。一定の損失値、規定された指令、サンプルパラメーターはすべて `unverified` のままです。測定されたマップ、電池/制御/レギュレーター/ピストンの動特性、完全な DCT/AT と ECU/TCU、残るエンジン挙動、キャリブレーション済みの車両サンプル、リリース受け入れは未完了のままです。

## 2026-09-22 終了チェックポイント: シャフト駆動ポンプと圧力リリーフ

理想的で可逆な容積式ポンプ、明示的な有限/リザーバー入口、有限コンダクタンスの一方向圧力リリーフを加えました。ポンプ速度と油圧は、気筒/コンバーターのニュートン求解に加わります。圧力クラッチ容量は、拘束反復の内側で更新されます。受理された軸/流体輸送、リザーバー仕事、参照体積、熱損失は、完全なトランザクション状態を共有します。JSON/スキーマ、アセット v11、エージェント 0.13.0、MCP の発見、燃焼ポンプラボラトリーは、同じ定義を使います。

必須の逐次検証は成功して完了しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージド検査 **165/165**、.NET 10 上でホストされた Standard アセンブリ検査 **132/132**、実際の子サーバープロセスに対する MCP 群 **15/15**。
- Zig テスト **16/16** と Python ABI テスト **6/6**。保持された歴史的数値 **176** 件すべてが正確に一致します。ソース監査は C/C++/Lua ファイル 0 を保ちます。
- Release コンパイル: 警告とエラーは 0。ログ: `artifacts/reports/pump-integration-verify.log`。

独立したエビデンスには、両方向の理想パワー恒等式、解析的な軸/コンプライアンス振動、閉じた入口在庫、逆モータリング、歯車付きポンプ反力、正確な中点リリーフ減衰、調圧された定負荷平衡、解析的な滑りクラッチの圧力フィードバック解が含まれます。滑らかな振動子とクラッチフィードバックの細分化は 2 次へ近づきます。捕捉、分岐の独立性、キャンセル、遅れた数値失敗、再試行、負圧拒否、割り当て 0 のステッピングも合格します。最初の割り当てテストは、自身のステータス整形の中の割り当てを露出させました。整形はいま失敗時に限られ、測定されたホットループの割り当ては 0 バイトです。

アセットテストは、入口圧力/トポロジーとリリーフ設定を保持し、不正で重複した拡張、無効な次元/個数、偽造されたダウングレードを拒否します。本物の v10 燃焼油圧フィクスチャは、アップグレード後にフィンガープリント `01b69cb3abe52211` と最終ハッシュ `46a01d103e6159d3` を保ちます。以前のフィクスチャダイジェストと軌跡も合格します。

燃焼ポンプラボラトリーは、50,000-ns ティックの 0.8 s にわたる、一致するレポート、移植可能、MCP 境界 **89** を持ちます。その計数状態 56 には、4e-12 m³/Pa の供給ライン、理想的な 1e-6 m³/rad のクランク駆動ポンプ、コンダクタンス 1e-9 m³/(s·Pa) の 1e6-Pa リリーフ設定が含まれます。初期油圧エネルギーは明示的に 3 J です。ポンプ仕事は **53.9425016232 J**、外部油圧仕事は **0 J**、リリーフ熱は **45.0264051429 J** です。最終ライン圧力は **1.0697262404 MPa**、クランク/タービン速度は **69.7555356890 rad/s**、負荷速度は **6.6433843513 rad/s**、トランスミッション熱ノード温度は **301.5306383749 K** です。全エネルギー残差は `1.0671e-9 J`、参照体積残差は `3.0493e-20 m³` です。フィンガープリント `d0bd8f29a706fd89`、最終ハッシュ `572150ab5d66a2f6`。レポート: `artifacts/reports/fired-pump.json`。

12 のラボラトリードキュメントすべてが JSON Schema に合格します。不正なポンプ/リリーフ 10 件は拒否されます。監査: `artifacts/reports/pump-schema-audit.json`。Studio のポンプポート表示とインポート/Play のライフサイクルテストは準備されています。`POWER_UNITY_EDITOR` は未設定です。エディター、Play Mode、IL2CPP は未検証のままです。これらのマネージド検査は Unity のエビデンスではありません。

開発は、所有者の依頼によりここで一時停止しています。ポンプ損失/制御、レギュレータースプールとアクチュエーターピストンの動特性、完全な DCT/AT、ECU/TCU、より豊富なエンジン挙動、キャリブレーション済みの車両サンプル、デスクトップ受け入れは未完了のままです。[ポンプ契約](HYDRAULIC_PUMP.ja.md)と[開発ステータス](DEVELOPMENT_STATUS.ja.md)を参照してください。

## 2026-09-22: 油圧ネットワークと圧力操作トランスミッション

適合油圧ノード、線形および正則化された乱流の絞り、明示的なリザーバー圧力、圧力操作クラッチを加えました。油圧と体積/仕事/熱の履歴は、内部捕捉試行とバッチ全体のトランザクションに参加します。JSON/スキーマ、アセット v10、エージェント能力 0.12.0、燃焼油圧ラボラトリーは、これらの定義を共有します。[方程式と限界](HYDRAULIC_NETWORK.ja.md)を参照してください。

Linux 上でローカルに検証しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージド検査 **154/154** と、.NET 10 上の Core/Assets Standard アセンブリ検査 **123/123**。
- 実際の子サーバープロセスに対する MCP 群 **14/14**。
- Zig **16/16** と Python ABI 検査 **6/6**。歴史的値 **176** 件すべてが正確に一致します。
- Release ビルドの警告/エラーは 0 です。ソース監査は合格します。
- ログ: `artifacts/reports/hydraulic-integration-verify.log`。

新しい物理エビデンスには、符号付き流れ/受動性/範囲の検査、解析的な RC 充電、閉じた均等化、正確なリザーバー仕事と熱の恒等式、非線形流れの独立 RK4 積分、圧力と圧力駆動クラッチインパルスの 2 次細分化、予圧と捕捉/解放が含まれます。受理された油圧/クラッチ履歴の後の失敗、キャンセル、無効な入力、分岐、バッチ処理は、完全なトランザクションを保ちます。捕捉とスナップショット読み取りは、ウォームアップ後に 0 バイトを割り当てます。過大な排出ステップは、状態を変えずに負のゲージ圧を拒否します。

移植可能なリプレイは、実装中に省かれていたリザーバー圧力フィールドを露出させました。v10 の絞りレコードはいまそれを明示的に運び、ラウンドトリップテストは完全な物理記述子とすべてのリプレイ境界を比較します。再署名された不正レコード、重複/欠落拡張、誤った次元、無効なアクチュエーターポート、油圧だけのノードダウングレードは拒否されます。本物の v9 フィクスチャ SHA-256 `96a78326ae2f2e8dd4a434fb81fbe88f4a19156cbf13cf069a7bd4e798e93c9f` は、アップグレード時にフィンガープリント `839d03901973668d` と最終状態 `834a679376b7a6fd` を保ちます。より古いフィクスチャは残ります。

燃焼油圧ラボラトリーは、50,000-ns ティックの 0.8 s にわたる、一致するレポート/移植可能/MCP 境界 **89** を持ちます。フィンガープリント `01b69cb3abe52211`、最終ハッシュ `46a01d103e6159d3`。最終クランク/タービン速度は 70.94321138 rad/s、負荷速度は 6.75649632 rad/s です。リザーバーは 8 J を供給し、絞りは 7 J を散逸し、油圧の貯蔵エネルギーは 1 J 増えます。コンバーター熱は 48.80297187 J、ロックアップ熱は 32.89304173 J、変速クラッチ/ブレーキ熱は 119.31915873 J と 60.16098886 J です。共有熱ノードは 301.34088081 K に達します。全エネルギー残差は `1.0896e-9 J`、参照体積残差は `-1.0804e-18 m³` です。正味の外部ソース仕事は -65.07102675 J で、油圧供給、負荷、気筒背圧仕事を含みます。それは負荷だけの仕事の直接測定ではありません。

11 のラボラトリードキュメントすべてがスキーマに対して検証されます。不正な油圧契約 10 件は構造的に拒否されます。コンパイラは次元/トポロジー/範囲の検査を加えます。監査: `artifacts/reports/hydraulic-schema-audit.json`。Studio の油圧表示とインポート/Play テストは準備されていますが、`POWER_UNITY_EDITOR` は未設定です。実際のエディター、レンダリング、Play Mode、Player/IL2CPP は未検証です。ポンプ/レギュレーター、ピストンとアキュムレーターの動特性、完全な DCT/AT、エンジン/制御、キャリブレーション済みサンプルは未解決のままです。

下にあるより以前のソース仕事の記述は、いま正味の外部仕事を明示的に識別します。その台帳には気筒背圧が含まれるため、その大きさは負荷だけの出力仕事と表記してはいけません。これはエビデンス記述の訂正であり、物理の変更ではありません。

## 2026-09-22: 連成トルクコンバーターと燃焼ロックアップ/変速ラボラトリー

明示的で符号付きのコンバーターマップ 4 つ、受動補間の検証、静止ステーター反力、流体熱、歯車拘束とクラッチ事象に統合されたコンバーター/気筒の結合求解を加えました。JSON/スキーマ、移植可能 v9、エージェント能力 0.11.0、`fired-converter` の例は、この契約を共有します。Studio 表示とエディター/Play テストは準備されています。[CONVERTER_NETWORK.ja.md](CONVERTER_NETWORK.ja.md)を参照してください。

完全な逐次コマンド:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

ローカル Linux のエビデンス:

- マネージド検査 **143/143**。.NET 10 上の Core/Assets Standard アセンブリ検査 **114/114**。
- 実際の子サーバーに対する MCP 群 **13/13**。
- Zig **16/16** と Python ABI テスト **6/6**。歴史的数値 **176** 件すべてが正確に一致します。
- Release ビルド: 警告/エラー 0。ソース監査は合格します。
- ログ: `artifacts/reports/converter-integration-verify.log`。

新しい検査は、符号付きマップと参照部材の連続性、ステーター/エネルギー収支、内部の受動性違反、厳密な単位、不変な点の所有、オーバーフロー失敗、解析的な流体継手とストール、2 次細分化、後進/惰行/逆回転、共有ポート、熱/外部損失の経路付け、歯車の反映、並列ロックアップを覆います。失敗、キャンセル、分岐の検査は完全な状態を保ちます。内部捕捉は、ウォームアップ後に 0 バイトを割り当てます。移植可能検査は、再署名された不正な個数、誤った索引/単位、重複マップ、ダウングレードを拒否します。本物の v8 フィクスチャは、読み取り時またはアップグレード時に SHA-256 `6872f857bc521ed114d6eea5837cbb380a01f374ddfe7e829b30afa2c44fe0aa`、フィンガープリント `6703f00c995e6b62`、最終状態 `b328de221532fbae` を保ちます。より古いフィクスチャは変わっていません。

0.8 s の燃焼コンバーター実験は 50,000-ns ティックを使い、レポート、移植可能アセット、MCP を通して境界 **87** 件すべてを正確にリプレイします。フィンガープリント `839d03901973668d`、最終ハッシュ `834a679376b7a6fd`。ポンプ/タービン速度は 73.37747546 rad/s、負荷速度は 6.98833100 rad/s です。流体熱は 24.27663069 J、ロックアップ熱は 22.84709072 J、変速クラッチ熱は 157.18199410 J、ブレーキ熱は 83.42288714 J です。熱ノード 5 は 301.43864301 K で終わり、全エネルギー残差は `3.2969e-11 J` です。正味の外部ソース仕事は -63.19344680 J で、負荷と気筒背圧仕事を含み、追跡された燃料は 2049.02269691 J を放出します。これらは合成の数値出力です。

50,000/25,000/12,500/6,250/3,125 ns の 5 段階検討は、最も細かい実行に対する最終クランク速度、流体熱、ロックアップ熱の、結合された正規化距離が縮むことと、絶対差がそれぞれ 0.0002 rad/s または J 未満であることを検証します。個々の熱差はクラッチ事象の近くで非単調です。一様な連成収束次数は主張しません。最も細かい実行は 73.37753852 rad/s、24.27656820 J、22.84711838 J を与えます。別の滑らかな解析テストは、3.9 を超える細分化係数を保ちます。

実際の Unity エディター、Play Mode、レンダリング、IL2CPP は未検証のままです。`POWER_UNITY_EDITOR` は未設定です。完全なエンジン挙動、DCT/AT トポロジー、油圧、制御、キャリブレーション済みの車両サンプルは未解決のままです。準定常マップは、流体動力学や測定されたコンバーター性能を確立しません。

## 2026-09-22: 連成理想歯車と燃焼遊星トランスミッション

理想歯車と 3 ポート遊星拘束は、いま電気機械、気筒、クラッチの求解を共有します。直接の拘束射影は、両立する運動と初期相対位相を保ちます。ポートごとの平均反力は、観測可能でトランザクション付きです。JSON/スキーマ、アセット v8、CLI/MCP、Studio は同じトポロジーを使います。[歯車契約と数値上の限界](GEAR_NETWORK.ja.md)を参照してください。

完全な逐次コマンドは、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **131/131**。
- .NET 10 上でホストされた Core/Assets Standard アセンブリ検査 **105/105**。
- 実際の子サーバー MCP 群 **12/12**。
- Zig 群 **16/16**、Python ABI テスト **6/6**、正確に一致する歴史的ベースライン値 **176**。ソース監査は C/C++ または Lua の実装ファイルを見つけません。
- Release ビルドは警告/エラー 0 を報告します。ログ: `artifacts/reports/gear-integration-verify.log`。

9 つのグラフ群は、正/負の比と自由な遊星運動/反力を独立した正確な参照と比較し、多段の換算慣性と安定 ID の順序、RL モーター/熱と反応気筒の等価、解析的な縮小/直接変速の捕捉と熱を比較します。拘束された振動子は、2 次収束とエネルギー保存を示します。受理された変速接頭辞の後の完全なロールバック、キャンセル、分岐の独立性、正確なバッチリプレイ、割り当て 0 が検査されます。割り当ての被覆には、可変因子を持つ内部捕捉が含まれます。ランク、初期速度、ポート、比、未対応パラメーターの診断は明示的です。

2 つのアセット群は、3 ポートトポロジー、すべての再生境界、不正な個数、欠落/重複/誤った種別のレコード、無効なキャリア、ダウングレードされた歯車の試みを覆います。本物の v7 燃焼クラッチフィクスチャは、アップグレード後にフィンガープリント `197be44884deee90` と最終ハッシュ `28bf5335d8e35cde` を保ちます。より古いフィクスチャと歯車のないモデルは変わっていません。2 つのマネージド統合群は、厳密な JSON/エージェント契約、リビジョン/キャンセル/分岐の挙動、成功した実行と合格する KPI の区別を加えます。

新しい燃焼遊星ラボラトリーは、代替バッチ、移植可能な再生、MCP にわたって **一致する境界 84** を持ちます。その 0.8 秒の昇段/降段実験は、正味の外部ソース仕事 **-56.83157714 J** を記録し、サン/リングクラッチで **254.52399968 J**、リングブレーキで **156.31560557 J** を生成します。熱ノードは **302.05419803 K** で終わります。クランク/負荷速度は **76.81548837 / 7.31576080 rad/s** で、リングは保持されます。最終エネルギー残差は **2.51020538e-10 J** です。フィンガープリントは `6703f00c995e6b62`、最終ハッシュは `b328de221532fbae` です。ソース/レポートは `assets/labs/fired-planetary.power.json` と `artifacts/reports/fired-planetary.json` です。パラメーターは合成のままで、`unverified` です。変速スケジュールを無効にすると、サン/リングクラッチ熱が除かれ、負荷運動が変わります。

Studio には、模式的な 3 ポート遊星と終減速の表示があり、インポート、変速リプレイ、リセット、クリーンアップのテストが準備されています。`POWER_UNITY_EDITOR` は未設定です。エディター/Play/IL2CPP のエビデンスは主張しません。完全な DCT/AT トポロジー、コンバーター、油圧、ECU/TCU、残るエンジン挙動、測定された車両キャリブレーション、リリース受け入れは未解決のままです。

## 2026-09-22: 独立した理想歯車と遊星の参照

一定の外部トルク向けに、不変な `IdealGearPair` と `SimplePlanetaryGear` の原始素を加えました。結果は、部材速度、変位、反力トルク、仕事、運動エネルギー変化、残差を公開します。初期速度は拘束を満たさなければなりません。有限スリップの同期は推論しません。[方程式、符号、限界](IDEAL_GEARS.ja.md)を参照してください。

完全な逐次コマンドは、キャッシュされた SDK 10.0.400/ランタイム 10.0.11 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **118/118** と、.NET 10 上でホストされた Core/Assets Standard アセンブリ検査 **94/94**。新しい 8 群が各 Core 対象に対して走ります。
- 実際の子サーバー MCP 群 **11/11**、Zig 群 **16/16**、Python ABI テスト **6/6**。歴史的ベースライン値 **176** 件すべてが正確に一致します。ソース監査は C/C++ または Lua の実装ファイルを見つけません。
- Release ビルドの警告/エラーは 0 です。ログ: `artifacts/reports/ideal-gear-reference-verify.log`。

新しい検査は、正/負の歯車比、換算慣性、部材ごとのインパルス収支、反力パワー 0、独立した遊星拘束力の動力学、保持部材の 3 条件、サン/リング直結を覆います。保持負荷とロック負荷は明示的です。定負荷の結果は、速度反転を含め、分割された区間と一致します。正弦負荷の中点サンプリングは、両方の原始素について、区間半減あたり約 4 倍の誤差減少で、独立積分へ収束します。

決定的な掃引は、**参照あたり 2,500 ケース**を含みます。**各原始素の 10,000 回の評価**はマネージドメモリを割り当てません。独立した並行呼び出し側は、不変パラメーターだけを共有します。無効な値、両立しない初期速度、コンストラクタの条件、算術オーバーフロー、有限な力の打ち消し誤差は、部分結果なしで拒否します。高変速比の回帰は、ほぼ等しいトルクの引き算で失うのではなく、物理的に必要な小さな反力を保ちます。

グラフソルバーとアセット v7 の意味論は変わっていません。既存のラボラトリー、移植可能、MCP のリプレイ検査は合格したままです。これらの原始素は、まだ連成トランスミッション部品、エージェントツール、変速シミュレーション、キャリブレーションされたモデルではありません。実際の Unity エディター/Play/IL2CPP 検証は保留のままで、エンジンの残り、DCT/AT、油圧、制御、完全でキャリブレーション済みの車両目標も同様です。

## 2026-09-22: 連成クラッチと燃焼エンジン負荷の統合

クラッチの静止/動摩擦反力は、いま電気機械/気筒の求解を共有し、有界な内部捕捉/逆転事象と摩擦熱の経路付けを持ちます。位相、平均出力、補償熱は、トランザクション付きでハッシュされます。JSON/スキーマ、CLI/MCP、アセット v7、Studio は同じコンポーネントを消費します。v1–v6 リーダーはサポートされたままです。[方程式と明示的な数値限界](CLUTCH_NETWORK.ja.md)を参照してください。

完全な逐次コマンドは、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **110/110**。
- .NET 10 上でホストされた Core/Assets Standard アセンブリ検査 **86/86**。
- 実際の子プロセス MCP 統合群 **11/11**。
- Zig 群 **16/16** と Python ABI テスト **6/6**。歴史的値 **176** 件すべてが正確に一致します。ソース監査は C/C++ または Lua の実装ファイルを見つけません。
- Release ビルドは警告とエラー 0 を報告します。ローカルログは `artifacts/reports/clutch-integration-verify.log` です。

新しい物理エビデンスは、グラフを正確な定負荷 `ClutchPair` と、内部係合と逆転、正/負の比、両方の熱の行き先を通して比較します。ロックされたモーター/電流と、反応気筒の圧力/燃料軌跡は、解析的に合成した慣性を持つ別モデルと一致します。ばね/ブレーキ振動子は、3 回の逆転と第 4 折り返し点での最終捕捉を通して、区分正弦運動と一致します。ティックを半減すると誤差は 3.7x を超えて減ります。3 クラッチのループは、冗長拘束と同時係合を、保存された運動とエネルギーとともに行使します。静止解放は飽和を必要とします。根の解決の残りが、偽の第 2 逆転を作ることはできません。

完全な複数ティックのロールバックは、受理された加熱/捕捉の接頭辞と、後の数値過負荷の後に検査されます。スケジュールされたリプレイ、キャンセル、分岐の独立性、不変な所有、割り当て 0 は保持されます。割り当て検査には、繰り返される内部逆転事象が含まれ、候補コピーと可変因子を行使します。これらのテストが支えるのは文書化されたソルバー範囲であり、任意に大きいティックのハイブリッド精度ではありません。

新しい `fired-clutch` ラボラトリーは、代替バッチ、移植可能な再生、MCP にわたって、正確に一致するレポート境界を 67 持ちます。その 0.6 秒のレポートは、負荷と気筒背圧を含む正味の送り出された外部仕事 96.74607609 J、クラッチ熱 191.55570747 J、最終エンジン/負荷速度 68.58488546 rad/s、最終エネルギー残差 1.79e-10 J を記録します。フィンガープリントは `197be44884deee90`、最終状態ハッシュは `28bf5335d8e35cde` です。クラッチ熱ノードは 300.95777854 K に達します。ソースと結果は `assets/labs/fired-clutch.power.json` と `artifacts/reports/fired-clutch.json` です。パラメーターは合成のままで、`unverified` です。

アセット v7 は容量とチャンネルをラウンドトリップし、不正/欠落/重複した拡張と無効なダウングレードを拒否し、本物の v6 燃焼気筒フィクスチャのダイジェスト、フィンガープリント、アップグレード後リプレイを保ちます。より以前のモデルハッシュは変わっていません。厳密な JSON/エージェント検査は、対処可能なエラー、入力/リビジョンの原子性、成功した実行と合格する KPI と測定されたキャリブレーションの区別を保ちます。

Studio のクラッチプレート、名前付き位相出力、インポート/ライフサイクルテストは準備されています。`POWER_UNITY_EDITOR` はまだ未設定です。エディター、レンダリング、Play Mode、IL2CPP は未検証のままです。DCT/AT トポロジー、遊星セット、トルクコンバーター、油圧、制御、完全なエンジン挙動、キャリブレーション済みの車両サンプルは未完了のままです。

## 2026-09-22: マネージドなドライクラッチ則と定負荷参照

不変な静止/動摩擦トルク容量則 `DryClutch` と、正確な定負荷の 2 慣性または対地ブレーキ参照 `ClutchPair` を加えました。スリップ 0 の事象は区間の内側で解決され、その後に拘束運動か逆転が続きます。結果は、運動、角前進、反力モード、インパルス、熱、外部仕事、エネルギー変化を公開します。[方程式、API、実装境界](CLUTCH_PHYSICS.ja.md)を参照してください。

逐次コマンドは、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **99/99** と、.NET 10 上でホストされた Standard アセンブリ検査 **77/77**。同じ新しいクラッチ群 10 が両方の対象に含まれます。
- 実際の子プロセス MCP 統合群 **10/10**。
- Zig 群 **16/16** と Python ABI テスト **6/6**。歴史的数値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++ または Lua の実装ファイルは 0 です。
- Release ビルドは警告とエラー 0 を報告します。完全な出力はローカルに `artifacts/reports/clutch-kernel-verify.log` へ保持されます。

物理エビデンスは、解析的な係合、正確な静止負荷の分担、離脱、逆転、端点事象、部分係合、対地ブレーキ、符号付き歯車比を覆います。テストは、実装のエネルギーカウンタだけを比較するのではなく、運動量、積分した外部仕事、絶対運動エネルギーを独立に検査します。慣性 0.2 と 0.8 kg m2、初期速度 100 と 0 rad/s、滑り容量 10 Nm の対は、1.6 s 後に 20 rad/s で同期し、熱 800 J を生成します。

定負荷解は、ハイブリッド事象を横切って切る区間分割のあいだで一致します。中点で凍結した正弦負荷は、独立した速度、角度、熱の積分に対し、半減あたり 3.8x を超えて収束し、テストした SI 出力での最も細かい最大誤差は 2e-5 未満です。決定的な 2,000 ケースの範囲掃引は、保存と繰り返し評価を検査します。それは、逆転中の滑り継続時間の 1 ulp の過大計数を見つけ、修正しました。無効なデータと、算術/事象解決の失敗は、部分結果を公開しません。ウォームアップした切り分け測定経路は、10,000 区間について割り当て 0 を記録します。

これはスタンドアロンの Core 物理原始素であり、**まだコンパイル済みグラフ要素ではありません**。軸/モーター/気筒の結合、複数クラッチ拘束、熱の経路付け、トランザクション付きハイブリッド状態、JSON/アセット/MCP 表現、Studio 統合は保留のままです。既存のグラフフィンガープリント、7 つのラボラトリー実験、アセット v6 の意味論は変わっていません。それらの以前の燃焼エビデンスは下に保持されます。

`POWER_UNITY_EDITOR` は未設定のままです。これらの Standard アセンブリテストは、実際の Unity インポート、Play Mode、IL2CPP の挙動を確立しません。車両パラメーターはすべて `unverified` のままです。新しい原始素は、トランスミッション、制御、キャリブレーション済みパワートレインを完了しません。

## 2026-09-22: 予混合燃焼、輸送される反応物と燃焼負荷仕事

ガスノードへの任意の燃料/新鮮空気/生成物の追跡と明示的なリザーバー分率、およびクランク参照の `premixed_combustion` コンポーネントを加えました。規定された Wiebe ハザードは律速反応物を消費し、不可逆なクランク履歴を蓄え、化学エネルギーを熱エネルギーへ変換します。熱のプレビューは保存的なクランク仕事に参加します。[モデル、方程式、限界](PREMIXED_COMBUSTION.ja.md)を参照してください。

完全な逐次検証は、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **89/89**。
- .NET 10 上でホストされた Core/Assets Standard アセンブリ検査 **67/67**。
- 実際の子プロセス MCP 統合群 **10/10**。
- Zig 群 **16/16** と Python ABI テスト **6/6**。両方のネイティブホストを含みます。
- 歴史的ネイティブ値 **176** 件すべてが正確に一致します。見つかった C/C++ または Lua のソースは 0 です。Release ビルドは警告とエラー 0 を報告します。

新しい物理エビデンスには次が含まれます。

- 明示的なサイクル、負の位相、サイクル周回を通した解析的な Wiebe 露出。閉じた容器の燃料、新鮮空気の消費、熱、温度は、希薄、過濃、燃料なし、空気なしの充填について、閉形式の律速反応物解と一致します。質量と、熱プラス化学の全エネルギーは、熱カウンタとは独立に検査されます。
- 閉じたネットワークの成分保存と、リザーバーの充填/排出は、どちらの流れ方向でも上流組成と化学エンタルピーを運びます。チョークした流入/流出が釣り合った、質量一定・温度一定の容器は、外側ティックあたり容器の入れ替わりが 1 を超えても、質量分率 2e-5 以内で指数的な混合置換と一致します。これは、正味の質量と熱エネルギー速度だけでは有用なトレーサー時間刻みを与えないとき、流出境界を行使します。
- 独立に書かれた反応気筒 RK4 参照は、チョーク排出とともにクランク運動、質量、熱エネルギー、燃料、新鮮空気を積分します。その 1 マイクロ秒と 0.5 マイクロ秒の解は、正規化で 1e-9 未満だけ違います。100、50、12.5 マイクロ秒の Core ティックは、正規化誤差の最大を 2.8x を超えて、次いで 8x 減らし、最も細かいものは 1e-4 未満です。これは壁のない 2 次のエビデンスです。壁結合は 1 次のままです。
- 共有または軸結合されたクランク上の複数の反応気筒は、異なる発熱量と量論比を持つ孤立混合を含め、全エネルギーと成分を保存します。停止、逆転、引き返しは熱放出を繰り返せません。燃焼を無効にすると、後からの追いつきなしに前方露出を飛ばします。訪れた最大のクランク角は `burn_frontier_angle` として観測できます。
- 部分反応の後に失敗したスケジュール済みトルク変更は、成分状態、角度履歴、補償台帳をロールバックします。キャンセル、呼び出し側バッチの独立性、分岐の分離、解像不足の燃焼の拒否/回復、ステッピング/スナップショットの割り当て 0 が、両方のアセンブリに対して合格します。厳密な組成、所有、単位、拡張された 64 状態の予算が検査されます。

[燃焼気筒ラボラトリー](../assets/labs/fired-cylinder.power.json)は、フィンガープリント `a10f880d74494677` と一致するレポート境界 **63** で KPI に合格します。JSON/CLI、MCP、デコードされたアセット v6 は、レポート時刻の間の負荷事象 2 つを含め、すべての境界のすべてのチャンネルで一致します。0.6 秒の実行は、正味の外部ソース仕事 **-369.98 J** を記録し、反応で燃料 **3.265e-5 kg** を消費し、**1436.67 J** を放出します。最終の正味境界燃料エネルギーは **1785.07 J** で、燃料はチャンバーにも残ります。これらの過渡の数は、定常効率や燃費の主張ではありません。燃焼を無効にすると熱放出が除かれ、同じ負荷の下でクランク速度が実質的に低くなります。

最終エネルギー残差はおよそ **-2.11e-9 J**、全質量残差は **-1.25e-18 kg**、燃料残差は **2.03e-20 kg**、新鮮空気残差は **1.41e-18 kg** です。サンプリングされた圧力のピークは約 **2.08 MPa**、温度は **1761 K** です。これらは合成モデルの出力です。10 ms のレポートサンプリングは、連続な圧力/温度のピークを確立しません。

アセット v6 は v1–v5 リーダーを保持します。新しいテストは、モデル/混合/燃焼の定義とリプレイを保ち、誤った/欠落/重複した拡張の意味と不正な個数を拒否し、本物の変更前 v5 フィクスチャのダイジェスト、フィンガープリント、アップグレード後リプレイを検査します。[フィクスチャの来歴](../tests/Power.Tests/Fixtures/README.md)は、公開コミットを主張せずに、その未コミットのソースチェックポイントを記録します。既存の非反応フィンガープリントは変わっていません。エージェントテストは、構造化された検証、リビジョンを変えない無効入力とキャンセル、古い書き込み、分岐の独立性、フィルタされた燃料/熱出力、より小さいティックでの回復、成功した実行と失敗した KPI の区別を覆います。

Draft 2020-12 スキーマと **7** のラボラトリーすべてが Python `jsonschema` に合格します。不正な組成/燃焼の形 8 つが拒否されます。欠落した分率、未知の成分、誤った単位、無効な分率、欠落した燃焼パラメーター、置き違えた/null のリザーバー分率を含みます。コンパイラ検査は、分率の和と接続された混合の互換性を別に強制します。ローカルエビデンスは `artifacts/reports/combustion-verify.log` と `artifacts/reports/fired-cylinder.json` にあります。

Unity のインポートと Play Mode テストは、いま熱放出マーカー、リセット、完全な燃焼例のリプレイを含みます。**それらはエディターでは走っていません**。`POWER_UNITY_EDITOR` は未設定です。レンダリング、Mono/IL2CPP、Player の主張は、Standard アセンブリテストから推論しません。一定の R/ガンマ、規定された燃焼、前方フロンティア方針は明示的な限界です。燃料計量、点火制御、予測化学、詳細な吸気/排気、機械損失、トランスミッション、制御、キャリブレーション済みの車両サンプルは未解決のままです。

## 2026-09-22: クランク角バルブタイミングと変速モータリング

ガス絞りに任意の `valve_timing` を加えました。明示的な 360/720 度サイクル、開き/継続の角度、ピーク入力、有効開き出力を持ちます。プロファイルは、加速、停止、逆転、位相周回を通して実際のクランク角に従います。解像不足のローブは完全なバッチを拒否します。[方程式、境界、範囲](VALVE_TIMING.ja.md)を参照してください。

完全な逐次コマンドは、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **76/76**。
- .NET 10 上でホストされた Core/Assets .NET Standard 2.1 アセンブリに対する検査 **57/57**。
- 実際の子プロセス MCP 統合群 **9/9**。
- Zig 群 **16/16** と Python ABI テスト **6/6**。両方のネイティブホストが実行されました。
- 歴史的ネイティブ値 **176** 件すべてが正確に一致します。ソース監査が見つける C/C++ または Lua ファイルは 0 です。Release ビルドは警告とエラー 0 を報告します。

追加の物理エビデンス:

- 独立に積分した sin 二乗のバルブ露出を持つ、閉形式の断熱チョークブローダウンが、+40 と -40 rad/s で、サイクル周回をまたぐタイミングから流れへの結合をテストします。ティックを 1 ms から 0.5 ms へ細かくすると相対質量誤差は 2.8x を超えて減り、0.125 ms はさらに 8x を超えて減らし、1e-7 未満になります。エネルギー/質量の台帳は別に検査されます。
- 独立した可動気筒 RK4 参照は、クランク圧力仕事、チョーク流、狭いタイミングローブを含みます。軌跡は両方のローブ境界を横切ります。参照ステップを 1 から 0.5 マイクロ秒へ半減すると、正規化結果は 1e-10 未満だけ変わります。200、100、25 マイクロ秒の Core ティックは、誤差を 2.8x を超えて、次いで 8x 減らし、最も細かい誤差は 1e-6 未満です。壁のない 2 次のエビデンスは、文書化された 1 次の壁結合を変えません。
- 正確な定トルク運動学は、減速/逆転中の開きを検査します。静止したバルブと無効なバルブは、文書化された挙動を保ちます。閉じた端点を持ちローブ全体をまたぐティックは、失敗してロールバックしなければなりません。ティックを小さくすると、その流れが解決されます。
- キャンセル、失敗したスケジュール、呼び出し側バッチの独立性、分岐の分離、不正なタイミングパラメーター、割り当て 0 のステッピング/スナップショットが、両方のアセンブリに対して合格します。

[クランクタイミングのラボラトリー](../assets/labs/crank-timed-cylinder.power.json)は、フィンガープリント `38f0437eac4def69` と一致するレポート境界 **63** で、KPI すべてに合格します。JSON/CLI、MCP、デコードされたアセット v5 は、レポート時刻の間のトルク事象 2 つを含め、すべての境界で一致します。最終エネルギー残差はおよそ **8.53e-10 J**、質量残差は **-2.87e-18 kg** です。サンプリングされたクランク速度は **53.25 から 63.34 rad/s** の範囲で、開きはクランク角に対して独立に検査されます。これらは合成パラメーターの数値検査であり、キャリブレーションではありません。

アセット v5 は v1–v4 リーダーを保持します。テストは、不正な個数、重複/誤ったタイミングレコード、除かれたタイミング意味を拒否し、本物の変更前 v4 フィクスチャを、その元のダイジェスト、フィンガープリント、アップグレード後リプレイとともに検証します。フィクスチャの来歴は[フィクスチャ注記](../tests/Power.Tests/Fixtures/README.md)に記録されています。以前のモデルフィンガープリントは変わっていません。MCP テストは、無効なピーク入力でも状態/リビジョンを保ち、アプリケーション検査は成功した実行と失敗した KPI を区別し、より小さいティックで作り直すことで狭いローブのランタイム失敗から回復することを示します。

Draft 2020-12 スキーマと **6** のラボラトリードキュメントすべてが Python `jsonschema` に合格します。不正なタイミングの形 6 つが拒否されます。欠落フィールド、余分なプロファイルフィールド、誤った単位、無効なコンポーネント配置、null タイミングを含みます。コンパイラテストは、サイクル/範囲とトポロジーの制限を別に覆います。

エビデンスはローカル Linux 実行で、`artifacts/reports/valve-timing-verify.log` と `artifacts/reports/crank-timed-cylinder.json` に記録されています。新しい Unity のインポート/Play テストは、タイミングマーカー、リセット、リプレイを検査しますが、**エディターでは走っていません**。`POWER_UNITY_EDITOR` は未設定です。マネージド検査から、エディター、レンダリング、Mono/IL2CPP、デスクトップ Player の結果は推論しません。燃焼、完全なエンジン挙動、トランスミッション、制御、キャリブレーション済みの車両サンプルは未解決のままです。研究パラメーターはすべて `unverified` のままです。

## 2026-09-22: 可動気筒のガス交換と保存的なクランク仕事

`gas_cylinder` を加えました。回転クランクと、独立した質量/内部エネルギーを持つガスチャンバーを結ぶ幾何コンポーネントです。初期体積はクランク位置と幾何から導かれます。曖昧な体積/所有は拒否されます。ガス交換、クランク仕事、壁輸送は、バッチ全体のロールバック、分岐、キャンセルを通して走ります。同じ定義が JSON/CLI/MCP と移植可能アセット v4 に受理され、v1/v2/v3 リーダーは保持されます。[方程式と契約](MOVING_CYLINDER.ja.md)を参照してください。

完全な逐次検証は、キャッシュされた .NET SDK 10.0.400/ランタイム 10.0.11 と Zig 0.15.2 の Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- マネージドな Core/アプリケーション検査 **68/68**。
- .NET 10 上でホストされた Core/Assets .NET Standard 2.1 アセンブリに対する検査 **51/51**。
- 実際の子プロセス MCP 統合群 **8/8**。
- Zig 群 **16/16** と Python ABI テスト **6/6**。両方のネイティブホストが実行されました。
- 元のネイティブベースライン値 **176** 件すべてが正確に一致します。ソース一覧に含まれる C/C++ と Lua のファイルは 0 です。Release ビルドは警告とエラー 0 を報告します。

新しい物理検査は次を覆います。

- 正転/逆転、死点、ごく小さいティックの間の、密閉気筒ベンチマークとの閉弁一致。質量一定と保存されたエネルギー。
- 独立に書かれた、質量、エネルギー、クランク ODE の RK4 積分との、開いたチョーク流運動の比較。その幾何と流れの方程式は、テスト対象の Core ヘルパーを呼びません。参照時間刻みを 1 から 0.5 マイクロ秒へ半減すると、正規化結果は 1e-10 未満だけ変わります。Core ティックを 200 から 100 マイクロ秒へ減らすと、滑らかな流れの誤差は 3x を超えて減ります。25 マイクロ秒はさらに 10x を超えて減らし、相対 1e-6 未満に留まります。
- 壁結合の細分化は、1 次として別に評価されます。同じ細分化は誤差をそれぞれ 1.7x と 3x を超えて減らし、最も細かい誤差は相対 1e-5 未満です。
- 共有/連成クランク、密閉と開放が混在する気筒、ガスリンク、壁熱、完全なエネルギー/質量台帳。失敗したスケジュール済みトルク変更は、より以前のティックと入力をすべて復元します。キャンセル、分岐の分離、ステッピング/スナップショットの割り当て 0 が合格します。

新しいモータリングラボラトリーのフィンガープリントは `dd62971021fa06e6`、リプレイ境界は **28** で、JSON 実験レポート、デコードされたアセット、実際の MCP エクスポートのあいだですべて同一です。チャンバーが動くあいだ、ガスの吸入と排出を実際に示します。最終エネルギー残差は `2.9882230023758893e-10 J`、質量残差は `1.463672932855431e-18 kg` です。これらは合成パラメーターに対する数値上の保存の観測であり、キャリブレーションではありません。先行する 4 つのラボラトリーレポートは、フィンガープリントを保ち、リプレイ/KPI に合格します。

移植可能な被覆には、古い/新しい気筒レコードの混在、正確な幾何のラウンドトリップ、誤った型/重複/欠落した拡張、無効な個数、より古いバージョンの下での可動気筒レコードの拒否が含まれます。保存された v3 定容フィクスチャは、v4 再符号化の後もフィンガープリント `eeb18a7f1dc76175` とリプレイを保ちます。フィクスチャのソース/ダイジェストの来歴は[フィクスチャ](../tests/Power.Tests/Fixtures/README.md)に記録されています。

Draft 2020-12 スキーマと 5 つのラボラトリーすべてが Python `jsonschema` に合格します。不正な可動気筒文書 6 つは拒否されます。エージェントテストは、幾何エラー、チャンバー所有、リビジョン/状態を変えない有界な非線形失敗、回復を覆います。ログは `artifacts/reports/moving-cylinder-verify.log` と `artifacts/reports/moving-cylinder-schema.log` です。実験は `artifacts/reports/moving-cylinder.json` です。

Unity の可動ピストン/インポート/Play テストは準備されていますが、実行されていません。`POWER_UNITY_EDITOR` は未設定です。Unity エディター/Play/レンダリング、Mono/IL2CPP、Player パッケージ、この増分の Windows/macOS 実行は未検証のままです。時間スケジュールされた絞りの開きは、クランク角バルブタイミングを実装しません。燃焼、完全なエンジンサイクル挙動、トランスミッション、制御、キャリブレーション済みの車両サンプルは未解決のままです。完全な Power! の目標は完了していません。

## 2026-09-22: 有限ガスネットワークの JSON、アセット、エージェント統合

`69bc1c4` の Core チェックポイントは、変更の前に検証されました。**マネージド 53/53、Standard アセンブリ 41/41、MCP 群 6/6** です。既存のソルバー方程式、フィンガープリント構成、物理限界は、この増分では変わっていません。

完全な逐次検証は、その後、キャッシュされたピン留め .NET SDK 10.0.400 と Zig 0.15.2 を使う Linux x64 で合格しました。

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- .NET 10 の Core/アプリケーション検査 **60/60**。
- .NET 10 上でホストされた .NET Standard 2.1 Core/Assets アセンブリに対する検査 **45/45**。
- 実際の子サーバーに対する MCP 統合群 **7/7**。
- ネイティブ Zig 群 **16/16** と Python ABI テスト **6/6**。両方のネイティブホストが実行されました。
- 元のネイティブベースライン値 **176** 件すべてが正確に一致します。C/C++ と Lua のファイルは 0 です。
- Release コンパイル: **警告 0、エラー 0**。

4 つのラボラトリーレポートが KPI とリプレイに合格します。電気熱（境界 11）、熱ネットワーク（11）、密閉気筒（21）、ガスネットワーク（14）です。ガスドキュメントは、独立に組み立てた Core 定義と同じフィンガープリントへコンパイルされます。`eeb18a7f1dc76175`。JSON レポート、デコードされた v3 再生、実際の MCP エクスポートは、サンプリング境界の間のバルブ事象を含め、すべてのガスレポート境界で一致します。質量とエネルギー残差の検査は、それぞれ絶対限界 1e-14 kg と 1e-6 J を使います。テストはまた、チャンバーと壁の状態からリザーバーエネルギー交換を再構成します。

移植可能検査には、ガス/気筒/熱が混在するトポロジー、既定でないガス組成、非 SI 単位、所有、スケジュール境界、キャンセル、事象カーソルのロールバックを伴うバッチ途中の失敗が含まれます。正しく再ハッシュされたが無効なファイルは、個数、欠落/重複/誤った型の拡張レコード、古いバージョンのガス拒否、古いフィンガープリントを覆います。本物の v1 と気筒 v2 のフィクスチャは、v3 再符号化の後も元のフィンガープリントとリプレイ挙動を保ちます。v2 フィクスチャのソースコミットとハッシュは[フィクスチャ](../tests/Power.Tests/Fixtures/README.md)に記録されています。

エージェント検査は、発見可能性、初期/スケジュールされた開きの境界、無効入力の原子性、リビジョン競合、キャンセル、分岐の独立性、成功した呼び出しと失敗する KPI の区別を覆います。別に、Python `jsonschema` は公開された Draft 2020-12 スキーマ、4 つのラボラトリードキュメントすべて、固定開きの変種を検証し、不正なガス文書 12 件を拒否しました。

ログ: `artifacts/reports/gas-integration-baseline.log`、`artifacts/reports/gas-integration-verify.log`、`artifacts/reports/gas-integration-schema.log`。レポートと生成された Unity アセットは、ソースフィクスチャではなく、再現可能なビルド成果物のままです。

`POWER_UNITY_EDITOR` は未設定です。ガスの模式図、インポートテスト、Play Mode のライフサイクル/リプレイテストは準備されていますが、**Unity では実行されていません**。エディター/Play/レンダリング、Mono/IL2CPP、Player パッケージ、この増分の Windows/macOS 実行は未検証のままです。完全なエンジンサイクル物理、トランスミッション、制御、車両キャリブレーションは未解決のままです。サンプルパラメーターは `unverified` のままです。

## 2026-09-19: Python ツールチェーンの退役と、ネイティブ検証の C# への移行

リポジトリはもう Python を含みません。`tools/Install Zig.py`、`tools/VerifyNative.py`、`legacy/native/tools/model_lab.py` とそれらのテストは C# へ移植され、単一ファイルの `tools/Build.cs` ビルドツールへ畳み込まれました（.NET 10 のファイルベースアプリはソースファイルを 1 つだけ許可します）。ctypes ホストは P/Invoke になりました。外部 ABI コンシューマー属性は変わっていません。Zig インストーラーは、Windows では組み込み ZIP 展開を使い、`tar.xz` のプラットフォームはシステムの `tar` へ委ねます。CI とドキュメントは同じ変更で更新されました。

Windows x64 でのローカル逐次検証（`install-zig` + `native-verify`）:

- ソース監査: C/C++ ファイル 0、Lua ファイル 0、Zig ソース 35、移行マニフェスト項目 38。
- 完全な `verify`（Windows x64、ローカル、逐次）: マネージド検査 53/53、.NET Standard アセンブリ検査 41/41、MCP 統合群 6/6、ネイティブ Zig テスト 16/16。`power_host` と `power_model_host` が走ります。
- 移植された C# ABI テスト 6/6 が合格します。失敗したコンパイルスロット 70 のクリーンアップ、文書変異 15 の拒否、失敗 KPI の終了コード 2 を含みます。
- ベースライン比較: 元の C ベースライン値 **176/176** が正確に一致します（絶対誤差の最大 0.0）。

## 2026-09-14: コンパイル済みガスネットワークの Core チェックポイント

WSL の作業を `4a81716` とその未完了の Core 統合まで回収しました。チェックポイントはいま、ガスだけのネットワークとガス/熱が混在するネットワークをコンパイルし、組成と開きの範囲を検証し、質量/内部エネルギーの状態とリザーバー台帳を、スナップショット、ハッシュ、分岐、バッチ全体のロールバックに含めます。保存的な段リミッタが、孤立して均等化する対が平衡を越えて振動するのを防ぎます。変わらない密閉気筒と線形モデルは、以前のフィンガープリントとリプレイ挙動を保ちます。

ピン留めされキャッシュされた .NET SDK 10.0.400 を使う Linux x64 での逐次検証:

- .NET 10 の Core/アプリケーション検査 **53/53**。
- .NET 10 上の .NET Standard 2.1 Core/Assets アセンブリに対する検査 **41/41**。
- 実際の子サーバーに対する MCP 統合群 **6/6**。
- 既存の電気熱、熱、気筒の実験リプレイレポートが合格します。
- ネイティブ Zig 群と Python ABI テスト 6 つが合格します。元のベースライン値 **176** 件すべてが正確に一致します。ソース監査: C/C++ ファイル 0、Lua ファイル 0。

ガス固有のエビデンスには、チョーク/亜臨界のノズル物理、解析的な容器ブローダウンと細分化、リザーバー充填エンタルピー、逆流、閉じたネットワークの質量とエネルギー保存、有限時間の解析的な壁交換、閉弁の分離、入力/スケジュール範囲の拒否、観測可能なオーバーフロー、バッチ途中の失敗/回復、分岐とバッチ処理の等価、不変なコンパイル、ステッピング/スナップショットの割り当て 0 が含まれます。サポートされないガスフィールドを落とさないよう、アセット v1/v2 の拒否がテストされます。

数値手法と残る範囲は [GAS_NETWORK.ja.md](GAS_NETWORK.ja.md) を参照してください。このチェックポイントにはローカル Linux のエビデンスがあります。現在の Windows/macOS CI の状態は、そのコミットのワークフローから読む必要があります。Unity エディター/Play/IL2CPP と、キャリブレーション済みの車両挙動は未検証のままです。下のより以前のスタンドアロン記録は、先行するコミットを述べます。

## 2026-09-14: ガス交換物理（スタンドアロン）

ガス交換増分の最初の切片を、**物理だけ**として加えました。`IdealGas`、`GasVolumeState`、`Orifice` が `src/Power.Core/GasExchange.cs` にあります。有限体積はいま、質量と内部エネルギーを独立した状態として運び、オリフィスは流量係数と無次元開度分率を持つ標準的な等エントロピーノズル関係を両方向に実装します。`Numeric.Expm1` と `Numeric.Log1p` は `CylinderPhysics` の外へ移されて共有されます。実装は変わっておらず、既存の気筒状態ハッシュ、モデルフィンガープリント、リプレイ境界はすべてまだ一致します。

**ノード種別、コンポーネント種別、チャンネル、スキーマフィールド、アセットバージョンは変わっていません。** モデルドキュメントはまだ有限ガス体積を含められず、CLI、MCP、Unity の表面は触られていません。後退 Euler 流れを持つ提案された分割法は、未検証かつ未採用のままです。方程式、数値上の限界、採用されなかった契約の完全な一覧は[ガス交換](GAS_EXCHANGE.ja.md)を参照してください。

`tests/Power.Tests/GasChecks.cs` の新しい解析検査 6 つは、それぞれ記録済み出力ではなく独立した閉形式に対して書かれています。ガンマが {1.1, 1.3, 1.4, 5/3} のときのチョーク連続性と流量関数の単調性。NASA の圧縮性質量流量関係に対するノズル 54 ケース。正確な逆流の反対称性、閉弁の分離、拒否される状態を含むオリフィス契約。相対 1e-9 までの解析的等エントロピー解に対する断熱容器ブローダウン。恒等式 dU = cp*T_supply*dm と、排気された容器の極限 T -> gamma*T_supply を持つリザーバー充填。質量で相対 1e-14、エネルギーで 1e-12 までの、圧力均等化を伴う閉じた 2 体積の保存。

完全な逐次 `dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify` は、キャッシュされたピン留め .NET SDK 10.0.400 と Zig 0.15.2 の Linux x64 で合格しました。**マネージド検査 44/44**（この変更の前は 38）、**Unity 向け .NET Standard 2.1 アセンブリに対する検査 26/26**、**MCP プロセス群 6/6**、リプレイ境界 11、11、21 の実験レポート 3 つ、**ネイティブ Zig 群 16/16**、Python 外部 ABI テストです。両方の Zig ホストが実際の共有ライブラリに対して走り、ソース監査は `c_source_files: 0` と `lua_files: 0` を報告し、**176 のベースライン値すべてが元の C バイナリと正確に一致しました**（絶対誤差の最大 0.0）。ログは `artifacts/reports/gas-exchange-verify.log` です。

この変更では Windows と macOS は行使されておらず、Unity エディター、Play Mode、レンダリング、IL2CPP の検証は以前と同様に保留のままです。サンプルパラメーターは `unverified` のままです。

## 2026-09-11: Lua パッケージの整理

残っていた LuaInstaller ランチャーと、その古いパッケージ README を除きました。ランチャーは、実装されることのなかった `power_native` ブリッジに依存し、アクティブなビルドやランタイムの呼び出し側を持ちませんでした。元のパスと SHA-256 ハッシュは[移行マニフェスト](../legacy/native/migration-manifest.json)に保持され、記録されたソースリビジョンのファイルと一致します。歴史的な設計文書は来歴を保ちます。それらの Lua 提案は退役しています。

ソース監査はいま、C/C++ のソースとヘッダーに加えて、Lua のソース、バイトコード、パッケージを拒否し、`lua_files: 0` を報告します。追跡されていない一時的な `.lua`、`.luau`、`.luac`、`.rockspec`、`.rock`、大文字の `.LUA` の探針はそれぞれ、失敗する終了ステータスと、ファイルを特定する構造化エラーを生みました。その後、きれいなツリーは合格しました。

完全な逐次 `dotnet run --file tools/Build.cs -- verify` は Linux x64 で合格しました。**マネージド 38/38、.NET Standard アセンブリ 26/26、MCP 6/6、Zig 16/16、Python ABI 検査 6/6** です。両方のネイティブホストが走り、176 のベースライン値すべてが正確に一致しました。ログは `artifacts/reports/lua-removal-verify.log` です。Core の挙動、サンプルエビデンス、ライセンスファイルは変わっていません。Unity エディターは行使されていません。

## 2026-09-11: ネイティブ Zig 移行

所有者は 2026-09-10 にネイティブ言語の移行を再開しました。**C の実装/テスト/ホストファイル 26 とヘッダー 12** がすべて Zig に置き換えられました。[移行マニフェスト](../legacy/native/migration-manifest.json)は、元の Git リビジョン、ファイルパス、SHA-256 ハッシュを記録します。リポジトリのソース一覧に C/C++ のソースやヘッダーは残っていません。ルートの検証コマンドがその制約を強制します。ライセンス/例外ファイルとサンプルエビデンスは保持されます。

完全な逐次 `dotnet run --file tools/Build.cs -- verify` は、キャッシュされたピン留め .NET SDK 10.0.400 と Zig 0.15.2 を使う Linux x64 で合格しました。**マネージド検査 38/38、Unity 向け .NET Standard 2.1 アセンブリに対する検査 26/26、MCP プロセス群 6/6、ネイティブ Zig 群 16/16、Python 外部 ABI テスト 6/6** です。ネイティブスイートは、安全検査を有効にした Debug でも 16 群すべてに合格しました。両方の Zig ホストが実際の共有ライブラリに対して走りました。ライブラリがエクスポートするのは `pwr_get_api` だけで、未解決の ELF シンボルはありません。このホストでは、**11 の電気熱サンプル時刻における 176 値すべてが、元の C バイナリと正確に一致しました**。モデルフィンガープリントとチャンネル契約は同じです。クロスツールチェーンのフィクスチャ比較は引き続き明示的な許容を使い、同一バイナリのリプレイは正確に一致しなければなりません。レポートは `artifacts/reports/zig-migration-verify.log`、`native-verification.json`、`native-electrothermal.json` にあります。

ReleaseSafe のライブラリ/ホストのクロスコンパイルも、**x86_64 Windows** と **aarch64 macOS** で合格しました。クロスコンパイルは、それらのシステムでの実行エビデンスではありません。ローカルログは `artifacts/reports/zig-cross-windows.log` と `zig-cross-macos.log` です。

GitHub Actions はその後、**Linux x64、Windows x64、macOS arm64** で実際の検証を成功して完了しました。それぞれが **マネージド 38/38、.NET Standard アセンブリ 26/26、MCP 6/6、Zig 16/16、Python ABI 検査 6/6** のすべてに合格しています。両方の共有ライブラリホストが各プラットフォームで走りました。176 のネイティブベースライン値すべてが 3 つのランナーすべてで正確に一致し、それらのソース一覧に含まれる C/C++ のソースやヘッダーは 0 でした。エビデンス: [実行 34549950147](https://github.com/Water-Run/Power/actions/runs/34549950147)、コードコミット [`dd3de10`](https://github.com/Water-Run/Power/commit/dd3de10294949c8b2ffb49afc02a9c70b5808c00)。Windows のチェックアウトは Zig ファイルを LF に固定します。macOS 検証は、[ネイティブビルド注記](NATIVE_ZIG.ja.md#build-and-maintenance)に述べられた、より新しい Apple SDK の非互換を避けるため、Zig 同梱の Darwin スタブを使います。完全なジョブログはローカルに `artifacts/reports/zig-ci-34549950147-{linux,windows,macos}.log` の下へ保持され、実行メタデータは `zig-ci-34549950147.json` にあります。その後のドキュメントとコメントの訂正は、実行可能コードを変えません。

ネイティブスイートはさらに、以前はビルドされていなかった自動パワートレインモジュールを覆います。リプレイ、エネルギー会計、ブラウンアウト、トランザクションロールバック、並行する SDK 寿命の扱いを含みます。歴史的なテスト入口 3 つは、失敗した検査で黙って成功を返していました。ポートは伝播を修正し、エンジンの定常燃焼、リミッタ、背圧のシナリオを分けます。保持された方程式と訂正された実験設定は[移行注記](NATIVE_ZIG.ja.md)を参照してください。それらの隠れた失敗のため、元の CTest 結果だけでは不十分でした。

この移行は、マネージドなエンジン/トランスミッションの目標を完了せず、車両キャリブレーションも確立しません。Unity エディター、Play Mode、レンダリング、Mono、IL2CPP は行使されていません。サンプルのキャリブレーションはすべて `unverified` のままです。

## 2026-09-08: 密閉気筒の増分

逐次 `tools/Build.cs verify` は、SDK 10.0.400 とランタイム 10.0.11 の Linux x64 で合格しました。**マネージド検査 38/38、実際の .NET Standard 2.1 アセンブリに対する検査 26/26、MCP プロセス統合群 6/6** です。Release コンパイルは警告とエラー 0 を報告しました。ログは `artifacts/reports/cylinder-verify.log` です。3 つのラボラトリー JSON ドキュメントもすべて、ローカルの `jsonschema` 検証器を使って公開された JSON Schema に合格しました。

新しい検査は、解析的なスライダークランク幾何と微分、理想気体の状態恒等式、背圧ありとなしの 2 秒保存実行、ステップ細分化の下での 2 次収束、逆回転、ごく小さいステップと死点、電気および熱コンポーネントを持つ共有/連成クランク、非線形失敗のロールバック、キャンセル、分岐、単位、不正な気筒拡張、定常ステッピング/スナップショットでのマネージド割り当て 0 を覆います。保持された v1 フィクスチャはデコードされ、元の線形フィンガープリントを保ち、v2 エクスポートの後も同一にリプレイします。

GitHub Actions は同じ検証を **Windows、macOS、Linux** で成功して繰り返しました。すべてのプラットフォームで検査は 38/38、26/26、6/6、警告/エラーは 0 です。エビデンス: [実行 34176008291](https://github.com/Water-Run/Power/actions/runs/34176008291)、コードコミット [`6209df2`](https://github.com/Water-Run/Power/commit/6209df22876f9928ddc04a1a32845cd7efe087da)。完全なジョブログとステータスメタデータは、ローカルに `artifacts/reports/github-actions-34176008291.log` と `.json` として保持されます。その後のドキュメント更新は、実行可能コードを変えません。

合成気筒実験は最終 KPI に合格し、JSON、アセット再生、実際の MCP 子サーバーを通して、境界 21 で正確にリプレイしました。Linux の結果: フィンガープリント `c64b61efdb827680`、最終速度 `153.00340249454544 rad/s`、圧力 `118835.36885412445 Pa`、温度 `315.16234058802814 K`、最終エネルギー残差 `8.7464e-10 J`、サンプリングされた絶対残差の最大 `8.9570e-10 J`。完全なレポート: `artifacts/reports/sealed-cylinder.json`。これらの値は、この密閉理想気体ベンチマークの数値エビデンスを確立するものであり、エンジンキャリブレーションではありません。

Unity のインポーターと Play テストはいま気筒アセットと模式的なピストン運動を含みますが、**実行されていません**。Unity エディター、Mono、レンダリング、IL2CPP のエビデンスは保留のままです。アクティブなスタックは C#/Unity のままです。将来の Zig 書き換えの方向は、この増分にネイティブランタイムを導入しません。

## 一時停止チェックポイント: 2026-09-08

所有者は、気筒増分の後の締めくくりと開発の一時停止を依頼しました。実行可能ソースは、検証されたコードコミット `6209df2` のままです。後のコミットが更新するのはドキュメントだけです。予定されていたガス交換拡張は、適用もビルドも公開もされていません。その[再開ノート](NEXT_ENGINE_STEP.ja.md)は、提案された作業と実装された能力を区別します。このドキュメントだけのチェックポイントに、さらなるビルドは必要ありませんでした。開発の再開は、所有者の明示的な指示の後だけです。

## 歴史的ベースライン: 2026-09-07

環境: 2026-09-07、Linux x64、.NET SDK 10.0.400、ランタイム .NET 10.0.11。実行された結果は、`tools/Build.cs verify` の出力と生成されたレポートです。

その日付のマネージドベースライン: コア、アセット、エージェントの検査 30/30、標準ライブラリのアセンブリ検査 19/19、MCP プロセス統合群 5/5 が合格しました。Release ビルドは警告 0 とエラー 0 を報告しました。ライブの MCP プロセスはツール 12 を発見し、入力と出力のスキーマを検査しました。成功とエラーの応答は、必須の出力フィールドと両立するテキスト結果について検査されました。生ログは `artifacts/reports/managed-verification.log` です。

## 当時記録したエビデンス

- Core と Assets は、`net10.0` と `netstandard2.1` の両方に対してコンパイルされました。
- 解析検査は、定トルク、RL 応答、熱平衡を覆いました。ステップを半減して、機械の 2 次収束と熱の 1 次収束を検査しました。
- 正と負の比について、一般化運動量、減衰熱、保存を検査しました。回生制動は、負の電流とソース仕事の減少について検査しました。
- 入力拒否、後のティックのオーバーフロー、キャンセル前、バッファ容量の検査はすべて、状態と呼び出し側データが部分的に変更されないことを確認しました。
- モデル記述の所有、並行する独立インスタンス、全状態の分岐、ティックごととバッチのステッピングの一致を検査しました。
- .NET スレッド割り当てカウンタは、入力、ステップ、スナップショットを合わせたコアのホットパスについて、マネージド割り当て 0 を測定しました。その計数は、コンパイル、レポート、Unity UI を除きます。
- アセットの符号化と復号は、ソース、モデル、事象を保ちました。壊れたダイジェスト、偽造された個数、不正な形式バージョン、不正なモデルフィンガープリント、余分なバイトはすべて拒否されました。
- スケジュールされた入力は、時刻 0、バッチの終わり、表示バッチの内側の事象を覆いました。後の数値失敗はバッチ全体をロールバックしました。アセット再生は、すべてのティックが入力変更を運ぶとき、マネージド割り当て 0 を測定しました。キャンセルは事象カーソルを保ちました。
- JSON レポートとインポートされたアセットは、20 ms の表示境界に落ちない事象を含め、すべてのレポート境界で状態ハッシュと出力値を比較しました。
- 同じ物理検査が、Unity 向けにコピーされた実際の .NET Standard 2.1 DLL を読み込み、その対象フレームワークを検査しました。ホストは依然 .NET 10 だったため、これは Mono または IL2CPP が合格したことを示しません。
- エージェント検査は、構造化されたフィールド診断、フィルタされたスナップショット、セッション上限、並行するリビジョン競合、キャンセル、親と子の分岐分離、ライフサイクル、コンパクトなレポートを覆いました。
- 公式 MCP クライアントは実際のサーバー子プロセスを起動し、12 ツールの発見、入力と出力のスキーマ、エラー回復、セッション操作、完全な実験、アセットエクスポートを完了しました。ファイルダイジェストは Base64 復号の後に検査され、インポートされた再生は MCP 実験の最終状態と比較されました。

既定の電気熱実験は 10 秒走り、5 秒で 4 V へ下がり、6 秒で 24 V へ戻ります。2 つのバッチサイズが、境界 11 でビット単位に一致します。典型的な最終値は、モーター約 `29.74182442 rad/s`、負荷 `9.91394147 rad/s`、モーター温度 `302.4760663 K` です。エネルギー残差のしきい値は `1e-5 J` です。リプレイハッシュが比較されるのは、同じバイナリ、ランタイム、アーキテクチャだけです。ランタイムをまたぐ数は許容を使います。

熱交換実験はノード 42/77 を使い、外部入力はなく、ステップは 7 ms で、7 秒走ります。2 つのバッチサイズが境界 11 で一致します。最終温度は、後退 Euler の離散解との差が `1e-9 K` 未満、連続な解析解との差が `0.004 K` 未満で、全エネルギー誤差は `1e-7 J` 未満です。2 つのレポートは `artifacts/reports/electrothermal.json` と `thermal-network.json` です。

## 再現

```sh
dotnet run --file tools/Build.cs -- verify
```

これらの検査は、Release で表明を実行するコンソール受け入れプログラムです。空の `Debug.Assert` テストには依存しません。Unity、Python、元の C ライブラリは必要ありません。ネイティブ検証ホストと Zig インストーラーは、2026-09-19 に同じ .NET ビルドツールへ移されました（C# P/Invoke）。MCP プロジェクトは公式 NuGet パッケージを使い、`packages.lock.json` が解決をピン留めします。

GitHub Actions は、同じマネージド受け入れを Windows、macOS、Linux で完了しました。各プラットフォームで 30/30、19/19、5/5 です。エビデンスはコードコミット [`aea6136`](https://github.com/Water-Run/Power/commit/aea6136bbdcbeaea91d63836d947637e7eac730e) と [実行 34087686661](https://github.com/Water-Run/Power/actions/runs/34087686661) です。`artifacts/reports/github-actions-34087686661.log` と `.json` はローカルに格納され、ジョブ出力と最終ステータスを含みます。さらなるローカル受け入れが、キャッシュも生成アセンブリもないきれいなソースコピーから実行されました。そのログは `github-clean-checkout.log` です。

リポジトリと CI のエビデンスリンクは公開されています。開発は 2026-09-08 に再開しました。下のより以前の記録は、それぞれ自身の検証済みベースラインを識別します。

GPL 公開の更新は、実行可能ソースの内容を変えずにライセンス通知を加えました。先行するコミットとの比較は、ソース/ビルドの編集 90 件すべてが通知だけであることを確認しました。新たな逐次検証は、マネージド検査 30/30、Unity 向けアセンブリ検査 19/19、MCP 統合群 5/5 に合格し、ビルドの警告またはエラーは 0 でした。そのログは `artifacts/reports/license-verification.log` です。これは Unity エディターまたは Player の検証エビデンスを加えません。

## まだ得ていないエビデンス

この環境には Unity エディターがインストールされていません。エディターのインポート、Edit Mode と Play Mode のテスト、シーンレンダリング検査、IL2CPP ビルドは実行されていません。プロジェクト、シーン、テスト、自動化の入口は用意されています。

```sh
dotnet run --file tools/Build.cs -- unity-test
```

先に `POWER_UNITY_EDITOR` を設定します。Unity のログと XML 結果は `artifacts/unity` へ行きます。Play テストには、グラフィカルなエディターを実行できるマシンと、有効な Unity ライセンスが必要です。書かれていてまだ走っていないテストは、両方のモデルアセットに対する URP とアセンブリのインポート、再生の一致、残りを残さない開始と停止の繰り返し、10 秒の参照実験、実行中の熱だけのトポロジーへの切り替え、動的なノードと入力のリスト、7 ms ティックのスケジューリングを覆います。コントロール、テーマ、ウィンドウサイズ、デスクトップ表示は、まだ人が見る必要があり、3 つのデスクトッププラットフォーム向け Player ビルドはまだ未解決です。

公開入口は `Power.Studio.Editor.ProjectSetup.BuildPlayer` で、選択されたデスクトップ対象と IL2CPP を使います。対応する Unity プラットフォームのビルドモジュールが必要です。ビルドまたはテストされた Player パッケージはまだありません。

現在のパラメーターはすべて合成実験パラメーターです。完全なエンジンとトランスミッション、車両キャリブレーション、排出、音響、実時間予算、長時間実行は、まだそれぞれ自身の実装とエビデンスを必要とします。これらの検査は、その作業を確立しません。
