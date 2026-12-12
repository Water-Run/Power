# Development status

**English** · [简体中文](DEVELOPMENT_STATUS.zh-CN.md) · [Français](DEVELOPMENT_STATUS.fr.md) · [Русский](DEVELOPMENT_STATUS.ru.md) · [日本語](DEVELOPMENT_STATUS.ja.md) · [한국어](DEVELOPMENT_STATUS.ko.md) · [Deutsch](DEVELOPMENT_STATUS.de.md) · [Español](DEVELOPMENT_STATUS.es.md) · [Italiano](DEVELOPMENT_STATUS.it.md) · [Português](DEVELOPMENT_STATUS.pt-BR.md)

Power! has a managed simulation core, shared model documents and portable assets,
a headless CLI, an MCP agent service, and a prepared Unity studio. Synthetic
laboratories exercise engine, transmission, hydraulic and electrical behavior.
Complete powertrains, coordinated ECU/TCU control, measured calibration and an
accepted Unity desktop application remain unfinished.

## Current implementation

| Area | Implemented | Remaining acceptance |
|---|---|---|
| Core | Explicit units and stable IDs; immutable compilation; bounded integer time; observable ledgers; replay, cancellation, independent forks and whole-batch rollback | Long-run and complete powertrain evidence |
| Engine | Sealed/open cylinders, slider-crank pressure work, bidirectional gas flow, crank-timed valves, wall heat and prescribed premixed combustion | Detailed intake/exhaust, ignition, mechanical losses, richer thermochemistry and measured engine behavior |
| Fuel | Cycle metering, pump-fed compliant rails, finite tanks, conserving relief returns, film evaporation, physical needles and bounded closure prediction; [Geometric tank and finite headspace](TANK_HEADSPACE.md); [Fuel phase equilibrium and liquid supply limits](FUEL_PHASE_EQUILIBRIUM.md); [Finite-volume fuel tank equilibrium](TANK_PHASE_EQUILIBRIUM.md); [Shaft-driven phase-resolving fuel pump](FUEL_CHAMBER_PUMP.md); [Frozen-quality fuel discharge and finite receivers](FUEL_DISCHARGE.md); [Compressible equilibrium fuel ducts](EQUILIBRIUM_FUEL_DUCT.md); [Shaft-driven compressible fuel chambers](COMPRESSIBLE_FUEL_CHAMBER.md); [Frozen compressible fuel nozzles](COMPRESSIBLE_FUEL_NOZZLE.md); [Equilibrium fuel nozzle transit](EQUILIBRIUM_FUEL_NOZZLE.md); [Finite-rate fuel phase relaxation](RELAXING_FUEL.md); [Relaxing fuel pumps and frozen metering](RELAXING_FUEL_BOUNDARIES.md) · [Fuel residence in a variable-area nozzle](RELAXING_FUEL_NOZZLE.md) | Check discharge and phase timing against measured nozzle data. Model spray transport and couple it to a compatible fired receiver. |
| Transmission | Static/sliding clutches, contact actuation, signed gears/planetaries, mapped converter/lockup and seven-forward/reverse DCT and four-forward/reverse Ravigneaux paths with resolved planet spin/orbital inertia | Mesh compliance/losses and load sharing, DCT actuation, complete AT pressure/shift control and measured routing, coordinated shifts, measured losses and richer converter behavior |
| Hydraulics | Compliant volumes, restrictions, pumps with explicit leakage/drag, relief, dynamic pistons, metered spools and finite-energy gas accumulators | Measured valve/accumulator/pump maps, seal friction, cavitation and complete transmission hydraulics |
| Electrical | RL motors, reciprocal variable-inductance solenoids, finite-charge battery, resistance/RC polarization, averaged duty conversion and accessories | Measured chemistry/thermal behavior, BMS, current control and complete supply integration |
| Controls | Sampled pressure PI, needle dose/closure control, staged DCT handoff and pressure-feedback AT shifts with physical lock confirmation | ECU/TCU torque coordination, sensors, actuators and fault handling |
| Documents and assets | 69 JSON/CLI laboratories, 68 MCP examples, asset v42 with v1-v41 readers | Workbench editing/saving and calibrated model collections |
| Agents | Twelve schema-defined MCP tools; compact evidence, revision checks and actionable diagnostics | Complete workflows for the remaining physical/control scope |
| Unity | Model import, exact-tick playback, schematic 3D components, controls, reset and prepared lifecycle tests · Selectable channel plots | Editor / Play / Player / IL2CPP · Graph editing and saving |
| Native archive | Zig 0.15.2 research prototypes, preserved ABI and original source provenance | Historical reference; managed migration remains separate from full functionality |

Core and Assets target both `net10.0` and `netstandard2.1`; the Core has no Unity,
transport, model-provider or third-party dependencies. Unity Assets scripts use
C# 9. Unity loads the Standard assemblies built by the external SDK; it doesn't
compile .NET 10/C# 14 source.

A fixed nozzle transports fuel in either direction. Each cell tracks vapor mass and the mean time since fuel entered from either end. [Fuel residence in a variable-area nozzle](RELAXING_FUEL_NOZZLE.md)

Run `relaxing-fuel-nozzle`. Read `mean_residence_time` in seconds on the internal cells. Initial fuel starts at zero. Incoming fuel starts at zero at the substep midpoint. This mass-weighted mean uses the net mass flux and does not track individual droplets.

[Liquid inlet momentum reference](LIQUID_COLUMN.md) · [Finite liquid fuel line momentum](FUEL_INERTIAL_PIPE.md)

## Evidence and limits

The required serial `dotnet run --file tools/Build.cs -- verify` covers both assembly targets, an actual MCP process, all laboratories, the Zig archive and the C# ABI. Counts, results and log paths live in [VALIDATION.md](VALIDATION.md). Standard-assembly checks hosted on .NET 10 don't establish Unity runtime acceptance.

Fuel supply includes [finite tanks](LIQUID_FUEL_TANK.md) and [tracked relief returns](LIQUID_FUEL_RETURN.md), with mass, caloric, chemical and pressure-work ledgers. The [hydraulic AT controller](AT_CONTROL.md) regulates actuator pressure and confirms physical range/lockup. Independent references and complete transactions support these research models; complete ECU/TCU coordination and measured hardware behavior remain open.

`POWER_UNITY_EDITOR` is unset in the current environment. Studio import, playback and prepared tests still need actual Editor/Play, rendering and Player/IL2CPP evidence.

All parameters remain `unverified`. EA211 DJS + DQ200 and PSA EC5 + AT8 retain complete boundaries and evidence manifests in [assets/samples](../assets/samples). Missing OEM measurements stay missing. Licenses and historical source provenance are preserved.

CLI `list-labs`, MCP example discovery and serial verification share [one laboratory catalog](../assets/labs/catalog.json). Verification checks that it covers every laboratory source.

## Vehicle evidence

Both configurations are provisional. The table counts entries in the two source manifests. Each confirmed value has a stated scope. Matching the donor vehicle, engine maps and transmission data remains necessary for calibration.

| `source_manifest.toml` | `sources` | `confirmed_parameters` | `needs_verification` | `provisional_assumptions` |
|---|---:|---:|---:|---:|
| [EA211 DJS + DQ200](../assets/samples/ea211_djs_dq200/source_manifest.toml) | 7 | 21 | 11 | 4 |
| [PSA EC5 + AT8 4AT](../assets/samples/psa_ec5_at8_4at/source_manifest.toml) | 7 | 15 | 12 | 4 |

Check the donor identity and engine maps first. For DQ200, confirm the final drives and clutch data. For the four-speed AT8, confirm the converter, lockup and hydraulic data.

## Next development sequence

1. Check discharge and phase timing against measured nozzle data. Model spray transport and couple it to a compatible fired receiver.
2. Extend the engine with ignition control, intake/exhaust dynamics, mechanical
   losses and richer thermochemistry. Preserve the complete engine objective.
3. Extend DCT actuation and measured planetary/AT hydraulics, then coordinate ECU/TCU torque requests and shifts using the existing sampled DCT and AT controllers. Add measured sensors, actuators and recoverable faults.
4. Check channel selection and playback in the Editor with `unity-test`, then verify Player/IL2CPP. Graph editing and saving remain open.
5. Obtain measured maps, OEM data and uncertainty budgets for the two target
   powertrains before declaring calibrated samples or release readiness.
