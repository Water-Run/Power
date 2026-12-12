// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System.Text.Json;
using System.Text.Json.Nodes;
using Power.Agent;
using Power.Core;
using Power.Experiments;
using static Power.Tests.CoreChecks;

namespace Power.Tests;

internal static class ResolvedNozzleIntegrationChecks
{
    private const string Name = "relaxing-fuel-nozzle";

    internal static IEnumerable<(string Name, Action Run)> All =>
    [
        ("resolved nozzle / n-heptane saturation and calorimetry references", Material),
        ("resolved nozzle / discoverable geometry, structured errors and session branches", Sessions)
    ];

    private static void Material()
    {
        var d = ModelDocument.Load(Path.Combine(AppContext.BaseDirectory, Name + ".power.json"));
        var m = d.Model.Nodes[0].Fuel!;
        var law = new CompressibleFuel(new(new(m.LiquidSpecificHeat.Value, m.VaporSpecificHeat.Value,
            m.ReferenceTemperature.Value, m.LatentInternalEnergy.Value, 0), m.GasConstant.Value,
            m.ReferencePressure.Value, m.MinimumTemperature.Value, m.MaximumTemperature.Value),
            m.LiquidDensity.Value, m.LiquidBulkModulus.Value, m.MaximumPressure.Value);
        // NIST Chemistry WebBook, CAS 142-82-5. Only 313 K anchors the phase reference.
        // Other temperatures check the constant-capacity approximation independently.
        const double molarMass = .1002019;
        Near(m.GasConstant.Value * molarMass, 8.31446261815324, 1e-12);
        Near((m.VaporSpecificHeat.Value + m.GasConstant.Value) * molarMass, 165.2, 1e-10);
        Near(m.LiquidSpecificHeat.Value * molarMass, 224.72, 1e-10);
        foreach (var (t, latent) in new[] { (313, 35600), (333, 34400), (353, 33100) })
        {
            double pressure = 1e5 * Math.Pow(10, 4.02832 - 1268.636 / (t - 56.199));
            Require(law.TrySaturation(t, out var sat));
            double dp = sat.PressurePascals / pressure - 1;
            double dh = sat.LatentEnthalpyJoulesPerKilogram * molarMass / latent - 1;
            Console.WriteLine($"Heptane {t} K relative saturation pressure error {dp:R}, latent enthalpy error {dh:R}");
            Near(dp, 0, t == 313 ? 1e-12 : .04);
            Near(dh, 0, t == 313 ? 1e-12 : .005);
        }
        var report = ExperimentRunner.Evaluate(d);
        Require(report.Passed && report.Replay.SampleHashesMatch && report.Model.StateCount == 84);
        Require(report.Model.Fidelity == "resolved_relaxing_fuel_nozzle" && report.Model.Calibration == "unverified");
    }

    private static JsonElement Data(AgentReply reply)
    {
        Require(reply.Ok, reply.Error?.Message ?? "Expected success.");
        return reply.Data!.Value;
    }

    private static void Sessions()
    {
        var caps = Data(AgentWorkspace.Capabilities());
        Require(caps.GetProperty("version").GetString() == "0.47.0");
        Require(caps.GetProperty("relaxing_fuel_nozzle").GetProperty("example").GetString() == Name);
        var doc = Data(AgentWorkspace.ExampleModel(Name));
        var broken = JsonNode.Parse(doc.GetRawText())!;
        broken["components"]![0]!["parameters"]!["face_areas"]!.AsArray().RemoveAt(0);
        var error = AgentWorkspace.ValidateModel(JsonSerializer.SerializeToElement(broken));
        Require(error.Error is { Code: "model_schema", ObjectId: 10, Field: "fuel_duct.face_areas" });

        var w = new AgentWorkspace();
        string parent = Data(w.CreateSession(doc)).GetProperty("session_id").GetString()!;
        string child = Data(w.ForkSession(parent, "0")).GetProperty("session_id").GetString()!;
        var result = Data(w.StepSession(child, "0", "4000"));
        Require(Data(w.ReadSnapshot(parent)).GetProperty("revision").GetString() == "0");
        Require(w.StepSession(child, "0", "4000").Error?.Code == "revision_conflict");
        Require(Data(w.StepSession(parent, "0", "4000")).GetProperty("state_hash").GetString()
            == result.GetProperty("state_hash").GetString());
        Data(w.CloseSession(child, "1"));
        Data(w.CloseSession(parent, "1"));
    }
}
