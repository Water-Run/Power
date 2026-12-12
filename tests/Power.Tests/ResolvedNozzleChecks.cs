// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using Power.Core;
using static Power.Tests.CoreChecks;
using static Power.Tests.GearModelChecks;

namespace Power.Tests;

internal static class ResolvedNozzleChecks
{
    internal static IEnumerable<(string Name, Action Run)> All =>
    [
        ("resolved nozzle / uniform rest, exact source and residence time", Rest),
        ("resolved nozzle / signed inlet replacement and midpoint age", Inflow),
        ("resolved nozzle / exponential-area Euler solution under mesh refinement", SmoothReference),
        ("resolved nozzle / mass, vapor, energy, wall impulse, friction and entropy", Balances),
        ("resolved nozzle / phase time sensitivity and coupled step refinement", Refinement),
        ("resolved nozzle / pump and frozen needle sharing a finite reservoir", Coupled),
        ("resolved nozzle / bounded geometry, immutable face ordering and cell ownership", Contracts),
        ("resolved nozzle / age rollback, cancellation, branch independence and allocation", Transactions)
    ];

    internal static ModelDefinition Model(ulong tick = 500, ulong tau = 100_000, double velocity = 0,
        double quality = .3, double inlet = 2e5, double outlet = 1e5, double[]? areas = null)
    {
        areas ??= [1, .75, .5, .6, .9];
        var material = RelaxingFuelGraphChecks.Material(tau);
        NodeDefinition Node(uint id, double volume, double pressure, double speed = 0) =>
            NodeDefinition.RelaxingFuelVolume(id, volume, volume * RelaxingFuelChecks.Density(pressure, 450, quality),
                450, material, quality, speed);
        var nodes = new List<NodeDefinition> { Node(1, 1e-4, inlet), Node(2, 1e-4, outlet), NodeDefinition.Thermal(3, 1, 350) };
        int count = areas.Length - 1;
        var cells = new uint[count];
        for (int i = 0; i < count; ++i)
        {
            cells[i] = (uint)(100 + i);
            double volume = .1 / count * .5e-6 * (areas[i] + areas[i + 1]);
            nodes.Add(Node(cells[i], volume, outlet, velocity));
        }
        var nozzle = ComponentDefinition.RelaxingNozzle(10, 1, 2, 3, new()
        {
            Cells = cells, FaceAreas = areas.Select(a => new Quantity(a, Unit.SquareMillimeter)).ToArray(),
            LinearResistance = new(0, Unit.PascalSecondPerCubicMeter),
            QuadraticResistance = new(0, Unit.PascalSecondSquaredPerCubicMeterSquared),
            FluidHeatFraction = new(.25, Unit.Fraction)
        });
        return new() { Nodes = nodes.ToArray(), Components = [nozzle], StepNanoseconds = tick };
    }

    private static Simulation Create(ModelDefinition d) => CompiledModel.Compile(d).CreateSimulation();
    private static SnapshotInfo Snapshot(Simulation s) => s.ReadSnapshot(new Scalar[s.Model.OutputCount]);
    private static void Step(Simulation s, ulong duration)
    {
        var result = s.Step(duration);
        if (result != SimulationStatus.Ok) throw new InvalidOperationException(result.ToString());
    }

    private static void Rest()
    {
        var s = Create(Model(inlet: 1e5));
        double eq = Value(s, 100, Field.EquilibriumVaporMassFraction);
        Step(s, 20_000);
        foreach (uint id in new uint[] { 100, 101, 102, 103 })
        {
            Near(Value(s, id, Field.LinearSpeed), 0, 2e-11);
            Near(Value(s, id, Field.MeanResidenceTime), 2e-5, 2e-18);
            Near(Value(s, id, Field.VaporMassFraction), eq + (.3 - eq) * Math.Exp(-.2), 2e-13);
        }
        Near(Value(s, 10, Field.JetImpulse), 0, 1e-16);
        Require(!s.Model.Channels.Any(c => c.Id == Channels.Output(1, Field.MeanResidenceTime)));
    }

    private static void Inflow()
    {
        // Equal pressure and density eliminate the diffusive mass flux. The stationary
        // reservoir and moving cell give a face speed of half the cell speed.
        foreach (double speed in new[] { 40.0, -40.0 })
        {
            var s = Create(Model(velocity: speed, inlet: 5e4, outlet: 5e4, quality: 1, areas: [1, .5, 1]));
            const double dt = 5e-7;
            uint fresh = speed > 0 ? 100u : 101u, other = speed > 0 ? 101u : 100u;
            double dm = dt * 1e-6 * Math.Abs(speed) * .5 * 5e4 / (287 * 450);
            Step(s, 500);
            Near(Value(s, 10, speed > 0 ? Field.MassAtA : Field.MassAtB), Math.Sign(speed) * dm, 1e-22);
            Near(Value(s, fresh, Field.MeanResidenceTime), dt * (1 - .5 * dm / Value(s, fresh, Field.Mass)), 1e-20);
            Near(Value(s, other, Field.MeanResidenceTime), dt, 1e-20);
        }
    }

    private static void SmoothReference()
    {
        // For A = A0 exp(k z), uniform ideal vapor has u = U, rho/rho0 = exp(-k U t)
        // and p/p0 = exp(-gamma k U t). Sample before the stencil reaches a reservoir.
        const double k = -12, u = 50, t = 2e-7, p0 = 50_000;
        double change = p0 * (Math.Exp(-1.4 * k * u * t) - 1);
        var errors = new List<double>();
        foreach (var (count, tick) in new[] { (4, 200UL), (6, 100UL), (10, 50UL) })
        {
            var areas = Enumerable.Range(0, count + 1).Select(i => Math.Exp(k * .1 * i / count)).ToArray();
            var s = Create(Model(tick, velocity: u, quality: 1, inlet: p0, outlet: p0, areas: areas));
            Step(s, 200);
            uint center = (uint)(100 + count / 2);
            Near(Value(s, center, Field.LinearSpeed), u, 1e-9);
            errors.Add(Math.Abs((Value(s, center, Field.Pressure) - p0) / change - 1));
        }
        Console.WriteLine("Resolved nozzle relative pressure-rise errors " + string.Join(", ", errors));
        Require(errors[0] < .01 && errors[1] < .6 * errors[0] && errors[2] < .6 * errors[1] && errors[2] < .002);
    }

    private static void Balances()
    {
        var d = Model(velocity: 15);
        var nozzle = d.Components[0];
        var s = Create(d with { Components = [nozzle with { FuelDuct = nozzle.FuelDuct! with
        {
            LinearResistance = new(2e8, Unit.PascalSecondPerCubicMeter),
            QuadraticResistance = new(1e13, Unit.PascalSecondSquaredPerCubicMeterSquared)
        } }] });
        uint[] cells = [100, 101, 102, 103];
        double Sum(Field field) => cells.Sum(i => Value(s, i, field));
        double Momentum() => cells.Sum(i => Value(s, i, Field.Mass) * Value(s, i, Field.LinearSpeed));
        double mass = Sum(Field.Mass), vapor = Sum(Field.VaporMass), momentum = Momentum();
        double energy = Sum(Field.InternalEnergy) + Sum(Field.KineticEnergy);
        double entropy = Sum(Field.Entropy) + Value(s, 1, Field.Entropy) + Value(s, 2, Field.Entropy);
        Step(s, 50_000);
        double Port(Field field) => Value(s, 10, field);
        Near(Sum(Field.Mass) - mass, Port(Field.MassAtA) - Port(Field.MassAtB), 2e-20);
        Near(Sum(Field.VaporMass) - vapor, Port(Field.VaporMassAtA) - Port(Field.VaporMassAtB)
            + Sum(Field.EvaporatedFuelMass) - Sum(Field.CondensedFuelMass), 2e-20);
        Near(Sum(Field.InternalEnergy) + Sum(Field.KineticEnergy) - energy,
            Port(Field.EnergyAtA) - Port(Field.EnergyAtB) - Port(Field.HeatRejected), 1e-12);
        Near(Momentum() - momentum + Port(Field.JetImpulse), 0, 1e-15);
        Near(Port(Field.FluidHeat), .25 * Port(Field.FrictionHeat), 1e-15);
        Near(Value(s, 3, Field.Temperature) - 350, Port(Field.HeatRejected), 1e-12);
        double deltaS = Sum(Field.Entropy) + Value(s, 1, Field.Entropy) + Value(s, 2, Field.Entropy) - entropy
            + Math.Log(Value(s, 3, Field.Temperature) / 350);
        Require(Port(Field.FrictionHeat) > 0 && Port(Field.EntropyProduced) > 0 && deltaS > 0);
        Near(deltaS, Port(Field.EntropyProduced) + Sum(Field.EntropyProduced)
            + Value(s, 1, Field.EntropyProduced) + Value(s, 2, Field.EntropyProduced), 2e-13);
        Near(Value(s, 0, Field.VaporMassResidual), 0, 1e-15);
        Near(Value(s, 0, Field.EnergyResidual), 0, 2e-7);
        Near(Value(s, 0, Field.MassResidual), 0, 1e-15);
        Near(Value(s, 0, Field.FuelResidual), 0, 1e-15);
    }

    private static void Refinement()
    {
        double Run(ulong tick, ulong tau, Field field)
        {
            var s = Create(Model(tick, tau));
            Step(s, 20_000);
            return Value(s, 100, field);
        }
        foreach (var field in new[] { Field.MeanResidenceTime, Field.VaporMassFraction })
        {
            double reference = Run(25, 100_000, field);
            var errors = new ulong[] { 2000, 1000, 500, 250 }.Select(tick => Math.Abs(Run(tick, 100_000, field) - reference)).ToArray();
            Console.WriteLine($"Resolved nozzle temporal {field} errors " + string.Join(", ", errors));
            for (int i = 1; i < errors.Length; ++i) Require(errors[i] < .65 * errors[i - 1]);
        }
        Require(Math.Abs(Run(500, 10_000, Field.VaporMassFraction) - Run(500, 10_000_000, Field.VaporMassFraction)) > .001);
    }

    private static void Coupled()
    {
        var d = RelaxingBoundaryChecks.PumpModel();
        var components = d.Components.Select(c => c.Kind != ComponentKind.RelaxingFuelDuct ? c :
            c with { Kind = ComponentKind.RelaxingFuelNozzle, FuelDuct = c.FuelDuct! with
            {
                FaceAreas = Enumerable.Range(0, c.FuelDuct.Cells.Count + 1)
                    .Select(i => new Quantity(c.FuelDuct.Area.Value * (i == 0 ? 1 : .85), c.FuelDuct.Area.Unit)).ToArray(),
                Area = default
            } }).ToArray();
        var s = Create(d with { Components = components });
        Require(s.Model.HasResolvedFuelNozzles && s.Model.HasRelaxingFuelBoundaries);
        Step(s, 100_000);
        uint cell = components.Single(c => c.FuelDuct != null).FuelDuct!.Cells[0];
        Require(Value(s, cell, Field.MeanResidenceTime) > 0);
        Near(Value(s, 0, Field.EnergyResidual), 0, 2e-7);
        Near(Value(s, 0, Field.VaporMassResidual), 0, 1e-14);
    }

    private static void Contracts()
    {
        var d = Model();
        var n = d.Components[0];
        var g = n.FuelDuct!;
        var areas = (Quantity[])g.FaceAreas!;
        void Reject(EquilibriumFuelDuctDefinition geometry, DiagnosticCode code)
        {
            Require(!CompiledModel.TryCompile(d with { Components = [n with { FuelDuct = geometry }] }, out _, out var error));
            Require(error!.Code == code && error.ObjectId == 10);
        }
        Reject(g with { FaceAreas = null }, DiagnosticCode.Schema);
        Reject(g with { FaceAreas = areas[..^1] }, DiagnosticCode.Schema);
        Reject(g with { Area = areas[0] }, DiagnosticCode.Schema);
        Reject(g with { FaceAreas = [.. areas[..^1], new(0, Unit.SquareMeter)] }, DiagnosticCode.Range);
        Reject(g with { FaceAreas = [.. areas[..^1], new(1, Unit.Meter)] }, DiagnosticCode.Unit);
        Reject(g with { Cells = [100, 101, 102, 100] }, DiagnosticCode.Connection);
        Require(!CompiledModel.TryCompile(d with { Components = [n with { Kind = ComponentKind.RelaxingFuelDuct }] }, out _, out _));
        Require(!CompiledModel.TryCompile(Model(areas: Enumerable.Repeat(1d, 12).ToArray()), out _, out var limit)
            && limit!.Code == DiagnosticCode.Capacity);
        var original = Create(d);
        var expected = Create(Model());
        (areas[1], areas[2]) = (areas[2], areas[1]);
        Require(CompiledModel.Compile(d).Fingerprint != original.Model.Fingerprint);
        Step(original, 5000);
        Step(expected, 5000);
        Require(Snapshot(original) == Snapshot(expected));
    }

    private static void Transactions()
    {
        var d = Model();
        var s = Create(d with { Nodes = [.. d.Nodes, NodeDefinition.Rotor(4, .1)],
            Components = [.. d.Components, ComponentDefinition.Torque(20, 4, 200, 0)] });
        Step(s, 5000);
        var other = s.Fork();
        var before = Snapshot(s);
        Require(s.Step(5000, cancellationToken: new CancellationToken(true)) == SimulationStatus.Cancelled);
        Require(s.Step(5000, [new(7500, 200, double.MaxValue)]) == SimulationStatus.NumericalFailure);
        Require(Snapshot(s) == before);
        Step(other, 5000);
        Require(Snapshot(s) == before);
        for (int i = 0; i < 10; ++i) Step(s, 500);
        Require(Snapshot(s) == Snapshot(other));
        var values = new Scalar[s.Model.OutputCount];
        s.ReadSnapshot(values);
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10; ++i) { Step(s, 500); s.ReadSnapshot(values); }
        Require(GC.GetAllocatedBytesForCurrentThread() == allocated);
    }
}
