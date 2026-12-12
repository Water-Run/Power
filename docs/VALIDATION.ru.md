# Журнал валидации

[English](VALIDATION.md) · [简体中文](VALIDATION.zh-CN.md) · [Français](VALIDATION.fr.md) · **Русский** · [日本語](VALIDATION.ja.md) · [한국어](VALIDATION.ko.md) · [Deutsch](VALIDATION.de.md) · [Español](VALIDATION.es.md) · [Italiano](VALIDATION.it.md) · [Português](VALIDATION.pt-BR.md)

## 2026-12-12 · Время пребывания топлива в сопле переменного сечения

Через неподвижное сопло топливо течёт в обоих направлениях. Каждая ячейка хранит массу пара и среднее время после входа топлива с любой стороны. [Геометрия и время пребывания](RELAXING_FUEL_NOZZLE.ru.md)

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

## 2026-11-17: Релаксационные топливные насосы и дозирование с замороженной фазой

`compressible_fuel_chamber` может задавать объём резервуара `relaxing_fuel`. Обратимая работа вала сохраняет массовую долю пара; химическая релаксация служит отдельным энергосохраняющим источником. `compressible_fuel_nozzle` соединяет два релаксирующих резервуара при `phase_mode` равном `frozen`, перенося общую массу, массу пара и энтальпию торможения. Физическая игла с катушкой, пружиной и упором регулирует открытие.

Запустите `relaxing-fuel-chamber` или `relaxing-pump-needle`. Наблюдаются объём и работа, фактическая и равновесная доли, фазовая энтропия, `total_vapor_delivered`, запасы портов и глобальная невязка пара. Проверки сравнивают чистофазные адиабаты, независимую квадратуру давления при фиксированной доле, бесконечно малую работу, обратимый цикл и независимое ODE вала с идеальным паром. Отдельно проверяются сгущение связанной релаксации, время источника общих резервуаров, полные балансы, отмена, откат, ветвление, выделения памяти, переносимое воспроизведение и реальный MCP. Числа приведены в доказательствах валидации.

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

Энтропийное соотношение при фиксированной доле задаёт давление и температуру после изменения объёма. Работа включает холодную энергию сжатия жидкости и устойчивые приращения для малых перемещений. Та же дискретная работа определяет момент вала. Каждый глобальный интервал однократно применяет источник каждого узла вокруг консервативного переноса по каналу и замороженному соплу. Интервалы ограничены CFL и долей 0.02 меньшего запаса на портах; допускается не более 4096. Работа и источник разделены. Связанный перенос остаётся первого порядка и требует временного сгущения.

Параметры остаются `unverified`. Оба порта должны иметь одинаковые домен и материал; равновесный проход для релаксирующих портов запрещён. Конечная релаксация в резервуарах не разрешает химию или время пребывания внутри сопла нулевого объёма. Нет скольжения фаз, отрицательного натяжения жидкости, барьера зародышеобразования, распыла, несущего газа или горящего приёмника. Подвижные резервуары перемешаны с нулевой средней скоростью; внутренние ячейки жёсткие и имеют одного владельца. Нужен разреженный идеальный пар вдали от критической области, заявленные положительные давления и температуры, положительная скрытая энтальпия и различные объёмы сосуществования. Начальная доля пара задаётся явно как исследовательская. Численное совпадение не доказывает измеренную калибровку или приёмку Unity.

## 2026-11-17: Фазовая релаксация топлива с конечной скоростью

Узел `relaxing_fuel` имеет независимую массовую долю пара. Жидкость и пар имеют общие давление, температуру и скорость, но химическое равновесие достигается за заданное конечное время. `relaxing_fuel_duct` переносит массу, импульс, полную энергию и массу пара через явные ячейки. Время пребывания определяется геометрией и фактической скоростью.

Запустите `relaxing-fuel-evaporation` или `relaxing-fuel-duct`. Доступны фактическая и равновесная доли, сродство, фазовая энтропия, паровые балансы портов и глобальная невязка. Истории испарения и конденсации разделяют по знаку суммарный перенос источника за принятый шаг, а не микроскопические встречные потоки. Проверяются независимое экспоненциальное решение, производные энтропии, замороженная акустика, жёсткий равновесный предел, временное самосгущение и независимое линейно-акустическое сгущение сетки. Транзакции, переносимое воспроизведение и реальный MCP проверяются отдельно; числа приведены в доказательствах валидации.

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

Консервативные потоки Русанова переносят четыре поля. Каждый глобальный интервал CFL включает половину локального источника, перенос и вторую половину источника. Общий резервуар получает каждый источник один раз независимо от числа каналов. Источник точен для изолированного состояния постоянного объёма; связанный перенос остаётся первого порядка. CFL использует верхнюю границу замороженной скорости звука. Энтропия фазового перехода и канала проверяется раздельно. Выход за границы откатывает весь пакет.

Параметры остаются `unverified`. Задайте `initial_vapor_mass_fraction` в [0,1] и целое время от 1 ns до одного часа. Соблюдайте температурные и положительные барические границы материала. Предполагаются жёсткий горизонтальный канал постоянного сечения, чистая псевдожидкость, нулевое тепловое расширение жидкости и идеальный пар. Нет скольжения фаз, задержки межфазного теплообмена, поверхностного натяжения, распыла и несущего газа. Прямое сопряжение релаксирующего домена с насосом, соплом, подвижной камерой и горящим приёмником ещё предстоит. Сохранение, воспроизведение и сгущение не доказывают достоверность оборудования или приёмку Unity. Используйте разреженный пар вдали от критической области реального флюида; материал должен сохранять положительную скрытую энтальпию и различные удельные объёмы сосуществующих фаз.

## 2026-11-17: Равновесное прохождение топлива через сопло

Установите `phase_mode` компонента `compressible_fuel_nozzle` в `equilibrium` для мгновенного однородного равновесия при прохождении. Жидкость и пар имеют общие давление, температуру и скорость; паросодержание меняется вдоль изоэнтропы. Сопло и конечные резервуары используют одинаковый потенциал сжимаемой жидкости и опорный идеальный пар. `frozen` остаётся отдельным поддерживаемым предположением.

Запустите `equilibrium-flashing-nozzle` или `equilibrium-pump-needle`. `flux_relative_uncertainty` описывает последнюю принятую локальную определяющую границу потока, а не средний расход, поданную массу, временную интеграцию первого порядка или калибровку. Проверки включают независимое обращение насыщения/энтропии, аналитическое запирание газа/жидкости, отдельный плотный глобальный поиск, энергетические и энтропийные тождества и аналитическое уточнение опорожнения пара. Запасы, вал/канал/игла, откат, отмена, ветви, выделения, assets и реальный MCP проверяются отдельно. Числа и старые границы сохранены в доказательствах валидации.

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

Положительный квадрат равновесной скорости звука даёт рост плотности с давлением при фиксированной энтропии. Перепад энтальпии уменьшается. Монотонные множители ограничивают поток на каждом интервале, включая фазовые границы и несколько экстремумов. Метод ветвей и границ возвращает выборочную нижнюю и оставшуюся верхнюю границы с относительной шириной не более 1e-4. Пределы: 512 интервалов в стеке и 8192 разбиения. Калорические разности, поправки округления и монотонные интегральные границы используют до 256 панелей Римана и 80 итераций. Неразрешённый случай отклоняет пакет. Гладкий внутренний максимум звуковой; фазовая граница может быть негладкой.

Параметры остаются `unverified`. Эта равновесная модель предполагает чистую псевдосреду, идеальный пар, отсутствие теплового расширения жидкости и общую скорость. Конечные времена зародышеобразования и релаксации, скольжение, распыл, газ-носитель и приёмник с горением не включены. Численные границы используют заявленные поправки binary64, а не формальное доказательство направленным округлением. Классификацию горла вблизи критического перехода следует читать с границами потока. Измеренная достоверность и фактическая проверка Unity открыты.

## 2026-11-17: Сжимаемые топливные сопла с замороженным составом

`compressible_fuel_nozzle` обеспечивает односторонний поток между конечными резервуарами `compressible_fuel`, включая камеры с приводом от вала. Сжатие жидкости и идеальный пар используют материал резервуара. Явно задайте `phase_mode` как `frozen`: массовое паросодержание фиксировано при прохождении сопла, а резервуары возвращаются к равновесию.

Запустите `compressible-fuel-nozzle` для конечного истечения или `compressible-pump-needle` для канала, вала, одностороннего входа и электромагнитной иглы. Наблюдаемы накопленные масса, энтальпия, кинетическая энергия, тепло стенки, импульс и энтропия. Расход и сила усредняются за полный такт; горло, выход и паросодержание сохраняют последний принятый переход. Проверяются точная работа жидкости, аналитическое запирание газа/жидкости, независимая квадратура, замороженные энтропия и акустическая производная, плотный поиск максимума и уточнение аналитического критического опорожнения. Сохранение, реальное движение, воспроизведение, ветви, откат, отмена, выделения, assets и MCP проверяются отдельно.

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

Консервативные подшаги первого порядка переносят одинаковую массу и энтальпию; кинетическая энергия делится между средой и стенкой. Проверяются состояния и полная энтропия пары. Пределы: 4096 подшагов, 64 деления пополам на кандидат, начальный перенос не больше 0.1 меньшей массы. Закрытие допускает 128 epsilon binary64, умноженных на наибольший модуль упругости или давление; выдаваемые давления не обрезаются. Ошибка откатывает весь пакет. Уменьшите шаг и проверьте запасы, границы, ход иглы и площадь.

Параметры остаются `unverified`. Чистая псевдосреда сочетает идеальный пар и сжимаемую жидкость без теплового расширения. Соблюдайте пределы, включая температуру идеальной струи. Замороженный переход может сохранять перегретую жидкость, но не предсказывает измеренную границу зародышеобразования или метастабильности. Конечная релаксация, скольжение, разрешённый распыл, неконденсируемый газ, приёмник с горением, измеренные карты и фактическая проверка Unity остаются открытыми. Сохранение и воспроизведение не доказывают аппаратную достоверность.

## 2026-10-26: Топливные камеры сжимаемой среды с приводом от вала

`compressible_fuel_chamber` соединяет вращающийся вал с конечным резервуаром `compressible_fuel`. Движение меняет объём, а одна и та же работа давления меняет энергию среды и момент вала. Резервуар связан с `equilibrium_fuel_duct`, включая равновесное вскипание и конденсацию.

Запустите `compressible-fuel-chamber-duct` или `electric-compressible-fuel-duct`. Сопоставляйте массу, объём, давление, температуру, энтропию и долю пара резервуара с состояниями ячеек, моментом, мощностью и работой камеры. Независимы проверки работы жидкости и предела идеального пара, обращение равновесной изоэнтропы и квадратура давления, ОДУ жидкостного вала и уточнение RK4 полудискретных уравнений идеального пара. Сохранение, электрическая/зубчатая/гидравлическая/фрикционная композиция, переносимое воспроизведение, реальный MCP и транзакции без выделений проверяются отдельно. Численные результаты находятся в доказательствах валидации.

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

Подвижный резервуар использует половину переноса, полную работу вала и вторую половину переноса. Перенос остаётся первого порядка с численной диффузией; симметричное расщепление не повышает порядок. Гладкое движение замкнутой жидкости имеет второй порядок. Приращение угла ограничено 0.25 rad за механический интервал. Сохраняются CFL, материальные границы, полный откат, отмена и независимые ветви. Стационарный импульс портов/корпуса отделён от работы давления поршня.

Параметры остаются `unverified`. Это равновесная чистая псевдосреда: сжимаемая жидкость без теплового расширения и идеальный пар, перемешанная камера и жёсткие ячейки. Соблюдайте границы температуры и давления. Камера не разрешает кинетическую энергию среднего движения и не включает автоматический обратный клапан. Конечная скорость зародышеобразования, скольжение, реальная критическая область, измеренная калибровка и фактическая проверка Unity остаются открытыми.

## 2026-10-23: Сжимаемые равновесные топливные каналы

`equilibrium_fuel_duct` переносит массу, импульс и полную энергию через явные ячейки `compressible_fuel`. Жидкость сжимаема, пар идеален; обе фазы имеют общие давление, температуру и скорость. Локальное равновесие допускает конденсацию и вскипание. Два конечных неподвижных резервуара и конечная тепловая стенка замыкают балансы.

Запустите `equilibrium-fuel-condensing-duct` или `equilibrium-fuel-flashing-duct`. Каждая ячейка выдаёт плотность, скорость, долю фазы, скорость звука, температуру и энергию. Наблюдаемы масса и энергия портов, импульс стенки и полные запасы. Независимые проверки охватывают работу сжатия, предел идеального пара, равенство химических потенциалов, соотношения Клапейрона и Гиббса, звук через обращение энтропии, обращение массы и энергии, сохранение и трение с конечной стенкой. Ошибки средних акустических значений уменьшаются на 8, 16 и 24 ячейках. Точное воспроизведение, откат, отмена, ветви, шаги без выделений, переносимые assets и реальный MCP проверяются отдельно; подробности находятся в доказательствах валидации.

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

Консервативный поток Русанова обновляет все грани из одного состояния подшага. Верхняя оценка скорости складывает максимальную абсолютную скорость и акустическую границу материала. Ограничение CFL равно 0.2 минимального объёма портов, делённого на площадь и скорость; допускается до 4096 подшагов на интервал. Перенос и точное локальное затухание от сопротивления расщеплены с первым порядком. Численная диффузия входит в изменение полной энтропии отдельно от тепла трения. Неподвижные границы поглощают импульс без механической работы; входящая кинетическая энергия переходит во внутреннюю энергию конечного резервуара. Недопустимое состояние или уменьшение энтропии сверх округления отклоняет весь пакет. Уменьшите шаг и проверьте границы материала и разрешение сетки.

Параметры остаются `unverified`. Соблюдайте пределы температуры и давления, положительную скрытую энтальпию, раздельные объёмы сосуществования и разреженный пар. Это жёсткий горизонтальный канал постоянного сечения с мгновенным однородным равновесием. Не учитываются конечная скорость зародышеобразования, скольжение фаз, поверхностное натяжение, тяжесть, упругость стенки и реальная критическая область. Диффузия первого порядка размывает фронты; сохранение и воспроизведение не доказывают пространственную точность или соответствие измеренному оборудованию. Проверка в Unity ещё требуется.

## 2026-10-23: Импульс конечной линии жидкого топлива

`fuel_inertial_pipe` соединяет два конечных топливных узла и конечную тепловую стенку. Горизонтальная жёсткая линия имеет собственные массу жидкости, калорическую и кинетическую энергии сверх запасов сосудов. Плотность постоянна, температура переменна при полном смешении. Порты и линия остаются жидкими; квазистатические связи сохраняют отдельную двухфазную модель.

Независимое гармоническое решение с конечной податливостью и отдельная RK4 нелинейного импульса/температур проверяют точность и первый порядок. Проверены тепло, энтропия, реверс, полные балансы, пробные интервалы сцепления, выделения памяти, откат, отмена и ветви. Переносимые assets и реальный MCP проверяют все границы. Это не калибровка оборудования и не фактический Unity.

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

Импульс использует средний расход и принятые конечные давления. Энергия портов и смешение — обратный Эйлер, поэтому порядок всего сопряжения первый. Даже без трения дискретизация давлений превращает часть колебаний в численную теплоту; она не записывается как физическое трение. Энтропия учитывает смешение и дискретизацию. События нулевого расхода сохраняют прямой и обратный перенос отдельно.

Параметры — `unverified`. Действуют материальные температурные/давленческие пределы и жидкая устойчивость с поправкой давления. Ошибка откатывает весь интервал; уменьшите шаг и проверьте истощение, давление и фазу. Не учтены переменная плотность двухфазного потока, кавитация, акустика, тяжесть, подвижная геометрия и тепловые фронты. Предписанное горение не подтверждает подробное химическое равновесие или энтропию реакции.

## 2026-10-20: Опорная модель импульса жидкостного входа

`LiquidColumn` — самостоятельная C#-опора горизонтальной жёсткой трубы с постоянными сечением, равномерной скоростью, плотностью жидкости и температурой. Абсолютные давления портов заданы на локальном интервале. Линейное и квадратичное сопротивления — явные исследовательские параметры. Это не компонент графа; уравнения топливной сети и сопла не меняются.

Независимые решения без потерь, экспонента линейного и гиперболический тангенс квадратичного сопротивления проверяют пределы. Независимая RK4 при переменном давлении проверяет второй порядок с реверсом. На обеих сборках проверены пассивное затухание, стационарность, энергия, неотрицательная энтропия, отказы, неизменяемость и выделения памяти.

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

Параметры остаются `unverified`. Нижнее давление задаёт пользователь как область жидкости; оно не предсказывает давление пара или NPSH. Сжимаемость, акустика, тяжесть, подвижная геометрия, тепловой запас, кавитация, скольжение и релаксация фаз исключены. Двухфазные связи остаются квазистатическими. Фактический Unity и измеренная калибровка проверяются отдельно.

## 2026-10-20: Подача топлива с замороженным паросодержанием в конечный приёмник

Насос топливного домена теперь питает физическую иглу и сопло с замороженным паросодержанием в работающий цилиндр с конечным объёмом жидкости. Полные запасы включают фазовый переход, работу вытеснения, кинетическую энергию и импульс неподвижной стенке.

Независимые пределы Бернулли и идеального газа, отдельная максимизация потока смеси, энергия/энтропия и независимо интегрированная ODE сопла/приёмника проверяют уравнения. Временная сходимость первого порядка. Переносимое воспроизведение, реальный MCP, откат, отмена, независимые ветви и память проверяют интеграцию. Unity Editor/Play/Player/IL2CPP фактически не проверен.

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

Параметры остаются `unverified`. Действуют заданные температуры, положительный газовый объём и разреженный пар. Не учтены местная входная инерция, конечная нуклеация, скольжение фаз, разрешённый распыл, реальная критическая область и измеренная калибровка. Предписанное горение не подтверждает химическое равновесие и энтропию реакции. Далее — вход, зажигание, впуск/выпуск, потери и ECU/TCU.

## 2026-10-20: Фазоразрешающий топливный насос с приводом от вала

Обязательная последовательная проверка пройдена локально на Windows x64/.NET 10.0.12. Новые проверки топливного насоса выполняются для обеих целей сборки. Проверки Standard размещены на .NET 10; фактический Unity Editor/Play/Player/IL2CPP не проверен.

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

Независимые работа/давление жидкости, адиабаты идеального пара и обращение двухфазной энтропии проверяют замыкание. Закрытая жидкостная механика показывает второй порядок; полное фазовое наполнение/подача — первый порядок относительно независимо обращённой RK4-опоры. Недостаточный и полный приток, электропривод, передачи/гидравлика/сцепления, воспроизведение, откат и выделения памяти проверяют интеграцию. Asset v33 хранит геометрию и читает v1-v32. Фактический Unity Editor/Play/Player/IL2CPP не проверен.

Параметры остаются `unverified`. Границы температуры, давления и представимого объёма действуют весь цикл. Приняты несжимаемая жидкость, идеальная псевдокомпонента пара, мгновенное равновесие при общей температуре и нулевое внешнее давление корпуса. Местная инерция/NPSH, критический поток, задержка нуклеации, инерция/гистерезис клапанов, реальные смеси и измеренная калибровка открыты. Подключение форсунки и работа вытеснения/кинетики приёмника ещё отдельны.

- `artifacts/reports/fuel-pump-final-2026-10-20.log`
- `artifacts/reports/fuel-pump-evidence-2026-10-20.json`
- `artifacts/reports/fuel-pump-baseline-2026-10-20.json`
- `artifacts/reports/fuel-pump-schema-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-doc-audit-2026-10-20.json`
- `artifacts/reports/fuel-pump-provenance-audit-2026-10-20.json`
- `tests/Power.Tests/Fixtures/equilibrium-fuel-network-v32.powerasset`
- `artifacts/reports/equilibrium-fuel-pump.json`
- `artifacts/reports/electric-equilibrium-fuel-pump.json`

[Фазоразрешающий топливный насос с приводом от вала](FUEL_CHAMBER_PUMP.ru.md)


## 2026-10-20: Сеть переноса равновесного топлива

Обязательная последовательная проверка пройдена локально на Windows x64/.NET 10.0.12. Новые проверки топливной сети выполняются для обеих целей сборки. Проверки Standard размещены на .NET 10; фактический Unity Editor/Play/Player/IL2CPP не проверен.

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

Лаборатории проверяют выход жидкости в сосуществование, обратный поток, открытие и конечный тепловой/электромеханический обмен. Независимые экспонента жидкостного давления, совместная двухфазная ОДУ массы/энтальпии/тепла, тепловая инверсия и пробный захват сцепления проверяют точность и композицию. Ассеты и фактический MCP сохраняют все значения и хэши. Asset v32 хранит свойства и читает v1-v31. Фактический Unity Editor/Play/Player/IL2CPP не проверен.

Границы материала и представимой деформации стенки определяющей модели сохраняются. Параметры остаются `unverified`. Наполнение насоса и работа вала, подключение форсунки, местная инерция, критическое течение, задержка нуклеации, скольжение и измерения реальных смесей ещё требуют работы. Существующие насосные рампы форсунок пока сохраняют путь отделённой жидкости.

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

[Сеть переноса равновесного топлива](EQUILIBRIUM_FUEL_NETWORK.ru.md)


## 2026-10-20: Эталон податливого объёма топлива

Обязательная последовательная проверка пройдена локально на Windows x64/.NET 10.0.12. Новые проверки определяющей модели выполняются для обеих целей сборки. Проверки Standard размещены на .NET 10; фактический Unity Editor/Play/Player/IL2CPP не проверен.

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

Проверки сравнивают химические потенциалы, наклоны Клапейрона, производные энергии и энтропии и соотношение Гиббса с упругим накоплением. Независимая максимизация энтропии с ограничениями не использует решатель насыщения. Пределы жёсткого сосуда, идеального газа и экстенсивного масштабирования, а также уточнение RK4 конечной ванны дают независимые опоры. Теплообмен сохраняет энергию и сходится с первым порядком при неубывании полной энтропии. Это не подтверждает измеренные свойства топлива или приёмку Unity.

Замыкание податливого сосуда с чистым топливом рассчитывает жидкость, пар и сосуществование с упругим накоплением. Это локальная определяющая модель; насосный и сопловой перенос графа ещё требует интеграции.

- `artifacts/reports/compliant-volume-verify-2026-10-20.log`
- `artifacts/reports/compliant-volume-evidence-2026-10-20.json`
- `artifacts/reports/compliant-volume-baseline-replays-2026-10-20.json`
- `artifacts/reports/compliant-volume-doc-audit-2026-10-20.json`
- `src/Power.Core/CompliantFuelVolume.cs`
- `tests/Power.Tests/CompliantFuelVolumeChecks.cs`

[Эталон податливого объёма топлива](COMPLIANT_FUEL_VOLUME.ru.md)


## 2026-10-20: Равновесие топлива в баке конечного объёма

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Проверки Standard работают на .NET 10; реальная Unity Editor/Play/Player/IL2CPP остаётся непроверенной.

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

`equilibrium-tank-supply` проверяет реверс насоса, топливную вентиляцию и конечную нагретую стенку. `equilibrium-tank-fired-cylinder` связывает такую подачу с двигателем. Проверяются независимый максимум энтропии, химические потенциалы, калорические производные, сходимость ODE, балансы, воспроизведение, откат и аллокации. Asset v31 хранит флаг и читает v1-v30.

- `artifacts/reports/tank-phase-verified-2026-10-20.log`
- `artifacts/reports/tank-phase-evidence-2026-10-20.json`
- `artifacts/reports/tank-phase-baseline-replays-2026-10-20.json`
- `artifacts/reports/tank-phase-schema-audit-2026-10-20.json`
- `artifacts/reports/tank-phase-doc-audit-2026-10-20.json`
- `artifacts/reports/equilibrium-tank-supply.json`
- `artifacts/reports/equilibrium-tank-fired-cylinder.json`
- `tests/Power.Tests/Fixtures/equilibrium-injected-cylinder-v30.powerasset`

Связанные примеры насоса, тепла и вентиляции показывают первый порядок. Обе фазы источника остаются в заданном интервале температур, общая плотность ниже жидкой с запасом округления binary64. Постоянные плотность/газовые свойства, мгновенное равновесие и плоская граница — исследовательские приближения. Реальные смеси, поверхностное натяжение, плеск, конечная кинетика, измеренная калибровка и реальная Unity Editor/Play/Player/IL2CPP не проверены.

[TANK_PHASE_EQUILIBRIUM.ru.md](TANK_PHASE_EQUILIBRIUM.ru.md)

## 2026-10-13: Фазовое равновесие топлива и границы жидкой подачи

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Проверки Standard работают на .NET 10; реальная Unity Editor/Play/Player/IL2CPP остаётся непроверенной.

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

`equilibrium-fuel-cell` демонстрирует конденсацию, испарение при вентиляции и повторную конденсацию. `equilibrium-injected-cylinder` добавляет обратимое равновесие приёмника и запасы подачи в двигатель с вентилируемым баком. Проверены независимый максимум энтропии, аналитические пределы, совместное уточнение ODE, полное воспроизведение, откат и аллокации. Asset v30 хранит свойства и читает v1-v29.

Сравнение допускает лишь округление binary64: `64 * epsilon * max(p, p_sat)`, где `epsilon = 2^-52`. Выдаваемый запас не обрезается. Это проверка объёмного насыщения; местные потери давления и NPSH насоса требуют разрешённой модели потока. Независимые проверки также требуют неубывания полной энтропии при адиабатическом равновесии и теплообмене с конечной стенкой.

- `artifacts/reports/phase-equilibrium-verified-2026-10-13.log`
- `artifacts/reports/phase-equilibrium-evidence-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-baseline-replays-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-doc-audit-2026-10-13.json`
- `artifacts/reports/phase-equilibrium-schema-audit-2026-10-13.json`
- `artifacts/reports/equilibrium-fuel-cell.json`
- `artifacts/reports/equilibrium-injected-cylinder.json`
- `tests/Power.Tests/Fixtures/vented-tank-liquid-cylinder-v29.powerasset`

Параметры `unverified`. Измеренные свойства бензина, многокомпонентная или конечная кинетика фаз, разрешённые вытеснение/распыл и OEM-калибровка не предоставлены. Реальная приёмка Unity Editor/Play/Player/IL2CPP остаётся открытой.

[FUEL_PHASE_EQUILIBRIUM.ru.md](FUEL_PHASE_EQUILIBRIUM.ru.md)

## 2026-10-08: Геометрия бака и конечное газовое пространство

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Проверки Standard работают на .NET 10; реальная Unity Editor/Play/Player/IL2CPP остаётся непроверенной.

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

Примеры `vented-tank-liquid-cylinder` и `vented-tank-needle-cylinder` используют бак 1513, газ 1520 и вход вентиляции 960. Asset v29 хранит геометрию и читает v1-v28. Проходят аналитические работа/производные, независимая сходимость ODE, балансы, portable/MCP воспроизведение, откат и шаг без аллокаций.

- `artifacts/reports/tank-headspace-closure-2026-10-08.log`
- `artifacts/reports/tank-headspace-evidence-2026-10-08.json`
- `artifacts/reports/tank-headspace-doc-audit-2026-10-08.json`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/vented-tank-liquid-cylinder.json`
- `artifacts/reports/vented-tank-needle-cylinder.json`
- `tests/Power.Tests/Fixtures/recirculating-liquid-cylinder-v28.powerasset`

Жёсткий смешанный бак, несжимаемая жидкость и идеальный газ. Плеск/гидростатическая форма, фазовое равновесие, кавитация, измеренные карты насоса/клапанов, OEM калибровка и реальная Unity Editor/Play/Player/IL2CPP остаются открытыми. Параметры `unverified`.

[TANK_HEADSPACE.ru.md](TANK_HEADSPACE.ru.md)

## 2026-10-08: Полное обнаружение лабораторий и компонентов

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Проверки Standard работают на .NET 10; реальная Unity Editor/Play/Player/IL2CPP остаётся непроверенной.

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

CLI `list-labs`, примеры MCP, экспорт Unity и последовательная проверка используют общий каталог. Покрыт каждый источник, каждый объявленный пример проверен через реальный stdio, а компоненты соответствуют полной схеме модели. Все отпечатки лабораторий, хэши источников и каждого выборочного состояния совпадают с базой. Asset v28 и предыдущие читатели не изменены.

Аудит документации охватывает совпадение разделов, единственную строку языков и полные таблицы во всех десяти языках. Каталог и ответ CLI соответствуют `power.laboratory_catalog.v1.schema.json`.

- `artifacts/reports/development-review-baseline-2026-10-08.log`
- `artifacts/reports/development-review-final-2026-10-08.log`
- `artifacts/reports/development-review-baseline-replays-2026-10-08.json`
- `artifacts/reports/development-review-evidence-2026-10-08.json`
- `artifacts/reports/development-review-catalog-2026-10-08.json`

Геометрия/газовое пространство бака, более полное поведение двигателя, координация ECU/TCU, измеренная калибровка и реальная приёмка Unity остаются открытыми. Исследовательские параметры остаются `unverified`.

## 2026-10-05: Отслеживаемый возврат через сброс топлива

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Сборка Standard проверяется на .NET 10; реальная Unity Editor/Play/Player/IL2CPP не проверена.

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

Независимые спад/работа давления, совместное уточнение механики/давления/тепла, доли, пути, внешние границы, replay, rollback и выделения проходят проверки. Кипение или неразрешённый интервал переноса отклоняет всю партию. Геометрия/вентиляция, измеренные клапаны/насосы, кавитация, распыл, OEM-калибровка и реальные Unity Editor/Play/Player/IL2CPP открыты.

[CI 37273231730](https://github.com/Water-Run/Power/actions/runs/37273231730)

[LIQUID_FUEL_RETURN.ru.md](LIQUID_FUEL_RETURN.ru.md)

## 2026-10-05: Конечный бак жидкого топлива

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Сборка Standard проверяется на .NET 10; реальная Unity Editor/Play/Player/IL2CPP не проверена.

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

Масса и тепловая энергия достигают точного нуля; прямой расход/реакция исчезают, а вал сохраняет реальную динамику. Возврат восстанавливает жидкий запас при смешанной температуре рампы. Аналитический мокрый обмен, энергия вала/давления при опустошении, полный rollback и выделения проходят проверки.

Химическая граничная энергия включает несгоревшее топливо в выпуске. Бак переносит топливо внутри; интегрированные проверки сравнивают изменение полного химического запаса плюс выделенное тепло с чистой граничной энергией.

Геометрическая вместимость, вентиляция/газовая полость/плескание, кавитация, измеренные заполнение/КПД/регулирование и разрешённый распыл остаются открытыми. Параметры `unverified`; реальные Unity Editor/Play/Player/IL2CPP и OEM-калибровка не проверены.

Предыдущая ревизия проходит CI Windows, Linux и macOS. Этот запуск не проверяет конечный бак.

`144ac3d5d0f15d0eafefe713996f2b08d8ae3ea4` · [CI 37269218379](https://github.com/Water-Run/Power/actions/runs/37269218379)

[LIQUID_FUEL_TANK.ru.md](LIQUID_FUEL_TANK.ru.md)

## 2026-10-05: Жидкая топливная рампа с насосной подачей

Обязательная последовательная проверка проходит локально на Windows x64/.NET 10.0.12. Сборка Standard проверяется на .NET 10; реальная Unity Editor/Play/Player/IL2CPP не проверена.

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

Шесть физических/транзакционных групп, две группы активов, три интегрированные группы и два реальных MCP-сценария покрывают подачу. Входящая тепловая/химическая энергия суммируется с энергией газовой границы; энергия давления учитывается один раз. KPI использует аналитическую насосную верхнюю границу 920541.8 Pa вместо начального давления.

Источник — явная внешняя граница, а не моделируемый конечный бак. Опустошение бака, эффективность/регулирование насоса, потери линий, кавитация, зависимости свойств от давления и конечный объём распыла ещё открыты. Параметры `unverified`; это не подтверждает OEM-калибровку или реальные Unity Editor/Play/Player/IL2CPP.

Предыдущий checkpoint AT также проходит CI Windows, Linux и macOS на записанной ревизии. Этот запуск не проверяет данные изменения подачи.

`0d5a98583723b39e5a0b7723d06e988ebea1a425` · [CI 37259428892](https://github.com/Water-Run/Power/actions/runs/37259428892)

[PUMP_FED_FUEL.ru.md](PUMP_FED_FUEL.ru.md)

## 2026-10-05: Обратная связь AT и управление давлением

Обязательная последовательная проверка проходит на Windows x64/.NET 10.0.12. Сборка Release без предупреждений и ошибок. Реальная приёмка Unity и новые проверки Linux/macOS остаются неподтверждёнными.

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

8 физических/транзакционных групп охватывают все передачи вперёд и назад, фактические давление/контакт/блокировку, владение клапанами, часы и пределы PI. Ошибки включают потерю питания, заблокированный слив, тайм-аут включения/отпускания, блокировку смены направления и потерю подтверждённого замыкания. 2 группы ресурсов сохраняют типизированные маршруты и отклоняют переподписанное понижение. 3 интеграционные группы и 2 реальных сценария MCP совпадают по каждому скаляру и хешу состояния.

Старт назад и восстановление остаются Applying на 500 ms и подтверждаются до 800 ms в объявленном интервале. Тесты следуют фактическому замыканию, а не фиксированной задержке. Безопасный слив не устраняет физическую блокировку. Граф двигателя/планет/приводов/управления сохраняет 122 состояния при неизменном пределе 128.

Параметры остаются `unverified`. Координация момента ECU, подробные датчики/клапаны, полный набор неисправностей, калибровка OEM и реальная приёмка Editor/Play/Player/IL2CPP не завершены.

[AT_CONTROL.ru.md](AT_CONTROL.ru.md)


## 2026-10-02: общее гидравлическое питание AT и динамический поршневой привод

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально
на Windows x64/.NET 10.0.12: **354/354** управляемых проверок, **273/273**
проверок сборок Standard, размещённых на .NET 10, **37/37** фактических групп MCP,
**16/16** тестов Zig и шесть проверок нативных моделей на C#. Сборка Release сообщает
ноль предупреждений и ошибок. Все **34** лаборатории проходят, и все **176** исходных
базовых значений совпадают точно. Аудиты C/C++/Lua остаются пустыми. Фактическая приёмка Unity и
новая приёмка Linux/macOS остаются непроверенными.

Файлы свидетельств:

- `artifacts/reports/at-actuation-closed-2026-10-02.log`: полный последовательный запуск.
- `artifacts/reports/at-actuation-evidence-2026-10-02.json`: дайджесты журнала, отчёта и исходников,
  состояние давления, хода и контакта, работа насоса и полные границы учёта и энергии.
- `artifacts/reports/at-actuation-schema-audit-2026-10-02.json`: все 34 документа
  проходят проверку jsonschema 4.25.1.
- `artifacts/reports/at-finer-10000.json` и `at-finer-5000.json`: более мелкие связанные
  эталоны со сгоранием, с явно сохранёнными авторскими документами.

Шесть физических и транзакционных групп проверяют неизменяемое обычное понижение графа,
фактическую ёмкость давления, хода и контакта, независимое одновременное уточнение RK4
давления насоса и движения, полный учёт вытеснения, работу насоса и направленную
теплоту, шесть ветвей общего питания, явные ошибки единиц, хода, ссылки и канала,
отмену, поздний откат, независимые ветвления и шаг без выделений.
Тепловая проверка одного исполнительного механизма независимо выводит теплоту сопротивления вала из
работы источника, изменения кинетической энергии вала и работы насоса. Площади спереди и сзади остаются явными;
примеры используют 0.001/0 m2 и поэтому сохраняют передний вытесненный объём в учёте.

Три группы интеграции и два новых фактических сценария MCP сохраняют каждый скаляр
и хеш состояния на **201** границах моментной цепи с пятью ветвями и **87** границах цепи со сгоранием
и шестью ветвями. Отпечатки вспомогательного кода и JSON совпадают. Прежние каналы включения
отсутствуют; давление и движение задают только фактические входы заполнения и слива. Нулевая начальная
ёмкость накладок остаётся нулевой несмотря на команду приложения. Физические блокировки подтверждены
на всех четырёх передних путях вверх и вниз. Блокировка со сгоранием также использует фактическое движение
поршня. И энергия давления, и энергия поршня, возврата, накладок и упора остаются в
полной транзакции и глобальном энергетическом учёте.

Более грубое сравнение конечного состояния при 40/20/10-us было немонотонным: нормированные ошибки
относительно 10 us составили `1.74505e-5` при 40 us и `2.19913e-5` при 20 us. Этот непройденный
критерий не считается успешным результатом сходимости. Более мелкое сравнение **20/10/5-us**
входит в диапазон убывающей ошибки: относительно 5 us нормированный
максимум по восьми выходам двигателя, автомобиля, давления, хода, работы и теплоты убывает
от **2.01463e-5** при 20 us до **6.51409e-6** при 10 us. Все эталонные прогоны выполняют
физические KPI и точный повтор в собственной среде выполнения. Глобальный порядок сходимости и точность OEM
из предписанных гибридных передач не выводятся.

| Итоговая величина | Цепь с пятью ветвями (2 s) | Цепь со сгоранием и шестью ветвями (0.8 s) |
|---|---:|---:|
| Скорость двигателя/источника | 102.2242615437 rad/s | 36.2608726849 rad/s |
| Скорость автомобиля | 8.5186884620 rad/s | 13.5978272568 rad/s |
| Давление магистрали | 1.1963842937 MPa | 1.0666023745 MPa |
| Работа насоса | 117.4226709117 J | 37.6491650676 J |
| Сообщённые состояния | 83 | 106 |
| Максимальный выборочный остаток энергии | `1.64680e-7 J` | `1.29307e-8 J` |
| Максимальный остаток учёта вытеснения | `1.18076e-18 m3` | `2.94767e-19 m3` |
| Максимальный остаток фазы шестерни | `5.68434e-14 rad` | `1.42109e-14 rad` |
| Отпечаток | `f61d582874bd086b` | `4e83efb34de63922` |
| Итоговый хеш | `9307fb49117dad0a` | `70e00a107ef1ca6d` |

Значения SHA-256 исходников —
`119008206e0d1a5372ec399665d30669ac41bbf2f0fbc0c27c56bf3bc90c8f02`
(моментная цепь) и
`9659b282454202857b16ee2dbc0226f30b79549fedab88b4c79f92c6c6e66801`
(со сгоранием). Плотный объект со сгоранием укладывается в существующий предел 128 состояний при 106 состояниях
без удаления состояния двигателя, гидротрансформатора, давления или исполнительного механизма. Существующих записей v24
достаточно; новый формат актива не вводится. Фактический набор MCP из 37 сценариев
остаётся ограничен 300 s, включая эти более крупные связанные объекты.

Параметры и карты остаются `unverified`. Расписания клапанов предписаны;
полная обратная связь AT, координация момента ECU, измеренное поведение гидроблока,
модели уплотнений, кавитации, аэрации и температуры, а также калибровка OEM остаются открытыми.
Подготовленные импорт и воспроизведение Studio не устанавливают фактическую приёмку Editor/Play/Player/
IL2CPP. Полная цель остаётся незавершённой. См.
[AT_HYDRAULIC_ACTUATION.ru.md](AT_HYDRAULIC_ACTUATION.ru.md).

## 2026-10-02: абсолютное вращение сателлитов, орбитальная инерция и четыре физических зацепления

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально
на Windows x64/.NET 10.0.12: **345/345** управляемых проверок, **267/267**
проверок сборок Standard, размещённых на .NET 10, **35/35** фактических групп MCP,
**16/16** тестов Zig и шесть проверок нативных моделей на C#. Сборка Release сообщает
ноль предупреждений и ошибок. Все **32** лаборатории проходят, и все **176** исторических
базовых значений совпадают точно. Аудиты C/C++ и Lua остаются пустыми. Фактическая приёмка Unity
и новая приёмка Linux/macOS остаются непроверенными.

Файлы свидетельств:

- `artifacts/reports/resolved-planets-endpoint-2026-10-02.log`: полный последовательный запуск.
- `artifacts/reports/resolved-planets-evidence-2026-10-02.json`: дайджесты журнала, отчёта и исходников,
  геометрия, энергии вращения и орбиты, остатки и численная диагностика.
- `artifacts/reports/resolved-planets-schema-audit-2026-10-02.json`: 32 корректных
  документа и восемь некорректных случаев зацепления водила, отклонённых jsonschema 4.25.1.
- `artifacts/reports/resolved-planet-failure-2026-10-02.json` и
  `resolved-planet-refinement-failure-2026-10-02.json`: сохранённые трассы до исправления.

Восемь физических и транзакционных групп проверяют знаковые отношения относительно водила,
независимые матрицы масс в пространстве ускорений, жёсткую делительную геометрию, агрегирование
массы и вращения по сателлитам и орбитальную инерцию, все четыре приведённые
инерции переднего и заднего хода, момент импульса, нулевую суммарную мощность реакций зацепления,
импульс и теплоту захвата водила, нагруженную повышающую передачу длительностью 20-second, ошибки единиц, упаковки и ссылок,
отмену, поздний откат, ветвления и шаг и обратное чтение без выделений.
Две переносимые группы сохраняют полные знаковые отношения, водила и хранение вращения,
отклоняют некорректные записи и повторно запечатанные по дайджесту понижения до v23 и повторяют
подлинный редуцированный граф v23. Его SHA-256 —
`f2bd390e8ecf013e5843ed3352ccf2a2828133b541fc61d7927995f8ac1dc2e2`;
отпечаток `63d28eb32bc4cfb2`, и повтор после обновления на каждой границе остаётся целым.

Начальный прогон моментной цепи остановился после **1.4033 s**. Остаток скорости большого солнца и внешнего сателлита
составил `1.2406076e-11 rad/s`, рядом с неизменной
границей `1.2406654e-11 rad/s`; ошибка фазы была нулевой, а остаток энергии —
`5.26143e-10 J`. Одно только относительное уточнение Шура отложило остановку до **1.4494 s**.
Свободное решение в средней точке теперь обеспечивает `G v_next=0` через
`v_next=2 v_mid-v_old`, а не повторно отражает предшествующую ошибку округления.
При точно совместимых прежних состояниях это обычное нулевое ограничение в средней точке.
Все изменения используют фактические множители силового отклика, которые накапливаются в средние
реакции. Три ограниченных относительных уточнения улучшают малые силовые отклики;
временная память принадлежит симуляции или локальна конструктору, а скомпилированные факторы остаются
неизменяемыми. Существующие графы сохраняют прежнее поведение проекции и повтора.
Допуск по инерции или по скорости и фазе не уменьшали и не увеличивали, чтобы случай прошёл.

Три группы интеграции и два новых фактических сценария MCP совпадают по каждому скаляру
и хешу состояния на **201** границах моментной цепи и **87** границах цепи со сгоранием и гидротрансформатором.
Отпечатки вспомогательного кода и плоского JSON совпадают. Абсолютное внутреннее и внешнее вращение, хранение
орбиты водила, все реакции зацепления и полные тепловые
учёты трения и гидротрансформатора остаются наблюдаемыми. Ревизии агента, отмена, исправление недопустимого отношения
и независимые ветвления в нейтрали остаются покрытыми.

| Итоговая величина | Моментная цепь (2 s) | Цепь со сгоранием (0.8 s) |
|---|---:|---:|
| Скорость двигателя/источника | 117.3118882900 rad/s | 40.9899766814 rad/s |
| Скорость автомобиля | 9.7759906908 rad/s | 15.3712412555 rad/s |
| Абсолютная скорость внутреннего сателлита | -469.2475531599 rad/s | -204.9498834069 rad/s |
| Абсолютная скорость внешнего сателлита | 156.4158510533 rad/s | 122.9699300441 rad/s |
| Энергия вращения сателлитов | 23.3037873338 J | 12.2863030022 J |
| Орбитальная энергия сателлитов | Почти ноль при удерживаемом водиле | 15.4891426738 J |
| Сообщённые состояния | 27 | 41 |
| Максимальный выборочный остаток энергии | `4.01224e-9 J` | `3.00179e-9 J` |
| Максимальный остаток фазы шестерни | `1.13687e-13 rad` | `2.84217e-14 rad` |
| Максимальный остаток скорости шестерни | `3.97904e-13 rad/s` | `2.27374e-13 rad/s` |
| Отпечаток | `d3010be4b33fdbaf` | `faf9384667ece88d` |
| Итоговый хеш | `8e1da00bda34941b` | `e606196f7b345c99` |

Цепь со сгоранием сжигает **38.0629762199 mg** и выделяет **1674.7709536768 J**.
Относительно эталона конечного состояния 12.5-us нормированная максимальная ошибка по
скоростям двигателя, автомобиля и сателлитов и выходам работы и теплоты убывает от `1.13450e-6`
при 50 us до `1.04173e-6` при 25 us. Это ограниченное уточнение через предписанные
гибридные передачи; глобальный порядок сходимости не заявляется.

Заявленные три синхронные пары используют радиус короны **0.1 m**, массы внутреннего и внешнего
сателлита **0.3/1 kg** и инерции вращения **0.000015/0.0005 kg m2**.
Конструкция водила **0.03 kg m2** получает явную орбитальную инерцию
**0.0184375 kg m2**. Значения SHA-256 исходников —
`c45d90282097303da44c9405eb6945637b578db84617f0b749efc58ed879f0a5`
(момент) и
`e71d9ea4755826b1dcd916fd0157827b2e845dd48506e32f6291674d56f315f3`
(со сгоранием). Геометрия, массы и карты остаются `unverified`. Жёсткие синхронные зацепления
не устанавливают производственное распределение нагрузки, податливость зубьев, смазку и потери,
полную гидравлику и управление AT, идентичность OEM или калиброванное поведение автомобиля.
Подготовленные случаи Studio включают все три порта зацепления водила; они не устанавливают
фактические результаты Editor/Play/Player/IL2CPP. См. [RESOLVED_PLANETS.ru.md](RESOLVED_PLANETS.ru.md).

## 2026-10-02: составные пути Ravigneaux и композиция гидротрансформатора со сгоранием

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально
на Windows x64 с .NET 10.0.12: **332/332** управляемых проверок, **257/257**
проверок сборок Standard, размещённых на .NET 10, **33/33** фактических групп MCP,
**16/16** тестов Zig и шесть проверок нативных моделей на C#. Сборка Release сообщает
ноль предупреждений и ошибок. Все **176** исходных базовых значений совпадают точно;
описи исходников C/C++ и Lua остаются пустыми. Все **30** лабораторий проходят.
Фактическая приёмка Unity и новая приёмка Linux/macOS остаются непроверенными.

Файлы свидетельств:

- `artifacts/reports/ravigneaux-confirmed-2026-10-02.log`: полный последовательный запуск.
- `artifacts/reports/ravigneaux-evidence-2026-10-02.json`: дайджесты журнала, исходников и отчёта,
  границы состояния, численные учёты и заявленные ограничения.
- `artifacts/reports/ravigneaux-schema-audit-2026-10-02.json`: все 30 документов
  проходят jsonschema 4.25.1; восемь некорректных случаев топологии отклоняются.
- `artifacts/reports/ravigneaux-phase-failure-2026-10-02.json`: изолированная
  диагностика до компенсации координат.

Шесть физических и транзакционных групп проверяют независимо редуцированную свободную матрицу масс 2x2,
все четыре приведённые инерции переднего и заднего хода, реакции звеньев и
нулевую суммарную мощность реакций шестерён, импульс и теплоту захвата тормозом водила, длительную нагруженную
повышающую передачу, некорректные единицы, геометрию и порты, отмену, поздний откат,
независимые ветвления и шаг и обратное чтение без выделений. Две переносимые группы
проверяют полные записи водила, типизированные счётчики, повторяющиеся ссылки и отклонение
подделанного понижения до v22. SHA-256 подлинной фикстуры управляемого DCT версии v22 —
`db90df5fa9ca90067341abdcaf8c3a4a38316794a4b3c8ecc7c89a852375c24e`;
отпечаток `72122eae163df98e`, и точный повтор после обновления остаётся целым.

Длительная нагруженная повышающая передача сначала остановилась после последней зафиксированной границы **2.9668 s**.
Остаток фазы двойного сателлита составил `-8.27754e-10 rad`, рядом с
границей `8.27906e-10 rad`, тогда как остаток скорости был `-1.77991e-12 rad/s` при
`5.21235e-11 rad/s`. Составные модели теперь используют транзакционное компенсированное
накопление координат. Та же аналитическая проверка нагрузки длительностью **20-second** проходит без увеличения
допусков фазы и скорости и без проекции положений. Состояние коррекции копируется, хешируется
и откатывается с каждым интервалом; прежние модели без составной передачи сохраняют
существующее поведение интегрирования и хеша.

Три группы интеграции и два фактических сценария MCP сохраняют каждый выход и
хеш состояния на **201** границах моментной цепи и **87** границах цепи со сгоранием и гидротрансформатором.
Пять фрикционных элементов физически исполняют предписанные передние передачи вверх и вниз;
принятие команды не считается завершённой блокировкой. Тепловое накопление совпадает с
суммой всей направленной теплоты сцеплений и гидротрансформатора. Проверки ревизий, отмена, отклонение
входа за пределами границ и независимые ветвления в нейтрали остаются покрытыми.

| Итоговая величина | Моментная цепь (2 s) | Цепь с гидротрансформатором со сгоранием (0.8 s) |
|---|---:|---:|
| Скорость входа/двигателя | 119.6764605858 rad/s | 42.4589002302 rad/s |
| Скорость автомобиля | 9.9730383821 rad/s | 15.9220875863 rad/s |
| Сообщённые состояния | 21 | 35 |
| Теплота трения в пяти диапазонных элементах | 546.0473656082 J | 117.6775595348 J |
| Максимальный выборочный остаток энергии | `1.87947e-9 J` | `1.96445e-9 J` |
| Максимальный остаток фазы шестерни | `3.19744e-14 rad` | `1.06581e-14 rad` |
| Максимальная разница теплового учёта | `1.52568e-10 J` | `2.41471e-9 J` |
| Отпечаток | `63d28eb32bc4cfb2` | `7c207499d9050fc6` |
| Итоговый хеш | `4eb3c05eeef034c6` | `0cbed5442969c06f` |

Цепь со сгоранием сжигает **37.7116554560 mg**, выделяет **1659.3128400630 J**,
рассеивает **66.4214778376 J** в гидротрансформаторе и **125.9622150447 J** в
блокировке. Относительно эталона конечного состояния 12.5-us нормированная максимальная
ошибка по скорости двигателя и автомобиля и трём выходам работы и теплоты убывает от
`9.92882e-7` при 50 us до `7.19762e-7` при 25 us. Это ограниченное уточнение
через предписанные гибридные события, а не заявленный глобальный порядок сходимости.

Значения SHA-256 исходников —
`8063388dbd341fd16b05ab971f6c2cc23d87ebfee3681da9d1ffcf95fffa52a0`
(моментная цепь) и
`55587bff2a2e5f33c6e876ed0d539615cfee1daf938d72dc4946c39a36a74d44`
(цепь со сгоранием). Исследовательские параметры и карты остаются `unverified`. Внутреннее
вращение сателлитов, подробные потери шестерён, гидравлика и управление AT, координация ECU,
точная топология OEM и измеренные образцы остаются открытыми. Тесты импорта и воспроизведения Unity
подготовлены как отдельные ресурсные случаи, включая исправленные прежние ошибки числа
аргументов; из управляемого прогона не выводится результат Editor/Play или IL2CPP.
См. [RAVIGNEAUX_TRANSMISSION.ru.md](RAVIGNEAUX_TRANSMISSION.ru.md).

## 2026-10-01: дискретная синхронизация DCT, поэтапная передача и совмещённое управление со сгоранием

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально
на Windows x64 с SDK 10.0.401/runtime 10.0.12: **321/321** управляемых проверок,
**249/249** проверок сборок Standard, размещённых на .NET 10, **31/31** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Сборка Release сообщает ноль
предупреждений и ошибок. Все **176** исторических базовых значений совпадают точно, и
аудит C/C++/Lua пуст. Фактическая приёмка Unity и новая приёмка Linux/macOS не проверены.

Файлы свидетельств:

- `artifacts/reports/tcu-final-2026-10-01.log` — полный последовательный запуск.
- `artifacts/reports/tcu-evidence-2026-10-01.json` — объём, дайджесты журнала и исходников,
  фактические передача, неисправность и фаза, границы состояния, остатки фазы и энергии.
- `artifacts/reports/tcu-schema-audit-2026-10-01.json` — все **28** лабораторий
  проходят jsonschema 4.25.1; **10** некорректных случаев контроллера отклоняются.
- `artifacts/reports/controlled-dual-clutch.json` и
  `artifacts/reports/controlled-fired-dual-clutch.json` — полные отчёты.

Восемь физических и управляющих групп проверяют все семь подтверждённых путей, предвыбор
без нагрузки, поэтапную исключительную передачу тяги, знаковый задний ход, блокировку
направления движения, таймаут синхронизации, устойчивую потерю подтверждённой блокировки, восстановление
в нейтраль и к новой цели, интегральные проверки статического, немедленного и планового входа, владение десятью каналами,
целочисленную выборку, неизменяемые маршруты, отмену и поздний откат, ветвления и ноль
выделений. Управляемый прогон длительностью 20-second проверяет строгое сохранение фазы шестерни
и энергию. Исходы контроллера остаются наблюдаемыми неисправностями; их молча не
считают успешным переключением или численным отказом.

Длительная нагруженная синхронизация сначала обнаружила накопленную ошибку округления координат при
3.7688 s. Остаток скорости шестерни был в своей границе, тогда как нормированная ошибка фазы
`-3.2883917811e-10` незначительно превысила существующую границу `3.2882809435e-10`.
Новые управляемые модели теперь накапливают координаты по скорости в средней точке с
транзакционной компенсированной коррекцией. Строгие допуски не увеличивали, и
положение состояния не проецировали на выбранное отношение. Прежние модели сохраняют
предшествующее поведение интегрирования и хеша; новая компенсация копируется, хешируется и откатывается
с каждым фактическим и пробным интервалом.

Явная граница сообщаемых состояний — **128**. Пределы узлов и компонентов остаются
**32/64**; последовательное поведение сборки и тестов не изменилось. Модель с 32 роторами и 64 состояниями RL
компилируется и шагает ровно при 128 сообщённых состояниях. Модели с большим учётом газа, плёнки,
впрыска и контроллера отклоняются по ёмкости. Полная композиция со сгоранием, DCT и контроллером
теперь умещается в 70 состояниях, а не за счёт отбрасывания состояния двигателя и управления, чтобы
уложиться в прежний предел. Это не устанавливает производительность sparse/Burst или Unity.

Две переносимые группы проверяют маршруты, периоды, рампы, допуски, владение v22 и
историю неисправностей и повтора, ограниченные типизированные счётчики, неверные ссылки и единицы, отсутствующие записи
и подделанные понижения до v21. SHA-256 подлинной фикстуры графа v21 —
`706618f7d32a5ef4b8a18ca801d2c3ba0b293eac03b584d88d584e9290a38437`;
отпечаток `7466a75b99fbfd78`, и повтор после обновления в той же среде выполнения остаётся целым.
Более ранние фикстуры и физические отпечатки сохранены как свидетельства регрессии.

Три группы интеграции и два фактических сценария MCP проверяют выборочное состояние,
целочисленный запрос, пригодные к действию указания по принадлежащему каналу, ревизии, отменённые и неудачные
пакеты и независимые ветвления команд передачи. Все **421** границ управляемой цепи и
**83** границ управляемой цепи со сгоранием в отчёте, переносимом активе и MCP совпадают точно.

| Итоговая величина | Управляемая цепь (4.2 s) | Управляемая цепь со сгоранием (0.8 s) |
|---|---:|---:|
| Запрошенная / подтверждённая передача | 1 / 1 | 3 / 3 |
| Фаза переключения / неисправность | Driving / None | Driving / None |
| Скорость двигателя | 197.0169047878 rad/s | 51.7225290420 rad/s |
| Скорость ротора автомобиля | 12.6455009492 rad/s | 7.6456066581 rad/s |
| Сообщённые состояния | 64 | 70 |
| Максимальный выборочный остаток энергии | `1.18562e-8 J` | `1.19940e-9 J` |
| Максимальная сообщённая ошибка фазы шестерни | `7.16227e-14 rad` | `7.10543e-15 rad` |
| Отпечаток | `72122eae163df98e` | `1d2b1a0c1eabf259` |
| Итоговый хеш | `ef2843acbb273e6d` | `b50dea693d6af82a` |

Итоговая нагруженная передача вниз и последующий предвыбор без нагрузки наблюдаются
через физическое подтверждение при 4.2 s. При 4.0 s прежнее подтверждение было
временно нарушено реальным проскальзыванием селектора и тяги, поэтому фактическая передача корректно
сообщила ноль, а не предполагаемое завершение. Комбинация со сгоранием сжигает
**37.2949777641 mg** и выделяет **1640.9790216183 J**.

Значения SHA-256 исходников —
`f15629d3fc8d8915f5884f77603458053c83e7835cf34d434fa607d85442bc87`
(управляемая) и
`c3a6d491fd614d526a99831d7dfdc4285bca3c10a57ac811959023cfb9e40d5b`
(управляемая со сгоранием). Все параметры остаются `unverified`. Этот контроллер намеренно
использует передачу с разрывом момента; полное смешивание момента ECU, датчики и исполнительные механизмы,
механизмы кулачковой муфты и блокирующего кольца, полный набор неисправностей, AT, измеренные целевые силовые агрегаты
и фактический Unity остаются открытыми. См. [DCT_CONTROL.ru.md](DCT_CONTROL.ru.md).

## 2026-10-01: силовые пути двойного сцепления с семью передними передачами и задним ходом

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально
на Windows x64 с SDK 10.0.401/runtime 10.0.12: **308/308** управляемых проверок,
**239/239** проверок сборок Standard, размещённых на .NET 10, **29/29** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Сборка Release не имеет предупреждений и ошибок.
Все **176** исторических базовых значений совпадают точно; аудит C/C++/Lua пуст.
Фактическая приёмка Unity и новая приёмка Linux/macOS остаются непроверенными.

Файлы свидетельств:

- `artifacts/reports/dct-final-2026-10-01.log` — полная последовательная проверка.
- `artifacts/reports/dct-evidence-2026-10-01.json` — объём, дайджесты, граф и повтор,
  итоговые величины и измеренное уточнение.
- `artifacts/reports/dct-schema-audit-2026-10-01.json` — все **26** лабораторий
  проходят существующий структурный контракт jsonschema 4.25.1.
- `artifacts/reports/dual-clutch-transmission.json` и
  `artifacts/reports/fired-dual-clutch.json` — полные отчёты экспериментов.

Шесть физических групп проверяют обычный граф с четырнадцатью внутренними роторами,
двенадцатью постоянными шестернями и десятью фрикционными сцеплениями, устойчивые привязки, принадлежащие вызывающему,
семь передних путей и знаковый задний ход, три ветви главной передачи и неизменяемые
параметры. Независимые эталоны приведённой инерции и постоянного момента покрывают каждый
выбранный путь с предвыбором неактивного пути и без него. Независимые проверки проекции захвата
в двух координатах проверяют импульс синхронизации, итоговые скорости и теплоту.
Полные ветвления, отмена, поздний откат, контракты ёмкости, единиц, ID и выбора
и нулевое управляемое выделение для успешного шага и обратного чтения проходят.

Полный моментный сценарий обнаружил отказ передачи с шестой на седьмую сразу
после размыкания старого сцепления. Коррелированные блокировки, приведённые через шестерни, исчерпали бюджет скалярной
проекции. Нормированный заранее выделенный линейный запасной путь Шура теперь решает
независимые блокировки после исчерпания этого бюджета, с теми же статическими пределами,
ограниченным освобождением активного множества и проверками остатка и пассивной теплоты. Сингулярные и нелинейные
случаи сохраняют существующие пределы. Прямое независимое ускорение шестой и седьмой
и прежде отказывавшая передача служат свидетельством регрессии; прежняя физика и
подлинные траектории активов остаются проверенными. Увеличение предела итераций или
принятие неудачного остатка не применялось.

Три группы интеграции проверяют тождество отпечатков сборки и JSON, трогание,
предвыбор, все передние передачи вверх и вниз, направление теплоты, структурированную диагностику,
ревизии и отмену и независимые ветвления селектора. Обе лаборатории повторяются
через переносимые активы и фактический дочерний сервер MCP. Все **281** границ моментной лаборатории
и **83** границ лаборатории со сгоранием в отчёте, переносимом активе и MCP совпадают точно.

Моментный сценарий достигает каждого заявленного эффективного отношения после передачи:

| Передняя передача | Проверенное отношение скоростей двигателя и автомобиля |
|---|---:|
| 1 | 15.58 |
| 2 | 9.43 |
| 3 | 6.765 |
| 4 | 5.166 |
| 5 | 3.774 |
| 6 | 3.182 |
| 7 | 2.664 |

Это заявленные исследовательские редукции, а не измерения OEM. Знак заднего хода и
предвыбранная приведённая инерция имеют независимые свидетельства постоянной нагрузки; дорожный
сценарий не заявляет включение заднего хода на движущемся автомобиле.

| Итоговая величина | Моментный DCT (2.8 s) | DCT со сгоранием (0.8 s) |
|---|---:|---:|
| Скорость двигателя | 161.3549080416 rad/s | 53.8218438613 rad/s |
| Скорость ротора автомобиля | 10.3565409526 rad/s | 7.9559266609 rad/s |
| Суммарная теплота сцепления и синхронизации | 870.3601867183 J | 224.4917038405 J |
| Тепловой узел | 300.8703601867 K | 351.7212768995 K |
| Максимальный выборочный остаток энергии | `5.22732e-9 J` | `1.23919e-9 J` |
| Число сообщённых состояний | 55 | 61 |
| Отпечаток модели | `7466a75b99fbfd78` | `b7216a2ed8c88dc3` |
| Итоговый хеш | `c8932376afe516c6` | `35b434aca827c3a6` |

Пример со сгоранием сжигает **39.1255750233 mg** и выделяет **1721.5253010267 J**.
Его полный граф семи передних передач и заднего хода ведёт плановую передачу 1-to-2-to-3 в
текущем ограниченном бюджете состояний. Относительно эталона 12.5-microsecond максимальные
масштабированные итоговые разности скоростей двигателя и автомобиля, работы источника и выбранных
теплот сцепления составляют **4.9008455434e-6** при 50 microseconds и **4.3731765238e-6** при
25 microseconds. Ошибка убывает умеренно; само по себе это не устанавливает равномерный
порядок гибридных событий или полную асимптотическую сходимость. Независимые эталоны шестерён и сцеплений
и сохранение остаются отдельными свидетельствами.

Значения SHA-256 исходников —
`f5db9f0a9f3a0585eff261d71285e4a390c099ec1a3bec27d1b9194beb311294`
(момент) и
`0dfc3ed92930b649c8312043625789a4a4394811fed9e0c88a615a18a6b07473`
(со сгоранием). Существующие виды компонентов, единицы, формат актива и прежние читатели сохранены.
Все параметры остаются `unverified`; это исследовательское расположение цепи не является
калиброванным DQ200. Фрикционные селекторы не завершают привод кулачковой муфты и блокирующего кольца,
а предписанные расписания не реализуют полную координацию момента TCU/ECU.
Полная AT, измеренные потери и привод, полные целевые силовые агрегаты и фактический Unity
остаются открытыми. См. [DUAL_CLUTCH_TRANSMISSION.ru.md](DUAL_CLUTCH_TRANSMISSION.ru.md).

## 2026-10-01: ограниченный повтор закрытия и компенсация отсечки по физическим тикам

Последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит локально на Windows
x64 с SDK 10.0.401/runtime 10.0.12: **299/299** управляемых проверок, **233/233**
проверок сборок Standard, размещённых на .NET 10, **27/27** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Сборка Release не имеет предупреждений и ошибок.
Все **176** исторических численных значений совпадают точно; аудит исходников C/C++/Lua
остаётся пустым. Фактический Unity и новый CI Linux/macOS не проверены.

Файлы свидетельств:

- `artifacts/reports/closure-final-2026-10-01.log` — полная последовательная проверка.
- `artifacts/reports/closure-evidence-2026-10-01.json` — машиночитаемый объём,
  дайджесты исходников и журнала, отпечатки повтора, свидетельства слежения и горизонта.
- `artifacts/reports/closure-schema-audit-2026-10-01.json` — все **24** документа лабораторий
  проходят jsonschema 4.25.1; **6** некорректных случаев горизонта отклоняются.
- `artifacts/reports/closure-compensated-cylinder.json` — эксперимент со сгоранием.

Пять групп Core проверяют точный независимый ручной повтор при нулевом напряжении, неизменные
зафиксированные значения, хеш и время, улучшенную фактическую подачу, память отсечки, уточнение
горизонта, выравнивание, бюджет и неизменяемость, отмену чтения и пакета, поздний
отказ, независимые ветвления, нулевое управляемое выделение для прогнозов и активного
предиктивного шага и полные пробные истории сцепления. Каждый кандидат
использует отдельное заранее выделенное состояние и обычные уравнения объекта; предсказанное топливо
не добавляется в реальный учёт. Отключённые предсказания сохраняют прежние отпечатки и
хеши. Отмена или недопустимое предсказание отклоняет весь реальный пакет.

При 1 ms изолированный эталон прогнозирует около **2.9894117019 mg** дополнительного топлива
при немедленном снятии напряжения, и его отдельный ручной повтор закрытия согласуется
с заявленным допуском сравнения `1e-15 kg`. Прогноз при удерживаемом входе
отличен от фактических будущих событий или измеренного поведения устройства.

Слежение на конечном горизонте сохраняет поздний отскок от седла:

| Горизонт предсказания | Фактически поставленное топливо для запроса 8-mg |
|---|---:|
| 8 ms | 8.2537740284 mg |
| 12 ms | 8.0606880453 mg |
| 20 ms | 8.0101785078 mg |
| 30 ms | 8.0101785078 mg |

Предшествующая обратная связь включения и выключения поставляет **9.8939438959 mg**. С прогнозом 20-ms
и отсечкой по физическим тикам относительная ошибка падает с **23.6743%** до **0.12723%**,
примерно в **186** раз меньше в этом синтетическом эталоне. Решения 20/30-ms
совпадают, тогда как 8 ms обрезает существенный хвост. Это ограниченное свидетельство слежения
на основе модели, а не калиброванная точность форсунки. Шаг по времени электрики и контакта и
уточнение контроллера и горизонта остаются отдельными средствами приёмки.

Две переносимые группы проверяют повтор горизонта и отсечки v21, точное перекодирование, некорректные
горизонты привода и отклонение подделанного понижения до v20. Подлинная фикстура v20 с SHA-256
`4d87e996d92a50508cfcffac610551b84220f2b3055f5b104c8ec7ec64ca9a2e`
сохраняет отпечаток `3fa813ff44b95a79` и повтор после обновления в той же среде выполнения. Более старые
фикстуры и траектории идеальной модели и модели включения и выключения остаются свидетельствами регрессии.

Три группы интеграции и фактический дочерний сервер MCP проверяют горизонты модели,
наблюдаемые величины предсказания, принадлежащее напряжение, пригодные к действию ошибки, ревизии, отмену,
независимые ветвления и полные учёты источника, фазы и энергии. Все **65** границ
отчёта, переносимого актива и MCP со сгоранием совпадают. На границе 0.6-s:

| Величина | Значение |
|---|---:|
| Поставленная и испарившаяся жидкость | 28.0021908833 mg |
| Давление рейки | 725.327490978 kPa |
| Оставшаяся жидкая плёнка | 0 mg |
| Сгоревший пар | 27.9775490263 mg |
| Теплота реакции | 1231.0121571575 J |
| Последняя запрошенная / поставленная доза цикла | 12 mg / 12.0346025230 mg |
| Последнее выбранное предсказание закрытия | 2.7431038678 mg |
| Длина предсказания | 2000 physical ticks |
| Защёлка отсечки / ожидающие тики отсечки | 1 / 0 |
| Максимальный выборочный абсолютный остаток энергии | `1.51078e-8 J` |
| Максимальный выборочный абсолютный остаток массы | `4.06576e-18 kg` |
| Максимальный выборочный абсолютный остаток топлива | `8.97855e-20 kg` |

Отпечаток — `ddefea6d870e7e75`; итоговый хеш — `b8edcd36b58805b6`; SHA-256 исходника модели —
`106bde4e86ccb10cd214d1372cff300c09f277c88ee8811d2d9a144d72ca8326`.
Живая команда следующего цикла остаётся 4 mg; предсказание и измеренная подача
сообщаются отдельно от этой команды.

Прогнозы удерживают прочие команды исполнительных механизмов, игнорируют будущие внешние входные события,
соблюдают конечный целочисленный горизонт и требуют монотонной локальной скобки отсечки.
Эти допущения и непроверенные физические параметры ограничивают это свидетельство.
Полные ECU/TCU, пополнение рейки, уточнение магнитного, электронного и жидкостного поведения, фактический Unity и
приёмка калиброванного силового агрегата остаются открытыми. См.
[CLOSURE_PREDICTION.ru.md](CLOSURE_PREDICTION.ru.md).

## 2026-10-01: электромагнитная игла и дискретная обратная связь по подаче

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит
локально на Windows x64 с SDK 10.0.401/runtime 10.0.12: **289/289** управляемых
проверок, **226/226** проверок сборок Standard на .NET 10, **26/26** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Компиляция Release не имеет
предупреждений и ошибок. Все **176** исторических численных значений совпадают точно; аудит
исходников находит ноль файлов C/C++/Lua. Новый CI Linux/macOS или фактическая приёмка Unity
Editor/Play/Player/IL2CPP не заявляется.

Файлы свидетельств:

- `artifacts/reports/needle-final-2026-10-01.log` — полный последовательный запуск.
- `artifacts/reports/needle-evidence-2026-10-01.json` — машиночитаемый объём,
  дайджесты исходников и журнала, отпечатки лабораторий, итоговые величины и уточнение.
- `artifacts/reports/needle-schema-audit-2026-10-01.json` — все **23** лаборатории
  проходят jsonschema 4.25.1; **16** некорректных случаев магнита, упора, иглы и привода отклоняются.
- `artifacts/reports/needle-actuated-cylinder.json` — полный эксперимент и повтор.

Девять физических групп проверяют дискретное тождество магнитной энергии, знаковую работу
питания и неотрицательную теплоту меди, аналитический якобиан силы, стационарный аналитический ток RL,
одновременную динамику магнита и пружины, сохраняющие шарниры упора хода,
фактическую подачу иглы вне квоты и окна, принадлежащее напряжение, задержанный отрыв от седла и
закрытие, превышение дозы, полные транзакции и неизменяемые и размерные контракты.
Активный шаг и снимки выделяют **ноль managed bytes**. Пробные тесты захвата сцепления
сохраняют поток, источник и фазу, среднюю силу, компенсированные теплоту и работу и
выборочную и удерживаемую историю управления через точную пакетизацию и более поздний неудачный пакет.

Независимое ОДУ с пятью состояниями интегрирует положение и скорость иглы, магнитный поток,
теплоту меди и электрическую работу. Эталоны RK4 при **20,000/40,000** шагах согласуются
в пределах масштабированного допуска `1e-10`. За 5 ms гладкое физическое уточнение таково:

| Тик | Максимальная масштабированная ошибка | Предыдущая ошибка / текущая ошибка |
|---|---:|---:|
| 25 microseconds | `8.4976116406e-4` | — |
| 12.5 microseconds | `2.1110507406e-4` | 4.02530 |
| 6.25 microseconds | `5.2689855150e-5` | 4.00656 |
| 3.125 microseconds | `1.3167017353e-5` | 4.00165 |

Это гладкое электромагнитное и механическое уточнение второго порядка. Контакт,
переключение окна и привода и существующая явная связь со стенкой сохраняют отдельные
пределы точности; точный повтор не доказывает равномерный порядок или калиброванное управление.

Изолированный запрос 8-mg поставляет **9.8939438959 mg** после пассивного электрического и
механического закрытия и отскока от седла, избыток **1.8939438959 mg**. Нулевое
открытие при 20 ms сопровождается примерно **0.0001200614 mg** дополнительной подачи от отскока
до успокоения. Модель сохраняет этот расход, а не обрезает массу
по цели и не приравнивает команду нулевого напряжения к закрытому клапану. Это
исследовательская динамика, а не принятое слежение за дозой или измеренное поведение форсунки.

Две переносимые группы проверяют полные записи магнита, упора, иглы и привода v20,
повтор всех границ в той же среде выполнения, точное перекодирование, ограниченные типизированные счётчики, неверные
единицы и ссылки, отсутствующие и повторяющиеся таблицы и отклонение подделанного понижения до v19.
SHA-256 подлинной фикстуры v19 —
`4ff5f6180006d53be5ffb6ef0663cc6de4af45f35f39dc4d52fd7e00e8cdd8c5`;
отпечаток `4f74c6da6d89ab08`, и повтор после обновления в той же среде выполнения остаётся целым.
Унаследованный идеальный путь квоты, более старые фикстуры и существующие физические отпечатки
остаются свидетельствами регрессии.

Три группы интеграции и фактический дочерний сервер MCP проверяют строгие размерности и
ссылки, указания по команде принадлежащего напряжения, ревизии, отмену, независимые
ветвления и магнитные, источниковые, фазовые и тепловые учёты. Все **65** границ отчёта, переносимого актива и MCP
совпадают. Лаборатория со сгоранием длительностью 0.6-s заканчивается так:

| Величина | Значение |
|---|---:|
| Поставленная жидкость | 40.3903592511 mg |
| Давление рейки | 692.292375330 kPa |
| Испарившееся топливо | 34.5106221450 mg |
| Оставшаяся жидкая плёнка | 5.8797371061 mg |
| Сгоревший пар | 31.2333851260 mg |
| Теплота реакции | 1374.2689455424 J |
| Работа электрического питания | 0.168028754073 J |
| Теплота меди | 0.167510468341 J |
| Магнитная энергия | `6.30199e-16 J` |
| Удерживаемая команда катушки | 0 V |
| Фактический подъём иглы | 0.4842244877 micrometers |
| Фактическая скорость иглы | -0.1290065607 m/s |
| Последний зафиксированный запрос / фактически поставленная доза | 4 mg / 5.8930695115 mg |
| Максимальный выборочный абсолютный остаток энергии | `1.57642e-8 J` |
| Максимальный выборочный абсолютный остаток массы | `3.30682e-18 kg` |
| Максимальный выборочный абсолютный остаток топлива | `9.48677e-20 kg` |

На итоговой границе игла ещё движется и почти сидит на седле, а плёнка испарилась не полностью.
Новый эксперимент поэтому проверяет конечный оставшийся запас
и полный топливный учёт, а не наследует сухое состояние плёнки лаборатории идеальной форсунки.
Прохождение численных KPI не устанавливает точную заданную дозу.
Отпечаток модели — `3fa813ff44b95a79`; итоговый хеш — `de68045d420b9ffa`; SHA-256 исходника —
`d8c7472a3335a523821209cb183cf34687e454f326d9ac1946c618b7ca73050c`.

Все параметры остаются `unverified`. Линейная ненасыщенная индуктивность, постоянное R,
игла, уравновешенная по давлению, упругие упоры и идеальный привод напряжения — заявленные
редукции. Нелинейные магнитные и тепловые карты, привод с коммутацией, обратным ходом и батареей,
осевые силы жидкости, распыл и вытеснение, насос и пополнение рейки, полные ECU/TCU и измеренные
силовые агрегаты остаются открытыми. Подготовленные виды катушки, упора и контроллера Unity и масштабирование
хода иглы требуют фактической проверки Editor/Play. См.
[NEEDLE_ACTUATION.ru.md](NEEDLE_ACTUATION.ru.md).

## 2026-10-01: податливая жидкостная рейка и впрыск по циклу

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит
локально на Windows x64 с SDK 10.0.401/runtime 10.0.12: **275/275** управляемых
проверок, **215/215** проверок сборок Standard, размещённых на .NET 10, **25/25** фактических
групп MCP, **16/16** тестов Zig и **6/6** проверок ABI на C#. Сборка Release сообщает
ноль предупреждений и ошибок. Все **176** исторических базовых значений совпадают точно;
аудит исходников находит ноль файлов C/C++/Lua. Это не устанавливает новый CI Linux/macOS
или фактическую приёмку Unity Editor/Play/Player/IL2CPP.

Файлы свидетельств:

- `artifacts/reports/liquid-injector-final-2026-10-01.log` — полный последовательный запуск.
- `artifacts/reports/liquid-injector-evidence-2026-10-01.json` — машиночитаемый
  объём, дайджест журнала, отпечатки текущей лаборатории и исходников, итоговые величины и
  независимое уточнение.
- `artifacts/reports/liquid-injector-schema-audit-2026-10-01.json` — все **22**
  лаборатории проходят jsonschema 4.25.1; **16** некорректных случаев жидкостной форсунки отклоняются.
- `artifacts/reports/liquid-injected-cylinder.json` — эксперимент и полный повтор.

Восемь физических групп проверяют аналитическое затухание напора давления, конечный податливый запас
источника, точную работу рейки, пассивную теплоту сопла, калорический, химический и напорный учёты,
фиксацию квоты, закрытие при обратном давлении и реверс без повторной выдачи квоты.
Голодание достигает предписанного давления приёмника, не выдумывая топливо.
Независимые ветвления, отклонённые и отменённые входы, поздний отказ после принятого впрыска
и пробный захват сцепления сохраняют каждую историю источника, плёнки, квоты и теплоты.
Прогретый активный впрыск и снимки выделяют **ноль managed bytes**. Явные
свойства, осуществимость объёма источника, единицы, владение плёнкой и коленвалом, ограниченная ёмкость состояния
и неизменяемая компиляция проверяются.

Независимое одновременное ОДУ с восемью состояниями интегрирует поставленную жидкость, массу плёнки,
температуру стенки, массу и внутреннюю энергию газа приёмника и три истории давления и теплоты.
Независимые прогоны RK4 при **20,000/40,000** шагах согласуются в пределах заявленного
масштабированного допуска `1e-10`. За 0.2 s в гладком прямом окне физические
тики 20/10/5/2.5-ms дают максимальные масштабированные ошибки:

| Тик | Максимальная масштабированная ошибка | Предыдущая ошибка / текущая ошибка |
|---|---:|---:|
| 20 ms | `2.9306688569e-7` | — |
| 10 ms | `7.3266958993e-8` | 3.999987 |
| 5 ms | `1.8316757833e-8` | 3.999996 |
| 2.5 ms | `4.5791930144e-9` | 3.999997 |

Это устанавливает гладкую связь впрыска и испарения второго порядка при
заявленной редукции. События окна с фиксированным тиком, голодание и другие явные источники стенки
сохраняют свои отдельные пределы точности; равномерный порядок силового агрегата со сгоранием
не заявляется.

Две переносимые группы проверяют записи источника, сопла и фаз v19, точное перекодирование,
повтор каждой границы, ограниченные типизированные счётчики, неверные единицы и владение, повторяющиеся и
отсутствующие записи и подделанные понижения до v18. Подлинная фикстура плёнки v18 сохраняет
SHA-256 `c0e59c6f6527b2b59ee1094cd6627c0829ecbd4ab0eb2e6ec06394ccfe15da97`,
отпечаток `cb103bce098f4e82` и повтор после обновления в той же среде выполнения. Более ранние фикстуры
и физика без плёнки остаются свидетельствами регрессии. Обзор также обновляет текущие
смещения заголовка в тестах некорректных записей, сохраняя размеры таблиц старых версий.

Три группы интеграции и фактический дочерний сервер MCP проверяют общий конечный
источник, осаждение жидкости, реакцию только пара, балансы источника, плёнки и стенки, строгие
документы и ревизии, отмену и ветвления сессии. Все **65** границ отчёта, переносимого актива и MCP
совпадают. Лаборатория 0.6-s начинается с сухой плёнки и **500 mg**
жидкости при **800 kPa** и заканчивается так:

| Величина | Значение |
|---|---:|
| Поставленная и испарившаяся жидкость | 28 mg |
| Оставшаяся жидкость источника | 472 mg |
| Давление рейки | 725.333333333 kPa |
| Оставшаяся жидкость плёнки | 0 mg |
| Высвобожденная работа давления рейки | 0.028472888889 J |
| Экспортированная работа давления приёмника | 0.003236038241 J |
| Теплота сопла | 0.025236850648 J |
| Теплота плёнки, взятая у стенки | 14 J |
| Температура стенки плёнки | 498.602523685 K |
| Сгоревший пар | 27.9759472237 mg |
| Теплота реакции | 1230.9416778442 J |
| Максимальный выборочный абсолютный остаток энергии | `5.52370e-9 J` |
| Максимальный выборочный абсолютный остаток массы | `1.08420e-18 kg` |
| Максимальный выборочный абсолютный остаток топлива | `7.45389e-20 kg` |

Последний наблюдаемый цикл сохраняет запрос и подачу **12-mg**, тогда как живая
команда — **4 mg** для будущего окна. Принятие дозы, подача и реакция
остаются различными. Отпечаток модели — `4f74c6da6d89ab08`; итоговый хеш —
`ddf5b1c4b0678451`; SHA-256 исходника —
`85b9cba983e31258d9341943dab3c844a18c05c5320dda3d9d610a3935a14d09`.

Энергия давления рейки — внутренняя запасённая энергия; теплота сопла входит в конечную
стенку. Приёмник с пренебрежимым объёмом жидкости явно экспортирует работу давления вытеснения,
а не приписывает скрытый объём газа или работу коленвала. Его эталон податливости при нулевом давлении
и постоянные свойства — заявленные исследовательские редукции.
Все параметры остаются `unverified`. Насос и пополнение, карты противодавления и свойств,
динамика иглы, электрики и распыла, связь конечного объёма жидкости, зажигание и ECU,
полная трансмиссия и управление и калиброванные силовые агрегаты автомобиля остаются открытыми.
Виды рейки и сопла Unity и тесты жизненного цикла подготовлены, но требуют закреплённого
Editor. См. [LIQUID_FUEL_INJECTION.ru.md](LIQUID_FUEL_INJECTION.ru.md).

## 2026-10-01: конечная жидкая топливная плёнка и симметричный перенос

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит
на Windows x64 с SDK 10.0.401/runtime 10.0.12: **262/262** управляемых проверок,
**205/205** проверок сборок Standard, размещённых на .NET 10, **24/24** фактических групп MCP,
**16/16** тестов Zig и **6/6** проверок ABI на C#. Все **176** сохранённых исторических
базовых значений совпадают точно. Аудит исходников находит ноль файлов C/C++/Lua. Сборка Release
сообщает ноль предупреждений и ошибок. Это локальное свидетельство рабочего дерева, без
нового CI Linux/macOS или фактической приёмки Unity Editor/Play/Player/IL2CPP.

Файлы свидетельств:

- `artifacts/reports/fuel-film-final-2026-10-01.log` — полный последовательный запуск.
- `artifacts/reports/fuel-film-evidence-2026-10-01.json` — машиночитаемый объём,
  дайджест журнала, отпечатки лабораторий, фазовые величины и ошибки уточнения.
- `artifacts/reports/fuel-film-schema-audit-2026-10-01.json` — все **21** документ лабораторий
  проходят jsonschema 4.25.1; **12** некорректных случаев плёнки отклоняются.
- `artifacts/reports/film-fired-cylinder.json` — эксперимент и полный повтор.

Десять физических групп проверяют аналитический нагрев конечной ванны, знаковый фазовый эталон,
насыщение и осушение, ограниченную доступность теплоты, охлаждение, нулевую проводимость, фактическую
реакцию только пара и независимые учёты составляющих, химии и теплоты. Полные
ветвления, отменённые и поздно отклонённые пакеты сохраняют все истории; прогретый шаг
и чтение снимков выделяют **ноль managed bytes**. Неверные порты и единицы, недопустимые фазовые
свойства, переполнение ёмкости состояния и неизменяемая компиляция проверяются.

Обзор исправил второй полушаг с плёнки/газа на газ/плёнку и обратил
обход плёнки по общей стенке. Это делает плёнку, газ, механику, газ и плёнку симметричными, сохраняя
существующий путь решателя для моделей без плёнки. Независимые одновременные
эталоны RK4 при 20,000 и 40,000 шагах согласуются в пределах заявленного масштабированного допуска `1e-10`.
Двухсекундное гладкое исследование насыщенной плёнки использует физические
тики 40/20/10/5 ms и максимальную масштабированную ошибку по массе жидкости и газа, температуре стенки, внутренней
энергии газа и перенесённым составляющим:

| Связь | Ошибка при 40 ms | Ошибка при 5 ms | Отношения последовательного деления пополам |
|---|---:|---:|---|
| Две плёнки на общей конечной стенке | `3.43324e-8` | `5.36263e-10` | 4.0000, 4.0002, 4.0012 |
| Пар плёнки, уходящий через критический газовый порт | `3.17195e-5` | `4.89033e-7` | 4.0495, 4.0029, 4.0014 |
| Плёнка плюс теплообмен газа со стенкой | `5.30200e-4` | `6.61364e-5` | 2.0024, 2.0012, 2.0006 |

Случаи общей плёнки и переноса пара показывают гладкое уточнение второго порядка. Другие
источники теплоты стенки сохраняют явную температуру внешнего интервала и предел связи
первого порядка. Эти проверки не устанавливают равномерный второй порядок при осушении,
событиях клапана и реакции или в полном силовом агрегате со сгоранием.

Две группы активов проверяют фазовые величины v18, детерминированное кодирование, повтор каждой границы,
типизированные ограниченные записи, некорректные единицы и счётчики, повторяющиеся и отсутствующие записи
и отклонение подделанного понижения до v17. Подлинная фикстура дозирования v17 с SHA-256
`d51dc0968bc3d154b2c3b227f74b7210215d4ee00c5a47e8dd16dc1d71cd5da1`
сохраняет отпечаток `099db1021c8df1fe` и повтор после обновления в той же среде выполнения. Более ранние
фикстуры и отпечатки моделей без плёнки остаются свидетельствами регрессии.

Три группы интеграции и фактический дочерний сервер MCP проверяют тот же конечный
запас, фазовую энергию, реакцию только пара, строгие документы и поведение ревизий, ветвлений и
отмены. Все **63** границы JSON, отчёта, переносимого актива и MCP совпадают. Лаборатория
длительностью 0.6-second начинается с **40 mg** явного смачивания и заканчивается так:

| Величина | Значение |
|---|---:|
| Оставшаяся жидкость | 0 mg |
| Испарившееся топливо | 40 mg |
| Теплота, взятая у конечной стенки | 20 J |
| Температура стенки плёнки | 498 K |
| Сгоревший пар | 31.1117599551 mg |
| Теплота реакции | 1368.9174380261 J |
| Итоговый остаток энергии | `-1.58434e-9 J` |
| Максимальный выборочный абсолютный остаток энергии | `2.15960e-9 J` |
| Максимальный выборочный абсолютный остаток массы | `1.49078e-18 kg` |
| Максимальный выборочный абсолютный остаток топлива | `2.09641e-19 kg` |

Отпечаток модели — `cb103bce098f4e82`; итоговый хеш — `495582b10f40832c`.
SHA-256 исходника —
`8c933a5889d3b8f22f37738e307989d2c0fa5c7dfe9018ffe50a21f19e2aa416`.
Все параметры остаются `unverified`. Начальное смачивание — не жидкостный впрыск;
фазовые свойства, зависящие от давления, пополнение, зажигание и ECU, полные
трансмиссия и управление и измеренные силовые агрегаты остаются открытыми. Подготовленные маркеры плёнки Unity
и тесты жизненного цикла нуждаются в закреплённом Editor. См. [FUEL_FILM.ru.md](FUEL_FILM.ru.md).

## 2026-09-30: конечная топливная рейка и дозирование дозы по циклу

Опубликованная контрольная точка газового аккумулятора `dc7ec2d` проходит
[CI Windows/Linux/macOS](https://github.com/Water-Run/Power/actions/runs/36710249585).
Это свидетельство покрывает предшествующий исходник, а не новую форсунку или фактический Unity.

Обязательная последовательная команда `dotnet run --file tools/Build.cs -- verify` проходит
локально на Windows x64 с SDK 10.0.401/runtime 10.0.12: **247/247** управляемых проверок,
**193/193** проверок сборок Standard, размещённых на .NET 10, **23/23** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Все **176** исторических численных значений
совпадают точно; аудит исходников находит ноль файлов C/C++/Lua. Сборка Release не имеет
предупреждений и ошибок. Журнал: `artifacts/reports/fuel-injector-final-2026-09-30.log`.

Восемь физических групп проверяют прямые и обёрнутые фазы, конечную рейку и точную квоту,
зафиксированные запросы, закрытие при обратном давлении и голодание, реверс без повторной выдачи
квоты, независимое ОДУ массы и энтальпии двух сосудов с гладким уточнением, аналитическое
дозированное premixed-сгорание, полные транзакции, размерности, совместимость и ёмкость и
неизменяемую геометрию. Прогретый шаг и снимки выделяют **ноль managed bytes**.
Поздний отказ по моменту или объёму, отмена, отклонение входа, точная пакетизация и ветвления
сохраняют все истории подачи и порядковых номеров. Разрывы по времени сохраняют требования уточнения
с фиксированным тиком; заявление о непрерывном времени переключения не делается.

Две переносимые группы проверяют сопло и фазы v17, ограниченные типизированные записи, неверные единицы,
отсутствующие и повторяющиеся записи и отклонение подделанного понижения версии. Подлинная фикстура газового
аккумулятора v16 сохраняет SHA-256
`72f0ee5b3180b763de091674565b2b8f2cbd61f80a3e4ab46e9694ad153a79c7`, отпечаток
`739f2baba8c669a0` и повтор после обновления каждой границы в той же среде выполнения. Прежние фикстуры
и физические отпечатки остаются неизменными. Три группы интеграции проверяют фактическое
истощение рейки, поставленное, прореагировавшее и граничное топливо, строгие контракты и сессии.

Все **20** документов лабораторий проходят структурную проверку схемы; **12** некорректных
случаев форсунки отклоняются jsonschema 4.25.1. Значения цикла, конечные совместимые
порты, максимумы дозы и владение коленвалом остаются дополнительными проверками компилятора. Отчёт:
`artifacts/reports/fuel-injector-schema-audit.json`. Существующие аудиты схемы также проходят
все 20 документов. Недопустимый приёмник резервуара теперь возвращает диагностику соединения
до проверки доли резервуара. Различные R/gamma/LHV/stoichiometry отклоняются,
чтобы внутренние переносы не могли выдумать химический запас.

`metered-fired-cylinder` заменяет впуск premixed-топлива чистым воздухом плюс
конечную газовую рейку. Запрошенные дозы — 8/12/4 mg; они фиксируются в следующем прямом
окне. При 0.6 s последний наблюдаемый цикл всё ещё держит 12 mg, тогда как живая команда —
4 mg для будущего окна. Исполнение и принятие дозы остаются отличными от
фактической подачи. Все **65** границ отчёта, переносимого актива и MCP совпадают точно.

| Итоговая величина | Значение |
|---|---:|
| Поставленное топливо | 28 mg |
| Сгоревшее топливо | 27.9299615615 mg |
| Выделенная теплота реакции | 1228.918308706072 J |
| Оставшееся топливо камеры | 0.0055539661 mg |
| Чистое граничное топливо | -0.0644844724 mg |

Сгоревшее, оставшееся и потерянное на границе топливо составляют поставленное топливо. Внутренний перенос рейки
не добавляет внешнего входа топливной энергии или неограниченного источника. Тепловая
энтальпия рейки и химическая энергия используют тот же ограниченный поток составляющих.

| Максимальная абсолютная ошибка за эксперимент | Значение | Заявленная граница |
|---|---:|---:|
| Истощение рейки против подачи | 3.67e-18 kg | 1e-16 kg |
| Поставленное против прореагировавшего, оставшегося и граничного топлива | 6.78e-21 kg | 1e-14 kg |
| Энергия всей модели | 1.52e-9 J | 1e-6 J |
| Полная масса | 4.07e-18 kg | 1e-14 kg |
| Составляющая топлива | 3.67e-18 kg | 1e-14 kg |
| Составляющая свежего воздуха | 1.20e-18 kg | 1e-14 kg |

Отпечаток `099db1021c8df1fe`; итоговый хеш Windows/runtime `329e1109392b37f3`.
Отчёты: `artifacts/reports/metered-fired-cylinder.json` и
`fuel-injector-evidence-summary.json`.

Три последовательных запуска CLI, каждый с двумя траекториями 0.6-s (24,000 принятых тиков),
полным повтором и 65 границами, занимают **0.502 / 0.364 / 0.370 s**, медиана **0.370 s**
при обычной настольной нагрузке. Трассы совпадают точно; прогретый шаг без выделений
проверяется отдельно на обеих сборках. Это наблюдаемая локальная стоимость, а не
ускорение или переносимая гарантия пропускной способности.

Agent 0.20.0 и фактический MCP проверяют обнаружение дозы в kg, полный экспорт и повтор, отклонение недопустимой
квоты и независимые ветвления контроллера и топлива. Виды форсунки, рейки и фаз Unity и тесты Edit/Play
подготовлены в исходниках C# 9. Фактические Unity Editor/Play/
Mono/IL2CPP/Player и свежие свидетельства трёх платформ для этого инкремента остаются
отдельными. Это идеальное газовое дозирование с общими постоянными свойствами газа;
жидкий распыл и испарение, аппаратура иглы, рейки и бака, калиброванный впрыск бензина,
зажигание и ECU и полный силовой агрегат остаются незавершёнными. Параметры не проверены.

## 2026-09-30: газовый поршень и аккумулятор конечной энергии

Разработка возобновлена по просьбе владельца. Предшествующая контрольная точка золотника `cebc978`
прошла [CI Windows, Linux и macOS](https://github.com/Water-Run/Power/actions/runs/36695753045);
каждое задание матрицы завершило обязательную последовательную проверку. Загруженный журнал:
`artifacts/reports/spool-three-platform-2026-09-30.log`. Это свидетельство покрывает
опубликованный исходник золотника, а не новый инкремент газового поршня или фактический Unity.

Новая обязательная последовательная команда проходит на локальной Windows x64:
`dotnet run --file tools/Build.cs -- verify`. Результаты: **234/234** управляемых проверок,
**183/183** проверок сборок Standard, размещённых на .NET 10, **22/22** фактических групп MCP,
**16/16** Zig и **6/6** проверок ABI на C#. Все **176** исторических значений совпадают точно;
аудит исходников находит ноль файлов C/C++/Lua. Сборка Release не имеет предупреждений и ошибок.
Журнал: `artifacts/reports/gas-accumulator-final-2026-09-30.log`.

Восемь физических групп покрывают аналитическую адиабатическую работу и её якобиан, малый ход,
знаковые и встречные камеры, независимые RK4 массы и энергии и гладкое уточнение второго
порядка, общее движение газа и жидкости, отдельный эталон RK4 конечной стенки с
уточнением связи со стенкой первого порядка, приток газа при меняющемся объёме и энтальпию резервуара,
полные транзакции, геометрию и единицы и шаг без выделений. Учёт притока
измерил около `1.14e-17 kg` накопленного остатка с плавающей точкой после повторных
обновлений массы; его граница `1e-16 kg` отражает это накопление. Закрытие порта
сохраняет принятую массу точно. Никакая коррекция массы или энергии не вынуждает прохождение.

Две переносимые группы сохраняют полную геометрию v16, знаковое направление, ограниченные типизированные
счётчики, некорректные единицы, отсутствующие и повторяющиеся записи и отклонение понижения версии.
Подлинная фикстура золотника v15 совпадает с опубликованным пакетом контрольной точки побайтно:
SHA-256 `67b976a27ca0bd7343ca6b024c5bc736e14f48326945da841785ade43b61f14b`,
отпечаток `28aa0965d248e280`. Все исходные и обновлённые границы событий совпадают в пределах
исполняемой среды выполнения. Более ранние фикстуры и физические отпечатки остаются целыми.

Все **19** документов лабораторий проходят проверку схемы. **12** некорректных документов газового поршня
отдельно отклоняются jsonschema 4.25.1. Положительный номинальный объём и
уникальное владение геометрией остаются дополнительными проверками компилятора. Отчёты лежат в
`artifacts/reports`, включая `gas-piston-schema-audit.json`; существующие аудиты поршня,
золотника, батареи и скважности и регулятора давления также проходят все 19 документов.

Шестисекундная модель `gas-accumulator-pump` добавляет газовую камеру 50-ml и разделитель 50-g
к электрическому насосу, механическому байпасу золотника и сцеплению давления. Газ
начинается при 200 kPa абсолютных и 300 K, с заявленным эталоном 100-kPa и проникновением
податливой посадки 0.1-mm. Во время импульса 3-4-s напряжение двигателя — 6 V, и оба
пути заполнения и слива явно открыты. Внутренняя энергия газа падает на **0.6196209894 J**;
работа эталонного давления — **-0.2094578629 J**. После кинетической энергии и энергии упора разделителя
и демпфирования чистая поставка в жидкость — **0.4092090634 J**, с **2.094578629 ml**
возвращённого вытесненного объёма. Заполнение возобновляется, и сцепление заблокировано с нулевым проскальзыванием
на итоговой границе. Это синтетические результаты, а не калибровка OEM.

| Максимальная абсолютная ошибка по всем 306 границам | Значение | Заявленная граница |
|---|---:|---:|
| Отдельный учёт насоса, жидкости, движения, газа, эталона и теплоты | 6.09e-13 J | 1e-8 J |
| Энергия всей модели | 1.83e-8 J | 1e-6 J |
| Учёт эталонного объёма жидкости | 5.19e-19 m3 | 1e-16 m3 |
| Нормированный адиабатический инвариант закрытого газа | 6.83e-13 J | 1e-8 J |

Каждая из **306** границ JSON, переносимого актива и MCP имеет одинаковые хеши и значения. Отпечаток
`739f2baba8c669a0`; итоговый хеш Windows/runtime `074917dc8e343131`. Отчёты:
`artifacts/reports/gas-accumulator-pump.json` и `gas-accumulator-evidence-summary.json`.
Учёт газа и жидкости явно вычитает эталонную работу и начальный потенциал
упора; одна абсолютная внутренняя энергия газа не помечена как поставленная энергия жидкости.

### Измеренная оптимизация закрытой камеры

Закрытые, несмешиваемые новые модели газового поршня без переноса газа и тепловых связей сохраняют
проверку состояния и пропускают интегрирование с нулевой скоростью. Три последовательных полных запуска CLI на
ступень включают две шестисекундные траектории (600,000 принятых тиков) и все 306
границ. Базовые времена были **2.727 / 2.603 / 2.496 s**; оптимизированные времена —
**2.382 / 2.362 / 2.357 s**. Медианная стоимость снижается примерно на **9.3%** на этом настольном компьютере.
Все три трассы до и после совпадают по каждой наблюдаемой величине и хешу состояния точно.
Выделение Steady Step/ReadSnapshot остаётся **ноль managed bytes**. Это локальное
измерение, а не переносимая гарантия пропускной способности. Порты, связи стенки и перенос
составляющих сохраняют обычный путь интегрирования и независимые тесты.

Agent 0.19.0/MCP проверяют термодинамическое обнаружение, полный экспорт и повтор, ревизии
и независимые ветвления газа и жидкости. Виды Studio и тесты Edit/Play подготовлены в
исходниках C# 9. Фактические Unity Editor/Play/Mono/IL2CPP/Player и свежая проверка трёх платформ
этого нового инкремента остаются отдельными. Полные двигатель,
трансмиссия, ECU/TCU, калиброванные образцы автомобиля и принятое настольное приложение
остаются незавершёнными. Все границы образцов, лицензирование и происхождение сохранены.

## 2026-09-30: контрольная точка механического золотникового регулятора

Обязательная последовательная команда проходит на Windows x64, SDK 10.0.401/runtime 10.0.12:
`dotnet run --file tools/Build.cs -- verify`. Результат — **221/221** управляемых
проверок, **173/173** проверок сборок Standard, размещённых на .NET 10, **21/21** фактических
групп дочернего сервера MCP, **16/16** Zig и **6/6** проверок ABI на C#. Все **176**
исторических численных значений совпадают точно. Компиляция Release не имеет предупреждений и
ошибок; аудит исходников находит ноль файлов C/C++/Lua. Журнал:
`artifacts/reports/spool-final-2026-09-30.log`.

[Контракт золотника](HYDRAULIC_SPOOL.ru.md) добавляет уравновешенный по давлению дозирующий поясок,
явно пренебрегая осевой силой струи. Фактическое положение поршня и оба давления жидкостных портов
участвуют в общем решении Ньютона с аналитическими производными. Семь
физических групп проверяют знаковый ход, пассивное двунаправленное течение и производные,
независимое установившееся давление, отдельный переходный процесс RK4 с тремя состояниями и гладким
уточнением второго порядка, убывающую ошибку при открытии, выравнивание конечных портов,
транзакции и неизменяемую геометрию. Выделение прогретых Step/ReadSnapshot остаётся нулевым
на обеих целях Core. Поздний отказ, отмена и независимые ветвления сохраняют
всё состояние давления, движения и теплоты. Равномерный негладкий порядок не заявляется.

Две переносимые группы покрывают полную геометрию v15 и подделанные некорректные счётчики, типы и
единицы, отсутствующие и повторяющиеся записи и отклонение понижения версии. SHA-256 подлинной фикстуры поршня v14 —
`72e0605d00972a58e2f5358aa8cbd44417e81cf1c452a20ab9661eac0919bae0`; её отпечаток,
физические ссылки и точный повтор после обновления в той же среде выполнения сохраняют каждую границу
события. Прежние фикстуры целы. Три группы интеграции проверяют строгие
документы, ревизии, отмену и ветвления сессии и отдельный учёт жидкости и движения.
Неверные единицы положения дозирования сохраняют диагностику единиц, а не ловятся
как ошибки диапазона конструктора.

Все **18** документов лабораторий проходят структурную проверку схемы. **12** некорректных
случаев золотника независимо отклоняются jsonschema 4.25.1. Отчёт:
`artifacts/reports/spool-schema-audit.json`. Ненулевой знаковый ход, положения пояска
в пределах хода поршня и типизированное владение остаются дополнительными проверками компилятора.

Эксперимент `spool-regulated-pump` выполняется **3 s** с тиками **20,000 ns** и
**156** совпадающими границами JSON, переносимого актива и MCP. Его движущийся привод давления, возвратная
пружина и демпфирование и байпас регулируют магистраль без дискретного контроллера клапана.
Привод и тормоз 2 N*m — явные исследовательские нагрузки. Унаследованный двухсекундный
критерий захвата высокого давления не прошёл при более низком регулируемом давлении; эксперимент
теперь длится достаточно долго, чтобы наблюдать фактический захват, сохраняя утверждения нулевого проскальзывания
и заблокированного режима. Состояние давления, энергии или проскальзывания не корректируется, чтобы пройти.

| Итоговая величина | Значение |
|---|---:|
| Давление магистрали | 233956.17402528782 Pa |
| Перемещение золотника | 0.00016975695474013045 m |
| Открытие дозирования | 0.08487847737006522 |
| Теплота ограничения золотника | 2.917614235503143 J |
| Теплота возвратного демпфирования | 0.0006249365922203377 J |
| Гидравлическая работа насоса | 3.3299555096992406 J |
| Теплота сцепления | 260.2402810714738 J |
| Итоговый режим сцепления / проскальзывание | Locked / 0 rad/s |

По всем границам отдельный баланс гидравлики, движения, пружины, накладок и теплоты имеет
максимальную ошибку **9.77e-15 J** (заявленная граница 1e-8 J), глобальная энергия — **1.99e-8 J**
(граница 1e-6 J), а учёт эталонного объёма — **1.35e-20 m3** (граница 1e-16 m3).
Отпечаток `28aa0965d248e280`, итоговый хеш Windows/runtime `180744d025212ef7`.
Отчёты: `artifacts/reports/spool-regulated-pump.json` и
`artifacts/reports/spool-evidence-summary.json`.

Три последовательных запуска CLI, каждый с двумя полными траекториями (300,000 принятых
тиков), всеми проверками повтора и 156 границами выхода, заняли **1.183 / 1.230 / 1.153 s**;
медиана **1.183 s** при обычной настольной нагрузке. Это наблюдаемая стоимость контрольной точки,
а не кроссплатформенная гарантия пропускной способности или свидетельство ускорения. Буферы матрицы, наклона пояска
и отката ограничены и принадлежат симуляции; установившийся шаг и обратное чтение
остаются без выделений.

Agent 0.18.0 объявляет механически регулируемую гидравлику, единицы геометрии и
опущение силы струи. Фактические проверки MCP покрывают полный экспорт и повтор и отклонение
попытки записи выхода открытия. Виды клапана и привода Unity и тесты Edit/Play
подготовлены в исходниках C# 9. `POWER_UNITY_EDITOR` не задан; фактические Editor/Play/
Mono/IL2CPP/Player и свежая проверка Linux/macOS остаются в ожидании. Владелец заканчивает
сегодняшнюю разработку на этой численной контрольной точке; полные Power! и калибровка
не заявляются. Поставка исходников и пакета сохраняет лицензии и границы образцов.

## 2026-09-30: динамический поршень и сцепление с приводом от контакта

Обязательная последовательная команда прошла на Windows x64, SDK 10.0.401/runtime 10.0.12:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **209/209** управляемых проверок, **164/164** проверок сборок Standard, размещённых на .NET 10,
  и **20/20** групп MCP на фактическом дочернем сервере.
- **16/16** Zig и **6/6** проверок ABI на C#; все **176** исторических значений совпадают точно.
  Аудит исходников находит ноль файлов C/C++/Lua. Сборка Release: ноль предупреждений и ошибок.
- Журнал: `artifacts/reports/piston-final-2026-09-30.log`.
- Все **17** лабораторий проходят проверку JSON Schema. Отдельные аудиты каждый отклоняют
  **12** некорректных случаев поршня, батареи и скважности и управления напряжением с jsonschema
  4.25.1. Отчёты — `piston-schema-audit.json`, `battery-schema-audit.json` и
  `pressure-controller-schema-audit.json` в `artifacts/reports`.

[Гидравлические поршни](HYDRAULIC_PISTON.ru.md) добавляют явную массу, перемещение, вытесненный объём
камеры, пружину и демпфирование, зазор накладок и податливые концы хода. Контактные
сцепления выводят ёмкость из силы накладок. Восемь групп физических проверок покрывают работу шарнира
и аналитические производные, отдельные компактные истории демпфирования и аналитическое затухание,
связанные колебания пружины и жидкости с гладким уточнением второго порядка, работу и объём конечного и заднего
резервуара, кусочное уточнение контакта RK4, свободное заполнение, захват и освобождение,
типизированные контракты и полные транзакции. Равномерный порядок через события контакта
не заявляется. Поздний численный отказ, отмена, ветвления и точная пакетизация сохраняют
всё состояние. Прогретый шаг ядра и чтение снимков выделяют **ноль managed bytes**.

Синтетическая лаборатория `piston-actuated-clutch` продвигается на **15 s** с тиками **20,000 ns**
и дискретным управлением скважностью **5 ms**. Все **761** границ отчёта, переносимого актива и MCP
имеют одинаковые хеши и наблюдаемые значения в этой среде выполнения. Давление во время свободного
заполнения не создаёт силы накладок. Плановый слив освобождает сцепление; позднее заполнение
захватывает его. На итоговой границе:

| Величина | Значение |
|---|---:|
| Перемещение поршня | 0.0021772797986273195 m |
| Сила накладок | 177.27979862731945 N |
| Статическая / скользящая ёмкость | 22.69181422429689 / 11.345907112148446 N*m |
| Давление передней камеры | 199053.02928772685 Pa |
| Запасённая энергия накладок и упора | 0.01571406350067147 J |
| Накопленная теплота возвратного демпфирования | 0.0025718766359138913 J |

Отпечаток `46f746398142c258`; итоговый хеш Windows/runtime `3a7b8eee248785d3`.
Отчёт: `artifacts/reports/piston-actuated-clutch.json`. Исходник явно использует
синтетическое демпфирование 300 N*s/m, чтобы питание оставалось достаточным во время контактного переходного процесса;
решатель сохраняет отклонение отрицательного давления, а не зажимает это состояние.

### Независимые энергетические учёты и свидетельства допусков

Каждая граница независимо сравнивает работу насоса с податливой жидкостью, кинетикой ползуна,
энергией возвратной пружины и накладок плюс теплотой ограничения и демпфирования; химические и RC-потери батареи
с кинетической и индуктивной энергией двигателя, работой насоса и электрической теплотой; и внешнюю
вращательную работу с энергией ротора и теплотой сцепления.

| Учёт | Максимальная абсолютная ошибка за эксперимент | Заявленная граница |
|---|---:|---:|
| Гидравлика, движение и контакт | 1.56e-13 J | 1e-9 J |
| Электрическое питание и двигатель | 2.48e-8 J | 1e-7 J |
| Общий тепловой узел против прямых историй теплоты | 2.87e-7 J | 5e-7 J |
| Ведомые роторы и сцепление | 1.16e-6 J | 2e-6 J |
| Вся модель | 1.42e-6 J | 5e-6 J |

Начальное гидравлическое утверждение 1e-7-J выводило крошечную теплоту пружины, вычитая
большую теплоту сцепления из округлённой температуры общего узла. Оно не прошло, и эта выведенная
теплота даже убывала вблизи установившегося движения. Прямой компенсированный канал демпфирования теперь
сохраняет физическую диссипацию независимо; более тесный гидравлический баланс выше
проходит. Тепловое и вращательное накопление объясняют оставшийся глобальный остаток.
Унаследованного глобального порога 1e-6-J было недостаточно для этого прогона в 750,000 тиков;
5e-6 J — явная численная граница долгого прогона, дополненная более тесными аналитическими
проверками, проверками объёма жидкости и отдельными энергетическими проверками. Состояние энергии не корректируется, чтобы вынудить прохождение.
Дополнительный аудит: `artifacts/reports/piston-evidence-summary.json`.

### Объём производительности

Три последовательных запуска CLI при обычной настольной нагрузке каждый включают **две** полные
траектории (1.5 million принятых тиков), проверки повтора и 761 границу выхода.
Медианы прошедшего времени были **4.007 s** до аналитической производной и историй демпфирования,
**4.100 s** с аналитической производной и полными историями по индексам компонентов и
**4.234 s** с компактными историями. Последние три запуска были 4.234, 4.088 и 4.928 s.
Эти измерения не устанавливают ускорение или переносимую гарантию пропускной способности.
Аналитический якобиан убирает возмущение физической длины и повторные оценки контакта;
компактные истории выделяют и копируют только фактические слоты пружин. Плотное
рабочее пространство и факторы LU остаются ограниченными, кешированными и принадлежащими симуляции. Успешные
установившийся шаг и чтение снимков сохраняют утверждение нулевого выделения.

Актив v14 хранит границу поршня и задней стороны, параметры хода и накладок и ссылочную геометрию трения.
Счётчики, покрытие, некорректные единицы и типы, повторяющиеся и отсутствующие записи и
подделанные понижения версии отклоняются. Подлинная фикстура батареи v13 сохраняет SHA-256
`67e7bde4dfcc2b8b41f49cadae8f89ff5fc5a1668059e084b7b5d9da02c7c44a`, физические
ссылки и точный повтор после обновления в той же среде выполнения. Более старые фикстуры остаются целыми.
Agent 0.17.0/MCP проверяют обнаружение, проверку, каждую экспортированную границу, контактную
силу, конфликты ревизий и независимые ветвления.

Виды ползуна и контакта Unity и тесты Edit/Play подготовлены в исходниках C# 9. Хост
проверки Standard — .NET 10; он не исполняет Unity Editor. `POWER_UNITY_EDITOR`
не задан. Свидетельства Editor/Play/Mono/IL2CPP/Player и свежие свидетельства Linux/macOS остаются в ожидании.
Параметры — непроверенные исследовательские входы; полные двигатель, трансмиссия,
ECU/TCU и калиброванные образцы автомобиля остаются незавершёнными.

## 2026-09-30: конечное питание от батареи и регулирование скважностью

Обязательная последовательная команда прошла на Windows x64, SDK 10.0.401/runtime 10.0.12:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **196/196** управляемых проверок, **154/154** проверок сборок Standard, размещённых на .NET 10,
  и **19/19** групп MCP на фактическом дочернем сервере.
- **16/16** Zig и **6/6** проверок ABI на C#; все **176** исторических значений совпадают точно.
  Аудит исходников находит ноль файлов C/C++/Lua. Сборка Release: ноль предупреждений и ошибок.
- Журнал: `artifacts/reports/battery-final-2026-09-30.log`.
- Все **16** лабораторий проходят JSON Schema; **12** некорректных случаев батареи и скважности
  отклоняются jsonschema 4.25.1 в изолированном игнорируемом кеше. Дополнительный отчёт:
  `artifacts/reports/battery-schema-audit.json`.

Узлы батареи конечной ёмкости добавляют аффинные OCV/SOC и одну поляризационную ветвь RC.
Двигатели батареи используют двунаправленный усреднённый трансформатор скважности; коммутируемые резистивные
вспомогательные нагрузки делят сопротивление шины. Химическая энергия и энергия RC и индуктивная энергия двигателя, теплота
батареи, меди и нагрузки и механические и гидравлические переносы делят учёт сохранения.
Работа двигателя батареи внутренняя и не дублирует внешнюю работу источника. Начальные численные
проверки обнаружили отсутствующую индуктивную энергию двигателя батареи; учёт теперь включает её.

Свидетельства покрывают аналитическое затухание поляризации без нагрузки и отклик RC резистивной нагрузки,
учёт заряда, независимое интегрирование RK4 двигателя и батареи с четырьмя состояниями и гладкое
уточнение второго порядка. Знаковая скважность, рекуперативная зарядка, эквивалентность параллельной обмотки,
отклики с шестернёй, зависящие от скважности, совместная связь сцепления и насоса, полный поздний
откат истощения, отмена, отклонение входа, независимые ветвления, повтор пакета и
нулевые выделения проходят на обеих сборках. Факторы среды выполнения и механические
отклики остаются принадлежащими симуляции и обновляются при изменившихся скважностях и открытиях нагрузки.

Насос с регулированием от батареи использует физические тики 100 µs и регулятор скважности 5 ms.
Импульсы вспомогательной нагрузки вызывают измеренную в симуляции просадку шины. Все **761** границ отчёта, переносимого актива и MCP
совпадают. При 15 s SOC равен **0.6269678451**, оставшийся заряд — **31.3483922575 C**,
напряжение на клеммах — **12.6056975839 V**, поляризация — **0.0207555849 V**, а ток разряда —
**0.2052072574 A**. Давление заканчивается на **200828.2935823 Pa** при цели 200000 Pa.
Последняя выборочная ошибка — **-825.4441034 Pa**; интеграл и удерживаемая скважность —
**0.0642978516 / 0.0629221114**. Итоговый остаток энергии — около `2.13e-7 J`.
Отпечаток `40d4fcbab9cad8f8`, итоговый хеш Windows/runtime `803d9adef384cd35`.
Отчёт: `artifacts/reports/battery-regulated-pump.json`. Ёмкость заряда 50 C —
явно малый синтетический проверочный запас, а не измерение батареи OEM.
Каждая граница проверяет изолированную электрическую энергию и отсутствие дублированной работы источника.

Актив v13 сохраняет параметры OCV, сопротивления, ёмкости и теплоты батареи и период, коэффициенты, границы и начальный интеграл
управления скважностью. Повторно подписанные некорректные типы, счётчики, единицы, отсутствующие и
повторяющиеся расширения и подделанные понижения версии отклоняются. Подлинная фикстура регулируемого
насоса v12 сохраняет свой дайджест, отпечаток, физические ссылки и повтор после обновления
в той же среде выполнения. Прежние фикстуры и отпечатки неуправляемых моделей остаются неизменными.
Agent 0.16.0/MCP проверяют обнаружение батареи, полный повтор эксперимента и экспорта, владение скважностью,
недопустимые записи вспомогательной нагрузки, ревизии и независимые ветвления батареи и управления.

Виды батареи, электрики и скважности Unity и тесты жизненного цикла импорта и Play подготовлены.
Фактические свидетельства Editor/Play/Mono/IL2CPP/Player и новые проверки Linux/macOS остаются в ожидании.
Постоянные аффинные параметры батареи, идеальный преобразователь и предписанные расписания вспомогательной нагрузки и клапана
не устанавливают BMS, химию и старение, управление PWM и током, контакторы и неисправности,
механику исполнительных механизмов, полные ECU/TCU, полные DCT/AT, оставшееся поведение двигателя или калибровку
автомобиля. Все параметры остаются `unverified`; полная цель Power! остаётся открытой.

## 2026-09-30: контрольная точка дискретного регулирования давления

Обязательная последовательная команда прошла на Windows x64 с SDK 10.0.401/runtime 10.0.12:

```sh
dotnet run --file tools/Build.cs -- verify
```

- **185/185** управляемых проверок, **146/146** проверок сборок Standard, размещённых на .NET 10,
  и **18/18** групп интеграции MCP на фактическом дочернем сервере.
- **16/16** Zig и **6/6** проверок ABI на C#; все **176** исторических значений совпадают точно.
  Аудит исходников находит ноль файлов C/C++/Lua. Сборка Release: ноль предупреждений и ошибок.
- Журнал: `artifacts/reports/pressure-control-final-2026-09-30.log`.
- Все **15** лабораторий проходят JSON Schema модели; **12** некорректных случаев контроллера
  структурно отклоняются. Дополнительный аудит использует jsonschema 4.25.1 в
  изолированном игнорируемом кеше. Отчёт: `artifacts/reports/pressure-controller-schema-audit.json`.

`pressure_controller` читает гидравлический узел и владеет входом напряжения двигателя постоянного тока.
Выборки происходят в нулевой момент времени и в целых кратных периода, выровненного по тику; напряжение
удерживается между выборками. Первая выборка сохраняет поданный начальный интеграл.
Условное интегрирование не даёт приращений дальше в насыщение напряжения. Четыре
состояния контроллера и удерживаемый вход участвуют в полном откате, отмене,
ветвлениях, хешах и шаге без выделений. Внешние переопределения напряжения отклоняются
с пригодными к действию ошибками `controlled_input`. См. [контракт](HYDRAULIC_PUMP.ru.md#sampled-pressure-regulation).

Независимые численные свидетельства включают отдельно запрограммированный дискретный объект PI/RK4
двигателя, вала и давления. Деление физических тиков пополам при фиксированном периоде управления 10 ms
показывает гладкую сходимость второго порядка к этому дискретному эталону; это не
заявление о сходимости второго порядка к контроллеру непрерывного времени. Точные проверки постоянного
давления проверяют выборку и хранение, порядок концов событий и фазу часов ветвления.
Насыщение и сброс интеграла, некорректные единицы, периоды и владение, ёмкость состояния, откат позднего
арифметического отказа, отмена, независимая память и проверки выделений
выполняются на обеих целевых сборках Core. Недостижимая цель исполняется и повторяется
успешно, но не проходит KPI слежения, пока команда остаётся насыщенной, а интеграл удерживается.

Актив v12 несёт полную запись управления в 80-byte с целью, целым периодом,
коэффициентами, пределами напряжения и начальным интегралом. Типизированное покрытие, ограниченные счётчики, некорректные
единицы и записи, повторяющиеся и отсутствующие расширения и подделанные понижения версии отклоняются.
Подлинная фикстура насоса со сгоранием v11 была снята до изменения писателя; её исходные
SHA-256 и отпечаток остаются фиксированными. Повтор после обновления в той же среде выполнения и физические
ссылки проходят, вместе со всеми предыдущими фикстурами и неизменными неуправляемыми моделями.

Эксперимент `pressure-regulated-pump` использует физические тики 100 µs, выборки управления 5 ms
и уставки 300/350/200 kPa с плановыми возмущениями заполнения и слива сцепления.
Все **757** границ отчёта, переносимого актива и MCP совпадают. При 15 s давление магистрали —
**200550.7972096 Pa** при цели 200000 Pa. Последнее выборочное давление —
**200544.9882311 Pa**, ошибка **-544.9882311 Pa**, интеграл **0.8124749429 V**, а удерживаемое
напряжение — **0.8015751783 V**. Ток двигателя — **0.5964870315 A**, скорость вала насоса —
**2.0526093297 rad/s**. Отпечаток модели `67e8edb13dc42f42`; итоговый хеш состояния Windows/runtime
`44342c02cd41f3c6`. Отчёт: `artifacts/reports/pressure-regulated-pump.json`.
Тесты также отделяют электрическую работу от механических границ привода и нагрузки на
каждой выборке отчёта и проверяют остатки объёма и энергии.

Agent 0.15.0 открывает контракт управления, размерные коэффициенты, ошибки принадлежащего входа и
пример. Реальные тесты MCP исполняют полный повтор эксперимента и экспорта, заблокированные записи напряжения,
обновления уставки, ревизии, ветвления контроллера и независимость родителя.
Unity теперь готовит виды регулятора, датчика и команды и тесты сброса и повтора импорта и Play.
Фактических свидетельств Editor/Play/Mono/IL2CPP или Player получено не было; новая проверка Linux/macOS
также остаётся в ожидании. Предписанные расписания клапанов и идеальные датчик и
источник напряжения не реализуют полные ECU/TCU, батарею и PWM, динамику датчика,
механику исполнительных механизмов, полные DCT/AT, оставшееся поведение двигателя или измеренную калибровку.
Все исследовательские параметры и параметры образцов остаются `unverified`. Полная цель Power! остаётся открытой.

## 2026-09-30: возобновлённая контрольная точка потерь насоса и электрического питания

Владелец возобновил разработку. Изменения исходников проверены локально на Windows x64
с .NET SDK 10.0.401 и runtime 10.0.12 (настроенный переход вперёд `latestPatch`).
Базовый коммит — `d266095`; на момент проверки эти изменения не были зафиксированы.

```sh
dotnet run --file tools/Build.cs -- verify
```

- **174/174** управляемых проверок, **138/138** проверок сборок Standard, размещённых на .NET 10,
  и **17/17** групп MCP на фактическом дочернем сервере.
- **16/16** проверок Zig и **6/6** проверок ABI на C#; все **176** исторических значений совпадают
  точно. Аудит исходников сохраняет ноль файлов C/C++/Lua. Сборка Release: ноль предупреждений и ошибок.
- Журнал: `artifacts/reports/pump-assembly-final-2026-09-30.log`. Одно только более раннее исправление базы
  прошло 165/165, 132/132 и 15/15 в `resume-baseline-2026-09-30.log`.

Предшествующий [запуск CI 35809732259](https://github.com/Water-Run/Power/actions/runs/35809732259)
прошёл на Linux и провалил четыре проверки активов на Windows/macOS. Каждая провалилась только на
жёстко заданном итоговом хеше состояния из исходного прогона фикстуры на Linux, после того как исходное и
обновлённое воспроизведение совпали. Дайджесты файлов фикстур и отпечатки моделей остаются точными.
Тесты теперь сохраняют равенство хешей в той же среде выполнения и используют физические ссылки из
документированных контрольных точек с явными допусками, отражающими опубликованную точность.
Исторические хеши остаются записанными в происхождении фикстур. Этот прогон Windows чинит
наблюдаемый отказ локально; он не устанавливает новый результат CI Linux/macOS.

`HydraulicPumpAssembly` собирает идеальный насос, утечку давления от выхода ко входу и
заземлённое вязкое трение вала. Независимые свидетельства покрывают все знаковые режимы и
тождества пассивной мощности, аналитическое движение демпфированного вала и давления, гладкое уточнение второго порядка,
учёт конечного входа, работу резервуара, независимое интегрирование RK4
ОДУ двигателя RL, вала и давления, аналитическое электрическое равновесие, полный откат позднего отказа,
отмену, ветвления, неизменяемость и шаг без выделений. Обе целевые сборки
выполняют те же проверки. Эксперимент со сгоранием без потерь воспроизводит общие физические наблюдаемые величины исходной лаборатории
в пределах заявленных допусков.

Лаборатория `fired-pump-losses` имеет **89** совпадающих границ отчёта, переносимого актива и MCP.
Её модель насчитывает 60 состояний. При 0.8 s работа насоса — **52.6573534421 J**, теплота утечки —
**8.6081420133 J**, суммарная теплота потерь насоса — **41.0517855370 J**, а тепловой
узел насоса достигает **300.4105178554 K**. Итоговая скорость коленвала — **68.6812975063 rad/s**,
давление магистрали — **1.0581382360 MPa**. Остаток энергии — около `-6.13e-10 J`.
Отпечаток `524661ea3d721bbc`. Отчёт: `artifacts/reports/fired-pump-losses.json`.

Лаборатория `electric-pump` имеет **106** совпадающих границ за 2 s. Её двигатель RL,
отдельный вал насоса, утечка, сопротивление, предохранительный клапан и податливая линия ведут плановые заполнение, слив и повторный захват
сцепления давления. Внешняя гидравлическая работа — **ноль**. Итоговая скорость вала насоса —
**67.0570291504 rad/s**, ток — **5.3148298325 A**, давление магистрали — **0.5606191525 MPa**,
а проскальзывание сцепления ниже `1e-8 rad/s`. Работа насоса — **3.6117807126 J**; теплота утечки —
**0.3597803209 J**. Остаток энергии — около `5.85e-10 J`. Отпечаток `d8f8fedfdce59003`.
Отчёт: `artifacts/reports/electric-pump.json`. Проверки отделяют электрическую работу от
отдельных границ ведомого вала и вала нагрузки и подтверждают, что закрытые клапаны не дают приводу давления
сработать, даже пока работает электрический насос.

Agent 0.14.0 объявляет композицию, единицы, семантику мощности и оба примера.
Неизменная схема JSON и актив v11 несут обычные компоненты; новый формат или
вид компонента не вводился. Четырнадцать лабораторий экспортируются и исполняются в последовательном
инструменте сборки, включая прежде только экспортный отчёт CLI насоса со сгоранием.

Тесты повтора, сброса и очистки импорта и Play Unity подготовлены для обоих новых активов.
`POWER_UNITY_EDITOR` не задан, и закреплённый Editor не найден в стандартном
каталоге установки. Фактических свидетельств Editor/Play/Mono/IL2CPP или настольного Player
получено не было. Новая проверка Linux/macOS также остаётся в ожидании. Постоянные значения потерь,
предписанные команды и все параметры образцов остаются `unverified`; измеренные карты,
динамика батареи, управления, регулятора и поршня, полные DCT/AT и ECU/TCU, оставшееся поведение двигателя,
калиброванные образцы автомобиля и приёмка выпуска остаются незавершёнными.

## 2026-09-22, закрывающая контрольная точка: насос от вала и предохранительный клапан

Добавлены идеальные обратимые объёмные насосы, явные конечные входы и входы из резервуара и
односторонний предохранительный клапан конечной проводимости. Скорости насоса и гидравлические давления входят
в решение Ньютона цилиндра и гидротрансформатора; ёмкости сцепления давления обновляются внутри
итерации ограничений. Принятый перенос вала и жидкости, работа резервуара, эталонный объём
и тепловые потери делят полное транзакционное состояние. JSON и схема, актив v11, агент
0.13.0, обнаружение MCP и лаборатория насоса со сгоранием используют одни и те же определения.

Обязательная последовательная проверка успешно завершилась:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **165/165** управляемых проверок, **132/132** проверок сборок Standard, размещённых на .NET 10,
  и **15/15** групп MCP на фактическом процессе дочернего сервера.
- **16/16** тестов Zig и **6/6** тестов ABI на Python; все **176** сохранённых исторических
  численных значений совпадают точно. Аудит исходников сохраняет ноль файлов C/C++/Lua.
- Компиляция Release: ноль предупреждений и ошибок. Журнал:
  `artifacts/reports/pump-integration-verify.log`.

Независимые свидетельства включают тождества идеальной мощности в обоих направлениях, аналитические
колебания вала и податливости, учёт закрытого входа, обратную прокрутку, реакции насоса через шестерни,
точное затухание предохранительного клапана в средней точке, регулируемое равновесие постоянной нагрузки и
аналитическое решение обратной связи по давлению скользящего сцепления. Уточнения гладкого осциллятора и обратной связи сцепления
приближаются ко второму порядку. Захват, независимость ветвей, отмена,
поздний численный отказ, повтор, отклонение отрицательного давления и шаг без выделений
также проходят. Начальный тест выделений обнаружил выделение в собственном форматировании статуса;
форматирование теперь ограничено отказами, и измеренный горячий цикл выделяет ноль bytes.

Тесты активов сохраняют давление и топологию входа и уставку предохранительного клапана, отклоняют некорректные и
повторяющиеся расширения, недопустимые размерности и счётчики и подделанные понижения версии. Подлинная
фикстура гидравлики со сгоранием v10 сохраняет отпечаток `01b69cb3abe52211` и итоговый хеш
`46a01d103e6159d3` после обновления. Прежние дайджесты и траектории фикстур также проходят.

Лаборатория насоса со сгоранием имеет **89** совпадающих границ отчёта, переносимого актива и MCP за
0.8 s при тиках 50,000-ns. Её 56 сосчитанных состояний включают линию питания 4e-12 m³/Pa,
идеальный насос от коленвала 1e-6 m³/rad и уставку предохранительного клапана 1e6-Pa с проводимостью
1e-9 m³/(s·Pa). Начальная гидравлическая энергия явно равна 3 J. Работа насоса —
**53.9425016232 J**, внешняя гидравлическая работа — **0 J**, теплота предохранительного клапана — **45.0264051429 J**.
Итоговое давление магистрали — **1.0697262404 MPa**, скорость коленвала и турбины — **69.7555356890 rad/s**,
скорость нагрузки — **6.6433843513 rad/s**, температура теплового узла трансмиссии —
**301.5306383749 K**. Остаток полной энергии — `1.0671e-9 J`; остаток эталонного объёма —
`3.0493e-20 m³`. Отпечаток `d0bd8f29a706fd89`, итоговый хеш `572150ab5d66a2f6`.
Отчёт: `artifacts/reports/fired-pump.json`.

Все двенадцать документов лабораторий проходят JSON Schema; десять некорректных случаев насоса и предохранительного клапана
отклоняются. Аудит: `artifacts/reports/pump-schema-audit.json`. Виды портов насоса Studio и
тесты жизненного цикла импорта и Play подготовлены. `POWER_UNITY_EDITOR` не задан; Editor,
Play Mode и IL2CPP остаются непроверенными. Эти управляемые проверки не являются свидетельством Unity.

Разработка здесь приостановлена по просьбе владельца. Потери и управление насоса, динамика золотника
регулятора и поршня исполнительного механизма, полные DCT/AT, ECU/TCU, более богатое поведение двигателя,
калиброванные образцы автомобиля и настольная приёмка остаются незавершёнными. См.
[контракт насоса](HYDRAULIC_PUMP.ru.md) и [статус разработки](DEVELOPMENT_STATUS.ru.md).

## 2026-09-22: гидравлическая сеть и трансмиссия с приводом от давления

Добавлены податливые гидравлические узлы, линейные и регуляризованные турбулентные ограничения,
явные давления резервуаров и сцепления с приводом от давления. Гидравлическое давление и
истории объёма, работы и теплоты участвуют во внутренних пробах захвата и транзакциях
целого пакета. JSON и схема, актив v10, возможности агента 0.12.0 и лаборатория гидравлики со сгоранием
делят эти определения. См. [уравнения и пределы](HYDRAULIC_NETWORK.ru.md).

Проверено локально на Linux:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **154/154** управляемых проверок и **123/123** проверок сборок Standard для Core/Assets на .NET 10.
- **14/14** групп MCP на фактическом процессе дочернего сервера.
- **16/16** Zig и **6/6** проверок ABI на Python; все **176** исторических значений совпадают точно.
- Сборка Release не имеет предупреждений и ошибок; аудит исходников проходит.
- Журнал: `artifacts/reports/hydraulic-integration-verify.log`.

Новые физические свидетельства включают проверки знакового течения, пассивности и диапазона, аналитическую зарядку RC,
закрытое выравнивание, точные тождества работы резервуара и теплоты, независимое интегрирование RK4
нелинейного течения, уточнение давления и импульса сцепления от давления второго порядка,
предварительную нагрузку и захват и освобождение. Отказ после принятой истории гидравлики и сцепления,
отмена, недопустимый вход, ветвления и пакетизация сохраняют полную транзакцию.
Захват и чтение снимков выделяют ноль bytes после прогрева. Слишком большой шаг слива
отклоняет отрицательное манометрическое давление, не меняя состояние.

Переносимый повтор обнаружил опущенное поле давления резервуара во время реализации.
Запись ограничения v10 теперь явно несёт его, и тесты кругового прохода сравнивают
полные физические описатели и каждую границу повтора. Повторно подписанные некорректные записи,
повторяющиеся и отсутствующие расширения, неверные размерности, недопустимые порты исполнительного механизма и понижения версии узла
только с гидравликой отклоняются. Подлинная фикстура v9 с SHA-256
`96a78326ae2f2e8dd4a434fb81fbe88f4a19156cbf13cf069a7bd4e798e93c9f` сохраняет отпечаток
`839d03901973668d` и итоговое состояние `834a679376b7a6fd` при обновлении. Более старые фикстуры остаются.

Лаборатория гидравлики со сгоранием имеет **89** совпадающих границ отчёта, переносимого актива и MCP за
0.8 s при тиках 50,000-ns. Отпечаток `01b69cb3abe52211`, итоговый хеш `46a01d103e6159d3`.
Итоговая скорость коленвала и турбины — 70.94321138 rad/s; скорость нагрузки — 6.75649632 rad/s. Резервуары
поставляют 8 J, ограничения рассеивают 7 J, а запасённая гидравлическая энергия растёт на 1 J.
Теплота гидротрансформатора — 48.80297187 J; теплота блокировки — 32.89304173 J; теплота сцепления и тормоза переключения —
119.31915873 J и 60.16098886 J. Общий тепловой узел достигает 301.34088081 K.
Остаток полной энергии — `1.0896e-9 J`; остаток эталонного объёма — `-1.0804e-18 m³`.
Чистая внешняя работа источника — -65.07102675 J, включая гидравлическое питание, нагрузку и работу
противодавления цилиндра. Это не прямое измерение работы только нагрузки.

Все одиннадцать документов лабораторий проходят схему; десять некорректных гидравлических
контрактов структурно отклоняются. Компилятор добавляет проверки размерности, топологии и диапазона.
Аудит: `artifacts/reports/hydraulic-schema-audit.json`. Гидравлические виды Studio и
тесты импорта и Play подготовлены, но `POWER_UNITY_EDITOR` не задан; фактические Editor,
рендеринг, Play Mode и Player/IL2CPP не проверены. Насосы и регуляторы, динамика поршня и
аккумулятора, полные DCT/AT, двигатель и управление и калиброванные образцы остаются открытыми.

Более ранние описания работы источника ниже теперь явно называют чистую внешнюю работу:
этот учёт включает противодавление цилиндра, поэтому его величину нельзя помечать как
работу выхода только нагрузки. Это исправление описания свидетельств, а не изменение физики.

## 2026-09-22: связанный гидротрансформатор и лаборатория блокировки и переключения со сгоранием

Добавлены четыре явные знаковые карты гидротрансформатора, проверка пассивной интерполяции,
реакции неподвижного статора, теплота жидкости и совместное решение гидротрансформатора и цилиндра, интегрированное
с ограничениями шестерён и событиями сцепления. JSON и схема, переносимый v9, возможности агента
0.11.0 и пример `fired-converter` делят этот контракт. Виды Studio и тесты Editor/Play
подготовлены. См. [CONVERTER_NETWORK.ru.md](CONVERTER_NETWORK.ru.md).

Полная последовательная команда:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

Локальные свидетельства Linux:

- **143/143** управляемых проверок; **114/114** проверок сборок Standard для Core/Assets на .NET 10.
- **13/13** групп MCP на фактическом дочернем сервере.
- **16/16** Zig и **6/6** тестов ABI на Python; все **176** исторических чисел совпадают точно.
- Сборка Release: ноль предупреждений и ошибок; аудит исходников проходит.
- Журнал: `artifacts/reports/converter-integration-verify.log`.

Новые проверки покрывают знаковые карты и непрерывность эталонного звена, баланс статора и энергии,
нарушения внутренней пассивности, строгие единицы, неизменяемое владение точками, отказ переполнения,
аналитическую гидромуфту и стол, уточнение второго порядка, реверс, накат и встречное вращение,
общие порты, направление тепловых и внешних потерь, отражение шестерён и параллельную блокировку. Отказ,
отмена и проверки ветвей сохраняют полное состояние; внутренний захват выделяет ноль
bytes после прогрева. Переносимые проверки отклоняют повторно подписанные плохие счётчики, неверные индексы и единицы,
повторяющиеся карты и понижения версии. Подлинная фикстура v8 сохраняет SHA-256
`6872f857bc521ed114d6eea5837cbb380a01f374ddfe7e829b30afa2c44fe0aa`, отпечаток
`6703f00c995e6b62` и итоговое состояние `b328de221532fbae` при чтении или обновлении. Более старые фикстуры
остаются неизменными.

Эксперимент гидротрансформатора со сгоранием длительностью 0.8-s использует тики 50,000-ns и точно повторяет все **87**
границ через отчёт, переносимый актив и MCP. Отпечаток `839d03901973668d`,
итоговый хеш `834a679376b7a6fd`; скорость насоса и турбины 73.37747546 rad/s и скорость нагрузки
6.98833100 rad/s. Теплота жидкости — 24.27663069 J, теплота блокировки — 22.84709072 J, теплота сцепления переключения —
157.18199410 J и теплота тормоза — 83.42288714 J. Тепловой узел 5 заканчивается на 301.43864301 K,
с остатком полной энергии `3.2969e-11 J`. Чистая внешняя работа источника — -63.19344680 J, включая нагрузку и работу противодавления цилиндра,
тогда как отслеживаемое топливо выделяет 2049.02269691 J. Это синтетические численные выходы.

Исследование из пяти шагов при 50,000/25,000/12,500/6,250/3,125 ns подтверждает сжимающееся совместное
нормированное расстояние итоговой скорости коленвала, теплоты жидкости и теплоты блокировки относительно
самого мелкого прогона, плюс абсолютные разности ниже 0.0002 rad/s или J соответственно. Отдельные
разности теплоты немонотонны вблизи событий сцепления; равномерный связанный порядок сходимости
не заявляется. Самый мелкий прогон даёт 73.37753852 rad/s, 24.27656820 J и 22.84711838 J.
Отдельные гладкие аналитические тесты сохраняют коэффициент уточнения больше 3.9.

Фактические Unity Editor, Play Mode, рендеринг и IL2CPP остаются непроверенными:
`POWER_UNITY_EDITOR` не задан. Полное поведение двигателя, топология DCT/AT, гидравлика,
управление и калиброванные образцы автомобиля остаются открытыми. Квазистационарные карты не устанавливают
динамику жидкости или измеренную характеристику гидротрансформатора.

## 2026-09-22: связанные идеальные шестерни и планетарная трансмиссия со сгоранием

Идеальные шестерни и планетарные ограничения с тремя портами теперь делят электромеханическое
решение, решение цилиндра и сцепления. Прямая проекция ограничений сохраняет совместимое движение
и начальную относительную фазу; средние реакции по портам наблюдаемы и транзакционны.
JSON и схема, актив v8, CLI/MCP и Studio используют одну и ту же топологию. См.
[контракт шестерён и численные пределы](GEAR_NETWORK.ru.md).

Полная последовательная команда прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime
10.0.11 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **131/131** управляемых проверок Core и приложения.
- **105/105** проверок сборок Standard для Core/Assets, размещённых на .NET 10.
- **12/12** групп MCP на фактическом дочернем сервере.
- **16/16** групп Zig, **6/6** тестов ABI на Python и **176** точно совпадающих исторических
  базовых значений. Аудит исходников не находит файлов реализации C/C++ или Lua.
- Сборка Release сообщает ноль предупреждений и ошибок. Журнал: `artifacts/reports/gear-integration-verify.log`.

Девять групп графа сравнивают положительные и отрицательные отношения и свободное планетарное движение и реакции
с независимыми точными эталонами, многоступенчатую приведённую инерцию и упорядочение устойчивых ID,
эквивалентность двигателя RL и теплоты и реагирующего цилиндра, а также аналитическую редукцию и прямой захват
переключения и теплоту. Ограниченный осциллятор демонстрирует сходимость второго порядка и
сохранение энергии. Проверяются полный откат после принятого префикса переключения, отмена,
независимость ветвей, точный пакетный повтор и ноль выделений; покрытие выделений
включает внутренний захват с переменными факторами. Диагностика ранга, начальной скорости, порта,
отношения и неподдерживаемого параметра явны.

Две группы активов покрывают топологию с тремя портами, каждую границу воспроизведения, некорректные счётчики,
отсутствующие, повторяющиеся и неверного вида записи, недопустимые водила и попытки понижения версии шестерён.
Подлинная фикстура сцепления со сгоранием v7 сохраняет отпечаток `197be44884deee90` и итоговый хеш
`28bf5335d8e35cde` после обновления. Более старые фикстуры и модели без шестерён остаются неизменными.
Две управляемые группы интеграции добавляют строгие контракты JSON и агента, поведение ревизий, отмены и
ветвей и различие между успешным исполнением и прохождением KPI.

Новая планетарная лаборатория со сгоранием имеет **84 совпадающие границы** по чередующимся
пакетам, переносимому воспроизведению и MCP. Её эксперимент передачи вверх и вниз длительностью 0.8-second записывает
**-56.83157714 J** чистой внешней работы источника, выделяя **254.52399968 J** в сцеплении солнца и короны и
**156.31560557 J** в тормозе короны. Тепловой узел заканчивается на **302.05419803 K**;
скорости коленвала и нагрузки — **76.81548837 / 7.31576080 rad/s**, корона удерживается. Итоговый
остаток энергии — **2.51020538e-10 J**. Отпечаток — `6703f00c995e6b62`; итоговый хеш —
`b328de221532fbae`. Исходник и отчёт — `assets/labs/fired-planetary.power.json` и
`artifacts/reports/fired-planetary.json`. Параметры остаются синтетическими и `unverified`.
Отключение расписания переключения убирает теплоту сцепления солнца и короны и меняет движение нагрузки.

В Studio есть схематичные виды планетарного ряда с тремя портами и главной передачи с подготовленными тестами импорта,
повтора переключения, сброса и очистки. `POWER_UNITY_EDITOR` не задан: свидетельство Editor/Play/
IL2CPP не заявляется. Полная топология DCT/AT, гидротрансформатор, гидравлика, ECU/TCU,
оставшееся поведение двигателя, измеренная калибровка автомобиля и приёмка выпуска остаются открытыми.

## 2026-09-22: независимые эталоны идеальной шестерни и планетарного ряда

Добавлены неизменяемые примитивы `IdealGearPair` и `SimplePlanetaryGear` для постоянных внешних
моментов. Результаты открывают скорости звеньев, перемещения, реактивные моменты, работу, изменение кинетической
энергии и остаток. Начальные скорости должны удовлетворять ограничению; конечное проскальзывание
синхронизации не выводится. См. [уравнения, знаки и пределы](IDEAL_GEARS.ru.md).

Полная последовательная команда прошла на Linux x64 с кешированными SDK 10.0.400/runtime 10.0.11:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **118/118** управляемых проверок Core и приложения и **94/94** проверок сборок Standard для Core/Assets,
  размещённых на .NET 10; восемь новых групп выполняются на каждой цели Core.
- **11/11** групп MCP на фактическом дочернем сервере, **16/16** групп Zig и **6/6** тестов ABI на Python.
  Все **176** исторических базовых значений совпадают точно; аудит исходников не находит
  файлов реализации C/C++ или Lua.
- Сборка Release не имеет предупреждений и ошибок. Журнал:
  `artifacts/reports/ideal-gear-reference-verify.log`.

Новые проверки покрывают положительные и отрицательные передаточные отношения, приведённую инерцию, баланс импульса
по звеньям, нулевую мощность реакции, независимую динамику сил ограничений планетарного ряда, три
условия удерживаемого звена и прямой привод солнца и короны. Нагрузки удержания и блокировки явны.
Результаты постоянной нагрузки совпадают по разделённым интервалам, включая реверс скорости. Выборка
синусоидальных нагрузок в средней точке сходится к независимым интегралам примерно с четырёхкратным
уменьшением ошибки на каждое деление интервала пополам для обоих примитивов.

Детерминированный обход включает **2,500 случаев на эталон**. **10,000 оценок
каждого примитива** не выделяют управляемую память; независимые параллельные вызывающие делят только
неизменяемые параметры. Недопустимые значения, несовместимые начальные скорости, обусловленность конструктора,
арифметическое переполнение и конечные ошибки взаимного погашения сил отклоняются без частичного результата.
Регрессия высокого отношения сохраняет малую, физически необходимую реакцию, а не теряет
её вычитанием почти равных моментов.

Семантика решателя графа и актива v7 не изменилась; существующие проверки повтора лабораторий, переносимых активов и
MCP остаются проходящими. Эти примитивы ещё не являются связанными компонентами трансмиссии,
инструментами агента, симуляциями переключения или калиброванными моделями. Фактическая проверка Unity
Editor/Play/IL2CPP остаётся в ожидании, как и остальное по двигателю, DCT/AT,
гидравлике, управлению и полным калиброванным целям автомобиля.

## 2026-09-22: связанные сцепления и интеграция нагрузки двигателя со сгоранием

Статические и кинетические реакции сцепления теперь делят электромеханическое решение и решение цилиндра, с
ограниченными внутренними событиями захвата и реверса и направлением теплоты трения. Фаза, средние выходы
и компенсированная теплота транзакционны и хешируются. JSON и схема, CLI/MCP, актив v7 и
Studio потребляют один и тот же компонент; читатели v1–v6 остаются поддерживаемыми. См.
[уравнения и явные численные пределы](CLUTCH_NETWORK.ru.md).

Полная последовательная команда прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime
10.0.11 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **110/110** управляемых проверок Core и приложения.
- **86/86** проверок сборок Standard для Core/Assets, размещённых на .NET 10.
- **11/11** групп интеграции MCP на фактическом дочернем процессе.
- **16/16** групп Zig и **6/6** тестов ABI на Python; все **176** исторических значений
  совпадают точно. Аудит исходников не находит файлов реализации C/C++ или Lua.
- Сборка Release сообщает ноль предупреждений и ошибок. Локальный журнал —
  `artifacts/reports/clutch-integration-verify.log`.

Новые физические свидетельства сравнивают граф с точной `ClutchPair` постоянной нагрузки
через внутреннее включение и реверс, положительные и отрицательные отношения и оба тепловых
назначения. Заблокированные двигатель и ток и траектории давления и топлива реагирующего цилиндра
совпадают с отдельными моделями с аналитически объединённой инерцией. Осциллятор пружины и тормоза
совпадает с кусочным синусоидальным движением через три реверса и итоговый захват в
четвёртой точке поворота; деление тика пополам уменьшает ошибку более чем в 3.7x. Контуры из трёх сцеплений
проверяют избыточные ограничения и одновременное включение с сохранением движения
и энергии. Статическое освобождение требует насыщения; остаток разрешения корня не может создать
ложный второй реверс.

Полный откат на много тиков проверяется после принятого префикса нагрева и захвата и
более поздней численной перегрузки. Плановый повтор, отмена, независимость ветвлений, неизменяемое
владение и ноль выделений сохранены. Проверки выделений включают повторные внутренние
события реверса, исполняя копии кандидатов и переменные факторы. Эти тесты поддерживают
документированный объём решателя, а не произвольную точность гибрида при большом тике.

Новая лаборатория `fired-clutch` имеет 67 точно совпадающих границ отчёта по
чередующимся пакетам, переносимому воспроизведению и MCP. Её отчёт длительностью 0.6-second записывает 96.74607609 J
чистой экспортированной внешней работы, включая нагрузку и противодавление цилиндра, 191.55570747 J теплоты сцепления, итоговую скорость двигателя и нагрузки
68.58488546 rad/s и итоговый остаток энергии 1.79e-10 J. Её отпечаток —
`197be44884deee90`, итоговый хеш состояния — `28bf5335d8e35cde`. Тепловой узел сцепления достигает
300.95777854 K. Исходник и результат — `assets/labs/fired-clutch.power.json` и
`artifacts/reports/fired-clutch.json`; параметры остаются синтетическими и `unverified`.

Круговой проход актива v7 сохраняет ёмкости и каналы, отклоняет некорректные, отсутствующие и повторяющиеся
расширения и недопустимые понижения версии и сохраняет дайджест, отпечаток и повтор после обновления подлинной фикстуры цилиндра со сгоранием v6.
Прежние хеши моделей остаются неизменными.
Строгие проверки JSON и агента сохраняют пригодные к действию ошибки, атомарность входа и ревизии и
различие между успешным исполнением, прохождением KPI и измеренной калибровкой.

Пластины сцепления Studio, именованные выходы фазы и тесты импорта и жизненного цикла подготовлены.
`POWER_UNITY_EDITOR` всё ещё не задан: Editor, рендеринг, Play Mode и IL2CPP остаются
непроверенными. Топология DCT/AT, планетарные ряды, гидротрансформатор, гидравлика, управление,
полное поведение двигателя и калиброванные образцы автомобиля остаются незавершёнными.

## 2026-09-22: управляемый закон сухого сцепления и эталон постоянной нагрузки

Добавлены `DryClutch`, неизменяемый закон статической и кинетической ёмкости момента, и `ClutchPair`,
точный эталон двух инерций или тормоза на землю при постоянной нагрузке. Событие нулевого проскальзывания
разрешается внутри интервала, затем следует ограниченное движение или реверс. Результаты открывают
движение, угловые продвижения, режим реакции, импульс, теплоту, внешнюю работу и изменение энергии.
См. [уравнения, API и границу реализации](CLUTCH_PHYSICS.ru.md).

Последовательная команда прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime 10.0.11
и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **99/99** управляемых проверок Core и приложения и **77/77** проверок сборок Standard,
  размещённых на .NET 10, включая те же десять новых групп сцепления на обеих целях.
- **10/10** групп интеграции MCP на фактическом дочернем процессе.
- **16/16** групп Zig и **6/6** тестов ABI на Python. Все **176** исторических численных
  значений совпадают точно. Аудит исходников находит ноль файлов реализации C/C++ или Lua.
- Сборка Release сообщает ноль предупреждений и ошибок. Полный вывод сохранён локально в
  `artifacts/reports/clutch-kernel-verify.log`.

Физические свидетельства покрывают аналитическое включение, точное статическое распределение нагрузки, срыв,
реверс, события на конце, частичное включение, тормоз на землю и знаковые передаточные отношения.
Тесты независимо проверяют импульс, интегрированную внешнюю работу и абсолютные кинетические
энергии, а не сравнивают только энергетические счётчики реализации. Пара с
инерциями 0.2 и 0.8 kg m2, начальными скоростями 100 и 0 rad/s и скользящей ёмкостью 10 Nm
синхронизируется при 20 rad/s через 1.6 s, выделяя 800 J теплоты.

Решения постоянной нагрузки согласуются по разбиениям интервала, которые пересекают гибридные события.
Синусоидальные нагрузки, замороженные в средней точке, сходятся к независимым интегралам скорости, угла и теплоты
более чем в 3.8x на каждое деление пополам, с максимальной ошибкой самого мелкого шага ниже 2e-5 в
проверенных выходах SI. Детерминированный обход диапазона из 2,000 случаев проверяет сохранение и повторную
оценку. Он нашёл и исправил завышение длительности скольжения на one-ulp во время
реверса. Недопустимые данные и отказы арифметики и разрешения событий не публикуют частичный результат.
Прогретый изолированный путь измерения записывает ноль выделений для 10,000 интервалов.

Это самостоятельный физический примитив Core, **ещё не скомпилированный компонент графа**.
Связь вала, двигателя и цилиндра, ограничения нескольких сцеплений, направление теплоты, транзакционное
гибридное состояние, представление JSON, актива и MCP и интеграция Studio остаются в ожидании.
Существующие отпечатки графа, семь лабораторных экспериментов и семантика актива v6 остаются
неизменными. Их прежние свидетельства сгорания сохранены ниже.

`POWER_UNITY_EDITOR` остаётся не заданным. Эти тесты сборок Standard не устанавливают фактическое
поведение импорта Unity, Play Mode или IL2CPP. Все параметры автомобиля остаются `unverified`;
новый примитив не завершает трансмиссию, управление или калиброванный силовой агрегат.

## 2026-09-22: premixed-сгорание, перенос реагентов и работа нагрузки со сгоранием

К газовым узлам и явным долям резервуара добавлено необязательное отслеживание топлива, свежего воздуха и продуктов,
плюс компонент `premixed_combustion` с привязкой к коленвалу. Предписанная опасность Вибе
потребляет ограничивающие реагенты, хранит необратимую историю коленвала и превращает
химическую энергию в тепловую. Предпросмотр теплоты участвует в сохраняющей работе
коленвала. См. [модель, уравнения и ограничения](PREMIXED_COMBUSTION.ru.md).

Полная последовательная проверка прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime
10.0.11 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **89/89** управляемых проверок Core и приложения.
- **67/67** проверок сборок Standard для Core/Assets, размещённых на .NET 10.
- **10/10** групп интеграции MCP на фактическом дочернем процессе.
- **16/16** групп Zig и **6/6** тестов ABI на Python, включая оба нативных хоста.
- Все **176** исторических нативных значений совпадают точно; найдено ноль исходников C/C++ или Lua.
  Сборка Release сообщает ноль предупреждений и ошибок.

Новые физические свидетельства включают:

- Аналитическую экспозицию Вибе через явные циклы, отрицательные фазы и обёртку цикла.
  Топливо закрытого сосуда, расход свежего воздуха, теплота и температура совпадают с замкнутым
  решением ограничивающего реагента для бедных, богатых, бестопливных и безвоздушных зарядов. Масса и
  полная тепловая плюс химическая энергия проверяются независимо от счётчика теплоты.
- Сохранение составляющих закрытой сети и заполнение и опорожнение резервуара несут
  состав выше по потоку и химическую энтальпию в любом направлении течения. Сосуд постоянной массы
  и постоянной температуры со сбалансированным критическим притоком и оттоком совпадает с экспоненциальной
  заменой смеси в пределах 2e-5 по массовой доле, даже при более чем одном обороте сосуда
  на внешний тик. Это исполняет границу исходящего потока, когда одни скорости чистой массы и
  тепловой энергии не дают полезного шага по времени трассера.
- Независимо написанный эталон RK4 реагирующего цилиндра интегрирует движение коленвала,
  массу, тепловую энергию, топливо и свежий воздух с критическим выбросом. Его решения при 1 и 0.5 microsecond
  различаются менее чем на 1e-9 в нормированном виде. Тики Core 100, 50 и 12.5 microseconds
  уменьшают максимальную нормированную ошибку более чем в 2.8x и затем в 8x, с самой мелкой ниже
  1e-4. Это свидетельство второго порядка без стенки; связь со стенкой остаётся первого порядка.
- Несколько реагирующих цилиндров на общих или связанных валом коленвалах сохраняют полную энергию
  и составляющие, включая изолированные смеси с разными теплотами сгорания и
  стехиометрическими отношениями. Остановка, реверс и обратный проход не могут повторить выделение теплоты;
  отключение сгорания пропускает прямую экспозицию без последующего наверстывания. Наибольший посещённый
  угол коленвала наблюдаем как `burn_frontier_angle`.
- Неудачные плановые изменения момента после частичной реакции откатывают состояние составляющих,
  историю угла и компенсированные учёты. Отмена, независимость пакетов вызывающего,
  изоляция ветвлений, отклонение и восстановление недостаточно разрешённого сгорания и нулевые выделения шага и снимка
  проходят на обеих сборках. Проверяются строгий состав, владение, единицы и
  расширенный бюджет 64 состояний.

[Лаборатория fired-cylinder](../assets/labs/fired-cylinder.power.json) проходит свои KPI
с отпечатком `a10f880d74494677` и **63** совпадающими границами отчёта. JSON/CLI, MCP
и декодированный актив v6 согласуются по каждому каналу на каждой границе, включая два события нагрузки
между временами отчёта. Прогон длительностью 0.6-second записывает **-369.98 J** чистой внешней работы источника,
потребляет **3.265e-5 kg** топлива в реакции и выделяет **1436.67 J**. Итоговая чистая граничная
энергия топлива — **1785.07 J**, топливо также остаётся в камере; эти переходные
числа не являются заявлением об установившемся КПД или экономии топлива. Отключение сгорания убирает
выделение теплоты и даёт существенно меньшую скорость коленвала при той же нагрузке.

Итоговый остаток энергии — приблизительно **-2.11e-9 J**, остаток полной массы — **-1.25e-18 kg**,
остаток топлива — **2.03e-20 kg**, остаток свежего воздуха — **1.41e-18 kg**. Выборочное давление достигает пика
около **2.08 MPa**, температура — **1761 K**. Это синтетические выходы модели;
выборка отчёта 10 ms не устанавливает непрерывный пик давления и температуры.

Актив v6 сохраняет читателей v1–v5. Новые тесты сохраняют определения модели, смеси и сгорания и
повтор, отклоняют неверную, отсутствующую и повторяющуюся семантику расширений и некорректные счётчики и
проверяют дайджест, отпечаток и повтор после обновления подлинной фикстуры v5 до изменения.
[Происхождение фикстуры](../tests/Power.Tests/Fixtures/README.md) записывает её незафиксированную
контрольную точку исходника, не заявляя опубликованный коммит. Существующие отпечатки без реакции
остаются неизменными. Тесты агента покрывают структурированную проверку, недопустимый вход и отмену
без изменения ревизии, устаревшие записи, независимость ветвей, отфильтрованные выходы топлива и теплоты,
восстановление более мелким тиком и различие между успешным исполнением и проваленными KPI.

Схема Draft 2020-12 и все **семь** лабораторий проходят Python `jsonschema`. Восемь
некорректных форм состава и сгорания отклоняются, включая отсутствующие доли, неизвестные
составляющие, неверные единицы, недопустимые доли, отсутствующие параметры сгорания и неуместные или пустые
доли резервуара. Проверки компилятора отдельно обеспечивают суммы долей и совместимость
связанной смеси. Локальные свидетельства — в `artifacts/reports/combustion-verify.log` и
`artifacts/reports/fired-cylinder.json`.

Тесты импорта Unity и Play Mode теперь включают маркер выделения теплоты, сброс и полный
повтор примера со сгоранием. **В Editor они не запускались**: `POWER_UNITY_EDITOR` не задан.
Из тестов сборок Standard не выводится заявление о рендеринге, Mono/IL2CPP или Player.
Постоянные R/gamma, предписанное сгорание и политика передней границы — явные пределы;
дозирование топлива, управление зажиганием, предиктивная химия, подробные впуск и выпуск, механические
потери, трансмиссии, управление и калиброванные образцы автомобиля остаются открытыми.

## 2026-09-22: фазы клапанов по углу коленвала и прокрутка при меняющейся скорости

На газовые ограничения добавлен необязательный `valve_timing` с явными циклами 360/720 градусов,
углами открытия и длительности, пиковым входом и выходом эффективного открытия. Профили следуют фактическому
углу коленвала через ускорение, остановку, реверс и обёртку фазы. Недостаточно разрешённые кулачки
отклоняют весь пакет. См. [уравнения, границы и объём](VALVE_TIMING.ru.md).

Полная последовательная команда прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime
10.0.11 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **76/76** управляемых проверок Core и приложения.
- **57/57** проверок сборок Core/Assets .NET Standard 2.1, размещённых на .NET 10.
- **9/9** групп интеграции MCP на фактическом дочернем процессе.
- **16/16** групп Zig и **6/6** тестов ABI на Python, оба нативных хоста исполнены.
- Все **176** исторических нативных значений совпадают точно; аудит исходников находит ноль файлов C/C++ или
  Lua. Сборка Release сообщает ноль предупреждений и ошибок.

Дополнительные физические свидетельства:

- Замкнутое адиабатическое критическое опорожнение с независимо интегрированной экспозицией клапана sin-squared,
  при +40 и -40 rad/s, проверяет связь фаз с течением через обёртку цикла. Уточнение
  тиков от 1 ms до 0.5 ms уменьшает относительную ошибку массы более чем в 2.8x; 0.125 ms уменьшает
  её ещё более чем в 8x, ниже 1e-7. Учёты энергии и массы проверяются отдельно.
- Независимый эталон RK4 подвижного цилиндра включает работу давления коленвала, критическое течение
  и узкий фазированный кулачок. Траектория пересекает обе границы кулачка. Деление эталонного
  шага от 1 до 0.5 microseconds меняет нормированные результаты менее чем на 1e-10. Тики Core
  200, 100 и 25 microseconds уменьшают ошибку более чем в 2.8x и затем в 8x, с самой мелкой
  ошибкой ниже 1e-6. Свидетельство второго порядка без стенки не меняет документированную
  связь со стенкой первого порядка.
- Точные кинематические проверки постоянного момента проверяют открытие при замедлении и реверсе; неподвижные
  и отключённые клапаны сохраняют документированное поведение. Тик, покрывающий весь узкий
  кулачок с закрытыми концами, должен отказать и откатиться. Уменьшение тика разрешает его течение.
- Отмена, неудачные расписания, независимость пакетов вызывающего, изоляция ветвлений, некорректные
  параметры фаз и шаг и снимки без выделений проходят на обеих сборках.

[Лаборатория с фазами по коленвалу](../assets/labs/crank-timed-cylinder.power.json) проходит все
KPI с отпечатком `38f0437eac4def69` и **63** совпадающими границами отчёта. JSON/CLI,
MCP и декодированный актив v5 согласуются на каждой границе, включая два события момента между
временами отчёта. Итоговый остаток энергии — приблизительно **8.53e-10 J**, остаток массы —
**-2.87e-18 kg**. Выборочная скорость коленвала лежит от **53.25 до 63.34 rad/s**, а открытие
независимо проверяется по углу коленвала. Это численные проверки синтетических
параметров, а не калибровка.

Актив v5 сохраняет читателей v1–v4. Тесты отклоняют некорректные счётчики, повторяющиеся и неверные записи
фаз и удалённую семантику фаз и проверяют подлинную фикстуру v4 до изменения
с её исходным дайджестом, отпечатком и повтором после обновления. Происхождение фикстуры записано
[в заметках о фикстурах](../tests/Power.Tests/Fixtures/README.md). Прежние отпечатки моделей
остаются неизменными. Тесты MCP также сохраняют состояние и ревизию при недопустимом пиковом входе, а
проверки приложения отличают успешное исполнение от проваленных KPI и демонстрируют
восстановление после отказа среды выполнения на узком кулачке пересозданием с меньшим тиком.

Схема Draft 2020-12 и все **шесть** документов лабораторий проходят Python `jsonschema`.
Шесть некорректных форм фаз отклоняются, включая отсутствующие поля, лишние поля профиля,
неверные единицы, недопустимое размещение компонента и пустые фазы. Тесты компилятора отдельно
покрывают ограничения цикла, диапазона и топологии.

Свидетельство — локальное исполнение Linux, записанное в `artifacts/reports/valve-timing-verify.log`
и `artifacts/reports/crank-timed-cylinder.json`. Новые тесты импорта и Play Unity проверяют фазированные
маркеры, сброс и повтор, но **в Editor не запускались**: `POWER_UNITY_EDITOR`
не задан. Из управляемых проверок не выводится результат Editor, рендеринга, Mono/IL2CPP или настольного Player.
Сгорание, полное поведение двигателя, трансмиссии, управление и калиброванные образцы автомобиля
остаются открытыми; все исследовательские параметры остаются `unverified`.

## 2026-09-22: газообмен подвижного цилиндра и сохраняющая работа коленвала

Добавлен `gas_cylinder`, компонент геометрии, соединяющий вращательный коленвал и газовую
камеру с независимыми массой и внутренней энергией. Начальный объём выводится из положения коленвала
и геометрии; неоднозначные объём и владение отклоняются. Газообмен, работа коленвала
и перенос со стенкой идут через откат целого пакета, ветвления и отмену.
Те же определения принимаются JSON, CLI, MCP и переносимым активом v4, читатели v1/v2/v3
сохранены. См. [уравнения и контракт](MOVING_CYLINDER.ru.md).

Полная последовательная проверка прошла на Linux x64 с кешированными .NET SDK 10.0.400/runtime
10.0.11 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **68/68** управляемых проверок Core и приложения.
- **51/51** проверок сборок Core/Assets .NET Standard 2.1, размещённых на .NET 10.
- **8/8** групп интеграции MCP на фактическом дочернем процессе.
- **16/16** групп Zig и **6/6** тестов ABI на Python, оба нативных хоста исполнены.
- Все **176** исходных нативных базовых значений совпадают точно; опись исходников содержит
  ноль файлов C/C++ и Lua. Сборка Release сообщает ноль предупреждений и ошибок.

Новые проверки физики покрывают:

- Согласие закрытого клапана с эталоном закрытого цилиндра при прямом и обратном
  вращении, мёртвых точках и крошечных тиках; постоянную массу и сохранённую энергию.
- Движение открытого критического течения в сравнении с независимо написанным интегрированием RK4
  ОДУ массы, энергии и коленвала. Его уравнения геометрии и течения не вызывают проверяемые
  вспомогательные функции Core. Деление эталонного шага от 1 до 0.5 microseconds меняет
  нормированные результаты менее чем на 1e-10. Уменьшение тика Core от 200 до 100 microseconds
  уменьшает ошибку гладкого течения более чем в 3x; 25 microseconds уменьшает её ещё более чем в
  10x и остаётся ниже 1e-6 в относительном виде.
- Уточнение со связью стенки оценивается отдельно как первый порядок: те же уточнения
  уменьшают ошибку более чем в 1.7x и 3x соответственно, с самой мелкой ошибкой ниже 1e-5 в относительном виде.
- Общие и связанные коленвалы, смешанные закрытые и открытые цилиндры, газовые связи, теплоту стенки и полные
  учёты энергии и массы. Неудачные плановые изменения момента восстанавливают все более ранние тики и
  входы; отмена, изоляция ветвлений и нулевые выделения шага и снимка проходят.

Новая лаборатория прокрутки имеет отпечаток `dd62971021fa06e6` и **28** границ повтора,
все одинаковы между отчётами эксперимента JSON, декодированными активами и фактическим
экспортом MCP. Она явно впускает и выпускает газ, пока камера движется. Итоговый остаток энергии —
`2.9882230023758893e-10 J`; остаток массы — `1.463672932855431e-18 kg`.
Это численные наблюдения сохранения для синтетических параметров, а не калибровка.
Предшествующие четыре отчёта лабораторий сохраняют свои отпечатки и проходят повтор и KPI.

Переносимое покрытие включает смешанные старые и новые записи цилиндра, точный круговой проход геометрии,
расширения неверного типа, повторяющиеся и отсутствующие, недопустимые счётчики и отклонение записей подвижного цилиндра
под более старыми версиями. Сохранённая фикстура фиксированного объёма v3 сохраняет отпечаток
`eeb18a7f1dc76175` и повтор после перекодирования v4. Происхождение исходника и дайджеста фикстуры
записано в [фикстурах](../tests/Power.Tests/Fixtures/README.md).

Схема Draft 2020-12 и все пять лабораторий проходят Python `jsonschema`; шесть некорректных
документов подвижного цилиндра отклоняются. Тесты агента покрывают ошибки геометрии, владение камерой,
ограниченный нелинейный отказ без изменения ревизии и состояния и восстановление.
Журналы — `artifacts/reports/moving-cylinder-verify.log` и
`artifacts/reports/moving-cylinder-schema.log`; эксперимент —
`artifacts/reports/moving-cylinder.json`.

Тесты движущегося поршня, импорта и Play Unity подготовлены, но не исполнены: `POWER_UNITY_EDITOR`
не задан. Unity Editor/Play/рендеринг, Mono/IL2CPP, упаковка Player и исполнение этого инкремента
на Windows/macOS остаются непроверенными. Открытия ограничений по времени не
реализуют фазы клапанов по углу коленвала. Сгорание, полное поведение цикла двигателя, трансмиссии,
управление и калиброванные образцы автомобиля остаются открытыми; полная цель Power!
не завершена.


## 2026-09-22: интеграция конечной газовой сети в JSON, актив и агента

Контрольная точка Core на `69bc1c4` была проверена до изменений: **53/53 управляемых,
41/41 сборок Standard и 6/6 групп MCP**. Существующие уравнения решателя,
построение отпечатка и физические пределы в этом инкременте не изменились.

Затем полная последовательная проверка прошла на Linux x64 с кешированными закреплёнными .NET SDK
10.0.400 и Zig 0.15.2:

```sh
.cache/dotnet/dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify
```

- **60/60** проверок Core и приложения .NET 10.
- **45/45** проверок сборок Core/Assets .NET Standard 2.1, размещённых на .NET 10.
- **7/7** групп интеграции MCP на фактическом дочернем сервере.
- **16/16** нативных групп Zig и **6/6** тестов ABI на Python; оба нативных хоста исполнены.
- Все **176** исходных нативных базовых значений совпадают точно; ноль файлов C/C++ и Lua.
- Компиляция Release: **ноль предупреждений и ноль ошибок**.

Четыре отчёта лабораторий проходят KPI и повтор: электротепловой (11 границ),
тепловая сеть (11), закрытый цилиндр (21) и газовая сеть (14). Газовый документ
компилируется в тот же отпечаток, что и независимо собранное определение Core:
`eeb18a7f1dc76175`. Отчёты JSON, воспроизведение декодированного v3 и фактический экспорт MCP согласуются на
каждой газовой границе отчёта, включая события клапана между границами выборки. Проверки остатков массы
и энергии используют абсолютные пределы 1e-14 kg и 1e-6 J соответственно;
тест также восстанавливает обмен энергии резервуара из состояний камеры и стенки.

Переносимые проверки включают смешанную топологию газа, цилиндра и теплоты, состав газа не по умолчанию,
единицы не SI, владение, границы расписания, отмену и отказ в середине пакета
с откатом курсора событий. Корректно перехешированные, но недопустимые файлы покрывают счётчики,
отсутствующие, повторяющиеся и неверного типа записи расширений, отклонение газа старой версии и устаревшие
отпечатки. Подлинные фикстуры v1 и цилиндра v2 сохраняют исходный отпечаток
и поведение повтора после перекодирования v3; коммит исходника и хеш фикстуры v2
записаны в [фикстурах](../tests/Power.Tests/Fixtures/README.md).

Проверки агента покрывают обнаруживаемость, границы начального и планового открытия, атомарность недопустимого входа,
конфликты ревизий, отмену, независимость ветвей и различие
между успешным вызовом и проваленным KPI. Отдельно Python `jsonschema` проверил
опубликованную схему Draft 2020-12, все четыре документа лабораторий и вариант фиксированного открытия
и отклонил двенадцать некорректных случаев газового документа.

Журналы: `artifacts/reports/gas-integration-baseline.log`,
`artifacts/reports/gas-integration-verify.log` и
`artifacts/reports/gas-integration-schema.log`. Отчёты и сгенерированные активы Unity
остаются воспроизводимыми артефактами сборки, а не исходными фикстурами.

`POWER_UNITY_EDITOR` не задан. Схематичные газовые виды, тесты импорта и тест жизненного цикла и повтора Play Mode
подготовлены, но **в Unity не исполнены**. Editor/Play/рендеринг,
Mono/IL2CPP, упаковка Player и исполнение этого инкремента на Windows/macOS остаются
непроверенными. Полная физика цикла двигателя, трансмиссии, управление и калибровка автомобиля
остаются открытыми; параметры образцов остаются `unverified`.

## 2026-09-19: инструменты Python сняты, нативная проверка перенесена на C#

В репозитории больше нет Python. `tools/Install Zig.py`, `tools/VerifyNative.py`,
`legacy/native/tools/model_lab.py` и их тесты перенесены на C# и включены в
однофайловый инструмент сборки `tools/Build.cs` (файловые приложения .NET 10 допускают один исходный файл).
Хост ctypes стал P/Invoke. Атрибуты внешнего потребителя ABI не изменились. Установщик Zig
использует встроенный экстрактор ZIP на Windows и поручает платформы `tar.xz` системному
`tar`. CI и документы обновлены в том же изменении.

Локальная последовательная проверка на Windows x64 (`install-zig` + `native-verify`):

- Аудит исходников: 0 файлов C/C++, 0 файлов Lua, 35 исходников Zig, 38 записей манифеста миграции.
- Полный `verify` (Windows x64, локально, последовательно): 53/53 управляемых проверок, 41/41 проверок сборки .NET Standard,
  6/6 групп интеграции MCP, 16/16 нативных тестов Zig. Выполняются `power_host` и `power_model_host`.
- 6/6 перенесённых тестов ABI на C# проходят, включая очистку 70 неудачных слотов компиляции, отклонение 15 мутаций документа
  и код выхода 2 при провале KPI.
- Сравнение с базой: **176/176** исходных базовых значений C совпадают точно (максимальная абсолютная ошибка 0.0).

## 2026-09-14: контрольная точка скомпилированной газовой сети в Core

Восстановлена работа WSL через `4a81716` и её незавершённая интеграция Core. Контрольная
точка теперь компилирует сети только из газа и смешанные газовые и тепловые сети, проверяет состав
и диапазоны открытия и включает состояние массы и внутренней энергии и учёты резервуара в
снимки, хеши, ветвления и откат целого пакета. Сохраняющий ограничитель ступени не даёт
изолированной выравнивающейся паре колебаться через равновесие. Неизменные закрытый
цилиндр и линейные модели сохраняют прежние отпечатки и поведение повтора.

Последовательная проверка закреплённым кешированным .NET SDK 10.0.400 на Linux x64:

- **53/53** проверок Core и приложения .NET 10.
- **41/41** проверок сборок Core/Assets .NET Standard 2.1 на .NET 10.
- **6/6** групп интеграции MCP на фактическом дочернем сервере.
- Существующие отчёты повтора электротеплового, теплового и цилиндрового экспериментов проходят.
- Нативные группы Zig и шесть тестов ABI на Python проходят; все **176** исходных базовых значений
  совпадают точно. Аудит исходников: ноль файлов C/C++ и ноль файлов Lua.

Свидетельства, специфичные для газа, включают физику критического и докритического сопла, аналитическое опорожнение сосуда
и уточнение, энтальпию заполнения резервуара, обратное течение, сохранение массы и энергии закрытой сети,
аналитический обмен со стенкой за конечное время, изоляцию закрытого клапана,
отклонение диапазона входа и расписания, наблюдаемое переполнение, отказ и восстановление в середине пакета, эквивалентность ветвей
и пакетизации, неизменяемую компиляцию и нулевые выделения шага и снимка.
Отклонение актива v1/v2 проверяется, чтобы не терять неподдерживаемые газовые поля.

Численный метод и оставшийся объём — в [GAS_NETWORK.ru.md](GAS_NETWORK.ru.md).
У этой контрольной точки есть локальные свидетельства Linux; текущий статус CI Windows/macOS нужно читать
из рабочего процесса её коммита. Unity Editor/Play/IL2CPP и калиброванное поведение автомобиля
остаются непроверенными. Более ранняя отдельная запись ниже описывает предшествующий коммит.

## 2026-09-14: физика газообмена (отдельно)

Добавлен первый срез инкремента газообмена **только как физика**: `IdealGas`,
`GasVolumeState` и `Orifice` в `src/Power.Core/GasExchange.cs`. Конечные объёмы теперь
несут массу и внутреннюю энергию как независимые состояния, а отверстие реализует
стандартные изоэнтропические соотношения сопла в обоих направлениях с коэффициентом расхода и
безразмерной долей открытия. `Numeric.Expm1` и `Numeric.Log1p` вынесены из
`CylinderPhysics` и используются совместно; реализации не изменились, и каждый существующий
хеш состояния цилиндра, отпечаток модели и граница повтора по-прежнему совпадают.

**Ни вид узла, ни вид компонента, ни канал, ни поле схемы, ни версия актива не изменились.** Документ модели
по-прежнему не может содержать конечный газовый объём, а поверхности CLI, MCP и Unity
не затронуты. Предложенный метод расщепления с течением backward-Euler остаётся непроверенным и
не принятым. Уравнения, численные пределы и
полный список контрактов, которые не вошли, — в [газообмене](GAS_EXCHANGE.ru.md).

Шесть новых аналитических проверок в `tests/Power.Tests/GasChecks.cs`, каждая написана против
независимой замкнутой формы, а не записанного выхода: непрерывность критического режима и монотонность функции течения
для gamma в {1.1, 1.3, 1.4, 5/3}; 54 случая сопла против сжимаемых
соотношений массового расхода NASA; контракты отверстия, включая точную антисимметрию обратного течения, изоляцию закрытого клапана
и отклонённые состояния; адиабатическое опорожнение сосуда против аналитического изоэнтропического
решения до 1e-9 в относительном виде; тождество заполнения резервуара dU = cp*T_supply*dm с
пределом откачанного сосуда T -> gamma*T_supply; и сохранение двух закрытых объёмов до 1e-14
в относительном виде по массе и 1e-12 по энергии с выравниванием давления.

Полная последовательная `dotnet run --file tools/Build.cs -p:UseSharedCompilation=false -- verify`
прошла на Linux x64 с кешированными закреплёнными .NET SDK 10.0.400 и Zig 0.15.2: **44/44 управляемых
проверок** (38 до этого изменения), **26/26 проверок обращённых к Unity сборок .NET Standard 2.1**,
**6/6 групп процессов MCP**, три отчёта экспериментов с 11, 11 и 21 границами повтора,
**16/16 нативных групп Zig** и тесты внешнего ABI на Python. Оба хоста Zig работали
против фактической общей библиотеки, аудит исходников сообщил `c_source_files: 0` и
`lua_files: 0`, и все **176 базовых значений совпали с исходным двоичным файлом C точно**
(максимальная абсолютная ошибка 0.0). Журнал — `artifacts/reports/gas-exchange-verify.log`.

Windows и macOS для этого изменения не исполнялись, а проверка Unity Editor, Play Mode, рендеринга
и IL2CPP остаётся в ожидании, как и прежде. Параметры образцов остаются `unverified`.

## 2026-09-11: очистка упаковки Lua

Удалены оставшийся запускатель LuaInstaller и его устаревший README упаковки.
Запускатель зависел от так и не реализованного моста `power_native` и не имел
активных вызывающих сборки или среды выполнения. Исходные пути и хеши SHA-256
сохранены в [манифесте миграции](../legacy/native/migration-manifest.json)
и совпадают с файлами на записанной ревизии исходника. Исторические проектные
документы сохраняют своё происхождение; их предложения по Lua сняты.

Аудит исходников теперь отклоняет исходный код, байткод и пакеты Lua в дополнение к
исходникам и заголовкам C/C++ и сообщает `lua_files: 0`. Временные неотслеживаемые
пробы `.lua`, `.luau`, `.luac`, `.rockspec`, `.rock` и `.LUA` в верхнем регистре каждая
дали код выхода отказа и структурированную ошибку, указывающую файл;
чистое дерево после этого прошло.

Полная последовательная `dotnet run --file tools/Build.cs -- verify` прошла на Linux x64:
**38/38 управляемых, 26/26 сборок .NET Standard, 6/6 MCP, 16/16 Zig и 6/6 проверок ABI на Python**.
Оба нативных хоста работали, и все 176 базовых значений совпали точно.
Журнал — `artifacts/reports/lua-removal-verify.log`. Поведение Core, свидетельства образцов
и файлы лицензий не изменились. Unity Editor не исполнялся.

## 2026-09-11: миграция нативного кода на Zig

Владелец возобновил миграцию нативного языка 2026-09-10. Все **26 файлов реализации, тестов и хоста C
и 12 заголовков** заменены на Zig. [Манифест миграции](../legacy/native/migration-manifest.json) записывает исходную
ревизию Git, пути файлов и хеши SHA-256. Исходников и заголовков C/C++ в
описи исходников репозитория не осталось; корневая команда проверки обеспечивает
это ограничение. Файлы лицензии и исключения и свидетельства образцов сохранены.

Полная последовательная `dotnet run --file tools/Build.cs -- verify` прошла на Linux x64
с кешированными закреплёнными .NET SDK 10.0.400 и Zig 0.15.2: **38/38 управляемых
проверок, 26/26 проверок обращённых к Unity сборок .NET Standard 2.1,
6/6 групп процессов MCP, 16/16 нативных групп Zig и 6/6 тестов внешнего ABI на Python**.
Нативный набор также прошёл все 16 групп в Debug с включёнными проверками безопасности.
Оба хоста Zig работали против фактической общей библиотеки. Библиотека
экспортирует только `pwr_get_api` и не имеет неразрешённых символов ELF. Все **176 значений
в 11 электротепловых моментах выборки точно совпали** с исходным двоичным файлом C на
этом хосте, с тем же отпечатком модели и контрактами каналов.
Сравнение фикстур разных цепочек инструментов по-прежнему использует явные допуски, а
повтор того же двоичного файла должен совпадать точно. Отчёты —
`artifacts/reports/zig-migration-verify.log`, `native-verification.json` и
`native-electrothermal.json`.

Кросс-компиляция библиотеки и хоста ReleaseSafe также прошла для **x86_64 Windows**
и **aarch64 macOS**. Кросс-компиляция не является свидетельством исполнения на этих
системах. Локальные журналы — `artifacts/reports/zig-cross-windows.log` и
`zig-cross-macos.log`.

GitHub Actions затем успешно завершил фактическую проверку на
**Linux x64, Windows x64 и macOS arm64**, каждый прошёл все **38/38 управляемых,
26/26 сборок .NET Standard, 6/6 MCP, 16/16 Zig и 6/6 проверок ABI на Python**.
Оба хоста общей библиотеки работали на каждой платформе. Все 176 нативных базовых значений
совпали точно на всех трёх исполнителях, и их описи исходников содержали
ноль исходников или заголовков C/C++. Свидетельство:
[запуск 34549950147](https://github.com/Water-Run/Power/actions/runs/34549950147),
коммит кода [`dd3de10`](https://github.com/Water-Run/Power/commit/dd3de10294949c8b2ffb49afc02a9c70b5808c00).
Извлечение Windows закрепляет файлы Zig на LF; проверка macOS использует встроенные
заглушки Darwin в Zig, чтобы избежать несовместимости более нового Apple SDK, описанной в
[заметках о нативной сборке](NATIVE_ZIG.ru.md#build-and-maintenance). Полные журналы заданий
сохранены локально в `artifacts/reports/zig-ci-34549950147-{linux,windows,macos}.log`,
с метаданными запуска в `zig-ci-34549950147.json`. Последующие исправления документации и
комментариев не меняют исполняемый код.

Нативный набор дополнительно покрывает прежде не собиравшийся модуль автоматического силового агрегата,
включая повтор, учёт энергии, просадку напряжения и откат транзакции,
плюс параллельную обработку времени жизни SDK. Три исторических точки входа тестов
молча возвращали успех при проваленных проверках; порт исправляет распространение и
разделяет сценарии установившегося сгорания, ограничителя и противодавления двигателя.
Сохранённые уравнения и
исправленная экспериментальная постановка — в [заметках о миграции](NATIVE_ZIG.ru.md). Одного результата CTest было недостаточно
из-за этих скрытых отказов.

Эта миграция не завершает управляемые цели двигателя и трансмиссии и не
устанавливает калибровку автомобиля. Unity Editor, Play Mode, рендеринг, Mono и
IL2CPP не исполнялись. Вся калибровка образцов остаётся `unverified`.


## 2026-09-08: инкремент закрытого цилиндра

Последовательный `tools/Build.cs verify` прошёл на Linux x64 с SDK 10.0.400 и runtime 10.0.11: **38/38 управляемых проверок, 26/26 проверок фактических сборок .NET Standard 2.1 и 6/6 групп интеграции процессов MCP**. Компиляция Release сообщила ноль предупреждений и ошибок. Журнал — `artifacts/reports/cylinder-verify.log`; все три документа лабораторий JSON также прошли опубликованную JSON Schema локальным проверяющим `jsonschema`.

Новые проверки покрывают аналитическую геометрию кривошипно-ползунного механизма и производные, тождества состояния идеального газа, двухсекундные прогоны сохранения с противодавлением и без него, сходимость второго порядка при уточнении шага, обратное вращение, крошечные шаги и мёртвые точки, общие и связанные коленвалы с электрическими и тепловыми компонентами, откат нелинейного отказа, отмену, ветвления, единицы, некорректные расширения цилиндра и нулевые управляемые выделения в установившемся шаге и снимках. Сохранённая фикстура v1 декодируется, сохраняет исходный линейный отпечаток и повторяется одинаково после экспорта v2.

GitHub Actions повторил ту же проверку успешно на **Windows, macOS и Linux**, с проверками 38/38, 26/26 и 6/6 и нулём предупреждений и ошибок на каждой платформе. Свидетельство: [запуск 34176008291](https://github.com/Water-Run/Power/actions/runs/34176008291), коммит кода [`6209df2`](https://github.com/Water-Run/Power/commit/6209df22876f9928ddc04a1a32845cd7efe087da). Полные журналы заданий и метаданные статуса сохранены локально как `artifacts/reports/github-actions-34176008291.log` и `.json`. Последующее обновление документации не меняет исполняемый код.

Синтетический эксперимент цилиндра прошёл итоговые KPI и точно повторился на 21 границе через JSON, воспроизведение актива и фактический дочерний сервер MCP. Результаты Linux: отпечаток `c64b61efdb827680`, итоговая скорость `153.00340249454544 rad/s`, давление `118835.36885412445 Pa`, температура `315.16234058802814 K`, итоговый остаток энергии `8.7464e-10 J` и максимальный выборочный абсолютный остаток `8.9570e-10 J`. Полный отчёт: `artifacts/reports/sealed-cylinder.json`. Эти значения устанавливают численное свидетельство для этого эталона закрытого идеального газа, а не калибровку двигателя.

Импортёр Unity и тесты Play теперь включают актив цилиндра и схематичное движение поршня, но **не исполнялись**. Свидетельства Unity Editor, Mono, рендеринга и IL2CPP остаются в ожидании. Активный стек остаётся C#/Unity; будущее направление переписывания на Zig не вводит нативную среду выполнения в этом инкременте.

## Контрольная точка паузы: 2026-09-08

Владелец запросил завершение и паузу разработки после инкремента цилиндра. Исполняемый исходник остаётся на проверенном коммите кода `6209df2`; более поздние коммиты обновляют только документацию. Предполагавшееся расширение газообмена не применялось, не собиралось и не публиковалось. Его [заметки о возобновлении](NEXT_ENGINE_STEP.ru.md) отличают предложенную работу от реализованных возможностей. Для этой контрольной точки только документации дальнейшая сборка не требовалась. Возобновляйте разработку только после явного указания владельца.

## Историческая база: 2026-09-07

Среда: 2026-09-07, Linux x64, .NET SDK 10.0.400, runtime .NET 10.0.11. Исполненный результат — вывод `tools/Build.cs verify` и сгенерированные отчёты.

Управляемая база на ту дату: прошли 30/30 проверок ядра, активов и агента, 19/19 проверок сборки стандартной библиотеки и 5/5 групп интеграции процессов MCP. Сборка Release сообщила 0 предупреждений и 0 ошибок. Живой процесс MCP обнаружил 12 инструментов и проверил схемы входа и выхода. Ответы успеха и ошибки проверены на обязательные поля выхода и совместимый текстовый результат. Сырой журнал — `artifacts/reports/managed-verification.log`.

## Свидетельства, записанные тогда

- Core и Assets скомпилированы и для `net10.0`, и для `netstandard2.1`.
- Аналитические проверки покрыли постоянный момент, отклик RL и тепловое равновесие. Деление шага пополам проверило механическую сходимость второго порядка и тепловую сходимость первого порядка.
- Положительные и отрицательные отношения проверены для обобщённого импульса, теплоты демпфирования и сохранения. Рекуперативное торможение проверено на отрицательный ток и уменьшение работы источника.
- Отклонение входа, переполнение более позднего тика, отмена заранее и проверки ёмкости буфера подтвердили, что состояние и данные вызывающего не изменяются частично.
- Проверены согласие владения описанием модели, параллельных независимых экземпляров, ветвлений полного состояния и шага по тику против пакетного шага.
- Счётчик выделений потока .NET измерил 0 управляемых выделений для горячего пути ядра из входа, шага и снимка вместе. Этот счёт исключает компиляцию, отчёты и UI Unity.
- Кодирование и декодирование актива сохранили исходник, модель и события. Повреждённый дайджест, подделанные счётчики, плохая версия формата, плохой отпечаток модели и лишние байты были отклонены.
- Плановые входы покрыли нулевой момент времени, конец пакета и события внутри пакета представления. Более поздний численный отказ откатил весь пакет. Воспроизведение актива измерило 0 управляемых выделений, когда каждый тик нёс изменение входа. Отмена сохранила курсор событий.
- Отчёты JSON и импортированные активы сравнили хеши состояния и значения выходов на каждой границе отчёта, включая события, которые не попадают на границу представления 20 ms.
- Те же проверки физики загрузили фактические DLL .NET Standard 2.1, скопированные для Unity, и проверили их целевой каркас. Хост всё ещё был .NET 10, поэтому это не показывает, что Mono или IL2CPP прошли.
- Проверки агента покрыли структурированную диагностику полей, отфильтрованные снимки, предел сессий, параллельные конфликты ревизий, отмену, изоляцию ветвлений родителя и потомка, жизненный цикл и компактные отчёты.
- Официальный клиент MCP запустил реальный дочерний процесс сервера и завершил обнаружение 12 инструментов, схемы входа и выхода, восстановление после ошибок, операции сессии, полный эксперимент и экспорт актива. Дайджест файла проверен после декодирования Base64, а импортированное воспроизведение сравнено с итоговым состоянием эксперимента MCP.

Эксперимент electrothermal по умолчанию выполняется 10 seconds, падает до 4 V при 5 seconds и возвращается к 24 V при 6 seconds. Два размера пакета согласуются побитово на 11 границах. Типичные итоговые значения — около двигателя `29.74182442 rad/s`, нагрузки `9.91394147 rad/s` и температуры двигателя `302.4760663 K`. Порог остатка энергии — `1e-5 J`. Хеши повтора сравниваются только для того же двоичного файла, среды выполнения и архитектуры. Числа разных сред выполнения используют допуск.

Эксперимент теплообмена использует узлы 42/77, без внешнего входа и с шагом 7 ms, и выполняется 7 seconds. Два размера пакета согласуются на 11 границах. Итоговая температура отличается от дискретного решения backward-Euler менее чем на `1e-9 K`, от непрерывного аналитического решения менее чем на `0.004 K`, а ошибка полной энергии меньше `1e-7 J`. Два отчёта — `artifacts/reports/electrothermal.json` и `thermal-network.json`.

## Воспроизведение

```sh
dotnet run --file tools/Build.cs -- verify
```

Эти проверки — консольные программы приёмки, которые исполняют утверждения в Release. Они не зависят от пустых тестов `Debug.Assert`. Им не нужны Unity, Python или исходная библиотека C. Хост нативной проверки и установщик Zig перенесены в тот же инструмент сборки .NET 2026-09-19 (C# P/Invoke). Проект MCP использует официальный пакет NuGet, а `packages.lock.json` закрепляет разрешение.

GitHub Actions завершил ту же управляемую приёмку на Windows, macOS и Linux: 30/30, 19/19 и 5/5 на каждой платформе. Свидетельство — коммит кода [`aea6136`](https://github.com/Water-Run/Power/commit/aea6136bbdcbeaea91d63836d947637e7eac730e) и [запуск 34087686661](https://github.com/Water-Run/Power/actions/runs/34087686661). `artifacts/reports/github-actions-34087686661.log` и `.json` хранятся локально и содержат вывод заданий и итоговый статус. Дальнейшая локальная приёмка выполнена из чистой копии исходников без кеша и без сгенерированных сборок. Её журнал — `github-clean-checkout.log`.

Ссылки на репозиторий и свидетельства CI публичны. Разработка возобновилась 2026-09-08; более ранние записи ниже называют собственные проверенные базы.

Обновление публикации GPL добавило уведомления о лицензии, не меняя содержимое исполняемого исходника; сравнение с предшествующим коммитом подтвердило, что все 90 правок исходников и сборки были только уведомлениями. Свежая последовательная проверка прошла 30/30 управляемых проверок, 19/19 проверок обращённых к Unity сборок и 5/5 групп интеграции MCP, с нулём предупреждений или ошибок сборки. Её журнал — `artifacts/reports/license-verification.log`. Это не добавляет свидетельств проверки Unity Editor или Player.

## Ещё не полученные свидетельства

В этой среде нет установленного Unity Editor. Тесты импорта Editor, Edit Mode и Play Mode, проверки рендеринга сцены и сборка IL2CPP не запускались. Проект, сцены, тесты и точка входа автоматизации на месте:

```sh
dotnet run --file tools/Build.cs -- unity-test
```

Сначала задайте `POWER_UNITY_EDITOR`. Журналы Unity и результаты XML попадают в `artifacts/unity`. Тестам Play нужна машина, которая может запустить графический редактор, и действующая лицензия Unity. Написанные и ещё не запущенные тесты покрывают импорт URP и сборок для обоих активов моделей, согласие воспроизведения, повторные пуск и остановку без остатков, эталонный эксперимент 10-second, переключение на топологию только из теплоты во время работы, динамические списки узлов и входов и планирование тика 7 ms. Управление, тема, размеры окна и настольное представление всё ещё нужно посмотреть человеку, а сборки Player для трёх настольных платформ всё ещё открыты.

Точка входа публикации — `Power.Studio.Editor.ProjectSetup.BuildPlayer`, с выбранной настольной целью и IL2CPP. Ей нужен соответствующий модуль сборки платформы Unity. Собранного или проверенного пакета Player ещё нет.

Каждый текущий параметр — синтетический параметр эксперимента. Полные двигатель и трансмиссия, калибровка автомобиля, выбросы, акустика, бюджет реального времени и долгие прогоны всё ещё нуждаются в собственной реализации и свидетельствах. Эти проверки эту работу не устанавливают.
