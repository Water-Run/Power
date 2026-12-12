// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System.Text.Json;
using Power.Assets;
using Power.Core;
using Power.Experiments;
using Power.Tests;
using static Power.Tests.CoreChecks;

string sample = Path.Combine(AppContext.BaseDirectory, "electrothermal.power.json");
string source = File.ReadAllText(sample);
var checks = CoreChecks.All.Concat(ResolvedNozzleChecks.All).Concat(ResolvedNozzleAssetChecks.All).Concat(ResolvedNozzleIntegrationChecks.All).Concat(RelaxingBoundaryIntegrationChecks.All).Concat(RelaxingFuelWorkChecks.All).Concat(RelaxingBoundaryChecks.All).Concat(RelaxingBoundaryAssetChecks.All).Concat(RelaxingFuelIntegrationChecks.All).Concat(RelaxingFuelChecks.All).Concat(RelaxingFuelGraphChecks.All).Concat(RelaxingFuelAssetChecks.All).Concat(EquilibriumNozzleIntegrationChecks.All).Concat(EquilibriumNozzleChecks.All).Concat(EquilibriumNozzleGraphChecks.All).Concat(EquilibriumNozzleAssetChecks.All).Concat(CompressibleNozzleIntegrationChecks.All).Concat(FrozenCompressibleNozzleChecks.All).Concat(CompressibleNozzleChecks.All).Concat(CompressibleNozzleAssetChecks.All).Concat(CompressibleChamberIntegrationChecks.All).Concat(CompressibleChamberChecks.All).Concat(CompressibleChamberAssetChecks.All).Concat(CompressibleFuelChecks.All).Concat(EquilibriumDuctChecks.All).Concat(EquilibriumDuctAssetChecks.All).Concat(EquilibriumDuctIntegrationChecks.All).Concat(FuelPipeChecks.All).Concat(FuelPipeAssetChecks.All).Concat(FuelPipeIntegrationChecks.All).Concat(LiquidColumnChecks.All).Concat(FuelDischargeChecks.All).Concat(FuelDischargeAssetChecks.All).Concat(FuelDischargeIntegrationChecks.All).Concat(FrozenFuelNozzleChecks.All).Concat(FiniteFuelReceiverChecks.All).Concat(FuelChamberChecks.All).Concat(FuelChamberAssetChecks.All).Concat(FuelChamberIntegrationChecks.All).Concat(MovingFuelVolumeChecks.All).Concat(EquilibriumFuelNetworkChecks.All).Concat(EquilibriumFuelNetworkAssetChecks.All).Concat(EquilibriumFuelNetworkIntegrationChecks.All).Concat(CompliantFuelVolumeChecks.All).Concat(TankPhaseChecks.All).Concat(TankPhaseAssetChecks.All).Concat(TankPhaseIntegrationChecks.All).Concat(FuelPhaseEquilibriumChecks.All).Concat(FuelPhaseEquilibriumAssetChecks.All).Concat(FuelPhaseEquilibriumIntegrationChecks.All).Concat(AssetChecks.All).Concat(EngineChecks.All).Concat(GasChecks.All).Concat(ClutchChecks.All).Concat(IdealGearChecks.All).Concat(DctControllerChecks.All).Concat(DctControllerAssetChecks.All).Concat(DctControllerIntegrationChecks.All).Concat(RavigneauxIntegrationChecks.All).Concat(ResolvedPlanetIntegrationChecks.All).Concat(LiquidFuelTankAssetChecks.All).Concat(LiquidRailReturnAssetChecks.All).Concat(LiquidRailReturnChecks.All).Concat(LiquidFuelTankChecks.All).Concat(TankHeadspaceChecks.All).Concat(TankHeadspaceAssetChecks.All).Concat(TankHeadspaceIntegrationChecks.All).Concat(LiquidRailFeedChecks.All).Concat(LiquidRailFeedAssetChecks.All).Concat(LiquidRailReturnIntegrationChecks.All).Concat(LiquidFuelTankIntegrationChecks.All).Concat(LiquidRailFeedIntegrationChecks.All).Concat(AtControllerChecks.All).Concat(AtControllerAssetChecks.All).Concat(AtControllerIntegrationChecks.All).Concat(HydraulicActuationChecks.All).Concat(HydraulicActuationIntegrationChecks.All).Concat(ResolvedPlanetChecks.All).Concat(ResolvedPlanetAssetChecks.All).Concat(RavigneauxChecks.All).Concat(RavigneauxAssetChecks.All).Concat(DualClutchChecks.All).Concat(DualClutchIntegrationChecks.All).Concat(PumpChecks.All).Concat(PumpAssemblyChecks.All).Concat(PressureControllerChecks.All).Concat(BatteryChecks.All).Concat(PistonChecks.All).Concat(SpoolChecks.All).Concat(SpoolAssetChecks.All).Concat(SpoolIntegrationChecks.All).Concat(PistonAssetChecks.All).Concat(PistonIntegrationChecks.All).Concat(BatteryAssetChecks.All).Concat(BatteryIntegrationChecks.All).Concat(PressureControllerAssetChecks.All).Concat(PressureControllerIntegrationChecks.All).Concat(PumpAssetChecks.All).Concat(HydraulicChecks.All).Concat(HydraulicAssetChecks.All).Concat(ConverterChecks.All).Concat(ConverterAssetChecks.All).Concat(GearModelChecks.All).Concat(GearAssetChecks.All).Concat(ClutchModelChecks.All).Concat(ClutchAssetChecks.All).Concat(GasPistonChecks.All).Concat(GasPistonAssetChecks.All).Concat(GasPistonIntegrationChecks.All).Concat(GasModelChecks.All).Concat(GasAssetChecks.All).Concat(MovingCylinderChecks.All).Concat(ValveTimingChecks.All).Concat(ClosurePredictionChecks.All).Concat(ClosurePredictionAssetChecks.All).Concat(ClosurePredictionIntegrationChecks.All).Concat(SolenoidChecks.All).Concat(SolenoidAssetChecks.All).Concat(SolenoidIntegrationChecks.All).Concat(LiquidFuelInjectorChecks.All).Concat(LiquidFuelInjectorAssetChecks.All).Concat(LiquidFuelInjectorIntegrationChecks.All).Concat(FuelFilmChecks.All).Concat(FuelFilmAssetChecks.All).Concat(FuelFilmIntegrationChecks.All).Concat(FuelInjectorChecks.All).Concat(FuelInjectorAssetChecks.All).Concat(FuelInjectorIntegrationChecks.All).Concat(CombustionChecks.All).Concat(CombustionAssetChecks.All).Concat(GasIntegrationChecks.All).Concat(MovingCylinderIntegrationChecks.All).Concat(ValveTimingIntegrationChecks.All).Concat(CombustionIntegrationChecks.All).Concat(ClutchIntegrationChecks.All).Concat(GearIntegrationChecks.All).Concat(ConverterIntegrationChecks.All).Concat(HydraulicIntegrationChecks.All).Concat(PumpIntegrationChecks.All).Concat(PumpAssemblyIntegrationChecks.All).Concat(AgentChecks.All).Concat(new (string, Action)[]
{
    ("cylinder JSON / all replay boundaries / strict parameters / pressure checks", () =>
    {
        string cylinderSource = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "sealed-cylinder.power.json"));
        var document = ModelDocument.Parse(cylinderSource);
        var report = ExperimentRunner.Evaluate(document);
        Require(report.Passed && report.Replay.SampleHashesMatch && report.Replay.BoundariesChecked == 21);
        Require(report.Model.Fidelity == "sealed_adiabatic_gas");
        var asset = AssetCodec.Decode(AssetCodec.Encode(document.ToAsset("Cylinder boundary replay")));
        var playback = asset.CreatePlayback(); var values = new Scalar[asset.Model.OutputCount];
        foreach (var boundary in report.Samples)
        {
            if (boundary.TimeNs > 0) Require(playback.Advance(boundary.TimeNs - playback.TimeNanoseconds) == SimulationStatus.Ok);
            Require(playback.ReadSnapshot(values).StateHash.ToString("x16") == boundary.StateHash);
            Require(values.All(v => v.Value == boundary.Values[v.Channel.ToString()]));
        }
        Throws<ArgumentException>(() => ModelDocument.Parse(cylinderSource.Replace("\"bore\":", "\"bore_typo\":")));
        Throws<ArgumentException>(() => ModelDocument.Parse(cylinderSource.Replace("\"gamma\": 1.4", "\"gamma\": 1.4, \"gamma\": 1.3")));
        Require(!ExperimentRunner.Evaluate(document with { Checks = [new(10, Field.Pressure, null, 1, null)] }).Passed);
    }),
    ("JSON experiment / replay / reference values", () =>
    {
        var document = ModelDocument.Parse(source);
        var report = ExperimentRunner.Evaluate(document);
        Require(report.Passed && report.Replay.SampleHashesMatch && report.Replay.BoundariesChecked == 11);
        Require(report.Model.Fingerprint == CompiledModel.Compile(SampleModels.Electrothermal()).Fingerprint.ToString("x16"));
        double Output(uint id, Field field) => report.Samples[^1].Values[Channels.Output(id, field).ToString()];
        // Independent native prototype, compared numerically rather than by runtime-specific state hash.
        Near(Output(1, Field.Speed), 29.741824420739064, 1e-8);
        Near(Output(2, Field.Speed), 9.91394147378988, 1e-8);
        Near(Output(3, Field.Temperature), 302.4760662920842, 1e-6);
        var finer = ExperimentRunner.Evaluate(document with { Model = document.Model with { StepNanoseconds = 50_000 } });
        Require(finer.Passed && finer.Model.Fingerprint != report.Model.Fingerprint);
        Near(finer.Checks[0].Value, report.Checks[0].Value, 1e-7);
        Near(finer.Checks[2].Value, report.Checks[2].Value, 2e-6);
        Require(!ExperimentRunner.Evaluate(document with { Checks = [new(1, Field.Speed, 100, null, null)] }).Passed);
    }),
    ("JSON to portable asset / all report boundaries / sub-presentation events", () =>
    {
        var original = ModelDocument.Parse(source);
        foreach (var document in new[] { original, original with { Events = [new(0, [new(100, 12)]),
            new(5_000_100_000, [new(100, 4)]), new(6_013_300_000, [new(100, 24)])] } })
        {
            var report = ExperimentRunner.Evaluate(document);
            var asset = AssetCodec.Decode(AssetCodec.Encode(document.ToAsset("Boundary replay")));
            Require(asset.SourceSha256 == document.SourceSha256 && asset.Model.Fingerprint.ToString("x16") == report.Model.Fingerprint);
            var playback = asset.CreatePlayback(); var values = new Scalar[asset.Model.OutputCount];
            foreach (var boundary in report.Samples)
            {
                while (playback.TimeNanoseconds < boundary.TimeNs)
                    Require(playback.Advance(Math.Min(20_000_000, boundary.TimeNs - playback.TimeNanoseconds)) == SimulationStatus.Ok);
                var snapshot = playback.ReadSnapshot(values);
                Require(snapshot.TimeNanoseconds == boundary.TimeNs && snapshot.StateHash.ToString("x16") == boundary.StateHash);
                Require(values.All(v => v.Value == boundary.Values[v.Channel.ToString()]));
            }
            Require(playback.Completed);
        }
    }),
    ("thermal JSON / analytic exchange / non-presentation tick / conservation", () =>
    {
        var document = ModelDocument.Load(Path.Combine(AppContext.BaseDirectory, "thermal-network.power.json"));
        var report = ExperimentRunner.Evaluate(document);
        Require(report.Passed && report.Replay.SampleHashesMatch && report.Replay.BoundariesChecked == 11);
        double hot = report.Checks[0].Value, cold = report.Checks[1].Value;
        double expectedDiscrete = 320 + 40 / Math.Pow(1 + 0.007 * (5.0 / 100 + 5.0 / 200), 1000);
        Near(hot, expectedDiscrete, 1e-9);
        Near(hot, 320 + 40 * Math.Exp(-0.075 * 7), 0.004);
        Near(100 * hot + 200 * cold, 100 * 360 + 200 * 300, 1e-7);
        var asset = AssetCodec.Decode(AssetCodec.Encode(document.ToAsset("Thermal exchange")));
        Require(!asset.Model.Channels.Any(c => c.IsInput) && asset.Model.StepNanoseconds == 7_000_000);
        var playback = asset.CreatePlayback();
        while (!playback.Completed)
            Require(playback.Advance(Math.Min(14_000_000, asset.DurationNanoseconds - playback.TimeNanoseconds)) == SimulationStatus.Ok);
        Require(playback.ReadSnapshot(new Scalar[asset.Model.OutputCount]).StateHash.ToString("x16") == report.Samples[^1].StateHash);
    }),
    ("strict JSON / unknown fields / duplicate fields / finite quantities", () =>
    {
        Throws<ArgumentException>(() => ModelDocument.Parse(source.Replace("\"description\":", "\"typo\":")));
        Throws<ArgumentException>(() => ModelDocument.Parse(source.Replace("\"step_ns\": 100000,", "\"step_ns\": 100000, \"step_ns\": 100000,")));
        Throws<ArgumentException>(() => ModelDocument.Parse(source.Replace("\"kg_m2\"", "\"banana\"")));
        Throws<ArgumentException>(() => ModelDocument.Parse(source.Replace("\"value\": 0.2", "\"value\": 1e999")));
        Throws<ArgumentException>(() => ModelDocument.Parse(source.Replace("\"power.model.v1\"", "\"power.model.v2\"")));
        Throws<ArgumentException>(() => ModelDocument.Parse(new string(' ', 1_048_577)));
        Throws<JsonException>(() => ModelDocument.Parse("{"));
    }),
    ("experiment boundaries / event order / check validation", () =>
    {
        var d = ModelDocument.Parse(source);
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { DurationNanoseconds = 1 }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Events = [d.Events[1], d.Events[0]] }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Events = [d.Events[0], d.Events[0]] }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Events = [new(3, [new(100, 10)])] }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Events = [new(0, [new(99, 10)])] }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Checks = [new(1, Field.Speed, 100, 1, null)] }));
        Throws<ArgumentException>(() => ExperimentRunner.Evaluate(d with { Checks = [new(1, Field.Current, 0, null, null)] }));
        var atZero = ExperimentRunner.Evaluate(d with { Events = [new(0, [new(100, 24)])] });
        Require(atZero.Passed && atZero.Samples[0].TimeNs == 0);
    })
});

int failed = 0, total = 0;
foreach (var (name, run) in checks)
{
    ++total;
    try { run(); Console.WriteLine($"PASS {name}"); }
    catch (Exception error) { ++failed; Console.Error.WriteLine($"FAIL {name}: {error}"); }
}
Console.WriteLine($"{total - failed}/{total} checks passed (.NET 10).");
return failed == 0 ? 0 : 1;
