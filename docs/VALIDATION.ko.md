# 검증 기록

[English](VALIDATION.md) · [简体中文](VALIDATION.zh-CN.md) · [Français](VALIDATION.fr.md) · [Русский](VALIDATION.ru.md) · [日本語](VALIDATION.ja.md) · **한국어** · [Deutsch](VALIDATION.de.md) · [Español](VALIDATION.es.md) · [Italiano](VALIDATION.it.md) · [Português](VALIDATION.pt-BR.md)

## 2026-12-12 · 가변 단면 노즐의 연료 체류 시간

고정 노즐에서는 연료가 양방향으로 흐릅니다. 각 셀은 증기 질량과 양쪽 끝 중 하나로 유입된 뒤의 평균 체류 시간을 기록합니다. [형상과 체류 시간](RELAXING_FUEL_NOZZLE.ko.md)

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

## 2026-11-17: 상변화 완화 연료 펌프와 동결 상 계량

`compressible_fuel_chamber`는 `relaxing_fuel` 저장조의 부피를 제어할 수 있습니다. 가역 축 일은 증기 질량 분율을 고정하며 화학 완화는 별도의 에너지 보존 소스항입니다. `compressible_fuel_nozzle`은 `phase_mode`가 `frozen`일 때 두 완화 저장조를 연결하여 총질량, 증기 질량과 정체 엔탈피를 수송합니다. 실제 솔레노이드, 스프링과 스토퍼가 물리 니들을 통해 개도를 계량할 수 있습니다.

`relaxing-fuel-chamber` 또는 `relaxing-pump-needle`를 실행합니다. 챔버 부피와 일, 실제 및 평형 분율, 상변화 엔트로피, `total_vapor_delivered`, 포트 재고와 전역 증기 잔차를 관찰합니다. 순수 상 단열선, 독립 분율 고정 압력 적분, 미소 일, 가역 사이클과 독립 이상 증기 축 ODE를 비교합니다. 유한 속도 결합 세분화, 공유 저장조 소스 시간, 전체 수지, 취소, 롤백, 분기, 할당, 이식 재생과 실제 MCP는 별도로 검증하며 수치는 검증 증거에 기록합니다.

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

분율 고정 엔트로피 관계로 부피 변화 후 압력과 온도를 구합니다. 일은 액체 냉압축 에너지를 포함하며 작은 변위에는 안정적인 증분 함수를 씁니다. 동일한 이산 일이 축 토크를 결정합니다. 각 전역 구간에서 보존 덕트 및 동결 노즐 수송 전후에 각 노드의 상변화 소스항을 한 번씩 적용합니다. 구간은 덕트 CFL과 더 작은 포트 재고의 0.02 비율로 제한하며 최대 4096개입니다. 기계 일과 소스는 분리합니다. 결합 수송은 일차이며 시간 세분화가 필요합니다.

매개변수는 `unverified`입니다. 양쪽 포트는 동일한 도메인과 재료를 사용하며 완화 포트는 평형 통과를 거부합니다. 저장조의 유한 완화는 부피가 없는 노즐 내부의 화학 변화나 체류 시간을 해상하지 않습니다. 상간 미끄럼, 액체 음압 장력, 핵생성 장벽 법칙, 분무, 운반 가스와 연소 수신부는 없습니다. 이동 저장조는 균일 혼합 및 평균 속도 영이며 덕트 내부 셀은 강체이고 소유자는 하나입니다. 임계 거동에서 벗어난 희박 이상 증기, 선언된 양압·온도 범위, 양의 잠열 엔탈피와 분리된 공존 비체적이 필요합니다. 초기 증기 분율은 명시적인 연구 입력입니다. 수치 일치는 실측 보정이나 실제 Unity 인수를 입증하지 않습니다.

## 2026-11-17: 유한 속도 연료 상변화 완화

`relaxing_fuel` 노드는 독립적인 증기 질량 분율을 가집니다. 액체와 증기는 압력, 온도, 속도를 공유하지만 화학 평형에는 명시된 유한 시간이 필요합니다. `relaxing_fuel_duct`는 명시적인 셀을 통해 질량, 운동량, 총에너지와 증기 질량을 수송합니다. 체류 시간은 셀 형상과 실제 속도에 따라 정해집니다.

`relaxing-fuel-evaporation` 또는 `relaxing-fuel-duct`를 실행합니다. 실제 및 평형 분율, 화학 친화도, 상변화 엔트로피, 포트 증기 수지와 전역 증기 잔차를 관찰합니다. 증발·응축 이력은 수락된 각 틱의 순 소스 이동을 부호별로 나누며 미시적인 정·역방향 총 이동은 아닙니다. 독립 지수 해, 엔트로피 미분, 동결 음향, 강성 평형 극한, 시간 자체 세분화와 독립 선형 음향 격자 세분화를 확인합니다. 트랜잭션, 이식 가능한 재생과 실제 MCP는 별도로 검증하며 수치는 검증 증거에 기록합니다.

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

보존형 Rusanov 플럭스가 네 장을 수송합니다. 각 전역 CFL 구간에서 국소 상변화 반 단계, 수송, 반 단계를 적용합니다. 공유 저장조는 덕트 수와 무관하게 소스항을 한 번씩 받습니다. 고립된 정적 부피 상태의 소스 궤적은 정확하지만 결합 수송은 일차 오차를 가집니다. CFL은 동결 분율 음속 상한을 사용합니다. 상변화와 덕트 엔트로피를 별도로 검사하며 범위 이탈은 전체 배치를 롤백합니다.

매개변수는 `unverified`입니다. `initial_vapor_mass_fraction`은 [0,1], 완화 시간은 1 ns부터 한 시간까지 정수로 선언합니다. 재료의 온도 및 양압 범위를 지켜야 합니다. 강체 수평 일정 단면 덕트, 단일 순수 유사 유체, 액체 열팽창 없음과 이상 증기를 가정합니다. 상간 미끄럼, 계면 열전달 지연, 표면 장력, 분무와 운반 가스는 제외합니다. 완화 도메인의 펌프, 노즐, 이동 챔버와 연소 수신부 직접 결합은 남아 있습니다. 보존, 재생과 세분화는 실측 장비 타당성이나 실제 Unity 인수를 입증하지 않습니다. 실제 유체 임계 영역에서 벗어난 희박 증기에 한하며, 재료는 양의 잠열 엔탈피와 구별되는 공존 비체적을 유지해야 합니다.

## 2026-11-17: 연료 노즐의 평형 상변화 수송

`compressible_fuel_nozzle`의 `phase_mode`를 `equilibrium`으로 설정하면 통과 중 순간 균질 상평형을 가정합니다. 액체와 증기는 압력, 온도, 속도를 공유하며 증기분율은 등엔트로피선을 따라 변합니다. 노즐과 유한 저장조는 같은 압축성 액체 퍼텐셜과 이상증기 기준을 사용합니다. `frozen`도 별도의 지원 가정으로 유지됩니다.

`equilibrium-flashing-nozzle` 또는 `equilibrium-pump-needle`를 실행합니다. `flux_relative_uncertainty`는 마지막 채택 국소 구성식 유속 포락이며 평균 유량, 전달 질량, 1차 시간 적분, 보정 오차를 제한하지 않습니다. 독립 포화/엔트로피 역산, 기체·액체 해석 초킹, 별도 조밀 전역 탐색, 에너지·엔트로피 항등식, 해석 증기 배출 세분화를 비교합니다. 재고, 축/관/니들, 롤백, 취소, 분기, 할당, 이식 asset, 실제 MCP는 별도로 검증합니다. 수치와 이전 경계는 검증 증거에 보존합니다.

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

평형 음속 제곱이 양수이므로 등엔트로피 밀도는 압력과 함께 증가하고 엔탈피 강하는 감소합니다. 이 단조 인자로 상경계와 여러 극값을 포함한 구간 유속 상한을 구합니다. 분기 한정은 표본 하한과 잔여 상한의 상대 폭을 1e-4 이하로 만듭니다. 스택 구간 최대 512개, 분할 8192회입니다. 열량 차이의 반올림 여유와 단조 압력 적분 경계를 사용하며 최대 256 Riemann 구간과 80회 폐쇄 반복을 수행합니다. 해결할 수 없으면 배치를 거부합니다. 매끄러운 내부 최대값은 음속 조건을 만족하지만 상경계 최대값은 비매끄러울 수 있습니다.

매개변수는 `unverified`입니다. 순수 의사유체, 이상증기, 액체 열팽창 0, 공통 속도를 가정합니다. 유한 핵생성·완화 시간, 상간 미끄럼, 분무, 운반기체, 연소 수신 챔버는 포함하지 않습니다. 포락은 선언한 binary64 여유를 사용하며 방향 반올림에 의한 형식 구간 증명은 아닙니다. 임계 전이 부근 목 분류는 유속 포락과 함께 해석해야 합니다. 실측 타당성과 실제 Unity 검증은 남아 있습니다.

## 2026-11-17: 상분율을 동결한 압축성 연료 노즐

`compressible_fuel_nozzle`는 축 구동 챔버를 포함한 유한 `compressible_fuel` 저장조 사이에 단방향 유동을 제공합니다. 액체 압축 에너지와 이상증기는 저장조 물성을 공유합니다. `phase_mode`를 `frozen`으로 명시하여 통과 중 증기 질량분율을 유지하고 저장조는 다시 평형을 이루게 합니다.

`compressible-fuel-nozzle`는 유한 증기 배출을, `compressible-pump-needle`는 관 공급, 축 펌핑, 단방향 입구, 솔레노이드 니들을 검사합니다. 누적 질량, 엔탈피, 제트 운동에너지, 벽열, 충격량, 엔트로피를 읽습니다. 평균 유량과 힘은 전체 틱에 해당하며 목·출구·상분율은 마지막 채택 통과 상태입니다. 정확한 액체 일, 기체/액체 해석 초킹, 독립 압력 구적, 동결 엔트로피와 음속 미분, 조밀 유속 탐색, 해석 초킹 배출 세분화를 비교합니다. 보존, 실제 운동, 재생, 분기, 롤백, 취소, 할당, asset과 MCP를 별도로 검증합니다.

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

보존형 1차 하위 스텝이 같은 질량과 엔탈피를 전달하고 제트 운동에너지를 수신 유체와 벽에 배분합니다. 물성 상태와 쌍 전체 엔트로피를 확인합니다. 구간당 최대 4096 스텝, 후보당 최대 64회 반감, 초기 전달량은 작은 저장조 질량의 0.1배 이하입니다. 닫힘 판단은 최대 체적탄성률 또는 포트 압력의 128 binary64 epsilon배 반올림을 허용하며 출력 압력을 클램프하지 않습니다. 실패하면 전체 배치를 롤백합니다. 시간 간격, 재고, 물성 범위, 니들 행정과 면적을 확인하십시오.

매개변수는 `unverified`입니다. 이상증기와 압축성·열팽창 0의 액체로 구성된 순수 의사유체입니다. 이상 제트 온도를 포함한 선언 범위를 지켜야 합니다. 동결 통과는 과열 액체를 유지할 수 있지만 실측 핵생성이나 준안정 한계는 예측하지 않습니다. 유한 속도 완화, 상간 미끄럼, 해상된 분무, 비응축 운반기체, 연소 수신 챔버, 실측 맵, 실제 Unity 인수 검증은 남아 있습니다. 보존과 재생은 하드웨어 타당성을 입증하지 않습니다.

## 2026-10-26: 축 구동 압축성 연료 챔버

`compressible_fuel_chamber`는 회전축을 유한한 `compressible_fuel` 저장조에 연결합니다. 축 운동이 체적을 바꾸며 동일한 압력 일이 유체 에너지와 축 토크를 바꿉니다. 저장조는 `equilibrium_fuel_duct`에 연료를 공급하거나 받으며 평형 플래시 증발과 응축을 처리합니다.

`compressible-fuel-chamber-duct` 또는 `electric-compressible-fuel-duct`를 실행합니다. 셀 상태와 함께 저장조 질량, 체적, 압력, 온도, 엔트로피, 증기분율 및 챔버 토크, 동력, 일을 읽습니다. 독립 액체 일과 이상증기 극한, 별도 역산 평형 등엔트로피선과 압력 구적, 액체 축 ODE, 이상증기 반이산 방정식 RK4 세분화를 검사합니다. 보존, 전기/기어/유압/클러치 조합, 이식 재생, 실제 MCP, 할당 없는 트랜잭션은 별도로 확인합니다. 수치 결과는 검증 증거에 기록합니다.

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

가변 체적 저장조는 반 수송, 전체 축 일, 반 수송 순서로 계산합니다. 수송은 수치 확산을 가진 1차이며 대칭 분할이 차수를 높이지 않습니다. 매끄러운 닫힌 액체 축 운동은 2차 수렴합니다. 기계 구간의 각 증가량은 0.25 rad로 제한합니다. CFL, 물성 범위, 전체 롤백, 취소, 독립 분기는 그대로 적용됩니다. 정지 포트/하우징 충격량은 피스톤 압력 일과 구분합니다.

매개변수는 `unverified`입니다. 압축성이고 열팽창이 0인 액체와 이상증기의 평형 순수 의사유체, 혼합 챔버, 강체 셀을 가정합니다. 온도와 압력 범위를 지켜야 합니다. 챔버 벌크 운동에너지는 해석하지 않으며 자동 체크 밸브가 없습니다. 유한 속도 핵생성, 상간 미끄럼, 실제 유체 임계 거동, 실측 보정, 실제 Unity 인수 검증은 남아 있습니다.

## 2026-10-23: 압축성 평형 연료 덕트

`equilibrium_fuel_duct`는 명시적인 `compressible_fuel` 셀을 통해 질량, 운동량, 총에너지를 수송합니다. 액체는 압축성이며 증기는 이상기체이고 두 상은 압력, 온도, 속도를 공유합니다. 국소 평형으로 응축과 플래시 증발을 계산합니다. 유한한 정지 저장조 2개와 유한 열벽이 수지를 닫습니다.

`equilibrium-fuel-condensing-duct` 또는 `equilibrium-fuel-flashing-duct`를 실행합니다. 각 셀은 밀도, 속도, 상분율, 음속, 온도, 에너지를 제공합니다. 포트 질량과 에너지, 벽 충격량, 전체 재고도 관측합니다. 독립 검사는 액체 압축 일, 이상증기 극한, 화학 퍼텐셜 일치, Clapeyron 및 Gibbs 관계, 엔트로피 역산 음속, 질량에너지 역산, 보존, 유한 벽 마찰을 다룹니다. 셀 평균 음향 오차는 8, 16, 24개 셀에서 감소합니다. 정확한 재생, 롤백, 취소, 분기, 할당 없는 스텝, 이식 가능한 asset, 실제 MCP는 따로 검증하며 자세한 결과는 검증 증거에 기록합니다.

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

보존형 Rusanov 플럭스는 동일한 하위 스텝 상태에서 모든 면을 갱신합니다. 속도 상한은 최대 절대속도와 물성 음속 상한의 합입니다. CFL 한계는 최소 포트 체적의 0.2배를 면적과 속도로 나눈 값이며 구간당 최대 4096 하위 스텝입니다. 수송과 국소 정확 저항 감쇠는 1차 분할을 사용합니다. 수치 확산은 총 엔트로피 변화에 포함하며 보고된 마찰열과 구분합니다. 정지 경계는 기계적 일 없이 저장조 운동량을 흡수하고 유입 운동에너지는 유한 저장조의 내부에너지로 바뀝니다. 잘못된 상태나 반올림 오차를 넘는 엔트로피 감소는 전체 배치를 거부합니다. 시간 간격을 줄이고 물성 범위와 셀 해상도를 확인하십시오.

매개변수는 `unverified` 상태입니다. 선언된 온도와 압력 범위, 양의 잠재 엔탈피, 분리된 공존 비체적, 희박 증기 조건을 지켜야 합니다. 순간 균질 평형을 가정한 강체 등단면 수평 덕트입니다. 유한 속도 핵생성, 상간 미끄럼, 표면장력, 중력, 관 탄성, 실제 유체 임계 거동은 제외합니다. 1차 수치 확산은 상변화와 음향 전면을 흐리게 할 수 있습니다. 보존과 재생은 공간 정확도나 실측 하드웨어 타당성을 입증하지 않습니다. 실제 Unity 인수 검증은 남아 있습니다.

## 2026-10-23: 유한 액체 연료 관로 운동량

`fuel_inertial_pipe`는 두 유한 연료 노드와 유한 열벽을 연결합니다. 수평 강체 관로는 양 용기 외에 자체 액체 질량, 열 내부에너지와 운동에너지를 갖습니다. 밀도는 일정하고 온도는 완전 혼합으로 변합니다. 포트와 관로 전체가 액체여야 하며 기존 준정적 연결은 별도 2상 거동을 유지합니다.

독립 유한 컴플라이언스 조화해와 별도 비선형 운동량·온도 RK4로 정확도와 1차 세분화를 확인합니다. 열 분배, 쌍 엔트로피, 역전, 전체 원장, 클러치 시험 구간, 무할당, 롤백, 취소와 독립 분기를 검사합니다. 이식 자산과 실제 MCP가 모든 경계를 검사합니다. 실측 보정이나 실제 Unity 합격은 아닙니다.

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

운동량은 중점 유량과 수용된 최종 압력을 사용합니다. 포트 에너지와 혼합은 후진 오일러이므로 전체 결합은 1차입니다. 무마찰에서도 최종 압력 이산화가 진동 일부를 수치 열로 바꾸지만 물리 마찰에는 포함하지 않습니다. 쌍 엔트로피는 혼합·시간 이산화를 포함합니다. 영유량 이벤트는 정·역방향 이력을 분리합니다.

매개변수는 `unverified`입니다. 재료 온도·압력 범위와 압력 보정 액상 안정성을 지킵니다. 실패 구간은 전체 롤백되며 틱을 줄이고 공급 고갈·압력·상을 확인합니다. 변밀도 2상 운동량, 공동현상, 음파, 중력, 이동 관 형상과 열 전선 해상은 제외합니다. 규정 연소는 상세 화학평형·반응 엔트로피 정확도를 입증하지 않습니다.

## 2026-10-20: 액체 입구 운동량 기준 모델

`LiquidColumn`은 단면적, 균일 속도, 액체 밀도와 온도가 일정한 수평 강체 관의 독립 C# 기준입니다. 각 국소 구간의 절대 포트 압력이 주어집니다. 선형·이차 저항은 명시적 연구 입력입니다. 그래프 컴포넌트가 아니며 기존 연료 네트워크와 노즐 방정식을 바꾸지 않습니다.

독립 무손실 가속, 선형 저항 지수해와 이차 저항 쌍곡 탄젠트 해로 극한을 확인합니다. 독립 변압 RK4는 역전을 포함한 매끄러운 2차 세분화를 검사합니다. 수동 감쇠, 정상 흐름, 전체 에너지 균형, 비음 엔트로피, 거부, 불변 공유와 할당을 두 어셈블리에서 검사합니다.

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

매개변수는 `unverified`입니다. 압력 하한은 호출자가 선언한 액상 유효 경계이며 증기압이나 NPSH 예측이 아닙니다. 압축성, 음파, 중력, 이동 형상, 열 저장, 공동현상, 상간 미끄럼과 상 완화는 범위 밖입니다. 2상 연료 연결은 준정적입니다. 실제 Unity 수용과 실측 보정은 별도입니다.

## 2026-10-20: 증기 질량분율 동결 연료 토출과 유한 수용실

연료 도메인 펌프는 이제 물리 니들과 증기 질량분율 동결 토출을 통해 유한 액체 체적 연소 수용실에 공급합니다. 전체 재고에는 상변화, 배제 일, 제트 운동에너지 및 정지 벽 충격량이 포함됩니다.

독립 베르누이·이상기체 극한, 별도 혼합 유속 최대화, 에너지/엔트로피 및 독립 적분 노즐/수용실 ODE로 방정식을 검사합니다. 시간 수렴은 1차입니다. 이식 자산 재생, 실제 MCP, 롤백, 취소, 독립 분기 및 할당 검사가 통합을 확인합니다. 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

매개변수는 `unverified`입니다. 선언 온도 경계, 양의 기체 체적, 희박 증기 영역을 지킵니다. 입구 국소 관성, 유한 속도 핵생성, 상간 미끄럼, 분무 해상, 실제 유체 임계 거동 및 실측 보정은 빠져 있습니다. 규정 연소는 화학평형이나 반응 엔트로피 정확도를 입증하지 않습니다. 입구 동역학, 점화, 흡배기, 손실 및 ECU/TCU 협조로 진행합니다.

## 2026-10-20: 축 구동 상변화 연료 펌프

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. 새 연료 펌프 검사는 두 어셈블리 대상을 모두 다룹니다. Standard 검사는 .NET 10에서 호스팅되며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

독립 액체 압력/일, 이상 증기 단열선, 2상 엔트로피 반전으로 폐쇄 관계를 검증합니다. 닫힌 액체 축 운동은 2차, 상변화 충전/공급은 독립 반전 RK4 참조에 대해 1차 세분화를 보입니다. 입구 부족, 충분한 액체 공급, 전기 구동, 기어/유압/클러치 조합, 정확한 재생, 롤백, 메모리 검사가 통합을 다룹니다. 자산 v33은 기하를 저장하고 v1-v32를 읽습니다. 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

매개변수는 `unverified`입니다. 온도, 압력, 분해 가능한 체적 한계가 전체 주기에 적용됩니다. 비압축 액체, 이상 의사 성분 증기, 순간 공통 온도 평형 및 외부 케이스 압력 0을 가정합니다. 국소 입구 관성/NPSH, 초킹, 핵생성 지연, 밸브 관성/이력, 실제 혼합 연료 및 실측 보정은 남습니다. 물리 인젝터 연결과 수신부 변위/운동 일 결합도 별도 요구입니다.

- `artifacts/reports/fuel-pump-final-2026-10-20.log`
- `artifacts/reports/fuel-pump-evidence-2026-10-20.json`
- `artifacts/reports/fuel-pump-baseline-2026-10-20.json`
- `artifacts/reports/fuel-pump-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-doc-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-provenance-audit-2026-10-20.json`
- `tests/Power.Tests/Fixtures/equilibrium-fuel-network-v32.powerasset`
- `artifacts/reports/equilibrium-fuel-pump.json`
- `artifacts/reports/electric-equilibrium-fuel-pump.json`

[축 구동 상변화 연료 펌프](FUEL_CHAMBER_PUMP.ko.md)


## 2026-10-20: 상평형 연료 수송 네트워크

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. 새 연료 네트워크 검사는 두 어셈블리 대상을 모두 다룹니다. Standard 검사는 .NET 10에서 호스팅되며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

실험은 공존 상태로 이동하는 액체 배출, 역류, 개도 변경, 유한 벽/전기기계 열 결합을 다룹니다. 독립 액체 압력 지수해, 동시 2상 질량/엔탈피/열 ODE, 열 구동 역류, 클러치 시험 포착으로 정확도와 조합을 검사합니다. 자산과 실제 MCP가 모든 샘플 값과 해시를 유지합니다. 자산 v32는 물성을 저장하고 v1-v31을 읽습니다. 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

구성 관계의 물성 및 분해 가능한 벽 변형 한계가 계속 적용됩니다. 매개변수는 `unverified`입니다. 펌프 충전과 축 일, 인젝터 연결, 국소 관성, 초킹, 핵생성 지연, 상간 미끄럼 및 실제 혼합물 측정은 별도 작업입니다. 기존 펌프 공급 인젝터 레일은 연결 구현까지 분리 액체 경로를 유지합니다.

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

[상평형 연료 수송 네트워크](EQUILIBRIUM_FUEL_NETWORK.ko.md)


## 2026-10-20: 탄성 연료 체적 참조 모델

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. 새 구성 관계 검사는 두 어셈블리 대상을 모두 다룹니다. Standard 검사는 .NET 10에서 호스팅되며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

화학 퍼텐셜, Clapeyron 기울기, 열량 및 엔트로피 도함수, 탄성 저장을 포함한 Gibbs 관계를 비교합니다. 독립 구속 엔트로피 최대화는 포화 솔버를 사용하지 않습니다. 강체 용기, 이상 기체 및 광역성 비례 극한과 유한 열욕 RK4 세분화가 독립 참조입니다. 열교환은 총에너지를 보존하며 총엔트로피 비감소 조건에서 1차 수렴합니다. 실측 연료 유효성이나 Unity 승인을 뜻하지 않습니다.

순수 연료 탄성 용기 폐쇄 관계는 액체, 증기 및 탄성 저장을 동반한 공존을 풉니다. 국소 구성 관계 참조이며 그래프의 펌프 및 노즐 수송에는 통합이 필요합니다.

- `artifacts/reports/compliant-volume-verify-2026-10-20.log`
- `artifacts/reports/compliant-volume-evidence-2026-10-20.json`
- `artifacts/reports/compliant-volume-baseline-replays-2026-10-20.json`
- `artifacts/reports/compliant-volume-doc-audit-2026-10-20.json`
- `src/Power.Core/CompliantFuelVolume.cs`
- `tests/Power.Tests/CompliantFuelVolumeChecks.cs`

[탄성 연료 체적 참조 모델](COMPLIANT_FUEL_VOLUME.ko.md)


## 2026-10-20: 유한 체적 연료 탱크 상평형

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증 상태입니다.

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

`equilibrium-tank-supply`는 역회전, 연료 통기와 유한 가열 벽을 검사합니다. `equilibrium-tank-fired-cylinder`는 같은 공급을 연소 엔진에 연결합니다. 독립 엔트로피 최대화, 화학 퍼텐셜/열용량 미분, 연립 ODE 수렴, 완전 수지, 재현, 롤백과 할당을 검증합니다. 자산 v31은 플래그를 보존하고 v1-v30을 읽습니다.

- `artifacts/reports/tank-phase-verified-2026-10-20.log`
- `artifacts/reports/tank-phase-evidence-2026-10-20.json`
- `artifacts/reports/tank-phase-baseline-replays-2026-10-20.json`
- `artifacts/reports/tank-phase-schema-audit-2026-10-20.json`
- `artifacts/reports/tank-phase-doc-audit-2026-10-20.json`
- `artifacts/reports/equilibrium-tank-supply.json`
- `artifacts/reports/equilibrium-tank-fired-cylinder.json`
- `tests/Power.Tests/Fixtures/equilibrium-injected-cylinder-v30.powerasset`

펌프·열·통기 연성 예는 1차 수렴을 보입니다. 공급의 두 상은 지정 물성 온도 구간 안에 있고 총밀도는 binary64 반올림 여유를 두고 액체보다 낮습니다. 일정 밀도/공통 기체 물성, 순간 평형과 평면 계면은 연구 근사입니다. 실제 혼합물, 표면장력, 슬로싱, 유한 속도, 실측 보정과 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

[TANK_PHASE_EQUILIBRIUM.ko.md](TANK_PHASE_EQUILIBRIUM.ko.md)

## 2026-10-13: 연료 상평형과 액체 공급 경계

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증 상태입니다.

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

`equilibrium-fuel-cell`은 응축, 통기 증발과 재응축을 보여 줍니다. `equilibrium-injected-cylinder`는 통기 탱크 엔진에 가역 수용부 상평형과 공급 여유를 추가합니다. 독립 엔트로피 최대화, 해석적 극한, 연립 ODE 수렴, 완전 재현, 롤백과 할당 검사를 수행합니다. 자산 v30은 물성을 보존하고 v1-v29를 읽습니다.

압력 비교는 binary64 반올림 범위 `64 * epsilon * max(p, p_sat)`만 허용하며 `epsilon = 2^-52`입니다. 보고 여유를 클램프하지 않습니다. 벌크 포화 검사이므로 국소 압력 손실과 펌프 NPSH에는 유동을 해상하는 모델이 필요합니다. 독립 검사에서는 단열 플래시와 유한 벽 열교환의 총엔트로피가 감소하지 않을 것도 요구합니다.

- `artifacts/reports/phase-equilibrium-verified-2026-10-13.log`
- `artifacts/reports/phase-equilibrium-evidence-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-baseline-replays-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-doc-audit-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-schema-audit-2026-10-13.json`
- `artifacts/reports/equilibrium-fuel-cell.json`
- `artifacts/reports/equilibrium-injected-cylinder.json`
- `tests/Power.Tests/Fixtures/vented-tank-liquid-cylinder-v29.powerasset`

매개변수는 `unverified`입니다. 실측 가솔린 물성, 다성분 또는 유한 속도 상변화, 해상된 액체 변위/분무와 OEM 보정은 제공하지 않습니다. 실제 Unity Editor/Play/Player/IL2CPP 수용은 미완성입니다.

[FUEL_PHASE_EQUILIBRIUM.ko.md](FUEL_PHASE_EQUILIBRIUM.ko.md)

## 2026-10-08: 탱크 형상과 유한 헤드스페이스

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증 상태입니다.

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

`vented-tank-liquid-cylinder`와 `vented-tank-needle-cylinder`는 탱크 1513, 기체 1520, 통기 입력 960을 사용합니다. 자산 v29는 형상을 저장하고 v1-v28을 읽습니다. 해석적 일/미분, 독립 ODE 수렴, 수지, portable/MCP 재현, 롤백과 무할당 단계 검사가 통과했습니다.

- `artifacts/reports/tank-headspace-closure-2026-10-08.log`
- `artifacts/reports/tank-headspace-evidence-2026-10-08.json`
- `artifacts/reports/tank-headspace-doc-audit-2026-10-08.json`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/vented-tank-liquid-cylinder.json`
- `artifacts/reports/vented-tank-needle-cylinder.json`
- `tests/Power.Tests/Fixtures/recirculating-liquid-cylinder-v28.powerasset`

강체 혼합 탱크, 비압축 액체와 이상기체 모델입니다. 슬로싱/정수압 형상, 상평형, 캐비테이션, 실측 펌프/밸브 맵, OEM 보정과 실제 Unity Editor/Play/Player/IL2CPP는 미완성입니다. 매개변수는 `unverified`입니다.

[TANK_HEADSPACE.ko.md](TANK_HEADSPACE.ko.md)

## 2026-10-08: 전체 실험실 및 구성요소 검색

필수 직렬 검증이 로컬 Windows x64/.NET 10.0.12에서 통과했습니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증 상태입니다.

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

CLI `list-labs`, MCP 예제, Unity 내보내기와 직렬 검증은 공통 목록을 사용합니다. 모든 소스가 포함되고 공개 예제는 실제 stdio로 검증되며 공개 구성요소는 전체 모델 스키마와 일치합니다. 모든 실험실 지문, 소스 해시와 각 샘플 상태 해시는 기준과 일치합니다. 자산 v28과 이전 읽기 지원은 바뀌지 않았습니다.

문서 감사는 열 가지 언어의 대응 절, 단일 언어 전환 행과 전체 실험실 표를 확인합니다. 목록과 CLI 응답은 `power.laboratory_catalog.v1.schema.json`에 맞습니다.

- `artifacts/reports/development-review-baseline-2026-10-08.log`
- `artifacts/reports/development-review-final-2026-10-08.log`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/development-review-evidence-2026-10-08.json`
- `artifacts/reports/development-review-catalog-2026-10-08.json`

탱크 형상/헤드스페이스, 더 완전한 엔진 동작, ECU/TCU 조정, 실측 보정과 실제 Unity 인수는 아직 미완성입니다. 연구 매개변수는 계속 `unverified`입니다.

## 2026-10-05: 추적 가능한 연료 릴리프 반환

필수 직렬 검증은 로컬 Windows x64/.NET 10.0.12에서 통과합니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

독립 릴리프 감쇠/일, 기계/압력/열 동시 세분화, 열 비율, 다중 경로, 외부 경계, replay, rollback과 할당 검사가 통과합니다. 비등이나 미해상 전달 구간은 전체 배치를 실패시킵니다. 탱크 기하/통기, 실측 밸브/펌프, 캐비테이션, 분무, OEM 보정과 실제 Unity Editor/Play/Player/IL2CPP는 미완성입니다.

[CI 37273231730](https://github.com/Water-Run/Power/actions/runs/37273231730)

[LIQUID_FUEL_RETURN.ko.md](LIQUID_FUEL_RETURN.ko.md)

## 2026-10-05: 유한 액체 연료 탱크

필수 직렬 검증은 로컬 Windows x64/.NET 10.0.12에서 통과합니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

탱크 질량과 열 에너지는 정확히 영이 되며 전진 펌프 유량/반력은 사라지고 축은 실제 동역학을 유지합니다. 반환 흐름은 레일 혼합 온도로 액체 재고를 회복합니다. 독립 습윤 해석 교환, 고갈 축/압력 에너지, 완전 rollback과 할당 검사가 통과합니다.

화학 경계 에너지는 배기로 나가는 미연 연료를 포함합니다. 탱크 전달은 내부이며 통합 검사는 전체 화학 재고 변화와 방출 열의 합을 순 화학 경계 에너지와 비교합니다.

기하학적 용량, 통기/기체 공간/슬로싱, 캐비테이션, 실측 충액/효율/조압과 분해 분무는 미완성입니다. 매개변수는 `unverified`이며 실제 Unity Editor/Play/Player/IL2CPP와 OEM 보정은 미검증입니다.

이전 펌프 공급 리비전은 Windows, Linux, macOS CI를 통과합니다. 해당 실행은 이번 유한 탱크 변경을 검증하지 않습니다.

`144ac3d5d0f15d0eafefe713996f2b08d8ae3ea4` · [CI 37269218379](https://github.com/Water-Run/Power/actions/runs/37269218379)

[LIQUID_FUEL_TANK.ko.md](LIQUID_FUEL_TANK.ko.md)

## 2026-10-05: 펌프 공급 액체 연료 레일

필수 직렬 검증은 로컬 Windows x64/.NET 10.0.12에서 통과합니다. Standard 어셈블리 검사는 .NET 10에서 실행하며 실제 Unity Editor/Play/Player/IL2CPP는 미검증입니다.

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

물리/트랜잭션 여섯 그룹, 자산 두 그룹, 통합 세 그룹과 실제 MCP 시나리오 두 그룹이 공급 경로를 검사합니다. 유입 연료 열/화학 에너지는 가스 경계 에너지와 누적되고 압력 저장은 한 번만 계산합니다. 압력 KPI는 초기 압력 대신 펌프 전용 해석 상한 920541.8 Pa를 사용합니다.

원천은 명시적 외부 경계이며 모델링된 유한 연료 탱크가 아닙니다. 탱크 고갈, 펌프 효율/조압, 라인 손실, 캐비테이션, 압력 의존 물성과 유한 체적 분무는 미완성입니다. 매개변수는 `unverified`이며 OEM 보정이나 실제 Unity Editor/Play/Player/IL2CPP 검증을 입증하지 않습니다.

이전 AT 체크포인트도 기록된 리비전에서 Windows, Linux, macOS CI를 통과합니다. 해당 실행은 이번 연료 공급 변경을 검증하지 않습니다.

`0d5a98583723b39e5a0b7723d06e988ebea1a425` · [CI 37259428892](https://github.com/Water-Run/Power/actions/runs/37259428892)

[PUMP_FED_FUEL.ko.md](PUMP_FED_FUEL.ko.md)

## 2026-10-05: 유압 AT 피드백과 압력 제어

필수 직렬 검증이 Windows x64/.NET 10.0.12에서 통과했습니다. Release 빌드는 경고나 오류가 없습니다. 실제 Unity와 새로운 Linux/macOS 검증은 미확인 상태입니다.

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

8개 물리/트랜잭션 그룹은 모든 전진/후진 단, 실제 압력/접촉/잠금, 밸브 소유권, 클록과 PI 한도를 확인합니다. 고장은 공급 손실, 막힌 배출, 체결/해제 시간 초과, 이동 방향 인터록과 확인된 잠금 손실을 포함합니다. 2개 자산 그룹은 형식화된 경로를 보존하고 재서명 다운그레이드를 거부합니다. 3개 통합 그룹과 2개 실제 MCP 시나리오는 모든 스칼라와 상태 해시가 일치합니다.

후진 시작과 고장 복구는 500 ms에서 Applying이며 선언된 시간 초과 안에서 800 ms 이전에 확인됩니다. 검사는 고정 지연 대신 실제 잠금을 따릅니다. 안전 배출 명령은 물리적 막힘을 없애지 못합니다. 엔진/행성기어/액추에이터/제어 그래프는 변경 없는 128 한도 안에 122 상태를 보존합니다.

매개변수는 `unverified`입니다. ECU 토크 협조, 상세 센서/밸브, 전체 차량 고장, OEM 보정 및 실제 Editor/Play/Player/IL2CPP 검증은 미완성입니다.

[AT_CONTROL.ko.md](AT_CONTROL.ko.md)


## 2026-10-02: 공유 AT 유압 공급과 동적 피스톤 구동

필수 직렬 `dotnet run --file tools/Build.cs -- verify`가 Windows x64/.NET 10.0.12에서 로컬로 통과합니다. 관리형 검사 **354/354**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **273/273**, 실제 MCP 그룹 **37/37**, Zig 테스트 **16/16**, 네이티브 모델 C# 검사 여섯 개입니다. Release 빌드는 경고/오류가 0입니다. 실험실 **34**개가 모두 통과하고, 원래 기준선 값 **176**개가 모두 정확히 일치합니다. C/C++/Lua 감사는 비어 있습니다. 실제 Unity와 새로운 Linux/macOS 수용은 미검증으로 남습니다.

증거 파일:

- `artifacts/reports/at-actuation-closed-2026-10-02.log`: 완전한 직렬 실행.
- `artifacts/reports/at-actuation-evidence-2026-10-02.json`: 로그/보고서/소스 다이제스트, 압력/행정/접촉 상태, 펌프 일과 전체 재고/에너지 한계.
- `artifacts/reports/at-actuation-schema-audit-2026-10-02.json`: 문서 34개가 모두 jsonschema 4.25.1로 검증됨.
- `artifacts/reports/at-finer-10000.json`과 `at-finer-5000.json`: 더 촘촘한 결합 점화 기준. 작성 문서는 명시적으로 유지됩니다.

물리/트랜잭션 그룹 여섯 개가 불변 일반 그래프 하향, 실제 압력/행정/접촉 용량, 독립적인 동시 RK4 펌프-압력-운동 정밀화, 완전한 스윕 재고, 펌프 일과 경로가 지정된 열, 공통 공급 분기 여섯 개, 명시적 단위/행정/기준/채널 오류, 취소, 늦은 롤백, 독립 분기, 할당 없는 스텝을 검사합니다. 단일 액추에이터 열 검사는 소스 일, 축 운동 에너지 변화, 펌프 일에서 축 항력 열을 독립적으로 유도합니다. 전면/후면 면적은 명시적으로 남습니다. 예제는 0.001/0 m2를 쓰므로 전면 스윕 체적을 재고에 유지합니다.

통합 그룹 세 개와 새로운 실제 MCP 시나리오 두 개가 다섯 분기 토크 트레인 경계 **201**개와 여섯 분기 점화 경계 **87**개에서 모든 스칼라와 상태 해시를 보존합니다. 도우미와 JSON 지문이 일치합니다. 이전의 체결 채널은 없습니다. 실제 충전/배출 입력만 압력과 운동을 구동합니다. 초기 패드 용량이 영이면 적용 명령이 있어도 영으로 남습니다. 물리적 잠금은 전진 상/하단 경로 네 개 모두에서 확인됩니다. 점화 록업도 실제 피스톤 운동을 사용합니다. 압력 에너지와 피스톤/복귀/패드/스톱 에너지는 모두 완전한 트랜잭션과 전역 에너지 장부에 남습니다.

더 성긴 40/20/10-us 최종 상태 비교는 비단조였습니다. 10 us 대비 정규화 오차는 40 us에서 `1.74505e-5`, 20 us에서 `2.19913e-5`였습니다. 그 실패한 기준은 통과한 수렴 결과로 다루지 않습니다. 더 촘촘한 **20/10/5-us** 비교는 오차가 감소하는 구간에 들어갑니다. 5 us 대비, 엔진/차량/압력/행정/일/열 출력 여덟 개에 대한 정규화 최댓값은 20 us의 **2.01463e-5**에서 10 us의 **6.51409e-6**로 감소합니다. 모든 기준 실행은 물리 KPI와 정확한 자체 런타임 리플레이를 만족합니다. 규정된 하이브리드 인계에서 전역 수렴 차수나 OEM 정확도는 추론하지 않습니다.

| 최종량 | 다섯 분기 트레인 (2 s) | 점화 여섯 분기 트레인 (0.8 s) |
|---|---:|---:|
| 엔진/소스 속도 | 102.2242615437 rad/s | 36.2608726849 rad/s |
| 차량 속도 | 8.5186884620 rad/s | 13.5978272568 rad/s |
| 라인 압력 | 1.1963842937 MPa | 1.0666023745 MPa |
| 펌프 일 | 117.4226709117 J | 37.6491650676 J |
| 보고 상태 | 83 | 106 |
| 최대 샘플 에너지 잔차 | `1.64680e-7 J` | `1.29307e-8 J` |
| 최대 스윕 재고 잔차 | `1.18076e-18 m3` | `2.94767e-19 m3` |
| 최대 기어 위상 잔차 | `5.68434e-14 rad` | `1.42109e-14 rad` |
| 지문 | `f61d582874bd086b` | `4e83efb34de63922` |
| 최종 해시 | `9307fb49117dad0a` | `70e00a107ef1ca6d` |

소스 SHA-256은
`119008206e0d1a5372ec399665d30669ac41bbf2f0fbc0c27c56bf3bc90c8f02`
(토크 트레인)와
`9659b282454202857b16ee2dbc0226f30b79549fedab88b4c79f92c6c6e66801`
(점화)입니다. 조밀한 점화 플랜트는 엔진, 컨버터, 압력, 액추에이터 상태를 제거하지 않고 기존 128-state 한계 안에 106 states로 들어갑니다. 기존 v24 레코드로 충분하며, 새 자산 형식은 도입하지 않습니다. 실제 37-scenario MCP 모음은 이 더 큰 결합 플랜트를 포함해 300 s로 유계입니다.

매개변수와 맵은 `unverified`로 남습니다. 밸브 스케줄은 규정되어 있습니다. 완전한 AT 피드백, ECU 토크 협조, 측정된 밸브 바디 거동, 실/캐비테이션/에어레이션/온도 모델, OEM 교정은 열려 있습니다. 준비된 Studio 가져오기/재생은 실제 Editor/Play/Player/IL2CPP 수용을 입증하지 않습니다. 전체 목표는 미완료로 남습니다. [AT_HYDRAULIC_ACTUATION.ko.md](AT_HYDRAULIC_ACTUATION.ko.md)를 참고하세요.

## 2026-10-02: 절대 유성 자전, 궤도 관성과 네 개의 물리적 물림

필수 직렬 `dotnet run --file tools/Build.cs -- verify`가 Windows x64/.NET 10.0.12에서 로컬로 통과합니다. 관리형 검사 **345/345**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **267/267**, 실제 MCP 그룹 **35/35**, Zig 테스트 **16/16**, 네이티브 모델 C# 검사 여섯 개입니다. Release 빌드는 경고/오류가 0입니다. 실험실 **32**개가 모두 통과하고, 과거 기준선 값 **176**개가 모두 정확히 일치합니다. C/C++와 Lua 감사는 비어 있습니다. 실제 Unity와 새로운 Linux/macOS 수용은 미검증으로 남습니다.

증거 파일:

- `artifacts/reports/resolved-planets-endpoint-2026-10-02.log`: 전체 직렬 실행.
- `artifacts/reports/resolved-planets-evidence-2026-10-02.json`: 로그/보고서/소스 다이제스트, 기하, 자전/궤도 에너지, 잔차와 수치 진단.
- `artifacts/reports/resolved-planets-schema-audit-2026-10-02.json`: 유효한 문서 32개. 잘못된 캐리어 물림 경우 여덟 개는 jsonschema 4.25.1이 거부합니다.
- `artifacts/reports/resolved-planet-failure-2026-10-02.json`과 `resolved-planet-refinement-failure-2026-10-02.json`: 수정 전에 보존된 추적.

물리/트랜잭션 그룹 여덟 개가 부호 있는 캐리어 상대 비, 독립적인 가속도 공간 질량 행렬, 강체 피치 기하, 유성별 질량/자전 합산과 궤도 관성, 전진/후진 반사 관성 네 개 모두, 각운동량, 합이 영인 물림 반력 동력, 캐리어 포획 충격량/열, 20-second 부하 오버드라이브, 단위/패킹/기준 오류, 취소, 늦은 롤백, 분기, 할당 없는 스텝/리드백을 검사합니다. 이식 그룹 두 개는 완전한 부호 있는 비, 캐리어, 자전 저장을 유지하고, 잘못된 레코드를 거부하며, 다이제스트를 다시 봉인한 v23 다운그레이드를 거부하고, 진짜 v23 축소 그래프를 리플레이합니다. 그 SHA-256은
`f2bd390e8ecf013e5843ed3352ccf2a2828133b541fc61d7927995f8ac1dc2e2`
이고, 지문 `63d28eb32bc4cfb2`와 모든 경계의 업그레이드 리플레이는 그대로입니다.

초기 토크 트레인 실행은 **1.4033 s** 뒤에 멈췄습니다. 큰 선기어/외측 유성 속도 잔차는 `1.2406076e-11 rad/s`로, 바뀌지 않은 한계 `1.2406654e-11 rad/s`에 가까웠습니다. 위상 오차는 영이고 에너지 잔차는 `5.26143e-10 J`였습니다. 상대 Schur 정밀화만으로는 정지가 **1.4494 s**까지 늦춰졌습니다. 자유 중점 풀이는 이제 앞선 반올림을 반복해서 반사하는 대신 `v_next=2 v_mid-v_old`를 써서 `G v_next=0`을 강제합니다. 정확히 호환되는 이전 상태에서는 이것이 보통의 영 중점 제약입니다. 모든 변경은 실제 힘 응답 승수를 쓰며, 그 승수는 평균 반력으로 누적됩니다. 유계 상대 정밀화 세 번이 작은 힘 응답을 개선합니다. 스크래치는 시뮬레이션 소유이거나 생성자 지역이고, 컴파일된 인수는 불변으로 남습니다. 기존 그래프는 앞선 투영/리플레이 거동을 유지합니다. 이 경우를 통과시키려고 관성이나 속도/위상 허용 오차를 줄이거나 늘리지 않았습니다.

통합 그룹 세 개와 새로운 실제 MCP 시나리오 두 개가 토크 트레인 경계 **201**개와 점화/컨버터 경계 **87**개에서 모든 스칼라와 상태 해시가 일치합니다. 도우미와 플랫 JSON 지문이 일치합니다. 절대 내측/외측 자전, 궤도 캐리어 저장, 모든 물림 반력, 완전한 마찰/컨버터 열 장부는 관측 가능합니다. 에이전트 개정, 취소, 잘못된 비의 수리, 독립 중립 분기는 계속 포함됩니다.

| 최종량 | 토크 트레인 (2 s) | 점화 트레인 (0.8 s) |
|---|---:|---:|
| 엔진/소스 속도 | 117.3118882900 rad/s | 40.9899766814 rad/s |
| 차량 속도 | 9.7759906908 rad/s | 15.3712412555 rad/s |
| 내측 유성 절대 속도 | -469.2475531599 rad/s | -204.9498834069 rad/s |
| 외측 유성 절대 속도 | 156.4158510533 rad/s | 122.9699300441 rad/s |
| 유성 자전 에너지 | 23.3037873338 J | 12.2863030022 J |
| 유성 궤도 에너지 | 캐리어가 고정된 상태에서 거의 영 | 15.4891426738 J |
| 보고 상태 | 27 | 41 |
| 최대 샘플 에너지 잔차 | `4.01224e-9 J` | `3.00179e-9 J` |
| 최대 기어 위상 잔차 | `1.13687e-13 rad` | `2.84217e-14 rad` |
| 최대 기어 속도 잔차 | `3.97904e-13 rad/s` | `2.27374e-13 rad/s` |
| 지문 | `d3010be4b33fdbaf` | `faf9384667ece88d` |
| 최종 해시 | `8e1da00bda34941b` | `e606196f7b345c99` |

점화 트레인은 **38.0629762199 mg**를 태우고 **1674.7709536768 J**를 방출합니다. 12.5-us 최종 상태 기준 대비, 엔진/차량/유성 속도와 일/열 출력에 걸친 정규화 최대 오차는 50 us의 `1.13450e-6`에서 25 us의 `1.04173e-6`로 감소합니다. 이것은 규정된 하이브리드 인계를 통한 유계 정밀화이며, 전역 수렴 차수는 주장하지 않습니다.

선언된 동기 쌍 세 개는 링 반지름 **0.1 m**, 내측/외측 유성별 질량 **0.3/1 kg**, 자전 관성 **0.000015/0.0005 kg m2**를 사용합니다. 캐리어 구조 **0.03 kg m2**는 명시적 궤도 관성 **0.0184375 kg m2**를 받습니다. 소스 SHA-256은
`c45d90282097303da44c9405eb6945637b578db84617f0b749efc58ed879f0a5`
(토크)와
`e71d9ea4755826b1dcd916fd0157827b2e845dd48506e32f6291674d56f315f3`
(점화)입니다. 기하, 질량, 맵은 `unverified`로 남습니다. 강체 동기 물림은 제조 부하 분담, 톱니 컴플라이언스, 윤활/손실, 완전한 AT 유압/제어, OEM 동일성, 교정된 차량 거동을 입증하지 않습니다. 준비된 Studio 사례는 캐리어 물림 포트 세 개를 모두 포함합니다. 실제 Editor/Play/Player/IL2CPP 결과를 입증하지는 않습니다. [RESOLVED_PLANETS.ko.md](RESOLVED_PLANETS.ko.md)를 참고하세요.

## 2026-10-02: Ravigneaux 복합 경로와 점화 컨버터 결합

필수 직렬 `dotnet run --file tools/Build.cs -- verify`가 .NET 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **332/332**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **257/257**, 실제 MCP 그룹 **33/33**, Zig 테스트 **16/16**, 네이티브 모델 C# 검사 여섯 개입니다. Release 빌드는 경고/오류가 0입니다. 원래 기준선 값 **176**개가 모두 정확히 일치합니다. C/C++와 Lua 소스 인벤토리는 비어 있습니다. 실험실 **30**개가 모두 통과합니다. 실제 Unity와 새로운 Linux/macOS 수용은 미검증으로 남습니다.

증거 파일:

- `artifacts/reports/ravigneaux-confirmed-2026-10-02.log`: 완전한 직렬 실행.
- `artifacts/reports/ravigneaux-evidence-2026-10-02.json`: 로그/소스/보고서 다이제스트, 상태 한계, 수치 장부와 선언된 한계.
- `artifacts/reports/ravigneaux-schema-audit-2026-10-02.json`: 문서 30개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 토폴로지 경우 여덟 개는 거부됩니다.
- `artifacts/reports/ravigneaux-phase-failure-2026-10-02.json`: 좌표 보상 전의 격리된 진단.

물리/트랜잭션 그룹 여섯 개가 독립적으로 축소된 2x2 자유 질량 행렬, 전진과 후진 반사 관성 네 개 모두, 부재 반력과 합이 영인 기어 반력 동력, 캐리어 브레이크 포획 충격량/열, 긴 부하 오버드라이브, 잘못된 단위/기하/포트, 취소, 늦은 롤백, 독립 분기, 할당 없는 스텝/리드백을 검사합니다. 이식 그룹 두 개는 완전한 캐리어 레코드, 형식 있는 개수, 중복 참조, 위조된 v22 다운그레이드 거부를 검사합니다. 진짜 v22 controlled-DCT 픽스처 SHA-256은
`db90df5fa9ca90067341abdcaf8c3a4a38316794a4b3c8ecc7c89a852375c24e`
이고, 지문 `72122eae163df98e`와 정확한 업그레이드 리플레이는 그대로입니다.

긴 부하 오버드라이브는 처음에 마지막으로 커밋된 **2.9668 s** 경계 뒤에서 멈췄습니다. 이중 피니언 위상 잔차는 `-8.27754e-10 rad`로 `8.27906e-10 rad` 한계에 가까웠고, 속도 잔차는 `-1.77991e-12 rad/s`로 `5.21235e-11 rad/s`와 비교되었습니다. 복합 모델은 이제 트랜잭션 보상 좌표 누적을 사용합니다. 같은 **20-second** 해석적 부하 검사는 위상/속도 허용 오차를 늘리거나 위치를 투영하지 않고 통과합니다. 보정 상태는 모든 구간과 함께 복사되고, 해시되고, 롤백됩니다. 이전에 복합이 없던 모델은 기존 적분/해시 거동을 유지합니다.

통합 그룹 세 개와 실제 MCP 시나리오 두 개가 토크 트레인 경계 **201**개와 점화/컨버터 경계 **87**개에서 모든 출력과 상태 해시를 유지합니다. 마찰 요소 다섯 개가 규정된 전진 상/하단 인계를 물리적으로 수행합니다. 명령 수용을 완료된 잠금으로 다루지 않습니다. 열 저장은 경로가 지정된 모든 클러치/컨버터 열의 합과 일치합니다. 개정 검사, 취소, 유계 입력 거부, 독립 중립 분기는 계속 포함됩니다.

| 최종량 | 토크 트레인 (2 s) | 점화 컨버터 트레인 (0.8 s) |
|---|---:|---:|
| 입력/엔진 속도 | 119.6764605858 rad/s | 42.4589002302 rad/s |
| 차량 속도 | 9.9730383821 rad/s | 15.9220875863 rad/s |
| 보고 상태 | 21 | 35 |
| 다섯 레인지 요소의 마찰열 | 546.0473656082 J | 117.6775595348 J |
| 최대 샘플 에너지 잔차 | `1.87947e-9 J` | `1.96445e-9 J` |
| 최대 기어 위상 잔차 | `3.19744e-14 rad` | `1.06581e-14 rad` |
| 최대 열 장부 차이 | `1.52568e-10 J` | `2.41471e-9 J` |
| 지문 | `63d28eb32bc4cfb2` | `7c207499d9050fc6` |
| 최종 해시 | `4eb3c05eeef034c6` | `0cbed5442969c06f` |

점화 트레인은 **37.7116554560 mg**를 태우고 **1659.3128400630 J**를 방출하며, 컨버터에서 **66.4214778376 J**, 록업에서 **125.9622150447 J**를 소산합니다. 12.5-us 최종 상태 기준 대비, 엔진/차량 속도와 일/열 출력 세 개에 걸친 정규화 최대 오차는 50 us의 `9.92882e-7`에서 25 us의 `7.19762e-7`로 감소합니다. 이것은 규정된 하이브리드 이벤트를 통한 유계 정밀화이며, 주장된 전역 수렴 차수가 아닙니다.

소스 SHA-256은
`8063388dbd341fd16b05ab971f6c2cc23d87ebfee3681da9d1ffcf95fffa52a0`
(토크 트레인)와
`55587bff2a2e5f33c6e876ed0d539615cfee1daf938d72dc4946c39a36a74d44`
(점화 트레인)입니다. 연구 매개변수/맵은 `unverified`로 남습니다. 내부 유성 자전, 상세 기어 손실, AT 유압/제어, ECU 협조, 정확한 OEM 토폴로지, 측정된 샘플은 열려 있습니다. Unity 가져오기/재생 테스트는 더 이른 인수 개수 오류를 고친 경우를 포함해 개별 리소스 사례로 준비되어 있습니다. 관리형 실행에서 Editor/Play나 IL2CPP 결과를 추론하지 않습니다. [RAVIGNEAUX_TRANSMISSION.ko.md](RAVIGNEAUX_TRANSMISSION.ko.md)를 참고하세요.

## 2026-10-01: 샘플링 DCT 동기화, 단계적 인계와 결합 점화 제어

필수 직렬 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **321/321**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **249/249**, 실제 MCP 그룹 **31/31**, Zig **16/16**, C# ABI 검사 **6/6**입니다. Release 빌드는 경고/오류가 0입니다. 과거 기준선 값 **176**개가 모두 정확히 일치하고, C/C++/Lua 감사는 비어 있습니다. 실제 Unity와 새로운 Linux/macOS 수용은 미검증입니다.

증거 파일:

- `artifacts/reports/tcu-final-2026-10-01.log` — 완전한 직렬 실행.
- `artifacts/reports/tcu-evidence-2026-10-01.json` — 범위, 로그/소스 다이제스트, 실제 기어/결함/단계, 상태 한계, 위상과 에너지 잔차.
- `artifacts/reports/tcu-schema-audit-2026-10-01.json` — 실험실 **28**개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 제어기 경우 **10**개는 거부됩니다.
- `artifacts/reports/controlled-dual-clutch.json`과 `artifacts/reports/controlled-fired-dual-clutch.json` — 완전한 보고서.

물리/제어 그룹 여덟 개가 확인된 경로 일곱 개 모두, 무부하 사전 선택, 단계적 배타 구동 인계, 부호 있는 후진, 이동 방향 차단, 동기화 시간 초과, 지속적인 확인 잠금 상실, 중립/새 목표 회복, 적분·정적·즉시·예약 입력 검사, 10개 채널 소유권, 정수 샘플링, 불변 경로, 취소/늦은 롤백, 분기, 할당 영을 검증합니다. 20-second 제어 실행은 엄격한 기어 위상 보존과 에너지를 검증합니다. 제어기 결과는 관측 가능한 결함으로 남습니다. 성공한 변속이나 수치 실패로 조용히 다루지 않습니다.

긴 부하 동기화는 3.7688 s에서 누적된 좌표 반올림 오차를 처음 드러냈습니다. 기어 속도 잔차는 한계 안이었고, 정규화 위상 오차 `-3.2883917811e-10`은 기존 한계 `3.2882809435e-10`을 근소하게 넘었습니다. 새로운 제어 모델은 이제 트랜잭션 보상 보정과 함께 중점 속도 좌표를 누적합니다. 엄격한 허용 오차를 늘리지 않았고, 어떤 상태 위치도 선택된 비 위로 투영하지 않았습니다. 이전 모델은 앞선 적분/해시 거동을 유지합니다. 새 보상은 실제 구간과 추측 구간마다 복사되고, 해시되고, 롤백됩니다.

명시적 보고 상태 상한은 **128**입니다. 노드/컴포넌트 한계는 **32/64**로 남습니다. 직렬 빌드/테스트 거동은 바뀌지 않습니다. 32-rotor/64-RL-state 모델은 정확히 128개의 보고 상태에서 컴파일되고 스텝합니다. 더 높은 추적 가스, 필름, 분사, 제어기 모델은 용량을 거부합니다. 완전한 점화/DCT/제어기 결합은 이제 앞선 한계에 맞추려고 엔진/제어 상태를 빼지 않고 70 states에 들어갑니다. 이것은 sparse/Burst나 Unity 성능을 입증하지 않습니다.

이식 그룹 두 개가 v22 경로, 주기, 램프, 허용 오차, 소유권, 결함/리플레이 이력, 유계 형식 개수, 잘못된 참조/단위, 빠진 레코드, 위조된 v21 다운그레이드를 검증합니다. 진짜 v21 그래프 픽스처 SHA-256은
`706618f7d32a5ef4b8a18ca801d2c3ba0b293eac03b584d88d584e9290a38437`
이고, 지문 `7466a75b99fbfd78`와 동일 런타임 업그레이드 리플레이는 그대로입니다. 더 이른 픽스처와 물리 지문은 유지된 회귀 증거입니다.

통합 그룹 세 개와 실제 MCP 시나리오 두 개가 샘플링된 상태, 정수 요청, 조치 가능한 소유 채널 안내, 개정, 취소/실패 배치, 독립 기어 명령 분기를 검사합니다. 제어 트레인 경계 **421**개와 제어 점화 보고서/이식/MCP 경계 **83**개가 모두 정확히 일치합니다.

| 최종량 | 제어 트레인 (4.2 s) | 제어 점화 트레인 (0.8 s) |
|---|---:|---:|
| 요청 / 확인 기어 | 1 / 1 | 3 / 3 |
| 변속 단계 / 결함 | Driving / None | Driving / None |
| 엔진 속도 | 197.0169047878 rad/s | 51.7225290420 rad/s |
| 차량 로터 속도 | 12.6455009492 rad/s | 7.6456066581 rad/s |
| 보고 상태 | 64 | 70 |
| 최대 샘플 에너지 잔차 | `1.18562e-8 J` | `1.19940e-9 J` |
| 최대 보고 기어 위상 오차 | `7.16227e-14 rad` | `7.10543e-15 rad` |
| 지문 | `72122eae163df98e` | `1d2b1a0c1eabf259` |
| 최종 해시 | `ef2843acbb273e6d` | `b50dea693d6af82a` |

마지막 부하 다운시프트와 이어지는 무부하 사전 선택은 4.2 s의 물리적 확인을 통해 관측됩니다. 4.0 s에는 실제 셀렉터/구동 슬립이 이전 확인을 일시적으로 교란했으므로, 실제 기어는 완료를 가정하지 않고 영을 올바르게 보고했습니다. 점화 결합은 **37.2949777641 mg**를 태우고 **1640.9790216183 J**를 방출합니다.

소스 SHA-256은
`f15629d3fc8d8915f5884f77603458053c83e7835cf34d434fa607d85442bc87`
(제어)와
`c3a6d491fd614d526a99831d7dfdc4285bca3c10a57ac811959023cfb9e40d5b`
(제어 점화)입니다. 모든 매개변수는 `unverified`로 남습니다. 이 제어기는 의도적으로 토크 차단 인계를 사용합니다. 완전한 ECU 토크 블렌딩, 센서/액추에이터, 도그/볼크 링 기구, 포괄적 결함, AT, 측정된 목표 파워트레인, 실제 Unity는 열려 있습니다. [DCT_CONTROL.ko.md](DCT_CONTROL.ko.md)를 참고하세요.

## 2026-10-01: 7단 전진/후진 듀얼 클러치 동력 경로

필수 직렬 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **308/308**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **239/239**, 실제 MCP 그룹 **29/29**, Zig **16/16**, C# ABI 검사 **6/6**입니다. Release 빌드는 경고/오류가 0입니다. 과거 기준선 값 **176**개가 모두 정확히 일치합니다. C/C++/Lua 감사는 비어 있습니다. 실제 Unity와 새로운 Linux/macOS 수용은 미검증으로 남습니다.

증거 파일:

- `artifacts/reports/dct-final-2026-10-01.log` — 전체 직렬 검증.
- `artifacts/reports/dct-evidence-2026-10-01.json` — 범위, 다이제스트, 그래프/리플레이, 최종량과 측정된 정밀화.
- `artifacts/reports/dct-schema-audit-2026-10-01.json` — 실험실 **26**개가 모두 기존 jsonschema 4.25.1 구조 계약을 통과합니다.
- `artifacts/reports/dual-clutch-transmission.json`과 `artifacts/reports/fired-dual-clutch.json` — 완전한 실험 보고서.

물리 그룹 여섯 개가 내부 로터 열네 개, 영구 기어 열두 개, 마찰 클러치 열 개를 가진 일반 그래프, 호출자 소유의 안정 바인딩, 전진 일곱 개와 부호 있는 후진 경로, 최종 구동 분기 세 개, 불변 매개변수를 검증합니다. 독립 반사 관성/일정 토크 기준이 비활성 경로 사전 선택이 있을 때와 없을 때 선택된 모든 경로를 다룹니다. 독립 2좌표 포획 투영이 동기화 충격량, 최종 속도, 열을 검사합니다. 완전한 분기, 취소, 늦은 롤백, 용량/단위/ID/선택 계약, 성공적인 스텝/리드백의 관리형 할당 영이 통과합니다.

전체 토크 시나리오는 이전 클러치 해제 직후 6단에서 7단으로의 인계 실패를 드러냈습니다. 상관된 기어 반사 잠금이 스칼라 투영 예산을 소진했습니다. 정규화되고 사전 할당된 선형 Schur 폴백이 이제 그 예산이 소진된 뒤 독립 잠금을 풀며, 같은 정적 한계, 유계 활성 집합 해제, 잔차와 수동 열 검사를 사용합니다. 특이/비선형 경우는 기존 한계를 유지합니다. 직접적인 6단/7단 독립 가속과 이전에 실패하던 인계는 회귀 증거입니다. 더 오래된 물리와 진짜 자산 궤적은 계속 검증됩니다. 반복 한계를 늘리거나 실패한 잔차를 수용하지 않았습니다.

통합 그룹 세 개가 어셈블리/JSON 지문 동일성, 출발, 사전 선택, 모든 전진 상/하단 인계, 열 경로, 구조화된 진단, 개정/취소, 독립 셀렉터 분기를 검증합니다. 두 실험실 모두 이식 자산과 실제 MCP 자식 서버를 통해 리플레이합니다. 토크 실험실 경계 **281**개와 점화 실험실 보고서/이식/MCP 경계 **83**개가 모두 정확히 일치합니다.

토크 시나리오는 인계 뒤 선언된 각 유효 비에 도달합니다.

| 전진 기어 | 검증된 엔진/차량 속도 비 |
|---|---:|
| 1 | 15.58 |
| 2 | 9.43 |
| 3 | 6.765 |
| 4 | 5.166 |
| 5 | 3.774 |
| 6 | 3.182 |
| 7 | 2.664 |

이것은 선언된 연구용 감속비이지 OEM 측정이 아닙니다. 후진 부호와 사전 선택된 반사 관성은 독립적인 일정 부하 증거가 있습니다. 도로 시나리오는 주행 중 차량의 후진 체결을 주장하지 않습니다.

| 최종량 | 토크 DCT (2.8 s) | 점화 DCT (0.8 s) |
|---|---:|---:|
| 엔진 속도 | 161.3549080416 rad/s | 53.8218438613 rad/s |
| 차량 로터 속도 | 10.3565409526 rad/s | 7.9559266609 rad/s |
| 클러치/동기화 열 합 | 870.3601867183 J | 224.4917038405 J |
| 열 노드 | 300.8703601867 K | 351.7212768995 K |
| 최대 샘플 에너지 잔차 | `5.22732e-9 J` | `1.23919e-9 J` |
| 보고 상태 수 | 55 | 61 |
| 모델 지문 | `7466a75b99fbfd78` | `b7216a2ed8c88dc3` |
| 최종 해시 | `c8932376afe516c6` | `35b434aca827c3a6` |

점화 예제는 **39.1255750233 mg**를 태우고 **1721.5253010267 J**를 방출합니다. 완전한 7단 전진/후진 그래프가 현재의 유계 상태 예산 안에서 1-to-2-to-3 예약 인계를 구동합니다. 12.5-microsecond 기준 대비, 엔진/차량 속도, 소스 일, 선택된 클러치 열에 대한 스케일된 최종 차이의 최댓값은 50 microseconds에서 **4.9008455434e-6**, 25 microseconds에서 **4.3731765238e-6**입니다. 오차는 완만하게 감소합니다. 이것만으로 균일한 하이브리드 이벤트 차수나 완전한 점근 수렴이 입증되지는 않습니다. 독립 기어/클러치 기준과 보존은 별도 증거로 남습니다.

소스 SHA-256은
`f5db9f0a9f3a0585eff261d71285e4a390c099ec1a3bec27d1b9194beb311294`
(토크)와
`0dfc3ed92930b649c8312043625789a4a4394811fed9e0c88a615a18a6b07473`
(점화)입니다. 기존 컴포넌트 종류, 단위, 자산 형식, 이전 판독기는 유지됩니다. 모든 매개변수는 `unverified`로 남습니다. 이 연구용 트레인 배치는 교정된 DQ200이 아닙니다. 마찰 셀렉터는 도그/볼크 링 구동을 완료하지 않으며, 규정된 스케줄은 완전한 TCU/ECU 토크 협조를 구현하지 않습니다. 완전한 AT, 측정된 손실/구동, 전체 목표 파워트레인, 실제 Unity는 열려 있습니다. [DUAL_CLUTCH_TRANSMISSION.ko.md](DUAL_CLUTCH_TRANSMISSION.ko.md)를 참고하세요.

## 2026-10-01: 유계 폐쇄 리플레이와 물리 틱 차단 보상

직렬 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **299/299**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **233/233**, 실제 MCP 그룹 **27/27**, Zig **16/16**, C# ABI 검사 **6/6**입니다. Release 빌드는 경고/오류가 0입니다. 과거 수치 값 **176**개가 모두 정확히 일치합니다. C/C++/Lua 소스 감사는 비어 있습니다. 실제 Unity와 새로운 Linux/macOS CI는 미검증입니다.

증거 파일:

- `artifacts/reports/closure-final-2026-10-01.log` — 전체 직렬 검증.
- `artifacts/reports/closure-evidence-2026-10-01.json` — 기계가 읽을 수 있는 범위, 소스/로그 다이제스트, 리플레이 지문, 추적과 호라이즌 증거.
- `artifacts/reports/closure-schema-audit-2026-10-01.json` — 실험실 문서 **24**개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 호라이즌 경우 **6**개는 거부됩니다.
- `artifacts/reports/closure-compensated-cylinder.json` — 점화 실험.

Core 그룹 다섯 개가 정확한 독립 수동 영전압 리플레이, 바뀌지 않은 커밋 값/해시/시각, 개선된 실제 공급, 차단 기억, 호라이즌 정밀화, 정렬/예산/불변성, 읽기와 배치 취소, 늦은 실패, 독립 분기, 예측과 활성 예측 스텝의 관리형 할당 영, 완전한 추측 클러치 이력을 검증합니다. 모든 후보는 따로 사전 할당된 상태와 보통의 플랜트 방정식을 사용합니다. 예측 연료는 실제 장부에 더해지지 않습니다. 비활성 예측은 이전 지문과 해시를 유지합니다. 취소나 잘못된 예측은 완전한 실제 배치를 거부합니다.

1 ms에서 격리된 벤치마크는 즉시 전압 제거 아래 추가 연료 약 **2.9894117019 mg**를 예측하고, 별도의 수동 폐쇄 리플레이는 선언된 `1e-15 kg` 비교 허용 오차까지 일치합니다. 유지 입력 예측은 실제 미래 이벤트나 측정된 장치 거동과 다릅니다.

유한 호라이즌 추적은 늦은 시트 반발을 유지합니다.

| 예측 호라이즌 | 8-mg 요청에 대한 실제 공급 연료 |
|---|---:|
| 8 ms | 8.2537740284 mg |
| 12 ms | 8.0606880453 mg |
| 20 ms | 8.0101785078 mg |
| 30 ms | 8.0101785078 mg |

앞선 켜짐/꺼짐 피드백은 **9.8939438959 mg**를 공급합니다. 20-ms 예측과 물리 틱 차단에서 상대 오차는 **23.6743%**에서 **0.12723%**로 떨어지며, 이 합성 벤치마크에서 약 **186 times** 더 작습니다. 20/30-ms 결정은 일치하고, 8 ms는 의미 있는 꼬리를 자릅니다. 이것은 유계 모델 기반 추적 증거이지 교정된 인젝터 정확도가 아닙니다. 전기/접촉 시간 간격과 제어기/호라이즌 정밀화는 별도 수용 통제로 남습니다.

이식 그룹 두 개가 v21 호라이즌/차단 리플레이, 정확한 재인코딩, 잘못된 드라이버 호라이즌, 위조된 v20 다운그레이드 거부를 검증합니다. 진짜 v20 픽스처 SHA-256
`4d87e996d92a50508cfcffac610551b84220f2b3055f5b104c8ec7ec64ca9a2e`
은 지문 `3fa813ff44b95a79`와 동일 런타임 업그레이드 리플레이를 유지합니다. 더 오래된 픽스처와 이상/켜짐-꺼짐 모델 궤적은 회귀 증거로 남습니다.

통합 그룹 세 개와 실제 MCP 자식 서버가 모델 호라이즌, 예측 관측량, 소유 전압, 조치 가능한 오류, 개정, 취소, 독립 분기, 완전한 소스/상/에너지 장부를 검증합니다. 점화 보고서/이식/MCP 경계 **65**개가 모두 일치합니다. 0.6-s 경계에서:

| 양 | 값 |
|---|---:|
| 공급되고 증발한 액체 | 28.0021908833 mg |
| 레일 압력 | 725.327490978 kPa |
| 남은 액체 필름 | 0 mg |
| 연소된 증기 | 27.9775490263 mg |
| 반응열 | 1231.0121571575 J |
| 최근 요청 / 공급된 사이클 도즈 | 12 mg / 12.0346025230 mg |
| 마지막으로 선택된 폐쇄 예측 | 2.7431038678 mg |
| 예측 길이 | 2000 physical ticks |
| 차단 래치 / 대기 중인 차단 틱 | 1 / 0 |
| 최대 샘플 절대 에너지 잔차 | `1.51078e-8 J` |
| 최대 샘플 절대 질량 잔차 | `4.06576e-18 kg` |
| 최대 샘플 절대 연료 잔차 | `8.97855e-20 kg` |

지문은 `ddefea6d870e7e75`, 최종 해시는 `b8edcd36b58805b6`, 모델 소스 SHA-256은 `106bde4e86ccb10cd214d1372cff300c09f277c88ee8811d2d9a144d72ca8326`입니다. 실시간 다음 사이클 명령은 4 mg로 남습니다. 예측과 측정된 공급은 그 명령과 따로 보고됩니다.

예측은 다른 액추에이터 명령을 유지하고, 미래의 외부 입력 이벤트를 무시하며, 유한한 정수 호라이즌을 존중하고, 단조인 국소 차단 괄호를 요구합니다. 그 가정과 미검증 물리 매개변수가 이 증거를 제한합니다. 완전한 ECU/TCU, 레일 보충, 자기/전자/유체 정밀화, 실제 Unity, 교정된 파워트레인 수용은 열려 있습니다. [CLOSURE_PREDICTION.ko.md](CLOSURE_PREDICTION.ko.md)를 참고하세요.

## 2026-10-01: 전자기 니들과 샘플링 공급 피드백

필수 직렬 명령 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **289/289**, .NET 10의 Standard 어셈블리 검사 **226/226**, 실제 MCP 그룹 **26/26**, Zig **16/16**, C# ABI 검사 **6/6**입니다. Release 컴파일은 경고/오류가 0입니다. 과거 수치 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. 새로운 Linux/macOS CI나 실제 Unity Editor/Play/Player/IL2CPP 수용은 주장하지 않습니다.

증거 파일:

- `artifacts/reports/needle-final-2026-10-01.log` — 완전한 직렬 실행.
- `artifacts/reports/needle-evidence-2026-10-01.json` — 기계가 읽을 수 있는 범위, 소스/로그 다이제스트, 실험실 지문, 최종량과 정밀화.
- `artifacts/reports/needle-schema-audit-2026-10-01.json` — 실험실 **23**개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 자기/스톱/니들/드라이버 경우 **16**개는 거부됩니다.
- `artifacts/reports/needle-actuated-cylinder.json` — 완전한 실험/리플레이.

물리 그룹 아홉 개가 자기 이산 에너지 항등식, 부호 있는 공급 일과 비음 구리 열, 해석적 힘 야코비안, 정상 상태 해석적 RL 전류, 동시 자기/스프링 동역학, 보존적 행정 스톱 힌지, 할당량/윈도 밖의 실제 니들 공급, 소유 전압, 지연된 이탈과 폐쇄, 도즈 과잉, 완전한 트랜잭션, 불변/차원 계약을 검증합니다. 활성 스텝과 스냅샷은 **zero managed bytes**를 할당합니다. 추측 클러치 포획 테스트는 정확한 배칭과 이후 실패한 배치를 통해 자속, 소스/상, 평균 힘, 보상된 열/일, 샘플링/유지 제어 이력을 보존합니다.

독립 5상태 ODE가 니들 위치/속도, 자속, 구리 열, 전기 일을 적분합니다. **20,000/40,000** 스텝의 RK4 기준은 `1e-10` 스케일 허용 오차 안에서 일치합니다. 5 ms에 걸쳐 매끄러운 물리 정밀화는 다음과 같습니다.

| 틱 | 최대 스케일 오차 | 이전 오차 / 현재 오차 |
|---|---:|---:|
| 25 microseconds | `8.4976116406e-4` | — |
| 12.5 microseconds | `2.1110507406e-4` | 4.02530 |
| 6.25 microseconds | `5.2689855150e-5` | 4.00656 |
| 3.125 microseconds | `1.3167017353e-5` | 4.00165 |

이것은 2차의 매끄러운 전자기/기계 정밀화입니다. 접촉, 윈도/드라이버 전환, 기존의 명시적 벽 결합은 별도의 정확도 한계를 유지합니다. 정확한 리플레이가 균일한 차수나 교정된 제어를 증명하지는 않습니다.

격리된 8-mg 요청은 수동적인 전기/기계 폐쇄와 시트 반발 뒤 **9.8939438959 mg**를 공급하며, 초과분은 **1.8939438959 mg**입니다. 20 ms의 영 개방 뒤에 정착 전 추가 반발 공급 약 **0.0001200614 mg**가 이어집니다. 모델은 목표에서 질량을 자르거나 영전압 명령을 닫힌 밸브와 동일시하는 대신 그 흐름을 유지합니다. 이것은 연구 동역학이지 수용된 도즈 추적이나 측정된 인젝터 거동이 아닙니다.

이식 그룹 두 개가 완전한 v20 자기, 스톱, 니들, 드라이버 레코드, 동일 런타임의 모든 경계 리플레이, 정확한 재인코딩, 유계 형식 개수, 잘못된 단위/참조, 빠지거나 중복된 표, 위조된 v19 다운그레이드 거부를 검사합니다. 진짜 v19 픽스처 SHA-256은
`4ff5f6180006d53be5ffb6ef0663cc6de4af45f35f39dc4d52fd7e00e8cdd8c5`
이고, 지문 `4f74c6da6d89ab08`와 동일 런타임 업그레이드 리플레이는 그대로입니다. 레거시 이상 할당량 경로, 더 오래된 픽스처, 기존 물리 지문은 회귀 증거로 남습니다.

통합 그룹 세 개와 실제 MCP 자식 서버가 엄격한 차원/참조, 소유 전압 명령 안내, 개정, 취소, 독립 분기, 자기/소스/상/열 장부를 검증합니다. 보고서/이식/MCP 경계 **65**개가 모두 일치합니다. 0.6-s 점화 실험실은 다음으로 끝납니다.

| 양 | 값 |
|---|---:|
| 공급된 액체 | 40.3903592511 mg |
| 레일 압력 | 692.292375330 kPa |
| 증발한 연료 | 34.5106221450 mg |
| 남은 액체 필름 | 5.8797371061 mg |
| 연소된 증기 | 31.2333851260 mg |
| 반응열 | 1374.2689455424 J |
| 전기 공급 일 | 0.168028754073 J |
| 구리 열 | 0.167510468341 J |
| 자기 에너지 | `6.30199e-16 J` |
| 유지된 코일 명령 | 0 V |
| 실제 니들 양정 | 0.4842244877 micrometers |
| 실제 니들 속도 | -0.1290065607 m/s |
| 최근 래치된 요청 / 실제 공급 도즈 | 4 mg / 5.8930695115 mg |
| 최대 샘플 절대 에너지 잔차 | `1.57642e-8 J` |
| 최대 샘플 절대 질량 잔차 | `3.30682e-18 kg` |
| 최대 샘플 절대 연료 잔차 | `9.48677e-20 kg` |

최종 경계에는 아직 움직이며 거의 착좌한 니들과 불완전하게 증발한 필름이 있습니다. 따라서 새 실험은 이상 인젝터 실험실의 건조 필름 조건을 물려받지 않고, 유한한 잔여 재고와 완전한 연료 장부를 검사합니다. 수치 KPI를 통과해도 명령된 도즈가 정확하다는 뜻이 아닙니다. 모델 지문은 `3fa813ff44b95a79`, 최종 해시는 `de68045d420b9ffa`, 소스 SHA-256은 `d8c7472a3335a523821209cb183cf34687e454f326d9ac1946c618b7ca73050c`입니다.

모든 매개변수는 `unverified`로 남습니다. 선형 불포화 인덕턴스, 일정한 R, 압력 균형 니들, 탄성 스톱, 이상 전압 구동은 선언된 단순화입니다. 비선형 자기/열 맵, 스위칭/플라이백/배터리 구동, 축 방향 유체력, 분무/변위, 레일 펌프/보충, 완전한 ECU/TCU, 측정된 파워트레인은 열려 있습니다. 준비된 Unity 코일/스톱/제어기 보기와 니들 행정 스케일링은 실제 Editor/Play 검증이 필요합니다. [NEEDLE_ACTUATION.ko.md](NEEDLE_ACTUATION.ko.md)를 참고하세요.

## 2026-10-01: 유순한 액체 레일과 사이클 분사

필수 직렬 명령 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **275/275**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **215/215**, 실제 MCP 그룹 **25/25**, Zig 테스트 **16/16**, C# ABI 검사 **6/6**입니다. Release 빌드는 경고/오류가 0입니다. 과거 기준선 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. 이것은 새로운 Linux/macOS CI나 실제 Unity Editor/Play/Player/IL2CPP 수용을 입증하지 않습니다.

증거 파일:

- `artifacts/reports/liquid-injector-final-2026-10-01.log` — 완전한 직렬 실행.
- `artifacts/reports/liquid-injector-evidence-2026-10-01.json` — 기계가 읽을 수 있는 범위, 로그 다이제스트, 현재 실험실/소스 지문, 최종량과 독립 정밀화.
- `artifacts/reports/liquid-injector-schema-audit-2026-10-01.json` — 실험실 **22**개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 액체 인젝터 경우 **16**개는 거부됩니다.
- `artifacts/reports/liquid-injected-cylinder.json` — 실험과 완전한 리플레이.

물리 그룹 여덟 개가 해석적 압력 수두 감쇠, 유한 유순 소스 재고, 정확한 레일 일, 수동 노즐 열, 열량/화학/압력 장부, 할당량 래치, 역압 폐쇄, 할당량 재발행 없는 역전을 검사합니다. 고갈은 연료를 만들어 내지 않고 규정된 수신 압력에 도달합니다. 독립 분기, 거부/취소된 입력, 수용된 분사 뒤의 늦은 실패, 추측 클러치 포획은 모든 소스/필름/할당량/열 이력을 보존합니다. 워밍업된 활성 분사와 스냅샷은 **zero managed bytes**를 할당합니다. 명시적 물성, 소스 체적 실현 가능성, 단위, 필름/크랭크 소유권, 유계 상태 용량, 불변 컴파일이 실행됩니다.

독립적인 동시 8상태 ODE가 공급된 액체, 필름 질량, 벽 온도, 수신 가스 질량/내부 에너지, 압력/열 이력 세 개를 적분합니다. **20,000/40,000** 스텝의 독립 RK4 실행은 선언된 `1e-10` 스케일 허용 오차 안에서 일치합니다. 매끄러운 전진 윈도의 0.2 s에 걸쳐, 물리 20/10/5/2.5-ms 틱의 최대 스케일 오차는 다음과 같습니다.

| 틱 | 최대 스케일 오차 | 이전 오차 / 현재 오차 |
|---|---:|---:|
| 20 ms | `2.9306688569e-7` | — |
| 10 ms | `7.3266958993e-8` | 3.999987 |
| 5 ms | `1.8316757833e-8` | 3.999996 |
| 2.5 ms | `4.5791930144e-9` | 3.999997 |

이것은 선언된 단순화 아래에서 2차의 매끄러운 분사/증발 결합을 입증합니다. 고정 틱 윈도 이벤트, 고갈, 그 밖의 명시적 벽 소스는 별도의 정확도 한계를 유지합니다. 균일한 점화 파워트레인 차수는 주장하지 않습니다.

이식 그룹 두 개가 v19 소스/노즐/타이밍 레코드, 정확한 재인코딩, 모든 경계 리플레이, 유계 형식 개수, 잘못된 단위/소유권, 중복/누락 레코드, 위조된 v18 다운그레이드를 검증합니다. 진짜 v18 필름 픽스처는 SHA-256 `c0e59c6f6527b2b59ee1094cd6627c0829ecbd4ab0eb2e6ec06394ccfe15da97`, 지문 `cb103bce098f4e82`, 동일 런타임 업그레이드 리플레이를 유지합니다. 더 이른 픽스처와 필름 없는 물리는 회귀 증거로 남습니다. 검토는 이전 버전 표 크기를 유지하면서 잘못된 레코드 테스트의 현재 헤더 오프셋도 갱신합니다.

통합 그룹 세 개와 실제 MCP 자식 서버가 공유 유한 소스, 액체 퇴적, 증기 전용 반응, 소스/필름/벽 균형, 엄격한 문서, 세션 개정/취소/분기를 검사합니다. 보고서/이식/MCP 경계 **65**개가 모두 일치합니다. 0.6-s 실험실은 건조 필름과 **800 kPa**의 액체 **500 mg**로 시작해 다음으로 끝납니다.

| 양 | 값 |
|---|---:|
| 공급되고 증발한 액체 | 28 mg |
| 남은 소스 액체 | 472 mg |
| 레일 압력 | 725.333333333 kPa |
| 남은 필름 액체 | 0 mg |
| 방출된 레일 압력 일 | 0.028472888889 J |
| 내보내진 수신기 압력 일 | 0.003236038241 J |
| 노즐 열 | 0.025236850648 J |
| 벽에서 끌어온 필름 열 | 14 J |
| 필름 벽 온도 | 498.602523685 K |
| 연소된 증기 | 27.9759472237 mg |
| 반응열 | 1230.9416778442 J |
| 최대 샘플 절대 에너지 잔차 | `5.52370e-9 J` |
| 최대 샘플 절대 질량 잔차 | `1.08420e-18 kg` |
| 최대 샘플 절대 연료 잔차 | `7.45389e-20 kg` |

마지막으로 관측된 사이클은 **12-mg** 요청/공급을 유지하고, 실시간 명령은 미래 윈도를 위한 **4 mg**입니다. 도즈 수용, 공급, 반응은 서로 구별됩니다. 모델 지문은 `4f74c6da6d89ab08`, 최종 해시는 `ddf5b1c4b0678451`, 소스 SHA-256은 `85b9cba983e31258d9341943dab3c844a18c05c5320dda3d9d610a3935a14d09`입니다.

레일 압력 에너지는 내부에 저장된 에너지입니다. 노즐 열은 유한 벽으로 들어갑니다. 액체 체적을 무시할 수 있는 수신기는 숨은 가스 체적이나 크랭크 일을 인정하는 대신 변위 압력 일을 명시적으로 내보냅니다. 영압 컴플라이언스 기준과 일정한 물성은 선언된 연구 단순화입니다. 모든 매개변수는 `unverified`로 남습니다. 펌프/보충, 배압/물성 맵, 니들/전기/분무 동역학, 유한 액체 체적 결합, 점화/ECU, 완전한 변속기/제어, 교정된 차량 파워트레인은 열려 있습니다. Unity 레일/노즐 보기와 수명 주기 테스트는 준비되어 있지만 고정된 Editor가 필요합니다. [LIQUID_FUEL_INJECTION.ko.md](LIQUID_FUEL_INJECTION.ko.md)를 참고하세요.

## 2026-10-01: 유한 액체 연료 필름과 대칭 수송

필수 직렬 명령 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 통과합니다. 관리형 검사 **262/262**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **205/205**, 실제 MCP 그룹 **24/24**, Zig 테스트 **16/16**, C# ABI 검사 **6/6**입니다. 유지된 과거 기준선 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드는 경고/오류가 0입니다. 이것은 로컬 작업 트리 증거이며, 새로운 Linux/macOS CI나 실제 Unity Editor/Play/Player/IL2CPP 수용은 없습니다.

증거 파일:

- `artifacts/reports/fuel-film-final-2026-10-01.log` — 완전한 직렬 실행.
- `artifacts/reports/fuel-film-evidence-2026-10-01.json` — 기계가 읽을 수 있는 범위, 로그 다이제스트, 실험실 지문, 상 양과 정밀화 오차.
- `artifacts/reports/fuel-film-schema-audit-2026-10-01.json` — 실험실 문서 **21**개가 모두 jsonschema 4.25.1을 통과합니다. 잘못된 필름 경우 **12**개는 거부됩니다.
- `artifacts/reports/film-fired-cylinder.json` — 실험과 완전한 리플레이.

물리 그룹 열 개가 해석적 유한 욕 가열, 부호 있는 상 기준, 포화/건조, 제한된 열 가용성, 냉각, 영 전도도, 실제 증기 전용 반응, 독립 성분/화학/열 장부를 검증합니다. 완전한 분기, 취소되고 늦게 거부된 배치는 모든 이력을 보존합니다. 워밍업된 스텝과 스냅샷 읽기는 **zero managed bytes**를 할당합니다. 잘못된 포트/단위, 유효하지 않은 상 물성, 상태 용량 초과, 불변 컴파일이 실행됩니다.

검토는 두 번째 반 스텝을 필름/가스에서 가스/필름으로 고치고 공유 벽 필름 스윕을 뒤집었습니다. 이로써 필름 없는 모델의 기존 솔버 경로를 보존하면서 필름/가스/기계/가스/필름이 대칭이 됩니다. 20,000 스텝과 40,000 스텝의 독립 동시 RK4 기준은 선언된 `1e-10` 스케일 허용 오차 안에서 일치합니다. two-second 매끄러운 포화 필름 연구는 40/20/10/5 ms 물리 틱과, 액체/가스 질량, 벽 온도, 가스 내부 에너지, 수송된 성분에 걸친 최대 스케일 오차를 사용합니다.

| 결합 | 40 ms 오차 | 5 ms 오차 | 연속 절반 비 |
|---|---:|---:|---|
| 유한 벽을 공유하는 필름 두 개 | `3.43324e-8` | `5.36263e-10` | 4.0000, 4.0002, 4.0012 |
| 초킹 가스 포트로 나가는 필름 증기 | `3.17195e-5` | `4.89033e-7` | 4.0495, 4.0029, 4.0014 |
| 필름과 가스-벽 열교환 | `5.30200e-4` | `6.61364e-5` | 2.0024, 2.0012, 2.0006 |

공유 필름과 증기 수송 경우는 2차의 매끄러운 정밀화를 보입니다. 다른 벽 열 소스는 명시적 바깥 구간 온도와 1차 결합 한계를 유지합니다. 이 검사는 건조, 밸브/반응 이벤트, 완전한 점화 파워트레인에 걸친 균일한 2차를 입증하지 않습니다.

자산 그룹 두 개가 v18 상 양, 결정적 인코딩, 모든 경계 리플레이, 형식 있는 유계 레코드, 잘못된 단위/개수, 중복/누락 레코드, 위조된 v17 다운그레이드 거부를 검증합니다. 진짜 v17 계량 픽스처 SHA-256
`d51dc0968bc3d154b2c3b227f74b7210215d4ee00c5a47e8dd16dc1d71cd5da1`
은 지문 `099db1021c8df1fe`와 동일 런타임 업그레이드 리플레이를 유지합니다. 더 이른 픽스처와 필름 없는 모델 지문은 회귀 증거로 남습니다.

통합 그룹 세 개와 실제 MCP 자식 서버가 같은 유한 재고, 상 에너지, 증기 전용 반응, 엄격한 문서, 개정/분기/취소 거동을 검증합니다. JSON/보고서/이식/MCP 경계 **63**개가 모두 일치합니다. 0.6-second 실험실은 명시적 습윤 **40 mg**로 시작해 다음으로 끝납니다.

| 양 | 값 |
|---|---:|
| 남은 액체 | 0 mg |
| 증발한 연료 | 40 mg |
| 유한 벽에서 끌어온 열 | 20 J |
| 필름 벽 온도 | 498 K |
| 연소된 증기 | 31.1117599551 mg |
| 반응열 | 1368.9174380261 J |
| 최종 에너지 잔차 | `-1.58434e-9 J` |
| 최대 샘플 절대 에너지 잔차 | `2.15960e-9 J` |
| 최대 샘플 절대 질량 잔차 | `1.49078e-18 kg` |
| 최대 샘플 절대 연료 잔차 | `2.09641e-19 kg` |

모델 지문은 `cb103bce098f4e82`, 최종 해시는 `495582b10f40832c`입니다. 소스 SHA-256은 `8c933a5889d3b8f22f37738e307989d2c0fa5c7dfe9018ffe50a21f19e2aa416`입니다. 모든 매개변수는 `unverified`로 남습니다. 초기 습윤은 액체 분사가 아닙니다. 압력 의존 상 물성, 보충, 점화/ECU, 완전한 변속기/제어, 측정된 파워트레인은 열려 있습니다. 준비된 Unity 필름 표식과 수명 주기 테스트에는 고정된 Editor가 필요합니다. [FUEL_FILM.ko.md](FUEL_FILM.ko.md)를 참고하세요.

## 2026-09-30: 유한 연료 레일과 사이클 도즈 계량

게시된 `dc7ec2d` 가스 어큐뮬레이터 체크포인트는 [Windows/Linux/macOS CI](https://github.com/Water-Run/Power/actions/runs/36710249585)를 통과합니다. 그 증거는 앞선 소스를 다루며, 새 인젝터나 실제 Unity를 다루지 않습니다.

필수 직렬 명령 `dotnet run --file tools/Build.cs -- verify`가 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 로컬로 통과합니다. 관리형 검사 **247/247**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **193/193**, 실제 MCP 그룹 **23/23**, Zig **16/16**, C# ABI 검사 **6/6**입니다. 과거 수치 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드는 경고/오류가 0입니다. 로그: `artifacts/reports/fuel-injector-final-2026-09-30.log`.

물리 그룹 여덟 개가 순방향/랩 타이밍, 유한 레일과 정확한 할당량, 래치된 요청, 역압 폐쇄와 고갈, 할당량 재발행 없는 역전, 매끄러운 정밀화를 갖춘 독립 두 용기 질량/엔탈피 ODE, 해석적 계량 예혼합 연소, 완전한 트랜잭션, 차원/호환성/용량, 불변 기하를 검증합니다. 워밍업된 스텝과 스냅샷은 **zero managed bytes**를 할당합니다. 늦은 토크/체적 실패, 취소, 입력 거부, 정확한 배칭, 분기는 모든 공급/서수 이력을 보존합니다. 타이밍 불연속은 고정 틱 정밀화 요건을 유지합니다. 연속 전환 시각 주장은 하지 않습니다.

이식 그룹 두 개가 v17 노즐/타이밍, 유계 형식 레코드, 잘못된 단위, 누락/중복 레코드, 위조된 다운그레이드 거부를 검증합니다. 진짜 v16 가스 어큐뮬레이터 픽스처는 SHA-256 `72f0ee5b3180b763de091674565b2b8f2cbd61f80a3e4ab46e9694ad153a79c7`, 지문 `739f2baba8c669a0`, 모든 경계의 동일 런타임 업그레이드 리플레이를 유지합니다. 이전 픽스처와 물리 지문은 바뀌지 않습니다. 통합 그룹 세 개가 실제 레일 고갈, 공급/반응/경계 연료, 엄격한 계약, 세션을 검증합니다.

실험실 문서 **20**개가 모두 구조 스키마 검증을 통과합니다. 잘못된 인젝터 경우 **12**개는 jsonschema 4.25.1이 거부합니다. 사이클 값, 유한 호환 포트, 도즈 최댓값, 크랭크 소유권은 추가 컴파일러 검사로 남습니다. 보고서: `artifacts/reports/fuel-injector-schema-audit.json`. 기존 스키마 감사도 문서 20개를 모두 통과합니다. 잘못된 저장조 수신기는 이제 저장조 분율 검증보다 먼저 연결 진단을 반환합니다. 서로 다른 R/gamma/LHV/stoichiometry는 거부되므로, 내부 전달이 화학 재고를 만들어 낼 수 없습니다.

`metered-fired-cylinder`는 예혼합 연료 흡기를 순수 공기와 유한 기체 레일로 바꿉니다. 요청 도즈는 8/12/4 mg이며, 다음 전진 윈도에서 래치됩니다. 0.6 s에서 최근 관측 사이클은 여전히 12 mg를 유지하고, 실시간 명령은 미래 윈도를 위한 4 mg입니다. 실행과 도즈 수용은 실제 공급과 구별됩니다. 보고서/이식/MCP 경계 **65**개가 모두 정확히 일치합니다.

| 최종량 | 값 |
|---|---:|
| 공급된 연료 | 28 mg |
| 연소된 연료 | 27.9299615615 mg |
| 방출된 반응열 | 1228.918308706072 J |
| 남은 챔버 연료 | 0.0055539661 mg |
| 순 경계 연료 | -0.0644844724 mg |

연소된 연료, 남은 연료, 경계에서 잃은 연료가 공급된 연료를 설명합니다. 내부 레일 전달은 외부 연료 에너지 입력이나 무제한 소스를 더하지 않습니다. 레일 열 엔탈피와 화학 에너지는 같은 제한된 성분 유속을 사용합니다.

| 실험 전체에 걸친 최대 절대 오차 | 값 | 단언된 한계 |
|---|---:|---:|
| 레일 고갈 대 공급 | 3.67e-18 kg | 1e-16 kg |
| 공급 대 반응/잔여/경계 연료 | 6.78e-21 kg | 1e-14 kg |
| 전체 모델 에너지 | 1.52e-9 J | 1e-6 J |
| 총 질량 | 4.07e-18 kg | 1e-14 kg |
| 연료 성분 | 3.67e-18 kg | 1e-14 kg |
| 신선 공기 성분 | 1.20e-18 kg | 1e-14 kg |

지문 `099db1021c8df1fe`, 최종 Windows/runtime 해시 `329e1109392b37f3`. 보고서: `artifacts/reports/metered-fired-cylinder.json`과 `fuel-injector-evidence-summary.json`.

각각 0.6-s 궤적 두 개(수용된 틱 24,000), 전체 리플레이, 경계 65개를 포함하는 직렬 CLI 실행 세 번은 **0.502 / 0.364 / 0.370 s**, 중앙값 **0.370 s**이며, 보통의 데스크톱 부하입니다. 추적은 정확히 일치합니다. 할당 영의 워밍업 스텝은 두 어셈블리에 대해 따로 검사됩니다. 이것은 관측된 로컬 비용이지, 가속이나 이식 가능한 처리량 보장이 아닙니다.

Agent 0.20.0과 실제 MCP는 kg 도즈 탐색, 완전한 내보내기/리플레이, 잘못된 할당량 거부, 독립적인 제어기/연료 분기를 검증합니다. Unity 인젝터/레일/타이밍 보기와 Edit/Play 테스트는 C# 9 소스로 준비되어 있습니다. 이 증분의 실제 Unity Editor/Play/Mono/IL2CPP/Player와 새로운 3개 플랫폼 증거는 별도로 남습니다. 이것은 공통의 일정한 기체 물성을 쓰는 이상 기체 계량입니다. 액체 분무/증발, 니들/레일/탱크 하드웨어, 교정된 가솔린 분사, 점화/ECU, 완전한 파워트레인은 미완료로 남습니다. 매개변수는 미검증입니다.

## 2026-09-30: 가스 피스톤과 유한 에너지 어큐뮬레이터

소유자 요청으로 개발이 재개되었습니다. 이전 `cebc978` 스풀 체크포인트는 [Windows, Linux, macOS CI](https://github.com/Water-Run/Power/actions/runs/36695753045)를 통과했습니다. 각 매트릭스 작업이 필수 직렬 검증을 마쳤습니다. 내려받은 로그: `artifacts/reports/spool-three-platform-2026-09-30.log`. 그 증거는 게시된 스풀 소스를 다루며, 새 가스 피스톤 증분이나 실제 Unity를 다루지 않습니다.

새 필수 직렬 명령이 로컬 Windows x64에서 통과합니다. `dotnet run --file tools/Build.cs -- verify`. 결과: 관리형 검사 **234/234**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **183/183**, 실제 MCP 그룹 **22/22**, Zig **16/16**, C# ABI 검사 **6/6**입니다. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드는 경고/오류가 0입니다. 로그: `artifacts/reports/gas-accumulator-final-2026-09-30.log`.

물리 그룹 여덟 개가 해석적 단열 일과 그 야코비안, 작은 행정, 부호 있는/대향 챔버, 독립 질량/에너지 RK4와 매끄러운 2차 정밀화, 공통 가스/유체 운동, 1차 벽 결합 정밀화를 갖춘 별도의 유한 벽 RK4 기준, 가변 체적 가스 유입과 저장조 엔탈피, 완전한 트랜잭션, 기하/단위, 할당 없는 스텝을 다룹니다. 유입 장부는 반복된 질량 갱신 뒤 누적 부동소수점 잔차 약 `1.14e-17 kg`를 측정했습니다. `1e-16 kg` 한계는 그 누적을 반영합니다. 포트를 닫으면 수용된 질량이 정확히 보존됩니다. 통과를 강제하는 질량이나 에너지 보정은 없습니다.

이식 그룹 두 개가 완전한 v16 기하, 부호 있는 방향, 유계 형식 개수, 잘못된 단위, 누락/중복 레코드, 다운그레이드 거부를 유지합니다. 진짜 v15 스풀 픽스처는 게시된 체크포인트 패키지와 바이트 단위로 일치합니다. SHA-256 `67b976a27ca0bd7343ca6b024c5bc736e14f48326945da841785ade43b61f14b`, 지문 `28aa0965d248e280`. 모든 원래/업그레이드 이벤트 경계는 실행 중인 런타임 안에서 일치합니다. 더 이른 픽스처와 물리 지문은 그대로입니다.

실험실 문서 **19**개가 모두 스키마 검증을 통과합니다. 잘못된 가스 피스톤 문서 **12**개는 jsonschema 4.25.1이 따로 거부합니다. 양의 공칭 체적과 고유한 기하 소유권은 추가 컴파일러 검사로 남습니다. 보고서는 `artifacts/reports` 아래에 있으며 `gas-piston-schema-audit.json`을 포함합니다. 기존 피스톤, 스풀, 배터리/듀티, 압력 제어기 감사도 문서 19개를 모두 통과합니다.

six-second `gas-accumulator-pump` 모델은 전기 펌프, 기계식 스풀 바이패스, 압력 클러치에 50-ml 가스 챔버와 50-g 분리기를 더합니다. 가스는 절대 200 kPa/300 K에서 시작하고, 선언된 100-kPa 기준과 0.1-mm 유순 착좌 침투가 있습니다. 3-4-s 펄스 동안 모터 전압은 6 V이고 충전/배출 경로는 둘 다 명시적으로 열려 있습니다. 가스 내부 에너지는 **0.6196209894 J** 떨어집니다. 기준 압력 일은 **-0.2094578629 J**입니다. 분리기 운동/스톱 에너지와 감쇠 뒤, 액체로의 순 전달은 **0.4092090634 J**이고 반환된 스윕 체적은 **2.094578629 ml**입니다. 충전이 재개되고 클러치는 최종 경계에서 슬립 영으로 잠깁니다. 이것은 합성 결과이지 OEM 교정이 아닙니다.

| 모든 306 경계에 걸친 최대 절대 오차 | 값 | 단언된 한계 |
|---|---:|---:|
| 별도의 펌프/유체/운동/가스/기준/열 계정 | 6.09e-13 J | 1e-8 J |
| 전체 모델 에너지 | 1.83e-8 J | 1e-6 J |
| 액체 기준 체적 계정 | 5.19e-19 m3 | 1e-16 m3 |
| 정규화된 폐쇄 가스 단열 불변량 | 6.83e-13 J | 1e-8 J |

JSON/이식/MCP 경계 **306**개 모두가 동일한 해시와 값을 갖습니다. 지문 `739f2baba8c669a0`, 최종 Windows/runtime 해시 `074917dc8e343131`. 보고서: `artifacts/reports/gas-accumulator-pump.json`과 `gas-accumulator-evidence-summary.json`. 가스/유체 계정은 기준 일과 초기 스톱 퍼텐셜을 명시적으로 뺍니다. 절대 가스 내부 에너지만을 전달된 유체 에너지로 이름 붙이지 않습니다.

### 측정된 밀폐 챔버 최적화

가스 수송이나 열 링크가 없는, 닫히고 혼합되지 않은 새 가스 피스톤 모델은 상태 검증을 유지하고 영 변화율 적분을 건너뜁니다. 단계마다 직렬 전체 CLI 실행 세 번은 six-second 궤적 두 개(수용된 틱 600,000)와 경계 306개를 모두 포함합니다. 기준 시간은 **2.727 / 2.603 / 2.496 s**, 최적화 시간은 **2.382 / 2.362 / 2.357 s**였습니다. 이 데스크톱에서 중앙값 비용이 약 **9.3%** 감소합니다. 전후 추적 세 개 모두 모든 관측량과 상태 해시가 정확히 일치합니다. 정상 Step/ReadSnapshot 할당은 **zero managed bytes**로 남습니다. 이것은 로컬 측정이지 이식 가능한 처리량 보장이 아닙니다. 포트, 벽 링크, 성분 수송은 보통의 적분 경로와 독립 테스트를 유지합니다.

Agent 0.19.0/MCP는 열역학 탐색, 완전한 내보내기/리플레이, 개정, 독립 가스/유체 분기를 검증합니다. Studio 보기와 Edit/Play 테스트는 C# 9 소스로 준비되어 있습니다. 이 새 증분의 실제 Unity Editor/Play/Mono/IL2CPP/Player와 새로운 3개 플랫폼 검증은 별도로 남습니다. 완전한 엔진, 변속기, ECU/TCU, 교정된 차량 샘플, 수용된 데스크톱 응용 프로그램은 미완료로 남습니다. 모든 샘플 경계, 라이선스, 출처는 보존됩니다.

## 2026-09-30: 기계식 스풀 조절기 체크포인트

필수 직렬 명령이 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 통과합니다. `dotnet run --file tools/Build.cs -- verify`. 결과는 관리형 검사 **221/221**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **173/173**, 실제 MCP 자식 서버 그룹 **21/21**, Zig **16/16**, C# ABI 검사 **6/6**입니다. 과거 수치 값 **176**개가 모두 정확히 일치합니다. Release 컴파일은 경고/오류가 0입니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. 로그: `artifacts/reports/spool-final-2026-09-30.log`.

[스풀 계약](HYDRAULIC_SPOOL.ko.md)은 축 방향 제트력을 명시적으로 무시하는 압력 균형 계량 랜드를 더합니다. 실제 피스톤 위치와 두 유체 포트 압력이 해석적 도함수와 함께 공유 Newton 풀이에 참여합니다. 물리 그룹 일곱 개가 부호 있는 행정, 수동 양방향 흐름과 도함수, 독립 정상 압력, 매끄러운 2차 정밀화를 갖춘 별도의 3상태 RK4 과도, 개방을 거치며 감소하는 오차, 유한 포트 균등화, 트랜잭션, 불변 기하를 검증합니다. 워밍업된 Step/ReadSnapshot 할당은 두 Core 대상 모두에 대해 영으로 남습니다. 늦은 실패, 취소, 독립 분기는 모든 압력/운동/열 상태를 유지합니다. 균일한 비매끄러운 차수는 주장하지 않습니다.

이식 그룹 두 개가 완전한 v15 기하와 위조된 잘못된 개수/형식/단위, 누락/중복 레코드, 다운그레이드 거부를 다룹니다. 진짜 v14 피스톤 픽스처 SHA-256은 `72e0605d00972a58e2f5358aa8cbd44417e81cf1c452a20ab9661eac0919bae0`입니다. 그 지문, 물리 기준, 정확한 동일 런타임 업그레이드 리플레이는 모든 이벤트 경계를 유지합니다. 이전 픽스처는 그대로입니다. 통합 그룹 세 개가 엄격한 문서, 세션 개정/취소/분기, 별도의 유체/운동 장부를 검증합니다. 잘못된 계량 위치 단위는 생성자 범위 오류로 잡히지 않고 단위 진단을 유지합니다.

실험실 문서 **18**개가 모두 구조 스키마 검증을 통과합니다. 잘못된 스풀 경우 **12**개는 jsonschema 4.25.1이 독립적으로 거부합니다. 보고서: `artifacts/reports/spool-schema-audit.json`. 영이 아닌 부호 있는 행정, 피스톤 행정 안의 랜드 위치, 형식 있는 소유권은 추가 컴파일러 검사로 남습니다.

`spool-regulated-pump` 실험은 **20,000 ns** 틱으로 **3 s**를 실행하고, 일치하는 JSON/이식/MCP 경계는 **156**개입니다. 움직이는 압력 액추에이터, 복귀 스프링/감쇠, 바이패스가 샘플링 밸브 제어기 없이 라인을 조절합니다. 2 N*m 구동/제동은 명시적 연구 부하입니다. 물려받은 two-second 고압 포획 기준은 더 낮은 조절 압력에서 실패했습니다. 실험은 이제 영 슬립과 잠금 모드 단언을 유지하면서 실제 포획을 관찰할 만큼 길게 실행됩니다. 통과를 위해 압력, 에너지, 슬립 상태를 보정하지 않습니다.

| 최종량 | 값 |
|---|---:|
| 라인 압력 | 233956.17402528782 Pa |
| 스풀 변위 | 0.00016975695474013045 m |
| 계량 개방 | 0.08487847737006522 |
| 스풀 제한 열 | 2.917614235503143 J |
| 복귀 감쇠 열 | 0.0006249365922203377 J |
| 펌프 유압 일 | 3.3299555096992406 J |
| 클러치 열 | 260.2402810714738 J |
| 최종 클러치 모드/슬립 | Locked / 0 rad/s |

모든 경계에 걸쳐, 별도의 유압/운동/스프링/패드/열 균형의 최대 오차는 **9.77e-15 J**(단언된 한계 1e-8 J), 전역 에너지는 **1.99e-8 J**(한계 1e-6 J), 기준 체적 재고는 **1.35e-20 m3**(한계 1e-16 m3)입니다. 지문 `28aa0965d248e280`, 최종 Windows/runtime 해시 `180744d025212ef7`. 보고서: `artifacts/reports/spool-regulated-pump.json`과 `artifacts/reports/spool-evidence-summary.json`.

각각 완전한 궤적 두 개(수용된 틱 300,000), 모든 리플레이 검사, 출력 경계 156개를 포함하는 직렬 CLI 실행 세 번은 **1.183 / 1.230 / 1.153 s**, 중앙값 **1.183 s**이며, 보통의 데스크톱 부하입니다. 이것은 관측된 체크포인트 비용이지, 교차 플랫폼 처리량 보장이나 가속 증거가 아닙니다. 행렬, 랜드 기울기, 롤백 버퍼는 유계이고 시뮬레이션 소유입니다. 정상 스텝/리드백은 할당이 없습니다.

Agent 0.18.0은 기계적으로 조절되는 유압, 기하 단위, 제트력 생략을 알립니다. 실제 MCP 검사는 완전한 내보내기/리플레이와, 시도된 개방 출력 쓰기의 거부를 다룹니다. Unity 밸브/액추에이터 보기와 Edit/Play 테스트는 C# 9 소스로 준비되어 있습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. 실제 Editor/Play/Mono/IL2CPP/Player와 새로운 Linux/macOS 검증은 대기 중입니다. 소유자는 오늘의 개발을 이 수치 체크포인트에서 끝냅니다. 완전한 Power!와 교정은 주장하지 않습니다. 소스/패키지 전달은 라이선스와 샘플 경계를 보존합니다.

## 2026-09-30: 동적 피스톤과 접촉 구동 클러치

필수 직렬 명령이 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 통과했습니다.

```sh
dotnet run --file tools/Build.cs -- verify
```

- 관리형 검사 **209/209**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **164/164**, 실제 자식 서버 MCP 그룹 **20/20**.
- Zig **16/16**과 C# ABI 검사 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드: 경고/오류 0.
- 로그: `artifacts/reports/piston-final-2026-09-30.log`.
- 실험실 **17**개가 모두 JSON Schema 검증을 통과합니다. 별도의 감사가 잘못된 피스톤, 배터리/듀티, 전압 제어 경우를 각각 **12**개씩 jsonschema 4.25.1로 거부합니다. 보고서는 `artifacts/reports` 아래의 `piston-schema-audit.json`, `battery-schema-audit.json`, `pressure-controller-schema-audit.json`입니다.

[유압 피스톤](HYDRAULIC_PISTON.ko.md)은 명시적 질량, 변위, 챔버 스윕 체적, 스프링/감쇠, 패드 간극, 유순한 행정 끝을 더합니다. 접촉 클러치는 패드 힘에서 용량을 유도합니다. 물리 검사 그룹 여덟 개가 힌지 일과 해석적 도함수, 별도의 압축 감쇠 이력/해석적 감쇠, 매끄러운 2차 정밀화를 갖춘 결합 스프링/유체 진동, 유한/후면 저장조 일과 체적, 구간별 RK4 접촉 정밀화, 자유 충전/포획/해제, 형식 있는 계약, 전체 트랜잭션을 다룹니다. 접촉 이벤트에 걸친 균일한 차수는 주장하지 않습니다. 늦은 수치 실패, 취소, 분기, 정확한 배칭은 전체 상태를 보존합니다. 워밍업된 코어 스텝과 스냅샷 읽기는 **zero managed bytes**를 할당합니다.

합성 `piston-actuated-clutch` 실험실은 **20,000 ns** 틱과 **5 ms** 샘플링 듀티 제어로 **15 s**를 진행합니다. 보고서/이식/MCP 경계 **761**개가 모두 이 런타임에서 동일한 해시와 관측 값을 갖습니다. 자유 충전 중의 압력은 패드 힘을 만들지 않습니다. 예약된 배출이 클러치를 해제하고, 이후 충전이 포획합니다. 최종 경계에서:

| 양 | 값 |
|---|---:|
| 피스톤 변위 | 0.0021772797986273195 m |
| 패드 힘 | 177.27979862731945 N |
| 정지/슬라이딩 용량 | 22.69181422429689 / 11.345907112148446 N*m |
| 전면 챔버 압력 | 199053.02928772685 Pa |
| 패드/스톱 저장 에너지 | 0.01571406350067147 J |
| 누적 복귀 감쇠 열 | 0.0025718766359138913 J |

지문 `46f746398142c258`, 최종 Windows/runtime 해시 `3a7b8eee248785d3`. 보고서: `artifacts/reports/piston-actuated-clutch.json`. 소스는 접촉 과도 동안 공급이 충분하도록 300 N*s/m 합성 감쇠를 명시적으로 사용합니다. 솔버는 그 상태를 클램핑하는 대신 음압 거부를 유지합니다.

### 독립 에너지 계정과 허용 오차 증거

모든 경계가 펌프 일을 유순 유체, 슬라이더 운동, 복귀 스프링과 패드 에너지, 제한/감쇠 열과 독립적으로 비교합니다. 배터리 화학/RC 손실을 모터 운동/유도 에너지, 펌프 일, 전기 열과 비교합니다. 외부 회전 일을 로터 에너지와 클러치 열과 비교합니다.

| 계정 | 실험에 걸친 최대 절대 오차 | 단언된 한계 |
|---|---:|---:|
| 유압, 운동, 접촉 | 1.56e-13 J | 1e-9 J |
| 전기 공급과 모터 | 2.48e-8 J | 1e-7 J |
| 공유 열 노드 대 직접 열 이력 | 2.87e-7 J | 5e-7 J |
| 구동 로터와 클러치 | 1.16e-6 J | 2e-6 J |
| 전체 모델 | 1.42e-6 J | 5e-6 J |

초기의 1e-7-J 유압 단언은 반올림된 공유 노드 온도에서 큰 클러치 열을 빼 아주 작은 스프링 열을 추론했습니다. 그것은 실패했고, 추론된 열은 정상 운동 근처에서 오히려 감소했습니다. 직접 보상된 감쇠 채널이 이제 물리적 소산을 독립적으로 유지합니다. 위의 더 엄격한 유압 균형은 통과합니다. 열과 회전 누적이 남은 전역 잔차를 설명합니다. 물려받은 1e-6-J 전역 임계값은 이 750,000-tick 실행에 부족했습니다. 5e-6 J는 명시적인 장기 실행 수치 한계이며, 더 엄격한 해석적, 유체 체적, 별도 에너지 검사가 보완합니다. 통과를 강제하려고 에너지 상태를 보정하지 않습니다. 보충 감사: `artifacts/reports/piston-evidence-summary.json`.

### 성능 범위

보통의 데스크톱 부하에서 직렬 CLI 실행 세 번은 각각 완전한 궤적 **두** 개(수용된 틱 1.5 million), 리플레이 검사, 출력 경계 761개를 포함합니다. 경과 중앙값은 해석적 도함수/감쇠 이력 전에 **4.007 s**, 해석적 도함수와 전체 컴포넌트 색인 이력이 있을 때 **4.100 s**, 압축 이력이 있을 때 **4.234 s**였습니다. 마지막 세 실행은 4.234, 4.088, 4.928 s였습니다. 이 측정은 가속이나 이식 가능한 처리량 보장을 입증하지 않습니다. 해석적 야코비안은 물리 길이 섭동과 반복된 접촉 평가를 제거합니다. 압축 이력은 실제 스프링 슬롯만 할당하고 복사합니다. 조밀 작업 공간과 LU 인수는 유계이고, 캐시되며, 시뮬레이션 소유로 남습니다. 성공적인 정상 스텝과 스냅샷 읽기는 할당 영 단언을 유지합니다.

자산 v14는 피스톤/후면 경계, 행정/패드 매개변수, 참조된 마찰 기하를 저장합니다. 개수, 포함 범위, 잘못된 단위/형식, 중복/누락 레코드, 위조된 다운그레이드는 거부됩니다. 진짜 v13 배터리 픽스처는 SHA-256 `67e7bde4dfcc2b8b41f49cadae8f89ff5fc5a1668059e084b7b5d9da02c7c44a`, 물리 기준, 정확한 동일 런타임 업그레이드 리플레이를 유지합니다. 더 오래된 픽스처는 그대로입니다. Agent 0.17.0/MCP는 탐색, 검증, 내보내진 모든 경계, 접촉 힘, 개정 충돌, 독립 분기를 실행합니다.

Unity 슬라이더/접촉 보기와 Edit/Play 테스트는 C# 9 소스로 준비되어 있습니다. Standard 검사 호스트는 .NET 10이며 Unity Editor를 실행하지 않습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. Editor/Play/Mono/IL2CPP/Player와 새로운 Linux/macOS 증거는 대기 중입니다. 매개변수는 미검증 연구 입력입니다. 완전한 엔진, 변속기, ECU/TCU, 교정된 차량 샘플은 미완료로 남습니다.

## 2026-09-30: 유한 배터리 공급과 듀티 조절

필수 직렬 명령이 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 통과했습니다.

```sh
dotnet run --file tools/Build.cs -- verify
```

- 관리형 검사 **196/196**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **154/154**, 실제 자식 서버 MCP 그룹 **19/19**.
- Zig **16/16**과 C# ABI 검사 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드: 경고/오류 0.
- 로그: `artifacts/reports/battery-final-2026-09-30.log`.
- 실험실 **16**개가 모두 JSON Schema를 통과합니다. 잘못된 배터리/듀티 경우 **12**개는 격리된 무시 캐시의 jsonschema 4.25.1이 거부합니다. 보충 보고서: `artifacts/reports/battery-schema-audit.json`.

유한 용량 배터리 노드는 아핀 OCV/SOC와 분극 RC 가지 하나를 더합니다. 배터리 모터는 양방향 평균 듀티 변압기를 사용합니다. 스위칭 저항 액세서리 부하는 버스 저항을 공유합니다. 화학/RC와 모터 유도 에너지, 배터리/구리/부하 열, 기계/유압 전달이 보존 장부를 공유합니다. 배터리 모터 일은 내부 일이며, 외부 소스 일로 중복되지 않습니다. 초기 수치 검사는 빠졌던 배터리 모터 유도 에너지를 드러냈습니다. 장부는 이제 그것을 포함합니다.

증거는 해석적 무부하 분극 감쇠와 저항 부하 RC 응답, 전하 재고, 독립 4상태 RK4 모터/배터리 적분, 매끄러운 2차 정밀화를 다룹니다. 부호 있는 듀티, 회생 충전, 병렬 권선 등가, 듀티 의존 기어 응답, 결합 클러치/펌프 결합, 완전한 늦은 고갈 롤백, 취소, 입력 거부, 독립 분기, 배치 리플레이, 할당 영이 두 어셈블리 모두에 대해 통과합니다. 런타임 인수와 기계 응답은 시뮬레이션 소유로 남고, 바뀐 듀티/부하 개방에 따라 갱신됩니다.

배터리 조절 펌프는 100 µs 물리 틱과 5 ms 듀티 조절기를 사용합니다. 액세서리 펄스는 시뮬레이션 안에서 측정된 버스 강하를 일으킵니다. 보고서/이식/MCP 경계 **761**개가 모두 일치합니다. 15 s에서 SOC는 **0.6269678451**, 남은 전하는 **31.3483922575 C**, 단자 전압은 **12.6056975839 V**, 분극은 **0.0207555849 V**, 방전 전류는 **0.2052072574 A**입니다. 압력은 200000 Pa 목표에 대해 **200828.2935823 Pa**로 끝납니다. 마지막 샘플 오차는 **-825.4441034 Pa**입니다. 적분/유지 듀티는 **0.0642978516 / 0.0629221114**입니다. 최종 에너지 잔차는 약 `2.13e-7 J`입니다. 지문 `40d4fcbab9cad8f8`, 최종 Windows/runtime 해시 `803d9adef384cd35`. 보고서: `artifacts/reports/battery-regulated-pump.json`. 50 C 전하 용량은 명시적으로 작은 합성 검증 재고이지 OEM 배터리 측정이 아닙니다. 모든 경계가 격리된 전기 에너지와, 중복된 소스 일이 없음을 검사합니다.

자산 v13은 배터리 OCV/저항/정전 용량/열 매개변수와 듀티 제어 주기/이득/한계/초기 적분을 유지합니다. 다시 서명된 잘못된 형식, 개수, 단위, 누락/중복 확장, 위조된 다운그레이드는 거부됩니다. 진짜 v12 조절 펌프 픽스처는 다이제스트, 지문, 물리 기준, 동일 런타임 업그레이드 리플레이를 유지합니다. 이전 픽스처와 제어되지 않은 모델 지문은 바뀌지 않습니다. Agent 0.16.0/MCP는 배터리 탐색, 완전한 실험/내보내기 리플레이, 듀티 소유권, 잘못된 액세서리 쓰기, 개정, 독립 배터리/제어 분기를 검증합니다.

Unity 배터리/전기/듀티 보기와 가져오기/Play 수명 주기 테스트는 준비되어 있습니다. 실제 Editor/Play/Mono/IL2CPP/Player 증거와 새로운 Linux/macOS 검사는 대기 중입니다. 일정한 아핀 배터리 매개변수, 이상 컨버터, 규정된 액세서리/밸브 스케줄은 BMS/화학/노화, PWM/전류 제어, 접촉기/결함, 액추에이터 기구, 완전한 ECU/TCU, 완전한 DCT/AT, 남은 엔진 거동, 차량 교정을 입증하지 않습니다. 모든 매개변수는 `unverified`로 남습니다. 전체 Power! 목표는 열려 있습니다.

## 2026-09-30: 샘플링 압력 제어 체크포인트

필수 직렬 명령이 SDK 10.0.401/runtime 10.0.12의 Windows x64에서 통과했습니다.

```sh
dotnet run --file tools/Build.cs -- verify
```

- 관리형 검사 **185/185**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **146/146**, 실제 자식 서버 MCP 통합 그룹 **18/18**.
- Zig **16/16**과 C# ABI 검사 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++/Lua 파일은 0개입니다. Release 빌드: 경고/오류 0.
- 로그: `artifacts/reports/pressure-control-final-2026-09-30.log`.
- 실험실 **15**개가 모두 모델 JSON Schema를 통과합니다. 잘못된 제어기 경우 **12**개는 구조적으로 거부됩니다. 보충 감사는 격리된 무시 캐시의 jsonschema 4.25.1을 사용합니다. 보고서: `artifacts/reports/pressure-controller-schema-audit.json`.

`pressure_controller`는 유압 노드를 읽고 직류 모터 전압 입력을 소유합니다. 샘플은 시각 영과, 틱에 정렬된 주기의 정수 배에서 일어납니다. 전압은 샘플 사이에 유지됩니다. 첫 샘플은 공급된 초기 적분을 유지합니다. 조건부 적분은 전압 포화 안으로 더 깊이 증분하는 것을 막습니다. 제어기 상태 네 개와 유지된 입력이 완전한 롤백, 취소, 분기, 해시, 할당 없는 스텝에 참여합니다. 외부 전압 덮어쓰기는 조치 가능한 `controlled_input` 오류로 거부됩니다. [계약](HYDRAULIC_PUMP.ko.md#sampled-pressure-regulation)을 참고하세요.

독립 수치 증거에는 따로 프로그래밍된 샘플링 PI/RK4 모터/축/압력 플랜트가 포함됩니다. 고정된 10 ms 제어 주기에서 물리 틱을 절반으로 줄이면 그 샘플링 기준을 향한 매끄러운 2차 수렴이 보입니다. 이것은 연속 시간 제어기를 향한 2차 수렴 주장이 아닙니다. 정확한 일정 압력 테스트는 샘플/홀드, 이벤트 끝점 순서, 분기 시계 위상을 검증합니다. 포화와 적분 되감기, 잘못된 단위/주기/소유권, 상태 용량, 늦은 산술 실패 롤백, 취소, 독립 기억, 할당 검사가 두 Core 대상 어셈블리 모두에 대해 실행됩니다. 도달할 수 없는 목표는 실행과 리플레이에 성공하지만, 명령이 포화로 남고 적분이 유지되는 동안 추적 KPI는 실패합니다.

자산 v12는 목표, 정수 주기, 이득, 전압 한계, 초기 적분이 있는 완전한 80-byte 제어 레코드를 담습니다. 형식 있는 포함 범위, 유계 개수, 잘못된 단위/레코드, 중복/누락 확장, 위조된 다운그레이드는 거부됩니다. 진짜 v11 점화 펌프 픽스처는 작성기가 바뀌기 전에 캡처되었습니다. 원래 SHA-256과 지문은 고정으로 남습니다. 동일 런타임 업그레이드 리플레이와 물리 기준이 통과하며, 이전의 모든 픽스처와 바뀌지 않은 비제어 모델도 함께 통과합니다.

`pressure-regulated-pump` 실험은 100 µs 물리 틱, 5 ms 제어 샘플, 예약된 클러치 충전/배출 외란이 있는 300/350/200 kPa 설정점을 사용합니다. 보고서, 이식, MCP 경계 **757**개가 모두 일치합니다. 15 s에서 라인 압력은 200000 Pa 목표에 대해 **200550.7972096 Pa**입니다. 마지막 샘플 압력은 **200544.9882311 Pa**, 오차는 **-544.9882311 Pa**, 적분은 **0.8124749429 V**, 유지 전압은 **0.8015751783 V**입니다. 모터 전류는 **0.5964870315 A**, 펌프 축 속도는 **2.0526093297 rad/s**입니다. 모델 지문 `67e8edb13dc42f42`, 최종 Windows/runtime 상태 해시 `44342c02cd41f3c6`. 보고서: `artifacts/reports/pressure-regulated-pump.json`. 테스트는 모든 보고서 샘플에서 전기 일을 구동/부하 기계 경계와 격리하고, 체적/에너지 잔차를 검사합니다.

Agent 0.15.0은 제어 계약, 차원 이득, 소유 입력 오류, 예제를 노출합니다. 실제 MCP 테스트는 완전한 실험/내보내기 리플레이, 차단된 전압 쓰기, 설정점 갱신, 개정, 제어기 분기, 부모 독립성을 실행합니다. Unity는 이제 조절기/센서/명령 보기와 가져오기/Play 재설정/리플레이 테스트를 준비합니다. 실제 Editor/Play/Mono/IL2CPP나 Player 증거는 얻지 못했습니다. 새로운 Linux/macOS 검증도 대기 중입니다. 규정된 밸브 스케줄과 이상 센서/전압 소스는 완전한 ECU/TCU, 배터리/PWM, 센서 동역학, 액추에이터 기구, 완전한 DCT/AT, 남은 엔진 거동, 측정된 교정을 구현하지 않습니다. 모든 연구 및 샘플 매개변수는 `unverified`로 남습니다. 전체 Power! 목표는 열려 있습니다.

## 2026-09-30: 재개된 펌프 손실과 전기 공급 체크포인트

소유자가 개발을 재개했습니다. 소스 변경은 .NET SDK 10.0.401과 runtime 10.0.12(구성된 `latestPatch` 롤포워드)의 Windows x64에서 로컬로 검증되었습니다. 기준 커밋은 `d266095`입니다. 이 변경은 검증 시점에 커밋되지 않았습니다.

```sh
dotnet run --file tools/Build.cs -- verify
```

- 관리형 검사 **174/174**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **138/138**, 실제 자식 서버에 대한 MCP 그룹 **17/17**.
- Zig 검사 **16/16**과 C# ABI 검사 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사는 C/C++/Lua 파일 0개를 유지합니다. Release 빌드: 경고/오류 0.
- 로그: `artifacts/reports/pump-assembly-final-2026-09-30.log`. 더 이른 기준선 수리만으로 `resume-baseline-2026-09-30.log`에서 165/165, 132/132, 15/15가 통과했습니다.

앞선 [CI 실행 35809732259](https://github.com/Water-Run/Power/actions/runs/35809732259)는 Linux에서 통과하고 Windows/macOS에서 자산 검사 네 개가 실패했습니다. 각각은 원래 재생과 업그레이드 재생이 일치한 뒤, 원래 Linux 픽스처 실행의 하드코딩된 최종 상태 해시에서만 실패했습니다. 픽스처 파일 다이제스트와 모델 지문은 정확히 남습니다. 테스트는 이제 동일 런타임 해시 일치를 보존하고, 게시된 정밀도를 반영하는 명시적 허용 오차와 함께 문서화된 체크포인트의 물리 기준을 사용합니다. 과거 해시는 픽스처 출처에 기록된 채로 남습니다. 이 Windows 실행은 관측된 실패를 로컬에서 수리합니다. 새로운 Linux/macOS CI 결과를 입증하지는 않습니다.

`HydraulicPumpAssembly`는 이상 펌프, 출구에서 입구로의 압력 누출, 접지된 점성 축 마찰을 결합합니다. 독립 증거는 모든 부호 있는 영역과 수동 동력 항등식, 해석적 감쇠 축/압력 운동, 매끄러운 2차 정밀화, 유한 입구 재고, 저장조 일, RL 모터/축/압력 ODE의 독립 RK4 적분, 해석적 전기 평형, 완전한 늦은 실패 롤백, 취소, 분기, 불변성, 할당 없는 스텝을 다룹니다. 두 대상 어셈블리가 같은 검사를 실행합니다. 손실 영의 점화 실험은 선언된 허용 오차 안에서 원래 실험실의 공유 물리 관측량을 재현합니다.

`fired-pump-losses` 실험실은 일치하는 보고서/이식/MCP 경계 **89**개를 갖습니다. 모델의 집계된 상태는 60개입니다. 0.8 s에서 펌프 일은 **52.6573534421 J**, 누출 열은 **8.6081420133 J**, 결합 펌프 손실 열은 **41.0517855370 J**이고, 펌프 열 노드는 **300.4105178554 K**에 도달합니다. 최종 크랭크 속도는 **68.6812975063 rad/s**, 라인 압력은 **1.0581382360 MPa**입니다. 에너지 잔차는 약 `-6.13e-10 J`입니다. 지문 `524661ea3d721bbc`. 보고서: `artifacts/reports/fired-pump-losses.json`.

`electric-pump` 실험실은 2 s에 걸쳐 일치하는 경계 **106**개를 갖습니다. RL 모터, 별도의 펌프 축, 누출, 항력, 릴리프, 유순 라인이 예약된 압력 클러치 충전/배출/재포획을 구동합니다. 외부 유압 일은 **영**입니다. 최종 펌프 축 속도는 **67.0570291504 rad/s**, 전류는 **5.3148298325 A**, 라인 압력은 **0.5606191525 MPa**이고, 클러치 슬립은 `1e-8 rad/s` 아래입니다. 펌프 일은 **3.6117807126 J**, 누출 열은 **0.3597803209 J**입니다. 에너지 잔차는 약 `5.85e-10 J`입니다. 지문 `d8f8fedfdce59003`. 보고서: `artifacts/reports/electric-pump.json`. 검사는 전기 일을 별도의 구동/부하 축 경계와 격리하고, 전기 펌프가 동작하는 동안에도 밀봉된 밸브가 압력 구동을 막는지 검증합니다.

Agent 0.14.0은 결합, 단위, 동력 의미론, 두 예제를 알립니다. 바뀌지 않은 JSON 스키마와 자산 v11은 보통의 컴포넌트를 담습니다. 새 형식이나 컴포넌트 종류는 도입되지 않았습니다. 실험실 열네 개가 직렬 빌드 도구에서 내보내지고 실행되며, 이전에 내보내기 전용이던 점화 펌프 CLI 보고서도 포함됩니다.

Unity 가져오기/Play 리플레이, 재설정, 정리 테스트가 두 새 자산에 대해 준비되어 있습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않고, 고정된 Editor는 표준 설치 디렉터리에서 찾지 못했습니다. 실제 Editor/Play/Mono/IL2CPP나 데스크톱 Player 증거는 얻지 못했습니다. 새로운 Linux/macOS 검증도 대기 중입니다. 일정한 손실 값, 규정된 명령, 모든 샘플 매개변수는 `unverified`로 남습니다. 측정된 맵, 배터리/제어/조절기/피스톤 동역학, 완전한 DCT/AT와 ECU/TCU, 남은 엔진 거동, 교정된 차량 샘플, 릴리스 수용은 미완료로 남습니다.

## 2026-09-22 마감 체크포인트: 축 구동 펌프와 압력 릴리프

이상 가역 용적 펌프, 명시적 유한/저장조 입구, 유한 전도도의 일방향 압력 릴리프를 더했습니다. 펌프 속도와 유압 압력이 실린더/컨버터 Newton 풀이에 참여합니다. 압력 클러치 용량은 제약 반복 안에서 갱신됩니다. 수용된 축/유체 전달, 저장조 일, 기준 체적, 열 손실이 완전한 트랜잭션 상태를 공유합니다. JSON/스키마, 자산 v11, agent 0.13.0, MCP 탐색, 점화 펌프 실험실이 같은 정의를 사용합니다.

필수 직렬 검증이 성공적으로 끝났습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 검사 **165/165**, .NET 10에서 호스팅된 Standard 어셈블리 검사 **132/132**, 실제 자식 서버 프로세스에 대한 MCP 그룹 **15/15**.
- Zig 테스트 **16/16**과 Python ABI 테스트 **6/6**. 유지된 과거 수치 값 **176**개가 모두 정확히 일치합니다. 소스 감사는 C/C++/Lua 파일 0개를 유지합니다.
- Release 컴파일: 경고와 오류 0. 로그: `artifacts/reports/pump-integration-verify.log`.

독립 증거에는 양방향의 이상 동력 항등식, 해석적 축/컴플라이언스 진동, 폐쇄 입구 재고, 역방향 모터링, 기어 펌프 반력, 정확한 중점 릴리프 감쇠, 조절된 일정 부하 평형, 해석적 슬립 클러치 압력 피드백 해가 포함됩니다. 매끄러운 진동자와 클러치 피드백 정밀화는 2차에 접근합니다. 포획, 분기 독립성, 취소, 늦은 수치 실패, 재시도, 음압 거부, 할당 없는 스텝도 통과합니다. 초기 할당 테스트는 자기 상태 형식화에서 할당을 드러냈습니다. 형식화는 이제 실패로 제한되고, 측정된 핫 루프는 0 bytes를 할당합니다.

자산 테스트는 입구 압력/토폴로지와 릴리프 설정을 유지하고, 잘못된 확장과 중복 확장, 유효하지 않은 차원/개수, 위조된 다운그레이드를 거부합니다. 진짜 v10 점화 유압 픽스처는 업그레이드 뒤 지문 `01b69cb3abe52211`과 최종 해시 `46a01d103e6159d3`를 유지합니다. 이전 픽스처 다이제스트와 궤적도 통과합니다.

점화 펌프 실험실은 50,000-ns 틱으로 0.8 s에 걸쳐 일치하는 보고서, 이식, MCP 경계 **89**개를 갖습니다. 집계된 상태 56개에는 4e-12 m³/Pa 공급 라인, 이상 1e-6 m³/rad 크랭크 구동 펌프, 전도도 1e-9 m³/(s·Pa)의 1e6-Pa 릴리프 설정이 포함됩니다. 초기 유압 에너지는 명시적으로 3 J입니다. 펌프 일은 **53.9425016232 J**, 외부 유압 일은 **0 J**, 릴리프 열은 **45.0264051429 J**입니다. 최종 라인 압력은 **1.0697262404 MPa**, 크랭크/터빈 속도는 **69.7555356890 rad/s**, 부하 속도는 **6.6433843513 rad/s**, 변속기 열 노드 온도는 **301.5306383749 K**입니다. 총 에너지 잔차는 `1.0671e-9 J`, 기준 체적 잔차는 `3.0493e-20 m³`입니다. 지문 `d0bd8f29a706fd89`, 최종 해시 `572150ab5d66a2f6`. 보고서: `artifacts/reports/fired-pump.json`.

실험실 문서 열두 개가 모두 JSON Schema를 통과합니다. 잘못된 펌프/릴리프 경우 열 개는 거부됩니다. 감사: `artifacts/reports/pump-schema-audit.json`. Studio 펌프 포트 보기와 가져오기/Play 수명 주기 테스트는 준비되어 있습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. Editor, Play Mode, IL2CPP는 미검증으로 남습니다. 이 관리형 검사는 Unity 증거가 아닙니다.

개발은 소유자 요청으로 여기서 일시 중지됩니다. 펌프 손실/제어, 조절기 스풀과 액추에이터 피스톤 동역학, 완전한 DCT/AT, ECU/TCU, 더 풍부한 엔진 거동, 교정된 차량 샘플, 데스크톱 수용은 미완료로 남습니다. [펌프 계약](HYDRAULIC_PUMP.ko.md)과 [개발 상태](DEVELOPMENT_STATUS.ko.md)를 참고하세요.

## 2026-09-22: 유압 네트워크와 압력 작동 변속기

유순한 유압 노드, 선형 및 정규화 난류 제한, 명시적 저장조 압력, 압력 작동 클러치를 더했습니다. 유압 압력과 체적/일/열 이력이 내부 포획 시도와 전체 배치 트랜잭션에 참여합니다. JSON/스키마, 자산 v10, agent capabilities 0.12.0, 점화 유압 실험실이 이 정의를 공유합니다. [방정식과 한계](HYDRAULIC_NETWORK.ko.md)를 참고하세요.

Linux에서 로컬로 검증했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 검사 **154/154**, .NET 10의 Core/Assets Standard 어셈블리 검사 **123/123**.
- 실제 자식 서버 프로세스에 대한 MCP 그룹 **14/14**.
- Zig **16/16**과 Python ABI 검사 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다.
- Release 빌드는 경고/오류가 0입니다. 소스 감사는 통과합니다.
- 로그: `artifacts/reports/hydraulic-integration-verify.log`.

새 물리 증거에는 부호 있는 흐름/수동성/범위 검사, 해석적 RC 충전, 폐쇄 균등화, 정확한 저장조 일과 열 항등식, 비선형 흐름의 독립 RK4 적분, 2차 압력과 압력 구동 클러치 충격량 정밀화, 예압과 포획/해제가 포함됩니다. 수용된 유압/클러치 이력 뒤의 실패, 취소, 잘못된 입력, 분기, 배칭은 완전한 트랜잭션을 보존합니다. 포획과 스냅샷 읽기는 워밍업 뒤 0 bytes를 할당합니다. 과도한 배출 스텝은 상태를 바꾸지 않고 음의 게이지 압력을 거부합니다.

이식 리플레이는 구현 중에 빠진 저장조 압력 필드를 드러냈습니다. v10 제한 레코드는 이제 그것을 명시적으로 담고, 왕복 테스트는 전체 물리 기술자와 모든 리플레이 경계를 비교합니다. 다시 서명된 잘못된 레코드, 중복/누락 확장, 잘못된 차원, 유효하지 않은 액추에이터 포트, 유압 전용 노드 다운그레이드는 거부됩니다. 진짜 v9 픽스처 SHA-256 `96a78326ae2f2e8dd4a434fb81fbe88f4a19156cbf13cf069a7bd4e798e93c9f`는 업그레이드될 때 지문 `839d03901973668d`와 최종 상태 `834a679376b7a6fd`를 유지합니다. 더 오래된 픽스처는 남습니다.

점화 유압 실험실은 50,000-ns 틱으로 0.8 s에 걸쳐 일치하는 보고서/이식/MCP 경계 **89**개를 갖습니다. 지문 `01b69cb3abe52211`, 최종 해시 `46a01d103e6159d3`. 최종 크랭크/터빈 속도는 70.94321138 rad/s, 부하 속도는 6.75649632 rad/s입니다. 저장조는 8 J를 공급하고, 제한은 7 J를 소산하며, 유압 저장 에너지는 1 J 증가합니다. 컨버터 열은 48.80297187 J, 록업 열은 32.89304173 J, 변속 클러치/브레이크 열은 119.31915873 J와 60.16098886 J입니다. 공유 열 노드는 301.34088081 K에 도달합니다. 총 에너지 잔차는 `1.0896e-9 J`, 기준 체적 잔차는 `-1.0804e-18 m³`입니다. 순 외부 소스 일은 -65.07102675 J이며, 유압 공급, 부하, 실린더 배압 일을 포함합니다. 부하 전용 일의 직접 측정이 아닙니다.

실험실 문서 열한 개가 모두 스키마에 대해 검증됩니다. 잘못된 유압 계약 열 개는 구조적으로 거부됩니다. 컴파일러는 차원/토폴로지/범위 검사를 더합니다. 감사: `artifacts/reports/hydraulic-schema-audit.json`. Studio 유압 보기와 가져오기/Play 테스트는 준비되어 있지만 `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. 실제 Editor, 렌더링, Play Mode, Player/IL2CPP는 미검증입니다. 펌프/조절기, 피스톤과 어큐뮬레이터 동역학, 완전한 DCT/AT, 엔진/제어, 교정된 샘플은 열려 있습니다.

아래의 더 이른 소스 일 설명은 이제 순 외부 일을 명시적으로 가리킵니다. 그 장부에는 실린더 배압이 포함되므로, 그 크기를 부하 전용 출력 일로 이름 붙여서는 안 됩니다. 이것은 증거 설명의 수정이지 물리 변경이 아닙니다.

## 2026-09-22: 결합 토크 컨버터와 점화 록업/변속 실험실

명시적 부호 있는 컨버터 맵 네 개, 수동 보간 검증, 정지 스테이터 반력, 유체 열, 기어 제약 및 클러치 이벤트와 통합된 결합 컨버터/실린더 풀이를 더했습니다. JSON/스키마, 이식 v9, agent capabilities 0.11.0, `fired-converter` 예제가 이 계약을 공유합니다. Studio 보기와 Editor/Play 테스트는 준비되어 있습니다. [CONVERTER_NETWORK.ko.md](CONVERTER_NETWORK.ko.md)를 참고하세요.

전체 직렬 명령:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

로컬 Linux 증거:

- 관리형 검사 **143/143**. .NET 10의 Core/Assets Standard 어셈블리 검사 **114/114**.
- 실제 자식 서버에 대한 MCP 그룹 **13/13**.
- Zig **16/16**과 Python ABI 테스트 **6/6**. 과거 수치 **176**개가 모두 정확히 일치합니다.
- Release 빌드: 경고/오류 0. 소스 감사는 통과합니다.
- 로그: `artifacts/reports/converter-integration-verify.log`.

새 검사는 부호 있는 맵과 기준 부재 연속성, 스테이터/에너지 균형, 내부 수동성 위반, 엄격한 단위, 불변 점 소유권, 오버플로 실패, 해석적 유체 커플링과 스톨, 2차 정밀화, 후진/코스트/역회전, 공유 포트, 열/외부 손실 경로, 기어 반사, 병렬 록업을 다룹니다. 실패, 취소, 분기 검사는 완전한 상태를 보존합니다. 내부 포획은 워밍업 뒤 0 bytes를 할당합니다. 이식 검사는 다시 서명된 잘못된 개수, 잘못된 인덱스/단위, 중복 맵, 다운그레이드를 거부합니다. 진짜 v8 픽스처는 SHA-256 `6872f857bc521ed114d6eea5837cbb380a01f374ddfe7e829b30afa2c44fe0aa`, 지문 `6703f00c995e6b62`, 읽거나 업그레이드할 때 최종 상태 `b328de221532fbae`를 유지합니다. 더 오래된 픽스처는 바뀌지 않습니다.

0.8-s 점화 컨버터 실험은 50,000-ns 틱을 사용하고, 보고서, 이식 자산, MCP를 통해 경계 **87**개를 모두 정확히 리플레이합니다. 지문 `839d03901973668d`, 최종 해시 `834a679376b7a6fd`. 펌프/터빈 속도 73.37747546 rad/s, 부하 속도 6.98833100 rad/s입니다. 유체 열은 24.27663069 J, 록업 열은 22.84709072 J, 변속 클러치 열은 157.18199410 J, 브레이크 열은 83.42288714 J입니다. 열 노드 5는 301.43864301 K로 끝나고, 총 에너지 잔차는 `3.2969e-11 J`입니다. 순 외부 소스 일은 -63.19344680 J이며 부하와 실린더 배압 일을 포함하고, 추적된 연료는 2049.02269691 J를 방출합니다. 이것은 합성 수치 출력입니다.

50,000/25,000/12,500/6,250/3,125 ns의 다섯 스텝 연구는 가장 촘촘한 실행 대비 최종 크랭크 속도, 유체 열, 록업 열의 결합 정규화 거리가 줄어드는 것을 검증하고, 절대 차이는 각각 0.0002 rad/s 또는 J 아래입니다. 개별 열 차이는 클러치 이벤트 근처에서 비단조입니다. 균일한 결합 수렴 차수는 주장하지 않습니다. 가장 촘촘한 실행은 73.37753852 rad/s, 24.27656820 J, 22.84711838 J를 줍니다. 별도의 매끄러운 해석 테스트는 3.9보다 큰 정밀화 인수를 유지합니다.

실제 Unity Editor, Play Mode, 렌더링, IL2CPP는 미검증으로 남습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. 완전한 엔진 거동, DCT/AT 토폴로지, 유압, 제어, 교정된 차량 샘플은 열려 있습니다. 준정상 맵은 유체 동역학이나 측정된 컨버터 성능을 입증하지 않습니다.

## 2026-09-22: 결합 이상 기어와 점화 유성 변속기

이상 기어와 3포트 유성 제약이 이제 전기기계, 실린더, 클러치 풀이를 공유합니다. 직접 제약 투영은 호환 운동과 초기 상대 위상을 보존합니다. 포트별 평균 반력은 관측 가능하고 트랜잭션입니다. JSON/스키마, 자산 v8, CLI/MCP, Studio가 같은 토폴로지를 사용합니다. [기어 계약과 수치 한계](GEAR_NETWORK.ko.md)를 참고하세요.

전체 직렬 명령이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **131/131**.
- .NET 10에서 호스팅된 Core/Assets Standard 어셈블리 검사 **105/105**.
- 실제 자식 서버 MCP 그룹 **12/12**.
- Zig 그룹 **16/16**, Python ABI 테스트 **6/6**, 정확히 일치하는 과거 기준선 값 **176**. 소스 감사에서 C/C++나 Lua 구현 파일은 없습니다.
- Release 빌드는 경고/오류가 0입니다. 로그: `artifacts/reports/gear-integration-verify.log`.

그래프 그룹 아홉 개가 양/음 변속비와 자유 유성 운동/반력을 독립적인 정확 기준과 비교하고, 다단 반사 관성과 안정 ID 순서, RL 모터/열과 반응 실린더 등가, 해석적 감속/직접 변속 포획과 열을 비교합니다. 제약 진동자가 2차 수렴과 에너지 보존을 보여 줍니다. 수용된 변속 접두 뒤의 완전한 롤백, 취소, 분기 독립성, 정확한 배치 리플레이, 할당 영을 검사합니다. 할당 포함 범위에는 가변 인수가 있는 내부 포획이 들어갑니다. 계수, 초기 속도, 포트, 비, 지원되지 않는 매개변수 진단은 명시적입니다.

자산 그룹 두 개가 3포트 토폴로지, 모든 재생 경계, 잘못된 개수, 누락/중복/잘못된 종류 레코드, 유효하지 않은 캐리어, 다운그레이드된 기어 시도를 다룹니다. 진짜 v7 점화 클러치 픽스처는 업그레이드 뒤 지문 `197be44884deee90`과 최종 해시 `28bf5335d8e35cde`를 유지합니다. 더 오래된 픽스처와 기어 없는 모델은 바뀌지 않습니다. 관리형 통합 그룹 두 개가 엄격한 JSON/에이전트 계약, 개정/취소/분기 거동, 성공한 실행과 KPI 통과의 구분을 더합니다.

새 점화 유성 실험실은 대체 배치, 이식 재생, MCP에 걸쳐 **일치하는 경계 84개**를 갖습니다. 0.8-second 업시프트/다운시프트 실험은 순 외부 소스 일 **-56.83157714 J**를 기록하고, 선/링 클러치에서 **254.52399968 J**, 링 브레이크에서 **156.31560557 J**를 만듭니다. 열 노드는 **302.05419803 K**로 끝납니다. 크랭크/부하 속도는 **76.81548837 / 7.31576080 rad/s**이고 링은 고정됩니다. 최종 에너지 잔차는 **2.51020538e-10 J**입니다. 지문은 `6703f00c995e6b62`, 최종 해시는 `b328de221532fbae`입니다. 소스/보고서는 `assets/labs/fired-planetary.power.json`과 `artifacts/reports/fired-planetary.json`입니다. 매개변수는 합성으로 남고 `unverified`입니다. 변속 스케줄을 끄면 선/링 클러치 열이 없어지고 부하 운동이 바뀝니다.

Studio에는 준비된 가져오기, 변속 리플레이, 재설정, 정리 테스트와 함께 개략적인 3포트 유성과 최종 구동 보기가 있습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. Editor/Play/IL2CPP 증거는 주장하지 않습니다. 완전한 DCT/AT 토폴로지, 컨버터, 유압, ECU/TCU, 남은 엔진 거동, 측정된 차량 교정, 릴리스 수용은 열려 있습니다.

## 2026-09-22: 독립 이상 기어와 유성 기준

일정한 외부 토크를 위한 불변 `IdealGearPair`와 `SimplePlanetaryGear` 원시 요소를 더했습니다. 결과는 부재 속도, 변위, 반력 토크, 일, 운동 에너지 변화, 잔차를 노출합니다. 초기 속도는 제약을 만족해야 합니다. 유한 슬립 동기화는 추론하지 않습니다. [방정식, 부호, 한계](IDEAL_GEARS.ko.md)를 참고하세요.

전체 직렬 명령이 캐시된 SDK 10.0.400/runtime 10.0.11의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **118/118**과 .NET 10에서 호스팅된 Core/Assets Standard 어셈블리 검사 **94/94**. 새 그룹 여덟 개가 각 Core 대상에 대해 실행됩니다.
- 실제 자식 서버 MCP 그룹 **11/11**, Zig 그룹 **16/16**, Python ABI 테스트 **6/6**. 과거 기준선 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++나 Lua 구현 파일은 없습니다.
- Release 빌드는 경고/오류가 0입니다. 로그: `artifacts/reports/ideal-gear-reference-verify.log`.

새 검사는 양/음 기어비, 반사 관성, 부재별 충격량 균형, 영 반력 동력, 독립 유성 제약력 동역학, 고정 부재 조건 세 가지, 선/링 직접 구동을 다룹니다. 고정 부하와 잠금 부하는 명시적입니다. 일정 부하 결과는 속도 역전을 포함해 분할된 구간과 일치합니다. 정현 부하의 중점 샘플링은 두 원시 요소 모두에서 구간을 절반으로 줄일 때마다 약 fourfold의 오차 감소로 독립 적분에 수렴합니다.

결정적 스윕은 **기준마다 2,500 cases**를 포함합니다. **각 원시 요소의 10,000 evaluations**는 관리형 메모리를 할당하지 않습니다. 독립적인 동시 호출자는 불변 매개변수만 공유합니다. 유효하지 않은 값, 호환되지 않는 초기 속도, 생성자 조건수, 산술 오버플로, 유한 힘 상쇄 오류는 부분 결과 없이 거부됩니다. 고변속비 회귀는 거의 같은 토크의 뺄셈으로 잃지 않고, 물리적으로 필요한 작은 반력을 보존합니다.

그래프 솔버와 자산 v7 의미론은 바뀌지 않습니다. 기존 실험실, 이식, MCP 리플레이 검사는 계속 통과합니다. 이 원시 요소는 아직 결합된 변속기 컴포넌트, 에이전트 도구, 변속 시뮬레이션, 교정된 모델이 아닙니다. 실제 Unity Editor/Play/IL2CPP 검증은 대기 중이며, 엔진의 나머지, DCT/AT, 유압, 제어, 완전한 교정 차량 목표도 마찬가지입니다.

## 2026-09-22: 결합 클러치와 점화 엔진 부하 통합

클러치 정지/운동 반력이 이제 전기기계/실린더 풀이를 공유하며, 유계 내부 포획/역전 이벤트와 마찰열 경로가 있습니다. 위상, 평균 출력, 보상 열은 트랜잭션이고 해시됩니다. JSON/스키마, CLI/MCP, 자산 v7, Studio가 같은 컴포넌트를 소비합니다. v1–v6 판독기는 계속 지원됩니다. [방정식과 명시적 수치 한계](CLUTCH_NETWORK.ko.md)를 참고하세요.

전체 직렬 명령이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **110/110**.
- .NET 10에서 호스팅된 Core/Assets Standard 어셈블리 검사 **86/86**.
- 실제 자식 프로세스 MCP 통합 그룹 **11/11**.
- Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 과거 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++나 Lua 구현 파일은 없습니다.
- Release 빌드는 경고와 오류가 0입니다. 로컬 로그는 `artifacts/reports/clutch-integration-verify.log`입니다.

새 물리 증거는 내부 체결과 역전, 양/음 비, 두 열 목적지를 통해 그래프를 정확한 일정 부하 `ClutchPair`와 비교합니다. 잠긴 모터/전류와 반응 실린더 압력/연료 궤적은 해석적으로 결합된 관성을 가진 별도 모델과 일치합니다. 스프링/브레이크 진동자는 세 번의 역전과 네 번째 전환점에서의 최종 포획을 통해 구간별 정현 운동과 일치합니다. 틱을 절반으로 줄이면 오차가 3.7x보다 더 줄어듭니다. 클러치 세 개의 루프는 보존된 운동과 에너지로 잉여 제약과 동시 체결을 실행합니다. 정지 해제는 포화를 요구합니다. 근 해상도 잔여가 가짜 두 번째 역전을 만들 수 없습니다.

수용된 가열/포획 접두와 이후의 수치 과부하 뒤에 완전한 다중 틱 롤백을 검사합니다. 예약 리플레이, 취소, 분기 독립성, 불변 소유권, 할당 영이 유지됩니다. 할당 검사에는 후보 복사와 가변 인수를 실행하는 반복된 내부 역전 이벤트가 포함됩니다. 이 테스트는 문서화된 솔버 범위를 뒷받침하며, 임의의 큰 틱 하이브리드 정확도를 뒷받침하지 않습니다.

새 `fired-clutch` 실험실은 대체 배치, 이식 재생, MCP에 걸쳐 정확히 일치하는 보고서 경계 67개를 갖습니다. 0.6-second 보고서는 부하와 실린더 배압을 포함한 순 수출 외부 일 96.74607609 J, 클러치 열 191.55570747 J, 최종 엔진/부하 속도 68.58488546 rad/s, 최종 에너지 잔차 1.79e-10 J를 기록합니다. 지문은 `197be44884deee90`, 최종 상태 해시는 `28bf5335d8e35cde`입니다. 클러치 열 노드는 300.95777854 K에 도달합니다. 소스와 결과는 `assets/labs/fired-clutch.power.json`과 `artifacts/reports/fired-clutch.json`입니다. 매개변수는 합성으로 남고 `unverified`입니다.

자산 v7은 용량과 채널을 왕복하고, 잘못된/누락/중복 확장과 유효하지 않은 다운그레이드를 거부하며, 진짜 v6 점화 실린더 픽스처의 다이제스트, 지문, 업그레이드 리플레이를 보존합니다. 더 이른 모델 해시는 바뀌지 않습니다. 엄격한 JSON/에이전트 검사는 조치 가능한 오류, 입력/개정 원자성, 성공한 실행과 KPI 통과와 측정된 교정의 구분을 유지합니다.

Studio의 클러치 플레이트, 이름이 있는 위상 출력, 가져오기/수명 주기 테스트는 준비되어 있습니다. `POWER_UNITY_EDITOR`는 아직 설정되어 있지 않습니다. Editor, 렌더링, Play Mode, IL2CPP는 미검증으로 남습니다. DCT/AT 토폴로지, 유성 세트, 토크 컨버터, 유압, 제어, 완전한 엔진 거동, 교정된 차량 샘플은 미완료로 남습니다.

## 2026-09-22: 관리형 드라이 클러치 법칙과 일정 부하 기준

불변 정지/운동 토크 용량 법칙인 `DryClutch`와, 정확한 일정 부하 2관성 또는 접지 브레이크 기준인 `ClutchPair`를 더했습니다. 슬립 영 이벤트는 구간 안에서 풀리고, 이어서 제약 운동이나 역전이 옵니다. 결과는 운동, 각 전진, 반력 모드, 충격량, 열, 외부 일, 에너지 변화를 노출합니다. [방정식, API, 구현 경계](CLUTCH_PHYSICS.ko.md)를 참고하세요.

직렬 명령이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **99/99**와 .NET 10에서 호스팅된 Standard 어셈블리 검사 **77/77**. 같은 새 클러치 그룹 열 개가 두 대상에 모두 포함됩니다.
- 실제 자식 프로세스 MCP 통합 그룹 **10/10**.
- Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 과거 수치 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++나 Lua 구현 파일은 0개입니다.
- Release 빌드는 경고와 오류가 0입니다. 전체 출력은 로컬 `artifacts/reports/clutch-kernel-verify.log`에 유지됩니다.

물리 증거는 해석적 체결, 정확한 정지 부하 분담, 이탈, 역전, 끝점 이벤트, 부분 체결, 접지 브레이크, 부호 있는 기어비를 다룹니다. 테스트는 구현의 에너지 카운터만 비교하지 않고, 운동량, 적분 외부 일, 절대 운동 에너지를 독립적으로 검사합니다. 관성 0.2와 0.8 kg m2, 초기 속도 100과 0 rad/s, 슬라이딩 용량 10 Nm인 쌍은 1.6 s 뒤 20 rad/s에서 동기화되며 열 800 J를 만듭니다.

일정 부하 해는 하이브리드 이벤트를 가로지르는 구간 분할에 걸쳐 일치합니다. 중점 고정 정현 부하는 절반마다 3.8x보다 더 큰 비율로 독립 속도, 각도, 열 적분에 수렴하며, 가장 촘촘한 최대 오차는 테스트된 SI 출력에서 2e-5 아래입니다. 결정적 2,000-case 범위 스윕이 보존과 반복 평가를 검사합니다. 역전 중 슬라이딩 지속 시간의 one-ulp 과대 계산을 찾아 고쳤습니다. 유효하지 않은 데이터와 산술/이벤트 해상도 실패는 부분 결과를 게시하지 않습니다. 워밍업된 격리 측정 경로는 10,000 intervals에 대해 할당 영을 기록합니다.

이것은 독립 Core 물리 원시 요소이며, **아직 컴파일된 그래프 컴포넌트가 아닙니다**. 축/모터/실린더 결합, 다중 클러치 제약, 열 경로, 트랜잭션 하이브리드 상태, JSON/자산/MCP 표현, Studio 통합은 대기 중입니다. 기존 그래프 지문, 실험실 실험 일곱 개, 자산 v6 의미론은 바뀌지 않습니다. 그 이전 연소 증거는 아래에 유지됩니다.

`POWER_UNITY_EDITOR`는 설정되지 않은 채로 남습니다. 이 Standard 어셈블리 테스트는 실제 Unity 가져오기, Play Mode, IL2CPP 거동을 입증하지 않습니다. 모든 차량 매개변수는 `unverified`로 남습니다. 새 원시 요소는 변속기, 제어, 교정된 파워트레인을 완료하지 않습니다.

## 2026-09-22: 예혼합 연소, 수송된 반응물과 점화 부하 일

가스 노드에 선택적 연료/신선 공기/생성물 추적과 명시적 저장조 분율, 그리고 크랭크 기준 `premixed_combustion` 컴포넌트를 더했습니다. 규정된 Wiebe 위험률이 제한 반응물을 소비하고, 비가역 크랭크 이력을 저장하며, 화학 에너지를 열에너지로 바꿉니다. 열 미리보기는 보존적 크랭크 일에 참여합니다. [모델, 방정식, 한계](PREMIXED_COMBUSTION.ko.md)를 참고하세요.

전체 직렬 검증이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **89/89**.
- .NET 10에서 호스팅된 Core/Assets Standard 어셈블리 검사 **67/67**.
- 실제 자식 프로세스 MCP 통합 그룹 **10/10**.
- Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 두 네이티브 호스트를 모두 포함합니다.
- 과거 네이티브 값 **176**개가 모두 정확히 일치합니다. C/C++나 Lua 소스는 0개입니다. Release 빌드는 경고와 오류가 0입니다.

새 물리 증거:

- 명시적 사이클, 음의 위상, 사이클 랩을 통한 해석적 Wiebe 노출. 폐쇄 용기 연료, 신선 공기 소비, 열, 온도가 희박, 농후, 연료 없는, 공기 없는 충전물에 대한 닫힌 형식의 제한 반응물 해와 일치합니다. 질량과 총 열+화학 에너지는 열 카운터와 독립적으로 검사됩니다.
- 폐쇄 네트워크 성분 보존과 저장조 충전/배출이 어느 흐름 방향에서든 상류 조성과 화학 엔탈피를 실어 나릅니다. 균형 잡힌 초킹 유입/유출이 있는 일정 질량, 일정 온도 용기는 바깥 틱당 용기 전환이 한 번을 넘어도 질량 분율 2e-5 안에서 지수적 혼합물 교체와 일치합니다. 이것은 순 질량과 열에너지 변화율만으로는 유용한 추적자 시간 간격을 주지 않을 때 유출 흐름 한계를 실행합니다.
- 독립적으로 작성된 반응 실린더 RK4 기준이 초킹 배출과 함께 크랭크 운동, 질량, 열에너지, 연료, 신선 공기를 적분합니다. 1과 0.5 microsecond 해는 정규화 1e-9 미만으로 다릅니다. 100, 50, 12.5 microseconds의 Core 틱은 최대 정규화 오차를 2.8x보다 더 줄인 뒤 8x로 줄이며, 가장 촘촘한 값은 1e-4 아래입니다. 이것은 벽이 없는 2차 증거입니다. 벽 결합은 1차로 남습니다.
- 공유되거나 축으로 결합된 크랭크 위의 여러 반응 실린더가 서로 다른 발열량과 화학양론비를 가진 격리 혼합물을 포함해 총 에너지와 성분을 보존합니다. 정지, 역전, 재추적은 열 방출을 반복할 수 없습니다. 연소를 끄면 이후의 따라잡기 없이 전방 노출을 건너뜁니다. 방문한 최대 크랭크각은 `burn_frontier_angle`로 관측됩니다.
- 부분 반응 뒤 실패한 예약 토크 변경은 성분 상태, 각도 이력, 보상 장부를 롤백합니다. 취소, 호출자 배치 독립성, 분기 격리, 해상도 부족 연소의 거부/회복, 스텝/스냅샷 할당 영이 두 어셈블리 모두에 대해 통과합니다. 엄격한 조성, 소유권, 단위, 확장된 64-state 예산을 검사합니다.

[점화 실린더 실험실](../assets/labs/fired-cylinder.power.json)은 지문 `a10f880d74494677`과 일치하는 보고서 경계 **63**개로 KPI를 통과합니다. JSON/CLI, MCP, 디코드된 자산 v6가 보고서 시각 사이의 부하 이벤트 두 개를 포함해 모든 경계의 모든 채널에서 일치합니다. 0.6-second 실행은 순 외부 소스 일 **-369.98 J**를 기록하고, 반응에서 연료 **3.265e-5 kg**를 소비하며 **1436.67 J**를 방출합니다. 최종 순 경계 연료 에너지는 **1785.07 J**이고 연료는 챔버에도 남습니다. 이 과도 수치는 정상 효율이나 연비 주장이 아닙니다. 연소를 끄면 열 방출이 없어지고 같은 부하에서 크랭크 속도가 상당히 낮아집니다.

최종 에너지 잔차는 약 **-2.11e-9 J**, 총 질량 잔차는 **-1.25e-18 kg**, 연료 잔차는 **2.03e-20 kg**, 신선 공기 잔차는 **1.41e-18 kg**입니다. 샘플링된 압력 피크는 약 **2.08 MPa**, 온도는 **1761 K**입니다. 이것은 합성 모델 출력입니다. 10 ms 보고서 샘플링은 연속 압력/온도 피크를 입증하지 않습니다.

자산 v6는 v1–v5 판독기를 유지합니다. 새 테스트는 모델/혼합물/연소 정의와 리플레이를 보존하고, 잘못된/누락/중복 확장 의미론과 잘못된 개수를 거부하며, 변경 전 진짜 v5 픽스처의 다이제스트, 지문, 업그레이드 리플레이를 검사합니다. [픽스처 출처](../tests/Power.Tests/Fixtures/README.md)는 게시된 커밋을 주장하지 않고 커밋되지 않은 소스 체크포인트를 기록합니다. 기존의 비반응 지문은 바뀌지 않습니다. 에이전트 테스트는 구조화된 검증, 개정 변경 없는 잘못된 입력과 취소, 오래된 쓰기, 분기 독립성, 필터된 연료/열 출력, 더 작은 틱 회복, 성공한 실행과 실패한 KPI의 구분을 다룹니다.

Draft 2020-12 스키마와 실험실 **일곱** 개가 모두 Python `jsonschema`를 통과합니다. 잘못된 조성/연소 형태 여덟 개가 거부되며, 빠진 분율, 알 수 없는 성분, 잘못된 단위, 유효하지 않은 분율, 빠진 연소 매개변수, 잘못 놓이거나 null인 저장조 분율이 포함됩니다. 컴파일러 검사는 분율 합과 연결된 혼합물 호환성을 따로 강제합니다. 로컬 증거는 `artifacts/reports/combustion-verify.log`와 `artifacts/reports/fired-cylinder.json`에 있습니다.

Unity 가져오기와 Play Mode 테스트는 이제 열 방출 표식, 재설정, 완전한 점화 예제 리플레이를 포함합니다. **Editor에서 실행되지 않았습니다.** `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. Standard 어셈블리 테스트에서 렌더링, Mono/IL2CPP, Player 주장을 추론하지 않습니다. 일정한 R/gamma, 규정된 연소, 전방 프런티어 정책은 명시적 한계입니다. 연료 계량, 점화 제어, 예측 화학, 상세 흡기/배기, 기계 손실, 변속기, 제어, 교정된 차량 샘플은 열려 있습니다.

## 2026-09-22: 크랭크각 밸브 타이밍과 변하는 속도의 모터링

가스 제한에 선택적 `valve_timing`을 더했습니다. 명시적 360/720-degree 사이클, 개방/지속 각, 피크 입력, 유효 개방 출력이 있습니다. 프로파일은 가속, 정지, 역전, 위상 랩을 통해 실제 크랭크각을 따릅니다. 해상도가 부족한 로브는 완전한 배치를 거부합니다. [방정식, 한계, 범위](VALVE_TIMING.ko.md)를 참고하세요.

전체 직렬 명령이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **76/76**.
- .NET 10에서 호스팅된 Core/Assets .NET Standard 2.1 어셈블리에 대한 검사 **57/57**.
- 실제 자식 프로세스 MCP 통합 그룹 **9/9**.
- Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 두 네이티브 호스트가 실행되었습니다.
- 과거 네이티브 값 **176**개가 모두 정확히 일치합니다. 소스 감사에서 C/C++나 Lua 파일은 0개입니다. Release 빌드는 경고와 오류가 0입니다.

추가 물리 증거:

- 독립적으로 적분된 사인 제곱 밸브 노출을 가진 닫힌 형식의 단열 초킹 블로다운이 +40과 -40 rad/s에서 사이클 랩에 걸친 타이밍-흐름 결합을 테스트합니다. 틱을 1 ms에서 0.5 ms로 정밀화하면 상대 질량 오차가 2.8x보다 더 줄어듭니다. 0.125 ms는 추가로 8x보다 더 줄여 1e-7 아래로 만듭니다. 에너지/질량 장부는 따로 검사됩니다.
- 독립 가동 실린더 RK4 기준이 크랭크 압력 일, 초킹 흐름, 좁은 타이밍 로브를 포함합니다. 궤적은 두 로브 경계를 모두 건넙니다. 기준 스텝을 1에서 0.5 microseconds로 절반으로 줄이면 정규화 결과가 1e-10 미만으로 바뀝니다. 200, 100, 25 microseconds의 Core 틱은 오차를 2.8x보다 더 줄인 뒤 8x로 줄이며, 가장 촘촘한 오차는 1e-6 아래입니다. 벽이 없는 2차 증거는 문서화된 1차 벽 결합을 바꾸지 않습니다.
- 정확한 일정 토크 기구학이 감속/역전 중의 개방을 검사합니다. 정지 밸브와 비활성 밸브는 문서화된 거동을 유지합니다. 닫힌 끝점으로 좁은 로브 전체를 가로지르는 틱은 실패하고 롤백해야 합니다. 틱을 줄이면 그 흐름이 풀립니다.
- 취소, 실패한 스케줄, 호출자 배치 독립성, 분기 격리, 잘못된 타이밍 매개변수, 할당 없는 스텝/스냅샷이 두 어셈블리 모두에 대해 통과합니다.

[크랭크 타이밍 실험실](../assets/labs/crank-timed-cylinder.power.json)은 지문 `38f0437eac4def69`와 일치하는 보고서 경계 **63**개로 모든 KPI를 통과합니다. JSON/CLI, MCP, 디코드된 자산 v5가 보고서 시각 사이의 토크 이벤트 두 개를 포함해 모든 경계에서 일치합니다. 최종 에너지 잔차는 약 **8.53e-10 J**, 질량 잔차는 **-2.87e-18 kg**입니다. 샘플링된 크랭크 속도는 **53.25에서 63.34 rad/s** 범위이고, 개방은 크랭크각에 대해 독립적으로 검사됩니다. 이것은 합성 매개변수의 수치 검사이지 교정이 아닙니다.

자산 v5는 v1–v4 판독기를 유지합니다. 테스트는 잘못된 개수, 중복/잘못된 타이밍 레코드, 제거된 타이밍 의미론을 거부하고, 원래 다이제스트, 지문, 업그레이드 리플레이로 변경 전 진짜 v4 픽스처를 검증합니다. 픽스처 출처는 [픽스처 노트](../tests/Power.Tests/Fixtures/README.md)에 기록됩니다. 이전 모델 지문은 바뀌지 않습니다. MCP 테스트는 잘못된 피크 입력에서 상태/개정을 보존하고, 응용 프로그램 검사는 성공한 실행과 실패한 KPI를 구분하며, 더 작은 틱으로 다시 만들어 좁은 로브 런타임 실패에서 회복하는 것을 보여 줍니다.

Draft 2020-12 스키마와 실험실 문서 **여섯** 개가 모두 Python `jsonschema`를 통과합니다. 잘못된 타이밍 형태 여섯 개가 거부되며, 없는 필드, 추가 프로파일 필드, 잘못된 단위, 유효하지 않은 컴포넌트 배치, null 타이밍이 포함됩니다. 컴파일러 테스트는 사이클/범위와 토폴로지 제한을 따로 다룹니다.

증거는 로컬 Linux 실행이며 `artifacts/reports/valve-timing-verify.log`와 `artifacts/reports/crank-timed-cylinder.json`에 기록됩니다. 새 Unity 가져오기/Play 테스트는 타이밍 표식, 재설정, 리플레이를 검사하지만 **Editor에서 실행되지 않았습니다.** `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. 관리형 검사에서 Editor, 렌더링, Mono/IL2CPP, 데스크톱 Player 결과를 추론하지 않습니다. 연소, 완전한 엔진 거동, 변속기, 제어, 교정된 차량 샘플은 열려 있습니다. 모든 연구 매개변수는 `unverified`로 남습니다.

## 2026-09-22: 가동 실린더 가스 교환과 보존적 크랭크 일

회전 크랭크와 독립적인 질량/내부 에너지를 가진 가스 챔버를 잇는 기하 컴포넌트 `gas_cylinder`를 더했습니다. 초기 체적은 크랭크 위치와 기하에서 유도됩니다. 모호한 체적/소유권은 거부됩니다. 가스 교환, 크랭크 일, 벽 전달은 전체 배치 롤백, 분기, 취소를 통과합니다. 같은 정의를 JSON/CLI/MCP와 이식 자산 v4가 수용하며, v1/v2/v3 판독기는 유지됩니다. [방정식과 계약](MOVING_CYLINDER.ko.md)을 참고하세요.

전체 직렬 검증이 캐시된 .NET SDK 10.0.400/runtime 10.0.11과 Zig 0.15.2의 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- 관리형 Core/응용 프로그램 검사 **68/68**.
- .NET 10에서 호스팅된 Core/Assets .NET Standard 2.1 어셈블리에 대한 검사 **51/51**.
- 실제 자식 프로세스 MCP 통합 그룹 **8/8**.
- Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 두 네이티브 호스트가 실행되었습니다.
- 원래 네이티브 기준선 값 **176**개가 모두 정확히 일치합니다. 소스 인벤토리에 C/C++와 Lua 파일은 0개입니다. Release 빌드는 경고와 오류가 0입니다.

새 물리 검사:

- 전진/역회전, 사점, 아주 작은 틱 동안 밀폐 실린더 기준과 닫힌 밸브가 일치합니다. 질량은 일정하고 에너지는 보존됩니다.
- 열린 초킹 흐름 운동을, 시험 중인 Core 도우미를 호출하지 않는 독립 작성 RK4 질량, 에너지, 크랭크 ODE 적분과 비교합니다. 기준 시간 간격을 1에서 0.5 microseconds로 절반으로 줄이면 정규화 결과가 1e-10 미만으로 바뀝니다. Core 틱을 200에서 100 microseconds로 줄이면 매끄러운 흐름 오차가 3x보다 더 줄어듭니다. 25 microseconds는 추가로 10x보다 더 줄이고 상대 1e-6 아래에 머뭅니다.
- 벽 결합 정밀화는 1차로 따로 평가됩니다. 같은 정밀화는 오차를 각각 1.7x와 3x보다 더 줄이며, 가장 촘촘한 오차는 상대 1e-5 아래입니다.
- 공유/결합 크랭크, 밀폐와 개방이 섞인 실린더, 가스 링크, 벽 열, 전체 에너지/질량 장부. 실패한 예약 토크 변경은 더 이른 틱과 입력을 모두 복원합니다. 취소, 분기 격리, 스텝/스냅샷 할당 영이 통과합니다.

새 모터링 실험실의 지문은 `dd62971021fa06e6`이고 리플레이 경계는 **28**개이며, JSON 실험 보고서, 디코드된 자산, 실제 MCP 내보내기 사이에서 모두 동일합니다. 챔버가 움직이는 동안 가스를 들이고 내보내는 것이 드러납니다. 최종 에너지 잔차는 `2.9882230023758893e-10 J`, 질량 잔차는 `1.463672932855431e-18 kg`입니다. 이것은 합성 매개변수에 대한 수치 보존 관측이지 교정이 아닙니다. 앞선 실험실 보고서 네 개는 지문을 유지하고 리플레이/KPI를 통과합니다.

이식 포함 범위에는 옛것과 새것이 섞인 실린더 레코드, 정확한 기하 왕복, 잘못된 형식/중복/누락 확장, 유효하지 않은 개수, 더 오래된 버전 아래의 가동 실린더 레코드 거부가 포함됩니다. 저장된 v3 고정 체적 픽스처는 v4 재인코딩 뒤 지문 `eeb18a7f1dc76175`와 리플레이를 유지합니다. 픽스처 소스/다이제스트 출처는 [픽스처](../tests/Power.Tests/Fixtures/README.md)에 기록됩니다.

Draft 2020-12 스키마와 실험실 다섯 개가 모두 Python `jsonschema`를 통과합니다. 잘못된 가동 실린더 문서 여섯 개는 거부됩니다. 에이전트 테스트는 기하 오류, 챔버 소유권, 개정/상태 변경 없는 유계 비선형 실패, 회복을 다룹니다. 로그는 `artifacts/reports/moving-cylinder-verify.log`와 `artifacts/reports/moving-cylinder-schema.log`입니다. 실험은 `artifacts/reports/moving-cylinder.json`입니다.

Unity 가동 피스톤/가져오기/Play 테스트는 준비되었지만 실행되지 않았습니다. `POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. Unity Editor/Play/렌더링, Mono/IL2CPP, Player 패키징, 이 증분의 Windows/macOS 실행은 미검증으로 남습니다. 시간 예약 제한 개방은 크랭크각 밸브 타이밍을 구현하지 않습니다. 연소, 완전한 엔진 사이클 거동, 변속기, 제어, 교정된 차량 샘플은 열려 있습니다. 완전한 Power! 목표는 완료되지 않았습니다.

## 2026-09-22: 유한 가스 네트워크 JSON, 자산과 에이전트 통합

`69bc1c4`의 Core 체크포인트는 변경 전에 검증되었습니다. **관리형 53/53, Standard 어셈블리 41/41, MCP 그룹 6/6**입니다. 기존 솔버 방정식, 지문 구성, 물리 한계는 이 증분에서 바뀌지 않습니다.

이어서 전체 직렬 검증이 캐시된 고정 .NET SDK 10.0.400과 Zig 0.15.2를 사용해 Linux x64에서 통과했습니다.

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- .NET 10 Core/응용 프로그램 검사 **60/60**.
- .NET 10에서 호스팅된 .NET Standard 2.1 Core/Assets 어셈블리에 대한 검사 **45/45**.
- 실제 자식 서버에 대한 MCP 통합 그룹 **7/7**.
- 네이티브 Zig 그룹 **16/16**과 Python ABI 테스트 **6/6**. 두 네이티브 호스트가 실행되었습니다.
- 원래 네이티브 기준선 값 **176**개가 모두 정확히 일치합니다. C/C++와 Lua 파일은 0개입니다.
- Release 컴파일: **경고 0, 오류 0**.

실험실 보고서 네 개가 KPI와 리플레이를 통과합니다. electrothermal (경계 11), 열 네트워크 (11), 밀폐 실린더 (21), 가스 네트워크 (14). 가스 문서는 독립적으로 조립된 Core 정의와 같은 지문으로 컴파일됩니다. `eeb18a7f1dc76175`. JSON 보고서, 디코드된 v3 재생, 실제 MCP 내보내기가 샘플링 경계 사이의 밸브 이벤트를 포함해 모든 가스 보고서 경계에서 일치합니다. 질량과 에너지 잔차 검사는 각각 절대 한계 1e-14 kg와 1e-6 J를 사용합니다. 테스트는 챔버와 벽 상태에서 저장조 에너지 교환도 재구성합니다.

이식 검사에는 가스/실린더/열이 섞인 토폴로지, 기본이 아닌 가스 조성, 비 SI 단위, 소유권, 스케줄 한계, 취소, 이벤트 커서 롤백을 동반한 배치 중간 실패가 포함됩니다. 올바르게 다시 해시되었지만 유효하지 않은 파일은 개수, 누락/중복/잘못된 형식의 확장 레코드, 이전 버전 가스 거부, 오래된 지문을 다룹니다. 진짜 v1과 실린더 v2 픽스처는 v3 재인코딩 뒤 원래 지문과 리플레이 거동을 유지합니다. v2 픽스처의 소스 커밋과 해시는 [픽스처](../tests/Power.Tests/Fixtures/README.md)에 기록됩니다.

에이전트 검사는 탐색 가능성, 초기/예약 개방 한계, 잘못된 입력의 원자성, 개정 충돌, 취소, 분기 독립성, 성공한 호출과 실패하는 KPI의 구분을 다룹니다. 따로, Python `jsonschema`가 게시된 Draft 2020-12 스키마, 실험실 문서 네 개, 고정 개방 변형을 검증하고, 잘못된 가스 문서 경우 열두 개를 거부했습니다.

로그: `artifacts/reports/gas-integration-baseline.log`, `artifacts/reports/gas-integration-verify.log`, `artifacts/reports/gas-integration-schema.log`. 보고서와 생성된 Unity 자산은 소스 픽스처가 아니라 재현 가능한 빌드 산출물로 남습니다.

`POWER_UNITY_EDITOR`는 설정되어 있지 않습니다. 가스 개략 보기, 가져오기 테스트, Play Mode 수명 주기/리플레이 테스트는 준비되었지만 **Unity에서 실행되지 않았습니다.** Editor/Play/렌더링, Mono/IL2CPP, Player 패키징, 이 증분의 Windows/macOS 실행은 미검증으로 남습니다. 완전한 엔진 사이클 물리, 변속기, 제어, 차량 교정은 열려 있습니다. 샘플 매개변수는 `unverified`로 남습니다.

## 2026-09-19: Python 도구 체인 폐기, 네이티브 검증을 C#으로 이동

저장소에는 더 이상 Python이 없습니다. `tools/Install Zig.py`, `tools/VerifyNative.py`, `legacy/native/tools/model_lab.py`와 그 테스트는 C#으로 이식되어 단일 파일 `tools/Build.cs` 빌드 도구에 합쳐졌습니다. .NET 10 파일 기반 앱은 소스 파일 하나를 허용합니다. ctypes 호스트는 P/Invoke가 되었습니다. 외부 ABI 소비자 특성은 바뀌지 않습니다. Zig 설치기는 Windows에서 내장 ZIP 추출기를 쓰고, `tar.xz` 플랫폼은 시스템 `tar`에 맡깁니다. CI와 문서는 같은 변경에서 갱신되었습니다.

Windows x64의 로컬 직렬 검증 (`install-zig` + `native-verify`):

- 소스 감사: C/C++ 파일 0, Lua 파일 0, Zig 소스 35, 마이그레이션 매니페스트 항목 38.
- 전체 `verify` (Windows x64, 로컬, 직렬): 관리형 검사 53/53, .NET Standard 어셈블리 검사 41/41, MCP 통합 그룹 6/6, 네이티브 Zig 테스트 16/16. `power_host`와 `power_model_host`가 실행됩니다.
- 이식된 C# ABI 테스트 6/6이 통과합니다. 실패한 컴파일 슬롯 70개의 정리, 문서 변형 15개의 거부, KPI 실패 종료 코드 2가 포함됩니다.
- 기준선 비교: 원래 C 기준선 값 **176/176**이 정확히 일치합니다 (최대 절대 오차 0.0).

## 2026-09-14: 컴파일된 가스 네트워크 Core 체크포인트

`4a81716`을 통한 WSL 작업과 미완료 Core 통합을 복구했습니다. 체크포인트는 이제 가스 전용과 혼합 가스/열 네트워크를 컴파일하고, 조성과 개방 범위를 검증하며, 질량/내부 에너지 상태와 저장조 장부를 스냅샷, 해시, 분기, 전체 배치 롤백에 포함합니다. 보존적 단계 제한기가 격리된 균등화 쌍이 평형을 지나 진동하는 것을 막습니다. 바뀌지 않은 밀폐 실린더와 선형 모델은 이전 지문과 리플레이 거동을 유지합니다.

고정된 캐시 .NET SDK 10.0.400을 사용한 Linux x64의 직렬 검증:

- .NET 10 Core/응용 프로그램 검사 **53/53**.
- .NET 10의 .NET Standard 2.1 Core/Assets 어셈블리에 대한 검사 **41/41**.
- 실제 자식 서버에 대한 MCP 통합 그룹 **6/6**.
- 기존 electrothermal, 열, 실린더 실험 리플레이 보고서가 통과합니다.
- 네이티브 Zig 그룹과 Python ABI 테스트 여섯 개가 통과합니다. 원래 기준선 값 **176**개가 모두 정확히 일치합니다. 소스 감사: C/C++ 파일 0, Lua 파일 0.

가스 전용 증거에는 초킹/아임계 노즐 물리, 해석적 용기 블로다운과 정밀화, 저장조 충전 엔탈피, 역류, 폐쇄 네트워크 질량과 에너지 보존, 유한 시간 해석적 벽 교환, 닫힌 밸브 격리, 입력/스케줄 범위 거부, 관측 가능한 오버플로, 배치 중간 실패/회복, 분기와 배칭 등가, 불변 컴파일, 스텝/스냅샷 할당 영이 포함됩니다. 지원되지 않는 가스 필드가 버려지지 않도록 자산 v1/v2 거부를 테스트합니다.

수치 방법과 남은 범위는 [GAS_NETWORK.ko.md](GAS_NETWORK.ko.md)를 참고하세요. 이 체크포인트에는 로컬 Linux 증거가 있습니다. 현재 Windows/macOS CI 상태는 그 커밋의 워크플로에서 읽어야 합니다. Unity Editor/Play/IL2CPP와 교정된 차량 거동은 미검증으로 남습니다. 아래의 더 이른 독립 기록은 앞선 커밋을 설명합니다.

## 2026-09-14: 가스 교환 물리 (독립)

가스 교환 증분의 첫 조각을 **물리만**으로 더했습니다. `src/Power.Core/GasExchange.cs`의 `IdealGas`, `GasVolumeState`, `Orifice`입니다. 유한 체적은 이제 질량과 내부 에너지를 독립 상태로 담고, 오리피스는 유출 계수와 무차원 개방 분율로 양방향의 표준 등엔트로피 노즐 관계를 구현합니다. `Numeric.Expm1`과 `Numeric.Log1p`는 `CylinderPhysics` 밖으로 옮겨 공유됩니다. 구현은 바뀌지 않았고, 기존의 모든 실린더 상태 해시, 모델 지문, 리플레이 경계는 계속 일치합니다.

**노드 종류, 컴포넌트 종류, 채널, 스키마 필드, 자산 버전은 바뀌지 않았습니다.** 모델 문서는 여전히 유한 가스 체적을 담을 수 없고, CLI, MCP, Unity 표면은 건드리지 않았습니다. 후방 오일러 흐름을 쓰는 제안된 분할법은 검증되지 않았고 채택되지 않았습니다. 방정식, 수치 한계, 반영되지 않은 계약의 전체 목록은 [가스 교환](GAS_EXCHANGE.ko.md)을 참고하세요.

`tests/Power.Tests/GasChecks.cs`의 새 해석 검사 여섯 개는 각각 기록된 출력이 아니라 독립 닫힌 형식에 대해 작성되었습니다. gamma가 {1.1, 1.3, 1.4, 5/3}인 초킹 연속성과 흐름 함수 단조성, NASA 압축성 질량 유량 관계에 대한 노즐 경우 54개, 정확한 역류 반대칭과 닫힌 밸브 격리와 거부된 상태를 포함한 오리피스 계약, 상대 1e-9까지의 해석적 등엔트로피 해에 대한 단열 용기 블로다운, 배기 용기 극한 T -> gamma*T_supply를 가진 저장조 충전 항등식 dU = cp*T_supply*dm, 질량 상대 1e-14와 에너지 1e-12까지의 압력 균등화를 가진 폐쇄 2체적 보존입니다.

전체 직렬 `dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify`가 캐시된 고정 .NET SDK 10.0.400과 Zig 0.15.2의 Linux x64에서 통과했습니다. **관리형 검사 44/44**(이 변경 전 38), **Unity용 .NET Standard 2.1 어셈블리에 대한 검사 26/26**, **MCP 프로세스 그룹 6/6**, 리플레이 경계 11, 11, 21인 실험 보고서 세 개, **네이티브 Zig 그룹 16/16**, Python 외부 ABI 테스트입니다. 두 Zig 호스트가 실제 공유 라이브러리에 대해 실행되었고, 소스 감사는 `c_source_files: 0`과 `lua_files: 0`을 보고했으며, **기준선 값 176개가 모두 원래 C 바이너리와 정확히 일치**했습니다 (최대 절대 오차 0.0). 로그는 `artifacts/reports/gas-exchange-verify.log`입니다.

이 변경에 대해 Windows와 macOS는 실행되지 않았고, Unity Editor, Play Mode, 렌더링, IL2CPP 검증은 이전과 같이 대기 중입니다. 샘플 매개변수는 `unverified`로 남습니다.

## 2026-09-11: Lua 패키징 정리

남은 LuaInstaller 런처와 쓰이지 않는 패키징 README를 제거했습니다. 런처는 구현된 적 없는 `power_native` 브리지에 의존했고, 활성 빌드나 런타임 호출자가 없었습니다. 원래 경로와 SHA-256 해시는 [마이그레이션 매니페스트](../legacy/native/migration-manifest.json)에 보존되며, 기록된 소스 리비전의 파일과 일치합니다. 과거 설계 문서는 출처를 유지합니다. 그 Lua 제안은 폐기되었습니다.

소스 감사는 이제 C/C++ 소스와 헤더에 더해 Lua 소스, 바이트코드, 패키지를 거부하고 `lua_files: 0`을 보고합니다. 추적되지 않은 임시 `.lua`, `.luau`, `.luac`, `.rockspec`, `.rock`, 대문자 `.LUA` 프로브는 각각 실패 종료 상태와 파일을 가리키는 구조화된 오류를 냈습니다. 그 뒤 깨끗한 트리는 통과했습니다.

전체 직렬 `dotnet run --file tools/Build.cs -- verify`가 Linux x64에서 통과했습니다. **관리형 38/38, .NET Standard 어셈블리 26/26, MCP 6/6, Zig 16/16, Python ABI 검사 6/6**입니다. 두 네이티브 호스트가 실행되었고, 기준선 값 176개가 모두 정확히 일치했습니다. 로그는 `artifacts/reports/lua-removal-verify.log`입니다. Core 거동, 샘플 증거, 라이선스 파일은 바뀌지 않습니다. Unity Editor는 실행되지 않았습니다.

## 2026-09-11: 네이티브 Zig 마이그레이션

소유자가 2026-09-10에 네이티브 언어 마이그레이션을 재개했습니다. **C 구현/테스트/호스트 파일 26개와 헤더 12개**가 모두 Zig로 바뀌었습니다. [마이그레이션 매니페스트](../legacy/native/migration-manifest.json)는 원래 Git 리비전, 파일 경로, SHA-256 해시를 기록합니다. 저장소 소스 인벤토리에 C/C++ 소스나 헤더는 남지 않습니다. 루트 검증 명령이 그 제약을 강제합니다. 라이선스/예외 파일과 샘플 증거는 보존됩니다.

전체 직렬 `dotnet run --file tools/Build.cs -- verify`가 캐시된 고정 .NET SDK 10.0.400과 Zig 0.15.2를 사용해 Linux x64에서 통과했습니다. **관리형 검사 38/38, Unity용 .NET Standard 2.1 어셈블리에 대한 검사 26/26, MCP 프로세스 그룹 6/6, 네이티브 Zig 그룹 16/16, Python 외부 ABI 테스트 6/6**입니다. 네이티브 모음은 안전 검사가 켜진 Debug에서도 그룹 16개를 모두 통과했습니다. 두 Zig 호스트가 실제 공유 라이브러리에 대해 실행되었습니다. 라이브러리는 `pwr_get_api`만 내보내고 미해결 ELF 심볼이 없습니다. **11개 electrothermal 샘플 시각의 값 176개가 이 호스트의 원래 C 바이너리와 정확히 일치**했고, 모델 지문과 채널 계약은 같았습니다. 교차 도구 체인 픽스처 비교는 여전히 명시적 허용 오차를 쓰고, 동일 바이너리 리플레이는 정확히 일치해야 합니다. 보고서는 `artifacts/reports/zig-migration-verify.log`, `native-verification.json`, `native-electrothermal.json`에 있습니다.

ReleaseSafe 라이브러리/호스트 교차 컴파일도 **x86_64 Windows**와 **aarch64 macOS**에서 통과했습니다. 교차 컴파일은 그 시스템의 실행 증거가 아닙니다. 로컬 로그는 `artifacts/reports/zig-cross-windows.log`와 `zig-cross-macos.log`입니다.

GitHub Actions는 이어서 **Linux x64, Windows x64, macOS arm64**에서 실제 검증을 성공적으로 마쳤습니다. 각각 **관리형 38/38, .NET Standard 어셈블리 26/26, MCP 6/6, Zig 16/16, Python ABI 검사 6/6**을 모두 통과했습니다. 두 공유 라이브러리 호스트가 각 플랫폼에서 실행되었습니다. 네이티브 기준선 값 176개가 세 러너 모두에서 정확히 일치했고, 소스 인벤토리에 C/C++ 소스나 헤더는 0개였습니다. 증거: [실행 34549950147](https://github.com/Water-Run/Power/actions/runs/34549950147), 코드 커밋 [`dd3de10`](https://github.com/Water-Run/Power/commit/dd3de10294949c8b2ffb49afc02a9c70b5808c00). Windows 체크아웃은 Zig 파일을 LF로 고정합니다. macOS 검증은 [네이티브 빌드 노트](NATIVE_ZIG.ko.md#build-and-maintenance)에 설명된 더 새로운 Apple SDK 비호환을 피하려고 Zig에 포함된 Darwin 스텁을 사용합니다. 완전한 작업 로그는 로컬 `artifacts/reports/zig-ci-34549950147-{linux,windows,macos}.log`에 유지되고, 실행 메타데이터는 `zig-ci-34549950147.json`에 있습니다. 이후의 문서와 주석 수정은 실행 가능 코드를 바꾸지 않습니다.

네이티브 모음은 이전에 빌드되지 않던 자동 파워트레인 모듈도 추가로 다룹니다. 리플레이, 에너지 회계, 브라운아웃, 트랜잭션 롤백, 그리고 동시 SDK 수명 처리가 포함됩니다. 과거 테스트 진입점 세 개는 검사가 실패해도 조용히 성공을 반환했습니다. 포트는 전파를 고치고, 엔진의 정상 연소, 리미터, 배압 시나리오를 분리합니다. 보존된 방정식과 수정된 실험 설정은 [마이그레이션 노트](NATIVE_ZIG.ko.md)를 참고하세요. 원래 CTest 결과만으로는 그 숨은 실패 때문에 충분하지 않았습니다.

이 마이그레이션은 관리형 엔진/변속기 목표를 완료하지 않고, 차량 교정도 입증하지 않습니다. Unity Editor, Play Mode, 렌더링, Mono, IL2CPP는 실행되지 않았습니다. 모든 샘플 교정은 `unverified`로 남습니다.

## 2026-09-08: 밀폐 실린더 증분

직렬 `tools/Build.cs verify`가 SDK 10.0.400과 runtime 10.0.11의 Linux x64에서 통과했습니다. **관리형 검사 38/38, 실제 .NET Standard 2.1 어셈블리에 대한 검사 26/26, MCP 프로세스 통합 그룹 6/6**입니다. Release 컴파일은 경고와 오류가 0이었습니다. 로그는 `artifacts/reports/cylinder-verify.log`입니다. 실험실 JSON 문서 세 개도 로컬 `jsonschema` 검증기로 게시된 JSON Schema를 통과했습니다.

새 검사는 해석적 슬라이더-크랭크 기하와 도함수, 이상 기체 상태 항등식, 배압이 있을 때와 없을 때의 two-second 보존 실행, 스텝 정밀화에서의 2차 수렴, 역회전, 아주 작은 스텝과 사점, 전기 및 열 컴포넌트가 있는 공유/결합 크랭크, 비선형 실패 롤백, 취소, 분기, 단위, 잘못된 실린더 확장, 정상 상태 스텝/스냅샷의 관리형 할당 영을 다룹니다. 보존된 v1 픽스처는 디코드되고, 원래 선형 지문을 유지하며, v2 내보내기 뒤 동일하게 리플레이됩니다.

GitHub Actions가 **Windows, macOS, Linux**에서 같은 검증을 성공적으로 반복했습니다. 모든 플랫폼에서 38/38, 26/26, 6/6 검사와 경고/오류 0입니다. 증거: [실행 34176008291](https://github.com/Water-Run/Power/actions/runs/34176008291), 코드 커밋 [`6209df2`](https://github.com/Water-Run/Power/commit/6209df22876f9928ddc04a1a32845cd7efe087da). 완전한 작업 로그와 상태 메타데이터는 로컬에 `artifacts/reports/github-actions-34176008291.log`와 `.json`으로 유지됩니다. 이후의 문서 갱신은 실행 가능 코드를 바꾸지 않습니다.

합성 실린더 실험은 최종 KPI를 통과하고, JSON, 자산 재생, 실제 MCP 자식 서버를 통해 경계 21개에서 정확히 리플레이되었습니다. Linux 결과: 지문 `c64b61efdb827680`, 최종 속도 `153.00340249454544 rad/s`, 압력 `118835.36885412445 Pa`, 온도 `315.16234058802814 K`, 최종 에너지 잔차 `8.7464e-10 J`, 최대 샘플 절대 잔차 `8.9570e-10 J`. 전체 보고서: `artifacts/reports/sealed-cylinder.json`. 이 값은 이 밀폐 이상 기체 기준의 수치 증거를 입증하며, 엔진 교정이 아닙니다.

Unity 임포터와 Play 테스트는 이제 실린더 자산과 개략 피스톤 운동을 포함하지만 **실행되지 않았습니다.** Unity Editor, Mono, 렌더링, IL2CPP 증거는 대기 중입니다. 활성 스택은 C#/Unity로 남습니다. 이후의 Zig 재작성 방향은 이 증분에 네이티브 런타임을 도입하지 않습니다.

## 일시 중지 체크포인트: 2026-09-08

소유자가 실린더 증분 뒤 마무리와 개발 일시 중지를 요청했습니다. 실행 가능 소스는 검증된 코드 커밋 `6209df2`에 남아 있습니다. 이후 커밋은 문서만 갱신합니다. 예정된 가스 교환 확장은 적용, 빌드, 게시되지 않았습니다. [재개 노트](NEXT_ENGINE_STEP.ko.md)는 제안된 작업과 구현된 기능을 구분합니다. 이 문서 전용 체크포인트에는 추가 빌드가 필요하지 않았습니다. 명시적 소유자 지시 뒤에만 개발을 재개합니다.

## 과거 기준선: 2026-09-07

환경: 2026-09-07, Linux x64, .NET SDK 10.0.400, runtime .NET 10.0.11. 실행된 결과는 `tools/Build.cs verify` 출력과 생성된 보고서입니다.

그날의 관리형 기준선: 코어, 자산, 에이전트 검사 30/30, 표준 라이브러리 어셈블리 검사 19/19, MCP 프로세스 통합 그룹 5/5가 통과했습니다. Release 빌드는 경고 0과 오류 0을 보고했습니다. 실제 MCP 프로세스가 도구 12개를 발견하고 입력과 출력 스키마를 검사했습니다. 성공과 오류 응답은 필수 출력 필드와 호환되는 텍스트 결과에 대해 검사되었습니다. 원본 로그는 `artifacts/reports/managed-verification.log`입니다.

## 그때 기록된 증거

- Core와 Assets는 `net10.0`과 `netstandard2.1` 모두로 컴파일되었습니다.
- 해석 검사는 일정 토크, RL 응답, 열평형을 다뤘습니다. 스텝을 절반으로 줄여 2차 기계 수렴과 1차 열 수렴을 검사했습니다.
- 양과 음의 비에 대해 일반화 운동량, 감쇠 열, 보존을 검사했습니다. 회생 제동은 음의 전류와 소스 일 감소에 대해 검사되었습니다.
- 입력 거부, 이후 틱 오버플로, 사전 취소, 버퍼 용량 검사는 모두 상태와 호출자 데이터가 부분적으로 수정되지 않음을 확인했습니다.
- 모델 설명 소유권, 병렬 독립 인스턴스, 전체 상태 분기, 틱 단위 대 배치 스텝의 일치를 검사했습니다.
- .NET 스레드 할당 카운터가 입력, 스텝, 스냅샷을 합친 코어 핫 경로의 관리형 할당 0을 측정했습니다. 그 수는 컴파일, 보고서, Unity UI를 제외합니다.
- 자산 인코드와 디코드는 소스, 모델, 이벤트를 유지했습니다. 손상된 다이제스트, 위조된 개수, 잘못된 형식 버전, 잘못된 모델 지문, 추가 바이트는 모두 거부되었습니다.
- 예약 입력은 시각 영, 배치의 끝, 표시 배치 안의 이벤트를 다뤘습니다. 이후의 수치 실패는 전체 배치를 롤백했습니다. 자산 재생은 모든 틱이 입력 변경을 실을 때 관리형 할당 0을 측정했습니다. 취소는 이벤트 커서를 유지했습니다.
- JSON 보고서와 가져온 자산은 20 ms 표시 경계에 떨어지지 않는 이벤트를 포함해 모든 보고서 경계에서 상태 해시와 출력 값을 비교했습니다.
- 같은 물리 검사가 Unity용으로 복사된 실제 .NET Standard 2.1 DLL을 불러 대상 프레임워크를 검사했습니다. 호스트는 여전히 .NET 10이므로, 이것은 Mono나 IL2CPP가 통과했음을 보여 주지 않습니다.
- 에이전트 검사는 구조화된 필드 진단, 필터된 스냅샷, 세션 제한, 동시 개정 충돌, 취소, 부모와 자식 분기 격리, 수명 주기, 간결한 보고서를 다뤘습니다.
- 공식 MCP 클라이언트가 실제 서버 자식 프로세스를 시작하고, 도구 12개 탐색, 입력과 출력 스키마, 오류 복구, 세션 작업, 전체 실험, 자산 내보내기를 마쳤습니다. 파일 다이제스트는 Base64 디코드 뒤 검사되었고, 가져온 재생은 MCP 실험의 최종 상태와 비교되었습니다.

기본 전기—열 실험은 10 seconds 동안 실행되고, 5 seconds에 4 V로 떨어졌다가 6 seconds에 24 V로 돌아옵니다. 배치 크기 두 개가 경계 11개에서 비트 단위로 일치합니다. 전형적인 최종 값은 모터 약 `29.74182442 rad/s`, 부하 `9.91394147 rad/s`, 모터 온도 `302.4760663 K`입니다. 에너지 잔차 임계값은 `1e-5 J`입니다. 리플레이 해시는 같은 바이너리, 런타임, 아키텍처에 대해서만 비교됩니다. 교차 런타임 수치는 허용 오차를 사용합니다.

열교환 실험은 노드 42/77, 외부 입력 없음, 7 ms 스텝을 사용하고 7 seconds 동안 실행됩니다. 배치 크기 두 개가 경계 11개에서 일치합니다. 최종 온도는 후방 오일러 이산 해와 `1e-9 K` 미만으로 다르고, 연속 해석 해와 `0.004 K` 미만으로 다르며, 총 에너지 오차는 `1e-7 J` 미만입니다. 두 보고서는 `artifacts/reports/electrothermal.json`과 `thermal-network.json`입니다.

## 재현

```sh
dotnet run --file tools/Build.cs -- verify
```

이 검사는 Release에서 단언을 실행하는 콘솔 수용 프로그램입니다. 비어 있는 `Debug.Assert` 테스트에 의존하지 않습니다. Unity, Python, 원래 C 라이브러리가 필요하지 않습니다. 네이티브 검증 호스트와 Zig 설치기는 2026-09-19에 같은 .NET 빌드 도구로 옮겨졌습니다 (C# P/Invoke). MCP 프로젝트는 공식 NuGet 패키지를 사용하고, `packages.lock.json`이 해석을 고정합니다.

GitHub Actions가 Windows, macOS, Linux에서 같은 관리형 수용을 마쳤습니다. 각 플랫폼에서 30/30, 19/19, 5/5입니다. 증거는 코드 커밋 [`aea6136`](https://github.com/Water-Run/Power/commit/aea6136bbdcbeaea91d63836d947637e7eac730e)과 [실행 34087686661](https://github.com/Water-Run/Power/actions/runs/34087686661)입니다. `artifacts/reports/github-actions-34087686661.log`와 `.json`은 로컬에 저장되어 있으며 작업 출력과 최종 상태를 담습니다. 캐시 없이, 생성된 어셈블리 없이, 깨끗한 소스 복사본에서 추가 로컬 수용을 실행했습니다. 그 로그는 `github-clean-checkout.log`입니다.

저장소와 CI 증거 링크는 공개입니다. 개발은 2026-09-08에 재개되었습니다. 아래의 더 이른 기록은 각자 검증된 기준선을 가리킵니다.

GPL 공개 업데이트는 실행 가능 소스 내용을 바꾸지 않고 라이선스 고지를 더했습니다. 앞선 커밋과 비교해 소스/빌드 편집 90개가 모두 고지만임을 확인했습니다. 새로운 직렬 검증이 관리형 검사 30/30, Unity용 어셈블리 검사 19/19, MCP 통합 그룹 5/5를 통과했고, 빌드 경고나 오류는 0이었습니다. 로그는 `artifacts/reports/license-verification.log`입니다. 이것은 Unity Editor나 Player 검증 증거를 더하지 않습니다.

## 아직 얻지 못한 증거

이 환경에는 Unity Editor가 설치되어 있지 않습니다. Editor 가져오기, Edit Mode와 Play Mode 테스트, 씬 렌더링 검사, IL2CPP 빌드는 실행되지 않았습니다. 프로젝트, 씬, 테스트, 자동화 진입점은 준비되어 있습니다.

```sh
dotnet run --file tools/Build.cs -- unity-test
```

먼저 `POWER_UNITY_EDITOR`를 설정합니다. Unity 로그와 XML 결과는 `artifacts/unity`로 갑니다. Play 테스트에는 그래픽 편집기를 실행할 수 있는 기계와 유효한 Unity 라이선스가 필요합니다. 작성되었지만 아직 실행되지 않은 테스트는 두 모델 자산의 URP와 어셈블리 가져오기, 재생 일치, 잔여물 없는 반복 시작과 중지, 10-second 기준 실험, 실행 중 열 전용 토폴로지로의 전환, 동적 노드와 입력 목록, 7 ms 틱 스케줄링을 다룹니다. 컨트롤, 테마, 창 크기, 데스크톱 표현은 여전히 사람이 직접 봐야 하고, 세 데스크톱 플랫폼의 Player 빌드는 아직 열려 있습니다.

게시 진입점은 `Power.Studio.Editor.ProjectSetup.BuildPlayer`이며, 선택된 데스크톱 대상과 IL2CPP를 사용합니다. 해당하는 Unity 플랫폼 빌드 모듈이 필요합니다. 빌드되거나 테스트된 Player 패키지는 아직 없습니다.

현재의 모든 매개변수는 합성 실험 매개변수입니다. 완전한 엔진과 변속기, 차량 교정, 배출, 음향, 실시간 예산, 장기 실행은 여전히 각자의 구현과 증거가 필요합니다. 이 검사는 그 작업을 입증하지 않습니다.
